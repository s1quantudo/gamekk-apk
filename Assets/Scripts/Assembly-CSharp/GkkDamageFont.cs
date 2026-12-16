using UnityEngine;

public static class GkkDamageFont
{
    private const float ATLAS_W = 1024f;
    private const float ATLAS_H = 656f;

    private static readonly float[] CAP_H = { 40.55f, 40.55f, 40.55f, 40.41f, 40.41f, 40.41f, 40.41f, 40.41f };
    private static readonly float[] TARGET_CAP_H = { 13.5f, 16.5f, 12.5f, 14.0f, 17.0f, 13.0f, 15.5f, 12.5f };

    private static readonly int[] SWOOSH_PVP = { 4, 552, 420, 84 };
    private static readonly int[] SWOOSH_SELF = { 432, 552, 420, 84 };

    // [style * 15 + glyphIdx] => { px, py, pw, ph, ox, oy, adv }
    private static readonly float[,] GLYPHS = new float[120, 7] {
        { 4, 4, 43, 53, -2.00f, -46.00f, 32.05f }, // st=0 g=0
        { 51, 4, 32, 54, 4.00f, -47.00f, 32.05f }, // st=0 g=1
        { 87, 4, 44, 53, -4.00f, -46.00f, 32.05f }, // st=0 g=2
        { 135, 4, 42, 53, -3.00f, -46.00f, 32.05f }, // st=0 g=3
        { 181, 4, 44, 53, -4.00f, -46.00f, 32.05f }, // st=0 g=4
        { 229, 4, 42, 53, -2.00f, -46.00f, 32.05f }, // st=0 g=5
        { 275, 4, 41, 53, -1.00f, -46.00f, 32.05f }, // st=0 g=6
        { 320, 4, 42, 53, 1.00f, -46.00f, 32.05f }, // st=0 g=7
        { 366, 4, 43, 53, -3.00f, -46.00f, 32.05f }, // st=0 g=8
        { 413, 4, 42, 53, -2.00f, -46.00f, 32.05f }, // st=0 g=9
        { 459, 4, 29, 19, -1.00f, -24.00f, 24.64f }, // st=0 g=-
        { 492, 4, 41, 40, 2.00f, -36.00f, 31.36f }, // st=0 g=+
        { 537, 4, 23, 22, -3.00f, -15.00f, 15.68f }, // st=0 g=.
        { 564, 4, 28, 53, -2.00f, -46.00f, 21.28f }, // st=0 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=0 g=NE
        { 4, 62, 49, 59, -5.00f, -49.00f, 32.05f }, // st=1 g=0
        { 57, 62, 39, 60, 0.00f, -50.00f, 32.05f }, // st=1 g=1
        { 100, 62, 50, 59, -7.00f, -49.00f, 32.05f }, // st=1 g=2
        { 154, 62, 48, 59, -6.00f, -49.00f, 32.05f }, // st=1 g=3
        { 206, 62, 50, 59, -7.00f, -49.00f, 32.05f }, // st=1 g=4
        { 260, 62, 48, 59, -5.00f, -49.00f, 32.05f }, // st=1 g=5
        { 312, 62, 49, 59, -5.00f, -49.00f, 32.05f }, // st=1 g=6
        { 365, 62, 48, 59, -2.00f, -49.00f, 32.05f }, // st=1 g=7
        { 417, 62, 50, 59, -6.00f, -49.00f, 32.05f }, // st=1 g=8
        { 471, 62, 49, 59, -5.00f, -49.00f, 32.05f }, // st=1 g=9
        { 524, 62, 36, 26, -4.00f, -28.00f, 24.64f }, // st=1 g=-
        { 564, 62, 47, 46, -1.00f, -39.00f, 31.36f }, // st=1 g=+
        { 615, 62, 30, 28, -7.00f, -18.00f, 15.68f }, // st=1 g=.
        { 649, 62, 34, 59, -5.00f, -49.00f, 21.28f }, // st=1 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=1 g=NE
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=0
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=1
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=2
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=3
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=4
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=5
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=6
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=7
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=8
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=9
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=-
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=+
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=.
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=2 g=!
        { 4, 126, 87, 65, -2.00f, -58.00f, 73.71f }, // st=2 g=NE
        { 4, 195, 62, 58, -8.00f, -47.00f, 37.98f }, // st=3 g=0
        { 70, 195, 55, 59, -6.00f, -48.00f, 37.98f }, // st=3 g=1
        { 129, 195, 59, 60, -9.00f, -47.00f, 37.98f }, // st=3 g=2
        { 192, 195, 57, 56, -6.00f, -46.00f, 37.98f }, // st=3 g=3
        { 253, 195, 58, 60, -5.00f, -49.00f, 37.98f }, // st=3 g=4
        { 315, 195, 66, 57, -6.00f, -47.00f, 40.47f }, // st=3 g=5
        { 385, 195, 54, 57, -4.00f, -47.00f, 37.98f }, // st=3 g=6
        { 443, 195, 53, 56, 1.00f, -46.00f, 37.98f }, // st=3 g=7
        { 500, 195, 52, 56, -2.00f, -46.00f, 37.98f }, // st=3 g=8
        { 556, 195, 51, 57, 1.00f, -47.00f, 37.98f }, // st=3 g=9
        { 611, 195, 45, 26, -1.00f, -29.00f, 24.96f }, // st=3 g=-
        { 660, 195, 48, 47, -5.00f, -39.00f, 30.16f }, // st=3 g=+
        { 712, 195, 29, 28, -7.00f, -19.00f, 14.56f }, // st=3 g=.
        { 745, 195, 40, 60, -6.00f, -50.00f, 20.80f }, // st=3 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=3 g=NE
        { 4, 259, 70, 64, -12.00f, -50.00f, 37.98f }, // st=4 g=0
        { 78, 259, 62, 65, -9.00f, -51.00f, 37.98f }, // st=4 g=1
        { 144, 259, 66, 67, -12.00f, -51.00f, 37.98f }, // st=4 g=2
        { 214, 259, 63, 64, -9.00f, -50.00f, 37.98f }, // st=4 g=3
        { 281, 259, 65, 68, -9.00f, -53.00f, 37.98f }, // st=4 g=4
        { 350, 259, 72, 65, -9.00f, -51.00f, 40.47f }, // st=4 g=5
        { 426, 259, 62, 63, -8.00f, -50.00f, 37.98f }, // st=4 g=6
        { 492, 259, 60, 64, -2.00f, -50.00f, 37.98f }, // st=4 g=7
        { 556, 259, 60, 64, -6.00f, -50.00f, 37.98f }, // st=4 g=8
        { 620, 259, 58, 63, -3.00f, -50.00f, 37.98f }, // st=4 g=9
        { 682, 259, 52, 33, -5.00f, -33.00f, 24.96f }, // st=4 g=-
        { 738, 259, 54, 54, -8.00f, -43.00f, 30.16f }, // st=4 g=+
        { 796, 259, 36, 35, -10.00f, -22.00f, 14.56f }, // st=4 g=.
        { 836, 259, 47, 67, -10.00f, -54.00f, 20.80f }, // st=4 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=4 g=NE
        { 4, 331, 62, 58, -8.00f, -47.00f, 37.98f }, // st=5 g=0
        { 70, 331, 55, 59, -6.00f, -48.00f, 37.98f }, // st=5 g=1
        { 129, 331, 59, 60, -9.00f, -47.00f, 37.98f }, // st=5 g=2
        { 192, 331, 57, 56, -6.00f, -46.00f, 37.98f }, // st=5 g=3
        { 253, 331, 58, 60, -5.00f, -49.00f, 37.98f }, // st=5 g=4
        { 315, 331, 66, 57, -6.00f, -47.00f, 40.47f }, // st=5 g=5
        { 385, 331, 54, 57, -4.00f, -47.00f, 37.98f }, // st=5 g=6
        { 443, 331, 53, 56, 1.00f, -46.00f, 37.98f }, // st=5 g=7
        { 500, 331, 52, 56, -2.00f, -46.00f, 37.98f }, // st=5 g=8
        { 556, 331, 51, 57, 1.00f, -47.00f, 37.98f }, // st=5 g=9
        { 611, 331, 45, 26, -1.00f, -29.00f, 24.96f }, // st=5 g=-
        { 660, 331, 48, 47, -5.00f, -39.00f, 30.16f }, // st=5 g=+
        { 712, 331, 29, 28, -7.00f, -19.00f, 14.56f }, // st=5 g=.
        { 745, 331, 40, 60, -6.00f, -50.00f, 20.80f }, // st=5 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=5 g=NE
        { 4, 395, 70, 64, -12.00f, -50.00f, 37.98f }, // st=6 g=0
        { 78, 395, 62, 65, -9.00f, -51.00f, 37.98f }, // st=6 g=1
        { 144, 395, 66, 67, -12.00f, -51.00f, 37.98f }, // st=6 g=2
        { 214, 395, 63, 64, -9.00f, -50.00f, 37.98f }, // st=6 g=3
        { 281, 395, 65, 68, -9.00f, -53.00f, 37.98f }, // st=6 g=4
        { 350, 395, 72, 65, -9.00f, -51.00f, 40.47f }, // st=6 g=5
        { 426, 395, 62, 63, -8.00f, -50.00f, 37.98f }, // st=6 g=6
        { 492, 395, 60, 64, -2.00f, -50.00f, 37.98f }, // st=6 g=7
        { 556, 395, 60, 64, -6.00f, -50.00f, 37.98f }, // st=6 g=8
        { 620, 395, 58, 63, -3.00f, -50.00f, 37.98f }, // st=6 g=9
        { 682, 395, 52, 33, -5.00f, -33.00f, 24.96f }, // st=6 g=-
        { 738, 395, 54, 54, -8.00f, -43.00f, 30.16f }, // st=6 g=+
        { 796, 395, 36, 35, -10.00f, -22.00f, 14.56f }, // st=6 g=.
        { 836, 395, 47, 67, -10.00f, -54.00f, 20.80f }, // st=6 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=6 g=NE
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=0
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=1
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=2
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=3
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=4
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=5
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=6
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=7
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=8
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=9
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=-
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=+
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=.
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=7 g=!
        { 4, 467, 110, 79, -5.00f, -67.00f, 92.75f }, // st=7 g=NE
    };

