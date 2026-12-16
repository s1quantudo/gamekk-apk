using System;
using System.Collections.Generic;

namespace W5
{

/// <summary>
/// Bảng QUẢN TRỊ ADMIN trực tiếp trên bản APK (Khung Bảng Chuẩn Size L: 355 x 215 px, chia 2 cột).
/// Đồng bộ Tiền tệ Kép (Coin & CoinGKK) + Quyền Admin qua CMD -124 (feature = 6)
/// và thực thi 5 nhóm nghiệp vụ Quản trị qua CMD -124 (feature = 7).
/// </summary>
public class AdminPanel : IActionListener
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

	private static int AdminGameTab()
	{
		switch (typeof(AdminPanel).Namespace)
		{
			case "W1": return 1;
			case "W2": return 2;
			case "W3": return 3;
			case "W4": return 4;
			case "W5": return 5;
			default: return 0;
		}
	}

	internal static bool IsAdminX6Ready(Char actor)
	{
		return actor != null && global::System.Object.ReferenceEquals(actor, Char.getMyChar())
			&& actor.isAdmin && (!actor.adminPinRequired || actor.adminPinUnlocked)
			&& (!_pinRequired || _pinUnlocked) && GameScr.isPaintAdminPanel
			&& Session_ME.connected && global::X6Manager.currentTab == AdminGameTab();
	}

	private static string LevelModeLabel()
	{
		return _levelMode == 0 ? "Đặt Lv" : (_levelMode == 1 ? "+ Lv" : "- Lv");
	}

	private static int ResetIndex()
	{
		for (int i = 0; i < ResetMasks.Length; i++) if (_resetMask == ResetMasks[i]) return i;
		return 0;
	}

	private static void AdminX6Fail(string message)
	{
		_lastResultOk = false;
		_statusBanner = message;
		SetDetailText(message);
		InfoMe.addInfo(message, 30, mFont.tahoma_7_red);
	}

	private static void ConfirmAdminX6(int mask)
	{
		_adminX6Pending = null;
		Char actor = Char.getMyChar();
		if (!IsAdminX6Ready(actor))
		{
			AdminX6Fail("Phiên Admin chưa sẵn sàng. Kiểm tra kết nối và PIN.");
			return;
		}
		string target = (_targetCharOrUser ?? string.Empty).Trim();
		if (target.Length == 0 || target.Length > 64)
		{
			AdminX6Fail("Nhập đúng Tên TK (username) đang online.");
			return;
		}
		if (mask == 0 && (_buffAbsValue < 1 || _buffAbsValue > 160))
		{
			AdminX6Fail("Giá trị phải từ 1 đến 160; máy chủ kiểm tra giới hạn thật.");
			return;
		}
		AdminX6Request request = new AdminX6Request
		{
			actor = actor, target = target, mode = _levelMode, mask = mask,
			value = mask == 0 ? (int)_buffAbsValue : 0
		};
		string op = mask == 0 ? LevelModeLabel() + " " + request.value : "Cấp lại lượt: " + ResetNames[ResetIndex()];
		if ((mask & 1) != 0)
			op += "\nHang cũ của nhân vật (nếu có) sẽ được đóng; người đang trong hang được đưa ra trước khi cấp lượt. Không cấp lại quà cũ.";
		_adminX6Pending = request;
		GameCanvas.startYesNoDlg(target + ": " + op + ". Xác nhận?",
			new Command("Xác nhận", _listener, ACT_CONFIRM_LEVEL_RESET, request),
			new Command(mResources.CANCEL, _listener, ACT_CANCEL_LEVEL_RESET, request));
	}

	private static void SendConfirmedAdminX6(AdminX6Request request)
	{
		if (request == null || !global::System.Object.ReferenceEquals(_adminX6Pending, request))
		{
			AdminX6Fail("Yêu cầu đã hết hiệu lực.");
			return;
		}
		_adminX6Pending = null;
		if (!IsAdminX6Ready(request.actor))
		{
			AdminX6Fail("Đã đổi tab hoặc phiên Admin đã hết hiệu lực.");
			return;
		}
		bool sent = request.mask == 0
			? Service.gI().sendAdminLevelV1(request.target, request.mode, request.value)
			: Service.gI().sendAdminResetV1(request.target, request.mask);
		if (!sent)
		{
			AdminX6Fail("Chưa gửi được yêu cầu. Kiểm tra phiên Admin.");
			return;
		}
		_lastResultOk = false;
		_statusBanner = "Đã gửi; chờ máy chủ xác nhận.";
		SetDetailText(_statusBanner);
	}

	private static void SystemButtonRect(int x, int w, int i, out int bx, out int bw)
	{
		const int gap = 2;
		int count = SystemTitles.Length;
		int width = (w - gap * (count - 1)) / count;
		bx = x + i * (width + gap);
		bw = (i == count - 1) ? (x + w - bx) : width;
	}

	private static int LevelSwitchWidth(int w)
	{
		return global::System.Math.Max(24, global::System.Math.Min(60, w / 3));
	}

	private static void UpdateAdminReset(int vx, int y, int vw, int bottom)
	{
		if (IsTap(vx, y, vw, 18))
		{
			OpenInput("Nhập đúng Tên TK (username) đang online", _targetCharOrUser, TField.INPUT_TYPE_ANY, ACT_INPUT_TARGET);
			return;
		}
		y += 20;
		if (vw >= 190)
		{
			int w = (vw - 8) / 5;
			for (int i = 0; i < ResetMasks.Length; i++)
			{
				int x = vx + i * (w + 2);
				if (IsTap(x, y, i == 4 ? vx + vw - x : w, 17))
				{
					_resetMask = ResetMasks[i];
					return;
				}
			}
		}
		else if (IsTap(vx, y, vw, 17))
		{
			_resetMask = ResetMasks[(ResetIndex() + 1) % ResetMasks.Length];
			return;
		}
		y += 19;
		if (IsTap(vx, y, vw, 18))
		{
			ConfirmAdminX6(_resetMask);
			return;
		}
		if (bottom - y - 20 >= 18) UpdateLogScrollArea(vx, y + 20, vw, bottom - y - 20);
	}

	private static void PaintAdminReset(mGraphics g, int vx, int y, int vw, int bottom)
	{
		PaintFieldBox(g, "TK:", _targetCharOrUser, "Tên TK online", vx, y, vw, 18);
		y += 20;
		if (vw >= 190)
		{
			int w = (vw - 8) / 5;
			for (int i = 0; i < ResetMasks.Length; i++)
			{
				int x = vx + i * (w + 2);
				PaintOcdBtn(g, ResetNames[i], x, y, i == 4 ? vx + vw - x : w, 17, _resetMask == ResetMasks[i]);
			}
		}
		else
		{
			PaintOcdBtn(g, ResetNames[ResetIndex()] + " >", vx, y, vw, 17, true);
		}
		y += 19;
		PaintOcdBtn(g, "CẤP LƯỢT", vx, y, vw, 18, true);
		if (bottom - y - 20 >= 18) PaintLogArea(g, vx, y + 20, vw, bottom - y - 20);
	}

	public static void resetState()
	{
		_adminX6Pending = null;
		Char me = Char.getMyChar();
		if (me != null)
		{
			_pinRequired = me.adminPinRequired;
			_pinUnlocked = !_pinRequired || me.adminPinUnlocked;
			if (string.IsNullOrEmpty(_targetCharOrUser) && !string.IsNullOrEmpty(me.cName))
			{
				_targetCharOrUser = GameScr.stripVipPrefix(me.cName);
			}
			if (string.IsNullOrEmpty(_activateTargetsInput) && !string.IsNullOrEmpty(_targetCharOrUser))
			{
				_activateTargetsInput = _targetCharOrUser;
			}
		}
		_logScroll.clear();
		_whitelistScroll.clear();
		Service.gI().sendAdminStatusRequest();
		if (_selectedTab == 3 && (!_pinRequired || _pinUnlocked))
		{
			Service.gI().sendAdminMintWhitelist(0, string.Empty, string.Empty);
		}
		else if (_selectedTab == 4 && _sysSubMode == 3 && (!_pinRequired || _pinUnlocked))
		{
			Service.gI().sendAdminRaceOp(0, (sbyte)_raceTypeIdx, string.Empty, false);
		}
		else if (_selectedTab == 5 && (!_pinRequired || _pinUnlocked))
		{
			Service.gI().sendAdminAuctionList();
		}
	}

	public static void clear()
	{
		_adminX6Pending = null;
		_logScroll.clear();
		_whitelistScroll.clear();
	}

