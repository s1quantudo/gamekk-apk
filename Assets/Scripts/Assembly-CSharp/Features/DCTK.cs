using System;

public class DCTK
{

    public sealed class __TabState
    {
        public string[] TABS;
        public int[] BET_CHOICES;
        public bool isShow;
        public int tabIndex;
        public int selectedChoice;
        public string notice;
        public bool showHistory;
        public bool isRefreshing;
        public SessionData[] sessionDatas;
        public int[][] histTK;
        public int[][] histDC;
        public int[] histCount;
        public int closeX;
        public int closeY;
        public int closeW;
        public int closeH;
        public int historyX;
        public int historyY;
        public int historyW;
        public int historyH;
        public int historyCloseX;
        public int historyCloseY;
        public int historyCloseW;
        public int historyCloseH;
        public int[] betX;
        public int[] betY;
        public int[] betW;
    }

    private static void _InitTabState(__TabState s)
    {
        s.TABS = new string[] { "DCTK (V)", "DCTK (T)" };
        s.BET_CHOICES = new int[] { TIEU, KIEM, DAO, CUNG };
        s.selectedChoice = -1;
        s.notice = string.Empty;
        s.sessionDatas = new SessionData[2] { new SessionData(0), new SessionData(1) };
        s.histTK = new int[2][] { new int[60], new int[60] };
        s.histDC = new int[2][] { new int[60], new int[60] };
        s.histCount = new int[2];
        s.betX = new int[4];
        s.betY = new int[4];
        s.betW = new int[4];
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_DCTK;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_DCTK = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	private static readonly string[] CHOICE_NAMES = { "Đao", "Cung", "Tiêu", "Kiếm" };
	public const int DAO  = 0;
	public const int CUNG = 1;
	public const int TIEU = 2;
	public const int KIEM = 3;

	public static string getChoiceName(int choice)
	{
		if (choice >= 0 && choice < CHOICE_NAMES.Length)
			return CHOICE_NAMES[choice];
		return string.Empty;
	}
    private static string[] TABS => _S.TABS;
    private static int[] BET_CHOICES => _S.BET_CHOICES;

	private const int TAB_W          = 50;
	private const int TAB_H          = 18;
	private const int TAB_GAP        = 3;
	private const int BET_BTN_W      = 41;
	private const int BET_BTN_H      = 16;
	private const int HISTORY_POPUP_W = 180;
	private const int HISTORY_POPUP_H = 160;
	private const int HISTORY_MAX_ROW = 5;
	private const int SIDE_MARGIN = 10;
    public static ref bool isShow => ref _S.isShow;
    private static ref int tabIndex => ref _S.tabIndex;
    private static ref int selectedChoice => ref _S.selectedChoice;
    private static ref string notice => ref _S.notice;
    private static ref bool showHistory => ref _S.showHistory;
    private static ref bool isRefreshing => ref _S.isRefreshing;
    private static SessionData[] sessionDatas => _S.sessionDatas;
    private static int[][] histTK => _S.histTK;
    private static int[][] histDC => _S.histDC;
    private static int[] histCount => _S.histCount;
    private static ref int closeX => ref _S.closeX;
    private static ref int closeY => ref _S.closeY;
    private static ref int closeW => ref _S.closeW;
    private static ref int closeH => ref _S.closeH;
    private static ref int historyX => ref _S.historyX;
    private static ref int historyY => ref _S.historyY;
    private static ref int historyW => ref _S.historyW;
    private static ref int historyH => ref _S.historyH;
    private static ref int historyCloseX => ref _S.historyCloseX;
    private static ref int historyCloseY => ref _S.historyCloseY;
    private static ref int historyCloseW => ref _S.historyCloseW;
    private static ref int historyCloseH => ref _S.historyCloseH;
    private static int[] betX => _S.betX;
    private static int[] betY => _S.betY;
    private static int[] betW => _S.betW;

	public static void open()
	{
		GameScr.gI().resetButton();
		isShow = true;
		GameScr.gI().isLockKey = true;
		GameScr.setPopupSize(200, 210);
		GameScr.gI().left = null;
		GameScr.gI().center = null;
		GameScr.gI().right = null;
		notice = string.Empty;
		showHistory = false;
		isRefreshing = false;
		Service.gI().requestDCTKInfo((sbyte)tabIndex);
		Service.gI().requestDCTKHistory((sbyte)tabIndex);
	}

	public static void close()
	{
		isShow = false;
		selectedChoice = -1;
		notice = string.Empty;
		showHistory = false;
		if (GameScr.instance != null)
		{
			GameScr.gI().isLockKey = false;
		}
	}

	public static void paint(mGraphics g)
	{
		if (!isShow) return;
		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);
		paintTabs(g);
		paintBoard(g);
		if (showHistory) paintHistoryPopup(g);
	}

