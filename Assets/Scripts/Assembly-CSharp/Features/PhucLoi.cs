using System;

/// <summary>
/// Hệ thống PHÚC LỢI 5 mục chuẩn OCD (Khung Bảng Chuẩn 2 Cột Size L: 355 x 215 px) — Đợt 3.
/// Giao tiếp qua CMD -124 (feature = 1):
///   0: Gói Tân Thủ
///   1: VIP Free (+ Điểm danh VIP trực tiếp)
///   2: VIP Donate
///   3: GiftCode (+ Ô nhập mã trực tiếp & Danh sách GiftCode công khai)
///   4: Thẻ Linh Khí
/// </summary>
public partial class PhucLoi : IActionListener
{

    public sealed class __TabState
    {
        public PhucLoi _listener;
        public int _selectedTab;
        public bool _isLoading;
        public long _coin;
        public long _coinGkk;
        public long _tongnap;
        public long _serverTimeDeltaMs;
        public bool _starterLocked;
        public string _starterLockedMsg;
        public int _starterPriceCoin;
        public bool _starterBought;
        public RewardSlot[] _starterSlots;
        public int _starterScrollX;
        public int _vipCheckinCount;
        public bool _vipCheckedInToday;
        public VipFreeEntry[] _vipFreeRows;
        public VipDonateEntry[] _vipDonateRows;
        public string _inputGiftCode;
        public GiftCodeEntry[] _giftCodeRows;
        public long _linhKhiExpireAtMs;
        public long _linhKhiRemainSnapMs;
        public long _linhKhiSnapClientMs;
        public int _linhKhiPriceCoin;
        public bool _linhKhiDailyClaimed;
        public RewardSlot[] _linhKhiDailySlots;
        public int _listScrollY;
        public float _listPosY;
        public float _listVelY;
        public float _listEmaVelY;
        public float _listPreTouchVelY;
        public int _listStillFramesY;
        public bool _listWasRunningOnDown;
        public float _stripPosX;
        public float _stripVelX;
        public float _stripEmaVelX;
        public int _stripStillFramesX;
        public int _inertiaStripRow;
        public int _inertiaStripMaxX;
        public int _focusRow;
        public int _focusSlot;
        public bool _touchActive;
        public int _downX;
        public int _downY;
        public int _lastX;
        public int _lastY;
        public int _dragAxis;
        public int _dragStripRow;
        public int _dragStripMaxX;
        public bool _downInVertList;
    }

