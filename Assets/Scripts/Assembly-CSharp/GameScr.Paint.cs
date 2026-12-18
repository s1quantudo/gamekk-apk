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
			int topY, btnSz, xTray, xBag, xChat, xMod, modW, modH;
			getPortraitTopQuickLayout(out topY, out btnSz, out xTray, out xBag, out xChat, out xMod, out modW, out modH);
			baseY = topY + btnSz + 6;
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
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * 5 + 8);
		resetTranslate(g);
		scrMain.setStyle(vList.size(), indexSize, xstart, ystart, popupW - 3, indexSize * 5 + 4, true, 1);
		if (Main.isPC)
		{
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 5 + 6);
		}
		else
		{
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 4 + 6);
		}
		indexRowMax = vList.size();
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
				mFont.tahoma_7_yellow.drawString(g, dunItem.name1, xstart + (popupW - 10) / 2 - popupW / 4, ystart + i * indexSize + indexSize / 2 - 6, 2);
				mFont.tahoma_7b_red.drawString(g, " vs ", xstart + (popupW - 10) / 2, ystart + i * indexSize + indexSize / 2 - 6, 2);
				mFont.tahoma_7_yellow.drawString(g, dunItem.name2, xstart + (popupW - 10) / 2 + popupW / 4, ystart + i * indexSize + indexSize / 2 - 6, 2);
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
		int listH = popupH - 54;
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
				num2 = ((!GameCanvas.isKiemduyet) ? Info.hI : 14) + 10;
			}
			else if (GameCanvas.isTouch)
			{
				num2 += 45 + Info.hI;
				if (GameCanvas.isTouchControlSmallScreen)
				{
					num2 += 35;
				}
			}
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			if (GameCanvas.isTouchControlLargeScreen || GameCanvas.isPortraitUI())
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
			if (Char.getMyChar().mobFocus != null)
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

	public static void startFlyText(string flyString, int x, int y, int dx, int dy, int color)
	{
		int len = flyTextState.Length;
		int num = -1;
		int oldestIdx = 0;
		int oldestState = -1;
		for (int i = 0; i < len; i++)
		{
			if (flyTextState[i] == -1)
			{
				num = i;
				break;
			}
			if (flyTextState[i] > oldestState)
			{
				oldestState = flyTextState[i];
				oldestIdx = i;
			}
		}
		if (num == -1)
		{
			num = oldestIdx;
		}
		int adjY = y;
		for (int step = 0; step < 3; step++)
		{
			bool clash = false;
			for (int j = 0; j < len; j++)
			{
				if (j != num && flyTextState[j] >= 0 && flyTextState[j] < 10 && Res.abs(flyTextX[j] - x) < 20 && Res.abs(flyTextY[j] - adjY) < 10)
				{
					clash = true;
					break;
				}
			}
			if (!clash)
			{
				break;
			}
			adjY -= 9;
		}
		flyTextColor[num] = color;
		flyTextString[num] = flyString;
		flyTextX[num] = x;
		flyTextY[num] = adjY;
		flyTextDx[num] = dx;
		flyTextDy[num] = dy;
		flyTextState[num] = 0;
	}

	public static void updateFlyText()
	{
		int len = flyTextState.Length;
		for (int i = 0; i < len; i++)
		{
			if (flyTextState[i] != -1)
			{
				flyTextState[i] += Res.abs(flyTextDy[i]);
				if (flyTextState[i] > 40)
				{
					flyTextState[i] = -1;
				}
				flyTextX[i] += flyTextDx[i];
				flyTextY[i] += flyTextDy[i];
			}
		}
	}

	public static void paintFlyText(mGraphics g)
	{
		int len = flyTextState.Length;
		for (int i = 0; i < len; i++)
		{
			if (flyTextState[i] != -1 && GameCanvas.isPaint(flyTextX[i], flyTextY[i]))
			{
				if (g.drawGkkDamage(flyTextString[i], flyTextX[i], flyTextY[i], flyTextColor[i], flyTextState[i]))
				{
					continue;
				}
				if (flyTextColor[i] == mFont.RED)
				{
					mFont.bigNumber_red.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.YELLOW)
				{
					mFont.bigNumber_yellow.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.GREEN)
				{
					mFont.bigNumber_green.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.FATAL || flyTextColor[i] == mFont.PVP_FATAL)
				{
					mFont.bigNumber_red.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.FATAL_ME)
				{
					mFont.bigNumber_While.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER, mFont.numberb_red);
				}
				else if (flyTextColor[i] == mFont.MISS || flyTextColor[i] == mFont.PVP_MISS)
				{
					mFont.bigNumber_blue.drawString(g, "Né", flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.ORANGE || flyTextColor[i] == mFont.PVP_NORMAL)
				{
					mFont.bigNumber_orange.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.ADDMONEY)
				{
					mFont.tahoma_7_yellow.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER, mFont.tahoma_7_red);
				}
				else if (flyTextColor[i] == mFont.MISS_ME)
				{
					mFont.bigNumber_red.drawString(g, "Né", flyTextX[i], flyTextY[i], mFont.CENTER);
				}
			}
		}
	}

	public static void startLanterns(int x, int y)
	{
		vLanterns.addElement(new Lanterns(x, y));
	}

	public static void paintLanterns(mGraphics g)
	{
		for (int i = 0; i < vLanterns.size(); i++)
		{
			((Lanterns)vLanterns.elementAt(i)).paint(g);
		}
	}

	public static void updateLanterns()
	{
		for (int i = 0; i < vLanterns.size(); i++)
		{
			((Lanterns)vLanterns.elementAt(i)).update();
			if (((Lanterns)vLanterns.elementAt(i)).isEnd)
			{
				vLanterns.removeElementAt(i);
			}
		}
	}

	public static void loadSplash()
	{
		if (imgSplash == null)
		{
			imgSplash = new Image[3];
			for (int i = 0; i < 3; i++)
			{
				imgSplash[i] = GameCanvas.loadImage("/e/sp" + i + string.Empty);
			}
		}
		splashX = new int[2];
		splashY = new int[2];
		splashState = new int[2];
		splashF = new int[2];
		splashDir = new int[2];
		splashState[0] = (splashState[1] = -1);
	}

	public static bool startSplash(int x, int y, int dir)
	{
		int num = ((splashState[0] != -1) ? 1 : 0);
		if (splashState[num] != -1)
		{
			return false;
		}
		splashState[num] = 0;
		splashDir[num] = dir;
		splashX[num] = x;
		splashY[num] = y;
		return true;
	}

	public static void updateSplash()
	{
		for (int i = 0; i < 2; i++)
		{
			if (splashState[i] != -1)
			{
				splashState[i]++;
				splashX[i] += splashDir[i] << 2;
				splashY[i]--;
				if (splashState[i] >= 6)
				{
					splashState[i] = -1;
				}
				else
				{
					splashF[i] = (splashState[i] >> 1) % 3;
				}
			}
		}
	}

	public static void paintSplash(mGraphics g)
	{
		for (int i = 0; i < 2; i++)
		{
			if (splashState[i] != -1)
			{
				if (splashDir[i] == 1)
				{
					g.drawImage(imgSplash[splashF[i]], splashX[i], splashY[i], 3);
				}
				else
				{
					g.drawRegion(imgSplash[splashF[i]], 0, 0, mGraphics.getImageWidth(imgSplash[splashF[i]]), mGraphics.getImageHeight(imgSplash[splashF[i]]), 2, splashX[i], splashY[i], 3);
				}
			}
		}
	}

	public void loadCmdBar()
	{
		hpBarX = 63;
		hpBarY = cmdBarY + 7;
		hpBarW = gW - 84 - 30 + 15;
		expBarW = gW - 44 - 4;
		hpBarH = 5;
		if (GameCanvas.w > 176)
		{
			hpBarW -= 50;
			expBarW -= 50;
			hpBarX += 15;
			hpBarW -= 15;
		}
		loadInforBar();
	}

	private void loadInforBar()
	{
		if (GameCanvas.isPortraitUI())
		{
			int barX, barY, barW, barH, miniX, miniY, miniW, miniH;
			getPortraitHudBarRect(out barX, out barY, out barW, out barH, out miniX, out miniY, out miniW, out miniH);
			TileMap.setPosMiniMap(miniX, miniY, miniW, miniH);
			if (menu != null)
			{
				menu.img = null;
				menu.x = 0;
				menu.y = 0;
			}
			if (cmdFocus != null)
			{
				cmdFocus.caption = "Đổi MT";
				cmdFocus.x = 0;
				cmdFocus.y = 0;
			}
			return;
		}
		if (cmdFocus != null && !string.IsNullOrEmpty(cmdFocus.caption))
		{
			cmdFocus.caption = string.Empty;
		}
		if (GameCanvas.isTouch)
		{
			hpBarW = 82;
			mpBarW = 57;
			hpBarX = 52;
			hpBarY = ((!GameCanvas.isKiemduyet) ? (10 + Info.hI) : 25);
			expBarW = gW - 61;
			int topY = (!GameCanvas.isKiemduyet) ? Info.hI : 16;
			int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
			getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
			menu.x = topCxMenu - 14;
			menu.y = topCy - 14;
			xInvBtn = topCxBag - 14;
			yInvBtn = topCy - 14;
			xC = topCxChat - 14;
			yC = topCy - 14;
			if (GameCanvas.isTouchControlSmallScreen)
			{
				menu.x = gW / 2 - 38;
				menu.y = gH - 34;
			}
			TileMap.setPosMiniMap(GameCanvas.w - 60, topY, 60, 42);
		}
	}

	private void getTrangBiLayout(out bool isPortrait, out int slotSz, out int stepY, out int itemStartY,
	                              out int itemLeftCol, out int itemRightEdge, out int rightColX, out int gemY)
	{
		isPortrait = GameCanvas.isPortraitUI();
		slotSz = indexSize - 2;
		if (isPortrait)
		{
			stepY = slotSz + 2;
			int gridSpan = 6 * (slotSz + 3) - 3;
			itemStartY = popupY + 31;
			itemLeftCol = popupX + (popupW - gridSpan) / 2;
			itemRightEdge = itemLeftCol + gridSpan + 1;
			rightColX = 0;
			gemY = itemStartY + 5 * stepY + slotSz + 5;
			return;
		}
		stepY = slotSz + 3;
		int frameTop = popupY + 33;
		int frameH = popupH - 40;
		int totalItemsH = 5 * stepY + slotSz;
		int verticalMargin = (frameH - totalItemsH) / 2;
		itemStartY = frameTop + verticalMargin;
		int itemGridW = 6 * (slotSz + 3);
		itemLeftCol = popupX + 2 + verticalMargin;
		itemRightEdge = itemLeftCol + itemGridW - 2;
		rightColX = popupX + 2 * verticalMargin + itemGridW - 2;
		gemY = itemStartY + 5 * stepY;
	}

	public void paintTrangbi(mGraphics g)
	{
		if (indexMenu != 4)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		g.setColor(Paint.COLORBACKGROUND);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		if (currentCharViewInfo.arrItemBody == null)
		{
			GameCanvas.paintShukiren(popupX + popupW / 2, popupY + 75, g, false);
			mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + popupW / 2, popupY + 90, 2);
			return;
		}

		bool isPortrait;
		int num, stepY, itemStartY, itemLeftCol, itemRightEdge, rightColX, gemY;
		getTrangBiLayout(out isPortrait, out num, out stepY, out itemStartY, out itemLeftCol, out itemRightEdge, out rightColX, out gemY);
		int num2 = 0;
		int gW2Local = (itemLeftCol + itemRightEdge) / 2;

		if (isPortrait)
		{
			int boxW = (itemRightEdge - itemLeftCol) + 10;
			int boxH = 5 * stepY + num + 6;
			Paint.PaintObsidianSubBox(g, itemLeftCol - 5, itemStartY - 3, boxW, boxH, 6);
		}
		else
		{
			int frameTop = popupY + 33;
			int frameH = popupH - 40;
			// X6 Obsidian layered sub-boxes for left & right columns (drawn behind slots & character)
			Paint.PaintObsidianSubBox(g, popupX + 3, frameTop, rightColX - popupX - 2, frameH, 6);
			Paint.PaintObsidianSubBox(g, rightColX + 3, frameTop, popupW - (rightColX - popupX) - 7, frameH, 6);
		}

		for (int i = 0; i < 16; i++)
		{
			switch (i)
			{
			case 0:
			case 2:
			case 4:
			case 6:
			case 8:
			{
				int sx = itemLeftCol;
				int sy = itemStartY + i / 2 * stepY;
				Item bodyIt = currentCharViewInfo.arrItemBody[i + indextabTrangbi];
				if (bodyIt != null)
				{
					Paint.PaintObsidianSlotBg(g, sx, sy, num, num, !bodyIt.isLock, 4);
				}
				else
				{
					Paint.PaintObsidianSlot(g, sx, sy, num, num, false, false, 4);
				}
				if (indextabTrangbi == 0 && bodyIt == null)
				{
					if (mResources.ITEMNAME[i].Length > 1)
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][0], sx + num / 2, sy + 2, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][1], sx + num / 2, sy + 11, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawStringVCenter(g, mResources.ITEMNAME[i][0], sx + num / 2, sy, num, mFont.CENTER);
					}
				}
				continue;
			}

			case 1:
			case 3:
			case 5:
			case 7:
			case 9:
			{
				int sx = itemRightEdge - num - 1;
				int sy = itemStartY + i / 2 * stepY;
				Item bodyIt = currentCharViewInfo.arrItemBody[i + indextabTrangbi];
				if (bodyIt != null)
				{
					Paint.PaintObsidianSlotBg(g, sx, sy, num, num, !bodyIt.isLock, 4);
				}
				else
				{
					Paint.PaintObsidianSlot(g, sx, sy, num, num, false, false, 4);
				}
				if (indextabTrangbi == 0 && bodyIt == null)
				{
					if (mResources.ITEMNAME[i].Length > 1)
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][0], sx + num / 2, sy + 2, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][1], sx + num / 2, sy + 11, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawStringVCenter(g, mResources.ITEMNAME[i][0], sx + num / 2, sy, num, mFont.CENTER);
					}
				}
				continue;
			}
			}

			if (i != 9 && i != 10 && i != 11 && i != 12 && i != 13 && i != 14 && i != 15)
			{
				continue;
			}
			int sxBot = itemLeftCol + num2 * (num + 3);
			int syBot = itemStartY + 5 * stepY;
			Item botIt = currentCharViewInfo.arrItemBody[i + indextabTrangbi];
			if (botIt != null)
			{
				Paint.PaintObsidianSlotBg(g, sxBot, syBot, num, num, !botIt.isLock, 4);
			}
			else
			{
				Paint.PaintObsidianSlot(g, sxBot, syBot, num, num, false, false, 4);
			}
			if (indextabTrangbi == 0 && botIt == null)
			{
				if (mResources.ITEMNAME[i].Length > 1)
				{
					mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][0], sxBot + num / 2, syBot + 2, 2);
					mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][1], sxBot + num / 2, syBot + 11, 2);
				}
				else
				{
					mFont.tahoma_7_grey.drawStringVCenter(g, mResources.ITEMNAME[i][0], sxBot + num / 2, syBot, num, mFont.CENTER);
				}
			}
			num2++;
		}

		if (indextabTrangbi == 0)
		{
			for (int j = 0; j < 16; j++)
			{
				Item item = currentCharViewInfo.arrItemBody[j];
				if (item == null)
				{
					continue;
				}
				if (item.eff == null)
				{
					item.eff = efs[56];
				}
				if (item.indexUI == 0 || item.indexUI == 2 || item.indexUI == 4 || item.indexUI == 6 || item.indexUI == 8 || item.indexUI == 10)
				{
					int num5 = itemLeftCol;
					int slotY = itemStartY + item.indexUI / 2 * stepY;
					paintItem(g, item, num5 - 1, slotY - 1, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, num5, slotY, num, num, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num5, slotY);
					}
				}
				else if (item.indexUI == 1 || item.indexUI == 3 || item.indexUI == 5 || item.indexUI == 7 || item.indexUI == 9)
				{
					// === SỬA: dùng rightColX thay vì popupX + popupW - num - 5 ===
					int num6 = itemRightEdge - num - 1;
					int num7 = itemStartY + item.indexUI / 2 * stepY;
					paintItem(g, item, num6 - 1, num7 - 1, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, num6, num7, num, num, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num6, num7);
					}
				}
				else if (item.indexUI == 11 || item.indexUI == 12 || item.indexUI == 13 || item.indexUI == 14 || item.indexUI == 15)
				{
					if (item.indexUI == 10)
					{
						num2 = 1;
					}
					else if (item.indexUI == 11)
					{
						num2 = 2;
					}
					else if (item.indexUI == 12)
					{
						num2 = 3;
					}
					else if (item.indexUI == 13)
					{
						num2 = 4;
					}
					else if (item.indexUI == 14)
					{
						num2 = 5;
					}
					else if (item.indexUI == 15)
					{
						num2 = 6;
					}
					int slotX = itemLeftCol + (num2 - 1) * (num + 3);
					int num9 = itemStartY + 5 * stepY;
					paintItem(g, item, slotX - 1, num9 - 1, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, slotX, num9, num, num, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, slotX, num9);
					}
				}
				if (GameCanvas.gameTick % 4 == 0)
				{
					item.indexEff++;
					if (item.indexEff >= item.eff.arrEfInfo.Length)
					{
						item.indexEff = 0;
					}
				}
			}
		}

		if (indextabTrangbi > 0)
		{
			for (int k = 0; k < 16; k++)
			{
				Item item2 = currentCharViewInfo.arrItemBody[k + indextabTrangbi];
				if (item2 == null)
				{
					continue;
				}
				int num10 = item2.indexUI - 16;
				if (item2.eff == null)
				{
					item2.eff = efs[56];
				}
				switch (num10)
				{
				case 0:
				case 2:
				case 4:
				case 6:
				case 8:
				case 10:
				{
					int num13 = itemLeftCol;
					int slotY2 = itemStartY + num10 / 2 * stepY;
					paintItem(g, item2, num13 - 1, slotY2 - 1, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, num13, slotY2, num, num, !item2.isLock, 4);
					if (item2.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num13, slotY2);
					}
					break;
				}
				case 1:
				case 3:
				case 5:
				case 7:
				case 9:
				{
					// === SỬA: dùng rightColX thay vì popupX + popupW - num - 5 ===
					int num14 = itemRightEdge - num - 1;
					int num15 = itemStartY + num10 / 2 * stepY;
					paintItem(g, item2, num14 - 1, num15 - 1, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, num14, num15, num, num, !item2.isLock, 4);
					if (item2.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num14, num15);
					}
					break;
				}
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				{
					switch (num10)
					{
					case 10:
						num2 = 1;
						break;
					case 11:
						num2 = 2;
						break;
					case 12:
						num2 = 3;
						break;
					case 13:
						num2 = 4;
						break;
					case 14:
						num2 = 5;
						break;
					case 15:
						num2 = 6;
						break;
					}
					int slotX2 = itemLeftCol + (num2 - 1) * (num + 3);
					int num12 = itemStartY + 5 * stepY;
					paintItem(g, item2, slotX2 - 1, num12 - 1, 0, 1, true);
					Paint.PaintObsidianSlotBorder(g, slotX2, num12, num, num, !item2.isLock, 4);
					if (item2.isLock)
					{
						Paint.PaintObsidianLockBadge(g, slotX2, num12);
					}
					break;
				}
				}
				if (GameCanvas.gameTick % 4 == 0)
				{
					item2.indexEff++;
					if (item2.indexEff >= item2.eff.arrEfInfo.Length)
					{
						item2.indexEff = 0;
					}
				}
			}
		}

		for (int l = 0; l < 16; l++)
		{
			if (indexTitle != 1 || l != indexSelect)
			{
				continue;
			}
			switch (l)
			{
			case 0:
			case 2:
			case 4:
			case 6:
			case 8:
				Paint.PaintObsidianSlotFocus(g, itemLeftCol, itemStartY + l / 2 * stepY, num, num, 4);
				continue;
			case 1:
			case 3:
			case 5:
			case 7:
			case 9:
				Paint.PaintObsidianSlotFocus(g, itemRightEdge - num - 1, itemStartY + l / 2 * stepY, num, num, 4);
				continue;
			}
			if (l == 9 || l == 10 || l == 11 || l == 12 || l == 13 || l == 14 || l == 15)
			{
				switch (l)
				{
				case 9:
					num2 = 0;
					break;
				case 10:
					num2 = 1;
					break;
				case 11:
					num2 = 2;
					break;
				case 12:
					num2 = 3;
					break;
				case 13:
					num2 = 4;
					break;
				case 14:
					num2 = 5;
					break;
				case 15:
					num2 = 6;
					break;
				}
				int focusBotX = itemLeftCol + (num2 - 1) * (num + 3);
				int focusBotY = itemStartY + 5 * stepY;
				Paint.PaintObsidianSlotFocus(g, focusBotX, focusBotY, num, num, 4);
			}
		}

		Part part = parts[currentCharViewInfo.head];
		Part part2 = parts[currentCharViewInfo.leg];
		Part part3 = parts[currentCharViewInfo.body];
		Part part4 = parts[currentCharViewInfo.wp];
		if (currentCharViewInfo.arrItemBody != null && currentCharViewInfo.arrItemBody[11] != null)
		{
			part = parts[currentCharViewInfo.arrItemBody[11].template.part];
		}
		if (part.pi == null || part.pi.Length < 8)
		{
			part = Char.getMyChar().getDefaultHead(Char.getMyChar().cgender);
		}
		else
		{
			for (int m = 0; m < part.pi.Length; m++)
			{
				if (part.pi[m] == null || !SmallImage.isExitsImage(part.pi[m].id))
				{
					part = Char.getMyChar().getDefaultHead(Char.getMyChar().cgender);
					break;
				}
			}
		}

		int[] classCoat = currentCharViewInfo.getClassCoat();
		int f = ((currentCharViewInfo.cp1 % 15 >= 5) ? 1 : 0);
		// Vertically center character directly inside the 5-row showcase area of the left Trang bị box
		int showcaseH = 4 * stepY + num;
		int showcaseCenterY = itemStartY + showcaseH / 2;
		int charFootY = showcaseCenterY + 18;

		if (currentCharViewInfo.ID_WEA_PONE > -1)
		{
			currentCharViewInfo.paintWeaponUIBot(g, gW2Local, charFootY, f);
		}
		if (currentCharViewInfo.ID_PP > -1)
		{
			currentCharViewInfo.paintPPUIBot(g, gW2Local, charFootY, f);
		}
		if (classCoat != null && currentCharViewInfo.ID_PP == -1)
		{
			if (Char.getMyChar().tickCoat == 0)
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 2, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
			else if (Char.getMyChar().tickCoat == 1)
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 9, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
			else if (Char.getMyChar().tickCoat == 2)
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 12, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
			else
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 9, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
		}
		currentCharViewInfo.paintClanEffect(g, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx + 18, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy + 5);
		if (currentCharViewInfo.ID_WEA_PONE == -1)
		{
			SmallImage.drawSmallImage(g, part4.pi[Char.CharInfo[f][3][0]].id, gW2Local + Char.CharInfo[f][3][1] + part4.pi[Char.CharInfo[f][3][0]].dx, charFootY - Char.CharInfo[f][3][2] + part4.pi[Char.CharInfo[f][3][0]].dy, 0, 0);
		}
		if (currentCharViewInfo.ID_LEG > -1)
		{
			currentCharViewInfo.paintLegUI(g, gW2Local, charFootY, f);
		}
		else
		{
			SmallImage.drawSmallImage(g, part2.pi[Char.CharInfo[f][1][0]].id, gW2Local + Char.CharInfo[f][1][1] + part2.pi[Char.CharInfo[f][1][0]].dx, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy, 0, 0);
		}
		if (currentCharViewInfo.ID_Body > -1)
		{
			currentCharViewInfo.paintBodyUI(g, gW2Local, charFootY, f);
		}
		else
		{
			SmallImage.drawSmallImage(g, part3.pi[Char.CharInfo[f][2][0]].id, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx, charFootY - Char.CharInfo[f][2][2] + part3.pi[Char.CharInfo[f][2][0]].dy, 0, 0);
		}
		if (currentCharViewInfo.ID_HAIR > -1)
		{
			currentCharViewInfo.paintHeadUI(g, gW2Local, charFootY, f);
		}
		else
		{
			SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[f][0][0]].id, gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy, 0, 0);
		}
		currentCharViewInfo.paintClanEffect(g, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx + 5, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy + 5);
		currentCharViewInfo.paintClanEffect2(g, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx + 22, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy + 5);
		if (currentCharViewInfo.ID_PP > -1)
		{
			currentCharViewInfo.paintPPUITop(g, gW2Local, charFootY, f);
		}
		if (currentCharViewInfo.ID_WEA_PONE > -1)
		{
			currentCharViewInfo.paintWeaponUITop(g, gW2Local, charFootY, f);
		}

		Item[] array2 = new Item[4];
		Item itemFocus2 = null;
		if (indexSelect >= 0 && indexSelect + indextabTrangbi < currentCharViewInfo.arrItemBody.Length)
		{
			itemFocus2 = currentCharViewInfo.arrItemBody[indexSelect + indextabTrangbi];
		}
		if (itemFocus2 != null && itemFocus2.options != null)
		{
			for (int n = 0; n < itemFocus2.options.size(); n++)
			{
				ItemOption itemOption = (ItemOption)itemFocus2.options.elementAt(n);
				if (itemOption.optionTemplate.id >= 109 && itemOption.optionTemplate.id <= 112)
				{
					int num5 = itemOption.optionTemplate.id - 109;
					array2[num5] = new Item();
					array2[num5].template = ItemTemplates.get((short)(652 + num5));
					array2[num5].upgrade = itemOption.param;
				}
			}
		}

		if (isPortrait)
		{
			int gemSz = 20;
			int gemGap = 8;
			int totalGemW = 4 * gemSz + 3 * gemGap;
			int gemStartX = popupX + (popupW - totalGemW) / 2;
			for (int i = 0; i < 4; i++)
			{
				int bx = gemStartX + i * (gemSz + gemGap);
				Paint.PaintObsidianSlot(g, bx, gemY, gemSz, gemSz, false, false, 4);
				if (array2[i] != null && array2[i].template != null)
				{
					SmallImage.drawSmallImage(g, array2[i].template.iconID, bx + gemSz / 2, gemY + gemSz / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
			}
			if (cmdTrangbi2 != null)
			{
				int btnW = GameCanvas.getCmdButtonW();
				int btnH = GameCanvas.getCmdButtonH();
				cmdTrangbi2.setpos(GameCanvas.getVisibleWidth() / 2 - btnW / 2, GameCanvas.getCmdBarY());
				cmdTrangbi2.w = btnW;
				cmdTrangbi2.h = btnH;
				if (center == null)
				{
					cmdTrangbi2.paint(g);
				}
			}
		}
		else
		{
			int bgInforX = rightColX + 6;
			int bgInforY = popupY + 36;
			int bgInforW = popupX + popupW - bgInforX - 7;
			int bgInforH = 4 * stepY + num - 1;

			Paint.paintSubFrame(g, bgInforX - 1, bgInforY - 1, bgInforW + 2, bgInforH + 2, 6);
			paintMultiLine(g, mFont.tahoma_7_white, mResources.CHOOSE_ITEM, bgInforX + bgInforW / 2, bgInforY + bgInforH / 2 - 12, 2);

			int rectW = popupW - (rightColX - popupX) - 7;
			int totalBoxW = 4 * indexSize + 15;
			int startX = rightColX + 3 + (rectW - totalBoxW) / 2;
			for (int i = 0; i < 4; i++)
			{
				int bx = startX + i * (indexSize + 5);
				int by = itemStartY + 5 * stepY;
				Paint.PaintObsidianSlot(g, bx, by, indexSize, indexSize, false, false, 4);
				if (array2[i] != null)
				{
					paintItem(g, array2[i], bx, by, 0, 1);
					g.setColor(Paint.OBSIDIAN_SLOT_BORDER);
					g.drawRoundRectThickness(bx, by, indexSize, indexSize, 8, 8, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
				}
			}
			if (cmdTrangbi2 != null && GameCanvas.isTouch)
			{
				cmdTrangbi2.setpos(GameCanvas.getVisibleWidth() / 2 - mScreen.cmdW / 2, GameCanvas.getCmdBarY());
				cmdTrangbi2.paint(g);
			}
		}
	}


	public void paintThongtin(mGraphics g)
	{
		if (indexMenu != 3)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		if (currentCharViewInfo == null)
		{
			return;
		}

		int panelY = popupY + 33;
		int panelH = popupH - 40;
		bool isViewingMyChar = Char.getMyChar() != null && currentCharViewInfo != null
			&& (currentCharViewInfo == Char.getMyChar() || currentCharViewInfo.charID == Char.getMyChar().charID);

		if (GameCanvas.isPortraitUI())
		{
			int singleW = popupW - 8;
			Paint.PaintObsidianSubBox(g, popupX + 4, panelY, singleW, panelH, 6);
			int tx = popupX + 10;
			int ty = panelY + 3;
			int totalRows = isViewingMyChar ? 42 : 40;
			indexRowMax = totalRows;
			scrMain.setStyle(totalRows, 12, popupX + 4, panelY + 2, singleW, panelH - 4, true, 1);
			scrMain.setClip(g);
			{
				int y = ty;
				mFont.tahoma_7b_white.drawString(g, mResources.inforMe[0] + currentCharViewInfo.cName, tx, y, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[1] + currentCharViewInfo.cPk, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[2] + currentCharViewInfo.clevel, tx, y += 12, 0);
				mFont.tahoma_7_blue1.drawString(g, mResources.inforMe[3] + currentCharViewInfo.nClass.name, tx, y += 12, 0);
				mFont.tahoma_7_blue1.drawString(g, mResources.inforMe[4] + mResources.SYS[currentCharViewInfo.getSys()], tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[5] + currentCharViewInfo.cHP + "/" + currentCharViewInfo.cMaxHP, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[6] + currentCharViewInfo.cMP + "/" + currentCharViewInfo.cMaxMP, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[7] + currentCharViewInfo.getSpeed(), tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[8] + (currentCharViewInfo.cdame - currentCharViewInfo.cdame / 10) + "-" + currentCharViewInfo.cdame, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[9] + currentCharViewInfo.cResFire, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[10] + currentCharViewInfo.cResIce, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[11] + currentCharViewInfo.cResWind, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[12] + currentCharViewInfo.cdameDown, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[13] + currentCharViewInfo.cExactly, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[14] + currentCharViewInfo.cMiss, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[15] + currentCharViewInfo.cFatal, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[16] + currentCharViewInfo.cReactDame, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[17] + currentCharViewInfo.sysUp, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMe[18] + currentCharViewInfo.sysDown, tx, y += 12, 0);
				mFont.tahoma_7b_yellow.drawString(g, "-- Thành tích & Điểm --", tx, y += 14, 0);
				mFont.tahoma_7b_white.drawString(g, mResources.inforMePoint[15] + ((!currentCharViewInfo.cClanName.Equals(string.Empty)) ? currentCharViewInfo.cClanName : mResources.NO_CLAN), tx, y += 12, 0);
				if (isViewingMyChar)
				{
					mFont.tahoma_7b_yellow.drawString(g, "Coin: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coin), tx, y += 12, 0);
					mFont.tahoma_7b_green.drawString(g, "CoinGKK: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coinGKK), tx, y += 12, 0);
				}
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[0] + currentCharViewInfo.pointUydanh, tx, y += 12, 0);
				mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[11] + currentCharViewInfo.countFinishDay + "/20", tx, y += 12, 0);
				mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[12] + currentCharViewInfo.countLoopBoos + mResources.NUMBER, tx, y += 12, 0);
				mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[16] + currentCharViewInfo.countPB + mResources.NUMBER, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[13] + currentCharViewInfo.limitTiemnangso, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[14] + currentCharViewInfo.limitKynangso, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[18] + currentCharViewInfo.limitPhongLoi + mResources.NUMBER, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[19] + currentCharViewInfo.limitBangHoa + mResources.NUMBER, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[17] + currentCharViewInfo.pointTinhTu, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[1] + currentCharViewInfo.pointVukhi, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[2] + currentCharViewInfo.pointLien, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[3] + currentCharViewInfo.pointNhan, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[4] + currentCharViewInfo.pointNgocboi, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[5] + currentCharViewInfo.pointPhu, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[6] + currentCharViewInfo.pointNon, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[7] + currentCharViewInfo.pointAo, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[8] + currentCharViewInfo.pointGangtay, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[9] + currentCharViewInfo.pointQuan, tx, y += 12, 0);
				mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[10] + currentCharViewInfo.pointGiay, tx, y += 12, 0);
			}
			resetTranslate(g);
			return;
		}

		// === Dual panel layout (X6 Obsidian sub-boxes) ===
		int rightColX = popupX + popupW / 2;

		int leftW = rightColX - (popupX + 4);
		int rightX = rightColX + 2;
		int rightW = popupX + popupW - 4 - rightX;

		Paint.PaintObsidianSubBox(g, popupX + 4, panelY, leftW - 1, panelH, 6);
		Paint.PaintObsidianSubBox(g, rightX, panelY, rightW, panelH, 6);

		// === Left panel: Character stats (scrMain) ===
		int leftTextX = popupX + 9;
		int leftTextY = panelY + 3;
		scrMain.setStyle(19, 12, popupX + 2, panelY + 2, leftW, panelH - 4, true, 1);
		scrMain.setClip(g);
		{
			int y = leftTextY;
			mFont.tahoma_7b_white.drawString(g, mResources.inforMe[0] + currentCharViewInfo.cName, leftTextX, y, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[1] + currentCharViewInfo.cPk, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[2] + currentCharViewInfo.clevel, leftTextX, y += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMe[3] + currentCharViewInfo.nClass.name, leftTextX, y += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMe[4] + mResources.SYS[currentCharViewInfo.getSys()], leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[5] + currentCharViewInfo.cHP + "/" + currentCharViewInfo.cMaxHP, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[6] + currentCharViewInfo.cMP + "/" + currentCharViewInfo.cMaxMP, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[7] + currentCharViewInfo.getSpeed(), leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[8] + (currentCharViewInfo.cdame - currentCharViewInfo.cdame / 10) + "-" + currentCharViewInfo.cdame, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[9] + currentCharViewInfo.cResFire, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[10] + currentCharViewInfo.cResIce, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[11] + currentCharViewInfo.cResWind, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[12] + currentCharViewInfo.cdameDown, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[13] + currentCharViewInfo.cExactly, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[14] + currentCharViewInfo.cMiss, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[15] + currentCharViewInfo.cFatal, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[16] + currentCharViewInfo.cReactDame, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[17] + currentCharViewInfo.sysUp, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[18] + currentCharViewInfo.sysDown, leftTextX, y += 12, 0);
		}

		resetTranslate(g);

		// === Right panel: Points/achievements (scrInfo) ===
		int rightTextX = rightX + 7;
		int rightTextY = panelY + 3;
		scrInfo.setStyle(isViewingMyChar ? 22 : 20, 12, rightX, panelY + 2, rightW, panelH - 4, true, 1);
		scrInfo.setClip(g);
		{
			int y2 = rightTextY;
			mFont.tahoma_7b_white.drawString(g, mResources.inforMePoint[15] + ((!currentCharViewInfo.cClanName.Equals(string.Empty)) ? currentCharViewInfo.cClanName : mResources.NO_CLAN), rightTextX, y2, 0);
			if (isViewingMyChar)
			{
				mFont.tahoma_7b_yellow.drawString(g, "Coin: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coin), rightTextX, y2 += 12, 0);
				mFont.tahoma_7b_green.drawString(g, "CoinGKK: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coinGKK), rightTextX, y2 += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[0] + currentCharViewInfo.pointUydanh, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[11] + currentCharViewInfo.countFinishDay + "/20", rightTextX, y2 += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[12] + currentCharViewInfo.countLoopBoos + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[16] + currentCharViewInfo.countPB + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[13] + currentCharViewInfo.limitTiemnangso, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[14] + currentCharViewInfo.limitKynangso, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[18] + currentCharViewInfo.limitPhongLoi + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[19] + currentCharViewInfo.limitBangHoa + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[17] + currentCharViewInfo.pointTinhTu, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[1] + currentCharViewInfo.pointVukhi, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[2] + currentCharViewInfo.pointLien, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[3] + currentCharViewInfo.pointNhan, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[4] + currentCharViewInfo.pointNgocboi, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[5] + currentCharViewInfo.pointPhu, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[6] + currentCharViewInfo.pointNon, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[7] + currentCharViewInfo.pointAo, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[8] + currentCharViewInfo.pointGangtay, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[9] + currentCharViewInfo.pointQuan, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[10] + currentCharViewInfo.pointGiay, rightTextX, y2 += 12, 0);
		}
		resetTranslate(g);
	}

	public void paintThuCuoi(mGraphics g)
	{
		if (indexMenu != 5)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		g.setColor(Paint.COLORBACKGROUND);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		resetTranslate(g);
		ensureMountSlotCoords();
		bool portraitMount = GameCanvas.isPortraitUI();
		int boxX = portraitMount ? (popupX + (popupW - 168) / 2) : (popupX + 3);
		int boxY = portraitMount ? (popupY + 30) : (popupY + 32);
		int boxH = portraitMount ? (popupH - 34) : (popupH - 37);
		int centerTextX = portraitMount ? (boxX + 84) : (popupX + 90);
		Paint.paintSubFrame(g, boxX, boxY, 168, boxH, 6);
		if (currentCharViewInfo.arrItemMounts[4] != null)
		{
			mFont.tahoma_7b_white.drawString(g, currentCharViewInfo.arrItemMounts[4].template.name, centerTextX, ystart + 2, 2);
			int num = currentCharViewInfo.arrItemMounts[4].sys + 1;
			for (int i = 0; i < num; i++)
			{
				SmallImage.drawSmallImage(g, 628, centerTextX + i * 12 - num * 6, ystart + 20, 0, mGraphics.HCENTER | mGraphics.VCENTER);
			}
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, mResources.MON_NAME, centerTextX, ystart + 2, 2);
		}
		for (int j = 0; j < currentCharViewInfo.arrItemMounts.Length - 1; j++)
		{
			bool mountSlotFocus = (indexSelect == j && indexTitle == 1 && indexSelect < 4);
			Item mountAcc = currentCharViewInfo.arrItemMounts[j];
			Paint.PaintObsidianSlot(g, xMounts[j], yMounts[j], indexSize, indexSize, false, mountAcc != null && !mountAcc.isLock, 4);
			if (mountAcc != null)
			{
				paintItem(g, mountAcc, xMounts[j], yMounts[j], 0, 1);
				if (mountSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, xMounts[j], yMounts[j], indexSize, indexSize, !mountAcc.isLock, 4);
				}
				if (mountAcc.isLock)
				{
					Paint.PaintObsidianLockBadge(g, xMounts[j], yMounts[j]);
				}
			}
			else
			{
				switch (j)
				{
				case 0:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[22][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[22][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[19][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[19][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				case 1:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[20][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[20][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[16][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[16][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				case 2:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[21][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[21][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[17][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[17][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				case 3:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[23][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[23][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[18][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[18][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				}
				if (mountSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
			}
		}
		int num2 = xMounts[0] + indexSize + 7;
		int num3 = yMounts[0] - 5;
		Paint.PaintObsidianSlot(g, num2, num3, 84, 75, indexSelect == 4, false, 6);
		int num4 = 0;
		int num5 = 0;
		int w = 0;
		int w2 = 0;
		int num6 = 0;
		bool drewMount = false;
		if (currentCharViewInfo.ID_HORSE > -1)
		{
			drewMount = currentCharViewInfo.paintHorseUIBox(g, num2, num3, 84, 75);
		}
		if (currentCharViewInfo.arrItemMounts[4] != null)
		{
			if (!drewMount && currentCharViewInfo.arrItemMounts[4].template != null)
			{
				int midX = num2 + 42;
				int midY = num3 + 38;
				if (currentCharViewInfo.isHaveNewMount())
				{
					int[][] array = (int[][])CharPartInfo.newMount.get(currentCharViewInfo.arrItemMounts[4].template.id + string.Empty);
					if (array != null && array.Length > 0 && array[0] != null && array[0].Length > 1)
					{
						int imgId = (GameCanvas.gameTick % 20 > 15) ? array[0][0] : array[0][1];
						SmallImage.drawSmallImage(g, imgId, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
				}
				else if (currentCharViewInfo.isHaveMoto())
				{
					if (currentCharViewInfo.arrItemMounts[4].template.id == 485)
					{
						SmallImage.drawSmallImage(g, (currentCharViewInfo.arrItemMounts[4].sys < 2) ? 1800 : 2063, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
					else if (currentCharViewInfo.arrItemMounts[4].template.id == 524)
					{
						SmallImage.drawSmallImage(g, (currentCharViewInfo.arrItemMounts[4].sys < 2) ? 2067 : 2071, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
				}
				else if (currentCharViewInfo.isHaveWolf())
				{
					if (currentCharViewInfo.arrItemMounts[4].template.id == 443)
					{
						int imgId = (currentCharViewInfo.arrItemMounts[4].sys < 2)
							? ((GameCanvas.gameTick % 20 > 15) ? 1801 : 1802)
							: ((GameCanvas.gameTick % 20 > 15) ? 2080 : 2081);
						SmallImage.drawSmallImage(g, imgId, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
					else if (currentCharViewInfo.arrItemMounts[4].template.id == 523)
					{
						SmallImage.drawSmallImage(g, (GameCanvas.gameTick % 20 > 15) ? 2062 : 2061, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
				}
				if (!drewMount && currentCharViewInfo.arrItemMounts[4].template.iconID > 0)
				{
					SmallImage.drawSmallImage(g, currentCharViewInfo.arrItemMounts[4].template.iconID, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
					drewMount = true;
				}
			}
			if (currentCharViewInfo.arrItemMounts[4].options != null)
			{
				for (int k = 0; k < currentCharViewInfo.arrItemMounts[4].options.size(); k++)
				{
					ItemOption itemOption = (ItemOption)currentCharViewInfo.arrItemMounts[4].options.elementAt(k);
					if (itemOption.optionTemplate.id == 65)
					{
						num4 = itemOption.param;
					}
					else if (itemOption.optionTemplate.id == 66)
					{
						num5 = itemOption.param;
					}
				}
			}
			w = num4 * 85 / 1000;
			w2 = num5 * 85 / 1000;
			num6 = currentCharViewInfo.arrItemMounts[4].upgrade + 1;
		}
		int num7 = xstart + 5;
		int num8 = ystart + 112;
		mFont.tahoma_7b_white.drawString(g, mResources.Level + ": ", num7, num8, 0);
		mFont.tahoma_7b_white.drawString(g, num6 + string.Empty, num7 + 70, num8, 0);
		if (currentCharViewInfo.isHaveMoto())
		{
			mFont.tahoma_7b_white.drawString(g, mResources.MACHINE + ": ", num7, num8 += 15, 0);
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, mResources.EXP + ": ", num7, num8 += 15, 0);
		}
		Paint.PaintObsidianProgressBar(g, num7 + 70, num8 - 1, 85, 14, w, 0x1E9E89, num4 + "/1000");
		if (currentCharViewInfo.isHaveMoto())
		{
			mFont.tahoma_7b_white.drawString(g, mResources.POWER + ": ", num7, num8 += 17, 0);
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, mResources.VITALITY + ": ", num7, num8 += 17, 0);
		}
		Paint.PaintObsidianProgressBar(g, num7 + 70, num8 - 1, 85, 14, w2, 0xB8323A, num5 + "/1000");
	}
}
