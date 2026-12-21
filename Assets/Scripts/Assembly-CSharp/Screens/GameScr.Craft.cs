using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void actBuyItemLeft2()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT, 110221));
		myVector.addElement(new Command(mResources.GETINMONEY, 11050));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actBuyItemUILeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT, 11048));
		myVector.addElement(new Command(mResources.GETOUTMONEY, 11049));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actgetLuyenThachItems()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 || Char.getMyChar().arrItemBag[indexSelect].template.id == 455 || Char.getMyChar().arrItemBag[indexSelect].template.id == 456)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 && Char.getMyChar().arrItemBag[indexSelect].template.id < 10)
			{
				GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH5);
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = ((arrItemUpPeal[12] != null) ? 1 : 0);
			for (int i = 0; i < arrItemUpPeal.Length; i++)
			{
				if (arrItemUpPeal[i] != null && arrItemUpPeal[i].template.type != 26)
				{
					num = arrItemUpPeal[i].template.id;
					num2++;
				}
			}
			for (int j = 0; j < arrItemUpPeal.Length; j++)
			{
				if (arrItemUpPeal[j] != null)
				{
					continue;
				}
				if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26)
				{
					if (arrItemUpPeal[12] == null)
					{
						arrItemUpPeal[12] = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
					}
					else
					{
						Item item = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[arrItemUpPeal[12].indexUI] = arrItemUpPeal[12];
						arrItemUpPeal[12] = item;
					}
				}
				else if (num > 0 && Char.getMyChar().arrItemBag[indexSelect].template.id != num)
				{
					GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH6);
				}
				else if ((num3 == 1 && num2 >= 3) || num2 >= 9)
				{
					GameCanvas.startOKDlg(mResources.MAX_LUYENTHACH1);
				}
				else
				{
					arrItemUpPeal[j] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				left = (center = null);
				updateCommandForUI();
				return;
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.id == 457)
			{
				GameCanvas.msgdlg.setInfo(mResources.ONLY_LUYENTHACH1, null, new Command(mResources.CLOSE, 2), null);
			}
			else
			{
				GameCanvas.msgdlg.setInfo(mResources.ONLY_LUYENTHACH2, null, new Command(mResources.CLOSE, 2), null);
			}
			GameCanvas.msgdlg.show();
		}
	}

	private void actUpPearlItems()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26)
		{
			for (int i = 0; i < arrItemUpPeal.Length; i++)
			{
				if (arrItemUpPeal[i] == null)
				{
					arrItemUpPeal[i] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_CRYSTAL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actUpPearlMoveOut()
	{
		Item item = getItemFocus(11);
		arrItemUpPeal[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actLuyenThachSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVEOUT, 111071));
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			if (arrItemUpPeal[i] != null)
			{
				myVector.addElement(new Command(mResources.BEGIN, 1600));
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actUpPearlSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVEOUT, 111071));
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			if (arrItemUpPeal[i] != null)
			{
				myVector.addElement(new Command(mResources.BEGIN, 11062));
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSplitItemBag()
	{
		try
		{
			if (isPaintTinhluyen)
			{
				if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody() || Char.getMyChar().arrItemBag[indexSelect].isTypeMounts() || Char.getMyChar().arrItemBag[indexSelect].template.id == 455 || Char.getMyChar().arrItemBag[indexSelect].template.id == 456 || Char.getMyChar().arrItemBag[indexSelect].template.id == 457)
				{
					if (Char.getMyChar().arrItemBag[indexSelect].template.id == 455 || Char.getMyChar().arrItemBag[indexSelect].template.id == 456 || Char.getMyChar().arrItemBag[indexSelect].template.id == 457)
					{
						if (arrItemSplit == null)
						{
							arrItemSplit = new Item[24];
						}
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
							if (i == arrItemSplit.Length - 1)
							{
								GameCanvas.startOKDlg(mResources.CRYSTAL_FULL);
							}
						}
						return;
					}
					ItemOption itemOption = null;
					for (int j = 0; j < Char.getMyChar().arrItemBag[indexSelect].options.size(); j++)
					{
						itemOption = (ItemOption)Char.getMyChar().arrItemBag[indexSelect].options.elementAt(j);
						if (itemOption.optionTemplate.id == 85)
						{
							break;
						}
						itemOption = null;
					}
					if (itemOption != null && itemOption.param >= 9)
					{
						GameCanvas.startOKDlg(mResources.MAX_TINHLUYEN);
						return;
					}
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
					GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_TINHLUYEN, null, new Command(mResources.CLOSE, 2), null);
					GameCanvas.msgdlg.show();
				}
			}
			else if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody() && Char.getMyChar().arrItemBag[indexSelect].upgrade > 0)
			{
				if (itemSplit == null)
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				else
				{
					Item item2 = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = item2;
				}
				if (itemSplit != null)
				{
					int num = 0;
					if (itemSplit.isTypeClothe())
					{
						for (int k = 0; k < itemSplit.upgrade; k++)
						{
							num += upClothe[k];
						}
					}
					else if (itemSplit.isTypeAdorn())
					{
						for (int l = 0; l < itemSplit.upgrade; l++)
						{
							num += upAdorn[l];
						}
					}
					else if (itemSplit.isTypeWeapon())
					{
						for (int m = 0; m < itemSplit.upgrade; m++)
						{
							num += upWeapon[m];
						}
					}
					num /= 2;
					int num2 = 0;
					arrItemSplit = new Item[24];
					for (int num3 = crystals.Length - 1; num3 >= 0; num3--)
					{
						if (num >= crystals[num3])
						{
							arrItemSplit[num2] = new Item();
							arrItemSplit[num2].typeUI = 3;
							arrItemSplit[num2].template = ItemTemplates.get((short)num3);
							arrItemSplit[num2].isLock = itemSplit.isLock;
							arrItemSplit[num2].expires = -1L;
							num -= crystals[num3];
							num3++;
							num2++;
						}
					}
				}
				left = (center = null);
				updateCommandForUI();
			}
			else
			{
				GameCanvas.msgdlg.setInfo(mResources.ONLY_BODY, null, new Command(mResources.CLOSE, 2), null);
				GameCanvas.msgdlg.show();
			}
		}
		catch (Exception)
		{
			GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_TINHLUYEN, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actSplitItem()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdSplitMoveOut);
		if (itemSplit != null)
		{
			myVector.addElement(new Command(mResources.BEGIN, 111031));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actUpgrade_HanhTrang()
	{
		Item sel = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length)
			? Char.getMyChar().arrItemBag[indexSelect]
			: null;
		if (sel == null)
		{
			return;
		}
		if (AutoUpgrade.CanAutoUpgradeItem(sel))
		{
			MyVector menu = new MyVector();
			menu.addElement(new Command("Đập tay", 111021));
			menu.addElement(new Command("Auto đập", 111022, sel));
			GameCanvas.menu.startAt(menu, 0);
			return;
		}
		actUpgrade_HanhTrang_Manual();
	}

	private void actUpgrade_HanhTrang_Manual()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.level < 10 || Char.getMyChar().arrItemBag[indexSelect].template.type >= 10)
			{
				GameCanvas.msgdlg.setInfo(mResources.BODY_NOTUPGRADE, null, new Command(mResources.CLOSE, 2), null);
				GameCanvas.msgdlg.show();
				return;
			}
			if (Char.getMyChar().arrItemBag[indexSelect].upgrade >= Char.getMyChar().arrItemBag[indexSelect].getUpMax())
			{
				GameCanvas.msgdlg.setInfo(mResources.BODY_MAXUPGRADE, null, new Command(mResources.CLOSE, 2), null);
				GameCanvas.msgdlg.show();
				return;
			}
			if (itemUpGrade == null)
			{
				itemUpGrade = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
			else
			{
				Item item = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
				itemUpGrade = item;
			}
			left = (center = null);
			updateCommandForUI();
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 || Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
			{
				for (int i = 0; i < arrItemUpGrade.Length; i++)
				{
					if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 28)
					{
						Item item2 = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[arrItemUpGrade[i].indexUI] = arrItemUpGrade[i];
						arrItemUpGrade[i] = item2;
						return;
					}
				}
			}
			for (int j = 0; j < arrItemUpGrade.Length; j++)
			{
				if (arrItemUpGrade[j] == null)
				{
					arrItemUpGrade[j] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_UPGRADE, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void addPortraitUpgradeMaterial(Item mat)
	{
		if (mat == null || mat.template == null || arrItemUpGrade == null)
		{
			return;
		}
		Item[] bag = Char.getMyChar().arrItemBag;
		if (bag == null || mat.indexUI < 0 || mat.indexUI >= bag.Length || bag[mat.indexUI] != mat)
		{
			return;
		}
		int type = mat.template.type;
		if (type != 26 && type != 28)
		{
			return;
		}
		if (type == 28)
		{
			for (int i = 0; i < arrItemUpGrade.Length; i++)
			{
				if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template != null && arrItemUpGrade[i].template.type == 28)
				{
					Item prev = arrItemUpGrade[i];
					bag[mat.indexUI] = null;
					if (prev.indexUI >= 0 && prev.indexUI < bag.Length)
					{
						bag[prev.indexUI] = prev;
					}
					arrItemUpGrade[i] = mat;
					Sound.play(Sound.MBClick, 0.5f);
					refreshPortraitUpgradeBeginCmd();
					return;
				}
			}
		}
		for (int j = 0; j < arrItemUpGrade.Length; j++)
		{
			if (arrItemUpGrade[j] == null)
			{
				arrItemUpGrade[j] = mat;
				bag[mat.indexUI] = null;
				Sound.play(Sound.MBClick, 0.5f);
				refreshPortraitUpgradeBeginCmd();
				return;
			}
		}
		GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
		GameCanvas.msgdlg.show();
	}

	private void refreshPortraitUpgradeBeginCmd()
	{
		left = (center = null);
		updateCommandForUI();
		if (left == null && itemUpGrade != null && arrItemUpGrade != null)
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

	private void actItemUpgradeMoveOut()
	{
		Item item = getItemFocus(10);
		arrItemUpGrade[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actUpgradeBag()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVEOUT, 111001));
		if (itemUpGrade != null)
		{
			for (int i = 0; i < arrItemUpGrade.Length; i++)
			{
				if (arrItemUpGrade[i] != null)
				{
					myVector.addElement(new Command(mResources.BEGIN, 110981));
					break;
				}
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actUpgradeLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdUpgradeMoveOut);
		for (int i = 0; i < arrItemUpGrade.Length; i++)
		{
			if (arrItemUpGrade[i] != null)
			{
				myVector.addElement(new Command(mResources.BEGIN, 110981));
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBuyLeft(Item itemBuy)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110921, itemBuy));
		myVector.addElement(new Command(mResources.BUYS, 110922, itemBuy));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTrangBiRight()
	{
		indexMenu = 0;
		isPaintInfoMe = false;
		left = menu;
		right = cmdFocus;
		center = null;
		resetButton();
		doMenuInforMe();
	}

	private void actBuyQuanNam(Item item)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110851));
		myVector.addElement(new Command(mResources.BUYS, 110852));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void paintLuyenNgoc(mGraphics g, string[] titles)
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
				paint_exp_luyenngoc_bar(g, num + 35, num2 + 25);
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
					int sx = xstart + num4 * indexSize;
					int sy = ystart + num3 * indexSize;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					paintItem(g, item, sx, sy, 0, 1);
					Paint.PaintObsidianSlotBorder(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
					if (item.quantity > 1)
					{
						mFont.number_yellow.drawString(g, string.Empty + item.quantity, sx + indexSize - 1, sy + indexSize - mFont.number_yellow.getHeight(), 1);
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
		}
		catch (Exception)
		{
		}
	}

	public void paint_exp_luyenngoc_bar(mGraphics g, int x, int y)
	{
		int num = arrNgocKhamEXP[itemSplit.upgrade][0];
		int num2 = 0;
		ItemOption itemOption = null;
		if (itemSplit.options != null)
		{
			for (int i = 0; i < itemSplit.options.size(); i++)
			{
				itemOption = (ItemOption)itemSplit.options.elementAt(i);
				if (itemOption.optionTemplate.id == 104)
				{
					num2 = itemOption.param;
				}
			}
		}
		int num3 = 0;
		for (int j = 0; j < arrItemSplit.Length; j++)
		{
			Item item = arrItemSplit[j];
			if (item != null)
			{
				num3 += arrNgocKhamEXP[item.upgrade][1];
			}
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 60;
		int num7 = 5;
		g.setColor(0);
		g.fillRect(x, y - num7, num6, num7);
		num4 = num2 * num6 / num;
		if (num4 <= 0)
		{
			num4 = 0;
		}
		else if (num4 > num6)
		{
			num4 = num6;
		}
		g.setColor(65280);
		g.fillRect(x, y - num7, num4, num7);
		num5 = num3 * num6 / num;
		if (num5 >= num6 - num4)
		{
			num5 = num6 - num4;
		}
		g.setColor(430630);
		g.fillRect(x + num4, y - num7, num5, num7);
		mFont.tahoma_7_yellow.drawString(g, num3 + num2 + "/" + num, x + num6 / 2, y - num7 - 15, 2);
	}

	public void paintKhamNgoc(mGraphics g, string[] titles)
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
			Paint.PaintObsidianSlot(g, num, num3, indexSize, indexSize, false, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num3, indexSize, indexSize, !itemSplit.isLock, 4);
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num3);
				}
			}
			Paint.PaintObsidianSlot(g, num2, num3, indexSize, indexSize, false, itemUpGrade != null && !itemUpGrade.isLock, 4);
			if (itemUpGrade != null)
			{
				paintItem(g, itemUpGrade, num2, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num2, num3, indexSize, indexSize, !itemUpGrade.isLock, 4);
				if (itemUpGrade.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num2, num3);
				}
			}
			mFont.tahoma_7b_yellow.drawString(g, "+", num + indexSize + 15, num3 + indexSize / 2 - 5, 2);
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
			for (int k = 0; k < arrItemUpGrade.Length; k++)
			{
				Item item = arrItemUpGrade[k];
				if (item != null)
				{
					int num6 = k / columns;
					int num7 = k - num6 * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num7 * indexSize + 1, ystart + num6 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num7 * indexSize + indexSize / 2, ystart + num6 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num7 * indexSize + 1, ystart + num6 * indexSize + 1);
					}
				}
			}
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num4 = indexSelect / columns;
				int num5 = indexSelect - num4 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (itemUpGrade != null && itemSplit != null)
			{
				int num8 = 0;
				for (int l = 0; l < arrItemUpGrade.Length; l++)
				{
					if (arrItemUpGrade[l] != null && arrItemUpGrade[l].template.type == 26)
					{
						num8 += crystals[arrItemUpGrade[l].template.id];
					}
				}
				int num9 = 0;
				num9 = num8 * 100 / upWeapon[itemSplit.upgrade];
				if (num9 > maxPercents[itemSplit.upgrade])
				{
					num9 = maxPercents[itemSplit.upgrade];
				}
				if (isPaintUpGradeGold)
				{
					num9 = (int)((double)num9 * 1.5);
				}
				mFont mFont2 = mFont.tahoma_7_yellow;
				int num10 = 0;
				ItemOption itemOption = null;
				if (itemSplit.options != null)
				{
					for (int m = 0; m < itemSplit.options.size(); m++)
					{
						itemOption = (ItemOption)itemSplit.options.elementAt(m);
						if (itemOption.optionTemplate.id == 123)
						{
							num10 = itemOption.param;
						}
					}
				}
				else
				{
					Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
				}
				if (num10 > Char.getMyChar().xu + Char.getMyChar().yen)
				{
					mFont2 = mFont.tahoma_7_red;
				}
				mFont2.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(num10 + string.Empty)), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
				mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num9 + "%", xstart, ystart + rows * indexSize + 17, mFont.LEFT);
			}
			else
			{
				for (int n = 0; n < mResources.HELPKHAMNGOC.Length; n++)
				{
					mFont.tahoma_7_white.drawString(g, mResources.HELPKHAMNGOC[n], xstart, ystart + rows * indexSize + 5 + n * 12, mFont.LEFT);
				}
			}
			if (effUpok == null)
			{
				return;
			}
			SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, num2 + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx + 1, num3 + indexSize / 2 + 9 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
		catch (Exception)
		{
		}
	}

	private void setCMD_luyenngoc()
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
				else
				{
					if (indexTitle != 2)
					{
						return;
					}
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
					left = new Command(mResources.SELECT, 222);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void actSplitItemBag_luyenngoc()
	{
		try
		{
			if (!isPaintLuyenNgoc || !Char.getMyChar().arrItemBag[indexSelect].isTypeNgocKham())
			{
				return;
			}
			if (itemSplit == null)
			{
				if (Char.getMyChar().arrItemBag[indexSelect].upgrade < 10)
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				else
				{
					GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_LUYENNGOC, null, new Command(mResources.CLOSE, 2), null);
					GameCanvas.msgdlg.show();
				}
				return;
			}
			if (arrItemSplit == null)
			{
				arrItemSplit = new Item[24];
			}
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
				if (i == arrItemSplit.Length - 1)
				{
					GameCanvas.startOKDlg(mResources.CRYSTAL_FULL);
				}
			}
		}
		catch (Exception)
		{
			GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_LUYENNGOC, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void setCMD_khamngoc()
	{
		if (indexMenu == 0)
		{
			if (indexTitle == 1)
			{
				if (itemSplit != null && indexSelect == 0)
				{
					left = new Command(mResources.SELECT, 338);
					if (hasLiveItemInfoPane())
					{
						isViewNext = false;
						updateItemInfo(3, itemSplit);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 335);
					}
				}
				if (itemUpGrade != null && indexSelect == 1)
				{
					left = new Command(mResources.SELECT, 344);
					if (hasLiveItemInfoPane())
					{
						isViewNext = false;
						updateItemInfo(3, itemUpGrade);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 336);
					}
				}
				if (itemSplit == null && itemUpGrade == null)
				{
					isPaintItemInfo = false;
				}
			}
			else
			{
				if (indexTitle != 2)
				{
					return;
				}
				Item item = getItemFocus(47);
				isViewNext = false;
				if (item != null)
				{
					left = new Command(mResources.SELECT, 345);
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
				left = null;
				isPaintItemInfo = false;
				if (itemUpGrade == null || itemSplit == null)
				{
					return;
				}
				for (int i = 0; i < arrItemUpGrade.Length; i++)
				{
					if (arrItemUpGrade[i] != null)
					{
						left = new Command(mResources.BEGIN, 341);
						break;
					}
				}
			}
		}
		else if (indexMenu == 1)
		{
			if (Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				left = new Command(mResources.SELECT, 337);
			}
			else
			{
				left = null;
			}
		}
	}

	private void act_update_khamngoc()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].isTypeNgocKham())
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
			left = (center = null);
			updateCommandForUI();
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
		{
			if (itemUpGrade == null)
			{
				itemUpGrade = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
			else
			{
				Item item2 = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
				itemUpGrade = item2;
			}
			left = (center = null);
			updateCommandForUI();
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 || Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
			{
				for (int i = 0; i < arrItemUpGrade.Length; i++)
				{
					if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 28)
					{
						Item item3 = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[arrItemUpGrade[i].indexUI] = arrItemUpGrade[i];
						arrItemUpGrade[i] = item3;
						return;
					}
				}
			}
			for (int j = 0; j < arrItemUpGrade.Length; j++)
			{
				if (arrItemUpGrade[j] == null)
				{
					arrItemUpGrade[j] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_UPGRADE, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void setCMD_act_KhamNgoc(int type)
	{
		MyVector myVector = new MyVector();
		switch (type)
		{
		case 0:
			myVector.addElement(cmdKhamNgocMoveOut_Ngoc);
			break;
		case 1:
			myVector.addElement(cmdKhamNgocMoveOut_Item);
			break;
		case 2:
			myVector.addElement(cmdKhamNgocMoveOut_Stone);
			break;
		}
		if (itemUpGrade != null && itemSplit != null)
		{
			for (int i = 0; i < arrItemUpGrade.Length; i++)
			{
				if (arrItemUpGrade[i] != null)
				{
					myVector.addElement(new Command(mResources.BEGIN, 341));
					break;
				}
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actKhamNgocMoveOut(int i)
	{
		Item item = itemSplit;
		switch (i)
		{
		case 1:
			item = itemUpGrade;
			itemUpGrade = null;
			break;
		case 2:
			item = getItemFocus(47);
			arrItemUpGrade[indexSelect] = null;
			break;
		default:
			itemSplit = null;
			break;
		}
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	public void khamngoc()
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
		if (itemSplit != null)
		{
			if (coinUpWeapons[itemSplit.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upWeapon[itemSplit.upgrade];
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
			GameCanvas.startYesNoDlg(mResources.PERCENT_BIG, new Command(mResources.YES, 342), new Command(mResources.NO, 1));
		}
		else
		{
			sendKhamNgoc();
		}
	}

	public void sendKhamNgoc()
	{
		if (itemSplit != null && itemUpGrade != null && arrItemUpGrade.Length > 0)
		{
			if (!itemUpGrade.isLock)
			{
				GameCanvas.startYesNoDlg(mResources.CONFIRMUPGRADE, new Command(mResources.YES, 342), new Command(mResources.NO, 1));
			}
			else
			{
				Service.gI().ngockham(0, itemUpGrade, itemSplit, arrItemUpGrade);
			}
		}
	}

	private void actConfirmKhamNgoc()
	{
		GameCanvas.endDlg();
		if (itemSplit != null && itemUpGrade != null && arrItemUpGrade.Length > 0)
		{
			Service.gI().ngockham(0, itemUpGrade, itemSplit, arrItemUpGrade);
		}
	}

	public void paintLuyenNgoc(mGraphics g)
	{
		if (isPaintLuyenNgoc)
		{
			if (indexMenu == 0)
			{
				paintLuyenNgoc(g, mResources.TITLELUYENNGOC);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENNGOC);
			}
		}
	}

	public void paintKhamNgoc(mGraphics g)
	{
		if (isPaintKhamNgoc)
		{
			if (indexMenu == 0)
			{
				paintKhamNgoc(g, mResources.TITLEKHAMNGOC);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEKHAMNGOC);
			}
		}
	}

	private void openGotNgocUI()
	{
		isPaintGotNgoc = true;
		itemSplit = null;
	}

	private void openThaoNgocUI()
	{
		isPaintThaoNgoc = true;
		itemSplit = null;
	}

	public void paintGotNgoc(mGraphics g)
	{
		if (isPaintGotNgoc)
		{
			if (indexMenu == 0)
			{
				paintGotNgoc(g, mResources.TITLEGOTNGOC, 0);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGOTNGOC);
			}
		}
	}

	public void paintThaoNgoc(mGraphics g)
	{
		if (isPaintThaoNgoc)
		{
			if (indexMenu == 0)
			{
				paintGotNgoc(g, mResources.TITLETHAONGOC, 1);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLETHAONGOC);
			}
		}
	}

	public void paintGotNgoc(mGraphics g, string[] titles, sbyte typemoney)
	{
		try
		{
			rows = 5;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintItemFrame(g, titles, false);
			bool portGn = GameCanvas.isPortraitUI();
			if (!portGn)
			{
				Paint.PaintObsidianSubBox(g, popupX + 3, popupY + 32, 168, 140, 6);
			}
			int num = portGn ? (popupX + (popupW - indexSize) / 2) : (popupX + 74);
			int num2 = popupY + 40 + indexSize;
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, indexTitle == 1, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num2, 0, 1);
				if (indexTitle == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSplit.isLock, 4);
				}
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
				if (itemSplit.quantity > 1)
				{
					mFont.number_yellow.drawString(g, string.Empty + itemSplit.quantity, num + indexSize, num2 + indexSize / 2 + 6, 1);
				}
			}
			if (itemSplit == null)
			{
				return;
			}
			int num3 = 0;
			ItemOption itemOption = null;
			if (itemSplit.options != null)
			{
				for (int i = 0; i < itemSplit.options.size(); i++)
				{
					itemOption = (ItemOption)itemSplit.options.elementAt(i);
					if (itemOption.optionTemplate.id == 122)
					{
						num3 = itemOption.param;
					}
				}
			}
			else
			{
				Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
			}
			string st = mResources.MONEY_SELL2;
			string text = num3 + mResources.YEN;
			string src = mResources.HELP_THAONGOC;
			if (typemoney == 0)
			{
				st = mResources.MONEY_SELL;
				int gotIdx = itemSplit.upgrade < 0 ? 0 : (itemSplit.upgrade >= coinGotngoc.Length ? coinGotngoc.Length - 1 : itemSplit.upgrade);
				text = coinGotngoc[gotIdx] + mResources.XU;
				src = mResources.HELP_GOTNGOC;
			}
			mFont.tahoma_7_white.drawString(g, st, num + indexSize / 2, num2 + 3 * indexSize / 2 + 2, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, string.Empty + text, num + indexSize / 2, num2 + 3 * indexSize / 2 + 14, mFont.CENTER);
			string[] array = mFont.tahoma_7_white.splitFontArray(src, portGn ? 156 : 130);
			int helpBaseY = portGn ? (num2 + 3 * indexSize / 2 + 28) : (popupY + popupH - 27);
			for (int j = 0; j < array.Length; j++)
			{
				mFont.tahoma_7_white.drawString(g, array[j], num + indexSize / 2, helpBaseY + j * 12, 2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void setCMD_gotngoc()
	{
		if (indexMenu == 0)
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
		else if (indexMenu == 1)
		{
			if (Char.getMyChar().arrItemBag[indexSelect] == null)
			{
				left = null;
				isPaintItemInfo = false;
			}
			else
			{
				left = new Command(mResources.SELECT, 405);
			}
		}
	}

	private void actSplitItemBag_gotngoc()
	{
		try
		{
			if (isPaintGotNgoc)
			{
				if (Char.getMyChar().arrItemBag[indexSelect].isTypeNgocKham())
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
			}
			else if (isPaintThaoNgoc && Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
			{
				itemSplit = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
		}
		catch (Exception)
		{
			GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_GOTNGOC, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}
}
