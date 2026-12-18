using System;
using System.Text;

public class DauGiaEntryState
{
	public int finishedAt;
	public bool iWon;
	public sbyte status;
}

public class DauGiaEntry
{
	public const sbyte CURRENCY_XU = 0;
	public const sbyte CURRENCY_LUONG = 1;
	public const sbyte CURRENCY_COIN = 2;

	public ItemStands stand;
	public sbyte currencyType;
	public long buyoutPrice;
	public long stepPrice;
	public bool hasBid;
	public bool isMyBid;
	public bool isWaiting;
	public string highestBidderName = string.Empty;
	public sbyte status;

	public DauGiaEntryState state;

	public bool HasBuyout()
	{
		return buyoutPrice > 0;
	}
}

/// <summary>
/// Sàn ĐẤU GIÁ TOÀN SERVER độc lập (`CMD 120`, Khung Bảng Chuẩn Size L: 355 x 215 px).
/// Chỉ duy nhất 1 sàn `Toàn SERVER` do Admin mở phiên; hỗ trợ `ushort` danh sách (0..65535)
/// và hiển thị/cảnh báo riêng 3 đơn vị tiền tệ: `Xu`, `Lượng`, `Coin`.
/// </summary>
public static class DauGiaScr
{

    public sealed class __TabState
    {
        public int _rowSelect;
        public Scroll scrList;
        public bool _isLoading;
        public MyVector vServer;
        public MyVector vClan;
        public MyVector vWorld;
        public MyVector vEvent;
        public int profitLuong;
        public int _persistedTab;
        public MyVector _filteredView;
        public bool _viewCacheValid;
        public int _frameNowSec;
        public int _rowH;
        public int _headerY;
        public int _reloadBtnX;
        public int _reloadBtnY;
        public int _reloadBtnW;
        public int _reloadBtnH;
        public int _listY;
        public int _listClipH;
        public int _frameLeft;
        public int _frameW;
        public int _xstart;
        public int _colW;
        public int _itemRectX;
        public int _itemRectY;
        public int _itemRectW;
        public int _itemRectH;
        public int _filterCbX;
        public int _filterCbY;
        public int _filterCbW;
        public int _filterCbH;
        public int _bottomTextY;
        public int _prevPX;
        public int _prevPY;
        public int _prevPW;
        public int _prevPH;
        public int _prevZoom;
        public int _viewFirst;
        public int _viewLast;
        public int _viewTotal;
        public bool _filterOnlyMyBids;
        public StringBuilder _sb;
        public IActionListener _menuListener;
    }

