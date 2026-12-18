using System;
using UnityEngine;

/// <summary>
/// Quan ly danh sach gia toc tu server theo pattern HoatDong/Ranking.
/// Du lieu thuc duoc dien qua onMessage().
/// </summary>
public static class ClanList
{

    public sealed class __TabState
    {
        public Entry[] items;
        public JoinRequest[] requests;
        public int totalCount;
        public bool isLoading;
        public int mode;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ClanList;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ClanList = s;
            }
            return s;
        }
    }
    // Khung L chuẩn OCD (355 x 215 px) đồng nhất cả 3 bảng con Gia Tộc
    public const int ROW_H = 24;
    public const int REQUEST_ROW_H = 24;
    public const int POPUP_W = 355;
    public const int POPUP_H = 215;
    public const int REQUEST_POPUP_W = 355;
    public const int REQUEST_POPUP_H = 215;

    private const int MODE_CLAN_LIST = 0;
    private const int MODE_JOIN_REQUEST = 1;

    public sealed class Entry
    {
        public string clanName;
        public int level;
        public string leaderName;
        public int currentMembers;
        public int maxMembers;
        public bool isApplied;
    }

    public sealed class JoinRequest
    {
        public int playerId;
        public sbyte classId;
        public string name;
        public int level;
    }
    public static ref Entry[] items => ref _S.items;
    public static ref JoinRequest[] requests => ref _S.requests;
    public static ref int totalCount => ref _S.totalCount;
    public static ref bool isLoading => ref _S.isLoading;
    private static ref int mode => ref _S.mode;

    public static void resetState()
    {
        mode = MODE_CLAN_LIST;
        isLoading = true;
        items = null;
        totalCount = 0;
        Service.gI().requestClanList();
    }

    public static void resetJoinRequestState()
    {
        mode = MODE_JOIN_REQUEST;
        isLoading = true;
        requests = null;
        totalCount = 0;
        Service.gI().requestClanJoinList();
    }

    public static void refresh()
    {
        resetState();
    }

    public static void setupScroll()
    {
        int count = getCount();
        int rowH = isJoinRequestMode() ? REQUEST_ROW_H : ROW_H;
        GameScr.indexRowMax = count;
        GameScr.scrMain.setStyle(count, rowH, listX(), listY(), listW(), listH(), true, 1);
    }

    public static int getCount()
    {
        if (isJoinRequestMode())
        {
            JoinRequest[] joinRequests = requests;
            return joinRequests != null ? joinRequests.Length : 0;
        }
        Entry[] clanItems = items;
        return clanItems != null ? clanItems.Length : 0;
    }

    public static void paint(mGraphics g)
    {
        if (!GameScr.isPaintClanList) return;

        if (isJoinRequestMode())
        {
            paintJoinRequests(g);
            return;
        }

        GameCanvas.paintz.paintFrame(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);
        GameScr.paintTitle2(g, "Danh sách gia tộc", GameScr.popupX + GameScr.popupW / 2, GameScr.popupY);

        if (isLoading)
        {
            GameCanvas.paintShukiren(GameScr.popupX + GameScr.popupW / 2, GameScr.popupY + GameScr.popupH / 2, g, false);
            GameScr.resetTranslate(g);
            return;
        }

        Entry[] clanItems = items;
        if (clanItems == null) clanItems = new Entry[0];

        int xstart = listX();
        int ystart = listY();
        int width = listW();
        int height = listH();
        int headerY = listY() - 20;
        bool portrait = GameCanvas.isPortraitUI();
        int colNameX = xstart + (portrait ? 5 : 8);
        int colNameMaxW = portrait ? 62 : 86;
        int colLevelX = portrait ? (xstart + 71) : (xstart + 102);
        int colLeaderX = portrait ? (xstart + 91) : (xstart + 132);
        int colLeaderMaxW = portrait ? 54 : 82;
        int colMemberCenter = portrait ? (xstart + 178) : (xstart + 237);
        int colActionCenter = portrait ? (xstart + width - 26) : (actionCenterX() + 10);
        int headerTextY = headerY + (20 - mFont.tahoma_7_yellow.getHeight()) / 2;

        mFont.tahoma_7_yellow.drawString(g, "Tên", colNameX, headerTextY, 0);
        mFont.tahoma_7_yellow.drawString(g, "Cấp", colLevelX, headerTextY, 0);
        mFont.tahoma_7_yellow.drawString(g, portrait ? "Trưởng" : "Tộc trưởng", colLeaderX, headerTextY, 0);
        if (portrait)
        {
            mFont.tahoma_7_yellow.drawString(g, "TV ▼", colMemberCenter, headerTextY, mFont.CENTER);
        }
        else
        {
            mFont.tahoma_7_yellow.drawString(g, "Thành viên ▼", xstart + 213, headerTextY, 0);
        }

        g.setColor(6425);
        g.fillRect(xstart - 2, ystart - 2, width + 4, height + 4);
        GameScr.resetTranslate(g);
        GameScr.scrMain.setStyle(clanItems.Length, ROW_H, xstart, ystart, width, height, true, 1);
        GameScr.scrMain.setClip(g, xstart, ystart, width, height);

        bool playerHasClan = Char.clan != null;
        for (int i = 0; i < clanItems.Length; i++)
        {
            Entry clan = clanItems[i];
            int rowOffset = i * ROW_H;
            if (rowOffset < GameScr.scrMain.cmy - ROW_H || rowOffset >= GameScr.scrMain.cmy + height)
            {
                continue;
            }

            int rowY = ystart + rowOffset;
            int textY = rowY + (ROW_H - mFont.tahoma_7_white.getHeight()) / 2;
            if (GameScr.indexRow == i)
            {
                g.setColor(Paint.COLORLIGHT);
                g.fillRect(xstart + 2, rowY + 2, width - 4, ROW_H - 2);
                g.setColor(16777215);
                g.drawRect(xstart + 2, rowY + 2, width - 4, ROW_H - 2);
            }
            else
            {
                g.setColor(5643264);
                g.fillRect(xstart + 2, rowY + 2, width - 4, ROW_H - 2);
                g.setColor(11953425);
                g.drawRect(xstart + 2, rowY + 2, width - 4, ROW_H - 2);
            }
            mFont.tahoma_7_white.drawString(g, trimText(mFont.tahoma_7_white, clan.clanName, colNameMaxW), colNameX, textY, 0);
            mFont.tahoma_7_green.drawString(g, string.Empty + clan.level, colLevelX, textY, 0);
            SmallImage.drawSmallImage(g, 1216, colLeaderX + 5, rowY + ROW_H / 2 + 1, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            mFont.tahoma_7_yellow.drawString(g, trimText(mFont.tahoma_7_yellow, clan.leaderName, colLeaderMaxW), colLeaderX + 13, textY, 0);
            mFont.tahoma_7_white.drawString(g, clan.currentMembers + "/" + clan.maxMembers, colMemberCenter, textY, mFont.CENTER);

            if (playerHasClan)
            {
                mFont.tahoma_7_grey.drawString(g, "Đã có", colActionCenter, textY, mFont.CENTER);
            }
            else if (clan.isApplied)
            {
                mFont.tahoma_7_grey.drawString(g, portrait ? "Đã xin" : "Đã nộp đơn", colActionCenter, textY, mFont.CENTER);
            }
            else if (clan.currentMembers >= clan.maxMembers)
            {
                mFont.tahoma_7_grey.drawString(g, "Đã Đầy", colActionCenter, textY, mFont.CENTER);
            }
            else
            {
                mFont.tahoma_7_green.drawString(g, "Xin Vào", colActionCenter, textY, mFont.CENTER);
            }
        }

        GameScr.resetTranslate(g);
        mFont.tahoma_7_yellow.drawString(g, "Tổng: " + totalCount, GameScr.popupX + GameScr.popupW / 2, GameScr.popupY + GameScr.popupH - 20, mFont.CENTER);
    }

    private static void paintJoinRequests(mGraphics g)
    {
        GameCanvas.paintz.paintFrame(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);
        GameScr.paintTitle2(g, "Thành viên xin vào", GameScr.popupX + GameScr.popupW / 2, GameScr.popupY);

        if (isLoading)
        {
            GameCanvas.paintShukiren(GameScr.popupX + GameScr.popupW / 2, GameScr.popupY + GameScr.popupH / 2, g, false);
            GameScr.resetTranslate(g);
            return;
        }

        JoinRequest[] joinRequests = requests;
        if (joinRequests == null) joinRequests = new JoinRequest[0];

        int xstart = listX();
        int ystart = listY();
        int width = listW();
        int height = listH();
        int headerY = listY() - 24;
        int colClassCenter = xstart + 23;
        int colNameX = xstart + 50;
        int colLevelCenter = xstart + width - 32;
        int headerTextY = headerY + (18 - mFont.tahoma_7_yellow.getHeight()) / 2;

        mFont.tahoma_7_yellow.drawString(g, "Phái", colClassCenter, headerTextY, mFont.CENTER);
        mFont.tahoma_7_yellow.drawString(g, "Tên", colNameX, headerTextY, 0);
        mFont.tahoma_7_yellow.drawString(g, "Cấp độ", colLevelCenter, headerTextY, mFont.CENTER);

        if (joinRequests.Length == 0)
        {
            mFont.tahoma_7_white.drawString(g, "Không có ai xin vào", GameScr.popupX + GameScr.popupW / 2, GameScr.popupY + 92, mFont.CENTER);
            GameScr.resetTranslate(g);
            return;
        }

        g.setColor(6425);
        g.fillRect(xstart - 2, ystart - 2, width + 4, height + 4);
        GameScr.resetTranslate(g);
        GameScr.scrMain.setStyle(joinRequests.Length, REQUEST_ROW_H, xstart, ystart, width, height, true, 1);
        GameScr.scrMain.setClip(g, xstart, ystart, width, height);

        for (int i = 0; i < joinRequests.Length; i++)
        {
            int rowOffset = i * REQUEST_ROW_H;
            if (rowOffset < GameScr.scrMain.cmy - REQUEST_ROW_H || rowOffset >= GameScr.scrMain.cmy + height)
            {
                continue;
            }

            JoinRequest request = joinRequests[i];
            int rowY = ystart + rowOffset;
            int textY = rowY + (REQUEST_ROW_H - mFont.tahoma_7_white.getHeight()) / 2 - 1;
            if (GameScr.indexRow == i)
            {
                g.setColor(Paint.COLORLIGHT);
                g.fillRect(xstart + 2, rowY + 2, width - 4, REQUEST_ROW_H - 3);
                g.setColor(16777215);
                g.drawRect(xstart + 2, rowY + 2, width - 4, REQUEST_ROW_H - 3);
            }
            else
            {
                g.setColor(Paint.COLORBACKGROUND);
                g.fillRect(xstart + 2, rowY + 2, width - 4, REQUEST_ROW_H - 3);
                g.setColor(13932896);
                g.drawRect(xstart + 2, rowY + 2, width - 4, REQUEST_ROW_H - 3);
            }

            short iconId = Party.getClassIcon(request.classId);
            if (iconId > 0)
            {
                SmallImage.drawSmallImage(g, iconId, colClassCenter, rowY + REQUEST_ROW_H / 2 + 1, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "-", colClassCenter, textY, mFont.CENTER);
            }
            int reqNameMaxW = System.Math.Max(60, colLevelCenter - colNameX - 18);
            mFont.tahoma_7_white.drawString(g, trimText(mFont.tahoma_7_white, request.name, reqNameMaxW), colNameX, textY, 0);
            mFont.tahoma_7_green.drawString(g, string.Empty + request.level, colLevelCenter, textY, mFont.CENTER);
        }
        GameScr.resetTranslate(g);
        if (joinRequests.Length > 0)
        {
            int displayIdx = (GameScr.indexRow >= 0 && GameScr.indexRow < joinRequests.Length) ? GameScr.indexRow + 1 : 1;
            mFont.tahoma_7_yellow.drawString(g, displayIdx + "/" + joinRequests.Length,
                GameScr.popupX + GameScr.popupW / 2,
                GameScr.popupY + GameScr.popupH - 17, mFont.CENTER);
        }
    }

    public static void updateKey()
    {
        if (!GameScr.isPaintClanList) return;

        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
        {
            int count = getCount();
            if (count > 0)
            {
                int ystart = listY();
                int height = listH();
                int width = listW();
                int xstart = listX();
                int rowH = isJoinRequestMode() ? REQUEST_ROW_H : ROW_H;

                for (int i = 0; i < count; i++)
                {
                    int rowOffset = i * rowH;
                    if (rowOffset < GameScr.scrMain.cmy - rowH || rowOffset >= GameScr.scrMain.cmy + height)
                    {
                        continue;
                    }

                    int screenY = ystart + rowOffset - GameScr.scrMain.cmy;
                    if (GameCanvas.isPoint(xstart, screenY, width, rowH))
                    {
                        Sound.play(Sound.MBClick, 0.5f);
                        GameScr.indexRow = i;
                        updateButtons();
                        GameScr.scrMain.pointerIsDowning = false;
                        GameCanvas.isPointerJustRelease = false;
                        GameCanvas.isPointerClick = false;
                        return;
                    }
                }
            }
        }

        GameScr.scrMain.updateKey();
    }

    public static void requestJoinSelected()
    {
        Entry[] clanItems = items;
        if (clanItems != null && GameScr.indexRow >= 0 && GameScr.indexRow < clanItems.Length)
        {
            if (Char.clan != null)
            {
                GameScr.instance.showAlert("Lỗi", "Bạn đã có gia tộc rồi.", false);
                return;
            }
            Sound.play(Sound.MBClick, 0.5f);
            clanItems[GameScr.indexRow].isApplied = true;
            updateButtons();
            Service.gI().requestJoinClan(clanItems[GameScr.indexRow].clanName);
        }
    }

    public static void onMessage(Message msg)
    {
        try
        {
            sbyte action = msg.reader().readByte();
            if (action == 1)
            {
                mode = MODE_CLAN_LIST;
                totalCount = msg.reader().readInt();
                int count = msg.reader().readShort();
                if (count < 0) count = 0;
                items = new Entry[count];
                for (int i = 0; i < count; i++)
                {
                    items[i] = new Entry
                    {
                        clanName = msg.reader().readUTF(),
                        level = msg.reader().readShort(),
                        leaderName = msg.reader().readUTF(),
                        currentMembers = msg.reader().readShort(),
                        maxMembers = msg.reader().readShort()
                    };
                }
                isLoading = false;

                if (GameScr.isPaintClanList)
                {
                    setupScroll();
                    updateButtons();
                }
            }
            else if (action == 3)
            {
                mode = MODE_JOIN_REQUEST;
                int count = msg.reader().readShort();
                if (count < 0) count = 0;
                requests = new JoinRequest[count];
                for (int i = 0; i < count; i++)
                {
                    requests[i] = new JoinRequest
                    {
                        playerId = msg.reader().readInt(),
                        classId = msg.reader().readByte(),
                        name = msg.reader().readUTF(),
                        level = msg.reader().readShort()
                    };
                }
                totalCount = count;
                isLoading = false;

                if (GameScr.isPaintClanList)
                {
                    setupScroll();
                    updateButtons();
                }
            }
        }
        catch (Exception ex)
        {
            Out.println("[ClanList] onMessage error: " + ex.Message + ex.StackTrace);
            isLoading = false;
        }
    }

    public static void updateButtons()
    {
        if (isJoinRequestMode())
        {
            JoinRequest[] joinRequests = requests;
            bool hasRequests = joinRequests != null && joinRequests.Length > 0;
            GameScr.instance.left = hasRequests ? new Command("Xoa DS", 99903) : null;
            GameScr.instance.center = (hasRequests && GameScr.indexRow >= 0 && GameScr.indexRow < joinRequests.Length) ? new Command(mResources.SELECT, 99904) : null;
            return;
        }

        Entry[] clanItems = items;
        if (clanItems != null && GameScr.indexRow >= 0 && GameScr.indexRow < clanItems.Length)
        {
            Entry clan = clanItems[GameScr.indexRow];
            if (Char.clan != null || clan.isApplied || clan.currentMembers >= clan.maxMembers)
            {
                GameScr.instance.center = null;
            }
            else
            {
                GameScr.instance.center = new Command("Xin vào", 99902);
            }
        }
        else
        {
            GameScr.instance.center = null;
        }
    }

    public static void clearJoinRequests()
    {
        if (!isJoinRequestMode())
        {
            return;
        }
        requests = new JoinRequest[0];
        totalCount = 0;
        GameScr.indexRow = 0;
        setupScroll();
        updateButtons();
        Service.gI().clearClanJoinList();
    }

    public static void showJoinRequestMenu()
    {
        if (!isJoinRequestMode())
        {
            return;
        }
        JoinRequest[] joinRequests = requests;
        if (joinRequests == null || GameScr.indexRow < 0 || GameScr.indexRow >= joinRequests.Length)
        {
            return;
        }
        MyVector menu = new MyVector();
        menu.addElement(new Command(mResources.ACCEPT, 99905));
        menu.addElement(new Command(mResources.CANCEL, 99906));
        GameCanvas.menu.startAt(menu, 0);
    }

    public static void answerSelectedJoinRequest(bool accept)
    {
        if (!isJoinRequestMode())
        {
            return;
        }
        JoinRequest[] joinRequests = requests;
        if (joinRequests == null || GameScr.indexRow < 0 || GameScr.indexRow >= joinRequests.Length)
        {
            return;
        }
        string name = joinRequests[GameScr.indexRow].name;
        Service.gI().answerClanJoinRequest(name, accept);
        removeJoinRequestAt(GameScr.indexRow);
    }

    private static void removeJoinRequestAt(int index)
    {
        JoinRequest[] joinRequests = requests;
        if (joinRequests == null || index < 0 || index >= joinRequests.Length)
        {
            return;
        }
        JoinRequest[] next = new JoinRequest[joinRequests.Length - 1];
        int nextIndex = 0;
        for (int i = 0; i < joinRequests.Length; i++)
        {
            if (i != index)
            {
                next[nextIndex++] = joinRequests[i];
            }
        }
        requests = next;
        totalCount = next.Length;
        if (GameScr.indexRow >= next.Length)
        {
            GameScr.indexRow = next.Length - 1;
        }
        if (GameScr.indexRow < 0)
        {
            GameScr.indexRow = 0;
        }
        setupScroll();
        updateButtons();
    }

    public static bool isJoinRequestMode()
    {
        return mode == MODE_JOIN_REQUEST;
    }

    private static int listX()
    {
        return GameScr.popupX + 8;
    }

    private static int listY()
    {
        if (isJoinRequestMode())
        {
            return GameScr.popupY + 30;
        }
        return GameScr.popupY + 35;
    }

    private static int listW()
    {
        return GameScr.popupW - 16;
    }

    private static int listH()
    {
        if (isJoinRequestMode())
        {
            return GameScr.popupH - 50;
        }
        return GameScr.popupH - 60;
    }

    private static int actionCenterX()
    {
        return listX() + listW() - 38;
    }

    private static int buttonW()
    {
        return (GameScr.imgbtnlmini != null) ? mGraphics.getImageWidth(GameScr.imgbtnlmini) : 54;
    }

    private static int buttonH()
    {
        return (GameScr.imgbtnlmini != null) ? mGraphics.getImageHeight(GameScr.imgbtnlmini) : 20;
    }

    private static int buttonX()
    {
        return actionCenterX() - buttonW() / 2;
    }

    private static void paintMiniButton(mGraphics g, string caption, int x, int y)
    {
        int btnW = buttonW();
        int btnH = buttonH();
        bool focus = GameCanvas.isPointerHoldIn(x, y, btnW, btnH) && GameCanvas.isPointerDown;
        Paint.PaintObsidianButton(g, x, y, btnW, btnH, focus, 5);
        (focus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, caption, x + btnW / 2, y, btnH, mFont.CENTER);
    }

    private static string trimText(mFont font, string text, int maxW)
    {
        if (text == null || text.Equals(string.Empty))
        {
            return "-";
        }
        if (font.getWidth(text) <= maxW)
        {
            return text;
        }
        while (text.Length > 1 && font.getWidth(text + "...") > maxW)
        {
            text = text.Substring(0, text.Length - 1);
        }
        return text + "...";
    }
}
