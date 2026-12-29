using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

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
			if (global::CharSpineRenderer.TryGetMountedOverheadDy(this, ID_HORSE, out int spineDyHorse))
			{
				return spineDyHorse;
			}
			if (global::CustomVfxRenderer.HasMountPartOverride(ID_HORSE))
			{
				return global::CustomVfxRenderer.GetMountDyHorse(ID_HORSE);
			}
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
}
