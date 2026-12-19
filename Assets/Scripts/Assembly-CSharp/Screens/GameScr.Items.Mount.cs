using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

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
        if (Handle.acUse)
        {
            Handle.StopAutoUse();
            Handle.Paint("Đã dừng Mở all.");
            return;
        }
        Item var0 = getItemFocus(3);
        if (var0 == null || var0.template == null || var0.quantity <= 1)
        {
            Handle.acUse = false;
            return;
        }
        int minFreeSlots = Handle.GetMinFreeSlotsForAutoUse(var0.template.id);
        if (minFreeSlots > 0 && Char.solg_hanhtrang() < minFreeSlots)
        {
            Handle.acUse = false;
            InfoMe.addInfo("Hành trang cần trống tối thiểu " + minFreeSlots + " ô để Mở all.", 20, mFont.tahoma_7_yellow);
            return;
        }
        StartAutoUseThread(var0);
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
			if (Handle.acUse)
			{
				myVector.addElement(new Command("Dừng Mở all", 110261));
			}
			else if (bagItem.quantity > 1)
			{
				myVector.addElement(new Command("Mở all", 110261));
			}
			if (bagItem.quantity > 1)
			{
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
