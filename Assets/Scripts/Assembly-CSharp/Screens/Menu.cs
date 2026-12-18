using System;
using UnityEngine;

public class Menu
{

    public sealed class __TabState
    {
        public int[] menuTemY;
        public int cmtoX;
        public int cmx;
        public int cmxLim;
        public int xc;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Menu;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Menu = s;
            }
            return s;
        }
    }
    public bool showMenu, disableClose, pointerIsDowning, isDownWhenRunning, showbyServer;
    public MyVector menuItems;
    public int menuSelectedItem, menuX, menuY, menuW = 60, menuH = 60, w, tDelay;
    public bool[] isNotClose;
    public long timeStart;
    public static ref int[] menuTemY => ref _S.menuTemY;
    public static ref int cmtoX => ref _S.cmtoX;
    public static ref int cmx => ref _S.cmx;
    public static ref int cmxLim => ref _S.cmxLim;
    public static ref int xc => ref _S.xc;

    private Command left = new Command(mResources.SELECT, 0);
    private Command right = GameCanvas.isTouch ? null : new Command(mResources.CLOSE, 0, GameCanvas.w - 71, GameCanvas.h - mScreen.cmdH + 1);
    private Command center;
    private bool trans, touch, close, isClose;
    private int pointerDownTime, pointerDownFirstX, waitToPerform;
    public sbyte wait;

    // ─── Native Mobile Sub-pixel Physics State ────────────────────
    private const float MAX_FLING_SPEED = 40f;
    private const float INERTIA_DECAY = 0.92f;
    private const float STOP_VEL_EPS = 0.25f;
    private const float RUNNING_TAP_GUARD_VEL = 2.5f;
    private const float RUBBER_RESISTANCE = 0.35f;
    private const float MAX_OVERSCROLL = 40f;
    private const float SPRING_RETURN_FACTOR = 0.22f;
    private const float SNAP_POS_EPS = 0.5f;
    private const int TAP_SLOP_PX = 12;

    private float _fPosX;
    private float _fVelX;
    private float _emaVelX;
    private float _preTouchVelX;
    private readonly float[] _velWindowX = new float[5];
    private int _velSamplesX;
    private int _stillFramesX;
    private int _lastPx;
    private bool _hasTargetX;
    private float _fTargetX;
    private int _lastSyncedCmx;
    private int _lastSyncedCmtoX;

    private void ResetVelocityWindow()
    {
        for (int i = 0; i < _velWindowX.Length; i++) _velWindowX[i] = 0f;
        _velSamplesX = 0;
        _stillFramesX = 0;
        _emaVelX = 0f;
    }

    private void PushVelocitySample(float scrollDelta)
    {
        for (int i = _velWindowX.Length - 1; i > 0; i--)
        {
            _velWindowX[i] = _velWindowX[i - 1];
        }
        _velWindowX[0] = scrollDelta;
        if (Mathf.Abs(scrollDelta) > 0.01f)
        {
            _emaVelX = (_velSamplesX == 0) ? scrollDelta : (_emaVelX * 0.42f + scrollDelta * 0.58f);
            _velSamplesX++;
            _stillFramesX = 0;
        }
        else
        {
            _stillFramesX++;
            _emaVelX *= 0.65f;
        }
    }

    private float ComputeReleaseVelocity()
    {
        if (_stillFramesX > 4 || _velSamplesX == 0) return 0f;
        float weighted = _velWindowX[0] * 0.35f
            + _velWindowX[1] * 0.28f
            + _velWindowX[2] * 0.20f
            + _velWindowX[3] * 0.11f
            + _velWindowX[4] * 0.06f;
        float v = (Mathf.Abs(_emaVelX) > Mathf.Abs(weighted))
            ? (_emaVelX * 0.65f + weighted * 0.35f)
            : weighted;
        v *= 1.15f;
        if (isDownWhenRunning && v * _preTouchVelX > 0f && Mathf.Abs(v) > 2.5f && pointerDownTime < 22)
        {
            v += _preTouchVelX * 0.35f;
        }
        v = Mathf.Clamp(v, -MAX_FLING_SPEED, MAX_FLING_SPEED);
        return (Mathf.Abs(v) >= STOP_VEL_EPS) ? v : 0f;
    }

    private static float ApplyRubberDrag(float pos, float scrollDelta, int lim)
    {
        if (Mathf.Abs(scrollDelta) < 0.001f) return pos;
        float maxOver = (lim > 0) ? MAX_OVERSCROLL : 16f;
        float next;
        if (pos < 0f)
        {
            if (scrollDelta < 0f)
            {
                float t = Mathf.Clamp01(-pos / maxOver);
                next = pos + scrollDelta * (RUBBER_RESISTANCE * (1f - 0.65f * t));
            }
            else next = pos + scrollDelta;
        }
        else if (pos > lim)
        {
            if (scrollDelta > 0f)
            {
                float t = Mathf.Clamp01((pos - lim) / maxOver);
                next = pos + scrollDelta * (RUBBER_RESISTANCE * (1f - 0.65f * t));
            }
            else next = pos + scrollDelta;
        }
        else
        {
            float raw = pos + scrollDelta;
            if (raw < 0f) next = raw * RUBBER_RESISTANCE;
            else if (raw > lim) next = lim + (raw - lim) * RUBBER_RESISTANCE;
            else next = raw;
        }
        return Mathf.Clamp(next, -maxOver, lim + maxOver);
    }

    private void SyncFromExternalInts()
    {
        if (cmx != _lastSyncedCmx)
        {
            _fPosX = cmx;
            _fVelX = 0f;
            _hasTargetX = false;
            _lastSyncedCmx = cmx;
        }
        if (cmtoX != _lastSyncedCmtoX)
        {
            _fTargetX = Mathf.Clamp(cmtoX, 0, cmxLim);
            _fVelX = 0f;
            _hasTargetX = Mathf.Abs(_fTargetX - _fPosX) >= SNAP_POS_EPS;
            if (!_hasTargetX) _fPosX = _fTargetX;
            _lastSyncedCmtoX = cmtoX;
        }
    }

    private void SyncToPublicInts()
    {
        cmx = Mathf.RoundToInt(_fPosX);
        if (!_hasTargetX)
        {
            cmtoX = Mathf.Clamp(cmx, 0, cmxLim);
            _lastSyncedCmtoX = cmtoX;
        }
        _lastSyncedCmx = cmx;
    }

    private int ComputeMenuItemAt(int px)
    {
        if (menuItems == null || menuItems.size() == 0) return -1;
        int effX = Mathf.Clamp(cmx, 0, cmxLim);
        int idx = (effX + px - menuX) / System.Math.Max(1, menuW);
        return (idx >= 0 && idx < menuItems.size()) ? idx : -1;
    }

    // ─── Khởi động ───────────────────────────────────────────────
    public void startWithoutCloseButton(MyVector items, int pos) { startAt(items, pos); disableClose = true; }

    public void startAt(MyVector items, int pos)
    {
        if (showMenu || items.size() == 0) return;

        bool isPort = GameCanvas.isPortraitUI();
        menuW = isPort ? 45 : 60;
        menuH = isPort ? 45 : 60;

        // Reset state
        showbyServer = isClose = touch = close = false;
        disableClose = false;
        pointerIsDowning = false;
        isDownWhenRunning = false;
        pointerDownTime = 0;
        waitToPerform = 0;
        tDelay = 0;
        menuItems = items;
        isNotClose = new bool[items.size()];   // bool[] mặc định false, khỏi vòng lặp init
        ChatPopup.currentMultilineChatPopup = null;
        InfoDlg.hide();

        // Tính caption split một lần
        int count = items.size();
        menuTemY = new int[count];
        int wrapW = isPort ? (menuW - 6) : (menuW - 10);
        float prevSize = mFont.tahoma_7_yellow.customSize;
        try
        {
            if (isPort) mFont.tahoma_7_yellow.customSize = 5.2f;
            for (int i = 0; i < count; i++)
            {
                var cmd = (Command)items.elementAt(i);
                cmd.subCaption = null;
                int tw = mFont.tahoma_7_yellow.getWidth(cmd.caption);
                if (tw > wrapW)
                    cmd.subCaption = mFont.tahoma_7_yellow.splitFontArray(cmd.caption, wrapW);
                menuTemY[i] = GameCanvas.h;          // init luôn trong vòng lặp này
            }
        }
        finally
        {
            mFont.tahoma_7_yellow.customSize = prevSize;
        }

        int safeL = GameCanvas.getSafeLeftPad();
        int safeR = GameCanvas.getSafeRightPad();
        int visW = GameCanvas.getVisibleWidth();
        int availW = System.Math.Max(menuW, visW - safeL - safeR);
        int totalW = count * menuW;
        menuX = (totalW <= availW) ? (safeL + (availW - totalW) / 2) : safeL;
        menuY = GameCanvas.getBottomSafeBaselineY() - menuH;
        w = System.Math.Min(totalW - 1, availW);
        cmxLim = System.Math.Max(0, totalW - availW);
        if (right != null)
        {
            int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
            right.setpos(GameCanvas.getSafeRightX(btnW), GameCanvas.getCmdBarY());
        }
        cmtoX = cmx = 0;
        _fPosX = 0f;
        _fVelX = 0f;
        _preTouchVelX = 0f;
        _hasTargetX = false;
        _fTargetX = 0f;
        _lastSyncedCmx = 0;
        _lastSyncedCmtoX = 0;
        ResetVelocityWindow();
        xc = 50;
        showMenu = true;
        menuSelectedItem = (GameCanvas.isTouch && !Main.isPC) ? -1 : 0;
        mScreen.keyTouch = -1;
    }

    public void RecalculateLayout()
    {
        if (!showMenu || menuItems == null || menuItems.size() == 0) return;
        bool isPort = GameCanvas.isPortraitUI();
        menuW = isPort ? 45 : 60;
        menuH = isPort ? 45 : 60;
        int count = menuItems.size();
        int safeL = GameCanvas.getSafeLeftPad();
        int safeR = GameCanvas.getSafeRightPad();
        int visW = GameCanvas.getVisibleWidth();
        int availW = System.Math.Max(menuW, visW - safeL - safeR);
        int totalW = count * menuW;
        menuX = (totalW <= availW) ? (safeL + (availW - totalW) / 2) : safeL;
        menuY = GameCanvas.getBottomSafeBaselineY() - menuH;
        w = System.Math.Min(totalW - 1, availW);
        cmxLim = System.Math.Max(0, totalW - availW);
        if (cmx > cmxLim) cmx = cmxLim;
        if (cmtoX > cmxLim) cmtoX = cmxLim;
        _fPosX = Mathf.Clamp(_fPosX, 0f, cmxLim);
        _fTargetX = Mathf.Clamp(_fTargetX, 0f, cmxLim);
        _lastSyncedCmx = cmx;
        _lastSyncedCmtoX = cmtoX;
        if (right != null)
        {
            int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
            right.setpos(GameCanvas.getSafeRightX(btnW), GameCanvas.getCmdBarY());
        }
    }

    // ─── Input ────────────────────────────────────────────────────
    public void updateMenuKey()
    {
        if (!showMenu) return;
        if (wait > 0) { wait--; }
        if (isScrolling()) return;

        SyncFromExternalInts();

        bool pc = Main.isPC;
        bool j2me = global::J2meKeypadOverlay.IsActive;
        // Phím trái/phải
        bool pressLeft = pc
            ? (GameCanvas.keyPressedz[23] || GameCanvas.keyPressedz[24] || GameCanvas.keyPressedz[18] || GameCanvas.keyPressedz[16])
            : (GameCanvas.keyPressedz[2] || GameCanvas.keyPressedz[4] || (j2me && GameCanvas.keyPressedz[23]));
        bool pressRight = pc
            ? (GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25] || GameCanvas.keyPressedz[19] || GameCanvas.keyPressedz[17])
            : (GameCanvas.keyPressedz[8] || GameCanvas.keyPressedz[6] || (j2me && GameCanvas.keyPressedz[22]));
        if (pressLeft || pressRight)
        {
            int sz = menuItems.size();
            if ((pc || j2me) && menuSelectedItem < 0)
            {
                menuSelectedItem = pressLeft ? (sz - 1) : 0;
            }
            else
            {
                menuSelectedItem = pressLeft
                    ? (menuSelectedItem - 1 + sz) % sz
                    : (menuSelectedItem + 1) % sz;
            }

            cmtoX = System.Math.Clamp(menuSelectedItem * menuW + menuW - GameCanvas.w / 2, 0, cmxLim);
            if (menuSelectedItem == 0 || menuSelectedItem == sz - 1)
            {
                cmx = cmtoX;
                _fPosX = cmx;
                _fVelX = 0f;
                _hasTargetX = false;
                _lastSyncedCmx = cmx;
                _lastSyncedCmtoX = cmtoX;
            }
            else
            {
                _fTargetX = cmtoX;
                _fVelX = 0f;
                _hasTargetX = Mathf.Abs(_fTargetX - _fPosX) >= SNAP_POS_EPS;
                _lastSyncedCmtoX = cmtoX;
            }
        }
        else if (GameCanvas.keyPressedz[5])
        {
            if (center?.idAction > 0)
                (center.actionListener == GameScr.gI() ? (Action)(() => GameScr.gI().actionPerform(center.idAction, center.p))
                                                        : () => perform(center.idAction, center.p))();
            else
            {
                if (pc && menuSelectedItem < 0 && menuItems.size() > 0)
                    menuSelectedItem = 0;
                if (menuSelectedItem >= 0 && menuSelectedItem < menuItems.size())
                    waitToPerform = 2;
            }
        }
        else if (GameCanvas.keyPressedz[12])
        {
            if (left != null && left.idAction > 0) perform(left.idAction, left.p);
            else
            {
                if (pc && menuSelectedItem < 0 && menuItems.size() > 0)
                    menuSelectedItem = 0;
                if (menuSelectedItem >= 0 && menuSelectedItem < menuItems.size())
                    waitToPerform = 2;
            }
        }
        else if (!disableClose && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(right)))
        {
            close = isClose = true;
        }

        // Đóng khi chạm ngoài vùng menu
        if (wait <= 0 && !disableClose && GameCanvas.isPointerJustRelease
            && !GameCanvas.isPointer(menuX, menuY, w, menuH) && !pointerIsDowning)
        {
            if (!isScrolling())
            {
                pointerDownTime = pointerDownFirstX = 0;
                isClose = close = true;
                TrySendServerCancel();
            }
            GameCanvas.isPointerJustRelease = false;
            GameCanvas.isPointerClick = false;
            return;
        }

        HandlePointer();
        GameCanvas.clearKeyPressed();
        GameCanvas.clearKeyHold();
    }

    private void HandlePointer()
    {
        if (GameCanvas.isPointerDown)
        {
            if (!pointerIsDowning && GameCanvas.isPointer(menuX, menuY, w, menuH))
            {
                int px = GameCanvas.px;
                pointerDownFirstX = px;
                _lastPx = px;
                pointerIsDowning = true;
                pointerDownTime = 0;
                isDownWhenRunning = Mathf.Abs(_fVelX) > RUNNING_TAP_GUARD_VEL;
                _preTouchVelX = _fVelX;
                _fVelX = 0f;
                _hasTargetX = false;
                ResetVelocityWindow();
            }
            else if (pointerIsDowning)
            {
                int px = GameCanvas.px;
                pointerDownTime++;
                int dx = px - _lastPx;
                _lastPx = px;
                float scrollDelta = -dx;
                PushVelocitySample(scrollDelta);

                if (pointerDownTime > 5 && Res.abs(px - pointerDownFirstX) <= 3 && !isDownWhenRunning && menuSelectedItem == -1)
                {
                    menuSelectedItem = ComputeMenuItemAt(px);
                }
                if (Res.abs(px - pointerDownFirstX) > TAP_SLOP_PX && menuSelectedItem != -1)
                {
                    menuSelectedItem = -1;
                }
                if (dx != 0)
                {
                    _fPosX = ApplyRubberDrag(_fPosX, scrollDelta, cmxLim);
                    SyncToPublicInts();
                }
            }
        }

        if (!GameCanvas.isPointerJustRelease) return;

        if (!pointerIsDowning)
        {
            if (GameCanvas.isPointerClick && GameCanvas.isPointer(menuX, menuY, w, menuH) && Mathf.Abs(_fVelX) <= RUNNING_TAP_GUARD_VEL)
            {
                _fVelX = 0f;
                SyncToPublicInts();
                int fastIdx = ComputeMenuItemAt(GameCanvas.px);
                menuSelectedItem = fastIdx;
                pointerDownTime = 0;
                if (fastIdx >= 0) waitToPerform = 1;
                GameCanvas.isPointerJustRelease = false;
                GameCanvas.isPointerClick = false;
            }
            return;
        }

        int relPx = GameCanvas.px;
        int totalDisp = Res.abs(relPx - pointerDownFirstX);
        int lastStep = relPx - _lastPx;
        if (lastStep != 0) PushVelocitySample(-lastStep);

        GameCanvas.isPointerJustRelease = false;
        GameCanvas.isPointerClick = false;

        if (totalDisp < TAP_SLOP_PX && Mathf.Abs(_emaVelX) < 8f && !isDownWhenRunning)
        {
            _fVelX = 0f;
            SyncToPublicInts();
            int idx = ComputeMenuItemAt(relPx);
            menuSelectedItem = idx;
            pointerDownTime = 0;
            if (idx >= 0) waitToPerform = 10;
        }
        else if (menuSelectedItem >= 0 && menuSelectedItem < menuItems.size() && pointerDownTime > 5 && totalDisp < TAP_SLOP_PX && !isDownWhenRunning)
        {
            _fVelX = 0f;
            SyncToPublicInts();
            pointerDownTime = 0;
            waitToPerform = 1;
        }
        else
        {
            menuSelectedItem = -1;
            if (_fPosX >= 0f && _fPosX <= cmxLim)
            {
                _fVelX = ComputeReleaseVelocity();
            }
            else
            {
                _fVelX = 0f;
            }
            SyncToPublicInts();
        }

        pointerIsDowning = false;
        pointerDownTime = 0;
        GameCanvas.isPointerJustRelease = false;
        GameCanvas.isPointerClick = false;
    }

    // ─── Camera ───────────────────────────────────────────────────
    public void moveCamera()
    {
        SyncFromExternalInts();
        if (pointerIsDowning) return;

        if (_hasTargetX)
        {
            _fPosX += (_fTargetX - _fPosX) * 0.25f;
            if (Mathf.Abs(_fTargetX - _fPosX) < SNAP_POS_EPS)
            {
                _fPosX = _fTargetX;
                _hasTargetX = false;
            }
        }
        else
        {
            if (Mathf.Abs(_fVelX) >= STOP_VEL_EPS)
            {
                _fPosX += _fVelX;
                _fVelX *= INERTIA_DECAY;
                if (_fPosX < 0f || _fPosX > cmxLim)
                {
                    float maxOver = (cmxLim > 0) ? MAX_OVERSCROLL : 16f;
                    _fPosX = Mathf.Clamp(_fPosX, -maxOver, cmxLim + maxOver);
                    _fVelX *= 0.45f;
                    if (Mathf.Abs(_fVelX) < 0.75f) _fVelX = 0f;
                }
                if (Mathf.Abs(_fVelX) < STOP_VEL_EPS) _fVelX = 0f;
            }
            else
            {
                _fVelX = 0f;
            }

            if (_fPosX < 0f)
            {
                _fPosX += (0f - _fPosX) * SPRING_RETURN_FACTOR;
                if (Mathf.Abs(_fPosX) < SNAP_POS_EPS && Mathf.Abs(_fVelX) < 0.5f)
                {
                    _fPosX = 0f;
                    _fVelX = 0f;
                }
            }
            else if (_fPosX > cmxLim)
            {
                _fPosX += (cmxLim - _fPosX) * SPRING_RETURN_FACTOR;
                if (Mathf.Abs(cmxLim - _fPosX) < SNAP_POS_EPS && Mathf.Abs(_fVelX) < 0.5f)
                {
                    _fPosX = cmxLim;
                    _fVelX = 0f;
                }
            }
        }

        SyncToPublicInts();
    }

    // ─── Vẽ ──────────────────────────────────────────────────────
    public void paintMenu(mGraphics g)
    {
        g.translate(-g.getTranslateX(), -g.getTranslateY());
        g.setClip(menuX - 3, 0, w + 7, GameCanvas.h);
        g.translate(-cmx, 0);
        int count = menuItems.size();
        bool isPort = GameCanvas.isPortraitUI();
        int lineH = isPort ? 9 : 12;
        int cardRadius = isPort ? 6 : 7;
        for (int i = 0; i < count; i++)
        {
            int tileX = menuX + i * menuW;
            int tileY = menuTemY[i];
            int cx = tileX + menuW / 2;
            bool selected = (i == menuSelectedItem);
            int cardX = tileX + 2;
            int cardY = tileY + 2;
            int cardW = menuW - 4;
            int cardH = menuH - 4;
            Paint.PaintObsidianButton(g, cardX, cardY, cardW, cardH, selected, cardRadius);

            var cmd = (Command)menuItems.elementAt(i);
            string[] lines = cmd.subCaption ?? new[] { cmd.caption };
            int totalTextH = lines.Length * lineH;
            int startY = cardY + (cardH - totalTextH) / 2;
            mFont cardFont = selected ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow;
            for (int j = 0; j < lines.Length; j++)
            {
                if (isPort)
                    cardFont.drawStringVCenter2(g, lines[j], cx, startY + j * lineH, lineH, mFont.CENTER, 5.2f);
                else
                    cardFont.drawStringVCenter(g, lines[j], cx, startY + j * lineH, lineH, mFont.CENTER);
            }
        }
        g.translate(-g.getTranslateX(), -g.getTranslateY());
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        var closeCmd = disableClose ? null : right;
        GameCanvas.paintz.paintCmdBar(g, GameCanvas.isTouch ? null : left, center, closeCmd);
    }

    // ─── Update ───────────────────────────────────────────────────
    public void updateMenu()
    {
        moveCamera();
        bool timedOut = (mSystem.currentTimeMillis() - timeStart) / 1000 > 5;

        if (!isClose)
        {
            tDelay++;
            for (int i = 0; i < menuTemY.Length; i++)
            {
                if (menuTemY[i] <= menuY) continue;
                if (timedOut)
                {
                    if (tDelay > i)
                        menuTemY[i] -= System.Math.Max(1, (menuTemY[i] - menuY) >> 1);
                }
                else menuTemY[i] = menuY;
            }
            if (menuTemY[menuTemY.Length - 1] <= menuY) tDelay = 0;
        }
        else
        {
            tDelay++;
            bool allOut = true;
            for (int j = 0; j < menuTemY.Length; j++)
            {
                if (menuTemY[j] < GameCanvas.h)
                {
                    menuTemY[j] = GameCanvas.h;
                    timeStart = mSystem.currentTimeMillis();
                }
                if (menuTemY[j] < GameCanvas.h) allOut = false;
            }
            if (allOut) { tDelay = 0; doCloseMenu(); }
        }

        if (xc != 0) { xc >>= 1; if (xc < 0) xc = 0; }

        if (isScrolling() || waitToPerform <= 0) return;
        if (--waitToPerform == 0)
        {
            if (menuSelectedItem >= 0 && menuSelectedItem < isNotClose.Length)
            {
                if (!isNotClose[menuSelectedItem]) { isClose = touch = true; }
                else performSelect();
            }
        }
    }

    // ─── Đóng ────────────────────────────────────────────────────
    public void doCloseMenu()
    {
        isClose = showMenu = false;
        InfoDlg.hide();

        if (close)
        {
            TrySendServerCancel();
            if (Char.getMyChar().npcFocus?.chatPopup != null)
                Char.getMyChar().npcFocus.chatPopup = null;
        }
        else if (touch && menuSelectedItem >= 0 && menuSelectedItem < menuItems.size())
        {
            showbyServer = false;
            ((Command)menuItems.elementAt(menuSelectedItem))?.performAction();
        }
        else showbyServer = false;
    }

    private void TrySendServerCancel()
    {
        if (!showbyServer) return;
        Service.gI().menu(1, Char.getMyChar().npcFocus.template.npcTemplateId, menuSelectedItem, 0);
        showbyServer = false;
    }

    // ─── Helpers ──────────────────────────────────────────────────
    public bool isScrolling() =>
        (!isClose && menuTemY[menuTemY.Length - 1] > menuY) ||
        (isClose  && menuTemY[menuTemY.Length - 1] < GameCanvas.h);

    public void perform(int idAction, object p) { }

    public void performSelect()
    {
        InfoDlg.hide();
        if (menuSelectedItem >= 0 && menuSelectedItem < menuItems.size())
            ((Command)menuItems.elementAt(menuSelectedItem))?.performAction();
    }
}
