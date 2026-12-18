using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void actDichChuyenTrangBiLeft()
	{
		try
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.id == 454)
			{
				if (arrItemSplit == null)
				{
					arrItemSplit = new Item[24];
				}
				for (int i = 0; i < arrItemSplit.Length; i++)
				{
					if (i == 20)
					{
						GameCanvas.startOKDlg(mResources.CRYSTAL_FULL);
						break;
					}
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
			else if (Char.getMyChar().arrItemBag[indexSelect].upgrade > 11)
			{
				if (itemSplit == null)
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				else
				{
					Item item = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = item;
				}
				Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
			}
			else
			{
				GameCanvas.startOKDlg(mResources.CAN_NOT_DICHCHUYEN);
			}
		}
		catch (Exception)
		{
		}
	}

	private void actTinhLuyenMoveOut()
	{
		Item item = getItemFocus(44);
		arrItemSplit[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void doAutoSelect()
	{
		if (_autoTabIndex == 1) // Tự động tab
		{
			switch (indexRow)
			{
				case 0:
					Char.isAHP = !Char.isAHP;
					if (typeActive == 1)
					{
						Char.isAHP = false;
						InfoMe.addInfo(mResources.AOPENACC, 20, mFont.tahoma_7_yellow);
					}
					Char.isAMP = Char.isAHP;
					break;
				case 1:
					Char.isAFood = !Char.isAFood;
					if (typeActive == 1)
					{
						Char.isAFood = false;
						InfoMe.addInfo(mResources.AOPENACC, 20, mFont.tahoma_7_yellow);
					}
					break;
				case 2:
					autoReconnect = !autoReconnect;
					break;
			}
		}
		else if (_autoTabIndex == 2) // Nhặt đồ tab
		{
			switch (indexRow)
			{
				case 0:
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
					break;
				case 1:
					Char.isANoPick = false;
					Char.cfgLootGood = !Char.cfgLootGood;
					if (Char.cfgLootGood) Char.cfgLootAll = false;
					break;
				case 2:
					Char.isANoPick = false;
					Char.cfgLootById = !Char.cfgLootById;
					break;
				case 3:
					HutVatPham = !HutVatPham;
					break;
				case 4:
					cfgAutoSellItem = !cfgAutoSellItem;
					break;
			}
		}
		SaveAutoSettings();
	}

	private void doviewCardsInfo()
	{
		short[] cards = arrItemSprin;
		if (cards != null && indexSelect >= 0 && indexSelect < cards.Length)
		{
			ItemTemplate tpl = ItemTemplates.get(cards[indexSelect]);
			if (tpl != null)
			{
				Item item = new Item();
				item.template = tpl;
				updateItemInfo(38, item);
			}
		}
	}

	private void sortItemStand()
	{
		if (typeSortLevel == 0 && typeSortPrice == 0 && typeSortName == 0)
		{
			return;
		}
		for (int i = 0; i < arrItemStands.Length - 1; i++)
		{
			for (int j = i + 1; j < arrItemStands.Length; j++)
			{
				if (typeSortPrice == 1)
				{
					if (arrItemStands[i].price < arrItemStands[j].price)
					{
						ItemStands itemStands = arrItemStands[i];
						arrItemStands[i] = arrItemStands[j];
						arrItemStands[j] = itemStands;
					}
				}
				else if (typeSortPrice == 2 && arrItemStands[i].price > arrItemStands[j].price)
				{
					ItemStands itemStands2 = arrItemStands[i];
					arrItemStands[i] = arrItemStands[j];
					arrItemStands[j] = itemStands2;
				}
				if (typeSortName == 1)
				{
					if (!arrItemStands[i].item.template.name.Equals(arrItemStands[j].item.template.name) && arrItemStands[i].item.template.name.CompareTo(arrItemStands[j].item.template.name) > 0)
					{
						ItemStands itemStands3 = arrItemStands[i];
						arrItemStands[i] = arrItemStands[j];
						arrItemStands[j] = itemStands3;
					}
				}
				else if (typeSortName == 2 && !arrItemStands[i].item.template.name.Equals(arrItemStands[j].item.template.name) && arrItemStands[i].item.template.name.CompareTo(arrItemStands[j].item.template.name) < 0)
				{
					ItemStands itemStands4 = arrItemStands[i];
					arrItemStands[i] = arrItemStands[j];
					arrItemStands[j] = itemStands4;
				}
				if (typeSortLevel == 1)
				{
					if (arrItemStands[i].item.template.level < arrItemStands[j].item.template.level)
					{
						ItemStands itemStands5 = arrItemStands[i];
						arrItemStands[i] = arrItemStands[j];
						arrItemStands[j] = itemStands5;
					}
				}
				else if (typeSortLevel == 2 && arrItemStands[i].item.template.level > arrItemStands[j].item.template.level)
				{
					ItemStands itemStands6 = arrItemStands[i];
					arrItemStands[i] = arrItemStands[j];
					arrItemStands[j] = itemStands6;
				}
			}
		}
	}

	private void domenuSortItemStand()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT_BY_PRICE, 150411));
		myVector.addElement(new Command(mResources.SORT_BY_NAME, 150412));
		myVector.addElement(new Command(mResources.SORT_BY_LEVEL, 150413));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuItemStand()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT, 15041));
		myVector.addElement(new Command(mResources.BUY, 15042));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void doStandToBag()
	{
		Char.getMyChar().arrItemBag[itemSell.indexUI] = itemSell;
		itemSell = null;
		left = (center = null);
	}

	private void doBagToStand()
	{
		Item item = Char.getMyChar().arrItemBag[indexSelect];
		if (item != null)
		{
			if (item.isLock || item.isExpires)
			{
				GameCanvas.startOKDlg(mResources.ONLY_NO_EXPIRE);
				return;
			}
			if (itemSell == null)
			{
				itemSell = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				return;
			}
			item = Char.getMyChar().arrItemBag[indexSelect];
			Char.getMyChar().arrItemBag[indexSelect] = null;
			Char.getMyChar().arrItemBag[itemSell.indexUI] = itemSell;
			itemSell = item;
		}
	}

	private void actClanStoreBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 140191));
		myVector.addElement(new Command(mResources.BUYS, 140192));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuErrorAdim()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BAG_CODE, null, 120081, null));
		myVector.addElement(new Command(mResources.CARD, null, 12007, null));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuClanConfig()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLAN_MENU[0] + ": " + ((!isViewClanMemOnline) ? mResources.ON : mResources.OFF), 140071));
		myVector.addElement(new Command(mResources.CLAN_SORTTYPE, 140072));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuEnemieLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLAN_MENU[0] + ": " + ((!isViewClanMemOnline) ? mResources.ON : mResources.OFF), 140071));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void doShowErrorInput()
	{
		if (step == 1)
		{
			GameCanvas.input2Dlg.setTitle(mResources.CARD_TYPE, mResources.CARD_MONEY);
			GameCanvas.input2Dlg.show(mResources.INPUT_CARDTYPE_MONEY, new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null), new Command(mResources.NEXT, null, 120071, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
		}
		else
		{
			GameCanvas.input2Dlg.setTitle(mResources.CARD_SERI, mResources.CARD_TIME);
			GameCanvas.input2Dlg.show(mResources.INPUT_CARDSERI_TIME, new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null), new Command(mResources.OK, null, 120072, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
		}
	}

	public void actRemoveWaitAcceptFriend(string strFWname)
	{
		for (int i = 0; i < vFriend.size(); i++)
		{
			Friend friend = (Friend)vFriend.elementAt(i);
			if (friend.friendName.Equals(strFWname) && friend.type == 4)
			{
				vFriend.removeElementAt(i);
				break;
			}
		}
		for (int j = 0; j < vFriendWait.size(); j++)
		{
			Friend friend2 = (Friend)vFriendWait.elementAt(j);
			if (friend2.friendName.Equals(strFWname))
			{
				vFriendWait.removeElementAt(j);
				break;
			}
		}
	}

	private void actItemConvertMoveOut2()
	{
		Item item = null;
		item = arrItemConvert[2];
		arrItemConvert[2] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actConvertLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdConvertMoveOut);
		for (int i = 0; i < arrItemConvert.Length; i++)
		{
			if (arrItemConvert[i] == null)
			{
				left = null;
				break;
			}
			if (i == arrItemConvert.Length - 1)
			{
				myVector.addElement(new Command(mResources.BEGIN, 140131));
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actConvertMoveOut()
	{
		Item item = arrItemConvert[indexSelect];
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		arrItemConvert[indexSelect] = null;
		left = (center = null);
		updateCommandForUI();
	}

	private void Convert()
	{
		GameCanvas.endDlg();
		Service.gI().doConvertUpgrade(arrItemConvert[0].indexUI, arrItemConvert[1].indexUI, arrItemConvert[2].indexUI);
	}

	public void convert(int index)
	{
		if (arrItemConvert[index] == null)
		{
			arrItemConvert[index] = Char.getMyChar().arrItemBag[indexSelect];
			Char.getMyChar().arrItemBag[indexSelect] = null;
		}
		else
		{
			Item item = Char.getMyChar().arrItemBag[indexSelect];
			Char.getMyChar().arrItemBag[indexSelect] = null;
			Char.getMyChar().arrItemBag[arrItemConvert[index].indexUI] = arrItemConvert[index];
			arrItemConvert[index] = item;
		}
		left = (center = null);
		updateCommandForUI();
	}

	private void actConvert_HanhTrang()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
		{
			if (Char.getMyChar().arrItemBag[indexSelect].upgrade > 0)
			{
				convert(0);
			}
			else
			{
				convert(1);
			}
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].template.id == 269 || Char.getMyChar().arrItemBag[indexSelect].template.id == 270 || Char.getMyChar().arrItemBag[indexSelect].template.id == 271)
		{
			convert(2);
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_CONVERT, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actItemConvertMoveOut()
	{
		Item item = null;
		item = arrItemConvert[indexSelect];
		arrItemConvert[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actStoreFashionBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 130021));
		myVector.addElement(new Command(mResources.BUYS, 130022));
		GameCanvas.menu.startAt(myVector, 0);
	}
}
