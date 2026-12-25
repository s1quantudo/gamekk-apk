using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Manages unified dynamic .gkkpak asset packs from GitHub (s1quantudo/gamekk-releases, tag: assets-live):
///   1. Base zoom pack (res-x1.gkkpak .. res-x4.gkkpak): core sprites (legacy replaced map BGs pruned).
///   2. Shared custom pack (custom-assets.gkkpak): all GameKK custom graphics (bg_hd, fly_sword frames + config, custom_vfx).
/// Checks tiny assets-manifest.json on boot so updating any custom asset ONLY re-downloads custom-assets.gkkpak (~7 MB)
/// with zero APK/PC/iOS rebuild required.
/// </summary>
public static class GkkAssetPackManager
{
    private const uint PACK_MAGIC = 0x504B4B47; // "GKKP" little-endian
    private const uint PACK_VERSION = 1;
    private const int HOT_CACHE_LIMIT = 256;
    private static readonly string MANIFEST_URL = "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-live/assets-manifest.json";
    private static readonly string RELEASE_BASE = "https://github.com/s1quantudo/gamekk-releases/releases/download/assets-live/";
    private const string CACHED_MANIFEST_FILE = "assets-manifest.cached.json";
    private const string CUSTOM_PACK_FILE = "custom-assets.gkkpak";

    private struct PackEntry
    {
        public long Offset;
        public int Length;
        public byte Flags;
        public bool IsReadable => (Flags & 1) != 0;
    }

    private sealed class PackMeta
    {
        public string File;
        public int Zoom;
        public long Size;
        public string Sha256;
        public string Url;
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
    private static MountedPack MountedCustom;
    private static readonly Dictionary<string, WeakReference<Texture2D>> TexCache = new Dictionary<string, WeakReference<Texture2D>>(StringComparer.OrdinalIgnoreCase);
    private static readonly Queue<Texture2D> HotKeepAlive = new Queue<Texture2D>();
    private static int ActiveZoom = 0;

    // Live manifest entries (keyed by "x1".."x4" and "custom")
    private static readonly Dictionary<string, PackMeta> LiveMeta = new Dictionary<string, PackMeta>(StringComparer.OrdinalIgnoreCase);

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

    // Compiled fallback defaults (exact pruned assets-live baseline if offline on first boot)
    private static void EnsureDefaultMeta()
    {
        if (LiveMeta.Count > 0) return;
        LiveMeta["x1"] = new PackMeta
        {
            File = "res-x1.gkkpak", Zoom = 1, Size = 7966529L,
            Sha256 = "aa9d45371b837e8a381e2acecdf7c65477953d7e36fd721a1c65107c4055a716",
            Url = RELEASE_BASE + "res-x1.gkkpak"
        };
        LiveMeta["x2"] = new PackMeta
        {
            File = "res-x2.gkkpak", Zoom = 2, Size = 27821643L,
            Sha256 = "74d10297447b37eb511f03e7a36495afff65aeba4f2cfb31ea870253b09cc860",
            Url = RELEASE_BASE + "res-x2.gkkpak"
        };
        LiveMeta["x3"] = new PackMeta
        {
            File = "res-x3.gkkpak", Zoom = 3, Size = 55494349L,
            Sha256 = "d68da1c206cd88b818023fd18c50cb570a9257d362936fed133e5f554a4e2bb3",
            Url = RELEASE_BASE + "res-x3.gkkpak"
        };
        LiveMeta["x4"] = new PackMeta
        {
            File = "res-x4.gkkpak", Zoom = 4, Size = 86474345L,
            Sha256 = "97515a51d3dd68e38e0e0ae3679b692d4e9cb47c0fefc8bca82fefbb683ca33b",
            Url = RELEASE_BASE + "res-x4.gkkpak"
        };
        LiveMeta["custom"] = new PackMeta
        {
            File = CUSTOM_PACK_FILE, Zoom = 0, Size = 7289864L,
            Sha256 = "fb26cd02b88aee10bab8e83add7710edf7b082edbad3c444da56cdf2e17b6201",
            Url = RELEASE_BASE + CUSTOM_PACK_FILE
        };
    }

