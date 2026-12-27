using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Unified, data-driven Custom VFX player for GameKK (Android APK / PC / iOS).
/// Reads multi-page atlases (HD 1.00x + SD 0.50x) or loose PNG frame sequences directly from custom-vfx.gkkpak
/// (AssetsData/custom_vfx/). Zero APK rebuilds required to add or tune future VFX:
///   - custom_vfx/eff_<id>/vfx.json  : Overrides DataSkillEff (addEffect / cmd 125) — thần thú, lồng đèn, hào quang, danh hiệu...
///   - custom_vfx/part_<id>/vfx.json : Overrides Char PartEff (ID_NAME, ID_RANK, ID_SUSAN, ID_PP, ID_MAT_NA, ID_HORSE...)
///   - custom_vfx/auto_<id>/vfx.json : Overrides EffectAuto (cmd 122) — hiệu ứng bản đồ / sự kiện.
///
/// Memory & Performance guarantees:
///   - Lazy-loads atlas pages only when an entity with that VFX renders on screen.
///   - Decodes PNG straight into GPU-only RGBA32 textures (mipChain=false, markNonReadable=true -> 4 B/px, 0 CPU copy).
///   - Shared static texture pool across all characters AND all PC X6 tabs.
///   - Automatically destroys unused GPU textures after 60 seconds of inactivity (returns to 0 MB VRAM).
///   - Exact wall-clock frame timing (Time.realtimeSinceStartup) independent of 30/60/90/120 FPS & FixedUpdate ticks.
///   - 1 batched GPU draw call per active layer via GkkQuadBatcher.
/// </summary>
public static class CustomVfxRenderer
{
    private const string VFX_ROOT_PREFIX = "custom_vfx/";
    private const float IDLE_EVICT_SECONDS = 60f;
    private const float EVICT_CHECK_INTERVAL = 5f;
    private const int HD_MIN_RAM_MB = 3500;

    [Serializable]
    private sealed class VfxFrameDto
    {
        public int p = -1; // Atlas page index; < 0 = empty/transparent frame
        public int x;      // Atlas pixel X (top-left origin)
        public int y;      // Atlas pixel Y (top-left origin)
        public int w;      // Atlas pixel width
        public int h;      // Atlas pixel height
        public int sx;     // Source canvas pixel X
        public int sy;     // Source canvas pixel Y
        public int sw;     // Source canvas pixel width
        public int sh;     // Source canvas pixel height
    }

    [Serializable]
    private sealed class VfxTierDto
    {
        public float pixelScale = 1f;
        public string[] pages;
        public VfxFrameDto[] frames;
    }

    [Serializable]
    private sealed class VfxManifestDto
    {
        public int version = 1;
        public int id;
        public string kind = "eff";
        public string layer = "bottom";       // "bottom", "top", or "both"
        public string anchorMode = "feet";    // "feet", "head", "overhead", "mount"
        public int canvasW;
        public int canvasH;
        public float anchorX;
        public float anchorY;
        public float scale = 0.25f;
        public float offsetX;
        public float offsetY;
        public float fps = 25f;
        public int frameMs = 40;
        public int frameCount;
        public bool loop = true;
        public bool mirrorWithChar;
        public bool phaseByEntity;
        public float alpha = 1f;
        public float bobAmp;
        public float bobFreq;

        // Primary layer atlas tiers (used for "bottom" or "top", and bottom pass of "both")
        public VfxTierDto hd;
        public VfxTierDto sd;

        // Optional foreground layer atlas tiers (used for top pass when layer == "both")
        public VfxTierDto topHd;
        public VfxTierDto topSd;

        // Optional simple loose-frame lists (PNG keys relative to folder, e.g. ["f_0", "f_1"])
        public string[] looseBottom;
        public string[] looseTop;
    }

    private enum LayerMode
    {
        Bottom = 0,
        Top = 1,
        Both = 2
    }

    private enum AnchorMode
    {
        Feet = 0,
        Head = 1,
        Overhead = 2,
        Mount = 3
    }

    private sealed class LoadedAtlasGroup
    {
        public VfxTierDto Tier;
        public Texture2D[] Pages;
        public bool IsHd;
    }

