using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Unified, data-driven Custom VFX & Mount renderer for GameKK (Android APK / PC / iOS).
/// Reads directly from custom-vfx.gkkpak (AssetsData/custom_vfx/):
///   - custom_vfx/eff_<id>/vfx.json  : Overrides DataSkillEff (addEffect / cmd 125)
///   - custom_vfx/part_<id>/vfx.json : Overrides Char PartEff (ID_NAME, ID_RANK, ID_SUSAN, ID_PP, ID_MAT_NA, ID_HORSE...)
///   - custom_vfx/auto_<id>/vfx.json : Overrides EffectAuto (cmd 122)
///
/// Supports BOTH:
///   1. v1 multi-page trimmed atlases (hd/sd/topHd/topSd) & loose PNG sequences (looseBottom/looseTop)
///   2. v2 multi-layer architecture usable across mounts, pets, wings, titles, skills & map effects:
///      - mountPart (state-aware idle/run/jump/fall grid sheets + saddle rider offsets)
///      - layers[] (multi-layer grid/sheet overlays with Additive or Alpha blend + idle/run scale lerp)
///      - particles[] (world-space or local-space 2D sprite-atlas particle emitters with rotation & fade)
///
/// Memory & Performance guarantees:
///   - Lazy-loads textures only when rendered; GPU-only RGBA32 (mipChain=false, markNonReadable=true).
///   - Shared static texture pool across all characters AND all multi-tab instances; per-tab/entity particle isolation.
///   - Automatically evicts idle GPU textures after 60s and idle particle runtimes after 5s.
///   - Exact wall-clock timing (Time.realtimeSinceStartup), batched via GkkQuadBatcher (Alpha + Additive).
/// </summary>
public static class CustomVfxRenderer
{
    private const string VFX_ROOT_PREFIX = "custom_vfx/";
    private const float IDLE_EVICT_SECONDS = 60f;
    private const float ENTITY_IDLE_EVICT_SECONDS = 5f;
    private const float EVICT_CHECK_INTERVAL = 5f;
    private const int HD_MIN_RAM_MB = 3500;
    private const float TELEPORT_RESET_DIST_SQ = 180f * 180f;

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
    private sealed class VfxSheetAnimDto
    {
        public string sheet;
        public int cols = 1;
        public int rows = 1;
        public int cellWidth;
        public int cellHeight;
        public int frameCount;
        public float fps = 12f;
        public string blend = "alpha";
    }

    [Serializable]
    private sealed class VfxMountPartDto
    {
        public string pivot = "bottom_center";
        public float scale = 0.34f;
        public float anchorX = -1f;
        public float anchorY = -1f;
        public float offsetX;
        public float offsetY;
        public int riderOffsetX;
        public int riderOffsetY = 32;
        public int riderOffsetXRun;
        public int riderOffsetYRun = 34;
        public int riderCfIdle;
        public int riderCfRun;
        public string bodyLayer = "bottom"; // "bottom" (behind rider) or "top" (in front of rider)
        public VfxSheetAnimDto idle;
        public VfxSheetAnimDto run;
        public VfxSheetAnimDto jump;
        public VfxSheetAnimDto fall;
    }

    [Serializable]
    private sealed class VfxLayerDto
    {
        public string name;
        public string layer = "bottom"; // "bottom" or "top"
        public string blend = "alpha";  // "additive" or "alpha"
        public string sheet;
        public string fallbackAlphaSheet;
        public int cols = 1;
        public int rows = 1;
        public int cellWidth;
        public int cellHeight;
        public int frameCount;
        public float fps = 18f;
        public float scale = 0.34f;
        public float scaleIdle = 1f;
        public float scaleRun = 1f;
        public float offsetX;
        public float offsetY;
        public float offsetXRun;
        public float offsetYRun;
        public bool hasRunOffset;
        public bool flipWithMount = true;
        public float alpha = 1f;
    }

    [Serializable]
    private sealed class VfxRange2Dto
    {
        public float[] x;
        public float[] y;
    }

    [Serializable]
    private sealed class VfxParticleDto
    {
        public string name;
        public string layer = "top";      // "bottom" or "top"
        public string blend = "additive"; // "additive" or "alpha"
        public string atlas;
        public string fallbackAlphaAtlas;
        public int cols = 1;
        public int rows = 1;
        public int cellSize = 256;
        public int[] spriteIndices;
        public float baseSize = 28f;
        public float spawnOffsetX;
        public float spawnOffsetY = -24f;
        public float spawnSpreadX = 28f;
        public float spawnSpreadY = 18f;
        public float emissionRateIdle = 8f;
        public float emissionRateRun = 24f;
        public float[] lifetime;
        public VfxRange2Dto velocityIdle;
        public VfxRange2Dto velocityRun;
        public float[] rotationSpeed;
        public float[] sizeOverLife;
        public float[] alphaFade;
        public bool worldSpace = true;
        public bool flipVelocityWithDir = true;
        public int maxParticles = 64;
    }

    [Serializable]
    private sealed class VfxManifestDto
    {
        public int version = 1;
        public int id;
        public string name;
        public string kind = "eff";
        public string layer = "bottom";       // "bottom", "top", or "both"
        public string blend = "alpha";        // "alpha" or "additive" (for v1 primary/loose)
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

        // v1 primary/foreground atlas tiers
        public VfxTierDto hd;
        public VfxTierDto sd;
        public VfxTierDto topHd;
        public VfxTierDto topSd;

        // v1 simple loose-frame lists
        public string[] looseBottom;
        public string[] looseTop;

        // v2 state-aware mount body + multi-layer sheets + 2D sprite particle emitters
        public VfxMountPartDto mountPart;
        public VfxLayerDto[] layers;
        public VfxParticleDto[] particles;

        // v3 pure-C# Spine 3.8 skeleton (mount, pet, aura, skill VFX, decor)
        public SpineVfxRenderer.VfxSpineDto spine;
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

    private sealed class LoadedSheetAnim
    {
        public VfxSheetAnimDto Dto;
        public Texture2D Tex;
        public int Cols;
        public int Rows;
        public int CellW;
        public int CellH;
        public int FrameCount;
        public float Fps;
        public bool Additive;
    }

    private sealed class LoadedOverlayLayer
    {
        public VfxLayerDto Dto;
        public Texture2D Tex;
        public bool IsTop;
        public bool Additive;
        public int Cols;
        public int Rows;
        public int CellW;
        public int CellH;
        public int FrameCount;
        public float Fps;
        public float BaseScale;
        public float ScaleIdle;
        public float ScaleRun;
        public float Alpha;
    }

    private sealed class LoadedParticleDef
    {
        public VfxParticleDto Dto;
        public Texture2D Tex;
        public bool IsTop;
        public bool Additive;
        public int Cols;
        public int Rows;
        public int[] SpriteIndices;
        public float BaseSize;
        public float LifeMin;
        public float LifeMax;
        public float VelIdleXMin, VelIdleXMax, VelIdleYMin, VelIdleYMax;
        public float VelRunXMin, VelRunXMax, VelRunYMin, VelRunYMax;
        public float RotMin, RotMax;
        public float SizeStart, SizeEnd;
        public float AlphaStart, AlphaEnd;
        public int MaxParticles;
    }

    private struct LiveParticle
    {
        public bool Active;
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Age;
        public float Lifetime;
        public float Angle;
        public float AngularVel;
        public int SpriteIdx;
        public bool FlipX;
    }

    private sealed class EmitterRuntime
    {
        public LiveParticle[] Pool;
        public float EmitAccumulator;
        public int Cursor;
    }

    private sealed class EntityVfxRuntime
    {
        public float LastTickTime;
        public float LastSeenTime;
        public float LastAnchorX;
        public float LastAnchorY;
        public bool HasAnchor;
        public float RunBlend;
        public uint RngState;
        public EmitterRuntime[] Emitters;
    }

    private struct EntityRuntimeKey : IEquatable<EntityRuntimeKey>
    {
        public int TabId;
        public int EntityId;
        public string FolderPrefix;

