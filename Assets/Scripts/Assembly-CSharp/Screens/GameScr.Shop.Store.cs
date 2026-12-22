using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void updateKeyBuyItemUITitle()
	{
		left = (center = null);
		if (isPaintLuckySpin)
		{
			return;
		}
		if (isPaintItemDell)
        {
            left = null;
        }
		if (isPaintBox)
		{
			if (svTitle.Equals(string.Empty))
			{
				if (indexMenu == 0)
				{
					left = new Command(mResources.MENU, 11115);
				}
				else if (indexMenu == 1)
				{
					left = new Command(mResources.MENU, 11116);
				}
			}
			else
			{
				left = null;
			}
		}
		else if (indexMenu == 1 && isPaintTrade && typeTrade == 0)
		{
			left = cmdTradeSendMoney;
		}
		else if (indexMenu == 1 && !isPaintStore && !isPaintEliteShop && !isPaintUpPearl && !isPaintLuyenThach && !isPaintUpGrade && !isPaintConvert && !isPaintSplit && !isPaintTinhluyen && !isPaintDichChuyen && !isPaintTrade && !isPaintAuctionBuy && !isPaintAuctionSale && !isPaintLuyenNgoc && !isPaintKhamNgoc && !isPaintGiaoDo && !isPaintGotNgoc)
		{
			left = new Command(mResources.SORT, 110221);
		}
		if (isPaintLuyenThach && indexMenu == 0)
		{
			if (isCanLuyenThach())
			{
				left = new Command(mResources.BEGIN, 1600);
			}
		}
		else if (isPaintTinhluyen)
		{
			try
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						if (itemSplit != null)
						{
							left = new Command(mResources.SELECT, 11103);
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(3, itemSplit);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
						}
					}
					else if (indexTitle == 2)
					{
						Item item = arrItemSplit[indexSelect];
						if (item != null)
						{
							if (hasLiveItemInfoPane())
							{
								updateItemInfo(3, item);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item);
							}
							left = new Command(mResources.MOVEOUT, 1605);
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (itemSplit != null)
						{
							left = new Command(mResources.SELECT, 1604);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] == null)
					{
						left = null;
						isPaintItemInfo = false;
					}
					else
					{
						left = new Command(mResources.SELECT, 11106);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		else if (isPaintDichChuyen)
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (itemSplit != null && itemSplit.upgrade > 13)
					{
						left = new Command(mResources.SELECT, 11103);
					}
					else if (itemSplit != null)
					{
						left = cmdSplitMoveOut;
					}
					else
					{
						isPaintItemInfo = false;
					}
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(3, itemSplit);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
					}
				}
				else if (indexTitle == 2)
				{
					Item item2 = arrItemSplit[indexSelect];
					if (item2 != null)
					{
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(3, item2);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item2);
						}
					}
					else
					{
						isPaintItemInfo = false;
					}
					if (itemSplit != null && itemSplit.upgrade > 13)
					{
						left = new Command(mResources.SELECT, 1604);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] == null)
				{
					left = null;
					isPaintItemInfo = false;
				}
				else
				{
					left = new Command(mResources.SELECT, 1606);
				}
			}
		}
		if (isPaintUpPearl && indexMenu == 0)
		{
			int num = 0;
			for (int i = 0; i < arrItemUpPeal.Length; i++)
			{
				if (arrItemUpPeal[i] != null)
				{
					num++;
					if (num >= 2)
					{
						left = new Command(mResources.BEGIN, 11062);
						break;
					}
				}
			}
		}
		if (isPaintUpGrade && indexMenu == 0 && itemUpGrade != null)
		{
			for (int j = 0; j < arrItemUpGrade.Length; j++)
			{
				if (arrItemUpGrade[j] != null)
				{
					center = new Command(string.Empty, 110981);
					left = new Command(mResources.BEGIN, 110981);
					break;
				}
			}
		}
		if (isPaintKhamNgoc && indexMenu == 0 && itemUpGrade != null && itemSplit != null)
		{
			for (int k = 0; k < arrItemUpGrade.Length; k++)
			{
				if (arrItemUpGrade[k] != null)
				{
					center = new Command(string.Empty, 341);
					left = new Command(mResources.BEGIN, 341);
					break;
				}
			}
		}
		if (isPaintAuctionSale && indexMenu == 0 && itemSell != null && tfText != null && !tfText.getText().Equals(string.Empty) && Char.getMyChar().xu >= 5000)
		{
			left = new Command(mResources.SALE, 15002);
		}
		if (isPaintGotNgoc && indexMenu == 0 && itemSplit != null)
		{
			int gotIdx = itemSplit.upgrade < 0 ? 0 : (itemSplit.upgrade >= coinGotngoc.Length ? coinGotngoc.Length - 1 : itemSplit.upgrade);
			if (Char.getMyChar().xu >= coinGotngoc[gotIdx])
			{
				left = new Command(mResources.BEGIN, 111031);
			}
		}
		if (isPaintConvert && indexMenu == 0 && indexTitle == 0)
		{
			for (int l = 0; l < arrItemConvert.Length; l++)
			{
				if (arrItemConvert[l] == null)
				{
					left = null;
					break;
				}
				if (l == arrItemConvert.Length - 1)
				{
					left = new Command(mResources.BEGIN, 140131);
				}
			}
		}
		if (isPaintSplit && indexMenu == 0 && itemSplit != null && itemSplit.upgrade > 0)
		{
			left = new Command(mResources.BEGIN, 11105);
		}
		if (isPaintTrade && indexMenu == 0)
		{
			if (typeTrade == 0)
			{
				left = cmdTradeLock;
			}
			else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
			{
				left = cmdTradeAccept;
			}
		}
		if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexTitle = 1;
			indexSelect = 0;
			indexRow = -1;
			scrMain.clear();
			scrInfo.clear();
			updateCommandForUI();
		}
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
		{
			indexSelect = 0;
			indexRow = -1;
			indexMenu--;
			scrMain.clear();
			scrInfo.clear();
			if (isPaintAuctionBuy)
			{
				if (indexMenu < 0)
				{
					indexMenu = mResources.MENUSTANDS.Length - 1;
				}
				Service.gI().menu(0, 28, 0, indexMenu);
				arrItemStands = null;
				indexSelect = -1;
			}
			else if (isPaintEliteShop || isPaintAuto)
			{
				indexMenu = 0;
			}
			else if (indexMenu < 0)
			{
				if (isPaintStore)
				{
					indexMenu = mResources.TITLESTORE.Length - 1;
				}
				else
				{
					indexMenu = 1;
				}
			}
			left = (center = null);
			if (isPaintStore)
			{
				getCurrentStoreData();
			}
			if (isPaintEliteShop && arrItemElites == null && indexMenu == 0)
			{
				Service.gI().requestItem(35);
			}
		}
		if (!GameCanvas.keyPressedz[Key.NUM6] && !GameCanvas.keyPressedz[22])
		{
			return;
		}
		indexSelect = 0;
		indexRow = -1;
		indexMenu++;
		scrMain.clear();
		scrInfo.clear();
		if (isPaintAuctionBuy)
		{
			if (indexMenu > mResources.MENUSTANDS.Length - 1)
			{
				indexMenu = 0;
			}
			Service.gI().menu(0, 28, 0, indexMenu);
			arrItemStands = null;
			indexSelect = -1;
		}
		else if (isPaintEliteShop || isPaintAuto)
		{
			indexMenu = 0;
		}
		else if (isPaintStore)
		{
			if (indexMenu > 2)
			{
				indexMenu = 0;
			}
		}
		else if (indexMenu > 1)
		{
			indexMenu = 0;
		}
		left = (center = null);
		if (isPaintStore)
		{
			if (indexMenu == 0)
			{
				Service.gI().requestItem(14);
			}
			else if (indexMenu == 1)
			{
				Service.gI().requestItem(15);
			}
			else if (indexMenu == 2)
			{
				Service.gI().requestItem(32);
			}
		}
		if (isPaintEliteShop && arrItemElites == null && indexMenu == 0)
		{
			Service.gI().requestItem(35);
		}
	}

	private void doTouchUpgrade()
	{
		int x, x2, y, gridX, gridY, arrowX;
		getUpgradeSlotCoords(out x, out x2, out y, out gridX, out gridY, out arrowX);
		if (!GameCanvas.isPointerJustRelease)
		{
			return;
		}
		if (GameCanvas.isPointerHoldIn(x, y, 29, 29))
		{
			indexTitle = 1;
			indexSelect = 0;
			Sound.play(Sound.MBClick, 0.5f);
			updateCommandForUI();
			if (GameCanvas.isPointerClick && CheckUiDoubleTap(10, 100, 0))
			{
				if (isPaintUpGrade && !AutoUpgrade.isRunning && itemUpGrade != null)
				{
					actUpgradeMoveOut();
				}
				else if (isPaintConvert && arrItemConvert != null && arrItemConvert[0] != null)
				{
					actConvertMoveOut();
				}
				else if (isPaintKhamNgoc && itemSplit != null)
				{
					actKhamNgocMoveOut(0);
				}
			}
		}
		if (GameCanvas.isPointerHoldIn(x2, y, 29, 29))
		{
			indexTitle = 1;
			indexSelect = 1;
			Sound.play(Sound.MBClick, 0.5f);
			updateCommandForUI();
			if (GameCanvas.isPointerClick && CheckUiDoubleTap(10, 100, 1))
			{
				if (isPaintConvert && arrItemConvert != null && arrItemConvert[1] != null)
				{
					actConvertMoveOut();
				}
				else if (isPaintKhamNgoc && itemUpGrade != null)
				{
					actKhamNgocMoveOut(1);
				}
			}
			if (isPaintUpPearl && indexMenu == 0)
			{
				for (int i = 0; i < arrItemUpPeal.Length; i++)
				{
					if (arrItemUpPeal[i] != null)
					{
						center = new Command(mResources.ACCEPT, 11062);
						break;
					}
				}
			}
		}
		if (GameCanvas.isPortraitUI() && isPaintUpGrade)
		{
			if (GameCanvas.isPointerHoldIn(gridX, gridY, columns * indexSize, 3 * indexSize))
			{
				indexPointer(gridX, gridY, 6, 3, 2);
			}
		}
		else if (GameCanvas.isPointerHoldIn(popupX, popupY + 2 * Hitem + 5, popupW, popupH - Hitem * 3))
		{
			indexPointer(popupX, popupY + 2 * Hitem + 5, 6, 3, 2);
		}
	}

	private void doUPPOINT()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 11064));
		myVector.addElement(new Command(mResources.UPPOINTS, 11065));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void saleItem()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].quantity > 1)
		{
			left = new Command(mResources.SALE, 11072);
		}
		else
		{
			left = new Command(mResources.SALE, 11073);
		}
	}

	public void paintUIEliteShop(mGraphics g)
	{
		if (isPaintEliteShop)
		{
			paintItemList(g, mResources.TITLEELITESHOP, arrItemElites);
		}
	}

	public void paintUIStore(mGraphics g)
	{
		if (isPaintStore)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemStore);
			}
			else if (indexMenu == 1)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemBook);
			}
			else if (indexMenu == 2)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemFashion);
			}
			else if (indexMenu == 3)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemClanShop);
			}
			else if (indexMenu == 52)
			{
				paintShopOnline(g, arrItemFashion);
			}
		}
	}

	public void paintUILuckySprin(mGraphics g)
	{
		if (!isPaintLuckySpin)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		int num = popupW;
		if (GameCanvas.isTouchControlLargeScreen)
		{
			num = popupW / 2 + 20;
		}
		Paint.paintSubFrame(g, popupX + 8, popupY + 32, num - 16, popupH - 60, 6);
		paintTitle(g, mResources.LATQUA, false);
		int num2 = 40 - ((!Main.isPC) ? 3 : 0);
		int num3 = 35;
		int num4 = (Main.isPC ? 1 : 3);
		int num5 = ((!Main.isPC) ? 2 : 0);
		int num6 = 3;
		xstart = popupX + 33;
		ystart = popupY + 40;
		for (int i = 0; i < num6; i++)
		{
			for (int j = 0; j < num6; j++)
			{
				g.setColor(Paint.COLORDARK);
				g.fillRect(xstart + j * num2, ystart + 10 + i * num2, num3 - 6, num3 - 6);
				g.setColor(10249521);
				g.drawRect(xstart + j * num2, ystart + 10 + i * num2, num3 - 6, num3 - 6);
				g.setColor(10040064);
				g.fillRect(xstart + j * num2 + 2, ystart + 12 + i * num2, num3 - 9, num3 - 9);
				g.setColor(Paint.COLORDARK);
				g.fillRect(xstart + j * num2 + 4, ystart + 14 + i * num2, num3 - 13, num3 - 13);
				SmallImage.drawSmallImage(g, 1414, xstart + j * num2 + num2 / 2 - 5 + num5, ystart + i * num2 + num2 / 2 + 4 + num4, 0, StaticObj.VCENTER_HCENTER);
			}
		}
		num5 = ((num5 != 0) ? 1 : 0);
		num4 = ((num4 != 0) ? 1 : 0);
		short[] cards = arrItemSprin;
		string[] yenVals = yenValue;
		for (int k = 0; k < 9; k++)
		{
			int num7 = k / num6;
			int num8 = k - num7 * num6;
			if (cards != null && cards.Length >= 9)
			{
				g.setColor(6425);
				g.fillRect(xstart + num8 * num2 + 4, ystart + 14 + num7 * num2, num3 - 13, num3 - 13);
				g.setColor((k != indexSelect) ? 10249521 : 16777215);
				g.drawRect(xstart + num8 * num2 + 4, ystart + 14 + num7 * num2, num3 - 14, num3 - 14);
				SmallImage.drawSmallImage(g, 154, xstart + num8 * num2 + num3 / 2 - 3 + num5, ystart + 7 + num7 * num2 + num3 / 2 + num4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (mSystem.getCurrentTimeMillis() - timePoint < 1000)
				{
					if (k == indexCard && indexCard >= 0 && indexCard < cards.Length)
					{
						ItemTemplate cardTpl = ItemTemplates.get(cards[indexCard]);
						int iconId = (cardTpl != null) ? cardTpl.iconID : ItemTemplates.getIcon(242);
						SmallImage.drawSmallImage(g, iconId, (Main.isPC ? 1 : 0) + num5 + xstart + num8 * num2 + num3 / 2 - 3, num4 + ystart + 7 + num7 * num2 + num3 / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 1414, num5 + xstart + num8 * num2 + num3 / 2 - 2 + ((!Main.isPC) ? (-1) : 0), num4 + ystart + 7 + num7 * num2 + num3 / 2, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				else
				{
					ItemTemplate slotTpl = ItemTemplates.get(cards[k]);
					int slotIcon = (slotTpl != null) ? slotTpl.iconID : ItemTemplates.getIcon(242);
					SmallImage.drawSmallImage(g, slotIcon, (Main.isPC ? 1 : 0) + num5 + xstart + num8 * num2 + num3 / 2 - 3, ystart + 7 + num7 * num2 + num3 / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
				if (indexCard == k && yenTemp > 0 && yenVals != null && k < yenVals.Length)
				{
					yenVals[k] = yenTemp + string.Empty;
				}
				if (indexTitle == 1)
				{
					if (indexCard == k && GameCanvas.gameTick % 10 > 4)
					{
						g.setColor(13408563);
						g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
					}
					else if (k == indexSelect)
					{
						g.setColor(16777215);
						g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
					}
					else
					{
						g.setColor(Paint.COLORLIGHT);
						g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
					}
				}
			}
			else if (indexTitle == 1)
			{
				g.setColor((k != indexSelect) ? Paint.COLORLIGHT : 16777215);
				g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
			}
		}
		mFont.tahoma_7_yellow.drawString(g, mResources.LUOTLATQUA + numSprinLeft, popupX + popupW / 2, popupY + popupH - 20, mFont.CENTER);
	}

	public void paintNonNam(mGraphics g)
	{
		if (isPaintNonNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemNonNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENON);
			}
		}
	}

	public void paintNonNu(mGraphics g)
	{
		if (isPaintNonNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemNonNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENON);
			}
		}
	}

	public void paintAoNam(mGraphics g)
	{
		if (isPaintAoNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemAoNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEAO);
			}
		}
	}

	public void paintAoNu(mGraphics g)
	{
		if (isPaintAoNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemAoNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEAO);
			}
		}
	}

	public void paintGangTayNam(mGraphics g)
	{
		if (isPaintGangTayNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGangTayNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGANGTAY);
			}
		}
	}

	public void paintGangTayNu(mGraphics g)
	{
		if (isPaintGangTayNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGangTayNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGANGTAY);
			}
		}
	}

	public void paintQuanNam(mGraphics g)
	{
		if (isPaintQuanNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemQuanNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEQUAN);
			}
		}
	}

	public void paintQuanNu(mGraphics g)
	{
		if (isPaintQuanNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEQUAN, arrItemQuanNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEQUAN);
			}
		}
	}

	public void paintGiayNam(mGraphics g)
	{
		if (isPaintGiayNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGiayNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGIAY);
			}
		}
	}

	public void paintGiayNu(mGraphics g)
	{
		if (isPaintGiayNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGiayNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGIAY);
			}
		}
	}

	public void paintLien(mGraphics g)
	{
		if (isPaintLien)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEDAYCHUYEN, arrItemLien);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEDAYCHUYEN);
			}
		}
	}

	public void paintNhan(mGraphics g)
	{
		if (isPaintNhan)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLENHAN, arrItemNhan);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENHAN);
			}
		}
	}

	public void paintNgocBoi(mGraphics g)
	{
		if (isPaintNgocBoi)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLENGOCBOI, arrItemNgocBoi);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENGOCBOI);
			}
		}
	}

	public void paintPhu(mGraphics g)
	{
		if (isPaintPhu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEPHU, arrItemPhu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEPHU);
			}
		}
	}

	public void paintBinhkhi(mGraphics g)
	{
		if (isPaintWeapon)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEWEAPON, arrItemWeapon);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEWEAPON);
			}
		}
	}

	public void paintThuoc(mGraphics g)
	{
		if (isPaintStack)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLESTACK, arrItemStack);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESTACK);
			}
		}
	}

	public void paintThuocKhoa(mGraphics g)
	{
		if (isPaintStackLock)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLESTACKLOCK, arrItemStackLock);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESTACKLOCK);
			}
		}
	}

	public void paintTaphoa(mGraphics g)
	{
		if (isPaintGrocery)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEGROCERY, arrItemGrocery);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGROCERY);
			}
		}
	}

	public void paintTaphoakhoa(mGraphics g)
	{
		if (isPaintGroceryLock)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEGROCERYLOCK, arrItemGroceryLock);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGROCERYLOCK);
			}
		}
	}

	public void paintGianHang(mGraphics g)
	{
		if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				paintStands(g, mResources.TITLESTAND);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESTAND);
			}
		}
	}

	public void paintChuyenHoa(mGraphics g)
	{
		if (isPaintConvert)
		{
			if (indexMenu == 0)
			{
				paintConvert(g, mResources.TITLECONVERT);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEUPGRADE);
			}
		}
	}

	public void paintCuonghoa(mGraphics g)
	{
		if (isPaintUpGrade)
		{
			if (indexMenu == 0)
			{
				paintUpgrade(g, mResources.TITLEUPGRADE);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEUPGRADE);
			}
		}
	}

	public void paintTachHT(mGraphics g)
	{
		if (isPaintSplit)
		{
			if (indexMenu == 0)
			{
				paintSplit(g, mResources.TITLESPLIT);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESPLIT);
			}
		}
	}

	public void paintLuyenThu(mGraphics g)
	{
		if (isPaintDichChuyen)
		{
			if (indexMenu == 0)
			{
				paintSplit(g, mResources.TITLELUYENTHU);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENTHU);
			}
		}
	}

	public void paintLuyenAo(mGraphics g)
	{
		if (isPaintTinhluyen)
		{
			if (indexMenu == 0)
			{
				paintSplit(g, mResources.TITLELUYENAO);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENAO);
			}
		}
	}

	public void paintItemTrade(mGraphics g)
	{
		if (isPaintTrade)
		{
			if (indexMenu == 0)
			{
				paintTrade(g, mResources.TITLETRADE);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLETRADE);
			}
		}
	}

	public void paintGhepngoc(mGraphics g)
	{
		if (isPaintUpPearl)
		{
			if (indexMenu == 0)
			{
				paintUpPearl(g, mResources.TITLEUPPEARL);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEUPPEARL);
			}
		}
	}

	public void paintLuyenThach(mGraphics g)
	{
		if (isPaintLuyenThach)
		{
			if (indexMenu == 0)
			{
				paintUpPearl(g, mResources.TITLELUYENTHACH);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENTHACH);
			}
		}
	}

	public void paintRuong(mGraphics g)
	{
		if (isPaintBox)
		{
			if (indexMenu == 0)
			{
				paintBox(g, mResources.TITLEBOX);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEBOX);
			}
		}
	}

	public void paintItemDell(mGraphics g)
    {
        if (isPaintItemDell)
        {
            if (indexMenu == 0)
            {
                paintItemDell(g, mResources.TITLEDELL);
            }
            else if (indexMenu == 1)
            {
                paintBag(g, mResources.TITLEDELL);
            }
        }
    }

	public void paintTiemNang(mGraphics g)
	{
		if (indexMenu != 2)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		mFont.tahoma_8b.drawString(g, mResources.POTENTIAL_POINT, popupX + 10, popupY + 33, 0);
		mFont.tahoma_8b.drawString(g, string.Empty + Char.getMyChar().pPoint, popupX + popupW - 10, popupY + 33, mFont.RIGHT);
		int num = (popupH - 80) / 5;
		for (int i = 0; i < Char.getMyChar().potential.Length; i++)
		{
			int potBoxY = popupY + 52 + i * (num + 4);
			bool potFocus = (indexTitle > 0 && indexTitle - 1 == i);
			Paint.PaintObsidianSubBox(g, popupX + 6, potBoxY, popupW - 12, num, 6, potFocus);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, string.Empty + Char.getMyChar().potential[i], popupX + popupW - 12, potBoxY, num, mFont.RIGHT);
			mFont.tahoma_7b_white.drawStringVCenter(g, mResources.NAMEPOTENTIAL[i], popupX + 12, potBoxY, num, mFont.LEFT);
		}
		if (indexTitle > 0)
		{
			string helpPotential = null;
			switch (Char.getMyChar().nClass.classId)
			{
			case 0:
				helpPotential = mResources.HELPPOTENTIAL1[0];
				break;
			case 1:
			case 3:
			case 5:
				helpPotential = mResources.HELPPOTENTIAL2[indexTitle - 1];
				break;
			case 2:
			case 4:
			case 6:
				helpPotential = mResources.HELPPOTENTIAL3[indexTitle - 1];
				break;
			}
			if (helpPotential != null)
			{
				int helpY = popupY + 52 + (num - 10) / 2 + 4 * (num + 4);
				if (GameCanvas.isPortraitUI())
				{
					string[] lines = mFont.tahoma_7_green.splitFontArray(helpPotential, popupW - 20);
					int baseY = popupY + 52 + 4 * (num + 4) + 2;
					for (int li = 0; li < lines.Length; li++)
					{
						mFont.tahoma_7_green.drawString(g, lines[li], popupX + 10, baseY + li * 11, 0);
					}
				}
				else
				{
					mFont.tahoma_7_green.drawString(g, helpPotential, popupX + 10, helpY, 0);
				}
			}
		}
	}

	public static Item getItemFocus(int typeUI)
	{
		if (indexSelect < 0)
		{
			return null;
		}
		try
		{
			switch (typeUI)
			{
			case 3:
				return Char.getMyChar().arrItemBag[indexSelect];
			case 4:
				return Char.getMyChar().arrItemBox[indexSelect];
			case 5:
			{
				int bIdx = indexSelect + indextabTrangbi;
				return (currentCharViewInfo != null && currentCharViewInfo.arrItemBody != null && bIdx >= 0 && bIdx < currentCharViewInfo.arrItemBody.Length) ? currentCharViewInfo.arrItemBody[bIdx] : null;
			}
			case 20:
				return (arrItemNonNam.Length <= indexSelect) ? null : arrItemNonNam[indexSelect];
			case 21:
				return (arrItemNonNu.Length <= indexSelect) ? null : arrItemNonNu[indexSelect];
			case 22:
				return (arrItemAoNam.Length <= indexSelect) ? null : arrItemAoNam[indexSelect];
			case 23:
				return (arrItemAoNu.Length <= indexSelect) ? null : arrItemAoNu[indexSelect];
			case 24:
				return (arrItemGangTayNam.Length <= indexSelect) ? null : arrItemGangTayNam[indexSelect];
			case 25:
				return (arrItemGangTayNu.Length <= indexSelect) ? null : arrItemGangTayNu[indexSelect];
			case 26:
				return (arrItemQuanNam.Length <= indexSelect) ? null : arrItemQuanNam[indexSelect];
			case 27:
				return (arrItemQuanNu.Length <= indexSelect) ? null : arrItemQuanNu[indexSelect];
			case 28:
				return (arrItemGiayNam.Length <= indexSelect) ? null : arrItemGiayNam[indexSelect];
			case 29:
				return (arrItemGiayNu.Length <= indexSelect) ? null : arrItemGiayNu[indexSelect];
			case 16:
				return (arrItemLien.Length <= indexSelect) ? null : arrItemLien[indexSelect];
			case 17:
				return (arrItemNhan.Length <= indexSelect) ? null : arrItemNhan[indexSelect];
			case 18:
				return (arrItemNgocBoi.Length <= indexSelect) ? null : arrItemNgocBoi[indexSelect];
			case 19:
				return (arrItemPhu.Length <= indexSelect) ? null : arrItemPhu[indexSelect];
			case 2:
				return (arrItemWeapon.Length <= indexSelect) ? null : arrItemWeapon[indexSelect];
			case 6:
				return (arrItemStack.Length <= indexSelect) ? null : arrItemStack[indexSelect];
			case 7:
				return (arrItemStackLock.Length <= indexSelect) ? null : arrItemStackLock[indexSelect];
			case 8:
				return (arrItemGrocery.Length <= indexSelect) ? null : arrItemGrocery[indexSelect];
			case 9:
				return (arrItemGroceryLock.Length <= indexSelect) ? null : arrItemGroceryLock[indexSelect];
			case 14:
				return (arrItemStore.Length <= indexSelect) ? null : arrItemStore[indexSelect];
			case 35:
				return (arrItemElites.Length <= indexSelect) ? null : arrItemElites[indexSelect];
			case 15:
				return (arrItemBook.Length <= indexSelect) ? null : arrItemBook[indexSelect];
			case 52:
				return (arrItemFashion.Length <= indexSelect) ? null : arrItemFashion[indexSelect];
			case 32:
				return (arrItemFashion.Length <= indexSelect) ? null : arrItemFashion[indexSelect];
			case 11:
				return arrItemUpPeal[indexSelect];
			case 10:
				return arrItemUpGrade[indexSelect];
			case 43:
				return arrItemUpPeal[indexSelect];
			case 44:
				return arrItemSplit[indexSelect];
			case 45:
				return arrItemSplit[indexSelect];
			case 34:
				return (arrItemClanShop.Length <= indexSelect) ? null : arrItemClanShop[indexSelect];
			case 46:
				return arrItemSplit[indexSelect];
			case 47:
				return arrItemUpGrade[indexSelect];
			case 48:
				return arrItemSplit[indexSelect];
			case 12:
			case 13:
			case 30:
			case 31:
			case 33:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 49:
			case 50:
			case 51:
			case 99:
				break;
			}
		}
		catch (Exception ex)
		{
			Out.println("loi tai getItemFocus " + ex.ToString() + typeUI);
		}
		return null;
	}

	public static void loadImg()
	{
		TileMap.loadTileImage();
	}


	public static void paintTitle2(mGraphics g, string title, int centerX, int centerY)
	{
		if (isPaintBox && !svTitle.Equals(string.Empty))
		{
			title = svTitle;
		}
		int textW = mFont.tahoma_8b.getWidth(title);
		int boxW = textW + 30;
		int boxH = 22;
		int boxX = centerX - boxW / 2;
		int boxY = System.Math.Max(2, centerY - boxH - 3);
		g.fillRoundRectAlpha(boxX, boxY + 1, boxW, boxH, 12, 0x000000, 0.36f);
		g.fillRoundRectAlpha(boxX, boxY, boxW, boxH, 12, Paint.OBSIDIAN_HEADER_BG, 0.98f);
		Paint.PaintTabCardDecor(g, boxX, boxY, boxW, boxH, true, boxX ^ ((title != null ? title.Length : 0) * 13 + 5), true);
		g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.92f);
		g.drawRoundRectThickness(boxX - 1, boxY - 1, boxW + 2, boxH + 2, 14, 14, 1f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(boxX, boxY, boxW, boxH, 12, 12);
		mFont.tahoma_8b.drawStringVCenter(g, title, centerX, boxY, boxH, mFont.CENTER);
	}



	public void paintTitle(mGraphics g, string title, bool arrow)
	{
		if (isPaintBox && !svTitle.Equals(string.Empty))
		{
			title = svTitle;
		}
		int centerX = popupX + popupW / 2;
		int textW = mFont.tahoma_8b.getWidth(title);
		int boxW = textW + 30;
		int boxH = 22;
		int boxX = centerX - boxW / 2;
		int boxY = popupY + 5;
		g.fillRoundRectAlpha(boxX, boxY + 1, boxW, boxH, 12, 0x000000, 0.34f);
		g.fillRoundRectAlpha(boxX, boxY, boxW, boxH, 12, Paint.OBSIDIAN_HEADER_BG, 0.98f);
		Paint.PaintTabCardDecor(g, boxX, boxY, boxW, boxH, indexTitle == 0, indexMenu * 17 + ((title != null ? title.Length : 0) * 11), true);
		if ((indexTitle == 0 || GameCanvas.isTouch) && arrow)
		{
			int shift = ((GameCanvas.gameTick % 8 <= 3) ? 2 : 0);
			SmallImage.drawSmallImage(g, 989, boxX - 10 - shift, boxY + boxH / 2, 2, StaticObj.VCENTER_HCENTER);
			SmallImage.drawSmallImage(g, 989, boxX + boxW + 10 + shift, boxY + boxH / 2, 0, StaticObj.VCENTER_HCENTER);
		}
		g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.90f);
		g.drawRoundRectThickness(boxX - 1, boxY - 1, boxW + 2, boxH + 2, 14, 14, 1f);
		g.setColor((indexTitle == 0) ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(boxX, boxY, boxW, boxH, 12, 12);
		mFont.tahoma_8b.drawStringVCenter(g, title, centerX, boxY, boxH, mFont.CENTER);
	}

	public void paintZone(mGraphics g)
	{
		if (!isPaintZone)
		{
			return;
		}
		resetTranslate(g);
		paintItemFrame(g, new string[1] { mResources.ZONE }, false);
		mFont.tahoma_7_yellow.drawString(g, TileMap.mapName, popupX + popupW / 2, popupY + popupH - 25, mFont.CENTER);
		if (indexSelect >= 0 && indexSelect < zones.Length)
		{
			mFont.tahoma_7_white.drawString(g, mResources.POPULATION + ": " + zones[indexSelect] + ", " + mResources.PARTY + ": " + pts[indexSelect], popupX + popupW / 2, popupY + popupH - 13, mFont.CENTER);
		}
		int num = indexSelect / zoneCol;
		int num2 = indexSelect % zoneCol;
		rows = zones.Length / zoneCol;
		if (zones.Length % zoneCol > 0)
		{
			rows++;
		}
		if (rows < 5)
		{
			rows = 5;
		}
		int num3 = 5;
		xstart = popupX + (popupW - zoneCol * indexSize) / 2;

		// Khung lưới 6x5 bo góc mềm radius = 6px (arc = 12), viền vàng đồng mảnh
		int gridPad = 3;
		int gridBoxX = xstart - gridPad;
		int gridBoxY = ystart - gridPad;
		int gridBoxW = zoneCol * indexSize + gridPad * 2;
		int gridBoxH = num3 * indexSize + gridPad * 2;
		g.fillRoundRectAlpha(gridBoxX, gridBoxY + 1, gridBoxW, gridBoxH, 12, 0x000000, 0.30f);
		g.fillRoundRectAlpha(gridBoxX, gridBoxY, gridBoxW, gridBoxH, 12, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.90f);
		g.drawRoundRectThickness(gridBoxX - 1, gridBoxY - 1, gridBoxW + 2, gridBoxH + 2, 14, 14, 1f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRectThickness(gridBoxX, gridBoxY, gridBoxW, gridBoxH, 12, 12, 1f);

		scrMain.setStyle(rows, indexSize, xstart, ystart, zoneCol * indexSize + 2, num3 * indexSize, true, 6);
		scrMain.height = num3 * indexSize + 2;
		scrMain.setClip(g);
		int num4 = 0;
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < zoneCol; j++)
			{
				int cellX = xstart + j * indexSize + 1;
				int cellY = ystart + i * indexSize + 1;
				int cellW = indexSize - 2;
				int cellH = indexSize - 2;
				bool isSel = (indexSelect >= 0 && i == num && j == num2);
				bool hasZone = (num4 < zones.Length);

				// Ô khu vực bo nhẹ radius = 3px (arc = 6) chuẩn OCD
				g.fillRoundRectAlpha(cellX, cellY, cellW, cellH, 6,
					isSel ? Paint.OBSIDIAN_CARD_ACTIVE : (hasZone ? Paint.OBSIDIAN_HEADER_BG : Paint.OBSIDIAN_SLOT_BG), 0.95f);
				g.setColor(isSel ? Paint.OBSIDIAN_GOLD_BRIGHT : (hasZone ? 0x7A6640 : 0x2A3348));
				g.drawRoundRectThickness(cellX, cellY, cellW, cellH, 6, 6, isSel ? 1.4f : 1f);

				if (hasZone)
				{
					mFont zFont = (zones[num4] >= 20) ? mFont.tahoma_7b_red
						: ((zones[num4] >= 15) ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_white);
					zFont.drawStringVCenter(g, string.Empty + num4, cellX + cellW / 2, cellY, cellH, mFont.CENTER);
					num4++;
				}
			}
		}
	}
}