	// =========================================================================
	// NHẬN GÓI TIN ĐỒNG BỘ TỪ SERVER (CMD -124: FEATURE 6 & FEATURE 7)
	// =========================================================================
	public static void onCurrencyRoleSyncMessage(Message msg)
	{
		try
		{
			sbyte action = msg.reader().readByte();
			if (action == 1)
			{
				long coin = msg.reader().readLong();
				long coinGkk = msg.reader().readLong();
				long tongnap = msg.reader().readLong();
				bool isAdmin = msg.reader().readBoolean();
				bool canMintGkk = msg.reader().readBoolean();
				bool pinReq = false;
				bool pinUnl = true;
				if (msg.reader().available() > 0)
				{
					pinReq = msg.reader().readBoolean();
					pinUnl = msg.reader().readBoolean();
				}
				Char me = Char.getMyChar();
				if (me != null)
				{
					me.coin = coin;
					me.coinGKK = coinGkk;
					me.tongnap = tongnap;
					me.isAdmin = isAdmin;
					me.canMintGkk = canMintGkk;
					me.adminPinRequired = pinReq;
					me.adminPinUnlocked = pinUnl;
				}
				_pinRequired = pinReq;
				_pinUnlocked = !pinReq || pinUnl;
				if (!isAdmin && GameScr.isPaintAdminPanel)
				{
					GameScr.gI().resetButton();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println("AdminPanel.onCurrencyRoleSyncMessage: " + ex.Message);
		}
	}

	public static void onAdminMessage(Message msg)
	{
		try
		{
			sbyte sub = msg.reader().readByte();
			if (sub == 0) // SUB_STATUS
			{
				_pinRequired = msg.reader().readBoolean();
				_pinUnlocked = msg.reader().readBoolean();
				_onlineHumans = msg.reader().readInt();
				_onlineSessions = msg.reader().readInt();
				string summary = msg.reader().readUTF();
				Char me = Char.getMyChar();
				if (me != null)
				{
					me.adminPinRequired = _pinRequired;
					me.adminPinUnlocked = _pinUnlocked;
				}
				if (!string.IsNullOrEmpty(summary))
				{
					_statusBanner = summary;
				}
			}
			else if (sub == 1) // SUB_RESULT
			{
				bool ok = msg.reader().readBoolean();
				string shortMsg = msg.reader().readUTF();
				string detailLog = msg.reader().readUTF();
				_lastResultOk = ok;
				if (!string.IsNullOrEmpty(shortMsg))
				{
					_statusBanner = shortMsg;
					InfoMe.addInfo(shortMsg, 35, ok ? mFont.tahoma_7_yellow : mFont.tahoma_7_red);
				}
				SetDetailText(string.IsNullOrEmpty(detailLog) ? shortMsg : detailLog);
			}
			else if (sub == 2) // SUB_WHITELIST_LIST
			{
				_whitelistScanSummary = msg.reader().readUTF();
				int count = msg.reader().readShort();
				_whitelistEntries.Clear();
				List<WhitelistEntry> baseEntries = new List<WhitelistEntry>(count);
				for (int i = 0; i < count; i++)
				{
					WhitelistEntry e = new WhitelistEntry();
					e.username = msg.reader().readUTF();
					e.charName = msg.reader().readUTF();
					e.ownerNote = msg.reader().readUTF();
					e.coin = msg.reader().readLong();
					e.coinGkk = msg.reader().readLong();
					e.lastIp = msg.reader().readUTF();
					_whitelistEntries.Add(e);
					baseEntries.Add(e);
				}
				if (msg.reader().available() > 0)
				{
					int alertCount = msg.reader().readShort();
					for (int i = 0; i < alertCount; i++)
					{
						string aUser = msg.reader().readUTF();
						string aChars = msg.reader().readUTF();
						string aNote = msg.reader().readUTF();
						string aSummary = msg.reader().readUTF();
						WhitelistEntry matched = null;
						for (int j = 0; j < _whitelistEntries.Count; j++)
						{
							if (string.Equals(_whitelistEntries[j].username, aUser, StringComparison.OrdinalIgnoreCase))
							{
								matched = _whitelistEntries[j];
								break;
							}
						}
						if (matched != null)
						{
							matched.hasIpConflict = true;
							matched.conflictSummary = aSummary;
							PopulateConflictLines(matched, aSummary);
						}
						else
						{
							WhitelistEntry alertEntry = new WhitelistEntry();
							alertEntry.username = aUser;
							alertEntry.charName = aChars;
							alertEntry.ownerNote = aNote;
							alertEntry.hasIpConflict = true;
							alertEntry.conflictSummary = aSummary;
							PopulateConflictLines(alertEntry, aSummary);
							_whitelistEntries.Insert(0, alertEntry);
						}
					}
					if (msg.reader().available() > 0)
					{
						sbyte extVer = msg.reader().readByte();
						if (extVer == 2 && msg.reader().available() > 0)
						{
							int extCount = msg.reader().readShort();
							for (int i = 0; i < extCount; i++)
							{
								bool act = msg.reader().readBoolean();
								int ipCount = msg.reader().readShort();
								WhitelistEntry targetEntry = (i < baseEntries.Count) ? baseEntries[i] : null;
								if (targetEntry != null)
								{
									targetEntry.activated = act;
									targetEntry.ipList.Clear();
								}
								for (int k = 0; k < ipCount; k++)
								{
									string ip = msg.reader().readUTF();
									if (targetEntry != null && !string.IsNullOrEmpty(ip))
									{
										targetEntry.ipList.Add(ip);
									}
								}
							}
						}
					}
				}
				int conflictCount = 0;
				for (int i = 0; i < _whitelistEntries.Count; i++)
				{
					WhitelistEntry e = _whitelistEntries[i];
					if (e.ipList.Count == 0 && !string.IsNullOrEmpty(e.lastIp))
					{
						e.ipList.Add(e.lastIp);
					}
					if (e.hasIpConflict)
					{
						conflictCount++;
					}
				}
				_whitelistConflictCount = conflictCount;
				if (conflictCount > 0)
				{
					_lastResultOk = false;
					_statusBanner = "CẢNH BÁO ĐỎ: " + conflictCount + " ACC TRÙNG IP!";
				}
				_selectedWhitelistIdx = -1;
				_whitelistScroll.clear();
				SetDetailText(_whitelistScanSummary);
			}
			else if (sub == 3) // SUB_IP_CONFLICT_CONFIRM
			{
				_pendingForceTarget = msg.reader().readUTF();
				_pendingForceNote = msg.reader().readUTF();
				string warnText = msg.reader().readUTF();
				_lastResultOk = false;
				_statusBanner = "CẢNH BÁO TRÙNG IP ĐẶC QUYỀN!";
				SetDetailText(warnText);
				Command cmdForce = new Command("Ghi đè", _listener, ACT_CONFIRM_FORCE_WHITELIST, null);
				Command cmdNo = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
				GameCanvas.startYesNoDlg(warnText + "\n\nBạn vẫn muốn cấp quyền?", cmdForce, cmdNo);
			}
			else if (sub == 4) // SUB_RACE_STATE
			{
				int rType = msg.reader().readByte();
				if (rType < 0 || rType > 1) rType = 0;
				_raceSeasonId[rType] = msg.reader().readInt();
				_raceStatus[rType] = msg.reader().readByte();
				_raceTotalSlots[rType] = msg.reader().readInt();
				_raceClaimedCount[rType] = msg.reader().readInt();
				_raceBannerInput[rType] = msg.reader().readUTF() ?? string.Empty;
				_raceLoaded[rType] = true;
				bool ok = msg.reader().readBoolean();
				bool needForce = msg.reader().readBoolean();
				string shortMsg = msg.reader().readUTF();
				string detailLog = msg.reader().readUTF();
				_lastResultOk = ok;
				if (!string.IsNullOrEmpty(shortMsg))
				{
					_statusBanner = shortMsg;
					InfoMe.addInfo(shortMsg, 35, ok ? mFont.tahoma_7_yellow : mFont.tahoma_7_red);
				}
				SetDetailText(string.IsNullOrEmpty(detailLog) ? shortMsg : detailLog);
				if (needForce)
				{
					Command yes = new Command("Chốt sớm", _listener, ACT_CONFIRM_RACE_FORCE_LOCK, (sbyte)rType);
					Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
					GameCanvas.startYesNoDlg(shortMsg + "\n\nBạn vẫn muốn CƯỠNG BỨC CHỐT SỚM với danh sách hiện tại?", yes, no);
				}
			}
		}
		catch (Exception ex)
		{
			Out.println("AdminPanel.onAdminMessage: " + ex.Message);
		}
	}

	private static void PopulateConflictLines(WhitelistEntry entry, string rawSummary)
	{
		entry.conflictLines.Clear();
		if (string.IsNullOrEmpty(rawSummary))
		{
			return;
		}
		string normalized = rawSummary.Replace("\r\n", "\n").Replace('\r', '\n');
		string[] parts = normalized.IndexOf('\n') >= 0
			? normalized.Split('\n')
			: normalized.Split(new string[1] { " | " }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			string line = (parts[i] ?? string.Empty).Trim();
			if (!string.IsNullOrEmpty(line))
			{
				entry.conflictLines.Add(line);
			}
		}
	}

	private static void SetDetailText(string raw)
	{
		_detailRawText = raw ?? string.Empty;
		_detailWrapWidth = 0;
		if (string.IsNullOrEmpty(_detailRawText))
		{
			_detailLines = new string[0];
			_logScroll.clear();
			return;
		}
		int wrapW = System.Math.Max(110, GameScr.FRAME_L_W - 102);
		_detailWrapWidth = wrapW;
		_detailLines = mFont.tahoma_7_white.splitFontArray(_detailRawText, wrapW);
		_logScroll.clear();
	}

	private static void EnsureDetailWrappedForWidth(int boxWidth)
	{
		if (string.IsNullOrEmpty(_detailRawText))
		{
			return;
		}
		int wrapW = System.Math.Max(80, boxWidth - 12);
		if (_detailWrapWidth != wrapW)
		{
			_detailWrapWidth = wrapW;
			_detailLines = mFont.tahoma_7_white.splitFontArray(_detailRawText, wrapW);
		}
	}

	// =========================================================================
	// BỐ CỤC KHUNG BẢNG CHUẨN SIZE L (355 x 215 px) - 2 CỘT
	// =========================================================================
	private static void GetLayout(out int px, out int py, out int pw, out int ph,
	                              out int lx, out int ly, out int tabW, out int sepX,
	                              out int vx, out int vy, out int vw, out int vh)
	{
		px = GameScr.popupX;
		py = GameScr.popupY;
		pw = GameScr.popupW;
		ph = GameScr.popupH;
		tabW = pw < 220 ? global::System.Math.Max(26, pw / 3 - 8) : 72;
		lx = px + 6;
		ly = py + 14;
		sepX = lx + tabW + 5;
		vx = sepX + 5;
		vy = py + 14;
		vw = global::System.Math.Max(16, pw - (vx - px) - 6);
		vh = System.Math.Max(100, ph - 20);
	}

	public static void updateKey()
	{
		if (!GameScr.isPaintAdminPanel)
		{
			return;
		}
		if (Char.getMyChar() == null || !Char.getMyChar().isAdmin)
		{
			GameScr.gI().resetButton();
			return;
		}

		int px, py, pw, ph, lx, ly, tabW, sepX, vx, vy, vw, vh;
		GetLayout(out px, out py, out pw, out ph, out lx, out ly, out tabW, out sepX, out vx, out vy, out vw, out vh);

		// 1. Cột trái: 6 Tab điều hướng
		int tabStep = ph < 185 ? global::System.Math.Max(14, (ph - 43) / 6) : 24;
		int tabH = tabStep - 2;
		for (int i = 0; i < TAB_TITLES.Length; i++)
		{
			int ty = ly + i * tabStep;
			if (IsTap(lx, ty, tabW, tabH))
			{
				if (_selectedTab != i)
				{
					_selectedTab = i;
					_adminX6Pending = null;
					_logScroll.clear();
					if (_selectedTab == 3 && (!_pinRequired || _pinUnlocked))
					{
						Service.gI().sendAdminMintWhitelist(0, string.Empty, string.Empty);
					}
					else if (_selectedTab == 4 && _sysSubMode == 3 && (!_pinRequired || _pinUnlocked))
					{
						Service.gI().sendAdminRaceOp(0, (sbyte)_raceTypeIdx, string.Empty, false);
					}
					else if (_selectedTab == 5 && (!_pinRequired || _pinUnlocked))
					{
						Service.gI().sendAdminAuctionList();
					}
				}
				return;
			}
		}

		// 2. Nút Làm mới trạng thái góc trên phải trong khung
		if (IsTap(px + pw - 52, py + 14, 46, 16))
		{
			Service.gI().sendAdminStatusRequest();
			Service.gI().requestCurrencyRoleSync();
			if (_selectedTab == 3 && (!_pinRequired || _pinUnlocked))
			{
				string scanTarget = (_permSubMode == 1 && _mintShowLogView) ? _targetCharOrUser : string.Empty;
				Service.gI().sendAdminMintWhitelist(0, scanTarget, string.Empty);
			}
			else if (_selectedTab == 4 && _sysSubMode == 3 && (!_pinRequired || _pinUnlocked))
			{
				Service.gI().sendAdminRaceOp(0, (sbyte)_raceTypeIdx, string.Empty, false);
			}
			else if (_selectedTab == 5 && (!_pinRequired || _pinUnlocked))
			{
				Service.gI().sendAdminAuctionList();
			}
			return;
		}

		// 3. Nếu đang khóa Mã PIN Admin -> chỉ nhận nút mở khóa PIN
		if (_pinRequired && !_pinUnlocked)
		{
			int btnW = System.Math.Min(170, vw - 16);
			int btnX = vx + (vw - btnW) / 2;
			int btnY = vy + 78;
			if (IsTap(btnX, btnY, btnW, 26))
			{
				OpenInput("Nhập Mã PIN Quản trị viên", string.Empty, TField.INPUT_TYPE_PASSWORD, ACT_INPUT_PIN);
			}
			return;
		}

		// 4. Cột phải theo từng Tab
		switch (_selectedTab)
		{
			case 0:
				UpdateTabDeposit(vx, vy, vw, vh);
				break;
			case 1:
				UpdateTabBuff(vx, vy, vw, vh);
				break;
			case 2:
				UpdateTabSendItem(vx, vy, vw, vh);
				break;
			case 3:
				UpdateTabAccountPermissions(vx, vy, vw, vh);
				break;
			case 4:
				UpdateTabSystem(vx, vy, vw, vh);
				break;
			case 5:
				UpdateTabAuction(vx, vy, vw, vh);
				break;
		}
	}

	private static void UpdateTabDeposit(int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		if (IsTap(vx, y, vw, 22))
		{
			OpenInput("Nhập Tên TK (username) nhận Coin", _targetCharOrUser, TField.INPUT_TYPE_ANY, ACT_INPUT_TARGET);
			return;
		}
		y += 26;
		if (IsTap(vx, y, vw, 22))
		{
			OpenInput("Nhập Số Coin (1 .. 10.000.000.000.000)", _depositCoinAmount.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_DEPOSIT_COIN);
			return;
		}
		y += 25;
		// 4 nút cộng nhanh: +50K, +200K, +1Tr, Đặt lại
		int qGap = 3;
		int qW = (vw - qGap * 3) / 4;
		int[] presets = new int[4] { 50000, 200000, 1000000, 0 };
		for (int i = 0; i < 4; i++)
		{
			int qx = vx + i * (qW + qGap);
			if (IsTap(qx, y, qW, 18))
			{
				if (presets[i] == 0)
				{
					_depositCoinAmount = 0L;
				}
				else
				{
					long sum = _depositCoinAmount + presets[i];
					_depositCoinAmount = System.Math.Min(10000000000000L, sum);
				}
				return;
			}
		}
		y += 22;
		// Toggle cộng Tổng nạp
		if (IsTap(vx, y, vw, 20))
		{
			_depositAddTongNap = !_depositAddTongNap;
			return;
		}
		y += 24;
		// Nút thực thi Nạp Coin
		if (IsTap(vx, y, vw, 24))
		{
			if (string.IsNullOrEmpty(_targetCharOrUser))
			{
				InfoMe.addInfo("Vui lòng nhập Tên TK (username)!", 25, mFont.tahoma_7_red);
				return;
			}
			if (_depositCoinAmount <= 0)
			{
				InfoMe.addInfo("Số Coin phải lớn hơn 0!", 25, mFont.tahoma_7_red);
				return;
			}
			string msg = "Xác nhận nạp +" + NinjaUtil.numberToString(_depositCoinAmount.ToString())
				+ " Coin cho [" + _targetCharOrUser + "]"
				+ (_depositAddTongNap ? "\n(CÓ cộng vào Tổng Nạp & VIP)?" : "\n(KHÔNG cộng Tổng Nạp)?");
			Command yes = new Command("Nạp ngay", _listener, ACT_CONFIRM_DEPOSIT, null);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(msg, yes, no);
			return;
		}
		UpdateLogScrollArea(vx, y + 28, vw, System.Math.Max(24, vy + vh - (y + 28)));
	}

	private static void UpdateTabBuff(int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		if (IsTap(vx, y, vw, 21))
		{
			OpenInput(_buffTypeIdx == 4 ? "Nhập đúng Tên TK (username) đang online" : "Nhập Tên TK (username) cần Buff", _targetCharOrUser, TField.INPUT_TYPE_ANY, ACT_INPUT_TARGET);
			return;
		}
		y += 24;
		// On narrow displays the type button cycles through the same five kinds.
		int pGap = 2;
		int pW = (vw - pGap * 4) / 5;
		for (int i = 0; i < (vw < 125 ? 1 : 5); i++)
		{
			if (IsTap(vw < 125 ? vx : vx + i * (pW + pGap), y, vw < 125 ? vw : pW, 19))
			{
				_buffTypeIdx = vw < 125 ? (_buffTypeIdx + 1) % 5 : i;
				if (_buffTypeIdx == 4)
				{
					_buffIsSubtract = false;
					if (_buffAbsValue < 1 || _buffAbsValue > 160)
					{
						_buffAbsValue = 60;
					}
				}
				return;
			}
		}
		y += 23;
		// Level mode is independent of the positive amount; currency sign stays unchanged.
		int signW = (_buffTypeIdx == 4 || vw < 90) ? LevelSwitchWidth(vw) : 62;
		if (signW > 0 && IsTap(vx, y, signW, 21))
		{
			if (_buffTypeIdx == 4) _levelMode = (_levelMode + 1) % 3;
			else _buffIsSubtract = !_buffIsSubtract;
			return;
		}
		int valX = vx + (signW > 0 ? signW + 4 : 0);
		int valW = vw - (signW > 0 ? signW + 4 : 0);
		if (IsTap(valX, y, valW, 21))
		{
			string prompt = (_buffTypeIdx == 4)
				? (LevelModeLabel() + ": nhập số nguyên dương (1..160)")
				: ("Nhập số " + BUFF_TYPES[_buffTypeIdx] + " muốn " + (_buffIsSubtract ? "TRỪ" : "CỘNG"));
			OpenInput(prompt, _buffAbsValue.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_BUFF_VALUE);
			return;
		}
		y += 25;
		if (IsTap(vx, y, vw, 23))
		{
			if (string.IsNullOrEmpty(_targetCharOrUser))
			{
				InfoMe.addInfo("Vui lòng nhập Tên TK (username)!", 25, mFont.tahoma_7_red);
				return;
			}
			if (_buffAbsValue <= 0)
			{
				InfoMe.addInfo("Giá trị phải lớn hơn 0!", 25, mFont.tahoma_7_red);
				return;
			}
			if (_buffTypeIdx == 4)
			{
				ConfirmAdminX6(0);
				return;
			}
			sbyte serverBuffType = (sbyte)(_buffTypeIdx + 1);
			long signedVal = _buffIsSubtract ? -_buffAbsValue : _buffAbsValue;
			Service.gI().sendAdminBuffCurrencyOrLevel(_targetCharOrUser, serverBuffType, signedVal);
			return;
		}
		UpdateLogScrollArea(vx, y + 27, vw, System.Math.Max(24, vy + vh - (y + 27)));
	}

	private static void UpdateTabSendItem(int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		int halfGap = 4;
		int leftW = (vw - halfGap) * 58 / 100;
		int rightW = vw - halfGap - leftW;

		// Hàng 1: Tên TK + Item ID
		if (IsTap(vx, y, leftW, 21))
		{
			OpenInput("Nhập Tên TK (username) nhận vật phẩm (đang online)", _targetCharOrUser, TField.INPUT_TYPE_ANY, ACT_INPUT_TARGET);
			return;
		}
		if (IsTap(vx + leftW + halfGap, y, rightW, 21))
		{
			OpenInput("Nhập Item ID (VD: 1460 = Coin Phiếu)", _sendItemId.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_ITEM_ID);
			return;
		}
		y += 24;

		// Hàng 2: Số lượng + Cường hóa (+0..+16)
		int col3W = (vw - 6) / 3;
		if (IsTap(vx, y, col3W, 21))
		{
			OpenInput("Nhập Số lượng vật phẩm", _sendItemQty.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_ITEM_QTY);
			return;
		}
		if (IsTap(vx + col3W + 3, y, col3W, 21))
		{
			OpenInput("Nhập Cấp cường hóa (0 .. 16)", _sendItemUpgrade.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_ITEM_UPG);
			return;
		}
		if (IsTap(vx + (col3W + 3) * 2, y, vw - (col3W + 3) * 2, 21))
		{
			OpenInput("Nhập Hạn ngày (-1 = Vĩnh viễn, hoặc số ngày > 0)", _sendItemExpireDays.ToString(), TField.INPUT_TYPE_ANY, ACT_INPUT_ITEM_EXP);
			return;
		}
		y += 24;

		// Hàng 3: Nút Khoá/Không khoá + Gửi Vật Phẩm
		int lockW = 86;
		if (IsTap(vx, y, lockW, 23))
		{
			_sendItemIsLock = !_sendItemIsLock;
			return;
		}
		if (IsTap(vx + lockW + 4, y, vw - lockW - 4, 23))
		{
			if (string.IsNullOrEmpty(_targetCharOrUser))
			{
				InfoMe.addInfo("Vui lòng nhập Tên TK (username) nhận đồ!", 25, mFont.tahoma_7_red);
				return;
			}
			Service.gI().sendAdminSendItem(
				_targetCharOrUser,
				_sendItemId,
				_sendItemQty,
				(sbyte)System.Math.Max(0, System.Math.Min(16, _sendItemUpgrade)),
				_sendItemExpireDays,
				_sendItemIsLock);
			return;
		}
		UpdateLogScrollArea(vx, y + 27, vw, System.Math.Max(24, vy + vh - (y + 27)));
	}

	private static List<string> SplitBatchTargetsPreview(string raw)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(raw))
		{
			return list;
		}
		string trimmed = raw.Trim();
		if (trimmed.Length == 0)
		{
			return list;
		}
		string[] parts = trimmed.Split(new char[6] { ',', ';', '\n', '\r', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			string tok = parts[i].Trim();
			if (tok.Length == 0)
			{
				continue;
			}
			bool exists = false;
			for (int j = 0; j < list.Count; j++)
			{
				if (string.Equals(list[j], tok, StringComparison.OrdinalIgnoreCase))
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				list.Add(tok);
			}
		}
		return list;
	}

	private static string BuildBatchPreviewText(List<string> items)
	{
		if (items == null || items.Count == 0)
		{
			return string.Empty;
		}
		int maxShow = System.Math.Min(6, items.Count);
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		for (int i = 0; i < maxShow; i++)
		{
			if (i > 0)
			{
				sb.Append(", ");
			}
			sb.Append(items[i]);
		}
		if (items.Count > maxShow)
		{
			sb.Append(" ... (+").Append(items.Count - maxShow).Append(" TK nữa)");
		}
		return sb.ToString();
	}

	private static List<string> BuildWhitelistIpDisplayLines(WhitelistEntry e)
	{
		List<string> lines = new List<string>();
		if (e == null)
		{
			return lines;
		}
		List<string> shownConflictIps = new List<string>();
		if (e.hasIpConflict)
		{
			if (e.conflictLines.Count > 0)
			{
				for (int i = 0; i < e.conflictLines.Count; i++)
				{
					string cl = e.conflictLines[i];
					lines.Add("!" + cl);
					int colonIdx = cl.IndexOf(':');
					int arrowIdx = cl.IndexOf("<->", StringComparison.Ordinal);
					if (colonIdx >= 0 && arrowIdx > colonIdx)
					{
						string ipPart = cl.Substring(colonIdx + 1, arrowIdx - colonIdx - 1).Trim();
						if (!string.IsNullOrEmpty(ipPart) && !shownConflictIps.Contains(ipPart))
						{
							shownConflictIps.Add(ipPart);
						}
					}
				}
			}
			else if (!string.IsNullOrEmpty(e.conflictSummary))
			{
				lines.Add("!" + e.conflictSummary);
			}
		}
		for (int i = 0; i < e.ipList.Count; i++)
		{
			string ip = e.ipList[i];
			if (string.IsNullOrEmpty(ip) || shownConflictIps.Contains(ip))
			{
				continue;
			}
			lines.Add("-IP: " + ip);
		}
		if (lines.Count == 0)
		{
			if (!string.IsNullOrEmpty(e.lastIp))
			{
				lines.Add("-IP: " + e.lastIp);
			}
			else
			{
				lines.Add("-IP: (Chưa có)");
			}
		}
		return lines;
	}

	private static int GetWhitelistCardHeight(WhitelistEntry e)
	{
		List<string> ipLines = BuildWhitelistIpDisplayLines(e);
		int count = System.Math.Max(1, ipLines.Count);
		return 33 + count * 12 + 4;
	}

	private static int GetWhitelistTotalHeight()
	{
		int total = 0;
		for (int i = 0; i < _whitelistEntries.Count; i++)
		{
			total += GetWhitelistCardHeight(_whitelistEntries[i]) + 4;
		}
		return System.Math.Max(1, total);
	}

	private static void UpdateTabAccountPermissions(int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		int halfW = (vw - 4) / 2;
		if (IsTap(vx, y, halfW, 18))
		{
			if (_permSubMode != 0)
			{
				_permSubMode = 0;
				_logScroll.clear();
			}
			return;
		}
		if (IsTap(vx + halfW + 4, y, vw - halfW - 4, 18))
		{
			if (_permSubMode != 1)
			{
				_permSubMode = 1;
				_logScroll.clear();
				_whitelistScroll.clear();
				Service.gI().sendAdminMintWhitelist(0, string.Empty, string.Empty);
			}
			return;
		}
		y += 21;

		if (_permSubMode == 0)
		{
			UpdateSubTabAccountActivate(vx, y, vw, vy + vh);
		}
		else
		{
			UpdateSubTabMintWhitelist(vx, y, vw, vy + vh);
		}
	}

	private static void UpdateSubTabAccountActivate(int vx, int y, int vw, int bottom)
	{
		if (IsTap(vx, y, vw, 21))
		{
			OpenInput("Nhập 1 hoặc nhiều Tên TK (cách bằng dấu cách/phẩy; K.Tra hỗ trợ cả NV)", _activateTargetsInput, TField.INPUT_TYPE_ANY, ACT_INPUT_ACTIVATE_TARGETS, 1000);
			return;
		}
		y += 24;

		int btnW = (vw - 6) / 3;
		string rawInput = (_activateTargetsInput ?? string.Empty).Trim();
		if (IsTap(vx, y, btnW, 20)) // Kiểm Tra
		{
			if (string.IsNullOrEmpty(rawInput))
			{
				InfoMe.addInfo("Vui lòng nhập Tên TK hoặc Tên NV cần kiểm tra!", 25, mFont.tahoma_7_red);
				return;
			}
			Service.gI().sendAdminAccountActivation(0, rawInput);
			return;
		}
		if (IsTap(vx + btnW + 3, y, btnW, 20)) // Kích Hoạt
		{
			if (string.IsNullOrEmpty(rawInput))
			{
				InfoMe.addInfo("Vui lòng nhập Tên TK (username) cần kích hoạt!", 25, mFont.tahoma_7_red);
				return;
			}
			List<string> items = SplitBatchTargetsPreview(rawInput);
			if (items.Count > 50)
			{
				InfoMe.addInfo("Tối đa 50 tài khoản mỗi lượt kích hoạt!", 30, mFont.tahoma_7_red);
				return;
			}
			string confirmMsg = (items.Count <= 1)
				? ("Xác nhận KÍCH HOẠT tài khoản [" + rawInput + "]?")
				: ("Xác nhận KÍCH HOẠT hàng loạt " + items.Count + " tài khoản?\nDS: " + BuildBatchPreviewText(items));
			Command yes = new Command("Kích hoạt", _listener, ACT_CONFIRM_ACTIVATE_BATCH, rawInput);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(confirmMsg, yes, no);
			return;
		}
		if (IsTap(vx + (btnW + 3) * 2, y, vw - (btnW + 3) * 2, 20)) // Huỷ KH (+ thu hồi quyền Đúc)
		{
			if (string.IsNullOrEmpty(rawInput))
			{
				InfoMe.addInfo("Vui lòng nhập Tên TK (username) cần huỷ kích hoạt!", 25, mFont.tahoma_7_red);
				return;
			}
			List<string> items = SplitBatchTargetsPreview(rawInput);
			if (items.Count > 50)
			{
				InfoMe.addInfo("Tối đa 50 tài khoản mỗi lượt huỷ kích hoạt!", 30, mFont.tahoma_7_red);
				return;
			}
			string confirmMsg = (items.Count <= 1)
				? ("Xác nhận HUỶ KÍCH HOẠT [" + rawInput + "]?\n(Thu hồi luôn quyền Đúc GKK nếu có!)")
				: ("Xác nhận HUỶ KÍCH HOẠT " + items.Count + " tài khoản?\n(Thu hồi luôn quyền Đúc GKK nếu có!)\nDS: " + BuildBatchPreviewText(items));
			Command yes = new Command("Huỷ KH", _listener, ACT_CONFIRM_DEACTIVATE_BATCH, rawInput);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(confirmMsg, yes, no);
			return;
		}
		y += 23;

		UpdateLogScrollArea(vx, y, vw, System.Math.Max(24, bottom - y));
	}

	private static void UpdateSubTabMintWhitelist(int vx, int y, int vw, int bottom)
	{
		int gap = 4;
		int targetW = (vw - gap) * 44 / 100;
		int noteW = vw - gap - targetW;

		if (IsTap(vx, y, targetW, 20))
		{
			OpenInput("Nhập Tên TK (username) — 1 Người = 1 TK (Quét IP hỗ trợ cả NV)", _targetCharOrUser, TField.INPUT_TYPE_ANY, ACT_INPUT_TARGET);
			return;
		}
		if (IsTap(vx + targetW + gap, y, noteW, 20))
		{
			OpenInput("Ghi chú chủ sở hữu thật (Họ tên / Zalo / FB)", _mintOwnerNote, TField.INPUT_TYPE_ANY, ACT_INPUT_OWNER_NOTE);
			return;
		}
		y += 22;

		int bGap = 2;
		int b1W = (vw - bGap * 3) * 27 / 100;
		int b2W = (vw - bGap * 3) * 28 / 100;
		int b3W = (vw - bGap * 3) * 23 / 100;
		int b4W = vw - bGap * 3 - b1W - b2W - b3W;
		int x2 = vx + b1W + bGap;
		int x3 = x2 + b2W + bGap;
		int x4 = x3 + b3W + bGap;

		if (IsTap(vx, y, b1W, 19)) // Quét IP
		{
			_mintShowLogView = !string.IsNullOrEmpty((_targetCharOrUser ?? string.Empty).Trim());
			Service.gI().sendAdminMintWhitelist(0, _targetCharOrUser, string.Empty);
			return;
		}
		if (IsTap(x2, y, b2W, 19)) // Cấp Đúc (+ tự động kích hoạt TK)
		{
			if (string.IsNullOrEmpty(_targetCharOrUser))
			{
				InfoMe.addInfo("Nhập Tên TK (username) cần cấp quyền Đúc!", 25, mFont.tahoma_7_red);
				return;
			}
			if (string.IsNullOrEmpty(_mintOwnerNote))
			{
				InfoMe.addInfo("Nhập Ghi chú chủ thật (Tên/Zalo/FB)!", 25, mFont.tahoma_7_red);
				return;
			}
			_mintShowLogView = false;
			Service.gI().sendAdminMintWhitelist(1, _targetCharOrUser, _mintOwnerNote);
			return;
		}
		if (IsTap(x3, y, b3W, 19)) // Thu Hồi
		{
			if (string.IsNullOrEmpty(_targetCharOrUser))
			{
				InfoMe.addInfo("Chọn hoặc nhập Tên TK (username) cần thu hồi!", 25, mFont.tahoma_7_red);
				return;
			}
			_mintShowLogView = false;
			Service.gI().sendAdminMintWhitelist(2, _targetCharOrUser, string.Empty);
			return;
		}
		if (IsTap(x4, y, b4W, 19)) // Chuyển DS / Log
		{
			_mintShowLogView = !_mintShowLogView;
			_logScroll.clear();
			_whitelistScroll.clear();
			return;
		}
		y += 22;

		int listH = System.Math.Max(36, bottom - y);
		if (_mintShowLogView || _whitelistEntries.Count == 0)
		{
			UpdateLogScrollArea(vx, y, vw, listH);
			return;
		}

		int totalH = GetWhitelistTotalHeight();
		int revokeW = vw < 150 ? 34 : 44;
		int revokeX = vx + vw - revokeW - 6;
		_whitelistScroll.setStyle(totalH, 1, vx + 2, y + 2, vw - 4, listH - 4, true, 1);
		ScrollResult sr = _whitelistScroll.updateKey();
		_whitelistScroll.updatecm();
		if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && !sr.isDowning
			&& GameCanvas.isPointerHoldIn(vx, y, vw, listH)
			&& System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 6
			&& System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 6)
		{
			int relY = GameCanvas.py - (y + 2) + _whitelistScroll.cmy;
			int curY = 0;
			int clickedIdx = -1;
			int clickedCardTop = 0;
			for (int i = 0; i < _whitelistEntries.Count; i++)
			{
				int cardH = GetWhitelistCardHeight(_whitelistEntries[i]);
				if (relY >= curY && relY < curY + cardH)
				{
					clickedIdx = i;
					clickedCardTop = curY;
					break;
				}
				curY += cardH + 4;
			}
			if (clickedIdx >= 0 && clickedIdx < _whitelistEntries.Count)
			{
				WhitelistEntry picked = _whitelistEntries[clickedIdx];
				if (GameCanvas.px >= revokeX && GameCanvas.px <= revokeX + revokeW
					&& relY >= clickedCardTop + 2 && relY <= clickedCardTop + 19)
				{
					Sound.play(Sound.MBClick, 0.5f);
					_selectedWhitelistIdx = clickedIdx;
					_targetCharOrUser = picked.username;
					_mintOwnerNote = picked.ownerNote;
					Service.gI().sendAdminMintWhitelist(2, picked.username, string.Empty);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					return;
				}
				_selectedWhitelistIdx = clickedIdx;
				_targetCharOrUser = picked.username;
				_mintOwnerNote = picked.ownerNote;
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}
	}

	private static void UpdateTabSystem(int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		for (int i = 0; i < SystemTitles.Length; i++)
		{
			int bx, bw;
			SystemButtonRect(vx, vw, i, out bx, out bw);
			if (!IsTap(bx, y, bw, 18)) continue;
			_sysSubMode = i;
			_adminX6Pending = null;
			if (_sysSubMode == 3)
			{
				Service.gI().sendAdminRaceOp(0, (sbyte)_raceTypeIdx, string.Empty, false);
			}
			return;
		}
		y += 21;
		if (_sysSubMode == 2)
		{
			UpdateAdminReset(vx, y, vw, vy + vh);
			return;
		}
		if (_sysSubMode == 3)
		{
			UpdateAdminRace(vx, y, vw, vy + vh);
			return;
		}

		if (_sysSubMode == 0)
		{
			if (IsTap(vx, y, vw, 21))
			{
				OpenInput("Nhập Nội dung Thông báo SV hoặc Tên TK (username)", _broadcastOrTarget, TField.INPUT_TYPE_ANY, ACT_INPUT_SYS_TEXT);
				return;
			}
			y += 24;
			int bW = (vw - 6) / 3;
			// Hàng nút 1: Thông báo SV | Xem Online | Lưu Data
			if (IsTap(vx, y, bW, 20))
			{
				Service.gI().sendAdminSystemAccount(1, _broadcastOrTarget, string.Empty, 0, 0);
				return;
			}
			if (IsTap(vx + bW + 3, y, bW, 20))
			{
				Service.gI().sendAdminSystemAccount(2, string.Empty, string.Empty, 0, 0);
				return;
			}
			if (IsTap(vx + (bW + 3) * 2, y, vw - (bW + 3) * 2, 20))
			{
				Service.gI().sendAdminSystemAccount(6, string.Empty, string.Empty, 0, 0);
				return;
			}
			y += 23;
			// Hàng nút 2: Kick NV | Khoá Acc | Mở Khoá
			if (IsTap(vx, y, bW, 20))
			{
				string t = !string.IsNullOrEmpty(_broadcastOrTarget) ? _broadcastOrTarget : _targetCharOrUser;
				Service.gI().sendAdminSystemAccount(3, t, string.Empty, 0, 0);
				return;
			}
			if (IsTap(vx + bW + 3, y, bW, 20))
			{
				string t = !string.IsNullOrEmpty(_broadcastOrTarget) ? _broadcastOrTarget : _targetCharOrUser;
				if (string.IsNullOrEmpty(t))
				{
					InfoMe.addInfo("Nhập Tên TK (username) cần Khoá!", 25, mFont.tahoma_7_red);
					return;
				}
				Command yes = new Command("Khoá ngay", _listener, ACT_CONFIRM_LOCK_ACC, t);
				Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
				GameCanvas.startYesNoDlg("Xác nhận KHOÁ & Kick tài khoản [" + t + "]?", yes, no);
				return;
			}
			if (IsTap(vx + (bW + 3) * 2, y, vw - (bW + 3) * 2, 20))
			{
				string t = !string.IsNullOrEmpty(_broadcastOrTarget) ? _broadcastOrTarget : _targetCharOrUser;
				Service.gI().sendAdminSystemAccount(5, t, string.Empty, 0, 0);
				return;
			}
			UpdateLogScrollArea(vx, y + 23, vw, System.Math.Max(22, vy + vh - (y + 23)));
		}
		else
		{
			// SubMode 1: Tạo nhanh GiftCode cơ bản (có tuỳ chọn Công khai / Riêng tư)
			int cW = (vw - 4) / 2;
			if (IsTap(vx, y, cW, 20))
			{
				OpenInput("Nhập Mã GiftCode (4..15 ký tự chữ/số)", _gcCode, TField.INPUT_TYPE_ANY, ACT_INPUT_GC_CODE);
				return;
			}
			if (IsTap(vx + cW + 4, y, vw - cW - 4, 20))
			{
				OpenInput("Nhập Số lượt sử dụng tối đa", _gcMaxUses.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_GC_USES);
				return;
			}
			y += 22;
			if (IsTap(vx, y, cW, 20))
			{
				OpenInput("Nhập thưởng CoinGKK của GiftCode", _gcCoinGkk.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_GC_GKK);
				return;
			}
			if (IsTap(vx + cW + 4, y, vw - cW - 4, 20))
			{
				OpenInput("Nhập thưởng Lượng của GiftCode", _gcLuong.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_GC_LUONG);
				return;
			}
			y += 22;
			if (IsTap(vx, y, vw, 19))
			{
				_gcIsPublic = !_gcIsPublic;
				return;
			}
			y += 21;
			if (IsTap(vx, y, vw, 21))
			{
				Service.gI().sendAdminSystemAccount(7, _gcCode, _gcMaxUses.ToString(), _gcCoinGkk, _gcLuong, _gcIsPublic);
				return;
			}
			UpdateLogScrollArea(vx, y + 23, vw, System.Math.Max(20, vy + vh - (y + 23)));
		}
	}

	private static void UpdateTabAuction(int vx, int vy, int vw, int vh)
	{
		int y = vy + 17;
		int col3W = (vw - 6) / 3;
		// Hàng 1: Item ID | Số lượng | Cấp cộng (+0..+16)
		if (IsTap(vx, y, col3W, 18))
		{
			OpenInput("Nhập Item ID treo Đấu Giá (VD: 1460 = Coin Phiếu)", _aucItemId.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_ITEM_ID);
			return;
		}
		if (IsTap(vx + col3W + 3, y, col3W, 18))
		{
			OpenInput("Nhập Số lượng vật phẩm", _aucQty.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_QTY);
			return;
		}
		if (IsTap(vx + (col3W + 3) * 2, y, vw - (col3W + 3) * 2, 18))
		{
			OpenInput("Nhập Cấp cộng (+0 .. +16)", _aucUpgrade.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_UPG);
			return;
		}
		y += 20;

		// Hàng 2: Khoá/K.Khoá + 3 pill Loại tiền (Xu / Lượng / Coin)
		int lockW = 64;
		if (IsTap(vx, y, lockW, 17))
		{
			_aucIsLock = !_aucIsLock;
			return;
		}
		int curAreaX = vx + lockW + 4;
		int curAreaW = vw - lockW - 4;
		int curW = (curAreaW - 4) / 3;
		for (int i = 0; i < 3; i++)
		{
			int cx = curAreaX + i * (curW + 2);
			int cw = (i == 2) ? (curAreaX + curAreaW - cx) : curW;
			if (IsTap(cx, y, cw, 17))
			{
				_aucCurrencyType = (sbyte)i;
				return;
			}
		}
		y += 19;

		// Hàng 3: Giá khởi điểm | Bước giá
		int halfW = (vw - 4) / 2;
		if (IsTap(vx, y, halfW, 18))
		{
			OpenInput("Nhập Giá khởi điểm (" + AUCTION_CURRENCIES[_aucCurrencyType] + ")", _aucStartPrice.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_START);
			return;
		}
		if (IsTap(vx + halfW + 4, y, vw - halfW - 4, 18))
		{
			OpenInput("Nhập Bước giá (" + AUCTION_CURRENCIES[_aucCurrencyType] + ")", _aucStepPrice.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_STEP);
			return;
		}
		y += 20;

		// Hàng 4: Giá mua đứt (0 = tắt) | Thời lượng (phút)
		if (IsTap(vx, y, halfW, 18))
		{
			OpenInput("Nhập Giá mua đứt (0 = Không cho mua đứt, hoặc > Giá khởi điểm)", _aucBuyoutPrice.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_BUYOUT);
			return;
		}
		if (IsTap(vx + halfW + 4, y, vw - halfW - 4, 18))
		{
			OpenInput("Nhập Thời lượng đấu giá (phút, 1 .. 10080)", _aucDurationMin.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_MINUTES);
			return;
		}
		y += 20;

		// Hàng 5: Mở Đấu Giá | Chờ 19h30 | #ID | HUỶ
		int openW = (vw - 9) * 30 / 100;
		int queueW = (vw - 9) * 28 / 100;
		int cancelIdW = (vw - 9) * 22 / 100;
		int cancelBtnW = vw - 9 - openW - queueW - cancelIdW;
		int xQueue = vx + openW + 3;
		int xCancelId = xQueue + queueW + 3;
		int xCancelBtn = xCancelId + cancelIdW + 3;

		if (IsTap(vx, y, openW, 19))
		{
			if (_aucStartPrice <= 0 || _aucStepPrice <= 0)
			{
				InfoMe.addInfo("Giá khởi điểm và Bước giá phải > 0!", 30, mFont.tahoma_7_red);
				return;
			}
			if (_aucBuyoutPrice > 0 && _aucBuyoutPrice <= _aucStartPrice)
			{
				InfoMe.addInfo("Giá mua đứt phải bằng 0 (tắt) hoặc lớn hơn Giá khởi điểm!", 35, mFont.tahoma_7_red);
				return;
			}
			string unit = AUCTION_CURRENCIES[_aucCurrencyType];
			string confirmMsg = "Xác nhận MỞ ĐẤU GIÁ NGAY TOÀN SERVER?\n"
				+ "- Item ID: " + _aucItemId + " x" + _aucQty + " (+" + _aucUpgrade + ", " + (_aucIsLock ? "Khoá" : "K.Khoá") + ")\n"
				+ "- Tiền tệ: " + unit + " | K.Điểm: " + NinjaUtil.numberToString(_aucStartPrice.ToString()) + " | Bước: " + NinjaUtil.numberToString(_aucStepPrice.ToString()) + "\n"
				+ "- Mua đứt: " + (_aucBuyoutPrice > 0 ? (NinjaUtil.numberToString(_aucBuyoutPrice.ToString()) + " " + unit) : "Tắt")
				+ " | Thời lượng: " + _aucDurationMin + " phút";
			Command yes = new Command("Mở ngay", _listener, ACT_CONFIRM_CREATE_AUCTION, null);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(confirmMsg, yes, no);
			return;
		}
		if (IsTap(xQueue, y, queueW, 19))
		{
			if (_aucStartPrice <= 0 || _aucStepPrice <= 0)
			{
				InfoMe.addInfo("Giá khởi điểm và Bước giá phải > 0!", 30, mFont.tahoma_7_red);
				return;
			}
			if (_aucBuyoutPrice > 0 && _aucBuyoutPrice <= _aucStartPrice)
			{
				InfoMe.addInfo("Giá mua đứt phải bằng 0 (tắt) hoặc lớn hơn Giá khởi điểm!", 35, mFont.tahoma_7_red);
				return;
			}
			string unit = AUCTION_CURRENCIES[_aucCurrencyType];
			string confirmMsg = "Xác nhận ĐƯA VÀO HÀNG ĐỢI 19h30?\n"
				+ "- Item ID: " + _aucItemId + " x" + _aucQty + " (+" + _aucUpgrade + ", " + (_aucIsLock ? "Khoá" : "K.Khoá") + ")\n"
				+ "- Tiền tệ: " + unit + " | K.Điểm: " + NinjaUtil.numberToString(_aucStartPrice.ToString()) + " | Bước: " + NinjaUtil.numberToString(_aucStepPrice.ToString()) + "\n"
				+ "- Mua đứt: " + (_aucBuyoutPrice > 0 ? (NinjaUtil.numberToString(_aucBuyoutPrice.ToString()) + " " + unit) : "Tắt")
				+ "\n(Tự động lên sàn 19h30 – chốt cứng 19h59:00)";
			Command yes = new Command("Đưa vào Q", _listener, ACT_CONFIRM_ENQUEUE_AUCTION, null);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(confirmMsg, yes, no);
			return;
		}
		if (IsTap(xCancelId, y, cancelIdW, 19))
		{
			OpenInput("Nhập Mã #ID phiên Đấu Giá cần huỷ", _aucCancelId > 0 ? _aucCancelId.ToString() : string.Empty, TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_CANCEL_ID);
			return;
		}
		if (IsTap(xCancelBtn, y, cancelBtnW, 19))
		{
			if (_aucCancelId <= 0)
			{
				InfoMe.addInfo("Chạm ô #ID để nhập mã phiên cần huỷ trước!", 30, mFont.tahoma_7_red);
				return;
			}
			Command yes = new Command("Huỷ phiên", _listener, ACT_CONFIRM_CANCEL_AUCTION, null);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg("Xác nhận HUỶ phiên Đấu Giá #" + _aucCancelId + "?\n(Tự hoàn 100% tiền bid & hoàn vật phẩm/cọc nếu là phiên ký gửi)", yes, no);
			return;
		}
		y += 21;

		// Hàng 6: Queue ID | Lên | Xuống | Duyệt | Từ chối
		int qIdW = 54;
		int qUpW = 36;
		int qDownW = 46;
		int qApproveW = 50;
		int qRejectW = vw - 8 - qIdW - qUpW - qDownW - qApproveW;
		int xUp = vx + qIdW + 2;
		int xDown = xUp + qUpW + 2;
		int xApprove = xDown + qDownW + 2;
		int xReject = xApprove + qApproveW + 2;

		if (IsTap(vx, y, qIdW, 19))
		{
			OpenInput("Nhập Queue ID (Q#) cần thao tác", _aucQueueId > 0 ? _aucQueueId.ToString() : string.Empty, TField.INPUT_TYPE_NUMERIC, ACT_INPUT_AUC_QUEUE_ID);
			return;
		}
		if (IsTap(xUp, y, qUpW, 19))
		{
			if (_aucQueueId <= 0)
			{
				InfoMe.addInfo("Chạm ô Q# để nhập Queue ID trước!", 30, mFont.tahoma_7_red);
				return;
			}
			Service.gI().sendAdminAuctionQueueOp(_aucQueueId, 1);
			return;
		}
		if (IsTap(xDown, y, qDownW, 19))
		{
			if (_aucQueueId <= 0)
			{
				InfoMe.addInfo("Chạm ô Q# để nhập Queue ID trước!", 30, mFont.tahoma_7_red);
				return;
			}
			Service.gI().sendAdminAuctionQueueOp(_aucQueueId, 2);
			return;
		}
		if (IsTap(xApprove, y, qApproveW, 19))
		{
			if (_aucQueueId <= 0)
			{
				InfoMe.addInfo("Chạm ô Q# để nhập Queue ID trước!", 30, mFont.tahoma_7_red);
				return;
			}
			Service.gI().sendAdminAuctionQueueOp(_aucQueueId, 3);
			return;
		}
		if (IsTap(xReject, y, qRejectW, 19))
		{
			if (_aucQueueId <= 0)
			{
				InfoMe.addInfo("Chạm ô Q# để nhập Queue ID trước!", 30, mFont.tahoma_7_red);
				return;
			}
			Command yes = new Command("Từ chối", _listener, ACT_CONFIRM_REJECT_QUEUE, null);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg("Xác nhận TỪ CHỐI / XOÁ mục hàng đợi [Q#" + _aucQueueId + "]?\n(Nếu là ký gửi người chơi, hệ thống hoàn trả vật phẩm + 5.000 Lượng cọc)", yes, no);
			return;
		}

		UpdateLogScrollArea(vx, y + 21, vw, System.Math.Max(20, vy + vh - (y + 21)));
	}

	private static void UpdateLogScrollArea(int x, int y, int w, int h)
	{
		EnsureDetailWrappedForWidth(w);
		if (_detailLines != null && _detailLines.Length > 0 && h > 16)
		{
			_logScroll.setStyle(_detailLines.Length, 12, x, y, w, h, true, 1);
			_logScroll.updateKey();
			_logScroll.updatecm();
		}
	}

	// =========================================================================
	// VẼ GIAO DIỆN CHUẨN OCD SIZE L (355 x 215 px)
	// =========================================================================
	public static void paint(mGraphics g)
	{
		if (!GameScr.isPaintAdminPanel)
		{
			return;
		}

		int px, py, pw, ph, lx, ly, tabW, sepX, vx, vy, vw, vh;
		GetLayout(out px, out py, out pw, out ph, out lx, out ly, out tabW, out sepX, out vx, out vy, out vw, out vh);

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		GameScr.paintTitle2(g, "QUẢN TRỊ ADMIN", px + pw / 2, py);

		// Vách ngăn 2 cột chuẩn OCD 4-subpixel
		int[] sepColors = new int[4] { 4475471, 9672086, 11448241, 4940146 };
		for (int i = 0; i < sepColors.Length; i++)
		{
			g.setColor(sepColors[i]);
			g.fillRect1px(sepX, py + 2, 1, ph - 4, i);
		}

		// Cột trái: 6 Tab
		int tabStep = ph < 185 ? global::System.Math.Max(14, (ph - 43) / 6) : 24;
		int tabH = tabStep - 2;
		for (int i = 0; i < TAB_TITLES.Length; i++)
		{
			int ty = ly + i * tabStep;
			bool active = (_selectedTab == i);
			PaintOcdTabBtn(g, tabW < 48 ? TrimText(TAB_TITLES[i], tabW - 4) : TAB_TITLES[i], lx, ty, tabW, tabH, active);
		}

		// Góc dưới cột trái: trạng thái Online & PIN
		string pinTag = (!_pinRequired || _pinUnlocked) ? "PIN: Mở" : "PIN: Khóa";
		mFont pinFont = (!_pinRequired || _pinUnlocked) ? mFont.tahoma_7_green : mFont.tahoma_7_red;
		pinFont.drawString(g, pinTag, lx + tabW / 2, py + ph - 26, mFont.CENTER);
		mFont.tahoma_7_yellow.drawString(g, "ON: " + _onlineHumans, lx + tabW / 2, py + ph - 15, mFont.CENTER);

		// Header cột phải + Nút Làm mới
		PaintOcdBtn(g, "Tải lại", px + pw - 52, py + 14, 46, 15, false);
		mFont statusFont = _lastResultOk ? mFont.tahoma_7_yellow : mFont.tahoma_7_red;
		string headerClip = TrimText(_statusBanner, vw - 52);
		statusFont.drawString(g, headerClip, vx, vy + 2, 0);

		if (_pinRequired && !_pinUnlocked)
		{
			PaintPinGate(g, vx, vy + 20, vw, vh - 20);
			return;
		}

		switch (_selectedTab)
		{
			case 0:
				PaintTabDeposit(g, vx, vy, vw, vh);
				break;
			case 1:
				PaintTabBuff(g, vx, vy, vw, vh);
				break;
			case 2:
				PaintTabSendItem(g, vx, vy, vw, vh);
				break;
			case 3:
				PaintTabAccountPermissions(g, vx, vy, vw, vh);
				break;
			case 4:
				PaintTabSystem(g, vx, vy, vw, vh);
				break;
			case 5:
				PaintTabAuction(g, vx, vy, vw, vh);
				break;
		}
	}

	private static void PaintPinGate(mGraphics g, int x, int y, int w, int h)
	{
		g.fillRoundRectAlpha(x, y + 6, w, h - 12, 8, Paint.OBSIDIAN_SUB_BG, 0.94f);
		g.setColor(0xD6A84F);
		g.drawRoundRect(x, y + 6, w, h - 12, 8, 8);

		mFont.tahoma_7b_yellow.drawString(g, "BẢO MẬT QUẢN TRỊ 3 LỚP", x + w / 2, y + 22, mFont.CENTER);
		mFont.tahoma_7_white.drawString(g, "Phiên đăng nhập yêu cầu xác thực Mã PIN", x + w / 2, y + 36, mFont.CENTER);
		mFont.tahoma_7_grey.drawString(g, "trên Server trước khi thực thi lệnh Admin.", x + w / 2, y + 48, mFont.CENTER);

		int btnW = System.Math.Min(170, w - 16);
		int btnX = x + (w - btnW) / 2;
		PaintOcdBtn(g, "NHẬP MÃ PIN MỞ KHOÁ", btnX, y + 64, btnW, 26, true);
	}

	private static void PaintTabDeposit(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		PaintFieldBox(g, "Tên TK:", _targetCharOrUser, "Chạm nhập Tên TK (username)", vx, y, vw, 22);
		y += 26;
		PaintFieldBox(g, "Coin:", NinjaUtil.numberToString(_depositCoinAmount.ToString()), "Nhập số Coin", vx, y, vw, 22);
		y += 25;

		int qGap = 3;
		int qW = (vw - qGap * 3) / 4;
		string[] qLabels = new string[4] { "+50K", "+200K", "+1Tr", "Xoá 0" };
		for (int i = 0; i < 4; i++)
		{
			PaintOcdBtn(g, qLabels[i], vx + i * (qW + qGap), y, qW, 18, false);
		}
		y += 22;

		PaintToggleRow(g, "Cộng vào Tổng Nạp (tongnap & danh hiệu VIP)", _depositAddTongNap, vx, y, vw, 20);
		y += 24;

		PaintOcdBtn(g, "XÁC NHẬN NẠP COIN", vx, y, vw, 24, true);
		PaintLogArea(g, vx, y + 28, vw, System.Math.Max(24, vy + vh - (y + 28)));
	}

	private static void PaintTabBuff(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		PaintFieldBox(g, vw < 125 ? "TK:" : "Tên TK:", _targetCharOrUser, _buffTypeIdx == 4 ? "Tên TK online" : "Tên TK (username)", vx, y, vw, 21);
		y += 24;

		int pGap = 2;
		int pW = (vw - pGap * 4) / 5;
		if (vw < 125)
			PaintOcdBtn(g, TrimText(BUFF_TYPES[_buffTypeIdx] + " >", vw - 4), vx, y, vw, 19, true);
		else for (int i = 0; i < 5; i++)
		{
			PaintOcdBtn(g, BUFF_TYPES[i], vx + i * (pW + pGap), y, pW, 19, _buffTypeIdx == i);
		}
		y += 23;

		int signW = (_buffTypeIdx == 4 || vw < 90) ? LevelSwitchWidth(vw) : 62;
		if (signW > 0)
		{
			PaintOcdBtn(g, _buffTypeIdx == 4 ? LevelModeLabel() : (_buffIsSubtract ? "Trừ (-)" : "Cộng (+)"), vx, y, signW, 21, _buffTypeIdx == 4 || !_buffIsSubtract);
		}
		int valX = vx + (signW > 0 ? signW + 4 : 0);
		int valW = vw - (signW > 0 ? signW + 4 : 0);
		string valPrefix = (_buffTypeIdx == 4 || vw < 125) ? "Số:" : "Số lượng:";
		PaintFieldBox(g, valPrefix, NinjaUtil.numberToString(_buffAbsValue.ToString()), "Nhập số", valX, y, valW, 21);
		y += 25;

		string actionText = (_buffTypeIdx == 4)
			? (LevelModeLabel() + ": " + _buffAbsValue)
			: ((_buffIsSubtract ? "TRỪ " : "CỘNG ") + NinjaUtil.numberToString(_buffAbsValue.ToString()) + " " + BUFF_TYPES[_buffTypeIdx].ToUpper());
		PaintOcdBtn(g, TrimText(actionText, vw - 5), vx, y, vw, 23, true);
		PaintLogArea(g, vx, y + 27, vw, System.Math.Max(24, vy + vh - (y + 27)));
	}

	private static void PaintTabSendItem(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		int halfGap = 4;
		int leftW = (vw - halfGap) * 58 / 100;
		int rightW = vw - halfGap - leftW;

		PaintFieldBox(g, "TK:", _targetCharOrUser, "Tên TK online", vx, y, leftW, 21);
		PaintFieldBox(g, "ID:", _sendItemId.ToString(), "Item ID", vx + leftW + halfGap, y, rightW, 21);
		y += 24;

		int col3W = (vw - 6) / 3;
		PaintFieldBox(g, "SL:", _sendItemQty.ToString(), "1", vx, y, col3W, 21);
		PaintFieldBox(g, "Cấp:", "+" + _sendItemUpgrade, "+0", vx + col3W + 3, y, col3W, 21);
		string expText = (_sendItemExpireDays < 0) ? "V.Viễn" : (_sendItemExpireDays + "d");
		PaintFieldBox(g, "Hạn:", expText, "-1", vx + (col3W + 3) * 2, y, vw - (col3W + 3) * 2, 21);
		y += 24;

		int lockW = 86;
		PaintOcdBtn(g, _sendItemIsLock ? "[Khoá]" : "[K.Khoá]", vx, y, lockW, 23, !_sendItemIsLock);
		PaintOcdBtn(g, "GỬI ĐỒ CHUẨN GAMEKK", vx + lockW + 4, y, vw - lockW - 4, 23, true);
		PaintLogArea(g, vx, y + 27, vw, System.Math.Max(24, vy + vh - (y + 27)));
	}

	private static void PaintTabAccountPermissions(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		int halfW = (vw - 4) / 2;
		string sub0Label = vw < 150 ? "KH TK" : "Kích Hoạt TK";
		string sub1Label = _whitelistConflictCount > 0
			? ("Đúc GKK (!" + _whitelistConflictCount + ")")
			: "Đúc GKK";

		PaintOcdBtn(g, TrimText(sub0Label, halfW - 4), vx, y, halfW, 18, _permSubMode == 0);
		int rightX = vx + halfW + 4;
		int rightW = vw - halfW - 4;
		if (_whitelistConflictCount > 0 && _permSubMode != 1)
		{
			g.fillRoundRectAlpha(rightX, y, rightW, 18, 6, 0x5C151B, 0.96f);
			g.setColor(0xFF4D4F);
			g.drawRoundRect(rightX, y, rightW, 18, 6, 6);
			mFont.tahoma_7b_red.drawStringVCenter(g, TrimText(sub1Label, rightW - 4), rightX + rightW / 2, y, 18, mFont.CENTER);
		}
		else
		{
			PaintOcdBtn(g, TrimText(sub1Label, rightW - 4), rightX, y, rightW, 18, _permSubMode == 1);
		}
		y += 21;

		if (_permSubMode == 0)
		{
			PaintSubTabAccountActivate(g, vx, y, vw, vy + vh);
		}
		else
		{
			PaintSubTabMintWhitelist(g, vx, y, vw, vy + vh);
		}
	}

	private static void PaintSubTabAccountActivate(mGraphics g, int vx, int y, int vw, int bottom)
	{
		PaintFieldBox(g, "Tên TK:", _activateTargetsInput, "tk1 tk2 hoặc tk1,tk2...", vx, y, vw, 21);
		y += 24;

		int btnW = (vw - 6) / 3;
		PaintOcdBtn(g, vw < 160 ? "K.Tra" : "Kiểm Tra", vx, y, btnW, 20, false);
		PaintOcdBtn(g, vw < 160 ? "Kích" : "Kích Hoạt", vx + btnW + 3, y, btnW, 20, true);
		int cancelX = vx + (btnW + 3) * 2;
		int cancelW = vw - (btnW + 3) * 2;
		bool heldCancel = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(cancelX, y, cancelW, 20);
		g.fillRoundRectAlpha(cancelX, y, cancelW, 20, 6, heldCancel ? 0x6E161D : 0x8C1D24, 0.96f);
		g.setColor(0xFF7875);
		g.drawRoundRect(cancelX, y, cancelW, 20, 6, 6);
		mFont.tahoma_7b_white.drawStringVCenter(g, "Huỷ KH", cancelX + cancelW / 2, y, 20, mFont.CENTER);
		y += 23;

		PaintLogArea(g, vx, y, vw, System.Math.Max(24, bottom - y));
	}

	private static void PaintSubTabMintWhitelist(mGraphics g, int vx, int y, int vw, int bottom)
	{
		int gap = 4;
		int targetW = (vw - gap) * 44 / 100;
		int noteW = vw - gap - targetW;

		PaintFieldBox(g, "TK:", _targetCharOrUser, "Tên TK", vx, y, targetW, 20);
		PaintFieldBox(g, "Chủ:", _mintOwnerNote, "Tên/Zalo/FB", vx + targetW + gap, y, noteW, 20);
		y += 22;

		int bGap = 2;
		int b1W = (vw - bGap * 3) * 27 / 100;
		int b2W = (vw - bGap * 3) * 28 / 100;
		int b3W = (vw - bGap * 3) * 23 / 100;
		int b4W = vw - bGap * 3 - b1W - b2W - b3W;
		int x2 = vx + b1W + bGap;
		int x3 = x2 + b2W + bGap;
		int x4 = x3 + b3W + bGap;

		bool compact = vw < 190;
		PaintOcdBtn(g, compact ? "Quét" : "Quét IP", vx, y, b1W, 19, false);
		PaintOcdBtn(g, compact ? "Cấp" : "Cấp Đúc", x2, y, b2W, 19, true);
		PaintOcdBtn(g, compact ? "Thu" : "Thu Hồi", x3, y, b3W, 19, false);
		PaintOcdBtn(g, _mintShowLogView ? (compact ? "DS" : "DS Đúc") : (compact ? "Log" : "Xem Log"), x4, y, b4W, 19, _mintShowLogView);
		y += 22;

		int listH = System.Math.Max(36, bottom - y);
		if (_mintShowLogView || _whitelistEntries.Count == 0)
		{
			PaintLogArea(g, vx, y, vw, listH);
			return;
		}

		g.fillRoundRectAlpha(vx, y, vw, listH, 6, Paint.OBSIDIAN_SUB_BG, 0.94f);
		g.setColor(0x4D5B74);
		g.drawRoundRect(vx, y, vw, listH, 6, 6);

		int totalH = GetWhitelistTotalHeight();
		int revokeW = vw < 150 ? 34 : 44;
		int revokeH = 15;
		int revokeX = vx + vw - revokeW - 6;
		int headerMaxW = System.Math.Max(40, vw - revokeW - 18);
		int fullLineMaxW = System.Math.Max(60, vw - 14);

		_whitelistScroll.setStyle(totalH, 1, vx + 2, y + 2, vw - 4, listH - 4, true, 1);
		_whitelistScroll.setClip(g, vx + 2, y + 2, vw - 4, listH - 4);
		int curY = y + 2;
		for (int i = 0; i < _whitelistEntries.Count; i++)
		{
			WhitelistEntry e = _whitelistEntries[i];
			List<string> ipLines = BuildWhitelistIpDisplayLines(e);
			int cardH = 33 + System.Math.Max(1, ipLines.Count) * 12 + 4;
			int ry = curY;
			bool sel = (i == _selectedWhitelistIdx || (!string.IsNullOrEmpty(_targetCharOrUser) && string.Equals(e.username, _targetCharOrUser, StringComparison.OrdinalIgnoreCase)));

			if (e.hasIpConflict)
			{
				g.fillRoundRectAlpha(vx + 3, ry, vw - 6, cardH, 4, 0x4A1218, 0.96f);
				g.setColor(0xFF4D4F);
				g.drawRoundRect(vx + 3, ry, vw - 6, cardH, 4, 4);

				string header = "[TRÙNG IP] TK: " + e.username + " | NV: " + e.charName;
				if (!string.IsNullOrEmpty(e.ownerNote))
				{
					header += " - " + e.ownerNote;
				}
				mFont.tahoma_7b_red.drawString(g, TrimText(header, headerMaxW), vx + 6, ry + 4, 0);

				g.fillRoundRectAlpha(revokeX, ry + 3, revokeW, revokeH, 4, 0xA61D24, 0.98f);
				g.setColor(0xFF7875);
				g.drawRoundRect(revokeX, ry + 3, revokeW, revokeH, 4, 4);
				mFont.tahoma_7b_white.drawStringVCenter(g, vw < 150 ? "Huỷ" : "Thu hồi", revokeX + revokeW / 2, ry + 3, revokeH, mFont.CENTER);
			}
			else
			{
				g.fillRoundRectAlpha(vx + 3, ry, vw - 6, cardH, 4, sel ? 0x4A3214 : Paint.OBSIDIAN_HEADER_BG, 0.92f);
				g.setColor(sel ? 0xE8BC58 : 0x3A4A63);
				g.drawRoundRect(vx + 3, ry, vw - 6, cardH, 4, 4);

				string header = (i + 1) + ". TK: " + e.username + " | NV: " + e.charName;
				if (!string.IsNullOrEmpty(e.ownerNote))
				{
					header += " - " + e.ownerNote;
				}
				mFont.tahoma_7b_yellow.drawString(g, TrimText(header, headerMaxW), vx + 6, ry + 4, 0);
				PaintOcdBtn(g, vw < 150 ? "Huỷ" : "Thu hồi", revokeX, ry + 3, revokeW, revokeH, false);
			}

			string meta = (e.activated ? "KH: Đã KH" : "KH: Chưa KH")
				+ " | GKK: " + NinjaUtil.numberToString(e.coinGkk.ToString())
				+ " | Coin: " + NinjaUtil.numberToString(e.coin.ToString());
			(e.activated ? mFont.tahoma_7_grey : mFont.tahoma_7_yellow).drawString(g, TrimText(meta, fullLineMaxW), vx + 6, ry + 20, 0);

			for (int k = 0; k < ipLines.Count; k++)
			{
				string rawLine = ipLines[k];
				bool isConflict = rawLine.Length > 0 && rawLine[0] == '!';
				string disp = (isConflict ? "! " : "- ") + (rawLine.Length > 1 ? rawLine.Substring(1) : rawLine);
				mFont ipFont = isConflict ? mFont.tahoma_7_red : mFont.tahoma_7_white;
				ipFont.drawString(g, TrimText(disp, fullLineMaxW), vx + 6, ry + 33 + k * 12, 0);
			}

			curY += cardH + 4;
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintTabSystem(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int y = vy + 18;
		for (int i = 0; i < SystemTitles.Length; i++)
		{
			int bx, bw;
			SystemButtonRect(vx, vw, i, out bx, out bw);
			string label = bw < 36
				? (i == 0 ? "TK" : (i == 1 ? "GC" : (i == 2 ? "RS" : "Top")))
				: SystemTitles[i];
			PaintOcdBtn(g, label, bx, y, bw, 18, _sysSubMode == i);
		}
		y += 21;
		if (_sysSubMode == 2)
		{
			PaintAdminReset(g, vx, y, vw, vy + vh);
			return;
		}
		if (_sysSubMode == 3)
		{
			PaintAdminRace(g, vx, y, vw, vy + vh);
			return;
		}

		if (_sysSubMode == 0)
		{
			PaintFieldBox(g, "TK / TB:", _broadcastOrTarget, "Tên TK (username) hoặc Nội dung TB", vx, y, vw, 21);
			y += 24;
			int bW = (vw - 6) / 3;
			PaintOcdBtn(g, "Thông Báo SV", vx, y, bW, 20, true);
			PaintOcdBtn(g, "Xem Online", vx + bW + 3, y, bW, 20, false);
			PaintOcdBtn(g, "Lưu Data", vx + (bW + 3) * 2, y, vw - (bW + 3) * 2, 20, true);
			y += 23;
			PaintOcdBtn(g, "Kick TK", vx, y, bW, 20, false);
			PaintOcdBtn(g, "Khoá TK", vx + bW + 3, y, bW, 20, false);
			PaintOcdBtn(g, "Mở Khoá", vx + (bW + 3) * 2, y, vw - (bW + 3) * 2, 20, false);
			PaintLogArea(g, vx, y + 23, vw, System.Math.Max(22, vy + vh - (y + 23)));
		}
		else
		{
			int cW = (vw - 4) / 2;
			PaintFieldBox(g, "Mã:", _gcCode, "GAMEKK", vx, y, cW, 20);
			PaintFieldBox(g, "Lượt:", _gcMaxUses.ToString(), "100", vx + cW + 4, y, vw - cW - 4, 20);
			y += 22;
			PaintFieldBox(g, "GKK:", NinjaUtil.numberToString(_gcCoinGkk.ToString()), "0", vx, y, cW, 20);
			PaintFieldBox(g, "Lượng:", NinjaUtil.numberToString(_gcLuong.ToString()), "0", vx + cW + 4, y, vw - cW - 4, 20);
			y += 22;
			string visLabel = _gcIsPublic ? "Công khai (hiển thị ở Phúc Lợi -> GiftCode)" : "Riêng tư (ẩn, chỉ nhập mã trực tiếp)";
			PaintToggleRow(g, visLabel, _gcIsPublic, vx, y, vw, 19);
			y += 21;
			PaintOcdBtn(g, "TẠO NHANH GIFTCODE", vx, y, vw, 21, true);
			PaintLogArea(g, vx, y + 23, vw, System.Math.Max(20, vy + vh - (y + 23)));
		}
	}

	private static void PaintAdminRace(mGraphics g, int vx, int y, int vw, int bottom)
	{
		int halfW = (vw - 4) / 2;
		PaintOcdBtn(g, "Top Level", vx, y, halfW, 17, _raceTypeIdx == 0);
		PaintOcdBtn(g, "Top Dame", vx + halfW + 4, y, vw - halfW - 4, 17, _raceTypeIdx == 1);
		y += 19;

		int r = _raceTypeIdx;
		string stName = (_raceStatus[r] == 1) ? "Đã chốt" : ((_raceStatus[r] == 2) ? "Đã đóng" : "Đang đua");
		int cap = (r == 0) ? 10 : 18;
		string countText = (_raceStatus[r] == 0)
			? ("Live: " + _raceTotalSlots[r] + "/" + cap)
			: ("Nhận: " + _raceClaimedCount[r] + "/" + _raceTotalSlots[r]);
		string statusLine = _raceLoaded[r]
			? ("Mùa " + _raceSeasonId[r] + " | " + stName + " | " + countText)
			: "Bấm [Xem DS] để tải trạng thái Đua Top...";
		g.fillRoundRectAlpha(vx, y, vw, 15, 4, Paint.OBSIDIAN_SLOT_BG, 0.94f);
		g.setColor(_raceStatus[r] == 1 ? 0xD8AD52 : 0x41526B);
		g.drawRoundRect(vx, y, vw, 15, 4, 4);
		(_raceStatus[r] == 1 ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white)
			.drawStringVCenter(g, PhucLoi.TrimText(statusLine, vw - 8), vx + vw / 2, y, 15, mFont.CENTER);
		y += 17;

		int saveW = 40;
		PaintFieldBox(g, "TB:", _raceBannerInput[r], "Banner mặc định", vx, y, vw - saveW - 3, 18);
		PaintOcdBtn(g, "Lưu", vx + vw - saveW, y, saveW, 18, false);
		y += 20;

		int b1W = (vw - 6) * 30 / 100;
		int b2W = (vw - 6) * 38 / 100;
		int b3W = vw - 6 - b1W - b2W;
		PaintOcdBtn(g, "Xem DS", vx, y, b1W, 18, false);
		PaintOcdBtn(g, "Chốt & Mở", vx + b1W + 3, y, b2W, 18, _raceStatus[r] == 0);
		PaintOcdBtn(g, "Hoàn tác", vx + b1W + b2W + 6, y, b3W, 18, _raceStatus[r] == 1 && _raceClaimedCount[r] == 0);
		y += 20;

		PaintOcdBtn(g, "Đóng SK", vx, y, halfW, 18, _raceStatus[r] != 2);
		PaintOcdBtn(g, "Mở Mùa Mới", vx + halfW + 4, y, vw - halfW - 4, 18, _raceStatus[r] == 2);
		y += 20;

		if (bottom - y >= 18)
		{
			PaintLogArea(g, vx, y, vw, bottom - y);
		}
	}

	private static void UpdateAdminRace(int vx, int y, int vw, int bottom)
	{
		int halfW = (vw - 4) / 2;
		if (IsTap(vx, y, halfW, 17))
		{
			if (_raceTypeIdx != 0)
			{
				_raceTypeIdx = 0;
				_logScroll.clear();
			}
			Service.gI().sendAdminRaceOp(0, 0, string.Empty, false);
			return;
		}
		if (IsTap(vx + halfW + 4, y, vw - halfW - 4, 17))
		{
			if (_raceTypeIdx != 1)
			{
				_raceTypeIdx = 1;
				_logScroll.clear();
			}
			Service.gI().sendAdminRaceOp(0, 1, string.Empty, false);
			return;
		}
		y += 19 + 17;

		int r = _raceTypeIdx;
		string raceName = (r == 0) ? "Đua Top Level 160" : "Đua Top Dame 6 Phái";
		int saveW = 40;
		if (IsTap(vx, y, vw - saveW - 3, 18))
		{
			OpenInput("Nhập dòng Banner cho " + raceName + " (để trống = mặc định)", _raceBannerInput[r], TField.INPUT_TYPE_ANY, ACT_INPUT_RACE_BANNER);
			return;
		}
		if (IsTap(vx + vw - saveW, y, saveW, 18))
		{
			Service.gI().sendAdminRaceOp(5, (sbyte)r, _raceBannerInput[r], false);
			return;
		}
		y += 20;

		int b1W = (vw - 6) * 30 / 100;
		int b2W = (vw - 6) * 38 / 100;
		int b3W = vw - 6 - b1W - b2W;
		if (IsTap(vx, y, b1W, 18))
		{
			Service.gI().sendAdminRaceOp(0, (sbyte)r, string.Empty, false);
			return;
		}
		if (IsTap(vx + b1W + 3, y, b2W, 18))
		{
			Command yes = new Command("Chốt & Mở", _listener, ACT_CONFIRM_RACE_LOCK, (sbyte)r);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(
				"Xác nhận CHỐT TOP & MỞ NHẬN cho " + raceName + " (Mùa " + _raceSeasonId[r] + ")?\n"
					+ "Hệ thống sẽ đóng đinh danh sách đạt giải và thông báo toàn máy chủ.",
				yes, no);
			return;
		}
		if (IsTap(vx + b1W + b2W + 6, y, b3W, 18))
		{
			Command yes = new Command("Hoàn tác", _listener, ACT_CONFIRM_RACE_UNDO, (sbyte)r);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(
				"Xác nhận HOÀN TÁC CHỐT " + raceName + " về trạng thái [Đang đua]?\n"
					+ "(Chỉ thực hiện được khi chưa có nhân vật nào bấm Nhận thưởng)",
				yes, no);
			return;
		}
		y += 20;

		if (IsTap(vx, y, halfW, 18))
		{
			Command yes = new Command("Đóng SK", _listener, ACT_CONFIRM_RACE_CLOSE, (sbyte)r);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(
				"Xác nhận ĐÓNG sự kiện " + raceName + " (Mùa " + _raceSeasonId[r] + ")?\n"
					+ "Đã nhận: " + _raceClaimedCount[r] + "/" + _raceTotalSlots[r] + ". Sau khi đóng không thể bấm Nhận nữa.",
				yes, no);
			return;
		}
		if (IsTap(vx + halfW + 4, y, vw - halfW - 4, 18))
		{
			int unclaimed = System.Math.Max(0, _raceTotalSlots[r] - _raceClaimedCount[r]);
			string warn = (_raceStatus[r] != 0 && unclaimed > 0)
				? ("\nCẢNH BÁO: Mùa hiện tại còn " + unclaimed + " suất CHƯA NHẬN quà!")
				: string.Empty;
			Command yes = new Command("Mở mùa mới", _listener, ACT_CONFIRM_RACE_NEW_SEASON, (sbyte)r);
			Command no = new Command(mResources.CANCEL, GameCanvas.gI(), 8882, null);
			GameCanvas.startYesNoDlg(
				"Xác nhận MỞ MÙA MỚI (Mùa " + (_raceSeasonId[r] + 1) + ") cho " + raceName + "?" + warn,
				yes, no);
			return;
		}
		y += 20;

		if (bottom - y >= 18)
		{
			UpdateLogScrollArea(vx, y, vw, bottom - y);
		}
	}

	private static void PaintTabAuction(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int y = vy + 17;
		int col3W = (vw - 6) / 3;
		PaintFieldBox(g, "ID:", _aucItemId.ToString(), "Item ID", vx, y, col3W, 18);
		PaintFieldBox(g, "SL:", _aucQty.ToString(), "1", vx + col3W + 3, y, col3W, 18);
		PaintFieldBox(g, "Cấp:", "+" + _aucUpgrade, "+0", vx + (col3W + 3) * 2, y, vw - (col3W + 3) * 2, 18);
		y += 20;

		int lockW = 64;
		PaintOcdBtn(g, _aucIsLock ? "[Khoá]" : "[K.Khoá]", vx, y, lockW, 17, !_aucIsLock);
		int curAreaX = vx + lockW + 4;
		int curAreaW = vw - lockW - 4;
		int curW = (curAreaW - 4) / 3;
		for (int i = 0; i < 3; i++)
		{
			int cx = curAreaX + i * (curW + 2);
			int cw = (i == 2) ? (curAreaX + curAreaW - cx) : curW;
			PaintOcdBtn(g, AUCTION_CURRENCIES[i], cx, y, cw, 17, _aucCurrencyType == i);
		}
		y += 19;

		int halfW = (vw - 4) / 2;
		PaintFieldBox(g, "K.Điểm:", NinjaUtil.numberToString(_aucStartPrice.ToString()), "50.000", vx, y, halfW, 18);
		PaintFieldBox(g, "Bước:", NinjaUtil.numberToString(_aucStepPrice.ToString()), "10.000", vx + halfW + 4, y, vw - halfW - 4, 18);
		y += 20;

		string buyText = _aucBuyoutPrice <= 0 ? "Tắt (0)" : NinjaUtil.numberToString(_aucBuyoutPrice.ToString());
		PaintFieldBox(g, "Đứt:", buyText, "0=Tắt", vx, y, halfW, 18);
		PaintFieldBox(g, "Phút:", _aucDurationMin + "p", "60p", vx + halfW + 4, y, vw - halfW - 4, 18);
		y += 20;

		// Hàng 5: Mở Đấu Giá | Chờ 19h30 | #ID | HUỶ
		int openW = (vw - 9) * 30 / 100;
		int queueW = (vw - 9) * 28 / 100;
		int cancelIdW = (vw - 9) * 22 / 100;
		int cancelBtnW = vw - 9 - openW - queueW - cancelIdW;
		int xQueue = vx + openW + 3;
		int xCancelId = xQueue + queueW + 3;
		int xCancelBtn = xCancelId + cancelIdW + 3;

		PaintOcdBtn(g, "Mở Đấu Giá", vx, y, openW, 19, true);
		PaintOcdBtn(g, "Chờ 19h30", xQueue, y, queueW, 19, true);
		PaintFieldBox(g, "#", _aucCancelId > 0 ? _aucCancelId.ToString() : string.Empty, "ID", xCancelId, y, cancelIdW, 19);
		PaintOcdBtn(g, "HUỶ", xCancelBtn, y, cancelBtnW, 19, false);
		y += 21;

		// Hàng 6: Queue ID | Lên | Xuống | Duyệt | Từ chối
		int qIdW = 54;
		int qUpW = 36;
		int qDownW = 46;
		int qApproveW = 50;
		int qRejectW = vw - 8 - qIdW - qUpW - qDownW - qApproveW;
		int xUp = vx + qIdW + 2;
		int xDown = xUp + qUpW + 2;
		int xApprove = xDown + qDownW + 2;
		int xReject = xApprove + qApproveW + 2;

		PaintFieldBox(g, "Q#", _aucQueueId > 0 ? _aucQueueId.ToString() : string.Empty, "ID", vx, y, qIdW, 19);
		PaintOcdBtn(g, "Lên", xUp, y, qUpW, 19, false);
		PaintOcdBtn(g, "Xuống", xDown, y, qDownW, 19, false);
		PaintOcdBtn(g, "Duyệt", xApprove, y, qApproveW, 19, true);
		PaintOcdBtn(g, "Từ chối", xReject, y, qRejectW, 19, false);

		PaintLogArea(g, vx, y + 21, vw, System.Math.Max(20, vy + vh - (y + 21)));
	}

	private static void PaintLogArea(mGraphics g, int x, int y, int w, int h)
	{
		if (h < 16)
		{
			return;
		}
		EnsureDetailWrappedForWidth(w);
		g.fillRoundRectAlpha(x, y, w, h, 6, Paint.OBSIDIAN_SLOT_BG, 0.94f);
		g.setColor(0x3B4961);
		g.drawRoundRect(x, y, w, h, 6, 6);
		if (_detailLines == null || _detailLines.Length == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Nhật ký kết quả thực thi hiển thị tại đây.", x + w / 2, y, h, mFont.CENTER);
			return;
		}
		_logScroll.setStyle(_detailLines.Length, 12, x + 3, y + 2, w - 6, h - 4, true, 1);
		_logScroll.setClip(g, x + 3, y + 2, w - 6, h - 4);
		for (int i = 0; i < _detailLines.Length; i++)
		{
			mFont f = _lastResultOk ? mFont.tahoma_7_white : mFont.tahoma_7_yellow;
			f.drawString(g, _detailLines[i], x + 5, y + 3 + i * 12, 0);
		}
		GameScr.resetTranslate(g);
	}

	// =========================================================================
	// CÁC COMPONENT VẼ CHUẨN OCD & XỬ LÝ SỰ KIỆN INPUT DIALOG
	// =========================================================================
	private static void PaintOcdTabBtn(mGraphics g, string text, int x, int y, int w, int h, bool active)
	{
		bool held = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
		int bg = active ? 0x4A3214 : (held ? Paint.OBSIDIAN_CARD_ACTIVE : Paint.OBSIDIAN_BTN_BG);
		int border = active ? 0xF2C65E : (held ? 0xC8A458 : 0x4D5B74);
		g.fillRoundRectAlpha(x, y, w, h, 6, bg, 0.97f);
		Paint.PaintTabCardDecor(g, x, y, w, h, active, y * 7 + ((text != null ? text.Length : 0) * 17), true, active ? 3 : 0);
		g.setColor(border);
		g.drawRoundRect(x, y, w, h, 6, 6);
		if (active)
		{
			g.setColor(0xFFDC72);
			g.fillRect(x + 2, y + 4, 2, h - 8);
		}
		mFont f = active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		f.drawStringVCenter(g, text, x + w / 2 + (active ? 1 : 0), y, h, mFont.CENTER);
	}

	private static void PaintOcdBtn(mGraphics g, string text, int x, int y, int w, int h, bool accentGold)
	{
		bool held = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
		int bg = accentGold ? (held ? 0x6E4713 : 0x8F5B18) : (held ? 0x283A56 : 0x1A2940);
		int border = accentGold ? 0xF3CB69 : 0x8FA9C8;
		g.fillRoundRectAlpha(x, y, w, h, 6, bg, 0.96f);
		Paint.PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, 0.20f, (x * 13) ^ (y * 23));
		g.setColor(border);
		g.drawRoundRect(x, y, w, h, 6, 6);
		mFont f = accentGold ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		f.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	private static void PaintFieldBox(mGraphics g, string label, string value, string placeholder, int x, int y, int w, int h)
	{
		bool held = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
		g.fillRoundRectAlpha(x, y, w, h, 6, held ? Paint.OBSIDIAN_INPUT_FOCUS : Paint.OBSIDIAN_INPUT_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, held ? 0.15f : 0.11f, (x * 7) ^ (y * 19));
		g.setColor(held ? 0xE8BC58 : 0x5B6E8C);
		g.drawRoundRect(x, y, w, h, 6, 6);

		mFont.tahoma_7_grey.drawStringVCenter(g, label, x + 5, y, h, mFont.LEFT);
		int labelW = mFont.tahoma_7_grey.getWidth(label) + 9;
		int availW = System.Math.Max(20, w - labelW - 5);
		bool hasVal = !string.IsNullOrEmpty(value);
		string disp = TrimText(hasVal ? value : placeholder, availW);
		mFont valFont = hasVal ? mFont.tahoma_7b_white : mFont.tahoma_7_grey;
		valFont.drawStringVCenter(g, disp, x + labelW, y, h, mFont.LEFT);
	}

	private static void PaintToggleRow(mGraphics g, string label, bool checkedState, int x, int y, int w, int h)
	{
		g.fillRoundRectAlpha(x, y, w, h, 6, checkedState ? 0x233824 : 0x18202C, 0.95f);
		g.setColor(checkedState ? 0x76D275 : 0x526075);
		g.drawRoundRect(x, y, w, h, 6, 6);
		string prefix = checkedState ? "[x] " : "[ ] ";
		mFont f = checkedState ? mFont.tahoma_7b_green : mFont.tahoma_7_white;
		f.drawStringVCenter(g, TrimText(prefix + label, w - 10), x + 6, y, h, mFont.LEFT);
	}

	private static string TrimText(string s, int maxWidth)
	{
		if (string.IsNullOrEmpty(s) || maxWidth <= 12)
		{
			return string.Empty;
		}
		if (mFont.tahoma_7_white.getWidth(s) <= maxWidth)
		{
			return s;
		}
		int len = s.Length;
		while (len > 1 && mFont.tahoma_7_white.getWidth(s.Substring(0, len) + "..") > maxWidth)
		{
			len--;
		}
		return s.Substring(0, len) + "..";
	}

	private static bool IsTap(int x, int y, int w, int h)
	{
		if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(x, y, w, h))
		{
			if (System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 10 && System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 10)
			{
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				return true;
			}
		}
		return false;
	}

	private static void OpenInput(string prompt, string initialValue, int inputType, int actionId, int maxLen = 500)
	{
		Command ok = new Command(mResources.ACCEPT, _listener, actionId, null);
		GameCanvas.inputDlg.show(prompt, ok, inputType);
		if (maxLen > 500)
		{
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(maxLen);
		}
		GameCanvas.inputDlg.tfInput.setText(initialValue ?? string.Empty);
		if (!Main.isPC)
		{
			GameCanvas.inputDlg.tfInput.setFocusWithKb(true);
		}
	}

	private static long ParsePositiveLong(string raw, long fallback, long maxVal)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return fallback;
		}
		string clean = raw.Trim().Replace(".", string.Empty).Replace(",", string.Empty);
		long v;
		if (long.TryParse(clean, out v))
		{
			return System.Math.Max(0L, System.Math.Min(maxVal, v));
		}
		return fallback;
	}

