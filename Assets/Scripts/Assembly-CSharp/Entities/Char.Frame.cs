using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	public virtual void update()
	{
		updateFrameName();
		updateFrameRank();
		updateFrameSuSan();
		cX0 = cx;
		cY0 = cy;
		if (arrItemBody != null && arrItemBody[10] == null && mobMe != null)
		{
			mobMe = null;
		}
		if (ID_Bien_Hinh > -1)
		{
			fBienhinh = (fBienhinh + 1) % 10;
		}
		if (ID_MAT_NA > -1)
		{
			fMatNa = (fMatNa + 1) % 10;
		}
		if (ID_WEA_PONE > -1)
		{
			fWeapone = (fWeapone + 1) % 10;
		}
		if (ID_LEG > -1)
		{
			fLeg = (fLeg + 1) % 10;
		}
		if (ID_Body > -1)
		{
			fBody = (fBody + 1) % 10;
		}
		if (ID_HAIR > -1)
		{
			fHair = (fHair + 1) % 10;
		}
		if (ID_PP > -1)
		{
			fPP = (fPP + 1) % 10;
		}
		updatefHorseui();
		update_No();
		sendMove();
		if (mobMe != null)
		{
			updateMobMe();
		}
		if (mobVithu != null)
		{
			updateNew_MobVithu();
		}
		isEffBatTu = false;
		if (resultTest > 0 && GameCanvas.gameTick % 2 == 0)
		{
			resultTest--;
			if (resultTest == 30 || resultTest == 60)
			{
				resultTest = 0;
			}
		}
		updateSkillPaint();
		if (mobMe != null)
		{
			mobMe.update();
		}
		if (mobVithu != null)
		{
			mobVithu.update();
		}
		Arrow skillArrow = arr;
		if (skillArrow != null)
		{
			updatingAttackArrow = skillArrow;
			try
			{
				skillArrow.update();
			}
			finally
			{
				updatingAttackArrow = null;
				if (global::System.Object.ReferenceEquals(akVisualAttackArrow, skillArrow) &&
					!global::System.Object.ReferenceEquals(arr, skillArrow))
				{
					akVisualAttackArrow = null;
				}
			}
		}
		else
		{
			akVisualAttackArrow = null;
		}
		if (arrItemMounts[4] != null && arrItemMounts[4].options != null)
		{
			for (int i = 0; i < arrItemMounts[4].options.size(); i++)
			{
				ItemOption itemOption = (ItemOption)arrItemMounts[4].options.elementAt(i);
				if (itemOption.optionTemplate.id == 66)
				{
					vitaWolf = itemOption.param;
				}
			}
		}
		if (isWolf && vitaWolf < 500)
		{
			isWolf = false;
		}
		if (isWolf)
		{
			updateEffwolfMove();
			for (int j = 0; j < vDomsang.size(); j++)
			{
				Domsang domsang = (Domsang)vDomsang.elementAt(j);
				domsang.update();
				if (domsang.frame >= 6)
				{
					vDomsang.removeElementAt(j);
				}
			}
		}
		else if (isMoto)
		{
			updateEffmotoMove();
			for (int k = 0; k < vDomsang.size(); k++)
			{
				Domsang domsang2 = (Domsang)vDomsang.elementAt(k);
				domsang2.update();
				if (domsang2.frame >= 6)
				{
					vDomsang.removeElementAt(k);
				}
			}
		}
		else
		{
			for (int l = 0; l < vDomsang.size(); l++)
			{
				Domsang domsang3 = (Domsang)vDomsang.elementAt(l);
				domsang3.update();
				if (domsang3.frame >= 6)
				{
					vDomsang.removeElementAt(l);
				}
			}
		}
		if (me && Handle.T == null && isAHP && cHP < cMaxHP * aHpValue / 100 && mSystem.currentTimeMillis() - lastUseHP > 5000 && statusMe != 14 && statusMe != 5 && cHP > 0)
		{
			if (vEff.size() == 0)
			{
				for (int m = 0; m < arrItemBag.Length; m++)
				{
					Item item = arrItemBag[m];
					if (item != null && item.template.type == 16 && item.template.level <= clevel)
					{
						GameScr.gI().doUseHP();
						lastUseHP = mSystem.currentTimeMillis();
						break;
					}
				}
			}
			else
			{
				for (int n = 0; n < vEff.size(); n++)
				{
					Effect effect = (Effect)getMyChar().vEff.elementAt(n);
					if (effect.template.type == 17)
					{
						break;
					}
					if (n == vEff.size() - 1)
					{
						GameScr.gI().doUseHP();
						lastUseHP = mSystem.currentTimeMillis();
					}
				}
			}
		}
		if (me && Handle.T == null && isAFood && GameCanvas.gameTick % 10 == 0 && statusMe != 14 && statusMe != 5 && cHP > 0)
		{
			if (vEff.size() == 0)
			{
				for (int num = 0; num < arrItemBag.Length; num++)
				{
					Item item2 = arrItemBag[num];
					if (item2 != null && item2.template.type == 18 && item2.template.level == aFoodValue)
					{
						Service.gI().useItem(num);
						break;
					}
				}
			}
			else
			{
				for (int num2 = 0; num2 < vEff.size(); num2++)
				{
					Effect effect2 = (Effect)getMyChar().vEff.elementAt(num2);
					if (effect2.template.type == 0)
					{
						break;
					}
					if (num2 != vEff.size() - 1)
					{
						continue;
					}
					int fallbackFoodIdx = -1;
					for (int num3 = 0; num3 < arrItemBag.Length; num3++)
					{
						Item item3 = arrItemBag[num3];
						if (item3 != null && item3.template.type == 18)
						{
							if (item3.template.level == aFoodValue)
							{
								fallbackFoodIdx = num3;
								break;
							}
							if (fallbackFoodIdx == -1 && item3.template.level <= clevel)
							{
								fallbackFoodIdx = num3;
							}
						}
					}
					if (fallbackFoodIdx >= 0)
					{
						Service.gI().useItem(fallbackFoodIdx);
					}
				}
			}
		}
		if (me && (isABuff || GameScr.isAutoManaShield || GameScr.isAutoBurnAndHide || GameScr.isAutoClone) && getMyChar().statusMe != 14 && getMyChar().statusMe != 5 && cHP > 0 && mSystem.currentTimeMillis() - lastTimeUseSkill > 500)
		{
			for (int num4 = 0; num4 < vSkill.size(); num4++)
			{
				Skill skill = (Skill)vSkill.elementAt(num4);
				if (skill == null || skill.isCooldown() || cMP < skill.manaUse)
				{
					continue;
				}
				bool flag = false;
				if (isABuff && skill.template.type == 2 && (skill.template.id < 67 || skill.template.id > 72) && skill.template.id != 6 && skill.template.id != 15 && skill.template.id != 31)
				{
					flag = true;
				}
				else if (GameScr.isAutoManaShield && skill.template.id == 31)
				{
					flag = true;
				}
				else if (GameScr.isAutoBurnAndHide && (skill.template.id == 15 || skill.template.id == 6))
				{
					flag = true;
				}
				else if (GameScr.isAutoClone && skill.template.id >= 67 && skill.template.id <= 72 && isHuman)
				{
					bool hasClone = false;
					for (int i = 0; i < GameScr.vCharInMap.size(); i++)
					{
						Char c = (Char)GameScr.vCharInMap.elementAt(i);
						// Kiểm tra nếu không phải người thật và có cùng tên với chủ nhân
						if (c != null && !c.isHuman && c.cName.Equals(cName))
						{
							hasClone = true;
							break;
						}
					}
					if (!hasClone)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					continue;
				}
				bool flag3 = false;
				int num5 = (int)(mSystem.currentTimeMillis() / 1000);
				for (int num6 = 0; num6 < vEff.size(); num6++)
				{
					Effect effect3 = (Effect)vEff.elementAt(num6);
					if (effect3 != null && effect3.template.iconId == skill.template.iconId)
					{
						if (effect3.timeLenght - (num5 - effect3.timeStart) >= 2)
						{
							flag3 = true;
							break;
						}
					}
				}
				if (skill.template.id == 15 && cHP >= cMaxHP * aHpValue / 100)
				{
					flag3 = true;
				}
				if (!flag3)
				{
					Skill prevSkill = myskill;
					Service.gI().selectSkill(skill.template.id);
					Service.gI().sendUseSkillMyBuff();
					skill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
					skill.paintCanNotUseSkill = true;
					if (GameScr.IsTabVisible() && Handle.T == null && !Auto.Actions.HideSkill && GameScr.sks != null && skill.template.id >= 0 && skill.template.id < GameScr.sks.Length && GameScr.sks[skill.template.id] != null)
					{
						setAutoSkillPaint(GameScr.sks[skill.template.id], ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) != TileMap.T_TOP) ? 1 : 0);
					}
					if (prevSkill != null && prevSkill.template != null && prevSkill.template.id != skill.template.id)
					{
						Service.gI().selectSkill(prevSkill.template.id);
					}
					lastTimeUseSkill = mSystem.currentTimeMillis();
					break;
				}
			}
		}
		if (me && Handle.T == null && isAMP && cMP < cMaxMP * aMpValue / 100 && GameCanvas.gameTick % 4 == 0 && statusMe != 14 && statusMe != 5 && cHP > 0)
		{
			GameScr.gI().doUseMP();
		}
		if (me && isAResuscitate && nClass.classId == 6 && aCID > 0 && getMyChar().statusMe != 14 && getMyChar().statusMe != 5)
		{
			Char obj = GameScr.findCharInMap(aCID);
			if (obj != null && (obj.cHP <= 0 || obj.statusMe == 14 || obj.statusMe == 5 || isAFocusDie))
			{
				for (int num6 = 0; num6 < vSkill.size(); num6++)
				{
					Skill skill2 = (Skill)getMyChar().vSkill.elementAt(num6);
					if (skill2 != null && skill2.template.type == 4)
					{
						if (Res.abs(cx - obj.cx) < skill2.dx && Res.abs(cy - obj.cy) < skill2.dy)
						{
							getMyChar().myskill = skill2;
							GameScr.gI().doRescuedOtherChar(aCID);
							isAFocusDie = false;
							saveLoadPreviousSkill();
						}
						else
						{
							InfoMe.addInfo(mResources.LIVE_TEXT, 20, mFont.tahoma_7_white);
						}
						break;
					}
				}
			}
		}
		if (cHP > 0)
		{
			for (int num7 = 0; num7 < vEff.size(); num7++)
			{
				Effect effect4 = (Effect)vEff.elementAt(num7);
				if (effect4.template.type == 0 || effect4.template.type == 12)
				{
					if (GameCanvas.isEff1)
					{
						cHP += effect4.param;
						cMP += effect4.param;
					}
				}
				else if (effect4.template.type == 4 || effect4.template.type == 17)
				{
					if (GameCanvas.isEff1)
					{
						cHP += effect4.param;
					}
				}
				else if (effect4.template.type == 13)
				{
					if (GameCanvas.isEff1)
					{
						cHP -= cMaxHP * 3 / 100;
						if (cHP < 1)
						{
							cHP = 1;
						}
					}
				}
				else if (effect4.template.type == 7)
				{
					isEffBatTu = true;
				}
				else if (effect4.template.type == 1)
				{
					cHP += autoUpHp;
				}
			}
			if (isEffBatTu)
			{
				count++;
			}
			else
			{
				count = 0;
			}
			if (eff5BuffHp > 0 && GameCanvas.isEff2)
			{
				cHP += eff5BuffHp;
			}
			if (eff5BuffMp > 0 && GameCanvas.isEff2)
			{
				cMP += eff5BuffMp;
			}
			if (cHP > cMaxHP)
			{
				cHP = cMaxHP;
			}
			if (cMP > cMaxMP)
			{
				cMP = cMaxMP;
			}
		}
		if (cmtoChar)
		{
			GameScr.cmtoX = cx - GameScr.gW2 + GameScr.gW6 * cdir;
			GameScr.cmtoY = cy - GameScr.gH23;
		}
		tick = (tick + 1) % 100;
		if (me)
		{
			if (charFocus != null && !GameScr.vCharInMap.contains(charFocus))
			{
				charFocus = null;
			}
			if (cx < 10)
			{
				cvx = 0;
				cx = 10;
			}
			else if (cx > TileMap.pxw - 10)
			{
				cx = TileMap.pxw - 10;
				cvx = 0;
			}
			if (!ischangingMap && isInWaypoint())
			{
				Service.gI().charMove("--1:", cx, cy);
				cxSend = cx;
				cySend = cy;
				isSendMove = false;
				timeSendmove = mSystem.currentTimeMillis();
				Service.gI().requestChangeMap();
				isLockKey = true;
				ischangingMap = true;
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return;
			}
			if (isBlinking)
			{
				isBlinking = mSystem.currentTimeMillis() - timeStartBlink < 2000;
			}
			else if (statusMe != 4 && (Res.abs(cx - cxSend) >= 90 || Res.abs(cy - cySend) >= 90) && cy - cySend > 0)
			{
			}
			if (isLockMove)
			{
				currentMovePoint = null;
			}
			if (currentMovePoint != null && (statusMe == 1 || statusMe == 2))
			{
				statusMe = 2;
				if (cx - currentMovePoint.xEnd > 0)
				{
					cdir = -1;
					if (cx - currentMovePoint.xEnd <= 10)
					{
						currentMovePoint = null;
					}
				}
				else
				{
					cdir = 1;
					if (cx - currentMovePoint.xEnd >= -10)
					{
						currentMovePoint = null;
					}
				}
				if (currentMovePoint != null)
				{
					cvx = getSpeed() * cdir;
					cvy = 0;
				}
			}
			searchFocus();
			if (statusMe == 1 || statusMe == 6)
			{
				if (mSystem.currentTimeMillis() - currMove > 500 && isLastMove)
				{
					isSendMove = true;
					isLastMove = false;
					currMove = mSystem.currentTimeMillis();
				}
			}
			else
			{
				currMove = mSystem.currentTimeMillis();
				isLastMove = true;
			}
		}
		else
		{
			if (GameCanvas.gameTick % 20 == 0 && charID >= 0)
			{
				for (int num8 = 0; num8 < GameScr.vCharInMap.size(); num8++)
				{
					Char obj2 = null;
					try
					{
						obj2 = (Char)GameScr.vCharInMap.elementAt(num8);
					}
					catch (Exception)
					{
					}
					if (obj2 == null || obj2.Equals(this))
					{
					}
				}
			}
			if (statusMe == 1 || statusMe == 6)
			{
				bool flag2 = false;
				if (currentMovePoint != null)
				{
					if (abs(currentMovePoint.xEnd - cx) < 4 && abs(currentMovePoint.yEnd - cy) < 4)
					{
						cx = currentMovePoint.xEnd;
						cy = currentMovePoint.yEnd;
						currentMovePoint = null;
						if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) == TileMap.T_TOP)
						{
							changeStatusStand();
							GameCanvas.gI().startDust(-1, cx - -8, cy);
							GameCanvas.gI().startDust(1, cx - 8, cy);
						}
						else if (isSwordFlying)
						{
							statusMe = 6;
							cf = 0;
							cvy = 0;
						}
						else
						{
							statusMe = 4;
							cvy = 0;
						}
						flag2 = true;
					}
					else if (cy == currentMovePoint.yEnd)
					{
						if (cx != currentMovePoint.xEnd)
						{
							cx = (cx + currentMovePoint.xEnd) / 2;
							cf = GameCanvas.gameTick % 5 + 2;
						}
					}
					else if (cy < currentMovePoint.yEnd)
					{
						cf = 12;
						cx = (cx + currentMovePoint.xEnd) / 2;
						if (cvy < 0)
						{
							cvy = 0;
						}
						cy += cvy;
						if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) == TileMap.T_TOP)
						{
							GameCanvas.gI().startDust(-1, cx - -8, cy);
							GameCanvas.gI().startDust(1, cx - 8, cy);
						}
						cvy++;
						if (cvy > 16)
						{
							cy = (cy + currentMovePoint.yEnd) / 2;
						}
					}
					else
					{
						cf = 7;
						cx = (cx + currentMovePoint.xEnd) / 2;
						cy = (cy + currentMovePoint.yEnd) / 2;
					}
				}
				else
				{
					flag2 = true;
				}
				if (flag2 && vMovePoints.size() > 0)
				{
					if (vMovePoints.size() > 5)
					{
						currentMovePoint = (MovePoint)vMovePoints.lastElement();
						vMovePoints.removeElementAt(0);
						cx = currentMovePoint.xEnd;
						cy = currentMovePoint.yEnd;
						vMovePoints.removeAllElements();
						statusMe = 6;
						currentMovePoint = null;
						return;
					}
					currentMovePoint = (MovePoint)vMovePoints.firstElement();
					vMovePoints.removeElementAt(0);
					if (currentMovePoint.status == 2)
					{
						statusMe = 2;
						if (cx - currentMovePoint.xEnd > 0)
						{
							cdir = -1;
						}
						else if (cx - currentMovePoint.xEnd < 0)
						{
							cdir = 1;
						}
						cvx = 5 * cdir;
						cvy = 0;
					}
					else if (currentMovePoint.status == 3)
					{
						statusMe = 3;
						GameCanvas.gI().startDust(-1, cx - -8, cy);
						GameCanvas.gI().startDust(1, cx - 8, cy);
						if (cx - currentMovePoint.xEnd > 0)
						{
							cdir = -1;
						}
						else if (cx - currentMovePoint.xEnd < 0)
						{
							cdir = 1;
						}
						cvx = abs(cx - currentMovePoint.xEnd) / 9 * cdir;
						cvy = -10;
					}
					else if (currentMovePoint.status == 4)
					{
						statusMe = 4;
						if (cx - currentMovePoint.xEnd > 0)
						{
							cdir = -1;
						}
						else if (cx - currentMovePoint.xEnd < 0)
						{
							cdir = 1;
						}
						cvx = abs(cx - currentMovePoint.xEnd) / 9 * cdir;
						cvy = 0;
					}
					else
					{
						cx = currentMovePoint.xEnd;
						cy = currentMovePoint.yEnd;
						currentMovePoint = null;
					}
				}
				if (statusMe == 6)
				{
					if (cf >= 8 && cf <= 11)
					{
						cf++;
						cp1++;
						if (cf > 11)
						{
							cf = 8;
						}
						if (cp1 > 5)
						{
							cf = 0;
						}
					}
					if (cf <= 1)
					{
						cp1++;
						if (cp1 > 6)
						{
							cf = 0;
						}
						else
						{
							cf = 1;
						}
						if (cp1 > 10)
						{
							cp1 = 0;
						}
					}
				}
				lcx = cx;
				lcy = cy;
				if (mSystem.currentTimeMillis() - timeSummon > 7000)
				{
					if (GameScr.isHideMount)
					{
						isWolf = false;
						isMoto = false;
						isNewMount = false;
						isMotoBehind = false;
					}
					else
					{
						if (!isWolf && isHaveWolf() && vitaWolf >= 500)
						{
							isWolf = true;
							ServerEffect.addServerEffect(60, this, 1);
						}
						if (isMoto && isHaveMoto())
						{
							isMoto = false;
							isMotoBehind = true;
						}
					}
				}
			}
		}
		if (isInjure > 0)
		{
			cf = 21;
			isInjure--;
		}
		else if (isSwordFlying)
		{
			isBocdau = false;
			timeBocdau = 0;
			updateSwordFlightPhysics();
		}
		else
		{
			switch (statusMe)
			{
			case 1:
				isBocdau = false;
				timeBocdau = 0;
				if (isWolf)
				{
					if (cdir == 1)
					{
						EffdefautX = cx + 21 + 4;
						EffdefautY = cy - 15;
					}
					else
					{
						EffdefautX = cx - 24 - 4;
						EffdefautY = cy - 15;
					}
				}
				updateCharStand();
				break;
			case 2:
				if (isMoto)
				{
					timeBocdau++;
					if (arrItemMounts[4].template.id == 485 && arrItemMounts[4].sys >= 4)
					{
						isBocdau = true;
					}
					if (timeBocdau > 20)
					{
						isBocdau = false;
					}
				}
				if (isWolf)
				{
					if (cdir == 1)
					{
						if (idWolfW[tickWolf] == 1737)
						{
							EffdefautX = cx + 21 + 4;
							EffdefautY = cy - 19;
						}
						else
						{
							EffdefautX = cx + 21 + 4;
							EffdefautY = cy - 16;
						}
					}
					else if (idWolfW[tickWolf] == 1737)
					{
						EffdefautX = cx - 24 - 4;
						EffdefautY = cy - 19;
					}
					else
					{
						EffdefautX = cx - 24 - 4;
						EffdefautY = cy - 16;
					}
				}
				else if (isMoto)
				{
					if (cdir == 1)
					{
						EffdefautX = cx + 15;
						EffdefautX1 = cx - 25;
						EffdefautY = cy;
						EffdefautY1 = cy;
					}
					else
					{
						EffdefautX = cx - 18;
						EffdefautX1 = cx + 25;
						EffdefautY = cy;
						EffdefautY1 = cy;
					}
				}
				updateCharRun();
				break;
			case 3:
				isBocdau = false;
				timeBocdau = 0;
				if (isWolf)
				{
					if (cdir == 1)
					{
						EffdefautX = cx + 21 + 4;
						EffdefautY = cy - 30;
					}
					else
					{
						EffdefautX = cx - 23 - 4;
						EffdefautY = cy - 30;
					}
				}
				updateCharJump();
				break;
			case 4:
				isBocdau = false;
				timeBocdau = 0;
				if (isWolf)
				{
					if (cdir == 1)
					{
						EffdefautX = cx + 21 + 4;
						EffdefautY = cy - 19;
					}
					else
					{
						EffdefautX = cx - 24;
						EffdefautY = cy - 20;
					}
				}
				updateCharFall();
				break;
			case 5:
				isBocdau = false;
				timeBocdau = 0;
				updateCharDeadFly();
				break;
			case 9:
				isBocdau = false;
				timeBocdau = 0;
				updateCharAutoJump();
				break;
			case 10:
				isBocdau = false;
				timeBocdau = 0;
				updateCharWaterRun();
				break;
			case 11:
				isBocdau = false;
				timeBocdau = 0;
				updateCharWaterDown();
				break;
			case 12:
				isBocdau = false;
				timeBocdau = 0;
				updateSkillStand();
				break;
			case 13:
				isBocdau = false;
				timeBocdau = 0;
				updateSkillFall();
				break;
			case 14:
				isBocdau = false;
				timeBocdau = 0;
				break;
			case 6:
				isBocdau = false;
				timeBocdau = 0;
				if (cf == 21 && isInjure <= 0)
				{
					cf = 0;
				}
				break;
			}
		}
		if (wdx != 0 || wdy != 0)
		{
			startDie(wdx, wdy);
			wdx = 0;
			wdy = 0;
		}
		if (moveFast != null)
		{
			if (moveFast[0] == 0)
			{
				moveFast[0]++;
				ServerEffect.addServerEffect(60, this, 1);
			}
			else if (moveFast[0] < 10)
			{
				moveFast[0]++;
			}
			else
			{
				cx = moveFast[1];
				cy = moveFast[2];
				moveFast = null;
				ServerEffect.addServerEffect(60, this, 1);
				if (me)
				{
					if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) != TileMap.T_TOP)
					{
						statusMe = 4;
						getMyChar().setAutoSkillPaint(GameScr.sks[38], 1);
					}
					else
					{
						getMyChar().setAutoSkillPaint(GameScr.sks[38], 0);
					}
				}
			}
		}
		if (!me && vMovePoints.size() == 0 && cxMoveLast != 0 && cyMoveLast != 0 && currentMovePoint == null)
		{
			if (cxMoveLast != cx)
			{
				cx = cxMoveLast;
			}
			if (cyMoveLast != cy)
			{
				cy = cyMoveLast;
			}
			if (cHP > 0)
			{
				statusMe = 6;
			}
		}
		updateEffectWolf();
		fixMove();
		updateDataEff(0, statusMe);
		if (ID_HORSE > 0)
		{
			isNewMount = false;
			isMoto = false;
			isWolf = false;
		}
		if (isSwordFlying)
		{
			isNewMount = false;
			isMoto = false;
			isWolf = false;
			isMotoBehind = false;
			dynewhhorse = 0;
			dxnewhorse = 0;
		}
		else
		{
			updNewMount();
			updateFramecharByhorse();
		}
	}
}
