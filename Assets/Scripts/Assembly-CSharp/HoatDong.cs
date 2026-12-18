using System;
using System.Collections.Generic;

/// <summary>
/// Hệ thống HOẠT ĐỘNG 4 mục chuẩn OCD (Khung Bảng Chuẩn 2 Cột Size L: 355 x 215 px) — Đợt 3.
/// Giao tiếp qua CMD -124 (feature = 2):
///   0: Sự Kiện (Bài mô tả phân cấp logic, sạch đẹp, chỉ dùng tập dấu câu quy chuẩn)
///   1: Shop Sự Kiện (3 khung: Tên SK, Điểm SK, Lưới 2 cột x 2 hàng thẻ + ô SL + nút Mua/Đóng ngoài bảng)
///   2: Shop Đổi (1 khung full cuộn dọc đầy đủ 15 công thức NPC Hùng Võ Sư ID 36)
///   3: Chiến Trường (2 nhóm WIN & LOSE x 5 mốc hạng, nhận thưởng trực tiếp tại mốc đạt được)
/// </summary>
public class HoatDong : IActionListener
{

    public sealed class __TabState
    {
        public HoatDong _listener;
        public Command _cmdBuy;
        public int _selectedTab;
        public bool _isLoading;
        public string _eventDocTitle;
        public sbyte[] _rawDocLevels;
        public string[] _rawDocTexts;
        public WrappedDocLine[] _wrappedDocLines;
        public int _docTotalHeight;
        public int _lastWrappedWidth;
        public string _eventShopTitle;
        public int _eventShopPoint;
        public EventShopOfferCard[] _offers;
        public int _selectedOfferIdx;
        public int _editingQtyOfferIdx;
        public ShopDoiRecipeRow[] _recipes;
        public sbyte _warActiveGroup;
        public sbyte _warActiveBucket;
        public bool _warClaimed;
        public int _warPlayerPoint;
        public WarTierRow[] _warRows;
        public RaceBoardState _topLevelBoard;
        public RaceBoardState _topDameBoard;
        public int[] _tabScrollY;
        public float[] _tabPosY;
        public float _scrollVelY;
        public float _scrollEmaVelY;
        public float _scrollPreTouchVelY;
        public int _scrollStillFramesY;
        public bool _scrollWasRunningOnDown;
        public float _stripPosX;
        public float _stripVelX;
        public float _stripEmaVelX;
        public int _stripStillFramesX;
        public int _inertiaStripRow;
        public int _inertiaStripMaxX;
        public bool _touchActive;
        public int _downX;
        public int _downY;
        public int _lastX;
        public int _lastY;
        public int _dragAxis;
        public int _dragStripRow;
        public int _dragStripMaxX;
        public bool _downInVertArea;
    }

