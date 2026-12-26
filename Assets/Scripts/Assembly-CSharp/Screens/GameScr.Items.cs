using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public static bool isPortraitItemGridPopup()
	{
		if (!GameCanvas.isPortraitUI())
		{
			return false;
		}
		if (isPaintInfoMe)
		{
			return indexMenu == 0 || indexMenu == 4 || indexMenu == 5 || (indexMenu == 6 && indexBijuuMenu == 0);
		}
		return isPaintBox || isPaintStore || isPaintEliteShop || isPaintAuctionBuy || isPaintAuctionSale
			|| isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu
			|| isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu
			|| isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu
			|| isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock
			|| isPaintUpGrade || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen
			|| isPaintUpPearl || isPaintLuyenThach || isPaintTrade || isPaintLuyenNgoc || isPaintKhamNgoc
			|| isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc;
	}

	private readonly MyVector _portraitUpgMats = new MyVector();

	public static bool isPortraitDockedInfo()
	{
		if (!isPortraitItemGridPopup() || (isPaintUpGrade && indexMenu == 0) || isDauGia || isPaintPhucLoi || isPaintHoatDong || isMailItemInfo || isPaintTinNhan || (instance != null && instance.featurePanelInfoItem))
		{
			return false;
		}
		int cmdY = GameCanvas.getCmdBarY();
		int availH = cmdY - 3 - (popupY + popupH + 3);
		return availH >= 64;
	}

	public static bool hasLiveItemInfoPane()
	{
		return GameCanvas.isTouchControlLargeScreen || isPortraitDockedInfo();
	}

	private void setInfoFrameForPortrait()
	{
		int cmdY = GameCanvas.getCmdBarY();
		inforX = popupX;
		inforW = popupW;
		inforY = popupY + popupH + 3;
		inforH = System.Math.Max(64, cmdY - 3 - inforY);
	}

	public static void setPopupSize(int w, int h)
	{
		popupW = w;
		popupH = h;
		if (GameCanvas.isPortraitUI() && GameCanvas.currentScreen is GameScr)
		{
			int pVisW = GameCanvas.getVisibleWidth();
			int pVisH = GameCanvas.getVisibleHeight();
			int pCmdY = GameCanvas.getCmdBarY();
			bool pTitleAbove = isPaintPhucLoi || isPaintHoatDong || isDauGia || isPaintRanking
				|| isPaintAdminPanel || isPaintClanList || isPaintDameLog || isPaintFlySwordUi;
			// Không né đục lỗ: đẩy cửa sổ lên kịch trần y=2
			int pTopMin = isPaintAlert ? 6 : (pTitleAbove ? 26 : 2);
			int pMaxH = System.Math.Max(140, pCmdY - 3 - pTopMin);

			if (isPortraitItemGridPopup())
			{
				if (isPaintInfoMe && indexMenu == 4)
				{
					// Trang bị: chứa lưới trang bị + nhân vật + 4 ô ngọc dọc bên phải bên trong khung
					popupW = System.Math.Min(256, pVisW - 6);
					int eqSlot = System.Math.Max(20, indexSize - 2);
					int eqStep = eqSlot + 2;
					int eqMinH = 32 + 5 * eqStep + eqSlot + 10;
					popupH = System.Math.Min(eqMinH, pMaxH);
				}
				else if (isPaintInfoMe && (indexMenu == 5 || (indexMenu == 6 && indexBijuuMenu == 0)))
				{
					// Thú cưỡi & Vĩ thú: thu gọn ôm sát khung 168px bên trong + bảng thông tin dưới
					popupW = System.Math.Min(184, pVisW - 8);
					popupH = System.Math.Min(198, pMaxH);
				}
				else if (isPaintUpGrade)
				{
					// Nâng cấp (cả tab 0 Nâng cấp lẫn tab 1 Hành trang): thu hẹp 200px, dưới tab 0 là bảng cuộn Đá & Bảo hiểm
					popupW = System.Math.Min(200, pVisW - 8);
					popupH = System.Math.Min(200, pMaxH);
				}
				else if (isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen
					|| isPaintUpPearl || isPaintLuyenThach || isPaintTrade || isPaintLuyenNgoc || isPaintKhamNgoc
					|| isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc)
				{
					popupW = System.Math.Min(256, pVisW - 6);
					int craftMinH = 33 + 5 * indexSize + 28;
					popupH = System.Math.Min(System.Math.Max(h, craftMinH), pMaxH);
				}
				else
				{
					// Hành trang / Rương đồ / Shop: thu hẹp 200px cả bảng trên lẫn bảng thông tin dưới
					popupW = System.Math.Min(200, pVisW - 8);
					int bagMinH = 33 + 5 * indexSize + 27;
					popupH = System.Math.Min(bagMinH, pMaxH);
				}
				popupX = pVisW / 2 - popupW / 2;
				int availBelow = pCmdY - 3 - (pTopMin + popupH + 3);
				if (availBelow >= 56)
				{
					popupY = pTopMin;
				}
				else
				{
					popupY = System.Math.Max(pTopMin, (pCmdY - popupH) / 2);
				}
				return;
			}

			popupW = System.Math.Max(200, pVisW - 6);
			if (isPaintInfoMe && indexMenu == 3)
			{
				// Thông tin: 2 cột gọn trên dưới, cao 224px -> đúng 15 dòng mỗi bên (15*12=180px), còn lại cuộn
				popupW = System.Math.Min(254, pVisW - 8);
				popupH = System.Math.Min(224, pMaxH);
			}
			else if (isPaintInfoMe && indexMenu == 1)
			{
				// Kỹ năng: thu nhỏ gọn gàng ở giữa màn hình
				popupW = System.Math.Min(222, pVisW - 8);
				popupH = System.Math.Min(224, pMaxH);
			}
			else if (isPaintInfoMe && indexMenu == 2)
			{
				// Tiềm năng: thu nhỏ gọn gàng ở giữa màn hình
				popupW = System.Math.Min(214, pVisW - 8);
				popupH = System.Math.Min(204, pMaxH);
			}
			else if (isPaintZone || isPaintItemDell)
			{
				popupW = System.Math.Min(240, pVisW - 6);
				popupH = System.Math.Min(System.Math.Max(h, 33 + 5 * indexSize + 24), pMaxH);
			}
			else if (isPaintAlert)
			{
				popupW = System.Math.Min(248, pVisW - 8);
				popupH = System.Math.Min(h, System.Math.Max(95, pCmdY - 10));
			}
			else
			{
				popupH = System.Math.Min(System.Math.Max(h, pMaxH), pMaxH);
			}
			popupX = pVisW / 2 - popupW / 2;
			popupY = System.Math.Max(pTopMin, pTopMin + (pMaxH - popupH) / 2);
			return;
		}
		if (GameCanvas.isTouch && !isSmallUI() && !GameCanvas.isTouchControlSmallScreen && GameCanvas.currentScreen is GameScr)
		{
			if (popupW < FRAME_L_W) popupW = FRAME_L_W;
			if (popupH < FRAME_L_H) popupH = FRAME_L_H;
		}
		if (GameCanvas.w == 128 || GameCanvas.h <= 208)
		{
			popupW = 126;
			popupH = 160;
			popupX = gW2 - popupW / 2;
			popupY = gH2 - popupH / 2;
			if (popupY < -10)
			{
				popupY = -10;
			}
			if (GameCanvas.h > 208 && popupY < 0)
			{
				popupY = 0;
			}
			if (GameCanvas.h == 208 && popupY < 10)
			{
				popupY = 10;
			}
			return;
		}
		int visW = GameCanvas.getVisibleWidth();
		int visH = GameCanvas.getVisibleHeight();
		if (popupW > visW - 8)
		{
			popupW = visW - 8;
		}
		int cmdY = GameCanvas.getCmdBarY();
		int cmdH = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;

		// Bảng Size L có hộp tiêu đề paintTitle2 tách hẳn phía trên viền bảng 3px (boxH = 22 => popupY >= 32, boxY >= 7)
		bool isSizeLTitleAbove = isPaintPhucLoi || isPaintHoatDong || isDauGia || isPaintRanking
			|| isPaintAdminPanel || isPaintClanList || isPaintDameLog || isPaintFlySwordUi;

		// Nhóm 1 (+ Bảng Cài Đặt XL): Bảng không có nút trái/giữa hoặc hạ đáy ngang tâm dọc nút Đóng
		bool isBottomAtCmdCenter = isSizeLTitleAbove
			|| isPaintClan || isPaintTeam || isPaintAuto || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintRankedList || isPaintList;

		const int TITLE2_BOX_H = 22;
		int minSizeLPopupY = TITLE2_BOX_H + 10; // 32px => boxY = popupY - 22 - 3 >= 7px (tách rõ thanh EXP)

		int targetBottomY = isPaintAlert
			? (cmdY - 6)
			: (isBottomAtCmdCenter ? (cmdY + cmdH / 2) : (cmdY - 3));
		int topMinY = isPaintAlert ? 8 : (isSizeLTitleAbove ? minSizeLPopupY : 14);
		int maxPopupH = targetBottomY - topMinY;
		if (!isPaintAlert && maxPopupH < 200)
		{
			maxPopupH = System.Math.Max(175, targetBottomY - topMinY);
		}
		else if (isPaintAlert && maxPopupH < 95)
		{
			maxPopupH = System.Math.Max(95, visH - 12);
		}
		if (popupH > maxPopupH)
		{
			popupH = maxPopupH;
		}
		popupX = visW / 2 - popupW / 2;

		if (isPaintAlert)
		{
			// Nhóm 3 — Bảng thoại / đọc văn bản NPC: cân bằng giữa màn hình, không đè nút Đóng
			popupY = (visH - popupH) / 2;
			if (popupY > cmdY - popupH - 6)
			{
				popupY = cmdY - popupH - 6;
			}
			if (popupY < 8)
			{
				popupY = 8;
			}
		}
		else if (isBottomAtCmdCenter)
		{
			// Nhóm 1 (+ Cài Đặt XL) — Hạ đáy bảng ngang tâm dọc nút Đóng (tách thanh EXP & X6 Tab1)
			popupY = (cmdY + cmdH / 2) - popupH;
			if (popupY < topMinY)
			{
				popupY = topMinY;
			}
		}
		else
		{
			// Nhóm 2 — Bảng có nút chức năng phía dưới: đáy bảng ngang mép trên nút Đóng / Sắp xếp
			popupY = cmdY - 3 - popupH;
			if (popupY < topMinY)
			{
				popupY = topMinY;
			}
		}
	}

	public void paintSkillInfo(mGraphics g, Skill skill)
	{
		if (Char.getMyChar().clevel >= skill.level)
		{
			mFont.tahoma_7_white.drawString(g, mResources.LEVELNEED + " " + skill.level, xstart + 5, yPaint += 12, 0);
		}
		else
		{
			mFont.tahoma_7_red.drawString(g, mResources.LEVELNEED + " " + skill.level, xstart + 5, yPaint += 12, 0);
		}
		if (skill.template.type != 0)
		{
			indexRowMax += 4;
			mFont.tahoma_7_white.drawString(g, mResources.MAX_FIGHT + ": " + skill.maxFight, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.MANA_USE + ": " + skill.manaUse, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.RANGE_ATTACK + ": " + skill.dx, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.TIME_LOOP + ": " + skill.strTimeReplay() + " " + mResources.SECOND, xstart + 5, yPaint += 12, 0);
		}
		indexRowMax++;
	}

	public void paintSkillOption(mGraphics g, Skill skill)
	{
		int maxW = GameCanvas.isPortraitUI() ? (popupW - 26) : 145;
		SkillOption[] options = skill.options;
		foreach (SkillOption skillOption in options)
		{
			if (mFont.tahoma_7_white.getWidth(skillOption.getOptionString()) > maxW)
			{
				MyVector myVector = mFont.tahoma_7_white.splitFontVector(skillOption.getOptionString(), maxW);
				for (int j = 0; j < myVector.size(); j++)
				{
					mFont.tahoma_7_white.drawString(g, myVector.elementAt(j).ToString(), xstart + 5, yPaint += 12, 0);
					indexRowMax++;
				}
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, skillOption.getOptionString(), xstart + 5, yPaint += 12, 0);
				indexRowMax++;
			}
		}
	}

	public void paintKyNang(mGraphics g)
	{
		if (indexMenu != 1)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		bool portrait = GameCanvas.isPortraitUI();
		int halfW = portrait ? popupW : (popupW / 2);
		// === BÊN TRÁI (hoặc toàn khung ở màn dọc): Kỹ năng ===
		mFont.tahoma_7b_white.drawString(g, mResources.SKILL_POINT, popupX + 10, popupY + 30, 0);
		mFont.tahoma_7b_white.drawString(g, string.Empty + Char.getMyChar().sPoint, popupX + halfW - 10, popupY + 30, mFont.RIGHT);
		Paint.PaintObsidianSubBox(g, popupX + 5, popupY + 44, halfW - 10, indexSize + 2, 5);
		int detailBoxH = portrait ? (popupH - 58 - indexSize) : (popupH - 65 - indexSize);
		Paint.PaintObsidianSubBox(g, popupX + 5, popupY + 49 + indexSize, halfW - 10, detailBoxH, 6);
		int num = Char.getMyChar().nClass.skillTemplates.Length;
		xstart = popupX + 6;
		ystart = popupY + 45;
		scrMain.setStyle(num, indexSize + 2, xstart, ystart, halfW - 12, indexSize, false, 1);
		scrMain.setClip(g);
		for (int i = 0; i < num; i++)
		{
			int skCellX = xstart + i * (indexSize + 2);
			bool skFocus = (indexTitle == 1 && i == indexSelect);
			Paint.PaintObsidianSlot(g, skCellX + 1, ystart + 1, indexSize - 2, indexSize - 2, skFocus, false, 4);
			SmallImage.drawSmallImage(g, Char.getMyChar().nClass.skillTemplates[i].iconId, skCellX + indexSize / 2, ystart + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (skFocus)
			{
				Paint.PaintObsidianSlotFocus(g, skCellX + 1, ystart + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		xstart += (portrait ? 4 : 8);
		ystart += 6;
		// === BÊN PHẢI: Tiềm năng (chỉ hiện gộp ở màn ngang; màn dọc tách tab Tiềm năng riêng) ===
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		resetTranslate(g);
		if (!portrait)
		{
			int rightX = popupX + halfW;
			int rightW = popupW - halfW;
			mFont.tahoma_7b_white.drawString(g, mResources.POTENTIAL_POINT, rightX + 10, popupY + 30, 0);
			mFont.tahoma_7b_white.drawString(g, string.Empty + Char.getMyChar().pPoint, rightX + rightW - 10, popupY + 30, mFont.RIGHT);
			int rowH = (popupH - 80) / 5;
			int rowY = popupY + 46;
			for (int i = 0; i < Char.getMyChar().potential.Length; i++)
			{
				int potBoxY = rowY + i * (rowH + 4);
				bool potFocus = (indexTiemNang > 0 && indexTiemNang - 1 == i);
				Paint.PaintObsidianSubBox(g, rightX + 5, potBoxY, rightW - 10, rowH, 6, potFocus);
				mFont.tahoma_7b_yellow.drawStringVCenter(g, string.Empty + Char.getMyChar().potential[i], rightX + rightW - 11, potBoxY, rowH, mFont.RIGHT);
				mFont.tahoma_7b_white.drawStringVCenter(g, mResources.NAMEPOTENTIAL[i], rightX + 11, potBoxY, rowH, mFont.LEFT);
			}
			if (indexTiemNang > 0)
			{
				switch (Char.getMyChar().nClass.classId)
				{
				case 0:
					mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL1[0], rightX + 10, rowY + (rowH - 10) / 2 + 4 * (rowH + 4), 0);
					break;
				case 1:
				case 3:
				case 5:
					mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL2[indexTiemNang - 1], rightX + 10, rowY + (rowH - 10) / 2 + 4 * (rowH + 4), 0);
					break;
				case 2:
				case 4:
				case 6:
					mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL3[indexTiemNang - 1], rightX + 10, rowY + (rowH - 10) / 2 + 4 * (rowH + 4), 0);
					break;
				}
			}
		}
		// === CHI TIẾT KỸ NĂNG (bên trái / toàn khung ở màn dọc) ===
		if (indexTitle != 1 || indexSelect < 0)
		{
			return;
		}
		resetTranslate(g);
		SkillTemplate skillTemplate = Char.getMyChar().nClass.skillTemplates[indexSelect];
		indexRowMax = 4 + skillTemplate.description.Length;
		Skill skill = Char.getMyChar().getSkill(skillTemplate);
		int num2 = popupX;
		int num3 = ystart + indexSize + 2;
		int w = portrait ? (popupW - 8) : (halfW - 6);
		int h = portrait ? (popupH - 63 - indexSize) : (popupH - 70 - indexSize);
		scrInfo.setClip(g, num2, num3, w, h);
		yPaint = ystart + 18;
		if (skill == null)
		{
			skill = ((skillTemplate.skills.Length <= 1) ? skillTemplate.skills[0] : skillTemplate.skills[1]);
			mFont.tahoma_7b_red.drawString(g, skillTemplate.name, xstart + 5, yPaint += 12, 0);
			for (int j = 0; j < skillTemplate.description.Length; j++)
			{
				mFont.tahoma_7_white.drawString(g, skillTemplate.description[j], xstart + 5, yPaint += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.SKILLTYPE[skillTemplate.type], xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.LEVELMAX + ": " + skillTemplate.maxPoint, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.LEVELNEXT, skill.point + string.Empty), xstart + 5, yPaint += 12, 0);
			paintSkillInfo(g, skill);
			paintSkillOption(g, skill);
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, skillTemplate.name, xstart + 5, yPaint += 12, 0);
			for (int k = 0; k < skillTemplate.description.Length; k++)
			{
				mFont.tahoma_7_white.drawString(g, skillTemplate.description[k], xstart + 5, yPaint += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.SKILLTYPE[skillTemplate.type], xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.LEVELMAX + ": " + skillTemplate.maxPoint, xstart + 5, yPaint += 12, 0);
			if (skill.point == skillTemplate.maxPoint)
			{
				mFont.tahoma_7_blue.drawString(g, mResources.LEVELEDMAX, xstart + 5, yPaint += 12, 0);
				paintSkillInfo(g, skill);
				paintSkillOption(g, skill);
			}
			else
			{
				mFont.tahoma_7_blue.drawString(g, mResources.replace(mResources.LEVELNOW, skill.point + string.Empty), xstart + 5, yPaint += 12, 0);
				paintSkillInfo(g, skill);
				paintSkillOption(g, skill);
				int num4 = 0;
				for (num4 = 0; num4 < skillTemplate.skills.Length; num4++)
				{
					if (skillTemplate.skills[num4].Equals(skill))
					{
						num4++;
						break;
					}
				}
				mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.LEVELNEXT, string.Empty + skillTemplate.skills[num4].point), xstart + 5, yPaint += 12, 0);
				paintSkillInfo(g, skillTemplate.skills[num4]);
				indexRowMax++;
				paintSkillOption(g, skillTemplate.skills[num4]);
			}
		}
		scrInfo.setStyle(indexRowMax, 12, num2, num3, w, h, true, 1);
		if (indexRow >= 0)
		{
			SmallImage.drawSmallImage(g, 942, xstart + 2, ystart + 32 + indexRow * 12, 0, StaticObj.TOP_RIGHT);
		}
	}

	public void paintHanhTrang(mGraphics g)
	{
		if (indexMenu == 0)
		{
			paintBag(g, mResources.MENUME);
		}
	}

	public void paintBag(mGraphics g, string[] titles)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, true);
			paintBagItem(g, Char.getMyChar().arrItemBag);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public static string FormatSlotQuantity(int qty)
	{
		if (qty >= 1000000)
		{
			int m = qty / 1000000;
			int d = (qty % 1000000) / 100000;
			return (d > 0) ? (m + "." + d + "M") : (m + "M");
		}
		if (qty >= 100000)
		{
			return (qty / 1000) + "K";
		}
		return string.Empty + qty;
	}

	private void paintBagItem(mGraphics g, Item[] items)
	{
		rows = (items != null && columns > 0) ? ((items.Length + columns - 1) / columns) : 0; // GKK-PATCH
		int num = 5;
		scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, num * indexSize, true, 6);
		scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
		int firstRow = (indexSize > 0) ? System.Math.Max(0, scrMain.cmy / indexSize - 1) : 0;
		int lastRow = (indexSize > 0) ? System.Math.Min(rows - 1, (scrMain.cmy + scrMain.height) / indexSize + 1) : (rows - 1);
		int slotBase = firstRow * columns;
		int visSlots = (lastRow >= firstRow) ? ((lastRow - firstRow + 1) * columns) : 0;
		bool useMask = (items != null && visSlots > 0 && visSlots <= 64);
		ulong occupiedMask = 0UL;
		if (useMask)
		{
			for (int k = 0; k < items.Length; k++)
			{
				Item it = items[k];
				if (it != null)
				{
					int rel = it.indexUI - slotBase;
					if ((uint)rel < (uint)visSlots)
					{
						occupiedMask |= (1UL << rel);
					}
				}
			}
		}
		for (int i = firstRow; i <= lastRow; i++)
		{
			for (int j = 0; j < columns; j++)
			{
				if (useMask)
				{
					int rel = (i - firstRow) * columns + j;
					if ((occupiedMask & (1UL << rel)) != 0UL)
					{
						continue;
					}
				}
				Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
			}
		}
		if (items != null)
		{
			for (int k = 0; k < items.Length; k++)
			{
				Item item = items[k];
				if (item != null)
				{
					int num2 = item.indexUI / columns;
					if (num2 < firstRow || num2 > lastRow)
					{
						continue;
					}
					int num3 = item.indexUI - num2 * columns;
					int sx = xstart + num3 * indexSize;
					int sy = ystart + num2 * indexSize;
					Paint.PaintObsidianSlotBg(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !item.isLock, 4);
					paintItem(g, item, sx, sy, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
					string bagBadge = (item.template != null && item.template.id == 1460)
						? PhucLoi.ResolveItemSlotBadge(item)
						: ((item.quantity > 1) ? FormatSlotQuantity(item.quantity) : string.Empty);
					if (!string.IsNullOrEmpty(bagBadge))
					{
						mFont.number_yellow.drawString(g, bagBadge, sx + indexSize - 1, sy + indexSize - mFont.number_yellow.getHeight(), 1);
					}
				}
			}
		}
		if (indexTitle > 0 && indexSelect >= 0)
		{
			int num4 = indexSelect / columns;
			int num5 = indexSelect - num4 * columns;
			Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
		}
	}

	private void paintBagItem2(mGraphics g, short[] items)
    {
        rows = items.Length / columns;
        int num = 5;
        scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, num * indexSize, true, 6);
        scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
        int firstRow = (indexSize > 0) ? System.Math.Max(0, scrMain.cmy / indexSize - 1) : 0;
        int lastRow = (indexSize > 0) ? System.Math.Min(rows - 1, (scrMain.cmy + scrMain.height) / indexSize + 1) : (rows - 1);
        for (int i = firstRow; i <= lastRow; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
            }
        }
        int startIdx = System.Math.Max(0, firstRow * columns);
        int endIdx = System.Math.Min(items.Length, (lastRow + 1) * columns);
        for (int i = startIdx; i < endIdx; i++)
        {
            short id = items[i];
            if (id > 0)
            {
                int num2 = i / columns;
                int num3 = i - num2 * columns;
                ItemTemplate var7 = ItemTemplates.get(id);
                if (var7 != null)
                {
                    SmallImage.drawSmallImage(g, var7.iconID, xstart + num3 * indexSize + indexSize / 2, ystart + num2 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
        }
        if (indexTitle > 0 && indexSelect >= 0)
        {
            int num4 = indexSelect / columns;
            int num5 = indexSelect - num4 * columns;
            Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
        }
    }


	private void paintSelectHighlight(int x, int y, mGraphics g)
	{
		g.drawImage(imgSelect, x - 5, y - 5, 0);
	}

	public void paintUpgradeEffect(int x, int y, int upgrade, mGraphics g)
	{
		if (g.isOutsideClip(x - indexSize, y - indexSize, indexSize * 2, indexSize * 2))
		{
			return;
		}
		int num = indexSize - 2;
		int num2 = 0;
		int num3 = ((upgrade >= 4) ? ((upgrade < 8) ? 1 : ((upgrade < 12) ? 2 : ((upgrade > 14) ? 4 : 3))) : 0);
		for (int i = num2; i < size.Length; i++)
		{
			int num4 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - i * 4);
			int num5 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - i * 4);
			g.setColor(colorBorder[num3][i]);
			g.fillRect(num4 - size[i] / 2, num5 - size[i] / 2, size[i], size[i]);
		}
		if (upgrade == 4 || upgrade == 8)
		{
			for (int j = num2; j < size.Length; j++)
			{
				int num6 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num * 2 - j * 4);
				int num7 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num * 2 - j * 4);
				g.setColor(colorBorder[num3 - 1][j]);
				g.fillRect(num6 - size[j] / 2, num7 - size[j] / 2, size[j], size[j]);
			}
		}
		if (upgrade != 1 && upgrade != 4 && upgrade != 8)
		{
			for (int k = num2; k < size.Length; k++)
			{
				int num8 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num * 2 - k * 4);
				int num9 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num * 2 - k * 4);
				g.setColor(colorBorder[num3][k]);
				g.fillRect(num8 - size[k] / 2, num9 - size[k] / 2, size[k], size[k]);
			}
		}
		if (upgrade != 1 && upgrade != 4 && upgrade != 8 && upgrade != 12 && upgrade != 2 && upgrade != 5 && upgrade != 9)
		{
			for (int l = num2; l < size.Length; l++)
			{
				int num10 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num - l * 4);
				int num11 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num - l * 4);
				g.setColor(colorBorder[num3][l]);
				g.fillRect(num10 - size[l] / 2, num11 - size[l] / 2, size[l], size[l]);
			}
		}
		if (upgrade != 1 && upgrade != 4 && upgrade != 8 && upgrade != 12 && upgrade != 2 && upgrade != 5 && upgrade != 9 && upgrade != 13 && upgrade != 3 && upgrade != 6 && upgrade != 10 && upgrade != 15)
		{
			for (int m = num2; m < size.Length; m++)
			{
				int num12 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num * 3 - m * 4);
				int num13 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num * 3 - m * 4);
				g.setColor(colorBorder[num3][m]);
				g.fillRect(num12 - size[m] / 2, num13 - size[m] / 2, size[m], size[m]);
			}
		}
	}

	private int upgradeEffectY(int tick)
	{
		int num = indexSize - 2;
		int num2 = normalizeUpgradeEffectTick(tick, 4 * num);
		if (0 <= num2 && num2 < num)
		{
			return 0;
		}
		if (num <= num2 && num2 < num * 2)
		{
			return num2 % num;
		}
		if (num * 2 <= num2 && num2 < num * 3)
		{
			return num;
		}
		return num - num2 % num;
	}

	private int normalizeUpgradeEffectTick(int tick, int period)
	{
		int num = tick % period;
		if (num < 0)
		{
			num += period;
		}
		return num;
	}

	private void paintItemFrame_shopOnline(mGraphics g, string titles, bool paintMoney)
	{
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (paintMoney)
		{
			mFont.tahoma_7_white.drawString(g, mResources.XU + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + 6, popupY + popupH - 16, 0);
			mFont.tahoma_7_white.drawString(g, mResources.YEN + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW - 6, popupY + popupH - 16, 1);
			if (isPaintTrade)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECTTRADE, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else if (isPaintUpPearl)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECTPEARL, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else if (isPaintSplit)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECT_ITEM, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.LUONG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().luong), popupX + popupW / 2, popupY + popupH - 16, 2);
			}
		}
		paintTitle(g, titles, titles.Length > 1);
		xstart = GameCanvas.isPortraitUI() ? (popupX + (popupW - columns * indexSize) / 2) : (popupX + 5);
		ystart = popupY + 33;
		int num = 5;
		Paint.PaintObsidianSubBox(g, xstart - 2, ystart - 2, columns * indexSize + 4, num * indexSize + 4, 6);
	}

	public void paintShopOnline(mGraphics g, Item[] items)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame_shopOnline(g, Name_store, true);
			if (items == null)
			{
				GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
				mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
				return;
			}
			if (items.Length <= 30)
			{
				rows = 5;
			}
			else if (items.Length % columns == 0)
			{
				rows = items.Length / columns;
			}
			else
			{
				rows = items.Length / columns + 1;
			}
			scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, 5 * indexSize, true, 6);
			scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
			int firstRow = (indexSize > 0) ? System.Math.Max(0, scrMain.cmy / indexSize - 1) : 0;
			int lastRow = (indexSize > 0) ? System.Math.Min(rows - 1, (scrMain.cmy + scrMain.height) / indexSize + 1) : (rows - 1);
			int slotBase = firstRow * columns;
			int visSlots = (lastRow >= firstRow) ? ((lastRow - firstRow + 1) * columns) : 0;
			bool useMask = (visSlots > 0 && visSlots <= 64);
			ulong unlockedMask = 0UL;
			if (useMask)
			{
				for (int k = 0; k < items.Length; k++)
				{
					Item it = items[k];
					if (it != null && !it.isLock)
					{
						int rel = it.indexUI - slotBase;
						if ((uint)rel < (uint)visSlots)
						{
							unlockedMask |= (1UL << rel);
						}
					}
				}
			}
			for (int i = firstRow; i <= lastRow; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					bool isUnlockedSlot = useMask && ((unlockedMask & (1UL << ((i - firstRow) * columns + j))) != 0UL);
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, isUnlockedSlot, 4);
				}
			}
			for (int k = 0; k < items.Length; k++)
			{
				Item item = items[k];
				if (item != null)
				{
					int num = item.indexUI / columns;
					if (num < firstRow || num > lastRow)
					{
						continue;
					}
					int num2 = item.indexUI - num * columns;
					int sx = xstart + num2 * indexSize;
					int sy = ystart + num * indexSize;
					if (!useMask && !item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, sx + indexSize / 2, sy + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
				}
			}
			if (indexTitle > 0 && indexSelect >= 0)
			{
				int num3 = indexSelect / columns;
				int num4 = indexSelect - num3 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
		}
	}

	private int upgradeEffectX(int tick)
	{
		int num = indexSize - 2;
		int num2 = normalizeUpgradeEffectTick(tick, 4 * num);
		if (0 <= num2 && num2 < num)
		{
			return num2 % num;
		}
		if (num <= num2 && num2 < num * 2)
		{
			return num;
		}
		if (num * 2 <= num2 && num2 < num * 3)
		{
			return num - num2 % num;
		}
		return 0;
	}
}
