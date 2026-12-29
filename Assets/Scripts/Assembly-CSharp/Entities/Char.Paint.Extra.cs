using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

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
			// Always respect authoritative Server `head` (TB1 mask, Hidden Disguise, or TB2 set)
			// instead of overriding `head` locally with arrItemBody[11].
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
			getRiderVisualOffset(out int riderDx, out int riderDy);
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
						SmallImage.drawSmallImage(g, 1196, cx + riderDx, cy - riderDy - 18, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 1195, cx + riderDx, cy - riderDy - 18, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
				}
			}
			else
			{
				bool wantSpineChar = !isMoto && !isWolf && !isNewMount && partEff2 == null && global::CharSpineRenderer.ShouldUseSpineChar(this);
				bool spineCharDrawn = false;
				if (partEff4 != null)
				{
					partEff4.paintBottomEff_new(g, cx + riderDx, cy - riderDy, FrameSusan, (cdir != 1) ? 2 : 0);
				}
				if (partEff != null && !wantSpineChar)
				{
					paintWeaponBot(g, cx, cy, 2, partEff);
				}
				if (partEff2 != null)
				{
					partEff2.paintBottomEff_new(g, cx + riderDx, cy - riderDy, getFrameBienHinh(), (cdir != 1) ? 2 : 0);
					partEff2.paintTopEff_new(g, cx + riderDx, cy - riderDy, getFrameBienHinh(), (cdir != 1) ? 2 : 0);
				}
				if (partEff8 != null)
				{
					int mountState = (statusMe == 2 || statusMe == 10)
						? global::SpineVfxRenderer.MOUNT_STATE_RUN
						: (statusMe == 3 ? global::SpineVfxRenderer.MOUNT_STATE_JUMP
							: (statusMe == 4 ? global::SpineVfxRenderer.MOUNT_STATE_FALL : global::SpineVfxRenderer.MOUNT_STATE_IDLE));
					if (!global::CustomVfxRenderer.TryPaintMount(g, ID_HORSE, cx, cy, cdir, mountState, charID, false))
					{
						partEff8.paintBottomEff_new(g, cx, cy, getFrameHores(), (cdir == 1) ? 2 : 0);
					}
				}
				if (partEff5 != null)
				{
					partEff5.paintBottomEff_new(g, cx + riderDx, cy - riderDy, FrameRank, (cdir != 1) ? 2 : 0);
				}
				if (partEff6 != null)
				{
					partEff6.paintBottomEff_new(g, cx + riderDx, cy - riderDy, FrameName, 0);
				}
				if (!wantSpineChar)
				{
					paintPP_Bot(g);
				}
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
							partEff4.paintTopEff_new(g, cx + riderDx, cy - riderDy, FrameSusan, (cdir != 1) ? 2 : 0);
						}
						paintPP_Top(g);
						if (partEff6 != null)
						{
							partEff6.paintTopEff_new(g, cx + riderDx, cy - riderDy, FrameName, 0);
						}
						if (partEff5 != null)
						{
							partEff5.paintTopEff_new(g, cx + riderDx, cy - riderDy, FrameRank, (cdir != 1) ? 2 : 0);
						}
						if (partEff != null)
						{
							paintWeaponTop(g, cx, cy, 2, partEff);
						}
						if (isLockAttack)
						{
							SmallImage.drawSmallImage(g, 290, cx + riderDx, cy - riderDy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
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
					if (wantSpineChar)
					{
						SkillInfoPaint[] skArr = (skillPaint != null) ? skillInfoPaint1() : null;
						bool isCastingSkill = (skArr != null && indexSkill < skArr.Length);
						int activeSkillId = -1;
						if (isCastingSkill)
						{
							if (me && myskill != null && myskill.template != null)
							{
								activeSkillId = myskill.template.id;
							}
							else if (skillPaint != null)
							{
								activeSkillId = skillPaint.id;
							}
						}
						spineCharDrawn = global::CharSpineRenderer.TryPaintChar(g, this, partEff8 != null, isCastingSkill, activeSkillId, dxnewhorse, dynewhhorse);
					}
					if (!spineCharDrawn)
					{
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
							paintClanEffect(g, cx + riderDx + 7 * cdir, cy - 2 - riderDy);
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
					}
					if (statusMe == 2)
					{
						paintClanEffectRun(g, cx + riderDx - 14 * cdir, cy - 2 - riderDy);
						paintClanEffect2(g, cx + riderDx + 7 * cdir, cy - 2 - riderDy);
					}
					else
					{
						paintClanEffect(g, cx + riderDx - 7 * cdir, cy - 2 - riderDy);
						paintClanEffect2(g, cx + riderDx + 11 * cdir, cy - 2 - riderDy);
					}
				}
				if (partEff8 != null)
				{
					int mountState = (statusMe == 2 || statusMe == 10)
						? global::SpineVfxRenderer.MOUNT_STATE_RUN
						: (statusMe == 3 ? global::SpineVfxRenderer.MOUNT_STATE_JUMP
							: (statusMe == 4 ? global::SpineVfxRenderer.MOUNT_STATE_FALL : global::SpineVfxRenderer.MOUNT_STATE_IDLE));
					if (!global::CustomVfxRenderer.TryPaintMount(g, ID_HORSE, cx, cy, cdir, mountState, charID, true))
					{
						partEff8.paintTopEff_new(g, cx, cy, getFrameHores(), (cdir == 1) ? 2 : 0);
					}
				}
				if (partEff4 != null)
				{
					partEff4.paintTopEff_new(g, cx + riderDx, cy - riderDy, FrameSusan, (cdir != 1) ? 2 : 0);
				}
				if (!spineCharDrawn)
				{
					paintPP_Top(g);
				}
				if (partEff6 != null)
				{
					partEff6.paintTopEff_new(g, cx + riderDx, cy - riderDy, FrameName, 0);
				}
				if (partEff5 != null)
				{
					partEff5.paintTopEff_new(g, cx + riderDx, cy - riderDy, FrameRank, (cdir != 1) ? 2 : 0);
				}
				if (partEff != null && !spineCharDrawn)
				{
					paintWeaponTop(g, cx, cy, 2, partEff);
				}
			}
			if (isLockAttack)
			{
				SmallImage.drawSmallImage(g, 290, cx + riderDx, cy - riderDy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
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
			getRiderVisualOffset(out int skillDx, out int skillDy);
			getEffectiveVisualOffset(out int arrowDx, out int arrowDy);
			SkillInfoPaint[] array2 = array;
			if (array2 != null && array2[indexSkill] != null && array2[indexSkill].arrowId != 0)
			{
				arr = new Arrow(this, GameScr.arrs[array2[indexSkill].arrowId - 1]);
				akVisualAttackArrow = akAttackVisualOnly ? arr : null;
				arr.life = 10;
				arr.ax = cx + arrowDx + array2[indexSkill].adx;
				arr.ay = cy - arrowDy + array2[indexSkill].ady;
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
					SmallImage.drawSmallImage(g, eff0.arrEfInfo[i0].idImg, cx + skillDx + dx0 + eff0.arrEfInfo[i0].dx, cy - skillDy + dy0 + eff0.arrEfInfo[i0].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
					SmallImage.drawSmallImage(g, eff1.arrEfInfo[i1].idImg, cx + skillDx + dx1 + eff1.arrEfInfo[i1].dx, cy - skillDy + dy1 + eff1.arrEfInfo[i1].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
					SmallImage.drawSmallImage(g, eff2.arrEfInfo[i2].idImg, cx + skillDx + dx2 + eff2.arrEfInfo[i2].dx, cy - skillDy + dy2 + eff2.arrEfInfo[i2].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
					SmallImage.drawSmallImage(g, eff0.arrEfInfo[i0].idImg, cx + skillDx - dx0 - eff0.arrEfInfo[i0].dx, cy - skillDy + dy0 + eff0.arrEfInfo[i0].dy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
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
					SmallImage.drawSmallImage(g, eff1.arrEfInfo[i1].idImg, cx + skillDx - dx1 - eff1.arrEfInfo[i1].dx, cy - skillDy + dy1 + eff1.arrEfInfo[i1].dy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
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
					SmallImage.drawSmallImage(g, eff2.arrEfInfo[i2].idImg, cx + skillDx - dx2 - eff2.arrEfInfo[i2].dx, cy - skillDy + dy2 + eff2.arrEfInfo[i2].dy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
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
