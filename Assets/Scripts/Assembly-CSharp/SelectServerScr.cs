using Functions.Auto;
using UnityEngine;

public class SelectServerScr : mScreen, IActionListener
{

    public sealed class __TabState
    {
        public bool isFromLogin;
        public string[] menu;
        public string uname;
        public string pass;
        public string unameChange;
        public string passChange;
        public int ipSelect;
        public Command cmdChoiMoi;
        public Command cmdDoiTaiKhoan;
        public Command cmdChoiTiep;
        public Command cmdChonServer;
        public Command cmdUpdLinkSv;
        public Command[][] cmd;
    }

    private static void _InitTabState(__TabState s)
    {
        s.unameChange = string.Empty;
        s.passChange = string.Empty;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_SelectServerScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_SelectServerScr = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    // ──────────────────────────────────────────────
    // Action IDs
    // ──────────────────────────────────────────────
    private const int ACTION_OPEN_SETTINGS       = 9100;
    private const int ACTION_OPEN_SCREEN_MENU    = 9101;
    private const int ACTION_OPEN_ZOOM_MENU      = 9102;
    private const int ACTION_RESET_GAME_CONFIRM  = 9120;
    private const int ACTION_RESET_GAME          = 9121;
    private const int ACTION_OPEN_FPS_MENU     = 9160;
    private const int ACTION_FPS_60            = 9161;
    private const int ACTION_FPS_90            = 9162;
    private const int ACTION_FPS_120           = 9163;

    // Screen resolutions
    private const int ACTION_SCREEN_480_320      = 9131;
    private const int ACTION_SCREEN_960_640      = 9132;
    private const int ACTION_SCREEN_1024_600     = 9133;
    private const int ACTION_SCREEN_1280_720     = 9134;
    private const int ACTION_SCREEN_1440_810     = 9135;
    private const int ACTION_SCREEN_1778_1000    = 9136;

    // Mobile orientation
    private const int ACTION_ORIENTATION_LEFT    = 9141;
    private const int ACTION_ORIENTATION_RIGHT   = 9142;
    private const int ACTION_ORIENTATION_AUTO    = 9143;
    private const int ACTION_ORIENTATION_PORTRAIT = 9144;
    private const int ACTION_ORIENTATION_PORTRAIT_UPSIDE_DOWN = 9145;
    private const int ACTION_ORIENTATION_AUTO_ALL = 9146;

    // Zoom levels
    private const int ACTION_ZOOM_1              = 9111;
    private const int ACTION_ZOOM_2              = 9112;
    private const int ACTION_ZOOM_3              = 9113;
    private const int ACTION_ZOOM_4              = 9114;

    // Menu actions
    private const int ACTION_CHOI_MOI            = 1000;
    private const int ACTION_CHOI_MOI_CONFIRM    = 10001;
    private const int ACTION_DOI_TAI_KHOAN       = 1001;
    private const int ACTION_DOI_TAI_KHOAN_CONF  = 10004;
    private const int ACTION_CHON_SERVER         = 1002;
    private const int ACTION_CHOI_TIEP           = 1003;
    private const int ACTION_UPD_LINK_SV         = 20100;

    // Server select base (20000 + serverIndex)
    private const int ACTION_SERVER_BASE         = 20000;
    private const int ACTION_SERVER_MAX          = 20019;

    // ──────────────────────────────────────────────
    // Layout
    // ──────────────────────────────────────────────
    private const int ROW_HEIGHT    = 35;
    private const int ROW_H_SMALL   = 28;
    private const int MENU_TOP_PAD  = 50;

    private int popupW, popupH, popupX, popupY;

    // ──────────────────────────────────────────────
    // State
    // ──────────────────────────────────────────────
    private int indexRow = -1;
    public static ref bool isFromLogin => ref _S.isFromLogin;
    public static ref string[] menu => ref _S.menu;
    public static ref string uname => ref _S.uname;
    public static ref string pass => ref _S.pass;
    public static ref string unameChange => ref _S.unameChange;
    public static ref string passChange => ref _S.passChange;
    public static ref int ipSelect => ref _S.ipSelect;
    public static ref Command cmdChoiMoi => ref _S.cmdChoiMoi;
    public static ref Command cmdDoiTaiKhoan => ref _S.cmdDoiTaiKhoan;
    public static ref Command cmdChoiTiep => ref _S.cmdChoiTiep;
    public static ref Command cmdChonServer => ref _S.cmdChonServer;
    public static ref Command cmdUpdLinkSv => ref _S.cmdUpdLinkSv;
    public static ref Command[][] cmd => ref _S.cmd;

    public bool   isFAQ;
    public string listFAQ     = string.Empty;
    public string titleFAQ;
    public string subtitleFAQ;
    public string randomResuft;

    // ══════════════════════════════════════════════
    // Server helpers
    // ══════════════════════════════════════════════
    public static void loadIP()
    {
        ipSelect = loadIndexServer();
        bool validIndex = ipSelect >= 0 && ipSelect < GameMidlet.nameServer.Length;
        loadInfoIp(validIndex ? ipSelect : GameMidlet.GetWorldIndex());
    }

    public static void loadInfoIp(int index)
    {
        if (Session_ME.gI().isConnected())
            Session_ME.gI().close();

        ipSelect                  = index;
        saveIndexServer(ipSelect);
        GameMidlet.IP             = GameMidlet.ipList[ipSelect];
        GameMidlet.PORT           = GameMidlet.portList[ipSelect];
        GameMidlet.serverLogin    = GameMidlet.serverLoginList[ipSelect];
        mResources.loadLanguage(GameMidlet.language[ipSelect]);
        GameCanvas.menu.menuSelectedItem = GameMidlet.serverST[ipSelect];
        GameCanvas.connect(5);
    }

    public static void saveIndexServer(int index) => RMS.saveRMSInt("indServer", index);
    public static int  loadIndexServer()           => RMS.loadRMSInt("indServer");

    // ══════════════════════════════════════════════
    // switchToMe
    // ══════════════════════════════════════════════
    public override void switchToMe()
    {
        Handle.Stop();

        // Kiemduyet flag
        GameCanvas.isKiemduyet = (RMS.loadRMSInt("isKiemduyet") == 0);

        // Background
        GameScr.gH = GameCanvas.h;
        GameCanvas.loadBG(GameCanvas.typeBg == 2 ? 0 : TileMap.bgID);

        base.switchToMe();

        if (GameScr.instance != null)
            GameScr.instance = null;

        // Random background tile (skip 5 & 6)
        TileMap.bgID = (sbyte)(mSystem.currentTimeMillis() % 9);
        if (TileMap.bgID == 5 || TileMap.bgID == 6)
            TileMap.bgID = 4;

        GameScr.loadCamera(true);
        GameScr.cmx = 100;

        // Left command
        left = new Command("Cài Đặt", this, ACTION_OPEN_SETTINGS, null);
        RecalculateLayout();

        // Row selection
        indexRow = (GameCanvas.isTouch && !Main.isPC) ? -1 : 0;

        // Build commands once
        if (cmdChoiMoi == null)
        {
            string okLabel = GameCanvas.isTouch ? string.Empty : mResources.OK;
            cmdChoiMoi     = new Command(okLabel, this, ACTION_CHOI_MOI,      null);
            cmdDoiTaiKhoan = new Command(okLabel, this, ACTION_DOI_TAI_KHOAN, null);
            cmdChonServer  = new Command(okLabel, this, ACTION_CHON_SERVER,   null);
            cmdChoiTiep    = new Command(okLabel, this, ACTION_CHOI_TIEP,     null);
            cmdUpdLinkSv   = new Command(okLabel, this, ACTION_UPD_LINK_SV,   null);

            cmd = new Command[2][]
            {
                new Command[] { cmdChoiMoi,  cmdDoiTaiKhoan, cmdChonServer, cmdUpdLinkSv },
                new Command[] { cmdChoiTiep, cmdDoiTaiKhoan, cmdChonServer, cmdUpdLinkSv }
            };
        }

        // Load saved credentials
        uname = RMS.loadRMSString("acc")  ?? string.Empty;
        pass  = RMS.loadRMSString("pass") ?? string.Empty;

        // Menu items
        bool hasAccount = !uname.Equals(string.Empty) || !unameChange.Equals(string.Empty);
        menu = new string[]
        {
            hasAccount ? mResources.COUNTINUE_PLAY : mResources.NEW_PLAY,
            mResources.CHANGE_ACC,
            mResources.SERVER,
            mResources.UPDATE_LINKSV
        };

        // Restore server selection
        int savedServer = loadIndexServer();
        int worldIdx    = GameMidlet.GetWorldIndex();
        bool validSaved = savedServer >= 0 && savedServer < GameMidlet.ipList.Length;

        GameCanvas.menu.menuSelectedItem = validSaved ? savedServer   : worldIdx;
        GameMidlet.IP                    = validSaved ? GameMidlet.ipList[savedServer] : GameMidlet.ipList[worldIdx];

        // Random seed (first run)
        if (RMS.loadRMSString("random") == null)
            RMS.saveRMSString("random", randomNumberlist());

        // Title image
        if (LoginScr.imgTitle == null)
            LoginScr.imgTitle = GameCanvas.loadImage("/tt");
    }

    public void RecalculateLayout()
    {
        bool smallScreen = (GameCanvas.w == 128 || GameCanvas.h <= 208);
        popupW = smallScreen ? 126 : 196;
        popupH = smallScreen ? 160 : 182;
        popupX = GameCanvas.getVisibleWidth() / 2 - popupW / 2;
        int cmdY = GameCanvas.getCmdBarY();
        popupY = System.Math.Max(16, (cmdY - popupH) / 2 + 12);
        if (GameCanvas.h <= 250) popupY -= 8;

        if (left != null)
            left.setpos(GameCanvas.getSafeLeftPad(), GameCanvas.getCmdBarY());
    }

    // ══════════════════════════════════════════════
    // Paint
    // ══════════════════════════════════════════════
    public override void paint(mGraphics g)
    {
        // Background
        g.setColor(0);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
        GameCanvas.paintBGGameScr(g);

        // Title image (centered cleanly above menu rows)
        if (LoginScr.imgTitle != null)
        {
            int titleCenterX = popupX + popupW / 2;
            int titleCenterY = System.Math.Max(LoginScr.imgTitle.getHeight() / 2 + 4, popupY + 8);
            g.drawImage(LoginScr.imgTitle, titleCenterX, titleCenterY, mGraphics.HCENTER | mGraphics.VCENTER);
        }

        // Ensure menu has selection on non-touch
        if (!GameCanvas.isTouch && GameCanvas.menu.menuSelectedItem == -1)
            GameCanvas.menu.menuSelectedItem = 0;

        int menuTop = popupY + MENU_TOP_PAD;

        for (int i = 0; i < menu.Length; i++)
        {
            int rowX = popupX + 10;
            int rowY = menuTop + i * ROW_HEIGHT;
            int rowW = popupW - 20;

            bool isHeld = GameCanvas.isTouch && GameCanvas.isPointerDown
                && GameCanvas.isPointerHoldIn(rowX, rowY, rowW, ROW_H_SMALL);
            bool isActive = (i == indexRow) || isHeld;

            // X6 Obsidian rounded 8px menu card (arc = 16 => radius = 8px)
            g.fillRoundRectAlpha(rowX - 1, rowY + 2, rowW + 2, ROW_H_SMALL, 18, 0x000000, 0.38f);
            g.fillRoundRectAlpha(rowX, rowY, rowW, ROW_H_SMALL, 16,
                isActive ? Paint.OBSIDIAN_CARD_ACTIVE : Paint.OBSIDIAN_CARD_BG, 0.95f);
            Paint.PaintTabCardDecor(g, rowX, rowY, rowW, ROW_H_SMALL, isActive, i * 29 + 13, true);
            g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.94f);
            g.drawRoundRectThickness(rowX - 1, rowY - 1, rowW + 2, ROW_H_SMALL + 2, 18, 18, 1f);
            g.setColor(isActive ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_GOLD_BORDER);
            g.drawRoundRect(rowX, rowY, rowW, ROW_H_SMALL, 16, 16);

            // Row label (strictly centered vertically & horizontally across all 4 rows)
            string label = GetMenuLabel(i);
            mFont.tahoma_7b_white.drawStringVCenter(g, label, rowX + rowW / 2, rowY, ROW_H_SMALL, mFont.CENTER);
        }

        base.paint(g);
    }

