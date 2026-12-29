using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Spine;
using UnityEngine;

/// <summary>
/// Pure-C# Spine 3.8 runtime bridge for GameKK's OnGUI / mGraphics / GkkQuadBatcher 2D pipeline.
///
/// Key design properties:
///   - Loads .atlas + .json (SkeletonJson) OR .skel (SkeletonBinary) + PNG pages directly from custom-vfx.gkkpak.
///   - Preserves atlas header page.width/page.height when size: W,H is present, so Unity-downscaled/NPOT PNGs
///     map normalized UVs [0..1] accurately.
///   - Shares immutable Atlas + SkeletonData + GPU textures across multiple vfx.json entries referencing the same
///     "package" folder (e.g. 5 star tiers of U Minh Chien Hung sharing one u_minh_chien_hung texture/skeleton).
///   - Isolates per-entity Skeleton + AnimationState runtimes by (TabId, EntityId, FolderPrefix) for multi-tab safety.
///   - Renders directly into GkkQuadBatcher.PushIndexedTriangles in exact Painter's Order (Bottom/Top splitSlot,
///     UI inspection boxes, sub-viewports, CPU clipping, Additive/Multiply/Screen blends, SkeletonClipping).
/// </summary>
public static class SpineVfxRenderer
{
    public const int MOUNT_STATE_IDLE = 0;
    public const int MOUNT_STATE_RUN = 1;
    public const int MOUNT_STATE_JUMP = 2;
    public const int MOUNT_STATE_FALL = 3;

    private const float PACKAGE_IDLE_EVICT_SECONDS = 60f;
    private const float RUNTIME_IDLE_EVICT_SECONDS = 5f;
    private const float LOW_GRAPHIC_STEP_INTERVAL = 0.05f; // ~20 Hz pose update on lowGraphic

    private static readonly int[] QuadTriangles = { 0, 1, 2, 2, 3, 0 };

    [Serializable]
    public sealed class VfxSpineDto
    {
        public string package;         // Optional shared folder in custom-vfx.gkkpak, e.g. "custom_vfx/spine/u_minh_chien_hung/"
        public string skeleton;        // e.g. "u_minh_chien_hung.json" or "skill.skel"
        public string atlas;           // e.g. "u_minh_chien_hung.atlas"
        public string skin = "default";// Single skin name or comma-separated skins
        public float scale = 0.32f;    // Spine units -> logical x1 pixels
        public float offsetX;          // Logical offset X when facing right (mirrored automatically when facing left)
        public float offsetY;          // Logical offset Y (+down, -up)
        public int defaultFacing = 1;  // 1 = skeleton setup faces right, -1 = faces left
        public string bodyLayer = "bottom"; // "bottom" or "top" when splitSlot is empty
        public string splitSlot;       // Optional slot name: slots [0..splitIdx] draw in bottom pass, [splitIdx+1..end] in top pass
        public bool mirrorWithChar = true;
        public float alpha = 1f;
        public float mixDuration = 0.14f;
        public float timeScale = 1f;
        public bool loop = true;
        public bool loopJump = true;
        public bool loopFall = true;

        // Animation names
        public string anim;            // Default animation for eff/auto/part (non-mount)
        public string idleAnim = "idle";
        public string runAnim = "run";
        public string jumpAnim = "jump";
        public string fallAnim = "fall";

        // Mount rider positioning (logical x1 pixels)
        public int riderOffsetX;
        public int riderOffsetY = 34;
        public int riderOffsetXRun;
        public int riderOffsetYRun;
        public int riderOffsetYJump;
        public int riderOffsetYFall;
        public int riderCfIdle;
        public int riderCfRun;
        public string riderBone;       // Optional bone name (e.g. "Move_body") for gentle live rider bobbing
        public float riderBoneScale = 0.45f;

        // Optional explicit UI preview bounds (Spine coordinates) for crisp centering in paintHorseUIBox
        public float uiBoundsMinX;
        public float uiBoundsMaxX;
        public float uiBoundsMinY;
        public float uiBoundsMaxY;
    }

    private sealed class GkkSpineTextureLoader : TextureLoader
    {
        private readonly string _packagePrefix;
        public readonly List<Texture2D> LoadedTextures = new List<Texture2D>(4);

        public GkkSpineTextureLoader(string packagePrefix)
        {
            _packagePrefix = packagePrefix;
        }

        public void Load(AtlasPage page, string path)
        {
            string rel = path != null ? path.Replace('\\', '/').TrimStart('/') : string.Empty;
            if (!rel.StartsWith(_packagePrefix, StringComparison.OrdinalIgnoreCase))
            {
                rel = _packagePrefix + Path.GetFileName(rel);
            }
            string key = StripImageExt(rel);
            Texture2D tex = GkkAssetPackManager.LoadVfxTextureDirect(key, false);
            if (tex == null)
            {
                Debug.LogWarning("[SpineVfx] Missing atlas page texture: " + key);
                return;
            }

            tex.wrapMode = (page.uWrap == TextureWrap.Repeat || page.vWrap == TextureWrap.Repeat)
                ? TextureWrapMode.Repeat
                : TextureWrapMode.Clamp;
            tex.filterMode = (page.magFilter == TextureFilter.Nearest)
                ? FilterMode.Point
                : FilterMode.Bilinear;

            page.rendererObject = tex;
            LoadedTextures.Add(tex);

            // CRITICAL: Preserve page.width/page.height parsed from .atlas header when present,
            // so downscaled/NPOT-resized PNG pages still compute exact normalized [0..1] UVs.
            if (page.width <= 0 || page.height <= 0)
            {
                page.width = tex.width;
                page.height = tex.height;
            }
        }

