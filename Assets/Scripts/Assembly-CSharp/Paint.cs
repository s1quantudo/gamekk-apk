using UnityEngine;

public partial class Paint
{

    public sealed class __TabState
    {
        public int COLORBACKGROUND;
        public int COLORLIGHT;
        public int COLORDARK;
        public int COLORBORDER;
        public int COLORFOCUS;
        public int hTab;
        public int lenCaption;
    }

    private static void _InitTabState(__TabState s)
    {
        s.COLORBACKGROUND = OBSIDIAN_BG;
        s.COLORLIGHT = OBSIDIAN_CARD_ACTIVE;
        s.COLORDARK = OBSIDIAN_SLOT_BG;
        s.COLORBORDER = OBSIDIAN_GOLD_BORDER;
        s.COLORFOCUS = OBSIDIAN_GOLD_BRIGHT;
        s.hTab = 24;
        s.lenCaption = 0;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Paint;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Paint = s;
                _InitTabState(s);
            }
            return s;
        }
    }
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
    public static ref int COLORBACKGROUND => ref _S.COLORBACKGROUND;
    public static ref int COLORLIGHT => ref _S.COLORLIGHT;
    public static ref int COLORDARK => ref _S.COLORDARK;
    public static ref int COLORBORDER => ref _S.COLORBORDER;
    public static ref int COLORFOCUS => ref _S.COLORFOCUS;

    private static Texture2D s_texCloseGlyph;
    private static Texture2D s_texCheckGlyph;
    private static Texture2D s_texLockBadge;
    private static Texture2D s_texSeigaihaTile;
    private static Texture2D s_texSlotPattern;
    private static Texture2D s_texOrganicMist;
    public static ref int hTab => ref _S.hTab;
    public static ref int lenCaption => ref _S.lenCaption;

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
        if (g.isOutsideClip(x, y, w, h)) return;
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

    /// <summary>Draws only the X6 slot background fill + inner pattern (no border), used when the caller draws border after paintItem.</summary>
    public static void PaintObsidianSlotBg(mGraphics g, int x, int y, int w, int h, bool unlockedTint = false, int radius = 4)
    {
        if (g.isOutsideClip(x, y, w, h)) return;
        int arc = System.Math.Max(6, radius * 2);
        int bg = unlockedTint ? OBSIDIAN_SLOT_UNLOCK : OBSIDIAN_SLOT_BG;
        g.fillRoundRectAlpha(x, y, w, h, arc, bg, 0.96f);
        PaintObsidianSlotPattern(g, x, y, w, h, unlockedTint);
    }

    /// <summary>Draws the subtle anti-aliased center emblem, corner ticks, and inner top sheen inside a slot (clip-safe).</summary>
    public static void PaintObsidianSlotPattern(mGraphics g, int x, int y, int w, int h, bool unlockedTint)
    {
        if (w < 10 || h < 10 || g.isOutsideClip(x, y, w, h)) return;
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
        if (g.isOutsideClip(x, y, w, h)) return;
        int arc = System.Math.Max(6, radius * 2);
        g.setColor(unlockedTint ? OBSIDIAN_SLOT_UNLOCK_BORDER : OBSIDIAN_SLOT_BORDER);
        g.drawRoundRectThickness(x, y, w, h, arc, arc, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
    }

    /// <summary>Draws the X6 Obsidian slot selection glow and bright gold rounded border.</summary>
    public static void PaintObsidianSlotFocus(mGraphics g, int x, int y, int w, int h, int radius = 4)
    {
        if (g.isOutsideClip(x, y, w, h)) return;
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
}
