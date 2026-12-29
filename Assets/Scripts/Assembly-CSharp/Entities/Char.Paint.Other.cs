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
		var fast = ALL_PART_EFF_FAST;
		if (!fast.TryGetValue(id, out DataSkillEff dataSkillEff) || dataSkillEff == null)
		{
			dataSkillEff = new DataSkillEff(id, ishorse);
			fast[id] = dataSkillEff;
			ALL_PART_EFF.put(id.ToString(), dataSkillEff);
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
		long nowSec = mSystem.currentTimeMillis() / 1000;
		var fast = ALL_PART_EFF_FAST;
		if (fast.Count == 0)
		{
			return;
		}
		System.Collections.Generic.List<short> expired = null;
		foreach (var kv in fast)
		{
			DataSkillEff eff = kv.Value;
			if (eff == null || nowSec - eff.timeRemove > 60)
			{
				if (expired == null) expired = new System.Collections.Generic.List<short>(4);
				expired.Add(kv.Key);
			}
		}
		if (expired != null)
		{
			for (int i = 0; i < expired.Count; i++)
			{
				short k = expired[i];
				fast.Remove(k);
				ALL_PART_EFF.remove(k.ToString());
			}
		}
	}

	private int _lastOverheadExtraHeight;

	public int getOverheadBaseHeight()
	{
		bool isSpine = !isMoto && !isWolf && !isNewMount && ID_Bien_Hinh < 0 && global::CharSpineRenderer.ShouldUseSpineChar(this);
		return ch + (isSpine ? 24 : 14);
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
		getEffectiveVisualOffset(out int effRiderDx, out int effRiderDy);
		heightCharName = getOverheadBaseHeight() + effRiderDy + _lastOverheadExtraHeight;
		paintBottomDataEff(g, cx, cy, -heightCharName, cdir, ch, effRiderDy, effRiderDx);
		if (statusMe == 15 || (moveFast != null && moveFast[0] > 0))
		{
			return;
		}
		if (statusMe == 1 || statusMe == 6)
		{
			paint_No(g);
		}
		if (!isSwordFlying)
		{
			FlySwordVisuals.PaintOnBack(g, this);
		}
		paintCharName_HP_MP_Overhead(g);
		int appliedFlyBobY = 0;
		if (isSwordFlying)
		{
			appliedFlyBobY = UnityEngine.Mathf.RoundToInt(FlySwordVisuals.GetCurrentFlyHoverBob(this));
			FlySwordVisuals.PaintUnderFeet(g, this, appliedFlyBobY);
		}
		short savedHorse = ID_HORSE;
		bool appliedSwordTilt = false;
		if (isSwordFlying)
		{
			ID_HORSE = -1;
			if (appliedFlyBobY != 0)
			{
				g.translate(0, appliedFlyBobY);
			}
			if (UnityEngine.Mathf.Abs(flySwordSmoothPitch) > 0.05f)
			{
				g.pushRotation(cx, cy, flySwordSmoothPitch);
				appliedSwordTilt = true;
			}
		}
		try
		{
			if (skillPaint != null && indexSkill < skillInfoPaint1().Length)
			{
				paintCharWithSkill(g);
			}
			else
			{
				paintCharWithoutSkill(g);
			}
		}
		finally
		{
			if (appliedSwordTilt)
			{
				g.popRotation();
			}
			if (appliedFlyBobY != 0)
			{
				g.translate(0, -appliedFlyBobY);
			}
			ID_HORSE = savedHorse;
		}
		FlySwordVisuals.PaintForeground(g, this, appliedFlyBobY);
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
					effPaints[i].eChar.getEffectiveVisualOffset(out int tcDx, out int tcDy);
					if (!effPaints[i].isFly)
					{
						if (effPaints[i].eChar.charID >= 0)
						{
							effPaints[i].eChar.doInjure();
						}
						GameScr.startSplash(effPaints[i].eChar.cx + tcDx, effPaints[i].eChar.cy - tcDy - (effPaints[i].eChar.ch >> 1), cdir);
						effPaints[i].isFly = true;
					}
					SmallImage.drawSmallImage(g, effPaints[i].getImgId(), effPaints[i].eChar.cx + tcDx, effPaints[i].eChar.cy - tcDy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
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
			SmallImage.drawSmallImage(g, eff.arrEfInfo[indexEff].idImg, cx + effRiderDx + eff.arrEfInfo[indexEff].dx, cy - effRiderDy + eff.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
			SmallImage.drawSmallImage(g, effTask.arrEfInfo[indexEffTask].idImg, cx + effRiderDx + effTask.arrEfInfo[indexEffTask].dx, cy - effRiderDy + effTask.arrEfInfo[indexEffTask].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
				SmallImage.drawSmallImage(g, 1366, cx + effRiderDx, cy - effRiderDy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else if (count < 4)
			{
				SmallImage.drawSmallImage(g, 1367, cx + effRiderDx, cy - effRiderDy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else if (count < 8)
			{
				SmallImage.drawSmallImage(g, 1368, cx + effRiderDx, cy - effRiderDy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else if (GameCanvas.gameTick % 2 == 0)
			{
				SmallImage.drawSmallImage(g, 1369, cx + effRiderDx, cy - effRiderDy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else
			{
				SmallImage.drawSmallImage(g, 1370, cx + effRiderDx, cy - effRiderDy - chh, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
		paintTopDataEff(g, cx, cy, -heightCharName, cdir, ch, effRiderDy, effRiderDx);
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
			getEffectiveVisualOffset(out int effDx, out int effDy);
			int nameX = cx + effDx;
			int nameBaseY = cy - effDy;
			int overheadBase = getOverheadBaseHeight();
			if (getMyChar().charFocus == null || !getMyChar().charFocus.Equals(this))
			{
				drawVipNameOrDefault(g, cName, nameX, nameBaseY - (overheadBase + mFont.tahoma_7.getHeight()), mFont.CENTER, mFont.tahoma_7_yellow);
			}
			else if (getMyChar().charFocus != null && getMyChar().charFocus.Equals(this))
			{
				drawVipNameOrDefault(g, cName, nameX, nameBaseY - overheadBase - mFont.tahoma_7_green.getHeight() - 5, mFont.CENTER, mFont.tahoma_7_yellow);
			}
		}
	}

	public void paintCharName_HP_MP_Overhead(mGraphics g)
	{
		getEffectiveVisualOffset(out int effDx, out int effDy);
		int nameX = cx + effDx;
		int baseOverhead = getOverheadBaseHeight() + effDy;
		heightCharName = baseOverhead;
		if (isInvisible && !me)
		{
			_lastOverheadExtraHeight = 0;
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
					mFont.tahoma_7_yellow.drawString(g, mResources.AUTO_FIRE, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_grey);
					heightCharName++;
				}
				else
				{
					heightCharName += mFont.tahoma_7.getHeight();
					mFont.tahoma_7_yellow.drawString(g, mResources.UNMOVE, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_grey);
					heightCharName++;
				}
			}
			else if (ColorName > 0)
			{
				flag = true;
				heightCharName += mFont.tahoma_7.getHeight();
				if (!isHuman)
				{
					drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
				}
				else
				{
					drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
				}
				heightCharName++;
			}
			else if (npcFocus == null && charFocus == null && mobFocus == null && itemFocus == null)
			{
				flag = true;
				heightCharName += mFont.tahoma_7.getHeight();
				if (!isHuman)
				{
					drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
				}
				else
				{
					drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
				}
				heightCharName++;
			}
		}
		else if (getMyChar().charFocus != null && getMyChar().charFocus.Equals(this))
		{
			flag = true;
			heightCharName += 5;
			paintHp(g, nameX - 13, cy - heightCharName);
			heightCharName += mFont.tahoma_7.getHeight();
			if (!isHuman)
			{
				drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
			}
			else
			{
				drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
			}
			heightCharName++;
		}
		else if (paintName)
		{
			flag = true;
			heightCharName += mFont.tahoma_7.getHeight();
			if (!isHuman)
			{
				drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue1);
			}
			else
			{
				drawVipNameOrDefault(g, cName, nameX, cy - heightCharName, mFont.CENTER, color_font_name[ColorName]);
			}
			heightCharName++;
		}
		if (charID == -getMyChar().charID)
		{
			heightCharName += color_font_name[ColorName].getHeight();
			color_font_name[ColorName].drawString(g, mResources.BY + " " + getMyChar().cName + " " + mResources.PROTECT, nameX, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_grey);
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
			mFont.tahoma_7_white.drawString(g, cClanName, nameX + num, cy - heightCharName, mFont.CENTER, mFont.tahoma_7_blue);
			if (ctypeClan == 3)
			{
				SmallImage.drawSmallImage(g, 1215, nameX - (mFont.tahoma_7_white.getWidth(cClanName) / 2 + (7 - num)), cy - heightCharName + 1, 0, mGraphics.HCENTER | mGraphics.TOP);
			}
			else if (ctypeClan == 4)
			{
				SmallImage.drawSmallImage(g, 1216, nameX - (mFont.tahoma_7_white.getWidth(cClanName) / 2 + (7 - num)), cy - heightCharName + 1, 0, mGraphics.HCENTER | mGraphics.TOP);
			}
			else if (ctypeClan == 2)
			{
				SmallImage.drawSmallImage(g, 1217, nameX - (mFont.tahoma_7_white.getWidth(cClanName) / 2 + (7 - num)), cy - heightCharName + 1, 0, mGraphics.HCENTER | mGraphics.TOP);
			}
			heightCharName++;
		}
		if (resultTest > 0 && resultTest < 30)
		{
			heightCharName += SmallImage.smallImg[1117][4];
			SmallImage.drawSmallImage(g, 1117, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
			heightCharName++;
		}
		else if (resultTest > 30 && resultTest < 60)
		{
			heightCharName += SmallImage.smallImg[1117][4];
			SmallImage.drawSmallImage(g, 1126, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
			heightCharName++;
		}
		else if (resultTest > 60 && resultTest < 90)
		{
			heightCharName += SmallImage.smallImg[1117][4];
			SmallImage.drawSmallImage(g, 1118, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
			heightCharName++;
		}
		else if (charID >= 0)
		{
			if (killCharId >= 0)
			{
				heightCharName += SmallImage.smallImg[1122][4];
				SmallImage.drawSmallImage(g, 1122, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == 3)
			{
				heightCharName += SmallImage.smallImg[1121][4];
				SmallImage.drawSmallImage(g, 1121, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == 2)
			{
				heightCharName += SmallImage.smallImg[1124][4];
				SmallImage.drawSmallImage(g, 1124, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_NHOM)
			{
				heightCharName += SmallImage.smallImg[1123][4];
				SmallImage.drawSmallImage(g, 1123, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE1)
			{
				heightCharName += SmallImage.smallImg[1240][4];
				SmallImage.drawSmallImage(g, 1240, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE2)
			{
				heightCharName += SmallImage.smallImg[1241][4];
				SmallImage.drawSmallImage(g, 1241, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE3)
			{
				heightCharName += SmallImage.smallImg[1241][4];
				SmallImage.drawSmallImage(g, 1123, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (cTypePk == PK_PHE4)
			{
				heightCharName += SmallImage.smallImg[1241][4];
				SmallImage.drawSmallImage(g, 3410, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
			else if (testCharId > 0)
			{
				heightCharName += SmallImage.smallImg[1116][4];
				SmallImage.drawSmallImage(g, 1116, nameX, cy - heightCharName, 0, mGraphics.HCENTER | mGraphics.TOP);
				heightCharName++;
			}
		}
		_lastOverheadExtraHeight = UnityEngine.Mathf.Max(0, heightCharName - baseOverhead);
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
}