    private static void _InitTabState(__TabState s)
    {
        s._listener = new PhucLoi();
        s._selectedTab = 0;
        s._isLoading = true;
        s._starterLocked = true;
        s._starterLockedMsg = "Gói Tân Thủ đang được Admin quy hoạch quà, sẽ sớm mở bán!";
        s._starterPriceCoin = 0;
        s._starterBought = false;
        s._starterSlots = new RewardSlot[0];
        s._starterScrollX = 0;
        s._vipCheckinCount = 0;
        s._vipCheckedInToday = false;
        s._vipFreeRows = new VipFreeEntry[0];
        s._vipDonateRows = new VipDonateEntry[0];
        s._inputGiftCode = string.Empty;
        s._giftCodeRows = new GiftCodeEntry[0];
        s._linhKhiExpireAtMs = 0L;
        s._linhKhiRemainSnapMs = 0L;
        s._linhKhiSnapClientMs = 0L;
        s._linhKhiPriceCoin = 150000;
        s._linhKhiDailyClaimed = false;
        s._linhKhiDailySlots = BuildDefaultLinhKhiDailySlots();
        s._listScrollY = 0;
        s._listPosY = 0f;
        s._listVelY = 0f;
        s._listEmaVelY = 0f;
        s._listPreTouchVelY = 0f;
        s._listStillFramesY = 0;
        s._listWasRunningOnDown = false;
        s._stripPosX = 0f;
        s._stripVelX = 0f;
        s._stripEmaVelX = 0f;
        s._stripStillFramesX = 0;
        s._inertiaStripRow = -1;
        s._inertiaStripMaxX = 0;
        s._focusRow = -1;
        s._focusSlot = -1;
        s._touchActive = false;
        s._dragAxis = 0;
        s._dragStripRow = -1;
        s._dragStripMaxX = 0;
        s._downInVertList = false;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_PhucLoi;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_PhucLoi = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public const sbyte SLOT_ITEM = 0;
	public const sbyte SLOT_XU = 1;
	public const sbyte SLOT_YEN = 2;
	public const sbyte SLOT_LUONG = 3;
	public const sbyte SLOT_COIN_GKK = 4;
	public const sbyte SLOT_REAL_COIN = 5;

	public sealed class RewardSlot
	{
		public sbyte kind;
		public long amount;
		public Item item;
		public int iconId;
		public string badge;
	}

	public sealed class VipFreeEntry
	{
		public int vipLevel;
		public string row1Title = string.Empty;
		public string row3Desc = string.Empty;
		public bool claimed;
		public bool canClaim;
		public int reqDays;
		public RewardSlot[] slots = new RewardSlot[0];
		public int scrollX;
	}

	public sealed class VipDonateEntry
	{
		public int tier;
		public string row1Title = string.Empty;
		public string row3Desc = string.Empty;
		public long reqTongnap;
		public bool locked;
		public string lockedMsg = string.Empty;
		public bool claimed;
		public bool canClaim;
		public RewardSlot[] slots = new RewardSlot[0];
		public int scrollX;
	}

	public sealed class GiftCodeEntry
	{
		public string rawCode = string.Empty;
		public string row1Title = string.Empty;
		public string row3Expire = string.Empty;
		public bool claimed;
		public RewardSlot[] slots = new RewardSlot[0];
		public int scrollX;
	}
    private static PhucLoi _listener => _S._listener;

	private const int ACT_INPUT_GIFTCODE = 9801;
	private const int ACT_INPUT_AND_SUBMIT_GIFTCODE = 9802;
	private const int ACT_CONFIRM_STARTER = 9810;
	private const int ACT_CONFIRM_VIP_FREE = 9811;
	private const int ACT_CONFIRM_VIP_DONATE = 9812;
	private const int ACT_CONFIRM_GIFTCODE_ROW = 9813;
	private const int ACT_CONFIRM_LINH_KHI_BUY = 9814;

	private static readonly string[] TAB_TITLES = new string[5]
	{
		"Gói Tân Thủ",
		"VIP Free",
		"VIP Donate",
		"GiftCode",
		"Thẻ Linh Khí"
	};
    private static ref int _selectedTab => ref _S._selectedTab;
    private static ref bool _isLoading => ref _S._isLoading;
    private static ref long _coin => ref _S._coin;
    private static ref long _coinGkk => ref _S._coinGkk;
    private static ref long _tongnap => ref _S._tongnap;
    private static ref long _serverTimeDeltaMs => ref _S._serverTimeDeltaMs;
    private static ref bool _starterLocked => ref _S._starterLocked;
    private static ref string _starterLockedMsg => ref _S._starterLockedMsg;
    private static ref int _starterPriceCoin => ref _S._starterPriceCoin;
    private static ref bool _starterBought => ref _S._starterBought;
    private static ref RewardSlot[] _starterSlots => ref _S._starterSlots;
    private static ref int _starterScrollX => ref _S._starterScrollX;
    private static ref int _vipCheckinCount => ref _S._vipCheckinCount;
    private static ref bool _vipCheckedInToday => ref _S._vipCheckedInToday;
    private static ref VipFreeEntry[] _vipFreeRows => ref _S._vipFreeRows;
    private static ref VipDonateEntry[] _vipDonateRows => ref _S._vipDonateRows;
    private static ref string _inputGiftCode => ref _S._inputGiftCode;
    private static ref GiftCodeEntry[] _giftCodeRows => ref _S._giftCodeRows;
    private static ref long _linhKhiExpireAtMs => ref _S._linhKhiExpireAtMs;
    private static ref long _linhKhiRemainSnapMs => ref _S._linhKhiRemainSnapMs;
    private static ref long _linhKhiSnapClientMs => ref _S._linhKhiSnapClientMs;
    private static ref int _linhKhiPriceCoin => ref _S._linhKhiPriceCoin;
    private static ref bool _linhKhiDailyClaimed => ref _S._linhKhiDailyClaimed;
    private static ref RewardSlot[] _linhKhiDailySlots => ref _S._linhKhiDailySlots;
    private static ref int _listScrollY => ref _S._listScrollY;
    private static ref float _listPosY => ref _S._listPosY;
    private static ref float _listVelY => ref _S._listVelY;
    private static ref float _listEmaVelY => ref _S._listEmaVelY;
    private static ref float _listPreTouchVelY => ref _S._listPreTouchVelY;
    private static ref int _listStillFramesY => ref _S._listStillFramesY;
    private static ref bool _listWasRunningOnDown => ref _S._listWasRunningOnDown;
    private static ref float _stripPosX => ref _S._stripPosX;
    private static ref float _stripVelX => ref _S._stripVelX;
    private static ref float _stripEmaVelX => ref _S._stripEmaVelX;
    private static ref int _stripStillFramesX => ref _S._stripStillFramesX;
    private static ref int _inertiaStripRow => ref _S._inertiaStripRow;
    private static ref int _inertiaStripMaxX => ref _S._inertiaStripMaxX;
    private static ref int _focusRow => ref _S._focusRow;
    private static ref int _focusSlot => ref _S._focusSlot;
    private static ref bool _touchActive => ref _S._touchActive;
    private static ref int _downX => ref _S._downX;
    private static ref int _downY => ref _S._downY;
    private static ref int _lastX => ref _S._lastX;
    private static ref int _lastY => ref _S._lastY;
    private static ref int _dragAxis => ref _S._dragAxis;
    private static ref int _dragStripRow => ref _S._dragStripRow;
    private static ref int _dragStripMaxX => ref _S._dragStripMaxX;
    private static ref bool _downInVertList => ref _S._downInVertList;

	private const int CARD_H = 74;
	private const int CARD_GAP = 4;
	private const int CARD_STRIDE = CARD_H + CARD_GAP;
	private const int SLOT_SIZE = 28;
	private const int SLOT_GAP = 4;
	private const int STARTER_SLOT_SIZE = 30;
	private const int STARTER_SLOT_GAP = 5;

	public static void resetState()
	{
		_selectedTab = 0;
		_isLoading = true;
		_listScrollY = 0;
		_listPosY = 0f;
		_listVelY = 0f;
		_listEmaVelY = 0f;
		_listPreTouchVelY = 0f;
		_stripVelX = 0f;
		_inertiaStripRow = -1;
		_starterScrollX = 0;
		_focusRow = -1;
		_focusSlot = -1;
		_touchActive = false;
		_dragAxis = 0;
		CloseItemInfo();
		Service.gI().requestPhucLoi();
	}

	public static void clear()
	{
		_touchActive = false;
		_dragAxis = 0;
		_listVelY = 0f;
		_listEmaVelY = 0f;
		_stripVelX = 0f;
		_inertiaStripRow = -1;
		_focusRow = -1;
		_focusSlot = -1;
	}

	// =========================================================================
	// NHẬN GÓI TIN TỪ SERVER (CMD -124: FEATURE = 1)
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
			Out.println("PhucLoi.onMessage: " + ex.Message);
		}
	}

	private static void ReadFullData(Message msg)
	{
		myReader r = msg.reader();
		_coin = r.readLong();
		_coinGkk = r.readLong();
		_tongnap = r.readLong();
		long serverNow = r.readLong();
		long clientNow = mSystem.currentTimeMillis();
		_serverTimeDeltaMs = serverNow - clientNow;

		Char me = Char.getMyChar();
		if (me != null)
		{
			me.coin = _coin;
			me.coinGKK = _coinGkk;
			me.tongnap = _tongnap;
		}

		// 1. Gói Tân Thủ
		_starterLocked = r.readBoolean();
		_starterLockedMsg = r.readUTF();
		_starterPriceCoin = r.readInt();
		_starterBought = r.readBoolean();
		_starterSlots = ReadRewardSlots(r);

		// 2. VIP Free
		_vipCheckinCount = r.readInt();
		_vipCheckedInToday = r.readBoolean();
		int freeCount = r.readUnsignedByte();
		VipFreeEntry[] prevFree = _vipFreeRows;
		_vipFreeRows = new VipFreeEntry[freeCount];
		for (int i = 0; i < freeCount; i++)
		{
			VipFreeEntry e = new VipFreeEntry();
			e.vipLevel = i + 1;
			e.row1Title = r.readUTF();
			e.row3Desc = r.readUTF();
			e.claimed = r.readBoolean();
			e.canClaim = r.readBoolean();
			e.reqDays = r.readInt();
			e.slots = ReadRewardSlots(r);
			if (prevFree != null && i < prevFree.Length && prevFree[i] != null)
			{
				e.scrollX = prevFree[i].scrollX;
			}
			_vipFreeRows[i] = e;
		}

		// 3. VIP Donate
		int donateCount = r.readUnsignedByte();
		VipDonateEntry[] prevDonate = _vipDonateRows;
		_vipDonateRows = new VipDonateEntry[donateCount];
		for (int i = 0; i < donateCount; i++)
		{
			VipDonateEntry e = new VipDonateEntry();
			e.tier = i + 1;
			e.row1Title = r.readUTF();
			e.row3Desc = r.readUTF();
			e.reqTongnap = r.readLong();
			e.locked = r.readBoolean();
			e.lockedMsg = r.readUTF();
			e.claimed = r.readBoolean();
			e.canClaim = r.readBoolean();
			e.slots = ReadRewardSlots(r);
			if (prevDonate != null && i < prevDonate.Length && prevDonate[i] != null)
			{
				e.scrollX = prevDonate[i].scrollX;
			}
			_vipDonateRows[i] = e;
		}

		// 4. GiftCode công khai
		int gcCount = r.readShort();
		if (gcCount < 0) gcCount = 0;
		GiftCodeEntry[] prevGc = _giftCodeRows;
		_giftCodeRows = new GiftCodeEntry[gcCount];
		for (int i = 0; i < gcCount; i++)
		{
			GiftCodeEntry e = new GiftCodeEntry();
			e.rawCode = r.readUTF();
			e.row1Title = r.readUTF();
			e.row3Expire = r.readUTF();
			e.claimed = r.readBoolean();
			e.slots = ReadRewardSlots(r);
			if (prevGc != null && i < prevGc.Length && prevGc[i] != null && prevGc[i].rawCode == e.rawCode)
			{
				e.scrollX = prevGc[i].scrollX;
			}
			_giftCodeRows[i] = e;
		}

		// 5. Thẻ Linh Khí
		_linhKhiExpireAtMs = r.readLong();
		_linhKhiRemainSnapMs = r.readLong();
		_linhKhiSnapClientMs = clientNow;
		if (r.available() > 0)
		{
			_linhKhiPriceCoin = r.readInt();
			_linhKhiDailyClaimed = r.readBoolean();
			RewardSlot[] daily = ReadRewardSlots(r);
			_linhKhiDailySlots = (daily != null && daily.Length > 0) ? daily : BuildDefaultLinhKhiDailySlots();
		}
		else
		{
			_linhKhiPriceCoin = 150000;
			_linhKhiDailyClaimed = false;
			_linhKhiDailySlots = BuildDefaultLinhKhiDailySlots();
		}

		_isLoading = false;
	}

	public static RewardSlot[] ReadRewardSlots(myReader r)
	{
		int count = r.readUnsignedByte();
		RewardSlot[] arr = new RewardSlot[count];
		for (int i = 0; i < count; i++)
		{
			arr[i] = ReadSingleSlot(r);
		}
		return arr;
	}

	public static string ResolveItemSlotBadge(Item it)
	{
		if (it == null)
		{
			return string.Empty;
		}
		if (it.template != null && it.template.id == 1460 && it.options != null)
		{
			for (int i = 0; i < it.options.size(); i++)
			{
				ItemOption opt = (ItemOption)it.options.elementAt(i);
				if (opt != null && opt.optionTemplate != null && opt.optionTemplate.id == 253 && opt.param > 0)
				{
					return FormatSlotCount(opt.param);
				}
			}
		}
		return (it.quantity > 1) ? FormatSlotCount(it.quantity) : string.Empty;
	}

	public static RewardSlot ReadSingleSlot(myReader r)
	{
		RewardSlot s = new RewardSlot();
		s.kind = r.readByte();
		if (s.kind == SLOT_ITEM)
		{
			Item it = ReadPreviewItem(r);
			s.item = it;
			s.amount = (it != null) ? it.quantity : 1;
			s.iconId = (it != null && it.template != null) ? it.template.iconID : 0;
			s.badge = ResolveItemSlotBadge(it);
		}
		else
		{
			s.amount = r.readLong();
			s.iconId = ResolveCurrencyIcon(s.kind);
			s.badge = FormatSlotCount(s.amount);
		}
		return s;
	}

	public static Item ReadPreviewItem(myReader r)
	{
		Item it = new Item();
		short tplId = r.readShort();
		it.template = ItemTemplates.get(tplId);
		it.quantity = r.readInt();
		it.upgrade = (byte)r.readByte();
		it.isLock = r.readBoolean();
		it.expires = r.readLong();
		it.sys = (byte)r.readByte();
		it.typeUI = 5;

		int optCount = r.readUnsignedByte();
		if (optCount > 0)
		{
			it.options = new MyVector();
			for (int i = 0; i < optCount; i++)
			{
				int optId = r.readUnsignedByte();
				int param = r.readInt();
				if (GameScr.iOptionTemplates != null && optId >= 0 && optId < GameScr.iOptionTemplates.Length)
				{
					it.options.addElement(new ItemOption(optId, param));
				}
			}
		}
		return it;
	}

	public static int ResolveCurrencyIcon(sbyte kind)
	{
		switch (kind)
		{
			case SLOT_XU:
				return (mGraphics.zoomLevel <= 1) ? 492 : 300010;
			case SLOT_YEN:
				return 493;
			case SLOT_LUONG:
				return 300009;
			case SLOT_COIN_GKK:
			case SLOT_REAL_COIN:
				return 3376;
			default:
				return 300009;
		}
	}

	public static string ResolveCurrencyName(sbyte kind)
	{
		switch (kind)
		{
			case SLOT_XU: return "Xu";
			case SLOT_YEN: return "Yên";
			case SLOT_LUONG: return "Lượng";
			case SLOT_COIN_GKK: return "CoinGKK";
			case SLOT_REAL_COIN: return "Coin";
			default: return "Tiền tệ";
		}
	}

	public static string FormatWalletAmount(long val)
	{
		if (val <= 0L) return "0";
		return FormatSlotCount(val);
	}

	public static string FormatSlotCount(long val)
	{
		if (val <= 0L) return string.Empty;
		if (val >= 1000000000L)
		{
			long b = val / 100000000L;
			return (b % 10L == 0L) ? ((b / 10L) + "B") : ((b / 10L) + "." + (b % 10L) + "B");
		}
		if (val >= 1000000L)
		{
			long m = val / 100000L;
			return (m % 10L == 0L) ? ((m / 10L) + "M") : ((m / 10L) + "." + (m % 10L) + "M");
		}
		if (val >= 10000L)
		{
			long k = val / 1000L;
			return k + "K";
		}
		return val.ToString();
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
			sepX = ly + 42; // Horizontal divider Y in Portrait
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

	// =========================================================================
	// XỬ LÝ CẢM ỨNG (VUỐT NGANG Ô QUÀ, VUỐT DỌC DANH SÁCH, CHẠM CHUẨN XÁC)
	// =========================================================================
	public static void updateKey()
	{
		if (!GameScr.isPaintPhucLoi)
		{
			return;
		}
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

		int listY, listH, rowCount;
		GetVerticalListMetrics(vy, vh, out listY, out listH, out rowCount);
		int maxListScrollY = System.Math.Max(0, rowCount * CARD_STRIDE - CARD_GAP - listH);
		if (!_touchActive && _listPosY > maxListScrollY + 40f)
		{
			_listPosY = maxListScrollY;
			_listVelY = 0f;
		}

		// Cập nhật quán tính cuộn dọc & đàn hồi mép Native Mobile khi thả tay
		if (!_touchActive)
		{
			if (UnityEngine.Mathf.Abs(_listVelY) >= 0.25f)
			{
				_listPosY += _listVelY;
				_listVelY *= 0.92f;
				if (_listPosY < 0f || _listPosY > maxListScrollY)
				{
					float maxOver = (maxListScrollY > 0) ? 36f : 14f;
					_listPosY = UnityEngine.Mathf.Clamp(_listPosY, -maxOver, maxListScrollY + maxOver);
					_listVelY *= 0.45f;
					if (UnityEngine.Mathf.Abs(_listVelY) < 0.75f) _listVelY = 0f;
				}
				if (UnityEngine.Mathf.Abs(_listVelY) < 0.25f) _listVelY = 0f;
			}
			else
			{
				_listVelY = 0f;
			}

			if (_listPosY < 0f)
			{
				_listPosY += (0f - _listPosY) * 0.22f;
				if (UnityEngine.Mathf.Abs(_listPosY) < 0.5f && UnityEngine.Mathf.Abs(_listVelY) < 0.5f)
				{
					_listPosY = 0f;
					_listVelY = 0f;
				}
			}
			else if (_listPosY > maxListScrollY)
			{
				_listPosY += (maxListScrollY - _listPosY) * 0.22f;
				if (UnityEngine.Mathf.Abs(maxListScrollY - _listPosY) < 0.5f && UnityEngine.Mathf.Abs(_listVelY) < 0.5f)
				{
					_listPosY = maxListScrollY;
					_listVelY = 0f;
				}
			}
			_listScrollY = UnityEngine.Mathf.RoundToInt(_listPosY);

			// Quán tính vuốt ngang dải quà
			if (_inertiaStripRow >= 0 && UnityEngine.Mathf.Abs(_stripVelX) >= 0.25f)
			{
				_stripPosX = UnityEngine.Mathf.Clamp(_stripPosX + _stripVelX, 0f, _inertiaStripMaxX);
				SetStripScrollX(_inertiaStripRow, UnityEngine.Mathf.RoundToInt(_stripPosX));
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
				_listWasRunningOnDown = UnityEngine.Mathf.Abs(_listVelY) > 2.5f;
				_listPreTouchVelY = _listVelY;
				_listVelY = 0f;
				_listEmaVelY = 0f;
				_listStillFramesY = 0;
				_stripVelX = 0f;
				_stripEmaVelX = 0f;
				_stripStillFramesX = 0;
				_downInVertList = (rowCount > 0 && IsPointIn(vx, listY, vw, listH, _downX, _downY));
				DetectHoveredStrip(vx, vy, vw, listY, listH, _downX, _downY, out _dragStripRow, out _dragStripMaxX);
				if (_dragStripRow >= 0)
				{
					_stripPosX = GetStripScrollX(_dragStripRow);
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
					else if (_downInVertList && maxListScrollY > 0 && dyTotal > dxTotal)
					{
						_dragAxis = 2;
					}
					else if (_downInVertList && maxListScrollY > 0)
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
						_stripEmaVelX = (_stripStillFramesX > 0 && UnityEngine.Mathf.Abs(_stripEmaVelX) < 0.1f) ? dX : (_stripEmaVelX * 0.42f + dX * 0.58f);
						_stripStillFramesX = 0;
						_stripPosX = UnityEngine.Mathf.Clamp(_stripPosX + dX, 0f, _dragStripMaxX);
						SetStripScrollX(_dragStripRow, UnityEngine.Mathf.RoundToInt(_stripPosX));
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
						_listEmaVelY = (UnityEngine.Mathf.Abs(_listEmaVelY) < 0.05f) ? dY : (_listEmaVelY * 0.42f + dY * 0.58f);
						_listStillFramesY = 0;
						float maxOver = (maxListScrollY > 0) ? 36f : 14f;
						if ((_listPosY < 0f && dY < 0f) || (_listPosY > maxListScrollY && dY > 0f))
						{
							_listPosY += dY * 0.35f;
						}
						else
						{
							float raw = _listPosY + dY;
							if (raw < 0f && _listPosY >= 0f) _listPosY = raw * 0.35f;
							else if (raw > maxListScrollY && _listPosY <= maxListScrollY) _listPosY = maxListScrollY + (raw - maxListScrollY) * 0.35f;
							else _listPosY = raw;
						}
						_listPosY = UnityEngine.Mathf.Clamp(_listPosY, -maxOver, maxListScrollY + maxOver);
						_listScrollY = UnityEngine.Mathf.RoundToInt(_listPosY);
					}
					else
					{
						_listStillFramesY++;
						_listEmaVelY *= 0.65f;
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
			bool isCleanTap = (_dragAxis == 0 && totalDx <= 10 && totalDy <= 10 && !_listWasRunningOnDown);
			int endedAxis = _dragAxis;
			_dragAxis = 0;

			if (isCleanTap)
			{
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				HandleCleanTap(GameCanvas.px, GameCanvas.py, lx, ly, tabW, vx, vy, vw, vh, listY, listH);
			}
			else if (endedAxis == 2 && _listStillFramesY <= 4 && _listPosY >= 0f && _listPosY <= maxListScrollY)
			{
				float v = _listEmaVelY * 1.15f;
				if (_listWasRunningOnDown && v * _listPreTouchVelY > 0f && UnityEngine.Mathf.Abs(v) > 2.5f)
				{
					v += _listPreTouchVelY * 0.35f;
				}
				_listVelY = UnityEngine.Mathf.Clamp(v, -40f, 40f);
			}
			else if (endedAxis == 1 && _dragStripRow >= 0 && _stripStillFramesX <= 4)
			{
				_inertiaStripRow = _dragStripRow;
				_inertiaStripMaxX = _dragStripMaxX;
				_stripVelX = UnityEngine.Mathf.Clamp(_stripEmaVelX * 1.1f, -32f, 32f);
			}
		}
	}

	private static void HandleCleanTap(int tx, int ty, int lx, int ly, int tabW, int vx, int vy, int vw, int vh, int listY, int listH)
	{
		// 1. Điều hướng 5 mục (lưới 2 hàng phía trên ở màn dọc, cột trái ở màn ngang)
		bool port = GameCanvas.isPortraitUI();
		int tabH = port ? 19 : 26;
		int tabStep = port ? 21 : 29;
		for (int i = 0; i < TAB_TITLES.Length; i++)
		{
			int btnX = port ? (lx + (i % 3) * (tabW + 3)) : lx;
			int btnY = port ? (ly + (i / 3) * tabStep) : (ly + i * tabStep);
			if (IsPointIn(btnX, btnY, tabW, tabH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (_selectedTab != i)
				{
					_selectedTab = i;
					_listScrollY = 0;
					_listPosY = 0f;
					_listVelY = 0f;
					_listEmaVelY = 0f;
					_stripVelX = 0f;
					_inertiaStripRow = -1;
					CloseItemInfo();
				}
				return;
			}
		}

		// 2. Nội dung Cột phải theo từng mục
		switch (_selectedTab)
		{
			case 0:
				HandleTapStarterPack(tx, ty, vx, vy, vw);
				break;
			case 1:
				HandleTapVipFree(tx, ty, vx, vy, vw, listY, listH);
				break;
			case 2:
				HandleTapVipDonate(tx, ty, vx, vy, vw, listY, listH);
				break;
			case 3:
				HandleTapGiftCode(tx, ty, vx, vy, vw, listY, listH);
				break;
			case 4:
				HandleTapLinhKhi(tx, ty, vx, vy, vw);
				break;
		}
	}

	private static void HandleTapStarterPack(int tx, int ty, int vx, int vy, int vw)
	{
		int cardX = vx;
		int cardY = vy + 6;
		int cardW = vw;
		int btnW = 54;
		int btnH = 26;
		int btnX = cardX + cardW - 6 - btnW;
		int btnY = cardY + 33;
		int stripX = cardX + 6;
		int stripY = cardY + 26;
		int stripW = btnX - stripX - 6;
		int stripH = 40;

		if (IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			if (_starterBought)
			{
				return;
			}
			if (_starterLocked)
			{
				GameCanvas.startOKDlg(string.IsNullOrEmpty(_starterLockedMsg)
					? "Gói Tân Thủ đang được Admin quy hoạch quà, sẽ sớm mở bán!"
					: _starterLockedMsg);
				return;
			}
			AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_STARTER, null);
			return;
		}

		if (!_starterLocked && _starterSlots != null && _starterSlots.Length > 0 && IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
		{
			HandleTapSlotInStrip(_starterSlots, 0, _starterScrollX, stripX, stripY, stripW, stripH, STARTER_SLOT_SIZE, STARTER_SLOT_GAP, tx, ty);
		}
	}

	private static void HandleTapVipFree(int tx, int ty, int vx, int vy, int vw, int listY, int listH)
	{
		// Thanh Điểm danh trên đầu
		int barH = 24;
		if (!_vipCheckedInToday)
		{
			int ckBtnW = 68;
			int ckBtnH = 18;
			int ckBtnX = vx + vw - ckBtnW - 4;
			int ckBtnY = vy + (barH - ckBtnH) / 2;
			if (IsPointIn(ckBtnX, ckBtnY, ckBtnW, ckBtnH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				Service.gI().sendPhucLoiVipCheckin();
				return;
			}
		}

		if (!IsPointIn(vx, listY, vw, listH, tx, ty) || _vipFreeRows == null)
		{
			return;
		}
		int relY = ty - listY + _listScrollY;
		int idx = relY / CARD_STRIDE;
		if (idx < 0 || idx >= _vipFreeRows.Length) return;
		int cardY = listY + idx * CARD_STRIDE - _listScrollY;
		if (ty > cardY + CARD_H) return;

		VipFreeEntry row = _vipFreeRows[idx];
		int btnW = 54, btnH = 24;
		int btnX = vx + vw - 6 - btnW;
		int btnY = cardY + 23;
		int stripX = vx + 6;
		int stripY = cardY + 18;
		int stripW = btnX - stripX - 6;
		int stripH = 34;

		if (IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			if (row.claimed) return;
			Char me = Char.getMyChar();
			bool hasSchool = me != null && me.nClass != null && me.nClass.classId >= 1 && me.nClass.classId <= 6;
			if (!hasSchool || !row.canClaim)
			{
				// Gửi trực tiếp để Server trả thông báo rõ (nhắc vào phái hoặc báo số ngày điểm danh còn thiếu)
				Service.gI().sendPhucLoiClaimVipFree(row.vipLevel);
				return;
			}
			AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_VIP_FREE, row.vipLevel);
			return;
		}

		if (IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
		{
			HandleTapSlotInStrip(row.slots, idx, row.scrollX, stripX, stripY, stripW, stripH, SLOT_SIZE, SLOT_GAP, tx, ty);
		}
	}

	private static void HandleTapVipDonate(int tx, int ty, int vx, int vy, int vw, int listY, int listH)
	{
		if (!IsPointIn(vx, listY, vw, listH, tx, ty) || _vipDonateRows == null)
		{
			return;
		}
		int relY = ty - listY + _listScrollY;
		int idx = relY / CARD_STRIDE;
		if (idx < 0 || idx >= _vipDonateRows.Length) return;
		int cardY = listY + idx * CARD_STRIDE - _listScrollY;
		if (ty > cardY + CARD_H) return;

		VipDonateEntry row = _vipDonateRows[idx];
		int btnW = 54, btnH = 24;
		int btnX = vx + vw - 6 - btnW;
		int btnY = cardY + (CARD_H - btnH) / 2;
		int stripX = vx + 6;
		int stripY = cardY + 18;
		int stripW = btnX - stripX - 6;
		int stripH = 34;

		if (IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			if (row.claimed) return;
			if (row.locked)
			{
				GameCanvas.startOKDlg(string.IsNullOrEmpty(row.lockedMsg)
					? "GameKK luôn lắng nghe và cập nhật liên tục theo nhu cầu AE."
					: row.lockedMsg);
				return;
			}
			Char me = Char.getMyChar();
			bool hasSchool = me != null && me.nClass != null && me.nClass.classId >= 1 && me.nClass.classId <= 6;
			if (!hasSchool || !row.canClaim)
			{
				Service.gI().sendPhucLoiClaimVipDonate(row.tier);
				return;
			}
			AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_VIP_DONATE, row.tier);
			return;
		}

		if (!row.locked && IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
		{
			HandleTapSlotInStrip(row.slots, idx, row.scrollX, stripX, stripY, stripW, stripH, SLOT_SIZE, SLOT_GAP, tx, ty);
		}
	}
}