    private sealed class VfxAsset
    {
        public string FolderPrefix; // e.g. "custom_vfx/eff_32/"
        public VfxManifestDto Manifest;
        public LayerMode Layer;
        public AnchorMode Anchor;
        public float EffectiveFrameMs;
        public float LoopMs;
        public int FrameCount;
        public Color Tint;

        public LoadedAtlasGroup PrimaryAtlas;
        public LoadedAtlasGroup TopAtlas;
        public Texture2D[] LooseBottomTex;
        public Texture2D[] LooseTopTex;

        public bool TexturesLoaded;
        public bool LoadedAsHd;
        public float LastUsedTime;

        public void ReleaseTextures()
        {
            DestroyArray(PrimaryAtlas != null ? PrimaryAtlas.Pages : null);
            PrimaryAtlas = null;
            DestroyArray(TopAtlas != null ? TopAtlas.Pages : null);
            TopAtlas = null;
            DestroyArray(LooseBottomTex);
            LooseBottomTex = null;
            DestroyArray(LooseTopTex);
            LooseTopTex = null;
            TexturesLoaded = false;
        }
    }

    private static bool _indexBuilt;
    private static readonly Dictionary<int, string> _effFolders = new Dictionary<int, string>();
    private static readonly Dictionary<int, string> _partFolders = new Dictionary<int, string>();
    private static readonly Dictionary<int, string> _autoFolders = new Dictionary<int, string>();
    private static readonly Dictionary<string, VfxAsset> _assets = new Dictionary<string, VfxAsset>(StringComparer.OrdinalIgnoreCase);
    private static float _nextEvictCheckTime;

    public static void ClearCache()
    {
        foreach (var kv in _assets)
        {
            kv.Value?.ReleaseTextures();
        }
        _assets.Clear();
        _effFolders.Clear();
        _partFolders.Clear();
        _autoFolders.Clear();
        _indexBuilt = false;
    }

    private static void EnsureIndexBuilt()
    {
        if (_indexBuilt) return;
        _indexBuilt = true;

        _effFolders.Clear();
        _partFolders.Clear();
        _autoFolders.Clear();

        List<string> keys = GkkAssetPackManager.ListVfxKeys(VFX_ROOT_PREFIX);
        if (keys == null || keys.Count == 0) return;

        for (int i = 0; i < keys.Count; i++)
        {
            string k = keys[i];
            if (!k.EndsWith("/vfx.json", StringComparison.OrdinalIgnoreCase)) continue;
            if (k.Length <= VFX_ROOT_PREFIX.Length + 9) continue;

            // Extract subfolder name between "custom_vfx/" and "/vfx.json"
            string folder = k.Substring(VFX_ROOT_PREFIX.Length, k.Length - VFX_ROOT_PREFIX.Length - 9);
            if (folder.IndexOf('/') >= 0) continue; // Only direct child folders: eff_<id>, part_<id>, auto_<id>

            string fullPrefix = VFX_ROOT_PREFIX + folder + "/";
            if (TryParsePrefixedId(folder, "eff_", out int effId))
            {
                _effFolders[effId] = fullPrefix;
            }
            else if (TryParsePrefixedId(folder, "part_", out int partId))
            {
                _partFolders[partId] = fullPrefix;
            }
            else if (TryParsePrefixedId(folder, "auto_", out int autoId))
            {
                _autoFolders[autoId] = fullPrefix;
            }
        }
    }

    private static bool TryParsePrefixedId(string name, string prefix, out int id)
    {
        id = -1;
        if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
        return int.TryParse(name.Substring(prefix.Length), out id) && id >= 0;
    }

    public static bool HasEffectOverride(int effectId)
    {
        EnsureIndexBuilt();
        return _effFolders.ContainsKey(effectId);
    }

    public static bool HasPartOverride(int partId)
    {
        EnsureIndexBuilt();
        return _partFolders.ContainsKey(partId);
    }

    public static bool HasAutoOverride(int autoId)
    {
        EnsureIndexBuilt();
        return _autoFolders.ContainsKey(autoId);
    }

    /// <summary>Returns loop duration in ms (or 0 if not a custom effect).</summary>
    public static float GetEffectLoopMs(int effectId)
    {
        EnsureIndexBuilt();
        if (!_effFolders.TryGetValue(effectId, out string prefix)) return 0f;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset != null ? asset.LoopMs : 0f;
    }

