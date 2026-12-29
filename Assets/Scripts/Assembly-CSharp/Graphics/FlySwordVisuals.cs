using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Dynamic frame-driven renderer for Equipment 3 #1: Phi Kiếm (Ngự Kiếm Phi Hành) across 17 forms (+0..+16).
/// Loads all sword frames and optional config.json directly from unified custom-assets.gkkpak (fly_sword/<tier>/):
///   - fly_0.png, fly_1.png, ...   : Flying animation frames under/behind character (1 or N frames, auto-discovered!)
///   - front_0.png, front_1.png... : Optional foreground effect frames rendered in front of character while flying
///   - back.png or back_0..N.png   : Optional grounded frames behind character's back (defaults to fly_0 if omitted)
///   - config.json                 : Optional tuning (fps, backFps, flyWidth, backWidth, offsetX, offsetY, backAngle, bobAmp)
/// Updating any sword sprite, frame animation, or sizing requires ONLY running AssetsData/PublishAssets.cmd — ZERO APK rebuilds.
/// </summary>
public static class FlySwordVisuals
{
    public const int FIRST_SWORD_ID = 1489;
    public const int LAST_SWORD_ID = 1505;
    public const int FORM_COUNT = 17;

    private sealed class TierConfig
    {
        public float Fps = 10f;
        public float BackFps = 8f;
        public float FlyWidth = 68f;
        public float BackWidth = 52f;
        public float OffsetX = -0.055f;
        public float OffsetY = 2.5f;
        public float BackOffsetX = -25.0f;
        public float BackOffsetY = -20.0f;
        public float BackAngle = 0.0f;
        public float BobAmp = 2.4f;
        public float IdleHoldDuration = 5.0f;
        public float IdleVanishDuration = 0.35f;
        public float IdleAppearDuration = 0.35f;
    }

    private sealed class TierFrames
    {
        public Texture2D[] Fly;
        public Texture2D[] Front;
        public Texture2D[] Back;
    }

    private static bool _configLoaded;
    private static readonly TierConfig[] _configs = new TierConfig[FORM_COUNT];
    private static readonly TierFrames[] _frames = new TierFrames[FORM_COUNT];
    private static readonly bool[] _tierLoaded = new bool[FORM_COUNT];

    private static Texture2D _vfxGlowTex;
    private static Texture2D _vfxBeamTex;
    private static Texture2D _vfxRingTex;
    private static Texture2D _uiMountLockTex;
    private static Texture2D _uiMountTickTex;
    private static float _uiMountTexNextTryTime;

    public static bool IsFlySwordItemId(int id)
    {
        return id >= FIRST_SWORD_ID && id <= LAST_SWORD_ID;
    }

    public static int TierForItemId(int id)
    {
        return IsFlySwordItemId(id) ? (id - FIRST_SWORD_ID) : -1;
    }

    public static void ClearCache()
    {
        _configLoaded = false;
        for (int i = 0; i < FORM_COUNT; i++)
        {
            _configs[i] = null;
            _frames[i] = null;
            _tierLoaded[i] = false;
        }
        if (_vfxGlowTex != null) { UnityEngine.Object.Destroy(_vfxGlowTex); _vfxGlowTex = null; }
        if (_vfxBeamTex != null) { UnityEngine.Object.Destroy(_vfxBeamTex); _vfxBeamTex = null; }
        if (_vfxRingTex != null) { UnityEngine.Object.Destroy(_vfxRingTex); _vfxRingTex = null; }
        _uiMountLockTex = null;
        _uiMountTickTex = null;
        _uiMountTexNextTryTime = 0f;
    }

    public static Texture2D GetMountLockIconTex()
    {
        EnsureMountLockUiTextures();
        return _uiMountLockTex;
    }

    public static Texture2D GetMountTickIconTex()
    {
        EnsureMountLockUiTextures();
        return _uiMountTickTex;
    }

