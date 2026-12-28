using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller
{

	public void messageSubCommand(Message msg)
	{
		try
		{
			GameCanvas.debug("SA12", 2);
			sbyte b = msg.reader().readByte();
			Skill skill = null;
			Effect effect = null;
			sbyte b2 = 0;
			Out.println("sub: " + b);
			switch (b)
			{
			case -126:
				Session_ME.InvalidateCombatSelection();
				Char.getMyChar().readParam(msg, "Cmd.ME_LOAD_SKILL");
				Char.getMyChar().potential[0] = msg.reader().readShort();
				Char.getMyChar().potential[1] = msg.reader().readShort();
				Char.getMyChar().potential[2] = msg.reader().readInt();
				Char.getMyChar().potential[3] = msg.reader().readInt();
				Char.getMyChar().callEffTask(61);
				Char.getMyChar().nClass = GameScr.nClasss[msg.reader().readByte()];
				Char.getMyChar().sPoint = msg.reader().readShort();
				Char.getMyChar().pPoint = msg.reader().readShort();
				Char.getMyChar().vSkill.removeAllElements();
				Char.getMyChar().vSkillFight.removeAllElements();
				Char.getMyChar().myskill = null;
				break;
			case -125:
			{
				Session_ME.InvalidateCombatSelection();
				Char.getMyChar().readParam(msg, "Cmd.ME_LOAD_SKILL");
				if (Char.getMyChar().statusMe != 14 && Char.getMyChar().statusMe != 5)
				{
					Char.getMyChar().cHP = Char.getMyChar().cMaxHP;
					Char.getMyChar().cMP = Char.getMyChar().cMaxMP;
				}
				Char.getMyChar().sPoint = msg.reader().readShort();
				Char.getMyChar().vSkill.removeAllElements();
				Char.getMyChar().vSkillFight.removeAllElements();
				b2 = msg.reader().readByte();
				for (sbyte b3 = 0; b3 < b2; b3++)
				{
					short skillId = msg.reader().readShort();
					skill = Skills.get(skillId);
					if (Char.getMyChar().myskill == null)
					{
						Char.getMyChar().myskill = skill;
					}
					else if (skill.template.Equals(Char.getMyChar().myskill.template))
					{
						Char.getMyChar().myskill = skill;
					}
					Char.getMyChar().vSkill.addElement(skill);
					if ((skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3) && (skill.template.maxPoint == 0 || (skill.template.maxPoint > 0 && skill.point > 0)))
					{
						if (skill.template.id == Char.getMyChar().skillTemplateId)
						{
							Service.gI().selectSkill(Char.getMyChar().skillTemplateId);
						}
						Char.getMyChar().vSkillFight.addElement(skill);
					}
				}
				GameScr.gI().sortSkill();
				if (GameScr.isPaintInfoMe)
				{
					GameScr.indexRow = -1;
					GameScr.gI().setLCR();
				}
				break;
			}
			case -109:
				Char.getMyChar().readParam(msg, "Cmd.ME_LOAD_SKILL");
				if (Char.getMyChar().statusMe != 14 && Char.getMyChar().statusMe != 5)
				{
					Char.getMyChar().cHP = Char.getMyChar().cMaxHP;
					Char.getMyChar().cMP = Char.getMyChar().cMaxMP;
				}
				Char.getMyChar().pPoint = msg.reader().readShort();
				Char.getMyChar().potential[0] = msg.reader().readShort();
				Char.getMyChar().potential[1] = msg.reader().readShort();
				Char.getMyChar().potential[2] = msg.reader().readInt();
				Char.getMyChar().potential[3] = msg.reader().readInt();
				break;
			case -107:
				GameCanvas.debug("SA16", 2);
				Char.getMyChar().bagSort();
				break;
			case -106:
				GameCanvas.debug("SA17", 2);
				Char.getMyChar().boxSort();
				break;
			case -105:
			{
				GameCanvas.debug("SA18", 2);
				long num8 = msg.reader().readLong();
				Char.getMyChar().xu -= num8;
				Char.getMyChar().xuInBox += num8;
				break;
			}
			case -104:
			{
				GameCanvas.debug("SA19", 2);
				long num16 = msg.reader().readLong();
				Char.getMyChar().xuInBox -= num16;
				Char.getMyChar().xu += num16;
				break;
			}
			case -102:
				GameCanvas.debug("SA20", 2);
				Char.getMyChar().arrItemBag[msg.reader().readByte()] = null;
				skill = Skills.get(msg.reader().readShort());
				Char.getMyChar().vSkill.addElement(skill);
				if ((skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3) && (skill.template.maxPoint == 0 || (skill.template.maxPoint > 0 && skill.point > 0)))
				{
					if (skill.template.id == Char.getMyChar().skillTemplateId)
					{
						Service.gI().selectSkill(Char.getMyChar().skillTemplateId);
					}
					Char.getMyChar().vSkillFight.addElement(skill);
				}
				GameScr.gI().sortSkill();
				GameScr.gI().addSkillShortcut(skill);
				GameScr.gI().setLCR();
				InfoMe.addInfo(mResources.LEARN_SKILL + " " + skill.template.name);
				break;
			case 115:
			{
				Session_ME.InvalidateCombatSelection();
				GameScr.currentCharViewInfo = Char.getMyChar();
				Char.getMyChar().charID = msg.reader().readInt();
				Char.getMyChar().cClanName = msg.reader().readUTF();
				if (!Char.getMyChar().cClanName.Equals(string.Empty))
				{
					Char.getMyChar().ctypeClan = msg.reader().readByte();
				}
				Char.getMyChar().ctaskId = msg.reader().readByte();
				Char.getMyChar().cgender = msg.reader().readByte();
				Char.getMyChar().head = msg.reader().readShort();
				Char.getMyChar().cspeed = msg.reader().readByte();
				Char.getMyChar().cName = msg.reader().readUTF();
				Char.getMyChar().cPk = msg.reader().readByte();
				Char.getMyChar().cTypePk = msg.reader().readByte();
				Char.getMyChar().cMaxHP = msg.reader().readInt();
				Char.getMyChar().cHP = msg.reader().readInt();
				Char.getMyChar().cMaxMP = msg.reader().readInt();
				Char.getMyChar().cMP = msg.reader().readInt();
				Char.getMyChar().cEXP = msg.reader().readLong();
				Char.getMyChar().cExpDown = msg.reader().readLong();
				GameScr.setLevel_Exp(Char.getMyChar().cEXP, true);
				Char.getMyChar().eff5BuffHp = msg.reader().readShort();
				Char.getMyChar().eff5BuffMp = msg.reader().readShort();
				Char.getMyChar().nClass = GameScr.nClasss[msg.reader().readByte()];
				Char.getMyChar().pPoint = msg.reader().readShort();
				Char.getMyChar().potential[0] = msg.reader().readShort();
				Char.getMyChar().potential[1] = msg.reader().readShort();
				Char.getMyChar().potential[2] = msg.reader().readInt();
				Char.getMyChar().potential[3] = msg.reader().readInt();
				Char.getMyChar().sPoint = msg.reader().readShort();
				Char.getMyChar().vSkill.removeAllElements();
				Char.getMyChar().vSkillFight.removeAllElements();
				b2 = msg.reader().readByte();
				for (byte b4 = 0; b4 < b2; b4++)
				{
					skill = Skills.get(msg.reader().readShort());
					if (Char.getMyChar().myskill == null)
					{
						Char.getMyChar().myskill = skill;
					}
					Char.getMyChar().vSkill.addElement(skill);
					if ((skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3) && (skill.template.maxPoint == 0 || (skill.template.maxPoint > 0 && skill.point > 0)))
					{
						if (skill.template.id == Char.getMyChar().skillTemplateId)
						{
							// Service.gI().selectSkill(Char.getMyChar().skillTemplateId);
						}
						Char.getMyChar().vSkillFight.addElement(skill);
					}
				}
				GameScr.gI().sortSkill();
				Char.getMyChar().xu = msg.reader().readLong();
				Char.getMyChar().yen = msg.reader().readLong();
				Char.getMyChar().luong = msg.reader().readLong();
				Char.getMyChar().arrItemBag = new Item[msg.reader().readUnsignedByte()];
				GameScr.hpPotion = (GameScr.mpPotion = 0);
				for (int l = 0; l < Char.getMyChar().arrItemBag.Length; l++)
				{
					short num = msg.reader().readShort();
					if (num != -1)
					{
						Char.getMyChar().arrItemBag[l] = new Item();
						Char.getMyChar().arrItemBag[l].typeUI = 3;
						Char.getMyChar().arrItemBag[l].indexUI = l;
						Char.getMyChar().arrItemBag[l].template = ItemTemplates.get(num);
						Char.getMyChar().arrItemBag[l].isLock = msg.reader().readBoolean();
						if (Char.getMyChar().arrItemBag[l].isTypeBody() || Char.getMyChar().arrItemBag[l].isTypeMounts() || Char.getMyChar().arrItemBag[l].isTypeNgocKham())
						{
							Char.getMyChar().arrItemBag[l].upgrade = msg.reader().readByte();
						}
						Char.getMyChar().arrItemBag[l].isExpires = msg.reader().readBoolean();
						Char.getMyChar().arrItemBag[l].quantity = msg.reader().readInt();
						if (Char.getMyChar().arrItemBag[l].template.type == 16)
						{
							GameScr.hpPotion += Char.getMyChar().arrItemBag[l].quantity;
						}
						if (Char.getMyChar().arrItemBag[l].template.type == 17)
						{
							GameScr.mpPotion += Char.getMyChar().arrItemBag[l].quantity;
						}
						if (Char.getMyChar().arrItemBag[l].template.id == 340)
						{
							GameScr.gI().numSprinLeft += Char.getMyChar().arrItemBag[l].quantity;
						}
					}
				}
				Char.getMyChar().arrItemBody = new Item[48];
				try
				{
					Char.getMyChar().setDefaultPart();
					for (int m = 0; m < 16; m++)
					{
						short num2 = msg.reader().readShort();
						if (num2 != -1)
						{
							ItemTemplate itemTemplate = ItemTemplates.get(num2);
							int num3 = itemTemplate.type;
							Char.getMyChar().arrItemBody[num3] = new Item();
							Char.getMyChar().arrItemBody[num3].indexUI = num3;
							Char.getMyChar().arrItemBody[num3].typeUI = 5;
							Char.getMyChar().arrItemBody[num3].template = itemTemplate;
							Char.getMyChar().arrItemBody[num3].isLock = true;
							Char.getMyChar().arrItemBody[num3].upgrade = msg.reader().readByte();
							Char.getMyChar().arrItemBody[num3].sys = msg.reader().readByte();
							switch (num3)
							{
							case 1:
								Char.getMyChar().wp = Char.getMyChar().arrItemBody[num3].template.part;
								break;
							case 2:
								Char.getMyChar().body = Char.getMyChar().arrItemBody[num3].template.part;
								break;
							case 6:
								Char.getMyChar().leg = Char.getMyChar().arrItemBody[num3].template.part;
								break;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				Char.getMyChar().isHuman = msg.reader().readBoolean();
				Char.getMyChar().isNhanban = msg.reader().readBoolean();
				short[] array = new short[4]
				{
					msg.reader().readShort(),
					msg.reader().readShort(),
					msg.reader().readShort(),
					msg.reader().readShort()
				};
				if (array[0] > -1)
				{
					Char.getMyChar().head = array[0];
				}
				if (array[1] > -1)
				{
					Char.getMyChar().wp = array[1];
				}
				if (array[2] > -1)
				{
					Char.getMyChar().body = array[2];
				}
				if (array[3] > -1)
				{
					Char.getMyChar().leg = array[3];
				}
				short[] array2 = new short[10];
				try
				{
					for (int n = 0; n < 10; n++)
					{
						array2[n] = msg.reader().readShort();
					}
				}
				catch (Exception)
				{
					array2 = null;
				}
				if (array2 != null)
				{
					Char.getMyChar().setThoiTrang(array2);
				}
				GameScr.gI().sortSkill();
				if (Char.getMyChar().isHuman)
				{
					GameScr.gI().loadSkillShortcut();
				}
				else if (Char.getMyChar().isNhanban)
				{
					GameScr.gI().loadSkillShortcutNhanban();
				}
				Char.getMyChar().statusMe = 4;
				GameScr.isViewClanInvite = ((RMS.loadRMSInt(Char.getMyChar().cName + "vci") >= 1) ? true : false);
				// Service.gI().loadRMS("KSkill");
				// Service.gI().loadRMS("OSkill");
				// Service.gI().loadRMS("CSkill");
				try
				{
					for (int num4 = 0; num4 < 16; num4++)
					{
						short num5 = msg.reader().readShort();
						if (num5 != -1)
						{
							ItemTemplate itemTemplate2 = ItemTemplates.get(num5);
							int num6 = itemTemplate2.type + 16;
							Char.getMyChar().arrItemBody[num6] = new Item();
							Char.getMyChar().arrItemBody[num6].indexUI = num6;
							Char.getMyChar().arrItemBody[num6].typeUI = 5;
							Char.getMyChar().arrItemBody[num6].template = itemTemplate2;
							Char.getMyChar().arrItemBody[num6].isLock = true;
							Char.getMyChar().arrItemBody[num6].upgrade = msg.reader().readByte();
							Char.getMyChar().arrItemBody[num6].sys = msg.reader().readByte();
							switch (num6)
							{
							case 1:
								Char.getMyChar().wp = Char.getMyChar().arrItemBody[num6].template.part;
								break;
							case 2:
								Char.getMyChar().body = Char.getMyChar().arrItemBody[num6].template.part;
								break;
							case 6:
								Char.getMyChar().leg = Char.getMyChar().arrItemBody[num6].template.part;
								break;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				short num7 = -1;
				try
				{
					num7 = msg.reader().readShort();
				}
				catch (Exception)
				{
					num7 = -1;
				}
				Char.getMyChar().ID_SUSANO = num7;
				break;
			}
			case -127:
			{
				Session_ME.InvalidateCombatSelection();
				GameScr.vCharInMap.removeAllElements();
				GameScr.vItemMap.removeAllElements();
				Handle.bagshort = false;
				GameScr.loadImg();
				GameScr.currentCharViewInfo = Char.getMyChar();
				Char.getMyChar().charID = msg.reader().readInt();
				Char.getMyChar().cClanName = msg.reader().readUTF();
				if (!Char.getMyChar().cClanName.Equals(string.Empty))
				{
					Char.getMyChar().ctypeClan = msg.reader().readByte();
				}
				Char.getMyChar().ctaskId = msg.reader().readByte();
				Char.getMyChar().cgender = msg.reader().readByte();
				Char.getMyChar().head = msg.reader().readShort();
				Char.getMyChar().cspeed = msg.reader().readByte();
				Char.getMyChar().cName = msg.reader().readUTF();
				Char.getMyChar().cPk = msg.reader().readByte();
				Char.getMyChar().cTypePk = msg.reader().readByte();
				Char.getMyChar().cMaxHP = msg.reader().readInt();
				Char.getMyChar().cHP = msg.reader().readInt();
				Char.getMyChar().cMaxMP = msg.reader().readInt();
				Char.getMyChar().cMP = msg.reader().readInt();
				Char.getMyChar().cEXP = msg.reader().readLong();
				Char.getMyChar().cExpDown = msg.reader().readLong();
				GameScr.setLevel_Exp(Char.getMyChar().cEXP, true);
				Char.getMyChar().eff5BuffHp = msg.reader().readShort();
				Char.getMyChar().eff5BuffMp = msg.reader().readShort();
				Char.getMyChar().nClass = GameScr.nClasss[msg.reader().readByte()];
				Char.getMyChar().pPoint = msg.reader().readShort();
				Char.getMyChar().potential[0] = msg.reader().readShort();
				Char.getMyChar().potential[1] = msg.reader().readShort();
				Char.getMyChar().potential[2] = msg.reader().readInt();
				Char.getMyChar().potential[3] = msg.reader().readInt();
				Char.getMyChar().sPoint = msg.reader().readShort();
				Char.getMyChar().vSkill.removeAllElements();
				Char.getMyChar().vSkillFight.removeAllElements();
				b2 = msg.reader().readByte();
				for (byte b8 = 0; b8 < b2; b8++)
				{
					skill = Skills.get(msg.reader().readShort());
					if (Char.getMyChar().myskill == null)
					{
						Char.getMyChar().myskill = skill;
					}
					Char.getMyChar().vSkill.addElement(skill);
					if ((skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3) && (skill.template.maxPoint == 0 || (skill.template.maxPoint > 0 && skill.point > 0)))
					{
						if (skill.template.id == Char.getMyChar().skillTemplateId)
						{
							// Service.gI().selectSkill(Char.getMyChar().skillTemplateId);
						}
						Char.getMyChar().vSkillFight.addElement(skill);
					}
				}
				GameScr.gI().sortSkill();
				Char.getMyChar().xu = msg.reader().readLong();
				Char.getMyChar().yen = msg.reader().readLong();
				Char.getMyChar().luong = msg.reader().readLong();
				Char.getMyChar().arrItemBag = new Item[msg.reader().readUnsignedByte()];
				GameScr.hpPotion = (GameScr.mpPotion = 0);
				for (int num27 = 0; num27 < Char.getMyChar().arrItemBag.Length; num27++)
				{
					short num28 = msg.reader().readShort();
					if (num28 != -1)
					{
						Char.getMyChar().arrItemBag[num27] = new Item();
						Char.getMyChar().arrItemBag[num27].typeUI = 3;
						Char.getMyChar().arrItemBag[num27].indexUI = num27;
						Char.getMyChar().arrItemBag[num27].template = ItemTemplates.get(num28);
						Char.getMyChar().arrItemBag[num27].isLock = msg.reader().readBoolean();
						if (Char.getMyChar().arrItemBag[num27].isTypeBody() || Char.getMyChar().arrItemBag[num27].isTypeMounts() || Char.getMyChar().arrItemBag[num27].isTypeNgocKham())
						{
							Char.getMyChar().arrItemBag[num27].upgrade = msg.reader().readByte();
						}
						Char.getMyChar().arrItemBag[num27].isExpires = msg.reader().readBoolean();
						Char.getMyChar().arrItemBag[num27].quantity = msg.reader().readInt();
						if (Char.getMyChar().arrItemBag[num27].template.type == 16)
						{
							GameScr.hpPotion += Char.getMyChar().arrItemBag[num27].quantity;
						}
						if (Char.getMyChar().arrItemBag[num27].template.type == 17)
						{
							GameScr.mpPotion += Char.getMyChar().arrItemBag[num27].quantity;
						}
						if (Char.getMyChar().arrItemBag[num27].template.id == 340)
						{
							GameScr.gI().numSprinLeft += Char.getMyChar().arrItemBag[num27].quantity;
						}
					}
				}
				Item[] prevBodyForEquip3 = Char.getMyChar().arrItemBody;
				Char.getMyChar().arrItemBody = new Item[48];
				if (prevBodyForEquip3 != null && prevBodyForEquip3.Length >= 48)
				{
					Array.Copy(prevBodyForEquip3, 32, Char.getMyChar().arrItemBody, 32, 16);
				}
				try
				{
					Char.getMyChar().setDefaultPart();
					for (int num29 = 0; num29 < 16; num29++)
					{
						short num30 = msg.reader().readShort();
						if (num30 != -1)
						{
							ItemTemplate itemTemplate3 = ItemTemplates.get(num30);
							int num31 = itemTemplate3.type;
							Char.getMyChar().arrItemBody[num31] = new Item();
							Char.getMyChar().arrItemBody[num31].indexUI = num31;
							Char.getMyChar().arrItemBody[num31].typeUI = 5;
							Char.getMyChar().arrItemBody[num31].template = itemTemplate3;
							Char.getMyChar().arrItemBody[num31].isLock = true;
							Char.getMyChar().arrItemBody[num31].upgrade = msg.reader().readByte();
							Char.getMyChar().arrItemBody[num31].sys = msg.reader().readByte();
							switch (num31)
							{
							case 1:
								Char.getMyChar().wp = Char.getMyChar().arrItemBody[num31].template.part;
								break;
							case 2:
								Char.getMyChar().body = Char.getMyChar().arrItemBody[num31].template.part;
								break;
							case 6:
								Char.getMyChar().leg = Char.getMyChar().arrItemBody[num31].template.part;
								break;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				Char.getMyChar().isHuman = msg.reader().readBoolean();
				Char.getMyChar().isNhanban = msg.reader().readBoolean();
				short[] array4 = new short[4]
				{
					msg.reader().readShort(),
					msg.reader().readShort(),
					msg.reader().readShort(),
					msg.reader().readShort()
				};
				if (array4[0] > -1)
				{
					Char.getMyChar().head = array4[0];
				}
				if (array4[1] > -1)
				{
					Char.getMyChar().wp = array4[1];
				}
				if (array4[2] > -1)
				{
					Char.getMyChar().body = array4[2];
				}
				if (array4[3] > -1)
				{
					Char.getMyChar().leg = array4[3];
				}
				if (Char.getMyChar().isHuman)
				{
					GameScr.gI().loadSkillShortcut();
				}
				else if (Char.getMyChar().isNhanban)
				{
					GameScr.gI().loadSkillShortcutNhanban();
				}
				Char.getMyChar().statusMe = 4;
				GameScr.isViewClanInvite = ((RMS.loadRMSInt(Char.getMyChar().cName + "vci") >= 1) ? true : false);
				short[] array5 = new short[10];
				try
				{
					for (int num32 = 0; num32 < 10; num32++)
					{
						array5[num32] = msg.reader().readShort();
					}
				}
				catch (Exception)
				{
					array5 = null;
				}
				if (array5 != null)
				{
					Char.getMyChar().setThoiTrang(array5);
				}
				try
				{
					for (int num33 = 0; num33 < 16; num33++)
					{
						short num34 = msg.reader().readShort();
						if (num34 != -1)
						{
							ItemTemplate itemTemplate4 = ItemTemplates.get(num34);
							int num35 = itemTemplate4.type + 16;
							Char.getMyChar().arrItemBody[num35] = new Item();
							Char.getMyChar().arrItemBody[num35].indexUI = num35;
							Char.getMyChar().arrItemBody[num35].typeUI = 5;
							Char.getMyChar().arrItemBody[num35].template = itemTemplate4;
							Char.getMyChar().arrItemBody[num35].isLock = true;
							Char.getMyChar().arrItemBody[num35].upgrade = msg.reader().readByte();
							Char.getMyChar().arrItemBody[num35].sys = msg.reader().readByte();
							switch (num35)
							{
							case 1:
								Char.getMyChar().wp = Char.getMyChar().arrItemBody[num35].template.part;
								break;
							case 2:
								Char.getMyChar().body = Char.getMyChar().arrItemBody[num35].template.part;
								break;
							case 6:
								Char.getMyChar().leg = Char.getMyChar().arrItemBody[num35].template.part;
								break;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				short num36 = -1;
				try
				{
					num36 = msg.reader().readShort();
				}
				catch (Exception)
				{
					num36 = -1;
				}
				Char.getMyChar().ID_SUSANO = num36;
				if (Char.getMyChar().isHumanz())
				{
					DataInputStream dataInputStream = new DataInputStream(RMS.loadRMS("skill"));
					createSkill(dataInputStream.r);
				}
				else
				{
					DataInputStream dataInputStream2 = new DataInputStream(RMS.loadRMS("skill"));
					createSkill(dataInputStream2.r);
				}
				Service.gI().loadRMS("KSkill");
				Service.gI().loadRMS("OSkill");
				Service.gI().loadRMS("CSkill");
				break;
			}
			case -124:
				Char.getMyChar().readParam(msg, "Cmd.ME_LOAD_SKILL");
				Char.getMyChar().cEXP = msg.reader().readLong();
				GameScr.setLevel_Exp(Char.getMyChar().cEXP, true);
				Char.getMyChar().sPoint = msg.reader().readShort();
				Char.getMyChar().pPoint = msg.reader().readShort();
				Char.getMyChar().potential[0] = msg.reader().readShort();
				Char.getMyChar().potential[1] = msg.reader().readShort();
				Char.getMyChar().potential[2] = msg.reader().readInt();
				Char.getMyChar().potential[3] = msg.reader().readInt();
				break;
			case -123:
			{
				Char.getMyChar().xu = msg.reader().readLong();
				Char.getMyChar().yen = msg.reader().readLong();
				Char.getMyChar().luong = msg.reader().readLong();
				Char.getMyChar().cHP = msg.reader().readInt();
				Char.getMyChar().cMP = msg.reader().readInt();
				sbyte b7 = msg.reader().readByte();
				if (b7 == 1)
				{
					GameScr.gI().resetCaptcha();
					Char.getMyChar().isCaptcha = true;
				}
				else
				{
					Char.getMyChar().isCaptcha = false;
				}
				break;
			}
			case -122:
				GameCanvas.debug("SA24", 2);
				Char.getMyChar().cHP = msg.reader().readInt();
				break;
			case -121:
				GameCanvas.debug("SA25", 2);
				Char.getMyChar().cMP = msg.reader().readInt();
				break;
			case -120:
			{
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					readCharInfo(obj, msg);
				}
				break;
			}
			case -119:
			{
				GameCanvas.debug("SA26", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
				}
				break;
			}
			case sbyte.MinValue:
			{
				GameCanvas.debug("SA27", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.clevel = msg.reader().readUnsignedByte();
				}
				break;
			}
			case -117:
			{
				GameCanvas.debug("SA28", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.eff5BuffHp = msg.reader().readShort();
					obj.eff5BuffMp = msg.reader().readShort();
					obj.wp = msg.reader().readShort();
					if (obj.wp == -1)
					{
						obj.setDefaultWeapon();
					}
				}
				break;
			}
			case -116:
			{
				GameCanvas.debug("SA29", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.eff5BuffHp = msg.reader().readShort();
					obj.eff5BuffMp = msg.reader().readShort();
					obj.body = msg.reader().readShort();
					if (obj.body == -1)
					{
						obj.setDefaultBody();
					}
				}
				break;
			}
			case -113:
			{
				GameCanvas.debug("SA30", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.eff5BuffHp = msg.reader().readShort();
					obj.eff5BuffMp = msg.reader().readShort();
					obj.leg = msg.reader().readShort();
					if (obj.leg == -1)
					{
						obj.setDefaultLeg();
					}
				}
				break;
			}
			case -64:
			{
				GameCanvas.debug("SA30", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.eff5BuffHp = msg.reader().readShort();
					obj.eff5BuffMp = msg.reader().readShort();
					obj.head = msg.reader().readShort();
				}
				break;
			}
			case -63:
			{
				GameCanvas.debug("SA3001", 2);
				int num18 = msg.reader().readInt();
				Char obj2 = GameScr.findCharInMap(num18);
				if (obj2 != null)
				{
					GameCanvas.startYesNoDlg(obj2.cName + " " + mResources.replace(mResources.INVITECLAN, msg.reader().readUTF()), 88830, num18, 88811, null);
				}
				break;
			}
			case -61:
			{
				GameCanvas.debug("SA30021", 2);
				int num17 = msg.reader().readInt();
				if (GameScr.isViewClanInvite)
				{
					int num18 = num17;
					Char obj2 = GameScr.findCharInMap(num18);
					if (obj2 != null)
					{
						GameCanvas.startYesNoDlg(obj2.cName + " " + mResources.PLEASECLAN, 88831, num18, 88811, null);
					}
				}
				break;
			}
			case -62:
			{
				GameCanvas.debug("SA3001", 2);
				int num13 = msg.reader().readInt();
				string cClanName = msg.reader().readUTF();
				sbyte ctypeClan = msg.reader().readByte();
				if (Char.getMyChar().charID == num13)
				{
					Char.getMyChar().cClanName = cClanName;
					Char.getMyChar().ctypeClan = ctypeClan;
					Char.getMyChar().callEffTask(21);
					break;
				}
				Char obj = GameScr.findCharInMap(num13);
				if (obj != null)
				{
					obj.cClanName = cClanName;
					obj.ctypeClan = ctypeClan;
				}
				break;
			}
			case -112:
			{
				GameCanvas.debug("SA31", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.eff5BuffHp = msg.reader().readShort();
					obj.eff5BuffMp = msg.reader().readShort();
				}
				break;
			}
			case -111:
			{
				GameCanvas.debug("SA32", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
				}
				break;
			}
			case -110:
			{
				GameCanvas.debug("SA33", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.cx = msg.reader().readShort();
					obj.cy = msg.reader().readShort();
					obj.statusMe = 1;
					ServerEffect.addServerEffect(20, obj, 2);
				}
				break;
			}
			case -101:
			{
				GameCanvas.debug("SA34", 2);
				Effect effect3 = new Effect(msg.reader().readByte(), (int)(mSystem.getCurrentTimeMillis() / 1000) - msg.reader().readInt(), msg.reader().readInt(), msg.reader().readShort());
				Char.getMyChar().vEff.addElement(effect3);
				if (effect3.template.type == 7)
				{
					Char.getMyChar().cMiss += effect3.param;
				}
				else if (effect3.template.type == 12 || effect3.template.type == 11)
				{
					Char.getMyChar().isInvisible = true;
					ServerEffect.addServerEffect(60, Char.getMyChar().cx, Char.getMyChar().cy, 1);
				}
				else if (effect3.template.type == 14)
				{
					if (!GameScr.gI().isPaintPopup() && !GameCanvas.menu.showMenu && GameCanvas.currentDialog == null && !ChatTextField.gI().isShow)
					{
						GameCanvas.clearKeyPressed();
						GameCanvas.clearKeyHold();
					}
					Char.getMyChar().cx = msg.reader().readShort();
					Char.getMyChar().cy = msg.reader().readShort();
					Char.getMyChar().cxSend = Char.getMyChar().cx;
					Char.getMyChar().cySend = Char.getMyChar().cy;
					Char.getMyChar().cvx = 0;
					Char.getMyChar().cvy = 0;
					Char.getMyChar().statusMe = 1;
					Char.getMyChar().isSwordFlying = false;
					Char.getMyChar().flySwordDirAngle = 0;
					Char.getMyChar().flyHoverStartMs = 0L;
					Char.getMyChar().isLockMove = true;
					Service.gI().syncLastMove(Char.getMyChar().cx, Char.getMyChar().cy);
					ServerEffect.addServerEffectWithTime(76, Char.getMyChar(), effect3.timeLenght);
				}
				else if (effect3.template.type == 1)
				{
					ServerEffect.addServerEffectWithTime(48, Char.getMyChar(), effect3.timeLenght);
				}
				else if (effect3.template.type == 2)
				{
					if (!GameScr.gI().isPaintPopup() && !GameCanvas.menu.showMenu && GameCanvas.currentDialog == null && !ChatTextField.gI().isShow)
					{
						GameCanvas.clearKeyPressed();
						GameCanvas.clearKeyHold();
					}
					Char.getMyChar().cx = msg.reader().readShort();
					Char.getMyChar().cy = msg.reader().readShort();
					Char.getMyChar().cxSend = Char.getMyChar().cx;
					Char.getMyChar().cySend = Char.getMyChar().cy;
					Char.getMyChar().cvx = 0;
					Char.getMyChar().cvy = 0;
					Char.getMyChar().statusMe = 1;
					Char.getMyChar().isSwordFlying = false;
					Char.getMyChar().flySwordDirAngle = 0;
					Char.getMyChar().flyHoverStartMs = 0L;
					Char.getMyChar().isLockMove = true;
					Char.getMyChar().isLockAttack = true;
					Service.gI().syncLastMove(Char.getMyChar().cx, Char.getMyChar().cy);
				}
				else if (effect3.template.type == 3)
				{
					if (!GameScr.gI().isPaintPopup() && !GameCanvas.menu.showMenu && GameCanvas.currentDialog == null && !ChatTextField.gI().isShow)
					{
						GameCanvas.clearKeyPressed();
						GameCanvas.clearKeyHold();
					}
					Char.getMyChar().cx = msg.reader().readShort();
					Char.getMyChar().cy = msg.reader().readShort();
					Char.getMyChar().cxSend = Char.getMyChar().cx;
					Char.getMyChar().cySend = Char.getMyChar().cy;
					Char.getMyChar().cvx = 0;
					Char.getMyChar().cvy = 0;
					Char.getMyChar().statusMe = 1;
					Char.getMyChar().isSwordFlying = false;
					Char.getMyChar().flySwordDirAngle = 0;
					Char.getMyChar().flyHoverStartMs = 0L;
					Char.isLockKey = true;
					Service.gI().syncLastMove(Char.getMyChar().cx, Char.getMyChar().cy);
					ServerEffect.addServerEffectWithTime(43, Char.getMyChar(), effect3.timeLenght);
				}
				break;
			}
			case -98:
				GameCanvas.debug("SA344", 2);
				try
				{
					Char obj = GameScr.findCharInMap(msg.reader().readInt());
					if (obj != null)
					{
						Effect effect3 = new Effect(msg.reader().readByte(), (int)(mSystem.getCurrentTimeMillis() / 1000) - msg.reader().readInt(), msg.reader().readInt(), msg.reader().readShort());
						obj.vEff.addElement(effect3);
						if (effect3.template.type == 12 || effect3.template.type == 11)
						{
							obj.isInvisible = true;
							ServerEffect.addServerEffect(60, obj.cx, obj.cy, 1);
						}
						else if (effect3.template.type == 14)
						{
							obj.cx = (obj.cxMoveLast = msg.reader().readShort());
							obj.cy = (obj.cyMoveLast = msg.reader().readShort());
							obj.statusMe = 1;
							ServerEffect.addServerEffectWithTime(76, obj, effect3.timeLenght);
						}
						else if (effect3.template.type == 1)
						{
							ServerEffect.addServerEffectWithTime(48, obj, effect3.timeLenght);
						}
						else if (effect3.template.type == 2)
						{
							obj.cx = (obj.cxMoveLast = msg.reader().readShort());
							obj.cy = (obj.cyMoveLast = msg.reader().readShort());
							obj.statusMe = 1;
							obj.isLockAttack = true;
						}
						else if (effect3.template.type == 3)
						{
							obj.cx = (obj.cxMoveLast = msg.reader().readShort());
							obj.cy = (obj.cyMoveLast = msg.reader().readShort());
							obj.statusMe = 1;
							ServerEffect.addServerEffectWithTime(43, obj, effect3.timeLenght);
						}
					}
					break;
				}
				catch (Exception)
				{
					break;
				}
			case -100:
			{
				GameCanvas.debug("SA35", 2);
				EffectTemplate effectTemplate = Effect.effTemplates[msg.reader().readByte()];
				for (int num20 = 0; num20 < Char.getMyChar().vEff.size(); num20++)
				{
					effect = (Effect)Char.getMyChar().vEff.elementAt(num20);
					if (effect != null && effect.template.type == effectTemplate.type)
					{
						if (effect.template.type == 7)
						{
							Char.getMyChar().cMiss -= effect.param;
						}
						effect.template = effectTemplate;
						effect.timeStart = (int)(mSystem.getCurrentTimeMillis() / 1000) - msg.reader().readInt();
						effect.timeLenght = msg.reader().readInt() / 1000;
						effect.param = msg.reader().readShort();
						if (effect.template.type == 7)
						{
							Char.getMyChar().cMiss += effect.param;
						}
						break;
					}
				}
				break;
			}
			case -97:
				GameCanvas.debug("SA355", 2);
				try
				{
					Char obj = GameScr.findCharInMap(msg.reader().readInt());
					if (obj == null)
					{
						break;
					}
					EffectTemplate effectTemplate = Effect.effTemplates[msg.reader().readByte()];
					for (int num19 = 0; num19 < obj.vEff.size(); num19++)
					{
						effect = (Effect)obj.vEff.elementAt(num19);
						if (effect != null && effect.template.type == effectTemplate.type)
						{
							effect.template = effectTemplate;
							effect.timeStart = (int)(mSystem.getCurrentTimeMillis() / 1000) - msg.reader().readInt();
							effect.timeLenght = msg.reader().readInt() / 1000;
							effect.param = msg.reader().readShort();
							break;
						}
					}
					break;
				}
				catch (Exception)
				{
					break;
				}
			case -99:
			{
				GameCanvas.debug("SA36", 2);
				int num14 = msg.reader().readByte();
				effect = null;
				for (int num26 = 0; num26 < Char.getMyChar().vEff.size(); num26++)
				{
					effect = (Effect)Char.getMyChar().vEff.elementAt(num26);
					if (effect != null && effect.template.id == num14)
					{
						if (effect.template.type == 7)
						{
							Char.getMyChar().cMiss -= effect.param;
						}
						Char.getMyChar().vEff.removeElementAt(num26);
						break;
					}
				}
				if (effect == null)
				{
					break;
				}
				if (effect.template.type == 0 || effect.template.type == 12)
				{
					Char.getMyChar().cHP = msg.reader().readInt();
					Char.getMyChar().cMP = msg.reader().readInt();
					if (effect.template.type == 0)
					{
						InfoMe.addInfo(mResources.EFF_REMOVE);
					}
					else if (effect.template.type == 12)
					{
						Char.getMyChar().isInvisible = false;
						ServerEffect.addServerEffect(60, Char.getMyChar().cx, Char.getMyChar().cy, 1);
					}
				}
				else if (effect.template.type == 4 || effect.template.type == 13 || effect.template.type == 17)
				{
					Char.getMyChar().cHP = msg.reader().readInt();
				}
				else if (effect.template.type == 23)
				{
					Char.getMyChar().cHP = msg.reader().readInt();
					Char.getMyChar().cMaxHP = msg.reader().readInt();
				}
				else if (effect.template.type == 11)
				{
					Char.getMyChar().isInvisible = false;
					ServerEffect.addServerEffect(60, Char.getMyChar().cx, Char.getMyChar().cy, 1);
				}
				else if (effect.template.type == 14)
				{
					Char.getMyChar().isLockMove = false;
				}
				else if (effect.template.type == 2)
				{
					Char.getMyChar().isLockMove = false;
					Char.getMyChar().isLockAttack = false;
					ServerEffect.addServerEffect(77, Char.getMyChar().cx, Char.getMyChar().cy - 9, 1);
				}
				else if (effect.template.type == 3)
				{
					Char.isLockKey = false;
				}
				break;
			}
			case -96:
			{
				GameCanvas.debug("SA366", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				GameCanvas.debug("SA366x1", 2);
				if (obj == null)
				{
					break;
				}
				GameCanvas.debug("SA366x2", 2);
				int num14 = msg.reader().readByte();
				Effect effect2 = null;
				for (int num15 = 0; num15 < obj.vEff.size(); num15++)
				{
					GameCanvas.debug("SA366x3k" + num15, 2);
					effect2 = (Effect)obj.vEff.elementAt(num15);
					if (effect2 != null)
					{
						if (effect2.template.id == num14)
						{
							obj.vEff.removeElementAt(num15);
							break;
						}
						GameCanvas.debug("SA366x3i" + num15, 2);
					}
				}
				GameCanvas.debug("SA366x5", 2);
				if (effect2 != null)
				{
					if (effect2.template.type == 0)
					{
						GameCanvas.debug("SA366x5a2", 2);
						obj.cHP = msg.reader().readInt();
						obj.cMP = msg.reader().readInt();
					}
					else if (effect2.template.type == 11)
					{
						obj.cx = (obj.cxMoveLast = msg.reader().readUnsignedShort());
						obj.cy = (obj.cyMoveLast = msg.reader().readUnsignedShort());
						obj.isInvisible = false;
						ServerEffect.addServerEffect(60, obj.cx, obj.cy, 1);
					}
					else if (effect2.template.type == 12)
					{
						obj.cHP = msg.reader().readInt();
						obj.cMP = msg.reader().readInt();
						obj.isInvisible = false;
						ServerEffect.addServerEffect(60, obj.cx, obj.cy, 1);
					}
					else if (effect2.template.type == 4 || effect2.template.type == 13 || effect2.template.type == 17)
					{
						obj.cHP = msg.reader().readInt();
					}
					else if (effect2.template.type == 23)
					{
						Char.getMyChar().cHP = msg.reader().readInt();
						Char.getMyChar().cMaxHP = msg.reader().readInt();
					}
					else if (effect2.template.type == 2)
					{
						obj.isLockAttack = false;
						ServerEffect.addServerEffect(77, obj.cx, obj.cy - 9, 1);
					}
				}
				GameCanvas.debug("SA366x7", 2);
				break;
			}
			case -95:
				GameCanvas.debug("SS_T9", 2);
				GameScr.gI().timeLengthMap = msg.reader().readInt();
				GameScr.gI().timeStartMap = (int)(mSystem.getCurrentTimeMillis() / 1000);
				break;
			case -94:
			{
				GameCanvas.debug("SY1", 2);
				int index2 = msg.reader().readByte();
				Npc npc2 = (Npc)GameScr.vNpc.elementAt(index2);
				npc2.statusMe = msg.reader().readByte();
				if (npc2.statusMe == 15 && Char.getMyChar() != null && Char.getMyChar().npcFocus == npc2)
				{
					Char.getMyChar().npcFocus = null;
				}
				if (npc2.template.npcTemplateId == 31 && npc2.statusMe == 15)
				{
					GameScr.startLanterns(npc2.cx, npc2.cy);
				}
				break;
			}
			case -92:
			{
				GameCanvas.debug("SY3", 2);
				int charId = msg.reader().readInt();
				Char obj = ((charId != Char.getMyChar().charID) ? GameScr.findCharInMap(charId) : Char.getMyChar());
				if (obj != null)
				{
					obj.cTypePk = msg.reader().readByte();
				}
				break;
			}
			case -59:
			{
				int charId = msg.reader().readInt();
				Char obj = ((charId != Char.getMyChar().charID) ? GameScr.findCharInMap(charId) : Char.getMyChar());
				obj.cHP = msg.reader().readInt();
				obj.cMaxHP = msg.reader().readInt();
				break;
			}
			case -58:
				GameScr.gI().resetButton();
				GameCanvas.timeBallEffect = 70;
				GameCanvas.isBallEffect = true;
				ServerEffect.addServerEffect(119, GameScr.gW2 + GameScr.cmx, GameScr.gH2 + GameScr.cmy, 1);
				break;
			case -57:
				GameCanvas.timeBallEffect = 40;
				GameCanvas.isBallEffect = true;
				break;
			case -56:
			{
				int charId = msg.reader().readInt();
				Char obj = GameScr.findCharInMap(charId);
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.coat = (short)msg.reader().readUnsignedShort();
				}
				break;
			}
			case -55:
			{
				int charId = msg.reader().readInt();
				Char obj = GameScr.findCharInMap(charId);
				if (obj != null)
				{
					obj.cHP = msg.reader().readInt();
					obj.cMaxHP = msg.reader().readInt();
					obj.glove = (short)msg.reader().readUnsignedShort();
				}
				break;
			}
			case -54:
			{
				int charId = msg.reader().readInt();
				Char obj = ((Char.getMyChar().charID != charId) ? GameScr.findCharInMap(charId) : Char.getMyChar());
				if (obj == null)
				{
					break;
				}
				obj.arrItemMounts = new Item[5];
				obj.isNewMount = (obj.isWolf = (obj.isMoto = (obj.isMotoBehind = false)));
				for (int num22 = 0; num22 < obj.arrItemMounts.Length; num22++)
				{
					short num23 = msg.reader().readShort();
					if (num23 == -1)
					{
						continue;
					}
					obj.arrItemMounts[num22] = new Item();
					obj.arrItemMounts[num22].typeUI = 41;
					obj.arrItemMounts[num22].indexUI = num22;
					obj.arrItemMounts[num22].template = ItemTemplates.get(num23);
					obj.arrItemMounts[num22].upgrade = msg.reader().readByte();
					obj.arrItemMounts[num22].expires = msg.reader().readLong();
					obj.arrItemMounts[num22].sys = msg.reader().readByte();
					obj.arrItemMounts[num22].isLock = true;
					if (num22 == 4)
					{
						if (obj.arrItemMounts[num22].template.id == 485 || obj.arrItemMounts[num22].template.id == 524)
						{
							obj.isMoto = true;
						}
						else if (obj.arrItemMounts[num22].template.id == 443 || obj.arrItemMounts[num22].template.id == 523)
						{
							obj.isWolf = true;
						}
						else
						{
							obj.isNewMount = true;
							obj.GetNewMount();
						}
					}
					int num24 = msg.reader().readByte();
					obj.arrItemMounts[num22].options = new MyVector();
					for (int num25 = 0; num25 < num24; num25++)
					{
						obj.arrItemMounts[num22].options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
					}
				}
				break;
			}
			case -78:
				GameCanvas.debug("SY4", 2);
				ServerEffect.addServerEffect(msg.reader().readShort(), Char.getMyChar().cx, Char.getMyChar().cy, 1);
				break;
			case -73:
			{
				GameCanvas.debug("SY4", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob = Mob.get_Mob(iD);
				ServerEffect.addServerEffect(67, mob.x, mob.y, 1);
				break;
			}
			case -72:
				GameCanvas.debug("SY4", 2);
				Char.getMyChar().luong = msg.reader().readLong();
				break;
			case -71:
			{
				GameCanvas.debug("SY422", 2);
				long num21 = msg.reader().readLong();
				Char.getMyChar().luong += num21;
				GameScr.startFlyText("+" + num21, Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch - 10, 0, -2, mFont.ADDMONEY);
				InfoMe.addInfo(mResources.RECEIVE + " " + num21 + " " + mResources.GOLD, 20, mFont.tahoma_7_yellow);
				break;
			}
			case -68:
			{
				GameCanvas.debug("SY42222E", 2);
				Char obj = GameScr.findCharInMap(msg.reader().readInt());
				if (obj != null)
				{
					int num12 = msg.reader().readShort();
					sbyte b5 = msg.reader().readByte();
					if (num12 > 0)
					{
						short pointx2 = (short)obj.cx;
						short pointy2 = (short)(obj.cy - 40);
						obj.mobMe = new Mob(-1, false, false, false, false, false, num12, 1, 0, 0, 0, pointx2, pointy2, 4, 0, (b5 != 0) ? true : false, false);
						obj.mobMe.status = 5;
					}
					else
					{
						obj.mobMe = null;
					}
				}
				break;
			}
			case -65:
			{
				string text = msg.reader().readUTF();
				sbyte[] data = new sbyte[msg.reader().readInt()];
				msg.reader().read(ref data);
				if (data.Length == 0)
				{
					data = null;
				}
				sbyte b6 = 0;
				try
				{
					b6 = msg.reader().readByte();
				}
				catch (Exception)
				{
				}
				if (text.Equals("KSkill"))
				{
					GameScr.gI().onKSkill(data);
				}
				else if (text.Equals("OSkill"))
				{
					GameScr.gI().onOSkill(data);
				}
				else if (text.Equals("CSkill"))
				{
					GameScr.gI().onCSkill(data);
				}
				break;
			}
			case -69:
			{
				GameCanvas.debug("SY42222EE", 2);
				int num12 = msg.reader().readShort();
				sbyte b5 = msg.reader().readByte();
				if (num12 > 0)
				{
					short pointx = (short)Char.getMyChar().cx;
					short pointy = (short)(Char.getMyChar().cy - 40);
					Char.getMyChar().mobMe = new Mob(-1, false, false, false, false, false, num12, 1, 0, 0, 0, pointx, pointy, 4, 0, (b5 != 0) ? true : false, false);
					Char.getMyChar().mobMe.status = 5;
				}
				else
				{
					Char.getMyChar().mobMe = null;
				}
				break;
			}
			case -77:
				GameCanvas.debug("SY5", 2);
				try
				{
					GameScr.vPtMap.removeAllElements();
					while (true)
					{
						GameScr.vPtMap.addElement(new Party(msg.reader().readByte(), msg.reader().readUnsignedByte(), msg.reader().readUTF(), msg.reader().readByte()));
					}
				}
				catch (Exception)
				{
				}
				GameScr.gI().refreshFindTeam();
				break;
			case -76:
			{
				bool isPartyLocked = msg.reader().readBoolean();
				if (GameScr.vParty != null && GameScr.vParty.size() > 0)
				{
					((Party)GameScr.vParty.firstElement()).isLock = isPartyLocked;
				}
				break;
			}
			case -75:
				Char.getMyChar().arrItemBox[msg.reader().readByte()] = null;
				break;
			case -74:
				InfoDlg.showWait(msg.reader().readUTF());
				break;
			case -80:
				Char.getMyChar().arrItemBody[msg.reader().readByte()] = null;
				break;
			case -91:
			{
				GameCanvas.debug("SY6", 2);
				int num10 = msg.reader().readUnsignedByte();
				Item[] array3 = new Item[num10];
				for (int num11 = 0; num11 < Char.getMyChar().arrItemBag.Length; num11++)
				{
					array3[num11] = Char.getMyChar().arrItemBag[num11];
				}
				Char.getMyChar().arrItemBag = array3;
				Char.getMyChar().arrItemBag[msg.reader().readUnsignedByte()] = null;
				InfoMe.addInfo(mResources.BAG_EXPANDED + " " + Char.getMyChar().arrItemBag.Length + " ô");
				break;
			}
			case -90:
			{
				GameCanvas.debug("SY7", 2);
				for (int num9 = 0; num9 < GameScr.vNpc.size(); num9++)
				{
					Npc npc = (Npc)GameScr.vNpc.elementAt(num9);
					if (npc != null && npc.statusMe == 15)
					{
						npc.statusMe = 1;
						break;
					}
				}
				switch ((int)msg.reader().readByte())
				{
				case 1:
					InfoMe.addInfo(mResources.PROTECT_FAR, 20, mFont.tahoma_7_yellow);
					break;
				case 2:
					InfoMe.addInfo(mResources.PROTECT_INJURE, 20, mFont.tahoma_7_yellow);
					break;
				}
				break;
			}
			case -89:
				GameCanvas.isLoading = false;
				GameCanvas.debug("SY8", 2);
				try
				{
					string waitNotice = msg.reader().readUTF();
					InfoMe.addInfo(waitNotice, 20, mFont.tahoma_7_yellow);
					global::Functions.Auto.Handle.OnAutoSellServerNotice(waitNotice, false);
				}
				catch (Exception)
				{
				}
				InfoDlg.hide();
				GameCanvas.endDlg();
				TileMap.HuyLockMap();
				AutoUpgrade.OnServerError(null);
				break;
			case -87:
			{
				GameCanvas.debug("SY9", 2);
				int index = msg.reader().readByte();
				Party party = (Party)GameScr.vParty.elementAt(index);
				GameScr.vParty.setElementAt(GameScr.vParty.elementAt(0), index);
				if (party != null)
				{
					GameScr.vParty.setElementAt(party, 0);
				}
				GameScr.gI().refreshTeam();
				if (party != null)
				{
					InfoMe.addInfo(party.name + mResources.TEAMLEADER_CHANGE, 20, mFont.tahoma_7_yellow);
				}
				break;
			}
			case -86:
				GameCanvas.debug("SYA1", 2);
				GameScr.vParty.removeAllElements();
				GameScr.gI().refreshTeam();
				InfoMe.addInfo(mResources.MOVEOUT_ME, 20, mFont.tahoma_7_yellow);
				break;
			case -85:
			{
				GameCanvas.debug("SYA2", 2);
				GameScr.vFriend.removeAllElements();
				try
				{
					while (true)
					{
						GameScr.vFriend.addElement(new Friend(msg.reader().readUTF(), msg.reader().readByte()));
					}
				}
				catch (Exception)
				{
				}
				for (int k = 0; k < GameScr.vFriendWait.size(); k++)
				{
					GameScr.vFriend.addElement(GameScr.vFriendWait.elementAt(k));
				}
				GameScr.gI().sortList(0);
				break;
			}
			case -84:
				GameCanvas.debug("SYA3", 2);
				GameScr.vEnemies.removeAllElements();
				try
				{
					while (true)
					{
						GameScr.vEnemies.addElement(new Friend(msg.reader().readUTF(), msg.reader().readByte()));
					}
				}
				catch (Exception)
				{
				}
				GameScr.gI().sortList(1);
				break;
			case -83:
			{
				GameCanvas.debug("SYA4", 2);
				string value = msg.reader().readUTF();
				for (int j = 0; j < GameScr.vFriend.size(); j++)
				{
					Friend friend2 = (Friend)GameScr.vFriend.elementAt(j);
					if (friend2 != null && friend2.friendName.Equals(value))
					{
						GameScr.indexRow = 0;
						GameScr.vFriend.removeElementAt(j);
						GameScr.gI().actRemoveWaitAcceptFriend(value);
						break;
					}
				}
				if (GameScr.isPaintFriend)
				{
					GameScr.gI().sortList(0);
					GameScr.indexRow = 0;
					GameScr.scrMain.clear();
				}
				break;
			}
			case -82:
			{
				GameCanvas.debug("SYA5", 2);
				string value = msg.reader().readUTF();
				for (int i = 0; i < GameScr.vEnemies.size(); i++)
				{
					Friend friend = (Friend)GameScr.vEnemies.elementAt(i);
					if (friend != null && friend.friendName.Equals(value))
					{
						GameScr.indexRow = 0;
						GameScr.vEnemies.removeElementAt(i);
						break;
					}
				}
				GameScr.gI().sortList(0);
				break;
			}
			case -81:
				GameCanvas.debug("SYA6", 2);
				Char.getMyChar().cPk = msg.reader().readByte();
				Char.getMyChar().charFocus = null;
				break;
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}
}