    private string GetMenuLabel(int i)
    {
        bool noAccount = uname.Equals(string.Empty) && unameChange.Equals(string.Empty);

        switch (i)
        {
            case 0:
                if (noAccount) return menu[0];
                string displayName = !unameChange.Equals(string.Empty)   ? unameChange
                                   : !uname.StartsWith("tmpusr")         ? uname
                                   : string.Empty;
                return menu[0] + (displayName.Equals(string.Empty) ? string.Empty : ": " + displayName);

            case 2:
                return menu[2] + GameMidlet.nameServer[loadIndexServer()];

            default:
                return menu[i];
        }
    }

    // ══════════════════════════════════════════════
    // Update
    // ══════════════════════════════════════════════
    public override void update()
    {
        int row    = uname.Equals(string.Empty) && unameChange.Equals(string.Empty) ? 0 : 1;
        Command[] currentCmd = cmd[row];

        if (indexRow >= 0 && indexRow < currentCmd.Length)
            center = currentCmd[indexRow];

        if (left != null)
            left.setpos(GameCanvas.getSafeLeftPad(), GameCanvas.getCmdBarY());

        GameScr.cmx++;
        if (GameScr.cmx > GameCanvas.w * 3 + 100)
            GameScr.cmx = 100;

        base.update();
    }

