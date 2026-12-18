using System;
using System.Collections.Generic;

/// <summary>
/// Bảng QUẢN TRỊ ADMIN trực tiếp trên bản APK (Khung Bảng Chuẩn Size L: 355 x 215 px, chia 2 cột).
/// Đồng bộ Tiền tệ Kép (Coin & CoinGKK) + Quyền Admin qua CMD -124 (feature = 6)
/// và thực thi 5 nhóm nghiệp vụ Quản trị qua CMD -124 (feature = 7).
/// </summary>
public partial class AdminPanel : IActionListener
{
	private sealed class WhitelistEntry
	{
		public string username = string.Empty;
		public string charName = string.Empty;
		public string ownerNote = string.Empty;
		public bool activated = true;
		public long coin;
		public long coinGkk;
		public string lastIp = string.Empty;
		public readonly List<string> ipList = new List<string>();
		public bool hasIpConflict;
		public string conflictSummary = string.Empty;
		public readonly List<string> conflictLines = new List<string>();
	}

	private static readonly AdminPanel _listener = new AdminPanel();

	// Action IDs cho InputDlg & Confirm Yes/No
	private const int ACT_INPUT_PIN = 9701;
	private const int ACT_INPUT_TARGET = 9702;
	private const int ACT_INPUT_DEPOSIT_COIN = 9703;
	private const int ACT_INPUT_BUFF_VALUE = 9704;
	private const int ACT_INPUT_ITEM_ID = 9705;
	private const int ACT_INPUT_ITEM_QTY = 9706;
	private const int ACT_INPUT_ITEM_UPG = 9707;
	private const int ACT_INPUT_ITEM_EXP = 9708;
	private const int ACT_INPUT_OWNER_NOTE = 9709;
	private const int ACT_INPUT_SYS_TEXT = 9710;
	private const int ACT_INPUT_GC_CODE = 9711;
	private const int ACT_INPUT_GC_GKK = 9712;
	private const int ACT_INPUT_GC_LUONG = 9713;
	private const int ACT_INPUT_GC_USES = 9714;
	private const int ACT_INPUT_AUC_ITEM_ID = 9715;
	private const int ACT_INPUT_AUC_QTY = 9716;
	private const int ACT_INPUT_AUC_UPG = 9717;
	private const int ACT_INPUT_AUC_START = 9718;
	private const int ACT_INPUT_AUC_STEP = 9719;
	private const int ACT_INPUT_AUC_BUYOUT = 9720;
	private const int ACT_INPUT_AUC_MINUTES = 9721;
	private const int ACT_INPUT_AUC_CANCEL_ID = 9722;
	private const int ACT_INPUT_AUC_QUEUE_ID = 9723;
	private const int ACT_INPUT_RACE_BANNER = 9724;
	private const int ACT_INPUT_ACTIVATE_TARGETS = 9725;

	private const int ACT_CONFIRM_DEPOSIT = 9750;
	private const int ACT_CONFIRM_FORCE_WHITELIST = 9751;
	private const int ACT_CONFIRM_LOCK_ACC = 9752;
	private const int ACT_CONFIRM_CREATE_AUCTION = 9753;
	private const int ACT_CONFIRM_CANCEL_AUCTION = 9754;
	private const int ACT_CONFIRM_ENQUEUE_AUCTION = 9755;
	private const int ACT_CONFIRM_REJECT_QUEUE = 9756;
	private const int ACT_CONFIRM_RACE_LOCK = 9759;
	private const int ACT_CONFIRM_RACE_FORCE_LOCK = 9760;
	private const int ACT_CONFIRM_RACE_UNDO = 9761;
	private const int ACT_CONFIRM_RACE_CLOSE = 9762;
	private const int ACT_CONFIRM_RACE_NEW_SEASON = 9763;
	private const int ACT_CONFIRM_ACTIVATE_BATCH = 9764;
	private const int ACT_CONFIRM_DEACTIVATE_BATCH = 9765;

	private static readonly string[] TAB_TITLES = new string[6]
	{
		"Nạp Coin",
		"Buff Tiền",
		"Gửi Đồ",
		"Quyền TK",
		"Hệ Thống",
		"Đấu Giá"
	};

	private static readonly string[] AUCTION_CURRENCIES = new string[3]
	{
		"Xu",
		"Lượng",
		"Coin"
	};

	private static readonly string[] BUFF_TYPES = new string[5]
	{
		"CoinGKK",
		"Lượng",
		"Xu",
		"Yên",
		"Level"
	};

	private static int _selectedTab = 0;

