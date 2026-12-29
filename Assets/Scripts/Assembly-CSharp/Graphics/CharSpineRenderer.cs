using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Spine;
using UnityEngine;

/// <summary>
/// Step 1 Data-Driven Spine Character Renderer for GameKK (Android APK / PC / iOS).
///
/// Key guarantees:
///   - Loads 100% of equipment, disguise, skill, and mount-seat mapping from hot-updatable
///     custom_vfx/char_spine/char_map.json inside custom-vfx.gkkpak.
///   - Parses heavy 9+ MB SkeletonJson on a background ThreadPool worker so booting/entering
///     the map NEVER freezes the UI (characters gracefully render 2D until GPU upload finishes).
///   - Composes multi-layer skins (HEAD + ARMOR + LEG + WEAPON + CLOAK / DISGUISE) ONLY when
///     a character's appearance signature changes (O(1) per-frame equality check, zero GC).
///   - Locks mounted characters directly onto the live mount bone (default "BODY_ALL") via
///     CustomVfxRenderer.TryGetMountSeatLogicalPos for exact X/Y saddle riding motion.
///   - Respects the user Settings toggle ("Nhân vật Spine", persisted via RMS "useSpineChar")
///     and automatically caps simultaneous on-screen Spine characters on crowded maps.
/// </summary>
public static class CharSpineRenderer
{
    private const string MAP_JSON_KEY = "custom_vfx/char_spine/char_map.json";
    private const string RMS_ENABLE_KEY = "useSpineChar";
    private const float RUNTIME_IDLE_EVICT_SECONDS = 8f;
    private const float LOW_GRAPHIC_STEP_INTERVAL = 1f / 30f;

    private const int LOAD_IDLE = 0;
    private const int LOAD_BG_PARSING = 1;
    private const int LOAD_NEEDS_GPU_UPLOAD = 2;
    private const int LOAD_READY = 3;
    private const int LOAD_FAILED = 4;

    [Serializable]
    private sealed class IntStringEntry
    {
        public int k;
        public string v;
    }

    [Serializable]
    private sealed class WeaponMapEntry
    {
        public int k;
        public string skin;
        public string attackAnim;
    }

    [Serializable]
    private sealed class DisguiseMapEntry
    {
        public int k;
        public string[] skins;
    }

    [Serializable]
    private sealed class MountSeatOverrideEntry
    {
        public int mountPartId;
        public string bone;
        public float scale;
        public float offsetX;
        public float offsetY;
        public string rideAnim;
    }

    [Serializable]
    private sealed class MountRideConfigDto
    {
        public string bone = "BODY_ALL";
        public float scale = 0.36f;
        public float offsetX = 0f;
        public float offsetY = 8f;
        public string rideAnim = "ride";
        public MountSeatOverrideEntry[] perMount;
    }

    [Serializable]
    private sealed class CharDefaultsDto
    {
        public string[] maleHead;
        public string[] femaleHead;
        public string maleArmor = "M_ARMOR_5";
        public string femaleArmor = "F_ARMOR_5";
        public string maleLeg = "M_LEG_5";
        public string femaleLeg = "F_LEG_5";
        public string defaultWeapon = "WEAPON_SWORD_5";
        public string defaultAttackAnim = "attack_sword";
        public string defaultCloak = "BACK_CLOAK_5";
        public string standAnim = "stand";
        public string moveAnim = "move";
        public string jumpAnim = "jump";
        public string fallAnim = "fall";
        public string injureAnim = "injure";
        public string rideAnim = "ride";
    }

    [Serializable]
    private sealed class CharSpineMapDto
    {
        public int version = 1;
        public string package = "custom_vfx/spine/char_base/";
        public string skeleton = "char_base.json";
        public string atlas = "char_base.atlas";
        public float scale = 0.36f;
        public float offsetX = 0f;
        public float offsetY = 0f;
        public int defaultFacing = 1;
        public float mixDuration = 0.12f;
        public float timeScale = 1.0f;
        public int maxVisibleSpineChars = 28;
        public MountRideConfigDto mountRide;
        public CharDefaultsDto defaults;
        public IntStringEntry[] armorByPart;
        public IntStringEntry[] legByPart;
        public WeaponMapEntry[] weaponByItem;
        public WeaponMapEntry[] weaponByFashion;
        public WeaponMapEntry[] weaponByPart;
        public IntStringEntry[] cloakByFashion;
        public DisguiseMapEntry[] disguiseByHeadPart;
        public DisguiseMapEntry[] disguiseByFashion;
        public IntStringEntry[] skillAnim;
    }

    private sealed class DeferredPageRef
    {
        public AtlasPage Page;
        public string PackKey;
    }

    /// <summary>
    /// Thread-safe TextureLoader used on the background ThreadPool worker.
    /// Atlas.Load already parses size: W,H from the .atlas file and computes UVs before calling Load(),
    /// so we defer actual UnityEngine.Texture2D creation to the Main Thread.
    /// </summary>
    private sealed class DeferredAtlasTextureLoader : TextureLoader
    {
        private readonly string _pkgPrefix;
        public readonly List<DeferredPageRef> PendingPages = new List<DeferredPageRef>(4);
        public readonly List<Texture2D> UploadedTextures = new List<Texture2D>(4);

