using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller
{

	public void requestItemPlayer(Message msg)
	{
		try
		{
			int num = msg.reader().readUnsignedByte();
			if (GameScr.currentCharViewInfo == null || GameScr.currentCharViewInfo.arrItemBody == null || num < 0 || num >= GameScr.currentCharViewInfo.arrItemBody.Length)
			{
				return;
			}
			Item item = GameScr.currentCharViewInfo.arrItemBody[num];
			if (item == null)
			{
				return;
			}
			item.expires = msg.reader().readLong();
			item.saleCoinLock = msg.reader().readInt();
			item.sys = msg.reader().readByte();
			item.options = new MyVector();
			try
			{
				while (true)
				{
					item.options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
				}
			}
			catch (Exception ex)
			{
				Out.println(" >>>11  loi tai requestItemPlayer" + ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			Out.println(">>>222 loi tai requestItemPlayer" + ex2.ToString());
		}
	}

	private static Char findCharByDisplayNameInMap(string rawName)
	{
		if (string.IsNullOrEmpty(rawName)) return null;
		string stripped = rawName;
		if (stripped[0] == '[')
		{
			int closeIdx = stripped.IndexOf(']');
			if (closeIdx > 0 && closeIdx + 1 < stripped.Length)
			{
				stripped = stripped.Substring(closeIdx + 1).TrimStart();
			}
		}
		Char myCh = Char.getMyChar();
		if (myCh != null && !string.IsNullOrEmpty(myCh.cName)
			&& (myCh.cName.Equals(rawName) || myCh.cName.Equals(stripped)))
		{
			return myCh;
		}
		for (int i = 0; i < GameScr.vCharInMap.size(); i++)
		{
			Char c = (Char)GameScr.vCharInMap.elementAt(i);
			if (c != null && !string.IsNullOrEmpty(c.cName)
				&& (c.cName.Equals(rawName) || c.cName.Equals(stripped)))
			{
				return c;
			}
		}
		return null;
	}

	private void readExtendedChatPayload(Message msg, string senderName, out short level, out short headPart, out Item chatItem, out VoiceChatData voice)
	{
		Char mapCh = findCharByDisplayNameInMap(senderName);
		level = (mapCh != null) ? (short)mapCh.clevel : (short)0;
		headPart = (mapCh != null) ? mapCh.head : (short)(-1);
		chatItem = null;
		voice = null;

		if (msg.reader().available() >= 4)
		{
			try
			{
				short srvLv = msg.reader().readShort();
				short srvHead = msg.reader().readShort();
				if (srvLv > 0 || level == 0) level = srvLv;
				if (srvHead >= 0 || headPart < 0) headPart = srvHead;
			}
			catch (Exception)
			{
			}
		}
		if (msg.reader().available() > 0)
		{
			try
			{
				if (msg.reader().readByte() == 1 && msg.reader().available() > 0)
				{
					chatItem = readChatItem(msg);
				}
			}
			catch (Exception)
			{
			}
		}
		if (msg.reader().available() > 0)
		{
			try
			{
				voice = readChatVoice(msg);
			}
			catch (Exception)
			{
			}
		}
	}

	private Item readChatItem(Message msg)
	{
		short templateId = msg.reader().readShort();
		ItemTemplate template = ItemTemplates.get(templateId);
		if (template == null) return null;

		Item item = new Item();
		item.template = template;
		item.typeUI = 3;
		item.quantity = msg.reader().readInt();
		item.isLock = msg.reader().readBoolean();
		item.upgrade = msg.reader().readByte();
		item.sys = msg.reader().readByte();
		item.expires = msg.reader().readLong();
		item.saleCoinLock = msg.reader().readInt();
		int optionCount = msg.reader().readUnsignedByte();
		if (optionCount > 0)
		{
			item.options = new MyVector();
			for (int i = 0; i < optionCount; i++)
			{
				item.options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
			}
		}
		return item;
	}

	private VoiceChatData readChatVoice(Message msg)
	{
		try
		{
			if (msg.reader().available() <= 0 || msg.reader().readByte() != VoiceChatData.EXTRA_TYPE)
			{
				return null;
			}
			sbyte codec = msg.reader().readByte();
			short durationMs = msg.reader().readShort();
			int audioLen = msg.reader().readUnsignedShort();
			if (audioLen <= 0 || audioLen > VoiceChatData.MAX_ENCODED_BYTES || msg.reader().available() < audioLen)
			{
				return null;
			}
			sbyte[] raw = new sbyte[audioLen];
			msg.reader().readFully(ref raw);
			return new VoiceChatData(codec, durationMs, myReader.convertSbyteToByte(raw));
		}
		catch (Exception)
		{
			return null;
		}
	}

	public void viewItemAuction(Message msg)
	{
		try
		{
			Item item = null;
			int num = msg.reader().readInt();
			for (int i = 0; i < GameScr.arrItemStands.Length; i++)
			{
				if (GameScr.arrItemStands[i].item.itemId == num)
				{
					item = GameScr.arrItemStands[i].item;
					break;
				}
			}
			if (item == null)
			{
				return;
			}
			item.typeUI = 37;
			item.expires = -1L;
			item.saleCoinLock = msg.reader().readInt();
			bool isBijuuEquip = item.template != null && item.template.type >= 35 && item.template.type <= 38;
			bool isCoinPhieu = item.template != null && item.template.id == 1460;
			if (!item.isTypeBody() && !item.isTypeMounts() && !item.isTypeNgocKham() && !isBijuuEquip && !isCoinPhieu)
			{
				return;
			}
			item.options = new MyVector();
			try
			{
				item.upgrade = msg.reader().readByte();
				item.sys = msg.reader().readByte();
				while (true)
				{
					item.options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
	}

	public bool readCharInfo(Char c, Message msg)
	{
		try
		{
			c.cClanName = msg.reader().readUTF();
			if (!c.cClanName.Equals(string.Empty))
			{
				c.ctypeClan = msg.reader().readByte();
			}
			c.isInvisible = msg.reader().readBoolean();
			c.cTypePk = msg.reader().readByte();
			c.nClass = GameScr.nClasss[msg.reader().readByte()];
			c.cgender = msg.reader().readByte();
			c.head = msg.reader().readShort();
			c.cName = msg.reader().readUTF();
			c.cHP = msg.reader().readInt();
			c.cMaxHP = msg.reader().readInt();
			c.clevel = msg.reader().readUnsignedByte();
			c.wp = msg.reader().readShort();
			c.body = msg.reader().readShort();
			c.leg = msg.reader().readShort();
			sbyte b = msg.reader().readByte();
			if (c.wp == -1)
			{
				c.setDefaultWeapon();
			}
			if (c.body == -1)
			{
				c.setDefaultBody();
			}
			if (c.leg == -1)
			{
				c.setDefaultLeg();
			}
			if (b == -1)
			{
				c.mobMe = null;
			}
			else
			{
				short pointx = (short)c.cx;
				short pointy = (short)(c.cy - 40);
				c.mobMe = new Mob(-1, false, false, false, false, false, b, 1, 0, 0, 0, pointx, pointy, 4, 0, false, false);
				c.mobMe.status = 5;
			}
			c.cx = (c.cxMoveLast = msg.reader().readShort());
			c.cy = (c.cyMoveLast = msg.reader().readShort());
			c.eff5BuffHp = msg.reader().readShort();
			c.eff5BuffMp = msg.reader().readShort();
			int num = msg.reader().readByte();
			for (int i = 0; i < num; i++)
			{
				Effect effect = new Effect(msg.reader().readByte(), msg.reader().readInt(), msg.reader().readInt(), msg.reader().readShort());
				c.vEff.addElement(effect);
				if (effect.template.type == 12 || effect.template.type == 11)
				{
					c.isInvisible = true;
				}
			}
			if (!c.isInvisible)
			{
				ServerEffect.addServerEffect(60, c, 1);
			}
			if (c.cHP == 0)
			{
				c.statusMe = 14;
				if (Char.getMyChar().charID == c.charID)
				{
					GameScr.gI().resetButton();
				}
			}
			if (c.charID == -Char.getMyChar().charID)
			{
				for (int j = 0; j < GameScr.vNpc.size(); j++)
				{
					Npc npc = (Npc)GameScr.vNpc.elementAt(j);
					if (npc.template.name.Equals(c.cName))
					{
						npc.hide();
						break;
					}
				}
			}
			c.isHuman = msg.reader().readBoolean();
			c.isNhanban = msg.reader().readBoolean();
			if (c.isNhanbanz())
			{
				ServerEffect.addServerEffect(141, c.cx, c.cy, 0);
			}
			short[] array = new short[4]
			{
				msg.reader().readShort(),
				msg.reader().readShort(),
				msg.reader().readShort(),
				msg.reader().readShort()
			};
			if (array[0] > -1)
			{
				c.head = array[0];
			}
			if (array[1] > -1)
			{
				c.wp = array[1];
			}
			if (array[2] > -1)
			{
				c.body = array[2];
			}
			if (array[3] > -1)
			{
				c.leg = array[3];
			}
			short[] array2 = new short[10];
			try
			{
				for (int k = 0; k < 10; k++)
				{
					array2[k] = msg.reader().readShort();
				}
			}
			catch (Exception)
			{
			}
			if (array2 != null)
			{
				c.setThoiTrang(array2);
			}
			short num2 = -1;
			try
			{
				num2 = msg.reader().readShort();
			}
			catch (Exception)
			{
				num2 = -1;
			}
			c.ID_SUSANO = num2;
			Party.refresh(c);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public void requestItemInfo(Message msg)
	{
		try
		{
			int num = msg.reader().readByte();
			int num2 = msg.reader().readUnsignedByte();
			Item item = null;
			switch (num)
			{
			case 3:
			{
				item = Char.getMyChar().arrItemBag[num2];
				if (item != null)
				{
					break;
				}
				if (GameScr.itemSplit != null && GameScr.itemSplit.indexUI == num2)
				{
					item = GameScr.itemSplit;
				}
				if (GameScr.itemUpGrade != null && GameScr.itemUpGrade.indexUI == num2)
				{
					item = GameScr.itemUpGrade;
				}
				if (GameScr.itemSell != null && GameScr.itemSell.indexUI == num2)
				{
					item = GameScr.itemSell;
				}
				if (item == null && GameScr.arrItemUpGrade != null)
				{
					for (int i = 0; i < GameScr.arrItemUpGrade.Length; i++)
					{
						if (GameScr.arrItemUpGrade[i] != null && GameScr.arrItemUpGrade[i].indexUI == num2)
						{
							item = GameScr.arrItemUpGrade[i];
							break;
						}
					}
				}
				if (item == null && GameScr.arrItemConvert != null)
				{
					for (int j = 0; j < GameScr.arrItemConvert.Length; j++)
					{
						if (GameScr.arrItemConvert[j] != null && GameScr.arrItemConvert[j].indexUI == num2)
						{
							item = GameScr.arrItemConvert[j];
							break;
						}
					}
				}
				if (item == null && GameScr.arrItemUpPeal != null)
				{
					for (int k = 0; k < GameScr.arrItemUpPeal.Length; k++)
					{
						if (GameScr.arrItemUpPeal[k] != null && GameScr.arrItemUpPeal[k].indexUI == num2)
						{
							item = GameScr.arrItemUpPeal[k];
							break;
						}
					}
				}
				if (item == null && GameScr.arrItemTradeMe != null)
				{
					for (int l = 0; l < GameScr.arrItemTradeMe.Length; l++)
					{
						if (GameScr.arrItemTradeMe[l] != null && GameScr.arrItemTradeMe[l].indexUI == num2)
						{
							item = GameScr.arrItemTradeMe[l];
							break;
						}
					}
				}
				if (item != null || GameScr.arrItemSplit == null)
				{
					break;
				}
				for (int m = 0; m < GameScr.arrItemSplit.Length; m++)
				{
					if (GameScr.arrItemSplit[m] != null && GameScr.arrItemSplit[m].indexUI == num2)
					{
						item = GameScr.arrItemSplit[m];
						break;
					}
				}
				break;
			}
			case 4:
				item = Char.getMyChar().arrItemBox[num2];
				break;
			case 39:
				item = Char.clan.items[GameScr.indexSelect];
				break;
			case 5:
				item = (Char.getMyChar().arrItemBody != null && num2 >= 0 && num2 < Char.getMyChar().arrItemBody.Length) ? Char.getMyChar().arrItemBody[num2] : null;
				break;
			case 20:
				item = GameScr.arrItemNonNam[num2];
				break;
			case 21:
				item = GameScr.arrItemNonNu[num2];
				break;
			case 22:
				item = GameScr.arrItemAoNam[num2];
				break;
			case 23:
				item = GameScr.arrItemAoNu[num2];
				break;
			case 24:
				item = GameScr.arrItemGangTayNam[num2];
				break;
			case 25:
				item = GameScr.arrItemGangTayNu[num2];
				break;
			case 26:
				item = GameScr.arrItemQuanNam[num2];
				break;
			case 27:
				item = GameScr.arrItemQuanNu[num2];
				break;
			case 28:
				item = GameScr.arrItemGiayNam[num2];
				break;
			case 29:
				item = GameScr.arrItemGiayNu[num2];
				break;
			case 16:
				item = GameScr.arrItemLien[num2];
				break;
			case 17:
				item = GameScr.arrItemNhan[num2];
				break;
			case 18:
				item = GameScr.arrItemNgocBoi[num2];
				break;
			case 19:
				item = GameScr.arrItemPhu[num2];
				break;
			case 2:
				item = GameScr.arrItemWeapon[num2];
				break;
			case 6:
				item = GameScr.arrItemStack[num2];
				break;
			case 7:
				item = GameScr.arrItemStackLock[num2];
				break;
			case 8:
				item = GameScr.arrItemGrocery[num2];
				break;
			case 9:
				item = GameScr.arrItemGroceryLock[num2];
				break;
			case 14:
				item = GameScr.arrItemStore[num2];
                    Clock.HuyLockTypeUI(num);
				break;
			case 35:
				item = GameScr.arrItemElites[num2];
                    Clock.HuyLockTypeUI(num);
				break;
			case 15:
				item = GameScr.arrItemBook[num2];
                    Clock.HuyLockTypeUI(num);
				break;
			case 32:
				item = GameScr.arrItemFashion[num2];
                    Clock.HuyLockTypeUI(num);
				break;
			case 34:
				item = GameScr.arrItemClanShop[num2];
				break;
			case 30:
				item = GameScr.arrItemTradeOrder[num2];
				break;
			}
			item.expires = msg.reader().readLong();
			if (item.isTypeUIMe())
			{
				item.saleCoinLock = msg.reader().readInt();
			}
			else if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop())
			{
				item.buyCoin = msg.reader().readInt();
				item.buyCoinLock = msg.reader().readInt();
				item.buyGold = msg.reader().readInt();
			}
			if (item.isTypeBody() || item.isTypeMounts() || item.isTypeNgocKham() || (item.template.type >= 35 && item.template.type <= 38) || (item.template.id >= 397 && item.template.id <= 402) || item.template.id == 1456 || item.template.id == 1460 || item.template.id == 1117) // GKK-PATCH
			{
				item.sys = msg.reader().readByte();
				item.options = new MyVector();
				try
				{
					while (true)
					{
						item.options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
					}
				}
				catch (Exception)
				{
				}
			}
			else if (item.template.id == 233)
			{
				item.img = createImage(NinjaUtil.readByteArray(msg));
			}
			else if (item.template.id == 234)
			{
				item.img = createImage(NinjaUtil.readByteArray(msg));
			}
			else if (item.template.id == 235)
			{
				item.img = createImage(NinjaUtil.readByteArray(msg));
			}
			item.s = true;
			if (num == 5)
			{
				Char.getMyChar().updateKickOption();
			}
		}
		catch (Exception)
		{
			Out.println("loi tai day ham requet item info ---------------------------------------------------------");
		}
	}

	public void addMob(Message msg)
	{
		try
		{
			int num = msg.reader().readByte();
			for (sbyte b = 0; b < num; b++)
			{
				short mobId = msg.reader().readUnsignedByte();
				bool isDisable = msg.reader().readBoolean();
				bool isDontMove = msg.reader().readBoolean();
				bool isFire = msg.reader().readBoolean();
				bool isIce = msg.reader().readBoolean();
				bool isWind = msg.reader().readBoolean();
				int templateId = msg.reader().readShort();
				int sys = msg.reader().readByte();
				long hp = msg.reader().readLong();
				int level = msg.reader().readUnsignedByte();
				long maxhp = msg.reader().readLong();
				short pointx = msg.reader().readShort();
				short pointy = msg.reader().readShort();
				sbyte status = msg.reader().readByte();
				sbyte levelBoss = msg.reader().readByte();
				bool isBos = msg.reader().readBoolean();
				Mob mob = new Mob(mobId, isDisable, isDontMove, isFire, isIce, isWind, templateId, sys, hp, level, maxhp, pointx, pointy, status, levelBoss, isBos, templateId != 81);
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
				for (int existingIdx = GameScr.vMob.size() - 1; existingIdx >= 0; existingIdx--)
				{
					Mob existingMob = GameScr.vMob.elementAt(existingIdx) as Mob;
					if (existingMob != null && existingMob.mobId == mobId)
					{
						if (Char.getMyChar() != null && Char.getMyChar().mobFocus == existingMob)
						{
							Char.getMyChar().mobFocus = null;
						}
						GameScr.vMob.removeElementAt(existingIdx);
					}
				}
				GameScr.vMob.addElement(mob);
			}
		}
		catch (Exception)
		{
			mSystem.println("err addMob");
		}
	}

	public void addEffAuto(Message msg)
	{
		try
		{
			short id = msg.reader().readUnsignedByte();
			int x = msg.reader().readShort();
			int y = msg.reader().readShort();
			sbyte loopCount = msg.reader().readByte();
			short time = msg.reader().readShort();
			EffectAuto.addEffectAuto(id, x, y, loopCount, time, 1);
		}
		catch (Exception)
		{
			mSystem.println("err add effAuto");
		}
	}

	public void getDataEffAuto(Message msg)
	{
		try
		{
			short id = msg.reader().readUnsignedByte();
			short num = msg.reader().readShort();
			sbyte[] data = null;
			if (num > 0)
			{
				data = new sbyte[num];
				msg.reader().read(ref data);
			}
			EffectAuto.reciveData(id, data);
		}
		catch (Exception)
		{
			mSystem.println("err add effAuto");
		}
	}

	public void getImgEffAuto(Message msg)
	{
		try
		{
			short id = msg.reader().readUnsignedByte();
			sbyte[] data = NinjaUtil.readByteArray_Int(msg);
			EffectAuto.reciveImage(id, data);
		}
		catch (Exception)
		{
			mSystem.println("err getImgEffAuto");
		}
	}

	public void khamngoc(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			sbyte b2 = 1;
			Char.getMyChar().luong = msg.reader().readLong();
			Char.getMyChar().xu = msg.reader().readLong();
			Char.getMyChar().yen = msg.reader().readLong();
			if (b == 0)
			{
				if (GameScr.itemSplit != null)
				{
					GameScr.itemSplit = null;
				}
				if (GameScr.arrItemSplit != null)
				{
					for (int i = 0; i < GameScr.arrItemSplit.Length; i++)
					{
						GameScr.arrItemSplit[i] = null;
					}
				}
			}
			else if (b == 1)
			{
				if (GameScr.itemSplit != null)
				{
					GameScr.itemSplit.isLock = true;
					GameScr.itemSplit.upgrade = msg.reader().readByte();
					if (b2 == 1)
					{
						GameScr.effUpok = GameScr.efs[53];
						GameScr.indexEff = 0;
					}
				}
				if (GameScr.arrItemSplit != null)
				{
					for (int j = 0; j < GameScr.arrItemSplit.Length; j++)
					{
						GameScr.arrItemSplit[j] = null;
					}
				}
			}
			else if ((b == 2 || b == 3) && GameScr.arrItemSplit != null)
			{
				for (int k = 0; k < GameScr.arrItemSplit.Length; k++)
				{
					GameScr.arrItemSplit[k] = null;
				}
			}
			GameScr.gI().left = (GameScr.gI().center = null);
			GameScr.gI().updateKeyBuyItemUI();
			GameCanvas.endDlg();
		}
		catch (Exception)
		{
		}
	}

	public void addEffect(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			MainObject mainObject;
			if (b == 1)
			{
				int iD = msg.reader().readUnsignedByte();
				mainObject = Mob.get_Mob(iD);
			}
			else
			{
				int num = msg.reader().readInt();
				mainObject = ((num != Char.getMyChar().charID) ? GameScr.findCharInMap(num) : Char.getMyChar());
			}
			if (mainObject != null)
			{
				short id = msg.reader().readShort();
				int num2 = msg.reader().readInt();
				sbyte b2 = msg.reader().readByte();
				sbyte b3 = msg.reader().readByte();
				bool isHead = ((b3 != 0) ? true : false);
				mainObject.addDataeff(id, num2, b2 * 1000, isHead);
			}
		}
		catch (Exception)
		{
		}
	}

	public void getImgEffect(Message msg)
	{
		try
		{
			short num = (short)msg.reader().readUnsignedByte(); // GKK-PATCH
			sbyte[] array = NinjaUtil.readByteArray_Int(msg);
			GameData.setImgIcon(num, array);
			ImageIcon imageIcon = (ImageIcon)GameData.listImgIcon.get(string.Empty + num);
			if (imageIcon == null)
			{
				imageIcon = new ImageIcon();
				GameData.listImgIcon.put(num + string.Empty, imageIcon);
			}
			imageIcon.isLoad = false;
			imageIcon.img = createImage(array);
			if (GameMidlet.CLIENT_TYPE != 1)
			{
				RMS.saveRMSImage("ImgEffect " + num, array);
			}
		}
		catch (Exception)
		{
		}
	}

	public void getDataEffect(Message msg)
	{
		try
		{
			short num = (short)msg.reader().readUnsignedByte(); // GKK-PATCH
			short num2 = msg.reader().readShort();
			sbyte[] data = null;
			if (num2 > 0)
			{
				data = new sbyte[num2];
				msg.reader().read(ref data);
			}
			EffectData effectData = (EffectData)GameData.listbyteData.get(string.Empty + num);
			if (effectData != null)
			{
				effectData.setdata(data);
			}
		}
		catch (Exception)
		{
		}
	}

	public void LoadBijuu(Message msg)
	{
		try
		{
			sbyte b = msg.reader().readByte();
			if (b == 0)
			{
				Char myChar = Char.getMyChar();
				if (myChar == null)
				{
					return;
				}
				myChar.arrItemBijuu = new Item[5];
				for (int i = 0; i < myChar.arrItemBijuu.Length; i++)
				{
					short num = msg.reader().readShort();
					if (num != -1)
					{
						myChar.arrItemBijuu[i] = new Item();
						myChar.arrItemBijuu[i].typeUI = 41;
						myChar.arrItemBijuu[i].indexUI = i;
						myChar.arrItemBijuu[i].template = ItemTemplates.get(num);
						myChar.arrItemBijuu[i].upgrade = msg.reader().readByte();
						myChar.arrItemBijuu[i].expires = msg.reader().readLong();
						myChar.arrItemBijuu[i].sys = msg.reader().readByte();
						myChar.arrItemBijuu[i].isLock = true;
						int num2 = msg.reader().readByte();
						myChar.arrItemBijuu[i].options = new MyVector();
						for (int j = 0; j < num2; j++)
						{
							myChar.arrItemBijuu[i].options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
						}
					}
				}
				myChar.bijuuPoint = msg.reader().readShort();
				myChar.bijuupotential[0] = msg.reader().readShort();
				myChar.bijuupotential[1] = msg.reader().readShort();
				myChar.bijuupotential[2] = msg.reader().readShort();
				myChar.bijuupotential[3] = msg.reader().readShort();
				myChar.bijuuSkillPoint = msg.reader().readShort();
				myChar.vSkillBijuu.removeAllElements();
				sbyte b2 = msg.reader().readByte();
				for (byte b3 = 0; b3 < b2; b3++)
				{
					short skillId = msg.reader().readShort();
					Skill o = Skills.get(skillId);
					myChar.vSkillBijuu.addElement(o);
				}
			}
			else if (b == 1)
			{
				sbyte b4 = msg.reader().readByte();
				if (b4 != 0 && b4 != 1)
				{
				}
			}
			else if (b == 2)
			{
				sbyte b5 = msg.reader().readByte();
				if (b5 != 0 && b5 != 1)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void readDataMobOld(Message msg, int mobTemplateId)
	{
		try
		{
			Mob.arrMobTemplate[mobTemplateId].imginfo = new ImageInfo[msg.reader().readByte()];
			for (int i = 0; i < Mob.arrMobTemplate[mobTemplateId].imginfo.Length; i++)
			{
				Mob.arrMobTemplate[mobTemplateId].imginfo[i] = new ImageInfo();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].ID = msg.reader().readByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].x0 = msg.reader().readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].y0 = msg.reader().readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].w = msg.reader().readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].h = msg.reader().readUnsignedByte();
			}
			Mob.arrMobTemplate[mobTemplateId].frameBoss = new Frame[msg.reader().readShort()];
			for (int j = 0; j < Mob.arrMobTemplate[mobTemplateId].frameBoss.Length; j++)
			{
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j] = new Frame();
				sbyte b = msg.reader().readByte();
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dx = new short[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dy = new short[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].idImg = new sbyte[b];
				for (int k = 0; k < b; k++)
				{
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dx[k] = msg.reader().readShort();
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dy[k] = msg.reader().readShort();
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].idImg[k] = msg.reader().readByte();
				}
			}
			short num = msg.reader().readShort();
			for (int l = 0; l < num; l++)
			{
				msg.reader().readShort();
			}
		}
		catch (Exception)
		{
		}
	}

	private void readDataMobNew(Message msg, int mobTemplateId)
	{
		try
		{
			bool flag = true;
			Mob.arrMobTemplate[mobTemplateId].imginfo = new ImageInfo[msg.reader().readByte()];
			for (int i = 0; i < Mob.arrMobTemplate[mobTemplateId].imginfo.Length; i++)
			{
				Mob.arrMobTemplate[mobTemplateId].imginfo[i] = new ImageInfo();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].ID = msg.reader().readByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].x0 = msg.reader().readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].y0 = msg.reader().readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].w = msg.reader().readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].h = msg.reader().readUnsignedByte();
			}
			Mob.arrMobTemplate[mobTemplateId].frameBoss = new Frame[msg.reader().readShort()];
			for (int j = 0; j < Mob.arrMobTemplate[mobTemplateId].frameBoss.Length; j++)
			{
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j] = new Frame();
				sbyte b = msg.reader().readByte();
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dx = new short[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dy = new short[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].idImg = new sbyte[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].flip = new sbyte[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].onTop = new sbyte[b];
				for (int k = 0; k < b; k++)
				{
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dx[k] = msg.reader().readShort();
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dy[k] = msg.reader().readShort();
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].idImg[k] = msg.reader().readByte();
					if (flag)
					{
						Mob.arrMobTemplate[mobTemplateId].frameBoss[j].flip[k] = msg.reader().readByte();
						Mob.arrMobTemplate[mobTemplateId].frameBoss[j].onTop[k] = msg.reader().readByte();
					}
				}
			}
			short num = 0;
			num = ((!flag) ? msg.reader().readShort() : msg.reader().readUnsignedByte());
			Mob.arrMobTemplate[mobTemplateId].sequence = new sbyte[num];
			for (int l = 0; l < num; l++)
			{
				Mob.arrMobTemplate[mobTemplateId].sequence[l] = (sbyte)msg.reader().readShort();
			}
			if (flag)
			{
				msg.reader().readByte();
				for (int m = 0; m < 4; m++)
				{
					if (m != 2)
					{
						num = msg.reader().readByte();
						Mob.arrMobTemplate[mobTemplateId].frameChar[m] = new sbyte[num];
						for (int n = 0; n < num; n++)
						{
							Mob.arrMobTemplate[mobTemplateId].frameChar[m][n] = msg.reader().readByte();
						}
					}
				}
			}
			try
			{
				Mob.arrMobTemplate[mobTemplateId].indexSplash[0] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[0].Length - 7);
				Mob.arrMobTemplate[mobTemplateId].indexSplash[1] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[1].Length - 7);
				Mob.arrMobTemplate[mobTemplateId].indexSplash[2] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[3].Length - 7);
				Mob.arrMobTemplate[mobTemplateId].indexSplash[3] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[3].Length - 7);
			}
			catch (Exception)
			{
			}
			for (int num2 = 0; num2 < 3; num2++)
			{
				Mob.arrMobTemplate[mobTemplateId].indexSplash[num2] = msg.reader().readByte();
			}
			Mob.arrMobTemplate[mobTemplateId].indexSplash[3] = Mob.arrMobTemplate[mobTemplateId].indexSplash[2];
		}
		catch (Exception)
		{
		}
	}

	public void readDataMobNew(sbyte[] data, int mobTemplateId)
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(data);
			bool flag = true;
			Mob.arrMobTemplate[mobTemplateId].imginfo = new ImageInfo[dataInputStream.readByte()];
			for (int i = 0; i < Mob.arrMobTemplate[mobTemplateId].imginfo.Length; i++)
			{
				Mob.arrMobTemplate[mobTemplateId].imginfo[i] = new ImageInfo();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].ID = dataInputStream.readByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].x0 = dataInputStream.readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].y0 = dataInputStream.readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].w = dataInputStream.readUnsignedByte();
				Mob.arrMobTemplate[mobTemplateId].imginfo[i].h = dataInputStream.readUnsignedByte();
			}
			Mob.arrMobTemplate[mobTemplateId].frameBoss = new Frame[dataInputStream.readShort()];
			for (int j = 0; j < Mob.arrMobTemplate[mobTemplateId].frameBoss.Length; j++)
			{
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j] = new Frame();
				sbyte b = dataInputStream.readByte();
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dx = new short[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dy = new short[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].idImg = new sbyte[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].flip = new sbyte[b];
				Mob.arrMobTemplate[mobTemplateId].frameBoss[j].onTop = new sbyte[b];
				for (int k = 0; k < b; k++)
				{
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dx[k] = dataInputStream.readShort();
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].dy[k] = dataInputStream.readShort();
					Mob.arrMobTemplate[mobTemplateId].frameBoss[j].idImg[k] = dataInputStream.readByte();
					if (flag)
					{
						Mob.arrMobTemplate[mobTemplateId].frameBoss[j].flip[k] = dataInputStream.readByte();
						Mob.arrMobTemplate[mobTemplateId].frameBoss[j].onTop[k] = dataInputStream.readByte();
					}
				}
			}
			short num = 0;
			num = ((!flag) ? dataInputStream.readShort() : ((short)dataInputStream.readUnsignedByte()));
			Mob.arrMobTemplate[mobTemplateId].sequence = new sbyte[num];
			for (int l = 0; l < num; l++)
			{
				Mob.arrMobTemplate[mobTemplateId].sequence[l] = (sbyte)dataInputStream.readShort();
			}
			if (flag)
			{
				dataInputStream.readByte();
				for (int m = 0; m < 4; m++)
				{
					if (m != 2)
					{
						num = dataInputStream.readByte();
						Mob.arrMobTemplate[mobTemplateId].frameChar[m] = new sbyte[num];
						for (int n = 0; n < num; n++)
						{
							Mob.arrMobTemplate[mobTemplateId].frameChar[m][n] = dataInputStream.readByte();
						}
					}
				}
			}
			try
			{
				Mob.arrMobTemplate[mobTemplateId].indexSplash[0] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[0].Length - 7);
				Mob.arrMobTemplate[mobTemplateId].indexSplash[1] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[1].Length - 7);
				Mob.arrMobTemplate[mobTemplateId].indexSplash[2] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[3].Length - 7);
				Mob.arrMobTemplate[mobTemplateId].indexSplash[3] = (sbyte)(Mob.arrMobTemplate[mobTemplateId].frameChar[3].Length - 7);
			}
			catch (Exception)
			{
			}
			for (int num2 = 0; num2 < 3; num2++)
			{
				Mob.arrMobTemplate[mobTemplateId].indexSplash[num2] = dataInputStream.readByte();
			}
			Mob.arrMobTemplate[mobTemplateId].indexSplash[3] = Mob.arrMobTemplate[mobTemplateId].indexSplash[2];
			Mob.arrMobTemplate[mobTemplateId].imginfo = new ImageInfo[dataInputStream.readByte()];
		}
		catch (Exception)
		{
		}
	}
}