	public void perform(int idAction, object p)
	{
		string txt = (GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput != null)
			? (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Trim()
			: string.Empty;

		switch (idAction)
		{
			case ACT_INPUT_PIN:
				GameCanvas.endDlg();
				Service.gI().sendAdminVerifyPin(txt);
				break;
			case ACT_INPUT_TARGET:
				_targetCharOrUser = txt;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_DEPOSIT_COIN:
				_depositCoinAmount = ParsePositiveLong(txt, _depositCoinAmount, 10000000000000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_BUFF_VALUE:
				GameCanvas.endDlg();
				if (_buffTypeIdx == 4)
				{
					int value;
					if (!int.TryParse(txt, out value) || value < 1 || value > 160)
					{
						_buffAbsValue = 0;
						AdminX6Fail("Nhập một số nguyên từ 1 đến 160.");
						break;
					}
					_buffAbsValue = value;
				}
				else _buffAbsValue = ParsePositiveLong(txt, _buffAbsValue, 10000000000000L);
				break;
			case ACT_CONFIRM_LEVEL_RESET:
				GameCanvas.endDlg();
				SendConfirmedAdminX6(p as AdminX6Request);
				break;
			case ACT_CANCEL_LEVEL_RESET:
				_adminX6Pending = null;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_ITEM_ID:
				_sendItemId = (int)ParsePositiveLong(txt, _sendItemId, 32000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_ITEM_QTY:
				_sendItemQty = (int)System.Math.Max(1L, ParsePositiveLong(txt, _sendItemQty, 9900000L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_ITEM_UPG:
				_sendItemUpgrade = (int)System.Math.Min(16L, ParsePositiveLong(txt, _sendItemUpgrade, 16L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_ITEM_EXP:
			{
				int expVal;
				if (int.TryParse(txt, out expVal) && (expVal == -1 || (expVal >= 1 && expVal <= 3650)))
				{
					_sendItemExpireDays = expVal;
				}
				GameCanvas.endDlg();
				break;
			}
			case ACT_INPUT_OWNER_NOTE:
				_mintOwnerNote = txt;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_SYS_TEXT:
				_broadcastOrTarget = txt;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_GC_CODE:
				_gcCode = txt;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_GC_GKK:
				_gcCoinGkk = (int)ParsePositiveLong(txt, _gcCoinGkk, 2000000000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_GC_LUONG:
				_gcLuong = (int)ParsePositiveLong(txt, _gcLuong, 2000000000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_GC_USES:
				_gcMaxUses = (int)System.Math.Max(1L, ParsePositiveLong(txt, _gcMaxUses, 1000000L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_ITEM_ID:
				_aucItemId = (int)ParsePositiveLong(txt, _aucItemId, 32000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_QTY:
				_aucQty = (int)System.Math.Max(1L, ParsePositiveLong(txt, _aucQty, 9900000L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_UPG:
				_aucUpgrade = (int)System.Math.Min(16L, ParsePositiveLong(txt, _aucUpgrade, 16L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_START:
				_aucStartPrice = System.Math.Max(1L, ParsePositiveLong(txt, _aucStartPrice, 1000000000000L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_STEP:
				_aucStepPrice = System.Math.Max(1L, ParsePositiveLong(txt, _aucStepPrice, 1000000000000L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_BUYOUT:
				_aucBuyoutPrice = ParsePositiveLong(txt, _aucBuyoutPrice, 1000000000000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_MINUTES:
				_aucDurationMin = (int)System.Math.Max(1L, ParsePositiveLong(txt, _aucDurationMin, 10080L));
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_CANCEL_ID:
				_aucCancelId = (int)ParsePositiveLong(txt, _aucCancelId, 2000000000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AUC_QUEUE_ID:
				_aucQueueId = (int)ParsePositiveLong(txt, _aucQueueId, 2000000000L);
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_RACE_BANNER:
				_raceBannerInput[_raceTypeIdx] = txt;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_ACTIVATE_TARGETS:
				_activateTargetsInput = txt;
				GameCanvas.endDlg();
				break;
			case ACT_CONFIRM_DEPOSIT:
				GameCanvas.endDlg();
				Service.gI().sendAdminDepositCoin(_targetCharOrUser, _depositCoinAmount, _depositAddTongNap);
				break;
			case ACT_CONFIRM_FORCE_WHITELIST:
				GameCanvas.endDlg();
				Service.gI().sendAdminMintWhitelist(3, _pendingForceTarget, _pendingForceNote);
				break;
			case ACT_CONFIRM_LOCK_ACC:
			{
				GameCanvas.endDlg();
				string targetLock = (p as string) ?? string.Empty;
				if (!string.IsNullOrEmpty(targetLock))
				{
					Service.gI().sendAdminSystemAccount(4, targetLock, string.Empty, 0, 0);
				}
				break;
			}
			case ACT_CONFIRM_CREATE_AUCTION:
				GameCanvas.endDlg();
				Service.gI().sendAdminAuctionCreate(
					_aucItemId,
					_aucQty,
					(sbyte)System.Math.Max(0, System.Math.Min(16, _aucUpgrade)),
					_aucIsLock,
					_aucCurrencyType,
					_aucStartPrice,
					_aucStepPrice,
					_aucBuyoutPrice,
					_aucDurationMin);
				break;
			case ACT_CONFIRM_CANCEL_AUCTION:
				GameCanvas.endDlg();
				if (_aucCancelId > 0)
				{
					Service.gI().sendAdminAuctionCancel(_aucCancelId);
				}
				break;
			case ACT_CONFIRM_ENQUEUE_AUCTION:
				GameCanvas.endDlg();
				Service.gI().sendAdminAuctionEnqueue(
					_aucItemId,
					_aucQty,
					(sbyte)System.Math.Max(0, System.Math.Min(16, _aucUpgrade)),
					_aucIsLock,
					_aucCurrencyType,
					_aucStartPrice,
					_aucStepPrice,
					_aucBuyoutPrice);
				break;
			case ACT_CONFIRM_REJECT_QUEUE:
				GameCanvas.endDlg();
				if (_aucQueueId > 0)
				{
					Service.gI().sendAdminAuctionQueueOp(_aucQueueId, 4);
				}
				break;
			case ACT_CONFIRM_RACE_LOCK:
				GameCanvas.endDlg();
				Service.gI().sendAdminRaceOp(1, (p is sbyte rl) ? rl : (sbyte)_raceTypeIdx, string.Empty, false);
				break;
			case ACT_CONFIRM_RACE_FORCE_LOCK:
				GameCanvas.endDlg();
				Service.gI().sendAdminRaceOp(1, (p is sbyte rfl) ? rfl : (sbyte)_raceTypeIdx, string.Empty, true);
				break;
			case ACT_CONFIRM_RACE_UNDO:
				GameCanvas.endDlg();
				Service.gI().sendAdminRaceOp(3, (p is sbyte ru) ? ru : (sbyte)_raceTypeIdx, string.Empty, false);
				break;
			case ACT_CONFIRM_RACE_CLOSE:
				GameCanvas.endDlg();
				Service.gI().sendAdminRaceOp(2, (p is sbyte rc) ? rc : (sbyte)_raceTypeIdx, string.Empty, false);
				break;
			case ACT_CONFIRM_RACE_NEW_SEASON:
				GameCanvas.endDlg();
				Service.gI().sendAdminRaceOp(4, (p is sbyte rn) ? rn : (sbyte)_raceTypeIdx, string.Empty, false);
				break;
			case ACT_CONFIRM_ACTIVATE_BATCH:
			{
				GameCanvas.endDlg();
				string batchAct = (p as string) ?? _activateTargetsInput;
				if (!string.IsNullOrEmpty(batchAct))
				{
					Service.gI().sendAdminAccountActivation(1, batchAct);
				}
				break;
			}
			case ACT_CONFIRM_DEACTIVATE_BATCH:
			{
				GameCanvas.endDlg();
				string batchDeact = (p as string) ?? _activateTargetsInput;
				if (!string.IsNullOrEmpty(batchDeact))
				{
					Service.gI().sendAdminAccountActivation(2, batchDeact);
				}
				break;
			}
		}
	}
}

}
