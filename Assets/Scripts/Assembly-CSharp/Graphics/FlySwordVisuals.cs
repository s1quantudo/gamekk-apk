using System;
using UnityEngine;

/// <summary>
/// Procedural 2.5D VFX & Sprite renderer for Equipment 3 #1: Phi Kiếm (Ngự Kiếm Phi Hành) across 17 forms (+0..+16).
/// - Uses high-res transparent sword sprites (Resources/vip/fly_sword/fly_sword_<tier>.png) preserving true aspect ratio.
/// - Generates cached soft additive VFX textures in RAM once (glow, tapered sword-qi ribbon, wind wave,
///   4-point star, lightning arc, Bagua outer formation ring, Hexagram inner seal, luminous spirit blade).
/// - Renders in 2 depth layers: PaintUnderFeet/PaintOnBack (behind character) + PaintForeground (in front of character)
///   for true 2.5D orbiting spirit swords and multi-layered tiên hiệp effects at 60 FPS with zero per-frame allocations.
/// </summary>
public static class FlySwordVisuals
{
    public const int FIRST_SWORD_ID = 1489;
    public const int LAST_SWORD_ID = 1505;
    public const int FORM_COUNT = 17;

    /// <summary>
    /// Preview switch: when true, Phi Kiếm +0 displays its own crisp +0 sword sprite
    /// combined with the full +16 (Vạn Kiếm Quy Tông) Unity VFX so the effect can be evaluated in-game.
    /// Set back to false once +1..+16 sprites are ready to restore progressive tier-by-tier VFX.
    /// </summary>
    public const bool PREVIEW_TIER16_VFX_ON_TIER0 = true;

    private struct TierProfile
    {
        public Color Primary;
        public Color Core;
        public Color Accent;
        public float SwordWidth;
    }

    private static readonly Texture2D[] _swordTextures = new Texture2D[FORM_COUNT];
    private static readonly bool[] _swordLoadAttempted = new bool[FORM_COUNT];

    // Cached procedural VFX textures (generated lazily once)
    private static bool _vfxReady;
    private static Texture2D _texGlow;
    private static Texture2D _texRibbon;
    private static Texture2D _texWindWave;
    private static Texture2D _texStar;
    private static Texture2D _texLightning;
    private static Texture2D _texFormationOuter;
    private static Texture2D _texFormationInner;
    private static Texture2D _texSpiritBlade;

    private static readonly TierProfile[] _profiles = new TierProfile[FORM_COUNT]
    {
        // Cảnh giới 1 — Sơ Kiếm (+0..+3)
        new TierProfile { Primary = new Color(0.84f, 0.91f, 0.98f, 0.68f), Core = new Color(0.98f, 0.99f, 1.00f, 0.85f), Accent = new Color(0.70f, 0.82f, 0.94f, 0.55f), SwordWidth = 64f }, // +0 Phi Kiếm
        new TierProfile { Primary = new Color(0.36f, 0.96f, 0.78f, 0.75f), Core = new Color(0.88f, 1.00f, 0.95f, 0.90f), Accent = new Color(0.22f, 0.82f, 0.65f, 0.65f), SwordWidth = 65f }, // +1 Thanh Phong
        new TierProfile { Primary = new Color(0.68f, 0.90f, 1.00f, 0.78f), Core = new Color(0.96f, 0.99f, 1.00f, 0.92f), Accent = new Color(0.45f, 0.76f, 0.98f, 0.68f), SwordWidth = 66f }, // +2 Hàn Quang
        new TierProfile { Primary = new Color(0.26f, 0.92f, 0.58f, 0.80f), Core = new Color(0.86f, 1.00f, 0.90f, 0.92f), Accent = new Color(0.18f, 0.76f, 0.72f, 0.70f), SwordWidth = 67f }, // +3 Thanh Long

        // Cảnh giới 2 — Linh Kiếm (+4..+7)
        new TierProfile { Primary = new Color(1.00f, 0.38f, 0.10f, 0.86f), Core = new Color(1.00f, 0.92f, 0.62f, 0.95f), Accent = new Color(1.00f, 0.64f, 0.16f, 0.78f), SwordWidth = 68f }, // +4 Liệt Hỏa
        new TierProfile { Primary = new Color(0.30f, 0.82f, 1.00f, 0.86f), Core = new Color(0.92f, 0.98f, 1.00f, 0.95f), Accent = new Color(0.55f, 0.92f, 1.00f, 0.78f), SwordWidth = 68f }, // +5 Huyền Băng
        new TierProfile { Primary = new Color(0.66f, 0.34f, 1.00f, 0.88f), Core = new Color(0.92f, 0.88f, 1.00f, 0.96f), Accent = new Color(0.34f, 0.74f, 1.00f, 0.82f), SwordWidth = 69f }, // +6 Cuồng Phong Lôi
        new TierProfile { Primary = new Color(1.00f, 0.56f, 0.22f, 0.88f), Core = new Color(1.00f, 0.96f, 0.86f, 0.95f), Accent = new Color(0.32f, 0.88f, 1.00f, 0.82f), SwordWidth = 70f }, // +7 Tam Hệ

        // Cảnh giới 3 — Thánh Kiếm (+8..+11)
        new TierProfile { Primary = new Color(1.00f, 0.78f, 0.18f, 0.90f), Core = new Color(1.00f, 0.97f, 0.78f, 0.96f), Accent = new Color(1.00f, 0.58f, 0.10f, 0.80f), SwordWidth = 71f }, // +8 Kim Long
        new TierProfile { Primary = new Color(0.95f, 0.12f, 0.22f, 0.90f), Core = new Color(1.00f, 0.72f, 0.74f, 0.94f), Accent = new Color(0.62f, 0.05f, 0.16f, 0.82f), SwordWidth = 71f }, // +9 Huyết Sát
        new TierProfile { Primary = new Color(0.46f, 0.56f, 1.00f, 0.92f), Core = new Color(0.92f, 0.95f, 1.00f, 0.96f), Accent = new Color(0.76f, 0.44f, 1.00f, 0.84f), SwordWidth = 72f }, // +10 Tinh Hà
        new TierProfile { Primary = new Color(0.36f, 0.86f, 1.00f, 0.92f), Core = new Color(0.96f, 0.99f, 1.00f, 0.96f), Accent = new Color(1.00f, 0.54f, 0.26f, 0.84f), SwordWidth = 72f }, // +11 Song Kiếm

        // Cảnh giới 4 — Tiên Kiếm (+12..+13)
        new TierProfile { Primary = new Color(1.00f, 0.90f, 0.46f, 0.94f), Core = new Color(1.00f, 0.99f, 0.88f, 0.98f), Accent = new Color(0.60f, 0.96f, 1.00f, 0.84f), SwordWidth = 74f }, // +12 Cửu Thiên
        new TierProfile { Primary = new Color(0.32f, 0.98f, 0.78f, 0.94f), Core = new Color(0.92f, 1.00f, 0.96f, 0.98f), Accent = new Color(1.00f, 0.88f, 0.42f, 0.86f), SwordWidth = 74f }, // +13 Tam Tài

        // Cảnh giới 5 — Thần Kiếm (+14..+16)
        new TierProfile { Primary = new Color(0.34f, 0.98f, 0.50f, 0.95f), Core = new Color(0.92f, 1.00f, 0.90f, 0.98f), Accent = new Color(0.18f, 0.82f, 0.68f, 0.88f), SwordWidth = 76f }, // +14 Tru Tiên
        new TierProfile { Primary = new Color(0.46f, 0.78f, 1.00f, 0.96f), Core = new Color(0.94f, 0.98f, 1.00f, 0.99f), Accent = new Color(0.84f, 0.68f, 1.00f, 0.88f), SwordWidth = 76f }, // +15 Thất Tinh
        new TierProfile { Primary = new Color(1.00f, 0.76f, 0.18f, 0.98f), Core = new Color(1.00f, 0.97f, 0.78f, 1.00f), Accent = new Color(1.00f, 0.46f, 0.12f, 0.90f), SwordWidth = 76f }, // +16 Vạn Kiếm Quy Tông
    };

