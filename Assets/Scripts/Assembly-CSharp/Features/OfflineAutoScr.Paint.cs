using System;
using System.Text;

public partial class OfflineAutoScr
{

	private static void updateKeyOfflineAutoPortrait()
	{
		GameScr gs = GameScr.gI();
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		if (GameCanvas.keyPressedz[13] || GameCanvas.keyPressedz[15])
		{
			GameCanvas.clearKeyPressed();
			gs.resetButton();
			return;
		}

		int boxX = px + 8;
		int boxY = py + 36;
		int boxW = pw - 16;
		int boxH = ph - 74;
		bool releaseBeforeScroll = GameCanvas.isPointerJustRelease;
		ScrollResult sr = null;
		if (_repScroll != null)
		{
			_repScroll.setStyle(PORTRAIT_OFFLINE_ROWS, PORTRAIT_OFFLINE_STEP, boxX + 2, boxY + 2, boxW - 4, boxH - 4, true, 1);
			sr = _repScroll.updateKey();
			_repScroll.updatecm();
		}

		if (releaseBeforeScroll)
		{
			if (Paint.isPointInCloseButtonX(px, py, pw, GameCanvas.px, GameCanvas.py))
			{
				ClearPointer();
				gs.resetButton();
				return;
			}
			int buyW = 76;
			int buyH = 16;
			int buyX = px + pw - 28 - buyW - 4;
			int buyY = py + 5;
			if (GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH))
			{
				ClearPointer();
				if (!_activated)
				{
					GameCanvas.startOKDlg("Tài khoản chưa kích hoạt, không thể mua thời gian Treo OFF.");
					return;
				}
				Command ok = new Command(mResources.OK, _listener, CMD_BUY_INPUT_OK, null);
				GameCanvas.inputDlg.show("Nhập số giờ muốn mua (10.000 Lượng/giờ, 1-720):", ok, TField.INPUT_TYPE_NUMERIC);
				return;
			}
			int startW = 132;
			int startH = 19;
			int startX = px + (pw - startW) / 2;
			int startY = py + ph - 23;
			if (GameCanvas.isPointerHoldIn(startX, startY, startW, startH))
			{
				ClearPointer();
				if (!_loadedFromServer) { GameCanvas.startOKDlg("Đang tải thông tin từ máy chủ, vui lòng đợi giây lát."); return; }
				if (!_activated) { GameCanvas.startOKDlg("Tài khoản chưa kích hoạt! Vui lòng kích hoạt tài khoản trước khi sử dụng Treo OFF."); return; }
				if (!_canStartHere) { GameCanvas.startOKDlg(string.IsNullOrEmpty(_mapErrorMsg) ? "Không thể Treo OFF tại bản đồ này." : _mapErrorMsg); return; }
				if (!cfgHitNormal && !cfgHitElite && !cfgHitChief && !cfgHitTaThu && !cfgHitBoss) { GameCanvas.startOKDlg("Vui lòng tích chọn ít nhất 1 loại quái để đánh."); return; }
				if (_linhKhiRemainSec <= 0 && _freeRemainSec <= 0 && _paidRemainSec <= 0) { GameCanvas.startOKDlg("Bạn đã hết thời gian Treo OFF! Hãy bấm 'Mua thêm giờ' (10.000 Lượng/giờ)."); return; }
				string zoneStartErr;
				if (!ValidateFarmZonesBeforeStart(out zoneStartErr)) { GameCanvas.startOKDlg(zoneStartErr); return; }
				SaveRms();
				GameCanvas.startYesNoDlg(
					"Bạn chắc chứ!!!\nBắt đầu Treo OFF tại bản đồ này? Game sẽ thoát về màn hình đăng nhập.",
					new Command(mResources.YES, _listener, CMD_START_CONFIRM_YES, null),
					new Command(mResources.NO, _listener, CMD_START_CONFIRM_NO, null));
				return;
			}
		}

		if (sr == null || !sr.isFinish || _repScroll.isDownWhenRunning)
		{
			return;
		}
		if (GameCanvas.px < boxX || GameCanvas.px > boxX + boxW || GameCanvas.py < boxY || GameCanvas.py > boxY + boxH)
		{
			return;
		}

		int lx = boxX + 6;
		int rx = boxX + boxW - 6;
		int midX = boxX + boxW / 2 + 2;
		int y0 = boxY + 5;
		int relY = GameCanvas.py - y0 + _repScroll.cmy;
		int row = (relY >= -2) ? (relY / PORTRAIT_OFFLINE_STEP) : -1;
		int tx = GameCanvas.px;

