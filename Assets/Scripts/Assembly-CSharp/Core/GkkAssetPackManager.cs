using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Manages on-demand per-zoom PNG asset packs (res-x1.gkkpak .. res-x4.gkkpak).
/// Shared across Root and W1..W5 tabs so textures are downloaded once and read in O(1).
/// </summary>
public static class GkkAssetPackManager
{
    private const uint PACK_MAGIC = 0x504B4B47; // "GKKP" little-endian
    private const uint PACK_VERSION = 1;
    private const int HOT_CACHE_LIMIT = 256;

    private struct PackEntry
    {
        public long Offset;
        public int Length;
        public byte Flags;
        public bool IsReadable => (Flags & 1) != 0;
    }

    private sealed class MountedPack : IDisposable
    {
        public int Zoom;
        public string FilePath;
        public FileStream Stream;
        public Dictionary<string, PackEntry> Entries;

        public void Dispose()
        {
            if (Stream != null)
            {
                try { Stream.Dispose(); } catch { }
                Stream = null;
            }
        }
    }

    private static readonly object SyncRoot = new object();
    private static readonly Dictionary<int, MountedPack> MountedByZoom = new Dictionary<int, MountedPack>();
    private static readonly Dictionary<string, WeakReference<Texture2D>> TexCache = new Dictionary<string, WeakReference<Texture2D>>(StringComparer.OrdinalIgnoreCase);
    private static readonly Queue<Texture2D> HotKeepAlive = new Queue<Texture2D>();
    private static int ActiveZoom = 0;

    // Pre-boot download UI state
    public static bool IsDownloading { get; private set; }
    public static bool HasError { get; private set; }
    public static int TargetZoom { get; private set; }
    public static float Progress { get; private set; }
    public static long DownloadedBytes { get; private set; }
    public static long TotalBytes { get; private set; }
    public static string StatusText { get; private set; } = string.Empty;
    public static string ErrorText { get; private set; } = string.Empty;

    private static volatile bool _retryRequested;
    private static volatile int _switchZoomRequested;

    private static Texture2D _uiBgTex;
    private static Texture2D _uiBarBgTex;
    private static Texture2D _uiBarFillTex;
    private static GUIStyle _titleStyle;
    private static GUIStyle _bodyStyle;
    private static GUIStyle _btnStyle;

    private static string GetPackFileName(int zoom)
    {
        return "res-x" + zoom + ".gkkpak";
    }

    private static string GetPackUrl(int zoom)
    {
        switch (zoom)
        {
            case 1: return "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-v1/res-x1.gkkpak";
            case 2: return "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-v1/res-x2.gkkpak";
            case 3: return "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-v1/res-x3.gkkpak";
            case 4: return "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-v1/res-x4.gkkpak";
            default: return "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-v1/res-x2.gkkpak";
        }
    }

    private static long GetExpectedPackSize(int zoom)
    {
        switch (zoom)
        {
            case 1: return 8243540L;
            case 2: return 29354698L;
            case 3: return 55898022L;
            case 4: return 92407436L;
            default: return 29354698L;
        }
    }

    private static string GetExpectedPackSha256(int zoom)
    {
        switch (zoom)
        {
            case 1: return "1e4e746c7d8def27f1f4c9539d24735cc76c97485085c0ed6642f0ae644669a5";
            case 2: return "362f834b90e5ea13f15cf9c28c0197e8c15ee8e69405eb8b2b668630d6f7028c";
            case 3: return "b282974b44b52214a345d32690e126e9003538a0e2fe366f671860cbac7a8b1f";
            case 4: return "c8333c92f404855bc90e5a9a947a04013eb32011a5f0396078db2eb9941012db";
            default: return "362f834b90e5ea13f15cf9c28c0197e8c15ee8e69405eb8b2b668630d6f7028c";
        }
    }

    public static string GetPacksDirectory()
    {
        return Path.Combine(Application.persistentDataPath, "gkk_packs");
    }

    public static int ResolveTargetZoom()
    {
        int saved = RMS.loadRMSInt("lastZoomlevel");
        if (saved >= 1 && saved <= 4)
        {
            return saved;
        }
        int w = (int)ScaleGUI.WIDTH;
        int h = (int)ScaleGUI.HEIGHT;
        if (w <= 0 || h <= 0)
        {
            w = Screen.width;
            h = Screen.height;
        }
        long area = (long)w * (long)h;
        if (area >= 1228800L) return 4;
        if (area >= 691200L) return 3;
        if (area >= 240000L) return 2;
        return 1;
    }

