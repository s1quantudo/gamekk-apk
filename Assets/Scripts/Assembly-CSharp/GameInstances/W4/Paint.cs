using UnityEngine;

namespace W4
{

public class Paint
{
    // -------------------------------------------------------------------------
    // Constants — X6 Smoky Slate Navy & Warm Bronze-Gold Palette
    // -------------------------------------------------------------------------
    public const int OBSIDIAN_BG           = 0x1B2436;
    public const int OBSIDIAN_SUB_BG       = 0x232F45;
    public const int OBSIDIAN_HEADER_BG    = 0x26344E;
    public const int OBSIDIAN_BTN_BG       = 0x26344E;
    public const int OBSIDIAN_BTN_DISABLED = 0x202938;
    public const int OBSIDIAN_CARD_BG      = 0x232F45;
    public const int OBSIDIAN_CARD_ACTIVE  = 0x344869;
    public const int OBSIDIAN_SLOT_BG            = 0x161F30;
    public const int OBSIDIAN_SLOT_UNLOCK        = 0x1A4852;
    public const int OBSIDIAN_SLOT_UNLOCK_BORDER = 0x4AC8D8;
    public const int OBSIDIAN_SLOT_BORDER        = 0x736044;
    public const int OBSIDIAN_SUB_BORDER   = 0x826D4D;
    public const int OBSIDIAN_INPUT_BG     = 0x192336;
    public const int OBSIDIAN_INPUT_FOCUS  = 0x24334D;
    public const int OBSIDIAN_OUTER_BORDER = 0x0E1420;
    public const int OBSIDIAN_GOLD_BORDER  = 0xD4B06A;
    public const int OBSIDIAN_GOLD_BRIGHT  = 0xF6DA92;

    public const int CLOSE_X_VISUAL_SIZE   = 18;
    public const int CLOSE_X_HIT_SIZE      = 24;
    public const int CLOSE_X_INSET         = 5;

    public static int COLORBACKGROUND = OBSIDIAN_BG;
    public static int COLORLIGHT      = OBSIDIAN_CARD_ACTIVE;
    public static int COLORDARK       = OBSIDIAN_SLOT_BG;
    public static int COLORBORDER     = OBSIDIAN_GOLD_BORDER;
    public static int COLORFOCUS      = OBSIDIAN_GOLD_BRIGHT;

    private static Texture2D s_texCloseGlyph;
    private static Texture2D s_texCheckGlyph;
    private static Texture2D s_texLockBadge;
    private static Texture2D s_texSeigaihaTile;
    private static Texture2D s_texSlotPattern;
    private static Texture2D s_texOrganicMist;

    public static int hTab      = 24;
    public static int lenCaption = 0;

    // -------------------------------------------------------------------------
    // Static images
    // -------------------------------------------------------------------------
    public static Image imgBg;
    public static Image imgLogo;
    public static Image imgLB;
    public static Image imgLT;
    public static Image imgRB;
    public static Image imgRT;
    public static Image imgChuong;
    public static Image imgSelectBoard;
    public static Image imgtoiSmall;
    public static Image imgTayTren;
    public static Image imgTayDuoi;
    public static Image imgCheckPass;
    public static Image[] imgTick = new Image[2];
    public static Image[] imgMsg  = new Image[2];

    // -------------------------------------------------------------------------
    // Instance data
    // -------------------------------------------------------------------------
    public int[] color = new int[7]
    {
        15970400, 11528155, 2250052, 16374659, 15906669, 12931125, 3108954
    };

    // =========================================================================
    // Background helpers
    // =========================================================================

    public void paintDefaultBg(mGraphics g)
    {
        g.setColor(8916494);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

        g.drawImage(imgBg, GameCanvas.w / 2, GameCanvas.h / 2 - hTab / 2 - 1, 3);
        g.drawImage(imgLT, 0, 0, 0);
        g.drawImage(imgRT, GameCanvas.w, 0, mGraphics.TOP | mGraphics.RIGHT);

        int bottomY = GameCanvas.h - hTab - 2;
        g.drawImage(imgLB, 0,            bottomY, mGraphics.BOTTOM | mGraphics.LEFT);
        g.drawImage(imgRB, GameCanvas.w, bottomY, mGraphics.BOTTOM | mGraphics.RIGHT);

        g.setColor(16774843);
        g.drawRect(0, 0, GameCanvas.w, 0);
        g.drawRect(0, bottomY, GameCanvas.w, 0);
        g.drawRect(0, 0, 0, GameCanvas.h - hTab);
        g.drawRect(GameCanvas.w - 1, 0, 0, GameCanvas.h - hTab);
    }

    public void paintfillDefaultBg(mGraphics g)
    {
        g.setColor(205314);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
    }

    public void repaintCircleBg() { }
    public void paintSolidBg(mGraphics g) { }

    // =========================================================================
    // Popup backgrounds
    // =========================================================================

    public void paintDefaultPopup(mGraphics g, int x, int y, int w, int h)
    {
        paintFrame(x, y, w, h, g);
    }

    public void paintWhitePopup(mGraphics g, int y, int x, int width, int height)
    {
        g.setColor(16776363);
        g.fillRect(x, y, width, height);
        g.setColor(0);
        g.drawRect(x - 1, y - 1, width + 1, height + 1);
    }

    public void paintDefaultPopupH(mGraphics g, int h)
    {
        g.setColor(14279153);
        g.fillRect(8, GameCanvas.h - (h + 37), GameCanvas.w - 16, h + 4);
        g.setColor(4682453);
        g.fillRect(10, GameCanvas.h - (h + 35), GameCanvas.w - 20, h);
    }

    // =========================================================================
    // Command bar
    // =========================================================================

    public void paintCmdBar(mGraphics g, Command left, Command center, Command right)
    {
        mFont font    = mFont.tahoma_7b_yellow;
        int   btnW    = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
        int   btnH    = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;
        int   cmdY    = GameCanvas.getCmdBarY();
        int   leftX   = GameCanvas.getSafeLeftPad();
        int   centerX = GameCanvas.getVisibleWidth() / 2 - btnW / 2;
        int   rightX  = GameCanvas.getSafeRightX(btnW);

        paintCmdButton(g, font, left,   leftX,   cmdY, btnW, btnH, 0);
        paintCmdButton(g, font, center, centerX, cmdY, btnW, btnH, 1);
        paintCmdButton(g, font, right,  rightX,  cmdY, btnW, btnH, 2);
    }

    /// <summary>Renders a single command button if it has a valid caption.</summary>
    private void paintCmdButton(mGraphics g, mFont font, Command cmd,
                                int btnX, int btnY, int btnW, int btnH, int touchIndex)
    {
        if (cmd == null) return;

        lenCaption = font.getWidth(cmd.caption);
        if (lenCaption <= 0) return;

        if (cmd.x > 0 && cmd.y > 0)
        {
            cmd.paint(g);
            return;
        }

        bool focused = (mScreen.keyTouch == touchIndex);
        PaintObsidianButton(g, btnX, btnY, btnW, btnH, focused, 6);
        font.drawStringVCenter(g, cmd.caption, btnX + btnW / 2, btnY, btnH, mFont.CENTER);
    }

    // =========================================================================
    // Frame drawing — X6 Obsidian rounded style (100% sprite-free)
    // =========================================================================

