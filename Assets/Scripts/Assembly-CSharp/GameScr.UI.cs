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
		if (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.w < 320) || (isPaintInfoMe && indexMenu > 0) || (isPaintClan && indexMenu == 0))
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
		xstart = popupX + 5;
		ystart = popupY + 35;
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
			&& currentCharViewInfo.arrItemViThu[4] != null && GameCanvas.isTouchControlLargeScreen)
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
		if (!Main.isPC)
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
		if (isPaintRankedList || isPaintLuckySpin || isPaintItemInfo || isPaintInfoMe || isPaintStore || isPaintEliteShop || isPaintAuctionBuy || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintAlert || isPaintZone || isPaintAuto || isPaintTeam || isPaintClanList || isPaintClan || isPaintFindTeam || isPaintTask || isPaintFriend || isPaintList || isPaintEnemies || isPaintCharInMap || isPaintLucky_Draw || DCTK.isShow || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc || isDauGia || isPaintPhucLoi|| isPaintHoatDong || isPaintRanking || isPaintAdminPanel || isPaintDameLog || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintTinNhan || isPaintItemDell || isPaintNpcList || isPaintAutoUseConfig)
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
		if (isPaintRankedList || (isPaintInfoMe && indexMenu == 6 && indexBijuuMenu != 0) || (isPaintInfoMe && indexMenu > 0 && indexMenu < 5) || isPaintAuto || isPaintZone || (isPaintClan && (indexMenu == 0 || indexMenu == 1 || indexMenu == 3 || indexMenu == 4)) || isPaintClanList || isDauGia || isPaintPhucLoi || isPaintTinNhan || isPaintHoatDong || isPaintRanking || isPaintAdminPanel || isPaintDameLog || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintCharInMap || isPaintTeam || isPaintFindTeam || isPaintFriend || isPaintList || isPaintEnemies || isPaintTask || isPaintAlert || isPaintLucky_Draw || DCTK.isShow || isPaintItemDell || isPaintNpcList || isPaintAutoUseConfig)
		{
			return true;
		}
		return false;
	}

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
				if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (!GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
					if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
								if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
							if (GameCanvas.isTouchControlLargeScreen)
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
						if (GameCanvas.isTouchControlLargeScreen)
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
			if (GameCanvas.isTouchControlLargeScreen)
			{
				updateItemInfo(3, Char.getMyChar().arrItemBag[indexSelect]);
			}
			else
			{
				center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11114);
			}
		}
	}

	public void showAlert(string title, string str, bool withMenuShow)
	{
		InfoDlg.hide();
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;
		int targetH = withMenuShow ? System.Math.Max(95, FRAME_S_H - 40) : FRAME_S_H;
		setPopupSize(FRAME_S_W, targetH);
		right = new Command(mResources.CLOSE, 3);
		left = (center = null);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
	}

	public void doCloseAlert()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	public void scrollDownAlert()
	{
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		indexRow = texts.size() - 1;
		scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
	}

	public void paintAlert(mGraphics g)
	{
		if (texts == null || !isPaintAlert)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (textsTitle != null)
		{
			paintTitle(g, textsTitle, false);
		}
		xstart = popupX + 15;
		ystart = popupY + 15;
		if (textsTitle != null)
		{
			ystart += 10;
		}
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		scrMain.setClip(g);
		yPaint = ystart;
		mFont mFont2 = mFont.tahoma_7_white;
		for (int i = 0; i < texts.size(); i++)
		{
			string text = (string)texts.elementAt(i);
			if (text == null || texts == null || mFont2 == null)
			{
				break;
			}
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_white;
				}
				else if (text.StartsWith("c3"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c4"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_red;
				}
				else if (text.StartsWith("c5"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_red;
				}
				else if (text.StartsWith("c6"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_grey;
				}
				else if (text.StartsWith("c7"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_blue;
				}
				else if (text.StartsWith("c8"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_blue;
				}
				else if (text.StartsWith("c9"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_green;
				}
			}
			mFont2.drawString(g, text, xstart + 5, yPaint += 12, 0);
		}
		if (indexRow >= 0)
		{
			SmallImage.drawSmallImage(g, 942, xstart - 5, ystart + 12 + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
		}
	}

	private void setInfoFrameForLargeScreen()
	{
		if (!GameCanvas.isTouchControlLargeScreen || (isPaintClan && indexMenu == 0))
		{
			return;
		}
		inforX = popupX + 178;
		inforW = popupW - 184;
		inforY = popupY + 34;
		inforH = System.Math.Max(138, popupH - 64);
		if (isPaintTrade && indexMenu == 0)
		{
			inforX = popupX + 6 + 3 * indexSize;
			inforW = popupW - (11 + 6 * indexSize);
		}
		if (isPaintInfoMe)
		{
			if (indexMenu == 4)
			{
				int num = indexSize - 2;
				int stepY = num + 3;
				int frameH_kb = popupH - 40;
				int totalItemsH_kb = 5 * stepY + num;
				int verticalMargin_kb = (frameH_kb - totalItemsH_kb) / 2;
				int rightColX = popupX + 2 * verticalMargin_kb + 6 * (num + 3) - 2;
				inforX = rightColX + 6;
				inforY = popupY + 36;
				inforW = popupX + popupW - inforX - 7;
				inforH = 4 * stepY + num - 1;
				
			}
			else if (indexMenu == 5 || indexMenu == 6)
			{
				inforH = popupH - 39;
			}
		}
	}

	public void setLCR()
	{
		center = null;
		if (indexTitle == 0 && (indexMenu == 1 || indexMenu == 3 || indexMenu == 4))
		{
			left = null;
			if (indexMenu == 1 && indexTiemNang >= 1)
			{
				left = new Command(mResources.UPPOINT, 11084);
			}
			return;
		}
		switch (indexMenu)
		{
		case 0:
		{
			if (indexTitle != 1)
			{
				break;
			}
			Item item = getItemFocus(3);
			if (item != null)
			{
				left = cmdBagSelectItem;
				if ((GameCanvas.isTouch && GameCanvas.w < 320) || !GameCanvas.isTouch)
				{
					center = cmdBagViewItemInfo;
				}
			}
			else
			{
				isPaintItemInfo = false;
				left = cmdBagSortItem;
			}
			break;
		}
		case 1:
		{
			if (indexTitle != 1)
			{
				if (indexTiemNang >= 1)
				{
					left = new Command(mResources.UPPOINT, 11084);
				}
				break;
			}
			left = null;
			if (indexSelect < 0)
			{
				if (indexTiemNang >= 1)
				{
					left = new Command(mResources.UPPOINT, 11084);
				}
				break;
			}
			SkillTemplate skillTemplate3 = Char.getMyChar().nClass.skillTemplates[indexSelect];
			Skill skill3 = Char.getMyChar().getSkill(skillTemplate3);
			if (skill3 != null)
			{
				if (skill3.point < skillTemplate3.maxPoint)
				{
					left = new Command(mResources.UPPOINT, 14001);
				}
				if (skill3.template.type == 1 || skill3.template.type == 4 || skill3.template.type == 2 || skill3.template.type == 3)
				{
					center = new Command(mResources.SHORCUT, 11081, skillTemplate3);
				}
				else
				{
					center = null;
				}
			}
			break;
		}
		case 2:
			if (indexTitle >= 1)
			{
				left = new Command(mResources.UPPOINT, 11084);
				center = new Command(string.Empty, 11084);
			}
			break;
		case 3:
			left = null;
			// center = new Command(mResources.CHANGE, 110854);
			break;
		case 4:
		{
			if (indexTitle != 1)
			{
				break;
			}
			left = null;
			Item item2 = getItemFocus(5);
			if (item2 != null)
			{
				if (currentCharViewInfo.charID == Char.getMyChar().charID)
				{
					left = new Command(mResources.SELECT, 11082);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(5, item2);
					}
					else
					{
						center = new Command(mResources.VIEW, 11083);
					}
				}
				else if (GameCanvas.isTouchControlLargeScreen)
				{
					updateItemInfo(5, item2);
				}
				else
				{
					center = new Command(mResources.VIEW, 11083);
				}
			}
			else
			{
				isPaintItemInfo = false;
				if (!GameCanvas.isTouch && indextabTrangbi > 0)
				{
					left = new Command(mResources.tbi1, 2003);
				}
			}
			break;
		}
		case 5:
			left = null;
			if (indexTitle == 1 && indexSelect >= 0 && currentCharViewInfo.arrItemMounts[indexSelect] != null)
			{
				if (Char.getMyChar().charID == currentCharViewInfo.charID)
				{
					left = new Command(mResources.MOVEOUT, 1516);
				}
				center = new Command((!GameCanvas.isTouchControlLargeScreen) ? mResources.VIEW : string.Empty, 1515);
			}
			break;
		case 6:
		{
			if (indexBijuuMenu == 0)
			{
				left = null;
				if (indexTitle == 1 && indexSelect >= 0 && currentCharViewInfo.arrItemViThu[indexSelect] != null)
				{
					if (Char.getMyChar().charID == currentCharViewInfo.charID)
					{
						left = new Command(mResources.MOVEOUT, 508);
					}
					center = new Command((!GameCanvas.isTouchControlLargeScreen) ? mResources.VIEW : string.Empty, 503);
				}
				break;
			}
			if (indexBijuuMenu == 1)
			{
				if (indexTitle >= 1)
				{
					left = new Command(mResources.UPPOINT, 504);
				}
				break;
			}
			if (indexTitle == 1)
			{
				left = null;
				if (indexSelect >= 0)
				{
					SkillTemplate skillTemplate = Char.getMyChar().nClass.skillTemplates[indexSelect];
					Skill skill = Char.getMyChar().getSkill(skillTemplate);
					if (skill != null)
					{
						if (skill.point < skillTemplate.maxPoint)
						{
							left = new Command(mResources.UPPOINT, 14001);
						}
						if (skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3)
						{
							center = new Command(mResources.SHORCUT, 11081, skillTemplate);
						}
						else
						{
							center = null;
						}
					}
				}
			}
			if (indexTitle != 1)
			{
				break;
			}
			left = null;
			if (indexSelect < 0)
			{
				break;
			}
			SkillTemplate skillTemplate2 = Char.getMyChar().nClass.skillTemplates[indexSelect];
			Skill skill2 = Char.getMyChar().getSkill(skillTemplate2);
			if (skill2 != null)
			{
				if (skill2.point < skillTemplate2.maxPoint)
				{
					left = new Command(mResources.UPPOINT, 505);
				}
				center = null;
			}
			break;
		}
		}
		if (indexMenu == 6)
		{
			right = cmdCloseAll;
		}
		else if (currentCharViewInfo.charID == Char.getMyChar().charID)
		{
			right = new Command(mResources.BACK, 11086);
		}
		else
		{
			right = cmdCloseAll;
		}
	}

	public void doOpenUI(int typeUI)
	{
		bool preserveBoxFocus = (typeUI == 4 && isPaintBox);
		int savedBoxSelect = indexSelect;
		if (typeUI != 4)
		{
			svTitle = string.Empty;
			svAction = string.Empty;
		}
		resetButton();
		if (preserveBoxFocus && savedBoxSelect >= 0)
		{
			indexSelect = savedBoxSelect;
		}
		indexTitle = 0;
		right = cmdCloseAll;
		switch (typeUI)
		{
		case 52:
			isPaintStore = true;
			indexMenu = 52;
			if (arrItemFashion == null)
			{
				Service.gI().requestItem(32);
			}
			break;
		case 40:
			isPaintAuto = true;
			indexTitle = 1;
			_autoTabIndex = 0;
			indexRow = 0;
			scrMain.clear();
			right = null;
			updateCommandForUI();
			setPopupSize(FRAME_XL_W, FRAME_XL_H);
			break;
		case 38:
			arrItemSprin = null;
			isPaintLuckySpin = true;
			indexTitle = 1;
			updateCommandForUI();
			break;
		case 14:
			isPaintStore = true;
			indexMenu = 0;
			if (arrItemStore == null)
			{
				Service.gI().requestItem(14);
			}
			break;
		case 35:
			isPaintEliteShop = true;
			indexMenu = 0;
			if (arrItemElites == null)
			{
				Service.gI().requestItem(35);
			}
			break;
		case 15:
			isPaintStore = true;
			indexMenu = 1;
			if (arrItemBook == null)
			{
				Service.gI().requestItem(15);
			}
			break;
		case 32:
			isPaintStore = true;
			indexMenu = 2;
			if (arrItemFashion == null)
			{
				Service.gI().requestItem(32);
			}
			break;
		case 34:
			isPaintStore = true;
			indexMenu = 3;
			if (arrItemClanShop == null)
			{
				Service.gI().requestItem(34);
			}
			break;
		case 2:
			indexMenu = 0;
			isPaintWeapon = true;
			if (arrItemWeapon == null)
			{
				Service.gI().requestItem(2);
			}
			break;
		case 20:
			indexMenu = 0;
			isPaintNonNam = true;
			if (arrItemNonNam == null)
			{
				Service.gI().requestItem(20);
			}
			break;
		case 21:
			indexMenu = 0;
			isPaintNonNu = true;
			if (arrItemNonNu == null)
			{
				Service.gI().requestItem(21);
			}
			break;
		case 22:
			indexMenu = 0;
			isPaintAoNam = true;
			if (arrItemAoNam == null)
			{
				Service.gI().requestItem(22);
			}
			break;
		case 23:
			indexMenu = 0;
			isPaintAoNu = true;
			if (arrItemAoNu == null)
			{
				Service.gI().requestItem(23);
			}
			break;
		case 24:
			indexMenu = 0;
			isPaintGangTayNam = true;
			if (arrItemGangTayNam == null)
			{
				Service.gI().requestItem(24);
			}
			break;
		case 25:
			indexMenu = 0;
			isPaintGangTayNu = true;
			if (arrItemGangTayNu == null)
			{
				Service.gI().requestItem(25);
			}
			break;
		case 26:
			indexMenu = 0;
			isPaintQuanNam = true;
			if (arrItemQuanNam == null)
			{
				Service.gI().requestItem(26);
			}
			break;
		case 27:
			indexMenu = 0;
			isPaintQuanNu = true;
			if (arrItemQuanNu == null)
			{
				Service.gI().requestItem(27);
			}
			break;
		case 28:
			indexMenu = 0;
			isPaintGiayNam = true;
			if (arrItemGiayNam == null)
			{
				Service.gI().requestItem(28);
			}
			break;
		case 29:
			indexMenu = 0;
			isPaintGiayNu = true;
			if (arrItemGiayNu == null)
			{
				Service.gI().requestItem(29);
			}
			break;
		case 16:
			indexMenu = 0;
			isPaintLien = true;
			if (arrItemLien == null)
			{
				Service.gI().requestItem(16);
			}
			break;
		case 17:
			indexMenu = 0;
			isPaintNhan = true;
			if (arrItemNhan == null)
			{
				Service.gI().requestItem(17);
			}
			break;
		case 18:
			indexMenu = 0;
			isPaintNgocBoi = true;
			if (arrItemNgocBoi == null)
			{
				Service.gI().requestItem(18);
			}
			break;
		case 19:
			indexMenu = 0;
			isPaintPhu = true;
			if (arrItemPhu == null)
			{
				Service.gI().requestItem(19);
			}
			break;
		case 6:
			indexMenu = 0;
			isPaintStack = true;
			if (arrItemStack == null)
			{
				Service.gI().requestItem(6);
			}
			break;
		case 7:
			indexMenu = 0;
			isPaintStackLock = true;
			if (arrItemStackLock == null)
			{
				Service.gI().requestItem(7);
			}
			break;
		case 8:
			indexMenu = 0;
			isPaintGrocery = true;
			if (arrItemGrocery == null)
			{
				Service.gI().requestItem(8);
			}
			break;
		case 9:
			indexMenu = 0;
			isPaintGroceryLock = true;
			if (arrItemGroceryLock == null)
			{
				Service.gI().requestItem(9);
			}
			break;
		case 4:
			indexMenu = 0;
			isPaintBox = true;
			if (Char.getMyChar().arrItemBox == null)
			{
				Service.gI().requestItem(4);
			}
			break;
		case 10:
			indexMenu = 0;
			isPaintUpGrade = true;
			arrItemUpGrade = new Item[18];
			break;
		case 36:
			indexMenu = 0;
			openItemSaleUI();
			break;
		case 37:
			isPaintAuctionBuy = true;
			updateCommandForUI();
			break;
		case 33:
			indexMenu = 0;
			isPaintConvert = true;
			arrItemConvert = new Item[3];
			break;
		case 31:
			indexMenu = 0;
			isPaintUpGrade = true;
			isPaintUpGradeGold = true;
			arrItemUpGrade = new Item[18];
			break;
		case 11:
			indexMenu = 0;
			isPaintUpPearl = true;
			isTypeXu = true;
			arrItemUpPeal = new Item[24];
			break;
		case 12:
			indexMenu = 0;
			isPaintUpPearl = true;
			isTypeXu = false;
			arrItemUpPeal = new Item[24];
			break;
		case 13:
			indexMenu = 0;
			setPopupSize(FRAME_L_W, FRAME_L_H);
			isPaintSplit = true;
			arrItemSplit = new Item[24];
			break;
		case 43:
			indexMenu = 0;
			isPaintLuyenThach = true;
			arrItemUpPeal = new Item[24];
			break;
		case 44:
			indexMenu = 0;
			isPaintTinhluyen = true;
			arrItemSplit = new Item[24];
			break;
		case 45:
			indexMenu = 0;
			isPaintDichChuyen = true;
			arrItemSplit = new Item[24];
			break;
		case 46:
			indexMenu = 0;
			isPaintLuyenNgoc = true;
			arrItemSplit = new Item[24];
			break;
		case 47:
			indexMenu = 0;
			isPaintKhamNgoc = true;
			arrItemUpGrade = new Item[18];
			break;
		case 48:
			indexMenu = 0;
			isPaintGiaoDo = true;
			arrItemSplit = new Item[18];
			break;
		case 49:
			indexMenu = 0;
			openGotNgocUI();
			break;
		case 50:
			indexMenu = 0;
			openThaoNgocUI();
			break;
		}
		if (!isPaintAuto)
		{
			setPopupSize(FRAME_L_W, FRAME_L_H);
		}
	}

	private void openItemSaleUI()
	{
		isPaintAuctionSale = true;
		itemSell = null;
		tfText = new TField();
		tfText.setMaxTextLenght(15);
		tfText.setIputType(TField.INPUT_TYPE_NUMERIC);
		tfText.width = 100;
		int num = ((!Main.isPC) ? (130 - indexSize) : 130);
		tfText.height = mScreen.ITEM_HEIGHT + 2;
	}

	public static Char findCharInMap(int charId)
	{
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj.charID == charId)
			{
				return obj;
			}
		}
		return null;
	}

	public static Char findCharInMap(string name)
	{
		if (name == null)
		{
			return null;
		}
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj != null && obj.cName != null && obj.cName.Equals(name))
			{
				return obj;
			}
		}
		return null;
	}


	public static BuNhin findBuNhinInMap(int index)
	{
		if (vBuNhin.size() > 0)
		{
			return (BuNhin)vBuNhin.elementAt(index);
		}
		return null;
	}
}
