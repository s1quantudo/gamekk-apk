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
		if (request == null || !isMyPartyLeader())
		{
			return false;
		}
		if (global::Functions.Auto.Handle.IsSavedMemberPartyRequest(request.name))
		{
			Service.gI().acceptPleaseParty(request.name);
			return true;
		}
		if (!isAutoAcceptPartyRequest)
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

		// Panel Đội — bo tròn mềm mại, viền tinh tế, nền tối bán trong suốt đồng bộ Chat & nút Tab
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
		cardW = 71; // 3/5 bề rộng 118px cũ, tương đồng 70px của nút Tab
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
		if (shouldShowFlySwordLockBtn())
		{
			int fbx, fby, fbw, fbh;
			getFlySwordLockBtnRect(out fbx, out fby, out fbw, out fbh);
			int minCardY = fby + fbh + 4;
			if (cardY < minCardY)
			{
				cardY = minCardY;
			}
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

		// Khung bảng xanh đen obsidian làm mờ nền 70% để thoáng màn hình
		g.fillRoundRectAlpha(cardX, cardY + 1, cardW, cardH, 7, 0x000000, 0.14f);
		g.fillRoundRectAlpha(cardX, cardY, cardW, cardH, 7, Paint.OBSIDIAN_BG, 0.28f);
		g.fillRoundRectAlpha(cardX + 1, cardY + 1, cardW - 2, 13, 6, Paint.OBSIDIAN_HEADER_BG, 0.24f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER, 0.36f);
		g.drawRoundRect(cardX, cardY, cardW, cardH, 7, 7);

		string headerStr = "Trong khu (" + count + ")";
		if (mFont.tahoma_7_yellow.getWidth(headerStr) > cardW - 6)
		{
			headerStr = "Khu (" + count + ")";
		}
		mFont.tahoma_7_yellow.drawStringVCenter2(g, headerStr, cardX + cardW / 2, cardY + 1, 13, mFont.CENTER, mFont.tahoma_7_grey, 5.9f);

		if (hudCharScroll == null) hudCharScroll = new Scroll();
		hudCharScroll.suppressScrollbar = true;
		hudCharScroll.setStyle(count, rowPitch, cardX, listY, cardW, listH, true, 1);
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
				g.fillRoundRectAlpha(listX, ry, pillW, pillH, 4, 0x2E2312, 0.38f);
				g.setColor(0xFAD161, 0.72f);
				g.drawRoundRect(listX, ry, pillW, pillH, 4, 4);
			}
			else
			{
				g.fillRoundRectAlpha(listX, ry, pillW, pillH, 4, 0x181E2C, 0.26f);
				g.setColor(c.getClassColor(), 0.78f);
				g.fillRect(listX + 2, ry + 3, 2, pillH - 6);
				g.setColor(0x525F78, 0.30f);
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
			rowFont.drawStringVCenter2(g, displayLine, textX, ry, pillH, 0, mFont.tahoma_7_grey, 5.6f);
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
}
