using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void actionBuy(Item item)
	{
		Command ok = new Command(mResources.ACCEPT, 11055, item);
		GameCanvas.inputDlg.show(mResources.INPUT_QUANTITY, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void actionSale(Item item)
	{
		GameCanvas.inputDlg.tfInput.getText();
		if (item.quantity > 1)
		{
			Command ok = new Command(mResources.ACCEPT, 110562, item);
			GameCanvas.inputDlg.show(mResources.INPUT_QUANTITY, ok, TField.INPUT_TYPE_NUMERIC);
		}
		else
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMSALEITEM, new Command(mResources.YES, 11061, item), new Command(mResources.NO, 1));
		}
	}

	public void actionCoinOut()
	{
		Command ok = new Command(mResources.ACCEPT, 11042);
		GameCanvas.inputDlg.show(mResources.INPUT_COIN, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void actionCoinTrade()
	{
		Command ok = new Command(mResources.ACCEPT, 110361);
		GameCanvas.inputDlg.show(mResources.INPUT_COIN, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void actionCoinIn()
	{
		Command ok = new Command(mResources.ACCEPT, 11043);
		GameCanvas.inputDlg.show(mResources.INPUT_COIN, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void updateKeyBuyItemUI()
	{
		if (GameCanvas.currentDialog != null || !isPaintUI())
		{
			return;
		}
		if (indexTitle == 0)
		{
			updateKeyBuyItemUITitle();
		}
		else if (indexTitle >= 1)
		{
			if (isPaintItemInfo && !hasLiveItemInfoPane())
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexRow--;
					if (indexRow < 0)
					{
						indexRow = indexRowMax - 1;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
			}
			else
			{
				if (isPaintAuto)
				{
					if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexRow--;
						if (indexRow < 0)
						{
							indexRow = indexRowMax;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						int num = ((_autoTabIndex == 2) ? (indexRow + 4) : indexRow);
						if (num == 0)
						{
							Char.aHpValue -= 10;
							if (Char.aHpValue < 10)
							{
								Char.aHpValue = 10;
							}
						}
						else if (num == 1)
						{
							Char.aMpValue -= 10;
							if (Char.aMpValue < 10)
							{
								Char.aMpValue = 10;
							}
						}
						else if (num == 2)
						{
							Char.aFoodValue -= 10;
							if (Char.aFoodValue <= 0)
							{
								Char.aFoodValue = 1;
							}
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						int num = ((_autoTabIndex == 2) ? (indexRow + 4) : indexRow);
						if (num == 0)
						{
							Char.aHpValue += 10;
							if (Char.aHpValue > 90)
							{
								Char.aHpValue = 90;
							}
						}
						else if (num == 1)
						{
							Char.aMpValue += 10;
							if (Char.aMpValue > 90)
							{
								Char.aMpValue = 90;
							}
						}
						else if (num == 2)
						{
							if (Char.aFoodValue == 1)
							{
								Char.aFoodValue = 10;
							}
							else
							{
								Char.aFoodValue += 10;
								if (Char.aFoodValue > 70)
								{
									Char.aFoodValue = 70;
								}
							}
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexRow++;
						if (indexRow > indexRowMax)
						{
							indexRow = 0;
						}
					}
				}
				if (!GameCanvas.isTouch)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
				}
				else if (isPaintTrade && indexMenu == 0)
				{
					int num = 12;
					if (indexTitle == 1)
					{
						if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
						{
							indexSelect--;
							if (indexSelect < 0)
							{
								indexSelect = num - 1;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
						{
							if (indexSelect == 2)
							{
								indexTitle = 2;
								indexSelect = 0;
							}
							else if (indexSelect == 5)
							{
								indexTitle = 2;
								indexSelect = 3;
							}
							else if (indexSelect == 8)
							{
								indexTitle = 2;
								indexSelect = 6;
							}
							else if (indexSelect == 11)
							{
								indexTitle = 2;
								indexSelect = 9;
							}
							else if (indexSelect == 14)
							{
								indexTitle = 2;
								indexSelect = 12;
							}
							else
							{
								indexSelect++;
								if (indexSelect >= num)
								{
									indexSelect = 0;
								}
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
						{
							if (indexSelect + 3 <= num - 1)
							{
								indexSelect += 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
						{
							if (indexSelect >= 0 && indexSelect < 3)
							{
								indexTitle = 0;
								indexSelect = 0;
							}
							else if (indexSelect - 3 >= 0)
							{
								indexSelect -= 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
					}
					else if (indexTitle == 2)
					{
						if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
						{
							if (indexSelect == 0)
							{
								indexTitle = 1;
								indexSelect = 2;
							}
							else if (indexSelect == 3)
							{
								indexTitle = 1;
								indexSelect = 5;
							}
							else if (indexSelect == 6)
							{
								indexTitle = 1;
								indexSelect = 8;
							}
							else if (indexSelect == 9)
							{
								indexTitle = 1;
								indexSelect = 11;
							}
							else if (indexSelect == 12)
							{
								indexTitle = 1;
								indexSelect = 14;
							}
							else
							{
								indexSelect--;
								if (indexSelect < 0)
								{
									indexSelect = num - 1;
								}
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
						{
							indexSelect++;
							if (indexSelect >= num)
							{
								indexSelect = 0;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
						{
							if (indexSelect + 3 <= num - 1)
							{
								indexSelect += 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
						{
							if (indexSelect >= 0 && indexSelect < 3)
							{
								indexTitle = 0;
								indexSelect = 0;
							}
							else if (indexSelect - 3 >= 0)
							{
								indexSelect -= 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
					}
					if (!GameCanvas.isTouch)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
					}
				}
				else if (isPaintLuckySpin)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 8;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						indexSelect++;
						if (indexSelect > 8)
						{
							indexSelect = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						if (indexSelect + 3 < 9)
						{
							indexSelect += 3;
						}
					}
					else if ((GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24]) && indexSelect - 3 >= 0)
					{
						indexSelect -= 3;
					}
					if (!GameCanvas.isTouch)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
					}
				}
				else if (isPaintAuctionSale && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle--;
						if (indexTitle < 0)
						{
							indexTitle = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle++;
						if (indexTitle > 2)
						{
							indexTitle = 2;
						}
					}
					updateCommandForUI();
				}
				else if (isPaintAuctionBuy)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						if (arrItemStands != null)
						{
							indexSelect -= 5;
							if (indexSelect < 0)
							{
								indexSelect = arrItemStands.Length - 1;
							}
							scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
							updateCommandForUI();
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						if (arrItemStands != null)
						{
							indexSelect += 5;
							if (indexSelect >= arrItemStands.Length)
							{
								indexSelect = 0;
							}
							scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
							updateCommandForUI();
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						if (arrItemStands != null)
						{
							indexSelect++;
							if (indexSelect >= arrItemStands.Length)
							{
								indexSelect = 0;
							}
							scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
							updateCommandForUI();
						}
					}
					else if ((GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24]) && arrItemStands != null)
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexTitle = 0;
						}
						scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
						updateCommandForUI();
					}
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
				}
				else if ((isPaintGiaoDo || isPaintKhamNgoc || isPaintUpGrade || isPaintConvert) && indexTitle == 1 && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 1;
						}
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						indexSelect++;
						if (indexSelect > 1)
						{
							indexSelect = 0;
						}
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle = 2;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle = 0;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					if (!GameCanvas.isTouch)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
					}
				}
				else if ((isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc) && indexTitle == 1 && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle = 2;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle = 0;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
				}
				else if ((isPaintGotNgoc || isPaintThaoNgoc) && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle--;
						if (indexTitle < 0)
						{
							indexTitle = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle++;
						if (indexTitle > 1)
						{
							indexTitle = 1;
						}
					}
					updateCommandForUI();
				}
				int maxIndexForCurrentStore = getMaxIndexForCurrentStore();
				if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = maxIndexForCurrentStore - 1;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
				{
					indexSelect++;
					if (indexSelect >= maxIndexForCurrentStore)
					{
						indexSelect = 0;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					if (indexSelect + columns <= maxIndexForCurrentStore - 1)
					{
						indexSelect += columns;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					if (indexSelect >= 0 && indexSelect < columns)
					{
						indexTitle = 0;
						indexSelect = 0;
						if ((isPaintKhamNgoc || isPaintUpGrade || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintConvert || isPaintLuyenNgoc) && indexMenu == 0)
						{
							indexTitle = 1;
						}
					}
					else if (indexSelect - columns >= 0)
					{
						indexSelect -= columns;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
			}
		}
		if (GameCanvas.isTouch)
		{
			updateKeyBuyItemUITouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private int getMaxIndexForCurrentStore()
	{
		int num = 0;
		try
		{
			if (isPaintEliteShop)
			{
				num = ((arrItemElites.Length % columns != 0) ? ((arrItemElites.Length / columns + 1) * columns) : arrItemElites.Length);
			}
			else if (isPaintStore)
			{
				if (indexMenu == 0)
				{
					num = ((arrItemStore.Length % columns != 0) ? ((arrItemStore.Length / columns + 1) * columns) : arrItemStore.Length);
				}
				else if (indexMenu == 1)
				{
					num = ((arrItemBook.Length % columns != 0) ? ((arrItemBook.Length / columns + 1) * columns) : arrItemBook.Length);
				}
				else if (indexMenu == 2)
				{
					num = ((arrItemFashion.Length % columns != 0) ? ((arrItemFashion.Length / columns + 1) * columns) : arrItemFashion.Length);
				}
				else if (indexMenu == 52)
				{
					num = ((arrItemFashion.Length % columns != 0) ? ((arrItemFashion.Length / columns + 1) * columns) : arrItemFashion.Length);
				}
			}
			else if (isPaintNonNam)
			{
				num = ((arrItemNonNam.Length % columns != 0) ? ((arrItemNonNam.Length / columns + 1) * columns) : arrItemNonNam.Length);
			}
			else if (isPaintNonNu)
			{
				num = ((arrItemNonNu.Length % columns != 0) ? ((arrItemNonNu.Length / columns + 1) * columns) : arrItemNonNu.Length);
			}
			else if (isPaintAoNam)
			{
				num = ((arrItemAoNam.Length % columns != 0) ? ((arrItemAoNam.Length / columns + 1) * columns) : arrItemAoNam.Length);
			}
			else if (isPaintAoNu)
			{
				num = ((arrItemAoNu.Length % columns != 0) ? ((arrItemAoNu.Length / columns + 1) * columns) : arrItemAoNu.Length);
			}
			else if (isPaintGangTayNam)
			{
				num = ((arrItemGangTayNam.Length % columns != 0) ? ((arrItemGangTayNam.Length / columns + 1) * columns) : arrItemGangTayNam.Length);
			}
			else if (isPaintGangTayNu)
			{
				num = ((arrItemGangTayNu.Length % columns != 0) ? ((arrItemGangTayNu.Length / columns + 1) * columns) : arrItemGangTayNu.Length);
			}
			else if (isPaintQuanNam)
			{
				num = ((arrItemQuanNam.Length % columns != 0) ? ((arrItemQuanNam.Length / columns + 1) * columns) : arrItemQuanNam.Length);
			}
			else if (isPaintQuanNu)
			{
				num = ((arrItemQuanNu.Length % columns != 0) ? ((arrItemQuanNu.Length / columns + 1) * columns) : arrItemQuanNu.Length);
			}
			else if (isPaintGiayNam)
			{
				num = ((arrItemGiayNam.Length % columns != 0) ? ((arrItemGiayNam.Length / columns + 1) * columns) : arrItemGiayNam.Length);
			}
			else if (isPaintGiayNu)
			{
				num = ((arrItemGiayNu.Length % columns != 0) ? ((arrItemGiayNu.Length / columns + 1) * columns) : arrItemGiayNu.Length);
			}
			else if (isPaintLien)
			{
				num = ((arrItemLien.Length % columns != 0) ? ((arrItemLien.Length / columns + 1) * columns) : arrItemLien.Length);
			}
			else if (isPaintNhan)
			{
				num = ((arrItemNhan.Length % columns != 0) ? ((arrItemNhan.Length / columns + 1) * columns) : arrItemNhan.Length);
			}
			else if (isPaintNgocBoi)
			{
				num = ((arrItemNgocBoi.Length % columns != 0) ? ((arrItemNgocBoi.Length / columns + 1) * columns) : arrItemNgocBoi.Length);
			}
			else if (isPaintPhu)
			{
				num = ((arrItemPhu.Length % columns != 0) ? ((arrItemPhu.Length / columns + 1) * columns) : arrItemPhu.Length);
			}
			else if (isPaintWeapon)
			{
				num = ((arrItemWeapon.Length % columns != 0) ? ((arrItemWeapon.Length / columns + 1) * columns) : arrItemWeapon.Length);
			}
			else if (isPaintStack)
			{
				num = ((arrItemStack.Length % columns != 0) ? ((arrItemStack.Length / columns + 1) * columns) : arrItemStack.Length);
			}
			else if (isPaintStackLock)
			{
				num = ((arrItemStackLock.Length % columns != 0) ? ((arrItemStackLock.Length / columns + 1) * columns) : arrItemStackLock.Length);
			}
			else if (isPaintGrocery)
			{
				num = ((arrItemGrocery.Length % columns != 0) ? ((arrItemGrocery.Length / columns + 1) * columns) : arrItemGrocery.Length);
			}
			else if (isPaintGroceryLock)
			{
				num = ((arrItemGroceryLock.Length % columns != 0) ? ((arrItemGroceryLock.Length / columns + 1) * columns) : arrItemGroceryLock.Length);
			}
			if (isPaintBox)
			{
				num = Char.getMyChar().arrItemBox.Length;
			}
			if (isPaintItemDell)
			{
				num = cfgArrItemDell.Length;
			}
			if (indexMenu == 1 && !isPaintStore)
			{
				num = Char.getMyChar().arrItemBag.Length;
			}
		}
		catch (Exception ex)
		{
			Out.println(" loi tai getMaxIndex  " + ex.ToString());
		}
		if ((isPaintUpPearl || isPaintLuyenThach || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc) && indexMenu == 0)
		{
			num = 24;
		}
		else if ((isPaintKhamNgoc || isPaintUpGrade || isPaintConvert) && indexMenu == 0)
		{
			num = 18;
		}
		else if (num < 30)
		{
			num = 30;
		}
		return num;
	}

	private void getCurrentStoreData()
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
		else if (indexMenu == 3)
		{
			Service.gI().requestItem(34);
		}
		else if (indexMenu == 52)
		{
			Service.gI().requestItem(32);
		}
	}

	private void updateKeyBuyItemUITouch()
	{
		if (GameCanvas.menu.showMenu || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX, popupY, popupW, Hitem) && (!isPaintItemInfo || GameCanvas.w >= 320 || hasLiveItemInfoPane()) && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(gW2 - 80, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu--;
				updateCommandForUI();
				Sound.play(Sound.MBClick, 0.5f);
			}
			if (GameCanvas.isPointerHoldIn(gW2 + 10, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu++;
				updateCommandForUI();
				Sound.play(Sound.MBClick, 0.5f);
			}
			indexTitle = 0;
			if (!isPaintUI())
			{
				if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
			}
			else
			{
				if (isPaintStore)
				{
					if (indexMenu < 0)
					{
						indexMenu = mResources.TITLESTORE.Length - 1;
					}
					else if (indexMenu > mResources.TITLESTORE.Length - 1)
					{
						indexMenu = 0;
					}
					getCurrentStoreData();
				}
				else if (isPaintAuctionBuy)
				{
					if (indexMenu < 0)
					{
						indexMenu = mResources.MENUSTANDS.Length - 1;
					}
					else if (indexMenu > mResources.MENUSTANDS.Length - 1)
					{
						indexMenu = 0;
					}
					arrItemStands = null;
					Service.gI().menu(0, 28, 0, indexMenu);
					indexSelect = -1;
				}
				else if (isPaintEliteShop || isPaintAuto)
				{
					indexMenu = 0;
				}
				else if (indexMenu < 0)
				{
					indexMenu = 1;
				}
				else if (indexMenu > 1)
				{
					indexMenu = 0;
				}
				if (isPaintEliteShop)
				{
					indexMenu = 0;
				}
			}
			isPaintItemInfo = false;
			scrMain.clear();
			scrInfo.clear();
			if (GameCanvas.isPortraitUI())
			{
				setPopupSize(FRAME_L_W, FRAME_L_H);
			}
		}
		if (isPaintItemInfo)
		{
			ScrollResult scrollResult = scrInfo.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
			if (!hasLiveItemInfoPane())
			{
				if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick && !GameCanvas.isPointerHoldIn(inforX, inforY, inforW, inforH))
				{
					doCloseItemInfo();
				}
				return;
			}
		}
		if (isPaintAuto)
		{
			if (GameCanvas.keyPressedz[13])
			{
				GameCanvas.keyPressedz[13] = false;
				resetButton();
				return;
			}
			bool isRealClick = GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease;
			if (GameCanvas.isTouch && isRealClick && Paint.isHoldCloseButtonX(popupX, popupY, popupW))
			{
				Sound.play(Sound.MBClick, 0.5f);
				resetButton();
				GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
				return;
			}
			ScrollResult srAuto = null;
			if (GameCanvas.isTouch)
			{
				srAuto = scrMain.updateKey();
			}
			else
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					if (indexRow == 0)
					{
						indexTitle--;
						indexRow = -1;
					}
					else
					{
						indexRow--;
					}
					scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				}
			}

			if (GameCanvas.isTouch && isRealClick)
			{
				int tab = getSimpleTabIndexAt(AUTO_UI_TABS, popupX, popupW, popupY + 6, _autoTabW, _autoTabH, _autoTabGap, GameCanvas.px, GameCanvas.py);
				if (tab >= 0)
				{
					if (_autoTabIndex != tab)
					{
						_autoTabIndex = tab;
						Sound.play(Sound.MBClick, 0.5f);
						indexRow = 0;
						scrMain.clear();
						updateCommandForUI();
					}
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}

			if (GameCanvas.isTouch && GameCanvas.isPortraitUI())
			{
				int pBoxX = popupX + 7;
				int pBoxY = popupY + 32;
				int pBoxW = popupW - 14;
				int pBoxH = popupH - 53;
				if (srAuto != null && srAuto.isFinish && !scrMain.isDownWhenRunning
					&& GameCanvas.px >= pBoxX && GameCanvas.px <= pBoxX + pBoxW
					&& GameCanvas.py >= pBoxY && GameCanvas.py <= pBoxY + pBoxH)
				{
					int lx = pBoxX + 8;
					int rightEdge = pBoxX + pBoxW - 8;
					int y0 = pBoxY + 6;
					int relY = GameCanvas.py - y0 + scrMain.cmy;
					int row = (relY >= -2) ? (relY / PORTRAIT_AUTO_ROW_STEP) : -1;
					if (_autoTabIndex == 0 && row >= 0 && row < 19)
					{
						if (row == 3 && isGameSpeed && GameCanvas.px >= rightEdge - 36)
						{
							GameCanvas.inputDlg.show("Nhập tốc độ game (1-20, mặc định 8)", new Command(mResources.OK, 15150), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 4 && !Main.isPC && GameCanvas.px >= rightEdge - 46)
						{
							resetButton();
							global::TouchKeyLayout.OpenEditor();
						}
						else if (row == 5)
						{
							LoadSettingFromTab1();
							Sound.play(Sound.MBClick, 0.5f);
						}
						else if (row == 9 && isAutoPK && GameCanvas.px >= rightEdge - 60)
						{
							autoPkMode = (autoPkMode + 1) % 3;
							RMS.saveRMSInt("autoPkMode", autoPkMode);
							int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
							Service.gI().changePk(desiredPk);
							SaveAutoSettings();
						}
						else if (row == 11)
						{
							GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
						}
						else
						{
							switch (row)
							{
							case 0:
								Sound.isSound = !Sound.isSound;
								RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
								GameMidlet.isPlaySound = Sound.isSound;
								Sound.bMuzikDisable = !Sound.isSound;
								if (!Sound.isSound) { Sound.stopAll(); Sound.stopAllBg(); }
								break;
							case 1:
								isNightMode = !isNightMode;
								if (isNightMode)
								{
									GameCanvas.typeBg = 2;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[2];
									GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl1");
									GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun1");
								}
								else
								{
									GameCanvas.typeBg = TileMap.bgID;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[TileMap.bgID];
									if (GameCanvas.typeBg >= 0 && GameCanvas.typeBg <= 1) { GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl0"); GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun0"); }
									else if (GameCanvas.typeBg == 7 || GameCanvas.typeBg == 11 || GameCanvas.typeBg == 12) { GameCanvas.imgCloud = ((TileMap.mapID == 20) ? null : GameCanvas.loadImage("/bg/cl0")); GameCanvas.imgSun = null; }
									else if (GameCanvas.typeBg == 13 || GameCanvas.typeBg == 15) { GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl2"); GameCanvas.imgSun = null; }
									else { GameCanvas.imgCloud = null; GameCanvas.imgSun = null; }
								}
								break;
							case 2:
								GameCanvas.lowGraphic = !GameCanvas.lowGraphic;
								RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
								break;
							case 3:
								isGameSpeed = !isGameSpeed;
								UnityEngine.Time.timeScale = isGameSpeed ? ((gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f)) : 1f;
								break;
							case 4:
								isTouchKey = !isTouchKey;
								RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
								break;
							case 6: isVoicePrivate = !isVoicePrivate; break;
							case 7: isVoicePublic = !isVoicePublic; break;
							case 8: isVoiceWorld = !isVoiceWorld; break;
							case 9:
								isAutoPK = !isAutoPK;
								RMS.saveRMSInt("isAutoPK", isAutoPK ? 1 : 0);
								if (isAutoPK)
								{
									int desiredPk2 = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
									Service.gI().changePk(desiredPk2);
									_autoPkSyncedOnce = true;
								}
								else _autoPkSyncedOnce = false;
								break;
							case 10: nhanvat = !nhanvat; break;
							case 12: isHidePlayer = !isHidePlayer; break;
							case 13: isPaintChatSummary = !isPaintChatSummary; break;
							case 14: isHideWeaponFashion = !isHideWeaponFashion; break;
							case 15: isHideMask = !isHideMask; break;
							case 16: isHideFashion = !isHideFashion; break;
							case 17: doToggleHideMount(); break;
							case 18:
								isHideNotifyBar = !isHideNotifyBar;
								if (isHideNotifyBar) InfoMe.clearDisplay();
								break;
							}
							SaveAutoSettings();
						}
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					if (_autoTabIndex == 1 && row >= 0 && row < 12)
					{
						if (row == 0 && Char.isAHP && GameCanvas.px >= rightEdge - 68 && GameCanvas.px <= rightEdge - 35)
						{
							GameCanvas.inputDlg.show(mResources.AHP_TEXT, new Command(mResources.OK, 1511), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 0 && Char.isAHP && GameCanvas.px >= rightEdge - 34)
						{
							GameCanvas.inputDlg.show(mResources.AMP_TEXT, new Command(mResources.OK, 1512), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 1 && Char.isAFood && GameCanvas.px >= rightEdge - 40)
						{
							MyVector myVector = new MyVector();
							for (int lv = 0; lv < 8; lv++) myVector.addElement(new Command(mResources.ALEVEL[lv], 15130 + lv));
							GameCanvas.menu.startAt(myVector, 0);
							GameCanvas.menu.disableClose = true;
						}
						else if (row == 7 && GameCanvas.px >= rightEdge - 48)
						{
							openAutoUseConfigModal();
							Sound.play(Sound.MBClick, 0.5f);
						}
						else if (row <= 2)
						{
							indexRow = row;
							indexTitle = 1;
							doAutoSelect();
						}
						else
						{
							switch (row)
							{
							case 3: Char.isABuff = !Char.isABuff; break;
							case 4: isAutoManaShield = !isAutoManaShield; break;
							case 5: isAutoBurnAndHide = !isAutoBurnAndHide; break;
							case 6: isAutoClone = !isAutoClone; break;
							case 7: isAutoUseItem = !isAutoUseItem; break;
							case 8: cfgDieMP = !cfgDieMP; break;
							case 9: cfgReMap = !cfgReMap; break;
							case 10: HoiSinhLuong = !HoiSinhLuong; break;
							case 11: cfgChuyenMapHetBoss = !cfgChuyenMapHetBoss; break;
							}
							SaveAutoSettings();
						}
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					if (_autoTabIndex == 2 && row >= 0 && row < 6)
					{
						if (row == 0)
						{
							Char.isANoPick = !Char.isANoPick;
							if (Char.isANoPick) { Char.cfgLootGood = false; Char.cfgLootAll = false; Char.cfgLootById = false; }
							else if (!Char.cfgLootGood && !Char.cfgLootAll && !Char.cfgLootById) Char.cfgLootGood = true;
							SaveAutoSettings();
						}
						else if (row == 1)
						{
							Char.isANoPick = false;
							Char.cfgLootGood = !Char.cfgLootGood;
							if (Char.cfgLootGood) Char.cfgLootAll = false;
							SaveAutoSettings();
						}
						else if (row == 2)
						{
							Char.isANoPick = false;
							Char.cfgLootAll = !Char.cfgLootAll;
							if (Char.cfgLootAll) Char.cfgLootGood = false;
							SaveAutoSettings();
						}
						else if (row == 3)
						{
							if (GameCanvas.px >= rightEdge - 60)
							{
								GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, 15164), TField.INPUT_TYPE_ANY);
								GameCanvas.inputDlg.tfInput.setText(Char.cfgLootItemIds ?? string.Empty);
							}
							else
							{
								Char.isANoPick = false;
								Char.cfgLootById = !Char.cfgLootById;
								SaveAutoSettings();
							}
						}
						else if (row == 4)
						{
							HutVatPham = !HutVatPham;
							SaveAutoSettings();
						}
						else if (row == 5)
						{
							if (GameCanvas.px >= rightEdge - 66)
							{
								right = new Command(mResources.CLOSE, gI(), 11087, null);
								indexMenu = 0;
								isPaintAuto = false;
								isPaintItemDell = true;
								setPopupSize(FRAME_M_W, FRAME_M_H);
							}
							else
							{
								cfgAutoSellItem = !cfgAutoSellItem;
								SaveAutoSettings();
							}
						}
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					if (_autoTabIndex == 3 && row >= 0 && row < 7)
					{
						switch (row)
						{
						case 0: cfgDanhQuai = !cfgDanhQuai; break;
						case 1: cfgTinhAnh = !cfgTinhAnh; break;
						case 2: cfgThuLinh = !cfgThuLinh; break;
						case 3: cfgPriorityBoss = !cfgPriorityBoss; break;
						case 4: cfgPriorityPlayer = !cfgPriorityPlayer; break;
						case 5: cfgDongBang = !cfgDongBang; break;
						case 6: cfgHideSkill = !cfgHideSkill; break;
						}
						SaveAutoSettings();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
				}
				return;
			}

			if (GameCanvas.isTouch && isRealClick)
			{
				int boxX = popupX + 7;
				int boxY = popupY + 32;
				int boxW = popupW - 14;
				int boxH = popupH - 53;
				if (GameCanvas.px < boxX || GameCanvas.px > boxX + boxW || GameCanvas.py < boxY || GameCanvas.py > boxY + boxH)
				{
					return;
				}

				int yBase = popupY + 39;
				if (_autoTabIndex == 0)
				{
					int col1X = popupX + 14;
					int col2X = popupX + popupW / 3 + 6;
					int col3X = popupX + (popupW * 2) / 3 + 4;

					// Kiểm tra các ô thông số / nút phụ trước
					int ySpeed = yBase + 3 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (isGameSpeed && GameCanvas.px >= col1X + 86 && GameCanvas.px <= col1X + 114 && GameCanvas.py >= ySpeed - 1 && GameCanvas.py <= ySpeed + 15)
					{
						GameCanvas.inputDlg.show("Nhập tốc độ game (1-20, mặc định 8)", new Command(mResources.OK, 15150), TField.INPUT_TYPE_NUMERIC);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yJoy = yBase + 4 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (!Main.isPC && GameCanvas.px >= col1X + 90 && GameCanvas.px <= col1X + 128 && GameCanvas.py >= yJoy - 2 && GameCanvas.py <= yJoy + 16)
					{
						resetButton();
						global::TouchKeyLayout.OpenEditor();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yLoad = yBase + 5 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (GameCanvas.px >= col1X && GameCanvas.px <= col1X + 102 && GameCanvas.py >= yLoad - 3 && GameCanvas.py <= yLoad + 18)
					{
						LoadSettingFromTab1();
						Sound.play(Sound.MBClick, 0.5f);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yPk = yBase + 3 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (isAutoPK && GameCanvas.px >= col2X + 60 && GameCanvas.px <= col2X + 112 && GameCanvas.py >= yPk - 2 && GameCanvas.py <= yPk + 15)
					{
						autoPkMode = (autoPkMode + 1) % 3;
						RMS.saveRMSInt("autoPkMode", autoPkMode);
						int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
						Service.gI().changePk(desiredPk);
						SaveAutoSettings();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int ySp = yBase + 5 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (GameCanvas.px >= col2X + 84 && GameCanvas.px <= col2X + 118 && GameCanvas.py >= ySp - 1 && GameCanvas.py <= ySp + 15)
					{
						GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}

					// Kiểm tra click vào từng dòng 3 cột (7 hàng)
					for (int r = 0; r < 7; r++)
					{
						int yy = yBase + r * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						// Cột 1 (hàng 0..4 là checkbox, hàng 5 là LoadSetting đã xử lý trên)
						if (r < 5 && GameCanvas.px >= col1X && GameCanvas.px <= col1X + 84)
						{
							if (r == 0)
							{
								Sound.isSound = !Sound.isSound;
								RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
								GameMidlet.isPlaySound = Sound.isSound;
								Sound.bMuzikDisable = !Sound.isSound;
								if (!Sound.isSound)
								{
									Sound.stopAll();
									Sound.stopAllBg();
								}
							}
							else if (r == 1)
							{
								isNightMode = !isNightMode;
								if (isNightMode)
								{
									GameCanvas.typeBg = 2;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[2];
									GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl1");
									GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun1");
								}
								else
								{
									GameCanvas.typeBg = TileMap.bgID;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[TileMap.bgID];
									if (GameCanvas.typeBg >= 0 && GameCanvas.typeBg <= 1)
									{
										GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl0");
										GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun0");
									}
									else if (GameCanvas.typeBg == 7 || GameCanvas.typeBg == 11 || GameCanvas.typeBg == 12)
									{
										GameCanvas.imgCloud = ((TileMap.mapID == 20) ? null : GameCanvas.loadImage("/bg/cl0"));
										GameCanvas.imgSun = null;
									}
									else if (GameCanvas.typeBg == 13 || GameCanvas.typeBg == 15)
									{
										GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl2");
										GameCanvas.imgSun = null;
									}
									else
									{
										GameCanvas.imgCloud = null;
										GameCanvas.imgSun = null;
									}
								}
							}
							else if (r == 2)
							{
								GameCanvas.lowGraphic = !GameCanvas.lowGraphic;
								RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
							}
							else if (r == 3)
							{
								isGameSpeed = !isGameSpeed;
								UnityEngine.Time.timeScale = isGameSpeed ? ((gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f)) : 1f;
							}
							else if (r == 4)
							{
								isTouchKey = !isTouchKey;
								RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 2
						int col2Max = (r == 3 && isAutoPK) ? (col2X + 58) : (col2X + 84);
						if (r < 6 && GameCanvas.px >= col2X && GameCanvas.px <= col2Max)
						{
							if (r == 0) isVoicePrivate = !isVoicePrivate;
							else if (r == 1) isVoicePublic = !isVoicePublic;
							else if (r == 2) isVoiceWorld = !isVoiceWorld;
							else if (r == 3)
							{
								isAutoPK = !isAutoPK;
								RMS.saveRMSInt("isAutoPK", isAutoPK ? 1 : 0);
								if (isAutoPK)
								{
									int desiredPk2 = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
									Service.gI().changePk(desiredPk2);
									_autoPkSyncedOnce = true;
								}
								else
								{
									_autoPkSyncedOnce = false;
								}
							}
							else if (r == 4) nhanvat = !nhanvat;
							else if (r == 5)
							{
								GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 3: Nhóm Ẩn...
						if (GameCanvas.px >= col3X && GameCanvas.px <= popupX + popupW - 10)
						{
							if (r == 0) isHidePlayer = !isHidePlayer;
							else if (r == 1) isPaintChatSummary = !isPaintChatSummary;
							else if (r == 2) isHideWeaponFashion = !isHideWeaponFashion;
							else if (r == 3) isHideMask = !isHideMask;
							else if (r == 4) isHideFashion = !isHideFashion;
							else if (r == 5) doToggleHideMount();
							else if (r == 6)
							{
								isHideNotifyBar = !isHideNotifyBar;
								if (isHideNotifyBar)
								{
									InfoMe.clearDisplay();
								}
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}

				if (_autoTabIndex == 1)
				{
					int col1X = popupX + 14;
					int col2X = popupX + popupW / 3 + 6;
					int col3X = popupX + (popupW * 2) / 3 - 2;

					for (int i = 0; i < 5; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						// Ô thông số %HP, %MP, thức ăn & nút Chỉnh Auto dùng item
						if (i == 0 && Char.isAHP && GameCanvas.px >= col1X + 74 && GameCanvas.px <= col1X + 102)
						{
							GameCanvas.inputDlg.show(mResources.AHP_TEXT, new Command(mResources.OK, 1511), TField.INPUT_TYPE_NUMERIC);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 0 && Char.isAHP && GameCanvas.px >= col1X + 103 && GameCanvas.px <= col1X + 132)
						{
							GameCanvas.inputDlg.show(mResources.AMP_TEXT, new Command(mResources.OK, 1512), TField.INPUT_TYPE_NUMERIC);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 1 && Char.isAFood && GameCanvas.px >= col1X + 84 && GameCanvas.px <= col1X + 115)
						{
							MyVector myVector = new MyVector();
							for (int lv = 0; lv < 8; lv++)
							{
								myVector.addElement(new Command(mResources.ALEVEL[lv], 15130 + lv));
							}
							GameCanvas.menu.startAt(myVector, 0);
							GameCanvas.menu.disableClose = true;
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 0 && GameCanvas.px >= col3X + 90 && GameCanvas.px <= col3X + 132)
						{
							openAutoUseConfigModal();
							Sound.play(Sound.MBClick, 0.5f);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 1 checkbox (0..2)
						int c1Max = (i == 0) ? (col1X + 73) : (col1X + 83);
						if (i < 3 && GameCanvas.px >= col1X && GameCanvas.px <= c1Max)
						{
							indexRow = i;
							indexTitle = 1;
							doAutoSelect();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 2 checkbox (0..3)
						if (i < 4 && GameCanvas.px >= col2X && GameCanvas.px <= col3X - 6)
						{
							if (i == 0) Char.isABuff = !Char.isABuff;
							else if (i == 1) isAutoManaShield = !isAutoManaShield;
							else if (i == 2) isAutoBurnAndHide = !isAutoBurnAndHide;
							else if (i == 3) isAutoClone = !isAutoClone;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 3 checkbox (0..4)
						int c3Max = (i == 0) ? (col3X + 88) : (popupX + popupW - 10);
						if (GameCanvas.px >= col3X && GameCanvas.px <= c3Max)
						{
							if (i == 0) isAutoUseItem = !isAutoUseItem;
							else if (i == 1) cfgDieMP = !cfgDieMP;
							else if (i == 2) cfgReMap = !cfgReMap;
							else if (i == 3) HoiSinhLuong = !HoiSinhLuong;
							else if (i == 4) cfgChuyenMapHetBoss = !cfgChuyenMapHetBoss;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}

				if (_autoTabIndex == 2)
				{
					int cx = popupX + 17;
					int col2X = popupX + popupW / 2 + 4;
					for (int i = 0; i < 5; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						if (i == 0 && GameCanvas.px >= cx && GameCanvas.px <= cx + 120)
						{
							Char.isANoPick = !Char.isANoPick;
							if (Char.isANoPick)
							{
								Char.cfgLootGood = false;
								Char.cfgLootAll = false;
								Char.cfgLootById = false;
							}
							else if (!Char.cfgLootGood && !Char.cfgLootAll && !Char.cfgLootById)
							{
								Char.cfgLootGood = true;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 1)
						{
							if (GameCanvas.px >= cx && GameCanvas.px <= col2X - 8)
							{
								Char.isANoPick = false;
								Char.cfgLootGood = !Char.cfgLootGood;
								if (Char.cfgLootGood) Char.cfgLootAll = false;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							if (GameCanvas.px >= col2X && GameCanvas.px <= popupX + popupW - 12)
							{
								Char.isANoPick = false;
								Char.cfgLootAll = !Char.cfgLootAll;
								if (Char.cfgLootAll) Char.cfgLootGood = false;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
						if (i == 2)
						{
							if (GameCanvas.px >= cx + 92 && GameCanvas.px <= cx + 150)
							{
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, 15164), TField.INPUT_TYPE_ANY);
								GameCanvas.inputDlg.tfInput.setText(Char.cfgLootItemIds ?? string.Empty);
								return;
							}
							if (GameCanvas.px >= cx && GameCanvas.px <= cx + 90)
							{
								Char.isANoPick = false;
								Char.cfgLootById = !Char.cfgLootById;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
						if (i == 3 && GameCanvas.px >= cx && GameCanvas.px <= cx + 120)
						{
							HutVatPham = !HutVatPham;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 4)
						{
							if (GameCanvas.px >= cx + 92 && GameCanvas.px <= cx + 154)
							{
								right = new Command(mResources.CLOSE, gI(), 11087, null);
								indexMenu = 0;
								isPaintAuto = false;
								isPaintItemDell = true;
								setPopupSize(FRAME_M_W, FRAME_M_H);
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							if (GameCanvas.px >= cx && GameCanvas.px <= cx + 90)
							{
								cfgAutoSellItem = !cfgAutoSellItem;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
					}
					return;
				}

				if (_autoTabIndex == 3)
				{
					int cx = popupX + 17;
					int col2X = popupX + popupW / 2 + 4;
					for (int i = 0; i < 4; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						if (GameCanvas.px >= cx && GameCanvas.px <= col2X - 8)
						{
							if (i == 0) cfgDanhQuai = !cfgDanhQuai;
							else if (i == 1) cfgTinhAnh = !cfgTinhAnh;
							else if (i == 2) cfgThuLinh = !cfgThuLinh;
							else if (i == 3) cfgPriorityBoss = !cfgPriorityBoss;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i < 3 && GameCanvas.px >= col2X && GameCanvas.px <= popupX + popupW - 12)
						{
							if (i == 0) cfgPriorityPlayer = !cfgPriorityPlayer;
							else if (i == 1) cfgDongBang = !cfgDongBang;
							else if (i == 2) cfgHideSkill = !cfgHideSkill;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}
			}
		}
		if (isPaintEliteShop || isPaintStore || isPaintBox || isPaintGrocery || isPaintGroceryLock || isPaintStack || isPaintStackLock || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintWeapon || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu|| isPaintItemDell)
		{
			ScrollResult scrollResult3 = scrMain.updateKey();
			if ((scrollResult3.isFinish || scrollResult3.isDowning) && indexSelect != scrollResult3.selected)
			{
				indexTitle = 1;
				indexSelect = scrollResult3.selected;
				left = (center = null);
				isPaintItemInfo = false;
				if (scrollResult3.isDowning)
				{
					Sound.play(Sound.MBClick, 0.5f);
				}
				updateCommandForUI();
			}
			if (scrollResult3.isFinish && scrollResult3.selected >= 0 && !isPaintBox && !isPaintItemDell)
			{
				int sel = scrollResult3.selected;
				long now = mSystem.currentTimeMillis();
				if (sel == _lastShopTapIndex && indexMenu == _lastShopTapMenu && now - _lastShopTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastShopTapIndex = -1;
					_lastShopTapMenu = -1;
					_lastShopTapMs = 0L;
					indexTitle = 1;
					indexSelect = sel;
					if (isPaintNpcShopWithBagTab() && indexMenu == 1)
					{
						Item bagItem = getItemFocus(3);
						if (bagItem != null)
						{
							if (!bagItem.isdontSale())
							{
								Service.gI().saleItem2(bagItem.indexUI, 1);
								Sound.play(Sound.MBClick, 0.5f);
							}
							else
							{
								InfoMe.addInfo("Vật phẩm này không thể bán!", 20, mFont.tahoma_7_yellow);
							}
						}
					}
					else
					{
						int buyTypeUI = getCurrentNpcShopBuyTypeUI();
						if (buyTypeUI >= 0)
						{
							Item shopItem = getItemFocus(buyTypeUI);
							if (shopItem != null)
							{
								Service.gI().buyItem(shopItem.typeUI, shopItem.indexUI, 1);
								Sound.play(Sound.MBClick, 0.5f);
							}
						}
					}
				}
				else
				{
					_lastShopTapIndex = sel;
					_lastShopTapMenu = indexMenu;
					_lastShopTapMs = now;
				}
			}
		}
		else if (isPaintTrade)
		{
			if (indexMenu == 0)
			{
				int tradeGridY = GameCanvas.isPortraitUI() ? (popupY + 55) : (popupY + Hitem + 15);
				indexPointer(popupX + 4, tradeGridY, 3, 4, 1);
				indexPointer(popupX + popupW - 3 - 3 * indexSize, tradeGridY, 3, 4, 2);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult4 = scrMain.updateKey();
				if ((scrollResult4.isFinish || scrollResult4.isDowning) && indexSelect != scrollResult4.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult4.selected;
					if (scrollResult4.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintUpPearl || isPaintLuyenThach)
		{
			if (indexMenu == 0)
			{
				indexPointer(popupX + 4, popupY + Hitem + 3, 6, 4, 1);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult5 = scrMain.updateKey();
				if ((scrollResult5.isFinish || scrollResult5.isDowning) && indexSelect != scrollResult5.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult5.selected;
					if (scrollResult5.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 74, ystart - indexSize - 3, indexSize, indexSize))
				{
					indexTitle = 1;
					indexSelect = 0;
					Sound.play(Sound.MBClick, 0.5f);
					updateCommandForUI();
				}
				indexPointer(popupX + 4, popupY + 2 * Hitem + 5, 6, 4, 2);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult6 = scrMain.updateKey();
				if ((scrollResult6.isFinish || scrollResult6.isDowning) && indexSelect != scrollResult6.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult6.selected;
					if (scrollResult6.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintUpGrade || isPaintConvert || isPaintKhamNgoc)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPortraitUI() && isPaintUpGrade && updateKeyPortraitUpgradeMaterials())
				{
					return;
				}
				doTouchUpgrade();
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult7 = scrMain.updateKey();
				if ((scrollResult7.isFinish || scrollResult7.isDowning) && indexSelect != scrollResult7.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult7.selected;
					if (scrollResult7.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintGiaoDo)
		{
			if (indexMenu == 0)
			{
				ScrollResult scrollResult8 = scrMain.updateKey();
				if ((scrollResult8.isFinish || scrollResult8.isDowning) && indexSelect != scrollResult8.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult8.selected;
					left = (center = null);
					isPaintItemInfo = false;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult9 = scrMain.updateKey();
				if ((scrollResult9.isFinish || scrollResult9.isDowning) && indexSelect != scrollResult9.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult9.selected;
					updateCommandForUI();
				}
			}
		}
		else if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 75, popupY + 69, indexSize, indexSize))
				{
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						indexTitle = 1;
						updateCommandForUI();
					}
				}
				else if (GameCanvas.isPointerHoldIn(tfText.x, tfText.y, tfText.width, tfText.height) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					indexTitle = 2;
					tfText.isFocus = true;
					right = tfText.cmdClear;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult10 = scrMain.updateKey();
				if ((scrollResult10.isFinish || scrollResult10.isDowning) && indexSelect != scrollResult10.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult10.selected;
					updateCommandForUI();
				}
			}
		}
		else if (isPaintLuckySpin)
		{
			int num = ((!Main.isPC) ? 36 : 40);
			if (GameCanvas.isPointerHoldIn(xstart, ystart, num * 3, num * 3) && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				int num2 = (GameCanvas.pxLast - xstart) / num + (GameCanvas.pyLast - ystart) / num * 3;
				indexSelect = num2;
				indexTitle = 1;
				updateCommandForUI();
				doviewCardsInfo();
			}
		}
		else
		{
			if (!isPaintGotNgoc && !isPaintThaoNgoc)
			{
				return;
			}
			if (indexMenu == 0)
			{
				int gnX = GameCanvas.isPortraitUI() ? (popupX + (popupW - indexSize) / 2) : (popupX + 75);
				if (GameCanvas.isPointerHoldIn(gnX, popupY + 69, indexSize, indexSize) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					indexTitle = 1;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult11 = scrMain.updateKey();
				if ((scrollResult11.isFinish || scrollResult11.isDowning) && indexSelect != scrollResult11.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult11.selected;
					updateCommandForUI();
				}
			}
		}
	}

	private bool isCanLuyenThach()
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
		if (num >= 9 || num2 >= 9 || (num4 >= 10 && num >= 3 && num3 == 1) || (num4 >= 11 && num2 >= 3 && num3 == 1))
		{
			return true;
		}
		return false;
	}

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
		if (isPaintGotNgoc && indexMenu == 0 && itemSplit != null && Char.getMyChar().xu >= coinGotngoc[itemSplit.upgrade])
		{
			left = new Command(mResources.BEGIN, 111031);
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
		}
		if (GameCanvas.isPointerHoldIn(x2, y, 29, 29))
		{
			indexTitle = 1;
			indexSelect = 1;
			Sound.play(Sound.MBClick, 0.5f);
			updateCommandForUI();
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
				return currentCharViewInfo.arrItemBody[indexSelect + indextabTrangbi];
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