    private static void EnsureMountLockUiTextures()
    {
        if (_uiMountLockTex != null && _uiMountTickTex != null) return;
        float now = Time.realtimeSinceStartup;
        if (now < _uiMountTexNextTryTime) return;
        _uiMountTexNextTryTime = now + 1.0f;
        if (_uiMountLockTex == null)
        {
            _uiMountLockTex = GkkAssetPackManager.LoadCustomTexture("fly_sword/ui_mount_lock", false);
        }
        if (_uiMountTickTex == null)
        {
            _uiMountTickTex = GkkAssetPackManager.LoadCustomTexture("fly_sword/ui_mount_tick", false);
        }
    }

    private static void EnsureConfigLoaded()
    {
        if (_configLoaded) return;
        _configLoaded = true;

        TierConfig defaults = new TierConfig();
        string json = null;
        try
        {
            byte[] raw = GkkAssetPackManager.LoadCustomBytes("fly_sword/config.json");
            if (raw != null && raw.Length > 0)
            {
                json = Encoding.UTF8.GetString(raw);
            }
        }
        catch { }

        if (!string.IsNullOrEmpty(json))
        {
            Match dm = Regex.Match(json, "\"defaults\"\\s*:\\s*\\{([^}]*)\\}", RegexOptions.Singleline);
            if (dm.Success)
            {
                ApplyConfigBlock(defaults, dm.Groups[1].Value);
            }
        }

        for (int t = 0; t < FORM_COUNT; t++)
        {
            TierConfig cfg = new TierConfig
            {
                Fps = defaults.Fps,
                BackFps = defaults.BackFps,
                FlyWidth = defaults.FlyWidth,
                BackWidth = defaults.BackWidth,
                OffsetX = defaults.OffsetX,
                OffsetY = defaults.OffsetY,
                BackOffsetX = defaults.BackOffsetX,
                BackOffsetY = defaults.BackOffsetY,
                BackAngle = defaults.BackAngle,
                BobAmp = defaults.BobAmp,
                IdleHoldDuration = defaults.IdleHoldDuration,
                IdleVanishDuration = defaults.IdleVanishDuration,
                IdleAppearDuration = defaults.IdleAppearDuration
            };
            if (!string.IsNullOrEmpty(json))
            {
                Match tm = Regex.Match(json, "\"" + t + "\"\\s*:\\s*\\{([^}]*)\\}", RegexOptions.Singleline);
                if (tm.Success)
                {
                    ApplyConfigBlock(cfg, tm.Groups[1].Value);
                }
            }
            _configs[t] = cfg;
        }
    }

    private static void ApplyConfigBlock(TierConfig cfg, string block)
    {
        float v;
        if (TryFloat(block, "fps", out v)) cfg.Fps = Mathf.Max(0.5f, v);
        if (TryFloat(block, "backFps", out v)) cfg.BackFps = Mathf.Max(0.5f, v);
        if (TryFloat(block, "flyWidth", out v)) cfg.FlyWidth = Mathf.Max(16f, v);
        if (TryFloat(block, "backWidth", out v)) cfg.BackWidth = Mathf.Max(16f, v);
        if (TryFloat(block, "offsetX", out v)) cfg.OffsetX = v;
        if (TryFloat(block, "offsetY", out v)) cfg.OffsetY = v;
        if (TryFloat(block, "backOffsetX", out v)) cfg.BackOffsetX = v;
        if (TryFloat(block, "backOffsetY", out v)) cfg.BackOffsetY = v;
        if (TryFloat(block, "backAngle", out v)) cfg.BackAngle = v;
        if (TryFloat(block, "bobAmp", out v)) cfg.BobAmp = Mathf.Max(0f, v);
        if (TryFloat(block, "idleHold", out v)) cfg.IdleHoldDuration = Mathf.Clamp(v, 1.0f, 30.0f);
        if (TryFloat(block, "idleVanish", out v)) cfg.IdleVanishDuration = Mathf.Clamp(v, 0.1f, 1.5f);
        if (TryFloat(block, "idleAppear", out v)) cfg.IdleAppearDuration = Mathf.Clamp(v, 0.1f, 1.5f);
    }

