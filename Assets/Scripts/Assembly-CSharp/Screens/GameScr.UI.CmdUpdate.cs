using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void updateCommandForUI()
	{
		left = (center = null);
		if (isPaintClanList)
		{
			 ClanList.updateButtons();
		}
		if (isPaintHoatDong)
		{
			HoatDong.syncCommandBar();
			return;
		}
		if (isPaintDameLog)
		{
			DameLogScr.syncCommandBar();
			return;
		}
		if (isPaintFlySwordUi)
		{
			FlySwordUi.syncCommandBar();
			return;
		}
		if (isPaintPhucLoi)
		{
			return;
		}
		if (indexSelect < 0)
		{
			return;
		}
		if (isPaintAuto)
		{
			right = null;
			if (indexTitle == 1 && !GameCanvas.isTouch)
			{
				left = new Command(mResources.SELECT, 1510);
			}
			return;
		}
		if (isPaintLuckySpin)
		{
			if (indexTitle == 1)
			{
				left = new Command(mResources.SELECT, 1506);
				center = new Command(string.Empty, 1507);
			}
			return;
		}
		if (isPaintEliteShop)
		{
			if (indexMenu != 0)
			{
				return;
			}
			Item item = getItemFocus(35);
			if (item != null)
			{
				left = cmdEliteShopBuy;
				if (!hasLiveItemInfoPane())
				{
					center = cmdEliteShopView;
				}
				else
				{
					actView(35);
				}
			}
			return;
		}
		if (isPaintStore)
		{
			if (indexMenu == 52)
			{
				Item item2 = getItemFocus(32);
				if (item2 != null)
				{
					left = cmdStoreFashionBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdStoreFashionView;
					}
					else
					{
						actView(32);
					}
				}
			}
			else if (indexMenu == 0)
			{
				Item item3 = getItemFocus(14);
				if (item3 != null)
				{
					left = cmdStoreBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdStoreView;
					}
					else
					{
						actView(14);
					}
				}
			}
			else if (indexMenu == 1)
			{
				Item item4 = getItemFocus(15);
				if (item4 != null)
				{
					left = cmdStoreLockBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdStoreLockView;
					}
					else
					{
						actView(15);
					}
				}
			}
			else if (indexMenu == 2)
			{
				Item item5 = getItemFocus(32);
				if (item5 != null)
				{
					left = cmdStoreFashionBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdStoreFashionView;
					}
					else
					{
						actView(32);
					}
				}
			}
			else
			{
				if (indexMenu != 3)
				{
					return;
				}
				Item item6 = getItemFocus(34);
				if (item6 != null)
				{
					left = cmdClanStoreBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdClanStoreView;
					}
					else
					{
						actView(34);
					}
				}
			}
			return;
		}
		if (isPaintNonNam)
		{
			if (indexMenu == 0)
			{
				Item item7 = getItemFocus(20);
				if (item7 != null)
				{
					left = cmdNonNamBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdNonNamView;
					}
					else
					{
						actView(20);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintNonNu)
		{
			if (indexMenu == 0)
			{
				Item item8 = getItemFocus(21);
				if (item8 != null)
				{
					left = cmdNonNuBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdNonNuView;
					}
					else
					{
						actView(21);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintAoNam)
		{
			if (indexMenu == 0)
			{
				Item item9 = getItemFocus(22);
				if (item9 != null)
				{
					left = cmdAoNamBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdAoNamView;
					}
					else
					{
						actView(22);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintAoNu)
		{
			if (indexMenu == 0)
			{
				Item item10 = getItemFocus(23);
				if (item10 != null)
				{
					left = cmdAoNuBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdAoNuView;
					}
					else
					{
						actView(23);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGangTayNam)
		{
			if (indexMenu == 0)
			{
				Item item11 = getItemFocus(24);
				if (item11 != null)
				{
					left = cmdGangTayNamBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdGangTayNamView;
					}
					else
					{
						actView(24);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGangTayNu)
		{
			if (indexMenu == 0)
			{
				Item item12 = getItemFocus(25);
				if (item12 != null)
				{
					left = cmdGangTayNuBuy;
					if (!hasLiveItemInfoPane())
					{
						center = cmdGangTayNuView;
					}
					else
					{
						actView(25);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintQuanNam)
		{
			if (indexMenu == 0)
			{
				Item item13 = getItemFocus(26);
				if (item13 != null)
				{
					left = new Command(mResources.BUY, 11092, item13);
					if (!hasLiveItemInfoPane())
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11088, item13);
					}
					else
					{
						updateItemInfo(26, item13);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintQuanNu)
		{
			if (indexMenu == 0)
			{
				Item item14 = getItemFocus(27);
				if (item14 != null)
				{
					left = new Command(mResources.BUY, 11092, item14);
					if (!hasLiveItemInfoPane())
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11089);
					}
					else
					{
						updateItemInfo(27, item14);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGiayNam)
		{
			if (indexMenu == 0)
			{
				Item item15 = getItemFocus(28);
				if (item15 != null)
				{
					left = new Command(mResources.BUY, 11092, item15);
					if (!hasLiveItemInfoPane())
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11090);
					}
					else
					{
						updateItemInfo(28, item15);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGiayNu)
		{
			if (indexMenu == 0)
			{
				Item item16 = getItemFocus(29);
				if (item16 != null)
				{
					left = new Command(mResources.BUY, 11092, item16);
					if (!hasLiveItemInfoPane())
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11091);
					}
					else
					{
						updateItemInfo(29, item16);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintLien)
		{
			if (indexMenu == 0)
			{
				Item item17 = getItemFocus(16);
				if (item17 != null)
				{
					left = new Command(mResources.BUY, 11092, item17);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(16, item17);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110923);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintNhan)
		{
			if (indexMenu == 0)
			{
				Item item18 = getItemFocus(17);
				if (item18 != null)
				{
					left = new Command(mResources.BUY, 11092, item18);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(17, item18);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110924);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintNgocBoi)
		{
			if (indexMenu == 0)
			{
				Item item19 = getItemFocus(18);
				if (item19 != null)
				{
					left = new Command(mResources.BUY, 11092, item19);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(18, item19);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110925);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintPhu)
		{
			if (indexMenu == 0)
			{
				Item item20 = getItemFocus(19);
				if (item20 != null)
				{
					left = new Command(mResources.BUY, 11092, item20);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(19, item20);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110926);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintWeapon)
		{
			if (indexMenu == 0)
			{
				Item item21 = getItemFocus(2);
				if (item21 != null)
				{
					left = new Command(mResources.BUY, 11092, item21);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(2, item21);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11093);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintStack)
		{
			if (indexMenu == 0)
			{
				Item item22 = getItemFocus(6);
				if (item22 != null)
				{
					left = new Command(mResources.BUY, 11092, item22);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(6, item22);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11094);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintStackLock)
		{
			if (indexMenu == 0)
			{
				Item item23 = getItemFocus(7);
				if (item23 != null)
				{
					left = new Command(mResources.BUY, 11092, item23);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(7, item23);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11095);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintGrocery)
		{
			if (indexMenu == 0)
			{
				Item item24 = getItemFocus(8);
				if (item24 != null)
				{
					left = new Command(mResources.BUY, 11092, item24);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(8, item24);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11096);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintGroceryLock)
		{
			if (indexMenu == 0)
			{
				Item item25 = getItemFocus(9);
				if (item25 != null)
				{
					left = new Command(mResources.BUY, 11092, item25);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(9, item25);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11097);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintUpGrade)
		{
			if (AutoUpgrade.isRunning)
			{
				left = new Command("Dừng Auto", 111025);
				center = null;
				return;
			}
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (itemUpGrade != null)
					{
						if (indexSelect == 0)
						{
							left = new Command(mResources.SELECT, 11098);
							if (hasLiveItemInfoPane())
							{
								isViewNext = false;
								updateItemInfo(3, itemUpGrade);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11099);
							}
						}
						else if (indexSelect == 1 && !itemUpGrade.isUpMax())
						{
							if (hasLiveItemInfoPane())
							{
								isViewNext = true;
								updateItemInfo(3, itemUpGrade);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110991);
							}
						}
					}
					else
					{
						isPaintItemInfo = false;
					}
				}
				else if (indexTitle == 2)
				{
					Item item26 = getItemFocus(10);
					isViewNext = false;
					if (item26 != null)
					{
						left = new Command(mResources.SELECT, 11100);
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(3, item26);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11101);
						}
					}
					else
					{
						left = null;
						isPaintItemInfo = false;
						if (itemUpGrade != null)
						{
							for (int i = 0; i < arrItemUpGrade.Length; i++)
							{
								if (arrItemUpGrade[i] != null)
								{
									left = new Command(mResources.BEGIN, 110981);
									break;
								}
							}
						}
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					left = new Command(mResources.SELECT, 11102);
				}
				else
				{
					left = null;
				}
			}
		}
		else if (isPaintConvert)
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (indexSelect == 0)
					{
						if (arrItemConvert[0] != null)
						{
							left = new Command(mResources.SELECT, 14013);
							if (hasLiveItemInfoPane())
							{
								updateItemInfo(3, arrItemConvert[indexSelect]);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14016);
							}
						}
					}
					else if (indexSelect == 1)
					{
						if (arrItemConvert[1] != null)
						{
							left = new Command(mResources.SELECT, 14013);
							if (hasLiveItemInfoPane())
							{
								updateItemInfo(3, arrItemConvert[indexSelect]);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14016);
							}
						}
					}
					else
					{
						isPaintItemInfo = false;
					}
				}
				else if (indexTitle == 2)
				{
					Item item27 = null;
					int num = indexSelect + 2;
					if (num <= arrItemConvert.Length - 1)
					{
						item27 = arrItemConvert[num];
					}
					if (item27 != null)
					{
						left = new Command(mResources.MOVEOUT, 140151);
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(3, item27);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 140161);
						}
					}
					else
					{
						left = new Command(mResources.BEGIN, 140131);
						for (int j = 0; j < arrItemConvert.Length; j++)
						{
							if (arrItemConvert[j] == null)
							{
								left = null;
								break;
							}
						}
						isPaintItemInfo = false;
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					left = new Command(mResources.SELECT, 14012);
				}
				else
				{
					left = null;
				}
			}
		}
		else if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 2)
				{
					tfText.isFocus = true;
					right = tfText.cmdClear;
				}
				else
				{
					tfText.isFocus = false;
					right = cmdCloseAll;
				}
				long num2 = 0L;
				try
				{
					string rawPrice = (tfText.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
					long.TryParse(rawPrice, out num2);
				}
				catch (Exception)
				{
				}
				if (itemSell != null && num2 > 0L && num2 <= 1000000000000L && Char.getMyChar().xu >= 5000L)
				{
					left = new Command(mResources.SALE, 15002);
				}
				if (indexTitle == 1 && itemSell != null)
				{
					left = new Command(mResources.SELECT, 1500);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(3, itemSell);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1501);
					}
				}
			}
			else if (indexMenu == 1)
			{
				right = cmdCloseAll;
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					left = new Command(mResources.SELECT, 1503);
				}
				else
				{
					left = null;
					isPaintItemInfo = false;
				}
			}
		}
		else
		{
			if (isPaintAuctionBuy)
			{
				if (indexTitle != 1 || arrItemStands == null || indexSelect < 0 || indexSelect >= arrItemStands.Length)
				{
					return;
				}
				ItemStands itemStands = arrItemStands[indexSelect];
				if (itemStands != null)
				{
					left = new Command(mResources.SELECT, 1504);
					if (hasLiveItemInfoPane())
					{
						actionPerform(1505, null);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1505);
					}
				}
				return;
			}
			if (isPaintSplit)
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						if (itemSplit != null && itemSplit.upgrade > 0)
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
						Item item28 = arrItemSplit[indexSelect];
						if (item28 != null)
						{
							if (hasLiveItemInfoPane())
							{
								updateItemInfo(3, item28);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item28);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (itemSplit != null && itemSplit.upgrade > 0)
						{
							left = new Command(mResources.BEGIN, 11105);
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
							Item item29 = arrItemSplit[indexSelect];
							if (item29 != null)
							{
								if (hasLiveItemInfoPane())
								{
									updateItemInfo(3, item29);
								}
								else
								{
									center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item29);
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
						if (itemSplit != null && itemSplit.upgrade > 11)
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
						Item item30 = arrItemSplit[indexSelect];
						if (item30 != null)
						{
							if (hasLiveItemInfoPane())
							{
								updateItemInfo(3, item30);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item30);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (itemSplit != null && itemSplit.upgrade > 11)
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
			else if (isPaintUpPearl)
			{
				if (indexMenu == 0)
				{
					int num3 = 0;
					for (int k = 0; k < arrItemUpPeal.Length; k++)
					{
						if (arrItemUpPeal[k] != null)
						{
							num3++;
							if (num3 >= 2)
							{
								break;
							}
						}
					}
					Item item31 = getItemFocus(11);
					if (item31 != null)
					{
						if (num3 >= 2)
						{
							left = new Command(mResources.SELECT, 11107);
						}
						else
						{
							left = new Command(mResources.MOVEOUT, 111071);
						}
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(3, item31);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11108);
						}
					}
					else
					{
						isPaintItemInfo = false;
						if (num3 >= 2)
						{
							left = new Command(mResources.BEGIN, 11062);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.SELECT, 11109);
					}
					else
					{
						isPaintItemInfo = false;
						left = null;
					}
				}
			}
			else if (isPaintLuyenThach)
			{
				if (indexMenu == 0)
				{
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					for (int l = 0; l < arrItemUpPeal.Length; l++)
					{
						Item item32 = arrItemUpPeal[l];
						if (item32 != null)
						{
							if (item32.template.id == 455)
							{
								num4++;
							}
							else if (item32.template.id == 456)
							{
								num5++;
							}
							else if (item32.template.type == 26)
							{
								num7 = item32.template.id;
								num6++;
							}
						}
						if (num4 >= 9 || num5 >= 9 || (num7 == 10 && num4 >= 3) || (num7 == 11 && num5 >= 3))
						{
							break;
						}
					}
					Item item33 = getItemFocus(43);
					if (item33 != null)
					{
						if (num4 == 9 || num5 == 9 || (num7 == 10 && num4 == 3 && num6 == 1) || (num7 == 11 && num5 == 3 && num6 == 1))
						{
							left = new Command(mResources.SELECT, 1601);
						}
						else
						{
							left = new Command(mResources.MOVEOUT, 111071);
						}
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(43, item33);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1602);
						}
					}
					else
					{
						isPaintItemInfo = false;
						if (num4 >= 9 || num5 >= 9 || (num7 >= 10 && (num4 >= 3 || num5 >= 3)))
						{
							left = new Command(mResources.BEGIN, 1600);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.SELECT, 1603);
					}
					else
					{
						isPaintItemInfo = false;
						left = null;
					}
				}
			}
			else if (isPaintTrade)
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						Item item34 = arrItemTradeMe[indexSelect];
						if (item34 != null)
						{
							if (typeTrade == 0)
							{
								left = cmdTradeSelectInList;
							}
							else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
							{
								left = cmdTradeAccept;
							}
							if (hasLiveItemInfoPane())
							{
								Item item35 = arrItemTradeMe[indexSelect];
								updateItemInfo(3, item35);
							}
							else
							{
								center = cmdTradeViewItemInfo;
							}
						}
						else
						{
							isPaintItemInfo = false;
							if (typeTrade == 0)
							{
								left = cmdTradeLock;
							}
							else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
							{
								left = cmdTradeAccept;
							}
						}
					}
					if (indexTitle == 2)
					{
						Item item36 = arrItemTradeOrder[indexSelect];
						if (item36 != null)
						{
							if (hasLiveItemInfoPane())
							{
								Item item37 = arrItemTradeOrder[indexSelect];
								updateItemInfo(30, item37);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11110);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
					}
				}
				else if (indexMenu == 1 && typeTrade == 0)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = cmdTradeSelectInBag;
					}
					else
					{
						left = cmdTradeSendMoney;
					}
				}
			}
			else if (isPaintBox)
			{
				if (indexMenu == 0)
				{
					Item item38 = getItemFocus(4);
					if (item38 != null)
					{
						string gETOUT = mResources.GETOUT;
						if (!svTitle.Equals(string.Empty))
						{
							gETOUT = svAction;
						}
						left = new Command(gETOUT, 111101);
						if (hasLiveItemInfoPane())
						{
							updateItemInfo(4, item38);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11111);
						}
					}
					else if (svTitle.Equals(string.Empty))
					{
						left = new Command(mResources.SORT, 11112);
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.GETIN, 11113);
					}
					else
					{
						left = cmdBagSortItem;
					}
				}
			}
			else if (isPaintItemDell)
			{
				if (indexMenu == 0)
				{
					if (indexSelect >= 0 && indexSelect < cfgArrItemDell.Length && cfgArrItemDell[indexSelect] > 0)
					{
						left = new Command(mResources.DELETE, 1234568);
					}
					else
					{
						left = new Command(mResources.SORT, 1234578);
					}
				}
				else if (indexMenu == 1)
				{
					if (indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length && Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.ADDNEW, 1234567);
					}
					else
					{
						left = cmdBagSortItem;
					}
				}
			}
			else if (isPaintLuyenNgoc)
			{
				setCMD_luyenngoc();
			}
			else if (isPaintKhamNgoc)
			{
				setCMD_khamngoc();
			}
			else if (isPaintGiaoDo)
			{
				setCMD_giaodo();
			}
			else if (isPaintGotNgoc || isPaintThaoNgoc)
			{
				setCMD_gotngoc();
			}
		}
		if (isPaintUI() && !isPaintItemDell && indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
		{
			if (hasLiveItemInfoPane())
			{
				updateItemInfo(3, Char.getMyChar().arrItemBag[indexSelect]);
			}
			else
			{
				center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11114);
			}
		}
	}
}
