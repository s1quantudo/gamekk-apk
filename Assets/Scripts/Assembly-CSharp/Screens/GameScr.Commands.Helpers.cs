using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void actOpenWebCancel()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actOpenWeb(string url)
	{
		NinjaUtil.downloadGame(url);
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actConfirmUpgrade()
	{
		GameCanvas.endDlg();
		Service.gI().upgradeItem(itemUpGrade, arrItemUpGrade, isPaintUpGradeGold);
	}

	private void actSaleConfirm(Item item)
	{
		GameCanvas.endDlg();
		Service.gI().saleItem(item.indexUI, 1);
	}

	private void actdoMiniInfo()
	{
		indexMenu = 0;
		isPaintInfoMe = false;
		resetButton();
		// if (currentCharViewInfo.charID == Char.getMyChar().charID)
		// {
		// 	doMenuInforMe();
		// }
	}

	private void actdoChooseSkill()
	{
		if (selectedIndexSkill >= 0 && selectedIndexSkill < onScreenSkill.Length)
		{
			Skill skill = onScreenSkill[selectedIndexSkill];
			doUseSkill(skill, false, true);
		}
	}

	private void doActionSaleOk(Item item)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (!text.Trim().Equals(string.Empty))
		{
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
			if (num > item.quantity)
			{
				GameCanvas.startOKDlg(mResources.NOT_ENOUGH_QUANTITY);
				return;
			}
			GameCanvas.inputDlg.hide();
			GameCanvas.startYesNoDlg(mResources.CONFIRMSALEITEM, new Command(mResources.YES, 11058, item), new Command(mResources.NO, 1));
		}
	}

	private void doActionBuy(Item item)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_INPUT_QUANTITY, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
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
		Service.gI().buyItem(item.typeUI, item.indexUI, num);
		GameCanvas.inputDlg.hide();
	}

	private void doOpenUIZone()
	{
		int num = indexSelect;
		resetButton();
		indexItemUse = num;
		Service.gI().openUIZone();
	}

	private void doItemChangeMap(Item itemBag)
	{
		MyVector myVector = new MyVector();
		for (int i = 1; i < mResources.TELEPORT[3].Length; i++)
		{
			myVector.addElement(new Command(mResources.TELEPORT[3][i], 110531, itemBag));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void doShowBlockMessageMenu()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BLOCK_GLOBAL_CHAT + ((!ChatManager.blockGlobalChat) ? mResources.OFF : mResources.ON), 120061));
		myVector.addElement(new Command(mResources.BLOCK_PRIVATE_CHAT + ((!ChatManager.blockPrivateChat) ? mResources.OFF : mResources.ON), 120062));
		GameCanvas.menu.startAt(myVector, 0);
	}




	private void actOpenAlertURL()
	{
		GameMidlet.flatForm(alertURL);
	}

	private void actUseItem()
	{
		GameCanvas.endDlg();
		Service.gI().useItem(indexSelect);
	}

	private void actBoxSort()
	{
		Service.gI().boxSort();
	}

	private void actCreateTeam()
	{
		Service.gI().createParty();
	}

	private void actRefreshFindTeam()
	{
		Service.gI().openFindParty();
	}

	private void actInputTeam()
	{
		if (indexRow >= 0 && indexRow < vPtMap.size())
		{
			Party party = (Party)vPtMap.elementAt(indexRow);
			if (party != null)
			{
				Service.gI().pleaseInputParty(party.name);
			}
		}
	}

	private void actsubMenuOrder_PK(int type)
	{
		switch (type)
		{
		case 1:
			Service.gI().changePk(0);
			break;
		case 2:
			Service.gI().changePk(Char.PK_NHOM);
			break;
		case 3:
			Service.gI().changePk(3);
			break;
		}
	}

	private void actCoinIn()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num > 10000000000000L)
		{
			num = 10000000000000L;
		}
		if (Char.getMyChar().xu <= 0L || num > Char.getMyChar().xu)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_IN);
			return;
		}
		Service.gI().boxCoinIn(num);
		GameCanvas.inputDlg.hide();
	}

	private void actionCoinTradeAccept()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (coinTrade + num > 1000000000000L)
		{
			GameCanvas.startOKDlg("Số Xu giao dịch tối đa 1.000.000.000.000 Xu!");
			return;
		}
		if (Char.getMyChar().xu <= 0L || num > Char.getMyChar().xu)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_IN1);
			return;
		}
		coinTrade += num;
		Char.getMyChar().xu -= num;
		GameCanvas.inputDlg.hide();
	}

	private void actCoinOut()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num > 10000000000000L)
		{
			num = 10000000000000L;
		}
		if (Char.getMyChar().xuInBox <= 0L || num > Char.getMyChar().xuInBox)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_OUT);
			return;
		}
		Service.gI().boxCoinOut(num);
		GameCanvas.inputDlg.hide();
	}

	private void actsubMenuOrder()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.PKS[0], 11000651));
		myVector.addElement(new Command(mResources.PKS[1], 11000652));
		myVector.addElement(new Command(mResources.PKS[3], 11000653));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actOrder()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ACTIONS[6], 1100067));
		myVector.addElement(new Command(mResources.ACTIONS[3], 1100062));
		myVector.addElement(new Command(mResources.ACTIONS[1], 1100063));
		myVector.addElement(new Command(mResources.ACTIONS[2], 1100064));
		myVector.addElement(new Command(mResources.ACTIONS[0], 1100065));
		myVector.addElement(new Command(mResources.ACTIONS[7], 1100068));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actrightItemInfo()
	{
		doCloseItemInfo();
		if (right != null)
		{
			right.performAction();
		}
	}

	private void actleftItemInfo()
	{
		doCloseItemInfo();
		if (left != null)
		{
			left.performAction();
		}
	}

	private void actmenuAttack(int idAction)
	{
		if (Char.getMyChar().charFocus != null && !Char.getMyChar().charFocus.isNhanbanz())
		{
			switch (idAction)
			{
			case 1:
				Service.gI().addParty(Char.getMyChar().charFocus.cName);
				break;
			case 2:
				Service.gI().tradeInvite(Char.getMyChar().charFocus.charID);
				break;
			case 3:
				Service.gI().testInvite(Char.getMyChar().charFocus.charID);
				break;
			case 4:
				Service.gI().addCuuSat(Char.getMyChar().charFocus.charID);
				break;
			case 5:
				doRescuedOtherChar(Char.getMyChar().charFocus.charID);
				break;
			case 6:
				Service.gI().addFriend(Char.getMyChar().charFocus.cName);
				break;
			case 7:
				Service.gI().viewInfo(Char.getMyChar().charFocus.cName);
				gI().resetButton();
				break;
			case 8:
				Service.gI().clanInvite(Char.getMyChar().charFocus.charID);
				break;
			case 9:
				Service.gI().clanPlease(Char.getMyChar().charFocus.charID);
				break;
			case 10:
				Char.isAResuscitate = !Char.isAResuscitate;
				Char.aCID = Char.getMyChar().charFocus.charID;
				break;
			}
		}
	}

	public void doRescuedOtherChar(int charID)
	{
		if (mSystem.currentTimeMillis() - timeLastBuff > 500)
		{
			Service.gI().buffLive(charID);
			timeLastBuff = mSystem.currentTimeMillis();
		}
		if ((TileMap.tileTypeAtPixel(Char.getMyChar().cx, Char.getMyChar().cy) & TileMap.T_TOP) == TileMap.T_TOP)
		{
			Char.getMyChar().setSkillPaint(sks[49], 0);
		}
		else
		{
			Char.getMyChar().setSkillPaint(sks[49], 1);
		}
	}

	private void actMenu41()
	{
		GameCanvas.startWaitDlg();
		ChatManager.gI().clear();
		Session_ME.gI().close();
		Timer.setTimer(null, 9999, 1000L);
	}

	private void actMenu4()
	{
		GameCanvas.startYesNoDlg(mResources.DOYOUWANTEXIT2, new Command(mResources.YES, 1100041), new Command(mResources.NO, 1));
	}

	public static int ResolveReviveLuongCost()
	{
		if (serverReviveLuongCost >= 0)
		{
			return serverReviveLuongCost;
		}
		int mapId = TileMap.mapID;
		if (mapId == 185 || mapId == 186)
		{
			return 1000;
		}
		if (mapId == 181 || mapId == 182 || mapId == 183 || mapId == 184 || mapId == 187 || mapId == 188)
		{
			return 500;
		}
		if (mapId >= 162 && mapId <= 165)
		{
			return 400;
		}
		if (mapId >= 134 && mapId <= 138)
		{
			return 200;
		}
		if (mapId >= 80 && mapId <= 90)
		{
			return 100;
		}
		return 5;
	}

	private void actDead()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.DIES[1], 110381));
		myVector.addElement(new Command(mResources.DIES[2], 110382));
		int reviveCost = ResolveReviveLuongCost();
		myVector.addElement(new Command("Hồi sinh tại chỗ (" + NinjaUtil.numberToString(reviveCost.ToString()) + " lượng)", 110383)); // GKK-PATCH
		GameCanvas.menu.startAt(myVector, 3);
	}
}
