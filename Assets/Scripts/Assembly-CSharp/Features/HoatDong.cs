using System;
using System.Collections.Generic;

/// <summary>
/// Hệ thống HOẠT ĐỘNG 7 mục chuẩn OCD (Khung Bảng Chuẩn 2 Cột Size L: 355 x 215 px) — Khai Niên Vạn Lộc 2027.
/// Giao tiếp qua CMD -124 (feature = 2):
///   0: Sự Kiện (4 mục con: Tiến Độ + 2 Thanh Server + TOP 10, Mốc Quà 1-10 + Nhận Tất Cả, NV Ngày 1-5, Thể Lệ)
///   1: Shop SK (Shop Sự Kiện chính đang mở — 16 gói K01..K16)
///   2: Shop SK Cũ (Shop Gia Hạn 72h tách riêng, hiện tên mùa, số dư & hạn đóng)
///   3: Shop Đổi (10 công thức NPC Hùng Võ Sư ID 36)
///   4: Chiến Trường (2 nhóm WIN & LOSE x 5 mốc hạng)
///   5: Top Level (Đua Top Level)
///   6: Top Dame (Đua Top Dame 6 Phái)
/// </summary>
public partial class HoatDong : IActionListener
{
	public sealed class __TabState
	{
		public HoatDong _listener;
		public Command _cmdBuy;
		public int _selectedTab;
		public int _eventSubTab; // 0=Tiến Độ, 1=Mốc Quà, 2=NV Ngày, 3=Thể Lệ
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
		public int _selectedGraceOfferIdx;
		public int _editingQtyOfferIdx;
		public bool _editingQtyIsGrace;
		public ShopDoiRecipeRow[] _recipes;
		public sbyte _warActiveGroup;
		public sbyte _warActiveBucket;
		public bool _warClaimed;
		public int _warPlayerPoint;
		public WarTierRow[] _warRows;
		public RaceBoardState _topLevelBoard;
		public RaceBoardState _topDameBoard;
		public SeasonalLiveState _seasonal;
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
		s._eventSubTab = 0;
		s._isLoading = true;
		s._eventDocTitle = "Khai Niên Vạn Lộc 2027";
		s._rawDocLevels = new sbyte[0];
		s._rawDocTexts = new string[0];
		s._wrappedDocLines = new WrappedDocLine[0];
		s._docTotalHeight = 0;
		s._lastWrappedWidth = -1;
		s._eventShopTitle = "Khai Niên Vạn Lộc 2027";
		s._eventShopPoint = 0;
		s._offers = new EventShopOfferCard[0];
		s._selectedOfferIdx = 0;
		s._selectedGraceOfferIdx = 0;
		s._editingQtyOfferIdx = -1;
		s._editingQtyIsGrace = false;
		s._recipes = new ShopDoiRecipeRow[0];
		s._warActiveGroup = -1;
		s._warActiveBucket = -1;
		s._warClaimed = false;
		s._warPlayerPoint = 0;
		s._warRows = new WarTierRow[0];
		s._topLevelBoard = new RaceBoardState();
		s._topDameBoard = new RaceBoardState();
		s._seasonal = new SeasonalLiveState();
		s._tabScrollY = new int[7];
		s._tabPosY = new float[7];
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
		public string pkgCode = string.Empty;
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

	public sealed class DailyQuestRow
	{
		public int id;
		public string title = string.Empty;
		public int progress;
		public int target;
		public int knbReward;
		public sbyte state; // 0=chưa đủ, 1=có thể nhận, 2=đã nhận, 3=đã đóng
	}

	public sealed class MilestoneRow
	{
		public int id;
		public long serverReq;
		public long personalGtReq;
		public long expReward;
		public string condText = string.Empty;
		public sbyte state; // 0=khóa, 1=có thể nhận, 2=đã nhận, 3=đã đóng
		public PhucLoi.RewardSlot[] slots = new PhucLoi.RewardSlot[0];
		public int scrollX;
	}

	public sealed class SeasonalTopRow
	{
		public int rank;
		public string charName = string.Empty;
		public long topPoint;
	}