    // ══════════════════════════════════════════════
    // UpdateKey
    // ══════════════════════════════════════════════
    public override void updateKey()
    {
        // D-pad navigation
        bool navUp = GameCanvas.keyPressedz[2] || GameCanvas.keyPressedz[4]
            || (Main.isPC && (GameCanvas.keyPressedz[24] || GameCanvas.keyPressedz[23] || GameCanvas.keyPressedz[16] || GameCanvas.keyPressedz[18]));
        bool navDown = GameCanvas.keyPressedz[8] || GameCanvas.keyPressedz[6]
            || (Main.isPC && (GameCanvas.keyPressedz[25] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[17] || GameCanvas.keyPressedz[19]));
        if (navUp)
        {
            indexRow = (indexRow <= 0) ? (menu.Length - 1) : (indexRow - 1);
        }
        else if (navDown)
        {
            indexRow = (indexRow < 0 || indexRow >= menu.Length - 1) ? 0 : (indexRow + 1);
        }

        // Touch / pointer
        int menuTop = popupY + MENU_TOP_PAD;
        int totalH = menu.Length * ROW_HEIGHT;
        if (GameCanvas.isPointerJustRelease &&
            GameCanvas.isPointerHoldIn(popupX + 10, menuTop, popupW - 20, totalH))
        {
            if (GameCanvas.isPointerClick)
                indexRow = (GameCanvas.py - menuTop) / ROW_HEIGHT;

            PerformCurrentRow();
        }

        base.updateKey();
        GameCanvas.clearKeyPressed();
    }