    private static Texture2D _atlas;
    private static bool _loadAttempted;
    private static readonly char[] _buf = new char[32];
    private static Rect _drawRect;
    private static Rect _uvRect;

    private static Texture2D GetAtlas()
    {
        if (_atlas != null) return _atlas;
        if (_loadAttempted) return null;
        _loadAttempted = true;
        _atlas = Resources.Load<Texture2D>("gkk_dmg_atlas");
        if (_atlas != null)
        {
            _atlas.filterMode = FilterMode.Bilinear;
            _atlas.wrapMode = TextureWrapMode.Clamp;
        }
        return _atlas;
    }

    private static int ResolveStyle(int colorCode, out bool isCrit, out bool isMiss)
    {
        isCrit = false;
        isMiss = false;
        switch (colorCode)
        {
            case 5: // mFont.ORANGE -> Mob normal
                return 0;
            case 3: // mFont.FATAL -> Mob crit
                isCrit = true;
                return 1;
            case 4: // mFont.MISS -> Mob miss
                isMiss = true;
                return 2;
            case 9: // mFont.PVP_NORMAL -> PvP other player normal
                return 3;
            case 10: // mFont.PVP_FATAL -> PvP other player crit
                isCrit = true;
                return 4;
            case 0: // mFont.RED -> Self incoming normal
                return 5;
            case 8: // mFont.FATAL_ME -> Self incoming crit
                isCrit = true;
                return 6;
            case 7: // mFont.MISS_ME -> Self miss
            case 11: // mFont.PVP_MISS -> Other player miss
                isMiss = true;
                return 7;
            default:
                return -1;
        }
    }