	public sealed class SeasonalLiveState
	{
		public bool hasSeasonal;
		public string seasonId = string.Empty;
		public string seasonName = string.Empty;
		public sbyte phase; // 0=PRE_START, 1=MAIN_ACTIVE, 2=GRACE_72H, 3=CLOSED
		public string scheduleText = string.Empty;
		public string shopDeadlineText = string.Empty;
		public long myTopPoint;
		public long myShopPoint;
		public long myKnbOwned;
		public long myAccountKnbBurned;
		public bool userActivated;
		public long totalKnbSeason;
		public long seasonGoal = 1000000L;
		public long cycleProgress;
		public long buffThreshold = 10000L;
		public long bossThreshold = 50000L;
		public long buffRemainSec;
		public int bossQueueCount;
		public DailyQuestRow[] dailyQuests = new DailyQuestRow[0];
		public MilestoneRow[] milestones = new MilestoneRow[0];
		public SeasonalTopRow[] topRows = new SeasonalTopRow[0];

		public bool hasGraceShop;
		public string graceSeasonId = string.Empty;
		public string graceSeasonName = string.Empty;
		public string graceDeadlineText = string.Empty;
		public long graceShopPoint;
		public EventShopOfferCard[] graceOffers = new EventShopOfferCard[0];
	}

	private static HoatDong _listener => _S._listener;

	private const int ACT_CMD_BUY_EVENT_SHOP = 9901;
	private const int ACT_INPUT_OFFER_QTY = 9902;
	private const int ACT_CONFIRM_BUY_EVENT_SHOP = 9910;
	private const int ACT_CONFIRM_SHOP_DOI = 9911;
	private const int ACT_CONFIRM_BUY_SEASON_SHOP = 9912;

	private static readonly string[] TAB_TITLES = new string[7]
	{
		"Sự Kiện",
		"Shop SK",
		"Shop SK Cũ",
		"Shop Đổi",
		"Chiến Trường",
		"Top Level",
		"Top Dame"
	};

	private static readonly string[] TAB_TITLES_PORTRAIT = new string[7]
	{
		"Sự Kiện",
		"Shop SK",
		"Shop Cũ",
		"Shop Đổi",
		"Ch.Trường",
		"Top Level",
		"Top Dame"
	};

	private static readonly string[] EVENT_SUB_TITLES = new string[4]
	{
		"Tiến Độ",
		"Mốc Quà",
		"NV Ngày",
		"Thể Lệ"
	};

	private static ref Command _cmdBuy => ref _S._cmdBuy;
	private static ref int _selectedTab => ref _S._selectedTab;
	private static ref int _eventSubTab => ref _S._eventSubTab;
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
	private static ref int _selectedGraceOfferIdx => ref _S._selectedGraceOfferIdx;
	private static ref int _editingQtyOfferIdx => ref _S._editingQtyOfferIdx;
	private static ref bool _editingQtyIsGrace => ref _S._editingQtyIsGrace;
	private static ref ShopDoiRecipeRow[] _recipes => ref _S._recipes;
	private static ref sbyte _warActiveGroup => ref _S._warActiveGroup;
	private static ref sbyte _warActiveBucket => ref _S._warActiveBucket;
	private static ref bool _warClaimed => ref _S._warClaimed;
	private static ref int _warPlayerPoint => ref _S._warPlayerPoint;
	private static ref WarTierRow[] _warRows => ref _S._warRows;
	private static ref RaceBoardState _topLevelBoard => ref _S._topLevelBoard;
	private static ref RaceBoardState _topDameBoard => ref _S._topDameBoard;
	private static ref SeasonalLiveState _seasonal => ref _S._seasonal;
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

