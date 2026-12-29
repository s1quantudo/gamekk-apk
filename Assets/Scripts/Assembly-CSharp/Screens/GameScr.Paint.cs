using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void paintTime(mGraphics g)
	{
		int baseY = hMiniMap + 15;
		if (GameCanvas.isPortraitUI())
		{
			int bx, by, bw, bh, mx, my, mw, mh;
			getPortraitHudBarRect(out bx, out by, out bw, out bh, out mx, out my, out mw, out mh);
			baseY = my + mh + 3;
		}
		for (int i = 0; i < VecTime.size(); i++)
		{
			TimecountDown timecountDown = (TimecountDown)VecTime.elementAt(i);
			if (timecountDown != null)
			{
				timecountDown.paint(g, GameCanvas.w, baseY + i * 18);
			}
		}
	}

	public override void paint(mGraphics g)
	{
		GameCanvas.debug("PA1", 1);
		if (Char.ischangingMap)
		{
			g.setColor(0);
			g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
			mFont.tahoma_7b_yellow.drawString(g, mResources.LOADING, GameCanvas.hw, GameCanvas.hh + 20, 2);
			GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.hh, g, false);
			return;
		}
		isPaintInfoHelpNotIphone = false;
		GameCanvas.paintBGGameScr(g);
		if (Screen.width > TileMap.pxw && mGraphics.zoomLevel != 3 && TileMap.mapID == 6)
		{
			g.translate(-cmx - 40, -cmy);
		}
		else
		{
			g.translate(-cmx, -cmy);
		}
		for (int i = 0; i < vItemTreeBehind.size(); i++)
		{
			((ItemTree)vItemTreeBehind.elementAt(i)).paint(g);
		}
		TileMap.paintTilemap(g);
		global::WorldVipBossVisuals.PaintWorldGroundTelegraph(g);
		for (int i = 0; i < vItemTreeBetwen.size(); i++)
		{
			((ItemTree)vItemTreeBetwen.elementAt(i)).paint(g);
		}
		for (int i = 0; i < vMob.size(); i++)
		{
			Mob mob = (Mob)vMob.elementAt(i);
			if (mob != null)
			{
				mob.paint(g);
			}
		}
		for (int i = 0; i < Mob.vEggMonter.size(); i++)
		{
			EggMonters eggMonters = (EggMonters)Mob.vEggMonter.elementAt(i);
			if (eggMonters != null)
			{
				eggMonters.paint(g);
			}
		}
		for (int i = 0; i < vBuNhin.size(); i++)
		{
			BuNhin buNhin = (BuNhin)vBuNhin.elementAt(i);
			if (buNhin != null)
			{
				buNhin.paint(g);
			}
		}
		GameCanvas.debug("PA6", 1);
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			if (npc != null)
			{
				npc.paint(g);
			}
		}
		paintWaypointArrow(g);
		GameCanvas.debug("PA7", 1);
		GameCanvas.gI().paintDust(g);
		GameCanvas.debug("PA8", 1);
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = null;
			try
			{
				obj = (Char)vCharInMap.elementAt(i);
			}
			catch (Exception)
			{
			}
			if (obj != null)
			{
				if (isHidePlayer && !obj.me && !obj.isNhanban)
				{
					continue;
				}
				if (TileMap.mapID == 111 && i > 19)
				{
					obj.paintCharName_HP_MP_Overhead(g);
				}
				else
				{
					try
					{
						obj.paint(g);
					}
					catch (Exception)
					{
					}
				}
			}
		}
		for (int i = 0; i < vParty.size(); i++)
		{
			Party party = (Party)vParty.elementAt(i);
			if (party.c != null && party.c != Char.getMyChar())
			{
				party.c.paintNameInSameParty(g);
			}
		}
		GameCanvas.debug("PA9", 1);
		paintLanterns(g);
		paintSplash(g);
		GameCanvas.debug("PA10", 1);
		try
		{
			Char.getMyChar().paint(g);
		}
		catch (Exception)
		{
		}
		paintCaptcha(g);
		global::WorldVipBossVisuals.PaintWorldBossHud(g);
		GameCanvas.debug("PA11", 1);
		for (int i = 0; i < vSet.size(); i++)
		{
			Set set = (Set)vSet.elementAt(i);
			if (set != null)
			{
				set.paint(g);
			}
		}
		GameCanvas.debug("PA12", 1);
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (itemMap != null)
			{
				itemMap.paint(g);
			}
		}
		for (int i = 0; i < vMobSoul.size(); i++)
		{
			((MobSoul)vMobSoul.elementAt(i)).paint(g);
		}
		GameCanvas.debug("PA13", 1);
		TileMap.paintOutTilemap(g);
		GameCanvas.debug("PA14", 1);
		for (int i = 0; i < Effect2.vEffect2.size(); i++)
		{
			Effect2 effect = (Effect2)Effect2.vEffect2.elementAt(i);
			if (effect != null)
			{
				effect.paint(g);
			}
		}
		for (int i = 0; i < vItemTreeFront.size(); i++)
		{
			((ItemTree)vItemTreeFront.elementAt(i)).paint(g);
		}
		if (GameCanvas.imgfog1 != null)
		{
			for (int i = 0; i < 2; i++)
			{
				g.drawImage(GameCanvas.imgfog1, GameCanvas.cloudX[i], 100, 3);
			}
			for (int i = 0; i < TileMap.pxw; i += GameCanvas.imgfog.getWidth())
			{
				g.drawImage(GameCanvas.imgfog, i, TileMap.pxh, 3);
			}
		}
		if (!GameCanvas.lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
		{
			for (int i = 0; i < Effect2.vAnimateEffect.size(); i++)
			{
				Effect2 effect2 = (Effect2)Effect2.vAnimateEffect.elementAt(i);
				if (effect2 != null)
				{
					effect2.paint(g);
				}
			}
		}
		GameCanvas.debug("PA15", 1);
		for (int i = 0; i < vMobAttack.size(); i++)
		{
			MobAttack mobAttack = (MobAttack)vMobAttack.elementAt(i);
			if (mobAttack != null)
			{
				mobAttack.paint(g);
			}
		}
		GameCanvas.debug("PA16", 1);
		paintFlyText(g);
		paintArrowPointToNPC(g);
		GameCanvas.debug("PA17", 1);
		if (hideInterface)
		{
			return;
		}
		paintInfoBar(g);
		if (global::GameContext.Current.IsRootTab) MainFuctions.Paint(g);
		paintHudCharList(g);
		if (!Char.getMyChar().isCaptcha)
		{
			paintDebugInfo(g);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			paintFoodEffect(g);
			GameCanvas.debug("PA21", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			TileMap.paintMiniMap(g);
			paintFlySwordLockBtn(g);
			GameCanvas.debug("PA18", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			if (GameCanvas.isTouch)
			{
				isPaintSelectSkill = true;
			}
			GameCanvas.debug("PA19", 1);
			GameCanvas.debug("PA20", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			paintSelectedSkill(g);
			GameCanvas.debug("PA22", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			for (int i = 0; i < Effect2.vEffect2Outside.size(); i++)
			{
				Effect2 effect3 = (Effect2)Effect2.vEffect2Outside.elementAt(i);
				if (effect3 != null)
				{
					effect3.paint(g);
				}
			}
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			global::WorldVipBossVisuals.PaintTopBossHpBar(g);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
			if (isPaintInfoMe)
			{
				GameCanvas.debug("PA24", 1);
				paintHanhTrang(g);
				GameCanvas.debug("PA25", 1);
				paintKyNang(g);
				GameCanvas.debug("PA26", 1);
				paintTiemNang(g);
				GameCanvas.debug("PA27", 1);
				paintThongtin(g);
				GameCanvas.debug("PA28", 1);
				paintTrangbi(g);
				GameCanvas.debug("PA29", 1);
				paintThuCuoi(g);
				paintBijuu(g);
			}
			else if (isPaintUI())
			{
				GameCanvas.debug("PA30", 1);
				paintUIStore(g);
				GameCanvas.debug("PA31", 1);
				paintNonNam(g);
				GameCanvas.debug("PA32", 1);
				paintNonNu(g);
				GameCanvas.debug("PA33", 1);
				paintAoNam(g);
				GameCanvas.debug("PA34", 1);
				paintAoNu(g);
				GameCanvas.debug("PA35", 1);
				paintGangTayNam(g);
				GameCanvas.debug("PA36", 1);
				paintGangTayNu(g);
				GameCanvas.debug("PA37", 1);
				paintQuanNam(g);
				GameCanvas.debug("PA38", 1);
				paintQuanNu(g);
				GameCanvas.debug("PA39", 1);
				paintGiayNam(g);
				GameCanvas.debug("PA40", 1);
				paintGiayNu(g);
				GameCanvas.debug("PA41", 1);
				paintLien(g);
				GameCanvas.debug("PA42", 1);
				paintNhan(g);
				GameCanvas.debug("PA43", 1);
				paintNgocBoi(g);
				GameCanvas.debug("PA44", 1);
				paintPhu(g);
				GameCanvas.debug("PA45", 1);
				paintBinhkhi(g);
				paintUIEliteShop(g);
				paintUILuckySprin(g);
				GameCanvas.debug("PA46", 1);
				paintThuoc(g);
				GameCanvas.debug("PA47", 1);
				paintThuocKhoa(g);
				GameCanvas.debug("PA48", 1);
				paintTaphoa(g);
				GameCanvas.debug("PA49", 1);
				paintTaphoakhoa(g);
				GameCanvas.debug("PA50", 1);
				paintCuonghoa(g);
				paintGianHang(g);
				PaintAuctionBuy(g);
				paintChuyenHoa(g);
				GameCanvas.debug("PA51", 1);
				paintTachHT(g);
				paintLuyenThu(g);
				paintLuyenAo(g);
				GameCanvas.debug("PA52", 1);
				paintGhepngoc(g);
				GameCanvas.debug("PA53", 1);
				paintLuyenThach(g);
				paintRuong(g);
				paintItemDell(g);
				GameCanvas.debug("PA54", 1);
				paintItemTrade(g);
				GameCanvas.debug("PA55", 1);
				paintLuyenNgoc(g);
				paintKhamNgoc(g);
				paintGiaoDo(g);
				paintGotNgoc(g);
				paintThaoNgoc(g);
			}
			else if (isPaintZone)
			{
				GameCanvas.debug("PA56", 1);
				paintZone(g);
			}
			paintUIAuto(g);
			paintNpcListModal(g);
			paintAutoUseConfig(g);
			GameCanvas.debug("PA57", 1);
			paintTask(g);
			paintCharInMap(g);
			paintTeam(g);
			paintClanList(g);
			paintFindTeam(g);
			paintFriend(g);
			paintList(g);
			paintClanInfo(g);
			DauGiaScr.paint(g);
			PhucLoi.paint(g);
			TinNhan.paint(g);
			HoatDong.paint(g);
			Ranking.paint(g);
			AdminPanel.paint(g);
			DameLogScr.paint(g);
			OfflineAutoScr.paint(g);
			FlySwordUi.paint(g);
			GameCanvas.debug("PA58", 1);
			paintItemInfo(g);
			paintListRanked(g);
			GameCanvas.debug("PA59", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			if (GameCanvas.isTouch && (GameCanvas.w >= 320 || GameCanvas.isPortraitUI()))
			{
				int cmdY = GameCanvas.getCmdBarY();
				int btnW = GameCanvas.getCmdButtonW();
				int btnH = GameCanvas.getCmdButtonH();
				int visW = GameCanvas.getVisibleWidth();
				if (left != null && (left != menu || GameCanvas.isPortraitUI()))
				{
					if (GameCanvas.isPortraitUI())
					{
						left.x = 0;
						left.y = 0;
					}
					else
					{
						left.x = GameCanvas.getSafeLeftPad();
						left.y = cmdY;
						left.w = btnW;
						left.h = btnH;
					}
				}
				if (center != null)
				{
					if (GameCanvas.isPortraitUI())
					{
						center.x = 0;
						center.y = 0;
					}
					else
					{
						center.x = visW / 2 - btnW / 2;
						center.y = cmdY;
						center.w = btnW;
						center.h = btnH;
					}
				}
				if (right != null && (right != cmdFocus || GameCanvas.isPortraitUI()))
				{
					if (GameCanvas.isPortraitUI())
					{
						right.x = 0;
						right.y = 0;
					}
					else
					{
						right.x = GameCanvas.getSafeRightX(btnW);
						right.y = cmdY;
						right.w = btnW;
						right.h = btnH;
					}
				}
			}
		}
		base.paint(g);
		if (GameCanvas.isTouch && GameCanvas.isTouchControl && !FeaturePanel.isShow)
		{
			paintTouchControl(g);
			isPaintSelectSkill = true;
		}
		FeaturePanel.paint(g);
		paintTime(g);
		resetTranslate(g);
		paintAlert(g);
		resetTranslate(g);
		paintLucky_Draw(g);
		resetTranslate(g);
		DCTK.paint(g);
		resetTranslate(g);
		Info.paint(g);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		if (!FeaturePanel.isShow)
		{
			ChatTextField.gI().paint(g);
		}
		resetTranslate(g);
		InfoMe.paint(g);
	}


	public bool isOpeningUI()
	{
		return false;
	}

	private void paintList(mGraphics g)
	{
		if (!isPaintList)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.LIST, false);
		xstart = popupX + 5;
		ystart = popupY + 40;
		if (vList.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, mFont.CENTER);
			return;
		}
		int listRows = GameCanvas.isPortraitUI() ? System.Math.Max(5, (popupH - 64) / indexSize) : 5;
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * listRows + 8);
		resetTranslate(g);
		scrMain.setStyle(vList.size(), indexSize, xstart, ystart, popupW - 3, indexSize * listRows + 4, true, 1);
		if (Main.isPC || GameCanvas.isPortraitUI())
		{
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * listRows + 6);
		}
		else
		{
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 4 + 6);
		}
		indexRowMax = vList.size();
		int maxSideNameW = System.Math.Max(50, (popupW - 44) / 2);
		for (int i = 0; i < vList.size(); i++)
		{
			DunItem dunItem = null;
			try
			{
				dunItem = (DunItem)vList.elementAt(i);
			}
			catch (Exception)
			{
			}
			if (dunItem != null)
			{
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
				}
				mFont.tahoma_7_yellow.drawString(g, trimTeamText(mFont.tahoma_7_yellow, dunItem.name1, maxSideNameW), xstart + (popupW - 10) / 2 - popupW / 4, ystart + i * indexSize + indexSize / 2 - 6, 2);
				mFont.tahoma_7b_red.drawString(g, " vs ", xstart + (popupW - 10) / 2, ystart + i * indexSize + indexSize / 2 - 6, 2);
				mFont.tahoma_7_yellow.drawString(g, trimTeamText(mFont.tahoma_7_yellow, dunItem.name2, maxSideNameW), xstart + (popupW - 10) / 2 + popupW / 4, ystart + i * indexSize + indexSize / 2 - 6, 2);
			}
		}
		paintNumCount(g);
	}

	public static MyVector getFilteredCharsInMap()
	{
		MyVector filtered = new MyVector();
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char c = (Char)vCharInMap.elementAt(i);
			if (c != null && !c.isNhanbanz())
			{
				filtered.addElement(c);
			}
		}
		return filtered;
	}

	public static int getFilteredCharIndex(int targetCharID)
	{
		if (targetCharID == -1) return -1;
		MyVector filtered = getFilteredCharsInMap();
		for (int i = 0; i < filtered.size(); i++)
		{
			Char c = (Char)filtered.elementAt(i);
			if (c != null && c.charID == targetCharID)
			{
				return i;
			}
		}
		return -1;
	}

	private void paintCharInMap(mGraphics g)
	{
		if (!isPaintCharInMap)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.LIST, false);
		MyVector filteredChars = getFilteredCharsInMap();
		xstart = popupX + 6;
		ystart = popupY + 38;
		int listH = GameCanvas.isPortraitUI() ? (popupH - 60) : (popupH - 54);
		int num = System.Math.Max(4, listH / indexSize);
		if (filteredChars.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.NO_ONE, popupX + popupW / 2, popupY + 50, mFont.CENTER);
			return;
		}
		int boxH = indexSize * num + 6;
		g.setColor(6425);
		g.fillRect(xstart, ystart - 2, popupW - 12, boxH);
		resetTranslate(g);
		int totalFiltered = filteredChars.size();
		if (indexRow >= totalFiltered)
		{
			indexRow = totalFiltered - 1;
		}
		scrMain.setStyle(totalFiltered, indexSize, xstart, ystart, popupW - 12, boxH - 2, true, 1);
		scrMain.setClip(g, xstart, ystart, popupW - 12, boxH - 2);
		indexRowMax = totalFiltered;
		for (int i = 0; i < totalFiltered; i++)
		{
			Char obj = (Char)filteredChars.elementAt(i);
			if (obj != null)
			{
				int rowX = xstart + 3;
				int rowW = popupW - 18;
				int rowY = ystart + i * indexSize + 2;
				int rowH = indexSize - 4;
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(rowX, rowY, rowW, rowH);
					g.setColor(16777215);
					g.drawRect(rowX, rowY, rowW, rowH);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(rowX, rowY, rowW, rowH);
					g.setColor(13932896);
					g.drawRect(rowX, rowY, rowW, rowH);
				}
				int midY = ystart + i * indexSize + indexSize / 2;
				SmallImage.drawSmallImage(g, 647, rowX + 10, midY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				string label = obj.cName + " - " + mResources.level + ": " + obj.clevel;
				if (cLastFocusID > 0 && cLastFocusID == obj.charID)
				{
					mFont.tahoma_7_yellow.drawString(g, label, rowX + 20, midY - 6, 0);
				}
				else if (obj.statusMe == 14)
				{
					mFont.tahoma_7_grey.drawString(g, label, rowX + 20, midY - 6, 0);
				}
				else
				{
					mFont.tahoma_7_green.drawString(g, label, rowX + 20, midY - 6, 0);
				}
			}
		}
		paintNumCount(g);
	}

	private void paintFoodEffect(mGraphics g)
	{
		try
		{
			resetTranslate(g);
		}
		catch (Exception)
		{
		}
	}

	private void paintWaypointArrow(mGraphics g)
	{
		int num = 10;
		for (int i = 0; i < TileMap.vGo.size(); i++)
		{
			Waypoint waypoint = (Waypoint)TileMap.vGo.elementAt(i);
			if (waypoint.minY == 0 || waypoint.maxY >= TileMap.pxh - 24)
			{
				if (waypoint.maxY <= TileMap.pxh / 2)
				{
					int x = waypoint.minX + (waypoint.maxX - waypoint.minX) / 2;
					int y = waypoint.minY + (waypoint.maxY - waypoint.minY) / 2 + runArrow;
					if (GameCanvas.isTouch)
					{
						y = waypoint.maxY + (waypoint.maxY - waypoint.minY) + runArrow + num;
					}
					SmallImage.drawSmallImage(g, 1213, x, y, 6, StaticObj.VCENTER_HCENTER);
				}
				else if (waypoint.minY >= TileMap.pxh / 2)
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.minX + (waypoint.maxX - waypoint.minX) / 2, waypoint.minY - 12 - runArrow, 4, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (waypoint.maxX <= TileMap.pxw / 2)
			{
				if (!GameCanvas.isTouch)
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.maxX + 12 + runArrow, waypoint.maxY - 12, 2, StaticObj.VCENTER_HCENTER);
				}
				else
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.maxX + 12 + runArrow, waypoint.maxY - 32, 2, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (waypoint.minX >= TileMap.pxw / 2)
			{
				if (!GameCanvas.isTouch)
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.minX - 12 - runArrow, waypoint.maxY - 12, 0, StaticObj.VCENTER_HCENTER);
				}
				else
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.minX - 12 - runArrow, waypoint.maxY - 32, 0, StaticObj.VCENTER_HCENTER);
				}
			}
		}
	}

	private void paintArrowPointToNPC(mGraphics g)
	{
		try
		{
			int num = getTaskNpcId();
			if (num == -1)
			{
				return;
			}
			Npc npc = null;
			for (int i = 0; i < vNpc.size(); i++)
			{
				Npc npc2 = (Npc)vNpc.elementAt(i);
				if (npc2.template.npcTemplateId == num)
				{
					if (npc == null)
					{
						npc = npc2;
					}
					else if (Res.abs(npc2.cx - Char.getMyChar().cx) < Res.abs(npc.cx - Char.getMyChar().cx))
					{
						npc = npc2;
					}
				}
			}
			if (npc == null || npc.statusMe == 15 || (npc.cx > cmx - 40 && npc.cx < cmx - 40 + gW && npc.cy > cmy && npc.cy < cmy + gH) || GameCanvas.gameTick % 10 < 5)
			{
				return;
			}
			int num2 = npc.cx - Char.getMyChar().cx;
			int num3 = npc.cy - Char.getMyChar().cy;
			int x = 0;
			int y = 0;
			int transform = 0;
			if (num2 > 0 && num3 >= 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = gW - 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 0;
				}
				else
				{
					x = gW / 2;
					y = gH - 10;
					transform = 5;
				}
			}
			else if (num2 >= 0 && num3 < 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = gW - 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 0;
				}
				else
				{
					x = gW / 2;
					y = 10;
					transform = 6;
				}
			}
			if (num2 < 0 && num3 >= 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 3;
				}
				else
				{
					x = gW / 2;
					y = gH - 10;
					transform = 5;
				}
			}
			else if (num2 <= 0 && num3 < 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 3;
				}
				else
				{
					x = gW / 2;
					y = 10;
					transform = 6;
				}
			}
			resetTranslate(g);
			SmallImage.drawSmallImage(g, 992, x, y, transform, StaticObj.VCENTER_HCENTER);
		}
		catch (Exception)
		{
		}
	}

	public static void resetTranslate(mGraphics g)
	{
		Scroll.FlushPendingScrollbar(g);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
	}

	static void EnsureBtnAuto2Loaded()
	{
		int zoom = mGraphics.zoomLevel;
		if (_btnAuto2ZoomLoaded == zoom) return;
		_btnAuto2ZoomLoaded = zoom; _btnAuto2Img = null; _btnAuto2Frames = null;
		_btnAuto2FrameIdx = -1;

		try { _btnAuto2Img = GameCanvas.loadImage("/hd/btn_auto2/img"); } catch { }
		try
		{
			byte[] data = mSystem.convetToByte(new myReader(Main.res + "/x" + zoom + "/hd/btn_auto2/data").buffer);
			string txt = Encoding.UTF8.GetString(data);
			string[] lines = txt.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
			var frames = new int[lines.Length][]; int count = 0, z = zoom <= 0 ? 1 : zoom;
			foreach (var line in lines)
			{
				string[] p = line.Trim().Split(';');
				if (p.Length < 5) continue;
				if (!int.TryParse(p[1], out int x) || !int.TryParse(p[2], out int y) ||
					!int.TryParse(p[3], out int w) || !int.TryParse(p[4], out int h)) continue;
				frames[count++] = new[] { x / z, y / z, Math.Max(1, w / z), Math.Max(1, h / z) };
			}
			if (count > 0) { if (count < frames.Length) { var t = new int[count][]; Array.Copy(frames, 0, t, 0, count); frames = t; } _btnAuto2Frames = frames; }
		}
		catch { }
	}

	static void PaintBtnAuto2EffectAt(mGraphics g, int cx, int cy)
	{
		EnsureBtnAuto2Loaded();
		if (_btnAuto2Img == null || _btnAuto2Frames == null || _btnAuto2Frames.Length == 0) return;
		_btnAuto2FrameIdx = (int)((mSystem.currentTimeMillis() / 40L) % _btnAuto2Frames.Length);
		int[] fr = _btnAuto2Frames[_btnAuto2FrameIdx];
		if (fr?.Length >= 4) g.drawRegion(_btnAuto2Img, fr[0], fr[1], fr[2], fr[3], 0, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);
	}

	static void PaintBtnAuto2EffectAt(mGraphics g, int cx, int cy, int dstW, int dstH)
	{
		EnsureBtnAuto2Loaded();
		if (_btnAuto2Img == null || _btnAuto2Frames == null || _btnAuto2Frames.Length == 0) return;
		_btnAuto2FrameIdx = (int)((mSystem.currentTimeMillis() / 40L) % _btnAuto2Frames.Length);
		int[] fr = _btnAuto2Frames[_btnAuto2FrameIdx];
		if (fr?.Length >= 4) g.drawRegion(_btnAuto2Img, fr[0], fr[1], fr[2], fr[3], 0, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER, dstW, dstH);
	}

	private void paintDebugInfo(mGraphics g)
	{
		int num = 0;
		try
		{
			if (GameCanvas.menu.showMenu || InfoDlg.isShow || isPaintPopup())
			{
				return;
			}
			int num2 = -7;
			if (GameCanvas.isTouch)
			{
				num2 = ((!GameCanvas.isKiemduyet) ? (-7) : 16);
			}
			int num3 = 3;
			num = 1;
			if ((!GameCanvas.isTouch || (GameCanvas.isTouch && !GameCanvas.isTouchControl)) && isPaintSelectSkill)
			{
				num3 += 30;
			}
			if (GameCanvas.isPortraitUI())
			{
				int bx, by, bw, bh, mx, my, mw, mh;
				getPortraitHudBarRect(out bx, out by, out bw, out bh, out mx, out my, out mw, out mh);
				num2 = by + bh + 4;
				g.translate(-g.getTranslateX(), -g.getTranslateY());
				// Tổ đội hiện trực tiếp bên trái dưới thanh HP/MP (không nền, không khung, bỏ nút Đội)
				paintNhiemVuDoiPanel(g, num3, ref num2);
				int num4p = (int)(mSystem.getCurrentTimeMillis() / 1000);
				int num5p = 13;
				int num6p;
				if (Char.getMyChar().vEff.size() > 0)
				{
					for (int i = 0; i < Char.getMyChar().vEff.size(); i++)
					{
						Effect effect = (Effect)Char.getMyChar().vEff.elementAt(i);
						SmallImage.drawSmallImage(g, effect.template.iconId, num3 + num5p + i * num5p * 2, num2 + 20, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
						num6p = effect.timeLenght - (num4p - effect.timeStart);
						if (num6p >= 0)
						{
							mFont.tahoma_7_white.drawString(g, NinjaUtil.getTime(num6p), num3 + num5p + i * num5p * 2, num2 + 21, mFont.CENTER, mFont.tahoma_7_grey);
						}
					}
					num2 += 30;
				}
				num6p = timeLengthMap - (num4p - timeStartMap);
				if (num6p > 0)
				{
					mFont.tahoma_7_white.drawString(g, mResources.TIME + NinjaUtil.getTime(num6p), num3, num2, 0, mFont.tahoma_7_grey);
					num2 += 12;
				}
				num2 -= 12;
			}
			else
			{
				if (GameCanvas.isTouch)
				{
					num2 += 45 + Info.hI;
					if (GameCanvas.isTouchControlSmallScreen)
					{
						num2 += 35;
					}
				}
				g.translate(-g.getTranslateX(), -g.getTranslateY());
				if (GameCanvas.isTouchControlLargeScreen)
				{
					int num4 = (int)(mSystem.getCurrentTimeMillis() / 1000);
					int num5 = 13;
					int num6;
					for (int i = 0; i < Char.getMyChar().vEff.size(); i++)
					{
						Effect effect = (Effect)Char.getMyChar().vEff.elementAt(i);
						SmallImage.drawSmallImage(g, effect.template.iconId, num3 + num5 + i * num5 * 2, num2 + 27, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
						num6 = effect.timeLenght - (num4 - effect.timeStart);
						if (num6 >= 0)
						{
							mFont.tahoma_7_white.drawString(g, NinjaUtil.getTime(num6), num3 + num5 + i * num5 * 2, num2 + 28, mFont.CENTER, mFont.tahoma_7_grey);
						}
					}
					num6 = timeLengthMap - (num4 - timeStartMap);
					if (Char.getMyChar().vEff.size() > 0)
					{
						num2 += 27;
					}
					if (num6 > 0)
					{
						mFont.tahoma_7_white.drawString(g, mResources.TIME + NinjaUtil.getTime(num6), num3, num2 += 12, 0, mFont.tahoma_7_grey);
					}
				}
				// Panel Nhiệm vụ / Đội
				paintNhiemVuDoiPanel(g, num3, ref num2);
			}

			if (Char.getMyChar().clevel <= 20)
			{
				if (Char.getMyChar().pPoint > 0)
				{
					string st = "+" + Char.getMyChar().pPoint + " " + mResources.POTENIAL;
					mFont.tahoma_7_yellow.drawString(g, st, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				if (Char.getMyChar().sPoint > 0)
				{
					string st2 = "+" + Char.getMyChar().sPoint + " " + mResources.SKILL_PT;
					mFont.tahoma_7_yellow.drawString(g, st2, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			if (Handle.T != null)
            {
                xM[0] = num3;
                yM[0] = num2 + 12;
                if (GameCanvas.gameTick % 10 > 4)
                {
                    mFont.tahoma_7_red.drawString(g, Handle.T.ToString(), num3, num2 += 12, 0, mFont.tahoma_7_grey);
                }
                else
                {
                    mFont.tahoma_7_yellow.drawString(g, Handle.T.ToString(), num3, num2 += 12, 0, mFont.tahoma_7_grey);
                }
            }
			if (ChatManager.gI().waitList.size() > 0)
			{
				xM[0] = num3;
				yM[0] = num2 + 12;
				string st3 = "+" + ChatManager.gI().waitList.size() + " " + mResources.private_message;
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_red.drawString(g, st3, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, st3, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			if (ChatManager.isMessageClan || ChatManager.isMessagePt)
			{
				string st4 = string.Empty;
				xM[1] = num3;
				yM[1] = num2 + 12;
				if (ChatManager.isMessageClan && ChatManager.isMessagePt)
				{
					st4 = mResources.CLANPT_MESSAGE[0];
				}
				else if (ChatManager.isMessageClan)
				{
					st4 = mResources.CLANPT_MESSAGE[1];
				}
				else if (ChatManager.isMessagePt)
				{
					st4 = mResources.CLANPT_MESSAGE[2];
				}
				if (GameCanvas.gameTick % 10 > 7)
				{
					mFont.tahoma_7_red.drawString(g, st4, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, st4, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			if (TileMap.typeMap == TileMap.MAP_CHIENTRUONG && Char.getMyChar().charFocus != null)
			{
				if (Char.getMyChar().charFocus.cTypePk == Char.PK_PHE1)
				{
					mFont.tahoma_7_white.drawString(g, mResources.WHITE_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().charFocus.cTypePk == Char.PK_PHE2)
				{
					mFont.tahoma_7_white.drawString(g, mResources.BLACK_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().charFocus.cTypePk == Char.PK_PHE3)
				{
					mFont.tahoma_7_white.drawString(g, mResources.PHE3_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			else if (TileMap.typeMap == TileMap.MAP_CHIENTRUONG && Char.getMyChar().mobFocus != null)
			{
				if (Char.getMyChar().mobFocus.templateId == 96)
				{
					mFont.tahoma_7_white.drawString(g, mResources.BLACK_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().mobFocus.templateId == 97)
				{
					mFont.tahoma_7_white.drawString(g, mResources.WHITE_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().mobFocus.templateId == 93)
				{
					mFont.tahoma_7_white.drawString(g, mResources.PHE3_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, mResources.NEUTRAL, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			num = 3;
			if (Char.getMyChar().mobFocus != null && Char.getMyChar().mobFocus.hp > 0 && Char.getMyChar().mobFocus.status != 0 && Char.getMyChar().mobFocus.status != 1)
			{
				num = 4;
				MobTemplate template = Char.getMyChar().mobFocus.getTemplate();
				string text3 = template.name + " lv" + Char.getMyChar().mobFocus.level;
				if (Char.getMyChar().mobFocus.templateId != 0 && Char.getMyChar().mobFocus.templateId != 142 && Char.getMyChar().mobFocus.templateId != 143)
				{
					string text2 = text3;
					text3 = text2 + ": " + NinjaUtil.numberToString(Char.getMyChar().mobFocus.hp.ToString()) + "/" + NinjaUtil.numberToString(Char.getMyChar().mobFocus.maxHp.ToString());
				}
				g.setColor(Char.getMyChar().mobFocus.getHPColor());
				num2 += 12;
				g.fillRect(num3, num2 + 5, 5, 5);
				g.setColor(0);
				g.drawRect(num3, num2 + 5, 5, 5);
				mFont.tahoma_7_white.drawString(g, text3, num3 + 12, num2, 0, mFont.tahoma_7_grey);
			}
			else if (Char.getMyChar().npcFocus != null)
			{
				num = 5;
				mFont.tahoma_7_yellow.drawString(g, Char.getMyChar().npcFocus.template.name + "[" + Char.getMyChar().npcFocus.template.npcTemplateId + "]", num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
			else if (Char.getMyChar().charFocus != null)
			{
				num = 6;
				g.setColor(Char.getMyChar().charFocus.getClassColor());
				num2 += 12;
				g.fillRect(num3, num2 + 5, 5, 5);
				g.setColor(0);
				g.drawRect(num3, num2 + 5, 5, 5);
				mFont.tahoma_7_white.drawString(g, Char.getMyChar().charFocus.cName + " lv" + Char.getMyChar().charFocus.clevel + ": " + Char.getMyChar().charFocus.cHP + "/" + Char.getMyChar().charFocus.cMaxHP, num3 + 12, num2, 0, mFont.tahoma_7_grey);
			}
			if (TileMap.typeMap == TileMap.MAP_DAUTRUONG)
			{
				mFont.tahoma_7_white.drawString(g, mResources.ACHIEVEMENT + ": " + Char.getMyChar().countKill, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				mFont.tahoma_7_white.drawString(g, mResources.MAX + ": " + Char.getMyChar().countKillMax, num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
			else if (TileMap.typeMap == TileMap.MAP_PB || TileMap.mapID == 114 || TileMap.mapID == 115 || TileMap.mapID == 116)
			{
				mFont.tahoma_7_white.drawString(g, mResources.PROPERTY + ": " + Char.pointPB, num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
			else if (TileMap.typeMap == TileMap.MAP_CHIENTRUONG)
			{
				mFont.tahoma_7_white.drawString(g, mResources.PROPERTY + ": " + Char.pointChienTruong, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				mFont.tahoma_7_white.drawString(g, mResources.TITLE_CT[Char.getCT()], num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
		
			g.translate(-g.getTranslateX(), -g.getTranslateY());
		}
		catch (Exception)
		{
			Out.println("paintDebugInfo: line " + num);
		}
	}
}
