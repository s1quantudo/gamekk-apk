using System;

public partial class Mob
{

	private void updateTypeMobAttk()
	{
		if (p1 == 0)
		{
			int num = 0;
			int num2 = 0;
			num = cFocus.cx;
			num2 = cFocus.cy;
			typeAtt = typeAtk;
			if (arrMobTemplate[templateId].speed > 0)
			{
				dir = ((x < num) ? 1 : 0);
			}
			if (isBoss)
			{
				frameIndex++;
				if (frameIndex >= arrMobTemplate[templateId].frameBossAttack[typeAtt].Length)
				{
					frameIndex = 0;
					status = 2;
					mobToAttack = null;
					charToAttack = null;
					p1 = 0;
					p2 = 0;
				}
				if (frameIndex == arrMobTemplate[templateId].frameBossAttack[typeAtt].Length - 1)
				{
					if (typeTool == 0)
					{
						ServerEffect.addServerEffect(idSkill_atk, num, num2, 1, (sbyte)((dir != 0) ? 1 : (-1)));
					}
					else if (typeTool == 1 && idSkill_atk > -1)
					{
						EffectAuto.addEffectAuto(idSkill_atk, num, num2, 1, -1, (dir != 0) ? 1 : (-1));
					}
				}
				frame = arrMobTemplate[templateId].frameBossAttack[typeAtk][frameIndex];
			}
			else
			{
				ServerEffect.addServerEffect(idSkill_atk, num, num2, 1, (sbyte)((dir != 0) ? 1 : (-1)));
			}
			if (arrMobTemplate[templateId].type != 0 && !isDontMove && isIce && isWind)
			{
				x += (num - x) / 3;
			}
			if (x > xFirst + arrMobTemplate[templateId].rangeMove)
			{
				p1 = 1;
			}
			if (x < xFirst - arrMobTemplate[templateId].rangeMove)
			{
				p1 = 1;
			}
		}
		else if (p1 == 1)
		{
			if (arrMobTemplate[templateId].type != 0 && !isDontMove && !isIce && !isWind)
			{
				x += (xFirst - x) / 4;
				y += (yFirst - y) / 4;
			}
			if (Res.abs(xFirst - x) < 5 && Res.abs(yFirst - y) < 5)
			{
				status = 2;
				frameIndex = 0;
				p1 = 0;
				p2 = 0;
			}
		}
	}

