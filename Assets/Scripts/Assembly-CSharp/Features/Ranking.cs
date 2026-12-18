using System;

public static class Ranking
{

    public sealed class __TabState
    {
        public int _tabIdx;
        public int _subIdx;
        public int _page;
        public int _selectedRow;
        public bool _expanded;
        public Data _data;
        public int _lx;
        public int _ly;
        public int _clipH;
        public int _sepX;
        public int _vx;
        public int _vy;
        public int _vw;
        public int _leftHeight;
        public int _lastPopupX;
        public int _lastPopupY;
        public int _lastPopupW;
        public int _lastPopupH;
        public Scroll _leftScroll;
        public TabDef[] _tabs;
    }

    private static void _InitTabState(__TabState s)
    {
        s._selectedRow = -1;
        s._leftHeight = -1;
        s._lastPopupX = -1;
        s._lastPopupY = -1;
        s._lastPopupW = -1;
        s._lastPopupH = -1;
        s._leftScroll = new Scroll();
        s._tabs = new TabDef[0];
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Ranking;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Ranking = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public sealed class Row
	{
		public int rank;
		public sbyte classId;
		public string name;
		public string clanName;
		public string value;
		public bool isMe;
	}

	public sealed class Data
	{
		public int type; // 0: hiện chỉ số, 1: ẩn chỉ số để đua
		public string title;
		public string[] columns;
		public Row[] rows;
	}

	public sealed class TabDef
	{
		public string name;
		public string[] subs;
	}
    private static ref int _tabIdx => ref _S._tabIdx;
    private static ref int _subIdx => ref _S._subIdx;
    private static ref int _page => ref _S._page;
    private static ref int _selectedRow => ref _S._selectedRow;
    private static ref bool _expanded => ref _S._expanded;
    private static ref Data _data => ref _S._data;
    private static ref int _lx => ref _S._lx;
    private static ref int _ly => ref _S._ly;
    private static ref int _clipH => ref _S._clipH;
    private static ref int _sepX => ref _S._sepX;
    private static ref int _vx => ref _S._vx;
    private static ref int _vy => ref _S._vy;
    private static ref int _vw => ref _S._vw;
    private static ref int _leftHeight => ref _S._leftHeight;
    private static ref int _lastPopupX => ref _S._lastPopupX;
    private static ref int _lastPopupY => ref _S._lastPopupY;
    private static ref int _lastPopupW => ref _S._lastPopupW;
    private static ref int _lastPopupH => ref _S._lastPopupH;
    private static Scroll _leftScroll => _S._leftScroll;
    private static ref TabDef[] _tabs => ref _S._tabs;

	static int TabH => GameScr.imgLbtn?.getHeight() ?? 26;
	static int TabW => GameScr.imgLbtn?.getWidth() ?? 70;
	static int SubH => Math.Max(1, (int)(TabH * 39f / 42f));
	static int SubW => Math.Max(1, (int)(TabW * 126f / 138f));

	const bool UseLocalData = false;
	const int RowPerPage = 7;
	static int GetPortraitTopTabsAreaH()
	{
		TabDef[] tabs = GetTabs();
		int tabRows = (tabs.Length <= 0) ? 1 : ((tabs.Length <= 3) ? 1 : ((tabs.Length + 2) / 3));
		string[] subs = GetCurrentSubs();
		int subRows = (subs.Length <= 0) ? 0 : ((subs.Length + 3) / 4);
		int h = 13 + tabRows * 19 + (tabRows - 1) * 2;
		if (subRows > 0)
		{
			h += 3 + subRows * 16 + (subRows - 1) * 2;
		}
		return h + 4;
	}

	static int EffectiveTableTopOffset => GameCanvas.isPortraitUI() ? GetPortraitTopTabsAreaH() : TableTopOffset;
	static int EffectiveTableBodyOffset => EffectiveTableTopOffset + HeaderH + 1;
	static int VisibleRows
	{
		get
		{
			int fit = (GameScr.popupH - FooterH - EffectiveTableBodyOffset - 4) / RowH;
			return GameCanvas.isPortraitUI() ? System.Math.Max(3, fit) : System.Math.Max(3, System.Math.Min(RowPerPage, fit));
		}
	}
	const int HeaderH = 18;
	const int RowH = 24;
	const int FooterH = 20;
	const int RankBoxH = 20;
	const int Pad = 4;
	const int TableTopOffset = 6;
	const int TableBodyOffset = 25;
	const int RankBgColor = 6627840;
	const int FooterBgColor = 4337191;
	const int RowSelectBorderColor = 16777215;
	const int RowBorderColor = 13932896;
	const int RowMeBorderColor = 16776960;

	public static void resetState()
	{
		_tabIdx = 0;
		_subIdx = 0;
		_page = 0;
		_selectedRow = -1;
		_expanded = true;
		_tabs = new TabDef[0];
		_leftScroll.clear();
		ApplyData(null);
		RequestConfig();
	}

	public static void clear()
	{
		_data = null;
		_page = 0;
		_selectedRow = -1;
		_tabs = new TabDef[0];
		_leftScroll.clear();
		_leftHeight = -1;
		_lastPopupX = _lastPopupY = _lastPopupW = _lastPopupH = -1;
	}

	public static void onMessage(Message msg)
	{
		try
		{
			sbyte action = msg.reader().readByte();
			if (action == 0)
			{
				ApplyConfig(ReadConfig(msg));
				return;
			}
			if (action != 1) return;

			Data data = new Data();
			data.type = msg.reader().readByte();
			data.title = msg.reader().readUTF();

			int colCount = msg.reader().readUnsignedByte();
			data.columns = new string[colCount];
			for (int i = 0; i < colCount; i++)
			{
				data.columns[i] = msg.reader().readUTF();
			}

			int rowCount = msg.reader().readUnsignedByte();
			data.rows = new Row[rowCount];
			for (int i = 0; i < rowCount; i++)
			{
				data.rows[i] = new Row
				{
					rank = msg.reader().readInt(),
					classId = msg.reader().readByte(),
					name = msg.reader().readUTF(),
					clanName = msg.reader().readUTF(),
					value = msg.reader().readUTF()
				};
			}
			ApplyData(data);
		}
		catch (Exception)
		{
			ApplyData(null);
		}
	}

	public static void paint(mGraphics g)
	{
		if (!GameScr.isPaintRanking) return;
		CalcLayout();

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);
		GameScr.paintTitle2(g, "Bảng Xếp Hạng", GameScr.popupX + GameScr.popupW / 2, GameScr.popupY);
		PaintSeparator(g);
		PaintLeft(g);
		PaintTable(g);
		PaintFooter(g);
		GameScr.resetTranslate(g);
	}