	// Trạng thái bảo mật & server
	private static bool _pinRequired = false;
	private static bool _pinUnlocked = false;
	private static int _onlineHumans = 0;
	private static int _onlineSessions = 0;
	private static string _statusBanner = "Sẵn sàng thực thi lệnh Quản trị.";
	private static bool _lastResultOk = true;
	private static string _detailRawText = string.Empty;
	private static int _detailWrapWidth = 0;
	private static string[] _detailLines = new string[0];
	private static readonly Scroll _logScroll = new Scroll();

	// Dùng chung trường mục tiêu cho thao tác nhanh giữa các tab
	private static string _targetCharOrUser = string.Empty;

	// Tab 0: Nạp Coin & Tổng Nạp
	private static long _depositCoinAmount = 100000L;
	private static bool _depositAddTongNap = true;

	// Tab 1: Buff Tiền & Cấp
	private static int _buffTypeIdx = 0; // 0=CoinGKK, 1=Lượng, 2=Xu, 3=Yên, 4=Level
	private static bool _buffIsSubtract = false;
	private static long _buffAbsValue = 50000L;

	// Tab 2: Gửi Vật Phẩm
	private static int _sendItemId = 1460;
	private static int _sendItemQty = 1;
	private static int _sendItemUpgrade = 0;
	private static int _sendItemExpireDays = -1;
	private static bool _sendItemIsLock = true;

	// Tab 3: Quyền Tài Khoản (Sub-tab 0: Kích Hoạt TK | Sub-tab 1: Đúc GKK)
	private static int _permSubMode = 0; // 0=Kích Hoạt TK, 1=Đúc GKK
	private static string _activateTargetsInput = string.Empty;
	private static bool _mintShowLogView = false;
	private static int _whitelistConflictCount = 0;
	private static string _mintOwnerNote = string.Empty;
	private static string _whitelistScanSummary = "Bấm [Quét IP] để tải danh sách Đặc quyền.";
	private static readonly List<WhitelistEntry> _whitelistEntries = new List<WhitelistEntry>();
	private static int _selectedWhitelistIdx = -1;
	private static readonly Scroll _whitelistScroll = new Scroll();
	private static string _pendingForceTarget = string.Empty;
	private static string _pendingForceNote = string.Empty;

	// Tab 4: Quản lý Tài khoản & Hệ thống
	private static int _sysSubMode = 0; // 0=Tài khoản & Server, 1=Tạo nhanh GiftCode
	private static string _broadcastOrTarget = string.Empty;
	private static string _gcCode = "GAMEKK";
	private static int _gcCoinGkk = 50000;
	private static int _gcLuong = 5000;
	private static int _gcMaxUses = 100;
	private static bool _gcIsPublic = true;

	// Tab 5: Đăng Đấu Giá Toàn SERVER & Huỷ Phiên
	private static int _aucItemId = 1460;
	private static int _aucQty = 1;
	private static int _aucUpgrade = 0;
	private static bool _aucIsLock = false;
	private static sbyte _aucCurrencyType = 2; // 0=Xu, 1=Lượng, 2=Coin
	private static long _aucStartPrice = 50000L;
	private static long _aucStepPrice = 10000L;
	private static long _aucBuyoutPrice = 200000L;
	private static int _aucDurationMin = 60;
	private static int _aucCancelId = 0;
	private static int _aucQueueId = 0;


	private const int ACT_CONFIRM_LEVEL_RESET = 9757;
	private const int ACT_CANCEL_LEVEL_RESET = 9758;
	private static int _levelMode;
	private static int _resetMask = 1;
	private static AdminX6Request _adminX6Pending;
	private static readonly int[] ResetMasks = { 1, 2, 4, 8, 15 };
	private static readonly string[] ResetNames = { "Hang", "NV ngày", "Tà Thú", "Thiên Địa", "Tất cả" };
	private static readonly string[] SystemTitles = { "TK/SV", "GiftCode", "Reset", "Đua Top" };

	// Sub-tab 3 trong Hệ Thống: Quản lý Đua Top (ACT_RACE_ADMIN = 10)
	private static int _raceTypeIdx = 0; // 0 = Top Level, 1 = Top Dame
	private static readonly int[] _raceSeasonId = new int[2] { 1, 1 };
	private static readonly sbyte[] _raceStatus = new sbyte[2] { 0, 0 }; // 0=Đang đua, 1=Đã chốt, 2=Đã đóng
	private static readonly int[] _raceTotalSlots = new int[2] { 0, 0 };
	private static readonly int[] _raceClaimedCount = new int[2] { 0, 0 };
	private static readonly string[] _raceBannerInput = new string[2] { string.Empty, string.Empty };
	private static readonly bool[] _raceLoaded = new bool[2] { false, false };

	private sealed class AdminX6Request
	{
		internal Char actor;
		internal string target;
		internal int mode, value, mask;
	}
}