    private static void _InitTabState(__TabState s)
    {
        s._rowSelect = -1;
        s.scrList = new Scroll();
        s.vServer = new MyVector();
        s.vClan = vServer;
        s.vWorld = vServer;
        s.vEvent = vServer;
        s._filteredView = new MyVector();
        s._sb = new StringBuilder(96);
        s._menuListener = new MenuListener();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_DauGiaScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_DauGiaScr = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	private const int HEADER_H = 20;
	private const int POPUP_PAD_X = 6;
	private const int ROW_ITEM_PAD = 3;
	private const int ICON_TEXT_GAP = 6;
    private static ref int _rowSelect => ref _S._rowSelect;
    private static Scroll scrList => _S.scrList;
    private static ref bool _isLoading => ref _S._isLoading;
    public static MyVector vServer => _S.vServer;
    public static ref MyVector vClan => ref _S.vClan;
    public static ref MyVector vWorld => ref _S.vWorld;
    public static ref MyVector vEvent => ref _S.vEvent;
    public static ref int profitLuong => ref _S.profitLuong;
    public static ref int _persistedTab => ref _S._persistedTab;
    private static MyVector _filteredView => _S._filteredView;
    private static ref bool _viewCacheValid => ref _S._viewCacheValid;
    private static ref int _frameNowSec => ref _S._frameNowSec;
    private static ref int _rowH => ref _S._rowH;
    private static ref int _headerY => ref _S._headerY;
    private static ref int _reloadBtnX => ref _S._reloadBtnX;
    private static ref int _reloadBtnY => ref _S._reloadBtnY;
    private static ref int _reloadBtnW => ref _S._reloadBtnW;
    private static ref int _reloadBtnH => ref _S._reloadBtnH;
    private static ref int _listY => ref _S._listY;
    private static ref int _listClipH => ref _S._listClipH;
    private static ref int _frameLeft => ref _S._frameLeft;
    private static ref int _frameW => ref _S._frameW;
    private static ref int _xstart => ref _S._xstart;
    private static ref int _colW => ref _S._colW;
    private static ref int _itemRectX => ref _S._itemRectX;
    private static ref int _itemRectY => ref _S._itemRectY;
    private static ref int _itemRectW => ref _S._itemRectW;
    private static ref int _itemRectH => ref _S._itemRectH;
    private static ref int _filterCbX => ref _S._filterCbX;
    private static ref int _filterCbY => ref _S._filterCbY;
    private static ref int _filterCbW => ref _S._filterCbW;
    private static ref int _filterCbH => ref _S._filterCbH;
    private static ref int _bottomTextY => ref _S._bottomTextY;
    private static ref int _prevPX => ref _S._prevPX;
    private static ref int _prevPY => ref _S._prevPY;
    private static ref int _prevPW => ref _S._prevPW;
    private static ref int _prevPH => ref _S._prevPH;
    private static ref int _prevZoom => ref _S._prevZoom;
    private static ref int _viewFirst => ref _S._viewFirst;
    private static ref int _viewLast => ref _S._viewLast;
    private static ref int _viewTotal => ref _S._viewTotal;
    private static ref bool _filterOnlyMyBids => ref _S._filterOnlyMyBids;
    private static StringBuilder _sb => _S._sb;
    private static IActionListener _menuListener => _S._menuListener;

	private class MenuListener : IActionListener
	{
		public void perform(int id, object p)
		{
			switch (id)
			{
				case 311200:
					onCmdSelect();
					break;
				case 311201:
					onCmdBid();
					break;
				case 311202:
					onCmdBuyout();
					break;
				case 311203:
					GameCanvas.endDlg();
					DoBidConfirmed((DauGiaEntry)p);
					break;
				case 311204:
					GameCanvas.endDlg();
					DoBuyoutConfirmed((DauGiaEntry)p);
					break;
			}
		}
	}

	public static void resetState()
	{
		_rowSelect = -1;
		_viewCacheValid = false;
		scrList.clear();
		_isLoading = true;
		RefreshCommands();
		Service.gI().requestCurrencyRoleSync();
		Service.gI().requestAuctionList(0);
	}

	public static void setLoading(bool isLoading)
	{
		_isLoading = isLoading;
	}

	public static void clearLists()
	{
		vServer.removeAllElements();
		_viewCacheValid = false;
	}

	public static DauGiaEntry GetSelected()
	{
		MyVector v = CurListView();
		if (_rowSelect < 0 || _rowSelect >= v.size())
		{
			return null;
		}
		return (DauGiaEntry)v.elementAt(_rowSelect);
	}

	public static string CurrencyUnit(sbyte currencyType)
	{
		if (currencyType == DauGiaEntry.CURRENCY_XU)
		{
			return "Xu";
		}
		if (currencyType == DauGiaEntry.CURRENCY_COIN)
		{
			return "Coin";
		}
		return "Lượng";
	}

	private static long GetMyBalanceForCurrency(Char me, sbyte currencyType)
	{
		if (me == null)
		{
			return 0L;
		}
		if (currencyType == DauGiaEntry.CURRENCY_XU)
		{
			return System.Math.Max(0L, (long)me.xu);
		}
		if (currencyType == DauGiaEntry.CURRENCY_COIN)
		{
			return System.Math.Max(0L, me.coinGKK) + System.Math.Max(0L, me.coin);
		}
		return System.Math.Max(0L, (long)me.luong);
	}

	private static string FormatPrice(long val, sbyte currencyType)
	{
		return NinjaUtil.numberToString(val.ToString()) + " " + CurrencyUnit(currencyType);
	}

	private static MyVector CurListView()
	{
		if (!_filterOnlyMyBids)
		{
			return vServer;
		}
		if (_viewCacheValid)
		{
			return _filteredView;
		}
		_filteredView.removeAllElements();
		for (int i = 0, n = vServer.size(); i < n; i++)
		{
			DauGiaEntry e = (DauGiaEntry)vServer.elementAt(i);
			if (e != null && e.isMyBid)
			{
				_filteredView.addElement(e);
			}
		}
		_viewCacheValid = true;
		return _filteredView;
	}

	private static string Trunc(mFont f, string s, int maxW)
	{
		if (string.IsNullOrEmpty(s) || f.getWidth(s) <= maxW)
		{
			return s ?? string.Empty;
		}
		int ellipsisW = f.getWidth("..");
		int lo = 1, hi = s.Length - 1, best = 1;
		while (lo <= hi)
		{
			int mid = (lo + hi) >> 1;
			if (f.getWidth(s.Substring(0, mid)) + ellipsisW <= maxW)
			{
				best = mid;
				lo = mid + 1;
			}
			else
			{
				hi = mid - 1;
			}
		}
		return s.Substring(0, best) + "..";
	}

	private static string FmtTime(int sec)
	{
		if (sec <= 0)
		{
			return "0s";
		}
		_sb.Length = 0;
		if (sec < 60)
		{
			if (sec < 10)
			{
				_sb.Append('0');
			}
			_sb.Append(sec).Append('s');
			return _sb.ToString();
		}
		int h = sec / 3600;
		int m = (sec % 3600) / 60;
		int s = sec % 60;
		if (h > 0)
		{
			_sb.Append(h).Append("h");
			if (m < 10)
			{
				_sb.Append('0');
			}
			_sb.Append(m).Append("p");
		}
		else
		{
			_sb.Append(m).Append("p");
			if (s < 10)
			{
				_sb.Append('0');
			}
			_sb.Append(s).Append("s");
		}
		return _sb.ToString();
	}

	private static void BuildLayout()
	{
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;
		int zoom = mGraphics.zoomLevel;

		if (px == _prevPX && py == _prevPY && pw == _prevPW && ph == _prevPH && zoom == _prevZoom)
		{
			return;
		}
		_prevPX = px;
		_prevPY = py;
		_prevPW = pw;
		_prevPH = ph;
		_prevZoom = zoom;

		_xstart = px + POPUP_PAD_X;
		_colW = pw - POPUP_PAD_X * 2;
		_frameLeft = _xstart;
		_frameW = _colW;

		bool portrait = GameCanvas.isPortraitUI();
		int headerH = portrait ? (HEADER_H + 15) : HEADER_H;
		_headerY = py + 11;
		_reloadBtnW = 48;
		_reloadBtnH = 16;
		_reloadBtnX = _frameLeft + _frameW - _reloadBtnW - 2;
		_reloadBtnY = _headerY + 2;

		_listY = _headerY + headerH + 4;
		int bottomLineY = py + ph - 18;
		_listClipH = System.Math.Max(60, bottomLineY - 4 - _listY);

		int fh = mFont.tahoma_7_white.getHeight();
		_filterCbX = _frameLeft + 2;
		_filterCbY = bottomLineY + 1;
		_filterCbW = 12;
		_filterCbH = 12;
		_bottomTextY = _filterCbY + (_filterCbH - fh) / 2;
	}

	public static void paint(mGraphics g)
	{
		if (!GameScr.isDauGia)
		{
			return;
		}

		_frameNowSec = (int)(mSystem.getCurrentTimeMillis() / 1000);
		_rowH = GameCanvas.isPortraitUI() ? System.Math.Max(44, GameScr.indexSize + 16) : System.Math.Max(34, GameScr.indexSize + 8);
		_viewCacheValid = false;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);
		GameScr.paintTitle2(g, "Đấu Giá Toàn SERVER", GameScr.popupX + GameScr.popupW / 2, GameScr.popupY);

		BuildLayout();
		PaintHeaderBar(g);

		g.fillRoundRectAlpha(_frameLeft, _listY - 2, _frameW, _listClipH + 4, 6, Paint.OBSIDIAN_SUB_BG, 0.94f);
		g.setColor(0x4D5B74);
		g.drawRoundRect(_frameLeft, _listY - 2, _frameW, _listClipH + 4, 6, 6);

		PaintList(g);
		PaintFooterBar(g);

		GameScr.resetTranslate(g);
	}

