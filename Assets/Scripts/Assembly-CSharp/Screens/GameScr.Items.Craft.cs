using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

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
}
