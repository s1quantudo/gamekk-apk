using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void resetButton()
	{
		if (Char.getMyChar().arrItemBag != null)
		{
			if ((isPaintUpPearl || isPaintLuyenThach) && arrItemUpPeal != null)
			{
				for (int i = 0; i < arrItemUpPeal.Length; i++)
				{
					if (arrItemUpPeal[i] != null)
					{
						Char.getMyChar().arrItemBag[arrItemUpPeal[i].indexUI] = arrItemUpPeal[i];
						arrItemUpPeal[i] = null;
					}
				}
			}
			if (isPaintUpGrade)
			{
				AutoUpgrade.Stop(null);
				if (itemUpGrade != null)
				{
					Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
					itemUpGrade = null;
				}
				if (arrItemUpGrade != null)
				{
					for (int j = 0; j < arrItemUpGrade.Length; j++)
					{
						if (arrItemUpGrade[j] != null)
						{
							Char.getMyChar().arrItemBag[arrItemUpGrade[j].indexUI] = arrItemUpGrade[j];
							arrItemUpGrade[j] = null;
						}
					}
				}
			}
			if (isPaintKhamNgoc)
			{
				if (itemUpGrade != null)
				{
					Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
					itemUpGrade = null;
				}
				if (itemSplit != null)
				{
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = null;
				}
				if (arrItemUpGrade != null)
				{
					for (int k = 0; k < arrItemUpGrade.Length; k++)
					{
						if (arrItemUpGrade[k] != null)
						{
							Char.getMyChar().arrItemBag[arrItemUpGrade[k].indexUI] = arrItemUpGrade[k];
							arrItemUpGrade[k] = null;
						}
					}
				}
			}
			if (isPaintGiaoDo && arrItemUpGrade != null)
			{
				for (int l = 0; l < arrItemUpGrade.Length; l++)
				{
					if (arrItemUpGrade[l] != null)
					{
						Char.getMyChar().arrItemBag[arrItemUpGrade[l].indexUI] = arrItemUpGrade[l];
						arrItemUpGrade[l] = null;
					}
				}
			}
			if (isPaintAuctionSale && itemSell != null)
			{
				Char.getMyChar().arrItemBag[itemSell.indexUI] = itemSell;
				itemSell = null;
			}
			if (isPaintConvert && arrItemConvert != null)
			{
				for (int m = 0; m < arrItemConvert.Length; m++)
				{
					if (arrItemConvert[m] != null)
					{
						Char.getMyChar().arrItemBag[arrItemConvert[m].indexUI] = arrItemConvert[m];
						arrItemConvert[m] = null;
					}
				}
			}
			if (isPaintSplit || isPaintDichChuyen || isPaintTinhluyen || isPaintLuyenNgoc)
			{
				if (itemSplit != null)
				{
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = null;
				}
				if (arrItemSplit != null)
				{
					for (int n = 0; n < arrItemSplit.Length; n++)
					{
						if (arrItemSplit[n] != null)
						{
							if (isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
							{
								Char.getMyChar().arrItemBag[arrItemSplit[n].indexUI] = arrItemSplit[n];
							}
							arrItemSplit[n] = null;
						}
					}
				}
			}
			if (isPaintGiaoDo && arrItemSplit != null)
			{
				for (int num = 0; num < arrItemSplit.Length; num++)
				{
					if (arrItemSplit[num] != null)
					{
						Char.getMyChar().arrItemBag[arrItemSplit[num].indexUI] = arrItemSplit[num];
						arrItemSplit[num] = null;
					}
				}
			}
			if (isPaintTrade)
			{
				InfoDlg.hide();
				if (coinTrade > 0)
				{
					Char.getMyChar().xu += coinTrade;
				}
				if (arrItemTradeMe != null)
				{
					for (int num2 = 0; num2 < arrItemTradeMe.Length; num2++)
					{
						if (arrItemTradeMe[num2] != null)
						{
							Char.getMyChar().arrItemBag[arrItemTradeMe[num2].indexUI] = arrItemTradeMe[num2];
							arrItemTradeMe[num2] = null;
						}
					}
				}
				if (arrItemTradeOrder != null)
				{
					for (int num3 = 0; num3 < arrItemTradeOrder.Length; num3++)
					{
						arrItemTradeOrder[num3] = null;
					}
				}
			}
			if ((isPaintGotNgoc || isPaintThaoNgoc) && itemSplit != null)
			{
				Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
				itemSplit = null;
			}
		}
		if (isPaintItemDell || isPaintAuto || isPaintAutoUseConfig)
        {
            SaveAutoSettings();
        }
		if (isPaintTrade)
		{
			Service.gI().cancelTrade();
		}
		GameCanvas.menu.showMenu = false;
		ChatTextField.gI().close();
		ChatTextField.gI().center = null;
		if (!GameCanvas.isTouch)
		{
			isPaintSelectSkill = false;
		}
		isPaintUpGradeGold = false;
		isLockKey = false;
		isPaintZone = false;
		isPaintInfoMe = false;
		isPaintItemInfo = false;
		isPaintTask = false;
		isPaintTeam = false;
		isPaintClanList = false;
		isPaintAuto = false;
		isPaintClan = false;
		isPaintPhucLoi = false;
		PhucLoi.clear();
		isPaintTinNhan = false;
		isPaintHoatDong = false;
		HoatDong.clear();
		isPaintRanking = false;
		Ranking.clear();
		isPaintAdminPanel = false;
		AdminPanel.clear();
		isPaintDameLog = false;
		DameLogScr.clear();
		isPaintOfflineAuto = false;
		isPaintOfflineAutoReport = false;
		OfflineAutoScr.clear();
		isDauGia = false;
		DCTK.close();
		if (isPaintLuckySpin && IsRootTab())
		{
			AutoLatHinh.Stop();
		}
		isPaintLuckySpin = false;
		isRequestMember = false;
		isPaintCharInMap = false;
		isPaintFindTeam = false;
		isPaintFriend = false;
		isPaintAuctionBuy = false;
		isPaintList = false;
		isPaintRankedList = false;
		isPaintEnemies = false;
		isPaintAlert = false;
		isPaintLucky_Draw = false;
		typeTrade = 0;
		isPaintStore = false;
		isPaintEliteShop = false;
		isPaintNonNam = false;
		isPaintNonNu = false;
		isPaintAoNam = false;
		isPaintAoNu = false;
		isPaintGangTayNam = false;
		isPaintItemDell = false;
		isPaintNpcList = false;
		isPaintAutoUseConfig = false;
		_lastBagTapIndex = -1;
		_lastBagTapMs = 0L;
		_lastShopTapIndex = -1;
		_lastShopTapMenu = -1;
		_lastShopTapMs = 0L;
		isPaintGangTayNu = false;
		isPaintQuanNam = false;
		isPaintQuanNu = false;
		isPaintGiayNam = false;
		isPaintGiayNu = false;
		isPaintLien = false;
		isPaintNhan = false;
		isPaintNgocBoi = false;
		isPaintPhu = false;
		isPaintWeapon = false;
		isPaintStack = false;
		isPaintStackLock = false;
		isPaintGrocery = false;
		isPaintGroceryLock = false;
		isPaintUpGrade = false;
		isPaintAuctionSale = false;
		isPaintConvert = false;
		isPaintSplit = (isPaintTinhluyen = (isPaintDichChuyen = false));
		isPaintTrade = false;
		isPaintUpPearl = (isPaintLuyenThach = false);
		isPaintBox = false;
		isPaintKhamNgoc = false;
		isPaintLuyenNgoc = false;
		isPaintGiaoDo = false;
		isPaintGotNgoc = false;
		isPaintThaoNgoc = false;
		indexMenu = 0;
		indexSelect = 0;
		indexItemUse = -1;
		indexRow = -1;
		indexRowMax = 0;
		indexTitle = 0;
		typeTrade = (typeTradeOrder = 0);
		isExpandTopGrid = false;
		hudButtonTab = 0;
		left = menu;
		right = cmdFocus;
		xMounts = (yMounts = null);
		center = null;
		if (Char.getMyChar().cHP <= 0 || Char.getMyChar().statusMe == 14 || Char.getMyChar().statusMe == 5)
		{
			if (GameCanvas.isTouchControlSmallScreen)
			{
				cmdDead.caption = string.Empty;
			}
			center = cmdDead;
		}
		scrMain.clear();
	}

	public override void keyPress(int keyCode)
	{
		if (tfText != null && tfText.isFocus)
		{
			tfText.keyPressed(keyCode);
		}
		base.keyPress(keyCode);
	}

	private bool isPaintNpcShopWithBagTab()
	{
		return isPaintGrocery || isPaintGroceryLock || isPaintStack || isPaintStackLock
			|| isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu
			|| isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu
			|| isPaintGiayNam || isPaintGiayNu || isPaintWeapon || isPaintLien
			|| isPaintNhan || isPaintNgocBoi || isPaintPhu;
	}

	private int getCurrentNpcShopBuyTypeUI()
	{
		if (isPaintEliteShop)
		{
			return (indexMenu == 0) ? 35 : -1;
		}
		if (isPaintStore)
		{
			if (indexMenu == 0) return 14;
			if (indexMenu == 1) return 15;
			if (indexMenu == 2 || indexMenu == 52) return 32;
			if (indexMenu == 3) return 34;
			return -1;
		}
		if (indexMenu != 0)
		{
			return -1;
		}
		if (isPaintNonNam) return 20;
		if (isPaintNonNu) return 21;
		if (isPaintAoNam) return 22;
		if (isPaintAoNu) return 23;
		if (isPaintGangTayNam) return 24;
		if (isPaintGangTayNu) return 25;
		if (isPaintQuanNam) return 26;
		if (isPaintQuanNu) return 27;
		if (isPaintGiayNam) return 28;
		if (isPaintGiayNu) return 29;
		if (isPaintWeapon) return 2;
		if (isPaintLien) return 16;
		if (isPaintNhan) return 17;
		if (isPaintNgocBoi) return 18;
		if (isPaintPhu) return 19;
		if (isPaintStack) return 6;
		if (isPaintStackLock) return 7;
		if (isPaintGrocery) return 8;
		if (isPaintGroceryLock) return 9;
		return -1;
	}

	private void doFocusbyTouch()
	{
		if (isPaintPopup() || isPaintUI() || isOpenUI() || !GameCanvas.isPointerClick)
		{
			return;
		}
		for (int i = 0; i < vMob.size(); i++)
		{
			Mob mob = (Mob)vMob.elementAt(i);
			if (mob.isPaint() && GameCanvas.isPointerInGame(mob.x - mob.w / 2, mob.y - mob.h, mob.w, mob.h) && GameCanvas.isPointerJustRelease)
			{
				_lastWorldNpcId = -1;
				Char.getMyChar().mobFocus = mob;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = null;
				Char.isManualFocus = true;
				return;
			}
		}
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			int hitW = (npc.cw > 28) ? npc.cw : 36;
			int hitH = (npc.ch > 36) ? npc.ch : 48;
			if (npc.isPaint() && GameCanvas.isPointerInGame(npc.cx - hitW / 2, npc.cy - hitH, hitW, hitH) && GameCanvas.isPointerJustRelease)
			{
				int npcKey = (npc.template != null) ? npc.template.npcTemplateId : npc.npcId;
				long now = mSystem.currentTimeMillis();
				if (npcKey == _lastWorldNpcId && now - _lastWorldNpcTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastWorldNpcId = -1;
					_lastWorldNpcTapMs = 0L;
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					selectAndFlyToNpc(npc);
					return;
				}
				_lastWorldNpcId = npcKey;
				_lastWorldNpcTapMs = now;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().npcFocus = npc;
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = null;
				Char.isManualFocus = true;
				return;
			}
		}
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj.isPaint() && !obj.isNhanbanz())
			{
				if (TileMap.mapID == 111 && Char.getMyChar().cTypePk == 0)
				{
					return;
				}
				if (GameCanvas.isPointerInGame(obj.cx - obj.cw / 2, obj.cy - obj.ch, obj.cw, obj.ch) && GameCanvas.isPointerJustRelease)
				{
					_lastWorldNpcId = -1;
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().deFocusNPC();
					Char.getMyChar().charFocus = obj;
					Char.getMyChar().itemFocus = null;
					Char.isManualFocus = true;
					return;
				}
			}
		}
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (GameCanvas.isPointerInGame(itemMap.x - itemMap.sizeItem / 2, itemMap.y - itemMap.sizeItem, itemMap.sizeItem, itemMap.sizeItem) && GameCanvas.isPointerJustRelease)
			{
				_lastWorldNpcId = -1;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = itemMap;
				Char.isManualFocus = true;
				break;
			}
		}
	}

	private void showCharList()
	{
		if (!isPaintCharInMap && GameCanvas.isHoldPress())
		{
			bool touchCond = GameCanvas.isTouch && GameCanvas.isPointerDown && !GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(xTG, yTG, 34, 34) && GameCanvas.isPointerClick;
			bool keyCond = GameCanvas.keyHold[13];
			if (touchCond || keyCond)
			{
				doShowCharInMap();
			}
		}
	}

	public override void updateKey()
	{
		if (InfoDlg.isLock)
		{
			return;
		}
		if (isPaintTinNhan)
		{
			TinNhan.updateKey();
			return;
		}
		if (FeaturePanel.isShow)
		{
			FeaturePanel.updateKey();
			return;
		}
		if (global::TouchKeyLayout.IsEditing)
		{
			int edRes = global::TouchKeyLayout.UpdateEditor(
				GameCanvas.getVisibleWidth(), GameCanvas.getVisibleHeight(),
				xL, yL, xR, yR, xU, yU, 34,
				GameCanvas.px, GameCanvas.py,
				GameCanvas.isPointerDown, GameCanvas.isPointerJustRelease, GameCanvas.isPointerClick);
			if (edRes == 1)
			{
				isTouchKey = true;
				RMS.saveRMSInt("isSoftKey", 1);
				SaveAutoSettings();
				InfoMe.addInfo("Đã lưu bố cục phím di chuyển!", 20, mFont.tahoma_7_yellow);
			}
			GameCanvas.clearKeyPressed();
			GameCanvas.clearKeyHold();
			return;
		}
		if (isExpandChat && scrollChatSummary != null)
		{
			scrollChatSummary.updateKey();
		}
		if (GameCanvas.isTouch && !ChatTextField.gI().isShow && !GameCanvas.menu.showMenu)
		{
			doViewMessagebyTouch();
			updateKeyTouchControl();
		}
		checkAuto();
		showCharList();
		GameCanvas.debug("F2", 0);
		if (ChatPopup.currentMultilineChatPopup != null)
		{
			Command cmdNextLine = ChatPopup.currentMultilineChatPopup.cmdNextLine;
			if ((GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(cmdNextLine)) && cmdNextLine != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.keyPressedz[5] = false;
				mScreen.keyTouch = -1;
				if (cmdNextLine != null)
				{
					cmdNextLine.performAction();
				}
			}
		}
		else if (!ChatTextField.gI().isShow)
		{
			if (Main.isPC && GameCanvas.keyPressedz[13] && isPaintItemInfo)
			{
				if (isPaintPhucLoi || isPaintHoatDong || isDauGia)
				{
					GameCanvas.keyPressedz[13] = false;
					isPaintItemInfo = false;
					if (scrInfo != null)
					{
						scrInfo.clear();
					}
					Sound.play(Sound.MBClick, 0.5f);
				}
				else if (right == null && cmdItemInfoClose != null)
				{
					GameCanvas.keyPressedz[13] = false;
					cmdItemInfoClose.performAction();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
			if ((GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.left)) && left != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[12] = false;
				mScreen.keyTouch = -1;
				if (left != null)
				{
					left.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
			bool allowTouchRightCmd = !(GameCanvas.isTouch && right == cmdFocus);
			if ((GameCanvas.keyPressedz[13] || (allowTouchRightCmd && mScreen.getCmdPointerLast(GameCanvas.currentScreen.right))) && right != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[13] = false;
				mScreen.keyTouch = -1;
				if (right != null)
				{
					right.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
			if ((GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.center)) && center != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[5] = false;
				mScreen.keyTouch = -1;
				if (center != null)
				{
					center.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
		}
		else if (!Main.isMayTinh)
		{
			if (ChatTextField.gI().left != null && (GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(ChatTextField.gI().left)) && ChatTextField.gI().left != null)
			{
				ChatTextField.gI().left.performAction();
			}
			if (ChatTextField.gI().right != null && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(ChatTextField.gI().right)) && ChatTextField.gI().right != null)
			{
				ChatTextField.gI().right.performAction();
			}
			if (ChatTextField.gI().right != null && GameCanvas.keyPressedz[5])
			{
				Out.println("chat>>>>>>>>>>>> " + auto);
				ChatTextField.gI().cmdFireChat.performAction();
				GameCanvas.keyPressedz[5] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
			if (ChatTextField.gI().center != null && (GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(ChatTextField.gI().center)) && ChatTextField.gI().center != null)
			{
				ChatTextField.gI().center.performAction();
			}
		}
		else
		{
			if (ChatTextField.gI().left != null && (GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(ChatTextField.gI().left)))
			{
				ChatTextField.gI().left.performAction();
				GameCanvas.keyPressedz[12] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
			if (ChatTextField.gI().right != null && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(ChatTextField.gI().right)))
			{
				if (ChatTextField.gI().right != null)
				{
					ChatTextField.gI().right.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			if (ChatTextField.gI().right != null && GameCanvas.keyPressedz[5])
			{
				Out.println("chat>>>>>>>>>>>> " + auto);
				ChatTextField.gI().cmdFireChat.performAction();
				GameCanvas.keyPressedz[5] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
		}
		updateKeySelectZone();
		updateNpcListModal();
		updateAutoUseConfig();
		GameCanvas.debug("F4", 0);
		updateSelectList();
		updateKeyBuyItemUI();
		GameCanvas.debug("F5", 0);
		updateKeyUIInforMe();
		updateKeyClanInfo();
		DauGiaScr.updateKey();
		PhucLoi.updateKey();
		DCTK.updateKey();
		HoatDong.updateKey();
		Ranking.updateKey();
		AdminPanel.updateKey();
		DameLogScr.updateKey();
		OfflineAutoScr.updateKey();
		updateKeyClanList();
		updateKeyTask();
		GameCanvas.debug("F6", 0);
		updateKeyAlert();
		updateSelectList();
		GameCanvas.debug("F7", 0);
		if (Char.getMyChar().currentMovePoint != null)
		{
			for (int i = 0; i < GameCanvas.keyPressedz.Length; i++)
			{
				if (GameCanvas.keyPressedz[i])
				{
					Char.getMyChar().currentMovePoint = null;
					break;
				}
			}
		}
		GameCanvas.debug("F8", 0);
		if (ChatTextField.gI().isShow && GameCanvas.keyAsciiPress != 0)
		{
			// PC chat đã xử lý trực tiếp trong Main.OnGUI bằng Event.character để giữ tiếng Việt có dấu.
			// Không xử lý lại keyAsciiPress ở đây, nếu không sẽ bị nhân đôi ký tự.
			if (Main.isPC)
			{
				GameCanvas.keyAsciiPress = 0;
			}
			else
			{
				int numChatAscii = GameCanvas.keyAsciiPress;
				if (numChatAscii != 10 && numChatAscii != 13)
				{
					ChatTextField.gI().keyPressed(numChatAscii);
				}
				GameCanvas.keyAsciiPress = 0;
			}
		}
		if (isLockKey)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}
		GameCanvas.debug("F9", 0);
		if (GameCanvas.menu.showMenu || isOpenUI() || Char.isLockKey)
		{
			return;
		}
		if (GameCanvas.keyPressedz[(!Main.isMayTinh) ? 10 : ((!GameCanvas.isChangMapKey) ? 6 : 30)])
		{
			GameCanvas.keyPressedz[(!Main.isMayTinh) ? 10 : ((!GameCanvas.isChangMapKey) ? 6 : 30)] = false;
			Sound.play(Sound.MBClick, 0.5f);
			doUseHP();
		}
		if (GameCanvas.keyPressedz[(!Main.isMayTinh) ? 11 : ((!GameCanvas.isChangMapKey) ? 7 : 31)])
		{
			GameCanvas.keyPressedz[(!Main.isMayTinh) ? 11 : ((!GameCanvas.isChangMapKey) ? 7 : 31)] = false;
			Sound.play(Sound.MBClick, 0.5f);
			doUseMP();
		}
		if (Char.getMyChar().skillPaint != null)
		{
			return;
		}
		if (Main.isMayTinh && ChatTextField.gI().isShow)
		{
			GameCanvas.clearKeyPressed();
			return;
		}
		if (!Char.getMyChar().isCaptcha)
		{
			if (Char.getMyChar().statusMe == 1)
			{
				GameCanvas.debug("F10", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(0);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM1])
				{
					Char.getMyChar().cdir = -1;
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(-4);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM3])
				{
					Char.getMyChar().cdir = 1;
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(4);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					Char.getMyChar().isAttack = false;
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						Char.getMyChar().statusMe = 2;
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					Char.getMyChar().isAttack = false;
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						Char.getMyChar().statusMe = 2;
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
			}
			else if (Char.getMyChar().statusMe == 2)
			{
				GameCanvas.debug("F11", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM1])
				{
					Char.getMyChar().cdir = -1;
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().cvx = -4;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM3])
				{
					Char.getMyChar().cdir = 1;
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().cvx = 4;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed() + Char.getMyChar().cBonusSpeed;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed() + Char.getMyChar().cBonusSpeed;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 3)
			{
				GameCanvas.debug("F12", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[Key.NUM1] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[Key.NUM3] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
				if ((GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[Key.NUM1] || GameCanvas.keyHold[Key.NUM3] || GameCanvas.keyHold[24]) && Char.getMyChar().canJumpHigh && Char.getMyChar().cp1 == 0 && Char.getMyChar().cvy > -4)
				{
					Char.getMyChar().cp1++;
					Char.getMyChar().cvy = -7;
				}
			}
			else if (Char.getMyChar().statusMe == 4)
			{
				GameCanvas.debug("F13", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyPressedz[2] || GameCanvas.keyHold[24])
				{
					GameCanvas.clearKeyPressed();
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
			}
			else if (Char.getMyChar().statusMe == 10)
			{
				GameCanvas.debug("F14", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = -10;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -5;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = 5;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 7)
			{
				GameCanvas.debug("F15", 0);
				if (GameCanvas.keyPressedz[5])
				{
					GameCanvas.keyPressedz[5] = false;
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().cspeed + 2;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().cspeed - 2;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 11)
			{
				GameCanvas.debug("F16", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = -10;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
			}
		}
		else
		{
			updateKeyCaptcha();
		}
		GameCanvas.debug("F17", 0);
		if (Main.isMayTinh)
		{
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 21 : 2])
			{
				doChangeSkill();
			}
		}
		else if (GameCanvas.keyPressedz[8] && GameCanvas.keyAsciiPress != 56)
		{
			GameCanvas.keyPressedz[8] = false;
			doChangeSkill();
		}
		GameCanvas.debug("F20", 0);
		if (GameCanvas.keyAsciiPress != 0)
		{
			if (!Main.isPC)
			{
				if (TField.isQwerty && !global::J2meKeypadOverlay.IsActive)
				{
					if (GameCanvas.keyAsciiPress == 113)
					{
						isShortcut = true;
						if (keySkill[0] != null)
						{
							doUseSkill(keySkill[0], true, true);
						}
					}
					else if (GameCanvas.keyAsciiPress == 119)
					{
						isShortcut = true;
						if (keySkill[1] != null)
						{
							doUseSkill(keySkill[1], true, true);
						}
					}
					else if (GameCanvas.keyAsciiPress == 101)
					{
						isShortcut = true;
						if (keySkill[2] != null)
						{
							doUseSkill(keySkill[2], true, true);
						}
					}
					else
					{
						if (!Main.isPC)
						{
							ChatTextField.gI().startChat(GameCanvas.keyAsciiPress, this, mResources.PUBLICCHAT[0]);
						}
						Out.println("day >>>>  " + GameCanvas.keyAsciiPress);
					}
				}
				else if (!GameCanvas.isMoveNumberPad)
				{
					ChatTextField.gI().startChat(GameCanvas.keyAsciiPress, this, mResources.PUBLICCHAT[0]);
				}
				else if (GameCanvas.keyAsciiPress == 55)
				{
					isShortcut = true;
					if (keySkill[0] != null)
					{
						doUseSkill(keySkill[0], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 56)
				{
					isShortcut = true;
					if (keySkill[1] != null)
					{
						doUseSkill(keySkill[1], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 57)
				{
					isShortcut = true;
					if (keySkill[2] != null)
					{
						doUseSkill(keySkill[2], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 48)
				{
					ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				}
			}
			else if (!GameCanvas.isChangMapKey)
			{
				if (GameCanvas.keyAsciiPress == 48)
				{
					saveAuto = 0;
					saveAuto = auto;
					Sound.play(Sound.MBClick, 0.5f);
					ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
				}
			}
			else if (GameCanvas.keyAsciiPress == 49)
			{
				saveAuto = 0;
				saveAuto = auto;
				Sound.play(Sound.MBClick, 0.5f);
				ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
			}
			GameCanvas.keyAsciiPress = 0;
		}
		GameCanvas.clearKeyPressed();
		GameCanvas.debug("F23", 0);
	}

	public void resetKeyNotRelease()
	{
		if (GameCanvas.timePutKeyPc > 0)
		{
			GameCanvas.timePutKeyPc--;
		}
		if (GameCanvas.timePutKeyPc <= 0)
		{
			GameCanvas.timePutKeyPc = 0;
			if (Main.isPC && (Char.getMyChar().statusMe == 2 || Char.getMyChar().statusMe == 3 || Char.getMyChar().statusMe == 4))
			{
				bool[] keyHold = GameCanvas.keyHold;
				int nUM = Key.NUM2;
				bool[] keyHold2 = GameCanvas.keyHold;
				int nUM2 = Key.NUM4;
				bool[] keyHold3 = GameCanvas.keyHold;
				int nUM3 = Key.NUM6;
				bool[] keyHold4 = GameCanvas.keyHold;
				bool flag;
				GameCanvas.keyHold[23] = (flag = (GameCanvas.keyHold[24] = false));
				keyHold4[22] = flag;
				keyHold3[nUM3] = flag;
				keyHold2[nUM2] = flag;
				keyHold[nUM] = flag;
			}
		}
	}

	private bool isPointInCombatClusterGuard(int px, int py)
	{
		if (px < 0 || py < 0 || hudButtonTab != 0)
		{
			return false;
		}
		// Nút Đánh (right.png 50x50) + đệm chống xuyên xung quanh
		if (Res.inRect(xF - 6, yF - 6, 62, 62, px, py))
		{
			return true;
		}
		if (GameCanvas.isTouchControlSmallScreen)
		{
			if (Char.getMyChar().vSkill.size() >= 2 && onScreenSkill != null)
			{
				for (int i = 1; i < onScreenSkill.Length; i++)
				{
					if (Res.inRect(xSkill + xS[i] - 4, yS[i] - 4, 42, 42, px, py))
					{
						return true;
					}
				}
			}
			return false;
		}
		// Khối chính góc dưới-phải (bao kín nút Đánh, 4 ô Skill và toàn bộ khe hở giữa chúng tới mép màn hình)
		int s2x = (xS != null && xS.Length > 2) ? (xSkill + xS[2]) : (gW - 110);
		int s3y = (yS != null && yS.Length > 3) ? yS[3] : (gH - 96);
		if (px >= s2x - 6 && py >= s3y - 6)
		{
			return true;
		}
		// Vòng cung trên của cụm chiến đấu (Auto, Đổi mục tiêu xTG, Nhảy tới mục tiêu Jump)
		if (px >= getAutoBtnX() - 6 && py >= yTG - 6)
		{
			return true;
		}
		if (px >= getJumpBtnX() - 6 && py >= getJumpBtnY() - 6)
		{
			return true;
		}
		// Cánh trái dưới của cụm chiến đấu (HP, MP)
		if (Char.getMyChar().ctaskId > 1 && px >= xHP - 6 && py >= yHP - 6)
		{
			return true;
		}
		return false;
	}

	private bool isPointInMoveClusterGuard(int px, int py)
	{
		if (px < 0 || py < 0)
		{
			return false;
		}
		int modX = getModMenuX();
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modY = GameCanvas.getBottomSafeBaselineY() - btnH;
		int modW = (imgbtnlmini != null) ? System.Math.Max(50, mGraphics.getImageWidth(imgbtnlmini)) : 50;
		if (Res.inRect(modX - 3, modY - 2, modW + 6, btnH + 4, px, py))
		{
			return true;
		}
		if (!isTouchKey)
		{
			return px <= 128 && py >= GameCanvas.h - 128;
		}
		if (!Main.isPC)
		{
			int visW = GameCanvas.getVisibleWidth();
			int visH = GameCanvas.getVisibleHeight();
			int cxL, cyL, cxR, cyR, cxU, cyU;
			float scL, scR, scU;
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);

			int halfU = System.Math.Max(12, (int)(17f * scU));
			int diagW = System.Math.Max(16, (int)(26f * scU));
			if (Res.inRect(cxU - halfU - diagW - 4, cyU - halfU - 4, (halfU + diagW) * 2 + 8, halfU * 2 + 8, px, py))
			{
				return true;
			}
			int rL = System.Math.Max(18, (int)(19f * scL)) + 4;
			int rR = System.Math.Max(19, (int)(21f * scR)) + 4;
			if (Res.inRect(cxL - rL, cyL - rL, rL * 2, rL * 2, px, py)
				|| Res.inRect(cxR - rR, cyR - rR, rR * 2, rR * 2, px, py))
			{
				return true;
			}
			// Vùng nối giữa phím Trái và phím Phải dưới đáy trái
			int minMoveX = System.Math.Min(cxL - rL, cxU - halfU - diagW);
			int maxMoveX = System.Math.Max(cxR + rR, cxU + halfU + diagW);
			int minMoveY = System.Math.Min(cyL - rL, cyR - rR);
			if (px >= minMoveX && px <= maxMoveX && py >= minMoveY)
			{
				return true;
			}
		}
		return false;
	}

	private void updateKeyPortraitTouchControl()
	{
		bool flag = false;
		mScreen.keyTouch = -1;
		if (GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null
			|| GameCanvas.menu.showMenu || isPaintPopup() || ChatTextField.gI().isShow || FeaturePanel.isShow)
		{
			return;
		}

		// 1. MiniMap (bottom-right)
		if (GameCanvas.isPointerHoldIn(TileMap.posMiniMapX - 2, TileMap.posMiniMapY - 2, TileMap.wMiniMap + 4, TileMap.hMiniMap + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doShowMap();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}

		// 2. Top-Right 4-button strip: Khay ▼, Hành trang, Chat, Mod
		int topY, btnSz, xTray, xBag, xChat, xMod, modW, modH;
		getPortraitTopQuickLayout(out topY, out btnSz, out xTray, out xBag, out xChat, out xMod, out modW, out modH);

		if (isPaintGridMenu)
		{
			if (GameCanvas.isPointerHoldIn(xTray - 2, topY - 2, btnSz + 4, btnSz + 4))
			{
				flag = true;
				mScreen.keyTouch = 22;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					isExpandTopGrid = !isExpandTopGrid;
					if (isExpandTopGrid) isMenuCustomOpen = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					return;
				}
			}
			if (isExpandTopGrid)
			{
				int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
				getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);
				bool hitTray = false;
				for (int col = 0; col < 5; col++)
				{
					int cellCx = col0Cx + col * colPitch;
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row1Cy - 16, 32, 32))
					{
						mScreen.keyTouch = 15;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							if (col == 0) doPhucLoi();
							else if (col == 1) doHoatDong();
							else if (col == 2) doDauGia();
							else if (col == 3) { svTitle = string.Empty; svAction = string.Empty; doOpenUI(4); }
							else if (col == 4) Service.gI().luckyDraw(101, string.Empty, typeLucky_Draw);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row2Cy - 16, 32, 32))
					{
						mScreen.keyTouch = 30 + col;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							performHudShortcut(col);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
				{
					int adminBtnX = pX + 8;
					int adminBtnY = row2Cy + 15 + 7;
					int adminBtnW = pW - 16;
					int adminBtnH = 22;
					if (GameCanvas.isPointerHoldIn(adminBtnX, adminBtnY, adminBtnW, adminBtnH))
					{
						mScreen.keyTouch = 39;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							doAdminPanel();
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (!hitTray && GameCanvas.isPointerHoldIn(pX, pY, pW, pH))
				{
					flag = true;
				}
				else if (!hitTray && !flag && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					isExpandTopGrid = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					return;
				}
			}
		}
		else
		{
			isExpandTopGrid = false;
		}

		// Mod downward submenu
		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();
			int subW = 54;
			int subH = 20;
			int subX = gW - subW - 4;
			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int subY = topY + modH + 3 + i * (subH + 2);
				if (GameCanvas.isPointerHoldIn(subX - 2, subY, subW + 4, subH))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						Sound.play(Sound.MBClick, 0.5f);
						handleCustomMenuClick(label);
						GameCanvas.isPointerJustRelease = false;
						GameCanvas.isPointerClick = false;
						return;
					}
				}
			}
		}

		// Mod toggle button
		if (GameCanvas.isPointerHoldIn(xMod - 2, topY - 2, modW + 4, modH + 4))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isMenuCustomOpen = !isMenuCustomOpen;
				if (isMenuCustomOpen) isExpandTopGrid = false;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}
		if (isMenuCustomOpen && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && !flag)
		{
			isMenuCustomOpen = false;
		}

		// Hành trang button
		if (GameCanvas.isPointerHoldIn(xBag - 2, topY - 2, btnSz + 4, btnSz + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				isMenuCustomOpen = false;
				doBag();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}

		// Chat button
		if (GameCanvas.isPointerHoldIn(xChat - 2, topY - 2, btnSz + 4, btnSz + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				isMenuCustomOpen = false;
				ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}

		// Đội & Danh sách nhân vật trong khu
		updatePointerNhiemVuDoi(ref flag);
		updatePointerHudCharList(ref flag);

		// 3. Compact 3-slot Skill Bar (keys 7 / 8 / 9)
		for (int i = 0; i < 3; i++)
		{
			int sx, sy, sz;
			getPortraitSkillSlotRect(i, out sx, out sy, out sz);
			if (GameCanvas.isPointerHoldIn(sx - 1, sy - 1, sz + 2, sz + 2))
			{
				flag = true;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Skill sk = getPortraitHotbarSkill(i);
					if (sk != null)
					{
						doUseSkill(sk, true, true);
					}
					Sound.play(Sound.MBClick, 0.4f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					return;
				}
			}
		}

		// 4. Compact Auto toggle pill
		int ax, ay, aw, ah;
		getPortraitAutoBtnRect(out ax, out ay, out aw, out ah);
		if (GameCanvas.isPointerHoldIn(ax - 2, ay - 2, aw + 4, ah + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				bool isAnyAutoActive = IsAutoActiveState();
				if (isAnyAutoActive)
				{
					if (IsRootTab()) Handle.Abort();
					auto = 0;
					isTudanh = false;
					ChatPopup.addChatPopupMultiLine("[NSO] Tắt Auto", 1000, Char.getMyChar());
				}
				else
				{
					if (IsRootTab())
					{
						Handle.TS(-1);
						ChatPopup.addChatPopupMultiLine("[NSO] Bật Tàn Sát", 1000, Char.getMyChar());
					}
					else
					{
						auto = 1;
						lockAutoMove = false;
						ChatPopup.addChatPopupMultiLine("[NSO] Bật Auto", 1000, Char.getMyChar());
					}
				}
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				return;
			}
		}

		// 5. Bottom JAR HP/MP/Lv bar (tap level badge -> Info; guard rest against walk-through)
		int barX, barY, barW, barH, miniX, miniY, miniW, miniH;
		getPortraitHudBarRect(out barX, out barY, out barW, out barH, out miniX, out miniY, out miniW, out miniH);
		if (GameCanvas.isPointerHoldIn(barX, barY, 38, barH))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				doOpenUI(40);
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				return;
			}
		}
		else if (GameCanvas.isPointerHoldIn(0, barY, gW, gH - barY))
		{
			flag = true;
		}

		// 6. Bottom-Center softkey ("Đánh" / "Nói" / "Nhặt") when center == null
		if (center == null)
		{
			int btnW = GameCanvas.getCmdButtonW();
			int btnH = GameCanvas.getCmdButtonH();
			int cmdY = GameCanvas.getCmdBarY();
			int centerX = GameCanvas.getVisibleWidth() / 2 - btnW / 2;
			if (GameCanvas.isPointerHoldIn(centerX - 3, cmdY - 3, btnW + 6, btnH + 6))
			{
				flag = true;
				mScreen.keyTouch = 1;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doFire(false);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					return;
				}
			}
		}

		if (!flag)
		{
			doFocusbyTouch();
		}
	}

	private void updateKeyTouchControl()
	{
		if (GameCanvas.isPortraitUI())
		{
			updateKeyPortraitTouchControl();
			return;
		}
		bool flag = false;
		mScreen.keyTouch = -1;
		if (GameCanvas.isPointerHoldIn(TileMap.posMiniMapX, TileMap.posMiniMapY, TileMap.wMiniMap, TileMap.hMiniMap))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doShowMap();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}
		if (!GameCanvas.isTouch || (GameCanvas.menu.showMenu && GameCanvas.isTouchControlSmallScreen) || GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return;
		}
		if (GameCanvas.isTouch && (GameCanvas.isPointerDown || GameCanvas.isPointerClick || GameCanvas.isPointerJustRelease))
		{
			string text = string.Empty + Char.getMyChar().clevel;
			int num = mFont.bigNumber_yellow.getWidth(text);
			int num2 = mFont.bigNumber_yellow.getHeight();
			int num3 = hpBarX - 25;
			int num4 = hpBarY + 1;
			if (GameCanvas.isPointerHoldIn(num3 - num / 2 - 6, num4 - 4, num + 12, num2 + 8))
			{
				flag = true;
				mScreen.keyTouch = 15;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					doOpenUI(40);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}
		}
		int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
		getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
		if (isPaintGridMenu)
		{
			if (GameCanvas.isPointerHoldIn(topCxChange - 16, topCy - 16, 32, 32))
			{
				flag = true;
				mScreen.keyTouch = 22;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					isExpandTopGrid = !isExpandTopGrid;
					if (isExpandTopGrid) isMenuCustomOpen = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}

			if (isExpandTopGrid)
			{
				int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
				getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);
				bool hitTray = false;
				for (int col = 0; col < 5; col++)
				{
					int cellCx = col0Cx + col * colPitch;
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row1Cy - 16, 32, 32))
					{
						mScreen.keyTouch = 15;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							if (col == 0) doPhucLoi();
							else if (col == 1) doHoatDong();
							else if (col == 2) doDauGia();
							else if (col == 3) { svTitle = string.Empty; svAction = string.Empty; doOpenUI(4); }
							else if (col == 4) Service.gI().luckyDraw(101, string.Empty, typeLucky_Draw);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row2Cy - 16, 32, 32))
					{
						mScreen.keyTouch = 30 + col;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							performHudShortcut(col);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
				{
					int adminBtnX = pX + 8;
					int adminBtnY = row2Cy + 15 + 7;
					int adminBtnW = pW - 16;
					int adminBtnH = 22;
					if (GameCanvas.isPointerHoldIn(adminBtnX, adminBtnY, adminBtnW, adminBtnH))
					{
						mScreen.keyTouch = 39;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							doAdminPanel();
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (!hitTray && GameCanvas.isPointerHoldIn(pX, pY, pW, pH))
				{
					flag = true;
				}
				else if (!hitTray && !flag && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					isExpandTopGrid = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					flag = true;
					return;
				}
			}
		}
		else
		{
			isExpandTopGrid = false;
		}

		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modBtnW = (imgbtnlmini != null) ? System.Math.Max(50, mGraphics.getImageWidth(imgbtnlmini)) : 50;
		int xModMenu = getModMenuX();
		int yModMenu = GameCanvas.getBottomSafeBaselineY() - btnH;
		// Logic for buttons in Custom Mod Menu - Checked BEFORE main Mod button
		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();
			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = yModMenu - (i + 1) * (btnH + 2);
				if (GameCanvas.isPointerHoldIn(xModMenu - 3, btnY, modBtnW + 6, btnH))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						Sound.play(Sound.MBClick, 0.5f);
						handleCustomMenuClick(label);
						GameCanvas.isPointerJustRelease = false;
						GameCanvas.isPointerClick = false;
						return;
					}
				}
			}
		}

		// Custom Mod Menu button (Toggle)
		if (GameCanvas.isPointerHoldIn(xModMenu - 3, yModMenu - 2, modBtnW + 6, btnH + 4))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isMenuCustomOpen = !isMenuCustomOpen;
				if (isMenuCustomOpen) isExpandTopGrid = false;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		// Close Custom Menu if clicking outside
		if (isMenuCustomOpen && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && !flag)
		{
			isMenuCustomOpen = false;
		}

		// Panel Doi & HUD Danh Sach Nhan Vat
		updatePointerNhiemVuDoi(ref flag);
		updatePointerHudCharList(ref flag);

		// Hành trang button (Top-right primary bar)
		if (GameCanvas.isPointerHoldIn(topCxBag - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				doBag();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
		// Chat button (Top-right primary bar)
		if (GameCanvas.isPointerHoldIn(topCxChat - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				if (!Main.isPC)
				{
					ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				}
				else
				{
					ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
		// Menu button (Top-right primary bar, right beside MiniMap)
		if (GameCanvas.isPointerHoldIn(topCxMenu - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				actMenu();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		// Khiên chặn click xuyên cho toàn bộ cụm nút chiến đấu (góc phải-dưới) & cụm di chuyển/joystick (góc trái-dưới)
		if (!Char.getMyChar().isCaptcha && !isNotPaintTouchControl()
			&& (GameCanvas.isPointerDown || GameCanvas.isPointerClick || GameCanvas.isPointerJustRelease))
		{
			if (isPointInCombatClusterGuard(GameCanvas.px, GameCanvas.py)
				|| isPointInCombatClusterGuard(GameCanvas.pxFirst, GameCanvas.pyFirst)
				|| isPointInMoveClusterGuard(GameCanvas.px, GameCanvas.py)
				|| isPointInMoveClusterGuard(GameCanvas.pxFirst, GameCanvas.pyFirst))
			{
				flag = true;
			}
		}

		// Jump to Focus button (Right-thumb outer combat arc)
		if (!global::J2meKeypadOverlay.IsActive && GameCanvas.isPointerHoldIn(getJumpBtnX(), getJumpBtnY(), 34, 34))
		{
			flag = true;
			mScreen.keyTouch = 21;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doJumpToFocus();
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		if (!Char.getMyChar().isCaptcha)
		{
			if (isNotPaintTouchControl())
			{
				return;
			}
			if (!isTouchKey)
			{
				gamePad.update();
			}
			else if (!Main.isPC)
			{
				int visW = GameCanvas.getVisibleWidth();
				int visH = GameCanvas.getVisibleHeight();
				int cxL, cyL, cxR, cyR, cxU, cyU;
				float scL, scR, scU;
				global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
				global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
				global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);

				int halfU = System.Math.Max(12, (int)(17f * scU));
				int diagW = System.Math.Max(16, (int)(26f * scU));
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxU, cyU, 34, scU))
				{
					mScreen.keyTouch = 3;
					GameCanvas.keyHold[2] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[2] = false;
				}
				if (GameCanvas.isPointerHoldIn(cxU - halfU - diagW, cyU - halfU, diagW, halfU * 2))
				{
					GameCanvas.keyHold[1] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[1] = false;
				}
				if (GameCanvas.isPointerHoldIn(cxU + halfU, cyU - halfU, diagW, halfU * 2))
				{
					GameCanvas.keyHold[3] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[3] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxL, cyL, 34, scL))
				{
					mScreen.keyTouch = 4;
					GameCanvas.keyHold[4] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[4] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxR, cyR, 38, scR))
				{
					mScreen.keyTouch = 6;
					GameCanvas.keyHold[6] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[6] = false;
				}
			}
			hudButtonTab = 0;
			// Ảnh right.png kích thước logic 50x50 -> căn giữa chuẩn hitbox (xF - 2, yF - 2, 54, 54)
			if (hudButtonTab == 0 && GameCanvas.isPointerHoldIn(xF - 2, yF - 2, 54, 54))
			{
				flag = true;
				GameCanvas.keyHold[5] = true;
				mScreen.keyTouch = 5;
				if (GameCanvas.isPointerJustRelease)
				{
					GameCanvas.keyPressedz[5] = true;
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					selectedIndexSkill = 0;
					// Kích hoạt skill index 0 ngay khi nhấn nút right (giống nhấn skill button bình thường)
					if (onScreenSkill != null && onScreenSkill.Length > 0 && onScreenSkill[0] != null)
					{
						doUseSkill(onScreenSkill[0], false, true);
					}
				}
			}
		}
		else
		{
			updateTouchCaptcha();
		}
		if (hudButtonTab == 0 && Char.getMyChar().ctaskId > 1)
		{
			if (GameCanvas.isPointerHoldIn(xMP, yMP, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 11;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doUseMP();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
			if (GameCanvas.isPointerHoldIn(xHP, yHP, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 10;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doUseHP();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
			if (GameCanvas.isPointerHoldIn(xTG, yTG, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 13;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Char.getMyChar().findNextFocusByKey();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
		}
		// Nút auto (xAutoBtn, yAutoBtn) - toggle Tàn Sát / Tắt Auto độc lập từng tab X6
		if (hudButtonTab == 0)
		{
			int _xBtn1 = getAutoBtnX();
			int _yBtn12 = getAutoBtnY();
			if (GameCanvas.isPointerHoldIn(_xBtn1, _yBtn12, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 20;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					bool isAnyAutoActive = IsAutoActiveState();
					if (isAnyAutoActive)
					{
						if (IsRootTab())
						{
							Handle.Abort();
						}
						auto = 0;
						isTudanh = false;
						ChatPopup.addChatPopupMultiLine("[NSO] Tắt Auto", 1000, Char.getMyChar());
					}
					else
					{
						if (IsRootTab())
						{
							Handle.TS(-1);
							ChatPopup.addChatPopupMultiLine("[NSO] Bật Tàn Sát", 1000, Char.getMyChar());
						}
						else
						{
							auto = 1;
							lockAutoMove = false;
							ChatPopup.addChatPopupMultiLine("[NSO] Bật Auto", 1000, Char.getMyChar());
						}
					}
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}
		}
		if (hudButtonTab == 0 && Char.getMyChar().vSkill.size() >= 2)
		{
			for (int i = 1; i < onScreenSkill.Length; i++)
			{
				if (GameCanvas.isPointerHoldIn(xSkill + xS[i], yS[i], 34, 34))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						selectedIndexSkill = i;
						GameCanvas.isPointerClick = false;
						GameCanvas.isPointerJustRelease = false;
						Skill skill = onScreenSkill[selectedIndexSkill];
						if (skill != null)
						{
							doUseSkill(skill, false, true);
						}
						isShortcut = true;
					}
					break;
				}
			}
		}
		if (hudButtonTab == 0 && Main.isPC)
		{
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 1 : 6])
			{
				GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 1 : 6] = false;
				Skill skill2 = onScreenSkill[0];
				doUseSkill(skill2, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 7 : 2])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 7 : 2] = false;
				Skill skill3 = onScreenSkill[1];
				doUseSkill(skill3, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 8 : 3])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 8 : 3] = false;
				Skill skill4 = onScreenSkill[2];
				doUseSkill(skill4, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 9 : 4])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 9 : 4] = false;
				Skill skill5 = onScreenSkill[3];
				doUseSkill(skill5, false, true);
			}
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 27 : 0])
			{
				GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 27 : 0] = false;
				Skill skill6 = onScreenSkill[4];
				doUseSkill(skill6, false, true);
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			GameCanvas.keyHold[Key.NUM1] = false;
			GameCanvas.keyHold[Key.NUM2] = false;
			GameCanvas.keyHold[Key.NUM3] = false;
			GameCanvas.keyHold[Key.NUM4] = false;
			GameCanvas.keyHold[Key.NUM6] = false;
			GameCanvas.keyHold[22] = false;
			GameCanvas.keyHold[23] = false;
			GameCanvas.keyHold[24] = false;
			GameCanvas.keyHold[25] = false;
		}
		if (!flag)
		{
			doFocusbyTouch();
		}
	}

	public void updateKeyUIInforMe()
	{
		if (!isPaintInfoMe || indexMenu == -1 || GameCanvas.currentDialog != null || (isselectedRow >= 1 && indexMenu == 1))
		{
			return;
		}
		if (indexTitle == 0)
		{
			left = (center = null);
			if (indexMenu == 0)
			{
				left = new Command(mResources.SORT, 110221);
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexTitle = 1;
				indexSelect = 0;
				indexRow = 0;
				scrMain.clear();
				scrInfo.clear();
				setLCR();
			}
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu--;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu--;
				scrMain.clear();
				scrInfo.clear();
				if (currentCharViewInfo.charID != Char.getMyChar().charID)
				{
					if (indexMenu < 3)
					{
						indexMenu = 5;
					}
				}
				else if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				doMiniMenuInforMe();
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu++;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu++;
				scrMain.clear();
				scrInfo.clear();
				if (currentCharViewInfo.charID != Char.getMyChar().charID)
				{
					if (indexMenu > 5)
					{
						indexMenu = 3;
					}
				}
				else if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
				doMiniMenuInforMe();
			}
			setLCR();
		}
		else if (isPaintItemInfo && !hasLiveItemInfoPane())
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
		else if (indexMenu == 0)
		{
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect--;
				if (indexSelect < 0)
				{
					indexSelect = Char.getMyChar().arrItemBag.Length - 1;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect++;
				if (indexSelect >= Char.getMyChar().arrItemBag.Length)
				{
					indexSelect = 0;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (indexSelect + columns <= Char.getMyChar().arrItemBag.Length - 1)
				{
					indexSelect += columns;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexSelect >= 0 && indexSelect < columns)
				{
					indexTitle = 0;
					indexSelect = 0;
				}
				else if (indexSelect - columns >= 0)
				{
					indexSelect -= columns;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
		}
		else if (indexMenu == 1)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexTitle == 1 && indexRow == -1)
				{
					indexTitle--;
				}
				else if (indexTitle == 1 && indexRow >= 0)
				{
					indexRow--;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (indexTitle == 0)
				{
					indexTitle++;
				}
				else if (indexTitle == 1)
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				left = (center = null);
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = Char.getMyChar().nClass.skillTemplates.Length - 1;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect++;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = 0;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
		}
		else if (indexMenu == 2)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexTitle--;
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexTitle++;
				if (indexTitle >= 5)
				{
					indexTitle = 1;
				}
				left = (center = null);
				setLCR();
			}
		}
		else if (indexMenu == 3)
		{
			if (indexRow < 0)
			{
				indexRow = 0;
			}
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
		else if (indexMenu == 4)
		{
			int num = indexSelect;
			if (indexSelect == 11 || indexSelect == 12 || indexSelect == 13 || indexSelect == 14)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[24] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 9)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect -= 2;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexSelect = 15;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 10)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect -= 2;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 15)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect = 9;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect = 0;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexSelect <= 1)
				{
					indexSelect = 0;
					indexTitle = 0;
				}
				else
				{
					indexSelect -= 2;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexSelect += 2;
				if (indexSelect > 15)
				{
					indexSelect = 0;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect--;
				if (indexSelect < 0)
				{
					indexSelect = 15;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect++;
				if (indexSelect > 11)
				{
					indexSelect = 0;
				}
			}
			if (num != indexSelect)
			{
				left = (center = null);
				setLCR();
			}
		}
		else if (indexMenu == 5)
		{
			if (GameCanvas.keyPressedz[Key.NUM2])
			{
				if (indexSelect == 4)
				{
					indexSelect = 0;
					indexTitle--;
				}
				else
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = 0;
						indexTitle--;
					}
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				if (indexSelect >= 2 && indexSelect != 4)
				{
					indexSelect = 4;
				}
				else
				{
					indexSelect = 0;
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				if (indexSelect < 2)
				{
					indexSelect = 4;
				}
				else
				{
					indexSelect = 2;
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexSelect++;
				if (indexSelect >= 4)
				{
					indexSelect = 0;
				}
				setLCR();
			}
		}
		else if (indexMenu == 6)
		{
			if (indexBijuuMenu == 0)
			{
				if (GameCanvas.keyPressedz[Key.NUM2])
				{
					if (indexSelect == 4)
					{
						indexSelect = 0;
						indexTitle--;
					}
					else
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 0;
							indexTitle--;
						}
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM4])
				{
					if (indexSelect >= 2 && indexSelect != 4)
					{
						indexSelect = 4;
					}
					else
					{
						indexSelect = 0;
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM6])
				{
					if (indexSelect < 2)
					{
						indexSelect = 4;
					}
					else
					{
						indexSelect = 2;
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM8])
				{
					indexSelect++;
					if (indexSelect >= 4)
					{
						indexSelect = 0;
					}
					setLCR();
				}
			}
			else if (indexBijuuMenu == 1)
			{
				if (GameCanvas.keyPressedz[Key.NUM2])
				{
					indexTitle--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8])
				{
					indexTitle++;
					if (indexTitle >= 5)
					{
						indexTitle = 1;
					}
					left = (center = null);
					setLCR();
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM2])
			{
				if (indexTitle == 1 && indexRow == -1)
				{
					indexTitle--;
				}
				else if (indexTitle == 1 && indexRow >= 0)
				{
					indexRow--;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8])
			{
				if (indexTitle == 0)
				{
					indexTitle++;
				}
				else if (indexTitle == 1)
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				left = (center = null);
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = Char.getMyChar().nClass.skillTemplates.Length - 1;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
			else if (GameCanvas.keyPressedz[Key.NUM6])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect++;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = 0;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
		}
		if (GameCanvas.isTouch)
		{
			updateKeyUIInforMeTouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private void updateKeyUIInforMeTouch()
	{
		if (GameCanvas.menu.showMenu || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX, popupY, popupW, Hitem) && (!isPaintItemInfo || GameCanvas.w >= 320 || hasLiveItemInfoPane()) && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(gW2 - 90, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu--;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu--;
				Sound.play(Sound.MBClick, 0.5f);
			}
			if (GameCanvas.isPointerHoldIn(gW2 + 20, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu++;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu++;
				Sound.play(Sound.MBClick, 0.5f);
			}
			isPaintItemInfo = false;
			scrMain.clear();
			scrInfo.clear();
			if (currentCharViewInfo.charID != Char.getMyChar().charID)
			{
				if (indexMenu < 3)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 3;
				}
			}
			else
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
			indexTitle = 1;
			indexSelect = -1;
			_lastBagTapIndex = -1;
			_lastBagTapMs = 0L;
			doMiniMenuInforMe();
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
		if (indexMenu == 0)
		{
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (!scrollResult2.isDowning && !scrollResult2.isFinish)
			{
				return;
			}
			if (indexSelect != scrollResult2.selected)
			{
				indexSelect = scrollResult2.selected;
				left = (center = null);
				if (!hasLiveItemInfoPane())
				{
					setLCR();
				}
				else
				{
					Item item = getItemFocus(3);
					if (item != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actBagViewItemInfo();
					}
					else
					{
						isPaintItemInfo = false;
						left = cmdBagSortItem;
					}
				}
			}
			indexTitle = 1;
			if (scrollResult2.isFinish && scrollResult2.selected >= 0)
			{
				int sel = scrollResult2.selected;
				long now = mSystem.currentTimeMillis();
				if (sel == _lastBagTapIndex && now - _lastBagTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastBagTapIndex = -1;
					_lastBagTapMs = 0L;
					indexSelect = sel;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actBagUseItem();
					}
				}
				else
				{
					_lastBagTapIndex = sel;
					_lastBagTapMs = now;
				}
			}
		}
		else if (indexMenu == 1)
		{
			ScrollResult scrollResult3 = scrMain.updateKey();
			if (scrollResult3.isDowning || scrollResult3.isFinish)
			{
				bool titleWasZero = (indexTitle != 1);
				indexTitle = 1;
				if (indexSelect != scrollResult3.selected || titleWasZero || (scrollResult3.isFinish && scrollResult3.selected >= 0 && center == null))
				{
					indexSelect = scrollResult3.selected;
					indexTiemNang = -1; // Reset tiềm năng
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = -1;
					}
					left = (center = null);
					setLCR();
					scrInfo.clear();
					indexRow = 0;
					if (indexSelect > -1)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
				}
			}
			else
			{
				ScrollResult scrollResult4 = scrInfo.updateKey();
				if ((scrollResult4.isDowning || scrollResult4.isFinish) && indexRow != scrollResult4.selected)
				{
					indexRow = scrollResult4.selected;
				}
			}
			// === XỬ LÝ CLICK TIỀM NĂNG BÊN PHẢI (chỉ ở màn ngang; màn dọc tách tab Tiềm năng riêng) ===
			if (!GameCanvas.isPortraitUI() && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				int halfW = popupW / 2;
				int rightX = popupX + halfW;
				int rightW = popupW - halfW;
				int rowH = (popupH - 80) / 5;
				int rowStep = rowH + 4;
				if (GameCanvas.isPointerHoldIn(rightX + 5, popupY + 46, rightW - 10, Char.getMyChar().potential.Length * rowStep))
				{
					int tnRow = (GameCanvas.py - (popupY + 46)) / rowStep;
					tnRow++;
					if (tnRow == indexTiemNang)
					{
						int savedIndexTitle = indexTitle;
						indexTitle = indexTiemNang;
						doUPPOINT();
						indexTitle = savedIndexTitle;
					}
					indexTiemNang = tnRow;
					indexSelect = -1; // Reset kỹ năng
					Sound.play(Sound.MBClick, 0.5f);
					setLCR();
				}
			}
		}
		else if (indexMenu == 2)
		{
			if (!GameCanvas.isPointerJustRelease)
			{
				return;
			}
			int rowH = (popupH - 80) / 5;
			int rowStep = rowH + 4;
			if (GameCanvas.isPointerHoldIn(popupX + 5, popupY + 52, popupW - 10, Char.getMyChar().potential.Length * rowStep) && GameCanvas.isPointerClick)
			{
				int num2 = (GameCanvas.py - (popupY + 52)) / rowStep;
				num2++;
				if (num2 == indexTiemNang)
				{
					doUPPOINT();
				}
				indexTitle = num2;
				indexTiemNang = num2;
				Sound.play(Sound.MBClick, 0.5f);
				setLCR();
			}
		}
		else if (indexMenu == 3)
		{
			scrMain.updateKey();
			scrInfo.updateKey();
		}
		// updateinfomenu indexmenu == 4
		else if (indexMenu == 4)
		{
			if (GameCanvas.isPointerJustRelease)
			{
				bool isPortraitEq;
				int num, stepY, itemStartY, itemLeftCol, itemRightEdge, rightColX, gemY;
				getTrangBiLayout(out isPortraitEq, out num, out stepY, out itemStartY, out itemLeftCol, out itemRightEdge, out rightColX, out gemY);
				int bottomY = itemStartY + 5 * stepY;
				int bottomX = itemLeftCol;
				int bottomW = (isPortraitEq ? 6 : 7) * (num + 3);
				int maxBottomIdx = isPortraitEq ? 5 : 6;
				indexTitle = 1;
				if (GameCanvas.isPointerHoldIn(itemLeftCol, itemStartY, indexSize, 5 * stepY))
				{
					int num3 = (GameCanvas.py - itemStartY) / stepY;
					num3 *= 2;
					indexSelect = num3;
					Sound.play(Sound.MBClick, 0.5f);
					left = (center = null);
					setLCR();
				}
				if (GameCanvas.isPointerHoldIn(itemRightEdge - num, itemStartY, indexSize, 5 * stepY))
				{
					int num4 = (GameCanvas.pyLast - itemStartY) / stepY;
					num4 = num4 * 2 + 1;
					indexSelect = num4;
					left = (center = null);
					setLCR();
					Sound.play(Sound.MBClick, 0.5f);
				}
				if (GameCanvas.isPointerHoldIn(bottomX, bottomY, bottomW, indexSize))
				{
					int num5 = (GameCanvas.pxLast - bottomX) / (num + 3);
					if (num5 < 0)
					{
						num5 = 0;
					}
					if (num5 > maxBottomIdx)
					{
						num5 = maxBottomIdx;
					}
					indexSelect = 10 + num5;
					left = (center = null);
					setLCR();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
		else if (indexMenu == 5)
		{
			if (!GameCanvas.isPointerJustRelease)
			{
				return;
			}
			ensureMountSlotCoords();
			for (int i = 0; i < xMounts.Length; i++)
			{
				if (i == 4)
				{
					if (GameCanvas.isPointerHoldIn(xMounts[i], yMounts[i], 84, 75) && GameCanvas.isPointerClick)
					{
						indexTitle = 1;
						indexSelect = 4;
						setLCR();
						if (hasLiveItemInfoPane())
						{
							if (currentCharViewInfo.arrItemMounts[4] != null && center != null)
							{
								if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemMounts[4])
								{
									actionPerform(center.idAction, center.p);
								}
							}
							else
							{
								isPaintItemInfo = false;
							}
						}
					}
				}
				else
				{
					if (!GameCanvas.isPointerHoldIn(xMounts[i], yMounts[i], indexSize, indexSize) || !GameCanvas.isPointerClick)
					{
						continue;
					}
					indexTitle = 1;
					indexSelect = i;
					setLCR();
					if (hasLiveItemInfoPane())
					{
						if (currentCharViewInfo.arrItemMounts[indexSelect] != null)
						{
							if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemMounts[indexSelect])
							{
								actionPerform(center.idAction, center.p);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
					}
				}
			}
		}
		else
		{
			if (indexMenu != 6)
			{
				return;
			}
			if (indexBijuuMenu == 0)
			{
				if (!GameCanvas.isPointerJustRelease)
				{
					return;
				}
				ensureMountSlotCoords();
				for (int j = 0; j < xMounts.Length; j++)
				{
					if (j == 4)
					{
						if (GameCanvas.isPointerHoldIn(xMounts[j], yMounts[j], 84, 75) && GameCanvas.isPointerClick)
						{
							indexTitle = 1;
							indexSelect = 4;
							setLCR();
							if (hasLiveItemInfoPane())
							{
								if (currentCharViewInfo.arrItemViThu[4] != null && center != null)
								{
									if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemViThu[4])
									{
										actionPerform(center.idAction, center.p);
									}
								}
								else
								{
									isPaintItemInfo = false;
								}
							}
						}
					}
					else
					{
						if (!GameCanvas.isPointerHoldIn(xMounts[j], yMounts[j], indexSize, indexSize) || !GameCanvas.isPointerClick)
						{
							continue;
						}
						indexTitle = 1;
						indexSelect = j;
						setLCR();
						if (hasLiveItemInfoPane())
						{
							if (currentCharViewInfo.arrItemViThu[indexSelect] != null)
							{
								if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemViThu[indexSelect])
								{
									actionPerform(center.idAction, center.p);
								}
							}
							else
							{
								isPaintItemInfo = false;
							}
						}
					}
				}
				return;
			}
			if (indexBijuuMenu == 1)
			{
				if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX + 5, popupY + 52, popupW - 10, 130) && GameCanvas.isPointerClick)
				{
					int num6 = (GameCanvas.py - (popupY + 52)) / 32;
					num6++;
					if (num6 == indexTiemNang)
					{
						actBijuuMenuPoint();
					}
					indexTitle = num6;
					indexTiemNang = num6;
					setLCR();
				}
				return;
			}
			ScrollResult scrollResult6 = scrMain.updateKey();
			if (scrollResult6.isDowning || scrollResult6.isFinish)
			{
				if (indexSelect != scrollResult6.selected)
				{
					indexSelect = scrollResult6.selected;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = -1;
					}
					left = (center = null);
					setLCR();
					scrInfo.clear();
					indexRow = 0;
				}
				indexTitle = 1;
			}
			else
			{
				ScrollResult scrollResult7 = scrInfo.updateKey();
				if ((scrollResult7.isDowning || scrollResult7.isFinish) && indexRow != scrollResult7.selected)
				{
					indexRow = scrollResult7.selected;
				}
			}
		}
	}
}