        public DeferredAtlasTextureLoader(string pkgPrefix)
        {
            _pkgPrefix = pkgPrefix ?? string.Empty;
        }

        public void Load(AtlasPage page, string path)
        {
            string clean = (path ?? string.Empty).Replace('\\', '/');
            if (!string.IsNullOrEmpty(_pkgPrefix) && !clean.StartsWith(_pkgPrefix, StringComparison.OrdinalIgnoreCase))
            {
                int slash = clean.LastIndexOf('/');
                string fileName = (slash >= 0) ? clean.Substring(slash + 1) : clean;
                clean = _pkgPrefix + fileName;
            }
            PendingPages.Add(new DeferredPageRef
            {
                Page = page,
                PackKey = StripImageExt(clean)
            });
        }

        public void Unload(object texture)
        {
            Texture2D tex = texture as Texture2D;
            if (tex != null)
            {
                UploadedTextures.Remove(tex);
                UnityEngine.Object.Destroy(tex);
            }
        }

        public bool UploadAllOnMainThread()
        {
            bool anyOk = false;
            for (int i = 0; i < PendingPages.Count; i++)
            {
                DeferredPageRef pref = PendingPages[i];
                if (pref == null || pref.Page == null) continue;
                Texture2D tex = GkkAssetPackManager.LoadVfxTextureDirect(pref.PackKey, false);
                if (tex != null)
                {
                    tex.wrapMode = (pref.Page.uWrap == TextureWrap.Repeat || pref.Page.vWrap == TextureWrap.Repeat)
                        ? TextureWrapMode.Repeat
                        : TextureWrapMode.Clamp;
                    tex.filterMode = (pref.Page.magFilter == TextureFilter.Nearest)
                        ? FilterMode.Point
                        : FilterMode.Bilinear;
                    pref.Page.rendererObject = tex;
                    // Preserve declared .atlas dimensions when present (auto-fixes atlas/PNG size mismatches)
                    if (pref.Page.width <= 0 || pref.Page.height <= 0)
                    {
                        pref.Page.width = tex.width;
                        pref.Page.height = tex.height;
                    }
                    UploadedTextures.Add(tex);
                    anyOk = true;
                }
                else
                {
                    Debug.LogWarning("[CharSpine] Missing texture page in pack: " + pref.PackKey);
                }
            }
            return anyOk;
        }

        public void DisposeAll()
        {
            for (int i = 0; i < UploadedTextures.Count; i++)
            {
                if (UploadedTextures[i] != null)
                {
                    UnityEngine.Object.Destroy(UploadedTextures[i]);
                }
            }
            UploadedTextures.Clear();
            PendingPages.Clear();
        }
    }

    private sealed class CharSpinePackage
    {
        public CharSpineMapDto Map;
        public Atlas Atlas;
        public SkeletonData SkeletonData;
        public DeferredAtlasTextureLoader TexLoader;

        public Dictionary<int, string> ArmorByPart;
        public Dictionary<int, string> LegByPart;
        public Dictionary<int, WeaponMapEntry> WeaponByItem;
        public Dictionary<int, WeaponMapEntry> WeaponByFashion;
        public Dictionary<int, WeaponMapEntry> WeaponByPart;
        public Dictionary<int, string> CloakByFashion;
        public Dictionary<int, string[]> DisguiseByHeadPart;
        public Dictionary<int, string[]> DisguiseByFashion;
        public Dictionary<int, string> SkillAnim;
        public Dictionary<int, MountSeatOverrideEntry> MountOverrides;

        public void Dispose()
        {
            if (Atlas != null)
            {
                try { Atlas.Dispose(); } catch { }
                Atlas = null;
            }
            if (TexLoader != null)
            {
                TexLoader.DisposeAll();
                TexLoader = null;
            }
            SkeletonData = null;
        }
    }

    private struct CharRuntimeKey : IEquatable<CharRuntimeKey>
    {
        public int TabId;
        public int CharId;

        public bool Equals(CharRuntimeKey other)
        {
            return TabId == other.TabId && CharId == other.CharId;
        }