	// Kích thước chuẩn OCD cho từng tab trong vùng phải
	private const int SUBTAB_H = 19;
	private const int SUBTAB_GAP = 3;
	private const int MILESTONE_HEADER_H = 22;
	private const int MILESTONE_ROW_H = 62;
	private const int MILESTONE_ROW_GAP = 4;
	private const int DAILY_HEADER_H = 19;
	private const int DAILY_ROW_H = 44;
	private const int DAILY_ROW_GAP = 4;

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
		_eventSubTab = 0;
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
		bool canBuyMain = _selectedTab == 1 && _offers != null && _offers.Length > 0;
		bool canBuyGrace = _selectedTab == 2 && _seasonal != null && _seasonal.hasGraceShop
			&& _seasonal.graceOffers != null && _seasonal.graceOffers.Length > 0;
		if (canBuyMain || canBuyGrace)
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

		// 1. Sự Kiện (Doc)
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
			c.iconSlot = BuildOfferIconSlot(c.previewItem);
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

		// 5 & 6. Đua Top Level & Đua Top Dame
		if (r.available() > 0)
		{
			_topLevelBoard = ReadRaceBoard(r, _topLevelBoard);
		}
		if (r.available() > 0)
		{
			_topDameBoard = ReadRaceBoard(r, _topDameBoard);
		}

		// 7. Khai Niên Vạn Lộc / Multi-season live payload
		if (r.available() > 0)
		{
			_seasonal = ReadSeasonalLiveState(r, _seasonal);
		}
		else
		{
			_seasonal = new SeasonalLiveState();
		}

		_isLoading = false;
		syncCommandBar();
	}

	private static PhucLoi.RewardSlot BuildOfferIconSlot(Item previewItem)
	{
		return new PhucLoi.RewardSlot
		{
			kind = PhucLoi.SLOT_ITEM,
			item = previewItem,
			amount = (previewItem != null) ? previewItem.quantity : 1,
			iconId = (previewItem != null && previewItem.template != null) ? previewItem.template.iconID : 0,
			badge = (previewItem != null && previewItem.quantity > 1) ? PhucLoi.FormatSlotCount(previewItem.quantity) : string.Empty
		};
	}