	private static void PaintHeaderBar(mGraphics g)
	{
		bool portrait = GameCanvas.isPortraitUI();
		int headerH = portrait ? (HEADER_H + 15) : HEADER_H;
		g.fillRoundRectAlpha(_frameLeft, _headerY, _frameW, headerH, 6, 0x23190D, 0.95f);
		g.setColor(0xD6A84F);
		g.drawRoundRect(_frameLeft, _headerY, _frameW, headerH, 6, 6);

		string floorBadge = "SÀN TOÀN SERVER (" + vServer.size() + ")";
		mFont.tahoma_7b_yellow.drawStringVCenter(g, floorBadge, _frameLeft + 6, _headerY, HEADER_H, mFont.LEFT);

		// Nút Tải lại
		bool held = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(_reloadBtnX, _reloadBtnY, _reloadBtnW, _reloadBtnH);
		g.fillRoundRectAlpha(_reloadBtnX, _reloadBtnY, _reloadBtnW, _reloadBtnH, 5, held ? 0x2A3F5F : 0x1A2940, 0.96f);
		g.setColor(0x8FA9C8);
		g.drawRoundRect(_reloadBtnX, _reloadBtnY, _reloadBtnW, _reloadBtnH, 5, 5);
		mFont.tahoma_7_white.drawStringVCenter(g, "Tải lại", _reloadBtnX + _reloadBtnW / 2, _reloadBtnY, _reloadBtnH, mFont.CENTER);

		// Ví tương ứng với vật phẩm đang chọn (hoặc tổng quan Coin/Lượng)
		Char me = Char.getMyChar();
		if (me != null)
		{
			DauGiaEntry sel = GetSelected();
			string walletStr;
			mFont walletFont;
			if (sel != null)
			{
				long bal = GetMyBalanceForCurrency(me, sel.currencyType);
				walletStr = "Ví " + CurrencyUnit(sel.currencyType) + ": " + NinjaUtil.numberToString(bal.ToString());
				walletFont = (sel.currencyType == DauGiaEntry.CURRENCY_COIN)
					? mFont.tahoma_7_green
					: mFont.tahoma_7_yellow;
			}
			else
			{
				long totalCoin = System.Math.Max(0L, me.coinGKK) + System.Math.Max(0L, me.coin);
				walletStr = "Coin: " + NinjaUtil.numberToString(totalCoin.ToString()) + " | Lượng: " + NinjaUtil.numberToString(me.luong.ToString());
				walletFont = mFont.tahoma_7_white;
			}
			if (portrait)
			{
				int wY = _headerY + HEADER_H + 1;
				walletFont.drawString(g, Trunc(walletFont, walletStr, _frameW - 12), _frameLeft + 6, wY, mFont.LEFT);
			}
			else
			{
				int maxWalletW = System.Math.Max(40, _reloadBtnX - (_frameLeft + 125));
				walletFont.drawStringVCenter(g, Trunc(walletFont, walletStr, maxWalletW), _reloadBtnX - 6, _headerY, HEADER_H, mFont.RIGHT);
			}
		}
	}

	private static void PaintFooterBar(mGraphics g)
	{
		GameCanvas.paintz.paintCheckPass(g, _filterCbX, _filterCbY, _filterOnlyMyBids, false);
		mFont.tahoma_7_white.drawString(g, "Đang giữ giá", _filterCbX + 16, _bottomTextY, mFont.LEFT);

		PaintNumCount(g);

		Char me = Char.getMyChar();
		if (me != null)
		{
			string xuStr = "Xu: " + NinjaUtil.numberToString(me.xu.ToString());
			mFont.tahoma_7_yellow.drawString(g, xuStr, _frameLeft + _frameW - 2, _bottomTextY, mFont.RIGHT);
		}
	}

	private static void PaintNumCount(mGraphics g)
	{
		int total = _viewTotal;
		if (total <= 0)
		{
			return;
		}
		int idx = _rowSelect;
		if (idx < 0)
		{
			idx = _viewFirst;
		}
		if (idx < 0)
		{
			idx = 0;
		}
		if (idx >= total)
		{
			idx = total - 1;
		}
		int cur = (idx + 1 >= total) ? total : (idx + 1);
		_sb.Length = 0;
		_sb.Append(cur).Append('/').Append(total);
		mFont.tahoma_7_yellow.drawString(g, _sb.ToString(),
			GameScr.popupX + GameScr.popupW / 2, _bottomTextY, mFont.CENTER, mFont.tahoma_7_grey);
	}

	private static void PaintList(mGraphics g)
	{
		MyVector v = CurListView();

		_viewFirst = 0;
		_viewLast = 0;
		_viewTotal = v != null ? v.size() : 0;

		if (_isLoading)
		{
			GameCanvas.paintShukiren(GameScr.popupX + GameScr.popupW / 2, _listY + _listClipH / 2 - 10, g, false);
			mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT,
				GameScr.popupX + GameScr.popupW / 2, _listY + _listClipH / 2 + 6, mFont.CENTER);
			return;
		}

		if (v == null || v.size() == 0)
		{
			string emptyMsg = _filterOnlyMyBids
				? "Bạn hiện chưa giữ giá cao nhất ở phiên nào."
				: "Hiện chưa có phiên Đấu Giá Toàn SERVER nào đang mở.";
			string[] lines = mFont.tahoma_7_white.splitFontArray(emptyMsg, System.Math.Max(100, _frameW - 14));
			int startY = _listY + (_listClipH - lines.Length * 12) / 2;
			for (int li = 0; li < lines.Length; li++)
			{
				mFont.tahoma_7_white.drawString(g, lines[li], GameScr.popupX + GameScr.popupW / 2, startY + li * 12, mFont.CENTER);
			}
			return;
		}

