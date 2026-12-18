using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	public void setDefaultPart()
	{
		setDefaultWeapon();
		setDefaultBody();
		setDefaultLeg();
	}

	public void setDefaultWeapon()
	{
		wp = 15;
	}

	public Part getDefaultHead(int gender)
	{
		try
		{
			if (gender == 0)
			{
				return GameScr.parts[27];
			}
			return GameScr.parts[2];
		}
		catch (Exception)
		{
		}
		return null;
	}

	public void setDefaultBody()
	{
		if (cgender == 0)
		{
			body = 10;
		}
		else
		{
			body = 1;
		}
	}

	public void setDefaultLeg()
	{
		if (cgender == 0)
		{
			leg = 9;
		}
		else
		{
			leg = 0;
		}
	}

	public bool isPaint()
	{
		if (cx < GameScr.cmx)
		{
			return false;
		}
		if (cx > GameScr.cmx + GameScr.gW)
		{
			return false;
		}
		if (cy < GameScr.cmy)
		{
			return false;
		}
		if (cy > GameScr.cmy + GameScr.gH + 30)
		{
			return false;
		}
		return true;
	}

	public static DataSkillEff getPartEff(short id, bool ishorse)
	{
		if (id == -1)
		{
			return null;
		}
		DataSkillEff dataSkillEff = (DataSkillEff)ALL_PART_EFF.get(id + string.Empty);
		if (dataSkillEff == null)
		{
			dataSkillEff = new DataSkillEff(id, ishorse);
			ALL_PART_EFF.put(id + string.Empty, dataSkillEff);
			dataSkillEff.timeRemove = (int)(mSystem.currentTimeMillis() / 1000);
		}
		else
		{
			dataSkillEff.timeRemove = mSystem.currentTimeMillis();
		}
		return dataSkillEff;
	}

	public static void SetRemove()
	{
		IDictionaryEnumerator enumerator = ALL_PART_EFF.GetEnumerator();
		MyVector myVector = new MyVector();
		while (enumerator.MoveNext())
		{
			string text = enumerator.Key.ToString();
			DataSkillEff dataSkillEff = (DataSkillEff)ALL_PART_EFF.get(text);
			if (mSystem.currentTimeMillis() / 1000 - dataSkillEff.timeRemove > 60)
			{
				myVector.addElement(text);
			}
			for (int i = 0; i < myVector.size(); i++)
			{
				string k = (string)myVector.elementAt(i);
				ALL_PART_EFF.remove(k);
			}
		}
	}

	public virtual void paint(mGraphics g)
	{
		if (!isPaint())
		{
			if (skillPaint != null)
			{
				indexSkill = skillInfoPaint1().Length;
				skillPaint = null;
				akAttackVisualOnly = false;
				effPaints = null;
				eff = null;
				effTask = null;
				indexEff = -1;
				indexEffTask = -1;
			}
			return;
		}
		paintBottomDataEff(g, cx, cy, -heightCharName);
		if (statusMe == 15 || (moveFast != null && moveFast[0] > 0))
		{
			return;
		}
		if (statusMe == 1 || statusMe == 6)
		{
			paint_No(g);
		}
		paintCharName_HP_MP_Overhead(g);
		if (skillPaint != null && indexSkill < skillInfoPaint1().Length)
		{
			paintCharWithSkill(g);
		}
		else
		{
			paintCharWithoutSkill(g);
		}
		paintArrowAttack(g);
		if (effPaints != null)
		{
			for (int i = 0; i < effPaints.Length; i++)
			{
				if (effPaints[i] == null)
				{
					continue;
				}
				if (effPaints[i].eMob != null)
				{
					if (!effPaints[i].isFly)
					{
						effPaints[i].eMob.setInjure();
						effPaints[i].eMob.injureBy = this;
						if (me)
						{
							effPaints[i].eMob.hpInjure = getMyChar().cdame / 2 - getMyChar().cdame * NinjaUtil.randomNumber(11) / 100;
						}
						if (effPaints[i].eMob.templateId != 98 && effPaints[i].eMob.templateId != 99)
						{
							GameScr.startSplash(effPaints[i].eMob.x, effPaints[i].eMob.y - (effPaints[i].eMob.h >> 1), cdir);
						}
						effPaints[i].isFly = true;
					}
					SmallImage.drawSmallImage(g, effPaints[i].getImgId(), effPaints[i].eMob.x, effPaints[i].eMob.y, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
				}
				else if (effPaints[i].eChar != null)
				{
					if (!effPaints[i].isFly)
					{
						if (effPaints[i].eChar.charID >= 0)
						{
							effPaints[i].eChar.doInjure();
						}
						GameScr.startSplash(effPaints[i].eChar.cx, effPaints[i].eChar.cy - (effPaints[i].eChar.ch >> 1), cdir);
						effPaints[i].isFly = true;
					}
					SmallImage.drawSmallImage(g, effPaints[i].getImgId(), effPaints[i].eChar.cx, effPaints[i].eChar.cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
				}
				effPaints[i].index++;
				if (effPaints[i].index >= effPaints[i].effCharPaint.arrEfInfo.Length)
				{
					effPaints[i] = null;
				}
			}
		}
		if (indexEff >= 0 && eff != null)
		{
			SmallImage.drawSmallImage(g, eff.arrEfInfo[indexEff].idImg, cx + eff.arrEfInfo[indexEff].dx, cy + eff.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (GameCanvas.gameTick % 2 == 0)
				{
					indexEff++;
					if (indexEff >= eff.arrEfInfo.Length)
					{
						indexEff = -1;
						eff = null;
					}
				}
		}
		if (indexEffTask >= 0 && effTask != null)
		{
			SmallImage.drawSmallImage(g, effTask.arrEfInfo[indexEffTask].idImg, cx + effTask.arrEfInfo[indexEffTask].dx, cy + effTask.arrEfInfo[indexEffTask].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (GameCanvas.gameTick % 2 == 0)
			{
				indexEffTask++;
				if (indexEffTask >= effTask.arrEfInfo.Length)
				{
					indexEffTask = -1;
					effTask = null;
				}
			}
		}
		if (isEffBatTu)
		{
			if (count < 2)
			{
				SmallImage.drawSmallImage(g, 1366, cx, cy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else if (count < 4)
			{
				SmallImage.drawSmallImage(g, 1367, cx, cy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else if (count < 8)
			{
				SmallImage.drawSmallImage(g, 1368, cx, cy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else if (GameCanvas.gameTick % 2 == 0)
			{
				SmallImage.drawSmallImage(g, 1369, cx, cy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else
			{
				SmallImage.drawSmallImage(g, 1370, cx, cy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
		if (mobMe != null)
		{
			mobMe.paint(g);
		}
		if (mobVithu != null)
		{
			mobVithu.paint(g);
		}
		if (statusMe != 1 && statusMe != 6)
		{
			for (int j = 0; j < vDomsang.size(); j++)
			{
				Domsang domsang = (Domsang)vDomsang.elementAt(j);
				domsang.paint(g);
			}
		}
		paintTopDataEff(g, cx, cy, -heightCharName);
	}

	private void paintArrowAttack(mGraphics g)
	{
		if (arr != null)
		{
			arr.paint(g);
		}
	}

	public void paintHp(mGraphics g, int px, int py)
	{
		int num = cHP * 26 / cMaxHP;
		if (statusMe != 5 && statusMe != 14 && num < 2)
		{
			num = 2;
		}
		else if (statusMe == 5 || statusMe == 14)
		{
			num = 0;
		}
		if (num > 26)
		{
			num = 0;
		}
		g.setColor(16777215);
		g.fillRect(px, py, 26, 4);
		g.setColor(getClassColor());
		g.fillRect(px, py, num, 4);
		g.setColor(0);
		g.drawRect(px, py, 26, 4);
	}

	public void startCoatEffect(int x, int y)
	{
		if (isWolf && arrItemMounts[4].sys >= 4 && getSys() > 0 && GameCanvas.gameTick % 8 == 0)
		{
			if (getSys() == 1)
			{
				ServerEffect.addServerEffect(116, x, y, 2);
			}
			else if (getSys() == 2)
			{
				ServerEffect.addServerEffect(117, x, y, 2);
			}
			else if (getSys() == 3)
			{
				ServerEffect.addServerEffect(118, x, y, 2);
			}
		}
	}

	public int[] getClassCoat()
	{
		int[] result = null;
		int num = -1;
		if (me)
		{
			if (arrItemBody[12] != null)
			{
				num = arrItemBody[12].template.id;
			}
		}
		else
		{
			num = coat;
		}
		switch (num)
		{
		case -1:
			return null;
		case 420:
			result = ((!isWolf && !isMoto && !isNewMount) ? new int[4] { 1635, 1636, 1637, 1636 } : new int[4] { 2029, 2030, 2031, 2030 });
			break;
		case 421:
			result = ((!isWolf && !isMoto && !isNewMount) ? new int[4] { 1652, 1653, 1654, 1653 } : new int[4] { 2035, 2036, 2037, 2036 });
			break;
		case 422:
			result = ((!isWolf && !isMoto && !isNewMount) ? new int[4] { 1655, 1656, 1657, 1656 } : new int[4] { 2032, 2033, 2034, 2033 });
			break;
		}
		return result;
	}

	private static int getVipNameIconScale()
	{
		int scale = mGraphics.zoomLevel;
		if (scale < 1)
		{
			scale = 1;
		}
		if (scale > 4)
		{
			scale = 4;
		}
		return scale;
	}

	private static Image loadVipNameIcon(string fileName)
	{
		int scale = getVipNameIconScale();
		try
		{
			Image image = Image.createImage("vip/x" + scale + "/" + fileName);
			if (image != null)
			{
				return image;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			return Image.createImage("vip/" + fileName);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void loadVipNameIcons()
	{
		if (vipNameIconLoaded)
		{
			return;
		}
		vipNameIconLoaded = true;
		vipNameIconV = loadVipNameIcon("vip_v");
		vipNameIconS = loadVipNameIcon("vip_s");
		vipNameTick = loadVipNameIcon("vip_tick");
	}

	private static sbyte getVipNameType(string name)
	{
		if (name == null)
		{
			return VIP_NAME_NONE;
		}
		string text = name.Trim();
		if (text.StartsWith(VIP_NAME_PREFIX_S) || text.StartsWith("S_VIP"))
		{
			return VIP_NAME_S;
		}
		if (text.StartsWith(VIP_NAME_PREFIX_V) || text.StartsWith("V_VIP"))
		{
			return VIP_NAME_V;
		}
		return VIP_NAME_NONE;
	}

	private static mFont getVipNameFont(sbyte vipType)
	{
		return (vipType == VIP_NAME_S) ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_purple;
	}

	private void drawVipNameOrDefault(mGraphics g, string name, int x, int y, int align, mFont normalFont)
	{
		sbyte vipNameType = getVipNameType(name);
		if (vipNameType == VIP_NAME_NONE)
		{
			normalFont.drawString(g, name, x, y, align, mFont.tahoma_7_grey);
			return;
		}
		loadVipNameIcons();
		mFont vipNameFont = getVipNameFont(vipNameType);
		Image image = (vipNameType == VIP_NAME_S) ? vipNameIconS : vipNameIconV;
		Image image2 = vipNameTick;
		int num = vipNameFont.getWidth(name);
		int num2 = vipNameFont.getHeight();
		int num3 = (image != null) ? mGraphics.getImageWidth(image) : 0;
		int num4 = (image != null) ? mGraphics.getImageHeight(image) : 0;
		int num5 = (image2 != null) ? mGraphics.getImageWidth(image2) : 0;
		int num6 = (image2 != null) ? mGraphics.getImageHeight(image2) : 0;
		int num7 = (num3 > 0) ? 2 : 0;
		int num8 = (num5 > 0) ? 2 : 0;
		int num9 = num3 + num7 + num + num8 + num5;
		int num10 = x;
		if (align == mFont.RIGHT)
		{
			num10 = x - num9;
		}
		else if (align == mFont.CENTER)
		{
			num10 = x - (num9 >> 1);
		}
		int num11 = num10 + num3 + num7;
		if (image != null)
		{
			g.drawImage(image, num10, y + ((num2 - num4) >> 1), mGraphics.TOP | mGraphics.LEFT);
		}
		vipNameFont.drawString(g, name, num11, y, mFont.LEFT, mFont.tahoma_7);
		if (image2 != null)
		{
			g.drawImage(image2, num11 + num + num8, y + ((num2 - num6) >> 1), mGraphics.TOP | mGraphics.LEFT);
		}
	}

	public int getClassColor()
	{
		int result = 9145227;
		if (nClass.classId == 1 || nClass.classId == 2)
		{
			result = 16711680;
		}
		else if (nClass.classId == 3 || nClass.classId == 4)
		{
			result = 33023;
		}
		else if (nClass.classId == 5 || nClass.classId == 6)
		{
			result = 7443811;
		}
		return result;
	}

	public void paintNameInSameParty(mGraphics g)
	{
		if (isPaint())
		{
			if (getMyChar().charFocus == null || !getMyChar().charFocus.Equals(this))
			{
				drawVipNameOrDefault(g, cName, cx, cy - (ch + 5 + mFont.tahoma_7.getHeight()), mFont.CENTER, mFont.tahoma_7_yellow);
			}
			else if (getMyChar().charFocus != null && getMyChar().charFocus.Equals(this))
			{
				drawVipNameOrDefault(g, cName, cx, cy - ch - mFont.tahoma_7_green.getHeight() - 10, mFont.CENTER, mFont.tahoma_7_yellow);
			}
		}
	}

	public void paintCharName_HP_MP_Overhead(mGraphics g)
	{
		heightCharName = ch + 5;
		heightCharName += ((isWolf || isMoto || isNewMount) ? 15 : 0);
		if (ID_HORSE > -1)
		{
			DataSkillEff partEff = getPartEff(ID_HORSE, true);
			if (partEff != null && partEff.isLoadData)
			{
				heightCharName += partEff.dyHorse;
			}
		}
		if (isInvisible && !me)
		{
			return;
		}
		bool flag = false;
		if (me)
		{
			if (GameScr.auto == 1)
			{
				if (!GameScr.gI().lockAutoMove)
				{
					heightCharName += mFont.tahoma_7.getHeight();
					mFont.tahoma_7_yellow.drawString(g, mResources.AUTO_FIRE, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_grey);
					heightCharName++;
				}
				else
				{
					heightCharName += mFont.tahoma_7.getHeight();
					mFont.tahoma_7_yellow.drawString(g, mResources.UNMOVE, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_grey);
					heightCharName++;
				}
			}
			else if (ColorName > 0)
			{
				flag = true;
				heightCharName += mFont.tahoma_7.getHeight();
				if (!isHuman)
				{
					drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
				}
				else
				{
					drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
				}
				heightCharName++;
			}
			else if (npcFocus == null && charFocus == null && mobFocus == null && itemFocus == null)
			{
				flag = true;
				heightCharName += mFont.tahoma_7.getHeight();
				if (!isHuman)
				{
					drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
				}
				else
				{
					drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
				}
				heightCharName++;
			}
		}
		else if (getMyChar().charFocus != null && getMyChar().charFocus.Equals(this))
		{
			flag = true;
			heightCharName += 5;
			paintHp(g, cx - 13, cy - heightCharName);
			heightCharName += mFont.tahoma_7.getHeight();
			if (!isHuman)
			{
				drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
			}
			else
			{
				drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
			}
			heightCharName++;
		}
		else if (paintName)
		{
			flag = true;
			heightCharName += mFont.tahoma_7.getHeight();
			if (!isHuman)
			{
				drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
			}
			else
			{
				drawVipNameOrDefault(g, cName, cx, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
			}
			heightCharName++;
		}
		if (charID == -getMyChar().charID)
		{
			heightCharName += color_font_name[ColorName].getHeight();
			color_font_name[ColorName].drawString(g, mResources.BY + " " + getMyChar().cName + " " + mResources.PROTECT, cx, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_grey);
			heightCharName++;
		}
		if (!cClanName.Equals(string.Empty) && flag)
		{
			heightCharName += mFont.tahoma_7.getHeight() - 1;
			int num = 0;
			if (ctypeClan > 0)
			{
				num = 5;
			}
			mFont.tahoma_7_white.drawString(g, cClanName, cx + num, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue);
			if (ctypeClan == 3)
			{
				SmallImage.drawSmallImage(g, 1215, cx - (mFont.tahoma_7_white.getWidth(cClanName) / 2 + (7 - num)), cy - heightCharName + 1, 0, mGraphics.HCENTER | mGraphics.TOP);
			}
			else if (ctypeClan == 4)
			{
				SmallImage.drawSmallImage(g, 1216, cx - (mFont.tahoma_7_white.getWidth(cClanName) / 2 + (7 - num)), cy - heightCharName + 1, 0, mGraphics.HCENTER | mGraphics.TOP);
			}
			else if (ctypeClan == 2)
			{
				SmallImage.drawSmallImage(g, 1217, cx - (mFont.tahoma_7_white.getWidth(cClanName) / 2 + (7 - num)), cy - heightCharName + 1, 0, mGraphics.HCENTER | mGraphics.TOP);
			}
			heightCharName++;
		}
		if (resultTest > 0 && resultTest < 30)
		{
			heightCharName += SmallImage.smallImg[1117][4];
			SmallImage.drawSmallImage(g, 1117, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
			heightCharName++;
		}
		else if (resultTest > 30 && resultTest < 60)
		{
			heightCharName += SmallImage.smallImg[1117][4];
			SmallImage.drawSmallImage(g, 1126, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
			heightCharName++;
		}
		else if (resultTest > 60 && resultTest < 90)
		{
			heightCharName += SmallImage.smallImg[1117][4];
			SmallImage.drawSmallImage(g, 1118, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
			heightCharName++;
		}
		else if (charID >= 0)
		{
			if (killCharId >= 0)
			{
				heightCharName += SmallImage.smallImg[1122][4];
				SmallImage.drawSmallImage(g, 1122, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == 3)
			{
				heightCharName += SmallImage.smallImg[1121][4];
				SmallImage.drawSmallImage(g, 1121, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == 2)
			{
				heightCharName += SmallImage.smallImg[1124][4];
				SmallImage.drawSmallImage(g, 1124, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_NHOM)
			{
				heightCharName += SmallImage.smallImg[1123][4];
				SmallImage.drawSmallImage(g, 1123, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE1)
			{
				heightCharName += SmallImage.smallImg[1240][4];
				SmallImage.drawSmallImage(g, 1240, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE2)
			{
				heightCharName += SmallImage.smallImg[1241][4];
				SmallImage.drawSmallImage(g, 1241, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE3)
			{
				heightCharName += SmallImage.smallImg[1241][4];
				SmallImage.drawSmallImage(g, 1123, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE4)
			{
				heightCharName += SmallImage.smallImg[1241][4];
				SmallImage.drawSmallImage(g, 3410, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (testCharId > 0)
			{
				heightCharName += SmallImage.smallImg[1116][4];
				SmallImage.drawSmallImage(g, 1116, cx, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
		}
	}

	public void loadFromServer()
	{
		for (int i = 0; i < 26; i++)
		{
			int num = getBodyPaintId() + i;
			Image image = (Image)SmallImage.imgNew.get(num + string.Empty);
			if (image == null)
			{
				SmallImage.imgNew.put(num + string.Empty, SmallImage.imgEmpty);
				Service.gI().requestIcon(num);
			}
			if (i == 25)
			{
				break;
			}
		}
	}

	public sbyte getFrameHores()
	{
		DataSkillEff partEff = getPartEff(ID_HORSE, true);
		if (partEff == null || !partEff.isLoadData)
		{
			return 0;
		}
		if (statusMe == 1 || statusMe == 6)
		{
			ActionHorse = partEff.ActionStand;
		}
		else if (statusMe == 2 || statusMe == 10)
		{
			ActionHorse = partEff.ActionMove;
		}
		else if (statusMe == 4)
		{
			ActionHorse = partEff.ActionFall;
		}
		else if (statusMe == 3)
		{
			ActionHorse = partEff.ActionJum;
		}
		else
		{
			ActionHorse = partEff.ActionStand;
		}
		if (fho >= ActionHorse.Length)
		{
			return (sbyte)(ActionHorse[ActionHorse.Length - 1] + FrameHorse * partEff.nHorseFrame);
		}
		return (sbyte)(ActionHorse[fho] + FrameHorse * partEff.nHorseFrame);
	}

	public int getFrameHorseui(int fr)
	{
		DataSkillEff partEff = getPartEff(ID_HORSE, true);
		int stride = (partEff != null && partEff.nHorseFrame > 0) ? partEff.nHorseFrame : 30;
		return fr + fHorseUI * stride;
	}

	public void updatefHorseui()
	{
		if (GameCanvas.gameTick % 3 == 0)
		{
			DataSkillEff partEff = getPartEff(ID_HORSE, true);
			if (partEff == null || !partEff.isLoadData || partEff.ActionStand == null || partEff.ActionStand.Length == 0)
			{
				fhorseui = null;
				fhorsetrangbi = 0;
			}
			else
			{
				fhorseui = partEff.ActionStand;
				fhorsetrangbi = (fhorsetrangbi + 1) % fhorseui.Length;
			}
		}
	}

	public void paintHorseUI(mGraphics g, int x, int y)
	{
		DataSkillEff partEff = getPartEff(ID_HORSE, true);
		if (partEff == null || !partEff.isLoadData || partEff.listFrame == null || partEff.listFrame.size() <= 0)
		{
			return;
		}
		int stride = (partEff.nHorseFrame > 0) ? partEff.nHorseFrame : partEff.listFrame.size();
		int num = (stride > 0) ? (partEff.listFrame.size() / stride) : 1;
		if (num <= 0)
		{
			num = 1;
		}
		if (GameCanvas.gameTick % 10 == 0)
		{
			fHorseUI = (byte)((fHorseUI + 1) % num);
		}
		int standFr = 0;
		if (partEff.ActionStand != null && partEff.ActionStand.Length > 0)
		{
			standFr = partEff.ActionStand[(GameCanvas.gameTick / 3) % partEff.ActionStand.Length];
		}
		int frameIdx = standFr + fHorseUI * stride;
		if (frameIdx < 0 || frameIdx >= partEff.listFrame.size())
		{
			frameIdx = System.Math.Max(0, System.Math.Min(standFr, partEff.listFrame.size() - 1));
		}
		partEff.paintBottomEff_new(g, x, y, frameIdx, 2);
		partEff.paintTopEff_new(g, x, y, frameIdx, 2);
	}

	public bool paintHorseUIBox(mGraphics g, int boxX, int boxY, int boxW, int boxH)
	{
		if (ID_HORSE <= -1)
		{
			return false;
		}
		DataSkillEff partEff = getPartEff(ID_HORSE, true);
		if (partEff == null || !partEff.isLoadData || partEff.listFrame == null || partEff.listFrame.size() <= 0 || partEff.smallImage == null)
		{
			return false;
		}
		ImageIcon imgIcon = GameData.getImgIcon((short)(partEff.idEff + GameData.ID_START_SKILL));
		if (imgIcon == null || imgIcon.img == null)
		{
			return false;
		}
		int stride = (partEff.nHorseFrame > 0) ? partEff.nHorseFrame : partEff.listFrame.size();
		int variants = (stride > 0) ? (partEff.listFrame.size() / stride) : 1;
		if (variants <= 0) variants = 1;
		int curVar = (GameCanvas.gameTick / 10) % variants;
		sbyte[] stand = (partEff.ActionStand != null && partEff.ActionStand.Length > 0) ? partEff.ActionStand : null;
		int baseFr = (stand != null) ? stand[(GameCanvas.gameTick / 3) % stand.Length] : 0;
		int frameIdx = baseFr + curVar * stride;
		if (frameIdx < 0 || frameIdx >= partEff.listFrame.size())
		{
			frameIdx = System.Math.Max(0, System.Math.Min(baseFr, partEff.listFrame.size() - 1));
		}

		// Compute union bounding box across stand frames (with rotale=2 mirror) for exact visual centering
		int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
		int sampleCount = (stand != null) ? stand.Length : 1;
		for (int s = 0; s < sampleCount; s++)
		{
			int sFr = (stand != null) ? (stand[s] + curVar * stride) : frameIdx;
			if (sFr < 0 || sFr >= partEff.listFrame.size()) sFr = frameIdx;
			FrameEff fe = (FrameEff)partEff.listFrame.elementAt(sFr);
			if (fe == null) continue;
			for (int layer = 0; layer < 2; layer++)
			{
				MyVector vec = (layer == 0) ? fe.listPartBottom : fe.listPartTop;
				if (vec == null) continue;
				for (int i = 0; i < vec.size(); i++)
				{
					PartFrame pf = (PartFrame)vec.elementAt(i);
					if (pf == null || pf.idSmallImg < 0 || pf.idSmallImg >= partEff.smallImage.Length) continue;
					SmallImage si = partEff.smallImage[pf.idSmallImg];
					if (si == null) continue;
					int rx = -(pf.dx + si.w);
					int ry = pf.dy;
					if (rx < minX) minX = rx;
					if (rx + si.w > maxX) maxX = rx + si.w;
					if (ry < minY) minY = ry;
					if (ry + si.h > maxY) maxY = ry + si.h;
				}
			}
		}
		if (minX >= maxX || minY >= maxY)
		{
			return false;
		}
		int drawX = boxX + boxW / 2 - (minX + maxX) / 2;
		int drawY = boxY + boxH / 2 - (minY + maxY) / 2;
		g.setClip(boxX + 1, boxY + 1, boxW - 2, boxH - 2);
		partEff.paintBottomEff_new(g, drawX, drawY, frameIdx, 2);
		partEff.paintTopEff_new(g, drawX, drawY, frameIdx, 2);
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		return true;
	}

	public int getFrameBienHinh()
	{
		if (isMoto || isWolf || isNewMount || ID_HORSE > -1)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FrameBienHinh * 30;
			}
			return fRun_PP[fBienhinh] + FrameBienHinh * 30;
		}
		return cf + FrameBienHinh * 30;
	}

	public int getFrameLeg()
	{
		if (isMoto || isWolf || isNewMount || ID_HORSE > -1)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FrameLeg * 30;
			}
			return fRun_PP[fLeg] + FrameLeg * 30;
		}
		return cf + FrameLeg * 30;
	}

	public void paintMatna(mGraphics g, int cx, int cy, int f)
	{
		if (ID_MAT_NA < 0)
		{
			return;
		}
		DataSkillEff partEff = getPartEff(ID_MAT_NA, false);
		int num = 0;
		if ((statusMe == 1 || statusMe == 6) && cf <= 1)
		{
			num = cf * f;
		}
		if (partEff == null)
		{
			return;
		}
		if (isWolf && (arrItemMounts[4].template.id == 443 || arrItemMounts[4].template.id == 523))
		{
			int num2 = -2;
			if (statusMe == 1 || statusMe == 6)
			{
				num2 = 0;
			}
			int num3 = 0;
			if (cgender == 1)
			{
				num3 = 3;
			}
			if (statusMe == 1 || statusMe == 6)
			{
				num3 = 0;
			}
			partEff.paintBottomEff_new(g, cx + num2, cy + num - getys() - num3, (statusMe != 1 && statusMe != 6) ? (5 + FrameMatna * 30) : getFrameMatna(), (cdir != 1) ? 2 : 0);
			partEff.paintTopEff_new(g, cx + num2, cy + num - getys() - num3, (statusMe != 1 && statusMe != 6) ? (5 + FrameMatna * 30) : getFrameMatna(), (cdir != 1) ? 2 : 0);
		}
		else
		{
			partEff.paintBottomEff_new(g, cx + getxs(), cy + num - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameMatna * 30) : getFrameMatna(), (cdir != 1) ? 2 : 0);
			partEff.paintTopEff_new(g, cx + getxs(), cy + num - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameMatna * 30) : getFrameMatna(), (cdir != 1) ? 2 : 0);
		}
	}

	public int getFrameMatna()
	{
		if (isMoto || isWolf || isNewMount)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FrameMatna * 30;
			}
			return fRun_PP[fMatNa] + FrameMatna * 30;
		}
		return cf + FrameMatna * 30;
	}

	public int getFrameWeapone()
	{
		if (isMoto || isWolf || isNewMount)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FrameWeaPone * 30;
			}
			return fRun_PP[fWeapone] + FrameWeaPone * 30;
		}
		return cf + FrameWeaPone * 30;
	}

	public int getFrameBody()
	{
		if (isMoto || isWolf || isNewMount)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FrameBody * 30;
			}
			return fRun_PP[fBody] + FrameBody * 30;
		}
		return cf + FrameBody * 30;
	}

	public int getFrameHair()
	{
		if (isMoto || isWolf || isNewMount)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FrameHair * 30;
			}
			return fRun_PP[fHair] + FrameHair * 30;
		}
		return cf + FrameHair * 30;
	}

	public int getFramePP()
	{
		if (isMoto || isWolf || isNewMount || ID_HORSE > -1)
		{
			if (statusMe == 1 || statusMe == 6)
			{
				return cf + FramePP * 30;
			}
			return fRun_PP[fPP] + FramePP * 30;
		}
		return cf + FramePP * 30;
	}

	public void paintLeg(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_LEG, false);
		int num = 0;
		if ((statusMe == 1 || statusMe == 6) && cf <= 1)
		{
			num = cf * f;
		}
		if (partEff != null)
		{
			partEff.paintBottomEff_new(g, cx, cy + num, (statusMe != 1 && statusMe != 6) ? (5 + FrameLeg * 30) : getFrameLeg(), (cdir != 1) ? 2 : 0);
			partEff.paintTopEff_new(g, cx, cy + num, (statusMe != 1 && statusMe != 6) ? (5 + FrameLeg * 30) : getFrameLeg(), (cdir != 1) ? 2 : 0);
		}
	}

	public int getFramePP(int fr)
	{
		return fr + fPPUI * 30;
	}

	public int getFrameHeadUI(int fr)
	{
		return fr + fHeadUI * 30;
	}

	public int getFrameBodyUI(int fr)
	{
		return fr + FbodyUI * 30;
	}

	public int getFrameLegUI(int fr)
	{
		return fr + FlegUI * 30;
	}

	public void paintPPUIBot(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_PP, false);
		if (partEff != null)
		{
			partEff.paintBottomEff_new(g, cx, cy, getFramePP(f), 0);
		}
	}

	public void paintPPUITop(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_PP, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 10 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			fPPUI = (byte)((fPPUI + 1) % num);
		}
		partEff.paintTopEff_new(g, cx, cy, getFramePP(f), 0);
	}

	public string CharCheck()
    {
        bool flag = !this.cName.StartsWith("[");
        string result;
        if (flag)
        {
            result = "";
        }
        else
        {
            result = this.cName.Substring(0, this.cName.IndexOf("]") + 1);
        }
        return result;
    }
    public string HanhTinh()
    {
        bool flag = this.cgender == 0;
        string result;
        if (flag)
        {
            result = "Boy";
        }
        else
        {
            result = "Girl";

        }
        return result;
    }

	public int getFrameWeaponUI(int fr)
	{
		return fr + fWeaponUI * 30;
	}

	public int getFrameMatNaUI(int fr)
	{
		return fr + fMatNaUI * 30;
	}

	public void paintMatNaUI(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_MAT_NA, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			fMatNaUI = (byte)((fMatNaUI + 1) % num);
		}
		partEff.paintTopEff_new(g, cx, cy, getFrameMatNaUI(f), 0);
		partEff.paintBottomEff_new(g, cx, cy, getFrameMatNaUI(f), 0);
	}

	public void paintWeaponUITop(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_WEA_PONE, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			fWeaponUI = (byte)((fWeaponUI + 1) % num);
		}
		partEff.paintTopEff_new(g, cx, cy, getFrameWeaponUI(f), 0);
	}

	public void paintWeaponUIBot(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_WEA_PONE, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			fWeaponUI = (byte)((fWeaponUI + 1) % num);
		}
		partEff.paintBottomEff_new(g, cx, cy, getFrameWeaponUI(f), 0);
	}

	public void paintHeadUI(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_HAIR, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			fHeadUI = (byte)((fHeadUI + 1) % num);
		}
		partEff.paintBottomEff_new(g, cx, cy, getFrameHeadUI(f), 0);
		partEff.paintTopEff_new(g, cx, cy, getFrameHeadUI(f), 0);
	}

	public void paintLegUI(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_LEG, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			FlegUI = (byte)((FlegUI + 1) % num);
		}
		partEff.paintBottomEff_new(g, cx, cy, getFrameLegUI(f), 0);
		partEff.paintTopEff_new(g, cx, cy, getFrameLegUI(f), 0);
	}

	public void paintBodyUI(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_Body, false);
		if (partEff == null)
		{
			return;
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			int num = partEff.listFrame.size() / 30;
			if (num == 0)
			{
				num = 1;
			}
			FbodyUI = (byte)((FbodyUI + 1) % num);
		}
		partEff.paintBottomEff_new(g, cx, cy, getFrameBodyUI(f), 0);
		partEff.paintTopEff_new(g, cx, cy, getFrameBodyUI(f), 0);
	}

	public void paintMatNaBot(mGraphics g, int cx, int cy, int f, DataSkillEff partMatNa)
	{
	}

	public void paintMatNaTop(mGraphics g, int cx, int cy, int f, DataSkillEff partMatNa)
	{
	}

	public void paintWeaponBot(mGraphics g, int cx, int cy, int f, DataSkillEff partWeapon)
	{
		int num = 0;
		if ((statusMe == 1 || statusMe == 6) && cf <= 1)
		{
			num = cf * f;
		}
		if (partWeapon == null)
		{
			return;
		}
		if (isNewMount)
		{
			int num2 = -2;
			if (cdir == 1)
			{
				num2 = 2;
			}
			if ((statusMe == 1 || statusMe == 6) && cf <= 1)
			{
				num = cf;
			}
			partWeapon.paintBottomEff_new(g, cx + getxs() + num2, cy + num - getDyHorse() + dyMount - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameWeaPone * 30) : getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else if (isWolf)
		{
			partWeapon.paintBottomEff_new(g, cx + getxs(), cy + num - getDyHorse() - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameWeaPone * 30) : getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else if (isMoto)
		{
			partWeapon.paintBottomEff_new(g, cx + getxs(), cy + num - getDyHorse() - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameWeaPone * 30) : getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else if (ID_HORSE > -1)
		{
			partWeapon.paintBottomEff_new(g, cx + getxs() + dxnewhorse, cy - getys() - getDyHorse(), getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else
		{
			partWeapon.paintBottomEff_new(g, cx + getxs(), cy - getys(), getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
	}

	public void paintWeaponTop(mGraphics g, int cx, int cy, int f, DataSkillEff partWeapon)
	{
		int num = 0;
		if ((statusMe == 1 || statusMe == 6) && cf <= 1)
		{
			num = cf * f;
		}
		if (partWeapon == null)
		{
			return;
		}
		if (isNewMount)
		{
			int num2 = -2;
			if (cdir == 1)
			{
				num2 = 2;
			}
			if ((statusMe == 1 || statusMe == 6) && cf <= 1)
			{
				num = cf;
			}
			partWeapon.paintTopEff_new(g, cx + getxs() + num2, cy + num - getDyHorse() + dyMount - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameWeaPone * 30) : getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else if (isWolf)
		{
			partWeapon.paintTopEff_new(g, cx + getxs(), cy + num - getDyHorse() - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameWeaPone * 30) : getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else if (isMoto)
		{
			partWeapon.paintTopEff_new(g, cx + getxs(), cy + num - getDyHorse() - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameWeaPone * 30) : getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else if (ID_HORSE > -1)
		{
			partWeapon.paintTopEff_new(g, cx + getxs() + dxnewhorse, cy - getys() - getDyHorse(), getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
		else
		{
			partWeapon.paintTopEff_new(g, cx + getxs(), cy - getys(), getFrameWeapone(), (cdir != 1) ? 2 : 0);
		}
	}

	public void paintBody(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_Body, false);
		int num = 0;
		if ((statusMe == 1 || statusMe == 6) && cf <= 1)
		{
			num = cf * f;
		}
		if (partEff != null)
		{
			partEff.paintBottomEff_new(g, cx + getxs(), cy + num - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameBody * 30) : getFrameBody(), (cdir != 1) ? 2 : 0);
			partEff.paintTopEff_new(g, cx + getxs(), cy + num - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameBody * 30) : getFrameBody(), (cdir != 1) ? 2 : 0);
		}
	}

	public int getys()
	{
		int result = 0;
		if (isMoto)
		{
			result = ((arrItemMounts[4].template.id != 485) ? 6 : 4);
		}
		if (isNewMount)
		{
			result = 2;
			if (statusMe == 3)
			{
				result = 4;
			}
		}
		return result;
	}

	public int getxs()
	{
		int result = 0;
		if (isWolf)
		{
			result = 3;
			if (cdir == 1)
			{
				result = -3;
			}
		}
		if (isMoto)
		{
			if (arrItemMounts[4].template.id == 485)
			{
				result = 4;
				if (cdir == 1)
				{
					result = -4;
				}
			}
			else
			{
				result = 7;
				if (cdir == 1)
				{
					result = -7;
				}
			}
		}
		if (isNewMount)
		{
			result = 1;
			if (cdir == 1)
			{
				result = -1;
			}
		}
		return result;
	}

	public void paintHair(mGraphics g, int cx, int cy, int f)
	{
		DataSkillEff partEff = getPartEff(ID_HAIR, false);
		int num = 0;
		if ((statusMe == 1 || statusMe == 6) && cf <= 1)
		{
			num = cf * f;
		}
		if (partEff != null)
		{
			partEff.paintBottomEff_new(g, cx + getxs(), cy + num - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameHair * 30) : getFrameHair(), (cdir != 1) ? 2 : 0);
			partEff.paintTopEff_new(g, cx + getxs(), cy + num - getys(), (statusMe != 1 && statusMe != 6) ? (5 + FrameHair * 30) : getFrameHair(), (cdir != 1) ? 2 : 0);
		}
	}

	public void paintPP_Bot(mGraphics g)
	{
		DataSkillEff partEff = getPartEff(ID_PP, false);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (isMoto)
		{
			if (arrItemMounts[4].template.id == 485)
			{
				num = 9;
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				if (partEff != null)
				{
					partEff.paintBottomEff_new(g, cx + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
			if (arrItemMounts[4].template.id == 524)
			{
				num = 12;
				num2 = 2;
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				if (cdir == 1)
				{
					num2 = -2;
				}
				if (partEff != null)
				{
					partEff.paintBottomEff_new(g, cx + num2 + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
		}
		else if (isWolf)
		{
			if (arrItemMounts[4].template.id == 523)
			{
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				num = 15;
				num2 = 2;
				if (cdir == 1)
				{
					num2 = -2;
				}
				if (partEff != null)
				{
					partEff.paintBottomEff_new(g, cx + num2 + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
			else if (arrItemMounts[4].template.id == 443)
			{
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				num = 15;
				num2 = 2;
				if (cdir == 1)
				{
					num2 = -2;
				}
				if (partEff != null)
				{
					partEff.paintBottomEff_new(g, cx + num2 + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
		}
		else if (isNewMount)
		{
			num = 18;
			num2 = -4;
			if ((statusMe == 1 || statusMe == 6) && cf <= 1)
			{
				num3 = cf;
			}
			if (cdir == 1)
			{
				num2 = 4;
			}
			if (partEff != null)
			{
				partEff.paintBottomEff_new(g, cx + num2 + getxs(), cy - num + dyMount + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
			}
		}
		else if (partEff != null)
		{
			partEff.paintBottomEff_new(g, cx + dxnewhorse + getxs(), cy - dynewhhorse - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
		}
	}

	public void paintPP_Top(mGraphics g)
	{
		DataSkillEff partEff = getPartEff(ID_PP, false);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (isMoto)
		{
			if (arrItemMounts[4].template.id == 485)
			{
				num = 9;
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				if (partEff != null)
				{
					partEff.paintTopEff_new(g, cx + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
			if (arrItemMounts[4].template.id == 524)
			{
				num = 12;
				num2 = 2;
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				if (cdir == 1)
				{
					num2 = -2;
				}
				if (partEff != null)
				{
					partEff.paintTopEff_new(g, cx + num2 + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
		}
		else if (isWolf)
		{
			if (arrItemMounts[4].template.id == 523)
			{
				num = 15;
				num2 = 2;
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				if (cdir == 1)
				{
					num2 = -2;
				}
				if (partEff != null)
				{
					partEff.paintTopEff_new(g, cx + num2 + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
			else if (arrItemMounts[4].template.id == 443)
			{
				if ((statusMe == 1 || statusMe == 6) && cf <= 1)
				{
					num3 = cf * 2;
				}
				num = 15;
				num2 = 2;
				if (cdir == 1)
				{
					num2 = -2;
				}
				if (partEff != null)
				{
					partEff.paintTopEff_new(g, cx + num2 + getxs(), cy - num + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
				}
			}
		}
		else if (isNewMount)
		{
			num = 18;
			num2 = -4;
			if ((statusMe == 1 || statusMe == 6) && cf <= 1)
			{
				num3 = cf;
			}
			if (cdir == 1)
			{
				num2 = 4;
			}
			if (partEff != null)
			{
				partEff.paintTopEff_new(g, cx + num2 + getxs(), cy - num + dyMount + num3 - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
			}
		}
		else if (partEff != null)
		{
			partEff.paintTopEff_new(g, cx + dxnewhorse + getxs(), cy - dynewhhorse - getys(), getFramePP(), (cdir != 1) ? 2 : 0);
		}
	}

	public int getDyHorse()
	{
		if (ID_HORSE > -1)
		{
			DataSkillEff partEff = getPartEff(ID_HORSE, true);
			if (partEff != null && partEff.isLoadData)
			{
				return partEff.dyHorse + partEff.Dy_Char[getFrameHores()];
			}
		}
		if (isWolf || isMoto || isNewMount)
		{
			return 12;
		}
		return 0;
	}

	private void paintCharWithoutSkill(mGraphics g)
	{
		try
		{
			DataSkillEff partEff = GameScr.isHideWeaponFashion ? null : getPartEff(ID_WEA_PONE, false);
			if (partEff != null && GameCanvas.gameTick % 3 == 0)
			{
				int num = partEff.listFrame.size() / 30;
				if (num == 0)
				{
					num = 1;
				}
				FrameWeaPone = (byte)((FrameWeaPone + 1) % num);
			}
			DataSkillEff partEff2 = getPartEff(ID_Bien_Hinh, false);
			if (partEff2 != null && GameCanvas.gameTick % 6 == 0)
			{
				int num2 = partEff2.listFrame.size() / 30;
				if (num2 == 0)
				{
					num2 = 1;
				}
				FrameBienHinh = (byte)((FrameBienHinh + 1) % num2);
			}
			DataSkillEff partEff3 = GameScr.isHideMask ? null : getPartEff(ID_MAT_NA, false);
			if (partEff3 != null && GameCanvas.gameTick % 6 == 0)
			{
				int num3 = partEff3.listFrame.size() / 30;
				if (num3 == 0)
				{
					num3 = 1;
				}
				FrameMatna = (byte)((FrameMatna + 1) % num3);
			}
			DataSkillEff partEff4 = getPartEff(ID_SUSANO, false);
			DataSkillEff partEff5 = getPartEff(ID_RANK, false);
			DataSkillEff partEff6 = getPartEff(ID_NAME, false);
			DataSkillEff partEff7 = GameScr.isHideFashion ? null : getPartEff(ID_LEG, false);
			if (partEff7 != null && GameCanvas.gameTick % 6 == 0)
			{
				int num4 = partEff7.listFrame.size() / 30;
				if (num4 == 0)
				{
					num4 = 1;
				}
				FrameLeg = (byte)((FrameLeg + 1) % num4);
			}
			DataSkillEff partEff8 = getPartEff(ID_HORSE, true);
			if (partEff8 != null && partEff8.isLoadData && GameCanvas.gameTick % 10 == 0)
			{
				int num5 = partEff8.listFrame.size() / partEff8.sequence.Length;
				if (num5 == 0)
				{
					num5 = 1;
				}
				FrameHorse = (byte)((FrameHorse + 1) % num5);
			}
			DataSkillEff partEff9 = GameScr.isHideFashion ? null : getPartEff(ID_Body, false);
			if (partEff9 != null && GameCanvas.gameTick % 6 == 0)
			{
				int num6 = partEff9.listFrame.size() / 30;
				if (num6 == 0)
				{
					num6 = 1;
				}
				FrameBody = (byte)((FrameBody + 1) % num6);
			}
			DataSkillEff partEff10 = GameScr.isHideFashion ? null : getPartEff(ID_HAIR, false);
			if (partEff10 != null && GameCanvas.gameTick % 6 == 0)
			{
				int num7 = partEff10.listFrame.size() / 30;
				if (num7 == 0)
				{
					num7 = 1;
				}
				FrameHair = (byte)((FrameHair + 1) % num7);
			}
			DataSkillEff partEff11 = getPartEff(ID_PP, false);
			int num9 = 0;
			int num11 = 0;
			if (partEff11 != null && GameCanvas.gameTick % 6 == 0)
			{
				int num8 = partEff11.listFrame.size() / 30;
				if (num8 == 0)
				{
					num8 = 1;
				}
				FramePP = (byte)((FramePP + 1) % num8);
			}
			int[] array = null;
			Part part = GameScr.parts[head];
			Part part2 = GameScr.parts[leg];
			Part part3 = GameScr.parts[body];
			Part part4 = GameScr.parts[wp];
			if (partEff != null)
			{
				part4 = null;
			}
			if (arrItemBody != null && arrItemBody[11] != null && arrItemBody[11].template != null && arrItemBody[11].template.part >= 0 && arrItemBody[11].template.part < GameScr.parts.Length)
			{
				part = GameScr.parts[arrItemBody[11].template.part];
				head = arrItemBody[11].template.part;
			}
			if (part.pi == null || part.pi.Length < 8)
			{
				part = getDefaultHead(cgender);
			}
			else
			{
				for (int i = 0; i < part.pi.Length; i++)
				{
					if (part.pi[i] == null || !SmallImage.isExitsImage(part.pi[i].id))
					{
						part = getDefaultHead(cgender);
						break;
					}
				}
			}
			array = ((part.pi[CharInfo[cf][0][0]].id > 4) ? getClassCoat() : null);
			if ((((statusMe == 1 || statusMe == 6) && GameCanvas.gameTick % 10 == 0) || ((statusMe == 2 || statusMe == 10) && GameCanvas.gameTick % 2 == 0) || ((statusMe == 4 || statusMe == 3) && GameCanvas.gameTick % 3 == 0)) && array != null)
			{
				tickCoat++;
				if (tickCoat > array.Length - 1)
				{
					tickCoat = 0;
				}
			}
			if (statusMe == 14)
			{
				if (isHaveNewMount())
				{
					paintBehindNewMount(g);
				}
				else if (isHaveMoto())
				{
					if (arrItemMounts[4].template.id == 485)
					{
						if (arrItemMounts[4].sys < 2)
						{
							SmallImage.drawSmallImage(g, 1800, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
						}
						else
						{
							SmallImage.drawSmallImage(g, 2063, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
						}
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						if (arrItemMounts[4].sys < 2)
						{
							SmallImage.drawSmallImage(g, 2064, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
						}
						else
						{
							SmallImage.drawSmallImage(g, 2068, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
						}
					}
				}
				SmallImage.drawSmallImage(g, 1040, cx, cy, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
			}
			else if (isInvisible)
			{
				if (me)
				{
					if (GameCanvas.gameTick % 50 == 48 || GameCanvas.gameTick % 50 == 90)
					{
						SmallImage.drawSmallImage(g, 1196, cx, cy - 18, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 1195, cx, cy - 18, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
				}
			}
			else
			{
				if (partEff4 != null)
				{
					partEff4.paintBottomEff_new(g, cx, cy - getDyHorse(), FrameSusan, (cdir != 1) ? 2 : 0);
				}
				if (partEff != null)
				{
					paintWeaponBot(g, cx, cy, 2, partEff);
				}
				if (partEff2 != null)
				{
					partEff2.paintBottomEff_new(g, cx, cy, getFrameBienHinh(), (cdir != 1) ? 2 : 0);
					partEff2.paintTopEff_new(g, cx, cy, getFrameBienHinh(), (cdir != 1) ? 2 : 0);
				}
				if (partEff8 != null)
				{
					partEff8.paintBottomEff_new(g, cx, cy, getFrameHores(), (cdir == 1) ? 2 : 0);
				}
				if (partEff5 != null)
				{
					partEff5.paintBottomEff_new(g, cx, cy - getDyHorse(), FrameRank, (cdir != 1) ? 2 : 0);
				}
				if (partEff6 != null)
				{
					partEff6.paintBottomEff_new(g, cx, cy - getDyHorse(), FrameName, 0);
				}
				paintPP_Bot(g);
				if (isMoto)
				{
					int[] array2 = geteffOngbo();
					if (array2 != null)
					{
						tickEffmoto++;
						if (tickEffmoto >= array2.Length)
						{
							tickEffmoto = 0;
						}
					}
					if (arrItemMounts[4].template.id == 485)
					{
						if (arrItemMounts[4].sys < 2)
						{
							if (statusMe == 1 || statusMe == 6)
							{
								num9 = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
								if ((partEff11 != null || partEff9 != null || partEff10 != null || partEff != null || partEff3 != null) && cf <= 1)
								{
									num9 = cf;
								}
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								num9 = ((GameCanvas.gameTick % 6 > 3) ? 1 : 0);
							}
							if (statusMe == 3)
							{
								num11 = -5 * cdir;
							}
							if (cdir == 1)
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 1711, cx, cy + 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 1710 : 1709, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
							else
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 1711, cx, cy + 2, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 1710 : 1709, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
						}
						else
						{
							if (statusMe == 1 || statusMe == 6)
							{
								num9 = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
								if ((partEff11 != null || partEff9 != null || partEff10 != null || partEff != null || partEff3 != null) && cf <= 1)
								{
									num9 = cf;
								}
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								num9 = ((GameCanvas.gameTick % 6 > 3) ? 1 : 0);
							}
							if (statusMe == 3)
							{
								num11 = -5 * cdir;
							}
							if (cdir == 1)
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2057, cx, cy + 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (!isBocdau)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2055 : 2056, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, 2057, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (statusMe == 2 && array2 != null)
								{
									SmallImage.drawSmallImage(g, array2[tickEffmoto], cx - 25, cy - 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (!isBocdau)
								{
									if (partEff10 != null)
									{
										paintHair(g, cx, cy - 8, 2);
									}
									else
									{
										SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
									}
									if (partEff9 != null)
									{
										paintBody(g, cx, cy - 8, 2);
									}
									else
									{
										SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									}
									paintMatna(g, cx, cy - 8, 2);
								}
								else
								{
									if (partEff10 != null)
									{
										paintHair(g, cx, cy - 8, 2);
									}
									else
									{
										SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir - 3, cy - 1 - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
									}
									if (partEff9 != null)
									{
										paintBody(g, cx, cy - 8, 2);
									}
									else
									{
										SmallImage.drawSmallImage(g, getBodyPaintId(), cx - 3 + dxBody * cdir, cy - 1 - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									}
									paintMatna(g, cx, cy - 8, 2);
								}
							}
							else
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2057, cx, cy + 2, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (!isBocdau)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2055 : 2056, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, 2057, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (statusMe == 2 && array2 != null)
								{
									SmallImage.drawSmallImage(g, array2[tickEffmoto], cx + 25, cy - 2, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
						}
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						if (arrItemMounts[4].sys < 2)
						{
							if (statusMe == 1 || statusMe == 6)
							{
								num9 = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
								if ((partEff11 != null || partEff9 != null || partEff10 != null || partEff != null || partEff3 != null) && cf <= 1)
								{
									num9 = cf;
								}
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								num9 = ((GameCanvas.gameTick % 6 > 3) ? 1 : 0);
							}
							if (statusMe == 3)
							{
								num11 = -5 * cdir;
							}
							if (cdir == 1)
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2066, cx, cy + 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2065 : 2064, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
							else
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2066, cx, cy + 2, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2065 : 2064, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
						}
						else if (arrItemMounts[4].sys >= 2 && arrItemMounts[4].sys < 4)
						{
							int[] effmoto = getEffmoto();
							if (effmoto != null)
							{
								tickEffmoto++;
								if (tickEffmoto >= effmoto.Length)
								{
									tickEffmoto = 0;
								}
							}
							if (statusMe == 1 || statusMe == 6)
							{
								num9 = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
								if ((partEff11 != null || partEff9 != null || partEff10 != null || partEff != null || partEff3 != null) && cf <= 1)
								{
									num9 = cf;
								}
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								num9 = ((GameCanvas.gameTick % 6 > 3) ? 1 : 0);
							}
							if (statusMe == 3)
							{
								num11 = -5 * cdir;
							}
							if (cdir == 1)
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2070, cx, cy + 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 4)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 2 || statusMe == 10)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 1 || statusMe == 6)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
							else
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2070, cx, cy + 2, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (statusMe == 4)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 2 || statusMe == 10)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 1 || statusMe == 6)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
						}
						else
						{
							int[] effmoto2 = getEffmoto();
							if (effmoto2 != null)
							{
								tickEffmoto++;
								if (tickEffmoto >= effmoto2.Length)
								{
									tickEffmoto = 0;
								}
							}
							if (statusMe == 1 || statusMe == 6)
							{
								num9 = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
								if ((partEff11 != null || partEff9 != null || partEff10 != null || partEff != null || partEff3 != null) && cf <= 1)
								{
									num9 = cf;
								}
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								num9 = ((GameCanvas.gameTick % 6 > 3) ? 1 : 0);
							}
							if (statusMe == 3)
							{
								num11 = -5 * cdir;
							}
							if (cdir == 1)
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2070, cx, cy + 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 13, cy - 17, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 24, cy + 2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 4)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 15, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 27, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 2 || statusMe == 10)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 15, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 27, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 1 || statusMe == 6)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 15, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 27, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
							else
							{
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2070, cx, cy + 2, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 12, cy - 17, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 25, cy + 3, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (statusMe == 4)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 15, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 27, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 2 || statusMe == 10)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 15, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 27, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else if (statusMe == 1 || statusMe == 6)
								{
									SmallImage.drawSmallImage(g, (num9 != 0) ? 2069 : 2068, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx - 15, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									SmallImage.drawSmallImage(g, effmoto2[tickEffmoto], cx + 27, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								if (partEff10 != null)
								{
									paintHair(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + num11 + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 + num9 + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx, cy - 8, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 8 + num9 + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx, cy - 8, 2);
							}
						}
					}
				}
				else if (isWolf)
				{
					int[] effwolf = getEffwolf();
					if (effwolf != null)
					{
						tickEffFireW++;
						if (tickEffFireW >= effwolf.Length)
						{
							tickEffFireW = 0;
						}
					}
					if (statusMe == 1 || statusMe == 6)
					{
						tickWolf = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
						if ((partEff11 != null || partEff9 != null || partEff10 != null || partEff != null || partEff3 != null) && cf <= 1)
						{
							tickWolf = cf;
						}
						dy = -tickWolf;
					}
					else if (statusMe == 2 || statusMe == 10)
					{
						if (GameCanvas.gameTick % 12 <= 3)
						{
							tickWolf = 0;
						}
						else if (GameCanvas.gameTick % 12 <= 6)
						{
							tickWolf = 1;
							dy = 2;
						}
						else if (GameCanvas.gameTick % 12 <= 9)
						{
							tickWolf = 2;
							dy = 4;
						}
						else
						{
							tickWolf = 3;
							dy = 2;
						}
					}
					int[] array3 = new int[4] { 2050, 2053, 2049, 2052 };
					int[] array4 = new int[4] { 2075, 2078, 2074, 2079 };
					int[] array5 = new int[4]
					{
						cy - 22,
						cy - 23,
						cy - 22,
						cy - 23
					};
					int[] array6 = new int[4]
					{
						cy - 22,
						cy - 23,
						cy - 22,
						cy - 22
					};
					if (statusMe == 3)
					{
						hdx = -5 * cdir;
					}
					else
					{
						hdx = -3 * cdir;
					}
					if (arrItemMounts[4].template.id == 523)
					{
						if (cdir == 1)
						{
							if (part4 != null)
							{
								SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx + CharInfo[cf][3][1] + part4.pi[CharInfo[cf][3][0]].dx, cy - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy - 10, 0, 0);
							}
							if (statusMe == 3)
							{
								SmallImage.drawSmallImage(g, 2051, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 4)
							{
								SmallImage.drawSmallImage(g, 2052, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 1 || statusMe == 6)
							{
								SmallImage.drawSmallImage(g, (tickWolf != 0) ? 2048 : 2047, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								SmallImage.drawSmallImage(g, array3[tickWolf], cx, cy - dy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							int num13 = 15;
							int num14 = 2;
							if (cdir == 1)
							{
								num14 = -2;
							}
							if (partEff10 != null)
							{
								paintHair(g, cx + num14, cy - num13, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 - hdy - dy + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
							}
							if (partEff9 != null)
							{
								paintBody(g, cx + num14, cy - num13, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 - hdy - dy + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							paintMatna(g, cx + num14, cy - num13, 2);
						}
						else
						{
							if (part4 != null)
							{
								SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx - CharInfo[cf][3][1] - part4.pi[CharInfo[cf][3][0]].dx, cy - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy - 10, 2, 24);
							}
							if (statusMe == 3)
							{
								SmallImage.drawSmallImage(g, 2051, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 4)
							{
								SmallImage.drawSmallImage(g, 2052, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 1 || statusMe == 6)
							{
								SmallImage.drawSmallImage(g, (tickWolf != 0) ? 2048 : 2047, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								SmallImage.drawSmallImage(g, array3[tickWolf], cx, cy - dy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							int num15 = 15;
							int num16 = 2;
							if (cdir == 1)
							{
								num16 = -2;
							}
							if (partEff10 != null)
							{
								paintHair(g, cx + num16, cy - num15, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 - hdy - dy + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
							}
							if (partEff9 != null)
							{
								paintBody(g, cx + num16, cy - num15, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 - hdy - dy + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							paintMatna(g, cx + num16, cy - num15, 2);
						}
					}
					else if (arrItemMounts[4].template.id == 443)
					{
						if (arrItemMounts[4].sys >= 3)
						{
							if (cdir == 1)
							{
								if (part4 != null)
								{
									SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx + CharInfo[cf][3][1] + part4.pi[CharInfo[cf][3][0]].dx, cy - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy - 10, 0, 0);
								}
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2077, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx + 21, cy - 30, 0);
								}
								else if (statusMe == 4)
								{
									SmallImage.drawSmallImage(g, 2076, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx + 21, cy - 19, 0);
								}
								else if (statusMe == 1 || statusMe == 6)
								{
									SmallImage.drawSmallImage(g, (tickWolf != 0) ? 2072 : 2073, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx + 21, cy - 19, 0);
								}
								else if (statusMe == 2 || statusMe == 10)
								{
									SmallImage.drawSmallImage(g, array4[tickWolf], cx, cy - dy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx + 21, array5[tickWolf], 0);
								}
								int num17 = 15;
								int num18 = 2;
								if (cdir == 1)
								{
									num18 = -2;
								}
								if (partEff10 != null)
								{
									paintHair(g, cx + num18, cy - num17, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 - hdy - dy + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx + num18, cy - num17, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 - hdy - dy + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx + num18, cy - num17, 2);
							}
							else
							{
								if (part4 != null)
								{
									SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx - CharInfo[cf][3][1] - part4.pi[CharInfo[cf][3][0]].dx, cy - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy - 10, 2, 24);
								}
								if (statusMe == 3)
								{
									SmallImage.drawSmallImage(g, 2077, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx - 23, cy - 30, 0);
								}
								else if (statusMe == 4)
								{
									SmallImage.drawSmallImage(g, 2076, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx - 24, cy - 20, 0);
								}
								else if (statusMe == 1 || statusMe == 6)
								{
									SmallImage.drawSmallImage(g, (tickWolf != 0) ? 2072 : 2073, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx - 24, cy - 20, 0);
								}
								else if (statusMe == 2 || statusMe == 10)
								{
									SmallImage.drawSmallImage(g, array4[tickWolf], cx, cy - dy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
									g.drawRegion(GameScr.imgMatcho, 0, tickEffWolf * 3, 3, 3, 0, cx - 24, array6[tickWolf], 0);
								}
								int num19 = 15;
								int num20 = 2;
								if (cdir == 1)
								{
									num20 = -2;
								}
								if (partEff10 != null)
								{
									paintHair(g, cx + num20, cy - num19, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 - hdy - dy + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
								}
								if (partEff9 != null)
								{
									paintBody(g, cx + num20, cy - num19, 2);
								}
								else
								{
									SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 - hdy - dy + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								paintMatna(g, cx + num20, cy - num19, 2);
							}
						}
						else if (cdir == 1)
						{
							if (part4 != null)
							{
								SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx + CharInfo[cf][3][1] + part4.pi[CharInfo[cf][3][0]].dx, cy - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy - 10, 0, 0);
							}
							if (statusMe == 3)
							{
								SmallImage.drawSmallImage(g, 1716, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 4)
							{
								SmallImage.drawSmallImage(g, 1717, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 1 || statusMe == 6)
							{
								SmallImage.drawSmallImage(g, (tickWolf != 0) ? 1713 : 1712, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								SmallImage.drawSmallImage(g, idWolfW[tickWolf], cx, cy - dy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							int num21 = 14;
							int num22 = 2;
							if (cdir == 1)
							{
								num22 = -2;
							}
							if (partEff10 != null)
							{
								paintHair(g, cx + num22, cy - num21, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 - hdy - dy + dyHead, 0, mGraphics.TOP | mGraphics.HCENTER);
							}
							if (partEff9 != null)
							{
								paintBody(g, cx + num22, cy - num21, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 - hdy - dy + dyBody, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							paintMatna(g, cx + num22, cy - num21, 2);
						}
						else
						{
							if (part4 != null)
							{
								SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx - CharInfo[cf][3][1] - part4.pi[CharInfo[cf][3][0]].dx, cy - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy - 10, 2, 24);
							}
							if (statusMe == 3)
							{
								SmallImage.drawSmallImage(g, 1716, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 4)
							{
								SmallImage.drawSmallImage(g, 1717, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 1 || statusMe == 6)
							{
								SmallImage.drawSmallImage(g, (tickWolf != 0) ? 1713 : 1712, cx, cy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							else if (statusMe == 2 || statusMe == 10)
							{
								SmallImage.drawSmallImage(g, idWolfW[tickWolf], cx, cy - dy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							int num23 = 14;
							int num24 = 2;
							if (cdir == 1)
							{
								num24 = -2;
							}
							if (partEff10 != null)
							{
								paintHair(g, cx - num24, cy - num23, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + part.pi[CharInfo[0][0][0]].dy - 12 - hdy - dy + dyHead, 2, mGraphics.TOP | mGraphics.HCENTER);
							}
							if (partEff9 != null)
							{
								paintBody(g, cx + num24, cy - num23, 2);
							}
							else
							{
								SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 - hdy - dy + dyBody, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
							}
							paintMatna(g, cx + num24, cy - num23, 2);
						}
					}
				}
				else
				{
					int transform = 2;
					int anchor = 24;
					if (cdir == 1)
					{
						transform = 0;
						anchor = 0;
					}
					if (isNewMount)
					{
						paintNewMount(g, part4, part, array, partEff3);
						if (partEff4 != null)
						{
							partEff4.paintTopEff_new(g, cx, cy - getDyHorse(), FrameSusan, (cdir != 1) ? 2 : 0);
						}
						paintPP_Top(g);
						if (partEff6 != null)
						{
							partEff6.paintTopEff_new(g, cx, cy - getDyHorse(), FrameName, 0);
						}
						if (partEff5 != null)
						{
							partEff5.paintTopEff_new(g, cx, cy - getDyHorse(), FrameRank, (cdir != 1) ? 2 : 0);
						}
						if (partEff != null)
						{
							paintWeaponTop(g, cx, cy, 2, partEff);
						}
						return;
					}
					if (isMotoBehind && !GameScr.isHideMount)
					{
						if (isHaveNewMount())
						{
							paintBehindNewMount(g);
						}
						else if (!isMoto && !isWolf)
						{
							if (arrItemMounts[4].template.id == 485)
							{
								if (arrItemMounts[4].sys <= 1)
								{
									SmallImage.drawSmallImage(g, 1800, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, 2063, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
							}
							else if (arrItemMounts[4].template.id == 524)
							{
								if (arrItemMounts[4].sys <= 1)
								{
									SmallImage.drawSmallImage(g, 2067, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
								else
								{
									SmallImage.drawSmallImage(g, 2071, lcx, lcy, 2, mGraphics.BOTTOM | mGraphics.HCENTER);
								}
							}
						}
					}
					if (array != null && partEff11 == null)
					{
						SmallImage.drawSmallImage(g, array[tickCoat], cx + dxnewhorse - 7 * cdir, cy - dynewhhorse - 18, transform, mGraphics.TOP | mGraphics.HCENTER);
					}
					if (part4 != null)
					{
						SmallImage.drawSmallImage(g, part4.pi[CharInfo[cf][3][0]].id, cx + dxnewhorse + (CharInfo[cf][3][1] + part4.pi[CharInfo[cf][3][0]].dx) * cdir, cy - dynewhhorse - CharInfo[cf][3][2] + part4.pi[CharInfo[cf][3][0]].dy, transform, anchor);
					}
					if (partEff8 == null)
					{
						if (partEff7 != null)
						{
							partEff7.paintBottomEff_new(g, cx, cy, getFrameLeg(), (cdir != 1) ? 2 : 0);
							partEff7.paintTopEff_new(g, cx, cy, getFrameLeg(), (cdir != 1) ? 2 : 0);
						}
						else
						{
							SmallImage.drawSmallImage(g, part2.pi[CharInfo[cf][1][0]].id, cx + (CharInfo[cf][1][1] + part2.pi[CharInfo[cf][1][0]].dx) * cdir, cy - CharInfo[cf][1][2] + part2.pi[CharInfo[cf][1][0]].dy, transform, anchor);
						}
					}
					if (statusMe != 2)
					{
						paintClanEffect(g, cx + 7 * cdir, cy - 2 - getDyHorse());
					}
					if (statusMe != 1 && statusMe != 6)
					{
						if (partEff10 != null)
						{
							partEff10.paintBottomEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameHair(), (cdir != 1) ? 2 : 0);
							partEff10.paintTopEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameHair(), (cdir != 1) ? 2 : 0);
						}
						else
						{
							SmallImage.drawSmallImage(g, part.pi[CharInfo[cf][0][0]].id, cx + dxnewhorse + (CharInfo[cf][0][1] + part.pi[CharInfo[cf][0][0]].dx) * cdir, cy - dynewhhorse - CharInfo[cf][0][2] + part.pi[CharInfo[cf][0][0]].dy, transform, anchor);
						}
					}
					if (partEff9 != null)
					{
						partEff9.paintBottomEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameBody(), (cdir != 1) ? 2 : 0);
						partEff9.paintTopEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameBody(), (cdir != 1) ? 2 : 0);
					}
					else
					{
						SmallImage.drawSmallImage(g, part3.pi[CharInfo[cf][2][0]].id, cx + dxnewhorse + (CharInfo[cf][2][1] + part3.pi[CharInfo[cf][2][0]].dx) * cdir, cy - CharInfo[cf][2][2] + part3.pi[CharInfo[cf][2][0]].dy - dynewhhorse, transform, anchor);
					}
					if (statusMe == 1 || statusMe == 6)
					{
						if (partEff10 != null)
						{
							partEff10.paintBottomEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameHair(), (cdir != 1) ? 2 : 0);
							partEff10.paintTopEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameHair(), (cdir != 1) ? 2 : 0);
						}
						else
						{
							SmallImage.drawSmallImage(g, part.pi[CharInfo[cf][0][0]].id, cx + dxnewhorse + (CharInfo[cf][0][1] + part.pi[CharInfo[cf][0][0]].dx) * cdir, cy - dynewhhorse - CharInfo[cf][0][2] + part.pi[CharInfo[cf][0][0]].dy, transform, anchor);
						}
					}
					if (partEff3 != null)
					{
						partEff3.paintBottomEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameMatna(), (cdir != 1) ? 2 : 0);
						partEff3.paintTopEff_new(g, cx + dxnewhorse, cy - dynewhhorse, getFrameMatna(), (cdir != 1) ? 2 : 0);
					}
					if (statusMe == 2)
					{
						paintClanEffectRun(g, cx - 14 * cdir, cy - 2 - getDyHorse());
						paintClanEffect2(g, cx + 7 * cdir, cy - 2 - getDyHorse());
					}
					else
					{
						paintClanEffect(g, cx - 7 * cdir, cy - 2 - getDyHorse());
						paintClanEffect2(g, cx + 11 * cdir, cy - 2 - getDyHorse());
					}
				}
				if (partEff8 != null)
				{
					partEff8.paintTopEff_new(g, cx, cy, getFrameHores(), (cdir == 1) ? 2 : 0);
				}
				if (partEff4 != null)
				{
					partEff4.paintTopEff_new(g, cx, cy - getDyHorse(), FrameSusan, (cdir != 1) ? 2 : 0);
				}
				paintPP_Top(g);
				if (partEff6 != null)
				{
					partEff6.paintTopEff_new(g, cx, cy - getDyHorse(), FrameName, 0);
				}
				if (partEff5 != null)
				{
					partEff5.paintTopEff_new(g, cx, cy - getDyHorse(), FrameRank, (cdir != 1) ? 2 : 0);
				}
				if (partEff != null)
				{
					paintWeaponTop(g, cx, cy, 2, partEff);
				}
			}
			if (isLockAttack)
			{
				SmallImage.drawSmallImage(g, 290, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
			}
		}
		catch (Exception)
		{
		}
	}

	private int getLegId()
	{
		CharPartInfo charPartInfo = (CharPartInfo)CharPartInfo.head_jump.get(leg + string.Empty);
		if (charPartInfo != null)
		{
			return charPartInfo.idSmall;
		}
		switch (leg)
		{
		case 0:
			return 26;
		case 4:
			return 58;
		case 6:
			return 86;
		case 8:
			return 114;
		case 9:
			return 123;
		case 17:
			return 353;
		case 19:
			return 379;
		case 21:
			return 405;
		case 30:
			return 484;
		case 33:
			return 518;
		case 35:
			return 544;
		case 37:
			return 571;
		case 39:
			return 810;
		case 43:
			return 982;
		case 95:
			return 1156;
		case 142:
			return 1360;
		case 155:
			return 1494;
		case 157:
			return 1519;
		default:
			return 26;
		}
	}

	private int[] getClanEffect()
	{
		if (statusMe != 6 && statusMe != 1 && statusMe != 2 && statusMe != 10 && statusMe != 11)
		{
			return null;
		}
		int[] result = null;
		if (me)
		{
			if (arrItemBody[13] != null)
			{
				if (arrItemBody[13].template.id == 425)
				{
					result = new int[5] { 1687, 1688, 1689, 1690, 1691 };
				}
				else if (arrItemBody[13].template.id == 426)
				{
					result = new int[5] { 1682, 1683, 1684, 1685, 1686 };
				}
				else if (arrItemBody[13].template.id == 427)
				{
					result = new int[5] { 1677, 1678, 1679, 1680, 1681 };
				}
			}
		}
		else
		{
			if (glove == -1)
			{
				return null;
			}
			if (glove == 425)
			{
				result = new int[5] { 1687, 1688, 1689, 1690, 1691 };
			}
			else if (glove == 426)
			{
				result = new int[5] { 1682, 1683, 1684, 1685, 1686 };
			}
			else if (glove == 427)
			{
				result = new int[5] { 1677, 1678, 1679, 1680, 1681 };
			}
		}
		return result;
	}

	public void paintClanEffect(mGraphics g, int x, int y)
	{
		int[] clanEffect = getClanEffect();
		if (clanEffect != null)
		{
			int transform = 0;
			if (statusMe == 2)
			{
				transform = ((cdir != 1) ? 5 : 6);
			}
			int num = GameCanvas.gameTick % 13;
			if (num > 9)
			{
				SmallImage.drawSmallImage(g, clanEffect[0], x, y, transform, mGraphics.HCENTER | mGraphics.BOTTOM);
			}
			else if (num > 6)
			{
				SmallImage.drawSmallImage(g, clanEffect[1], x, y, transform, mGraphics.HCENTER | mGraphics.BOTTOM);
			}
			else if (num > 3)
			{
				SmallImage.drawSmallImage(g, clanEffect[2], x - 2, y, transform, mGraphics.HCENTER | mGraphics.BOTTOM);
			}
			else
			{
				SmallImage.drawSmallImage(g, clanEffect[3], x - 2, y, transform, mGraphics.HCENTER | mGraphics.BOTTOM);
			}
		}
	}

	private void paintClanEffectRun(mGraphics g, int x, int y)
	{
		int[] clanEffect = getClanEffect();
		if (clanEffect != null)
		{
			int transform = ((cdir != 1) ? 5 : 6);
			int anchor = ((cdir != -1) ? (mGraphics.BOTTOM | mGraphics.LEFT) : (mGraphics.BOTTOM | mGraphics.RIGHT));
			int num = GameCanvas.gameTick % 13;
			if (num > 9)
			{
				SmallImage.drawSmallImage(g, clanEffect[0], x, y, transform, anchor);
			}
			else if (num > 6)
			{
				SmallImage.drawSmallImage(g, clanEffect[1], x, y, transform, anchor);
			}
			else if (num > 3)
			{
				SmallImage.drawSmallImage(g, clanEffect[2], x, y, transform, anchor);
			}
			else
			{
				SmallImage.drawSmallImage(g, clanEffect[3], x, y, transform, anchor);
			}
		}
	}

	public void paintClanEffect2(mGraphics g, int x, int y)
	{
		int[] clanEffect = getClanEffect();
		if (clanEffect != null)
		{
			SmallImage.drawSmallImage(g, clanEffect[4], x - 2, y, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
		}
	}

	private void paintCharWithSkill(mGraphics g)
	{
		try
		{
			SkillInfoPaint[] array = skillInfoPaint1();
			cf = array[indexSkill].status;
			if (array[indexSkill].effS0Id != 0)
			{
				eff0 = GameScr.efs[array[indexSkill].effS0Id - 1];
				i0 = (dx0 = (dy0 = 0));
			}
			if (array[indexSkill].effS1Id != 0)
			{
				eff1 = GameScr.efs[array[indexSkill].effS1Id - 1];
				i1 = (dx1 = (dy1 = 0));
			}
			if (array[indexSkill].effS2Id != 0)
			{
				eff2 = GameScr.efs[array[indexSkill].effS2Id - 1];
				i2 = (dx2 = (dy2 = 0));
			}
			SkillInfoPaint[] array2 = array;
			if (array2 != null && array2[indexSkill] != null && array2[indexSkill].arrowId != 0)
			{
				arr = new Arrow(this, GameScr.arrs[array2[indexSkill].arrowId - 1]);
				akVisualAttackArrow = akAttackVisualOnly ? arr : null;
				arr.life = 10;
				arr.ax = cx + array2[indexSkill].adx;
				arr.ay = cy + array2[indexSkill].ady;
			}
			paintCharWithoutSkill(g);
			if (cdir == 1)
			{
				if (eff0 != null)
				{
					if (dx0 == 0)
					{
						dx0 = array[indexSkill].e0dx;
					}
					if (dy0 == 0)
					{
						dy0 = array[indexSkill].e0dy;
					}
					SmallImage.drawSmallImage(g, eff0.arrEfInfo[i0].idImg, cx + dx0 + eff0.arrEfInfo[i0].dx, cy + dy0 + eff0.arrEfInfo[i0].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					i0++;
					if (i0 >= eff0.arrEfInfo.Length)
					{
						eff0 = null;
						i0 = (dx0 = (dy0 = 0));
					}
				}
				if (eff1 != null)
				{
					if (dx1 == 0)
					{
						dx1 = array[indexSkill].e1dx;
					}
					if (dy1 == 0)
					{
						dy1 = array[indexSkill].e1dy;
					}
					SmallImage.drawSmallImage(g, eff1.arrEfInfo[i1].idImg, cx + dx1 + eff1.arrEfInfo[i1].dx, cy + dy1 + eff1.arrEfInfo[i1].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					i1++;
					if (i1 >= eff1.arrEfInfo.Length)
					{
						eff1 = null;
						i1 = (dx1 = (dy1 = 0));
					}
				}
				if (eff2 != null)
				{
					if (dx2 == 0)
					{
						dx2 = array[indexSkill].e2dx;
					}
					if (dy2 == 0)
					{
						dy2 = array[indexSkill].e2dy;
					}
					SmallImage.drawSmallImage(g, eff2.arrEfInfo[i2].idImg, cx + dx2 + eff2.arrEfInfo[i2].dx, cy + dy2 + eff2.arrEfInfo[i2].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					i2++;
					if (eff2.arrEfInfo != null && i2 >= eff2.arrEfInfo.Length)
					{
						eff2 = null;
						i2 = (dx2 = (dy2 = 0));
					}
				}
			}
			else
			{
				if (eff0 != null)
				{
					if (dx0 == 0)
					{
						dx0 = array[indexSkill].e0dx;
					}
					if (dy0 == 0)
					{
						dy0 = array[indexSkill].e0dy;
					}
					SmallImage.drawSmallImage(g, eff0.arrEfInfo[i0].idImg, cx - dx0 - eff0.arrEfInfo[i0].dx, cy + dy0 + eff0.arrEfInfo[i0].dy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
					i0++;
					if (i0 >= eff0.arrEfInfo.Length)
					{
						eff0 = null;
						i0 = 0;
						dx0 = 0;
						dy0 = 0;
					}
				}
				if (eff1 != null)
				{
					if (dx1 == 0)
					{
						dx1 = array[indexSkill].e1dx;
					}
					if (dy1 == 0)
					{
						dy1 = array[indexSkill].e1dy;
					}
					SmallImage.drawSmallImage(g, eff1.arrEfInfo[i1].idImg, cx - dx1 - eff1.arrEfInfo[i1].dx, cy + dy1 + eff1.arrEfInfo[i1].dy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
					i1++;
					if (i1 >= eff1.arrEfInfo.Length)
					{
						eff1 = null;
						i1 = 0;
						dx1 = 0;
						dy1 = 0;
					}
				}
				if (eff2 != null)
				{
					if (dx2 == 0)
					{
						dx2 = array[indexSkill].e2dx;
					}
					if (dy2 == 0)
					{
						dy2 = array[indexSkill].e2dy;
					}
					SmallImage.drawSmallImage(g, eff2.arrEfInfo[i2].idImg, cx - dx2 - eff2.arrEfInfo[i2].dx, cy + dy2 + eff2.arrEfInfo[i2].dy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
					i2++;
					if (eff2.arrEfInfo != null && i2 >= eff2.arrEfInfo.Length)
					{
						eff2 = null;
						i2 = 0;
						dx2 = 0;
						dy2 = 0;
					}
				}
			}
			indexSkill++;
		}
		catch (Exception)
		{
		}
	}

	public static bool isCharInScreen(Char c)
	{
		int cmx = GameScr.cmx;
		int num = GameScr.cmx + GameCanvas.w;
		int num2 = GameScr.cmy + 10;
		int num3 = GameScr.cmy + GameScr.gH;
		if (c.statusMe != 15 && !c.isInvisible && cmx <= c.cx && c.cx <= num && num2 <= c.cy && c.cy <= num3)
		{
			return true;
		}
		return false;
	}

	public void callEff(int effId)
	{
		indexEff = 0;
		eff = GameScr.efs[effId];
	}

	public void callEffTask(int effId)
	{
		indexEffTask = 0;
		effTask = GameScr.efs[effId];
	}
}
