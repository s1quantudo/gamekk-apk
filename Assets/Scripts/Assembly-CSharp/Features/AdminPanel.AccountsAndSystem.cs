using System;
using System.Collections.Generic;

public partial class AdminPanel
{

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
			_adminPanelPending = null;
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

		// Hàng 6: Queue ID | Lên | Xuống | Duyệt | Từ chối (tỷ lệ theo vw để không bao giờ âm)
		int qIdW = (vw < 252) ? (vw * 21 / 100) : 54;
		int qUpW = (vw < 252) ? (vw * 15 / 100) : 36;
		int qDownW = (vw < 252) ? (vw * 20 / 100) : 46;
		int qApproveW = (vw < 252) ? (vw * 21 / 100) : 50;
		int qRejectW = System.Math.Max(28, vw - 8 - qIdW - qUpW - qDownW - qApproveW);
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

		// Hàng 6: Queue ID | Lên | Xuống | Duyệt | Từ chối (tỷ lệ theo vw để không bao giờ âm)
		int qIdW = (vw < 252) ? (vw * 21 / 100) : 54;
		int qUpW = (vw < 252) ? (vw * 15 / 100) : 36;
		int qDownW = (vw < 252) ? (vw * 20 / 100) : 46;
		int qApproveW = (vw < 252) ? (vw * 21 / 100) : 50;
		int qRejectW = System.Math.Max(28, vw - 8 - qIdW - qUpW - qDownW - qApproveW);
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
}
