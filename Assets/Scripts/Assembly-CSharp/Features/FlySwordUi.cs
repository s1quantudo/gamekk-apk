using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Giao diện gốc cho NPC Kiếm Tôn (ID 59):
/// - Mode 1 (MODE_CULTIVATE): Tế Luyện Kiếm Ý 2 tab [Tế Luyện] | [Hành Trang] chuẩn phong cách nâng cấp đồ.
/// - Mode 2 (MODE_SKIN_BOX): Ngoại Hình Phi Kiếm dạng box hành trang chọn hình thái đã mở khóa.
/// </summary>
public sealed class FlySwordUi : IActionListener
{
    public const int MODE_NONE = 0;
    public const int MODE_CULTIVATE = 1;
    public const int MODE_SKIN_BOX = 2;

    private const int TRAY_MAX_SLOTS = 18;
    private const int ACT_CMD_SACRIFICE = 9951;
    private const int ACT_INPUT_QTY = 9952;
    private const int ACT_CMD_USE_SKIN = 9953;

    public sealed class TrayEntry
    {
        public int bagIndex;
        public int itemId;
        public int iconId;
        public string name = string.Empty;
        public int qty;
        public int unitPts;
    }

    public sealed class SkinFormInfo
    {
        public int tier;
        public int itemId;
        public int iconId;
        public string name = string.Empty;
        public string realmName = string.Empty;
    }

    public sealed class __TabState
    {
        public FlySwordUi listener;
        public Command cmdSacrifice;
        public Command cmdUseSkin;
        public int mode;
        public int cultivateTab; // 0 = Tế Luyện, 1 = Hành Trang

        // Cultivate state synced from server
        public int equippedTier;
        public int curKiemY;
        public int maxKiemY;
        public int efficiencyPct;
        public string swordName;
        public string realmName;
        public Dictionary<int, int> whitelistPts;
        public List<TrayEntry> tray;
        public int pendingBagIdx;
        public int pendingItemId;
        public int pendingMaxQty;
        public int pendingUnitPts;
        public string pendingItemName;
        public int pendingIconId;

        // Skin box state synced from server
        public int skinEquippedTier;
        public int skinActiveTier;
        public int skinUnlockedMax;
        public SkinFormInfo[] skinForms;
        public int selectedSkinTier;

        // Scroll & touch
        public int bagScrollY;
        public int skinScrollY;
        public bool touchDragging;
        public int touchDownX;
        public int touchDownY;
        public int touchLastY;
        public bool touchMoved;
    }