        public bool Equals(EntityRuntimeKey other)
        {
            return TabId == other.TabId
                && EntityId == other.EntityId
                && string.Equals(FolderPrefix, other.FolderPrefix, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object obj)
        {
            return obj is EntityRuntimeKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int h = TabId * 397 ^ EntityId;
                h = (h * 397) ^ (FolderPrefix != null ? StringComparer.OrdinalIgnoreCase.GetHashCode(FolderPrefix) : 0);
                return h;
            }
        }
    }

    private sealed class VfxAsset
    {
        public string FolderPrefix;
        public string ManifestFile = "vfx.json";
        public VfxManifestDto Manifest;
        public LayerMode Layer;
        public AnchorMode Anchor;
        public bool PrimaryAdditive;
        public float EffectiveFrameMs;
        public float LoopMs;
        public int FrameCount;
        public Color Tint;

        // v1
        public LoadedAtlasGroup PrimaryAtlas;
        public LoadedAtlasGroup TopAtlas;
        public Texture2D[] LooseBottomTex;
        public Texture2D[] LooseTopTex;

        // v2
        public bool HasMountPart;
        public bool MountBodyOnTop;
        public LoadedSheetAnim MountIdle;
        public LoadedSheetAnim MountRun;
        public LoadedSheetAnim MountJump;
        public LoadedSheetAnim MountFall;
        public LoadedOverlayLayer[] OverlayLayers;
        public LoadedParticleDef[] ParticleDefs;

        // v3 Spine 3.8
        public bool HasSpine;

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

            DestroySheet(ref MountIdle);
            DestroySheet(ref MountRun);
            DestroySheet(ref MountJump);
            DestroySheet(ref MountFall);

            if (OverlayLayers != null)
            {
                for (int i = 0; i < OverlayLayers.Length; i++)
                {
                    if (OverlayLayers[i] != null && OverlayLayers[i].Tex != null)
                    {
                        UnityEngine.Object.Destroy(OverlayLayers[i].Tex);
                        OverlayLayers[i].Tex = null;
                    }
                }
                OverlayLayers = null;
            }

            if (ParticleDefs != null)
            {
                // Avoid double-destroying shared particle atlas textures
                HashSet<Texture2D> destroyed = new HashSet<Texture2D>();
                for (int i = 0; i < ParticleDefs.Length; i++)
                {
                    Texture2D pt = ParticleDefs[i] != null ? ParticleDefs[i].Tex : null;
                    if (pt != null && destroyed.Add(pt))
                    {
                        UnityEngine.Object.Destroy(pt);
                    }
                    if (ParticleDefs[i] != null) ParticleDefs[i].Tex = null;
                }
                ParticleDefs = null;
            }

            TexturesLoaded = false;
        }
    }

    private static bool _indexBuilt;
    private static readonly Dictionary<int, string> _effFolders = new Dictionary<int, string>();
    private static readonly Dictionary<int, string> _partFolders = new Dictionary<int, string>();
    private static readonly Dictionary<int, string> _autoFolders = new Dictionary<int, string>();
    private static readonly Dictionary<string, VfxAsset> _assets = new Dictionary<string, VfxAsset>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<EntityRuntimeKey, EntityVfxRuntime> _entityRuntimes = new Dictionary<EntityRuntimeKey, EntityVfxRuntime>(64);
    private static readonly List<EntityRuntimeKey> _evictRuntimes = new List<EntityRuntimeKey>(32);
    private static float _nextEvictCheckTime;