    public static bool IsPackReady(int zoom)
    {
        lock (SyncRoot)
        {
            if (MountedByZoom.ContainsKey(zoom))
            {
                ActiveZoom = zoom;
                return true;
            }
        }
        return TryMountLocalPack(zoom);
    }

    private static string GetMarkerPath(string packPath)
    {
        return packPath + ".verified";
    }

    private static bool CheckVerifiedMarker(string packPath, long expectedSize, string expectedSha)
    {
        try
        {
            if (!File.Exists(packPath)) return false;
            var fi = new FileInfo(packPath);
            if (fi.Length != expectedSize) return false;
            string markerPath = GetMarkerPath(packPath);
            if (!File.Exists(markerPath)) return false;
            string expected = expectedSize + "|" + expectedSha + "|" + fi.LastWriteTimeUtc.Ticks;
            string actual = File.ReadAllText(markerPath, Encoding.UTF8).Trim();
            return string.Equals(actual, expected, StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }

    private static void WriteVerifiedMarker(string packPath, long expectedSize, string expectedSha)
    {
        try
        {
            var fi = new FileInfo(packPath);
            string marker = expectedSize + "|" + expectedSha + "|" + fi.LastWriteTimeUtc.Ticks;
            File.WriteAllText(GetMarkerPath(packPath), marker, Encoding.UTF8);
        }
        catch { }
    }

    private static string ComputeSha256Hex(string filePath)
    {
        using (var sha = SHA256.Create())
        using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 18))
        {
            byte[] hash = sha.ComputeHash(fs);
            var sb = new StringBuilder(hash.Length * 2);
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }
            return sb.ToString();
        }
    }

    private static bool TryMountLocalPack(int zoom)
    {
        string dir = GetPacksDirectory();
        string packPath = Path.Combine(dir, GetPackFileName(zoom));
        long expectedSize = GetExpectedPackSize(zoom);
        string expectedSha = GetExpectedPackSha256(zoom);

        if (!File.Exists(packPath))
        {
            return false;
        }

        try
        {
            var fi = new FileInfo(packPath);
            if (fi.Length != expectedSize)
            {
                return false;
            }
            if (!CheckVerifiedMarker(packPath, expectedSize, expectedSha))
            {
                string actualSha = ComputeSha256Hex(packPath);
                if (!string.Equals(actualSha, expectedSha, StringComparison.OrdinalIgnoreCase))
                {
                    Debug.LogWarning("[GkkAssetPack] SHA-256 mismatch on cached pack x" + zoom + ", will re-download.");
                    return false;
                }
                WriteVerifiedMarker(packPath, expectedSize, expectedSha);
            }

            var fs = new FileStream(packPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
            try
            {
                var br = new BinaryReader(fs, Encoding.UTF8, true);
                uint magic = br.ReadUInt32();
                uint version = br.ReadUInt32();
                uint packZoom = br.ReadUInt32();
                uint entryCount = br.ReadUInt32();
                long tableOffset = br.ReadInt64();
                if (magic != PACK_MAGIC || version != PACK_VERSION || packZoom != (uint)zoom || tableOffset <= 24 || tableOffset >= fs.Length)
                {
                    fs.Dispose();
                    return false;
                }

                fs.Position = tableOffset;
                var entries = new Dictionary<string, PackEntry>((int)entryCount, StringComparer.OrdinalIgnoreCase);
                for (uint i = 0; i < entryCount; i++)
                {
                    ushort keyLen = br.ReadUInt16();
                    byte[] keyBytes = br.ReadBytes(keyLen);
                    string key = Encoding.UTF8.GetString(keyBytes);
                    long offset = br.ReadInt64();
                    int length = br.ReadInt32();
                    byte flags = br.ReadByte();
                    entries[key] = new PackEntry { Offset = offset, Length = length, Flags = flags };
                }

                var mounted = new MountedPack
                {
                    Zoom = zoom,
                    FilePath = packPath,
                    Stream = fs,
                    Entries = entries
                };

                lock (SyncRoot)
                {
                    if (MountedByZoom.TryGetValue(zoom, out MountedPack oldPack) && oldPack != null)
                    {
                        oldPack.Dispose();
                    }
                    MountedByZoom[zoom] = mounted;
                    ActiveZoom = zoom;
                }
                Debug.Log("[GkkAssetPack] Mounted x" + zoom + " (" + entries.Count + " PNGs)");
                return true;
            }
            catch
            {
                fs.Dispose();
                throw;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[GkkAssetPack] Failed to mount x" + zoom + ": " + e.Message);
            return false;
        }
    }

    public static IEnumerator EnsurePackReadyCoroutine(Action onReady)
    {
        ScaleGUI.initScaleGUI();
        int zoom = ResolveTargetZoom();

        // Fast path: already downloaded & verified on disk (warm boot)
        if (IsPackReady(zoom))
        {
            LockInitialZoomIfUnset(zoom);
            IsDownloading = false;
            HasError = false;
            onReady?.Invoke();
            yield break;
        }

        IsDownloading = true;
        HasError = false;
        ErrorText = string.Empty;

        string dir = GetPacksDirectory();
        try { Directory.CreateDirectory(dir); } catch { }

        while (true)
        {
            TargetZoom = zoom;
            TotalBytes = GetExpectedPackSize(zoom);
            DownloadedBytes = 0;
            Progress = 0f;
            HasError = false;
            ErrorText = string.Empty;
            StatusText = "Đang tải gói đồ họa x" + zoom + "...";

            if (IsPackReady(zoom))
            {
                break;
            }

            string finalPath = Path.Combine(dir, GetPackFileName(zoom));
            string tmpPath = finalPath + ".tmp";
            try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }

            string url = GetPackUrl(zoom);
            string expectedSha = GetExpectedPackSha256(zoom);
            long expectedSize = GetExpectedPackSize(zoom);

            bool downloadOk = false;
            string failReason = string.Empty;

            using (var req = UnityWebRequest.Get(url))
            {
                req.downloadHandler = new DownloadHandlerFile(tmpPath) { removeFileOnAbort = true };
                req.timeout = 0; // Allow large downloads over mobile networks
                var op = req.SendWebRequest();

                float lastTime = Time.realtimeSinceStartup;
                ulong lastBytes = 0;
                float speedBps = 0f;

                while (!op.isDone)
                {
                    if (_switchZoomRequested >= 1 && _switchZoomRequested <= 4 && _switchZoomRequested != zoom)
                    {
                        req.Abort();
                        break;
                    }

                    ulong recv = req.downloadedBytes;
                    DownloadedBytes = (long)recv;
                    Progress = expectedSize > 0 ? Mathf.Clamp01((float)recv / expectedSize) : op.progress;

                    float now = Time.realtimeSinceStartup;
                    float dt = now - lastTime;
                    if (dt >= 0.5f)
                    {
                        speedBps = (recv - lastBytes) / dt;
                        lastBytes = recv;
                        lastTime = now;
                    }

                    string speedStr = speedBps > 1024f * 1024f
                        ? (speedBps / (1024f * 1024f)).ToString("0.0") + " MB/s"
                        : (speedBps / 1024f).ToString("0") + " KB/s";
                    StatusText = "Đang tải gói đồ họa x" + zoom + ": "
                        + (DownloadedBytes / 1048576f).ToString("0.0") + " / "
                        + (expectedSize / 1048576f).ToString("0.0") + " MB (" + speedStr + ")";

                    yield return null;
                }

                if (_switchZoomRequested >= 1 && _switchZoomRequested <= 4 && _switchZoomRequested != zoom)
                {
                    zoom = _switchZoomRequested;
                    _switchZoomRequested = 0;
                    RMS.saveRMSInt("lastZoomlevel", zoom);
                    PlayerPrefs.Save();
                    try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
                    continue;
                }

                if (req.result == UnityWebRequest.Result.Success)
                {
                    downloadOk = true;
                }
                else
                {
                    failReason = "Lỗi mạng: " + req.error;
                }
            }

            if (downloadOk)
            {
                StatusText = "Đang xác thực dữ liệu gói x" + zoom + "...";
                Progress = 1f;
                yield return null;

                bool verified = false;
                try
                {
                    var fi = new FileInfo(tmpPath);
                    if (fi.Exists && fi.Length == expectedSize)
                    {
                        string actualSha = ComputeSha256Hex(tmpPath);
                        if (string.Equals(actualSha, expectedSha, StringComparison.OrdinalIgnoreCase))
                        {
                            if (File.Exists(finalPath)) File.Delete(finalPath);
                            File.Move(tmpPath, finalPath);
                            WriteVerifiedMarker(finalPath, expectedSize, expectedSha);
                            verified = TryMountLocalPack(zoom);
                        }
                        else
                        {
                            failReason = "Dữ liệu tải xuống bị lỗi kiểm tra SHA-256.";
                        }
                    }
                    else
                    {
                        failReason = "Kích thước gói tải xuống không khớp (" + (fi.Exists ? fi.Length : 0) + " / " + expectedSize + ").";
                    }
                }
                catch (Exception e)
                {
                    failReason = "Lỗi lưu gói dữ liệu: " + e.Message;
                }

                if (verified)
                {
                    break;
                }
            }

            try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
            HasError = true;
            ErrorText = string.IsNullOrEmpty(failReason) ? "Không thể tải gói đồ họa." : failReason;
            StatusText = "Tải gói x" + zoom + " thất bại.";
            _retryRequested = false;

            while (!_retryRequested && _switchZoomRequested == 0)
            {
                yield return null;
            }

            if (_switchZoomRequested >= 1 && _switchZoomRequested <= 4)
            {
                zoom = _switchZoomRequested;
                _switchZoomRequested = 0;
                RMS.saveRMSInt("lastZoomlevel", zoom);
                PlayerPrefs.Save();
            }
            _retryRequested = false;
        }

        LockInitialZoomIfUnset(zoom);
        IsDownloading = false;
        HasError = false;
        StatusText = string.Empty;
        ErrorText = string.Empty;
        onReady?.Invoke();
    }

    private static void LockInitialZoomIfUnset(int zoom)
    {
        int saved = RMS.loadRMSInt("lastZoomlevel");
        if (saved < 1 || saved > 4)
        {
            RMS.saveRMSInt("lastZoomlevel", zoom);
            PlayerPrefs.Save();
        }
    }

    private static string NormalizeKey(string filename)
    {
        if (string.IsNullOrEmpty(filename)) return string.Empty;
        string s = filename.Replace('\\', '/');
        while (s.Length > 0 && s[0] == '/')
        {
            s = s.Substring(1);
        }
        if (s.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            s = s.Substring(0, s.Length - 4);
        }
        return s;
    }

    private static int ExtractZoomFromKey(string key)
    {
        // Expected prefix: "res/x1/", "res/x2/", "res/x3/", "res/x4/"
        if (key.Length >= 7 &&
            (key[0] == 'r' || key[0] == 'R') &&
            (key[1] == 'e' || key[1] == 'E') &&
            (key[2] == 's' || key[2] == 'S') &&
            key[3] == '/' &&
            (key[4] == 'x' || key[4] == 'X') &&
            key[6] == '/')
        {
            int z = key[5] - '0';
            if (z >= 1 && z <= 4) return z;
        }
        return 0;
    }

    public static Texture2D LoadTexture(string filename)
    {
        string key = NormalizeKey(filename);
        if (string.IsNullOrEmpty(key)) return null;

        byte[] pngBytes = null;
        bool isReadable = false;

        lock (SyncRoot)
        {
            if (TexCache.TryGetValue(key, out WeakReference<Texture2D> weak) &&
                weak != null && weak.TryGetTarget(out Texture2D cached) && cached != null)
            {
                return cached;
            }

            int keyZoom = ExtractZoomFromKey(key);
            MountedPack pack = null;
            if (keyZoom > 0 && MountedByZoom.TryGetValue(keyZoom, out MountedPack exactPack))
            {
                pack = exactPack;
            }
            else if (ActiveZoom > 0 && MountedByZoom.TryGetValue(ActiveZoom, out MountedPack activePack))
            {
                pack = activePack;
            }

            if (pack == null || pack.Stream == null)
            {
                return null;
            }

            if (!pack.Entries.TryGetValue(key, out PackEntry entry))
            {
                return null;
            }

            pngBytes = new byte[entry.Length];
            pack.Stream.Position = entry.Offset;
            int readTotal = 0;
            while (readTotal < entry.Length)
            {
                int r = pack.Stream.Read(pngBytes, readTotal, entry.Length - readTotal);
                if (r <= 0) break;
                readTotal += r;
            }
            if (readTotal != entry.Length)
            {
                return null;
            }
            isReadable = entry.IsReadable;
        }

        // Texture2D creation & PNG decode MUST run on Unity main thread (which __createImage already enforces)
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!ImageConversion.LoadImage(tex, pngBytes, !isReadable))
        {
            UnityEngine.Object.Destroy(tex);
            return null;
        }
        tex.name = key;

        lock (SyncRoot)
        {
            TexCache[key] = new WeakReference<Texture2D>(tex);
            HotKeepAlive.Enqueue(tex);
            while (HotKeepAlive.Count > HOT_CACHE_LIMIT)
            {
                HotKeepAlive.Dequeue();
            }
        }
        return tex;
    }

    public static void DisposeAll()
    {
        lock (SyncRoot)
        {
            foreach (var kv in MountedByZoom)
            {
                kv.Value?.Dispose();
            }
            MountedByZoom.Clear();
            TexCache.Clear();
            HotKeepAlive.Clear();
            ActiveZoom = 0;
        }
    }

    private static Texture2D MakeSolidTex(Color c)
    {
        var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        t.SetPixel(0, 0, c);
        t.Apply(false, true);
        return t;
    }

    private static void EnsureGuiStyles()
    {
        if (_uiBgTex == null) _uiBgTex = MakeSolidTex(new Color(0.06f, 0.08f, 0.12f, 1f));
        if (_uiBarBgTex == null) _uiBarBgTex = MakeSolidTex(new Color(0.16f, 0.20f, 0.28f, 1f));
        if (_uiBarFillTex == null) _uiBarFillTex = MakeSolidTex(new Color(0.86f, 0.62f, 0.18f, 1f));

        int baseFont = Mathf.Clamp(Mathf.Min(Screen.width, Screen.height) / 26, 14, 28);
        if (_titleStyle == null)
        {
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            _titleStyle.normal.textColor = new Color(0.98f, 0.86f, 0.52f, 1f);
        }
        _titleStyle.fontSize = Mathf.RoundToInt(baseFont * 1.35f);

        if (_bodyStyle == null)
        {
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            _bodyStyle.normal.textColor = Color.white;
        }
        _bodyStyle.fontSize = baseFont;

        if (_btnStyle == null)
        {
            _btnStyle = new GUIStyle(GUI.skin.button)
            {
                fontStyle = FontStyle.Bold
            };
        }
        _btnStyle.fontSize = baseFont;
    }

    public static void DrawDownloadOverlay()
    {
        if (!IsDownloading) return;
        EnsureGuiStyles();

        float sw = Screen.width;
        float sh = Screen.height;
        GUI.DrawTexture(new Rect(0, 0, sw, sh), _uiBgTex);

        float boxW = Mathf.Min(sw * 0.84f, 620f);
        float cx = (sw - boxW) * 0.5f;
        float cy = sh * 0.32f;

        GUI.Label(new Rect(cx, cy, boxW, 44f), "GameKK · Chuẩn bị tài nguyên (x" + TargetZoom + ")", _titleStyle);

        float barY = cy + 62f;
        float barH = Mathf.Clamp(sh * 0.045f, 22f, 36f);
        GUI.DrawTexture(new Rect(cx, barY, boxW, barH), _uiBarBgTex);
        GUI.DrawTexture(new Rect(cx, barY, boxW * Mathf.Clamp01(Progress), barH), _uiBarFillTex);

        GUI.Label(new Rect(cx, barY, boxW, barH), Mathf.RoundToInt(Progress * 100f) + "%", _bodyStyle);
        GUI.Label(new Rect(cx, barY + barH + 14f, boxW, 48f), StatusText, _bodyStyle);

        float btnY = barY + barH + 74f;
        float btnH = Mathf.Clamp(sh * 0.08f, 38f, 56f);

        if (HasError)
        {
            GUI.Label(new Rect(cx, barY + barH + 56f, boxW, 48f), ErrorText, _bodyStyle);
            btnY = barY + barH + 112f;
            if (GUI.Button(new Rect(cx, btnY, boxW * 0.48f, btnH), "Thử lại", _btnStyle))
            {
                _retryRequested = true;
            }
            int lighter = TargetZoom > 2 ? 2 : 1;
            string lightLabel = lighter == 1 ? "Dùng bản nhẹ x1 (7.9 MB)" : "Dùng bản nhẹ x2 (28 MB)";
            if (TargetZoom > 1 && GUI.Button(new Rect(cx + boxW * 0.52f, btnY, boxW * 0.48f, btnH), lightLabel, _btnStyle))
            {
                _switchZoomRequested = lighter;
            }
        }
        else if (TargetZoom > 2)
        {
            float halfW = boxW * 0.48f;
            if (GUI.Button(new Rect(cx + (boxW - halfW) * 0.5f, btnY, halfW, btnH), "Chuyển sang gói nhẹ x2 (28 MB)", _btnStyle))
            {
                _switchZoomRequested = 2;
            }
        }
    }
}