    /// <summary>
    /// Draws the full X6 Obsidian rounded frame (soft shadow + 8px rounded fill + double bronze-gold border).
    /// Note: mGraphics arc parameter = 2 * logical radius (arc=16 => radius=8px).
    /// </summary>
    public void paintFrame(int x, int y, int w, int h, mGraphics g)
    {
        // Soft drop shadow outside frame (0x000000, alpha 0.38f)
        g.fillRoundRectAlpha(x - 1, y + 2, w + 2, h + 1, 18, 0x000000, 0.38f);

        // Main Obsidian rounded 8px background (0x0F1421, alpha 0.95f)
        paintFrameZoom1Fill(x, y, w, h, g);

        // Double border: outer dark thin (0x080B12) + main bronze-gold (0xC8A45D)
        paintFrameTilesAndCorners(x, y, w, h, g);
    }

    /// <summary>
    /// Draws only the X6 Obsidian double rounded border (no fill) at any zoom level.
    /// </summary>
    public void paintFrameBorder(int x, int y, int w, int h, mGraphics g)
    {
        paintFrameTilesAndCorners(x, y, w, h, g);
    }

    /// <summary>Fills the frame interior only (no border) in X6 Smoky Slate Navy style with Seigaiha pattern.</summary>
    public void paintFrameInside(int x, int y, int w, int h, mGraphics g)
    {
        g.fillRoundRectAlpha(x, y, w, h, 16, OBSIDIAN_BG, 0.95f);
        paintSeigaihaOverlay(g, x + 3, y + 3, w - 6, h - 6, 36f, 18f, 0.055f);
    }

    /// <summary>Fills the frame interior in the X6 selection highlight colour.</summary>
    public void paintFrameInsideSelected(int x, int y, int w, int h, mGraphics g)
    {
        g.fillRoundRectAlpha(x, y, w, h, 16, OBSIDIAN_CARD_ACTIVE, 0.96f);
    }

    /// <summary>
    /// Draws an inner detail/sub-panel in matching X6 Smoky Slate Navy rounded style with a thin bronze-gold border.
    /// </summary>
    public static void paintSubFrame(mGraphics g, int x, int y, int w, int h, int radiusPx = 6)
    {
        PaintObsidianSubBox(g, x, y, w, h, radiusPx, false);
    }

    /// <summary>
    /// Unified X6 Smoky Slate Navy button with subtle Seigaiha weave, soft sheen,
    /// symmetrical bronze inlays (when w &gt;= 44), and warm bronze-gold border.
    /// </summary>
    public static void PaintObsidianButton(mGraphics g, int x, int y, int w, int h, bool focused, int radius = 6, bool enabled = true)
    {
        int arc = System.Math.Max(2, radius * 2);
        int fill = !enabled ? OBSIDIAN_BTN_DISABLED : (focused ? OBSIDIAN_CARD_ACTIVE : OBSIDIAN_BTN_BG);
        int border = !enabled ? 0x56647A : (focused ? OBSIDIAN_GOLD_BRIGHT : OBSIDIAN_GOLD_BORDER);

        g.fillRoundRectAlpha(x, y + 1, w, h, arc, 0x000000, 0.34f);
        g.fillRoundRectAlpha(x, y, w, h, arc, fill, 0.97f);
        if (w > 6 && h > 6)
        {
            PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, enabled ? (focused ? 0.23f : 0.18f) : 0.09f, (x * 13) ^ (y * 29) ^ (w * 7));
        }
        if (enabled && w > 4 && h > 6)
        {
            g.fillRoundRectAlpha(x + 1, y + 1, w - 2, h / 2 - 1, System.Math.Max(2, arc - 2), 0xFFF4D2, focused ? 0.11f : 0.055f);
        }
        if (w >= 44 && h >= 14)
        {
            int cy = y + h / 2;
            g.setColor(focused ? OBSIDIAN_GOLD_BRIGHT : OBSIDIAN_GOLD_BORDER, enabled ? 0.48f : 0.24f);
            // Left symmetrical bronze diamond inlay (3x3px)
            g.fillRect(x + 4, cy - 1, 1, 3);
            g.fillRect(x + 3, cy, 3, 1);
            // Right symmetrical bronze diamond inlay (3x3px)
            g.fillRect(x + w - 5, cy - 1, 1, 3);
            g.fillRect(x + w - 6, cy, 3, 1);
        }
        g.setColor(OBSIDIAN_OUTER_BORDER, 0.90f);
        g.drawRoundRectThickness(x - 1, y - 1, w + 2, h + 2, arc + 2, arc + 2, 1f);
        g.setColor(border);
        g.drawRoundRect(x, y, w, h, arc, arc);
    }