    /// <summary>Returns loop duration in ms for a custom EffectAuto override (or 0 if not overridden).</summary>
    public static float GetAutoLoopMs(int autoId)
    {
        EnsureIndexBuilt();
        if (!_autoFolders.TryGetValue(autoId, out string prefix)) return 0f;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset != null ? asset.LoopMs : 0f;
    }

    /// <summary>Returns whether this custom effect loops forever.</summary>
    public static bool IsEffectLooping(int effectId)
    {
        EnsureIndexBuilt();
        if (!_effFolders.TryGetValue(effectId, out string prefix)) return true;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset == null || asset.Manifest.loop;
    }

    public static bool TryPaintEffect(
        mGraphics g,
        DataSkillEff eff,
        int cx,
        int cy,
        int dyOverhead,
        int dir,
        int charHeight,
        int dyHorse,
        bool isTopPass)
    {
        if (eff == null) return false;
        EnsureIndexBuilt();
        if (!_effFolders.TryGetValue(eff.idEff, out string prefix)) return false;
        if (eff.wait) return true;

        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null) return false;

        if (eff.customStartTime < 0f)
        {
            eff.customStartTime = Time.realtimeSinceStartup;
        }

        // Check whether this asset draws in the requested Z-pass (still return true to suppress legacy renderer)
        if (!ShouldDrawInPass(asset.Layer, isTopPass))
        {
            asset.LastUsedTime = Time.realtimeSinceStartup;
            return true;
        }

        float now = Time.realtimeSinceStartup;
        if (!EnsureTexturesReady(asset, now)) return true;

        int frameIdx = ComputeFrameIndex(asset, now - eff.customStartTime, eff.GetHashCode());
        if (frameIdx < 0) return true;

        float ax = cx;
        float ay = ResolveAnchorY(asset.Anchor, cy, dyOverhead, charHeight, dyHorse, eff.isHead);
        bool flipX = asset.Manifest.mirrorWithChar && (dir != 1);

