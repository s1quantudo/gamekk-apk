using System;
using System.Collections.Generic;

/// <summary>
/// Bảng QUẢN TRỊ ADMIN trực tiếp trên bản APK (Khung Bảng Chuẩn Size L: 355 x 215 px, chia 2 cột).
/// Đồng bộ Tiền tệ Kép (Coin & CoinGKK) + Quyền Admin qua CMD -124 (feature = 6)
/// và thực thi 5 nhóm nghiệp vụ Quản trị qua CMD -124 (feature = 7).
/// </summary>
public partial class AdminPanel : IActionListener
{

    public sealed class __TabState
    {
        public AdminPanel _listener;
        public int _selectedTab;
        public bool _pinRequired;
        public bool _pinUnlocked;
        public int _onlineHumans;
        public int _onlineSessions;
        public string _statusBanner;
        public bool _lastResultOk;
        public string _detailRawText;
        public int _detailWrapWidth;
        public string[] _detailLines;
        public Scroll _logScroll;
        public string _targetCharOrUser;
        public long _depositCoinAmount;
        public bool _depositAddTongNap;
        public int _buffTypeIdx;
        public bool _buffIsSubtract;
        public long _buffAbsValue;
        public int _sendItemId;
        public int _sendItemQty;
        public int _sendItemUpgrade;
        public int _sendItemExpireDays;
        public bool _sendItemIsLock;
        public int _permSubMode;
        public string _activateTargetsInput;
        public bool _mintShowLogView;
        public int _whitelistConflictCount;
        public string _mintOwnerNote;
        public string _whitelistScanSummary;
        public List<WhitelistEntry> _whitelistEntries;
        public int _selectedWhitelistIdx;
        public Scroll _whitelistScroll;
        public string _pendingForceTarget;
        public string _pendingForceNote;
        public int _sysSubMode;
        public string _broadcastOrTarget;
        public string _gcCode;
        public int _gcCoinGkk;
        public int _gcLuong;
        public int _gcMaxUses;
        public bool _gcIsPublic;
        public int _aucItemId;
        public int _aucQty;
        public int _aucUpgrade;
        public bool _aucIsLock;
        public sbyte _aucCurrencyType;
        public long _aucStartPrice;
        public long _aucStepPrice;
        public long _aucBuyoutPrice;
        public int _aucDurationMin;
        public int _aucCancelId;
        public int _aucQueueId;
        public int _levelMode;
        public int _resetMask;
        public AdminPanelRequest _adminPanelPending;
        public int[] ResetMasks;
        public string[] ResetNames;
        public string[] SystemTitles;
        public int _raceTypeIdx;
        public int[] _raceSeasonId;
        public sbyte[] _raceStatus;
        public int[] _raceTotalSlots;
        public int[] _raceClaimedCount;
        public string[] _raceBannerInput;
        public bool[] _raceLoaded;
    }