    private static int MapChar(char c)
    {
        if (c >= '0' && c <= '9') return c - '0';
        if (c == '-') return 10;
        if (c == '+') return 11;
        if (c == '.') return 12;
        if (c == '!') return 13;
        return -1;
    }

    private static int FormatIntoBuffer(string src, bool appendBang)
    {
        if (string.IsNullOrEmpty(src)) return 0;
        int len = src.Length;
        int start = 0;
        int outLen = 0;

        char first = src[0];
        if (first == '-' || first == '+')
        {
            _buf[outLen++] = first;
            start = 1;
        }

        // Check if remaining characters are pure digits (for clean thousand-separator dots)
        bool allDigits = (start < len);
        for (int i = start; i < len; i++)
        {
            char c = src[i];
            if (c < '0' || c > '9')
            {
                allDigits = false;
                break;
            }
        }

        if (allDigits)
        {
            int digits = len - start;
            for (int i = 0; i < digits; i++)
            {
                if (i > 0 && (digits - i) % 3 == 0)
                {
                    if (outLen < _buf.Length - 2) _buf[outLen++] = '.';
                }
                if (outLen < _buf.Length - 2) _buf[outLen++] = src[start + i];
            }
        }
        else
        {
            for (int i = start; i < len; i++)
            {
                char c = src[i];
                if (c == ',' || c == ' ') continue;
                if (MapChar(c) < 0) return -1;
                if (outLen < _buf.Length - 2) _buf[outLen++] = c;
            }
        }

        if (appendBang && outLen > 0 && _buf[outLen - 1] != '!' && outLen < _buf.Length)
        {
            _buf[outLen++] = '!';
        }
        return outLen;
    }

