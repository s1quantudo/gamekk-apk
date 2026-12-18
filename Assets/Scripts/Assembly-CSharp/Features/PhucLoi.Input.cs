using System;

public partial class PhucLoi
{

	private static void HandleTapGiftCode(int tx, int ty, int vx, int vy, int vw, int listY, int listH)
	{
		// Thanh nhập mã trên đầu
		int claimBtnW = 54;
		int barH = 22;
		int inputW = vw - claimBtnW - 4;
		if (IsPointIn(vx, vy + 1, inputW, barH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			OpenInput("Nhập mã GiftCode (4..15 ký tự)", _inputGiftCode, TField.INPUT_TYPE_ANY, ACT_INPUT_GIFTCODE);
			return;
		}
		if (IsPointIn(vx + inputW + 4, vy + 1, claimBtnW, barH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			if (string.IsNullOrEmpty(_inputGiftCode))
			{
				OpenInput("Nhập mã GiftCode muốn nhận", string.Empty, TField.INPUT_TYPE_ANY, ACT_INPUT_AND_SUBMIT_GIFTCODE);
			}
			else
			{
				string submit = _inputGiftCode.Trim();
				_inputGiftCode = string.Empty;
				Service.gI().sendPhucLoiClaimGiftCode(submit);
			}
			return;
		}

		if (!IsPointIn(vx, listY, vw, listH, tx, ty) || _giftCodeRows == null)
		{
			return;
		}
		int relY = ty - listY + _listScrollY;
		int idx = relY / CARD_STRIDE;
		if (idx < 0 || idx >= _giftCodeRows.Length) return;
		int cardY = listY + idx * CARD_STRIDE - _listScrollY;
		if (ty > cardY + CARD_H) return;

		GiftCodeEntry row = _giftCodeRows[idx];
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
			AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_GIFTCODE_ROW, row.rawCode);
			return;
		}

		if (IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
		{
			HandleTapSlotInStrip(row.slots, idx, row.scrollX, stripX, stripY, stripW, stripH, SLOT_SIZE, SLOT_GAP, tx, ty);
		}
	}

	private static void HandleTapLinhKhi(int tx, int ty, int vx, int vy, int vw)
	{
		int card1X = vx;
		int card1Y = vy + 2;
		int card1W = vw;
		int buyBtnW = 104;
		int buyBtnH = 23;
		int buyBtnX = card1X + card1W - 6 - buyBtnW;
		int buyBtnY = card1Y + 79;
		if (IsPointIn(buyBtnX, buyBtnY, buyBtnW, buyBtnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			AskConfirm("Mua / Gia hạn 30 ngày Thẻ Linh Khí (" + NinjaUtil.numberToString(_linhKhiPriceCoin.ToString()) + " Coin)?", ACT_CONFIRM_LINH_KHI_BUY, null);
			return;
		}

		int card2X = vx;
		int card2Y = vy + 114;
		int card2W = vw;
		int claimBtnW = 58;
		int claimBtnH = 24;
		int claimBtnX = card2X + card2W - 6 - claimBtnW;
		int claimBtnY = card2Y + 23;
		if (IsPointIn(claimBtnX, claimBtnY, claimBtnW, claimBtnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			if (IsLinhKhiActive() && _linhKhiDailyClaimed) return;
			Service.gI().sendPhucLoiClaimLinhKhiDaily();
			return;
		}

		int stripX = card2X + 6;
		int stripY = card2Y + 18;
		int stripW = claimBtnX - stripX - 6;
		int stripH = 34;
		if (IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
		{
			HandleTapSlotInStrip(_linhKhiDailySlots, 0, 0, stripX, stripY, stripW, stripH, SLOT_SIZE, SLOT_GAP, tx, ty);
		}
	}

	public static void HandleTapSlotInStrip(RewardSlot[] slots, int rowIdx, int scrollX, int stripX, int stripY, int stripW, int stripH, int slotSize, int slotGap, int tx, int ty)
	{
		if (slots == null || slots.Length == 0) return;
		int padLeft = 4;
		int slotY = stripY + (stripH - slotSize) / 2;
		if (ty < slotY || ty > slotY + slotSize) return;

		for (int i = 0; i < slots.Length; i++)
		{
			int sx = stripX + padLeft + i * (slotSize + slotGap) - scrollX;
			if (sx + slotSize < stripX || sx > stripX + stripW) continue;
			if (tx >= sx && tx <= sx + slotSize)
			{
				Sound.play(Sound.MBClick, 0.5f);
				_focusRow = rowIdx;
				_focusSlot = i;
				ShowSlotDetail(slots[i], sx, slotY, slotSize);
				return;
			}
		}
	}

	public static void ShowSlotDetail(RewardSlot slot, int screenX, int screenY, int slotSize)
	{
		if (slot == null) return;
		if (slot.kind == SLOT_ITEM && slot.item != null && slot.item.template != null)
		{
			GameScr.phucLoiItemRectX = screenX;
			GameScr.phucLoiItemRectY = screenY;
			GameScr.phucLoiItemRectW = slotSize;
			GameScr.phucLoiItemRectH = slotSize;
			GameScr.gI().updateItemInfo(slot.item.typeUI, slot.item);
		}
		else
		{
			string label = ResolveCurrencyName(slot.kind);
			GameCanvas.startOKDlg(label + ": " + NinjaUtil.numberToString(slot.amount.ToString()));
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
		_focusRow = -1;
		_focusSlot = -1;
	}

	// =========================================================================
	// VẼ GIAO DIỆN CHUẨN OCD SIZE L (355 x 215 px)
	// =========================================================================
	public static void paint(mGraphics g)
	{
		if (!GameScr.isPaintPhucLoi)
		{
			return;
		}

		int px, py, pw, ph, lx, ly, tabW, sepX, vx, vy, vw, vh;
		GetLayout(out px, out py, out pw, out ph, out lx, out ly, out tabW, out sepX, out vx, out vy, out vw, out vh);

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		GameScr.paintTitle2(g, "PHÚC LỢI", px + pw / 2, py);

		Char me = Char.getMyChar();
		long dispCoin = (me != null) ? me.coin : _coin;
		long dispGkk = (me != null) ? me.coinGKK : _coinGkk;

		if (GameCanvas.isPortraitUI())
		{
			// Lưới 2 hàng (3 + 2 tab + ô ví tiền gọn ở ô thứ 6) phía trên -> nội dung bên dưới hưởng trọn chiều rộng
			int tabH = 19;
			int tabStep = 21;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int bx = lx + (i % 3) * (tabW + 3);
				int by = ly + (i / 3) * tabStep;
				PaintOcdTabBtn(g, TAB_TITLES[i], bx, by, tabW, tabH, _selectedTab == i);
			}
			int wx = lx + 2 * (tabW + 3);
			int wy = ly + tabStep;
			g.fillRoundRectAlpha(wx, wy, tabW, tabH, 5, Paint.OBSIDIAN_SUB_BG, 0.95f);
			g.setColor(0x415068);
			g.drawRoundRect(wx, wy, tabW, tabH, 5, 5);
			mFont.tahoma_7_yellow.drawString2(g, TrimText("C:" + FormatWalletAmount(dispCoin), tabW - 6), wx + 3, wy + 1, 0, 5.4f);
			mFont.tahoma_7_green.drawString2(g, TrimText("G:" + FormatWalletAmount(dispGkk), tabW - 6), wx + 3, wy + 10, 0, 5.4f);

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

			// Cột trái: 5 mục điều hướng
			int tabH = 26;
			int tabStep = 29;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int ty = ly + i * tabStep;
				PaintOcdTabBtn(g, TAB_TITLES[i], lx, ty, tabW, tabH, _selectedTab == i);
			}

			// Góc dưới cột trái: Ví tiền tệ kép nhỏ gọn chuẩn OCD
			int walletY = py + ph - 33;
			g.fillRoundRectAlpha(lx, walletY, tabW, 27, 5, Paint.OBSIDIAN_SUB_BG, 0.95f);
			g.setColor(0x415068);
			g.drawRoundRect(lx, walletY, tabW, 27, 5, 5);
			mFont.tahoma_7_yellow.drawString(g, TrimText("C: " + FormatWalletAmount(dispCoin), tabW - 6), lx + 4, walletY + 2, 0);
			mFont.tahoma_7_green.drawString(g, TrimText("G: " + FormatWalletAmount(dispGkk), tabW - 6), lx + 4, walletY + 13, 0);
		}

		if (_isLoading)
		{
			GameCanvas.paintShukiren(vx + vw / 2, vy + vh / 2, g, false);
			return;
		}

		switch (_selectedTab)
		{
			case 0:
				PaintTabStarterPack(g, vx, vy, vw, vh);
				break;
			case 1:
				PaintTabVipFree(g, vx, vy, vw, vh);
				break;
			case 2:
				PaintTabVipDonate(g, vx, vy, vw, vh);
				break;
			case 3:
				PaintTabGiftCode(g, vx, vy, vw, vh);
				break;
			case 4:
				PaintTabLinhKhi(g, vx, vy, vw, vh);
				break;
		}
		GameScr.resetTranslate(g);
	}

	// ─── 1. Mục Gói Tân Thủ ──────────────────────────────────────────────────
	private static void PaintTabStarterPack(mGraphics g, int vx, int vy, int vw, int vh)
	{
		int cardX = vx;
		int cardY = vy + 6;
		int cardW = vw;
		int cardH = 98;

		// 1 Khung bao trọn cả 3 hàng
		g.fillRoundRectAlpha(cardX, cardY, cardW, cardH, 7, Paint.OBSIDIAN_CARD_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, cardX + 2, cardY + 2, cardW - 4, cardH - 4, 0.14f, 101);
		g.setColor(0xD8AD52);
		g.drawRoundRect(cardX, cardY, cardW, cardH, 7, 7);

		// Hàng 1: Ai cũng nên xúc!!!
		mFont.tahoma_7b_yellow.drawString(g, "Ai cũng nên xúc!!!", cardX + 7, cardY + 7, mFont.LEFT);
		if (!_starterLocked && _starterPriceCoin > 0)
		{
			string priceTag = NinjaUtil.numberToString(_starterPriceCoin.ToString()) + " Coin";
			mFont.tahoma_7_green.drawString(g, priceTag, cardX + cardW - 7, cardY + 7, mFont.RIGHT);
		}

		// Hàng 2: Khung dài bề ngang có giới hạn chứa ô quà + Nút Xúc bên phải
		int btnW = 54;
		int btnH = 26;
		int btnX = cardX + cardW - 6 - btnW;
		int btnY = cardY + 33;
		int stripX = cardX + 6;
		int stripY = cardY + 26;
		int stripW = btnX - stripX - 6;
		int stripH = 40;

		if (_starterLocked || _starterSlots == null || _starterSlots.Length == 0)
		{
			PaintRewardStripEmpty(g, stripX, stripY, stripW, stripH, "Đang quy hoạch quà...");
		}
		else
		{
			PaintRewardStrip(g, _starterSlots, 0, _starterScrollX, stripX, stripY, stripW, stripH, STARTER_SLOT_SIZE, STARTER_SLOT_GAP);
		}

		if (_starterBought)
		{
			PaintClaimedBadge(g, "Đã xúc", btnX, btnY, btnW, btnH);
		}
		else
		{
			PaintActionBtn(g, "Xúc", btnX, btnY, btnW, btnH, !_starterLocked);
		}

		// Đường phân cách mảnh trước Hàng 3
		g.setColor(0x2E3B50);
		g.fillRect(cardX + 6, cardY + 71, cardW - 12, 1);

		// Hàng 3: Mô tả đặc quyền
		mFont.tahoma_7_white.drawString(
			g,
			TrimText("Admin luôn lắng nghe và cố gắng làm hài lòng AE!!!", cardW - 14),
			cardX + 7,
			cardY + 77,
			mFont.LEFT);
	}

	// ─── 2. Mục VIP Free ─────────────────────────────────────────────────────
	private static void PaintTabVipFree(mGraphics g, int vx, int vy, int vw, int vh)
	{
		// Thanh Điểm danh trên đầu vùng nội dung bên phải
		int barH = 24;
		g.fillRoundRectAlpha(vx, vy, vw, barH, 6, Paint.OBSIDIAN_HEADER_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, vx + 2, vy + 2, vw - 4, barH - 4, 0.16f, 203);
		g.setColor(0x5E789D);
		g.drawRoundRect(vx, vy, vw, barH, 6, 6);

		string countLabel = (vw < 235) ? ("Điểm danh: " + _vipCheckinCount + " ngày") : ("Đã điểm danh: " + _vipCheckinCount + " ngày");
		mFont.tahoma_7b_yellow.drawStringVCenter(g, countLabel, vx + 7, vy, barH, mFont.LEFT);

		if (_vipCheckedInToday)
		{
			mFont.tahoma_7_green.drawStringVCenter(g, (vw < 235) ? "Đã ĐD hôm nay" : "Đã điểm danh hôm nay", vx + vw - 7, vy, barH, mFont.RIGHT);
		}
		else
		{
			int ckBtnW = 68;
			int ckBtnH = 18;
			int ckBtnX = vx + vw - ckBtnW - 4;
			int ckBtnY = vy + (barH - ckBtnH) / 2;
			PaintActionBtn(g, "Điểm danh", ckBtnX, ckBtnY, ckBtnW, ckBtnH, true);
		}

		// Danh sách cuộn dọc 10 mốc VIP1..VIP10
		int listY = vy + barH + 3;
		int listH = vh - barH - 3;
		g.setClip(vx, listY, vw, listH);

		if (_vipFreeRows != null)
		{
			for (int i = 0; i < _vipFreeRows.Length; i++)
			{
				int cardY = listY + i * CARD_STRIDE - _listScrollY;
				if (cardY + CARD_H < listY || cardY > listY + listH) continue;

				VipFreeEntry row = _vipFreeRows[i];
				PaintThreeRowCard(
					g,
					vx,
					cardY,
					vw,
					CARD_H,
					row.row1Title,
					string.Empty,
					row.slots,
					i,
					row.scrollX,
					false,
					string.Empty,
					"Xúc",
					"Đã nhận",
					row.claimed,
					row.canClaim,
					row.row3Desc,
					listY,
					listH);
			}
		}
		GameScr.resetTranslate(g);
	}

	// ─── 3. Mục VIP Donate ───────────────────────────────────────────────────
	private static void PaintTabVipDonate(mGraphics g, int vx, int vy, int vw, int vh)
	{
		g.setClip(vx, vy, vw, vh);
		if (_vipDonateRows != null)
		{
			for (int i = 0; i < _vipDonateRows.Length; i++)
			{
				int cardY = vy + i * CARD_STRIDE - _listScrollY;
				if (cardY + CARD_H < vy || cardY > vy + vh) continue;

				VipDonateEntry row = _vipDonateRows[i];

				PaintThreeRowCard(
					g,
					vx,
					cardY,
					vw,
					CARD_H,
					row.row1Title,
					row.reqTongnap > 0 ? NinjaUtil.numberToString(row.reqTongnap.ToString()) : string.Empty,
					row.slots,
					i,
					row.scrollX,
					row.locked,
					"Đang quy hoạch quà...",
					"Xúc",
					"Đã nhận",
					row.claimed,
					row.canClaim && !row.locked,
					row.row3Desc,
					vy,
					vh,
					true);
			}
		}
		GameScr.resetTranslate(g);
	}

	// ─── 4. Mục GiftCode ─────────────────────────────────────────────────────
	private static void PaintTabGiftCode(mGraphics g, int vx, int vy, int vw, int vh)
	{
		// Thanh nhập mã riêng gọn đẹp ở trên đầu cột phải
		int claimBtnW = 54;
		int barH = 22;
		int inputW = vw - claimBtnW - 4;

		bool inputHeld = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(vx, vy + 1, inputW, barH);
		g.fillRoundRectAlpha(vx, vy + 1, inputW, barH, 6, inputHeld ? Paint.OBSIDIAN_INPUT_FOCUS : Paint.OBSIDIAN_INPUT_BG, 0.96f);
		g.setColor(inputHeld ? 0xE8BC58 : 0x5B6E8C);
		g.drawRoundRect(vx, vy + 1, inputW, barH, 6, 6);

		bool hasCode = !string.IsNullOrEmpty(_inputGiftCode);
		string dispInput = hasCode ? _inputGiftCode : "Nhập mã code...";
		mFont inFont = hasCode ? mFont.tahoma_7b_white : mFont.tahoma_7_grey;
		inFont.drawStringVCenter(g, TrimText(dispInput, inputW - 12), vx + 6, vy + 1, barH, mFont.LEFT);

		PaintActionBtn(g, "Nhận", vx + inputW + 4, vy + 1, claimBtnW, barH, true);

		// Danh sách cuộn dọc các GiftCode công khai
		int listY = vy + barH + 5;
		int listH = vh - barH - 5;
		g.setClip(vx, listY, vw, listH);

		if (_giftCodeRows == null || _giftCodeRows.Length == 0)
		{
			g.fillRoundRectAlpha(vx, listY, vw, listH, 6, Paint.OBSIDIAN_SUB_BG, 0.92f);
			g.setColor(0x3B4961);
			g.drawRoundRect(vx, listY, vw, listH, 6, 6);
			mFont.tahoma_7_grey.drawStringVCenter(g, "Hiện chưa có GiftCode công khai mới.", vx + vw / 2, listY, listH, mFont.CENTER);
		}
		else
		{
			for (int i = 0; i < _giftCodeRows.Length; i++)
			{
				int cardY = listY + i * CARD_STRIDE - _listScrollY;
				if (cardY + CARD_H < listY || cardY > listY + listH) continue;

				GiftCodeEntry row = _giftCodeRows[i];
				PaintThreeRowCard(
					g,
					vx,
					cardY,
					vw,
					CARD_H,
					row.row1Title,
					string.Empty,
					row.slots,
					i,
					row.scrollX,
					false,
					"Chưa có vật phẩm đính kèm",
					"Nhận",
					"Đã nhận",
					row.claimed,
					!row.claimed,
					row.row3Expire,
					listY,
					listH);
			}
		}
		GameScr.resetTranslate(g);
	}

	// ─── 5. Mục Thẻ Linh Khí ─────────────────────────────────────────────────
	private static RewardSlot[] BuildDefaultLinhKhiDailySlots()
	{
		return new RewardSlot[3]
		{
			new RewardSlot
			{
				kind = SLOT_COIN_GKK,
				amount = 5000L,
				iconId = ResolveCurrencyIcon(SLOT_COIN_GKK),
				badge = FormatSlotCount(5000L)
			},
			new RewardSlot
			{
				kind = SLOT_LUONG,
				amount = 50000L,
				iconId = ResolveCurrencyIcon(SLOT_LUONG),
				badge = FormatSlotCount(50000L)
			},
			new RewardSlot
			{
				kind = SLOT_XU,
				amount = 10000000L,
				iconId = ResolveCurrencyIcon(SLOT_XU),
				badge = FormatSlotCount(10000000L)
			}
		};
	}

	private static void PaintTabLinhKhi(mGraphics g, int vx, int vy, int vw, int vh)
	{
		// Card 1 (Trên): Thẻ Linh Khí (+30 ngày) & nút Mua/Gia hạn
		int card1X = vx;
		int card1Y = vy + 2;
		int card1W = vw;
		int card1H = 108;

		g.fillRoundRectAlpha(card1X, card1Y, card1W, card1H, 7, Paint.OBSIDIAN_CARD_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, card1X + 2, card1Y + 2, card1W - 4, card1H - 4, 0.14f, 401);
		g.setColor(0xD8AD52);
		g.drawRoundRect(card1X, card1Y, card1W, card1H, 7, 7);

		mFont.tahoma_7b_yellow.drawString(g, "Thẻ Linh Khí (+30 ngày)", card1X + 6, card1Y + 5, mFont.LEFT);
		string priceTag = NinjaUtil.numberToString(_linhKhiPriceCoin.ToString()) + " Coin";
		mFont.tahoma_7_green.drawString(g, priceTag, card1X + card1W - 6, card1Y + 5, mFont.RIGHT);

		int inX = card1X + 6;
		int inY = card1Y + 20;
		int inW = card1W - 12;
		int inH = 54;
		g.fillRoundRectAlpha(inX, inY, inW, inH, 6, Paint.OBSIDIAN_INPUT_BG, 0.96f);
		g.setColor(0x4F6380);
		g.drawRoundRect(inX, inY, inW, inH, 6, 6);

		bool active = IsLinhKhiActive();
		(active ? mFont.tahoma_7b_green : mFont.tahoma_7b_yellow).drawString(
			g,
			TrimText("Hiệu lực: " + FormatLinhKhiRemainText(), inW - 10),
			inX + 5,
			inY + 5,
			mFont.LEFT);
		mFont.tahoma_7_white.drawString(
			g,
			TrimText("+ Mở 100% trần CoinGKK Map 1, 2 & 5 Map VIP", inW - 10),
			inX + 5,
			inY + 21,
			mFont.LEFT);
		mFont.tahoma_7_white.drawString(
			g,
			TrimText("+ Tăng +15% EXP Tu Tiên, Hiền Nhân, Bách Hào", inW - 10),
			inX + 5,
			inY + 37,
			mFont.LEFT);

		int buyBtnW = 104;
		int buyBtnH = 23;
		int buyBtnX = card1X + card1W - 6 - buyBtnW;
		int buyBtnY = card1Y + 79;
		mFont.tahoma_7_grey.drawStringVCenter(g, "Chỉ trừ Coin", card1X + 6, buyBtnY, buyBtnH, mFont.LEFT);
		PaintActionBtn(g, active ? "Gia hạn +30 ngày" : "Mua 30 ngày", buyBtnX, buyBtnY, buyBtnW, buyBtnH, true);

		// Card 2 (Dưới): Quà Linh Khí Hằng Ngày & nút Nhận quà
		int card2X = vx;
		int card2Y = vy + 114;
		int card2W = vw;
		int card2H = 76;

		g.fillRoundRectAlpha(card2X, card2Y, card2W, card2H, 6, Paint.OBSIDIAN_CARD_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, card2X + 2, card2Y + 2, card2W - 4, card2H - 4, 0.14f, 409);
		g.setColor((active && !_linhKhiDailyClaimed) ? 0xC89F49 : ((active && _linhKhiDailyClaimed) ? 0x3D5245 : 0x46556E));
		g.drawRoundRect(card2X, card2Y, card2W, card2H, 6, 6);

		mFont.tahoma_7b_yellow.drawString(g, "Quà Linh Khí Hằng Ngày", card2X + 6, card2Y + 4, mFont.LEFT);
		mFont.tahoma_7_grey.drawString(g, "Reset 00:00", card2X + card2W - 6, card2Y + 4, mFont.RIGHT);

		int claimBtnW = 58;
		int claimBtnH = 24;
		int claimBtnX = card2X + card2W - 6 - claimBtnW;
		int claimBtnY = card2Y + 23;
		int stripX = card2X + 6;
		int stripY = card2Y + 18;
		int stripW = claimBtnX - stripX - 6;
		int stripH = 34;

		RewardSlot[] dailySlots = (_linhKhiDailySlots != null && _linhKhiDailySlots.Length > 0)
			? _linhKhiDailySlots
			: BuildDefaultLinhKhiDailySlots();
		PaintRewardStrip(g, dailySlots, 0, 0, stripX, stripY, stripW, stripH, SLOT_SIZE, SLOT_GAP);
		GameScr.resetTranslate(g);

		if (active && _linhKhiDailyClaimed)
		{
			PaintClaimedBadge(g, "Đã nhận", claimBtnX, claimBtnY, claimBtnW, claimBtnH);
		}
		else
		{
			PaintActionBtn(g, "Nhận quà", claimBtnX, claimBtnY, claimBtnW, claimBtnH, active);
		}

		(active && _linhKhiDailyClaimed ? mFont.tahoma_7_grey : mFont.tahoma_7_green).drawString(
			g,
			TrimText("+5.000 CoinGKK, +50.000 Lượng, +10.000.000 Xu / ngày", card2W - 12),
			card2X + 6,
			card2Y + 57,
			mFont.LEFT);
	}

	private static long GetLinhKhiRemainMs()
	{
		long nowClient = mSystem.currentTimeMillis();
		if (_linhKhiExpireAtMs > 0L)
		{
			long estServerNow = nowClient + _serverTimeDeltaMs;
			return _linhKhiExpireAtMs - estServerNow;
		}
		if (_linhKhiRemainSnapMs > 0L)
		{
			long elapsed = System.Math.Max(0L, nowClient - _linhKhiSnapClientMs);
			return _linhKhiRemainSnapMs - elapsed;
		}
		return 0L;
	}

	private static bool IsLinhKhiActive()
	{
		return GetLinhKhiRemainMs() > 0L;
	}

	private static string FormatLinhKhiRemainText()
	{
		long remainMs = GetLinhKhiRemainMs();
		if (remainMs > 0L)
		{
			int days = (int)System.Math.Ceiling(remainMs / 86400000.0);
			if (days < 1) days = 1;
			return days + " ngày.";
		}
		return "0 ngày (Đã mạt pháp).";
	}

	// =========================================================================
	// COMPONENT KHUNG 3 HÀNG CHUẨN OCD & KHUNG QUÀ VUỐT NGANG DÙNG CHUNG
	// =========================================================================
	private static void PaintThreeRowCard(
		mGraphics g,
		int x,
		int y,
		int w,
		int h,
		string row1Left,
		string row1Right,
		RewardSlot[] slots,
		int rowIdx,
		int stripScrollX,
		bool isLockedPreview,
		string emptyLabel,
		string btnText,
		string claimedText,
		bool isClaimed,
		bool btnEnabled,
		string row3Text,
		int parentClipY,
		int parentClipH,
		bool centerBtnVertically = false)
	{
		g.setClip(x, parentClipY, w, parentClipH);
		g.fillRoundRectAlpha(x, y, w, h, 6, Paint.OBSIDIAN_CARD_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, 0.13f, rowIdx * 19 + 7);
		g.setColor(isClaimed ? 0x3D5245 : (btnEnabled ? 0xC89F49 : 0x46556E));
		g.drawRoundRect(x, y, w, h, 6, 6);

		// Hàng 1
		int row1MaxW = string.IsNullOrEmpty(row1Right) ? (w - 12) : (w - 70);
		mFont.tahoma_7b_yellow.drawString(g, TrimText(row1Left, row1MaxW), x + 6, y + 4, mFont.LEFT);
		if (!string.IsNullOrEmpty(row1Right))
		{
			mFont.tahoma_7_grey.drawString(g, row1Right, x + w - 6, y + 4, mFont.RIGHT);
		}

		// Hàng 2: Khung quà ngang + Nút hành động bên phải
		int btnW = 54;
		int btnH = 24;
		int btnX = x + w - 6 - btnW;
		int btnY = centerBtnVertically ? (y + (h - btnH) / 2) : (y + 23);
		int stripX = x + 6;
		int stripY = y + 18;
		int stripW = btnX - stripX - 6;
		int stripH = 34;

		if (isLockedPreview || slots == null || slots.Length == 0)
		{
			PaintRewardStripEmpty(g, stripX, stripY, stripW, stripH,
				string.IsNullOrEmpty(emptyLabel) ? "Đang quy hoạch quà..." : emptyLabel);
		}
		else
		{
			PaintRewardStripIntersected(g, slots, rowIdx, stripScrollX, stripX, stripY, stripW, stripH, SLOT_SIZE, SLOT_GAP, parentClipY, parentClipH);
			g.setClip(x, parentClipY, w, parentClipH);
		}

		if (isClaimed)
		{
			PaintClaimedBadge(g, claimedText, btnX, btnY, btnW, btnH);
		}
		else
		{
			PaintActionBtn(g, btnText, btnX, btnY, btnW, btnH, btnEnabled);
		}

		// Hàng 3
		mFont r3Font = isClaimed ? mFont.tahoma_7_grey : mFont.tahoma_7_green;
		r3Font.drawString(g, TrimText(row3Text, w - 12), x + 6, y + 56, mFont.LEFT);
	}

	public static void PaintRewardStripEmpty(mGraphics g, int x, int y, int w, int h, string text)
	{
		g.fillRoundRectAlpha(x, y, w, h, 5, Paint.OBSIDIAN_SLOT_BG, 0.95f);
		g.setColor(0x3D4C63);
		g.drawRoundRect(x, y, w, h, 5, 5);
		mFont.tahoma_7_grey.drawStringVCenter(g, TrimText(text, w - 8), x + w / 2, y, h, mFont.CENTER);
	}

	public static void PaintRewardStrip(mGraphics g, RewardSlot[] slots, int rowIdx, int scrollX, int x, int y, int w, int h, int slotSize, int slotGap)
	{
		PaintRewardStripIntersected(g, slots, rowIdx, scrollX, x, y, w, h, slotSize, slotGap, y, h);
	}

	public static void PaintRewardStripIntersected(
		mGraphics g,
		RewardSlot[] slots,
		int rowIdx,
		int scrollX,
		int x,
		int y,
		int w,
		int h,
		int slotSize,
		int slotGap,
		int parentClipY,
		int parentClipH)
	{
		g.fillRoundRectAlpha(x, y, w, h, 5, Paint.OBSIDIAN_SLOT_BG, 0.95f);
		g.setColor(0x4A5B78);
		g.drawRoundRect(x, y, w, h, 5, 5);

		int clipTop = System.Math.Max(y + 1, parentClipY);
		int clipBottom = System.Math.Min(y + h - 1, parentClipY + parentClipH);
		if (clipBottom <= clipTop) return;

		int prevCX, prevCY, prevCW, prevCH, prevCTX, prevCTY;
		bool prevIsClip = g.getClipState(out prevCX, out prevCY, out prevCW, out prevCH, out prevCTX, out prevCTY);
		g.setClip(x + 2, clipTop, w - 4, clipBottom - clipTop);

		int padLeft = 4;
		int slotY = y + (h - slotSize) / 2;
		for (int i = 0; i < slots.Length; i++)
		{
			int sx = x + padLeft + i * (slotSize + slotGap) - scrollX;
			if (sx + slotSize < x || sx > x + w) continue;
			bool focused = (_focusRow == rowIdx && _focusSlot == i && GameScr.isPaintPhucLoi);
			PaintSingleRewardSlot(g, slots[i], sx, slotY, slotSize, focused);
		}

		// Thanh chỉ báo cuộn ngang siêu gọn nếu có nhiều món quà hơn chiều rộng khung
		int contentW = padLeft * 2 + slots.Length * slotSize + System.Math.Max(0, slots.Length - 1) * slotGap;
		if (contentW > w)
		{
			int trackW = w - 8;
			int thumbW = System.Math.Max(14, trackW * w / contentW);
			int maxScroll = contentW - w;
			int thumbX = x + 4 + (trackW - thumbW) * Clamp(scrollX, 0, maxScroll) / maxScroll;
			g.setColor(0x8FA9C8);
			g.fillRect(thumbX, y + h - 2, thumbW, 1);
		}

		g.restoreClipState(prevIsClip, prevCX, prevCY, prevCW, prevCH, prevCTX, prevCTY);
	}

	public static void PaintSingleRewardSlot(mGraphics g, RewardSlot slot, int x, int y, int size, bool focused)
	{
		bool isRealItem = slot != null && slot.kind == SLOT_ITEM && slot.item != null;
		bool isCurrency = !isRealItem && slot != null && (slot.kind == SLOT_COIN_GKK || slot.kind == SLOT_REAL_COIN || slot.kind == SLOT_LUONG);
		bool unlockedItem = isRealItem && !slot.item.isLock;

		if (isCurrency)
		{
			g.fillRoundRectAlpha(x, y, size, size, 8, 0x2A2011, 0.96f);
			if (focused)
			{
				Paint.PaintObsidianSlotFocus(g, x, y, size, size, 4);
			}
			else
			{
				g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
				g.drawRoundRectThickness(x, y, size, size, 8, 8, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
			}
		}
		else
		{
			Paint.PaintObsidianSlot(g, x, y, size, size, focused, unlockedItem, 4);
			if (isRealItem && slot.item.upgrade >= 12)
			{
				int inSz = System.Math.Max(2, size - 2);
				g.fillRoundRectAlpha(x + 1, y + 1, inSz, inSz, 6, 0xE6A12E, 0.16f);
			}
		}

		if (slot != null && slot.iconId > 0)
		{
			SmallImage.drawSmallImage(g, slot.iconId, x + size / 2, y + size / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
		}
		if (isRealItem && slot.item.upgrade >= 8 && GameScr.instance != null)
		{
			GameScr.instance.paintUpgradeEffect(x + size / 2, y + size / 2, slot.item.upgrade, g);
			if (focused)
			{
				Paint.PaintObsidianSlotFocus(g, x, y, size, size, 4);
			}
			else
			{
				Paint.PaintObsidianSlotBorder(g, x, y, size, size, unlockedItem, 4);
			}
		}
		if (isRealItem && slot.item.isLock)
		{
			Paint.PaintObsidianLockBadge(g, x, y);
		}
		if (slot != null && !string.IsNullOrEmpty(slot.badge))
		{
			int tw = mFont.number_yellow.getWidth(slot.badge);
			mFont.number_yellow.drawString(g, slot.badge, x + size - tw, y + size - mFont.number_yellow.getHeight() + 2, 0);
		}
	}

	public static void PaintOcdTabBtn(mGraphics g, string text, int x, int y, int w, int h, bool active)
	{
		bool held = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
		int bg = active ? 0x4A3214 : (held ? Paint.OBSIDIAN_CARD_ACTIVE : Paint.OBSIDIAN_BTN_BG);
		int border = active ? 0xF2C65E : (held ? 0xC8A458 : 0x4D5B74);
		g.fillRoundRectAlpha(x, y, w, h, 6, bg, 0.97f);
		Paint.PaintTabCardDecor(g, x, y, w, h, active, y * 5 + ((text != null ? text.Length : 0) * 11), true, active ? 3 : 0);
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

	public static void PaintActionBtn(mGraphics g, string text, int x, int y, int w, int h, bool enabled)
	{
		bool held = enabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
		int bg = enabled ? (held ? 0x6E4713 : 0x8F5B18) : 0x252D3A;
		int border = enabled ? 0xF3CB69 : 0x566275;
		g.fillRoundRectAlpha(x, y, w, h, 6, bg, 0.96f);
		Paint.PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, enabled ? 0.21f : 0.08f, (x * 13) ^ (y * 29));
		g.setColor(border);
		g.drawRoundRect(x, y, w, h, 6, 6);
		mFont f = enabled ? mFont.tahoma_7b_yellow : mFont.tahoma_7_grey;
		f.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	public static void PaintClaimedBadge(mGraphics g, string text, int x, int y, int w, int h)
	{
		g.fillRoundRectAlpha(x, y, w, h, 6, 0x182C22, 0.95f);
		Paint.PaintOrganicCardOverlay(g, x + 2, y + 2, w - 4, h - 4, 0.15f, (x * 11) ^ (y * 17));
		g.setColor(0x5AA876);
		g.drawRoundRect(x, y, w, h, 6, 6);
		mFont.tahoma_7b_green.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	// =========================================================================
	// HỖ TRỢ TÍNH TOÁN CUỘN, HỘP THOẠI XÁC NHẬN KHUNG S ("Bạn chắc chứ!!!")
	// =========================================================================
	private static void GetVerticalListMetrics(int vy, int vh, out int listY, out int listH, out int rowCount)
	{
		switch (_selectedTab)
		{
			case 1:
				listY = vy + 27;
				listH = vh - 27;
				rowCount = (_vipFreeRows != null) ? _vipFreeRows.Length : 0;
				break;
			case 2:
				listY = vy;
				listH = vh;
				rowCount = (_vipDonateRows != null) ? _vipDonateRows.Length : 0;
				break;
			case 3:
				listY = vy + 27;
				listH = vh - 27;
				rowCount = (_giftCodeRows != null) ? _giftCodeRows.Length : 0;
				break;
			default:
				listY = vy;
				listH = vh;
				rowCount = 0;
				break;
		}
	}

	private static void DetectHoveredStrip(int vx, int vy, int vw, int listY, int listH, int px, int py, out int stripRow, out int maxScrollX)
	{
		stripRow = -1;
		maxScrollX = 0;

		if (_selectedTab == 0)
		{
			if (_starterLocked || _starterSlots == null || _starterSlots.Length == 0) return;
			int stripX = vx + 6;
			int stripY = vy + 32;
			int stripW = vw - 6 - 54 - 12;
			int stripH = 40;
			if (IsPointIn(stripX, stripY, stripW, stripH, px, py))
			{
				int contentW = 8 + _starterSlots.Length * STARTER_SLOT_SIZE + System.Math.Max(0, _starterSlots.Length - 1) * STARTER_SLOT_GAP;
				maxScrollX = System.Math.Max(0, contentW - stripW);
				if (maxScrollX > 0) stripRow = 0;
			}
			return;
		}

		if ((_selectedTab == 1 || _selectedTab == 2 || _selectedTab == 3) && IsPointIn(vx, listY, vw, listH, px, py))
		{
			int idx = (py - listY + _listScrollY) / CARD_STRIDE;
			RewardSlot[] slots = GetRowSlots(idx);
			if (slots == null || slots.Length == 0) return;
			int cardY = listY + idx * CARD_STRIDE - _listScrollY;
			int stripX = vx + 6;
			int stripY = cardY + 18;
			int stripW = vw - 6 - 54 - 12;
			int stripH = 34;
			if (IsPointIn(stripX, stripY, stripW, stripH, px, py))
			{
				int contentW = 8 + slots.Length * SLOT_SIZE + System.Math.Max(0, slots.Length - 1) * SLOT_GAP;
				maxScrollX = System.Math.Max(0, contentW - stripW);
				if (maxScrollX > 0) stripRow = idx;
			}
		}
	}

	private static RewardSlot[] GetRowSlots(int idx)
	{
		if (idx < 0) return null;
		if (_selectedTab == 1 && _vipFreeRows != null && idx < _vipFreeRows.Length) return _vipFreeRows[idx].slots;
		if (_selectedTab == 2 && _vipDonateRows != null && idx < _vipDonateRows.Length && !_vipDonateRows[idx].locked) return _vipDonateRows[idx].slots;
		if (_selectedTab == 3 && _giftCodeRows != null && idx < _giftCodeRows.Length) return _giftCodeRows[idx].slots;
		return null;
	}

	private static int GetStripScrollX(int rowIdx)
	{
		if (_selectedTab == 0) return _starterScrollX;
		if (rowIdx < 0) return 0;
		if (_selectedTab == 1 && _vipFreeRows != null && rowIdx < _vipFreeRows.Length) return _vipFreeRows[rowIdx].scrollX;
		if (_selectedTab == 2 && _vipDonateRows != null && rowIdx < _vipDonateRows.Length) return _vipDonateRows[rowIdx].scrollX;
		if (_selectedTab == 3 && _giftCodeRows != null && rowIdx < _giftCodeRows.Length) return _giftCodeRows[rowIdx].scrollX;
		return 0;
	}

	private static void SetStripScrollX(int rowIdx, int val)
	{
		if (_selectedTab == 0) { _starterScrollX = val; return; }
		if (rowIdx < 0) return;
		if (_selectedTab == 1 && _vipFreeRows != null && rowIdx < _vipFreeRows.Length) _vipFreeRows[rowIdx].scrollX = val;
		else if (_selectedTab == 2 && _vipDonateRows != null && rowIdx < _vipDonateRows.Length) _vipDonateRows[rowIdx].scrollX = val;
		else if (_selectedTab == 3 && _giftCodeRows != null && rowIdx < _giftCodeRows.Length) _giftCodeRows[rowIdx].scrollX = val;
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

	public static string TrimText(string s, int maxWidth)
	{
		if (string.IsNullOrEmpty(s) || maxWidth <= 12) return string.Empty;
		if (mFont.tahoma_7_white.getWidth(s) <= maxWidth) return s;
		int len = s.Length;
		while (len > 1 && mFont.tahoma_7_white.getWidth(s.Substring(0, len) + "..") > maxWidth)
		{
			len--;
		}
		return s.Substring(0, len) + "..";
	}

	public static bool IsPointIn(int x, int y, int w, int h, int px, int py)
	{
		return px >= x && px <= x + w && py >= y && py <= y + h;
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
			case ACT_INPUT_GIFTCODE:
				_inputGiftCode = inputTxt;
				GameCanvas.endDlg();
				break;
			case ACT_INPUT_AND_SUBMIT_GIFTCODE:
				GameCanvas.endDlg();
				if (!string.IsNullOrEmpty(inputTxt))
				{
					_inputGiftCode = string.Empty;
					Service.gI().sendPhucLoiClaimGiftCode(inputTxt);
				}
				break;
			case ACT_CONFIRM_STARTER:
				GameCanvas.endDlg();
				Service.gI().sendPhucLoiBuyStarter();
				break;
			case ACT_CONFIRM_VIP_FREE:
				GameCanvas.endDlg();
				if (p is int lv)
				{
					Service.gI().sendPhucLoiClaimVipFree(lv);
				}
				break;
			case ACT_CONFIRM_VIP_DONATE:
				GameCanvas.endDlg();
				if (p is int tier)
				{
					Service.gI().sendPhucLoiClaimVipDonate(tier);
				}
				break;
			case ACT_CONFIRM_GIFTCODE_ROW:
				GameCanvas.endDlg();
				if (p is string code && !string.IsNullOrEmpty(code))
				{
					Service.gI().sendPhucLoiClaimGiftCode(code);
				}
				break;
			case ACT_CONFIRM_LINH_KHI_BUY:
				GameCanvas.endDlg();
				Service.gI().sendPhucLoiRestoreLinhKhi();
				break;
		}
	}
}