    private static void _InitTabState(__TabState s)
    {
        s._listener = new AdminPanel();
        s._selectedTab = 0;
        s._pinRequired = false;
        s._pinUnlocked = false;
        s._onlineHumans = 0;
        s._onlineSessions = 0;
        s._statusBanner = "Sẵn sàng thực thi lệnh Quản trị.";
        s._lastResultOk = true;
        s._detailRawText = string.Empty;
        s._detailWrapWidth = 0;
        s._detailLines = new string[0];
        s._logScroll = new Scroll();
        s._targetCharOrUser = string.Empty;
        s._depositCoinAmount = 100000L;
        s._depositAddTongNap = true;
        s._buffTypeIdx = 0;
        s._buffIsSubtract = false;
        s._buffAbsValue = 50000L;
        s._sendItemId = 1460;
        s._sendItemQty = 1;
        s._sendItemUpgrade = 0;
        s._sendItemExpireDays = -1;
        s._sendItemIsLock = true;
        s._permSubMode = 0;
        s._activateTargetsInput = string.Empty;
        s._mintShowLogView = false;
        s._whitelistConflictCount = 0;
        s._mintOwnerNote = string.Empty;
        s._whitelistScanSummary = "Bấm [Quét IP] để tải danh sách Đặc quyền.";
        s._whitelistEntries = new List<WhitelistEntry>();
        s._selectedWhitelistIdx = -1;
        s._whitelistScroll = new Scroll();
        s._pendingForceTarget = string.Empty;
        s._pendingForceNote = string.Empty;
        s._sysSubMode = 0;
        s._broadcastOrTarget = string.Empty;
        s._gcCode = "GAMEKK";
        s._gcCoinGkk = 50000;
        s._gcLuong = 5000;
        s._gcMaxUses = 100;
        s._gcIsPublic = true;
        s._aucItemId = 1460;
        s._aucQty = 1;
        s._aucUpgrade = 0;
        s._aucIsLock = false;
        s._aucCurrencyType = 2;
        s._aucStartPrice = 50000L;
        s._aucStepPrice = 10000L;
        s._aucBuyoutPrice = 200000L;
        s._aucDurationMin = 60;
        s._aucCancelId = 0;
        s._aucQueueId = 0;
        s._resetMask = 1;
        s.ResetMasks = new int[] { 1, 2, 4, 8, 15 };
        s.ResetNames = new string[] { "Hang", "NV ngày", "Tà Thú", "Thiên Địa", "Tất cả" };
        s.SystemTitles = new string[] { "TK/SV", "GiftCode", "Reset", "Đua Top" };
        s._raceTypeIdx = 0;
        s._raceSeasonId = new int[2] { 1, 1 };
        s._raceStatus = new sbyte[2] { 0, 0 };
        s._raceTotalSlots = new int[2] { 0, 0 };
        s._raceClaimedCount = new int[2] { 0, 0 };
        s._raceBannerInput = new string[2] { string.Empty, string.Empty };
        s._raceLoaded = new bool[2] { false, false };
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_AdminPanel;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_AdminPanel = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public sealed class WhitelistEntry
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
    private static AdminPanel _listener => _S._listener;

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
    private static ref int _selectedTab => ref _S._selectedTab;
    private static ref bool _pinRequired => ref _S._pinRequired;
    private static ref bool _pinUnlocked => ref _S._pinUnlocked;
    private static ref int _onlineHumans => ref _S._onlineHumans;
    private static ref int _onlineSessions => ref _S._onlineSessions;
    private static ref string _statusBanner => ref _S._statusBanner;
    private static ref bool _lastResultOk => ref _S._lastResultOk;
    private static ref string _detailRawText => ref _S._detailRawText;
    private static ref int _detailWrapWidth => ref _S._detailWrapWidth;
    private static ref string[] _detailLines => ref _S._detailLines;
    private static Scroll _logScroll => _S._logScroll;
    private static ref string _targetCharOrUser => ref _S._targetCharOrUser;
    private static ref long _depositCoinAmount => ref _S._depositCoinAmount;
    private static ref bool _depositAddTongNap => ref _S._depositAddTongNap;
    private static ref int _buffTypeIdx => ref _S._buffTypeIdx;
    private static ref bool _buffIsSubtract => ref _S._buffIsSubtract;
    private static ref long _buffAbsValue => ref _S._buffAbsValue;
    private static ref int _sendItemId => ref _S._sendItemId;
    private static ref int _sendItemQty => ref _S._sendItemQty;
    private static ref int _sendItemUpgrade => ref _S._sendItemUpgrade;
    private static ref int _sendItemExpireDays => ref _S._sendItemExpireDays;
    private static ref bool _sendItemIsLock => ref _S._sendItemIsLock;
    private static ref int _permSubMode => ref _S._permSubMode;
    private static ref string _activateTargetsInput => ref _S._activateTargetsInput;
    private static ref bool _mintShowLogView => ref _S._mintShowLogView;
    private static ref int _whitelistConflictCount => ref _S._whitelistConflictCount;
    private static ref string _mintOwnerNote => ref _S._mintOwnerNote;
    private static ref string _whitelistScanSummary => ref _S._whitelistScanSummary;
    private static List<WhitelistEntry> _whitelistEntries => _S._whitelistEntries;
    private static ref int _selectedWhitelistIdx => ref _S._selectedWhitelistIdx;
    private static Scroll _whitelistScroll => _S._whitelistScroll;
    private static ref string _pendingForceTarget => ref _S._pendingForceTarget;
    private static ref string _pendingForceNote => ref _S._pendingForceNote;
    private static ref int _sysSubMode => ref _S._sysSubMode;
    private static ref string _broadcastOrTarget => ref _S._broadcastOrTarget;
    private static ref string _gcCode => ref _S._gcCode;
    private static ref int _gcCoinGkk => ref _S._gcCoinGkk;
    private static ref int _gcLuong => ref _S._gcLuong;
    private static ref int _gcMaxUses => ref _S._gcMaxUses;
    private static ref bool _gcIsPublic => ref _S._gcIsPublic;
    private static ref int _aucItemId => ref _S._aucItemId;
    private static ref int _aucQty => ref _S._aucQty;
    private static ref int _aucUpgrade => ref _S._aucUpgrade;
    private static ref bool _aucIsLock => ref _S._aucIsLock;
    private static ref sbyte _aucCurrencyType => ref _S._aucCurrencyType;
    private static ref long _aucStartPrice => ref _S._aucStartPrice;
    private static ref long _aucStepPrice => ref _S._aucStepPrice;
    private static ref long _aucBuyoutPrice => ref _S._aucBuyoutPrice;
    private static ref int _aucDurationMin => ref _S._aucDurationMin;
    private static ref int _aucCancelId => ref _S._aucCancelId;
    private static ref int _aucQueueId => ref _S._aucQueueId;


	private const int ACT_CONFIRM_LEVEL_RESET = 9757;
	private const int ACT_CANCEL_LEVEL_RESET = 9758;
    private static ref int _levelMode => ref _S._levelMode;
    private static ref int _resetMask => ref _S._resetMask;
    private static ref AdminPanelRequest _adminPanelPending => ref _S._adminPanelPending;
    private static int[] ResetMasks => _S.ResetMasks;
    private static string[] ResetNames => _S.ResetNames;
    private static string[] SystemTitles => _S.SystemTitles;
    private static ref int _raceTypeIdx => ref _S._raceTypeIdx;
    private static int[] _raceSeasonId => _S._raceSeasonId;
    private static sbyte[] _raceStatus => _S._raceStatus;
    private static int[] _raceTotalSlots => _S._raceTotalSlots;
    private static int[] _raceClaimedCount => _S._raceClaimedCount;
    private static string[] _raceBannerInput => _S._raceBannerInput;
    private static bool[] _raceLoaded => _S._raceLoaded;

	public sealed class AdminPanelRequest
	{
		internal Char actor;
		internal string target;
		internal int mode, value, mask;
	}
}
