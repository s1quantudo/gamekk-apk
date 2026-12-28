using System;
using System.Collections.Generic;

public partial class AdminPanel
{

	private static int AdminGameTab()
	{
		return global::GameContext.Current.TabId;
	}

	internal static bool IsAdminPanelReady(Char actor)
	{
		return actor != null && global::System.Object.ReferenceEquals(actor, Char.getMyChar())
			&& actor.isAdmin && (!actor.adminPinRequired || actor.adminPinUnlocked)
			&& (!_pinRequired || _pinUnlocked) && GameScr.isPaintAdminPanel
			&& Session_ME.connected && global::MultiTabManager.currentTab == AdminGameTab();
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

	private static void AdminPanelFail(string message)
	{
		_lastResultOk = false;
		_statusBanner = message;
		SetDetailText(message);
		InfoMe.addInfo(message, 30, mFont.tahoma_7_red);
	}

	private static void ConfirmAdminPanel(int mask)
	{
		_adminPanelPending = null;
		Char actor = Char.getMyChar();
		if (!IsAdminPanelReady(actor))
		{
			AdminPanelFail("Phiên Admin chưa sẵn sàng. Kiểm tra kết nối và PIN.");
			return;
		}
		string target = (_targetCharOrUser ?? string.Empty).Trim();
		if (target.Length == 0 || target.Length > 64)
		{
			AdminPanelFail("Nhập đúng Tên TK (username) đang online.");
			return;
		}
		if (mask == 0 && (_buffAbsValue < 1 || _buffAbsValue > 160))
		{
			AdminPanelFail("Giá trị phải từ 1 đến 160; máy chủ kiểm tra giới hạn thật.");
			return;
		}
		AdminPanelRequest request = new AdminPanelRequest
		{
			actor = actor, target = target, mode = _levelMode, mask = mask,
			value = mask == 0 ? (int)_buffAbsValue : 0
		};
		string op = mask == 0 ? LevelModeLabel() + " " + request.value : "Cấp lại lượt: " + ResetNames[ResetIndex()];
		if ((mask & 1) != 0)
			op += "\nHang cũ của nhân vật (nếu có) sẽ được đóng; người đang trong hang được đưa ra trước khi cấp lượt. Không cấp lại quà cũ.";
		_adminPanelPending = request;
		GameCanvas.startYesNoDlg(target + ": " + op + ". Xác nhận?",
			new Command("Xác nhận", _listener, ACT_CONFIRM_LEVEL_RESET, request),
			new Command(mResources.CANCEL, _listener, ACT_CANCEL_LEVEL_RESET, request));
	}

	private static void SendConfirmedAdminPanel(AdminPanelRequest request)
	{
		if (request == null || !global::System.Object.ReferenceEquals(_adminPanelPending, request))
		{
			AdminPanelFail("Yêu cầu đã hết hiệu lực.");
			return;
		}
		_adminPanelPending = null;
		if (!IsAdminPanelReady(request.actor))
		{
			AdminPanelFail("Đã đổi tab hoặc phiên Admin đã hết hiệu lực.");
			return;
		}
		bool sent = request.mask == 0
			? Service.gI().sendAdminLevelV1(request.target, request.mode, request.value)
			: Service.gI().sendAdminResetV1(request.target, request.mask);
		if (!sent)
		{
			AdminPanelFail("Chưa gửi được yêu cầu. Kiểm tra phiên Admin.");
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
			ConfirmAdminPanel(_resetMask);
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
		_adminPanelPending = null;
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
		_adminPanelPending = null;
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
		if (GameCanvas.isPortraitUI())
		{
			lx = px + 6;
			ly = py + 14;
			tabW = global::System.Math.Max(60, (pw - 12 - 6) / 3);
			sepX = ly + 40; // Top tabs bottom Y in Portrait
			vx = px + 6;
			vy = sepX + 4;
			vw = global::System.Math.Max(140, pw - 12);
			vh = System.Math.Max(100, (py + ph - 6) - vy);
			return;
		}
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

		// 1. 6 Tab điều hướng (lưới 2x3 phía trên ở màn dọc, cột trái ở màn ngang)
		bool port = GameCanvas.isPortraitUI();
		int tabStep = port ? 20 : (ph < 185 ? global::System.Math.Max(14, (ph - 43) / 6) : 24);
		int tabH = port ? 18 : (tabStep - 2);
		for (int i = 0; i < TAB_TITLES.Length; i++)
		{
			int tx = port ? (lx + (i % 3) * (tabW + 3)) : lx;
			int ty = port ? (ly + (i / 3) * tabStep) : (ly + i * tabStep);
			if (IsTap(tx, ty, tabW, tabH))
			{
				if (_selectedTab != i)
				{
					_selectedTab = i;
					_adminPanelPending = null;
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

		// 2. Nút Làm mới trạng thái
		int reloadY = port ? vy : (py + 14);
		if (IsTap(px + pw - 52, reloadY, 46, 16))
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
				ConfirmAdminPanel(0);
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
}