    private void PerformCurrentRow()
    {
        int row = (uname.Equals(string.Empty) && unameChange.Equals(string.Empty)) ? 0 : 1;
        Command[] currentCmd = cmd[row];
        if (indexRow >= 0 && indexRow < currentCmd.Length)
            currentCmd[indexRow].performAction();
    }

    // ══════════════════════════════════════════════
    // Server selection dialog
    // ══════════════════════════════════════════════
    protected void doSelectServer()
    {
        if (GameMidlet.indexClient != 0)
        {
            // Single-client mode: jump directly to world server
            GameCanvas.menu.showMenu = false;
            GameMidlet.IP            = GameMidlet.ipList[GameMidlet.GetWorldIndex()];
            saveIndexServer(GameMidlet.GetWorldIndex());
            return;
        }

        MyVector myVector = new MyVector();

        // Hiện toàn bộ server nhận từ nsodragons.txt.
        // Bản cũ chia theo language/isWorldver nên nếu tất cả server đều language=0
        // thì GetLastIndex() trả 0 và menu chỉ hiện server đầu tiên.
        int start = 0;
        int end = GameMidlet.nameServer.Length - 1;

        for (int i = start; i <= end; i++)
            myVector.addElement(new Command(GameMidlet.nameServer[i], this, ACTION_SERVER_BASE + i, null));

        GameCanvas.menu.startAt(myVector, 0);

        int saved = loadIndexServer();
        if (saved >= 0 && saved < GameMidlet.serverST.Length)
            GameCanvas.menu.menuSelectedItem = GameMidlet.serverST[saved];
    }

