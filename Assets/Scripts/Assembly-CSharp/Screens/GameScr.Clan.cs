using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void paintClanInfo(mGraphics g)
	{
		if (!isPaintClan)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintSimpleTabs(g, mResources.CLAN, indexMenu, popupX, popupW, popupY + 6, CLAN_TAB_W, CLAN_TAB_H, CLAN_TAB_GAP);
		if (indexMenu == 0)
		{
			if (Char.clan == null || Char.clan.name == null || Char.clan.name.Equals(string.Empty))
			{
				indexRowMax = 1;
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, 2);
				return;
			}
			int[] array = new int[5] { 1692, 1693, 1694, 1695, 1696 }; // 423 424 425 426 427
			for (int i = 0; i < array.Length; i++)
			{
				int clSlotX = popupX + i * indexSize + 18;
				int clSlotY = popupY + 32;
				bool clFocus = (indexTitle == 1 && i == indexSelect);
				Paint.PaintObsidianSlot(g, clSlotX, clSlotY, indexSize - 2, indexSize - 2, clFocus, false, 4);
				if (i > Char.clan.itemLevel - 1)
				{
					SmallImage.drawSmallImage(g, 1697, clSlotX + (indexSize - 2) / 2, clSlotY + (indexSize - 2) / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
				else
				{
					SmallImage.drawSmallImage(g, array[i], clSlotX + (indexSize - 2) / 2, clSlotY + (indexSize - 2) / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
			}
			if (cmdClanContribute != null)
			{
				cmdClanContribute.setpos(popupX + popupW - mScreen.cmdW - 17, popupY + 33);
				cmdClanContribute.paint(g);
			}
			bool portClan0 = GameCanvas.isPortraitUI();
			int panelY = popupY + 60;
			int panelH = popupH - 68;
			int leftPanelX = popupX + 7;
			int leftPanelW = portClan0 ? (popupW - 14) : (popupW / 2 - 8);
			int leftPanelH = portClan0 ? System.Math.Max(136, panelH * 60 / 100) : panelH;
			int rightPanelX = portClan0 ? leftPanelX : (leftPanelX + leftPanelW + 2);
			int rightPanelY = portClan0 ? (panelY + leftPanelH + 4) : panelY;
			int rightPanelW = portClan0 ? leftPanelW : (popupX + popupW - 7 - rightPanelX);
			int rightPanelH = portClan0 ? System.Math.Max(48, panelH - leftPanelH - 4) : panelH;
			Paint.PaintObsidianSubBox(g, leftPanelX, panelY, leftPanelW, leftPanelH, 6);
			Paint.PaintObsidianSubBox(g, rightPanelX, rightPanelY, rightPanelW, rightPanelH, 6);
			xstart = leftPanelX + 10;
			ystart = panelY + 2;
			indexRowMax = 11;
			scrMain.setStyle(indexRowMax, 12, leftPanelX, panelY + 2, leftPanelW - 2, leftPanelH - 4, true, 1);
			scrMain.setClip(g);
			mFont.tahoma_7b_yellow.drawString(g, mResources.CLANINFO[0] + Char.clan.name, xstart, ystart, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.CLANINFO[1] + Char.clan.main_name, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[2] + Char.clan.total + "/" + (Char.clan.level * 5 + 45), xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[3] + Char.clan.level, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[4] + Char.clan.exp + "/" + Char.clan.expNext, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[5] + NinjaUtil.numberToString(Char.clan.coin + string.Empty) + " " + mResources.XU, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[8] + NinjaUtil.numberToString(Char.clan.freeCoin + string.Empty) + " " + mResources.XU, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[9] + NinjaUtil.numberToString(Char.clan.coinUp + string.Empty) + " " + mResources.XU, xstart, ystart += 12, 0);
			string dunStr = mResources.CLANINFO[10] + Char.clan.openDun + " " + mResources.COUNT;
			if (mFont.tahoma_7_white.getWidth(dunStr) > leftPanelW - 16)
			{
				string[] dunL = mFont.tahoma_7_white.splitFontArray(dunStr, leftPanelW - 16);
				for (int dl = 0; dl < dunL.Length; dl++)
				{
					mFont.tahoma_7_white.drawString(g, dunL[dl], xstart, ystart += 12, 0);
				}
				indexRowMax += System.Math.Max(0, dunL.Length - 1);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, dunStr, xstart, ystart += 12, 0);
			}
			string cardStr = mResources.CLANINFO[12] + Char.clan.use_card + " " + mResources.COUNT;
			if (mFont.tahoma_7_white.getWidth(cardStr) > leftPanelW - 16)
			{
				string[] cardL = mFont.tahoma_7_white.splitFontArray(cardStr, leftPanelW - 16);
				for (int cl = 0; cl < cardL.Length; cl++)
				{
					mFont.tahoma_7_white.drawString(g, cardL[cl], xstart, ystart += 12, 0);
				}
				indexRowMax += System.Math.Max(0, cardL.Length - 1);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, cardStr, xstart, ystart += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[6] + Char.clan.reg_date, xstart, ystart += 12, 0);
			if (indexTitle == 2 && indexRow >= 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, panelY + 4 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			resetTranslate(g);
			string text = (Char.clan.alert == null || Char.clan.alert.Equals(string.Empty)) ? string.Empty : Char.clan.alert;
			string[] array2 = mFont.tahoma_7_yellow.splitFontArray(text, rightPanelW - 12);
			if (!isPaintItemInfo)
			{
				scrInfo.setStyle(array2.Length, 12, rightPanelX + 2, rightPanelY + 2, rightPanelW - 4, rightPanelH - 4, true, 1);
				scrInfo.setClip(g);
			}
			else
			{
				g.setClip(rightPanelX + 2, rightPanelY + 2, rightPanelW - 4, rightPanelH - 5);
				resetTranslate(g);
			}
			int num = rightPanelY + 2;
			for (int j = 0; j < array2.Length; j++)
			{
				mFont.tahoma_7_yellow.drawString(g, array2[j], rightPanelX + 8, num + j * 12, 0);
			}
			resetTranslate(g);
			scrMain.setStyle(indexRowMax, 12, leftPanelX, panelY + 2, leftPanelW - 2, leftPanelH - 4, true, 1);
		}
		else if (indexMenu == 1)
		{
			bool portMem = GameCanvas.isPortraitUI();
			xstart = popupX + 8;
			int headerY = popupY + 33;
			ystart = popupY + 46;
			int listW = popupW - 16;
			int rowStep = 20;
			int rowBoxYPad = 0;
			int rowBoxH = rowStep - 3;
			int buttonTopY = (imgbtnlmini != null) ? (popupY + popupH - mGraphics.getImageHeight(imgbtnlmini) - 4) : (ystart + rowStep * CLAN_MEMBER_VISIBLE_ROWS);
			int listH = buttonTopY - ystart - (portMem ? 16 : 4);
			if (listH < rowStep)
			{
				listH = rowStep * CLAN_MEMBER_VISIBLE_ROWS;
			}
			int colPhaiCenter = portMem ? (xstart + 12) : (xstart + 15);
			int colNameX = portMem ? (xstart + 24) : (xstart + 32);
			int colNameMaxW = portMem ? 62 : 80;
			int colLevelCenter = portMem ? (xstart + 96) : (xstart + 116);
			int colRoleIconX = portMem ? (xstart + 112) : (xstart + 140);
			int colRoleTextX = portMem ? (xstart + 120) : (xstart + 149);
			int colRoleMaxW = portMem ? 46 : 64;
			int colRoleX = colRoleTextX;
			int colPointX = portMem ? (xstart + 172) : (xstart + 208);
			int colWeekX = portMem ? (xstart + 206) : (xstart + 257);
			int colOnlineCenter = xstart + 320;
			int rowTextY = headerY + (18 - mFont.tahoma_7_yellow.getHeight()) / 2 - 7;
			mFont.tahoma_7_yellow.drawString(g, "Phái", colPhaiCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Tên", colNameX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "Cấp", colLevelCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, portMem ? "Chức" : "Chức Vụ", colRoleX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, portMem ? "CH" : "Cống Hiến", colPointX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, portMem ? "Tuần" : "C.H Tuần", colWeekX, rowTextY, 0);
			if (!portMem)
			{
				mFont.tahoma_7_yellow.drawString(g, "Online", colOnlineCenter, rowTextY, mFont.CENTER);
			}
			if (vClan.size() == 0)
			{
				indexRowMax = 0;
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 86, mFont.CENTER);
				paintClanMemberOnlineCheck(g);
				paintClanMemberButtons(g);
				return;
			}
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, listW + 4, listH + 4);
			resetTranslate(g);
			scrMain.setStyle(vClan.size(), rowStep, xstart, ystart, listW, listH, true, 1);
			scrMain.setClip(g, xstart, ystart, listW, listH);
			indexMember = 0;
			for (int j = 0; j < vClan.size(); j++)
			{
				Member member = (Member)vClan.elementAt(j);
				if (isViewClanMemOnline && !member.isOnline)
				{
					continue;
				}
				int rowOffset = indexMember * rowStep;
				int rowY = ystart + rowOffset;
				if (rowOffset >= scrMain.cmy - rowStep && rowOffset < scrMain.cmy + listH)
				{
					if (indexRow == indexMember)
					{
						g.setColor(Paint.COLORLIGHT);
						g.fillRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
						g.setColor(16777215);
						g.drawRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
					}
					else
					{
						g.setColor(Paint.COLORBACKGROUND);
						g.fillRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
						g.setColor(13932896);
						g.drawRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
					}
					int textY = rowY + rowBoxYPad + (rowBoxH - mFont.tahoma_7_white.getHeight()) / 2 - 1;
					int iconY = rowY + rowBoxYPad + rowBoxH / 2 + 1;
					int phaiIconY = rowY + rowBoxYPad + rowBoxH / 2 + 1;
					mFont rowFont = member.isOnline ? mFont.tahoma_7_white : mFont.tahoma_7_grey;
					mFont levelFont = member.isOnline ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
					mFont pointFont = member.isOnline ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
					mFont weekPointFont = member.isOnline ? mFont.tahoma_7_blue1 : mFont.tahoma_7_grey;
					mFont roleFont = getClanMemberRoleFont(member);
					SmallImage.drawSmallImage(g, member.iconId, colPhaiCenter, phaiIconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (portMem)
					{
						g.setColor(member.isOnline ? 0x35E875 : 0x6E7684);
						g.fillRect(colPhaiCenter + 4, phaiIconY + 3, 4, 4);
					}
					rowFont.drawString(g, trimTeamText(rowFont, member.name, colNameMaxW), colNameX, textY, 0);
					levelFont.drawString(g, string.Empty + member.level, colLevelCenter, textY, mFont.CENTER);
					int roleIconId = getClanMemberRoleIconId(member);
					if (roleIconId > 0)
					{
						SmallImage.drawSmallImage(g, roleIconId, colRoleIconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
					roleFont.drawString(g, trimTeamText(roleFont, getClanMemberRole(member), colRoleMaxW), colRoleTextX, textY, 0);
					pointFont.drawString(g, string.Empty + member.pointClan, colPointX, textY, 0);
					weekPointFont.drawString(g, string.Empty + member.pointClanWeek, colWeekX, textY, 0);
					if (!portMem)
					{
						mFont onlineFont = member.isOnline ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
						onlineFont.drawString(g, member.isOnline ? "Online" : "Offline", colOnlineCenter, textY, mFont.CENTER);
					}
				}
				indexMember++;
			}
			if (indexMember == 0)
			{
				resetTranslate(g);
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 86, mFont.CENTER);
			}
			scrMain.setStyle(indexMember, rowStep, xstart, ystart, listW, listH, true, 1);
			indexRowMax = indexMember;
			if (portMem)
			{
				paintNumCount(g, (buttonTopY - 12) - (popupY + popupH - 14));
			}
			else
			{
				paintNumCount(g, getClanMiniButtonTextY() - (popupY + popupH - 14));
			}
			paintClanMemberOnlineCheck(g);
			paintClanMemberButtons(g);
		}
		else if (indexMenu == 2)
		{
			xstart = popupX + 5;
			ystart = popupY + 33;
			Paint.PaintObsidianSubBox(g, xstart - 2, ystart - 2, columns * indexSize + 4, 5 * indexSize + 4, 6);
			Item[] array2 = null;
			array2 = ((Char.clan != null && Char.clan.items != null) ? Char.clan.items : new Item[30]);
			paintBagItem(g, array2);
		}
		else if (indexMenu == 3)
		{
			if (Char.clan == null || Char.clan.name == null || Char.clan.name.Equals(string.Empty) || Char.clan.log.Equals(string.Empty))
			{
				indexRowMax = 1;
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, 2);
				return;
			}
			indexRowMax = 1;
			xstart = popupX + 17;
			ystart = popupY + 34;
			inforW = popupW - 30;
			scrMain.setClip(g);
			if (arrClanDongGop == null)
			{
				arrClanDongGop = splitMultiLine(mFont.tahoma_7_white, Char.clan.log);
			}
			paintMultiLine(g, mFont.tahoma_7_white, arrClanDongGop, xstart, ystart, 0);
			if (indexTitle == 1 && indexRow >= 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, popupY + 34 + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 35, popupW, popupH - 44, true, 1);
		}
		else if (indexMenu == 4)
		{
			paintThanThu_Clan(g);
		}
	}

	private string getClanMemberRole(Member member)
	{
		if (member == null)
		{
			return "-";
		}
		if (member.type == 4)
		{
			return mResources.CLANS[0];
		}
		if (member.type == 3)
		{
			return mResources.CLANS[1];
		}
		if (member.type == 2)
		{
			return mResources.CLANS[2];
		}
		if (member.type == 1)
		{
			return mResources.CLANS[3];
		}
		return mResources.CLANS[4];
	}

	private mFont getClanMemberRoleFont(Member member)
	{
		if (member == null || !member.isOnline)
		{
			return mFont.tahoma_7_grey;
		}
		if (member.type == 4 || member.type == 3)
		{
			return mFont.tahoma_7_yellow;
		}
		return mFont.tahoma_7_white;
	}

	private int getClanMemberRoleIconId(Member member)
	{
		if (member == null)
		{
			return 0;
		}
		if (member.type == 1)
		{
			return 1214;
		}
		if (member.type == 2)
		{
			return 1217;
		}
		if (member.type == 3)
		{
			return 1215;
		}
		if (member.type == 4)
		{
			return 1216;
		}
		return 0;
	}

	private void paintClanMemberButtons(mGraphics g)
	{
		resetTranslate(g);
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnH - 4;
		int approveX = popupX + popupW - btnW - 8;
		int listX = approveX - btnW - CLAN_MEMBER_BTN_GAP;
		paintClanMiniButton(g, "DS gia tộc", listX, btnY);
		paintClanMiniButton(g, "Duyệt vào", approveX, btnY);
	}

	private void paintClanMiniButton(mGraphics g, string caption, int x, int y)
	{
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		bool focus = GameCanvas.isPointerHoldIn(x, y, btnW, btnH) && GameCanvas.isPointerDown;
		Paint.PaintObsidianButton(g, x, y, btnW, btnH, focus, 5);
		(focus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, caption, x + btnW / 2, y, btnH, mFont.CENTER);
	}

	private int getClanMiniButtonTextY()
	{
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnH - 4;
		return btnY + btnH / 2 - mFont.tahoma_7_white.getHeight() / 2;
	}

	private void paintClanMemberOnlineCheck(mGraphics g)
	{
		resetTranslate(g);
		bool port = GameCanvas.isPortraitUI();
		int cbX = popupX + (port ? 8 : 14);
		int cbY = popupY + popupH - 16;
		int textY = popupY + popupH - 19;
		GameCanvas.paintz.paintCheckPass(g, cbX, cbY, isViewClanMemOnline, false);
		mFont.tahoma_7_white.drawString(g, port ? "Online" : "Người chơi Online", cbX + 18, textY, 0);
	}

	private bool inputClanMemberButton(bool approveButton)
	{
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnH - 4;
		int approveX = popupX + popupW - btnW - 8;
		int x = approveButton ? approveX : (approveX - btnW - CLAN_MEMBER_BTN_GAP);
		return GameCanvas.isPointerHoldIn(x, btnY, btnW, btnH);
	}

	private bool inputClanMemberOnlineCheck()
	{
		bool port = GameCanvas.isPortraitUI();
		int cbX = popupX + (port ? 8 : 14);
		int cbY = popupY + popupH - 16;
		return GameCanvas.isPointerHoldIn(cbX, cbY, port ? 68 : 120, 16);
	}

	public static void paintNumCount(mGraphics g)
	{
		paintNumCount(g, 0);
	}

	public static void paintNumCount(mGraphics g, int yOffset)
	{
		resetTranslate(g);
		int num = indexRow;
		if (isPaintAuctionBuy)
		{
			num = indexSelect;
		}
		if (num >= 0 && indexRowMax > 0)
		{
			int num2 = ((num + 1 >= indexRowMax) ? indexRowMax : (num + 1));
			mFont.tahoma_7_yellow.drawString(g, num2 + "/" + indexRowMax, popupX + popupW / 2, popupY + popupH - 14 + yOffset, 2, mFont.tahoma_7_grey);
		}
	}

	public void updateKeyTask()
	{
		if (!isPaintTask)
		{
			return;
		}
		if (indexTitle == 0)
		{
			if (indexTitle == 0 && (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25]))
			{
				indexTitle = 1;
				indexRow = -1;
				scrMain.clear();
				scrInfo.clear();
			}
		}
		else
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
		if (GameCanvas.isTouch)
		{
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
		}
	}

	public void updateKeyClanInfo()
	{
		if (!isPaintClan)
		{
			return;
		}
		if (indexTitle == 0)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (Char.clan == null)
				{
					indexTitle = 0;
				}
				else
				{
					indexTitle = 1;
				}
				indexSelect = 0;
				indexRow = -1;
				if (indexMenu == 0)
				{
					indexSelect = Char.clan.itemLevel;
				}
				scrMain.clear();
				scrInfo.clear();
			}
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu--;
				scrMain.clear();
				scrInfo.clear();
				if (indexMenu < 0)
				{
					indexMenu = mResources.CLAN.Length - 1;
				}
				if (indexMenu >= mResources.CLAN.Length)
				{
					indexMenu = 0;
				}
				if (indexMenu == 1 && isRequestMember)
				{
					Service.gI().requestClanMember();
					isRequestMember = false;
				}
				else if (indexMenu == 2)
				{
					Service.gI().requestClanItem();
				}
				else if (indexMenu == 3)
				{
					Service.gI().requestClanLog();
				}
				else if (indexMenu == 4)
				{
					Service.gI().requestClanItem();
				}
				
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu++;
				scrMain.clear();
				scrInfo.clear();
				if (indexMenu < 0)
				{
					indexMenu = mResources.CLAN.Length - 1;
				}
				if (indexMenu >= mResources.CLAN.Length)
				{
					indexMenu = 0;
				}
				if (indexMenu == 1 && isRequestMember)
				{
					Service.gI().requestClanMember();
					isRequestMember = false;
				}
				else if (indexMenu == 2 && Char.clan.items == null)
				{
					Service.gI().requestClanItem();
				}
				else if (indexMenu == 3)
				{
					Service.gI().requestClanLog();
				}
				else if (indexMenu == 4)
				{
					Service.gI().requestClanItem();
				}
				setPopupSize(FRAME_L_W, FRAME_L_H);
			}
			setClanComand();
		}
		else if (isPaintItemInfo)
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
		else
		{
			if (indexRow < 0)
			{
				indexRow = 0;
			}
			if (indexMenu == 2)
			{
				if (Char.clan.items != null && Char.clan.items != null)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = Char.clan.items.Length - 1;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						indexSelect++;
						if (indexSelect >= Char.clan.items.Length)
						{
							indexSelect = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						if (indexSelect + columns <= Char.clan.items.Length - 1)
						{
							indexSelect += columns;
						}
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
					}
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
			}
			else if (indexMenu == 0 && indexTitle == 1)
			{
				if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexTitle++;
				}
				else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexTitle--;
				}
			}
			else if (indexMenu == 4)
			{
				updateKeyThanThu();
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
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
				if (indexMenu == 1 && isRequestMember)
				{
					Service.gI().requestClanMember();
					isRequestMember = false;
				}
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
			setClanComand();
		}
		if (GameCanvas.isTouch)
		{
			updateKeyClanInfoTouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private void updateKeyClanInfoTouch()
	{
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			return;
		}
		if (indexMenu == 0 && cmdClanContribute != null)
		{
			cmdClanContribute.setpos(popupX + popupW - mScreen.cmdW - 17, popupY + 33);
			if (cmdClanContribute.input())
			{
				cmdClanContribute.performAction();
				return;
			}
		}
		if (indexMenu == 1 && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			if (inputClanMemberOnlineCheck())
			{
				Sound.play(Sound.MBClick, 0.5f);
				actionPerform(140071, null);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
			if (inputClanMemberButton(false))
			{
				Sound.play(Sound.MBClick, 0.5f);
				actionPerform(140073, null);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
			if (inputClanMemberButton(true))
			{
				Sound.play(Sound.MBClick, 0.5f);
				actionPerform(140074, null);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			int tab = getSimpleTabIndexAt(mResources.CLAN, popupX, popupW, popupY + 6, CLAN_TAB_W, CLAN_TAB_H, CLAN_TAB_GAP, GameCanvas.px, GameCanvas.py);
			if (tab >= 0 && (!isPaintItemInfo || GameCanvas.w >= 320) && GameCanvas.isPointerClick)
			{
				if (indexMenu != tab)
				{
					indexSelect = 0;
					indexMenu = tab;
					indexRow = 0;
					Sound.play(Sound.MBClick, 0.5f);
					isPaintItemInfo = false;
					scrMain.clear();
					scrInfo.clear();
					indexTitle = 1;
					if (indexMenu == 1 && isRequestMember)
					{
						Service.gI().requestClanMember();
						isRequestMember = false;
					}
					else if (indexMenu == 2 && Char.clan != null && Char.clan.items == null)
					{
						Service.gI().requestClanItem();
					}
					if (indexMenu == 3)
					{
						Service.gI().requestClanLog();
					}
					if (indexMenu == 4)
					{
						Service.gI().requestClanItem();
					}
					
					setClanComand();
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
			if (indexMenu == 4)
			{
				updateTouchThanThu();
			}
		}
		if (indexMenu == 0 && isPaintItemInfo && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			bool flag = GameCanvas.isPointerHoldIn(inforX - 2, inforY - 2, inforW + 5, inforH + 5);
			bool flag2 = GameCanvas.isPointerHoldIn(popupX + 18, popupY + 32, 5 * indexSize, indexSize);
			if (!flag && !flag2)
			{
				doCloseItemInfo();
				setClanComand();
				return;
			}
		}
		if (indexMenu == 0 && GameCanvas.isPointerHoldIn(popupX + 18, popupY + 32, 5 * indexSize, indexSize) && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			if (Char.clan != null)
			{
				indexSelect = (GameCanvas.px - (popupX + 18)) / indexSize;
				if (indexSelect < 0)
				{
					indexSelect = 0;
				}
				if (indexSelect > 4)
				{
					indexSelect = 4;
				}
				indexTitle = 1;
				actionPerform(140101, null);
			}
			return;
		}
		if (isPaintItemInfo)
		{
			ScrollResult scrollResult = scrInfo.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
			if (indexMenu == 0)
			{
				return;
			}
			if (GameCanvas.isTouchControlSmallScreen)
			{
				return;
			}
		}
		if (indexMenu == 0)
		{
			int num = popupY + 60;
			int num2 = popupH - 68;
			int num3 = popupX + 7;
			int num4 = popupW / 2 - 7;
			int num5 = num3 + num4;
			int num6 = popupX + popupW - 7 - num5;
			if (GameCanvas.isPointerHoldIn(num5 + 2, num + 2, num6 - 4, num2 - 4))
			{
				ScrollResult scrollResult2 = scrInfo.updateKey();
				if (scrollResult2.isDowning || scrollResult2.isFinish)
				{
					indexTitle = 2;
				}
				return;
			}
			if (GameCanvas.isPointerHoldIn(num3, num + 2, num4 - 2, num2 - 4))
			{
				ScrollResult scrollResult3 = scrMain.updateKey();
				if (scrollResult3.isDowning || scrollResult3.isFinish)
				{
					indexRow = scrollResult3.selected;
					indexTitle = 2;
					if (scrollResult3.isFinish)
					{
						scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
					}
				}
				return;
			}
		}
		if (indexMenu == 2)
		{
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (scrollResult2.isDowning || scrollResult2.isFinish)
			{
				indexSelect = scrollResult2.selected;
				indexTitle = 1;
				actionPerform(1509, null);
			}
		}
		else if (indexMenu == 0 || indexMenu == 3)
		{
			if (isPaintItemInfo)
			{
				return;
			}
			ScrollResult scrollResult3 = scrMain.updateKey();
			if (scrollResult3.isDowning || scrollResult3.isFinish)
			{
				indexRow = scrollResult3.selected;
				indexTitle = ((indexMenu != 0) ? 1 : 2);
				if (scrollResult3.isFinish)
				{
					scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				}
			}
		}
		else if (indexMenu == 1 && vClan.size() != 0)
		{
			ScrollResult scrollResult4 = scrMain.updateKey();
			if (scrollResult4.isDowning || scrollResult4.isFinish)
			{
				indexRow = scrollResult4.selected;
				updateCommandForUI();
			}
		}
	}

	private void setClanComand()
	{
		if (isPaintItemInfo)
		{
			return;
		}
		left = (center = null);
		if (indexMenu == 0)
		{
			if (Char.getMyChar().ctypeClan == 4)
			{
				left = new Command(mResources.CLANS[0], 14004);
			}
			if (Char.getMyChar().ctypeClan == 3)
			{
				left = new Command(mResources.CLANS[1], 14004);
			}
			if (Char.getMyChar().ctypeClan == 2)
			{
				left = new Command(mResources.CLANS[2], 14004);
			}
			if (!Char.getMyChar().cClanName.Equals(string.Empty))
			{
				center = new Command(mResources.CLAN_MENU[3], 14010);
			}
		}
		else if (indexMenu == 1)
		{
			if (vClan.size() <= 0 || indexRow < 0 || indexRow >= vClan.size())
			{
				return;
			}
			Member member = curMemberSelected();
			if (member != null)
			{
				if (Char.getMyChar().ctypeClan == 4)
				{
					left = new Command(mResources.CLANS[0], 14005);
				}
				if (Char.getMyChar().ctypeClan == 3)
				{
					left = new Command(mResources.CLANS[1], 14005);
				}
				if (Char.getMyChar().ctypeClan != 4 && Char.getMyChar().ctypeClan != 3)
				{
					left = new Command(mResources.CLANS[4], 14005);
				}
				if (!member.name.Equals(Char.getMyChar().cName) && (!isViewClanMemOnline || indexMember != 0))
				{
					center = new Command(mResources.SELECT, 14006, member.name);
				}
			}
		}
		else if (indexMenu == 2 && indexTitle == 1 && Char.clan != null && Char.clan.items != null)
		{
			left = new Command(mResources.SELECT, 1508);
			if (!GameCanvas.isTouchControlLargeScreen)
			{
				center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1509);
			}
		}
	}

	public void updateSS()
	{
		if (indexMenu != -1)
		{
			if (cmySK != cmtoYSK)
			{
				cmvySK = cmtoYSK - cmySK << 2;
				cmdySK += cmvySK;
				cmySK += cmdySK >> 4;
				cmdySK &= 15;
			}
			if (Math.abs(cmtoYSK - cmySK) < 15 && cmySK < 0)
			{
				cmtoYSK = 0;
			}
			if (Math.abs(cmtoYSK - cmySK) < 15 && cmySK > cmyLimSK)
			{
				cmtoYSK = cmyLimSK;
			}
		}
	}
}
