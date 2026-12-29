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
		return global::MultiTabManager.currentTab == global::GameContext.Current.TabId;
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
		isDisableFlySwordFlight = (RMS.loadRMSInt("disableFlySwordFlight") == 1);
		_flySwordFlightLockLoaded = true;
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
		isDisableFlySwordFlight = (RMS.loadRMSInt("disableFlySwordFlight") == 1);
		_flySwordFlightLockLoaded = true;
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
			Functions.Auto.Handle.arrItemDell = cfgArrItemDell;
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
			Functions.Auto.Handle.FlushPendingAutoSellSave();
			Char me = Char.getMyChar();
			if (me == null || me.arrItemBag == null)
			{
				return;
			}
			long now = mSystem.currentTimeMillis();
			bool autoSellEnabled = cfgAutoSellItem || Functions.Auto.Handle.isAutoSellItem;
			bool openAllRunning = Functions.Auto.Handle.acUse;
			int sellIntervalMs = openAllRunning ? 35 : 80;
			if (autoSellEnabled && (openAllRunning || (!Functions.Auto.Handle.DkChay && (auto > 0 || isTudanh))) && now - _lastLocalAutoSellMs >= sellIntervalMs)
			{
				for (int i = 0; i < me.arrItemBag.Length; i++)
				{
					Item it = me.arrItemBag[i];
					if (it == null || it.template == null) continue;
					if (Functions.Auto.Handle.IsActiveAutoUseSlot(it)) continue;
					bool match = Functions.Auto.Handle.IsItemInAutoDelList(it);
					if (!match && cfgArrItemDell != null)
					{
						for (int k = 0; k < cfgArrItemDell.Length; k++)
						{
							if (cfgArrItemDell[k] > 0 && it.template.id == cfgArrItemDell[k])
							{
								match = true;
								break;
							}
						}
					}
					if (match)
					{
						if (Functions.Auto.Handle.TrySendAutoSellItem(it, true))
						{
							_lastLocalAutoSellMs = now;
							break;
						}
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

	public void doFireFromFlight()
	{
		doFire(false);
	}

	private void doFire(bool isFireByShortCut)
	{
		if (Char.getMyChar().statusMe == 14 || !isAttack())
		{
			return;
		}
		if (Char.getMyChar().isSwordFlying)
		{
			Char.getMyChar().cancelSwordFlightToFall();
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
			if (skill.template != null && skill.template.type == 1 && Char.getMyChar().isSwordFlying)
			{
				Char.getMyChar().cancelSwordFlightToFall();
			}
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

	private const int PORTRAIT_AUTO_ROW_STEP = 22;
}