    public static bool Paint(
        int zoomLevel, bool isTranslate, int translateX, int translateY,
        bool isClip, int clipX, int clipY, int clipW, int clipH, int clipTX, int clipTY,
        string text, int x, int y, int colorCode, int flyState)
    {
        bool isCrit;
        bool isMiss;
        int style = ResolveStyle(colorCode, out isCrit, out isMiss);
        if (style < 0) return false;

        Texture2D tex = GetAtlas();
        if (tex == null) return false;

        if (Event.current == null || Event.current.type != EventType.Repaint)
        {
            return true;
        }

        // Pop-in bounce scale on spawn + smooth fade-out near end of life
        float popScale = 1.0f;
        if (flyState <= 0) popScale = isCrit ? 1.32f : 1.24f;
        else if (flyState <= 2) popScale = isCrit ? 1.17f : 1.13f;
        else if (flyState <= 4) popScale = isCrit ? 1.07f : 1.05f;

        float alpha = 1.0f;
        if (flyState > 28)
        {
            alpha = 1.0f - ((flyState - 28f) / 14f) * 0.85f;
            if (alpha < 0.15f) alpha = 0.15f;
        }

        float targetCapH = TARGET_CAP_H[style] * popScale;
        float scale = targetCapH / CAP_H[style];
        Color tint = new Color(1f, 1f, 1f, alpha);

        if (isMiss)
        {
            int row = style * 15 + 14;
            float px = GLYPHS[row, 0];
            float py = GLYPHS[row, 1];
            float pw = GLYPHS[row, 2];
            float ph = GLYPHS[row, 3];
            float dw = pw * scale;
            float dh = ph * scale;
            DrawRegion(tex, zoomLevel, isTranslate, translateX, translateY,
                isClip, clipX, clipY, clipW, clipH, clipTX, clipTY,
                x - dw * 0.5f, y - dh * 0.5f, dw, dh, px, py, pw, ph, tint);
            return true;
        }

        int bufLen = FormatIntoBuffer(text, isCrit);
        if (bufLen <= 0) return false;

        float totalAdv = 0f;
        for (int i = 0; i < bufLen; i++)
        {
            int gi = MapChar(_buf[i]);
            if (gi >= 0)
            {
                totalAdv += GLYPHS[style * 15 + gi, 6] * scale;
            }
        }

        // Sword-slash swoosh behind PvP Crit & Self Crit
        if (style == 4 || style == 6)
        {
            int[] sw = (style == 4) ? SWOOSH_PVP : SWOOSH_SELF;
            float swW = totalAdv * 1.24f;
            float swH = targetCapH * 1.45f;
            DrawRegion(tex, zoomLevel, isTranslate, translateX, translateY,
                isClip, clipX, clipY, clipW, clipH, clipTX, clipTY,
                x - swW * 0.5f, y - swH * 0.5f, swW, swH,
                sw[0], sw[1], sw[2], sw[3], tint);
        }

        float penX = x - totalAdv * 0.5f;
        float baselineY = y + targetCapH * 0.45f;
        for (int i = 0; i < bufLen; i++)
        {
            int gi = MapChar(_buf[i]);
            if (gi < 0) continue;
            int row = style * 15 + gi;
            float px = GLYPHS[row, 0];
            float py = GLYPHS[row, 1];
            float pw = GLYPHS[row, 2];
            float ph = GLYPHS[row, 3];
            float ox = GLYPHS[row, 4];
            float oy = GLYPHS[row, 5];
            float adv = GLYPHS[row, 6];

            if (pw > 0f && ph > 0f)
            {
                DrawRegion(tex, zoomLevel, isTranslate, translateX, translateY,
                    isClip, clipX, clipY, clipW, clipH, clipTX, clipTY,
                    penX + ox * scale, baselineY + oy * scale, pw * scale, ph * scale,
                    px, py, pw, ph, tint);
            }
            penX += adv * scale;
        }
        return true;
    }