		switch (row)
		{
		case 3:
		{
			int mpX = rx - 32;
			int hpX = mpX - 35;
			if (tx >= mpX - 2)
			{
				ClearPointer();
				GameCanvas.inputDlg.show("Nhập %MP tự bơm (1 - 99):", new Command(mResources.OK, _listener, CMD_INPUT_MP_OK, null), TField.INPUT_TYPE_NUMERIC);
				GameCanvas.inputDlg.tfInput.setText(cfgMpPercent.ToString());
			}
			else if (tx >= hpX - 2)
			{
				ClearPointer();
				GameCanvas.inputDlg.show("Nhập %HP tự bơm (1 - 99):", new Command(mResources.OK, _listener, CMD_INPUT_HP_OK, null), TField.INPUT_TYPE_NUMERIC);
				GameCanvas.inputDlg.tfInput.setText(cfgHpPercent.ToString());
			}
			else
			{
				ClearPointer();
				cfgAutoHpMp = !cfgAutoHpMp;
				SaveRms();
			}
			break;
		}
		case 4:
		{
			int foodX = rx - 42;
			ClearPointer();
			if (tx >= foodX - 2) CycleFoodLevel();
			else cfgAutoFood = !cfgAutoFood;
			SaveRms();
			break;
		}
		case 5:
			ClearPointer();
			if (tx >= midX - 4) cfgUseClone = !cfgUseClone;
			else cfgAutoBuffSkills = !cfgAutoBuffSkills;
			SaveRms();
			break;
		case 6:
			ClearPointer();
			cfgSuicideOnNoMp = !cfgSuicideOnNoMp;
			SaveRms();
			break;
		case 7:
		{
			int skIdX = rx - 26;
			ClearPointer();
			if (tx >= skIdX - 2)
			{
				GameCanvas.inputDlg.show(BuildSkillHelpPrompt(), new Command(mResources.OK, _listener, CMD_INPUT_SKILL_OK, null), TField.INPUT_TYPE_NUMERIC);
				if (cfgAttackSkillId > 0) GameCanvas.inputDlg.tfInput.setText(cfgAttackSkillId.ToString());
			}
			else
			{
				CycleAttackSkill();
				SaveRms();
			}
			break;
		}
		case 8:
		{
			int aiBtnX = rx - 54;
			ClearPointer();
			if (tx >= aiBtnX - 2)
			{
				GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm tự dùng (cách nhau dấu phẩy, vd: 275,276,538):", new Command(mResources.OK, _listener, CMD_INPUT_AUTO_ITEM_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgAutoUseItemIds ?? string.Empty);
			}
			else
			{
				cfgAutoUseItems = !cfgAutoUseItems;
				SaveRms();
			}
			break;
		}
		case 9:
		{
			ClearPointer();
			if (!serverSupportsV2)
			{
				GameCanvas.startOKDlg("Máy chủ hiện chưa hỗ trợ chọn khu Treo OFF.");
				break;
			}
			if (!_mapCanChangeZone)
			{
				GameCanvas.startOKDlg("Bản đồ này không cho phép chuyển khu.");
				break;
			}
			int zBtnX = rx - 74;
			if (tx >= zBtnX - 2)
			{
				GameCanvas.inputDlg.show(BuildZoneHelpPrompt(), new Command(mResources.OK, _listener, CMD_INPUT_FARM_ZONES_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgFarmZones ?? string.Empty);
			}
			else
			{
				cfgUseFarmZones = !cfgUseFarmZones;
				SaveRms();
			}
			break;
		}
		case 11:
		{
			int mobBtnX = rx - 52;
			ClearPointer();
			if (tx >= mobBtnX - 2)
			{
				GameCanvas.inputDlg.show(BuildMobMapHelpPrompt(), new Command(mResources.OK, _listener, CMD_INPUT_MOB_IDS_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgMobIds ?? string.Empty);
			}
			else
			{
				cfgUseMobIdFilter = !cfgUseMobIdFilter;
				SaveRms();
			}
			break;
		}
		case 12:
			ClearPointer();
			if (tx >= midX - 4) cfgHitElite = !cfgHitElite;
			else cfgHitNormal = !cfgHitNormal;
			SaveRms();
			break;
		case 13:
			ClearPointer();
			if (tx >= midX - 4) cfgHitTaThu = !cfgHitTaThu;
			else cfgHitChief = !cfgHitChief;
			SaveRms();
			break;
		case 14:
			ClearPointer();
			cfgHitBoss = !cfgHitBoss;
			SaveRms();
			break;
		case 16:
			ClearPointer();
			cfgLootNothing = !cfgLootNothing;
			if (cfgLootNothing) { cfgLootGood = false; cfgLootAll = false; cfgLootById = false; }
			else if (!cfgLootGood && !cfgLootAll && !cfgLootById) cfgLootGood = true;
			SaveRms();
			break;
		case 17:
			ClearPointer();
			cfgLootNothing = false;
			if (tx >= midX - 4) { cfgLootAll = !cfgLootAll; if (cfgLootAll) cfgLootGood = false; }
			else { cfgLootGood = !cfgLootGood; if (cfgLootGood) cfgLootAll = false; }
			SaveRms();
			break;
		case 18:
		{
			int lootBtnX = rx - 52;
			ClearPointer();
			if (!cfgLootNothing && cfgLootById && tx >= lootBtnX - 2)
			{
				GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, _listener, CMD_INPUT_LOOT_IDS_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgLootItemIds ?? string.Empty);
			}
			else if (!cfgLootNothing)
			{
				cfgLootById = !cfgLootById;
				SaveRms();
			}
			break;
		}
		}
	}