	private static SeasonalLiveState ReadSeasonalLiveState(myReader r, SeasonalLiveState prev)
	{
		SeasonalLiveState st = new SeasonalLiveState();
		st.hasSeasonal = r.readBoolean();
		if (!st.hasSeasonal)
		{
			return st;
		}
		st.seasonId = r.readUTF();
		st.seasonName = r.readUTF();
		st.phase = r.readByte();
		st.scheduleText = r.readUTF();
		st.shopDeadlineText = r.readUTF();
		st.myTopPoint = r.readLong();
		st.myShopPoint = r.readLong();
		st.myKnbOwned = r.readLong();
		st.myAccountKnbBurned = r.readLong();
		st.userActivated = r.readBoolean();
		st.totalKnbSeason = r.readLong();
		st.seasonGoal = r.readLong();
		st.cycleProgress = r.readLong();
		st.buffThreshold = r.readLong();
		st.bossThreshold = r.readLong();
		st.buffRemainSec = r.readLong();
		st.bossQueueCount = r.readInt();

		int codeCount = r.readUnsignedByte();
		for (int i = 0; i < codeCount; i++)
		{
			string code = r.readUTF();
			if (_offers != null && i < _offers.Length && _offers[i] != null)
			{
				_offers[i].pkgCode = code;
			}
		}

		int dailyCount = r.readUnsignedByte();
		st.dailyQuests = new DailyQuestRow[dailyCount];
		for (int i = 0; i < dailyCount; i++)
		{
			DailyQuestRow dq = new DailyQuestRow();
			dq.id = r.readByte();
			dq.title = r.readUTF();
			dq.progress = r.readInt();
			dq.target = r.readInt();
			dq.knbReward = r.readInt();
			dq.state = r.readByte();
			st.dailyQuests[i] = dq;
		}

		int msCount = r.readUnsignedByte();
		st.milestones = new MilestoneRow[msCount];
		for (int i = 0; i < msCount; i++)
		{
			MilestoneRow mr = new MilestoneRow();
			mr.id = r.readByte();
			mr.serverReq = r.readLong();
			mr.personalGtReq = r.readLong();
			mr.expReward = r.readLong();
			mr.condText = r.readUTF();
			mr.state = r.readByte();
			mr.slots = PhucLoi.ReadRewardSlots(r);
			if (prev != null && prev.milestones != null && i < prev.milestones.Length && prev.milestones[i] != null)
			{
				mr.scrollX = prev.milestones[i].scrollX;
			}
			st.milestones[i] = mr;
		}

		int topCount = r.readUnsignedByte();
		st.topRows = new SeasonalTopRow[topCount];
		for (int i = 0; i < topCount; i++)
		{
			SeasonalTopRow tr = new SeasonalTopRow();
			tr.rank = r.readByte();
			tr.charName = r.readUTF();
			tr.topPoint = r.readLong();
			st.topRows[i] = tr;
		}

		st.hasGraceShop = r.readBoolean();
		if (st.hasGraceShop)
		{
			st.graceSeasonId = r.readUTF();
			st.graceSeasonName = r.readUTF();
			st.graceDeadlineText = r.readUTF();
			st.graceShopPoint = r.readLong();
			int gCount = r.readUnsignedByte();
			EventShopOfferCard[] oldGrace = (prev != null) ? prev.graceOffers : null;
			st.graceOffers = new EventShopOfferCard[gCount];
			for (int i = 0; i < gCount; i++)
			{
				EventShopOfferCard c = new EventShopOfferCard();
				c.index = i;
				c.pkgCode = r.readUTF();
				c.title = r.readUTF();
				c.pointPrice = r.readInt();
				c.previewItem = PhucLoi.ReadPreviewItem(r);
				c.iconSlot = BuildOfferIconSlot(c.previewItem);
				if (oldGrace != null && i < oldGrace.Length && oldGrace[i] != null && oldGrace[i].inputQty >= 1)
				{
					c.inputQty = oldGrace[i].inputQty;
				}
				st.graceOffers[i] = c;
			}
			if (_selectedGraceOfferIdx >= st.graceOffers.Length)
			{
				_selectedGraceOfferIdx = (st.graceOffers.Length > 0) ? 0 : -1;
			}
			else if (_selectedGraceOfferIdx < 0 && st.graceOffers.Length > 0)
			{
				_selectedGraceOfferIdx = 0;
			}
		}
		else
		{
			st.graceOffers = new EventShopOfferCard[0];
			_selectedGraceOfferIdx = -1;
		}
		return st;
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
			tabW = System.Math.Max(50, (pw - 12 - 9) / 4);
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

		if (_selectedTab == 0 && (_seasonal == null || !_seasonal.hasSeasonal || _eventSubTab == 3))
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
		// 1. 7 mục điều hướng (lưới 2x4 phía trên ở màn dọc, cột trái 7 nút ở màn ngang)
		bool port = GameCanvas.isPortraitUI();
		int tabH = port ? 19 : 23;
		int tabStep = port ? 21 : 26;
		for (int i = 0; i < TAB_TITLES.Length; i++)
		{
			int btnX = port ? (lx + (i % 4) * (tabW + 3)) : lx;
			int btnY = port ? (ly + (i / 4) * tabStep) : (ly + i * tabStep);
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
			case 0:
				HandleTapSuKien(tx, ty, vx, vy, vw, vh);
				break;
			case 1:
				HandleTapShopGrid(tx, ty, vx, vy, vw, vh, _offers, 1, false);
				break;
			case 2:
				if (_seasonal != null && _seasonal.hasGraceShop)
				{
					HandleTapShopGrid(tx, ty, vx, vy, vw, vh, _seasonal.graceOffers, 2, true);
				}
				break;
			case 3:
				HandleTapShopDoi(tx, ty, vx, vy, vw, vh);
				break;
			case 4:
				HandleTapWar(tx, ty, vx, vy, vw, vh);
				break;
			case 5:
				HandleTapRace(tx, ty, vx, vy, vw, vh, _topLevelBoard, 5, true);
				break;
			case 6:
				HandleTapRace(tx, ty, vx, vy, vw, vh, _topDameBoard, 6, false);
				break;
		}
	}
}
