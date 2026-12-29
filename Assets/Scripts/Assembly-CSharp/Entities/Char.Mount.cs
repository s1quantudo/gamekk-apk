using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	public void updateNew_MobVithu()
	{
		if (mobVithu != null)
		{
			mobVithu.owner = this;
		}
		if (mobVithu.getTemplate() != null && mobVithu.getTemplate().typeFly == 1)
		{
			int riderDy = getDyHorse();
			if (Mob.getDistance(mobVithu.x, mobVithu.y, cx, cy - riderDy) > Mob.arrMobTemplate[mobVithu.templateId].rangeMove + 100)
			{
				mobVithu.xFirst = cx + (3 - GameCanvas.gameTick % 6) * 6;
				mobVithu.yFirst = cy - riderDy - 60;
				int num = mobVithu.xFirst - mobVithu.x;
				int num2 = mobVithu.yFirst - mobVithu.y;
				if (num > 50 || num < -50)
				{
					mobVithu.x += num / 10;
				}
				if (num2 > 50 || num2 < -50)
				{
					mobVithu.y += num2 / 10;
				}
			}
			mobVithu.update();
			return;
		}
		if (mobVithu.status != 3)
		{
			if (cdir == -1)
			{
				mobVithu.xFirst = cx + 20;
				mobVithu.yFirst = cy;
				mobVithu.dir = cdir;
				mobVithu.y = cy - 20;
			}
			else
			{
				mobVithu.xFirst = cx - 20;
				mobVithu.yFirst = cy;
				mobVithu.dir = cdir;
				mobVithu.y = cy - 20;
			}
			int num3 = mobVithu.xFirst - mobVithu.x;
			int num4 = mobVithu.yFirst - mobVithu.y;
			if (num3 > 50 || num3 < -50)
			{
				mobVithu.x += num3 / 10;
			}
			else
			{
				mobVithu.x += num3;
			}
			if (num4 > 50 || num4 < -50)
			{
				mobVithu.y += num4 / 10;
			}
		}
		mobVithu.update();
	}

	public void updateNew_NobMe()
	{
		if (mobMe != null)
		{
			mobMe.owner = this;
		}
		getEffectiveVisualOffset(out _, out int petDy);
		if (mobMe.templateId == 122 || mobMe.templateId == 70 || (mobMe.getTemplate() != null && mobMe.getTemplate().typeFly == 1))
		{
			if (mobMe.status != 3)
			{
				mobMe.xFirst = cx + (3 - GameCanvas.gameTick % 6) * 6;
				mobMe.yFirst = cy - petDy - 74;
			}
			mobMe.update();
			return;
		}
		if (mobMe.status != 3)
		{
			if (cdir == -1)
			{
				mobMe.xFirst = cx + 20;
				mobMe.yFirst = cy - petDy - 34;
				mobMe.dir = cdir;
				mobMe.y = cy - petDy - 34;
			}
			else
			{
				mobMe.xFirst = cx - 20;
				mobMe.yFirst = cy - petDy - 34;
				mobMe.dir = cdir;
				mobMe.y = cy - petDy - 34;
			}
			int num = mobMe.xFirst - mobMe.x;
			int num2 = mobMe.yFirst - mobMe.y;
			if (num > 50 || num < -50)
			{
				mobMe.x += num / 10;
			}
			else
			{
				mobMe.x += num;
			}
			if (num2 > 50 || num2 < -50)
			{
				mobMe.y += num2 / 10;
			}
		}
		mobMe.update();
	}

	private void updateMobMe()
	{
		if (mobMe != null && mobMe.templateId >= 236)
		{
			updateNew_NobMe();
			return;
		}
		getEffectiveVisualOffset(out _, out int petDy);
		if (mobMe.templateId == 122 || mobMe.templateId == 70 || (mobMe.getTemplate() != null && mobMe.getTemplate().typeFly == 1))
		{
			if (mobMe.status != 3)
			{
				mobMe.xFirst = cx + (3 - GameCanvas.gameTick % 6) * 6;
				mobMe.yFirst = cy - petDy - 74;
				int num = mobMe.xFirst - mobMe.x;
				int num2 = mobMe.yFirst - mobMe.y;
				if (num > 50 || num < -50)
				{
					mobMe.x += num / 10;
				}
				if (num2 > 50 || num2 < -50)
				{
					mobMe.y += num2 / 10;
				}
			}
			mobMe.update();
			return;
		}
		if (mobMe.status != 3)
		{
			if (cdir == -1)
			{
				mobMe.xFirst = cx + 20;
				mobMe.yFirst = cy - petDy - 34;
				mobMe.dir = cdir;
				mobMe.y = cy - petDy - 34;
			}
			else
			{
				mobMe.xFirst = cx - 20;
				mobMe.yFirst = cy - petDy - 34;
				mobMe.dir = cdir;
				mobMe.y = cy - petDy - 34;
			}
			int num3 = mobMe.xFirst - mobMe.x;
			int num4 = mobMe.yFirst - mobMe.y;
			if (num3 > 50 || num3 < -50)
			{
				mobMe.x += num3 / 10;
			}
			else
			{
				mobMe.x += num3;
			}
			if (num4 > 50 || num4 < -50)
			{
				mobMe.y += num4 / 10;
			}
		}
		mobMe.update();
	}

	private void updateEffectWolf()
	{
		tickEffWolf++;
		if (tickEffWolf > 5)
		{
			tickEffWolf = 0;
		}
	}

	private void updateEffwolfMove()
	{
		if (arrItemMounts[4].template.id != 443 || arrItemMounts[4].sys < 2)
		{
			return;
		}
		Effx = EffdefautX;
		Effy = EffdefautY;
		if (idWolfW[1] == 1737)
		{
			if (cdir != 1)
			{
				EffdefautY -= 5;
			}
			else
			{
				EffdefautY -= 5;
			}
		}
		Domsang o;
		Domsang o2;
		if (cdir != 1)
		{
			o = new Domsang(EffdefautX - 4, EffdefautY, 0);
			o2 = new Domsang(EffdefautX - 1, EffdefautY, 0);
		}
		else
		{
			o = new Domsang(EffdefautX + 4, EffdefautY, 0);
			o2 = new Domsang(EffdefautX + 1, EffdefautY, 0);
		}
		if (statusMe != 1 || statusMe != 6)
		{
			vDomsang.addElement(o);
			vDomsang.addElement(o2);
		}
	}

	private void updateEffmotoMove()
	{
		if (arrItemMounts[4].template.id == 524 && arrItemMounts[4].sys >= 2)
		{
			Domsang o;
			Domsang o2;
			if (cdir != 1)
			{
				o = new Domsang(EffdefautX, EffdefautY, 1);
				o2 = new Domsang(EffdefautX1, EffdefautY1, 1);
			}
			else
			{
				o = new Domsang(EffdefautX, EffdefautY, 1);
				o2 = new Domsang(EffdefautX1, EffdefautY1, 1);
			}
			if ((statusMe == 2 || statusMe == 10) && GameCanvas.gameTick % 3 == 0)
			{
				vDomsang.addElement(o);
				vDomsang.addElement(o2);
			}
		}
	}

	public int[] geteffOngbo()
	{
		int[] result = null;
		if (isMoto && arrItemMounts[4].template.id == 485 && arrItemMounts[4].sys >= 3)
		{
			result = new int[3] { 2094, 2095, 2096 };
		}
		return result;
	}

	public int[] getEffmoto()
	{
		int[] result = null;
		if (isMoto)
		{
			result = new int[12]
			{
				2082, 2082, 2083, 2083, 2084, 2084, 2089, 2089, 2082, 2082,
				2083, 2083
			};
		}
		return result;
	}

	public int[] getEffwolf()
	{
		int[] result = null;
		if (isWolf)
		{
			result = new int[4] { 2085, 2086, 2087, 2088 };
		}
		return result;
	}

	public bool isHumanz()
	{
		return isHuman;
	}

	public bool isNhanbanz()
	{
		return isNhanban;
	}

	public void paint_No(mGraphics g)
	{
	}

	public void update_No()
	{
	}

	public void GetNewMount()
	{
		frameMount = (int[][])CharPartInfo.newMount.get(arrItemMounts[4].template.id + string.Empty);
	}

	public bool isHaveNewMount()
	{
		if (ID_HORSE > -1)
		{
			return false;
		}
		if (arrItemMounts != null && arrItemMounts[4] != null && arrItemMounts[4].template != null && arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523 && arrItemMounts[4].template.id != 485 && arrItemMounts[4].template.id != 524)
		{
			return true;
		}
		return false;
	}

	public void updNewMount()
	{
		if (ID_HORSE > -1 || !isNewMount || frameMount == null)
		{
			return;
		}
		tickNewMount++;
		if (isMotoBehind)
		{
			fNewMount = 5;
		}
		else if (statusMe == 1 || statusMe == 6)
		{
			fNewMount = 0;
			tickNewMount = ((GameCanvas.gameTick % 20 > 12) ? 1 : 0);
			if (ID_PP > -1)
			{
				tickNewMount = cf;
			}
			dyMount = tickNewMount;
		}
		else if (statusMe == 2 || statusMe == 10)
		{
			fNewMount = 1;
			int num = frameMount[fNewMount].Length / 3;
			if (tickNewMount < num)
			{
				dyMount = 0;
			}
			else if (tickNewMount < num * 2)
			{
				dyMount = 1;
			}
			else
			{
				dyMount = 2;
			}
		}
		else if (statusMe == 3)
		{
			fNewMount = 2;
		}
		else if (statusMe == 4)
		{
			fNewMount = 3;
		}
		else if (statusMe == 14)
		{
			fNewMount = 4;
		}
		if (tickNewMount > frameMount[fNewMount].Length - 1)
		{
			tickNewMount = 0;
		}
	}

	public void paintBehindNewMount(mGraphics g)
	{
		int transform = 2;
		if (cdir == 1)
		{
			transform = 0;
		}
		SmallImage.drawSmallImage(g, frameMount[fNewMount][tickNewMount], cx, cy, transform, mGraphics.BOTTOM | mGraphics.HCENTER);
	}

	public void paintNewMount(mGraphics g, Part pW, Part ph, int[] idCoat, DataSkillEff partMatna)
	{
		int transform = 2;
		int anchor = 24;
		if (cdir == 1)
		{
			transform = 0;
			anchor = 0;
		}
		int num = 0;
		int num2 = -7;
		if (pW != null)
		{
			SmallImage.drawSmallImage(g, pW.pi[CharInfo[cf][3][0]].id, cx + (CharInfo[cf][3][1] + pW.pi[CharInfo[cf][3][0]].dx) * cdir, cy - CharInfo[cf][3][2] + pW.pi[CharInfo[cf][3][0]].dy - 10 + dyMount + num, transform, anchor);
		}
		if (idCoat != null && ID_PP == -1)
		{
			SmallImage.drawSmallImage(g, idCoat[tickCoat], cx + hdx + (dxBody + num2) * cdir, cy - SmallImage.getHeight(getLegId()) - 19 + dyBody + dyMount + num, transform, mGraphics.TOP | mGraphics.HCENTER);
		}
		int num3 = 18;
		int num4 = -4;
		if (cdir == 1)
		{
			num4 = 4;
		}
		SmallImage.drawSmallImage(g, frameMount[fNewMount][tickNewMount], cx, cy, transform, mGraphics.BOTTOM | mGraphics.HCENTER);
		if (ID_Body > -1)
		{
			paintBody(g, cx + num4 + getxs(), cy - num3 + dyMount - getys(), 1);
		}
		else
		{
			SmallImage.drawSmallImage(g, getBodyPaintId(), cx + hdx + dxBody * cdir, cy - SmallImage.getHeight(getLegId()) - 9 + dyBody + dyMount + num, transform, mGraphics.BOTTOM | mGraphics.HCENTER);
		}
		if (ID_HAIR > -1)
		{
			paintHair(g, cx + num4 + getxs(), cy - num3 + dyMount - getys(), 1);
		}
		else
		{
			SmallImage.drawSmallImage(g, getHeadId(), cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + ph.pi[CharInfo[0][0][0]].dy - 12 + dyHead + dyMount + num, transform, mGraphics.TOP | mGraphics.HCENTER);
		}
		if (partMatna != null)
		{
			paintMatNaTop(g, cx + hdx + dxHead * cdir, cy - CharInfo[0][0][2] + ph.pi[CharInfo[0][0][0]].dy - 12 + dyHead + dyMount + num + 31, 1, partMatna);
		}
	}

	public override void setThoiTrang(short[] arr)
	{
		if (arr != null)
		{
			ID_HAIR = arr[0];
			ID_Body = arr[1];
			ID_LEG = arr[2];
			ID_WEA_PONE = arr[3];
			ID_PP = arr[4];
			ID_NAME = arr[5];
			ID_HORSE = arr[6];
			ID_RANK = arr[7];
			ID_MAT_NA = arr[8];
			ID_Bien_Hinh = arr[9];
			ColorName = 0;
			if (ID_NAME > 3000)
			{
				ColorName = (sbyte)(ID_NAME - 3000);
				ID_NAME = -1;
			}
		}
	}

	public static int FindValidBagItemIndex(int templateId)
	{
		Char myChar = getMyChar();
		if (myChar == null || myChar.arrItemBag == null)
		{
			return -1;
		}
		long now = mSystem.currentTimeMillis();
		for (int i = 0; i < myChar.arrItemBag.Length; i++)
		{
			Item it = myChar.arrItemBag[i];
			if (it != null && it.template != null && it.template.id == templateId && (it.expires <= 0 || it.expires > now))
			{
				return i;
			}
		}
		return -1;
	}

	public static bool HasChangeZoneItem()
	{
		return FindValidBagItemIndex(37) >= 0 || FindValidBagItemIndex(35) >= 0;
	}
}