		int rowH = _rowH;
		scrList.setStyle(v.size(), rowH, _xstart + 2, _listY, _colW - 4, _listClipH, true, 1);

		GameScr.resetTranslate(g);
		scrList.setClip(g, _xstart + 2, _listY, _colW - 4, _listClipH);

		int n = v.size();
		int topOffset = scrList.cmy - rowH;
		int bottomOffset = scrList.cmy + _listClipH + rowH;
		int first = topOffset <= 0 ? 0 : topOffset / rowH;
		int last = bottomOffset <= 0 ? 0 : (bottomOffset / rowH) + 1;
		if (first < 0)
		{
			first = 0;
		}
		if (last > n)
		{
			last = n;
		}

		_viewFirst = first;
		_viewLast = last;
		_viewTotal = n;

		for (int i = first; i < last; i++)
		{
			int rowTop = _listY + i * rowH;
			PaintRow(g, (DauGiaEntry)v.elementAt(i), i, rowTop);
		}

		GameScr.resetTranslate(g);
	}

	private static void PaintRow(mGraphics g, DauGiaEntry e, int rowIndex, int rowTop)
	{
		if (e == null || e.stand == null || e.stand.item == null || e.stand.item.template == null)
		{
			return;
		}

		ItemStands st = e.stand;
		Item item = st.item;
		int idx = GameScr.indexSize;
		bool sel = rowIndex == _rowSelect;

		bool finishing = (e.state != null && e.state.finishedAt > 0) || e.status != 0;
		bool iWon = e.state != null && e.state.iWon;

		int bgX = _xstart + 4;
		int bgW = System.Math.Max(40, _colW - 8);
		int bgY = rowTop + 1;
		int bgH = _rowH - 3;

		int bgCol = finishing
			? (iWon ? 0x123B1A : 0x2F1616)
			: (sel ? 0x3B2A14 : (e.isMyBid ? 0x162B24 : Paint.OBSIDIAN_CARD_BG));
		int borderCol = finishing
			? (iWon ? 0x4CE062 : 0xCC4444)
			: (sel ? 0xF5CC6A : (e.isMyBid ? 0x4BD48B : 0x3C4B63));

		g.fillRoundRectAlpha(bgX, bgY, bgW, bgH, 5, bgCol, 0.94f);
		g.setColor(borderCol);
		g.drawRoundRect(bgX, bgY, bgW, bgH, 5, 5);

		int iconX = bgX + ROW_ITEM_PAD + 1;
		int iconY = bgY + (bgH - idx) / 2;
		Paint.PaintObsidianSlot(g, iconX, iconY, idx, idx, false, !item.isLock, 4);
		GameScr.gI().paintItem(g, item, iconX, iconY, 0, 1);
		if (sel)
		{
			Paint.PaintObsidianSlotFocus(g, iconX, iconY, idx, idx, 4);
		}
		else
		{
			Paint.PaintObsidianSlotBorder(g, iconX, iconY, idx, idx, !item.isLock, 4);
		}
		if (item.isLock)
		{
			Paint.PaintObsidianLockBadge(g, iconX, iconY);
		}

		string coinPhieuBadge = (item.template != null && item.template.id == 1460) ? PhucLoi.ResolveItemSlotBadge(item) : string.Empty;
		if (!string.IsNullOrEmpty(coinPhieuBadge))
		{
			mFont.number_yellow.drawString(g, coinPhieuBadge, iconX + idx - 1, iconY + idx - 9, mFont.RIGHT);
		}
		else if (item.quantity > 1)
		{
			_sb.Length = 0;
			_sb.Append(item.quantity);
			mFont.number_yellow.drawString(g, _sb.ToString(), iconX + idx - 1, iconY + idx - 9, mFont.RIGHT);
		}

		int tx = iconX + idx + ICON_TEXT_GAP;
		int rowRight = bgX + bgW - 6;

		// Đồng hồ / Trạng thái góc trên phải
		int now = _frameNowSec;
		int secWait = st.timeStart - now;
		int secAuction = st.timeEnd - now;

		mFont fTime;
		string timeLabel;
		if (finishing)
		{
			fTime = iWon ? mFont.tahoma_7b_green : mFont.tahoma_7_red;
			timeLabel = iWon ? "Bạn thắng!" : (e.status == 3 ? "Đã huỷ" : "Đã chốt");
		}
		else if (secWait > 0)
		{
			fTime = mFont.tahoma_7_blue;
			timeLabel = "Chờ " + FmtTime(secWait);
		}
		else if (secAuction > 0)
		{
			fTime = secAuction <= 30 ? mFont.tahoma_7b_red : mFont.tahoma_7_green;
			timeLabel = FmtTime(secAuction);
		}
		else
		{
			fTime = mFont.tahoma_7_red;
			timeLabel = "Đang chốt";
		}

		int line1Y = bgY + 3;
		int line2Y = bgY + bgH - 13;

		fTime.drawString(g, timeLabel, rowRight, line1Y, mFont.RIGHT);
		int timeW = fTime.getWidth(timeLabel);

		// Badge loại tiền tệ rõ ràng: [Xu] / [Lượng] / [Coin]
		string curTag = "[" + CurrencyUnit(e.currencyType) + "]";
		mFont curFont = e.currencyType == DauGiaEntry.CURRENCY_COIN
			? mFont.tahoma_7b_green
			: (e.currencyType == DauGiaEntry.CURRENCY_LUONG ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow);
		curFont.drawString(g, curTag, tx, line1Y, mFont.LEFT);
		int curTagW = curFont.getWidth(curTag) + 4;

		// Tên vật phẩm (+upgrade) + Người đang dẫn đầu
		string fullName = item.template.name;
		if (item.upgrade > 0)
		{
			fullName += " +" + item.upgrade;
		}
		if (e.hasBid)
		{
			fullName += e.isMyBid
				? " [Bạn giữ giá]"
				: (!string.IsNullOrEmpty(e.highestBidderName) ? (" [" + e.highestBidderName + "]") : " [Đã có bid]");
		}
		int maxNameW = System.Math.Max(30, rowRight - timeW - 8 - (tx + curTagW));
		mFont nameFont = e.isMyBid ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		nameFont.drawString(g, Trunc(nameFont, fullName, maxNameW), tx + curTagW, line1Y, mFont.LEFT);

		// Dòng 2 (& dòng 3 riêng ở màn dọc để không bao giờ đè Bước / Đứt)
		string unit = CurrencyUnit(e.currencyType);
		string pricePrefix = e.hasBid ? "Giá: " : "K.Điểm: ";
		string priceText = pricePrefix + NinjaUtil.numberToString(st.price.ToString()) + " " + unit;
		string rightMeta = "Bước: +" + NinjaUtil.numberToString(System.Math.Max(1, e.stepPrice).ToString());
		if (e.HasBuyout())
		{
			rightMeta += " | Đứt: " + NinjaUtil.numberToString(e.buyoutPrice.ToString()) + " " + unit;
		}
		if (GameCanvas.isPortraitUI())
		{
			int availW = System.Math.Max(40, rowRight - tx);
			int pLine2Y = bgY + 15;
			int pLine3Y = bgY + 27;
			mFont.tahoma_7_yellow.drawString(g, Trunc(mFont.tahoma_7_yellow, priceText, availW), tx, pLine2Y, mFont.LEFT);
			mFont.tahoma_7_grey.drawString(g, Trunc(mFont.tahoma_7_grey, rightMeta, availW), tx, pLine3Y, mFont.LEFT);
		}
		else
		{
			mFont.tahoma_7_yellow.drawString(g, priceText, tx, line2Y, mFont.LEFT);
			int priceW = mFont.tahoma_7_yellow.getWidth(priceText) + 8;
			int maxMetaW = System.Math.Max(20, rowRight - (tx + priceW));
			mFont.tahoma_7_grey.drawString(g, Trunc(mFont.tahoma_7_grey, rightMeta, maxMetaW), rowRight, line2Y, mFont.RIGHT);
		}
	}

	public static void updateKey()
	{
		if (!GameScr.isDauGia)
		{
			return;
		}

		_frameNowSec = (int)(mSystem.getCurrentTimeMillis() / 1000);
		_rowH = GameCanvas.isPortraitUI() ? System.Math.Max(44, GameScr.indexSize + 16) : System.Math.Max(34, GameScr.indexSize + 8);
		_viewCacheValid = false;

		MyVector vClamp = CurListView();
		int sizeClamp = vClamp != null ? vClamp.size() : 0;
		if (sizeClamp <= 0)
		{
			_rowSelect = -1;
		}
		else if (_rowSelect >= sizeClamp)
		{
			_rowSelect = sizeClamp - 1;
		}

		if (GameScr.isPaintItemInfo)
		{
			HandleInputWhileItemInfoOpen();
			return;
		}
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}

		BuildLayout();

		if (GameCanvas.isTouch)
		{
			HandleTouch();
			if (Main.isPC && !GameCanvas.isPointerDown)
			{
				HandleKeyboard();
			}
		}
		else
		{
			HandleKeyboard();
		}

		RefreshCommands();
		if (!GameCanvas.isPointerDown)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
		}
	}

	private static void HandleInputWhileItemInfoOpen()
	{
		if (GetSelected() == null)
		{
			CloseItemInfo();
			return;
		}

		bool tapOutside =
			GameCanvas.isTouch &&
			GameCanvas.isPointerJustRelease &&
			GameCanvas.isPointerClick &&
			!GameCanvas.isPointerHoldIn(GameScr.inforX, GameScr.inforY, GameScr.inforW, GameScr.inforH);

		if (tapOutside)
		{
			CloseItemInfo();
			return;
		}

		GameScr.scrInfo.updateKey();
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private static void HandleTouch()
	{
		ScrollResult sr = UpdateScroll();
		int px = GameCanvas.px;
		int py = GameCanvas.py;

		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			if (TryTapReload(px, py))
			{
				return;
			}
			if (TryToggleMyBidFilter(px, py))
			{
				return;
			}
			TryClickRow(sr, px, py);
		}
		else if (sr != null && (sr.isDowning || sr.isFinish) && sr.selected >= 0)
		{
			_rowSelect = sr.selected;
		}
	}

	private static void HandleKeyboard()
	{
		UpdateScroll();

		MyVector v = CurListView();
		int size = v != null ? v.size() : 0;

		if (size > 0)
		{
			if (_rowSelect < 0)
			{
				_rowSelect = 0;
			}

			int prev = _rowSelect;
			bool down = GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25];
			bool up = GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24];

			if (down)
			{
				_rowSelect = System.Math.Min(_rowSelect + 1, size - 1);
			}
			if (up)
			{
				_rowSelect = System.Math.Max(_rowSelect - 1, 0);
			}

			if (_rowSelect != prev)
			{
				scrList.moveTo(_rowSelect * _rowH);
			}
		}
	}

	private static bool TryTapReload(int px, int py)
	{
		if (px < _reloadBtnX || px > _reloadBtnX + _reloadBtnW || py < _reloadBtnY || py > _reloadBtnY + _reloadBtnH)
		{
			return false;
		}
		Sound.play(Sound.MBClick, 0.5f);
		_isLoading = true;
		Service.gI().requestCurrencyRoleSync();
		Service.gI().requestAuctionList(0);
		return true;
	}

	private static bool TryClickRow(ScrollResult sr, int px, int py)
	{
		if (!IsInListArea(px, py))
		{
			return false;
		}

		bool scrollDone = sr != null && sr.isFinish && sr.selected >= 0;
		int row = scrollDone
			? sr.selected
			: (py - _listY + scrList.cmy) / _rowH;

		MyVector v = CurListView();
		if (row < 0 || row >= v.size())
		{
			return false;
		}

		DauGiaEntry e = (DauGiaEntry)v.elementAt(row);
		if (e == null || e.stand == null || e.stand.item == null || e.stand.item.template == null)
		{
			return false;
		}

		_rowSelect = row;
		CacheItemRect(row);
		Sound.play(Sound.MBClick, 0.5f);
		return true;
	}

	private static bool IsInListArea(int px, int py)
	{
		return px >= _xstart && px <= _xstart + _colW
			&& py >= _listY && py <= _listY + _listClipH;
	}

	private static ScrollResult UpdateScroll()
	{
		MyVector v = CurListView();
		if (v == null || v.size() == 0)
		{
			return null;
		}

		scrList.setStyle(v.size(), _rowH, _xstart + 2, _listY, _colW - 4, _listClipH, true, 1);
		ScrollResult sr = scrList.updateKey();
		scrList.updatecm();
		return sr;
	}

	private static bool TryToggleMyBidFilter(int px, int py)
	{
		int hitW = _filterCbW + 18 + mFont.tahoma_7_white.getWidth("Đang giữ giá");
		int hitH = System.Math.Max(_filterCbH + 4, mFont.tahoma_7_white.getHeight() + 4);

		if (px < _filterCbX - 2 || px > _filterCbX + hitW || py < _filterCbY - 2 || py > _filterCbY + hitH)
		{
			return false;
		}

		_filterOnlyMyBids = !_filterOnlyMyBids;
		_rowSelect = -1;
		_viewCacheValid = false;
		scrList.clear();
		Sound.play(Sound.MBClick, 0.5f);
		return true;
	}

	private static void RefreshCommands()
	{
		if (!GameScr.isDauGia)
		{
			return;
		}
		GameScr gs = GameScr.gI();

		if (GameScr.isPaintItemInfo)
		{
			gs.left = null;
			return;
		}

		DauGiaEntry e = GetSelected();
		Item it = (e != null && e.stand != null) ? e.stand.item : null;

		if (it == null || it.template == null)
		{
			gs.center = null;
			gs.left = null;
			return;
		}

		int now = _frameNowSec;
		bool waiting = e.stand.timeStart - now > 0;
		bool expired = e.stand.timeEnd - now <= 0;
		bool finishing = (e.state != null && e.state.finishedAt > 0) || e.status != 0;

		string centerLabel = GameCanvas.isTouch ? mResources.VIEW : string.Empty;
		gs.center = new Command(centerLabel, 311104, null);

		if (waiting || expired || finishing)
		{
			gs.left = null;
		}
		else
		{
			string leftLabel = GameCanvas.isTouch ? "Chọn" : string.Empty;
			gs.left = new Command(leftLabel, _menuListener, 311200, null);
		}
	}

	public static void onCmdSelect()
	{
		if (!GameScr.isDauGia)
		{
			return;
		}

		DauGiaEntry e = GetSelected();
		Item it = (e != null && e.stand != null) ? e.stand.item : null;
		if (it == null || it.template == null)
		{
			GameCanvas.startOKDlg("Hãy chọn vật phẩm trên sàn Đấu Giá Toàn SERVER.");
			return;
		}

		int now = _frameNowSec;
		bool waiting = e.stand.timeStart - now > 0;
		bool expired = e.stand.timeEnd - now <= 0;
		bool finishing = (e.state != null && e.state.finishedAt > 0) || e.status != 0;
		if (waiting || expired || finishing)
		{
			return;
		}

		string unit = CurrencyUnit(e.currencyType);
		long nextBid = ComputeNextBidPrice(e);
		MyVector menuItems = new MyVector();
		string bidLabel = (e.isMyBid ? "Tăng giá (" : "Đấu giá (") + NinjaUtil.numberToString(nextBid.ToString()) + " " + unit + ")";
		menuItems.addElement(new Command(bidLabel, _menuListener, 311201, null));
		if (e.HasBuyout())
		{
			string buyLabel = "Mua đứt (" + NinjaUtil.numberToString(e.buyoutPrice.ToString()) + " " + unit + ")";
			menuItems.addElement(new Command(buyLabel, _menuListener, 311202, null));
		}

		GameCanvas.menu.startAt(menuItems, 0);
	}

	private static long ComputeNextBidPrice(DauGiaEntry e)
	{
		if (e == null || e.stand == null)
		{
			return 0L;
		}
		if (!e.hasBid)
		{
			return System.Math.Max(1L, (long)e.stand.price);
		}
		long step = System.Math.Max(1L, (long)e.stepPrice);
		long bidPrice = (long)e.stand.price + step;
		if (e.HasBuyout() && bidPrice > e.buyoutPrice)
		{
			bidPrice = e.buyoutPrice;
		}
		return bidPrice;
	}

	private static void onCmdBid()
	{
		if (!GameScr.isDauGia)
		{
			return;
		}

		DauGiaEntry e = GetSelected();
		Item it = (e != null && e.stand != null) ? e.stand.item : null;
		if (it == null || it.template == null)
		{
			GameCanvas.startOKDlg("Hãy chọn vật phẩm.");
			return;
		}

		int now = _frameNowSec;
		if (e.stand.timeStart - now > 0 || e.stand.timeEnd - now <= 0 || e.status != 0)
		{
			return;
		}

		long bidPrice = ComputeNextBidPrice(e);
		Char me = Char.getMyChar();
		long myBal = GetMyBalanceForCurrency(me, e.currencyType);
		string unit = CurrencyUnit(e.currencyType);
		string walletDetail = (e.currencyType == DauGiaEntry.CURRENCY_COIN && me != null)
			? (" (GKK: " + NinjaUtil.numberToString(me.coinGKK.ToString()) + " + Nạp: " + NinjaUtil.numberToString(me.coin.ToString()) + ")")
			: string.Empty;

		string actionVerb = e.isMyBid ? "TĂNG GIÁ" : "ĐẶT GIÁ";
		string msg = "Xác nhận " + actionVerb + " vật phẩm «" + it.template.name + "»?\n"
			+ "- Số tiền trừ ngay: " + FormatPrice(bidPrice, e.currencyType) + " (Đơn vị: " + unit.ToUpper() + ")\n"
			+ "- Số dư " + unit + " hiện có: " + NinjaUtil.numberToString(myBal.ToString()) + " " + unit + walletDetail;

		Command yes = new Command(mResources.YES, _menuListener, 311203, e);
		Command no = new Command(mResources.NO, GameCanvas.instance, 8882, null);
		GameCanvas.startYesNoDlg(msg, yes, no);
	}

	private static void onCmdBuyout()
	{
		if (!GameScr.isDauGia)
		{
			return;
		}

		DauGiaEntry e = GetSelected();
		Item it = (e != null && e.stand != null) ? e.stand.item : null;
		if (it == null || it.template == null)
		{
			GameCanvas.startOKDlg("Hãy chọn vật phẩm.");
			return;
		}

		int now = _frameNowSec;
		if (e.stand.timeStart - now > 0 || e.stand.timeEnd - now <= 0 || !e.HasBuyout() || e.status != 0)
		{
			return;
		}

		Char me = Char.getMyChar();
		long myBal = GetMyBalanceForCurrency(me, e.currencyType);
		string unit = CurrencyUnit(e.currencyType);
		string walletDetail = (e.currencyType == DauGiaEntry.CURRENCY_COIN && me != null)
			? (" (GKK: " + NinjaUtil.numberToString(me.coinGKK.ToString()) + " + Nạp: " + NinjaUtil.numberToString(me.coin.ToString()) + ")")
			: string.Empty;

		string msg = "Xác nhận MUA ĐỨT vật phẩm «" + it.template.name + "»?\n"
			+ "- Giá mua đứt: " + FormatPrice(e.buyoutPrice, e.currencyType) + " (Đơn vị: " + unit.ToUpper() + ")\n"
			+ "- Số dư " + unit + " hiện có: " + NinjaUtil.numberToString(myBal.ToString()) + " " + unit + walletDetail + "\n"
			+ "(Vật phẩm sẽ gửi an toàn vào Hộp Thư ngay sau khi mua!)";

		Command yes = new Command(mResources.YES, _menuListener, 311204, e);
		Command no = new Command(mResources.NO, GameCanvas.instance, 8882, null);
		GameCanvas.startYesNoDlg(msg, yes, no);
	}

	private static void DoBidConfirmed(DauGiaEntry e)
	{
		if (e == null || e.stand == null || e.stand.item == null)
		{
			return;
		}
		GameCanvas.msgdlg.pleasewait();
		Service.gI().placeBid(e.stand.item.itemId);
	}

	private static void DoBuyoutConfirmed(DauGiaEntry e)
	{
		if (e == null || e.stand == null || e.stand.item == null)
		{
			return;
		}
		GameCanvas.msgdlg.pleasewait();
		Service.gI().buyout(e.stand.item.itemId);
	}

	public static void onCmdViewInfo()
	{
		if (!GameScr.isDauGia)
		{
			return;
		}

		if (GameScr.isPaintItemInfo)
		{
			CloseItemInfo();
			return;
		}

		DauGiaEntry e = GetSelected();
		if (e == null || e.stand == null || e.stand.item == null || e.stand.item.template == null)
		{
			GameCanvas.startOKDlg("Hãy chọn vật phẩm.");
			return;
		}

		if (_rowSelect < 0)
		{
			_rowSelect = 0;
		}
		CacheItemRect(_rowSelect);
		OpenItemInfo(e.stand.item);
	}

	private static void CacheItemRect(int row)
	{
		int rowY = _listY + row * _rowH - scrList.cmy;
		int iconX = _xstart + 4 + ROW_ITEM_PAD + 1;
		_itemRectX = iconX;
		_itemRectY = rowY + 4;
		_itemRectW = GameScr.indexSize;
		_itemRectH = GameScr.indexSize;
	}

	private static void OpenItemInfo(Item item)
	{
		GameScr.dauGiaItemRectX = _itemRectX;
		GameScr.dauGiaItemRectY = _itemRectY;
		GameScr.dauGiaItemRectW = _itemRectW;
		GameScr.dauGiaItemRectH = _itemRectH;
		GameScr.gI().updateItemInfo(item.typeUI, item);
	}

	private static void CloseItemInfo()
	{
		GameScr.isPaintItemInfo = false;
		GameScr.scrInfo.clear();
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
		RefreshCommands();
	}

	// ── Server handlers (`CMD 120`) ──────────────────────────────────────────

	/// <summary>Sub=2 : Danh sách sàn Đấu Giá Toàn SERVER (`ushort` count).</summary>
	public static void onAuctionList(Message msg)
	{
		try
		{
			vServer.removeAllElements();
			int count = msg.reader().readUnsignedShort();
			for (int i = 0; i < count; i++)
			{
				DauGiaEntry e = ReadEntry(msg);
				if (e != null)
				{
					vServer.addElement(e);
				}
			}
			_viewCacheValid = false;
			_isLoading = false;
		}
		catch (Exception ex)
		{
			_isLoading = false;
			Out.println("DauGiaScr.onAuctionList: " + ex.Message);
		}
	}

	/// <summary>Sub=4 : Kết quả trả giá từ server (đồng bộ đủ 4 ví Xu / Lượng / Coin / CoinGKK).</summary>
	public static void onBidResult(Message msg)
	{
		HandleActionResultPacket(msg, false);
	}

	/// <summary>Sub=6 : Kết quả mua đứt từ server (đồng bộ đủ 4 ví Xu / Lượng / Coin / CoinGKK).</summary>
	public static void onBuyoutResult(Message msg)
	{
		HandleActionResultPacket(msg, true);
	}

	private static void HandleActionResultPacket(Message msg, bool isBuyout)
	{
		try
		{
			GameCanvas.endDlg();
			int ok = msg.reader().readUnsignedByte();
			if (ok == 0)
			{
				GameCanvas.startOKDlg(msg.reader().readUTF());
				return;
			}
			sbyte currencyType = msg.reader().readByte();
			long newXu = msg.reader().readLong();
			long newLuong = msg.reader().readLong();
			long newCoin = msg.reader().readLong();
			long newCoinGkk = msg.reader().readLong();
			string okMsg = msg.reader().available() > 0 ? msg.reader().readUTF() : string.Empty;

			Char me = Char.getMyChar();
			if (me != null)
			{
				me.xu = System.Math.Max(0L, newXu);
				me.luong = System.Math.Max(0L, newLuong);
				me.coin = System.Math.Max(0L, newCoin);
				me.coinGKK = System.Math.Max(0L, newCoinGkk);
			}
			if (string.IsNullOrEmpty(okMsg))
			{
				okMsg = isBuyout
					? "Mua đứt thành công! Vật phẩm đã được gửi vào Hộp Thư."
					: ("Đặt giá thành công bằng " + CurrencyUnit(currencyType) + "!");
			}
			InfoMe.addInfo(okMsg, 45, mFont.tahoma_7_yellow);
		}
		catch (Exception ex)
		{
			Out.println("DauGiaScr.HandleActionResultPacket: " + ex.Message);
		}
	}

	/// <summary>Sub=7 : Broadcast cập nhật giá/thời gian/người dẫn đầu realtime.</summary>
	public static void onAuctionUpdate(Message msg)
	{
		try
		{
			int itemId = msg.reader().readInt();
			long newPrice = msg.reader().readLong();
			int timeEnd = msg.reader().readInt();
			bool isMyBid = msg.reader().readBoolean();
			string bidder = msg.reader().available() > 0 ? msg.reader().readUTF() : string.Empty;

			DauGiaEntry e = FindEntryById(itemId);
			if (e == null)
			{
				return;
			}

			e.stand.price = newPrice;
			e.stand.timeEnd = timeEnd;
			e.hasBid = true;
			e.isMyBid = isMyBid;
			e.highestBidderName = bidder ?? string.Empty;
			e.status = 0;
			if (e.state != null && e.state.finishedAt > 0)
			{
				e.state.finishedAt = 0;
				e.state.iWon = false;
			}
			_viewCacheValid = false;
		}
		catch (Exception ex)
		{
			Out.println("DauGiaScr.onAuctionUpdate: " + ex.Message);
		}
	}

	/// <summary>Sub=8 : Phiên đấu giá kết thúc hoặc bị Admin huỷ.</summary>
	public static void onAuctionFinished(Message msg)
	{
		try
		{
			int itemId = msg.reader().readInt();
			bool iWon = msg.reader().readBoolean();
			sbyte status = msg.reader().available() > 0 ? msg.reader().readByte() : (sbyte)1;
			string winner = msg.reader().available() > 0 ? msg.reader().readUTF() : string.Empty;

			DauGiaEntry e = FindEntryById(itemId);
			if (e == null)
			{
				return;
			}

			if (e.state == null)
			{
				e.state = new DauGiaEntryState();
			}
			e.state.finishedAt = (int)(mSystem.getCurrentTimeMillis() / 1000);
			e.state.iWon = iWon;
			e.state.status = status;
			e.status = status;
			e.isMyBid = iWon;
			if (!string.IsNullOrEmpty(winner))
			{
				e.highestBidderName = winner;
			}
			if (e.stand != null)
			{
				e.stand.timeEnd = (int)(mSystem.getCurrentTimeMillis() / 1000);
			}
			_viewCacheValid = false;

			if (iWon)
			{
				InfoMe.addInfo("Chúc mừng! Bạn thắng Đấu Giá Toàn SERVER! Vật phẩm đã gửi vào Hộp Thư.", 55, mFont.tahoma_7_yellow);
			}
		}
		catch (Exception ex)
		{
			Out.println("DauGiaScr.onAuctionFinished: " + ex.Message);
		}
	}

	private static DauGiaEntry ReadEntry(Message msg)
	{
		int auctionId = msg.reader().readInt();
		short templateId = msg.reader().readShort();
		int upgrade = msg.reader().readUnsignedByte();
		bool isLock = msg.reader().readBoolean();
		long expires = msg.reader().readLong();
		int sys = msg.reader().readUnsignedByte();

		int optCount = msg.reader().readUnsignedByte();
		MyVector opts = null;
		if (optCount > 0)
		{
			opts = new MyVector();
			for (int j = 0; j < optCount; j++)
			{
				opts.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
			}
		}
		int quantity = msg.reader().readInt();

		sbyte currencyType = msg.reader().readByte();
		long price = msg.reader().readLong();
		int timeStart = msg.reader().readInt();
		int timeEnd = msg.reader().readInt();
		long buyoutPrice = msg.reader().readLong();
		long stepPrice = msg.reader().readLong();
		bool hasBid = msg.reader().readBoolean();
		bool isMyBid = msg.reader().readBoolean();
		string highestBidderName = msg.reader().readUTF();
		sbyte status = msg.reader().readByte();

		ItemTemplate tpl = ItemTemplates.get(templateId);
		if (tpl == null)
		{
			return null;
		}

		Item item = new Item();
		item.itemId = auctionId;
		item.template = tpl;
		item.typeUI = 37;
		item.upgrade = (sbyte)upgrade;
		item.isLock = isLock;
		item.expires = expires;
		item.sys = (sbyte)sys;
		item.options = opts;
		item.quantity = quantity;

		ItemStands st = new ItemStands();
		st.item = item;
		st.price = price;
		st.timeStart = timeStart;
		st.timeEnd = timeEnd;

		DauGiaEntry e = new DauGiaEntry();
		e.stand = st;
		e.currencyType = currencyType;
		e.buyoutPrice = buyoutPrice;
		e.stepPrice = stepPrice;
		e.hasBid = hasBid;
		e.isMyBid = isMyBid;
		e.highestBidderName = highestBidderName ?? string.Empty;
		e.status = status;
		e.state = new DauGiaEntryState();
		if (status != 0)
		{
			e.state.finishedAt = (int)(mSystem.getCurrentTimeMillis() / 1000);
			e.state.iWon = (status == 1 && isMyBid);
			e.state.status = status;
		}
		e.isWaiting = st.timeStart - (int)(mSystem.getCurrentTimeMillis() / 1000) > 0;
		return e;
	}

	private static DauGiaEntry FindEntryById(int itemId)
	{
		for (int i = 0, n = vServer.size(); i < n; i++)
		{
			DauGiaEntry e = (DauGiaEntry)vServer.elementAt(i);
			if (e != null && e.stand != null && e.stand.item != null && e.stand.item.itemId == itemId)
			{
				return e;
			}
		}
		return null;
	}
}
