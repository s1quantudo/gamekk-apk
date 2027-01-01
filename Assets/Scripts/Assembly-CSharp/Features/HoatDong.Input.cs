using System;
using System.Collections.Generic;

public partial class HoatDong
{
	// =========================================================================
	// CẢM ỨNG TAB 0 (SỰ KIỆN: TIẾN ĐỘ / MỐC QUÀ / NV NGÀY / THỂ LỆ)
	// =========================================================================
	private static void HandleTapSuKien(int tx, int ty, int vx, int vy, int vw, int vh)
	{
		if (_seasonal == null || !_seasonal.hasSeasonal)
		{
			return;
		}

		// 4 nút sub-tab phía trên
		int subW = (vw - 3 * SUBTAB_GAP) / 4;
		for (int i = 0; i < 4; i++)
		{
			int sx = vx + i * (subW + SUBTAB_GAP);
			if (PhucLoi.IsPointIn(sx, vy, subW, SUBTAB_H, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (_eventSubTab != i)
				{
					_eventSubTab = i;
					_tabScrollY[0] = 0;
					_tabPosY[0] = 0f;
					_scrollVelY = 0f;
					_scrollEmaVelY = 0f;
					_stripVelX = 0f;
					_inertiaStripRow = -1;
					CloseItemInfo();
				}
				return;
			}
		}

		int bodyY = vy + SUBTAB_H + 3;
		int bodyH = vh - SUBTAB_H - 3;

		if (_eventSubTab == 1)
		{
			// Sub-tab Mốc Quà: nút "Nhận Tất Cả" trên header
			int btnAllW = 76;
			int btnAllH = 19;
			int btnAllX = vx + vw - 3 - btnAllW;
			int btnAllY = bodyY + 1;
			if (PhucLoi.IsPointIn(btnAllX, btnAllY, btnAllW, btnAllH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (HasAnyClaimableMilestone())
				{
					Service.gI().sendHoatDongClaimAllMilestones();
				}
				return;
			}

			int listY = bodyY + MILESTONE_HEADER_H + 2;
			int listH = bodyH - MILESTONE_HEADER_H - 2;
			if (!PhucLoi.IsPointIn(vx, listY, vw, listH, tx, ty) || _seasonal.milestones == null)
			{
				return;
			}
			int scrollY = _tabScrollY[0];
			for (int i = 0; i < _seasonal.milestones.Length; i++)
			{
				int ry = listY + i * (MILESTONE_ROW_H + MILESTONE_ROW_GAP) - scrollY;
				if (ry + MILESTONE_ROW_H < listY || ry > listY + listH) continue;
				if (!PhucLoi.IsPointIn(vx, ry, vw, MILESTONE_ROW_H, tx, ty)) continue;

				MilestoneRow mr = _seasonal.milestones[i];
				int btnW = 50, btnH = 24;
				int btnX = vx + vw - 5 - btnW;
				int btnY = ry + 31;
				int stripX = vx + 5;
				int stripY = ry + 27;
				int stripW = btnX - stripX - 5;
				int stripH = 32;

				if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
				{
					Sound.play(Sound.MBClick, 0.5f);
					if (mr.state == 1)
					{
						Service.gI().sendHoatDongClaimMilestone(mr.id);
					}
					return;
				}
				if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
				{
					PhucLoi.HandleTapSlotInStrip(mr.slots, i, mr.scrollX, stripX, stripY, stripW, stripH, WAR_SLOT, WAR_SLOT_GAP, tx, ty);
					return;
				}
			}
		}
		else if (_eventSubTab == 2)
		{
			// Sub-tab NV Ngày
			int listY = bodyY + DAILY_HEADER_H + 2;
			int listH = bodyH - DAILY_HEADER_H - 2;
			if (!PhucLoi.IsPointIn(vx, listY, vw, listH, tx, ty) || _seasonal.dailyQuests == null)
			{
				return;
			}
			int scrollY = _tabScrollY[0];
			for (int i = 0; i < _seasonal.dailyQuests.Length; i++)
			{
				int ry = listY + i * (DAILY_ROW_H + DAILY_ROW_GAP) - scrollY;
				if (ry + DAILY_ROW_H < listY || ry > listY + listH) continue;
				if (!PhucLoi.IsPointIn(vx, ry, vw, DAILY_ROW_H, tx, ty)) continue;

				DailyQuestRow dq = _seasonal.dailyQuests[i];
				int btnW = 50, btnH = 22;
				int btnX = vx + vw - 5 - btnW;
				int btnY = ry + 11;
				if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
				{
					Sound.play(Sound.MBClick, 0.5f);
					if (dq.state == 1)
					{
						Service.gI().sendHoatDongClaimDailyQuest(dq.id);
					}
					return;
				}
			}
		}
	}

	private static bool HasAnyClaimableMilestone()
	{
		if (_seasonal == null || _seasonal.milestones == null) return false;
		for (int i = 0; i < _seasonal.milestones.Length; i++)
		{
			if (_seasonal.milestones[i] != null && _seasonal.milestones[i].state == 1)
			{
				return true;
			}
		}
		return false;
	}

	// =========================================================================
	// CẢM ỨNG TAB 1 (SHOP SK) & TAB 2 (SHOP SK CŨ)
	// =========================================================================
	private static void HandleTapShopGrid(int tx, int ty, int vx, int vy, int vw, int vh,
		EventShopOfferCard[] offers, int tabIdx, bool isGrace)
	{
		int topAreaH = isGrace ? 35 : 23;
		int frameX = vx;
		int frameY = vy + topAreaH;
		int frameW = vw;
		int frameH = vh - topAreaH;
		int innerX = frameX + 3;
		int innerY = frameY + 3;
		int innerW = frameW - 6;
		int innerH = frameH - 6;

		if (!PhucLoi.IsPointIn(innerX, innerY, innerW, innerH, tx, ty) || offers == null || offers.Length == 0)
		{
			return;
		}

		int colGap = 5;
		int cardW = (innerW - colGap) / 2;
		int scrollY = _tabScrollY[tabIdx];

		for (int i = 0; i < offers.Length; i++)
		{
			int col = i % 2;
			int row = i / 2;
			int cx = innerX + col * (cardW + colGap);
			int cy = innerY + row * OFFER_ROW_STRIDE - scrollY;
			if (cy + OFFER_CARD_H < innerY || cy > innerY + innerH) continue;
			if (!PhucLoi.IsPointIn(cx, cy, cardW, OFFER_CARD_H, tx, ty)) continue;

			EventShopOfferCard card = offers[i];

			// 1. Vùng Icon vật phẩm -> Hiện popup chi tiết chỉ số
			int iconX = cx + 4;
			int iconY = cy + 5;
			int iconSize = 28;
			if (PhucLoi.IsPointIn(iconX, iconY, iconSize, iconSize, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				PhucLoi.ShowSlotDetail(card.iconSlot, iconX, iconY, iconSize);
				return;
			}

			// 2. Vùng Ô nhập số lượng
			int qtyBoxX = cx + 4;
			int qtyBoxY = cy + 54;
			int qtyBoxW = cardW - 8;
			int qtyBoxH = 20;
			if (PhucLoi.IsPointIn(qtyBoxX, qtyBoxY, qtyBoxW, qtyBoxH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (isGrace) _selectedGraceOfferIdx = i; else _selectedOfferIdx = i;
				_editingQtyOfferIdx = i;
				_editingQtyIsGrace = isGrace;
				OpenInput("Nhập số lượng muốn đổi (1..10.000)", card.inputQty.ToString(), TField.INPUT_TYPE_NUMERIC, ACT_INPUT_OFFER_QTY);
				return;
			}

			// 3. Chọn thẻ
			Sound.play(Sound.MBClick, 0.5f);
			if (isGrace) _selectedGraceOfferIdx = i; else _selectedOfferIdx = i;
			return;
		}
	}

	private static void HandleTapShopDoi(int tx, int ty, int vx, int vy, int vw, int vh)
	{
		int innerX = vx + 4;
		int innerY = vy + 4;
		int innerW = vw - 8;
		int innerH = vh - 8;
		if (!PhucLoi.IsPointIn(innerX, innerY, innerW, innerH, tx, ty) || _recipes == null)
		{
			return;
		}

		int scrollY = _tabScrollY[3];
		int idx = (ty - innerY + scrollY) / RECIPE_ROW_STRIDE;
		if (idx < 0 || idx >= _recipes.Length) return;
		int ry = innerY + idx * RECIPE_ROW_STRIDE - scrollY;
		if (ty > ry + RECIPE_ROW_H) return;

		ShopDoiRecipeRow row = _recipes[idx];
		int btnW = 42, btnH = 24;
		int btnX = innerX + innerW - 5 - btnW;
		int btnY = ry + 24;
		int outX = btnX - 5 - MINI_SLOT;
		int outY = ry + 23;
		int arrowW = 14;
		int inStripX = innerX + 5;
		int inStripY = ry + 20;
		int inStripW = outX - arrowW - inStripX - 2;
		int inStripH = 32;

		if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_SHOP_DOI, row.index);
			return;
		}

		if (PhucLoi.IsPointIn(outX, outY, MINI_SLOT, MINI_SLOT, tx, ty))
		{
			Sound.play(Sound.MBClick, 0.5f);
			PhucLoi.ShowSlotDetail(row.output, outX, outY, MINI_SLOT);
			return;
		}

		if (PhucLoi.IsPointIn(inStripX, inStripY, inStripW, inStripH, tx, ty))
		{
			PhucLoi.HandleTapSlotInStrip(row.inputs, idx, row.scrollX, inStripX, inStripY, inStripW, inStripH, MINI_SLOT, MINI_GAP, tx, ty);
		}
	}

	private static void HandleTapWar(int tx, int ty, int vx, int vy, int vw, int vh)
	{
		if (!PhucLoi.IsPointIn(vx, vy, vw, vh, tx, ty) || _warRows == null || _warRows.Length < 10)
		{
			return;
		}
		int scrollY = _tabScrollY[4];

		for (int i = 0; i < _warRows.Length; i++)
		{
			int ry = vy + CalcWarRowOffsetY(i) - scrollY;
			if (ry + WAR_ROW_H < vy || ry > vy + vh) continue;
			if (!PhucLoi.IsPointIn(vx, ry, vw, WAR_ROW_H, tx, ty)) continue;

			WarTierRow wr = _warRows[i];
			int btnW = 52, btnH = 24;
			int btnX = vx + vw - 6 - btnW;
			int btnY = ry + 22;
			int stripX = vx + 6;
			int stripY = ry + 18;
			int stripW = btnX - stripX - 6;
			int stripH = 32;

			if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (wr.btnState == 1)
				{
					Service.gI().sendHoatDongClaimWarReward(wr.groupIdx, wr.bucketIdx);
				}
				return;
			}

			if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
			{
				PhucLoi.HandleTapSlotInStrip(wr.slots, i, wr.scrollX, stripX, stripY, stripW, stripH, WAR_SLOT, WAR_SLOT_GAP, tx, ty);
				return;
			}
		}
	}

	private static void HandleTapRace(int tx, int ty, int vx, int vy, int vw, int vh, RaceBoardState board, int tabIdx, bool isTopLevel)
	{
		if (board == null || board.rows == null || board.rows.Length == 0)
		{
			return;
		}
		int listY = vy + RACE_BANNER_H + 4;
		int listH = vh - RACE_BANNER_H - 4;
		if (!PhucLoi.IsPointIn(vx, listY, vw, listH, tx, ty))
		{
			return;
		}
		int scrollY = _tabScrollY[tabIdx];
		for (int i = 0; i < board.rows.Length; i++)
		{
			int ry = listY + i * (WAR_ROW_H + WAR_ROW_GAP) - scrollY;
			if (ry + WAR_ROW_H < listY || ry > listY + listH) continue;
			if (!PhucLoi.IsPointIn(vx, ry, vw, WAR_ROW_H, tx, ty)) continue;

			RaceTierRow row = board.rows[i];
			int btnW = 52, btnH = 24;
			int btnX = vx + vw - 6 - btnW;
			int btnY = ry + 22;
			int stripX = vx + 6;
			int stripY = ry + 18;
			int stripW = btnX - stripX - 6;
			int stripH = 32;

			if (PhucLoi.IsPointIn(btnX, btnY, btnW, btnH, tx, ty))
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (row.btnState == 1)
				{
					if (isTopLevel)
					{
						Service.gI().sendHoatDongClaimTopLevel();
					}
					else
					{
						Service.gI().sendHoatDongClaimTopDame();
					}
				}
				return;
			}

			if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, tx, ty))
			{
				PhucLoi.HandleTapSlotInStrip(row.slots, i, row.scrollX, stripX, stripY, stripW, stripH, WAR_SLOT, WAR_SLOT_GAP, tx, ty);
				return;
			}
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
	}

	// =========================================================================
	// VẼ GIAO DIỆN CHUẨN OCD SIZE L (355 x 215 px)
	// =========================================================================
	public static void paint(mGraphics g)
	{
		if (!GameScr.isPaintHoatDong)
		{
			return;
		}

		int px, py, pw, ph, lx, ly, tabW, sepX, vx, vy, vw, vh;
		GetLayout(out px, out py, out pw, out ph, out lx, out ly, out tabW, out sepX, out vx, out vy, out vw, out vh);

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		GameScr.paintTitle2(g, "HOẠT ĐỘNG", px + pw / 2, py);

		if (GameCanvas.isPortraitUI())
		{
			int tabH = 19;
			int tabStep = 21;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int bx = lx + (i % 4) * (tabW + 3);
				int by = ly + (i / 4) * tabStep;
				PhucLoi.PaintOcdTabBtn(g, TAB_TITLES_PORTRAIT[i], bx, by, tabW, tabH, _selectedTab == i);
			}
			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(px + 6, sepX, pw - 12, 1);
		}
		else
		{
			int[] sepColors = new int[4] { 4475471, 9672086, 11448241, 4940146 };
			for (int i = 0; i < sepColors.Length; i++)
			{
				g.setColor(sepColors[i]);
				g.fillRect1px(sepX, py + 2, 1, ph - 4, i);
			}

			int tabH = 23;
			int tabStep = 26;
			for (int i = 0; i < TAB_TITLES.Length; i++)
			{
				int ty = ly + i * tabStep;
				PhucLoi.PaintOcdTabBtn(g, TAB_TITLES[i], lx, ty, tabW, tabH, _selectedTab == i);
			}
		}

		if (_isLoading)
		{
			GameCanvas.paintShukiren(vx + vw / 2, vy + vh / 2, g, false);
			return;
		}

		switch (_selectedTab)
		{
			case 0:
				PaintTabSuKien(g, vx, vy, vw, vh);
				break;
			case 1:
				PaintTabShopGrid(g, vx, vy, vw, vh, _eventShopTitle, null, _eventShopPoint, _offers, _selectedOfferIdx, 1, false,
					"Shop Sự Kiện hiện chưa mở vật phẩm.");
				break;
			case 2:
				if (_seasonal != null && _seasonal.hasGraceShop)
				{
					PaintTabShopGrid(g, vx, vy, vw, vh,
						"Cũ: " + _seasonal.graceSeasonName,
						_seasonal.graceDeadlineText,
						_seasonal.graceShopPoint,
						_seasonal.graceOffers,
						_selectedGraceOfferIdx,
						2,
						true,
						"Shop SK Cũ không có vật phẩm.");
				}
				else
				{
					PaintEmptyPanel(g, vx, vy, vw, vh, "Hiện không có Shop SK Cũ đang mở gia hạn.");
				}
				break;
			case 3:
				PaintTabShopDoi(g, vx, vy, vw, vh);
				break;
			case 4:
				PaintTabChienTruong(g, vx, vy, vw, vh);
				break;
			case 5:
				PaintTabRace(g, vx, vy, vw, vh, _topLevelBoard, 5);
				break;
			case 6:
				PaintTabRace(g, vx, vy, vw, vh, _topDameBoard, 6);
				break;
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintEmptyPanel(mGraphics g, int vx, int vy, int vw, int vh, string msg)
	{
		g.fillRoundRectAlpha(vx, vy, vw, vh, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(vx, vy, vw, vh, 6, 6);
		mFont.tahoma_7_grey.drawStringVCenter(g, msg, vx + vw / 2, vy, vh, mFont.CENTER);
	}

	// ─── 1. Mục Sự Kiện (4 sub-tab khi có KNVL) ──────────────────────────────
	private static void PaintTabSuKien(mGraphics g, int vx, int vy, int vw, int vh)
	{
		if (_seasonal == null || !_seasonal.hasSeasonal)
		{
			PaintEventDocBox(g, vx, vy, vw, vh);
			return;
		}

		// 4 sub-tab buttons
		int subW = (vw - 3 * SUBTAB_GAP) / 4;
		for (int i = 0; i < 4; i++)
		{
			int sx = vx + i * (subW + SUBTAB_GAP);
			PhucLoi.PaintOcdTabBtn(g, EVENT_SUB_TITLES[i], sx, vy, subW, SUBTAB_H, _eventSubTab == i);
		}

		int bodyY = vy + SUBTAB_H + 3;
		int bodyH = vh - SUBTAB_H - 3;

		switch (_eventSubTab)
		{
			case 0:
				PaintSeasonalProgressAndTop(g, vx, bodyY, vw, bodyH);
				break;
			case 1:
				PaintSeasonalMilestones(g, vx, bodyY, vw, bodyH);
				break;
			case 2:
				PaintSeasonalDailyQuests(g, vx, bodyY, vw, bodyH);
				break;
			default:
				PaintEventDocBox(g, vx, bodyY, vw, bodyH);
				break;
		}
	}

	private static void PaintSeasonalProgressAndTop(mGraphics g, int vx, int vy, int vw, int vh)
	{
		g.setClip(vx, vy, vw, vh);
		int scrollY = _tabScrollY[0];
		int y = vy - scrollY;

		// Card 1: Thông tin cá nhân & Giai đoạn
		int card1H = 44;
		g.fillRoundRectAlpha(vx, y, vw, card1H, 6, Paint.OBSIDIAN_HEADER_BG, 0.96f);
		g.setColor(0xD8AD52);
		g.drawRoundRect(vx, y, vw, card1H, 6, 6);
		string phaseStr = (_seasonal.phase == 1) ? "[Chính thức]"
			: ((_seasonal.phase == 2) ? "[Gia hạn 72h]" : ((_seasonal.phase == 0) ? "[Sắp mở]" : "[Đã đóng]"));
		mFont phaseFont = (_seasonal.phase == 1) ? mFont.tahoma_7b_green
			: ((_seasonal.phase == 2) ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_red);
		mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(_seasonal.seasonName, vw - 76), vx + 5, y + 3, mFont.LEFT);
		phaseFont.drawString(g, phaseStr, vx + vw - 5, y + 3, mFont.RIGHT);

		string stats1 = "TOP: " + FmtNum(_seasonal.myTopPoint) + "  |  Shop: " + FmtNum(_seasonal.myShopPoint);
		string stats2 = "KNB có: " + FmtNum(_seasonal.myKnbOwned) + "  |  Đã đốt: " + FmtNum(_seasonal.myAccountKnbBurned);
		mFont.tahoma_7_white.drawString(g, PhucLoi.TrimText(stats1, vw - 10), vx + 5, y + 17, mFont.LEFT);
		mFont.tahoma_7_green.drawString(g, PhucLoi.TrimText(stats2, vw - 10), vx + 5, y + 30, mFont.LEFT);
		y += card1H + 4;

		// Card 2: Thanh 1 — Vạn Lộc Đồng Tâm (0..1.000.000 KNB)
		int card2H = 42;
		g.fillRoundRectAlpha(vx, y, vw, card2H, 6, Paint.OBSIDIAN_CARD_BG, 0.96f);
		g.setColor(0x5E789D);
		g.drawRoundRect(vx, y, vw, card2H, 6, 6);
		long goal1 = (_seasonal.seasonGoal > 0L) ? _seasonal.seasonGoal : 1000000L;
		mFont.tahoma_7b_yellow.drawString(g, "1. Vạn Lộc Đồng Tâm", vx + 5, y + 3, mFont.LEFT);
		mFont.tahoma_7_white.drawString(g, FmtNum(_seasonal.totalKnbSeason) + "/" + FmtNum(goal1), vx + vw - 5, y + 3, mFont.RIGHT);

		int barX = vx + 5;
		int barW = vw - 10;
		int barH = 11;
		int barY = y + 17;
		PaintProgressBar(g, barX, barY, barW, barH, _seasonal.totalKnbSeason, goal1, 0xE6A72E, -1L);
		string note1 = _seasonal.userActivated
			? "Mốc 1-5: Kích hoạt (OK) | Mốc 6-10: Đốt > 10k KNB"
			: "Tài khoản chưa kích hoạt (chưa nhận được Mốc)";
		(_seasonal.userActivated ? mFont.tahoma_7_grey : mFont.tahoma_7_red)
			.drawString(g, PhucLoi.TrimText(note1, vw - 10), vx + 5, y + 30, mFont.LEFT);
		y += card2H + 4;

		// Card 3: Thanh 2 — Phúc Khí Giáng Thế (tuần hoàn 50.000 KNB)
		int card3H = 48;
		g.fillRoundRectAlpha(vx, y, vw, card3H, 6, Paint.OBSIDIAN_CARD_BG, 0.96f);
		g.setColor(0x5E789D);
		g.drawRoundRect(vx, y, vw, card3H, 6, 6);
		long bossMax = (_seasonal.bossThreshold > 0L) ? _seasonal.bossThreshold : 50000L;
		mFont.tahoma_7b_green.drawString(g, "2. Phúc Khí Giáng Thế", vx + 5, y + 3, mFont.LEFT);
		mFont.tahoma_7_white.drawString(g, FmtNum(_seasonal.cycleProgress) + "/" + FmtNum(bossMax), vx + vw - 5, y + 3, mFont.RIGHT);

		PaintProgressBar(g, barX, y + 17, barW, barH, _seasonal.cycleProgress, bossMax, 0x2BB8C8, _seasonal.buffThreshold);
		string buffTxt = (_seasonal.buffRemainSec > 0L)
			? ("X2 EXP quái: còn " + FormatDurationShort(_seasonal.buffRemainSec))
			: ("X2 EXP quái (mốc " + FmtNum(_seasonal.buffThreshold) + "): Chưa bật");
		string bossTxt = "Boss Độc Cô (mốc " + FmtNum(bossMax) + ") - Hàng đợi: " + _seasonal.bossQueueCount;
		(_seasonal.buffRemainSec > 0L ? mFont.tahoma_7b_yellow : mFont.tahoma_7_grey)
			.drawString(g, PhucLoi.TrimText(buffTxt, vw - 10), vx + 5, y + 30, mFont.LEFT);
		mFont.tahoma_7_grey.drawString(g, PhucLoi.TrimText(bossTxt, vw - 10), vx + 5, y + 39, mFont.LEFT);
		y += card3H + 4;

		// Card 4: BXH TOP 1-10
		int rowCount = (_seasonal.topRows != null && _seasonal.topRows.Length > 0) ? _seasonal.topRows.Length : 1;
		int card4H = 20 + rowCount * 14 + 4;
		g.fillRoundRectAlpha(vx, y, vw, card4H, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0xD8AD52);
		g.drawRoundRect(vx, y, vw, card4H, 6, 6);
		mFont.tahoma_7b_yellow.drawString(g, "BẢNG XẾP HẠNG TOP 10", vx + vw / 2, y + 4, mFont.CENTER);

		if (_seasonal.topRows == null || _seasonal.topRows.Length == 0)
		{
			mFont.tahoma_7_grey.drawString(g, "Chưa có nhân vật nào có điểm TOP.", vx + vw / 2, y + 20, mFont.CENTER);
		}
		else
		{
			for (int i = 0; i < _seasonal.topRows.Length; i++)
			{
				SeasonalTopRow tr = _seasonal.topRows[i];
				int ry = y + 19 + i * 14;
				mFont rf = (tr.rank == 1) ? mFont.tahoma_7b_yellow
					: ((tr.rank == 2) ? mFont.tahoma_7b_green
					: ((tr.rank == 3) ? mFont.tahoma_7b_blue : mFont.tahoma_7_white));
				rf.drawString(g, PhucLoi.TrimText("#" + tr.rank + "  " + tr.charName, vw - 72), vx + 6, ry, mFont.LEFT);
				mFont.tahoma_7_yellow.drawString(g, FmtNum(tr.topPoint) + " đ", vx + vw - 6, ry, mFont.RIGHT);
			}
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintProgressBar(mGraphics g, int x, int y, int w, int h, long val, long maxVal, int fillColor, long markerVal)
	{
		g.fillRoundRectAlpha(x, y, w, h, 4, 0x111722, 0.96f);
		if (maxVal > 0L && val > 0L)
		{
			double ratio = (double)val / (double)maxVal;
			if (ratio > 1.0) ratio = 1.0;
			int fw = (int)System.Math.Round((w - 2) * ratio);
			if (fw > 0)
			{
				g.fillRoundRectAlpha(x + 1, y + 1, fw, h - 2, 3, fillColor, 0.95f);
			}
		}
		if (markerVal > 0L && maxVal > 0L && markerVal < maxVal)
		{
			int mx = x + 1 + (int)System.Math.Round((w - 2) * ((double)markerVal / (double)maxVal));
			g.setColor(0xFFE066);
			g.fillRect(mx, y + 1, 2, h - 2);
		}
		g.setColor(0x566A86);
		g.drawRoundRect(x, y, w, h, 4, 4);
		int pct = (maxVal > 0L) ? (int)System.Math.Min(100L, (val * 100L) / maxVal) : 0;
		mFont.tahoma_7b_white.drawStringVCenter(g, pct + "%", x + w / 2, y, h, mFont.CENTER);
	}

	private static int CalcProgressTabTotalHeight()
	{
		int rowCount = (_seasonal != null && _seasonal.topRows != null && _seasonal.topRows.Length > 0)
			? _seasonal.topRows.Length : 1;
		return 44 + 4 + 42 + 4 + 48 + 4 + (20 + rowCount * 14 + 4) + 6;
	}

	private static void PaintSeasonalMilestones(mGraphics g, int vx, int vy, int vw, int vh)
	{
		// Header bar + nút "Nhận Tất Cả"
		g.fillRoundRectAlpha(vx, vy, vw, MILESTONE_HEADER_H, 5, Paint.OBSIDIAN_HEADER_BG, 0.96f);
		g.setColor(0x5E789D);
		g.drawRoundRect(vx, vy, vw, MILESTONE_HEADER_H, 5, 5);
		mFont.tahoma_7b_yellow.drawStringVCenter(g, PhucLoi.TrimText("Mốc Quà Khóa (" + FmtNum(_seasonal.totalKnbSeason) + ")", vw - 86), vx + 5, vy, MILESTONE_HEADER_H, mFont.LEFT);

		int btnAllW = 76, btnAllH = 18;
		int btnAllX = vx + vw - 3 - btnAllW;
		int btnAllY = vy + 2;
		PhucLoi.PaintActionBtn(g, "Nhận Tất Cả", btnAllX, btnAllY, btnAllW, btnAllH, HasAnyClaimableMilestone());

		int listY = vy + MILESTONE_HEADER_H + 2;
		int listH = vh - MILESTONE_HEADER_H - 2;
		g.setClip(vx, listY, vw, listH);

		if (_seasonal.milestones != null)
		{
			int scrollY = _tabScrollY[0];
			for (int i = 0; i < _seasonal.milestones.Length; i++)
			{
				int ry = listY + i * (MILESTONE_ROW_H + MILESTONE_ROW_GAP) - scrollY;
				if (ry + MILESTONE_ROW_H < listY || ry > listY + listH) continue;

				MilestoneRow mr = _seasonal.milestones[i];
				bool highlight = (mr.state == 1);

				g.setClip(vx, listY, vw, listH);
				g.fillRoundRectAlpha(vx, ry, vw, MILESTONE_ROW_H, 6, highlight ? 0x2B2112 : Paint.OBSIDIAN_CARD_BG, 0.96f);
				g.setColor(highlight ? 0xFFD464 : ((mr.state == 2) ? 0x456B53 : 0x46556E));
				g.drawRoundRect(vx, ry, vw, MILESTONE_ROW_H, 6, 6);

				string title = "Mốc " + mr.id + " (" + FmtNum(mr.serverReq) + " KNB)";
				string expTxt = "+" + FormatExpShort(mr.expReward) + " EXP";
				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(title, vw - 76), vx + 5, ry + 3, mFont.LEFT);
				mFont.tahoma_7b_green.drawString(g, expTxt, vx + vw - 5, ry + 3, mFont.RIGHT);

				mFont condFont = (mr.state == 1 || mr.state == 2) ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
				condFont.drawString(g, PhucLoi.TrimText("ĐK: " + mr.condText, vw - 10), vx + 5, ry + 15, mFont.LEFT);

				int btnW = 50, btnH = 24;
				int btnX = vx + vw - 5 - btnW;
				int btnY = ry + 31;
				int stripX = vx + 5;
				int stripY = ry + 27;
				int stripW = btnX - stripX - 5;
				int stripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g, mr.slots, i, mr.scrollX,
					stripX, stripY, stripW, stripH,
					WAR_SLOT, WAR_SLOT_GAP, listY, listH);

				g.setClip(vx, listY, vw, listH);
				if (mr.state == 2)
				{
					PhucLoi.PaintClaimedBadge(g, "Đã nhận", btnX, btnY, btnW, btnH);
				}
				else if (mr.state == 3)
				{
					PhucLoi.PaintActionBtn(g, "Đóng", btnX, btnY, btnW, btnH, false);
				}
				else
				{
					PhucLoi.PaintActionBtn(g, "Nhận", btnX, btnY, btnW, btnH, mr.state == 1);
				}
			}
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintSeasonalDailyQuests(mGraphics g, int vx, int vy, int vw, int vh)
	{
		g.fillRoundRectAlpha(vx, vy, vw, DAILY_HEADER_H, 5, Paint.OBSIDIAN_HEADER_BG, 0.96f);
		g.setColor(0x5E789D);
		g.drawRoundRect(vx, vy, vw, DAILY_HEADER_H, 5, 5);
		string hdr = (_seasonal.phase == 1)
			? "Nhiệm Vụ Ngày (Reset 00:00 - Tối đa 20 KNB/ngày)"
			: "Nhiệm Vụ Ngày đã đóng sau giai đoạn chính thức";
		mFont.tahoma_7b_yellow.drawStringVCenter(g, PhucLoi.TrimText(hdr, vw - 10), vx + vw / 2, vy, DAILY_HEADER_H, mFont.CENTER);

		int listY = vy + DAILY_HEADER_H + 2;
		int listH = vh - DAILY_HEADER_H - 2;
		g.setClip(vx, listY, vw, listH);

		if (_seasonal.dailyQuests != null)
		{
			int scrollY = _tabScrollY[0];
			for (int i = 0; i < _seasonal.dailyQuests.Length; i++)
			{
				int ry = listY + i * (DAILY_ROW_H + DAILY_ROW_GAP) - scrollY;
				if (ry + DAILY_ROW_H < listY || ry > listY + listH) continue;

				DailyQuestRow dq = _seasonal.dailyQuests[i];
				bool highlight = (dq.state == 1);

				g.fillRoundRectAlpha(vx, ry, vw, DAILY_ROW_H, 6, highlight ? 0x2B2112 : Paint.OBSIDIAN_CARD_BG, 0.96f);
				g.setColor(highlight ? 0xFFD464 : ((dq.state == 2) ? 0x456B53 : 0x46556E));
				g.drawRoundRect(vx, ry, vw, DAILY_ROW_H, 6, 6);

				int btnW = 50, btnH = 22;
				int btnX = vx + vw - 5 - btnW;
				int btnY = ry + 11;
				int leftW = btnX - vx - 10;

				mFont.tahoma_7b_white.drawString(g, PhucLoi.TrimText(dq.title, leftW), vx + 5, ry + 4, mFont.LEFT);

				string progLabel;
				if (dq.id == 4)
				{
					progLabel = (dq.progress / 60) + "/" + (dq.target / 60) + " phút  |  +" + dq.knbReward + " KNB";
				}
				else
				{
					progLabel = FmtNum(dq.progress) + "/" + FmtNum(dq.target) + "  |  +" + dq.knbReward + " KNB";
				}
				mFont.tahoma_7_yellow.drawString(g, PhucLoi.TrimText(progLabel, leftW), vx + 5, ry + 17, mFont.LEFT);

				// Thanh tiến độ nhỏ
				PaintProgressBar(g, vx + 5, ry + 30, leftW, 9, dq.progress, dq.target, 0x35B56E, -1L);

				if (dq.state == 2)
				{
					PhucLoi.PaintClaimedBadge(g, "Đã nhận", btnX, btnY, btnW, btnH);
				}
				else if (dq.state == 3)
				{
					PhucLoi.PaintActionBtn(g, "Đóng", btnX, btnY, btnW, btnH, false);
				}
				else
				{
					PhucLoi.PaintActionBtn(g, "Nhận", btnX, btnY, btnW, btnH, dq.state == 1);
				}
			}
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintEventDocBox(mGraphics g, int vx, int vy, int vw, int vh)
	{
		EnsureDocWrapped(vw - 12);

		g.fillRoundRectAlpha(vx, vy, vw, vh, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(vx, vy, vw, vh, 6, 6);

		int clipX = vx + 4;
		int clipY = vy + 3;
		int clipW = vw - 8;
		int clipH = vh - 6;
		g.setClip(clipX, clipY, clipW, clipH);

		int scrollY = _tabScrollY[0];
		for (int i = 0; i < _wrappedDocLines.Length; i++)
		{
			WrappedDocLine wl = _wrappedDocLines[i];
			int drawY = clipY + wl.yOffset - scrollY;
			if (drawY + wl.height < clipY) continue;
			if (drawY > clipY + clipH) break;

			int indent = (wl.level == 3) ? 8 : ((wl.level == 2) ? 3 : 0);
			mFont f = GetDocFont(wl.level);
			f.drawString(g, wl.text, clipX + 2 + indent, drawY, mFont.LEFT);
		}
		GameScr.resetTranslate(g);
	}

	// ─── 2 & 3. Mục Shop SK & Shop SK Cũ (2 cột thẻ) ─────────────────────────
	private static void PaintTabShopGrid(
		mGraphics g, int vx, int vy, int vw, int vh,
		string title, string subDeadline, long shopPoints,
		EventShopOfferCard[] offers, int selectedIdx, int tabIdx, bool isGrace, string emptyMsg)
	{
		int topH = 20;
		int pointW = 104;
		int nameW = vw - pointW - 4;

		g.fillRoundRectAlpha(vx, vy, nameW, topH, 6, Paint.OBSIDIAN_HEADER_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, vx + 2, vy + 2, nameW - 4, topH - 4, 0.17f, isGrace ? 409 : 307);
		g.setColor(isGrace ? 0xE68A3E : 0xD8AD52);
		g.drawRoundRect(vx, vy, nameW, topH, 6, 6);
		mFont.tahoma_7b_yellow.drawStringVCenter(
			g, PhucLoi.TrimText(title, nameW - 8), vx + nameW / 2, vy, topH, mFont.CENTER);

		int pxBox = vx + nameW + 4;
		g.fillRoundRectAlpha(pxBox, vy, pointW, topH, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		Paint.PaintOrganicCardOverlay(g, pxBox + 2, vy + 2, pointW - 4, topH - 4, 0.16f, 313);
		g.setColor(0x5E789D);
		g.drawRoundRect(pxBox, vy, pointW, topH, 6, 6);
		string pointStr = "Điểm: " + FmtNum(shopPoints);
		mFont.tahoma_7b_green.drawStringVCenter(
			g, PhucLoi.TrimText(pointStr, pointW - 8), pxBox + pointW - 5, vy, topH, mFont.RIGHT);

		int topAreaH = 23;
		if (isGrace && !string.IsNullOrEmpty(subDeadline))
		{
			mFont.tahoma_7_yellow.drawString(g, PhucLoi.TrimText(subDeadline, vw - 4), vx + vw / 2, vy + 22, mFont.CENTER);
			topAreaH = 35;
		}

		int frameX = vx;
		int frameY = vy + topAreaH;
		int frameW = vw;
		int frameH = vh - topAreaH;

		g.fillRoundRectAlpha(frameX, frameY, frameW, frameH, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(frameX, frameY, frameW, frameH, 6, 6);

		int innerX = frameX + 3;
		int innerY = frameY + 3;
		int innerW = frameW - 6;
		int innerH = frameH - 6;
		g.setClip(innerX, innerY, innerW, innerH);

		if (offers == null || offers.Length == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, emptyMsg, innerX + innerW / 2, innerY, innerH, mFont.CENTER);
			GameScr.resetTranslate(g);
			return;
		}

		int colGap = 5;
		int cardW = (innerW - colGap) / 2;
		int scrollY = _tabScrollY[tabIdx];

		for (int i = 0; i < offers.Length; i++)
		{
			int col = i % 2;
			int row = i / 2;
			int cx = innerX + col * (cardW + colGap);
			int cy = innerY + row * OFFER_ROW_STRIDE - scrollY;
			if (cy + OFFER_CARD_H < innerY || cy > innerY + innerH) continue;

			EventShopOfferCard card = offers[i];
			bool selected = (i == selectedIdx);

			g.fillRoundRectAlpha(cx, cy, cardW, OFFER_CARD_H, 6, selected ? 0x2F2312 : Paint.OBSIDIAN_HEADER_BG, 0.96f);
			Paint.PaintOrganicCardOverlay(g, cx + 2, cy + 2, cardW - 4, OFFER_CARD_H - 4, selected ? 0.18f : 0.13f, i * 29 + 5);
			g.setColor(selected ? 0xFFD464 : 0x465873);
			g.drawRoundRect(cx, cy, cardW, OFFER_CARD_H, 6, 6);
			if (selected)
			{
				g.setColor(0xC99838);
				g.drawRoundRect(cx + 1, cy + 1, cardW - 2, OFFER_CARD_H - 2, 5, 5);
			}

			int iconX = cx + 4;
			int iconY = cy + 5;
			PhucLoi.PaintSingleRewardSlot(g, card.iconSlot, iconX, iconY, 28, selected);

			int textX = cx + 35;
			int availW = cardW - 39;
			string[] nameLines = mFont.tahoma_7_white.splitFontArray(card.title ?? string.Empty, availW);
			if (nameLines.Length == 1)
			{
				mFont.tahoma_7b_white.drawString(g, nameLines[0], textX, cy + 7, mFont.LEFT);
			}
			else if (nameLines.Length >= 2)
			{
				mFont.tahoma_7_white.drawString(g, nameLines[0], textX, cy + 3, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, PhucLoi.TrimText(nameLines[1], availW), textX, cy + 14, mFont.LEFT);
			}

			string costLine = FmtNum(card.pointPrice) + " Điểm";
			mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(costLine, availW + 2), textX, cy + 31, mFont.LEFT);

			int qtyBoxX = cx + 4;
			int qtyBoxY = cy + 54;
			int qtyBoxW = cardW - 8;
			int qtyBoxH = 20;
			g.fillRoundRectAlpha(qtyBoxX, qtyBoxY, qtyBoxW, qtyBoxH, 5, Paint.OBSIDIAN_INPUT_BG, 0.96f);
			g.setColor(selected ? 0xD8AD52 : 0x566A86);
			g.drawRoundRect(qtyBoxX, qtyBoxY, qtyBoxW, qtyBoxH, 5, 5);

			mFont.tahoma_7_grey.drawStringVCenter(g, "SL:", qtyBoxX + 5, qtyBoxY, qtyBoxH, mFont.LEFT);
			mFont.tahoma_7b_white.drawStringVCenter(
				g, FmtNum(card.inputQty), qtyBoxX + qtyBoxW - 6, qtyBoxY, qtyBoxH, mFont.RIGHT);
		}
		GameScr.resetTranslate(g);
	}

	// ─── 4. Mục Shop Đổi ─────────────────────────────────────────────────────
	private static void PaintTabShopDoi(mGraphics g, int vx, int vy, int vw, int vh)
	{
		g.fillRoundRectAlpha(vx, vy, vw, vh, 6, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(0x4E627F);
		g.drawRoundRect(vx, vy, vw, vh, 6, 6);

		int innerX = vx + 4;
		int innerY = vy + 4;
		int innerW = vw - 8;
		int innerH = vh - 8;
		g.setClip(innerX, innerY, innerW, innerH);

		if (_recipes != null)
		{
			int scrollY = _tabScrollY[3];
			for (int i = 0; i < _recipes.Length; i++)
			{
				int ry = innerY + i * RECIPE_ROW_STRIDE - scrollY;
				if (ry + RECIPE_ROW_H < innerY || ry > innerY + innerH) continue;

				ShopDoiRecipeRow row = _recipes[i];
				g.setClip(innerX, innerY, innerW, innerH);
				g.fillRoundRectAlpha(innerX, ry, innerW, RECIPE_ROW_H, 6, Paint.OBSIDIAN_CARD_BG, 0.96f);
				Paint.PaintOrganicCardOverlay(g, innerX + 2, ry + 2, innerW - 4, RECIPE_ROW_H - 4, 0.13f, i * 31 + 11);
				g.setColor(0x4A5E7A);
				g.drawRoundRect(innerX, ry, innerW, RECIPE_ROW_H, 6, 6);

				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(row.title, innerW - 72), innerX + 6, ry + 4, mFont.LEFT);
				string rateLabel = "Tỷ lệ: " + row.ratePct + "%";
				mFont rateFont = (row.ratePct >= 100) ? mFont.tahoma_7b_green : mFont.tahoma_7_yellow;
				rateFont.drawString(g, rateLabel, innerX + innerW - 6, ry + 4, mFont.RIGHT);

				int btnW = 42, btnH = 24;
				int btnX = innerX + innerW - 5 - btnW;
				int btnY = ry + 24;
				int outX = btnX - 5 - MINI_SLOT;
				int outY = ry + 23;
				int arrowW = 14;
				int inStripX = innerX + 5;
				int inStripY = ry + 20;
				int inStripW = outX - arrowW - inStripX - 2;
				int inStripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g, row.inputs, i, row.scrollX,
					inStripX, inStripY, inStripW, inStripH,
					MINI_SLOT, MINI_GAP, innerY, innerH);

				g.setClip(innerX, innerY, innerW, innerH);
				mFont.tahoma_7b_yellow.drawStringVCenter(g, "->", outX - (arrowW + 2) / 2, ry + 20, 32, mFont.CENTER);

				PhucLoi.PaintSingleRewardSlot(g, row.output, outX, outY, MINI_SLOT, true);
				PhucLoi.PaintActionBtn(g, "Đổi", btnX, btnY, btnW, btnH, true);
			}
		}
		GameScr.resetTranslate(g);
	}

	// ─── 5. Mục Chiến Trường ─────────────────────────────────────────────────
	private static void PaintTabChienTruong(mGraphics g, int vx, int vy, int vw, int vh)
	{
		g.setClip(vx, vy, vw, vh);
		int scrollY = _tabScrollY[4];

		PaintWarGroupHeader(g, vx, vy + CalcWarGroupHeaderY(0) - scrollY, vw, "WIN (Phe Thắng)", true);
		PaintWarGroupHeader(g, vx, vy + CalcWarGroupHeaderY(1) - scrollY, vw, "LOSE (Phe Thua)", false);

		if (_warRows != null)
		{
			for (int i = 0; i < _warRows.Length; i++)
			{
				int ry = vy + CalcWarRowOffsetY(i) - scrollY;
				if (ry + WAR_ROW_H < vy || ry > vy + vh) continue;

				WarTierRow wr = _warRows[i];
				bool highlight = (wr.btnState == 1);

				g.setClip(vx, vy, vw, vh);
				g.fillRoundRectAlpha(vx, ry, vw, WAR_ROW_H, 6, highlight ? 0x2B2112 : Paint.OBSIDIAN_CARD_BG, 0.96f);
				Paint.PaintOrganicCardOverlay(g, vx + 2, ry + 2, vw - 4, WAR_ROW_H - 4, highlight ? 0.17f : 0.13f, i * 23 + 17);
				g.setColor(highlight ? 0xFFD464 : ((wr.btnState == 2) ? 0x456B53 : 0x46556E));
				g.drawRoundRect(vx, ry, vw, WAR_ROW_H, 6, 6);

				string headerText = wr.tierLabel;
				if (wr.btnState == 1 || wr.btnState == 2)
				{
					headerText += "  (Đạt mốc: " + FmtNum(_warPlayerPoint) + " điểm)";
				}
				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(headerText, vw - 14), vx + 6, ry + 4, mFont.LEFT);

				int btnW = 52, btnH = 24;
				int btnX = vx + vw - 6 - btnW;
				int btnY = ry + 22;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = btnX - stripX - 6;
				int stripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g, wr.slots, i, wr.scrollX,
					stripX, stripY, stripW, stripH,
					WAR_SLOT, WAR_SLOT_GAP, vy, vh);

				g.setClip(vx, vy, vw, vh);
				if (wr.btnState == 2)
				{
					PhucLoi.PaintClaimedBadge(g, "Đã nhận", btnX, btnY, btnW, btnH);
				}
				else
				{
					PhucLoi.PaintActionBtn(g, "Nhận", btnX, btnY, btnW, btnH, wr.btnState == 1);
				}
			}
		}
		GameScr.resetTranslate(g);
	}

	private static void PaintWarGroupHeader(mGraphics g, int x, int y, int w, string title, bool isWin)
	{
		int bg = isWin ? 0x4E3311 : 0x1B2B42;
		int border = isWin ? 0xF3CB69 : 0x6C89B2;
		g.fillRoundRectAlpha(x, y, w, WAR_HEADER_H, 6, bg, 0.97f);
		g.setColor(border);
		g.drawRoundRect(x, y, w, WAR_HEADER_H, 6, 6);
		mFont f = isWin ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_white;
		f.drawStringVCenter(g, title, x + w / 2, y, WAR_HEADER_H, mFont.CENTER);
	}

	// ─── 6 & 7. Mục Đua Top Level & Đua Top Dame 6 Phái ──────────────────────
	private static void PaintTabRace(mGraphics g, int vx, int vy, int vw, int vh, RaceBoardState board, int tabIdx)
	{
		int bgBanner = (board != null && board.status == 1) ? 0x3D2A0F : Paint.OBSIDIAN_HEADER_BG;
		int bdBanner = (board != null && board.status == 1) ? 0xF3CB69 : 0x5E789D;
		g.fillRoundRectAlpha(vx, vy, vw, RACE_BANNER_H, 6, bgBanner, 0.96f);
		Paint.PaintOrganicCardOverlay(g, vx + 2, vy + 2, vw - 4, RACE_BANNER_H - 4, 0.15f, tabIdx * 43 + 7);
		g.setColor(bdBanner);
		g.drawRoundRect(vx, vy, vw, RACE_BANNER_H, 6, 6);

		string banner = (board != null && !string.IsNullOrEmpty(board.bannerText))
			? board.bannerText
			: "Đang tải dữ liệu Đua Top...";
		mFont bannerFont = (board != null && board.status == 1) ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		string[] bLines = bannerFont.splitFontArray(banner, vw - 12);
		if (bLines.Length <= 1)
		{
			bannerFont.drawStringVCenter(g, PhucLoi.TrimText(banner, vw - 12), vx + vw / 2, vy, RACE_BANNER_H, mFont.CENTER);
		}
		else
		{
			bannerFont.drawString(g, PhucLoi.TrimText(bLines[0], vw - 12), vx + vw / 2, vy + 2, mFont.CENTER);
			bannerFont.drawString(g, PhucLoi.TrimText(bLines[1], vw - 12), vx + vw / 2, vy + 14, mFont.CENTER);
		}

		int listY = vy + RACE_BANNER_H + 4;
		int listH = vh - RACE_BANNER_H - 4;
		g.setClip(vx, listY, vw, listH);

		if (board != null && board.rows != null && board.rows.Length > 0)
		{
			int scrollY = _tabScrollY[tabIdx];
			for (int i = 0; i < board.rows.Length; i++)
			{
				int ry = listY + i * (WAR_ROW_H + WAR_ROW_GAP) - scrollY;
				if (ry + WAR_ROW_H < listY || ry > listY + listH) continue;

				RaceTierRow row = board.rows[i];
				bool highlight = (row.btnState == 1);

				g.setClip(vx, listY, vw, listH);
				g.fillRoundRectAlpha(vx, ry, vw, WAR_ROW_H, 6, highlight ? 0x2B2112 : Paint.OBSIDIAN_CARD_BG, 0.96f);
				Paint.PaintOrganicCardOverlay(g, vx + 2, ry + 2, vw - 4, WAR_ROW_H - 4, highlight ? 0.17f : 0.13f, i * 29 + tabIdx * 13);
				g.setColor(highlight ? 0xFFD464 : ((row.btnState == 2) ? 0x456B53 : 0x46556E));
				g.drawRoundRect(vx, ry, vw, WAR_ROW_H, 6, 6);

				string headerText = row.tierLabel ?? string.Empty;
				if (row.btnState == 1 || row.btnState == 2)
				{
					headerText += "  [Hạng " + board.myRank + "]";
				}
				mFont.tahoma_7b_yellow.drawString(g, PhucLoi.TrimText(headerText, vw - 14), vx + 6, ry + 4, mFont.LEFT);

				int btnW = 52, btnH = 24;
				int btnX = vx + vw - 6 - btnW;
				int btnY = ry + 22;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = btnX - stripX - 6;
				int stripH = 32;

				PhucLoi.PaintRewardStripIntersected(
					g, row.slots, i, row.scrollX,
					stripX, stripY, stripW, stripH,
					WAR_SLOT, WAR_SLOT_GAP, listY, listH);

				g.setClip(vx, listY, vw, listH);
				if (row.btnState == 2)
				{
					PhucLoi.PaintClaimedBadge(g, "Đã nhận", btnX, btnY, btnW, btnH);
				}
				else
				{
					PhucLoi.PaintActionBtn(g, "Nhận", btnX, btnY, btnW, btnH, row.btnState == 1);
				}
			}
		}
		else
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Chưa có dữ liệu bảng thưởng Đua Top.", vx + vw / 2, listY, listH, mFont.CENTER);
		}
		GameScr.resetTranslate(g);
	}

	// =========================================================================
	// TÍNH TOÁN TỌA ĐỘ CUỘN & HỘP XÁC NHẬN
	// =========================================================================
	private static int CalcWarGroupHeaderY(int groupIdx)
	{
		if (groupIdx <= 0) return 0;
		int groupBlockH = WAR_HEADER_H + 4 + 5 * (WAR_ROW_H + WAR_ROW_GAP);
		return groupBlockH + 4;
	}

	private static int CalcWarRowOffsetY(int flatRowIdx)
	{
		int g = flatRowIdx / 5;
		int b = flatRowIdx % 5;
		return CalcWarGroupHeaderY(g) + WAR_HEADER_H + 4 + b * (WAR_ROW_H + WAR_ROW_GAP);
	}

	private static int CalcWarTotalHeight()
	{
		return CalcWarRowOffsetY(9) + WAR_ROW_H + 2;
	}

	private static void GetTabScrollBounds(
		int vx, int vy, int vw, int vh,
		out int areaX, out int areaY, out int areaW, out int areaH, out int maxScrollY)
	{
		switch (_selectedTab)
		{
			case 0:
			{
				if (_seasonal == null || !_seasonal.hasSeasonal)
				{
					areaX = vx; areaY = vy; areaW = vw; areaH = vh;
					maxScrollY = System.Math.Max(0, _docTotalHeight - (vh - 6));
					break;
				}
				int bodyY = vy + SUBTAB_H + 3;
				int bodyH = vh - SUBTAB_H - 3;
				if (_eventSubTab == 0)
				{
					areaX = vx; areaY = bodyY; areaW = vw; areaH = bodyH;
					maxScrollY = System.Math.Max(0, CalcProgressTabTotalHeight() - bodyH);
				}
				else if (_eventSubTab == 1)
				{
					areaX = vx;
					areaY = bodyY + MILESTONE_HEADER_H + 2;
					areaW = vw;
					areaH = bodyH - MILESTONE_HEADER_H - 2;
					int cnt = (_seasonal.milestones != null) ? _seasonal.milestones.Length : 0;
					int ch = (cnt > 0) ? (cnt * (MILESTONE_ROW_H + MILESTONE_ROW_GAP) - MILESTONE_ROW_GAP) : 0;
					maxScrollY = System.Math.Max(0, ch - areaH);
				}
				else if (_eventSubTab == 2)
				{
					areaX = vx;
					areaY = bodyY + DAILY_HEADER_H + 2;
					areaW = vw;
					areaH = bodyH - DAILY_HEADER_H - 2;
					int cnt = (_seasonal.dailyQuests != null) ? _seasonal.dailyQuests.Length : 0;
					int ch = (cnt > 0) ? (cnt * (DAILY_ROW_H + DAILY_ROW_GAP) - DAILY_ROW_GAP) : 0;
					maxScrollY = System.Math.Max(0, ch - areaH);
				}
				else
				{
					areaX = vx; areaY = bodyY; areaW = vw; areaH = bodyH;
					maxScrollY = System.Math.Max(0, _docTotalHeight - (bodyH - 6));
				}
				break;
			}
			case 1:
			{
				areaX = vx + 3;
				areaY = vy + 26;
				areaW = vw - 6;
				areaH = vh - 29;
				int rows = (_offers != null) ? ((_offers.Length + 1) / 2) : 0;
				int contentH1 = (rows > 0) ? (rows * OFFER_ROW_STRIDE - OFFER_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH1 - areaH);
				break;
			}
			case 2:
			{
				areaX = vx + 3;
				areaY = vy + 38;
				areaW = vw - 6;
				areaH = vh - 41;
				int rows = (_seasonal != null && _seasonal.hasGraceShop && _seasonal.graceOffers != null)
					? ((_seasonal.graceOffers.Length + 1) / 2) : 0;
				int contentH = (rows > 0) ? (rows * OFFER_ROW_STRIDE - OFFER_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH - areaH);
				break;
			}
			case 3:
			{
				areaX = vx + 4;
				areaY = vy + 4;
				areaW = vw - 8;
				areaH = vh - 8;
				int rCount = (_recipes != null) ? _recipes.Length : 0;
				int contentH2 = (rCount > 0) ? (rCount * RECIPE_ROW_STRIDE - RECIPE_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH2 - areaH);
				break;
			}
			case 4:
			{
				areaX = vx; areaY = vy; areaW = vw; areaH = vh;
				maxScrollY = System.Math.Max(0, CalcWarTotalHeight() - vh);
				break;
			}
			case 5:
			case 6:
			{
				RaceBoardState board = (_selectedTab == 5) ? _topLevelBoard : _topDameBoard;
				areaX = vx;
				areaY = vy + RACE_BANNER_H + 4;
				areaW = vw;
				areaH = vh - RACE_BANNER_H - 4;
				int count = (board != null && board.rows != null) ? board.rows.Length : 0;
				int contentH = (count > 0) ? (count * (WAR_ROW_H + WAR_ROW_GAP) - WAR_ROW_GAP) : 0;
				maxScrollY = System.Math.Max(0, contentH - areaH);
				break;
			}
			default:
				areaX = vx; areaY = vy; areaW = vw; areaH = vh; maxScrollY = 0;
				break;
		}
	}

	private static void DetectHoveredHorizStrip(int vx, int vy, int vw, int vh, int px, int py, out int stripRow, out int maxScrollX)
	{
		stripRow = -1;
		maxScrollX = 0;

		if (_selectedTab == 0 && _eventSubTab == 1 && _seasonal != null && _seasonal.hasSeasonal && _seasonal.milestones != null)
		{
			int listY = vy + SUBTAB_H + 3 + MILESTONE_HEADER_H + 2;
			int listH = vh - SUBTAB_H - 3 - MILESTONE_HEADER_H - 2;
			if (!PhucLoi.IsPointIn(vx, listY, vw, listH, px, py)) return;
			int scrollY = _tabScrollY[0];
			for (int i = 0; i < _seasonal.milestones.Length; i++)
			{
				int ry = listY + i * (MILESTONE_ROW_H + MILESTONE_ROW_GAP) - scrollY;
				int stripX = vx + 5;
				int stripY = ry + 27;
				int stripW = vw - 5 - 50 - 10;
				int stripH = 32;
				if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, px, py))
				{
					int count = (_seasonal.milestones[i].slots != null) ? _seasonal.milestones[i].slots.Length : 0;
					int contentW = 8 + count * WAR_SLOT + System.Math.Max(0, count - 1) * WAR_SLOT_GAP;
					maxScrollX = System.Math.Max(0, contentW - stripW);
					if (maxScrollX > 0) stripRow = i;
					return;
				}
			}
		}
		else if (_selectedTab == 3 && _recipes != null)
		{
			int innerX = vx + 4, innerY = vy + 4, innerW = vw - 8, innerH = vh - 8;
			if (!PhucLoi.IsPointIn(innerX, innerY, innerW, innerH, px, py)) return;
			int idx = (py - innerY + _tabScrollY[3]) / RECIPE_ROW_STRIDE;
			if (idx < 0 || idx >= _recipes.Length) return;
			int ry = innerY + idx * RECIPE_ROW_STRIDE - _tabScrollY[3];
			int outX = innerX + innerW - 5 - 42 - 5 - MINI_SLOT;
			int inStripX = innerX + 5;
			int inStripY = ry + 20;
			int inStripW = outX - 14 - inStripX - 2;
			int inStripH = 32;
			if (PhucLoi.IsPointIn(inStripX, inStripY, inStripW, inStripH, px, py))
			{
				int count = (_recipes[idx].inputs != null) ? _recipes[idx].inputs.Length : 0;
				int contentW = 8 + count * MINI_SLOT + System.Math.Max(0, count - 1) * MINI_GAP;
				maxScrollX = System.Math.Max(0, contentW - inStripW);
				if (maxScrollX > 0) stripRow = idx;
			}
		}
		else if (_selectedTab == 4 && _warRows != null)
		{
			if (!PhucLoi.IsPointIn(vx, vy, vw, vh, px, py)) return;
			int scrollY = _tabScrollY[4];
			for (int i = 0; i < _warRows.Length; i++)
			{
				int ry = vy + CalcWarRowOffsetY(i) - scrollY;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = vw - 6 - 52 - 12;
				int stripH = 32;
				if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, px, py))
				{
					int count = (_warRows[i].slots != null) ? _warRows[i].slots.Length : 0;
					int contentW = 8 + count * WAR_SLOT + System.Math.Max(0, count - 1) * WAR_SLOT_GAP;
					maxScrollX = System.Math.Max(0, contentW - stripW);
					if (maxScrollX > 0) stripRow = i;
					return;
				}
			}
		}
		else if (_selectedTab == 5 || _selectedTab == 6)
		{
			RaceBoardState board = (_selectedTab == 5) ? _topLevelBoard : _topDameBoard;
			if (board == null || board.rows == null) return;
			int listY = vy + RACE_BANNER_H + 4;
			int listH = vh - RACE_BANNER_H - 4;
			if (!PhucLoi.IsPointIn(vx, listY, vw, listH, px, py)) return;
			int scrollY = _tabScrollY[_selectedTab];
			for (int i = 0; i < board.rows.Length; i++)
			{
				int ry = listY + i * (WAR_ROW_H + WAR_ROW_GAP) - scrollY;
				int stripX = vx + 6;
				int stripY = ry + 18;
				int stripW = vw - 6 - 52 - 12;
				int stripH = 32;
				if (PhucLoi.IsPointIn(stripX, stripY, stripW, stripH, px, py))
				{
					int count = (board.rows[i].slots != null) ? board.rows[i].slots.Length : 0;
					int contentW = 8 + count * WAR_SLOT + System.Math.Max(0, count - 1) * WAR_SLOT_GAP;
					maxScrollX = System.Math.Max(0, contentW - stripW);
					if (maxScrollX > 0) stripRow = i;
					return;
				}
			}
		}
	}

	private static int GetHorizStripScroll(int rowIdx)
	{
		if (rowIdx < 0) return 0;
		if (_selectedTab == 0 && _eventSubTab == 1 && _seasonal != null && _seasonal.milestones != null && rowIdx < _seasonal.milestones.Length) return _seasonal.milestones[rowIdx].scrollX;
		if (_selectedTab == 3 && _recipes != null && rowIdx < _recipes.Length) return _recipes[rowIdx].scrollX;
		if (_selectedTab == 4 && _warRows != null && rowIdx < _warRows.Length) return _warRows[rowIdx].scrollX;
		if (_selectedTab == 5 && _topLevelBoard != null && _topLevelBoard.rows != null && rowIdx < _topLevelBoard.rows.Length) return _topLevelBoard.rows[rowIdx].scrollX;
		if (_selectedTab == 6 && _topDameBoard != null && _topDameBoard.rows != null && rowIdx < _topDameBoard.rows.Length) return _topDameBoard.rows[rowIdx].scrollX;
		return 0;
	}

	private static void SetHorizStripScroll(int rowIdx, int val)
	{
		if (rowIdx < 0) return;
		if (_selectedTab == 0 && _eventSubTab == 1 && _seasonal != null && _seasonal.milestones != null && rowIdx < _seasonal.milestones.Length) _seasonal.milestones[rowIdx].scrollX = val;
		else if (_selectedTab == 3 && _recipes != null && rowIdx < _recipes.Length) _recipes[rowIdx].scrollX = val;
		else if (_selectedTab == 4 && _warRows != null && rowIdx < _warRows.Length) _warRows[rowIdx].scrollX = val;
		else if (_selectedTab == 5 && _topLevelBoard != null && _topLevelBoard.rows != null && rowIdx < _topLevelBoard.rows.Length) _topLevelBoard.rows[rowIdx].scrollX = val;
		else if (_selectedTab == 6 && _topDameBoard != null && _topDameBoard.rows != null && rowIdx < _topDameBoard.rows.Length) _topDameBoard.rows[rowIdx].scrollX = val;
	}

	private static string FmtNum(long v)
	{
		return NinjaUtil.numberToString(v.ToString());
	}

	private static string FormatExpShort(long exp)
	{
		if (exp >= 1000000000L)
		{
			double b = exp / 1000000000.0;
			return (exp % 1000000000L == 0L) ? ((exp / 1000000000L) + " tỷ") : (b.ToString("0.#") + " tỷ");
		}
		if (exp >= 1000000L)
		{
			return (exp / 1000000L) + "M";
		}
		return FmtNum(exp);
	}

	private static string FormatDurationShort(long sec)
	{
		if (sec <= 0L) return "0p";
		long h = sec / 3600L;
		long m = (sec % 3600L) / 60L;
		if (h > 0L) return h + "g" + m.ToString("00") + "p";
		return System.Math.Max(1L, m) + " phút";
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
			case ACT_INPUT_OFFER_QTY:
			{
				GameCanvas.endDlg();
				EventShopOfferCard[] list = _editingQtyIsGrace
					? ((_seasonal != null) ? _seasonal.graceOffers : null)
					: _offers;
				if (_editingQtyOfferIdx >= 0 && list != null && _editingQtyOfferIdx < list.Length)
				{
					string clean = inputTxt.Replace(".", string.Empty).Replace(",", string.Empty);
					int qty;
					if (int.TryParse(clean, out qty))
					{
						list[_editingQtyOfferIdx].inputQty = Clamp(qty, 1, 10000);
					}
				}
				break;
			}
			case ACT_CMD_BUY_EVENT_SHOP:
			{
				bool isGrace = (_selectedTab == 2);
				EventShopOfferCard[] list = isGrace
					? ((_seasonal != null && _seasonal.hasGraceShop) ? _seasonal.graceOffers : null)
					: ((_selectedTab == 1) ? _offers : null);
				int sel = isGrace ? _selectedGraceOfferIdx : _selectedOfferIdx;
				if (list == null || list.Length == 0)
				{
					return;
				}
				if (sel < 0 || sel >= list.Length)
				{
					GameCanvas.startOKDlg("Hãy chạm chọn một vật phẩm muốn mua!");
					return;
				}
				EventShopOfferCard card = list[sel];
				int buyQty = card.inputQty;
				if (buyQty < 1)
				{
					GameCanvas.startOKDlg("Số lượng muốn đổi phải từ 1 trở lên!");
					return;
				}
				if (!string.IsNullOrEmpty(card.pkgCode))
				{
					string sid = isGrace
						? ((_seasonal != null) ? _seasonal.graceSeasonId : string.Empty)
						: ((_seasonal != null) ? _seasonal.seasonId : string.Empty);
					AskConfirm("Đổi " + FmtNum(buyQty) + " gói " + card.title + "?",
						ACT_CONFIRM_BUY_SEASON_SHOP,
						new object[3] { sid, card.pkgCode, buyQty });
				}
				else
				{
					AskConfirm("Bạn chắc chứ!!!", ACT_CONFIRM_BUY_EVENT_SHOP, new int[2] { sel, buyQty });
				}
				break;
			}
			case ACT_CONFIRM_BUY_EVENT_SHOP:
			{
				GameCanvas.endDlg();
				int[] pair = p as int[];
				if (pair != null && pair.Length == 2)
				{
					Service.gI().sendHoatDongBuyEventShop(pair[0], pair[1]);
				}
				break;
			}
			case ACT_CONFIRM_BUY_SEASON_SHOP:
			{
				GameCanvas.endDlg();
				object[] args = p as object[];
				if (args != null && args.Length == 3 && args[0] is string sid && args[1] is string code && args[2] is int qty)
				{
					Service.gI().sendHoatDongBuySeasonShop(sid, code, qty);
				}
				break;
			}
			case ACT_CONFIRM_SHOP_DOI:
			{
				GameCanvas.endDlg();
				if (p is int recipeIdx)
				{
					Service.gI().sendHoatDongShopDoiExchange(recipeIdx);
				}
				break;
			}
		}
	}
}
