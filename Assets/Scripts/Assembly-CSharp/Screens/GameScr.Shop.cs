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
}