        PaintAssetFrame(g, asset, frameIdx, ax, ay, flipX, isTopPass, now, eff.GetHashCode());
        return true;
    }

    public static bool TryPaintPart(
        mGraphics g,
        int partId,
        int x,
        int y,
        int rotale,
        bool isTopPass)
    {
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return false;

        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null) return false;

        if (!ShouldDrawInPass(asset.Layer, isTopPass))
        {
            asset.LastUsedTime = Time.realtimeSinceStartup;
            return true;
        }

        float now = Time.realtimeSinceStartup;
        if (!EnsureTexturesReady(asset, now)) return true;

        int frameIdx = ComputeFrameIndex(asset, now, partId);
        if (frameIdx < 0) return true;

        bool flipX = asset.Manifest.mirrorWithChar && (rotale == 2 || rotale == 6);
        PaintAssetFrame(g, asset, frameIdx, x, y, flipX, isTopPass, now, partId);
        return true;
    }

    public static bool TryPaintAuto(
        mGraphics g,
        int autoId,
        int x,
        int y,
        int dir,
        float startTime)
    {
        EnsureIndexBuilt();
        if (!_autoFolders.TryGetValue(autoId, out string prefix)) return false;

        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null) return false;

        float now = Time.realtimeSinceStartup;
        if (!EnsureTexturesReady(asset, now)) return true;

        int seed = (x * 397) ^ y ^ autoId;
        float elapsed = (startTime >= 0f) ? (now - startTime) : now;
        int frameIdx = ComputeFrameIndex(asset, elapsed, seed);
        if (frameIdx < 0) return true;

        bool flipX = asset.Manifest.mirrorWithChar && (dir <= 0);
        if (asset.Layer == LayerMode.Both)
        {
            PaintAssetFrame(g, asset, frameIdx, x, y, flipX, false, now, seed);
            PaintAssetFrame(g, asset, frameIdx, x, y, flipX, true, now, seed);
        }
        else
        {
            PaintAssetFrame(g, asset, frameIdx, x, y, flipX, asset.Layer == LayerMode.Top, now, seed);
        }
        return true;
    }

    public static void TickEviction()
    {
        if (_assets.Count == 0) return;
        float now = Time.realtimeSinceStartup;
        if (now < _nextEvictCheckTime) return;
        _nextEvictCheckTime = now + EVICT_CHECK_INTERVAL;

        foreach (var kv in _assets)
        {
            VfxAsset asset = kv.Value;
            if (asset != null && asset.TexturesLoaded && (now - asset.LastUsedTime) > IDLE_EVICT_SECONDS)
            {
                asset.ReleaseTextures();
            }
        }
    }

    private static bool ShouldDrawInPass(LayerMode layer, bool isTopPass)
    {
        if (layer == LayerMode.Both) return true;
        return isTopPass ? (layer == LayerMode.Top) : (layer == LayerMode.Bottom);
    }

    private static float ResolveAnchorY(AnchorMode mode, int cy, int dyOverhead, int charHeight, int dyHorse, bool serverIsHead)
    {
        switch (mode)
        {
            case AnchorMode.Head:
                return cy - (charHeight > 0 ? charHeight : 32);
            case AnchorMode.Overhead:
            {
                int oh = (dyOverhead < 0) ? dyOverhead : -(charHeight > 0 ? (charHeight + 16) : 48);
                return cy + oh;
            }
            case AnchorMode.Mount:
                return cy - dyHorse;
            case AnchorMode.Feet:
            default:
                return serverIsHead ? (cy + dyOverhead + 4) : cy;
        }
    }

    private static bool ShouldUseHdTier()
    {
        if (GameCanvas.lowGraphic) return false;
        if (mGraphics.zoomLevel < 3) return false;
        int ramMb = SystemInfo.systemMemorySize;
        if (ramMb > 0 && ramMb < HD_MIN_RAM_MB) return false;
        return true;
    }

    private static VfxAsset GetOrParseManifest(string folderPrefix)
    {
        if (_assets.TryGetValue(folderPrefix, out VfxAsset existing))
        {
            return existing;
        }

        byte[] raw = GkkAssetPackManager.LoadVfxBytes(folderPrefix + "vfx.json");
        if (raw == null || raw.Length == 0)
        {
            _assets[folderPrefix] = null;
            return null;
        }

        VfxManifestDto dto = null;
        try
        {
            string json = Encoding.UTF8.GetString(raw);
            dto = JsonUtility.FromJson<VfxManifestDto>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[CustomVfx] Failed parsing " + folderPrefix + "vfx.json: " + e.Message);
        }

        if (dto == null)
        {
            _assets[folderPrefix] = null;
            return null;
        }

        int frameCount = dto.frameCount;
        if (frameCount <= 0)
        {
            if (dto.hd != null && dto.hd.frames != null && dto.hd.frames.Length > 0) frameCount = dto.hd.frames.Length;
            else if (dto.sd != null && dto.sd.frames != null && dto.sd.frames.Length > 0) frameCount = dto.sd.frames.Length;
            else if (dto.looseBottom != null && dto.looseBottom.Length > 0) frameCount = dto.looseBottom.Length;
            else if (dto.looseTop != null && dto.looseTop.Length > 0) frameCount = dto.looseTop.Length;
            else frameCount = 1;
        }

        float frameMs = dto.frameMs > 0
            ? (float)dto.frameMs
            : (dto.fps > 0.01f ? (1000f / dto.fps) : 40f);

        LayerMode lm = LayerMode.Bottom;
        if (!string.IsNullOrEmpty(dto.layer))
        {
            if (string.Equals(dto.layer, "top", StringComparison.OrdinalIgnoreCase)) lm = LayerMode.Top;
            else if (string.Equals(dto.layer, "both", StringComparison.OrdinalIgnoreCase)) lm = LayerMode.Both;
        }

        AnchorMode am = AnchorMode.Feet;
        if (!string.IsNullOrEmpty(dto.anchorMode))
        {
            if (string.Equals(dto.anchorMode, "head", StringComparison.OrdinalIgnoreCase)) am = AnchorMode.Head;
            else if (string.Equals(dto.anchorMode, "overhead", StringComparison.OrdinalIgnoreCase)) am = AnchorMode.Overhead;
            else if (string.Equals(dto.anchorMode, "mount", StringComparison.OrdinalIgnoreCase)) am = AnchorMode.Mount;
        }

        float a = Mathf.Clamp01(dto.alpha <= 0f ? 1f : dto.alpha);
        if (dto.scale <= 0f) dto.scale = 0.25f;

        VfxAsset asset = new VfxAsset
        {
            FolderPrefix = folderPrefix,
            Manifest = dto,
            Layer = lm,
            Anchor = am,
            EffectiveFrameMs = frameMs,
            LoopMs = frameMs * frameCount,
            FrameCount = frameCount,
            Tint = new Color(1f, 1f, 1f, a),
            LastUsedTime = Time.realtimeSinceStartup
        };
        _assets[folderPrefix] = asset;
        return asset;
    }

    private static bool EnsureTexturesReady(VfxAsset asset, float now)
    {
        asset.LastUsedTime = now;
        bool wantHd = ShouldUseHdTier();
        if (asset.TexturesLoaded && asset.LoadedAsHd == wantHd)
        {
            return true;
        }

        // Release previous tier textures if switching between HD and SD at runtime
        if (asset.TexturesLoaded)
        {
            asset.ReleaseTextures();
        }

        VfxManifestDto m = asset.Manifest;

        // Primary atlas (HD or SD)
        asset.PrimaryAtlas = LoadAtlasGroup(asset.FolderPrefix, m.hd, m.sd, wantHd);

        // Optional secondary foreground atlas (when layer == "both")
        if (asset.Layer == LayerMode.Both && (m.topHd != null || m.topSd != null))
        {
            asset.TopAtlas = LoadAtlasGroup(asset.FolderPrefix, m.topHd, m.topSd, wantHd);
        }

        // Optional simple loose PNG frames
        if (m.looseBottom != null && m.looseBottom.Length > 0)
        {
            asset.LooseBottomTex = LoadLooseArray(asset.FolderPrefix, m.looseBottom);
        }
        if (m.looseTop != null && m.looseTop.Length > 0)
        {
            asset.LooseTopTex = LoadLooseArray(asset.FolderPrefix, m.looseTop);
        }

        asset.TexturesLoaded = true;
        asset.LoadedAsHd = wantHd;
        return true;
    }

    private static LoadedAtlasGroup LoadAtlasGroup(string folderPrefix, VfxTierDto hd, VfxTierDto sd, bool wantHd)
    {
        bool hasHd = (hd != null && hd.pages != null && hd.pages.Length > 0 && hd.frames != null && hd.frames.Length > 0);
        bool hasSd = (sd != null && sd.pages != null && sd.pages.Length > 0 && sd.frames != null && sd.frames.Length > 0);
        if (!hasHd && !hasSd) return null;

        bool pickHd = wantHd ? hasHd : !hasSd;
        VfxTierDto chosen = pickHd ? hd : sd;

        Texture2D[] pages = new Texture2D[chosen.pages.Length];
        for (int i = 0; i < chosen.pages.Length; i++)
        {
            string key = folderPrefix + chosen.pages[i];
            pages[i] = GkkAssetPackManager.LoadVfxTextureDirect(key, false);
        }

        return new LoadedAtlasGroup
        {
            Tier = chosen,
            Pages = pages,
            IsHd = pickHd
        };
    }

    private static Texture2D[] LoadLooseArray(string folderPrefix, string[] names)
    {
        Texture2D[] arr = new Texture2D[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            if (string.IsNullOrEmpty(names[i])) continue;
            arr[i] = GkkAssetPackManager.LoadVfxTextureDirect(folderPrefix + names[i], false);
        }
        return arr;
    }

    private static int ComputeFrameIndex(VfxAsset asset, float elapsedSec, int entitySeed)
    {
        if (asset.FrameCount <= 1) return 0;
        float elapsedMs = Mathf.Max(0f, elapsedSec * 1000f);
        if (asset.Manifest.phaseByEntity)
        {
            elapsedMs += ((entitySeed & 15) * 137f);
        }

        if (asset.Manifest.loop)
        {
            float loopMs = asset.LoopMs;
            if (loopMs <= 0f) return 0;
            float inLoop = elapsedMs % loopMs;
            int idx = Mathf.FloorToInt(inLoop / asset.EffectiveFrameMs);
            if (idx < 0) idx = 0;
            if (idx >= asset.FrameCount) idx = asset.FrameCount - 1;
            return idx;
        }
        else
        {
            int idx = Mathf.FloorToInt(elapsedMs / asset.EffectiveFrameMs);
            if (idx < 0) return 0;
            if (idx >= asset.FrameCount) return -1; // One-shot finished
            return idx;
        }
    }

    private static void PaintAssetFrame(
        mGraphics g,
        VfxAsset asset,
        int frameIdx,
        float anchorWorldX,
        float anchorWorldY,
        bool flipX,
        bool isTopPass,
        float now,
        int entitySeed)
    {
        VfxManifestDto m = asset.Manifest;
        float bobY = (m.bobAmp > 0.001f && m.bobFreq > 0.001f)
            ? Mathf.Sin(now * m.bobFreq + (entitySeed & 7)) * m.bobAmp
            : 0f;

        // 1. Try Atlas rendering first
        LoadedAtlasGroup group = (asset.Layer == LayerMode.Both && isTopPass)
            ? asset.TopAtlas
            : asset.PrimaryAtlas;

        if (group != null && group.Tier != null && group.Tier.frames != null && group.Pages != null)
        {
            if (frameIdx >= 0 && frameIdx < group.Tier.frames.Length)
            {
                VfxFrameDto f = group.Tier.frames[frameIdx];
                if (f == null || f.p < 0 || f.p >= group.Pages.Length || f.w <= 0 || f.h <= 0)
                {
                    return; // Transparent / empty frame (e.g. 000, 122-124)
                }

                Texture2D tex = group.Pages[f.p];
                if (tex == null || tex.width <= 0 || tex.height <= 0) return;

                float s = m.scale;
                float srcW = (f.sw > 0) ? f.sw : (f.w / Mathf.Max(0.01f, group.Tier.pixelScale));
                float srcH = (f.sh > 0) ? f.sh : (f.h / Mathf.Max(0.01f, group.Tier.pixelScale));

                float destW = srcW * s;
                float destH = srcH * s;
                float destX = flipX
                    ? (anchorWorldX - m.offsetX - (f.sx - m.anchorX + srcW) * s)
                    : (anchorWorldX + m.offsetX + (f.sx - m.anchorX) * s);
                float destY = anchorWorldY + m.offsetY + bobY + (f.sy - m.anchorY) * s;

                float texW = tex.width;
                float texH = tex.height;
                float u0 = f.x / texW;
                float uSpan = f.w / texW;
                float v0 = (texH - (f.y + f.h)) / texH;
                float vSpan = f.h / texH;

                g.drawTextureRegionUV(tex, destX, destY, destW, destH, u0, v0, uSpan, vSpan, flipX, asset.Tint);
                return;
            }
        }

        // 2. Fallback to simple loose-frame PNG rendering (for quick titles/lanterns/auras)
        Texture2D[] loose = isTopPass ? asset.LooseTopTex : asset.LooseBottomTex;
        if (loose == null || loose.Length == 0)
        {
            if (asset.Layer != LayerMode.Both)
            {
                loose = (asset.LooseBottomTex != null && asset.LooseBottomTex.Length > 0)
                    ? asset.LooseBottomTex
                    : asset.LooseTopTex;
            }
        }
        if (loose == null || loose.Length == 0) return;

        Texture2D lTex = loose[frameIdx % loose.Length];
        if (lTex == null || lTex.width <= 0 || lTex.height <= 0) return;

        float ls = m.scale;
        float lw = lTex.width * ls;
        float lh = lTex.height * ls;
        float lx = flipX
            ? (anchorWorldX - m.offsetX - (lTex.width - m.anchorX) * ls)
            : (anchorWorldX + m.offsetX - m.anchorX * ls);
        float ly = anchorWorldY + m.offsetY + bobY - m.anchorY * ls;

        g.drawTextureRegionUV(lTex, lx, ly, lw, lh, 0f, 0f, 1f, 1f, flipX, asset.Tint);
    }

    private static void DestroyArray(Texture2D[] arr)
    {
        if (arr == null) return;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] != null)
            {
                UnityEngine.Object.Destroy(arr[i]);
                arr[i] = null;
            }
        }
    }
}
