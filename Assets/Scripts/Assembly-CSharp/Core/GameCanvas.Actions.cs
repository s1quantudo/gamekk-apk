using System;
using UnityEngine;

public partial class GameCanvas
{

	public void resetToLoginScr()
	{
		isLoading = false;
		resetToLoginScrz = true;
	}

	public static bool isPointer(int x, int y, int w, int h)
	{
		if (!isPointerDown && !isPointerJustRelease)
		{
			return false;
		}
		if (px >= x && px <= x + w && py >= y && py <= y + h)
		{
			return true;
		}
		return false;
	}

	public void perform(int idAction, object p)
	{
		switch (idAction)
		{
		case 8891:
			Service.gI().sendUIConfirmID(0);
			currentDialog = null;
			break;
		case 8881:
		{
			string url = (string)p;
			NinjaUtil.downloadGame(url);
			currentDialog = null;
			break;
		}
		case 8882:
			currentDialog = null;
			break;
		case 8883:
		{
			short port = (short)((MyVector)p).elementAt(0);
			string syntax = (string)((MyVector)p).elementAt(0);
			NinjaUtil.sendMsDK(syntax, port);
			currentDialog = null;
			break;
		}
		case 8884:
			endDlg();
			LoginScr.isAutoLogin = false;
			selectsvScr.switchToMe();
			break;
		case 8885:
			GameMidlet.instance.exit();
			break;
		case 8886:
			startYesNoDlg(mResources.NEW_ACC_ARLET, new Command(mResources.COUNTINUE, instance, 8880, null), new Command(mResources.NO, instance, 8882, null));
			break;
		case 8880:
			endDlg();
			selectsvScr.switchToMe();
			break;
		case 8887:
		{
			GameCanvas.currentDialog = null;
			int charId2 = (int)p;
			Service.gI().addPartyAccept(charId2);
			break;
		}
		case 8888:
		{
			int charId = (int)p;
			Service.gI().addPartyCancel(charId);
			endDlg();
			break;
		}
		case 8889:
		{
			string str = (string)p;
			endDlg();
			Service.gI().acceptPleaseParty(str);
			break;
		}
		case 88810:
		{
			int playerMapId = (int)p;
			endDlg();
			Service.gI().acceptInviteTrade(playerMapId);
			break;
		}
		case 88811:
			endDlg();
			Service.gI().cancelInviteTrade();
			break;
		case 88812:
		{
			Char obj = (Char)p;
			endDlg();
			Service.gI().acceptInviteTest(obj.charID);
			break;
		}
		case 88813:
		{
			endDlg();
			Item[] items2 = (Item[])p;
			Service.gI().crystalCollect(items2);
			break;
		}
		case 88814:
		{
			Item[] items = (Item[])p;
			endDlg();
			Service.gI().crystalCollectLock(items);
			break;
		}
		case 88815:
			GameScr.gI().doUpgrade();
			break;
		case 88816:
			Service.gI().sendCardInfo(input2Dlg.tfInput.getText(), input2Dlg.tfInput2.getText());
			endDlg();
			break;
		case 88817:
			if (Char.getMyChar().npcFocus != null)
			{
				Service.gI().menu(0, Char.getMyChar().npcFocus.template.npcTemplateId, menu.menuSelectedItem, 0);
			}
			else
			{
				Service.gI().menu(0, 0, menu.menuSelectedItem, 0);
			}
			break;
		case 888181:
		{
			short idRe = (short)p;
			Service.gI().SendCapcha(idRe, inputDlg.tfInput.getText());
			testCapcha = null;
			endDlg();
			break;
		}
		case 88818:
		{
			short menuId3 = (short)p;
			Service.gI().textBoxId(menuId3, inputDlg.tfInput.getText());
			endDlg();
			break;
		}
		case 88819:
		{
			short menuId2 = (short)p;
			Service.gI().menuId(menuId2);
			GameScr.gI().doCloseAlert();
			break;
		}
		case 88820:
		{
			string[] array = (string[])p;
			if (Char.getMyChar().npcFocus == null)
			{
				break;
			}
			int menuSelectedItem = menu.menuSelectedItem;
			if (array.Length > 1)
			{
				MyVector myVector = new MyVector();
				for (int i = 0; i < array.Length - 1; i++)
				{
					myVector.addElement(new Command(array[i + 1], instance, 88821, menuSelectedItem));
				}
				menu.startAt(myVector, 3);
			}
			else
			{
				ChatPopup.addChatPopup(string.Empty, 1, Char.getMyChar().npcFocus);
				Service.gI().menu(0, Char.getMyChar().npcFocus.template.npcTemplateId, menuSelectedItem, 0);
			}
			break;
		}
		case 88821:
		{
			int menuId = (int)p;
			ChatPopup.addChatPopup(string.Empty, 1, Char.getMyChar().npcFocus);
			Service.gI().menu(0, Char.getMyChar().npcFocus.template.npcTemplateId, menuId, menu.menuSelectedItem);
			break;
		}
		case 88822:
			ChatPopup.addChatPopup(string.Empty, 1, Char.getMyChar().npcFocus);
			Service.gI().menu(0, Char.getMyChar().npcFocus.template.npcTemplateId, menu.menuSelectedItem, 0);
			break;
		case 88823:
			startOKDlg(mResources.SENTMSG);
			break;
		case 88824:
			startOKDlg(mResources.NOSENDMSG);
			break;
		case 88825:
			startOKDlg(mResources.SENT_SUCCESS1, false);
			break;
		case 88826:
			startOKDlg(mResources.NOT_SENT_SUCCESS, false);
			break;
		case 88827:
			startOKDlg(mResources.SENT_SUCCESS2);
			break;
		case 88828:
			startOKDlg(mResources.SENT_UNSUCCESS);
			break;
		case 88829:
		{
			string text10 = inputDlg.tfInput.getText();
			if (!text10.Equals(string.Empty))
			{
				Service.gI().changeName(text10, (int)p);
				startWaitDlg();
			}
			break;
		}
		case 88830:
		{
			int playerMapId2 = (int)p;
			endDlg();
			Service.gI().acceptInviteClan(playerMapId2);
			break;
		}
		case 88831:
		{
			int playerMapId2 = (int)p;
			endDlg();
			Service.gI().acceptPleaseClan(playerMapId2);
			break;
		}
		case 88832:
		{
			string text9 = inputDlg.tfInput.getText();
			endDlg();
			if (!text9.Equals(string.Empty))
			{
				Service.gI().changeClanAlert(text9);
			}
			break;
		}
		case 88833:
		{
			string text8 = inputDlg.tfInput.getText();
			endDlg();
			if (text8.Equals(string.Empty))
			{
				break;
			}
			try
			{
				int num6 = int.Parse(text8);
				if (Char.getMyChar().xu < num6 || num6 < 0)
				{
					InfoMe.addInfo(mResources.NOT_ENOUGH_XU, 20, mFont.tahoma_7_yellow);
				}
				else
				{
					Service.gI().inputCoinClan(num6);
				}
				break;
			}
			catch (Exception)
			{
				break;
			}
		}
		case 88834:
		{
			string text7 = inputDlg.tfInput.getText();
			endDlg();
			if (text7.Equals(string.Empty))
			{
				break;
			}
			try
			{
				int num5 = int.Parse(text7);
				if (num5 > 0)
				{
					Service.gI().outputCoinClan(num5);
				}
				break;
			}
			catch (Exception)
			{
				break;
			}
		}
		case 88835:
		{
			int num3 = int.Parse((string)p);
			string rawSplit = (inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
			int num4 = 0;
			bool okSplit = int.TryParse(rawSplit, out num4);
			currentDialog = null;
			if (!okSplit || num4 < 1 || num4 > 9900000 || Char.getMyChar().arrItemBag[num3] == null || num4 >= Char.getMyChar().arrItemBag[num3].quantity)
			{
				startOKDlg(mResources.INVALID_NUMSPLIT);
			}
			else
			{
				Service.gI().inputNumSplit(num3, num4);
			}
			break;
		}
		case 88836:
			inputDlg.tfInput.setMaxTextLenght(6);
			inputDlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.ACCEPT, instance, 888361, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 888361:
		{
			string text6 = inputDlg.tfInput.getText();
			endDlg();
			if (text6.Length < 6 || text6.Equals(string.Empty))
			{
				startOKDlg(mResources.ALERT_PRIVATE_PASS_1);
				break;
			}
			try
			{
				Service.gI().activeAccProtect(int.Parse(text6));
				break;
			}
			catch (Exception)
			{
				startOKDlg(mResources.ALERT_PRIVATE_PASS_2);
				break;
			}
		}
		case 88837:
		{
			string text5 = inputDlg.tfInput.getText();
			inputDlg.tfInput.setMaxTextLenght(500);
			endDlg();
			try
			{
				Service.gI().openLockAccProtect(int.Parse(text5.Trim()));
				break;
			}
			catch (Exception)
			{
				break;
			}
		}
		case 88838:
		{
			string text3 = input2Dlg.tfInput.getText().Trim();
			string text4 = input2Dlg.tfInput2.getText().Trim();
			endDlg();
			if (text3.Length < 6 || text4.Length < 6)
			{
				startOKDlg(mResources.ALERT_PRIVATE_PASS_1);
				break;
			}
			try
			{
				int num = int.Parse(text3);
				int num2 = int.Parse(text4);
				if (num < 99999 || num2 < 99999)
				{
					startOKDlg(mResources.ALERT_PRIVATE_PASS_3);
				}
				else
				{
					Service.gI().updateActive(num, num2);
				}
				break;
			}
			catch (Exception)
			{
				startOKDlg(mResources.ALERT_PRIVATE_PASS_2);
				break;
			}
		}
		case 88839:
		{
			string text2 = inputDlg.tfInput.getText();
			endDlg();
			try
			{
				int.Parse(text2);
				startYesNoDlg(mResources.CANCEL_PROTECT, 888391, text2, 8882, null);
				break;
			}
			catch (Exception)
			{
				InfoMe.addInfo(mResources.ALERT_PRIVATE_PASS_4, 20, mFont.tahoma_7_yellow);
				break;
			}
		}
		case 888391:
			try
			{
				endDlg();
				int pass = int.Parse((string)p);
				Service.gI().clearAccProtect(pass);
				break;
			}
			catch (Exception)
			{
				break;
			}
		case 88840:
		{
			Char obj = (Char)p;
			endDlg();
			Service.gI().acceptInviteTestDun(obj.charID);
			break;
		}
		case 88841:
		{
			Char obj = (Char)p;
			endDlg();
			Service.gI().acceptInviteTestGT(obj.charID);
			break;
		}
		case 88842:
			Service.gI().acceptClanBattlefield();
			break;
		case 88843:
		{
			string text = inputDlg.tfInput.getText();
			endDlg();
			if (text.Equals(string.Empty))
			{
				startOKDlg(mResources.INVALID_NUM);
			}
			else
			{
				Service.gI().sendClanItem(text);
			}
			break;
		}
		case 8890:
			endDlg();
			Service.gI().sendUIConfirmID((int)p);
			break;
		case 1608:
			Service.gI().ChucTet(input2Dlg.tfInput.getText(), input2Dlg.tfInput2.getText(), 0);
			endDlg();
			break;
		case 16081:
			Service.gI().ChucTet(input2Dlg.tfInput.getText(), input2Dlg.tfInput2.getText(), 1);
			endDlg();
			break;
		case 1700:
			Service.gI().luckyDraw(100, inputDlg.tfInput.getText(), GameScr.typeLucky_Draw);
			endDlg();
			break;
		case 1800:
			DCTK.onBetInput(inputDlg.tfInput.getText());
			endDlg();
			break;
		}
	}

	protected void sizeChanged(int w, int h)
	{
	}

	public static void updateTimeplay()
	{
		wStr = mFont.tahoma_7b_yellow.getWidth(mResources.kiemduyet);
		if (wStr > w)
		{
			xKd--;
			if (xKd < -440)
			{
				xKd = w;
			}
		}
	}

	public static void initTime()
	{
	}

	public static void paintKiemduyetTime(mGraphics g)
	{
		if (isKiemduyet)
		{
			updateTimeplay();
			g.setColor(0);
			g.fillRect(0, yKd, w, 16);
			mFont.tahoma_7b_yellow.drawString(g, mResources.kiemduyet, xKd, yKd, 0);
		}
	}

	public static string converSecon2hours(int totalSeconds)
	{
		int num = totalSeconds % 60;
		int num2 = totalSeconds / 60;
		int num3 = num2 % 60;
		int num4 = num2 / 60;
		return num4 + ":" + num3;
	}
}