	public static void updateKey()
	{
		if (!GameScr.isPaintRanking) return;
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}

		CalcLayout();
		if (GameCanvas.isPortraitUI())
		{
			if (GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && HandlePortraitTabsTap())
			{
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return;
			}
		}
		else
		{
			_leftScroll.setStyle(CalcLeftHeight(), 1, _lx, _ly, TabW + 8, _clipH, true, 1);
			ScrollResult ls = _leftScroll.updateKey();
			_leftScroll.updatecm();

			if (GameCanvas.isTouch && ls.isFinish)
			{
				HandleLeftTap();
			}
		}
		if (GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && HandleRowTap())
		{
			GameCanvas.isPointerClick = false;
			GameCanvas.isPointerJustRelease = false;
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}
		if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && HandlePageTap())
		{
			GameCanvas.isPointerClick = false;
			GameCanvas.isPointerJustRelease = false;
		}
		if (GameCanvas.keyPressedz[Key.NUM4] || (Main.isPC && GameCanvas.keyPressedz[23]))
		{
			ChangePage(-1);
		}
		else if (GameCanvas.keyPressedz[Key.NUM6] || (Main.isPC && GameCanvas.keyPressedz[22]))
		{
			ChangePage(1);
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	static void PaintSeparator(mGraphics g)
	{
		if (GameCanvas.isPortraitUI())
		{
			int y = GameScr.popupY + GetPortraitTopTabsAreaH() - 2;
			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(GameScr.popupX + 6, y, GameScr.popupW - 12, 1);
			return;
		}
		int[] sepColors = { 4475471, 9672086, 11448241, 4940146 };
		for (int i = 0; i < sepColors.Length; i++)
		{
			g.setColor(sepColors[i]);
			g.fillRect1px(_sepX, GameScr.popupY, 1, GameScr.popupH - 1, i);
		}
	}

	static void PaintPortraitTabs(mGraphics g)
	{
		int x0 = GameScr.popupX + 6;
		int availW = GameScr.popupW - 12;
		int y = GameScr.popupY + 13;
		TabDef[] tabs = GetTabs();
		int cols = (tabs.Length <= 3) ? System.Math.Max(1, tabs.Length) : 3;
		int gap = 3;
		int btnW = (availW - (cols - 1) * gap) / cols;
		int btnH = 19;
		for (int i = 0; i < tabs.Length; i++)
		{
			int r = i / cols;
			int c = i % cols;
			int bx = x0 + c * (btnW + gap);
			int by = y + r * (btnH + 2);
			Paint.PaintObsidianButton(g, bx, by, btnW, btnH, _tabIdx == i, 5);
			mFont f = (_tabIdx == i) ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
			f.drawString2(g, FitText(f, tabs[i].name, btnW - 4), bx + btnW / 2, by + (btnH - 9) / 2, mFont.CENTER, 6.0f);
		}
		int tabRows = (tabs.Length <= 0) ? 1 : ((tabs.Length + cols - 1) / cols);
		string[] subs = GetCurrentSubs();
		if (subs.Length > 0)
		{
			int subY = y + tabRows * (btnH + 2) + 1;
			int subCols = System.Math.Min(4, subs.Length);
			int subGap = 2;
			int subW = (availW - (subCols - 1) * subGap) / subCols;
			int subH = 16;
			for (int j = 0; j < subs.Length; j++)
			{
				int sr = j / subCols;
				int sc = j % subCols;
				int sx = x0 + sc * (subW + subGap);
				int sy = subY + sr * (subH + 2);
				Paint.PaintObsidianButton(g, sx, sy, subW, subH, _subIdx == j, 4);
				mFont sf = (_subIdx == j) ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
				sf.drawString2(g, FitText(sf, subs[j], subW - 4), sx + subW / 2, sy + (subH - 8) / 2, mFont.CENTER, 5.5f);
			}
		}
	}

	static bool HandlePortraitTabsTap()
	{
		int x0 = GameScr.popupX + 6;
		int availW = GameScr.popupW - 12;
		int y = GameScr.popupY + 13;
		int px = GameCanvas.px;
		int py = GameCanvas.py;
		TabDef[] tabs = GetTabs();
		int cols = (tabs.Length <= 3) ? System.Math.Max(1, tabs.Length) : 3;
		int gap = 3;
		int btnW = (availW - (cols - 1) * gap) / cols;
		int btnH = 19;
		for (int i = 0; i < tabs.Length; i++)
		{
			int r = i / cols;
			int c = i % cols;
			int bx = x0 + c * (btnW + gap);
			int by = y + r * (btnH + 2);
			if (px >= bx && px <= bx + btnW && py >= by && py <= by + btnH)
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (_tabIdx != i)
				{
					_tabIdx = i;
					_subIdx = 0;
					_expanded = GetSubs(i).Length > 0;
					RequestTab();
				}
				return true;
			}
		}
		int tabRows = (tabs.Length <= 0) ? 1 : ((tabs.Length + cols - 1) / cols);
		string[] subs = GetCurrentSubs();
		if (subs.Length > 0)
		{
			int subY = y + tabRows * (btnH + 2) + 1;
			int subCols = System.Math.Min(4, subs.Length);
			int subGap = 2;
			int subW = (availW - (subCols - 1) * subGap) / subCols;
			int subH = 16;
			for (int j = 0; j < subs.Length; j++)
			{
				int sr = j / subCols;
				int sc = j % subCols;
				int sx = x0 + sc * (subW + subGap);
				int sy = subY + sr * (subH + 2);
				if (px >= sx && px <= sx + subW && py >= sy && py <= sy + subH)
				{
					Sound.play(Sound.MBClick, 0.5f);
					if (_subIdx != j)
					{
						_subIdx = j;
						RequestTab();
					}
					return true;
				}
			}
		}
		return false;
	}

	static void PaintLeft(mGraphics g)
	{
		if (GameCanvas.isPortraitUI())
		{
			PaintPortraitTabs(g);
			return;
		}
		_leftScroll.setStyle(CalcLeftHeight(), 1, _lx, _ly, TabW + 8, _clipH, true, 1);
		_leftScroll.setClip(g, _lx, _ly, TabW + 8, _clipH);
		int y = _ly;
		TabDef[] tabs = GetTabs();
		string[] subs = GetCurrentSubs();
		for (int i = 0; i < tabs.Length; i++)
		{
			DrawBtn(g, _lx, y, TabW, TabH, tabs[i].name, _tabIdx == i, mFont.tahoma_7b_white);
			y += TabH + 2;
			if (_expanded && _tabIdx == i)
			{
				for (int j = 0; j < subs.Length; j++)
				{
					DrawBtnScale(g, _lx + 8, y, SubW, SubH, subs[j], _subIdx == j, mFont.tahoma_7_white);
					y += SubH + 1;
				}
			}
		}
		GameScr.resetTranslate(g);
	}

	static void PaintTable(mGraphics g)
	{
		Data data = _data;
		if (data == null)
		{
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, _vx + _vw / 2, _vy + 55, mFont.CENTER);
			return;
		}

		int tableX = _vx + Pad + 2;
		int tableW = _vw - Pad * 2 - 4;
		int footerY = GameScr.popupY + GameScr.popupH - FooterH;
		int tableY = GameScr.popupY + EffectiveTableTopOffset;
		int bodyY = GameScr.popupY + EffectiveTableBodyOffset;
		int rowPitch = RowH;
		int rowBoxH = RowH - 4;
		int visibleRows = VisibleRows;
		int listH = System.Math.Min(visibleRows * rowPitch, footerY - bodyY - 4);

		int[] colX = GetColumnX(tableX, tableW, data.columns);
		for (int i = 0; i < data.columns.Length; i++)
		{
			mFont.tahoma_7_yellow.drawStringVCenter(g, data.columns[i], colX[i], tableY, HeaderH, GetColumnAnchor(i, data.columns.Length));
		}

		g.setColor(6425);
		g.fillRect(tableX - 2, bodyY - 2, tableW + 4, listH + 4);

		Row[] rows = data.rows ?? new Row[0];
		int start = _page * visibleRows;
		for (int slot = 0; slot < visibleRows; slot++)
		{
			int rowIdx = start + slot;
			int rowY = bodyY + slot * rowPitch;
			int rowBoxX = tableX + 2;
			int rowBoxY = rowY + 2;
			int rowBoxW = tableW - 4;
			g.setColor(rowIdx == _selectedRow ? Paint.COLORLIGHT : Paint.COLORBACKGROUND);
			g.fillRect(rowBoxX, rowBoxY, rowBoxW, rowBoxH);
			g.setColor(rowIdx == _selectedRow ? RowSelectBorderColor : (rowIdx < rows.Length && rows[rowIdx].isMe ? RowMeBorderColor : RowBorderColor));
			g.drawRect(rowBoxX, rowBoxY, rowBoxW, rowBoxH);
			if (rowIdx < rows.Length)
			{
				PaintRow(g, rows[rowIdx], rowBoxY, rowBoxH, colX, data);
			}
		}
	}

	static void PaintRow(mGraphics g, Row row, int rowY, int rowH, int[] colX, Data data)
	{
		int colCount = data.columns.Length;
		mFont rankFont = row.rank <= 3 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
		rankFont.drawStringVCenter(g, row.rank.ToString(), colX[0], rowY, rowH, mFont.CENTER);

		if (IsClanBoard())
		{
			string myClan = (Char.getMyChar() != null && !string.IsNullOrEmpty(Char.getMyChar().cClanName))
				? Char.getMyChar().cClanName
				: string.Empty;
			bool isMyClan = !string.IsNullOrEmpty(myClan) && !string.IsNullOrEmpty(row.name)
				&& string.Equals(row.name, myClan, StringComparison.OrdinalIgnoreCase);
			mFont clanFont = isMyClan ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
			clanFont.drawStringVCenter(g, FitText(clanFont, row.name ?? string.Empty, colX[2] - colX[1] - 8), colX[1], rowY, rowH, GetColumnAnchor(1, colCount));
			if (colCount >= 4)
			{
				mFont.tahoma_7_white.drawStringVCenter(g, FitText(mFont.tahoma_7_white, string.IsNullOrEmpty(row.clanName) ? "-" : row.clanName, colX[3] - colX[2] - 32), colX[2], rowY, rowH, GetColumnAnchor(2, colCount));
				mFont.tahoma_7_yellow.drawStringVCenter(g, DisplayValue(row.value, data.type), colX[3], rowY, rowH, GetColumnAnchor(3, colCount));
				return;
			}
			mFont.tahoma_7_white.drawStringVCenter(g, DisplayValue(row.value, data.type), colX[2], rowY, rowH, GetColumnAnchor(2, colCount));
			return;
		}

		short iconId = row.classId > 0 ? Party.getClassIcon(row.classId) : (short)-1;
		if (iconId > 0)
		{
			SmallImage.drawSmallImage(g, iconId, colX[1] - 11, rowY + rowH / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
		}
		mFont nameFont = row.isMe ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
		nameFont.drawStringVCenter(g, FitText(nameFont, row.name ?? string.Empty, colX[2] - colX[1] - 8), colX[1], rowY, rowH, GetColumnAnchor(1, colCount));
		mFont.tahoma_7_white.drawStringVCenter(g, FitText(mFont.tahoma_7_white, string.IsNullOrEmpty(row.clanName) ? "-" : row.clanName, colX[3] - colX[2] - 32), colX[2], rowY, rowH, GetColumnAnchor(2, colCount));
		mFont.tahoma_7_yellow.drawStringVCenter(g, DisplayValue(row.value, data.type), colX[3], rowY, rowH, GetColumnAnchor(3, colCount));
	}

	static void PaintFooter(mGraphics g)
	{
		int x = GameCanvas.isPortraitUI() ? GameScr.popupX : (_sepX + 2);
		int w = GameScr.popupX + GameScr.popupW - x;
		int y = GameScr.popupY + GameScr.popupH - FooterH;
		int arrowDx = GameCanvas.isPortraitUI() ? 52 : 60;

		mFont.tahoma_7b_white.drawString(g, (_page + 1) + "/" + GetPageCount(), x + w / 2, y + 1, mFont.CENTER);
		PaintPageArrow(g, x + w / 2 - arrowDx - 10, y + 1, false, CanPrevPage());
		PaintPageArrow(g, x + w / 2 + arrowDx, y + 1, true, CanNextPage());
	}

	static void PaintPageArrow(mGraphics g, int x, int y, bool right, bool enabled)
	{
		Image img = right ? GameScr.imgArrow : GameScr.imgInvArrow;
		Image imgPressed = right ? GameScr.imgArrow2 : GameScr.imgInvArrowF;
		bool pressed = enabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x - 6, y - 5, 28, FooterH + 10);
		Image draw = pressed && imgPressed != null ? imgPressed : img;
		if (draw != null)
		{
			g.drawImage(draw, x, y, 0);
			return;
		}
		g.setColor(enabled ? 16777215 : 8421504);
		g.fillRect(x, y + 7, 18, 4);
	}

	static void HandleLeftTap()
	{
		int px = GameCanvas.pxFirst;
		int py = GameCanvas.pyFirst;
		if (px < _lx || px > _lx + TabW + 8 || py < _ly || py > _ly + _clipH) return;

		int realY = py + _leftScroll.cmy;
		int y = _ly;
		TabDef[] tabs = GetTabs();
		string[] subs = GetCurrentSubs();
		for (int i = 0; i < tabs.Length; i++)
		{
			if (realY >= y && realY < y + TabH)
			{
				Sound.play(Sound.MBClick, 0.5f);
				string[] tabSubs = GetSubs(i);
				if (_tabIdx == i)
				{
					_expanded = tabSubs.Length > 0 && !_expanded;
				}
				else
				{
					_tabIdx = i;
					_subIdx = 0;
					_expanded = tabSubs.Length > 0;
				}
				_leftHeight = -1;
				RequestTab();
				return;
			}
			y += TabH + 2;
			if (_expanded && _tabIdx == i)
			{
				for (int j = 0; j < subs.Length; j++)
				{
					if (realY >= y && realY < y + SubH)
					{
						Sound.play(Sound.MBClick, 0.5f);
						_subIdx = j;
						RequestTab();
						return;
					}
					y += SubH + 1;
				}
			}
		}
	}

	static bool HandlePageTap()
	{
		int x = GameCanvas.isPortraitUI() ? GameScr.popupX : (_sepX + 2);
		int w = GameScr.popupX + GameScr.popupW - x;
		int y = GameScr.popupY + GameScr.popupH - FooterH;
		int arrowDx = GameCanvas.isPortraitUI() ? 52 : 60;
		if (GameCanvas.isPointerHoldIn(x + w / 2 - arrowDx - 18, y - 2, 36, FooterH + 4))
		{
			return ChangePage(-1);
		}
		if (GameCanvas.isPointerHoldIn(x + w / 2 + arrowDx - 8, y - 2, 36, FooterH + 4))
		{
			return ChangePage(1);
		}
		return false;
	}

	static bool HandleRowTap()
	{
		if (IsClanBoard() || _data == null || _data.rows == null) return false;
		int tableX = _vx + Pad + 2;
		int tableW = _vw - Pad * 2 - 4;
		int bodyY = GameScr.popupY + EffectiveTableBodyOffset;
		int px = GameCanvas.px;
		int py = GameCanvas.py;
		int visibleRows = VisibleRows;
		if (px < tableX || px > tableX + tableW || py < bodyY || py > bodyY + visibleRows * RowH) return false;

		int slot = (py - bodyY) / RowH;
		int rowIdx = _page * visibleRows + slot;
		if (slot < 0 || slot >= visibleRows || rowIdx < 0 || rowIdx >= _data.rows.Length) return false;

		Row row = _data.rows[rowIdx];
		if (row == null || string.IsNullOrEmpty(row.name) || row.isMe) return false;
		_selectedRow = rowIdx;
		Sound.play(Sound.MBClick, 0.5f);
		OpenPlayerMenu(row.name);
		return true;
	}

	static void OpenPlayerMenu(string name)
	{
		MyVector menu = new MyVector();
		menu.addElement(new Command(mResources.CHAR_ORDER[7], 12002, name));
		menu.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, name));
		menu.addElement(new Command(mResources.CHAR_ORDER[3], 110803, name));
		GameCanvas.menu.startAt(menu, 0);
	}

	static bool ChangePage(int delta)
	{
		int pageCount = GetPageCount();
		int next = _page + delta;
		if (next < 0 || next >= pageCount) return false;
		_page = next;
		_selectedRow = -1;
		Sound.play(Sound.MBClick, 0.5f);
		return true;
	}

	static void RequestTab()
	{
		_page = 0;
		ClampSelection();
		if (GetTabs().Length == 0)
		{
			ApplyData(null);
			return;
		}
		Service.gI().requestRankingData(_tabIdx, _subIdx);
	}

	static void RequestConfig()
	{
		Service.gI().requestRankingConfig();
	}

	static void ApplyData(Data data)
	{
		_data = data ?? new Data { type = 0, title = string.Empty, columns = new string[0], rows = new Row[0] };
		if (_data.columns == null) _data.columns = new string[0];
		if (_data.rows == null) _data.rows = new Row[0];
		string myCleanName = (Char.getMyChar() != null && !string.IsNullOrEmpty(Char.getMyChar().cName))
			? GameScr.stripVipPrefix(Char.getMyChar().cName)
			: string.Empty;
		bool clanBoard = IsClanBoard();
		if (!clanBoard && !string.IsNullOrEmpty(myCleanName))
		{
			for (int i = 0; i < _data.rows.Length; i++)
			{
				Row r = _data.rows[i];
				if (r != null && !string.IsNullOrEmpty(r.name))
				{
					r.isMe = string.Equals(GameScr.stripVipPrefix(r.name), myCleanName, StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		_page = 0;
		_selectedRow = -1;
	}

	static TabDef[] ReadConfig(Message msg)
	{
		int tabCount = msg.reader().readUnsignedByte();
		TabDef[] tabs = new TabDef[tabCount];
		for (int i = 0; i < tabCount; i++)
		{
			tabs[i] = new TabDef();
			tabs[i].name = msg.reader().readUTF();
			int subCount = msg.reader().readUnsignedByte();
			tabs[i].subs = new string[subCount];
			for (int j = 0; j < subCount; j++)
			{
				tabs[i].subs[j] = msg.reader().readUTF();
			}
		}
		return tabs;
	}

	static void ApplyConfig(TabDef[] tabs)
	{
		if (tabs == null) tabs = new TabDef[0];
		for (int i = 0; i < tabs.Length; i++)
		{
			if (tabs[i] == null) tabs[i] = new TabDef();
			if (string.IsNullOrEmpty(tabs[i].name)) tabs[i].name = "BXH";
			if (tabs[i].subs == null) tabs[i].subs = new string[0];
		}
		_tabs = tabs;
		ClampSelection();
		_leftHeight = -1;
		RequestTab();
	}

	static TabDef[] GetTabs()
	{
		if (_tabs == null) _tabs = new TabDef[0];
		return _tabs;
	}

	static string[] GetCurrentSubs()
	{
		return GetSubs(_tabIdx);
	}

	static string[] GetSubs(int tabIndex)
	{
		TabDef[] tabs = GetTabs();
		if (tabIndex < 0 || tabIndex >= tabs.Length || tabs[tabIndex] == null || tabs[tabIndex].subs == null) return new string[0];
		return tabs[tabIndex].subs;
	}

	static int CalcLeftHeight()
	{
		if (_leftHeight >= 0) return _leftHeight;
		_leftHeight = GetTabs().Length * (TabH + 2);
		if (_expanded) _leftHeight += GetCurrentSubs().Length * (SubH + 1);
		return _leftHeight;
	}

	static void ClampSelection()
	{
		TabDef[] tabs = GetTabs();
		if (tabs.Length == 0)
		{
			_tabIdx = 0;
			_subIdx = 0;
			return;
		}
		if (_tabIdx < 0) _tabIdx = 0;
		if (_tabIdx >= tabs.Length) _tabIdx = tabs.Length - 1;

		string[] subs = GetCurrentSubs();
		if (_subIdx < 0) _subIdx = 0;
		if (subs.Length == 0) _subIdx = 0;
		else if (_subIdx >= subs.Length) _subIdx = subs.Length - 1;
	}

	static int[] GetColumnX(int x, int w, string[] columns)
	{
		if (GameCanvas.isPortraitUI() || w < 220)
		{
			if (columns.Length == 3)
			{
				return new[] { x + 14, x + 50, x + w - 36 };
			}
			if (IsClanBoard())
			{
				return new[] { x + 14, x + 32, x + w * 54 / 100, x + w - 32 };
			}
			return new[] { x + 14, x + 40, x + w * 56 / 100, x + w - 30 };
		}
		if (columns.Length == 3)
		{
			return new[] { x + 16, x + 74, x + w - 42 };
		}
		if (IsClanBoard())
		{
			return new[] { x + 16, x + 36, x + w - 134, x + w - 38 };
		}
		return new[] { x + 16, x + 48, x + w - 130, x + w - 36 };
	}

	static string FitText(mFont font, string text, int maxW)
	{
		if (string.IsNullOrEmpty(text)) return "-";
		if (maxW < 16) maxW = 16;
		if (font.getWidth(text) <= maxW) return text;
		while (text.Length > 1 && font.getWidth(text + "..") > maxW)
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + "..";
	}

	static int GetColumnAnchor(int index, int count)
	{
		if (index == 0) return mFont.CENTER;
		if (count == 3 && index == 2) return mFont.CENTER;
		if (count == 4 && index == 3) return mFont.CENTER;
		return mFont.LEFT;
	}

	static string DisplayValue(string value, int type)
	{
		if (type == 1) return "Đang ẩn";
		return string.IsNullOrEmpty(value) ? "-" : value;
	}

	static bool IsClanBoard()
	{
		if (_data != null && _data.type == 2) return true;
		TabDef[] tabs = GetTabs();
		if (_tabIdx >= 0 && _tabIdx < tabs.Length && tabs[_tabIdx] != null && !string.IsNullOrEmpty(tabs[_tabIdx].name))
		{
			string tabName = tabs[_tabIdx].name.ToLowerInvariant();
			return tabName.Contains("gia tộc") || tabName.Contains("gia toc");
		}
		return _tabIdx == 3;
	}

	static int GetPageCount()
	{
		int visibleRows = VisibleRows;
		int count = (_data == null || _data.rows == null) ? 0 : _data.rows.Length;
		return System.Math.Max(1, (count + visibleRows - 1) / visibleRows);
	}

	static bool CanPrevPage()
	{
		return _page > 0;
	}

	static bool CanNextPage()
	{
		return _page + 1 < GetPageCount();
	}

	static void CalcLayout()
	{
		if (_lastPopupX == GameScr.popupX && _lastPopupY == GameScr.popupY && _lastPopupW == GameScr.popupW && _lastPopupH == GameScr.popupH) return;
		_lastPopupX = GameScr.popupX;
		_lastPopupY = GameScr.popupY;
		_lastPopupW = GameScr.popupW;
		_lastPopupH = GameScr.popupH;

		if (GameCanvas.isPortraitUI())
		{
			_lx = GameScr.popupX + 6;
			_ly = GameScr.popupY + 12;
			_clipH = 0;
			_sepX = GameScr.popupX;
			_vx = GameScr.popupX + 2;
			_vy = GameScr.popupY + EffectiveTableTopOffset;
			_vw = GameScr.popupW - 4;
			_leftHeight = -1;
			return;
		}
		_lx = GameScr.popupX + 6;
		_ly = GameScr.popupY + 10;
		_clipH = GameScr.popupH - RankBoxH - 19;
		_sepX = _lx + TabW + 6;
		_vx = _sepX + 3;
		_vy = GameScr.popupY + 13;
		_vw = GameScr.popupW - (_sepX - GameScr.popupX) - 5;
		_leftHeight = -1;
	}

	static void PaintCornerBorder(mGraphics g, int x, int y, int w, int h)
	{
		GameCanvas.paintz.paintFrameBorder(x, y, w, h, g);
	}

	static void DrawBtn(mGraphics g, int x, int y, int w, int h, string text, bool focus, mFont font)
	{
		Paint.PaintObsidianButton(g, x, y, w, h, focus, 5);
		font.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	static void DrawBtnScale(mGraphics g, int x, int y, int w, int h, string text, bool focus, mFont font)
	{
		Paint.PaintObsidianButton(g, x, y, w, h, focus, 5);
		font.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}
}
