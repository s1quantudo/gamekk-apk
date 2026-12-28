using System;
using System.Collections.Generic;

public partial class AdminPanel
{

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

		bool port = GameCanvas.isPortraitUI();
		string pinTag = (!_pinRequired || _pinUnlocked) ? "PIN: Mở" : "PIN: Khóa";
		mFont pinFont = (!_pinRequired || _pinUnlocked) ? mFont.tahoma_7_green : mFont.tahoma_7_red;

		if (port)
		{
			int tabStep = 20;
			int tabH = 18;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int tx = lx + (i % 3) * (tabW + 3);
				int ty = ly + (i / 3) * tabStep;
				PaintOcdTabBtn(g, TrimText(TAB_TITLES[i], tabW - 4), tx, ty, tabW, tabH, _selectedTab == i);
			}
			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(px + 6, sepX, pw - 12, 1);

			// Header dòng trạng thái gọn: PIN | ON | Banner | Tải lại
			PaintOcdBtn(g, "Tải lại", px + pw - 52, vy, 46, 15, false);
			pinFont.drawString(g, pinTag, vx, vy + 2, 0);
			mFont.tahoma_7_yellow.drawString(g, "ON:" + _onlineHumans, vx + 48, vy + 2, 0);
			mFont statusFont = _lastResultOk ? mFont.tahoma_7_yellow : mFont.tahoma_7_red;
			string headerClip = TrimText(_statusBanner, System.Math.Max(40, vw - 142));
			statusFont.drawString(g, headerClip, vx + 84, vy + 2, 0);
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
			pinFont.drawString(g, pinTag, lx + tabW / 2, py + ph - 26, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "ON: " + _onlineHumans, lx + tabW / 2, py + ph - 15, mFont.CENTER);

			// Header cột phải + Nút Làm mới
			PaintOcdBtn(g, "Tải lại", px + pw - 52, py + 14, 46, 15, false);
			mFont statusFont = _lastResultOk ? mFont.tahoma_7_yellow : mFont.tahoma_7_red;
			string headerClip = TrimText(_statusBanner, vw - 52);
			statusFont.drawString(g, headerClip, vx, vy + 2, 0);
		}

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

		mFont.tahoma_7b_yellow.drawString(g, "BẢO MẬT QUẢN TRỊ 3 LỚP", x + w / 2, y + 20, mFont.CENTER);
		string[] pinLines = mFont.tahoma_7_white.splitFontArray("Phiên đăng nhập yêu cầu xác thực Mã PIN trên Server trước khi thực thi lệnh Admin.", System.Math.Max(100, w - 16));
		for (int pi = 0; pi < pinLines.Length && pi < 3; pi++)
		{
			mFont.tahoma_7_white.drawString(g, pinLines[pi], x + w / 2, y + 34 + pi * 12, mFont.CENTER);
		}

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
			mFont.tahoma_7_grey.drawStringVCenter(g, TrimText("Nhật ký kết quả thực thi hiển thị tại đây.", System.Math.Max(80, w - 10)), x + w / 2, y, h, mFont.CENTER);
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
						AdminPanelFail("Nhập một số nguyên từ 1 đến 160.");
						break;
					}
					_buffAbsValue = value;
				}
				else _buffAbsValue = ParsePositiveLong(txt, _buffAbsValue, 10000000000000L);
				break;
			case ACT_CONFIRM_LEVEL_RESET:
				GameCanvas.endDlg();
				SendConfirmedAdminPanel(p as AdminPanelRequest);
				break;
			case ACT_CANCEL_LEVEL_RESET:
				_adminPanelPending = null;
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
