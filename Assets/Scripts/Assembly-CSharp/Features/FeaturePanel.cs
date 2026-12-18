public partial class FeaturePanel
{

    public sealed class __TabState
    {
        public bool isShow;
        public sbyte feature;
        public sbyte tab;
        public string title;
        public string leftText;
        public string rightText;
        public MyVector items;
        public int selected;
        public int topIndex;
        public int px;
        public int py;
        public int pw;
        public int ph;
        public int listX;
        public int listY;
        public int listW;
        public int listH;
        public int infoX;
        public int infoY;
        public int infoW;
        public int infoH;
        public int infoScroll;
        public int infoVisibleLines;
        public int infoTotalLines;
        public bool infoDragging;
        public int infoDragY;
        public bool listDragging;
        public bool listMoved;
        public int listDragY;
        public bool viewPreview;
        public FeaturePanelItem previewCache;
        public int previewCacheSelected;
        public sbyte previewCacheFeature;
        public sbyte previewCacheTab;
        public Command nativeMainCommand;
        public Command nativeCloseCommand;
    }

    private static void _InitTabState(__TabState s)
    {
        s.title = "";
        s.leftText = "";
        s.rightText = "";
        s.items = new MyVector();
        s.previewCacheSelected = -9999;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_FeaturePanel;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_FeaturePanel = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public const sbyte CMD_OPEN = -49;
    public const sbyte CMD_ACTION = -48;

    public const sbyte FEATURE_COLLECTION = 1;
    public const sbyte FEATURE_DISGUISE = 2;
    public const sbyte FEATURE_KHAI_HOA = 3;
    public const sbyte FEATURE_BI_KIP = 4;
    public const sbyte FEATURE_THAN_KHI = 5;
    public const sbyte FEATURE_PET = 6;

    public const sbyte TAB_KHAI_HOA_NGUONG = 0;
    public const sbyte TAB_KHAI_HOA_CAP = 1;
    public const sbyte TAB_BIKIP_CREATE = 0;
    public const sbyte TAB_BIKIP_UPGRADE = 1;
    public const sbyte TAB_THANKHI_ATTACK_CREATE = 0;
    public const sbyte TAB_THANKHI_DEFENSE_CREATE = 1;
    public const sbyte TAB_THANKHI_UPGRADE = 2;
    public const sbyte TAB_PET_TRAIN = 0;
    public const sbyte TAB_PET_UPGRADE = 1;

    public const sbyte ACTION_MAIN = 0;
    public const sbyte ACTION_TAB_LEFT = 1;
    public const sbyte ACTION_TAB_RIGHT = 2;
    public const sbyte ACTION_CLOSE = 3;
    public const sbyte ACTION_REMOVE = 4;
    public static ref bool isShow => ref _S.isShow;
    public static ref sbyte feature => ref _S.feature;
    public static ref sbyte tab => ref _S.tab;
    public static ref string title => ref _S.title;
    public static ref string leftText => ref _S.leftText;
    public static ref string rightText => ref _S.rightText;
    public static ref MyVector items => ref _S.items;
    public static ref int selected => ref _S.selected;
    private static ref int topIndex => ref _S.topIndex;
    private static ref int px => ref _S.px;
    private static ref int py => ref _S.py;
    private static ref int pw => ref _S.pw;
    private static ref int ph => ref _S.ph;
    private static ref int listX => ref _S.listX;
    private static ref int listY => ref _S.listY;
    private static ref int listW => ref _S.listW;
    private static ref int listH => ref _S.listH;
    private static ref int infoX => ref _S.infoX;
    private static ref int infoY => ref _S.infoY;
    private static ref int infoW => ref _S.infoW;
    private static ref int infoH => ref _S.infoH;
    private static ref int infoScroll => ref _S.infoScroll;
    private static ref int infoVisibleLines => ref _S.infoVisibleLines;
    private static ref int infoTotalLines => ref _S.infoTotalLines;
    private static ref bool infoDragging => ref _S.infoDragging;
    private static ref int infoDragY => ref _S.infoDragY;
    private static ref bool listDragging => ref _S.listDragging;
    private static ref bool listMoved => ref _S.listMoved;
    private static ref int listDragY => ref _S.listDragY;
    private static ref bool viewPreview => ref _S.viewPreview;
    private static ref FeaturePanelItem previewCache => ref _S.previewCache;
    private static ref int previewCacheSelected => ref _S.previewCacheSelected;
    private static ref sbyte previewCacheFeature => ref _S.previewCacheFeature;
    private static ref sbyte previewCacheTab => ref _S.previewCacheTab;
    private static ref Command nativeMainCommand => ref _S.nativeMainCommand;
    private static ref Command nativeCloseCommand => ref _S.nativeCloseCommand;

    public static void read(Message msg)
    {
        try
        {
            feature = msg.reader().readByte();
            tab = msg.reader().readByte();
            title = msg.reader().readUTF();
            leftText = msg.reader().readUTF();
            rightText = msg.reader().readUTF();
            int size = msg.reader().readShort();
            items.removeAllElements();
            for (int i = 0; i < size; i++)
            {
                FeaturePanelItem it = new FeaturePanelItem();
                it.index = msg.reader().readShort();
                it.templateId = msg.reader().readShort();
                it.iconId = msg.reader().readShort();
                it.name = msg.reader().readUTF();
                it.desc = msg.reader().readUTF();
                it.state = msg.reader().readByte();
                it.quantity = msg.reader().readInt();
                it.upgrade = msg.reader().readInt();
                sbyte sys = msg.reader().readByte();
                long expires = msg.reader().readLong();
                int saleCoinLock = msg.reader().readInt();
                int optionCount = msg.reader().readUnsignedByte();
                it.item = buildClientItem(it, sys, expires, saleCoinLock, optionCount, msg);
                items.addElement(it);
            }
            selected = isNativeUpgradeFeature() ? -1 : firstValidIndex();
            topIndex = 0;
            clearPreviewCache();
            infoScroll = 0;
            infoVisibleLines = 0;
            infoTotalLines = 0;
            infoDragging = false;
            listDragging = false;
            listMoved = false;
            viewPreview = false;
            isShow = true;
            GameScr.gI().switchToMe();
            GameCanvas.clearKeyPressed();
        }
        catch (System.Exception ex)
        {
            Out.println("FeaturePanel.read " + ex.ToString());
        }
    }

    private static int firstValidIndex()
    {
        for (int i = 0; i < items.size(); i++)
        {
            FeaturePanelItem it = (FeaturePanelItem)items.elementAt(i);
            if (it != null && it.templateId >= 0)
            {
                return i;
            }
        }
        return 0;
    }

    private static Item buildClientItem(FeaturePanelItem fp, sbyte sys, long expires, int saleCoinLock, int optionCount, Message msg)
    {
        if (fp == null || fp.templateId < 0)
        {
            for (int i = 0; i < optionCount; i++)
            {
                msg.reader().readUnsignedByte();
                msg.reader().readInt();
            }
            return null;
        }
        ItemTemplate template = ItemTemplates.get(fp.templateId);
        if (template == null)
        {
            for (int i = 0; i < optionCount; i++)
            {
                msg.reader().readUnsignedByte();
                msg.reader().readInt();
            }
            return null;
        }
        Item item = new Item();
        item.indexUI = fp.index;
        item.typeUI = 3;
        item.template = template;
        item.quantity = (fp.quantity <= 0) ? 1 : fp.quantity;
        item.isLock = fp.state != 0;
        item.upgrade = fp.upgrade;
        item.sys = sys;
        item.expires = expires;
        item.saleCoinLock = saleCoinLock;
        if (optionCount > 0)
        {
            item.options = new MyVector();
            for (int i = 0; i < optionCount; i++)
            {
                int optionId = msg.reader().readUnsignedByte();
                int param = msg.reader().readInt();
                item.options.addElement(new ItemOption(optionId, param));
            }
        }
        return item;
    }

    public static void close()
    {
        isShow = false;
        items.removeAllElements();
        infoScroll = 0;
        infoVisibleLines = 0;
        infoTotalLines = 0;
        infoDragging = false;
        listDragging = false;
        listMoved = false;
        viewPreview = false;
        clearPreviewCache();
        GameScr.isPaintItemInfo = false;
        GameScr.isViewNext = false;
        try { GameScr.gI().setFeaturePanelItemInfo(null, 0, 0, 0, 0); } catch (System.Exception) {}
        GameCanvas.clearKeyPressed();
    }

    public static void updateKey()
    {
        if (!isShow)
        {
            return;
        }
        buildLayout();
        setupCurrentLayout();
        if (isNativeUpgradeFeature() && GameScr.gI().updateFeaturePanelItemInfoKey())
        {
            GameCanvas.clearKeyPressed();
            return;
        }
        if (handleListTouchDrag())
        {
            GameCanvas.clearKeyPressed();
            return;
        }
        if (handleInfoTouchDrag())
        {
            GameCanvas.clearKeyPressed();
            return;
        }

        int cols = columnsForCurrentLayout();
        if (GameCanvas.keyPressedz[2] || GameCanvas.keyPressedz[24])
        {
            move(-cols);
        }
        else if (GameCanvas.keyPressedz[8] || GameCanvas.keyPressedz[25])
        {
            move(cols);
        }
        else if (GameCanvas.keyPressedz[4] || GameCanvas.keyPressedz[23])
        {
            move(-1);
        }
        else if (GameCanvas.keyPressedz[6] || GameCanvas.keyPressedz[22])
        {
            move(1);
        }
        else if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[12])
        {
            sendAction(ACTION_MAIN);
        }
        else if (GameCanvas.keyPressedz[13])
        {
            close();
        }

        if (GameCanvas.isTouch && GameCanvas.isPointerJustRelease)
        {
            if (!isNativeUpgradeFeature() && GameCanvas.isPointerClick && Paint.isHoldCloseButtonX(px, py, pw))
            {
                Sound.play(Sound.MBClick, 0.5f);
                close();
                GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
                return;
            }
            if (hitNativeCloseCommand(GameCanvas.px, GameCanvas.py))
            {
                close();
                return;
            }
            if (hitNativeMainCommand(GameCanvas.px, GameCanvas.py))
            {
                sendAction(ACTION_MAIN);
                return;
            }
            int tabAction = hitTabAction(GameCanvas.px, GameCanvas.py);
            if (tabAction >= 0)
            {
                clearPreviewCache();
                sendAction((sbyte)tabAction);
                return;
            }
            if (hitNativeTopSlot(GameCanvas.px, GameCanvas.py))
            {
                GameCanvas.clearKeyPressed();
                return;
            }
            if (hitInfoArrow(GameCanvas.px, GameCanvas.py))
            {
                GameCanvas.clearKeyPressed();
                return;
            }
            int hit = hitItem(GameCanvas.px, GameCanvas.py);
            if (hit >= 0)
            {
                selected = hit;
                fixScroll();
                infoScroll = 0;
                viewPreview = false;
                clearPreviewCache();
                GameCanvas.clearKeyPressed();
                return;
            }
            if (!isNativeUpgradeFeature())
            {
                sbyte softAction = hitSoftButton(GameCanvas.px, GameCanvas.py);
                if (softAction == ACTION_CLOSE)
                {
                    close();
                    return;
                }
                if (softAction >= 0)
                {
                    sendAction(softAction);
                    return;
                }
            }
        }
        GameCanvas.clearKeyPressed();
    }

    private static void move(int delta)
    {
        if (items.size() <= 0)
        {
            return;
        }
        int old = selected;
        if (selected < 0)
        {
            selected = firstValidIndex();
        }
        else
        {
            selected += delta;
        }
        if (selected < 0)
        {
            selected = 0;
        }
        if (selected >= items.size())
        {
            selected = items.size() - 1;
        }
        fixScroll();
        if (old != selected)
        {
            infoScroll = 0;
            viewPreview = false;
            clearPreviewCache();
        }
    }


    private static void fixScroll()
    {
        if (selected < 0)
        {
            topIndex = 0;
            return;
        }
        int page = pageSizeForCurrentLayout();
        if (page <= 0)
        {
            page = 1;
        }
        if (selected < topIndex)
        {
            topIndex = selected;
        }
        if (selected >= topIndex + page)
        {
            topIndex = selected - page + 1;
        }
        if (topIndex < 0)
        {
            topIndex = 0;
        }
    }


    private static bool handleListTouchDrag()
    {
        if (!GameCanvas.isTouch) return false;
        int contentX = listX;
        int contentY = listY + 19;
        int contentW = listW;
        int contentH = listH - 23;
        if (isNativeUpgradeFeature())
        {
            contentX = nativeXStart();
            contentY = nativeYStart();
            contentW = nativeColumns() * nativeIndexSize();
            contentH = nativeRows() * nativeIndexSize();
        }
        else if (feature == FEATURE_COLLECTION)
        {
            contentY = listY + 18;
            contentH = listH - 24;
        }
        else if (feature == FEATURE_DISGUISE)
        {
            contentY = listY + 21;
            contentH = listH - 28;
        }
        int page = pageSizeForCurrentLayout();
        if (items.size() <= page || contentH <= 0 || contentW <= 0)
        {
            if (!GameCanvas.isPointerDown)
            {
                listDragging = false;
                listMoved = false;
            }
            return false;
        }
        if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(contentX, contentY, contentW, contentH))
        {
            if (!listDragging)
            {
                listDragging = true;
                listMoved = false;
                listDragY = GameCanvas.py;
                return false;
            }
            int dy = GameCanvas.py - listDragY;
            if (dy >= 12 || dy <= -12)
            {
                int delta = dy / 18;
                if (delta != 0)
                {
                    topIndex -= delta;
                    int maxTop = items.size() - page;
                    if (maxTop < 0) maxTop = 0;
                    if (topIndex < 0) topIndex = 0;
                    if (topIndex > maxTop) topIndex = maxTop;
                    listDragY = GameCanvas.py;
                    listMoved = true;
                    return true;
                }
            }
            return listMoved;
        }
        if (!GameCanvas.isPointerDown)
        {
            bool wasMoved = listMoved;
            listDragging = false;
            listMoved = false;
            return wasMoved;
        }
        return false;
    }

    private static bool handleInfoTouchDrag()
    {
        if (!GameCanvas.isTouch)
        {
            return false;
        }
        int tx = infoX + 4;
        int ty = infoY + 54;
        int tw = infoW - 16;
        int th = infoH - 60;
        if (infoTotalLines <= infoVisibleLines || tw <= 0 || th <= 0)
        {
            if (!GameCanvas.isPointerDown)
            {
                infoDragging = false;
            }
            return false;
        }
        if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(tx, ty, tw, th))
        {
            if (!infoDragging)
            {
                infoDragging = true;
                infoDragY = GameCanvas.py;
                return false;
            }
            int dy = GameCanvas.py - infoDragY;
            if (Res.abs(dy) >= 8)
            {
                if (dy < 0 && infoScroll < infoTotalLines - infoVisibleLines)
                {
                    infoScroll++;
                }
                else if (dy > 0 && infoScroll > 0)
                {
                    infoScroll--;
                }
                infoDragY = GameCanvas.py;
                return true;
            }
        }
        if (infoDragging && GameCanvas.isPointerJustRelease)
        {
            infoDragging = false;
            return true;
        }
        if (!GameCanvas.isPointerDown)
        {
            infoDragging = false;
        }
        return false;
    }

    private static void sendAction(sbyte action)
    {
        if (action == ACTION_MAIN || action == ACTION_REMOVE)
        {
            if (items.size() <= 0 && action == ACTION_MAIN)
            {
                return;
            }
            if (action == ACTION_MAIN)
            {
                FeaturePanelItem it = currentItem();
                if (it == null || it.templateId < 0)
                {
                    return;
                }
            }
        }
        Service.gI().featurePanelAction(feature, tab, action, (short)selected);
        GameCanvas.clearKeyPressed();
    }

        public static void paint(mGraphics g)
    {
        if (!isShow)
        {
            return;
        }
        buildLayout();
        setupCurrentLayout();
        GameScr.resetTranslate(g);

        if (isNativeUpgradeFeature())
        {
            paintNativeUpgradeFeature(g);
            paintNativeCloseCommand(g);
            return;
        }

        GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
        paintTitle(g);

        if (feature == FEATURE_COLLECTION)
        {
            paintCollection(g);
        }
        else if (feature == FEATURE_DISGUISE)
        {
            paintDisguise(g);
        }
        else if (feature == FEATURE_KHAI_HOA)
        {
            paintKhaiHoa(g);
        }
        else
        {
            paintBiKip(g);
        }
        paintSoftButtons(g);
        Paint.paintCloseButtonX(g, px, py, pw, Paint.isDownCloseButtonX(px, py, pw));
    }

    private static void buildLayout()
    {
        if (isNativeUpgradeFeature())
        {
            // Khung L chuẩn OCD: 355 x 215 px (đồng nhất toàn bộ bảng nâng cấp / 2 cột)
            GameScr.setPopupSize(355, 215);
            px = GameScr.popupX;
            py = GameScr.popupY;
            pw = GameScr.popupW;
            ph = GameScr.popupH;
            return;
        }

        // Khung XL chuẩn OCD: 430 x 230 px (hạ đáy ngang tâm dọc nút Đóng, bỏ nút Đóng đáy, dùng nút X góc trên-phải)
        int visW = GameCanvas.getVisibleWidth();
        int cmdY = GameCanvas.getCmdBarY();
        int cmdH = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;
        int targetBottomY = cmdY + cmdH / 2;
        if (GameCanvas.isPortraitUI())
        {
            pw = System.Math.Min(430, visW - 6);
            int maxAvailH = System.Math.Max(185, cmdY - 8);
            ph = System.Math.Min(380, maxAvailH);
            px = (visW - pw) / 2;
            py = System.Math.Max(4, (cmdY - ph) / 2);
        }
        else
        {
            pw = System.Math.Min(430, visW - 8);
            int maxAvailH = System.Math.Max(185, targetBottomY - 14);
            ph = System.Math.Min(230, maxAvailH);
            px = (visW - pw) / 2;
            py = System.Math.Max(14, targetBottomY - ph);
        }
        GameScr.popupX = px;
        GameScr.popupY = py;
        GameScr.popupW = pw;
        GameScr.popupH = ph;
    }


    private static void setupCurrentLayout()
    {
        if (GameCanvas.isPortraitUI())
        {
            if (feature == FEATURE_COLLECTION || feature == FEATURE_DISGUISE)
            {
                listX = px + 8;
                listY = py + 34;
                listW = pw - 16;
                int totalBodyH = System.Math.Max(150, ph - 74);
                listH = System.Math.Max(78, totalBodyH * 46 / 100);
                infoX = listX;
                infoY = listY + listH + 4;
                infoW = listW;
                infoH = System.Math.Max(70, (listY + totalBodyH) - infoY);
            }
            else if (isNativeUpgradeFeature())
            {
                int cols = nativeColumns();
                int rows = nativeRows();
                int size = nativeIndexSize();
                listW = cols * size + 4;
                listX = px + (pw - cols * size) / 2;
                listY = py + 34;
                listH = rows * size + 4;
                int yGridEnd = nativeYStart() + rows * size;
                infoX = px + 6;
                infoW = pw - 12;
                infoY = yGridEnd + 44;
                infoH = System.Math.Max(68, (py + ph - 6) - infoY);
            }
            else
            {
                listX = px + 8;
                listY = py + 52;
                listW = pw - 16;
                int totalBodyH = System.Math.Max(130, ph - 94);
                listH = System.Math.Max(68, totalBodyH * 46 / 100);
                infoX = listX;
                infoY = listY + listH + 4;
                infoW = listW;
                infoH = System.Math.Max(64, (listY + totalBodyH) - infoY);
            }
            return;
        }
        listX = px + 10;
        if (feature == FEATURE_COLLECTION || feature == FEATURE_DISGUISE)
        {
            listY = py + 34;
            listH = ph - 76;
        }
        else
        {
            listY = py + 52;
            listH = ph - 94;
        }
        if (feature == FEATURE_COLLECTION)
        {
            infoW = (pw < 300) ? 128 : 148;
            listW = pw - infoW - 24;
            infoX = listX + listW + 4;
            infoY = listY;
            infoH = listH;
        }
        else if (feature == FEATURE_DISGUISE)
        {
            listW = (pw < 300) ? 76 : 92;
            infoX = listX + listW + 6;
            infoY = listY;
            infoW = pw - listW - 26;
            infoH = listH;
        }
        else if (isNativeUpgradeFeature())
        {
            listX = px + 3;
            listY = py + 34;
            listW = nativeColumns() * nativeIndexSize() + 4;
            listH = ph - 76;
            // Khung info dùng đúng tọa độ của UI nâng cấp Kensito gốc.
            infoX = px + 175;
            infoY = py + 33;
            infoW = pw - 179;
            infoH = 138;
            if (infoW < 96)
            {
                infoW = 96;
                infoX = px + pw - infoW - 6;
            }
            if (infoX < px + 3) infoX = px + 3;
            if (infoX + infoW > px + pw - 4) infoW = px + pw - infoX - 4;
            if (infoH > ph - 40) infoH = ph - 40;
            if (infoH < 70) infoH = 70;
        }
        else
        {
            listW = (pw < 320) ? 146 : 162;
            infoX = listX + listW + 6;
            infoY = listY;
            infoW = pw - listW - 26;
            infoH = listH;
        }
    }

    private static void paintTitle(mGraphics g)
    {
        int textW = mFont.tahoma_8b.getWidth(title ?? string.Empty);
        int maxBoxW = System.Math.Max(80, pw - 64); // chừa rộng >= 32px mỗi bên cho nút X góc trên-phải
        int boxW = System.Math.Min(maxBoxW, textW + 26);
        int boxH = 20;
        int boxX = px + (pw - boxW) / 2;
        int boxY = py + 5;
        g.fillRoundRectAlpha(boxX, boxY + 1, boxW, boxH, 12, 0x000000, 0.34f);
        g.fillRoundRectAlpha(boxX, boxY, boxW, boxH, 12, Paint.OBSIDIAN_HEADER_BG, 0.98f);
        g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
        g.drawRoundRect(boxX, boxY, boxW, boxH, 12, 12);
        string shownTitle = title ?? string.Empty;
        int maxTitleTextW = System.Math.Max(40, boxW - 14);
        if (mFont.tahoma_8b.getWidth(shownTitle) > maxTitleTextW)
        {
            while (shownTitle.Length > 1 && mFont.tahoma_8b.getWidth(shownTitle + "..") > maxTitleTextW)
            {
                shownTitle = shownTitle.Substring(0, shownTitle.Length - 1);
            }
            shownTitle += "..";
        }
        mFont.tahoma_8b.drawStringVCenter(g, shownTitle, px + pw / 2, boxY, boxH, mFont.CENTER);
    }

    private static int getHeaderColor()
    {
        if (feature == FEATURE_COLLECTION)
        {
            return 6700800;
        }
        if (feature == FEATURE_DISGUISE)
        {
            return 4980736;
        }
        if (feature == FEATURE_KHAI_HOA)
        {
            return 10053120;
        }
        return 3158064;
    }

    private static void paintCollection(mGraphics g)
    {
        paintGridPanel(g, listX, listY, listW, listH, "Album vật phẩm");
        paintItemGrid(g, listX + 6, listY + 18, listW - 12, listH - 24, 36);
        paintInfoCard(g, infoX, infoY, infoW, infoH, currentItem(), 12);
    }

    private static void paintDisguise(mGraphics g)
    {
        paintPanel(g, listX, listY, listW, listH, 2362385, 10066329);
        mFont.tahoma_7b_white.drawString(g, "Tủ đồ", listX + listW / 2, listY + 5, 2);
        paintVerticalSlots(g, listX + (listW - 36) / 2, listY + 21, 36, listH - 28);
        paintInfoCard(g, infoX, infoY, infoW, infoH, currentItem(), 14);
    }

    private static bool isNativeUpgradeFeature()
    {
        return feature == FEATURE_KHAI_HOA || feature == FEATURE_BI_KIP || feature == FEATURE_THAN_KHI || feature == FEATURE_PET;
    }

    private static int nativeIndexSize()
    {
        return (GameScr.indexSize > 0) ? GameScr.indexSize : 28;
    }

    private static int nativeColumns()
    {
        int cols = 6;
        int maxCols = (pw - 110) / nativeIndexSize();
        if (maxCols < 3) maxCols = 3;
        if (cols > maxCols) cols = maxCols;
        return cols;
    }

    private static int nativeRows()
    {
        return 3;
    }

    private static int nativeXStart()
    {
        if (GameCanvas.isPortraitUI())
        {
            return px + (pw - nativeColumns() * nativeIndexSize()) / 2;
        }
        return px + 3;
    }

    private static void getNativeTopSlotCoords(out int firstX, out int secondX, out int arrowX)
    {
        int size = nativeIndexSize();
        if (GameCanvas.isPortraitUI())
        {
            firstX = px + pw / 2 - size - 14;
            secondX = px + pw / 2 + 14;
            arrowX = px + pw / 2;
        }
        else
        {
            firstX = px + 45;
            secondX = px + 100;
            arrowX = firstX + 43;
        }
    }

    private static int nativeYStart()
    {
        return py + 34 + nativeIndexSize();
    }

    private static int nativeTopSlotY()
    {
        return nativeYStart() - nativeIndexSize() - 3;
    }

    private static string nativeTitleText()
    {
        if (title != null && title.Length > 0)
        {
            int p = title.LastIndexOf('-');
            if (p >= 0 && p + 1 < title.Length) return title.Substring(p + 1).Trim();
            return title;
        }
        if (feature == FEATURE_KHAI_HOA) return (tab == TAB_KHAI_HOA_NGUONG) ? "Thăng ngưỡng" : "Thăng cấp";
        if (feature == FEATURE_PET) return (tab == TAB_PET_TRAIN) ? "Luyện pet" : "Nâng pet";
        if (feature == FEATURE_BI_KIP) return (tab == TAB_BIKIP_CREATE) ? "Chế tạo" : "Nâng cấp";
        if (feature == FEATURE_THAN_KHI)
        {
            if (tab == TAB_THANKHI_ATTACK_CREATE) return "Tạo công";
            if (tab == TAB_THANKHI_DEFENSE_CREATE) return "Tạo thủ";
            return "Nâng cấp";
        }
        return "Nâng cấp";
    }

    private static bool nativeHasTabs()
    {
        // Các nhánh Khai hóa/Bí kíp/Thần khí/Pet đã được tách ra bằng menu NPC.
        // Trong popup nâng cấp chỉ hiện đúng 1 chức năng, không dùng mũi tên trái/phải để chuyển tab nữa.
        return false;
    }

    private static void paintNativeTitle(mGraphics g, string text, bool arrow)
    {
        int center = GameCanvas.w / 2;
        int textW = mFont.tahoma_8b.getWidth(text);
        int boxX = center - textW / 2 - 12;
        int boxY = py + 5;
        int boxW = textW + 22;
        int boxH = 24;
        g.setColor(Paint.COLORDARK);
        g.fillRoundRect(boxX, boxY, boxW, boxH, 6, 6);
        if (arrow)
        {
            SmallImage.drawSmallImage(g, 989, center - textW / 2 - 22 - ((GameCanvas.gameTick % 8 <= 3) ? 2 : 0), py + 17, 2, StaticObj.VCENTER_HCENTER);
            SmallImage.drawSmallImage(g, 989, center + textW / 2 + 20 + ((GameCanvas.gameTick % 8 <= 3) ? 2 : 0), py + 17, 0, StaticObj.VCENTER_HCENTER);
        }
        g.setColor(Paint.COLORFOCUS);
        g.drawRoundRect(boxX, boxY, boxW, boxH, 6, 6);
        mFont.tahoma_8b.drawString(g, text, center, py + 9, 2);
    }
}
