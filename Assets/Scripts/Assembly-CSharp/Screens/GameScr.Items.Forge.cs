using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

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
}