	public static void onBetInput(string text)
	{
		try
		{
			int money = int.Parse(text.Trim());
			Service.gI().requestDCTKBet((sbyte)tabIndex, (sbyte)selectedChoice, money);
		}
		catch (Exception)
		{
			string msg = "Số xu không hợp lệ.";
			InfoMe.addInfo(msg, 30, mFont.tahoma_7_red);
			notice = msg;
		}
	}

	public static void updateKey()
	{
		if (!isShow) return;
		if (!isRefreshing && sessionDatas[tabIndex].isStarted && sessionDatas[tabIndex].getRemainSec() <= 0)
		{
			isRefreshing = true;
			Service.gI().requestDCTKInfo((sbyte)tabIndex);
		}
		if (Main.isPC)
		{
			if (GameCanvas.keyPressedz[13])
			{
				GameCanvas.keyPressedz[13] = false;
				Sound.play(Sound.MBClick, 0.5f);
				if (showHistory)
				{
					showHistory = false;
				}
				else
				{
					close();
					GameScr.gI().resetButton();
				}
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return;
			}
			if (GameCanvas.keyPressedz[12])
			{
				GameCanvas.keyPressedz[12] = false;
				Sound.play(Sound.MBClick, 0.5f);
				showHistory = !showHistory;
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return;
			}
			if (!showHistory && (GameCanvas.keyPressedz[23] || GameCanvas.keyPressedz[22]))
			{
				tabIndex = (tabIndex == 0) ? 1 : 0;
				notice = string.Empty;
				Sound.play(Sound.MBClick, 0.5f);
				Service.gI().requestDCTKInfo((sbyte)tabIndex);
				Service.gI().requestDCTKHistory((sbyte)tabIndex);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return;
			}
		}
		if (!GameCanvas.isTouch || !GameCanvas.isPointerClick || !GameCanvas.isPointerJustRelease) return;
		if (updateTouch()) consumeTouch();
	}

	private static bool updateTouch()
	{
		if (showHistory && GameCanvas.isPointerHoldIn(historyCloseX, historyCloseY, historyCloseW, historyCloseH))
		{
			showHistory = false;
			Sound.play(Sound.MBClick, 0.5f);
			return true;
		}
		if (showHistory && GameCanvas.isPointerHoldIn(getHistoryPopupX(), getHistoryPopupY(), HISTORY_POPUP_W, HISTORY_POPUP_H)) return true;
		int tab = getTabIndexAt(GameCanvas.px, GameCanvas.py);
		if (tab >= 0)
		{
			if (tabIndex != tab)
			{
				tabIndex = tab;
				showHistory = false;
				notice = string.Empty;
				Sound.play(Sound.MBClick, 0.5f);
				Service.gI().requestDCTKInfo((sbyte)tabIndex);
				Service.gI().requestDCTKHistory((sbyte)tabIndex);
			}
			return true;
		}
		for (int i = 0; i < BET_CHOICES.Length; i++)
		{
			if (GameCanvas.isPointerHoldIn(betX[i], betY[i], betW[i], BET_BTN_H))
			{
				selectedChoice = BET_CHOICES[i];
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.inputDlg.show("Đặt xu " + getChoiceName(selectedChoice), new Command(mResources.ACCEPT, GameCanvas.instance, 1800, null), TField.INPUT_TYPE_NUMERIC);
				return true;
			}
		}
		if (GameCanvas.isPointerHoldIn(historyX, historyY, historyW, historyH))
		{
			Sound.play(Sound.MBClick, 0.5f);
			showHistory = !showHistory;
			return true;
		}
		if (GameCanvas.isPointerHoldIn(closeX, closeY, closeW, closeH))
		{
			Sound.play(Sound.MBClick, 0.5f);
			close();
			GameScr.gI().resetButton();
			return true;
		}
		return false;
	}