    private static void _InitTabState(__TabState s)
    {
        s.listener = new FlySwordUi();
        s.mode = MODE_NONE;
        s.cultivateTab = 0;
        s.equippedTier = -1;
        s.curKiemY = 0;
        s.maxKiemY = 1000000;
        s.efficiencyPct = 100;
        s.swordName = string.Empty;
        s.realmName = string.Empty;
        s.whitelistPts = new Dictionary<int, int>(40);
        s.tray = new List<TrayEntry>(TRAY_MAX_SLOTS);
        s.pendingBagIdx = -1;
        s.skinEquippedTier = -1;
        s.skinActiveTier = -1;
        s.skinUnlockedMax = -1;
        s.skinForms = new SkinFormInfo[0];
        s.selectedSkinTier = 0;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_FlySwordUi;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_FlySwordUi = s;
                _InitTabState(s);
            }
            return s;
        }
    }

    public static void clear()
    {
        __TabState s = _S;
        s.mode = MODE_NONE;
        s.cultivateTab = 0;
        s.tray.Clear();
        s.pendingBagIdx = -1;
        s.bagScrollY = 0;
        s.skinScrollY = 0;
        s.touchDragging = false;
        s.touchMoved = false;
        GameScr gs = GameScr.gI();
        if (gs != null)
        {
            if (gs.left == s.cmdSacrifice || gs.left == s.cmdUseSkin)
            {
                gs.left = null;
            }
        }
    }

    public static void syncCommandBar()
    {
        GameScr gs = GameScr.gI();
        if (gs == null || !GameScr.isPaintFlySwordUi)
        {
            return;
        }
        __TabState s = _S;
        if (s.cmdSacrifice == null)
        {
            s.cmdSacrifice = new Command("Hiến Tế", s.listener, ACT_CMD_SACRIFICE, null);
        }
        if (s.cmdUseSkin == null)
        {
            s.cmdUseSkin = new Command("Sử dụng", s.listener, ACT_CMD_USE_SKIN, null);
        }

        gs.right = gs.cmdCloseAll;
        gs.center = null;
        if (s.mode == MODE_CULTIVATE)
        {
            gs.left = s.cmdSacrifice;
        }
        else if (s.mode == MODE_SKIN_BOX)
        {
            gs.left = s.cmdUseSkin;
        }
        else
        {
            gs.left = null;
        }
    }

    // =========================================================================
    // NHẬN GÓI TIN TỪ SERVER (CMD -124, FEATURE 13, ACTION 4 & 6)
    // =========================================================================
    public static void onMessage(sbyte action, Message msg)
    {
        try
        {
            myReader r = msg.reader();
            __TabState s = _S;
            if (action == 4)
            {
                bool openPanel = r.readBoolean();
                s.equippedTier = r.readByte();
                s.curKiemY = r.readInt();
                s.maxKiemY = System.Math.Max(1, r.readInt());
                s.efficiencyPct = r.readShort();
                s.swordName = r.readUTF();
                s.realmName = r.readUTF();
                int wlCount = r.readShort();
                s.whitelistPts.Clear();
                for (int i = 0; i < wlCount; i++)
                {
                    int itemId = r.readShort();
                    int unitPts = r.readInt();
                    s.whitelistPts[itemId] = unitPts;
                }
                string toast = r.readUTF();

                // Luôn dọn khay sau mỗi lần mở mới hoặc sau khi server vừa xử lý xong hiến tế
                s.tray.Clear();
                s.bagScrollY = 0;

                if (openPanel)
                {
                    int pw, ph;
                    GetPopupDimensions(MODE_CULTIVATE, out pw, out ph);
                    GameScr gs = GameScr.gI();
                    if (gs != null)
                    {
                        gs.doFlySwordUi(pw, ph);
                    }
                    s.mode = MODE_CULTIVATE;
                    s.cultivateTab = 0;
                    syncCommandBar();
                }
                else if (GameScr.isPaintFlySwordUi && s.mode == MODE_CULTIVATE)
                {
                    syncCommandBar();
                }

                if (!string.IsNullOrEmpty(toast))
                {
                    Sound.play(Sound.MBClick, 0.5f);
                    GameCanvas.startOKDlg(toast);
                }
            }
            else if (action == 6)
            {
                bool openPanel = r.readBoolean();
                s.skinEquippedTier = r.readByte();
                s.skinActiveTier = r.readByte();
                s.skinUnlockedMax = r.readByte();
                int formCount = r.readUnsignedByte();
                s.skinForms = new SkinFormInfo[formCount];
                for (int i = 0; i < formCount; i++)
                {
                    SkinFormInfo fi = new SkinFormInfo();
                    fi.tier = i;
                    fi.itemId = r.readShort();
                    fi.iconId = r.readShort();
                    fi.name = r.readUTF();
                    fi.realmName = r.readUTF();
                    s.skinForms[i] = fi;
                }

                if (openPanel)
                {
                    int pw, ph;
                    GetPopupDimensions(MODE_SKIN_BOX, out pw, out ph);
                    GameScr gs = GameScr.gI();
                    if (gs != null)
                    {
                        gs.doFlySwordUi(pw, ph);
                    }
                    s.mode = MODE_SKIN_BOX;
                    s.skinScrollY = 0;
                    s.selectedSkinTier = (s.skinActiveTier >= 0) ? s.skinActiveTier : System.Math.Max(0, s.skinEquippedTier);
                    if (s.selectedSkinTier > s.skinUnlockedMax && s.skinUnlockedMax >= 0)
                    {
                        s.selectedSkinTier = s.skinUnlockedMax;
                    }
                    syncCommandBar();
                }
                else if (GameScr.isPaintFlySwordUi && s.mode == MODE_SKIN_BOX)
                {
                    if (s.selectedSkinTier > s.skinUnlockedMax && s.skinUnlockedMax >= 0)
                    {
                        s.selectedSkinTier = s.skinUnlockedMax;
                    }
                    syncCommandBar();
                }
            }
        }
        catch (Exception ex)
        {
            Out.println("FlySwordUi.onMessage: " + ex.Message);
        }
    }

    private static void GetPopupDimensions(int mode, out int pw, out int ph)
    {
        if (GameCanvas.isPortraitUI())
        {
            pw = System.Math.Min(248, GameCanvas.getVisibleWidth() - 8);
            ph = (mode == MODE_CULTIVATE) ? 248 : 228;
        }
        else
        {
            pw = (mode == MODE_CULTIVATE) ? 244 : 254;
            ph = (mode == MODE_CULTIVATE) ? 216 : 206;
        }
    }

    private static long ComputeProjectedGain()
    {
        __TabState s = _S;
        long total = 0L;
        for (int i = 0; i < s.tray.Count; i++)
        {
            TrayEntry te = s.tray[i];
            total += (long)te.qty * (long)te.unitPts;
        }
        return total;
    }

    private static int GetTrayReservedQtyForBag(int bagIndex)
    {
        __TabState s = _S;
        int sum = 0;
        for (int i = 0; i < s.tray.Count; i++)
        {
            if (s.tray[i].bagIndex == bagIndex)
            {
                sum += s.tray[i].qty;
            }
        }
        return sum;
    }

    private static string FormatNum(long n)
    {
        return n.ToString("#,0").Replace(',', '.');
    }

    // =========================================================================
    // VẼ GIAO DIỆN
    // =========================================================================
    public static void paint(mGraphics g)
    {
        if (!GameScr.isPaintFlySwordUi)
        {
            return;
        }
        __TabState s = _S;
        if (s.mode == MODE_CULTIVATE)
        {
            PaintCultivate(g, s);
        }
        else if (s.mode == MODE_SKIN_BOX)
        {
            PaintSkinBox(g, s);
        }
    }

    private static void PaintCultivate(mGraphics g, __TabState s)
    {
        int px = GameScr.popupX;
        int py = GameScr.popupY;
        int pw = GameScr.popupW;
        int ph = GameScr.popupH;

        GameScr.resetTranslate(g);
        GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
        GameScr.paintTitle2(g, "TẾ LUYỆN KIẾM Ý", px + pw / 2, py);

        // 2 Tab chuyển đổi giống Nâng Cấp Đồ: [Tế Luyện] | [Hành Trang]
        int tabX = px + 8;
        int tabY = py + 10;
        int tabGap = 6;
        int tabW = (pw - 16 - tabGap) / 2;
        int tabH = 20;
        PhucLoi.PaintOcdTabBtn(g, "Tế Luyện", tabX, tabY, tabW, tabH, s.cultivateTab == 0);
        PhucLoi.PaintOcdTabBtn(g, "Hành Trang", tabX + tabW + tabGap, tabY, tabW, tabH, s.cultivateTab == 1);

        int contentX = px + 8;
        int contentY = tabY + tabH + 6;
        int contentW = pw - 16;
        int contentBottom = py + ph - 7;

        if (s.cultivateTab == 0)
        {
            PaintCultivateMainTab(g, s, contentX, contentY, contentW, contentBottom);
        }
        else
        {
            PaintCultivateBagTab(g, s, contentX, contentY, contentW, contentBottom);
        }
    }

    private static void PaintCultivateMainTab(mGraphics g, __TabState s, int cx, int cy, int cw, int bottomY)
    {
        // 1. Ô duy nhất trên cùng hiển thị Phi Kiếm đang mặc
        int slotSz = 30;
        int slotX = cx + (cw - slotSz) / 2;
        int slotY = cy;
        Paint.PaintObsidianSlot(g, slotX, slotY, slotSz, slotSz, true, false, 5);

        int swordIconId = (s.equippedTier >= 0) ? (32038 + s.equippedTier) : -1;
        Item eqItem = (Char.getMyChar() != null && Char.getMyChar().arrItemBody != null && Char.getMyChar().arrItemBody.Length > 33)
            ? Char.getMyChar().arrItemBody[33]
            : null;
        if (eqItem != null && eqItem.template != null)
        {
            swordIconId = eqItem.template.iconID;
        }
        if (swordIconId > 0)
        {
            SmallImage.drawSmallImage(g, swordIconId, slotX + slotSz / 2, slotY + slotSz / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            if (s.equippedTier >= 0)
            {
                mFont.number_yellow.drawString(g, "+" + s.equippedTier, slotX + slotSz - 2, slotY + slotSz - 10, mFont.RIGHT);
            }
        }

        // Tên Phi Kiếm + Hiệu suất cảnh giới ngay dưới ô kiếm
        int nameY = slotY + slotSz + 3;
        string titleLine = (s.equippedTier >= 0)
            ? (s.swordName + " (+" + s.equippedTier + ") - " + s.efficiencyPct + "%")
            : "Chưa trang bị Phi Kiếm";
        mFont.tahoma_7b_yellow.drawString(g, titleLine, cx + cw / 2, nameY, mFont.CENTER);

        // 2. Thanh EXP Kiếm Ý (xanh lá = hiện có, vàng sáng = dự kiến tăng thêm từ khay)
        int barW = System.Math.Min(cw - 12, 186);
        int barH = 10;
        int barX = cx + (cw - barW) / 2;
        int barY = nameY + 13;

        long projectedGain = ComputeProjectedGain();
        int cur = System.Math.Max(0, System.Math.Min(s.maxKiemY, s.curKiemY));
        long afterTotal = System.Math.Min((long)s.maxKiemY, (long)cur + projectedGain);

        g.setColor(0x0E1522);
        g.fillRect(barX - 1, barY - 1, barW + 2, barH + 2);
        g.setColor(0x1E2B42);
        g.fillRect(barX, barY, barW, barH);

        int curW = (int)(((long)cur * barW) / s.maxKiemY);
        int projW = (int)((afterTotal * barW) / s.maxKiemY) - curW;
        if (curW > 0)
        {
            g.setColor(0x22C55E);
            g.fillRect(barX, barY, curW, barH);
        }
        if (projW > 0)
        {
            g.setColor(0xF5C542);
            g.fillRect(barX + curW, barY, projW, barH);
        }
        g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
        g.drawRect(barX - 1, barY - 1, barW + 1, barH + 1);

        // 3. Dòng số EXP dạng xxxxx / 1.000.000
        int expTextY = barY + barH + 3;
        string expStr = FormatNum(cur) + " / " + FormatNum(s.maxKiemY);
        mFont.tahoma_7_white.drawString(g, expStr, cx + cw / 2, expTextY, mFont.CENTER);

        // 4. Dòng tổng EXP dự kiến nhận được khi hiến tế toàn bộ đồ trong khay
        int projTextY = expTextY + 11;
        if (projectedGain > 0L)
        {
            string projLine = "Dự kiến nhận: +" + FormatNum(projectedGain) + " Kiếm Ý";
            if ((long)cur + projectedGain >= (long)s.maxKiemY)
            {
                projLine += " (Đầy)";
            }
            mFont.tahoma_7b_green.drawString(g, projLine, cx + cw / 2, projTextY, mFont.CENTER);
        }
        else
        {
            mFont.tahoma_7_grey.drawString(g, "Qua tab Hành Trang để chọn nguyên liệu", cx + cw / 2, projTextY, mFont.CENTER);
        }

        // 5. Khay các ô vật phẩm hiến tế (6 cột x 3 hàng = 18 ô)
        int gridTopY = projTextY + 13;
        int cols = 6;
        int rows = 3;
        int availH = System.Math.Max(66, bottomY - gridTopY);
        int cellByW = (cw - 6) / cols;
        int cellByH = (availH - 6) / rows;
        int cell = System.Math.Max(22, System.Math.Min(30, System.Math.Min(cellByW, cellByH)));
        int gridW = cols * cell;
        int gridH = rows * cell;
        int gridX = cx + (cw - gridW) / 2;

        Paint.PaintObsidianSubBox(g, gridX - 2, gridTopY - 2, gridW + 4, gridH + 4, 5, false);

        for (int i = 0; i < TRAY_MAX_SLOTS; i++)
        {
            int r = i / cols;
            int c = i % cols;
            int sx = gridX + c * cell;
            int sy = gridTopY + r * cell;
            bool filled = i < s.tray.Count;
            Paint.PaintObsidianSlot(g, sx + 1, sy + 1, cell - 2, cell - 2, false, filled, 4);
            if (filled)
            {
                TrayEntry te = s.tray[i];
                SmallImage.drawSmallImage(g, te.iconId, sx + cell / 2, sy + cell / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                mFont.number_yellow.drawString(g, te.qty.ToString(), sx + cell - 2, sy + cell - 10, mFont.RIGHT);
            }
        }
    }

    private static void PaintCultivateBagTab(mGraphics g, __TabState s, int cx, int cy, int cw, int bottomY)
    {
        long projectedGain = ComputeProjectedGain();
        string infoLine = (s.tray.Count > 0)
            ? ("Khay: " + s.tray.Count + "/" + TRAY_MAX_SLOTS + " ô | Dự kiến: +" + FormatNum(projectedGain) + "đ")
            : "Chạm nguyên liệu sáng để nhập SL cho vào khay";
        (s.tray.Count > 0 ? mFont.tahoma_7b_green : mFont.tahoma_7_yellow).drawString(g, infoLine, cx + cw / 2, cy, mFont.CENTER);

        int listY = cy + 13;
        int listH = System.Math.Max(70, bottomY - listY);
        Paint.PaintObsidianSubBox(g, cx, listY, cw, listH, 5, false);

        Item[] bag = (Char.getMyChar() != null) ? Char.getMyChar().arrItemBag : null;
        if (bag == null || bag.Length == 0)
        {
            mFont.tahoma_7_grey.drawString(g, "Hành trang trống", cx + cw / 2, listY + listH / 2 - 5, mFont.CENTER);
            return;
        }

        int cols = 6;
        int innerW = cw - 6;
        int cell = System.Math.Max(24, System.Math.Min(32, innerW / cols));
        int gridW = cols * cell;
        int gridX = cx + (cw - gridW) / 2;
        int padTop = listY + 3;
        int clipH = listH - 6;

        g.setClip(cx + 2, padTop, cw - 4, clipH);

        for (int i = 0; i < bag.Length; i++)
        {
            int r = i / cols;
            int c = i % cols;
            int sx = gridX + c * cell;
            int sy = padTop + r * cell - s.bagScrollY;
            if (sy + cell < padTop || sy > padTop + clipH)
            {
                continue;
            }
            Item it = bag[i];
            int unitPts = 0;
            int avail = 0;
            bool eligible = false;
            if (it != null && it.template != null)
            {
                avail = it.quantity - GetTrayReservedQtyForBag(i);
                if (avail > 0 && s.whitelistPts.TryGetValue(it.template.id, out unitPts) && unitPts > 0)
                {
                    eligible = true;
                }
            }

            Paint.PaintObsidianSlot(g, sx + 1, sy + 1, cell - 2, cell - 2, false, eligible, 4);
            if (it != null && it.template != null && avail > 0)
            {
                SmallImage.drawSmallImage(g, it.template.iconID, sx + cell / 2, sy + cell / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                if (!eligible)
                {
                    // Làm mờ nhẹ các món không dùng để tế luyện
                    g.setColor(0x000000, 0.55f);
                    g.fillRect(sx + 2, sy + 2, cell - 4, cell - 4);
                }
                else
                {
                    g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
                    g.drawRect(sx + 1, sy + 1, cell - 3, cell - 3);
                }
                if (avail > 1)
                {
                    mFont.number_yellow.drawString(g, avail.ToString(), sx + cell - 2, sy + cell - 10, mFont.RIGHT);
                }
            }
        }

        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    }

    private static void PaintSkinBox(mGraphics g, __TabState s)
    {
        int px = GameScr.popupX;
        int py = GameScr.popupY;
        int pw = GameScr.popupW;
        int ph = GameScr.popupH;

        GameScr.resetTranslate(g);
        GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
        GameScr.paintTitle2(g, "NGOẠI HÌNH PHI KIẾM", px + pw / 2, py);

        int cx = px + 8;
        int cy = py + 12;
        int cw = pw - 16;

        int unlockedCount = (s.skinUnlockedMax >= 0 && s.skinForms != null)
            ? System.Math.Min(s.skinUnlockedMax + 1, s.skinForms.Length)
            : 0;

        string subHeader = "Đã mở khóa: " + unlockedCount + "/17 hình thái";
        mFont.tahoma_7_yellow.drawString(g, subHeader, cx + cw / 2, cy, mFont.CENTER);

        // Khung thông tin chi tiết ở đáy popup
        int footerH = 38;
        int footerY = py + ph - 7 - footerH;
        int gridTopY = cy + 14;
        int gridBoxH = System.Math.Max(72, footerY - 5 - gridTopY);

        Paint.PaintObsidianSubBox(g, cx, gridTopY, cw, gridBoxH, 5, false);

        if (unlockedCount <= 0)
        {
            mFont.tahoma_7_grey.drawString(g, "Chưa mở khóa hình thái nào", cx + cw / 2, gridTopY + gridBoxH / 2 - 5, mFont.CENTER);
        }
        else
        {
            int cols = 6;
            int innerW = cw - 8;
            int cell = System.Math.Max(28, System.Math.Min(36, innerW / cols));
            int gridW = cols * cell;
            int gridX = cx + (cw - gridW) / 2;
            int padTop = gridTopY + 4;
            int clipH = gridBoxH - 8;

            g.setClip(cx + 2, padTop, cw - 4, clipH);
            for (int t = 0; t < unlockedCount; t++)
            {
                SkinFormInfo fi = s.skinForms[t];
                int r = t / cols;
                int c = t % cols;
                int sx = gridX + c * cell;
                int sy = padTop + r * cell - s.skinScrollY;
                if (sy + cell < padTop || sy > padTop + clipH)
                {
                    continue;
                }
                bool isEquippedSkin = (t == s.skinActiveTier);
                bool isSelected = (t == s.selectedSkinTier);

                Paint.PaintObsidianSlot(g, sx + 1, sy + 1, cell - 2, cell - 2, false, isEquippedSkin, 4);
                SmallImage.drawSmallImage(g, fi.iconId, sx + cell / 2, sy + cell / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);

                // Dấu hiệu đang mặc rõ ràng: viền xanh ngọc + huy hiệu [✓] xanh lá góc trên trái
                if (isEquippedSkin)
                {
                    g.setColor(0x22C55E);
                    g.drawRect(sx + 1, sy + 1, cell - 3, cell - 3);
                    g.fillRect(sx + 2, sy + 2, 10, 9);
                    mFont.tahoma_7b_white.drawString(g, "V", sx + 7, sy + 1, mFont.CENTER);
                }
                mFont.number_yellow.drawString(g, "+" + t, sx + cell - 2, sy + cell - 10, mFont.RIGHT);

                if (isSelected)
                {
                    Paint.PaintObsidianSlotFocus(g, sx + 1, sy + 1, cell - 2, cell - 2, 4);
                }
            }
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        }

        // Hộp chi tiết hình thái đang chọn
        Paint.PaintObsidianSubBox(g, cx, footerY, cw, footerH, 5, true);
        if (unlockedCount > 0 && s.selectedSkinTier >= 0 && s.selectedSkinTier < unlockedCount)
        {
            SkinFormInfo sel = s.skinForms[s.selectedSkinTier];
            string line1 = sel.name + " (+" + sel.tier + ") • " + sel.realmName;
            bool isActive = (sel.tier == s.skinActiveTier);
            mFont.tahoma_7b_yellow.drawString(g, line1, cx + cw / 2, footerY + 6, mFont.CENTER);
            if (isActive)
            {
                mFont.tahoma_7b_green.drawString(g, "Đang mặc ngoại hình này", cx + cw / 2, footerY + 20, mFont.CENTER);
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "Bấm [Sử dụng] để đổi (giữ nguyên chỉ số)", cx + cw / 2, footerY + 20, mFont.CENTER);
            }
        }
    }

    // =========================================================================
    // XỬ LÝ CẢM ỨNG & PHÍM
    // =========================================================================
    public static void updateKey()
    {
        if (!GameScr.isPaintFlySwordUi)
        {
            return;
        }
        syncCommandBar();
        if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
        {
            _S.touchDragging = false;
            return;
        }

        __TabState s = _S;
        int px = GameScr.popupX;
        int py = GameScr.popupY;
        int pw = GameScr.popupW;
        int ph = GameScr.popupH;

        if (GameCanvas.isPointerDown && !s.touchDragging)
        {
            if (PhucLoi.IsPointIn(px, py, pw, ph, GameCanvas.px, GameCanvas.py))
            {
                s.touchDragging = true;
                s.touchDownX = GameCanvas.px;
                s.touchDownY = GameCanvas.py;
                s.touchLastY = GameCanvas.py;
                s.touchMoved = false;
            }
        }

        if (s.touchDragging && GameCanvas.isPointerDown)
        {
            int dy = GameCanvas.py - s.touchLastY;
            if (System.Math.Abs(GameCanvas.py - s.touchDownY) > 6 || System.Math.Abs(GameCanvas.px - s.touchDownX) > 6)
            {
                s.touchMoved = true;
            }
            if (s.touchMoved && dy != 0)
            {
                if (s.mode == MODE_CULTIVATE && s.cultivateTab == 1)
                {
                    s.bagScrollY = ClampBagScroll(s, s.bagScrollY - dy, pw, ph);
                }
                else if (s.mode == MODE_SKIN_BOX)
                {
                    s.skinScrollY = ClampSkinScroll(s, s.skinScrollY - dy, pw, ph);
                }
            }
            s.touchLastY = GameCanvas.py;
        }

        if (GameCanvas.isPointerJustRelease)
        {
            bool wasTap = s.touchDragging && !s.touchMoved && GameCanvas.isPointerClick;
            int tx = GameCanvas.px;
            int ty = GameCanvas.py;
            s.touchDragging = false;
            s.touchMoved = false;

            if (wasTap && PhucLoi.IsPointIn(px, py, pw, ph, tx, ty))
            {
                GameCanvas.isPointerClick = false;
                GameCanvas.isPointerJustRelease = false;
                if (s.mode == MODE_CULTIVATE)
                {
                    HandleCultivateTap(s, tx, ty, px, py, pw, ph);
                }
                else if (s.mode == MODE_SKIN_BOX)
                {
                    HandleSkinBoxTap(s, tx, ty, px, py, pw, ph);
                }
            }
        }
    }

    private static int ClampBagScroll(__TabState s, int scrollY, int pw, int ph)
    {
        Item[] bag = (Char.getMyChar() != null) ? Char.getMyChar().arrItemBag : null;
        if (bag == null || bag.Length == 0) return 0;
        int cw = pw - 16;
        int cols = 6;
        int cell = System.Math.Max(24, System.Math.Min(32, (cw - 6) / cols));
        int rows = (bag.Length + cols - 1) / cols;
        int totalH = rows * cell;
        int listH = System.Math.Max(70, (ph - 7) - (10 + 20 + 6 + 13) - 6);
        int maxScroll = System.Math.Max(0, totalH - listH);
        return (scrollY < 0) ? 0 : ((scrollY > maxScroll) ? maxScroll : scrollY);
    }

    private static int ClampSkinScroll(__TabState s, int scrollY, int pw, int ph)
    {
        int unlockedCount = (s.skinUnlockedMax >= 0 && s.skinForms != null)
            ? System.Math.Min(s.skinUnlockedMax + 1, s.skinForms.Length)
            : 0;
        if (unlockedCount <= 0) return 0;
        int cw = pw - 16;
        int cols = 6;
        int cell = System.Math.Max(28, System.Math.Min(36, (cw - 8) / cols));
        int rows = (unlockedCount + cols - 1) / cols;
        int totalH = rows * cell;
        int gridH = System.Math.Max(72, (ph - 7 - 38 - 5) - (12 + 14) - 8);
        int maxScroll = System.Math.Max(0, totalH - gridH);
        return (scrollY < 0) ? 0 : ((scrollY > maxScroll) ? maxScroll : scrollY);
    }

    private static void HandleCultivateTap(__TabState s, int tx, int ty, int px, int py, int pw, int ph)
    {
        int tabX = px + 8;
        int tabY = py + 10;
        int tabGap = 6;
        int tabW = (pw - 16 - tabGap) / 2;
        int tabH = 20;

        if (PhucLoi.IsPointIn(tabX, tabY, tabW, tabH, tx, ty))
        {
            if (s.cultivateTab != 0)
            {
                Sound.play(Sound.MBClick, 0.5f);
                s.cultivateTab = 0;
            }
            return;
        }
        if (PhucLoi.IsPointIn(tabX + tabW + tabGap, tabY, tabW, tabH, tx, ty))
        {
            if (s.cultivateTab != 1)
            {
                Sound.play(Sound.MBClick, 0.5f);
                s.cultivateTab = 1;
            }
            return;
        }

        int cx = px + 8;
        int cy = tabY + tabH + 6;
        int cw = pw - 16;
        int bottomY = py + ph - 7;

        if (s.cultivateTab == 0)
        {
            // Chạm ô khay -> lấy vật phẩm đó ra khỏi khay
            int slotSz = 30;
            int gridTopY = cy + slotSz + 3 + 13 + 10 + 3 + 11 + 13;
            int cols = 6;
            int rows = 3;
            int availH = System.Math.Max(66, bottomY - gridTopY);
            int cell = System.Math.Max(22, System.Math.Min(30, System.Math.Min((cw - 6) / cols, (availH - 6) / rows)));
            int gridW = cols * cell;
            int gridH = rows * cell;
            int gridX = cx + (cw - gridW) / 2;

            if (PhucLoi.IsPointIn(gridX, gridTopY, gridW, gridH, tx, ty))
            {
                int col = (tx - gridX) / cell;
                int row = (ty - gridTopY) / cell;
                int idx = row * cols + col;
                if (idx >= 0 && idx < s.tray.Count)
                {
                    Sound.play(Sound.MBClick, 0.5f);
                    s.tray.RemoveAt(idx);
                }
            }
        }
        else
        {
            // Tab Hành Trang -> chạm vật phẩm để nhập số lượng bỏ vào khay
            int listY = cy + 13;
            int listH = System.Math.Max(70, bottomY - listY);
            int padTop = listY + 3;
            int clipH = listH - 6;
            if (!PhucLoi.IsPointIn(cx + 2, padTop, cw - 4, clipH, tx, ty))
            {
                return;
            }

            Item[] bag = (Char.getMyChar() != null) ? Char.getMyChar().arrItemBag : null;
            if (bag == null || bag.Length == 0) return;

            int cols = 6;
            int cell = System.Math.Max(24, System.Math.Min(32, (cw - 6) / cols));
            int gridW = cols * cell;
            int gridX = cx + (cw - gridW) / 2;
            if (tx < gridX || tx >= gridX + gridW) return;

            int col = (tx - gridX) / cell;
            int row = (ty - padTop + s.bagScrollY) / cell;
            int idx = row * cols + col;
            if (idx < 0 || idx >= bag.Length) return;

            Item it = bag[idx];
            if (it == null || it.template == null) return;

            int avail = it.quantity - GetTrayReservedQtyForBag(idx);
            if (avail <= 0) return;

            int unitPts;
            if (!s.whitelistPts.TryGetValue(it.template.id, out unitPts) || unitPts <= 0)
            {
                Sound.play(Sound.MBClick, 0.5f);
                InfoMe.addInfo("Vật phẩm này không nằm trong danh sách tế luyện Kiếm Ý.", 20, mFont.tahoma_7_yellow);
                return;
            }

            // Kiểm tra khay đã đầy (trừ trường hợp gộp vào ô cùng bagIndex đã có sẵn)
            bool hasExistingSlot = false;
            for (int i = 0; i < s.tray.Count; i++)
            {
                if (s.tray[i].bagIndex == idx)
                {
                    hasExistingSlot = true;
                    break;
                }
            }
            if (!hasExistingSlot && s.tray.Count >= TRAY_MAX_SLOTS)
            {
                GameCanvas.startOKDlg("Khay hiến tế đã đầy (tối đa " + TRAY_MAX_SLOTS + " ô)!");
                return;
            }

            Sound.play(Sound.MBClick, 0.5f);
            s.pendingBagIdx = idx;
            s.pendingItemId = it.template.id;
            s.pendingMaxQty = avail;
            s.pendingUnitPts = unitPts;
            s.pendingItemName = it.template.name ?? ("ID " + it.template.id);
            s.pendingIconId = it.template.iconID;

            long remainNeed = (long)s.maxKiemY - (long)s.curKiemY - ComputeProjectedGain();
            int suggested = avail;
            if (remainNeed > 0L && unitPts > 0)
            {
                long neededUnits = (remainNeed + unitPts - 1L) / unitPts;
                if (neededUnits < suggested)
                {
                    suggested = (int)System.Math.Max(1L, neededUnits);
                }
            }

            string prompt = "Nhập SL " + s.pendingItemName + " (1.." + FormatNum(avail) + ", +" + FormatNum(unitPts) + "đ/cái)";
            Command ok = new Command(mResources.ACCEPT, s.listener, ACT_INPUT_QTY, null);
            GameCanvas.inputDlg.show(prompt, ok, TField.INPUT_TYPE_NUMERIC);
            GameCanvas.inputDlg.tfInput.setText(suggested.ToString());
            if (!Main.isPC)
            {
                GameCanvas.inputDlg.tfInput.setFocusWithKb(true);
            }
        }
    }

    private static void HandleSkinBoxTap(__TabState s, int tx, int ty, int px, int py, int pw, int ph)
    {
        int unlockedCount = (s.skinUnlockedMax >= 0 && s.skinForms != null)
            ? System.Math.Min(s.skinUnlockedMax + 1, s.skinForms.Length)
            : 0;
        if (unlockedCount <= 0) return;

        int cx = px + 8;
        int cy = py + 12;
        int cw = pw - 16;
        int footerH = 38;
        int footerY = py + ph - 7 - footerH;
        int gridTopY = cy + 14;
        int gridBoxH = System.Math.Max(72, footerY - 5 - gridTopY);
        int padTop = gridTopY + 4;
        int clipH = gridBoxH - 8;

        if (!PhucLoi.IsPointIn(cx + 2, padTop, cw - 4, clipH, tx, ty))
        {
            return;
        }

        int cols = 6;
        int cell = System.Math.Max(28, System.Math.Min(36, (cw - 8) / cols));
        int gridW = cols * cell;
        int gridX = cx + (cw - gridW) / 2;
        if (tx < gridX || tx >= gridX + gridW) return;

        int col = (tx - gridX) / cell;
        int row = (ty - padTop + s.skinScrollY) / cell;
        int idx = row * cols + col;
        if (idx >= 0 && idx < unlockedCount)
        {
            Sound.play(Sound.MBClick, 0.5f);
            s.selectedSkinTier = idx;
        }
    }

    // =========================================================================
    // XỬ LÝ NÚT F1 (HIẾN TẾ / SỬ DỤNG) & NHẬP SỐ LƯỢNG
    // =========================================================================
    public void perform(int idAction, object p)
    {
        __TabState s = _S;
        if (idAction == ACT_INPUT_QTY)
        {
            string raw = (GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput != null)
                ? (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Trim()
                : string.Empty;
            GameCanvas.endDlg();

            if (s.pendingBagIdx < 0 || s.pendingMaxQty <= 0)
            {
                return;
            }
            string clean = raw.Replace(".", string.Empty).Replace(",", string.Empty);
            int qty;
            if (!int.TryParse(clean, out qty) || qty < 1)
            {
                GameCanvas.startOKDlg("Vui lòng nhập số lượng hợp lệ từ 1 đến " + FormatNum(s.pendingMaxQty) + ".");
                return;
            }
            if (qty > s.pendingMaxQty)
            {
                qty = s.pendingMaxQty;
            }

            // Gộp vào ô có sẵn cùng bagIndex hoặc thêm ô mới
            TrayEntry existing = null;
            for (int i = 0; i < s.tray.Count; i++)
            {
                if (s.tray[i].bagIndex == s.pendingBagIdx)
                {
                    existing = s.tray[i];
                    break;
                }
            }
            if (existing != null)
            {
                existing.qty += qty;
            }
            else if (s.tray.Count < TRAY_MAX_SLOTS)
            {
                TrayEntry te = new TrayEntry();
                te.bagIndex = s.pendingBagIdx;
                te.itemId = s.pendingItemId;
                te.iconId = s.pendingIconId;
                te.name = s.pendingItemName;
                te.qty = qty;
                te.unitPts = s.pendingUnitPts;
                s.tray.Add(te);
            }
            s.pendingBagIdx = -1;
            Sound.play(Sound.MBClick, 0.5f);
        }
        else if (idAction == ACT_CMD_SACRIFICE)
        {
            if (s.mode != MODE_CULTIVATE)
            {
                return;
            }
            if (s.equippedTier < 0)
            {
                GameCanvas.startOKDlg("Bạn chưa trang bị Phi Kiếm ở ô Vũ Khí (Trang bị 3).");
                return;
            }
            if (s.curKiemY >= s.maxKiemY)
            {
                GameCanvas.startOKDlg("Kiếm Ý đã đầy 1.000.000 điểm! Hãy tiến hóa hoặc mở Bí Cảnh.");
                return;
            }
            if (s.tray.Count == 0)
            {
                s.cultivateTab = 1;
                GameCanvas.startOKDlg("Khay hiến tế đang trống! Hãy chọn nguyên liệu ở tab Hành Trang.");
                return;
            }
            int count = s.tray.Count;
            int[] bagIdxs = new int[count];
            int[] itemIds = new int[count];
            int[] qtys = new int[count];
            for (int i = 0; i < count; i++)
            {
                bagIdxs[i] = s.tray[i].bagIndex;
                itemIds[i] = s.tray[i].itemId;
                qtys[i] = s.tray[i].qty;
            }
            Sound.play(Sound.MBClick, 0.5f);
            Service.gI().sendFlySwordCultivateBatch(bagIdxs, itemIds, qtys);
        }
        else if (idAction == ACT_CMD_USE_SKIN)
        {
            if (s.mode != MODE_SKIN_BOX)
            {
                return;
            }
            int unlockedCount = (s.skinUnlockedMax >= 0 && s.skinForms != null)
                ? System.Math.Min(s.skinUnlockedMax + 1, s.skinForms.Length)
                : 0;
            if (s.selectedSkinTier < 0 || s.selectedSkinTier >= unlockedCount)
            {
                GameCanvas.startOKDlg("Hãy chọn một hình thái Phi Kiếm đã mở khóa.");
                return;
            }
            Sound.play(Sound.MBClick, 0.5f);
            Service.gI().sendFlySwordSkin((sbyte)s.selectedSkinTier);
        }
    }
}