	private void updateMobAttack()
	{
		if (templateId == 209 || templateId == 210)
		{
			frame = 6;
		}
		else if (templateId == 176 || templateId == 177 || templateId == 179)
		{
			frame = 6;
		}
		else if (templateId == 175)
		{
			frame = 7;
		}
		else if (templateId == 180 || templateId == 181 || templateId == 183 || templateId == 184 || templateId == 173 || templateId == 188 || templateId == 192 || templateId == 194 || templateId == 202)
		{
			frame = 3;
		}
		else if (templateId == 193)
		{
			frame = 4;
		}
		else if (templateId == 187 || templateId == 168 || templateId == 175 || templateId == 176 || templateId == 179 || templateId == 174)
		{
			frame = setFrameAtt(GameCanvas.gameTick);
		}
		else
		{
			frame = ((GameCanvas.gameTick % 4 <= 1) ? 1 : ((arrMobTemplate[templateId].type == 5) ? 3 : 0));
		}
		if (p1 == 0)
		{
			int num = 0;
			int num2 = 0;
			if (typeAtt == 0)
			{
				num = cFocus.cx;
				num2 = cFocus.cy;
			}
			else if (typeAtt == 1)
			{
				num = bFocus.x;
				num2 = bFocus.y;
			}
			if (Res.abs(num - x) < 24 || Res.abs(num - x) < 5 || arrMobTemplate[templateId].type == 0)
			{
				if (templateId == 168 || templateId == 176 || templateId == 177 || templateId == 179)
				{
					frame = 6;
				}
				else if (templateId == 175)
				{
					frame = 7;
				}
				else if (templateId == 180 || templateId == 181 || templateId == 183 || templateId == 184 || templateId == 173 || templateId == 202)
				{
					frame = 3;
				}
				else if (templateId == 187 || templateId == 168 || templateId == 179 || templateId == 174)
				{
					frame = setFrameAtt(GameCanvas.gameTick);
				}
				else
				{
					frame = ((arrMobTemplate[templateId].imgs.Length != 3) ? 3 : 0);
				}
			}
			if (isBoss && (Res.abs(num - x) < 48 || Res.abs(num - x) < 10 || arrMobTemplate[templateId].type == 0))
			{
				frame = ((arrMobTemplate[templateId].imgs.Length != 3) ? 3 : 0);
			}
			if (isBoss)
			{
				frameIndex++;
				if (Res.abs(num - x) < 48 || Res.abs(num2 - y) < 10)
				{
					if (frameIndex >= arrMobTemplate[templateId].frameBossAttack[0].Length)
					{
						frameIndex = 0;
					}
					frame = arrMobTemplate[templateId].frameBossAttack[0][frameIndex];
				}
				else
				{
					if (frameIndex >= arrMobTemplate[templateId].frameBossAttack[1].Length)
					{
						frameIndex = 0;
					}
					frame = arrMobTemplate[templateId].frameBossAttack[1][frameIndex];
				}
			}
			if (frame == 3 || frame == 6 || frame == 7)
			{
				p1 = 1;
			}
			if (arrMobTemplate[templateId].type != 0 && !isDontMove && isIce && isWind)
			{
				x += (num - x) / 3;
			}
			if (x > xFirst + arrMobTemplate[templateId].rangeMove)
			{
				p1 = 1;
			}
			if (x < xFirst - arrMobTemplate[templateId].rangeMove)
			{
				p1 = 1;
			}
			if ((arrMobTemplate[templateId].type == 4 || arrMobTemplate[templateId].type == 5) && !isDontMove)
			{
				y += (num2 - y) / 20;
			}
			p2++;
			if ((isBoss && Res.abs(num - x) < 48 && Res.abs(num2 - y) < 15) || (Res.abs(num - x) < 12 && Res.abs(num2 - y) < 12) || p2 > 12 || p1 == 1 || (arrMobTemplate != null && arrMobTemplate[templateId].frameBossAttack != null && frameIndex == arrMobTemplate[templateId].frameBossAttack[0].Length - 2 && (getTemplate().mobTemplateId == 166 || getTemplate().mobTemplateId == 167)))
			{
				p1 = 1;
				if (typeAtt == 0)
				{
					if (isBoss && Res.abs(num - x) < 48 && Res.abs(num2 - y) < 15)
					{
						cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
						isBusyAttackSomeOne = false;
						if (getTemplate().mobTemplateId == 210)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(142, x, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(142, x, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 209)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(108, x, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(108, x, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 114)
						{
							ServerEffect.addServerEffect(79, cFocus, 3);
						}
						else if (getTemplate().mobTemplateId == 115)
						{
							if (cFocus == Char.getMyChar())
							{
								GameScr.shaking = 1;
							}
							GameScr.count = 0;
							ServerEffect.addServerEffect(81, cFocus.cx, yFirst + TileMap.size, 2);
							ServerEffect.addServerEffect(81, cFocus.cx - 40, yFirst + TileMap.size, 2);
							ServerEffect.addServerEffect(81, cFocus.cx + 40, yFirst + TileMap.size, 2);
						}
						else if (getTemplate().mobTemplateId == 116)
						{
							if (cFocus == Char.getMyChar())
							{
								GameScr.shaking = 1;
								GameScr.count = 0;
							}
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(86, x, y - h / 2 + 5, 1);
							}
							else
							{
								ServerEffect.addServerEffect(88, x, y - h / 2 + 5, 1);
							}
							ServerEffect.addServerEffect(87, cFocus.cx, cFocus.cy - cFocus.ch / 2, 2);
							ServerEffect.addServerEffect(87, cFocus.cx - 40, cFocus.cy - cFocus.ch / 2, 2);
							ServerEffect.addServerEffect(87, cFocus.cx + 40, cFocus.cy - cFocus.ch / 2, 2);
						}
						else if (getTemplate().mobTemplateId == 138)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(89, x + w / 2, y - h / 2 - 5, 1);
							}
							else
							{
								ServerEffect.addServerEffect(89, x - w / 2, y - h / 2 - 5, 1, -1);
							}
							ServerEffect.addServerEffect(90, cFocus, 2);
						}
						else if (getTemplate().mobTemplateId == 139)
						{
							if (cFocus == Char.getMyChar())
							{
								GameScr.shaking = 1;
								GameScr.count = 0;
							}
							ServerEffect.addServerEffect(91, cFocus, 2);
						}
						else if (getTemplate().mobTemplateId == 140 || getTemplate().mobTemplateId == 161)
						{
							if (cFocus == Char.getMyChar())
							{
								GameScr.shaking = 1;
								GameScr.count = 0;
							}
							ServerEffect.addServerEffect(112, cFocus, 2);
							ServerEffect.addServerEffect(109, cFocus.cx - 40, cFocus.cy - 40, 1);
							ServerEffect.addServerEffect(109, cFocus.cx + 40, cFocus.cy - 40, 1);
							ServerEffect.addServerEffect(109, cFocus.cx - 20, cFocus.cy, 2);
							ServerEffect.addServerEffect(109, cFocus.cx + 20, cFocus.cy, 2);
						}
						else if (getTemplate().mobTemplateId == 141 || getTemplate().mobTemplateId == 162)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(108, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(108, x - w / 2, y, 1, -1);
							}
							ServerEffect.addServerEffect(122, x, y, 1, (sbyte)dir);
							ServerEffect.addServerEffect(91, cFocus, 1);
						}
						else if (getTemplate().mobTemplateId == 144 || getTemplate().mobTemplateId == 163)
						{
							if (cFocus == Char.getMyChar())
							{
								GameScr.shaking = 1;
								GameScr.count = 0;
							}
							ServerEffect.addServerEffect(112, cFocus, 2);
							ServerEffect.addServerEffect(109, cFocus.cx - 40, cFocus.cy - 40, 1);
							ServerEffect.addServerEffect(109, cFocus.cx + 40, cFocus.cy - 40, 1);
							ServerEffect.addServerEffect(109, cFocus.cx - 20, cFocus.cy, 2);
							ServerEffect.addServerEffect(109, cFocus.cx + 20, cFocus.cy, 2);
						}
						else if (getTemplate().mobTemplateId == 160)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(123, x + w / 2, y - 5, 1);
							}
							else
							{
								ServerEffect.addServerEffect(123, x - w / 2, y - 5, 1, -1);
							}
							ServerEffect.addServerEffect(91, cFocus, 1);
						}
						else if (getTemplate().mobTemplateId == 164 || getTemplate().mobTemplateId == 165)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(125, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(125, x - w / 2, y, 1, -1);
							}
							ServerEffect.addServerEffect(90, cFocus, 1);
						}
						else if (getTemplate().mobTemplateId == 167)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(125, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(125, x - w / 2, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 166)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(108, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(108, x - w / 2, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 198)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(143, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(143, x - w / 2, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 199)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(144, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(144, x - w / 2, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 200)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(142, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(142, x - w / 2, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 201)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(144, x + w / 2, y, 1);
							}
							else
							{
								ServerEffect.addServerEffect(144, x - w / 2, y, 1, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 203)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(159, x + w / 2, y, 1);
								ServerEffect.addServerEffect(156, cFocus.cx, cFocus.cy, 1);
							}
							else
							{
								ServerEffect.addServerEffect(159, x - w / 2, y, 1, -1);
								ServerEffect.addServerEffect(156, cFocus.cx, cFocus.cy, -1);
							}
						}
						else if (getTemplate().mobTemplateId == 204)
						{
							if (cFocus.cx > x)
							{
								ServerEffect.addServerEffect(159, x + w / 2, y, 1);
								ServerEffect.addServerEffect(173, cFocus.cx, cFocus.cy, 1);
							}
							else
							{
								ServerEffect.addServerEffect(159, x - w / 2, y, 1, -1);
								ServerEffect.addServerEffect(173, cFocus.cx, cFocus.cy, -1);
							}
						}
					}
					else if (Res.abs(num - x) < 24 && Res.abs(num2 - y) < 15)
					{
						cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
						isBusyAttackSomeOne = false;
					}
					else
					{
						if (isBoss)
						{
							if (getTemplate().mobTemplateId == 210)
							{
								if (cFocus.cx > x)
								{
									ServerEffect.addServerEffect(178, cFocus.cx, cFocus.cy, 1);
								}
								else
								{
									ServerEffect.addServerEffect(178, cFocus.cx, cFocus.cy, 1, -1);
								}
							}
							else if (getTemplate().mobTemplateId == 209)
							{
								if (cFocus.cx > x)
								{
									ServerEffect.addServerEffect(179, cFocus.cx, cFocus.cy, 1);
								}
								else
								{
									ServerEffect.addServerEffect(179, cFocus.cx, cFocus.cy, 1, -1);
								}
							}
							else if (getTemplate().mobTemplateId == 114 || getTemplate().mobTemplateId == 115)
							{
								MonsterDart.addMonsterDart(x + (dir - 1) * 15, y - 20, isBoss, levelBoss, getTemplate().mobTemplateId, dame, dameMp, cFocus);
							}
							else if (getTemplate().mobTemplateId == 116)
							{
								ServerEffect.addServerEffect(84, cFocus, 2);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 138)
							{
								if (cFocus == Char.getMyChar())
								{
									GameScr.shaking = 1;
									GameScr.count = 0;
								}
								ServerEffect.addServerEffect(83, cFocus, 2);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 139)
							{
								MonsterDart.addMonsterDart(x + (dir - 1) * 30, y - 30, isBoss, levelBoss, getTemplate().mobTemplateId, dame, dameMp, cFocus);
							}
							else if (getTemplate().mobTemplateId == 140 || getTemplate().mobTemplateId == 161)
							{
								if (cFocus == Char.getMyChar())
								{
									GameScr.shaking = 1;
									GameScr.count = 0;
								}
								ServerEffect.addServerEffect(110, cFocus, 2);
								ServerEffect.addServerEffect(104, cFocus.cx - 20, cFocus.cy, 2);
								ServerEffect.addServerEffect(104, cFocus.cx + 20, cFocus.cy, 2);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 141 || getTemplate().mobTemplateId == 162)
							{
								if (cFocus == Char.getMyChar())
								{
									GameScr.shaking = 1;
									GameScr.count = 0;
								}
								ServerEffect.addServerEffect(121, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 144 || getTemplate().mobTemplateId == 163)
							{
								MonsterDart.addMonsterDart(x + (dir - 1) * 15, y - 20, isBoss, levelBoss, getTemplate().mobTemplateId, dame, dameMp, cFocus);
							}
							else if (getTemplate().mobTemplateId == 160)
							{
								ServerEffect.addServerEffect(124, cFocus, 2);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 164 || getTemplate().mobTemplateId == 165)
							{
								ServerEffect.addServerEffect(126, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 167)
							{
								ServerEffect.addServerEffect(112, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(112, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(112, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 166)
							{
								ServerEffect.addServerEffect(92, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(92, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(92, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 198)
							{
								ServerEffect.addServerEffect(142, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(142, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(142, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 199)
							{
								ServerEffect.addServerEffect(143, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(143, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(143, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 200)
							{
								ServerEffect.addServerEffect(144, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(144, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(144, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 201)
							{
								ServerEffect.addServerEffect(108, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(108, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(108, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 203)
							{
								ServerEffect.addServerEffect(149, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(149, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(149, cFocus, 1);
								ServerEffect.addServerEffect(156, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
							else if (getTemplate().mobTemplateId == 204)
							{
								ServerEffect.addServerEffect(153, cFocus.cx + 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(153, cFocus.cx - 5, cFocus.cy, 1);
								ServerEffect.addServerEffect(153, cFocus, 1);
								ServerEffect.addServerEffect(173, cFocus, 1);
								isBusyAttackSomeOne = false;
								cFocus.doInjure(dame, dameMp, isBoss, getTemplate().mobTemplateId);
							}
						}
						else
						{
							MonsterDart.addMonsterDart(x - 5, y + dir * 10, isBoss, level, getTemplate().mobTemplateId, dame, dameMp, cFocus);
						}
						isBusyAttackSomeOne = false;
					}
				}
				else if (typeAtt == 1)
				{
					if (Res.abs(num - x) < 24 && Res.abs(num2 - y) < 15)
					{
						bFocus.doInjure();
						isBusyAttackSomeOne = false;
					}
					else
					{
						if (isBoss)
						{
							MonsterDart.addMonsterDart(x - 5, y + dir * 10 - 20, bFocus);
						}
						else
						{
							MonsterDart.addMonsterDart(x - 5, y + dir * 10, bFocus);
						}
						isBusyAttackSomeOne = false;
					}
				}
			}
			dir = ((x < num) ? 1 : (-1));
		}
		else if (p1 == 1)
		{
			if (arrMobTemplate[templateId].type != 0 && !isDontMove && !isIce && !isWind)
			{
				x += (xFirst - x) / 4;
				y += (yFirst - y) / 4;
			}
			if (Res.abs(xFirst - x) < 5 && Res.abs(yFirst - y) < 5)
			{
				status = 2;
				p1 = 0;
				p2 = 0;
			}
		}
	}

	public static int getDistance(int x, int y, int x2, int y2)
	{
		return getDistance(x - x2, y - y2);
	}

	public static int getDistance(int x, int y)
	{
		return sqrt(x * x + y * y);
	}

	public static bool MobContain(int templateId)
	{
		for (int i = 0; i < GameScr.vMob.size(); i++)
		{
			Mob mob = (Mob)GameScr.vMob.elementAt(i);
			if (mob != null && mob.templateId == templateId)
			{
				return true;
			}
		}
		return false;
	}

	public static string MobName(int templateId)
	{
		for (int i = 0; i < GameScr.vMob.size(); i++)
		{
			Mob mob = (Mob)GameScr.vMob.elementAt(i);
			if (mob != null && mob.templateId == templateId)
			{
				return mob.getTemplate().name;
			}
		}
		return "";
	}
	public int Absx()
	{
		return Math.abs(xFirst - Char.getMyChar().cx);
	}

	public int Absx(Char s)
	{
		return Math.abs(xFirst - s.cx);
	}

	public int Absy()
	{
		return Math.abs(yFirst - Char.getMyChar().cy);
	}

	public int Absy(Char s)
	{
		return Math.abs(yFirst - s.cy);
	}

	public static int sqrt(int a)
	{
		if (a <= 0)
		{
			return 0;
		}
		int num = (a + 1) / 2;
		int num2;
		do
		{
			num2 = num;
			num = num / 2 + a / (2 * num);
		}
		while (Math.abs(num2 - num) > 1);
		return num;
	}

	public void update_oldMob(int line)
	{
		sbyte speed = arrMobTemplate[templateId].speed;
		speed += (sbyte)(mobId % 2);
		x += speed * dir;
		if (GameCanvas.gameTick % 10 > 2 && templateId != 205 && templateId != 206 && templateId != 207 && templateId != 208)
		{
			indexlongden = -1;
			y += speed * dirV;
		}
		speed += (sbyte)((GameCanvas.gameTick + mobId) % 2);
		if (x > xFirst + arrMobTemplate[templateId].rangeMove)
		{
			dir = -1;
			if (templateId == 179 || templateId == 175)
			{
				status = 9;
			}
			p1 = 0;
		}
		else if (x < xFirst - arrMobTemplate[templateId].rangeMove)
		{
			dir = 1;
			if (templateId == 179 || templateId == 175)
			{
				status = 9;
			}
			p1 = 0;
		}
		if (y > yFirst + 24)
		{
			dirV = -1;
		}
		else if (y < yFirst - (20 + GameCanvas.gameTick % 10))
		{
			dirV = 1;
		}
		if (!isBoss)
		{
			if (templateId < 168)
			{
				frame = ((GameCanvas.gameTick % 4 <= 1) ? 1 : 0);
			}
			else
			{
				frame = setFrameMove(GameCanvas.gameTick);
			}
		}
		else
		{
			frame = arrMobTemplate[templateId].frameBossMove[frameIndex];
		}
	}

	public void update_New_MOB(int line)
	{
		if (owner == null)
		{
			return;
		}
		sbyte b = arrMobTemplate[templateId].speed;
		sbyte speed = arrMobTemplate[templateId].speed;
		if (owner.statusMe != 1 && owner.statusMe != 6 && getDistance(x, y, owner.cx, owner.cy) > arrMobTemplate[templateId].rangeMove)
		{
			b = (sbyte)(arrMobTemplate[templateId].speed + 2);
		}
		b += (sbyte)(mobId % 2);
		speed += (sbyte)(mobId % 2);
		if (owner.statusMe == 1 || owner.statusMe == 6)
		{
			if (x - xFirst >= arrMobTemplate[templateId].rangeMove)
			{
				isright = true;
				isleft = false;
			}
			else if (xFirst - x >= arrMobTemplate[templateId].rangeMove)
			{
				isleft = true;
				isright = false;
			}
		}
		else
		{
			isleft = false;
			isright = false;
			if (x > xFirst + arrMobTemplate[templateId].rangeMove)
			{
				dir = -1;
				if (templateId == 179 || templateId == 175)
				{
					status = 9;
				}
				p1 = 0;
			}
			else if (x < xFirst - arrMobTemplate[templateId].rangeMove)
			{
				dir = 1;
				if (templateId == 179 || templateId == 175)
				{
					status = 9;
				}
				p1 = 0;
			}
		}
		if (isright)
		{
			dir = -1;
		}
		if (isleft)
		{
			dir = 1;
		}
		x += b * dir;
		if (GameCanvas.gameTick % 10 > 2 && templateId != 205 && templateId != 206 && templateId != 207 && templateId != 208)
		{
			indexlongden = -1;
			y += speed * dirV;
		}
		b += (sbyte)((GameCanvas.gameTick + mobId) % 2);
		speed += (sbyte)((GameCanvas.gameTick + mobId) % 2);
		if (y > yFirst + 24)
		{
			dirV = -1;
		}
		else if (y < yFirst - (20 + GameCanvas.gameTick % 10))
		{
			dirV = 1;
		}
		if (!isBoss)
		{
			if (templateId < 168)
			{
				frame = ((GameCanvas.gameTick % 4 <= 1) ? 1 : 0);
			}
			else
			{
				frame = setFrameMove(GameCanvas.gameTick);
			}
		}
	}

	public void updateMobWalk()
	{
		if (GameScr.cfgDongBang) return;
		int num = 0;
		try
		{
			if (injureThenDie)
			{
				status = 1;
				p2 = injureBy.cdir << 3;
				p1 = -5;
				p3 = 0;
			}
			num = 1;
			if (isIce)
			{
				return;
			}
			if (isDontMove || isWind)
			{
				frame = 0;
				return;
			}
			switch (arrMobTemplate[templateId].type)
			{
			case 0:
				num = 2;
				if (templateId == 176)
				{
					status = 9;
				}
				frame = 0;
				break;
			case 1:
			case 2:
			case 3:
			{
				num = 3;
				sbyte b = arrMobTemplate[templateId].speed;
				if (b == 1)
				{
					if (GameCanvas.gameTick % 2 == 1)
					{
						break;
					}
				}
				else if (b > 2)
				{
					b += (sbyte)(mobId % 2);
				}
				else if (GameCanvas.gameTick % 2 == 1 && arrMobTemplate[templateId].speed != 0)
				{
					b--;
				}
				x += b * dir;
				if (Res.random(0, arrMobTemplate[templateId].rangeMove) == arrMobTemplate[templateId].rangeMove / 3)
				{
					status = 2;
					timeCurrent = mSystem.currentTimeMillis();
				}
				if (x > xFirst + arrMobTemplate[templateId].rangeMove)
				{
					dir = -1;
					if (templateId == 168 || templateId == 177)
					{
						status = 9;
						p1 = 0;
					}
				}
				else if (x < xFirst - arrMobTemplate[templateId].rangeMove)
				{
					dir = 1;
					if (templateId == 168 || templateId == 177)
					{
						status = 9;
						p1 = 0;
					}
				}
				if (!isBoss)
				{
					if (templateId < 168)
					{
						frame = ((GameCanvas.gameTick % 4 <= 1) ? 1 : 0);
					}
					else
					{
						frame = setFrameMove(GameCanvas.gameTick);
					}
				}
				else
				{
					frame = arrMobTemplate[templateId].frameBossMove[frameIndex];
				}
				break;
			}
			case 4:
				num = 4;
				if (templateId >= 236)
				{
					update_New_MOB(num);
				}
				else
				{
					update_oldMob(num);
				}
				break;
			case 5:
			{
				num = 5;
				sbyte speed = arrMobTemplate[templateId].speed;
				speed += (sbyte)(mobId % 2);
				x += speed * dir;
				speed += (sbyte)((GameCanvas.gameTick + mobId) % 2);
				if (GameCanvas.gameTick % 10 > 2)
				{
					y += speed * dirV;
				}
				if (x > xFirst + arrMobTemplate[templateId].rangeMove)
				{
					dir = -1;
					if (templateId == 179 || templateId == 175)
					{
						status = 9;
					}
					else
					{
						status = 2;
					}
					p1 = 0;
				}
				else if (x < xFirst - arrMobTemplate[templateId].rangeMove)
				{
					dir = 1;
					if (templateId == 179 || templateId == 175)
					{
						status = 9;
					}
					else
					{
						status = 2;
					}
					p1 = 0;
				}
				if (y > yFirst + 24)
				{
					dirV = -1;
				}
				else if (y < yFirst - (20 + GameCanvas.gameTick % 10))
				{
					dirV = 1;
				}
				if (TileMap.tileTypeAt(x, y, TileMap.T_TOP))
				{
					if (GameCanvas.gameTick % 10 > 5)
					{
						y = TileMap.tileYofPixel(y);
						status = 4;
						p1 = 0;
						dirV = -1;
					}
					else
					{
						dirV = -1;
					}
				}
				if (!isBoss)
				{
					if (templateId < 168)
					{
						frame = ((GameCanvas.gameTick % 4 <= 1) ? 1 : 3);
					}
					else
					{
						frame = setFrameMove(GameCanvas.gameTick);
					}
				}
				else
				{
					frame = arrMobTemplate[templateId].frameBossMove[frameIndex];
				}
				break;
			}
			}
		}
		catch (Exception)
		{
		}
	}

	public MobTemplate getTemplate()
	{
		return arrMobTemplate[templateId];
	}

	public bool isPaint()
	{
		if (x < GameScr.cmx)
		{
			return false;
		}
		if (x > GameScr.cmx + GameScr.gW)
		{
			return false;
		}
		if (y < GameScr.cmy)
		{
			return false;
		}
		if (y > GameScr.cmy + GameScr.gH + 30)
		{
			return false;
		}
		if (arrMobTemplate[templateId] == null)
		{
			return false;
		}
		if (!isBoss)
		{
			if (frame >= arrMobTemplate[templateId].imgs.Length)
			{
				return false;
			}
			if (arrMobTemplate[templateId].imgs[frame] == null)
			{
				return false;
			}
			if (templateId == 179 || templateId == 175 || templateId == 202)
			{
				if (status == 8)
				{
					return false;
				}
			}
			else if (templateId == 176 && (frame == 1 || frame == 0))
			{
				return false;
			}
		}
		if (status == 0)
		{
			return false;
		}
		return true;
	}

	public bool isUpdate()
	{
		if (arrMobTemplate[templateId] == null)
		{
			return false;
		}
		if (arrMobTemplate[templateId].imgs == null)
		{
			return false;
		}
		if (!isBoss)
		{
			if (frame >= arrMobTemplate[templateId].imgs.Length)
			{
				return false;
			}
			if (arrMobTemplate[templateId].imgs[frame] == null)
			{
				return false;
			}
		}
		if (status == 0)
		{
			return false;
		}
		return true;
	}
}