	private static void paintBoard(mGraphics g)
	{
		SessionData session = sessionDatas[tabIndex];
		int x = GameScr.popupX;
		int w = GameScr.popupW;
		int cx = x + w / 2;
		int y = GameScr.popupY + TAB_H + 16;
		mFont.tahoma_7_yellow.drawString2(g, "Phiên: " + session.sessionId, x + 9, y, mFont.LEFT, 6);
		getTimerFont(session).drawString(g, formatTime(session), cx, y, mFont.CENTER);
		y += 16;
		paintNumbers(g, session, cx, y);
		y += 16;
		paintResultLabels(g, session, cx, y);
		y += 16;
		mFont.tahoma_7b_white.drawString(g, "Tiêu/Kiếm", cx, y, mFont.CENTER);
		y += 14;
		paintSideInfo(g, session, TIEU, x + SIDE_MARGIN, y, mFont.LEFT);
		paintSideInfo(g, session, KIEM, x + w - SIDE_MARGIN + 5, y, mFont.RIGHT);
		y += 32;
		mFont.tahoma_7b_white.drawString(g, "Đao/Cung", cx, y, mFont.CENTER);
		y += 14;
		paintSideInfo(g, session, DAO, x + SIDE_MARGIN, y, mFont.LEFT);
		paintSideInfo(g, session, CUNG, x + w - SIDE_MARGIN + 5, y, mFont.RIGHT);
		y += 32;
		paintBetButtons(g, x, y, w);
		paintBottomButtons(g);
	}

	private static void paintNumbers(mGraphics g, SessionData session, int cx, int y)
	{
		string text = session.getRollText();
		if (text.Equals("-")) text = "?+?+?+?+?+?+?+?";
		if (session.rollSum > 0) text += " = " + session.rollSum;
		mFont.tahoma_7_white.drawString(g, text, cx, y, mFont.CENTER);
	}

	private static void paintResultLabels(mGraphics g, SessionData session, int cx, int y)
	{
		if (session.rollSum <= 0)
		{
			mFont.tahoma_7_white.drawString(g, "- | -", cx, y, mFont.CENTER);
			return;
		}
		string text = getAxisResult(session.lastDigit, true) + " | " + getAxisResult(session.lastDigit, false);
		mFont.tahoma_7_white.drawString(g, text, cx, y, mFont.CENTER);
	}

	private static void paintSideInfo(mGraphics g, SessionData session, int choice, int x, int y, int align)
	{
		string name = getChoiceName(choice);
		mFont.tahoma_7_yellow.drawString(g, name + ": " + formatMoney(session.totalBet[choice]) + " (" + session.betCount[choice] + ")", x, y, align);
		mFont.tahoma_7_green.drawString(g, "Bạn: " + formatMoney(session.myBet[choice]), x, y + 16, align);
	}

	private static void paintBetButtons(mGraphics g, int x, int y, int w)
	{
		int gap = 6;
		int btnW = BET_BTN_W;
		int startX = x + (w - btnW * BET_CHOICES.Length - gap * (BET_CHOICES.Length - 1)) / 2;
		for (int i = 0; i < BET_CHOICES.Length; i++)
		{
			int bx = startX + i * (btnW + gap);
			betX[i] = bx; betY[i] = y; betW[i] = btnW;
			bool pressed = GameCanvas.isPointerHoldIn(bx, y, btnW, BET_BTN_H) && GameCanvas.isPointerDown;
			Paint.PaintObsidianButton(g, bx, y, btnW, BET_BTN_H, pressed, 5);
			(pressed ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, getChoiceName(BET_CHOICES[i]), bx + btnW / 2, y, BET_BTN_H, mFont.CENTER);
		}
	}

	private static void paintBottomButtons(mGraphics g)
	{
		int btnW = (GameScr.imgbtnlmini != null) ? mGraphics.getImageWidth(GameScr.imgbtnlmini) : 54;
		int btnH = (GameScr.imgbtnlmini != null) ? mGraphics.getImageHeight(GameScr.imgbtnlmini) : 18;
		historyW = closeW = btnW; historyH = closeH = btnH;
		historyX = GameScr.popupX + 14;
		closeX = GameScr.popupX + GameScr.popupW - btnW - 14;
		historyY = closeY = GameScr.popupY + GameScr.popupH - btnH - 6;
		paintImageButton(g, historyX, historyY, btnW, btnH, "Lịch sử");
		paintImageButton(g, closeX, closeY, btnW, btnH, "Đóng");
	}

