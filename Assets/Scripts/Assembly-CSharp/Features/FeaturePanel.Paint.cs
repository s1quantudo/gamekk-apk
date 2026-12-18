public partial class FeaturePanel
{

    private static void paintNativeUpgradeFeature(mGraphics g)
    {
        try
        {
            int rows = nativeRows();
            int cols = nativeColumns();
            int size = nativeIndexSize();
            int xstart = nativeXStart();
            int ystart = nativeYStart();
            int firstX, secondX, arrowX;
            getNativeTopSlotCoords(out firstX, out secondX, out arrowX);
            int topY = ystart - size - 3;

            GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
            GameScr.gI().paintTitle(g, nativeTitleText(), nativeHasTabs());

            FeaturePanelItem selectedItem = currentItem();
            FeaturePanelItem preview = buildNativePreviewItem(selectedItem);

            paintNativeKensitoSlot(g, selectedItem, firstX, topY);
            if (selectedItem != null && selectedItem.item != null)
            {
                mFont.tahoma_7_yellow.drawString(g, nativeLevelText(selectedItem.item), firstX - 5, topY + size / 2 - 5, mFont.RIGHT);
            }

            SmallImage.drawSmallImage(g, 942, arrowX, ystart - 15, 0, StaticObj.VCENTER_HCENTER);

            paintNativeKensitoSlot(g, preview, secondX, topY);
            if (preview != null && preview.item != null)
            {
                mFont.tahoma_7_yellow.drawString(g, nativeLevelText(preview.item), secondX + size + (GameCanvas.isPortraitUI() ? 6 : 10), topY + size / 2 - 5, mFont.LEFT);
            }

            if (selectedItem != null && selectedItem.item != null)
            {
                Paint.PaintObsidianSlotFocus(g, viewPreview ? secondX : firstX, topY, size, size, 4);
            }

            Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, cols * size + 2, rows * size + 2, 6);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Paint.PaintObsidianSlot(g, xstart + c * size + 1, ystart + r * size + 1, size - 2, size - 2, false, false, 4);
                }
            }

            int page = cols * rows;
            for (int i = 0; i < page; i++)
            {
                int idx = topIndex + i;
                if (idx >= items.size()) break;
                FeaturePanelItem it = (FeaturePanelItem)items.elementAt(idx);
                int cx = xstart + (i % cols) * size;
                int cy = ystart + (i / cols) * size;
                if (it != null && it.item != null)
                {
                    if (!it.item.isLock)
                    {
                        Paint.PaintObsidianSlot(g, cx + 1, cy + 1, size - 2, size - 2, false, true, 4);
                    }
                    GameScr.gI().paintItem(g, it.item, cx, cy, 0, 1);
                    Paint.PaintObsidianSlotBorder(g, cx + 1, cy + 1, size - 2, size - 2, !it.item.isLock, 4);
                    if (it.item.isLock)
                    {
                        Paint.PaintObsidianLockBadge(g, cx + 1, cy + 1);
                    }
                }
            }
            if (selected >= topIndex && selected < topIndex + page)
            {
                int local = selected - topIndex;
                int sx = xstart + (local % cols) * size;
                int sy = ystart + (local / cols) * size;
                Paint.PaintObsidianSlotFocus(g, sx + 1, sy + 1, size - 2, size - 2, 4);
            }
            if (items.size() <= 0)
            {
                mFont.tahoma_7_grey.drawString(g, "Không có vật phẩm", xstart + cols * size / 2, ystart + rows * size / 2, mFont.CENTER);
            }

            paintNativeFeatureHelp(g, xstart, ystart + rows * size + 5, selectedItem);

            FeaturePanelItem info = viewPreview ? preview : selectedItem;
            if (info != null && info.item != null)
            {
                GameScr.gI().setFeaturePanelItemInfo(info.item, infoX, infoY, infoW, infoH);
                GameScr.gI().paintItemInfo(g);
                GameScr.resetTranslate(g);
                g.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
            }
            else
            {
                GameScr.gI().setFeaturePanelItemInfo(null, 0, 0, 0, 0);
                GameScr.isPaintItemInfo = false;
                GameScr.resetTranslate(g);
                g.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
            }
        }
        catch (System.Exception ex)
        {
            Out.println("FeaturePanel.paintNativeUpgradeFeature " + ex.ToString());
        }
    }



    private static void paintNativeKensitoSlot(mGraphics g, FeaturePanelItem fp, int x, int y)
    {
        int size = nativeIndexSize();
        if (fp != null && fp.item != null)
        {
            Item item = fp.item;
            Paint.PaintObsidianSlot(g, x, y, size, size, false, !item.isLock, 4);
            GameScr.gI().paintItem(g, item, x, y, 0, 1);
            Paint.PaintObsidianSlotBorder(g, x, y, size, size, !item.isLock, 4);
            if (item.isLock)
            {
                Paint.PaintObsidianLockBadge(g, x, y);
            }
            return;
        }
        Paint.PaintObsidianSlot(g, x, y, size, size, false, false, 4);
    }

    private static void paintNativeFeatureHelp(mGraphics g, int x, int y, FeaturePanelItem selectedItem)
    {
        string[] notes = nativeHelpLines();
        for (int i = 0; i < notes.Length && i < 3; i++)
        {
            mFont font = (selectedItem == null || selectedItem.item == null) ? mFont.tahoma_7_white : mFont.tahoma_7_yellow;
            font.drawString(g, notes[i], x, y + i * 12, mFont.LEFT);
        }
    }
    private static void paintNativeSlot(mGraphics g, FeaturePanelItem fp, int x, int y, bool plusOne, bool focus)
    {
        int size = nativeIndexSize();
        if (fp == null || fp.item == null)
        {
            Paint.PaintObsidianSlot(g, x, y, size, size, focus, false, 4);
            return;
        }
        Paint.PaintObsidianSlot(g, x, y, size, size, false, !fp.item.isLock, 4);
        GameScr.gI().paintItem(g, fp.item, x, y, plusOne ? 1 : 0, 1);
        if (focus)
        {
            Paint.PaintObsidianSlotFocus(g, x, y, size, size, 4);
        }
        else
        {
            Paint.PaintObsidianSlotBorder(g, x, y, size, size, !fp.item.isLock, 4);
        }
        if (fp.item.isLock)
        {
            Paint.PaintObsidianLockBadge(g, x, y);
        }
    }

    private static void paintNativeGridItem(mGraphics g, FeaturePanelItem fp, int x, int y)
    {
        if (fp == null || fp.item == null) return;
        int size = nativeIndexSize();
        Item item = fp.item;
        if (!item.isLock)
        {
            Paint.PaintObsidianSlot(g, x + 1, y + 1, size - 2, size - 2, false, true, 4);
        }
        GameScr.gI().paintItem(g, item, x, y, 0, 1);
        Paint.PaintObsidianSlotBorder(g, x + 1, y + 1, size - 2, size - 2, !item.isLock, 4);
        if (item.isLock)
        {
            Paint.PaintObsidianLockBadge(g, x + 1, y + 1);
        }
        if (fp.quantity > 1)
        {
            mFont.number_yellow.drawString(g, fp.quantity + "", x + size - 1, y + size / 2 + 6, 1);
        }
    }

    private static void paintNativeNote(mGraphics g, int x, int y)
    {
        string[] notes = nativeHelpLines();
        for (int i = 0; i < notes.Length; i++)
        {
            mFont.tahoma_7_white.drawString(g, notes[i], x, y + i * 12, mFont.LEFT);
        }
    }

    private static string[] nativeHelpLines()
    {
        if (feature == FEATURE_KHAI_HOA)
        {
            if (tab == TAB_KHAI_HOA_NGUONG) return new string[] { "- Chọn trang bị đang mặc", "- Ô phải là ngưỡng/cấp kế tiếp", "- Bấm bắt đầu để thực hiện" };
            return new string[] { "- Chỉ chọn đồ đã mở ngưỡng", "- Ô phải là cấp khai hóa kế tiếp", "- Bấm bắt đầu để thực hiện" };
        }
        if (feature == FEATURE_PET) return new string[] { "- Chọn pet cần xử lý", "- Ô phải là cấp/chỉ số kế tiếp", "- Bấm bắt đầu để thực hiện" };
        if (feature == FEATURE_BI_KIP) return new string[] { "- Chọn bí kíp cần xử lý", "- Ô phải là cấp/chỉ số kế tiếp", "- Bấm bắt đầu để thực hiện" };
        if (feature == FEATURE_THAN_KHI) return new string[] { "- Chọn thần khí cần xử lý", "- Ô phải là cấp/chỉ số kế tiếp", "- Bấm bắt đầu để thực hiện" };
        return new string[] { "- Chọn vật phẩm bên dưới", "- Ô phải là cấp kế tiếp", "- Bấm bắt đầu để thực hiện" };
    }

    private static bool hitNativeTopSlot(int mx, int my)
    {
        if (!isNativeUpgradeFeature()) return false;
        int size = nativeIndexSize();
        int y = nativeTopSlotY();
        int firstX, secondX, arrowX;
        getNativeTopSlotCoords(out firstX, out secondX, out arrowX);
        if (mx >= firstX && mx <= firstX + size && my >= y && my <= y + size)
        {
            viewPreview = false;
            infoScroll = 0;
            return true;
        }
        if (mx >= secondX && mx <= secondX + size && my >= y && my <= y + size)
        {
            viewPreview = true;
            infoScroll = 0;
            return true;
        }
        return false;
    }

    private static void clearPreviewCache()
    {
        previewCache = null;
        previewCacheSelected = -9999;
    }

    private static FeaturePanelItem buildNativePreviewItem(FeaturePanelItem src)
    {
        if (src == null || src.item == null)
        {
            return null;
        }
        if (previewCache != null && previewCacheSelected == selected && previewCacheFeature == feature && previewCacheTab == tab)
        {
            return previewCache;
        }
        FeaturePanelItem output = new FeaturePanelItem();
        output.index = src.index;
        output.templateId = src.templateId;
        output.iconId = src.iconId;
        output.name = src.name;
        output.state = src.state;
        output.quantity = src.quantity;
        output.upgrade = src.upgrade;
        output.item = src.item.clone();
        output.item.isLock = src.item.isLock;
        output.item.expires = -1L;
        if (feature == FEATURE_KHAI_HOA)
        {
            previewKhaiHoa(output.item);
        }
        else if ((feature == FEATURE_BI_KIP && tab == TAB_BIKIP_CREATE) || (feature == FEATURE_THAN_KHI && (tab == TAB_THANKHI_ATTACK_CREATE || tab == TAB_THANKHI_DEFENSE_CREATE)))
        {
            output.desc = "Dự kiến tạo mới\nChỉ số sẽ random khi tạo thật.";
        }
        else
        {
            previewGenericUpgrade(output.item);
        }
        output.upgrade = output.item.upgrade;
        if (output.desc == null || output.desc.Length == 0) output.desc = "Dự kiến sau nâng\n" + nativeLevelText(output.item);
        previewCache = output;
        previewCacheSelected = selected;
        previewCacheFeature = feature;
        previewCacheTab = tab;
        return previewCache;
    }


    private static void previewGenericUpgrade(Item item)
    {
        if (item == null) return;
        item.upgrade += 1;
        if (item.options == null) return;
        for (int i = 0; i < item.options.size(); i++)
        {
            ItemOption op = (ItemOption)item.options.elementAt(i);
            if (op == null || op.optionTemplate == null) continue;
            int id = op.optionTemplate.id;
            if (id == 85) op.param += 1;
            else if (isPowerPreviewOption(id)) op.param += global::System.Math.Max(1, op.param / 10);
        }
    }

    private static void previewKhaiHoa(Item item)
    {
        if (item == null) return;
        if (tab == TAB_KHAI_HOA_NGUONG)
        {
            ItemOption nguong = findOption(item, 207);
            if (nguong == null) addOption(item, 207, 1);
            else nguong.param += 1;
        }
        else
        {
            ItemOption cap = findOption(item, 208);
            if (cap == null) addOption(item, 208, 1);
            else cap.param += 1;
            increasePreviewPower(item);
        }
    }

    private static void increasePreviewPower(Item item)
    {
        if (item == null || item.options == null) return;
        for (int i = 0; i < item.options.size(); i++)
        {
            ItemOption op = (ItemOption)item.options.elementAt(i);
            if (op == null || op.optionTemplate == null) continue;
            int id = op.optionTemplate.id;
            if (id == 207 || id == 208 || id == 85) continue;
            if (isPowerPreviewOption(id)) op.param += global::System.Math.Max(1, op.param / 10);
        }
    }

    private static bool isPowerPreviewOption(int id)
    {
        return id == 6 || id == 7 || id == 8 || id == 9 || id == 10 || id == 11 || id == 12 || id == 13 || id == 14 || id == 15
            || id == 16 || id == 17 || id == 18 || id == 19 || id == 20 || id == 21 || id == 22 || id == 23 || id == 24 || id == 25 || id == 26
            || id == 73 || id == 79 || id == 80 || id == 81 || id == 82 || id == 83 || id == 84 || id == 86 || id == 87 || id == 88
            || id == 89 || id == 90 || id == 91 || id == 92 || id == 93 || id == 94 || id == 95 || id == 96 || id == 97 || id == 98 || id == 100
            || id == 115 || id == 116 || id == 118 || id == 121 || id == 128;
    }

    private static ItemOption findOption(Item item, int id)
    {
        if (item == null || item.options == null) return null;
        for (int i = 0; i < item.options.size(); i++)
        {
            ItemOption op = (ItemOption)item.options.elementAt(i);
            if (op != null && op.optionTemplate != null && op.optionTemplate.id == id) return op;
        }
        return null;
    }

    private static void addOption(Item item, int id, int param)
    {
        try
        {
            if (GameScr.iOptionTemplates == null || id < 0 || id >= GameScr.iOptionTemplates.Length || GameScr.iOptionTemplates[id] == null) return;
            if (item.options == null) item.options = new MyVector();
            item.options.addElement(new ItemOption(id, param));
        }
        catch (global::System.Exception)
        {
        }
    }

    private static string nativeLevelText(Item item)
    {
        if (item == null) return string.Empty;
        if (feature == FEATURE_KHAI_HOA)
        {
            int id = (tab == TAB_KHAI_HOA_NGUONG) ? 207 : 208;
            ItemOption op = findOption(item, id);
            return (tab == TAB_KHAI_HOA_NGUONG ? "Ngưỡng " : "Cấp ") + ((op == null) ? 0 : op.param);
        }
        if (item.upgrade > 0 || feature == FEATURE_BI_KIP || feature == FEATURE_THAN_KHI || feature == FEATURE_PET) return "(+" + item.upgrade + ")";
        return string.Empty;
    }

    private static void paintKhaiHoa(mGraphics g)
    {
        paintMiniTabs(g, "Thăng ngưỡng", "Thăng cấp", tab == TAB_KHAI_HOA_NGUONG);
        FeaturePanelItem it = currentItem();

        paintPanel(g, listX, listY, listW, listH, 2362385, 10066329);
        mFont.tahoma_7b_yellow.drawString(g, (tab == TAB_KHAI_HOA_NGUONG) ? "Chọn trang bị khai hóa" : "Chọn đồ khai hóa", listX + listW / 2, listY + 5, 2);

        int topY = listY + 20;
        int centerX = listX + listW / 2;
        paintSlotBox(g, centerX - 48, topY, 30, 30, it, it != null);
        paintArrow(g, centerX - 8, topY + 15, 22);
        paintResultBox(g, centerX + 24, topY, 30, 30, it);

        int gridCell = 32;
        int gridCols = 4;
        int gridRows = 3;
        int gridY = listY + 60;
        int gridX = listX + (listW - gridCols * gridCell) / 2;
        if (gridX < listX + 6) gridX = listX + 6;
        for (int i = 0; i < gridCols * gridRows; i++)
        {
            int idx = topIndex + i;
            FeaturePanelItem slotItem = (idx >= 0 && idx < items.size()) ? (FeaturePanelItem)items.elementAt(idx) : null;
            int cx = gridX + (i % gridCols) * gridCell;
            int cy = gridY + (i / gridCols) * gridCell;
            paintSlotBox(g, cx + 1, cy + 1, 28, 28, slotItem, slotItem != null && idx == selected);
        }

        paintInfoCard(g, infoX, infoY, infoW, infoH, it, 18);
    }

    private static void paintBiKip(mGraphics g)
    {
        if (feature == FEATURE_PET)
        {
            paintMiniTabs(g, "Luyện", "Nâng cấp", tab == TAB_PET_TRAIN);
            paintPanel(g, listX, listY, listW, listH, 5253130, 15159040);
            mFont.tahoma_7b_yellow.drawString(g, (tab == TAB_PET_TRAIN) ? "Pet Boru luyện chỉ số" : "Pet Boru nâng cấp", listX + listW / 2, listY + 5, 2);
            paintListRows(g, listX + 4, listY + 19, listW - 8, listH - 23, 26, 18);
            paintInfoCard(g, infoX, infoY, infoW, infoH, currentItem(), 13);
            return;
        }
        if (feature == FEATURE_THAN_KHI)
        {
            if (tab == TAB_THANKHI_ATTACK_CREATE)
            {
                paintMiniTabs(g, "Tạo công", "Tạo thủ", true);
            }
            else if (tab == TAB_THANKHI_DEFENSE_CREATE)
            {
                paintMiniTabs(g, "Tạo công", "Tạo thủ", false);
            }
            else
            {
                paintMiniTabs(g, "Tạo thủ", "Nâng cấp", false);
            }
            paintPanel(g, listX, listY, listW, listH, 5253130, 15159040);
            string listTitle = (tab == TAB_THANKHI_ATTACK_CREATE) ? "Thần khí tấn công" : ((tab == TAB_THANKHI_DEFENSE_CREATE) ? "Thần khí phòng thủ" : "Thần khí trong túi");
            mFont.tahoma_7b_yellow.drawString(g, listTitle, listX + listW / 2, listY + 5, 2);
            paintListRows(g, listX + 4, listY + 19, listW - 8, listH - 23, 26, 18);
            paintInfoCard(g, infoX, infoY, infoW, infoH, currentItem(), 13);
            return;
        }
        paintMiniTabs(g, "Chế tạo", "Nâng cấp", tab == TAB_BIKIP_CREATE);
        paintPanel(g, listX, listY, listW, listH, 5253130, 15159040);
        mFont.tahoma_7b_yellow.drawString(g, (tab == TAB_BIKIP_CREATE) ? "Danh sách bí kíp" : "Bí kíp trong túi", listX + listW / 2, listY + 5, 2);
        paintListRows(g, listX + 4, listY + 19, listW - 8, listH - 23, 26, 18);
        paintInfoCard(g, infoX, infoY, infoW, infoH, currentItem(), 13);
    }

    private static void paintMiniTabs(mGraphics g, string a, string b, bool firstActive)
    {
        int tx = px + 10;
        int ty = py + 29;
        int tw = (pw - 23) / 2;
        paintOneTab(g, tx, ty, tw, 18, a, firstActive);
        paintOneTab(g, tx + tw + 3, ty, tw, 18, b, !firstActive);
    }

    private static void paintOneTab(mGraphics g, int x, int y, int w, int h, string text, bool active)
    {
        g.fillRoundRectAlpha(x, y, w, h, 8, active ? 0x3A2B14 : Paint.OBSIDIAN_HEADER_BG, 0.96f);
        Paint.PaintTabCardDecor(g, x, y, w, h, active, x * 7 + ((text != null ? text.Length : 0) * 13), true);
        g.setColor(active ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_SUB_BORDER);
        g.drawRoundRect(x, y, w, h, 8, 8);
        mFont f = active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
        f.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
    }

    private static void paintSoftButtons(mGraphics g)
    {
        int by = py + ph - 27;
        int bw = (pw - 30) / 2;
        string rightBtn = (rightText == null || rightText.Length == 0) ? "Khác" : rightText;
        if (feature == FEATURE_DISGUISE)
        {
            rightBtn = "Tháo";
        }
        if (feature == FEATURE_COLLECTION)
        {
            paintButton(g, px + 8, by, bw, 22, (leftText == null || leftText.Length == 0) ? "Chọn" : leftText, true);
            return;
        }
        paintButton(g, px + 8, by, bw, 22, (leftText == null || leftText.Length == 0) ? "Chọn" : leftText, true);
        paintButton(g, px + pw - bw - 8, by, bw, 22, rightBtn, true);
    }

    private static Command closeCommand()
    {
        if (nativeCloseCommand == null)
        {
            nativeCloseCommand = new Command(mResources.CLOSE, 0);
        }
        nativeCloseCommand.caption = mResources.CLOSE;
        nativeCloseCommand.x = 0;
        nativeCloseCommand.y = 0;
        return nativeCloseCommand;
    }

        private static Command mainCommand()
    {
        if (nativeMainCommand == null)
        {
            nativeMainCommand = new Command("");
        }
        nativeMainCommand.caption = (leftText == null || leftText.Length == 0) ? mResources.SELECT : leftText;
        nativeMainCommand.x = 0;
        nativeMainCommand.y = 0;
        return nativeMainCommand;
    }

    private static void paintNativeCloseCommand(mGraphics g)
    {
        if (isNativeUpgradeFeature())
        {
            GameCanvas.paintz.paintCmdBar(g, mainCommand(), null, closeCommand());
        }
    }

    private static int nativeFooterButtonY()
    {
        return py + ph - 27;
    }

    private static int nativeFooterButtonW()
    {
        int bw = (pw - 42) / 2;
        if (bw > 92) bw = 92;
        if (bw < 58) bw = 58;
        return bw;
    }

    private static int nativeFooterMainButtonX()
    {
        return px + 12;
    }

    private static int nativeFooterCloseButtonX()
    {
        return px + pw - nativeFooterButtonW() - 12;
    }

    private static void paintNativeFooterButtons(mGraphics g)
    {
        int by = nativeFooterButtonY();
        int bw = nativeFooterButtonW();
        string mainCaption = (leftText == null || leftText.Length == 0) ? "Bắt đầu" : leftText;
        paintButton(g, nativeFooterMainButtonX(), by, bw, 22, mainCaption, true);
        paintButton(g, nativeFooterCloseButtonX(), by, bw, 22, mResources.CLOSE, true);
    }

    private static bool hitNativeFooterMainButton(int mx, int my)
    {
        int bw = nativeFooterButtonW();
        int bx = nativeFooterMainButtonX();
        int by = nativeFooterButtonY();
        return mx >= bx && mx <= bx + bw && my >= by && my <= by + 22;
    }

    private static bool hitNativeFooterCloseButton(int mx, int my)
    {
        int bw = nativeFooterButtonW();
        int bx = nativeFooterCloseButtonX();
        int by = nativeFooterButtonY();
        return mx >= bx && mx <= bx + bw && my >= by && my <= by + 22;
    }

    private static bool hitNativeCloseCommand(int mx, int my)
    {
        if (!GameCanvas.isTouch || !isNativeUpgradeFeature())
        {
            return false;
        }
        int btnW = GameCanvas.getCmdButtonW();
        int btnH = GameCanvas.getCmdButtonH();
        int rx = GameCanvas.getSafeRightX(btnW);
        int cy = GameCanvas.getCmdBarY();
        return mx >= rx - 4 && mx <= rx + btnW + 4
            && my >= cy - 4 && my <= cy + btnH + 4;
    }


    private static bool hitNativeMainCommand(int mx, int my)
    {
        if (!GameCanvas.isTouch || !isNativeUpgradeFeature())
        {
            return false;
        }
        int btnW = GameCanvas.getCmdButtonW();
        int btnH = GameCanvas.getCmdButtonH();
        int lx = GameCanvas.getSafeLeftPad();
        int cy = GameCanvas.getCmdBarY();
        return mx >= lx - 4 && mx <= lx + btnW + 4
            && my >= cy - 4 && my <= cy + btnH + 4;
    }


    private static void paintButton(mGraphics g, int x, int y, int w, int h, string text, bool gold)
    {
        g.fillRoundRectAlpha(x, y + 1, w, h, 10, 0x000000, 0.34f);
        g.fillRoundRectAlpha(x, y, w, h, 10, gold ? 0x3A2B14 : Paint.OBSIDIAN_CARD_BG, 0.96f);
        g.setColor(gold ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_GOLD_BORDER);
        g.drawRoundRect(x, y, w, h, 10, 10);
        mFont.tahoma_7b_white.drawStringVCenter(g, shortText(text, 14), x + w / 2, y, h, mFont.CENTER);
    }

    private static void paintPanel(mGraphics g, int x, int y, int w, int h, int color, int border)
    {
        Paint.paintSubFrame(g, x, y, w, h, 6);
    }

    private static void paintGridPanel(mGraphics g, int x, int y, int w, int h, string caption)
    {
        paintPanel(g, x, y, w, h, 2362385, 10066329);
        mFont.tahoma_7b_white.drawString(g, caption, x + w / 2, y + 5, 2);
        if (items.size() <= 0)
        {
            mFont.tahoma_7_grey.drawString(g, "Không có vật phẩm", x + w / 2, y + h / 2, 2);
        }
    }

    private static void paintItemGrid(mGraphics g, int x, int y, int w, int h, int cell)
    {
        int cols = w / cell;
        if (cols < 1) cols = 1;
        int rows = h / cell;
        if (rows < 1) rows = 1;
        int page = cols * rows;
        for (int i = 0; i < page; i++)
        {
            int idx = topIndex + i;
            if (idx >= items.size()) break;
            FeaturePanelItem it = (FeaturePanelItem)items.elementAt(idx);
            int cx = x + (i % cols) * cell;
            int cy = y + (i / cols) * cell;
            paintSlotBox(g, cx + 2, cy + 2, 32, 32, it, idx == selected);
        }
    }

    private static void paintVerticalSlots(mGraphics g, int x, int y, int cell, int h)
    {
        int rows = h / cell;
        if (rows < 1) rows = 1;
        for (int i = 0; i < rows; i++)
        {
            int idx = topIndex + i;
            if (idx >= items.size()) break;
            FeaturePanelItem it = (FeaturePanelItem)items.elementAt(idx);
            paintSlotBox(g, x, y + i * cell, 32, 32, it, idx == selected);
        }
    }

    private static void paintListRows(mGraphics g, int x, int y, int w, int h, int rowH, int maxName)
    {
        int rows = h / rowH;
        if (rows < 1) rows = 1;
        for (int i = 0; i < rows; i++)
        {
            int idx = topIndex + i;
            if (idx >= items.size()) break;
            FeaturePanelItem it = (FeaturePanelItem)items.elementAt(idx);
            int ry = y + i * rowH;
            g.setColor((idx == selected) ? 9515520 : 3158064);
            g.fillRect(x, ry, w, rowH - 2);
            g.setColor((idx == selected) ? 16777215 : 10066329);
            g.drawRect(x, ry, w, rowH - 2);
            if (it != null && it.iconId >= 0)
            {
                g.setClip(x + 1, ry + 1, 20, rowH - 4);
                SmallImage.drawSmallImage(g, it.iconId, x + 10, ry + rowH / 2 - 1, 0, 3);
                g.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
            }
            mFont.tahoma_7_white.drawString(g, shortText(safeName(it), maxName), x + 21, ry + 4, 0);
            if (it != null && it.upgrade > 0)
            {
                mFont.number_green.drawString(g, "+" + it.upgrade, x + w - 4, ry + 1, 1);
            }
        }
        if (items.size() <= 0)
        {
            mFont.tahoma_7_grey.drawString(g, "Không có vật phẩm", x + w / 2, y + h / 2, 2);
        }
    }

    private static void paintSlotBox(mGraphics g, int x, int y, int w, int h, FeaturePanelItem it, bool sel)
    {
        g.setColor(sel ? 16750848 : 0);
        g.fillRect(x - 1, y - 1, w + 2, h + 2);
        g.setColor((it != null && it.state == 0) ? 12083 : 6425);
        g.fillRect(x, y, w, h);
        g.setColor(sel ? 16777215 : 12281361);
        g.drawRect(x, y, w, h);
        if (it != null && it.iconId >= 0)
        {
            g.setClip(x + 1, y + 1, w - 2, h - 2);
            SmallImage.drawSmallImage(g, it.iconId, x + w / 2, y + h / 2, 0, 3);
            g.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
        }
        if (it != null && it.quantity > 1)
        {
            mFont.number_yellow.drawString(g, it.quantity + "", x + w - 1, y + h - 9, 1);
        }
        if (it != null && it.upgrade > 0)
        {
            mFont.number_green.drawString(g, "+" + it.upgrade, x + w - 1, y - 2, 1);
        }
    }

    private static void paintBigIcon(mGraphics g, FeaturePanelItem it, int x, int y)
    {
        paintSlotBox(g, x - 18, y - 18, 36, 36, it, true);
    }

    private static void paintInfoCard(mGraphics g, int x, int y, int w, int h, FeaturePanelItem it, int maxLine)
    {
        paintPanel(g, x, y, w, h, 3937280, 15159040);
        if (it == null || it.item == null)
        {
            infoVisibleLines = 0;
            infoTotalLines = 0;
            mFont.tahoma_7_grey.drawString(g, "Chọn vật phẩm để xem", x + w / 2, y + h / 2 - 6, 2);
            return;
        }
        paintSlotBox(g, x + 8, y + 8, 24, 24, it, false);
        mFont nameFont = titleFont(it.item);
        string name = safeName(it);
        if (it.item.upgrade > 0) name += " +" + it.item.upgrade;
        int maxNameW = System.Math.Max(40, w - 46);
        string shownName = name;
        if (nameFont.getWidth(shownName) > maxNameW)
        {
            while (shownName.Length > 1 && nameFont.getWidth(shownName + "..") > maxNameW)
            {
                shownName = shownName.Substring(0, shownName.Length - 1);
            }
            shownName += "..";
        }
        nameFont.drawString(g, shownName, x + 37, y + 10, 0);

        int textX = x + 8;
        int textY = y + 36;
        int textW = w - 22;
        int textH = h - 42;
        int maxChars = (textW / 6 < 14) ? 14 : textW / 6;
        MyVector lines = buildInfoLines(it, maxChars);
        infoVisibleLines = textH / 11;
        if (infoVisibleLines < 3) infoVisibleLines = 3;
        if (infoVisibleLines > maxLine) infoVisibleLines = maxLine;
        infoTotalLines = lines.size();
        int maxScroll = infoTotalLines - infoVisibleLines;
        if (maxScroll < 0) maxScroll = 0;
        if (infoScroll > maxScroll) infoScroll = maxScroll;
        for (int i = 0; i < infoVisibleLines; i++)
        {
            int idx = infoScroll + i;
            if (idx >= lines.size()) break;
            string s = (string)lines.elementAt(idx);
            pickFontForLine(s).drawString(g, s, textX, textY + i * 11, 0);
        }
        if (infoTotalLines > infoVisibleLines) paintInfoScrollHint(g, x + w - 9, y + 8, h - 16);
    }

    private static void paintCounter(mGraphics g, string label, string value, int x, int y, int w)
    {
        g.setColor(0);
        g.fillRect(x, y, w, 18);
        g.setColor(12281361);
        g.drawRect(x, y, w, 18);
        mFont.tahoma_7_white.drawString(g, label + ":", x + 5, y + 5, 0);
        mFont.tahoma_7_yellow.drawString(g, shortText(value, 28), x + w - 4, y + 5, 1);
    }

    private static void paintArrow(mGraphics g, int x, int y, int w)
    {
        g.setColor(16777215);
        g.fillRect(x, y, w - 8, 2);
        g.fillRect(x + w - 12, y - 4, 2, 10);
        g.fillRect(x + w - 10, y - 3, 2, 8);
        g.fillRect(x + w - 8, y - 2, 2, 6);
        g.fillRect(x + w - 6, y - 1, 2, 4);
    }

    private static void paintResultBox(mGraphics g, int x, int y, int w, int h, FeaturePanelItem it)
    {
        paintSlotBox(g, x, y, w, h, it, false);
        g.setColor(16750848);
        g.drawRect(x - 2, y - 2, w + 4, h + 4);
    }

    private static void paintMaterialDots(mGraphics g, int x, int y)
    {
        for (int i = 0; i < 5; i++)
        {
            g.setColor((i % 2 == 0) ? 16750848 : 9568255);
            g.fillRect(x - 24 + i * 12, y, 5, 5);
            g.setColor(16777215);
            g.drawRect(x - 24 + i * 12, y, 5, 5);
        }
    }

    private static MyVector buildInfoLines(FeaturePanelItem fp, int maxChar)
    {
        MyVector output = new MyVector();
        if (fp == null || fp.item == null) return output;
        Item item = fp.item;
        if (item.isLock) output.addElement("Đã khóa");
        if (item.expires > 0) output.addElement("Có hạn sử dụng");
        else if (item.expires == -1L) output.addElement("Vĩnh viễn");
        if (item.saleCoinLock > 0) output.addElement("Giá bán: " + item.saleCoinLock + " yên");
        if (item.template != null && item.template.level > 0) output.addElement("Yêu cầu: trình độ cấp " + item.template.level);
        if (fp.desc != null && fp.desc.IndexOf("Dự kiến") >= 0)
        {
            MyVector descLines = wrapDesc(fp.desc, maxChar);
            for (int i = 0; i < descLines.size(); i++) output.addElement(descLines.elementAt(i));
        }
        if (item.options != null)
        {
            for (int i = 0; i < item.options.size(); i++)
            {
                ItemOption op = (ItemOption)item.options.elementAt(i);
                if (op == null) continue;
                addWrapped(output, op.getOptionString(), maxChar);
            }
        }
        else if (fp.desc != null && fp.desc.Length > 0)
        {
            MyVector descLines = wrapDesc(fp.desc, maxChar);
            for (int i = 0; i < descLines.size(); i++) output.addElement(descLines.elementAt(i));
        }
        return output;
    }

    private static void addWrapped(MyVector output, string s, int maxChar)
    {
        if (s == null) return;
        while (s.Length > maxChar)
        {
            output.addElement(s.Substring(0, maxChar));
            s = s.Substring(maxChar);
        }
        output.addElement(s);
    }

    private static mFont titleFont(Item item)
    {
        if (item == null) return mFont.tahoma_7b_white;
        if (item.upgrade >= 12) return mFont.tahoma_7b_red;
        if (item.upgrade >= 8) return mFont.tahoma_7b_yellow;
        if (item.upgrade >= 4) return mFont.tahoma_7b_green;
        if (item.upgrade > 0) return mFont.tahoma_7b_blue;
        return mFont.tahoma_7b_white;
    }

    private static MyVector wrapDesc(string desc, int maxChar)
    {
        MyVector output = new MyVector();
        if (desc == null) return output;
        int start = 0;
        while (start < desc.Length)
        {
            int p = desc.IndexOf('\n', start);
            string s;
            if (p < 0)
            {
                s = desc.Substring(start);
                start = desc.Length;
            }
            else
            {
                s = desc.Substring(start, p - start);
                start = p + 1;
            }
            if (s == null) s = "";
            while (s.Length > maxChar)
            {
                output.addElement(s.Substring(0, maxChar));
                s = s.Substring(maxChar);
            }
            output.addElement(s);
        }
        return output;
    }

    private static mFont pickFontForLine(string s)
    {
        if (s == null) return mFont.tahoma_7_white;
        string lower = s.ToLower();
        if (lower.StartsWith("id:") || lower.StartsWith("sl:")) return mFont.tahoma_7_grey;
        if (lower.StartsWith("cấp:") || lower.StartsWith("cap:")) return mFont.tahoma_7_green;
        if (lower.IndexOf("vĩnh viễn") >= 0 || lower.IndexOf("có hạn") >= 0 || lower.IndexOf("co han") >= 0) return mFont.tahoma_7_blue;
        if (lower.IndexOf("yêu cầu") >= 0 || lower.IndexOf("xác suất") >= 0 || lower.IndexOf("cần") >= 0) return mFont.tahoma_7_red;
        if (lower.IndexOf("tấn công") >= 0 || lower.IndexOf("hp") >= 0 || lower.IndexOf("mp") >= 0 || lower.IndexOf("chí mạng") >= 0 || lower.IndexOf("kháng") >= 0 || lower.IndexOf("né") >= 0 || lower.IndexOf("hút") >= 0) return mFont.tahoma_7_green;
        return mFont.tahoma_7_yellow;
    }

    private static void paintInfoScrollHint(mGraphics g, int x, int y, int h)
    {
        g.setColor(16777215);
        g.drawRect(x - 3, y, 6, h);
        // mGraphics của bản J2ME/Unity này không có fillTriangle, vẽ mũi tên bằng fillRect.
        g.fillRect(x, y + 3, 1, 1);
        g.fillRect(x - 1, y + 4, 3, 1);
        g.fillRect(x - 2, y + 5, 5, 1);
        g.fillRect(x - 3, y + 6, 7, 1);
        g.fillRect(x - 3, y + h - 6, 7, 1);
        g.fillRect(x - 2, y + h - 5, 5, 1);
        g.fillRect(x - 1, y + h - 4, 3, 1);
        g.fillRect(x, y + h - 3, 1, 1);
        int maxScroll = infoTotalLines - infoVisibleLines;
        if (maxScroll < 1) return;
        int barH = h - 20;
        int knob = barH * infoVisibleLines / infoTotalLines;
        if (knob < 10) knob = 10;
        int ky = y + 10 + (barH - knob) * infoScroll / maxScroll;
        g.fillRect(x - 2, ky, 4, knob);
    }

    private static bool hitInfoArrow(int mx, int my)
    {
        if (infoTotalLines <= infoVisibleLines) return false;
        int x = infoX + infoW - 13;
        int topY = infoY + 8;
        int botY = infoY + infoH - 16;
        if (mx >= x - 8 && mx <= x + 8 && my >= topY && my <= topY + 12)
        {
            if (infoScroll > 0) infoScroll--;
            return true;
        }
        if (mx >= x - 8 && mx <= x + 8 && my >= botY - 4 && my <= botY + 12)
        {
            if (infoScroll < infoTotalLines - infoVisibleLines) infoScroll++;
            return true;
        }
        return false;
    }

    private static int hitItem(int mx, int my)
    {
        if (items.size() <= 0) return -1;
        if (feature == FEATURE_DISGUISE)
        {
            int disX = listX + (listW - 36) / 2;
            int disY = listY + 21;
            int disCell = 36;
            int disRows = (listH - 28) / disCell;
            if (disRows < 1) disRows = 1;
            for (int i = 0; i < disRows; i++)
            {
                int idx = topIndex + i;
                if (idx >= items.size()) break;
                if (mx >= disX && mx <= disX + 34 && my >= disY + i * disCell && my <= disY + i * disCell + 34) return idx;
            }
            return -1;
        }
        if (isNativeUpgradeFeature())
        {
            int cell = nativeIndexSize();
            int cols = nativeColumns();
            int rows = nativeRows();
            int gx = nativeXStart();
            int gy = nativeYStart();
            for (int i = 0; i < cols * rows; i++)
            {
                int idx = topIndex + i;
                int itemX = gx + (i % cols) * cell;
                int itemY = gy + (i / cols) * cell;
                if (mx >= itemX && mx <= itemX + cell && my >= itemY && my <= itemY + cell)
                {
                    if (idx >= 0 && idx < items.size()) return idx;
                    return -1;
                }
            }
            return -1;
        }
        int gridX = listX + 6;
        int gridY = listY + 18;
        int gridW = listW - 12;
        int gridH = listH - 24;
        int gridCell = 36;
        int gridCols = gridW / gridCell;
        if (gridCols < 1) gridCols = 1;
        int gridRows = gridH / gridCell;
        if (gridRows < 1) gridRows = 1;
        for (int i = 0; i < gridCols * gridRows; i++)
        {
            int idx = topIndex + i;
            if (idx >= items.size()) break;
            int itemX = gridX + (i % gridCols) * gridCell;
            int itemY = gridY + (i / gridCols) * gridCell;
            if (mx >= itemX && mx <= itemX + gridCell && my >= itemY && my <= itemY + gridCell) return idx;
        }
        return -1;
    }

    private static int hitTabAction(int mx, int my)
    {
        if (isNativeUpgradeFeature())
        {
            // Native upgrade popup không đổi tab trong màn này. Muốn đổi chức năng thì quay lại menu NPC.
            return -1;
        }
        int tx = px + 10;
        int ty = py + 29;
        int tw = (pw - 23) / 2;
        if (my < ty || my > ty + 18) return -1;
        bool left = mx >= tx && mx <= tx + tw;
        bool right = mx >= tx + tw + 3 && mx <= tx + tw + 3 + tw;
        if (feature == FEATURE_THAN_KHI)
        {
            if (tab == TAB_THANKHI_ATTACK_CREATE && right) return ACTION_TAB_RIGHT;
            if (tab == TAB_THANKHI_DEFENSE_CREATE)
            {
                if (left) return ACTION_TAB_LEFT;
                if (right) return ACTION_TAB_RIGHT;
            }
            if (tab == TAB_THANKHI_UPGRADE)
            {
                if (left) return ACTION_TAB_LEFT;
                if (right) return ACTION_TAB_RIGHT;
            }
            return -1;
        }
        if (feature == FEATURE_KHAI_HOA || feature == FEATURE_BI_KIP || feature == FEATURE_PET)
        {
            if (tab == 0 && right) return ACTION_TAB_RIGHT;
            if (tab == 1 && left) return ACTION_TAB_LEFT;
        }
        return -1;
    }

    private static sbyte hitSoftButton(int mx, int my)
    {
        int by = py + ph - 27;
        int bw = (pw - 30) / 2;
        int x1 = px + 8;
        int x2 = px + pw - bw - 8;
        if (my < by || my > by + 22) return -1;
        if (mx >= x1 && mx <= x1 + bw) return ACTION_MAIN;
        if (mx >= x2 && mx <= x2 + bw)
        {
            if (feature == FEATURE_COLLECTION) return -1;
            if (feature == FEATURE_DISGUISE) return ACTION_REMOVE;
            return ACTION_TAB_RIGHT;
        }
        return -1;
    }

    private static int columnsForCurrentLayout()
    {
        if (feature == FEATURE_DISGUISE) return 1;
        if (isNativeUpgradeFeature()) return nativeColumns();
        int c = (listW - 12) / 36;
        return (c < 1) ? 1 : c;
    }

    private static int pageSizeForCurrentLayout()
    {
        if (feature == FEATURE_DISGUISE)
        {
            int disRows = (listH - 28) / 36;
            return (disRows < 1) ? 1 : disRows;
        }
        if (isNativeUpgradeFeature())
        {
            return nativeColumns() * nativeRows();
        }
        int gridCols = (listW - 12) / 36;
        int gridRows = (listH - 24) / 36;
        if (gridCols < 1) gridCols = 1;
        if (gridRows < 1) gridRows = 1;
        return gridCols * gridRows;
    }

    private static FeaturePanelItem currentItem()
    {
        if (selected >= 0 && selected < items.size()) return (FeaturePanelItem)items.elementAt(selected);
        return null;
    }

    private static string safeName(FeaturePanelItem it)
    {
        if (it == null || it.name == null || it.name.Length == 0) return "Vật phẩm";
        return it.name;
    }

    private static string shortText(string s, int max)
    {
        if (s == null) return "";
        if (s.Length <= max) return s;
        if (max <= 2) return s.Substring(0, max);
        return s.Substring(0, max - 2) + "..";
    }
}
