using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void doShowFindTeamUI()
	{
		resetButton();
		isPaintFindTeam = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		Service.gI().openFindParty();
		refreshFindTeam();
	}

	public void doShowCharInMap()
	{
		resetButton();
		if (cLastFocusID > 0)
		{
			int fIdx = getFilteredCharIndex(cLastFocusID);
			indexRow = (fIdx >= 0) ? fIdx : 0;
		}
		else
		{
			indexRow = 0;
			cLastFocusID = -1;
		}
		isPaintCharInMap = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
	}

	public void doShowTeamUI()
	{
		resetButton();
		isPaintTeam = true;
		isLockKey = true;
		teamTabIndex = 0;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
		refreshTeam();
	}

	public void doShowRankedListUI()
	{
		resetButton();
		isPaintRankedList = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		left = (center = null);
		indexRow = 0;
	}

	public void doShowListUI()
	{
		resetButton();
		isPaintList = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		left = (center = null);
		indexRow = 0;
	}

	public void doShowFriendUI()
	{
		resetButton();
		isPaintFriend = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
		left = new Command(mResources.LIST, 11044);
		center = null;
		indexRow = 0;
		Service.gI().requestFriend();
	}

	public void doShowEnemiesUI()
	{
		resetButton();
		isPaintEnemies = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
		left = new Command(mResources.LIST, 14017);
		center = null;
		indexRow = 0;
		Service.gI().requestEnemies();
	}

	public void refreshFindTeam()
	{
		if (!isPaintFindTeam)
		{
			return;
		}
		left = (center = null);
		left = new Command(mResources.MENU, 11045);
		if (vPtMap.size() > 0 && indexRow >= 0 && indexRow < vPtMap.size())
		{
			Party party = (Party)vPtMap.elementAt(indexRow);
			if (party != null && !Char.getMyChar().cName.Equals(party.name))
			{
				center = new Command(mResources.SELECT, 11046);
			}
		}
	}

	public void refreshTeam()
	{
		if (!isPaintTeam)
		{
			return;
		}
		left = (center = null);
		indexRow = 0;
		if (teamTabIndex == 1)
		{
			setPartyRequestCommand();
			return;
		}
		if (vParty.size() == 0)
		{
			center = null;
			left = new Command(mResources.MENU, 11047);
			return;
		}
		Party party = (Party)vParty.firstElement();
		if (party.charId == Char.getMyChar().charID)
		{
			left = new Command(mResources.TEAMLEADER, 11070, party);
		}
		else
		{
			left = new Command(mResources.OUT_TEAM, 11071);
		}
	}

	public static void addPartyRequest(Party request)
	{
		if (request == null || request.name == null || request.name.Equals(string.Empty))
		{
			return;
		}
		if (tryAutoAcceptPartyRequest(request))
		{
			removePartyRequest(request.name);
			return;
		}
		for (int i = 0; i < vPartyRequest.size(); i++)
		{
			Party party = (Party)vPartyRequest.elementAt(i);
			if (party != null && party.name.Equals(request.name))
			{
				vPartyRequest.setElementAt(request, i);
				return;
			}
		}
		vPartyRequest.addElement(request);
		while (vPartyRequest.size() > 20)
		{
			vPartyRequest.removeElementAt(0);
		}
	}

	public static void addPartyRequest(string name)
	{
		Party request = new Party((sbyte)-1, 0, name, 0);
		addPartyRequest(request);
	}

	public static void removePartyRequest(string name)
	{
		if (name == null)
		{
			return;
		}
		for (int i = 0; i < vPartyRequest.size(); i++)
		{
			Party party = (Party)vPartyRequest.elementAt(i);
			if (party != null && party.name.Equals(name))
			{
				vPartyRequest.removeElementAt(i);
				break;
			}
		}
	}

	private static bool isMyPartyLeader()
	{
		Char me = Char.getMyChar();
		return me != null && (vParty.size() == 0 || ((Party)vParty.elementAt(0)).charId == me.charID);
	}

	private static bool tryAutoAcceptPartyRequest(Party request)
	{
		if (!isAutoAcceptPartyRequest || request == null || !isMyPartyLeader())
		{
			return false;
		}
		Char c = findCharInMap(request.name);
		int classId = request.classId;
		if (classId < 0 && c != null && c.nClass != null)
		{
			classId = c.nClass.classId;
		}
		if (autoAcceptPartyClass >= 0 && classId != autoAcceptPartyClass)
		{
			return false;
		}
		int level = request.level;
		if (level <= 0 && c != null)
		{
			level = c.clevel;
		}
		if (level <= 0)
		{
			level = autoAcceptPartyMinLevel;
		}
		if (level < autoAcceptPartyMinLevel || level > autoAcceptPartyMaxLevel)
		{
			return false;
		}
		if (autoAcceptPartySameClan)
		{
			Char me = Char.getMyChar();
			string clanName = request.clanName;
			if ((clanName == null || clanName.Equals(string.Empty)) && c != null)
			{
				clanName = c.cClanName;
			}
			if (me == null || me.cClanName == null || me.cClanName.Equals(string.Empty) || clanName == null || !clanName.Equals(me.cClanName))
			{
				return false;
			}
		}
		Service.gI().acceptPleaseParty(request.name);
		return true;
	}

	private static void autoAcceptPendingPartyRequests()
	{
		for (int i = vPartyRequest.size() - 1; i >= 0; i--)
		{
			Party request = (Party)vPartyRequest.elementAt(i);
			if (tryAutoAcceptPartyRequest(request))
			{
				vPartyRequest.removeElementAt(i);
			}
		}
	}

	public void sortList(int type)
	{
		MyVector myVector = ((type != 0) ? vEnemies : vFriend);
		for (int i = 0; i < myVector.size() - 1; i++)
		{
			Friend friend = (Friend)myVector.elementAt(i);
			for (int j = i + 1; j < myVector.size(); j++)
			{
				Friend friend2 = (Friend)myVector.elementAt(j);
				if (friend2.type > friend.type)
				{
					Friend friend3 = friend2;
					friend2 = friend;
					friend = friend3;
					myVector.setElementAt(friend, i);
					myVector.setElementAt(friend2, j);
				}
				else if (friend2.type == friend.type && friend.friendName.CompareTo(friend2.friendName) > 0)
				{
					Friend friend4 = friend2;
					friend2 = friend;
					friend = friend4;
					myVector.setElementAt(friend, i);
					myVector.setElementAt(friend2, j);
				}
			}
		}
	}

	public void sortClan()
	{
		for (int i = 0; i < vClan.size() - 1; i++)
		{
			Member member = (Member)vClan.elementAt(i);
			for (int j = i + 1; j < vClan.size(); j++)
			{
				Member member2 = (Member)vClan.elementAt(j);
				if (isViewClanMemOnline && !isSortClanByPointWeek)
				{
					if (member2.isOnline && !member.isOnline)
					{
						Member member3 = member2;
						member2 = member;
						member = member3;
						vClan.setElementAt(member, i);
						vClan.setElementAt(member2, j);
					}
					else
					{
						if (!member2.isOnline || !member.isOnline)
						{
							continue;
						}
						if (member2.type > member.type)
						{
							Member member4 = member2;
							member2 = member;
							member = member4;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else
						{
							if (member2.type != member.type)
							{
								continue;
							}
							if (member2.pointClan > member.pointClan)
							{
								Member member5 = member2;
								member2 = member;
								member = member5;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else
							{
								if (member.pointClan != member2.pointClan)
								{
									continue;
								}
								if (member2.pointClanWeek > member.pointClanWeek)
								{
									Member member6 = member2;
									member2 = member;
									member = member6;
									vClan.setElementAt(member, i);
									vClan.setElementAt(member2, j);
								}
								else if (member.pointClanWeek == member2.pointClanWeek)
								{
									if (member2.level > member.level)
									{
										Member member7 = member2;
										member2 = member;
										member = member7;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
									else if (member.level == member2.level && member.name.CompareTo(member2.name) > 0)
									{
										Member member8 = member2;
										member2 = member;
										member = member8;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
								}
							}
						}
					}
				}
				else if (isSortClanByPointWeek)
				{
					if (isViewClanMemOnline)
					{
						if (member2.isOnline && !member.isOnline)
						{
							Member member9 = member2;
							member2 = member;
							member = member9;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else
						{
							if (!member2.isOnline || !member.isOnline)
							{
								continue;
							}
							if (member2.pointClanWeek > member.pointClanWeek)
							{
								Member member10 = member2;
								member2 = member;
								member = member10;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else
							{
								if (member.pointClanWeek != member2.pointClanWeek)
								{
									continue;
								}
								if (member2.pointClan > member.pointClan)
								{
									Member member11 = member2;
									member2 = member;
									member = member11;
									vClan.setElementAt(member, i);
									vClan.setElementAt(member2, j);
								}
								else if (member.pointClan == member2.pointClan)
								{
									if (member2.type > member.type)
									{
										Member member12 = member2;
										member2 = member;
										member = member12;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
									else if (member2.type == member.type && member.level == member2.level && member.name.CompareTo(member2.name) > 0)
									{
										Member member13 = member2;
										member2 = member;
										member = member13;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
								}
							}
						}
					}
					else if (member2.pointClanWeek > member.pointClanWeek)
					{
						Member member14 = member2;
						member2 = member;
						member = member14;
						vClan.setElementAt(member, i);
						vClan.setElementAt(member2, j);
					}
					else
					{
						if (member.pointClanWeek != member2.pointClanWeek)
						{
							continue;
						}
						if (member2.pointClan > member.pointClan)
						{
							Member member15 = member2;
							member2 = member;
							member = member15;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else if (member.pointClan == member2.pointClan)
						{
							if (member2.type > member.type)
							{
								Member member16 = member2;
								member2 = member;
								member = member16;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else if (member2.type == member.type && member.level == member2.level && member.name.CompareTo(member2.name) > 0)
							{
								Member member17 = member2;
								member2 = member;
								member = member17;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
						}
					}
				}
				else if (member2.type > member.type)
				{
					Member member18 = member2;
					member2 = member;
					member = member18;
					vClan.setElementAt(member, i);
					vClan.setElementAt(member2, j);
				}
				else
				{
					if (member2.type != member.type)
					{
						continue;
					}
					if (member2.pointClan > member.pointClan)
					{
						Member member19 = member2;
						member2 = member;
						member = member19;
						vClan.setElementAt(member, i);
						vClan.setElementAt(member2, j);
					}
					else
					{
						if (member.pointClan != member2.pointClan)
						{
							continue;
						}
						if (member2.pointClanWeek > member.pointClanWeek)
						{
							Member member20 = member2;
							member2 = member;
							member = member20;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else if (member.pointClanWeek == member2.pointClanWeek)
						{
							if (member2.level > member.level)
							{
								Member member21 = member2;
								member2 = member;
								member = member21;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else if (member.level == member2.level && member.name.CompareTo(member2.name) > 0)
							{
								Member member22 = member2;
								member2 = member;
								member = member22;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
						}
					}
				}
			}
		}
	}

	public void sortSkill()
	{
		for (int i = 0; i < Char.getMyChar().vSkillFight.size() - 1; i++)
		{
			Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
			for (int j = i + 1; j < Char.getMyChar().vSkillFight.size(); j++)
			{
				Skill skill2 = (Skill)Char.getMyChar().vSkillFight.elementAt(j);
				if (skill2.template.id < skill.template.id)
				{
					Skill skill3 = skill2;
					skill2 = skill;
					skill = skill3;
					Char.getMyChar().vSkillFight.setElementAt(skill, i);
					Char.getMyChar().vSkillFight.setElementAt(skill2, j);
				}
			}
		}
	}

	private void doViewMessagebyTouch()
	{
		int num = messageType();
		if (num == -1 || isPaintPopup() || isPaintUI() || isOpenUI())
		{
			return;
		}
		if (num == 0)
		{
			if (ChatManager.gI().waitList.size() > 0)
			{
				int index = ChatManager.gI().postWaitPerson();
				ChatTab ct = (ChatTab)ChatManager.gI().chatTabs.elementAt(index);
				TinNhan.Show(ct.type, ct);
				ChatManager.gI().removeFromWaitList(ct.ownerName);
				xM[0] = (yM[0] = -1);
			}
			return;
		}
		if (num == 1)
		{
			if (ChatManager.isMessagePt)
			{
				ChatManager.gI().switchToTab(1);
			}
			else if (ChatManager.isMessageClan)
			{
				ChatManager.gI().switchToTab(3);
			}
			ChatManager.isMessagePt = false;
			ChatManager.isMessageClan = false;
			ChatTab ct2 = ChatManager.gI().getCurrentChatTab();
			TinNhan.Show(ct2.type, ct2);
			xM[1] = (yM[1] = -1);
		}
	}

	private int messageType()
	{
		int result = -1;
		if (GameCanvas.isPointerClick)
		{
			for (int i = 0; i < xM.Length; i++)
			{
				if (GameCanvas.isPointerHoldIn(xM[i], yM[i], 100, 12) && GameCanvas.isPointerJustRelease)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	private void paintNhiemVuDoiPanel(mGraphics g, int startX, ref int startY)
	{
		// Màn dọc: bỏ hẳn nút Đội & nền khung — khi có đội thì hiện trực tiếp [icon phái] Tên (cấp) xếp dọc nhỏ gọn bên trái
		if (GameCanvas.isPortraitUI())
		{
			if (vParty.size() <= 0)
			{
				return;
			}
			int py = startY;
			const int rowH = 11;
			const int maxNameW = 86;
			int maxShow = System.Math.Min(vParty.size(), 6);
			for (int i = 0; i < maxShow; i++)
			{
				Party party = (Party)vParty.elementAt(i);
				if (party == null) continue;
				int iconX = 9;
				int iconY = py + 5;
				SmallImage.drawSmallImage(g, party.iconId, iconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				bool isMe = (party.c != null && party.c == Char.getMyChar());
				mFont font = (i == 0 || isMe) ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
				string lvl = (party.c != null) ? (" (" + party.c.clevel + ")") : string.Empty;
				int lvlW = (lvl.Length > 0) ? font.getWidth(lvl) : 0;
				string drawName = trimNhiemVuDoiText(font, party.name, maxNameW - lvlW) + lvl;
				font.drawString2(g, drawName, 17, py - 1, 0, mFont.tahoma_7_grey, 5.8f);
				py += rowH;
			}
			startY = py + 2;
			return;
		}
		nvdTabIdx = 1;
		const int collapsedHeaderW = 20;
		const int expandedHeaderW = 54;
		const int headerH = 18;
		const int contentGap = 4;
		const int belowContentGap = 4;

		int panelX = 6;
		int panelY = startY + 17;
		nvdX = panelX;
		nvdY = panelY;

		int curHeaderW = nvdExpanded ? expandedHeaderW : collapsedHeaderW;
		bool headerPressed = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(panelX, panelY, curHeaderW, headerH);
		g.fillRoundRectAlpha(panelX, panelY + 1, curHeaderW, headerH, 7, 0x000000, 0.38f);
		g.fillRoundRectAlpha(panelX, panelY, curHeaderW, headerH, 7,
			headerPressed ? Paint.OBSIDIAN_CARD_ACTIVE : (nvdExpanded ? Paint.OBSIDIAN_HEADER_BG : Paint.OBSIDIAN_BG), 0.92f);
		g.setColor(nvdExpanded ? 0xCFA95B : 0x8C7955);
		g.drawRoundRect(panelX, panelY, curHeaderW, headerH, 7, 7);

		if (!nvdExpanded)
		{
			// Khi thu gọn: chỉ hiển thị gọn 1 nút nhỏ chứa icon tam giác (không hiện chữ "Đội")
			drawSoftChevron(g, panelX + curHeaderW / 2, panelY + headerH / 2, false, 0xF5D98E);
			startY = panelY + headerH - 12;
			return;
		}

		mFont.tahoma_7b_yellow.drawStringVCenter(g, "Đội", panelX + 8, panelY, headerH, mFont.LEFT);
		drawSoftChevron(g, panelX + curHeaderW - 10, panelY + headerH / 2, true, 0xF5D98E);

		// Panel Đội — bo tròn mềm mại, viền tinh tế, nền tối bán trong suốt đồng bộ Chat & X6
		int contentW = 104;
		int contentH = (vParty.size() == 0) ? 28 : (vParty.size() * 19 + ((vParty.size() < 6) ? 22 : 6));
		int contentX = panelX;
		int contentY = panelY + headerH + contentGap;

		g.fillRoundRectAlpha(contentX, contentY + 1, contentW, contentH, 10, 0x000000, 0.34f);
		g.fillRoundRectAlpha(contentX, contentY, contentW, contentH, 10, Paint.OBSIDIAN_BG, 0.82f);
		g.setColor(0x8C7852);
		g.drawRoundRect(contentX, contentY, contentW, contentH, 10, 10);

		paintNhiemVuDoiPartyContent(g, contentX + 4, contentY + 3, contentW - 8, contentH - 6);

		startY = contentY + contentH + belowContentGap - 15;
	}

	private void paintNhiemVuDoiPartyContent(mGraphics g, int x, int y, int w, int h)
	{
		g.setClip(x - 2, y - 1, w + 4, h + 2);
		if (vParty.size() == 0)
		{
			int bx = x + 1, by = y + 1, bw = w - 2, bh = h - 2;
			bool pressed = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(bx, by, bw, bh);
			g.fillRoundRectAlpha(bx, by, bw, bh, 7, pressed ? 0x573C16 : 0x3A2810, 0.94f);
			g.setColor(0xE8BC58);
			g.drawRoundRect(bx, by, bw, bh, 7, 7);
			// Centered '+' icon + label "Tạo nhóm"
			int cy = by + bh / 2;
			g.setColor(0xFFE382);
			g.fillRect(bx + 12, cy - 3, 2, 7);
			g.fillRect(bx + 10, cy - 1, 7, 2);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, "Tạo nhóm", bx + 23, by, bh, mFont.LEFT);
			g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
			return;
		}
		int rowH = 19;
		int btnH = (vParty.size() < 6) ? 18 : 0;
		int maxLine = System.Math.Max(0, (h - btnH) / rowH);
		for (int i = 0; i < vParty.size() && i < maxLine; i++)
		{
			Party party = (Party)vParty.elementAt(i);
			int rowY = y + i * rowH + 1;
			int iconX = x + 6;
			int iconY = rowY + 8;
			if (party.c != null)
			{
				mFont font = (party.c == Char.getMyChar()) ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
				string lvl = " (" + party.c.clevel + ")";
				int lvlW = font.getWidth(lvl);
				string drawName = trimNhiemVuDoiText(font, party.name, w - 18 - lvlW) + lvl;
				font.drawString2(g, drawName, x + 15, rowY - 3, 0, 6.2f);
				paintNhiemVuDoiPartyHp(g, party.c, iconX + 9, rowY + 9);
				SmallImage.drawSmallImage(g, party.iconId, iconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else
			{
				string drawName = trimNhiemVuDoiText(mFont.tahoma_7_green, party.name, w - 18);
				mFont.tahoma_7_green.drawString2(g, drawName, x + 15, rowY - 3, 0, 6.2f);
				SmallImage.drawSmallImage(g, party.iconId, iconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
		paintNhiemVuDoiPartyFlag(g, x + w, y + 2);
		if (vParty.size() < 6)
		{
			int addY = y + System.Math.Min(vParty.size(), maxLine) * rowH + 1;
			int addH = 16;
			bool addPress = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, addY, w, addH);
			g.fillRoundRectAlpha(x, addY, w, addH, 6, addPress ? 0x293347 : 0x19202E, 0.92f);
			g.setColor(0x6D7E9B);
			g.drawRoundRect(x, addY, w, addH, 6, 6);
			int cy = addY + addH / 2;
			g.setColor(0xFFE082);
			g.fillRect(x + 7, cy - 3, 2, 6);
			g.fillRect(x + 5, cy - 1, 6, 2);
			mFont.tahoma_7_white.drawStringVCenter(g, "Thêm thành viên", x + 15, addY, addH, mFont.LEFT);
		}
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
	}

	private void paintNhiemVuDoiPartyFlag(mGraphics g, int rightX, int y)
	{
		if (imgFlagKey != null)
		{
			g.drawImage(imgFlagKey, rightX - mGraphics.getImageWidth(imgFlagKey), y, 0);
		}
	}

	private void paintNhiemVuDoiPartyHp(mGraphics g, Char c, int x, int y)
	{
		const int hpW = 62;
		int hpFill = (c.cMaxHP > 0) ? (c.cHP * hpW / c.cMaxHP) : 0;
		if (c.statusMe != 5 && c.statusMe != 14 && hpFill < 2)
		{
			hpFill = 2;
		}
		else if (c.statusMe == 5 || c.statusMe == 14)
		{
			hpFill = 0;
		}
		if (hpFill > hpW)
		{
			hpFill = hpW;
		}
		g.fillRoundRectAlpha(x, y, hpW, 4, 4, 0x1A202C, 0.95f);
		if (hpFill > 0)
		{
			g.setColor(c.getClassColor());
			g.fillRoundRect(x, y, hpFill, 4, 4, 4);
		}
		g.setColor(0x3A455A);
		g.drawRoundRect(x, y, hpW, 4, 4, 4);
	}

	private string trimNhiemVuDoiText(mFont font, string text, int w)
	{
		if (font.getWidth(text) <= w) return text;
		string suffix = "...";
		int maxW = w - font.getWidth(suffix);
		while (text.Length > 0 && font.getWidth(text) > maxW)
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + suffix;
	}

	// Touch handler cho Panel Đội — gọi từ updatePointer()
	public void updatePointerNhiemVuDoi(ref bool flag)
	{
		if (!GameCanvas.isTouch || GameCanvas.isPortraitUI() || isPaintPopup() || GameCanvas.currentDialog != null) return;

		nvdTabIdx = 1;
		int curHeaderW = nvdExpanded ? 54 : 20;
		const int headerH = 18;
		const int contentGap = 4;

		int startX = nvdX;
		int startY = nvdY;

		// Header toggle pill
		if (GameCanvas.isPointerHoldIn(startX, startY, curHeaderW, headerH))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				nvdExpanded = !nvdExpanded;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			return;
		}

		if (!nvdExpanded) return;

		int contentW = 104;
		int contentH = (vParty.size() == 0) ? 28 : (vParty.size() * 19 + ((vParty.size() < 6) ? 22 : 6));
		int contentX = startX;
		int contentY = startY + headerH + contentGap;
		int paintX = contentX + 4;
		int paintY = contentY + 3;
		int paintW = contentW - 8;
		int paintH = contentH - 6;

		if (GameCanvas.isPointerHoldIn(contentX, contentY, contentW, contentH))
		{
			flag = true;
		}

		if (vParty.size() == 0)
		{
			if (GameCanvas.isPointerHoldIn(contentX, contentY, contentW, contentH) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				Service.gI().createParty();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				flag = true;
			}
		}
		else
		{
			int partyRowH = 19;
			int addBtnH = (vParty.size() < 6) ? 18 : 0;
			int maxLine = System.Math.Max(0, (paintH - addBtnH) / partyRowH);
			int addY = paintY + System.Math.Min(vParty.size(), maxLine) * partyRowH + 1;
			if (vParty.size() < 6 && GameCanvas.isPointerHoldIn(paintX, addY, paintW, 16) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (Char.getMyChar().charFocus != null && !Char.getMyChar().charFocus.isNhanbanz())
				{
					Service.gI().addParty(Char.getMyChar().charFocus.cName);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				flag = true;
			}
		}
	}

	private bool getHudCharListLayout(MyVector filtered, out int cardX, out int cardY, out int cardW, out int cardH,
		out int listX, out int listY, out int listW, out int listH, out int rowPitch)
	{
		cardW = 71; // 3/5 bề rộng 118px cũ, tương đồng 70px của X6 Tab
		rowPitch = 14;
		const int headerH = 14;
		const int pad = 3;

		int safeRight = GameCanvas.getSafeInsetRight();
		cardX = GameCanvas.isPortraitUI() ? (GameCanvas.w - cardW - 2) : (GameCanvas.w - safeRight - cardW - 4);
		int maxBottom;
		if (GameCanvas.isPortraitUI())
		{
			int bx, by, bw, bh, mx, my, mw, mh;
			getPortraitHudBarRect(out bx, out by, out bw, out bh, out mx, out my, out mw, out mh);
			cardY = my + mh + 3 + VecTime.size() * 18;
			int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
			getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);
			maxBottom = yMod - 6;
		}
		else
		{
			cardY = ((!GameCanvas.isKiemduyet) ? Info.hI : 16) + TileMap.hMiniMap + 4 + VecTime.size() * 18;
			// Điểm kịch dưới tối đa nằm trên đỉnh nút đổi mục tiêu 3 màu (yTG) 6px
			int targetTopY = (yTG > 0) ? yTG : (GameCanvas.h - 133);
			maxBottom = targetTopY - 6;
		}

		int count = (filtered != null) ? filtered.size() : 0;
		int availListH = maxBottom - (cardY + headerH + pad + 1);
		if (count <= 0 || availListH < rowPitch)
		{
			cardH = 0;
			listX = listY = listW = listH = 0;
			return false;
		}

		int maxRowsFit = System.Math.Max(1, availListH / rowPitch);
		int visRows = System.Math.Min(count, maxRowsFit);
		listH = visRows * rowPitch;
		cardH = headerH + listH + pad + 1;
		listX = cardX + pad;
		listY = cardY + headerH;
		listW = cardW - pad * 2;
		return true;
	}

	private void paintHudCharList(mGraphics g)
	{
		if (!nhanvat || isPaintPopup() || (GameCanvas.menu != null && GameCanvas.menu.showMenu)
			|| (GameCanvas.isPortraitUI() && isMenuCustomOpen)
			|| FeaturePanel.isShow || GameCanvas.currentDialog != null || global::TouchKeyLayout.IsEditing)
		{
			return;
		}
		MyVector filtered = getFilteredCharsInMap();
		int count = filtered.size();
		if (count <= 0) return;

		int cardX, cardY, cardW, cardH, listX, listY, listW, listH, rowPitch;
		if (!getHudCharListLayout(filtered, out cardX, out cardY, out cardW, out cardH,
			out listX, out listY, out listW, out listH, out rowPitch))
		{
			return;
		}

		resetTranslate(g);

		// Vẽ đường chỉ hướng tới nhân vật đang focus (so sánh bằng charID chuẩn) trước khi setClip
		Char myChar = Char.getMyChar();
		int focusedId = (myChar != null && myChar.charFocus != null) ? myChar.charFocus.charID : -1;
		if (myChar != null && myChar.charFocus != null && focusedId != -1)
		{
			for (int k = 0; k < count; k++)
			{
				Char fc = (Char)filtered.elementAt(k);
				if (fc != null && fc.charID == focusedId)
				{
					g.setColor(0xF5C842);
					g.drawLine(myChar.cx - cmx, myChar.cy - cmy + 1, fc.cx - cmx, fc.cy - cmy);
					break;
				}
			}
		}

		// Khung bảng xanh đen obsidian + bo góc + viền vàng đồng chuẩn X6 Tab
		g.fillRoundRectAlpha(cardX, cardY + 1, cardW, cardH, 7, 0x000000, 0.46f);
		g.fillRoundRectAlpha(cardX, cardY, cardW, cardH, 7, Paint.OBSIDIAN_BG, 0.93f);
		g.fillRoundRectAlpha(cardX + 1, cardY + 1, cardW - 2, 13, 6, Paint.OBSIDIAN_HEADER_BG, 0.78f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(cardX, cardY, cardW, cardH, 7, 7);

		string headerStr = "Trong khu (" + count + ")";
		if (mFont.tahoma_7_yellow.getWidth(headerStr) > cardW - 6)
		{
			headerStr = "Khu (" + count + ")";
		}
		mFont.tahoma_7_yellow.drawStringVCenter2(g, headerStr, cardX + cardW / 2, cardY + 1, 13, mFont.CENTER, 5.9f);

		if (hudCharScroll == null) hudCharScroll = new Scroll();
		hudCharScroll.suppressScrollbar = true;
		hudCharScroll.setStyle(count, rowPitch, listX, listY, listW, listH, true, 1);
		hudCharScroll.setClip(g, listX, listY, listW, listH);

		bool needScrollBar = (count * rowPitch > listH);
		int pillW = needScrollBar ? (listW - 3) : listW;
		const int pillH = 12;

		for (int i = 0; i < count; i++)
		{
			Char c = (Char)filtered.elementAt(i);
			if (c == null) continue;
			int ry = listY + i * rowPitch + 1;
			if (ry + pillH < listY + hudCharScroll.cmy - 2 || ry > listY + hudCharScroll.cmy + listH + 2)
			{
				continue;
			}

			bool isFocused = (myChar != null && myChar.charFocus != null && myChar.charFocus.charID == c.charID);
			if (isFocused)
			{
				g.fillRoundRectAlpha(listX, ry, pillW, pillH, 4, 0x2E2312, 0.96f);
				g.setColor(0xFAD161);
				g.drawRoundRect(listX, ry, pillW, pillH, 4, 4);
			}
			else
			{
				g.fillRoundRectAlpha(listX, ry, pillW, pillH, 4, 0x181E2C, 0.88f);
				g.setColor(c.getClassColor());
				g.fillRect(listX + 2, ry + 3, 2, pillH - 6);
				g.setColor(0x525F78);
				g.drawRoundRect(listX, ry, pillW, pillH, 4, 4);
			}

			string rawName = c.cName ?? string.Empty;
			string lvTag = " [" + c.clevel + "]";
			mFont rowFont = isFocused ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
			string displayLine = trimNhiemVuDoiText(rowFont, rawName, System.Math.Max(16, pillW - 8 - rowFont.getWidth(lvTag) + 10)) + lvTag;
			if (rowFont.getWidth(displayLine) > pillW + 6)
			{
				displayLine = trimNhiemVuDoiText(rowFont, rawName, System.Math.Max(14, pillW - 10));
			}
			int textX = isFocused ? (listX + 3) : (listX + 6);
			rowFont.drawStringVCenter2(g, displayLine, textX, ry, pillH, 0, 5.6f);
		}

		resetTranslate(g);
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

		if (needScrollBar && hudCharScroll.cmyLim > 0)
		{
			int barTrackH = listH - 2;
			int thumbH = System.Math.Max(8, barTrackH * listH / (count * rowPitch));
			int thumbY = listY + 1 + (barTrackH - thumbH) * System.Math.Max(0, System.Math.Min(hudCharScroll.cmy, hudCharScroll.cmyLim)) / hudCharScroll.cmyLim;
			g.fillRoundRectAlpha(cardX + cardW - 3, thumbY, 2, thumbH, 2, 0xD9B368, 0.80f);
		}
	}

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
		hudCharScroll.setStyle(filtered.size(), rowPitch, listX, listY, listW, listH, true, 1);

		bool pointerInside = GameCanvas.isPointerHoldIn(cardX, cardY, cardW, cardH);
		ScrollResult sr = hudCharScroll.updateKey();
		if (pointerInside || sr.isDowning || sr.isFinish)
		{
			flag = true;
			if (sr.isFinish && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease
				&& sr.selected >= 0 && sr.selected < filtered.size())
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
		if (IsRootTab())
		{
			try
			{
				global::Functions.Auto.Handle.Abort();
			}
			catch (Exception)
			{
			}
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
