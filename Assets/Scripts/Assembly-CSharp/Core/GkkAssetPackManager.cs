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
///   2. Shared custom pack (custom-assets.gkkpak): bg_hd + fly_sword frames & config.
///   3. Dedicated VFX pack (custom-vfx.gkkpak): all CustomVfxRenderer assets (custom_vfx/* — thần thú, lồng đèn, hào quang, danh hiệu...).
/// Checks tiny assets-manifest.json on boot so updating any VFX ONLY re-downloads custom-vfx.gkkpak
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
    private const string VFX_PACK_FILE = "custom-vfx.gkkpak";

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
    private static MountedPack MountedVfx;
    private static bool _manifestHasVfx = true;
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

    private static Texture2D _uiBgGradTex;
    private static Texture2D _uiCardTex;
    private static Texture2D _uiShadowTex;
    private static Texture2D _uiBorderTex;
    private static Texture2D _uiGoldTex;
    private static Texture2D _uiBarTrackTex;
    private static Texture2D _uiBarFillGradTex;
    private static Texture2D _uiBarShineTex;
    private static Texture2D _uiErrBgTex;
    private static Texture2D _uiErrBorderTex;
    private static Texture2D _uiBtnGoldTex;
    private static Texture2D _uiBtnGoldHoverTex;
    private static Texture2D _uiBtnSlateTex;
    private static Texture2D _uiBtnSlateHoverTex;
    private static Texture2D _uiBtnSlateBorderTex;
    private static Font _uiFontRegular;
    private static Font _uiFontBold;
    private static bool _uiFontsLoaded;
    private static GUIStyle _titleStyle;
    private static GUIStyle _subStyle;
    private static GUIStyle _pctStyle;
    private static GUIStyle _pctShadowStyle;
    private static GUIStyle _bodyStyle;
    private static GUIStyle _errStyle;
    private static GUIStyle _btnGoldStyle;
    private static GUIStyle _btnSlateStyle;

    // Compiled fallback defaults (exact byte-verified pruned assets-live baseline)
    private static void EnsureDefaultMeta()
    {
        if (LiveMeta.Count > 0) return;
        LiveMeta["x1"] = new PackMeta
        {
            File = "res-x1.gkkpak", Zoom = 1, Size = 7958151L,
            Sha256 = "eb63d8ee42b3064b7ca6e4512107e0be81227e15ec89896882c02f8a60a92c61",
            Url = RELEASE_BASE + "res-x1.gkkpak"
        };
        LiveMeta["x2"] = new PackMeta
        {
            File = "res-x2.gkkpak", Zoom = 2, Size = 27812435L,
            Sha256 = "5a6e1405981fe79989e881488198c5b00c3205a4bf3161efe4d11a72c3c4521e",
            Url = RELEASE_BASE + "res-x2.gkkpak"
        };
        LiveMeta["x3"] = new PackMeta
        {
            File = "res-x3.gkkpak", Zoom = 3, Size = 55484965L,
            Sha256 = "0e494dc8b92527542286b0ca220c24b699ff39f6be7fbddadfe727b564e2cc80",
            Url = RELEASE_BASE + "res-x3.gkkpak"
        };
        LiveMeta["x4"] = new PackMeta
        {
            File = "res-x4.gkkpak", Zoom = 4, Size = 86464997L,
            Sha256 = "920224d620cf135289a850bf173396e316c3ef64954ecab55590cb88569711a8",
            Url = RELEASE_BASE + "res-x4.gkkpak"
        };
        LiveMeta["custom"] = new PackMeta
        {
            File = CUSTOM_PACK_FILE, Zoom = 0, Size = 48009465L,
            Sha256 = "563b829912f32350e96b7bc2c0be96ebd66a28f5eafd06f50b8fff420bd58fa4",
            Url = RELEASE_BASE + CUSTOM_PACK_FILE
        };
        LiveMeta["vfx"] = new PackMeta
        {
            File = VFX_PACK_FILE, Zoom = 0, Size = 17231774L,
            Sha256 = "d8b24228fb4c28ec91af08d4bcc3c9f9d8219efe59e4b02ffd801613e513a632",
            Url = RELEASE_BASE + VFX_PACK_FILE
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
        bool sawVfx = false;
        string[] keys = { "x1", "x2", "x3", "x4", "custom", "vfx" };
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
                if (id == "vfx") sawVfx = true;
                parsed++;
            }
        }
        if (parsed >= 2)
        {
            _manifestHasVfx = sawVfx;
            return true;
        }
        return false;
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

    private static bool TryMountLocalVfxPack(bool allowUnverifiedLocal)
    {
        PackMeta meta = GetMeta("vfx");
        string packPath = Path.Combine(GetPacksDirectory(), meta.File);
        MountedPack mounted = OpenAndValidatePackFile(packPath, 0, meta.Size, meta.Sha256, allowUnverifiedLocal);
        if (mounted == null) return false;

        lock (SyncRoot)
        {
            if (MountedVfx != null)
            {
                MountedVfx.Dispose();
            }
            MountedVfx = mounted;
        }
        CustomVfxRenderer.ClearCache();
        Debug.Log("[GkkAssetPack] Mounted vfx pack (" + mounted.Entries.Count + " entries)");
        return true;
    }

    public static bool IsPackReady(int zoom)
    {
        bool baseOk = false;
        bool customOk = false;
        bool vfxOk = false;
        lock (SyncRoot)
        {
            baseOk = MountedByZoom.ContainsKey(zoom);
            customOk = (MountedCustom != null);
            vfxOk = (MountedVfx != null);
            if (baseOk) ActiveZoom = zoom;
        }
        if (!baseOk) baseOk = TryMountLocalBasePack(zoom, false);
        if (!customOk) customOk = TryMountLocalCustomPack(false);
        if (_manifestHasVfx)
        {
            if (!vfxOk) vfxOk = TryMountLocalVfxPack(false);
            return baseOk && customOk && vfxOk;
        }
        if (!vfxOk) TryMountLocalVfxPack(true);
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
            TryMountLocalVfxPack(true);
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

        // Download missing / updated packs (Base zoom pack, Custom pack, and Dedicated VFX pack)
        while (true)
        {
            TargetZoom = zoom;
            HasError = false;
            ErrorText = string.Empty;

            bool needBase = !TryMountLocalBasePack(zoom, false);
            bool needCustom = !TryMountLocalCustomPack(false);
            bool needVfx = _manifestHasVfx && !TryMountLocalVfxPack(false);
            if (!needBase && !needCustom && !needVfx)
            {
                break;
            }

            int totalSteps = (needBase ? 1 : 0) + (needCustom ? 1 : 0) + (needVfx ? 1 : 0);
            int curStep = 0;

            string failReason = string.Empty;
            bool switchedZoom = false;

            if (needBase)
            {
                curStep++;
                PackMeta baseMeta = GetMeta("x" + zoom);
                string stepPrefix = totalSteps > 1 ? ("[" + curStep + "/" + totalSteps + "] ") : string.Empty;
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
                curStep++;
                PackMeta customMeta = GetMeta("custom");
                string stepPrefix = totalSteps > 1 ? ("[" + curStep + "/" + totalSteps + "] ") : string.Empty;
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

            if (needVfx)
            {
                curStep++;
                PackMeta vfxMeta = GetMeta("vfx");
                string stepPrefix = totalSteps > 1 ? ("[" + curStep + "/" + totalSteps + "] ") : string.Empty;
                bool ok = false;
                yield return DownloadAndVerifyPack(
                    dir, vfxMeta, stepPrefix + "Đang cập nhật hiệu ứng GameKK",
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
                    ok = TryMountLocalVfxPack(false);
                    if (!ok && string.IsNullOrEmpty(failReason)) failReason = "Không thể mở gói hiệu ứng GameKK.";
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
            if (MountedVfx != null && string.Equals(MountedVfx.FilePath, filePath, StringComparison.OrdinalIgnoreCase))
            {
                MountedVfx.Dispose();
                MountedVfx = null;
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

    /// <summary>Loads raw bytes from custom-vfx.gkkpak (fallback custom-assets.gkkpak).</summary>
    public static byte[] LoadVfxBytes(string rawKey)
    {
        if (string.IsNullOrEmpty(rawKey)) return null;
        string key = rawKey.Replace('\\', '/').TrimStart('/');
        lock (SyncRoot)
        {
            byte[] data = null;
            if (MountedVfx != null)
            {
                data = ReadEntryBytesLocked(MountedVfx, key, out bool _);
            }
            if (data == null && MountedCustom != null)
            {
                data = ReadEntryBytesLocked(MountedCustom, key, out bool _);
            }
            return data;
        }
    }

    /// <summary>
    /// Decodes a texture directly from custom-vfx.gkkpak into a GPU-only Texture2D (RGBA32, mipChain=false,
    /// markNonReadable=true) WITHOUT inserting into HotKeepAlive/TexCache, so CustomVfxRenderer owns exact
    /// lazy-load and 60s Destroy() eviction lifecycle.
    /// </summary>
    public static Texture2D LoadVfxTextureDirect(string rawKey, bool readable = false)
    {
        string key = NormalizeKey(rawKey);
        if (string.IsNullOrEmpty(key)) return null;

        byte[] imgBytes = null;
        lock (SyncRoot)
        {
            if (MountedVfx != null)
            {
                imgBytes = ReadEntryBytesLocked(MountedVfx, key, out bool _);
            }
            if (imgBytes == null && MountedCustom != null)
            {
                imgBytes = ReadEntryBytesLocked(MountedCustom, key, out bool _);
            }
        }
        if (imgBytes == null || imgBytes.Length == 0) return null;

        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!ImageConversion.LoadImage(tex, imgBytes, !readable))
        {
            UnityEngine.Object.Destroy(tex);
            return null;
        }
        tex.name = "vfx:" + key;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        return tex;
    }

    /// <summary>Lists all keys inside custom-vfx.gkkpak (plus any legacy custom_vfx keys in custom-assets.gkkpak).</summary>
    public static List<string> ListVfxKeys(string prefix)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(prefix)) return result;
        string norm = prefix.Replace('\\', '/').TrimStart('/');
        HashSet<string> seen = null;
        lock (SyncRoot)
        {
            if (MountedVfx != null && MountedVfx.Entries != null)
            {
                foreach (string k in MountedVfx.Entries.Keys)
                {
                    if (k.StartsWith(norm, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(k);
                        if (seen == null) seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        seen.Add(k);
                    }
                }
            }
            if (MountedCustom != null && MountedCustom.Entries != null)
            {
                foreach (string k in MountedCustom.Entries.Keys)
                {
                    if (k.StartsWith(norm, StringComparison.OrdinalIgnoreCase) && (seen == null || !seen.Contains(k)))
                    {
                        result.Add(k);
                    }
                }
            }
        }
        return result;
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
            if (MountedVfx != null)
            {
                MountedVfx.Dispose();
                MountedVfx = null;
            }
            TexCache.Clear();
            HotKeepAlive.Clear();
            ActiveZoom = 0;
        }
        CustomVfxRenderer.ClearCache();
    }

    private static Texture2D MakeSolidTex(Color c)
    {
        var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        t.hideFlags = HideFlags.HideAndDontSave;
        t.SetPixel(0, 0, c);
        t.Apply(false, true);
        return t;
    }

    private static Texture2D MakeVerticalGradTex(Color top, Color bottom, int height)
    {
        var t = new Texture2D(1, height, TextureFormat.RGBA32, false);
        t.hideFlags = HideFlags.HideAndDontSave;
        t.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < height; y++)
        {
            float frac = (float)y / (float)(height - 1);
            // Unity Texture2D y=0 is bottom, y=height-1 is top
            t.SetPixel(0, y, Color.Lerp(bottom, top, frac));
        }
        t.Apply(false, true);
        return t;
    }

    private static Texture2D MakeHorizontalGradTex(Color left, Color right, int width)
    {
        var t = new Texture2D(width, 1, TextureFormat.RGBA32, false);
        t.hideFlags = HideFlags.HideAndDontSave;
        t.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < width; x++)
        {
            float frac = (float)x / (float)(width - 1);
            t.SetPixel(x, 0, Color.Lerp(left, right, frac));
        }
        t.Apply(false, true);
        return t;
    }

    private static void DrawBorderBox(float x, float y, float w, float h, float bw, Texture2D borderTex)
    {
        GUI.DrawTexture(new Rect(x, y, w, bw), borderTex);
        GUI.DrawTexture(new Rect(x, y + h - bw, w, bw), borderTex);
        GUI.DrawTexture(new Rect(x, y, bw, h), borderTex);
        GUI.DrawTexture(new Rect(x + w - bw, y, bw, h), borderTex);
    }

    private static void EnsureGuiStyles(int titleSize, int subSize, int bodySize, int btnSize)
    {
        if (!_uiFontsLoaded)
        {
            _uiFontsLoaded = true;
            _uiFontRegular = Resources.Load<Font>("res/x2/normalFont1");
            _uiFontBold = Resources.Load<Font>("res/x2/normalFont3");
            if (_uiFontBold == null) _uiFontBold = _uiFontRegular;
            if (_uiFontRegular == null) _uiFontRegular = _uiFontBold;
        }

        if (_uiBgGradTex == null) _uiBgGradTex = MakeVerticalGradTex(new Color(0.045f, 0.065f, 0.110f, 1f), new Color(0.085f, 0.120f, 0.195f, 1f), 64);
        if (_uiCardTex == null) _uiCardTex = MakeVerticalGradTex(new Color(0.085f, 0.115f, 0.175f, 0.98f), new Color(0.060f, 0.082f, 0.130f, 0.98f), 32);
        if (_uiShadowTex == null) _uiShadowTex = MakeSolidTex(new Color(0f, 0f, 0f, 0.48f));
        if (_uiBorderTex == null) _uiBorderTex = MakeSolidTex(new Color(0.78f, 0.60f, 0.24f, 0.50f));
        if (_uiGoldTex == null) _uiGoldTex = MakeHorizontalGradTex(new Color(0.74f, 0.52f, 0.14f, 0.85f), new Color(0.96f, 0.80f, 0.36f, 0.95f), 32);
        if (_uiBarTrackTex == null) _uiBarTrackTex = MakeSolidTex(new Color(0.04f, 0.06f, 0.10f, 1f));
        if (_uiBarFillGradTex == null) _uiBarFillGradTex = MakeHorizontalGradTex(new Color(0.78f, 0.51f, 0.12f, 1f), new Color(0.98f, 0.78f, 0.28f, 1f), 64);
        if (_uiBarShineTex == null) _uiBarShineTex = MakeSolidTex(new Color(1f, 0.98f, 0.88f, 0.22f));
        if (_uiErrBgTex == null) _uiErrBgTex = MakeSolidTex(new Color(0.55f, 0.12f, 0.16f, 0.28f));
        if (_uiErrBorderTex == null) _uiErrBorderTex = MakeSolidTex(new Color(0.92f, 0.35f, 0.38f, 0.75f));
        if (_uiBtnGoldTex == null) _uiBtnGoldTex = MakeVerticalGradTex(new Color(0.92f, 0.71f, 0.24f, 1f), new Color(0.76f, 0.54f, 0.14f, 1f), 24);
        if (_uiBtnGoldHoverTex == null) _uiBtnGoldHoverTex = MakeVerticalGradTex(new Color(0.98f, 0.79f, 0.34f, 1f), new Color(0.84f, 0.62f, 0.18f, 1f), 24);
        if (_uiBtnSlateTex == null) _uiBtnSlateTex = MakeVerticalGradTex(new Color(0.14f, 0.19f, 0.29f, 1f), new Color(0.10f, 0.14f, 0.22f, 1f), 24);
        if (_uiBtnSlateHoverTex == null) _uiBtnSlateHoverTex = MakeVerticalGradTex(new Color(0.19f, 0.26f, 0.39f, 1f), new Color(0.14f, 0.19f, 0.30f, 1f), 24);
        if (_uiBtnSlateBorderTex == null) _uiBtnSlateBorderTex = MakeSolidTex(new Color(0.45f, 0.56f, 0.74f, 0.55f));

        if (_titleStyle == null)
        {
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontBold != null) _titleStyle.font = _uiFontBold;
            _titleStyle.normal.textColor = new Color(0.98f, 0.84f, 0.44f, 1f);
        }
        _titleStyle.fontSize = titleSize;

        if (_subStyle == null)
        {
            _subStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Normal,
                wordWrap = false,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontRegular != null) _subStyle.font = _uiFontRegular;
            _subStyle.normal.textColor = new Color(0.68f, 0.76f, 0.88f, 1f);
        }
        _subStyle.fontSize = subSize;

        if (_pctStyle == null)
        {
            _pctStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontBold != null) _pctStyle.font = _uiFontBold;
            _pctStyle.normal.textColor = Color.white;
        }
        _pctStyle.fontSize = bodySize;

        if (_pctShadowStyle == null)
        {
            _pctShadowStyle = new GUIStyle(_pctStyle);
            _pctShadowStyle.normal.textColor = new Color(0f, 0f, 0f, 0.72f);
        }
        _pctShadowStyle.fontSize = bodySize;

        if (_bodyStyle == null)
        {
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Normal,
                wordWrap = true,
                padding = new RectOffset(4, 4, 2, 2),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontRegular != null) _bodyStyle.font = _uiFontRegular;
            _bodyStyle.normal.textColor = new Color(0.88f, 0.92f, 0.98f, 1f);
        }
        _bodyStyle.fontSize = bodySize;

        if (_errStyle == null)
        {
            _errStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Normal,
                wordWrap = true,
                padding = new RectOffset(10, 10, 6, 6),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontRegular != null) _errStyle.font = _uiFontRegular;
            _errStyle.normal.textColor = new Color(1.00f, 0.76f, 0.78f, 1f);
        }
        _errStyle.fontSize = Mathf.Max(11, bodySize - 1);

        if (_btnGoldStyle == null)
        {
            _btnGoldStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                padding = new RectOffset(8, 8, 4, 4),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontBold != null) _btnGoldStyle.font = _uiFontBold;
            _btnGoldStyle.normal.background = _uiBtnGoldTex;
            _btnGoldStyle.hover.background = _uiBtnGoldHoverTex;
            _btnGoldStyle.active.background = _uiBtnGoldTex;
            _btnGoldStyle.normal.textColor = new Color(0.07f, 0.09f, 0.14f, 1f);
            _btnGoldStyle.hover.textColor = new Color(0.05f, 0.07f, 0.10f, 1f);
            _btnGoldStyle.active.textColor = new Color(0.05f, 0.07f, 0.10f, 1f);
        }
        _btnGoldStyle.fontSize = btnSize;

        if (_btnSlateStyle == null)
        {
            _btnSlateStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                padding = new RectOffset(8, 8, 4, 4),
                margin = new RectOffset(0, 0, 0, 0)
            };
            if (_uiFontBold != null) _btnSlateStyle.font = _uiFontBold;
            _btnSlateStyle.normal.background = _uiBtnSlateTex;
            _btnSlateStyle.hover.background = _uiBtnSlateHoverTex;
            _btnSlateStyle.active.background = _uiBtnSlateTex;
            _btnSlateStyle.normal.textColor = new Color(0.92f, 0.95f, 1.00f, 1f);
            _btnSlateStyle.hover.textColor = Color.white;
            _btnSlateStyle.active.textColor = Color.white;
        }
        _btnSlateStyle.fontSize = btnSize;
    }

    public static void DrawDownloadOverlay()
    {
        if (!IsDownloading) return;

        float sw = Screen.width;
        float sh = Screen.height;
        float minDim = Mathf.Min(sw, sh);

        // Generous responsive card width so labels and buttons NEVER clip on Android/iOS/PC
        float cardW = Mathf.Clamp(sw * 0.86f, 300f, Mathf.Min(sw - 32f, minDim * 1.18f));
        float padX = Mathf.Clamp(cardW * 0.055f, 16f, 44f);
        float padY = Mathf.Clamp(minDim * 0.042f, 16f, 36f);
        float innerW = cardW - padX * 2f;

        int titleSize = Mathf.Clamp(Mathf.RoundToInt(Mathf.Min(minDim * 0.046f, cardW * 0.052f)), 18, 40);
        int subSize   = Mathf.Clamp(Mathf.RoundToInt(titleSize * 0.58f), 13, 24);
        int bodySize  = Mathf.Clamp(Mathf.RoundToInt(titleSize * 0.54f), 12, 22);
        int btnSize   = Mathf.Clamp(Mathf.RoundToInt(titleSize * 0.52f), 12, 21);

        EnsureGuiStyles(titleSize, subSize, bodySize, btnSize);

        float titleH  = titleSize * 1.35f;
        float subH    = subSize * 1.50f;
        float gapSm   = Mathf.Clamp(minDim * 0.014f, 6f, 14f);
        float gapMd   = Mathf.Clamp(minDim * 0.026f, 12f, 24f);
        float barH    = Mathf.Clamp(bodySize * 1.75f, 26f, 42f);
        float statusH = bodySize * 2.75f;
        float errH    = HasError ? (bodySize * 2.90f) : 0f;
        bool showLightSwitch = (!HasError && TargetZoom > 2);
        bool showButtons = HasError || showLightSwitch;
        float btnH    = Mathf.Clamp(btnSize * 2.35f, 36f, 56f);

        // Compute exact dynamic card height so every element has clean breathing room & 0 overlap
        float cardH = padY * 2f + titleH + gapSm * 0.5f + subH + gapMd + barH + gapSm + statusH;
        if (HasError) cardH += gapSm + errH;
        if (showButtons) cardH += gapMd + btnH;

        float cardX = (sw - cardW) * 0.5f;
        float cardY = (sh - cardH) * 0.5f;

        // 1. Deep night gradient backdrop
        GUI.DrawTexture(new Rect(0f, 0f, sw, sh), _uiBgGradTex);

        // 2. Card drop shadow, obsidian panel, antique gold border & top highlight accent
        GUI.DrawTexture(new Rect(cardX + 6f, cardY + 8f, cardW, cardH), _uiShadowTex);
        GUI.DrawTexture(new Rect(cardX, cardY, cardW, cardH), _uiCardTex);
        DrawBorderBox(cardX, cardY, cardW, cardH, 1.5f, _uiBorderTex);
        GUI.DrawTexture(new Rect(cardX + 1.5f, cardY + 1.5f, cardW - 3f, 3.5f), _uiGoldTex);

        float ix = cardX + padX;
        float y = cardY + padY;

        // 3. Brand title & zoom subtitle
        GUI.Label(new Rect(ix, y, innerW, titleH), "GAMEKK", _titleStyle);
        y += titleH + gapSm * 0.5f;

        GUI.Label(new Rect(ix, y, innerW, subH), "Chuẩn bị dữ liệu trò chơi - Độ nét x" + TargetZoom, _subStyle);
        y += subH + gapMd;

        // 4. Sleek golden progress bar with track border, gradient fill & drop-shadowed %
        float p01 = Mathf.Clamp01(Progress);
        GUI.DrawTexture(new Rect(ix, y, innerW, barH), _uiBarTrackTex);
        if (p01 > 0.002f)
        {
            float fillW = Mathf.Max(4f, (innerW - 2f) * p01);
            GUI.DrawTexture(new Rect(ix + 1f, y + 1f, fillW, barH - 2f), _uiBarFillGradTex);
            GUI.DrawTexture(new Rect(ix + 1f, y + 1f, fillW, (barH - 2f) * 0.42f), _uiBarShineTex);
        }
        DrawBorderBox(ix, y, innerW, barH, 1.5f, _uiBorderTex);

        string pctText = Mathf.RoundToInt(p01 * 100f) + "%";
        GUI.Label(new Rect(ix + 1f, y + 1f, innerW, barH), pctText, _pctShadowStyle);
        GUI.Label(new Rect(ix, y, innerW, barH), pctText, _pctStyle);
        y += barH + gapSm;

        // 5. Status line (full card inner width, generous 2-line box)
        GUI.Label(new Rect(ix, y, innerW, statusH), StatusText, _bodyStyle);
        y += statusH;

        // 6. Error callout banner (if any)
        if (HasError)
        {
            y += gapSm;
            GUI.DrawTexture(new Rect(ix, y, innerW, errH), _uiErrBgTex);
            DrawBorderBox(ix, y, innerW, errH, 1f, _uiErrBorderTex);
            GUI.Label(new Rect(ix, y, innerW, errH), ErrorText, _errStyle);
            y += errH;
        }

        // 7. Action buttons (custom clean obsidian/gold buttons — never cut off!)
        if (HasError)
        {
            y += gapMd;
            if (TargetZoom > 1)
            {
                int lighter = TargetZoom > 2 ? 2 : 1;
                PackMeta lightMeta = GetMeta("x" + lighter);
                string lightLabel = "Bản nhẹ x" + lighter + " (" + (lightMeta.Size / 1048576f).ToString("0.0") + " MB)";
                float gapBtn = 14f;
                float retryW = (innerW - gapBtn) * 0.42f;
                float lightW = (innerW - gapBtn) * 0.58f;

                if (GUI.Button(new Rect(ix, y, retryW, btnH), "Thử lại", _btnGoldStyle))
                {
                    _retryRequested = true;
                }
                DrawBorderBox(ix, y, retryW, btnH, 1f, _uiGoldTex);

                float lx = ix + retryW + gapBtn;
                if (GUI.Button(new Rect(lx, y, lightW, btnH), lightLabel, _btnSlateStyle))
                {
                    _switchZoomRequested = lighter;
                }
                DrawBorderBox(lx, y, lightW, btnH, 1f, _uiBtnSlateBorderTex);
            }
            else
            {
                float retryW = innerW * 0.56f;
                float rx = ix + (innerW - retryW) * 0.5f;
                if (GUI.Button(new Rect(rx, y, retryW, btnH), "Thử lại", _btnGoldStyle))
                {
                    _retryRequested = true;
                }
                DrawBorderBox(rx, y, retryW, btnH, 1f, _uiGoldTex);
            }
        }
        else if (showLightSwitch)
        {
            y += gapMd;
            PackMeta x2Meta = GetMeta("x2");
            float swBtnW = innerW * 0.72f;
            float sx = ix + (innerW - swBtnW) * 0.5f;
            string label = "Chuyển bản nhẹ x2 (" + (x2Meta.Size / 1048576f).ToString("0.0") + " MB)";
            if (GUI.Button(new Rect(sx, y, swBtnW, btnH), label, _btnSlateStyle))
            {
                _switchZoomRequested = 2;
            }
            DrawBorderBox(sx, y, swBtnW, btnH, 1f, _uiBtnSlateBorderTex);
        }
    }
}