        public void Unload(object texture)
        {
            Texture2D tex = texture as Texture2D;
            if (tex != null)
            {
                UnityEngine.Object.Destroy(tex);
            }
        }
    }

    private sealed class LoadedSpinePackage
    {
        public string PackageKey;
        public Atlas Atlas;
        public SkeletonData SkeletonData;
        public GkkSpineTextureLoader TexLoader;
        public float LastUsedTime;
        public bool LoadFailed;

        public void Dispose()
        {
            if (Atlas != null)
            {
                try { Atlas.Dispose(); } catch { }
                Atlas = null;
            }
            if (TexLoader != null)
            {
                for (int i = 0; i < TexLoader.LoadedTextures.Count; i++)
                {
                    if (TexLoader.LoadedTextures[i] != null)
                    {
                        UnityEngine.Object.Destroy(TexLoader.LoadedTextures[i]);
                    }
                }
                TexLoader.LoadedTextures.Clear();
                TexLoader = null;
            }
            SkeletonData = null;
        }
    }

    private struct SpineRuntimeKey : IEquatable<SpineRuntimeKey>
    {
        public int TabId;
        public int EntityId;
        public string FolderPrefix;

        public bool Equals(SpineRuntimeKey other)
        {
            return TabId == other.TabId
                && EntityId == other.EntityId
                && string.Equals(FolderPrefix, other.FolderPrefix, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object obj)
        {
            return obj is SpineRuntimeKey other && Equals(other);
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

    private sealed class EntitySpineRuntime
    {
        public LoadedSpinePackage Package;
        public Skeleton Skeleton;
        public Spine.AnimationState AnimState;
        public string AppliedSkin;
        public string ActiveAnimName;
        public int SplitSlotIndex = -1;
        public Bone RiderBone;
        public float RiderBoneBaseY;
        public float CachedRiderDeltaY;
        public Bone SeatBone;
        public float LastTickTime;
        public float LastSeenTime;
        public float AccumulatedDt;
    }

    private static readonly Dictionary<string, LoadedSpinePackage> _packages = new Dictionary<string, LoadedSpinePackage>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<SpineRuntimeKey, EntitySpineRuntime> _runtimes = new Dictionary<SpineRuntimeKey, EntitySpineRuntime>(64);
    private static readonly List<string> _evictPackages = new List<string>(16);
    private static readonly List<SpineRuntimeKey> _evictRuntimes = new List<SpineRuntimeKey>(32);

    // Reusable scratch buffers for zero-GC rendering
    private static float[] _worldVerts = new float[2048];
    private static readonly SkeletonClipping _clipper = new SkeletonClipping();

    public static void ClearCache()
    {
        _runtimes.Clear();
        foreach (var kv in _packages)
        {
            kv.Value?.Dispose();
        }
        _packages.Clear();
    }

    public static void TickEviction(float now)
    {
        if (_runtimes.Count > 0)
        {
            _evictRuntimes.Clear();
            foreach (var kv in _runtimes)
            {
                if (kv.Value == null || (now - kv.Value.LastSeenTime) > RUNTIME_IDLE_EVICT_SECONDS)
                {
                    _evictRuntimes.Add(kv.Key);
                }
            }
            for (int i = 0; i < _evictRuntimes.Count; i++)
            {
                _runtimes.Remove(_evictRuntimes[i]);
            }
        }

        if (_packages.Count > 0)
        {
            _evictPackages.Clear();
            foreach (var kv in _packages)
            {
                LoadedSpinePackage pkg = kv.Value;
                if (pkg == null || (now - pkg.LastUsedTime) > PACKAGE_IDLE_EVICT_SECONDS)
                {
                    _evictPackages.Add(kv.Key);
                }
            }
            for (int i = 0; i < _evictPackages.Count; i++)
            {
                string pk = _evictPackages[i];
                if (_packages.TryGetValue(pk, out LoadedSpinePackage pkg))
                {
                    pkg?.Dispose();
                    _packages.Remove(pk);
                }
                // Drop any runtimes referencing the disposed package
                if (_runtimes.Count > 0)
                {
                    _evictRuntimes.Clear();
                    foreach (var rkv in _runtimes)
                    {
                        if (rkv.Value != null && ReferenceEquals(rkv.Value.Package, pkg))
                        {
                            _evictRuntimes.Add(rkv.Key);
                        }
                    }
                    for (int j = 0; j < _evictRuntimes.Count; j++)
                    {
                        _runtimes.Remove(_evictRuntimes[j]);
                    }
                }
            }
        }
    }

    public static bool HasValidSpineConfig(VfxSpineDto dto)
    {
        return dto != null
            && !string.IsNullOrEmpty(dto.skeleton)
            && !string.IsNullOrEmpty(dto.atlas);
    }

    public static int GetMountDyHorse(VfxSpineDto dto)
    {
        if (dto == null) return 0;
        return dto.riderOffsetY;
    }

    public static bool TryGetMountRiderOffset(
        string folderPrefix,
        VfxSpineDto dto,
        int cdir,
        int mountState,
        int entityKey,
        out int dx,
        out int dy,
        out int rideCf)
    {
        dx = 0;
        dy = 0;
        rideCf = 0;
        if (!HasValidSpineConfig(dto)) return false;

        bool isRun = (mountState == MOUNT_STATE_RUN);
        int rawDx = isRun && dto.riderOffsetXRun != 0 ? dto.riderOffsetXRun : dto.riderOffsetX;
        dx = (cdir == 1) ? rawDx : -rawDx;

        int baseDy = dto.riderOffsetY;
        if (mountState == MOUNT_STATE_RUN && dto.riderOffsetYRun > 0)
        {
            baseDy = dto.riderOffsetYRun;
        }
        else if (mountState == MOUNT_STATE_JUMP && dto.riderOffsetYJump > 0)
        {
            baseDy = dto.riderOffsetYJump;
        }
        else if (mountState == MOUNT_STATE_FALL && dto.riderOffsetYFall > 0)
        {
            baseDy = dto.riderOffsetYFall;
        }

        // Auto-seat fallback using live BODY_ALL bone for any Spine mount without manual riderOffsetX/Y
        if (dto.riderOffsetY <= 0 && dto.riderOffsetX == 0 && entityKey != 0)
        {
            if (TryGetMountSeatLogicalPos(folderPrefix, dto, 0, 0, cdir, entityKey, "BODY_ALL", out float seatDx, out float seatY))
            {
                dx = Mathf.RoundToInt(seatDx);
                dy = Mathf.Max(0, Mathf.RoundToInt(-seatY) - 6);
                rideCf = isRun ? dto.riderCfRun : dto.riderCfIdle;
                return true;
            }
        }

        // Apply subtle live vertical bobbing synced to the active Spine riderBone (or BODY_ALL fallback)
        int bobDy = 0;
        if (entityKey != 0)
        {
            int tabId = GameContext.Current != null ? GameContext.Current.TabId : 0;
            SpineRuntimeKey key = new SpineRuntimeKey
            {
                TabId = tabId,
                EntityId = entityKey,
                FolderPrefix = folderPrefix
            };
            if (_runtimes.TryGetValue(key, out EntitySpineRuntime rt) && rt != null)
            {
                if (!string.IsNullOrEmpty(dto.riderBone) && dto.riderBoneScale > 0.001f)
                {
                    bobDy = Mathf.RoundToInt(Mathf.Clamp(rt.CachedRiderDeltaY, -6f, 10f));
                }
                else if (rt.SeatBone != null)
                {
                    float scale = (dto.scale > 0.0001f) ? dto.scale : 0.32f;
                    bobDy = Mathf.RoundToInt(Mathf.Clamp((rt.SeatBone.WorldY - rt.RiderBoneBaseY) * scale * 0.75f, -6f, 10f));
                }
            }
        }

        dy = baseDy + bobDy;
        rideCf = isRun ? dto.riderCfRun : dto.riderCfIdle;
        return true;
    }

    public static bool TryGetMountSeatLogicalPos(
        string folderPrefix,
        VfxSpineDto dto,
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
        if (!HasValidSpineConfig(dto)) return false;

        int tabId = GameContext.Current != null ? GameContext.Current.TabId : 0;
        SpineRuntimeKey key = new SpineRuntimeKey
        {
            TabId = tabId,
            EntityId = entityKey,
            FolderPrefix = folderPrefix
        };
        if (!_runtimes.TryGetValue(key, out EntitySpineRuntime rt) || rt == null || rt.Skeleton == null)
        {
            return false;
        }

        Bone bone = rt.SeatBone;
        if (!string.IsNullOrEmpty(preferredBoneName))
        {
            if (bone == null || !string.Equals(bone.Data.Name, preferredBoneName, StringComparison.Ordinal))
            {
                Bone found = rt.Skeleton.FindBone(preferredBoneName);
                if (found != null)
                {
                    bone = found;
                    rt.SeatBone = found;
                }
            }
        }
        if (bone == null)
        {
            bone = rt.RiderBone ?? rt.Skeleton.RootBone;
        }
        if (bone == null) return false;

        int dir = (cdir == 1) ? 1 : -1;
        int defFacing = (dto.defaultFacing < 0) ? -1 : 1;
        bool flipX = (dir != defFacing);
        float scale = (dto.scale > 0.0001f) ? dto.scale : 0.32f;
        float mountLogicalX = cx + dto.offsetX * dir;
        float mountLogicalY = cy + dto.offsetY;

        seatLogicalX = mountLogicalX + (flipX ? -bone.WorldX : bone.WorldX) * scale;
        seatLogicalY = mountLogicalY - bone.WorldY * scale;
        return true;
    }

    public static bool TryPaintMount(
        mGraphics g,
        string folderPrefix,
        VfxSpineDto dto,
        Color assetTint,
        int cx,
        int cy,
        int cdir,
        int mountState,
        int entityKey,
        bool isTopPass)
    {
        if (g == null || !HasValidSpineConfig(dto)) return false;
        if (!GkkQuadBatcher.IsActive) return true;

        float now = Time.realtimeSinceStartup;
        LoadedSpinePackage pkg = GetOrLoadPackage(folderPrefix, dto, now);
        if (pkg == null || pkg.SkeletonData == null) return true;

        string targetAnim = ResolveMountAnimationName(pkg.SkeletonData, dto, mountState, out bool shouldLoop);
        EntitySpineRuntime rt = GetAndStepRuntime(folderPrefix, dto, pkg, entityKey, targetAnim, shouldLoop, now);
        if (rt == null || rt.Skeleton == null) return true;

        if (!ShouldDrawPass(dto, rt.SplitSlotIndex, isTopPass, out int slotStart, out int slotEnd))
        {
            return true;
        }

        int dir = (cdir == 1) ? 1 : -1;
        int defFacing = (dto.defaultFacing < 0) ? -1 : 1;
        bool flipX = (dir != defFacing);

        float scale = (dto.scale > 0.0001f) ? dto.scale : 0.32f;
        float logicalX = cx + dto.offsetX * dir;
        float logicalY = cy + dto.offsetY;

        float zoom = mGraphics.zoomLevel;
        g.getPixelTransformAndClip(out float tx, out float ty, out bool hasClip, out float clipX0, out float clipY0, out float clipX1, out float clipY1);

        float originPxX = logicalX * zoom + tx;
        float originPxY = logicalY * zoom + ty;
        float scalePxX = flipX ? -(scale * zoom) : (scale * zoom);
        float scalePxY = scale * zoom;

        float alpha = Mathf.Clamp01((dto.alpha <= 0f ? 1f : dto.alpha) * assetTint.a);
        Color finalTint = new Color(assetTint.r, assetTint.g, assetTint.b, alpha);

        RenderSkeletonSlice(rt.Skeleton, slotStart, slotEnd, originPxX, originPxY, scalePxX, scalePxY, finalTint, hasClip, clipX0, clipY0, clipX1, clipY1);
        return true;
    }

    public static bool TryPaintMountUIBox(
        mGraphics g,
        string folderPrefix,
        VfxSpineDto dto,
        Color assetTint,
        int partId,
        int boxX,
        int boxY,
        int boxW,
        int boxH)
    {
        if (g == null || !HasValidSpineConfig(dto)) return false;
        if (!GkkQuadBatcher.IsActive) return true;

        float now = Time.realtimeSinceStartup;
        LoadedSpinePackage pkg = GetOrLoadPackage(folderPrefix, dto, now);
        if (pkg == null || pkg.SkeletonData == null) return true;

        string targetAnim = ResolveMountAnimationName(pkg.SkeletonData, dto, MOUNT_STATE_IDLE, out bool shouldLoop);
        int uiEntityKey = unchecked((int)(0x55494258 ^ (partId * 16777619)));
        EntitySpineRuntime rt = GetAndStepRuntime(folderPrefix, dto, pkg, uiEntityKey, targetAnim, shouldLoop, now);
        if (rt == null || rt.Skeleton == null) return true;

        float minX, maxX, minY, maxY;
        if (dto.uiBoundsMaxX > dto.uiBoundsMinX && dto.uiBoundsMaxY > dto.uiBoundsMinY)
        {
            minX = dto.uiBoundsMinX;
            maxX = dto.uiBoundsMaxX;
            minY = dto.uiBoundsMinY;
            maxY = dto.uiBoundsMaxY;
        }
        else
        {
            float sw = pkg.SkeletonData.Width > 1f ? pkg.SkeletonData.Width : 320f;
            float sh = pkg.SkeletonData.Height > 1f ? pkg.SkeletonData.Height : 280f;
            minX = pkg.SkeletonData.X;
            maxX = minX + sw;
            minY = pkg.SkeletonData.Y;
            maxY = minY + sh;
        }

        float boundsW = Mathf.Max(16f, maxX - minX);
        float boundsH = Mathf.Max(16f, maxY - minY);
        float baseScale = (dto.scale > 0.0001f) ? dto.scale : 0.32f;
        float maxW = Mathf.Max(24f, boxW - 10f);
        float maxH = Mathf.Max(24f, boxH - 10f);
        float fitScale = Mathf.Min(baseScale, Mathf.Min(maxW / boundsW, maxH / boundsH));

        bool flipUI = (dto.defaultFacing < 0);
        float centerSpineX = (minX + maxX) * 0.5f;
        float centerSpineY = (minY + maxY) * 0.5f;
        float logicalOriginX = flipUI
            ? (boxX + boxW * 0.5f + centerSpineX * fitScale)
            : (boxX + boxW * 0.5f - centerSpineX * fitScale);
        float logicalOriginY = boxY + boxH * 0.5f + centerSpineY * fitScale;

        bool wasClip = g.getClipState(out int oldCx, out int oldCy, out int oldCw, out int oldCh, out int oldCtx, out int oldCty);
        g.setClip(boxX + 1, boxY + 1, boxW - 2, boxH - 2);
        try
        {
            float zoom = mGraphics.zoomLevel;
            g.getPixelTransformAndClip(out float tx, out float ty, out bool hasClip, out float clipX0, out float clipY0, out float clipX1, out float clipY1);

            float originPxX = logicalOriginX * zoom + tx;
            float originPxY = logicalOriginY * zoom + ty;
            float scalePxX = flipUI ? -(fitScale * zoom) : (fitScale * zoom);
            float scalePxY = fitScale * zoom;
            float alpha = Mathf.Clamp01((dto.alpha <= 0f ? 1f : dto.alpha) * assetTint.a);
            Color finalTint = new Color(assetTint.r, assetTint.g, assetTint.b, alpha);

            RenderSkeletonSlice(rt.Skeleton, 0, rt.Skeleton.DrawOrder.Count - 1, originPxX, originPxY, scalePxX, scalePxY, finalTint, hasClip, clipX0, clipY0, clipX1, clipY1);
        }
        finally
        {
            g.restoreClipState(wasClip, oldCx, oldCy, oldCw, oldCh, oldCtx, oldCty);
        }
        return true;
    }

    public static bool TryPaintGeneric(
        mGraphics g,
        string folderPrefix,
        VfxSpineDto dto,
        Color assetTint,
        float anchorX,
        float anchorY,
        int dir,
        int entityKey,
        bool isTopPass,
        bool drawBothPasses)
    {
        if (g == null || !HasValidSpineConfig(dto)) return false;
        if (!GkkQuadBatcher.IsActive) return true;

        float now = Time.realtimeSinceStartup;
        LoadedSpinePackage pkg = GetOrLoadPackage(folderPrefix, dto, now);
        if (pkg == null || pkg.SkeletonData == null) return true;

        string animName = ResolveGenericAnimationName(pkg.SkeletonData, dto);
        EntitySpineRuntime rt = GetAndStepRuntime(folderPrefix, dto, pkg, entityKey, animName, dto.loop, now);
        if (rt == null || rt.Skeleton == null) return true;

        int slotStart, slotEnd;
        if (drawBothPasses)
        {
            slotStart = 0;
            slotEnd = rt.Skeleton.DrawOrder.Count - 1;
        }
        else if (!ShouldDrawPass(dto, rt.SplitSlotIndex, isTopPass, out slotStart, out slotEnd))
        {
            return true;
        }

        int normDir = (dir >= 0) ? 1 : -1;
        int defFacing = (dto.defaultFacing < 0) ? -1 : 1;
        bool flipX = dto.mirrorWithChar && (normDir != defFacing);

        float scale = (dto.scale > 0.0001f) ? dto.scale : 0.32f;
        float logicalX = anchorX + (dto.mirrorWithChar ? (dto.offsetX * normDir) : dto.offsetX);
        float logicalY = anchorY + dto.offsetY;

        float zoom = mGraphics.zoomLevel;
        g.getPixelTransformAndClip(out float tx, out float ty, out bool hasClip, out float clipX0, out float clipY0, out float clipX1, out float clipY1);

        float originPxX = logicalX * zoom + tx;
        float originPxY = logicalY * zoom + ty;
        float scalePxX = flipX ? -(scale * zoom) : (scale * zoom);
        float scalePxY = scale * zoom;

        float alpha = Mathf.Clamp01((dto.alpha <= 0f ? 1f : dto.alpha) * assetTint.a);
        Color finalTint = new Color(assetTint.r, assetTint.g, assetTint.b, alpha);

        RenderSkeletonSlice(rt.Skeleton, slotStart, slotEnd, originPxX, originPxY, scalePxX, scalePxY, finalTint, hasClip, clipX0, clipY0, clipX1, clipY1);
        return true;
    }

    private static bool ShouldDrawPass(VfxSpineDto dto, int splitIdx, bool isTopPass, out int slotStart, out int slotEnd)
    {
        slotStart = 0;
        slotEnd = int.MaxValue;

        if (splitIdx >= 0)
        {
            if (!isTopPass)
            {
                slotStart = 0;
                slotEnd = splitIdx;
            }
            else
            {
                slotStart = splitIdx + 1;
                slotEnd = int.MaxValue;
            }
            return true;
        }

        bool wantTop = !string.IsNullOrEmpty(dto.bodyLayer)
            && string.Equals(dto.bodyLayer, "top", StringComparison.OrdinalIgnoreCase);
        return isTopPass == wantTop;
    }

    private static string ResolvePackagePrefix(string folderPrefix, VfxSpineDto dto)
    {
        string pkg = !string.IsNullOrEmpty(dto.package) ? dto.package : folderPrefix;
        pkg = pkg.Replace('\\', '/').TrimStart('/');
        if (!pkg.EndsWith("/")) pkg += "/";
        return pkg;
    }

    private static LoadedSpinePackage GetOrLoadPackage(string folderPrefix, VfxSpineDto dto, float now)
    {
        string pkgPrefix = ResolvePackagePrefix(folderPrefix, dto);
        string pkgKey = pkgPrefix + "|" + dto.atlas + "|" + dto.skeleton;

        if (_packages.TryGetValue(pkgKey, out LoadedSpinePackage existing))
        {
            existing.LastUsedTime = now;
            return existing.LoadFailed ? null : existing;
        }

        LoadedSpinePackage loaded = new LoadedSpinePackage
        {
            PackageKey = pkgKey,
            LastUsedTime = now
        };

        try
        {
            string atlasKey = pkgPrefix + dto.atlas.Replace('\\', '/').TrimStart('/');
            string skelKey = pkgPrefix + dto.skeleton.Replace('\\', '/').TrimStart('/');

            byte[] atlasBytes = GkkAssetPackManager.LoadVfxBytes(atlasKey);
            byte[] skelBytes = GkkAssetPackManager.LoadVfxBytes(skelKey);
            if (atlasBytes == null || atlasBytes.Length == 0 || skelBytes == null || skelBytes.Length == 0)
            {
                Debug.LogWarning("[SpineVfx] Missing Spine data in pack: atlas=" + atlasKey + " skel=" + skelKey);
                loaded.LoadFailed = true;
                _packages[pkgKey] = loaded;
                return null;
            }

            GkkSpineTextureLoader texLoader = new GkkSpineTextureLoader(pkgPrefix);
            Atlas atlas;
            using (StringReader sr = new StringReader(Encoding.UTF8.GetString(atlasBytes)))
            {
                atlas = new Atlas(sr, pkgPrefix, texLoader);
            }

            AtlasAttachmentLoader attLoader = new AtlasAttachmentLoader(atlas);
            SkeletonData skelData;
            if (skelKey.EndsWith(".skel", StringComparison.OrdinalIgnoreCase))
            {
                SkeletonBinary binary = new SkeletonBinary(attLoader) { Scale = 1f };
                using (MemoryStream ms = new MemoryStream(skelBytes, false))
                {
                    skelData = binary.ReadSkeletonData(ms);
                }
            }
            else
            {
                SkeletonJson json = new SkeletonJson(attLoader) { Scale = 1f };
                using (StringReader sr = new StringReader(Encoding.UTF8.GetString(skelBytes)))
                {
                    skelData = json.ReadSkeletonData(sr);
                }
            }

            loaded.Atlas = atlas;
            loaded.SkeletonData = skelData;
            loaded.TexLoader = texLoader;
            _packages[pkgKey] = loaded;
            return loaded;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[SpineVfx] Failed loading Spine package " + pkgKey + ": " + e.Message);
            loaded.Dispose();
            loaded.LoadFailed = true;
            _packages[pkgKey] = loaded;
            return null;
        }
    }

    private static EntitySpineRuntime GetAndStepRuntime(
        string folderPrefix,
        VfxSpineDto dto,
        LoadedSpinePackage pkg,
        int entityKey,
        string animName,
        bool loop,
        float now)
    {
        int tabId = GameContext.Current != null ? GameContext.Current.TabId : 0;
        SpineRuntimeKey key = new SpineRuntimeKey
        {
            TabId = tabId,
            EntityId = entityKey,
            FolderPrefix = folderPrefix
        };

        if (!_runtimes.TryGetValue(key, out EntitySpineRuntime rt) || rt == null || !ReferenceEquals(rt.Package, pkg))
        {
            Skeleton sk = new Skeleton(pkg.SkeletonData);
            AnimationStateData stateData = new AnimationStateData(pkg.SkeletonData);
            stateData.DefaultMix = (dto.mixDuration >= 0f) ? dto.mixDuration : 0.14f;
            Spine.AnimationState state = new Spine.AnimationState(stateData);

            ApplySkin(sk, pkg.SkeletonData, dto.skin);
            sk.SetSlotsToSetupPose();

            int splitIdx = -1;
            if (!string.IsNullOrEmpty(dto.splitSlot))
            {
                Slot s = sk.FindSlot(dto.splitSlot);
                if (s != null)
                {
                    splitIdx = sk.DrawOrder.IndexOf(s);
                }
            }

            Bone rBone = !string.IsNullOrEmpty(dto.riderBone) ? sk.FindBone(dto.riderBone) : null;
            Bone sBone = sk.FindBone("BODY_ALL") ?? rBone ?? sk.RootBone;
            sk.UpdateWorldTransform();
            float rBaseY = (rBone != null) ? rBone.WorldY : 0f;

            rt = new EntitySpineRuntime
            {
                Package = pkg,
                Skeleton = sk,
                AnimState = state,
                AppliedSkin = dto.skin ?? "default",
                SplitSlotIndex = splitIdx,
                RiderBone = rBone,
                RiderBoneBaseY = rBaseY,
                SeatBone = sBone,
                LastTickTime = now,
                LastSeenTime = now
            };

            if (!string.IsNullOrEmpty(animName))
            {
                TrackEntry te = state.SetAnimation(0, animName, loop);
                if (te != null && loop)
                {
                    // Phase-shift slightly by entityKey so two bears standing side-by-side don't breathe in lockstep
                    float dur = te.Animation != null ? te.Animation.Duration : 0f;
                    if (dur > 0.05f)
                    {
                        te.TrackTime = ((entityKey & 31) / 32f) * dur;
                    }
                }
                rt.ActiveAnimName = animName;
                state.Apply(sk);
                sk.UpdateWorldTransform();
                UpdateRiderBoneDelta(rt, dto);
            }

            _runtimes[key] = rt;
            return rt;
        }

        rt.LastSeenTime = now;

        // Switch animation smoothly if state changed (idle/run/jump/fall)
        bool animSwitched = false;
        if (!string.IsNullOrEmpty(animName) && !string.Equals(rt.ActiveAnimName, animName, StringComparison.Ordinal))
        {
            rt.AnimState.SetAnimation(0, animName, loop);
            rt.ActiveAnimName = animName;
            animSwitched = true;
        }

        // Step AT MOST ONCE per rendered frame across Bottom + Top passes
        float dt = now - rt.LastTickTime;
        if (dt <= 0.0001f && !animSwitched)
        {
            return rt;
        }
        rt.LastTickTime = now;
        if (dt > 0.05f) dt = 0.05f;
        if (dt < 0f) dt = 0f;

        if (GameCanvas.lowGraphic && !animSwitched)
        {
            rt.AccumulatedDt += dt;
            if (rt.AccumulatedDt < LOW_GRAPHIC_STEP_INTERVAL)
            {
                return rt;
            }
            dt = rt.AccumulatedDt;
            rt.AccumulatedDt = 0f;
        }

        float ts = (dto.timeScale > 0.01f) ? dto.timeScale : 1f;
        rt.AnimState.Update(dt * ts);
        rt.AnimState.Apply(rt.Skeleton);
        rt.Skeleton.UpdateWorldTransform();
        UpdateRiderBoneDelta(rt, dto);
        return rt;
    }

    private static void UpdateRiderBoneDelta(EntitySpineRuntime rt, VfxSpineDto dto)
    {
        if (rt.RiderBone == null || dto.riderBoneScale <= 0.001f)
        {
            rt.CachedRiderDeltaY = 0f;
            return;
        }
        float scale = (dto.scale > 0.0001f) ? dto.scale : 0.32f;
        rt.CachedRiderDeltaY = (rt.RiderBone.WorldY - rt.RiderBoneBaseY) * scale * dto.riderBoneScale;
    }

    private static void ApplySkin(Skeleton sk, SkeletonData data, string skinSpec)
    {
        if (string.IsNullOrEmpty(skinSpec) || string.Equals(skinSpec, "default", StringComparison.OrdinalIgnoreCase))
        {
            if (data.DefaultSkin != null) sk.SetSkin(data.DefaultSkin);
            return;
        }

        if (skinSpec.IndexOf(',') >= 0)
        {
            Skin combined = new Skin("gkk_combined");
            if (data.DefaultSkin != null) combined.AddSkin(data.DefaultSkin);
            string[] parts = skinSpec.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim();
                if (string.IsNullOrEmpty(p)) continue;
                Skin found = data.FindSkin(p);
                if (found != null) combined.AddSkin(found);
            }
            sk.SetSkin(combined);
        }
        else
        {
            Skin found = data.FindSkin(skinSpec.Trim());
            if (found != null)
            {
                sk.SetSkin(found);
            }
            else if (data.DefaultSkin != null)
            {
                sk.SetSkin(data.DefaultSkin);
            }
        }
    }

    private static string ResolveMountAnimationName(SkeletonData data, VfxSpineDto dto, int mountState, out bool loop)
    {
        loop = true;
        string preferred = null;
        switch (mountState)
        {
            case MOUNT_STATE_RUN:
                preferred = !string.IsNullOrEmpty(dto.runAnim) ? dto.runAnim : "run";
                loop = true;
                break;
            case MOUNT_STATE_JUMP:
                preferred = !string.IsNullOrEmpty(dto.jumpAnim) ? dto.jumpAnim : "jump";
                loop = dto.loopJump;
                break;
            case MOUNT_STATE_FALL:
                preferred = !string.IsNullOrEmpty(dto.fallAnim) ? dto.fallAnim : "fall";
                loop = dto.loopFall;
                break;
            default:
                preferred = !string.IsNullOrEmpty(dto.idleAnim) ? dto.idleAnim : "idle";
                loop = true;
                break;
        }

        if (!string.IsNullOrEmpty(preferred) && data.FindAnimation(preferred) != null)
        {
            return preferred;
        }
        if (!string.IsNullOrEmpty(dto.idleAnim) && data.FindAnimation(dto.idleAnim) != null)
        {
            loop = true;
            return dto.idleAnim;
        }
        if (data.Animations != null && data.Animations.Count > 0)
        {
            loop = true;
            return data.Animations.Items[0].Name;
        }
        return null;
    }

    private static string ResolveGenericAnimationName(SkeletonData data, VfxSpineDto dto)
    {
        if (!string.IsNullOrEmpty(dto.anim) && data.FindAnimation(dto.anim) != null) return dto.anim;
        if (!string.IsNullOrEmpty(dto.idleAnim) && data.FindAnimation(dto.idleAnim) != null) return dto.idleAnim;
        if (data.Animations != null && data.Animations.Count > 0) return data.Animations.Items[0].Name;
        return null;
    }

    internal static void RenderSkeletonSlice(
        Skeleton sk,
        int slotStart,
        int slotEnd,
        float originPxX,
        float originPxY,
        float scalePxX,
        float scalePxY,
        Color tint,
        bool hasClip,
        float clipX0,
        float clipY0,
        float clipX1,
        float clipY1)
    {
        ExposedList<Slot> drawOrder = sk.DrawOrder;
        int totalSlots = drawOrder.Count;
        if (totalSlots <= 0) return;

        int start = slotStart < 0 ? 0 : slotStart;
        int end = slotEnd >= totalSlots ? (totalSlots - 1) : slotEnd;
        if (start > end) return;

        Slot[] slots = drawOrder.Items;
        float skR = sk.R * tint.r;
        float skG = sk.G * tint.g;
        float skB = sk.B * tint.b;
        float skA = sk.A * tint.a;

        _clipper.ClipEnd();

        for (int i = start; i <= end; i++)
        {
            Slot slot = slots[i];
            Attachment att = slot.Attachment;
            if (att == null)
            {
                _clipper.ClipEnd(slot);
                continue;
            }

            ClippingAttachment clipAtt = att as ClippingAttachment;
            if (clipAtt != null)
            {
                _clipper.ClipStart(slot, clipAtt);
                continue;
            }

            Texture2D tex = null;
            float[] uvs = null;
            int[] tris = null;
            int triCount = 0;
            int vertCount = 0;
            float ar = 1f, ag = 1f, ab = 1f, aa = 1f;

            RegionAttachment region = att as RegionAttachment;
            if (region != null)
            {
                AtlasRegion arObj = region.RendererObject as AtlasRegion;
                tex = (arObj != null && arObj.page != null) ? (arObj.page.rendererObject as Texture2D) : null;
                if (tex != null)
                {
                    region.ComputeWorldVertices(slot.Bone, _worldVerts, 0, 2);
                    vertCount = 8;
                    uvs = region.UVs;
                    tris = QuadTriangles;
                    triCount = 6;
                    ar = region.R; ag = region.G; ab = region.B; aa = region.A;
                }
            }
            else
            {
                MeshAttachment mesh = att as MeshAttachment;
                if (mesh != null)
                {
                    AtlasRegion arObj = mesh.RendererObject as AtlasRegion;
                    tex = (arObj != null && arObj.page != null) ? (arObj.page.rendererObject as Texture2D) : null;
                    if (tex != null)
                    {
                        vertCount = mesh.WorldVerticesLength;
                        if (_worldVerts.Length < vertCount)
                        {
                            _worldVerts = new float[Mathf.Max(vertCount * 2, 2048)];
                        }
                        mesh.ComputeWorldVertices(slot, 0, vertCount, _worldVerts, 0, 2);
                        uvs = mesh.UVs;
                        tris = mesh.Triangles;
                        triCount = tris != null ? tris.Length : 0;
                        ar = mesh.R; ag = mesh.G; ab = mesh.B; aa = mesh.A;
                    }
                }
            }

            if (tex != null && triCount >= 3)
            {
                float ca = skA * slot.A * aa;
                if (ca > 0.004f)
                {
                    Color32 c32 = new Color32(
                        (byte)Mathf.Clamp(Mathf.RoundToInt(skR * slot.R * ar * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(skG * slot.G * ag * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(skB * slot.B * ab * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(ca * 255f), 0, 255));

                    int blendMode = MapBlendMode(slot.Data.BlendMode);

                    if (_clipper.IsClipping)
                    {
                        _clipper.ClipTriangles(_worldVerts, vertCount, tris, triCount, uvs);
                        int cTriCount = _clipper.ClippedTriangles.Count;
                        if (cTriCount >= 3)
                        {
                            GkkQuadBatcher.PushIndexedTriangles(
                                tex,
                                _clipper.ClippedVertices.Items,
                                _clipper.ClippedUVs.Items,
                                _clipper.ClippedTriangles.Items,
                                cTriCount,
                                originPxX, originPxY, scalePxX, scalePxY,
                                c32, blendMode,
                                hasClip, clipX0, clipY0, clipX1, clipY1);
                        }
                    }
                    else
                    {
                        GkkQuadBatcher.PushIndexedTriangles(
                            tex,
                            _worldVerts,
                            uvs,
                            tris,
                            triCount,
                            originPxX, originPxY, scalePxX, scalePxY,
                            c32, blendMode,
                            hasClip, clipX0, clipY0, clipX1, clipY1);
                    }
                }
            }

            _clipper.ClipEnd(slot);
        }

        _clipper.ClipEnd();
    }

    private static int MapBlendMode(Spine.BlendMode bm)
    {
        switch (bm)
        {
            case Spine.BlendMode.Additive: return GkkQuadBatcher.BLEND_ADDITIVE;
            case Spine.BlendMode.Multiply: return GkkQuadBatcher.BLEND_MULTIPLY;
            case Spine.BlendMode.Screen:   return GkkQuadBatcher.BLEND_SCREEN;
            default:                       return GkkQuadBatcher.BLEND_NORMAL;
        }
    }

    private static string StripImageExt(string path)
    {
        if (string.IsNullOrEmpty(path)) return path;
        if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
        {
            return path.Substring(0, path.Length - 4);
        }
        if (path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            return path.Substring(0, path.Length - 5);
        }
        return path;
    }
}
