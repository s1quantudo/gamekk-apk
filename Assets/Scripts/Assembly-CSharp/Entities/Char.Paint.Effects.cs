using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	public void paintHorseUI(mGraphics g, int x, int y)
	{
		if (ID_HORSE > -1 && global::CustomVfxRenderer.HasMountPartOverride(ID_HORSE))
		{
			global::CustomVfxRenderer.TryPaintMount(g, ID_HORSE, x, y, 1, false, charID ^ 0x485549, false);
			global::CustomVfxRenderer.TryPaintMount(g, ID_HORSE, x, y, 1, false, charID ^ 0x485549, true);
			return;
		}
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
		if (global::CustomVfxRenderer.TryPaintMountUIBox(g, ID_HORSE, boxX, boxY, boxW, boxH))
		{
			return true;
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
		if (ID_MAT_NA < 0 || global::CharSpineRenderer.IsSpineMaskFashion(ID_MAT_NA))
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
		if (ID_MAT_NA < 0 || global::CharSpineRenderer.IsSpineMaskFashion(ID_MAT_NA))
		{
			return;
		}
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
}