	private static void paintImageButton(mGraphics g, int x, int y, int w, int h, string text)
	{
		bool focus = GameCanvas.isPointerHoldIn(x, y, w, h) && GameCanvas.isPointerDown;
		Paint.PaintObsidianButton(g, x, y, w, h, focus, 5);
		(focus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	private static void paintHistoryPopup(mGraphics g)
	{
		int x = getHistoryPopupX(), y = getHistoryPopupY(), w = HISTORY_POPUP_W, h = HISTORY_POPUP_H;
		GameCanvas.paintz.paintFrame(x, y, w, h, g);
		mFont.tahoma_7b_yellow.drawString(g, (tabIndex == 0) ? "Lịch sử VIP" : "Lịch sử Thường", x + w / 2, y, mFont.CENTER);
		mFont.tahoma_7_white.drawString(g, "Tiêu/Kiếm", x + w / 2, y + 14, mFont.CENTER);
		paintHistoryAxis(g, tabIndex, true, x + 16, y + 27, w - 32);
		mFont.tahoma_7_white.drawString(g, "Đao/Cung", x + w / 2, y + 76, mFont.CENTER);
		paintHistoryAxis(g, tabIndex, false, x + 16, y + 89, w - 32);
		int btnW = (GameScr.imgbtnlmini != null) ? mGraphics.getImageWidth(GameScr.imgbtnlmini) : 54;
		int btnH = (GameScr.imgbtnlmini != null) ? mGraphics.getImageHeight(GameScr.imgbtnlmini) : 18;
		historyCloseW = btnW; historyCloseH = btnH; historyCloseX = x + (w - btnW) / 2; historyCloseY = y + h - btnH - 2;
		paintImageButton(g, historyCloseX, historyCloseY, btnW, btnH, "Đóng");
	}

	private static void paintHistoryAxis(mGraphics g, int type, bool tieuKiem, int x, int y, int width)
	{
		int count = histCount[type];
		if (count <= 0)
		{
			mFont.tahoma_7_grey.drawString(g, "Chưa có lịch sử", x + width / 2, y + 8, mFont.CENTER);
			return;
		}
		int[] cols = new int[count], rows = new int[count], values = new int[count];
		int col = 0, row = 0, prev = -1;
		for (int i = 0; i < count; i++)
		{
			int value = tieuKiem ? histTK[type][i] : histDC[type][i];
			if (i == 0) { col = 0; row = 0; }
			else if (value == prev && row < HISTORY_MAX_ROW - 1) row++;
			else { col++; row = 0; }
			cols[i] = col; rows[i] = row; values[i] = value; prev = value;
		}
		int colStep = 8, rowStep = 10, maxCols = width / colStep, firstCol = Math.Max(0, col - maxCols + 1);
		for (int j = 0; j < count; j++)
		{
			if (cols[j] < firstCol) continue;
			paintHistoryMark(g, values[j], tieuKiem, x + (cols[j] - firstCol) * colStep, y + rows[j] * rowStep, (j == count - 1));
		}
	}

	private static void paintHistoryMark(mGraphics g, int value, bool tieuKiem, int x, int y, bool latest)
	{
		bool blink = latest && (mSystem.currentTimeMillis() / 600L) % 2L == 1L;
		mFont font = blink ? mFont.tahoma_7_yellow : ((tieuKiem ? (value == TIEU) : (value == DAO)) ? mFont.tahoma_7_red : mFont.tahoma_7_green2);
		string s = tieuKiem ? (value == TIEU ? "T" : "K") : (value == DAO ? "Đ" : "C");
		font.drawString(g, s, x, y - 3, mFont.CENTER);
	}

	private static void paintTabs(mGraphics g)
	{
		int total = TABS.Length * TAB_W + (TABS.Length - 1) * TAB_GAP;
		int startX = GameScr.popupX + (GameScr.popupW - total) / 2, y = GameScr.popupY + 7;
		for (int i = 0; i < TABS.Length; i++)
		{
			int tx = startX + i * (TAB_W + TAB_GAP);
			bool active = i == tabIndex;
			Paint.PaintObsidianButton(g, tx, y, TAB_W, TAB_H, active, 5);
			(active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawStringVCenter(g, TABS[i], tx + TAB_W / 2, y, TAB_H, mFont.CENTER);
		}
	}

	private static void drawCenteredButtonText(mGraphics g, string text, int x, int y, int w, int h) => drawCenteredText(g, mFont.tahoma_7_white, text, x + 2, y - 1, w, h);
	private static void drawCenteredText(mGraphics g, mFont font, string text, int x, int y, int w, int h) => font.drawString(g, text, x + w / 2, y + (h - font.getHeight()) / 2, mFont.CENTER);
	private static int getHistoryPopupX() => GameCanvas.w / 2 - HISTORY_POPUP_W / 2;
	private static int getHistoryPopupY() => GameCanvas.h / 2 - HISTORY_POPUP_H / 2;

	private static int getTabIndexAt(int px, int py)
	{
		int total = TABS.Length * TAB_W + (TABS.Length - 1) * TAB_GAP, startX = GameScr.popupX + (GameScr.popupW - total) / 2, y = GameScr.popupY + 7;
		for (int i = 0; i < TABS.Length; i++)
		{
			int tx = startX + i * (TAB_W + TAB_GAP);
			if (px >= tx && px <= tx + TAB_W && py >= y && py <= y + TAB_H) return i;
		}
		return -1;
	}

	private static string getAxisResult(int lastDigit, bool tieuKiem) => tieuKiem ? (lastDigit >= 5 ? "Tiêu" : "Kiếm") : ((lastDigit % 2 == 0) ? "Cung" : "Đao");
	private static mFont getTimerFont(SessionData session) => (session.isStarted && session.getRemainSec() <= 20) ? mFont.tahoma_7b_red : mFont.tahoma_7b_yellow;

	private static string formatTime(SessionData session)
	{
		if (!session.isStarted) return "--";
		string time = GameScr.getTimeCountDown(session.lastUpdateAt, session.serverRemainSec);
		return (time == string.Empty) ? "00:00" : time;
	}

	public static string formatMoney(long money) => NinjaUtil.numberToString(string.Empty + money);
	public static string getRollText(int rollSum, int[] rolls)
	{
		if (rollSum <= 0) return "-";
		string text = string.Empty;
		for (int i = 0; i < rolls.Length; i++) { if (i > 0) text += "+"; text += rolls[i]; }
		return text;
	}

	public static void onMessage(Message msg)
	{
		try
		{
			sbyte action = msg.reader().readByte();
			switch (action)
			{
				case 1:
					sbyte type = msg.reader().readByte();
					SessionData sd = sessionDatas[type];
					sd.sessionId = msg.reader().readInt();
					sd.serverRemainSec = msg.reader().readShort();
					sd.lastUpdateAt = mSystem.currentTimeMillis();
					sd.totalMoney = msg.reader().readLong();
					sd.playerCount = msg.reader().readInt();
					sd.myTotal = msg.reader().readLong();
					for (int i = 0; i < 4; i++) sd.totalBet[i] = msg.reader().readLong();
					for (int i = 0; i < 4; i++) sd.betCount[i] = msg.reader().readInt();
					for (int i = 0; i < 4; i++) sd.myBet[i] = msg.reader().readLong();
					sd.rollSum = msg.reader().readByte();
					if (sd.rollSum > 0) { for (int i = 0; i < 8; i++) sd.rolls[i] = msg.reader().readByte(); sd.lastDigit = sd.rollSum % 10; }
					sd.lastUpdateAt = mSystem.currentTimeMillis();
					sd.isStarted = sd.totalMoney > 0L && sd.serverRemainSec > 0;
					isRefreshing = false;
					break;
				case 2:
					sbyte t = msg.reader().readByte();
					sbyte count = msg.reader().readByte();
					histCount[t] = count;
					for (int i = 0; i < count; i++) { histTK[t][i] = msg.reader().readByte(); histDC[t][i] = msg.reader().readByte(); }
					break;
			}
		}
		catch (Exception ex) { Out.println(ex.Message); }
	}

	private static void consumeTouch() { GameCanvas.isPointerJustRelease = false; GameCanvas.isPointerClick = false; }

	public class SessionData
	{
		public int sessionId, playerCount, rollSum, lastDigit;
		public short serverRemainSec;
		public long totalMoney, myTotal, lastUpdateAt;
		public long[] totalBet = new long[4], myBet = new long[4];
		public int[] betCount = new int[4], rolls = new int[8];
		public bool isStarted;
		public int type;
		public SessionData(int type) => this.type = type;
		public string getRollText() => DCTK.getRollText(rollSum, rolls);
		public int getRemainSec()
		{
			if (!isStarted || lastUpdateAt <= 0) return serverRemainSec;
			long diff = (mSystem.currentTimeMillis() - lastUpdateAt) / 1000;
			int res = serverRemainSec - (int)diff;
			return (res > 0) ? res : 0;
		}
	}
}
