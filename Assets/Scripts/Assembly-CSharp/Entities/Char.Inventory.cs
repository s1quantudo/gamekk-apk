using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	private static void ensureParsedLootItemIds()
	{
		string cur = cfgLootItemIds ?? string.Empty;
		if (string.Equals(_parsedLootItemIdsSrc, cur, StringComparison.Ordinal))
		{
			return;
		}
		_parsedLootItemIdsSrc = cur;
		if (string.IsNullOrEmpty(cur))
		{
			_parsedLootItemIds = new int[0];
			return;
		}
		string[] parts = cur.Split(new char[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		int[] tmp = new int[parts.Length > 64 ? 64 : parts.Length];
		int count = 0;
		for (int i = 0; i < parts.Length && count < tmp.Length; i++)
		{
			int val;
			if (int.TryParse(parts[i].Trim(), out val) && val >= 0)
			{
				bool dup = false;
				for (int j = 0; j < count; j++)
				{
					if (tmp[j] == val) { dup = true; break; }
				}
				if (!dup)
				{
					tmp[count++] = val;
				}
			}
		}
		if (count == tmp.Length)
		{
			_parsedLootItemIds = tmp;
		}
		else
		{
			int[] exact = new int[count];
			Array.Copy(tmp, 0, exact, 0, count);
			_parsedLootItemIds = exact;
		}
	}

	public static bool containsOnlineLootItemId(int itemId)
	{
		ensureParsedLootItemIds();
		for (int i = 0; i < _parsedLootItemIds.Length; i++)
		{
			if (_parsedLootItemIds[i] == itemId)
			{
				return true;
			}
		}
		return false;
	}

	private static bool isSpecialLowLevelEquip(int id)
	{
		return id == 712 || id == 713 || (id >= 746 && id <= 759) || id == 715 || id == 716;
	}

	private static bool isMountEquipItem(int id, int type)
	{
		if (type >= 29 && type <= 32)
		{
			return true;
		}
		return (id >= 439 && id <= 442) || (id >= 486 && id <= 489);
	}

	private static bool isExcludedWolfOrBikeExpItem(int id)
	{
		if (id == 778)
		{
			return false;
		}
		return id == 444 || (id >= 449 && id <= 453) || (id >= 469 && id <= 473) || (id >= 573 && id <= 578);
	}

	private static bool isSkillBookItemId(int id)
	{
		return (id >= 40 && id <= 93)
			|| (id >= 311 && id <= 316)
			|| (id >= 375 && id <= 380)
			|| (id >= 547 && id <= 563)
			|| (id >= 839 && id <= 844)
			|| (id >= 1125 && id <= 1130);
	}

	public static bool isGoodLootTemplate(ItemTemplate tpl)
	{
		if (tpl == null)
		{
			return false;
		}
		int id = tpl.id;
		int t = tpl.type;
		int lv = tpl.level & 0xFF;
		if (id == 778)
		{
			return true;
		}
		if (t == Item.TYPE_HP || t == Item.TYPE_MP || t == Item.TYPE_EAT)
		{
			return false;
		}
		if (id >= 0 && id <= 6)
		{
			return false;
		}
		if (t >= 0 && t <= 9 && lv < 90 && !isSpecialLowLevelEquip(id))
		{
			return false;
		}
		if (isMountEquipItem(id, t))
		{
			return false;
		}
		if (isExcludedWolfOrBikeExpItem(id))
		{
			return false;
		}
		if (isSkillBookItemId(id) && lv < 100)
		{
			return false;
		}
		return true;
	}

	private static int docCoZoneMapId = -1;
	private static int docCoZoneId = -1;
	private static long docCoNoAutoPickUntilMs = 0L;

	public static bool isNoAutoPickBossZone()
	{
		int mapId = TileMap.mapID;
		if (mapId >= 169 && mapId <= 175)
		{
			return true;
		}
		int zoneId = TileMap.zoneID;
		long now = mSystem.currentTimeMillis();
		bool hasDocCo = false;
		if (GameScr.vMob != null)
		{
			for (int i = 0; i < GameScr.vMob.size(); i++)
			{
				Mob m = GameScr.vMob.elementAt(i) as Mob;
				if (m != null && m.templateId == 231)
				{
					hasDocCo = true;
					break;
				}
			}
		}
		if (hasDocCo)
		{
			docCoZoneMapId = mapId;
			docCoZoneId = zoneId;
			docCoNoAutoPickUntilMs = now + 120000L;
			return true;
		}
		if (docCoZoneMapId == mapId && docCoZoneId == zoneId && now < docCoNoAutoPickUntilMs)
		{
			return true;
		}
		return false;
	}

	public static bool shouldPickItemMap(ItemMap itemMap)
	{
		if (isNoAutoPickBossZone())
		{
			return false;
		}
		if (itemMap == null || itemMap.template == null)
		{
			return false;
		}
		if (isANoPick)
		{
			return false;
		}
		if (cfgLootAll)
		{
			return true;
		}
		if (cfgLootGood && isGoodLootTemplate(itemMap.template))
		{
			return true;
		}
		if (cfgLootById && containsOnlineLootItemId(itemMap.template.id))
		{
			return true;
		}
		return false;
	}

	public static bool checkItem(int var0)
    {
        Item[] var1 = getMyChar().arrItemBag;

        for (int var2 = 0; var2 < var1.Length; ++var2)
        {
            if (var1[var2] != null && var1[var2].template.id == var0)
            {
                return true;
            }
        }

        return false;
    }
    public static Item checkItem2(int var0)
    {
        Item[] var1 = getMyChar().arrItemBag;

        for (int var2 = 0; var2 < var1.Length; ++var2)
        {
            if (var1[var2] != null && var1[var2].template.id == var0)
            {
                return var1[var2];
            }
        }

        return null;
    }
	public static int checkBag()
    {
        Item[] var0 = getMyChar().arrItemBag;
        int var1 = 0;

        for (int var2 = 0; var2 < var0.Length; ++var2)
        {
            if (var0[var2] == null)
            {
                ++var1;
            }
        }

        return var1;
    }
    public static int solg_hanhtrang()
    {
        Item[] arr = Char.getMyChar().arrItemBag;
        int i1 = 0;
        for (int i2 = 0; i2 < arr.Length; i2++)
        {
            if (arr[i2] == null)
            {
                i1++;
            }
        }
        return i1;
    }
    public static int checkIndexBag(int var0)
    {
        Item[] var1 = getMyChar().arrItemBag;

        for (int var2 = 0; var2 < var1.Length; ++var2)
        {
            if (var1[var2] != null && var1[var2].template.id == var0)
            {
                return var2;
            }
        }

        return -1;
    }
    public static int checkStone()
    {
        Item[] var0 = getMyChar().arrItemBag;
        int var1 = 0;

        for (int var2 = 0; var2 < var0.Length; ++var2)
        {
            Item var3;
            if ((var3 = var0[var2]) != null && var3.template.type == 26 && var3.template.id <= 4)
            {
                var1 += GameScr.upClothe[var3.template.id];
            }
        }

        return var1;
    }

	public static void clearMyChar()
	{
		isAFocusDie = false;
		isAResuscitate = false;
		myChar = null;
		GameScr.LoadAutoSettings();
	}

	public void readParam(Message msg, string pos)
	{
		try
		{
			cspeed = msg.reader().readByte();
			cMaxHP = msg.reader().readInt();
			cMaxMP = msg.reader().readInt();
		}
		catch (Exception)
		{
		}
	}

	public void bagSort()
	{
		try
		{
			MyVector myVector = new MyVector();
			for (int i = 0; i < arrItemBag.Length; i++)
			{
				Item item = arrItemBag[i];
				if (item != null && item.template.isUpToUp && !item.isExpires)
				{
					myVector.addElement(item);
				}
			}
			for (int j = 0; j < myVector.size(); j++)
			{
				Item item2 = (Item)myVector.elementAt(j);
				if (item2 == null)
				{
					continue;
				}
				for (int k = j + 1; k < myVector.size(); k++)
				{
					Item item3 = (Item)myVector.elementAt(k);
					if (item3 != null && item2.template.Equals(item3.template) && item2.isLock == item3.isLock)
					{
						long total = (long)item2.quantity + (long)item3.quantity;
						if (total <= 9900000L)
						{
							item2.quantity = (int)total;
							arrItemBag[item3.indexUI] = null;
							myVector.setElementAt(null, k);
						}
						else
						{
							item2.quantity = 9900000;
							item3.quantity = (int)System.Math.Min(9900000L, total - 9900000L);
						}
					}
				}
			}
			for (int l = 0; l < arrItemBag.Length; l++)
			{
				if (arrItemBag[l] == null)
				{
					continue;
				}
				for (int m = 0; m <= l; m++)
				{
					if (arrItemBag[m] == null)
					{
						arrItemBag[m] = arrItemBag[l];
						arrItemBag[m].indexUI = m;
						arrItemBag[l] = null;
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			Out.println("Char.bagSort()");
		}
	}

	public void boxSort()
	{
		try
		{
			MyVector myVector = new MyVector();
			for (int i = 0; i < arrItemBox.Length; i++)
			{
				Item item = arrItemBox[i];
				if (item != null && item.template.isUpToUp && !item.isExpires)
				{
					myVector.addElement(item);
				}
			}
			for (int j = 0; j < myVector.size(); j++)
			{
				Item item2 = (Item)myVector.elementAt(j);
				if (item2 == null)
				{
					continue;
				}
				for (int k = j + 1; k < myVector.size(); k++)
				{
					Item item3 = (Item)myVector.elementAt(k);
					if (item3 != null && item2.template.Equals(item3.template) && item2.isLock == item3.isLock)
					{
						long total = (long)item2.quantity + (long)item3.quantity;
						if (total <= 9900000L)
						{
							item2.quantity = (int)total;
							arrItemBox[item3.indexUI] = null;
							myVector.setElementAt(null, k);
						}
						else
						{
							item2.quantity = 9900000;
							item3.quantity = (int)System.Math.Min(9900000L, total - 9900000L);
						}
					}
				}
			}
			for (int l = 0; l < arrItemBox.Length; l++)
			{
				if (arrItemBox[l] == null)
				{
					continue;
				}
				for (int m = 0; m <= l; m++)
				{
					if (arrItemBox[m] == null)
					{
						arrItemBox[m] = arrItemBox[l];
						arrItemBox[m].indexUI = m;
						arrItemBox[l] = null;
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			Out.println("Char.boxSort()");
		}
	}

	public bool useItemType(int var1)
    {
        if (this.arrItemBag == null)
        {
            return false;
        }
        else
        {
            for (int var2 = 0; var2 < this.arrItemBag.Length; ++var2)
            {
                if (this.arrItemBag[var2] != null && this.arrItemBag[var2].template.type == var1 && this.arrItemBag[var2].template.level <= myChar.clevel)
                {
                    Service.gI().useItem(var2);
                    return true;
                }
            }

            return false;
        }
    }

	public void useItem(int indexUI)
	{
		if (arrItemBag == null || indexUI < 0 || indexUI >= arrItemBag.Length)
		{
			return;
		}
		Item item = arrItemBag[indexUI];
		if (item == null || item.template == null)
		{
			return;
		}
		if (item.isTypeBody())
		{
			item.isLock = true;
			item.typeUI = 5;
			int bodySlot = item.template.type;
			if (arrItemBody == null || bodySlot < 0 || bodySlot >= arrItemBody.Length)
			{
				return;
			}
			Item item2 = arrItemBody[bodySlot];
			arrItemBag[indexUI] = null;
			if (item2 != null)
			{
				item2.typeUI = 3;
				arrItemBody[bodySlot] = null;
				item2.indexUI = indexUI;
				arrItemBag[indexUI] = item2;
			}
			item.indexUI = bodySlot;
			arrItemBody[item.indexUI] = item;
			for (int i = 0; i < 16 && i < arrItemBody.Length; i++)
			{
				Item item3 = arrItemBody[i];
				if (item3 != null && item3.template != null && item3.template.part >= 0)
				{
					if (item3.template.type == 1)
					{
						wp = item3.template.part;
					}
					else if (item3.template.type == 2)
					{
						body = item3.template.part;
					}
					else if (item3.template.type == 6)
					{
						leg = item3.template.part;
					}
				}
			}
		}
		else
		{
			if (!item.isTypeMounts())
			{
				return;
			}
			item.isLock = true;
			item.typeUI = 41;
			arrItemBag[indexUI] = null;
			for (int j = 0; j < arrItemMounts.Length; j++)
			{
				int num = item.template.type - 29;
				if (num == j)
				{
					Item item4 = arrItemMounts[num];
					if (item4 != null)
					{
						item4.typeUI = 41;
						arrItemMounts[num] = null;
						item4.indexUI = indexUI;
						arrItemBag[indexUI] = item4;
					}
					item.indexUI = item.template.type;
					arrItemMounts[num] = item;
					break;
				}
			}
		}
	}

	public Skill getSkill(SkillTemplate skillTemplate)
	{
		for (int i = 0; i < vSkill.size(); i++)
		{
			Skill skill = (Skill)vSkill.elementAt(i);
			if (skill.template.Equals(skillTemplate))
			{
				return skill;
			}
		}
		return null;
	}

	public void itemMonToBag(Message msg)
	{
		try
		{
			readParam(msg, "itemMonToBag");
			getMyChar().eff5BuffHp = msg.reader().readShort();
			getMyChar().eff5BuffMp = msg.reader().readShort();
			int num = msg.reader().readUnsignedByte();
			Item item = arrItemMounts[num];
			item.typeUI = 3;
			arrItemMounts[num] = null;
			item.indexUI = msg.reader().readUnsignedByte();
			arrItemBag[item.indexUI] = item;
			if (num == 4)
			{
				isNewMount = (isWolf = (isMoto = (isMotoBehind = false)));
			}
			GameScr.isPaintItemInfo = false;
			GameScr.gI().setLCR();
		}
		catch (Exception)
		{
		}
	}

	public void itemBodyToBag(Message msg)
	{
		try
		{
			readParam(msg, "itemBodyToBag");
			getMyChar().eff5BuffHp = msg.reader().readShort();
			getMyChar().eff5BuffMp = msg.reader().readShort();
			int bodySlot = msg.reader().readUnsignedByte();
			int bagSlot = msg.reader().readUnsignedByte();
			short newHead = msg.reader().readShort();
			getMyChar().head = newHead;
			Item item = (arrItemBody != null && bodySlot >= 0 && bodySlot < arrItemBody.Length) ? arrItemBody[bodySlot] : null;
			if (item != null)
			{
				item.typeUI = 3;
				if (item.indexUI == 1)
				{
					setDefaultWeapon();
				}
				else if (item.indexUI == 2)
				{
					setDefaultBody();
				}
				else if (item.indexUI == 6)
				{
					setDefaultLeg();
				}
				arrItemBody[item.indexUI] = null;
				item.indexUI = bagSlot;
				if (arrItemBag != null && bagSlot >= 0 && bagSlot < arrItemBag.Length)
				{
					arrItemBag[bagSlot] = item;
				}
			}
			GameScr.gI().left = (GameScr.gI().center = null);
			GameScr.gI().setLCR();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			Out.println("Char.itemBodyToBag()");
		}
	}

	public void itemBagToBox(Message msg)
	{
		try
		{
			int num = msg.reader().readUnsignedByte();
			int num2 = msg.reader().readUnsignedByte();
			Item item = arrItemBag[num];
			if (item != null)
			{
				if (item.template.type == 16)
				{
					GameScr.hpPotion -= item.quantity;
				}
				if (item.template.type == 17)
				{
					GameScr.mpPotion -= item.quantity;
				}
				arrItemBag[num] = null;
				if (arrItemBox[num2] == null)
				{
					item.indexUI = num2;
					item.typeUI = 4;
					arrItemBox[num2] = item;
				}
				else
				{
					long total = (long)arrItemBox[num2].quantity + (long)item.quantity;
					if (total <= 9900000L)
					{
						arrItemBox[num2].quantity = (int)total;
					}
					else
					{
						arrItemBox[num2].quantity = 9900000;
						item.quantity = (int)(total - 9900000L);
						arrItemBag[num] = item;
					}
				}
			}
			GameScr.gI().left = (GameScr.gI().center = null);
			GameScr.gI().updateKeyBuyItemUI();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			Out.println("Char.itemBagToBox()");
		}
	}

	public void itemBoxToBag(Message msg)
	{
		try
		{
			int num = msg.reader().readUnsignedByte();
			int num2 = msg.reader().readUnsignedByte();
			Item item = arrItemBox[num];
			if (item != null)
			{
				if (item.template.type == 16)
				{
					GameScr.hpPotion += item.quantity;
				}
				if (item.template.type == 17)
				{
					GameScr.mpPotion += item.quantity;
				}
				arrItemBox[num] = null;
				if (arrItemBag[num2] == null)
				{
					item.indexUI = num2;
					item.typeUI = 3;
					arrItemBag[num2] = item;
				}
				else
				{
					long total = (long)arrItemBag[num2].quantity + (long)item.quantity;
					if (total <= 9900000L)
					{
						arrItemBag[num2].quantity = (int)total;
					}
					else
					{
						arrItemBag[num2].quantity = 9900000;
						item.quantity = (int)(total - 9900000L);
						arrItemBox[num] = item;
					}
				}
			}
			GameScr.gI().left = (GameScr.gI().center = null);
			GameScr.gI().updateKeyBuyItemUI();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			Out.println("Char.itemBoxToBag()");
		}
	}

	public void crystalCollect(Message msg, bool isCoin)
	{
		try
		{
			for (int i = 0; i < GameScr.arrItemUpPeal.Length; i++)
			{
				GameScr.arrItemUpPeal[i] = null;
			}
			int num = msg.reader().readByte();
			Item item = new Item();
			item.typeUI = 3;
			item.indexUI = msg.reader().readByte();
			item.template = ItemTemplates.get(msg.reader().readShort());
			item.isLock = msg.reader().readBoolean();
			item.isExpires = msg.reader().readBoolean();
			item.quantity = 1;
			if (isCoin)
			{
				getMyChar().xu = msg.reader().readLong();
			}
			else
			{
				getMyChar().yen = msg.reader().readLong();
				try
				{
					getMyChar().xu = msg.reader().readLong();
				}
				catch (Exception)
				{
				}
			}
			GameScr.arrItemUpPeal[0] = item;
			GameScr.effUpok = GameScr.efs[53];
			GameScr.indexEff = 0;
			GameScr.gI().left = (GameScr.gI().center = null);
			GameScr.gI().updateCommandForUI();
			GameCanvas.endDlg();
			if (num == 1)
			{
				InfoMe.addInfo(mResources.UPGRADE_SUCCESS + " " + item.template.name);
				return;
			}
			InfoMe.addInfo(mResources.UPGRADE + " " + ItemTemplates.get((short)(item.template.id + 1)).name + " " + mResources.UPGRADE_FAIL + " " + item.template.name, 25, mFont.tahoma_7_red);
		}
		catch (Exception ex2)
		{
			Out.println(ex2.Message + ex2.StackTrace);
			Out.println("Char.itemBagToBox()");
		}
	}

	public void kickOption(Item item, int maxKick)
	{
		int num = 0;
		if (item == null || item.options == null)
		{
			return;
		}
		for (int i = 0; i < item.options.size(); i++)
		{
			ItemOption itemOption = (ItemOption)item.options.elementAt(i);
			itemOption.active = 0;
			if (itemOption.optionTemplate.type == 2)
			{
				if (num < maxKick)
				{
					itemOption.active = 1;
					num++;
				}
			}
			else if (itemOption.optionTemplate.type == 3 && item.upgrade >= 4)
			{
				itemOption.active = 1;
			}
			else if (itemOption.optionTemplate.type == 4 && item.upgrade >= 8)
			{
				itemOption.active = 1;
			}
			else if (itemOption.optionTemplate.type == 5 && item.upgrade >= 12)
			{
				itemOption.active = 1;
			}
			else if (itemOption.optionTemplate.type == 6 && item.upgrade >= 14)
			{
				itemOption.active = 1;
			}
			else if (itemOption.optionTemplate.type == 7 && item.upgrade >= 16)
			{
				itemOption.active = 1;
			}
		}
	}

	public void updateKickOption()
	{
		int num = 2;
		int num2 = 2;
		int num3 = 2;
		if (arrItemBody[0] == null)
		{
			num--;
		}
		if (arrItemBody[6] == null)
		{
			num--;
		}
		if (arrItemBody[5] == null)
		{
			num--;
		}
		kickOption(arrItemBody[0], num);
		kickOption(arrItemBody[6], num);
		kickOption(arrItemBody[5], num);
		if (arrItemBody[2] == null)
		{
			num2--;
		}
		if (arrItemBody[8] == null)
		{
			num2--;
		}
		if (arrItemBody[7] == null)
		{
			num2--;
		}
		kickOption(arrItemBody[2], num2);
		kickOption(arrItemBody[8], num2);
		kickOption(arrItemBody[7], num2);
		if (arrItemBody[4] == null)
		{
			num3--;
		}
		if (arrItemBody[3] == null)
		{
			num3--;
		}
		if (arrItemBody[9] == null)
		{
			num3--;
		}
		if (arrItemBody[1] != null)
		{
			if (arrItemBody[1].sys == getSys())
			{
				if (arrItemBody[1].options != null)
				{
					for (int i = 0; i < arrItemBody[1].options.size(); i++)
					{
						ItemOption itemOption = (ItemOption)arrItemBody[1].options.elementAt(i);
						if (itemOption.optionTemplate.type == 2)
						{
							itemOption.active = 1;
						}
					}
				}
			}
			else if (arrItemBody[1].options != null)
			{
				for (int j = 0; j < arrItemBody[1].options.size(); j++)
				{
					ItemOption itemOption2 = (ItemOption)arrItemBody[1].options.elementAt(j);
					if (itemOption2.optionTemplate.type == 2)
					{
						itemOption2.active = 0;
					}
				}
			}
		}
		kickOption(arrItemBody[4], num3);
		kickOption(arrItemBody[3], num3);
		kickOption(arrItemBody[9], num3);
	}
}
