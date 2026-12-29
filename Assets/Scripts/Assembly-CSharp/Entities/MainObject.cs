public class MainObject
{
	public MyVector vecEFfect = new MyVector();

	public void addDataeff(short id, long timelive, int miliSecondWait, bool isHead)
	{
		for (int i = 0; i < vecEFfect.size(); i++)
		{
			DataSkillEff dataSkillEff = (DataSkillEff)vecEFfect.elementAt(i);
			if (dataSkillEff != null && dataSkillEff.idEff == id)
			{
				if (timelive == 0 && dataSkillEff.customWasTimed && global::CustomVfxRenderer.HasEffectOverride(id))
				{
					dataSkillEff.wantDetroy = true;
					return;
				}
				dataSkillEff.timelive = timelive + mSystem.currentTimeMillis();
				dataSkillEff.miliSecondWait = miliSecondWait;
				dataSkillEff.setTypeEff(timelive);
				if (timelive != 0)
				{
					dataSkillEff.customWasTimed = true;
				}
				return;
			}
		}
		DataSkillEff o = new DataSkillEff(id, timelive, miliSecondWait, isHead);
		vecEFfect.addElement(o);
	}

	public int getStartPointPaintFly()
	{
		return 0;
	}

	private static bool IsGroundBoundEffect(short effectId)
	{
		// 123 = Hào quang thức tỉnh 5★ U Minh Chiến Hùng (vòng năng lượng dưới chân gấu, luôn bám mặt đất)
		return effectId == 123;
	}

	private static int GetExtraEffectAnchorY(short effectId)
	{
		// 188 = Lồng Đèn Cá Voi (ô Pet Trang bị 1 — nâng cao vị trí neo)
		return (effectId == 188) ? -14 : 0;
	}

	public void paintTopDataEff(mGraphics g, int x, int y, int dy)
	{
		paintTopDataEff(g, x, y, dy, 1, 32, 0, 0);
	}

	public void paintTopDataEff(mGraphics g, int x, int y, int dy, int dir, int charHeight, int dyHorse)
	{
		paintTopDataEff(g, x, y, dy, dir, charHeight, dyHorse, 0);
	}

	public void paintTopDataEff(mGraphics g, int x, int y, int dy, int dir, int charHeight, int dyHorse, int dxHorse)
	{
		for (int i = 0; i < vecEFfect.size(); i++)
		{
			DataSkillEff dataSkillEff = (DataSkillEff)vecEFfect.elementAt(i);
			if (dataSkillEff != null)
			{
				if (global::CustomVfxRenderer.TryPaintEffect(g, dataSkillEff, x, y, dy, dir, charHeight, dyHorse, true, dxHorse))
				{
					continue;
				}
				int x2 = x;
				int y2 = y;
				if (!IsGroundBoundEffect(dataSkillEff.idEff))
				{
					x2 = x + dxHorse;
					if (dataSkillEff.isHead)
					{
						y2 = y + dy + 4;
					}
					else
					{
						y2 = y - dyHorse;
					}
					y2 += GetExtraEffectAnchorY(dataSkillEff.idEff);
				}
				dataSkillEff.paintTopEff(g, x2, y2);
			}
		}
	}

	public void paintBottomDataEff(mGraphics g, int x, int y, int dy)
	{
		paintBottomDataEff(g, x, y, dy, 1, 32, 0, 0);
	}

	public void paintBottomDataEff(mGraphics g, int x, int y, int dy, int dir, int charHeight, int dyHorse)
	{
		paintBottomDataEff(g, x, y, dy, dir, charHeight, dyHorse, 0);
	}

	public void paintBottomDataEff(mGraphics g, int x, int y, int dy, int dir, int charHeight, int dyHorse, int dxHorse)
	{
		for (int i = 0; i < vecEFfect.size(); i++)
		{
			DataSkillEff dataSkillEff = (DataSkillEff)vecEFfect.elementAt(i);
			if (dataSkillEff != null)
			{
				if (global::CustomVfxRenderer.TryPaintEffect(g, dataSkillEff, x, y, dy, dir, charHeight, dyHorse, false, dxHorse))
				{
					continue;
				}
				int x2 = x;
				int y2 = y;
				if (!IsGroundBoundEffect(dataSkillEff.idEff))
				{
					x2 = x + dxHorse;
					if (dataSkillEff.isHead)
					{
						y2 = y + dy + 4;
					}
					else
					{
						y2 = y - dyHorse;
					}
					y2 += GetExtraEffectAnchorY(dataSkillEff.idEff);
				}
				dataSkillEff.paintBottomEff(g, x2, y2);
			}
		}
	}

	public void updateDataEff(sbyte type, int statusMe)
	{
		for (int i = 0; i < vecEFfect.size(); i++)
		{
			DataSkillEff dataSkillEff = (DataSkillEff)vecEFfect.elementAt(i);
			if (dataSkillEff != null)
			{
				dataSkillEff.update();
				if (dataSkillEff.wantDetroy)
				{
					vecEFfect.removeElement(dataSkillEff);
				}
			}
		}
		if (type == 0 && statusMe == 14)
		{
			removeAllEff();
		}
		if (type == 1 && statusMe == 0)
		{
			removeAllEff();
		}
	}

	public void setidPP(short id)
	{
	}

	public virtual void setThoiTrang(short[] arr)
	{
	}

	public void removeAllEff()
	{
		vecEFfect.removeAllElements();
	}
}