    private static void DrawRegion(
        Texture2D tex, int zoomLevel, bool isTranslate, int translateX, int translateY,
        bool isClip, int clipX, int clipY, int clipW, int clipH, int clipTX, int clipTY,
        float x, float y, float w, float h,
        float px, float py, float pw, float ph, Color tint)
    {
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);

        float u0 = px / ATLAS_W;
        float uSpan = pw / ATLAS_W;
        float v0 = 1f - (py + ph) / ATLAS_H;
        float vSpan = ph / ATLAS_H;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            float ix = Mathf.Max(rx, cx);
            float iy = Mathf.Max(ry, cy);
            float ix2 = Mathf.Min(rx + rw, cx + clipW);
            float iy2 = Mathf.Min(ry + rh, cy + clipH);
            if (ix2 <= ix || iy2 <= iy) return;

            float fu0 = (ix - rx) / rw;
            float fu1 = (ix2 - rx) / rw;
            float fvTop0 = (iy - ry) / rh;
            float fvTop1 = (iy2 - ry) / rh;

            float cu0 = u0 + fu0 * uSpan;
            float cuSpan = (fu1 - fu0) * uSpan;
            float cvBottom = v0 + (1f - fvTop1) * vSpan;
            float cvSpan = (fvTop1 - fvTop0) * vSpan;

            _drawRect.Set(ix, iy, ix2 - ix, iy2 - iy);
            _uvRect.Set(cu0, cvBottom, cuSpan, cvSpan);
        }
        else
        {
            _drawRect.Set(rx, ry, rw, rh);
            _uvRect.Set(u0, v0, uSpan, vSpan);
        }

        Color prev = GUI.color;
        GUI.color = tint;
        GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
        GUI.color = prev;
    }
}
