using System;
using UnityEngine;

/// <summary>
/// Renders and synchronizes Equipment 3 #1: Phi Kiếm (Ngự Kiếm Phi Hành) across 17 forms (+0..+16).
/// - Grounded: sword hovers diagonally behind character's back (-35 deg).
/// - Flying: sword positions under feet tilted by flight direction (+25 up, +18 diag, 0 horizontal),
///   with sword-qi trail and rotating celestial rune ring at higher realms (+12..+16).
/// </summary>
public static class FlySwordVisuals
{
    public const int FIRST_SWORD_ID = 1489;
    public const int LAST_SWORD_ID = 1505;
    public const int FORM_COUNT = 17;

    private static readonly Texture2D[] _swordTextures = new Texture2D[FORM_COUNT];
    private static readonly bool[] _swordLoadAttempted = new bool[FORM_COUNT];

    private static readonly Color[] _trailColors = new Color[FORM_COUNT]
    {
        new Color(0.85f, 0.90f, 0.95f, 0.65f), // +0 Phi Kiếm
        new Color(0.45f, 0.95f, 0.80f, 0.72f), // +1 Thanh Phong
        new Color(0.75f, 0.92f, 1.00f, 0.75f), // +2 Hàn Quang
        new Color(0.32f, 0.92f, 0.58f, 0.78f), // +3 Thanh Long
        new Color(1.00f, 0.42f, 0.14f, 0.82f), // +4 Liệt Hỏa
        new Color(0.35f, 0.82f, 1.00f, 0.82f), // +5 Huyền Băng
        new Color(0.68f, 0.36f, 1.00f, 0.84f), // +6 Cuồng Phong Lôi
        new Color(0.95f, 0.65f, 0.30f, 0.85f), // +7 Tam Hệ
        new Color(1.00f, 0.82f, 0.22f, 0.86f), // +8 Kim Long
        new Color(0.94f, 0.14f, 0.24f, 0.86f), // +9 Huyết Sát
        new Color(0.55f, 0.65f, 1.00f, 0.88f), // +10 Tinh Hà
        new Color(0.42f, 0.88f, 1.00f, 0.88f), // +11 Song Kiếm
        new Color(1.00f, 0.94f, 0.62f, 0.90f), // +12 Cửu Thiên
        new Color(0.40f, 0.98f, 0.80f, 0.90f), // +13 Tam Tài
        new Color(0.48f, 0.98f, 0.48f, 0.92f), // +14 Tru Tiên
        new Color(0.62f, 0.82f, 1.00f, 0.94f), // +15 Thất Tinh
        new Color(1.00f, 0.86f, 0.28f, 0.96f), // +16 Vạn Kiếm Quy Tông
    };

    public static bool IsFlySwordItemId(int id)
    {
        return id >= FIRST_SWORD_ID && id <= LAST_SWORD_ID;
    }

    public static int TierForItemId(int id)
    {
        return IsFlySwordItemId(id) ? (id - FIRST_SWORD_ID) : -1;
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
            }
        }
        return _swordTextures[tier];
    }

    public static Color GetTrailColor(int tier)
    {
        if (tier < 0) tier = 0;
        if (tier >= FORM_COUNT) tier = FORM_COUNT - 1;
        return _trailColors[tier];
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

    public static void PaintOnBack(mGraphics g, Char c)
    {
        if (c == null || c.isSwordFlying) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;
        Texture2D tex = GetSwordTexture(tier);
        if (tex == null) return;

        float bob = Mathf.Sin(Time.realtimeSinceStartup * 3.4f + (c.charID & 7)) * 2.2f;
        float w = (tier >= 14) ? 54f : ((tier >= 8) ? 48f : 44f);
        float h = w * 0.40f;
        float bx = c.cx - c.cdir * 7f;
        float by = c.cy - 22f + bob;
        float angle = (c.cdir == 1) ? -35f : 35f;
        bool flipX = (c.cdir != 1);

        g.drawTextureRotated(tex, bx, by, w, h, angle, flipX, new Color(1f, 1f, 1f, 0.92f));
    }

    public static void PaintUnderFeet(mGraphics g, Char c)
    {
        if (c == null || !c.isSwordFlying) return;
        int tier = c.getEffectiveFlySwordDisplayTier();
        if (tier < 0) return;
        Texture2D tex = GetSwordTexture(tier);
        if (tex == null) return;

        // 1. Draw glowing sword-qi trail behind player
        Color tc = GetTrailColor(tier);
        int trailCount = c.flyTrailCount;
        for (int i = 0; i < trailCount; i++)
        {
            float frac = 1f - ((float)i / (float)(trailCount + 1));
            float alpha = tc.a * frac * 0.55f;
            if (alpha <= 0.03f) continue;
            float tw = (12f + tier * 0.7f) * frac;
            float th = (3.5f + tier * 0.25f) * frac;
            g.drawTextureTinted(Texture2D.whiteTexture, c.flyTrailX[i] - tw * 0.5f, c.flyTrailY[i] - th * 0.5f, tw, th,
                new Color(tc.r, tc.g, tc.b, alpha));
        }

        float hoverBob = (c.cvx == 0 && c.cvy == 0)
            ? Mathf.Sin(Time.realtimeSinceStartup * 5.2f) * 2.0f
            : 0f;

        // 2. Rotating formation ring under feet for Tiên Kiếm / Thần Kiếm (+12..+16)
        if (tier >= 12)
        {
            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.realtimeSinceStartup * 6f);
            float rw = (tier >= 16) ? 58f : ((tier >= 14) ? 50f : 44f);
            float rh = (tier >= 16) ? 10f : 7f;
            Color ringCol = new Color(tc.r, tc.g, tc.b, 0.42f * pulse);
            g.drawTextureTinted(Texture2D.whiteTexture, c.cx - rw * 0.5f, c.cy + 1f + hoverBob, rw, rh, ringCol);
        }

        // 3. Main flying sword sprite directly beneath character's feet
        float sw = (tier >= 16) ? 74f : ((tier >= 14) ? 68f : ((tier >= 11) ? 62f : (52f + tier * 0.8f)));
        float sh = sw * 0.40f;
        bool flipX = (c.cdir != 1);
        // Pitch angle: +25 up, +18 diag, 0 horizontal; sign flips with facing direction
        float signedPitch = (c.cdir == 1) ? -c.flySwordDirAngle : c.flySwordDirAngle;

        g.drawTextureRotated(tex, c.cx, c.cy + 2f + hoverBob, sw, sh, signedPitch, flipX, Color.white);
    }
}
