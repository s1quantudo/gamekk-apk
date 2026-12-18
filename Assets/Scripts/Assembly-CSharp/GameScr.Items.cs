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
				|| isPaintAdminPanel || isPaintClanList || isPaintDameLog;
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
			|| isPaintAdminPanel || isPaintClanList || isPaintDameLog;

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

	public void paintItemList(mGraphics g, string[] titles, Item[] items)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, true);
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
			int num = 5;
			scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, num * indexSize, true, 6);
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
					int num2 = item.indexUI / columns;
					if (num2 < firstRow || num2 > lastRow)
					{
						continue;
					}
					int num3 = item.indexUI - num2 * columns;
					int sx = xstart + num3 * indexSize;
					int sy = ystart + num2 * indexSize;
					if (!useMask && !item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					if (GameCanvas.gameTick % 6 == 0)
					{
						item.indexFrame = (item.indexFrame + 1) % 3;
					}
					if (item.isNewitem())
					{
						g.drawImage(GameCanvas.backitem, sx + indexSize / 2, sy + indexSize / 2, 3);
					}
					SmallImage.drawSmallImageNew(g, item.template.iconID, sx + indexSize / 2, sy + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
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
		catch (Exception)
		{
		}
	}

	private void paintItemFrame(mGraphics g, string[] titles, bool paintMoney)
	{
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (paintMoney && !isPaintItemDell)
		{
			bool compactMoney = GameCanvas.isPortraitUI() && popupW <= 204;
			if (compactMoney)
			{
				mFont.tahoma_7_white.drawString2(g, mResources.XU + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + 5, popupY + popupH - 15, 0, 5.6f);
				mFont.tahoma_7_white.drawString2(g, mResources.YEN + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW - 5, popupY + popupH - 15, 1, 5.6f);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.XU + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + 6, popupY + popupH - 16, 0);
				mFont.tahoma_7_white.drawString(g, mResources.YEN + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW - 6, popupY + popupH - 16, 1);
			}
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
			else if (compactMoney)
			{
				mFont.tahoma_7_yellow.drawString2(g, mResources.LUONG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().luong), popupX + popupW / 2, popupY + popupH - 15, 2, 5.6f);
			}
			else
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.LUONG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().luong), popupX + popupW / 2, popupY + popupH - 16, 2);
			}
		}
		paintTitle(g, titles[indexMenu], titles.Length > 1);
		xstart = ((GameCanvas.isPortraitUI() || isPaintZone || isPaintItemDell) ? (popupX + (popupW - columns * indexSize) / 2) : (popupX + 5));
		ystart = popupY + 33;
		if (!isPaintZone)
		{
			int num = 5;
			Paint.PaintObsidianSubBox(g, xstart - 2, ystart - 2, columns * indexSize + 4, num * indexSize + 4, 6);
		}
	}

	public void paintBox(mGraphics g, string[] titles)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, false);
			if (Char.getMyChar().arrItemBox == null)
			{
				GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
				mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
			}
			else
			{
				string gkkBoxTitle = (svTitle != null && svTitle.Length > 0) ? svTitle : ((titles != null && titles.Length > 0 && titles[0] != null) ? titles[0] : string.Empty);
				bool isKhaiPhongBox = gkkBoxTitle.IndexOf("Khai Phong") >= 0;
				bool isVipUpgradeBox = gkkBoxTitle.IndexOf("Nâng cấp") >= 0;
				bool isEventShopBox = gkkBoxTitle.IndexOf("Shop Sự Kiện") >= 0;
				bool isTestShelfBox = gkkBoxTitle.IndexOf("TEST") >= 0 || gkkBoxTitle.IndexOf("Kệ ") >= 0;
				bool isCoinShopBox = !isKhaiPhongBox && !isVipUpgradeBox && !isEventShopBox && !isTestShelfBox && (gkkBoxTitle.IndexOf("Shop") >= 0 || gkkBoxTitle.IndexOf("Coin") >= 0 || gkkBoxTitle.IndexOf("VIP") >= 0 || gkkBoxTitle.IndexOf("Cửa hàng") >= 0);
				if (isKhaiPhongBox)
				{
					mFont.tahoma_7_yellow.drawString(g, "Khai Phong Phù hiện có: " + NinjaUtil.numberToString(string.Empty + virtualBoxBalance), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isVipUpgradeBox)
				{
					mFont.tahoma_7_yellow.drawString(g, "Xu hiện có: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isCoinShopBox)
				{
					string dualFooter = "Coin: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coin)
						+ " | CoinGKK: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coinGKK);
					if (GameCanvas.isPortraitUI() && popupW <= 204)
					{
						mFont.tahoma_7_yellow.drawString2(g, dualFooter, popupX + popupW / 2, popupY + popupH - 17, 2, 5.8f);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, dualFooter, popupX + popupW / 2, popupY + popupH - 18, 2);
					}
				}
				else if (isEventShopBox)
				{
					mFont.tahoma_7_white.drawString(g, "Điểm SK hiện có: " + NinjaUtil.numberToString(string.Empty + virtualBoxBalance), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isTestShelfBox)
				{
					mFont.tahoma_7_white.drawString(g, "Yên hiện có: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, mResources.XUINBAG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xuInBox), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				paintBagItem(g, Char.getMyChar().arrItemBox);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintItemDell(mGraphics g, string[] titles)
    {
        try
        {
            resetTranslate(g);
            paintItemFrame(g, titles, false);
            paintBagItem2(g, cfgArrItemDell);
        }
        catch (Exception ex)
        {
            Out.println(ex.Message + ex.StackTrace);
        }
    }

	private void getUpgradeSlotCoords(out int slot0X, out int slot1X, out int slotY, out int gridX, out int gridY, out int arrowX)
	{
		gridY = popupY + 34 + indexSize;
		slotY = gridY - indexSize - 3;
		if (GameCanvas.isPortraitUI() && isPaintUpGrade)
		{
			gridX = popupX + (popupW - columns * indexSize) / 2;
			slot0X = popupX + popupW / 2 - indexSize - 14;
			slot1X = popupX + popupW / 2 + 14;
			arrowX = popupX + popupW / 2;
		}
		else
		{
			gridX = popupX + 3;
			slot0X = popupX + 45;
			slot1X = popupX + 100;
			arrowX = slot0X + 43;
		}
	}

	private void collectPortraitUpgradeMaterials(MyVector dst)
	{
		dst.removeAllElements();
		Char my = Char.getMyChar();
		if (my == null || my.arrItemBag == null)
		{
			return;
		}
		for (int i = 0; i < my.arrItemBag.Length; i++)
		{
			Item it = my.arrItemBag[i];
			if (it != null && it.template != null && (it.template.type == 26 || it.template.type == 28))
			{
				dst.addElement(it);
			}
		}
	}

	private bool getPortraitUpgradeMaterialsRect(out int px, out int py, out int pw, out int ph, out int gridX, out int gridY, out int gridW, out int gridH)
	{
		px = popupX;
		pw = popupW;
		py = popupY + popupH + 3;
		ph = GameCanvas.getCmdBarY() - 3 - py;
		gridW = columns * indexSize;
		gridX = px + (pw - gridW) / 2;
		gridY = py + 17;
		gridH = ph - 21;
		return ph >= 52 && gridH >= indexSize;
	}

	private void paintPortraitUpgradeMaterials(mGraphics g)
	{
		int px, py, pw, ph, gx, gy, gw, gh;
		if (!getPortraitUpgradeMaterialsRect(out px, out py, out pw, out ph, out gx, out gy, out gw, out gh))
		{
			return;
		}
		resetTranslate(g);
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		Paint.paintSubFrame(g, px - 1, py - 1, pw + 2, ph + 2, 6);
		collectPortraitUpgradeMaterials(_portraitUpgMats);
		int count = _portraitUpgMats.size();
		mFont.tahoma_7b_yellow.drawString2(g, "Đá & Bảo hiểm (" + count + ")", px + pw / 2, py + 3, mFont.CENTER, 6.2f);
		Paint.PaintObsidianSubBox(g, gx - 2, gy - 2, gw + 4, gh + 4, 5);
		if (count <= 0)
		{
			mFont.tahoma_7_grey.drawString(g, "Không có đá / bảo hiểm", px + pw / 2, gy + gh / 2 - 5, mFont.CENTER);
			return;
		}
		int totalRows = (count + columns - 1) / columns;
		scrInfo.setStyle(totalRows, indexSize, gx, gy, gw, gh, true, columns);
		scrInfo.setClip(g, gx, gy, gw + 2, gh + 2);
		int firstRow = (indexSize > 0) ? System.Math.Max(0, scrInfo.cmy / indexSize - 1) : 0;
		int lastRow = (indexSize > 0) ? System.Math.Min(totalRows - 1, (scrInfo.cmy + scrInfo.height) / indexSize + 1) : (totalRows - 1);
		for (int r = firstRow; r <= lastRow; r++)
		{
			for (int c = 0; c < columns; c++)
			{
				int idx = r * columns + c;
				int sx = gx + c * indexSize;
				int sy = gy + r * indexSize;
				if (idx < count)
				{
					Item it = (Item)_portraitUpgMats.elementAt(idx);
					Paint.PaintObsidianSlotBg(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !it.isLock, 4);
					paintItem(g, it, sx, sy, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !it.isLock, 4);
					if (it.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
				}
				else
				{
					Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
		}
		resetTranslate(g);
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
	}

	private bool updateKeyPortraitUpgradeMaterials()
	{
		int px, py, pw, ph, gx, gy, gw, gh;
		if (!getPortraitUpgradeMaterialsRect(out px, out py, out pw, out ph, out gx, out gy, out gw, out gh))
		{
			return false;
		}
		collectPortraitUpgradeMaterials(_portraitUpgMats);
		int count = _portraitUpgMats.size();
		if (count <= 0)
		{
			return false;
		}
		int totalRows = (count + columns - 1) / columns;
		scrInfo.setStyle(totalRows, indexSize, gx, gy, gw, gh, true, columns);
		ScrollResult sr = scrInfo.updateKey();
		if (sr.isFinish && sr.selected >= 0 && sr.selected < count)
		{
			Item mat = (Item)_portraitUpgMats.elementAt(sr.selected);
			addPortraitUpgradeMaterial(mat);
			return true;
		}
		return sr.isDowning || GameCanvas.isPointerHoldIn(px, py, pw, ph);
	}

	public void paintUpgrade(mGraphics g, string[] titles)
	{
		try
		{
			rows = 3;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			int num, num2, num3, gridX, gridY, arrowX;
			getUpgradeSlotCoords(out num, out num2, out num3, out gridX, out gridY, out arrowX);
			xstart = gridX;
			ystart = gridY;
			Paint.PaintObsidianSlot(g, num, num3, indexSize, indexSize, false, itemUpGrade != null && !itemUpGrade.isLock, 4);
			if (itemUpGrade != null)
			{
				paintItem(g, itemUpGrade, num, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num3, indexSize, indexSize, !itemUpGrade.isLock, 4);
				if (itemUpGrade.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + itemUpGrade.upgrade + ")", num - 5, num3 + indexSize / 2 - 5, mFont.RIGHT);
			}
			SmallImage.drawSmallImage(g, 942, arrowX, ystart - 15, 0, StaticObj.VCENTER_HCENTER);
			Paint.PaintObsidianSlot(g, num2, num3, indexSize, indexSize, false, itemUpGrade != null && !itemUpGrade.isUpMax() && !itemUpGrade.isLock, 4);
			if (itemUpGrade != null && !itemUpGrade.isUpMax())
			{
				paintItem(g, itemUpGrade, num2, num3, 1, 1);
				Paint.PaintObsidianSlotBorder(g, num2, num3, indexSize, indexSize, !itemUpGrade.isLock, 4);
				if (itemUpGrade.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num2, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + (itemUpGrade.upgrade + 1) + ")", num2 + indexSize + (GameCanvas.isPortraitUI() ? 6 : 10), num3 + indexSize / 2 - 5, mFont.LEFT);
			}
			if (indexTitle == 1)
			{
				if (indexSelect == 0)
				{
					Paint.PaintObsidianSlotFocus(g, num, num3, indexSize, indexSize, 4);
				}
				if (indexSelect == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num2, num3, indexSize, indexSize, 4);
				}
			}
			if (itemUpGrade != null)
			{
				if (itemUpGrade.isUpMax())
				{
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.HELPUPGRADE[3], popupX + popupW / 2, ystart + rows * indexSize + 5, mFont.CENTER);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.HELPUPGRADE[3], popupX + 7, ystart + rows * indexSize + 5, mFont.LEFT);
					}
				}
				else
				{
					int num4 = 0;
					for (int i = 0; i < arrItemUpGrade.Length; i++)
					{
						if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 26)
						{
							num4 += crystals[arrItemUpGrade[i].template.id];
						}
					}
					int num5 = 0;
					int num6 = 0;
					if (itemUpGrade.isTypeClothe())
					{
						num5 = num4 * 100 / upClothe[itemUpGrade.upgrade];
						if (num5 > maxPercents[itemUpGrade.upgrade])
						{
							num5 = maxPercents[itemUpGrade.upgrade];
						}
						if (isPaintUpGradeGold)
						{
							num5 = (int)((double)num5 * 1.5);
							num6 = goldUps[itemUpGrade.upgrade];
						}

							if (coinUpClothes[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpClothes[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpClothes[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							if (num6 > Char.getMyChar().luong)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num5 + "%", xstart, ystart + rows * indexSize + 29, mFont.LEFT);
					}
					else if (itemUpGrade.isTypeAdorn())
					{
						num5 = num4 * 100 / upAdorn[itemUpGrade.upgrade];
						if (num5 > maxPercents[itemUpGrade.upgrade])
						{
							num5 = maxPercents[itemUpGrade.upgrade];
						}
						if (isPaintUpGradeGold)
						{
							num5 = (int)((double)num5 * 1.5);
							num6 = goldUps[itemUpGrade.upgrade];
						}
							if (coinUpAdorns[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpAdorns[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpAdorns[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							if (num6 > Char.getMyChar().luong)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num5 + "%", xstart, ystart + rows * indexSize + 29, mFont.LEFT);
						
					}
					else if (itemUpGrade.isTypeWeapon())
					{
						num5 = num4 * 100 / upWeapon[itemUpGrade.upgrade];
						if (num5 > maxPercents[itemUpGrade.upgrade])
						{
							num5 = maxPercents[itemUpGrade.upgrade];
						}
						if (isPaintUpGradeGold)
						{
							num5 = (int)((double)num5 * 1.5);
							num6 = goldUps[itemUpGrade.upgrade];
						}
							if (coinUpWeapons[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpWeapons[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpWeapons[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							if (num6 > Char.getMyChar().luong)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num5 + "%", xstart, ystart + rows * indexSize + 29, mFont.LEFT);
					}
				}
				AutoUpgrade.PaintStatus(g, xstart, ystart + rows * indexSize + 41);
			}
			else
			{
				for (int j = 0; j < 3; j++)
				{
					mFont.tahoma_7_white.drawString(g, mResources.HELPUPGRADE[j], xstart, ystart + rows * indexSize + 5 + j * 12, mFont.LEFT);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int k = 0; k < rows; k++)
			{
				for (int l = 0; l < columns; l++)
				{
					Paint.PaintObsidianSlot(g, xstart + l * indexSize + 1, ystart + k * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int m = 0; m < arrItemUpGrade.Length; m++)
			{
				Item item = arrItemUpGrade[m];
				if (item != null)
				{
					int num9 = m / columns;
					int num10 = m - num9 * columns;
					int sx = xstart + num10 * indexSize;
					int sy = ystart + num9 * indexSize;
					if (!item.isLock)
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
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num7 = indexSelect / columns;
				int num8 = indexSelect - num7 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num8 * indexSize + 1, ystart + num7 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (effUpok != null)
			{
				SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, num + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx + 1, num3 + indexSize / 2 + 9 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (GameCanvas.gameTick % 2 == 0)
				{
					indexEff++;
					if (indexEff >= effUpok.arrEfInfo.Length)
					{
						indexEff = 0;
						effUpok = null;
					}
				}
			}
			if (GameCanvas.isPortraitUI() && isPaintUpGrade && indexMenu == 0)
			{
				paintPortraitUpgradeMaterials(g);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintItem(mGraphics g, Item item, int x, int y)
	{
		paintItem(g, item, x, y, 0, 0);
	}

	public void paintItemInSlot(mGraphics g, Item item, int x, int y)
	{
		paintItem(g, item, x, y, 0, 0);
	}

	public void paintStands(mGraphics g, string[] titles)
	{
		try
		{
			rows = 5;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintItemFrame(g, titles, false);
			Paint.PaintObsidianSubBox(g, popupX + 3, popupY + 32, 168, 140, 6);
			int num = popupX + 74;
			int num2 = popupY + 40 + indexSize;
			mFont.tahoma_7_white.drawString(g, mResources.ITEM_SELL, num + indexSize / 2, num2 - indexSize / 2 - 4, mFont.CENTER);
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, indexTitle == 1, itemSell != null && !itemSell.isLock, 4);
			if (itemSell != null)
			{
				paintItem(g, itemSell, num, num2, 0, 1);
				if (indexTitle == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSell.isLock, 4);
				}
				if (itemSell.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
				string sellBadge = (itemSell.template != null && itemSell.template.id == 1460)
					? PhucLoi.ResolveItemSlotBadge(itemSell)
					: ((itemSell.quantity > 1) ? (string.Empty + itemSell.quantity) : string.Empty);
				if (!string.IsNullOrEmpty(sellBadge))
				{
					mFont.number_yellow.drawString(g, sellBadge, num + indexSize, num2 + indexSize / 2 + 6, 1);
				}
			}
			mFont.tahoma_7_white.drawString(g, mResources.MONEY_SELL, num + indexSize / 2, num2 + 3 * indexSize / 2 + 2, mFont.CENTER);
			if (Char.getMyChar().xu < 5000)
			{
				mFont.tahoma_7_red.drawString(g, mResources.SALENEED, num + indexSize / 2, popupY + popupH - 25, mFont.CENTER);
				mFont.tahoma_7_red.drawString(g, mResources.SALETAX, num + indexSize / 2, popupY + popupH - 13, mFont.CENTER);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.SALENEED, num + indexSize / 2, popupY + popupH - 25, mFont.CENTER);
				mFont.tahoma_7_white.drawString(g, mResources.SALETAX, num + indexSize / 2, popupY + popupH - 13, mFont.CENTER);
			}
			tfText.x = popupX + 40;
			tfText.y = popupY + 130;
			tfText.paint(g);
		}
		catch (Exception)
		{
		}
	}

	public void paintConvert(mGraphics g, string[] titles)
	{
		try
		{
			rows = 3;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 45;
			int num2 = popupX + 100;
			int num3 = ystart - indexSize - 3;
			Paint.PaintObsidianSlot(g, num, num3, indexSize, indexSize, false, arrItemConvert[0] != null && !arrItemConvert[0].isLock, 4);
			if (arrItemConvert[0] != null)
			{
				paintItem(g, arrItemConvert[0], num, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num3, indexSize, indexSize, !arrItemConvert[0].isLock, 4);
				if (arrItemConvert[0].isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + arrItemConvert[0].upgrade + ")", num - 5, num3 + indexSize / 2 - 5, mFont.RIGHT);
			}
			SmallImage.drawSmallImage(g, 942, num + 43, ystart - 15, 0, StaticObj.VCENTER_HCENTER);
			Paint.PaintObsidianSlot(g, num2, num3, indexSize, indexSize, false, arrItemConvert[1] != null && !arrItemConvert[1].isLock, 4);
			if (arrItemConvert[1] != null)
			{
				Item item = arrItemConvert[1].clone();
				if (arrItemConvert[0] != null && arrItemConvert[0].template.type == item.template.type && arrItemConvert[1].template.level >= arrItemConvert[0].template.level)
				{
					item.upgrade = arrItemConvert[0].upgrade;
				}
				paintItem(g, item, num2, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num2, num3, indexSize, indexSize, !item.isLock, 4);
				if (item.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num2, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + item.upgrade + ")", num2 + indexSize + 10, num3 + indexSize / 2 - 5, mFont.LEFT);
			}
			if (indexTitle == 1)
			{
				if (indexSelect == 0)
				{
					Paint.PaintObsidianSlotFocus(g, num, num3, indexSize, indexSize, 4);
				}
				if (indexSelect == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num2, num3, indexSize, indexSize, 4);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			Item item2 = arrItemConvert[2];
			if (item2 != null)
			{
				int num4 = 0 / columns;
				int num5 = -(num4 * columns);
				if (!item2.isLock)
				{
					Paint.PaintObsidianSlot(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
				}
				SmallImage.drawSmallImage(g, item2.template.iconID, xstart + num5 * indexSize + indexSize / 2, ystart + num4 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (item2.isLock)
				{
					Paint.PaintObsidianLockBadge(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1);
				}
			}
			mFont.tahoma_7_white.drawString(g, "- " + mResources.UPGRADE_CONDITION[0], xstart, ystart + rows * indexSize + 10, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, "- " + mResources.UPGRADE_CONDITION[1], xstart, ystart + rows * indexSize + 22, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, "- " + mResources.UPGRADE_CONDITION[2], xstart, ystart + rows * indexSize + 34, mFont.LEFT);
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num6 = indexSelect / columns;
				int num7 = indexSelect - num6 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num7 * indexSize + 1, ystart + num6 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
			Out.println("loi paintCOnvert");
		}
	}

	public void paintItem(mGraphics g, Item item, int x, int y, int dUpgrade, int dR, bool skipBackground = false)
	{
		if (!item.isTypeMounts())
		{
			int num = item.upgrade + dUpgrade;
			if (num > 0)
			{
				if (!skipBackground)
				{
					paintItemBackground(g, item, x, y, dR);
				}
				if (num >= 4)
				{
					int inSz = System.Math.Max(2, indexSize - 2 - 2 * dR);
					g.fillRoundRectAlpha(x + 1 + dR, y + 1 + dR, inSz, inSz, 6, color[(num <= 16) ? num : 16], 0.24f);
				}
				if (num >= 1)
				{
					paintUpgradeEffect(x + indexSize / 2, y + indexSize / 2, num, g);
				}
			}
			else if (!skipBackground)
			{
				paintItemBackground(g, item, x, y, dR);
			}
		}
		if (item.isTypeMounts() && !skipBackground)
		{
			paintItemBackground(g, item, x, y, dR);
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			item.indexFrame = (item.indexFrame + 1) % 3;
		}
		if (item.isNewitem())
		{
			g.drawImage(GameCanvas.backitem, x + indexSize / 2, y + indexSize / 2, 3);
		}
		SmallImage.drawSmallImageNew(g, item.template.iconID, x + indexSize / 2, y + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
	}

	private void paintItemBackground(mGraphics g, Item item, int x, int y, int dR)
	{
		int inSz = System.Math.Max(2, indexSize - 2 - 2 * dR);
		bool unlocked = !item.isLock;
		int bg = unlocked ? Paint.OBSIDIAN_SLOT_UNLOCK : Paint.OBSIDIAN_SLOT_BG;
		g.fillRoundRectAlpha(x + 1 + dR, y + 1 + dR, inSz, inSz, 6, bg, 0.96f);
		Paint.PaintObsidianSlotPattern(g, x + 1 + dR, y + 1 + dR, inSz, inSz, unlocked);
	}

	public void paintSplit(mGraphics g, string[] titles)
	{
		try
		{
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 74;
			int num2 = ystart - indexSize - 3;
			rows = 4;
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, false, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num2, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSplit.isLock, 4);
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * columns + 2, indexSize * rows + 2, 6);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int k = 0; k < arrItemSplit.Length; k++)
			{
				Item item = arrItemSplit[k];
				if (item != null)
				{
					int num3 = k / columns;
					int num4 = k - num3 * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num4 * indexSize + indexSize / 2, ystart + num3 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1);
					}
				}
			}
			if (indexTitle == 1)
			{
				Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
			}
			else if (indexTitle == 2 && indexSelect >= 0)
			{
				int num5 = indexSelect / columns;
				int num6 = indexSelect - num5 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (effUpok != null)
			{
				SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, num + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx, num2 + indexSize / 2 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (GameCanvas.gameTick % 2 == 0)
				{
					indexEff++;
					if (indexEff >= effUpok.arrEfInfo.Length)
					{
						indexEff = 0;
						effUpok = null;
					}
				}
			}
			if (!isPaintTinhluyen || itemSplit == null)
			{
				return;
			}
			ItemOption itemOption = null;
			for (int l = 0; l < itemSplit.options.size(); l++)
			{
				itemOption = (ItemOption)itemSplit.options.elementAt(l);
				if (itemOption.optionTemplate.id == 85)
				{
					break;
				}
				itemOption = null;
			}
			if (itemOption != null)
			{
				int[] array = new int[9] { 60, 45, 34, 26, 20, 15, 11, 8, 6 };
				int[] array2 = new int[9] { 150000, 247500, 408375, 673819, 1111801, 2056832, 4010822, 7420021, 12243035 };
				byte[] array3 = new byte[9] { 3, 5, 9, 4, 7, 10, 5, 7, 9 };
				string tlStr = mResources.LEVEL_TINHLUYEN + ": " + NinjaUtil.numberToString(itemOption.param + 1 + string.Empty);
				mFont.tahoma_7_yellow.drawString(g, tlStr, xstart + 1, ystart + 114, mFont.LEFT);
				int pctX = System.Math.Max(xstart + 70, xstart + 1 + mFont.tahoma_7_yellow.getWidth(tlStr) + 6);
				mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT1 + array[itemOption.param] + "%)", pctX, ystart + 114, mFont.LEFT);
				string needStr = mResources.NEED + ": " + NinjaUtil.numberToString(array2[itemOption.param] + string.Empty) + " " + mResources.YEN + ", " + array3[itemOption.param] + " " + ((itemOption.param < 3) ? mResources.TUTINH[1] : ((itemOption.param >= 6) ? mResources.TUTINH[3] : mResources.TUTINH[2]));
				if (GameCanvas.isPortraitUI() && mFont.tahoma_7_yellow.getWidth(needStr) > popupW - 14)
				{
					mFont.tahoma_7_yellow.drawString2(g, needStr, xstart + 1, ystart + 125, mFont.LEFT, 5.8f);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, needStr, xstart + 1, ystart + 125, mFont.LEFT);
				}
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CAN_NOT_TINHLUYEN, xstart + 1, ystart + 120, mFont.LEFT);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintTrade(mGraphics g, string[] titles)
	{
		try
		{
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			bool portTrade = GameCanvas.isPortraitUI();
			xstart = popupX + 3;
			ystart = portTrade ? (popupY + 55) : (popupY + 45);
			rows = 4;
			int tradeNameY = portTrade ? (popupY + 30) : (ystart - (Main.isPC ? 14 : 26));
			string myTradeName = portTrade ? trimTeamText(mFont.tahoma_7_yellow, Char.getMyChar().cName, popupW / 2 - 8) : Char.getMyChar().cName;
			mFont.tahoma_7_yellow.drawString(g, myTradeName, xstart + 1, tradeNameY, mFont.LEFT);
			int num = xstart;
			int num2 = ((!Main.isPC) ? (ystart + rows * indexSize) : (ystart + rows * (indexSize + 3) + 8));
			for (int i = 0; i < 3; i++)
			{
				if (i == typeTrade)
				{
					mFont.tahoma_7_blue1.drawString(g, string.Empty + (i + 1), num + ((!Main.isPC) ? 5 : 2) + i * 20, num2, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_grey.drawString(g, string.Empty + (i + 1), num + ((!Main.isPC) ? 5 : 2) + i * 20, num2, mFont.LEFT);
				}
				if (i < 2)
				{
					SmallImage.drawSmallImage(g, 942, num + ((!Main.isPC) ? 17 : 14) + i * 20, num2 + 7, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			if (Main.isPC)
			{
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTrade) + " " + mResources.XU, xstart, ystart + rows * indexSize + 4, mFont.LEFT);
			}
			else
			{
				int coinY = portTrade ? (popupY + 42) : (ystart - 14);
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTrade) + " " + mResources.XU, xstart, coinY, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTradeOrder) + " " + mResources.XU, popupX + popupW - 2, coinY, mFont.RIGHT);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * 3 + 2, indexSize * 4 + 2, 6, typeTrade > 0);
			for (int j = 0; j < rows; j++)
			{
				for (int k = 0; k < 3; k++)
				{
					Paint.PaintObsidianSlot(g, xstart + k * indexSize + 1, ystart + j * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			if (arrItemTradeMe != null)
			{
				for (int l = 0; l < arrItemTradeMe.Length; l++)
				{
					Item item = arrItemTradeMe[l];
					if (item != null)
					{
						int num5 = l / 3;
						int num6 = l - num5 * 3;
						if (!item.isLock)
						{
							Paint.PaintObsidianSlot(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
						}
						if (GameCanvas.gameTick % 6 == 0)
						{
							item.indexFrame = (item.indexFrame + 1) % 3;
						}
						if (item.isNewitem())
						{
							g.drawImage(GameCanvas.backitem, xstart + num6 * indexSize + indexSize / 2, ystart + num5 * indexSize + indexSize / 2, 3);
						}
						SmallImage.drawSmallImageNew(g, item.template.iconID, xstart + num6 * indexSize + indexSize / 2, ystart + num5 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
						if (item.isLock)
						{
							Paint.PaintObsidianLockBadge(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1);
						}
						string tradeBadge1 = (item.template != null && item.template.id == 1460)
							? PhucLoi.ResolveItemSlotBadge(item)
							: ((item.quantity > 1) ? FormatSlotQuantity(item.quantity) : string.Empty);
						if (!string.IsNullOrEmpty(tradeBadge1))
						{
							mFont.number_yellow.drawString(g, tradeBadge1, xstart + num6 * indexSize + indexSize - 1, ystart + num5 * indexSize + indexSize - mFont.number_yellow.getHeight(), 1);
						}
					}
				}
			}
			if (indexTitle == 1 && indexSelect >= 0)
			{
				int num3 = indexSelect / 3;
				int num4 = indexSelect - num3 * 3;
				Paint.PaintObsidianSlotFocus(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			xstart = popupX + popupW - 2 - indexSize * 3;
			rows = 4;
			string oppTradeName = portTrade ? trimTeamText(mFont.tahoma_7_yellow, tradeName, popupW / 2 - 8) : tradeName;
			mFont.tahoma_7_yellow.drawString(g, oppTradeName, popupX + popupW - 2, tradeNameY, mFont.RIGHT);
			num = popupX + popupW - 3 - 60;
			int num7 = 7;
			for (int m = 0; m < 3; m++)
			{
				if (m == typeTradeOrder)
				{
					mFont.tahoma_7_blue1.drawString(g, string.Empty + (m + 1), num + 2 + m * 20 + num7, num2, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_grey.drawString(g, string.Empty + (m + 1), num + 2 + m * 20 + num7, num2, mFont.LEFT);
				}
				if (m < 2)
				{
					SmallImage.drawSmallImage(g, 942, num + 14 + m * 20 + num7, num2 + 7, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			if (Main.isPC)
			{
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTradeOrder) + " " + mResources.XU, popupX + popupW - 2, ystart + rows * indexSize + 4, mFont.RIGHT);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * 3 + 2, indexSize * 4 + 2, 6, typeTradeOrder > 0);
			for (int n = 0; n < rows; n++)
			{
				for (int num8 = 0; num8 < 3; num8++)
				{
					Paint.PaintObsidianSlot(g, xstart + num8 * indexSize + 1, ystart + n * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			if (arrItemTradeOrder != null)
			{
				for (int num11 = 0; num11 < arrItemTradeOrder.Length; num11++)
				{
					Item item2 = arrItemTradeOrder[num11];
					if (item2 != null)
					{
						int num12 = num11 / 3;
						int num13 = num11 - num12 * 3;
						if (!item2.isLock)
						{
							Paint.PaintObsidianSlot(g, xstart + num13 * indexSize + 1, ystart + num12 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
						}
						if (GameCanvas.gameTick % 6 == 0)
						{
							item2.indexFrame = (item2.indexFrame + 1) % 3;
						}
						if (item2.isNewitem())
						{
							g.drawImage(GameCanvas.backitem, xstart + num13 * indexSize + indexSize / 2, ystart + num12 * indexSize + indexSize / 2, 3);
						}
						SmallImage.drawSmallImageNew(g, item2.template.iconID, xstart + num13 * indexSize + indexSize / 2, ystart + num12 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item2.indexFrame);
						if (item2.isLock)
						{
							Paint.PaintObsidianLockBadge(g, xstart + num13 * indexSize + 1, ystart + num12 * indexSize + 1);
						}
						string tradeBadge2 = (item2.template != null && item2.template.id == 1460)
							? PhucLoi.ResolveItemSlotBadge(item2)
							: ((item2.quantity > 1) ? FormatSlotQuantity(item2.quantity) : string.Empty);
						if (!string.IsNullOrEmpty(tradeBadge2))
						{
							mFont.number_yellow.drawString(g, tradeBadge2, xstart + num13 * indexSize + indexSize - 1, ystart + num12 * indexSize + indexSize - mFont.number_yellow.getHeight(), 1);
						}
					}
				}
			}
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num9 = indexSelect / 3;
				int num10 = indexSelect - num9 * 3;
				Paint.PaintObsidianSlotFocus(g, xstart + num10 * indexSize + 1, ystart + num9 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			int num14 = (int)(mSystem.getCurrentTimeMillis() / 1000);
			if (timeTrade - num14 > 0 && typeTrade == 1 && typeTradeOrder == 1)
			{
				mFont.tahoma_7_white.drawString(g, mResources.WAIT + " " + (timeTrade - num14) + " " + mResources.SECOND, popupX + popupW / 2, popupY + popupH - 15, 2);
			}
			else if (typeTrade == 0)
			{
				mFont.tahoma_7_white.drawString(g, mResources.TRADEHELP, popupX + popupW / 2, popupY + popupH - 15, 2);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	

	 public static void LockZone(int milisSeconds = 2000)
    {
        isLockKhu = true;
        lock (objKhu)
        {
            Monitor.Wait(objKhu, milisSeconds);
        }
    }

	public void paintDetailHelpInfo(mGraphics g, mFont f, string str, int x, int y, int align, int inforW)
	{
		int num = ((!GameCanvas.isTouch || GameCanvas.w < 320) ? 10 : 20);
		string[] array = f.splitFontArray(str, inforW - num);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				f.drawString(g, array[i], x, y, 0);
				continue;
			}
			f.drawString(g, array[i], x, y + i * 12, 0);
			yhelp += 12;
		}
	}

	public void paintUpPearl(mGraphics g, string[] titles)
	{
		try
		{
			resetTranslate(g);
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 32;
			g.setColor(6425);
			rows = 4;
			if (isPaintUpPearl)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				bool flag = false;
				for (int i = 0; i < arrItemUpPeal.Length; i++)
				{
					if (arrItemUpPeal[i] != null)
					{
						if (arrItemUpPeal[i].isLock)
						{
							flag = true;
						}
						num += crystals[arrItemUpPeal[i].template.id];
						num2++;
					}
				}
				if (num > 0)
				{
					num3 = crystals.Length - 1;
					while (num3 >= 0 && num <= crystals[num3])
					{
						num3--;
					}
				}
				if (num3 >= crystals.Length - 1)
				{
					num3 = crystals.Length - 2;
				}
				if (isTypeXu)
				{
					if (num2 > 1)
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.CRYSTALOUT + " " + (num3 + 2) + " " + ((!flag) ? string.Empty : mResources.LOCK), xstart + 3, ystart + rows * indexSize + 9, mFont.LEFT);
						if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu)
						{
							mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
						}
						else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num * 100 / crystals[num3 + 1] + "%", xstart + 3, ystart + rows * indexSize + 33, mFont.LEFT);

					}
					else if (num2 == 0)
					{
						for (int j = 1; j <= 2; j++)
						{
							mFont.tahoma_7_white.drawString(g, mResources.HELPCRYSTAL[j], xstart + 3, ystart + rows * indexSize + 5 + (j - 1) * 12 - 4, mFont.LEFT);
						}
					}
				}
				else if (num2 > 1)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.CRYSTALOUT + " " + (num3 + 2) + " " + mResources.LOCK, xstart + 3, ystart + rows * indexSize + 9, mFont.LEFT);
					if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu + Char.getMyChar().yen)
					{
						mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
					}
					mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num * 100 / crystals[num3 + 1] + "%", xstart + 3, ystart + rows * indexSize + 33, mFont.LEFT);
				}
				else if (num2 == 0)
				{
					for (int l = 0; l < 3; l++)
					{
						mFont.tahoma_7_white.drawString(g, mResources.HELPCRYSTAL[l], xstart + 3, ystart + rows * indexSize + 5 + l * 12, mFont.LEFT);
					}
				}
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.LUYEN_THACH[0], xstart + 3, ystart + rows * indexSize + 9, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, mResources.LUYEN_THACH[1], xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, mResources.LUYEN_THACH[2], xstart + 3, ystart + rows * indexSize + 33, mFont.LEFT);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int m = 0; m < rows; m++)
			{
				for (int n = 0; n < columns; n++)
				{
					Paint.PaintObsidianSlot(g, xstart + n * indexSize + 1, ystart + m * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int num4 = 0; num4 < arrItemUpPeal.Length; num4++)
			{
				Item item = arrItemUpPeal[num4];
				if (item != null)
				{
					int num5 = num4 / columns;
					int num6 = num4 - num5 * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num6 * indexSize + indexSize / 2, ystart + num5 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1);
					}
				}
			}
			if (indexTitle > 0 && indexSelect >= 0)
			{
				int num7 = indexSelect / columns;
				int num8 = indexSelect - num7 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num8 * indexSize + 1, ystart + num7 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (effUpok == null)
			{
				return;
			}
			SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, xstart + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx + 1, ystart + indexSize / 2 + 9 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (GameCanvas.gameTick % 2 == 0)
			{
				indexEff++;
				if (indexEff >= effUpok.arrEfInfo.Length)
				{
					indexEff = 0;
					effUpok = null;
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void upPearl()
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			if (arrItemUpPeal[i] != null)
			{
				num++;
				num2 += crystals[arrItemUpPeal[i].template.id];
				if (arrItemUpPeal[i].template.id == 11)
				{
					GameCanvas.msgdlg.setInfo(mResources.UP_MAX, null, new Command(mResources.CLOSE, 1), null);
					GameCanvas.msgdlg.show();
					return;
				}
			}
			if (arrItemUpPeal[i] != null && arrItemUpPeal[i].isLock)
			{
				flag = true;
			}
			if (arrItemUpPeal[i] != null && !arrItemUpPeal[i].isLock)
			{
				flag2 = true;
			}
		}
		if (num <= 1)
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_ENOUGH_UPPEARL, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
			return;
		}
		int num3 = 0;
		num3 = crystals.Length - 1;
		while (num3 >= 0 && num2 <= crystals[num3])
		{
			num3--;
		}
		if (num3 >= crystals.Length - 1)
		{
			num3 = crystals.Length - 2;
		}
		if (isTypeXu)
		{
			if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu)
			{
				GameCanvas.msgdlg.setInfo(mResources.NOT_ENOUGH_COIN_UPPEARL, null, new Command(mResources.CLOSE, 1), null);
				GameCanvas.msgdlg.show();
			}
			else if (flag)
			{
				GameCanvas.startYesNoDlg(mResources.CONFIRMUPPEARL, 88813, arrItemUpPeal, 8882, null);
			}
			else
			{
				Service.gI().crystalCollect(arrItemUpPeal);
			}
		}
		else if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu + Char.getMyChar().yen)
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_ENOUGH_COIN_UPPEARL, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
		}
		else if (flag2)
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMUPPEARL, 88814, arrItemUpPeal, 8882, null);
		}
		else
		{
			Service.gI().crystalCollectLock(arrItemUpPeal);
		}
	}

	public void doLuyenThach()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			Item item = arrItemUpPeal[i];
			if (item != null)
			{
				if (item.template.id == 455)
				{
					num++;
				}
				else if (item.template.id == 456)
				{
					num2++;
				}
				else if (item.template.type == 26)
				{
					num3++;
					num4 = item.template.id;
				}
			}
		}
		if (num3 > 1)
		{
			GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH3);
		}
		else if (num > 9 || num2 > 9 || (num4 >= 10 && (num > 3 || num2 > 3)))
		{
			GameCanvas.startOKDlg(mResources.MAX_LUYENTHACH1);
		}
		else if (num + num2 < 3)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_LUYENTHACH1);
		}
		else if ((num4 == 10 && num2 == 3) || (num4 == 11 && num == 3))
		{
			GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH4);
		}
		else
		{
			Service.gI().luyenthach(arrItemUpPeal);
		}
	}

	public sbyte getTaskMapId()
	{
		if (Char.getMyChar().ctaskId >= tasks.Length)
		{
			return -3;
		}
		sbyte b = 0;
		b = ((Char.getMyChar().taskMaint != null) ? mapTasks[Char.getMyChar().ctaskId][Char.getMyChar().taskMaint.index + 1] : mapTasks[Char.getMyChar().ctaskId][0]);
		if (b == -1)
		{
			if (Char.getMyChar().nClass.classId == 0 && Char.getMyChar().ctaskId == 9)
			{
				b = -2;
			}
			else if (Char.getMyChar().nClass.classId == 0 || Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
			{
				b = 1;
			}
			else if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
			{
				b = 72;
			}
			else if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
			{
				b = 27;
			}
		}
		return b;
	}

	public sbyte getTaskNpcId()
	{
		try
		{
			if (Char.getMyChar().ctaskId >= tasks.Length)
			{
				return -3;
			}
			sbyte b = 0;
			b = ((Char.getMyChar().taskMaint != null) ? tasks[Char.getMyChar().ctaskId][Char.getMyChar().taskMaint.index + 1] : tasks[Char.getMyChar().ctaskId][0]);
			if (b == -1)
			{
				if (Char.getMyChar().nClass.classId == 0 && Char.getMyChar().ctaskId == 9)
				{
					b = -2;
				}
				else if (Char.getMyChar().nClass.classId == 0 || Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
				{
					b = 9;
				}
				else if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
				{
					b = 10;
				}
				else if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
				{
					b = 11;
				}
			}
			return b;
		}
		catch (Exception)
		{
			return -1;
		}
	}

	public void upGrade()
	{
		int num = 0;
		for (int i = 0; i < arrItemUpGrade.Length; i++)
		{
			if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 26)
			{
				num += crystals[arrItemUpGrade[i].template.id];
			}
		}
		bool flag = false;
		bool flag2 = false;
		int num2 = 0;
		if (itemUpGrade.isTypeClothe())
		{
			if (coinUpClothes[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upClothe[itemUpGrade.upgrade];
		}
		else if (itemUpGrade.isTypeAdorn())
		{
			if (coinUpAdorns[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upAdorn[itemUpGrade.upgrade];
		}
		else if (itemUpGrade.isTypeWeapon())
		{
			if (coinUpWeapons[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upWeapon[itemUpGrade.upgrade];
		}
		if (isPaintUpGradeGold && goldUps[itemUpGrade.upgrade] > Char.getMyChar().luong)
		{
			flag2 = true;
		}
		if (flag)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_COIN_UPGRADE, 15, mFont.tahoma_7_red);
		}
		else if (flag2)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_GOLD_UPGRADE, 15, mFont.tahoma_7_red);
		}
		else if (num2 > 250)
		{
			GameCanvas.startYesNoDlg(mResources.PERCENT_BIG, 88815, null, 8882, null);
		}
		else
		{
			doUpgrade();
		}
	}

	public void doUpgrade()
	{
		if (!itemUpGrade.isLock)
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMUPGRADE, new Command(mResources.YES, 11063), new Command(mResources.NO, 1));
		}
		else
		{
			Service.gI().upgradeItem(itemUpGrade, arrItemUpGrade, isPaintUpGradeGold);
		}
	}

	public void split()
	{
		if (isPaintLuyenNgoc)
		{
			Service.gI().ngockham(1, null, itemSplit, arrItemSplit);
			return;
		}
		if (isPaintTinhluyen)
		{
			Service.gI().tinhluyen(itemSplit, arrItemSplit);
			return;
		}
		if (isPaintDichChuyen)
		{
			Service.gI().dichchuyen(itemSplit, arrItemSplit);
			return;
		}
		if (itemSplit.upgrade == 0)
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_UPGRADE, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
			return;
		}
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < Char.getMyChar().arrItemBag.Length; i++)
		{
			if (Char.getMyChar().arrItemBag[i] == null)
			{
				num++;
			}
		}
		for (int j = 0; j < arrItemSplit.Length; j++)
		{
			if (arrItemSplit[j] != null)
			{
				num2++;
			}
		}
		if (num2 > num)
		{
			GameCanvas.msgdlg.setInfo(mResources.BAG_FULL, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMSPLIT, new Command(mResources.YES, 11087, itemSplit), new Command(mResources.NO, 1));
		}
	}

	public void updateItemInfo(int typeUI, Item item, Command left, Command right)
	{
		updateItemInfo(typeUI, item);
		if (left != null)
		{
			base.left = new Command(left.caption, 11040);
		}
		if (right != null)
		{
			base.right = new Command(right.caption, 11041);
		}
	}

	public void updateItemInfo(int typeUI, Item item)
	{
		if (item == null)
		{
			return;
		}
		itemFocus = item;
		inforW = 120;
		inforH = 120 - ((!Main.isMayTinh) ? indexSize : 0);
		if (GameCanvas.isTouch && !GameCanvas.isTouchControlSmallScreen)
		{
			inforH += 18;
		}
		isPaintItemInfo = true;
		scrInfo.clear();
		indexRow = 0;
		if (item.expires == 0)
		{
			if (isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintThaoNgoc || isPaintGotNgoc)
			{
				Service.gI().requestItemInfo(item.typeUI, item.indexUI);
			}
			if (isPaintAuctionBuy)
			{
				Service.gI().requestItemAuction(item.itemId);
			}
			else if (currentCharViewInfo.charID == Char.getMyChar().charID)
			{
				Service.gI().requestItemInfo(typeUI, item.indexUI);
			}
			else
			{
				Service.gI().requestItemPlayer(currentCharViewInfo.charID, item.indexUI);
			}
		}
		if (typeUI == 5)
		{
			Char.getMyChar().updateKickOption();
		}
		if (!hasLiveItemInfoPane() && (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.isTouchControlSmallScreen) || (isPaintInfoMe && indexMenu > 0 && indexMenu < 4)))
		{
			center = cmdItemInfoClose;
			right = null;
			left = null;
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	public void setFeaturePanelItemInfo(Item item, int x, int y, int w, int h)
	{
		if (itemFocus != item)
		{
			scrInfo.clear();
			indexRow = 0;
		}
		itemFocus = item;
		isPaintItemInfo = item != null;
		featurePanelInfoItem = item != null;
		featureInfoX = x;
		featureInfoY = y;
		featureInfoW = w;
		featureInfoH = h;
	}

	public bool updateFeaturePanelItemInfoKey()
	{
		if (!featurePanelInfoItem || !isPaintItemInfo)
		{
			return false;
		}
		ScrollResult scrollResult = scrInfo.updateKey();
		if (scrollResult.isDowning || scrollResult.isFinish)
		{
			if (indexRow != scrollResult.selected)
			{
				indexRow = scrollResult.selected;
			}
			return true;
		}
		return false;
	}

	public void paintItemInfo(mGraphics g)
	{
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		if (isPaintInfoHelpNotIphone)
		{
			return;
		}
		if (GameCanvas.isTouchControlLargeScreen && !isSmallUI() && (isOpenUI() || isPaintPopup() || isPaintUI()))
		{
			setInfoFrameForLargeScreen();
			paintInforFrame(g);
			resetTranslate(g);
			paintMultiLine(g, mFont.tahoma_7_white, mResources.CHOOSE_ITEM, inforX + inforW / 2, inforY + inforH / 2 - 20, 2);
		}
		else if (isPortraitDockedInfo())
		{
			setInfoFrameForPortrait();
			if (!isPaintItemInfo || itemFocus == null || itemFocus.template == null)
			{
				paintInforFrame(g);
				resetTranslate(g);
				mFont.tahoma_7_grey.drawStringVCenter(g, mResources.CHOOSE_ITEM, inforX + inforW / 2, inforY, inforH, mFont.CENTER);
			}
		}
		if (!isPaintItemInfo || itemFocus == null || itemFocus.template == null)
		{
			return;
		}
		Item item = itemFocus;
		if (isViewNext && !isPaintClan && !itemFocus.isUpMax() && indexMenu == 0)
		{
			item = itemFocus.viewNext(itemFocus.upgrade + 1);
		}
		if (isPaintConvert && indexMenu == 0 && indexTitle == 1 && item.isTypeBody() && item.upgrade == 0 && arrItemConvert[0] != null && arrItemConvert[0].template.type == arrItemConvert[1].template.type && arrItemConvert[1].template.level >= arrItemConvert[0].template.level)
		{
			item = itemFocus.viewNext(arrItemConvert[0].upgrade);
		}
		bool isChatItemInfo = isPaintTinNhan && !isMailItemInfo;
		bool portraitDocked = isPortraitDockedInfo();
		resetTranslate(g);
		int num;
		if (!hasLiveItemInfoPane() && item.expires != 0 && item.options != null && item.options.size() > 0)
		{
			for (int i = 0; i < item.options.size(); i++)
			{
				ItemOption itemOption = (ItemOption)item.options.elementAt(i);
				num = itemOption.getOptionString().Length * 5;
				if (num > inforW)
				{
					inforW = num;
				}
			}
		}
		num = mFont.tahoma_7b_white.getWidth(item.template.name + ((item.upgrade <= 0) ? string.Empty : (" +" + item.upgrade))) + 20;
		if (num > inforW && !hasLiveItemInfoPane())
		{
			inforW = num;
		}
		if (GameCanvas.isPortraitUI() && !portraitDocked && !isChatItemInfo && !(isPaintClan && indexMenu == 0))
		{
			int visW = GameCanvas.getVisibleWidth();
			int maxH = System.Math.Max(110, GameCanvas.getCmdBarY() - 16);
			inforW = System.Math.Min(visW - 12, System.Math.Max(inforW, 210));
			inforH = System.Math.Min(maxH, System.Math.Max(inforH, 165));
		}
		if (inforW > GameCanvas.w - 4)
		{
			inforW = GameCanvas.w - 4;
		}
		if (inforH > GameCanvas.h - 4)
		{
			inforH = GameCanvas.h - 4;
		}
		if (isPaintClan && indexMenu == 0)
		{
			inforW = 160;
			inforH = 110;
			if (inforW > GameCanvas.w - 4)
			{
				inforW = GameCanvas.w - 4;
			}
			if (inforH > GameCanvas.h - 4)
			{
				inforH = GameCanvas.h - 4;
			}
		}
		if (isChatItemInfo)
		{
			inforW = 220;
			inforH = 185;
		}
		// Default: center tooltip cleanly above command bar.
		inforX = gW / 2 - inforW / 2;
		inforY = GameCanvas.isPortraitUI()
			? System.Math.Max(6, (GameCanvas.getCmdBarY() - inforH) / 2)
			: (gH / 2 - inforH / 2);

		if (isDauGia)
		{
			int ix2 = dauGiaItemRectX;
			int iy2 = dauGiaItemRectY;
			int iw2 = dauGiaItemRectW;
			int ih2 = dauGiaItemRectH;
			if (iw2 <= 0) iw2 = indexSize;
			if (ih2 <= 0) ih2 = indexSize;
			if (ix2 > 0 || iy2 > 0)
			{
				int itemRight2 = ix2 + iw2;
				int itemBottom2 = iy2 + ih2;
				int itemTop2 = iy2;
				int tx2 = itemRight2;
				int ty2 = itemBottom2;
				if (ty2 + inforH > GameCanvas.h - 2)
				{
					tx2 = itemRight2;
					ty2 = itemTop2 - inforH;
				}
				if (tx2 + inforW > GameCanvas.w - 2)
				{
					tx2 = ix2 - inforW;
				}
				if (tx2 < 2) tx2 = 2;
				if (ty2 < 2) ty2 = 2;
				if (ty2 + inforH > GameCanvas.h - 2) ty2 = GameCanvas.h - inforH - 2;
				inforX = tx2;
				inforY = ty2;
			}
		}
		else if (isPaintPhucLoi || isPaintHoatDong)
		{
			int ix3 = phucLoiItemRectX;
			int iy3 = phucLoiItemRectY;
			int iw3 = phucLoiItemRectW;
			int ih3 = phucLoiItemRectH;
			if (iw3 <= 0) iw3 = indexSize;
			if (ih3 <= 0) ih3 = indexSize;
			if (ix3 > 0 || iy3 > 0)
			{
				int itemRight3 = ix3 + iw3;
				int itemBottom3 = iy3 + ih3;
				int itemTop3 = iy3;
				int tx3 = itemRight3;
				int ty3 = itemBottom3;
				if (ty3 + inforH > GameCanvas.h - 2)
				{
					tx3 = itemRight3;
					ty3 = itemTop3 - inforH;
				}
				if (tx3 + inforW > GameCanvas.w - 2)
				{
					tx3 = ix3 - inforW;
				}
				if (tx3 < 2) tx3 = 2;
				if (ty3 < 2) ty3 = 2;
				if (ty3 + inforH > GameCanvas.h - 2) ty3 = GameCanvas.h - inforH - 2;
				inforX = tx3;
				inforY = ty3;
			}
		}
		else if (isMailItemInfo)
		{
			int ix = mailItemRectX;
			int iy = mailItemRectY;
			int iw = mailItemRectW;
			int ih = mailItemRectH;
			if (iw <= 0) iw = indexSize;
			if (ih <= 0) ih = indexSize;
			if (ix > 0 || iy > 0)
			{
				int tx = ix + iw;
				int ty = iy - inforH;

				if (tx + inforW > GameCanvas.w - 2) tx = GameCanvas.w - 2 - inforW;
				if (ty < 2) ty = 2;
				if (tx < 2) tx = 2;
				if (ty + inforH > GameCanvas.h - 2) ty = GameCanvas.h - 2 - inforH;
				inforX = tx;
				inforY = ty;
			}
		}
		else if (isChatItemInfo)
		{
			inforX = gW / 2 - inforW / 2;
			inforY = gH / 2 - inforH / 2;
		}
		else if (portraitDocked)
		{
			setInfoFrameForPortrait();
		}
		else
		{
			setInfoFrameForLargeScreen();
		}

		if (inforX < 2)
		{
			inforX = 2;
		}
		if (inforY < 2)
		{
			inforY = 2;
		}
		if (featurePanelInfoItem)
		{
			inforX = featureInfoX;
			inforY = featureInfoY;
			inforW = featureInfoW;
			inforH = featureInfoH;
		}
		paintInforFrame(g);
		if (isPaintClan && indexMenu == 0 && item.template.id == 0)
		{
			int num2 = indexSelect;
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= mResources.CLAN_ITEM.Length)
			{
				num2 = mResources.CLAN_ITEM.Length - 1;
			}
			bool flag4 = Char.clan != null && num2 <= Char.clan.itemLevel - 1;
			string[] array = flag4 ? mResources.CLAN_ITEM2[num2] : mResources.CLAN_ITEM[num2];
			mFont mFont3 = flag4 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
			yPaint = inforY - 9;
			indexRowMax = array.Length;
			scrInfo.setClip(g, inforX, inforY + 2, inforW, inforH - 2);
			for (int j = 0; j < array.Length; j++)
			{
				mFont3.drawString(g, array[j], inforX + 8, yPaint += 12, mFont.LEFT);
			}
			scrInfo.setStyle(indexRowMax, 12, inforX, inforY + 2, inforW, inforH - 4, true, 1);
			return;
		}
		scrInfo.setClip(g, inforX, inforY + 2, inforW, inforH - 2);

		indexRowMax = 3;
		yPaint = inforY + 3;
		mFont mFont2 = mFont.tahoma_7b_white;
		if (item.isTypeMounts())
		{
			if (item.sys >= 1 && item.sys < 4)
			{
				mFont2 = mFont.tahoma_7b_blue;
			}
			else if (item.sys >= 4 && item.sys < 8)
			{
				mFont2 = mFont.tahoma_7b_green;
			}
			else if (item.sys >= 8 && item.sys < 12)
			{
				mFont2 = mFont.tahoma_7b_yellow;
			}
			else if (item.sys >= 12 && item.sys < 15)
			{
				mFont2 = mFont.tahoma_7b_purple;
			}
			else if (item.sys >= 15)
			{
				mFont2 = mFont.tahoma_7b_red;
			}
		}
		if (item.upgrade >= 1 && item.upgrade < 4)
		{
			mFont2 = mFont.tahoma_7b_blue;
		}
		else if (item.upgrade >= 4 && item.upgrade < 8)
		{
			mFont2 = mFont.tahoma_7b_green;
		}
		else if (item.upgrade >= 8 && item.upgrade < 12)
		{
			mFont2 = mFont.tahoma_7b_yellow;
		}
		else if (item.upgrade >= 12 && item.upgrade < 15)
		{
			mFont2 = mFont.tahoma_7b_purple;
		}
		else if (item.upgrade >= 15)
		{
			mFont2 = mFont.tahoma_7b_red;
		}
		if (item.img != null)
		{
			g.drawRegion(item.img, 0, 0, mGraphics.getImageWidth(item.img), mGraphics.getImageHeight(item.img), 0, inforX + inforW / 2, yPaint + inforH - 10, mGraphics.BOTTOM | mGraphics.HCENTER);
		}
		isChop = (GameCanvas.gameTick / 5 % 2 == 0);
		string nameToPaint = (item.isTypeMounts()) ? (item.template.name + " + " + (item.sys + 1)) : (item.template.name + ((item.upgrade <= 0) ? string.Empty : (" +" + item.upgrade)));
		mFont fontToPaint = mFont2;
		if (item.upgrade >= 15 && !isChop && !item.isTypeMounts())
		{
			fontToPaint = mFont.tahoma_7b_white;
		}
		paintMultiLine(g, fontToPaint, nameToPaint, inforX + 8, yPaint, mFont.LEFT);
		if (item.isTypeBody())
		{
			yPaint += 12;
			indexRowMax++;
			int num2 = item.upgrade / 2 + 1;
			if (item.upgrade == 0)
			{
				for (int k = 0; k < num2; k++)
				{
					SmallImage.drawSmallImage(g, 633, inforX + 12 + k * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 1 && item.upgrade < 4)
			{
				for (int l = 0; l < num2; l++)
				{
					SmallImage.drawSmallImage(g, 625, inforX + 12 + l * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
				if (item.upgrade == 3)
				{
					SmallImage.drawSmallImage(g, 635, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 4 && item.upgrade < 8)
			{
				for (int m = 0; m < num2; m++)
				{
					SmallImage.drawSmallImage(g, 626, inforX + 12 + m * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
				if (item.upgrade % 2 != 0)
				{
					SmallImage.drawSmallImage(g, 636, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 8 && item.upgrade < 12)
			{
				for (int n = 0; n < num2; n++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 627, inforX + 12 + n * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 628, inforX + 12 + n * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 637, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 638, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			else if (item.upgrade >= 12 && item.upgrade < 15)
			{
				for (int num3 = 0; num3 < num2; num3++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 629, inforX + 12 + num3 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 630, inforX + 12 + num3 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 639, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 640, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			else
			{
				for (int num4 = 0; num4 < num2; num4++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 631, inforX + 12 + num4 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 632, inforX + 12 + num4 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 641, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 642, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
		}
		else if (item.isTypeMounts())
		{
			yPaint += 12;
			int num5 = item.sys + 1;
			for (int num6 = 0; num6 < num5; num6++)
			{
				SmallImage.drawSmallImage(g, 633, inforX + 12 + num6 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
			}
		}
		mFont.tahoma_7_white.drawString(g, item.getLockString(), inforX + 8, yPaint += 12, mFont.LEFT);
		if (item.isTypeBody())
		{
			string upgradeString = item.getUpgradeString();
			if (upgradeString != null)
			{
				paintMultiLine(g, mFont.tahoma_7_white, upgradeString, inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (item.template.gender == 0 || item.template.gender == 1)
		{
			if (item.template.gender == Char.getMyChar().cgender)
			{
				mFont.tahoma_7_white.drawString(g, mResources.GENDER[item.template.gender], inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.GENDER[item.template.gender], inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (Char.getMyChar().clevel != -1)
		{
			if (Char.getMyChar().clevel >= item.template.level)
			{
				paintMultiLine(g, mFont.tahoma_7_white, mResources.LEVELNEED + " " + item.template.level, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				paintMultiLine(g, mFont.tahoma_7_red, mResources.LEVELNEED + " " + item.template.level, inforX + 8, yPaint += 12, mFont.LEFT);
			}
		}
		if ((item.template.id >= 40 && item.template.id <= 48) || item.template.id == 311 || item.template.id == 375 || item.template.id == 397 || item.template.id == 552 || item.template.id == 558)
		{
			int num7 = 1;
			if (Char.getMyChar().nClass.classId == num7)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num7].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num7].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 49 && item.template.id <= 57) || item.template.id == 312 || item.template.id == 376 || item.template.id == 398 || item.template.id == 553 || item.template.id == 559)
		{
			int num8 = 2;
			if (Char.getMyChar().nClass.classId == num8)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num8].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num8].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 58 && item.template.id <= 66) || item.template.id == 313 || item.template.id == 377 || item.template.id == 399 || item.template.id == 554 || item.template.id == 560)
		{
			int num9 = 3;
			if (Char.getMyChar().nClass.classId == num9)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num9].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num9].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 67 && item.template.id <= 75) || item.template.id == 314 || item.template.id == 378 || item.template.id == 400 || item.template.id == 555 || item.template.id == 561)
		{
			int num10 = 4;
			if (Char.getMyChar().nClass.classId == num10)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num10].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num10].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 76 && item.template.id <= 84) || item.template.id == 315 || item.template.id == 379 || item.template.id == 401 || item.template.id == 556 || item.template.id == 562)
		{
			int num11 = 5;
			if (Char.getMyChar().nClass.classId == num11)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num11].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num11].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 85 && item.template.id <= 93) || item.template.id == 316 || item.template.id == 380 || item.template.id == 402 || item.template.id == 557 || item.template.id == 563)
		{
			int num12 = 6;
			if (Char.getMyChar().nClass.classId == num12)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num12].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num12].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (!item.isTypeMounts())
		{
			if (item.template.id == 420)
			{
				if (Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[1], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[1], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.template.id == 421)
			{
				if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[2], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[2], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.template.id == 422)
			{
				if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[3], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[3], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
		}
		if (item.quantity > 1)
		{
			string qtyText = "Số lượng: " + NinjaUtil.numberToString(string.Empty + item.quantity);
			num = mFont.tahoma_7_yellow.getWidth(qtyText) + 12;
			if (num > inforW && !hasLiveItemInfoPane())
			{
				inforW = num;
			}
			mFont.tahoma_7_yellow.drawString(g, qtyText, inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.expires > 0)
		{
			if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop() || item.isTypeUIClan() || isDauGia || isPaintPhucLoi || isPaintHoatDong)
			{
				num = mFont.tahoma_7.getWidth(mResources.EXPIRES + ": " + item.getExpiresShopString()) + 10;
				if (num > inforW && !hasLiveItemInfoPane())
				{
					inforW = num;
				}
				paintMultiLine(g, mFont.tahoma_7_yellow, mResources.EXPIRES + ": " + item.getExpiresShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				num = mFont.tahoma_7.getWidth(mResources.EXPIRES + ": " + item.getExpiresString()) + 10;
				if (num > inforW && !hasLiveItemInfoPane())
				{
					inforW = num;
				}
				paintMultiLine(g, mFont.tahoma_7_yellow, mResources.EXPIRES + ": " + item.getExpiresString(), inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (!item.template.description.Equals(string.Empty))
		{
			paintMultiLine(g, mFont.tahoma_7_white, item.template.description, inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.isTypeUIMe() || item.typeUI == 37 )
		{
			mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_LOCK_SALE, NinjaUtil.numberToString(string.Empty + item.saleCoinLock)), inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		else if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop())
		{
			if (item.buyCoin > 0)
			{
				if (item.isTypeUIClanShop())
				{
					num = mFont.tahoma_7.getWidth(mResources.replace(mResources.COIN_BUY_CLAN, NinjaUtil.numberToString(string.Empty + item.buyCoin))) + 10;
					if (num > inforW && !hasLiveItemInfoPane())
					{
						inforW = num;
					}
					mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_BUY_CLAN, NinjaUtil.numberToString(string.Empty + item.buyCoin)), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_BUY, NinjaUtil.numberToString(string.Empty + item.buyCoin)), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.buyCoinLock > 0)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_LOCK_BUY, NinjaUtil.numberToString(string.Empty + item.buyCoinLock)), inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
			else if (item.buyGold > 0)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLD_BUY, NinjaUtil.numberToString(string.Empty + item.buyGold)), inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (item.isTypeBody() && item.sys != 0)
		{
			mFont.tahoma_7_blue1.drawString(g, mResources.SYSITEM[item.sys], inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.expires != 0 && item.options != null && item.options.size() > 0)
		{
			bool flag = false;
			bool flag2 = false;
			for (int num13 = 0; num13 < item.options.size(); num13++)
			{
				ItemOption itemOption2 = (ItemOption)item.options.elementAt(num13);
				if (!flag && itemOption2.optionTemplate.type == 2)
				{
					flag = true;
					string text = mResources.LINE[0] + ": ";
					if (item.template.type == 1)
					{
						string text2 = text;
						text = text2 + mResources.BODY[item.template.type] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 0)
					{
						string text2 = text;
						text = text2 + mResources.BODY[6] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[5] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 6)
					{
						string text2 = text;
						text = text2 + mResources.BODY[0] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[5] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 5)
					{
						string text2 = text;
						text = text2 + mResources.BODY[0] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[6] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 2)
					{
						string text2 = text;
						text = text2 + mResources.BODY[8] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[7] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 8)
					{
						string text2 = text;
						text = text2 + mResources.BODY[2] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[7] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 7)
					{
						string text2 = text;
						text = text2 + mResources.BODY[2] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[8] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 4)
					{
						string text2 = text;
						text = text2 + mResources.BODY[3] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[9] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 3)
					{
						string text2 = text;
						text = text2 + mResources.BODY[4] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[9] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 9)
					{
						string text2 = text;
						text = text2 + mResources.BODY[4] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[3] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					num = mFont.tahoma_7_white.getWidth(text) + 15;
					if (num > inforW && !hasLiveItemInfoPane())
					{
						inforW = num;
					}
					paintMultiLine(g, mFont.tahoma_7_white, text, inforX + 8, yPaint += 12, mFont.LEFT);
					indexRowMax++;
				}
				if (!flag2 && itemOption2.optionTemplate.type > 2 && itemOption2.optionTemplate.type < 8)
				{
					flag2 = true;
					mFont.tahoma_7_white.drawString(g, mResources.LINE[1], inforX + 8, yPaint += 12, mFont.LEFT);
					indexRowMax++;
				}
				if (itemOption2.optionTemplate.id == 65)
				{
					paintMultiLine(g, mFont.tahoma_7_blue, (item.template.id != 485) ? itemOption2.getOptionString() : NinjaUtil.replace(itemOption2.getOptionString(), mResources.EXP, mResources.MACHINE), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.id == 66)
				{
					paintMultiLine(g, mFont.tahoma_7_blue1, (item.template.id != 485) ? itemOption2.getOptionString() : NinjaUtil.replace(itemOption2.getOptionString(), mResources.VITALITY, mResources.POWER), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 0)
				{
					paintMultiLine(g, mFont.tahoma_7_blue1, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 1)
				{
					paintMultiLine(g, mFont.tahoma_7_green, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 8)
				{
					if (itemOption2.optionTemplate.id == 85)
					{
						paintMultiLine(g, mFont.tahoma_7_yellow, (!item.isTypeUIShopView()) ? itemOption2.getOptionShopString1() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
					}
					else
					{
						paintMultiLine(g, mFont.tahoma_7b_blue, (!item.isTypeUIShopView()) ? itemOption2.getOptionShopString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
					}
				}
				else if ((itemOption2.optionTemplate.type == 2 && item.typeUI == 5 && itemOption2.active == 1) || (itemOption2.optionTemplate.type == 3 && item.upgrade >= 4) || (itemOption2.optionTemplate.type == 4 && item.upgrade >= 8) || (itemOption2.optionTemplate.type == 5 && item.upgrade >= 12) || (itemOption2.optionTemplate.type == 6 && item.upgrade >= 14) || (itemOption2.optionTemplate.type == 7 && item.upgrade >= 16))
				{
					paintMultiLine(g, mFont.tahoma_7_green, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.id >= 106 && itemOption2.optionTemplate.id <= 112)
				{
					paintMultiLine(g, mFont.tahoma_7_blue, itemOption2.optionTemplate.name + " [" + itemOption2.param + "]", inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					paintMultiLine(g, mFont.tahoma_7_grey, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
		}
		if (isPaintLuckySpin)
		{
			if (item.template.id == 12)
			{
				mFont.tahoma_7_red.drawString(g, NinjaUtil.numberToString(yenValue[indexSelect]) + " " + mResources.YEN, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			if (item.template.type >= 0 && item.template.type <= 9)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.MAX_OPTIONS, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (indexRow >= 0 && (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.w < 320)))
		{
			SmallImage.drawSmallImage(g, 942, inforX + 1, inforY + 5 + indexRow * 12, 0, StaticObj.TOP_LEFT);
		}
		scrInfo.setStyle(indexRowMax, 12, inforX, inforY + 2, inforW, inforH - 4, true, 1);
	}

	private void paintInforFrame(mGraphics g)
	{
		int num = 0;
		if ((indexMenu == 4 && !isPaintAuctionBuy) || indexMenu == 5 || indexMenu == 6)
		{
			num = 0;
		}
		if (isPaintSplit && indexMenu == 0)
		{
			num = -2;
		}
		resetTranslate(g);
		Paint.paintSubFrame(g, inforX - 1, inforY - 1, inforW + 2, inforH + 2 - num, 6);
	}

	private void actdoUpPoint()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 110841));
		myVector.addElement(new Command(mResources.UPPOINTS, 110842));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTrangBiSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVETOBAG, 110821));
		if (!GameCanvas.isTouch)
		{
			if (indextabTrangbi == 0)
			{
				myVector.addElement(new Command(mResources.tbi2, 2003));
			}
			else
			{
				myVector.addElement(new Command(mResources.tbi1, 2003));
			}
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private SkillTemplate resolveSelectedSkillTemplate(object p)
	{
		if (p is SkillTemplate tpl)
		{
			return tpl;
		}
		Char myChar = Char.getMyChar();
		if (myChar != null && myChar.nClass != null && myChar.nClass.skillTemplates != null
			&& indexSelect >= 0 && indexSelect < myChar.nClass.skillTemplates.Length)
		{
			return myChar.nClass.skillTemplates[indexSelect];
		}
		return null;
	}

	private void actdoGan(SkillTemplate skillTemplate = null)
	{
		SkillTemplate tpl = skillTemplate ?? resolveSelectedSkillTemplate(null);
		if (tpl == null)
		{
			return;
		}
		Skill sk = Char.getMyChar().getSkill(tpl);
		if (sk == null)
		{
			InfoMe.addInfo("Kỹ năng chưa được học.", 20, mFont.tahoma_7_yellow);
			return;
		}
		if (sk.template != null && sk.template.maxPoint > 0 && sk.point <= 0)
		{
			InfoMe.addInfo("Cần cộng ít nhất 1 điểm kỹ năng trước khi gán.", 20, mFont.tahoma_7_yellow);
			return;
		}
		if (Main.isPC)
		{
			doSetOnScreenSkill(tpl);
			return;
		}
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ASSIGN_KEY[0], 110811, tpl));
		myVector.addElement(new Command(mResources.ASSIGN_KEY[1], 110812, tpl));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSaleItem()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SALE, 110721));
		myVector.addElement(new Command(mResources.SALES, 110722));
		myVector.addElement(new Command(mResources.SALEALL, 110723));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actRefresh_TeamLeader(Party pt)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.OUT_TEAM, 110701));
		if (!pt.isLock)
		{
			myVector.addElement(new Command(mResources.LOCK_TEAM, 110702));
		}
		else
		{
			myVector.addElement(new Command(mResources.UNLOCK_TEAM, 110703));
		}
		myVector.addElement(new Command("Cài tự duyệt", 110711));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actPartyAutoAcceptConfig()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command("Tự duyệt: " + (isAutoAcceptPartyRequest ? mResources.ON : mResources.OFF), 110704));
		myVector.addElement(new Command("Phái: " + getPartyAutoAcceptClassText(), 110705));
		myVector.addElement(new Command("Level từ: " + autoAcceptPartyMinLevel, 110706));
		myVector.addElement(new Command("Level đến: " + autoAcceptPartyMaxLevel, 110707));
		myVector.addElement(new Command("Cùng gia tộc: " + (autoAcceptPartySameClan ? mResources.ON : mResources.OFF), 110708));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actPartyAutoAcceptClassMenu()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command("Tất cả phái", 110714, -1));
		int num = (nClasss == null) ? 7 : nClasss.Length;
		for (int i = 0; i < num && i < 7; i++)
		{
			string text = (nClasss != null && nClasss[i] != null) ? nClasss[i].name : ("Phái " + i);
			myVector.addElement(new Command(text, 110714, i));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetPartyAutoAcceptLevel(bool isMin)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		GameCanvas.endDlg();
		try
		{
			if (text.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				return;
			}
			int num = int.Parse(text);
			if (num <= 0 || num > 200)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				return;
			}
			if (isMin)
			{
				autoAcceptPartyMinLevel = num;
				if (autoAcceptPartyMinLevel > autoAcceptPartyMaxLevel)
				{
					autoAcceptPartyMaxLevel = autoAcceptPartyMinLevel;
				}
			}
			else
			{
				autoAcceptPartyMaxLevel = num;
				if (autoAcceptPartyMaxLevel < autoAcceptPartyMinLevel)
				{
					autoAcceptPartyMinLevel = autoAcceptPartyMaxLevel;
				}
			}
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
		}
		catch (Exception)
		{
			GameCanvas.startOKDlg(mResources.INVALID_NUM);
		}
	}

	private void actBagSortItem()
	{
		Service.gI().bagSort();
	}

	private void actTradeMoveOut()
	{
		Item item = arrItemTradeMe[indexSelect];
		arrItemTradeMe[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actSplitMoveOut()
	{
		Item item = itemSplit;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		itemSplit = null;
		if (isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
		{
			return;
		}
		if (arrItemSplit != null)
		{
			for (int i = 0; i < arrItemSplit.Length; i++)
			{
				arrItemSplit[i] = null;
			}
		}
		left = (center = null);
		updateCommandForUI();
	}

	private void actUpgradeMoveOut()
	{
		Item item = itemUpGrade;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		itemUpGrade = null;
		left = (center = null);
		updateCommandForUI();
	}

	private void actTradeAccept()
	{
		Service.gI().tradeAccept();
		typeTrade = 2;
		if (gI().typeTrade >= 2 && gI().typeTradeOrder >= 2)
		{
			InfoDlg.showWait();
		}
	}

	private void actTradeLock()
	{
		Service.gI().tradeItemLock(coinTrade, arrItemTradeMe);
		typeTrade = 1;
		if (gI().typeTrade == 1 && gI().typeTradeOrder == 1)
		{
			gI().timeTrade = (int)(mSystem.getCurrentTimeMillis() / 1000 + 5);
		}
		left = cmdTradeAccept;
	}

	private void actTradeViewItemInfo()
	{
		Item item = arrItemTradeMe[indexSelect];
		updateItemInfo(3, item);
	}

	private void actTradeSelectItem()
	{
		if (!Char.getMyChar().arrItemBag[indexSelect].isLock)
		{
			for (int i = 0; i < arrItemTradeMe.Length; i++)
			{
				if (arrItemTradeMe[i] == null)
				{
					arrItemTradeMe[i] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.TRADE_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_NO_LOCK, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actTradeSelectInBag()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdTradeSelectItem);
		myVector.addElement(cmdTradeSendMoney);
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTradeSelectInList()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdTradeMoveOut);
		if (typeTrade == 0)
		{
			myVector.addElement(cmdTradeLock);
		}
		else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
		{
			myVector.addElement(cmdTradeAccept);
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBagUseItem()
	{
		try
		{
			Item item = getItemFocus(3);
			if (item.template.gender != 2 && item.template.gender != Char.getMyChar().cgender)
			{
				GameCanvas.msgdlg.setInfo(mResources.BODY_ERROR, null, new Command(mResources.CLOSE, 1), null);
				GameCanvas.msgdlg.show();
			}
			else if (item.template.level > Char.getMyChar().clevel)
			{
				GameCanvas.msgdlg.setInfo(mResources.LEVEL_ENOUGH, null, new Command(mResources.CLOSE, 1), null);
				GameCanvas.msgdlg.show();
			}
			else if ((item.isTypeBody() || item.isTypeMounts()) && !item.isLock)
			{
				GameCanvas.startYesNoDlg(mResources.LOCKITEM, new Command(mResources.YES, 11051, null), new Command(mResources.NO, 1));
			}
			else if (item.template.id == 35 || item.template.id == 37)
			{
				MyVector myVector = new MyVector();
				for (int i = 0; i < 3; i++)
				{
					myVector.addElement(new Command(mResources.TELEPORT[i][0], 11052, item));
				}
				myVector.addElement(new Command(mResources.TELEPORT[3][0], 11053, item));
				myVector.addElement(new Command(mResources.TELEPORT[4][0], 11054));
				GameCanvas.menu.startAt(myVector, 3);
			}
			else if (item.template.id == 514)
			{
				GameCanvas.endDlg();
				GameCanvas.input2Dlg.setTitle("Đến: ", "Lời chúc: ");
				GameCanvas.input2Dlg.show("Chúc tết", new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command("Gửi", GameCanvas.instance, 1608, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
			}
			else if (item.template.id == 515)
			{
				GameCanvas.endDlg();
				GameCanvas.input2Dlg.setTitle("Đến: ", "Lời chúc: ");
				GameCanvas.input2Dlg.show("Chúc tết", new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command("Gửi", GameCanvas.instance, 16081, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
			}
			else
			{
				Service.gI().useItem(indexSelect);
			}
		}
		catch (Exception)
		{
		}
	}

	private void actBagUseAllItem()
    {
        Handle.acUse = true;
        Item var0;
        if ((var0 = getItemFocus(3)) != null)
        {

            StartAutoUseThread(var0);


        }
        else
        {
            Handle.acUse = false;
        }
    }

	private void actBagThrowItem()
	{
		if (Char.getMyChar().arrItemBag[indexSelect] != null)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].isLock)
			{
				InfoMe.addInfo(mResources.ITEM_LOCK);
			}
			else
			{
				GameCanvas.startYesNoDlg(mResources.REMOVEVP, new Command(mResources.YES, 2001), new Command(mResources.NO, 2002));
			}
		}
	}

	private void actBagViewItemInfo()
	{
		if (indexTitle == 1)
		{
			Item item = getItemFocus(3);
			if (hasLiveItemInfoPane())
			{
				updateItemInfo(3, item, cmdBagUseItem, null);
			}
			else
			{
				updateItemInfo(3, item, null, null);
			}
		}
	}

		private void actBagSelectItem()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdBagUseItem);

		Item bagItem = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
		if (bagItem != null)
		{
			if (checkAutouse((int)bagItem.template.id))
			{
				myVector.addElement(new Command("Tắt Tự dùng", 110263));
			}
			else
			{
				myVector.addElement(new Command("Tự dùng", 110262));
			}
			if (bagItem.quantity > 1)
			{
				myVector.addElement(new Command("Mở all", 110261));
				myVector.addElement(cmdBagSplitItem);
			}
			if (!bagItem.isdontSale())
			{
				myVector.addElement(new Command(mResources.SALE, (bagItem.quantity > 1) ? 11072 : 11073));
			}
		}
		myVector.addElement(cmdBagThrowItem);
		myVector.addElement(new Command(mResources.SORT, 110221));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actEliteShopBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 140221));
		myVector.addElement(new Command(mResources.BUYS, 140222));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actStoreBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110201));
		myVector.addElement(new Command(mResources.BUYS, 110202));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actStoreLockBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110181));
		myVector.addElement(new Command(mResources.BUYS, 110182));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actNonNamBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110161));
		myVector.addElement(new Command(mResources.BUYS, 110162));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actNonNuBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110141));
		myVector.addElement(new Command(mResources.BUYS, 110142));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actAoNamBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110121));
		myVector.addElement(new Command(mResources.BUYS, 110122));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actAoNuBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110101));
		myVector.addElement(new Command(mResources.BUYS, 110102));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actGangTayNamBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110081));
		myVector.addElement(new Command(mResources.BUYS, 110082));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actGangTayNuBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110051));
		myVector.addElement(new Command(mResources.BUYS, 110052));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBuy(sbyte itembuy)
	{
		Item item = getItemFocus(itembuy);
		Service.gI().buyItem(item.typeUI, item.indexUI, 1);
	}

	private void actBuys(sbyte itembuys)
	{
		Item item = getItemFocus(itembuys);
		actionBuy(item);
	}

	private void actView(sbyte itemview)
	{
		Item item = getItemFocus(itemview);
		if (item != null)
		{
			updateItemInfo(item.typeUI, item);
		}
		else
		{
			Out.println("nullll");
		}
	}

	private void actAddPotential()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num <= 0)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().pPoint == 0 || num > Char.getMyChar().pPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_POINT);
			return;
		}
		Service.gI().upPotential(indexMenu == 1 ? indexTiemNang - 1 : indexTitle - 1, num);
		GameCanvas.inputDlg.hide();
	}

	private void actSkillUpPoint()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().sPoint == 0 || num > Char.getMyChar().sPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			GameCanvas.msgdlg.show();
		}
		else if (indexSelect >= 0)
		{
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, num);
			GameCanvas.inputDlg.hide();
		}
	}

	private void actAddFriendAccept()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_NAME);
			return;
		}
		Service.gI().addFriend(text);
		GameCanvas.inputDlg.hide();
	}

	public void paintGiaoDo(mGraphics g)
	{
		if (isPaintGiaoDo)
		{
			if (indexMenu == 0)
			{
				paintGiaoDo(g, mResources.TITLEGIAODO, arrItemSplit);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGIAODO);
			}
		}
	}

	public void paintGiaoDo(mGraphics g, string[] titles, Item[] items)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, true);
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
			for (int i = firstRow; i <= lastRow; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					int idx = i * columns + j;
					bool unlockedSlot = (idx < items.Length && items[idx] != null && !items[idx].isLock);
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, unlockedSlot, 4);
				}
			}
			int startIdx = System.Math.Max(0, firstRow * columns);
			int endIdx = System.Math.Min(items.Length, (lastRow + 1) * columns);
			for (int k = startIdx; k < endIdx; k++)
			{
				Item item = items[k];
				if (item != null)
				{
					int num = k / columns;
					int num2 = k - num * columns;
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num2 * indexSize + indexSize / 2, ystart + num * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num2 * indexSize + 1, ystart + num * indexSize + 1);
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

	private void act_update_giaodo()
	{
		for (int i = 0; i < arrItemSplit.Length; i++)
		{
			if (arrItemSplit[i] == null)
			{
				arrItemSplit[i] = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				left = (center = null);
				updateCommandForUI();
				break;
			}
		}
	}

	private void setCMD_giaodo()
	{
		if (indexMenu == 0)
		{
			Item item = getItemFocus(48);
			isViewNext = false;
			if (item != null)
			{
				left = new Command(mResources.SELECT, 401);
				if (hasLiveItemInfoPane())
				{
					updateItemInfo(3, item);
				}
				else
				{
					center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11101);
				}
				return;
			}
			for (int i = 0; i < arrItemSplit.Length; i++)
			{
				if (arrItemSplit[i] != null)
				{
					left = new Command(mResources.TITLEGIAODO[0], 403);
					break;
				}
			}
		}
		else if (indexMenu == 1)
		{
			if (Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				left = new Command(mResources.SELECT, 400);
			}
			else
			{
				left = null;
			}
		}
	}

	private void setCMD_act_GiaoDo()
	{
		MyVector myVector = new MyVector();
		for (int i = 0; i < arrItemSplit.Length; i++)
		{
			if (arrItemSplit[i] != null)
			{
				myVector.addElement(cmdGiaoDoMoveOut);
				break;
			}
		}
		if (arrItemSplit.Length > 0)
		{
			myVector.addElement(new Command(mResources.TITLEGIAODO[0], 403));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actGiaoDoMoveOut()
	{
		Item item = getItemFocus(48);
		arrItemSplit[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	public void sendGiaoDo()
	{
		Service.gI().giaodo(arrItemSplit);
	}

	public void paintBijuu(mGraphics g)
	{
		if (indexMenu != 6)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		g.setColor(Paint.COLORBACKGROUND);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		resetTranslate(g);
		ensureMountSlotCoords();
		bool portraitBijuu = GameCanvas.isPortraitUI();
		int boxX = portraitBijuu ? (popupX + (popupW - 168) / 2) : (popupX + 3);
		int boxY = portraitBijuu ? (popupY + 30) : (popupY + 32);
		int boxH = portraitBijuu ? (popupH - 34) : (popupH - 37);
		int centerTextX = portraitBijuu ? (boxX + 84) : (popupX + 90);
		Paint.paintSubFrame(g, boxX, boxY, 168, boxH, 6);
		if (currentCharViewInfo.arrItemViThu[4] != null)
		{
			mFont.tahoma_7b_white.drawString(g, currentCharViewInfo.arrItemViThu[4].template.name, centerTextX, ystart + 2, 2);
			int num = currentCharViewInfo.arrItemViThu[4].sys + 1;
			for (int i = 0; i < num; i++)
			{
				SmallImage.drawSmallImage(g, 628, centerTextX + i * 12 - num * 6, ystart + 20, 0, mGraphics.HCENTER | mGraphics.VCENTER);
			}
		}
		for (int j = 0; j < currentCharViewInfo.arrItemViThu.Length - 1; j++)
		{
			bool bijuuSlotFocus = (indexSelect == j && indexTitle == 1 && indexSelect < 4);
			Item bijuuAcc = currentCharViewInfo.arrItemViThu[j];
			Paint.PaintObsidianSlot(g, xMounts[j], yMounts[j], indexSize, indexSize, false, bijuuAcc != null && !bijuuAcc.isLock, 4);
			if (bijuuAcc != null)
			{
				paintItem(g, bijuuAcc, xMounts[j], yMounts[j], 0, 1);
				if (bijuuSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, xMounts[j], yMounts[j], indexSize, indexSize, !bijuuAcc.isLock, 4);
				}
				if (bijuuAcc.isLock)
				{
					Paint.PaintObsidianLockBadge(g, xMounts[j], yMounts[j]);
				}
			}
			else
			{
				mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[j + 24][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
				mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[j + 24][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
				if (bijuuSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
			}
		}
		int num2 = xMounts[0] + indexSize + 7;
		int num3 = yMounts[0] - 5;
		Paint.PaintObsidianSlot(g, num2, num3, 84, 75, indexSelect == 4, false, 6);
		if (currentCharViewInfo.mobVithu != null)
		{
			currentCharViewInfo.mobVithu.paintInUIBox(g, num2, num3, 84, 75);
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		if (currentCharViewInfo.arrItemViThu[4] != null)
		{
			if (currentCharViewInfo.arrItemViThu[4].options != null)
			{
				for (int k = 0; k < currentCharViewInfo.arrItemViThu[4].options.size(); k++)
				{
					ItemOption itemOption = (ItemOption)currentCharViewInfo.arrItemViThu[4].options.elementAt(k);
					if (itemOption.optionTemplate.id == 151)
					{
						num4 = itemOption.param;
					}
					else if (itemOption.optionTemplate.id == 150)
					{
						num5 = itemOption.param;
					}
				}
			}
			num6 = currentCharViewInfo.arrItemViThu[4].upgrade;
		}
		int num7 = xstart + 5;
		int num8 = ystart + 112;
		mFont.tahoma_7b_white.drawString(g, mResources.Level + ": ", num7, num8, 0);
		mFont.tahoma_7b_white.drawString(g, num6 + string.Empty, num7 + 70, num8, 0);
		mFont.tahoma_7b_white.drawString(g, mResources.NAMEPOTENTIAL[2] + ": ", num7, num8 += 15, 0);
		mFont.tahoma_7b_white.drawString(g, num5 + string.Empty, num7 + 70, num8, 0);
		mFont.tahoma_7b_white.drawString(g, mResources.EXP + ": ", num7, num8 += 17, 0);
		mFont.tahoma_7b_white.drawString(g, num4 + string.Empty, num7 + 70, num8, 0);
	}

	private void actBijuuSelect()
	{
		MyVector myVector = new MyVector();
		if (indexBijuuMenu == 0)
		{
			myVector.addElement(new Command(mResources.POTENTIAL_POINT, 5021));
			myVector.addElement(new Command(mResources.MENUME[1], 5022));
			myVector.addElement(cmdCloseAll);
		}
		else if (indexBijuuMenu == 1)
		{
			myVector.addElement(new Command(mResources.MENUME[indexMenu], 502));
			myVector.addElement(new Command(mResources.MENUME[1], 5022));
			myVector.addElement(cmdCloseAll);
		}
		else if (indexBijuuMenu == 2)
		{
			myVector.addElement(new Command(mResources.MENUME[indexMenu], 502));
			myVector.addElement(new Command(mResources.POTENTIAL_POINT, 5021));
			myVector.addElement(cmdCloseAll);
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actBijuuMenuPoint()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 5041));
		myVector.addElement(new Command(mResources.UPPOINTS, 5042));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void doBijuuUpPoint()
	{
		if ((indexTitle > 0 && indexTitle <= 4) || GameCanvas.isTouch)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdBijuuAddPoint, TField.INPUT_TYPE_NUMERIC);
		}
	}

	private void actBijuuUpPoint()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num <= 0)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().bijuuPoint == 0 || num > Char.getMyChar().bijuuPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_POINT);
			return;
		}
		Service.gI().upPotential(indexTitle - 1, num);
		GameCanvas.inputDlg.hide();
	}

	private void actBijuuKyNang()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 5051));
		myVector.addElement(new Command(mResources.UPPOINTS, 5052));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void doBijuuUpSkill()
	{
		if (indexTitle > 0 && indexTitle <= 4)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdBijuuSkillUp, TField.INPUT_TYPE_NUMERIC);
		}
	}

	private void actBijSkillUpPoint()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().bijuuSkillPoint == 0 || num > Char.getMyChar().bijuuSkillPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			GameCanvas.msgdlg.show();
		}
		else
		{
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, num);
			GameCanvas.inputDlg.hide();
		}
	}
}
