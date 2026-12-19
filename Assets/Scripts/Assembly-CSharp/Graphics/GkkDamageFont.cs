using UnityEngine;

public static class GkkDamageFont
{
    private const float ATLAS_W = 1024f;
    private const float ATLAS_H = 672f;

    private static readonly float[] CAP_H = { 48.80f, 48.80f, 48.80f, 45.94f, 45.94f, 45.94f, 45.94f, 45.94f };
    // Exact 2/3 of previous deployed sizes (13.5/16.5/12.5/14.0/17.0/13.0/15.5/12.5)
    private static readonly float[] TARGET_CAP_H = { 9.0f, 11.0f, 8.3f, 8.8f, 10.8f, 8.3f, 9.8f, 8.2f };

    private static readonly int[] SWOOSH_PVP = { 4, 573, 420, 84 };
    private static readonly int[] SWOOSH_SELF = { 432, 573, 420, 84 };

    // [style * 15 + glyphIdx] => { px, py, pw, ph, ox, oy, adv }
    private static readonly float[,] GLYPHS = new float[120, 7] {
        { 4, 4, 52, 61, 2.00f, -52.00f, 39.92f }, // st=0 g=0
        { 60, 4, 47, 61, -4.00f, -52.00f, 30.35f }, // st=0 g=1
        { 111, 4, 50, 62, -1.00f, -52.00f, 34.94f }, // st=0 g=2
        { 165, 4, 47, 60, -1.00f, -51.00f, 33.94f }, // st=0 g=3
        { 216, 4, 53, 58, 1.00f, -50.00f, 35.24f }, // st=0 g=4
        { 273, 4, 54, 59, -2.00f, -50.00f, 36.00f }, // st=0 g=5
        { 331, 4, 50, 61, 1.00f, -52.00f, 34.94f }, // st=0 g=6
        { 385, 4, 45, 63, 7.00f, -52.00f, 34.94f }, // st=0 g=7
        { 434, 4, 48, 61, 1.00f, -52.00f, 34.94f }, // st=0 g=8
        { 486, 4, 50, 62, 0.00f, -52.00f, 33.94f }, // st=0 g=9
        { 540, 4, 38, 20, 3.00f, -25.00f, 25.37f }, // st=0 g=-
        { 582, 4, 42, 40, 2.00f, -36.00f, 33.18f }, // st=0 g=+
        { 628, 4, 23, 24, -2.00f, -15.00f, 16.59f }, // st=0 g=.
        { 655, 4, 44, 67, -3.00f, -56.00f, 21.47f }, // st=0 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=0 g=NE
        { 4, 75, 58, 67, -1.00f, -55.00f, 39.92f }, // st=1 g=0
        { 66, 75, 53, 67, -7.00f, -55.00f, 30.35f }, // st=1 g=1
        { 123, 75, 56, 68, -4.00f, -55.00f, 34.94f }, // st=1 g=2
        { 183, 75, 53, 66, -4.00f, -54.00f, 33.94f }, // st=1 g=3
        { 240, 75, 59, 66, -2.00f, -54.00f, 35.24f }, // st=1 g=4
        { 303, 75, 60, 66, -5.00f, -54.00f, 36.00f }, // st=1 g=5
        { 367, 75, 57, 67, -3.00f, -55.00f, 34.94f }, // st=1 g=6
        { 428, 75, 52, 69, 4.00f, -55.00f, 34.94f }, // st=1 g=7
        { 484, 75, 55, 68, -3.00f, -56.00f, 34.94f }, // st=1 g=8
        { 543, 75, 57, 68, -3.00f, -55.00f, 33.94f }, // st=1 g=9
        { 604, 75, 44, 26, 0.00f, -28.00f, 25.37f }, // st=1 g=-
        { 652, 75, 49, 46, -1.00f, -39.00f, 33.18f }, // st=1 g=+
        { 705, 75, 29, 30, -5.00f, -18.00f, 16.59f }, // st=1 g=.
        { 738, 75, 50, 73, -6.00f, -59.00f, 21.47f }, // st=1 g=!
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
        { 4, 152, 99, 72, -1.00f, -61.00f, 85.95f }, // st=2 g=NE
        { 4, 228, 52, 58, -4.00f, -48.00f, 39.28f }, // st=3 g=0
        { 60, 228, 36, 57, -4.00f, -47.00f, 22.20f }, // st=3 g=1
        { 100, 228, 54, 59, -6.00f, -48.00f, 38.42f }, // st=3 g=2
        { 158, 228, 52, 57, -5.00f, -48.00f, 36.72f }, // st=3 g=3
        { 214, 228, 52, 56, -6.00f, -47.00f, 36.72f }, // st=3 g=4
        { 270, 228, 54, 60, -6.00f, -49.00f, 36.72f }, // st=3 g=5
        { 328, 228, 49, 61, -4.00f, -50.00f, 36.72f }, // st=3 g=6
        { 381, 228, 50, 58, -3.00f, -47.00f, 34.16f }, // st=3 g=7
        { 435, 228, 56, 59, -5.00f, -48.00f, 40.13f }, // st=3 g=8
        { 495, 228, 49, 61, -4.00f, -49.00f, 36.72f }, // st=3 g=9
        { 548, 228, 33, 24, -3.00f, -31.00f, 28.48f }, // st=3 g=-
        { 585, 228, 32, 34, -3.00f, -36.00f, 33.08f }, // st=3 g=+
        { 621, 228, 26, 22, -5.00f, -15.00f, 17.46f }, // st=3 g=.
        { 651, 228, 31, 56, -4.00f, -49.00f, 22.05f }, // st=3 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=3 g=NE
        { 4, 293, 57, 63, -6.00f, -51.00f, 39.28f }, // st=4 g=0
        { 65, 293, 41, 63, -7.00f, -50.00f, 22.20f }, // st=4 g=1
        { 110, 293, 58, 64, -8.00f, -51.00f, 38.42f }, // st=4 g=2
        { 172, 293, 58, 63, -8.00f, -51.00f, 36.72f }, // st=4 g=3
        { 234, 293, 57, 62, -9.00f, -50.00f, 36.72f }, // st=4 g=4
        { 295, 293, 60, 65, -9.00f, -52.00f, 36.72f }, // st=4 g=5
        { 359, 293, 54, 66, -6.00f, -53.00f, 36.72f }, // st=4 g=6
        { 417, 293, 56, 64, -6.00f, -50.00f, 34.16f }, // st=4 g=7
        { 477, 293, 60, 65, -7.00f, -51.00f, 40.13f }, // st=4 g=8
        { 541, 293, 54, 66, -6.00f, -52.00f, 36.72f }, // st=4 g=9
        { 599, 293, 38, 30, -5.00f, -34.00f, 28.48f }, // st=4 g=-
        { 641, 293, 38, 40, -6.00f, -39.00f, 33.08f }, // st=4 g=+
        { 683, 293, 32, 28, -8.00f, -18.00f, 17.46f }, // st=4 g=.
        { 719, 293, 37, 61, -7.00f, -51.00f, 22.05f }, // st=4 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=4 g=NE
        { 4, 363, 52, 58, -4.00f, -48.00f, 39.28f }, // st=5 g=0
        { 60, 363, 36, 57, -4.00f, -47.00f, 22.20f }, // st=5 g=1
        { 100, 363, 54, 59, -6.00f, -48.00f, 38.42f }, // st=5 g=2
        { 158, 363, 52, 57, -5.00f, -48.00f, 36.72f }, // st=5 g=3
        { 214, 363, 52, 56, -6.00f, -47.00f, 36.72f }, // st=5 g=4
        { 270, 363, 54, 60, -6.00f, -49.00f, 36.72f }, // st=5 g=5
        { 328, 363, 49, 61, -4.00f, -50.00f, 36.72f }, // st=5 g=6
        { 381, 363, 50, 58, -3.00f, -47.00f, 34.16f }, // st=5 g=7
        { 435, 363, 56, 59, -5.00f, -48.00f, 40.13f }, // st=5 g=8
        { 495, 363, 49, 61, -4.00f, -49.00f, 36.72f }, // st=5 g=9
        { 548, 363, 33, 24, -3.00f, -31.00f, 28.48f }, // st=5 g=-
        { 585, 363, 32, 34, -3.00f, -36.00f, 33.08f }, // st=5 g=+
        { 621, 363, 26, 22, -5.00f, -15.00f, 17.46f }, // st=5 g=.
        { 651, 363, 31, 56, -4.00f, -49.00f, 22.05f }, // st=5 g=!
        { 0, 0, 0, 0, 0.00f, 0.00f, 0.00f }, // st=5 g=NE
        { 4, 428, 57, 63, -6.00f, -51.00f, 39.28f }, // st=6 g=0
        { 65, 428, 41, 63, -7.00f, -50.00f, 22.20f }, // st=6 g=1
        { 110, 428, 58, 64, -8.00f, -51.00f, 38.42f }, // st=6 g=2
        { 172, 428, 58, 63, -8.00f, -51.00f, 36.72f }, // st=6 g=3
        { 234, 428, 57, 62, -9.00f, -50.00f, 36.72f }, // st=6 g=4
        { 295, 428, 60, 65, -9.00f, -52.00f, 36.72f }, // st=6 g=5
        { 359, 428, 54, 66, -6.00f, -53.00f, 36.72f }, // st=6 g=6
        { 417, 428, 56, 64, -6.00f, -50.00f, 34.16f }, // st=6 g=7
        { 477, 428, 60, 65, -7.00f, -51.00f, 40.13f }, // st=6 g=8
        { 541, 428, 54, 66, -6.00f, -52.00f, 36.72f }, // st=6 g=9
        { 599, 428, 38, 30, -5.00f, -34.00f, 28.48f }, // st=6 g=-
        { 641, 428, 38, 40, -6.00f, -39.00f, 33.08f }, // st=6 g=+
        { 683, 428, 32, 28, -8.00f, -18.00f, 17.46f }, // st=6 g=.
        { 719, 428, 37, 61, -7.00f, -51.00f, 22.05f }, // st=6 g=!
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
        { 4, 498, 96, 69, -6.00f, -59.00f, 82.31f }, // st=7 g=NE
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

        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushRectUV(
                tex,
                _drawRect.x, _drawRect.y, _drawRect.width, _drawRect.height,
                _uvRect.x, _uvRect.y, _uvRect.x + _uvRect.width, _uvRect.y + _uvRect.height,
                tint);
            return;
        }

        Color prev = GUI.color;
        GUI.color = tint;
        GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
        GUI.color = prev;
    }
}