    // ══════════════════════════════════════════════
    // FAQ
    // ══════════════════════════════════════════════
    public void doViewFAQ()
    {
        // BUG FIX: original condition was always true (!x || !x)
        // Only connect if actually needed (listFAQ not yet loaded)
        if (listFAQ.Equals(string.Empty) && !Session_ME.connected)
        {
            isFAQ = true;
            GameCanvas.connect(6);
        }
        GameCanvas.startWaitDlg();
    }

    // ══════════════════════════════════════════════
    // Account helpers
    // ══════════════════════════════════════════════
    public static bool isVirtualAcc()
    {
        return uname != null && (uname.StartsWith("tmpusr") || uname.Equals(string.Empty));
    }

    public static string randomNumberlist()
    {
        var sb = new System.Text.StringBuilder(12);
        for (int i = 0; i < 12; i++)
            sb.Append(Res.random(0, 9));
        return sb.ToString();
    }

    // ══════════════════════════════════════════════
    // Pending account change helper
    // ══════════════════════════════════════════════
    private void ApplyPendingAccountChange()
    {
        if (unameChange.Equals(string.Empty)) return;
        uname       = unameChange;
        pass        = passChange;
        unameChange = string.Empty;
        passChange  = string.Empty;
        RMS.saveRMSString("acc",  uname);
        RMS.saveRMSString("pass", pass);
    }

    // ══════════════════════════════════════════════
    // Screen / zoom change helper
    // ══════════════════════════════════════════════
    private static void ApplyResolution(int idAction)
    {
        if (!Main.isMayTinh) return;

        int w = 1024, h = 600;
        switch (idAction)
        {
            case ACTION_SCREEN_480_320:  w = 480;  h = 320;  break;
            case ACTION_SCREEN_960_640:  w = 960;  h = 640;  break;
            case ACTION_SCREEN_1280_720: w = 1280; h = 720;  break;
            case ACTION_SCREEN_1440_810: w = 1440; h = 810;  break;
            case ACTION_SCREEN_1778_1000:w = 1778; h = 1000; break;
            // ACTION_SCREEN_1024_600 → default values above
        }
        global::X6Manager.ApplySharedPcResolution(w, h);
    }