        public override bool Equals(object obj)
        {
            return obj is CharRuntimeKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (TabId * 397) ^ CharId;
            }
        }
    }

    private struct CharAppearanceKey : IEquatable<CharAppearanceKey>
    {
        public int Gender;
        public short Head;
        public short Body;
        public short Leg;
        public short Wp;
        public int WpItemId;
        public short IdBody;
        public short IdHair;
        public short IdMatNa;
        public short IdWeapon;
        public short IdPp;
        public bool HideMask;
        public bool HideFashion;
        public bool HideWeapon;

        public bool Equals(CharAppearanceKey other)
        {
            return Gender == other.Gender
                && Head == other.Head
                && Body == other.Body
                && Leg == other.Leg
                && Wp == other.Wp
                && WpItemId == other.WpItemId
                && IdBody == other.IdBody
                && IdHair == other.IdHair
                && IdMatNa == other.IdMatNa
                && IdWeapon == other.IdWeapon
                && IdPp == other.IdPp
                && HideMask == other.HideMask
                && HideFashion == other.HideFashion
                && HideWeapon == other.HideWeapon;
        }

        public override bool Equals(object obj)
        {
            return obj is CharAppearanceKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int h = Gender;
                h = (h * 397) ^ Head;
                h = (h * 397) ^ Body;
                h = (h * 397) ^ Leg;
                h = (h * 397) ^ Wp;
                h = (h * 397) ^ WpItemId;
                h = (h * 397) ^ IdBody;
                h = (h * 397) ^ IdHair;
                h = (h * 397) ^ IdMatNa;
                h = (h * 397) ^ IdWeapon;
                h = (h * 397) ^ IdPp;
                h = (h * 397) ^ (HideMask ? 1 : 0) ^ (HideFashion ? 2 : 0) ^ (HideWeapon ? 4 : 0);
                return h;
            }
        }
    }

    private sealed class CharSpineRuntime
    {
        public CharSpinePackage Package;
        public Skeleton Skeleton;
        public Spine.AnimationState AnimState;
        public CharAppearanceKey Appearance;
        public bool AppearanceInitialized;
        public string AttackAnimName;
        public string ActiveAnimName;
        public bool ActiveAnimLoop;
        public int LastSkillIndex;
        public bool WasAttacking;
        public float LastTickTime;
        public float LastSeenTime;
        public float AccumulatedDt;
    }

    private static readonly object _loadLock = new object();
    private static volatile int _loadState = LOAD_IDLE;
    private static int _loadGeneration = 0;
    private static CharSpinePackage _readyPackage = null;
    private static CharSpinePackage _pendingPackage = null;

    private static readonly Dictionary<CharRuntimeKey, CharSpineRuntime> _runtimes = new Dictionary<CharRuntimeKey, CharSpineRuntime>(64);
    private static readonly List<CharRuntimeKey> _evictList = new List<CharRuntimeKey>(32);
    private static readonly List<string> _scratchSkins = new List<string>(8);

    private static bool _settingLoaded = false;
    private static bool _enabled = true;

    private static int _lastDrawFrame = -1;
    private static int _drawnThisFrame = 0;
    private static float _nextLoadAttemptTime = 0f;

    /// <summary>
    /// Global user setting toggle ("Nhân vật Spine"). Defaults to ON when never explicitly disabled.
    /// </summary>
    public static bool IsEnabled
    {
        get
        {
            if (!_settingLoaded)
            {
                _settingLoaded = true;
                try
                {
                    int saved = RMS.loadRMSInt(RMS_ENABLE_KEY);
                    _enabled = (saved != 2);
                }
                catch
                {
                    _enabled = true;
                }
            }
            return _enabled;
        }
        set
        {
            _settingLoaded = true;
            _enabled = value;
            try
            {
                RMS.saveRMSInt(RMS_ENABLE_KEY, value ? 1 : 2);
            }
            catch
            {
            }
            if (value)
            {
                PrewarmAsync();
            }
        }
    }

    public static bool IsReady
    {
        get { return _loadState == LOAD_READY && _readyPackage != null && _readyPackage.SkeletonData != null; }
    }

    public static void ClearCache()
    {
        lock (_loadLock)
        {
            _loadGeneration++;
            _loadState = LOAD_IDLE;
            if (_pendingPackage != null)
            {
                _pendingPackage.Dispose();
                _pendingPackage = null;
            }
        }
        _runtimes.Clear();
        if (_readyPackage != null)
        {
            _readyPackage.Dispose();
            _readyPackage = null;
        }
        _nextLoadAttemptTime = 0f;
    }

    public static void TickEviction(float now)
    {
        if (_runtimes.Count == 0) return;
        _evictList.Clear();
        foreach (var kv in _runtimes)
        {
            if (kv.Value == null || (now - kv.Value.LastSeenTime) > RUNTIME_IDLE_EVICT_SECONDS)
            {
                _evictList.Add(kv.Key);
            }
        }
        for (int i = 0; i < _evictList.Count; i++)
        {
            _runtimes.Remove(_evictList[i]);
        }
    }

    public static void PrewarmAsync()
    {
        if (!IsEnabled) return;
        if (_loadState == LOAD_READY || _loadState == LOAD_BG_PARSING || _loadState == LOAD_FAILED)
        {
            return;
        }
        if (_loadState == LOAD_NEEDS_GPU_UPLOAD)
        {
            FinishGpuUploadOnMainThread();
            return;
        }

        StartBackgroundLoad();
    }

    /// <summary>
    /// Returns adjusted overhead Y offset for mounted Spine characters so names/HP/titles sit cleanly above the rider.
    /// </summary>
    public static bool TryGetMountedOverheadDy(int mountPartId, out int dyHorse)
    {
        dyHorse = 0;
        if (!IsEnabled || !IsReady) return false;
        if (mountPartId <= -1 || !CustomVfxRenderer.HasMountPartOverride(mountPartId)) return false;
        int baseDy = CustomVfxRenderer.GetMountDyHorse(mountPartId);
        dyHorse = Mathf.Max(baseDy, 46);
        return true;
    }

    /// <summary>
    /// Attempts to render a character using the Step 1 Spine skeleton (on-foot or riding a mount).
    /// Returns true when drawn by Spine; returns false to fall back seamlessly to classic 2D rendering.
    /// </summary>
    public static bool TryPaintChar(
        mGraphics g,
        Char c,
        bool isMountedOnHorse,
        bool isAttacking,
        int skillTemplateId,
        int legacyMountDx,
        int legacyMountDy)
    {
        if (g == null || c == null || !IsEnabled) return false;
        if (!GkkQuadBatcher.IsActive) return false;

        // Kick off or finish async load without blocking the frame
        if (_loadState == LOAD_IDLE)
        {
            StartBackgroundLoad();
            return false;
        }
        if (_loadState == LOAD_NEEDS_GPU_UPLOAD)
        {
            if (!FinishGpuUploadOnMainThread()) return false;
        }
        if (_loadState != LOAD_READY || _readyPackage == null || _readyPackage.SkeletonData == null)
        {
            return false;
        }

        // Frustum culling (skip Spine CPU update/draw when off-screen)
        int camX0 = GameScr.cmx - 80;
        int camX1 = GameScr.cmx + GameCanvas.w + 80;
        int camY0 = GameScr.cmy - 100;
        int camY1 = GameScr.cmy + GameScr.gH + 100;
        if (c.cx < camX0 || c.cx > camX1 || c.cy < camY0 || c.cy > camY1)
        {
            return false;
        }

        // Crowded-map performance cap (always prioritize local player)
        int frame = Time.frameCount;
        if (frame != _lastDrawFrame)
        {
            _lastDrawFrame = frame;
            _drawnThisFrame = 0;
        }
        int maxVisible = (_readyPackage.Map != null && _readyPackage.Map.maxVisibleSpineChars > 0)
            ? _readyPackage.Map.maxVisibleSpineChars
            : 28;
        if (!c.me && _drawnThisFrame >= maxVisible)
        {
            return false;
        }

        CharSpinePackage pkg = _readyPackage;
        CharSpineMapDto map = pkg.Map;
        float now = Time.realtimeSinceStartup;

        CharSpineRuntime rt = GetOrCreateRuntime(pkg, c.charID, now);
        if (rt == null || rt.Skeleton == null) return false;

        // 1. Update composite skin ONLY when appearance changed (O(1) struct equality)
        CharAppearanceKey appKey = BuildAppearanceKey(c);
        if (!rt.AppearanceInitialized || !rt.Appearance.Equals(appKey))
        {
            ApplyCompositeAppearance(rt, pkg, appKey);
            rt.Appearance = appKey;
            rt.AppearanceInitialized = true;
        }

        // 2. Resolve mount seat config & animation
        MountRideConfigDto rideCfg = map.mountRide;
        MountSeatOverrideEntry mountOv = null;
        if (isMountedOnHorse && c.ID_HORSE > -1 && pkg.MountOverrides != null)
        {
            pkg.MountOverrides.TryGetValue(c.ID_HORSE, out mountOv);
        }

        string targetAnim = ResolveCharAnimation(rt, pkg, c, isMountedOnHorse, isAttacking, skillTemplateId, mountOv, out bool shouldLoop, out bool forceRestart);
        StepCharRuntime(rt, map, targetAnim, shouldLoop, forceRestart, now);

        // 3. Compute exact logical position (locked to live mount BODY_ALL bone when mounted on Spine mount)
        int dir = (c.cdir == 1) ? 1 : -1;
        int defFacing = (map.defaultFacing < 0) ? -1 : 1;
        bool flipX = (dir != defFacing);

        float scale = (map.scale > 0.0001f) ? map.scale : 0.36f;
        float logicalX = c.cx + map.offsetX * dir;
        float logicalY = c.cy + map.offsetY;

        if (isMountedOnHorse && c.ID_HORSE > -1)
        {
            string seatBoneName = (mountOv != null && !string.IsNullOrEmpty(mountOv.bone))
                ? mountOv.bone
                : (rideCfg != null && !string.IsNullOrEmpty(rideCfg.bone) ? rideCfg.bone : "BODY_ALL");
            float seatScale = (mountOv != null && mountOv.scale > 0.0001f)
                ? mountOv.scale
                : (rideCfg != null && rideCfg.scale > 0.0001f ? rideCfg.scale : scale);
            float seatOffX = (mountOv != null) ? mountOv.offsetX : (rideCfg != null ? rideCfg.offsetX : 0f);
            float seatOffY = (mountOv != null) ? mountOv.offsetY : (rideCfg != null ? rideCfg.offsetY : 8f);

            if (CustomVfxRenderer.TryGetMountSeatLogicalPos(c.ID_HORSE, c.cx, c.cy, c.cdir, c.charID, seatBoneName, out float seatX, out float seatY))
            {
                scale = seatScale;
                logicalX = seatX + seatOffX * dir;
                logicalY = seatY + seatOffY;
            }
            else
            {
                // Legacy 2D ID_HORSE mount (non-Spine)
                scale = seatScale;
                logicalX = c.cx + legacyMountDx + seatOffX * dir;
                logicalY = c.cy - legacyMountDy + seatOffY;
            }
        }

        // 4. Render via shared SpineVfxRenderer batcher
        float zoom = mGraphics.zoomLevel;
        g.getPixelTransformAndClip(out float tx, out float ty, out bool hasClip, out float clipX0, out float clipY0, out float clipX1, out float clipY1);

        float originPxX = logicalX * zoom + tx;
        float originPxY = logicalY * zoom + ty;
        float scalePxX = flipX ? -(scale * zoom) : (scale * zoom);
        float scalePxY = scale * zoom;

        SpineVfxRenderer.RenderSkeletonSlice(
            rt.Skeleton,
            0,
            rt.Skeleton.DrawOrder.Count - 1,
            originPxX,
            originPxY,
            scalePxX,
            scalePxY,
            Color.white,
            hasClip,
            clipX0,
            clipY0,
            clipX1,
            clipY1);

        _drawnThisFrame++;
        return true;
    }

    private static void StartBackgroundLoad()
    {
        float now = Time.realtimeSinceStartup;
        if (now < _nextLoadAttemptTime)
        {
            return;
        }
        _nextLoadAttemptTime = now + 2f;

        byte[] mapBytes = GkkAssetPackManager.LoadVfxBytes(MAP_JSON_KEY);
        if (mapBytes == null || mapBytes.Length == 0)
        {
            // Keep LOAD_IDLE so we automatically retry once custom-vfx.gkkpak finishes mounting
            return;
        }

        CharSpineMapDto map;
        try
        {
            map = JsonUtility.FromJson<CharSpineMapDto>(Encoding.UTF8.GetString(mapBytes));
        }
        catch (Exception e)
        {
            Debug.LogWarning("[CharSpine] Invalid char_map.json: " + e.Message);
            _loadState = LOAD_FAILED;
            return;
        }

        if (map == null || string.IsNullOrEmpty(map.skeleton) || string.IsNullOrEmpty(map.atlas))
        {
            _loadState = LOAD_FAILED;
            return;
        }

        string pkgPrefix = NormalizePrefix(map.package);
        string atlasKey = ResolvePackPath(pkgPrefix, map.atlas);
        string skelKey = ResolvePackPath(pkgPrefix, map.skeleton);

        byte[] atlasBytes = GkkAssetPackManager.LoadVfxBytes(atlasKey);
        byte[] skelBytes = GkkAssetPackManager.LoadVfxBytes(skelKey);
        if (atlasBytes == null || atlasBytes.Length == 0 || skelBytes == null || skelBytes.Length == 0)
        {
            Debug.LogWarning("[CharSpine] Missing Spine bytes in pack: " + atlasKey + " / " + skelKey);
            return;
        }

        int gen;
        lock (_loadLock)
        {
            if (_loadState != LOAD_IDLE) return;
            _loadState = LOAD_BG_PARSING;
            gen = _loadGeneration;
        }

        bool isBinary = skelKey.EndsWith(".skel", StringComparison.OrdinalIgnoreCase);
        ThreadPool.QueueUserWorkItem(_ =>
        {
            CharSpinePackage built = null;
            try
            {
                DeferredAtlasTextureLoader texLoader = new DeferredAtlasTextureLoader(pkgPrefix);
                Atlas atlas;
                using (StringReader sr = new StringReader(Encoding.UTF8.GetString(atlasBytes)))
                {
                    atlas = new Atlas(sr, pkgPrefix, texLoader);
                }

                AtlasAttachmentLoader attLoader = new AtlasAttachmentLoader(atlas);
                SkeletonData skelData;
                if (isBinary)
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

                built = new CharSpinePackage
                {
                    Map = map,
                    Atlas = atlas,
                    SkeletonData = skelData,
                    TexLoader = texLoader
                };
                BuildLookupDictionaries(built, map);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[CharSpine] Background Spine parse failed: " + e.Message);
                built = null;
            }

            lock (_loadLock)
            {
                if (gen != _loadGeneration)
                {
                    return;
                }
                if (built != null)
                {
                    _pendingPackage = built;
                    _loadState = LOAD_NEEDS_GPU_UPLOAD;
                }
                else
                {
                    _loadState = LOAD_FAILED;
                }
            }
        });
    }

    private static bool FinishGpuUploadOnMainThread()
    {
        CharSpinePackage pending = null;
        lock (_loadLock)
        {
            if (_loadState != LOAD_NEEDS_GPU_UPLOAD || _pendingPackage == null)
            {
                return _loadState == LOAD_READY;
            }
            pending = _pendingPackage;
            _pendingPackage = null;
        }

        try
        {
            if (pending.TexLoader != null && pending.TexLoader.UploadAllOnMainThread())
            {
                _readyPackage = pending;
                _loadState = LOAD_READY;
                return true;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[CharSpine] GPU texture upload failed: " + e.Message);
        }

        pending.Dispose();
        _loadState = LOAD_FAILED;
        return false;
    }

    private static void BuildLookupDictionaries(CharSpinePackage pkg, CharSpineMapDto map)
    {
        pkg.ArmorByPart = ToIntStringDict(map.armorByPart);
        pkg.LegByPart = ToIntStringDict(map.legByPart);
        pkg.CloakByFashion = ToIntStringDict(map.cloakByFashion);
        pkg.SkillAnim = ToIntStringDict(map.skillAnim);

        pkg.WeaponByItem = ToWeaponDict(map.weaponByItem);
        pkg.WeaponByFashion = ToWeaponDict(map.weaponByFashion);
        pkg.WeaponByPart = ToWeaponDict(map.weaponByPart);

        pkg.DisguiseByHeadPart = ToDisguiseDict(map.disguiseByHeadPart);
        pkg.DisguiseByFashion = ToDisguiseDict(map.disguiseByFashion);

        pkg.MountOverrides = new Dictionary<int, MountSeatOverrideEntry>();
        if (map.mountRide != null && map.mountRide.perMount != null)
        {
            for (int i = 0; i < map.mountRide.perMount.Length; i++)
            {
                MountSeatOverrideEntry e = map.mountRide.perMount[i];
                if (e != null) pkg.MountOverrides[e.mountPartId] = e;
            }
        }
    }

    private static Dictionary<int, string> ToIntStringDict(IntStringEntry[] arr)
    {
        Dictionary<int, string> d = new Dictionary<int, string>(arr != null ? arr.Length : 4);
        if (arr != null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null && !string.IsNullOrEmpty(arr[i].v))
                {
                    d[arr[i].k] = arr[i].v;
                }
            }
        }
        return d;
    }

    private static Dictionary<int, WeaponMapEntry> ToWeaponDict(WeaponMapEntry[] arr)
    {
        Dictionary<int, WeaponMapEntry> d = new Dictionary<int, WeaponMapEntry>(arr != null ? arr.Length : 4);
        if (arr != null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null && !string.IsNullOrEmpty(arr[i].skin))
                {
                    d[arr[i].k] = arr[i];
                }
            }
        }
        return d;
    }

    private static Dictionary<int, string[]> ToDisguiseDict(DisguiseMapEntry[] arr)
    {
        Dictionary<int, string[]> d = new Dictionary<int, string[]>(arr != null ? arr.Length : 4);
        if (arr != null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null && arr[i].skins != null && arr[i].skins.Length > 0)
                {
                    d[arr[i].k] = arr[i].skins;
                }
            }
        }
        return d;
    }

    private static CharSpineRuntime GetOrCreateRuntime(CharSpinePackage pkg, int charId, float now)
    {
        int tabId = GameContext.Current != null ? GameContext.Current.TabId : 0;
        CharRuntimeKey key = new CharRuntimeKey { TabId = tabId, CharId = charId };
        if (_runtimes.TryGetValue(key, out CharSpineRuntime rt) && rt != null && ReferenceEquals(rt.Package, pkg))
        {
            rt.LastSeenTime = now;
            return rt;
        }

        Skeleton sk = new Skeleton(pkg.SkeletonData);
        AnimationStateData stateData = new AnimationStateData(pkg.SkeletonData);
        stateData.DefaultMix = (pkg.Map != null && pkg.Map.mixDuration >= 0f) ? pkg.Map.mixDuration : 0.12f;
        Spine.AnimationState state = new Spine.AnimationState(stateData);

        rt = new CharSpineRuntime
        {
            Package = pkg,
            Skeleton = sk,
            AnimState = state,
            AttackAnimName = (pkg.Map != null && pkg.Map.defaults != null && !string.IsNullOrEmpty(pkg.Map.defaults.defaultAttackAnim))
                ? pkg.Map.defaults.defaultAttackAnim
                : "attack_sword",
            LastTickTime = now,
            LastSeenTime = now
        };
        _runtimes[key] = rt;
        return rt;
    }

    private static CharAppearanceKey BuildAppearanceKey(Char c)
    {
        int wpItemId = -1;
        if (c.arrItemBody != null && c.arrItemBody.Length > 1 && c.arrItemBody[1] != null && c.arrItemBody[1].template != null)
        {
            wpItemId = c.arrItemBody[1].template.id;
        }
        bool hideMask = GameScr.isHideMask;
        bool hideFashion = GameScr.isHideFashion;
        bool hideWp = GameScr.isHideWeaponFashion;

        return new CharAppearanceKey
        {
            Gender = c.cgender,
            Head = c.head,
            Body = c.body,
            Leg = c.leg,
            Wp = c.wp,
            WpItemId = wpItemId,
            IdBody = hideFashion ? (short)-1 : c.ID_Body,
            IdHair = hideFashion ? (short)-1 : c.ID_HAIR,
            IdMatNa = hideMask ? (short)-1 : c.ID_MAT_NA,
            IdWeapon = hideWp ? (short)-1 : c.ID_WEA_PONE,
            IdPp = c.ID_PP,
            HideMask = hideMask,
            HideFashion = hideFashion,
            HideWeapon = hideWp
        };
    }

    private static void ApplyCompositeAppearance(CharSpineRuntime rt, CharSpinePackage pkg, CharAppearanceKey app)
    {
        _scratchSkins.Clear();
        CharDefaultsDto def = pkg.Map != null ? pkg.Map.defaults : null;
        bool isMale = (app.Gender == 1);

        // 1. Check full-body disguise overrides (fashion IDs first, then head/mask part)
        string[] disguise = null;
        if (!app.HideFashion)
        {
            if (app.IdBody > -1) pkg.DisguiseByFashion.TryGetValue(app.IdBody, out disguise);
            if (disguise == null && app.IdHair > -1) pkg.DisguiseByFashion.TryGetValue(app.IdHair, out disguise);
        }
        if (disguise == null && !app.HideMask)
        {
            if (app.IdMatNa > -1) pkg.DisguiseByFashion.TryGetValue(app.IdMatNa, out disguise);
            if (disguise == null) pkg.DisguiseByHeadPart.TryGetValue(app.Head, out disguise);
        }

        if (disguise != null && disguise.Length > 0)
        {
            for (int i = 0; i < disguise.Length; i++)
            {
                if (!string.IsNullOrEmpty(disguise[i])) _scratchSkins.Add(disguise[i]);
            }
        }
        else
        {
            // 2. Standard modular Head + Armor + Leg assembly
            string[] headPool = isMale
                ? (def != null && def.maleHead != null && def.maleHead.Length > 0 ? def.maleHead : null)
                : (def != null && def.femaleHead != null && def.femaleHead.Length > 0 ? def.femaleHead : null);
            if (headPool != null)
            {
                int idx = System.Math.Abs((int)app.Head) % headPool.Length;
                _scratchSkins.Add(headPool[idx]);
            }
            else
            {
                _scratchSkins.Add(isMale ? "M_HEAD_1" : "F_HEAD_1");
            }

            if (pkg.ArmorByPart.TryGetValue(app.Body, out string armorSkin))
            {
                _scratchSkins.Add(armorSkin);
            }
            else
            {
                _scratchSkins.Add(isMale
                    ? (def != null && !string.IsNullOrEmpty(def.maleArmor) ? def.maleArmor : "M_ARMOR_5")
                    : (def != null && !string.IsNullOrEmpty(def.femaleArmor) ? def.femaleArmor : "F_ARMOR_5"));
            }

            if (pkg.LegByPart.TryGetValue(app.Leg, out string legSkin))
            {
                _scratchSkins.Add(legSkin);
            }
            else
            {
                _scratchSkins.Add(isMale
                    ? (def != null && !string.IsNullOrEmpty(def.maleLeg) ? def.maleLeg : "M_LEG_5")
                    : (def != null && !string.IsNullOrEmpty(def.femaleLeg) ? def.femaleLeg : "F_LEG_5"));
            }
        }

        // 3. Weapon skin & attack animation (fashion > equipped item > part fallback > default)
        WeaponMapEntry wpEntry = null;
        if (!app.HideWeapon && app.IdWeapon > -1)
        {
            pkg.WeaponByFashion.TryGetValue(app.IdWeapon, out wpEntry);
        }
        if (wpEntry == null && app.WpItemId > 0)
        {
            pkg.WeaponByItem.TryGetValue(app.WpItemId, out wpEntry);
        }
        if (wpEntry == null && app.Wp > 0)
        {
            pkg.WeaponByPart.TryGetValue(app.Wp, out wpEntry);
        }

        if (wpEntry != null)
        {
            if (!string.IsNullOrEmpty(wpEntry.skin)) _scratchSkins.Add(wpEntry.skin);
            rt.AttackAnimName = !string.IsNullOrEmpty(wpEntry.attackAnim)
                ? wpEntry.attackAnim
                : (def != null && !string.IsNullOrEmpty(def.defaultAttackAnim) ? def.defaultAttackAnim : "attack_sword");
        }
        else
        {
            if (def != null && !string.IsNullOrEmpty(def.defaultWeapon)) _scratchSkins.Add(def.defaultWeapon);
            rt.AttackAnimName = (def != null && !string.IsNullOrEmpty(def.defaultAttackAnim)) ? def.defaultAttackAnim : "attack_sword";
        }

        // 4. Cloak (Phi phong / ID_PP)
        if (app.IdPp > -1)
        {
            if (pkg.CloakByFashion.TryGetValue(app.IdPp, out string cloakSkin))
            {
                _scratchSkins.Add(cloakSkin);
            }
            else if (def != null && !string.IsNullOrEmpty(def.defaultCloak))
            {
                _scratchSkins.Add(def.defaultCloak);
            }
        }

        // 5. Build combined Spine.Skin
        SkeletonData data = pkg.SkeletonData;
        Skin combined = new Skin("gkk_char_skin");
        if (data.DefaultSkin != null)
        {
            combined.AddSkin(data.DefaultSkin);
        }
        for (int i = 0; i < _scratchSkins.Count; i++)
        {
            Skin partSkin = data.FindSkin(_scratchSkins[i]);
            if (partSkin != null)
            {
                combined.AddSkin(partSkin);
            }
        }
        rt.Skeleton.SetSkin(combined);
        rt.Skeleton.SetSlotsToSetupPose();
        rt.Skeleton.UpdateWorldTransform();
    }

    private static string ResolveCharAnimation(
        CharSpineRuntime rt,
        CharSpinePackage pkg,
        Char c,
        bool isMountedOnHorse,
        bool isAttacking,
        int skillTemplateId,
        MountSeatOverrideEntry mountOv,
        out bool loop,
        out bool forceRestart)
    {
        loop = true;
        forceRestart = false;
        CharDefaultsDto def = pkg.Map != null ? pkg.Map.defaults : null;
        SkeletonData data = pkg.SkeletonData;

        // 1. Active skill / attack cast
        if (isAttacking)
        {
            string atkAnim = null;
            if (skillTemplateId >= 0 && pkg.SkillAnim != null && pkg.SkillAnim.TryGetValue(skillTemplateId, out string mapped))
            {
                atkAnim = mapped;
            }
            if (string.IsNullOrEmpty(atkAnim) || data.FindAnimation(atkAnim) == null)
            {
                atkAnim = rt.AttackAnimName;
            }
            if (!string.IsNullOrEmpty(atkAnim) && data.FindAnimation(atkAnim) != null)
            {
                loop = false;
                // Re-trigger animation cleanly at start of each new skill cast
                if (!rt.WasAttacking || c.indexSkill < rt.LastSkillIndex)
                {
                    forceRestart = true;
                }
                rt.WasAttacking = true;
                rt.LastSkillIndex = c.indexSkill;
                return atkAnim;
            }
        }
        rt.WasAttacking = false;
        rt.LastSkillIndex = 0;

        // 2. Riding a mount -> dedicated "ride" animation
        if (isMountedOnHorse)
        {
            string rideAnim = (mountOv != null && !string.IsNullOrEmpty(mountOv.rideAnim))
                ? mountOv.rideAnim
                : (pkg.Map != null && pkg.Map.mountRide != null && !string.IsNullOrEmpty(pkg.Map.mountRide.rideAnim)
                    ? pkg.Map.mountRide.rideAnim
                    : (def != null && !string.IsNullOrEmpty(def.rideAnim) ? def.rideAnim : "ride"));
            if (data.FindAnimation(rideAnim) != null)
            {
                loop = true;
                return rideAnim;
            }
        }

        // 3. Injured state
        if (c.isInjure > 0 || c.statusMe == 7)
        {
            string inj = (def != null && !string.IsNullOrEmpty(def.injureAnim)) ? def.injureAnim : "injure";
            if (data.FindAnimation(inj) != null)
            {
                loop = false;
                return inj;
            }
        }

        // 4. Core movement states
        string target;
        if (c.statusMe == 2 || c.statusMe == 10)
        {
            target = (def != null && !string.IsNullOrEmpty(def.moveAnim)) ? def.moveAnim : "move";
            loop = true;
        }
        else if (c.statusMe == 3)
        {
            target = (def != null && !string.IsNullOrEmpty(def.jumpAnim)) ? def.jumpAnim : "jump";
            loop = false;
        }
        else if (c.statusMe == 4)
        {
            target = (def != null && !string.IsNullOrEmpty(def.fallAnim)) ? def.fallAnim : "fall";
            loop = true;
        }
        else
        {
            target = (def != null && !string.IsNullOrEmpty(def.standAnim)) ? def.standAnim : "stand";
            loop = true;
        }

        if (data.FindAnimation(target) != null) return target;
        if (data.FindAnimation("stand") != null) return "stand";
        return (data.Animations != null && data.Animations.Count > 0) ? data.Animations.Items[0].Name : null;
    }

    private static void StepCharRuntime(
        CharSpineRuntime rt,
        CharSpineMapDto map,
        string animName,
        bool loop,
        bool forceRestart,
        float now)
    {
        bool switched = false;
        if (!string.IsNullOrEmpty(animName) &&
            (forceRestart || !string.Equals(rt.ActiveAnimName, animName, StringComparison.Ordinal) || rt.ActiveAnimLoop != loop))
        {
            rt.AnimState.SetAnimation(0, animName, loop);
            rt.ActiveAnimName = animName;
            rt.ActiveAnimLoop = loop;
            switched = true;
        }

        float dt = now - rt.LastTickTime;
        if (dt <= 0.0001f && !switched)
        {
            return;
        }
        rt.LastTickTime = now;
        if (dt > 0.05f) dt = 0.05f;
        if (dt < 0f) dt = 0f;

        if (GameCanvas.lowGraphic && !switched)
        {
            rt.AccumulatedDt += dt;
            if (rt.AccumulatedDt < LOW_GRAPHIC_STEP_INTERVAL)
            {
                return;
            }
            dt = rt.AccumulatedDt;
            rt.AccumulatedDt = 0f;
        }

        float ts = (map != null && map.timeScale > 0.01f) ? map.timeScale : 1f;
        rt.AnimState.Update(dt * ts);
        rt.AnimState.Apply(rt.Skeleton);
        rt.Skeleton.UpdateWorldTransform();
    }

    private static string NormalizePrefix(string pkg)
    {
        string p = (pkg ?? string.Empty).Replace('\\', '/').TrimStart('/');
        if (p.Length > 0 && !p.EndsWith("/", StringComparison.Ordinal))
        {
            p += "/";
        }
        return p;
    }

    private static string ResolvePackPath(string prefix, string file)
    {
        string f = (file ?? string.Empty).Replace('\\', '/').TrimStart('/');
        if (f.StartsWith("custom_vfx/", StringComparison.OrdinalIgnoreCase)) return f;
        return prefix + f;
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