	private static void paintOfflineAutoXL(mGraphics g)
	{
		if (GameCanvas.isPortraitUI())
		{
			paintOfflineAutoPortrait(g);
			return;
		}
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		Paint.paintCloseButtonX(g, px, py, pw, Paint.isDownCloseButtonX(px, py, pw));

		// --- Top Strip: Title + Quota Time + Buy Hours button ---
		int topY = py + 6;
		mFont.tahoma_7b_yellow.drawString(g, "TREO OFF", px + 10, topY + 3, mFont.LEFT);

		string timeStr = BuildQuotaSummaryText();
		mFont timeFont = !_activated
			? mFont.tahoma_7_red
			: (_linhKhiRemainSec > 0 ? mFont.tahoma_7_green : mFont.tahoma_7_white);
		timeFont.drawString(g, timeStr, px + 68, topY + 3, mFont.LEFT);

		int buyW = 78;
		int buyH = 17;
		int buyX = px + pw - 28 - buyW - 4;
		int buyY = py + 5;
		bool buyHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH);
		Paint.PaintObsidianButton(g, buyX, buyY, buyW, buyH, buyHold, 5, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Mua thêm giờ", buyX + buyW / 2, buyY, buyH, mFont.CENTER);

		// --- Main 2-Column Content Area ---
		int boxY = py + 27;
		int boxH = ph - 56; // 230 - 56 = 174px
		int gap = 6;
		int colW = (pw - 16 - gap) / 2;
		int leftX = px + 8;
		int rightX = leftX + colW + gap;

		Paint.paintSubFrame(g, leftX, boxY, colW, boxH, 6);
		Paint.paintSubFrame(g, rightX, boxY, colW, boxH, 6);

		// === LEFT COLUMN: Survival, Skills & Farm Zones (9 clean rows @ 18px) ===
		int rowStep = 18;
		int ly = boxY + 5;

		// Row 0: Hồi Sinh Lượng (always checked & locked)
		GameCanvas.paintz.paintCheckPass(g, leftX + 6, ly + 1, true, false);
		mFont.tahoma_7b_white.drawString(g, "Hồi Sinh Lượng", leftX + 22, ly, mFont.LEFT);
		mFont.tahoma_7_yellow.drawString(g, "Bắt buộc·Hết lượng dừng", leftX + 102, ly + 1, mFont.LEFT);

		// Row 1: Chết quá [15] lần tự dừng (DISABLED & LOCKED visuals)
		int r1Y = ly + rowStep * 1;
		g.fillRoundRectAlpha(leftX + 6, r1Y + 1, 13, 13, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.85f);
		g.setColor(0x555E6E);
		g.drawRoundRect(leftX + 6, r1Y + 1, 13, 13, 4, 4);
		mFont.tahoma_7_grey.drawString(g, "Chết quá", leftX + 22, r1Y + 1, mFont.LEFT);
		g.fillRoundRectAlpha(leftX + 68, r1Y, 24, 14, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.75f);
		g.setColor(0x4E5766);
		g.drawRoundRect(leftX + 68, r1Y, 24, 14, 4, 4);
		mFont.tahoma_7_grey.drawStringVCenter(g, cfgMaxDeaths.ToString(), leftX + 80, r1Y, 14, mFont.CENTER);
		mFont.tahoma_7_grey.drawString(g, "lần dừng (Khóa)", leftX + 95, r1Y + 1, mFont.LEFT);

		// Row 2: Auto HP, MP + [%HP] [%MP]
		int r2Y = ly + rowStep * 2;
		DrawCheckbox(g, leftX + 6, r2Y, "Auto HP, MP", cfgAutoHpMp, 86, true);
		int hpBoxX = leftX + 94;
		int mpBoxX = leftX + 132;
		bool hpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(hpBoxX, r2Y - 1, 34, 16);
		Paint.PaintObsidianInputBox(g, hpBoxX, r2Y, 34, 14, cfgAutoHpMp, Paint.OBSIDIAN_GOLD_BORDER, hpHold);
		(cfgAutoHpMp ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, cfgHpPercent + "%", hpBoxX + 17, r2Y, 14, mFont.CENTER);
		bool mpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(mpBoxX, r2Y - 1, 34, 16);
		Paint.PaintObsidianInputBox(g, mpBoxX, r2Y, 34, 14, cfgAutoHpMp, Paint.OBSIDIAN_GOLD_BORDER, mpHold);
		(cfgAutoHpMp ? mFont.tahoma_7_blue1 : mFont.tahoma_7_silver).drawStringVCenter(g, cfgMpPercent + "%", mpBoxX + 17, r2Y, 14, mFont.CENTER);

		// Row 3: Auto dùng thức ăn + [Lv.70]
		int r3Y = ly + rowStep * 3;
		DrawCheckbox(g, leftX + 6, r3Y, "Auto dùng thức ăn", cfgAutoFood, 114, true);
		int foodX = leftX + 124;
		bool foodHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(foodX, r3Y - 1, 42, 16);
		Paint.PaintObsidianButton(g, foodX, r3Y - 1, 42, 15, foodHold, 4, cfgAutoFood);
		(cfgAutoFood ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Lv." + cfgFoodLevel, foodX + 21, r3Y - 1, 15, mFont.CENTER);

		// Row 4: Chiêu hỗ trợ + Phân thân
		int r4Y = ly + rowStep * 4;
		DrawCheckbox(g, leftX + 6, r4Y, "Chiêu hỗ trợ", cfgAutoBuffSkills, 90, true);
		DrawCheckbox(g, leftX + 102, r4Y, "Phân thân", cfgUseClone, 90, true);

		// Row 5: Tự sát khi hết MP
		int r5Y = ly + rowStep * 5;
		DrawCheckbox(g, leftX + 6, r5Y, "Tự sát khi hết MP", cfgSuicideOnNoMp, 140, true);

		// Row 6: Skill đánh + selector pill + ID mini btn
		int r6Y = ly + rowStep * 6;
		mFont.tahoma_7_white.drawString(g, "Skill:", leftX + 8, r6Y + 1, mFont.LEFT);
		int skBtnX = leftX + 38;
		int skBtnW = colW - 72;
		bool skHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(skBtnX, r6Y - 1, skBtnW, 16);
		Paint.PaintObsidianButton(g, skBtnX, r6Y - 1, skBtnW, 15, skHold, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, TrimLabel(GetSelectedSkillLabel(), 18), skBtnX + skBtnW / 2, r6Y - 1, 15, mFont.CENTER);
		int skIdX = skBtnX + skBtnW + 3;
		bool skIdHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(skIdX, r6Y - 1, 24, 16);
		Paint.PaintObsidianButton(g, skIdX, r6Y - 1, 24, 15, skIdHold, 4, true);
		mFont.tahoma_7_white.drawStringVCenter(g, "ID", skIdX + 12, r6Y - 1, 15, mFont.CENTER);

		// Row 7: Auto dùng vật phẩm + [Nhập ID]
		int r7Y = ly + rowStep * 7;
		DrawCheckbox(g, leftX + 6, r7Y, "Auto dùng item", cfgAutoUseItems, 96, true);
		int autoItBtnX = leftX + 106;
		int autoItBtnW = 54;
		bool aiHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(autoItBtnX, r7Y - 1, autoItBtnW, 16);
		Paint.PaintObsidianButton(g, autoItBtnX, r7Y - 1, autoItBtnW, 15, aiHold, 4, cfgAutoUseItems);
		(cfgAutoUseItems ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", autoItBtnX + autoItBtnW / 2, r7Y - 1, 15, mFont.CENTER);
		int aiCount = CountIdTokens(cfgAutoUseItemIds);
		if (aiCount > 0)
		{
			mFont.tahoma_7_green.drawString(g, "(" + aiCount + ")", autoItBtnX + autoItBtnW + 4, r7Y + 1, mFont.LEFT);
		}

		// Row 8: Chọn khu + [5 8 12 / Nhập khu]
		int r8Y = ly + rowStep * 8;
		bool zoneCtrlEnabled = serverSupportsV2 && _mapCanChangeZone;
		string zChkLbl = zoneCtrlEnabled ? "Chọn khu" : "Khu cố định";
		DrawCheckbox(g, leftX + 6, r8Y, zChkLbl, zoneCtrlEnabled && cfgUseFarmZones, 78, zoneCtrlEnabled);
		int zBtnX = leftX + 86;
		int zBtnW = colW - 94;
		bool zHold = zoneCtrlEnabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(zBtnX, r8Y - 1, zBtnW, 16);
		Paint.PaintObsidianButton(g, zBtnX, r8Y - 1, zBtnW, 15, zHold, 4, zoneCtrlEnabled && cfgUseFarmZones);
		string zBtnTxt = string.IsNullOrEmpty(cfgFarmZones) ? "Nhập khu" : TrimToWidth(mFont.tahoma_7_yellow, cfgFarmZones, zBtnW - 6);
		((zoneCtrlEnabled && cfgUseFarmZones) ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, zBtnTxt, zBtnX + zBtnW / 2, r8Y - 1, 15, mFont.CENTER);

		// === RIGHT COLUMN: Combat (Part 1 + Part 2 AND) + Loot (4 modes) ===
		int ry = boxY + 5;
		mFont.tahoma_7b_yellow.drawString(g, "ĐÁNH QUÁI", rightX + 8, ry, mFont.LEFT);
		mFont.tahoma_7_silver.drawString(g, "(ID và Loại)", rightX + 66, ry, mFont.LEFT);

		// Part 1: ID quái + [Nhập ID] + count/Full map
		int mIdY = ry + 16;
		DrawCheckbox(g, rightX + 6, mIdY, "ID quái", cfgUseMobIdFilter, 58, true);
		int mobBtnX = rightX + 68;
		int mobBtnW = 52;
		bool mobBtnHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(mobBtnX, mIdY - 1, mobBtnW, 16);
		Paint.PaintObsidianButton(g, mobBtnX, mIdY - 1, mobBtnW, 15, mobBtnHold, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Nhập ID", mobBtnX + mobBtnW / 2, mIdY - 1, 15, mFont.CENTER);
		int mobCnt = CountIdTokens(cfgMobIds);
		string mobHint = (!cfgUseMobIdFilter || mobCnt == 0) ? "Full map" : (mobCnt + " ID");
		(cfgUseMobIdFilter && mobCnt > 0 ? mFont.tahoma_7_green : mFont.tahoma_7_silver).drawString(g, mobHint, mobBtnX + mobBtnW + 5, mIdY + 1, mFont.LEFT);

		// Part 2: 5 Mob Types (2 columns x 3 rows)
		int mt1Y = ry + 36;
		int mt2Y = ry + 54;
		int mt3Y = ry + 72;
		int rightCol2X = rightX + colW / 2 + 2;
		DrawCheckbox(g, rightX + 6, mt1Y, "Quái thường", cfgHitNormal, 90, true);
		DrawCheckbox(g, rightCol2X, mt1Y, "Tinh anh", cfgHitElite, 86, true);
		DrawCheckbox(g, rightX + 6, mt2Y, "Thủ lĩnh", cfgHitChief, 90, true);
		DrawCheckbox(g, rightCol2X, mt2Y, "Tà thú", cfgHitTaThu, 86, true);
		DrawCheckbox(g, rightX + 6, mt3Y, "Boss", cfgHitBoss, 90, true);

		// Divider
		int divY = ry + 91;
		g.setColor(Paint.OBSIDIAN_SUB_BORDER);
		g.fillRect(rightX + 8, divY, colW - 16, 1);

		// Section 2: NHẶT ĐỒ (4 checkboxes)
		int lootHdrY = divY + 4;
		mFont.tahoma_7b_yellow.drawString(g, "NHẶT ĐỒ", rightX + 8, lootHdrY, mFont.LEFT);

		int l1Y = lootHdrY + 15;
		int l2Y = lootHdrY + 33;
		int l3Y = lootHdrY + 51;
		DrawCheckbox(g, rightX + 6, l1Y, "Không nhặt gì", cfgLootNothing, 120, true);
		DrawCheckbox(g, rightX + 6, l2Y, "Nhặt đồ Xịn", cfgLootGood, 90, !cfgLootNothing);
		DrawCheckbox(g, rightCol2X, l2Y, "Nhặt tất cả", cfgLootAll, 86, !cfgLootNothing);
		DrawCheckbox(g, rightX + 6, l3Y, "Nhặt theo ID", cfgLootById, 86, !cfgLootNothing);

		int lootBtnX = rightX + 96;
		int lootBtnW = 52;
		bool lootBtnEnabled = !cfgLootNothing && cfgLootById;
		bool lootBtnHold = lootBtnEnabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lootBtnX, l3Y - 1, lootBtnW, 16);
		Paint.PaintObsidianButton(g, lootBtnX, l3Y - 1, lootBtnW, 15, lootBtnHold, 4, lootBtnEnabled);
		(lootBtnEnabled ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", lootBtnX + lootBtnW / 2, l3Y - 1, 15, mFont.CENTER);
		int lootCnt = CountIdTokens(cfgLootItemIds);
		if (lootBtnEnabled && lootCnt > 0)
		{
			mFont.tahoma_7_green.drawString(g, "(" + lootCnt + ")", lootBtnX + lootBtnW + 4, l3Y + 1, mFont.LEFT);
		}

		// --- Bottom Strip: Status hint + prominent gold-bordered "Bắt đầu TREO" button ---
		int botY = py + ph - 25;
		int startW = 114;
		int startH = 20;
		int startX = px + pw - 10 - startW;

		string statusHint;
		mFont statusFont;
		if (!_loadedFromServer)
		{
			statusHint = "Đang đồng bộ dữ liệu...";
			statusFont = mFont.tahoma_7_silver;
		}
		else if (!_activated)
		{
			statusHint = "Tài khoản chưa kích hoạt!";
			statusFont = mFont.tahoma_7_red;
		}
		else if (!_canStartHere)
		{
			statusHint = TrimLabel(_mapErrorMsg, 48);
			statusFont = mFont.tahoma_7_red;
		}
		else
		{
			statusHint = "Tốc độ 100ms · Lưu cài đặt riêng từng Tab";
			statusFont = mFont.tahoma_7_silver;
		}
		statusFont.drawStringVCenter(g, statusHint, px + 10, botY, startH, mFont.LEFT);

		bool canClickStart = _loadedFromServer && _activated && _canStartHere;
		bool startHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(startX, botY, startW, startH);
		Paint.PaintObsidianButton(g, startX, botY, startW, startH, startHold || canClickStart, 5, canClickStart);
		if (canClickStart)
		{
			g.setColor(Paint.OBSIDIAN_GOLD_BRIGHT);
			g.drawRoundRect(startX, botY, startW, startH, 10, 10);
		}
		(canClickStart ? mFont.tahoma_7b_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Bắt đầu TREO", startX + startW / 2, botY, startH, mFont.CENTER);
	}

	private static void updateKeyOfflineAutoXL()
	{
		if (GameCanvas.isPortraitUI())
		{
			updateKeyOfflineAutoPortrait();
			return;
		}
		GameScr gs = GameScr.gI();
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		if (GameCanvas.keyPressedz[13] || GameCanvas.keyPressedz[15])
		{
			GameCanvas.clearKeyPressed();
			gs.resetButton();
			return;
		}

		if (!GameCanvas.isPointerJustRelease)
		{
			return;
		}

		// Close X button
		if (Paint.isPointInCloseButtonX(px, py, pw, GameCanvas.px, GameCanvas.py))
		{
			ClearPointer();
			gs.resetButton();
			return;
		}

		// Buy Hours button
		int buyW = 78;
		int buyH = 17;
		int buyX = px + pw - 28 - buyW - 4;
		int buyY = py + 5;
		if (GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH))
		{
			ClearPointer();
			if (!_activated)
			{
				GameCanvas.startOKDlg("Tài khoản chưa kích hoạt, không thể mua thời gian Treo OFF.");
				return;
			}
			Command ok = new Command(mResources.OK, _listener, CMD_BUY_INPUT_OK, null);
			GameCanvas.inputDlg.show("Nhập số giờ muốn mua (10.000 Lượng/giờ, 1-720):", ok, TField.INPUT_TYPE_NUMERIC);
			return;
		}

		// Bottom Start button
		int botY = py + ph - 25;
		int startW = 114;
		int startH = 20;
		int startX = px + pw - 10 - startW;
		if (GameCanvas.isPointerHoldIn(startX, botY, startW, startH))
		{
			ClearPointer();
			if (!_loadedFromServer)
			{
				GameCanvas.startOKDlg("Đang tải thông tin từ máy chủ, vui lòng đợi giây lát.");
				return;
			}
			if (!_activated)
			{
				GameCanvas.startOKDlg("Tài khoản chưa kích hoạt! Vui lòng kích hoạt tài khoản trước khi sử dụng Treo OFF.");
				return;
			}
			if (!_canStartHere)
			{
				GameCanvas.startOKDlg(string.IsNullOrEmpty(_mapErrorMsg) ? "Không thể Treo OFF tại bản đồ này." : _mapErrorMsg);
				return;
			}
			if (!cfgHitNormal && !cfgHitElite && !cfgHitChief && !cfgHitTaThu && !cfgHitBoss)
			{
				GameCanvas.startOKDlg("Vui lòng tích chọn ít nhất 1 loại quái để đánh.");
				return;
			}
			if (_linhKhiRemainSec <= 0 && _freeRemainSec <= 0 && _paidRemainSec <= 0)
			{
				GameCanvas.startOKDlg("Bạn đã hết thời gian Treo OFF! Hãy bấm 'Mua thêm giờ' (10.000 Lượng/giờ).");
				return;
			}
			string zoneStartErr;
			if (!ValidateFarmZonesBeforeStart(out zoneStartErr))
			{
				GameCanvas.startOKDlg(zoneStartErr);
				return;
			}
			SaveRms();
			GameCanvas.startYesNoDlg(
				"Bạn chắc chứ!!!\nBắt đầu Treo OFF tại bản đồ này? Game sẽ thoát về màn hình đăng nhập.",
				new Command(mResources.YES, _listener, CMD_START_CONFIRM_YES, null),
				new Command(mResources.NO, _listener, CMD_START_CONFIRM_NO, null));
			return;
		}

		int boxY = py + 27;
		int gap = 6;
		int colW = (pw - 16 - gap) / 2;
		int leftX = px + 8;
		int rightX = leftX + colW + gap;
		int rowStep = 18;
		int ly = boxY + 5;

		// Left Row 0 (HSL locked) & Row 1 (Max deaths locked disabled) -> ignore clicks cleanly!

		// Left Row 2: Auto HP, MP + [%HP] [%MP]
		int r2Y = ly + rowStep * 2;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r2Y - 2, 86, 18))
		{
			ClearPointer();
			cfgAutoHpMp = !cfgAutoHpMp;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 94, r2Y - 2, 34, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_HP_OK, null);
			GameCanvas.inputDlg.show("Nhập %HP tự bơm (1 - 99):", ok, TField.INPUT_TYPE_NUMERIC);
			GameCanvas.inputDlg.tfInput.setText(cfgHpPercent.ToString());
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 132, r2Y - 2, 34, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_MP_OK, null);
			GameCanvas.inputDlg.show("Nhập %MP tự bơm (1 - 99):", ok, TField.INPUT_TYPE_NUMERIC);
			GameCanvas.inputDlg.tfInput.setText(cfgMpPercent.ToString());
			return;
		}