    private static void ApplyZoom(int idAction)
    {
        int zoom = idAction - ACTION_ZOOM_1 + 1;
        global::X6Manager.ApplySharedZoom(zoom);
    }

    // ══════════════════════════════════════════════
    // perform (IActionListener)
    // ══════════════════════════════════════════════
    public void perform(int idAction, object p)
    {
        // ── Server select (dynamic range) ──────────
        if (idAction >= ACTION_SERVER_BASE && idAction <= ACTION_SERVER_MAX)
        {
            int serverIdx = idAction - ACTION_SERVER_BASE;
            if (Session_ME.gI().isConnected()) Session_ME.gI().close();
            GameCanvas.menu.showMenu         = false;
            GameMidlet.IP                    = GameMidlet.ipList[serverIdx];
            GameMidlet.PORT                  = GameMidlet.portList[serverIdx];
            GameMidlet.serverLogin           = GameMidlet.serverLoginList[serverIdx];
            saveIndexServer(serverIdx);
            GameCanvas.menu.menuSelectedItem = GameMidlet.serverST[serverIdx];
            GameCanvas.connect(7);
            return;
        }

        switch (idAction)
        {
            // ── Settings menu ─────────────────────
            case ACTION_OPEN_SETTINGS:
            {
                var v = new MyVector();
                v.addElement(new Command(Main.isMayTinh ? "Màn Hình" : "Xoay màn hình", this, ACTION_OPEN_SCREEN_MENU, null));
                v.addElement(new Command("Chọn FPS (" + NsoFPS.Label() + ")", this, ACTION_OPEN_FPS_MENU, null));
                v.addElement(new Command("Chọn Zoom Level", this, ACTION_OPEN_ZOOM_MENU,     null));
                v.addElement(new Command("Reset Game",      this, ACTION_RESET_GAME_CONFIRM, null));
                GameCanvas.menu.startAt(v, 0);
                break;
            }

            case ACTION_OPEN_SCREEN_MENU:
            {
                var v = new MyVector();
                if (Main.isMayTinh)
                {
                    int curW, curH;
                    global::Main.GetSavedPcResolution(out curW, out curH);
                    v.addElement(new Command("480x320"   + ((curW == 480  && curH == 320)  ? " (Đang dùng)" : string.Empty), this, ACTION_SCREEN_480_320,   null));
                    v.addElement(new Command("960x640"   + ((curW == 960  && curH == 640)  ? " (Đang dùng)" : string.Empty), this, ACTION_SCREEN_960_640,   null));
                    v.addElement(new Command("1024x600"  + ((curW == 1024 && curH == 600)  ? " (Đang dùng)" : string.Empty), this, ACTION_SCREEN_1024_600,  null));
                    v.addElement(new Command("1280x720"  + ((curW == 1280 && curH == 720)  ? " (Đang dùng)" : string.Empty), this, ACTION_SCREEN_1280_720,  null));
                    v.addElement(new Command("1440x810"  + ((curW == 1440 && curH == 810)  ? " (Đang dùng)" : string.Empty), this, ACTION_SCREEN_1440_810,  null));
                    v.addElement(new Command("1778x1000" + ((curW == 1778 && curH == 1000) ? " (Đang dùng)" : string.Empty), this, ACTION_SCREEN_1778_1000, null));
                }
                else
                {
                    int curMode = global::Main.GetMobileOrientationMode();
                    v.addElement(new Command("Ngang trái"       + ((curMode == global::Main.ORIENTATION_LANDSCAPE_LEFT)       ? " (Đang dùng)" : string.Empty), this, ACTION_ORIENTATION_LEFT, null));
                    v.addElement(new Command("Ngang phải"       + ((curMode == global::Main.ORIENTATION_LANDSCAPE_RIGHT)      ? " (Đang dùng)" : string.Empty), this, ACTION_ORIENTATION_RIGHT, null));
                    v.addElement(new Command("Tự xoay ngang"    + ((curMode == global::Main.ORIENTATION_AUTO_LANDSCAPE)       ? " (Đang dùng)" : string.Empty), this, ACTION_ORIENTATION_AUTO, null));
                    v.addElement(new Command("Dọc"              + ((curMode == global::Main.ORIENTATION_PORTRAIT)             ? " (Đang dùng)" : string.Empty), this, ACTION_ORIENTATION_PORTRAIT, null));
                    v.addElement(new Command("Dọc ngược"        + ((curMode == global::Main.ORIENTATION_PORTRAIT_UPSIDE_DOWN) ? " (Đang dùng)" : string.Empty), this, ACTION_ORIENTATION_PORTRAIT_UPSIDE_DOWN, null));
                    v.addElement(new Command("Tự xoay tất cả"   + ((curMode == global::Main.ORIENTATION_AUTO_ALL)             ? " (Đang dùng)" : string.Empty), this, ACTION_ORIENTATION_AUTO_ALL, null));
                }
                GameCanvas.menu.startAt(v, 0);
                break;
            }

            case ACTION_SCREEN_480_320:
            case ACTION_SCREEN_960_640:
            case ACTION_SCREEN_1024_600:
            case ACTION_SCREEN_1280_720:
            case ACTION_SCREEN_1440_810:
            case ACTION_SCREEN_1778_1000:
                if (!Main.isMayTinh) break;
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                ApplyResolution(idAction);
                break;

            case ACTION_ORIENTATION_LEFT:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ApplySharedMobileOrientation(global::Main.ORIENTATION_LANDSCAPE_LEFT);
                break;

            case ACTION_ORIENTATION_RIGHT:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ApplySharedMobileOrientation(global::Main.ORIENTATION_LANDSCAPE_RIGHT);
                break;

            case ACTION_ORIENTATION_AUTO:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ApplySharedMobileOrientation(global::Main.ORIENTATION_AUTO_LANDSCAPE);
                break;

            case ACTION_ORIENTATION_PORTRAIT:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ApplySharedMobileOrientation(global::Main.ORIENTATION_PORTRAIT);
                break;

            case ACTION_ORIENTATION_PORTRAIT_UPSIDE_DOWN:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ApplySharedMobileOrientation(global::Main.ORIENTATION_PORTRAIT_UPSIDE_DOWN);
                break;

            case ACTION_ORIENTATION_AUTO_ALL:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ApplySharedMobileOrientation(global::Main.ORIENTATION_AUTO_ALL);
                break;


            case ACTION_OPEN_FPS_MENU:
            {
                var v = new MyVector();
                int curFps = global::NsoFPS.CurrentFPS;
                v.addElement(new Command("60 FPS"  + ((curFps == global::NsoFPS.FPS_60)  ? " (Đang dùng)" : string.Empty), this, ACTION_FPS_60,  null));
                v.addElement(new Command("90 FPS"  + ((curFps == global::NsoFPS.FPS_90)  ? " (Đang dùng)" : string.Empty), this, ACTION_FPS_90,  null));
                v.addElement(new Command("120 FPS" + ((curFps == global::NsoFPS.FPS_120) ? " (Đang dùng)" : string.Empty), this, ACTION_FPS_120, null));
                GameCanvas.menu.startAt(v, 0);
                break;
            }

            case ACTION_FPS_60:
                global::X6Manager.ApplySharedFPS(60);
                GameCanvas.startOKDlg("Đã đổi FPS: 60");
                break;

            case ACTION_FPS_90:
                global::X6Manager.ApplySharedFPS(90);
                GameCanvas.startOKDlg("Đã đổi FPS: 90");
                break;

            case ACTION_FPS_120:
                global::X6Manager.ApplySharedFPS(120);
                GameCanvas.startOKDlg("Đã đổi FPS: 120");
                break;

            case ACTION_OPEN_ZOOM_MENU:
            {
                var v = new MyVector();
                int curZoom = global::X6Manager.GetActiveZoomLevel();
                bool highResMobile = !Main.isPC && UnityEngine.Screen.height >= 720;
                if (!highResMobile)
                {
                    v.addElement(new Command("Zoom 1" + ((curZoom == 1) ? " (Đang dùng)" : string.Empty), this, ACTION_ZOOM_1, null));
                }
                v.addElement(new Command("Zoom 2" + ((curZoom == 2) ? " (Đang dùng)" : string.Empty), this, ACTION_ZOOM_2, null));
                v.addElement(new Command("Zoom 3" + ((curZoom == 3) ? " (Đang dùng)" : string.Empty), this, ACTION_ZOOM_3, null));
                v.addElement(new Command("Zoom 4" + ((curZoom == 4) ? " (Đang dùng)" : string.Empty), this, ACTION_ZOOM_4, null));
                GameCanvas.menu.startAt(v, 0);
                break;
            }

            case ACTION_ZOOM_1:
            case ACTION_ZOOM_2:
            case ACTION_ZOOM_3:
            case ACTION_ZOOM_4:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                ApplyZoom(idAction);
                break;

            // ── Reset game ───────────────────────
            case ACTION_RESET_GAME_CONFIRM:
                GameCanvas.startYesNoDlg(
                    "Bạn có muốn reset game?",
                    new Command(mResources.OK,  this, ACTION_RESET_GAME, null),
                    new Command(mResources.NO,  GameCanvas.instance, 8882, null));
                break;

            case ACTION_RESET_GAME:
                GameCanvas.menu.showMenu = false;
                GameCanvas.endDlg();
                global::X6Manager.ResetGameAllTabs();
                break;

            // ── Chơi mới ─────────────────────────
            case ACTION_CHOI_MOI:
                if (isVirtualAcc() && !uname.Equals(string.Empty))
                {
                    GameCanvas.startYesNoDlg(
                        mResources.NEW_ACC_ARLET,
                        new Command(mResources.COUNTINUE_PLAY, this, ACTION_CHOI_MOI_CONFIRM, null),
                        new Command(mResources.NO, GameCanvas.instance, 8882, null));
                    break;
                }
                doViewFAQ();
                Service.gI().login("-1", "12345", "2.5.1");
                break;

            case ACTION_CHOI_MOI_CONFIRM:
                doViewFAQ();
                Service.gI().login("-1", "12345", "2.5.1");
                ApplyPendingAccountChange();
                break;

            // ── Đổi tài khoản ────────────────────
            case ACTION_DOI_TAI_KHOAN:
                if (isVirtualAcc() && !uname.Equals(string.Empty) && unameChange.Equals(string.Empty))
                {
                    GameCanvas.startYesNoDlg(
                        mResources.NEW_ACC_ARLET,
                        new Command(mResources.COUNTINUE, this, ACTION_DOI_TAI_KHOAN_CONF, null),
                        new Command(mResources.NO, GameCanvas.instance, 8882, null));
                }
                else
                {
                    GameCanvas.loginScr.switchToMe();
                }
                break;

            case ACTION_DOI_TAI_KHOAN_CONF:
                GameCanvas.currentDialog = null;
                GameCanvas.loginScr.switchToMe();
                break;

            // ── Chọn server ──────────────────────
            case ACTION_CHON_SERVER:
                doSelectServer();
                break;

            // ── Chơi tiếp ────────────────────────
            case ACTION_CHOI_TIEP:
                doViewFAQ();
                ApplyPendingAccountChange();
                Service.gI().login(uname, pass, "2.5.1");
                break;

            // ── Cập nhật link server ─────────────
            case ACTION_UPD_LINK_SV:
                GameCanvas.startWaitDlg();
                GameMidlet.getStrSv();
                GameCanvas.endDlg();
                break;
        }
    }
}