    private static PackMeta GetMeta(string id)
    {
        EnsureDefaultMeta();
        if (LiveMeta.TryGetValue(id, out PackMeta meta) && meta != null)
        {
            return meta;
        }
        return LiveMeta["x2"];
    }

    private static bool ParseManifestJson(string json)
    {
        if (string.IsNullOrEmpty(json)) return false;
        EnsureDefaultMeta();
        int parsed = 0;
        string[] keys = { "x1", "x2", "x3", "x4", "custom" };
        for (int i = 0; i < keys.Length; i++)
        {
            string id = keys[i];
            Match m = Regex.Match(json, "\"" + id + "\"\\s*:\\s*\\{([^}]*)\\}", RegexOptions.Singleline);
            if (!m.Success) continue;
            string block = m.Groups[1].Value;

            string file = ExtractJsonString(block, "file");
            long size = ExtractJsonLong(block, "size");
            string sha = ExtractJsonString(block, "sha256");
            string url = ExtractJsonString(block, "url");
            int zoom = (int)ExtractJsonLong(block, "zoom");

            if (!string.IsNullOrEmpty(file) && size > 0 && !string.IsNullOrEmpty(sha) && !string.IsNullOrEmpty(url))
            {
                LiveMeta[id] = new PackMeta
                {
                    File = file,
                    Zoom = zoom,
                    Size = size,
                    Sha256 = sha,
                    Url = url
                };
                parsed++;
            }
        }
        return parsed >= 2;
    }

    private static string ExtractJsonString(string block, string field)
    {
        Match m = Regex.Match(block, "\"" + field + "\"\\s*:\\s*\"([^\"]+)\"");
        return m.Success ? m.Groups[1].Value : string.Empty;
    }