    public static bool IsFlySwordItemId(int id)
    {
        return id >= FIRST_SWORD_ID && id <= LAST_SWORD_ID;
    }

    public static int TierForItemId(int id)
    {
        return IsFlySwordItemId(id) ? (id - FIRST_SWORD_ID) : -1;
    }

    private static int ResolveVfxTier(int displayTier)
    {
        if (PREVIEW_TIER16_VFX_ON_TIER0 && displayTier == 0)
        {
            return 16;
        }
        return Mathf.Clamp(displayTier, 0, FORM_COUNT - 1);
    }

    public static Texture2D GetSwordTexture(int tier)
    {
        if (tier < 0 || tier >= FORM_COUNT)
        {
            return null;
        }
        if (!_swordLoadAttempted[tier])
        {
            _swordLoadAttempted[tier] = true;
            _swordTextures[tier] = Resources.Load<Texture2D>("vip/fly_sword/fly_sword_" + tier);
            if (_swordTextures[tier] != null)
            {
                _swordTextures[tier].filterMode = FilterMode.Bilinear;
                _swordTextures[tier].wrapMode = TextureWrapMode.Clamp;
            }
        }
        return _swordTextures[tier];
    }

    public static Color GetTrailColor(int tier)
    {
        int vt = ResolveVfxTier(tier);
        return _profiles[vt].Primary;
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
                    // Server can force-cancel local flight (e.g. CC/death/unequip)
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
        }
        catch (Exception)
        {
        }
    }

    // =========================================================================
    // GROUNDED RENDER — Sword floats behind character's back
    // =========================================================================
    public static void PaintOnBack(mGraphics g, Char c)
    {
        if (c == null || c.isSwordFlying) return;
        int displayTier = c.getEffectiveFlySwordDisplayTier();
        if (displayTier < 0) return;
        Texture2D tex = GetSwordTexture(displayTier);
        if (tex == null) return;

        EnsureVfxTextures();
        int vfxTier = ResolveVfxTier(displayTier);
        TierProfile prof = _profiles[vfxTier];

        float t = Time.realtimeSinceStartup;
        float seed = (c.charID & 31) * 0.73f;
        float bob = Mathf.Sin(t * 3.1f + seed) * 2.2f;

        float sw = prof.SwordWidth * 0.78f;
        float aspect = (tex.width > 0) ? ((float)tex.height / (float)tex.width) : 0.375f;
        float sh = sw * aspect;

        float bx = c.cx - c.cdir * 7f;
        float by = c.cy - 20f + bob;
        float angle = (c.cdir == 1) ? -38f : 38f;
        bool flipX = (c.cdir != 1);

        // Subtle aura glow behind grounded sword
        float pulse = 0.82f + 0.18f * Mathf.Sin(t * 4.2f + seed);
        if (vfxTier >= 4)
        {
            Color auraCol = WithAlpha(prof.Primary, (vfxTier >= 12 ? 0.34f : 0.22f) * pulse);
            g.drawTextureOriented(_texGlow, bx, by, sw * 1.15f, sw * 0.55f, angle, false, auraCol, true);
        }

        // Regal mini sword-halo behind shoulders for Thần Kiếm (+15/+16)
        if (vfxTier >= 15)
        {
            float haloX = c.cx - c.cdir * 5f;
            float haloY = c.cy - 22f + bob * 0.6f;
            g.drawTextureOriented(_texFormationInner, haloX, haloY, 34f, 34f, t * 28f, false,
                WithAlpha(prof.Primary, 0.26f * pulse), true);

            int fanCount = (vfxTier >= 16) ? 4 : 2;
            for (int i = 0; i < fanCount; i++)
            {
                float frac = (fanCount == 1) ? 0f : ((float)i / (float)(fanCount - 1) - 0.5f);
                float fanDeg = -90f + frac * 110f + Mathf.Sin(t * 2.8f + i * 1.3f) * 4f;
                float rad = fanDeg * Mathf.Deg2Rad;
                float dist = 17f + Mathf.Sin(t * 3.5f + i) * 1.4f;
                float sx = haloX + Mathf.Cos(rad) * dist;
                float sy = haloY + Mathf.Sin(rad) * dist;
                g.drawTextureOriented(_texSpiritBlade, sx, sy, 22f, 7f, fanDeg, false,
                    WithAlpha(prof.Primary, 0.56f * pulse), true);
                g.drawTextureOriented(_texSpiritBlade, sx, sy, 18f, 4.5f, fanDeg, false,
                    WithAlpha(prof.Core, 0.48f * pulse), true);
            }
        }

        // Main physical sword behind back
        g.drawTextureOriented(tex, bx, by, sw, sh, angle, flipX, new Color(1f, 1f, 1f, 0.96f), false);

        // Subtle drifting sparks on grounded high tiers
        if (vfxTier >= 8)
        {
            PaintGroundedMotes(g, bx, by, vfxTier, prof, t, seed);
        }
    }

    // =========================================================================
    // FLYING BACK PASS — Formation rings, ribbons, back spirit swords, main sword
    // =========================================================================
    public static void PaintUnderFeet(mGraphics g, Char c)
    {
        if (c == null || !c.isSwordFlying) return;
        int displayTier = c.getEffectiveFlySwordDisplayTier();
        if (displayTier < 0) return;
        Texture2D tex = GetSwordTexture(displayTier);
        if (tex == null) return;

        EnsureVfxTextures();
        int vfxTier = ResolveVfxTier(displayTier);
        TierProfile prof = _profiles[vfxTier];

        float t = Time.realtimeSinceStartup;
        float seed = (c.charID & 31) * 0.73f;
        float dt = Mathf.Clamp(Time.deltaTime, 0.004f, 0.05f);

        // Smooth pitch interpolation so takeoff/turn feels silky instead of snapping
        float targetSignedPitch = (c.cdir == 1) ? -c.flySwordDirAngle : c.flySwordDirAngle;
        c.flySwordSmoothPitch = Mathf.Lerp(c.flySwordSmoothPitch, targetSignedPitch, Mathf.Clamp01(dt * 14f));
        float signedPitch = c.flySwordSmoothPitch;

        bool isMoving = (c.cvx != 0 || c.cvy != 0);
        float hoverBob = isMoving
            ? Mathf.Sin(t * 7.0f + seed) * 0.9f
            : Mathf.Sin(t * 4.6f + seed) * 2.3f;

        float sw = prof.SwordWidth;
        float aspect = (tex.width > 0) ? ((float)tex.height / (float)tex.width) : 0.375f;
        float sh = sw * aspect;

        // Place wide flat blade surface squarely beneath character's feet
        float swordX = c.cx - c.cdir * (sw * 0.055f);
        float swordY = c.cy + 2.5f + hoverBob;
        bool flipX = (c.cdir != 1);
        float pulse = 0.85f + 0.15f * Mathf.Sin(t * 5.2f + seed);

        // 1. Continuous curved sword-qi ribbon trail behind the flying sword
        PaintSwordQiTrail(g, c, vfxTier, prof, swordX, swordY, signedPitch, t, seed);

        // 2. Celestial rotating 2.5D formation rings under feet (+12..+16)
        if (vfxTier >= 12)
        {
            PaintFormationRings(g, c, vfxTier, prof, c.cx, c.cy + 5f + hoverBob, signedPitch * 0.55f, t, seed, pulse);
        }

        // 3. Soft divine aura bloom under blade & subtle rising mist behind character
        float bloomW = sw * (vfxTier >= 14 ? 1.48f : (vfxTier >= 8 ? 1.28f : 1.05f));
        float bloomH = sh * (vfxTier >= 14 ? 1.65f : 1.25f);
        g.drawTextureOriented(_texGlow, swordX, swordY + 1f, bloomW, bloomH, signedPitch, false,
            WithAlpha(prof.Primary, (vfxTier >= 12 ? 0.52f : 0.34f) * pulse), true);
        if (vfxTier >= 14)
        {
            // Subtle warm halo behind character's torso (never obscures sprite)
            g.drawTextureOriented(_texGlow, c.cx, c.cy - 14f + hoverBob * 0.5f, 44f, 48f, 0f, false,
                WithAlpha(prof.Primary, 0.24f * pulse), true);
            g.drawTextureOriented(_texGlow, c.cx, c.cy - 15f + hoverBob * 0.5f, 24f, 26f, 0f, false,
                WithAlpha(prof.Core, 0.16f * pulse), true);
        }

        // 4. Majestic back sword-fan (Vạn Kiếm Luân) behind character (+16)
        if (vfxTier >= 16)
        {
            PaintSupremeBackSwordWheel(g, c, prof, c.cx, c.cy - 18f + hoverBob * 0.65f, signedPitch, isMoving, t, seed, pulse);
        }

        // 5. Orbiting 2.5D spirit swords — BACK HALF (behind character: sin(orbit) < 0)
        if (vfxTier >= 13)
        {
            PaintOrbitingSpiritSwords(g, c, vfxTier, prof, c.cx, c.cy - 15f + hoverBob * 0.7f, signedPitch, isMoving, t, seed, false);
        }

        // 6. Flowing wind / qi streams gliding beneath the blade belly
        PaintUnderBladeWindStreams(g, c, vfxTier, prof, swordX, swordY, sw, signedPitch, flipX, t, seed);

        // 7. Companion parallel sword for +11 Song Kiếm Hợp Bích
        if (vfxTier == 11)
        {
            float twinBob = Mathf.Sin(t * 5.2f + seed + 2.1f) * 2.2f;
            float twinX = swordX - c.cdir * 6f;
            float twinY = swordY + 6f + twinBob;
            g.drawTextureOriented(_texGlow, twinX, twinY, sw * 0.95f, sh * 1.15f, signedPitch, false,
                WithAlpha(prof.Accent, 0.38f * pulse), true);
            g.drawTextureOriented(tex, twinX, twinY, sw * 0.90f, sh * 0.90f, signedPitch, flipX,
                new Color(1f, 0.92f, 0.86f, 0.88f), false);
        }

        // 8. Main physical flying sword sprite directly beneath character's feet
        g.drawTextureOriented(tex, swordX, swordY, sw, sh, signedPitch, flipX, Color.white, false);

        // 9. Animated specular metallic / qi shimmer gliding along the blade edge
        PaintBladeShimmer(g, c, vfxTier, prof, swordX, swordY, sw, sh, signedPitch, t, seed);
    }

    // =========================================================================
    // FLYING FOREGROUND PASS — Front spirit swords & sparkling foreground motes
    // =========================================================================
    public static void PaintForeground(mGraphics g, Char c)
    {
        if (c == null || !c.isSwordFlying) return;
        int displayTier = c.getEffectiveFlySwordDisplayTier();
        if (displayTier < 0) return;

        EnsureVfxTextures();
        int vfxTier = ResolveVfxTier(displayTier);
        TierProfile prof = _profiles[vfxTier];

        float t = Time.realtimeSinceStartup;
        float seed = (c.charID & 31) * 0.73f;
        float signedPitch = c.flySwordSmoothPitch;
        bool isMoving = (c.cvx != 0 || c.cvy != 0);
        float hoverBob = isMoving
            ? Mathf.Sin(t * 7.0f + seed) * 0.9f
            : Mathf.Sin(t * 4.6f + seed) * 2.3f;

        // 1. Orbiting 2.5D spirit swords — FRONT HALF (passes in front of character: sin(orbit) >= 0)
        if (vfxTier >= 13)
        {
            PaintOrbitingSpiritSwords(g, c, vfxTier, prof, c.cx, c.cy - 15f + hoverBob * 0.7f, signedPitch, isMoving, t, seed, true);
        }

        // 2. Lightning crackles along blade for +6 Cuồng Phong Lôi & occasional divine arcs on +16
        if (vfxTier == 6 || vfxTier >= 16)
        {
            PaintEnergyArcs(g, c, vfxTier, prof, c.cx, c.cy + 1f + hoverBob, signedPitch, t, seed);
        }

        // 3. Sparkling foreground sword-qi stars, embers, frost crystals & energy motes
        PaintFlyingParticles(g, c, vfxTier, prof, c.cx, c.cy + hoverBob, signedPitch, isMoving, t, seed);
    }

    // =========================================================================
    // VFX SUBSYSTEMS
    // =========================================================================

    private static void PaintSwordQiTrail(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float swordX, float swordY, float signedPitch, float t, float seed)
    {
        int count = c.flyTrailCount;
        if (count < 2) return;

        // Build smooth spine starting from sword underside/tail
        int total = count + 1;
        float baseWidth = 5.0f + vfxTier * 0.48f;
        if (vfxTier >= 14) baseWidth += 3.0f;

        // Outer wide colored sword-qi ribbon
        DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 1.55f, 0f, 0f,
            WithAlpha(prof.Primary, vfxTier >= 12 ? 0.70f : 0.52f), t, seed);

        // Inner bright white-hot core ribbon
        DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 0.65f, 0f, 0f,
            WithAlpha(prof.Core, vfxTier >= 12 ? 0.82f : 0.60f), t, seed);

        // Elemental / high-tier intertwining helical secondary ribbons
        if (vfxTier == 7)
        {
            // Tam Hệ Tụ Linh: 3 strands — Hỏa (cam đỏ), Băng (lam), Phong (lục)
            DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 0.52f, 4.6f, 0.0f, new Color(1.00f, 0.38f, 0.12f, 0.68f), t, seed);
            DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 0.52f, 4.6f, 2.09f, new Color(0.28f, 0.86f, 1.00f, 0.68f), t, seed);
            DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 0.52f, 4.6f, 4.18f, new Color(0.28f, 0.96f, 0.62f, 0.68f), t, seed);
        }
        else if (vfxTier >= 10)
        {
            // Dual counter-weaving helical qi filaments
            float amp = (vfxTier >= 16) ? 6.2f : 4.2f;
            DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 0.44f, amp, 0f,
                WithAlpha(prof.Accent, 0.66f), t, seed);
            DrawRibbonStrip(g, c, swordX, swordY, total, baseWidth * 0.40f, amp, Mathf.PI,
                WithAlpha(prof.Core, 0.54f), t, seed);
        }
    }

    private static void DrawRibbonStrip(
        mGraphics g, Char c, float headX, float headY, int total,
        float maxHalfW, float waveAmp, float wavePhase, Color col, float t, float seed)
    {
        float prevX = headX, prevY = headY;
        float prevNX = 0f, prevNY = 1f;
        float prevHW = maxHalfW * 0.72f;
        bool hasPrev = false;

        for (int i = 1; i < total; i++)
        {
            float px = c.flyTrailX[i - 1];
            float py = c.flyTrailY[i - 1];

            float frac = (float)i / (float)(total - 1); // 0 -> 1 tail
            float dx = px - prevX;
            float dy = py - prevY;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.25f)
            {
                continue;
            }
            float nx = -dy / len;
            float ny = dx / len;

            // Optional sinusoidal weave perpendicular to path
            if (waveAmp > 0.01f)
            {
                float envelope = Mathf.Sin(frac * Mathf.PI);
                float off = Mathf.Sin(t * 9.5f - frac * 8.5f + wavePhase + seed) * waveAmp * envelope;
                px += nx * off;
                py += ny * off;
            }

            float taper = Mathf.Pow(1f - frac, 0.85f);
            float hw = Mathf.Max(0.4f, maxHalfW * taper);
            float segAlpha = col.a * taper;

            if (hasPrev)
            {
                float u0 = (float)(i - 1) / (float)(total - 1);
                float u1 = frac;
                Color segCol = WithAlpha(col, segAlpha);
                g.drawQuadRibbon(
                    _texRibbon,
                    prevX + prevNX * prevHW, prevY + prevNY * prevHW,
                    px + nx * hw, py + ny * hw,
                    px - nx * hw, py - ny * hw,
                    prevX - prevNX * prevHW, prevY - prevNY * prevHW,
                    u0, u1, segCol, true);
            }

            prevX = px;
            prevY = py;
            prevNX = nx;
            prevNY = ny;
            prevHW = hw;
            hasPrev = true;
        }
    }

    private static void PaintFormationRings(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float cx, float cy, float tiltDeg, float t, float seed, float pulse)
    {
        float outerDiam = (vfxTier >= 16) ? 92f : ((vfxTier >= 14) ? 80f : 68f);
        float squashY = 0.31f;

        // Soft glowing disc beneath formation
        g.drawTextureEllipseSpin(_texGlow, cx, cy, outerDiam * 1.12f, squashY, tiltDeg, 0f,
            WithAlpha(prof.Primary, 0.30f * pulse), true);

        // Outer Bagua Celestial Sword Array spinning clockwise
        float outerSpin = t * 44f + seed * 30f;
        g.drawTextureEllipseSpin(_texFormationOuter, cx, cy, outerDiam, squashY, tiltDeg, outerSpin,
            WithAlpha(prof.Primary, (vfxTier >= 16 ? 0.88f : 0.72f) * pulse), true);

        // Crisp luminous inner highlight on outer ring
        g.drawTextureEllipseSpin(_texFormationOuter, cx, cy, outerDiam * 0.99f, squashY, tiltDeg, outerSpin,
            WithAlpha(prof.Core, (vfxTier >= 16 ? 0.36f : 0.22f) * pulse), true);

        // Second counter-rotating Hexagram Seal for Thần Kiếm (+14..+16)
        if (vfxTier >= 14)
        {
            float innerDiam = outerDiam * 0.66f;
            float innerSpin = -t * 76f - seed * 20f;
            g.drawTextureEllipseSpin(_texFormationInner, cx, cy - 0.5f, innerDiam, squashY, tiltDeg, innerSpin,
                WithAlpha(prof.Core, 0.78f * pulse), true);
        }

        // Third outer divine shock-pulse ring expanding gently on +16
        if (vfxTier >= 16)
        {
            float wave = (t * 0.55f + seed * 0.13f) % 1f;
            float waveDiam = outerDiam * (0.72f + wave * 0.62f);
            float waveAlpha = Mathf.Sin(wave * Mathf.PI) * 0.38f;
            g.drawTextureEllipseSpin(_texFormationInner, cx, cy + 0.5f, waveDiam, squashY, tiltDeg, t * 24f,
                WithAlpha(prof.Accent, waveAlpha), true);
        }
    }

    private static void PaintSupremeBackSwordWheel(
        mGraphics g, Char c, TierProfile prof,
        float centerX, float centerY, float signedPitch, bool isMoving,
        float t, float seed, float pulse)
    {
        // Majestic royal golden halo of 6 spirit swords fanned behind the character's back
        float wheelX = centerX - c.cdir * (isMoving ? 10f : 3f);
        float wheelY = centerY - 2f;

        // Faint golden celestial halo behind shoulders
        g.drawTextureOriented(_texFormationInner, wheelX, wheelY, 50f, 50f, t * 24f, false,
            WithAlpha(prof.Primary, 0.24f * pulse), true);

        const int WHEEL_COUNT = 6;
        for (int i = 0; i < WHEEL_COUNT; i++)
        {
            float frac = (float)i / (float)(WHEEL_COUNT - 1) - 0.5f; // -0.5 .. +0.5
            float breath = Mathf.Sin(t * 4.0f + i * 0.9f + seed) * 2.2f;

            float swordAngle;
            float sx, sy;
            if (isMoving)
            {
                // Aerodynamic sweeping vanguard formation pointing along flight direction!
                float side = (i % 2 == 0) ? -1f : 1f;
                int rank = i / 2; // 0, 1, 2
                float backDist = 14f + rank * 11f + breath * 0.4f;
                float spreadY = side * (9f + rank * 6.5f);
                float pitchRad = signedPitch * Mathf.Deg2Rad;
                float fwdX = c.cdir * Mathf.Cos(pitchRad);
                float fwdY = c.cdir * Mathf.Sin(pitchRad);
                float perpX = -fwdY;
                float perpY = fwdX;

                sx = centerX - fwdX * backDist + perpX * spreadY;
                sy = centerY + 3f - fwdY * backDist + perpY * spreadY;
                swordAngle = (c.cdir == 1) ? signedPitch : (180f + signedPitch);
            }
            else
            {
                // Hovering: royal celestial fan halo radiating behind back!
                float fanDeg = -90f + frac * 144f + Mathf.Sin(t * 2.4f + i * 1.1f) * 3.5f;
                float rad = fanDeg * Mathf.Deg2Rad;
                float dist = 28f + breath;
                sx = wheelX + Mathf.Cos(rad) * dist;
                sy = wheelY + Mathf.Sin(rad) * dist * 0.90f;
                swordAngle = fanDeg;
            }

            float bladeLen = isMoving ? 30f : 27f;
            float bladeH = bladeLen * 0.30f;

            // Golden aura + razor white-gold core
            g.drawTextureOriented(_texGlow, sx, sy, bladeLen * 0.9f, bladeH * 1.8f, swordAngle, false,
                WithAlpha(prof.Primary, 0.28f * pulse), true);
            g.drawTextureOriented(_texSpiritBlade, sx, sy, bladeLen, bladeH, swordAngle, false,
                WithAlpha(prof.Primary, 0.78f * pulse), true);
            g.drawTextureOriented(_texSpiritBlade, sx, sy, bladeLen * 0.86f, bladeH * 0.62f, swordAngle, false,
                WithAlpha(prof.Core, 0.74f * pulse), true);
        }
    }

    private static void PaintOrbitingSpiritSwords(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float centerX, float centerY, float signedPitch, bool isMoving,
        float t, float seed, bool frontPass)
    {
        // +13 Tam Tài = 2 orbiting (+1 main = 3)
        // +14 Tru Tiên = 3 orbiting
        // +15 Thất Tinh = 6 orbiting (+1 main = 7)
        // +16 Vạn Kiếm Quy Tông = 8 orbiting (+ 6 back wheel + 1 main = 15 blades!)
        int orbitCount = (vfxTier >= 16) ? 8 : ((vfxTier >= 15) ? 6 : ((vfxTier >= 14) ? 3 : 2));
        float rx = (vfxTier >= 16) ? 48f : ((vfxTier >= 15) ? 40f : 34f);
        float ry = (vfxTier >= 16) ? 12.5f : 10.5f;
        float speed = (vfxTier >= 16) ? 2.15f : 1.75f;
        float tiltRad = (signedPitch * 0.45f) * Mathf.Deg2Rad;
        float cosT = Mathf.Cos(tiltRad);
        float sinT = Mathf.Sin(tiltRad);

        for (int i = 0; i < orbitCount; i++)
        {
            float theta = t * speed + seed + (i * Mathf.PI * 2f / orbitCount);
            float sinA = Mathf.Sin(theta);
            bool isFront = (sinA >= 0f);
            if (isFront != frontPass)
            {
                continue;
            }

            float cosA = Mathf.Cos(theta);
            float lx = cosA * rx;
            float ly = sinA * ry;
            float ox = centerX + lx * cosT - ly * sinT;
            float oy = centerY + lx * sinT + ly * cosT + Mathf.Sin(theta * 2f + t * 3f) * 2.0f;

            // Depth scaling & brightness: front blades larger & brighter, back blades softer
            float depth01 = (sinA + 1f) * 0.5f; // 0 = far back, 1 = closest front
            float scale = Mathf.Lerp(0.74f, 1.12f, depth01);
            float alpha = Mathf.Lerp(0.50f, 0.96f, depth01);

            float angleDeg;
            if (isMoving)
            {
                // Sleekly align toward flight heading while orbiting!
                angleDeg = (c.cdir == 1) ? signedPitch : (180f + signedPitch);
                // Slight subtle dynamic yaw from orbit
                angleDeg += cosA * 8f;
            }
            else
            {
                // Point along 2.5D orbital tangent!
                float tx = -sinA * rx;
                float ty = cosA * ry;
                float rtx = tx * cosT - ty * sinT;
                float rty = tx * sinT + ty * cosT;
                angleDeg = Mathf.Atan2(rty, rtx) * Mathf.Rad2Deg;
            }

            float len = ((vfxTier >= 16) ? 30f : 26f) * scale;
            float h = len * 0.30f;

            // Trailing luminous sword-qi streak behind each orbiting spirit blade
            float rad = angleDeg * Mathf.Deg2Rad;
            float tailX = ox - Mathf.Cos(rad) * (len * 0.45f);
            float tailY = oy - Mathf.Sin(rad) * (len * 0.45f);
            g.drawTextureOriented(_texRibbon, tailX, tailY, len * 0.95f, h * 0.95f, angleDeg, true,
                WithAlpha(prof.Accent, alpha * 0.45f), true);

            // Outer golden spirit blade + white-hot core blade
            Color outerCol = (vfxTier == 16 && (i % 2 == 1)) ? prof.Accent : prof.Primary;
            g.drawTextureOriented(_texSpiritBlade, ox, oy, len, h, angleDeg, false,
                WithAlpha(outerCol, alpha * 0.88f), true);
            g.drawTextureOriented(_texSpiritBlade, ox, oy, len * 0.88f, h * 0.58f, angleDeg, false,
                WithAlpha(prof.Core, alpha * 0.82f), true);
        }
    }

    private static void PaintUnderBladeWindStreams(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float swordX, float swordY, float sw, float signedPitch, bool flipX, float t, float seed)
    {
        float pitchRad = signedPitch * Mathf.Deg2Rad;
        float cosP = Mathf.Cos(pitchRad);
        float sinP = Mathf.Sin(pitchRad);
        float dirSign = c.cdir;

        int streamCount = (vfxTier >= 12) ? 3 : 2;
        for (int i = 0; i < streamCount; i++)
        {
            float cycle = (t * (1.25f + i * 0.28f) + i * 0.37f + seed * 0.19f) % 1f;
            float env = Mathf.Sin(cycle * Mathf.PI);
            // Slide backward along underside of blade from front -> past hilt
            float along = (0.38f - cycle * 0.92f) * sw * dirSign;
            float under = 5.5f + i * 2.2f + Mathf.Sin(cycle * Mathf.PI * 2f + i) * 1.4f;

            float wx = swordX + along * cosP - under * sinP;
            float wy = swordY + along * sinP + under * cosP;
            float wLen = sw * (0.58f + i * 0.14f);
            float wH = 7.5f + (vfxTier >= 12 ? 3.0f : 1.0f);

            Color wCol = (i == 0)
                ? WithAlpha(prof.Core, env * (vfxTier >= 12 ? 0.52f : 0.42f))
                : WithAlpha(prof.Primary, env * (vfxTier >= 12 ? 0.58f : 0.36f));
            g.drawTextureOriented(_texWindWave, wx, wy, wLen, wH, signedPitch, flipX, wCol, true);
        }
    }

    private static void PaintBladeShimmer(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float swordX, float swordY, float sw, float sh, float signedPitch, float t, float seed)
    {
        float cycle = (t * 0.45f + seed * 0.17f) % 1f;
        if (cycle > 0.42f) return;

        float u = cycle / 0.42f; // 0 -> 1 glide hilt -> tip
        float env = Mathf.Sin(u * Mathf.PI);
        float along = (-0.28f + u * 0.72f) * sw * c.cdir;
        float rad = signedPitch * Mathf.Deg2Rad;
        float gx = swordX + along * Mathf.Cos(rad);
        float gy = swordY + along * Mathf.Sin(rad);

        g.drawTextureOriented(_texStar, gx, gy, 14f, 14f, signedPitch + u * 45f, false,
            WithAlpha(prof.Core, env * (vfxTier >= 12 ? 0.85f : 0.55f)), true);
    }

    private static void PaintEnergyArcs(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float cx, float cy, float signedPitch, float t, float seed)
    {
        int slot = (int)(t * 14f);
        for (int i = 0; i < 2; i++)
        {
            float h = Hash01(slot * 17 + i * 53 + c.charID);
            if (vfxTier >= 16 && h < 0.42f) continue; // Crisp intermittent divine flashes on +16
            if (vfxTier == 6 && h < 0.20f) continue;  // Frequent lightning on +6

            float ox = (Hash01(slot * 31 + i * 19) - 0.5f) * 34f;
            float oy = (Hash01(slot * 47 + i * 29) - 0.5f) * 14f;
            float ang = signedPitch + (Hash01(slot * 61 + i * 7) - 0.5f) * 28f;
            float len = 26f + Hash01(slot * 73 + i) * 26f;

            Color arcCol = (vfxTier == 6)
                ? new Color(0.72f, 0.58f, 1.00f, 0.82f)
                : WithAlpha(prof.Core, 0.70f);
            g.drawTextureOriented(_texLightning, cx + ox, cy + oy, len, 9f, ang, (h > 0.7f), arcCol, true);
        }
    }

    private static void PaintFlyingParticles(
        mGraphics g, Char c, int vfxTier, TierProfile prof,
        float cx, float cy, float signedPitch, bool isMoving, float t, float seed)
    {
        int count = (vfxTier >= 16) ? 18 : ((vfxTier >= 12) ? 14 : ((vfxTier >= 8) ? 10 : ((vfxTier >= 4) ? 8 : 5)));
        float pitchRad = signedPitch * Mathf.Deg2Rad;
        float cosP = Mathf.Cos(pitchRad);
        float sinP = Mathf.Sin(pitchRad);

        for (int i = 0; i < count; i++)
        {
            float h1 = Hash01(i * 19 + 7 + (c.charID & 15) * 31);
            float h2 = Hash01(i * 41 + 13 + (c.charID & 15) * 17);
            float h3 = Hash01(i * 67 + 29);

            float lifeSpeed = 0.75f + h1 * 0.75f;
            float age = (t * lifeSpeed + h2 + seed * 0.1f) % 1f;
            float fade = Mathf.Sin(age * Mathf.PI);
            if (fade <= 0.04f) continue;

            float px, py;
            if (isMoving)
            {
                // Stream backward along the flight path with organic vertical swirl
                float back = (-12f + age * 66f) * c.cdir;
                float spread = (h3 - 0.5f) * 28f + Mathf.Sin(age * 7f + i) * 4f;
                px = cx - back * cosP - spread * sinP;
                py = cy - back * sinP + spread * cosP - age * 8f;
            }
            else
            {
                // Hovering: celestial motes rise smoothly in a gentle spiral from the sword & formation ring
                float angle = h2 * Mathf.PI * 2f + age * 2.4f;
                float radius = (10f + h3 * 30f) * (1f - age * 0.25f);
                px = cx + Mathf.Cos(angle) * radius;
                py = cy + 4f + Mathf.Sin(angle) * (radius * 0.28f) - age * (vfxTier >= 12 ? 36f : 22f);
            }

            float twinkle = 0.65f + 0.35f * Mathf.Sin(t * (10f + h1 * 8f) + i * 2.3f);
            float sz = (4.5f + h1 * (vfxTier >= 12 ? 8.5f : 5.5f)) * (0.65f + 0.35f * fade);
            bool useStar = (vfxTier >= 10 || vfxTier == 5 || (i % 3 == 0));

            Color pCol = (i % 3 == 0)
                ? WithAlpha(prof.Core, fade * twinkle * 0.92f)
                : ((i % 3 == 1) ? WithAlpha(prof.Primary, fade * twinkle * 0.86f) : WithAlpha(prof.Accent, fade * twinkle * 0.80f));

            if (useStar)
            {
                g.drawTextureOriented(_texStar, px, py, sz * 1.35f, sz * 1.35f, t * 40f + i * 27f, false, pCol, true);
            }
            else
            {
                g.drawTextureOriented(_texGlow, px, py, sz, sz, 0f, false, pCol, true);
            }
        }
    }

    private static void PaintGroundedMotes(
        mGraphics g, float bx, float by, int vfxTier, TierProfile prof, float t, float seed)
    {
        int count = (vfxTier >= 16) ? 7 : 4;
        for (int i = 0; i < count; i++)
        {
            float h1 = Hash01(i * 23 + 5);
            float h2 = Hash01(i * 59 + 11);
            float age = (t * (0.55f + h1 * 0.45f) + h2 + seed * 0.2f) % 1f;
            float fade = Mathf.Sin(age * Mathf.PI);
            float px = bx + (h1 - 0.5f) * 26f + Mathf.Sin(age * 6f + i) * 3f;
            float py = by + 8f - age * 26f;
            float sz = (4f + h2 * 4.5f) * fade;
            g.drawTextureOriented(_texStar, px, py, sz * 1.4f, sz * 1.4f, t * 30f + i * 40f, false,
                WithAlpha((i % 2 == 0) ? prof.Core : prof.Primary, fade * 0.72f), true);
        }
    }

    // =========================================================================
    // PROCEDURAL SOFT VFX TEXTURE GENERATORS (Executed ONCE on first draw)
    // =========================================================================

    private static void EnsureVfxTextures()
    {
        if (_vfxReady && _texGlow != null) return;
        _vfxReady = true;

        _texGlow = BuildGlowTexture(64);
        _texRibbon = BuildRibbonTexture(128, 32);
        _texWindWave = BuildWindWaveTexture(128, 32);
        _texStar = BuildStarTexture(64);
        _texLightning = BuildLightningTexture(128, 32);
        _texFormationOuter = BuildFormationOuterTexture(256);
        _texFormationInner = BuildFormationInnerTexture(256);
        _texSpiritBlade = BuildSpiritBladeTexture(160, 48);
    }

    private static Texture2D CreateTex(int w, int h, Color32[] pixels)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.hideFlags = HideFlags.HideAndDontSave;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.SetPixels32(pixels);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BuildGlowTexture(int size)
    {
        Color32[] px = new Color32[size * size];
        float inv = 2f / (size - 1);
        float[] barR = { 0.65f, 0.705f, 0.76f };
        for (int y = 0; y < size; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < size; x++)
            {
                float nx = x * inv - 1f;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float a = 0f;
                if (d < 1f)
                {
                    float u = 1f - d;
                    a = Mathf.Clamp01(Mathf.Pow(u, 2.2f) * 0.72f + Mathf.Pow(u, 6.0f) * 0.65f);
                }
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(size, size, px);
    }

    private static Texture2D BuildRibbonTexture(int w, int h)
    {
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            float v = (y / (float)(h - 1)) * 2f - 1f; // -1..1
            float av = Mathf.Abs(v);
            float cross = Mathf.Pow(Mathf.Max(0f, 1f - av), 1.65f) * 0.65f
                        + Mathf.Pow(Mathf.Max(0f, 1f - av), 5.0f) * 0.65f;
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1); // 0 = head, 1 = tail
                float headFade = Mathf.SmoothStep(0f, 0.08f, u);
                float tailFade = Mathf.Pow(Mathf.Max(0f, 1f - u), 0.75f);
                float ripple = 0.88f + 0.12f * Mathf.Sin(u * 20f + v * 3.5f);
                float a = Mathf.Clamp01(cross * headFade * tailFade * ripple);
                px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(w, h, px);
    }

    private static Texture2D BuildWindWaveTexture(int w, int h)
    {
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            float v = (y / (float)(h - 1)) * 2f - 1f;
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float center = 0.34f * Mathf.Sin(u * Mathf.PI * 2.0f);
                float dist = Mathf.Abs(v - center);
                float thickness = 0.16f + 0.14f * Mathf.Sin(u * Mathf.PI);
                float band = Mathf.Exp(-(dist * dist) / (thickness * thickness));
                float ends = Mathf.Sin(u * Mathf.PI);
                float a = Mathf.Clamp01(band * Mathf.Pow(ends, 0.8f));
                px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(w, h, px);
    }

    private static Texture2D BuildStarTexture(int size)
    {
        Color32[] px = new Color32[size * size];
        float inv = 2f / (size - 1);
        float[] barR = { 0.65f, 0.705f, 0.76f };
        for (int y = 0; y < size; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < size; x++)
            {
                float nx = x * inv - 1f;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float hSpike = Mathf.Exp(-Mathf.Abs(ny) * 16f) * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Abs(nx)), 1.5f);
                float vSpike = Mathf.Exp(-Mathf.Abs(nx) * 16f) * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Abs(ny)), 1.5f);
                float dx = (nx + ny) * 0.7071f;
                float dy = (nx - ny) * 0.7071f;
                float diag = 0.25f * (Mathf.Exp(-Mathf.Abs(dy) * 20f) * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Abs(dx) * 1.4f), 1.8f)
                                    + Mathf.Exp(-Mathf.Abs(dx) * 20f) * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Abs(dy) * 1.4f), 1.8f));
                float core = Mathf.Pow(Mathf.Max(0f, 1f - d * 1.65f), 2.8f);
                float halo = Mathf.Pow(Mathf.Max(0f, 1f - d), 3.0f) * 0.30f;
                float a = Mathf.Clamp01(hSpike + vSpike + diag + core + halo);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(size, size, px);
    }

    private static Texture2D BuildLightningTexture(int w, int h)
    {
        Color32[] px = new Color32[w * h];
        // Deterministic jagged bolt waypoints across u = 0..1
        float[] nodes = { 0.0f, 0.32f, -0.26f, 0.44f, -0.35f, 0.22f, -0.18f, 0.28f, 0.0f };
        int segs = nodes.Length - 1;
        for (int x = 0; x < w; x++)
        {
            float u = x / (float)(w - 1);
            float f = u * segs;
            int idx = Mathf.Min(segs - 1, (int)f);
            float frac = f - idx;
            float center = Mathf.Lerp(nodes[idx], nodes[idx + 1], frac);
            float ends = Mathf.Sin(u * Mathf.PI);

            for (int y = 0; y < h; y++)
            {
                float v = (y / (float)(h - 1)) * 2f - 1f;
                float d = Mathf.Abs(v - center);
                float core = Mathf.Exp(-(d * d) / (0.06f * 0.06f));
                float glow = Mathf.Exp(-(d * d) / (0.24f * 0.24f)) * 0.45f;
                float a = Mathf.Clamp01((core + glow) * Mathf.Pow(ends, 0.55f));
                px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(w, h, px);
    }

    private static Texture2D BuildFormationOuterTexture(int size)
    {
        Color32[] px = new Color32[size * size];
        float inv = 2f / (size - 1);
        float[] barR = { 0.65f, 0.705f, 0.76f };
        for (int y = 0; y < size; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < size; x++)
            {
                float nx = x * inv - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                if (r > 1.0f) continue;

                float ang = Mathf.Atan2(ny, nx);
                if (ang < 0f) ang += Mathf.PI * 2f;

                float val = 0f;

                // 1. Double concentric outer rings + soft halo
                val += RingStroke(r, 0.90f, 0.017f) * 1.00f;
                val += RingStroke(r, 0.835f, 0.011f) * 0.80f;
                val += RingStroke(r, 0.57f, 0.013f) * 0.85f;
                val += RingStroke(r, 0.87f, 0.065f) * 0.24f;

                // 2. Inscribed Octagram (two rotated squares inside r = 0.825)
                float s = 0.583f; // 0.825 / sqrt(2)
                float dSq1 = Mathf.Abs(Mathf.Max(Mathf.Abs(nx), Mathf.Abs(ny)) - s);
                float rx = (nx + ny) * 0.7071068f;
                float ry = (nx - ny) * 0.7071068f;
                float dSq2 = Mathf.Abs(Mathf.Max(Mathf.Abs(rx), Mathf.Abs(ry)) - s);
                if (r <= 0.84f)
                {
                    val += Mathf.Exp(-(dSq1 * dSq1) / (0.012f * 0.012f)) * 0.72f;
                    val += Mathf.Exp(-(dSq2 * dSq2) / (0.012f * 0.012f)) * 0.72f;
                }

                // 3. 8 Bagua trigrams placed cleanly around the band r in [0.62..0.79]
                float sectorStep = Mathf.PI * 0.25f; // 45 deg
                int sector = (int)((ang + sectorStep * 0.5f) / sectorStep) & 7;
                float sectorCenter = sector * sectorStep;
                float dAng = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, sectorCenter * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                if (dAng < 0.22f && r >= 0.61f && r <= 0.79f)
                {
                    for (int b = 0; b < 3; b++)
                    {
                        bool broken = ((sector >> b) & 1) == 1;
                        if (broken && dAng < 0.042f) continue;
                        val += RingStroke(r, barR[b], 0.011f) * 0.88f;
                    }
                }

                // 4. 8 sharp outer sword-tip pointers at every 45 deg (r in [0.89..0.99])
                if (r >= 0.88f && r <= 0.99f)
                {
                    float tipHalfAng = (1f - (r - 0.88f) / 0.11f) * 0.055f;
                    if (dAng < tipHalfAng)
                    {
                        val += 0.95f * (1f - dAng / Mathf.Max(0.001f, tipHalfAng));
                    }
                }

                // 5. Soft warm interior ambient wash
                val += Mathf.Pow(Mathf.Max(0f, 1f - r), 1.4f) * 0.14f;

                float a = Mathf.Clamp01(val);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(size, size, px);
    }

    private static Texture2D BuildFormationInnerTexture(int size)
    {
        Color32[] px = new Color32[size * size];
        float inv = 2f / (size - 1);
        float[] barR = { 0.65f, 0.705f, 0.76f };
        for (int y = 0; y < size; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < size; x++)
            {
                float nx = x * inv - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                if (r > 1.0f) continue;

                float ang = Mathf.Atan2(ny, nx);
                if (ang < 0f) ang += Mathf.PI * 2f;

                float val = 0f;

                // 1. Dashed outer celestial ring at r = 0.88
                float dashWave = Mathf.Sin(ang * 24f);
                if (dashWave > -0.1f)
                {
                    val += RingStroke(r, 0.88f, 0.016f) * 0.92f;
                }

                // 2. Inner crisp ring + glowing core ring
                val += RingStroke(r, 0.76f, 0.013f) * 0.78f;
                val += RingStroke(r, 0.38f, 0.015f) * 0.85f;
                val += Mathf.Pow(Mathf.Max(0f, 1f - r * 2.4f), 2.5f) * 0.45f;

                // 3. Inscribed 6-pointed star (Hexagram — 2 equilateral triangles)
                if (r <= 0.78f)
                {
                    float dTri1 = DistEquilateralTriangle(nx, ny, 0.74f, 0f);
                    float dTri2 = DistEquilateralTriangle(nx, ny, 0.74f, Mathf.PI);
                    val += Mathf.Exp(-(dTri1 * dTri1) / (0.013f * 0.013f)) * 0.85f;
                    val += Mathf.Exp(-(dTri2 * dTri2) / (0.013f * 0.013f)) * 0.85f;
                }

                // 4. 12 radiant star nodes around r = 0.93
                float nodeStep = Mathf.PI / 6f;
                int nodeIdx = Mathf.RoundToInt(ang / nodeStep) % 12;
                float nodeAng = nodeIdx * nodeStep;
                float ndx = nx - Mathf.Cos(nodeAng) * 0.93f;
                float ndy = ny - Mathf.Sin(nodeAng) * 0.93f;
                float nd = Mathf.Sqrt(ndx * ndx + ndy * ndy);
                val += Mathf.Exp(-(nd * nd) / (0.025f * 0.025f)) * 0.95f;

                float a = Mathf.Clamp01(val);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(size, size, px);
    }

    private static Texture2D BuildSpiritBladeTexture(int w, int h)
    {
        // Sleek needle-pointed radiant xianxia spirit sword pointing RIGHT (u: 0 = pommel, 1 = razor tip)
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            float v = (y / (float)(h - 1)) * 2f - 1f; // -1..1
            float av = Mathf.Abs(v);
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float val = 0f;

                // 1. Graceful tapering xianxia sword blade (u in [0.22..0.985])
                if (u >= 0.21f && u <= 0.985f)
                {
                    float halfH;
                    if (u < 0.62f)
                    {
                        float t = (u - 0.21f) / 0.41f;
                        halfH = Mathf.Lerp(0.21f, 0.165f, t);
                    }
                    else
                    {
                        float t = (u - 0.62f) / 0.365f;
                        halfH = 0.165f * Mathf.Pow(1f - t, 1.35f);
                    }
                    if (halfH > 0.002f)
                    {
                        float body = Mathf.Clamp01((halfH - av) / 0.042f);
                        float spine = Mathf.Exp(-(av * av) / (0.045f * 0.045f)) * Mathf.SmoothStep(0.99f, 0.72f, u);
                        float halo = Mathf.Exp(-Mathf.Pow(Mathf.Max(0f, av - halfH), 2f) / (0.12f * 0.12f)) * 0.36f * Mathf.SmoothStep(0.99f, 0.78f, u);
                        val = Mathf.Max(val, body * 0.76f + spine * 0.60f + halo);
                    }
                }

                // 2. Swept crescent phoenix-wing crossguard (u in [0.16..0.33])
                if (u >= 0.15f && u <= 0.34f && av <= 0.78f)
                {
                    // Crescent sweeps forward as |v| increases
                    float targetU = 0.215f + 0.085f * av * av;
                    float thickness = Mathf.Lerp(0.032f, 0.011f, av / 0.78f);
                    float dGuard = Mathf.Abs(u - targetU);
                    float gMask = Mathf.Exp(-(dGuard * dGuard) / (thickness * thickness));
                    float tipFade = Mathf.Clamp01((0.78f - av) / 0.12f);
                    val = Mathf.Max(val, gMask * tipFade * 0.95f);
                }

                // 3. Slender hilt & luminous pommel gem (u in [0.05..0.22])
                if (u >= 0.08f && u <= 0.22f)
                {
                    float hilt = Mathf.Clamp01((0.075f - av) / 0.03f) * 0.74f;
                    val = Mathf.Max(val, hilt);
                }
                float pdx = (u - 0.065f) * 3.6f;
                float pd = Mathf.Sqrt(pdx * pdx + v * v);
                val = Mathf.Max(val, Mathf.Exp(-(pd * pd) / (0.14f * 0.14f)) * 0.92f);

                // Subtle razor tip star glint
                float tdx = (u - 0.95f) * 4.2f;
                float td = Mathf.Sqrt(tdx * tdx + v * v);
                val += Mathf.Exp(-(td * td) / (0.16f * 0.16f)) * 0.32f;

                float a = Mathf.Clamp01(val);
                px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        return CreateTex(w, h, px);
    }

    private static float RingStroke(float r, float targetR, float halfWidth)
    {
        float d = Mathf.Abs(r - targetR);
        return Mathf.Exp(-(d * d) / (halfWidth * halfWidth));
    }

    private static float DistEquilateralTriangle(float x, float y, float radius, float rotRad)
    {
        float c = Mathf.Cos(rotRad);
        float s = Mathf.Sin(rotRad);
        float rx = x * c - y * s;
        float ry = x * s + y * c;

        // 3 half-plane distances of equilateral triangle inscribed in circle of radius R
        // Vertices at angles 90, 210, 330 deg -> edge apothem = R * 0.5
        float apothem = radius * 0.5f;
        float d1 = -ry - apothem;
        float d2 = (rx * 0.8660254f + ry * 0.5f) - apothem;
        float d3 = (-rx * 0.8660254f + ry * 0.5f) - apothem;
        float maxD = Mathf.Max(d1, Mathf.Max(d2, d3));
        return Mathf.Abs(maxD);
    }

    private static Color WithAlpha(Color c, float a)
    {
        return new Color(c.r, c.g, c.b, Mathf.Clamp01(a));
    }

    private static float Hash01(int n)
    {
        unchecked
        {
            uint x = (uint)n;
            x ^= x >> 16;
            x *= 0x7feb352du;
            x ^= x >> 15;
            x *= 0x846ca68bu;
            x ^= x >> 16;
            return (x & 0xFFFFu) / 65535f;
        }
    }
}
