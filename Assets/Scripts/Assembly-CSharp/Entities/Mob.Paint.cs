using System;

public partial class Mob
{

	public void paint(mGraphics g)
	{
		if (!isPaint())
		{
			return;
		}
		try
		{
			if (arrMobTemplate[templateId].type == 7)
			{
				dir = 0;
			}
		}
		catch (Exception)
		{
		}
		int num = y;
		if (templateId == 205 || templateId == 206 || templateId == 207 || templateId == 208)
		{
			indexlongden++;
			if (indexlongden > Char.locate.Length - 1)
			{
				indexlongden = 0;
			}
		}
		if (indexlongden > -1)
		{
			num += Char.locate[indexlongden];
		}
		MobTemplate mobTemplate = arrMobTemplate[templateId];
		if (!isBoss)
		{
			if (w == 0)
			{
				w = mGraphics.getImageWidth(mobTemplate.imgs[0]);
			}
			if (h == 0)
			{
				h = mGraphics.getImageHeight(mobTemplate.imgs[0]);
			}
		}
		else
		{
			w = 40;
			h = 40;
		}
		paintBottomDataEff(g, x, num, getStartPointPaintFly());
		try
		{
			int arg = ((dir <= 0) ? 2 : 0);
			if (templateId == 219)
			{
				arg = 0;
			}
			if ((templateId == 98 || templateId == 99) && status == 1)
			{
				long num2 = mSystem.currentTimeMillis();
				if (num2 - timeStartDie < 400)
				{
					g.drawRegion(mobTemplate.imgs[this.frame], 0, 0, mGraphics.getImageWidth(mobTemplate.imgs[this.frame]), mGraphics.getImageHeight(mobTemplate.imgs[this.frame]), arg, x, num, StaticObj.BOTTOM_HCENTER);
				}
				else if (num2 - timeStartDie < 800)
				{
					g.drawRegion(mobTemplate.imgs[this.frame], 0, 0, mGraphics.getImageWidth(mobTemplate.imgs[this.frame]), 3 * mGraphics.getImageHeight(mobTemplate.imgs[this.frame]) / 5, arg, x, num, StaticObj.BOTTOM_HCENTER);
				}
				else if (num2 - timeStartDie < 1200)
				{
					g.drawRegion(mobTemplate.imgs[this.frame], 0, 0, mGraphics.getImageWidth(mobTemplate.imgs[this.frame]), mGraphics.getImageHeight(mobTemplate.imgs[this.frame]) / 3, arg, x, num, StaticObj.BOTTOM_HCENTER);
				}
				if (GameCanvas.gameTick % 8 < 2)
				{
					SmallImage.drawSmallImage(g, 457, x, num, 0, StaticObj.BOTTOM_HCENTER);
				}
				else if (GameCanvas.gameTick % 8 < 4)
				{
					SmallImage.drawSmallImage(g, 458, x, num, 0, StaticObj.BOTTOM_HCENTER);
				}
				else if (GameCanvas.gameTick % 8 < 6)
				{
					SmallImage.drawSmallImage(g, 459, x, num, 0, StaticObj.BOTTOM_HCENTER);
				}
			}
			else if (isBoss)
			{
				if (getTemplate().frameBoss != null)
				{
					if (templateId < 236)
					{
						Frame frame = getTemplate().frameBoss[this.frame];
						for (int i = 0; i < frame.dx.Length; i++)
						{
							ImageInfo imgInfo = getTemplate().getImgInfo(frame.idImg[i]);
							if (dir > 0)
							{
								g.drawRegion(getTemplate().imgs[0], imgInfo.x0, imgInfo.y0, imgInfo.w, imgInfo.h, 0, x + frame.dx[i], num + frame.dy[i] - 1, mGraphics.TOP | mGraphics.LEFT);
							}
							else
							{
								g.drawRegion(getTemplate().imgs[0], imgInfo.x0, imgInfo.y0, imgInfo.w, imgInfo.h, 2, x - frame.dx[i], num + frame.dy[i] - 1, mGraphics.TOP | mGraphics.RIGHT);
							}
						}
					}
					else
					{
						paintBottomMobNew(g);
						paintTopMobNew(g);
					}
				}
			}
			else if (templateId == 168)
			{
				if (status == 8)
				{
					g.drawRegion(mobTemplate.imgs[this.frame], 0, 0, mGraphics.getImageWidth(mobTemplate.imgs[this.frame]), mGraphics.getImageHeight(mobTemplate.imgs[this.frame]), arg, x, num, StaticObj.BOTTOM_HCENTER);
				}
				else
				{
					g.drawRegion(mobTemplate.imgs[this.frame], 0, 0, mGraphics.getImageWidth(mobTemplate.imgs[this.frame]), mGraphics.getImageHeight(mobTemplate.imgs[this.frame]), arg, x, num, StaticObj.BOTTOM_HCENTER);
				}
			}
			else
			{
				g.drawRegion(mobTemplate.imgs[this.frame], 0, 0, mGraphics.getImageWidth(mobTemplate.imgs[this.frame]), mGraphics.getImageHeight(mobTemplate.imgs[this.frame]), arg, x, num, StaticObj.BOTTOM_HCENTER);
			}
			paintTopDataEff(g, x, num, 0);
		}
		catch (Exception ex2)
		{
			ex2.ToString();
		}
		int num3 = num;
		if (Char.getMyChar().mobFocus != null && Char.getMyChar().mobFocus.Equals(this) && status != 1)
		{
			if (isBoss)
			{
				long num4 = maxHp;
				if (num4 < hp)
				{
					num4 = hp;
				}
				if (num4 <= 0L)
				{
					num4 = 1L;
				}
				int num5 = (hp <= 0L) ? 0 : ((hp >= num4) ? 100 : (int)(hp * 100L / num4));
				int num6 = w;
				int num7 = 4;
				if (levelBoss == 1 || levelBoss == 2 || levelBoss == 3 || isBoss)
				{
					num7 += num7 / 2;
					num6 += num6 / 2;
				}
				num6 += 2;
				int num8 = num6 * num5 / 100;
				if (num8 < 2)
				{
					num8 = 2;
				}
				if (status == 1)
				{
					num5 = 0;
				}
				if (templateId == 140 || templateId == 160)
				{
					num3 -= 20;
				}
				if (templateId != 142 && templateId != 143)
				{
					g.setColor(16777215);
					g.fillRect(x - num6 / 2 - 1, num3 - h - 12, num6, num7);
					g.setColor(getHPColor());
					g.fillRect(x - num6 / 2 - 1, num3 - h - 12, num8, num7);
					g.setColor(0);
					g.drawRect(x - num6 / 2 - 1, num3 - h - 12, num6, num7);
				}
				else
				{
					SmallImage.drawSmallImage(g, 988, x, num3 - h, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
				}
			}
			else
			{
				long num9 = maxHp;
				if (num9 < hp)
				{
					num9 = hp;
				}
				if (num9 <= 0L)
				{
					num9 = 1L;
				}
				int num10 = (hp <= 0L) ? 0 : ((hp >= num9) ? 100 : (int)(hp * 100L / num9));
				int num11 = w;
				if (templateId > 167)
				{
					num11 = w / 2;
				}
				int num12 = 4;
				if (levelBoss == 1 || levelBoss == 2 || levelBoss == 3 || isBoss)
				{
					num12 += num12 / 2;
					num11 += num11 / 2;
				}
				num11 += 2;
				int num13 = num11 * num10 / 100;
				if (num13 < 2)
				{
					num13 = 2;
				}
				if (status == 1)
				{
					num10 = 0;
				}
				if (templateId == 140 || templateId == 160)
				{
					num3 -= 20;
				}
				if (templateId != 142 && templateId != 143)
				{
					g.setColor(16777215);
					g.fillRect(x - num11 / 2 - 1, num3 - h - 12, num11, num12);
					g.setColor(getHPColor());
					g.fillRect(x - num11 / 2 - 1, num3 - h - 12, num13, num12);
					g.setColor(0);
					g.drawRect(x - num11 / 2 - 1, num3 - h - 12, num11, num12);
				}
				else
				{
					SmallImage.drawSmallImage(g, 988, x, num3 - h, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
				}
			}
			if (levelBoss > 0)
			{
				if (levelBoss == 1)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.BOSS[levelBoss], x, num3 - h - 26, 2, mFont.tahoma_7_grey);
				}
				else if (levelBoss == 2)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.BOSS[levelBoss], x, num3 - h - 26, 2, mFont.tahoma_7_grey);
				}
				else if (levelBoss == 3)
				{
					mFont.tahoma_7_blue1.drawString(g, mResources.BOSS[levelBoss], x, num3 - h - 26, 2, mFont.tahoma_7_grey);
				}
				if (isDisable)
				{
					SmallImage.drawSmallImage(g, 494, x, num3 - h - 28, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
				}
			}
			else if (isDisable)
			{
				SmallImage.drawSmallImage(g, 494, x, num3 - h - 15, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
			}
		}
		else if (levelBoss > 0)
		{
			if (levelBoss == 1)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.BOSS[levelBoss], x, num3 - h - 20, 2, mFont.tahoma_7_grey);
			}
			else if (levelBoss == 2)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.BOSS[levelBoss], x, num3 - h - 20, 2, mFont.tahoma_7_grey);
			}
			else if (levelBoss == 3)
			{
				mFont.tahoma_7_blue1.drawString(g, mResources.BOSS[levelBoss], x, num3 - h - 20, 2, mFont.tahoma_7_grey);
			}
			if (isDisable)
			{
				SmallImage.drawSmallImage(g, 494, x, num3 - h - 22, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
			}
		}
		else if (isDisable)
		{
			SmallImage.drawSmallImage(g, 494, x, num - h - 5, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
		}
		if (isDontMove)
		{
			if (GameCanvas.gameTick % 2 == 0)
			{
				SmallImage.drawSmallImage(g, 1082, x, num - h / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else
			{
				SmallImage.drawSmallImage(g, 1084, x, num - h / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
		if (isIce)
		{
			SmallImage.drawSmallImage(g, 290, x, num, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
		}
		if (isWind)
		{
			switch (GameCanvas.gameTick % 6)
			{
			case 0:
			case 1:
				SmallImage.drawSmallImage(g, 998, x, num - h - 5, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 2:
			case 3:
				SmallImage.drawSmallImage(g, 999, x, num - h - 5, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 4:
			case 5:
				SmallImage.drawSmallImage(g, 1000, x, num - h - 5, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			}
		}
		if (isFire)
		{
			switch (GameCanvas.gameTick % 16)
			{
			case 0:
				SmallImage.drawSmallImage(g, 1013, x - w / 2, num - h + h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 1:
				SmallImage.drawSmallImage(g, 1014, x - w / 2, num - h + h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 2:
				SmallImage.drawSmallImage(g, 1015, x - w / 2, num - h + h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 3:
				SmallImage.drawSmallImage(g, 1016, x - w / 2, num - h + h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 4:
				SmallImage.drawSmallImage(g, 1013, x + w / 2, num - h, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 5:
				SmallImage.drawSmallImage(g, 1014, x + w / 2, num - h, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 6:
				SmallImage.drawSmallImage(g, 1015, x + w / 2, num - h, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 7:
				SmallImage.drawSmallImage(g, 1016, x + w / 2, num - h, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 8:
				SmallImage.drawSmallImage(g, 1013, x - w / 2, num, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 9:
				SmallImage.drawSmallImage(g, 1014, x - w / 2, num, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 10:
				SmallImage.drawSmallImage(g, 1015, x - w / 2, num, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 11:
				SmallImage.drawSmallImage(g, 1016, x - w / 2, num, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 12:
				SmallImage.drawSmallImage(g, 1013, x + w / 2, num - h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 13:
				SmallImage.drawSmallImage(g, 1014, x + w / 2, num - h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 14:
				SmallImage.drawSmallImage(g, 1015, x + w / 2, num - h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			case 15:
				SmallImage.drawSmallImage(g, 1016, x + w / 2, num - h / 4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				break;
			}
		}
	}

	public int getHPColor()
	{
		if (sys <= 1)
		{
			return 16711680;
		}
		if (sys == 2)
		{
			return 33023;
		}
		if (sys == 3)
		{
			return 7443811;
		}
		return 16711680;
	}

	public void startDie()
	{
		hp = 0;
		timeStartDie = mSystem.currentTimeMillis();
		if (injureBy != null)
		{
			injureThenDie = true;
			return;
		}
		injureThenDie = true;
		hp = 0;
		status = 1;
		p1 = -5;
		p2 = -dir << 2;
		p3 = 0;
	}

	public void attackOtherMob(Mob mobToAttack)
	{
		this.mobToAttack = mobToAttack;
	}

	public void attackOtherChar(Char charToAttack)
	{
		this.charToAttack = charToAttack;
	}

	public void setatk_mob()
	{
		if (mobToAttack != null)
		{
			if (isBoss)
			{
				status = 3;
			}
			else
			{
				int num = mobToAttack.x - x;
				int num2 = mobToAttack.y - y;
				x += num / 4;
				y += num2 / 4;
				dir = ((x < mobToAttack.x) ? 1 : 0);
				if (mobToAttack.status == 1 || mobToAttack.status == 0 || (Res.abs(num) < 20 && Res.abs(num2) < 20))
				{
					if (typeTool == 0)
					{
						ServerEffect.addServerEffect((idSkill_atk != -1) ? idSkill_atk : 59, mobToAttack.x, mobToAttack.y, (dir != 0) ? 1 : (-1));
					}
					else if (typeTool == 1 && idSkill_atk > -1)
					{
						EffectAuto.addEffectAuto(idSkill_atk, mobToAttack.x, mobToAttack.y, 1, -1, (dir != 0) ? 1 : (-1));
					}
					mobToAttack = null;
				}
			}
		}
		if (charToAttack == null)
		{
			return;
		}
		if (isBoss)
		{
			status = 3;
			return;
		}
		int num3 = charToAttack.cx - x;
		int num4 = charToAttack.cy - y;
		x += num3 / 4;
		y += num4 / 4;
		dir = ((x < charToAttack.cx) ? 1 : 0);
		if (charToAttack.statusMe == 5 || charToAttack.statusMe == 14 || (Res.abs(num3) < 20 && Res.abs(num4) < 20))
		{
			if (typeTool == 0)
			{
				ServerEffect.addServerEffect((idSkill_atk != -1) ? idSkill_atk : 59, charToAttack.cx, charToAttack.cy, (dir != 0) ? 1 : (-1));
			}
			else if (typeTool == 1 && idSkill_atk > -1)
			{
				EffectAuto.addEffectAuto(idSkill_atk, charToAttack.cx, charToAttack.cy, 1, -1, (dir != 0) ? 1 : (-1));
			}
			charToAttack = null;
		}
	}

	public void setTypeAtk(short idSkill_atk, sbyte typeAtk, sbyte typeTool)
	{
		this.idSkill_atk = idSkill_atk;
		this.typeAtk = typeAtk;
		this.typeTool = typeTool;
	}

	public void attackOtherInRange()
	{
		if (templateId == 116)
		{
			ServerEffect.addServerEffect(84, Char.getMyChar(), 1);
		}
		else if (templateId == 115)
		{
			ServerEffect.addServerEffect(81, Char.getMyChar(), 1);
		}
		else if (templateId == 138)
		{
			ServerEffect.addServerEffect(90, Char.getMyChar(), 1);
		}
		else if (templateId == 139)
		{
			ServerEffect.addServerEffect(91, Char.getMyChar(), 1);
		}
		else if (templateId == 140 || templateId == 161)
		{
			ServerEffect.addServerEffect(110, Char.getMyChar(), 2);
		}
		else if (templateId == 141 || templateId == 162)
		{
			ServerEffect.addServerEffect(121, Char.getMyChar(), 1);
		}
		else if (templateId == 144 || templateId == 163)
		{
			ServerEffect.addServerEffect(121, Char.getMyChar(), 1);
		}
		else if (templateId == 160)
		{
			ServerEffect.addServerEffect(124, Char.getMyChar(), 1);
		}
		else if (templateId == 164 || templateId == 165)
		{
			ServerEffect.addServerEffect(126, cFocus, 1);
		}
		else if (templateId == 166)
		{
			ServerEffect.addServerEffect(103, cFocus, 1);
		}
		else if (templateId == 166)
		{
			ServerEffect.addServerEffect(105, cFocus, 1);
		}
	}

	private int setFrameMove(int Gametick)
	{
		int num = Gametick % idframe[templateId - 168].Length;
		if (templateId != 198 && templateId != 199 && templateId != 200 && templateId != 201 && templateId != 203 && templateId != 204)
		{
			return idframe[templateId - 168][num];
		}
		return 0;
	}

	private int setFrameAppear(int Gametick)
	{
		try
		{
			int num = Gametick % idframeAppear[templateId - 168].Length;
			return idframeAppear[templateId - 168][num];
		}
		catch (Exception)
		{
			return 0;
		}
	}

	private int setFrameAtt(int Gametick)
	{
		int num = Gametick % 5;
		if (templateId == 178)
		{
			switch (num)
			{
			case 0:
				return 5;
			case 1:
				return 6;
			case 2:
				return 7;
			case 3:
				return 8;
			}
		}
		else if (templateId == 168)
		{
			switch (num)
			{
			case 0:
				return 1;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			}
		}
		else if (templateId == 179)
		{
			switch (num)
			{
			case 0:
				return 0;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			}
		}
		else if (templateId == 175)
		{
			switch (num)
			{
			case 0:
				return 0;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			}
		}
		else if (templateId == 176)
		{
			switch (num)
			{
			case 0:
				return 2;
			case 1:
				return 3;
			case 2:
				return 4;
			case 3:
				return 5;
			case 4:
				return 6;
			}
		}
		else if (templateId == 177)
		{
			switch (num)
			{
			case 0:
				return 1;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			}
		}
		else if (templateId == 174)
		{
			switch (num)
			{
			case 0:
				return 5;
			case 1:
				return 6;
			case 2:
				return 7;
			case 3:
				return 8;
			case 4:
				return 9;
			}
		}
		return 0;
	}

	private int setFrameDisappear(int Gametick)
	{
		try
		{
			int num = Gametick % idframeDisappear[templateId - 168].Length;
			return idframeDisappear[templateId - 168][num];
		}
		catch (Exception)
		{
			return 0;
		}
	}

	private void updateDissappare()
	{
		frame = setFrameDisappear(GameCanvas.gameTick);
		if (frame == 1)
		{
			status = 8;
		}
	}

	public Image loadImg(string path)
	{
		Image image = null;
		if (image == null)
		{
			return GameCanvas.loadImage("/trung1");
		}
		return null;
	}

	public static int AttbyidSkill()
	{
		if (interestChar != null)
		{
			return interestChar.myskill.template.id;
		}
		return 0;
	}

	public static void loadImagez(string path, int templateid)
	{
		arrMobTemplate[templateid].imgs = new Image[5];
		for (int i = 0; i < arrMobTemplate[templateid].imgs.Length; i++)
		{
			arrMobTemplate[templateid].imgs[i] = GameCanvas.loadImage(path + (i + 1));
		}
	}

	public bool isBossz()
	{
		return isBoss;
	}

	public void updateAttmobFly(Char charFocus, int templateid)
	{
		if ((arrMobTemplate[templateid].type == 4 || arrMobTemplate[templateid].type == 5) && status == 3)
		{
			isNotRangeMove = true;
			int num = x - charFocus.cx;
			int num2 = y - charFocus.cy;
			if (num > 50 || num < -50)
			{
				x += num;
			}
			if (num2 > 50 || num2 < -50)
			{
				y += num2;
			}
			if (x > xFirst + arrMobTemplate[templateid].rangeMove || x > xFirst - arrMobTemplate[templateid].rangeMove)
			{
				x = xFirst;
				y = yFirst;
			}
			update();
		}
	}

	public void updateAttmobStand(Char charFocus, int templateid)
	{
		if ((arrMobTemplate[templateid].type == 3 || arrMobTemplate[templateid].type == 1) && y == cFocus.cy)
		{
			isNotRangeMove = true;
			int num = x - charFocus.cx;
			if (num > 50 || num < -50)
			{
				x += num;
			}
			if (x > xFirst + arrMobTemplate[templateid].rangeMove || x > xFirst - arrMobTemplate[templateid].rangeMove)
			{
				x = xFirst;
				y = yFirst;
			}
			update();
		}
	}

	public Image loadImageMob(int i)
	{
		return GameCanvas.loadImage("/" + templateId + "/" + (i + 1) + ".png");
	}

	public void updateAttk_Thunuoi()
	{
		if (p1 == 0)
		{
			int num = 0;
			int cy = 0;
			if (mobToAttack != null)
			{
				num = mobToAttack.x;
				cy = mobToAttack.y;
			}
			if (charToAttack != null)
			{
				num = charToAttack.cx;
				cy = charToAttack.cy;
			}
			typeAtt = typeAtk;
			dir = ((x < num) ? 1 : 0);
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
				if (frameIndex == arrMobTemplate[templateId].frameBossAttack[typeAtt].Length - 2)
				{
					if (typeTool == 0)
					{
						ServerEffect.addServerEffect((idSkill_atk != -1) ? idSkill_atk : 59, num, cy, 1, (sbyte)((dir != 0) ? 1 : (-1)));
					}
					else if (typeTool == 1 && idSkill_atk > -1)
					{
						EffectAuto.addEffectAuto(idSkill_atk, num, cy, 1, -1, (dir != 0) ? 1 : (-1));
					}
				}
				frame = arrMobTemplate[templateId].frameBossAttack[typeAtk][frameIndex];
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

	public static Mob get_Mob(int ID)
	{
		for (int num = GameScr.vMob.size() - 1; num >= 0; num--)
		{
			Mob mob = (Mob)GameScr.vMob.elementAt(num);
			if (mob != null && mob.mobId == ID)
			{
				return mob;
			}
		}
		return null;
	}

	public void updWalk_NewBoss()
	{
		if (arrMobTemplate[templateId].frameBossMove != null)
		{
			p1++;
			if (GameCanvas.gameTick % 2 == 0)
			{
				frameIndex++;
			}
			if (frameIndex >= arrMobTemplate[templateId].frameBossMove.Length)
			{
				frameIndex = 0;
			}
			frame = arrMobTemplate[templateId].frameBossMove[frameIndex];
			if (p1 > 10 + mobId % 10 && mSystem.currentTimeMillis() - (timeCurrent + timewait) >= 0)
			{
				status = 5;
				p1 = 0;
			}
		}
	}

	public void updAtk_NewBoss()
	{
		if (arrMobTemplate[templateId].frameBossAttack == null)
		{
			return;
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
			if (GameCanvas.gameTick % 2 == 0)
			{
				frameIndex++;
			}
			if (Res.abs(num - x) < 48 || Res.abs(num2 - y) < 10)
			{
				if (frameIndex >= arrMobTemplate[templateId].frameBossAttack[0].Length)
				{
					p1 = 1;
					frameIndex = 0;
				}
				frame = arrMobTemplate[templateId].frameBossAttack[0][frameIndex];
			}
			else
			{
				if (frameIndex >= arrMobTemplate[templateId].frameBossAttack[1].Length)
				{
					p1 = 1;
					frameIndex = 0;
				}
				frame = arrMobTemplate[templateId].frameBossAttack[1][frameIndex];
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

	public void paintBottomMobNew(mGraphics g)
	{
		try
		{
			if (GameCanvas.gameTick % 2 == 0 && status != 3)
			{
				tt++;
				if (tt > getTemplate().frameBossMove.Length - 1)
				{
					tt = 0;
				}
				this.frame = getTemplate().frameBossMove[tt];
			}
			Frame frame = getTemplate().frameBoss[this.frame];
			for (int i = 0; i < frame.dx.Length; i++)
			{
				if (frame.onTop[i] == 0)
				{
					continue;
				}
				ImageInfo imgInfo = getTemplate().getImgInfo(frame.idImg[i]);
				int num = imgInfo.x0;
				int num2 = imgInfo.y0;
				int num3 = imgInfo.w;
				int num4 = imgInfo.h;
				int num5 = frame.dx[i];
				int num6 = frame.dy[i];
				if (num > getTemplate().imgs[0].getWidth())
				{
					num = 0;
				}
				if (num2 > getTemplate().imgs[0].getHeight())
				{
					num2 = 0;
				}
				if (num + num3 > getTemplate().imgs[0].getWidth())
				{
					num3 = getTemplate().imgs[0].getWidth() - num;
				}
				if (num2 + num4 > getTemplate().imgs[0].getHeight())
				{
					num4 = getTemplate().imgs[0].getHeight() - num2;
				}
				int num7 = ((frame.flip[i] == 1) ? 2 : 0);
				if (dir == 1)
				{
					if (num7 == 2)
					{
						num7 = 0;
						num5 += num3;
					}
					else
					{
						num7 = 2;
						num5 = -(num5 + num3);
					}
				}
				g.drawRegion(getTemplate().imgs[0], num, num2, num3, num4, num7, x + num5, y + num6, 0);
			}
		}
		catch (Exception)
		{
		}
	}

	public void paintTopMobNew(mGraphics g)
	{
		try
		{
			Frame frame = getTemplate().frameBoss[this.frame];
			for (int i = 0; i < frame.dx.Length; i++)
			{
				if (frame.onTop[i] != 0)
				{
					continue;
				}
				ImageInfo imgInfo = getTemplate().getImgInfo(frame.idImg[i]);
				int num = imgInfo.x0;
				int num2 = imgInfo.y0;
				int num3 = imgInfo.w;
				int num4 = imgInfo.h;
				int num5 = frame.dx[i];
				int num6 = frame.dy[i];
				if (num > getTemplate().imgs[0].getWidth())
				{
					num = 0;
				}
				if (num2 > getTemplate().imgs[0].getHeight())
				{
					num2 = 0;
				}
				if (num + num3 > getTemplate().imgs[0].getWidth())
				{
					num3 = getTemplate().imgs[0].getWidth() - num;
				}
				if (num2 + num4 > getTemplate().imgs[0].getHeight())
				{
					num4 = getTemplate().imgs[0].getHeight() - num2;
				}
				int num7 = ((frame.flip[i] == 1) ? 2 : 0);
				if (dir == 1)
				{
					if (num7 == 2)
					{
						num7 = 0;
						num5 += num3;
					}
					else
					{
						num7 = 2;
						num5 = -(num5 + num3);
					}
				}
				g.drawRegion(getTemplate().imgs[0], num, num2, num3, num4, num7, x + num5, y + num6, 0);
			}
		}
		catch (Exception)
		{
		}
	}

	public void paintBoTomMobNew(mGraphics g, int x, int y)
	{
		try
		{
			if (GameCanvas.gameTick % 2 == 0 && status != 3)
			{
				tt++;
				if (tt > getTemplate().frameBossMove.Length - 1)
				{
					tt = 0;
				}
				this.frame = getTemplate().frameBossMove[tt];
			}
			Frame frame = getTemplate().frameBoss[this.frame];
			for (int i = 0; i < frame.dx.Length; i++)
			{
				if (frame.onTop[i] != 0)
				{
					ImageInfo imgInfo = getTemplate().getImgInfo(frame.idImg[i]);
					int num = imgInfo.x0;
					int num2 = imgInfo.y0;
					int num3 = imgInfo.w;
					int num4 = imgInfo.h;
					int num5 = frame.dx[i];
					int num6 = frame.dy[i];
					if (num > getTemplate().imgs[0].getWidth())
					{
						num = 0;
					}
					if (num2 > getTemplate().imgs[0].getHeight())
					{
						num2 = 0;
					}
					if (num + num3 > getTemplate().imgs[0].getWidth())
					{
						num3 = getTemplate().imgs[0].getWidth() - num;
					}
					if (num2 + num4 > getTemplate().imgs[0].getHeight())
					{
						num4 = getTemplate().imgs[0].getHeight() - num2;
					}
					int num7 = 0;
					if (num7 == 2)
					{
						num7 = 0;
						num5 += num3;
					}
					else
					{
						num7 = 2;
						num5 = -(num5 + num3);
					}
					g.drawRegion(getTemplate().imgs[0], num, num2, num3, num4, num7, x + num5, y + num6, 0);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void paintTopMobNew(mGraphics g, int x, int y)
	{
		try
		{
			Frame frame = getTemplate().frameBoss[this.frame];
			for (int i = 0; i < frame.dx.Length; i++)
			{
				if (frame.onTop[i] == 0)
				{
					ImageInfo imgInfo = getTemplate().getImgInfo(frame.idImg[i]);
					int num = imgInfo.x0;
					int num2 = imgInfo.y0;
					int num3 = imgInfo.w;
					int num4 = imgInfo.h;
					int num5 = frame.dx[i];
					int num6 = frame.dy[i];
					if (num > getTemplate().imgs[0].getWidth())
					{
						num = 0;
					}
					if (num2 > getTemplate().imgs[0].getHeight())
					{
						num2 = 0;
					}
					if (num + num3 > getTemplate().imgs[0].getWidth())
					{
						num3 = getTemplate().imgs[0].getWidth() - num;
					}
					if (num2 + num4 > getTemplate().imgs[0].getHeight())
					{
						num4 = getTemplate().imgs[0].getHeight() - num2;
					}
					int num7 = 0;
					if (num7 == 2)
					{
						num5 += num3;
					}
					else
					{
						num7 = 2;
						num5 = -(num5 + num3);
					}
					g.drawRegion(getTemplate().imgs[0], num, num2, num3, num4, num7, x + num5, y + num6, 0);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void paintInUIBox(mGraphics g, int boxX, int boxY, int boxW, int boxH)
	{
		try
		{
			MobTemplate tpl = getTemplate();
			if (tpl == null || tpl.imgs == null || tpl.imgs.Length == 0 || tpl.imgs[0] == null)
			{
				return;
			}
			if (tpl.frameBoss == null || tpl.frameBoss.Length == 0)
			{
				return;
			}
			int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
			bool hasMoveFrames = (tpl.frameBossMove != null && tpl.frameBossMove.Length > 0);
			int count = hasMoveFrames ? tpl.frameBossMove.Length : 1;
			for (int k = 0; k < count; k++)
			{
				int fi = hasMoveFrames ? tpl.frameBossMove[k] : this.frame;
				if (fi < 0 || fi >= tpl.frameBoss.Length) continue;
				Frame fr = tpl.frameBoss[fi];
				if (fr == null || fr.dx == null || fr.dy == null || fr.idImg == null) continue;
				for (int i = 0; i < fr.dx.Length; i++)
				{
					ImageInfo ii = tpl.getImgInfo(fr.idImg[i]);
					if (ii == null) continue;
					int rx = -(fr.dx[i] + ii.w);
					int ry = fr.dy[i];
					if (rx < minX) minX = rx;
					if (rx + ii.w > maxX) maxX = rx + ii.w;
					if (ry < minY) minY = ry;
					if (ry + ii.h > maxY) maxY = ry + ii.h;
				}
			}
			int drawX = (minX < maxX) ? (boxX + boxW / 2 - (minX + maxX) / 2) : (boxX + boxW / 2);
			int drawY = (minY < maxY) ? (boxY + boxH / 2 - (minY + maxY) / 2) : (boxY + boxH - 12);
			if (this.frame < 0 || this.frame >= tpl.frameBoss.Length)
			{
				this.frame = hasMoveFrames ? tpl.frameBossMove[0] : 0;
			}
			g.setClip(boxX + 1, boxY + 1, boxW - 2, boxH - 2);
			paintTopMobNew(g, drawX, drawY);
			paintBoTomMobNew(g, drawX, drawY);
			g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		}
		catch (Exception)
		{
		}
	}
}
