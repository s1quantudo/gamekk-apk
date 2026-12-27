using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller
{

	private void createItem(myReader d)
	{
		GameScr.vcItem = d.readByte();
		GameScr.iOptionTemplates = new ItemOptionTemplate[d.readUnsignedByte()];
		for (int i = 0; i < GameScr.iOptionTemplates.Length; i++)
		{
			GameScr.iOptionTemplates[i] = new ItemOptionTemplate();
			GameScr.iOptionTemplates[i].id = i;
			GameScr.iOptionTemplates[i].name = d.readUTF();
			GameScr.iOptionTemplates[i].type = d.readByte();
		}
		int num = d.readShort();
		for (int j = 0; j < num; j++)
		{
			ItemTemplate it = new ItemTemplate((short)j, d.readByte(), d.readByte(), d.readUTF(), d.readUTF(), d.readByte(), d.readShort(), d.readShort(), d.readBoolean());
			ItemTemplates.add(it);
		}
	}

	private void createSkill(myReader d)
	{
		GameScr.vcSkill = d.readByte();
		GameScr.sOptionTemplates = new SkillOptionTemplate[d.readByte()];
		for (int i = 0; i < GameScr.sOptionTemplates.Length; i++)
		{
			GameScr.sOptionTemplates[i] = new SkillOptionTemplate();
			GameScr.sOptionTemplates[i].id = i;
			GameScr.sOptionTemplates[i].name = d.readUTF();
		}
		GameScr.nClasss = new NClass[d.readUnsignedByte()];
		for (int j = 0; j < GameScr.nClasss.Length; j++)
		{
			GameScr.nClasss[j] = new NClass();
			GameScr.nClasss[j].classId = j;
			GameScr.nClasss[j].name = d.readUTF();
			GameScr.nClasss[j].skillTemplates = new SkillTemplate[d.readByte()];
			for (int k = 0; k < GameScr.nClasss[j].skillTemplates.Length; k++)
			{
				GameScr.nClasss[j].skillTemplates[k] = new SkillTemplate();
				GameScr.nClasss[j].skillTemplates[k].id = d.readByte();
				GameScr.nClasss[j].skillTemplates[k].name = d.readUTF();
				GameScr.nClasss[j].skillTemplates[k].maxPoint = d.readByte();
				GameScr.nClasss[j].skillTemplates[k].type = d.readByte();
				GameScr.nClasss[j].skillTemplates[k].iconId = d.readShort();
				int lineWidth = 150;
				if (GameCanvas.w == 128 || GameCanvas.h <= 208)
				{
					lineWidth = 100;
				}
				GameScr.nClasss[j].skillTemplates[k].description = mFont.tahoma_7_white.splitFontArray(d.readUTF(), lineWidth);
				GameScr.nClasss[j].skillTemplates[k].skills = new Skill[d.readByte()];
				for (int l = 0; l < GameScr.nClasss[j].skillTemplates[k].skills.Length; l++)
				{
					GameScr.nClasss[j].skillTemplates[k].skills[l] = new Skill();
					GameScr.nClasss[j].skillTemplates[k].skills[l].skillId = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].template = GameScr.nClasss[j].skillTemplates[k];
					GameScr.nClasss[j].skillTemplates[k].skills[l].point = d.readByte();
					GameScr.nClasss[j].skillTemplates[k].skills[l].level = d.readByte();
					GameScr.nClasss[j].skillTemplates[k].skills[l].manaUse = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].coolDown = d.readInt();
					GameScr.nClasss[j].skillTemplates[k].skills[l].dx = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].dy = d.readShort();
					GameScr.nClasss[j].skillTemplates[k].skills[l].maxFight = d.readByte();
					GameScr.nClasss[j].skillTemplates[k].skills[l].options = new SkillOption[d.readByte()];
					for (int m = 0; m < GameScr.nClasss[j].skillTemplates[k].skills[l].options.Length; m++)
					{
						GameScr.nClasss[j].skillTemplates[k].skills[l].options[m] = new SkillOption();
						GameScr.nClasss[j].skillTemplates[k].skills[l].options[m].param = d.readShort();
						GameScr.nClasss[j].skillTemplates[k].skills[l].options[m].optionTemplate = GameScr.sOptionTemplates[d.readByte()];
					}
					Skills.add(GameScr.nClasss[j].skillTemplates[k].skills[l]);
				}
			}
		}
	}

	private void createMap(myReader d)
	{
		GameScr.vcMap = d.readByte();
		TileMap.mapNames = new string[d.readUnsignedByte()];
		for (int i = 0; i < TileMap.mapNames.Length; i++)
		{
			TileMap.mapNames[i] = d.readUTF();
		}
		Npc.arrNpcTemplate = new NpcTemplate[d.readByte()];
		for (sbyte b = 0; b < Npc.arrNpcTemplate.Length; b++)
		{
			Npc.arrNpcTemplate[b] = new NpcTemplate();
			Npc.arrNpcTemplate[b].npcTemplateId = b;
			Npc.arrNpcTemplate[b].name = d.readUTF();
			Npc.arrNpcTemplate[b].headId = d.readShort();
			Npc.arrNpcTemplate[b].bodyId = d.readShort();
			Npc.arrNpcTemplate[b].legId = d.readShort();
			Npc.arrNpcTemplate[b].menu = new string[d.readByte()][];
			for (int j = 0; j < Npc.arrNpcTemplate[b].menu.Length; j++)
			{
				Npc.arrNpcTemplate[b].menu[j] = new string[d.readByte()];
				for (int k = 0; k < Npc.arrNpcTemplate[b].menu[j].Length; k++)
				{
					Npc.arrNpcTemplate[b].menu[j][k] = d.readUTF();
				}
			}
		}
		int num = d.readShort();
		Mob.arrMobTemplate = new MobTemplate[num];
		for (int l = 0; l < num; l++)
		{
			Mob.arrMobTemplate[l] = new MobTemplate();
			Mob.arrMobTemplate[l].mobTemplateId = (short)l;
			Mob.arrMobTemplate[l].type = d.readByte();
			Mob.arrMobTemplate[l].name = d.readUTF();
			Mob.arrMobTemplate[l].hp = d.readLong();
			Mob.arrMobTemplate[l].rangeMove = d.readByte();
			Mob.arrMobTemplate[l].speed = d.readByte();
		}
	}

	private void createData(myReader d)
	{
		GameScr.vcData = d.readByte();
		RMS.saveRMS("nj_arrow", NinjaUtil.readByteArray(d));
		RMS.saveRMS("nj_effect", NinjaUtil.readByteArray(d));
		RMS.saveRMS("nj_image", NinjaUtil.readByteArray(d));
		RMS.saveRMS("nj_part", NinjaUtil.readByteArray(d));
		RMS.saveRMS("nj_skill", NinjaUtil.readByteArray(d));
		GameScr.tasks = new sbyte[d.readByte()][];
		GameScr.mapTasks = new sbyte[GameScr.tasks.Length][];
		for (int i = 0; i < GameScr.tasks.Length; i++)
		{
			GameScr.tasks[i] = new sbyte[d.readByte()];
			GameScr.mapTasks[i] = new sbyte[GameScr.tasks[i].Length];
			for (int j = 0; j < GameScr.tasks[i].Length; j++)
			{
				GameScr.tasks[i][j] = d.readByte();
				GameScr.mapTasks[i][j] = d.readByte();
			}
		}
		GameScr.exps = new long[d.readUnsignedByte()];
		for (int k = 0; k < GameScr.exps.Length; k++)
		{
			GameScr.exps[k] = d.readLong();
		}
		GameScr.crystals = new int[d.readByte()];
		for (int l = 0; l < GameScr.crystals.Length; l++)
		{
			GameScr.crystals[l] = d.readInt();
		}
		GameScr.upClothe = new int[d.readByte()];
		for (int m = 0; m < GameScr.upClothe.Length; m++)
		{
			GameScr.upClothe[m] = d.readInt();
		}
		GameScr.upAdorn = new int[d.readByte()];
		for (int n = 0; n < GameScr.upAdorn.Length; n++)
		{
			GameScr.upAdorn[n] = d.readInt();
		}
		GameScr.upWeapon = new int[d.readByte()];
		for (int num = 0; num < GameScr.upWeapon.Length; num++)
		{
			GameScr.upWeapon[num] = d.readInt();
		}
		GameScr.coinUpCrystals = new int[d.readByte()];
		for (int num2 = 0; num2 < GameScr.coinUpCrystals.Length; num2++)
		{
			GameScr.coinUpCrystals[num2] = d.readInt();
		}
		GameScr.coinUpClothes = new int[d.readByte()];
		for (int num3 = 0; num3 < GameScr.coinUpClothes.Length; num3++)
		{
			GameScr.coinUpClothes[num3] = d.readInt();
		}
		GameScr.coinUpAdorns = new int[d.readByte()];
		for (int num4 = 0; num4 < GameScr.coinUpAdorns.Length; num4++)
		{
			GameScr.coinUpAdorns[num4] = d.readInt();
		}
		GameScr.coinUpWeapons = new int[d.readByte()];
		for (int num5 = 0; num5 < GameScr.coinUpWeapons.Length; num5++)
		{
			GameScr.coinUpWeapons[num5] = d.readInt();
		}
		GameScr.goldUps = new int[d.readByte()];
		for (int num6 = 0; num6 < GameScr.goldUps.Length; num6++)
		{
			GameScr.goldUps[num6] = d.readInt();
		}
		GameScr.maxPercents = new int[d.readByte()];
		for (int num7 = 0; num7 < GameScr.maxPercents.Length; num7++)
		{
			GameScr.maxPercents[num7] = d.readInt();
		}
		Effect.effTemplates = new EffectTemplate[d.readByte()];
		for (int num8 = 0; num8 < Effect.effTemplates.Length; num8++)
		{
			Effect.effTemplates[num8] = new EffectTemplate();
			Effect.effTemplates[num8].id = d.readByte();
			Effect.effTemplates[num8].type = d.readByte();
			Effect.effTemplates[num8].name = d.readUTF();
			Effect.effTemplates[num8].iconId = d.readShort();
		}
	}

	public static Image createImage(sbyte[] arr)
	{
		try
		{
			return Image.createImage(arr, 0, arr.Length);
		}
		catch (Exception)
		{
			Out.println("loi tao hinh tai createImage cua controler");
		}
		return null;
	}

	public int[] arraysbyte2Int(sbyte[] b)
	{
		int[] array = new int[b.Length];
		for (int i = 0; i < b.Length; i++)
		{
			int num = b[i];
			if (num < 0)
			{
				num += 256;
			}
			array[i] = num;
		}
		return array;
	}

	public void loadInfoMap(Message msg)
	{
		try
		{
			Char.getMyChar().cx = (Char.getMyChar().cxSend = (Char.getMyChar().cxFocus = msg.reader().readShort()));
			Char.getMyChar().cy = (Char.getMyChar().cySend = (Char.getMyChar().cyFocus = msg.reader().readShort()));
			int num = msg.reader().readByte();
			for (int i = 0; i < num; i++)
			{
				TileMap.vGo.addElement(new Waypoint(msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort()));
			}
			num = msg.reader().readByte();
			for (sbyte b = 0; b < num; b++)
			{
				Mob mob = new Mob(b, msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readBoolean(), msg.reader().readShort(), msg.reader().readByte(), msg.reader().readLong(), msg.reader().readUnsignedByte(), msg.reader().readLong(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readByte(), msg.reader().readByte(), msg.reader().readBoolean(), false);
				if (Mob.arrMobTemplate[mob.templateId].type != 0)
				{
					if (b % 3 == 0)
					{
						mob.dir = -1;
					}
					else
					{
						mob.dir = 1;
					}
					mob.x += 10 - b % 20;
				}
				GameScr.vMob.addElement(mob);
			}
			num = msg.reader().readByte();
			for (byte b2 = 0; b2 < num; b2++)
			{
				GameScr.vBuNhin.addElement(new BuNhin(msg.reader().readUTF(), msg.reader().readShort(), msg.reader().readShort()));
			}
			num = msg.reader().readByte();
			for (int j = 0; j < num; j++)
			{
				GameScr.vNpc.addElement(new Npc(j, msg.reader().readByte(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readByte()));
			}
			num = msg.reader().readByte();
			for (int k = 0; k < num; k++)
			{
				ItemMap itemMap = new ItemMap(msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort());
				bool flag = false;
				for (int l = 0; l < GameScr.vItemMap.size(); l++)
				{
					ItemMap itemMap2 = (ItemMap)GameScr.vItemMap.elementAt(l);
					if (itemMap2.itemMapID == itemMap.itemMapID)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					GameScr.vItemMap.addElement(itemMap);
				}
			}
			GameScr.loadCamera(false);
			try
			{
				TileMap.mapName1 = null;
				TileMap.mapName1 = msg.reader().readUTF();
				TileMap.mapName = TileMap.mapName1;
			}
			catch (Exception)
			{
			}
			try
			{
				TileMap.locationStand.clear();
				int num2 = msg.reader().readUnsignedByte();
				for (int m = 0; m < num2; m++)
				{
					int num3 = msg.reader().readUnsignedByte();
					int num4 = msg.reader().readUnsignedByte();
					string k2 = (short)(num4 * TileMap.tmw + num3) + string.Empty;
					TileMap.locationStand.put(k2, "location");
				}
			}
			catch (Exception ex2)
			{
				ex2.ToString();
			}
			TileMap.loadMap(TileMap.tileID);
			Char.getMyChar().isSwordFlying = false;
			Char.getMyChar().flySwordDirAngle = 0;
			Char.getMyChar().flySwordSmoothPitch = 0f;
			Char.getMyChar().flyHoverStartMs = 0L;
			Char.getMyChar().flyTrailCount = 0;
			Char.getMyChar().flySwordLastSyncedFlying = false;
			Char.getMyChar().flySwordLastSyncedAngle = 0;
			Char.getMyChar().cvx = 0;
			Char.getMyChar().statusMe = 4;
			GameScr.gI().loadGameScr();
			GameCanvas.loadBG(TileMap.bgID);
			Char.isLockKey = false;
			Char.ischangingMap = false;
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			GameScr.gI().switchToMe();
			InfoDlg.hide();
			InfoDlg.show(TileMap.mapName, mResources.ZONE + " " + TileMap.zoneID, 30);
			Party.refreshAll();
			GameCanvas.endDlg();
			GameCanvas.isLoading = false;
			global::Functions.Auto.CaveFarmPort.Local.MapReady(TileMap.mapID, TileMap.zoneID, GameScr.vMob.size());
		}
		catch (Exception ex3)
		{
			Debug.Log("EROR: " + ex3.Message);
		}
	 	TileMap.HuyLockMap();
        if (!Handle.FirstZone)
        {
            Handle.timeChangeZone = mSystem.currentTimeMillis();
        }
        Handle.FirstZone = false;
        map = TileMap.mapID;
    }
}