    private static bool TryFloat(string block, string field, out float value)
    {
        value = 0f;
        Match m = Regex.Match(block, "\"" + field + "\"\\s*:\\s*(-?\\d+(?:\\.\\d+)?)");
        if (!m.Success) return false;
        return float.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static TierFrames GetTierFrames(int tier)
    {
        if (tier < 0 || tier >= FORM_COUNT) return null;
        if (_tierLoaded[tier]) return _frames[tier];
        _tierLoaded[tier] = true;

        string prefix = "fly_sword/" + tier + "/";
        List<string> keys = GkkAssetPackManager.ListCustomKeys(prefix);

        List<string> flyKeys = new List<string>();
        List<string> frontKeys = new List<string>();
        List<string> backKeys = new List<string>();

        for (int i = 0; i < keys.Count; i++)
        {
            string k = keys[i];
            string leaf = k.Substring(prefix.Length).ToLowerInvariant();
            if (leaf == "fly" || leaf == "sword" || leaf.StartsWith("fly_"))
            {
                flyKeys.Add(k);
            }
            else if (leaf == "front" || leaf.StartsWith("front_"))
            {
                frontKeys.Add(k);
            }
            else if (leaf == "back" || leaf.StartsWith("back_"))
            {
                backKeys.Add(k);
            }
        }

        flyKeys.Sort(CompareFrameKey);
        frontKeys.Sort(CompareFrameKey);
        backKeys.Sort(CompareFrameKey);

        TierFrames tf = new TierFrames
        {
            Fly = LoadTextureArray(flyKeys),
            Front = LoadTextureArray(frontKeys),
            Back = LoadTextureArray(backKeys)
        };

        // Fallback to single flat key "fly_sword/fly_sword_<tier>" or Resources if tier folder is empty
        if (tf.Fly.Length == 0)
        {
            Texture2D fallback = GkkAssetPackManager.LoadCustomTexture("fly_sword/fly_sword_" + tier, false);
            if (fallback == null)
            {
                fallback = Resources.Load<Texture2D>("vip/fly_sword/fly_sword_" + tier);
            }
            if (fallback != null)
            {
                tf.Fly = new Texture2D[] { fallback };
            }
        }

        _frames[tier] = tf;
        return tf;
    }

    private static int CompareFrameKey(string a, string b)
    {
        int na = ExtractTrailingNumber(a);
        int nb = ExtractTrailingNumber(b);
        if (na != nb) return na.CompareTo(nb);
        return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static int ExtractTrailingNumber(string key)
    {
        int idx = key.LastIndexOf('_');
        int n;
        if (idx >= 0 && idx + 1 < key.Length && int.TryParse(key.Substring(idx + 1), out n))
        {
            return n;
        }
        return -1;
    }

    private static Texture2D[] LoadTextureArray(List<string> keys)
    {
        if (keys == null || keys.Count == 0) return new Texture2D[0];
        List<Texture2D> list = new List<Texture2D>(keys.Count);
        for (int i = 0; i < keys.Count; i++)
        {
            Texture2D tex = GkkAssetPackManager.LoadCustomTexture(keys[i], false);
            if (tex != null)
            {
                list.Add(tex);
            }
        }
        return list.ToArray();
    }

    private static Texture2D PickFrame(Texture2D[] arr, float fps, float time, int charId)
    {
        if (arr == null || arr.Length == 0) return null;
        if (arr.Length == 1) return arr[0];
        int frame = Mathf.FloorToInt(time * fps + (charId & 7)) % arr.Length;
        if (frame < 0) frame += arr.Length;
        return arr[frame];
    }

    public static void onMessage(Message msg)
    {
        try
        {
            sbyte action = msg.reader().readByte();
            if (action == 1)
            {
                int charId = msg.reader().readInt();
                sbyte displayTier = msg.reader().readByte();
                sbyte equippedTier = msg.reader().readByte();
                sbyte unlockedMax = msg.reader().readByte();
                bool isFlying = msg.reader().readBoolean();
                sbyte dirAngle = msg.reader().readByte();

                Char target = null;
                Char myChar = Char.getMyChar();
                if (myChar != null && myChar.charID == charId)
                {
                    target = myChar;
                }
                else
                {
                    target = GameScr.findCharInMap(charId);
                }
                if (target == null)
                {
                    return;
                }

                target.flySwordDisplayTier = displayTier;
                target.flySwordEquippedTier = equippedTier;
                target.flySwordUnlockedMax = unlockedMax;

                if (target.me)
                {
                    if (!isFlying && target.isSwordFlying)
                    {
                        target.isSwordFlying = false;
                        target.flySwordDirAngle = 0;
                        target.flySwordSmoothPitch = 0f;
                        target.flyHoverStartMs = 0L;
                        target.flySwordLastSyncedFlying = false;
                    }
                }
                else
                {
                    target.isSwordFlying = isFlying && equippedTier >= 0;
                    target.flySwordDirAngle = target.isSwordFlying ? dirAngle : (sbyte)0;
                    if (target.isSwordFlying)
                    {
                        target.isWolf = false;
                        target.isMoto = false;
                        target.isNewMount = false;
                        target.isMotoBehind = false;
                    }
                }
            }
            else if (action == 4 || action == 6)
            {
                FlySwordUi.onMessage(action, msg);
            }
        }
        catch (Exception)
        {
        }
    }

    public static float GetCurrentFlyHoverBob(Char c)
    {
        if (c == null || !c.isSwordFlying) return 0f;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return 0f;
        EnsureConfigLoaded();
        TierConfig cfg = _configs[tier];
        float t = Time.realtimeSinceStartup;
        return (c.cvx == 0 && c.cvy == 0)
            ? Mathf.Sin(t * 4.8f + (c.charID & 7)) * cfg.BobAmp
            : Mathf.Sin(t * 7.0f + (c.charID & 7)) * (cfg.BobAmp * 0.35f);
    }

    public static void PaintNpcShowcaseSword(mGraphics g, int tier, int x, int y)
    {
        if (tier < 0 || tier >= FORM_COUNT) return;
        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];

        float t = Time.realtimeSinceStartup;
        Texture2D tex = (tf.Back != null && tf.Back.Length > 0)
            ? PickFrame(tf.Back, cfg.BackFps, t, 59)
            : PickFrame(tf.Fly, cfg.BackFps, t, 59);
        if (tex == null || tex.width <= 0) return;

        float bob = Mathf.Sin(t * 2.8f) * 3.0f;
        float w = Mathf.Max(52f, cfg.BackWidth * 1.05f);
        float h = w * ((float)tex.height / (float)tex.width);
        g.drawTextureRotated(tex, x, y + bob, w, h, 0f, false, Color.white);
    }

    private static void EnsurePhaseVfxTextures()
    {
        if (_vfxGlowTex != null && _vfxBeamTex != null && _vfxRingTex != null)
        {
            return;
        }
        const int sz = 64;
        float half = (sz - 1) * 0.5f;

        if (_vfxGlowTex == null)
        {
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] cols = new Color[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float dy = (y - half) / half;
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - r);
                    a = a * a * (0.45f + 0.55f * a);
                    cols[y * sz + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(cols);
            tex.Apply(false, true);
            _vfxGlowTex = tex;
        }

        if (_vfxBeamTex == null)
        {
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] cols = new Color[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float ny = Mathf.Abs((y - half) / half);
                float vy = Mathf.Pow(Mathf.Clamp01(1f - ny), 1.45f);
                for (int x = 0; x < sz; x++)
                {
                    float nx = Mathf.Abs((x - half) / half);
                    float blade = Mathf.Pow(Mathf.Clamp01(1f - nx * 4.2f), 2.0f) * vy;
                    float starH = Mathf.Pow(Mathf.Clamp01(1f - ny * 4.8f), 2.2f) * Mathf.Pow(Mathf.Clamp01(1f - nx), 1.6f) * 0.72f;
                    float core = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Sqrt(nx * nx + ny * ny) * 1.8f), 2.0f) * 0.85f;
                    float a = Mathf.Clamp01(blade + starH + core);
                    cols[y * sz + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(cols);
            tex.Apply(false, true);
            _vfxBeamTex = tex;
        }

        if (_vfxRingTex == null)
        {
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] cols = new Color[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float dy = (y - half) / half;
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float dist = Mathf.Abs(r - 0.72f);
                    float ring = Mathf.Pow(Mathf.Clamp01(1f - dist / 0.22f), 1.8f);
                    float inner = Mathf.Pow(Mathf.Clamp01(1f - r / 0.72f), 2.4f) * 0.16f;
                    float a = Mathf.Clamp01(ring + inner);
                    cols[y * sz + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(cols);
            tex.Apply(false, true);
            _vfxRingTex = tex;
        }
    }

    private static Color GetTierVfxColor(int tier)
    {
        if (tier <= 3) return new Color(0.62f, 0.90f, 1.00f, 1f);
        if (tier <= 7) return new Color(0.38f, 1.00f, 0.84f, 1f);
        if (tier <= 11) return new Color(1.00f, 0.84f, 0.34f, 1f);
        if (tier <= 14) return new Color(1.00f, 0.42f, 0.68f, 1f);
        return new Color(0.95f, 0.68f, 1.00f, 1f);
    }

    private static void PaintIdleTransitionVfx(mGraphics g, float x, float y, float swordH, int tier, bool isVanish, float p, int seed)
    {
        EnsurePhaseVfxTextures();
        Color baseCol = GetTierVfxColor(tier);
        Color coreCol = Color.Lerp(baseCol, Color.white, 0.58f);

        if (isVanish)
        {
            // 1. Contracting spatial spirit ring
            float ringAlpha = Mathf.Sin(Mathf.Clamp01(p * 1.15f) * Mathf.PI) * 0.76f;
            if (ringAlpha > 0.01f)
            {
                float ringSize = Mathf.Lerp(34f, 8f, p);
                g.drawTextureRegionUVRotated(_vfxRingTex, x, y, ringSize, ringSize * 0.72f, 0f, 0f, 0f, 1f, 1f, false,
                    new Color(baseCol.r, baseCol.g, baseCol.b, ringAlpha), true);
            }

            // 2. Soft central glow pulse
            float glowAlpha = Mathf.Sin(p * Mathf.PI) * 0.72f;
            if (glowAlpha > 0.01f)
            {
                float glowSz = Mathf.Lerp(16f, 30f, Mathf.Sin(p * Mathf.PI));
                g.drawTextureRegionUVRotated(_vfxGlowTex, x, y, glowSz, glowSz * 1.25f, 0f, 0f, 0f, 1f, 1f, false,
                    new Color(baseCol.r, baseCol.g, baseCol.b, glowAlpha), true);
            }

            // 3. Sharp vertical sword-light flash
            float beamT = Mathf.Sin(p * Mathf.PI);
            float beamAlpha = Mathf.Pow(beamT, 0.75f) * 0.92f;
            if (beamAlpha > 0.01f)
            {
                float bw = Mathf.Lerp(6f, 22f, beamT);
                float bh = Mathf.Max(34f, swordH * Mathf.Lerp(0.85f, 1.45f, beamT));
                g.drawTextureRegionUVRotated(_vfxBeamTex, x, y, bw, bh, 0f, 0f, 0f, 1f, 1f, false,
                    new Color(coreCol.r, coreCol.g, coreCol.b, beamAlpha), true);
            }

            // 4. Spirit motes dispersing outward & upward
            float moteAlpha = (1f - p) * Mathf.Clamp01(p * 3.5f) * 0.85f;
            if (moteAlpha > 0.01f)
            {
                for (int i = 0; i < 6; i++)
                {
                    float ang = (i * 1.0472f) + (seed & 7) * 0.37f;
                    float dist = Mathf.Lerp(3f, 16f, p);
                    float mx = x + Mathf.Cos(ang) * dist;
                    float my = y + Mathf.Sin(ang) * (dist * 0.65f) - p * 8f;
                    float msz = Mathf.Lerp(6.5f, 2.2f, p);
                    Color mc = ((i & 1) == 0) ? coreCol : baseCol;
                    g.drawTextureRegionUVRotated(_vfxGlowTex, mx, my, msz, msz, 0f, 0f, 0f, 1f, 1f, false,
                        new Color(mc.r, mc.g, mc.b, moteAlpha), true);
                }
            }
        }
        else
        {
            // Appear phase: expanding spirit ring + igniting sword flash + converging motes
            float ringT = Mathf.Clamp01(p / 0.85f);
            float ringAlpha = Mathf.Sin(ringT * Mathf.PI) * 0.82f;
            if (ringAlpha > 0.01f)
            {
                float ringSize = Mathf.Lerp(7f, 38f, 1f - (1f - ringT) * (1f - ringT));
                g.drawTextureRegionUVRotated(_vfxRingTex, x, y, ringSize, ringSize * 0.72f, 0f, 0f, 0f, 1f, 1f, false,
                    new Color(baseCol.r, baseCol.g, baseCol.b, ringAlpha), true);
            }

            float glowT = Mathf.Sin(p * Mathf.PI);
            float glowAlpha = glowT * 0.75f;
            if (glowAlpha > 0.01f)
            {
                float glowSz = Mathf.Lerp(14f, 32f, glowT);
                g.drawTextureRegionUVRotated(_vfxGlowTex, x, y, glowSz, glowSz * 1.25f, 0f, 0f, 0f, 1f, 1f, false,
                    new Color(baseCol.r, baseCol.g, baseCol.b, glowAlpha), true);
            }

            float beamPhase = Mathf.Clamp01(p / 0.78f);
            float beamT = Mathf.Sin(beamPhase * Mathf.PI);
            float beamAlpha = Mathf.Pow(beamT, 0.7f) * 0.95f;
            if (beamAlpha > 0.01f)
            {
                float bw = Mathf.Lerp(5f, 24f, beamT);
                float bh = Mathf.Max(34f, swordH * Mathf.Lerp(1.45f, 0.9f, beamPhase));
                g.drawTextureRegionUVRotated(_vfxBeamTex, x, y, bw, bh, 0f, 0f, 0f, 1f, 1f, false,
                    new Color(coreCol.r, coreCol.g, coreCol.b, beamAlpha), true);
            }

            float conv = Mathf.Clamp01(p / 0.75f);
            float moteAlpha = Mathf.Sin(conv * Mathf.PI) * 0.85f;
            if (moteAlpha > 0.01f)
            {
                for (int i = 0; i < 6; i++)
                {
                    float ang = (i * 1.0472f) + 0.52f + (seed & 7) * 0.37f;
                    float dist = Mathf.Lerp(18f, 2f, conv * conv);
                    float mx = x + Mathf.Cos(ang) * dist;
                    float my = y + Mathf.Sin(ang) * (dist * 0.7f);
                    float msz = Mathf.Lerp(2.8f, 6.2f, 1f - conv);
                    Color mc = ((i & 1) == 0) ? coreCol : baseCol;
                    g.drawTextureRegionUVRotated(_vfxGlowTex, mx, my, msz, msz, 0f, 0f, 0f, 1f, 1f, false,
                        new Color(mc.r, mc.g, mc.b, moteAlpha), true);
                }
            }
        }
    }

    public static void PaintOnBack(mGraphics g, Char c)
    {
        if (c == null || c.isSwordFlying || c.statusMe == 14 || c.isInvisible) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;

        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];

        float t = Time.realtimeSinceStartup;
        Texture2D tex = (tf.Back != null && tf.Back.Length > 0)
            ? PickFrame(tf.Back, cfg.BackFps, t, c.charID)
            : PickFrame(tf.Fly, cfg.BackFps, t, c.charID);
        if (tex == null || tex.width <= 0) return;

        // 3-phase cycle per side: Appear -> Hold (5s) -> Vanish -> switch to opposite screen side
        float appearDur = Mathf.Max(0.1f, cfg.IdleAppearDuration);
        float holdDur = Mathf.Max(1.0f, cfg.IdleHoldDuration);
        float vanishDur = Mathf.Max(0.1f, cfg.IdleVanishDuration);
        float halfCycle = appearDur + holdDur + vanishDur;
        float fullCycle = halfCycle * 2f;
        float phaseOffset = (c.charID & 7) * 0.73f;
        float cyc = Mathf.Repeat(t + phaseOffset, fullCycle);

        // Fixed screen Left (-1) / Right (+1) so character turning never causes sudden jumps
        int side = (cyc < halfCycle) ? -1 : 1;
        float localT = (cyc < halfCycle) ? cyc : (cyc - halfCycle);

        c.getRiderVisualOffset(out int riderDx, out int riderDy);
        float bob = Mathf.Sin(t * 3.2f + (c.charID & 7)) * cfg.BobAmp;
        float offsetXAbs = Mathf.Max(14f, Mathf.Abs(cfg.BackOffsetX));
        float bx = c.cx + riderDx + side * offsetXAbs;
        float by = c.cy - riderDy + cfg.BackOffsetY + bob;

        // Keep strictly upright pointing straight up to the sky (tier 0 back sprite is horizontal -> -90 deg)
        float uprightAngle = (Mathf.Abs(Mathf.Abs(cfg.BackAngle) - 90f) < 15f) ? -90f : 0f;
        bool isRotated90 = Mathf.Abs(uprightAngle) > 45f;
        float baseW = cfg.BackWidth;
        float baseH = baseW * ((float)tex.height / (float)tex.width);
        float visualSwordH = isRotated90 ? baseW : baseH;

        float scaleScreenX = 1f;
        float scaleScreenY = 1f;
        float alpha = 0.96f;
        float yShift = 0f;
        Color tint = Color.white;
        bool drawVfx = false;
        bool isVanishVfx = false;
        float vfxP = 0f;

        if (localT < appearDur)
        {
            // Appear phase on new side
            vfxP = Mathf.Clamp01(localT / appearDur);
            drawVfx = true;
            isVanishVfx = false;

            float q = Mathf.Clamp01((vfxP - 0.12f) / 0.88f);
            if (q <= 0.001f)
            {
                alpha = 0f;
            }
            else
            {
                scaleScreenX = (q < 0.72f)
                    ? Mathf.Lerp(0.08f, 1.12f, q / 0.72f)
                    : Mathf.Lerp(1.12f, 1.0f, (q - 0.72f) / 0.28f);
                scaleScreenY = Mathf.Lerp(1.24f, 1.0f, q);
                alpha = Mathf.Clamp01(q * 1.25f) * 0.96f;
                yShift = (1f - q) * 3.5f;
                tint = Color.Lerp(GetTierVfxColor(tier), Color.white, q);
            }
        }
        else if (localT >= appearDur + holdDur)
        {
            // Vanish phase before switching to opposite side
            vfxP = Mathf.Clamp01((localT - (appearDur + holdDur)) / vanishDur);
            drawVfx = true;
            isVanishVfx = true;

            scaleScreenX = Mathf.Lerp(1.0f, 0.06f, vfxP * vfxP);
            scaleScreenY = Mathf.Lerp(1.0f, 1.32f, vfxP);
            alpha = Mathf.Clamp01(1f - vfxP * 1.12f) * 0.96f;
            yShift = -vfxP * 4.5f;
            tint = Color.Lerp(Color.white, GetTierVfxColor(tier), vfxP * 0.75f);
        }

        if (alpha > 0.01f)
        {
            float drawW = isRotated90 ? (baseW * scaleScreenY) : (baseW * scaleScreenX);
            float drawH = isRotated90 ? (baseH * scaleScreenX) : (baseH * scaleScreenY);
            g.drawTextureRotated(tex, bx, by + yShift, drawW, drawH, uprightAngle, false, new Color(tint.r, tint.g, tint.b, alpha));
        }

        if (drawVfx)
        {
            PaintIdleTransitionVfx(g, bx, by + yShift, visualSwordH, tier, isVanishVfx, vfxP, c.charID ^ side);
        }
    }

    private static void ComputeRotatedSwordCenter(Char c, TierConfig cfg, float sw, float bobY, out float sx, out float sy)
    {
        float dx = c.cdir * (sw * cfg.OffsetX);
        float dy = cfg.OffsetY;
        float pitch = c.flySwordSmoothPitch;
        if (Mathf.Abs(pitch) > 0.01f)
        {
            float rad = pitch * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            sx = c.cx + (dx * cos - dy * sin);
            sy = c.cy + bobY + (dx * sin + dy * cos);
        }
        else
        {
            sx = c.cx + dx;
            sy = c.cy + bobY + dy;
        }
    }

    public static void PaintUnderFeet(mGraphics g, Char c)
    {
        PaintUnderFeet(g, c, Mathf.Round(GetCurrentFlyHoverBob(c)));
    }

    public static void PaintUnderFeet(mGraphics g, Char c, float hoverBob)
    {
        if (c == null || !c.isSwordFlying) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;

        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];

        float t = Time.realtimeSinceStartup;
        Texture2D tex = PickFrame(tf.Fly, cfg.Fps, t, c.charID);
        if (tex == null || tex.width <= 0) return;

        float dt = Mathf.Clamp(Time.deltaTime, 0.004f, 0.05f);
        float targetPitch = (c.cdir == 1) ? -c.flySwordDirAngle : c.flySwordDirAngle;
        c.flySwordSmoothPitch = Mathf.Lerp(c.flySwordSmoothPitch, targetPitch, Mathf.Clamp01(dt * 14f));

        float sw = cfg.FlyWidth;
        float sh = sw * ((float)tex.height / (float)tex.width);
        ComputeRotatedSwordCenter(c, cfg, sw, hoverBob, out float sx, out float sy);
        bool flipX = (c.cdir != 1);

        g.drawTextureRotated(tex, sx, sy, sw, sh, c.flySwordSmoothPitch, flipX, Color.white);
    }

    public static void PaintForeground(mGraphics g, Char c)
    {
        PaintForeground(g, c, Mathf.Round(GetCurrentFlyHoverBob(c)));
    }

    public static void PaintForeground(mGraphics g, Char c, float hoverBob)
    {
        if (c == null) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;

        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];

        if (!c.isSwordFlying)
        {
            return;
        }

        if (tf.Front == null || tf.Front.Length == 0) return;

        float t = Time.realtimeSinceStartup;
        Texture2D tex = PickFrame(tf.Front, cfg.Fps, t, c.charID);
        if (tex == null || tex.width <= 0) return;

        float sw = cfg.FlyWidth;
        float sh = sw * ((float)tex.height / (float)tex.width);
        ComputeRotatedSwordCenter(c, cfg, sw, hoverBob, out float sx, out float sy);
        bool flipX = (c.cdir != 1);

        g.drawTextureRotated(tex, sx, sy, sw, sh, c.flySwordSmoothPitch, flipX, Color.white);
    }
}
