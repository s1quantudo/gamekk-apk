using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void updatePointerHudCharList(ref bool flag)
	{
		if (!GameCanvas.isTouch || !nhanvat || isPaintPopup() || (GameCanvas.menu != null && GameCanvas.menu.showMenu)
			|| (GameCanvas.isPortraitUI() && isMenuCustomOpen)
			|| FeaturePanel.isShow || GameCanvas.currentDialog != null || global::TouchKeyLayout.IsEditing)
		{
			return;
		}
		MyVector filtered = getFilteredCharsInMap();
		if (filtered.size() <= 0) return;

		int cardX, cardY, cardW, cardH, listX, listY, listW, listH, rowPitch;
		if (!getHudCharListLayout(filtered, out cardX, out cardY, out cardW, out cardH,
			out listX, out listY, out listW, out listH, out rowPitch))
		{
			return;
		}

		if (hudCharScroll == null) hudCharScroll = new Scroll();
		hudCharScroll.setStyle(filtered.size(), rowPitch, cardX, listY, cardW, listH, true, 1);

		bool pointerInside = GameCanvas.isPointerHoldIn(cardX, cardY, cardW, cardH);
		ScrollResult sr = hudCharScroll.updateKey();
		if (pointerInside || sr.isDowning || sr.isFinish)
		{
			flag = true;
			if (sr.isFinish && sr.selected >= 0 && sr.selected < filtered.size())
			{
				Char target = (Char)filtered.elementAt(sr.selected);
				if (target != null)
				{
					Sound.play(Sound.MBClick, 0.5f);
					Char myChar = Char.getMyChar();
					myChar.mobFocus = null;
					myChar.npcFocus = null;
					myChar.itemFocus = null;
					myChar.charFocus = target;
					cLastFocusID = target.charID;
					Char.Move(target.cx, target.cy);
					ChatPopup.addChatPopupMultiLine("[GameKK] Tới " + target.cName, 1000, myChar);
				}
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}
	}

	public void updateScrollChatSummary()
	{
		if (scrollChatSummary == null)
		{
			scrollChatSummary = new Scroll();
		}
		int nItem = ChatManager.gI().recentChats.size();
		int itemSize = mFont.tahoma_7.getHeight();
		int w = getChatSummaryW();
		int x = getChatSummaryX();
		int h = (isExpandChat ? 53 : 29);
		int y = getChatSummaryY(h);
		scrollChatSummary.setStyle(nItem, itemSize, x, y + 2, w - 18, h - 4, true, 1);
		if (!scrollChatSummary.pointerIsDowning)
		{
			scrollChatSummary.cmtoY = scrollChatSummary.cmyLim;
		}
	}

	private void paintChatSummary(mGraphics g)
	{   
		if (!isPaintChatSummary) return;
		if (scrollChatSummary == null)
		{
			updateScrollChatSummary();
		}
		
		int w = getChatSummaryW();
		int h = (isExpandChat ? 53 : 29);
		int x = getChatSummaryX();
		int y = getChatSummaryY(h);

		ScrollResult res = null;
		if (isExpandChat)
		{
			res = scrollChatSummary.updateKey();
			scrollChatSummary.updatecm();
		}

		// Sleek translucent dark glass panel with rounded corners & refined warm border
		g.fillRoundRectAlpha(x, y + 1, w, h, 10, 0x000000, 0.30f);
		g.fillRoundRectAlpha(x, y, w, h, 10, Paint.OBSIDIAN_BG, 0.78f);
		g.setColor(0x8C7955);
		g.drawRoundRect(x, y, w, h, 10, 10);

		// Soft balanced corner expand button (^) / (v)
		int expS = 13;
		int expX = x + w - expS - 3;
		int expY = y + 3;
		bool expHeld = GameCanvas.isPointerDown && GameCanvas.isPoint(expX - 3, expY - 2, expS + 6, expS + 5);
		g.fillRoundRectAlpha(expX, expY, expS, expS, 6, expHeld ? 0x33405A : 0x1B2231, 0.92f);
		g.setColor(0xC9A75E);
		g.drawRoundRect(expX, expY, expS, expS, 6, 6);
		drawSoftChevron(g, expX + expS / 2, expY + expS / 2, !isExpandChat, 0xF7DF9A);

		MyVector recentChats = ChatManager.gI().recentChats;
		if (recentChats.size() > 0)
		{
			g.setClip(x + 3, y + 2, System.Math.Max(10, w - expS - 9), h - 4);
			int itemH = mFont.tahoma_7.getHeight();
			int yStart = y + 2;

			if (isExpandChat)
			{
				g.translate(0, -scrollChatSummary.cmy);
				for (int i = 0; i < recentChats.size(); i++)
				{
					ChatSummaryLine chatSummaryLine = (ChatSummaryLine)recentChats.elementAt(i);
					int yLine = yStart + i * itemH;
					drawChatLine(g, chatSummaryLine, x + 4, yLine);
				}
				g.translate(0, scrollChatSummary.cmy);
			}
			else
			{
				int num = ((recentChats.size() > 2) ? 2 : recentChats.size());
				for (int j = 0; j < num; j++)
				{
					ChatSummaryLine chatSummaryLine2 = (ChatSummaryLine)recentChats.elementAt(recentChats.size() - num + j);
					int yLine2 = yStart + j * itemH;
					drawChatLine(g, chatSummaryLine2, x + 4, yLine2);
				}
			}
			GameCanvas.resetTrans(g);
		}
		bool isMenuBlockingChatClick = GameCanvas.menu != null && GameCanvas.menu.showMenu && GameCanvas.isPoint(GameCanvas.menu.menuX, GameCanvas.menu.menuY, GameCanvas.menu.w, GameCanvas.menu.menuH);
		if (!isMenuBlockingChatClick)
		{
			if (GameCanvas.isPointerClick && GameCanvas.isPoint(expX - 5, expY - 3, expS + 8, expS + 8))
			{
				isExpandChat = !isExpandChat;
				updateScrollChatSummary();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
			else if (GameCanvas.isPointerClick && GameCanvas.isPoint(x, y, w, h))
			{
				if (!isExpandChat || (res != null && res.isFinish))
				{
					doTinNhan();
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
		}
	}

	private void drawChatLine(mGraphics g, ChatSummaryLine line, int x, int y)
	{
		int num = x;
		if (!string.IsNullOrEmpty(line.prefix))
		{
			mFont font = getFontSummary(line.colorPrefix);
			font.drawString(g, line.prefix, num, y, 0);
			num += font.getWidth(line.prefix) + 2;
		}
		if (!string.IsNullOrEmpty(line.sender) && !line.sender.Equals(""))
		{
			string text = "@" + line.sender + ": ";
			mFont font2 = getFontSummary(line.colorSender);
			font2.drawString(g, text, num, y, 0);
			num += font2.getWidth(text);
		}
		TinNhan.DrawTextWithEmoji(g, line.content, num, y, 0, getFontSummary(line.colorContent), 26);
	}

	private mFont getFontSummary(sbyte id)
	{
		switch (id)
		{
		case 9:
			return mFont.tahoma_7_blue1;
		case 10:
			return mFont.tahoma_7_white;
		case 11:
			return mFont.tahoma_7_yellow;
		case 12:
			return mFont.tahoma_7_grey;
		case 13:
			return mFont.tahoma_7_red;
		case 14:
			return mFont.tahoma_7_blue;
		case 15:
			return mFont.tahoma_7_green;
		default:
			return mFont.tahoma_7_white;
		}
	}

	private void setRankedListCommand()
	{
		if (vList.size() > 0 && indexRow >= 0 && indexRowMax > 0)
		{
			center = new Command(mResources.RANKED_MATCH, 14024);
			left = new Command(mResources.PLAYER_INFO, 14025);
		}
		else
		{
			center = null;
			left = null;
		}
	}

	private void setDunListCommand()
	{
		if (vList.size() > 0 && indexRow >= 0 && indexRowMax > 0)
		{
			center = new Command(mResources.SELECT, 14021);
		}
		else
		{
			center = null;
		}
	}

	private void setEnemiesCommand()
	{
		if (vEnemies.size() > 0 && indexRow >= 0 && indexRowMax > 0)
		{
			center = new Command(mResources.SELECT, 11078);
		}
		else
		{
			center = null;
		}
	}

	private void setFriendCommand()
	{
		if (vFriend.size() > 0 && indexRow >= 0 && indexRowMax > 0 && indexRow < vFriend.size())
		{
			Friend friend = (Friend)vFriend.elementAt(indexRow);
			center = new Command(mResources.SELECT, 11079);
		}
		else
		{
			center = null;
		}
	}

	private void setPartyCommand()
	{
		center = null;
		if (teamTabIndex == 1)
		{
			setPartyRequestCommand();
			return;
		}
		if (indexRow == -1)
		{
			return;
		}
		if (((Party)vParty.elementAt(0)).charId == Char.getMyChar().charID)
		{
			Party party = (Party)vParty.elementAt(indexRow);
			if (party.charId != Char.getMyChar().charID)
			{
				center = new Command(mResources.SELECT, 11080, party.name);
			}
		}
		else
		{
			Party party2 = (Party)vParty.elementAt(indexRow);
			if (party2.charId != Char.getMyChar().charID)
			{
				center = new Command(mResources.SELECT, 12009, party2.name);
			}
		}
	}

	private void setPartyRequestCommand()
	{
		left = null;
		center = null;
		if (vPartyRequest.size() > 0)
		{
			left = new Command("Xóa DS", 110809);
		}
		if (vPartyRequest.size() == 0 || indexRow < 0 || indexRow >= vPartyRequest.size())
		{
			return;
		}
		if (isMyPartyLeader())
		{
			center = new Command(mResources.SELECT, 110808);
		}
	}

	private void actSetPartyRequestCommand()
	{
		if (vPartyRequest.size() == 0 || indexRow < 0 || indexRow >= vPartyRequest.size())
		{
			return;
		}
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ACCEPT, 110806));
		myVector.addElement(new Command(mResources.CANCEL, 110807));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actClearPartyRequestList()
	{
		vPartyRequest.removeAllElements();
		indexRow = 0;
		scrMain.clear();
		refreshTeam();
	}

	private void actAcceptPartyRequest()
	{
		Party request = getSelectedPartyRequest();
		if (request == null)
		{
			return;
		}
		string name = request.name;
		Service.gI().acceptPleaseParty(name);
		removePartyRequest(name);
		refreshTeam();
	}

	private void actRejectPartyRequest()
	{
		Party request = getSelectedPartyRequest();
		if (request == null)
		{
			return;
		}
		Service.gI().rejectPleaseParty(request.name);
		removePartyRequest(request.name);
		refreshTeam();
	}

	private Party getSelectedPartyRequest()
	{
		if (vPartyRequest.size() == 0 || indexRow < 0 || indexRow >= vPartyRequest.size())
		{
			return null;
		}
		return (Party)vPartyRequest.elementAt(indexRow);
	}

	private void updateTeamTabInput()
	{
		if (teamTabIndex == 1 && GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
		{
			int cbX = popupX + 14;
			int cbY = popupY + popupH - 16;
			if (GameCanvas.px >= cbX && GameCanvas.px <= cbX + 120 && GameCanvas.py >= cbY - 4 && GameCanvas.py <= cbY + 18)
			{
				isAutoAcceptPartyRequest = !isAutoAcceptPartyRequest;
				SaveAutoSettings();
				autoAcceptPendingPartyRequests();
				refreshTeam();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				Sound.play(Sound.MBClick, 0.5f);
				return;
			}
		}
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[Key.NUM6])
		{
			teamTabIndex = (teamTabIndex == 0) ? 1 : 0;
			indexRow = 0;
			scrMain.clear();
			refreshTeam();
		}
		if (GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
		{
			int tab = getSimpleTabIndexAt(TEAM_TABS, popupX, popupW, popupY + 6, TEAM_TAB_W, TEAM_TAB_H, TEAM_TAB_GAP, GameCanvas.px, GameCanvas.py);
			if (tab >= 0)
			{
				if (teamTabIndex != tab)
				{
					teamTabIndex = tab;
					indexRow = 0;
					scrMain.clear();
					refreshTeam();
					Sound.play(Sound.MBClick, 0.5f);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
	}

	public void paintFindTeam(mGraphics g)
	{
		if (!isPaintFindTeam)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.FINDTEAM, false);
		xstart = popupX + 5;
		ystart = popupY + 40;
		if (vPtMap.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.NOT_TEAM_MAP, popupX + popupW / 2, popupY + 40, mFont.CENTER);
		}
		else
		{
			int num = GameCanvas.isPortraitUI() ? System.Math.Max(5, (popupH - 64) / indexSize) : 5;
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * num + 8);
			resetTranslate(g);
			scrMain.setStyle(vPtMap.size(), indexSize, xstart, ystart, popupW - 3, indexSize * num + 4, true, 1);
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * num + 6);
			indexRowMax = vPtMap.size();
			for (int i = 0; i < vPtMap.size(); i++)
			{
				Party party = (Party)vPtMap.elementAt(i);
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
				SmallImage.drawSmallImage(g, 647, xstart + 12, ystart + i * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				mFont.tahoma_7_white.drawString(g, party.name + " - " + mResources.level + ": " + party.level + " (" + party.size + ")", xstart + 22, ystart + i * indexSize + indexSize / 2 - 6, 0);
			}
		}
		paintNumCount(g);
	}

	private static void computeSimpleTabLayout(string[] tabs, int frameX, int frameW, int tabW, int tabGap, out int startX, out int effTabW, out int effGap)
	{
		effTabW = tabW;
		effGap = tabGap;
		int count = (tabs != null) ? tabs.Length : 0;
		if (count <= 0)
		{
			startX = frameX + 6;
			return;
		}
		int rightMargin = isPaintAuto ? 30 : 8;
		int leftEdge = frameX + 6;
		int maxAvail = frameW - 6 - rightMargin;
		int totalTabW = count * effTabW + (count - 1) * effGap;
		if (totalTabW > maxAvail && maxAvail > 40)
		{
			effGap = (count >= 4) ? 2 : 3;
			effTabW = System.Math.Max(26, (maxAvail - (count - 1) * effGap) / count);
			totalTabW = count * effTabW + (count - 1) * effGap;
			startX = leftEdge + System.Math.Max(0, (maxAvail - totalTabW) / 2);
			return;
		}
		startX = frameX + (frameW - totalTabW) / 2;
		if (isPaintAuto && startX + totalTabW > frameX + frameW - 28)
		{
			startX = System.Math.Max(leftEdge, frameX + frameW - 28 - totalTabW);
		}
	}

	private static void paintSimpleTabs(mGraphics g, string[] tabs, int activeIndex, int frameX, int frameW, int tabY, int tabW, int tabH, int tabGap)
	{
		int tabStartX, effTabW, effGap;
		computeSimpleTabLayout(tabs, frameX, frameW, tabW, tabGap, out tabStartX, out effTabW, out effGap);
		bool compact = effTabW < tabW - 4;
		for (int t = 0; t < tabs.Length; t++)
		{
			int tx = tabStartX + t * (effTabW + effGap);
			bool active = t == activeIndex;
			g.fillRoundRectAlpha(tx, tabY + 1, effTabW, tabH, 10, 0x000000, 0.30f);
			g.fillRoundRectAlpha(tx, tabY, effTabW, tabH, 10, active ? 0x3A2B14 : Paint.OBSIDIAN_HEADER_BG, 0.96f);
			Paint.PaintTabCardDecor(g, tx, tabY, effTabW, tabH, active, t * 23 + tabY, true);
			g.setColor(active ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_SUB_BORDER);
			g.drawRoundRect(tx, tabY, effTabW, tabH, 10, 10);
			mFont tabFont = active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
			if (compact)
			{
				float fs = (effTabW < 48) ? 5.3f : 6.0f;
				tabFont.drawString2(g, tabs[t], tx + effTabW / 2, tabY + (tabH - 9) / 2, mFont.CENTER, fs);
			}
			else
			{
				tabFont.drawStringVCenter(g, tabs[t], tx + effTabW / 2, tabY, tabH, mFont.CENTER);
			}
		}
	}

	private static int getSimpleTabIndexAt(string[] tabs, int frameX, int frameW, int tabY, int tabW, int tabH, int tabGap, int px, int py)
	{
		int tabStartX, effTabW, effGap;
		computeSimpleTabLayout(tabs, frameX, frameW, tabW, tabGap, out tabStartX, out effTabW, out effGap);
		for (int t = 0; t < tabs.Length; t++)
		{
			int tx = tabStartX + t * (effTabW + effGap);
			if (px >= tx && px <= tx + effTabW && py >= tabY && py <= tabY + tabH)
			{
				return t;
			}
		}
		return -1;
	}

	public void paintTeam(mGraphics g)
	{
		if (!isPaintTeam)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintSimpleTabs(g, TEAM_TABS, teamTabIndex, popupX, popupW, popupY + 6, TEAM_TAB_W, TEAM_TAB_H, TEAM_TAB_GAP);
		bool portTeam = GameCanvas.isPortraitUI();
		xstart = popupX + 8;
		ystart = popupY + 53;
		int listW = popupW - 16;
		int listH = (teamTabIndex == 1) ? (popupH - (portTeam ? 86 : 75)) : (popupH - 65);
		int headerY = popupY + 33;
		int colPhaiCenter = portTeam ? (xstart + 14) : (xstart + 18);
		int colNameX = portTeam ? (xstart + 28) : (xstart + 40);
		int colNameMaxW = portTeam ? 92 : 178;
		int colLevelCenter = portTeam ? (xstart + 138) : (xstart + 236);
		int colClanX = portTeam ? (xstart + 158) : (xstart + 260);
		int colClanMaxW = portTeam ? System.Math.Max(50, listW - 164) : 78;
		MyVector list = (teamTabIndex == 0) ? vParty : vPartyRequest;
		if (list.size() == 0)
		{
			string text = (teamTabIndex == 0) ? mResources.NOT_TEAM : "Không có ai xin vào";
			mFont.tahoma_7_white.drawString(g, text, popupX + popupW / 2, popupY + 88, mFont.CENTER);
		}
		else
		{
			int rowTextY = headerY + (18 - mFont.tahoma_7_yellow.getHeight()) / 2;
			mFont.tahoma_7_yellow.drawString(g, "Phái", colPhaiCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Tên", colNameX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "Cấp độ", colLevelCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Gia Tộc", colClanX, rowTextY, 0);
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, listW + 4, listH + 4);
			resetTranslate(g);
			scrMain.setStyle(list.size(), TEAM_ROW_H, xstart, ystart, listW, listH, true, 1);
			scrMain.setClip(g, xstart, ystart, listW, listH);
			indexRowMax = list.size();
			for (int i = 0; i < list.size(); i++)
			{
				Party party = (Party)list.elementAt(i);
				string name = party.name;
				Char c = (teamTabIndex == 0) ? party.c : findCharInMap(name);
				int rowY = ystart + i * TEAM_ROW_H;
				int textY = rowY + (TEAM_ROW_H - mFont.tahoma_7_white.getHeight()) / 2 - 1;
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
				}
				short iconId = (party.iconId > 0) ? party.iconId : getClassIcon(c);
				if (iconId > 0)
				{
					SmallImage.drawSmallImage(g, iconId, colPhaiCenter, rowY + TEAM_ROW_H / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, "-", colPhaiCenter, textY, mFont.CENTER);
				}
				mFont font = (teamTabIndex == 0 && i == 0) ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
				if (teamTabIndex == 0 && party.c == null)
				{
					font = mFont.tahoma_7_green;
				}
				font.drawString(g, trimTeamText(font, name, colNameMaxW), colNameX, textY, 0);
				mFont.tahoma_7_white.drawString(g, getTeamLevelText(party, c), colLevelCenter, textY, mFont.CENTER);
				mFont.tahoma_7_white.drawString(g, trimTeamText(mFont.tahoma_7_white, getTeamClanText(party, c), colClanMaxW), colClanX, textY, 0);
			}
			if (portTeam && teamTabIndex == 1)
			{
				paintNumCount(g, -13);
			}
			else
			{
				paintNumCount(g);
			}
		}
		if (teamTabIndex == 1)
		{
			int cbX = popupX + (portTeam ? 8 : 14);
			int cbY = popupY + popupH - 16;
			int textY = popupY + popupH - 18;
			GameCanvas.paintz.paintCheckPass(g, cbX, cbY, isAutoAcceptPartyRequest, false);
			mFont.tahoma_7_white.drawString(g, "Tự duyệt", cbX + 18, textY, 0);
			string sumStr = getPartyAutoAcceptSummary();
			if (portTeam)
			{
				mFont.tahoma_7_yellow.drawString(g, trimTeamText(mFont.tahoma_7_yellow, sumStr, System.Math.Max(80, popupW - 88)), popupX + popupW - 8, textY, mFont.RIGHT);
			}
			else
			{
				mFont.tahoma_7_yellow.drawString(g, sumStr, popupX + popupW - 8, textY, mFont.RIGHT);
			}
		}
	}

	public void paintClanList(mGraphics g)
	{
		ClanList.paint(g);
	}

	private string trimTeamText(mFont font, string text, int maxW)
	{
		if (text == null || text.Equals(string.Empty))
		{
			return "-";
		}
		if (font.getWidth(text) <= maxW)
		{
			return text;
		}
		while (text.Length > 1 && font.getWidth(text + "...") > maxW)
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + "...";
	}

	private static string getTeamLevelText(Party party, Char c)
	{
		if (c != null)
		{
			return string.Empty + c.clevel;
		}
		if (party != null && party.level > 0)
		{
			return string.Empty + party.level;
		}
		return "-";
	}

	private static string getTeamClanText(Party party, Char c)
	{
		if (c != null && c.cClanName != null && !c.cClanName.Equals(string.Empty))
		{
			return c.cClanName;
		}
		if (party != null && party.clanName != null && !party.clanName.Equals(string.Empty))
		{
			return party.clanName;
		}
		return "-";
	}

	private static string getPartyAutoAcceptSummary()
	{
		return getPartyAutoAcceptClassText() + " lv " + autoAcceptPartyMinLevel + "-" + autoAcceptPartyMaxLevel + (autoAcceptPartySameClan ? " cùng GT" : string.Empty);
	}

	private static string getPartyAutoAcceptClassText()
	{
		if (autoAcceptPartyClass < 0)
		{
			return "Tất cả phái";
		}
		if (nClasss != null && autoAcceptPartyClass < nClasss.Length && nClasss[autoAcceptPartyClass] != null)
		{
			return nClasss[autoAcceptPartyClass].name;
		}
		return "Phái " + autoAcceptPartyClass;
	}

	private static short getClassIcon(Char c)
	{
		if (c == null || c.nClass == null)
		{
			return -1;
		}
		return Party.getClassIcon(c.nClass.classId);
	}

	public void PaintAuctionBuy(mGraphics g)
	{
		if (!isPaintAuctionBuy)
		{
			return;
		}
		int num = popupW;
		if (GameCanvas.isTouchControlLargeScreen)
		{
			num = popupW / 2 + 20;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUSTANDS[indexMenu], GameCanvas.isTouch || indexTitle == 0);
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, num - 6, indexSize * 5 + 4);
		if (arrItemStands == null)
		{
			GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
			mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
			return;
		}
		ItemStands[] array = arrItemStands;
		xstart = popupX + 5;
		ystart = popupY + 33;
		if (array.Length > 0)
		{
			indexRowMax = array.Length;
			resetTranslate(g);
			scrMain.setStyle(indexRowMax, indexSize, xstart, ystart, num - 3, indexSize * 5, true, 1);
			scrMain.setClip(g, xstart, ystart, num - 3, indexSize * 5 + 2);
			for (int i = 0; i < array.Length; i++)
			{
				ItemStands itemStands = array[i];
				if (itemStands == null || itemStands.item == null || itemStands.item.template == null)
				{
					continue;
				}
				int num2 = (int)(mSystem.getCurrentTimeMillis() / 1000);
				if (i * indexSize >= scrMain.cmy - indexSize && i * indexSize < scrMain.cmy + (indexSize * 5 + 4))
				{
					if (indexSelect == i)
					{
						g.setColor(Paint.COLORLIGHT);
						g.fillRect(xstart + 2, ystart + indexSelect * indexSize + 2, num - 15, indexSize - 4);
						g.setColor(16777215);
						g.drawRect(xstart + 2, ystart + indexSelect * indexSize + 2, num - 15, indexSize - 4);
					}
					else
					{
						g.setColor(Paint.COLORBACKGROUND);
						g.fillRect(xstart + 2, ystart + i * indexSize + 2, num - 15, indexSize - 4);
						g.setColor(13932896);
						g.drawRect(xstart + 2, ystart + i * indexSize + 2, num - 15, indexSize - 4);
					}
					g.setColor(0);
					g.fillRect(xstart + 4, ystart + i * indexSize + 4, indexSize - 1, indexSize - 8);
					g.setColor((indexSelect != i) ? 12281361 : 16777215);
					g.drawRect(xstart + 4, ystart + i * indexSize + 4, indexSize - 1, indexSize - 8);
					if (GameCanvas.gameTick % 6 == 0)
					{
						itemStands.item.indexFrame = (itemStands.item.indexFrame + 1) % 3;
					}
					g.setColor(11403519);
					if (itemStands.item.isNewitem())
					{
						g.drawRect(xstart + 5, ystart + i * indexSize + 5, indexSize - 3, indexSize - 10);
					}
					SmallImage.drawSmallImageNew(g, itemStands.item.template.iconID, xstart + indexSize / 2, ystart + i * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, itemStands.item.indexFrame);
					string standBadge = (itemStands.item.template != null && itemStands.item.template.id == 1460)
						? PhucLoi.ResolveItemSlotBadge(itemStands.item)
						: ((itemStands.item.quantity > 1) ? FormatSlotQuantity(itemStands.item.quantity) : string.Empty);
					if (!string.IsNullOrEmpty(standBadge))
					{
						mFont.number_yellow.drawString(g, standBadge, xstart + indexSize, ystart + i * indexSize + indexSize / 2 + 2, 1);
					}
					int num3 = itemStands.timeEnd - (num2 - itemStands.timeStart);
					mFont.tahoma_7_white.drawString(g, mResources.SELLER + ": " + itemStands.seller, xstart + indexSize + 7, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() - 2, 0);
					mFont.tahoma_7_white.drawString(g, mResources.PRICE + ": " + NinjaUtil.numberToString(string.Empty + itemStands.price) + " " + mResources.XU, xstart + indexSize + 7, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() + 9, 0);
					if (num3 < 60)
					{
						mFont.tahoma_7_blue.drawString(g, mResources.NEAR, xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() - 2, 2);
						mFont.tahoma_7_blue.drawString(g, mResources.DEADLINE, xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() + 9, 2);
					}
					else
					{
						mFont.tahoma_7_green.drawString(g, mResources.REMAIN, xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() - 2, 2);
						mFont.tahoma_7_green.drawString(g, NinjaUtil.getTime(num3), xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() + 9, 2);
					}
				}
			}
		}
		else
		{
			indexRowMax = array.Length;
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + num / 2, popupY + 40, mFont.CENTER);
		}
		paintNumCount(g);
	}

	public void paintFriend(mGraphics g)
	{
		if (!isPaintFriend && !isPaintEnemies)
		{
			return;
		}
		string title = ((!isPaintFriend) ? mResources.FRIENDS[1] : mResources.FRIENDS[0]);
		MyVector myVector = ((!isPaintFriend) ? vEnemies : vFriend);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, title, false);
		if (myVector.size() > 0)
		{
			xstart = popupX + 5;
			ystart = popupY + 40;
			int num = GameCanvas.isPortraitUI() ? System.Math.Max(5, (popupH - 64) / indexSize) : 5;
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * num + 8);
			resetTranslate(g);
			scrMain.setStyle(myVector.size(), indexSize, xstart, ystart, popupW - 3, indexSize * num + 4, true, 1);
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * num + 6);
			indexRowMax = myVector.size();
			int num2 = 0;
			for (int i = 0; i < myVector.size(); i++)
			{
				Friend friend = (Friend)myVector.elementAt(i);
				if (isViewClanMemOnline && friend.type != 3)
				{
					continue;
				}
				mFont mFont2 = mFont.tahoma_7_grey;
				if (friend.type == 1 || friend.type == 2)
				{
					mFont2 = mFont.tahoma_7_green;
				}
				else if (friend.type == 3)
				{
					mFont2 = mFont.tahoma_7_white;
				}
				else if (friend.type == 4)
				{
					mFont2 = mFont.tahoma_7_red;
				}
				if (i * indexSize >= scrMain.cmy - indexSize && i * indexSize < scrMain.cmy + (indexSize * num + 8))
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
					if (friend.type == 4)
					{
						if (GameCanvas.gameTick % 10 > 7)
						{
							mFont2.drawString(g, friend.friendName, xstart + 8, ystart + i * indexSize + indexSize / 2 - 6, 0);
						}
						else
						{
							mFont.tahoma_7_yellow.drawString(g, friend.friendName, xstart + 8, ystart + i * indexSize + indexSize / 2 - 6, 0);
						}
						mFont.tahoma_7_blue.drawString(g, mResources.CONFIRM_FRIEND, xstart + popupW - 15, ystart + i * indexSize + indexSize / 2 - 6, 1);
					}
					else
					{
						mFont2.drawString(g, friend.friendName, xstart + 8, ystart + i * indexSize + indexSize / 2 - 6, 0);
					}
				}
				num2++;
			}
			indexRowMax = num2;
			scrMain.setStyle(num2, indexSize, xstart, ystart, popupW - 3, indexSize * num + 4, true, 1);
		}
		else
		{
			mFont.tahoma_7_white.drawString(g, (!isPaintFriend) ? mResources.YOU_KILLED : mResources.NO_FRIEND, popupX + popupW / 2, popupY + 40, mFont.CENTER);
		}
		paintNumCount(g);
	}
}
