using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	private bool IsAkAttackVisualCallback()
	{
		return updatingAttackArrow != null
			? global::System.Object.ReferenceEquals(updatingAttackArrow, akVisualAttackArrow)
			: akAttackVisualOnly;
	}

		// Used by AK on tabs that are not being painted: their skill animation can never finish.
	internal bool ClearHiddenAkVisual()
	{
		if (arr != null) return false;
		indexSkill = 0;
		skillPaint = null;
		akAttackVisualOnly = false;
		eff0 = (eff1 = (eff2 = null));
		i0 = (i1 = (i2 = 0));
		return true;
	}

	private void updateSkillPaint()
	{
		if (statusMe == 14 || statusMe == 5)
		{
			return;
		}
		if (skillPaint != null && mobFocus != null && (mobFocus.status == 0 || mobFocus.status == 1 || mobFocus.hp <= 0))
		{
			if (!me)
			{
				if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) == TileMap.T_TOP)
				{
					changeStatusStand();
				}
				else
				{
					statusMe = 6;
				}
			}
			indexSkill = 0;
			skillPaint = null;
			akAttackVisualOnly = false;
			eff0 = (eff1 = (eff2 = null));
			i0 = (i1 = (i2 = 0));
			mobFocus = null;
			effPaints = null;
			arr = null;
		}
		if (skillPaint != null && arr == null && indexSkill >= skillInfoPaint1().Length)
		{
			if (!me)
			{
				if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) == TileMap.T_TOP)
				{
					changeStatusStand();
				}
				else
				{
					statusMe = 6;
				}
			}
			indexSkill = 0;
			skillPaint = null;
			akAttackVisualOnly = false;
			eff0 = (eff1 = (eff2 = null));
			i0 = (i1 = (i2 = 0));
			arr = null;
		}
		SkillInfoPaint[] array = skillInfoPaint1();
		if (array == null)
		{
			return;
		}
		if (me && myskill.template.type == 2)
		{
			if (indexSkill == array.Length - array.Length / 3 && !akAttackVisualOnly)
			{
				Service.gI().sendUseSkillMyBuff();
				saveLoadPreviousSkill();
			}
		}
		else if ((mobFocus != null || (!me && charFocus != null) || (me && charFocus != null && isMeCanAttackOtherPlayer(charFocus))) && arr == null && indexSkill == array.Length - array.Length / 3)
		{
			setAttack();
			if (me)
			{
				saveLoadPreviousSkill();
			}
		}
		if (skillPaint != null && !GameScr.IsTabVisible())
		{
			indexSkill++;
		}
	}

	public void saveLoadPreviousSkill()
	{
		if (IsAkAttackVisualCallback())
		{
			return;
		}
		if (mSystem.currentTimeMillis() - timeLastCheck <= 500)
		{
			return;
		}
		if (myskill.template.type != 1 && lastNormalSkill != null)
		{
			myskill = lastNormalSkill;
			Service.gI().selectSkill(myskill.template.id);
		}
		if (currentFireByShortcut)
		{
			if (lastNormalSkill != null)
			{
				myskill = lastNormalSkill;
				Service.gI().selectSkill(myskill.template.id);
			}
		}
		else if (GameScr.auto != 1)
		{
			lastNormalSkill = myskill;
		}
		timeLastCheck = mSystem.currentTimeMillis();
	}

	private void updateCharDeadFly()
	{
		cp1++;
		cx += (cp2 - cx) / 4;
		if (cp1 > 7)
		{
			cy += (cp3 - cy) / 4;
		}
		else
		{
			cy += cp1 - 10;
		}
		if (Res.abs(cp2 - cx) < 4 && Res.abs(cp3 - cy) < 10)
		{
			cx = cp2;
			cy = cp3;
			statusMe = 14;
			callEff(60);
			if (me)
			{
				GameScr.gI().resetButton();
			}
		}
		cf = 21;
	}

	public void setAttk()
	{
		cp1++;
		if (cdir == 1)
		{
			if ((TileMap.tileTypeAtPixel(cx + chw, cy - chh) & TileMap.T_LEFT) == TileMap.T_LEFT)
			{
				cvx = 0;
			}
		}
		else if ((TileMap.tileTypeAtPixel(cx - chw, cy - chh) & TileMap.T_RIGHT) == TileMap.T_RIGHT)
		{
			cvx = 0;
		}
		if (cy > ch && TileMap.tileTypeAt(cx, cy - ch, TileMap.T_BOTTOM))
		{
			if (!TileMap.tileTypeAt(cx, cy, TileMap.T_TOP))
			{
				statusMe = 4;
				cp1 = 0;
				cp2 = 0;
				cvy = 1;
			}
			else
			{
				cy = TileMap.tileYofPixel(cy);
			}
		}
		cx += cvx;
		cy += cvy;
		if (cy < 0)
		{
			cy = (cvy = 0);
		}
		if (cvy == 0)
		{
			if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) != TileMap.T_TOP)
			{
				statusMe = 4;
				cvx = (getSpeed() >> 1) * cdir;
				cp1 = (cp2 = 0);
			}
		}
		else if (cvy < 0)
		{
			cvy++;
			if (cvy == 0)
			{
				cvy = 1;
			}
		}
		else
		{
			if (cvy < 20 && cp1 % 5 == 0)
			{
				cvy++;
			}
			if (cvy > 3)
			{
				cvy = 3;
			}
			if ((TileMap.tileTypeAtPixel(cx, cy + 3) & TileMap.T_TOP) == TileMap.T_TOP && cy <= TileMap.tileXofPixel(cy + 3))
			{
				cvx = (cvy = 0);
				cy = TileMap.tileXofPixel(cy + 3);
			}
			if (TileMap.tileTypeAt(cx, cy, TileMap.T_WATERFLOW) && cy % TileMap.size > 8)
			{
				statusMe = 10;
				cvx = cdir << 1;
				cvy >>= 2;
				cy = TileMap.tileYofPixel(cy) + 12;
				statusMe = 11;
				return;
			}
			if (TileMap.tileTypeAt(cx, cy, TileMap.T_UNDERWATER))
			{
				statusMe = 11;
				return;
			}
		}
		if (cvx > 0)
		{
			cvx--;
		}
		else if (cvx < 0)
		{
			cvx++;
		}
	}

	private void playSound(SkillPaint skillPaint)
	{
		int num = NinjaUtil.randomNumber(3);
		float num2 = 0f;
		num2 = (me ? 0.8f : 0.4f);
		switch (nClass.classId)
		{
		case 0:
			Sound.play(Sound.MKiemGo, num2);
			break;
		case 1:
			switch (num)
			{
			case 0:
				Sound.play(Sound.MKiem, num2);
				break;
			case 1:
				Sound.play(Sound.MKiem2, num2);
				break;
			default:
				Sound.play(Sound.MKiem3, num2);
				break;
			}
			break;
		case 2:
			Sound.play(Sound.MTieu, num2);
			break;
		case 3:
			Sound.play(Sound.MKunai, num2);
			break;
		case 4:
			switch (num)
			{
			case 0:
				Sound.play(Sound.MCung, num2);
				break;
			case 1:
				Sound.play(Sound.MCung2, num2);
				break;
			default:
				Sound.play(Sound.MCung3, num2);
				break;
			}
			break;
		case 5:
			if (skillPaint.id == 41)
			{
				Sound.play(Sound.MDao2, num2);
			}
			else if (skillPaint.id == 45)
			{
				Sound.play(Sound.MDao3, num2);
			}
			else
			{
				Sound.play(Sound.MDao, num2);
			}
			break;
		case 6:
			Sound.play(Sound.MQuat, num2);
			break;
		}
	}

	public void updateSkillFall()
	{
	}

	public void updateSkillStand()
	{
		setAttk();
	}

	public void updateCharAutoJump()
	{
		cx += cvx * cdir;
		cy += cvyJump;
		cvyJump++;
		if (cp1 == 0)
		{
			cf = 7;
		}
		else
		{
			cf = 23;
		}
		if (canJumpHigh)
		{
			if (cvyJump == -3)
			{
				cf = 8;
			}
			else if (cvyJump == -2)
			{
				cf = 9;
			}
			else if (cvyJump == -1)
			{
				cf = 10;
			}
			else if (cvyJump == 0)
			{
				cf = 11;
			}
		}
		if (cvyJump == 0)
		{
			statusMe = 6;
			((MovePoint)vMovePoints.firstElement()).status = 4;
			isJump = true;
			cp1 = 0;
			cvy = 1;
		}
	}

	public void setSkillPaint(SkillPaint skillPaint, int sType)
	{
		if (me && Handle.T != null)
		{
			return;
		}
		long currentTimeMillis = mSystem.getCurrentTimeMillis();
		if (me)
		{
			if (currentTimeMillis - myskill.lastTimeUseThisSkill < myskill.coolDown)
			{
				myskill.paintCanNotUseSkill = true;
				return;
			}
			myskill.lastTimeUseThisSkill = currentTimeMillis;
			cMP -= myskill.manaUse;
			if (cMP < 0)
			{
				cMP = 0;
			}
			playSound(skillPaint);
		}
		else if (isCharInScreen(this))
		{
			playSound(skillPaint);
		}
		setAutoSkillPaint(skillPaint, sType);
	}

	public void setAutoSkillPaint(SkillPaint skillPaint, int sType)
	{
		setAutoSkillPaint(skillPaint, sType, false);
	}

	internal void setAutoSkillPaint(SkillPaint skillPaint, int sType, bool alreadyQueuedAkAttack)
	{
		akAttackVisualOnly = me && skillPaint != null && alreadyQueuedAkAttack;
		this.skillPaint = skillPaint;
		this.sType = sType;
		indexSkill = 0;
		i0 = (i1 = (i2 = (dx0 = (dx1 = (dx2 = (dy0 = (dy1 = (dy2 = 0))))))));
		eff0 = null;
		eff1 = null;
		eff2 = null;
	}

	public SkillInfoPaint[] skillInfoPaint1()
	{
		if (skillPaint == null)
		{
			return null;
		}
		if (sType == 0)
		{
			return skillPaint.skillStand;
		}
		return skillPaint.skillfly;
	}

	public void paintHead(mGraphics g, int xStart, int yStart)
	{
		Part part = GameScr.parts[head];
		Part part2 = GameScr.parts[leg];
		Part part3 = GameScr.parts[body];
		if (arrItemBody != null && arrItemBody[11] != null && arrItemBody[11].template != null && arrItemBody[11].template.part >= 0 && arrItemBody[11].template.part < GameScr.parts.Length)
		{
			part = GameScr.parts[arrItemBody[11].template.part];
		}
		if (cdir == 1)
		{
			SmallImage.drawSmallImage(g, part.pi[CharInfo[cf][0][0]].id, xStart + CharInfo[cf][0][1] + part.pi[CharInfo[cf][0][0]].dx, yStart - CharInfo[cf][0][2] + part.pi[CharInfo[cf][0][0]].dy, 0, 0);
			SmallImage.drawSmallImage(g, part2.pi[CharInfo[cf][1][0]].id, xStart + CharInfo[cf][1][1] + part2.pi[CharInfo[cf][1][0]].dx, yStart - CharInfo[cf][1][2] + part2.pi[CharInfo[cf][1][0]].dy, 0, 0);
			SmallImage.drawSmallImage(g, part3.pi[CharInfo[cf][2][0]].id, xStart + CharInfo[cf][2][1] + part3.pi[CharInfo[cf][2][0]].dx, yStart - CharInfo[cf][2][2] + part3.pi[CharInfo[cf][2][0]].dy, 0, 0);
		}
		else
		{
			SmallImage.drawSmallImage(g, part.pi[CharInfo[cf][0][0]].id, xStart - CharInfo[cf][0][1] - part.pi[CharInfo[cf][0][0]].dx, yStart - CharInfo[cf][0][2] + part.pi[CharInfo[cf][0][0]].dy, 2, 24);
			SmallImage.drawSmallImage(g, part2.pi[CharInfo[cf][1][0]].id, xStart - CharInfo[cf][1][1] - part2.pi[CharInfo[cf][1][0]].dx, yStart - CharInfo[cf][1][2] + part2.pi[CharInfo[cf][1][0]].dy, 2, 24);
			SmallImage.drawSmallImage(g, part3.pi[CharInfo[cf][2][0]].id, xStart - CharInfo[cf][2][1] - part3.pi[CharInfo[cf][2][0]].dx, yStart - CharInfo[cf][2][2] + part3.pi[CharInfo[cf][2][0]].dy, 2, 24);
		}
	}

	public void setAttack()
	{
		int num = 0;
		try
		{
			if (me && Handle.T != null)
			{
				return;
			}
			GameCanvas.debug("SetAttk", 0);
			if (me)
			{   
				num = 1;
				GameCanvas.debug("Sk1", 0);
				if (myskill.template.type == 2)
				{
					return;
				}
				if (myskill.template.id == 42 && !myskill.isCooldown())
				{
					isBlinking = true;
					timeStartBlink = mSystem.getCurrentTimeMillis();
				}
				GameCanvas.debug("Sk2", 0);
				if (skillPaint != null && (mobFocus != null || (charFocus != null && isMeCanAttackOtherPlayer(charFocus))))
				{
					int dx;
					int num2;
					if (isUseLongRangeWeapon())
					{
						dx = myskill.dx;
						num2 = myskill.dy;
					}
					else
					{
						dx = myskill.dx;
						num2 = myskill.dy;
					}
					GameCanvas.debug("Sk3", 0);
					MyVector myVector = new MyVector();
					MyVector myVector2 = new MyVector();
					if (charFocus != null)
					{
						GameCanvas.debug("Sk5", 0);
						myVector2.addElement(charFocus);
						for (int i = 0; i < GameScr.vCharInMap.size(); i++)
						{
							if (myVector.size() + myVector2.size() >= myskill.maxFight)
							{
								break;
							}
							Char obj = (Char)GameScr.vCharInMap.elementAt(i);
							if (obj.statusMe != 14 && obj.statusMe != 5 && obj.statusMe != 15 && !obj.isInvisible && !obj.Equals(charFocus) && isMeCanAttackOtherPlayer(obj) && charFocus.cx - dx <= obj.cx && obj.cx <= charFocus.cx + dx && charFocus.cy - num2 <= obj.cy && obj.cy <= charFocus.cy + num2 && ((cdir == -1 && obj.cx <= cx) || (cdir == 1 && obj.cx >= cx)))
							{
								myVector2.addElement(obj);
							}
						}
						for (int j = 0; j < GameScr.vMob.size(); j++)
						{
							if (myVector.size() + myVector2.size() >= myskill.maxFight)
							{
								break;
							}
							Mob mob = (Mob)GameScr.vMob.elementAt(j);
							if (mob.status != 1 && mob.status != 0 && charFocus.cx - dx <= mob.x && mob.x <= charFocus.cx + dx && charFocus.cy - num2 <= mob.y && mob.y <= charFocus.cy + num2 && ((cdir == -1 && mob.x <= cx) || (cdir == 1 && mob.x >= cx)))
							{
								myVector.addElement(mob);
							}
						}
					}
					else if (mobFocus != null && mobFocus.hp > 0 && mobFocus.status != 1 && mobFocus.status != 0)
					{
						GameCanvas.debug("Sk6", 0);
						myVector.addElement(mobFocus);
						for (int k = 0; k < GameScr.vMob.size(); k++)
						{
							if (myVector.size() + myVector2.size() >= myskill.maxFight)
							{
								break;
							}
							Mob mob2 = (Mob)GameScr.vMob.elementAt(k);
							if (mob2.hp > 0 && mob2.status != 1 && mob2.status != 0 && !mob2.Equals(mobFocus) && mobFocus.x - 100 <= mob2.x && mob2.x <= mobFocus.x + 100 && mobFocus.y - 50 <= mob2.y && mob2.y <= mobFocus.y + 50)
							{
								myVector.addElement(mob2);
							}
						}
						for (int l = 0; l < GameScr.vCharInMap.size(); l++)
						{
							if (myVector.size() + myVector2.size() >= myskill.maxFight)
							{
								break;
							}
							Char obj2 = (Char)GameScr.vCharInMap.elementAt(l);
							if (obj2.statusMe != 14 && obj2.statusMe != 5 && obj2.statusMe != 15 && !obj2.isInvisible && ((cTypePk >= PK_PHE1 && cTypePk <= PK_PHE3 && obj2.cTypePk >= PK_PHE1 && obj2.cTypePk <= PK_PHE3 && cTypePk != obj2.cTypePk) || obj2.cTypePk == 3 || cTypePk == 3 || (obj2.cTypePk == PK_NHOM && cTypePk == PK_NHOM) || (testCharId >= 0 && testCharId == obj2.charID) || (killCharId >= 0 && killCharId == obj2.charID)) && mobFocus.x - dx <= obj2.cx && obj2.cx <= mobFocus.x + dx && mobFocus.y - num2 <= obj2.cy && obj2.cy <= mobFocus.y + num2 && ((cdir == -1 && obj2.cx <= cx) || (cdir == 1 && obj2.cx >= cx)))
							{
								myVector2.addElement(obj2);
							}
						}
					}
					GameCanvas.debug("Sk7", 0);
					effPaints = new EffectPaint[myVector.size() + myVector2.size()];
					for (int m = 0; m < myVector.size(); m++)
					{
						effPaints[m] = new EffectPaint();
						effPaints[m].effCharPaint = GameScr.efs[skillPaint.effId - 1];
						effPaints[m].eMob = (Mob)myVector.elementAt(m);
					}
					for (int n = 0; n < myVector2.size(); n++)
					{
						effPaints[n + myVector.size()] = new EffectPaint();
						effPaints[n + myVector.size()].effCharPaint = GameScr.efs[skillPaint.effId - 1];
						effPaints[n + myVector.size()].eChar = (Char)myVector2.elementAt(n);
					}
					GameCanvas.debug("Sk8", 0);
					if (effPaints.Length > 1)
					{
						EPosition firstPos = new EPosition();
						if (effPaints[0].eMob != null)
						{
							firstPos = new EPosition(effPaints[0].eMob.x, effPaints[0].eMob.y);
						}
						else if (effPaints[0].eChar != null)
						{
							firstPos = new EPosition(effPaints[0].eChar.cx, effPaints[0].eChar.cy);
						}
						MyVector myVector3 = new MyVector();
						for (int num3 = 1; num3 < effPaints.Length; num3++)
						{
							if (effPaints[num3].eMob != null)
							{
								myVector3.addElement(new EPosition(effPaints[num3].eMob.x, effPaints[num3].eMob.y));
							}
							else if (effPaints[num3].eChar != null)
							{
								myVector3.addElement(new EPosition(effPaints[num3].eChar.cx, effPaints[num3].eChar.cy));
							}
							if (num3 > 5)
							{
								break;
							}
						}
						Lightning.addLight(myVector3, firstPos, true, getClassColor());
					}
					GameCanvas.debug("Sk9", 0);
					int type = 0;
					if (mobFocus != null)
					{
						type = 1;
					}
					else if (charFocus != null)
					{
						type = 2;
					}
					if (me && !IsAkAttackVisualCallback())
					{
						Service.gI().sendPlayerAttack(myVector, myVector2, type);
					}
					GameCanvas.debug("SkA", 0);
				}
			}
			else if (skillPaint != null && (mobFocus != null || charFocus != null))
			{
				GameCanvas.debug("SkB", 0);
				EffectCharPaint hitEff = (GameScr.efs != null && skillPaint.effId > 0 && skillPaint.effId - 1 < GameScr.efs.Length)
					? GameScr.efs[skillPaint.effId - 1]
					: null;
				if (hitEff != null && attMobs != null && attChars != null)
				{
					effPaints = new EffectPaint[attMobs.Length + attChars.Length];
					for (int num4 = 0; num4 < attMobs.Length; num4++)
					{
						effPaints[num4] = new EffectPaint();
						effPaints[num4].effCharPaint = hitEff;
						effPaints[num4].eMob = attMobs[num4];
					}
					for (int num5 = 0; num5 < attChars.Length; num5++)
					{
						effPaints[num5 + attMobs.Length] = new EffectPaint();
						effPaints[num5 + attMobs.Length].effCharPaint = hitEff;
						effPaints[num5 + attMobs.Length].eChar = attChars[num5];
					}
					attMobs = null;
					attChars = null;
				}
				else if (hitEff != null && attMobs != null)
				{
					effPaints = new EffectPaint[attMobs.Length];
					for (int num6 = 0; num6 < attMobs.Length; num6++)
					{
						effPaints[num6] = new EffectPaint();
						effPaints[num6].effCharPaint = hitEff;
						effPaints[num6].eMob = attMobs[num6];
					}
					attMobs = null;
				}
				else if (hitEff != null && attChars != null)
				{
					effPaints = new EffectPaint[attChars.Length];
					for (int num7 = 0; num7 < attChars.Length; num7++)
					{
						effPaints[num7] = new EffectPaint();
						effPaints[num7].effCharPaint = hitEff;
						effPaints[num7].eChar = attChars[num7];
					}
					attChars = null;
				}
				else
				{
					attMobs = null;
					attChars = null;
				}
				GameCanvas.debug("SkC", 0);
				if (effPaints != null && effPaints.Length > 1 && effPaints[0] != null)
				{
					
					EPosition firstPos2 = new EPosition();
					if (effPaints[0].eMob != null)
					{
						firstPos2 = new EPosition(effPaints[0].eMob.x, effPaints[0].eMob.y);
					}
					else if (effPaints[0].eChar != null)
					{
						firstPos2 = new EPosition(effPaints[0].eChar.cx, effPaints[0].eChar.cy);
					}
					
					MyVector myVector4 = new MyVector();
					for (int num8 = 1; num8 < effPaints.Length; num8++)
					{
						if (effPaints[num8].eMob != null)
						{
							myVector4.addElement(new EPosition(effPaints[num8].eMob.x, effPaints[num8].eMob.y));
						}
						else if (effPaints[num8].eChar != null)
						{
							myVector4.addElement(new EPosition(effPaints[num8].eChar.cx, effPaints[num8].eChar.cy));
						}
						if (num8 > 5)
						{
							break;
						}
					}
					
					Lightning.addLight(myVector4, firstPos2, true, getClassColor());
				}
				GameCanvas.debug("SkD", 0);
			}
			GameCanvas.debug("SkE", 0);
		}
		catch (Exception)
		{
		}
	}

	public bool isHaveWolf()
	{
		if (ID_HORSE > -1)
		{
			return false;
		}
		if (arrItemMounts != null && arrItemMounts[4] != null && arrItemMounts[4].template != null && (arrItemMounts[4].template.id == 443 || arrItemMounts[4].template.id == 523))
		{
			return true;
		}
		return false;
	}

	public bool isHaveMoto()
	{
		if (ID_HORSE > -1)
		{
			return false;
		}
		if (arrItemMounts != null && arrItemMounts[4] != null && arrItemMounts[4].template != null && (arrItemMounts[4].template.id == 485 || arrItemMounts[4].template.id == 524))
		{
			return true;
		}
		return false;
	}

	public void doInjure(int HPShow, int MPShow, bool isBoss, int idBoss)
	{
		cHP -= HPShow;
		cMP -= MPShow;
		if (!me)
		{
			cHP = cHpNew;
		}
		if (cHP < 0)
		{
			cHP = 0;
		}
		if (cHP < 1 && statusMe != 14 && statusMe != 5)
		{
			cHP = 1;
		}
		if (HPShow <= 0)
		{
			if (me)
			{
				GameScr.startFlyText(string.Empty, cx, cy - ch, 0, -2, mFont.MISS_ME);
			}
			else
			{
				GameScr.startFlyText(string.Empty, cx, cy - ch, 0, -2, mFont.PVP_MISS);
			}
		}
		else
		{
			GameScr.startFlyText("-" + HPShow, cx, cy - ch, 0, -2, me ? mFont.RED : mFont.PVP_NORMAL);
		}
		if (HPShow > 0)
		{
			isInjure = 4;
		}
		if (isBoss)
		{
			switch (idBoss)
			{
			case 114:
				ServerEffect.addServerEffect(32, cx, cy - chh, 1);
				break;
			case 115:
				ServerEffect.addServerEffect(85, cx, cy, 1);
				break;
			case 139:
				GameScr.shaking = 1;
				GameScr.count = 0;
				ServerEffect.addServerEffect(91, this, 2);
				break;
			case 144:
				ServerEffect.addServerEffect(91, this, 1);
				break;
			}
		}
		else
		{
			callEff(49);
		}
	}

	public void doInjure()
	{
		isInjure = 4;
		callEff(49);
	}

	public void startDie(short toX, short toY)
	{
		if (me)
		{
			isLockKey = true;
			for (int i = 0; i < GameScr.vCharInMap.size(); i++)
			{
				Char obj = (Char)GameScr.vCharInMap.elementAt(i);
				obj.killCharId = -9999;
			}
		}
		statusMe = 5;
		cp2 = toX;
		cp3 = toY;
		cp1 = 0;
		cHP = 0;
		testCharId = -9999;
		killCharId = -9999;
	}

	public void waitToDie(short toX, short toY)
	{
		wdx = toX;
		wdy = toY;
	}

	public void changeStatusStand()
	{
		timeBocdau = 0;
		statusMe = 1;
		timeSummon = mSystem.currentTimeMillis();
	}

	public void liveFromDead()
	{
		cHP = cMaxHP;
		cMP = cMaxMP;
		changeStatusStand();
		cp1 = (cp2 = (cp3 = 0));
		ServerEffect.addServerEffect(20, this, 2);
		GameScr.gI().center = null;
	}

	public bool doUsePotion(int type)
	{
		if (arrItemBag == null)
		{
			return false;
		}
		for (int i = 0; i < arrItemBag.Length; i++)
		{
			if (arrItemBag[i] != null && arrItemBag[i].template.type == type && arrItemBag[i].template.level <= myChar.clevel)
			{
				Service.gI().useItem(i);
				return true;
			}
		}
		return false;
	}

	public bool isLang()
	{
		if (TileMap.mapID == 1 || TileMap.mapID == 27 || TileMap.mapID == 72 || TileMap.mapID == 10 || TileMap.mapID == 17 || TileMap.mapID == 22 || TileMap.mapID == 32 || TileMap.mapID == 38 || TileMap.mapID == 43 || TileMap.mapID == 48)
		{
			return true;
		}
		return false;
	}

	public bool isMeCanAttackOtherPlayer(Char cAtt)
	{
		if (cAtt != null && cAtt.isNhanbanz())
		{
			return false;
		}
		if (cAtt == null || getMyChar().myskill == null || getMyChar().myskill.template.type == 2 || getMyChar().myskill.template.type == 3 || (getMyChar().myskill.template.type == 4 && cAtt.statusMe != 14 && cAtt.statusMe != 5))
		{
			return false;
		}
		return ((((getMyChar().cTypePk == PK_PHE4 && (cAtt.cTypePk == PK_PHE3 || cAtt.cTypePk == PK_PHE1 || cAtt.cTypePk == PK_PHE2)) || (getMyChar().cTypePk == PK_PHE3 && (cAtt.cTypePk == PK_PHE4 || cAtt.cTypePk == PK_PHE1 || cAtt.cTypePk == PK_PHE2)) || (getMyChar().cTypePk == PK_PHE1 && (cAtt.cTypePk == PK_PHE4 || cAtt.cTypePk == PK_PHE2 || cAtt.cTypePk == PK_PHE3)) || (getMyChar().cTypePk == PK_PHE2 && (cAtt.cTypePk == PK_PHE4 || cAtt.cTypePk == PK_PHE1 || cAtt.cTypePk == PK_PHE3))) && !getMyChar().isTeam(cAtt) && !isLang()) || (cAtt.cTypePk == 3 && !getMyChar().isTeam(cAtt) && !isLang()) || (getMyChar().cTypePk == 3 && !getMyChar().isTeam(cAtt) && !isLang()) || (getMyChar().cTypePk == PK_NHOM && cAtt.cTypePk == PK_NHOM && !getMyChar().isTeam(cAtt) && !isLang()) || (getMyChar().testCharId >= 0 && getMyChar().testCharId == cAtt.charID) || (getMyChar().killCharId >= 0 && getMyChar().killCharId == cAtt.charID && !isLang()) || (cAtt.killCharId >= 0 && cAtt.killCharId == getMyChar().charID && !isLang())) && cAtt.statusMe != 14 && cAtt.statusMe != 5;
	}

	public bool isTeam(Char c)
	{
		for (int i = 0; i < GameScr.vParty.size(); i++)
		{
			Party party = (Party)GameScr.vParty.elementAt(i);
			if (c.charID == party.charId)
			{
				return true;
			}
		}
		return false;
	}

	public void clearTask()
	{
		getMyChar().callEffTask(21);
		getMyChar().taskMaint = null;
		for (int i = 0; i < getMyChar().arrItemBag.Length; i++)
		{
			if (getMyChar().arrItemBag[i] != null && (getMyChar().arrItemBag[i].template.type == 25 || getMyChar().arrItemBag[i].template.type == 23 || getMyChar().arrItemBag[i].template.type == 24))
			{
				getMyChar().arrItemBag[i] = null;
			}
		}
		Npc.clearEffTask();
	}

	public static int getCT()
	{
		if (pointChienTruong >= 4000)
		{
			return 4;
		}
		if (pointChienTruong >= 1500)
		{
			return 3;
		}
		if (pointChienTruong >= 600)
		{
			return 2;
		}
		if (pointChienTruong >= 200)
		{
			return 1;
		}
		return 0;
	}
}