    private static long ExtractJsonLong(string block, string field)
    {
        Match m = Regex.Match(block, "\"" + field + "\"\\s*:\\s*(\\d+)");
        if (m.Success && long.TryParse(m.Groups[1].Value, out long v)) return v;
        return 0L;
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

    private static MountedPack OpenAndValidatePackFile(string packPath, int expectedZoom, long expectedSize, string expectedSha, bool allowUnverifiedLocal)
    {
        if (!File.Exists(packPath)) return null;
        try
        {
            var fi = new FileInfo(packPath);
            if (!allowUnverifiedLocal)
            {
                if (fi.Length != expectedSize) return null;
                if (!CheckVerifiedMarker(packPath, expectedSize, expectedSha))
                {
                    string actualSha = ComputeSha256Hex(packPath);
                    if (!string.Equals(actualSha, expectedSha, StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.LogWarning("[GkkAssetPack] SHA-256 mismatch on " + Path.GetFileName(packPath) + ", will re-download.");
                        return null;
                    }
                    WriteVerifiedMarker(packPath, expectedSize, expectedSha);
                }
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
                if (magic != PACK_MAGIC || version != PACK_VERSION || packZoom != (uint)expectedZoom || tableOffset <= 24 || tableOffset >= fs.Length)
                {
                    fs.Dispose();
                    return null;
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

                return new MountedPack
                {
                    Zoom = expectedZoom,
                    FilePath = packPath,
                    Stream = fs,
                    Entries = entries
                };
            }
            catch
            {
                fs.Dispose();
                throw;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[GkkAssetPack] Failed to mount " + Path.GetFileName(packPath) + ": " + e.Message);
            return null;
        }
    }

    private static bool TryMountLocalBasePack(int zoom, bool allowUnverifiedLocal)
    {
        PackMeta meta = GetMeta("x" + zoom);
        string packPath = Path.Combine(GetPacksDirectory(), meta.File);
        MountedPack mounted = OpenAndValidatePackFile(packPath, zoom, meta.Size, meta.Sha256, allowUnverifiedLocal);
        if (mounted == null) return false;

        lock (SyncRoot)
        {
            if (MountedByZoom.TryGetValue(zoom, out MountedPack oldPack) && oldPack != null)
            {
                oldPack.Dispose();
            }
            MountedByZoom[zoom] = mounted;
            ActiveZoom = zoom;
        }
        Debug.Log("[GkkAssetPack] Mounted base x" + zoom + " (" + mounted.Entries.Count + " entries)");
        return true;
    }

    private static bool TryMountLocalCustomPack(bool allowUnverifiedLocal)
    {
        PackMeta meta = GetMeta("custom");
        string packPath = Path.Combine(GetPacksDirectory(), meta.File);
        MountedPack mounted = OpenAndValidatePackFile(packPath, 0, meta.Size, meta.Sha256, allowUnverifiedLocal);
        if (mounted == null) return false;

        lock (SyncRoot)
        {
            if (MountedCustom != null)
            {
                MountedCustom.Dispose();
            }
            MountedCustom = mounted;
            TexCache.Clear();
            HotKeepAlive.Clear();
        }
        MapBackgroundDirect.ClearCache();
        FlySwordVisuals.ClearCache();
        Debug.Log("[GkkAssetPack] Mounted custom pack (" + mounted.Entries.Count + " entries)");
        return true;
    }

    public static bool IsPackReady(int zoom)
    {
        bool baseOk = false;
        bool customOk = false;
        lock (SyncRoot)
        {
            baseOk = MountedByZoom.ContainsKey(zoom);
            customOk = (MountedCustom != null);
            if (baseOk) ActiveZoom = zoom;
        }
        if (!baseOk) baseOk = TryMountLocalBasePack(zoom, false);
        if (!customOk) customOk = TryMountLocalCustomPack(false);
        return baseOk && customOk;
    }

    public static IEnumerator EnsurePackReadyCoroutine(Action onReady)
    {
        ScaleGUI.initScaleGUI();
        int zoom = ResolveTargetZoom();
        string dir = GetPacksDirectory();
        try { Directory.CreateDirectory(dir); } catch { }

        EnsureDefaultMeta();
        string cachedManifestPath = Path.Combine(dir, CACHED_MANIFEST_FILE);
        try
        {
            if (File.Exists(cachedManifestPath))
            {
                ParseManifestJson(File.ReadAllText(cachedManifestPath, Encoding.UTF8));
            }
        }
        catch { }

        // Step 0: Check live manifest from GitHub (~1.3 KB, fast 10s timeout) so custom updates apply automatically
        TargetZoom = zoom;
        IsDownloading = true;
        HasError = false;
        Progress = 0f;
        StatusText = "Đang kiểm tra cập nhật dữ liệu đồ họa...";
        ErrorText = string.Empty;

        bool fetchedLiveManifest = false;
        string manifestReqUrl = MANIFEST_URL + "?t=" + DateTime.UtcNow.Ticks;
        using (var mReq = UnityWebRequest.Get(manifestReqUrl))
        {
            mReq.timeout = 10;
            var op = mReq.SendWebRequest();
            while (!op.isDone)
            {
                yield return null;
            }
            if (mReq.result == UnityWebRequest.Result.Success)
            {
                string body = mReq.downloadHandler != null ? mReq.downloadHandler.text : string.Empty;
                if (ParseManifestJson(body))
                {
                    fetchedLiveManifest = true;
                    try { File.WriteAllText(cachedManifestPath, body, Encoding.UTF8); } catch { }
                }
            }
            else
            {
                Debug.LogWarning("[GkkAssetPack] Live manifest check skipped: " + mReq.error);
            }
        }

        // Fast path: if both base pack + custom pack already match latest manifest on disk -> instant boot!
        if (IsPackReady(zoom))
        {
            LockInitialZoomIfUnset(zoom);
            IsDownloading = false;
            HasError = false;
            StatusText = string.Empty;
            ErrorText = string.Empty;
            onReady?.Invoke();
            yield break;
        }

        // Offline graceful fallback: if GitHub manifest failed AND valid local packs already exist on disk, mount them!
        if (!fetchedLiveManifest)
        {
            bool localBase = TryMountLocalBasePack(zoom, true);
            bool localCustom = TryMountLocalCustomPack(true);
            if (localBase && localCustom)
            {
                LockInitialZoomIfUnset(zoom);
                IsDownloading = false;
                HasError = false;
                StatusText = string.Empty;
                ErrorText = string.Empty;
                onReady?.Invoke();
                yield break;
            }
        }

        // Download missing / updated packs (Step 1: Base zoom pack, Step 2: Unified custom pack)
        while (true)
        {
            TargetZoom = zoom;
            HasError = false;
            ErrorText = string.Empty;

            bool needBase = !TryMountLocalBasePack(zoom, false);
            bool needCustom = !TryMountLocalCustomPack(false);
            if (!needBase && !needCustom)
            {
                break;
            }

            string failReason = string.Empty;
            bool switchedZoom = false;

            if (needBase)
            {
                PackMeta baseMeta = GetMeta("x" + zoom);
                string stepPrefix = needCustom ? "[1/2] " : string.Empty;
                bool ok = false;
                yield return DownloadAndVerifyPack(
                    dir, baseMeta, stepPrefix + "Đang tải dữ liệu gốc x" + zoom,
                    zoom,
                    (rOk, rErr, rSwitched, newZoom) =>
                    {
                        ok = rOk;
                        failReason = rErr;
                        switchedZoom = rSwitched;
                        if (rSwitched) zoom = newZoom;
                    });
                if (switchedZoom) continue;
                if (ok)
                {
                    ok = TryMountLocalBasePack(zoom, false);
                    if (!ok && string.IsNullOrEmpty(failReason)) failReason = "Không thể mở gói dữ liệu gốc x" + zoom + ".";
                }
                if (!ok)
                {
                    yield return WaitForRetryOrZoomSwitch(zoom, failReason, (newZoom) => zoom = newZoom);
                    continue;
                }
            }

            if (needCustom)
            {
                PackMeta customMeta = GetMeta("custom");
                string stepPrefix = needBase ? "[2/2] " : string.Empty;
                bool ok = false;
                yield return DownloadAndVerifyPack(
                    dir, customMeta, stepPrefix + "Đang cập nhật đồ họa GameKK",
                    zoom,
                    (rOk, rErr, rSwitched, newZoom) =>
                    {
                        ok = rOk;
                        failReason = rErr;
                        switchedZoom = rSwitched;
                        if (rSwitched) zoom = newZoom;
                    });
                if (switchedZoom) continue;
                if (ok)
                {
                    ok = TryMountLocalCustomPack(false);
                    if (!ok && string.IsNullOrEmpty(failReason)) failReason = "Không thể mở gói đồ họa tùy biến.";
                }
                if (!ok)
                {
                    yield return WaitForRetryOrZoomSwitch(zoom, failReason, (newZoom) => zoom = newZoom);
                    continue;
                }
            }

            break;
        }

        LockInitialZoomIfUnset(zoom);
        IsDownloading = false;
        HasError = false;
        StatusText = string.Empty;
        ErrorText = string.Empty;
        onReady?.Invoke();
    }

    private static IEnumerator DownloadAndVerifyPack(
        string dir, PackMeta meta, string label, int currentZoom,
        Action<bool, string, bool, int> onComplete)
    {
        TotalBytes = meta.Size;
        DownloadedBytes = 0;
        Progress = 0f;
        HasError = false;
        ErrorText = string.Empty;
        StatusText = label + "...";

        string finalPath = Path.Combine(dir, meta.File);
        string tmpPath = finalPath + ".tmp";
        try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }

        bool downloadOk = false;
        string failReason = string.Empty;

        string reqUrl = meta.Url + "?v=" + meta.Sha256.Substring(0, Math.Min(8, meta.Sha256.Length));
        using (var req = UnityWebRequest.Get(reqUrl))
        {
            req.downloadHandler = new DownloadHandlerFile(tmpPath) { removeFileOnAbort = true };
            req.timeout = 0;
            var op = req.SendWebRequest();

            float lastTime = Time.realtimeSinceStartup;
            ulong lastBytes = 0;
            float speedBps = 0f;

            while (!op.isDone)
            {
                if (_switchZoomRequested >= 1 && _switchZoomRequested <= 4 && _switchZoomRequested != currentZoom)
                {
                    req.Abort();
                    break;
                }

                ulong recv = req.downloadedBytes;
                DownloadedBytes = (long)recv;
                Progress = meta.Size > 0 ? Mathf.Clamp01((float)recv / meta.Size) : op.progress;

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
                StatusText = label + ": "
                    + (DownloadedBytes / 1048576f).ToString("0.0") + " / "
                    + (meta.Size / 1048576f).ToString("0.0") + " MB (" + speedStr + ")";

                yield return null;
            }

            if (_switchZoomRequested >= 1 && _switchZoomRequested <= 4 && _switchZoomRequested != currentZoom)
            {
                int nextZoom = _switchZoomRequested;
                _switchZoomRequested = 0;
                RMS.saveRMSInt("lastZoomlevel", nextZoom);
                PlayerPrefs.Save();
                try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
                onComplete(false, string.Empty, true, nextZoom);
                yield break;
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
            StatusText = "Đang xác thực " + meta.File + "...";
            Progress = 1f;
            yield return null;

            bool verified = false;
            try
            {
                var fi = new FileInfo(tmpPath);
                if (fi.Exists && fi.Length == meta.Size)
                {
                    string actualSha = ComputeSha256Hex(tmpPath);
                    if (string.Equals(actualSha, meta.Sha256, StringComparison.OrdinalIgnoreCase))
                    {
                        // Close any previously mounted handle on this file before replacing it on Windows
                        ReleaseMountedHandleForFile(finalPath);
                        if (File.Exists(finalPath)) File.Delete(finalPath);
                        File.Move(tmpPath, finalPath);
                        WriteVerifiedMarker(finalPath, meta.Size, meta.Sha256);
                        verified = true;
                    }
                    else
                    {
                        failReason = "Dữ liệu tải xuống bị lỗi kiểm tra SHA-256.";
                    }
                }
                else
                {
                    failReason = "Kích thước gói tải xuống không khớp (" + (fi.Exists ? fi.Length : 0) + " / " + meta.Size + ").";
                }
            }
            catch (Exception e)
            {
                failReason = "Lỗi lưu gói dữ liệu: " + e.Message;
            }

            if (!verified)
            {
                try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
            }
            onComplete(verified, failReason, false, currentZoom);
            yield break;
        }

        try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
        onComplete(false, failReason, false, currentZoom);
    }

    private static void ReleaseMountedHandleForFile(string filePath)
    {
        lock (SyncRoot)
        {
            if (MountedCustom != null && string.Equals(MountedCustom.FilePath, filePath, StringComparison.OrdinalIgnoreCase))
            {
                MountedCustom.Dispose();
                MountedCustom = null;
            }
            int removeZoom = -1;
            foreach (var kv in MountedByZoom)
            {
                if (kv.Value != null && string.Equals(kv.Value.FilePath, filePath, StringComparison.OrdinalIgnoreCase))
                {
                    kv.Value.Dispose();
                    removeZoom = kv.Key;
                    break;
                }
            }
            if (removeZoom >= 0) MountedByZoom.Remove(removeZoom);
        }
    }

    private static IEnumerator WaitForRetryOrZoomSwitch(int currentZoom, string failReason, Action<int> onZoomChanged)
    {
        HasError = true;
        ErrorText = string.IsNullOrEmpty(failReason) ? "Không thể tải gói đồ họa." : failReason;
        StatusText = "Tải dữ liệu thất bại.";
        _retryRequested = false;

        while (!_retryRequested && _switchZoomRequested == 0)
        {
            yield return null;
        }

        if (_switchZoomRequested >= 1 && _switchZoomRequested <= 4)
        {
            int nextZoom = _switchZoomRequested;
            _switchZoomRequested = 0;
            RMS.saveRMSInt("lastZoomlevel", nextZoom);
            PlayerPrefs.Save();
            onZoomChanged?.Invoke(nextZoom);
        }
        _retryRequested = false;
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
        if (s.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || s.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
        {
            s = s.Substring(0, s.Length - 4);
        }
        else if (s.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            s = s.Substring(0, s.Length - 5);
        }
        return s;
    }

    private static int ExtractZoomFromKey(string key)
    {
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

    private static byte[] ReadEntryBytesLocked(MountedPack pack, string key, out bool isReadable)
    {
        isReadable = false;
        if (pack == null || pack.Stream == null || pack.Entries == null) return null;
        if (!pack.Entries.TryGetValue(key, out PackEntry entry)) return null;

        byte[] data = new byte[entry.Length];
        pack.Stream.Position = entry.Offset;
        int readTotal = 0;
        while (readTotal < entry.Length)
        {
            int r = pack.Stream.Read(data, readTotal, entry.Length - readTotal);
            if (r <= 0) break;
            readTotal += r;
        }
        if (readTotal != entry.Length) return null;
        isReadable = entry.IsReadable;
        return data;
    }

    /// <summary>Loads a core texture from res-x1..x4.gkkpak (falls back to custom-assets.gkkpak if present).</summary>
    public static Texture2D LoadTexture(string filename)
    {
        string key = NormalizeKey(filename);
        if (string.IsNullOrEmpty(key)) return null;

        byte[] imgBytes = null;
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

            if (pack != null)
            {
                imgBytes = ReadEntryBytesLocked(pack, key, out isReadable);
            }
            if (imgBytes == null && MountedCustom != null)
            {
                imgBytes = ReadEntryBytesLocked(MountedCustom, key, out isReadable);
            }
        }

        if (imgBytes == null) return null;
        return DecodeAndCacheTexture(key, imgBytes, isReadable);
    }

    /// <summary>Loads a custom texture from custom-assets.gkkpak (e.g. "bg_hd/bg_0", "fly_sword/0/fly_0").</summary>
    public static Texture2D LoadCustomTexture(string rawKey, bool readable = false)
    {
        string key = NormalizeKey(rawKey);
        if (string.IsNullOrEmpty(key)) return null;
        string cacheKey = "custom:" + key;

        byte[] imgBytes = null;
        lock (SyncRoot)
        {
            if (TexCache.TryGetValue(cacheKey, out WeakReference<Texture2D> weak) &&
                weak != null && weak.TryGetTarget(out Texture2D cached) && cached != null)
            {
                return cached;
            }
            if (MountedCustom != null)
            {
                imgBytes = ReadEntryBytesLocked(MountedCustom, key, out bool _);
            }
        }

        if (imgBytes == null) return null;
        return DecodeAndCacheTexture(cacheKey, imgBytes, readable);
    }

    /// <summary>Loads raw bytes from custom-assets.gkkpak (e.g. "fly_sword/config.json").</summary>
    public static byte[] LoadCustomBytes(string rawKey)
    {
        if (string.IsNullOrEmpty(rawKey)) return null;
        string key = rawKey.Replace('\\', '/').TrimStart('/');
        lock (SyncRoot)
        {
            if (MountedCustom == null) return null;
            return ReadEntryBytesLocked(MountedCustom, key, out bool _);
        }
    }

    /// <summary>Lists all keys inside custom-assets.gkkpak starting with prefix (e.g. "fly_sword/0/").</summary>
    public static List<string> ListCustomKeys(string prefix)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(prefix)) return result;
        string norm = prefix.Replace('\\', '/').TrimStart('/');
        lock (SyncRoot)
        {
            if (MountedCustom == null || MountedCustom.Entries == null) return result;
            foreach (string k in MountedCustom.Entries.Keys)
            {
                if (k.StartsWith(norm, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(k);
                }
            }
        }
        return result;
    }

    private static Texture2D DecodeAndCacheTexture(string cacheKey, byte[] imgBytes, bool isReadable)
    {
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!ImageConversion.LoadImage(tex, imgBytes, !isReadable))
        {
            UnityEngine.Object.Destroy(tex);
            return null;
        }
        tex.name = cacheKey;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        lock (SyncRoot)
        {
            TexCache[cacheKey] = new WeakReference<Texture2D>(tex);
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
            if (MountedCustom != null)
            {
                MountedCustom.Dispose();
                MountedCustom = null;
            }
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
            PackMeta lightMeta = GetMeta("x" + lighter);
            string lightLabel = "Dùng bản nhẹ x" + lighter + " (" + (lightMeta.Size / 1048576f).ToString("0.0") + " MB)";
            if (TargetZoom > 1 && GUI.Button(new Rect(cx + boxW * 0.52f, btnY, boxW * 0.48f, btnH), lightLabel, _btnStyle))
            {
                _switchZoomRequested = lighter;
            }
        }
        else if (TargetZoom > 2)
        {
            PackMeta x2Meta = GetMeta("x2");
            float halfW = boxW * 0.48f;
            if (GUI.Button(new Rect(cx + (boxW - halfW) * 0.5f, btnY, halfW, btnH),
                "Chuyển sang gói nhẹ x2 (" + (x2Meta.Size / 1048576f).ToString("0.0") + " MB)", _btnStyle))
            {
                _switchZoomRequested = 2;
            }
        }
    }
}