		// Left Row 3: Auto Food + Level cycle
		int r3Y = ly + rowStep * 3;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r3Y - 2, 114, 18))
		{
			ClearPointer();
			cfgAutoFood = !cfgAutoFood;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 124, r3Y - 2, 44, 18))
		{
			ClearPointer();
			CycleFoodLevel();
			SaveRms();
			return;
		}

		// Left Row 4: Chiêu hỗ trợ + Phân thân
		int r4Y = ly + rowStep * 4;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r4Y - 2, 92, 18))
		{
			ClearPointer();
			cfgAutoBuffSkills = !cfgAutoBuffSkills;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 100, r4Y - 2, 94, 18))
		{
			ClearPointer();
			cfgUseClone = !cfgUseClone;
			SaveRms();
			return;
		}

		// Left Row 5: Tự sát khi hết MP
		int r5Y = ly + rowStep * 5;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r5Y - 2, 140, 18))
		{
			ClearPointer();
			cfgSuicideOnNoMp = !cfgSuicideOnNoMp;
			SaveRms();
			return;
		}

		// Left Row 6: Skill selector pill + ID button
		int r6Y = ly + rowStep * 6;
		int skBtnX = leftX + 38;
		int skBtnW = colW - 72;
		if (GameCanvas.isPointerHoldIn(skBtnX, r6Y - 2, skBtnW, 18))
		{
			ClearPointer();
			CycleAttackSkill();
			SaveRms();
			return;
		}
		int skIdX = skBtnX + skBtnW + 3;
		if (GameCanvas.isPointerHoldIn(skIdX, r6Y - 2, 26, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_SKILL_OK, null);
			GameCanvas.inputDlg.show(BuildSkillHelpPrompt(), ok, TField.INPUT_TYPE_NUMERIC);
			if (cfgAttackSkillId > 0)
			{
				GameCanvas.inputDlg.tfInput.setText(cfgAttackSkillId.ToString());
			}
			return;
		}

		// Left Row 7: Auto dùng item + [Nhập ID]
		int r7Y = ly + rowStep * 7;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r7Y - 2, 96, 18))
		{
			ClearPointer();
			cfgAutoUseItems = !cfgAutoUseItems;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 106, r7Y - 2, 54, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_AUTO_ITEM_OK, null);
			GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm tự dùng (cách nhau dấu phẩy, vd: 275,276,538):", ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgAutoUseItemIds ?? string.Empty);
			return;
		}

		// Left Row 8: Chọn khu + [Nhập khu]
		int r8Y = ly + rowStep * 8;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r8Y - 2, 80, 17))
		{
			ClearPointer();
			if (!serverSupportsV2)
			{
				GameCanvas.startOKDlg("Máy chủ hiện chưa hỗ trợ chọn khu Treo OFF.");
				return;
			}
			if (!_mapCanChangeZone)
			{
				GameCanvas.startOKDlg("Bản đồ này không cho phép chuyển khu.");
				return;
			}
			cfgUseFarmZones = !cfgUseFarmZones;
			SaveRms();
			return;
		}
		int zBtnX = leftX + 86;
		int zBtnW = colW - 94;
		if (GameCanvas.isPointerHoldIn(zBtnX, r8Y - 2, zBtnW, 17))
		{
			ClearPointer();
			if (!serverSupportsV2)
			{
				GameCanvas.startOKDlg("Máy chủ hiện chưa hỗ trợ chọn khu Treo OFF.");
				return;
			}
			if (!_mapCanChangeZone)
			{
				GameCanvas.startOKDlg("Bản đồ này không cho phép chuyển khu.");
				return;
			}
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_FARM_ZONES_OK, null);
			GameCanvas.inputDlg.show(BuildZoneHelpPrompt(), ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgFarmZones ?? string.Empty);
			return;
		}

		// Right Column: Combat
		int ry = boxY + 5;
		int mIdY = ry + 16;
		if (GameCanvas.isPointerHoldIn(rightX + 4, mIdY - 2, 60, 18))
		{
			ClearPointer();
			cfgUseMobIdFilter = !cfgUseMobIdFilter;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 68, mIdY - 2, 52, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_MOB_IDS_OK, null);
			GameCanvas.inputDlg.show(BuildMobMapHelpPrompt(), ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgMobIds ?? string.Empty);
			return;
		}

		int mt1Y = ry + 36;
		int mt2Y = ry + 54;
		int mt3Y = ry + 72;
		int rightCol2X = rightX + colW / 2 + 2;
		if (GameCanvas.isPointerHoldIn(rightX + 4, mt1Y - 2, 92, 17))
		{
			ClearPointer();
			cfgHitNormal = !cfgHitNormal;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightCol2X - 2, mt1Y - 2, 88, 17))
		{
			ClearPointer();
			cfgHitElite = !cfgHitElite;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, mt2Y - 2, 92, 17))
		{
			ClearPointer();
			cfgHitChief = !cfgHitChief;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightCol2X - 2, mt2Y - 2, 88, 17))
		{
			ClearPointer();
			cfgHitTaThu = !cfgHitTaThu;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, mt3Y - 2, 92, 17))
		{
			ClearPointer();
			cfgHitBoss = !cfgHitBoss;
			SaveRms();
			return;
		}

		// Right Column: Loot (4 modes)
		int divY = ry + 91;
		int lootHdrY = divY + 4;
		int l1Y = lootHdrY + 15;
		int l2Y = lootHdrY + 33;
		int l3Y = lootHdrY + 51;

		if (GameCanvas.isPointerHoldIn(rightX + 4, l1Y - 2, 120, 17))
		{
			ClearPointer();
			cfgLootNothing = !cfgLootNothing;
			if (cfgLootNothing)
			{
				cfgLootGood = false;
				cfgLootAll = false;
				cfgLootById = false;
			}
			else if (!cfgLootGood && !cfgLootAll && !cfgLootById)
			{
				cfgLootGood = true;
			}
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, l2Y - 2, 92, 17))
		{
			ClearPointer();
			cfgLootNothing = false;
			cfgLootGood = !cfgLootGood;
			if (cfgLootGood) cfgLootAll = false;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightCol2X - 2, l2Y - 2, 88, 17))
		{
			ClearPointer();
			cfgLootNothing = false;
			cfgLootAll = !cfgLootAll;
			if (cfgLootAll) cfgLootGood = false;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, l3Y - 2, 88, 17))
		{
			ClearPointer();
			if (!cfgLootNothing)
			{
				cfgLootById = !cfgLootById;
				SaveRms();
			}
			return;
		}
		if (!cfgLootNothing && cfgLootById && GameCanvas.isPointerHoldIn(rightX + 96, l3Y - 2, 54, 17))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_LOOT_IDS_OK, null);
			GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgLootItemIds ?? string.Empty);
			return;
		}
	}

	// ==================== HARVEST REPORT PANEL (SIZE XL - 3 COLUMNS) ====================

	private static void paintReportPanel(mGraphics g)
	{
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		Paint.paintCloseButtonX(g, px, py, pw, Paint.isDownCloseButtonX(px, py, pw));

		mFont.tahoma_7b_yellow.drawString(g, "BÁO CÁO THU HOẠCH TREO OFF", px + pw / 2, py + 8, mFont.CENTER);

		// Summary sub-box: màn dọc xếp 2 cột x 5 dòng thoáng; màn ngang giữ nguyên 3 cột
		bool portRep = GameCanvas.isPortraitUI();
		int sumX = px + 8;
		int sumY = py + 26;
		int sumW = pw - 16;
		int sumH = portRep ? 80 : 58;
		Paint.paintSubFrame(g, sumX, sumY, sumW, sumH, 6);

		string timeText = "Thời gian: " + FormatDuration(_repDurationSec);
		string expText = "Exp: +" + FormatLong(_repExpGained) + (_repLevelsGained > 0 ? (" (+" + _repLevelsGained + " Lv)") : string.Empty);
		string yenText = "Yên: +" + FormatLong(_repYenGained);
		string xuText = (_repValidFields & 1) != 0 ? ("Xu: +" + FormatLong(_repXuGained)) : "Xu: --";
		string luongText = (_repValidFields & 2) != 0 ? ("Lượng: +" + FormatLong(_repLuongGained)) : "Lượng: --";
		string coinText = "CoinGKK: +" + FormatLong(_repCoinGkkGained);
		string reasonText = "Lí do: " + _repStopReason;
		string deathText = "Hi sinh: " + _repDeaths + " lần";
		string mobText = (_repValidFields & 4) != 0
			? ("Quái: " + _repNormalKills + "-" + _repEliteKills + "-" + _repChiefKills)
			: ("Quái: " + FormatLong(_repMobsKilled));

		if (portRep)
		{
			int colW2 = sumW / 2;
			int c1X = sumX + 6;
			int c2X = sumX + colW2 + 6;
			int maxW1 = colW2 - 10;
			int maxW2 = (sumX + sumW) - c2X - 4;
			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(sumX + colW2, sumY + 5, 1, sumH - 10);
			int ry0 = sumY + 5;
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, timeText, maxW1), c1X, ry0 + 0 * 14, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, expText, maxW1), c1X, ry0 + 1 * 14, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, yenText, maxW1), c1X, ry0 + 2 * 14, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, xuText, maxW1), c1X, ry0 + 3 * 14, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, luongText, maxW1), c1X, ry0 + 4 * 14, mFont.LEFT);

			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, coinText, maxW2), c2X, ry0 + 0 * 14, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, reasonText, maxW2), c2X, ry0 + 1 * 14, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, deathText, maxW2), c2X, ry0 + 2 * 14, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, mobText, maxW2), c2X, ry0 + 3 * 14, mFont.LEFT);
		}
		else
		{
			int colW = sumW / 3;
			int col1X = sumX + 6;
			int col2X = sumX + colW + 6;
			int col3X = sumX + colW * 2 + 6;
			int col1MaxW = colW - 10;
			int col2MaxW = colW - 10;
			int col3MaxW = (sumX + sumW) - col3X - 4;
			int r1Y = sumY + 6;
			int r2Y = sumY + 22;
			int r3Y = sumY + 38;

			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(sumX + colW, sumY + 5, 1, sumH - 10);
			g.fillRect(sumX + colW * 2, sumY + 5, 1, sumH - 10);

			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, timeText, col1MaxW), col1X, r1Y, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, expText, col1MaxW), col1X, r2Y, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, yenText, col1MaxW), col1X, r3Y, mFont.LEFT);

			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, xuText, col2MaxW), col2X, r1Y, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, luongText, col2MaxW), col2X, r2Y, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, coinText, col2MaxW), col2X, r3Y, mFont.LEFT);

			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, reasonText, col3MaxW), col3X, r1Y, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, deathText, col3MaxW), col3X, r2Y, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, mobText, col3MaxW), col3X, r3Y, mFont.LEFT);
		}

		// Items sub-box (scrollable)
		int listX = px + 8;
		int listY = sumY + sumH + 6;
		int listW = pw - 16;
		int listH = ph - (listY - py) - 10;
		Paint.paintSubFrame(g, listX, listY, listW, listH, 6);

		if (_repItems == null || _repItems.Length == 0)
		{
			mFont.tahoma_7_silver.drawStringVCenter(g, "Không có vật phẩm mới thu hoạch trong phiên này.", listX + listW / 2, listY, listH, mFont.CENTER);
			return;
		}

		int rowH = 22;
		int cols = portRep ? 1 : 2;
		int rows = (_repItems.Length + cols - 1) / cols;
		_repScroll.setStyle(rows, rowH, listX + 2, listY + 2, listW - 4, listH - 4, true, 1);
		_repScroll.setClip(g, listX + 2, listY + 2, listW - 4, listH - 4);

		int cellW = (cols == 1) ? (listW - 12) : ((listW - 12) / 2);
		for (int i = 0; i < _repItems.Length; i++)
		{
			int row = i / cols;
			int col = i % cols;
			int ix = listX + 6 + col * (cellW + 4);
			int iy = listY + 4 + row * rowH;
			ReportItem it = _repItems[i];
			if (it.iconId > 0)
			{
				SmallImage.drawSmallImage(g, it.iconId, ix + 9, iy + 9, 0, StaticObj.VCENTER_HCENTER);
			}
			string qtyStr = "x" + FormatLong(it.qty);
			int qtyW = mFont.tahoma_7_yellow.getWidth(qtyStr);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, it.name, cellW - 28 - qtyW), ix + 22, iy + 4, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, qtyStr, ix + cellW - 4, iy + 4, mFont.RIGHT);
		}
		GameScr.resetTranslate(g);
	}

	private static void updateKeyReportPanel()
	{
		GameScr gs = GameScr.gI();
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;

		if (_repScroll != null)
		{
			_repScroll.updateKey();
			_repScroll.updatecm();
		}

		if (GameCanvas.keyPressedz[13] || GameCanvas.keyPressedz[15])
		{
			GameCanvas.clearKeyPressed();
			gs.resetButton();
			return;
		}
		if (GameCanvas.isPointerJustRelease && Paint.isPointInCloseButtonX(px, py, pw, GameCanvas.px, GameCanvas.py))
		{
			ClearPointer();
			gs.resetButton();
		}
	}

	// ==================== UI HELPERS ====================

	private static void ClearPointer()
	{
		GameCanvas.isPointerClick = false;
		GameCanvas.isPointerJustRelease = false;
		GameCanvas.isPointerDown = false;
	}

	private static void DrawCheckbox(mGraphics g, int x, int y, string label, bool isChecked, int hitW, bool enabled)
	{
		bool hold = enabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x - 2, y - 2, hitW, 18);
		if (enabled)
		{
			GameCanvas.paintz.paintCheckPass(g, x, y + 1, isChecked, hold);
			(isChecked ? mFont.tahoma_7_white : mFont.tahoma_7_silver).drawString(g, label, x + 16, y + 1, mFont.LEFT);
		}
		else
		{
			g.fillRoundRectAlpha(x, y + 1, 13, 13, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.8f);
			g.setColor(0x555E6E);
			g.drawRoundRect(x, y + 1, 13, 13, 4, 4);
			mFont.tahoma_7_grey.drawString(g, label, x + 16, y + 1, mFont.LEFT);
		}
	}

	private static string BuildQuotaSummaryText()
	{
		if (!_loadedFromServer)
		{
			return "Đang tải quỹ thời gian...";
		}
		if (!_activated)
		{
			return "Tài khoản chưa kích hoạt!";
		}
		if (_linhKhiRemainSec > 0)
		{
			long days = _linhKhiRemainSec / 86400L;
			long hours = (_linhKhiRemainSec % 86400L) / 3600L;
			if (days > 0)
			{
				return "Thẻ Linh Khí: Còn " + days + " ngày " + hours + "h";
			}
			long mins = (_linhKhiRemainSec % 3600L) / 60L;
			return "Thẻ Linh Khí: Còn " + hours + "h " + mins + "p";
		}
		return "Miễn phí: " + FormatHHMM(_freeRemainSec) + " | Đã mua: " + FormatHHMM(_paidRemainSec);
	}

	private static string GetSelectedSkillLabel()
	{
		if (cfgAttackSkillId <= 0)
		{
			return "Tự động (Max 5 ô)";
		}
		if (_skillsInBar != null)
		{
			for (int i = 0; i < _skillsInBar.Length; i++)
			{
				if (_skillsInBar[i].id == cfgAttackSkillId)
				{
					return "[" + _skillsInBar[i].id + "] " + _skillsInBar[i].name;
				}
			}
		}
		return "Skill ID " + cfgAttackSkillId;
	}

	private static void CycleFoodLevel()
	{
		int idx = -1;
		for (int i = 0; i < FOOD_LEVELS.Length; i++)
		{
			if (FOOD_LEVELS[i] == cfgFoodLevel)
			{
				idx = i;
				break;
			}
		}
		cfgFoodLevel = FOOD_LEVELS[(idx + 1) % FOOD_LEVELS.Length];
	}

	private static void CycleAttackSkill()
	{
		if (_skillsInBar == null || _skillsInBar.Length == 0)
		{
			cfgAttackSkillId = 0;
			return;
		}
		if (cfgAttackSkillId <= 0)
		{
			cfgAttackSkillId = _skillsInBar[0].id;
			return;
		}
		for (int i = 0; i < _skillsInBar.Length; i++)
		{
			if (_skillsInBar[i].id == cfgAttackSkillId)
			{
				if (i + 1 < _skillsInBar.Length)
				{
					cfgAttackSkillId = _skillsInBar[i + 1].id;
				}
				else
				{
					cfgAttackSkillId = 0;
				}
				return;
			}
		}
		cfgAttackSkillId = 0;
	}

	private static string BuildSkillHelpPrompt()
	{
		StringBuilder sb = new StringBuilder("Nhập ID skill đánh (để trống = Tự động):");
		if (_skillsInBar != null && _skillsInBar.Length > 0)
		{
			sb.Append("\n");
			for (int i = 0; i < _skillsInBar.Length; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append("[").Append(_skillsInBar[i].id).Append("] ").Append(_skillsInBar[i].name);
			}
		}
		return sb.ToString();
	}

	private static string BuildMobMapHelpPrompt()
	{
		StringBuilder sb = new StringBuilder("Nhập ID quái (vd: 12,15):");
		if (_mobsInMap != null && _mobsInMap.Length > 0)
		{
			sb.Append("\nMap này: ");
			int maxShow = System.Math.Min(_mobsInMap.Length, 8);
			for (int i = 0; i < maxShow; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append("[").Append(_mobsInMap[i].id).Append("] ").Append(_mobsInMap[i].name);
			}
			if (_mobsInMap.Length > maxShow)
			{
				sb.Append("...");
			}
		}
		else
		{
			sb.Append("\nKhông có quái trong map này.");
		}
		return sb.ToString();
	}

	private static string BuildZoneHelpPrompt()
	{
		StringBuilder sb = new StringBuilder("Nhập các khu muốn treo cách nhau bằng dấu cách (vd: 5 8 12):");
		if (_mapZoneCount > 0)
		{
			sb.Append("\nMap này có khu 0..").Append(_mapZoneCount - 1).Append(" (đang ở khu ").Append(TileMap.zoneID).Append(").");
		}
		else
		{
			sb.Append("\nĐang ở khu ").Append(TileMap.zoneID).Append(".");
		}
		return sb.ToString();
	}

	public static bool TryParseFarmZones(string raw, out int[] zones, out string error)
	{
		zones = new int[0];
		error = string.Empty;
		if (string.IsNullOrEmpty(raw) || raw.Trim().Length == 0)
		{
			error = "Vui lòng nhập ít nhất 1 khu (vd: 5 8 12) hoặc bỏ tích 'Chọn khu'.";
			return false;
		}
		string[] tokens = raw.Trim().Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		if (tokens.Length == 0)
		{
			error = "Vui lòng nhập ít nhất 1 khu (vd: 5 8 12) hoặc bỏ tích 'Chọn khu'.";
			return false;
		}
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
		for (int i = 0; i < tokens.Length; i++)
		{
			string tk = tokens[i].Trim();
			int z;
			if (!int.TryParse(tk, out z) || z < 0 || z > 127)
			{
				error = "Khu không hợp lệ: '" + tk + "'. Chỉ nhập các số khu hợp lệ cách nhau bởi dấu cách (vd: 5 8 12).";
				return false;
			}
			if (_mapZoneCount > 0 && z >= _mapZoneCount)
			{
				error = "Khu " + z + " không tồn tại ở map này (chỉ có khu 0.." + (_mapZoneCount - 1) + ").";
				return false;
			}
			if (!_mapCanChangeZone && z != TileMap.zoneID)
			{
				error = "Bản đồ này không cho phép chuyển khu (chỉ được chọn khu " + TileMap.zoneID + " hoặc bỏ tích).";
				return false;
			}
			if (!list.Contains(z))
			{
				list.Add(z);
				if (list.Count > 128)
				{
					error = "Danh sách khu quá dài (tối đa 128 khu).";
					return false;
				}
			}
		}
		if (list.Count == 0)
		{
			error = "Vui lòng nhập ít nhất 1 khu hợp lệ.";
			return false;
		}
		zones = list.ToArray();
		return true;
	}

	public static bool ValidateFarmZonesBeforeStart(out string error)
	{
		error = string.Empty;
		if (!cfgUseFarmZones)
		{
			return true;
		}
		if (!serverSupportsV2)
		{
			error = "Máy chủ hiện chưa hỗ trợ chọn khu Treo OFF. Hãy bỏ tích 'Chọn khu'.";
			return false;
		}
		int[] parsed;
		if (!TryParseFarmZones(cfgFarmZones, out parsed, out error))
		{
			return false;
		}
		cfgFarmZones = FormatZoneList(parsed);
		return true;
	}

	public static bool TryGetValidatedFarmZonesForSend(out int[] zones)
	{
		zones = new int[0];
		if (!cfgUseFarmZones || !serverSupportsV2)
		{
			return false;
		}
		string err;
		return TryParseFarmZones(cfgFarmZones, out zones, out err) && zones.Length > 0;
	}

	private static string FormatZoneList(int[] zones)
	{
		if (zones == null || zones.Length == 0) return string.Empty;
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < zones.Length; i++)
		{
			if (i > 0) sb.Append(' ');
			sb.Append(zones[i]);
		}
		return sb.ToString();
	}

	private static string CleanIdText(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return string.Empty;
		}
		StringBuilder sb = new StringBuilder();
		string[] parts = raw.Split(new char[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			int v;
			if (int.TryParse(parts[i].Trim(), out v) && v >= 0)
			{
				if (sb.Length > 0) sb.Append(',');
				sb.Append(v);
			}
		}
		return sb.ToString();
	}

	private static int CountIdTokens(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return 0;
		}
		string[] parts = raw.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		return parts.Length;
	}

	private static int Clamp(int v, int min, int max)
	{
		if (v < min) return min;
		if (v > max) return max;
		return v;
	}

	private static string TrimLabel(string text, int maxChars)
	{
		if (string.IsNullOrEmpty(text)) return string.Empty;
		if (text.Length <= maxChars) return text;
		return text.Substring(0, maxChars - 2) + "..";
	}

	private static string TrimToWidth(mFont font, string text, int maxW)
	{
		if (string.IsNullOrEmpty(text) || font == null || maxW <= 8)
		{
			return text ?? string.Empty;
		}
		if (font.getWidth(text) <= maxW)
		{
			return text;
		}
		int ellipsisW = font.getWidth("..");
		if (ellipsisW >= maxW)
		{
			return "..";
		}
		int lo = 0;
		int hi = text.Length;
		while (lo < hi)
		{
			int mid = (lo + hi + 1) / 2;
			if (font.getWidth(text.Substring(0, mid)) + ellipsisW <= maxW)
			{
				lo = mid;
			}
			else
			{
				hi = mid - 1;
			}
		}
		return (lo > 0 ? text.Substring(0, lo) : string.Empty) + "..";
	}

	private static string FormatHHMM(long totalSec)
	{
		if (totalSec < 0) totalSec = 0;
		long h = totalSec / 3600L;
		long m = (totalSec % 3600L) / 60L;
		return (h < 10 ? "0" : "") + h + ":" + (m < 10 ? "0" : "") + m;
	}

	private static string FormatDuration(long totalSec)
	{
		if (totalSec < 0) totalSec = 0;
		long h = totalSec / 3600L;
		long m = (totalSec % 3600L) / 60L;
		long s = totalSec % 60L;
		return (h < 10 ? "0" : "") + h + ":" + (m < 10 ? "0" : "") + m + ":" + (s < 10 ? "0" : "") + s;
	}

	private static string FormatLong(long value)
	{
		string s = value.ToString();
		if (s.Length <= 3) return s;
		StringBuilder sb = new StringBuilder();
		int start = (value < 0) ? 1 : 0;
		if (start == 1) sb.Append('-');
		int len = s.Length - start;
		for (int i = 0; i < len; i++)
		{
			if (i > 0 && (len - i) % 3 == 0) sb.Append('.');
			sb.Append(s[start + i]);
		}
		return sb.ToString();
	}
}
