using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void createConfirm(string[] menu, Npc npc)
	{
		resetButton();
		isLockKey = true;
		left = new Command(menu[0], 130011, npc);
		right = new Command(menu[1], 130012, npc);
	}

	public void createMenu(string[] menu, Npc npc)
	{
		MyVector myVector = new MyVector();
		for (int i = 0; i < menu.Length; i++)
		{
			myVector.addElement(new Command(menu[i], 11057, npc));
		}
		GameCanvas.menu.startAt(myVector, 2);
	}

	public void doBag()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 0;
		doMiniMenuInforMe();
	}

	public void doskill()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 1;
		doMiniMenuInforMe();
	}

	public void doTiemnangMe()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 2;
		doMiniMenuInforMe();
	}

	public void doInfo()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 3;
		doMiniMenuInforMe();
	}

	public void doTrangbi()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 4;
		doMiniMenuInforMe();
	}

	public void doThucuoi()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 5;
		doMiniMenuInforMe();
	}

	public void doBiJuu()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 6;
		indexBijuuMenu = 0;
		doMiniMenuInforMe();
	}

	public void doBiJuu_Point()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 6;
		indexBijuuMenu = 1;
		doMiniMenuInforMe();
	}

	public void doBiJuu_Skill()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 6;
		indexBijuuMenu = 2;
		doMiniMenuInforMe();
	}

	private void initCommand()
	{
		cmdBijuuAddPoint = new Command(mResources.ADD, 5043);
		cmdBijuuSkillUp = new Command(mResources.ADD, 5053);
		cmdAddFriend = new Command(mResources.ACCEPT, 11002);
		cmdSkillUp = new Command(mResources.ADD, 11003);
		cmdGangTayNuView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11004);
		cmdGangTayNuBuy = new Command(mResources.BUY, 11005);
		cmdPotentialAdd = new Command(mResources.ADD, 11006);
		cmdGangTayNamView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11007);
		cmdGangTayNamBuy = new Command(mResources.BUY, 11008);
		cmdAoNuView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11009);
		cmdAoNuBuy = new Command(mResources.BUY, 11010);
		cmdAoNamView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11011);
		cmdAoNamBuy = new Command(mResources.BUY, 11012);
		cmdNonNuView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11013);
		cmdNonNuBuy = new Command(mResources.BUY, 11014);
		cmdNonNamView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11015);
		cmdNonNamBuy = new Command(mResources.BUY, 11016);
		cmdStoreFashionView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 13001);
		cmdStoreLockBuy = new Command(mResources.BUY, 11018);
		cmdStoreFashionBuy = new Command(mResources.BUY, 13002);
		cmdStoreView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11019);
		cmdStoreBuy = new Command(mResources.BUY, 11020);
		cmdEliteShopBuy = new Command(mResources.BUY, 14022);
		cmdEliteShopView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14023);
		cmdClanStoreView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14018);
		cmdClanStoreBuy = new Command(mResources.BUY, 14019);
		cmdClanContribute = new Command(mResources.CLAN_MENU[3], 14010);
		cmdCloseAll = new Command(mResources.CLOSE, 11021);
		cmdBagSelectItem = new Command(mResources.SELECT, 11022);
		cmdBagViewItemInfo = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11023);
		cmdBagThrowItem = new Command(mResources.THROW, 11024);
		cmdBagSplitItem = new Command(mResources.SPLIT, 110244);
		cmdItemInfoClose = new Command(mResources.CLOSE, 11025);
		cmdBagUseItem = new Command(mResources.USE, 11026);
		cmdBagSortItem = new Command(mResources.SORT, 110221);
		cmdTradeSelectInList = new Command(mResources.SELECT, 11027);
		cmdTradeSelectInBag = new Command(mResources.SELECT, 11028);
		cmdTradeSelectItem = new Command(mResources.SELECT, 11029);
		cmdTradeViewItemInfo = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11030);
		cmdback = new Command(mResources.BACK, 11021);
		menu = new Command(mResources.MENU, 11000);
		cmdFocus = new Command(string.Empty, 11001);
		cmdTradeLock = new Command(mResources.LOCK1, 11032);
		cmdTradeAccept = new Command(mResources.ACCEPT, 11033);
		cmdUpgradeMoveOut = new Command(mResources.MOVEOUT, 11034);
		cmdConvertMoveOut = new Command(mResources.MOVEOUT, 14014);
		cmdSplitMoveOut = new Command(mResources.MOVEOUT, 11035);
		cmdTradeSendMoney = new Command(mResources.SENDMONEY, 11036);
		cmdTradeMoveOut = new Command(mResources.MOVEOUT, 11037);
		cmdKhamNgocMoveOut_Ngoc = new Command(mResources.MOVEOUT, 339);
		cmdKhamNgocMoveOut_Item = new Command(mResources.MOVEOUT, 340);
		cmdKhamNgocMoveOut_Stone = new Command(mResources.MOVEOUT, 343);
		cmdGiaoDoMoveOut = new Command(mResources.MOVEOUT, 402);
		cmd240 = new Command("240", 110381);
		cmd360 = new Command("360", 1103911);
		cmdallmap = new Command("Toàn Map", 110401);
		cmdTrangbi2 = new Command(mResources.tbi2, 2003);
		cmdTrangbi2.setpos(GameCanvas.getVisibleWidth() / 2 - mScreen.cmdW / 2, GameCanvas.getCmdBarY());
		menu.img = imgMenu;
		
	}

	protected void doCloseItemInfo()
	{
		if (!hasLiveItemInfoPane() || (isPaintInfoMe && indexMenu > 0 && indexMenu < 4) || (isPaintClan && indexMenu == 0))
		{
			isPaintItemInfo = false;
		}
		isViewNext = false;
		if (isPaintUI())
		{
			updateCommandForUI();
			right = cmdCloseAll;
		}
		else
		{
			setLCR();
		}
	}

	public void doUpPotential()
	{
		if ((indexTitle > 0 && indexTitle <= 4) || GameCanvas.isTouch)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdPotentialAdd, TField.INPUT_TYPE_NUMERIC);
		}
	}

	public void doUpSkill()
	{
		if (indexTitle > 0 && indexTitle <= 4)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdSkillUp, TField.INPUT_TYPE_NUMERIC);
		}
	}

	public void doAddFriend()
	{
		if (isPaintFriend)
		{
			GameCanvas.inputDlg.show(mResources.BE_FRIEND_WITH, cmdAddFriend, TField.INPUT_TYPE_ANY);
		}
	}

	private void ensureMountSlotCoords()
	{
		if (xMounts == null || xMounts.Length < 5)
		{
			xMounts = new int[5];
		}
		if (yMounts == null || yMounts.Length < 5)
		{
			yMounts = new int[5];
		}
		if (GameCanvas.isPortraitUI())
		{
			int boxX = popupX + (popupW - 168) / 2;
			xstart = boxX + 2;
			ystart = popupY + 33;
		}
		else
		{
			xstart = popupX + 5;
			ystart = popupY + 35;
		}
		xMounts[0] = xstart + 5;
		yMounts[0] = ystart + 35;
		xMounts[1] = xstart + 5;
		yMounts[1] = ystart + 70;
		xMounts[2] = xstart + 131;
		yMounts[2] = ystart + 35;
		xMounts[3] = xstart + 131;
		yMounts[3] = ystart + 70;
		xMounts[4] = xMounts[0] + indexSize + 7;
		yMounts[4] = yMounts[0] - 5;
	}

	public void doMiniMenuInforMe()
	{
		isPaintInfoMe = true;
		// Khung L chuẩn OCD: 355 x 215 px cho toàn bộ Hành trang, Trang bị, Kỹ năng, Tiềm năng, Thông tin, Thú cưỡi, Vĩ thú
		setPopupSize(FRAME_L_W, FRAME_L_H);
		setLCR();
		if (indexMenu == 3 && currentCharViewInfo.charID == Char.getMyChar().charID)
		{
			Service.gI().viewInfo(currentCharViewInfo.cName);
		}
		if (indexMenu == 5 || indexMenu == 6)
		{
			ensureMountSlotCoords();
		}
		if (indexMenu == 6 && indexBijuuMenu == 0 && currentCharViewInfo != null
			&& currentCharViewInfo.arrItemViThu != null && currentCharViewInfo.arrItemViThu.Length > 4
			&& currentCharViewInfo.arrItemViThu[4] != null && hasLiveItemInfoPane())
		{
			indexTitle = 1;
			indexSelect = 4;
			setLCR();
			updateItemInfo(51, currentCharViewInfo.arrItemViThu[4]);
		}
		right = new Command(mResources.BACK, 11060);
	}

	protected void doMenuInforMe()
	{
		scrMain.clear();
		scrInfo.clear();
		isViewNext = false;
		cmdBag = new Command(mResources.MENUME[0], 1100011);
		cmdSkill = new Command(mResources.MENUME[1], 1100012);
		cmdTiemnang = new Command(mResources.MENUME[2], 1100013);
		cmdInfo = new Command(mResources.MENUME[3], 1100014);
		cmdtrangbi = new Command(mResources.MENUME[4], 1100015);
		cmdBijuu = new Command(mResources.MENUME[6], 1100017);
		MyVector myVector = new MyVector();
		myVector.addElement(cmdBag);
		myVector.addElement(cmdSkill);
		if (GameCanvas.isPortraitUI())
		{
			myVector.addElement(cmdTiemnang);
		}
		myVector.addElement(cmdInfo);
		myVector.addElement(cmdtrangbi);
		myVector.addElement(new Command(mResources.MENUME[5], 1100016));
		myVector.addElement(cmdBijuu);
		GameCanvas.menu.startAt(myVector, 2);
	}

	protected void actMenu()
	{
		Command o = new Command(mResources.MENUGAMESCR[1], 110001);
		Command command = new Command(mResources.MENUGAMESCR[2], 110002);
		Command o2 = new Command(mResources.MENUGAMESCR[3], 110003);
		Command o3 = new Command(mResources.MENUGAMESCR[4], 110004);
		Command command2 = new Command(mResources.MENUGAMESCR[0], 110005);
		Command o4 = new Command(mResources.MENUGAMESCR[6], 110006);
		Command command3 = new Command(mResources.MENUGAMESCR[7], 110007);
		Command command4 = new Command(mResources.MENUGAMESCR[8], 110008);
		Command command5 = new Command(mResources.MENUGAMESCR[9], 110009);
		Command command6 = new Command(mResources.MENUGAMESCR[10], 110010);
		Command command7 = new Command(mResources.MENUGAMESCR[11], 110011);
		Command command8 = new Command(mResources.MENUGAMESCR[12], 110012);
		Command command9 = new Command(mResources.MENUGAMESCR[13], 110013);
		Command command10 = new Command(mResources.MENUGAMESCR[14], 110014);
		Command command11 = new Command(mResources.MENUGAMESCR[15], 110015);
		Command command12 = new Command(mResources.MENUGAMESCR[16], 110016);
		Command command13 = new Command(mResources.MENUGAMESCR[17], 110017);
	
        Command o6 = new Command("Tự sát", 110023);
		Command o7 = new Command("Khu vực", 110024);
		Command o9 = new Command(mResources.MENUGAMESCR[18], 110018);
        Command o10 = new Command("Xác thực tài khoản", 1100181);
		MyVector myVector = new MyVector();
		if (Char.getMyChar().clevel >= 3 && SelectServerScr.isVirtualAcc())
		{
			myVector.addElement(o10);
		}
		myVector.addElement(o);
		myVector.addElement(o2);
		myVector.addElement(o4);
		myVector.addElement(o9);
		myVector.addElement(o7);
		myVector.addElement(o6);
		myVector.addElement(o3);
		GameCanvas.menu.startAt(myVector, 3);
	}

	public void doShowTaskUI()
	{
		resetButton();
		isPaintTask = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		left = new Command(mResources.MENUGAMESCR[2], 110002);
		center = new Command(mResources.CHANGE, 110019);
	}

	private void handleCustomMenuClick(string label)
	{
		isMenuCustomOpen = false;
		if (label.Equals("NPC")) doNPC();
		else if (label.Equals("Lật hình")) actionPerform(110021, null);
		else if (label.Equals("Auto NV")) doAutoNVHN();
		else if (label.Equals("Chỉnh Phím"))
		{
			global::TouchKeyLayout.OpenEditor();
		}
		else if (label.Equals("Cài Đặt")) doOpenUI(40);
		else if (label.Equals("Treo OFF")) OfflineAutoScr.requestOpen();
	}

	private void doTestParty()
	{
		GameScr.vParty.removeAllElements();
		for (int i = 0; i < 6; i++)
		{
			Party p = new Party(i, (sbyte)(i % 7), "mem " + (i + 1), false);
			GameScr.vParty.addElement(p);
		}
	}

	private MyVector getCustomMenuLabels()
	{
		MyVector vLabels = new MyVector();
		vLabels.addElement("NPC");
		vLabels.addElement("Lật hình");
		if (TileMap.mapID == 1 || TileMap.mapID == 27 || TileMap.mapID == 72)
		{
			vLabels.addElement("Auto NV");
		}
		if (!Main.isPC && !GameCanvas.isPortraitUI())
		{
			vLabels.addElement("Chỉnh Phím");
		}
		vLabels.addElement("Cài Đặt");
		vLabels.addElement("Treo OFF");
		return vLabels;
	}

	private void doNPC()
	{
		resetButton();
		isPaintNpcList = true;
		indexRow = 0;
		_lastNpcTapRow = -1;
		_lastNpcTapMs = 0L;
		scrMain.clear();
		setPopupSize(FRAME_M_W, FRAME_M_H);
		left = (getUniqueNpcsInMap().size() > 0) ? new Command("Di chuyển", 15163) : null;
		center = null;
		right = cmdCloseAll;
	}
	private void doAutoNhom() { }

	private void doAutoNVHN()
	{
		Functions.Auto.Handle.ATNVHN();
		InfoMe.addInfo("Bật Auto NVHN", 20, mFont.tahoma_7_yellow);
	}

	private void doVaoVDMQ() { }
	private void doDongBo() { }

	private void doToggleHideMount()
	{
		Char myChar = Char.getMyChar();
		if (!myChar.isHaveWolf() && !myChar.isHaveMoto() && !myChar.isHaveNewMount())
		{
			InfoMe.addInfo("Bạn chưa có thú cưỡi", 20, mFont.tahoma_7_yellow);
		}
		else
		{
			isHideMount = !isHideMount;
			if (isHideMount)
			{
				myChar.isWolf = false;
				myChar.isMoto = false;
				myChar.isNewMount = false;
				InfoMe.addInfo("Đã ẩn thú cưỡi", 20, mFont.tahoma_7_yellow);
			}
			else
			{
				InfoMe.addInfo("Đã hiện thú cưỡi", 20, mFont.tahoma_7_yellow);
			}
		}
	}

	private void doJumpToFocus()
	{
		Char myChar = Char.getMyChar();
		Char charFocus = myChar.charFocus;
		Mob mobFocus = myChar.mobFocus;
		Npc npcFocus = myChar.npcFocus;
		if (charFocus != null)
		{
			Char.Move(charFocus.cx, charFocus.cy);
			
		}
		else if (mobFocus != null)
		{
			Char.Move(mobFocus.x, mobFocus.y);
			
		}
		else if (npcFocus != null)
		{
			Char.Move(npcFocus.cx, npcFocus.cy);
			
		}
		
	}

	public void updateKeySelectZone()
	{
		if (!isPaintZone || GameCanvas.currentDialog != null)
		{
			return;
		}
		bool flag = false;
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
		{
			indexSelect--;
			if (indexSelect < 0)
			{
				indexSelect = zones.Length - 1;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
		{
			indexSelect++;
			if (indexSelect >= zones.Length)
			{
				indexSelect = 0;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			if (indexSelect + zoneCol <= zones.Length - 1)
			{
				indexSelect += zoneCol;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
		{
			if (indexSelect - zoneCol >= 0)
			{
				indexSelect -= zoneCol;
			}
			flag = true;
		}
		if (flag)
		{
			scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
		}
		if (!GameCanvas.isTouch)
		{
			return;
		}
		ScrollResult scrollResult = scrMain.updateKey();
		if (scrollResult.isDowning || scrollResult.isFinish)
		{
			indexSelect = scrollResult.selected;
			if (scrollResult.isFinish)
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (scrollResult.selected >= 0 && zones != null && scrollResult.selected < zones.Length && CheckUiDoubleTap(5, 0, scrollResult.selected))
				{
					if (TileMap.zoneID != scrollResult.selected)
					{
						Service.gI().requestChangeZone(scrollResult.selected, indexItemUse);
					}
					else
					{
						InfoMe.addInfo(mResources.ZONE_HERE);
					}
				}
			}
		}
	}

	public void updateKeyAlert()
	{
		if (!isPaintAlert || GameCanvas.currentDialog != null)
		{
			return;
		}
		bool flag = false;
		if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexRow++;
			if (indexRow >= texts.size())
			{
				indexRow = 0;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
		{
			indexRow--;
			if (indexRow < 0)
			{
				indexRow = texts.size() - 1;
			}
			flag = true;
		}
		if (flag)
		{
			scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
		}
		if (GameCanvas.isTouch)
		{
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				flag = true;
			}
		}
		if (!flag || indexRow < 0 || indexRow >= texts.size())
		{
			return;
		}
		string text = (string)texts.elementAt(indexRow);
		int num = -1;
		fnick = null;
		alertURL = null;
		center = null;
		ChatTextField.gI().center = null;
		if ((num = text.IndexOf("http://")) >= 0)
		{
			alertURL = text.Substring(num);
			center = new Command(mResources.OPEN_LINK, 12000);
			if (!GameCanvas.isTouch)
			{
				ChatTextField.gI().center = new Command(mResources.OPEN_LINK, null, 12000, null);
			}
		}
		else
		{
			if ((num = text.IndexOf("@")) < 0)
			{
				return;
			}
			string text2 = text.Substring(2);
			text2 = text2.Trim();
			num = text2.IndexOf("@");
			string text3 = text2.Substring(num);
			int num2 = -1;
			num2 = text3.IndexOf(" ");
			num2 = ((num2 > 0) ? (num2 + num) : (num + text3.Length));
			fnick = text2.Substring(num + 1, num2 - 1);
			if (!fnick.Equals(string.Empty) && !fnick.Equals(Char.getMyChar().cName) && !fnick.Equals(mResources.SERVER_ALERT.Substring(0, 5)) && !fnick.Equals(mResources.SERVER_ALERT))
			{
				center = new Command(mResources.SELECT, 12009, fnick);
				if (!GameCanvas.isTouch)
				{
					ChatTextField.gI().center = new Command(mResources.SELECT, null, 12009, fnick);
				}
			}
			else
			{
				fnick = null;
				center = null;
			}
		}
	}


	private void setCharFocusCommand()
	{
		MyVector filtered = getFilteredCharsInMap();
		if (indexRow >= 0 && indexRow < filtered.size())
		{
			if (getFilteredCharIndex(cLastFocusID) == indexRow)
			{
				left = new Command(mResources.UNSELECT, 14002);
				return;
			}
			left = new Command(mResources.SELECT, 14003);
			center = new Command(string.Empty, 14003);
		}
		else
		{
			left = (center = null);
		}
	}

	public void updateSelectList()
	{
		if (!isPaintRankedList && !isPaintTeam && !isPaintClanList && !isPaintFindTeam && !isPaintFriend && !isPaintEnemies && !isPaintCharInMap && !isPaintList && !isPaintAuctionBuy)
		{
			return;
		}
		if (isPaintAuctionBuy)
		{
			if (!isPaintAuctionBuy)
			{
				return;
			}
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexSelect = scrollResult.selected;
				if (indexSelect >= arrItemStands.Length)
				{
					indexSelect = -1;
				}
				if (indexSelect >= 0)
				{
					indexTitle = 1;
				}
				updateCommandForUI();
			}
			return;
		}
		if (isPaintTeam)
		{
			updateTeamTabInput();
			MyVector list = (teamTabIndex == 0) ? vParty : vPartyRequest;
			if (list.size() == 0)
			{
				return;
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= list.size())
				{
					indexRow = list.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setPartyCommand();
		}
		else if (isPaintClanList)
		{
			int clanListCount = ClanList.getCount();
			if (clanListCount == 0)
			{
				return;
			}
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				if (indexRow != scrollResult.selected)
				{
					indexRow = scrollResult.selected;
					ClanList.updateButtons();
				}
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= clanListCount)
				{
					indexRow = clanListCount - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				ClanList.updateButtons();
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				ClanList.updateButtons();
			}
		}
		else if (isPaintFindTeam)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= vPtMap.size())
				{
					indexRow = vPtMap.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			refreshFindTeam();
		}
		else if (isPaintFriend)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setFriendCommand();
		}
		else if (isPaintEnemies)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setEnemiesCommand();
		}
		else if (isPaintCharInMap)
		{
			MyVector filtered = getFilteredCharsInMap();
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= filtered.size())
				{
					indexRow = System.Math.Max(0, filtered.size() - 1);
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			if (cLastFocusID > 0 && !GameCanvas.isTouch)
			{
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setCharFocusCommand();
		}
		else if (isPaintList)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= vList.size())
				{
					indexRow = vList.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setDunListCommand();
		}
		else if (isPaintRankedList)
		{
			if (GameCanvas.keyPressedz[Key.NUM8])
			{
				indexRow++;
				if (indexRow >= vList.size())
				{
					indexRow = vList.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setRankedListCommand();
		}
		if (GameCanvas.isTouch && GameCanvas.currentDialog == null && !GameCanvas.menu.showMenu)
		{
			MyVector myVector = null;
			if (isPaintTeam)
			{
				myVector = (teamTabIndex == 0) ? vParty : vPartyRequest;
			}
			else if (isPaintFriend)
			{
				myVector = vFriend;
			}
			else if (isPaintEnemies)
			{
				myVector = vEnemies;
			}
			else if (isPaintFindTeam)
			{
				myVector = vPtMap;
			}
			else if (isPaintCharInMap)
			{
				myVector = getFilteredCharsInMap();
			}
			else if (isPaintList)
			{
				myVector = vList;
			}
			else if (isPaintRankedList)
			{
				myVector = vList;
			}
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (scrollResult2.isDowning || scrollResult2.isFinish)
			{
				indexRow = scrollResult2.selected;
				if (indexRow >= myVector.size())
				{
					indexRow = -1;
				}
				if (isPaintTeam)
				{
					setPartyCommand();
				}
				else if (isPaintFriend)
				{
					setFriendCommand();
				}
				else if (isPaintEnemies)
				{
					setEnemiesCommand();
				}
				else if (isPaintCharInMap)
				{
					setCharFocusCommand();
				}
				else if (isPaintList)
				{
					setDunListCommand();
				}
				else if (isPaintRankedList)
				{
					setRankedListCommand();
				}
			}
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	public bool isPaintPopup()
	{
		if (isPaintRankedList || isPaintLuckySpin || isPaintItemInfo || isPaintInfoMe || isPaintStore || isPaintEliteShop || isPaintAuctionBuy || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintAlert || isPaintZone || isPaintAuto || isPaintTeam || isPaintClanList || isPaintClan || isPaintFindTeam || isPaintTask || isPaintFriend || isPaintList || isPaintEnemies || isPaintCharInMap || isPaintLucky_Draw || DCTK.isShow || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc || isDauGia || isPaintPhucLoi|| isPaintHoatDong || isPaintRanking || isPaintAdminPanel || isPaintDameLog || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintFlySwordUi || isPaintTinNhan || isPaintItemDell || isPaintNpcList || isPaintAutoUseConfig)
		{
			return true;
		}
		return false;
	}

	public bool isNotPaintTouchControl()
	{
		if (global::J2meKeypadOverlay.IsActive)
		{
			return true;
		}
		if (!GameCanvas.isTouch || Char.ischangingMap || isPaintZone || isPaintAuto)
		{
			return true;
		}
		if (ChatTextField.gI().isShow)
		{
			return true;
		}
		if (center == cmdDead && GameCanvas.isTouchControlLargeScreen)
		{
			return true;
		}
		if (GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return true;
		}
		return false;
	}

	public bool isPaintUI()
	{
		if (isPaintAuto || isPaintStore || isPaintLuckySpin || isPaintEliteShop || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionBuy || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc|| isPaintItemDell)
		{
			return true;
		}
		return false;
	}

	public bool isOpenUI()
	{
		if (isPaintAuto || isPaintItemInfo || isPaintLuckySpin || isPaintInfoMe || isPaintStore || isPaintEliteShop || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionBuy || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc|| isPaintItemDell)
		{
			return true;
		}
		return false;
	}

	public static bool isSmallUI()
	{
		if (isPaintRankedList || (isPaintInfoMe && indexMenu == 6 && indexBijuuMenu != 0) || (isPaintInfoMe && indexMenu > 0 && indexMenu < 5) || isPaintAuto || isPaintZone || (isPaintClan && (indexMenu == 0 || indexMenu == 1 || indexMenu == 3 || indexMenu == 4)) || isPaintClanList || isDauGia || isPaintPhucLoi || isPaintTinNhan || isPaintHoatDong || isPaintRanking || isPaintAdminPanel || isPaintDameLog || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintFlySwordUi || isPaintCharInMap || isPaintTeam || isPaintFindTeam || isPaintFriend || isPaintList || isPaintEnemies || isPaintTask || isPaintAlert || isPaintLucky_Draw || DCTK.isShow || isPaintItemDell || isPaintNpcList || isPaintAutoUseConfig)
		{
			return true;
		}
		return false;
	}
}
