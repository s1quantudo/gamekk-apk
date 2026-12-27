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
        public float BackOffsetX = -7.0f;
        public float BackOffsetY = -20.0f;
        public float BackAngle = -38.0f;
        public float BobAmp = 2.2f;
        public float OrbitSpeed = 2.15f;
        public float OrbitMinRadiusX = 36.0f;
        public float OrbitPaddingX = 6.0f;
        public float OrbitRadiusY = 4.0f;
        public float OrbitMinScale = 0.76f;
        public float OrbitMaxScale = 1.08f;
        public float OrbitBackAlpha = 0.76f;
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
                OrbitSpeed = defaults.OrbitSpeed,
                OrbitMinRadiusX = defaults.OrbitMinRadiusX,
                OrbitPaddingX = defaults.OrbitPaddingX,
                OrbitRadiusY = defaults.OrbitRadiusY,
                OrbitMinScale = defaults.OrbitMinScale,
                OrbitMaxScale = defaults.OrbitMaxScale,
                OrbitBackAlpha = defaults.OrbitBackAlpha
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
        if (TryFloat(block, "orbitSpeed", out v)) cfg.OrbitSpeed = Mathf.Max(0.2f, v);
        if (TryFloat(block, "orbitMinRadiusX", out v)) cfg.OrbitMinRadiusX = Mathf.Max(16f, v);
        if (TryFloat(block, "orbitPaddingX", out v)) cfg.OrbitPaddingX = Mathf.Max(0f, v);
        if (TryFloat(block, "orbitRadiusY", out v)) cfg.OrbitRadiusY = Mathf.Max(2f, v);
        if (TryFloat(block, "orbitMinScale", out v)) cfg.OrbitMinScale = Mathf.Clamp(v, 0.35f, 1.2f);
        if (TryFloat(block, "orbitMaxScale", out v)) cfg.OrbitMaxScale = Mathf.Clamp(v, 0.5f, 1.5f);
        if (TryFloat(block, "orbitBackAlpha", out v)) cfg.OrbitBackAlpha = Mathf.Clamp(v, 0.25f, 1.0f);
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

    private static bool IsTitleEffectId(short id)
    {
        return (id >= 18 && id <= 20)
            || (id >= 183 && id <= 187)
            || (id >= 190 && id <= 197)
            || (id >= 201 && id <= 204)
            || (id >= 206 && id <= 218)
            || (id >= 231 && id <= 235)
            || id == 243
            || id == 254;
    }

    private static bool TryGetTitleOrbitAnchor(Char c, out float centerX, out float centerY, out float titleHalfW, out float titleHalfH, out bool hasTitle)
    {
        centerX = 0f;
        centerY = 0f;
        titleHalfW = 0f;
        titleHalfH = 0f;
        hasTitle = false;
        if (c == null || c.statusMe == 14 || c.isInvisible)
        {
            return false;
        }
        // 1. Primary: Danh hiệu trang bị ở fashion[15] (đẩy qua addEffect vào c.vecEFfect, vd: 243 Hồi Sinh Ninja, 196/197 Công Thần, 231-235, 190-195, 201-218, 18-20, 183-187, 254)
        if (c.vecEFfect != null)
        {
            int count = c.vecEFfect.size();
            for (int i = count - 1; i >= 0; i--)
            {
                DataSkillEff eff = c.vecEFfect.elementAt(i) as DataSkillEff;
                if (eff == null || eff.wantDetroy || !IsTitleEffectId(eff.idEff))
                {
                    continue;
                }
                hasTitle = true;
                int anchorY = eff.isHead ? (c.cy - c.heightCharName + 4) : c.cy;
                float minX, maxX, minY, maxY;
                if (eff.TryGetVisualBounds(out minX, out maxX, out minY, out maxY))
                {
                    centerX = c.cx + (minX + maxX) * 0.5f;
                    centerY = anchorY + (minY + maxY) * 0.5f;
                    titleHalfW = Mathf.Max(22f, (maxX - minX) * 0.5f);
                    titleHalfH = Mathf.Max(8f, (maxY - minY) * 0.5f);
                    return true;
                }
                // Fallback while DataSkillEff finishes async load on first frames
                centerX = c.cx;
                centerY = c.cy - 92f;
                titleHalfW = 46f;
                titleHalfH = 15f;
                return true;
            }
        }
        // 2. Legacy fallback: Danh hiệu dạng PartEff ở ID_NAME
        if (c.ID_NAME > -1)
        {
            DataSkillEff titleEff = Char.getPartEff(c.ID_NAME, false);
            if (titleEff != null)
            {
                hasTitle = true;
                int anchorY = c.cy - c.getDyHorse();
                float minX, maxX, minY, maxY;
                if (titleEff.TryGetVisualBounds(out minX, out maxX, out minY, out maxY))
                {
                    centerX = c.cx + (minX + maxX) * 0.5f;
                    centerY = anchorY + (minY + maxY) * 0.5f;
                    titleHalfW = Mathf.Max(20f, (maxX - minX) * 0.5f);
                    titleHalfH = Mathf.Max(8f, (maxY - minY) * 0.5f);
                    return true;
                }
                centerX = c.cx;
                centerY = anchorY - 58f;
                titleHalfW = 36f;
                titleHalfH = 12f;
                return true;
            }
        }
        // 3. No Danh hiệu: still perform a clean compact 3D upright orbit around upper character/head halo
        hasTitle = false;
        centerX = c.cx;
        centerY = c.cy - c.getDyHorse() - 40f;
        titleHalfW = 14f;
        titleHalfH = 8f;
        return true;
    }

    private static void PaintTitleOrbitPass(mGraphics g, Char c, TierConfig cfg, TierFrames tf, bool isFrontPass,
                                            float centerX, float centerY, float titleHalfW, float titleHalfH, bool hasTitle)
    {
        float t = Time.realtimeSinceStartup;
        float phase = (c.charID & 7) * 0.85f;
        float theta = t * cfg.OrbitSpeed + phase;
        float z = Mathf.Sin(theta); // < 0: behind (back pass), >= 0: in front (front pass)
        if (isFrontPass ? (z < 0f) : (z >= 0f))
        {
            return;
        }

        Texture2D tex = (tf.Back != null && tf.Back.Length > 0)
            ? PickFrame(tf.Back, cfg.BackFps, t, c.charID)
            : PickFrame(tf.Fly, cfg.BackFps, t, c.charID);
        if (tex == null || tex.width <= 0) return;

        // Keep strictly upright pointing straight up to the sky regardless of facing direction
        float uprightAngle = (Mathf.Abs(Mathf.Abs(cfg.BackAngle) - 90f) < 15f) ? -90f : 0f;
        float baseW = cfg.BackWidth;
        float baseH = baseW * ((float)tex.height / (float)tex.width);
        float uprightHalfW = (Mathf.Abs(uprightAngle) > 45f) ? (baseH * 0.5f) : (baseW * 0.5f);

        float depthT = (z + 1f) * 0.5f;
        float scale = Mathf.Lerp(cfg.OrbitMinScale, cfg.OrbitMaxScale, depthT);
        float alpha = Mathf.Lerp(cfg.OrbitBackAlpha, 1.0f, depthT);
        float shade = Mathf.Lerp(0.84f, 1.0f, depthT);

        // With title: orbit diameter strictly encloses full title width + sword half-width + padding (never cuts through title)
        // Without title: compact 3D orbit ring around the character
        float radiusX = hasTitle
            ? Mathf.Max(cfg.OrbitMinRadiusX, titleHalfW + uprightHalfW * cfg.OrbitMaxScale + cfg.OrbitPaddingX)
            : Mathf.Max(26f, titleHalfW + uprightHalfW * cfg.OrbitMaxScale + 4f);
        float radiusY = hasTitle
            ? Mathf.Clamp(titleHalfH * 0.55f + cfg.OrbitRadiusY, 6f, 18f)
            : 8f;
        float bob = Mathf.Sin(t * 3.0f + phase) * cfg.BobAmp;

        float sx = centerX + Mathf.Cos(theta) * radiusX;
        float sy = centerY + z * radiusY + bob;

        g.drawTextureRotated(tex, sx, sy, baseW * scale, baseH * scale, uprightAngle, false, new Color(shade, shade, shade, alpha));
    }

    /// <summary>
    /// Back pass (behind danh hiệu & character) of 3D upright orbit.
    /// Called in Char.paint BEFORE paintBottomDataEff so z &lt; 0 passes strictly behind all danh hiệu and character.
    /// </summary>
    public static void PaintTitleOrbitBack(mGraphics g, Char c)
    {
        if (c == null || c.isSwordFlying) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;

        float centerX, centerY, titleHalfW, titleHalfH;
        bool hasTitle;
        if (!TryGetTitleOrbitAnchor(c, out centerX, out centerY, out titleHalfW, out titleHalfH, out hasTitle))
        {
            return;
        }
        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];
        PaintTitleOrbitPass(g, c, cfg, tf, false, centerX, centerY, titleHalfW, titleHalfH, hasTitle);
    }

    /// <summary>
    /// Front pass (in front of danh hiệu & character) of 3D upright orbit.
    /// Called in Char.paint AFTER paintTopDataEff so z &gt;= 0 passes strictly in front of all danh hiệu and character.
    /// </summary>
    public static void PaintTitleOrbitFront(mGraphics g, Char c)
    {
        if (c == null || c.isSwordFlying) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;

        float centerX, centerY, titleHalfW, titleHalfH;
        bool hasTitle;
        if (!TryGetTitleOrbitAnchor(c, out centerX, out centerY, out titleHalfW, out titleHalfH, out hasTitle))
        {
            return;
        }
        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];
        PaintTitleOrbitPass(g, c, cfg, tf, true, centerX, centerY, titleHalfW, titleHalfH, hasTitle);
    }

    public static void PaintOnBack(mGraphics g, Char c)
    {
        if (c == null || c.isSwordFlying) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;

        float centerX, centerY, titleHalfW, titleHalfH;
        bool hasTitle;
        if (TryGetTitleOrbitAnchor(c, out centerX, out centerY, out titleHalfW, out titleHalfH, out hasTitle))
        {
            // Handled cleanly by PaintTitleOrbitBack (before paintBottomDataEff) and PaintTitleOrbitFront (after paintTopDataEff)
            return;
        }

        EnsureConfigLoaded();
        TierFrames tf = GetTierFrames(tier);
        if (tf == null) return;
        TierConfig cfg = _configs[tier];

        float t = Time.realtimeSinceStartup;
        Texture2D tex = (tf.Back != null && tf.Back.Length > 0)
            ? PickFrame(tf.Back, cfg.BackFps, t, c.charID)
            : PickFrame(tf.Fly, cfg.BackFps, t, c.charID);
        if (tex == null || tex.width <= 0) return;

        float bob = Mathf.Sin(t * 3.2f + (c.charID & 7)) * cfg.BobAmp;
        float w = cfg.BackWidth;
        float h = w * ((float)tex.height / (float)tex.width);
        float bx = c.cx + c.cdir * cfg.BackOffsetX;
        float by = c.cy + cfg.BackOffsetY + bob;
        float angle = (c.cdir == 1) ? cfg.BackAngle : -cfg.BackAngle;
        bool flipX = (c.cdir != 1);

        g.drawTextureRotated(tex, bx, by, w, h, angle, flipX, new Color(1f, 1f, 1f, 0.96f));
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