    /// <summary>
    /// Draws an X6 item/accessory slot:
    /// - Locked / empty: deep slate 0x161F30 bg + 0x736044 bronze border + subtle emblem.
    /// - Unlocked (unlockedTint = true): deep jade-teal 0x1A4852 bg + bright jade 0x4AC8D8 border + subtle emblem.
    /// - Focused: bright 0xF6DA92 border + soft glow.
    /// </summary>
    public static void PaintObsidianSlot(mGraphics g, int x, int y, int w, int h, bool focused = false, bool unlockedTint = false, int radius = 4)
    {
        int arc = System.Math.Max(6, radius * 2);
        int bg = unlockedTint ? OBSIDIAN_SLOT_UNLOCK : OBSIDIAN_SLOT_BG;
        g.fillRoundRectAlpha(x, y, w, h, arc, bg, 0.96f);
        PaintObsidianSlotPattern(g, x, y, w, h, unlockedTint);
        if (focused)
        {
            PaintObsidianSlotFocus(g, x, y, w, h, radius);
        }
        else
        {
            g.setColor(unlockedTint ? OBSIDIAN_SLOT_UNLOCK_BORDER : OBSIDIAN_SLOT_BORDER);
            g.drawRoundRectThickness(x, y, w, h, arc, arc, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
        }
    }

    /// <summary>Draws the subtle anti-aliased center emblem, corner ticks, and inner top sheen inside a slot (clip-safe).</summary>
    public static void PaintObsidianSlotPattern(mGraphics g, int x, int y, int w, int h, bool unlockedTint)
    {
        if (w < 10 || h < 10) return;
        Texture2D pat = ensureSlotPatternTex();
        Color tint = unlockedTint
            ? new Color(0.62f, 0.94f, 0.98f, 0.12f)
            : new Color(0.96f, 0.89f, 0.72f, 0.09f);
        g.drawTextureTinted(pat, x + 1f, y + 1f, w - 2f, h - 2f, tint);
        if (w > 6 && h > 6)
        {
            g.setColor(unlockedTint ? 0x9EF0FA : 0xF5E2B8, 0.07f);
            g.fillRect(x + 2, y + 1, w - 4, 1);
        }
    }

    /// <summary>Redraws the crisp thin rounded slot border (bright jade-teal when unlocked, warm bronze when locked/empty).</summary>
    public static void PaintObsidianSlotBorder(mGraphics g, int x, int y, int w, int h, bool unlockedTint = false, int radius = 4)
    {
        int arc = System.Math.Max(6, radius * 2);
        g.setColor(unlockedTint ? OBSIDIAN_SLOT_UNLOCK_BORDER : OBSIDIAN_SLOT_BORDER);
        g.drawRoundRectThickness(x, y, w, h, arc, arc, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
    }

    /// <summary>Draws the X6 Obsidian slot selection glow and bright gold rounded border.</summary>
    public static void PaintObsidianSlotFocus(mGraphics g, int x, int y, int w, int h, int radius = 4)
    {
        int arc = System.Math.Max(6, radius * 2);
        if (w > 2 && h > 2)
        {
            g.fillRoundRectAlpha(x + 1, y + 1, w - 2, h - 2, System.Math.Max(4, arc - 2), OBSIDIAN_GOLD_BRIGHT, 0.16f);
        }
        g.setColor(OBSIDIAN_GOLD_BRIGHT);
        g.drawRoundRect(x, y, w, h, arc, arc);
    }

    /// <summary>
    /// Draws a layered X6 sub-box / potential bar (rounded 6px, 0x232F45 fill, subtle Seigaiha overlay, 0x826D4D bronze border).
    /// </summary>
    public static void PaintObsidianSubBox(mGraphics g, int x, int y, int w, int h, int radiusPx = 6, bool focused = false)
    {
        int arc = System.Math.Max(4, radiusPx * 2);
        g.fillRoundRectAlpha(x, y + 1, w, h, arc, 0x000000, 0.28f);
        g.fillRoundRectAlpha(x, y, w, h, arc, focused ? OBSIDIAN_CARD_ACTIVE : OBSIDIAN_SUB_BG, 0.96f);
        if (w > 8 && h > 8)
        {
            PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, focused ? 0.19f : 0.14f, (x * 17) ^ (y * 31) ^ (h * 5));
        }
        g.setColor(OBSIDIAN_OUTER_BORDER, 0.88f);
        g.drawRoundRectThickness(x - 1, y - 1, w + 2, h + 2, arc + 2, arc + 2, 1f);
        g.setColor(focused ? OBSIDIAN_GOLD_BRIGHT : OBSIDIAN_SUB_BORDER);
        g.drawRoundRectThickness(x, y, w, h, arc, arc, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
    }

    /// <summary>
    /// Draws a rounded 4px X6 numeric/setting input box (0x192336 bg, 0x24334D focused, 0xD4B06A border).
    /// </summary>
    public static void PaintObsidianInputBox(mGraphics g, int x, int y, int w, int h, bool active, int activeBorder = OBSIDIAN_GOLD_BORDER, bool focused = false)
    {
        const int arc = 8; // 4px radius
        int bg = focused ? OBSIDIAN_INPUT_FOCUS : (active ? OBSIDIAN_INPUT_BG : 0x151D2B);
        int border = focused ? OBSIDIAN_GOLD_BRIGHT : (active ? activeBorder : OBSIDIAN_SLOT_BORDER);
        g.fillRoundRectAlpha(x, y, w, h, arc, bg, 0.97f);
        if (w > 6 && h > 6)
        {
            PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, focused ? 0.15f : 0.11f, (x * 19) ^ (y * 7));
        }
        g.setColor(border);
        g.drawRoundRect(x, y, w, h, arc, arc);
    }

    /// <summary>
    /// Draws a rounded 4px X6 progress bar (0x161F30 track + subtle Seigaiha weave, sheen fill, 0x736044 thin border).
    /// </summary>
    public static void PaintObsidianProgressBar(mGraphics g, int x, int y, int w, int h, int fillW, int fillRgb, string label)
    {
        const int arc = 8; // 4px radius
        g.fillRoundRectAlpha(x, y, w, h, arc, OBSIDIAN_SLOT_BG, 0.97f);
        if (w > 6 && h > 6)
        {
            PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, 0.16f, (x * 11) ^ (y * 23));
        }
        int clamped = System.Math.Max(0, System.Math.Min(w - 2, fillW));
        if (clamped > 0 && h > 2)
        {
            int fillArc = System.Math.Min(6, clamped);
            g.fillRoundRectAlpha(x + 1, y + 1, clamped, h - 2, fillArc, fillRgb, 0.96f);
            if (h >= 8 && clamped >= 4)
            {
                g.fillRoundRectAlpha(x + 1, y + 1, clamped, (h - 2) / 2, fillArc, 0xFFFFFF, 0.16f);
            }
        }
        g.setColor(OBSIDIAN_SLOT_BORDER);
        g.drawRoundRectThickness(x, y, w, h, arc, arc, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
        if (!string.IsNullOrEmpty(label))
        {
            mFont.tahoma_7_white.drawStringVCenter(g, label, x + w / 2, y, h, mFont.CENTER);
        }
    }

    // -------------------------------------------------------------------------
    // Standardized soft anti-aliased Close Button 'X' for XL Panels
    // Visual: 18x18px inside top-right corner (inset 5px top, 5px right)
    // Touch hitbox: 24x24px centered around visual button
    // -------------------------------------------------------------------------

    public static int getCloseButtonX(int panelX, int panelW)
    {
        return panelX + panelW - CLOSE_X_INSET - CLOSE_X_VISUAL_SIZE;
    }

    public static int getCloseButtonY(int panelY)
    {
        return panelY + CLOSE_X_INSET;
    }

    public static bool isPointInCloseButtonX(int panelX, int panelY, int panelW, int px, int py)
    {
        int bx = getCloseButtonX(panelX, panelW);
        int by = getCloseButtonY(panelY);
        int pad = (CLOSE_X_HIT_SIZE - CLOSE_X_VISUAL_SIZE) / 2; // 3px each side => 24x24
        return px >= bx - pad && px < bx + CLOSE_X_VISUAL_SIZE + pad
            && py >= by - pad && py < by + CLOSE_X_VISUAL_SIZE + pad;
    }

    public static bool isHoldCloseButtonX(int panelX, int panelY, int panelW)
    {
        return isPointInCloseButtonX(panelX, panelY, panelW, GameCanvas.px, GameCanvas.py);
    }

    public static bool isDownCloseButtonX(int panelX, int panelY, int panelW)
    {
        return GameCanvas.isPointerDown && isHoldCloseButtonX(panelX, panelY, panelW);
    }

    private static float distToSeg(float px, float py, float ax, float ay, float bx, float by)
    {
        float vx = bx - ax, vy = by - ay;
        float wx = px - ax, wy = py - ay;
        float c1 = vx * wx + vy * wy;
        if (c1 <= 0f) return Mathf.Sqrt(wx * wx + wy * wy);
        float c2 = vx * vx + vy * vy;
        if (c2 <= c1)
        {
            float dx = px - bx, dy = py - by;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
        float t = c1 / c2;
        float ddx = px - (ax + t * vx), ddy = py - (ay + t * vy);
        return Mathf.Sqrt(ddx * ddx + ddy * ddy);
    }

    private static Texture2D ensureCloseGlyphTex()
    {
        if (s_texCloseGlyph != null) return s_texCloseGlyph;
        const int sz = 64;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        const float p0 = 19.5f;
        const float p1 = 44.5f;
        const float strokeR = 3.15f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float d1 = distToSeg(px, py, p0, p0, p1, p1);
                float d2 = distToSeg(px, py, p0, p1, p1, p0);
                float d = Mathf.Min(d1, d2);
                float alpha = Mathf.Clamp01((strokeR - d + 0.9f) / 1.8f);
                cols[y * sz + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        s_texCloseGlyph = tex;
        return tex;
    }

    public static void paintCloseButtonX(mGraphics g, int panelX, int panelY, int panelW, bool pressed)
    {
        int bx = getCloseButtonX(panelX, panelW);
        int by = getCloseButtonY(panelY);
        const int sz = CLOSE_X_VISUAL_SIZE;
        const int arc = 10; // 5px soft rounded corners

        // Soft drop shadow + dark wine/obsidian tactile button + fine bronze-gold border
        g.fillRoundRectAlpha(bx, by + 1, sz, sz, arc, 0x000000, 0.36f);
        g.fillRoundRectAlpha(bx, by, sz, sz, arc, pressed ? 0x4C1D24 : 0x26141A, 0.96f);
        g.setColor(OBSIDIAN_OUTER_BORDER, 0.88f);
        g.drawRoundRectThickness(bx - 1, by - 1, sz + 2, sz + 2, arc + 2, arc + 2, 1f);
        g.setColor(pressed ? OBSIDIAN_GOLD_BRIGHT : OBSIDIAN_GOLD_BORDER);
        g.drawRoundRect(bx, by, sz, sz, arc, arc);

        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        Texture2D glyph = ensureCloseGlyphTex();
        int z = System.Math.Max(1, mGraphics.zoomLevel);
        float rx = (bx + g.getTranslateX()) * z;
        float ry = (by + g.getTranslateY()) * z;
        float rw = sz * z;
        Color fg = pressed ? new Color(1f, 0.96f, 0.82f, 1f) : new Color(0.98f, 0.91f, 0.72f, 0.98f);
        GUI.DrawTexture(new Rect(rx, ry + Mathf.Max(0.8f, 0.35f * z), rw, rw), glyph, ScaleMode.StretchToFill, true, 0f,
            new Color(0f, 0f, 0f, 0.45f), Vector4.zero, 0f);
        GUI.DrawTexture(new Rect(rx, ry, rw, rw), glyph, ScaleMode.StretchToFill, true, 0f,
            fg, Vector4.zero, 0f);
    }

    // -------------------------------------------------------------------------
    // Procedural Seamless Seigaiha Wave & Slot Pattern Generators (cached once)
    // -------------------------------------------------------------------------

    private static Texture2D ensureSeigaihaTileTex()
    {
        if (s_texSeigaihaTile != null) return s_texSeigaihaTile;
        const int W = 128;
        const int H = 64;
        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Repeat;
        Color[] cols = new Color[W * H];

        const float R = 63.4f;
        const float halfStroke = 1.75f;
        const float aa = 1.15f;
        float[] ringRadii = new float[4] { 62.0f, 47.0f, 32.0f, 17.0f };
        float[] ringWeights = new float[4] { 1.00f, 0.86f, 0.74f, 0.62f };

        for (int y = 0; y < H; y++)
        {
            float topY = (H - 1 - y) + 0.5f;
            for (int x = 0; x < W; x++)
            {
                float px = x + 0.5f;
                float acc = 0f;

                for (int row = -2; row <= 4; row++)
                {
                    float cy = row * 32f;
                    float dy = topY - cy;
                    if (dy < -66f || dy > 66f) continue;

                    bool odd = (row & 1) != 0;
                    int xStart = odd ? -64 : -128;
                    int xEnd = odd ? 192 : 256;
                    for (int cx = xStart; cx <= xEnd; cx += 128)
                    {
                        float dx = px - cx;
                        if (dx < -66f || dx > 66f) continue;
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        if (dist > R + aa) continue;

                        float cover = Mathf.Clamp01((R - dist + aa * 0.5f) / aa);
                        float ringA = 0f;
                        for (int k = 0; k < 4; k++)
                        {
                            float d = Mathf.Abs(dist - ringRadii[k]);
                            float a = Mathf.Clamp01((halfStroke - d + aa * 0.5f) / aa) * ringWeights[k];
                            if (a > ringA) ringA = a;
                        }
                        acc = acc * (1f - cover) + ringA;
                    }
                }

                cols[y * W + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(acc));
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        s_texSeigaihaTile = tex;
        return tex;
    }

    private static Texture2D ensureSlotPatternTex()
    {
        if (s_texSlotPattern != null) return s_texSlotPattern;
        const int sz = 64;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];

        const float half = 32f;
        const float starTip = 12.5f;
        const float starInner = 3.2f;
        const float cornerPos = 25.5f;
        const float cornerArm = 18.0f;

        for (int y = 0; y < sz; y++)
        {
            float py = y + 0.5f;
            float ay = Mathf.Abs(py - half);
            for (int x = 0; x < sz; x++)
            {
                float px = x + 0.5f;
                float ax = Mathf.Abs(px - half);

                // 4-point ninja star / delicate diamond emblem at center
                float dStar1 = distToSeg(ax, ay, 0f, starTip, starInner, starInner);
                float dStar2 = distToSeg(ax, ay, starTip, 0f, starInner, starInner);
                float dStar = Mathf.Min(dStar1, dStar2);
                float aStar = Mathf.Clamp01((1.25f - dStar + 0.75f) / 1.5f) * 0.95f;

                // Subtle center diamond core
                float dCore = (ax + ay) - 2.4f;
                float aCore = Mathf.Clamp01((0.75f - dCore) / 1.5f) * 0.72f;

                // 4 ultra-fine inset corner brackets
                float dCor1 = distToSeg(ax, ay, cornerPos, cornerPos, cornerArm, cornerPos);
                float dCor2 = distToSeg(ax, ay, cornerPos, cornerPos, cornerPos, cornerArm);
                float dCor = Mathf.Min(dCor1, dCor2);
                float aCor = Mathf.Clamp01((1.15f - dCor + 0.7f) / 1.4f) * 0.78f;

                float alpha = Mathf.Max(aStar, Mathf.Max(aCore, aCor));
                cols[y * sz + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        s_texSlotPattern = tex;
        return tex;
    }

    private static void paintSeigaihaOverlay(mGraphics g, int x, int y, int w, int h, float tileW, float tileH, float alpha)
    {
        if (w <= 4 || h <= 4 || alpha <= 0f) return;
        Texture2D tile = ensureSeigaihaTileTex();
        // Warm cream-gold #F5E2B8 tint
        g.drawTextureTiled(tile, x, y, w, h, tileW, tileH, new Color(0.961f, 0.886f, 0.722f, alpha));
    }

    // -------------------------------------------------------------------------
    // Procedural Freehand East-Asian Ink-Brush Cloud-Scroll & Filigree (non-tiled)
    // Distinct from Seigaiha frame wave: crisp flowing brush ribbons, spiral cloud
    // curls, organic botanical flicks & starlight dust clearly visible on bars/tabs/buttons.
    // -------------------------------------------------------------------------

    private static Texture2D ensureOrganicMistTex()
    {
        if (s_texOrganicMist != null) return s_texOrganicMist;
        const int W = 256;
        const int H = 96;
        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[W * H];

        // 5 asymmetric freehand cloud-scroll spiral curls (cx, cy, maxR, turns, phase, dir)
        float[,] curls = new float[5, 6]
        {
            { 42f,  34f, 20f, 1.55f, 0.4f,  1f },
            { 96f,  66f, 18f, 1.45f, 2.1f, -1f },
            { 148f, 30f, 22f, 1.65f, 1.1f,  1f },
            { 204f, 64f, 19f, 1.50f, 2.8f, -1f },
            { 234f, 28f, 14f, 1.35f, 0.8f,  1f }
        };

        // Delicate freehand diagonal ink-leaf / brush-flick strokes (x1, y1, x2, y2, thickness)
        float[,] flicks = new float[10, 5]
        {
            { 16f,  74f, 54f,  58f, 1.35f },
            { 60f,  20f, 94f,  34f, 1.25f },
            { 110f, 78f, 146f, 60f, 1.35f },
            { 164f, 18f, 198f, 36f, 1.25f },
            { 212f, 80f, 244f, 62f, 1.30f },
            { 26f,  18f, 48f,  26f, 1.05f },
            { 74f,  46f, 102f, 38f, 1.10f },
            { 124f, 34f, 152f, 48f, 1.15f },
            { 176f, 58f, 204f, 46f, 1.10f },
            { 218f, 38f, 242f, 48f, 1.05f }
        };

        // Freehand 4-point starlight glints & gold-dust motes (nx, ny, radiusPx, isStar)
        float[,] stars = new float[22, 4]
        {
            { 0.07f, 0.28f, 2.2f, 1f }, { 0.13f, 0.74f, 1.4f, 0f }, { 0.19f, 0.46f, 2.6f, 1f },
            { 0.24f, 0.18f, 1.3f, 0f }, { 0.30f, 0.82f, 2.1f, 1f }, { 0.36f, 0.38f, 1.5f, 0f },
            { 0.42f, 0.62f, 2.5f, 1f }, { 0.47f, 0.22f, 1.4f, 0f }, { 0.53f, 0.78f, 2.2f, 1f },
            { 0.58f, 0.44f, 2.7f, 1f }, { 0.63f, 0.18f, 1.4f, 0f }, { 0.68f, 0.58f, 1.5f, 0f },
            { 0.72f, 0.82f, 2.3f, 1f }, { 0.76f, 0.30f, 1.4f, 0f }, { 0.82f, 0.66f, 2.5f, 1f },
            { 0.87f, 0.22f, 2.1f, 1f }, { 0.92f, 0.52f, 1.5f, 0f }, { 0.95f, 0.76f, 2.0f, 1f },
            { 0.11f, 0.54f, 1.2f, 0f }, { 0.49f, 0.52f, 1.3f, 0f }, { 0.65f, 0.36f, 1.3f, 0f },
            { 0.79f, 0.44f, 1.4f, 0f }
        };

        for (int y = 0; y < H; y++)
        {
            float py = y + 0.5f;
            float v = py / H;
            float edgeY = Mathf.Clamp01(Mathf.Min(v, 1f - v) * 9f);
            for (int x = 0; x < W; x++)
            {
                float px = x + 0.5f;
                float u = px / W;
                float edgeX = Mathf.Clamp01(Mathf.Min(u, 1f - u) * 14f);

                // 1) Crisp sweeping freehand silk / dragon-mist brush curves (tapered organic thickness)
                float c1Y = H * (0.50f + 0.24f * Mathf.Sin(u * 6.8f + 0.35f) + 0.09f * Mathf.Cos(u * 13.1f - 0.7f));
                float d1 = Mathf.Abs(py - c1Y);
                float w1 = 1.15f + 0.75f * (0.5f + 0.5f * Mathf.Sin(u * 9.3f + 0.5f));
                float stroke1 = Mathf.Clamp01((w1 - d1 + 0.85f) / 1.45f) * 0.92f
                              + Mathf.Exp(-(d1 * d1) / 36f) * 0.28f;

                float c2Y = H * (0.52f - 0.22f * Mathf.Cos(u * 5.7f - 0.8f) + 0.10f * Mathf.Sin(u * 11.4f + 1.2f));
                float d2 = Mathf.Abs(py - c2Y);
                float w2 = 0.95f + 0.60f * (0.5f + 0.5f * Mathf.Cos(u * 8.1f - 0.4f));
                float stroke2 = Mathf.Clamp01((w2 - d2 + 0.80f) / 1.40f) * 0.80f
                              + Mathf.Exp(-(d2 * d2) / 28f) * 0.22f;

                // Fine companion accent thread shadowing ribbon 1
                float c3Y = c1Y + 7.5f * Mathf.Sin(u * 7.4f + 1.9f);
                float d3 = Mathf.Abs(py - c3Y);
                float stroke3 = Mathf.Clamp01((0.75f - d3 + 0.65f) / 1.25f) * 0.55f;

                float acc = Mathf.Max(stroke1, Mathf.Max(stroke2, stroke3));

                // 2) Hand-drawn swirling cloud-scroll spiral curls (Archimedean spiral segments)
                for (int k = 0; k < 5; k++)
                {
                    float dx = px - curls[k, 0];
                    float dy = py - curls[k, 1];
                    float maxR = curls[k, 2];
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > maxR + 3.5f) continue;

                    float ang = Mathf.Atan2(dy, dx) * curls[k, 5] - curls[k, 4];
                    if (ang < 0f) ang += 6.2831853f;
                    float turns = curls[k, 3];
                    float spacing = maxR / turns;
                    float minD = 999f;
                    for (int n = 0; n <= 2; n++)
                    {
                        float t = (ang + n * 6.2831853f) / 6.2831853f;
                        if (t < 0.08f || t > turns) continue;
                        float sr = t * spacing;
                        float dd = Mathf.Abs(r - sr);
                        if (dd < minD) minD = dd;
                    }
                    if (minD < 2.6f)
                    {
                        float taper = Mathf.Clamp01(1f - r / (maxR + 1.5f)) * 0.35f + 0.65f;
                        float ca = Mathf.Clamp01((1.25f - minD + 0.65f) / 1.35f) * 0.88f * taper;
                        if (ca > acc) acc = ca;
                    }
                }

                // 3) Freehand calligraphic brush flicks / tapered leaf strokes
                for (int f = 0; f < 10; f++)
                {
                    float x1 = flicks[f, 0], y1 = flicks[f, 1], x2 = flicks[f, 2], y2 = flicks[f, 3];
                    float df = distToSeg(px, py, x1, y1, x2, y2);
                    if (df < 3.0f)
                    {
                        float vx = x2 - x1, vy = y2 - y1;
                        float len2 = vx * vx + vy * vy;
                        float proj = Mathf.Clamp01(((px - x1) * vx + (py - y1) * vy) / len2);
                        // Taper smoothly at both tips like a real calligraphy brush
                        float tipTaper = Mathf.Sin(proj * 3.1415926f);
                        float halfW = flicks[f, 4] * (0.25f + 0.75f * tipTaper);
                        float fa = Mathf.Clamp01((halfW - df + 0.65f) / 1.25f) * 0.76f * (0.4f + 0.6f * tipTaper);
                        if (fa > acc) acc = fa;
                    }
                }

                // 4) Starlight 4-point glints & scattered gold-dust specks
                for (int s = 0; s < 22; s++)
                {
                    float sdx = px - stars[s, 0] * W;
                    float sdy = py - stars[s, 1] * H;
                    float sr = stars[s, 2];
                    float adx = Mathf.Abs(sdx);
                    float ady = Mathf.Abs(sdy);
                    if (adx > sr * 3.2f || ady > sr * 3.2f) continue;

                    float sa;
                    if (stars[s, 3] > 0.5f)
                    {
                        // 4-point diamond/star glint
                        float dStar = Mathf.Min(
                            Mathf.Sqrt(sdx * sdx * 0.25f + sdy * sdy * 4.5f),
                            Mathf.Sqrt(sdx * sdx * 4.5f + sdy * sdy * 0.25f));
                        float core = Mathf.Clamp01((sr * 0.85f - dStar + 0.55f) / 1.1f);
                        float glow = Mathf.Exp(-(sdx * sdx + sdy * sdy) / (sr * sr * 2.4f)) * 0.45f;
                        sa = Mathf.Max(core, glow);
                    }
                    else
                    {
                        float sd2 = sdx * sdx + sdy * sdy;
                        sa = Mathf.Exp(-sd2 / (sr * sr * 0.85f)) * 0.85f;
                    }
                    if (sa > acc) acc = sa;
                }

                float finalA = Mathf.Clamp01(acc) * edgeX * edgeY;
                cols[y * W + x] = new Color(1f, 1f, 1f, finalA);
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        s_texOrganicMist = tex;
        return tex;
    }

    /// <summary>
    /// Paints a clearly visible non-tiled freehand calligraphic cloud-scroll &amp; starlight overlay
    /// inside a bar/tab/card/button. Each element receives its own unique organic crop via variantSeed.
    /// </summary>
    public static void PaintOrganicCardOverlay(mGraphics g, int x, int y, int w, int h, float alpha, int variantSeed)
    {
        if (w <= 6 || h <= 6 || alpha <= 0f) return;
        Texture2D tex = ensureOrganicMistTex();
        int s = variantSeed & 0x7FFFFFFF;
        // Distinct asymmetric organic crop per element (safe positive UVs in [0..1])
        float uSpan = 0.56f + (s % 5) * 0.06f;
        float vSpan = 0.62f + ((s / 5) % 4) * 0.07f;
        float u0 = ((s * 37) % 100) / 100f * (1f - uSpan);
        float v0 = ((s * 53 + 19) % 100) / 100f * (1f - vSpan);
        // Warm luminous gold-ivory #F6DFB0 tint
        g.drawTextureRegionTinted(tex, x, y, w, h, u0, v0, uSpan, vSpan, new Color(0.965f, 0.875f, 0.690f, alpha));
    }

    /// <summary>
    /// Paints 2 small symmetric bronze-gold diamond inlays near the left & right edges of a tab/card.
    /// Automatically protects narrow cards (w &lt; 40) so text is never overlapped.
    /// </summary>
    public static void PaintCardBronzeInlays(mGraphics g, int x, int y, int w, int h, bool active, int extraLeftInset = 0)
    {
        if (w < 40 || h < 12) return;
        int col = active ? OBSIDIAN_GOLD_BRIGHT : OBSIDIAN_GOLD_BORDER;
        float alpha = active ? 0.56f : 0.46f;
        int cy = y + h / 2;

        if (w >= 108 && h >= 18)
        {
            // 5x5 crisp bronze diamond on wider cards (Login cards, wide tabs, title headers)
            int lx = x + 7 + extraLeftInset;
            int rx = x + w - 8;
            if (rx - lx < 26) return;
            paintDiamond5(g, lx, cy, col, alpha);
            paintDiamond5(g, rx, cy, col, alpha);
        }
        else
        {
            // 3x3 micro bronze diamond on compact tabs so text stays crystal clear
            int lx = x + 5 + extraLeftInset;
            int rx = x + w - 6;
            if (rx - lx < 22) return;
            paintDiamond3(g, lx, cy, col, alpha);
            paintDiamond3(g, rx, cy, col, alpha);
        }
    }

    private static void paintDiamond5(mGraphics g, int cx, int cy, int rgb, float alpha)
    {
        g.setColor(rgb, alpha);
        g.fillRect(cx, cy - 2, 1, 5);
        g.fillRect(cx - 1, cy - 1, 3, 3);
        g.fillRect(cx - 2, cy, 5, 1);
        g.setColor(OBSIDIAN_GOLD_BRIGHT, Mathf.Min(0.85f, alpha + 0.22f));
        g.fillRect(cx, cy, 1, 1);
    }

    private static void paintDiamond3(mGraphics g, int cx, int cy, int rgb, float alpha)
    {
        g.setColor(rgb, alpha);
        g.fillRect(cx, cy - 1, 1, 3);
        g.fillRect(cx - 1, cy, 3, 1);
        g.setColor(OBSIDIAN_GOLD_BRIGHT, Mathf.Min(0.82f, alpha + 0.20f));
        g.fillRect(cx, cy, 1, 1);
    }

    /// <summary>
    /// Combined freehand organic cloud/nebula overlay + optional symmetric bronze inlays for tabs &amp; cards.
    /// </summary>
    public static void PaintTabCardDecor(mGraphics g, int x, int y, int w, int h, bool active, int variantSeed, bool drawInlays = true, int extraLeftInset = 0)
    {
        float overlayAlpha = active ? 0.23f : 0.18f;
        PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, overlayAlpha, variantSeed);
        if (drawInlays)
        {
            PaintCardBronzeInlays(g, x, y, w, h, active, extraLeftInset);
        }
    }

    private static void paintFrameInnerCorners(mGraphics g, int x, int y, int w, int h)
    {
        if (w < 36 || h < 36) return;
        const int ins = 4;
        const int arm = 6;
        g.setColor(OBSIDIAN_GOLD_BORDER, 0.35f);
        // Top-left East-Asian corner fret
        g.fillRect(x + ins, y + ins, arm, 1);
        g.fillRect(x + ins, y + ins, 1, arm);
        g.fillRect(x + ins + 2, y + ins + 2, 1, 1);
        // Top-right
        g.fillRect(x + w - ins - arm, y + ins, arm, 1);
        g.fillRect(x + w - ins - 1, y + ins, 1, arm);
        g.fillRect(x + w - ins - 3, y + ins + 2, 1, 1);
        // Bottom-left
        g.fillRect(x + ins, y + h - ins - 1, arm, 1);
        g.fillRect(x + ins, y + h - ins - arm, 1, arm);
        g.fillRect(x + ins + 2, y + h - ins - 3, 1, 1);
        // Bottom-right
        g.fillRect(x + w - ins - arm, y + h - ins - 1, arm, 1);
        g.fillRect(x + w - ins - 1, y + h - ins - arm, 1, arm);
        g.fillRect(x + w - ins - 3, y + h - ins - 3, 1, 1);
    }

    // -------------------------------------------------------------------------
    // Private frame helpers
    // -------------------------------------------------------------------------

    private void paintFrameZoom1Fill(int x, int y, int w, int h, mGraphics g)
    {
        g.fillRoundRectAlpha(x, y, w, h, 16, OBSIDIAN_BG, 0.95f);
        paintSeigaihaOverlay(g, x + 3, y + 3, w - 6, h - 6, 36f, 18f, 0.055f);
        paintFrameInnerCorners(g, x, y, w, h);
    }

    private void paintFrameZoom1Border(int x, int y, int w, int h, mGraphics g)
    {
        paintFrameTilesAndCorners(x, y, w, h, g);
    }

    private void paintFrameTilesAndCorners(int x, int y, int w, int h, mGraphics g)
    {
        // Outer thin dark border (0x0E1420, radius = 9px => arc = 18)
        g.setColor(OBSIDIAN_OUTER_BORDER, 0.96f);
        g.drawRoundRectThickness(x - 1, y - 1, w + 2, h + 2, 18, 18, 1f);

        // Main smooth bronze-gold border (0xD4B06A, radius = 8px => arc = 16)
        g.setColor(OBSIDIAN_GOLD_BORDER);
        g.drawRoundRect(x, y, w, h, 16, 16);
    }

    // =========================================================================
    // Input / UI elements
    // =========================================================================

    public void paintInputTf(mGraphics g, bool isz, int x, int y, int w, int h,
                             int xText, int yText, string text)
    {
        g.setColor(0);
        drawTfRegions(g, isz, x, y, w);

        int visualH = System.Math.Max(h, 27);
        int innerH  = visualH - 2;
        g.setClip(x + 3, y + 1, System.Math.Max(1, w - 6), innerH);
        mFont.tahoma_8b.drawStringVCenter(g, text, xText, y + 1, innerH, mFont.LEFT);
    }

    public void paintInputTf_new(mGraphics g, bool isz, int x, int y, int w, int h,
                                 int xText, int yText, string text)
    {
        g.setColor(0);
        drawTfRegions(g, isz, x, y, w);

        int visualH = System.Math.Max(h, 27);
        int innerH  = visualH - 2;
        mFont.tahoma_8b.drawStringVCenter(g, text, xText, y + 1, innerH, mFont.LEFT);
    }

    /// <summary>Shared region-draw logic for both paintInputTf variants.</summary>
    private void drawTfRegions(mGraphics g, bool focused, int x, int y, int w)
    {
        int srcY0 = focused ? 81  : 0;    // left-cap source Y
        int srcY1 = focused ? 108 : 27;   // middle source Y
        int srcY2 = focused ? 135 : 54;   // right-cap source Y

        g.drawRegion(GameScr.imgTf, 0, srcY0, 29, 27, 0, x,           y, 0);
        g.drawRegion(GameScr.imgTf, 0, srcY2, 29, 27, 0, x + w - 29,  y, 0);
        g.drawRegion(GameScr.imgTf, 0, srcY1, 29, 27, 0, x + w - 58,  y, 0);

        int midTiles = (w - 58) / 29;
        for (int i = 0; i < midTiles; i++)
            g.drawRegion(GameScr.imgTf, 0, srcY1, 29, 27, 0, x + 29 + i * 29, y, 0);
    }

    public void paintInputDlg(mGraphics g, int x, int y, int w, int h,
                              string[] str, Image imgCapcha)
    {
        int capH   = (imgCapcha != null) ? (imgCapcha.getHeight() + 6) : 0;
        int frameY = y - capH;
        int frameH = h + capH;

        paintFrame(x, frameY, w, frameH, g);

        int lineH  = mFont.tahoma_8b.getHeight();
        int count  = (str != null) ? str.Length : 0;
        int startY = frameY + 10;

        for (int i = 0; i < count; i++)
            mFont.tahoma_8b.drawString(g, str[i], x + w / 2, startY + i * lineH, mFont.CENTER);

        if (imgCapcha != null)
            g.drawImage(imgCapcha, x + w / 2, startY + count * lineH + 4, mGraphics.HCENTER | mGraphics.TOP);
    }

    // =========================================================================
    // Menu / selection helpers
    // =========================================================================

    public void paintBackMenu(mGraphics g, int x, int y, int w, int h, bool isz)
    {
        if (isz)
        {
            g.setColor(16646144);
            g.fillRoundRect(x, y, w, h, 10, 10);
            g.setColor(16770612);
        }
        else
        {
            g.setColor(16775097);
            g.fillRoundRect(x, y, w, h, 10, 10);
            // colour already set above
        }
        g.fillRoundRect(x + 3, y + 3, w - 6, h - 6, 10, 10);
    }

    public void paintSelect(mGraphics g, int x, int y, int w, int h)
    {
        g.setColor(16774843);
        g.fillRect(x, y, w, h);
    }

    public void paintSellectBoard(mGraphics g, int x, int y, int w, int h)
    {
        g.drawImage(imgSelectBoard, x - 7, y, 0);
    }

    public void paintSellectedShop(mGraphics g, int x, int y, int w, int h)
    {
        g.setColor(16777215);
        g.drawRect(x,     y,     40, 40);
        g.drawRect(x + 1, y + 1, 38, 38);
    }

    // =========================================================================
    // List / scroll helpers
    // =========================================================================

    public void paintMsgBG(mGraphics g, int x, int y, int w, int h,
                           string title, string subTitle, string check)
    {
        g.setClip(x, y, w, h);
        g.setColor(5215093);
        g.fillRect(x, y, w - 1, h - 1);
        g.setColor(16777215);
        g.drawRect(x, y, w - 1, h - 1);
        g.setColor(3502080);
        g.fillRect(x + 1, y + 25, w - 2, mScreen.ITEM_HEIGHT);
        mFont.tahoma_8b.drawString(g, subTitle,           x + 10,              y + 28, 0);
        mFont.tahoma_8b.drawString(g, check,  x + GameCanvas.w - 45, y + 28, 2);
    }

    public void paintDefaultScrList(mGraphics g, string title, string subTitle, string check)
    {
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        paintDefaultBg(g);
        g.setColor(16770612);
        g.fillRect(0, 25, GameCanvas.w, mScreen.ITEM_HEIGHT);
        mFont.tahoma_8b.drawString(g, subTitle, 10,                    28, 0);
        mFont.tahoma_8b.drawString(g, check,    GameCanvas.w - 20, 28, 2);
    }

    public void paintScroll(mGraphics g, int x, int y, int h)
    {
        g.setColor(3847752);
        g.fillRect(x, y, 4, h);
    }

    public void paintLineRoom(mGraphics g, int x, int y, int xTo, int yTo)
    {
        g.setColor(16774843);
        g.drawLine(x, y, xTo, yTo);
    }

    public void paintCellContaint(mGraphics g, int x, int y, int w, int h, bool isz)
    {
        if (isz)
        {
            g.setColor(13132288);
            g.fillRect(x + 2, y + 2, w - 3, w - 3);
        }
        g.setColor(3502080);
        g.drawRect(x, y, w, w);
    }

    // =========================================================================
    // Check / tick / message icons
    // =========================================================================

    public void paintCheck(mGraphics g, int x, int y, int index)
    {
        g.drawImage(imgTick[1], x, y, 3);
        if (index == 1)
            g.drawImage(imgTick[0], x + 1, y - 3, 3);
    }

    public void paintImgMsg(mGraphics g, int x, int y, int index)
    {
        g.drawImage(imgMsg[index], x, y, 0);
    }

    private static Texture2D ensureCheckGlyphTex()
    {
        if (s_texCheckGlyph != null) return s_texCheckGlyph;
        const int sz = 64;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        // Texture2D SetPixels: y = 0 is bottom, y = sz - 1 is top
        const float ax = 15.0f, ay = 32.0f;
        const float bx = 27.0f, by = 18.5f;
        const float cx = 49.5f, cy = 45.5f;
        const float strokeR = 4.1f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float d1 = distToSeg(px, py, ax, ay, bx, by);
                float d2 = distToSeg(px, py, bx, by, cx, cy);
                float d = Mathf.Min(d1, d2);
                float alpha = Mathf.Clamp01((strokeR - d + 0.95f) / 1.9f);
                cols[y * sz + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        s_texCheckGlyph = tex;
        return tex;
    }

    public void paintCheckPass(mGraphics g, int x, int y, bool check, bool focus)
    {
        int bx = x - 2;
        int by = y - 2;
        const int sz = 14;
        const int arc = 8; // radius = 4px

        g.fillRoundRectAlpha(bx, by + 1, sz, sz, arc, 0x000000, 0.32f);
        g.fillRoundRectAlpha(bx, by, sz, sz, arc, check ? 0x213049 : OBSIDIAN_SLOT_BG, 0.98f);
        g.setColor(OBSIDIAN_OUTER_BORDER, 0.88f);
        g.drawRoundRectThickness(bx - 1, by - 1, sz + 2, sz + 2, arc + 2, arc + 2, 1f);
        g.setColor((check || focus) ? OBSIDIAN_GOLD_BRIGHT : OBSIDIAN_GOLD_BORDER);
        g.drawRoundRect(bx, by, sz, sz, arc, arc);

        if (check)
        {
            Texture2D tickTex = ensureCheckGlyphTex();
            g.drawTextureTinted(tickTex, bx, by + 0.45f, sz, sz, new Color(0f, 0f, 0f, 0.48f));
            g.drawTextureTinted(tickTex, bx, by, sz, sz, new Color(0.98f, 0.88f, 0.55f, 1f));
        }
    }

    private static Texture2D ensureLockBadgeTex()
    {
        if (s_texLockBadge != null) return s_texLockBadge;
        const int W = 64;
        const int H = 72;
        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[W * H];

        const float cx = 32.0f;
        const float archCy = 22.5f;
        const float rArch = 11.5f;
        const float rTube = 4.2f;
        const float legEndY = 35.0f;

        const float bodyCy = 48.0f;
        const float bodyHw = 20.5f;
        const float bodyHh = 15.5f;
        const float rBody = 6.5f;

        for (int y = 0; y < H; y++)
        {
            // Texture2D SetPixels: y = 0 is bottom, y = H - 1 is top
            float topY = (H - 1 - y) + 0.5f;
            for (int x = 0; x < W; x++)
            {
                float px = x + 0.5f;

                // 1. Rounded-box SDF for padlock body
                float qx = Mathf.Abs(px - cx) - (bodyHw - rBody);
                float qy = Mathf.Abs(topY - bodyCy) - (bodyHh - rBody);
                float outDx = Mathf.Max(qx, 0f);
                float outDy = Mathf.Max(qy, 0f);
                float dBody = Mathf.Sqrt(outDx * outDx + outDy * outDy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - rBody;

                // 2. U-arch SDF for padlock shackle
                float dCenter;
                if (topY <= archCy)
                {
                    float adx = px - cx;
                    float ady = topY - archCy;
                    dCenter = Mathf.Abs(Mathf.Sqrt(adx * adx + ady * ady) - rArch);
                }
                else if (topY <= legEndY)
                {
                    dCenter = Mathf.Abs(Mathf.Abs(px - cx) - rArch);
                }
                else
                {
                    float ldx = Mathf.Abs(px - cx) - rArch;
                    float ldy = topY - legEndY;
                    dCenter = Mathf.Sqrt(ldx * ldx + ldy * ldy);
                }
                float dShackle = dCenter - rTube;

                // 3. Keyhole SDF inside body
                float kdx = px - cx;
                float kdy = topY - 45.5f;
                float dKeyCircle = Mathf.Sqrt(kdx * kdx + kdy * kdy) - 4.0f;
                float dKeyStem = distToSeg(px, topY, cx, 45.5f, cx, 54.0f) - 2.3f;
                float dKeyhole = Mathf.Min(dKeyCircle, dKeyStem);

                float dLock = Mathf.Min(dBody, dShackle);
                if (dLock >= 5.2f)
                {
                    cols[y * W + x] = new Color(0f, 0f, 0f, 0f);
                    continue;
                }

                float outerAlpha = Mathf.Clamp01((4.5f - dLock) / 1.6f);
                float fillMask = Mathf.Clamp01((0.7f - dLock) / 1.4f);
                float bodyMask = Mathf.Clamp01((0.7f - dBody) / 1.4f);
                float keyMask = Mathf.Clamp01((0.6f - dKeyhole) / 1.3f);

                float shackleGrad = Mathf.Clamp01((topY - 7.0f) / 26.0f);
                Color shackleCol = Color.Lerp(
                    new Color(0.97f, 0.98f, 1.0f, 1f),
                    new Color(0.76f, 0.81f, 0.89f, 1f),
                    shackleGrad);

                float bodyGrad = Mathf.Clamp01((topY - 32.5f) / 31.0f);
                Color bodyCol = Color.Lerp(
                    new Color(1.0f, 0.93f, 0.68f, 1f),
                    new Color(0.84f, 0.67f, 0.36f, 1f),
                    bodyGrad);
                float topRim = Mathf.Clamp01(1f - Mathf.Abs(topY - 35.2f) / 2.4f) * Mathf.Clamp01((-dBody - 1.5f) / 2.5f);
                bodyCol = Color.Lerp(bodyCol, new Color(1f, 0.98f, 0.88f, 1f), topRim * 0.45f);

                Color innerCol = Color.Lerp(shackleCol, bodyCol, bodyMask);
                innerCol = Color.Lerp(innerCol, new Color(0.06f, 0.08f, 0.13f, 1f), keyMask * bodyMask);

                Color outlineCol = new Color(0.03f, 0.04f, 0.08f, 1f);
                Color rgb = Color.Lerp(outlineCol, innerCol, fillMask);
                float finalA = Mathf.Max(outerAlpha * 0.92f, fillMask);
                cols[y * W + x] = new Color(rgb.r, rgb.g, rgb.b, finalA);
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        s_texLockBadge = tex;
        return tex;
    }

    /// <summary>
    /// Draws a crisp supersampled anti-aliased mini padlock badge (~7x8px) at the top-left corner of a locked item slot.
    /// Call ONLY for occupied slots where item != null && item.isLock == true.
    /// </summary>
    public static void PaintObsidianLockBadge(mGraphics g, int slotX, int slotY)
    {
        Texture2D lockTex = ensureLockBadgeTex();
        g.drawTextureTinted(lockTex, slotX + 1.5f, slotY + 1.5f, 7f, 8f, Color.white);
    }

    // =========================================================================
    // Logo / title / misc
    // =========================================================================

    public void paintLogo(mGraphics g, int x, int y)
    {
        g.drawImage(imgLogo, x, y, 3);
    }

    public void paintLogo(mGraphics g)
    {
        g.setColor(8916494);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
        g.drawImage(imgLogo,
                    GameCanvas.instance.getWidth()  >> 1,
                    GameCanvas.instance.getHeight() >> 1,
                    3);
    }

    public void paintTitleBoard(mGraphics g, int roomId)
    {
        paintDefaultBg(g);
    }

    public void paintTextLogin(mGraphics g, bool isRes)
    {
        int offset = (!isRes && GameCanvas.h <= 240) ? 15 : 0;
        mFont.tahoma_7b_white.drawString(g, mResources.LOGINLABELS[0], GameCanvas.hw, GameCanvas.hh + 60 - offset, 2);
        mFont.tahoma_7b_white.drawString(g, mResources.LOGINLABELS[1], GameCanvas.hw, GameCanvas.hh + 73 - offset, 2);
    }

    public void paintHotline(mGraphics g, string number) { }
    public void paintIconMainMenu(mGraphics g, int x, int y, bool isz, bool isSe, int i, int wStr) { }
    public void doSelect(int focus) { }

    // =========================================================================
    // Queries / accessors
    // =========================================================================

    public int[] getColorMsg() => color;

    public int isRegisterUsingWAP() => 0;

    public string getCard() => "/vmg/card.on";

    public string getUrlUpdateGame() =>
        "http://wap.teamobi.com?info=checkupdate&game=3&version=2.5.1&provider=" + GameMidlet.userProvider;
}


}