    private static void _InitTabState(__TabState s)
    {
        s._listener = new HoatDong();
        s._selectedTab = 0;
        s._isLoading = true;
        s._eventDocTitle = "Sự Kiện Hè";
        s._rawDocLevels = new sbyte[0];
        s._rawDocTexts = new string[0];
        s._wrappedDocLines = new WrappedDocLine[0];
        s._docTotalHeight = 0;
        s._lastWrappedWidth = -1;
        s._eventShopTitle = "Sự Kiện Hè";
        s._eventShopPoint = 0;
        s._offers = new EventShopOfferCard[0];
        s._selectedOfferIdx = 0;
        s._editingQtyOfferIdx = -1;
        s._recipes = new ShopDoiRecipeRow[0];
        s._warActiveGroup = -1;
        s._warActiveBucket = -1;
        s._warClaimed = false;
        s._warPlayerPoint = 0;
        s._warRows = new WarTierRow[0];
        s._topLevelBoard = new RaceBoardState();
        s._topDameBoard = new RaceBoardState();
        s._tabScrollY = new int[6];
        s._tabPosY = new float[6];
        s._scrollVelY = 0f;
        s._scrollEmaVelY = 0f;
        s._scrollPreTouchVelY = 0f;
        s._scrollStillFramesY = 0;
        s._scrollWasRunningOnDown = false;
        s._stripPosX = 0f;
        s._stripVelX = 0f;
        s._stripEmaVelX = 0f;
        s._stripStillFramesX = 0;
        s._inertiaStripRow = -1;
        s._inertiaStripMaxX = 0;
        s._touchActive = false;
        s._dragAxis = 0;
        s._dragStripRow = -1;
        s._dragStripMaxX = 0;
        s._downInVertArea = false;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_HoatDong;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_HoatDong = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public sealed class WrappedDocLine
	{
		public sbyte level;
		public string text = string.Empty;
		public int yOffset;
		public int height;
	}

	public sealed class EventShopOfferCard
	{
		public int index;
		public string title = string.Empty;
		public int pointPrice;
		public Item previewItem;
		public PhucLoi.RewardSlot iconSlot;
		public int inputQty = 1;
	}

	public sealed class ShopDoiRecipeRow
	{
		public int index;
		public string title = string.Empty;
		public int ratePct = 100;
		public PhucLoi.RewardSlot[] inputs = new PhucLoi.RewardSlot[0];
		public PhucLoi.RewardSlot output;
		public int scrollX;
	}

	public sealed class WarTierRow
	{
		public int groupIdx;  // 0 = WIN, 1 = LOSE
		public int bucketIdx; // 0..4
		public string tierLabel = string.Empty;
		public sbyte btnState; // 0 = Khoá, 1 = Có thể Nhận, 2 = Đã nhận
		public PhucLoi.RewardSlot[] slots = new PhucLoi.RewardSlot[0];
		public int scrollX;
	}

	public sealed class RaceTierRow
	{
		public string tierLabel = string.Empty;
		public sbyte btnState; // 0 = Xám/Khoá, 1 = Có thể Nhận, 2 = Đã nhận
		public PhucLoi.RewardSlot[] slots = new PhucLoi.RewardSlot[0];
		public int scrollX;
	}

	public sealed class RaceBoardState
	{
		public int seasonId = 1;
		public sbyte status = 0; // 0=Đang đua, 1=Đã chốt & Mở nhận, 2=Đã đóng
		public string bannerText = string.Empty;
		public int myRank = 0;
		public sbyte myClassId = 0;
		public bool myClaimed = false;
		public RaceTierRow[] rows = new RaceTierRow[0];
	}
    private static HoatDong _listener => _S._listener;

	private const int ACT_CMD_BUY_EVENT_SHOP = 9901;
	private const int ACT_INPUT_OFFER_QTY = 9902;
	private const int ACT_CONFIRM_BUY_EVENT_SHOP = 9910;
	private const int ACT_CONFIRM_SHOP_DOI = 9911;

	private static readonly string[] TAB_TITLES = new string[6]
	{
		"Sự Kiện",
		"Shop Sự Kiện",
		"Shop Đổi",
		"Chiến Trường",
		"Top Level",
		"Top Dame"
	};
    private static ref Command _cmdBuy => ref _S._cmdBuy;
    private static ref int _selectedTab => ref _S._selectedTab;
    private static ref bool _isLoading => ref _S._isLoading;
    private static ref string _eventDocTitle => ref _S._eventDocTitle;
    private static ref sbyte[] _rawDocLevels => ref _S._rawDocLevels;
    private static ref string[] _rawDocTexts => ref _S._rawDocTexts;
    private static ref WrappedDocLine[] _wrappedDocLines => ref _S._wrappedDocLines;
    private static ref int _docTotalHeight => ref _S._docTotalHeight;
    private static ref int _lastWrappedWidth => ref _S._lastWrappedWidth;
    private static ref string _eventShopTitle => ref _S._eventShopTitle;
    private static ref int _eventShopPoint => ref _S._eventShopPoint;
    private static ref EventShopOfferCard[] _offers => ref _S._offers;
    private static ref int _selectedOfferIdx => ref _S._selectedOfferIdx;
    private static ref int _editingQtyOfferIdx => ref _S._editingQtyOfferIdx;
    private static ref ShopDoiRecipeRow[] _recipes => ref _S._recipes;
    private static ref sbyte _warActiveGroup => ref _S._warActiveGroup;
    private static ref sbyte _warActiveBucket => ref _S._warActiveBucket;
    private static ref bool _warClaimed => ref _S._warClaimed;
    private static ref int _warPlayerPoint => ref _S._warPlayerPoint;
    private static ref WarTierRow[] _warRows => ref _S._warRows;
    private static ref RaceBoardState _topLevelBoard => ref _S._topLevelBoard;
    private static ref RaceBoardState _topDameBoard => ref _S._topDameBoard;
    private static int[] _tabScrollY => _S._tabScrollY;
    private static float[] _tabPosY => _S._tabPosY;
    private static ref float _scrollVelY => ref _S._scrollVelY;
    private static ref float _scrollEmaVelY => ref _S._scrollEmaVelY;
    private static ref float _scrollPreTouchVelY => ref _S._scrollPreTouchVelY;
    private static ref int _scrollStillFramesY => ref _S._scrollStillFramesY;
    private static ref bool _scrollWasRunningOnDown => ref _S._scrollWasRunningOnDown;
    private static ref float _stripPosX => ref _S._stripPosX;
    private static ref float _stripVelX => ref _S._stripVelX;
    private static ref float _stripEmaVelX => ref _S._stripEmaVelX;
    private static ref int _stripStillFramesX => ref _S._stripStillFramesX;
    private static ref int _inertiaStripRow => ref _S._inertiaStripRow;
    private static ref int _inertiaStripMaxX => ref _S._inertiaStripMaxX;
    private static ref bool _touchActive => ref _S._touchActive;
    private static ref int _downX => ref _S._downX;
    private static ref int _downY => ref _S._downY;
    private static ref int _lastX => ref _S._lastX;
    private static ref int _lastY => ref _S._lastY;
    private static ref int _dragAxis => ref _S._dragAxis;
    private static ref int _dragStripRow => ref _S._dragStripRow;
    private static ref int _dragStripMaxX => ref _S._dragStripMaxX;
    private static ref bool _downInVertArea => ref _S._downInVertArea;

	// Kích thước chuẩn OCD cho từng tab trong vùng phải (259 x 195 px)
	private const int OFFER_CARD_H = 79;
	private const int OFFER_ROW_GAP = 4;
	private const int OFFER_ROW_STRIDE = OFFER_CARD_H + OFFER_ROW_GAP;

	private const int RECIPE_ROW_H = 56;
	private const int RECIPE_ROW_GAP = 4;
	private const int RECIPE_ROW_STRIDE = RECIPE_ROW_H + RECIPE_ROW_GAP;
	private const int MINI_SLOT = 26;
	private const int MINI_GAP = 3;

	private const int WAR_HEADER_H = 22;
	private const int WAR_ROW_H = 54;
	private const int WAR_ROW_GAP = 4;
	private const int WAR_SLOT = 26;
	private const int WAR_SLOT_GAP = 4;
	private const int RACE_BANNER_H = 28;

	public static void resetState()
	{
		if (_cmdBuy == null)
		{
			_cmdBuy = new Command("Mua", _listener, ACT_CMD_BUY_EVENT_SHOP, null);
		}
		_selectedTab = 0;
		_isLoading = true;
		for (int i = 0; i < _tabScrollY.Length; i++)
		{
			_tabScrollY[i] = 0;
			_tabPosY[i] = 0f;
		}
		_scrollVelY = 0f;
		_scrollEmaVelY = 0f;
		_stripVelX = 0f;
		_inertiaStripRow = -1;
		_touchActive = false;
		_dragAxis = 0;
		_lastWrappedWidth = -1;
		CloseItemInfo();
		syncCommandBar();
		Service.gI().requestHoatDongAll();
	}

	public static void clear()
	{
		_touchActive = false;
		_dragAxis = 0;
		_scrollVelY = 0f;
		_scrollEmaVelY = 0f;
		_stripVelX = 0f;
		_inertiaStripRow = -1;
		if (GameScr.gI() != null && GameScr.gI().left == _cmdBuy)
		{
			GameScr.gI().left = null;
		}
	}

	public static void syncCommandBar()
	{
		GameScr gs = GameScr.gI();
		if (gs == null || !GameScr.isPaintHoatDong)
		{
			return;
		}
		if (_cmdBuy == null)
		{
			_cmdBuy = new Command("Mua", _listener, ACT_CMD_BUY_EVENT_SHOP, null);
		}
		gs.right = gs.cmdCloseAll;
		gs.center = null;
		if (_selectedTab == 1)
		{
			gs.left = _cmdBuy;
		}
		else if (gs.left == _cmdBuy)
		{
			gs.left = null;
		}
	}

	// =========================================================================
	// NHẬN GÓI TIN TỪ SERVER (CMD -124: FEATURE = 2)
	// =========================================================================
	public static void onMessage(Message msg)
	{
		try
		{
			sbyte sub = msg.reader().readByte();
			if (sub == 1)
			{
				ReadFullData(msg);
			}
			else if (sub == 2)
			{
				GameCanvas.endDlg();
				bool ok = msg.reader().readBoolean();
				string text = msg.reader().readUTF();
				if (!string.IsNullOrEmpty(text))
				{
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.startOKDlg(text);
				}
				else if (ok)
				{
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
		catch (Exception ex)
		{
			Out.println("HoatDong.onMessage: " + ex.Message);
		}
	}

	private static void ReadFullData(Message msg)
	{
		myReader r = msg.reader();

		// 1. Sự Kiện
		_eventDocTitle = r.readUTF();
		int docCount = r.readShort();
		if (docCount < 0) docCount = 0;
		_rawDocLevels = new sbyte[docCount];
		_rawDocTexts = new string[docCount];
		for (int i = 0; i < docCount; i++)
		{
			_rawDocLevels[i] = r.readByte();
			_rawDocTexts[i] = r.readUTF();
		}
		_lastWrappedWidth = -1;

		// 2. Shop Sự Kiện
		_eventShopTitle = r.readUTF();
		_eventShopPoint = r.readInt();
		int offerCount = r.readUnsignedByte();
		EventShopOfferCard[] oldOffers = _offers;
		_offers = new EventShopOfferCard[offerCount];
		for (int i = 0; i < offerCount; i++)
		{
			EventShopOfferCard c = new EventShopOfferCard();
			c.index = i;
			c.title = r.readUTF();
			c.pointPrice = r.readInt();
			c.previewItem = PhucLoi.ReadPreviewItem(r);
			c.iconSlot = new PhucLoi.RewardSlot
			{
				kind = PhucLoi.SLOT_ITEM,
				item = c.previewItem,
				amount = (c.previewItem != null) ? c.previewItem.quantity : 1,
				iconId = (c.previewItem != null && c.previewItem.template != null) ? c.previewItem.template.iconID : 0,
				badge = (c.previewItem != null && c.previewItem.quantity > 1) ? PhucLoi.FormatSlotCount(c.previewItem.quantity) : string.Empty
			};
			if (oldOffers != null && i < oldOffers.Length && oldOffers[i] != null && oldOffers[i].inputQty >= 1)
			{
				c.inputQty = oldOffers[i].inputQty;
			}
			_offers[i] = c;
		}
		if (_selectedOfferIdx >= _offers.Length)
		{
			_selectedOfferIdx = (_offers.Length > 0) ? 0 : -1;
		}
		else if (_selectedOfferIdx < 0 && _offers.Length > 0)
		{
			_selectedOfferIdx = 0;
		}

		// 3. Shop Đổi
		int recipeCount = r.readUnsignedByte();
		ShopDoiRecipeRow[] oldRecipes = _recipes;
		_recipes = new ShopDoiRecipeRow[recipeCount];
		for (int i = 0; i < recipeCount; i++)
		{
			ShopDoiRecipeRow row = new ShopDoiRecipeRow();
			row.index = i;
			row.title = r.readUTF();
			row.ratePct = r.readInt();
			row.inputs = PhucLoi.ReadRewardSlots(r);
			row.output = PhucLoi.ReadSingleSlot(r);
			if (oldRecipes != null && i < oldRecipes.Length && oldRecipes[i] != null)
			{
				row.scrollX = oldRecipes[i].scrollX;
			}
			_recipes[i] = row;
		}

		// 4. Chiến Trường (2 nhóm x 5 mốc = 10 dòng)
		_warActiveGroup = r.readByte();
		_warActiveBucket = r.readByte();
		_warClaimed = r.readBoolean();
		_warPlayerPoint = r.readInt();

		WarTierRow[] oldWar = _warRows;
		_warRows = new WarTierRow[10];
		int idx = 0;
		for (int g = 0; g < 2; g++)
		{
			for (int b = 0; b < 5; b++)
			{
				WarTierRow wr = new WarTierRow();
				wr.groupIdx = g;
				wr.bucketIdx = b;
				wr.tierLabel = r.readUTF();
				wr.btnState = r.readByte();
				wr.slots = PhucLoi.ReadRewardSlots(r);
				if (oldWar != null && idx < oldWar.Length && oldWar[idx] != null)
				{
					wr.scrollX = oldWar[idx].scrollX;
				}
				_warRows[idx++] = wr;
			}
		}

		// 5 & 6. Đua Top Level & Đua Top Dame (tương thích ngược bằng available())
		if (r.available() > 0)
		{
			_topLevelBoard = ReadRaceBoard(r, _topLevelBoard);
		}
		if (r.available() > 0)
		{
			_topDameBoard = ReadRaceBoard(r, _topDameBoard);
		}

		_isLoading = false;
		syncCommandBar();
	}

	private static RaceBoardState ReadRaceBoard(myReader r, RaceBoardState prev)
	{
		RaceBoardState b = new RaceBoardState();
		b.seasonId = r.readInt();
		b.status = r.readByte();
		b.bannerText = r.readUTF();
		b.myRank = r.readInt();
		b.myClassId = r.readByte();
		b.myClaimed = r.readBoolean();
		int count = r.readUnsignedByte();
		b.rows = new RaceTierRow[count];
		for (int i = 0; i < count; i++)
		{
			RaceTierRow row = new RaceTierRow();
			row.tierLabel = r.readUTF();
			row.btnState = r.readByte();
			row.slots = PhucLoi.ReadRewardSlots(r);
			if (prev != null && prev.rows != null && i < prev.rows.Length && prev.rows[i] != null)
			{
				row.scrollX = prev.rows[i].scrollX;
			}
			b.rows[i] = row;
		}
		return b;
	}

	// =========================================================================
	// BỐ CỤC KHUNG CHUẨN 2 CỘT SIZE L (355 x 215 px)
	// =========================================================================
	private static void GetLayout(out int px, out int py, out int pw, out int ph,
	                              out int lx, out int ly, out int tabW, out int sepX,
	                              out int vx, out int vy, out int vw, out int vh)
	{
		px = GameScr.popupX;
		py = GameScr.popupY;
		pw = GameScr.popupW;
		ph = GameScr.popupH;
		if (GameCanvas.isPortraitUI())
		{
			lx = px + 6;
			ly = py + 14;
			tabW = System.Math.Max(60, (pw - 12 - 6) / 3);
			sepX = ly + 42;
			vx = px + 6;
			vy = sepX + 4;
			vw = System.Math.Max(140, pw - 12);
			vh = System.Math.Max(120, (py + ph - 6) - vy);
			return;
		}
		tabW = (pw < 290) ? 58 : 74;
		lx = px + 6;
		ly = py + 14;
		sepX = lx + tabW + 5;
		vx = sepX + 5;
		vy = py + 14;
		vw = System.Math.Max(140, pw - (vx - px) - 6);
		vh = System.Math.Max(120, ph - 20);
	}

	private static void EnsureDocWrapped(int wrapWidth)
	{
		if (_lastWrappedWidth == wrapWidth && _wrappedDocLines != null)
		{
			return;
		}
		_lastWrappedWidth = wrapWidth;
		List<WrappedDocLine> list = new List<WrappedDocLine>();
		int curY = 4;

		for (int i = 0; i < _rawDocTexts.Length; i++)
		{
			sbyte lv = _rawDocLevels[i];
			string raw = _rawDocTexts[i] ?? string.Empty;
			if (lv == 4 || string.IsNullOrEmpty(raw.Trim()))
			{
				curY += 6;
				continue;
			}

			int indent = (lv == 3) ? 8 : ((lv == 2) ? 3 : 0);
			int maxW = System.Math.Max(60, wrapWidth - indent - 4);
			mFont f = GetDocFont(lv);
			string[] parts = f.splitFontArray(raw, maxW);
			int lineH = (lv == 0) ? 14 : 12;

			for (int p = 0; p < parts.Length; p++)
			{
				WrappedDocLine wl = new WrappedDocLine();
				wl.level = lv;
				wl.text = parts[p];
				wl.yOffset = curY;
				wl.height = lineH;
				list.Add(wl);
				curY += lineH;
			}
			curY += 2;
		}
		_wrappedDocLines = list.ToArray();
		_docTotalHeight = curY + 4;
	}

	private static mFont GetDocFont(sbyte level)
	{
		switch (level)
		{
			case 0: return mFont.tahoma_7b_yellow;
			case 1: return mFont.tahoma_7b_green;
			case 2: return mFont.tahoma_7_white;
			default: return mFont.tahoma_7_grey;
		}
	}

	// =========================================================================
	// XỬ LÝ CẢM ỨNG (VUỐT NGANG NGUYÊN LIỆU/QUÀ, VUỐT DỌC, CHẠM CHUẨN XÁC)
	// =========================================================================
	public static void updateKey()
	{
		if (!GameScr.isPaintHoatDong)
		{
			return;
		}
		syncCommandBar();

		if (GameScr.isPaintItemInfo)
		{
			HandleItemInfoInput();
			return;
		}
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			_touchActive = false;
			return;
		}

		int px, py, pw, ph, lx, ly, tabW, sepX, vx, vy, vw, vh;
		GetLayout(out px, out py, out pw, out ph, out lx, out ly, out tabW, out sepX, out vx, out vy, out vw, out vh);

		if (_isLoading)
		{
			return;
		}

		if (_selectedTab == 0)
		{
			EnsureDocWrapped(vw - 12);
		}

		int scrollAreaX, scrollAreaY, scrollAreaW, scrollAreaH, maxScrollY;
		GetTabScrollBounds(vx, vy, vw, vh, out scrollAreaX, out scrollAreaY, out scrollAreaW, out scrollAreaH, out maxScrollY);

		float curPosY = _tabPosY[_selectedTab];
		if (!_touchActive && curPosY > maxScrollY + 40f)
		{
			curPosY = maxScrollY;
			_scrollVelY = 0f;
		}

		if (!_touchActive)
		{
			if (UnityEngine.Mathf.Abs(_scrollVelY) >= 0.25f)
			{
				curPosY += _scrollVelY;
				_scrollVelY *= 0.92f;
				if (curPosY < 0f || curPosY > maxScrollY)
				{
					float maxOver = (maxScrollY > 0) ? 36f : 14f;
					curPosY = UnityEngine.Mathf.Clamp(curPosY, -maxOver, maxScrollY + maxOver);
					_scrollVelY *= 0.45f;
					if (UnityEngine.Mathf.Abs(_scrollVelY) < 0.75f) _scrollVelY = 0f;
				}
				if (UnityEngine.Mathf.Abs(_scrollVelY) < 0.25f) _scrollVelY = 0f;
			}
			else
			{
				_scrollVelY = 0f;
			}

			if (curPosY < 0f)
			{
				curPosY += (0f - curPosY) * 0.22f;
				if (UnityEngine.Mathf.Abs(curPosY) < 0.5f && UnityEngine.Mathf.Abs(_scrollVelY) < 0.5f)
				{
					curPosY = 0f;
					_scrollVelY = 0f;
				}
			}
			else if (curPosY > maxScrollY)
			{
				curPosY += (maxScrollY - curPosY) * 0.22f;
				if (UnityEngine.Mathf.Abs(maxScrollY - curPosY) < 0.5f && UnityEngine.Mathf.Abs(_scrollVelY) < 0.5f)
				{
					curPosY = maxScrollY;
					_scrollVelY = 0f;
				}
			}
			_tabPosY[_selectedTab] = curPosY;
			_tabScrollY[_selectedTab] = UnityEngine.Mathf.RoundToInt(curPosY);

			if (_inertiaStripRow >= 0 && UnityEngine.Mathf.Abs(_stripVelX) >= 0.25f)
			{
				_stripPosX = UnityEngine.Mathf.Clamp(_stripPosX + _stripVelX, 0f, _inertiaStripMaxX);
				SetHorizStripScroll(_inertiaStripRow, UnityEngine.Mathf.RoundToInt(_stripPosX));
				_stripVelX *= 0.92f;
				if (_stripPosX <= 0f || _stripPosX >= _inertiaStripMaxX || UnityEngine.Mathf.Abs(_stripVelX) < 0.25f)
				{
					_stripVelX = 0f;
				}
			}
		}

		if (GameCanvas.isPointerDown)
		{
			if (!_touchActive)
			{
				_touchActive = true;
				_downX = _lastX = GameCanvas.px;
				_downY = _lastY = GameCanvas.py;
				_dragAxis = 0;
				_scrollWasRunningOnDown = UnityEngine.Mathf.Abs(_scrollVelY) > 2.5f;
				_scrollPreTouchVelY = _scrollVelY;
				_scrollVelY = 0f;
				_scrollEmaVelY = 0f;
				_scrollStillFramesY = 0;
				_stripVelX = 0f;
				_stripEmaVelX = 0f;
				_stripStillFramesX = 0;
				_downInVertArea = PhucLoi.IsPointIn(scrollAreaX, scrollAreaY, scrollAreaW, scrollAreaH, _downX, _downY);
				DetectHoveredHorizStrip(vx, vy, vw, vh, _downX, _downY, out _dragStripRow, out _dragStripMaxX);
				if (_dragStripRow >= 0)
				{
					_stripPosX = GetHorizStripScroll(_dragStripRow);
				}
			}
			else
			{
				int dxTotal = System.Math.Abs(GameCanvas.px - _downX);
				int dyTotal = System.Math.Abs(GameCanvas.py - _downY);
				int stepX = GameCanvas.px - _lastX;
				int stepY = GameCanvas.py - _lastY;

				if (_dragAxis == 0 && (dxTotal > 6 || dyTotal > 6))
				{
					if (_dragStripRow >= 0 && _dragStripMaxX > 0 && dxTotal >= dyTotal)
					{
						_dragAxis = 1;
					}
					else if (_downInVertArea && maxScrollY > 0)
					{
						_dragAxis = 2;
					}
					else
					{
						_dragAxis = 3;
					}
				}

				if (_dragAxis == 1 && _dragStripRow >= 0)
				{
					float dX = -stepX;
					if (stepX != 0)
					{
						_stripEmaVelX = (UnityEngine.Mathf.Abs(_stripEmaVelX) < 0.05f) ? dX : (_stripEmaVelX * 0.42f + dX * 0.58f);
						_stripStillFramesX = 0;
						_stripPosX = UnityEngine.Mathf.Clamp(_stripPosX + dX, 0f, _dragStripMaxX);
						SetHorizStripScroll(_dragStripRow, UnityEngine.Mathf.RoundToInt(_stripPosX));
					}
					else
					{
						_stripStillFramesX++;
						_stripEmaVelX *= 0.65f;
					}
				}
				else if (_dragAxis == 2)
				{
					float dY = -stepY;
					if (stepY != 0)
					{
						_scrollEmaVelY = (UnityEngine.Mathf.Abs(_scrollEmaVelY) < 0.05f) ? dY : (_scrollEmaVelY * 0.42f + dY * 0.58f);
						_scrollStillFramesY = 0;
						float pY = _tabPosY[_selectedTab];
						float maxOver = (maxScrollY > 0) ? 36f : 14f;
						if ((pY < 0f && dY < 0f) || (pY > maxScrollY && dY > 0f))
						{
							pY += dY * 0.35f;
						}
						else
						{
							float raw = pY + dY;
							if (raw < 0f && pY >= 0f) pY = raw * 0.35f;
							else if (raw > maxScrollY && pY <= maxScrollY) pY = maxScrollY + (raw - maxScrollY) * 0.35f;
							else pY = raw;
						}
						pY = UnityEngine.Mathf.Clamp(pY, -maxOver, maxScrollY + maxOver);
						_tabPosY[_selectedTab] = pY;
						_tabScrollY[_selectedTab] = UnityEngine.Mathf.RoundToInt(pY);
					}
					else
					{
						_scrollStillFramesY++;
						_scrollEmaVelY *= 0.65f;
					}
				}

				_lastX = GameCanvas.px;
				_lastY = GameCanvas.py;
			}
		}

		if (GameCanvas.isPointerJustRelease && _touchActive)
		{
			_touchActive = false;
			int totalDx = System.Math.Abs(GameCanvas.px - _downX);
			int totalDy = System.Math.Abs(GameCanvas.py - _downY);
			bool isCleanTap = (_dragAxis == 0 && totalDx <= 10 && totalDy <= 10 && !_scrollWasRunningOnDown);
			int endedAxis = _dragAxis;
			_dragAxis = 0;

			if (isCleanTap)
			{
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				HandleCleanTap(GameCanvas.px, GameCanvas.py, lx, ly, tabW, vx, vy, vw, vh);
			}
			else if (endedAxis == 2 && _scrollStillFramesY <= 4 && _tabPosY[_selectedTab] >= 0f && _tabPosY[_selectedTab] <= maxScrollY)
			{
				float v = _scrollEmaVelY * 1.15f;
				if (_scrollWasRunningOnDown && v * _scrollPreTouchVelY > 0f && UnityEngine.Mathf.Abs(v) > 2.5f)
				{
					v += _scrollPreTouchVelY * 0.35f;
				}
				_scrollVelY = UnityEngine.Mathf.Clamp(v, -40f, 40f);
			}
			else if (endedAxis == 1 && _dragStripRow >= 0 && _stripStillFramesX <= 4)
			{
				_inertiaStripRow = _dragStripRow;
				_inertiaStripMaxX = _dragStripMaxX;
				_stripVelX = UnityEngine.Mathf.Clamp(_stripEmaVelX * 1.1f, -32f, 32f);
			}
		}
	}

	private static void HandleCleanTap(int tx, int ty, int lx, int ly, int tabW, int vx, int vy, int vw, int vh)
	{
		// 1. 6 mục điều hướng (lưới 2x3 phía trên ở màn dọc, cột trái ở màn ngang)
		bool port = GameCanvas.isPortraitUI();
		int tabH = port ? 19 : 25;
		int tabStep = port ? 21 : 28;
		for (int i = 0; i < TAB_TITLES.Length; i++)
		{
			int btnX = port ? (lx + (i % 3) * (tabW + 3)) : lx;
			int btnY = port ? (ly + (i / 3) * tabStep) : (ly + i * tabStep);
			if (PhucLoi.IsPointIn(btnX, btnY, tabW, tabH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (_selectedTab != i)
				{
					_selectedTab = i;
					_scrollVelY = 0f;
					_scrollEmaVelY = 0f;
					_stripVelX = 0f;
					_inertiaStripRow = -1;
					CloseItemInfo();
					syncCommandBar();
				}
				return;
			}
		}

		// 2. Cột phải theo từng mục
		switch (_selectedTab)
		{
			case 1:
				HandleTapEventShop(tx, ty, vx, vy, vw, vh);
				break;
			case 2:
				HandleTapShopDoi(tx, ty, vx, vy, vw, vh);
				break;
			case 3:
				HandleTapWar(tx, ty, vx, vy, vw, vh);
				break;
			case 4:
				HandleTapRace(tx, ty, vx, vy, vw, vh, _topLevelBoard, 4, true);
				break;
			case 5:
				HandleTapRace(tx, ty, vx, vy, vw, vh, _topDameBoard, 5, false);
				break;
		}
	}

	private static void HandleTapEventShop(int tx, int ty, int vx, int vy, int vw, int vh)
	{
		int frameX = vx;
		int frameY = vy + 23;
		int frameW = vw;
		int frameH = vh - 23;
		int innerX = frameX + 3;
		int innerY = frameY + 3;
		int innerW = frameW - 6;
		int innerH = frameH - 6;

		if (!PhucLoi.IsPointIn(innerX, innerY, innerW, innerH, tx, ty) || _offers == null || _offers.Length == 0)
		{
			return;
		}

		int colGap = 5;
		int cardW = (innerW - colGap) / 2;
		int scrollY = _tabScrollY[1];

		for (int i = 0; i < _offers.Length; i++)
		{
			int col = i % 2;
			int row = i / 2;
			int cx = innerX + col * (cardW + colGap);
			int cy = innerY + row * OFFER_ROW_STRIDE - scrollY;
			if (cy + OFFER_CARD_H < innerY || cy > innerY + innerH) continue;
			if (!PhucLoi.IsPointIn(cx, cy, cardW, OFFER_CARD_H, tx, ty)) continue;

			EventShopOfferCard card = _offers[i];

			// 1. Vùng Icon vật phẩm -> Hiện popup thông tin chi tiết chỉ số
			int iconX = cx + 4;
			int iconY = cy + 5;
			int iconSize = 28;
			if (PhucLoi.IsPointIn(iconX, iconY, iconSize, iconSize, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				PhucLoi.ShowSlotDetail(card.iconSlot, iconX, iconY, iconSize);
				return;
			}

			// 2. Vùng Ô nhập số lượng -> Chọn thẻ & mở hộp nhập số lượng
			int qtyBoxX = cx + 4;
			int qtyBoxY = cy + 54;
			int qtyBoxW = cardW - 8;
			int qtyBoxH = 20;
			if (PhucLoi.IsPointIn(qtyBoxX, qtyBoxY, qtyBoxW, qtyBoxH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				_selectedOfferIdx = i;
				_editingQtyOfferIdx = i;
				OpenInput("Nhập số lượng muốn đổi (1..10.000)", card.inputQty.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_OFFER_QTY);
				return;
			}

			// 3. Vùng khác của thẻ -> Chọn thẻ làm mục tiêu đang mua
			Sound.play(Sound.MBClick, 0.5f);
			_selectedOfferIdx = i;
			return;
		}
	}

	private static void HandleTapShopDoi(int tx, int ty, int vx, int vy, int vw, int vh)
	{
		int innerX = vx + 4;
		int innerY = vy + 4;
		int innerW = vw - 8;
		int innerH = vh - 8;
		if (!PhucLoi.IsPointIn(innerX, innerY, innerW, innerH, tx, ty) || _recipes == null)
		{
			return;
		}

		int scrollY = _tabScrollY[2];
		int idx = (ty - innerY + scrollY) / RECIPE_ROW_STRIDE;
		if (idx < 0 || idx >= _recipes.Length) return;
		int ry = innerY + idx * RECIPE_ROW_STRIDE - scrollY;
		if (ty > ry + RECIPE_ROW_H) return;

		ShopDoiRecipeRow row = _recipes[idx];
		int btnW = 42, btnH = 24;
		int btnX = innerX + innerW - 5 - btnW;
		int btnY = ry + 24;
		int outX = btnX - 5 - MINI_SLOT;
		int outY = ry + 23;
		int arrowW = 14;
		int inStripX = innerX + 5;
		int inStripY = ry + 20;
		int inStripW = outX - arrowW - inStripX - 2;
		int inStripH = 32;

		// 1. Nút Đổi -> Xác nhận "Bạn chắc chứ!!!"
		if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_SHOP_DOI, row.index);
			return;
		}

		// 2. Ô thành phẩm -> Xem chi tiết thành phẩm
		if (PhucLoi.IsPointIn(outX, outY, MINI_SLOT, MINI_SLOT, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			PhucLoi.ShowSlotDetail(row.output, outX, outY, MINI_SLOT);
			return;
		}

		// 3. Khung nguyên liệu -> Xem chi tiết nguyên liệu / tiền tệ
		if (PhucLoi.IsPointIn(inStripX, inStripY, inStripW, inStripH, tx, ty))
		{
			PhucLoi.HandleTapSlotInStrip(row.inputs, idx, row.scrollX, inStripX, inStripY, inStripW, inStripH, MINI_SLOT, MINI_GAP, tx, ty);
		}
	}

	private static void HandleTapWar(int tx, int ty, int vx, int vy, int vw, int vh)
	{
		if (!PhucLoi.IsPointIn(vx, vy, vw, vh, tx, ty) || _warRows == null || _warRows.Length < 10)
		{
			return;
		}
		int scrollY = _tabScrollY[3];

		for (int i = 0; i < _warRows.Length; i++)
		{
			int ry = vy + CalcWarRowOffsetY(i) - scrollY;
			if (ry + WAR_ROW_H < vy || ry > vy + vh) continue;
			if (!PhucLoi.IsPointIn(vx, ry, vw, WAR_ROW_H, tx, ty)) continue;

			WarTierRow wr = _warRows[i];
			int btnW = 52, btnH = 24;
			int btnX = vx + vw - 6 - btnW;
			int btnY = ry + 22;
			int stripX = vx + 6;
			int stripY = ry + 18;
			int stripW = btnX - stripX - 6;
			int stripH = 32;

			if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (wr.btnState == 1)
				{
					Service.gI().sendHoatDongClaimWarReward(wr.groupIdx, wr.bucketIdx);
				}
				return;
			}

			if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
			{
				PhucLoi.HandleTapSlotInStrip(wr.slots, i, wr.scrollX, stripX, stripY, stripW, stripH, WAR_SLOT, WAR_SLOT_GAP, tx, ty);
				return;
			}
		}
	}

	private static void HandleTapRace(int tx, int ty, int vx, int vy, int vw, int vh, RaceBoardState board, int tabIdx, bool isTopLevel)
	{
		if (board == null || board.rows == null || board.rows.Length == 0)
		{
			return;
		}
		int listY = vy + RACE_BANNER_H + 4;
		int listH = vh - RACE_BANNER_H - 4;
		if (!PhucLoi.IsPointIn(vx, listY, vw, listH, tx, ty))
		{
			return;
		}
		int scrollY = _tabScrollY[tabIdx];
		for (int i = 0; i < board.rows.Length; i++)
		{
			int ry = listY + i * (WAR_ROW_H + WAR_ROW_GAP) - scrollY;
			if (ry + WAR_ROW_H < listY || ry > listY + listH) continue;
			if (!PhucLoi.IsPointIn(vx, ry, vw, WAR_ROW_H, tx, ty)) continue;

			RaceTierRow row = board.rows[i];
			int btnW = 52, btnH = 24;
			int btnX = vx + vw - 6 - btnW;
			int btnY = ry + 22;
			int stripX = vx + 6;
			int stripY = ry + 18;
			int stripW = btnX - stripX - 6;
			int stripH = 32;

			if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (row.btnState == 1)
				{
					if (isTopLevel)
					{
						Service.gI().sendHoatDongClaimTopLevel();
					}
					else
					{
						Service.gI().sendHoatDongClaimTopDame();
					}
				}
				return;
			}

			if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
			{
				PhucLoi.HandleTapSlotInStrip(row.slots, i, row.scrollX, stripX, stripY, stripW, stripH, WAR_SLOT, WAR_SLOT_GAP, tx, ty);
				return;
			}
		}
	}

	private static void HandleItemInfoInput()
	{
		if (GameCanvas.isTouch)
		{
			GameScr.scrInfo.updateKey();
		}
		bool tapOutside = GameCanvas.isTouch
			&& GameCanvas.isPointerJustRelease
			&& GameCanvas.isPointerClick
			&& !GameCanvas.isPointerHoldIn(GameScr.inforX, GameScr.inforY, GameScr.inforW, GameScr.inforH);
		if (tapOutside)
		{
			CloseItemInfo();
			GameCanvas.isPointerClick = false;
			GameCanvas.isPointerJustRelease = false;
		}
	}

	private static void CloseItemInfo()
	{
		GameScr.isPaintItemInfo = false;
		if (GameScr.scrInfo != null)
		{
			GameScr.scrInfo.clear();
		}
	}

	// =========================================================================
	// VẼ GIAO DIỆN CHUẨN OCD SIZE L (355 x 215 px)
	// =========================================================================
	public static void paint(mGraphics g)
	{
		if (!GameScr.isPaintHoatDong)
		{
			return;
		}

		int px, py, pw, ph, lx, ly, tabW, sepX, vx, vy, vw, vh;
		GetLayout(out px, out py, out pw, out ph, out lx, out ly, out tabW, out sepX, out vx, out vy, out vw, out vh);

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		GameScr.paintTitle2(g, "HOẠT ĐỘNG", px + pw / 2, py);

		if (GameCanvas.isPortraitUI())
		{
			int tabH = 19;
			int tabStep = 21;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int bx = lx + (i % 3) * (tabW + 3);
				int by = ly + (i / 3) * tabStep;
				PhucLoi.PaintOcdTabBtn(g, TAB_TITLES[i], bx, by, tabW, tabH, _selectedTab == i);
			}
			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(px + 6, sepX, pw - 12, 1);
		}
		else
		{
			// Vách ngăn 2 cột chuẩn OCD 4-subpixel
			int[] sepColors = new int[4] { 4475471, 9672086, 11448241, 4940146 };
			for (int i = 0; i < sepColors.Length; i++)
			{
				g.setColor(sepColors[i]);
				g.fillRect1px(sepX, py + 2, 1, ph - 4, i);
			}

			// Cột trái: 6 mục điều hướng
			int tabH = 25;
			int tabStep = 28;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int ty = ly + i * tabStep;
				PhucLoi.PaintOcdTabBtn(g, TAB_TITLES[i], lx, ty, tabW, tabH, _selectedTab == i);
			}
		}

		if (_isLoading)
		{
			GameCanvas.paintShukiren(vx + vw / 2, vy + vh / 2, g, false);
			return;
		}

		switch (_selectedTab)
		{
			case 0:
				PaintTabSuKien(g, vx, vy, vw, vh);
				break;
			case 1:
				PaintTabShopSuKien(g, vx, vy, vw, vh);
				break;
			case 2:
				PaintTabShopDoi(g, vx, vy, vw, vh);
				break;
			case 3:
				PaintTabChienTruong(g, vx, vy, vw, vh);
				break;
			case 4:
				PaintTabRace(g, vx, vy, vw, vh, _topLevelBoard, 4);
				break;
			case 5:
				PaintTabRace(g, vx, vy, vw, vh, _topDameBoard, 5);
				break;
		}
		GameScr.resetTranslate(g);
	}

	// ─── 1. Mục Sự Kiện ──────────────────────────────────────────────────────
	private static void PaintTabSuKien(mGraphics g, int vx, int vy, int vw, int vh)
	{
		EnsureDocWrapped(vw - 12);

		g.fillRoundRectAlpha(vx, vy, vw, vh, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(vx, vy, vw, vh, 6, 6);

		int clipX = vx + 4;
		int clipY = vy + 3;
		int clipW = vw - 8;
		int clipH = vh - 6;
		g.setClip(clipX, clipY, clipW, clipH);

		int scrollY = _tabScrollY[0];
		for (int i = 0; i < _wrappedDocLines.Length; i++)
		{
			WrappedDocLine wl = _wrappedDocLines[i];
			int drawY = clipY + wl.yOffset - scrollY;
			if (drawY + wl.height < clipY) continue;
			if (drawY > clipY + clipH) break;

			int indent = (wl.level == 3) ? 8 : ((wl.level == 2) ? 3 : 0);
			mFont f = GetDocFont(wl.level);
			f.drawString(g, wl.text, clipX + 2 + indent, drawY, mFont.LEFT);
		}
		GameScr.resetTranslate(g);
	}

	// ─── 2. Mục Shop Sự Kiện ─────────────────────────────────────────────────
	private static void PaintTabShopSuKien(mGraphics g, int vx, int vy, int vw, int vh)
	{
		// Hàng 1: Khung 1 (Căn giữa nêu [TÊN SỰ KIỆN]) + Khung 2 (Căn phải ghi Điểm: xxxx)
		int topH = 20;
		int pointW = 108;
		int nameW = vw - pointW - 4;

		g.fillRoundRectAlpha(vx, vy, nameW, topH, 6, Paint.OBSIDIAN_HEADER_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, vx + 2, vy + 2, nameW - 4, topH - 4, 0.17f, 307);
		g.setColor(0xD8AD52);
		g.drawRoundRect(vx, vy, nameW, topH, 6, 6);
		mFont.tahoma_7b_yellow.drawStringVCenter(
			g,
			PhucLoi.TrimText(_eventShopTitle, nameW - 8),
			vx + nameW / 2,
			vy,
			topH,
			mFont.CENTER);

		int pxBox = vx + nameW + 4;
		g.fillRoundRectAlpha(pxBox, vy, pointW, topH, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, pxBox + 2, vy + 2, pointW - 4, topH - 4, 0.16f, 313);
		g.setColor(0x5E789D);
		g.drawRoundRect(pxBox, vy, pointW, topH, 6, 6);
		string pointStr = "Điểm: " + NinjaUtil.numberToString(_eventShopPoint.ToString());
		mFont.tahoma_7b_green.drawStringVCenter(
			g,
			PhucLoi.TrimText(pointStr, pointW - 8),
			pxBox + pointW - 5,
			vy,
			topH,
			mFont.RIGHT);

		// Từ Hàng 2 đến kịch đáy bảng: 1 Khung lớn bao trọn lưới 2 cột x 2 hàng thẻ
		int frameX = vx;
		int frameY = vy + 23;
		int frameW = vw;
		int frameH = vh - 23;

		g.fillRoundRectAlpha(frameX, frameY, frameW, frameH, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(frameX, frameY, frameW, frameH, 6, 6);

		int innerX = frameX + 3;
		int innerY = frameY + 3;
		int innerW = frameW - 6;
		int innerH = frameH - 6;
		g.setClip(innerX, innerY, innerW, innerH);

		if (_offers == null || _offers.Length == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Shop Sự Kiện hiện chưa mở vật phẩm.", innerX + innerW / 2, innerY, innerH, mFont.CENTER);
			GameScr.resetTranslate(g);
			return;
		}

		int colGap = 5;
		int cardW = (innerW - colGap) / 2;
		int scrollY = _tabScrollY[1];

		for (int i = 0; i < _offers.Length; i++)
		{
			int col = i % 2;
			int row = i / 2;
			int cx = innerX + col * (cardW + colGap);
			int cy = innerY + row * OFFER_ROW_STRIDE - scrollY;
			if (cy + OFFER_CARD_H < innerY || cy > innerY + innerH) continue;

			EventShopOfferCard card = _offers[i];
			bool selected = (i == _selectedOfferIdx);

			g.fillRoundRectAlpha(cx, cy, cardW, OFFER_CARD_H, 6, selected ? 0x2F2312 : Paint.OBSIDIAN_HEADER_BG, 0.96f);
			Paint.PaintOrganicCardOverlay(g, cx + 2, cy + 2, cardW - 4, OFFER_CARD_H - 4, selected ? 0.18f : 0.13f, i * 29 + 5);
			g.setColor(selected ? 0xFFD464 : 0x465873);
			g.drawRoundRect(cx, cy, cardW, OFFER_CARD_H, 6, 6);
			if (selected)
			{
				g.setColor(0xC99838);
				g.drawRoundRect(cx + 1, cy + 1, cardW - 2, OFFER_CARD_H - 2, 5, 5);
			}

			// Icon vật phẩm góc trái trên
			int iconX = cx + 4;
			int iconY = cy + 5;
			PhucLoi.PaintSingleRewardSlot(g, card.iconSlot, iconX, iconY, 28, selected);

			// Tên vật phẩm (tối đa 2 dòng gọn gàng) + Giá bán (xxxx Điểm)
			int textX = cx + 35;
			int availW = cardW - 39;
			string[] nameLines = mFont.tahoma_7_white.splitFontArray(card.title ?? string.Empty, availW);
			if (nameLines.Length == 1)
			{
				mFont.tahoma_7b_white.drawString(g, nameLines[0], textX, cy + 7, mFont.LEFT);
			}
			else if (nameLines.Length >= 2)
			{
				mFont.tahoma_7_white.drawString(g, nameLines[0], textX, cy + 3, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, PhucLoi.TrimText(nameLines[1], availW), textX, cy + 14, mFont.LEFT);
			}

			string costLine = NinjaUtil.numberToString(card.pointPrice.ToString()) + " Điểm";
			mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(costLine, availW + 2), textX, cy + 31, mFont.LEFT);

			// Ô nhập số lượng chuẩn OCD ở đáy thẻ
			int qtyBoxX = cx + 4;
			int qtyBoxY = cy + 54;
			int qtyBoxW = cardW - 8;
			int qtyBoxH = 20;
			g.fillRoundRectAlpha(qtyBoxX, qtyBoxY, qtyBoxW, qtyBoxH, 5, Paint.OBSIDIAN_INPUT_BG, 0.96f);
			g.setColor(selected ? 0xD8AD52 : 0x566A86);
			g.drawRoundRect(qtyBoxX, qtyBoxY, qtyBoxW, qtyBoxH, 5, 5);

			mFont.tahoma_7_grey.drawStringVCenter(g, "SL:", qtyBoxX + 5, qtyBoxY, qtyBoxH, mFont.LEFT);
			mFont.tahoma_7b_white.drawStringVCenter(
				g,
				NinjaUtil.numberToString(card.inputQty.ToString()),
				qtyBoxX + qtyBoxW - 6,
				qtyBoxY,
				qtyBoxH,
				mFont.RIGHT);
		}
		GameScr.resetTranslate(g);
	}

	// ─── 3. Mục Shop Đổi (15 công thức Hùng Võ Sư) ───────────────────────────
	private static void PaintTabShopDoi(mGraphics g, int vx, int vy, int vw, int vh)
	{
		// 1 Khung full toàn bộ vùng bên phải
		g.fillRoundRectAlpha(vx, vy, vw, vh, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(vx, vy, vw, vh, 6, 6);

		int innerX = vx + 4;
		int innerY = vy + 4;
		int innerW = vw - 8;
		int innerH = vh - 8;
		g.setClip(innerX, innerY, innerW, innerH);

		if (_recipes != null)
		{
			int scrollY = _tabScrollY[2];
			for (int i = 0; i < _recipes.Length; i++)
			{
				int ry = innerY + i * RECIPE_ROW_STRIDE - scrollY;
				if (ry + RECIPE_ROW_H < innerY || ry > innerY + innerH) continue;

				ShopDoiRecipeRow row = _recipes[i];
				g.setClip(innerX, innerY, innerW, innerH);
				g.fillRoundRectAlpha(innerX, ry, innerW, RECIPE_ROW_H, 6, Paint.OBSIDIAN_CARD_BG, 0.96f);
			Paint.PaintOrganicCardOverlay(g, innerX + 2, ry + 2, innerW - 4, RECIPE_ROW_H - 4, 0.13f, i * 31 + 11);
				g.setColor(0x4A5E7A);
				g.drawRoundRect(innerX, ry, innerW, RECIPE_ROW_H, 6, 6);

				// Tiêu đề công thức + Tỷ lệ thành công (%)
				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(row.title, innerW - 72), innerX + 6, ry + 4, mFont.LEFT);
				string rateLabel = "Tỷ lệ: " + row.ratePct + "%";
				mFont rateFont = (row.ratePct >= 100) ? mFont.tahoma_7b_green : mFont.tahoma_7_yellow;
				rateFont.drawString(g, rateLabel, innerX + innerW - 6, ry + 4, mFont.RIGHT);

				// Hàng công thức: [Các ô nguyên liệu + phí] -> [Ô thành phẩm] + Nút [Đổi]
				int btnW = 42, btnH = 24;
				int btnX = innerX + innerW - 5 - btnW;
				int btnY = ry + 24;
				int outX = btnX - 5 - MINI_SLOT;
				int outY = ry + 23;
				int arrowW = 14;
				int inStripX = innerX + 5;
				int inStripY = ry + 20;
				int inStripW = outX - arrowW - inStripX - 2;
				int inStripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g,
					row.inputs,
					i,
					row.scrollX,
					inStripX,
					inStripY,
					inStripW,
					inStripH,
					MINI_SLOT,
					MINI_GAP,
					innerY,
					innerH);

				g.setClip(innerX, innerY, innerW, innerH);
				mFont.tahoma_7b_yellow.drawStringVCenter(g, "->", outX - (arrowW + 2) / 2, ry + 20, 32, mFont.CENTER);

				// Ô thành phẩm viền vàng nổi bật
				PhucLoi.PaintSingleRewardSlot(g, row.output, outX, outY, MINI_SLOT, true);
				PhucLoi.PaintActionBtn(g, "Đổi", btnX, btnY, btnW, btnH, true);
			}
		}
		GameScr.resetTranslate(g);
	}

	// ─── 4. Mục Chiến Trường (2 nhóm WIN & LOSE × 5 mốc hạng) ────────────────
	private static void PaintTabChienTruong(mGraphics g, int vx, int vy, int vw, int vh)
	{
		g.setClip(vx, vy, vw, vh);
		int scrollY = _tabScrollY[3];

		// Vẽ 2 tiêu đề nhóm WIN và LOSE + 5 mốc hạng mỗi nhóm
		PaintWarGroupHeader(g, vx, vy + CalcWarGroupHeaderY(0) - scrollY, vw, "WIN (Phe Thắng)", true);
		PaintWarGroupHeader(g, vx, vy + CalcWarGroupHeaderY(1) - scrollY, vw, "LOSE (Phe Thua)", false);

		if (_warRows != null)
		{
			for (int i = 0; i < _warRows.Length; i++)
			{
				int ry = vy + CalcWarRowOffsetY(i) - scrollY;
				if (ry + WAR_ROW_H < vy || ry > vy + vh) continue;

				WarTierRow wr = _warRows[i];
				bool highlight = (wr.btnState == 1);

				g.setClip(vx, vy, vw, vh);
				g.fillRoundRectAlpha(vx, ry, vw, WAR_ROW_H, 6, highlight ? 0x2B2112 : Paint.OBSIDIAN_CARD_BG, 0.96f);
			Paint.PaintOrganicCardOverlay(g, vx + 2, ry + 2, vw - 4, WAR_ROW_H - 4, highlight ? 0.17f : 0.13f, i * 23 + 17);
				g.setColor(highlight ? 0xFFD464 : ((wr.btnState == 2) ? 0x456B53 : 0x46556E));
				g.drawRoundRect(vx, ry, vw, WAR_ROW_H, 6, 6);

				string headerText = wr.tierLabel;
				if (wr.btnState == 1 || wr.btnState == 2)
				{
					headerText += "  (Đạt mốc: " + NinjaUtil.numberToString(_warPlayerPoint.ToString()) + " điểm)";
				}
				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(headerText, vw - 14), vx + 6, ry + 4, mFont.LEFT);

				int btnW = 52, btnH = 24;
				int btnX = vx + vw - 6 - btnW;
				int btnY = ry + 22;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = btnX - stripX - 6;
				int stripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g,
					wr.slots,
					i,
					wr.scrollX,
					stripX,
					stripY,
					stripW,
					stripH,
					WAR_SLOT,
					WAR_SLOT_GAP,
					vy,
					vh);

				g.setClip(vx, vy, vw, vh);
				if (wr.btnState == 2)
				{
					PhucLoi.PaintClaimedBadge(g, "Đã nhận", btnX, btnY, btnW, btnH);
				}
				else
				{
					PhucLoi.PaintActionBtn(g, "Nhận", btnX, btnY, btnW, btnH, wr.btnState == 1);
				}
			}
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintWarGroupHeader(mGraphics g, int x, int y, int w, string title, bool isWin)
	{
		int bg = isWin ? 0x4E3311 : 0x1B2B42;
		int border = isWin ? 0xF3CB69 : 0x6C89B2;
		g.fillRoundRectAlpha(x, y, w, WAR_HEADER_H, 6, bg, 0.97f);
		g.setColor(border);
		g.drawRoundRect(x, y, w, WAR_HEADER_H, 6, 6);
		mFont f = isWin ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_white;
		f.drawStringVCenter(g, title, x + w / 2, y, WAR_HEADER_H, mFont.CENTER);
	}

	// ─── 5 & 6. Mục Đua Top Level & Đua Top Dame 6 Phái ──────────────────────
	private static void PaintTabRace(mGraphics g, int vx, int vy, int vw, int vh, RaceBoardState board, int tabIdx)
	{
		int bgBanner = (board != null && board.status == 1) ? 0x3D2A0F : Paint.OBSIDIAN_HEADER_BG;
		int bdBanner = (board != null && board.status == 1) ? 0xF3CB69 : 0x5E789D;
		g.fillRoundRectAlpha(vx, vy, vw, RACE_BANNER_H, 6, bgBanner, 0.96f);
		Paint.PaintOrganicCardOverlay(g, vx + 2, vy + 2, vw - 4, RACE_BANNER_H - 4, 0.15f, tabIdx * 43 + 7);
		g.setColor(bdBanner);
		g.drawRoundRect(vx, vy, vw, RACE_BANNER_H, 6, 6);

		string banner = (board != null && !string.IsNullOrEmpty(board.bannerText))
			? board.bannerText
			: "Đang tải dữ liệu Đua Top...";
		mFont bannerFont = (board != null && board.status == 1) ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		string[] bLines = bannerFont.splitFontArray(banner, vw - 12);
		if (bLines.Length <= 1)
		{
			bannerFont.drawStringVCenter(g, PhucLoi.TrimText(banner, vw - 12), vx + vw / 2, vy, RACE_BANNER_H, mFont.CENTER);
		}
		else
		{
			bannerFont.drawString(g, PhucLoi.TrimText(bLines[0], vw - 12), vx + vw / 2, vy + 2, mFont.CENTER);
			bannerFont.drawString(g, PhucLoi.TrimText(bLines[1], vw - 12), vx + vw / 2, vy + 14, mFont.CENTER);
		}

		int listY = vy + RACE_BANNER_H + 4;
		int listH = vh - RACE_BANNER_H - 4;
		g.setClip(vx, listY, vw, listH);

		if (board != null && board.rows != null && board.rows.Length > 0)
		{
			int scrollY = _tabScrollY[tabIdx];
			for (int i = 0; i < board.rows.Length; i++)
			{
				int ry = listY + i * (WAR_ROW_H + WAR_ROW_GAP) - scrollY;
				if (ry + WAR_ROW_H < listY || ry > listY + listH) continue;

				RaceTierRow row = board.rows[i];
				bool highlight = (row.btnState == 1);

				g.setClip(vx, listY, vw, listH);
				g.fillRoundRectAlpha(vx, ry, vw, WAR_ROW_H, 6, highlight ? 0x2B2112 : Paint.OBSIDIAN_CARD_BG, 0.96f);
				Paint.PaintOrganicCardOverlay(g, vx + 2, ry + 2, vw - 4, WAR_ROW_H - 4, highlight ? 0.17f : 0.13f, i * 29 + tabIdx * 13);
				g.setColor(highlight ? 0xFFD464 : ((row.btnState == 2) ? 0x456B53 : 0x46556E));
				g.drawRoundRect(vx, ry, vw, WAR_ROW_H, 6, 6);

				string headerText = row.tierLabel ?? string.Empty;
				if (row.btnState == 1 || row.btnState == 2)
				{
					headerText += "  [Hạng " + board.myRank + "]";
				}
				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(headerText, vw - 14), vx + 6, ry + 4, mFont.LEFT);

				int btnW = 52, btnH = 24;
				int btnX = vx + vw - 6 - btnW;
				int btnY = ry + 22;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = btnX - stripX - 6;
				int stripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g,
					row.slots,
					i,
					row.scrollX,
					stripX,
					stripY,
					stripW,
					stripH,
					WAR_SLOT,
					WAR_SLOT_GAP,
					listY,
					listH);

				g.setClip(vx, listY, vw, listH);
				if (row.btnState == 2)
				{
					PhucLoi.PaintClaimedBadge(g, "Đã nhận", btnX, btnY, btnW, btnH);
				}
				else
				{
					PhucLoi.PaintActionBtn(g, "Nhận", btnX, btnY, btnW, btnH, row.btnState == 1);
				}
			}
		}
		else
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Chưa có dữ liệu bảng thưởng Đua Top.", vx + vw / 2, listY, listH, mFont.CENTER);
		}
		GameScr.resetTranslate(g);
	}

	// =========================================================================
	// TÍNH TOÁN TỌA ĐỘ CUỘN & HỘP XÁC NHẬN KHUNG S ("Bạn chắc chứ!!!")
	// =========================================================================
	private static int CalcWarGroupHeaderY(int groupIdx)
	{
		if (groupIdx <= 0) return 0;
		int groupBlockH = WAR_HEADER_H + 4 + 5 * (WAR_ROW_H + WAR_ROW_GAP);
		return groupBlockH + 4;
	}

	private static int CalcWarRowOffsetY(int flatRowIdx)
	{
		int g = flatRowIdx / 5;
		int b = flatRowIdx % 5;
		return CalcWarGroupHeaderY(g) + WAR_HEADER_H + 4 + b * (WAR_ROW_H + WAR_ROW_GAP);
	}

	private static int CalcWarTotalHeight()
	{
		return CalcWarRowOffsetY(9) + WAR_ROW_H + 2;
	}

	private static void GetTabScrollBounds(
		int vx, int vy, int vw, int vh,
		out int areaX, out int areaY, out int areaW, out int areaH, out int maxScrollY)
	{
		switch (_selectedTab)
		{
			case 0:
				areaX = vx;
				areaY = vy;
				areaW = vw;
				areaH = vh;
				maxScrollY = System.Math.Max(0, _docTotalHeight - (vh - 6));
				break;
			case 1:
				areaX = vx + 3;
				areaY = vy + 26;
				areaW = vw - 6;
				areaH = vh - 29;
				int rows = (_offers != null) ? ((_offers.Length + 1) / 2) : 0;
				int contentH1 = (rows > 0) ? (rows * OFFER_ROW_STRIDE - OFFER_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH1 - areaH);
				break;
			case 2:
				areaX = vx + 4;
				areaY = vy + 4;
				areaW = vw - 8;
				areaH = vh - 8;
				int rCount = (_recipes != null) ? _recipes.Length : 0;
				int contentH2 = (rCount > 0) ? (rCount * RECIPE_ROW_STRIDE - RECIPE_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH2 - areaH);
				break;
			case 3:
				areaX = vx;
				areaY = vy;
				areaW = vw;
				areaH = vh;
				maxScrollY = System.Math.Max(0, CalcWarTotalHeight() - vh);
				break;
			case 4:
			case 5:
			{
				RaceBoardState board = (_selectedTab == 4) ? _topLevelBoard : _topDameBoard;
				areaX = vx;
				areaY = vy + RACE_BANNER_H + 4;
				areaW = vw;
				areaH = vh - RACE_BANNER_H - 4;
				int count = (board != null && board.rows != null) ? board.rows.Length : 0;
				int contentH = (count > 0) ? (count * (WAR_ROW_H + WAR_ROW_GAP) - WAR_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH - areaH);
				break;
			}
			default:
				areaX = vx;
				areaY = vy;
				areaW = vw;
				areaH = vh;
				maxScrollY = 0;
				break;
		}
	}

	private static void DetectHoveredHorizStrip(int vx, int vy, int vw, int vh, int px, int py, out int stripRow, out int maxScrollX)
	{
		stripRow = -1;
		maxScrollX = 0;

		if (_selectedTab == 2 && _recipes != null)
		{
			int innerX = vx + 4, innerY = vy + 4, innerW = vw - 8, innerH = vh - 8;
			if (!PhucLoi.IsPointIn(innerX, innerY, innerW, innerH, px, py)) return;
			int idx = (py - innerY + _tabScrollY[2]) / RECIPE_ROW_STRIDE;
			if (idx < 0 || idx >= _recipes.Length) return;
			int ry = innerY + idx * RECIPE_ROW_STRIDE - _tabScrollY[2];
			int outX = innerX + innerW - 5 - 42 - 5 - MINI_SLOT;
			int inStripX = innerX + 5;
			int inStripY = ry + 20;
			int inStripW = outX - 14 - inStripX - 2;
			int inStripH = 32;
			if (PhucLoi.IsPointIn(inStripX, inStripY, inStripW, inStripH, px, py))
			{
				int count = (_recipes[idx].inputs != null) ? _recipes[idx].inputs.Length : 0;
				int contentW = 8 + count * MINI_SLOT + System.Math.Max(0, count - 1) * MINI_GAP;
				maxScrollX = System.Math.Max(0, contentW - inStripW);
				if (maxScrollX > 0) stripRow = idx;
			}
		}
		else if (_selectedTab == 3 && _warRows != null)
		{
			if (!PhucLoi.IsPointIn(vx, vy, vw, vh, px, py)) return;
			int scrollY = _tabScrollY[3];
			for (int i = 0; i < _warRows.Length; i++)
			{
				int ry = vy + CalcWarRowOffsetY(i) - scrollY;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = vw - 6 - 52 - 12;
				int stripH = 32;
				if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, px, py))
				{
					int count = (_warRows[i].slots != null) ? _warRows[i].slots.Length : 0;
					int contentW = 8 + count * WAR_SLOT + System.Math.Max(0, count - 1) * WAR_SLOT_GAP;
					maxScrollX = System.Math.Max(0, contentW - stripW);
					if (maxScrollX > 0) stripRow = i;
					return;
				}
			}
		}
		else if (_selectedTab == 4 || _selectedTab == 5)
		{
			RaceBoardState board = (_selectedTab == 4) ? _topLevelBoard : _topDameBoard;
			if (board == null || board.rows == null) return;
			int listY = vy + RACE_BANNER_H + 4;
			int listH = vh - RACE_BANNER_H - 4;
			if (!PhucLoi.IsPointIn(vx, listY, vw, listH, px, py)) return;
			int scrollY = _tabScrollY[_selectedTab];
			for (int i = 0; i < board.rows.Length; i++)
			{
				int ry = listY + i * (WAR_ROW_H + WAR_ROW_GAP) - scrollY;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = vw - 6 - 52 - 12;
				int stripH = 32;
				if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, px, py))
				{
					int count = (board.rows[i].slots != null) ? board.rows[i].slots.Length : 0;
					int contentW = 8 + count * WAR_SLOT + System.Math.Max(0, count - 1) * WAR_SLOT_GAP;
					maxScrollX = System.Math.Max(0, contentW - stripW);
					if (maxScrollX > 0) stripRow = i;
					return;
				}
			}
		}
	}

	private static int GetHorizStripScroll(int rowIdx)
	{
		if (rowIdx < 0) return 0;
		if (_selectedTab == 2 && _recipes != null && rowIdx < _recipes.Length) return _recipes[rowIdx].scrollX;
		if (_selectedTab == 3 && _warRows != null && rowIdx < _warRows.Length) return _warRows[rowIdx].scrollX;
		if (_selectedTab == 4 && _topLevelBoard != null && _topLevelBoard.rows != null && rowIdx < _topLevelBoard.rows.Length) return _topLevelBoard.rows[rowIdx].scrollX;
		if (_selectedTab == 5 && _topDameBoard != null && _topDameBoard.rows != null && rowIdx < _topDameBoard.rows.Length) return _topDameBoard.rows[rowIdx].scrollX;
		return 0;
	}

	private static void SetHorizStripScroll(int rowIdx, int val)
	{
		if (rowIdx < 0) return;
		if (_selectedTab == 2 && _recipes != null && rowIdx < _recipes.Length) _recipes[rowIdx].scrollX = val;
		else if (_selectedTab == 3 && _warRows != null && rowIdx < _warRows.Length) _warRows[rowIdx].scrollX = val;
		else if (_selectedTab == 4 && _topLevelBoard != null && _topLevelBoard.rows != null && rowIdx < _topLevelBoard.rows.Length) _topLevelBoard.rows[rowIdx].scrollX = val;
		else if (_selectedTab == 5 && _topDameBoard != null && _topDameBoard.rows != null && rowIdx < _topDameBoard.rows.Length) _topDameBoard.rows[rowIdx].scrollX = val;
	}

	private static void AskConfirm(string prompt, int actionId, object payload)
	{
		GameCanvas.startYesNoDlg(
			prompt,
			new Command("Oke", _listener, actionId, payload),
			new Command("Huỷ", GameCanvas.gI(), 8882, null));
	}

	private static void OpenInput(string prompt, string initialValue, int inputType, int actionId)
	{
		Command ok = new Command(mResources.ACCEPT, _listener, actionId, null);
		GameCanvas.inputDlg.show(prompt, ok, inputType);
		GameCanvas.inputDlg.tfInput.setText(initialValue ?? string.Empty);
		if (!Main.isPC)
		{
			GameCanvas.inputDlg.tfInput.setFocusWithKb(true);
		}
	}

	private static int Clamp(int v, int lo, int hi)
	{
		return (v < lo) ? lo : ((v > hi) ? hi : v);
	}

	public void perform(int idAction, object p)
	{
		string inputTxt = (GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput != null)
			? (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Trim()
			: string.Empty;

		switch (idAction)
		{
			case ACT_INPUT_OFFER_QTY:
			{
				GameCanvas.endDlg();
				if (_editingQtyOfferIdx >= 0 && _offers != null && _editingQtyOfferIdx < _offers.Length)
				{
					string clean = inputTxt.Replace(".", string.Empty).Replace(",", string.Empty);
					int qty;
					if (int.TryParse(clean, out qty))
					{
						_offers[_editingQtyOfferIdx].inputQty = Clamp(qty, 1, 10000);
					}
				}
				break;
			}
			case ACT_CMD_BUY_EVENT_SHOP:
			{
				if (_selectedTab != 1 || _offers == null || _offers.Length == 0)
				{
					return;
				}
				if (_selectedOfferIdx < 0 || _selectedOfferIdx >= _offers.Length)
				{
					GameCanvas.startOKDlg("Hãy chạm chọn một vật phẩm muốn mua!");
					return;
				}
				int buyQty = _offers[_selectedOfferIdx].inputQty;
				if (buyQty < 1)
				{
					GameCanvas.startOKDlg("Số lượng muốn đổi phải từ 1 trở lên!");
					return;
				}
				AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_BUY_EVENT_SHOP, new int[2] { _selectedOfferIdx, buyQty });
				break;
			}
			case ACT_CONFIRM_BUY_EVENT_SHOP:
			{
				GameCanvas.endDlg();
				int[] pair = p as int[];
				if (pair != null && pair.Length == 2)
				{
					Service.gI().sendHoatDongBuyEventShop(pair[0], pair[1]);
				}
				break;
			}
			case ACT_CONFIRM_SHOP_DOI:
			{
				GameCanvas.endDlg();
				if (p is int recipeIdx)
				{
					Service.gI().sendHoatDongShopDoiExchange(recipeIdx);
				}
				break;
			}
		}
	}
}
