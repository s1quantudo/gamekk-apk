using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void paintTask(mGraphics g)
	{
		if (!isPaintTask)
		{
			return;
		}
		indexRowMax = 0;
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.TASK[indexMenu], false);
		xstart = popupX + 10;
		ystart = popupY + 32;
		if (indexMenu == 0)
		{
			bool flag = false;
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 32, popupW, popupH - 40, true, 1);
			scrMain.setClip(g);
			if (Char.getMyChar().taskMaint != null)
			{
				int taskWrapW = GameCanvas.isPortraitUI() ? System.Math.Max(140, popupW - 26) : 9999;
				for (int i = 0; i < Char.getMyChar().taskMaint.names.Length; i++)
				{
					if (GameCanvas.isPortraitUI())
					{
						string[] nl = mFont.tahoma_7b_white.splitFontArray(Char.getMyChar().taskMaint.names[i], taskWrapW);
						for (int nli = 0; nli < nl.Length; nli++)
						{
							mFont.tahoma_7b_white.drawString(g, nl[nli], xstart, (i == 0 && nli == 0) ? (yPaint = ystart) : (yPaint += 12), 0);
							indexRowMax++;
						}
					}
					else
					{
						mFont.tahoma_7b_white.drawString(g, Char.getMyChar().taskMaint.names[i], xstart, yPaint = ystart, 0);
						indexRowMax++;
					}
				}
				int num = 0;
				string empty = string.Empty;
				for (int j = 0; j < Char.getMyChar().taskMaint.subNames.Length; j++)
				{
					if (Char.getMyChar().taskMaint.subNames[j] != null)
					{
						num = j;
						empty = "- " + Char.getMyChar().taskMaint.subNames[j];
						mFont subF = mFont.tahoma_7_white;
						if (Char.getMyChar().taskMaint.counts[j] != -1)
						{
							if (Char.getMyChar().taskMaint.index == j)
							{
								empty = empty + " " + Char.getMyChar().taskMaint.count + "/" + Char.getMyChar().taskMaint.counts[j];
								if (Char.getMyChar().taskMaint.count != Char.getMyChar().taskMaint.counts[j])
								{
									subF = mFont.tahoma_7_grey;
									if (!flag) { flag = true; subF = mFont.tahoma_7_yellow; }
								}
							}
							else if (Char.getMyChar().taskMaint.index > j)
							{
								empty = empty + " " + Char.getMyChar().taskMaint.counts[j] + "/" + Char.getMyChar().taskMaint.counts[j];
							}
							else
							{
								empty = empty + " 0/" + Char.getMyChar().taskMaint.counts[j];
								subF = mFont.tahoma_7_grey;
								if (!flag) { flag = true; subF = mFont.tahoma_7_yellow; }
							}
						}
						else if (Char.getMyChar().taskMaint.index <= j)
						{
							subF = mFont.tahoma_7_grey;
							if (!flag) { flag = true; subF = mFont.tahoma_7_yellow; }
						}
						if (GameCanvas.isPortraitUI())
						{
							string[] sl = subF.splitFontArray(empty, taskWrapW - 6);
							for (int sli = 0; sli < sl.Length; sli++)
							{
								subF.drawString(g, sl[sli], xstart + 5, yPaint += 12, 0);
								indexRowMax++;
							}
						}
						else
						{
							subF.drawString(g, empty, xstart + 5, yPaint += 12, 0);
							indexRowMax++;
						}
					}
					else if (Char.getMyChar().taskMaint.index <= j)
					{
						empty = "- " + Char.getMyChar().taskMaint.subNames[num];
						mFont mFont5 = mFont.tahoma_7_grey;
						if (!flag)
						{
							flag = true;
							mFont5 = mFont.tahoma_7_yellow;
						}
						mFont5.drawString(g, empty, xstart + 5, yPaint, 0);
					}
				}
				yPaint += 5;
				for (int k = 0; k < Char.getMyChar().taskMaint.details.Length; k++)
				{
					if (GameCanvas.isPortraitUI())
					{
						string[] dl = mFont.tahoma_7_white.splitFontArray(Char.getMyChar().taskMaint.details[k], taskWrapW);
						for (int dli = 0; dli < dl.Length; dli++)
						{
							mFont.tahoma_7_white.drawString(g, dl[dli], xstart, yPaint += 12, 0);
							indexRowMax++;
						}
					}
					else
					{
						mFont.tahoma_7_white.drawString(g, Char.getMyChar().taskMaint.details[k], xstart, yPaint += 12, 0);
						indexRowMax++;
					}
				}
			}
			else
			{
				sbyte taskMapId = getTaskMapId();
				sbyte taskNpcId = getTaskNpcId();
				string empty2 = string.Empty;
				if (taskMapId == -3 || taskNpcId == -3)
				{
					empty2 = mResources.DES_TASK[3];
				}
				else if (Char.getMyChar().taskMaint == null && Char.getMyChar().ctaskId == 9 && Char.getMyChar().nClass.classId == 0)
				{
					empty2 = mResources.TASK_INPUT_CLASS;
				}
				else
				{
					if (taskNpcId < 0 || taskMapId < 0)
					{
						return;
					}
					empty2 = mResources.DES_TASK[0] + Npc.arrNpcTemplate[taskNpcId].name + mResources.DES_TASK[1] + TileMap.mapNames[taskMapId] + mResources.DES_TASK[2];
				}
				string[] array = mFont.tahoma_7_white.splitFontArray(empty2, GameCanvas.isPortraitUI() ? System.Math.Max(150, popupW - 28) : 150);
				for (int l = 0; l < array.Length; l++)
				{
					if (l == 0)
					{
						mFont.tahoma_7_white.drawString(g, array[l], xstart + 5, yPaint = ystart, 0);
					}
					else
					{
						mFont.tahoma_7_white.drawString(g, array[l], xstart + 5, yPaint += 12, 0);
					}
					indexRowMax++;
				}
			}
			if (indexTitle == 1 && indexRow >= 0 && indexRowMax > 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, ystart + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 32, popupW, popupH - 44, true, 1);
		}
		else
		{
			if (indexMenu != 1)
			{
				return;
			}
			yPaint = ystart - 12;
			scrMain.setStyle(Char.getMyChar().taskOrders.size(), 12, popupX, popupY + 32, popupW, popupH - 44, true, 1);
			scrMain.setClip(g);
			indexRowMax = 0;
			for (int m = 0; m < Char.getMyChar().taskOrders.size(); m++)
			{
				TaskOrder taskOrder = (TaskOrder)Char.getMyChar().taskOrders.elementAt(m);
				mFont.tahoma_7b_white.drawString(g, taskOrder.name, xstart + 5, yPaint += 12, 0);
				string text2 = string.Empty;
				if (taskOrder.taskId == 0 || taskOrder.taskId == 3)
				{
					text2 = mResources.KILL + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 1)
				{
					text2 = mResources.KILLBOSS + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 2)
				{
					text2 = mResources.GIOITHIEU;
				}
				else if (taskOrder.taskId == 4)
				{
					text2 = mResources.KILLBOSS1 + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 5)
				{
					text2 = mResources.KILLBOSS2 + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 6)
				{
					text2 = mResources.KILLBOSS3;
				}
				if (taskOrder.taskId == 6)
				{
					if (taskOrder.count == taskOrder.maxCount)
					{
						mFont.tahoma_7_white.drawString(g, text2, xstart + 5, yPaint += 12, 0);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, text2, xstart + 5, yPaint += 12, 0);
					}
				}
				else if (taskOrder.count == taskOrder.maxCount)
				{
					mFont.tahoma_7_white.drawString(g, text2 + " " + taskOrder.count + "/" + taskOrder.maxCount, xstart + 5, yPaint += 12, 0);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, text2 + " " + taskOrder.count + "/" + taskOrder.maxCount, xstart + 5, yPaint += 12, 0);
				}
				indexRowMax += 3;
				inforW = popupW - 25;
				paintMultiLine(g, mFont.tahoma_7_white, taskOrder.description, xstart + 5, yPaint += 12, 0);
				yPaint += 12;
			}
			if (typeba > 0)
			{
				mFont.tahoma_7_white.drawString(g, mResources.noti_hiddenquest, xstart + 5, yPaint += 12, 0);
				switch (typeba)
				{
				case 1:
					mFont.tahoma_7_white.drawString(g, mResources.noti_aggressivepoint, xstart + 5, yPaint += 12, 0);
					break;
				case 2:
					mFont.tahoma_7_white.drawString(g, mResources.noti_cave, xstart + 5, yPaint += 12, 0);
					break;
				case 3:
					mFont.tahoma_7_white.drawString(g, mResources.noti_huntingwildbeast, xstart + 5, yPaint += 12, 0);
					break;
				case 4:
					mFont.tahoma_7_white.drawString(g, mResources.noti_upgrade, xstart + 5, yPaint += 12, 0);
					break;
				case 5:
					mFont.tahoma_7_white.drawString(g, mResources.noti_dailyquest, xstart + 5, yPaint += 12, 0);
					break;
				case 6:
					mFont.tahoma_7_white.drawString(g, mResources.noti_battlefield, xstart + 5, yPaint += 12, 0);
					break;
				case 7:
					mFont.tahoma_7_white.drawString(g, mResources.noti_sevenbeasts, xstart + 5, yPaint += 12, 0);
					break;
				case 8:
					mFont.tahoma_7_white.drawString(g, mResources.noti_luckycard, xstart + 5, yPaint += 12, 0);
					break;
				}
			}
			if (indexTitle == 1 && indexRow >= 0 && indexRowMax > 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, ystart + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			indexRowMax++;
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 32, popupW, popupH - 44, true, 1);
		}
	}

	public string[] splitMultiLine(mFont f, string str)
	{
		return f.splitFontArray(str, popupW - 20);
	}

	public void paintMultiLine(mGraphics g, mFont f, string[] arr, int x, int y, int align)
	{
		int num = y;
		for (int i = 0; i < arr.Length; i++)
		{
			string text = arr[i];
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					f = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					f = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					f = mFont.tahoma_7_green;
				}
			}
			if (i == 0)
			{
				f.drawString(g, text, x, y, align);
				continue;
			}
			f.drawString(g, text, x, y += 12, align);
			yPaint += 12;
			indexRowMax++;
		}
	}

	public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align)
	{
		int num = ((!GameCanvas.isTouch || GameCanvas.w < 320) ? 10 : 20);
		int num2 = y;
		string[] array = f.splitFontArray(str, inforW - num);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				f.drawString(g, array[i], x, y, align);
				continue;
			}
			f.drawString(g, array[i], x, y += 12, align);
			yPaint += 12;
			indexRowMax++;
		}
	}

	public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align, int width)
	{
		int num = y;
		string[] array = f.splitFontArray(str, width);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				f.drawString(g, array[i], x, y, align);
				continue;
			}
			f.drawString(g, array[i], x, y += 12, align);
			yPaint += 12;
			indexRowMax++;
		}
	}

	public void onChatFromMe(string text, string to)
	{
		MainFuctions.Chat(text);
        if (text.StartsWith("gt "))
        {
            int gtIdx;
            if (int.TryParse(text.Substring(3).Trim(), out gtIdx) && gtIdx >= 0 && gtIdx < vCharInMap.size())
            {
                Char @char = (Char)vCharInMap.elementAt(gtIdx);
                if (@char != null)
                {
                    Handle.Paint("Goto: " + @char.cName);
                    if (Math.abs(Char.getMyChar().cx - @char.cx) > 22 || Math.abs(Char.getMyChar().cy - @char.cy) > 22)
                    {
                        Char.Move(@char.cx, @char.cy);
                        Char.getMyChar().charFocus = @char;
                    }
                }
            }
            text = string.Empty;
        }
		if (text.Equals("angiaodien"))
		{
			hideInterface = !hideInterface;
		}
		if ((!isPaintTinNhan || GameCanvas.isTouch) && !Main.isPC)
		{
			ChatTextField.gI().isShow = false;
		}
		if (text.Equals(string.Empty))
		{
			return;
		}
		sbyte chatItemSource;
		int chatItemIndex;
		bool hasChatItem = TinNhan.TryTakePendingChatItemRef(text, out chatItemSource, out chatItemIndex);
		if (to.Equals(mResources.PUBLICCHAT[0]))
        {
            if (IsLocalAkCommand(text))
            {
                isTudanh = !isTudanh;
                akNextCheckMs = 0;
                ChatPopup.addChatPopupMultiLine("[NSO] Tự Đánh: " + (isTudanh ? "Bật" : "Tắt"), 1000, Char.getMyChar());
                return;
            }
            if (!Handle.ChatMod(text))
            {
                Service.gI().chat(text, hasChatItem, chatItemSource, chatItemIndex);
            }
            //Service.gI().chat(text);
        }
		else if (to.Equals(mResources.PARTYCHAT[0]))
		{
			if (vParty.size() == 0)
			{
				ChatManager.gI().getCurrentChatTab().addInfo(mResources.NOT_IN_PARTY);
			}
			else
			{
				Service.gI().chatParty(text, hasChatItem, chatItemSource, chatItemIndex);
			}
		}
		else if (to.Equals(mResources.GLOBALCHAT[0]))
		{
			Service.gI().chatGlobal(text, hasChatItem, chatItemSource, chatItemIndex);
		}
		else if (to.Equals(mResources.CLANCHAT[0]))
		{
			if (Char.getMyChar().cClanName.Equals(string.Empty))
			{
				ChatManager.gI().getCurrentChatTab().addInfo(mResources.NOT_IN_CLAN);
			}
			else
			{
				Service.gI().chatClan(text, hasChatItem, chatItemSource, chatItemIndex);
			}
		}
		else
		{
			ChatManager.gI().addChat(to, Char.getMyChar().cName, text, hasChatItem ? TinNhan.GetChatItemPreview(chatItemSource, chatItemIndex) : null);
			Service.gI().chatPrivate(to, text, hasChatItem, chatItemSource, chatItemIndex);
		}
	}

	public void onCancelChat()
	{
		if (!Main.isPC)
		{
			if (isPaintTinNhan)
			{
				doCloseAlert();
				ChatTextField.gI().center = null;
			}
		}
		else if (isPaintTinNhan)
		{
			ChatTextField.gI().center = null;
		}
	}

	public void openWeb(string strLeft, string strRight, string url, string title, string str)
	{
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;

		setPopupSize(FRAME_S_W, FRAME_S_H);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
		center = null;
		left = new Command(strLeft, 11068, url);
		right = new Command(strRight, 11069);
	}

	public void sendSms(string strLeft, string strRight, short port, string syntax, string title, string str)
	{
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;

		setPopupSize(FRAME_S_W, FRAME_S_H);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
		center = null;
		MyVector myVector = new MyVector();
		myVector.addElement(port + string.Empty);
		myVector.addElement(syntax);
		left = new Command(strLeft, 11074);
		right = new Command(strRight, 11075);
	}

	public void indexPointer(int x, int y, int numCols, int numRows, int title)
	{
		if (!isPaintUpPearl && !isPaintLuyenThach && !isPaintTinhluyen && !isPaintDichChuyen && !isPaintSplit && !isPaintTrade && !isPaintUpGrade && !isPaintConvert && !isPaintAuctionSale && !isPaintLuyenNgoc && !isPaintKhamNgoc && !isPaintGotNgoc && !isPaintThaoNgoc)
		{
			return;
		}
		int w = numCols * indexSize;
		int h = numRows * indexSize;
		scrMain.clear();
		if (!GameCanvas.isPointerHoldIn(x, y, w, h))
		{
			return;
		}
		indexTitle = title;
		if (!GameCanvas.isPointerClick)
		{
			return;
		}
		trans = false;
		int num = (GameCanvas.pxLast - x) / indexSize + (GameCanvas.pyLast - y) / indexSize * numCols;
		if (num / columns < rows)
		{
			indexSelect = num;
		}
		left = (center = null);
		if (isPaintTrade)
		{
			if (indexSelect < 0)
			{
				indexSelect = 11;
			}
			if (indexSelect > 11)
			{
				indexSelect = 11;
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			Sound.play(Sound.MBClick, 0.5f);
		}
		updateCommandForUI();
		if (GameCanvas.isPointerJustRelease && indexSelect >= 0 && CheckUiDoubleTap(10, 200 + title, indexSelect))
		{
			if (isPaintTrade && typeTrade == 0 && title == 1 && arrItemTradeMe != null && indexSelect < arrItemTradeMe.Length && arrItemTradeMe[indexSelect] != null)
			{
				actTradeMoveOut();
			}
			else if ((isPaintUpPearl || isPaintLuyenThach) && title == 1 && arrItemUpPeal != null && indexSelect < arrItemUpPeal.Length && arrItemUpPeal[indexSelect] != null)
			{
				actUpPearlMoveOut();
			}
			else if (isPaintUpGrade && !AutoUpgrade.isRunning && title == 2 && arrItemUpGrade != null && indexSelect < arrItemUpGrade.Length && arrItemUpGrade[indexSelect] != null)
			{
				actItemUpgradeMoveOut();
			}
			else if (isPaintConvert && title == 2 && indexSelect == 0 && arrItemConvert != null && arrItemConvert.Length > 2 && arrItemConvert[2] != null)
			{
				actItemConvertMoveOut2();
			}
			else if (isPaintKhamNgoc && title == 2 && arrItemUpGrade != null && indexSelect < arrItemUpGrade.Length && arrItemUpGrade[indexSelect] != null)
			{
				actKhamNgocMoveOut(2);
			}
			else if ((isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc) && title == 2 && arrItemSplit != null && indexSelect < arrItemSplit.Length && arrItemSplit[indexSelect] != null)
			{
				actTinhLuyenMoveOut();
			}
		}
	}

	private void domenuClan()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLAN[0], 11000661));
		myVector.addElement(new Command(mResources.CLAN[1], 11000662));
		myVector.addElement(new Command(mResources.CLAN[2], 11000663));
		myVector.addElement(new Command(mResources.CLAN[3], 11000664));
		myVector.addElement(new Command(mResources.CLAN[4], 11000666));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void changeTaskInfo()
	{
		if (indexMenu == 0)
		{
			indexMenu = 1;
		}
		else
		{
			indexMenu = 0;
		}
		indexRow = 0;
		idTypeTask = indexMenu;
	}

	private void viewMemberInfo()
	{
		Party party = (Party)vParty.elementAt(indexRow);
		if (party.c != null && party.c != Char.getMyChar())
		{
			Service.gI().viewInfo(party.c.cName);
			isPaintTeam = false;
			gI().resetButton();
		}
	}

	private void doShowClan()
	{
		arrClanInfo = (arrClanDongGop = null);
		isPaintClan = true;
		isRequestMember = true;
		isSortClanByPointWeek = false;
		arrClanInfo = (arrClanDongGop = null);
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		Service.gI().requestClanInfo();
	}

	public void doPhucLoi()
	{
		resetButton();
		PhucLoi.resetState();
		isPaintPhucLoi = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;
	}

	public void doTinNhan()
	{
		resetButton();
		isPaintTinNhan = true;
		isLockKey = true;
		TinNhan.ApplyFrameXLLayout();
		TinNhan.resetState();
		updateCommandForUI();
		right = null;
		center = null;
		left = null;
	}

	public void doHoatDong()
	{
		resetButton();
		isPaintHoatDong = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		HoatDong.resetState();
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		HoatDong.syncCommandBar();
	}

	public void doFlySwordUi(int w, int h)
	{
		resetButton();
		isPaintFlySwordUi = true;
		isLockKey = true;
		setPopupSize(w, h);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		FlySwordUi.syncCommandBar();
	}

	public void doRanking()
	{
		resetButton();
		Ranking.resetState();
		isPaintRanking = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;
	}

	public void doAdminPanel()
	{
		if (Char.getMyChar() == null || !Char.getMyChar().isAdmin)
		{
			return;
		}
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintAdminPanel = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		AdminPanel.resetState();
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;
	}

	public void doDameLog()
	{
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintDameLog = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		DameLogScr.syncCommandBar();
	}

	public void stopAllLocalAutoForOffline()
	{
		try
		{
			global::Functions.Auto.Handle.Abort();
		}
		catch (Exception)
		{
		}
		auto = 0;
		isTudanh = false;
		saveAuto = 0;
	}

	public void doOfflineAuto()
	{
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintOfflineAuto = true;
		isLockKey = true;
		setPopupSize(FRAME_XL_W, FRAME_XL_H);
		updateCommandForUI();
		left = null;
		center = null;
		right = null;
	}

	public void doOfflineAutoReport()
	{
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintOfflineAutoReport = true;
		isLockKey = true;
		setPopupSize(FRAME_XL_W, FRAME_XL_H);
		updateCommandForUI();
		left = null;
		center = null;
		right = null;
	}

	public void doClanList()
	{
		resetButton();
		isPaintClanList = true;
		isLockKey = true;
		indexRow = 0;
		indexRowMax = 0;
		setPopupSize(ClanList.POPUP_W, ClanList.POPUP_H);
		scrMain.clear();
		ClanList.setupScroll();
		updateCommandForUI();
		right = cmdCloseAll;
		left = new Command("Làm mới", 99901);
		ClanList.resetState();
		ClanList.updateButtons();
	}

	public void doClanJoinRequestList()
	{
		resetButton();
		isPaintClanList = true;
		isLockKey = true;
		indexRow = 0;
		indexRowMax = 0;
		setPopupSize(ClanList.REQUEST_POPUP_W, ClanList.REQUEST_POPUP_H);
		scrMain.clear();
		ClanList.setupScroll();
		updateCommandForUI();
		right = cmdCloseAll;
		left = null;
		center = null;
		ClanList.resetJoinRequestState();
		ClanList.updateButtons();
	}

	/// <summary>Gọi từ ClanList.onMessage khi server trả dữ liệu về.</summary>
	public void onClanListDataReceived()
	{
		ClanList.setupScroll();
	}

	public void updateKeyClanList()
	{
		ClanList.updateKey();
	}
	

	public void doDauGia()
	{
		resetButton();
		DauGiaScr.resetState();
		isDauGia = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;

	}

	private void doUnfocusChar()
	{
		Char.getMyChar().charFocus = null;
		Char.isManualFocus = false;
		cLastFocusID = -1;
		isPaintCharInMap = false;
		resetButton();
	}

	private void actTrangBiCenter()
	{
		indexRow = 0;
		scrMain.clear();
		if (typeViewInfo == 0)
		{
			typeViewInfo = 1;
		}
		else
		{
			typeViewInfo = 0;
		}
	}

	private void domenuClanNotice()
	{
		MyVector myVector = new MyVector();
		if (Char.getMyChar().ctypeClan == 3 || Char.getMyChar().ctypeClan == 4)
		{
			if (indexTitle == 1)
			{
				myVector.addElement(new Command(mResources.CLAN_MENU[8], 140044));
			}
			myVector.addElement(new Command(mResources.CLAN_MENU[2], 140041));
			myVector.addElement(new Command(mResources.CLAN_MENU[5], 140042));
			if (Char.getMyChar().ctypeClan == 4)
			{
				myVector.addElement(new Command(mResources.CLAN_MENU[4], 140043));
			}
			myVector.addElement(new Command(mResources.CHAR_ORDER[10] + ": " + ((!isViewClanInvite) ? mResources.ON : mResources.OFF), 11000665));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void domenuFindTeam()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.REFRESH, 110452));
		if (vPtMap.size() > 0)
		{
			myVector.addElement(new Command(mResources.INPUT_TEAM, 110451));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void domenuClanPermission()
	{
		Member member = (Member)vClan.elementAt(indexRow);
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLANS[1], 140091, member.name));
		myVector.addElement(new Command(mResources.CLANS[2], 140092, member.name));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void viewMemberClanInfo()
	{
		if (indexRow >= 0 && indexRow < vClan.size())
		{
			Member member = curMemberSelected();
			if (member != null && !member.name.Equals(string.Empty))
			{
				Service.gI().viewInfo(member.name);
				isPaintClan = false;
				gI().resetButton();
			}
		}
	}

	private void domenuFindTeamCenter()
	{
		Party party = (Party)vPtMap.elementAt(indexRow);
		if (party != null && !Char.getMyChar().cName.Equals(party.name))
		{
			MyVector myVector = new MyVector();
			myVector.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, party.name));
			myVector.addElement(new Command(mResources.CHAT, 12002, party.name));
			myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, party.name));
			GameCanvas.menu.startAt(myVector, 3);
		}
	}

	private void domenuClanLeader()
	{
		Member member = curMemberSelected();
		MyVector myVector = new MyVector();
		if (Char.getMyChar().ctypeClan == 4)
		{
			if (member.type != 4)
			{
				if (member.type != 3 && member.type != 2)
				{
					myVector.addElement(new Command(mResources.SET_TYPE_CLAN, 14009, member.name));
				}
				else
				{
					myVector.addElement(new Command(mResources.CLEAR_TYPE_CLAN, 140093, member.name));
				}
				if (TileMap.mapID == 98 || TileMap.mapID == 104)
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[7], 140096, member.name));
				}
				else
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[6], 140095, member.name));
				}
				myVector.addElement(new Command(mResources.FIRED_CLAN, 140094, member.name));
			}
			myVector.addElement(new Command(mResources.CONFIG, 14007));
		}
		else if (Char.getMyChar().ctypeClan == 3)
		{
			if (member.type != 4 && !member.name.Equals(Char.getMyChar().cName))
			{
				myVector.addElement(new Command(mResources.FIRED_CLAN, 140094, member.name));
				if (TileMap.mapID == 98 || TileMap.mapID == 104)
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[7], 140096, member.name));
				}
				else
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[6], 140095, member.name));
				}
			}
			myVector.addElement(new Command(mResources.CONFIG, 14007));
			myVector.addElement(new Command(mResources.CLAN_MENU[1], 14008, member.name));
		}
		else
		{
			myVector.addElement(new Command(mResources.CONFIG, 14007));
			myVector.addElement(new Command(mResources.CLAN_MENU[1], 14008, member.name));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private bool isHaveVanBienLenh()
	{
		for (int i = 0; i < Char.getMyChar().arrItemBag.Length; i++)
		{
			Item item = Char.getMyChar().arrItemBag[i];
			if (item != null && item.template.id == 279 && item.template.level <= Char.getMyChar().clevel)
			{
				return true;
			}
		}
		return false;
	}

	private void actSetClanCommand(string mName)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CHAR_ORDER[6], 110805));
		myVector.addElement(new Command(mResources.CHAT, 12002, mName));
		myVector.addElement(new Command(mResources.PT, 110791, mName));
		myVector.addElement(new Command(mResources.MOVETO, 14020, mName));
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, mName));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void doCharFocusList()
	{
		MyVector filtered = getFilteredCharsInMap();
		if (indexRow >= 0 && indexRow < filtered.size())
		{
			Char obj = (Char)filtered.elementAt(indexRow);
			if (obj != null && !obj.isNhanbanz())
			{
				cLastFocusID = obj.charID;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().itemFocus = null;
				Char.isManualFocus = true;
				isPaintCharInMap = false;
				Char.getMyChar().charFocus = obj;
			}
		}
		resetButton();
	}

	private void actSetPartyCommand(string partyName)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[0], 110801));
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[1], 110802));
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, partyName));
		myVector.addElement(new Command(mResources.CHAR_ORDER[7], 12002, partyName));
		myVector.addElement(new Command(mResources.CHAR_ORDER[6], 110804));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actdoKyNang()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 140011));
		myVector.addElement(new Command(mResources.UPPOINTS, 140012));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetDeleteFriend(string friendName)
	{
		GameCanvas.startYesNoDlg(mResources.CONFIRM_REMOVE_FRIEND, new Command(mResources.YES, 1107921, friendName), new Command(mResources.NO, 1));
	}

	private void actSetFriendCommand()
	{
		Friend friend = (Friend)vFriend.elementAt(indexRow);
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, friend.friendName));
		myVector.addElement(new Command(mResources.CHAT, 12002, friend.friendName));
		if (friend.type == 4)
		{
			myVector.addElement(new Command(mResources.ACCEPT, 1107931, friend.friendName));
			myVector.addElement(new Command(mResources.CANCEL, 1107932, friend.friendName));
		}
		else
		{
			myVector.addElement(new Command(mResources.PT, 110791, friend.friendName));
			myVector.addElement(new Command(mResources.MOVETO, 14020, friend.friendName));
			myVector.addElement(new Command(mResources.DELETE, 110792, friend.friendName));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetRankedListCommand(sbyte index)
	{
		if (indexRow < 0 || indexRow >= vList.size())
		{
			return;
		}
		Ranked ranked = null;
		try
		{
			ranked = (Ranked)vList.elementAt(indexRow);
			string empty = string.Empty;
			empty = ((ranked == null) ? "raned=null" : ranked.name);
			Service.gI().requestRanked(index, empty);
			resetButton();
		}
		catch (Exception)
		{
		}
	}

	private void actSetDunListCommand()
	{
		if (indexRow >= 0 && indexRow < vList.size())
		{
			int id = ((DunItem)vList.elementAt(indexRow)).id;
			Service.gI().requestMatchInfo(id);
		}
	}

	private void actSetEnemiesCommand()
	{
		Friend friend = (Friend)vEnemies.elementAt(indexRow);
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CHAT, 12002, friend.friendName));
		myVector.addElement(new Command(mResources.PT, 11076, friend.friendName));
		myVector.addElement(new Command(mResources.MOVETO, 14020, friend.friendName));
		myVector.addElement(new Command(mResources.DELETE, 11077, friend.friendName));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actConfirmRemoveFriend(string strFriendNameDel)
	{
		GameCanvas.startYesNoDlg(mResources.CONFIRM_REMOVE_FRIEND, new Command(mResources.YES, 110771, strFriendNameDel), new Command(mResources.NO, 1));
	}

	private void actSendSMSRight()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actSendSMSLeft(short port, string syntax)
	{
		NinjaUtil.sendMsDK(syntax, port);
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	public void paintThanThu_Clan(mGraphics g)
	{
		try
		{
			setInfoThanThu();
			Clan_ThanThu clan_ThanThu = ((clan_thanthu.size() <= 0 || indexThanThu > clan_thanthu.size()) ? null : ((Clan_ThanThu)clan_thanthu.elementAt(indexThanThu)));
			if (clan_ThanThu == null)
			{
				g.setColor(13606712);
				g.drawRect(xRecThanThu - 1, yRecThanThu - 1, wRecThanThu + 1, hRecThanThu + 1);
				g.setClip(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
				g.setColor(6425);
				g.fillRect(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
				return;
			}
			mFont.tahoma_7b_white.drawString(g, clan_ThanThu.name, GameCanvas.hw, yThanThu + 30, 2);
			g.setColor(13606712);
			g.drawRect(xRecThanThu - 1, yRecThanThu - 1, wRecThanThu + 1, hRecThanThu + 1);
			g.setClip(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
			g.setColor(6425);
			g.fillRect(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
			SmallImage.drawSmallImage(g, clan_ThanThu.idThanThu, xRecThanThu + wRecThanThu / 2, yRecThanThu + hRecThanThu / 2 - 10, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			resetTranslate(g);
			if (clan_ThanThu.time_aptrung >= 0)
			{
				strTime = Res.getTimeCountDown(clan_ThanThu.timeStartThanThu, clan_ThanThu.time_aptrung);
				if (!strTime.Equals(string.Empty))
				{
					mFont.tahoma_7_yellow.drawString(g, clan_ThanThu.str_trungno + " " + strTime, xRecThanThu, yExpThanThu + 15, 0);
				}
				else
				{
					countSendRequests--;
					if (countSendRequests <= 0)
					{
						Service.gI().requestClanItem();
						countSendRequests = 100;
					}
				}
			}
			else
			{
				for (int i = 0; i < clan_ThanThu.stars; i++)
				{
					SmallImage.drawSmallImage(g, 628, xThanThu + 95 + i * 12 - clan_ThanThu.stars * 6, yThanThu + 50, 0, mGraphics.HCENTER | mGraphics.VCENTER);
				}
				int w = clan_ThanThu.curExp * wExpThanThu / clan_ThanThu.maxExp;
				g.setColor(2506246);
				g.fillRect(xExpThanThu, yExpThanThu, wExpThanThu, hExpThanThu);
				g.setColor(371981);
				g.fillRect(xExpThanThu, yExpThanThu, w, hExpThanThu);
				g.setColor(13606712);
				g.drawRect(xExpThanThu, yExpThanThu, wExpThanThu, hExpThanThu);
				mFont.tahoma_7_white.drawString(g, clan_ThanThu.curExp + "/" + clan_ThanThu.maxExp, xExpThanThu + wExpThanThu / 2, yExpThanThu - 2, 2);
				for (int j = 0; j < clan_ThanThu.vecInfo.size(); j++)
				{
					string st = (string)clan_ThanThu.vecInfo.elementAt(j);
					mFont.tahoma_7_yellow.drawString(g, st, xRecThanThu + wRecThanThu / 2, yExpThanThu + 15 + j * 10, 2);
				}
			}
			for (int k = 0; k < clan_thanthu.size(); k++)
			{
				Clan_ThanThu clan_ThanThu2 = ((clan_thanthu.size() <= 0 || k > clan_thanthu.size()) ? null : ((Clan_ThanThu)clan_thanthu.elementAt(k)));
				if (clan_ThanThu2 != null)
				{
					g.setColor(0);
					g.fillRect(xSelectThanThu + k * (wSelectThanThu + 5) - wSelectThanThu / 2, ySelectThanThu - wSelectThanThu / 2, wSelectThanThu, wSelectThanThu);
					SmallImage.drawSmallImage(g, 154, xSelectThanThu + k * (wSelectThanThu + 5), ySelectThanThu, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					g.setColor(12281361);
					g.drawRect(xSelectThanThu + k * (wSelectThanThu + 5) - wSelectThanThu / 2, ySelectThanThu - wSelectThanThu / 2, wSelectThanThu, wSelectThanThu);
					SmallImage.drawSmallImage(g, clan_ThanThu2.idIconItem, xSelectThanThu + k * (wSelectThanThu + 5), ySelectThanThu, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
			}
			g.setColor(16777215);
			g.drawRect(xSelectThanThu + indexThanThu * (wSelectThanThu + 5) - wSelectThanThu / 2, ySelectThanThu - wSelectThanThu / 2, wSelectThanThu, wSelectThanThu);
		}
		catch (Exception)
		{
		}
	}

	public void setInfoThanThu()
	{
		indexRowMax = 1;
		wThanThu = popupW;
		hThanThu = popupH;
		xThanThu = popupX;
		yThanThu = popupY;
		xRecThanThu = xThanThu + 25;
		yRecThanThu = yThanThu + 60;
		wRecThanThu = wThanThu - 50;
		hRecThanThu = 70;
		wExpThanThu = wThanThu - 49;
		hExpThanThu = 10;
		xExpThanThu = GameCanvas.hw - wExpThanThu / 2;
		yExpThanThu = yRecThanThu + hRecThanThu - hExpThanThu;
		wSelectThanThu = 18;
		xSelectThanThu = GameCanvas.hw - (clan_thanthu.size() - 1) * ((wSelectThanThu + 5) / 2);
		ySelectThanThu = yThanThu + hThanThu - wSelectThanThu / 2 - 5;
	}

	public void addInfo_ThanThu(Clan_ThanThu thanthu)
	{
		clan_thanthu.addElement(thanthu);
	}

	public void clearVecThanThu()
	{
		clan_thanthu.removeAllElements();
	}

	public void updateKeyThanThu()
	{
		if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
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
		else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
		{
			indexThanThu--;
			if (indexThanThu < 0)
			{
				indexThanThu = 0;
			}
		}
		else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
		{
			indexThanThu++;
			if (indexThanThu > clan_thanthu.size() - 1)
			{
				indexThanThu = (sbyte)(clan_thanthu.size() - 1);
			}
		}
	}

	public void updateTouchThanThu()
	{
		int num = xSelectThanThu - wSelectThanThu / 2;
		int y = ySelectThanThu - wSelectThanThu / 2;
		int w = (wSelectThanThu + 5) * clan_thanthu.size();
		int h = wSelectThanThu;
		if (GameCanvas.isPointerHoldIn(num, y, w, h))
		{
			int num2 = (GameCanvas.px - num) / (wSelectThanThu + 5);
			if (num2 >= 0 && num2 < clan_thanthu.size())
			{
				indexThanThu = (sbyte)num2;
			}
		}
	}
}
