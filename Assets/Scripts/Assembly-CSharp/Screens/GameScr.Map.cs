using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public override void switchToMe()
	{
		LoadAutoSettings();
		SyncOnlineLootFilterToServer();
		TileMap.loadMusicBackground();
        Session_ME.isRelogin = false;
        Session_ME.huyLock();
		base.switchToMe();
		Handle.SwitchToMe();
	}

	protected void doShowMap()
	{
		if (TileMap.typeMap != TileMap.MAP_DAUTRUONG)
		{
			MapScr.gI().switchToMe();
		}
	}

	public void openUIZone(Message message)
	{
		InfoDlg.hide();
		try
		{
			sbyte b = message.reader().readByte();
			if (b > 0)
			{
				zones = new int[b];
				pts = new int[zones.Length];
				for (int i = 0; i < zones.Length; i++)
				{
					zones[i] = message.reader().readByte();
					pts[i] = message.reader().readByte();
				}
				if (!Clock.isAutoZoneRequest)
				{
					isPaintZone = true;
					indexSelect = TileMap.zoneID;
					setPopupSize(FRAME_M_W, FRAME_M_H);
					left = new Command(mResources.SELECT, 11067);
					center = new Command(string.Empty, 11067);
					right = cmdCloseAll;
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void openUITrade()
	{
		try
		{
			resetButton();
			tradeItemName = string.Empty;
			typeTrade = (typeTradeOrder = 0);
			coinTrade = (coinTradeOrder = 0L);
			isPaintTrade = true;
			arrItemTradeMe = new Item[12];
			arrItemTradeOrder = new Item[12];
			indexMenu = 0;
			setPopupSize(FRAME_L_W, FRAME_L_H);
			right = cmdCloseAll;
		}
		catch (Exception ex)
		{
			Out.println(ex.ToString() + " loi tai ham openUITrade");
		}
	}

	public static void loadCamera(bool fullScreen)
	{
		gW = GameCanvas.w;
		if (!GameCanvas.isTouch || (GameCanvas.isTouch && !GameCanvas.isTouchControl))
		{
			cmdBarH = 36;
			if (GameCanvas.isTouch)
			{
				cmdBarH += 3;
			}
		}
		else
		{
			cmdBarH = 8;
		}
		gH = GameCanvas.h - cmdBarH - 20;
		if (fullScreen)
		{
			gH = GameCanvas.h;
		}
		if (GameCanvas.isTouch && GameCanvas.isTouchControl && !FeaturePanel.isShow)
		{
			gH = GameCanvas.h;
		}
		if (GameCanvas.h == 160)
		{
			gH = 150;
		}
		cmdBarW = gW;
		if (GameCanvas.w > 176)
		{
			cmdBarW -= 50;
		}
		cmdBarX = 0;
		cmdBarY = GameCanvas.h - Paint.hTab - cmdBarH;
		girlHPBarY = 0;
		csPadMaxH = GameCanvas.h / 6;
		if (csPadMaxH < 48)
		{
			csPadMaxH = 48;
		}
		gW2 = gW >> 1;
		gH2 = gH >> 1;
		gW3 = gW / 3;
		gH3 = gH / 3;
		gW23 = 2 * gW / 3;
		gH23 = 2 * gH / 3;
		gW34 = 3 * gW / 4;
		gH34 = 3 * gH / 4;
		gW6 = gW / 6;
		gH6 = gH / 6;
		gssw = gW / TileMap.size + 2;
		gssh = gH / TileMap.size + 2;
		if (gW % 24 != 0)
		{
			gssw++;
		}
		cmxLim = (TileMap.tmw - 1) * TileMap.size - gW;
		cmyLim = (TileMap.tmh - 1) * TileMap.size - gH;
		if (GameCanvas.isTouch && GameCanvas.isTouchControl)
		{
			cmyLim += 60;
		}
		cmx = (cmtoX = Char.getMyChar().cx - gW2);
		cmy = (cmtoY = Char.getMyChar().cy - gH23);
		if (cmx < 24)
		{
			cmx = 24;
		}
		if (cmx > cmxLim)
		{
			cmx = cmxLim;
		}
		if (cmy < 0)
		{
			cmy = 0;
		}
		if (cmy > cmyLim)
		{
			cmy = cmyLim;
		}
		gssx = cmx / TileMap.size - 1;
		if (gssx < 0)
		{
			gssx = 0;
		}
		gssy = cmy / TileMap.size;
		gssxe = gssx + gssw;
		gssye = gssy + gssh;
		if (gssy < 0)
		{
			gssy = 0;
		}
		if (gssye > TileMap.tmh - 1)
		{
			gssye = TileMap.tmh - 1;
		}
		TileMap.countx = (gssxe - gssx) * 4;
		if (TileMap.countx > TileMap.tmw)
		{
			TileMap.countx = TileMap.tmw;
		}
		TileMap.county = (gssye - gssy) * 4;
		if (TileMap.county > TileMap.tmh)
		{
			TileMap.county = TileMap.tmh;
		}
		TileMap.gssx = (Char.getMyChar().cx - 2 * gW) / TileMap.size;
		if (TileMap.gssx < 0)
		{
			TileMap.gssx = 0;
		}
		TileMap.gssxe = TileMap.gssx + TileMap.countx;
		if (TileMap.gssxe > TileMap.tmw)
		{
			TileMap.gssxe = TileMap.tmw;
		}
		TileMap.gssy = (Char.getMyChar().cy - 2 * gH) / TileMap.size;
		if (TileMap.gssy < 0)
		{
			TileMap.gssy = 0;
		}
		TileMap.gssye = TileMap.gssy + TileMap.county;
		if (TileMap.gssye > TileMap.tmh)
		{
			TileMap.gssye = TileMap.tmh;
		}
		ChatTextField.gI().parentScreen = instance;
		ChatTextField.gI().tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
		if (GameCanvas.isPortraitUI())
		{
			int bx, by, bw, bh, mx, my, mw, mh;
			getPortraitHudBarRect(out bx, out by, out bw, out bh, out mx, out my, out mw, out mh);
			TileMap.setPosMiniMap(mx, my, mw, mh);
		}
		else if (!GameCanvas.isTouch || (GameCanvas.isTouch && !GameCanvas.isTouchControl))
		{
			TileMap.setPosMiniMap(GameCanvas.w - 51, cmdBarY - 4, 50, 40);
		}
		else
		{
			TileMap.setPosMiniMap(GameCanvas.w - 60, 0, 60, 42);
		}
		int baseBottomY = GameCanvas.getBottomSafeBaselineY();
		int lift = (gH - 36) - (baseBottomY - 32);
		if (lift < 0) lift = 0;
		yTouchBar = gH - 88 - lift;
		int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
		getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
		xC = topCxChat - 17;
		yC = topCy - 17;
		xL = System.Math.Max(12, GameCanvas.getSafeLeftPad());
		yL = gH - 42 - lift;
		xR = xL + 68;
		yR = gH - 42 - lift;
		xU = xL + 34;
		yU = gH - 78 - lift;
		xD = xL + 34;
		yD = gH - 42 - lift;
		xF = gW - 60;
		yF = gH - 58 - lift;
		xHP = gW - 148;
		yHP = gH - 72 - lift;
		xMP = gW - 140;
		yMP = baseBottomY - 32;
		xTG = gW - 38;
		yTG = gH - 133 - lift;

		xS = new int[onScreenSkill.Length];
		yS = new int[onScreenSkill.Length];
		if (GameCanvas.isTouch)
		{
			if (GameCanvas.isTouchControlSmallScreen)
			{
				xSkill = 2;
				ySkill = 55;
				padSkill = 5;
				for (int i = 0; i < xS.Length; i++)
				{
					xS[i] = i * (34 + padSkill);
					yS[i] = ySkill;
				}
				return;
			}
			xSkill = 0;
			for (int j = 0; j < xS.Length; j++)
			{
				if (j == 0)
				{
					xS[j] = 0;
					yS[j] = 0;
				}
				else if (j == 1)
				{
					xS[j] = gW - 102;
					yS[j] = gH - 36 - lift;
				}
				else if (j == 2)
				{
					xS[j] = gW - 110;
					yS[j] = gH - 72 - lift;
				}
				else if (j == 3)
				{
					xS[j] = gW - 75;
					yS[j] = gH - 96 - lift;
				}
				else if (j == 4)
				{
					xS[j] = gW - 38;
					yS[j] = gH - 96 - lift;
				}
			}
		}
		else
		{
			xSkill = 0;
			for (int k = 0; k < yS.Length; k++)
			{
				xS[k] = 2;
				yS[k] = 2 + 34 * k;
			}
		}
	}
    
	private static void updateCamera()
	{
		// ===== Căn giữa nhân vật theo chiều NGANG (smooth lerp) =====
		Char myChar = Char.getMyChar();
		
		int targetX = myChar.cx - gW / 2;
		if (targetX < 24)     targetX = 24;
		if (targetX > cmxLim) targetX = cmxLim;
		
		cmtoX = targetX;
		// =============================================================

		if (shaking != 0 && !GameCanvas.lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
		{
			cmx += NinjaUtil.random(-7, 7);
			count++;
			if (count > 20)
			{
				shaking = 0;
				count = 0;
			}
		}
		else
		{
			// ===== Smooth horizontal camera (lerp mượt hơn) =====
			int diffX = cmtoX - cmx;
			if (diffX != 0)
			{
				// Lerp nhanh hơn khi xa, chậm lại khi gần (easing)
				int stepX = diffX / 4;
				if (stepX == 0) stepX = (diffX > 0) ? 1 : -1; // bước tối thiểu 1px
				cmx += stepX;

				// Clamp sau khi move
				if (cmx < 24)     cmx = 24;
				if (cmx > cmxLim) cmx = cmxLim;
			}

			// ===== Logic dọc giữ nguyên như cũ =====
			if (cmy != cmtoY)
			{
				cmvy = cmtoY - cmy << 2;
				cmdy += cmvy;
				int num2 = cmdy >> 4;
				cmy += num2;
				cmdy -= num2 << 4;

				if (cmy < 0)       cmy = 0;
				if (cmy > cmyLim)  cmy = cmyLim;
			}
		}

		gssx = cmx / TileMap.size - 1;
		if (gssx < 0)
		{
			gssx = 0;
		}
		gssy = cmy / TileMap.size;
		gssxe = gssx + gssw;
		gssye = gssy + gssh;
		if (gssy < 0)
		{
			gssy = 0;
		}
		if (gssye > TileMap.tmh - 1)
		{
			gssye = TileMap.tmh - 1;
		}

		TileMap.gssx = (myChar.cx - 2 * gW) / TileMap.size;
		if (TileMap.gssx < 0)
		{
			TileMap.gssx = 0;
		}
		TileMap.gssxe = TileMap.gssx + TileMap.countx;
		if (TileMap.gssxe > TileMap.tmw)
		{
			TileMap.gssxe = TileMap.tmw;
			TileMap.gssx = TileMap.gssxe - TileMap.countx;
		}

		TileMap.gssy = (myChar.cy - 2 * gH) / TileMap.size;
		if (TileMap.gssy < 0)
		{
			TileMap.gssy = 0;
		}
		TileMap.gssye = TileMap.gssy + TileMap.county;
		if (TileMap.gssye > TileMap.tmh)
		{
			TileMap.gssye = TileMap.tmh;
			TileMap.gssy = TileMap.gssye - TileMap.county;
		}

		scrMain.updatecm();
		scrInfo.updatecm();
	}

	private MyVector getUniqueNpcsInMap()
	{
		MyVector list = new MyVector();
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			if (npc == null || npc.template == null || string.IsNullOrEmpty(npc.template.name) || npc.statusMe == 15)
			{
				continue;
			}
			bool exists = false;
			for (int k = 0; k < list.size(); k++)
			{
				Npc prev = (Npc)list.elementAt(k);
				if (prev.template.npcTemplateId == npc.template.npcTemplateId && prev.template.name.Equals(npc.template.name))
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				list.addElement(npc);
			}
		}
		return list;
	}

	private void paintNpcListModal(mGraphics g)
	{
		if (!isPaintNpcList)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, "DANH SÁCH NPC", false);

		int listX = popupX + 8;
		int listY = popupY + 34;
		int listW = popupW - 16;
		int listH = popupH - 44;

		Paint.PaintObsidianSubBox(g, listX, listY, listW, listH, 6);

		MyVector npcs = getUniqueNpcsInMap();
		if (npcs.size() == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Không có NPC trong khu", popupX + popupW / 2, listY, listH, mFont.CENTER);
			return;
		}

		const int ITEM_PITCH = 26;
		scrMain.setStyle(npcs.size(), ITEM_PITCH, listX + 2, listY + 3, listW - 4, listH - 6, true, 1);
		scrMain.setClip(g, listX + 2, listY + 3, listW - 4, listH - 6);
		for (int i = 0; i < npcs.size(); i++)
		{
			Npc npc = (Npc)npcs.elementAt(i);
			int btnX = listX + 6;
			int btnY = listY + 4 + i * ITEM_PITCH;
			int btnW = listW - 12;
			int btnH = 22;
			bool focused = (indexRow == i);
			Paint.PaintObsidianButton(g, btnX, btnY, btnW, btnH, focused, 5);
			mFont f = focused ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
			f.drawStringVCenter(g, npc.template.name, btnX + btnW / 2, btnY, btnH, mFont.CENTER);
		}
		resetTranslate(g);
	}

	private void selectAndFlyToNpc(Npc npc)
	{
		if (npc == null || npc.template == null)
		{
			return;
		}
		_lastNpcTapRow = -1;
		_lastNpcTapMs = 0L;
		resetButton();
		Char me = Char.getMyChar();
		if (me != null)
		{
			me.mobFocus = null;
			me.charFocus = null;
			me.itemFocus = null;
			me.npcFocus = npc;
			if (Math.abs(npc.cx - me.cx) > 22 || Math.abs(npc.cy - me.cy) > 22)
			{
				Char.Move(npc.cx, npc.cy);
			}
		}
		Service.gI().openMenu(npc.template.npcTemplateId);
		Sound.play(Sound.MBClick, 0.5f);
	}

	private void updateNpcListModal()
	{
		if (!isPaintNpcList || GameCanvas.currentDialog != null)
		{
			return;
		}
		MyVector npcs = getUniqueNpcsInMap();
		int count = npcs.size();
		if (count == 0)
		{
			left = null;
			return;
		}
		if (left == null)
		{
			left = new Command("Di chuyển", 15163);
		}
		if (indexRow < 0 || indexRow >= count)
		{
			indexRow = 0;
		}
		const int ITEM_PITCH = 26;
		int listX = popupX + 8;
		int listY = popupY + 34;
		int listW = popupW - 16;
		int listH = popupH - 44;
		scrMain.setStyle(count, ITEM_PITCH, listX + 2, listY + 3, listW - 4, listH - 6, true, 1);

		if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
		{
			indexRow = (indexRow <= 0) ? (count - 1) : (indexRow - 1);
			scrMain.moveTo(indexRow * ITEM_PITCH);
			GameCanvas.clearKeyPressed();
			return;
		}
		if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexRow = (indexRow + 1 >= count) ? 0 : (indexRow + 1);
			scrMain.moveTo(indexRow * ITEM_PITCH);
			GameCanvas.clearKeyPressed();
			return;
		}
		if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[Key.NUM5])
		{
			GameCanvas.clearKeyPressed();
			if (indexRow >= 0 && indexRow < count)
			{
				selectAndFlyToNpc((Npc)npcs.elementAt(indexRow));
			}
			return;
		}
		if (GameCanvas.isTouch)
		{
			ScrollResult sr = scrMain.updateKey();
			if (sr.isFinish && !scrMain.isDownWhenRunning && sr.selected >= 0 && sr.selected < count)
			{
				int clicked = sr.selected;
				long now = mSystem.currentTimeMillis();
				GameCanvas.isPointerDown = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				if (clicked == _lastNpcTapRow && now - _lastNpcTapMs <= 450L)
				{
					selectAndFlyToNpc((Npc)npcs.elementAt(clicked));
				}
				else
				{
					indexRow = clicked;
					_lastNpcTapRow = clicked;
					_lastNpcTapMs = now;
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
	}
}