    public static void ClearCache()
    {
        foreach (var kv in _assets)
        {
            kv.Value?.ReleaseTextures();
        }
        _assets.Clear();
        _entityRuntimes.Clear();
        _effFolders.Clear();
        _partFolders.Clear();
        _autoFolders.Clear();
        _indexBuilt = false;
        SpineVfxRenderer.ClearCache();
        CharSpineRenderer.ClearCache();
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
            int suffixLen;
            bool isSpineFile = false;
            if (k.EndsWith("/spine.json", StringComparison.OrdinalIgnoreCase))
            {
                suffixLen = 11; // "/spine.json"
                isSpineFile = true;
            }
            else if (k.EndsWith("/vfx.json", StringComparison.OrdinalIgnoreCase))
            {
                suffixLen = 9; // "/vfx.json"
            }
            else
            {
                continue;
            }

            if (k.Length <= VFX_ROOT_PREFIX.Length + suffixLen) continue;

            string folder = k.Substring(VFX_ROOT_PREFIX.Length, k.Length - VFX_ROOT_PREFIX.Length - suffixLen);
            if (folder.IndexOf('/') >= 0) continue;

            // Prefix format: "custom_vfx/part_76/" (or with "|spine.json" tag when loaded from spine.json for old-client safety)
            string fullPrefix = VFX_ROOT_PREFIX + folder + "/";
            string entryRef = isSpineFile ? (fullPrefix + "|spine.json") : fullPrefix;

            if (TryParsePrefixedId(folder, "eff_", out int effId))
            {
                if (isSpineFile || !_effFolders.ContainsKey(effId)) _effFolders[effId] = entryRef;
            }
            else if (TryParsePrefixedId(folder, "part_", out int partId))
            {
                if (isSpineFile || !_partFolders.ContainsKey(partId)) _partFolders[partId] = entryRef;
            }
            else if (TryParsePrefixedId(folder, "auto_", out int autoId))
            {
                if (isSpineFile || !_autoFolders.ContainsKey(autoId)) _autoFolders[autoId] = entryRef;
            }
        }
    }

    private static bool TryParsePrefixedId(string name, string prefix, out int id)
    {
        id = -1;
        if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
        return int.TryParse(name.Substring(prefix.Length), out id) && id >= 0;
    }

    private static string NormalizeAssetKey(string folderPrefix, string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return null;
        string p = relativePath.Replace('\\', '/').TrimStart('/');
        if (p.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
        {
            p = p.Substring(0, p.Length - 4);
        }
        else if (p.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            p = p.Substring(0, p.Length - 5);
        }
        return folderPrefix + p;
    }

    private static bool IsAdditiveBlend(string blend)
    {
        return !string.IsNullOrEmpty(blend) && string.Equals(blend, "additive", StringComparison.OrdinalIgnoreCase);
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

    public static bool HasMountPartOverride(int partId)
    {
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return false;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset != null && (asset.HasMountPart || asset.HasSpine);
    }

    public static int GetMountDyHorse(int partId)
    {
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return 0;
        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null) return 0;
        if (asset.HasSpine && asset.Manifest.spine != null)
        {
            return SpineVfxRenderer.GetMountDyHorse(asset.Manifest.spine);
        }
        if (!asset.HasMountPart || asset.Manifest.mountPart == null) return 0;
        return asset.Manifest.mountPart.riderOffsetY;
    }

    public static bool TryGetMountRiderOffset(int partId, int cdir, bool isMoving, out int dx, out int dy, out int rideCf)
    {
        return TryGetMountRiderOffset(partId, cdir, isMoving ? SpineVfxRenderer.MOUNT_STATE_RUN : SpineVfxRenderer.MOUNT_STATE_IDLE, 0, out dx, out dy, out rideCf);
    }

    public static bool TryGetMountRiderOffset(int partId, int cdir, int mountState, int entityKey, out int dx, out int dy, out int rideCf)
    {
        dx = 0;
        dy = 0;
        rideCf = 0;
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return false;
        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null) return false;

        if (asset.HasSpine && asset.Manifest.spine != null)
        {
            return SpineVfxRenderer.TryGetMountRiderOffset(asset.FolderPrefix, asset.Manifest.spine, cdir, mountState, entityKey, out dx, out dy, out rideCf);
        }

        if (!asset.HasMountPart || asset.Manifest.mountPart == null) return false;

        bool isMoving = (mountState != SpineVfxRenderer.MOUNT_STATE_IDLE);
        VfxMountPartDto mp = asset.Manifest.mountPart;
        int rawDx = isMoving ? (mp.riderOffsetXRun != 0 ? mp.riderOffsetXRun : mp.riderOffsetX) : mp.riderOffsetX;
        dx = (cdir == 1) ? rawDx : -rawDx;
        dy = isMoving ? (mp.riderOffsetYRun > 0 ? mp.riderOffsetYRun : mp.riderOffsetY) : mp.riderOffsetY;
        rideCf = isMoving ? mp.riderCfRun : mp.riderCfIdle;
        return true;
    }

    public static bool TryGetMountSeatLogicalPos(
        int partId,
        int cx,
        int cy,
        int cdir,
        int entityKey,
        string preferredBoneName,
        out float seatLogicalX,
        out float seatLogicalY)
    {
        seatLogicalX = cx;
        seatLogicalY = cy;
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return false;
        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null || !asset.HasSpine || asset.Manifest.spine == null) return false;
        return SpineVfxRenderer.TryGetMountSeatLogicalPos(asset.FolderPrefix, asset.Manifest.spine, cx, cy, cdir, entityKey, preferredBoneName, out seatLogicalX, out seatLogicalY);
    }

    public static bool HasAutoOverride(int autoId)
    {
        EnsureIndexBuilt();
        return _autoFolders.ContainsKey(autoId);
    }

    public static float GetEffectLoopMs(int effectId)
    {
        EnsureIndexBuilt();
        if (!_effFolders.TryGetValue(effectId, out string prefix)) return 0f;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset != null ? asset.LoopMs : 0f;
    }

    public static float GetAutoLoopMs(int autoId)
    {
        EnsureIndexBuilt();
        if (!_autoFolders.TryGetValue(autoId, out string prefix)) return 0f;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset != null ? asset.LoopMs : 0f;
    }

    public static bool IsEffectLooping(int effectId)
    {
        EnsureIndexBuilt();
        if (!_effFolders.TryGetValue(effectId, out string prefix)) return true;
        VfxAsset asset = GetOrParseManifest(prefix);
        return asset == null || asset.Manifest.loop;
    }

    /// <summary>
    /// State-aware multi-layer mount renderer (called from Char.Paint.Extra in both Bottom and Top Z-passes).
    /// Renders:
    ///   - Bottom pass (behind rider): bottom particles -> bottom VFX layers -> mount body (if bodyLayer == "bottom")
    ///   - Top pass (in front of rider): mount body (if bodyLayer == "top") -> top VFX layers -> top particles
    /// </summary>
    public static bool TryPaintMount(
        mGraphics g,
        int partId,
        int cx,
        int cy,
        int cdir,
        bool isMoving,
        int entityKey,
        bool isTopPass)
    {
        return TryPaintMount(g, partId, cx, cy, cdir, isMoving ? SpineVfxRenderer.MOUNT_STATE_RUN : SpineVfxRenderer.MOUNT_STATE_IDLE, entityKey, isTopPass);
    }

    public static bool TryPaintMount(
        mGraphics g,
        int partId,
        int cx,
        int cy,
        int cdir,
        int mountState,
        int entityKey,
        bool isTopPass)
    {
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return false;

        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null || (!asset.HasMountPart && !asset.HasSpine)) return false;

        float now = Time.realtimeSinceStartup;
        bool isMoving = (mountState != SpineVfxRenderer.MOUNT_STATE_IDLE);
        int dir = (cdir == 1) ? 1 : -1;

        if (asset.HasSpine)
        {
            asset.LastUsedTime = now;
            bool hasMultiLayer = (asset.Manifest.layers != null && asset.Manifest.layers.Length > 0)
                || (asset.Manifest.particles != null && asset.Manifest.particles.Length > 0);
            EntityVfxRuntime rt = null;
            if (hasMultiLayer && EnsureTexturesReady(asset, now))
            {
                rt = GetAndStepEntityRuntime(asset, entityKey, cx, cy, dir, isMoving, now);
            }

            if (!isTopPass)
            {
                if (rt != null)
                {
                    PaintParticlesPass(g, asset, rt, cx, cy, false);
                    PaintOverlayLayersPass(g, asset, rt, cx, cy, dir, isMoving, false, now, entityKey);
                }
                SpineVfxRenderer.TryPaintMount(g, asset.FolderPrefix, asset.Manifest.spine, asset.Tint, cx, cy, cdir, mountState, entityKey, false);
            }
            else
            {
                SpineVfxRenderer.TryPaintMount(g, asset.FolderPrefix, asset.Manifest.spine, asset.Tint, cx, cy, cdir, mountState, entityKey, true);
                if (rt != null)
                {
                    PaintOverlayLayersPass(g, asset, rt, cx, cy, dir, isMoving, true, now, entityKey);
                    PaintParticlesPass(g, asset, rt, cx, cy, true);
                }
            }
            return true;
        }

        if (!EnsureTexturesReady(asset, now)) return true;

        bool flipX = (dir != 1);

        EntityVfxRuntime rt2 = GetAndStepEntityRuntime(asset, entityKey, cx, cy, dir, isMoving, now);

        if (!isTopPass)
        {
            PaintParticlesPass(g, asset, rt2, cx, cy, false);
            PaintOverlayLayersPass(g, asset, rt2, cx, cy, dir, isMoving, false, now, entityKey);
            if (!asset.MountBodyOnTop)
            {
                PaintMountBody(g, asset, cx, cy, flipX, mountState, now, entityKey);
            }
        }
        else
        {
            if (asset.MountBodyOnTop)
            {
                PaintMountBody(g, asset, cx, cy, flipX, mountState, now, entityKey);
            }
            PaintOverlayLayersPass(g, asset, rt2, cx, cy, dir, isMoving, true, now, entityKey);
            PaintParticlesPass(g, asset, rt2, cx, cy, true);
        }

        return true;
    }

    /// <summary>
    /// Renders a custom mount cleanly centered inside the Equipment / Mount inspection UI box.
    /// </summary>
    public static bool TryPaintMountUIBox(mGraphics g, int partId, int boxX, int boxY, int boxW, int boxH)
    {
        EnsureIndexBuilt();
        if (!_partFolders.TryGetValue(partId, out string prefix)) return false;

        VfxAsset asset = GetOrParseManifest(prefix);
        if (asset == null || (!asset.HasMountPart && !asset.HasSpine)) return false;

        if (asset.HasSpine)
        {
            asset.LastUsedTime = Time.realtimeSinceStartup;
            return SpineVfxRenderer.TryPaintMountUIBox(g, asset.FolderPrefix, asset.Manifest.spine, asset.Tint, partId, boxX, boxY, boxW, boxH);
        }

        float now = Time.realtimeSinceStartup;
        if (!EnsureTexturesReady(asset, now)) return true;

        LoadedSheetAnim anim = asset.MountIdle ?? asset.MountRun;
        if (anim == null || anim.Tex == null || anim.CellW <= 0 || anim.CellH <= 0) return false;

        VfxMountPartDto mp = asset.Manifest.mountPart;
        float baseScale = (mp != null && mp.scale > 0.001f) ? mp.scale : 0.34f;
        float maxW = Mathf.Max(24f, boxW - 10f);
        float maxH = Mathf.Max(24f, boxH - 10f);
        float fitScale = Mathf.Min(baseScale, Mathf.Min(maxW / anim.CellW, maxH / anim.CellH));

        float drawW = anim.CellW * fitScale;
        float drawH = anim.CellH * fitScale;
        float anchorX = (mp != null && mp.anchorX >= 0f) ? mp.anchorX : (anim.CellW * 0.5f);
        float anchorY = (mp != null && mp.anchorY >= 0f) ? mp.anchorY : anim.CellH;

        float centerWorldX = boxX + boxW * 0.5f;
        float baseWorldY = boxY + (boxH + drawH) * 0.5f - (anim.CellH - anchorY) * fitScale;

        g.setClip(boxX + 1, boxY + 1, boxW - 2, boxH - 2);
        try
        {
            // Optional gentle idle flame trail behind the mount in preview UI
            if (asset.OverlayLayers != null)
            {
                float ratio = fitScale / Mathf.Max(0.001f, baseScale);
                for (int i = 0; i < asset.OverlayLayers.Length; i++)
                {
                    LoadedOverlayLayer ov = asset.OverlayLayers[i];
                    if (ov == null || ov.Tex == null || ov.IsTop) continue;
                    float s = ov.BaseScale * ov.ScaleIdle * ratio;
                    float lw = ov.CellW * s;
                    float lh = ov.CellH * s;
                    float lx = centerWorldX + ov.Dto.offsetX * ratio - lw * 0.5f;
                    float ly = baseWorldY + ov.Dto.offsetY * ratio - lh * 0.5f;
                    int fr = ComputeGridFrame(ov.FrameCount, ov.Fps, now, partId);
                    PaintGridCell(g, ov.Tex, ov.Cols, ov.Rows, ov.CellW, ov.CellH, fr, lx, ly, lw, lh, false, new Color(1f, 1f, 1f, ov.Alpha), ov.Additive);
                }
            }

            float bx = centerWorldX - anchorX * fitScale;
            float by = baseWorldY - anchorY * fitScale;
            int bodyFr = ComputeGridFrame(anim.FrameCount, anim.Fps, now, partId);
            PaintGridCell(g, anim.Tex, anim.Cols, anim.Rows, anim.CellW, anim.CellH, bodyFr, bx, by, drawW, drawH, false, Color.white, anim.Additive);
        }
        finally
        {
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        }
        return true;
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
        return TryPaintEffect(g, eff, cx, cy, dyOverhead, dir, charHeight, dyHorse, isTopPass, 0);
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
        bool isTopPass,
        int dxHorse)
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

        float now = Time.realtimeSinceStartup;
        if (asset.HasSpine)
        {
            asset.LastUsedTime = now;
            float sax = ResolveAnchorX(asset.Anchor, cx, dxHorse, eff.isHead);
            float say = ResolveAnchorY(asset.Anchor, cy, dyOverhead, charHeight, dyHorse, eff.isHead);
            int snormDir = (dir == 1) ? 1 : -1;
            int sseed = eff.GetHashCode();
            SpineVfxRenderer.TryPaintGeneric(g, asset.FolderPrefix, asset.Manifest.spine, asset.Tint, sax, say, snormDir, sseed, isTopPass, false);
            return true;
        }

        bool hasMultiLayer = (asset.Manifest.layers != null && asset.Manifest.layers.Length > 0)
            || (asset.Manifest.particles != null && asset.Manifest.particles.Length > 0);

        if (!hasMultiLayer && !ShouldDrawInPass(asset.Layer, isTopPass))
        {
            asset.LastUsedTime = now;
            return true;
        }

        if (!EnsureTexturesReady(asset, now)) return true;

        float ax = ResolveAnchorX(asset.Anchor, cx, dxHorse, eff.isHead);
        float ay = ResolveAnchorY(asset.Anchor, cy, dyOverhead, charHeight, dyHorse, eff.isHead);
        int normDir = (dir == 1) ? 1 : -1;
        bool flipX = asset.Manifest.mirrorWithChar && (normDir != 1);
        int seed = eff.GetHashCode();

        if (ShouldDrawInPass(asset.Layer, isTopPass))
        {
            int frameIdx = ComputeFrameIndex(asset, now - eff.customStartTime, seed);
            if (frameIdx >= 0)
            {
                PaintAssetFrame(g, asset, frameIdx, ax, ay, flipX, isTopPass, now, seed);
            }
        }

        if (hasMultiLayer)
        {
            EntityVfxRuntime rt = GetAndStepEntityRuntime(asset, seed, ax, ay, normDir, false, now);
            PaintOverlayLayersPass(g, asset, rt, ax, ay, normDir, false, isTopPass, now, seed);
            PaintParticlesPass(g, asset, rt, ax, ay, isTopPass);
        }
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

        // If a caller reaches TryPaintPart for a v2/v3 mount (e.g. paintHorseUI), delegate cleanly
        if (asset.HasMountPart)
        {
            int dir = (rotale == 2 || rotale == 6) ? 1 : -1;
            return TryPaintMount(g, partId, x, y, dir, SpineVfxRenderer.MOUNT_STATE_IDLE, partId ^ (x * 31), isTopPass);
        }
        if (asset.HasSpine)
        {
            asset.LastUsedTime = Time.realtimeSinceStartup;
            int dir = (rotale == 2 || rotale == 6) ? -1 : 1;
            SpineVfxRenderer.TryPaintGeneric(g, asset.FolderPrefix, asset.Manifest.spine, asset.Tint, x, y, dir, partId ^ (x * 31), isTopPass, false);
            return true;
        }

        float now = Time.realtimeSinceStartup;
        bool hasMultiLayer = (asset.Manifest.layers != null && asset.Manifest.layers.Length > 0)
            || (asset.Manifest.particles != null && asset.Manifest.particles.Length > 0);

        if (!hasMultiLayer && !ShouldDrawInPass(asset.Layer, isTopPass))
        {
            asset.LastUsedTime = now;
            return true;
        }

        if (!EnsureTexturesReady(asset, now)) return true;

        int normDir = (rotale == 2 || rotale == 6) ? -1 : 1;
        bool flipX = asset.Manifest.mirrorWithChar && (rotale == 2 || rotale == 6);

        if (ShouldDrawInPass(asset.Layer, isTopPass))
        {
            int frameIdx = ComputeFrameIndex(asset, now, partId);
            if (frameIdx >= 0)
            {
                PaintAssetFrame(g, asset, frameIdx, x, y, flipX, isTopPass, now, partId);
            }
        }

        if (hasMultiLayer)
        {
            EntityVfxRuntime rt = GetAndStepEntityRuntime(asset, partId, x, y, normDir, false, now);
            PaintOverlayLayersPass(g, asset, rt, x, y, normDir, false, isTopPass, now, partId);
            PaintParticlesPass(g, asset, rt, x, y, isTopPass);
        }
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
        if (asset.HasSpine)
        {
            asset.LastUsedTime = now;
            int sseed = (x * 397) ^ y ^ autoId;
            int snormDir = (dir <= 0) ? -1 : 1;
            SpineVfxRenderer.TryPaintGeneric(g, asset.FolderPrefix, asset.Manifest.spine, asset.Tint, x, y, snormDir, sseed, false, true);
            return true;
        }

        if (!EnsureTexturesReady(asset, now)) return true;

        int seed = (x * 397) ^ y ^ autoId;
        float elapsed = (startTime >= 0f) ? (now - startTime) : now;
        int frameIdx = ComputeFrameIndex(asset, elapsed, seed);
        int normDir = (dir <= 0) ? -1 : 1;
        bool flipX = asset.Manifest.mirrorWithChar && (dir <= 0);

        if (frameIdx >= 0)
        {
            if (asset.Layer == LayerMode.Both)
            {
                PaintAssetFrame(g, asset, frameIdx, x, y, flipX, false, now, seed);
                PaintAssetFrame(g, asset, frameIdx, x, y, flipX, true, now, seed);
            }
            else
            {
                PaintAssetFrame(g, asset, frameIdx, x, y, flipX, asset.Layer == LayerMode.Top, now, seed);
            }
        }

        bool hasMultiLayer = (asset.Manifest.layers != null && asset.Manifest.layers.Length > 0)
            || (asset.Manifest.particles != null && asset.Manifest.particles.Length > 0);
        if (hasMultiLayer)
        {
            EntityVfxRuntime rt = GetAndStepEntityRuntime(asset, seed, x, y, normDir, false, now);
            PaintOverlayLayersPass(g, asset, rt, x, y, normDir, false, false, now, seed);
            PaintParticlesPass(g, asset, rt, x, y, false);
            PaintOverlayLayersPass(g, asset, rt, x, y, normDir, false, true, now, seed);
            PaintParticlesPass(g, asset, rt, x, y, true);
        }
        return true;
    }

    public static void TickEviction()
    {
        float now = Time.realtimeSinceStartup;
        if (now < _nextEvictCheckTime) return;
        _nextEvictCheckTime = now + EVICT_CHECK_INTERVAL;

        if (_assets.Count > 0)
        {
            foreach (var kv in _assets)
            {
                VfxAsset asset = kv.Value;
                if (asset != null && asset.TexturesLoaded && (now - asset.LastUsedTime) > IDLE_EVICT_SECONDS)
                {
                    asset.ReleaseTextures();
                }
            }
        }

        if (_entityRuntimes.Count > 0)
        {
            _evictRuntimes.Clear();
            foreach (var kv in _entityRuntimes)
            {
                if (kv.Value == null || (now - kv.Value.LastSeenTime) > ENTITY_IDLE_EVICT_SECONDS)
                {
                    _evictRuntimes.Add(kv.Key);
                }
            }
            for (int i = 0; i < _evictRuntimes.Count; i++)
            {
                _entityRuntimes.Remove(_evictRuntimes[i]);
            }
        }

        SpineVfxRenderer.TickEviction(now);
        CharSpineRenderer.TickEviction(now);
    }

    private static bool ShouldDrawInPass(LayerMode layer, bool isTopPass)
    {
        if (layer == LayerMode.Both) return true;
        return isTopPass ? (layer == LayerMode.Top) : (layer == LayerMode.Bottom);
    }

    private static float ResolveAnchorX(AnchorMode mode, int cx, int dxHorse, bool serverIsHead)
    {
        switch (mode)
        {
            case AnchorMode.Head:
            case AnchorMode.Overhead:
            case AnchorMode.Mount:
                return cx + dxHorse;
            case AnchorMode.Feet:
            default:
                return serverIsHead ? (cx + dxHorse) : cx;
        }
    }

    private static float ResolveAnchorY(AnchorMode mode, int cy, int dyOverhead, int charHeight, int dyHorse, bool serverIsHead)
    {
        switch (mode)
        {
            case AnchorMode.Head:
                return cy - dyHorse - (charHeight > 0 ? charHeight : 32);
            case AnchorMode.Overhead:
            {
                int oh = (dyOverhead < 0) ? dyOverhead : -(charHeight > 0 ? (charHeight + 16 + dyHorse) : (48 + dyHorse));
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

    private static VfxAsset GetOrParseManifest(string entryRef)
    {
        if (_assets.TryGetValue(entryRef, out VfxAsset existing))
        {
            return existing;
        }

        string folderPrefix = entryRef;
        string manifestFile = "vfx.json";
        int pipe = entryRef.IndexOf('|');
        if (pipe > 0)
        {
            folderPrefix = entryRef.Substring(0, pipe);
            manifestFile = entryRef.Substring(pipe + 1);
        }

        byte[] raw = GkkAssetPackManager.LoadVfxBytes(folderPrefix + manifestFile);
        if (raw == null || raw.Length == 0)
        {
            _assets[entryRef] = null;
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
            Debug.LogWarning("[CustomVfx] Failed parsing " + folderPrefix + manifestFile + ": " + e.Message);
        }

        if (dto == null)
        {
            _assets[entryRef] = null;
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

        bool hasMountPart = dto.mountPart != null
            && ((dto.mountPart.idle != null && !string.IsNullOrEmpty(dto.mountPart.idle.sheet))
                || (dto.mountPart.run != null && !string.IsNullOrEmpty(dto.mountPart.run.sheet)));
        bool mountBodyOnTop = hasMountPart
            && !string.IsNullOrEmpty(dto.mountPart.bodyLayer)
            && string.Equals(dto.mountPart.bodyLayer, "top", StringComparison.OrdinalIgnoreCase);
        bool hasSpine = SpineVfxRenderer.HasValidSpineConfig(dto.spine);

        VfxAsset asset = new VfxAsset
        {
            FolderPrefix = folderPrefix,
            ManifestFile = manifestFile,
            Manifest = dto,
            Layer = lm,
            Anchor = am,
            PrimaryAdditive = IsAdditiveBlend(dto.blend),
            EffectiveFrameMs = frameMs,
            LoopMs = frameMs * frameCount,
            FrameCount = frameCount,
            Tint = new Color(1f, 1f, 1f, a),
            HasMountPart = hasMountPart,
            MountBodyOnTop = mountBodyOnTop,
            HasSpine = hasSpine,
            LastUsedTime = Time.realtimeSinceStartup
        };
        _assets[entryRef] = asset;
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

        if (asset.TexturesLoaded)
        {
            asset.ReleaseTextures();
        }

        VfxManifestDto m = asset.Manifest;
        bool canAdditive = GkkQuadBatcher.SupportsAdditive;

        // v1 atlases & loose frames
        asset.PrimaryAtlas = LoadAtlasGroup(asset.FolderPrefix, m.hd, m.sd, wantHd);
        if (asset.Layer == LayerMode.Both && (m.topHd != null || m.topSd != null))
        {
            asset.TopAtlas = LoadAtlasGroup(asset.FolderPrefix, m.topHd, m.topSd, wantHd);
        }
        if (m.looseBottom != null && m.looseBottom.Length > 0)
        {
            asset.LooseBottomTex = LoadLooseArray(asset.FolderPrefix, m.looseBottom);
        }
        if (m.looseTop != null && m.looseTop.Length > 0)
        {
            asset.LooseTopTex = LoadLooseArray(asset.FolderPrefix, m.looseTop);
        }

        // v2 mount body sheets
        if (asset.HasMountPart && m.mountPart != null)
        {
            asset.MountIdle = LoadSheetAnim(asset.FolderPrefix, m.mountPart.idle, canAdditive);
            asset.MountRun = LoadSheetAnim(asset.FolderPrefix, m.mountPart.run, canAdditive);
            asset.MountJump = LoadSheetAnim(asset.FolderPrefix, m.mountPart.jump, canAdditive);
            asset.MountFall = LoadSheetAnim(asset.FolderPrefix, m.mountPart.fall, canAdditive);
        }

        // v2 overlay layers
        if (m.layers != null && m.layers.Length > 0)
        {
            asset.OverlayLayers = new LoadedOverlayLayer[m.layers.Length];
            for (int i = 0; i < m.layers.Length; i++)
            {
                asset.OverlayLayers[i] = LoadOverlayLayer(asset.FolderPrefix, m.layers[i], canAdditive);
            }
        }

        // v2 2D sprite particle definitions (sharing identical atlas textures cleanly)
        if (m.particles != null && m.particles.Length > 0)
        {
            Dictionary<string, Texture2D> sharedAtlases = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);
            asset.ParticleDefs = new LoadedParticleDef[m.particles.Length];
            for (int i = 0; i < m.particles.Length; i++)
            {
                asset.ParticleDefs[i] = LoadParticleDef(asset.FolderPrefix, m.particles[i], canAdditive, sharedAtlases);
            }
        }

        asset.TexturesLoaded = true;
        asset.LoadedAsHd = wantHd;
        return true;
    }

    private static LoadedSheetAnim LoadSheetAnim(string folderPrefix, VfxSheetAnimDto dto, bool canAdditive)
    {
        if (dto == null || string.IsNullOrEmpty(dto.sheet)) return null;
        string key = NormalizeAssetKey(folderPrefix, dto.sheet);
        Texture2D tex = GkkAssetPackManager.LoadVfxTextureDirect(key, false);
        if (tex == null) return null;

        int cols = Mathf.Max(1, dto.cols);
        int rows = Mathf.Max(1, dto.rows);
        int cellW = dto.cellWidth > 0 ? dto.cellWidth : (tex.width / cols);
        int cellH = dto.cellHeight > 0 ? dto.cellHeight : (tex.height / rows);
        int maxCells = cols * rows;
        int frameCount = (dto.frameCount > 0 && dto.frameCount <= maxCells) ? dto.frameCount : maxCells;
        float fps = dto.fps > 0.1f ? dto.fps : 12f;

        return new LoadedSheetAnim
        {
            Dto = dto,
            Tex = tex,
            Cols = cols,
            Rows = rows,
            CellW = cellW,
            CellH = cellH,
            FrameCount = frameCount,
            Fps = fps,
            Additive = canAdditive && IsAdditiveBlend(dto.blend)
        };
    }

    private static LoadedOverlayLayer LoadOverlayLayer(string folderPrefix, VfxLayerDto dto, bool canAdditive)
    {
        if (dto == null) return null;
        bool wantAdd = IsAdditiveBlend(dto.blend);
        bool useAdd = wantAdd && canAdditive;

        string chosenPath = (useAdd || string.IsNullOrEmpty(dto.fallbackAlphaSheet)) ? dto.sheet : dto.fallbackAlphaSheet;
        if (string.IsNullOrEmpty(chosenPath)) return null;

        string key = NormalizeAssetKey(folderPrefix, chosenPath);
        Texture2D tex = GkkAssetPackManager.LoadVfxTextureDirect(key, false);
        if (tex == null && !string.IsNullOrEmpty(dto.fallbackAlphaSheet) && chosenPath != dto.fallbackAlphaSheet)
        {
            useAdd = false;
            tex = GkkAssetPackManager.LoadVfxTextureDirect(NormalizeAssetKey(folderPrefix, dto.fallbackAlphaSheet), false);
        }
        if (tex == null) return null;

        int cols = Mathf.Max(1, dto.cols);
        int rows = Mathf.Max(1, dto.rows);
        int cellW = dto.cellWidth > 0 ? dto.cellWidth : (tex.width / cols);
        int cellH = dto.cellHeight > 0 ? dto.cellHeight : (tex.height / rows);
        int maxCells = cols * rows;
        int frameCount = (dto.frameCount > 0 && dto.frameCount <= maxCells) ? dto.frameCount : maxCells;

        return new LoadedOverlayLayer
        {
            Dto = dto,
            Tex = tex,
            IsTop = string.Equals(dto.layer, "top", StringComparison.OrdinalIgnoreCase),
            Additive = useAdd,
            Cols = cols,
            Rows = rows,
            CellW = cellW,
            CellH = cellH,
            FrameCount = frameCount,
            Fps = dto.fps > 0.1f ? dto.fps : 18f,
            BaseScale = dto.scale > 0.001f ? dto.scale : 0.34f,
            ScaleIdle = dto.scaleIdle > 0.001f ? dto.scaleIdle : 1f,
            ScaleRun = dto.scaleRun > 0.001f ? dto.scaleRun : 1f,
            Alpha = Mathf.Clamp01(dto.alpha <= 0f ? 1f : dto.alpha)
        };
    }

    private static LoadedParticleDef LoadParticleDef(
        string folderPrefix,
        VfxParticleDto dto,
        bool canAdditive,
        Dictionary<string, Texture2D> sharedAtlases)
    {
        if (dto == null) return null;
        bool wantAdd = IsAdditiveBlend(dto.blend);
        bool useAdd = wantAdd && canAdditive;

        string chosenPath = (useAdd || string.IsNullOrEmpty(dto.fallbackAlphaAtlas)) ? dto.atlas : dto.fallbackAlphaAtlas;
        if (string.IsNullOrEmpty(chosenPath)) return null;

        string key = NormalizeAssetKey(folderPrefix, chosenPath);
        if (!sharedAtlases.TryGetValue(key, out Texture2D tex))
        {
            tex = GkkAssetPackManager.LoadVfxTextureDirect(key, false);
            if (tex == null && !string.IsNullOrEmpty(dto.fallbackAlphaAtlas) && chosenPath != dto.fallbackAlphaAtlas)
            {
                useAdd = false;
                key = NormalizeAssetKey(folderPrefix, dto.fallbackAlphaAtlas);
                if (!sharedAtlases.TryGetValue(key, out tex))
                {
                    tex = GkkAssetPackManager.LoadVfxTextureDirect(key, false);
                }
            }
            if (tex != null) sharedAtlases[key] = tex;
        }
        if (tex == null) return null;

        int cols = Mathf.Max(1, dto.cols);
        int rows = Mathf.Max(1, dto.rows);
        int totalCells = cols * rows;
        int[] indices = dto.spriteIndices;
        if (indices == null || indices.Length == 0)
        {
            indices = new int[totalCells];
            for (int i = 0; i < totalCells; i++) indices[i] = i;
        }

        ReadMinMax(dto.lifetime, 0.45f, 0.9f, out float lifeMin, out float lifeMax);
        ReadMinMax(dto.velocityIdle != null ? dto.velocityIdle.x : null, -15f, 15f, out float vix0, out float vix1);
        ReadMinMax(dto.velocityIdle != null ? dto.velocityIdle.y : null, -45f, -85f, out float viy0, out float viy1);
        ReadMinMax(dto.velocityRun != null ? dto.velocityRun.x : null, -140f, -220f, out float vrx0, out float vrx1);
        ReadMinMax(dto.velocityRun != null ? dto.velocityRun.y : null, -25f, 25f, out float vry0, out float vry1);
        ReadMinMax(dto.rotationSpeed, 0f, 0f, out float rotMin, out float rotMax);
        ReadPair(dto.sizeOverLife, 0.5f, 0.15f, out float s0, out float s1);
        ReadPair(dto.alphaFade, 0.95f, 0f, out float a0, out float a1);

        return new LoadedParticleDef
        {
            Dto = dto,
            Tex = tex,
            IsTop = string.Equals(dto.layer, "top", StringComparison.OrdinalIgnoreCase),
            Additive = useAdd,
            Cols = cols,
            Rows = rows,
            SpriteIndices = indices,
            BaseSize = dto.baseSize > 1f ? dto.baseSize : 28f,
            LifeMin = Mathf.Max(0.05f, lifeMin),
            LifeMax = Mathf.Max(0.08f, lifeMax),
            VelIdleXMin = vix0,
            VelIdleXMax = vix1,
            VelIdleYMin = viy0,
            VelIdleYMax = viy1,
            VelRunXMin = vrx0,
            VelRunXMax = vrx1,
            VelRunYMin = vry0,
            VelRunYMax = vry1,
            RotMin = rotMin,
            RotMax = rotMax,
            SizeStart = s0,
            SizeEnd = s1,
            AlphaStart = Mathf.Clamp01(a0),
            AlphaEnd = Mathf.Clamp01(a1),
            MaxParticles = Mathf.Clamp(dto.maxParticles > 0 ? dto.maxParticles : 64, 4, 128)
        };
    }

    private static void ReadMinMax(float[] arr, float defMin, float defMax, out float minVal, out float maxVal)
    {
        if (arr == null || arr.Length == 0)
        {
            minVal = Mathf.Min(defMin, defMax);
            maxVal = Mathf.Max(defMin, defMax);
            return;
        }
        if (arr.Length == 1)
        {
            minVal = arr[0];
            maxVal = arr[0];
            return;
        }
        minVal = Mathf.Min(arr[0], arr[1]);
        maxVal = Mathf.Max(arr[0], arr[1]);
    }

    private static void ReadPair(float[] arr, float defA, float defB, out float a, out float b)
    {
        if (arr == null || arr.Length == 0)
        {
            a = defA;
            b = defB;
            return;
        }
        a = arr[0];
        b = (arr.Length > 1) ? arr[1] : arr[0];
    }

    private static EntityVfxRuntime GetAndStepEntityRuntime(
        VfxAsset asset,
        int entityKey,
        float anchorX,
        float anchorY,
        int dir,
        bool isMoving,
        float now)
    {
        int tabId = GameContext.Current != null ? GameContext.Current.TabId : 0;
        EntityRuntimeKey key = new EntityRuntimeKey
        {
            TabId = tabId,
            EntityId = entityKey,
            FolderPrefix = asset.FolderPrefix
        };

        if (!_entityRuntimes.TryGetValue(key, out EntityVfxRuntime rt) || rt == null)
        {
            rt = new EntityVfxRuntime
            {
                LastTickTime = now,
                LastSeenTime = now,
                LastAnchorX = anchorX,
                LastAnchorY = anchorY,
                HasAnchor = true,
                RunBlend = isMoving ? 1f : 0f,
                RngState = (uint)(entityKey * 747796405 ^ (tabId + 1) * 289133645 ^ 0x9E3779B9)
            };
            if (rt.RngState == 0u) rt.RngState = 0x12345678u;
            _entityRuntimes[key] = rt;
        }

        rt.LastSeenTime = now;

        // Ensure emitter pools match current asset definition
        int pCount = (asset.ParticleDefs != null) ? asset.ParticleDefs.Length : 0;
        if (pCount > 0 && (rt.Emitters == null || rt.Emitters.Length != pCount))
        {
            rt.Emitters = new EmitterRuntime[pCount];
            for (int i = 0; i < pCount; i++)
            {
                int cap = (asset.ParticleDefs[i] != null) ? asset.ParticleDefs[i].MaxParticles : 32;
                rt.Emitters[i] = new EmitterRuntime { Pool = new LiveParticle[cap] };
            }
        }

        // Step simulation AT MOST ONCE per rendered frame (prevents double-stepping across Bottom + Top Z-passes)
        float dt = now - rt.LastTickTime;
        if (dt <= 0.0001f)
        {
            return rt;
        }
        rt.LastTickTime = now;
        if (dt > 0.05f) dt = 0.05f;

        // Detect teleport / map change -> clear world-space particles cleanly
        if (rt.HasAnchor)
        {
            float dx = anchorX - rt.LastAnchorX;
            float dy = anchorY - rt.LastAnchorY;
            if ((dx * dx + dy * dy) > TELEPORT_RESET_DIST_SQ && rt.Emitters != null)
            {
                for (int i = 0; i < rt.Emitters.Length; i++)
                {
                    LiveParticle[] pool = rt.Emitters[i].Pool;
                    for (int j = 0; j < pool.Length; j++) pool[j].Active = false;
                    rt.Emitters[i].EmitAccumulator = 0f;
                }
            }
        }
        rt.LastAnchorX = anchorX;
        rt.LastAnchorY = anchorY;
        rt.HasAnchor = true;

        float targetBlend = isMoving ? 1f : 0f;
        rt.RunBlend = Mathf.MoveTowards(rt.RunBlend, targetBlend, dt * 6.5f);

        if (pCount > 0 && rt.Emitters != null)
        {
            for (int i = 0; i < pCount; i++)
            {
                LoadedParticleDef def = asset.ParticleDefs[i];
                if (def == null || def.Tex == null) continue;
                StepEmitter(def, rt.Emitters[i], ref rt.RngState, anchorX, anchorY, dir, isMoving, dt);
            }
        }

        return rt;
    }

    private static void StepEmitter(
        LoadedParticleDef def,
        EmitterRuntime em,
        ref uint rng,
        float anchorX,
        float anchorY,
        int dir,
        bool isMoving,
        float dt)
    {
        LiveParticle[] pool = em.Pool;
        for (int i = 0; i < pool.Length; i++)
        {
            if (!pool[i].Active) continue;
            pool[i].Age += dt;
            if (pool[i].Age >= pool[i].Lifetime)
            {
                pool[i].Active = false;
                continue;
            }
            pool[i].X += pool[i].Vx * dt;
            pool[i].Y += pool[i].Vy * dt;
            pool[i].Angle += pool[i].AngularVel * dt;
        }

        VfxParticleDto dto = def.Dto;
        float rate = isMoving ? dto.emissionRateRun : dto.emissionRateIdle;
        if (rate <= 0f) return;

        // Halve particle emission on lowGraphic mode to keep weak devices smooth
        if (GameCanvas.lowGraphic) rate *= 0.45f;

        em.EmitAccumulator += rate * dt;
        int toSpawn = Mathf.Min(8, (int)em.EmitAccumulator);
        if (toSpawn <= 0) return;
        em.EmitAccumulator -= toSpawn;

        for (int s = 0; s < toSpawn; s++)
        {
            int slot = FindParticleSlot(em);
            float sx = dto.spawnOffsetX * dir + NextRange(ref rng, -dto.spawnSpreadX, dto.spawnSpreadX);
            float sy = dto.spawnOffsetY + NextRange(ref rng, -dto.spawnSpreadY, dto.spawnSpreadY);

            float vx, vy;
            if (isMoving)
            {
                vx = NextRange(ref rng, def.VelRunXMin, def.VelRunXMax);
                vy = NextRange(ref rng, def.VelRunYMin, def.VelRunYMax);
            }
            else
            {
                vx = NextRange(ref rng, def.VelIdleXMin, def.VelIdleXMax);
                vy = NextRange(ref rng, def.VelIdleYMin, def.VelIdleYMax);
            }
            if (dto.flipVelocityWithDir)
            {
                vx *= dir;
            }

            int pick = def.SpriteIndices[(int)(NextUInt(ref rng) % (uint)def.SpriteIndices.Length)];

            ref LiveParticle p = ref pool[slot];
            p.Active = true;
            p.X = dto.worldSpace ? (anchorX + sx) : sx;
            p.Y = dto.worldSpace ? (anchorY + sy) : sy;
            p.Vx = vx;
            p.Vy = vy;
            p.Age = 0f;
            p.Lifetime = NextRange(ref rng, def.LifeMin, def.LifeMax);
            p.Angle = (def.RotMin != 0f || def.RotMax != 0f) ? NextRange(ref rng, 0f, 360f) : 0f;
            p.AngularVel = NextRange(ref rng, def.RotMin, def.RotMax);
            p.SpriteIdx = pick;
            p.FlipX = (dir != 1) && (NextUInt(ref rng) & 1u) != 0u;
        }
    }

    private static int FindParticleSlot(EmitterRuntime em)
    {
        LiveParticle[] pool = em.Pool;
        int len = pool.Length;
        for (int i = 0; i < len; i++)
        {
            int idx = (em.Cursor + i) % len;
            if (!pool[idx].Active)
            {
                em.Cursor = (idx + 1) % len;
                return idx;
            }
        }
        int overwrite = em.Cursor % len;
        em.Cursor = (overwrite + 1) % len;
        return overwrite;
    }

    private static uint NextUInt(ref uint state)
    {
        uint x = state;
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        state = (x != 0u) ? x : 0x6D2B79F5u;
        return state;
    }

    private static float NextRange(ref uint state, float min, float max)
    {
        if (Mathf.Approximately(min, max)) return min;
        float t = (NextUInt(ref state) & 0x00FFFFFFu) / 16777215f;
        return min + (max - min) * t;
    }

    private static void PaintMountBody(
        mGraphics g,
        VfxAsset asset,
        float cx,
        float cy,
        bool flipX,
        int mountState,
        float now,
        int entitySeed)
    {
        LoadedSheetAnim anim;
        switch (mountState)
        {
            case SpineVfxRenderer.MOUNT_STATE_RUN:
                anim = asset.MountRun ?? asset.MountIdle;
                break;
            case SpineVfxRenderer.MOUNT_STATE_JUMP:
                anim = asset.MountJump ?? asset.MountRun ?? asset.MountIdle;
                break;
            case SpineVfxRenderer.MOUNT_STATE_FALL:
                anim = asset.MountFall ?? asset.MountJump ?? asset.MountRun ?? asset.MountIdle;
                break;
            default:
                anim = asset.MountIdle ?? asset.MountRun;
                break;
        }
        if (anim == null || anim.Tex == null || anim.CellW <= 0 || anim.CellH <= 0) return;

        VfxMountPartDto mp = asset.Manifest.mountPart;
        float s = (mp != null && mp.scale > 0.001f) ? mp.scale : 0.34f;
        float anchorX = (mp != null && mp.anchorX >= 0f) ? mp.anchorX : (anim.CellW * 0.5f);
        float anchorY = (mp != null && mp.anchorY >= 0f) ? mp.anchorY : anim.CellH;
        float offX = (mp != null) ? mp.offsetX : 0f;
        float offY = (mp != null) ? mp.offsetY : 0f;

        float destW = anim.CellW * s;
        float destH = anim.CellH * s;
        float destX = flipX
            ? (cx - offX - (anim.CellW - anchorX) * s)
            : (cx + offX - anchorX * s);
        float destY = cy + offY - anchorY * s;

        int frameIdx = ComputeGridFrame(anim.FrameCount, anim.Fps, now, entitySeed);
        PaintGridCell(g, anim.Tex, anim.Cols, anim.Rows, anim.CellW, anim.CellH, frameIdx, destX, destY, destW, destH, flipX, asset.Tint, anim.Additive);
    }

    private static void PaintOverlayLayersPass(
        mGraphics g,
        VfxAsset asset,
        EntityVfxRuntime rt,
        float anchorX,
        float anchorY,
        int dir,
        bool isMoving,
        bool isTopPass,
        float now,
        int entitySeed)
    {
        if (asset.OverlayLayers == null || asset.OverlayLayers.Length == 0) return;
        float runBlend = (rt != null) ? rt.RunBlend : (isMoving ? 1f : 0f);

        for (int i = 0; i < asset.OverlayLayers.Length; i++)
        {
            LoadedOverlayLayer ov = asset.OverlayLayers[i];
            if (ov == null || ov.Tex == null || ov.IsTop != isTopPass) continue;

            float stateScale = Mathf.Lerp(ov.ScaleIdle, ov.ScaleRun, runBlend);
            float s = ov.BaseScale * stateScale;
            float destW = ov.CellW * s;
            float destH = ov.CellH * s;

            float offX = ov.Dto.hasRunOffset ? Mathf.Lerp(ov.Dto.offsetX, ov.Dto.offsetXRun, runBlend) : ov.Dto.offsetX;
            float offY = ov.Dto.hasRunOffset ? Mathf.Lerp(ov.Dto.offsetY, ov.Dto.offsetYRun, runBlend) : ov.Dto.offsetY;

            bool flipX = ov.Dto.flipWithMount && (dir != 1);
            float drawCx = anchorX + (ov.Dto.flipWithMount ? (offX * dir) : offX);
            float drawCy = anchorY + offY;

            int frameIdx = ComputeGridFrame(ov.FrameCount, ov.Fps, now, entitySeed + i * 17);
            Color tint = new Color(1f, 1f, 1f, ov.Alpha * asset.Tint.a);
            PaintGridCell(g, ov.Tex, ov.Cols, ov.Rows, ov.CellW, ov.CellH, frameIdx, drawCx - destW * 0.5f, drawCy - destH * 0.5f, destW, destH, flipX, tint, ov.Additive);
        }
    }

    private static void PaintParticlesPass(
        mGraphics g,
        VfxAsset asset,
        EntityVfxRuntime rt,
        float anchorX,
        float anchorY,
        bool isTopPass)
    {
        if (asset.ParticleDefs == null || rt == null || rt.Emitters == null) return;
        int count = Mathf.Min(asset.ParticleDefs.Length, rt.Emitters.Length);

        for (int i = 0; i < count; i++)
        {
            LoadedParticleDef def = asset.ParticleDefs[i];
            if (def == null || def.Tex == null || def.IsTop != isTopPass) continue;

            Texture2D tex = def.Tex;
            float texW = tex.width;
            float texH = tex.height;
            if (texW <= 0f || texH <= 0f) continue;

            float cellU = 1f / def.Cols;
            float cellV = 1f / def.Rows;
            float padU = (def.Cols > 1) ? (0.5f / texW) : 0f;
            float padV = (def.Rows > 1) ? (0.5f / texH) : 0f;
            bool worldSpace = def.Dto.worldSpace;

            LiveParticle[] pool = rt.Emitters[i].Pool;
            for (int j = 0; j < pool.Length; j++)
            {
                ref LiveParticle p = ref pool[j];
                if (!p.Active) continue;

                float t = Mathf.Clamp01(p.Age / p.Lifetime);
                float alpha = Mathf.Lerp(def.AlphaStart, def.AlphaEnd, t) * asset.Tint.a;
                if (alpha <= 0.004f) continue;

                float size = def.BaseSize * Mathf.Lerp(def.SizeStart, def.SizeEnd, t);
                if (size <= 0.5f) continue;

                int cellIdx = p.SpriteIdx;
                int col = cellIdx % def.Cols;
                int row = cellIdx / def.Cols;
                float u0 = col * cellU + padU;
                float uSpan = cellU - padU * 2f;
                float v0 = 1f - (row + 1) * cellV + padV;
                float vSpan = cellV - padV * 2f;

                float wx = worldSpace ? p.X : (anchorX + p.X);
                float wy = worldSpace ? p.Y : (anchorY + p.Y);
                Color colTint = new Color(1f, 1f, 1f, alpha);

                if (Mathf.Abs(p.Angle) >= 0.05f)
                {
                    g.drawTextureRegionUVRotated(tex, wx, wy, size, size, p.Angle, u0, v0, uSpan, vSpan, p.FlipX, colTint, def.Additive);
                }
                else
                {
                    g.drawTextureRegionUV(tex, wx - size * 0.5f, wy - size * 0.5f, size, size, u0, v0, uSpan, vSpan, p.FlipX, colTint, def.Additive);
                }
            }
        }
    }

    private static int ComputeGridFrame(int frameCount, float fps, float now, int seed)
    {
        if (frameCount <= 1) return 0;
        float f = now * Mathf.Max(0.1f, fps) + ((seed & 7) * 0.13f);
        int idx = Mathf.FloorToInt(f) % frameCount;
        return (idx < 0) ? (idx + frameCount) : idx;
    }

    private static void PaintGridCell(
        mGraphics g,
        Texture2D tex,
        int cols,
        int rows,
        int cellW,
        int cellH,
        int frameIdx,
        float destX,
        float destY,
        float destW,
        float destH,
        bool flipX,
        Color tint,
        bool additive)
    {
        float texW = tex.width;
        float texH = tex.height;
        if (texW <= 0f || texH <= 0f) return;

        int col = frameIdx % cols;
        int row = frameIdx / cols;
        float px = col * cellW;
        float py = row * cellH;
        float padX = (cols > 1) ? 0.5f : 0f;
        float padY = (rows > 1) ? 0.5f : 0f;

        float u0 = (px + padX) / texW;
        float uSpan = (cellW - padX * 2f) / texW;
        float v0 = (texH - (py + cellH - padY)) / texH;
        float vSpan = (cellH - padY * 2f) / texH;

        g.drawTextureRegionUV(tex, destX, destY, destW, destH, u0, v0, uSpan, vSpan, flipX, tint, additive);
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
            string key = NormalizeAssetKey(folderPrefix, chosen.pages[i]);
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
            arr[i] = GkkAssetPackManager.LoadVfxTextureDirect(NormalizeAssetKey(folderPrefix, names[i]), false);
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
            if (idx >= asset.FrameCount) return -1;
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
        bool useAdd = asset.PrimaryAdditive && GkkQuadBatcher.SupportsAdditive;

        // 1. Try v1 Atlas rendering first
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
                    return;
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

                g.drawTextureRegionUV(tex, destX, destY, destW, destH, u0, v0, uSpan, vSpan, flipX, asset.Tint, useAdd);
                return;
            }
        }

        // 2. Fallback to simple loose-frame PNG rendering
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

        g.drawTextureRegionUV(lTex, lx, ly, lw, lh, 0f, 0f, 1f, 1f, flipX, asset.Tint, useAdd);
    }

    private static void DestroySheet(ref LoadedSheetAnim anim)
    {
        if (anim != null)
        {
            if (anim.Tex != null)
            {
                UnityEngine.Object.Destroy(anim.Tex);
                anim.Tex = null;
            }
            anim = null;
        }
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
