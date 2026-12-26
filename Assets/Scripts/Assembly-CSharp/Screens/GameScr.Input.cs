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
		isPaintFlySwordUi = false;
		FlySwordUi.clear();
		isDauGia = false;
		DCTK.close();
		if (isPaintLuckySpin)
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
		ResetUiDoubleTap();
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
}
