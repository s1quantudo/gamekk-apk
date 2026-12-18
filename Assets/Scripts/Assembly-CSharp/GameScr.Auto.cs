using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private static short[] CreateEmptyItemDellArray(int size)
	{
		short[] arr = new short[size];
		for (int i = 0; i < arr.Length; i++)
		{
			arr[i] = -1;
		}
		return arr;
	}

	public static bool IsRootTab()
	{
		return global::GameContext.Current.IsRootTab;
	}

	public static bool IsTabVisible()
	{
		return global::X6Manager.currentTab == global::GameContext.Current.TabId;
	}

	public static bool IsAutoActiveState()
	{
		if (auto > 0 || isTudanh)
		{
			return true;
		}
		if (Functions.Auto.Handle.T != null)
		{
			return true;
		}
		return false;
	}

	public static bool ShouldAllowAutoReconnect()
	{
		return autoReconnect && IsAutoActiveState();
	}

	private static void ValidateAutoConfigValues()
	{
		isPaintGridMenu = true;
		isAutoPotential = false;
		isAutoSkill = false;
		Char.isAMP = Char.isAHP;
		if (gameSpeedValue < 1) gameSpeedValue = 1;
		if (gameSpeedValue > 20) gameSpeedValue = 20;
		if (autoPkMode < 0 || autoPkMode > 2) autoPkMode = 0;
		if (spNextMap <= 0) spNextMap = 200;
		if (Char.aHpValue < 10 || Char.aHpValue > 90) Char.aHpValue = 20;
		if (Char.aMpValue < 10 || Char.aMpValue > 90) Char.aMpValue = 20;
		if (Char.aFoodValue <= 0) Char.aFoodValue = 70;
		if (Char.isANoPick)
		{
			Char.cfgLootGood = false;
			Char.cfgLootAll = false;
			Char.cfgLootById = false;
		}
		if (Char.cfgLootItemIds == null)
		{
			Char.cfgLootItemIds = string.Empty;
		}
		bool anyOnlineLoot = !Char.isANoPick && (Char.cfgLootGood || Char.cfgLootAll || Char.cfgLootById);
		Char.isAPickYen = anyOnlineLoot;
		Char.isAPickNL = anyOnlineLoot;
		if (autoAcceptPartyClass < -1 || autoAcceptPartyClass > 6)
		{
			autoAcceptPartyClass = -1;
		}
		if (autoAcceptPartyMinLevel <= 0) autoAcceptPartyMinLevel = 1;
		if (autoAcceptPartyMaxLevel <= 0) autoAcceptPartyMaxLevel = 200;
		if (autoAcceptPartyMinLevel > autoAcceptPartyMaxLevel)
		{
			int tmp = autoAcceptPartyMinLevel;
			autoAcceptPartyMinLevel = autoAcceptPartyMaxLevel;
			autoAcceptPartyMaxLevel = tmp;
		}
		if (cfgArrItemDell == null || cfgArrItemDell.Length == 0)
		{
			cfgArrItemDell = CreateEmptyItemDellArray(120);
		}
	}

	private static void ApplyAutoSettingsRuntime()
	{
		ValidateAutoConfigValues();
		UnityEngine.Time.timeScale = isGameSpeed ? ((gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f)) : 1f;
		GameMidlet.isPlaySound = Sound.isSound;
		Sound.bMuzikDisable = !Sound.isSound;
		if (IsRootTab())
		{
			Functions.Auto.Handle.SpNextMap = spNextMap;
			Functions.Auto.Handle.isAutoSellItem = cfgAutoSellItem;
			Functions.Auto.Handle.arrItemDell = cfgArrItemDell;
			Functions.Auto.Auto.Actions.isDieMP = cfgDieMP;
			Functions.Auto.Auto.Actions.reMap = cfgReMap;
			Functions.Auto.Auto.Actions.ChuyenMapHetBoss = cfgChuyenMapHetBoss;
			Functions.Auto.Auto.Actions.isDanhQuai = cfgDanhQuai;
			Functions.Auto.Auto.Actions.isTinhAnh = cfgTinhAnh;
			Functions.Auto.Auto.Actions.isThuLinh = cfgThuLinh;
			Functions.Auto.Auto.Actions.PriorityBoss = cfgPriorityBoss;
			Functions.Auto.Auto.Actions.DongBang = cfgDongBang;
			Functions.Auto.Auto.Actions.PriorityPlayer = cfgPriorityPlayer;
			Functions.Auto.Auto.Actions.HideSkill = cfgHideSkill;
			Functions.Auto.Auto.Actions.SanBoss = false;
		}
		SyncOnlineLootFilterToServer();
	}

	public static void SyncOnlineLootFilterToServer()
	{
		try
		{
			if (Session_ME.gI() != null && Session_ME.gI().isConnected() && Char.getMyChar() != null)
			{
				Service.gI().syncOnlineLootFilter(Char.isANoPick, Char.cfgLootGood, Char.cfgLootAll, Char.cfgLootById, Char.cfgLootItemIds);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void ResetDefaultAutoSettings()
	{
		int savedSound = RMS.loadRMSInt("isSound");
		Sound.isSound = (savedSound != 2);
		isNightMode = false;
		if (GameCanvas.instance != null)
		{
			GameCanvas.lowGraphic = (RMS.loadRMSInt("lowGraphic") == 1);
		}
		isGameSpeed = true;
		gameSpeedValue = 8;
		int savedSoftKey = RMS.loadRMSInt("isSoftKey");
		if (savedSoftKey == 1 || savedSoftKey == 2)
		{
			isTouchKey = (savedSoftKey == 1);
		}
		isVoicePrivate = false;
		isVoicePublic = false;
		isVoiceWorld = false;
		isVoiceClan = false;
		isVoiceGroup = false;
		isAutoPK = false;
		autoPkMode = 0;
		nhanvat = true;
		spNextMap = 200;
		isHidePlayer = false;
		isPaintChatSummary = true;
		isHideNotifyBar = (RMS.loadRMSInt("hideNotifyBar") == 1);
		isPaintGridMenu = true;
		isHideWeaponFashion = false;
		isHideMask = false;
		isHideFashion = false;
		isHideMount = false;

		Char.isAHP = false;
		Char.isAMP = false;
		Char.aHpValue = 20;
		Char.aMpValue = 20;
		Char.isAFood = false;
		Char.aFoodValue = 70;
		autoReconnect = false;
		Char.isABuff = false;
		isAutoManaShield = false;
		isAutoBurnAndHide = false;
		isAutoClone = false;
		isAutoUseItem = false;
		ItemAutoUse.removeAllElements();
		cfgDieMP = true;
		cfgReMap = true;
		HoiSinhLuong = false;
		cfgChuyenMapHetBoss = true;

		Char.isAPickYen = true;
		Char.isAPickNL = true;
		Char.isANoPick = false;
		Char.cfgLootGood = true;
		Char.cfgLootAll = false;
		Char.cfgLootById = false;
		Char.cfgLootItemIds = string.Empty;
		HutVatPham = false;
		cfgAutoSellItem = false;
		cfgArrItemDell = CreateEmptyItemDellArray(120);

		cfgDanhQuai = true;
		cfgTinhAnh = true;
		cfgThuLinh = true;
		cfgPriorityBoss = false;
		cfgDongBang = false;
		cfgPriorityPlayer = false;
		cfgHideSkill = false;

		isAutoAcceptPartyRequest = false;
		autoAcceptPartyClass = -1;
		autoAcceptPartyMinLevel = 1;
		autoAcceptPartyMaxLevel = 200;
		autoAcceptPartySameClan = false;
	}

	public static sbyte[] ExportAutoSettingsBytes()
	{
		ValidateAutoConfigValues();
		DataOutputStream dos = new DataOutputStream();
		try
		{
			dos.writeByte(5);
			// Tab 1
			dos.writeBoolean(Sound.isSound);
			dos.writeBoolean(isNightMode);
			dos.writeBoolean(GameCanvas.lowGraphic);
			dos.writeBoolean(isGameSpeed);
			dos.writeInt(gameSpeedValue);
			dos.writeBoolean(isTouchKey);
			dos.writeBoolean(isVoicePrivate);
			dos.writeBoolean(isVoicePublic);
			dos.writeBoolean(isVoiceWorld);
			dos.writeBoolean(isAutoPK);
			dos.writeByte((sbyte)autoPkMode);
			dos.writeBoolean(nhanvat);
			dos.writeInt(spNextMap);
			dos.writeBoolean(isHidePlayer);
			dos.writeBoolean(isPaintChatSummary);
			dos.writeBoolean(isHideWeaponFashion);
			dos.writeBoolean(isHideMask);
			dos.writeBoolean(isHideFashion);
			dos.writeBoolean(isHideMount);

			// Tab 2
			dos.writeBoolean(Char.isAHP);
			dos.writeInt(Char.aHpValue);
			dos.writeInt(Char.aMpValue);
			dos.writeBoolean(Char.isAFood);
			dos.writeInt(Char.aFoodValue);
			dos.writeBoolean(autoReconnect);
			dos.writeBoolean(Char.isABuff);
			dos.writeBoolean(isAutoManaShield);
			dos.writeBoolean(isAutoBurnAndHide);
			dos.writeBoolean(isAutoClone);
			dos.writeBoolean(isAutoUseItem);
			int autoUseCount = ItemAutoUse.size();
			dos.writeInt(autoUseCount);
			for (int i = 0; i < autoUseCount; i++)
			{
				int idVal = (int)ItemAutoUse.elementAt(i);
				dos.writeShort((short)idVal);
			}
			dos.writeBoolean(cfgDieMP);
			dos.writeBoolean(cfgReMap);
			dos.writeBoolean(HoiSinhLuong);
			dos.writeBoolean(cfgChuyenMapHetBoss);

			// Tab 3
			dos.writeBoolean(Char.isAPickYen);
			dos.writeBoolean(Char.isAPickNL);
			dos.writeBoolean(Char.isANoPick);
			dos.writeBoolean(HutVatPham);
			dos.writeBoolean(cfgAutoSellItem);
			int delCount = 0;
			for (int i = 0; i < cfgArrItemDell.Length; i++)
			{
				if (cfgArrItemDell[i] > 0) delCount++;
			}
			dos.writeInt(delCount);
			for (int i = 0; i < cfgArrItemDell.Length; i++)
			{
				if (cfgArrItemDell[i] > 0)
				{
					dos.writeShort(cfgArrItemDell[i]);
				}
			}

			// Tab 4
			dos.writeBoolean(cfgDanhQuai);
			dos.writeBoolean(cfgTinhAnh);
			dos.writeBoolean(cfgThuLinh);
			dos.writeBoolean(cfgPriorityBoss);
			dos.writeBoolean(cfgDongBang);
			dos.writeBoolean(cfgPriorityPlayer);
			dos.writeBoolean(cfgHideSkill);

			// Party auto-accept
			dos.writeBoolean(isAutoAcceptPartyRequest);
			dos.writeInt(autoAcceptPartyClass);
			dos.writeInt(autoAcceptPartyMinLevel);
			dos.writeInt(autoAcceptPartyMaxLevel);
			dos.writeBoolean(autoAcceptPartySameClan);

			// v3: Tắt thanh thông báo (InfoMe)
			dos.writeBoolean(isHideNotifyBar);

			// v4: Bộ lọc nhặt đồ Online đồng bộ Treo Off
			dos.writeBoolean(Char.cfgLootGood);
			dos.writeBoolean(Char.cfgLootAll);
			dos.writeBoolean(Char.cfgLootById);
			dos.writeUTF(Char.cfgLootItemIds ?? string.Empty);

			return dos.toByteArray();
		}
		catch (Exception ex)
		{
			Out.LogError("ExportAutoSettingsBytes err: " + ex.Message);
			return null;
		}
		finally
		{
			try { dos.close(); } catch (Exception) { }
		}
	}

	public static void ImportAutoSettingsBytes(sbyte[] data)
	{
		if (data == null || data.Length == 0)
		{
			ResetDefaultAutoSettings();
			ApplyAutoSettingsRuntime();
			return;
		}
		DataInputStream disStream = new DataInputStream(data);
		try
		{
			myReader dis = disStream.r;
			sbyte ver = dis.readByte();
			if (ver != 2 && ver != 3 && ver != 4 && ver != 5)
			{
				ResetDefaultAutoSettings();
				ApplyAutoSettingsRuntime();
				return;
			}
			bool needMigrateNhanVat = (ver < 5);
			// Tab 1
			Sound.isSound = dis.readBoolean();
			isNightMode = dis.readBoolean();
			GameCanvas.lowGraphic = dis.readBoolean();
			isGameSpeed = dis.readBoolean();
			gameSpeedValue = dis.readInt();
			isTouchKey = dis.readBoolean();
			isVoicePrivate = dis.readBoolean();
			isVoicePublic = dis.readBoolean();
			isVoiceWorld = dis.readBoolean();
			isAutoPK = dis.readBoolean();
			autoPkMode = dis.readByte();
			nhanvat = dis.readBoolean();
			spNextMap = dis.readInt();
			isHidePlayer = dis.readBoolean();
			isPaintChatSummary = dis.readBoolean();
			isHideWeaponFashion = dis.readBoolean();
			isHideMask = dis.readBoolean();
			isHideFashion = dis.readBoolean();
			isHideMount = dis.readBoolean();

			// Tab 2
			Char.isAHP = dis.readBoolean();
			Char.isAMP = Char.isAHP;
			Char.aHpValue = dis.readInt();
			Char.aMpValue = dis.readInt();
			Char.isAFood = dis.readBoolean();
			Char.aFoodValue = dis.readInt();
			autoReconnect = dis.readBoolean();
			Char.isABuff = dis.readBoolean();
			isAutoManaShield = dis.readBoolean();
			isAutoBurnAndHide = dis.readBoolean();
			isAutoClone = dis.readBoolean();
			isAutoUseItem = dis.readBoolean();
			int autoUseCount = dis.readInt();
			ItemAutoUse.removeAllElements();
			for (int i = 0; i < autoUseCount && i < 200; i++)
			{
				int idVal = dis.readShort();
				if (idVal > 0 && !ItemAutoUse.contains(idVal))
				{
					ItemAutoUse.addElement(idVal);
				}
			}
			cfgDieMP = dis.readBoolean();
			cfgReMap = dis.readBoolean();
			HoiSinhLuong = dis.readBoolean();
			cfgChuyenMapHetBoss = dis.readBoolean();

			// Tab 3
			Char.isAPickYen = dis.readBoolean();
			Char.isAPickNL = dis.readBoolean();
			Char.isANoPick = dis.readBoolean();
			HutVatPham = dis.readBoolean();
			cfgAutoSellItem = dis.readBoolean();
			int delCount = dis.readInt();
			int cap = (delCount >= 120) ? (10 * (delCount / 10 + 1)) : 120;
			cfgArrItemDell = CreateEmptyItemDellArray(cap);
			for (int i = 0; i < delCount && i < cfgArrItemDell.Length; i++)
			{
				cfgArrItemDell[i] = dis.readShort();
			}

			// Tab 4
			cfgDanhQuai = dis.readBoolean();
			cfgTinhAnh = dis.readBoolean();
			cfgThuLinh = dis.readBoolean();
			cfgPriorityBoss = dis.readBoolean();
			cfgDongBang = dis.readBoolean();
			cfgPriorityPlayer = dis.readBoolean();
			cfgHideSkill = dis.readBoolean();

			// Party auto-accept
			isAutoAcceptPartyRequest = dis.readBoolean();
			autoAcceptPartyClass = dis.readInt();
			autoAcceptPartyMinLevel = dis.readInt();
			autoAcceptPartyMaxLevel = dis.readInt();
			autoAcceptPartySameClan = dis.readBoolean();

			if (ver >= 3)
			{
				isHideNotifyBar = dis.readBoolean();
			}
			else
			{
				isHideNotifyBar = (RMS.loadRMSInt("hideNotifyBar") == 1);
			}
			if (ver >= 4)
			{
				Char.cfgLootGood = dis.readBoolean();
				Char.cfgLootAll = dis.readBoolean();
				Char.cfgLootById = dis.readBoolean();
				Char.cfgLootItemIds = dis.readUTF() ?? string.Empty;
			}
			else
			{
				Char.cfgLootGood = !Char.isANoPick;
				Char.cfgLootAll = false;
				Char.cfgLootById = false;
				Char.cfgLootItemIds = string.Empty;
			}
			if (needMigrateNhanVat)
			{
				nhanvat = true;
			}
		}
		catch (Exception ex)
		{
			Out.LogError("ImportAutoSettingsBytes err: " + ex.Message);
		}
		finally
		{
			try { disStream.close(); } catch (Exception) { }
		}
		ApplyAutoSettingsRuntime();
	}

	public static void LoadAutoSettings()
	{
		sbyte[] data = RMS.loadRMS(RMS_AUTO_V2_KEY);
		if (data == null)
		{
			ResetDefaultAutoSettings();
			ApplyAutoSettingsRuntime();
			return;
		}
		ImportAutoSettingsBytes(data);
		if (data.Length > 0 && data[0] < 5)
		{
			SaveAutoSettings();
		}
	}

	public static void SaveAutoSettings()
	{
		ApplyAutoSettingsRuntime();
		RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
		RMS.saveRMSInt("hideNotifyBar", isHideNotifyBar ? 1 : 0);
		sbyte[] data = ExportAutoSettingsBytes();
		if (data != null)
		{
			RMS.saveRMS(RMS_AUTO_V2_KEY, data);
		}
	}

	public static void SetTouchKeyPreference(bool useTouchKey)
	{
		if (RMS.loadRMS(RMS_AUTO_V2_KEY) != null)
		{
			LoadAutoSettings();
		}
		isTouchKey = useTouchKey;
		RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
		SaveAutoSettings();
	}

	public static void LoadSettingFromTab1()
	{
		try
		{
			if (IsRootTab())
			{
				LoadAutoSettings();
				SaveAutoSettings();
				InfoMe.addInfo("Đã nạp lại cài đặt 4 Tab (Nhân vật 1)", 20, mFont.tahoma_7_yellow);
				return;
			}
			sbyte[] tab1Bytes = null;
			using (global::GameContext.Enter(global::GameContext.Root))
			{
				if (!global::Main.started)
				{
					global::GameScr.LoadAutoSettings();
				}
				tab1Bytes = global::GameScr.ExportAutoSettingsBytes();
			}
			if (tab1Bytes != null)
			{
				ImportAutoSettingsBytes(tab1Bytes);
				SaveAutoSettings();
				RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
				RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
				RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
				RMS.saveRMSInt("hideNotifyBar", isHideNotifyBar ? 1 : 0);
				RMS.saveRMSInt("isAutoPK", isAutoPK ? 1 : 0);
				RMS.saveRMSInt("autoPkMode", autoPkMode);
				if (!Sound.isSound)
				{
					Sound.stopAll();
					Sound.stopAllBg();
				}
				if (isAutoPK)
				{
					int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
					Service.gI().changePk(desiredPk);
					_autoPkSyncedOnce = true;
				}
				else
				{
					_autoPkSyncedOnce = false;
				}
				InfoMe.addInfo("Đã đồng bộ toàn bộ cài đặt 4 Tab từ Nhân vật 1!", 20, mFont.tahoma_7_yellow);
			}
		}
		catch (Exception ex)
		{
			Out.LogError("LoadSettingFromTab1 err: " + ex.Message);
		}
	}

	public static void addItemDellLocal(short id)
	{
		if (id <= 0) return;
		for (int i = 0; i < cfgArrItemDell.Length; i++)
		{
			if (cfgArrItemDell[i] == id) return;
		}
		int freeIdx = -1;
		for (int i = 0; i < cfgArrItemDell.Length; i++)
		{
			if (cfgArrItemDell[i] < 0)
			{
				freeIdx = i;
				break;
			}
		}
		if (freeIdx == -1)
		{
			freeIdx = cfgArrItemDell.Length;
			short[] expanded = CreateEmptyItemDellArray(cfgArrItemDell.Length + 10);
			Array.Copy(cfgArrItemDell, 0, expanded, 0, cfgArrItemDell.Length);
			cfgArrItemDell = expanded;
			if (IsRootTab())
			{
				Functions.Auto.Handle.arrItemDell = cfgArrItemDell;
			}
		}
		cfgArrItemDell[freeIdx] = id;
		SaveAutoSettings();
	}

	public static void removeItemDellLocal(short id)
	{
		for (int i = 0; i < cfgArrItemDell.Length; i++)
		{
			if (cfgArrItemDell[i] == id)
			{
				cfgArrItemDell[i] = -1;
			}
		}
		SaveAutoSettings();
	}

	public static void sortItemDellLocal()
	{
		for (int i = 0; i < cfgArrItemDell.Length; i++)
		{
			if (cfgArrItemDell[i] > 0)
			{
				for (int j = 0; j <= i; j++)
				{
					if (cfgArrItemDell[j] == -1)
					{
						cfgArrItemDell[j] = cfgArrItemDell[i];
						cfgArrItemDell[i] = -1;
						break;
					}
				}
			}
		}
		SaveAutoSettings();
	}

	private static bool hasActiveAutoUseEffect(Char me, ItemTemplate tpl)
	{
		if (me == null || me.vEff == null || tpl == null)
		{
			return false;
		}
		int id = tpl.id;
		for (int e = 0; e < me.vEff.size(); e++)
		{
			Effect eff = (Effect)me.vEff.elementAt(e);
			if (eff == null || eff.template == null)
			{
				continue;
			}
			if (eff.template.iconId == tpl.iconID)
			{
				return true;
			}
			if (tpl.type == Item.TYPE_EAT && eff.template.type == 0)
			{
				return true;
			}
			if (id == 248 && (eff.template.id == 22 || eff.template.id == 32 || eff.template.id == 33 || eff.template.type == 18))
			{
				return true;
			}
			if (id == 539 && (eff.template.id == 32 || eff.template.id == 33))
			{
				return true;
			}
			if (id == 540 && eff.template.id == 33)
			{
				return true;
			}
			if (id == 537 && eff.template.id == 40)
			{
				return true;
			}
			if (id == 538 && eff.template.id == 41)
			{
				return true;
			}
		}
		return false;
	}

	private static void updateLocalAutoUseAndSell()
	{
		try
		{
			Char me = Char.getMyChar();
			if (me == null || me.arrItemBag == null)
			{
				return;
			}
			long now = mSystem.currentTimeMillis();
			if (!IsRootTab() && cfgAutoSellItem && (auto > 0 || isTudanh) && now - _lastLocalAutoSellMs >= 60)
			{
				for (int i = 0; i < me.arrItemBag.Length; i++)
				{
					Item it = me.arrItemBag[i];
					if (it == null || it.template == null || it.isdontSale()) continue;
					bool match = false;
					for (int k = 0; k < cfgArrItemDell.Length; k++)
					{
						if (cfgArrItemDell[k] > 0 && it.template.id == cfgArrItemDell[k])
						{
							match = true;
							break;
						}
					}
					if (match)
					{
						Service.gI().saleItem2(it.indexUI, 1);
						_lastLocalAutoSellMs = now;
						break;
					}
				}
			}
			if (isAutoUseItem && ItemAutoUse.size() > 0 && me.statusMe != 14 && me.statusMe != 5 && me.cHP > 0 && now - lastimeAutouse > 2500)
			{
				for (int i = 0; i < ItemAutoUse.size(); i++)
				{
					int tplId = (int)ItemAutoUse.elementAt(i);
					ItemTemplate tpl = ItemTemplates.get((short)tplId);
					if (tpl == null)
					{
						continue;
					}
					if (hasActiveAutoUseEffect(me, tpl))
					{
						continue;
					}
					int bagIdx = Char.checkIndexBag(tplId);
					if (bagIdx >= 0 && bagIdx < me.arrItemBag.Length && me.arrItemBag[bagIdx] != null && me.arrItemBag[bagIdx].template != null && me.arrItemBag[bagIdx].template.id == tplId)
					{
						Service.gI().useItem(bagIdx);
						break;
					}
				}
				lastimeAutouse = now;
			}
		}
		catch (Exception)
		{
		}
	}

	private void checkAuto()
	{
		if (TileMap.mapID == 130 || isMobSameParty())
		{
			return;
		}
		long currentTimeMillis = mSystem.getCurrentTimeMillis();
		if ((GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[14] || GameCanvas.keyPressedz[15] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[23] || GameCanvas.keyPressedz[24]) && !ChatTextField.gI().isShow && !isPaintPopup() && !GameCanvas.menu.showMenu && GameCanvas.currentDialog == null)
		{
			auto = 0;
			if (lockAutoMove)
			{
				Char.getMyChar().isLockMove = false;
				lockAutoMove = false;
			}
		}
		if (GameCanvas.keyPressedz[5] && !isPaintPopup())
		{
			if (auto == 0 && !isPaintPopup())
			{
				if (currentTimeMillis - lastFire < 800 && checkSkillValid2() && Char.getMyChar().mobFocus != null)
				{
					auto = 10;
					GameCanvas.keyPressedz[5] = false;
				}
			}
			else
			{
				if (!lockAutoMove && Char.getMyChar().statusMe != 14)
				{
					lockAutoMove = !lockAutoMove;
					Char.getMyChar().isLockMove = !Char.getMyChar().isLockMove;
					lastFire = currentTimeMillis;
					return;
				}
				auto = 0;
				if (lockAutoMove)
				{
					Char.getMyChar().isLockMove = false;
					lockAutoMove = false;
				}
				GameCanvas.keyPressedz[Key.NUM4] = (GameCanvas.keyPressedz[Key.NUM6] = false);
			}
			lastFire = currentTimeMillis;
		}
		if (GameCanvas.gameTick % 10 == 0 && auto > 0 && (Char.getMyChar().mobFocus != null || Char.getMyChar().itemFocus != null))
		{
			doFire(false);
		}
		if (auto > 1)
		{
			auto--;
		}
	}

	private void resetAuto()
	{
		auto = 0;
		lockAutoMove = (Char.getMyChar().isLockMove = false);
	}

	public void doUseHP()
	{
		int num = (int)(mSystem.getCurrentTimeMillis() / 1000);
		for (int i = 0; i < Char.getMyChar().vEff.size(); i++)
		{
			Effect effect = (Effect)Char.getMyChar().vEff.elementAt(i);
			if (effect.template.id == 21 && effect.timeLenght - (num - effect.timeStart) >= 2)
			{
				return;
			}
		}
		if (Char.getMyChar().doUsePotion(16))
		{
			return;
		}
		for (int j = 0; j < Char.getMyChar().arrItemBag.Length; j++)
		{
			if (Char.getMyChar().arrItemBag[j] != null && Char.getMyChar().arrItemBag[j].template.type == 16)
			{
				InfoMe.addInfo(mResources.NOT_ENOUGH_LEVEL);
				return;
			}
		}
		if (auto != 1)
		{
			InfoMe.addInfo(mResources.HP_EMPTY);
		}
	}

	public void doUseMP()
	{
		if (Char.getMyChar().doUsePotion(17))
		{
			return;
		}
		for (int i = 0; i < Char.getMyChar().arrItemBag.Length; i++)
		{
			if (Char.getMyChar().arrItemBag[i] != null && Char.getMyChar().arrItemBag[i].template.type == 17)
			{
				InfoMe.addInfo(mResources.NOT_ENOUGH_LEVEL);
				return;
			}
		}
		if (auto != 1)
		{
			InfoMe.addInfo(mResources.MP_EMPTY);
		}
	}

	private bool isMobSameParty()
	{
		if (Char.getMyChar().mobFocus != null)
		{
			if ((Char.getMyChar().mobFocus.getTemplate().mobTemplateId == 142 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.getTemplate().mobTemplateId == 143 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.getTemplate().mobTemplateId == 143 && Char.getMyChar().cTypePk == Char.PK_PHE3))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private void doFire(bool isFireByShortCut)
	{
		if (Char.getMyChar().statusMe == 14 || !isAttack())
		{
			return;
		}
		if (isMobSameParty())
		{
			MyVector myVector = new MyVector();
			myVector.addElement(new Command(mResources.CAT_KEO, 151301));
			GameCanvas.menu.startAt(myVector, 0);
			return;
		}
		if (Char.getMyChar().mobFocus != null && Char.getMyChar().mobFocus.getTemplate().mobTemplateId == 144 && TileMap.mapID == 130)
		{
			MyVector myVector2 = new MyVector();
			myVector2.addElement(new Command(mResources.CHO_KEO, 151301));
			GameCanvas.menu.startAt(myVector2, 0);
			return;
		}
		Char.getMyChar().setSkillPaint(sks[Char.getMyChar().myskill.template.id], 0);
		Char.getMyChar().currentFireByShortcut = isFireByShortCut;
		if (Char.getMyChar().isWolf)
		{
			Char.getMyChar().isWolf = false;
			Char.getMyChar().timeSummon = mSystem.getCurrentTimeMillis();
			ServerEffect.addServerEffect(60, Char.getMyChar(), 1);
		}
		if (Char.getMyChar().isHaveMoto() && !Char.getMyChar().isMotoBehind)
		{
			Char.getMyChar().isMoto = false;
			Char.getMyChar().isMotoBehind = true;
			ServerEffect.addServerEffect(60, Char.getMyChar(), 1);
		}
		if (Char.getMyChar().isHaveNewMount() && !Char.getMyChar().isMotoBehind)
		{
			Char.getMyChar().isNewMount = false;
			Char.getMyChar().isMotoBehind = true;
			ServerEffect.addServerEffect(60, Char.getMyChar(), 1);
		}
		if (!isFireByShortCut)
		{
			Char.getMyChar().lastNormalSkill = Char.getMyChar().myskill;
		}
	}

	public bool isBagFull()
	{
		for (int num = Char.getMyChar().arrItemBag.Length - 1; num >= 0; num--)
		{
			if (Char.getMyChar().arrItemBag[num] == null)
			{
				return false;
			}
		}
		return true;
	}

	private void doChangeSkill()
	{
		nSkill = 0;
		for (int i = 0; i < onScreenSkill.Length; i++)
		{
			if (onScreenSkill[i] != null)
			{
				nSkill++;
			}
		}
		if (nSkill > 1)
		{
			if (!isPaintSelectSkill || selectedIndexSkill == -1)
			{
				isPaintSelectSkill = true;
				for (int j = 0; j < onScreenSkill.Length; j++)
				{
					if (onScreenSkill[j] == Char.getMyChar().myskill)
					{
						selectedIndexSkill = j;
						break;
					}
				}
			}
			selectedIndexSkill++;
			if (selectedIndexSkill >= onScreenSkill.Length)
			{
				selectedIndexSkill = 0;
			}
			if (onScreenSkill[selectedIndexSkill] == null)
			{
				selectedIndexSkill = 0;
			}
			center = new Command(string.Empty, 11059);
		}
		else if (!InfoMe.isEmpty())
		{
		}
	}

	public void doUseSkill(Skill skill, bool isShortcut, bool isSelectSkill)
	{
		if (skill != null)
		{
			if (skill.template.type == 4 && Char.getMyChar().charFocus != null)
			{
				if (Char.getMyChar().charFocus.isNhanbanz())
				{
					return;
				}
				if (Char.getMyChar().charFocus.statusMe == 14 || Char.getMyChar().charFocus.statusMe == 5)
				{
					Service.gI().buffLive(Char.getMyChar().charFocus.charID);
					if ((TileMap.tileTypeAtPixel(Char.getMyChar().cx, Char.getMyChar().cy) & TileMap.T_TOP) == TileMap.T_TOP)
					{
						Char.getMyChar().setSkillPaint(sks[49], 0);
					}
					else
					{
						Char.getMyChar().setSkillPaint(sks[49], 1);
					}
				}
			}
			if (isSelectSkill)
			{
				Service.gI().selectSkill(skill.template.id);
			}
			saveRMSCurrentSkill(skill.template.id);
		}
		if (skill.template.type != 2)
		{
			resetButton();
		}
		if (skill != null)
		{
			Char.getMyChar().myskill = skill;
			if (Char.getMyChar().npcFocus == null && skill.template.type != 4)
			{
				doFire(isShortcut);
			}
		}
	}

	private void autoFocus()
	{
		if (cLastFocusID >= 0 && vCharInMap.size() > 0)
		{
			int indexChar = Char.getIndexChar(cLastFocusID);
			if (indexChar >= 0 && indexChar < vCharInMap.size())
			{
				Char obj = (Char)vCharInMap.elementAt(indexChar);
				if (obj != null && Char.isCharInScreen(obj) && !obj.isNhanbanz())
				{
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().deFocusNPC();
					Char.getMyChar().itemFocus = null;
					Char.isManualFocus = true;
					Char.getMyChar().charFocus = obj;
				}
			}
			else
			{
				cLastFocusID = -1;
				Char.getMyChar().charFocus = null;
			}
		}
		else
		{
			cLastFocusID = -1;
		}
	}

	public void setCharJumpAtt()
	{
		Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
		Char.getMyChar().statusMe = 3;
		Char.getMyChar().cp1 = 0;
	}

	public void setCharJump(int cvx)
	{
		Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
		Char.getMyChar().cvx = cvx;
		Char.getMyChar().statusMe = 3;
		Char.getMyChar().cp1 = 0;
	}

	public void updateOpen()
	{
		if (isstarOpen)
		{
			if (moveUp > -3)
			{
				moveUp -= 4;
			}
			else
			{
				moveUp = -2;
			}
			if (moveDow < GameCanvas.h + 3)
			{
				moveDow += 4;
			}
			else
			{
				moveDow = GameCanvas.h + 2;
			}
			if (moveUp <= -2 && moveDow >= GameCanvas.h + 2)
			{
				isstarOpen = false;
			}
		}
	}
	public static void HutVP()
	{
		if (!HutVatPham)
		{
			return;
		}
		try
		{
			long now = mSystem.currentTimeMillis();
			if (now - thoigian <= 600)
			{
				return;
			}
			thoigian = now;
			Char myChar = Char.getMyChar();
			if (myChar == null || Char.isANoPick || (!Char.isAPickYen && !Char.isAPickNL))
			{
				return;
			}
			bool bagFull = gI().isBagFull();
			for (int i = 0; i < vItemMap.size(); i++)
			{
				ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
				if (itemMap == null || itemMap.template == null || itemMap.status == 2 || (itemMap.isWait && !itemMap.isNoMyItem()))
				{
					continue;
				}
				if (bagFull && itemMap.template.type != Item.TYPE_MONEY)
				{
					continue;
				}
				if (!Char.shouldPickItemMap(itemMap))
				{
					continue;
				}
				int dx = itemMap.x - myChar.cx;
				int dy = itemMap.y - myChar.cy;
				if (dx * dx + dy * dy <= 70 * 70)
				{
					Service.gI().pickItem(itemMap.itemMapID);
				}
			}
		}
		catch (Exception)
		{
		}
	}
    public static void TuDanhNguoi()
    {
        try
        {
            MyVector myVector = new MyVector();
            myVector.addElement(Char.getMyChar().charFocus);
            Service.gI().sendPlayerAttack(new MyVector(), myVector, 2);
        }
        catch
        {
        }
    }

    public static void TuDanhQuai()
    {
        TryTuDanhQuai();
    }

    private static bool TryTuDanhQuai()
    {
        try
        {
            Char actor = Char.getMyChar();
            Skill skill = actor.myskill;
            Mob focus = actor.mobFocus;
            MyVector mobs = vMob;
            int map = TileMap.mapID;
            int zone = TileMap.zoneID;
            if (skill == null || skill.template == null || skill.maxFight <= 0 || skill.dx <= 0 || mobs == null ||
                Char.ischangingMap || GameCanvas.isLoading)
                return false;

            bool IsCurrentLiveMob(Mob mob)
            {
                // +60 encodes unsigned byte slots; 127 resolves to the server's own summoned mob.
                if (mob == null || mob.hp <= 0 || mob.status == 0 || mob.status == 1 ||
                    mob.mobId < 0 || mob.mobId > byte.MaxValue || mob.mobId == 127 ||
                    !global::System.Object.ReferenceEquals(Mob.get_Mob(mob.mobId), mob))
                    return false;

                int id = mob.templateId;
                int faction = actor.cTypePk;
                return !(faction == Char.PK_PHE1 && (id == 97 || id == 98 || id == 167 || id == 200) ||
                    faction == Char.PK_PHE2 && (id == 96 || id == 99 || id == 166 || id == 199) ||
                    faction == Char.PK_PHE3 && id == 198);
            }

            bool WithinPrimaryRange(Mob mob)
            {
                // Preserve the original AK primary-target range, rather than expanding it.
                return IsCurrentLiveMob(mob) && global::System.Math.Abs((long)mob.x - actor.cx) < skill.dx * 1.5;
            }

            if (!WithinPrimaryRange(focus)) return false;

            int maxTargets = global::System.Math.Min(skill.maxFight, (int)byte.MaxValue);
            MyVector targets = new MyVector();
            targets.addElement(focus);

            if (maxTargets > 1)
            {
                int skillId = skill.template.id;
                bool usesFullVerticalRange = (actor.nClass != null && actor.isUseLongRangeWeapon()) ||
                    skillId == 24 || skillId == 40 || skillId == 42;

                bool IsInExtraRange(Mob mob)
                {
                    // Native setAttack group around focus plus the existing native player/skill range.
                    return global::System.Math.Abs((long)mob.x - focus.x) <= 100 &&
                        global::System.Math.Abs((long)mob.y - focus.y) <= 50 &&
                        global::System.Math.Abs((long)mob.x - actor.cx) <= skill.dx &&
                        global::System.Math.Abs((long)mob.y - actor.cy) <= skill.dy &&
                        (usesFullVerticalRange || (long)mob.y - actor.cy <= 10);
                }

                var usedSlots = new global::System.Collections.Generic.HashSet<short> { focus.mobId };
                for (int i = 0; i < mobs.size() && targets.size() < maxTargets; i++)
                {
                    Mob candidate = mobs.elementAt(i) as Mob;
                    if (candidate != null && !usedSlots.Contains(candidate.mobId) &&
                        IsInExtraRange(candidate) && IsCurrentLiveMob(candidate) && usedSlots.Add(candidate.mobId))
                        targets.addElement(candidate);
                }
                // Focus and other actors can move; an extra no longer eligible is not sent.
                for (int i = targets.size() - 1; i > 0; i--)
                {
                    Mob candidate = targets.elementAt(i) as Mob;
                    if (!IsCurrentLiveMob(candidate) || !IsInExtraRange(candidate))
                        targets.removeElementAt(i);
                }
            }

            if (map != TileMap.mapID || zone != TileMap.zoneID || Char.ischangingMap || GameCanvas.isLoading ||
                !global::System.Object.ReferenceEquals(mobs, vMob) ||
                !global::System.Object.ReferenceEquals(actor, Char.getMyChar()) ||
                !global::System.Object.ReferenceEquals(skill, actor.myskill) ||
                !global::System.Object.ReferenceEquals(focus, actor.mobFocus) || !WithinPrimaryRange(focus))
                return false;

            return Service.gI().TrySendPlayerAttack(targets, new MyVector(), 1);
        }
        catch
        {
            return false;
        }
    }

    private static long AkMonotonicMs()
    {
        return (long)(global::System.Diagnostics.Stopwatch.GetTimestamp() * (1000.0 / global::System.Diagnostics.Stopwatch.Frequency));
    }

    private static void UpdateAkSchedule()
    {
        if (!isTudanh || !Session_ME.connected || Char.ischangingMap || GameCanvas.isLoading)
        {
            // Invalidate the pending check, not the previous attack cooldown.
            akObservedActor = null;
            akNextCheckMs = 0;
            return;
        }
        Char actor = Char.getMyChar();
        if (actor == null) return;
        if (!global::System.Object.ReferenceEquals(akObservedActor, actor)
            || akObservedMap != TileMap.mapID || akObservedZone != TileMap.zoneID)
        {
            akObservedActor = actor;
            akObservedMap = TileMap.mapID;
            akObservedZone = TileMap.zoneID;
            akNextCheckMs = 0;
        }
        long now = AkMonotonicMs();
        if (now < akNextCheckMs) return;
        akNextCheckMs = now + 50;
        TuDanh();
    }

    private static void RememberAkAttack(long now, long delay)
    {
        akLastAttackMs = now;
        akLastDelayMs = delay;
        akNextCheckMs = now + delay;
    }

    private static bool IsLocalAkCommand(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        string trimmed = value.Trim();
        int nameLength = 0;
        while (nameLength < trimmed.Length)
        {
            char c = trimmed[nameLength];
            if (c == ' ' || (c >= '0' && c <= '9')) break;
            nameLength++;
        }
        // Same command-word boundary and culture used by Handle.ChatMod.
        return nameLength == 2 && trimmed.Substring(0, nameLength).ToLower().Equals("ak");
    }

    //public static bool isTudanh;
        // Hidden X6 tabs are never painted, and the skill animation only advances in paint
    // (indexSkill++). Without this, the first AK attack leaves skillPaint set forever and
    // AK stops as soon as the user switches to another tab.
    private static bool AkSkillPaintBusy(Char me)
    {
        if (me.skillPaint == null) return false;
        if (global::X6Manager.currentTab == global::GameContext.Current.TabId) return true;
        return !me.ClearHiddenAkVisual();
    }

    public static void TuDanh()
    {
        Char me = Char.getMyChar();
        if (!isTudanh || !Session_ME.connected || Char.ischangingMap || GameCanvas.isLoading
            || me == null || me.myskill == null || me.cHP <= 0 || me.statusMe == 14 || me.statusMe == 5
            || me.isLockAttack || Char.isLockKey || InfoDlg.isLock || me.isBlinking || AkSkillPaintBusy(me))
        {
            return;
        }
        Skill myskill = me.myskill;
        long now = AkMonotonicMs();
        // Legacy elapsed > coolDown + 100, converted to an inclusive integer deadline.
        long minimumDelay = global::System.Math.Max(0L, (long)myskill.coolDown) + 101L;
        if (akLastAttackMs >= 0)
        {
            long eligibleAt = akLastAttackMs + global::System.Math.Max(akLastDelayMs, minimumDelay);
            if (now < eligibleAt)
            {
                akNextCheckMs = eligibleAt;
                return;
            }
        }
        // Do not undercut a skill just used through manual input or another local path.
        long lastSkillUse = myskill.lastTimeUseThisSkill;
        long manualAge = mSystem.currentTimeMillis() - lastSkillUse;
        if (lastSkillUse > 0 && manualAge >= 0 && manualAge < minimumDelay) return;
        {
            if (me.mobFocus != null && me.mobFocus.hp > 0 && me.mobFocus.status != 0 && me.mobFocus.status != 1 && (double)Math.abs(me.mobFocus.x - me.cx) < (double)myskill.dx * 1.5)
            {
                RememberAkAttack(now, minimumDelay);
                bool attackQueued = TryTuDanhQuai();
                if (!Auto.Actions.HideSkill)
                {
                    if (attackQueued) myskill.PaintAfterQueuedAkAttack();
                    else myskill.Paint();
                }
                else
                {
                    myskill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                    myskill.paintCanNotUseSkill = true;
                }
                TimeAk = mSystem.currentTimeMillis();
            }
            else if (me.charFocus != null && me.isMeCanAttackOtherPlayer(me.charFocus) && (double)Math.abs(me.charFocus.cx - me.cx) < (double)myskill.dx * 1.5)
            {
                RememberAkAttack(now, minimumDelay);
                TuDanhNguoi();
                if (!Auto.Actions.HideSkill)
                {
                    myskill.Paint();
                }
                else
                {
                    myskill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                    myskill.paintCanNotUseSkill = true;
                }
                TimeAk = mSystem.currentTimeMillis();
            }
        }
    }

	private void paintOcdMiniBtn(mGraphics g, string text, int x, int y, int w, int h, bool accentGold)
	{
		g.fillRoundRectAlpha(x, y, w, h, 6, accentGold ? 0x3D2B12 : 0x1A2940, 0.96f);
		g.setColor(accentGold ? 0xE8BC58 : 0x8FA9C8);
		g.drawRoundRect(x, y, w, h, 6, 6);
		mFont f = accentGold ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		f.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	private const int PORTRAIT_AUTO_ROW_STEP = 22;

	private void paintUIAutoPortrait(mGraphics g, int boxX, int boxY, int boxW, int boxH)
	{
		int rowCount = (_autoTabIndex == 0) ? 20 : ((_autoTabIndex == 1) ? 12 : ((_autoTabIndex == 2) ? 6 : 7));
		scrMain.setStyle(rowCount, PORTRAIT_AUTO_ROW_STEP, boxX + 1, boxY + 1, boxW - 2, boxH - 2, true, 1);
		scrMain.setClip(g, boxX + 1, boxY + 1, boxW - 2, boxH - 2);

		int lx = boxX + 8;
		int rightEdge = boxX + boxW - 8;
		int y0 = boxY + 6;
		int hitW = System.Math.Max(110, rightEdge - lx - 48);

		if (_autoTabIndex == 0)
		{
			indexRowMax = -1;
			paintCheckBoxAt(g, "Âm thanh", Sound.isSound, string.Empty, lx, y0 + 0 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Chế độ đêm", isNightMode, string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Giảm đồ họa", GameCanvas.lowGraphic, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Tốc độ game", isGameSpeed, gameSpeedValue + string.Empty, lx, y0 + 3 * PORTRAIT_AUTO_ROW_STEP, rightEdge - lx - 32, 32);

			int yJoy = y0 + 4 * PORTRAIT_AUTO_ROW_STEP;
			paintCheckBoxAt(g, "Hiển thị joystick", !isTouchKey, string.Empty, lx, yJoy, rightEdge - lx - 46, 25);
			if (!Main.isPC)
			{
				paintOcdMiniBtn(g, "Chỉnh", rightEdge - 42, yJoy - 1, 42, 16, true);
			}

			paintCheckBoxAt(g, "Voice riêng", isVoicePrivate, string.Empty, lx, y0 + 5 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Voice công cộng", isVoicePublic, string.Empty, lx, y0 + 6 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Voice thế giới", isVoiceWorld, string.Empty, lx, y0 + 7 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yPk = y0 + 8 * PORTRAIT_AUTO_ROW_STEP;
			bool pkHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, yPk - 2, 110, 18);
			GameCanvas.paintz.paintCheckPass(g, lx + 2, yPk + 2, isAutoPK, pkHold);
			(isAutoPK ? mFont.tahoma_7_white : mFont.tahoma_7_silver).drawString(g, "Auto PK", lx + 18, yPk, 0);
			if (isAutoPK)
			{
				string[] modes = new string[] { "T.Thường", "T.Phe", "T.Đ.Sát" };
				int modeIdx = (autoPkMode >= 0 && autoPkMode < modes.Length) ? autoPkMode : 0;
				paintOcdMiniBtn(g, modes[modeIdx], rightEdge - 56, yPk - 1, 56, 16, false);
			}

			paintCheckBoxAt(g, "Bật nhân vật", nhanvat, string.Empty, lx, y0 + 9 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "SP next map", true, spNextMap + string.Empty, lx, y0 + 10 * PORTRAIT_AUTO_ROW_STEP, rightEdge - lx - 38, 38);

			paintCheckBoxAt(g, "Ẩn người chơi", isHidePlayer, string.Empty, lx, y0 + 11 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn tin nhắn", !isPaintChatSummary, string.Empty, lx, y0 + 12 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn VK thời trang", isHideWeaponFashion, string.Empty, lx, y0 + 13 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn mặt nạ", isHideMask, string.Empty, lx, y0 + 14 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn trang phục", isHideFashion, string.Empty, lx, y0 + 15 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn thú cưỡi", isHideMount, string.Empty, lx, y0 + 16 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Tắt thanh thông báo", isHideNotifyBar, string.Empty, lx, y0 + 17 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yLoad = y0 + 18 * PORTRAIT_AUTO_ROW_STEP;
			int loadW = System.Math.Min(156, boxW - 20);
			paintOcdMiniBtn(g, "LoadSetting (Tab 1)", boxX + (boxW - loadW) / 2, yLoad, loadW, 18, true);
		}
		else if (_autoTabIndex == 1)
		{
			indexRowMax = 3;
			int yHpMp = y0 + 0 * PORTRAIT_AUTO_ROW_STEP;
			bool hpMpOn = Char.isAHP;
			int hpBoxX = rightEdge - 66;
			int mpBoxX = rightEdge - 32;
			bool hpMpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, yHpMp - 2, hpBoxX - lx - 4, 18);
			GameCanvas.paintz.paintCheckPass(g, lx + 2, yHpMp + 2, hpMpOn, hpMpHold);
			(hpMpOn ? mFont.tahoma_7_white : mFont.tahoma_7_silver).drawString(g, "Dùng HP, MP", lx + 18, yHpMp, 0);
			bool hpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(hpBoxX, yHpMp - 2, 30, 18);
			Paint.PaintObsidianInputBox(g, hpBoxX, yHpMp, 30, 15, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, hpValHold);
			(hpMpOn ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aHpValue + "%", hpBoxX + 15, yHpMp, 15, mFont.CENTER);
			bool mpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(mpBoxX, yHpMp - 2, 30, 18);
			Paint.PaintObsidianInputBox(g, mpBoxX, yHpMp, 30, 15, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, mpValHold);
			(hpMpOn ? mFont.tahoma_7_blue1 : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aMpValue + "%", mpBoxX + 15, yHpMp, 15, mFont.CENTER);

			paintCheckBoxAt(g, mResources.AUTO_TEXT[2], Char.isAFood, Char.aFoodValue + string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, rightEdge - lx - 36, 36);
			paintCheckBoxAt(g, "Auto Reconnect", autoReconnect, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng chiêu hỗ trợ", Char.isABuff, string.Empty, lx, y0 + 3 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng khiên mana", isAutoManaShield, string.Empty, lx, y0 + 4 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng đốt & ẩn thân", isAutoBurnAndHide, string.Empty, lx, y0 + 5 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng phân thân", isAutoClone, string.Empty, lx, y0 + 6 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yAutoItem = y0 + 7 * PORTRAIT_AUTO_ROW_STEP;
			paintCheckBoxAt(g, "Auto dùng item", isAutoUseItem, string.Empty, lx, yAutoItem, rightEdge - lx - 48, 25);
			paintOcdMiniBtn(g, "Chỉnh", rightEdge - 44, yAutoItem - 1, 44, 16, true);

			paintCheckBoxAt(g, "Tự sát khi hết MP", cfgDieMP, string.Empty, lx, y0 + 8 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Quay lại map", cfgReMap, string.Empty, lx, y0 + 9 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Hồi Sinh Lượng", HoiSinhLuong, string.Empty, lx, y0 + 10 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Hết quái chuyển khu", cfgChuyenMapHetBoss, string.Empty, lx, y0 + 11 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
		}
		else if (_autoTabIndex == 2)
		{
			indexRowMax = 6;
			paintCheckBoxAt(g, "Không nhặt gì", Char.isANoPick, string.Empty, lx, y0 + 0 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Nhặt đồ xịn", Char.cfgLootGood, string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Nhặt tất cả", Char.cfgLootAll, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yById = y0 + 3 * PORTRAIT_AUTO_ROW_STEP;
			string idSuffix = string.IsNullOrEmpty(Char.cfgLootItemIds) ? string.Empty : (" (" + Char.cfgLootItemIds.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Length + ")");
			paintCheckBoxAt(g, "Nhặt theo ID" + idSuffix, Char.cfgLootById, string.Empty, lx, yById, rightEdge - lx - 60, 25);
			paintOcdMiniBtn(g, "Nhập ID", rightEdge - 56, yById - 1, 56, 16, !Char.isANoPick);

			paintCheckBoxAt(g, "Hút vật phẩm", HutVatPham, string.Empty, lx, y0 + 4 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int ySell = y0 + 5 * PORTRAIT_AUTO_ROW_STEP;
			paintCheckBoxAt(g, "Auto Bán Item", cfgAutoSellItem, string.Empty, lx, ySell, rightEdge - lx - 66, 25);
			paintOcdMiniBtn(g, "Danh Sách", rightEdge - 62, ySell - 1, 62, 16, true);
		}
		else if (_autoTabIndex == 3)
		{
			indexRowMax = 7;
			paintCheckBoxAt(g, "Đánh quái thường", cfgDanhQuai, string.Empty, lx, y0 + 0 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Đánh tinh anh", cfgTinhAnh, string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Đánh thủ lĩnh", cfgThuLinh, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ưu tiên boss", cfgPriorityBoss, string.Empty, lx, y0 + 3 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ưu tiên người", cfgPriorityPlayer, string.Empty, lx, y0 + 4 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Đóng băng", cfgDongBang, string.Empty, lx, y0 + 5 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn skill", cfgHideSkill, string.Empty, lx, y0 + 6 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
		}
		resetTranslate(g);
		mFont.tahoma_7_green.drawString2(g, (!GameCanvas.isTouch) ? mResources.AUTO_TIP1 : mResources.AUTO_TIP2, popupX + popupW / 2, popupY + popupH - 15, mFont.CENTER, 6.2f);
	}

	private void paintUIAuto(mGraphics g)
	{
		if (!isPaintAuto)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintSimpleTabs(g, AUTO_UI_TABS, _autoTabIndex, popupX, popupW, popupY + 6, _autoTabW, _autoTabH, _autoTabGap);
		Paint.paintCloseButtonX(g, popupX, popupY, popupW, Paint.isDownCloseButtonX(popupX, popupY, popupW));

		int boxX = popupX + 7;
		int boxY = popupY + 32;
		int boxW = popupW - 14;
		int boxH = popupH - 53;

		Paint.paintSubFrame(g, boxX, boxY, boxW, boxH, 6);

		if (GameCanvas.isPortraitUI())
		{
			paintUIAutoPortrait(g, boxX, boxY, boxW, boxH);
			return;
		}

		int maxRow = (_autoTabIndex == 0) ? 7 : ((_autoTabIndex == 1) ? 5 : ((_autoTabIndex == 2) ? 5 : 4));
		scrMain.setStyle(maxRow, AUTO_UI_ROW_STEP, boxX + 1, boxY + 1, boxW - 2, boxH - 2, true, 1);
		scrMain.setClip(g, boxX + 1, boxY + 1, boxW - 2, boxH - 2);

		xstart = popupX + 17;
		ystart = popupY + 39;

		if (_autoTabIndex == 0)
		{
			indexRowMax = -1;
			int col1X = popupX + 14;
			int col2X = popupX + popupW / 3 + 6;
			int col3X = popupX + (popupW * 2) / 3 + 4;

			// Cột 1: Hệ thống + LoadSetting
			paintCheckBoxAt(g, "Âm thanh", Sound.isSound, string.Empty, col1X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Chế độ đêm", isNightMode, string.Empty, col1X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Giảm đồ họa", GameCanvas.lowGraphic, string.Empty, col1X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Tốc độ game", isGameSpeed, gameSpeedValue + string.Empty, col1X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);
			int yJoy = ystart + 4 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Hiển thị joystick", !isTouchKey, string.Empty, col1X, yJoy, 86, 25);
			if (!Main.isPC)
			{
				paintOcdMiniBtn(g, "Chỉnh", col1X + 92, yJoy - 1, 34, 15, true);
			}
			int yLoad = ystart + 5 * AUTO_UI_ROW_STEP;
			paintOcdMiniBtn(g, "LoadSetting", col1X + 2, yLoad - 2, 96, 18, true);

			// Cột 2: 3 mục Voice liền nhau + Auto PK + Bật nhân vật + SP next map
			paintCheckBoxAt(g, "Voice riêng", isVoicePrivate, string.Empty, col2X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Voice công cộng", isVoicePublic, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Voice thế giới", isVoiceWorld, string.Empty, col2X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			int yPk = ystart + 3 * AUTO_UI_ROW_STEP;
			bool pkHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col2X, yPk - 2, 58, 18);
			GameCanvas.paintz.paintCheckPass(g, col2X + 2, yPk + 2, isAutoPK, pkHold);
			mFont mFpk = (!isAutoPK) ? mFont.tahoma_7_silver : mFont.tahoma_7_white;
			mFpk.drawString(g, "Auto PK", col2X + 18, yPk, 0);
			if (isAutoPK)
			{
				string[] modes = new string[] { "T.Thường", "T.Phe", "T.Đ.Sát" };
				int modeIdx = (autoPkMode >= 0 && autoPkMode < modes.Length) ? autoPkMode : 0;
				paintOcdMiniBtn(g, modes[modeIdx], col2X + 62, yPk - 1, 48, 15, false);
			}
			paintCheckBoxAt(g, "Bật nhân vật", nhanvat, string.Empty, col2X, ystart + 4 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "SP next map", true, spNextMap + string.Empty, col2X, ystart + 5 * AUTO_UI_ROW_STEP, 86, 30);

			// Cột 3: Nhóm các mục Ẩn... xếp liền nhau
			paintCheckBoxAt(g, "Ẩn người chơi", isHidePlayer, string.Empty, col3X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn tin nhắn", !isPaintChatSummary, string.Empty, col3X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn VK thời trang", isHideWeaponFashion, string.Empty, col3X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn mặt nạ", isHideMask, string.Empty, col3X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn trang phục", isHideFashion, string.Empty, col3X, ystart + 4 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn thú cưỡi", isHideMount, string.Empty, col3X, ystart + 5 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Tắt thanh thông báo", isHideNotifyBar, string.Empty, col3X, ystart + 6 * AUTO_UI_ROW_STEP, 86, 25);
		}
		else if (_autoTabIndex == 1)
		{
			indexRowMax = 3;
			int col1X = popupX + 14;
			int col2X = popupX + popupW / 3 + 6;
			int col3X = popupX + (popupW * 2) / 3 - 2;

			// Cột 1: Gộp Dùng HP, MP chung 1 ô tích + 2 ô % HP / MP
			int yHpMp = ystart + 0 * AUTO_UI_ROW_STEP;
			bool hpMpOn = Char.isAHP;
			bool hpMpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col1X, yHpMp - 2, 74, 18);
			GameCanvas.paintz.paintCheckPass(g, col1X + 2, yHpMp + 2, hpMpOn, hpMpHold);
			mFont fHpMp = hpMpOn ? mFont.tahoma_7_white : mFont.tahoma_7_silver;
			fHpMp.drawString(g, "Dùng HP,MP", col1X + 18, yHpMp, 0);
			// Ô %HP
			bool hpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col1X + 75, yHpMp - 2, 28, 18);
			Paint.PaintObsidianInputBox(g, col1X + 76, yHpMp, 26, 14, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, hpValHold);
			(hpMpOn ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aHpValue + "%", col1X + 89, yHpMp, 14, mFont.CENTER);
			// Ô %MP
			bool mpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col1X + 103, yHpMp - 2, 28, 18);
			Paint.PaintObsidianInputBox(g, col1X + 104, yHpMp, 26, 14, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, mpValHold);
			(hpMpOn ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aMpValue + "%", col1X + 117, yHpMp, 14, mFont.CENTER);

			paintCheckBoxAt(g, mResources.AUTO_TEXT[2], Char.isAFood, Char.aFoodValue + string.Empty, col1X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 26);
			paintCheckBoxAt(g, "Auto Reconnect", autoReconnect, string.Empty, col1X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 26);

			// Cột 2: Kỹ năng hỗ trợ
			paintCheckBoxAt(g, "Dùng chiêu hỗ trợ", Char.isABuff, string.Empty, col2X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Dùng khiên mana", isAutoManaShield, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Dùng đốt & ẩn thân", isAutoBurnAndHide, string.Empty, col2X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Dùng phân thân", isAutoClone, string.Empty, col2X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);

			// Cột 3: Auto dùng item + nút Chỉnh + tùy chọn chiến thuật
			int yAutoItem = ystart + 0 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Auto dùng item", isAutoUseItem, string.Empty, col3X, yAutoItem, 86, 25);
			paintOcdMiniBtn(g, "Chỉnh", col3X + 92, yAutoItem - 1, 36, 15, true);

			paintCheckBoxAt(g, "Tự sát khi hết MP", cfgDieMP, string.Empty, col3X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Quay lại map", cfgReMap, string.Empty, col3X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Hồi Sinh Lượng", HoiSinhLuong, string.Empty, col3X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Hết quái chuyển khu", cfgChuyenMapHetBoss, string.Empty, col3X, ystart + 4 * AUTO_UI_ROW_STEP, 86, 25);
		}
		else if (_autoTabIndex == 2)
		{
			indexRowMax = 5;
			int col2X = popupX + popupW / 2 + 4;
			paintCheckBoxAt(g, "Không nhặt gì", Char.isANoPick, string.Empty, xstart, ystart + 0 * AUTO_UI_ROW_STEP, 108, 25);
			paintCheckBoxAt(g, "Nhặt đồ xịn", Char.cfgLootGood, string.Empty, xstart, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Nhặt tất cả", Char.cfgLootAll, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);
			int yById = ystart + 2 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Nhặt theo ID", Char.cfgLootById, string.Empty, xstart, yById, 92, 25);
			paintOcdMiniBtn(g, "Nhập ID", xstart + 94, yById - 1, 52, 15, !Char.isANoPick);
			if (!string.IsNullOrEmpty(Char.cfgLootItemIds))
			{
				string idPreview = Char.cfgLootItemIds.Length > 18 ? (Char.cfgLootItemIds.Substring(0, 18) + "...") : Char.cfgLootItemIds;
				mFont.tahoma_7_yellow.drawString(g, idPreview, xstart + 152, yById + 1, 0);
			}
			paintCheckBoxAt(g, "Hút vật phẩm", HutVatPham, string.Empty, xstart, ystart + 3 * AUTO_UI_ROW_STEP, 92, 25);
			int ySell = ystart + 4 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Auto Bán Item", cfgAutoSellItem, string.Empty, xstart, ySell, 92, 25);
			paintOcdMiniBtn(g, "Danh Sách", xstart + 94, ySell - 1, 56, 15, true);
		}
		else if (_autoTabIndex == 3)
		{
			indexRowMax = 4;
			int col2X = popupX + popupW / 2 + 4;
			paintCheckBoxAt(g, "Đánh quái thường", cfgDanhQuai, string.Empty, xstart, ystart + 0 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Ưu tiên người", cfgPriorityPlayer, string.Empty, col2X, ystart + 0 * AUTO_UI_ROW_STEP, 92, 25);

			paintCheckBoxAt(g, "Đánh tinh anh", cfgTinhAnh, string.Empty, xstart, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Đóng băng", cfgDongBang, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);

			paintCheckBoxAt(g, "Đánh thủ lĩnh", cfgThuLinh, string.Empty, xstart, ystart + 2 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Ẩn skill", cfgHideSkill, string.Empty, col2X, ystart + 2 * AUTO_UI_ROW_STEP, 92, 25);

			paintCheckBoxAt(g, "Ưu tiên boss", cfgPriorityBoss, string.Empty, xstart, ystart + 3 * AUTO_UI_ROW_STEP, 92, 25);
		}

		if (indexTitle == 1 && indexRow >= 0 && !GameCanvas.isTouch)
		{
			SmallImage.drawSmallImage(g, 942, xstart - 8, ystart + 2 + indexRow * AUTO_UI_ROW_STEP, 0, StaticObj.TOP_LEFT);
		}
		resetTranslate(g);
		mFont.tahoma_7_green.drawString(g, (!GameCanvas.isTouch) ? mResources.AUTO_TIP1 : mResources.AUTO_TIP2, popupX + popupW / 2, popupY + popupH - 16, mFont.CENTER);
	}

	private void paintCheckBoxAt(mGraphics g, string title, bool isCheck, string value, int x, int y, int valOffsetX, int valW)
	{
		bool cbHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y - 2, valOffsetX - 2, 18);
		GameCanvas.paintz.paintCheckPass(g, x + 2, y + 2, isCheck, cbHold);
		mFont mFont2 = ((!isCheck) ? mFont.tahoma_7_silver : mFont.tahoma_7_white);
		mFont2.drawString(g, title, x + 18, y, 0);
		if (!value.Equals(string.Empty))
		{
			bool valHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x + valOffsetX - 2, y - 2, valW + 4, 18);
			Paint.PaintObsidianInputBox(g, x + valOffsetX, y, valW, 14, isCheck, Paint.OBSIDIAN_GOLD_BORDER, valHold);
			mFont valFont = isCheck ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver;
			valFont.drawStringVCenter(g, value, x + valOffsetX + valW / 2, y, 14, mFont.CENTER);
		}
	}

	private void paintCheckBox(mGraphics g, string title, bool isCheck, string value, int x, int y)
	{
		paintCheckBoxAt(g, title, isCheck, value, x, y, 92, 25);
	}

	private static string buildAutoUseIdText()
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		for (int i = 0; i < ItemAutoUse.size(); i++)
		{
			if (i > 0) sb.Append(' ');
			sb.Append((int)ItemAutoUse.elementAt(i));
		}
		return sb.ToString();
	}

	private void openAutoUseIdInputDlg()
	{
		GameCanvas.inputDlg.show("Nhập ID vật phẩm cách nhau dấu cách (VD: 275 276)", new Command(mResources.OK, 15160), TField.INPUT_TYPE_ANY);
		GameCanvas.inputDlg.tfInput.setText(buildAutoUseIdText());
	}

	private void openAutoUseConfigModal()
	{
		isPaintAuto = false;
		isPaintAutoUseConfig = true;
		indexRow = 0;
		scrMain.clear();
		setPopupSize(FRAME_L_W, FRAME_L_H);
		left = new Command("Nhập ID", 15162);
		center = null;
		right = new Command(mResources.CLOSE, 15161);
	}

	private void paintAutoUseConfig(mGraphics g)
	{
		if (!isPaintAutoUseConfig)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, "AUTO DÙNG ITEM", false);

		int padX = popupX + 10;
		int barY = popupY + 33;
		int barW = popupW - 20;

		// Khung hiển thị chuỗi ID hiện tại + nút Nhập ID & Xoá hết
		int inputBoxW = barW - 104;
		g.fillRoundRectAlpha(padX, barY, inputBoxW, 20, 6, Paint.OBSIDIAN_INPUT_BG, 0.96f);
		g.setColor(0xC8A45D);
		g.drawRoundRect(padX, barY, inputBoxW, 20, 6, 6);
		string idStr = buildAutoUseIdText();
		if (string.IsNullOrEmpty(idStr))
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Chạm để nhập ID: id1 id2 id3...", padX + 6, barY, 20, mFont.LEFT);
		}
		else
		{
			string shown = idStr;
			if (mFont.tahoma_7_yellow.getWidth(shown) > inputBoxW - 12 && shown.Length > 28)
			{
				shown = shown.Substring(0, 26) + "...";
			}
			mFont.tahoma_7_yellow.drawStringVCenter(g, "ID: " + shown, padX + 6, barY, 20, mFont.LEFT);
		}
		paintOcdMiniBtn(g, "Nhập ID", padX + inputBoxW + 4, barY + 1, 48, 18, true);
		paintOcdMiniBtn(g, "Xoá hết", padX + inputBoxW + 56, barY + 1, 48, 18, false);

		int listX = padX;
		int listY = barY + 24;
		int listW = barW;
		int listH = popupH - 65;

		Paint.PaintObsidianSubBox(g, listX, listY, listW, listH, 6);

		int count = ItemAutoUse.size();
		if (count == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Chưa có vật phẩm nào trong danh sách tự dùng", popupX + popupW / 2, listY, listH, mFont.CENTER);
			return;
		}

		const int ROW_H = 24;
		scrMain.setStyle(count, ROW_H, listX + 2, listY + 2, listW - 4, listH - 4, true, 1);
		scrMain.setClip(g, listX + 2, listY + 2, listW - 4, listH - 4);

		Char me = Char.getMyChar();
		for (int i = 0; i < count; i++)
		{
			int tplId = (int)ItemAutoUse.elementAt(i);
			ItemTemplate tpl = ItemTemplates.get((short)tplId);
			int ry = listY + 3 + i * ROW_H;
			int rw = listW - 8;
			g.fillRoundRectAlpha(listX + 4, ry, rw, ROW_H - 2, 5, (i % 2 == 0) ? Paint.OBSIDIAN_CARD_BG : Paint.OBSIDIAN_BG, 0.95f);
			g.setColor(0x476184);
			g.drawRoundRect(listX + 4, ry, rw, ROW_H - 2, 5, 5);

			if (tpl != null)
			{
				SmallImage.drawSmallImage(g, tpl.iconID, listX + 16, ry + (ROW_H - 2) / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				string label = tpl.name + " [" + tplId + "]";
				int maxLblW = System.Math.Max(60, rw - 88);
				if (mFont.tahoma_7_white.getWidth(label) > maxLblW && label.Length > 10)
				{
					while (label.Length > 8 && mFont.tahoma_7_white.getWidth(label + "..") > maxLblW)
					{
						label = label.Substring(0, label.Length - 1);
					}
					label += "..";
				}
				mFont.tahoma_7_white.drawStringVCenter(g, label, listX + 30, ry, ROW_H - 2, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_yellow.drawStringVCenter(g, "Vật phẩm [ID: " + tplId + "]", listX + 12, ry, ROW_H - 2, mFont.LEFT);
			}

			int qty = 0;
			if (me != null && me.arrItemBag != null)
			{
				for (int b = 0; b < me.arrItemBag.Length; b++)
				{
					Item bit = me.arrItemBag[b];
					if (bit != null && bit.template != null && bit.template.id == tplId)
					{
						qty += (bit.quantity > 0) ? bit.quantity : 1;
					}
				}
			}
			mFont fQty = (qty > 0) ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
			fQty.drawStringVCenter(g, "SL:" + qty, listX + rw - 28, ry, ROW_H - 2, mFont.RIGHT);
			paintOcdMiniBtn(g, "X", listX + rw - 20, ry + 3, 18, 16, false);
		}
		resetTranslate(g);
	}

	private void updateAutoUseConfig()
	{
		if (!isPaintAutoUseConfig || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (!GameCanvas.isTouch)
		{
			return;
		}
		int padX = popupX + 10;
		int barY = popupY + 33;
		int barW = popupW - 20;
		int inputBoxW = barW - 104;

		if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
		{
			// Chạm vào ô ID hoặc nút Nhập ID
			if (GameCanvas.px >= padX && GameCanvas.px <= padX + inputBoxW + 52 && GameCanvas.py >= barY && GameCanvas.py <= barY + 21)
			{
				GameCanvas.isPointerDown = GameCanvas.isPointerClick = GameCanvas.isPointerJustRelease = false;
				Sound.play(Sound.MBClick, 0.5f);
				openAutoUseIdInputDlg();
				return;
			}
			// Nút Xoá hết
			if (GameCanvas.px >= padX + inputBoxW + 56 && GameCanvas.px <= padX + barW && GameCanvas.py >= barY && GameCanvas.py <= barY + 21)
			{
				GameCanvas.isPointerDown = GameCanvas.isPointerClick = GameCanvas.isPointerJustRelease = false;
				ItemAutoUse.removeAllElements();
				SaveAutoSettings();
				Sound.play(Sound.MBClick, 0.5f);
				return;
			}
		}

		int listX = padX;
		int listY = barY + 24;
		int listW = barW;
		int listH = popupH - 65;
		int count = ItemAutoUse.size();
		if (count <= 0)
		{
			return;
		}
		ScrollResult sr = scrMain.updateKey();
		if (sr.isFinish && !scrMain.isDownWhenRunning)
		{
			int rw = listW - 8;
			if (GameCanvas.px >= listX + rw - 24 && GameCanvas.px <= listX + rw + 4 && GameCanvas.py >= listY && GameCanvas.py <= listY + listH)
			{
				int row = (GameCanvas.py - (listY + 3) + scrMain.cmy) / 24;
				if (row >= 0 && row < count)
				{
					GameCanvas.isPointerDown = GameCanvas.isPointerClick = GameCanvas.isPointerJustRelease = false;
					ItemAutoUse.removeElementAt(row);
					SaveAutoSettings();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
	}

	public static bool checkAutouse(int var0)
    {
        return ItemAutoUse.contains(var0);
    }
    public static void addAutoUse(int var0)
    {
        if (!ItemAutoUse.contains(var0))
        {
            ItemAutoUse.addElement(var0);
        }
        isAutoUseItem = true;
        SaveAutoSettings();
        ItemTemplate tpl = ItemTemplates.get((short)var0);
        string nm = (tpl != null && !string.IsNullOrEmpty(tpl.name)) ? tpl.name : ("ID " + var0);
        InfoMe.addInfo("Đã bật Tự dùng: " + nm, 20, mFont.tahoma_7_yellow);
    }
    public static void removeAutoUse(int var0)
    {
        ItemAutoUse.removeElement(var0);
        SaveAutoSettings();
        ItemTemplate tpl = ItemTemplates.get((short)var0);
        string nm = (tpl != null && !string.IsNullOrEmpty(tpl.name)) ? tpl.name : ("ID " + var0);
        InfoMe.addInfo("Đã tắt Tự dùng: " + nm, 20, mFont.tahoma_7_yellow);
    }

    public static void StartAutoUseThread(Item item)
    {
        global::GameContext.StartThread(() => Handle.atcAutoUse(item), isBackground: true);
    }

	public static void updateAutoMovetoMob()
	{
		fardistandsX = new int[vMob.size()];
		fardistandsY = new int[vMob.size()];
		for (int i = 0; i < vMob.size(); i++)
		{
			if (i != index)
			{
				Mob mob = (Mob)vMob.elementAt(i);
				if (!isAllmap)
				{
					int num = Math.abs(mob.xFirst - pointCenterX);
					fardistandsX[i] = num;
					int num2 = Math.abs(mob.yFirst - pointCenterY);
					fardistandsY[i] = num2;
				}
				else
				{
					int num3 = Math.abs(mob.xFirst - Char.getMyChar().cx);
					fardistandsX[i] = num3;
					int num4 = Math.abs(mob.yFirst - Char.getMyChar().cy);
					fardistandsY[i] = num4;
					rangeSearch = 700;
				}
			}
		}
		moveFast();
	}

	public static void autoPickItem()
	{
		if (!isUseitemAuto)
		{
			return;
		}
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (Math.abs(Char.getMyChar().cx - itemMap.x) <= 320 && Math.abs(Char.getMyChar().cy - itemMap.y) <= 320)
			{
				isItemNearMe = true;
				if (Char.getMyChar().arrItemBag[Char.getMyChar().arrItemBag.Length - 1] != null)
				{
					if (!itemMap.template.isUpToUp)
					{
						isItemNearMe = false;
						break;
					}
					Service.gI().pickItem(itemMap.itemMapID);
				}
				else
				{
					Service.gI().pickItem(itemMap.itemMapID);
				}
				continue;
			}
			isItemNearMe = false;
			break;
		}
	}

	public static int findnearMe(int[] list)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < list.Length; i++)
		{
			if (i != num2 && num > list[i])
			{
				num = list[i];
			}
		}
		return num;
	}

	public static int findlocat(int[] list)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < list.Length; i++)
		{
			if (i != num2 && num > list[i])
			{
				num = list[i];
				num2 = i;
			}
		}
		return num2;
	}

	public static void moveFast()
	{
		if (auto != 1 || Char.getMyChar().mobFocus != null || Char.getMyChar().npcFocus != null || Char.getMyChar().mobFocus != null || Char.getMyChar().statusMe == 14 || Char.getMyChar().cMP <= 0 || isItemNearMe || Char.getMyChar().itemFocus != null || mSystem.currentTimeMillis() - lastAutoMove + 2000 < 0)
		{
			return;
		}
		if (!isAllmap && Char.getMyChar().mobFocus != null && (Char.getMyChar().cx < pointCenterX - rangeSearch || Char.getMyChar().cy > pointCenterX + rangeSearch || Char.getMyChar().cy < pointCenterY - rangeSearch || Char.getMyChar().cy > pointCenterY + rangeSearch))
		{
			Char.getMyChar().cx = pointCenterX;
			Char.getMyChar().cy = pointCenterY;
		}
		for (int i = 0; i < vMob.size(); i++)
		{
			if (i != index && fardistandsX[i] < rangeSearch && fardistandsY[i] < rangeSearch && Char.getMyChar().mobFocus == null)
			{
				Mob mob = (Mob)vMob.elementAt(i);
				if (mob.status != 0 && mob.status != 1 && ((!mob.isBoss && mob.levelBoss != 3) || cfgPriorityBoss))
				{
					ServerEffect.addServerEffect(141, Char.getMyChar().cx, Char.getMyChar().cy, 2);
					Char.getMyChar().cx = mob.xFirst;
					Char.getMyChar().cy = mob.yFirst;
					Char.getMyChar().statusMe = 4;
					Char.getMyChar().mobFocus = mob;
					ServerEffect.addServerEffect(141, Char.getMyChar().cx, Char.getMyChar().cy, 2);
					Char.getMyChar().cxSend = mob.xFirst;
					Char.getMyChar().cySend = mob.yFirst;
					Service.gI().sendAttackMobFast(mob.mobId);
					index = i;
					lastAutoMove = mSystem.currentTimeMillis();
				}
			}
		}
	}
}
