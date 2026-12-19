using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void loadSkillShortcut()
	{
		Service.gI().loadRMS("KSkill");
		Service.gI().loadRMS("OSkill");
		Service.gI().loadRMS("CSkill");
	}

	public void loadSkillShortcutNhanban()
	{
		Service.gI().loadRMS("KSkill");
		Service.gI().loadRMS("OSkill");
		Service.gI().loadRMS("CSkill");
	}

	public void onOSkill(sbyte[] oSkillID)
	{
		onScreenSkill = new Skill[5];
		if (oSkillID == null)
		{
			loadDefaultOnScreenSkill();
			return;
		}
		for (int i = 0; i < oSkillID.Length; i++)
		{
			for (int j = 0; j < Char.getMyChar().vSkillFight.size(); j++)
			{
				Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(j);
				if (skill.template.id == oSkillID[i])
				{
					onScreenSkill[i] = skill;
					break;
				}
			}
		}
	}

	public void onKSkill(sbyte[] kSkillID)
	{
		keySkill = new Skill[3];
		if (kSkillID == null)
		{
			loadDefaultKeySkill();
			return;
		}
		for (int i = 0; i < kSkillID.Length; i++)
		{
			for (int j = 0; j < Char.getMyChar().vSkillFight.size(); j++)
			{
				Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(j);
				if (skill.template.id == kSkillID[i])
				{
					keySkill[i] = skill;
					break;
				}
			}
		}
	}

	public void onCSkill(sbyte[] cSkillID)
	{
		if (cSkillID == null || cSkillID.Length == 0)
		{
			if (Char.getMyChar().vSkillFight.size() > 0)
			{
				Char.getMyChar().myskill = (Skill)Char.getMyChar().vSkillFight.elementAt(0);
			}
		}
		else
		{
			for (int i = 0; i < Char.getMyChar().vSkillFight.size(); i++)
			{
				Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
				if (skill.template.id == cSkillID[0])
				{
					Char.getMyChar().myskill = skill;
					Char.getMyChar().lastNormalSkill = skill;
					break;
				}
			}
		}
		if (Char.getMyChar().myskill != null)
		{
			// Service.gI().selectSkill(Char.getMyChar().myskill.template.id);
			saveRMSCurrentSkill(Char.getMyChar().myskill.template.id);
		}
	}

	private void loadDefaultOnScreenSkill()
	{
		Out.println("LOAD DEFAULT ONSCREEN SKILL");
		for (int i = 0; i < onScreenSkill.Length && i < Char.getMyChar().vSkillFight.size(); i++)
		{
			Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
			onScreenSkill[i] = skill;
		}
		saveOnScreenSkillToRMS();
	}

	private void loadDefaultKeySkill()
	{
		Out.println("LOAD DEFAULT KEY SKILL");
		for (int i = 0; i < keySkill.Length && i < Char.getMyChar().vSkillFight.size(); i++)
		{
			Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
			keySkill[i] = skill;
		}
		saveKeySkillToRMS();
	}

	protected void doSetOnScreenSkill(SkillTemplate skillTemplate)
	{
		if (skillTemplate == null)
		{
			return;
		}
		Skill skill = Char.getMyChar().getSkill(skillTemplate);
		if (skill == null)
		{
			return;
		}
		MyVector myVector = new MyVector();
		for (int i = 0; i < 5; i++)
		{
			bool flag = false;
			if (onScreenSkill[i] == null)
			{
				flag = true;
			}
			myVector.addElement(new Command(p: new object[2]
			{
				skill,
				i + string.Empty
			}, caption: mResources.CELLS + " " + (i + 1), action: 11120));
			if (flag)
			{
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private Member curMemberSelected()
	{
		return (Member)vClan.elementAt(indexRow);
	}

	protected void doSetKeySkill(SkillTemplate skillTemplate)
	{
		if (skillTemplate == null)
		{
			return;
		}
		Skill skill = Char.getMyChar().getSkill(skillTemplate);
		if (skill == null)
		{
			return;
		}
		string[] array = ((!TField.isQwerty) ? mResources.KEY_T9 : mResources.KEY_QWERTY);
		MyVector myVector = new MyVector();
		for (int i = 0; i < 3; i++)
		{
			myVector.addElement(new Command(p: new object[2]
			{
				skill,
				i + string.Empty
			}, caption: array[i], action: 11121));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	protected void doMenusynthesis()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SYNTHESIS[0], 110002));
		myVector.addElement(new Command(mResources.SYNTHESIS[1], 1100032));
		myVector.addElement(new Command(mResources.SYNTHESIS[2], 1100033));
		myVector.addElement(new Command(mResources.Lucky_draw, 1100034));
		myVector.addElement(new Command("Đao Cung Tiêu Kiếm", 1100035));
		myVector.addElement(new Command(mResources.CONFIG, LoginScr.mgI(), 1006, null));
		GameCanvas.menu.startAt(myVector, 3);
	}

	protected void saveOnScreenSkillToRMS()
	{
		sbyte[] array = new sbyte[onScreenSkill.Length];
		for (int i = 0; i < onScreenSkill.Length; i++)
		{
			if (onScreenSkill[i] == null)
			{
				array[i] = -1;
			}
			else
			{
				array[i] = onScreenSkill[i].template.id;
			}
		}
		if (Char.getMyChar().isHumanz())
		{
			Service.gI().saveRms("OSkill", array, 0);
		}
		else
		{
			Service.gI().saveRms("OSkill", array, 1);
		}
	}

	protected void saveKeySkillToRMS()
	{
		sbyte[] array = new sbyte[keySkill.Length];
		for (int i = 0; i < keySkill.Length; i++)
		{
			if (keySkill[i] == null)
			{
				array[i] = -1;
			}
			else
			{
				array[i] = keySkill[i].template.id;
			}
		}
		if (Char.getMyChar().isHumanz())
		{
			Service.gI().saveRms("KSkill", array, 0);
		}
		else
		{
			Service.gI().saveRms("KSkill", array, 1);
		}
	}

	protected void saveRMSCurrentSkill(sbyte id)
	{
	}

	public void addSkillShortcut(Skill skill)
	{
		if (skill.template.type == 0)
		{
			return;
		}
		Out.println("ADD SKILL SHORTCUT TO SKILL " + skill.template.id);
		for (int i = 0; i < onScreenSkill.Length; i++)
		{
			if (onScreenSkill[i] == null)
			{
				onScreenSkill[i] = skill;
				break;
			}
		}
		for (int j = 0; j < keySkill.Length; j++)
		{
			if (keySkill[j] == null)
			{
				keySkill[j] = skill;
				break;
			}
		}
		if (Char.getMyChar().myskill == null)
		{
			Char.getMyChar().myskill = skill;
		}
		saveKeySkillToRMS();
		saveOnScreenSkillToRMS();
	}

	public bool testAct()
	{
		for (sbyte b = 2; b < 9; b += 2)
		{
			if (GameCanvas.keyHold[b])
			{
				return false;
			}
		}
		return true;
	}

	public bool isAttack()
	{
		if (InfoDlg.isLock || Char.getMyChar().isLockAttack || Char.isLockKey || Char.getMyChar().isBlinking)
		{
			return false;
		}
		if (Char.getMyChar().mobFocus != null && ((Char.getMyChar().mobFocus.templateId == 97 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.templateId == 98 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.templateId == 96 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.templateId == 99 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.templateId == 200 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.templateId == 199 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.templateId == 198 && Char.getMyChar().cTypePk == Char.PK_PHE3)))
		{
			return false;
		}
		if (Char.getMyChar().myskill != null && Char.getMyChar().myskill.template.type == 2 && Char.getMyChar().npcFocus == null)
		{
			if (!checkSkillValid())
			{
				return false;
			}
			return true;
		}
		if (Char.getMyChar().skillPaint != null || (Char.getMyChar().charFocus != null && Char.getMyChar().charFocus.isNhanbanz()) || (Char.getMyChar().mobFocus == null && Char.getMyChar().npcFocus == null && Char.getMyChar().charFocus == null && Char.getMyChar().itemFocus == null))
		{
			return false;
		}
		if (Char.getMyChar().mobFocus != null)
		{
			if (Char.getMyChar().myskill == null)
			{
				return false;
			}
			if (Char.getMyChar().arrItemBody[1] == null)
			{
				InfoMe.addInfo(mResources.WEAPON_FAIL);
				return false;
			}
			if (Char.getMyChar().mobFocus.hp <= 0 || Char.getMyChar().mobFocus.status == 1 || Char.getMyChar().mobFocus.status == 0 || !global::System.Object.ReferenceEquals(Mob.get_Mob(Char.getMyChar().mobFocus.mobId), Char.getMyChar().mobFocus) || Char.getMyChar().myskill.template.type == 4)
			{
				if (Char.getMyChar().myskill.template.type != 4)
				{
					Char.getMyChar().mobFocus = null;
				}
				return false;
			}
			if (!checkSkillValid())
			{
				return false;
			}
			if (Char.getMyChar().cx < Char.getMyChar().mobFocus.x)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			int num = Math.abs(Char.getMyChar().cx - Char.getMyChar().mobFocus.x);
			int num2 = Math.abs(Char.getMyChar().cy - Char.getMyChar().mobFocus.y);
			Char.getMyChar().cvx = 0;
			if (Char.getMyChar().isUseLongRangeWeapon())
			{
				if (num <= Char.getMyChar().myskill.dx && num2 <= Char.getMyChar().myskill.dy)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					return true;
				}
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().mobFocus.x, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return false;
			}
			if ((Char.getMyChar().myskill.template.id == 24 || Char.getMyChar().myskill.template.id == 40 || Char.getMyChar().myskill.template.id == 42) && num <= Char.getMyChar().myskill.dx && num2 <= Char.getMyChar().myskill.dy)
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				Char.getMyChar().cvx = 0;
				return true;
			}
			if (num <= Char.getMyChar().myskill.dx && num2 <= Char.getMyChar().myskill.dy && Char.getMyChar().cy >= Char.getMyChar().mobFocus.y - 10)
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				Char.getMyChar().cvx = 0;
				return true;
			}
			Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().mobFocus.x + Char.getMyChar().mobFocus.dir * 12, Char.getMyChar().cy);
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return false;
		}
		if (Char.getMyChar().npcFocus != null)
		{
			if (Char.getMyChar().cx < Char.getMyChar().npcFocus.cx)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			if (Char.getMyChar().cx < Char.getMyChar().npcFocus.cx)
			{
				Char.getMyChar().npcFocus.cdir = -1;
			}
			else
			{
				Char.getMyChar().npcFocus.cdir = 1;
			}
			int num3 = Math.abs(Char.getMyChar().cx - Char.getMyChar().npcFocus.cx);
			int num4 = Math.abs(Char.getMyChar().cy - Char.getMyChar().npcFocus.cy);
			if (num3 < 60 && num4 < 40)
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				if (Char.getMyChar().npcFocus.template.npcTemplateId == 13)
				{
					InfoDlg.showWait();
					Service.gI().openUIZone();
				}
				else
				{
					Service.gI().openMenu(Char.getMyChar().npcFocus.template.npcTemplateId);
					InfoDlg.showWait();
				}
			}
			else
			{
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().npcFocus.cx, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			return false;
		}
		if (Char.getMyChar().charFocus != null)
		{
			if (Char.getMyChar().cx < Char.getMyChar().charFocus.cx)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			int num5 = Math.abs(Char.getMyChar().cx - Char.getMyChar().charFocus.cx);
			int num6 = Math.abs(Char.getMyChar().cy - Char.getMyChar().charFocus.cy);
			if (Char.getMyChar().isMeCanAttackOtherPlayer(Char.getMyChar().charFocus))
			{
				if (Char.getMyChar().myskill == null)
				{
					return false;
				}
				if (Char.getMyChar().arrItemBody[1] == null)
				{
					InfoMe.addInfo(mResources.WEAPON_FAIL);
					return false;
				}
				if (!checkSkillValid())
				{
					return false;
				}
				if (Char.getMyChar().cx < Char.getMyChar().charFocus.cx)
				{
					Char.getMyChar().cdir = 1;
				}
				else
				{
					Char.getMyChar().cdir = -1;
				}
				Char.getMyChar().cvx = 0;
				if (Char.getMyChar().isUseLongRangeWeapon())
				{
					if (num5 <= Char.getMyChar().myskill.dx && num6 <= Char.getMyChar().myskill.dy)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
						return true;
					}
					Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().charFocus.cx, Char.getMyChar().cy);
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					return false;
				}
				if ((Char.getMyChar().myskill.template.id == 24 || Char.getMyChar().myskill.template.id == 40 || Char.getMyChar().myskill.template.id == 42) && num5 <= Char.getMyChar().myskill.dx && num6 <= Char.getMyChar().myskill.dy)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					Char.getMyChar().cvx = 0;
					return true;
				}
				if (num5 <= Char.getMyChar().myskill.dx && num6 <= Char.getMyChar().myskill.dy && Char.getMyChar().cy >= Char.getMyChar().charFocus.cy)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					Char.getMyChar().cvx = 0;
					return true;
				}
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().charFocus.cx + Char.getMyChar().charFocus.cdir * 12, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return false;
			}
			if (num5 < 60 && num6 < 40 && Char.getMyChar().charFocus.charID >= 0)
			{
				GameCanvas.clearKeyHold();
				if (Char.getMyChar().charFocus.statusMe != 14 && Char.getMyChar().charFocus.statusMe != 5 && TileMap.typeMap == TileMap.MAP_DAUTRUONG)
				{
					return false;
				}
				if (!isShortcut)
				{
					MyVector myVector = new MyVector();
					myVector.addElement(new Command(mResources.CHAR_ORDER[6], 110397));
					myVector.addElement(new Command(mResources.CHAR_ORDER[4], 110391));
					if ((Char.getMyChar().ctypeClan == 4 || Char.getMyChar().ctypeClan == 3 || Char.getMyChar().ctypeClan == 2) && Char.getMyChar().charFocus.cClanName.Equals(string.Empty))
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[8], 110398));
					}
					if ((Char.getMyChar().charFocus.ctypeClan == 4 || Char.getMyChar().charFocus.ctypeClan == 3 || Char.getMyChar().charFocus.ctypeClan == 2) && Char.getMyChar().cClanName.Equals(string.Empty))
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[9], 110399));
					}
					myVector.addElement(new Command(mResources.CHAR_ORDER[7], 12004, Char.getMyChar().charFocus.cName));
					if (Char.getMyChar().nClass.classId == 6)
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[11] + ": " + (Char.isAResuscitate ? mResources.OFF : mResources.ON), 1103991));
					}
					if (Char.getMyChar().charFocus.statusMe != 14 && Char.getMyChar().charFocus.statusMe != 5)
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[0], 110392));
						myVector.addElement(new Command(mResources.CHAR_ORDER[1], 110393));
						myVector.addElement(new Command(mResources.CHAR_ORDER[2], 110394));
					}
					else if (Char.getMyChar().myskill.template.type == 4)
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[5], 110395));
					}
					myVector.addElement(new Command(mResources.CHAR_ORDER[3], 110396));
					GameCanvas.menu.startAt(myVector, 3);
					GameCanvas.menu.wait = 5;
				}
				isShortcut = false;
			}
			else
			{
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().charFocus.cx, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			return false;
		}
		if (Char.getMyChar().itemFocus != null)
		{
			if (Char.getMyChar().statusMe != 1)
			{
				return false;
			}
			if (Char.getMyChar().cx < Char.getMyChar().itemFocus.x)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			int num7 = Math.abs(Char.getMyChar().cx - Char.getMyChar().itemFocus.x);
			int num8 = Math.abs(Char.getMyChar().cy - Char.getMyChar().itemFocus.y);
			if ((num7 <= 35 && num8 < 35) || (auto != 0 && num7 <= 48 && num8 <= 48))
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				Service.gI().pickItem(Char.getMyChar().itemFocus.itemMapID);
			}
			else
			{
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().itemFocus.x, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			return false;
		}
		return true;
	}

	public bool checkExistFriend(string strName)
	{
		for (int i = 0; i < vFriend.size(); i++)
		{
			Friend friend = (Friend)vFriend.elementAt(i);
			if (friend.friendName.Equals(strName))
			{
				return false;
			}
		}
		return true;
	}

	private bool checkSkillValid()
	{
		if (Char.getMyChar().myskill != null && Char.getMyChar().cMP < Char.getMyChar().myskill.manaUse)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_MP);
			return false;
		}
		if (Char.getMyChar().myskill == null || (Char.getMyChar().myskill.template.maxPoint > 0 && Char.getMyChar().myskill.point == 0))
		{
			GameCanvas.startOKDlg(mResources.SKILL_FAIL);
			return false;
		}
		if (Char.getMyChar().arrItemBody[1] == null)
		{
			GameCanvas.startOKDlg(mResources.WEAPON_EMPTY);
			return false;
		}
		return true;
	}

	private bool checkSkillValid2()
	{
		if (Char.getMyChar().myskill != null && Char.getMyChar().cMP < Char.getMyChar().myskill.manaUse)
		{
			return false;
		}
		if (Char.getMyChar().myskill == null || (Char.getMyChar().myskill.template.maxPoint > 0 && Char.getMyChar().myskill.point == 0))
		{
			return false;
		}
		if (Char.getMyChar().arrItemBody[1] == null)
		{
			return false;
		}
		return true;
	}
}
