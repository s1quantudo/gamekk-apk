using Functions;
using W1.AutoX6;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

namespace W1
{

public class GameScr : mScreen, IChatable, IActionListener
{
	public static GameScr instance;

	public static int gW;
	public static int gH;
    public static bool nhanvat;
    public static bool isTudanh;
    public static bool HoiSinhLuong;
    public static bool HutVatPham;
    public static Image night;
	public static int gW2;
	public static int gssw;
    public static bool autoReconnect;
	public static int gssh;

	public static int gH34;

	public static int gW3;

	public static int gH3;

	public static int gH23;

	public static int gW23;

	public static int gH2;

	public static int csPadMaxH;

	public static int cmdBarH;

	public static int gW34;

	public static int gW6;

	public static int gH6;

	public static int cmx;

	public static int cmy;

	public static int cmdx;

	public static int cmdy;

	public static int cmvx;

	public static int cmvy;

	public static int cmtoX;

	public static int cmtoY;

	public static int cmxLim;

	public static int cmyLim;

	public static int gssx;

	public static int gssy;

	public static int gssxe;

	public static int gssye;

	public Command cmdback;

	public Command cmdBag;

	public Command cmdSkill;

	public Command cmdTiemnang;

	public Command cmdtrangbi;

	public Command cmdInfo;

	public Command cmdFocus;

	public Command cmdFire;

	public Command cmdBijuu;

	public Command cmdTrangbi2;

	public static Command cmdGridPhucLoi, cmdGridHoatDong, cmdGridDauGia, cmdGridChest, cmdGridInventory, cmdGridLucky;

	public static int d;

	public static int mpPotion;

	public static int hpPotion;

	public static SkillPaint[] sks;

	public static Arrowpaint[] arrs;

	public static Part[] parts;

	public static EffectCharPaint[] efs;

	public static CharCountDown charcountdonw;

	private int moveUp;

	private int moveDow;

	private int idTypeTask;

	private bool isstarOpen;

	private bool isChangeSkill;

	private bool isShortcut;

	public static MyVector vMobSoul;

	public static MyVector vClan;

	// Danh sách gia tộc được quản lý bởi ClanList.cs (không dùng mock data).
	// ClanList.items  => danh sách
	// ClanList.totalCount => tổng số
	// ClanList.isLoading  => đang tải

	public static MyVector vParty;

	public static MyVector vPartyRequest;

	public static MyVector vPtMap;

	public static MyVector vFriend;

	public static MyVector vList;

	public static MyVector vFriendWait;

	public static MyVector vEnemies;

	public static MyVector vCharInMap;

	public static MyVector vItemMap;

	public static MyVector vMobAttack;

	public static MyVector vSet;

	public static MyVector vMob;

	public static MyVector vNpc;

	public static MyVector vBuNhin;

	public static MyVector vLanterns;

	public static NClass[] nClasss;

	public static int indexSize;

	public static int indexTitle;

	private static readonly string[] AUTO_UI_TABS = new string[4] { "Cài đặt", "Tự động", "Nhặt đồ", "Chiến đấu" };

	private static int _autoTabW = 76;

	private static int _autoTabH = 18;

	private static int _autoTabGap = 3;

	private static int _autoTabIndex;

	private const int CLAN_TAB_W = 62;

	private const int CLAN_TAB_H = 18;

	private const int CLAN_TAB_GAP = 3;

	private const int CLAN_MEMBER_ROW_H = 18;

	private const int CLAN_MEMBER_VISIBLE_ROWS = 7;

	private const int CLAN_MEMBER_BTN_GAP = 6;

	private const int HUD_SHORTCUT_GAP = 6;

	public static bool isVoicePublic;
	public static bool isAutoPK;
	public static int autoPkMode = 0;
	private static bool _autoPkSyncedOnce;
	public static bool isAutoPotential;
	public static int autoPotentialMode = 0;
	public static bool isAutoSkill;
	public static int autoSkillMode = 0;
	public static int[] autoSkillLevels = new int[12]
	{
		10, 15, 20, 25, 30, 35, 40, 45, 50, 70, 80, 100
	};
	public static long lastTimeAutoSkill;
	public static bool isAutoManaShield;
	public static bool isAutoBurnAndHide;
	public static bool isAutoClone;
	public static bool isAutoUseItem;
	public static bool isAutoSellItem;
	public static bool isAutoDropItem;
	public static bool isAutoAcceptPartyRequest;
	public static int autoAcceptPartyClass = -1;
	public static int autoAcceptPartyMinLevel = 1;
	public static int autoAcceptPartyMaxLevel = 200;
	public static bool autoAcceptPartySameClan;
	public static bool isNightMode;
	public static bool isVoiceWorld;
	public static bool isChangeMapSameUI;
	public static bool isGameSpeed = true;
	public static int gameSpeedValue = 8;
	public static bool isVoiceClan;
	public static bool isHideWeaponFashion;
	public static bool isHidePlayer;
	public static bool isVoiceGroup;
	public static bool isVoicePrivate;
	public static bool isHideMask;
	public static bool isPaintChatSummary = true;
	public static bool isHideNotifyBar = false;
	public static bool isPaintGridMenu = true;
	public static bool isExpandTopGrid = false;
	public static bool isHideFashion;

	public static int spNextMap = 200;
	public static bool cfgAutoSellItem = false;
	public static short[] cfgArrItemDell = CreateEmptyItemDellArray(120);
	public static bool cfgDieMP = true;
	public static bool cfgReMap = true;
	public static bool cfgChuyenMapHetBoss = true;
	public static bool cfgDanhQuai = true;
	public static bool cfgTinhAnh = true;
	public static bool cfgThuLinh = true;
	public static bool cfgPriorityBoss = false;
	public static bool cfgDongBang = false;
	public static bool cfgPriorityPlayer = false;
	public static bool cfgHideSkill = false;

	public static bool isPaintNpcList = false;
	public static bool isPaintAutoUseConfig = false;
	private static long _lastLocalAutoSellMs = 0L;

	private const string RMS_AUTO_V2_KEY = "NjAutoV2";

	private static short[] CreateEmptyItemDellArray(int size)
	{
		short[] arr = new short[size];
		for (int i = 0; i < arr.Length; i++)
		{
			arr[i] = -1;
		}
		return arr;
	}


    private static readonly TanSatLocal.Handle wFarm = new TanSatLocal.Handle();
    internal void StopTabFarmFromAutoX6() { StopTabFarmNow(); }
    internal void StartTabFarmFromAutoX6(int templateId, int mobId = -1)
    {
        StopTabFarmNow();
        if (wFarm.Start(templateId, mobId))
        {
            auto = 0;
            isTudanh = false;
        }
    }
    internal static bool TabFarmOwnsPotions() => TabFarmActive();
    private static int wFarmStopRequested;
    internal static TanSatLocal.TanSat CaveJob() => TabFarmActive() ? wFarm.CaveJob() : null;

    internal static void SignalTabFarmStop()
    {
        // A collector may notify before the next Unity tick. Only signal here.
        global::System.Threading.Interlocked.Exchange(ref wFarmStopRequested, 1);
    }

    private static bool TabFarmActive()
    {
        return global::System.Threading.Volatile.Read(ref wFarmStopRequested) == 0 && wFarm.Active;
    }

    private static void StopTabFarmNow()
    {
        wFarm.Stop();
        global::System.Threading.Interlocked.Exchange(ref wFarmStopRequested, 0);
    }

    internal static void TabFarmLeavingMap()
    {
        if (TabFarmActive()) wFarm.LeavingMap();
    }

    internal static void TabFarmLoadedMap()
    {
        if (TabFarmActive()) wFarm.LoadedMap();
    }

    internal static void CancelTabFarmZone()
    {
        if (TabFarmActive()) wFarm.CancelZone();
    }

    private static void TickTabFarm()
    {
        if (global::System.Threading.Interlocked.Exchange(ref wFarmStopRequested, 0) != 0)
            wFarm.Stop();
        if (wFarm.Active)
        {
            if (isTudanh) wFarm.Stop();
            else wFarm.Tick();
        }
    }

	public static bool IsRootTab()
	{
		return string.IsNullOrEmpty(typeof(GameScr).Namespace);
	}

	public static bool IsTabVisible()
	{
		return global::X6Manager.currentTab == 1;
	}

	public static bool IsAutoActiveState()
	{
		if (TabFarmActive() || auto > 0 || isTudanh)
		{
			return true;
		}
		if (Handle.T != null || AutoLatHinh.bat)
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
		Handle.SpNextMap = spNextMap;
        Handle.isAutoSellItem = cfgAutoSellItem;
        Handle.arrItemDell = cfgArrItemDell;
        Auto.Actions.isDieMP = cfgDieMP;
        Auto.Actions.reMap = cfgReMap;
        Auto.Actions.ChuyenMapHetBoss = cfgChuyenMapHetBoss;
        Auto.Actions.isDanhQuai = cfgDanhQuai;
        Auto.Actions.isTinhAnh = cfgTinhAnh;
        Auto.Actions.isThuLinh = cfgThuLinh;
        Auto.Actions.PriorityBoss = cfgPriorityBoss;
        Auto.Actions.DongBang = cfgDongBang;
        Auto.Actions.PriorityPlayer = cfgPriorityPlayer;
        Auto.Actions.HideSkill = cfgHideSkill;
        Auto.Actions.SanBoss = false;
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
		nhanvat = false;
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
			dos.writeByte(4);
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
			if (ver != 2 && ver != 3 && ver != 4)
			{
				ResetDefaultAutoSettings();
				ApplyAutoSettingsRuntime();
				return;
			}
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
			sbyte[] tab1Bytes = global::GameScr.ExportAutoSettingsBytes();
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
			Handle.arrItemDell = cfgArrItemDell;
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
			if (!IsRootTab() && cfgAutoSellItem && (auto > 0 || isTudanh || TabFarmActive()) && now - _lastLocalAutoSellMs >= 60)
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

	public static int getChatSummaryW()
	{
		int visW = GameCanvas.getVisibleWidth();
		return (visW >= 520) ? 120 : ((visW >= 460) ? 103 : 80);
	}

	public static int getChatSummaryX()
	{
		int w = getChatSummaryW();
		return (GameCanvas.getVisibleWidth() - w) / 2;
	}

	public static int getChatSummaryY(int h)
	{
		int bottomGap = System.Math.Max(2, GameCanvas.getSafeInsetBottom() / 2);
		return GameCanvas.getVisibleHeight() - h - bottomGap;
	}

	public static int getModMenuX()
	{
		int chatX = isPaintChatSummary ? getChatSummaryX() : ((GameCanvas.getVisibleWidth() - 103) / 2);
		return System.Math.Max(GameCanvas.getSafeLeftPad(), chatX - 58);
	}

	public static int getHudBottomLift()
	{
		int baseY = GameCanvas.getBottomSafeBaselineY();
		int lift = (gH - 36) - (baseY - 32);
		return (lift > 0) ? lift : 0;
	}

	public static int getAutoBtnX() { return gW - 75; }
	public static int getAutoBtnY() { return gH - 133 - getHudBottomLift(); }
	public static int getJumpBtnX() { return gW - 112; }
	public static int getJumpBtnY() { return gH - 109 - getHudBottomLift(); }

	public static void getTopRight4Centers(out int cy, out int cxChange, out int cxChat, out int cxBag, out int cxMenu)
	{
		int topY = ((!GameCanvas.isKiemduyet) ? Info.hI : 16);
		cy = topY + 18;
		cxMenu = gW - 80;
		cxBag = cxMenu - 34;
		cxChat = cxBag - 34;
		cxChange = cxChat - 34;
	}

	public static string stripVipPrefix(string rawName)
	{
		if (string.IsNullOrEmpty(rawName))
		{
			return string.Empty;
		}
		string s = rawName.Trim();
		if (s.StartsWith("["))
		{
			int closeIdx = s.IndexOf(']');
			if (closeIdx > 0 && closeIdx + 1 < s.Length)
			{
				return s.Substring(closeIdx + 1).Trim();
			}
		}
		return s;
	}

	public static void getTopTrayGridRect(out int panelX, out int panelY, out int panelW, out int panelH,
	                                      out int col0Cx, out int colPitch, out int row1Cy, out int row2Cy)
	{
		const int CELL = 30;
		const int COL_GAP = 6;
		const int ROW_GAP = 7;
		const int PAD_X = 8;
		const int PAD_Y = 8;
		panelW = PAD_X * 2 + 5 * CELL + 4 * COL_GAP;
		bool showAdminRow = Char.getMyChar() != null && Char.getMyChar().isAdmin;
		panelH = PAD_Y * 2 + 2 * CELL + ROW_GAP + (showAdminRow ? (ROW_GAP + 22) : 0);
		int cy, c1, c2, c3, c4;
		getTopRight4Centers(out cy, out c1, out c2, out c3, out c4);
		// Right edge sits at gW - 69, leaving 8px clean clearance to the left of the clock (gW - 61)
		panelX = gW - 69 - panelW;
		panelY = cy + 18;
		colPitch = CELL + COL_GAP;
		col0Cx = panelX + PAD_X + CELL / 2;
		row1Cy = panelY + PAD_Y + CELL / 2;
		row2Cy = panelY + PAD_Y + CELL + ROW_GAP + CELL / 2;
	}

	public static int getTopTrayToggleX()
	{
		int cy, cxChange, cxChat, cxBag, cxMenu;
		getTopRight4Centers(out cy, out cxChange, out cxChat, out cxBag, out cxMenu);
		return cxChange - 17;
	}

	public static int getTopTrayToggleY()
	{
		int cy, cxChange, cxChat, cxBag, cxMenu;
		getTopRight4Centers(out cy, out cxChange, out cxChat, out cxBag, out cxMenu);
		return cy - 17;
	}

	public static int indexSelect;

	public static int indexRow;

	public static int indexRowMax;

	public static int indexMenu;

	public static int indexCard;

	public Item itemFocus;
	private bool featurePanelInfoItem;
	private int featureInfoX;
	private int featureInfoY;
	private int featureInfoW;
	private int featureInfoH;

	public static ItemOptionTemplate[] iOptionTemplates;

	public static SkillOptionTemplate[] sOptionTemplates;

	public static Scroll scrInfo;

	public static Scroll scrMain;

	private static GamePad gamePad;

	public static Item[] arrItemNonNam;

	public static Item[] arrItemNonNu;

	public static Item[] arrItemAoNam;

	public static Item[] arrItemAoNu;

	public static Item[] arrItemGangTayNam;

	public static Item[] arrItemGangTayNu;

	public static Item[] arrItemQuanNam;

	public static Item[] arrItemQuanNu;

	public static Item[] arrItemGiayNam;

	public static Item[] arrItemGiayNu;

	public static Item[] arrItemLien;

	public static Item[] arrItemNhan;

	public static Item[] arrItemNgocBoi;

	public static Item[] arrItemPhu;

	public static Item[] arrItemWeapon;

	public static Item[] arrItemStack;

	public static Item[] arrItemStackLock;

	public static Item[] arrItemGrocery;

	public static Item[] arrItemGroceryLock;

	public static Item[] arrItemStore;

	public static Item[] arrItemElites;

	public static Item[] arrItemClanShop;

	public static Item[] arrItemBook;

	public static Item[] arrItemFashion;

	public static Item[] arrItemUpPeal;

	public static Item[] arrItemUpGrade;

	public static Item[] arrItemSplit;

	public static Item[] arrItemTradeMe;

	public static Item[] arrItemTradeOrder;

	public static Item[] arrItemConvert;

	public static ItemStands[] arrItemStands;

	public static Item itemUpGrade;

	public static Item itemSplit;

	public static Item itemSell;

	public static short[] arrItemSprin;

	public int numSprinLeft;

	public static MyVector vItemUpGrade;

	public static bool isTypeXu;

	public static bool isViewNext;

	public static bool isViewClanMemOnline;

	public static bool isSortClanByPointWeek;

	public static bool isViewClanInvite;

	public static bool isChop;


	public static MyVector VecTime;

	public static string titleInputText;

	public static bool isPaintRankedList;

	public static bool isPaintAuctionSale;

	public static bool isPaintAlert;

	public static bool isPaintTask;

	public static bool isPaintTeam;

	public static bool isPaintClanList;

	public static bool isPaintFindTeam;

	public static bool isPaintFriend;

	public static bool isPaintList;

	public static bool isPaintEnemies;

	public static bool isPaintItemInfo;

	public static bool isPaintSelectSkill;

	public static bool isPaintInfoMe;

	public static bool isPaintStore;

	public static bool isPaintEliteShop;

	public static bool isPaintNonNam;

	public static bool isPaintNonNu;

	public static bool isPaintAoNam;

	public static bool isPaintAoNu;

	public static bool isPaintGangTayNam;

	public static bool isPaintGangTayNu;

	public static bool isPaintQuanNam;

	public static bool isPaintQuanNu;

	public static bool isPaintGiayNam;

	public static bool isPaintGiayNu;

	public static bool isPaintLien;

	public static bool isPaintNhan;

	public static bool isPaintNgocBoi;

	public static bool isPaintPhu;

	public static bool isPaintWeapon;

	public static bool isPaintStack;

	public static bool isPaintStackLock;

	public static bool isPaintGrocery;

	public static bool isPaintGroceryLock;

	public static bool isPaintUpGrade;

	public static bool isPaintConvert;

	public static bool isPaintUpGradeGold;

	public static bool isPaintUpPearl;

	public static bool isPaintBox;

	public static bool isPaintItemDell;

	public static bool isPaintSplit;

	public static bool isPaintCharInMap;

	public static bool isPaintTrade;

	public static bool isPaintZone;

	public static bool isPaintAuto;


	public static bool isPaintTinNhan;

	public static bool isPaintClan;

	public static bool isPaintPhucLoi;

	public static bool isDauGia;

	public static bool isPaintHoatDong;

	public static bool isPaintRanking;

	public static bool isPaintAdminPanel;

	public static bool isPaintDameLog;

	public static bool isPaintOfflineAuto;

	public static bool isPaintOfflineAutoReport;

	public static long virtualBoxBalance;

	public static bool isRequestMember;

	public static bool isPaintLuckySpin;

	public static bool isPaintAuctionBuy;

	public static bool isPaintLuyenThach;

	public static bool isPaintTinhluyen;

	public static bool isPaintDichChuyen;

	public static bool isPaintLuyenNgoc;

	public static bool isPaintKhamNgoc;

	public static bool isPaintGotNgoc;

	public static bool isPaintThaoNgoc;

	public static bool isPaintLucky_Draw;

	public static bool isPaintGiaoDo;

	public static bool isShopOnline;

	public static Char currentCharViewInfo;

	public static long[] exps;

	public static int[] crystals;

	public static int[] upClothe;

	public static int[] upAdorn;

	public static int[] upWeapon;

	public static int[] coinUpCrystals;

	public static int[] coinUpClothes;

	public static int[] coinUpAdorns;

	public static int[] coinUpWeapons;

	public static int[] maxPercents;

	public static int[] goldUps;

	public static int[] coinGotngoc;

	public int zoneCol = 6;

	public int[] zones;

	public int[] pts;

	public int typeTrade;

	public int typeTradeOrder;

	public long coinTrade;

	public long coinTradeOrder;

	public int timeTrade;

	public int typeSortPrice;

	public int typeSortLevel;

	public int typeSortName;

	public int indexItemUse = -1;

	public int cLastFocusID = -1;

	public int cPreFocusID = -1;

	public bool isLockKey;

	public static sbyte[][] tasks;

	public static sbyte[][] mapTasks;

	public MyVector texts;

	public string textsTitle;

	public TField tfText;

	public static sbyte vcData;

	public static sbyte vcMap;

	public static sbyte vcSkill;

	public static sbyte vcItem;

	public static sbyte vsData;

	public static sbyte vsMap;

	public static sbyte vsSkill;

	public static sbyte vsItem;

	public static Image imgTopBar;

	public static Image imgArrow;

	public static Image imgArrow2;

	public static Image imgChat;

	public static Image imgMenu;

	public static Image imgFocus;

	public static Image imgButton;

	public static Image imgButton2;

	// btn_auto2 animation fields
	private static Image _btnAuto2Img;
	private static int[][] _btnAuto2Frames;
	private static int _btnAuto2ZoomLoaded = -99;
	private static int _btnAuto2FrameIdx = -1;

	public static Image imgHpp;

	public static Image imgMpp;

	public static Image imgRight;

	public static Image imgRight2;

	public static Image imgSkill;


	public static Image imgMapBorder;

	public static Image imgLbtn;

	public static Image imgLbtnFocus;

	public static Image imgSelect;

	public static Image imgAnalog1;

	public static Image imgAnalog2;

	public static Image imgbtnlmini;

	public static Image imgbtnlfmini;

	public static Image imgMenu1;

	public static Image imgMenu2;

	public static Image imgTf;

	public static Image imgMatcho;

	public static Image imgFiremoto;

	public static Image imgGridPhucLoi, imgGridHoatDong, imgGridDauGia, imgGridInventory, imgGridLuckyDraw, imgGridChest, imgJump, imgJumpf;
	public static Image imgButtonChange, imgButtonChangeF, imgBtnRanked, imgBtnRankedF, imgBtnStore2, imgBtnStore2F, imgBtnAnvil2, imgBtnAnvil2F, imgBtnFriend2, imgBtnFriend2F, imgBtnClan2, imgBtnClan2F;
	
	public static Image imgChatMini;
	private static int hudButtonTab;

	// ── Nhiệm vụ / Đội panel ──
	public static int nvdTabIdx = 0;        // 0 = Nhiệm vụ, 1 = Đội
	public static bool nvdExpanded = false; // mũi tên đã mở panel chưa
	public static int nvdX = 6;
	public static int nvdY = 0;
	public static Image imgInvArrow;        // hd/inv-arrow.png  (mũi tên phải → mở)
	public static Image imgInvArrowF;       // hd/inv-arrow-f.png (mũi tên trái ← đóng)
	public static Image imgFlagKey;
	// ─────────────────────────

	public static bool isExpandChat = false;

	public Scroll scrollChatSummary;

	public static bool isHideMount = false;

	public string tradeName = string.Empty;

	public string tradeItemName = string.Empty;

	public int timeLengthMap;

	public int timeStartMap;

	public static sbyte typeViewInfo;

	public static sbyte typeActive;

	private int[] xM = new int[2];

	private int[] yM = new int[2];

	public long timePoint;

	private int[] xMounts;

	private int[] yMounts;

	public string[] YenCards = new string[9] { "10000", "20000", "30000", "50000", "100000", "200000", "500000", "1000000", "5000000" };

	public long yenTemp;

	public int typeba;

	public string[] yenValue;

	public static MyVector vItemTreeFront;

	public static MyVector vItemTreeBehind;

	public static MyVector vItemTreeBetwen;

	private static GamePad tgamePad;

	public static bool isTouchKey;

	public int wColoerMp = 85;

	public int hColorMp = 11;

	public static Image imgEggMonters;

	public static Image imgEffMob;

	public static Image imgEffMob1;

	public static Image imgEffMob2;

	public static Image imgEffMob3;

	public static Image imgsmokeFollow;

	public static Command cmd240;

	public static Command cmd360;

	public static Command cmdallmap;

	public static bool isUseitemAuto;

	public static bool isAllmap;

	private static Skill[] keySkill;

	private static Skill[] onScreenSkill;

	public Command menu;

	private Command cmdPotentialAdd;

	private Command cmdSkillUp;

	private Command cmdAddFriend;

	private Command cmdBijuuAddPoint;

	private Command cmdBijuuSkillUp;

	public static int shaking;

	public static int count;

	public static int deltaY;

	public static int pa;

	private int saveAuto;

	private long lastMove;

	private long lastFire;

	public static int auto;

	public bool lockAutoMove;

	private int nSkill;

	private int selectedIndexSkill = -1;

	private long longPress;

	public static bool isManualFocus;

	private long lastSendUpdatePostion;

	public int runArrow;

	public static int hMiniMap;

	private static int yTouchBar;

	private static int xL;

	private static int yL;

	public static int xC;

	public static int yC;

	public static bool isMenuCustomOpen = false;

	private static int xInvBtn;

	private static int yInvBtn;

	private static int xR;

	private static int yR;

	private static int xF;

	private static int yF;

	private static int xU;

	private static int yU;

	private static int xHP;

	private static int yHP;

	private static int xMP;

	private static int yMP;

	private static int xTG;

	private static int yTG;

	private static int[] xS;

	private static int[] yS;

	private static int xSkill;

	private static int ySkill;

	private static int padSkill;

	public static string[] flyTextString;

	public static int[] flyTextX;

	public static int[] flyTextY;

	public static int[] flyTextDx;

	public static int[] flyTextDy;

	public static int[] flyTextState;

	public static int[] flyTextColor;

	public static int[] splashX;

	public static int[] splashY;

	public static int[] splashState;

	public static int[] splashF;

	public static int[] splashDir;

	public static Image[] imgSplash;

	public static int cmdBarX;

	public static int cmdBarY;

	public static int cmdBarW;

	public static int hpBarX;

	public static int hpBarY;

	public static int hpBarW;

	public static int mpBarW;

	public static int expBarW;

	public static int lvPosX;

	public static int moneyPosX;

	public static int hpBarH;

	public static int girlHPBarY;

	public static int popupY;

	public static int popupX;

	public static int isborderIndex;

	public static int isselectedRow;

	private static Image imgNolearn;

	public static int indextabTrangbi;

	private int fhorsetrangbi;

	private int indexMember;

	private string[] arrClanInfo;

	private string[] arrClanDongGop;

	public int cmxp;

	public int cmvxp;

	public int cmdxp;

	public int cmxLimp;

	public int cmyLimp;

	public int cmyp;

	public int cmvyp;

	public int cmdyp;

	private int indexTiemNang;

	protected Command cmdGiaoDoMoveOut;

	private Command cmdTradeLock;

	private Command cmdTradeAccept;

	protected Command cmdKhamNgocMoveOut_Ngoc;

	protected Command cmdKhamNgocMoveOut_Item;

	protected Command cmdKhamNgocMoveOut_Stone;

	protected Command cmdUpgradeMoveOut;

	protected Command cmdConvertMoveOut;

	protected Command cmdSplitMoveOut;

	private Command cmdTradeSendMoney;

	private Command cmdTradeMoveOut;

	private Command cmdTradeViewItemInfo;

	private Command cmdTradeSelectItem;

	private Command cmdTradeSelectInBag;

	private Command cmdTradeSelectInList;

	public Command cmdCloseAll;

	private Command cmdEliteShopBuy;

	private Command cmdEliteShopView;

	private Command cmdStoreBuy;

	private Command cmdStoreView;

	private Command cmdStoreLockBuy;

	private Command cmdStoreLockView;

	private Command cmdClanStoreBuy;

	private Command cmdClanStoreView;

	private Command cmdClanContribute;

	private Command cmdStoreFashionBuy;

	private Command cmdStoreFashionView;

	private Command cmdNonNamBuy;

	private Command cmdNonNamView;

	private Command cmdNonNuBuy;

	private Command cmdNonNuView;

	private Command cmdAoNamBuy;

	private Command cmdAoNamView;

	private Command cmdAoNuBuy;

	private Command cmdAoNuView;

	private Command cmdGangTayNamBuy;

	private Command cmdGangTayNamView;

	private Command cmdGangTayNuBuy;

	private Command cmdGangTayNuView;

	public static bool trans;

	private string alertURL;

	private string fnick;

	public static int xstart;

	public static int ystart;

	public static int popupW;

	public static int popupH;

	public static int cmySK;

	public static int cmtoYSK;

	public static int cmdySK;

	public static int cmvySK;

	public static int cmyLimSK;

	public static int columns;

	public static int rows;

	private int totalRowInfo;

	private int ypaintKill;

	private int ylimUp;

	private int ylimDow;

	private int yPaint;

	public int[] color = new int[18]
	{
		0, 0, 0, 0, 600841, 600841, 667658, 667658, 3346944, 3346688,
		4199680, 5052928, 3276851, 3932211, 4587571, 5046280, 6684682, 3359744
	};

	private int[][] colorBorder = new int[5][]
	{
		new int[6] { 18687, 16869, 15052, 13235, 11161, 9344 },
		new int[6] { 45824, 39168, 32768, 26112, 19712, 13056 },
		new int[6] { 16744192, 15037184, 13395456, 11753728, 10046464, 8404992 },
		new int[6] { 13500671, 12058853, 10682572, 9371827, 7995545, 6684800 },
		new int[6] { 16711705, 15007767, 13369364, 11730962, 10027023, 8388621 }
	};

	private int[] size = new int[6] { 2, 1, 1, 1, 1, 1 };

	public static string Name_store;

	public static MyVector vecShop;

	public static int indexEff;

	public static EffectCharPaint effUpok;

	private int yhelp;

	public bool isPaintInfoHelpNotIphone;

	public static int inforX;

	public static int inforY;

	public static int inforW;

	public static int inforH;

	public static int dauGiaItemRectX;
	public static int dauGiaItemRectY;
	public static int dauGiaItemRectW;
	public static int dauGiaItemRectH;
	public static bool isMailItemInfo;
	public static int mailItemRectX;
	public static int mailItemRectY;
	public static int mailItemRectW;
	public static int mailItemRectH;

	public static int phucLoiItemRectX;
	public static int phucLoiItemRectY;
	public static int phucLoiItemRectW;
	public static int phucLoiItemRectH;

	public Command cmdDead = new Command(mResources.DIES[0], 11038);

	protected Command cmdBagUseItem;

	protected Command cmdBagSortItem;

	private Command cmdItemInfoClose;

	protected Command cmdBagThrowItem;

	protected Command cmdBagSplitItem;

	private Command cmdBagViewItemInfo;

	private Command cmdBagSelectItem;

	public static MyVector ItemAutoUse = new MyVector();

	public static long lastimeAutouse = 0;

	public static string svTitle;

	public static string svAction;

	public static int INFO;

	public static int STORE;

	public static int ZONE;

	public static int UPGRADE;

	private int Hitem = 30;

	private int isTranKyNang;

	private bool isTran;

	private int cmY_Old;

	private int cmX_Old;

	private int step;

	private Input2Dlg ipError;

	private string strErrCard = string.Empty;

	private long timeLastBuff;

	public static long lastAutoMove;

	public static int index;

	public static int[] fardistandsX;

	public static int[] fardistandsY;

	public static bool isItemNearMe;

	public static int pointCenterX;

	public static int pointCenterY;

	public static int rangeSearch;

	public short timeLucky_Draw;

	public short percentWin1Lucky_Draw;

	public short numPlayerLucky_Draw;

	public string timeC;

	public string totalMoneyLucky_Draw;

	public string percentWin2Lucky_Draw;

	public string winnerInfoLucky_Draw;

	public string myMoneyLucky_Draw;

	public long timeStart;

	public bool isRefresh;

	public static sbyte typeLucky_Draw;

	private mFont fnt = mFont.tahoma_7b_yellow;

	private sbyte countCaptcha;

	private sbyte[] arrowCaptcha = new sbyte[6] { -1, -1, -1, -1, -1, -1 };

	public sbyte indexThanThu;

	public MyVector clan_thanthu = new MyVector();

	private int xThanThu;

	private int yThanThu;

	private int wThanThu;

	private int hThanThu;

	private int xExpThanThu;

	private int yExpThanThu;

	private int wExpThanThu;

	private int hExpThanThu;

	private int xSelectThanThu;

	private int ySelectThanThu;

	private int wSelectThanThu;

	private int xRecThanThu;

	private int yRecThanThu;

	private int wRecThanThu;

	private int hRecThanThu;

	private int countSendRequests;

	private string strTime = string.Empty;

	public bool hideInterface;

	private int[][] arrNgocKhamEXP = new int[11][]
	{
		new int[2],
		new int[2] { 200, 10 },
		new int[2] { 500, 20 },
		new int[2] { 1000, 50 },
		new int[2] { 2000, 100 },
		new int[2] { 5000, 200 },
		new int[2] { 10000, 500 },
		new int[2] { 20000, 1000 },
		new int[2] { 50000, 2000 },
		new int[2] { 100000, 5000 },
		new int[2] { 100000, 10000 }
	};

	private const int CMD_BIJUU = 500;

	private const sbyte INDEXMENU_BIJUU = 6;

	private const sbyte INDEXMENU_BIJUU_NOPOINT = 0;

	private const sbyte INDEXMENU_BIJUU_POINT = 1;

	private const sbyte INDEXMENU_BIJUU_SKILL = 2;

	private static int indexBijuuMenu;

	public GameScr()
	{
		if (GameCanvas.w == 128 || GameCanvas.h <= 208)
		{
			indexSize = 20;
		}
		initCommand();
		left = menu;
		right = cmdFocus;
		hMiniMap = GameCanvas.h / 5;
		if (hMiniMap > 100)
		{
			hMiniMap = 100;
		}
	}

	static GameScr()
	{
		vMobSoul = new MyVector();
		vClan = new MyVector();
		vParty = new MyVector();
		vPartyRequest = new MyVector();
		vPtMap = new MyVector();
		vFriend = new MyVector();
		vList = new MyVector();
		vFriendWait = new MyVector();
		vEnemies = new MyVector();
		vCharInMap = new MyVector();
		vItemMap = new MyVector();
		vMobAttack = new MyVector();
		vSet = new MyVector();
		vMob = new MyVector();
		vNpc = new MyVector();
		vBuNhin = new MyVector();
		vLanterns = new MyVector();
		indexSize = 28;
		indexTitle = 0;
		indexSelect = 0;
		indexRow = -1;
		indexMenu = 0;
		indexCard = -1;
		scrInfo = new Scroll();
		scrMain = new Scroll();
		gamePad = new GamePad();
		vItemUpGrade = new MyVector();
		isViewClanMemOnline = false;
		isSortClanByPointWeek = false;
		isViewClanInvite = true;
		VecTime = new MyVector();
		titleInputText = string.Empty;
		isPaintRankedList = false;
		isPaintAuctionSale = false;
		isPaintAlert = false;
		isPaintTask = false;
		isPaintTeam = false;
		isPaintClanList = false;
		isPaintFindTeam = false;
		isPaintFriend = false;
		isPaintList = false;
		isPaintEnemies = false;
		isPaintItemInfo = false;
		isPaintSelectSkill = false;
		isPaintInfoMe = false;
		isPaintStore = false;
		isPaintEliteShop = false;
		isPaintNonNam = false;
		isPaintNonNu = false;
		isPaintItemDell = false;
		isPaintNpcList = false;
		isPaintAutoUseConfig = false;
		_lastBagTapIndex = -1;
		_lastBagTapMs = 0L;
		_lastShopTapIndex = -1;
		_lastShopTapMenu = -1;
		_lastShopTapMs = 0L;
		isPaintAoNam = false;
		isPaintAoNu = false;
		isPaintGangTayNam = false;
		isPaintGangTayNu = false;
		isPaintQuanNam = false;
		isPaintQuanNu = false;
		isPaintGiayNam = false;
		isPaintGiayNu = false;
		isPaintLien = false;
		isPaintNhan = false;
		isPaintNgocBoi = false;
		isPaintPhu = false;
		isPaintWeapon = false;
		isPaintStack = false;
		isPaintStackLock = false;
		isPaintGrocery = false;
		isPaintGroceryLock = false;
		isPaintUpGrade = false;
		isPaintConvert = false;
		isPaintUpGradeGold = false;
		isPaintUpPearl = false;
		isPaintBox = false;
		isPaintSplit = false;
		isPaintCharInMap = false;
		isPaintTrade = false;
		isPaintZone = false;
		isPaintAuto = false;
		isPaintClan = false;
		isDauGia = false;
		isPaintPhucLoi = false;
		isPaintTinNhan = false;
		isPaintHoatDong = false;
		isPaintRanking = false;
		isPaintAdminPanel = false;
		isPaintDameLog = false;
		isPaintOfflineAuto = false;
		isPaintOfflineAutoReport = false;
		virtualBoxBalance = 0;
		isRequestMember = false;
		isPaintLuckySpin = false;
		isPaintAuctionBuy = false;
		isPaintLucky_Draw = false;
		isPaintGiaoDo = false;
		coinGotngoc = new int[11]
		{
			0, 5000, 40000, 135000, 320000, 625000, 1080000, 1715000, 2560000, 3645000,
			5000000
		};
		typeViewInfo = 0;
		typeActive = 0;
		vItemTreeFront = new MyVector();
		vItemTreeBehind = new MyVector();
		vItemTreeBetwen = new MyVector();
		tgamePad = new GamePad();
		isTouchKey = (RMS.loadRMSInt("isSoftKey") == 1);
		isUseitemAuto = false;
		isAllmap = false;
		keySkill = new Skill[3];
		onScreenSkill = new Skill[5];
		count = 0;
		deltaY = 20;
		isManualFocus = false;
		pa = 0;
		trans = false;
		popupW = 140;
		popupH = 160;
		columns = 6;
		Name_store = "Shop Online";
		vecShop = new MyVector();
		indexEff = 0;
		svTitle = string.Empty;
		svAction = string.Empty;
		INFO = 0;
		STORE = 1;
		ZONE = 2;
		UPGRADE = 3;
		isItemNearMe = false;
		typeLucky_Draw = 0;
		indexBijuuMenu = 0;
		flyTextX = new int[20];
		flyTextY = new int[20];
		flyTextDx = new int[20];
		flyTextDy = new int[20];
		flyTextState = new int[20];
		flyTextString = new string[20];
		flyTextColor = new int[20];
		for (int i = 0; i < 20; i++)
		{
			flyTextState[i] = -1;
		}
	}

	public static void load_GameScr()
	{
		GameCanvas.backitem = GameCanvas.loadImage("/Big4");
		GameCanvas.imgPlus12 = GameCanvas.loadImage("/plus12");
		imgEggMonters = GameCanvas.loadImage("/trung1");
		imgSelect = GameCanvas.loadImage("/u/select");
		imgMatcho = GameCanvas.loadImage("/hd/mat");
		imgFiremoto = GameCanvas.loadImage("/hd/lua");
		imgEffMob = GameCanvas.loadImage("/eff/g132");
		imgEffMob1 = GameCanvas.loadImage("/eff/g10");
		imgEffMob2 = GameCanvas.loadImage("/eff/g6");
		imgEffMob3 = GameCanvas.loadImage("/eff/g99");
		imgsmokeFollow = GameCanvas.loadImage("/eff/g9");
		imgTf = GameCanvas.loadImage("/hd/tf");
		imgMenu1 = GameCanvas.loadImage("/hd/btnlBig0");
		imgMenu2 = GameCanvas.loadImage("/hd/btnlBig1");
		imgButton = GameCanvas.loadImage("/hd/button");
		imgButton2 = GameCanvas.loadImage("/hd/button2");
		imgHpp = GameCanvas.loadImage("/hd/hpp");
		imgMpp = GameCanvas.loadImage("/hd/mpp");
		imgRight = GameCanvas.loadImage("/hd/right");
		imgRight2 = GameCanvas.loadImage("/hd/right2");
		imgSkill = GameCanvas.loadImage("/hd/skill");
		imgLbtn = GameCanvas.loadImage("/hd/btnl");
		mScreen.cmdW = imgLbtn.getWidth();
		imgLbtnFocus = GameCanvas.loadImage("/hd/btnlf");
		mScreen.cmdW = imgLbtn.getWidth();
		imgArrow = GameCanvas.loadImage("/hd/arrow");
		imgArrow2 = GameCanvas.loadImage("/hd/arrow2");
		imgChat = GameCanvas.loadImage("/hd/chat");
		imgFocus = GameCanvas.loadImage("/hd/focus");
		imgMenu = GameCanvas.loadImage("/hd/menu");
		imgGridPhucLoi = GameCanvas.loadImage("/hd/btn-phucloi");
		imgGridHoatDong = GameCanvas.loadImage("/hd/btn-hoatdong");
		imgGridDauGia = GameCanvas.loadImage("/hd/daugia");
		imgGridInventory = GameCanvas.loadImage("/hd/btn-inventory");
		imgGridLuckyDraw = GameCanvas.loadImage("/hd/btn-luckyDraw");
		imgGridChest = GameCanvas.loadImage("/hd/btn-chest");
		imgButtonChange = GameCanvas.loadImage("/hd/buttonChange");
		imgButtonChangeF = GameCanvas.loadImage("/hd/buttonChangeF");
		imgBtnRanked = GameCanvas.loadImage("/hd/btn-Ranked");
		imgBtnRankedF = GameCanvas.loadImage("/hd/btn-RankedF");
		imgBtnStore2 = GameCanvas.loadImage("/hd/btn-Store2");
		imgBtnStore2F = GameCanvas.loadImage("/hd/btn-Store2F");
		imgBtnAnvil2 = GameCanvas.loadImage("/hd/btn-anvil2");
		imgBtnAnvil2F = GameCanvas.loadImage("/hd/btn-anvil2F");
		imgBtnFriend2 = GameCanvas.loadImage("/hd/btn-Friend2");
		imgBtnFriend2F = GameCanvas.loadImage("/hd/btn-Friend2F");
		imgBtnClan2 = GameCanvas.loadImage("/hd/btn-Clan2");
		imgBtnClan2F = GameCanvas.loadImage("/hd/btn-Clan2F");
		imgTopBar = GameCanvas.loadImage("/hd/topbar");
		imgMapBorder = GameCanvas.loadImage("/hd/mapborder");
		imgAnalog1 = GameCanvas.loadImage("/hd/analog1");
		imgAnalog2 = GameCanvas.loadImage("/hd/analog2");
		imgbtnlmini = GameCanvas.loadImage("/hd/btnl-mini");
		imgbtnlfmini = GameCanvas.loadImage("/hd/btnlf-mini");
		imgInvArrow  = GameCanvas.loadImage("/hd/inv-arrow");
		imgInvArrowF = GameCanvas.loadImage("/hd/inv-arrow-f");
		imgFlagKey = GameCanvas.loadImage("/hd/flag-key");
		imgJump = GameCanvas.loadImage("/hd/btn-jump");
		imgJumpf = GameCanvas.loadImage("/hd/btn-jumpf");
		imgChatMini = GameCanvas.loadImage("/hd/mini");
		sbyte[] array = RMS.loadRMS("dataVersion");
		sbyte[] array2 = RMS.loadRMS("mapVersion");
		sbyte[] array3 = RMS.loadRMS("skillVersion");
		sbyte[] array4 = RMS.loadRMS("itemVersion");
		if (array != null)
		{
			vcData = array[0];
		}
		if (array2 != null)
		{
			vcMap = array2[0];
		}
		if (array3 != null)
		{
			vcSkill = array3[0];
		}
		if (array4 != null)
		{
			vcItem = array4[0];
		}
		TinNhan.imgClose       = GameCanvas.loadImage("/hd/close-btn");
		TinNhan.imgCloseFocus  = GameCanvas.loadImage("/hd/close-btn-f");
		VoiceChat.imgVoice       = GameCanvas.loadImage("/hd/voice");
		VoiceChat.imgVoicef      = GameCanvas.loadImage("/hd/voicef");
		VoiceChat.imgKeyBoard    = GameCanvas.loadImage("/hd/keyboard");
		VoiceChat.imgKeyBoardf   = GameCanvas.loadImage("/hd/keyboard-f");
		for (int i = 0; i < VoiceChat.imgVoiceLevels.Length; i++)
		{
			VoiceChat.imgVoiceLevels[i] = GameCanvas.loadImage("/hd/mic-" + i);
		}
		TinNhan.imgKhungAvatar = GameCanvas.loadImage("/hd/khung");
		TinNhan.imgChatBubble  = GameCanvas.loadImage("/hd/tf_chat_9slice");
	}

	public static long getMaxExp(int level)
	{
		long num = 0L;
		for (int i = 0; i <= level; i++)
		{
			num += exps[i];
		}
		return num;
	}

	public static void resetAllvector()
	{
		vCharInMap.removeAllElements();
		vItemMap.removeAllElements();
		vMobSoul.removeAllElements();
		Effect2.vEffect2.removeAllElements();
		Effect2.vAnimateEffect.removeAllElements();
		Effect2.vEffect2Outside.removeAllElements();
		vMobAttack.removeAllElements();
		vSet.removeAllElements();
		vMob.removeAllElements();
		vNpc.removeAllElements();
		vBuNhin.removeAllElements();
		Char.getMyChar().vMovePoints.removeAllElements();
	}

	public void loadSkillShortcut()
	{
		Service.gI().loadRMS("KSkill");
		Service.gI().loadRMS("OSkill");
		Service.gI().loadRMS("CSkill");
	}

	public void loadSkillShortcutNhanban()
	{
		Service.gI().loadRMS("KSkill");
		Service.gI().loadRMS("OSkill");
		Service.gI().loadRMS("CSkill");
	}

	public void onOSkill(sbyte[] oSkillID)
	{
		onScreenSkill = new Skill[5];
		if (oSkillID == null)
		{
			loadDefaultOnScreenSkill();
			return;
		}
		for (int i = 0; i < oSkillID.Length; i++)
		{
			for (int j = 0; j < Char.getMyChar().vSkillFight.size(); j++)
			{
				Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(j);
				if (skill.template.id == oSkillID[i])
				{
					onScreenSkill[i] = skill;
					break;
				}
			}
		}
	}

	public void onKSkill(sbyte[] kSkillID)
	{
		keySkill = new Skill[3];
		if (kSkillID == null)
		{
			loadDefaultKeySkill();
			return;
		}
		for (int i = 0; i < kSkillID.Length; i++)
		{
			for (int j = 0; j < Char.getMyChar().vSkillFight.size(); j++)
			{
				Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(j);
				if (skill.template.id == kSkillID[i])
				{
					keySkill[i] = skill;
					break;
				}
			}
		}
	}

	public void onCSkill(sbyte[] cSkillID)
	{
		if (cSkillID == null || cSkillID.Length == 0)
		{
			if (Char.getMyChar().vSkillFight.size() > 0)
			{
				Char.getMyChar().myskill = (Skill)Char.getMyChar().vSkillFight.elementAt(0);
			}
		}
		else
		{
			for (int i = 0; i < Char.getMyChar().vSkillFight.size(); i++)
			{
				Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
				if (skill.template.id == cSkillID[0])
				{
					Char.getMyChar().myskill = skill;
					Char.getMyChar().lastNormalSkill = skill;
					break;
				}
			}
		}
		if (Char.getMyChar().myskill != null)
		{
			// Service.gI().selectSkill(Char.getMyChar().myskill.template.id);
			saveRMSCurrentSkill(Char.getMyChar().myskill.template.id);
		}
	}

	private void loadDefaultOnScreenSkill()
	{
		Out.println("LOAD DEFAULT ONSCREEN SKILL");
		for (int i = 0; i < onScreenSkill.Length && i < Char.getMyChar().vSkillFight.size(); i++)
		{
			Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
			onScreenSkill[i] = skill;
		}
		saveOnScreenSkillToRMS();
	}

	private void loadDefaultKeySkill()
	{
		Out.println("LOAD DEFAULT KEY SKILL");
		for (int i = 0; i < keySkill.Length && i < Char.getMyChar().vSkillFight.size(); i++)
		{
			Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
			keySkill[i] = skill;
		}
		saveKeySkillToRMS();
	}

	protected void doSetOnScreenSkill(SkillTemplate skillTemplate)
	{
		if (skillTemplate == null)
		{
			return;
		}
		Skill skill = Char.getMyChar().getSkill(skillTemplate);
		if (skill == null)
		{
			return;
		}
		MyVector myVector = new MyVector();
		for (int i = 0; i < 5; i++)
		{
			bool flag = false;
			if (onScreenSkill[i] == null)
			{
				flag = true;
			}
			myVector.addElement(new Command(p: new object[2]
			{
				skill,
				i + string.Empty
			}, caption: mResources.CELLS + " " + (i + 1), action: 11120));
			if (flag)
			{
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private Member curMemberSelected()
	{
		return (Member)vClan.elementAt(indexRow);
	}

	protected void doSetKeySkill(SkillTemplate skillTemplate)
	{
		if (skillTemplate == null)
		{
			return;
		}
		Skill skill = Char.getMyChar().getSkill(skillTemplate);
		if (skill == null)
		{
			return;
		}
		string[] array = ((!TField.isQwerty) ? mResources.KEY_T9 : mResources.KEY_QWERTY);
		MyVector myVector = new MyVector();
		for (int i = 0; i < 3; i++)
		{
			myVector.addElement(new Command(p: new object[2]
			{
				skill,
				i + string.Empty
			}, caption: array[i], action: 11121));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	protected void doMenusynthesis()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SYNTHESIS[0], 110002));
		myVector.addElement(new Command(mResources.SYNTHESIS[1], 1100032));
		myVector.addElement(new Command(mResources.SYNTHESIS[2], 1100033));
		myVector.addElement(new Command(mResources.Lucky_draw, 1100034));
		myVector.addElement(new Command("Đao Cung Tiêu Kiếm", 1100035));
		myVector.addElement(new Command(mResources.CONFIG, LoginScr.mgI(), 1006, null));
		GameCanvas.menu.startAt(myVector, 3);
	}

	protected void saveOnScreenSkillToRMS()
	{
		sbyte[] array = new sbyte[onScreenSkill.Length];
		for (int i = 0; i < onScreenSkill.Length; i++)
		{
			if (onScreenSkill[i] == null)
			{
				array[i] = -1;
			}
			else
			{
				array[i] = onScreenSkill[i].template.id;
			}
		}
		if (Char.getMyChar().isHumanz())
		{
			Service.gI().saveRms("OSkill", array, 0);
		}
		else
		{
			Service.gI().saveRms("OSkill", array, 1);
		}
	}

	protected void saveKeySkillToRMS()
	{
		sbyte[] array = new sbyte[keySkill.Length];
		for (int i = 0; i < keySkill.Length; i++)
		{
			if (keySkill[i] == null)
			{
				array[i] = -1;
			}
			else
			{
				array[i] = keySkill[i].template.id;
			}
		}
		if (Char.getMyChar().isHumanz())
		{
			Service.gI().saveRms("KSkill", array, 0);
		}
		else
		{
			Service.gI().saveRms("KSkill", array, 1);
		}
	}

	protected void saveRMSCurrentSkill(sbyte id)
	{
	}

	public void addSkillShortcut(Skill skill)
	{
		if (skill.template.type == 0)
		{
			return;
		}
		Out.println("ADD SKILL SHORTCUT TO SKILL " + skill.template.id);
		for (int i = 0; i < onScreenSkill.Length; i++)
		{
			if (onScreenSkill[i] == null)
			{
				onScreenSkill[i] = skill;
				break;
			}
		}
		for (int j = 0; j < keySkill.Length; j++)
		{
			if (keySkill[j] == null)
			{
				keySkill[j] = skill;
				break;
			}
		}
		if (Char.getMyChar().myskill == null)
		{
			Char.getMyChar().myskill = skill;
		}
		saveKeySkillToRMS();
		saveOnScreenSkillToRMS();
	}

	public void createConfirm(string[] menu, Npc npc)
	{
		resetButton();
		isLockKey = true;
		left = new Command(menu[0], 130011, npc);
		right = new Command(menu[1], 130012, npc);
	}

	public void createMenu(string[] menu, Npc npc)
	{
		MyVector myVector = new MyVector();
		for (int i = 0; i < menu.Length; i++)
		{
			myVector.addElement(new Command(menu[i], 11057, npc));
		}
		GameCanvas.menu.startAt(myVector, 2);
	}

	public void doBag()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 0;
		doMiniMenuInforMe();
	}

	public void doskill()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 1;
		doMiniMenuInforMe();
	}

	public void doTiemnangMe()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 2;
		doMiniMenuInforMe();
	}

	public void doInfo()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 3;
		doMiniMenuInforMe();
	}

	public void doTrangbi()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 4;
		doMiniMenuInforMe();
	}

	public void doThucuoi()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 5;
		doMiniMenuInforMe();
	}

	public void doBiJuu()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 6;
		indexBijuuMenu = 0;
		doMiniMenuInforMe();
	}

	public void doBiJuu_Point()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 6;
		indexBijuuMenu = 1;
		doMiniMenuInforMe();
	}

	public void doBiJuu_Skill()
	{
		currentCharViewInfo = Char.getMyChar();
		indexMenu = 6;
		indexBijuuMenu = 2;
		doMiniMenuInforMe();
	}

	public void readPart()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_part"));
			int num = dataInputStream.readShort();
			parts = new Part[num];
			for (int i = 0; i < num; i++)
			{
				int type = dataInputStream.readByte();
				parts[i] = new Part(type);
				for (int j = 0; j < parts[i].pi.Length; j++)
				{
					parts[i].pi[j] = new PartImage();
					parts[i].pi[j].id = dataInputStream.readShort();
					parts[i].pi[j].dx = dataInputStream.readByte();
					parts[i].pi[j].dy = dataInputStream.readByte();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(" loi doc part ");
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void readEfect()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_effect"));
			int num = dataInputStream.readShort();
			efs = new EffectCharPaint[num];
			for (int i = 0; i < num; i++)
			{
				efs[i] = new EffectCharPaint();
				efs[i].idEf = dataInputStream.readShort();
				efs[i].arrEfInfo = new EffectInfoPaint[dataInputStream.readByte()];
				for (int j = 0; j < efs[i].arrEfInfo.Length; j++)
				{
					efs[i].arrEfInfo[j] = new EffectInfoPaint();
					efs[i].arrEfInfo[j].idImg = dataInputStream.readShort();
					efs[i].arrEfInfo[j].dx = dataInputStream.readByte();
					efs[i].arrEfInfo[j].dy = dataInputStream.readByte();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println("loi doc eff");
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void readArrow()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_arrow"));
			int num = dataInputStream.readShort();
			arrs = new Arrowpaint[num];
			for (int i = 0; i < num; i++)
			{
				arrs[i] = new Arrowpaint();
				arrs[i].id = dataInputStream.readShort();
				arrs[i].imgId[0] = dataInputStream.readShort();
				arrs[i].imgId[1] = dataInputStream.readShort();
				arrs[i].imgId[2] = dataInputStream.readShort();
			}
		}
		catch (Exception ex)
		{
			Out.println(" loi doc arr");
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void readSkill()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_skill"));
			int num = dataInputStream.readShort();
			int num2 = 0;
			for (int i = 0; i < nClasss.Length; i++)
			{
				num2 += nClasss[i].skillTemplates.Length;
			}
			sks = new SkillPaint[num2];
			for (int j = 0; j < num; j++)
			{
				short num3 = dataInputStream.readShort();
				sks[num3] = new SkillPaint();
				sks[num3].id = num3;
				sks[num3].effId = dataInputStream.readShort();
				sks[num3].numEff = dataInputStream.readByte();
				sks[num3].skillStand = new SkillInfoPaint[dataInputStream.readByte()];
				for (int k = 0; k < sks[num3].skillStand.Length; k++)
				{
					sks[num3].skillStand[k] = new SkillInfoPaint();
					sks[num3].skillStand[k].status = dataInputStream.readByte();
					sks[num3].skillStand[k].effS0Id = dataInputStream.readShort();
					sks[num3].skillStand[k].e0dx = dataInputStream.readShort();
					sks[num3].skillStand[k].e0dy = dataInputStream.readShort();
					sks[num3].skillStand[k].effS1Id = dataInputStream.readShort();
					sks[num3].skillStand[k].e1dx = dataInputStream.readShort();
					sks[num3].skillStand[k].e1dy = dataInputStream.readShort();
					sks[num3].skillStand[k].effS2Id = dataInputStream.readShort();
					sks[num3].skillStand[k].e2dx = dataInputStream.readShort();
					sks[num3].skillStand[k].e2dy = dataInputStream.readShort();
					sks[num3].skillStand[k].arrowId = dataInputStream.readShort();
					sks[num3].skillStand[k].adx = dataInputStream.readShort();
					sks[num3].skillStand[k].ady = dataInputStream.readShort();
				}
				sks[num3].skillfly = new SkillInfoPaint[dataInputStream.readByte()];
				for (int l = 0; l < sks[num3].skillfly.Length; l++)
				{
					sks[num3].skillfly[l] = new SkillInfoPaint();
					sks[num3].skillfly[l].status = dataInputStream.readByte();
					sks[num3].skillfly[l].effS0Id = dataInputStream.readShort();
					sks[num3].skillfly[l].e0dx = dataInputStream.readShort();
					sks[num3].skillfly[l].e0dy = dataInputStream.readShort();
					sks[num3].skillfly[l].effS1Id = dataInputStream.readShort();
					sks[num3].skillfly[l].e1dx = dataInputStream.readShort();
					sks[num3].skillfly[l].e1dy = dataInputStream.readShort();
					sks[num3].skillfly[l].effS2Id = dataInputStream.readShort();
					sks[num3].skillfly[l].e2dx = dataInputStream.readShort();
					sks[num3].skillfly[l].e2dy = dataInputStream.readShort();
					sks[num3].skillfly[l].arrowId = dataInputStream.readShort();
					sks[num3].skillfly[l].adx = dataInputStream.readShort();
					sks[num3].skillfly[l].ady = dataInputStream.readShort();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public static long[] getLevelExp(long exp)
	{
		long num = exp;
		int num2 = 0;
		for (num2 = 0; num2 < exps.Length && num >= exps[num2]; num2++)
		{
			num -= exps[num2];
		}
		return new long[2] { num2, num };
	}

	public static void setLevel_Exp(long exp, bool value)
	{
		long[] levelExp = getLevelExp(exp);
		if (value)
		{
			Char.getMyChar().clevel = (int)levelExp[0];
		}
		Char.getMyChar().cExpR = levelExp[1];
	}

	public static GameScr gI()
	{
		if (instance == null)
		{
			instance = new GameScr();
		}
		return instance;
	}

	public static void clearGameScr()
	{
		instance = null;
		arrItemUpPeal = (arrItemUpGrade = (arrItemSplit = (arrItemTradeMe = (arrItemTradeOrder = null))));
		itemUpGrade = (itemSplit = null);
	}

	public void loadGameScr()
	{
		loadSplash();
		loadCmdBar();
		Res.init();
	}

	private void initCommand()
	{
		cmdBijuuAddPoint = new Command(mResources.ADD, 5043);
		cmdBijuuSkillUp = new Command(mResources.ADD, 5053);
		cmdAddFriend = new Command(mResources.ACCEPT, 11002);
		cmdSkillUp = new Command(mResources.ADD, 11003);
		cmdGangTayNuView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11004);
		cmdGangTayNuBuy = new Command(mResources.BUY, 11005);
		cmdPotentialAdd = new Command(mResources.ADD, 11006);
		cmdGangTayNamView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11007);
		cmdGangTayNamBuy = new Command(mResources.BUY, 11008);
		cmdAoNuView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11009);
		cmdAoNuBuy = new Command(mResources.BUY, 11010);
		cmdAoNamView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11011);
		cmdAoNamBuy = new Command(mResources.BUY, 11012);
		cmdNonNuView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11013);
		cmdNonNuBuy = new Command(mResources.BUY, 11014);
		cmdNonNamView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11015);
		cmdNonNamBuy = new Command(mResources.BUY, 11016);
		cmdStoreFashionView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 13001);
		cmdStoreLockBuy = new Command(mResources.BUY, 11018);
		cmdStoreFashionBuy = new Command(mResources.BUY, 13002);
		cmdStoreView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11019);
		cmdStoreBuy = new Command(mResources.BUY, 11020);
		cmdEliteShopBuy = new Command(mResources.BUY, 14022);
		cmdEliteShopView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14023);
		cmdClanStoreView = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14018);
		cmdClanStoreBuy = new Command(mResources.BUY, 14019);
		cmdClanContribute = new Command(mResources.CLAN_MENU[3], 14010);
		cmdCloseAll = new Command(mResources.CLOSE, 11021);
		cmdBagSelectItem = new Command(mResources.SELECT, 11022);
		cmdBagViewItemInfo = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11023);
		cmdBagThrowItem = new Command(mResources.THROW, 11024);
		cmdBagSplitItem = new Command(mResources.SPLIT, 110244);
		cmdItemInfoClose = new Command(mResources.CLOSE, 11025);
		cmdBagUseItem = new Command(mResources.USE, 11026);
		cmdBagSortItem = new Command(mResources.SORT, 110221);
		cmdTradeSelectInList = new Command(mResources.SELECT, 11027);
		cmdTradeSelectInBag = new Command(mResources.SELECT, 11028);
		cmdTradeSelectItem = new Command(mResources.SELECT, 11029);
		cmdTradeViewItemInfo = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11030);
		cmdback = new Command(mResources.BACK, 11021);
		menu = new Command(mResources.MENU, 11000);
		cmdFocus = new Command(string.Empty, 11001);
		cmdTradeLock = new Command(mResources.LOCK1, 11032);
		cmdTradeAccept = new Command(mResources.ACCEPT, 11033);
		cmdUpgradeMoveOut = new Command(mResources.MOVEOUT, 11034);
		cmdConvertMoveOut = new Command(mResources.MOVEOUT, 14014);
		cmdSplitMoveOut = new Command(mResources.MOVEOUT, 11035);
		cmdTradeSendMoney = new Command(mResources.SENDMONEY, 11036);
		cmdTradeMoveOut = new Command(mResources.MOVEOUT, 11037);
		cmdKhamNgocMoveOut_Ngoc = new Command(mResources.MOVEOUT, 339);
		cmdKhamNgocMoveOut_Item = new Command(mResources.MOVEOUT, 340);
		cmdKhamNgocMoveOut_Stone = new Command(mResources.MOVEOUT, 343);
		cmdGiaoDoMoveOut = new Command(mResources.MOVEOUT, 402);
		cmd240 = new Command("240", 110381);
		cmd360 = new Command("360", 1103911);
		cmdallmap = new Command("Toàn Map", 110401);
		cmdTrangbi2 = new Command(mResources.tbi2, 2003);
		cmdTrangbi2.setpos(GameCanvas.getVisibleWidth() / 2 - mScreen.cmdW / 2, GameCanvas.getCmdBarY());
		menu.img = imgMenu;
		
	}

	protected void doCloseItemInfo()
	{
		if (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.w < 320) || (isPaintInfoMe && indexMenu > 0) || (isPaintClan && indexMenu == 0))
		{
			isPaintItemInfo = false;
		}
		isViewNext = false;
		if (isPaintUI())
		{
			updateCommandForUI();
			right = cmdCloseAll;
		}
		else
		{
			setLCR();
		}
	}

	public void doUpPotential()
	{
		if ((indexTitle > 0 && indexTitle <= 4) || GameCanvas.isTouch)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdPotentialAdd, TField.INPUT_TYPE_NUMERIC);
		}
	}

	public void doUpSkill()
	{
		if (indexTitle > 0 && indexTitle <= 4)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdSkillUp, TField.INPUT_TYPE_NUMERIC);
		}
	}

	public void doAddFriend()
	{
		if (isPaintFriend)
		{
			GameCanvas.inputDlg.show(mResources.BE_FRIEND_WITH, cmdAddFriend, TField.INPUT_TYPE_ANY);
		}
	}

	public const int FRAME_S_W = 230;
	public const int FRAME_S_H = 145;
	public const int FRAME_M_W = 200;
	public const int FRAME_M_H = 210;
	public const int FRAME_L_W = 355;
	public const int FRAME_L_H = 215;
	public const int FRAME_XL_W = 430;
	public const int FRAME_XL_H = 230;

	private void ensureMountSlotCoords()
	{
		if (xMounts == null || xMounts.Length < 5)
		{
			xMounts = new int[5];
		}
		if (yMounts == null || yMounts.Length < 5)
		{
			yMounts = new int[5];
		}
		xstart = popupX + 5;
		ystart = popupY + 35;
		xMounts[0] = xstart + 5;
		yMounts[0] = ystart + 35;
		xMounts[1] = xstart + 5;
		yMounts[1] = ystart + 70;
		xMounts[2] = xstart + 131;
		yMounts[2] = ystart + 35;
		xMounts[3] = xstart + 131;
		yMounts[3] = ystart + 70;
		xMounts[4] = xMounts[0] + indexSize + 7;
		yMounts[4] = yMounts[0] - 5;
	}

	public void doMiniMenuInforMe()
	{
		isPaintInfoMe = true;
		// Khung L chuẩn OCD: 355 x 215 px cho toàn bộ Hành trang, Trang bị, Kỹ năng, Tiềm năng, Thông tin, Thú cưỡi, Vĩ thú
		setPopupSize(FRAME_L_W, FRAME_L_H);
		setLCR();
		if (indexMenu == 3 && currentCharViewInfo.charID == Char.getMyChar().charID)
		{
			Service.gI().viewInfo(currentCharViewInfo.cName);
		}
		if (indexMenu == 5 || indexMenu == 6)
		{
			ensureMountSlotCoords();
		}
		if (indexMenu == 6 && indexBijuuMenu == 0 && currentCharViewInfo != null
			&& currentCharViewInfo.arrItemViThu != null && currentCharViewInfo.arrItemViThu.Length > 4
			&& currentCharViewInfo.arrItemViThu[4] != null && GameCanvas.isTouchControlLargeScreen)
		{
			indexTitle = 1;
			indexSelect = 4;
			setLCR();
			updateItemInfo(51, currentCharViewInfo.arrItemViThu[4]);
		}
		right = new Command(mResources.BACK, 11060);
	}

	protected void doMenuInforMe()
	{
		scrMain.clear();
		scrInfo.clear();
		isViewNext = false;
		cmdBag = new Command(mResources.MENUME[0], 1100011);
		cmdSkill = new Command(mResources.MENUME[1], 1100012);
		cmdTiemnang = new Command(mResources.MENUME[2], 1100013);
		cmdInfo = new Command(mResources.MENUME[3], 1100014);
		cmdtrangbi = new Command(mResources.MENUME[4], 1100015);
		cmdBijuu = new Command(mResources.MENUME[6], 1100017);
		MyVector myVector = new MyVector();
		myVector.addElement(cmdBag);
		myVector.addElement(cmdSkill);
		myVector.addElement(cmdInfo);
		myVector.addElement(cmdtrangbi);
		myVector.addElement(new Command(mResources.MENUME[5], 1100016));
		myVector.addElement(cmdBijuu);
		GameCanvas.menu.startAt(myVector, 2);
	}

	protected void actMenu()
	{
		Command o = new Command(mResources.MENUGAMESCR[1], 110001);
		Command command = new Command(mResources.MENUGAMESCR[2], 110002);
		Command o2 = new Command(mResources.MENUGAMESCR[3], 110003);
		Command o3 = new Command(mResources.MENUGAMESCR[4], 110004);
		Command command2 = new Command(mResources.MENUGAMESCR[0], 110005);
		Command o4 = new Command(mResources.MENUGAMESCR[6], 110006);
		Command command3 = new Command(mResources.MENUGAMESCR[7], 110007);
		Command command4 = new Command(mResources.MENUGAMESCR[8], 110008);
		Command command5 = new Command(mResources.MENUGAMESCR[9], 110009);
		Command command6 = new Command(mResources.MENUGAMESCR[10], 110010);
		Command command7 = new Command(mResources.MENUGAMESCR[11], 110011);
		Command command8 = new Command(mResources.MENUGAMESCR[12], 110012);
		Command command9 = new Command(mResources.MENUGAMESCR[13], 110013);
		Command command10 = new Command(mResources.MENUGAMESCR[14], 110014);
		Command command11 = new Command(mResources.MENUGAMESCR[15], 110015);
		Command command12 = new Command(mResources.MENUGAMESCR[16], 110016);
		Command command13 = new Command(mResources.MENUGAMESCR[17], 110017);
	
        Command o6 = new Command("Tự sát", 110023);
		Command o7 = new Command("Khu vực", 110024);
		Command o9 = new Command(mResources.MENUGAMESCR[18], 110018);
        Command o10 = new Command("Xác thực tài khoản", 1100181);
		MyVector myVector = new MyVector();
		if (Char.getMyChar().clevel >= 3 && SelectServerScr.isVirtualAcc())
		{
			myVector.addElement(o10);
		}
		myVector.addElement(o);
		myVector.addElement(o2);
		myVector.addElement(o4);
		myVector.addElement(o9);
		myVector.addElement(o7);
		myVector.addElement(o6);
		myVector.addElement(o3);
		GameCanvas.menu.startAt(myVector, 3);
	}

	public void doShowTaskUI()
	{
		resetButton();
		isPaintTask = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		left = new Command(mResources.MENUGAMESCR[2], 110002);
		center = new Command(mResources.CHANGE, 110019);
	}

	public void doShowFindTeamUI()
	{
		resetButton();
		isPaintFindTeam = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		Service.gI().openFindParty();
		refreshFindTeam();
	}

	public void doShowCharInMap()
	{
		resetButton();
		if (cLastFocusID > 0)
		{
			int fIdx = getFilteredCharIndex(cLastFocusID);
			indexRow = (fIdx >= 0) ? fIdx : 0;
		}
		else
		{
			indexRow = 0;
			cLastFocusID = -1;
		}
		isPaintCharInMap = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
	}

	public void doShowTeamUI()
	{
		resetButton();
		isPaintTeam = true;
		isLockKey = true;
		teamTabIndex = 0;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
		refreshTeam();
	}

	public void doShowRankedListUI()
	{
		resetButton();
		isPaintRankedList = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		left = (center = null);
		indexRow = 0;
	}

	public void doShowListUI()
	{
		resetButton();
		isPaintList = true;
		isLockKey = true;
		setPopupSize(FRAME_M_W, FRAME_M_H);
		right = cmdCloseAll;
		left = (center = null);
		indexRow = 0;
	}

	public void doShowFriendUI()
	{
		resetButton();
		isPaintFriend = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
		left = new Command(mResources.LIST, 11044);
		center = null;
		indexRow = 0;
		Service.gI().requestFriend();
	}

	public void doShowEnemiesUI()
	{
		resetButton();
		isPaintEnemies = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
		left = new Command(mResources.LIST, 14017);
		center = null;
		indexRow = 0;
		Service.gI().requestEnemies();
	}

	public void refreshFindTeam()
	{
		if (!isPaintFindTeam)
		{
			return;
		}
		left = (center = null);
		left = new Command(mResources.MENU, 11045);
		if (vPtMap.size() > 0 && indexRow >= 0 && indexRow < vPtMap.size())
		{
			Party party = (Party)vPtMap.elementAt(indexRow);
			if (party != null && !Char.getMyChar().cName.Equals(party.name))
			{
				center = new Command(mResources.SELECT, 11046);
			}
		}
	}

	public void refreshTeam()
	{
		if (!isPaintTeam)
		{
			return;
		}
		left = (center = null);
		indexRow = 0;
		if (teamTabIndex == 1)
		{
			setPartyRequestCommand();
			return;
		}
		if (vParty.size() == 0)
		{
			center = null;
			left = new Command(mResources.MENU, 11047);
			return;
		}
		Party party = (Party)vParty.firstElement();
		if (party.charId == Char.getMyChar().charID)
		{
			left = new Command(mResources.TEAMLEADER, 11070, party);
		}
		else
		{
			left = new Command(mResources.OUT_TEAM, 11071);
		}
	}

	public static void addPartyRequest(Party request)
	{
		if (request == null || request.name == null || request.name.Equals(string.Empty))
		{
			return;
		}
		if (tryAutoAcceptPartyRequest(request))
		{
			removePartyRequest(request.name);
			return;
		}
		for (int i = 0; i < vPartyRequest.size(); i++)
		{
			Party party = (Party)vPartyRequest.elementAt(i);
			if (party != null && party.name.Equals(request.name))
			{
				vPartyRequest.setElementAt(request, i);
				return;
			}
		}
		vPartyRequest.addElement(request);
		while (vPartyRequest.size() > 20)
		{
			vPartyRequest.removeElementAt(0);
		}
	}

	public static void addPartyRequest(string name)
	{
		Party request = new Party((sbyte)-1, 0, name, 0);
		addPartyRequest(request);
	}

	public static void removePartyRequest(string name)
	{
		if (name == null)
		{
			return;
		}
		for (int i = 0; i < vPartyRequest.size(); i++)
		{
			Party party = (Party)vPartyRequest.elementAt(i);
			if (party != null && party.name.Equals(name))
			{
				vPartyRequest.removeElementAt(i);
				break;
			}
		}
	}

	private static bool isMyPartyLeader()
	{
		Char me = Char.getMyChar();
		return me != null && (vParty.size() == 0 || ((Party)vParty.elementAt(0)).charId == me.charID);
	}

	private static bool tryAutoAcceptPartyRequest(Party request)
	{
		if (!isAutoAcceptPartyRequest || request == null || !isMyPartyLeader())
		{
			return false;
		}
		Char c = findCharInMap(request.name);
		int classId = request.classId;
		if (classId < 0 && c != null && c.nClass != null)
		{
			classId = c.nClass.classId;
		}
		if (autoAcceptPartyClass >= 0 && classId != autoAcceptPartyClass)
		{
			return false;
		}
		int level = request.level;
		if (level <= 0 && c != null)
		{
			level = c.clevel;
		}
		if (level <= 0)
		{
			level = autoAcceptPartyMinLevel;
		}
		if (level < autoAcceptPartyMinLevel || level > autoAcceptPartyMaxLevel)
		{
			return false;
		}
		if (autoAcceptPartySameClan)
		{
			Char me = Char.getMyChar();
			string clanName = request.clanName;
			if ((clanName == null || clanName.Equals(string.Empty)) && c != null)
			{
				clanName = c.cClanName;
			}
			if (me == null || me.cClanName == null || me.cClanName.Equals(string.Empty) || clanName == null || !clanName.Equals(me.cClanName))
			{
				return false;
			}
		}
		Service.gI().acceptPleaseParty(request.name);
		return true;
	}

	private static void autoAcceptPendingPartyRequests()
	{
		for (int i = vPartyRequest.size() - 1; i >= 0; i--)
		{
			Party request = (Party)vPartyRequest.elementAt(i);
			if (tryAutoAcceptPartyRequest(request))
			{
				vPartyRequest.removeElementAt(i);
			}
		}
	}

	public override void switchToMe()
	{
		LoadAutoSettings();
		SyncOnlineLootFilterToServer();
		TileMap.loadMusicBackground();
        Session_ME.isRelogin = false;
        Session_ME.huyLock();
		base.switchToMe();
		Handle.SwitchToMe();
	}

	protected void doShowMap()
	{
		if (TileMap.typeMap != TileMap.MAP_DAUTRUONG)
		{
			MapScr.gI().switchToMe();
		}
	}

	public void openUIZone(Message message)
	{
		try
		{
			sbyte b = message.reader().readByte();
			if (b > 0)
			{
				zones = new int[b];
				pts = new int[zones.Length];
				for (int i = 0; i < zones.Length; i++)
				{
					zones[i] = message.reader().readByte();
					pts[i] = message.reader().readByte();
				}
				bool manualZoneUi = TabFarmManualZoneUi();
				if (manualZoneUi && TabFarmActive()) wFarm.ManualOverride();
				if (!Clock.isAutoZoneRequest && (manualZoneUi || global::System.Threading.Volatile.Read(ref wFarmStopRequested) != 0 || !wFarm.AcceptZones(zones)))
				{
					// Only the native/manual result owns the native waiting overlay.
					InfoDlg.hide();
					isPaintZone = true;
					indexSelect = TileMap.zoneID;
					setPopupSize(FRAME_M_W, FRAME_M_H);
					left = new Command(mResources.SELECT, 11067);
					center = new Command(string.Empty, 11067);
					right = cmdCloseAll;
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void openUITrade()
	{
		try
		{
			resetButton();
			tradeItemName = string.Empty;
			typeTrade = (typeTradeOrder = 0);
			coinTrade = (coinTradeOrder = 0L);
			isPaintTrade = true;
			arrItemTradeMe = new Item[12];
			arrItemTradeOrder = new Item[12];
			indexMenu = 0;
			setPopupSize(FRAME_L_W, FRAME_L_H);
			right = cmdCloseAll;
		}
		catch (Exception ex)
		{
			Out.println(ex.ToString() + " loi tai ham openUITrade");
		}
	}

	public static void loadCamera(bool fullScreen)
	{
		gW = GameCanvas.w;
		if (!GameCanvas.isTouch || (GameCanvas.isTouch && !GameCanvas.isTouchControl))
		{
			cmdBarH = 36;
			if (GameCanvas.isTouch)
			{
				cmdBarH += 3;
			}
		}
		else
		{
			cmdBarH = 8;
		}
		gH = GameCanvas.h - cmdBarH - 20;
		if (fullScreen)
		{
			gH = GameCanvas.h;
		}
		if (GameCanvas.isTouch && GameCanvas.isTouchControl && !FeaturePanel.isShow)
		{
			gH = GameCanvas.h;
		}
		if (GameCanvas.h == 160)
		{
			gH = 150;
		}
		cmdBarW = gW;
		if (GameCanvas.w > 176)
		{
			cmdBarW -= 50;
		}
		cmdBarX = 0;
		cmdBarY = GameCanvas.h - Paint.hTab - cmdBarH;
		girlHPBarY = 0;
		csPadMaxH = GameCanvas.h / 6;
		if (csPadMaxH < 48)
		{
			csPadMaxH = 48;
		}
		gW2 = gW >> 1;
		gH2 = gH >> 1;
		gW3 = gW / 3;
		gH3 = gH / 3;
		gW23 = 2 * gW / 3;
		gH23 = 2 * gH / 3;
		gW34 = 3 * gW / 4;
		gH34 = 3 * gH / 4;
		gW6 = gW / 6;
		gH6 = gH / 6;
		gssw = gW / TileMap.size + 2;
		gssh = gH / TileMap.size + 2;
		if (gW % 24 != 0)
		{
			gssw++;
		}
		cmxLim = (TileMap.tmw - 1) * TileMap.size - gW;
		cmyLim = (TileMap.tmh - 1) * TileMap.size - gH;
		if (GameCanvas.isTouch && GameCanvas.isTouchControl)
		{
			cmyLim += 60;
		}
		cmx = (cmtoX = Char.getMyChar().cx - gW2);
		cmy = (cmtoY = Char.getMyChar().cy - gH23);
		if (cmx < 24)
		{
			cmx = 24;
		}
		if (cmx > cmxLim)
		{
			cmx = cmxLim;
		}
		if (cmy < 0)
		{
			cmy = 0;
		}
		if (cmy > cmyLim)
		{
			cmy = cmyLim;
		}
		gssx = cmx / TileMap.size - 1;
		if (gssx < 0)
		{
			gssx = 0;
		}
		gssy = cmy / TileMap.size;
		gssxe = gssx + gssw;
		gssye = gssy + gssh;
		if (gssy < 0)
		{
			gssy = 0;
		}
		if (gssye > TileMap.tmh - 1)
		{
			gssye = TileMap.tmh - 1;
		}
		TileMap.countx = (gssxe - gssx) * 4;
		if (TileMap.countx > TileMap.tmw)
		{
			TileMap.countx = TileMap.tmw;
		}
		TileMap.county = (gssye - gssy) * 4;
		if (TileMap.county > TileMap.tmh)
		{
			TileMap.county = TileMap.tmh;
		}
		TileMap.gssx = (Char.getMyChar().cx - 2 * gW) / TileMap.size;
		if (TileMap.gssx < 0)
		{
			TileMap.gssx = 0;
		}
		TileMap.gssxe = TileMap.gssx + TileMap.countx;
		if (TileMap.gssxe > TileMap.tmw)
		{
			TileMap.gssxe = TileMap.tmw;
		}
		TileMap.gssy = (Char.getMyChar().cy - 2 * gH) / TileMap.size;
		if (TileMap.gssy < 0)
		{
			TileMap.gssy = 0;
		}
		TileMap.gssye = TileMap.gssy + TileMap.county;
		if (TileMap.gssye > TileMap.tmh)
		{
			TileMap.gssye = TileMap.tmh;
		}
		ChatTextField.gI().parentScreen = instance;
		ChatTextField.gI().tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
		if (!GameCanvas.isTouch || (GameCanvas.isTouch && !GameCanvas.isTouchControl))
		{
			TileMap.setPosMiniMap(GameCanvas.w - 51, cmdBarY - 4, 50, 40);
		}
		else
		{
			TileMap.setPosMiniMap(GameCanvas.w - 60, 0, 60, 42);
		}
		int baseBottomY = GameCanvas.getBottomSafeBaselineY();
		int lift = (gH - 36) - (baseBottomY - 32);
		if (lift < 0) lift = 0;
		yTouchBar = gH - 88 - lift;
		int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
		getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
		xC = topCxChat - 17;
		yC = topCy - 17;
		xL = System.Math.Max(12, GameCanvas.getSafeLeftPad());
		yL = gH - 42 - lift;
		xR = xL + 68;
		yR = gH - 42 - lift;
		xU = xL + 34;
		yU = gH - 78 - lift;
		xF = gW - 60;
		yF = gH - 58 - lift;
		xHP = gW - 148;
		yHP = gH - 72 - lift;
		xMP = gW - 140;
		yMP = baseBottomY - 32;
		xTG = gW - 38;
		yTG = gH - 133 - lift;

		xS = new int[onScreenSkill.Length];
		yS = new int[onScreenSkill.Length];
		if (GameCanvas.isTouch)
		{
			if (GameCanvas.isTouchControlSmallScreen)
			{
				xSkill = 2;
				ySkill = 55;
				padSkill = 5;
				for (int i = 0; i < xS.Length; i++)
				{
					xS[i] = i * (34 + padSkill);
					yS[i] = ySkill;
				}
				return;
			}
			xSkill = 0;
			for (int j = 0; j < xS.Length; j++)
			{
				if (j == 0)
				{
					xS[j] = 0;
					yS[j] = 0;
				}
				else if (j == 1)
				{
					xS[j] = gW - 102;
					yS[j] = gH - 36 - lift;
				}
				else if (j == 2)
				{
					xS[j] = gW - 110;
					yS[j] = gH - 72 - lift;
				}
				else if (j == 3)
				{
					xS[j] = gW - 75;
					yS[j] = gH - 96 - lift;
				}
				else if (j == 4)
				{
					xS[j] = gW - 38;
					yS[j] = gH - 96 - lift;
				}
			}
		}
		else
		{
			xSkill = 0;
			for (int k = 0; k < yS.Length; k++)
			{
				xS[k] = 2;
				yS[k] = 2 + 34 * k;
			}
		}
	}
    
	private static void updateCamera()
	{
		// ===== Căn giữa nhân vật theo chiều NGANG (smooth lerp) =====
		Char myChar = Char.getMyChar();
		
		int targetX = myChar.cx - gW / 2;
		if (targetX < 24)     targetX = 24;
		if (targetX > cmxLim) targetX = cmxLim;
		
		cmtoX = targetX;
		// =============================================================

		if (shaking != 0 && !GameCanvas.lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
		{
			cmx += NinjaUtil.random(-7, 7);
			count++;
			if (count > 20)
			{
				shaking = 0;
				count = 0;
			}
		}
		else
		{
			// ===== Smooth horizontal camera (lerp mượt hơn) =====
			int diffX = cmtoX - cmx;
			if (diffX != 0)
			{
				// Lerp nhanh hơn khi xa, chậm lại khi gần (easing)
				int stepX = diffX / 4;
				if (stepX == 0) stepX = (diffX > 0) ? 1 : -1; // bước tối thiểu 1px
				cmx += stepX;

				// Clamp sau khi move
				if (cmx < 24)     cmx = 24;
				if (cmx > cmxLim) cmx = cmxLim;
			}

			// ===== Logic dọc giữ nguyên như cũ =====
			if (cmy != cmtoY)
			{
				cmvy = cmtoY - cmy << 2;
				cmdy += cmvy;
				int num2 = cmdy >> 4;
				cmy += num2;
				cmdy -= num2 << 4;

				if (cmy < 0)       cmy = 0;
				if (cmy > cmyLim)  cmy = cmyLim;
			}
		}

		gssx = cmx / TileMap.size - 1;
		if (gssx < 0)
		{
			gssx = 0;
		}
		gssy = cmy / TileMap.size;
		gssxe = gssx + gssw;
		gssye = gssy + gssh;
		if (gssy < 0)
		{
			gssy = 0;
		}
		if (gssye > TileMap.tmh - 1)
		{
			gssye = TileMap.tmh - 1;
		}

		TileMap.gssx = (myChar.cx - 2 * gW) / TileMap.size;
		if (TileMap.gssx < 0)
		{
			TileMap.gssx = 0;
		}
		TileMap.gssxe = TileMap.gssx + TileMap.countx;
		if (TileMap.gssxe > TileMap.tmw)
		{
			TileMap.gssxe = TileMap.tmw;
			TileMap.gssx = TileMap.gssxe - TileMap.countx;
		}

		TileMap.gssy = (myChar.cy - 2 * gH) / TileMap.size;
		if (TileMap.gssy < 0)
		{
			TileMap.gssy = 0;
		}
		TileMap.gssye = TileMap.gssy + TileMap.county;
		if (TileMap.gssye > TileMap.tmh)
		{
			TileMap.gssye = TileMap.tmh;
			TileMap.gssy = TileMap.gssye - TileMap.county;
		}

		scrMain.updatecm();
		scrInfo.updatecm();
	}

	public bool testAct()
	{
		for (sbyte b = 2; b < 9; b += 2)
		{
			if (GameCanvas.keyHold[b])
			{
				return false;
			}
		}
		return true;
	}

	public bool isAttack()
	{
		if (InfoDlg.isLock || Char.getMyChar().isLockAttack || Char.isLockKey || Char.getMyChar().isBlinking)
		{
			return false;
		}
		if (Char.getMyChar().mobFocus != null && ((Char.getMyChar().mobFocus.templateId == 97 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.templateId == 98 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.templateId == 96 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.templateId == 99 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.templateId == 200 && Char.getMyChar().cTypePk == Char.PK_PHE1) || (Char.getMyChar().mobFocus.templateId == 199 && Char.getMyChar().cTypePk == Char.PK_PHE2) || (Char.getMyChar().mobFocus.templateId == 198 && Char.getMyChar().cTypePk == Char.PK_PHE3)))
		{
			return false;
		}
		if (Char.getMyChar().myskill != null && Char.getMyChar().myskill.template.type == 2 && Char.getMyChar().npcFocus == null)
		{
			if (!checkSkillValid())
			{
				return false;
			}
			return true;
		}
		if (Char.getMyChar().skillPaint != null || (Char.getMyChar().charFocus != null && Char.getMyChar().charFocus.isNhanbanz()) || (Char.getMyChar().mobFocus == null && Char.getMyChar().npcFocus == null && Char.getMyChar().charFocus == null && Char.getMyChar().itemFocus == null))
		{
			return false;
		}
		if (Char.getMyChar().mobFocus != null)
		{
			if (Char.getMyChar().myskill == null)
			{
				return false;
			}
			if (Char.getMyChar().arrItemBody[1] == null)
			{
				InfoMe.addInfo(mResources.WEAPON_FAIL);
				return false;
			}
			if (Char.getMyChar().mobFocus.status == 1 || Char.getMyChar().mobFocus.status == 0 || Char.getMyChar().myskill.template.type == 4)
			{
				return false;
			}
			if (!checkSkillValid())
			{
				return false;
			}
			if (Char.getMyChar().cx < Char.getMyChar().mobFocus.x)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			int num = Math.abs(Char.getMyChar().cx - Char.getMyChar().mobFocus.x);
			int num2 = Math.abs(Char.getMyChar().cy - Char.getMyChar().mobFocus.y);
			Char.getMyChar().cvx = 0;
			if (Char.getMyChar().isUseLongRangeWeapon())
			{
				if (num <= Char.getMyChar().myskill.dx && num2 <= Char.getMyChar().myskill.dy)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					return true;
				}
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().mobFocus.x, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return false;
			}
			if ((Char.getMyChar().myskill.template.id == 24 || Char.getMyChar().myskill.template.id == 40 || Char.getMyChar().myskill.template.id == 42) && num <= Char.getMyChar().myskill.dx && num2 <= Char.getMyChar().myskill.dy)
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				Char.getMyChar().cvx = 0;
				return true;
			}
			if (num <= Char.getMyChar().myskill.dx && num2 <= Char.getMyChar().myskill.dy && Char.getMyChar().cy >= Char.getMyChar().mobFocus.y - 10)
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				Char.getMyChar().cvx = 0;
				return true;
			}
			Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().mobFocus.x + Char.getMyChar().mobFocus.dir * 12, Char.getMyChar().cy);
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return false;
		}
		if (Char.getMyChar().npcFocus != null)
		{
			if (Char.getMyChar().cx < Char.getMyChar().npcFocus.cx)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			if (Char.getMyChar().cx < Char.getMyChar().npcFocus.cx)
			{
				Char.getMyChar().npcFocus.cdir = -1;
			}
			else
			{
				Char.getMyChar().npcFocus.cdir = 1;
			}
			int num3 = Math.abs(Char.getMyChar().cx - Char.getMyChar().npcFocus.cx);
			int num4 = Math.abs(Char.getMyChar().cy - Char.getMyChar().npcFocus.cy);
			if (num3 < 60 && num4 < 40)
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				if (Char.getMyChar().npcFocus.template.npcTemplateId == 13)
				{
					InfoDlg.showWait();
					Service.gI().openUIZone();
				}
				else
				{
					Service.gI().openMenu(Char.getMyChar().npcFocus.template.npcTemplateId);
					InfoDlg.showWait();
				}
			}
			else
			{
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().npcFocus.cx, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			return false;
		}
		if (Char.getMyChar().charFocus != null)
		{
			if (Char.getMyChar().cx < Char.getMyChar().charFocus.cx)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			int num5 = Math.abs(Char.getMyChar().cx - Char.getMyChar().charFocus.cx);
			int num6 = Math.abs(Char.getMyChar().cy - Char.getMyChar().charFocus.cy);
			if (Char.getMyChar().isMeCanAttackOtherPlayer(Char.getMyChar().charFocus))
			{
				if (Char.getMyChar().myskill == null)
				{
					return false;
				}
				if (Char.getMyChar().arrItemBody[1] == null)
				{
					InfoMe.addInfo(mResources.WEAPON_FAIL);
					return false;
				}
				if (!checkSkillValid())
				{
					return false;
				}
				if (Char.getMyChar().cx < Char.getMyChar().charFocus.cx)
				{
					Char.getMyChar().cdir = 1;
				}
				else
				{
					Char.getMyChar().cdir = -1;
				}
				Char.getMyChar().cvx = 0;
				if (Char.getMyChar().isUseLongRangeWeapon())
				{
					if (num5 <= Char.getMyChar().myskill.dx && num6 <= Char.getMyChar().myskill.dy)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
						return true;
					}
					Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().charFocus.cx, Char.getMyChar().cy);
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					return false;
				}
				if ((Char.getMyChar().myskill.template.id == 24 || Char.getMyChar().myskill.template.id == 40 || Char.getMyChar().myskill.template.id == 42) && num5 <= Char.getMyChar().myskill.dx && num6 <= Char.getMyChar().myskill.dy)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					Char.getMyChar().cvx = 0;
					return true;
				}
				if (num5 <= Char.getMyChar().myskill.dx && num6 <= Char.getMyChar().myskill.dy && Char.getMyChar().cy >= Char.getMyChar().charFocus.cy)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
					Char.getMyChar().cvx = 0;
					return true;
				}
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().charFocus.cx + Char.getMyChar().charFocus.cdir * 12, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				return false;
			}
			if (num5 < 60 && num6 < 40 && Char.getMyChar().charFocus.charID >= 0)
			{
				GameCanvas.clearKeyHold();
				if (Char.getMyChar().charFocus.statusMe != 14 && Char.getMyChar().charFocus.statusMe != 5 && TileMap.typeMap == TileMap.MAP_DAUTRUONG)
				{
					return false;
				}
				if (!isShortcut)
				{
					MyVector myVector = new MyVector();
					myVector.addElement(new Command(mResources.CHAR_ORDER[6], 110397));
					myVector.addElement(new Command(mResources.CHAR_ORDER[4], 110391));
					if ((Char.getMyChar().ctypeClan == 4 || Char.getMyChar().ctypeClan == 3 || Char.getMyChar().ctypeClan == 2) && Char.getMyChar().charFocus.cClanName.Equals(string.Empty))
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[8], 110398));
					}
					if ((Char.getMyChar().charFocus.ctypeClan == 4 || Char.getMyChar().charFocus.ctypeClan == 3 || Char.getMyChar().charFocus.ctypeClan == 2) && Char.getMyChar().cClanName.Equals(string.Empty))
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[9], 110399));
					}
					myVector.addElement(new Command(mResources.CHAR_ORDER[7], 12004, Char.getMyChar().charFocus.cName));
					if (Char.getMyChar().nClass.classId == 6)
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[11] + ": " + (Char.isAResuscitate ? mResources.OFF : mResources.ON), 1103991));
					}
					if (Char.getMyChar().charFocus.statusMe != 14 && Char.getMyChar().charFocus.statusMe != 5)
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[0], 110392));
						myVector.addElement(new Command(mResources.CHAR_ORDER[1], 110393));
						myVector.addElement(new Command(mResources.CHAR_ORDER[2], 110394));
					}
					else if (Char.getMyChar().myskill.template.type == 4)
					{
						myVector.addElement(new Command(mResources.CHAR_ORDER[5], 110395));
					}
					myVector.addElement(new Command(mResources.CHAR_ORDER[3], 110396));
					GameCanvas.menu.startAt(myVector, 3);
					GameCanvas.menu.wait = 5;
				}
				isShortcut = false;
			}
			else
			{
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().charFocus.cx, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			return false;
		}
		if (Char.getMyChar().itemFocus != null)
		{
			if (Char.getMyChar().statusMe != 1)
			{
				return false;
			}
			if (Char.getMyChar().cx < Char.getMyChar().itemFocus.x)
			{
				Char.getMyChar().cdir = 1;
			}
			else
			{
				Char.getMyChar().cdir = -1;
			}
			int num7 = Math.abs(Char.getMyChar().cx - Char.getMyChar().itemFocus.x);
			int num8 = Math.abs(Char.getMyChar().cy - Char.getMyChar().itemFocus.y);
			if ((num7 <= 35 && num8 < 35) || (auto != 0 && num7 <= 48 && num8 <= 48))
			{
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				Service.gI().pickItem(Char.getMyChar().itemFocus.itemMapID);
			}
			else
			{
				Char.getMyChar().currentMovePoint = new MovePoint(Char.getMyChar().itemFocus.x, Char.getMyChar().cy);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			return false;
		}
		return true;
	}

	public bool checkExistFriend(string strName)
	{
		for (int i = 0; i < vFriend.size(); i++)
		{
			Friend friend = (Friend)vFriend.elementAt(i);
			if (friend.friendName.Equals(strName))
			{
				return false;
			}
		}
		return true;
	}

	private bool checkSkillValid()
	{
		if (Char.getMyChar().myskill != null && Char.getMyChar().cMP < Char.getMyChar().myskill.manaUse)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_MP);
			return false;
		}
		if (Char.getMyChar().myskill == null || (Char.getMyChar().myskill.template.maxPoint > 0 && Char.getMyChar().myskill.point == 0))
		{
			GameCanvas.startOKDlg(mResources.SKILL_FAIL);
			return false;
		}
		if (Char.getMyChar().arrItemBody[1] == null)
		{
			GameCanvas.startOKDlg(mResources.WEAPON_EMPTY);
			return false;
		}
		return true;
	}

	private bool checkSkillValid2()
	{
		if (Char.getMyChar().myskill != null && Char.getMyChar().cMP < Char.getMyChar().myskill.manaUse)
		{
			return false;
		}
		if (Char.getMyChar().myskill == null || (Char.getMyChar().myskill.template.maxPoint > 0 && Char.getMyChar().myskill.point == 0))
		{
			return false;
		}
		if (Char.getMyChar().arrItemBody[1] == null)
		{
			return false;
		}
		return true;
	}

	public void resetButton()
	{
		if (Char.getMyChar().arrItemBag != null)
		{
			if ((isPaintUpPearl || isPaintLuyenThach) && arrItemUpPeal != null)
			{
				for (int i = 0; i < arrItemUpPeal.Length; i++)
				{
					if (arrItemUpPeal[i] != null)
					{
						Char.getMyChar().arrItemBag[arrItemUpPeal[i].indexUI] = arrItemUpPeal[i];
						arrItemUpPeal[i] = null;
					}
				}
			}
			if (isPaintUpGrade)
			{
				AutoUpgrade.Stop(null);
				if (itemUpGrade != null)
				{
					Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
					itemUpGrade = null;
				}
				if (arrItemUpGrade != null)
				{
					for (int j = 0; j < arrItemUpGrade.Length; j++)
					{
						if (arrItemUpGrade[j] != null)
						{
							Char.getMyChar().arrItemBag[arrItemUpGrade[j].indexUI] = arrItemUpGrade[j];
							arrItemUpGrade[j] = null;
						}
					}
				}
			}
			if (isPaintKhamNgoc)
			{
				if (itemUpGrade != null)
				{
					Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
					itemUpGrade = null;
				}
				if (itemSplit != null)
				{
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = null;
				}
				if (arrItemUpGrade != null)
				{
					for (int k = 0; k < arrItemUpGrade.Length; k++)
					{
						if (arrItemUpGrade[k] != null)
						{
							Char.getMyChar().arrItemBag[arrItemUpGrade[k].indexUI] = arrItemUpGrade[k];
							arrItemUpGrade[k] = null;
						}
					}
				}
			}
			if (isPaintGiaoDo && arrItemUpGrade != null)
			{
				for (int l = 0; l < arrItemUpGrade.Length; l++)
				{
					if (arrItemUpGrade[l] != null)
					{
						Char.getMyChar().arrItemBag[arrItemUpGrade[l].indexUI] = arrItemUpGrade[l];
						arrItemUpGrade[l] = null;
					}
				}
			}
			if (isPaintAuctionSale && itemSell != null)
			{
				Char.getMyChar().arrItemBag[itemSell.indexUI] = itemSell;
				itemSell = null;
			}
			if (isPaintConvert && arrItemConvert != null)
			{
				for (int m = 0; m < arrItemConvert.Length; m++)
				{
					if (arrItemConvert[m] != null)
					{
						Char.getMyChar().arrItemBag[arrItemConvert[m].indexUI] = arrItemConvert[m];
						arrItemConvert[m] = null;
					}
				}
			}
			if (isPaintSplit || isPaintDichChuyen || isPaintTinhluyen || isPaintLuyenNgoc)
			{
				if (itemSplit != null)
				{
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = null;
				}
				if (arrItemSplit != null)
				{
					for (int n = 0; n < arrItemSplit.Length; n++)
					{
						if (arrItemSplit[n] != null)
						{
							if (isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
							{
								Char.getMyChar().arrItemBag[arrItemSplit[n].indexUI] = arrItemSplit[n];
							}
							arrItemSplit[n] = null;
						}
					}
				}
			}
			if (isPaintGiaoDo && arrItemSplit != null)
			{
				for (int num = 0; num < arrItemSplit.Length; num++)
				{
					if (arrItemSplit[num] != null)
					{
						Char.getMyChar().arrItemBag[arrItemSplit[num].indexUI] = arrItemSplit[num];
						arrItemSplit[num] = null;
					}
				}
			}
			if (isPaintTrade)
			{
				InfoDlg.hide();
				if (coinTrade > 0)
				{
					Char.getMyChar().xu += coinTrade;
				}
				if (arrItemTradeMe != null)
				{
					for (int num2 = 0; num2 < arrItemTradeMe.Length; num2++)
					{
						if (arrItemTradeMe[num2] != null)
						{
							Char.getMyChar().arrItemBag[arrItemTradeMe[num2].indexUI] = arrItemTradeMe[num2];
							arrItemTradeMe[num2] = null;
						}
					}
				}
				if (arrItemTradeOrder != null)
				{
					for (int num3 = 0; num3 < arrItemTradeOrder.Length; num3++)
					{
						arrItemTradeOrder[num3] = null;
					}
				}
			}
			if ((isPaintGotNgoc || isPaintThaoNgoc) && itemSplit != null)
			{
				Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
				itemSplit = null;
			}
		}
		if (isPaintItemDell || isPaintAuto || isPaintAutoUseConfig)
        {
            SaveAutoSettings();
        }
		if (isPaintTrade)
		{
			Service.gI().cancelTrade();
		}
		GameCanvas.menu.showMenu = false;
		ChatTextField.gI().close();
		ChatTextField.gI().center = null;
		if (!GameCanvas.isTouch)
		{
			isPaintSelectSkill = false;
		}
		isPaintUpGradeGold = false;
		isLockKey = false;
		isPaintZone = false;
		isPaintInfoMe = false;
		isPaintItemInfo = false;
		isPaintTask = false;
		isPaintTeam = false;
		isPaintClanList = false;
		isPaintAuto = false;
		isPaintClan = false;
		isPaintPhucLoi = false;
		PhucLoi.clear();
		isPaintTinNhan = false;
		isPaintHoatDong = false;
		HoatDong.clear();
		isPaintRanking = false;
		Ranking.clear();
		isPaintAdminPanel = false;
		AdminPanel.clear();
		isPaintDameLog = false;
		DameLogScr.clear();
		isPaintOfflineAuto = false;
		isPaintOfflineAutoReport = false;
		OfflineAutoScr.clear();
		isDauGia = false;
		DCTK.close();
		if (isPaintLuckySpin)
		{
			AutoLatHinh.Stop();
		}
		isPaintLuckySpin = false;
		isRequestMember = false;
		isPaintCharInMap = false;
		isPaintFindTeam = false;
		isPaintFriend = false;
		isPaintAuctionBuy = false;
		isPaintList = false;
		isPaintRankedList = false;
		isPaintEnemies = false;
		isPaintAlert = false;
		isPaintLucky_Draw = false;
		typeTrade = 0;
		isPaintStore = false;
		isPaintEliteShop = false;
		isPaintNonNam = false;
		isPaintNonNu = false;
		isPaintAoNam = false;
		isPaintAoNu = false;
		isPaintGangTayNam = false;
		isPaintItemDell = false;
		isPaintNpcList = false;
		isPaintAutoUseConfig = false;
		_lastBagTapIndex = -1;
		_lastBagTapMs = 0L;
		_lastShopTapIndex = -1;
		_lastShopTapMenu = -1;
		_lastShopTapMs = 0L;
		isPaintGangTayNu = false;
		isPaintQuanNam = false;
		isPaintQuanNu = false;
		isPaintGiayNam = false;
		isPaintGiayNu = false;
		isPaintLien = false;
		isPaintNhan = false;
		isPaintNgocBoi = false;
		isPaintPhu = false;
		isPaintWeapon = false;
		isPaintStack = false;
		isPaintStackLock = false;
		isPaintGrocery = false;
		isPaintGroceryLock = false;
		isPaintUpGrade = false;
		isPaintAuctionSale = false;
		isPaintConvert = false;
		isPaintSplit = (isPaintTinhluyen = (isPaintDichChuyen = false));
		isPaintTrade = false;
		isPaintUpPearl = (isPaintLuyenThach = false);
		isPaintBox = false;
		isPaintKhamNgoc = false;
		isPaintLuyenNgoc = false;
		isPaintGiaoDo = false;
		isPaintGotNgoc = false;
		isPaintThaoNgoc = false;
		indexMenu = 0;
		indexSelect = 0;
		indexItemUse = -1;
		indexRow = -1;
		indexRowMax = 0;
		indexTitle = 0;
		typeTrade = (typeTradeOrder = 0);
		isExpandTopGrid = false;
		hudButtonTab = 0;
		left = menu;
		right = cmdFocus;
		xMounts = (yMounts = null);
		center = null;
		if (Char.getMyChar().cHP <= 0 || Char.getMyChar().statusMe == 14 || Char.getMyChar().statusMe == 5)
		{
			if (GameCanvas.isTouchControlSmallScreen)
			{
				cmdDead.caption = string.Empty;
			}
			center = cmdDead;
		}
		scrMain.clear();
	}

	public override void keyPress(int keyCode)
	{
		if (tfText != null && tfText.isFocus)
		{
			tfText.keyPressed(keyCode);
		}
		base.keyPress(keyCode);
	}

	private const long DOUBLE_CLICK_WINDOW_MS = 380L;

	private static int _lastBagTapIndex = -1;

	private static long _lastBagTapMs = 0L;

	private static int _lastShopTapIndex = -1;

	private static int _lastShopTapMenu = -1;

	private static long _lastShopTapMs = 0L;

	private static int _lastWorldNpcId = -1;

	private static long _lastWorldNpcTapMs = 0L;

	private bool isPaintNpcShopWithBagTab()
	{
		return isPaintGrocery || isPaintGroceryLock || isPaintStack || isPaintStackLock
			|| isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu
			|| isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu
			|| isPaintGiayNam || isPaintGiayNu || isPaintWeapon || isPaintLien
			|| isPaintNhan || isPaintNgocBoi || isPaintPhu;
	}

	private int getCurrentNpcShopBuyTypeUI()
	{
		if (isPaintEliteShop)
		{
			return (indexMenu == 0) ? 35 : -1;
		}
		if (isPaintStore)
		{
			if (indexMenu == 0) return 14;
			if (indexMenu == 1) return 15;
			if (indexMenu == 2 || indexMenu == 52) return 32;
			if (indexMenu == 3) return 34;
			return -1;
		}
		if (indexMenu != 0)
		{
			return -1;
		}
		if (isPaintNonNam) return 20;
		if (isPaintNonNu) return 21;
		if (isPaintAoNam) return 22;
		if (isPaintAoNu) return 23;
		if (isPaintGangTayNam) return 24;
		if (isPaintGangTayNu) return 25;
		if (isPaintQuanNam) return 26;
		if (isPaintQuanNu) return 27;
		if (isPaintGiayNam) return 28;
		if (isPaintGiayNu) return 29;
		if (isPaintWeapon) return 2;
		if (isPaintLien) return 16;
		if (isPaintNhan) return 17;
		if (isPaintNgocBoi) return 18;
		if (isPaintPhu) return 19;
		if (isPaintStack) return 6;
		if (isPaintStackLock) return 7;
		if (isPaintGrocery) return 8;
		if (isPaintGroceryLock) return 9;
		return -1;
	}

	private void doFocusbyTouch()
	{
		if (isPaintPopup() || isPaintUI() || isOpenUI() || !GameCanvas.isPointerClick)
		{
			return;
		}
		for (int i = 0; i < vMob.size(); i++)
		{
			Mob mob = (Mob)vMob.elementAt(i);
			if (mob.isPaint() && GameCanvas.isPointerInGame(mob.x - mob.w / 2, mob.y - mob.h, mob.w, mob.h) && GameCanvas.isPointerJustRelease)
			{
				_lastWorldNpcId = -1;
				Char.getMyChar().mobFocus = mob;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = null;
				Char.isManualFocus = true;
				return;
			}
		}
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			int hitW = (npc.cw > 28) ? npc.cw : 36;
			int hitH = (npc.ch > 36) ? npc.ch : 48;
			if (npc.isPaint() && GameCanvas.isPointerInGame(npc.cx - hitW / 2, npc.cy - hitH, hitW, hitH) && GameCanvas.isPointerJustRelease)
			{
				int npcKey = (npc.template != null) ? npc.template.npcTemplateId : npc.npcId;
				long now = mSystem.currentTimeMillis();
				if (npcKey == _lastWorldNpcId && now - _lastWorldNpcTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastWorldNpcId = -1;
					_lastWorldNpcTapMs = 0L;
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					selectAndFlyToNpc(npc);
					return;
				}
				_lastWorldNpcId = npcKey;
				_lastWorldNpcTapMs = now;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().npcFocus = npc;
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = null;
				Char.isManualFocus = true;
				return;
			}
		}
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj.isPaint() && !obj.isNhanbanz())
			{
				if (TileMap.mapID == 111 && Char.getMyChar().cTypePk == 0)
				{
					return;
				}
				if (GameCanvas.isPointerInGame(obj.cx - obj.cw / 2, obj.cy - obj.ch, obj.cw, obj.ch) && GameCanvas.isPointerJustRelease)
				{
					_lastWorldNpcId = -1;
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().deFocusNPC();
					Char.getMyChar().charFocus = obj;
					Char.getMyChar().itemFocus = null;
					Char.isManualFocus = true;
					return;
				}
			}
		}
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (GameCanvas.isPointerInGame(itemMap.x - itemMap.sizeItem / 2, itemMap.y - itemMap.sizeItem, itemMap.sizeItem, itemMap.sizeItem) && GameCanvas.isPointerJustRelease)
			{
				_lastWorldNpcId = -1;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = itemMap;
				Char.isManualFocus = true;
				break;
			}
		}
	}

	private void showCharList()
	{
		if (!isPaintCharInMap && GameCanvas.isHoldPress())
		{
			bool touchCond = GameCanvas.isTouch && GameCanvas.isPointerDown && !GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(xTG, yTG, 34, 34) && GameCanvas.isPointerClick;
			bool keyCond = GameCanvas.keyHold[13];
			if (touchCond || keyCond)
			{
				doShowCharInMap();
			}
		}
	}

	public override void updateKey()
	{
		if (InfoDlg.isLock)
		{
			return;
		}
		if (isPaintTinNhan)
		{
			TinNhan.updateKey();
			return;
		}
		if (FeaturePanel.isShow)
		{
			FeaturePanel.updateKey();
			return;
		}
		if (global::TouchKeyLayout.IsEditing)
		{
			int edRes = global::TouchKeyLayout.UpdateEditor(
				GameCanvas.getVisibleWidth(), GameCanvas.getVisibleHeight(),
				xL, yL, xR, yR, xU, yU, 34,
				GameCanvas.px, GameCanvas.py,
				GameCanvas.isPointerDown, GameCanvas.isPointerJustRelease, GameCanvas.isPointerClick);
			if (edRes == 1)
			{
				isTouchKey = true;
				RMS.saveRMSInt("isSoftKey", 1);
				SaveAutoSettings();
				InfoMe.addInfo("Đã lưu bố cục phím di chuyển!", 20, mFont.tahoma_7_yellow);
			}
			GameCanvas.clearKeyPressed();
			GameCanvas.clearKeyHold();
			return;
		}
		if (isExpandChat && scrollChatSummary != null)
		{
			scrollChatSummary.updateKey();
		}
		if (GameCanvas.isTouch && !ChatTextField.gI().isShow && !GameCanvas.menu.showMenu)
		{
			doViewMessagebyTouch();
			updateKeyTouchControl();
		}
		if (!TabFarmActive()) checkAuto();
		showCharList();
		GameCanvas.debug("F2", 0);
		if (ChatPopup.currentMultilineChatPopup != null)
		{
			Command cmdNextLine = ChatPopup.currentMultilineChatPopup.cmdNextLine;
			if ((GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(cmdNextLine)) && cmdNextLine != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.keyPressedz[5] = false;
				mScreen.keyTouch = -1;
				if (cmdNextLine != null)
				{
					cmdNextLine.performAction();
				}
			}
		}
		else if (!ChatTextField.gI().isShow)
		{
			if (Main.isPC && GameCanvas.keyPressedz[13] && isPaintItemInfo)
			{
				if (isPaintPhucLoi || isPaintHoatDong || isDauGia)
				{
					GameCanvas.keyPressedz[13] = false;
					isPaintItemInfo = false;
					if (scrInfo != null)
					{
						scrInfo.clear();
					}
					Sound.play(Sound.MBClick, 0.5f);
				}
				else if (right == null && cmdItemInfoClose != null)
				{
					GameCanvas.keyPressedz[13] = false;
					cmdItemInfoClose.performAction();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
			if ((GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.left)) && left != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[12] = false;
				mScreen.keyTouch = -1;
				if (left != null)
				{
					left.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
			bool allowTouchRightCmd = !(GameCanvas.isTouch && right == cmdFocus);
			if ((GameCanvas.keyPressedz[13] || (allowTouchRightCmd && mScreen.getCmdPointerLast(GameCanvas.currentScreen.right))) && right != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[13] = false;
				mScreen.keyTouch = -1;
				if (right != null)
				{
					right.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
			if ((GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.center)) && center != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[5] = false;
				mScreen.keyTouch = -1;
				if (center != null)
				{
					center.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
		}
		else if (!Main.isMayTinh)
		{
			if (ChatTextField.gI().left != null && (GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(ChatTextField.gI().left)) && ChatTextField.gI().left != null)
			{
				ChatTextField.gI().left.performAction();
			}
			if (ChatTextField.gI().right != null && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(ChatTextField.gI().right)) && ChatTextField.gI().right != null)
			{
				ChatTextField.gI().right.performAction();
			}
			if (ChatTextField.gI().right != null && GameCanvas.keyPressedz[5])
			{
				Out.println("chat>>>>>>>>>>>> " + auto);
				ChatTextField.gI().cmdFireChat.performAction();
				GameCanvas.keyPressedz[5] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
			if (ChatTextField.gI().center != null && (GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(ChatTextField.gI().center)) && ChatTextField.gI().center != null)
			{
				ChatTextField.gI().center.performAction();
			}
		}
		else
		{
			if (ChatTextField.gI().left != null && (GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(ChatTextField.gI().left)))
			{
				ChatTextField.gI().left.performAction();
				GameCanvas.keyPressedz[12] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
			if (ChatTextField.gI().right != null && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(ChatTextField.gI().right)))
			{
				if (ChatTextField.gI().right != null)
				{
					ChatTextField.gI().right.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			if (ChatTextField.gI().right != null && GameCanvas.keyPressedz[5])
			{
				Out.println("chat>>>>>>>>>>>> " + auto);
				ChatTextField.gI().cmdFireChat.performAction();
				GameCanvas.keyPressedz[5] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
		}
		updateKeySelectZone();
		updateNpcListModal();
		updateAutoUseConfig();
		GameCanvas.debug("F4", 0);
		updateSelectList();
		updateKeyBuyItemUI();
		GameCanvas.debug("F5", 0);
		updateKeyUIInforMe();
		updateKeyClanInfo();
		DauGiaScr.updateKey();
		PhucLoi.updateKey();
		DCTK.updateKey();
		HoatDong.updateKey();
		Ranking.updateKey();
		AdminPanel.updateKey();
		DameLogScr.updateKey();
		OfflineAutoScr.updateKey();
		updateKeyClanList();
		updateKeyTask();
		GameCanvas.debug("F6", 0);
		updateKeyAlert();
		updateSelectList();
		GameCanvas.debug("F7", 0);
		if (Char.getMyChar().currentMovePoint != null)
		{
			for (int i = 0; i < GameCanvas.keyPressedz.Length; i++)
			{
				if (GameCanvas.keyPressedz[i])
				{
					Char.getMyChar().currentMovePoint = null;
					break;
				}
			}
		}
		GameCanvas.debug("F8", 0);
		if (ChatTextField.gI().isShow && GameCanvas.keyAsciiPress != 0)
		{
			// PC chat đã xử lý trực tiếp trong Main.OnGUI bằng Event.character để giữ tiếng Việt có dấu.
			// Không xử lý lại keyAsciiPress ở đây, nếu không sẽ bị nhân đôi ký tự.
			if (Main.isPC)
			{
				GameCanvas.keyAsciiPress = 0;
			}
			else
			{
				int numChatAscii = GameCanvas.keyAsciiPress;
				if (numChatAscii != 10 && numChatAscii != 13)
				{
					ChatTextField.gI().keyPressed(numChatAscii);
				}
				GameCanvas.keyAsciiPress = 0;
			}
		}
		if (isLockKey)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}
		GameCanvas.debug("F9", 0);
		if (GameCanvas.menu.showMenu || isOpenUI() || Char.isLockKey)
		{
			return;
		}
		if (GameCanvas.keyPressedz[(!Main.isMayTinh) ? 10 : ((!GameCanvas.isChangMapKey) ? 6 : 30)])
		{
			GameCanvas.keyPressedz[(!Main.isMayTinh) ? 10 : ((!GameCanvas.isChangMapKey) ? 6 : 30)] = false;
			Sound.play(Sound.MBClick, 0.5f);
			doUseHP();
		}
		if (GameCanvas.keyPressedz[(!Main.isMayTinh) ? 11 : ((!GameCanvas.isChangMapKey) ? 7 : 31)])
		{
			GameCanvas.keyPressedz[(!Main.isMayTinh) ? 11 : ((!GameCanvas.isChangMapKey) ? 7 : 31)] = false;
			Sound.play(Sound.MBClick, 0.5f);
			doUseMP();
		}
		if (Char.getMyChar().skillPaint != null)
		{
			return;
		}
		if (Main.isMayTinh && ChatTextField.gI().isShow)
		{
			GameCanvas.clearKeyPressed();
			return;
		}
		if (!Char.getMyChar().isCaptcha)
		{
			if (Char.getMyChar().statusMe == 1)
			{
				GameCanvas.debug("F10", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(0);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM1])
				{
					Char.getMyChar().cdir = -1;
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(-4);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM3])
				{
					Char.getMyChar().cdir = 1;
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(4);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					Char.getMyChar().isAttack = false;
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						Char.getMyChar().statusMe = 2;
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					Char.getMyChar().isAttack = false;
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						Char.getMyChar().statusMe = 2;
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
			}
			else if (Char.getMyChar().statusMe == 2)
			{
				GameCanvas.debug("F11", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM1])
				{
					Char.getMyChar().cdir = -1;
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().cvx = -4;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM3])
				{
					Char.getMyChar().cdir = 1;
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().cvx = 4;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed() + Char.getMyChar().cBonusSpeed;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed() + Char.getMyChar().cBonusSpeed;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 3)
			{
				GameCanvas.debug("F12", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[Key.NUM1] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[Key.NUM3] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
				if ((GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[Key.NUM1] || GameCanvas.keyHold[Key.NUM3] || GameCanvas.keyHold[24]) && Char.getMyChar().canJumpHigh && Char.getMyChar().cp1 == 0 && Char.getMyChar().cvy > -4)
				{
					Char.getMyChar().cp1++;
					Char.getMyChar().cvy = -7;
				}
			}
			else if (Char.getMyChar().statusMe == 4)
			{
				GameCanvas.debug("F13", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyPressedz[2] || GameCanvas.keyHold[24])
				{
					GameCanvas.clearKeyPressed();
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
			}
			else if (Char.getMyChar().statusMe == 10)
			{
				GameCanvas.debug("F14", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = -10;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -5;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = 5;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 7)
			{
				GameCanvas.debug("F15", 0);
				if (GameCanvas.keyPressedz[5])
				{
					GameCanvas.keyPressedz[5] = false;
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().cspeed + 2;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().cspeed - 2;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 11)
			{
				GameCanvas.debug("F16", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = -10;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
			}
		}
		else
		{
			updateKeyCaptcha();
		}
		GameCanvas.debug("F17", 0);
		if (Main.isMayTinh)
		{
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 21 : 2])
			{
				doChangeSkill();
			}
		}
		else if (GameCanvas.keyPressedz[8] && GameCanvas.keyAsciiPress != 56)
		{
			GameCanvas.keyPressedz[8] = false;
			doChangeSkill();
		}
		GameCanvas.debug("F20", 0);
		if (GameCanvas.keyAsciiPress != 0)
		{
			if (!Main.isPC)
			{
				if (TField.isQwerty)
				{
					if (GameCanvas.keyAsciiPress == 113)
					{
						isShortcut = true;
						if (keySkill[0] != null)
						{
							doUseSkill(keySkill[0], true, true);
						}
					}
					else if (GameCanvas.keyAsciiPress == 119)
					{
						isShortcut = true;
						if (keySkill[1] != null)
						{
							doUseSkill(keySkill[1], true, true);
						}
					}
					else if (GameCanvas.keyAsciiPress == 101)
					{
						isShortcut = true;
						if (keySkill[2] != null)
						{
							doUseSkill(keySkill[2], true, true);
						}
					}
					else
					{
						if (!Main.isPC)
						{
							ChatTextField.gI().startChat(GameCanvas.keyAsciiPress, this, mResources.PUBLICCHAT[0]);
						}
						Out.println("day >>>>  " + GameCanvas.keyAsciiPress);
					}
				}
				else if (!GameCanvas.isMoveNumberPad)
				{
					ChatTextField.gI().startChat(GameCanvas.keyAsciiPress, this, mResources.PUBLICCHAT[0]);
				}
				else if (GameCanvas.keyAsciiPress == 55)
				{
					isShortcut = true;
					if (keySkill[0] != null)
					{
						doUseSkill(keySkill[0], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 56)
				{
					isShortcut = true;
					if (keySkill[1] != null)
					{
						doUseSkill(keySkill[1], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 57)
				{
					isShortcut = true;
					if (keySkill[2] != null)
					{
						doUseSkill(keySkill[2], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 48)
				{
					ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				}
			}
			else if (!GameCanvas.isChangMapKey)
			{
				if (GameCanvas.keyAsciiPress == 48)
				{
					saveAuto = 0;
					saveAuto = auto;
					Sound.play(Sound.MBClick, 0.5f);
					ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
				}
			}
			else if (GameCanvas.keyAsciiPress == 49)
			{
				saveAuto = 0;
				saveAuto = auto;
				Sound.play(Sound.MBClick, 0.5f);
				ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
			}
			GameCanvas.keyAsciiPress = 0;
		}
		GameCanvas.clearKeyPressed();
		GameCanvas.debug("F23", 0);
	}

	public void resetKeyNotRelease()
	{
		if (GameCanvas.timePutKeyPc > 0)
		{
			GameCanvas.timePutKeyPc--;
		}
		if (GameCanvas.timePutKeyPc <= 0)
		{
			GameCanvas.timePutKeyPc = 0;
			if (Main.isPC && (Char.getMyChar().statusMe == 2 || Char.getMyChar().statusMe == 3 || Char.getMyChar().statusMe == 4))
			{
				bool[] keyHold = GameCanvas.keyHold;
				int nUM = Key.NUM2;
				bool[] keyHold2 = GameCanvas.keyHold;
				int nUM2 = Key.NUM4;
				bool[] keyHold3 = GameCanvas.keyHold;
				int nUM3 = Key.NUM6;
				bool[] keyHold4 = GameCanvas.keyHold;
				bool flag;
				GameCanvas.keyHold[23] = (flag = (GameCanvas.keyHold[24] = false));
				keyHold4[22] = flag;
				keyHold3[nUM3] = flag;
				keyHold2[nUM2] = flag;
				keyHold[nUM] = flag;
			}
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
		if (TabFarmActive()) wFarm.ManualOverride();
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

	public void sortList(int type)
	{
		MyVector myVector = ((type != 0) ? vEnemies : vFriend);
		for (int i = 0; i < myVector.size() - 1; i++)
		{
			Friend friend = (Friend)myVector.elementAt(i);
			for (int j = i + 1; j < myVector.size(); j++)
			{
				Friend friend2 = (Friend)myVector.elementAt(j);
				if (friend2.type > friend.type)
				{
					Friend friend3 = friend2;
					friend2 = friend;
					friend = friend3;
					myVector.setElementAt(friend, i);
					myVector.setElementAt(friend2, j);
				}
				else if (friend2.type == friend.type && friend.friendName.CompareTo(friend2.friendName) > 0)
				{
					Friend friend4 = friend2;
					friend2 = friend;
					friend = friend4;
					myVector.setElementAt(friend, i);
					myVector.setElementAt(friend2, j);
				}
			}
		}
	}

	public void sortClan()
	{
		for (int i = 0; i < vClan.size() - 1; i++)
		{
			Member member = (Member)vClan.elementAt(i);
			for (int j = i + 1; j < vClan.size(); j++)
			{
				Member member2 = (Member)vClan.elementAt(j);
				if (isViewClanMemOnline && !isSortClanByPointWeek)
				{
					if (member2.isOnline && !member.isOnline)
					{
						Member member3 = member2;
						member2 = member;
						member = member3;
						vClan.setElementAt(member, i);
						vClan.setElementAt(member2, j);
					}
					else
					{
						if (!member2.isOnline || !member.isOnline)
						{
							continue;
						}
						if (member2.type > member.type)
						{
							Member member4 = member2;
							member2 = member;
							member = member4;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else
						{
							if (member2.type != member.type)
							{
								continue;
							}
							if (member2.pointClan > member.pointClan)
							{
								Member member5 = member2;
								member2 = member;
								member = member5;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else
							{
								if (member.pointClan != member2.pointClan)
								{
									continue;
								}
								if (member2.pointClanWeek > member.pointClanWeek)
								{
									Member member6 = member2;
									member2 = member;
									member = member6;
									vClan.setElementAt(member, i);
									vClan.setElementAt(member2, j);
								}
								else if (member.pointClanWeek == member2.pointClanWeek)
								{
									if (member2.level > member.level)
									{
										Member member7 = member2;
										member2 = member;
										member = member7;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
									else if (member.level == member2.level && member.name.CompareTo(member2.name) > 0)
									{
										Member member8 = member2;
										member2 = member;
										member = member8;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
								}
							}
						}
					}
				}
				else if (isSortClanByPointWeek)
				{
					if (isViewClanMemOnline)
					{
						if (member2.isOnline && !member.isOnline)
						{
							Member member9 = member2;
							member2 = member;
							member = member9;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else
						{
							if (!member2.isOnline || !member.isOnline)
							{
								continue;
							}
							if (member2.pointClanWeek > member.pointClanWeek)
							{
								Member member10 = member2;
								member2 = member;
								member = member10;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else
							{
								if (member.pointClanWeek != member2.pointClanWeek)
								{
									continue;
								}
								if (member2.pointClan > member.pointClan)
								{
									Member member11 = member2;
									member2 = member;
									member = member11;
									vClan.setElementAt(member, i);
									vClan.setElementAt(member2, j);
								}
								else if (member.pointClan == member2.pointClan)
								{
									if (member2.type > member.type)
									{
										Member member12 = member2;
										member2 = member;
										member = member12;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
									else if (member2.type == member.type && member.level == member2.level && member.name.CompareTo(member2.name) > 0)
									{
										Member member13 = member2;
										member2 = member;
										member = member13;
										vClan.setElementAt(member, i);
										vClan.setElementAt(member2, j);
									}
								}
							}
						}
					}
					else if (member2.pointClanWeek > member.pointClanWeek)
					{
						Member member14 = member2;
						member2 = member;
						member = member14;
						vClan.setElementAt(member, i);
						vClan.setElementAt(member2, j);
					}
					else
					{
						if (member.pointClanWeek != member2.pointClanWeek)
						{
							continue;
						}
						if (member2.pointClan > member.pointClan)
						{
							Member member15 = member2;
							member2 = member;
							member = member15;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else if (member.pointClan == member2.pointClan)
						{
							if (member2.type > member.type)
							{
								Member member16 = member2;
								member2 = member;
								member = member16;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else if (member2.type == member.type && member.level == member2.level && member.name.CompareTo(member2.name) > 0)
							{
								Member member17 = member2;
								member2 = member;
								member = member17;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
						}
					}
				}
				else if (member2.type > member.type)
				{
					Member member18 = member2;
					member2 = member;
					member = member18;
					vClan.setElementAt(member, i);
					vClan.setElementAt(member2, j);
				}
				else
				{
					if (member2.type != member.type)
					{
						continue;
					}
					if (member2.pointClan > member.pointClan)
					{
						Member member19 = member2;
						member2 = member;
						member = member19;
						vClan.setElementAt(member, i);
						vClan.setElementAt(member2, j);
					}
					else
					{
						if (member.pointClan != member2.pointClan)
						{
							continue;
						}
						if (member2.pointClanWeek > member.pointClanWeek)
						{
							Member member20 = member2;
							member2 = member;
							member = member20;
							vClan.setElementAt(member, i);
							vClan.setElementAt(member2, j);
						}
						else if (member.pointClanWeek == member2.pointClanWeek)
						{
							if (member2.level > member.level)
							{
								Member member21 = member2;
								member2 = member;
								member = member21;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
							else if (member.level == member2.level && member.name.CompareTo(member2.name) > 0)
							{
								Member member22 = member2;
								member2 = member;
								member = member22;
								vClan.setElementAt(member, i);
								vClan.setElementAt(member2, j);
							}
						}
					}
				}
			}
		}
	}

	public void sortSkill()
	{
		for (int i = 0; i < Char.getMyChar().vSkillFight.size() - 1; i++)
		{
			Skill skill = (Skill)Char.getMyChar().vSkillFight.elementAt(i);
			for (int j = i + 1; j < Char.getMyChar().vSkillFight.size(); j++)
			{
				Skill skill2 = (Skill)Char.getMyChar().vSkillFight.elementAt(j);
				if (skill2.template.id < skill.template.id)
				{
					Skill skill3 = skill2;
					skill2 = skill;
					skill = skill3;
					Char.getMyChar().vSkillFight.setElementAt(skill, i);
					Char.getMyChar().vSkillFight.setElementAt(skill2, j);
				}
			}
		}
	}

	private void doViewMessagebyTouch()
	{
		int num = messageType();
		if (num == -1 || isPaintPopup() || isPaintUI() || isOpenUI())
		{
			return;
		}
		if (num == 0)
		{
			if (ChatManager.gI().waitList.size() > 0)
			{
				int index = ChatManager.gI().postWaitPerson();
				ChatTab ct = (ChatTab)ChatManager.gI().chatTabs.elementAt(index);
				TinNhan.Show(ct.type, ct);
				ChatManager.gI().removeFromWaitList(ct.ownerName);
				xM[0] = (yM[0] = -1);
			}
			return;
		}
		if (num == 1)
		{
			if (ChatManager.isMessagePt)
			{
				ChatManager.gI().switchToTab(1);
			}
			else if (ChatManager.isMessageClan)
			{
				ChatManager.gI().switchToTab(3);
			}
			ChatManager.isMessagePt = false;
			ChatManager.isMessageClan = false;
			ChatTab ct2 = ChatManager.gI().getCurrentChatTab();
			TinNhan.Show(ct2.type, ct2);
			xM[1] = (yM[1] = -1);
		}
	}

	private int messageType()
	{
		int result = -1;
		if (GameCanvas.isPointerClick)
		{
			for (int i = 0; i < xM.Length; i++)
			{
				if (GameCanvas.isPointerHoldIn(xM[i], yM[i], 100, 12) && GameCanvas.isPointerJustRelease)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	private bool isPointInCombatClusterGuard(int px, int py)
	{
		if (px < 0 || py < 0 || hudButtonTab != 0)
		{
			return false;
		}
		// Nút Đánh (right.png 50x50) + đệm chống xuyên xung quanh
		if (Res.inRect(xF - 6, yF - 6, 62, 62, px, py))
		{
			return true;
		}
		if (GameCanvas.isTouchControlSmallScreen)
		{
			if (Char.getMyChar().vSkill.size() >= 2 && onScreenSkill != null)
			{
				for (int i = 1; i < onScreenSkill.Length; i++)
				{
					if (Res.inRect(xSkill + xS[i] - 4, yS[i] - 4, 42, 42, px, py))
					{
						return true;
					}
				}
			}
			return false;
		}
		// Khối chính góc dưới-phải (bao kín nút Đánh, 4 ô Skill và toàn bộ khe hở giữa chúng tới mép màn hình)
		int s2x = (xS != null && xS.Length > 2) ? (xSkill + xS[2]) : (gW - 110);
		int s3y = (yS != null && yS.Length > 3) ? yS[3] : (gH - 96);
		if (px >= s2x - 6 && py >= s3y - 6)
		{
			return true;
		}
		// Vòng cung trên của cụm chiến đấu (Auto, Đổi mục tiêu xTG, Nhảy tới mục tiêu Jump)
		if (px >= getAutoBtnX() - 6 && py >= yTG - 6)
		{
			return true;
		}
		if (px >= getJumpBtnX() - 6 && py >= getJumpBtnY() - 6)
		{
			return true;
		}
		// Cánh trái dưới của cụm chiến đấu (HP, MP)
		if (Char.getMyChar().ctaskId > 1 && px >= xHP - 6 && py >= yHP - 6)
		{
			return true;
		}
		return false;
	}

	private bool isPointInMoveClusterGuard(int px, int py)
	{
		if (px < 0 || py < 0)
		{
			return false;
		}
		int modX = getModMenuX();
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modY = GameCanvas.getBottomSafeBaselineY() - btnH;
		int modW = (imgbtnlmini != null) ? System.Math.Max(50, mGraphics.getImageWidth(imgbtnlmini)) : 50;
		if (Res.inRect(modX - 3, modY - 2, modW + 6, btnH + 4, px, py))
		{
			return true;
		}
		if (!isTouchKey)
		{
			return px <= 128 && py >= GameCanvas.h - 128;
		}
		if (!Main.isPC)
		{
			int visW = GameCanvas.getVisibleWidth();
			int visH = GameCanvas.getVisibleHeight();
			int cxL, cyL, cxR, cyR, cxU, cyU;
			float scL, scR, scU;
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);

			int halfU = System.Math.Max(12, (int)(17f * scU));
			int diagW = System.Math.Max(16, (int)(26f * scU));
			if (Res.inRect(cxU - halfU - diagW - 4, cyU - halfU - 4, (halfU + diagW) * 2 + 8, halfU * 2 + 8, px, py))
			{
				return true;
			}
			int rL = System.Math.Max(18, (int)(19f * scL)) + 4;
			int rR = System.Math.Max(19, (int)(21f * scR)) + 4;
			if (Res.inRect(cxL - rL, cyL - rL, rL * 2, rL * 2, px, py)
				|| Res.inRect(cxR - rR, cyR - rR, rR * 2, rR * 2, px, py))
			{
				return true;
			}
			// Vùng nối giữa phím Trái và phím Phải dưới đáy trái
			int minMoveX = System.Math.Min(cxL - rL, cxU - halfU - diagW);
			int maxMoveX = System.Math.Max(cxR + rR, cxU + halfU + diagW);
			int minMoveY = System.Math.Min(cyL - rL, cyR - rR);
			if (px >= minMoveX && px <= maxMoveX && py >= minMoveY)
			{
				return true;
			}
		}
		return false;
	}

	private void updateKeyTouchControl()
	{
		bool flag = false;
		mScreen.keyTouch = -1;
		if (GameCanvas.isPointerHoldIn(TileMap.posMiniMapX, TileMap.posMiniMapY, TileMap.wMiniMap, TileMap.hMiniMap))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doShowMap();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}
		if (!GameCanvas.isTouch || (GameCanvas.menu.showMenu && GameCanvas.isTouchControlSmallScreen) || GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return;
		}
		if (GameCanvas.isTouch && (GameCanvas.isPointerDown || GameCanvas.isPointerClick || GameCanvas.isPointerJustRelease))
		{
			string text = string.Empty + Char.getMyChar().clevel;
			int num = mFont.bigNumber_yellow.getWidth(text);
			int num2 = mFont.bigNumber_yellow.getHeight();
			int num3 = hpBarX - 25;
			int num4 = hpBarY + 1;
			if (GameCanvas.isPointerHoldIn(num3 - num / 2 - 6, num4 - 4, num + 12, num2 + 8))
			{
				flag = true;
				mScreen.keyTouch = 15;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					doOpenUI(40);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}
		}
		int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
		getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
		if (isPaintGridMenu)
		{
			if (GameCanvas.isPointerHoldIn(topCxChange - 16, topCy - 16, 32, 32))
			{
				flag = true;
				mScreen.keyTouch = 22;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					isExpandTopGrid = !isExpandTopGrid;
					if (isExpandTopGrid) isMenuCustomOpen = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}

			if (isExpandTopGrid)
			{
				int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
				getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);
				bool hitTray = false;
				for (int col = 0; col < 5; col++)
				{
					int cellCx = col0Cx + col * colPitch;
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row1Cy - 16, 32, 32))
					{
						mScreen.keyTouch = 15;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							if (col == 0) doPhucLoi();
							else if (col == 1) doHoatDong();
							else if (col == 2) doDauGia();
							else if (col == 3) { svTitle = string.Empty; svAction = string.Empty; doOpenUI(4); }
							else if (col == 4) Service.gI().luckyDraw(101, string.Empty, typeLucky_Draw);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row2Cy - 16, 32, 32))
					{
						mScreen.keyTouch = 30 + col;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							performHudShortcut(col);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
				{
					int adminBtnX = pX + 8;
					int adminBtnY = row2Cy + 15 + 7;
					int adminBtnW = pW - 16;
					int adminBtnH = 22;
					if (GameCanvas.isPointerHoldIn(adminBtnX, adminBtnY, adminBtnW, adminBtnH))
					{
						mScreen.keyTouch = 39;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							doAdminPanel();
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (!hitTray && GameCanvas.isPointerHoldIn(pX, pY, pW, pH))
				{
					flag = true;
				}
				else if (!hitTray && !flag && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					isExpandTopGrid = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					flag = true;
					return;
				}
			}
		}
		else
		{
			isExpandTopGrid = false;
		}

		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modBtnW = (imgbtnlmini != null) ? System.Math.Max(50, mGraphics.getImageWidth(imgbtnlmini)) : 50;
		int xModMenu = getModMenuX();
		int yModMenu = GameCanvas.getBottomSafeBaselineY() - btnH;
		// Logic for buttons in Custom Mod Menu - Checked BEFORE main Mod button
		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();
			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = yModMenu - (i + 1) * (btnH + 2);
				if (GameCanvas.isPointerHoldIn(xModMenu - 3, btnY, modBtnW + 6, btnH))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						Sound.play(Sound.MBClick, 0.5f);
						handleCustomMenuClick(label);
						GameCanvas.isPointerJustRelease = false;
						GameCanvas.isPointerClick = false;
						return;
					}
				}
			}
		}

		// Custom Mod Menu button (Toggle)
		if (GameCanvas.isPointerHoldIn(xModMenu - 3, yModMenu - 2, modBtnW + 6, btnH + 4))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isMenuCustomOpen = !isMenuCustomOpen;
				if (isMenuCustomOpen) isExpandTopGrid = false;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		// Close Custom Menu if clicking outside
		if (isMenuCustomOpen && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && !flag)
		{
			isMenuCustomOpen = false;
		}

		// Panel Doi & HUD Danh Sach Nhan Vat
		updatePointerNhiemVuDoi(ref flag);
		updatePointerHudCharList(ref flag);

		// Hành trang button (Top-right primary bar)
		if (GameCanvas.isPointerHoldIn(topCxBag - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				doBag();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
		// Chat button (Top-right primary bar)
		if (GameCanvas.isPointerHoldIn(topCxChat - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				if (!Main.isPC)
				{
					ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				}
				else
				{
					ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
		// Menu button (Top-right primary bar, right beside MiniMap)
		if (GameCanvas.isPointerHoldIn(topCxMenu - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				actMenu();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		// Khiên chặn click xuyên cho toàn bộ cụm nút chiến đấu (góc phải-dưới) & cụm di chuyển/joystick (góc trái-dưới)
		if (!Char.getMyChar().isCaptcha && !isNotPaintTouchControl()
			&& (GameCanvas.isPointerDown || GameCanvas.isPointerClick || GameCanvas.isPointerJustRelease))
		{
			if (isPointInCombatClusterGuard(GameCanvas.px, GameCanvas.py)
				|| isPointInCombatClusterGuard(GameCanvas.pxFirst, GameCanvas.pyFirst)
				|| isPointInMoveClusterGuard(GameCanvas.px, GameCanvas.py)
				|| isPointInMoveClusterGuard(GameCanvas.pxFirst, GameCanvas.pyFirst))
			{
				flag = true;
			}
		}

		// Jump to Focus button (Right-thumb outer combat arc)
		if (GameCanvas.isPointerHoldIn(getJumpBtnX(), getJumpBtnY(), 34, 34))
		{
			flag = true;
			mScreen.keyTouch = 21;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doJumpToFocus();
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		if (!Char.getMyChar().isCaptcha)
		{
			if (isNotPaintTouchControl())
			{
				return;
			}
			if (!isTouchKey)
			{
				gamePad.update();
			}
			else if (!Main.isPC)
			{
				int visW = GameCanvas.getVisibleWidth();
				int visH = GameCanvas.getVisibleHeight();
				int cxL, cyL, cxR, cyR, cxU, cyU;
				float scL, scR, scU;
				global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
				global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
				global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);

				int halfU = System.Math.Max(12, (int)(17f * scU));
				int diagW = System.Math.Max(16, (int)(26f * scU));
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxU, cyU, 34, scU))
				{
					mScreen.keyTouch = 3;
					GameCanvas.keyHold[2] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[2] = false;
				}
				if (GameCanvas.isPointerHoldIn(cxU - halfU - diagW, cyU - halfU, diagW, halfU * 2))
				{
					GameCanvas.keyHold[1] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[1] = false;
				}
				if (GameCanvas.isPointerHoldIn(cxU + halfU, cyU - halfU, diagW, halfU * 2))
				{
					GameCanvas.keyHold[3] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[3] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxL, cyL, 34, scL))
				{
					mScreen.keyTouch = 4;
					GameCanvas.keyHold[4] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[4] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxR, cyR, 38, scR))
				{
					mScreen.keyTouch = 6;
					GameCanvas.keyHold[6] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[6] = false;
				}
			}
			hudButtonTab = 0;
			// Ảnh right.png kích thước logic 50x50 -> căn giữa chuẩn hitbox (xF - 2, yF - 2, 54, 54)
			if (hudButtonTab == 0 && GameCanvas.isPointerHoldIn(xF - 2, yF - 2, 54, 54))
			{
				flag = true;
				GameCanvas.keyHold[5] = true;
				mScreen.keyTouch = 5;
				if (GameCanvas.isPointerJustRelease)
				{
					GameCanvas.keyPressedz[5] = true;
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					selectedIndexSkill = 0;
					// Kích hoạt skill index 0 ngay khi nhấn nút right (giống nhấn skill button bình thường)
					if (onScreenSkill != null && onScreenSkill.Length > 0 && onScreenSkill[0] != null)
					{
						doUseSkill(onScreenSkill[0], false, true);
					}
				}
			}
		}
		else
		{
			updateTouchCaptcha();
		}
		if (hudButtonTab == 0 && Char.getMyChar().ctaskId > 1)
		{
			if (GameCanvas.isPointerHoldIn(xMP, yMP, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 11;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doUseMP();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
			if (GameCanvas.isPointerHoldIn(xHP, yHP, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 10;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doUseHP();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
			if (GameCanvas.isPointerHoldIn(xTG, yTG, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 13;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Char.getMyChar().findNextFocusByKey();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
		}
		// Nút auto (xAutoBtn, yAutoBtn) - toggle Tàn Sát / Tắt Auto độc lập từng tab X6
		if (hudButtonTab == 0)
		{
			int _xBtn1 = getAutoBtnX();
			int _yBtn12 = getAutoBtnY();
			if (GameCanvas.isPointerHoldIn(_xBtn1, _yBtn12, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 20;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					bool turnOn = !IsAutoActiveState();
					StopTabFarmNow();
					Handle.Abort();
					auto = 0;
					lockAutoMove = false;
					isTudanh = false;
					if (turnOn && wFarm.Start())
						ChatPopup.addChatPopupMultiLine("[NSO] Bật Tàn Sát", 1000, Char.getMyChar());
					else if (!turnOn)
						ChatPopup.addChatPopupMultiLine("[NSO] Tắt Auto", 1000, Char.getMyChar());
					else
						ChatPopup.addChatPopupMultiLine("[NSO] Chưa sẵn sàng Tàn Sát", 1000, Char.getMyChar());
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}
		}
		if (hudButtonTab == 0 && Char.getMyChar().vSkill.size() >= 2)
		{
			for (int i = 1; i < onScreenSkill.Length; i++)
			{
				if (GameCanvas.isPointerHoldIn(xSkill + xS[i], yS[i], 34, 34))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						selectedIndexSkill = i;
						GameCanvas.isPointerClick = false;
						GameCanvas.isPointerJustRelease = false;
						Skill skill = onScreenSkill[selectedIndexSkill];
						if (skill != null)
						{
							doUseSkill(skill, false, true);
						}
						isShortcut = true;
					}
					break;
				}
			}
		}
		if (hudButtonTab == 0 && Main.isPC)
		{
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 1 : 6])
			{
				GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 1 : 6] = false;
				Skill skill2 = onScreenSkill[0];
				doUseSkill(skill2, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 7 : 2])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 7 : 2] = false;
				Skill skill3 = onScreenSkill[1];
				doUseSkill(skill3, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 8 : 3])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 8 : 3] = false;
				Skill skill4 = onScreenSkill[2];
				doUseSkill(skill4, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 9 : 4])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 9 : 4] = false;
				Skill skill5 = onScreenSkill[3];
				doUseSkill(skill5, false, true);
			}
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 27 : 0])
			{
				GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 27 : 0] = false;
				Skill skill6 = onScreenSkill[4];
				doUseSkill(skill6, false, true);
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			GameCanvas.keyHold[Key.NUM1] = false;
			GameCanvas.keyHold[Key.NUM2] = false;
			GameCanvas.keyHold[Key.NUM3] = false;
			GameCanvas.keyHold[Key.NUM4] = false;
			GameCanvas.keyHold[Key.NUM6] = false;
			GameCanvas.keyHold[22] = false;
			GameCanvas.keyHold[23] = false;
			GameCanvas.keyHold[24] = false;
			GameCanvas.keyHold[25] = false;
		}
		if (!flag)
		{
			doFocusbyTouch();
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

	public static long thoigian;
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
        return TryTuDanhQuai(out _);
    }

    private static bool TryTuDanhQuai(out MyVector queuedMobTargets)
    {
        queuedMobTargets = null;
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

            if (!Service.gI().TrySendPlayerAttack(targets, new MyVector(), 1)) return false;
            queuedMobTargets = targets;
            return true;
        }
        catch
        {
            return false;
        }
    }

    // AKCHATNPC: each generated GameScr namespace owns its own clock and flag.
    private static long akLastAttackMs = -1;
    private static long akLastDelayMs;
    private static long akNextCheckMs;
    private static Char akObservedActor;
    private static int akObservedMap = -1;
    private static int akObservedZone = -1;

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


    public static long TimeAk;

    //public static bool isTudanh;
        // Hidden X6 tabs are never painted, and the skill animation only advances in paint
    // (indexSkill++). Without this, the first AK attack leaves skillPaint set forever and
    // AK stops as soon as the user switches to another tab.
    private static bool AkSkillPaintBusy(Char me)
    {
        if (me.skillPaint == null) return false;
        int tab = 0;
        string ns = typeof(GameScr).Namespace;
        if (!string.IsNullOrEmpty(ns) && ns.Length == 2 && ns[0] == 'W') tab = ns[1] - '0';
        if (global::X6Manager.currentTab == tab) return true;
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
                Mob localAkTarget = me.mobFocus;
                bool attackQueued = TryTuDanhQuai(out MyVector queuedTargets);
                if (!cfgHideSkill)
                {
                    if (attackQueued) myskill.PaintLocalAkMobs(queuedTargets);
                    else myskill.PaintLocalAkMob(localAkTarget, false);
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
    public static class CalendarHelper
    {
        public static DateTime GetCurrentTimeInTimeZone()
        {
            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            DateTime currentTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, timeZone);
            return currentTime;
        }
    }

	public void updateTime()
	{
		for (int i = 0; i < VecTime.size(); i++)
		{
			TimecountDown timecountDown = (TimecountDown)VecTime.elementAt(i);
			if (timecountDown != null)
			{
				timecountDown.update();
				if (timecountDown.wantdestroy)
				{
					VecTime.removeElement(timecountDown);
				}
			}
		}
	}

	public override void update()
	{   

        TickTabFarm();
        if (!TabFarmActive())
        {
            UpdateAkSchedule();
            HutVP();
        }
		AutoLatHinh.Update();
		AutoUpgrade.Update();
		updateLocalAutoUseAndSell();
		updateTime();
		VoiceChat.UpdateAutoPlay();
		if (scrollChatSummary != null)
		{
			scrollChatSummary.updatecm();
		}
		if (hudCharScroll != null)
		{
			hudCharScroll.updatecm();
		}
		if (isAutoPK)
		{
			if (!_autoPkSyncedOnce && Char.getMyChar() != null)
			{
				int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
				Service.gI().changePk(desiredPk);
				_autoPkSyncedOnce = true;
				
			}
		}
		else
		{ 
			_autoPkSyncedOnce = false;
		}
		if (charcountdonw != null)
		{
			charcountdonw.update();
			if (charcountdonw.WantDestroy)
			{
				charcountdonw = null;
			}
		}
		runArrow++;
		if (runArrow > 3)
		{
			runArrow = 0;
		}
		bool tabVisible = IsTabVisible();
		if (tabVisible)
		{
			updateCamera();
		}
		if (indexMenu == 4 && GameCanvas.isTouch && mScreen.getCmdPointerLast(cmdTrangbi2) && cmdTrangbi2 != null)
		{
			GameCanvas.isPointerJustRelease = false;
			GameCanvas.keyPressedz[5] = false;
			mScreen.keyTouch = -1;
			cmdTrangbi2.performAction();
		}
		if (GameCanvas.gameTick % 200 == 0)
		{
			Char.SetRemove();
		}
		ChatTextField.gI().update();
		if (tabVisible)
		{
			TileMap.updateCmMiniMap();
			GameCanvas.gI().updateBallEffect();
			TileMap.updateMusic();
		}
		if (GameCanvas.isGPRS)
		{
			MyVector myVector = new MyVector();
			long currentTimeMillis = mSystem.getCurrentTimeMillis();
			for (int i = 0; i < vCharInMap.size(); i++)
			{
				Char obj = (Char)vCharInMap.elementAt(i);
				if (obj == null)
				{
					continue;
				}
				obj.update();
				if (obj.isPaint())
				{
					if (obj.isDirtyPostion && currentTimeMillis - obj.lastUpdateTime > 10000 && currentTimeMillis - lastSendUpdatePostion > 10000)
					{
						obj.isDirtyPostion = false;
						obj.lastUpdateTime = currentTimeMillis;
						myVector.addElement(obj);
					}
				}
				else
				{
					obj.lastUpdateTime = currentTimeMillis;
					obj.isDirtyPostion = true;
				}
			}
			if (myVector.size() > 0)
			{
				Service.gI().requestPlayerInfo(myVector);
				lastSendUpdatePostion = currentTimeMillis;
			}
		}
		else
		{
			for (int i = 0; i < vCharInMap.size(); i++)
			{
				Char obj2 = (Char)vCharInMap.elementAt(i);
				if (obj2 != null)
				{
					obj2.update();
				}
			}
		}
		GameCanvas.debug("E5", 0);
		Char.getMyChar().update();
		TanSatLocal.CaveFarmPort.Local.AfterPhysics(CaveJob());
		GameCanvas.debug("E5x", 0);
		for (int i = 0; i < vMob.size(); i++)
		{
			Mob mob = (Mob)vMob.elementAt(i);
			if (mob != null)
			{
				mob.update();
			}
		}
		GameCanvas.debug("E6", 0);
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			if (npc != null)
			{
				npc.update();
			}
		}
		GameCanvas.debug("E7", 0);
		if (tabVisible)
		{
			GameCanvas.gI().updateDust();
			GameCanvas.debug("E8", 0);
			updateFlyText();
			updateLanterns();
			updateSplash();
			updateSS();
			GameCanvas.updateBG();
		}
		GameCanvas.debug("E9", 0);
		for (int i = 0; i < vMobAttack.size(); i++)
		{
			MobAttack mobAttack = (MobAttack)vMobAttack.elementAt(i);
			if (mobAttack != null)
			{
				mobAttack.update();
			}
		}
		GameCanvas.debug("E10", 0);
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (itemMap != null)
			{
				itemMap.update();
			}
		}
		for (int i = 0; i < vMobSoul.size(); i++)
		{
			((MobSoul)vMobSoul.elementAt(i)).update();
		}
		if (tfText != null && tfText.isFocus)
		{
			tfText.update();
		}
		GameCanvas.debug("E11", 0);
		for (int i = 0; i < vSet.size(); i++)
		{
			Set set = (Set)vSet.elementAt(i);
			if (set != null)
			{
				set.update();
			}
		}
		GameCanvas.debug("E12", 0);
		if (tabVisible && (TileMap.tmw * TileMap.sizeMiniMap >= TileMap.wMiniMap || TileMap.tmh * TileMap.sizeMiniMap >= TileMap.hMiniMap) && mSystem.getCurrentTimeMillis() / 100 - TileMap.timeTranMini > 20)
		{
			TileMap.updateMiniMap();
		}
		GameCanvas.debug("E13", 0);
		for (int i = Effect2.vRemoveEffect2.size() - 1; i >= 0; i--)
		{
			Effect2.vEffect2.removeElement(Effect2.vRemoveEffect2.elementAt(i));
			Effect2.vRemoveEffect2.removeElementAt(i);
		}
		for (int i = 0; i < Effect2.vEffect2.size(); i++)
		{
			Effect2 effect = (Effect2)Effect2.vEffect2.elementAt(i);
			if (effect != null)
			{
				effect.update();
			}
		}
		for (int i = 0; i < Effect2.vEffect2Outside.size(); i++)
		{
			Effect2 effect2 = (Effect2)Effect2.vEffect2Outside.elementAt(i);
			if (effect2 != null)
			{
				effect2.update();
			}
		}
		for (int i = 0; i < Effect2.vAnimateEffect.size(); i++)
		{
			Effect2 effect3 = (Effect2)Effect2.vAnimateEffect.elementAt(i);
			if (effect3 != null)
			{
				effect3.update();
			}
		}
		for (int i = 0; i < Mob.vEggMonter.size(); i++)
		{
			EggMonters eggMonters = (EggMonters)Mob.vEggMonter.elementAt(i);
			if (eggMonters == null)
			{
				continue;
			}
			eggMonters.update();
			if (eggMonters.frame == 6)
			{
				if (EggMonters.ownerEgg != null)
				{
					EggMonters.ownerEgg.status = 5;
				}
				Mob.vEggMonter.removeElementAt(i);
			}
		}
		SmallImage.checkTimeUseImg();
		autoFocus();
		Info.update();
		InfoMe.update();
		if (currentCharViewInfo != null && currentCharViewInfo.charID != Char.getMyChar().charID)
		{
			currentCharViewInfo.update();
		}
		if (isPaintRankedList)
		{
			indexSize = 40;
		}
		else
		{
			indexSize = 28;
		}
		EffectAuto.checkTimeUseImg();
		EffectAuto.checkTimeUseData();
		if (GameCanvas.isKiemduyet_info)
		{
			GameCanvas.regScr.switchToMe();
		}
	}

	public void paintTime(mGraphics g)
	{
		for (int i = 0; i < VecTime.size(); i++)
		{
			TimecountDown timecountDown = (TimecountDown)VecTime.elementAt(i);
			if (timecountDown != null)
			{
				timecountDown.paint(g, GameCanvas.w, hMiniMap + i * 18 + 15);
			}
		}
	}

	public override void paint(mGraphics g)
	{
		GameCanvas.debug("PA1", 1);
		if (Char.ischangingMap)
		{
			g.setColor(0);
			g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
			mFont.tahoma_7b_yellow.drawString(g, mResources.LOADING, GameCanvas.hw, GameCanvas.hh + 20, 2);
			GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.hh, g, false);
			return;
		}
		isPaintInfoHelpNotIphone = false;
		GameCanvas.paintBGGameScr(g);
		if (Screen.width > TileMap.pxw && mGraphics.zoomLevel != 3 && TileMap.mapID == 6)
		{
			g.translate(-cmx - 40, -cmy);
		}
		else
		{
			g.translate(-cmx, -cmy);
		}
		for (int i = 0; i < vItemTreeBehind.size(); i++)
		{
			((ItemTree)vItemTreeBehind.elementAt(i)).paint(g);
		}
		TileMap.paintTilemap(g);
		for (int i = 0; i < vItemTreeBetwen.size(); i++)
		{
			((ItemTree)vItemTreeBetwen.elementAt(i)).paint(g);
		}
		for (int i = 0; i < vMob.size(); i++)
		{
			Mob mob = (Mob)vMob.elementAt(i);
			if (mob != null)
			{
				mob.paint(g);
			}
		}
		for (int i = 0; i < Mob.vEggMonter.size(); i++)
		{
			EggMonters eggMonters = (EggMonters)Mob.vEggMonter.elementAt(i);
			if (eggMonters != null)
			{
				eggMonters.paint(g);
			}
		}
		for (int i = 0; i < vBuNhin.size(); i++)
		{
			BuNhin buNhin = (BuNhin)vBuNhin.elementAt(i);
			if (buNhin != null)
			{
				buNhin.paint(g);
			}
		}
		GameCanvas.debug("PA6", 1);
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			if (npc != null)
			{
				npc.paint(g);
			}
		}
		paintWaypointArrow(g);
		GameCanvas.debug("PA7", 1);
		GameCanvas.gI().paintDust(g);
		GameCanvas.debug("PA8", 1);
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = null;
			try
			{
				obj = (Char)vCharInMap.elementAt(i);
			}
			catch (Exception)
			{
			}
			if (obj != null)
			{
				if (isHidePlayer && !obj.me && !obj.isNhanban)
				{
					continue;
				}
				if (TileMap.mapID == 111 && i > 19)
				{
					obj.paintCharName_HP_MP_Overhead(g);
				}
				else
				{
					try
					{
						obj.paint(g);
					}
					catch (Exception)
					{
					}
				}
			}
		}
		for (int i = 0; i < vParty.size(); i++)
		{
			Party party = (Party)vParty.elementAt(i);
			if (party.c != null && party.c != Char.getMyChar())
			{
				party.c.paintNameInSameParty(g);
			}
		}
		GameCanvas.debug("PA9", 1);
		paintLanterns(g);
		paintSplash(g);
		GameCanvas.debug("PA10", 1);
		try
		{
			Char.getMyChar().paint(g);
		}
		catch (Exception)
		{
		}
		paintCaptcha(g);
		GameCanvas.debug("PA11", 1);
		for (int i = 0; i < vSet.size(); i++)
		{
			Set set = (Set)vSet.elementAt(i);
			if (set != null)
			{
				set.paint(g);
			}
		}
		GameCanvas.debug("PA12", 1);
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (itemMap != null)
			{
				itemMap.paint(g);
			}
		}
		for (int i = 0; i < vMobSoul.size(); i++)
		{
			((MobSoul)vMobSoul.elementAt(i)).paint(g);
		}
		GameCanvas.debug("PA13", 1);
		TileMap.paintOutTilemap(g);
		GameCanvas.debug("PA14", 1);
		for (int i = 0; i < Effect2.vEffect2.size(); i++)
		{
			Effect2 effect = (Effect2)Effect2.vEffect2.elementAt(i);
			if (effect != null)
			{
				effect.paint(g);
			}
		}
		for (int i = 0; i < vItemTreeFront.size(); i++)
		{
			((ItemTree)vItemTreeFront.elementAt(i)).paint(g);
		}
		if (GameCanvas.imgfog1 != null)
		{
			for (int i = 0; i < 2; i++)
			{
				g.drawImage(GameCanvas.imgfog1, GameCanvas.cloudX[i], 100, 3);
			}
			for (int i = 0; i < TileMap.pxw; i += GameCanvas.imgfog.getWidth())
			{
				g.drawImage(GameCanvas.imgfog, i, TileMap.pxh, 3);
			}
		}
		if (!GameCanvas.lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
		{
			for (int i = 0; i < Effect2.vAnimateEffect.size(); i++)
			{
				Effect2 effect2 = (Effect2)Effect2.vAnimateEffect.elementAt(i);
				if (effect2 != null)
				{
					effect2.paint(g);
				}
			}
		}
		GameCanvas.debug("PA15", 1);
		for (int i = 0; i < vMobAttack.size(); i++)
		{
			MobAttack mobAttack = (MobAttack)vMobAttack.elementAt(i);
			if (mobAttack != null)
			{
				mobAttack.paint(g);
			}
		}
		GameCanvas.debug("PA16", 1);
		paintFlyText(g);
		paintArrowPointToNPC(g);
		GameCanvas.debug("PA17", 1);
		if (hideInterface)
		{
			return;
		}
		paintInfoBar(g);
		 // MainFuctions.Paint(g);
		paintHudCharList(g);
		if (!Char.getMyChar().isCaptcha)
		{
			paintDebugInfo(g);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			paintFoodEffect(g);
			GameCanvas.debug("PA21", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			TileMap.paintMiniMap(g);
			GameCanvas.debug("PA18", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			if (GameCanvas.isTouch)
			{
				isPaintSelectSkill = true;
			}
			GameCanvas.debug("PA19", 1);
			GameCanvas.debug("PA20", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			paintSelectedSkill(g);
			GameCanvas.debug("PA22", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			for (int i = 0; i < Effect2.vEffect2Outside.size(); i++)
			{
				Effect2 effect3 = (Effect2)Effect2.vEffect2Outside.elementAt(i);
				if (effect3 != null)
				{
					effect3.paint(g);
				}
			}
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
			if (isPaintInfoMe)
			{
				GameCanvas.debug("PA24", 1);
				paintHanhTrang(g);
				GameCanvas.debug("PA25", 1);
				paintKyNang(g);
				GameCanvas.debug("PA26", 1);
				paintTiemNang(g);
				GameCanvas.debug("PA27", 1);
				paintThongtin(g);
				GameCanvas.debug("PA28", 1);
				paintTrangbi(g);
				GameCanvas.debug("PA29", 1);
				paintThuCuoi(g);
				paintBijuu(g);
			}
			else if (isPaintUI())
			{
				GameCanvas.debug("PA30", 1);
				paintUIStore(g);
				GameCanvas.debug("PA31", 1);
				paintNonNam(g);
				GameCanvas.debug("PA32", 1);
				paintNonNu(g);
				GameCanvas.debug("PA33", 1);
				paintAoNam(g);
				GameCanvas.debug("PA34", 1);
				paintAoNu(g);
				GameCanvas.debug("PA35", 1);
				paintGangTayNam(g);
				GameCanvas.debug("PA36", 1);
				paintGangTayNu(g);
				GameCanvas.debug("PA37", 1);
				paintQuanNam(g);
				GameCanvas.debug("PA38", 1);
				paintQuanNu(g);
				GameCanvas.debug("PA39", 1);
				paintGiayNam(g);
				GameCanvas.debug("PA40", 1);
				paintGiayNu(g);
				GameCanvas.debug("PA41", 1);
				paintLien(g);
				GameCanvas.debug("PA42", 1);
				paintNhan(g);
				GameCanvas.debug("PA43", 1);
				paintNgocBoi(g);
				GameCanvas.debug("PA44", 1);
				paintPhu(g);
				GameCanvas.debug("PA45", 1);
				paintBinhkhi(g);
				paintUIEliteShop(g);
				paintUILuckySprin(g);
				GameCanvas.debug("PA46", 1);
				paintThuoc(g);
				GameCanvas.debug("PA47", 1);
				paintThuocKhoa(g);
				GameCanvas.debug("PA48", 1);
				paintTaphoa(g);
				GameCanvas.debug("PA49", 1);
				paintTaphoakhoa(g);
				GameCanvas.debug("PA50", 1);
				paintCuonghoa(g);
				paintGianHang(g);
				PaintAuctionBuy(g);
				paintChuyenHoa(g);
				GameCanvas.debug("PA51", 1);
				paintTachHT(g);
				paintLuyenThu(g);
				paintLuyenAo(g);
				GameCanvas.debug("PA52", 1);
				paintGhepngoc(g);
				GameCanvas.debug("PA53", 1);
				paintLuyenThach(g);
				paintRuong(g);
				paintItemDell(g);
				GameCanvas.debug("PA54", 1);
				paintItemTrade(g);
				GameCanvas.debug("PA55", 1);
				paintLuyenNgoc(g);
				paintKhamNgoc(g);
				paintGiaoDo(g);
				paintGotNgoc(g);
				paintThaoNgoc(g);
			}
			else if (isPaintZone)
			{
				GameCanvas.debug("PA56", 1);
				paintZone(g);
			}
			paintUIAuto(g);
			paintNpcListModal(g);
			paintAutoUseConfig(g);
			GameCanvas.debug("PA57", 1);
			paintTask(g);
			paintCharInMap(g);
			paintTeam(g);
			paintClanList(g);
			paintFindTeam(g);
			paintFriend(g);
			paintList(g);
			paintClanInfo(g);
			DauGiaScr.paint(g);
			PhucLoi.paint(g);
			TinNhan.paint(g);
			HoatDong.paint(g);
			Ranking.paint(g);
			AdminPanel.paint(g);
			DameLogScr.paint(g);
			OfflineAutoScr.paint(g);
			GameCanvas.debug("PA58", 1);
			paintItemInfo(g);
			paintListRanked(g);
			GameCanvas.debug("PA59", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			if (GameCanvas.isTouch && GameCanvas.w >= 320)
			{
				int cmdY = GameCanvas.getCmdBarY();
				int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
				int btnH = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;
				int visW = GameCanvas.getVisibleWidth();
				if (left != null && left != menu)
				{
					left.x = GameCanvas.getSafeLeftPad();
					left.y = cmdY;
					left.w = btnW;
					left.h = btnH;
				}
				if (center != null)
				{
					center.x = visW / 2 - btnW / 2;
					center.y = cmdY;
					center.w = btnW;
					center.h = btnH;
				}
				if (right != null && right != cmdFocus)
				{
					right.x = GameCanvas.getSafeRightX(btnW);
					right.y = cmdY;
					right.w = btnW;
					right.h = btnH;
				}
			}
		}
		base.paint(g);
		if (GameCanvas.isTouch && GameCanvas.isTouchControl && !FeaturePanel.isShow)
		{
			paintTouchControl(g);
			isPaintSelectSkill = true;
		}
		FeaturePanel.paint(g);
		paintTime(g);
		resetTranslate(g);
		paintAlert(g);
		resetTranslate(g);
		paintLucky_Draw(g);
		resetTranslate(g);
		DCTK.paint(g);
		resetTranslate(g);
		Info.paint(g);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		if (!FeaturePanel.isShow)
		{
			ChatTextField.gI().paint(g);
		}
		resetTranslate(g);
		InfoMe.paint(g);
	}

	private const int AUTO_UI_ROW_STEP = 27;

	private void paintOcdMiniBtn(mGraphics g, string text, int x, int y, int w, int h, bool accentGold)
	{
		g.fillRoundRectAlpha(x, y, w, h, 6, accentGold ? 0x3D2B12 : 0x1A2940, 0.96f);
		g.setColor(accentGold ? 0xE8BC58 : 0x8FA9C8);
		g.drawRoundRect(x, y, w, h, 6, 6);
		mFont f = accentGold ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		f.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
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

	private MyVector getUniqueNpcsInMap()
	{
		MyVector list = new MyVector();
		for (int i = 0; i < vNpc.size(); i++)
		{
			Npc npc = (Npc)vNpc.elementAt(i);
			if (npc == null || npc.template == null || string.IsNullOrEmpty(npc.template.name) || npc.statusMe == 15)
			{
				continue;
			}
			bool exists = false;
			for (int k = 0; k < list.size(); k++)
			{
				Npc prev = (Npc)list.elementAt(k);
				if (prev.template.npcTemplateId == npc.template.npcTemplateId && prev.template.name.Equals(npc.template.name))
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				list.addElement(npc);
			}
		}
		return list;
	}

	private void paintNpcListModal(mGraphics g)
	{
		if (!isPaintNpcList)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, "DANH SÁCH NPC", false);

		int listX = popupX + 8;
		int listY = popupY + 34;
		int listW = popupW - 16;
		int listH = popupH - 44;

		Paint.PaintObsidianSubBox(g, listX, listY, listW, listH, 6);

		MyVector npcs = getUniqueNpcsInMap();
		if (npcs.size() == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Không có NPC trong khu", popupX + popupW / 2, listY, listH, mFont.CENTER);
			return;
		}

		const int ITEM_PITCH = 26;
		scrMain.setStyle(npcs.size(), ITEM_PITCH, listX + 2, listY + 3, listW - 4, listH - 6, true, 1);
		scrMain.setClip(g, listX + 2, listY + 3, listW - 4, listH - 6);
		for (int i = 0; i < npcs.size(); i++)
		{
			Npc npc = (Npc)npcs.elementAt(i);
			int btnX = listX + 6;
			int btnY = listY + 4 + i * ITEM_PITCH;
			int btnW = listW - 12;
			int btnH = 22;
			bool focused = (indexRow == i);
			Paint.PaintObsidianButton(g, btnX, btnY, btnW, btnH, focused, 5);
			mFont f = focused ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
			f.drawStringVCenter(g, npc.template.name, btnX + btnW / 2, btnY, btnH, mFont.CENTER);
		}
		resetTranslate(g);
	}

	private int _lastNpcTapRow = -1;
	private long _lastNpcTapMs = 0L;

	private void selectAndFlyToNpc(Npc npc)
	{
		if (npc == null || npc.template == null)
		{
			return;
		}
		_lastNpcTapRow = -1;
		_lastNpcTapMs = 0L;
		resetButton();
		Char me = Char.getMyChar();
		if (me != null)
		{
			me.mobFocus = null;
			me.charFocus = null;
			me.itemFocus = null;
			me.npcFocus = npc;
			if (Math.abs(npc.cx - me.cx) > 22 || Math.abs(npc.cy - me.cy) > 22)
			{
				Char.Move(npc.cx, npc.cy);
			}
		}
		Service.gI().openMenu(npc.template.npcTemplateId);
		Sound.play(Sound.MBClick, 0.5f);
	}

	private void updateNpcListModal()
	{
		if (!isPaintNpcList || GameCanvas.currentDialog != null)
		{
			return;
		}
		MyVector npcs = getUniqueNpcsInMap();
		int count = npcs.size();
		if (count == 0)
		{
			left = null;
			return;
		}
		if (left == null)
		{
			left = new Command("Di chuyển", 15163);
		}
		if (indexRow < 0 || indexRow >= count)
		{
			indexRow = 0;
		}
		const int ITEM_PITCH = 26;
		int listX = popupX + 8;
		int listY = popupY + 34;
		int listW = popupW - 16;
		int listH = popupH - 44;
		scrMain.setStyle(count, ITEM_PITCH, listX + 2, listY + 3, listW - 4, listH - 6, true, 1);

		if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
		{
			indexRow = (indexRow <= 0) ? (count - 1) : (indexRow - 1);
			scrMain.moveTo(indexRow * ITEM_PITCH);
			GameCanvas.clearKeyPressed();
			return;
		}
		if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexRow = (indexRow + 1 >= count) ? 0 : (indexRow + 1);
			scrMain.moveTo(indexRow * ITEM_PITCH);
			GameCanvas.clearKeyPressed();
			return;
		}
		if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[Key.NUM5])
		{
			GameCanvas.clearKeyPressed();
			if (indexRow >= 0 && indexRow < count)
			{
				selectAndFlyToNpc((Npc)npcs.elementAt(indexRow));
			}
			return;
		}
		if (GameCanvas.isTouch)
		{
			ScrollResult sr = scrMain.updateKey();
			if (sr.isFinish && !scrMain.isDownWhenRunning && sr.selected >= 0 && sr.selected < count)
			{
				int clicked = sr.selected;
				long now = mSystem.currentTimeMillis();
				GameCanvas.isPointerDown = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				if (clicked == _lastNpcTapRow && now - _lastNpcTapMs <= 450L)
				{
					selectAndFlyToNpc((Npc)npcs.elementAt(clicked));
				}
				else
				{
					indexRow = clicked;
					_lastNpcTapRow = clicked;
					_lastNpcTapMs = now;
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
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
				string label = tpl.name + "  [ID: " + tplId + "]";
				mFont.tahoma_7_white.drawStringVCenter(g, label, listX + 30, ry, ROW_H - 2, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_yellow.drawStringVCenter(g, "Vật phẩm chưa tải tên  [ID: " + tplId + "]", listX + 12, ry, ROW_H - 2, mFont.LEFT);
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


	public bool isOpeningUI()
	{
		return false;
	}

	private void paintList(mGraphics g)
	{
		if (!isPaintList)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.LIST, false);
		xstart = popupX + 5;
		ystart = popupY + 40;
		if (vList.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, mFont.CENTER);
			return;
		}
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * 5 + 8);
		resetTranslate(g);
		scrMain.setStyle(vList.size(), indexSize, xstart, ystart, popupW - 3, indexSize * 5 + 4, true, 1);
		if (Main.isPC)
		{
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 5 + 6);
		}
		else
		{
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 4 + 6);
		}
		indexRowMax = vList.size();
		for (int i = 0; i < vList.size(); i++)
		{
			DunItem dunItem = null;
			try
			{
				dunItem = (DunItem)vList.elementAt(i);
			}
			catch (Exception)
			{
			}
			if (dunItem != null)
			{
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
				}
				mFont.tahoma_7_yellow.drawString(g, dunItem.name1, xstart + (popupW - 10) / 2 - popupW / 4, ystart + i * indexSize + indexSize / 2 - 6, 2);
				mFont.tahoma_7b_red.drawString(g, " vs ", xstart + (popupW - 10) / 2, ystart + i * indexSize + indexSize / 2 - 6, 2);
				mFont.tahoma_7_yellow.drawString(g, dunItem.name2, xstart + (popupW - 10) / 2 + popupW / 4, ystart + i * indexSize + indexSize / 2 - 6, 2);
			}
		}
		paintNumCount(g);
	}

	public static MyVector getFilteredCharsInMap()
	{
		MyVector filtered = new MyVector();
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char c = (Char)vCharInMap.elementAt(i);
			if (c != null && !c.isNhanbanz())
			{
				filtered.addElement(c);
			}
		}
		return filtered;
	}

	public static int getFilteredCharIndex(int targetCharID)
	{
		if (targetCharID == -1) return -1;
		MyVector filtered = getFilteredCharsInMap();
		for (int i = 0; i < filtered.size(); i++)
		{
			Char c = (Char)filtered.elementAt(i);
			if (c != null && c.charID == targetCharID)
			{
				return i;
			}
		}
		return -1;
	}

	private void paintCharInMap(mGraphics g)
	{
		if (!isPaintCharInMap)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.LIST, false);
		MyVector filteredChars = getFilteredCharsInMap();
		xstart = popupX + 6;
		ystart = popupY + 38;
		int listH = popupH - 54;
		int num = System.Math.Max(4, listH / indexSize);
		if (filteredChars.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.NO_ONE, popupX + popupW / 2, popupY + 50, mFont.CENTER);
			return;
		}
		int boxH = indexSize * num + 6;
		g.setColor(6425);
		g.fillRect(xstart, ystart - 2, popupW - 12, boxH);
		resetTranslate(g);
		int totalFiltered = filteredChars.size();
		if (indexRow >= totalFiltered)
		{
			indexRow = totalFiltered - 1;
		}
		scrMain.setStyle(totalFiltered, indexSize, xstart, ystart, popupW - 12, boxH - 2, true, 1);
		scrMain.setClip(g, xstart, ystart, popupW - 12, boxH - 2);
		indexRowMax = totalFiltered;
		for (int i = 0; i < totalFiltered; i++)
		{
			Char obj = (Char)filteredChars.elementAt(i);
			if (obj != null)
			{
				int rowX = xstart + 3;
				int rowW = popupW - 18;
				int rowY = ystart + i * indexSize + 2;
				int rowH = indexSize - 4;
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(rowX, rowY, rowW, rowH);
					g.setColor(16777215);
					g.drawRect(rowX, rowY, rowW, rowH);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(rowX, rowY, rowW, rowH);
					g.setColor(13932896);
					g.drawRect(rowX, rowY, rowW, rowH);
				}
				int midY = ystart + i * indexSize + indexSize / 2;
				SmallImage.drawSmallImage(g, 647, rowX + 10, midY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				string label = obj.cName + " - " + mResources.level + ": " + obj.clevel;
				if (cLastFocusID > 0 && cLastFocusID == obj.charID)
				{
					mFont.tahoma_7_yellow.drawString(g, label, rowX + 20, midY - 6, 0);
				}
				else if (obj.statusMe == 14)
				{
					mFont.tahoma_7_grey.drawString(g, label, rowX + 20, midY - 6, 0);
				}
				else
				{
					mFont.tahoma_7_green.drawString(g, label, rowX + 20, midY - 6, 0);
				}
			}
		}
		paintNumCount(g);
	}

	private void paintFoodEffect(mGraphics g)
	{
		try
		{
			resetTranslate(g);
		}
		catch (Exception)
		{
		}
	}

	private void paintWaypointArrow(mGraphics g)
	{
		int num = 10;
		for (int i = 0; i < TileMap.vGo.size(); i++)
		{
			Waypoint waypoint = (Waypoint)TileMap.vGo.elementAt(i);
			if (waypoint.minY == 0 || waypoint.maxY >= TileMap.pxh - 24)
			{
				if (waypoint.maxY <= TileMap.pxh / 2)
				{
					int x = waypoint.minX + (waypoint.maxX - waypoint.minX) / 2;
					int y = waypoint.minY + (waypoint.maxY - waypoint.minY) / 2 + runArrow;
					if (GameCanvas.isTouch)
					{
						y = waypoint.maxY + (waypoint.maxY - waypoint.minY) + runArrow + num;
					}
					SmallImage.drawSmallImage(g, 1213, x, y, 6, StaticObj.VCENTER_HCENTER);
				}
				else if (waypoint.minY >= TileMap.pxh / 2)
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.minX + (waypoint.maxX - waypoint.minX) / 2, waypoint.minY - 12 - runArrow, 4, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (waypoint.maxX <= TileMap.pxw / 2)
			{
				if (!GameCanvas.isTouch)
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.maxX + 12 + runArrow, waypoint.maxY - 12, 2, StaticObj.VCENTER_HCENTER);
				}
				else
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.maxX + 12 + runArrow, waypoint.maxY - 32, 2, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (waypoint.minX >= TileMap.pxw / 2)
			{
				if (!GameCanvas.isTouch)
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.minX - 12 - runArrow, waypoint.maxY - 12, 0, StaticObj.VCENTER_HCENTER);
				}
				else
				{
					SmallImage.drawSmallImage(g, 1213, waypoint.minX - 12 - runArrow, waypoint.maxY - 32, 0, StaticObj.VCENTER_HCENTER);
				}
			}
		}
	}

	private void paintArrowPointToNPC(mGraphics g)
	{
		try
		{
			int num = getTaskNpcId();
			if (num == -1)
			{
				return;
			}
			Npc npc = null;
			for (int i = 0; i < vNpc.size(); i++)
			{
				Npc npc2 = (Npc)vNpc.elementAt(i);
				if (npc2.template.npcTemplateId == num)
				{
					if (npc == null)
					{
						npc = npc2;
					}
					else if (Res.abs(npc2.cx - Char.getMyChar().cx) < Res.abs(npc.cx - Char.getMyChar().cx))
					{
						npc = npc2;
					}
				}
			}
			if (npc == null || npc.statusMe == 15 || (npc.cx > cmx - 40 && npc.cx < cmx - 40 + gW && npc.cy > cmy && npc.cy < cmy + gH) || GameCanvas.gameTick % 10 < 5)
			{
				return;
			}
			int num2 = npc.cx - Char.getMyChar().cx;
			int num3 = npc.cy - Char.getMyChar().cy;
			int x = 0;
			int y = 0;
			int transform = 0;
			if (num2 > 0 && num3 >= 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = gW - 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 0;
				}
				else
				{
					x = gW / 2;
					y = gH - 10;
					transform = 5;
				}
			}
			else if (num2 >= 0 && num3 < 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = gW - 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 0;
				}
				else
				{
					x = gW / 2;
					y = 10;
					transform = 6;
				}
			}
			if (num2 < 0 && num3 >= 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 3;
				}
				else
				{
					x = gW / 2;
					y = gH - 10;
					transform = 5;
				}
			}
			else if (num2 <= 0 && num3 < 0)
			{
				if (Res.abs(num2) >= Res.abs(num3))
				{
					x = 10;
					y = gH / 2 + 30;
					if (GameCanvas.isTouch)
					{
						y = gH / 2 + 10;
					}
					transform = 3;
				}
				else
				{
					x = gW / 2;
					y = 10;
					transform = 6;
				}
			}
			resetTranslate(g);
			SmallImage.drawSmallImage(g, 992, x, y, transform, StaticObj.VCENTER_HCENTER);
		}
		catch (Exception)
		{
		}
	}

	public static void resetTranslate(mGraphics g)
	{
		Scroll.FlushPendingScrollbar(g);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
	}

	static void EnsureBtnAuto2Loaded()
	{
		int zoom = mGraphics.zoomLevel;
		if (_btnAuto2ZoomLoaded == zoom) return;
		_btnAuto2ZoomLoaded = zoom; _btnAuto2Img = null; _btnAuto2Frames = null;
		_btnAuto2FrameIdx = -1;

		try { _btnAuto2Img = GameCanvas.loadImage("/hd/btn_auto2/img"); } catch { }
		try
		{
			byte[] data = mSystem.convetToByte(new myReader(Main.res + "/x" + zoom + "/hd/btn_auto2/data").buffer);
			string txt = Encoding.UTF8.GetString(data);
			string[] lines = txt.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
			var frames = new int[lines.Length][]; int count = 0, z = zoom <= 0 ? 1 : zoom;
			foreach (var line in lines)
			{
				string[] p = line.Trim().Split(';');
				if (p.Length < 5) continue;
				if (!int.TryParse(p[1], out int x) || !int.TryParse(p[2], out int y) ||
					!int.TryParse(p[3], out int w) || !int.TryParse(p[4], out int h)) continue;
				frames[count++] = new[] { x / z, y / z, Math.Max(1, w / z), Math.Max(1, h / z) };
			}
			if (count > 0) { if (count < frames.Length) { var t = new int[count][]; Array.Copy(frames, 0, t, 0, count); frames = t; } _btnAuto2Frames = frames; }
		}
		catch { }
	}

	static void PaintBtnAuto2EffectAt(mGraphics g, int cx, int cy)
	{
		EnsureBtnAuto2Loaded();
		if (_btnAuto2Img == null || _btnAuto2Frames == null || _btnAuto2Frames.Length == 0) return;
		_btnAuto2FrameIdx = (int)((mSystem.currentTimeMillis() / 40L) % _btnAuto2Frames.Length);
		int[] fr = _btnAuto2Frames[_btnAuto2FrameIdx];
		if (fr?.Length >= 4) g.drawRegion(_btnAuto2Img, fr[0], fr[1], fr[2], fr[3], 0, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);
	}

	private void paintDebugInfo(mGraphics g)
	{
		int num = 0;
		try
		{
			if (GameCanvas.menu.showMenu || InfoDlg.isShow || isPaintPopup())
			{
				return;
			}
			int num2 = -7;
			if (GameCanvas.isTouch)
			{
				num2 = ((!GameCanvas.isKiemduyet) ? (-7) : 16);
			}
			int num3 = 3;
			num = 1;
			if ((!GameCanvas.isTouch || (GameCanvas.isTouch && !GameCanvas.isTouchControl)) && isPaintSelectSkill)
			{
				num3 += 30;
			}
			if (GameCanvas.isTouch)
			{
				num2 += 45 + Info.hI;
				if (GameCanvas.isTouchControlSmallScreen)
				{
					num2 += 35;
				}
			}
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			if (GameCanvas.isTouchControlLargeScreen)
			{
				int num4 = (int)(mSystem.getCurrentTimeMillis() / 1000);
				int num5 = 13;
				int num6;
				for (int i = 0; i < Char.getMyChar().vEff.size(); i++)
				{
					Effect effect = (Effect)Char.getMyChar().vEff.elementAt(i);
					SmallImage.drawSmallImage(g, effect.template.iconId, num3 + num5 + i * num5 * 2, num2 + 27, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
					num6 = effect.timeLenght - (num4 - effect.timeStart);
					if (num6 >= 0)
					{
						mFont.tahoma_7_white.drawString(g, NinjaUtil.getTime(num6), num3 + num5 + i * num5 * 2, num2 + 28, mFont.CENTER, mFont.tahoma_7_grey);
					}
				}
				num6 = timeLengthMap - (num4 - timeStartMap);
				if (Char.getMyChar().vEff.size() > 0)
				{
					num2 += 27;
				}
				if (num6 > 0)
				{
					mFont.tahoma_7_white.drawString(g, mResources.TIME + NinjaUtil.getTime(num6), num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			// Panel Nhiệm vụ / Đội
			paintNhiemVuDoiPanel(g, num3, ref num2);

			if (Char.getMyChar().clevel <= 20)
			{
				if (Char.getMyChar().pPoint > 0)
				{
					string st = "+" + Char.getMyChar().pPoint + " " + mResources.POTENIAL;
					mFont.tahoma_7_yellow.drawString(g, st, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				if (Char.getMyChar().sPoint > 0)
				{
					string st2 = "+" + Char.getMyChar().sPoint + " " + mResources.SKILL_PT;
					mFont.tahoma_7_yellow.drawString(g, st2, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			if (Handle.T != null)
            {
                xM[0] = num3;
                yM[0] = num2 + 12;
                if (GameCanvas.gameTick % 10 > 4)
                {
                    mFont.tahoma_7_red.drawString(g, Handle.T.ToString(), num3, num2 += 12, 0, mFont.tahoma_7_grey);
                }
                else
                {
                    mFont.tahoma_7_yellow.drawString(g, Handle.T.ToString(), num3, num2 += 12, 0, mFont.tahoma_7_grey);
                }
            }
			if (ChatManager.gI().waitList.size() > 0)
			{
				xM[0] = num3;
				yM[0] = num2 + 12;
				string st3 = "+" + ChatManager.gI().waitList.size() + " " + mResources.private_message;
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_red.drawString(g, st3, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, st3, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			if (ChatManager.isMessageClan || ChatManager.isMessagePt)
			{
				string st4 = string.Empty;
				xM[1] = num3;
				yM[1] = num2 + 12;
				if (ChatManager.isMessageClan && ChatManager.isMessagePt)
				{
					st4 = mResources.CLANPT_MESSAGE[0];
				}
				else if (ChatManager.isMessageClan)
				{
					st4 = mResources.CLANPT_MESSAGE[1];
				}
				else if (ChatManager.isMessagePt)
				{
					st4 = mResources.CLANPT_MESSAGE[2];
				}
				if (GameCanvas.gameTick % 10 > 7)
				{
					mFont.tahoma_7_red.drawString(g, st4, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, st4, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			if (TileMap.typeMap == TileMap.MAP_CHIENTRUONG && Char.getMyChar().charFocus != null)
			{
				if (Char.getMyChar().charFocus.cTypePk == Char.PK_PHE1)
				{
					mFont.tahoma_7_white.drawString(g, mResources.WHITE_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().charFocus.cTypePk == Char.PK_PHE2)
				{
					mFont.tahoma_7_white.drawString(g, mResources.BLACK_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().charFocus.cTypePk == Char.PK_PHE3)
				{
					mFont.tahoma_7_white.drawString(g, mResources.PHE3_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			else if (TileMap.typeMap == TileMap.MAP_CHIENTRUONG && Char.getMyChar().mobFocus != null)
			{
				if (Char.getMyChar().mobFocus.templateId == 96)
				{
					mFont.tahoma_7_white.drawString(g, mResources.BLACK_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().mobFocus.templateId == 97)
				{
					mFont.tahoma_7_white.drawString(g, mResources.WHITE_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else if (Char.getMyChar().mobFocus.templateId == 93)
				{
					mFont.tahoma_7_white.drawString(g, mResources.PHE3_PARTY, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, mResources.NEUTRAL, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				}
			}
			num = 3;
			if (Char.getMyChar().mobFocus != null)
			{
				num = 4;
				MobTemplate template = Char.getMyChar().mobFocus.getTemplate();
				string text3 = template.name + " lv" + Char.getMyChar().mobFocus.level;
				if (Char.getMyChar().mobFocus.templateId != 0 && Char.getMyChar().mobFocus.templateId != 142 && Char.getMyChar().mobFocus.templateId != 143)
				{
					string text2 = text3;
					text3 = text2 + ": " + NinjaUtil.numberToString(Char.getMyChar().mobFocus.hp.ToString()) + "/" + NinjaUtil.numberToString(Char.getMyChar().mobFocus.maxHp.ToString());
				}
				g.setColor(Char.getMyChar().mobFocus.getHPColor());
				num2 += 12;
				g.fillRect(num3, num2 + 5, 5, 5);
				g.setColor(0);
				g.drawRect(num3, num2 + 5, 5, 5);
				mFont.tahoma_7_white.drawString(g, text3, num3 + 12, num2, 0, mFont.tahoma_7_grey);
			}
			else if (Char.getMyChar().npcFocus != null)
			{
				num = 5;
				mFont.tahoma_7_yellow.drawString(g, Char.getMyChar().npcFocus.template.name + "[" + Char.getMyChar().npcFocus.template.npcTemplateId + "]", num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
			else if (Char.getMyChar().charFocus != null)
			{
				num = 6;
				g.setColor(Char.getMyChar().charFocus.getClassColor());
				num2 += 12;
				g.fillRect(num3, num2 + 5, 5, 5);
				g.setColor(0);
				g.drawRect(num3, num2 + 5, 5, 5);
				mFont.tahoma_7_white.drawString(g, Char.getMyChar().charFocus.cName + " lv" + Char.getMyChar().charFocus.clevel + ": " + Char.getMyChar().charFocus.cHP + "/" + Char.getMyChar().charFocus.cMaxHP, num3 + 12, num2, 0, mFont.tahoma_7_grey);
			}
			if (TileMap.typeMap == TileMap.MAP_DAUTRUONG)
			{
				mFont.tahoma_7_white.drawString(g, mResources.ACHIEVEMENT + ": " + Char.getMyChar().countKill, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				mFont.tahoma_7_white.drawString(g, mResources.MAX + ": " + Char.getMyChar().countKillMax, num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
			else if (TileMap.typeMap == TileMap.MAP_PB || TileMap.mapID == 114 || TileMap.mapID == 115 || TileMap.mapID == 116)
			{
				mFont.tahoma_7_white.drawString(g, mResources.PROPERTY + ": " + Char.pointPB, num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
			else if (TileMap.typeMap == TileMap.MAP_CHIENTRUONG)
			{
				mFont.tahoma_7_white.drawString(g, mResources.PROPERTY + ": " + Char.pointChienTruong, num3, num2 += 12, 0, mFont.tahoma_7_grey);
				mFont.tahoma_7_white.drawString(g, mResources.TITLE_CT[Char.getCT()], num3, num2 += 12, 0, mFont.tahoma_7_grey);
			}
		
			g.translate(-g.getTranslateX(), -g.getTranslateY());
		}
		catch (Exception)
		{
			Out.println("paintDebugInfo: line " + num);
		}
	}

	private void paintSingleTouchKey(mGraphics g, int cx, int cy, float scale, int arrowTrans, int offX, int offY, bool pressed)
	{
		Image bg = pressed ? imgButton2 : imgButton;
		Image arr = pressed ? imgArrow2 : imgArrow;
		if (bg != null)
		{
			int bw = mGraphics.getImageWidth(bg);
			int bh = mGraphics.getImageHeight(bg);
			int dw = System.Math.Max(14, (int)System.Math.Round(bw * scale));
			int dh = System.Math.Max(14, (int)System.Math.Round(bh * scale));
			g.drawRegion(bg, 0, 0, bw, bh, 0, cx, cy, mGraphics.HCENTER | mGraphics.VCENTER, dw, dh);
		}
		if (arr != null)
		{
			int aw = mGraphics.getImageWidth(arr);
			int ah = mGraphics.getImageHeight(arr);
			int daw = System.Math.Max(8, (int)System.Math.Round(aw * scale));
			int dah = System.Math.Max(8, (int)System.Math.Round(ah * scale));
			int sox = (int)System.Math.Round(offX * scale);
			int soy = (int)System.Math.Round(offY * scale);
			g.drawRegion(arr, 0, 0, aw, ah, arrowTrans, cx + sox, cy + soy, mGraphics.HCENTER | mGraphics.VCENTER, daw, dah);
		}
	}

	private void paintTouchMoveKeys(mGraphics g)
	{
		int visW = GameCanvas.getVisibleWidth();
		int visH = GameCanvas.getVisibleHeight();
		int cxL, cyL, cxR, cyR, cxU, cyU;
		float scL, scR, scU;
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);

		paintSingleTouchKey(g, cxL, cyL, scL, 2, -2, 0, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 4);
		paintSingleTouchKey(g, cxR, cyR, scR, 0,  0, 0, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 6);
		paintSingleTouchKey(g, cxU, cyU, scU, 7,  0, -2, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 3);
	}

	private void paintTouchControl(mGraphics g)
	{
		if (!GameCanvas.isTouch || (GameCanvas.menu.showMenu && GameCanvas.isTouchControlSmallScreen) || GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return;
		}
		resetTranslate(g);
		if (!ChatTextField.gI().isShow)
		{
			int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
			getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
			menu.img = imgMenu;
			menu.x = topCxMenu - 14;
			menu.y = topCy - 14;
			menu.w = 28;
			menu.h = 28;
			xInvBtn = topCxBag - 14;
			yInvBtn = topCy - 14;
			xC = topCxChat - 14;
			yC = topCy - 14;

			// Top-right 4 round buttons: identical 28px diameter, identical centerY, uniform 34px pitch
			g.drawImage(imgGridInventory, topCxBag, topCy, mGraphics.HCENTER | mGraphics.VCENTER);
			g.drawImage(imgChat, topCxChat, topCy, mGraphics.HCENTER | mGraphics.VCENTER);

			if (isPaintGridMenu)
			{
				Image tImg = ((mScreen.keyTouch == 22 && imgButtonChangeF != null) ? imgButtonChangeF : imgButtonChange);
				if (tImg == null)
				{
					tImg = (mScreen.keyTouch == 22) ? imgButton2 : imgButton;
				}
				if (tImg != null)
				{
					int tw = mGraphics.getImageWidth(tImg);
					int th = mGraphics.getImageHeight(tImg);
					int tTransform = isExpandTopGrid ? 3 : 0;
					g.drawRegion(tImg, 0, 0, tw, th, tTransform, topCxChange, topCy, mGraphics.VCENTER | mGraphics.HCENTER);
				}

				if (isExpandTopGrid)
				{
					int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
					getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);

					// Sleek rounded dark translucent container + warm gold border, clear of right clock
					g.fillRoundRectAlpha(pX + 1, pY + 2, pW, pH, 14, 0x000000, 0.36f);
					g.fillRoundRectAlpha(pX, pY, pW, pH, 14, Paint.OBSIDIAN_BG, 0.88f);
					g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
					g.drawRoundRect(pX, pY, pW, pH, 14, 14);

					// Uniform 2x5 Grid: all 10 normalized 30x30 buttons centered at identical column centerX & row centerY
					Image[] row1Icons = { imgGridPhucLoi, imgGridHoatDong, imgGridDauGia, imgGridChest, imgGridLuckyDraw };
					Image[] row2Normal = { imgBtnRanked, imgBtnStore2, imgBtnClan2, imgBtnFriend2, imgBtnAnvil2 };
					Image[] row2Focus  = { imgBtnRankedF, imgBtnStore2F, imgBtnClan2F, imgBtnFriend2F, imgBtnAnvil2F };
					for (int col = 0; col < 5; col++)
					{
						int cellCx = col0Cx + col * colPitch;
						if (row1Icons[col] != null)
						{
							g.drawImage(row1Icons[col], cellCx, row1Cy, mGraphics.HCENTER | mGraphics.VCENTER);
						}
						Image r2Img = (isHudShortcutPressed(col) && row2Focus[col] != null) ? row2Focus[col] : row2Normal[col];
						if (r2Img != null)
						{
							g.drawImage(r2Img, cellCx, row2Cy, mGraphics.HCENTER | mGraphics.VCENTER);
						}
					}
					if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
					{
						int adminBtnX = pX + 8;
						int adminBtnY = row2Cy + 15 + 7;
						int adminBtnW = pW - 16;
						int adminBtnH = 22;
						paintOcdMiniBtn(g, "Admin", adminBtnX, adminBtnY, adminBtnW, adminBtnH, true);
					}
				}
			}

			// Jump to Focus Button (Outer right-thumb arc)
			Image jImg = (mScreen.keyTouch == 21) ? imgJumpf : imgJump;
			if (jImg != null)
			{
				g.drawImage(jImg, getJumpBtnX() + 17, getJumpBtnY() + 17, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
		if (isNotPaintTouchControl())
		{
			if (global::TouchKeyLayout.IsEditing)
			{
				int visW = GameCanvas.getVisibleWidth();
				int visH = GameCanvas.getVisibleHeight();
				global::TouchKeyLayout.DrawEditorBackdrop(visW, visH, mGraphics.zoomLevel);
				paintTouchMoveKeys(g);
				global::TouchKeyLayout.DrawEditorForeground(visW, visH, mGraphics.zoomLevel, xL, yL, xR, yR, xU, yU, 34);
			}
			return;
		}

			if (!isTouchKey)
			{
				gamePad.paint(g);
			}
			else
			{
				paintTouchMoveKeys(g);
			}
			hudButtonTab = 0;
			if (hudButtonTab == 0)
			{
			if (Char.getMyChar().ctaskId > 1)
			{
				g.drawImage(imgButton, xTG, yTG, 0);
				if (mScreen.keyTouch == 13)
				{
					g.drawImage(imgButton2, xTG, yTG, 0);
				}
				g.drawImage(imgFocus, xTG + 16, yTG + 16, mGraphics.HCENTER | mGraphics.VCENTER);
			}
			g.drawImage(imgRight, xF, yF, 0);
			if (mScreen.keyTouch == 5)
			{
				g.drawImage(imgRight2, xF, yF, 0);
			}
			if (onScreenSkill != null && onScreenSkill.Length > 0 && onScreenSkill[0] != null)
			{
			
				onScreenSkill[0].paint(xF + imgRight.getWidth() / 2, yF + imgRight.getHeight() / 2, g);
			}
            // nút auto
            int xBtn1 = getAutoBtnX();
			int yBtn12 = getAutoBtnY();
			
			// Determine the label and animation state
			string autoLabel = "Tắt";
			bool isAutoActive = false;
			if (TabFarmActive())
			{
				autoLabel = "Treo";
				isAutoActive = true;
			}
			else
if (Handle.T is GoAuto)
			{
				autoLabel = "Go";
				isAutoActive = true;
			}
			else if (Handle.T is TanSat)
			{
				autoLabel = "Treo";
				isAutoActive = true;
			}
			else if (auto > 0)
			{
				autoLabel = ((!lockAutoMove) ? "Đánh" : "Đứng");
				isAutoActive = true;
			}
			else if (isTudanh)
			{
				autoLabel = "AK";
				isAutoActive = true;
			}
			else if (Handle.T != null)
			{
				autoLabel = "Auto";
				isAutoActive = true;
			}

			// Drawing background only if inactive
			if (!isAutoActive)
			{
				g.drawImage(imgButton, xBtn1, yBtn12, 0);
				if (mScreen.keyTouch == 20)
				{
					g.drawImage(imgButton2, xBtn1, yBtn12, 0);
				}
			}
			else
			{
				// Drawing animation effect FIRST
				PaintBtnAuto2EffectAt(g, xBtn1 + 17, yBtn12 + 16);
			}

			// Drawing label LAST (on top)
			mFont.tahoma_7_yellow.drawString(g, autoLabel, xBtn1 + 19, yBtn12 + 8, mFont.CENTER, mFont.tahoma_7_grey);
		if (isPcLevelSmall())
		{
			g.drawImage(imgButton, xHP, yHP, 0);
			if (mScreen.keyTouch == 10)
			{
				g.drawImage(imgButton2, xHP, yHP, 0);
			}
			g.drawImage(imgHpp, xHP + 17, yHP + 15, mGraphics.HCENTER | mGraphics.VCENTER);
			mFont.number_white.drawString(g, string.Empty + hpPotion, xHP + 30, yHP + 22, 1);
			g.drawImage(imgButton, xMP, yMP, 0);
			if (mScreen.keyTouch == 11)
			{
				g.drawImage(imgButton2, xMP, yMP, 0);
			}
			g.drawImage(imgMpp, xMP + 17, yMP + 15, mGraphics.HCENTER | mGraphics.VCENTER);
			mFont.number_white.drawString(g, string.Empty + mpPotion, xMP + 30, yMP + 22, 1);
		}
		}
		else
		{
			paintHudShortcutButtons(g);
		}
		paintMenuButton(g);
		paintChatSummary(g);
		if (global::TouchKeyLayout.IsEditing)
		{
			int visW = GameCanvas.getVisibleWidth();
			int visH = GameCanvas.getVisibleHeight();
			global::TouchKeyLayout.DrawEditorBackdrop(visW, visH, mGraphics.zoomLevel);
			paintTouchMoveKeys(g);
			global::TouchKeyLayout.DrawEditorForeground(visW, visH, mGraphics.zoomLevel, xL, yL, xR, yR, xU, yU, 34);
		}
	}

	private void paintHudChangeButton(mGraphics g)
	{
		Image img = ((mScreen.keyTouch == 22 && imgButtonChangeF != null) ? imgButtonChangeF : imgButtonChange);
		if (img == null)
		{
			img = (mScreen.keyTouch == 22) ? imgButton2 : imgButton;
		}
		int w = mGraphics.getImageWidth(img);
		int h = mGraphics.getImageHeight(img);
		int x = xTG + 17 - w / 2;
		int y = yTG - 50;
		int transform = (hudButtonTab == 0) ? 0 : 3;
		g.drawRegion(img, 0, 0, w, h, transform, x + w / 2, y + h / 2, mGraphics.VCENTER | mGraphics.HCENTER);
	}

	private void paintHudShortcutButtons(mGraphics g)
	{
		int btnW = getHudShortcutW();
		int btnH = getHudShortcutH();
		int rightX = GameCanvas.w - btnW - 8;
		int rankedY = yTG + 22;
		int storeY = rankedY + btnH + HUD_SHORTCUT_GAP;
		int bottomY = GameCanvas.h - btnH - 8;
		int friendX = rightX - btnW - HUD_SHORTCUT_GAP;
		int clanX = friendX - btnW - HUD_SHORTCUT_GAP;
		paintHudShortcutButton(g, 0, imgBtnRanked, imgBtnRankedF, rightX, rankedY);
		paintHudShortcutButton(g, 1, imgBtnStore2, imgBtnStore2F, rightX, storeY);
		paintHudShortcutButton(g, 2, imgBtnClan2, imgBtnClan2F, clanX, bottomY);
		paintHudShortcutButton(g, 3, imgBtnFriend2, imgBtnFriend2F, friendX, bottomY);
		paintHudShortcutButton(g, 4, imgBtnAnvil2, imgBtnAnvil2F, rightX, bottomY);
	}

	private int getHudShortcutW()
	{
		Image img = imgBtnRanked;
		if (img == null)
		{
			img = imgBtnStore2;
		}
		if (img == null)
		{
			img = imgBtnAnvil2;
		}
		if (img == null)
		{
			img = imgBtnFriend2;
		}
		if (img == null)
		{
			img = imgBtnClan2;
		}
		if (img == null)
		{
			img = imgButton;
		}
		return (img != null) ? mGraphics.getImageWidth(img) : 34;
	}

	private int getHudShortcutH()
	{
		Image img = imgBtnRanked;
		if (img == null)
		{
			img = imgBtnStore2;
		}
		if (img == null)
		{
			img = imgBtnAnvil2;
		}
		if (img == null)
		{
			img = imgBtnFriend2;
		}
		if (img == null)
		{
			img = imgBtnClan2;
		}
		if (img == null)
		{
			img = imgButton;
		}
		return (img != null) ? mGraphics.getImageHeight(img) : 34;
	}

	private void paintHudShortcutButton(mGraphics g, int index, Image normal, Image focus, int x, int y)
	{
		bool press = isHudShortcutPressed(index);
		Image img = (press && focus != null) ? focus : normal;
		if (img != null)
		{
			g.drawImage(img, x, y, 0);
			return;
		}
	}

	private bool updateHudButtonPointer()
	{
		if (!GameCanvas.isTouch)
		{
			return false;
		}
		Image changeImg = imgButtonChange;
		if (changeImg == null)
		{
			changeImg = imgButton;
		}
		int changeW = (changeImg != null) ? mGraphics.getImageWidth(changeImg) : 34;
		int changeH = (changeImg != null) ? mGraphics.getImageHeight(changeImg) : 34;
		int changeX = xTG + 17 - changeW / 2;
		int changeY = yTG - 50;
		if (GameCanvas.isPointerHoldIn(changeX, changeY, changeW, changeH))
		{
			mScreen.keyTouch = 22;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				hudButtonTab = (hudButtonTab == 0) ? 1 : 0;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			return true;
		}
		if (hudButtonTab != 1)
		{
			return false;
		}
		int btnW = getHudShortcutW();
		int btnH = getHudShortcutH();
		int rightX = GameCanvas.w - btnW - 8;
		int rankedY = yTG + 22;
		int storeY = rankedY + btnH + HUD_SHORTCUT_GAP;
		int bottomY = GameCanvas.h - btnH - 8;
		int friendX = rightX - btnW - HUD_SHORTCUT_GAP;
		int clanX = friendX - btnW - HUD_SHORTCUT_GAP;
		int[] xs = { rightX, rightX, clanX, friendX, rightX };
		int[] ys = { rankedY, storeY, bottomY, bottomY, bottomY };
		for (int i = 0; i < xs.Length; i++)
		{
			if (isPointerInHudButton(xs[i], ys[i], btnW, btnH))
			{
				mScreen.keyTouch = 30 + i;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					performHudShortcut(i);
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
				return true;
			}
		}
		return false;
	}

	private void performHudShortcut(int index)
	{
		switch (index)
		{
		case 0:
			doRanking();
			break;
		case 1:
			doOpenUI(14);
			break;
		case 2:
			if (Char.getMyChar().cClanName.Equals(string.Empty))
			{
				doClanList();
			}
			else
			{
				indexMenu = 0;
				doShowClan();
			}
			break;
		case 3:
			doShowFriendUI();
			break;
		case 4:
			doOpenUI(10);
			break;
		}
	}

	private bool isHudShortcutPressed(int index)
	{
		return mScreen.keyTouch == 30 + index;
	}

	private bool isPointerInHudButton(int x, int y, int w, int h)
	{
		return GameCanvas.isPointerHoldIn(x, y, w, h);
	}

	private void paintMenuButton(mGraphics g)
	{
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 50;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modHitW = System.Math.Max(50, btnW) + 6;
		int xMenu = getModMenuX();
		int yMenu = GameCanvas.getBottomSafeBaselineY() - btnH;

		bool modFocused = (GameCanvas.isPointerHoldIn(xMenu - 3, yMenu - 2, modHitW, btnH + 4) && GameCanvas.isPointerDown) || isMenuCustomOpen;
		Paint.PaintObsidianButton(g, xMenu, yMenu, btnW, btnH, modFocused, 5);
		mFont.tahoma_7b_yellow.drawStringVCenter(g, "Mod", xMenu + btnW / 2, yMenu, btnH, mFont.CENTER);

		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();

			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = yMenu - (i + 1) * (btnH + 2);
				bool subFocused = GameCanvas.isPointerHoldIn(xMenu - 3, btnY, modHitW, btnH) && GameCanvas.isPointerDown;
				Paint.PaintObsidianButton(g, xMenu, btnY, btnW, btnH, subFocused, 5);
				(subFocused ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, label, xMenu + btnW / 2, btnY, btnH, mFont.CENTER);
			}
		}
	}

	// ==========================================================
	// Panel Đội (góc trái HUD) & Bảng DS Nhân vật HUD (góc phải HUD)
	// ==========================================================
	private static Texture2D s_texSoftTriUp;
	private static Texture2D s_texSoftTriDown;

	private static float distToSeg2D(float px, float py, float ax, float ay, float bx, float by)
	{
		float vx = bx - ax, vy = by - ay;
		float wx = px - ax, wy = py - ay;
		float c1 = vx * wx + vy * wy;
		if (c1 <= 0f) return Mathf.Sqrt(wx * wx + wy * wy);
		float c2 = vx * vx + vy * vy;
		if (c2 <= c1)
		{
			float dx = px - bx, dy = py - by;
			return Mathf.Sqrt(dx * dx + dy * dy);
		}
		float t = c1 / c2;
		float ddx = px - (ax + t * vx), ddy = py - (ay + t * vy);
		return Mathf.Sqrt(ddx * ddx + ddy * ddy);
	}

	private static Texture2D bakeSoftTriangleTex(bool pointUp)
	{
		const int sz = 48;
		Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
		tex.filterMode = FilterMode.Bilinear;
		tex.wrapMode = TextureWrapMode.Clamp;
		Color[] cols = new Color[sz * sz];

		// Core triangle in 48x48 space (y=0 bottom, y=47 top in Texture2D)
		// Rounded corner radius = 3.8f gives a smooth, crisp, anti-aliased rounded triangle.
		const float x0 = 11.5f, y0 = 17.0f;
		const float x1 = 36.5f, y1 = 17.0f;
		const float x2 = 24.0f, y2 = 33.0f;
		const float cornerR = 3.8f;

		for (int y = 0; y < sz; y++)
		{
			for (int x = 0; x < sz; x++)
			{
				float px = x + 0.5f;
				float py = pointUp ? (y + 0.5f) : (sz - (y + 0.5f));

				float d0 = distToSeg2D(px, py, x0, y0, x1, y1);
				float d1 = distToSeg2D(px, py, x1, y1, x2, y2);
				float d2 = distToSeg2D(px, py, x2, y2, x0, y0);
				float dMin = Mathf.Min(d0, Mathf.Min(d1, d2));

				float e0 = (x1 - x0) * (py - y0) - (y1 - y0) * (px - x0);
				float e1 = (x2 - x1) * (py - y1) - (y2 - y1) * (px - x1);
				float e2 = (x0 - x2) * (py - y2) - (y0 - y2) * (px - x2);
				bool inside = (e0 >= 0f && e1 >= 0f && e2 >= 0f);

				float sd = (inside ? -dMin : dMin) - cornerR;
				float alpha = Mathf.Clamp01(0.5f - sd / 1.45f);
				cols[y * sz + x] = new Color(1f, 1f, 1f, alpha);
			}
		}
		tex.SetPixels(cols);
		tex.Apply(false, true);
		return tex;
	}

	private static void drawSoftChevron(mGraphics g, int cx, int cy, bool pointUp, int rgb)
	{
		if (Event.current == null || Event.current.type != EventType.Repaint) return;
		if (s_texSoftTriUp == null) s_texSoftTriUp = bakeSoftTriangleTex(true);
		if (s_texSoftTriDown == null) s_texSoftTriDown = bakeSoftTriangleTex(false);

		int z = System.Math.Max(1, mGraphics.zoomLevel);
		Texture2D tex = pointUp ? s_texSoftTriUp : s_texSoftTriDown;
		Color fg = new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 0.98f);
		float tx = g.getTranslateX() * z;
		float ty = g.getTranslateY() * z;
		float sz = 10.5f * z;
		float rx = cx * z + tx - sz * 0.5f;
		float ry = cy * z + ty - sz * 0.5f;

		GUI.DrawTexture(new Rect(rx, ry + Mathf.Max(0.8f, 0.35f * z), sz, sz), tex, ScaleMode.StretchToFill, true, 0f,
			new Color(0f, 0f, 0f, 0.45f), Vector4.zero, 0f);
		GUI.DrawTexture(new Rect(rx, ry, sz, sz), tex, ScaleMode.StretchToFill, true, 0f,
			fg, Vector4.zero, 0f);
	}

	private void paintNhiemVuDoiPanel(mGraphics g, int startX, ref int startY)
	{
		nvdTabIdx = 1;
		const int collapsedHeaderW = 20;
		const int expandedHeaderW = 54;
		const int headerH = 18;
		const int contentGap = 4;
		const int belowContentGap = 4;

		int panelX = 6;
		int panelY = startY + 17;
		nvdX = panelX;
		nvdY = panelY;

		int curHeaderW = nvdExpanded ? expandedHeaderW : collapsedHeaderW;
		bool headerPressed = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(panelX, panelY, curHeaderW, headerH);
		g.fillRoundRectAlpha(panelX, panelY + 1, curHeaderW, headerH, 7, 0x000000, 0.38f);
		g.fillRoundRectAlpha(panelX, panelY, curHeaderW, headerH, 7,
			headerPressed ? Paint.OBSIDIAN_CARD_ACTIVE : (nvdExpanded ? Paint.OBSIDIAN_HEADER_BG : Paint.OBSIDIAN_BG), 0.92f);
		g.setColor(nvdExpanded ? 0xCFA95B : 0x8C7955);
		g.drawRoundRect(panelX, panelY, curHeaderW, headerH, 7, 7);

		if (!nvdExpanded)
		{
			// Khi thu gọn: chỉ hiển thị gọn 1 nút nhỏ chứa icon tam giác (không hiện chữ "Đội")
			drawSoftChevron(g, panelX + curHeaderW / 2, panelY + headerH / 2, false, 0xF5D98E);
			startY = panelY + headerH - 12;
			return;
		}

		mFont.tahoma_7b_yellow.drawStringVCenter(g, "Đội", panelX + 8, panelY, headerH, mFont.LEFT);
		drawSoftChevron(g, panelX + curHeaderW - 10, panelY + headerH / 2, true, 0xF5D98E);

		// Panel Đội — bo tròn mềm mại, viền tinh tế, nền tối bán trong suốt đồng bộ Chat & X6
		int contentW = 104;
		int contentH = (vParty.size() == 0) ? 28 : (vParty.size() * 19 + ((vParty.size() < 6) ? 22 : 6));
		int contentX = panelX;
		int contentY = panelY + headerH + contentGap;

		g.fillRoundRectAlpha(contentX, contentY + 1, contentW, contentH, 10, 0x000000, 0.34f);
		g.fillRoundRectAlpha(contentX, contentY, contentW, contentH, 10, Paint.OBSIDIAN_BG, 0.82f);
		g.setColor(0x8C7852);
		g.drawRoundRect(contentX, contentY, contentW, contentH, 10, 10);

		paintNhiemVuDoiPartyContent(g, contentX + 4, contentY + 3, contentW - 8, contentH - 6);

		startY = contentY + contentH + belowContentGap - 15;
	}

	private void paintNhiemVuDoiPartyContent(mGraphics g, int x, int y, int w, int h)
	{
		g.setClip(x - 2, y - 1, w + 4, h + 2);
		if (vParty.size() == 0)
		{
			int bx = x + 1, by = y + 1, bw = w - 2, bh = h - 2;
			bool pressed = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(bx, by, bw, bh);
			g.fillRoundRectAlpha(bx, by, bw, bh, 7, pressed ? 0x573C16 : 0x3A2810, 0.94f);
			g.setColor(0xE8BC58);
			g.drawRoundRect(bx, by, bw, bh, 7, 7);
			// Centered '+' icon + label "Tạo nhóm"
			int cy = by + bh / 2;
			g.setColor(0xFFE382);
			g.fillRect(bx + 12, cy - 3, 2, 7);
			g.fillRect(bx + 10, cy - 1, 7, 2);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, "Tạo nhóm", bx + 23, by, bh, mFont.LEFT);
			g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
			return;
		}
		int rowH = 19;
		int btnH = (vParty.size() < 6) ? 18 : 0;
		int maxLine = System.Math.Max(0, (h - btnH) / rowH);
		for (int i = 0; i < vParty.size() && i < maxLine; i++)
		{
			Party party = (Party)vParty.elementAt(i);
			int rowY = y + i * rowH + 1;
			int iconX = x + 6;
			int iconY = rowY + 8;
			if (party.c != null)
			{
				mFont font = (party.c == Char.getMyChar()) ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
				string lvl = " (" + party.c.clevel + ")";
				int lvlW = font.getWidth(lvl);
				string drawName = trimNhiemVuDoiText(font, party.name, w - 18 - lvlW) + lvl;
				font.drawString2(g, drawName, x + 15, rowY - 3, 0, 6.2f);
				paintNhiemVuDoiPartyHp(g, party.c, iconX + 9, rowY + 9);
				SmallImage.drawSmallImage(g, party.iconId, iconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
			else
			{
				string drawName = trimNhiemVuDoiText(mFont.tahoma_7_green, party.name, w - 18);
				mFont.tahoma_7_green.drawString2(g, drawName, x + 15, rowY - 3, 0, 6.2f);
				SmallImage.drawSmallImage(g, party.iconId, iconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
		paintNhiemVuDoiPartyFlag(g, x + w, y + 2);
		if (vParty.size() < 6)
		{
			int addY = y + System.Math.Min(vParty.size(), maxLine) * rowH + 1;
			int addH = 16;
			bool addPress = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, addY, w, addH);
			g.fillRoundRectAlpha(x, addY, w, addH, 6, addPress ? 0x293347 : 0x19202E, 0.92f);
			g.setColor(0x6D7E9B);
			g.drawRoundRect(x, addY, w, addH, 6, 6);
			int cy = addY + addH / 2;
			g.setColor(0xFFE082);
			g.fillRect(x + 7, cy - 3, 2, 6);
			g.fillRect(x + 5, cy - 1, 6, 2);
			mFont.tahoma_7_white.drawStringVCenter(g, "Thêm thành viên", x + 15, addY, addH, mFont.LEFT);
		}
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
	}

	private void paintNhiemVuDoiPartyFlag(mGraphics g, int rightX, int y)
	{
		if (imgFlagKey != null)
		{
			g.drawImage(imgFlagKey, rightX - mGraphics.getImageWidth(imgFlagKey), y, 0);
		}
	}

	private void paintNhiemVuDoiPartyHp(mGraphics g, Char c, int x, int y)
	{
		const int hpW = 62;
		int hpFill = (c.cMaxHP > 0) ? (c.cHP * hpW / c.cMaxHP) : 0;
		if (c.statusMe != 5 && c.statusMe != 14 && hpFill < 2)
		{
			hpFill = 2;
		}
		else if (c.statusMe == 5 || c.statusMe == 14)
		{
			hpFill = 0;
		}
		if (hpFill > hpW)
		{
			hpFill = hpW;
		}
		g.fillRoundRectAlpha(x, y, hpW, 4, 4, 0x1A202C, 0.95f);
		if (hpFill > 0)
		{
			g.setColor(c.getClassColor());
			g.fillRoundRect(x, y, hpFill, 4, 4, 4);
		}
		g.setColor(0x3A455A);
		g.drawRoundRect(x, y, hpW, 4, 4, 4);
	}

	private string trimNhiemVuDoiText(mFont font, string text, int w)
	{
		if (font.getWidth(text) <= w) return text;
		string suffix = "...";
		int maxW = w - font.getWidth(suffix);
		while (text.Length > 0 && font.getWidth(text) > maxW)
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + suffix;
	}

	// Touch handler cho Panel Đội — gọi từ updatePointer()
	public void updatePointerNhiemVuDoi(ref bool flag)
	{
		if (!GameCanvas.isTouch || isPaintPopup() || GameCanvas.currentDialog != null) return;

		nvdTabIdx = 1;
		int curHeaderW = nvdExpanded ? 54 : 20;
		const int headerH = 18;
		const int contentGap = 4;

		int startX = nvdX;
		int startY = nvdY;

		// Header toggle pill
		if (GameCanvas.isPointerHoldIn(startX, startY, curHeaderW, headerH))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				nvdExpanded = !nvdExpanded;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			return;
		}

		if (!nvdExpanded) return;

		int contentW = 104;
		int contentH = (vParty.size() == 0) ? 28 : (vParty.size() * 19 + ((vParty.size() < 6) ? 22 : 6));
		int contentX = startX;
		int contentY = startY + headerH + contentGap;
		int paintX = contentX + 4;
		int paintY = contentY + 3;
		int paintW = contentW - 8;
		int paintH = contentH - 6;

		if (GameCanvas.isPointerHoldIn(contentX, contentY, contentW, contentH))
		{
			flag = true;
		}

		if (vParty.size() == 0)
		{
			if (GameCanvas.isPointerHoldIn(contentX, contentY, contentW, contentH) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				Service.gI().createParty();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				flag = true;
			}
		}
		else
		{
			int partyRowH = 19;
			int addBtnH = (vParty.size() < 6) ? 18 : 0;
			int maxLine = System.Math.Max(0, (paintH - addBtnH) / partyRowH);
			int addY = paintY + System.Math.Min(vParty.size(), maxLine) * partyRowH + 1;
			if (vParty.size() < 6 && GameCanvas.isPointerHoldIn(paintX, addY, paintW, 16) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				if (Char.getMyChar().charFocus != null && !Char.getMyChar().charFocus.isNhanbanz())
				{
					Service.gI().addParty(Char.getMyChar().charFocus.cName);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				flag = true;
			}
		}
	}

	// ==========================================================
	// Bảng Danh Sách Nhân Vật trên màn hình chính (hoạt động đồng nhất cả 6 cửa sổ X6)
	// ==========================================================
	private Scroll hudCharScroll = new Scroll();

	private bool getHudCharListLayout(MyVector filtered, out int cardX, out int cardY, out int cardW, out int cardH,
		out int listX, out int listY, out int listW, out int listH, out int rowPitch)
	{
		cardW = 71; // 3/5 bề rộng 118px cũ, tương đồng 70px của X6 Tab
		rowPitch = 14;
		const int headerH = 14;
		const int pad = 3;

		int safeRight = GameCanvas.getSafeInsetRight();
		cardX = GameCanvas.w - safeRight - cardW - 4;
		cardY = ((!GameCanvas.isKiemduyet) ? Info.hI : 16) + TileMap.hMiniMap + 4 + VecTime.size() * 18;

		// Điểm kịch dưới tối đa nằm trên đỉnh nút đổi mục tiêu 3 màu (yTG) 6px
		int targetTopY = (yTG > 0) ? yTG : (GameCanvas.h - 133);
		int maxBottom = targetTopY - 6;

		int count = (filtered != null) ? filtered.size() : 0;
		int availListH = maxBottom - (cardY + headerH + pad + 1);
		if (count <= 0 || availListH < rowPitch)
		{
			cardH = 0;
			listX = listY = listW = listH = 0;
			return false;
		}

		int maxRowsFit = System.Math.Max(1, availListH / rowPitch);
		int visRows = System.Math.Min(count, maxRowsFit);
		listH = visRows * rowPitch;
		cardH = headerH + listH + pad + 1;
		listX = cardX + pad;
		listY = cardY + headerH;
		listW = cardW - pad * 2;
		return true;
	}

	private void paintHudCharList(mGraphics g)
	{
		if (!nhanvat || isPaintPopup() || (GameCanvas.menu != null && GameCanvas.menu.showMenu)
			|| FeaturePanel.isShow || GameCanvas.currentDialog != null || global::TouchKeyLayout.IsEditing)
		{
			return;
		}
		MyVector filtered = getFilteredCharsInMap();
		int count = filtered.size();
		if (count <= 0) return;

		int cardX, cardY, cardW, cardH, listX, listY, listW, listH, rowPitch;
		if (!getHudCharListLayout(filtered, out cardX, out cardY, out cardW, out cardH,
			out listX, out listY, out listW, out listH, out rowPitch))
		{
			return;
		}

		resetTranslate(g);

		// Vẽ đường chỉ hướng tới nhân vật đang focus (so sánh bằng charID chuẩn) trước khi setClip
		Char myChar = Char.getMyChar();
		int focusedId = (myChar != null && myChar.charFocus != null) ? myChar.charFocus.charID : -1;
		if (myChar != null && myChar.charFocus != null && focusedId != -1)
		{
			for (int k = 0; k < count; k++)
			{
				Char fc = (Char)filtered.elementAt(k);
				if (fc != null && fc.charID == focusedId)
				{
					g.setColor(0xF5C842);
					g.drawLine(myChar.cx - cmx, myChar.cy - cmy + 1, fc.cx - cmx, fc.cy - cmy);
					break;
				}
			}
		}

		// Khung bảng xanh đen obsidian + bo góc + viền vàng đồng chuẩn X6 Tab
		g.fillRoundRectAlpha(cardX, cardY + 1, cardW, cardH, 7, 0x000000, 0.46f);
		g.fillRoundRectAlpha(cardX, cardY, cardW, cardH, 7, Paint.OBSIDIAN_BG, 0.93f);
		g.fillRoundRectAlpha(cardX + 1, cardY + 1, cardW - 2, 13, 6, Paint.OBSIDIAN_HEADER_BG, 0.78f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(cardX, cardY, cardW, cardH, 7, 7);

		string headerStr = "Trong khu (" + count + ")";
		if (mFont.tahoma_7_yellow.getWidth(headerStr) > cardW - 6)
		{
			headerStr = "Khu (" + count + ")";
		}
		mFont.tahoma_7_yellow.drawString2(g, headerStr, cardX + cardW / 2, cardY + 1, mFont.CENTER, 5.9f);

		if (hudCharScroll == null) hudCharScroll = new Scroll();
		hudCharScroll.suppressScrollbar = true;
		hudCharScroll.setStyle(count, rowPitch, listX, listY, listW, listH, true, 1);
		hudCharScroll.setClip(g, listX, listY, listW, listH);

		bool needScrollBar = (count * rowPitch > listH);
		int pillW = needScrollBar ? (listW - 3) : listW;
		const int pillH = 12;

		for (int i = 0; i < count; i++)
		{
			Char c = (Char)filtered.elementAt(i);
			if (c == null) continue;
			int ry = listY + i * rowPitch + 1;
			if (ry + pillH < listY + hudCharScroll.cmy - 2 || ry > listY + hudCharScroll.cmy + listH + 2)
			{
				continue;
			}

			bool isFocused = (myChar != null && myChar.charFocus != null && myChar.charFocus.charID == c.charID);
			if (isFocused)
			{
				g.fillRoundRectAlpha(listX, ry, pillW, pillH, 4, 0x2E2312, 0.96f);
				g.setColor(0xFAD161);
				g.drawRoundRect(listX, ry, pillW, pillH, 4, 4);
			}
			else
			{
				g.fillRoundRectAlpha(listX, ry, pillW, pillH, 4, 0x181E2C, 0.88f);
				g.setColor(c.getClassColor());
				g.fillRect(listX + 2, ry + 3, 2, pillH - 6);
				g.setColor(0x525F78);
				g.drawRoundRect(listX, ry, pillW, pillH, 4, 4);
			}

			string rawName = c.cName ?? string.Empty;
			string lvTag = " [" + c.clevel + "]";
			mFont rowFont = isFocused ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
			string displayLine = trimNhiemVuDoiText(rowFont, rawName, System.Math.Max(16, pillW - 8 - rowFont.getWidth(lvTag) + 10)) + lvTag;
			if (rowFont.getWidth(displayLine) > pillW + 6)
			{
				displayLine = trimNhiemVuDoiText(rowFont, rawName, System.Math.Max(14, pillW - 10));
			}
			int textX = isFocused ? (listX + 3) : (listX + 6);
			rowFont.drawString2(g, displayLine, textX, ry, 0, 5.6f);
		}

		resetTranslate(g);
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

		if (needScrollBar && hudCharScroll.cmyLim > 0)
		{
			int barTrackH = listH - 2;
			int thumbH = System.Math.Max(8, barTrackH * listH / (count * rowPitch));
			int thumbY = listY + 1 + (barTrackH - thumbH) * System.Math.Max(0, System.Math.Min(hudCharScroll.cmy, hudCharScroll.cmyLim)) / hudCharScroll.cmyLim;
			g.fillRoundRectAlpha(cardX + cardW - 3, thumbY, 2, thumbH, 2, 0xD9B368, 0.80f);
		}
	}

	public void updatePointerHudCharList(ref bool flag)
	{
		if (!GameCanvas.isTouch || !nhanvat || isPaintPopup() || (GameCanvas.menu != null && GameCanvas.menu.showMenu)
			|| FeaturePanel.isShow || GameCanvas.currentDialog != null || global::TouchKeyLayout.IsEditing)
		{
			return;
		}
		MyVector filtered = getFilteredCharsInMap();
		if (filtered.size() <= 0) return;

		int cardX, cardY, cardW, cardH, listX, listY, listW, listH, rowPitch;
		if (!getHudCharListLayout(filtered, out cardX, out cardY, out cardW, out cardH,
			out listX, out listY, out listW, out listH, out rowPitch))
		{
			return;
		}

		if (hudCharScroll == null) hudCharScroll = new Scroll();
		hudCharScroll.setStyle(filtered.size(), rowPitch, listX, listY, listW, listH, true, 1);

		bool pointerInside = GameCanvas.isPointerHoldIn(cardX, cardY, cardW, cardH);
		ScrollResult sr = hudCharScroll.updateKey();
		if (pointerInside || sr.isDowning || sr.isFinish)
		{
			flag = true;
			if (sr.isFinish && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease
				&& sr.selected >= 0 && sr.selected < filtered.size())
			{
				Char target = (Char)filtered.elementAt(sr.selected);
				if (target != null)
				{
					Sound.play(Sound.MBClick, 0.5f);
					Char myChar = Char.getMyChar();
					myChar.mobFocus = null;
					myChar.npcFocus = null;
					myChar.itemFocus = null;
					myChar.charFocus = target;
					cLastFocusID = target.charID;
					Char.Move(target.cx, target.cy);
					ChatPopup.addChatPopupMultiLine("[GameKK] Tới " + target.cName, 1000, myChar);
				}
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}
	}

	private void handleCustomMenuClick(string label)
	{
		isMenuCustomOpen = false;
		if (label.Equals("NPC")) doNPC();
		else if (label.Equals("Lật hình")) actionPerform(110021, null);
		else if (label.Equals("Auto NV")) doAutoNVHN();
		else if (label.Equals("Chỉnh Phím"))
		{
			global::TouchKeyLayout.OpenEditor();
		}
		else if (label.Equals("Cài Đặt")) doOpenUI(40);
		else if (label.Equals("Treo OFF")) OfflineAutoScr.requestOpen();
	}

	private void doTestParty()
	{
		GameScr.vParty.removeAllElements();
		for (int i = 0; i < 6; i++)
		{
			Party p = new Party(i, (sbyte)(i % 7), "mem " + (i + 1), false);
			GameScr.vParty.addElement(p);
		}
	}

	private MyVector getCustomMenuLabels()
	{
		MyVector vLabels = new MyVector();
		vLabels.addElement("NPC");
		vLabels.addElement("Lật hình");
		if (TileMap.mapID == 1 || TileMap.mapID == 27 || TileMap.mapID == 72)
		{
			vLabels.addElement("Auto NV");
		}
		if (!Main.isPC)
		{
			vLabels.addElement("Chỉnh Phím");
		}
		vLabels.addElement("Cài Đặt");
		vLabels.addElement("Treo OFF");
		return vLabels;
	}

	private void doNPC()
	{
		resetButton();
		isPaintNpcList = true;
		indexRow = 0;
		_lastNpcTapRow = -1;
		_lastNpcTapMs = 0L;
		scrMain.clear();
		setPopupSize(FRAME_M_W, FRAME_M_H);
		left = (getUniqueNpcsInMap().size() > 0) ? new Command("Di chuyển", 15163) : null;
		center = null;
		right = cmdCloseAll;
	}
	private void doAutoNhom() { }

	private void doAutoNVHN()
	{
		Handle.ATNVHN();
		InfoMe.addInfo("Bật Auto NVHN", 20, mFont.tahoma_7_yellow);
	}

	private void doVaoVDMQ() { }
	private void doDongBo() { }

	private void doToggleHideMount()
	{
		Char myChar = Char.getMyChar();
		if (!myChar.isHaveWolf() && !myChar.isHaveMoto() && !myChar.isHaveNewMount())
		{
			InfoMe.addInfo("Bạn chưa có thú cưỡi", 20, mFont.tahoma_7_yellow);
		}
		else
		{
			isHideMount = !isHideMount;
			if (isHideMount)
			{
				myChar.isWolf = false;
				myChar.isMoto = false;
				myChar.isNewMount = false;
				InfoMe.addInfo("Đã ẩn thú cưỡi", 20, mFont.tahoma_7_yellow);
			}
			else
			{
				InfoMe.addInfo("Đã hiện thú cưỡi", 20, mFont.tahoma_7_yellow);
			}
		}
	}

	private void doJumpToFocus()
	{
		Char myChar = Char.getMyChar();
		Char charFocus = myChar.charFocus;
		Mob mobFocus = myChar.mobFocus;
		Npc npcFocus = myChar.npcFocus;
		if (charFocus != null)
		{
			Char.Move(charFocus.cx, charFocus.cy);
			
		}
		else if (mobFocus != null)
		{
			Char.Move(mobFocus.x, mobFocus.y);
			
		}
		else if (npcFocus != null)
		{
			Char.Move(npcFocus.cx, npcFocus.cy);
			
		}
		
	}

	public void updateScrollChatSummary()
	{
		if (scrollChatSummary == null)
		{
			scrollChatSummary = new Scroll();
		}
		int nItem = ChatManager.gI().recentChats.size();
		int itemSize = mFont.tahoma_7.getHeight();
		int w = getChatSummaryW();
		int x = getChatSummaryX();
		int h = (isExpandChat ? 53 : 29);
		int y = getChatSummaryY(h);
		scrollChatSummary.setStyle(nItem, itemSize, x, y + 2, w - 18, h - 4, true, 1);
		if (!scrollChatSummary.pointerIsDowning)
		{
			scrollChatSummary.cmtoY = scrollChatSummary.cmyLim;
		}
	}

	private void paintChatSummary(mGraphics g)
	{   
		if (!isPaintChatSummary) return;
		if (scrollChatSummary == null)
		{
			updateScrollChatSummary();
		}
		
		int w = getChatSummaryW();
		int h = (isExpandChat ? 53 : 29);
		int x = getChatSummaryX();
		int y = getChatSummaryY(h);

		ScrollResult res = null;
		if (isExpandChat)
		{
			res = scrollChatSummary.updateKey();
			scrollChatSummary.updatecm();
		}

		// Sleek translucent dark glass panel with rounded corners & refined warm border
		g.fillRoundRectAlpha(x, y + 1, w, h, 10, 0x000000, 0.30f);
		g.fillRoundRectAlpha(x, y, w, h, 10, Paint.OBSIDIAN_BG, 0.78f);
		g.setColor(0x8C7955);
		g.drawRoundRect(x, y, w, h, 10, 10);

		// Soft balanced corner expand button (^) / (v)
		int expS = 13;
		int expX = x + w - expS - 3;
		int expY = y + 3;
		bool expHeld = GameCanvas.isPointerDown && GameCanvas.isPoint(expX - 3, expY - 2, expS + 6, expS + 5);
		g.fillRoundRectAlpha(expX, expY, expS, expS, 6, expHeld ? 0x33405A : 0x1B2231, 0.92f);
		g.setColor(0xC9A75E);
		g.drawRoundRect(expX, expY, expS, expS, 6, 6);
		drawSoftChevron(g, expX + expS / 2, expY + expS / 2, !isExpandChat, 0xF7DF9A);

		MyVector recentChats = ChatManager.gI().recentChats;
		if (recentChats.size() > 0)
		{
			g.setClip(x + 3, y + 2, System.Math.Max(10, w - expS - 9), h - 4);
			int itemH = mFont.tahoma_7.getHeight();
			int yStart = y + 2;

			if (isExpandChat)
			{
				g.translate(0, -scrollChatSummary.cmy);
				for (int i = 0; i < recentChats.size(); i++)
				{
					ChatSummaryLine chatSummaryLine = (ChatSummaryLine)recentChats.elementAt(i);
					int yLine = yStart + i * itemH;
					drawChatLine(g, chatSummaryLine, x + 4, yLine);
				}
				g.translate(0, scrollChatSummary.cmy);
			}
			else
			{
				int num = ((recentChats.size() > 2) ? 2 : recentChats.size());
				for (int j = 0; j < num; j++)
				{
					ChatSummaryLine chatSummaryLine2 = (ChatSummaryLine)recentChats.elementAt(recentChats.size() - num + j);
					int yLine2 = yStart + j * itemH;
					drawChatLine(g, chatSummaryLine2, x + 4, yLine2);
				}
			}
			GameCanvas.resetTrans(g);
		}
		bool isMenuBlockingChatClick = GameCanvas.menu != null && GameCanvas.menu.showMenu && GameCanvas.isPoint(GameCanvas.menu.menuX, GameCanvas.menu.menuY, GameCanvas.menu.w, GameCanvas.menu.menuH);
		if (!isMenuBlockingChatClick)
		{
			if (GameCanvas.isPointerClick && GameCanvas.isPoint(expX - 5, expY - 3, expS + 8, expS + 8))
			{
				isExpandChat = !isExpandChat;
				updateScrollChatSummary();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
			else if (GameCanvas.isPointerClick && GameCanvas.isPoint(x, y, w, h))
			{
				if (!isExpandChat || (res != null && res.isFinish))
				{
					doTinNhan();
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
		}
	}

	private void drawChatLine(mGraphics g, ChatSummaryLine line, int x, int y)
	{
		int num = x;
		if (!string.IsNullOrEmpty(line.prefix))
		{
			mFont font = getFontSummary(line.colorPrefix);
			font.drawString(g, line.prefix, num, y, 0);
			num += font.getWidth(line.prefix) + 2;
		}
		if (!string.IsNullOrEmpty(line.sender) && !line.sender.Equals(""))
		{
			string text = "@" + line.sender + ": ";
			mFont font2 = getFontSummary(line.colorSender);
			font2.drawString(g, text, num, y, 0);
			num += font2.getWidth(text);
		}
		TinNhan.DrawTextWithEmoji(g, line.content, num, y, 0, getFontSummary(line.colorContent), 26);
	}

	private mFont getFontSummary(sbyte id)
	{
		switch (id)
		{
		case 9:
			return mFont.tahoma_7_blue1;
		case 10:
			return mFont.tahoma_7_white;
		case 11:
			return mFont.tahoma_7_yellow;
		case 12:
			return mFont.tahoma_7_grey;
		case 13:
			return mFont.tahoma_7_red;
		case 14:
			return mFont.tahoma_7_blue;
		case 15:
			return mFont.tahoma_7_green;
		default:
			return mFont.tahoma_7_white;
		}
	}

	public bool isPcLevelSmall()
	{
		if (Char.getMyChar().ctaskId > 1)
		{
			return true;
		}
		return false;
	}

	

	private void paintInfoBar(mGraphics g)
	{
		if (GameCanvas.isTouch)
		{
			resetTranslate(g);
			loadInforBar();
			int num = Char.getMyChar().cHP * hpBarW / Char.getMyChar().cMaxHP;
			int w = Char.getMyChar().cMP * mpBarW / Char.getMyChar().cMaxMP;
			int w2 = (int)(Char.getMyChar().cExpR * expBarW / exps[Char.getMyChar().clevel]);
			if (num > hpBarW)
			{
				num = 0;
			}
			g.setColor(6191872);
			g.fillRect(0, hpBarY - 10, expBarW, 3);
			g.setColor(6350080);
			g.fillRect(0, hpBarY - 10, w2, 3);
			g.setColor(7020544);
			g.fillRect(0, hpBarY - 10, expBarW, 1);
			g.fillRect(0, hpBarY - 7, expBarW, 1);
			for (int i = 0; i < 10; i++)
			{
				g.fillRect(i * expBarW / 10 - 1, hpBarY - 10, 1, 3);
			}
			g.setColor(0, 0.8f);
			g.fillRect(hpBarX - 1, hpBarY, wColoerMp, hColorMp);
			g.setColor(15007764);
			g.fillRect(hpBarX, hpBarY, num, 9);
			g.setColor(0, 0.8f);
			g.fillRect(hpBarX - 28, hpBarY + 13, wColoerMp, hColorMp);
			g.setColor(21989);
			g.fillRect(hpBarX, hpBarY + 16, w, 7);
			g.drawImage(imgTopBar, 0, hpBarY - 7, 0);
			mFont.number_white.drawString(g, string.Empty + Char.getMyChar().cHP, hpBarX + hpBarW / 2 - 30, hpBarY + 1, 0);
			mFont.number_white.drawString(g, string.Empty + Char.getMyChar().cMP, hpBarX + hpBarW / 2 - 30, hpBarY + 16, 0);
			mFont.bigNumber_yellow.drawString(g, string.Empty + Char.getMyChar().clevel, hpBarX - 25, hpBarY + 1, 2);
			long num2 = 0L;
			num2 = ((Char.getMyChar().cExpDown <= 0) ? (Char.getMyChar().cExpR * 10000 / exps[Char.getMyChar().clevel]) : (Char.getMyChar().cExpDown * 10000 / exps[Char.getMyChar().clevel]));
			int num3 = (int)(num2 % 100);
			mFont.number_white.drawString(g, ((Char.getMyChar().cExpDown <= 0) ? (string.Empty + num2 / 100) : ("-" + num2 / 100)) + "." + ((num3 >= 10) ? (string.Empty + num3) : ("0" + num3)) + "%", hpBarX - 25, hpBarY + 20, 2);
		}
	}

	private void paintSelectedSkill(mGraphics g)
	{
		if (hudButtonTab == 1)
		{
			return;
		}
		if (GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup() || center == cmdDead || (GameCanvas.isTouch && Char.getMyChar().vSkill.size() < 2) || !isPaintSelectSkill)
		{
			return;
		}
		for (int i = 1; i < onScreenSkill.Length; i++)
		{
			int num = xSkill + xS[i];
			int num2 = yS[i];
			if (GameCanvas.isTouchControlSmallScreen)
			{
				if (Info.hI > 0)
				{
					yS[i] = 55 + Info.hI;
				}
				else
				{
					yS[i] = 55;
				}
			}
			if (GameCanvas.isTouch && GameCanvas.isTouchControl)
			{
				g.drawImage(imgButton, num, num2, 0);
			}
			else
			{
				g.setColor(16764040);
				g.drawRect(num, num2, 34, 32);
			}
			Skill skill = onScreenSkill[i];

			if (!GameCanvas.isTouch)
			{
				g.setColor(0);
				g.fillRect(num, num2, 34, 32);
			}
			if (skill == null)
			{
				continue;
			}
			if (i == selectedIndexSkill)
			{
				g.drawImage(imgButton2, num, num2, 0);
			}
			skill.paint(num + 17, num2 + 16, g);
			if (Main.isPC)
			{
				int num3 = i + ((!GameCanvas.isChangMapKey) ? 1 : 6);
				if (num3 >= 10)
				{
					num3 = 0;
				}
				mFont.numberb_white.drawString(g, num3 + string.Empty, xSkill + xS[i] + 11, yS[i] - mFont.numberb_white.getHeight() - 2, 0);
			}
		}
	}

	public void paintOpen(mGraphics g)
	{
		if (isstarOpen)
		{
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			g.fillRect(0, 0, GameCanvas.w, moveUp);
			g.setColor(10275899);
			g.fillRect(0, moveUp - 1, GameCanvas.w, 1);
			g.fillRect(0, moveDow + 1, GameCanvas.w, 1);
		}
	}

	public static void startFlyText(string flyString, int x, int y, int dx, int dy, int color)
	{
		int len = flyTextState.Length;
		int num = -1;
		int oldestIdx = 0;
		int oldestState = -1;
		for (int i = 0; i < len; i++)
		{
			if (flyTextState[i] == -1)
			{
				num = i;
				break;
			}
			if (flyTextState[i] > oldestState)
			{
				oldestState = flyTextState[i];
				oldestIdx = i;
			}
		}
		if (num == -1)
		{
			num = oldestIdx;
		}
		int adjY = y;
		for (int step = 0; step < 3; step++)
		{
			bool clash = false;
			for (int j = 0; j < len; j++)
			{
				if (j != num && flyTextState[j] >= 0 && flyTextState[j] < 10 && Res.abs(flyTextX[j] - x) < 20 && Res.abs(flyTextY[j] - adjY) < 10)
				{
					clash = true;
					break;
				}
			}
			if (!clash)
			{
				break;
			}
			adjY -= 9;
		}
		flyTextColor[num] = color;
		flyTextString[num] = flyString;
		flyTextX[num] = x;
		flyTextY[num] = adjY;
		flyTextDx[num] = dx;
		flyTextDy[num] = dy;
		flyTextState[num] = 0;
	}

	public static void updateFlyText()
	{
		int len = flyTextState.Length;
		for (int i = 0; i < len; i++)
		{
			if (flyTextState[i] != -1)
			{
				flyTextState[i] += Res.abs(flyTextDy[i]);
				if (flyTextState[i] > 40)
				{
					flyTextState[i] = -1;
				}
				flyTextX[i] += flyTextDx[i];
				flyTextY[i] += flyTextDy[i];
			}
		}
	}

	public static void paintFlyText(mGraphics g)
	{
		int len = flyTextState.Length;
		for (int i = 0; i < len; i++)
		{
			if (flyTextState[i] != -1 && GameCanvas.isPaint(flyTextX[i], flyTextY[i]))
			{
				if (g.drawGkkDamage(flyTextString[i], flyTextX[i], flyTextY[i], flyTextColor[i], flyTextState[i]))
				{
					continue;
				}
				if (flyTextColor[i] == mFont.RED)
				{
					mFont.bigNumber_red.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.YELLOW)
				{
					mFont.bigNumber_yellow.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.GREEN)
				{
					mFont.bigNumber_green.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.FATAL || flyTextColor[i] == mFont.PVP_FATAL)
				{
					mFont.bigNumber_red.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.FATAL_ME)
				{
					mFont.bigNumber_While.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER, mFont.numberb_red);
				}
				else if (flyTextColor[i] == mFont.MISS || flyTextColor[i] == mFont.PVP_MISS)
				{
					mFont.bigNumber_blue.drawString(g, "Né", flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.ORANGE || flyTextColor[i] == mFont.PVP_NORMAL)
				{
					mFont.bigNumber_orange.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER);
				}
				else if (flyTextColor[i] == mFont.ADDMONEY)
				{
					mFont.tahoma_7_yellow.drawString(g, flyTextString[i], flyTextX[i], flyTextY[i], mFont.CENTER, mFont.tahoma_7_red);
				}
				else if (flyTextColor[i] == mFont.MISS_ME)
				{
					mFont.bigNumber_red.drawString(g, "Né", flyTextX[i], flyTextY[i], mFont.CENTER);
				}
			}
		}
	}

	public static void startLanterns(int x, int y)
	{
		vLanterns.addElement(new Lanterns(x, y));
	}

	public static void paintLanterns(mGraphics g)
	{
		for (int i = 0; i < vLanterns.size(); i++)
		{
			((Lanterns)vLanterns.elementAt(i)).paint(g);
		}
	}

	public static void updateLanterns()
	{
		for (int i = 0; i < vLanterns.size(); i++)
		{
			((Lanterns)vLanterns.elementAt(i)).update();
			if (((Lanterns)vLanterns.elementAt(i)).isEnd)
			{
				vLanterns.removeElementAt(i);
			}
		}
	}

	public static void loadSplash()
	{
		if (imgSplash == null)
		{
			imgSplash = new Image[3];
			for (int i = 0; i < 3; i++)
			{
				imgSplash[i] = GameCanvas.loadImage("/e/sp" + i + string.Empty);
			}
		}
		splashX = new int[2];
		splashY = new int[2];
		splashState = new int[2];
		splashF = new int[2];
		splashDir = new int[2];
		splashState[0] = (splashState[1] = -1);
	}

	public static bool startSplash(int x, int y, int dir)
	{
		int num = ((splashState[0] != -1) ? 1 : 0);
		if (splashState[num] != -1)
		{
			return false;
		}
		splashState[num] = 0;
		splashDir[num] = dir;
		splashX[num] = x;
		splashY[num] = y;
		return true;
	}

	public static void updateSplash()
	{
		for (int i = 0; i < 2; i++)
		{
			if (splashState[i] != -1)
			{
				splashState[i]++;
				splashX[i] += splashDir[i] << 2;
				splashY[i]--;
				if (splashState[i] >= 6)
				{
					splashState[i] = -1;
				}
				else
				{
					splashF[i] = (splashState[i] >> 1) % 3;
				}
			}
		}
	}

	public static void paintSplash(mGraphics g)
	{
		for (int i = 0; i < 2; i++)
		{
			if (splashState[i] != -1)
			{
				if (splashDir[i] == 1)
				{
					g.drawImage(imgSplash[splashF[i]], splashX[i], splashY[i], 3);
				}
				else
				{
					g.drawRegion(imgSplash[splashF[i]], 0, 0, mGraphics.getImageWidth(imgSplash[splashF[i]]), mGraphics.getImageHeight(imgSplash[splashF[i]]), 2, splashX[i], splashY[i], 3);
				}
			}
		}
	}

	public void loadCmdBar()
	{
		hpBarX = 63;
		hpBarY = cmdBarY + 7;
		hpBarW = gW - 84 - 30 + 15;
		expBarW = gW - 44 - 4;
		hpBarH = 5;
		if (GameCanvas.w > 176)
		{
			hpBarW -= 50;
			expBarW -= 50;
			hpBarX += 15;
			hpBarW -= 15;
		}
		loadInforBar();
	}

	private void loadInforBar()
	{
		if (GameCanvas.isTouch)
		{
			hpBarW = 82;
			mpBarW = 57;
			hpBarX = 52;
			hpBarY = ((!GameCanvas.isKiemduyet) ? (10 + Info.hI) : 25);
			expBarW = gW - 61;
			int topY = (!GameCanvas.isKiemduyet) ? Info.hI : 16;
			int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
			getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
			menu.x = topCxMenu - 14;
			menu.y = topCy - 14;
			xInvBtn = topCxBag - 14;
			yInvBtn = topCy - 14;
			xC = topCxChat - 14;
			yC = topCy - 14;
			if (GameCanvas.isTouchControlSmallScreen)
			{
				menu.x = gW / 2 - 38;
				menu.y = gH - 34;
			}
			TileMap.setPosMiniMap(GameCanvas.w - 60, topY, 60, 42);
		}
	}

	public void paintTrangbi(mGraphics g)
	{
		if (indexMenu != 4)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		g.setColor(Paint.COLORBACKGROUND);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		if (currentCharViewInfo.arrItemBody == null)
		{
			GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
			mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + popupW / 2, popupY + 90, 2);
			return;
		}

		int num = indexSize - 2;
		int num2 = 0;
		int stepY = num + 3;

		// Vertically center the item grid within the left panel frame
		int frameTop = popupY + 33;
		int frameH = popupH - 40;
		int totalItemsH = 5 * stepY + num;
		int verticalMargin = (frameH - totalItemsH) / 2;
		int itemStartY = frameTop + verticalMargin;

		// Expand left panel so horizontal margins = vertical margins
		int itemGridW = 6 * (num + 3);
		int itemLeftCol = popupX + 2 + verticalMargin;
		int itemRightEdge = itemLeftCol + itemGridW - 2;
		int rightColX = popupX + 2 * verticalMargin + itemGridW - 2;

		int gW2Local = (itemLeftCol + itemRightEdge) / 2;

		// X6 Obsidian layered sub-boxes for left & right columns (drawn behind slots & character)
		Paint.PaintObsidianSubBox(g, popupX + 3, frameTop, rightColX - popupX - 2, frameH, 6);
		Paint.PaintObsidianSubBox(g, rightColX + 3, frameTop, popupW - (rightColX - popupX) - 7, frameH, 6);

		for (int i = 0; i < 16; i++)
		{
			switch (i)
			{
			case 0:
			case 2:
			case 4:
			case 6:
			case 8:
			{
				int sx = itemLeftCol;
				int sy = itemStartY + i / 2 * stepY;
				Item bodyIt = currentCharViewInfo.arrItemBody[i + indextabTrangbi];
				Paint.PaintObsidianSlot(g, sx, sy, num, num, false, bodyIt != null && !bodyIt.isLock, 4);
				if (indextabTrangbi == 0 && bodyIt == null)
				{
					if (mResources.ITEMNAME[i].Length > 1)
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][0], sx + num / 2, sy + 2, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][1], sx + num / 2, sy + 11, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawStringVCenter(g, mResources.ITEMNAME[i][0], sx + num / 2, sy, num, mFont.CENTER);
					}
				}
				continue;
			}

			case 1:
			case 3:
			case 5:
			case 7:
			case 9:
			{
				int sx = itemRightEdge - num - 1;
				int sy = itemStartY + i / 2 * stepY;
				Item bodyIt = currentCharViewInfo.arrItemBody[i + indextabTrangbi];
				Paint.PaintObsidianSlot(g, sx, sy, num, num, false, bodyIt != null && !bodyIt.isLock, 4);
				if (indextabTrangbi == 0 && bodyIt == null)
				{
					if (mResources.ITEMNAME[i].Length > 1)
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][0], sx + num / 2, sy + 2, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][1], sx + num / 2, sy + 11, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawStringVCenter(g, mResources.ITEMNAME[i][0], sx + num / 2, sy, num, mFont.CENTER);
					}
				}
				continue;
			}
			}

			if (i != 9 && i != 10 && i != 11 && i != 12 && i != 13 && i != 14 && i != 15)
			{
				continue;
			}
			int sxBot = itemLeftCol + num2 * (num + 3);
			int syBot = itemStartY + 5 * stepY;
			Item botIt = currentCharViewInfo.arrItemBody[i + indextabTrangbi];
			Paint.PaintObsidianSlot(g, sxBot, syBot, num, num, false, botIt != null && !botIt.isLock, 4);
			if (indextabTrangbi == 0 && botIt == null)
			{
				if (mResources.ITEMNAME[i].Length > 1)
				{
					mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][0], sxBot + num / 2, syBot + 2, 2);
					mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[i][1], sxBot + num / 2, syBot + 11, 2);
				}
				else
				{
					mFont.tahoma_7_grey.drawStringVCenter(g, mResources.ITEMNAME[i][0], sxBot + num / 2, syBot, num, mFont.CENTER);
				}
			}
			num2++;
		}

		if (indextabTrangbi == 0)
		{
			for (int j = 0; j < 16; j++)
			{
				Item item = currentCharViewInfo.arrItemBody[j];
				if (item == null)
				{
					continue;
				}
				if (item.eff == null)
				{
					item.eff = efs[56];
				}
				if (item.indexUI == 0 || item.indexUI == 2 || item.indexUI == 4 || item.indexUI == 6 || item.indexUI == 8 || item.indexUI == 10)
				{
					int num5 = itemLeftCol;
					int slotY = itemStartY + item.indexUI / 2 * stepY;
					paintItem(g, item, num5 - 1, slotY - 1, 0, 1);
					Paint.PaintObsidianSlotBorder(g, num5, slotY, num, num, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num5, slotY);
					}
				}
				else if (item.indexUI == 1 || item.indexUI == 3 || item.indexUI == 5 || item.indexUI == 7 || item.indexUI == 9)
				{
					// === SỬA: dùng rightColX thay vì popupX + popupW - num - 5 ===
					int num6 = itemRightEdge - num - 1;
					int num7 = itemStartY + item.indexUI / 2 * stepY;
					paintItem(g, item, num6 - 1, num7 - 1, 0, 1);
					Paint.PaintObsidianSlotBorder(g, num6, num7, num, num, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num6, num7);
					}
				}
				else if (item.indexUI == 11 || item.indexUI == 12 || item.indexUI == 13 || item.indexUI == 14 || item.indexUI == 15)
				{
					if (item.indexUI == 10)
					{
						num2 = 1;
					}
					else if (item.indexUI == 11)
					{
						num2 = 2;
					}
					else if (item.indexUI == 12)
					{
						num2 = 3;
					}
					else if (item.indexUI == 13)
					{
						num2 = 4;
					}
					else if (item.indexUI == 14)
					{
						num2 = 5;
					}
					else if (item.indexUI == 15)
					{
						num2 = 6;
					}
					int slotX = itemLeftCol + (num2 - 1) * (num + 3);
					int num9 = itemStartY + 5 * stepY;
					paintItem(g, item, slotX - 1, num9 - 1, 0, 1);
					Paint.PaintObsidianSlotBorder(g, slotX, num9, num, num, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, slotX, num9);
					}
				}
				if (GameCanvas.gameTick % 4 == 0)
				{
					item.indexEff++;
					if (item.indexEff >= item.eff.arrEfInfo.Length)
					{
						item.indexEff = 0;
					}
				}
			}
		}

		if (indextabTrangbi > 0)
		{
			for (int k = 0; k < 16; k++)
			{
				Item item2 = currentCharViewInfo.arrItemBody[k + indextabTrangbi];
				if (item2 == null)
				{
					continue;
				}
				int num10 = item2.indexUI - 16;
				if (item2.eff == null)
				{
					item2.eff = efs[56];
				}
				switch (num10)
				{
				case 0:
				case 2:
				case 4:
				case 6:
				case 8:
				case 10:
				{
					int num13 = itemLeftCol;
					int slotY2 = itemStartY + num10 / 2 * stepY;
					paintItem(g, item2, num13 - 1, slotY2 - 1, 0, 1);
					Paint.PaintObsidianSlotBorder(g, num13, slotY2, num, num, !item2.isLock, 4);
					if (item2.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num13, slotY2);
					}
					break;
				}
				case 1:
				case 3:
				case 5:
				case 7:
				case 9:
				{
					// === SỬA: dùng rightColX thay vì popupX + popupW - num - 5 ===
					int num14 = itemRightEdge - num - 1;
					int num15 = itemStartY + num10 / 2 * stepY;
					paintItem(g, item2, num14 - 1, num15 - 1, 0, 1);
					Paint.PaintObsidianSlotBorder(g, num14, num15, num, num, !item2.isLock, 4);
					if (item2.isLock)
					{
						Paint.PaintObsidianLockBadge(g, num14, num15);
					}
					break;
				}
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				{
					switch (num10)
					{
					case 10:
						num2 = 1;
						break;
					case 11:
						num2 = 2;
						break;
					case 12:
						num2 = 3;
						break;
					case 13:
						num2 = 4;
						break;
					case 14:
						num2 = 5;
						break;
					case 15:
						num2 = 6;
						break;
					}
					int slotX2 = itemLeftCol + (num2 - 1) * (num + 3);
					int num12 = itemStartY + 5 * stepY;
					paintItem(g, item2, slotX2 - 1, num12 - 1, 0, 1);
					Paint.PaintObsidianSlotBorder(g, slotX2, num12, num, num, !item2.isLock, 4);
					if (item2.isLock)
					{
						Paint.PaintObsidianLockBadge(g, slotX2, num12);
					}
					break;
				}
				}
				if (GameCanvas.gameTick % 4 == 0)
				{
					item2.indexEff++;
					if (item2.indexEff >= item2.eff.arrEfInfo.Length)
					{
						item2.indexEff = 0;
					}
				}
			}
		}

		for (int l = 0; l < 16; l++)
		{
			if (indexTitle != 1 || l != indexSelect)
			{
				continue;
			}
			switch (l)
			{
			case 0:
			case 2:
			case 4:
			case 6:
			case 8:
				Paint.PaintObsidianSlotFocus(g, itemLeftCol, itemStartY + l / 2 * stepY, num, num, 4);
				continue;
			case 1:
			case 3:
			case 5:
			case 7:
			case 9:
				Paint.PaintObsidianSlotFocus(g, itemRightEdge - num - 1, itemStartY + l / 2 * stepY, num, num, 4);
				continue;
			}
			if (l == 9 || l == 10 || l == 11 || l == 12 || l == 13 || l == 14 || l == 15)
			{
				switch (l)
				{
				case 9:
					num2 = 0;
					break;
				case 10:
					num2 = 1;
					break;
				case 11:
					num2 = 2;
					break;
				case 12:
					num2 = 3;
					break;
				case 13:
					num2 = 4;
					break;
				case 14:
					num2 = 5;
					break;
				case 15:
					num2 = 6;
					break;
				}
				int focusBotX = itemLeftCol + (num2 - 1) * (num + 3);
				int focusBotY = itemStartY + 5 * stepY;
				Paint.PaintObsidianSlotFocus(g, focusBotX, focusBotY, num, num, 4);
			}
		}

		Part part = parts[currentCharViewInfo.head];
		Part part2 = parts[currentCharViewInfo.leg];
		Part part3 = parts[currentCharViewInfo.body];
		Part part4 = parts[currentCharViewInfo.wp];
		if (currentCharViewInfo.arrItemBody != null && currentCharViewInfo.arrItemBody[11] != null)
		{
			part = parts[currentCharViewInfo.arrItemBody[11].template.part];
		}
		if (part.pi == null || part.pi.Length < 8)
		{
			part = Char.getMyChar().getDefaultHead(Char.getMyChar().cgender);
		}
		else
		{
			for (int m = 0; m < part.pi.Length; m++)
			{
				if (part.pi[m] == null || !SmallImage.isExitsImage(part.pi[m].id))
				{
					part = Char.getMyChar().getDefaultHead(Char.getMyChar().cgender);
					break;
				}
			}
		}

		int[] classCoat = currentCharViewInfo.getClassCoat();
		int f = ((currentCharViewInfo.cp1 % 15 >= 5) ? 1 : 0);
		// Vertically center character directly inside the 5-row showcase area of the left Trang bị box
		int showcaseH = 4 * stepY + num;
		int showcaseCenterY = itemStartY + showcaseH / 2;
		int charFootY = showcaseCenterY + 18;

		if (currentCharViewInfo.ID_WEA_PONE > -1)
		{
			currentCharViewInfo.paintWeaponUIBot(g, gW2Local, charFootY, f);
		}
		if (currentCharViewInfo.ID_PP > -1)
		{
			currentCharViewInfo.paintPPUIBot(g, gW2Local, charFootY, f);
		}
		if (classCoat != null && currentCharViewInfo.ID_PP == -1)
		{
			if (Char.getMyChar().tickCoat == 0)
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 2, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
			else if (Char.getMyChar().tickCoat == 1)
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 9, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
			else if (Char.getMyChar().tickCoat == 2)
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 12, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
			else
			{
				SmallImage.drawSmallImage(g, classCoat[Char.getMyChar().tickCoat], gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx - 9, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy + 16, 0, 0);
			}
		}
		currentCharViewInfo.paintClanEffect(g, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx + 18, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy + 5);
		if (currentCharViewInfo.ID_WEA_PONE == -1)
		{
			SmallImage.drawSmallImage(g, part4.pi[Char.CharInfo[f][3][0]].id, gW2Local + Char.CharInfo[f][3][1] + part4.pi[Char.CharInfo[f][3][0]].dx, charFootY - Char.CharInfo[f][3][2] + part4.pi[Char.CharInfo[f][3][0]].dy, 0, 0);
		}
		if (currentCharViewInfo.ID_LEG > -1)
		{
			currentCharViewInfo.paintLegUI(g, gW2Local, charFootY, f);
		}
		else
		{
			SmallImage.drawSmallImage(g, part2.pi[Char.CharInfo[f][1][0]].id, gW2Local + Char.CharInfo[f][1][1] + part2.pi[Char.CharInfo[f][1][0]].dx, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy, 0, 0);
		}
		if (currentCharViewInfo.ID_Body > -1)
		{
			currentCharViewInfo.paintBodyUI(g, gW2Local, charFootY, f);
		}
		else
		{
			SmallImage.drawSmallImage(g, part3.pi[Char.CharInfo[f][2][0]].id, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx, charFootY - Char.CharInfo[f][2][2] + part3.pi[Char.CharInfo[f][2][0]].dy, 0, 0);
		}
		if (currentCharViewInfo.ID_HAIR > -1)
		{
			currentCharViewInfo.paintHeadUI(g, gW2Local, charFootY, f);
		}
		else
		{
			SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[f][0][0]].id, gW2Local + Char.CharInfo[f][0][1] + part.pi[Char.CharInfo[f][0][0]].dx, charFootY - Char.CharInfo[f][0][2] + part.pi[Char.CharInfo[f][0][0]].dy, 0, 0);
		}
		currentCharViewInfo.paintClanEffect(g, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx + 5, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy + 5);
		currentCharViewInfo.paintClanEffect2(g, gW2Local + Char.CharInfo[f][2][1] + part3.pi[Char.CharInfo[f][2][0]].dx + 22, charFootY - Char.CharInfo[f][1][2] + part2.pi[Char.CharInfo[f][1][0]].dy + 5);
		if (currentCharViewInfo.ID_PP > -1)
		{
			currentCharViewInfo.paintPPUITop(g, gW2Local, charFootY, f);
		}
		if (currentCharViewInfo.ID_WEA_PONE > -1)
		{
			currentCharViewInfo.paintWeaponUITop(g, gW2Local, charFootY, f);
		}

		int bgInforX = rightColX + 6;
		int bgInforY = popupY + 36;
		int bgInforW = popupX + popupW - bgInforX - 7;
		int bgInforH = 4 * stepY + num - 1;

		Paint.paintSubFrame(g, bgInforX - 1, bgInforY - 1, bgInforW + 2, bgInforH + 2, 6);
		paintMultiLine(g, mFont.tahoma_7_white, mResources.CHOOSE_ITEM, bgInforX + bgInforW / 2, bgInforY + bgInforH / 2 - 12, 2);

			int rectW = popupW - (rightColX - popupX) - 7;
			int totalBoxW = 4 * indexSize + 15;
			int startX = rightColX + 3 + (rectW - totalBoxW) / 2;
			Item[] array2 = new Item[4];
			Item itemFocus2 = null;
			if (indexSelect >= 0 && indexSelect + indextabTrangbi < currentCharViewInfo.arrItemBody.Length)
			{
				itemFocus2 = currentCharViewInfo.arrItemBody[indexSelect + indextabTrangbi];
			}
			if (itemFocus2 != null && itemFocus2.options != null)
			{
				for (int n = 0; n < itemFocus2.options.size(); n++)
				{
					ItemOption itemOption = (ItemOption)itemFocus2.options.elementAt(n);
					if (itemOption.optionTemplate.id >= 109 && itemOption.optionTemplate.id <= 112)
					{
						int num5 = itemOption.optionTemplate.id - 109;
						array2[num5] = new Item();
						array2[num5].template = ItemTemplates.get((short)(652 + num5));
						array2[num5].upgrade = itemOption.param;
					}
				}
			}
			for (int i = 0; i < 4; i++)
			{
				int bx = startX + i * (indexSize + 5);
				int by = itemStartY + 5 * stepY;
				Paint.PaintObsidianSlot(g, bx, by, indexSize, indexSize, false, false, 4);
				if (array2[i] != null)
				{
					paintItem(g, array2[i], bx, by, 0, 1);
					g.setColor(Paint.OBSIDIAN_SLOT_BORDER);
					g.drawRoundRectThickness(bx, by, indexSize, indexSize, 8, 8, (mGraphics.zoomLevel >= 3) ? 1.2f : 1f);
				}
			}
	
       
		if (cmdTrangbi2 != null && GameCanvas.isTouch)
		{
			cmdTrangbi2.paint(g);
		}
	}


	public void paintThongtin(mGraphics g)
	{
		if (indexMenu != 3)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		if (currentCharViewInfo == null)
		{
			return;
		}

		// === Dual panel layout (X6 Obsidian sub-boxes) ===
		int panelY = popupY + 33;
		int panelH = popupH - 40;
		int rightColX = popupX + popupW / 2;

		int leftW = rightColX - (popupX + 4);
		int rightX = rightColX + 2;
		int rightW = popupX + popupW - 4 - rightX;

		Paint.PaintObsidianSubBox(g, popupX + 4, panelY, leftW - 1, panelH, 6);
		Paint.PaintObsidianSubBox(g, rightX, panelY, rightW, panelH, 6);

		// === Left panel: Character stats (scrMain) ===
		int leftTextX = popupX + 9;
		int leftTextY = panelY + 3;
		scrMain.setStyle(19, 12, popupX + 2, panelY + 2, leftW, panelH - 4, true, 1);
		scrMain.setClip(g);
		{
			int y = leftTextY;
			mFont.tahoma_7b_white.drawString(g, mResources.inforMe[0] + currentCharViewInfo.cName, leftTextX, y, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[1] + currentCharViewInfo.cPk, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[2] + currentCharViewInfo.clevel, leftTextX, y += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMe[3] + currentCharViewInfo.nClass.name, leftTextX, y += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMe[4] + mResources.SYS[currentCharViewInfo.getSys()], leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[5] + currentCharViewInfo.cHP + "/" + currentCharViewInfo.cMaxHP, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[6] + currentCharViewInfo.cMP + "/" + currentCharViewInfo.cMaxMP, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[7] + currentCharViewInfo.getSpeed(), leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[8] + (currentCharViewInfo.cdame - currentCharViewInfo.cdame / 10) + "-" + currentCharViewInfo.cdame, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[9] + currentCharViewInfo.cResFire, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[10] + currentCharViewInfo.cResIce, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[11] + currentCharViewInfo.cResWind, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[12] + currentCharViewInfo.cdameDown, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[13] + currentCharViewInfo.cExactly, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[14] + currentCharViewInfo.cMiss, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[15] + currentCharViewInfo.cFatal, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[16] + currentCharViewInfo.cReactDame, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[17] + currentCharViewInfo.sysUp, leftTextX, y += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMe[18] + currentCharViewInfo.sysDown, leftTextX, y += 12, 0);
		}

		resetTranslate(g);

		// === Right panel: Points/achievements (scrInfo) ===
		int rightTextX = rightX + 7;
		int rightTextY = panelY + 3;
		bool isViewingMyChar = Char.getMyChar() != null && currentCharViewInfo != null
			&& (currentCharViewInfo == Char.getMyChar() || currentCharViewInfo.charID == Char.getMyChar().charID);
		scrInfo.setStyle(isViewingMyChar ? 22 : 20, 12, rightX, panelY + 2, rightW, panelH - 4, true, 1);
		scrInfo.setClip(g);
		{
			int y2 = rightTextY;
			mFont.tahoma_7b_white.drawString(g, mResources.inforMePoint[15] + ((!currentCharViewInfo.cClanName.Equals(string.Empty)) ? currentCharViewInfo.cClanName : mResources.NO_CLAN), rightTextX, y2, 0);
			if (isViewingMyChar)
			{
				mFont.tahoma_7b_yellow.drawString(g, "Coin: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coin), rightTextX, y2 += 12, 0);
				mFont.tahoma_7b_green.drawString(g, "CoinGKK: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coinGKK), rightTextX, y2 += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[0] + currentCharViewInfo.pointUydanh, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[11] + currentCharViewInfo.countFinishDay + "/20", rightTextX, y2 += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[12] + currentCharViewInfo.countLoopBoos + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.inforMePoint[16] + currentCharViewInfo.countPB + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[13] + currentCharViewInfo.limitTiemnangso, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[14] + currentCharViewInfo.limitKynangso, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[18] + currentCharViewInfo.limitPhongLoi + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[19] + currentCharViewInfo.limitBangHoa + mResources.NUMBER, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[17] + currentCharViewInfo.pointTinhTu, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[1] + currentCharViewInfo.pointVukhi, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[2] + currentCharViewInfo.pointLien, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[3] + currentCharViewInfo.pointNhan, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[4] + currentCharViewInfo.pointNgocboi, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[5] + currentCharViewInfo.pointPhu, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[6] + currentCharViewInfo.pointNon, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[7] + currentCharViewInfo.pointAo, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[8] + currentCharViewInfo.pointGangtay, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[9] + currentCharViewInfo.pointQuan, rightTextX, y2 += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.inforMePoint[10] + currentCharViewInfo.pointGiay, rightTextX, y2 += 12, 0);
		}
		resetTranslate(g);
	}

	public void paintThuCuoi(mGraphics g)
	{
		if (indexMenu != 5)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		g.setColor(Paint.COLORBACKGROUND);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		resetTranslate(g);
		ensureMountSlotCoords();
		Paint.paintSubFrame(g, popupX + 3, popupY + 32, 168, popupH - 37, 6);
		if (currentCharViewInfo.arrItemMounts[4] != null)
		{
			mFont.tahoma_7b_white.drawString(g, currentCharViewInfo.arrItemMounts[4].template.name, popupX + 90, ystart + 2, 2);
			int num = currentCharViewInfo.arrItemMounts[4].sys + 1;
			for (int i = 0; i < num; i++)
			{
				SmallImage.drawSmallImage(g, 628, popupX + 90 + i * 12 - num * 6, ystart + 20, 0, mGraphics.HCENTER | mGraphics.VCENTER);
			}
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, mResources.MON_NAME, popupX + 90, ystart + 2, 2);
		}
		for (int j = 0; j < currentCharViewInfo.arrItemMounts.Length - 1; j++)
		{
			bool mountSlotFocus = (indexSelect == j && indexTitle == 1 && indexSelect < 4);
			Item mountAcc = currentCharViewInfo.arrItemMounts[j];
			Paint.PaintObsidianSlot(g, xMounts[j], yMounts[j], indexSize, indexSize, false, mountAcc != null && !mountAcc.isLock, 4);
			if (mountAcc != null)
			{
				paintItem(g, mountAcc, xMounts[j], yMounts[j], 0, 1);
				if (mountSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, xMounts[j], yMounts[j], indexSize, indexSize, !mountAcc.isLock, 4);
				}
				if (mountAcc.isLock)
				{
					Paint.PaintObsidianLockBadge(g, xMounts[j], yMounts[j]);
				}
			}
			else
			{
				switch (j)
				{
				case 0:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[22][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[22][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[19][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[19][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				case 1:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[20][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[20][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[16][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[16][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				case 2:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[21][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[21][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[17][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[17][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				case 3:
					if (currentCharViewInfo.isHaveMoto())
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[23][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[23][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					else
					{
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[18][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
						mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[18][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
					}
					break;
				}
				if (mountSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
			}
		}
		int num2 = xMounts[0] + indexSize + 7;
		int num3 = yMounts[0] - 5;
		Paint.PaintObsidianSlot(g, num2, num3, 84, 75, indexSelect == 4, false, 6);
		int num4 = 0;
		int num5 = 0;
		int w = 0;
		int w2 = 0;
		int num6 = 0;
		bool drewMount = false;
		if (currentCharViewInfo.ID_HORSE > -1)
		{
			drewMount = currentCharViewInfo.paintHorseUIBox(g, num2, num3, 84, 75);
		}
		if (currentCharViewInfo.arrItemMounts[4] != null)
		{
			if (!drewMount && currentCharViewInfo.arrItemMounts[4].template != null)
			{
				int midX = num2 + 42;
				int midY = num3 + 38;
				if (currentCharViewInfo.isHaveNewMount())
				{
					int[][] array = (int[][])CharPartInfo.newMount.get(currentCharViewInfo.arrItemMounts[4].template.id + string.Empty);
					if (array != null && array.Length > 0 && array[0] != null && array[0].Length > 1)
					{
						int imgId = (GameCanvas.gameTick % 20 > 15) ? array[0][0] : array[0][1];
						SmallImage.drawSmallImage(g, imgId, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
				}
				else if (currentCharViewInfo.isHaveMoto())
				{
					if (currentCharViewInfo.arrItemMounts[4].template.id == 485)
					{
						SmallImage.drawSmallImage(g, (currentCharViewInfo.arrItemMounts[4].sys < 2) ? 1800 : 2063, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
					else if (currentCharViewInfo.arrItemMounts[4].template.id == 524)
					{
						SmallImage.drawSmallImage(g, (currentCharViewInfo.arrItemMounts[4].sys < 2) ? 2067 : 2071, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
				}
				else if (currentCharViewInfo.isHaveWolf())
				{
					if (currentCharViewInfo.arrItemMounts[4].template.id == 443)
					{
						int imgId = (currentCharViewInfo.arrItemMounts[4].sys < 2)
							? ((GameCanvas.gameTick % 20 > 15) ? 1801 : 1802)
							: ((GameCanvas.gameTick % 20 > 15) ? 2080 : 2081);
						SmallImage.drawSmallImage(g, imgId, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
					else if (currentCharViewInfo.arrItemMounts[4].template.id == 523)
					{
						SmallImage.drawSmallImage(g, (GameCanvas.gameTick % 20 > 15) ? 2062 : 2061, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
						drewMount = true;
					}
				}
				if (!drewMount && currentCharViewInfo.arrItemMounts[4].template.iconID > 0)
				{
					SmallImage.drawSmallImage(g, currentCharViewInfo.arrItemMounts[4].template.iconID, midX, midY, 0, mGraphics.HCENTER | mGraphics.VCENTER);
					drewMount = true;
				}
			}
			if (currentCharViewInfo.arrItemMounts[4].options != null)
			{
				for (int k = 0; k < currentCharViewInfo.arrItemMounts[4].options.size(); k++)
				{
					ItemOption itemOption = (ItemOption)currentCharViewInfo.arrItemMounts[4].options.elementAt(k);
					if (itemOption.optionTemplate.id == 65)
					{
						num4 = itemOption.param;
					}
					else if (itemOption.optionTemplate.id == 66)
					{
						num5 = itemOption.param;
					}
				}
			}
			w = num4 * 85 / 1000;
			w2 = num5 * 85 / 1000;
			num6 = currentCharViewInfo.arrItemMounts[4].upgrade + 1;
		}
		int num7 = xstart + 5;
		int num8 = ystart + 112;
		mFont.tahoma_7b_white.drawString(g, mResources.Level + ": ", num7, num8, 0);
		mFont.tahoma_7b_white.drawString(g, num6 + string.Empty, num7 + 70, num8, 0);
		if (currentCharViewInfo.isHaveMoto())
		{
			mFont.tahoma_7b_white.drawString(g, mResources.MACHINE + ": ", num7, num8 += 15, 0);
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, mResources.EXP + ": ", num7, num8 += 15, 0);
		}
		Paint.PaintObsidianProgressBar(g, num7 + 70, num8 - 1, 85, 14, w, 0x1E9E89, num4 + "/1000");
		if (currentCharViewInfo.isHaveMoto())
		{
			mFont.tahoma_7b_white.drawString(g, mResources.POWER + ": ", num7, num8 += 17, 0);
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, mResources.VITALITY + ": ", num7, num8 += 17, 0);
		}
		Paint.PaintObsidianProgressBar(g, num7 + 70, num8 - 1, 85, 14, w2, 0xB8323A, num5 + "/1000");
	}

	public void paintClanInfo(mGraphics g)
	{
		if (!isPaintClan)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintSimpleTabs(g, mResources.CLAN, indexMenu, popupX, popupW, popupY + 6, CLAN_TAB_W, CLAN_TAB_H, CLAN_TAB_GAP);
		if (indexMenu == 0)
		{
			if (Char.clan == null || Char.clan.name == null || Char.clan.name.Equals(string.Empty))
			{
				indexRowMax = 1;
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, 2);
				return;
			}
			int[] array = new int[5] { 1692, 1693, 1694, 1695, 1696 }; // 423 424 425 426 427
			for (int i = 0; i < array.Length; i++)
			{
				int clSlotX = popupX + i * indexSize + 18;
				int clSlotY = popupY + 32;
				bool clFocus = (indexTitle == 1 && i == indexSelect);
				Paint.PaintObsidianSlot(g, clSlotX, clSlotY, indexSize - 2, indexSize - 2, clFocus, false, 4);
				if (i > Char.clan.itemLevel - 1)
				{
					SmallImage.drawSmallImage(g, 1697, clSlotX + (indexSize - 2) / 2, clSlotY + (indexSize - 2) / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
				else
				{
					SmallImage.drawSmallImage(g, array[i], clSlotX + (indexSize - 2) / 2, clSlotY + (indexSize - 2) / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
			}
			if (cmdClanContribute != null)
			{
				cmdClanContribute.setpos(popupX + popupW - mScreen.cmdW - 17, popupY + 33);
				cmdClanContribute.paint(g);
			}
			int panelY = popupY + 60;
			int panelH = popupH - 68;
			int leftPanelX = popupX + 7;
			int leftPanelW = popupW / 2 - 8;
			int rightPanelX = leftPanelX + leftPanelW + 2;
			int rightPanelW = popupX + popupW - 7 - rightPanelX;
			Paint.PaintObsidianSubBox(g, leftPanelX, panelY, leftPanelW, panelH, 6);
			Paint.PaintObsidianSubBox(g, rightPanelX, panelY, rightPanelW, panelH, 6);
			xstart = leftPanelX + 10;
			ystart = panelY + 2;
			indexRowMax = 11;
			scrMain.setStyle(indexRowMax, 12, leftPanelX, panelY + 2, leftPanelW - 2, panelH - 4, true, 1);
			scrMain.setClip(g);
			mFont.tahoma_7b_yellow.drawString(g, mResources.CLANINFO[0] + Char.clan.name, xstart, ystart, 0);
			mFont.tahoma_7_blue1.drawString(g, mResources.CLANINFO[1] + Char.clan.main_name, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[2] + Char.clan.total + "/" + (Char.clan.level * 5 + 45), xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[3] + Char.clan.level, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[4] + Char.clan.exp + "/" + Char.clan.expNext, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[5] + NinjaUtil.numberToString(Char.clan.coin + string.Empty) + " " + mResources.XU, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[8] + NinjaUtil.numberToString(Char.clan.freeCoin + string.Empty) + " " + mResources.XU, xstart, ystart += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[9] + NinjaUtil.numberToString(Char.clan.coinUp + string.Empty) + " " + mResources.XU, xstart, ystart += 12, 0);
			if (mFont.tahoma_7_white.getWidth(mResources.CLANINFO[10] + Char.clan.openDun + " " + mResources.COUNT) > leftPanelW - 16)
			{
				paintMultiLine(g, mFont.tahoma_7_white, mResources.CLANINFO[10] + Char.clan.openDun + " " + mResources.COUNT, xstart, ystart += 12, 0, leftPanelW - 16);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[10] + Char.clan.openDun + " " + mResources.COUNT, xstart, ystart += 12, 0);
			}
			if (mFont.tahoma_7_white.getWidth(mResources.CLANINFO[12] + Char.clan.use_card + " " + mResources.COUNT) > leftPanelW - 16)
			{
				paintMultiLine(g, mFont.tahoma_7_white, mResources.CLANINFO[12] + Char.clan.use_card + " " + mResources.COUNT, xstart, ystart += 12, 0, leftPanelW - 16);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[12] + Char.clan.use_card + " " + mResources.COUNT, xstart, ystart += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.CLANINFO[6] + Char.clan.reg_date, xstart, ystart += 12, 0);
			if (indexTitle == 2 && indexRow >= 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, panelY + 4 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			resetTranslate(g);
			string text = (Char.clan.alert == null || Char.clan.alert.Equals(string.Empty)) ? string.Empty : Char.clan.alert;
			string[] array2 = mFont.tahoma_7_yellow.splitFontArray(text, rightPanelW - 12);
			if (!isPaintItemInfo)
			{
				scrInfo.setStyle(array2.Length, 12, rightPanelX + 2, panelY + 2, rightPanelW - 4, panelH - 4, true, 1);
				scrInfo.setClip(g);
			}
			else
			{
				g.setClip(rightPanelX + 2, panelY + 2, rightPanelW - 4, panelH - 5);
				resetTranslate(g);
			}
			int num = panelY + 2;
			for (int j = 0; j < array2.Length; j++)
			{
				mFont.tahoma_7_yellow.drawString(g, array2[j], rightPanelX + 8, num + j * 12, 0);
			}
			resetTranslate(g);
			scrMain.setStyle(indexRowMax, 12, leftPanelX, panelY + 2, leftPanelW - 2, panelH - 4, true, 1);
		}
		else if (indexMenu == 1)
		{
			xstart = popupX + 8;
			int headerY = popupY + 33;
			ystart = popupY + 46;
			int listW = popupW - 16;
			int rowStep = 20;
			int rowBoxYPad = 0;
			int rowBoxH = rowStep - 3;
			int buttonTopY = (imgbtnlmini != null) ? (popupY + popupH - mGraphics.getImageHeight(imgbtnlmini) - 4) : (ystart + rowStep * CLAN_MEMBER_VISIBLE_ROWS);
			int listH = buttonTopY - ystart - 4;
			if (listH < rowStep)
			{
				listH = rowStep * CLAN_MEMBER_VISIBLE_ROWS;
			}
			int colPhaiCenter = xstart + 15;
			int colNameX = xstart + 32;
			int colLevelCenter = xstart + 116;
			int colRoleIconX = xstart + 140;
			int colRoleTextX = xstart + 149;
			int colRoleX = colRoleTextX;
			int colPointX = xstart + 208;
			int colWeekX = xstart + 257;
			int colOnlineCenter = xstart + 320;
			int rowTextY = headerY + (18 - mFont.tahoma_7_yellow.getHeight()) / 2 - 7;
			mFont.tahoma_7_yellow.drawString(g, "Phái", colPhaiCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Tên", colNameX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "Cấp", colLevelCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Chức Vụ", colRoleX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "Cống Hiến", colPointX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "C.H Tuần", colWeekX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "Online", colOnlineCenter, rowTextY, mFont.CENTER);
			if (vClan.size() == 0)
			{
				indexRowMax = 0;
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 86, mFont.CENTER);
				paintClanMemberOnlineCheck(g);
				paintClanMemberButtons(g);
				return;
			}
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, listW + 4, listH + 4);
			resetTranslate(g);
			scrMain.setStyle(vClan.size(), rowStep, xstart, ystart, listW, listH, true, 1);
			scrMain.setClip(g, xstart, ystart, listW, listH);
			indexMember = 0;
			for (int j = 0; j < vClan.size(); j++)
			{
				Member member = (Member)vClan.elementAt(j);
				if (isViewClanMemOnline && !member.isOnline)
				{
					continue;
				}
				int rowOffset = indexMember * rowStep;
				int rowY = ystart + rowOffset;
				if (rowOffset >= scrMain.cmy - rowStep && rowOffset < scrMain.cmy + listH)
				{
					if (indexRow == indexMember)
					{
						g.setColor(Paint.COLORLIGHT);
						g.fillRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
						g.setColor(16777215);
						g.drawRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
					}
					else
					{
						g.setColor(Paint.COLORBACKGROUND);
						g.fillRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
						g.setColor(13932896);
						g.drawRect(xstart + 2, rowY + rowBoxYPad, listW - 4, rowBoxH);
					}
					int textY = rowY + rowBoxYPad + (rowBoxH - mFont.tahoma_7_white.getHeight()) / 2 - 1;
					int iconY = rowY + rowBoxYPad + rowBoxH / 2 + 1;
					int phaiIconY = rowY + rowBoxYPad + rowBoxH / 2 + 1;
					mFont rowFont = member.isOnline ? mFont.tahoma_7_white : mFont.tahoma_7_grey;
					mFont levelFont = member.isOnline ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
					mFont pointFont = member.isOnline ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
					mFont weekPointFont = member.isOnline ? mFont.tahoma_7_blue1 : mFont.tahoma_7_grey;
					mFont roleFont = getClanMemberRoleFont(member);
					SmallImage.drawSmallImage(g, member.iconId, colPhaiCenter, phaiIconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					rowFont.drawString(g, trimTeamText(rowFont, member.name, 80), colNameX, textY, 0);
					levelFont.drawString(g, string.Empty + member.level, colLevelCenter, textY, mFont.CENTER);
					int roleIconId = getClanMemberRoleIconId(member);
					if (roleIconId > 0)
					{
						SmallImage.drawSmallImage(g, roleIconId, colRoleIconX, iconY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
					roleFont.drawString(g, trimTeamText(roleFont, getClanMemberRole(member), 64), colRoleTextX, textY, 0);
					pointFont.drawString(g, string.Empty + member.pointClan, colPointX, textY, 0);
					weekPointFont.drawString(g, string.Empty + member.pointClanWeek, colWeekX, textY, 0);
					mFont onlineFont = member.isOnline ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
					onlineFont.drawString(g, member.isOnline ? "Online" : "Offline", colOnlineCenter, textY, mFont.CENTER);
				}
				indexMember++;
			}
			if (indexMember == 0)
			{
				resetTranslate(g);
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 86, mFont.CENTER);
			}
			scrMain.setStyle(indexMember, rowStep, xstart, ystart, listW, listH, true, 1);
			indexRowMax = indexMember;
			paintNumCount(g, getClanMiniButtonTextY() - (popupY + popupH - 14));
			paintClanMemberOnlineCheck(g);
			paintClanMemberButtons(g);
		}
		else if (indexMenu == 2)
		{
			xstart = popupX + 5;
			ystart = popupY + 33;
			Paint.PaintObsidianSubBox(g, xstart - 2, ystart - 2, columns * indexSize + 4, 5 * indexSize + 4, 6);
			Item[] array2 = null;
			array2 = ((Char.clan != null && Char.clan.items != null) ? Char.clan.items : new Item[30]);
			paintBagItem(g, array2);
		}
		else if (indexMenu == 3)
		{
			if (Char.clan == null || Char.clan.name == null || Char.clan.name.Equals(string.Empty) || Char.clan.log.Equals(string.Empty))
			{
				indexRowMax = 1;
				mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, 2);
				return;
			}
			indexRowMax = 1;
			xstart = popupX + 17;
			ystart = popupY + 34;
			inforW = popupW - 30;
			scrMain.setClip(g);
			if (arrClanDongGop == null)
			{
				arrClanDongGop = splitMultiLine(mFont.tahoma_7_white, Char.clan.log);
			}
			paintMultiLine(g, mFont.tahoma_7_white, arrClanDongGop, xstart, ystart, 0);
			if (indexTitle == 1 && indexRow >= 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, popupY + 34 + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 35, popupW, popupH - 44, true, 1);
		}
		else if (indexMenu == 4)
		{
			paintThanThu_Clan(g);
		}
	}

	private string getClanMemberRole(Member member)
	{
		if (member == null)
		{
			return "-";
		}
		if (member.type == 4)
		{
			return mResources.CLANS[0];
		}
		if (member.type == 3)
		{
			return mResources.CLANS[1];
		}
		if (member.type == 2)
		{
			return mResources.CLANS[2];
		}
		if (member.type == 1)
		{
			return mResources.CLANS[3];
		}
		return mResources.CLANS[4];
	}

	private mFont getClanMemberRoleFont(Member member)
	{
		if (member == null || !member.isOnline)
		{
			return mFont.tahoma_7_grey;
		}
		if (member.type == 4 || member.type == 3)
		{
			return mFont.tahoma_7_yellow;
		}
		return mFont.tahoma_7_white;
	}

	private int getClanMemberRoleIconId(Member member)
	{
		if (member == null)
		{
			return 0;
		}
		if (member.type == 1)
		{
			return 1214;
		}
		if (member.type == 2)
		{
			return 1217;
		}
		if (member.type == 3)
		{
			return 1215;
		}
		if (member.type == 4)
		{
			return 1216;
		}
		return 0;
	}

	private void paintClanMemberButtons(mGraphics g)
	{
		resetTranslate(g);
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnH - 4;
		int approveX = popupX + popupW - btnW - 8;
		int listX = approveX - btnW - CLAN_MEMBER_BTN_GAP;
		paintClanMiniButton(g, "DS gia tộc", listX, btnY);
		paintClanMiniButton(g, "Duyệt vào", approveX, btnY);
	}

	private void paintClanMiniButton(mGraphics g, string caption, int x, int y)
	{
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		bool focus = GameCanvas.isPointerHoldIn(x, y, btnW, btnH) && GameCanvas.isPointerDown;
		Paint.PaintObsidianButton(g, x, y, btnW, btnH, focus, 5);
		(focus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, caption, x + btnW / 2, y, btnH, mFont.CENTER);
	}

	private int getClanMiniButtonTextY()
	{
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnH - 4;
		return btnY + btnH / 2 - mFont.tahoma_7_white.getHeight() / 2;
	}

	private void paintClanMemberOnlineCheck(mGraphics g)
	{
		resetTranslate(g);
		int cbX = popupX + 14;
		int cbY = popupY + popupH - 16;
		int textY = popupY + popupH - 19;
		GameCanvas.paintz.paintCheckPass(g, cbX, cbY, isViewClanMemOnline, false);
		mFont.tahoma_7_white.drawString(g, "Người chơi Online", cbX + 18, textY, 0);
	}

	private bool inputClanMemberButton(bool approveButton)
	{
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnH - 4;
		int approveX = popupX + popupW - btnW - 8;
		int x = approveButton ? approveX : (approveX - btnW - CLAN_MEMBER_BTN_GAP);
		return GameCanvas.isPointerHoldIn(x, btnY, btnW, btnH);
	}

	private bool inputClanMemberOnlineCheck()
	{
		int cbX = popupX + 14;
		int cbY = popupY + popupH - 16;
		return GameCanvas.isPointerHoldIn(cbX, cbY, 120, 16);
	}

	public static void paintNumCount(mGraphics g)
	{
		paintNumCount(g, 0);
	}

	public static void paintNumCount(mGraphics g, int yOffset)
	{
		resetTranslate(g);
		int num = indexRow;
		if (isPaintAuctionBuy)
		{
			num = indexSelect;
		}
		if (num >= 0 && indexRowMax > 0)
		{
			int num2 = ((num + 1 >= indexRowMax) ? indexRowMax : (num + 1));
			mFont.tahoma_7_yellow.drawString(g, num2 + "/" + indexRowMax, popupX + popupW / 2, popupY + popupH - 14 + yOffset, 2, mFont.tahoma_7_grey);
		}
	}

	public void updateKeyTask()
	{
		if (!isPaintTask)
		{
			return;
		}
		if (indexTitle == 0)
		{
			if (indexTitle == 0 && (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25]))
			{
				indexTitle = 1;
				indexRow = -1;
				scrMain.clear();
				scrInfo.clear();
			}
		}
		else
		{
			if (indexRow < 0)
			{
				indexRow = 0;
			}
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexRow == 0)
				{
					indexTitle--;
					indexRow = -1;
				}
				else
				{
					indexRow--;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
		}
		if (GameCanvas.isTouch)
		{
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
		}
	}

	public void updateKeyClanInfo()
	{
		if (!isPaintClan)
		{
			return;
		}
		if (indexTitle == 0)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (Char.clan == null)
				{
					indexTitle = 0;
				}
				else
				{
					indexTitle = 1;
				}
				indexSelect = 0;
				indexRow = -1;
				if (indexMenu == 0)
				{
					indexSelect = Char.clan.itemLevel;
				}
				scrMain.clear();
				scrInfo.clear();
			}
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu--;
				scrMain.clear();
				scrInfo.clear();
				if (indexMenu < 0)
				{
					indexMenu = mResources.CLAN.Length - 1;
				}
				if (indexMenu >= mResources.CLAN.Length)
				{
					indexMenu = 0;
				}
				if (indexMenu == 1 && isRequestMember)
				{
					Service.gI().requestClanMember();
					isRequestMember = false;
				}
				else if (indexMenu == 2)
				{
					Service.gI().requestClanItem();
				}
				else if (indexMenu == 3)
				{
					Service.gI().requestClanLog();
				}
				else if (indexMenu == 4)
				{
					Service.gI().requestClanItem();
				}
				
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu++;
				scrMain.clear();
				scrInfo.clear();
				if (indexMenu < 0)
				{
					indexMenu = mResources.CLAN.Length - 1;
				}
				if (indexMenu >= mResources.CLAN.Length)
				{
					indexMenu = 0;
				}
				if (indexMenu == 1 && isRequestMember)
				{
					Service.gI().requestClanMember();
					isRequestMember = false;
				}
				else if (indexMenu == 2 && Char.clan.items == null)
				{
					Service.gI().requestClanItem();
				}
				else if (indexMenu == 3)
				{
					Service.gI().requestClanLog();
				}
				else if (indexMenu == 4)
				{
					Service.gI().requestClanItem();
				}
				setPopupSize(FRAME_L_W, FRAME_L_H);
			}
			setClanComand();
		}
		else if (isPaintItemInfo)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
		}
		else
		{
			if (indexRow < 0)
			{
				indexRow = 0;
			}
			if (indexMenu == 2)
			{
				if (Char.clan.items != null && Char.clan.items != null)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = Char.clan.items.Length - 1;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						indexSelect++;
						if (indexSelect >= Char.clan.items.Length)
						{
							indexSelect = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						if (indexSelect + columns <= Char.clan.items.Length - 1)
						{
							indexSelect += columns;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						if (indexSelect >= 0 && indexSelect < columns)
						{
							indexTitle = 0;
							indexSelect = 0;
						}
						else if (indexSelect - columns >= 0)
						{
							indexSelect -= columns;
						}
					}
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
			}
			else if (indexMenu == 0 && indexTitle == 1)
			{
				if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexTitle++;
				}
				else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexTitle--;
				}
			}
			else if (indexMenu == 4)
			{
				updateKeyThanThu();
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexRow == 0)
				{
					indexTitle--;
					indexRow = -1;
				}
				else
				{
					indexRow--;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				if (indexMenu == 1 && isRequestMember)
				{
					Service.gI().requestClanMember();
					isRequestMember = false;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setClanComand();
		}
		if (GameCanvas.isTouch)
		{
			updateKeyClanInfoTouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private void updateKeyClanInfoTouch()
	{
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			return;
		}
		if (indexMenu == 0 && cmdClanContribute != null)
		{
			cmdClanContribute.setpos(popupX + popupW - mScreen.cmdW - 17, popupY + 33);
			if (cmdClanContribute.input())
			{
				cmdClanContribute.performAction();
				return;
			}
		}
		if (indexMenu == 1 && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			if (inputClanMemberOnlineCheck())
			{
				Sound.play(Sound.MBClick, 0.5f);
				actionPerform(140071, null);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
			if (inputClanMemberButton(false))
			{
				Sound.play(Sound.MBClick, 0.5f);
				actionPerform(140073, null);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
			if (inputClanMemberButton(true))
			{
				Sound.play(Sound.MBClick, 0.5f);
				actionPerform(140074, null);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			int tab = getSimpleTabIndexAt(mResources.CLAN, popupX, popupW, popupY + 6, CLAN_TAB_W, CLAN_TAB_H, CLAN_TAB_GAP, GameCanvas.px, GameCanvas.py);
			if (tab >= 0 && (!isPaintItemInfo || GameCanvas.w >= 320) && GameCanvas.isPointerClick)
			{
				if (indexMenu != tab)
				{
					indexSelect = 0;
					indexMenu = tab;
					indexRow = 0;
					Sound.play(Sound.MBClick, 0.5f);
					isPaintItemInfo = false;
					scrMain.clear();
					scrInfo.clear();
					indexTitle = 1;
					if (indexMenu == 1 && isRequestMember)
					{
						Service.gI().requestClanMember();
						isRequestMember = false;
					}
					else if (indexMenu == 2 && Char.clan != null && Char.clan.items == null)
					{
						Service.gI().requestClanItem();
					}
					if (indexMenu == 3)
					{
						Service.gI().requestClanLog();
					}
					if (indexMenu == 4)
					{
						Service.gI().requestClanItem();
					}
					
					setClanComand();
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
			if (indexMenu == 4)
			{
				updateTouchThanThu();
			}
		}
		if (indexMenu == 0 && isPaintItemInfo && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			bool flag = GameCanvas.isPointerHoldIn(inforX - 2, inforY - 2, inforW + 5, inforH + 5);
			bool flag2 = GameCanvas.isPointerHoldIn(popupX + 18, popupY + 32, 5 * indexSize, indexSize);
			if (!flag && !flag2)
			{
				doCloseItemInfo();
				setClanComand();
				return;
			}
		}
		if (indexMenu == 0 && GameCanvas.isPointerHoldIn(popupX + 18, popupY + 32, 5 * indexSize, indexSize) && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			if (Char.clan != null)
			{
				indexSelect = (GameCanvas.px - (popupX + 18)) / indexSize;
				if (indexSelect < 0)
				{
					indexSelect = 0;
				}
				if (indexSelect > 4)
				{
					indexSelect = 4;
				}
				indexTitle = 1;
				actionPerform(140101, null);
			}
			return;
		}
		if (isPaintItemInfo)
		{
			ScrollResult scrollResult = scrInfo.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
			if (indexMenu == 0)
			{
				return;
			}
			if (GameCanvas.isTouchControlSmallScreen)
			{
				return;
			}
		}
		if (indexMenu == 0)
		{
			int num = popupY + 60;
			int num2 = popupH - 68;
			int num3 = popupX + 7;
			int num4 = popupW / 2 - 7;
			int num5 = num3 + num4;
			int num6 = popupX + popupW - 7 - num5;
			if (GameCanvas.isPointerHoldIn(num5 + 2, num + 2, num6 - 4, num2 - 4))
			{
				ScrollResult scrollResult2 = scrInfo.updateKey();
				if (scrollResult2.isDowning || scrollResult2.isFinish)
				{
					indexTitle = 2;
				}
				return;
			}
			if (GameCanvas.isPointerHoldIn(num3, num + 2, num4 - 2, num2 - 4))
			{
				ScrollResult scrollResult3 = scrMain.updateKey();
				if (scrollResult3.isDowning || scrollResult3.isFinish)
				{
					indexRow = scrollResult3.selected;
					indexTitle = 2;
					if (scrollResult3.isFinish)
					{
						scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
					}
				}
				return;
			}
		}
		if (indexMenu == 2)
		{
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (scrollResult2.isDowning || scrollResult2.isFinish)
			{
				indexSelect = scrollResult2.selected;
				indexTitle = 1;
				actionPerform(1509, null);
			}
		}
		else if (indexMenu == 0 || indexMenu == 3)
		{
			if (isPaintItemInfo)
			{
				return;
			}
			ScrollResult scrollResult3 = scrMain.updateKey();
			if (scrollResult3.isDowning || scrollResult3.isFinish)
			{
				indexRow = scrollResult3.selected;
				indexTitle = ((indexMenu != 0) ? 1 : 2);
				if (scrollResult3.isFinish)
				{
					scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				}
			}
		}
		else if (indexMenu == 1 && vClan.size() != 0)
		{
			ScrollResult scrollResult4 = scrMain.updateKey();
			if (scrollResult4.isDowning || scrollResult4.isFinish)
			{
				indexRow = scrollResult4.selected;
				updateCommandForUI();
			}
		}
	}

	private void setClanComand()
	{
		if (isPaintItemInfo)
		{
			return;
		}
		left = (center = null);
		if (indexMenu == 0)
		{
			if (Char.getMyChar().ctypeClan == 4)
			{
				left = new Command(mResources.CLANS[0], 14004);
			}
			if (Char.getMyChar().ctypeClan == 3)
			{
				left = new Command(mResources.CLANS[1], 14004);
			}
			if (Char.getMyChar().ctypeClan == 2)
			{
				left = new Command(mResources.CLANS[2], 14004);
			}
			if (!Char.getMyChar().cClanName.Equals(string.Empty))
			{
				center = new Command(mResources.CLAN_MENU[3], 14010);
			}
		}
		else if (indexMenu == 1)
		{
			if (vClan.size() <= 0 || indexRow < 0 || indexRow >= vClan.size())
			{
				return;
			}
			Member member = curMemberSelected();
			if (member != null)
			{
				if (Char.getMyChar().ctypeClan == 4)
				{
					left = new Command(mResources.CLANS[0], 14005);
				}
				if (Char.getMyChar().ctypeClan == 3)
				{
					left = new Command(mResources.CLANS[1], 14005);
				}
				if (Char.getMyChar().ctypeClan != 4 && Char.getMyChar().ctypeClan != 3)
				{
					left = new Command(mResources.CLANS[4], 14005);
				}
				if (!member.name.Equals(Char.getMyChar().cName) && (!isViewClanMemOnline || indexMember != 0))
				{
					center = new Command(mResources.SELECT, 14006, member.name);
				}
			}
		}
		else if (indexMenu == 2 && indexTitle == 1 && Char.clan != null && Char.clan.items != null)
		{
			left = new Command(mResources.SELECT, 1508);
			if (!GameCanvas.isTouchControlLargeScreen)
			{
				center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1509);
			}
		}
	}

	public void updateSS()
	{
		if (indexMenu != -1)
		{
			if (cmySK != cmtoYSK)
			{
				cmvySK = cmtoYSK - cmySK << 2;
				cmdySK += cmvySK;
				cmySK += cmdySK >> 4;
				cmdySK &= 15;
			}
			if (Math.abs(cmtoYSK - cmySK) < 15 && cmySK < 0)
			{
				cmtoYSK = 0;
			}
			if (Math.abs(cmtoYSK - cmySK) < 15 && cmySK > cmyLimSK)
			{
				cmtoYSK = cmyLimSK;
			}
		}
	}

	public void updateKeyUIInforMe()
	{
		if (!isPaintInfoMe || indexMenu == -1 || GameCanvas.currentDialog != null || (isselectedRow >= 1 && indexMenu == 1))
		{
			return;
		}
		if (indexTitle == 0)
		{
			left = (center = null);
			if (indexMenu == 0)
			{
				left = new Command(mResources.SORT, 110221);
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexTitle = 1;
				indexSelect = 0;
				indexRow = 0;
				scrMain.clear();
				scrInfo.clear();
				setLCR();
			}
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu--;
				if (indexMenu == 2) indexMenu--;
				scrMain.clear();
				scrInfo.clear();
				if (currentCharViewInfo.charID != Char.getMyChar().charID)
				{
					if (indexMenu < 3)
					{
						indexMenu = 5;
					}
				}
				else if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				doMiniMenuInforMe();
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu++;
				if (indexMenu == 2) indexMenu++;
				scrMain.clear();
				scrInfo.clear();
				if (currentCharViewInfo.charID != Char.getMyChar().charID)
				{
					if (indexMenu > 5)
					{
						indexMenu = 3;
					}
				}
				else if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
				doMiniMenuInforMe();
			}
			setLCR();
		}
		else if (isPaintItemInfo)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
		}
		else if (indexMenu == 0)
		{
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect--;
				if (indexSelect < 0)
				{
					indexSelect = Char.getMyChar().arrItemBag.Length - 1;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect++;
				if (indexSelect >= Char.getMyChar().arrItemBag.Length)
				{
					indexSelect = 0;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (indexSelect + columns <= Char.getMyChar().arrItemBag.Length - 1)
				{
					indexSelect += columns;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexSelect >= 0 && indexSelect < columns)
				{
					indexTitle = 0;
					indexSelect = 0;
				}
				else if (indexSelect - columns >= 0)
				{
					indexSelect -= columns;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
		}
		else if (indexMenu == 1)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexTitle == 1 && indexRow == -1)
				{
					indexTitle--;
				}
				else if (indexTitle == 1 && indexRow >= 0)
				{
					indexRow--;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (indexTitle == 0)
				{
					indexTitle++;
				}
				else if (indexTitle == 1)
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				left = (center = null);
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = Char.getMyChar().nClass.skillTemplates.Length - 1;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect++;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = 0;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
		}
		else if (indexMenu == 2)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexTitle--;
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexTitle++;
				if (indexTitle >= 5)
				{
					indexTitle = 1;
				}
				left = (center = null);
				setLCR();
			}
		}
		else if (indexMenu == 3)
		{
			if (indexRow < 0)
			{
				indexRow = 0;
			}
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexRow == 0)
				{
					indexTitle--;
					indexRow = -1;
				}
				else
				{
					indexRow--;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
		}
		else if (indexMenu == 4)
		{
			int num = indexSelect;
			if (indexSelect == 11 || indexSelect == 12 || indexSelect == 13 || indexSelect == 14)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[24] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 9)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect -= 2;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexSelect = 15;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 10)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect -= 2;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 15)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect = 9;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect = 0;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexSelect <= 1)
				{
					indexSelect = 0;
					indexTitle = 0;
				}
				else
				{
					indexSelect -= 2;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexSelect += 2;
				if (indexSelect > 15)
				{
					indexSelect = 0;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect--;
				if (indexSelect < 0)
				{
					indexSelect = 15;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect++;
				if (indexSelect > 11)
				{
					indexSelect = 0;
				}
			}
			if (num != indexSelect)
			{
				left = (center = null);
				setLCR();
			}
		}
		else if (indexMenu == 5)
		{
			if (GameCanvas.keyPressedz[Key.NUM2])
			{
				if (indexSelect == 4)
				{
					indexSelect = 0;
					indexTitle--;
				}
				else
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = 0;
						indexTitle--;
					}
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				if (indexSelect >= 2 && indexSelect != 4)
				{
					indexSelect = 4;
				}
				else
				{
					indexSelect = 0;
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				if (indexSelect < 2)
				{
					indexSelect = 4;
				}
				else
				{
					indexSelect = 2;
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexSelect++;
				if (indexSelect >= 4)
				{
					indexSelect = 0;
				}
				setLCR();
			}
		}
		else if (indexMenu == 6)
		{
			if (indexBijuuMenu == 0)
			{
				if (GameCanvas.keyPressedz[Key.NUM2])
				{
					if (indexSelect == 4)
					{
						indexSelect = 0;
						indexTitle--;
					}
					else
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 0;
							indexTitle--;
						}
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM4])
				{
					if (indexSelect >= 2 && indexSelect != 4)
					{
						indexSelect = 4;
					}
					else
					{
						indexSelect = 0;
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM6])
				{
					if (indexSelect < 2)
					{
						indexSelect = 4;
					}
					else
					{
						indexSelect = 2;
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM8])
				{
					indexSelect++;
					if (indexSelect >= 4)
					{
						indexSelect = 0;
					}
					setLCR();
				}
			}
			else if (indexBijuuMenu == 1)
			{
				if (GameCanvas.keyPressedz[Key.NUM2])
				{
					indexTitle--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8])
				{
					indexTitle++;
					if (indexTitle >= 5)
					{
						indexTitle = 1;
					}
					left = (center = null);
					setLCR();
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM2])
			{
				if (indexTitle == 1 && indexRow == -1)
				{
					indexTitle--;
				}
				else if (indexTitle == 1 && indexRow >= 0)
				{
					indexRow--;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8])
			{
				if (indexTitle == 0)
				{
					indexTitle++;
				}
				else if (indexTitle == 1)
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				left = (center = null);
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = Char.getMyChar().nClass.skillTemplates.Length - 1;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
			else if (GameCanvas.keyPressedz[Key.NUM6])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect++;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = 0;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
		}
		if (GameCanvas.isTouch)
		{
			updateKeyUIInforMeTouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private void updateKeyUIInforMeTouch()
	{
		if (GameCanvas.menu.showMenu || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX, popupY, popupW, Hitem) && (!isPaintItemInfo || GameCanvas.w >= 320) && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(gW2 - 90, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu--;
				if (indexMenu == 2) indexMenu--;
				Sound.play(Sound.MBClick, 0.5f);
			}
			if (GameCanvas.isPointerHoldIn(gW2 + 20, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu++;
				if (indexMenu == 2) indexMenu++;
				Sound.play(Sound.MBClick, 0.5f);
			}
			isPaintItemInfo = false;
			scrMain.clear();
			scrInfo.clear();
			if (currentCharViewInfo.charID != Char.getMyChar().charID)
			{
				if (indexMenu < 3)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 3;
				}
			}
			else
			{
				if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
			}
			indexTitle = 1;
			indexSelect = -1;
			_lastBagTapIndex = -1;
			_lastBagTapMs = 0L;
			doMiniMenuInforMe();
		}
		if (isPaintItemInfo)
		{
			ScrollResult scrollResult = scrInfo.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
			if (GameCanvas.isTouchControlSmallScreen)
			{
				return;
			}
		}
		if (indexMenu == 0)
		{
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (!scrollResult2.isDowning && !scrollResult2.isFinish)
			{
				return;
			}
			if (indexSelect != scrollResult2.selected)
			{
				indexSelect = scrollResult2.selected;
				left = (center = null);
				if (GameCanvas.isTouchControlSmallScreen)
				{
					setLCR();
				}
				else
				{
					Item item = getItemFocus(3);
					if (item != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actBagViewItemInfo();
					}
					else
					{
						isPaintItemInfo = false;
						left = cmdBagSortItem;
					}
				}
			}
			indexTitle = 1;
			if (scrollResult2.isFinish && scrollResult2.selected >= 0)
			{
				int sel = scrollResult2.selected;
				long now = mSystem.currentTimeMillis();
				if (sel == _lastBagTapIndex && now - _lastBagTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastBagTapIndex = -1;
					_lastBagTapMs = 0L;
					indexSelect = sel;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actBagUseItem();
					}
				}
				else
				{
					_lastBagTapIndex = sel;
					_lastBagTapMs = now;
				}
			}
		}
		else if (indexMenu == 1)
		{
			ScrollResult scrollResult3 = scrMain.updateKey();
			if (scrollResult3.isDowning || scrollResult3.isFinish)
			{
				bool titleWasZero = (indexTitle != 1);
				indexTitle = 1;
				if (indexSelect != scrollResult3.selected || titleWasZero || (scrollResult3.isFinish && scrollResult3.selected >= 0 && center == null))
				{
					indexSelect = scrollResult3.selected;
					indexTiemNang = -1; // Reset tiềm năng
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = -1;
					}
					left = (center = null);
					setLCR();
					scrInfo.clear();
					indexRow = 0;
					if (indexSelect > -1)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
				}
			}
			else
			{
				ScrollResult scrollResult4 = scrInfo.updateKey();
				if ((scrollResult4.isDowning || scrollResult4.isFinish) && indexRow != scrollResult4.selected)
				{
					indexRow = scrollResult4.selected;
				}
			}
			// === XỬ LÝ CLICK TIỀM NĂNG BÊN PHẢI ===
			if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				int halfW = popupW / 2;
				int rightX = popupX + halfW;
				int rightW = popupW - halfW;
				int rowH = (popupH - 80) / 5;
				int rowStep = rowH + 4;
				if (GameCanvas.isPointerHoldIn(rightX + 5, popupY + 46, rightW - 10, Char.getMyChar().potential.Length * rowStep))
				{
					int tnRow = (GameCanvas.py - (popupY + 46)) / rowStep;
					tnRow++;
					if (tnRow == indexTiemNang)
					{
						int savedIndexTitle = indexTitle;
						indexTitle = indexTiemNang;
						doUPPOINT();
						indexTitle = savedIndexTitle;
					}
					indexTiemNang = tnRow;
					indexSelect = -1; // Reset kỹ năng
					Sound.play(Sound.MBClick, 0.5f);
					setLCR();
				}
			}
		}
		else if (indexMenu == 2)
		{
			if (!GameCanvas.isPointerJustRelease)
			{
				return;
			}
			int rowH = (popupH - 80) / 5;
			int rowStep = rowH + 4;
			if (GameCanvas.isPointerHoldIn(popupX + 5, popupY + 52, popupW - 10, Char.getMyChar().potential.Length * rowStep) && GameCanvas.isPointerClick)
			{
				int num2 = (GameCanvas.py - (popupY + 52)) / rowStep;
				num2++;
				if (num2 == indexTiemNang)
				{
					doUPPOINT();
				}
				indexTitle = num2;
				indexTiemNang = num2;
				Sound.play(Sound.MBClick, 0.5f);
				setLCR();
			}
		}
		else if (indexMenu == 3)
		{
			scrMain.updateKey();
			scrInfo.updateKey();
		}
		// updateinfomenu indexmenu == 4
		else if (indexMenu == 4)
		{
			if (GameCanvas.isPointerJustRelease)
			{
				int num = indexSize - 2;
				int stepY = num + 3;
				int frameTop = popupY + 33;
				int frameH = popupH - 40;
				int totalItemsH = 5 * stepY + num;
				int verticalMargin = (frameH - totalItemsH) / 2;
				int itemStartY = frameTop + verticalMargin;
				int itemGridW = 6 * (num + 3);
				int itemLeftCol = popupX + 2 + verticalMargin;
				int itemRightEdge = itemLeftCol + itemGridW - 2;
				int rightColX = popupX + 2 * verticalMargin + itemGridW - 2;
				int bottomY = itemStartY + 5 * stepY;
				int bottomX = itemLeftCol;
				int bottomW = 7 * (num + 3);
				indexTitle = 1;
				if (GameCanvas.isPointerHoldIn(itemLeftCol, itemStartY, indexSize, 5 * stepY))
				{
					int num3 = (GameCanvas.py - itemStartY) / stepY;
					num3 *= 2;
					indexSelect = num3;
					Sound.play(Sound.MBClick, 0.5f);
					left = (center = null);
					setLCR();
				}
				if (GameCanvas.isPointerHoldIn(itemRightEdge - num, itemStartY, indexSize, 5 * stepY))
				{
					int num4 = (GameCanvas.pyLast - itemStartY) / stepY;
					num4 = num4 * 2 + 1;
					indexSelect = num4;
					left = (center = null);
					setLCR();
					Sound.play(Sound.MBClick, 0.5f);
				}
				if (GameCanvas.isPointerHoldIn(bottomX, bottomY, bottomW, indexSize))
				{
					int num5 = (GameCanvas.pxLast - bottomX) / (num + 3);
					if (num5 < 0)
					{
						num5 = 0;
					}
					if (num5 > 6)
					{
						num5 = 6;
					}
					indexSelect = 10 + num5;
					left = (center = null);
					setLCR();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
		else if (indexMenu == 5)
		{
			if (!GameCanvas.isPointerJustRelease)
			{
				return;
			}
			ensureMountSlotCoords();
			for (int i = 0; i < xMounts.Length; i++)
			{
				if (i == 4)
				{
					if (GameCanvas.isPointerHoldIn(xMounts[i], yMounts[i], 84, 75) && GameCanvas.isPointerClick)
					{
						indexTitle = 1;
						indexSelect = 4;
						setLCR();
						if (!GameCanvas.isTouchControlSmallScreen)
						{
							if (currentCharViewInfo.arrItemMounts[4] != null && center != null)
							{
								actionPerform(center.idAction, center.p);
							}
							else
							{
								isPaintItemInfo = false;
							}
						}
					}
				}
				else
				{
					if (!GameCanvas.isPointerHoldIn(xMounts[i], yMounts[i], indexSize, indexSize) || !GameCanvas.isPointerClick)
					{
						continue;
					}
					indexTitle = 1;
					indexSelect = i;
					setLCR();
					if (!GameCanvas.isTouchControlSmallScreen)
					{
						if (currentCharViewInfo.arrItemMounts[indexSelect] != null)
						{
							actionPerform(center.idAction, center.p);
						}
						else
						{
							isPaintItemInfo = false;
						}
					}
				}
			}
		}
		else
		{
			if (indexMenu != 6)
			{
				return;
			}
			if (indexBijuuMenu == 0)
			{
				if (!GameCanvas.isPointerJustRelease)
				{
					return;
				}
				ensureMountSlotCoords();
				for (int j = 0; j < xMounts.Length; j++)
				{
					if (j == 4)
					{
						if (GameCanvas.isPointerHoldIn(xMounts[j], yMounts[j], 84, 75) && GameCanvas.isPointerClick)
						{
							indexTitle = 1;
							indexSelect = 4;
							setLCR();
							if (!GameCanvas.isTouchControlSmallScreen)
							{
								if (currentCharViewInfo.arrItemViThu[4] != null && center != null)
								{
									actionPerform(center.idAction, center.p);
								}
								else
								{
									isPaintItemInfo = false;
								}
							}
						}
					}
					else
					{
						if (!GameCanvas.isPointerHoldIn(xMounts[j], yMounts[j], indexSize, indexSize) || !GameCanvas.isPointerClick)
						{
							continue;
						}
						indexTitle = 1;
						indexSelect = j;
						setLCR();
						if (!GameCanvas.isTouchControlSmallScreen)
						{
							if (currentCharViewInfo.arrItemViThu[indexSelect] != null)
							{
								actionPerform(center.idAction, center.p);
							}
							else
							{
								isPaintItemInfo = false;
							}
						}
					}
				}
				return;
			}
			if (indexBijuuMenu == 1)
			{
				if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX + 5, popupY + 52, popupW - 10, 130) && GameCanvas.isPointerClick)
				{
					int num6 = (GameCanvas.py - (popupY + 52)) / 32;
					num6++;
					if (num6 == indexTiemNang)
					{
						actBijuuMenuPoint();
					}
					indexTitle = num6;
					indexTiemNang = num6;
					setLCR();
				}
				return;
			}
			ScrollResult scrollResult6 = scrMain.updateKey();
			if (scrollResult6.isDowning || scrollResult6.isFinish)
			{
				if (indexSelect != scrollResult6.selected)
				{
					indexSelect = scrollResult6.selected;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = -1;
					}
					left = (center = null);
					setLCR();
					scrInfo.clear();
					indexRow = 0;
				}
				indexTitle = 1;
			}
			else
			{
				ScrollResult scrollResult7 = scrInfo.updateKey();
				if ((scrollResult7.isDowning || scrollResult7.isFinish) && indexRow != scrollResult7.selected)
				{
					indexRow = scrollResult7.selected;
				}
			}
		}
	}

	public void updateKeySelectZone()
	{
		if (!isPaintZone || GameCanvas.currentDialog != null)
		{
			return;
		}
		bool flag = false;
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
		{
			indexSelect--;
			if (indexSelect < 0)
			{
				indexSelect = zones.Length - 1;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
		{
			indexSelect++;
			if (indexSelect >= zones.Length)
			{
				indexSelect = 0;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			if (indexSelect + zoneCol <= zones.Length - 1)
			{
				indexSelect += zoneCol;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
		{
			if (indexSelect - zoneCol >= 0)
			{
				indexSelect -= zoneCol;
			}
			flag = true;
		}
		if (flag)
		{
			scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
		}
		if (!GameCanvas.isTouch)
		{
			return;
		}
		ScrollResult scrollResult = scrMain.updateKey();
		if (scrollResult.isDowning || scrollResult.isFinish)
		{
			indexSelect = scrollResult.selected;
			if (scrollResult.isFinish)
			{
				Sound.play(Sound.MBClick, 0.5f);
			}
		}
	}

	public void updateKeyAlert()
	{
		if (!isPaintAlert || GameCanvas.currentDialog != null)
		{
			return;
		}
		bool flag = false;
		if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexRow++;
			if (indexRow >= texts.size())
			{
				indexRow = 0;
			}
			flag = true;
		}
		else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
		{
			indexRow--;
			if (indexRow < 0)
			{
				indexRow = texts.size() - 1;
			}
			flag = true;
		}
		if (flag)
		{
			scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
		}
		if (GameCanvas.isTouch)
		{
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				flag = true;
			}
		}
		if (!flag || indexRow < 0 || indexRow >= texts.size())
		{
			return;
		}
		string text = (string)texts.elementAt(indexRow);
		int num = -1;
		fnick = null;
		alertURL = null;
		center = null;
		ChatTextField.gI().center = null;
		if ((num = text.IndexOf("http://")) >= 0)
		{
			alertURL = text.Substring(num);
			center = new Command(mResources.OPEN_LINK, 12000);
			if (!GameCanvas.isTouch)
			{
				ChatTextField.gI().center = new Command(mResources.OPEN_LINK, null, 12000, null);
			}
		}
		else
		{
			if ((num = text.IndexOf("@")) < 0)
			{
				return;
			}
			string text2 = text.Substring(2);
			text2 = text2.Trim();
			num = text2.IndexOf("@");
			string text3 = text2.Substring(num);
			int num2 = -1;
			num2 = text3.IndexOf(" ");
			num2 = ((num2 > 0) ? (num2 + num) : (num + text3.Length));
			fnick = text2.Substring(num + 1, num2 - 1);
			if (!fnick.Equals(string.Empty) && !fnick.Equals(Char.getMyChar().cName) && !fnick.Equals(mResources.SERVER_ALERT.Substring(0, 5)) && !fnick.Equals(mResources.SERVER_ALERT))
			{
				center = new Command(mResources.SELECT, 12009, fnick);
				if (!GameCanvas.isTouch)
				{
					ChatTextField.gI().center = new Command(mResources.SELECT, null, 12009, fnick);
				}
			}
			else
			{
				fnick = null;
				center = null;
			}
		}
	}


	private void setCharFocusCommand()
	{
		MyVector filtered = getFilteredCharsInMap();
		if (indexRow >= 0 && indexRow < filtered.size())
		{
			if (getFilteredCharIndex(cLastFocusID) == indexRow)
			{
				left = new Command(mResources.UNSELECT, 14002);
				return;
			}
			left = new Command(mResources.SELECT, 14003);
			center = new Command(string.Empty, 14003);
		}
		else
		{
			left = (center = null);
		}
	}

	public void updateSelectList()
	{
		if (!isPaintRankedList && !isPaintTeam && !isPaintClanList && !isPaintFindTeam && !isPaintFriend && !isPaintEnemies && !isPaintCharInMap && !isPaintList && !isPaintAuctionBuy)
		{
			return;
		}
		if (isPaintAuctionBuy)
		{
			if (!isPaintAuctionBuy)
			{
				return;
			}
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexSelect = scrollResult.selected;
				if (indexSelect >= arrItemStands.Length)
				{
					indexSelect = -1;
				}
				if (indexSelect >= 0)
				{
					indexTitle = 1;
				}
				updateCommandForUI();
			}
			return;
		}
		if (isPaintTeam)
		{
			updateTeamTabInput();
			MyVector list = (teamTabIndex == 0) ? vParty : vPartyRequest;
			if (list.size() == 0)
			{
				return;
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= list.size())
				{
					indexRow = list.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setPartyCommand();
		}
		else if (isPaintClanList)
		{
			int clanListCount = ClanList.getCount();
			if (clanListCount == 0)
			{
				return;
			}
			ScrollResult scrollResult = scrMain.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				if (indexRow != scrollResult.selected)
				{
					indexRow = scrollResult.selected;
					ClanList.updateButtons();
				}
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= clanListCount)
				{
					indexRow = clanListCount - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				ClanList.updateButtons();
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				ClanList.updateButtons();
			}
		}
		else if (isPaintFindTeam)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= vPtMap.size())
				{
					indexRow = vPtMap.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			refreshFindTeam();
		}
		else if (isPaintFriend)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setFriendCommand();
		}
		else if (isPaintEnemies)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setEnemiesCommand();
		}
		else if (isPaintCharInMap)
		{
			MyVector filtered = getFilteredCharsInMap();
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= filtered.size())
				{
					indexRow = System.Math.Max(0, filtered.size() - 1);
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			if (cLastFocusID > 0 && !GameCanvas.isTouch)
			{
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setCharFocusCommand();
		}
		else if (isPaintList)
		{
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= vList.size())
				{
					indexRow = vList.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setDunListCommand();
		}
		else if (isPaintRankedList)
		{
			if (GameCanvas.keyPressedz[Key.NUM8])
			{
				indexRow++;
				if (indexRow >= vList.size())
				{
					indexRow = vList.size() - 1;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			setRankedListCommand();
		}
		if (GameCanvas.isTouch && GameCanvas.currentDialog == null && !GameCanvas.menu.showMenu)
		{
			MyVector myVector = null;
			if (isPaintTeam)
			{
				myVector = (teamTabIndex == 0) ? vParty : vPartyRequest;
			}
			else if (isPaintFriend)
			{
				myVector = vFriend;
			}
			else if (isPaintEnemies)
			{
				myVector = vEnemies;
			}
			else if (isPaintFindTeam)
			{
				myVector = vPtMap;
			}
			else if (isPaintCharInMap)
			{
				myVector = getFilteredCharsInMap();
			}
			else if (isPaintList)
			{
				myVector = vList;
			}
			else if (isPaintRankedList)
			{
				myVector = vList;
			}
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (scrollResult2.isDowning || scrollResult2.isFinish)
			{
				indexRow = scrollResult2.selected;
				if (indexRow >= myVector.size())
				{
					indexRow = -1;
				}
				if (isPaintTeam)
				{
					setPartyCommand();
				}
				else if (isPaintFriend)
				{
					setFriendCommand();
				}
				else if (isPaintEnemies)
				{
					setEnemiesCommand();
				}
				else if (isPaintCharInMap)
				{
					setCharFocusCommand();
				}
				else if (isPaintList)
				{
					setDunListCommand();
				}
				else if (isPaintRankedList)
				{
					setRankedListCommand();
				}
			}
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private void setRankedListCommand()
	{
		if (vList.size() > 0 && indexRow >= 0 && indexRowMax > 0)
		{
			center = new Command(mResources.RANKED_MATCH, 14024);
			left = new Command(mResources.PLAYER_INFO, 14025);
		}
		else
		{
			center = null;
			left = null;
		}
	}

	private void setDunListCommand()
	{
		if (vList.size() > 0 && indexRow >= 0 && indexRowMax > 0)
		{
			center = new Command(mResources.SELECT, 14021);
		}
		else
		{
			center = null;
		}
	}

	private void setEnemiesCommand()
	{
		if (vEnemies.size() > 0 && indexRow >= 0 && indexRowMax > 0)
		{
			center = new Command(mResources.SELECT, 11078);
		}
		else
		{
			center = null;
		}
	}

	private void setFriendCommand()
	{
		if (vFriend.size() > 0 && indexRow >= 0 && indexRowMax > 0 && indexRow < vFriend.size())
		{
			Friend friend = (Friend)vFriend.elementAt(indexRow);
			center = new Command(mResources.SELECT, 11079);
		}
		else
		{
			center = null;
		}
	}

	private void setPartyCommand()
	{
		center = null;
		if (teamTabIndex == 1)
		{
			setPartyRequestCommand();
			return;
		}
		if (indexRow == -1)
		{
			return;
		}
		if (((Party)vParty.elementAt(0)).charId == Char.getMyChar().charID)
		{
			Party party = (Party)vParty.elementAt(indexRow);
			if (party.charId != Char.getMyChar().charID)
			{
				center = new Command(mResources.SELECT, 11080, party.name);
			}
		}
		else
		{
			Party party2 = (Party)vParty.elementAt(indexRow);
			if (party2.charId != Char.getMyChar().charID)
			{
				center = new Command(mResources.SELECT, 12009, party2.name);
			}
		}
	}

	private void setPartyRequestCommand()
	{
		left = null;
		center = null;
		if (vPartyRequest.size() > 0)
		{
			left = new Command("Xóa DS", 110809);
		}
		if (vPartyRequest.size() == 0 || indexRow < 0 || indexRow >= vPartyRequest.size())
		{
			return;
		}
		if (isMyPartyLeader())
		{
			center = new Command(mResources.SELECT, 110808);
		}
	}

	private void actSetPartyRequestCommand()
	{
		if (vPartyRequest.size() == 0 || indexRow < 0 || indexRow >= vPartyRequest.size())
		{
			return;
		}
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ACCEPT, 110806));
		myVector.addElement(new Command(mResources.CANCEL, 110807));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actClearPartyRequestList()
	{
		vPartyRequest.removeAllElements();
		indexRow = 0;
		scrMain.clear();
		refreshTeam();
	}

	private void actAcceptPartyRequest()
	{
		Party request = getSelectedPartyRequest();
		if (request == null)
		{
			return;
		}
		string name = request.name;
		Service.gI().acceptPleaseParty(name);
		removePartyRequest(name);
		refreshTeam();
	}

	private void actRejectPartyRequest()
	{
		Party request = getSelectedPartyRequest();
		if (request == null)
		{
			return;
		}
		Service.gI().rejectPleaseParty(request.name);
		removePartyRequest(request.name);
		refreshTeam();
	}

	private Party getSelectedPartyRequest()
	{
		if (vPartyRequest.size() == 0 || indexRow < 0 || indexRow >= vPartyRequest.size())
		{
			return null;
		}
		return (Party)vPartyRequest.elementAt(indexRow);
	}

	private void updateTeamTabInput()
	{
		if (teamTabIndex == 1 && GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
		{
			int cbX = popupX + 14;
			int cbY = popupY + popupH - 16;
			if (GameCanvas.px >= cbX && GameCanvas.px <= cbX + 120 && GameCanvas.py >= cbY - 4 && GameCanvas.py <= cbY + 18)
			{
				isAutoAcceptPartyRequest = !isAutoAcceptPartyRequest;
				SaveAutoSettings();
				autoAcceptPendingPartyRequests();
				refreshTeam();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				Sound.play(Sound.MBClick, 0.5f);
				return;
			}
		}
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[Key.NUM6])
		{
			teamTabIndex = (teamTabIndex == 0) ? 1 : 0;
			indexRow = 0;
			scrMain.clear();
			refreshTeam();
		}
		if (GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
		{
			int tab = getSimpleTabIndexAt(TEAM_TABS, popupX, popupW, popupY + 6, TEAM_TAB_W, TEAM_TAB_H, TEAM_TAB_GAP, GameCanvas.px, GameCanvas.py);
			if (tab >= 0)
			{
				if (teamTabIndex != tab)
				{
					teamTabIndex = tab;
					indexRow = 0;
					scrMain.clear();
					refreshTeam();
					Sound.play(Sound.MBClick, 0.5f);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
	}

    // Read-only classification for this tab's farm. Native UI keeps all of its own input and lock flags.
    internal bool TabFarmManualZoneUi()
    {
        if (isPaintZone) return true;
        Menu menu = GameCanvas.menu;
        if (menu == null || !menu.showMenu || menu.menuItems == null ||
            menu.menuSelectedItem < 0 || menu.menuSelectedItem >= menu.menuItems.size()) return false;
        Command command = menu.menuItems.elementAt(menu.menuSelectedItem) as Command;
        if (command == null) return false;
        int action = command.idAction;
        return action == 110016 || action == 110024 || action == 11067;
    }

    internal void TabFarmUiState(out bool gameOwnsInput, out bool uiOwnsInput, out bool blocksFarm)
    {
        Dialog dialog = GameCanvas.currentDialog;
        Menu menu = GameCanvas.menu;
        bool menuOpen = menu != null && menu.showMenu;
        ChatTextField chat = ChatTextField.gI();
        bool chatOwns = (chat != null && chat.isShow) || (isPaintAuctionSale && tfText != null && tfText.isFocus) ||
            ChatPopup.currentMultilineChatPopup != null;
        bool popup = isPaintPopup();
        uiOwnsInput = dialog != null || menuOpen || chatOwns || popup;
        gameOwnsInput = !uiOwnsInput && !isLockKey;
        // Cho phép auto vẫn chạy khi mở hành trang, cộng kỹ năng/tiềm năng, xem thông tin, shop, cài auto... chỉ tạm dừng khi đang giao dịch.
        blocksFarm = isPaintTrade;
    }

	public bool isPaintPopup()
	{
		if (isPaintRankedList || isPaintLuckySpin || isPaintItemInfo || isPaintInfoMe || isPaintStore || isPaintEliteShop || isPaintAuctionBuy || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintAlert || isPaintZone || isPaintAuto || isPaintTeam || isPaintClanList || isPaintClan || isPaintFindTeam || isPaintTask || isPaintFriend || isPaintList || isPaintEnemies || isPaintCharInMap || isPaintLucky_Draw || DCTK.isShow || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc || isDauGia || isPaintPhucLoi|| isPaintHoatDong || isPaintRanking || isPaintAdminPanel || isPaintDameLog || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintTinNhan || isPaintItemDell || isPaintNpcList || isPaintAutoUseConfig)
		{
			return true;
		}
		return false;
	}

	public bool isNotPaintTouchControl()
	{
		if (!GameCanvas.isTouch || Char.ischangingMap || isPaintZone || isPaintAuto)
		{
			return true;
		}
		if (ChatTextField.gI().isShow)
		{
			return true;
		}
		if (center == cmdDead && GameCanvas.isTouchControlLargeScreen)
		{
			return true;
		}
		if (GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return true;
		}
		return false;
	}

	public bool isPaintUI()
	{
		if (isPaintAuto || isPaintStore || isPaintLuckySpin || isPaintEliteShop || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionBuy || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc|| isPaintItemDell)
		{
			return true;
		}
		return false;
	}

	public bool isOpenUI()
	{
		if (isPaintAuto || isPaintItemInfo || isPaintLuckySpin || isPaintInfoMe || isPaintStore || isPaintEliteShop || isPaintWeapon || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu || isPaintStack || isPaintStackLock || isPaintGrocery || isPaintGroceryLock || isPaintUpGrade || isPaintAuctionBuy || isPaintAuctionSale || isPaintConvert || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintUpPearl || isPaintLuyenThach || isPaintBox || isPaintTrade || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintGiaoDo || isPaintGotNgoc || isPaintThaoNgoc|| isPaintItemDell)
		{
			return true;
		}
		return false;
	}

	public static bool isSmallUI()
	{
		if (isPaintRankedList || (isPaintInfoMe && indexMenu == 6 && indexBijuuMenu != 0) || (isPaintInfoMe && indexMenu > 0 && indexMenu < 5) || isPaintAuto || isPaintZone || (isPaintClan && (indexMenu == 0 || indexMenu == 1 || indexMenu == 3 || indexMenu == 4)) || isPaintClanList || isDauGia || isPaintPhucLoi || isPaintTinNhan || isPaintHoatDong || isPaintRanking || isPaintAdminPanel || isPaintDameLog || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintCharInMap || isPaintTeam || isPaintFindTeam || isPaintFriend || isPaintList || isPaintEnemies || isPaintTask || isPaintAlert || isPaintLucky_Draw || DCTK.isShow || isPaintItemDell || isPaintNpcList || isPaintAutoUseConfig)
		{
			return true;
		}
		return false;
	}

	public void actionBuy(Item item)
	{
		Command ok = new Command(mResources.ACCEPT, 11055, item);
		GameCanvas.inputDlg.show(mResources.INPUT_QUANTITY, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void actionSale(Item item)
	{
		GameCanvas.inputDlg.tfInput.getText();
		if (item.quantity > 1)
		{
			Command ok = new Command(mResources.ACCEPT, 110562, item);
			GameCanvas.inputDlg.show(mResources.INPUT_QUANTITY, ok, TField.INPUT_TYPE_NUMERIC);
		}
		else
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMSALEITEM, new Command(mResources.YES, 11061, item), new Command(mResources.NO, 1));
		}
	}

	public void actionCoinOut()
	{
		Command ok = new Command(mResources.ACCEPT, 11042);
		GameCanvas.inputDlg.show(mResources.INPUT_COIN, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void actionCoinTrade()
	{
		Command ok = new Command(mResources.ACCEPT, 110361);
		GameCanvas.inputDlg.show(mResources.INPUT_COIN, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void actionCoinIn()
	{
		Command ok = new Command(mResources.ACCEPT, 11043);
		GameCanvas.inputDlg.show(mResources.INPUT_COIN, ok, TField.INPUT_TYPE_NUMERIC);
	}

	public void updateKeyBuyItemUI()
	{
		if (GameCanvas.currentDialog != null || !isPaintUI())
		{
			return;
		}
		if (indexTitle == 0)
		{
			updateKeyBuyItemUITitle();
		}
		else if (indexTitle >= 1)
		{
			if (isPaintItemInfo)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexRow--;
					if (indexRow < 0)
					{
						indexRow = indexRowMax - 1;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
			}
			else
			{
				if (isPaintAuto)
				{
					if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexRow--;
						if (indexRow < 0)
						{
							indexRow = indexRowMax;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						int num = ((_autoTabIndex == 2) ? (indexRow + 4) : indexRow);
						if (num == 0)
						{
							Char.aHpValue -= 10;
							if (Char.aHpValue < 10)
							{
								Char.aHpValue = 10;
							}
						}
						else if (num == 1)
						{
							Char.aMpValue -= 10;
							if (Char.aMpValue < 10)
							{
								Char.aMpValue = 10;
							}
						}
						else if (num == 2)
						{
							Char.aFoodValue -= 10;
							if (Char.aFoodValue <= 0)
							{
								Char.aFoodValue = 1;
							}
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						int num = ((_autoTabIndex == 2) ? (indexRow + 4) : indexRow);
						if (num == 0)
						{
							Char.aHpValue += 10;
							if (Char.aHpValue > 90)
							{
								Char.aHpValue = 90;
							}
						}
						else if (num == 1)
						{
							Char.aMpValue += 10;
							if (Char.aMpValue > 90)
							{
								Char.aMpValue = 90;
							}
						}
						else if (num == 2)
						{
							if (Char.aFoodValue == 1)
							{
								Char.aFoodValue = 10;
							}
							else
							{
								Char.aFoodValue += 10;
								if (Char.aFoodValue > 70)
								{
									Char.aFoodValue = 70;
								}
							}
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexRow++;
						if (indexRow > indexRowMax)
						{
							indexRow = 0;
						}
					}
				}
				if (!GameCanvas.isTouch)
				{
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
				}
				else if (isPaintTrade && indexMenu == 0)
				{
					int num = 12;
					if (indexTitle == 1)
					{
						if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
						{
							indexSelect--;
							if (indexSelect < 0)
							{
								indexSelect = num - 1;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
						{
							if (indexSelect == 2)
							{
								indexTitle = 2;
								indexSelect = 0;
							}
							else if (indexSelect == 5)
							{
								indexTitle = 2;
								indexSelect = 3;
							}
							else if (indexSelect == 8)
							{
								indexTitle = 2;
								indexSelect = 6;
							}
							else if (indexSelect == 11)
							{
								indexTitle = 2;
								indexSelect = 9;
							}
							else if (indexSelect == 14)
							{
								indexTitle = 2;
								indexSelect = 12;
							}
							else
							{
								indexSelect++;
								if (indexSelect >= num)
								{
									indexSelect = 0;
								}
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
						{
							if (indexSelect + 3 <= num - 1)
							{
								indexSelect += 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
						{
							if (indexSelect >= 0 && indexSelect < 3)
							{
								indexTitle = 0;
								indexSelect = 0;
							}
							else if (indexSelect - 3 >= 0)
							{
								indexSelect -= 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
					}
					else if (indexTitle == 2)
					{
						if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
						{
							if (indexSelect == 0)
							{
								indexTitle = 1;
								indexSelect = 2;
							}
							else if (indexSelect == 3)
							{
								indexTitle = 1;
								indexSelect = 5;
							}
							else if (indexSelect == 6)
							{
								indexTitle = 1;
								indexSelect = 8;
							}
							else if (indexSelect == 9)
							{
								indexTitle = 1;
								indexSelect = 11;
							}
							else if (indexSelect == 12)
							{
								indexTitle = 1;
								indexSelect = 14;
							}
							else
							{
								indexSelect--;
								if (indexSelect < 0)
								{
									indexSelect = num - 1;
								}
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
						{
							indexSelect++;
							if (indexSelect >= num)
							{
								indexSelect = 0;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
						{
							if (indexSelect + 3 <= num - 1)
							{
								indexSelect += 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
						else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
						{
							if (indexSelect >= 0 && indexSelect < 3)
							{
								indexTitle = 0;
								indexSelect = 0;
							}
							else if (indexSelect - 3 >= 0)
							{
								indexSelect -= 3;
							}
							left = (center = null);
							updateCommandForUI();
						}
					}
					if (!GameCanvas.isTouch)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
					}
				}
				else if (isPaintLuckySpin)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 8;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						indexSelect++;
						if (indexSelect > 8)
						{
							indexSelect = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						if (indexSelect + 3 < 9)
						{
							indexSelect += 3;
						}
					}
					else if ((GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24]) && indexSelect - 3 >= 0)
					{
						indexSelect -= 3;
					}
					if (!GameCanvas.isTouch)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
					}
				}
				else if (isPaintAuctionSale && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle--;
						if (indexTitle < 0)
						{
							indexTitle = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle++;
						if (indexTitle > 2)
						{
							indexTitle = 2;
						}
					}
					updateCommandForUI();
				}
				else if (isPaintAuctionBuy)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						if (arrItemStands != null)
						{
							indexSelect -= 5;
							if (indexSelect < 0)
							{
								indexSelect = arrItemStands.Length - 1;
							}
							scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
							updateCommandForUI();
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						if (arrItemStands != null)
						{
							indexSelect += 5;
							if (indexSelect >= arrItemStands.Length)
							{
								indexSelect = 0;
							}
							scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
							updateCommandForUI();
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						if (arrItemStands != null)
						{
							indexSelect++;
							if (indexSelect >= arrItemStands.Length)
							{
								indexSelect = 0;
							}
							scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
							updateCommandForUI();
						}
					}
					else if ((GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24]) && arrItemStands != null)
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexTitle = 0;
						}
						scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
						updateCommandForUI();
					}
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
				}
				else if ((isPaintGiaoDo || isPaintKhamNgoc || isPaintUpGrade || isPaintConvert) && indexTitle == 1 && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 1;
						}
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
					{
						indexSelect++;
						if (indexSelect > 1)
						{
							indexSelect = 0;
						}
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle = 2;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle = 0;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					if (!GameCanvas.isTouch)
					{
						GameCanvas.clearKeyHold();
						GameCanvas.clearKeyPressed();
					}
				}
				else if ((isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc) && indexTitle == 1 && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle = 2;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle = 0;
						indexSelect = 0;
						left = (center = null);
						updateCommandForUI();
					}
					GameCanvas.clearKeyHold();
					GameCanvas.clearKeyPressed();
				}
				else if ((isPaintGotNgoc || isPaintThaoNgoc) && indexMenu == 0)
				{
					if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
					{
						indexTitle--;
						if (indexTitle < 0)
						{
							indexTitle = 0;
						}
					}
					else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
					{
						indexTitle++;
						if (indexTitle > 1)
						{
							indexTitle = 1;
						}
					}
					updateCommandForUI();
				}
				int maxIndexForCurrentStore = getMaxIndexForCurrentStore();
				if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = maxIndexForCurrentStore - 1;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
				{
					indexSelect++;
					if (indexSelect >= maxIndexForCurrentStore)
					{
						indexSelect = 0;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					if (indexSelect + columns <= maxIndexForCurrentStore - 1)
					{
						indexSelect += columns;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					if (indexSelect >= 0 && indexSelect < columns)
					{
						indexTitle = 0;
						indexSelect = 0;
						if ((isPaintKhamNgoc || isPaintUpGrade || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintConvert || isPaintLuyenNgoc) && indexMenu == 0)
						{
							indexTitle = 1;
						}
					}
					else if (indexSelect - columns >= 0)
					{
						indexSelect -= columns;
					}
					left = (center = null);
					updateCommandForUI();
					scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
				}
			}
		}
		if (GameCanvas.isTouch)
		{
			updateKeyBuyItemUITouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private int getMaxIndexForCurrentStore()
	{
		int num = 0;
		try
		{
			if (isPaintEliteShop)
			{
				num = ((arrItemElites.Length % columns != 0) ? ((arrItemElites.Length / columns + 1) * columns) : arrItemElites.Length);
			}
			else if (isPaintStore)
			{
				if (indexMenu == 0)
				{
					num = ((arrItemStore.Length % columns != 0) ? ((arrItemStore.Length / columns + 1) * columns) : arrItemStore.Length);
				}
				else if (indexMenu == 1)
				{
					num = ((arrItemBook.Length % columns != 0) ? ((arrItemBook.Length / columns + 1) * columns) : arrItemBook.Length);
				}
				else if (indexMenu == 2)
				{
					num = ((arrItemFashion.Length % columns != 0) ? ((arrItemFashion.Length / columns + 1) * columns) : arrItemFashion.Length);
				}
				else if (indexMenu == 52)
				{
					num = ((arrItemFashion.Length % columns != 0) ? ((arrItemFashion.Length / columns + 1) * columns) : arrItemFashion.Length);
				}
			}
			else if (isPaintNonNam)
			{
				num = ((arrItemNonNam.Length % columns != 0) ? ((arrItemNonNam.Length / columns + 1) * columns) : arrItemNonNam.Length);
			}
			else if (isPaintNonNu)
			{
				num = ((arrItemNonNu.Length % columns != 0) ? ((arrItemNonNu.Length / columns + 1) * columns) : arrItemNonNu.Length);
			}
			else if (isPaintAoNam)
			{
				num = ((arrItemAoNam.Length % columns != 0) ? ((arrItemAoNam.Length / columns + 1) * columns) : arrItemAoNam.Length);
			}
			else if (isPaintAoNu)
			{
				num = ((arrItemAoNu.Length % columns != 0) ? ((arrItemAoNu.Length / columns + 1) * columns) : arrItemAoNu.Length);
			}
			else if (isPaintGangTayNam)
			{
				num = ((arrItemGangTayNam.Length % columns != 0) ? ((arrItemGangTayNam.Length / columns + 1) * columns) : arrItemGangTayNam.Length);
			}
			else if (isPaintGangTayNu)
			{
				num = ((arrItemGangTayNu.Length % columns != 0) ? ((arrItemGangTayNu.Length / columns + 1) * columns) : arrItemGangTayNu.Length);
			}
			else if (isPaintQuanNam)
			{
				num = ((arrItemQuanNam.Length % columns != 0) ? ((arrItemQuanNam.Length / columns + 1) * columns) : arrItemQuanNam.Length);
			}
			else if (isPaintQuanNu)
			{
				num = ((arrItemQuanNu.Length % columns != 0) ? ((arrItemQuanNu.Length / columns + 1) * columns) : arrItemQuanNu.Length);
			}
			else if (isPaintGiayNam)
			{
				num = ((arrItemGiayNam.Length % columns != 0) ? ((arrItemGiayNam.Length / columns + 1) * columns) : arrItemGiayNam.Length);
			}
			else if (isPaintGiayNu)
			{
				num = ((arrItemGiayNu.Length % columns != 0) ? ((arrItemGiayNu.Length / columns + 1) * columns) : arrItemGiayNu.Length);
			}
			else if (isPaintLien)
			{
				num = ((arrItemLien.Length % columns != 0) ? ((arrItemLien.Length / columns + 1) * columns) : arrItemLien.Length);
			}
			else if (isPaintNhan)
			{
				num = ((arrItemNhan.Length % columns != 0) ? ((arrItemNhan.Length / columns + 1) * columns) : arrItemNhan.Length);
			}
			else if (isPaintNgocBoi)
			{
				num = ((arrItemNgocBoi.Length % columns != 0) ? ((arrItemNgocBoi.Length / columns + 1) * columns) : arrItemNgocBoi.Length);
			}
			else if (isPaintPhu)
			{
				num = ((arrItemPhu.Length % columns != 0) ? ((arrItemPhu.Length / columns + 1) * columns) : arrItemPhu.Length);
			}
			else if (isPaintWeapon)
			{
				num = ((arrItemWeapon.Length % columns != 0) ? ((arrItemWeapon.Length / columns + 1) * columns) : arrItemWeapon.Length);
			}
			else if (isPaintStack)
			{
				num = ((arrItemStack.Length % columns != 0) ? ((arrItemStack.Length / columns + 1) * columns) : arrItemStack.Length);
			}
			else if (isPaintStackLock)
			{
				num = ((arrItemStackLock.Length % columns != 0) ? ((arrItemStackLock.Length / columns + 1) * columns) : arrItemStackLock.Length);
			}
			else if (isPaintGrocery)
			{
				num = ((arrItemGrocery.Length % columns != 0) ? ((arrItemGrocery.Length / columns + 1) * columns) : arrItemGrocery.Length);
			}
			else if (isPaintGroceryLock)
			{
				num = ((arrItemGroceryLock.Length % columns != 0) ? ((arrItemGroceryLock.Length / columns + 1) * columns) : arrItemGroceryLock.Length);
			}
			if (isPaintBox)
			{
				num = Char.getMyChar().arrItemBox.Length;
			}
			if (isPaintItemDell)
			{
				num = cfgArrItemDell.Length;
			}
			if (indexMenu == 1 && !isPaintStore)
			{
				num = Char.getMyChar().arrItemBag.Length;
			}
		}
		catch (Exception ex)
		{
			Out.println(" loi tai getMaxIndex  " + ex.ToString());
		}
		if ((isPaintUpPearl || isPaintLuyenThach || isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc) && indexMenu == 0)
		{
			num = 24;
		}
		else if ((isPaintKhamNgoc || isPaintUpGrade || isPaintConvert) && indexMenu == 0)
		{
			num = 18;
		}
		else if (num < 30)
		{
			num = 30;
		}
		return num;
	}

	private void getCurrentStoreData()
	{
		if (indexMenu == 0)
		{
			Service.gI().requestItem(14);
		}
		else if (indexMenu == 1)
		{
			Service.gI().requestItem(15);
		}
		else if (indexMenu == 2)
		{
			Service.gI().requestItem(32);
		}
		else if (indexMenu == 3)
		{
			Service.gI().requestItem(34);
		}
		else if (indexMenu == 52)
		{
			Service.gI().requestItem(32);
		}
	}

	private void updateKeyBuyItemUITouch()
	{
		if (GameCanvas.menu.showMenu || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX, popupY, popupW, Hitem) && (!isPaintItemInfo || GameCanvas.w >= 320) && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(gW2 - 80, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu--;
				updateCommandForUI();
				Sound.play(Sound.MBClick, 0.5f);
			}
			if (GameCanvas.isPointerHoldIn(gW2 + 10, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu++;
				updateCommandForUI();
				Sound.play(Sound.MBClick, 0.5f);
			}
			indexTitle = 0;
			if (!isPaintUI())
			{
				if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
			}
			else
			{
				if (isPaintStore)
				{
					if (indexMenu < 0)
					{
						indexMenu = mResources.TITLESTORE.Length - 1;
					}
					else if (indexMenu > mResources.TITLESTORE.Length - 1)
					{
						indexMenu = 0;
					}
					getCurrentStoreData();
				}
				else if (isPaintAuctionBuy)
				{
					if (indexMenu < 0)
					{
						indexMenu = mResources.MENUSTANDS.Length - 1;
					}
					else if (indexMenu > mResources.MENUSTANDS.Length - 1)
					{
						indexMenu = 0;
					}
					arrItemStands = null;
					Service.gI().menu(0, 28, 0, indexMenu);
					indexSelect = -1;
				}
				else if (isPaintEliteShop || isPaintAuto)
				{
					indexMenu = 0;
				}
				else if (indexMenu < 0)
				{
					indexMenu = 1;
				}
				else if (indexMenu > 1)
				{
					indexMenu = 0;
				}
				if (isPaintEliteShop)
				{
					indexMenu = 0;
				}
			}
			isPaintItemInfo = false;
			scrMain.clear();
		}
		if (isPaintItemInfo)
		{
			ScrollResult scrollResult = scrInfo.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
			if (!GameCanvas.isTouchControlLargeScreen)
			{
				return;
			}
		}
		if (isPaintAuto)
		{
			if (GameCanvas.keyPressedz[13])
			{
				GameCanvas.keyPressedz[13] = false;
				resetButton();
				return;
			}
			bool isRealClick = GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease;
			if (GameCanvas.isTouch && isRealClick && Paint.isHoldCloseButtonX(popupX, popupY, popupW))
			{
				Sound.play(Sound.MBClick, 0.5f);
				resetButton();
				GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
				return;
			}
			if (GameCanvas.isTouch)
			{
				scrMain.updateKey();
			}
			else
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					if (indexRow == 0)
					{
						indexTitle--;
						indexRow = -1;
					}
					else
					{
						indexRow--;
					}
					scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
				}
			}

			if (GameCanvas.isTouch && isRealClick)
			{
				int tab = getSimpleTabIndexAt(AUTO_UI_TABS, popupX, popupW, popupY + 6, _autoTabW, _autoTabH, _autoTabGap, GameCanvas.px, GameCanvas.py);
				if (tab >= 0)
				{
					if (_autoTabIndex != tab)
					{
						_autoTabIndex = tab;
						Sound.play(Sound.MBClick, 0.5f);
						indexRow = 0;
						scrMain.clear();
						updateCommandForUI();
					}
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}

			if (GameCanvas.isTouch && isRealClick)
			{
				int boxX = popupX + 7;
				int boxY = popupY + 32;
				int boxW = popupW - 14;
				int boxH = popupH - 53;
				if (GameCanvas.px < boxX || GameCanvas.px > boxX + boxW || GameCanvas.py < boxY || GameCanvas.py > boxY + boxH)
				{
					return;
				}

				int yBase = popupY + 39;
				if (_autoTabIndex == 0)
				{
					int col1X = popupX + 14;
					int col2X = popupX + popupW / 3 + 6;
					int col3X = popupX + (popupW * 2) / 3 + 4;

					// Kiểm tra các ô thông số / nút phụ trước
					int ySpeed = yBase + 3 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (isGameSpeed && GameCanvas.px >= col1X + 86 && GameCanvas.px <= col1X + 114 && GameCanvas.py >= ySpeed - 1 && GameCanvas.py <= ySpeed + 15)
					{
						GameCanvas.inputDlg.show("Nhập tốc độ game (1-20, mặc định 8)", new Command(mResources.OK, 15150), TField.INPUT_TYPE_NUMERIC);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yJoy = yBase + 4 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (!Main.isPC && GameCanvas.px >= col1X + 90 && GameCanvas.px <= col1X + 128 && GameCanvas.py >= yJoy - 2 && GameCanvas.py <= yJoy + 16)
					{
						resetButton();
						global::TouchKeyLayout.OpenEditor();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yLoad = yBase + 5 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (GameCanvas.px >= col1X && GameCanvas.px <= col1X + 102 && GameCanvas.py >= yLoad - 3 && GameCanvas.py <= yLoad + 18)
					{
						LoadSettingFromTab1();
						Sound.play(Sound.MBClick, 0.5f);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yPk = yBase + 3 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (isAutoPK && GameCanvas.px >= col2X + 60 && GameCanvas.px <= col2X + 112 && GameCanvas.py >= yPk - 2 && GameCanvas.py <= yPk + 15)
					{
						autoPkMode = (autoPkMode + 1) % 3;
						RMS.saveRMSInt("autoPkMode", autoPkMode);
						int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
						Service.gI().changePk(desiredPk);
						SaveAutoSettings();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int ySp = yBase + 5 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (GameCanvas.px >= col2X + 84 && GameCanvas.px <= col2X + 118 && GameCanvas.py >= ySp - 1 && GameCanvas.py <= ySp + 15)
					{
						GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}

					// Kiểm tra click vào từng dòng 3 cột (7 hàng)
					for (int r = 0; r < 7; r++)
					{
						int yy = yBase + r * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						// Cột 1 (hàng 0..4 là checkbox, hàng 5 là LoadSetting đã xử lý trên)
						if (r < 5 && GameCanvas.px >= col1X && GameCanvas.px <= col1X + 84)
						{
							if (r == 0)
							{
								Sound.isSound = !Sound.isSound;
								RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
								GameMidlet.isPlaySound = Sound.isSound;
								Sound.bMuzikDisable = !Sound.isSound;
								if (!Sound.isSound)
								{
									Sound.stopAll();
									Sound.stopAllBg();
								}
							}
							else if (r == 1)
							{
								isNightMode = !isNightMode;
								if (isNightMode)
								{
									GameCanvas.typeBg = 2;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[2];
									GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl1");
									GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun1");
								}
								else
								{
									GameCanvas.typeBg = TileMap.bgID;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[TileMap.bgID];
									if (GameCanvas.typeBg >= 0 && GameCanvas.typeBg <= 1)
									{
										GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl0");
										GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun0");
									}
									else if (GameCanvas.typeBg == 7 || GameCanvas.typeBg == 11 || GameCanvas.typeBg == 12)
									{
										GameCanvas.imgCloud = ((TileMap.mapID == 20) ? null : GameCanvas.loadImage("/bg/cl0"));
										GameCanvas.imgSun = null;
									}
									else if (GameCanvas.typeBg == 13 || GameCanvas.typeBg == 15)
									{
										GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl2");
										GameCanvas.imgSun = null;
									}
									else
									{
										GameCanvas.imgCloud = null;
										GameCanvas.imgSun = null;
									}
								}
							}
							else if (r == 2)
							{
								GameCanvas.lowGraphic = !GameCanvas.lowGraphic;
								RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
							}
							else if (r == 3)
							{
								isGameSpeed = !isGameSpeed;
								UnityEngine.Time.timeScale = isGameSpeed ? ((gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f)) : 1f;
							}
							else if (r == 4)
							{
								isTouchKey = !isTouchKey;
								RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 2
						int col2Max = (r == 3 && isAutoPK) ? (col2X + 58) : (col2X + 84);
						if (r < 6 && GameCanvas.px >= col2X && GameCanvas.px <= col2Max)
						{
							if (r == 0) isVoicePrivate = !isVoicePrivate;
							else if (r == 1) isVoicePublic = !isVoicePublic;
							else if (r == 2) isVoiceWorld = !isVoiceWorld;
							else if (r == 3)
							{
								isAutoPK = !isAutoPK;
								RMS.saveRMSInt("isAutoPK", isAutoPK ? 1 : 0);
								if (isAutoPK)
								{
									int desiredPk2 = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
									Service.gI().changePk(desiredPk2);
									_autoPkSyncedOnce = true;
								}
								else
								{
									_autoPkSyncedOnce = false;
								}
							}
							else if (r == 4) nhanvat = !nhanvat;
							else if (r == 5)
							{
								GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 3: Nhóm Ẩn...
						if (GameCanvas.px >= col3X && GameCanvas.px <= popupX + popupW - 10)
						{
							if (r == 0) isHidePlayer = !isHidePlayer;
							else if (r == 1) isPaintChatSummary = !isPaintChatSummary;
							else if (r == 2) isHideWeaponFashion = !isHideWeaponFashion;
							else if (r == 3) isHideMask = !isHideMask;
							else if (r == 4) isHideFashion = !isHideFashion;
							else if (r == 5) doToggleHideMount();
							else if (r == 6)
							{
								isHideNotifyBar = !isHideNotifyBar;
								if (isHideNotifyBar)
								{
									InfoMe.clearDisplay();
								}
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}

				if (_autoTabIndex == 1)
				{
					int col1X = popupX + 14;
					int col2X = popupX + popupW / 3 + 6;
					int col3X = popupX + (popupW * 2) / 3 - 2;

					for (int i = 0; i < 5; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						// Ô thông số %HP, %MP, thức ăn & nút Chỉnh Auto dùng item
						if (i == 0 && Char.isAHP && GameCanvas.px >= col1X + 74 && GameCanvas.px <= col1X + 102)
						{
							GameCanvas.inputDlg.show(mResources.AHP_TEXT, new Command(mResources.OK, 1511), TField.INPUT_TYPE_NUMERIC);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 0 && Char.isAHP && GameCanvas.px >= col1X + 103 && GameCanvas.px <= col1X + 132)
						{
							GameCanvas.inputDlg.show(mResources.AMP_TEXT, new Command(mResources.OK, 1512), TField.INPUT_TYPE_NUMERIC);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 1 && Char.isAFood && GameCanvas.px >= col1X + 84 && GameCanvas.px <= col1X + 115)
						{
							MyVector myVector = new MyVector();
							for (int lv = 0; lv < 8; lv++)
							{
								myVector.addElement(new Command(mResources.ALEVEL[lv], 15130 + lv));
							}
							GameCanvas.menu.startAt(myVector, 0);
							GameCanvas.menu.disableClose = true;
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 0 && GameCanvas.px >= col3X + 90 && GameCanvas.px <= col3X + 132)
						{
							openAutoUseConfigModal();
							Sound.play(Sound.MBClick, 0.5f);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 1 checkbox (0..2)
						int c1Max = (i == 0) ? (col1X + 73) : (col1X + 83);
						if (i < 3 && GameCanvas.px >= col1X && GameCanvas.px <= c1Max)
						{
							indexRow = i;
							indexTitle = 1;
							doAutoSelect();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 2 checkbox (0..3)
						if (i < 4 && GameCanvas.px >= col2X && GameCanvas.px <= col3X - 6)
						{
							if (i == 0) Char.isABuff = !Char.isABuff;
							else if (i == 1) isAutoManaShield = !isAutoManaShield;
							else if (i == 2) isAutoBurnAndHide = !isAutoBurnAndHide;
							else if (i == 3) isAutoClone = !isAutoClone;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 3 checkbox (0..4)
						int c3Max = (i == 0) ? (col3X + 88) : (popupX + popupW - 10);
						if (GameCanvas.px >= col3X && GameCanvas.px <= c3Max)
						{
							if (i == 0) isAutoUseItem = !isAutoUseItem;
							else if (i == 1) cfgDieMP = !cfgDieMP;
							else if (i == 2) cfgReMap = !cfgReMap;
							else if (i == 3) HoiSinhLuong = !HoiSinhLuong;
							else if (i == 4) cfgChuyenMapHetBoss = !cfgChuyenMapHetBoss;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}

				if (_autoTabIndex == 2)
				{
					int cx = popupX + 17;
					int col2X = popupX + popupW / 2 + 4;
					for (int i = 0; i < 5; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						if (i == 0 && GameCanvas.px >= cx && GameCanvas.px <= cx + 120)
						{
							Char.isANoPick = !Char.isANoPick;
							if (Char.isANoPick)
							{
								Char.cfgLootGood = false;
								Char.cfgLootAll = false;
								Char.cfgLootById = false;
							}
							else if (!Char.cfgLootGood && !Char.cfgLootAll && !Char.cfgLootById)
							{
								Char.cfgLootGood = true;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 1)
						{
							if (GameCanvas.px >= cx && GameCanvas.px <= col2X - 8)
							{
								Char.isANoPick = false;
								Char.cfgLootGood = !Char.cfgLootGood;
								if (Char.cfgLootGood) Char.cfgLootAll = false;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							if (GameCanvas.px >= col2X && GameCanvas.px <= popupX + popupW - 12)
							{
								Char.isANoPick = false;
								Char.cfgLootAll = !Char.cfgLootAll;
								if (Char.cfgLootAll) Char.cfgLootGood = false;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
						if (i == 2)
						{
							if (GameCanvas.px >= cx + 92 && GameCanvas.px <= cx + 150)
							{
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, 15164), TField.INPUT_TYPE_ANY);
								GameCanvas.inputDlg.tfInput.setText(Char.cfgLootItemIds ?? string.Empty);
								return;
							}
							if (GameCanvas.px >= cx && GameCanvas.px <= cx + 90)
							{
								Char.isANoPick = false;
								Char.cfgLootById = !Char.cfgLootById;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
						if (i == 3 && GameCanvas.px >= cx && GameCanvas.px <= cx + 120)
						{
							HutVatPham = !HutVatPham;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 4)
						{
							if (GameCanvas.px >= cx + 92 && GameCanvas.px <= cx + 154)
							{
								right = new Command(mResources.CLOSE, gI(), 11087, null);
								indexMenu = 0;
								isPaintAuto = false;
								isPaintItemDell = true;
								setPopupSize(FRAME_M_W, FRAME_M_H);
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							if (GameCanvas.px >= cx && GameCanvas.px <= cx + 90)
							{
								cfgAutoSellItem = !cfgAutoSellItem;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
					}
					return;
				}

				if (_autoTabIndex == 3)
				{
					int cx = popupX + 17;
					int col2X = popupX + popupW / 2 + 4;
					for (int i = 0; i < 4; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						if (GameCanvas.px >= cx && GameCanvas.px <= col2X - 8)
						{
							if (i == 0) cfgDanhQuai = !cfgDanhQuai;
							else if (i == 1) cfgTinhAnh = !cfgTinhAnh;
							else if (i == 2) cfgThuLinh = !cfgThuLinh;
							else if (i == 3) cfgPriorityBoss = !cfgPriorityBoss;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i < 3 && GameCanvas.px >= col2X && GameCanvas.px <= popupX + popupW - 12)
						{
							if (i == 0) cfgPriorityPlayer = !cfgPriorityPlayer;
							else if (i == 1) cfgDongBang = !cfgDongBang;
							else if (i == 2) cfgHideSkill = !cfgHideSkill;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}
			}
		}
		if (isPaintEliteShop || isPaintStore || isPaintBox || isPaintGrocery || isPaintGroceryLock || isPaintStack || isPaintStackLock || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintWeapon || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu|| isPaintItemDell)
		{
			ScrollResult scrollResult3 = scrMain.updateKey();
			if ((scrollResult3.isFinish || scrollResult3.isDowning) && indexSelect != scrollResult3.selected)
			{
				indexTitle = 1;
				indexSelect = scrollResult3.selected;
				left = (center = null);
				isPaintItemInfo = false;
				if (scrollResult3.isDowning)
				{
					Sound.play(Sound.MBClick, 0.5f);
				}
				updateCommandForUI();
			}
			if (scrollResult3.isFinish && scrollResult3.selected >= 0 && !isPaintBox && !isPaintItemDell)
			{
				int sel = scrollResult3.selected;
				long now = mSystem.currentTimeMillis();
				if (sel == _lastShopTapIndex && indexMenu == _lastShopTapMenu && now - _lastShopTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastShopTapIndex = -1;
					_lastShopTapMenu = -1;
					_lastShopTapMs = 0L;
					indexTitle = 1;
					indexSelect = sel;
					if (isPaintNpcShopWithBagTab() && indexMenu == 1)
					{
						Item bagItem = getItemFocus(3);
						if (bagItem != null)
						{
							if (!bagItem.isdontSale())
							{
								Service.gI().saleItem2(bagItem.indexUI, 1);
								Sound.play(Sound.MBClick, 0.5f);
							}
							else
							{
								InfoMe.addInfo("Vật phẩm này không thể bán!", 20, mFont.tahoma_7_yellow);
							}
						}
					}
					else
					{
						int buyTypeUI = getCurrentNpcShopBuyTypeUI();
						if (buyTypeUI >= 0)
						{
							Item shopItem = getItemFocus(buyTypeUI);
							if (shopItem != null)
							{
								Service.gI().buyItem(shopItem.typeUI, shopItem.indexUI, 1);
								Sound.play(Sound.MBClick, 0.5f);
							}
						}
					}
				}
				else
				{
					_lastShopTapIndex = sel;
					_lastShopTapMenu = indexMenu;
					_lastShopTapMs = now;
				}
			}
		}
		else if (isPaintTrade)
		{
			if (indexMenu == 0)
			{
				indexPointer(popupX + 4, popupY + Hitem + 15, 3, 4, 1);
				indexPointer(popupX + popupW - 3 - 3 * indexSize, popupY + Hitem + 15, 3, 4, 2);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult4 = scrMain.updateKey();
				if ((scrollResult4.isFinish || scrollResult4.isDowning) && indexSelect != scrollResult4.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult4.selected;
					if (scrollResult4.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintUpPearl || isPaintLuyenThach)
		{
			if (indexMenu == 0)
			{
				indexPointer(popupX + 4, popupY + Hitem + 3, 6, 4, 1);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult5 = scrMain.updateKey();
				if ((scrollResult5.isFinish || scrollResult5.isDowning) && indexSelect != scrollResult5.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult5.selected;
					if (scrollResult5.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 74, ystart - indexSize - 3, indexSize, indexSize))
				{
					indexTitle = 1;
					indexSelect = 0;
					Sound.play(Sound.MBClick, 0.5f);
					updateCommandForUI();
				}
				indexPointer(popupX + 4, popupY + 2 * Hitem + 5, 6, 4, 2);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult6 = scrMain.updateKey();
				if ((scrollResult6.isFinish || scrollResult6.isDowning) && indexSelect != scrollResult6.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult6.selected;
					if (scrollResult6.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintUpGrade || isPaintConvert || isPaintKhamNgoc)
		{
			if (indexMenu == 0)
			{
				doTouchUpgrade();
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult7 = scrMain.updateKey();
				if ((scrollResult7.isFinish || scrollResult7.isDowning) && indexSelect != scrollResult7.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult7.selected;
					if (scrollResult7.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
			}
		}
		else if (isPaintGiaoDo)
		{
			if (indexMenu == 0)
			{
				ScrollResult scrollResult8 = scrMain.updateKey();
				if ((scrollResult8.isFinish || scrollResult8.isDowning) && indexSelect != scrollResult8.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult8.selected;
					left = (center = null);
					isPaintItemInfo = false;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult9 = scrMain.updateKey();
				if ((scrollResult9.isFinish || scrollResult9.isDowning) && indexSelect != scrollResult9.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult9.selected;
					updateCommandForUI();
				}
			}
		}
		else if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 75, popupY + 69, indexSize, indexSize))
				{
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						indexTitle = 1;
						updateCommandForUI();
					}
				}
				else if (GameCanvas.isPointerHoldIn(tfText.x, tfText.y, tfText.width, tfText.height) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					indexTitle = 2;
					tfText.isFocus = true;
					right = tfText.cmdClear;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult10 = scrMain.updateKey();
				if ((scrollResult10.isFinish || scrollResult10.isDowning) && indexSelect != scrollResult10.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult10.selected;
					updateCommandForUI();
				}
			}
		}
		else if (isPaintLuckySpin)
		{
			int num = ((!Main.isPC) ? 36 : 40);
			if (GameCanvas.isPointerHoldIn(xstart, ystart, num * 3, num * 3) && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				int num2 = (GameCanvas.pxLast - xstart) / num + (GameCanvas.pyLast - ystart) / num * 3;
				indexSelect = num2;
				indexTitle = 1;
				updateCommandForUI();
				doviewCardsInfo();
			}
		}
		else
		{
			if (!isPaintGotNgoc && !isPaintThaoNgoc)
			{
				return;
			}
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 75, popupY + 69, indexSize, indexSize) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					indexTitle = 1;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult11 = scrMain.updateKey();
				if ((scrollResult11.isFinish || scrollResult11.isDowning) && indexSelect != scrollResult11.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult11.selected;
					updateCommandForUI();
				}
			}
		}
	}

	private bool isCanLuyenThach()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			Item item = arrItemUpPeal[i];
			if (item != null)
			{
				if (item.template.id == 455)
				{
					num++;
				}
				else if (item.template.id == 456)
				{
					num2++;
				}
				else if (item.template.type == 26)
				{
					num3++;
					num4 = item.template.id;
				}
			}
		}
		if (num >= 9 || num2 >= 9 || (num4 >= 10 && num >= 3 && num3 == 1) || (num4 >= 11 && num2 >= 3 && num3 == 1))
		{
			return true;
		}
		return false;
	}

	private void updateKeyBuyItemUITitle()
	{
		left = (center = null);
		if (isPaintLuckySpin)
		{
			return;
		}
		if (isPaintItemDell)
        {
            left = null;
        }
		if (isPaintBox)
		{
			if (svTitle.Equals(string.Empty))
			{
				if (indexMenu == 0)
				{
					left = new Command(mResources.MENU, 11115);
				}
				else if (indexMenu == 1)
				{
					left = new Command(mResources.MENU, 11116);
				}
			}
			else
			{
				left = null;
			}
		}
		else if (indexMenu == 1 && isPaintTrade && typeTrade == 0)
		{
			left = cmdTradeSendMoney;
		}
		else if (indexMenu == 1 && !isPaintStore && !isPaintEliteShop && !isPaintUpPearl && !isPaintLuyenThach && !isPaintUpGrade && !isPaintConvert && !isPaintSplit && !isPaintTinhluyen && !isPaintDichChuyen && !isPaintTrade && !isPaintAuctionBuy && !isPaintAuctionSale && !isPaintLuyenNgoc && !isPaintKhamNgoc && !isPaintGiaoDo && !isPaintGotNgoc)
		{
			left = new Command(mResources.SORT, 110221);
		}
		if (isPaintLuyenThach && indexMenu == 0)
		{
			if (isCanLuyenThach())
			{
				left = new Command(mResources.BEGIN, 1600);
			}
		}
		else if (isPaintTinhluyen)
		{
			try
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						if (itemSplit != null)
						{
							left = new Command(mResources.SELECT, 11103);
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, itemSplit);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
						}
					}
					else if (indexTitle == 2)
					{
						Item item = arrItemSplit[indexSelect];
						if (item != null)
						{
							if (GameCanvas.isTouchControlLargeScreen)
							{
								updateItemInfo(3, item);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item);
							}
							left = new Command(mResources.MOVEOUT, 1605);
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (itemSplit != null)
						{
							left = new Command(mResources.SELECT, 1604);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] == null)
					{
						left = null;
						isPaintItemInfo = false;
					}
					else
					{
						left = new Command(mResources.SELECT, 11106);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		else if (isPaintDichChuyen)
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (itemSplit != null && itemSplit.upgrade > 13)
					{
						left = new Command(mResources.SELECT, 11103);
					}
					else if (itemSplit != null)
					{
						left = cmdSplitMoveOut;
					}
					else
					{
						isPaintItemInfo = false;
					}
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(3, itemSplit);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
					}
				}
				else if (indexTitle == 2)
				{
					Item item2 = arrItemSplit[indexSelect];
					if (item2 != null)
					{
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, item2);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item2);
						}
					}
					else
					{
						isPaintItemInfo = false;
					}
					if (itemSplit != null && itemSplit.upgrade > 13)
					{
						left = new Command(mResources.SELECT, 1604);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] == null)
				{
					left = null;
					isPaintItemInfo = false;
				}
				else
				{
					left = new Command(mResources.SELECT, 1606);
				}
			}
		}
		if (isPaintUpPearl && indexMenu == 0)
		{
			int num = 0;
			for (int i = 0; i < arrItemUpPeal.Length; i++)
			{
				if (arrItemUpPeal[i] != null)
				{
					num++;
					if (num >= 2)
					{
						left = new Command(mResources.BEGIN, 11062);
						break;
					}
				}
			}
		}
		if (isPaintUpGrade && indexMenu == 0 && itemUpGrade != null)
		{
			for (int j = 0; j < arrItemUpGrade.Length; j++)
			{
				if (arrItemUpGrade[j] != null)
				{
					center = new Command(string.Empty, 110981);
					left = new Command(mResources.BEGIN, 110981);
					break;
				}
			}
		}
		if (isPaintKhamNgoc && indexMenu == 0 && itemUpGrade != null && itemSplit != null)
		{
			for (int k = 0; k < arrItemUpGrade.Length; k++)
			{
				if (arrItemUpGrade[k] != null)
				{
					center = new Command(string.Empty, 341);
					left = new Command(mResources.BEGIN, 341);
					break;
				}
			}
		}
		if (isPaintAuctionSale && indexMenu == 0 && itemSell != null && tfText != null && !tfText.getText().Equals(string.Empty) && Char.getMyChar().xu >= 5000)
		{
			left = new Command(mResources.SALE, 15002);
		}
		if (isPaintGotNgoc && indexMenu == 0 && itemSplit != null && Char.getMyChar().xu >= coinGotngoc[itemSplit.upgrade])
		{
			left = new Command(mResources.BEGIN, 111031);
		}
		if (isPaintConvert && indexMenu == 0 && indexTitle == 0)
		{
			for (int l = 0; l < arrItemConvert.Length; l++)
			{
				if (arrItemConvert[l] == null)
				{
					left = null;
					break;
				}
				if (l == arrItemConvert.Length - 1)
				{
					left = new Command(mResources.BEGIN, 140131);
				}
			}
		}
		if (isPaintSplit && indexMenu == 0 && itemSplit != null && itemSplit.upgrade > 0)
		{
			left = new Command(mResources.BEGIN, 11105);
		}
		if (isPaintTrade && indexMenu == 0)
		{
			if (typeTrade == 0)
			{
				left = cmdTradeLock;
			}
			else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
			{
				left = cmdTradeAccept;
			}
		}
		if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexTitle = 1;
			indexSelect = 0;
			indexRow = -1;
			scrMain.clear();
			scrInfo.clear();
			updateCommandForUI();
		}
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
		{
			indexSelect = 0;
			indexRow = -1;
			indexMenu--;
			scrMain.clear();
			scrInfo.clear();
			if (isPaintAuctionBuy)
			{
				if (indexMenu < 0)
				{
					indexMenu = mResources.MENUSTANDS.Length - 1;
				}
				Service.gI().menu(0, 28, 0, indexMenu);
				arrItemStands = null;
				indexSelect = -1;
			}
			else if (isPaintEliteShop || isPaintAuto)
			{
				indexMenu = 0;
			}
			else if (indexMenu < 0)
			{
				if (isPaintStore)
				{
					indexMenu = mResources.TITLESTORE.Length - 1;
				}
				else
				{
					indexMenu = 1;
				}
			}
			left = (center = null);
			if (isPaintStore)
			{
				getCurrentStoreData();
			}
			if (isPaintEliteShop && arrItemElites == null && indexMenu == 0)
			{
				Service.gI().requestItem(35);
			}
		}
		if (!GameCanvas.keyPressedz[Key.NUM6] && !GameCanvas.keyPressedz[22])
		{
			return;
		}
		indexSelect = 0;
		indexRow = -1;
		indexMenu++;
		scrMain.clear();
		scrInfo.clear();
		if (isPaintAuctionBuy)
		{
			if (indexMenu > mResources.MENUSTANDS.Length - 1)
			{
				indexMenu = 0;
			}
			Service.gI().menu(0, 28, 0, indexMenu);
			arrItemStands = null;
			indexSelect = -1;
		}
		else if (isPaintEliteShop || isPaintAuto)
		{
			indexMenu = 0;
		}
		else if (isPaintStore)
		{
			if (indexMenu > 2)
			{
				indexMenu = 0;
			}
		}
		else if (indexMenu > 1)
		{
			indexMenu = 0;
		}
		left = (center = null);
		if (isPaintStore)
		{
			if (indexMenu == 0)
			{
				Service.gI().requestItem(14);
			}
			else if (indexMenu == 1)
			{
				Service.gI().requestItem(15);
			}
			else if (indexMenu == 2)
			{
				Service.gI().requestItem(32);
			}
		}
		if (isPaintEliteShop && arrItemElites == null && indexMenu == 0)
		{
			Service.gI().requestItem(35);
		}
	}

	private void doTouchUpgrade()
	{
		int x = popupX + 45;
		int y = popupY + 32;
		int x2 = popupX + 100;
		if (!GameCanvas.isPointerJustRelease)
		{
			return;
		}
		if (GameCanvas.isPointerHoldIn(x, y, 29, 29))
		{
			indexTitle = 1;
			indexSelect = 0;
			Sound.play(Sound.MBClick, 0.5f);
			updateCommandForUI();
		}
		if (GameCanvas.isPointerHoldIn(x2, y, 29, 29))
		{
			indexTitle = 1;
			indexSelect = 1;
			Sound.play(Sound.MBClick, 0.5f);
			updateCommandForUI();
			if (isPaintUpPearl && indexMenu == 0)
			{
				for (int i = 0; i < arrItemUpPeal.Length; i++)
				{
					if (arrItemUpPeal[i] != null)
					{
						center = new Command(mResources.ACCEPT, 11062);
						break;
					}
				}
			}
		}
		if (GameCanvas.isPointerHoldIn(popupX, popupY + 2 * Hitem + 5, popupW, popupH - Hitem * 3))
		{
			indexPointer(popupX, popupY + 2 * Hitem + 5, 6, 3, 2);
		}
	}

	private void doUPPOINT()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 11064));
		myVector.addElement(new Command(mResources.UPPOINTS, 11065));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void saleItem()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].quantity > 1)
		{
			left = new Command(mResources.SALE, 11072);
		}
		else
		{
			left = new Command(mResources.SALE, 11073);
		}
	}

	public void updateCommandForUI()
	{
		left = (center = null);
		if (isPaintClanList)
		{
			 ClanList.updateButtons();
		}
		if (isPaintHoatDong)
		{
			HoatDong.syncCommandBar();
			return;
		}
		if (isPaintDameLog)
		{
			DameLogScr.syncCommandBar();
			return;
		}
		if (isPaintPhucLoi)
		{
			return;
		}
		if (indexSelect < 0)
		{
			return;
		}
		if (isPaintAuto)
		{
			right = null;
			if (indexTitle == 1 && !GameCanvas.isTouch)
			{
				left = new Command(mResources.SELECT, 1510);
			}
			return;
		}
		if (isPaintLuckySpin)
		{
			if (indexTitle == 1)
			{
				left = new Command(mResources.SELECT, 1506);
				center = new Command(string.Empty, 1507);
			}
			return;
		}
		if (isPaintEliteShop)
		{
			if (indexMenu != 0)
			{
				return;
			}
			Item item = getItemFocus(35);
			if (item != null)
			{
				left = cmdEliteShopBuy;
				if (!GameCanvas.isTouchControlLargeScreen)
				{
					center = cmdEliteShopView;
				}
				else
				{
					actView(35);
				}
			}
			return;
		}
		if (isPaintStore)
		{
			if (indexMenu == 52)
			{
				Item item2 = getItemFocus(32);
				if (item2 != null)
				{
					left = cmdStoreFashionBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdStoreFashionView;
					}
					else
					{
						actView(32);
					}
				}
			}
			else if (indexMenu == 0)
			{
				Item item3 = getItemFocus(14);
				if (item3 != null)
				{
					left = cmdStoreBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdStoreView;
					}
					else
					{
						actView(14);
					}
				}
			}
			else if (indexMenu == 1)
			{
				Item item4 = getItemFocus(15);
				if (item4 != null)
				{
					left = cmdStoreLockBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdStoreLockView;
					}
					else
					{
						actView(15);
					}
				}
			}
			else if (indexMenu == 2)
			{
				Item item5 = getItemFocus(32);
				if (item5 != null)
				{
					left = cmdStoreFashionBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdStoreFashionView;
					}
					else
					{
						actView(32);
					}
				}
			}
			else
			{
				if (indexMenu != 3)
				{
					return;
				}
				Item item6 = getItemFocus(34);
				if (item6 != null)
				{
					left = cmdClanStoreBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdClanStoreView;
					}
					else
					{
						actView(34);
					}
				}
			}
			return;
		}
		if (isPaintNonNam)
		{
			if (indexMenu == 0)
			{
				Item item7 = getItemFocus(20);
				if (item7 != null)
				{
					left = cmdNonNamBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdNonNamView;
					}
					else
					{
						actView(20);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintNonNu)
		{
			if (indexMenu == 0)
			{
				Item item8 = getItemFocus(21);
				if (item8 != null)
				{
					left = cmdNonNuBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdNonNuView;
					}
					else
					{
						actView(21);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintAoNam)
		{
			if (indexMenu == 0)
			{
				Item item9 = getItemFocus(22);
				if (item9 != null)
				{
					left = cmdAoNamBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdAoNamView;
					}
					else
					{
						actView(22);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintAoNu)
		{
			if (indexMenu == 0)
			{
				Item item10 = getItemFocus(23);
				if (item10 != null)
				{
					left = cmdAoNuBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdAoNuView;
					}
					else
					{
						actView(23);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGangTayNam)
		{
			if (indexMenu == 0)
			{
				Item item11 = getItemFocus(24);
				if (item11 != null)
				{
					left = cmdGangTayNamBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdGangTayNamView;
					}
					else
					{
						actView(24);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGangTayNu)
		{
			if (indexMenu == 0)
			{
				Item item12 = getItemFocus(25);
				if (item12 != null)
				{
					left = cmdGangTayNuBuy;
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = cmdGangTayNuView;
					}
					else
					{
						actView(25);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintQuanNam)
		{
			if (indexMenu == 0)
			{
				Item item13 = getItemFocus(26);
				if (item13 != null)
				{
					left = new Command(mResources.BUY, 11092, item13);
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11088, item13);
					}
					else
					{
						updateItemInfo(26, item13);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintQuanNu)
		{
			if (indexMenu == 0)
			{
				Item item14 = getItemFocus(27);
				if (item14 != null)
				{
					left = new Command(mResources.BUY, 11092, item14);
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11089);
					}
					else
					{
						updateItemInfo(27, item14);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGiayNam)
		{
			if (indexMenu == 0)
			{
				Item item15 = getItemFocus(28);
				if (item15 != null)
				{
					left = new Command(mResources.BUY, 11092, item15);
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11090);
					}
					else
					{
						updateItemInfo(28, item15);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintGiayNu)
		{
			if (indexMenu == 0)
			{
				Item item16 = getItemFocus(29);
				if (item16 != null)
				{
					left = new Command(mResources.BUY, 11092, item16);
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11091);
					}
					else
					{
						updateItemInfo(29, item16);
					}
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintLien)
		{
			if (indexMenu == 0)
			{
				Item item17 = getItemFocus(16);
				if (item17 != null)
				{
					left = new Command(mResources.BUY, 11092, item17);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(16, item17);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110923);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintNhan)
		{
			if (indexMenu == 0)
			{
				Item item18 = getItemFocus(17);
				if (item18 != null)
				{
					left = new Command(mResources.BUY, 11092, item18);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(17, item18);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110924);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintNgocBoi)
		{
			if (indexMenu == 0)
			{
				Item item19 = getItemFocus(18);
				if (item19 != null)
				{
					left = new Command(mResources.BUY, 11092, item19);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(18, item19);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110925);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintPhu)
		{
			if (indexMenu == 0)
			{
				Item item20 = getItemFocus(19);
				if (item20 != null)
				{
					left = new Command(mResources.BUY, 11092, item20);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(19, item20);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110926);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintWeapon)
		{
			if (indexMenu == 0)
			{
				Item item21 = getItemFocus(2);
				if (item21 != null)
				{
					left = new Command(mResources.BUY, 11092, item21);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(2, item21);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11093);
					}
				}
				else
				{
					isPaintItemInfo = false;
				}
			}
			else if (indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				saleItem();
			}
		}
		else if (isPaintStack)
		{
			if (indexMenu == 0)
			{
				Item item22 = getItemFocus(6);
				if (item22 != null)
				{
					left = new Command(mResources.BUY, 11092, item22);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(6, item22);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11094);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintStackLock)
		{
			if (indexMenu == 0)
			{
				Item item23 = getItemFocus(7);
				if (item23 != null)
				{
					left = new Command(mResources.BUY, 11092, item23);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(7, item23);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11095);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintGrocery)
		{
			if (indexMenu == 0)
			{
				Item item24 = getItemFocus(8);
				if (item24 != null)
				{
					left = new Command(mResources.BUY, 11092, item24);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(8, item24);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11096);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintGroceryLock)
		{
			if (indexMenu == 0)
			{
				Item item25 = getItemFocus(9);
				if (item25 != null)
				{
					left = new Command(mResources.BUY, 11092, item25);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(9, item25);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11097);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					saleItem();
				}
				else
				{
					left = cmdBagSortItem;
				}
			}
		}
		else if (isPaintUpGrade)
		{
			if (AutoUpgrade.isRunning)
			{
				left = new Command("Dừng Auto", 111025);
				center = null;
				return;
			}
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (itemUpGrade != null)
					{
						if (indexSelect == 0)
						{
							left = new Command(mResources.SELECT, 11098);
							if (GameCanvas.isTouchControlLargeScreen)
							{
								isViewNext = false;
								updateItemInfo(3, itemUpGrade);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11099);
							}
						}
						else if (indexSelect == 1 && !itemUpGrade.isUpMax())
						{
							if (GameCanvas.isTouchControlLargeScreen)
							{
								isViewNext = true;
								updateItemInfo(3, itemUpGrade);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 110991);
							}
						}
					}
					else
					{
						isPaintItemInfo = false;
					}
				}
				else if (indexTitle == 2)
				{
					Item item26 = getItemFocus(10);
					isViewNext = false;
					if (item26 != null)
					{
						left = new Command(mResources.SELECT, 11100);
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, item26);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11101);
						}
					}
					else
					{
						left = null;
						isPaintItemInfo = false;
						if (itemUpGrade != null)
						{
							for (int i = 0; i < arrItemUpGrade.Length; i++)
							{
								if (arrItemUpGrade[i] != null)
								{
									left = new Command(mResources.BEGIN, 110981);
									break;
								}
							}
						}
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					left = new Command(mResources.SELECT, 11102);
				}
				else
				{
					left = null;
				}
			}
		}
		else if (isPaintConvert)
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (indexSelect == 0)
					{
						if (arrItemConvert[0] != null)
						{
							left = new Command(mResources.SELECT, 14013);
							if (GameCanvas.isTouchControlLargeScreen)
							{
								updateItemInfo(3, arrItemConvert[indexSelect]);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14016);
							}
						}
					}
					else if (indexSelect == 1)
					{
						if (arrItemConvert[1] != null)
						{
							left = new Command(mResources.SELECT, 14013);
							if (GameCanvas.isTouchControlLargeScreen)
							{
								updateItemInfo(3, arrItemConvert[indexSelect]);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 14016);
							}
						}
					}
					else
					{
						isPaintItemInfo = false;
					}
				}
				else if (indexTitle == 2)
				{
					Item item27 = null;
					int num = indexSelect + 2;
					if (num <= arrItemConvert.Length - 1)
					{
						item27 = arrItemConvert[num];
					}
					if (item27 != null)
					{
						left = new Command(mResources.MOVEOUT, 140151);
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, item27);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 140161);
						}
					}
					else
					{
						left = new Command(mResources.BEGIN, 140131);
						for (int j = 0; j < arrItemConvert.Length; j++)
						{
							if (arrItemConvert[j] == null)
							{
								left = null;
								break;
							}
						}
						isPaintItemInfo = false;
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					left = new Command(mResources.SELECT, 14012);
				}
				else
				{
					left = null;
				}
			}
		}
		else if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 2)
				{
					tfText.isFocus = true;
					right = tfText.cmdClear;
				}
				else
				{
					tfText.isFocus = false;
					right = cmdCloseAll;
				}
				long num2 = 0L;
				try
				{
					string rawPrice = (tfText.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
					long.TryParse(rawPrice, out num2);
				}
				catch (Exception)
				{
				}
				if (itemSell != null && num2 > 0L && num2 <= 1000000000000L && Char.getMyChar().xu >= 5000L)
				{
					left = new Command(mResources.SALE, 15002);
				}
				if (indexTitle == 1 && itemSell != null)
				{
					left = new Command(mResources.SELECT, 1500);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(3, itemSell);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1501);
					}
				}
			}
			else if (indexMenu == 1)
			{
				right = cmdCloseAll;
				if (Char.getMyChar().arrItemBag[indexSelect] != null)
				{
					left = new Command(mResources.SELECT, 1503);
				}
				else
				{
					left = null;
					isPaintItemInfo = false;
				}
			}
		}
		else
		{
			if (isPaintAuctionBuy)
			{
				if (indexTitle != 1 || arrItemStands == null || indexSelect < 0 || indexSelect >= arrItemStands.Length)
				{
					return;
				}
				ItemStands itemStands = arrItemStands[indexSelect];
				if (itemStands != null)
				{
					left = new Command(mResources.SELECT, 1504);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						actionPerform(1505, null);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1505);
					}
				}
				return;
			}
			if (isPaintSplit)
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						if (itemSplit != null && itemSplit.upgrade > 0)
						{
							left = new Command(mResources.SELECT, 11103);
						}
						else if (itemSplit != null)
						{
							left = cmdSplitMoveOut;
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, itemSplit);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
						}
					}
					else if (indexTitle == 2)
					{
						Item item28 = arrItemSplit[indexSelect];
						if (item28 != null)
						{
							if (GameCanvas.isTouchControlLargeScreen)
							{
								updateItemInfo(3, item28);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item28);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (itemSplit != null && itemSplit.upgrade > 0)
						{
							left = new Command(mResources.BEGIN, 11105);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] == null)
					{
						left = null;
						isPaintItemInfo = false;
					}
					else
					{
						left = new Command(mResources.SELECT, 11106);
					}
				}
			}
			else if (isPaintTinhluyen)
			{
				try
				{
					if (indexMenu == 0)
					{
						if (indexTitle == 1)
						{
							if (itemSplit != null)
							{
								left = new Command(mResources.SELECT, 11103);
							}
							else
							{
								isPaintItemInfo = false;
							}
							if (GameCanvas.isTouchControlLargeScreen)
							{
								updateItemInfo(3, itemSplit);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
							}
						}
						else if (indexTitle == 2)
						{
							Item item29 = arrItemSplit[indexSelect];
							if (item29 != null)
							{
								if (GameCanvas.isTouchControlLargeScreen)
								{
									updateItemInfo(3, item29);
								}
								else
								{
									center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item29);
								}
								left = new Command(mResources.MOVEOUT, 1605);
							}
							else
							{
								isPaintItemInfo = false;
							}
							if (itemSplit != null)
							{
								left = new Command(mResources.SELECT, 1604);
							}
						}
					}
					else if (indexMenu == 1)
					{
						if (Char.getMyChar().arrItemBag[indexSelect] == null)
						{
							left = null;
							isPaintItemInfo = false;
						}
						else
						{
							left = new Command(mResources.SELECT, 11106);
						}
					}
				}
				catch (Exception)
				{
				}
			}
			else if (isPaintDichChuyen)
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						if (itemSplit != null && itemSplit.upgrade > 11)
						{
							left = new Command(mResources.SELECT, 11103);
						}
						else if (itemSplit != null)
						{
							left = cmdSplitMoveOut;
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, itemSplit);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
						}
					}
					else if (indexTitle == 2)
					{
						Item item30 = arrItemSplit[indexSelect];
						if (item30 != null)
						{
							if (GameCanvas.isTouchControlLargeScreen)
							{
								updateItemInfo(3, item30);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item30);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
						if (itemSplit != null && itemSplit.upgrade > 11)
						{
							left = new Command(mResources.SELECT, 1604);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] == null)
					{
						left = null;
						isPaintItemInfo = false;
					}
					else
					{
						left = new Command(mResources.SELECT, 1606);
					}
				}
			}
			else if (isPaintUpPearl)
			{
				if (indexMenu == 0)
				{
					int num3 = 0;
					for (int k = 0; k < arrItemUpPeal.Length; k++)
					{
						if (arrItemUpPeal[k] != null)
						{
							num3++;
							if (num3 >= 2)
							{
								break;
							}
						}
					}
					Item item31 = getItemFocus(11);
					if (item31 != null)
					{
						if (num3 >= 2)
						{
							left = new Command(mResources.SELECT, 11107);
						}
						else
						{
							left = new Command(mResources.MOVEOUT, 111071);
						}
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, item31);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11108);
						}
					}
					else
					{
						isPaintItemInfo = false;
						if (num3 >= 2)
						{
							left = new Command(mResources.BEGIN, 11062);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.SELECT, 11109);
					}
					else
					{
						isPaintItemInfo = false;
						left = null;
					}
				}
			}
			else if (isPaintLuyenThach)
			{
				if (indexMenu == 0)
				{
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					for (int l = 0; l < arrItemUpPeal.Length; l++)
					{
						Item item32 = arrItemUpPeal[l];
						if (item32 != null)
						{
							if (item32.template.id == 455)
							{
								num4++;
							}
							else if (item32.template.id == 456)
							{
								num5++;
							}
							else if (item32.template.type == 26)
							{
								num7 = item32.template.id;
								num6++;
							}
						}
						if (num4 >= 9 || num5 >= 9 || (num7 == 10 && num4 >= 3) || (num7 == 11 && num5 >= 3))
						{
							break;
						}
					}
					Item item33 = getItemFocus(43);
					if (item33 != null)
					{
						if (num4 == 9 || num5 == 9 || (num7 == 10 && num4 == 3 && num6 == 1) || (num7 == 11 && num5 == 3 && num6 == 1))
						{
							left = new Command(mResources.SELECT, 1601);
						}
						else
						{
							left = new Command(mResources.MOVEOUT, 111071);
						}
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(43, item33);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 1602);
						}
					}
					else
					{
						isPaintItemInfo = false;
						if (num4 >= 9 || num5 >= 9 || (num7 >= 10 && (num4 >= 3 || num5 >= 3)))
						{
							left = new Command(mResources.BEGIN, 1600);
						}
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.SELECT, 1603);
					}
					else
					{
						isPaintItemInfo = false;
						left = null;
					}
				}
			}
			else if (isPaintTrade)
			{
				if (indexMenu == 0)
				{
					if (indexTitle == 1)
					{
						Item item34 = arrItemTradeMe[indexSelect];
						if (item34 != null)
						{
							if (typeTrade == 0)
							{
								left = cmdTradeSelectInList;
							}
							else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
							{
								left = cmdTradeAccept;
							}
							if (GameCanvas.isTouchControlLargeScreen)
							{
								Item item35 = arrItemTradeMe[indexSelect];
								updateItemInfo(3, item35);
							}
							else
							{
								center = cmdTradeViewItemInfo;
							}
						}
						else
						{
							isPaintItemInfo = false;
							if (typeTrade == 0)
							{
								left = cmdTradeLock;
							}
							else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
							{
								left = cmdTradeAccept;
							}
						}
					}
					if (indexTitle == 2)
					{
						Item item36 = arrItemTradeOrder[indexSelect];
						if (item36 != null)
						{
							if (GameCanvas.isTouchControlLargeScreen)
							{
								Item item37 = arrItemTradeOrder[indexSelect];
								updateItemInfo(30, item37);
							}
							else
							{
								center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11110);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
					}
				}
				else if (indexMenu == 1 && typeTrade == 0)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = cmdTradeSelectInBag;
					}
					else
					{
						left = cmdTradeSendMoney;
					}
				}
			}
			else if (isPaintBox)
			{
				if (indexMenu == 0)
				{
					Item item38 = getItemFocus(4);
					if (item38 != null)
					{
						string gETOUT = mResources.GETOUT;
						if (!svTitle.Equals(string.Empty))
						{
							gETOUT = svAction;
						}
						left = new Command(gETOUT, 111101);
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(4, item38);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11111);
						}
					}
					else if (svTitle.Equals(string.Empty))
					{
						left = new Command(mResources.SORT, 11112);
					}
				}
				else if (indexMenu == 1)
				{
					if (Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.GETIN, 11113);
					}
					else
					{
						left = cmdBagSortItem;
					}
				}
			}
			else if (isPaintItemDell)
			{
				if (indexMenu == 0)
				{
					if (indexSelect >= 0 && indexSelect < cfgArrItemDell.Length && cfgArrItemDell[indexSelect] > 0)
					{
						left = new Command(mResources.DELETE, 1234568);
					}
					else
					{
						left = new Command(mResources.SORT, 1234578);
					}
				}
				else if (indexMenu == 1)
				{
					if (indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length && Char.getMyChar().arrItemBag[indexSelect] != null)
					{
						left = new Command(mResources.ADDNEW, 1234567);
					}
					else
					{
						left = cmdBagSortItem;
					}
				}
			}
			else if (isPaintLuyenNgoc)
			{
				setCMD_luyenngoc();
			}
			else if (isPaintKhamNgoc)
			{
				setCMD_khamngoc();
			}
			else if (isPaintGiaoDo)
			{
				setCMD_giaodo();
			}
			else if (isPaintGotNgoc || isPaintThaoNgoc)
			{
				setCMD_gotngoc();
			}
		}
		if (isPaintUI() && !isPaintItemDell && indexMenu == 1 && Char.getMyChar().arrItemBag[indexSelect] != null)
		{
			if (GameCanvas.isTouchControlLargeScreen)
			{
				updateItemInfo(3, Char.getMyChar().arrItemBag[indexSelect]);
			}
			else
			{
				center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11114);
			}
		}
	}

	public static void setPopupSize(int w, int h)
	{
		popupW = w;
		popupH = h;
		if (GameCanvas.isTouch && !isSmallUI() && !GameCanvas.isTouchControlSmallScreen && GameCanvas.currentScreen is GameScr)
		{
			if (popupW < FRAME_L_W) popupW = FRAME_L_W;
			if (popupH < FRAME_L_H) popupH = FRAME_L_H;
		}
		if (GameCanvas.w == 128 || GameCanvas.h <= 208)
		{
			popupW = 126;
			popupH = 160;
			popupX = gW2 - popupW / 2;
			popupY = gH2 - popupH / 2;
			if (popupY < -10)
			{
				popupY = -10;
			}
			if (GameCanvas.h > 208 && popupY < 0)
			{
				popupY = 0;
			}
			if (GameCanvas.h == 208 && popupY < 10)
			{
				popupY = 10;
			}
			return;
		}
		int visW = GameCanvas.getVisibleWidth();
		int visH = GameCanvas.getVisibleHeight();
		if (popupW > visW - 8)
		{
			popupW = visW - 8;
		}
		int cmdY = GameCanvas.getCmdBarY();
		int cmdH = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;

		// Bảng Size L có hộp tiêu đề paintTitle2 tách hẳn phía trên viền bảng 3px (boxH = 22 => popupY >= 32, boxY >= 7)
		bool isSizeLTitleAbove = isPaintPhucLoi || isPaintHoatDong || isDauGia || isPaintRanking
			|| isPaintAdminPanel || isPaintClanList || isPaintDameLog;

		// Nhóm 1 (+ Bảng Cài Đặt XL): Bảng không có nút trái/giữa hoặc hạ đáy ngang tâm dọc nút Đóng
		bool isBottomAtCmdCenter = isSizeLTitleAbove
			|| isPaintClan || isPaintTeam || isPaintAuto || isPaintOfflineAuto || isPaintOfflineAutoReport || isPaintRankedList || isPaintList;

		const int TITLE2_BOX_H = 22;
		int minSizeLPopupY = TITLE2_BOX_H + 10; // 32px => boxY = popupY - 22 - 3 >= 7px (tách rõ thanh EXP)

		int targetBottomY = isPaintAlert
			? (cmdY - 6)
			: (isBottomAtCmdCenter ? (cmdY + cmdH / 2) : (cmdY - 3));
		int topMinY = isPaintAlert ? 8 : (isSizeLTitleAbove ? minSizeLPopupY : 14);
		int maxPopupH = targetBottomY - topMinY;
		if (!isPaintAlert && maxPopupH < 200)
		{
			maxPopupH = System.Math.Max(175, targetBottomY - topMinY);
		}
		else if (isPaintAlert && maxPopupH < 95)
		{
			maxPopupH = System.Math.Max(95, visH - 12);
		}
		if (popupH > maxPopupH)
		{
			popupH = maxPopupH;
		}
		popupX = visW / 2 - popupW / 2;

		if (isPaintAlert)
		{
			// Nhóm 3 — Bảng thoại / đọc văn bản NPC: cân bằng giữa màn hình, không đè nút Đóng
			popupY = (visH - popupH) / 2;
			if (popupY > cmdY - popupH - 6)
			{
				popupY = cmdY - popupH - 6;
			}
			if (popupY < 8)
			{
				popupY = 8;
			}
		}
		else if (isBottomAtCmdCenter)
		{
			// Nhóm 1 (+ Cài Đặt XL) — Hạ đáy bảng ngang tâm dọc nút Đóng (tách thanh EXP & X6 Tab1)
			popupY = (cmdY + cmdH / 2) - popupH;
			if (popupY < topMinY)
			{
				popupY = topMinY;
			}
		}
		else
		{
			// Nhóm 2 — Bảng có nút chức năng phía dưới: đáy bảng ngang mép trên nút Đóng / Sắp xếp
			popupY = cmdY - 3 - popupH;
			if (popupY < topMinY)
			{
				popupY = topMinY;
			}
		}
	}

	public void paintSkillInfo(mGraphics g, Skill skill)
	{
		if (Char.getMyChar().clevel >= skill.level)
		{
			mFont.tahoma_7_white.drawString(g, mResources.LEVELNEED + " " + skill.level, xstart + 5, yPaint += 12, 0);
		}
		else
		{
			mFont.tahoma_7_red.drawString(g, mResources.LEVELNEED + " " + skill.level, xstart + 5, yPaint += 12, 0);
		}
		if (skill.template.type != 0)
		{
			indexRowMax += 4;
			mFont.tahoma_7_white.drawString(g, mResources.MAX_FIGHT + ": " + skill.maxFight, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.MANA_USE + ": " + skill.manaUse, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.RANGE_ATTACK + ": " + skill.dx, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.TIME_LOOP + ": " + skill.strTimeReplay() + " " + mResources.SECOND, xstart + 5, yPaint += 12, 0);
		}
		indexRowMax++;
	}

	public void paintSkillOption(mGraphics g, Skill skill)
	{
		SkillOption[] options = skill.options;
		foreach (SkillOption skillOption in options)
		{
			if (mFont.tahoma_7_white.getWidth(skillOption.getOptionString()) > 145)
			{
				MyVector myVector = mFont.tahoma_7_white.splitFontVector(skillOption.getOptionString(), 145);
				for (int j = 0; j < myVector.size(); j++)
				{
					mFont.tahoma_7_white.drawString(g, myVector.elementAt(j).ToString(), xstart + 5, yPaint += 12, 0);
					indexRowMax++;
				}
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, skillOption.getOptionString(), xstart + 5, yPaint += 12, 0);
				indexRowMax++;
			}
		}
	}

	public void paintKyNang(mGraphics g)
	{
		if (indexMenu != 1)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		int halfW = popupW / 2;
		// === BÊN TRÁI: Kỹ năng ===
		mFont.tahoma_7b_white.drawString(g, mResources.SKILL_POINT, popupX + 10, popupY + 30, 0);
		mFont.tahoma_7b_white.drawString(g, string.Empty + Char.getMyChar().sPoint, popupX + halfW - 10, popupY + 30, mFont.RIGHT);
		Paint.PaintObsidianSubBox(g, popupX + 5, popupY + 44, halfW - 10, indexSize + 2, 5);
		Paint.PaintObsidianSubBox(g, popupX + 5, popupY + 49 + indexSize, halfW - 10, popupH - 65 - indexSize, 6);
		int num = Char.getMyChar().nClass.skillTemplates.Length;
		xstart = popupX + 6;
		ystart = popupY + 45;
		scrMain.setStyle(num, indexSize + 2, xstart, ystart, halfW - 12, indexSize, false, 1);
		scrMain.setClip(g);
		for (int i = 0; i < num; i++)
		{
			int skCellX = xstart + i * (indexSize + 2);
			bool skFocus = (indexTitle == 1 && i == indexSelect);
			Paint.PaintObsidianSlot(g, skCellX + 1, ystart + 1, indexSize - 2, indexSize - 2, skFocus, false, 4);
			SmallImage.drawSmallImage(g, Char.getMyChar().nClass.skillTemplates[i].iconId, skCellX + indexSize / 2, ystart + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (skFocus)
			{
				Paint.PaintObsidianSlotFocus(g, skCellX + 1, ystart + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		xstart += 8;
		ystart += 6;
		// === BÊN PHẢI: Tiềm năng ===
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		resetTranslate(g);
		int rightX = popupX + halfW;
		int rightW = popupW - halfW;
		mFont.tahoma_7b_white.drawString(g, mResources.POTENTIAL_POINT, rightX + 10, popupY + 30, 0);
		mFont.tahoma_7b_white.drawString(g, string.Empty + Char.getMyChar().pPoint, rightX + rightW - 10, popupY + 30, mFont.RIGHT);
		int rowH = (popupH - 80) / 5;
		int rowY = popupY + 46;
		for (int i = 0; i < Char.getMyChar().potential.Length; i++)
		{
			int potBoxY = rowY + i * (rowH + 4);
			bool potFocus = (indexTiemNang > 0 && indexTiemNang - 1 == i);
			Paint.PaintObsidianSubBox(g, rightX + 5, potBoxY, rightW - 10, rowH, 6, potFocus);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, string.Empty + Char.getMyChar().potential[i], rightX + rightW - 11, potBoxY, rowH, mFont.RIGHT);
			mFont.tahoma_7b_white.drawStringVCenter(g, mResources.NAMEPOTENTIAL[i], rightX + 11, potBoxY, rowH, mFont.LEFT);
		}
		if (indexTiemNang > 0)
		{
			switch (Char.getMyChar().nClass.classId)
			{
			case 0:
				mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL1[0], rightX + 10, rowY + (rowH - 10) / 2 + 4 * (rowH + 4), 0);
				break;
			case 1:
			case 3:
			case 5:
				mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL2[indexTiemNang - 1], rightX + 10, rowY + (rowH - 10) / 2 + 4 * (rowH + 4), 0);
				break;
			case 2:
			case 4:
			case 6:
				mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL3[indexTiemNang - 1], rightX + 10, rowY + (rowH - 10) / 2 + 4 * (rowH + 4), 0);
				break;
			}
		}
		// === CHI TIẾT KỸ NĂNG (bên trái, tiếp tục) ===
		if (indexTitle != 1 || indexSelect < 0)
		{
			return;
		}
		resetTranslate(g);
		SkillTemplate skillTemplate = Char.getMyChar().nClass.skillTemplates[indexSelect];
		indexRowMax = 4 + skillTemplate.description.Length;
		Skill skill = Char.getMyChar().getSkill(skillTemplate);
		int num2 = popupX;
		int num3 = ystart + indexSize + 2;
		int w = halfW - 6;
		int h = popupH - 70 - indexSize;
		scrInfo.setClip(g, num2, num3, w, h);
		yPaint = ystart + 18;
		if (skill == null)
		{
			skill = ((skillTemplate.skills.Length <= 1) ? skillTemplate.skills[0] : skillTemplate.skills[1]);
			mFont.tahoma_7b_red.drawString(g, skillTemplate.name, xstart + 5, yPaint += 12, 0);
			for (int j = 0; j < skillTemplate.description.Length; j++)
			{
				mFont.tahoma_7_white.drawString(g, skillTemplate.description[j], xstart + 5, yPaint += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.SKILLTYPE[skillTemplate.type], xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.LEVELMAX + ": " + skillTemplate.maxPoint, xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.LEVELNEXT, skill.point + string.Empty), xstart + 5, yPaint += 12, 0);
			paintSkillInfo(g, skill);
			paintSkillOption(g, skill);
		}
		else
		{
			mFont.tahoma_7b_white.drawString(g, skillTemplate.name, xstart + 5, yPaint += 12, 0);
			for (int k = 0; k < skillTemplate.description.Length; k++)
			{
				mFont.tahoma_7_white.drawString(g, skillTemplate.description[k], xstart + 5, yPaint += 12, 0);
			}
			mFont.tahoma_7_white.drawString(g, mResources.SKILLTYPE[skillTemplate.type], xstart + 5, yPaint += 12, 0);
			mFont.tahoma_7_white.drawString(g, mResources.LEVELMAX + ": " + skillTemplate.maxPoint, xstart + 5, yPaint += 12, 0);
			if (skill.point == skillTemplate.maxPoint)
			{
				mFont.tahoma_7_blue.drawString(g, mResources.LEVELEDMAX, xstart + 5, yPaint += 12, 0);
				paintSkillInfo(g, skill);
				paintSkillOption(g, skill);
			}
			else
			{
				mFont.tahoma_7_blue.drawString(g, mResources.replace(mResources.LEVELNOW, skill.point + string.Empty), xstart + 5, yPaint += 12, 0);
				paintSkillInfo(g, skill);
				paintSkillOption(g, skill);
				int num4 = 0;
				for (num4 = 0; num4 < skillTemplate.skills.Length; num4++)
				{
					if (skillTemplate.skills[num4].Equals(skill))
					{
						num4++;
						break;
					}
				}
				mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.LEVELNEXT, string.Empty + skillTemplate.skills[num4].point), xstart + 5, yPaint += 12, 0);
				paintSkillInfo(g, skillTemplate.skills[num4]);
				indexRowMax++;
				paintSkillOption(g, skillTemplate.skills[num4]);
			}
		}
		scrInfo.setStyle(indexRowMax, 12, num2, num3, w, h, true, 1);
		if (indexRow >= 0)
		{
			SmallImage.drawSmallImage(g, 942, xstart + 2, ystart + 32 + indexRow * 12, 0, StaticObj.TOP_RIGHT);
		}
	}

	public void paintHanhTrang(mGraphics g)
	{
		if (indexMenu == 0)
		{
			paintBag(g, mResources.MENUME);
		}
	}

	public void paintBag(mGraphics g, string[] titles)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, true);
			paintBagItem(g, Char.getMyChar().arrItemBag);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public static string FormatSlotQuantity(int qty)
	{
		if (qty >= 1000000)
		{
			int m = qty / 1000000;
			int d = (qty % 1000000) / 100000;
			return (d > 0) ? (m + "." + d + "M") : (m + "M");
		}
		if (qty >= 100000)
		{
			return (qty / 1000) + "K";
		}
		return string.Empty + qty;
	}

	private void paintBagItem(mGraphics g, Item[] items)
	{
		rows = (items != null && columns > 0) ? ((items.Length + columns - 1) / columns) : 0; // GKK-PATCH
		int num = 5;
		scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, num * indexSize, true, 6);
		scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < columns; j++)
			{
				Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
			}
		}
		foreach (Item item in items)
		{
			if (item != null)
			{
				int num2 = item.indexUI / columns;
				int num3 = item.indexUI - num2 * columns;
				int sx = xstart + num3 * indexSize;
				int sy = ystart + num2 * indexSize;
				if (!item.isLock)
				{
					Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
				}
				paintItem(g, item, sx, sy, 0, 1);
				Paint.PaintObsidianSlotBorder(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !item.isLock, 4);
				if (item.isLock)
				{
					Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
				}
				string bagBadge = (item.template != null && item.template.id == 1460)
					? PhucLoi.ResolveItemSlotBadge(item)
					: ((item.quantity > 1) ? FormatSlotQuantity(item.quantity) : string.Empty);
				if (!string.IsNullOrEmpty(bagBadge))
				{
					mFont.number_yellow.drawString(g, bagBadge, sx + indexSize - 1, sy + indexSize - mFont.number_yellow.getHeight(), 1);
				}
			}
		}
		if (indexTitle > 0 && indexSelect >= 0)
		{
			int num4 = indexSelect / columns;
			int num5 = indexSelect - num4 * columns;
			Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
		}
	}

	private void paintBagItem2(mGraphics g, short[] items)
    {
        rows = items.Length / columns;
        int num = 5;
        scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, num * indexSize, true, 6);
        scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
            }
        }
        for (int i = 0; i < items.Length; i++)
        {
            short id = items[i];
            if (id > 0)
            {
                int num2 = i / columns;
                int num3 = i - num2 * columns;
                ItemTemplate var7 = ItemTemplates.get(id);
                if (var7 != null)
                {
                    SmallImage.drawSmallImage(g, var7.iconID, xstart + num3 * indexSize + indexSize / 2, ystart + num2 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
        }
        if (indexTitle > 0 && indexSelect >= 0)
        {
            int num4 = indexSelect / columns;
            int num5 = indexSelect - num4 * columns;
            Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
        }
    }


	private void paintSelectHighlight(int x, int y, mGraphics g)
	{
		g.drawImage(imgSelect, x - 5, y - 5, 0);
	}

	public void paintUpgradeEffect(int x, int y, int upgrade, mGraphics g)
	{
		int num = indexSize - 2;
		int num2 = 0;
		int num3 = ((upgrade >= 4) ? ((upgrade < 8) ? 1 : ((upgrade < 12) ? 2 : ((upgrade > 14) ? 4 : 3))) : 0);
		for (int i = num2; i < size.Length; i++)
		{
			int num4 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - i * 4);
			int num5 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - i * 4);
			g.setColor(colorBorder[num3][i]);
			g.fillRect(num4 - size[i] / 2, num5 - size[i] / 2, size[i], size[i]);
		}
		if (upgrade == 4 || upgrade == 8)
		{
			for (int j = num2; j < size.Length; j++)
			{
				int num6 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num * 2 - j * 4);
				int num7 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num * 2 - j * 4);
				g.setColor(colorBorder[num3 - 1][j]);
				g.fillRect(num6 - size[j] / 2, num7 - size[j] / 2, size[j], size[j]);
			}
		}
		if (upgrade != 1 && upgrade != 4 && upgrade != 8)
		{
			for (int k = num2; k < size.Length; k++)
			{
				int num8 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num * 2 - k * 4);
				int num9 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num * 2 - k * 4);
				g.setColor(colorBorder[num3][k]);
				g.fillRect(num8 - size[k] / 2, num9 - size[k] / 2, size[k], size[k]);
			}
		}
		if (upgrade != 1 && upgrade != 4 && upgrade != 8 && upgrade != 12 && upgrade != 2 && upgrade != 5 && upgrade != 9)
		{
			for (int l = num2; l < size.Length; l++)
			{
				int num10 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num - l * 4);
				int num11 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num - l * 4);
				g.setColor(colorBorder[num3][l]);
				g.fillRect(num10 - size[l] / 2, num11 - size[l] / 2, size[l], size[l]);
			}
		}
		if (upgrade != 1 && upgrade != 4 && upgrade != 8 && upgrade != 12 && upgrade != 2 && upgrade != 5 && upgrade != 9 && upgrade != 13 && upgrade != 3 && upgrade != 6 && upgrade != 10 && upgrade != 15)
		{
			for (int m = num2; m < size.Length; m++)
			{
				int num12 = x - num / 2 + upgradeEffectX(GameCanvas.gameTick - num * 3 - m * 4);
				int num13 = y - num / 2 + upgradeEffectY(GameCanvas.gameTick - num * 3 - m * 4);
				g.setColor(colorBorder[num3][m]);
				g.fillRect(num12 - size[m] / 2, num13 - size[m] / 2, size[m], size[m]);
			}
		}
	}

	private int upgradeEffectY(int tick)
	{
		int num = indexSize - 2;
		int num2 = normalizeUpgradeEffectTick(tick, 4 * num);
		if (0 <= num2 && num2 < num)
		{
			return 0;
		}
		if (num <= num2 && num2 < num * 2)
		{
			return num2 % num;
		}
		if (num * 2 <= num2 && num2 < num * 3)
		{
			return num;
		}
		return num - num2 % num;
	}

	private int normalizeUpgradeEffectTick(int tick, int period)
	{
		int num = tick % period;
		if (num < 0)
		{
			num += period;
		}
		return num;
	}

	private void paintItemFrame_shopOnline(mGraphics g, string titles, bool paintMoney)
	{
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (paintMoney)
		{
			mFont.tahoma_7_white.drawString(g, mResources.XU + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + 6, popupY + popupH - 16, 0);
			mFont.tahoma_7_white.drawString(g, mResources.YEN + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW - 6, popupY + popupH - 16, 1);
			if (isPaintTrade)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECTTRADE, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else if (isPaintUpPearl)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECTPEARL, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else if (isPaintSplit)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECT_ITEM, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.LUONG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().luong), popupX + popupW / 2, popupY + popupH - 16, 2);
			}
		}
		paintTitle(g, titles, titles.Length > 1);
		xstart = popupX + 5;
		ystart = popupY + 33;
		int num = 5;
		Paint.PaintObsidianSubBox(g, xstart - 2, ystart - 2, columns * indexSize + 4, num * indexSize + 4, 6);
	}

	public void paintShopOnline(mGraphics g, Item[] items)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame_shopOnline(g, Name_store, true);
			if (items == null)
			{
				GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
				mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
				return;
			}
			if (items.Length <= 30)
			{
				rows = 5;
			}
			else if (items.Length % columns == 0)
			{
				rows = items.Length / columns;
			}
			else
			{
				rows = items.Length / columns + 1;
			}
			scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, 5 * indexSize, true, 6);
			scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			foreach (Item item in items)
			{
				if (item != null)
				{
					int num = item.indexUI / columns;
					int num2 = item.indexUI - num * columns;
					int sx = xstart + num2 * indexSize;
					int sy = ystart + num * indexSize;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, sx + indexSize / 2, sy + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
				}
			}
			if (indexTitle > 0 && indexSelect >= 0)
			{
				int num3 = indexSelect / columns;
				int num4 = indexSelect - num3 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
		}
	}

	private int upgradeEffectX(int tick)
	{
		int num = indexSize - 2;
		int num2 = normalizeUpgradeEffectTick(tick, 4 * num);
		if (0 <= num2 && num2 < num)
		{
			return num2 % num;
		}
		if (num <= num2 && num2 < num * 2)
		{
			return num;
		}
		if (num * 2 <= num2 && num2 < num * 3)
		{
			return num - num2 % num;
		}
		return 0;
	}

	public void paintItemList(mGraphics g, string[] titles, Item[] items)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, true);
			if (items == null)
			{
				GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
				mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
				return;
			}
			if (items.Length <= 30)
			{
				rows = 5;
			}
			else if (items.Length % columns == 0)
			{
				rows = items.Length / columns;
			}
			else
			{
				rows = items.Length / columns + 1;
			}
			int num = 5;
			scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, num * indexSize, true, 6);
			scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			foreach (Item item in items)
			{
				if (item != null)
				{
					int num2 = item.indexUI / columns;
					int num3 = item.indexUI - num2 * columns;
					int sx = xstart + num3 * indexSize;
					int sy = ystart + num2 * indexSize;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					if (GameCanvas.gameTick % 6 == 0)
					{
						item.indexFrame = (item.indexFrame + 1) % 3;
					}
					if (item.isNewitem())
					{
						g.drawImage(GameCanvas.backitem, sx + indexSize / 2, sy + indexSize / 2, 3);
					}
					SmallImage.drawSmallImageNew(g, item.template.iconID, sx + indexSize / 2, sy + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
				}
			}
			if (indexTitle > 0 && indexSelect >= 0)
			{
				int num4 = indexSelect / columns;
				int num5 = indexSelect - num4 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
		}
	}

	private void paintItemFrame(mGraphics g, string[] titles, bool paintMoney)
	{
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (paintMoney && !isPaintItemDell)
		{
			mFont.tahoma_7_white.drawString(g, mResources.XU + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + 6, popupY + popupH - 16, 0);
			mFont.tahoma_7_white.drawString(g, mResources.YEN + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW - 6, popupY + popupH - 16, 1);
			if (isPaintTrade)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECTTRADE, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else if (isPaintUpPearl)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECTPEARL, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else if (isPaintSplit)
			{
				if (GameCanvas.gameTick % 10 > 4)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.SELECT_ITEM, popupX + popupW / 2, popupY + popupH - 14, 2);
				}
			}
			else
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.LUONG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().luong), popupX + popupW / 2, popupY + popupH - 16, 2);
			}
		}
		paintTitle(g, titles[indexMenu], titles.Length > 1);
		xstart = ((isPaintZone || isPaintItemDell) ? (popupX + (popupW - columns * indexSize) / 2) : (popupX + 5));
		ystart = popupY + 33;
		if (!isPaintZone)
		{
			int num = 5;
			Paint.PaintObsidianSubBox(g, xstart - 2, ystart - 2, columns * indexSize + 4, num * indexSize + 4, 6);
		}
	}

	public void paintBox(mGraphics g, string[] titles)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, false);
			if (Char.getMyChar().arrItemBox == null)
			{
				GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
				mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
			}
			else
			{
				string gkkBoxTitle = (svTitle != null && svTitle.Length > 0) ? svTitle : ((titles != null && titles.Length > 0 && titles[0] != null) ? titles[0] : string.Empty);
				bool isKhaiPhongBox = gkkBoxTitle.IndexOf("Khai Phong") >= 0;
				bool isVipUpgradeBox = gkkBoxTitle.IndexOf("Nâng cấp") >= 0;
				bool isEventShopBox = gkkBoxTitle.IndexOf("Shop Sự Kiện") >= 0;
				bool isTestShelfBox = gkkBoxTitle.IndexOf("TEST") >= 0 || gkkBoxTitle.IndexOf("Kệ ") >= 0;
				bool isCoinShopBox = !isKhaiPhongBox && !isVipUpgradeBox && !isEventShopBox && !isTestShelfBox && (gkkBoxTitle.IndexOf("Shop") >= 0 || gkkBoxTitle.IndexOf("Coin") >= 0 || gkkBoxTitle.IndexOf("VIP") >= 0 || gkkBoxTitle.IndexOf("Cửa hàng") >= 0);
				if (isKhaiPhongBox)
				{
					mFont.tahoma_7_yellow.drawString(g, "Khai Phong Phù hiện có: " + NinjaUtil.numberToString(string.Empty + virtualBoxBalance), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isVipUpgradeBox)
				{
					mFont.tahoma_7_yellow.drawString(g, "Xu hiện có: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xu), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isCoinShopBox)
				{
					string dualFooter = "Coin: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coin)
						+ " | CoinGKK: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().coinGKK);
					mFont.tahoma_7_yellow.drawString(g, dualFooter, popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isEventShopBox)
				{
					mFont.tahoma_7_white.drawString(g, "Điểm SK hiện có: " + NinjaUtil.numberToString(string.Empty + virtualBoxBalance), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else if (isTestShelfBox)
				{
					mFont.tahoma_7_white.drawString(g, "Yên hiện có: " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().yen), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, mResources.XUINBAG + ": " + NinjaUtil.numberToString(string.Empty + Char.getMyChar().xuInBox), popupX + popupW / 2, popupY + popupH - 18, 2);
				}
				paintBagItem(g, Char.getMyChar().arrItemBox);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintItemDell(mGraphics g, string[] titles)
    {
        try
        {
            resetTranslate(g);
            paintItemFrame(g, titles, false);
            paintBagItem2(g, cfgArrItemDell);
        }
        catch (Exception ex)
        {
            Out.println(ex.Message + ex.StackTrace);
        }
    }

	public void paintUpgrade(mGraphics g, string[] titles)
	{
		try
		{
			rows = 3;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 45;
			int num2 = popupX + 100;
			int num3 = ystart - indexSize - 3;
			Paint.PaintObsidianSlot(g, num, num3, indexSize, indexSize, false, itemUpGrade != null && !itemUpGrade.isLock, 4);
			if (itemUpGrade != null)
			{
				paintItem(g, itemUpGrade, num, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num3, indexSize, indexSize, !itemUpGrade.isLock, 4);
				if (itemUpGrade.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + itemUpGrade.upgrade + ")", num - 5, num3 + indexSize / 2 - 5, mFont.RIGHT);
			}
			SmallImage.drawSmallImage(g, 942, num + 43, ystart - 15, 0, StaticObj.VCENTER_HCENTER);
			Paint.PaintObsidianSlot(g, num2, num3, indexSize, indexSize, false, itemUpGrade != null && !itemUpGrade.isUpMax() && !itemUpGrade.isLock, 4);
			if (itemUpGrade != null && !itemUpGrade.isUpMax())
			{
				paintItem(g, itemUpGrade, num2, num3, 1, 1);
				Paint.PaintObsidianSlotBorder(g, num2, num3, indexSize, indexSize, !itemUpGrade.isLock, 4);
				if (itemUpGrade.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num2, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + (itemUpGrade.upgrade + 1) + ")", num2 + indexSize + 10, num3 + indexSize / 2 - 5, mFont.LEFT);
			}
			if (indexTitle == 1)
			{
				if (indexSelect == 0)
				{
					Paint.PaintObsidianSlotFocus(g, num, num3, indexSize, indexSize, 4);
				}
				if (indexSelect == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num2, num3, indexSize, indexSize, 4);
				}
			}
			if (itemUpGrade != null)
			{
				if (itemUpGrade.isUpMax())
				{
					if (!GameCanvas.isTouchControlLargeScreen)
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.HELPUPGRADE[3], popupX + popupW / 2, ystart + rows * indexSize + 5, mFont.CENTER);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.HELPUPGRADE[3], popupX + 7, ystart + rows * indexSize + 5, mFont.LEFT);
					}
				}
				else
				{
					int num4 = 0;
					for (int i = 0; i < arrItemUpGrade.Length; i++)
					{
						if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 26)
						{
							num4 += crystals[arrItemUpGrade[i].template.id];
						}
					}
					int num5 = 0;
					int num6 = 0;
					if (itemUpGrade.isTypeClothe())
					{
						num5 = num4 * 100 / upClothe[itemUpGrade.upgrade];
						if (num5 > maxPercents[itemUpGrade.upgrade])
						{
							num5 = maxPercents[itemUpGrade.upgrade];
						}
						if (isPaintUpGradeGold)
						{
							num5 = (int)((double)num5 * 1.5);
							num6 = goldUps[itemUpGrade.upgrade];
						}

							if (coinUpClothes[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpClothes[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpClothes[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							if (num6 > Char.getMyChar().luong)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num5 + "%", xstart, ystart + rows * indexSize + 29, mFont.LEFT);
					}
					else if (itemUpGrade.isTypeAdorn())
					{
						num5 = num4 * 100 / upAdorn[itemUpGrade.upgrade];
						if (num5 > maxPercents[itemUpGrade.upgrade])
						{
							num5 = maxPercents[itemUpGrade.upgrade];
						}
						if (isPaintUpGradeGold)
						{
							num5 = (int)((double)num5 * 1.5);
							num6 = goldUps[itemUpGrade.upgrade];
						}
							if (coinUpAdorns[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpAdorns[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpAdorns[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							if (num6 > Char.getMyChar().luong)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num5 + "%", xstart, ystart + rows * indexSize + 29, mFont.LEFT);
						
					}
					else if (itemUpGrade.isTypeWeapon())
					{
						num5 = num4 * 100 / upWeapon[itemUpGrade.upgrade];
						if (num5 > maxPercents[itemUpGrade.upgrade])
						{
							num5 = maxPercents[itemUpGrade.upgrade];
						}
						if (isPaintUpGradeGold)
						{
							num5 = (int)((double)num5 * 1.5);
							num6 = goldUps[itemUpGrade.upgrade];
						}
							if (coinUpWeapons[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpWeapons[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpWeapons[itemUpGrade.upgrade])), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
							}
							if (num6 > Char.getMyChar().luong)
							{
								mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLDNEED, num6 + string.Empty), xstart, ystart + rows * indexSize + 17, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num5 + "%", xstart, ystart + rows * indexSize + 29, mFont.LEFT);
					}
				}
				AutoUpgrade.PaintStatus(g, xstart, ystart + rows * indexSize + 41);
			}
			else
			{
				for (int j = 0; j < 3; j++)
				{
					mFont.tahoma_7_white.drawString(g, mResources.HELPUPGRADE[j], xstart, ystart + rows * indexSize + 5 + j * 12, mFont.LEFT);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int k = 0; k < rows; k++)
			{
				for (int l = 0; l < columns; l++)
				{
					Paint.PaintObsidianSlot(g, xstart + l * indexSize + 1, ystart + k * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int m = 0; m < arrItemUpGrade.Length; m++)
			{
				Item item = arrItemUpGrade[m];
				if (item != null)
				{
					int num9 = m / columns;
					int num10 = m - num9 * columns;
					int sx = xstart + num10 * indexSize;
					int sy = ystart + num9 * indexSize;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, sx + indexSize / 2, sy + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
				}
			}
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num7 = indexSelect / columns;
				int num8 = indexSelect - num7 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num8 * indexSize + 1, ystart + num7 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (effUpok == null)
			{
				return;
			}
			SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, num + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx + 1, num3 + indexSize / 2 + 9 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (GameCanvas.gameTick % 2 == 0)
			{
				indexEff++;
				if (indexEff >= effUpok.arrEfInfo.Length)
				{
					indexEff = 0;
					effUpok = null;
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintItem(mGraphics g, Item item, int x, int y)
	{
		paintItem(g, item, x, y, 0, 0);
	}

	public void paintItemInSlot(mGraphics g, Item item, int x, int y)
	{
		paintItem(g, item, x, y, 0, 0);
	}

	public void paintStands(mGraphics g, string[] titles)
	{
		try
		{
			rows = 5;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintItemFrame(g, titles, false);
			Paint.PaintObsidianSubBox(g, popupX + 3, popupY + 32, 168, 140, 6);
			int num = popupX + 74;
			int num2 = popupY + 40 + indexSize;
			mFont.tahoma_7_white.drawString(g, mResources.ITEM_SELL, num + indexSize / 2, num2 - indexSize / 2 - 4, mFont.CENTER);
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, indexTitle == 1, itemSell != null && !itemSell.isLock, 4);
			if (itemSell != null)
			{
				paintItem(g, itemSell, num, num2, 0, 1);
				if (indexTitle == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSell.isLock, 4);
				}
				if (itemSell.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
				string sellBadge = (itemSell.template != null && itemSell.template.id == 1460)
					? PhucLoi.ResolveItemSlotBadge(itemSell)
					: ((itemSell.quantity > 1) ? (string.Empty + itemSell.quantity) : string.Empty);
				if (!string.IsNullOrEmpty(sellBadge))
				{
					mFont.number_yellow.drawString(g, sellBadge, num + indexSize, num2 + indexSize / 2 + 6, 1);
				}
			}
			mFont.tahoma_7_white.drawString(g, mResources.MONEY_SELL, num + indexSize / 2, num2 + 3 * indexSize / 2 + 2, mFont.CENTER);
			if (Char.getMyChar().xu < 5000)
			{
				mFont.tahoma_7_red.drawString(g, mResources.SALENEED, num + indexSize / 2, popupY + popupH - 25, mFont.CENTER);
				mFont.tahoma_7_red.drawString(g, mResources.SALETAX, num + indexSize / 2, popupY + popupH - 13, mFont.CENTER);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.SALENEED, num + indexSize / 2, popupY + popupH - 25, mFont.CENTER);
				mFont.tahoma_7_white.drawString(g, mResources.SALETAX, num + indexSize / 2, popupY + popupH - 13, mFont.CENTER);
			}
			tfText.x = popupX + 40;
			tfText.y = popupY + 130;
			tfText.paint(g);
		}
		catch (Exception)
		{
		}
	}

	public void paintConvert(mGraphics g, string[] titles)
	{
		try
		{
			rows = 3;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 45;
			int num2 = popupX + 100;
			int num3 = ystart - indexSize - 3;
			Paint.PaintObsidianSlot(g, num, num3, indexSize, indexSize, false, arrItemConvert[0] != null && !arrItemConvert[0].isLock, 4);
			if (arrItemConvert[0] != null)
			{
				paintItem(g, arrItemConvert[0], num, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num3, indexSize, indexSize, !arrItemConvert[0].isLock, 4);
				if (arrItemConvert[0].isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + arrItemConvert[0].upgrade + ")", num - 5, num3 + indexSize / 2 - 5, mFont.RIGHT);
			}
			SmallImage.drawSmallImage(g, 942, num + 43, ystart - 15, 0, StaticObj.VCENTER_HCENTER);
			Paint.PaintObsidianSlot(g, num2, num3, indexSize, indexSize, false, arrItemConvert[1] != null && !arrItemConvert[1].isLock, 4);
			if (arrItemConvert[1] != null)
			{
				Item item = arrItemConvert[1].clone();
				if (arrItemConvert[0] != null && arrItemConvert[0].template.type == item.template.type && arrItemConvert[1].template.level >= arrItemConvert[0].template.level)
				{
					item.upgrade = arrItemConvert[0].upgrade;
				}
				paintItem(g, item, num2, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num2, num3, indexSize, indexSize, !item.isLock, 4);
				if (item.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num2, num3);
				}
				mFont.tahoma_7_yellow.drawString(g, "(+" + item.upgrade + ")", num2 + indexSize + 10, num3 + indexSize / 2 - 5, mFont.LEFT);
			}
			if (indexTitle == 1)
			{
				if (indexSelect == 0)
				{
					Paint.PaintObsidianSlotFocus(g, num, num3, indexSize, indexSize, 4);
				}
				if (indexSelect == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num2, num3, indexSize, indexSize, 4);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			Item item2 = arrItemConvert[2];
			if (item2 != null)
			{
				int num4 = 0 / columns;
				int num5 = -(num4 * columns);
				if (!item2.isLock)
				{
					Paint.PaintObsidianSlot(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
				}
				SmallImage.drawSmallImage(g, item2.template.iconID, xstart + num5 * indexSize + indexSize / 2, ystart + num4 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (item2.isLock)
				{
					Paint.PaintObsidianLockBadge(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1);
				}
			}
			mFont.tahoma_7_white.drawString(g, "- " + mResources.UPGRADE_CONDITION[0], xstart, ystart + rows * indexSize + 10, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, "- " + mResources.UPGRADE_CONDITION[1], xstart, ystart + rows * indexSize + 22, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, "- " + mResources.UPGRADE_CONDITION[2], xstart, ystart + rows * indexSize + 34, mFont.LEFT);
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num6 = indexSelect / columns;
				int num7 = indexSelect - num6 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num7 * indexSize + 1, ystart + num6 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
			Out.println("loi paintCOnvert");
		}
	}

	public void paintItem(mGraphics g, Item item, int x, int y, int dUpgrade, int dR)
	{
		if (!item.isTypeMounts())
		{
			int num = item.upgrade + dUpgrade;
			if (num > 0)
			{
				paintItemBackground(g, item, x, y, dR);
				if (num >= 4)
				{
					int inSz = System.Math.Max(2, indexSize - 2 - 2 * dR);
					g.fillRoundRectAlpha(x + 1 + dR, y + 1 + dR, inSz, inSz, 6, color[(num <= 16) ? num : 16], 0.24f);
				}
				if (num >= 1)
				{
					paintUpgradeEffect(x + indexSize / 2, y + indexSize / 2, num, g);
				}
			}
			else
			{
				paintItemBackground(g, item, x, y, dR);
			}
		}
		if (item.isTypeMounts())
		{
			paintItemBackground(g, item, x, y, dR);
		}
		if (GameCanvas.gameTick % 6 == 0)
		{
			item.indexFrame = (item.indexFrame + 1) % 3;
		}
		if (item.isNewitem())
		{
			g.drawImage(GameCanvas.backitem, x + indexSize / 2, y + indexSize / 2, 3);
		}
		SmallImage.drawSmallImageNew(g, item.template.iconID, x + indexSize / 2, y + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
	}

	private void paintItemBackground(mGraphics g, Item item, int x, int y, int dR)
	{
		int inSz = System.Math.Max(2, indexSize - 2 - 2 * dR);
		bool unlocked = !item.isLock;
		int bg = unlocked ? Paint.OBSIDIAN_SLOT_UNLOCK : Paint.OBSIDIAN_SLOT_BG;
		g.fillRoundRectAlpha(x + 1 + dR, y + 1 + dR, inSz, inSz, 6, bg, 0.96f);
		Paint.PaintObsidianSlotPattern(g, x + 1 + dR, y + 1 + dR, inSz, inSz, unlocked);
	}

	public void paintSplit(mGraphics g, string[] titles)
	{
		try
		{
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 74;
			int num2 = ystart - indexSize - 3;
			rows = 4;
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, false, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num2, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSplit.isLock, 4);
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * columns + 2, indexSize * rows + 2, 6);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int k = 0; k < arrItemSplit.Length; k++)
			{
				Item item = arrItemSplit[k];
				if (item != null)
				{
					int num3 = k / columns;
					int num4 = k - num3 * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num4 * indexSize + indexSize / 2, ystart + num3 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1);
					}
				}
			}
			if (indexTitle == 1)
			{
				Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
			}
			else if (indexTitle == 2 && indexSelect >= 0)
			{
				int num5 = indexSelect / columns;
				int num6 = indexSelect - num5 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (effUpok != null)
			{
				SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, num + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx, num2 + indexSize / 2 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (GameCanvas.gameTick % 2 == 0)
				{
					indexEff++;
					if (indexEff >= effUpok.arrEfInfo.Length)
					{
						indexEff = 0;
						effUpok = null;
					}
				}
			}
			if (!isPaintTinhluyen || itemSplit == null)
			{
				return;
			}
			ItemOption itemOption = null;
			for (int l = 0; l < itemSplit.options.size(); l++)
			{
				itemOption = (ItemOption)itemSplit.options.elementAt(l);
				if (itemOption.optionTemplate.id == 85)
				{
					break;
				}
				itemOption = null;
			}
			if (itemOption != null)
			{
				int[] array = new int[9] { 60, 45, 34, 26, 20, 15, 11, 8, 6 };
				int[] array2 = new int[9] { 150000, 247500, 408375, 673819, 1111801, 2056832, 4010822, 7420021, 12243035 };
				byte[] array3 = new byte[9] { 3, 5, 9, 4, 7, 10, 5, 7, 9 };
				mFont.tahoma_7_yellow.drawString(g, mResources.LEVEL_TINHLUYEN + ": " + NinjaUtil.numberToString(itemOption.param + 1 + string.Empty), xstart + 1, ystart + 114, mFont.LEFT);
				mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT1 + array[itemOption.param] + "%)", xstart + 70, ystart + 114, mFont.LEFT);
				mFont.tahoma_7_yellow.drawString(g, mResources.NEED + ": " + NinjaUtil.numberToString(array2[itemOption.param] + string.Empty) + " " + mResources.YEN + ", " + array3[itemOption.param] + " " + ((itemOption.param < 3) ? mResources.TUTINH[1] : ((itemOption.param >= 6) ? mResources.TUTINH[3] : mResources.TUTINH[2])), xstart + 1, ystart + 125, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CAN_NOT_TINHLUYEN, xstart + 1, ystart + 120, mFont.LEFT);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintTrade(mGraphics g, string[] titles)
	{
		try
		{
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 45;
			rows = 4;
			mFont.tahoma_7_yellow.drawString(g, Char.getMyChar().cName, xstart + 1, ystart - (Main.isPC ? 14 : 26), mFont.LEFT);
			int num = xstart;
			int num2 = ((!Main.isPC) ? (ystart + rows * indexSize) : (ystart + rows * (indexSize + 3) + 8));
			for (int i = 0; i < 3; i++)
			{
				if (i == typeTrade)
				{
					mFont.tahoma_7_blue1.drawString(g, string.Empty + (i + 1), num + ((!Main.isPC) ? 5 : 2) + i * 20, num2, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_grey.drawString(g, string.Empty + (i + 1), num + ((!Main.isPC) ? 5 : 2) + i * 20, num2, mFont.LEFT);
				}
				if (i < 2)
				{
					SmallImage.drawSmallImage(g, 942, num + ((!Main.isPC) ? 17 : 14) + i * 20, num2 + 7, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			if (Main.isPC)
			{
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTrade) + " " + mResources.XU, xstart, ystart + rows * indexSize + 4, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTrade) + " " + mResources.XU, xstart, ystart - 14, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTradeOrder) + " " + mResources.XU, popupX + popupW - 2, ystart - 14, mFont.RIGHT);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * 3 + 2, indexSize * 4 + 2, 6, typeTrade > 0);
			for (int j = 0; j < rows; j++)
			{
				for (int k = 0; k < 3; k++)
				{
					Paint.PaintObsidianSlot(g, xstart + k * indexSize + 1, ystart + j * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			if (arrItemTradeMe != null)
			{
				for (int l = 0; l < arrItemTradeMe.Length; l++)
				{
					Item item = arrItemTradeMe[l];
					if (item != null)
					{
						int num5 = l / 3;
						int num6 = l - num5 * 3;
						if (!item.isLock)
						{
							Paint.PaintObsidianSlot(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
						}
						if (GameCanvas.gameTick % 6 == 0)
						{
							item.indexFrame = (item.indexFrame + 1) % 3;
						}
						if (item.isNewitem())
						{
							g.drawImage(GameCanvas.backitem, xstart + num6 * indexSize + indexSize / 2, ystart + num5 * indexSize + indexSize / 2, 3);
						}
						SmallImage.drawSmallImageNew(g, item.template.iconID, xstart + num6 * indexSize + indexSize / 2, ystart + num5 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
						if (item.isLock)
						{
							Paint.PaintObsidianLockBadge(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1);
						}
						string tradeBadge1 = (item.template != null && item.template.id == 1460)
							? PhucLoi.ResolveItemSlotBadge(item)
							: ((item.quantity > 1) ? FormatSlotQuantity(item.quantity) : string.Empty);
						if (!string.IsNullOrEmpty(tradeBadge1))
						{
							mFont.number_yellow.drawString(g, tradeBadge1, xstart + num6 * indexSize + indexSize - 1, ystart + num5 * indexSize + indexSize - mFont.number_yellow.getHeight(), 1);
						}
					}
				}
			}
			if (indexTitle == 1 && indexSelect >= 0)
			{
				int num3 = indexSelect / 3;
				int num4 = indexSelect - num3 * 3;
				Paint.PaintObsidianSlotFocus(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			xstart = popupX + popupW - 2 - indexSize * 3;
			rows = 4;
			mFont.tahoma_7_yellow.drawString(g, tradeName, popupX + popupW - 2, ystart - (Main.isPC ? 14 : 26), mFont.RIGHT);
			num = popupX + popupW - 3 - 60;
			int num7 = 7;
			for (int m = 0; m < 3; m++)
			{
				if (m == typeTradeOrder)
				{
					mFont.tahoma_7_blue1.drawString(g, string.Empty + (m + 1), num + 2 + m * 20 + num7, num2, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_grey.drawString(g, string.Empty + (m + 1), num + 2 + m * 20 + num7, num2, mFont.LEFT);
				}
				if (m < 2)
				{
					SmallImage.drawSmallImage(g, 942, num + 14 + m * 20 + num7, num2 + 7, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			if (Main.isPC)
			{
				mFont.tahoma_7_white.drawString(g, NinjaUtil.numberToString(string.Empty + coinTradeOrder) + " " + mResources.XU, popupX + popupW - 2, ystart + rows * indexSize + 4, mFont.RIGHT);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * 3 + 2, indexSize * 4 + 2, 6, typeTradeOrder > 0);
			for (int n = 0; n < rows; n++)
			{
				for (int num8 = 0; num8 < 3; num8++)
				{
					Paint.PaintObsidianSlot(g, xstart + num8 * indexSize + 1, ystart + n * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			if (arrItemTradeOrder != null)
			{
				for (int num11 = 0; num11 < arrItemTradeOrder.Length; num11++)
				{
					Item item2 = arrItemTradeOrder[num11];
					if (item2 != null)
					{
						int num12 = num11 / 3;
						int num13 = num11 - num12 * 3;
						if (!item2.isLock)
						{
							Paint.PaintObsidianSlot(g, xstart + num13 * indexSize + 1, ystart + num12 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
						}
						if (GameCanvas.gameTick % 6 == 0)
						{
							item2.indexFrame = (item2.indexFrame + 1) % 3;
						}
						if (item2.isNewitem())
						{
							g.drawImage(GameCanvas.backitem, xstart + num13 * indexSize + indexSize / 2, ystart + num12 * indexSize + indexSize / 2, 3);
						}
						SmallImage.drawSmallImageNew(g, item2.template.iconID, xstart + num13 * indexSize + indexSize / 2, ystart + num12 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item2.indexFrame);
						if (item2.isLock)
						{
							Paint.PaintObsidianLockBadge(g, xstart + num13 * indexSize + 1, ystart + num12 * indexSize + 1);
						}
						string tradeBadge2 = (item2.template != null && item2.template.id == 1460)
							? PhucLoi.ResolveItemSlotBadge(item2)
							: ((item2.quantity > 1) ? FormatSlotQuantity(item2.quantity) : string.Empty);
						if (!string.IsNullOrEmpty(tradeBadge2))
						{
							mFont.number_yellow.drawString(g, tradeBadge2, xstart + num13 * indexSize + indexSize - 1, ystart + num12 * indexSize + indexSize - mFont.number_yellow.getHeight(), 1);
						}
					}
				}
			}
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num9 = indexSelect / 3;
				int num10 = indexSelect - num9 * 3;
				Paint.PaintObsidianSlotFocus(g, xstart + num10 * indexSize + 1, ystart + num9 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			int num14 = (int)(mSystem.getCurrentTimeMillis() / 1000);
			if (timeTrade - num14 > 0 && typeTrade == 1 && typeTradeOrder == 1)
			{
				mFont.tahoma_7_white.drawString(g, mResources.WAIT + " " + (timeTrade - num14) + " " + mResources.SECOND, popupX + popupW / 2, popupY + popupH - 15, 2);
			}
			else if (typeTrade == 0)
			{
				mFont.tahoma_7_white.drawString(g, mResources.TRADEHELP, popupX + popupW / 2, popupY + popupH - 15, 2);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	

	 public static void LockZone(int milisSeconds = 2000)
    {
        isLockKhu = true;
        lock (objKhu)
        {
            Monitor.Wait(objKhu, milisSeconds);
        }
    }

    public static object objKhu;

    public static bool isLockKhu;

	public void paintDetailHelpInfo(mGraphics g, mFont f, string str, int x, int y, int align, int inforW)
	{
		int num = ((!GameCanvas.isTouch || GameCanvas.w < 320) ? 10 : 20);
		string[] array = f.splitFontArray(str, inforW - num);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				f.drawString(g, array[i], x, y, 0);
				continue;
			}
			f.drawString(g, array[i], x, y + i * 12, 0);
			yhelp += 12;
		}
	}

	public void paintUpPearl(mGraphics g, string[] titles)
	{
		try
		{
			resetTranslate(g);
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 32;
			g.setColor(6425);
			rows = 4;
			if (isPaintUpPearl)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				bool flag = false;
				for (int i = 0; i < arrItemUpPeal.Length; i++)
				{
					if (arrItemUpPeal[i] != null)
					{
						if (arrItemUpPeal[i].isLock)
						{
							flag = true;
						}
						num += crystals[arrItemUpPeal[i].template.id];
						num2++;
					}
				}
				if (num > 0)
				{
					num3 = crystals.Length - 1;
					while (num3 >= 0 && num <= crystals[num3])
					{
						num3--;
					}
				}
				if (num3 >= crystals.Length - 1)
				{
					num3 = crystals.Length - 2;
				}
				if (isTypeXu)
				{
					if (num2 > 1)
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.CRYSTALOUT + " " + (num3 + 2) + " " + ((!flag) ? string.Empty : mResources.LOCK), xstart + 3, ystart + rows * indexSize + 9, mFont.LEFT);
						if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu)
						{
							mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
						}
						else
							{
								mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
							}
							mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num * 100 / crystals[num3 + 1] + "%", xstart + 3, ystart + rows * indexSize + 33, mFont.LEFT);

					}
					else if (num2 == 0)
					{
						for (int j = 1; j <= 2; j++)
						{
							mFont.tahoma_7_white.drawString(g, mResources.HELPCRYSTAL[j], xstart + 3, ystart + rows * indexSize + 5 + (j - 1) * 12 - 4, mFont.LEFT);
						}
					}
				}
				else if (num2 > 1)
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.CRYSTALOUT + " " + (num3 + 2) + " " + mResources.LOCK, xstart + 3, ystart + rows * indexSize + 9, mFont.LEFT);
					if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu + Char.getMyChar().yen)
					{
						mFont.tahoma_7_red.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(string.Empty + coinUpCrystals[num3 + 1])), xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
					}
					mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num * 100 / crystals[num3 + 1] + "%", xstart + 3, ystart + rows * indexSize + 33, mFont.LEFT);
				}
				else if (num2 == 0)
				{
					for (int l = 0; l < 3; l++)
					{
						mFont.tahoma_7_white.drawString(g, mResources.HELPCRYSTAL[l], xstart + 3, ystart + rows * indexSize + 5 + l * 12, mFont.LEFT);
					}
				}
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, mResources.LUYEN_THACH[0], xstart + 3, ystart + rows * indexSize + 9, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, mResources.LUYEN_THACH[1], xstart + 3, ystart + rows * indexSize + 21, mFont.LEFT);
				mFont.tahoma_7_white.drawString(g, mResources.LUYEN_THACH[2], xstart + 3, ystart + rows * indexSize + 33, mFont.LEFT);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int m = 0; m < rows; m++)
			{
				for (int n = 0; n < columns; n++)
				{
					Paint.PaintObsidianSlot(g, xstart + n * indexSize + 1, ystart + m * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int num4 = 0; num4 < arrItemUpPeal.Length; num4++)
			{
				Item item = arrItemUpPeal[num4];
				if (item != null)
				{
					int num5 = num4 / columns;
					int num6 = num4 - num5 * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num6 * indexSize + indexSize / 2, ystart + num5 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1);
					}
				}
			}
			if (indexTitle > 0 && indexSelect >= 0)
			{
				int num7 = indexSelect / columns;
				int num8 = indexSelect - num7 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num8 * indexSize + 1, ystart + num7 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (effUpok == null)
			{
				return;
			}
			SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, xstart + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx + 1, ystart + indexSize / 2 + 9 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (GameCanvas.gameTick % 2 == 0)
			{
				indexEff++;
				if (indexEff >= effUpok.arrEfInfo.Length)
				{
					indexEff = 0;
					effUpok = null;
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void paintUIEliteShop(mGraphics g)
	{
		if (isPaintEliteShop)
		{
			paintItemList(g, mResources.TITLEELITESHOP, arrItemElites);
		}
	}

	public void paintUIStore(mGraphics g)
	{
		if (isPaintStore)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemStore);
			}
			else if (indexMenu == 1)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemBook);
			}
			else if (indexMenu == 2)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemFashion);
			}
			else if (indexMenu == 3)
			{
				paintItemList(g, mResources.TITLESTORE, arrItemClanShop);
			}
			else if (indexMenu == 52)
			{
				paintShopOnline(g, arrItemFashion);
			}
		}
	}

	public void paintUILuckySprin(mGraphics g)
	{
		if (!isPaintLuckySpin)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		int num = popupW;
		if (GameCanvas.isTouchControlLargeScreen)
		{
			num = popupW / 2 + 20;
		}
		Paint.paintSubFrame(g, popupX + 8, popupY + 32, num - 16, popupH - 60, 6);
		paintTitle(g, mResources.LATQUA, false);
		int num2 = 40 - ((!Main.isPC) ? 3 : 0);
		int num3 = 35;
		int num4 = (Main.isPC ? 1 : 3);
		int num5 = ((!Main.isPC) ? 2 : 0);
		int num6 = 3;
		xstart = popupX + 33;
		ystart = popupY + 40;
		for (int i = 0; i < num6; i++)
		{
			for (int j = 0; j < num6; j++)
			{
				g.setColor(Paint.COLORDARK);
				g.fillRect(xstart + j * num2, ystart + 10 + i * num2, num3 - 6, num3 - 6);
				g.setColor(10249521);
				g.drawRect(xstart + j * num2, ystart + 10 + i * num2, num3 - 6, num3 - 6);
				g.setColor(10040064);
				g.fillRect(xstart + j * num2 + 2, ystart + 12 + i * num2, num3 - 9, num3 - 9);
				g.setColor(Paint.COLORDARK);
				g.fillRect(xstart + j * num2 + 4, ystart + 14 + i * num2, num3 - 13, num3 - 13);
				SmallImage.drawSmallImage(g, 1414, xstart + j * num2 + num2 / 2 - 5 + num5, ystart + i * num2 + num2 / 2 + 4 + num4, 0, StaticObj.VCENTER_HCENTER);
			}
		}
		num5 = ((num5 != 0) ? 1 : 0);
		num4 = ((num4 != 0) ? 1 : 0);
		short[] cards = arrItemSprin;
		string[] yenVals = yenValue;
		for (int k = 0; k < 9; k++)
		{
			int num7 = k / num6;
			int num8 = k - num7 * num6;
			if (cards != null && cards.Length >= 9)
			{
				g.setColor(6425);
				g.fillRect(xstart + num8 * num2 + 4, ystart + 14 + num7 * num2, num3 - 13, num3 - 13);
				g.setColor((k != indexSelect) ? 10249521 : 16777215);
				g.drawRect(xstart + num8 * num2 + 4, ystart + 14 + num7 * num2, num3 - 14, num3 - 14);
				SmallImage.drawSmallImage(g, 154, xstart + num8 * num2 + num3 / 2 - 3 + num5, ystart + 7 + num7 * num2 + num3 / 2 + num4, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				if (mSystem.getCurrentTimeMillis() - timePoint < 1000)
				{
					if (k == indexCard && indexCard >= 0 && indexCard < cards.Length)
					{
						ItemTemplate cardTpl = ItemTemplates.get(cards[indexCard]);
						int iconId = (cardTpl != null) ? cardTpl.iconID : ItemTemplates.getIcon(242);
						SmallImage.drawSmallImage(g, iconId, (Main.isPC ? 1 : 0) + num5 + xstart + num8 * num2 + num3 / 2 - 3, num4 + ystart + 7 + num7 * num2 + num3 / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 1414, num5 + xstart + num8 * num2 + num3 / 2 - 2 + ((!Main.isPC) ? (-1) : 0), num4 + ystart + 7 + num7 * num2 + num3 / 2, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				else
				{
					ItemTemplate slotTpl = ItemTemplates.get(cards[k]);
					int slotIcon = (slotTpl != null) ? slotTpl.iconID : ItemTemplates.getIcon(242);
					SmallImage.drawSmallImage(g, slotIcon, (Main.isPC ? 1 : 0) + num5 + xstart + num8 * num2 + num3 / 2 - 3, ystart + 7 + num7 * num2 + num3 / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
				if (indexCard == k && yenTemp > 0 && yenVals != null && k < yenVals.Length)
				{
					yenVals[k] = yenTemp + string.Empty;
				}
				if (indexTitle == 1)
				{
					if (indexCard == k && GameCanvas.gameTick % 10 > 4)
					{
						g.setColor(13408563);
						g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
					}
					else if (k == indexSelect)
					{
						g.setColor(16777215);
						g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
					}
					else
					{
						g.setColor(Paint.COLORLIGHT);
						g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
					}
				}
			}
			else if (indexTitle == 1)
			{
				g.setColor((k != indexSelect) ? Paint.COLORLIGHT : 16777215);
				g.drawRect(xstart + num8 * num2, ystart + 10 + num7 * num2, num3 - 6, num3 - 6);
			}
		}
		mFont.tahoma_7_yellow.drawString(g, mResources.LUOTLATQUA + numSprinLeft, popupX + popupW / 2, popupY + popupH - 20, mFont.CENTER);
	}

	public void paintNonNam(mGraphics g)
	{
		if (isPaintNonNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemNonNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENON);
			}
		}
	}

	public void paintNonNu(mGraphics g)
	{
		if (isPaintNonNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemNonNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENON);
			}
		}
	}

	public void paintAoNam(mGraphics g)
	{
		if (isPaintAoNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemAoNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEAO);
			}
		}
	}

	public void paintAoNu(mGraphics g)
	{
		if (isPaintAoNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemAoNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEAO);
			}
		}
	}

	public void paintGangTayNam(mGraphics g)
	{
		if (isPaintGangTayNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGangTayNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGANGTAY);
			}
		}
	}

	public void paintGangTayNu(mGraphics g)
	{
		if (isPaintGangTayNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGangTayNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGANGTAY);
			}
		}
	}

	public void paintQuanNam(mGraphics g)
	{
		if (isPaintQuanNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemQuanNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEQUAN);
			}
		}
	}

	public void paintQuanNu(mGraphics g)
	{
		if (isPaintQuanNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEQUAN, arrItemQuanNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEQUAN);
			}
		}
	}

	public void paintGiayNam(mGraphics g)
	{
		if (isPaintGiayNam)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGiayNam);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGIAY);
			}
		}
	}

	public void paintGiayNu(mGraphics g)
	{
		if (isPaintGiayNu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLECLOTHE, arrItemGiayNu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGIAY);
			}
		}
	}

	public void paintLien(mGraphics g)
	{
		if (isPaintLien)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEDAYCHUYEN, arrItemLien);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEDAYCHUYEN);
			}
		}
	}

	public void paintNhan(mGraphics g)
	{
		if (isPaintNhan)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLENHAN, arrItemNhan);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENHAN);
			}
		}
	}

	public void paintNgocBoi(mGraphics g)
	{
		if (isPaintNgocBoi)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLENGOCBOI, arrItemNgocBoi);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLENGOCBOI);
			}
		}
	}

	public void paintPhu(mGraphics g)
	{
		if (isPaintPhu)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEPHU, arrItemPhu);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEPHU);
			}
		}
	}

	public void paintBinhkhi(mGraphics g)
	{
		if (isPaintWeapon)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEWEAPON, arrItemWeapon);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEWEAPON);
			}
		}
	}

	public void paintThuoc(mGraphics g)
	{
		if (isPaintStack)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLESTACK, arrItemStack);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESTACK);
			}
		}
	}

	public void paintThuocKhoa(mGraphics g)
	{
		if (isPaintStackLock)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLESTACKLOCK, arrItemStackLock);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESTACKLOCK);
			}
		}
	}

	public void paintTaphoa(mGraphics g)
	{
		if (isPaintGrocery)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEGROCERY, arrItemGrocery);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGROCERY);
			}
		}
	}

	public void paintTaphoakhoa(mGraphics g)
	{
		if (isPaintGroceryLock)
		{
			if (indexMenu == 0)
			{
				paintItemList(g, mResources.TITLEGROCERYLOCK, arrItemGroceryLock);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGROCERYLOCK);
			}
		}
	}

	public void paintGianHang(mGraphics g)
	{
		if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				paintStands(g, mResources.TITLESTAND);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESTAND);
			}
		}
	}

	public void paintChuyenHoa(mGraphics g)
	{
		if (isPaintConvert)
		{
			if (indexMenu == 0)
			{
				paintConvert(g, mResources.TITLECONVERT);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEUPGRADE);
			}
		}
	}

	public void paintCuonghoa(mGraphics g)
	{
		if (isPaintUpGrade)
		{
			if (indexMenu == 0)
			{
				paintUpgrade(g, mResources.TITLEUPGRADE);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEUPGRADE);
			}
		}
	}

	public void paintTachHT(mGraphics g)
	{
		if (isPaintSplit)
		{
			if (indexMenu == 0)
			{
				paintSplit(g, mResources.TITLESPLIT);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLESPLIT);
			}
		}
	}

	public void paintLuyenThu(mGraphics g)
	{
		if (isPaintDichChuyen)
		{
			if (indexMenu == 0)
			{
				paintSplit(g, mResources.TITLELUYENTHU);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENTHU);
			}
		}
	}

	public void paintLuyenAo(mGraphics g)
	{
		if (isPaintTinhluyen)
		{
			if (indexMenu == 0)
			{
				paintSplit(g, mResources.TITLELUYENAO);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENAO);
			}
		}
	}

	public void paintItemTrade(mGraphics g)
	{
		if (isPaintTrade)
		{
			if (indexMenu == 0)
			{
				paintTrade(g, mResources.TITLETRADE);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLETRADE);
			}
		}
	}

	public void paintGhepngoc(mGraphics g)
	{
		if (isPaintUpPearl)
		{
			if (indexMenu == 0)
			{
				paintUpPearl(g, mResources.TITLEUPPEARL);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEUPPEARL);
			}
		}
	}

	public void paintLuyenThach(mGraphics g)
	{
		if (isPaintLuyenThach)
		{
			if (indexMenu == 0)
			{
				paintUpPearl(g, mResources.TITLELUYENTHACH);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENTHACH);
			}
		}
	}

	public void paintRuong(mGraphics g)
	{
		if (isPaintBox)
		{
			if (indexMenu == 0)
			{
				paintBox(g, mResources.TITLEBOX);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEBOX);
			}
		}
	}

	public void paintItemDell(mGraphics g)
    {
        if (isPaintItemDell)
        {
            if (indexMenu == 0)
            {
                paintItemDell(g, mResources.TITLEDELL);
            }
            else if (indexMenu == 1)
            {
                paintBag(g, mResources.TITLEDELL);
            }
        }
    }

	public void paintTiemNang(mGraphics g)
	{
		if (indexMenu != 2)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		mFont.tahoma_8b.drawString(g, mResources.POTENTIAL_POINT, popupX + 10, popupY + 33, 0);
		mFont.tahoma_8b.drawString(g, string.Empty + Char.getMyChar().pPoint, popupX + popupW - 10, popupY + 33, mFont.RIGHT);
		int num = (popupH - 80) / 5;
		for (int i = 0; i < Char.getMyChar().potential.Length; i++)
		{
			int potBoxY = popupY + 52 + i * (num + 4);
			bool potFocus = (indexTitle > 0 && indexTitle - 1 == i);
			Paint.PaintObsidianSubBox(g, popupX + 6, potBoxY, popupW - 12, num, 6, potFocus);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, string.Empty + Char.getMyChar().potential[i], popupX + popupW - 12, potBoxY, num, mFont.RIGHT);
			mFont.tahoma_7b_white.drawStringVCenter(g, mResources.NAMEPOTENTIAL[i], popupX + 12, potBoxY, num, mFont.LEFT);
		}
		if (indexTitle > 0)
		{
			switch (Char.getMyChar().nClass.classId)
			{
			case 0:
				mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL1[0], popupX + 10, popupY + 52 + (num - 10) / 2 + 4 * (num + 4), 0);
				break;
			case 1:
			case 3:
			case 5:
				mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL2[indexTitle - 1], popupX + 10, popupY + 52 + (num - 10) / 2 + 4 * (num + 4), 0);
				break;
			case 2:
			case 4:
			case 6:
				mFont.tahoma_7_green.drawString(g, mResources.HELPPOTENTIAL3[indexTitle - 1], popupX + 10, popupY + 52 + (num - 10) / 2 + 4 * (num + 4), 0);
				break;
			}
		}
	}

	public static Item getItemFocus(int typeUI)
	{
		if (indexSelect < 0)
		{
			return null;
		}
		try
		{
			switch (typeUI)
			{
			case 3:
				return Char.getMyChar().arrItemBag[indexSelect];
			case 4:
				return Char.getMyChar().arrItemBox[indexSelect];
			case 5:
				return currentCharViewInfo.arrItemBody[indexSelect + indextabTrangbi];
			case 20:
				return (arrItemNonNam.Length <= indexSelect) ? null : arrItemNonNam[indexSelect];
			case 21:
				return (arrItemNonNu.Length <= indexSelect) ? null : arrItemNonNu[indexSelect];
			case 22:
				return (arrItemAoNam.Length <= indexSelect) ? null : arrItemAoNam[indexSelect];
			case 23:
				return (arrItemAoNu.Length <= indexSelect) ? null : arrItemAoNu[indexSelect];
			case 24:
				return (arrItemGangTayNam.Length <= indexSelect) ? null : arrItemGangTayNam[indexSelect];
			case 25:
				return (arrItemGangTayNu.Length <= indexSelect) ? null : arrItemGangTayNu[indexSelect];
			case 26:
				return (arrItemQuanNam.Length <= indexSelect) ? null : arrItemQuanNam[indexSelect];
			case 27:
				return (arrItemQuanNu.Length <= indexSelect) ? null : arrItemQuanNu[indexSelect];
			case 28:
				return (arrItemGiayNam.Length <= indexSelect) ? null : arrItemGiayNam[indexSelect];
			case 29:
				return (arrItemGiayNu.Length <= indexSelect) ? null : arrItemGiayNu[indexSelect];
			case 16:
				return (arrItemLien.Length <= indexSelect) ? null : arrItemLien[indexSelect];
			case 17:
				return (arrItemNhan.Length <= indexSelect) ? null : arrItemNhan[indexSelect];
			case 18:
				return (arrItemNgocBoi.Length <= indexSelect) ? null : arrItemNgocBoi[indexSelect];
			case 19:
				return (arrItemPhu.Length <= indexSelect) ? null : arrItemPhu[indexSelect];
			case 2:
				return (arrItemWeapon.Length <= indexSelect) ? null : arrItemWeapon[indexSelect];
			case 6:
				return (arrItemStack.Length <= indexSelect) ? null : arrItemStack[indexSelect];
			case 7:
				return (arrItemStackLock.Length <= indexSelect) ? null : arrItemStackLock[indexSelect];
			case 8:
				return (arrItemGrocery.Length <= indexSelect) ? null : arrItemGrocery[indexSelect];
			case 9:
				return (arrItemGroceryLock.Length <= indexSelect) ? null : arrItemGroceryLock[indexSelect];
			case 14:
				return (arrItemStore.Length <= indexSelect) ? null : arrItemStore[indexSelect];
			case 35:
				return (arrItemElites.Length <= indexSelect) ? null : arrItemElites[indexSelect];
			case 15:
				return (arrItemBook.Length <= indexSelect) ? null : arrItemBook[indexSelect];
			case 52:
				return (arrItemFashion.Length <= indexSelect) ? null : arrItemFashion[indexSelect];
			case 32:
				return (arrItemFashion.Length <= indexSelect) ? null : arrItemFashion[indexSelect];
			case 11:
				return arrItemUpPeal[indexSelect];
			case 10:
				return arrItemUpGrade[indexSelect];
			case 43:
				return arrItemUpPeal[indexSelect];
			case 44:
				return arrItemSplit[indexSelect];
			case 45:
				return arrItemSplit[indexSelect];
			case 34:
				return (arrItemClanShop.Length <= indexSelect) ? null : arrItemClanShop[indexSelect];
			case 46:
				return arrItemSplit[indexSelect];
			case 47:
				return arrItemUpGrade[indexSelect];
			case 48:
				return arrItemSplit[indexSelect];
			case 12:
			case 13:
			case 30:
			case 31:
			case 33:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 49:
			case 50:
			case 51:
			case 99:
				break;
			}
		}
		catch (Exception ex)
		{
			Out.println("loi tai getItemFocus " + ex.ToString() + typeUI);
		}
		return null;
	}

	public static void loadImg()
	{
		TileMap.loadTileImage();
	}


	public static void paintTitle2(mGraphics g, string title, int centerX, int centerY)
	{
		if (isPaintBox && !svTitle.Equals(string.Empty))
		{
			title = svTitle;
		}
		int textW = mFont.tahoma_8b.getWidth(title);
		int boxW = textW + 30;
		int boxH = 22;
		int boxX = centerX - boxW / 2;
		int boxY = System.Math.Max(2, centerY - boxH - 3);
		g.fillRoundRectAlpha(boxX, boxY + 1, boxW, boxH, 12, 0x000000, 0.36f);
		g.fillRoundRectAlpha(boxX, boxY, boxW, boxH, 12, Paint.OBSIDIAN_HEADER_BG, 0.98f);
		Paint.PaintTabCardDecor(g, boxX, boxY, boxW, boxH, true, boxX ^ ((title != null ? title.Length : 0) * 13 + 5), true);
		g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.92f);
		g.drawRoundRectThickness(boxX - 1, boxY - 1, boxW + 2, boxH + 2, 14, 14, 1f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(boxX, boxY, boxW, boxH, 12, 12);
		mFont.tahoma_8b.drawStringVCenter(g, title, centerX, boxY, boxH, mFont.CENTER);
	}



	public void paintTitle(mGraphics g, string title, bool arrow)
	{
		if (isPaintBox && !svTitle.Equals(string.Empty))
		{
			title = svTitle;
		}
		int centerX = popupX + popupW / 2;
		int textW = mFont.tahoma_8b.getWidth(title);
		int boxW = textW + 30;
		int boxH = 22;
		int boxX = centerX - boxW / 2;
		int boxY = popupY + 5;
		g.fillRoundRectAlpha(boxX, boxY + 1, boxW, boxH, 12, 0x000000, 0.34f);
		g.fillRoundRectAlpha(boxX, boxY, boxW, boxH, 12, Paint.OBSIDIAN_HEADER_BG, 0.98f);
		Paint.PaintTabCardDecor(g, boxX, boxY, boxW, boxH, indexTitle == 0, indexMenu * 17 + ((title != null ? title.Length : 0) * 11), true);
		if ((indexTitle == 0 || GameCanvas.isTouch) && arrow)
		{
			int shift = ((GameCanvas.gameTick % 8 <= 3) ? 2 : 0);
			SmallImage.drawSmallImage(g, 989, boxX - 10 - shift, boxY + boxH / 2, 2, StaticObj.VCENTER_HCENTER);
			SmallImage.drawSmallImage(g, 989, boxX + boxW + 10 + shift, boxY + boxH / 2, 0, StaticObj.VCENTER_HCENTER);
		}
		g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.90f);
		g.drawRoundRectThickness(boxX - 1, boxY - 1, boxW + 2, boxH + 2, 14, 14, 1f);
		g.setColor((indexTitle == 0) ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(boxX, boxY, boxW, boxH, 12, 12);
		mFont.tahoma_8b.drawStringVCenter(g, title, centerX, boxY, boxH, mFont.CENTER);
	}

	public void paintZone(mGraphics g)
	{
		if (!isPaintZone)
		{
			return;
		}
		resetTranslate(g);
		paintItemFrame(g, new string[1] { mResources.ZONE }, false);
		mFont.tahoma_7_yellow.drawString(g, TileMap.mapName, popupX + popupW / 2, popupY + popupH - 25, mFont.CENTER);
		if (indexSelect >= 0 && indexSelect < zones.Length)
		{
			mFont.tahoma_7_white.drawString(g, mResources.POPULATION + ": " + zones[indexSelect] + ", " + mResources.PARTY + ": " + pts[indexSelect], popupX + popupW / 2, popupY + popupH - 13, mFont.CENTER);
		}
		int num = indexSelect / zoneCol;
		int num2 = indexSelect % zoneCol;
		rows = zones.Length / zoneCol;
		if (zones.Length % zoneCol > 0)
		{
			rows++;
		}
		if (rows < 5)
		{
			rows = 5;
		}
		int num3 = 5;
		xstart = popupX + (popupW - zoneCol * indexSize) / 2;

		// Khung lưới 6x5 bo góc mềm radius = 6px (arc = 12), viền vàng đồng mảnh
		int gridPad = 3;
		int gridBoxX = xstart - gridPad;
		int gridBoxY = ystart - gridPad;
		int gridBoxW = zoneCol * indexSize + gridPad * 2;
		int gridBoxH = num3 * indexSize + gridPad * 2;
		g.fillRoundRectAlpha(gridBoxX, gridBoxY + 1, gridBoxW, gridBoxH, 12, 0x000000, 0.30f);
		g.fillRoundRectAlpha(gridBoxX, gridBoxY, gridBoxW, gridBoxH, 12, Paint.OBSIDIAN_SUB_BG, 0.96f);
		g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.90f);
		g.drawRoundRectThickness(gridBoxX - 1, gridBoxY - 1, gridBoxW + 2, gridBoxH + 2, 14, 14, 1f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRectThickness(gridBoxX, gridBoxY, gridBoxW, gridBoxH, 12, 12, 1f);

		scrMain.setStyle(rows, indexSize, xstart, ystart, zoneCol * indexSize + 2, num3 * indexSize, true, 6);
		scrMain.height = num3 * indexSize + 2;
		scrMain.setClip(g);
		int num4 = 0;
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < zoneCol; j++)
			{
				int cellX = xstart + j * indexSize + 1;
				int cellY = ystart + i * indexSize + 1;
				int cellW = indexSize - 2;
				int cellH = indexSize - 2;
				bool isSel = (indexSelect >= 0 && i == num && j == num2);
				bool hasZone = (num4 < zones.Length);

				// Ô khu vực bo nhẹ radius = 3px (arc = 6) chuẩn OCD
				g.fillRoundRectAlpha(cellX, cellY, cellW, cellH, 6,
					isSel ? Paint.OBSIDIAN_CARD_ACTIVE : (hasZone ? Paint.OBSIDIAN_HEADER_BG : Paint.OBSIDIAN_SLOT_BG), 0.95f);
				g.setColor(isSel ? Paint.OBSIDIAN_GOLD_BRIGHT : (hasZone ? 0x7A6640 : 0x2A3348));
				g.drawRoundRectThickness(cellX, cellY, cellW, cellH, 6, 6, isSel ? 1.4f : 1f);

				if (hasZone)
				{
					mFont zFont = (zones[num4] >= 20) ? mFont.tahoma_7b_red
						: ((zones[num4] >= 15) ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_white);
					zFont.drawStringVCenter(g, string.Empty + num4, cellX + cellW / 2, cellY, cellH, mFont.CENTER);
					num4++;
				}
			}
		}
	}

	public void upPearl()
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			if (arrItemUpPeal[i] != null)
			{
				num++;
				num2 += crystals[arrItemUpPeal[i].template.id];
				if (arrItemUpPeal[i].template.id == 11)
				{
					GameCanvas.msgdlg.setInfo(mResources.UP_MAX, null, new Command(mResources.CLOSE, 1), null);
					GameCanvas.msgdlg.show();
					return;
				}
			}
			if (arrItemUpPeal[i] != null && arrItemUpPeal[i].isLock)
			{
				flag = true;
			}
			if (arrItemUpPeal[i] != null && !arrItemUpPeal[i].isLock)
			{
				flag2 = true;
			}
		}
		if (num <= 1)
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_ENOUGH_UPPEARL, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
			return;
		}
		int num3 = 0;
		num3 = crystals.Length - 1;
		while (num3 >= 0 && num2 <= crystals[num3])
		{
			num3--;
		}
		if (num3 >= crystals.Length - 1)
		{
			num3 = crystals.Length - 2;
		}
		if (isTypeXu)
		{
			if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu)
			{
				GameCanvas.msgdlg.setInfo(mResources.NOT_ENOUGH_COIN_UPPEARL, null, new Command(mResources.CLOSE, 1), null);
				GameCanvas.msgdlg.show();
			}
			else if (flag)
			{
				GameCanvas.startYesNoDlg(mResources.CONFIRMUPPEARL, 88813, arrItemUpPeal, 8882, null);
			}
			else
			{
				Service.gI().crystalCollect(arrItemUpPeal);
			}
		}
		else if (coinUpCrystals[num3 + 1] > Char.getMyChar().xu + Char.getMyChar().yen)
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_ENOUGH_COIN_UPPEARL, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
		}
		else if (flag2)
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMUPPEARL, 88814, arrItemUpPeal, 8882, null);
		}
		else
		{
			Service.gI().crystalCollectLock(arrItemUpPeal);
		}
	}

	public void doLuyenThach()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			Item item = arrItemUpPeal[i];
			if (item != null)
			{
				if (item.template.id == 455)
				{
					num++;
				}
				else if (item.template.id == 456)
				{
					num2++;
				}
				else if (item.template.type == 26)
				{
					num3++;
					num4 = item.template.id;
				}
			}
		}
		if (num3 > 1)
		{
			GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH3);
		}
		else if (num > 9 || num2 > 9 || (num4 >= 10 && (num > 3 || num2 > 3)))
		{
			GameCanvas.startOKDlg(mResources.MAX_LUYENTHACH1);
		}
		else if (num + num2 < 3)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_LUYENTHACH1);
		}
		else if ((num4 == 10 && num2 == 3) || (num4 == 11 && num == 3))
		{
			GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH4);
		}
		else
		{
			Service.gI().luyenthach(arrItemUpPeal);
		}
	}

	public sbyte getTaskMapId()
	{
		if (Char.getMyChar().ctaskId >= tasks.Length)
		{
			return -3;
		}
		sbyte b = 0;
		b = ((Char.getMyChar().taskMaint != null) ? mapTasks[Char.getMyChar().ctaskId][Char.getMyChar().taskMaint.index + 1] : mapTasks[Char.getMyChar().ctaskId][0]);
		if (b == -1)
		{
			if (Char.getMyChar().nClass.classId == 0 && Char.getMyChar().ctaskId == 9)
			{
				b = -2;
			}
			else if (Char.getMyChar().nClass.classId == 0 || Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
			{
				b = 1;
			}
			else if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
			{
				b = 72;
			}
			else if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
			{
				b = 27;
			}
		}
		return b;
	}

	public sbyte getTaskNpcId()
	{
		try
		{
			if (Char.getMyChar().ctaskId >= tasks.Length)
			{
				return -3;
			}
			sbyte b = 0;
			b = ((Char.getMyChar().taskMaint != null) ? tasks[Char.getMyChar().ctaskId][Char.getMyChar().taskMaint.index + 1] : tasks[Char.getMyChar().ctaskId][0]);
			if (b == -1)
			{
				if (Char.getMyChar().nClass.classId == 0 && Char.getMyChar().ctaskId == 9)
				{
					b = -2;
				}
				else if (Char.getMyChar().nClass.classId == 0 || Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
				{
					b = 9;
				}
				else if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
				{
					b = 10;
				}
				else if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
				{
					b = 11;
				}
			}
			return b;
		}
		catch (Exception)
		{
			return -1;
		}
	}

	public void upGrade()
	{
		int num = 0;
		for (int i = 0; i < arrItemUpGrade.Length; i++)
		{
			if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 26)
			{
				num += crystals[arrItemUpGrade[i].template.id];
			}
		}
		bool flag = false;
		bool flag2 = false;
		int num2 = 0;
		if (itemUpGrade.isTypeClothe())
		{
			if (coinUpClothes[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upClothe[itemUpGrade.upgrade];
		}
		else if (itemUpGrade.isTypeAdorn())
		{
			if (coinUpAdorns[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upAdorn[itemUpGrade.upgrade];
		}
		else if (itemUpGrade.isTypeWeapon())
		{
			if (coinUpWeapons[itemUpGrade.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upWeapon[itemUpGrade.upgrade];
		}
		if (isPaintUpGradeGold && goldUps[itemUpGrade.upgrade] > Char.getMyChar().luong)
		{
			flag2 = true;
		}
		if (flag)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_COIN_UPGRADE, 15, mFont.tahoma_7_red);
		}
		else if (flag2)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_GOLD_UPGRADE, 15, mFont.tahoma_7_red);
		}
		else if (num2 > 250)
		{
			GameCanvas.startYesNoDlg(mResources.PERCENT_BIG, 88815, null, 8882, null);
		}
		else
		{
			doUpgrade();
		}
	}

	public void doUpgrade()
	{
		if (!itemUpGrade.isLock)
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMUPGRADE, new Command(mResources.YES, 11063), new Command(mResources.NO, 1));
		}
		else
		{
			Service.gI().upgradeItem(itemUpGrade, arrItemUpGrade, isPaintUpGradeGold);
		}
	}

	public void split()
	{
		if (isPaintLuyenNgoc)
		{
			Service.gI().ngockham(1, null, itemSplit, arrItemSplit);
			return;
		}
		if (isPaintTinhluyen)
		{
			Service.gI().tinhluyen(itemSplit, arrItemSplit);
			return;
		}
		if (isPaintDichChuyen)
		{
			Service.gI().dichchuyen(itemSplit, arrItemSplit);
			return;
		}
		if (itemSplit.upgrade == 0)
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_UPGRADE, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
			return;
		}
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < Char.getMyChar().arrItemBag.Length; i++)
		{
			if (Char.getMyChar().arrItemBag[i] == null)
			{
				num++;
			}
		}
		for (int j = 0; j < arrItemSplit.Length; j++)
		{
			if (arrItemSplit[j] != null)
			{
				num2++;
			}
		}
		if (num2 > num)
		{
			GameCanvas.msgdlg.setInfo(mResources.BAG_FULL, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.startYesNoDlg(mResources.CONFIRMSPLIT, new Command(mResources.YES, 11087, itemSplit), new Command(mResources.NO, 1));
		}
	}

	public void updateItemInfo(int typeUI, Item item, Command left, Command right)
	{
		updateItemInfo(typeUI, item);
		if (left != null)
		{
			base.left = new Command(left.caption, 11040);
		}
		if (right != null)
		{
			base.right = new Command(right.caption, 11041);
		}
	}

	public void updateItemInfo(int typeUI, Item item)
	{
		if (item == null)
		{
			return;
		}
		itemFocus = item;
		inforW = 120;
		inforH = 120 - ((!Main.isMayTinh) ? indexSize : 0);
		if (GameCanvas.isTouch && !GameCanvas.isTouchControlSmallScreen)
		{
			inforH += 18;
		}
		isPaintItemInfo = true;
		scrInfo.clear();
		indexRow = 0;
		if (item.expires == 0)
		{
			if (isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc || isPaintKhamNgoc || isPaintThaoNgoc || isPaintGotNgoc)
			{
				Service.gI().requestItemInfo(item.typeUI, item.indexUI);
			}
			if (isPaintAuctionBuy)
			{
				Service.gI().requestItemAuction(item.itemId);
			}
			else if (currentCharViewInfo.charID == Char.getMyChar().charID)
			{
				Service.gI().requestItemInfo(typeUI, item.indexUI);
			}
			else
			{
				Service.gI().requestItemPlayer(currentCharViewInfo.charID, item.indexUI);
			}
		}
		if (typeUI == 5)
		{
			Char.getMyChar().updateKickOption();
		}
		if (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.isTouchControlSmallScreen) || (isPaintInfoMe && indexMenu > 0 && indexMenu < 4))
		{
			center = cmdItemInfoClose;
			right = null;
			left = null;
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	public void showAlert(string title, string str, bool withMenuShow)
	{
		InfoDlg.hide();
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;
		int targetH = withMenuShow ? System.Math.Max(95, FRAME_S_H - 40) : FRAME_S_H;
		setPopupSize(FRAME_S_W, targetH);
		right = new Command(mResources.CLOSE, 3);
		left = (center = null);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
	}

	public void doCloseAlert()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	public void scrollDownAlert()
	{
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		indexRow = texts.size() - 1;
		scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
	}

	public void paintAlert(mGraphics g)
	{
		if (texts == null || !isPaintAlert)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (textsTitle != null)
		{
			paintTitle(g, textsTitle, false);
		}
		xstart = popupX + 15;
		ystart = popupY + 15;
		if (textsTitle != null)
		{
			ystart += 10;
		}
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		scrMain.setClip(g);
		yPaint = ystart;
		mFont mFont2 = mFont.tahoma_7_white;
		for (int i = 0; i < texts.size(); i++)
		{
			string text = (string)texts.elementAt(i);
			if (text == null || texts == null || mFont2 == null)
			{
				break;
			}
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_white;
				}
				else if (text.StartsWith("c3"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c4"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_red;
				}
				else if (text.StartsWith("c5"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_red;
				}
				else if (text.StartsWith("c6"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_grey;
				}
				else if (text.StartsWith("c7"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_blue;
				}
				else if (text.StartsWith("c8"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_blue;
				}
				else if (text.StartsWith("c9"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_green;
				}
			}
			mFont2.drawString(g, text, xstart + 5, yPaint += 12, 0);
		}
		if (indexRow >= 0)
		{
			SmallImage.drawSmallImage(g, 942, xstart - 5, ystart + 12 + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
		}
	}

	public void paintFindTeam(mGraphics g)
	{
		if (!isPaintFindTeam)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.FINDTEAM, false);
		xstart = popupX + 5;
		ystart = popupY + 40;
		if (vPtMap.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.NOT_TEAM_MAP, popupX + popupW / 2, popupY + 40, mFont.CENTER);
		}
		else
		{
			int num = 5;
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * num + 8);
			resetTranslate(g);
			scrMain.setStyle(vPtMap.size(), indexSize, xstart, ystart, popupW - 3, indexSize * num + 4, true, 1);
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * num + 6);
			indexRowMax = vPtMap.size();
			for (int i = 0; i < vPtMap.size(); i++)
			{
				Party party = (Party)vPtMap.elementAt(i);
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
				}
				SmallImage.drawSmallImage(g, 647, xstart + 12, ystart + i * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				mFont.tahoma_7_white.drawString(g, party.name + " - " + mResources.level + ": " + party.level + " (" + party.size + ")", xstart + 22, ystart + i * indexSize + indexSize / 2 - 6, 0);
			}
		}
		paintNumCount(g);
	}

	private static readonly string[] TEAM_TABS = { "Nhóm", "Xin Vào" };
	private static int teamTabIndex;
	private const int TEAM_TAB_W = 72;
	private const int TEAM_TAB_H = 22;
	private const int TEAM_TAB_GAP = 4;
	private const int TEAM_ROW_H = 28;

	private static int computeSimpleTabStartX(string[] tabs, int frameX, int frameW, int tabW, int tabGap)
	{
		int totalTabW = tabs.Length * tabW + (tabs.Length - 1) * tabGap;
		int tabStartX = frameX + (frameW - totalTabW) / 2;
		if (isPaintAuto && tabStartX + totalTabW > frameX + frameW - 28)
		{
			tabStartX = System.Math.Max(frameX + 6, frameX + frameW - 28 - totalTabW);
		}
		return tabStartX;
	}

	private static void paintSimpleTabs(mGraphics g, string[] tabs, int activeIndex, int frameX, int frameW, int tabY, int tabW, int tabH, int tabGap)
	{
		int tabStartX = computeSimpleTabStartX(tabs, frameX, frameW, tabW, tabGap);
		for (int t = 0; t < tabs.Length; t++)
		{
			int tx = tabStartX + t * (tabW + tabGap);
			bool active = t == activeIndex;
			g.fillRoundRectAlpha(tx, tabY + 1, tabW, tabH, 10, 0x000000, 0.30f);
			g.fillRoundRectAlpha(tx, tabY, tabW, tabH, 10, active ? 0x3A2B14 : Paint.OBSIDIAN_HEADER_BG, 0.96f);
			Paint.PaintTabCardDecor(g, tx, tabY, tabW, tabH, active, t * 23 + tabY, true);
			g.setColor(active ? Paint.OBSIDIAN_GOLD_BRIGHT : Paint.OBSIDIAN_SUB_BORDER);
			g.drawRoundRect(tx, tabY, tabW, tabH, 10, 10);
			mFont tabFont = active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
			tabFont.drawStringVCenter(g, tabs[t], tx + tabW / 2, tabY, tabH, mFont.CENTER);
		}
	}

	private static int getSimpleTabIndexAt(string[] tabs, int frameX, int frameW, int tabY, int tabW, int tabH, int tabGap, int px, int py)
	{
		int tabStartX = computeSimpleTabStartX(tabs, frameX, frameW, tabW, tabGap);
		for (int t = 0; t < tabs.Length; t++)
		{
			int tx = tabStartX + t * (tabW + tabGap);
			if (px >= tx && px <= tx + tabW && py >= tabY && py <= tabY + tabH)
			{
				return t;
			}
		}
		return -1;
	}

	public void paintTeam(mGraphics g)
	{
		if (!isPaintTeam)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintSimpleTabs(g, TEAM_TABS, teamTabIndex, popupX, popupW, popupY + 6, TEAM_TAB_W, TEAM_TAB_H, TEAM_TAB_GAP);
		xstart = popupX + 8;
		ystart = popupY + 53;
		int listW = popupW - 16;
		int listH = (teamTabIndex == 1) ? (popupH - 75) : (popupH - 65);
		int headerY = popupY + 33;
		int colPhaiCenter = xstart + 18;
		int colNameX = xstart + 40;
		int colLevelCenter = xstart + 236;
		int colClanX = xstart + 260;
		MyVector list = (teamTabIndex == 0) ? vParty : vPartyRequest;
		if (list.size() == 0)
		{
			string text = (teamTabIndex == 0) ? mResources.NOT_TEAM : "Không có ai xin vào";
			mFont.tahoma_7_white.drawString(g, text, popupX + popupW / 2, popupY + 88, mFont.CENTER);
		}
		else
		{
			int rowTextY = headerY + (18 - mFont.tahoma_7_yellow.getHeight()) / 2;
			mFont.tahoma_7_yellow.drawString(g, "Phái", colPhaiCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Tên", colNameX, rowTextY, 0);
			mFont.tahoma_7_yellow.drawString(g, "Cấp độ", colLevelCenter, rowTextY, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, "Gia Tộc", colClanX, rowTextY, 0);
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, listW + 4, listH + 4);
			resetTranslate(g);
			scrMain.setStyle(list.size(), TEAM_ROW_H, xstart, ystart, listW, listH, true, 1);
			scrMain.setClip(g, xstart, ystart, listW, listH);
			indexRowMax = list.size();
			for (int i = 0; i < list.size(); i++)
			{
				Party party = (Party)list.elementAt(i);
				string name = party.name;
				Char c = (teamTabIndex == 0) ? party.c : findCharInMap(name);
				int rowY = ystart + i * TEAM_ROW_H;
				int textY = rowY + (TEAM_ROW_H - mFont.tahoma_7_white.getHeight()) / 2 - 1;
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, rowY + 2, listW - 4, TEAM_ROW_H - 4);
				}
				short iconId = (party.iconId > 0) ? party.iconId : getClassIcon(c);
				if (iconId > 0)
				{
					SmallImage.drawSmallImage(g, iconId, colPhaiCenter, rowY + TEAM_ROW_H / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, "-", colPhaiCenter, textY, mFont.CENTER);
				}
				mFont font = (teamTabIndex == 0 && i == 0) ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
				if (teamTabIndex == 0 && party.c == null)
				{
					font = mFont.tahoma_7_green;
				}
				font.drawString(g, trimTeamText(font, name, 178), colNameX, textY, 0);
				mFont.tahoma_7_white.drawString(g, getTeamLevelText(party, c), colLevelCenter, textY, mFont.CENTER);
				mFont.tahoma_7_white.drawString(g, trimTeamText(mFont.tahoma_7_white, getTeamClanText(party, c), 78), colClanX, textY, 0);
			}
			paintNumCount(g);
		}
		if (teamTabIndex == 1)
		{
			int cbX = popupX + 14;
			int cbY = popupY + popupH - 16;
			int textY = popupY + popupH - 18;
			GameCanvas.paintz.paintCheckPass(g, cbX, cbY, isAutoAcceptPartyRequest, false);
			mFont.tahoma_7_white.drawString(g, "Tự duyệt", cbX + 18, textY, 0);
			mFont.tahoma_7_yellow.drawString(g, getPartyAutoAcceptSummary(), popupX + popupW - 8, textY, mFont.RIGHT);
		}
	}

	public void paintClanList(mGraphics g)
	{
		ClanList.paint(g);
	}

	private string trimTeamText(mFont font, string text, int maxW)
	{
		if (text == null || text.Equals(string.Empty))
		{
			return "-";
		}
		if (font.getWidth(text) <= maxW)
		{
			return text;
		}
		while (text.Length > 1 && font.getWidth(text + "...") > maxW)
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + "...";
	}

	private static string getTeamLevelText(Party party, Char c)
	{
		if (c != null)
		{
			return string.Empty + c.clevel;
		}
		if (party != null && party.level > 0)
		{
			return string.Empty + party.level;
		}
		return "-";
	}

	private static string getTeamClanText(Party party, Char c)
	{
		if (c != null && c.cClanName != null && !c.cClanName.Equals(string.Empty))
		{
			return c.cClanName;
		}
		if (party != null && party.clanName != null && !party.clanName.Equals(string.Empty))
		{
			return party.clanName;
		}
		return "-";
	}

	private static string getPartyAutoAcceptSummary()
	{
		return getPartyAutoAcceptClassText() + " lv " + autoAcceptPartyMinLevel + "-" + autoAcceptPartyMaxLevel + (autoAcceptPartySameClan ? " cùng GT" : string.Empty);
	}

	private static string getPartyAutoAcceptClassText()
	{
		if (autoAcceptPartyClass < 0)
		{
			return "Tất cả phái";
		}
		if (nClasss != null && autoAcceptPartyClass < nClasss.Length && nClasss[autoAcceptPartyClass] != null)
		{
			return nClasss[autoAcceptPartyClass].name;
		}
		return "Phái " + autoAcceptPartyClass;
	}

	private static short getClassIcon(Char c)
	{
		if (c == null || c.nClass == null)
		{
			return -1;
		}
		return Party.getClassIcon(c.nClass.classId);
	}

	public void PaintAuctionBuy(mGraphics g)
	{
		if (!isPaintAuctionBuy)
		{
			return;
		}
		int num = popupW;
		if (GameCanvas.isTouchControlLargeScreen)
		{
			num = popupW / 2 + 20;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.MENUSTANDS[indexMenu], GameCanvas.isTouch || indexTitle == 0);
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, num - 6, indexSize * 5 + 4);
		if (arrItemStands == null)
		{
			GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
			mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
			return;
		}
		ItemStands[] array = arrItemStands;
		xstart = popupX + 5;
		ystart = popupY + 33;
		if (array.Length > 0)
		{
			indexRowMax = array.Length;
			resetTranslate(g);
			scrMain.setStyle(indexRowMax, indexSize, xstart, ystart, num - 3, indexSize * 5, true, 1);
			scrMain.setClip(g, xstart, ystart, num - 3, indexSize * 5 + 2);
			for (int i = 0; i < array.Length; i++)
			{
				ItemStands itemStands = array[i];
				if (itemStands == null || itemStands.item == null || itemStands.item.template == null)
				{
					continue;
				}
				int num2 = (int)(mSystem.getCurrentTimeMillis() / 1000);
				if (i * indexSize >= scrMain.cmy - indexSize && i * indexSize < scrMain.cmy + (indexSize * 5 + 4))
				{
					if (indexSelect == i)
					{
						g.setColor(Paint.COLORLIGHT);
						g.fillRect(xstart + 2, ystart + indexSelect * indexSize + 2, num - 15, indexSize - 4);
						g.setColor(16777215);
						g.drawRect(xstart + 2, ystart + indexSelect * indexSize + 2, num - 15, indexSize - 4);
					}
					else
					{
						g.setColor(Paint.COLORBACKGROUND);
						g.fillRect(xstart + 2, ystart + i * indexSize + 2, num - 15, indexSize - 4);
						g.setColor(13932896);
						g.drawRect(xstart + 2, ystart + i * indexSize + 2, num - 15, indexSize - 4);
					}
					g.setColor(0);
					g.fillRect(xstart + 4, ystart + i * indexSize + 4, indexSize - 1, indexSize - 8);
					g.setColor((indexSelect != i) ? 12281361 : 16777215);
					g.drawRect(xstart + 4, ystart + i * indexSize + 4, indexSize - 1, indexSize - 8);
					if (GameCanvas.gameTick % 6 == 0)
					{
						itemStands.item.indexFrame = (itemStands.item.indexFrame + 1) % 3;
					}
					g.setColor(11403519);
					if (itemStands.item.isNewitem())
					{
						g.drawRect(xstart + 5, ystart + i * indexSize + 5, indexSize - 3, indexSize - 10);
					}
					SmallImage.drawSmallImageNew(g, itemStands.item.template.iconID, xstart + indexSize / 2, ystart + i * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, itemStands.item.indexFrame);
					string standBadge = (itemStands.item.template != null && itemStands.item.template.id == 1460)
						? PhucLoi.ResolveItemSlotBadge(itemStands.item)
						: ((itemStands.item.quantity > 1) ? FormatSlotQuantity(itemStands.item.quantity) : string.Empty);
					if (!string.IsNullOrEmpty(standBadge))
					{
						mFont.number_yellow.drawString(g, standBadge, xstart + indexSize, ystart + i * indexSize + indexSize / 2 + 2, 1);
					}
					int num3 = itemStands.timeEnd - (num2 - itemStands.timeStart);
					mFont.tahoma_7_white.drawString(g, mResources.SELLER + ": " + itemStands.seller, xstart + indexSize + 7, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() - 2, 0);
					mFont.tahoma_7_white.drawString(g, mResources.PRICE + ": " + NinjaUtil.numberToString(string.Empty + itemStands.price) + " " + mResources.XU, xstart + indexSize + 7, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() + 9, 0);
					if (num3 < 60)
					{
						mFont.tahoma_7_blue.drawString(g, mResources.NEAR, xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() - 2, 2);
						mFont.tahoma_7_blue.drawString(g, mResources.DEADLINE, xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() + 9, 2);
					}
					else
					{
						mFont.tahoma_7_green.drawString(g, mResources.REMAIN, xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() - 2, 2);
						mFont.tahoma_7_green.drawString(g, NinjaUtil.getTime(num3), xstart + num - 30, ystart + i * indexSize + indexSize / 2 - mFont.number_yellow.getHeight() + 9, 2);
					}
				}
			}
		}
		else
		{
			indexRowMax = array.Length;
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + num / 2, popupY + 40, mFont.CENTER);
		}
		paintNumCount(g);
	}

	public void paintFriend(mGraphics g)
	{
		if (!isPaintFriend && !isPaintEnemies)
		{
			return;
		}
		string title = ((!isPaintFriend) ? mResources.FRIENDS[1] : mResources.FRIENDS[0]);
		MyVector myVector = ((!isPaintFriend) ? vEnemies : vFriend);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, title, false);
		if (myVector.size() > 0)
		{
			xstart = popupX + 5;
			ystart = popupY + 40;
			int num = 5;
			g.setColor(6425);
			g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * num + 8);
			resetTranslate(g);
			scrMain.setStyle(myVector.size(), indexSize, xstart, ystart, popupW - 3, indexSize * num + 4, true, 1);
			scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * num + 6);
			indexRowMax = myVector.size();
			int num2 = 0;
			for (int i = 0; i < myVector.size(); i++)
			{
				Friend friend = (Friend)myVector.elementAt(i);
				if (isViewClanMemOnline && friend.type != 3)
				{
					continue;
				}
				mFont mFont2 = mFont.tahoma_7_grey;
				if (friend.type == 1 || friend.type == 2)
				{
					mFont2 = mFont.tahoma_7_green;
				}
				else if (friend.type == 3)
				{
					mFont2 = mFont.tahoma_7_white;
				}
				else if (friend.type == 4)
				{
					mFont2 = mFont.tahoma_7_red;
				}
				if (i * indexSize >= scrMain.cmy - indexSize && i * indexSize < scrMain.cmy + (indexSize * 5 + 8))
				{
					if (indexRow == i)
					{
						g.setColor(Paint.COLORLIGHT);
						g.fillRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
						g.setColor(16777215);
						g.drawRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
					}
					else
					{
						g.setColor(Paint.COLORBACKGROUND);
						g.fillRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
						g.setColor(13932896);
						g.drawRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
					}
					if (friend.type == 4)
					{
						if (GameCanvas.gameTick % 10 > 7)
						{
							mFont2.drawString(g, friend.friendName, xstart + 8, ystart + i * indexSize + indexSize / 2 - 6, 0);
						}
						else
						{
							mFont.tahoma_7_yellow.drawString(g, friend.friendName, xstart + 8, ystart + i * indexSize + indexSize / 2 - 6, 0);
						}
						mFont.tahoma_7_blue.drawString(g, mResources.CONFIRM_FRIEND, xstart + popupW - 15, ystart + i * indexSize + indexSize / 2 - 6, 1);
					}
					else
					{
						mFont2.drawString(g, friend.friendName, xstart + 8, ystart + i * indexSize + indexSize / 2 - 6, 0);
					}
				}
				num2++;
			}
			indexRowMax = num2;
			scrMain.setStyle(num2, indexSize, xstart, ystart, popupW - 3, indexSize * num + 4, true, 1);
		}
		else
		{
			mFont.tahoma_7_white.drawString(g, (!isPaintFriend) ? mResources.YOU_KILLED : mResources.NO_FRIEND, popupX + popupW / 2, popupY + 40, mFont.CENTER);
		}
		paintNumCount(g);
	}

	public void paintTask(mGraphics g)
	{
		if (!isPaintTask)
		{
			return;
		}
		indexRowMax = 0;
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.TASK[indexMenu], false);
		xstart = popupX + 10;
		ystart = popupY + 32;
		if (indexMenu == 0)
		{
			bool flag = false;
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 32, popupW, popupH - 40, true, 1);
			scrMain.setClip(g);
			if (Char.getMyChar().taskMaint != null)
			{
				for (int i = 0; i < Char.getMyChar().taskMaint.names.Length; i++)
				{
					mFont.tahoma_7b_white.drawString(g, Char.getMyChar().taskMaint.names[i], xstart, yPaint = ystart, 0);
					indexRowMax++;
				}
				int num = 0;
				string empty = string.Empty;
				for (int j = 0; j < Char.getMyChar().taskMaint.subNames.Length; j++)
				{
					if (Char.getMyChar().taskMaint.subNames[j] != null)
					{
						num = j;
						empty = "- " + Char.getMyChar().taskMaint.subNames[j];
						if (Char.getMyChar().taskMaint.counts[j] != -1)
						{
							if (Char.getMyChar().taskMaint.index == j)
							{
								string text = empty;
								empty = text + " " + Char.getMyChar().taskMaint.count + "/" + Char.getMyChar().taskMaint.counts[j];
								if (Char.getMyChar().taskMaint.count == Char.getMyChar().taskMaint.counts[j])
								{
									mFont.tahoma_7_white.drawString(g, empty, xstart + 5, yPaint += 12, 0);
								}
								else
								{
									mFont mFont2 = mFont.tahoma_7_grey;
									if (!flag)
									{
										flag = true;
										mFont2 = mFont.tahoma_7_yellow;
									}
									mFont2.drawString(g, empty, xstart + 5, yPaint += 12, 0);
								}
							}
							else if (Char.getMyChar().taskMaint.index > j)
							{
								string text = empty;
								empty = text + " " + Char.getMyChar().taskMaint.counts[j] + "/" + Char.getMyChar().taskMaint.counts[j];
								mFont.tahoma_7_white.drawString(g, empty, xstart + 5, yPaint += 12, 0);
							}
							else
							{
								empty = empty + " 0/" + Char.getMyChar().taskMaint.counts[j];
								mFont mFont3 = mFont.tahoma_7_grey;
								if (!flag)
								{
									flag = true;
									mFont3 = mFont.tahoma_7_yellow;
								}
								mFont3.drawString(g, empty, xstart + 5, yPaint += 12, 0);
							}
						}
						else if (Char.getMyChar().taskMaint.index > j)
						{
							mFont.tahoma_7_white.drawString(g, empty, xstart + 5, yPaint += 12, 0);
						}
						else
						{
							mFont mFont4 = mFont.tahoma_7_grey;
							if (!flag)
							{
								flag = true;
								mFont4 = mFont.tahoma_7_yellow;
							}
							mFont4.drawString(g, empty, xstart + 5, yPaint += 12, 0);
						}
						indexRowMax++;
					}
					else if (Char.getMyChar().taskMaint.index <= j)
					{
						empty = "- " + Char.getMyChar().taskMaint.subNames[num];
						mFont mFont5 = mFont.tahoma_7_grey;
						if (!flag)
						{
							flag = true;
							mFont5 = mFont.tahoma_7_yellow;
						}
						mFont5.drawString(g, empty, xstart + 5, yPaint, 0);
					}
				}
				yPaint += 5;
				for (int k = 0; k < Char.getMyChar().taskMaint.details.Length; k++)
				{
					mFont.tahoma_7_white.drawString(g, Char.getMyChar().taskMaint.details[k], xstart, yPaint += 12, 0);
					indexRowMax++;
				}
			}
			else
			{
				sbyte taskMapId = getTaskMapId();
				sbyte taskNpcId = getTaskNpcId();
				string empty2 = string.Empty;
				if (taskMapId == -3 || taskNpcId == -3)
				{
					empty2 = mResources.DES_TASK[3];
				}
				else if (Char.getMyChar().taskMaint == null && Char.getMyChar().ctaskId == 9 && Char.getMyChar().nClass.classId == 0)
				{
					empty2 = mResources.TASK_INPUT_CLASS;
				}
				else
				{
					if (taskNpcId < 0 || taskMapId < 0)
					{
						return;
					}
					empty2 = mResources.DES_TASK[0] + Npc.arrNpcTemplate[taskNpcId].name + mResources.DES_TASK[1] + TileMap.mapNames[taskMapId] + mResources.DES_TASK[2];
				}
				string[] array = mFont.tahoma_7_white.splitFontArray(empty2, 150);
				for (int l = 0; l < array.Length; l++)
				{
					if (l == 0)
					{
						mFont.tahoma_7_white.drawString(g, array[l], xstart + 5, yPaint = ystart, 0);
					}
					else
					{
						mFont.tahoma_7_white.drawString(g, array[l], xstart + 5, yPaint += 12, 0);
					}
					indexRowMax++;
				}
			}
			if (indexTitle == 1 && indexRow >= 0 && indexRowMax > 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, ystart + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 32, popupW, popupH - 44, true, 1);
		}
		else
		{
			if (indexMenu != 1)
			{
				return;
			}
			yPaint = ystart - 12;
			scrMain.setStyle(Char.getMyChar().taskOrders.size(), 12, popupX, popupY + 32, popupW, popupH - 44, true, 1);
			scrMain.setClip(g);
			indexRowMax = 0;
			for (int m = 0; m < Char.getMyChar().taskOrders.size(); m++)
			{
				TaskOrder taskOrder = (TaskOrder)Char.getMyChar().taskOrders.elementAt(m);
				mFont.tahoma_7b_white.drawString(g, taskOrder.name, xstart + 5, yPaint += 12, 0);
				string text2 = string.Empty;
				if (taskOrder.taskId == 0 || taskOrder.taskId == 3)
				{
					text2 = mResources.KILL + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 1)
				{
					text2 = mResources.KILLBOSS + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 2)
				{
					text2 = mResources.GIOITHIEU;
				}
				else if (taskOrder.taskId == 4)
				{
					text2 = mResources.KILLBOSS1 + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 5)
				{
					text2 = mResources.KILLBOSS2 + " " + Mob.arrMobTemplate[taskOrder.killId].name;
				}
				else if (taskOrder.taskId == 6)
				{
					text2 = mResources.KILLBOSS3;
				}
				if (taskOrder.taskId == 6)
				{
					if (taskOrder.count == taskOrder.maxCount)
					{
						mFont.tahoma_7_white.drawString(g, text2, xstart + 5, yPaint += 12, 0);
					}
					else
					{
						mFont.tahoma_7_yellow.drawString(g, text2, xstart + 5, yPaint += 12, 0);
					}
				}
				else if (taskOrder.count == taskOrder.maxCount)
				{
					mFont.tahoma_7_white.drawString(g, text2 + " " + taskOrder.count + "/" + taskOrder.maxCount, xstart + 5, yPaint += 12, 0);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, text2 + " " + taskOrder.count + "/" + taskOrder.maxCount, xstart + 5, yPaint += 12, 0);
				}
				indexRowMax += 3;
				inforW = popupW - 25;
				paintMultiLine(g, mFont.tahoma_7_white, taskOrder.description, xstart + 5, yPaint += 12, 0);
				yPaint += 12;
			}
			if (typeba > 0)
			{
				mFont.tahoma_7_white.drawString(g, mResources.noti_hiddenquest, xstart + 5, yPaint += 12, 0);
				switch (typeba)
				{
				case 1:
					mFont.tahoma_7_white.drawString(g, mResources.noti_aggressivepoint, xstart + 5, yPaint += 12, 0);
					break;
				case 2:
					mFont.tahoma_7_white.drawString(g, mResources.noti_cave, xstart + 5, yPaint += 12, 0);
					break;
				case 3:
					mFont.tahoma_7_white.drawString(g, mResources.noti_huntingwildbeast, xstart + 5, yPaint += 12, 0);
					break;
				case 4:
					mFont.tahoma_7_white.drawString(g, mResources.noti_upgrade, xstart + 5, yPaint += 12, 0);
					break;
				case 5:
					mFont.tahoma_7_white.drawString(g, mResources.noti_dailyquest, xstart + 5, yPaint += 12, 0);
					break;
				case 6:
					mFont.tahoma_7_white.drawString(g, mResources.noti_battlefield, xstart + 5, yPaint += 12, 0);
					break;
				case 7:
					mFont.tahoma_7_white.drawString(g, mResources.noti_sevenbeasts, xstart + 5, yPaint += 12, 0);
					break;
				case 8:
					mFont.tahoma_7_white.drawString(g, mResources.noti_luckycard, xstart + 5, yPaint += 12, 0);
					break;
				}
			}
			if (indexTitle == 1 && indexRow >= 0 && indexRowMax > 0)
			{
				SmallImage.drawSmallImage(g, 942, xstart - 8, ystart + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
			}
			indexRowMax++;
			scrMain.setStyle(indexRowMax, 12, popupX, popupY + 32, popupW, popupH - 44, true, 1);
		}
	}

	public string[] splitMultiLine(mFont f, string str)
	{
		return f.splitFontArray(str, popupW - 20);
	}

	public void paintMultiLine(mGraphics g, mFont f, string[] arr, int x, int y, int align)
	{
		int num = y;
		for (int i = 0; i < arr.Length; i++)
		{
			string text = arr[i];
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					f = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					f = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					f = mFont.tahoma_7_green;
				}
			}
			if (i == 0)
			{
				f.drawString(g, text, x, y, align);
				continue;
			}
			f.drawString(g, text, x, y += 12, align);
			yPaint += 12;
			indexRowMax++;
		}
	}

	public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align)
	{
		int num = ((!GameCanvas.isTouch || GameCanvas.w < 320) ? 10 : 20);
		int num2 = y;
		string[] array = f.splitFontArray(str, inforW - num);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				f.drawString(g, array[i], x, y, align);
				continue;
			}
			f.drawString(g, array[i], x, y += 12, align);
			yPaint += 12;
			indexRowMax++;
		}
	}

	public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align, int width)
	{
		int num = y;
		string[] array = f.splitFontArray(str, width);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				f.drawString(g, array[i], x, y, align);
				continue;
			}
			f.drawString(g, array[i], x, y += 12, align);
			yPaint += 12;
			indexRowMax++;
		}
	}

	public void setFeaturePanelItemInfo(Item item, int x, int y, int w, int h)
	{
		if (itemFocus != item)
		{
			scrInfo.clear();
			indexRow = 0;
		}
		itemFocus = item;
		isPaintItemInfo = item != null;
		featurePanelInfoItem = item != null;
		featureInfoX = x;
		featureInfoY = y;
		featureInfoW = w;
		featureInfoH = h;
	}

	public bool updateFeaturePanelItemInfoKey()
	{
		if (!featurePanelInfoItem || !isPaintItemInfo)
		{
			return false;
		}
		ScrollResult scrollResult = scrInfo.updateKey();
		if (scrollResult.isDowning || scrollResult.isFinish)
		{
			if (indexRow != scrollResult.selected)
			{
				indexRow = scrollResult.selected;
			}
			return true;
		}
		return false;
	}

	public void paintItemInfo(mGraphics g)
	{
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		if (isPaintInfoHelpNotIphone)
		{
			return;
		}
		if (GameCanvas.isTouchControlLargeScreen && !isSmallUI() && (isOpenUI() || isPaintPopup() || isPaintUI()))
		{
			setInfoFrameForLargeScreen();
			paintInforFrame(g);
			resetTranslate(g);
			paintMultiLine(g, mFont.tahoma_7_white, mResources.CHOOSE_ITEM, inforX + inforW / 2, inforY + inforH / 2 - 20, 2);
		}
		if (!isPaintItemInfo || itemFocus == null || itemFocus.template == null)
		{
			return;
		}
		Item item = itemFocus;
		if (isViewNext && !isPaintClan && !itemFocus.isUpMax() && indexMenu == 0)
		{
			item = itemFocus.viewNext(itemFocus.upgrade + 1);
		}
		if (isPaintConvert && indexMenu == 0 && indexTitle == 1 && item.isTypeBody() && item.upgrade == 0 && arrItemConvert[0] != null && arrItemConvert[0].template.type == arrItemConvert[1].template.type && arrItemConvert[1].template.level >= arrItemConvert[0].template.level)
		{
			item = itemFocus.viewNext(arrItemConvert[0].upgrade);
		}
		bool isChatItemInfo = isPaintTinNhan && !isMailItemInfo;
		resetTranslate(g);
		int num;
		if (item.expires != 0  && item.options != null && item.options.size() > 0)
		{
			for (int i = 0; i < item.options.size(); i++)
			{
				ItemOption itemOption = (ItemOption)item.options.elementAt(i);
				num = itemOption.getOptionString().Length * 5;
				if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
				{
					inforW = num;
				}
			}
		}
		num = mFont.tahoma_7b_white.getWidth(item.template.name + ((item.upgrade <= 0) ? string.Empty : (" +" + item.upgrade))) + 20;
		if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
		{
			inforW = num;
		}
		if (inforW > GameCanvas.w - 4)
		{
			inforW = GameCanvas.w - 4;
		}
		if (inforH > GameCanvas.h - 4)
		{
			inforH = GameCanvas.h - 4;
		}
		if (isPaintClan && indexMenu == 0)
		{
			inforW = 160;
			inforH = 110;
			if (inforW > GameCanvas.w - 4)
			{
				inforW = GameCanvas.w - 4;
			}
			if (inforH > GameCanvas.h - 4)
			{
				inforH = GameCanvas.h - 4;
			}
		}
		if (isChatItemInfo)
		{
			inforW = 220;
			inforH = 185;
		}
		// Default: center tooltip.
		inforX = gW / 2 - inforW / 2;
		inforY = gH / 2 - inforH / 2;

		if (isDauGia)
		{
			int ix2 = dauGiaItemRectX;
			int iy2 = dauGiaItemRectY;
			int iw2 = dauGiaItemRectW;
			int ih2 = dauGiaItemRectH;
			if (iw2 <= 0) iw2 = indexSize;
			if (ih2 <= 0) ih2 = indexSize;
			if (ix2 > 0 || iy2 > 0)
			{
				int itemRight2 = ix2 + iw2;
				int itemBottom2 = iy2 + ih2;
				int itemTop2 = iy2;
				int tx2 = itemRight2;
				int ty2 = itemBottom2;
				if (ty2 + inforH > GameCanvas.h - 2)
				{
					tx2 = itemRight2;
					ty2 = itemTop2 - inforH;
				}
				if (tx2 + inforW > GameCanvas.w - 2)
				{
					tx2 = ix2 - inforW;
				}
				if (tx2 < 2) tx2 = 2;
				if (ty2 < 2) ty2 = 2;
				if (ty2 + inforH > GameCanvas.h - 2) ty2 = GameCanvas.h - inforH - 2;
				inforX = tx2;
				inforY = ty2;
			}
		}
		else if (isPaintPhucLoi || isPaintHoatDong)
		{
			int ix3 = phucLoiItemRectX;
			int iy3 = phucLoiItemRectY;
			int iw3 = phucLoiItemRectW;
			int ih3 = phucLoiItemRectH;
			if (iw3 <= 0) iw3 = indexSize;
			if (ih3 <= 0) ih3 = indexSize;
			if (ix3 > 0 || iy3 > 0)
			{
				int itemRight3 = ix3 + iw3;
				int itemBottom3 = iy3 + ih3;
				int itemTop3 = iy3;
				int tx3 = itemRight3;
				int ty3 = itemBottom3;
				if (ty3 + inforH > GameCanvas.h - 2)
				{
					tx3 = itemRight3;
					ty3 = itemTop3 - inforH;
				}
				if (tx3 + inforW > GameCanvas.w - 2)
				{
					tx3 = ix3 - inforW;
				}
				if (tx3 < 2) tx3 = 2;
				if (ty3 < 2) ty3 = 2;
				if (ty3 + inforH > GameCanvas.h - 2) ty3 = GameCanvas.h - inforH - 2;
				inforX = tx3;
				inforY = ty3;
			}
		}
		else if (isMailItemInfo)
		{
			int ix = mailItemRectX;
			int iy = mailItemRectY;
			int iw = mailItemRectW;
			int ih = mailItemRectH;
			if (iw <= 0) iw = indexSize;
			if (ih <= 0) ih = indexSize;
			if (ix > 0 || iy > 0)
			{
				int tx = ix + iw;
				int ty = iy - inforH;

				if (tx + inforW > GameCanvas.w - 2) tx = GameCanvas.w - 2 - inforW;
				if (ty < 2) ty = 2;
				if (tx < 2) tx = 2;
				if (ty + inforH > GameCanvas.h - 2) ty = GameCanvas.h - 2 - inforH;
				inforX = tx;
				inforY = ty;
			}
		}
		else if (isChatItemInfo)
		{
			inforX = gW / 2 - inforW / 2;
			inforY = gH / 2 - inforH / 2;
		}
		else
		{
			setInfoFrameForLargeScreen();
		}

		if (inforX < 2)
		{
			inforX = 2;
		}
		if (inforY < 2)
		{
			inforY = 2;
		}
		if (featurePanelInfoItem)
		{
			inforX = featureInfoX;
			inforY = featureInfoY;
			inforW = featureInfoW;
			inforH = featureInfoH;
		}
		paintInforFrame(g);
		if (isPaintClan && indexMenu == 0 && item.template.id == 0)
		{
			int num2 = indexSelect;
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= mResources.CLAN_ITEM.Length)
			{
				num2 = mResources.CLAN_ITEM.Length - 1;
			}
			bool flag4 = Char.clan != null && num2 <= Char.clan.itemLevel - 1;
			string[] array = flag4 ? mResources.CLAN_ITEM2[num2] : mResources.CLAN_ITEM[num2];
			mFont mFont3 = flag4 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
			yPaint = inforY - 9;
			indexRowMax = array.Length;
			scrInfo.setClip(g, inforX, inforY + 2, inforW, inforH - 2);
			for (int j = 0; j < array.Length; j++)
			{
				mFont3.drawString(g, array[j], inforX + 8, yPaint += 12, mFont.LEFT);
			}
			scrInfo.setStyle(indexRowMax, 12, inforX, inforY + 2, inforW, inforH - 4, true, 1);
			return;
		}
		scrInfo.setClip(g, inforX, inforY + 2, inforW, inforH - 2);

		indexRowMax = 3;
		yPaint = inforY + 3;
		mFont mFont2 = mFont.tahoma_7b_white;
		if (item.isTypeMounts())
		{
			if (item.sys >= 1 && item.sys < 4)
			{
				mFont2 = mFont.tahoma_7b_blue;
			}
			else if (item.sys >= 4 && item.sys < 8)
			{
				mFont2 = mFont.tahoma_7b_green;
			}
			else if (item.sys >= 8 && item.sys < 12)
			{
				mFont2 = mFont.tahoma_7b_yellow;
			}
			else if (item.sys >= 12 && item.sys < 15)
			{
				mFont2 = mFont.tahoma_7b_purple;
			}
			else if (item.sys >= 15)
			{
				mFont2 = mFont.tahoma_7b_red;
			}
		}
		if (item.upgrade >= 1 && item.upgrade < 4)
		{
			mFont2 = mFont.tahoma_7b_blue;
		}
		else if (item.upgrade >= 4 && item.upgrade < 8)
		{
			mFont2 = mFont.tahoma_7b_green;
		}
		else if (item.upgrade >= 8 && item.upgrade < 12)
		{
			mFont2 = mFont.tahoma_7b_yellow;
		}
		else if (item.upgrade >= 12 && item.upgrade < 15)
		{
			mFont2 = mFont.tahoma_7b_purple;
		}
		else if (item.upgrade >= 15)
		{
			mFont2 = mFont.tahoma_7b_red;
		}
		if (item.img != null)
		{
			g.drawRegion(item.img, 0, 0, mGraphics.getImageWidth(item.img), mGraphics.getImageHeight(item.img), 0, inforX + inforW / 2, yPaint + inforH - 10, mGraphics.BOTTOM | mGraphics.HCENTER);
		}
		isChop = (GameCanvas.gameTick / 5 % 2 == 0);
		string nameToPaint = (item.isTypeMounts()) ? (item.template.name + " + " + (item.sys + 1)) : (item.template.name + ((item.upgrade <= 0) ? string.Empty : (" +" + item.upgrade)));
		mFont fontToPaint = mFont2;
		if (item.upgrade >= 15 && !isChop && !item.isTypeMounts())
		{
			fontToPaint = mFont.tahoma_7b_white;
		}
		paintMultiLine(g, fontToPaint, nameToPaint, inforX + 8, yPaint, mFont.LEFT);
		if (item.isTypeBody())
		{
			yPaint += 12;
			indexRowMax++;
			int num2 = item.upgrade / 2 + 1;
			if (item.upgrade == 0)
			{
				for (int k = 0; k < num2; k++)
				{
					SmallImage.drawSmallImage(g, 633, inforX + 12 + k * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 1 && item.upgrade < 4)
			{
				for (int l = 0; l < num2; l++)
				{
					SmallImage.drawSmallImage(g, 625, inforX + 12 + l * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
				if (item.upgrade == 3)
				{
					SmallImage.drawSmallImage(g, 635, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 4 && item.upgrade < 8)
			{
				for (int m = 0; m < num2; m++)
				{
					SmallImage.drawSmallImage(g, 626, inforX + 12 + m * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
				if (item.upgrade % 2 != 0)
				{
					SmallImage.drawSmallImage(g, 636, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 8 && item.upgrade < 12)
			{
				for (int n = 0; n < num2; n++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 627, inforX + 12 + n * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 628, inforX + 12 + n * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 637, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 638, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			else if (item.upgrade >= 12 && item.upgrade < 15)
			{
				for (int num3 = 0; num3 < num2; num3++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 629, inforX + 12 + num3 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 630, inforX + 12 + num3 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 639, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 640, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			else
			{
				for (int num4 = 0; num4 < num2; num4++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 631, inforX + 12 + num4 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 632, inforX + 12 + num4 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 641, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 642, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
		}
		else if (item.isTypeMounts())
		{
			yPaint += 12;
			int num5 = item.sys + 1;
			for (int num6 = 0; num6 < num5; num6++)
			{
				SmallImage.drawSmallImage(g, 633, inforX + 12 + num6 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
			}
		}
		mFont.tahoma_7_white.drawString(g, item.getLockString(), inforX + 8, yPaint += 12, mFont.LEFT);
		if (item.isTypeBody())
		{
			string upgradeString = item.getUpgradeString();
			if (upgradeString != null)
			{
				paintMultiLine(g, mFont.tahoma_7_white, upgradeString, inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (item.template.gender == 0 || item.template.gender == 1)
		{
			if (item.template.gender == Char.getMyChar().cgender)
			{
				mFont.tahoma_7_white.drawString(g, mResources.GENDER[item.template.gender], inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.GENDER[item.template.gender], inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (Char.getMyChar().clevel != -1)
		{
			if (Char.getMyChar().clevel >= item.template.level)
			{
				paintMultiLine(g, mFont.tahoma_7_white, mResources.LEVELNEED + " " + item.template.level, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				paintMultiLine(g, mFont.tahoma_7_red, mResources.LEVELNEED + " " + item.template.level, inforX + 8, yPaint += 12, mFont.LEFT);
			}
		}
		if ((item.template.id >= 40 && item.template.id <= 48) || item.template.id == 311 || item.template.id == 375 || item.template.id == 397 || item.template.id == 552 || item.template.id == 558)
		{
			int num7 = 1;
			if (Char.getMyChar().nClass.classId == num7)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num7].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num7].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 49 && item.template.id <= 57) || item.template.id == 312 || item.template.id == 376 || item.template.id == 398 || item.template.id == 553 || item.template.id == 559)
		{
			int num8 = 2;
			if (Char.getMyChar().nClass.classId == num8)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num8].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num8].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 58 && item.template.id <= 66) || item.template.id == 313 || item.template.id == 377 || item.template.id == 399 || item.template.id == 554 || item.template.id == 560)
		{
			int num9 = 3;
			if (Char.getMyChar().nClass.classId == num9)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num9].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num9].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 67 && item.template.id <= 75) || item.template.id == 314 || item.template.id == 378 || item.template.id == 400 || item.template.id == 555 || item.template.id == 561)
		{
			int num10 = 4;
			if (Char.getMyChar().nClass.classId == num10)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num10].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num10].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 76 && item.template.id <= 84) || item.template.id == 315 || item.template.id == 379 || item.template.id == 401 || item.template.id == 556 || item.template.id == 562)
		{
			int num11 = 5;
			if (Char.getMyChar().nClass.classId == num11)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num11].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num11].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 85 && item.template.id <= 93) || item.template.id == 316 || item.template.id == 380 || item.template.id == 402 || item.template.id == 557 || item.template.id == 563)
		{
			int num12 = 6;
			if (Char.getMyChar().nClass.classId == num12)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num12].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num12].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (!item.isTypeMounts())
		{
			if (item.template.id == 420)
			{
				if (Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[1], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[1], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.template.id == 421)
			{
				if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[2], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[2], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.template.id == 422)
			{
				if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[3], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[3], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
		}
		if (item.quantity > 1)
		{
			string qtyText = "Số lượng: " + NinjaUtil.numberToString(string.Empty + item.quantity);
			num = mFont.tahoma_7_yellow.getWidth(qtyText) + 12;
			if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
			{
				inforW = num;
			}
			mFont.tahoma_7_yellow.drawString(g, qtyText, inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.expires > 0)
		{
			if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop() || item.isTypeUIClan() || isDauGia || isPaintPhucLoi || isPaintHoatDong)
			{
				num = mFont.tahoma_7.getWidth(mResources.EXPIRES + ": " + item.getExpiresShopString()) + 10;
				if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
				{
					inforW = num;
				}
				paintMultiLine(g, mFont.tahoma_7_yellow, mResources.EXPIRES + ": " + item.getExpiresShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				num = mFont.tahoma_7.getWidth(mResources.EXPIRES + ": " + item.getExpiresString()) + 10;
				if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
				{
					inforW = num;
				}
				paintMultiLine(g, mFont.tahoma_7_yellow, mResources.EXPIRES + ": " + item.getExpiresString(), inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (!item.template.description.Equals(string.Empty))
		{
			paintMultiLine(g, mFont.tahoma_7_white, item.template.description, inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.isTypeUIMe() || item.typeUI == 37 )
		{
			mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_LOCK_SALE, NinjaUtil.numberToString(string.Empty + item.saleCoinLock)), inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		else if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop())
		{
			if (item.buyCoin > 0)
			{
				if (item.isTypeUIClanShop())
				{
					num = mFont.tahoma_7.getWidth(mResources.replace(mResources.COIN_BUY_CLAN, NinjaUtil.numberToString(string.Empty + item.buyCoin))) + 10;
					if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
					{
						inforW = num;
					}
					mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_BUY_CLAN, NinjaUtil.numberToString(string.Empty + item.buyCoin)), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_BUY, NinjaUtil.numberToString(string.Empty + item.buyCoin)), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.buyCoinLock > 0)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_LOCK_BUY, NinjaUtil.numberToString(string.Empty + item.buyCoinLock)), inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
			else if (item.buyGold > 0)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLD_BUY, NinjaUtil.numberToString(string.Empty + item.buyGold)), inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (item.isTypeBody() && item.sys != 0)
		{
			mFont.tahoma_7_blue1.drawString(g, mResources.SYSITEM[item.sys], inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.expires != 0 && item.options != null && item.options.size() > 0)
		{
			bool flag = false;
			bool flag2 = false;
			for (int num13 = 0; num13 < item.options.size(); num13++)
			{
				ItemOption itemOption2 = (ItemOption)item.options.elementAt(num13);
				if (!flag && itemOption2.optionTemplate.type == 2)
				{
					flag = true;
					string text = mResources.LINE[0] + ": ";
					if (item.template.type == 1)
					{
						string text2 = text;
						text = text2 + mResources.BODY[item.template.type] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 0)
					{
						string text2 = text;
						text = text2 + mResources.BODY[6] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[5] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 6)
					{
						string text2 = text;
						text = text2 + mResources.BODY[0] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[5] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 5)
					{
						string text2 = text;
						text = text2 + mResources.BODY[0] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[6] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 2)
					{
						string text2 = text;
						text = text2 + mResources.BODY[8] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[7] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 8)
					{
						string text2 = text;
						text = text2 + mResources.BODY[2] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[7] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 7)
					{
						string text2 = text;
						text = text2 + mResources.BODY[2] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[8] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 4)
					{
						string text2 = text;
						text = text2 + mResources.BODY[3] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[9] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 3)
					{
						string text2 = text;
						text = text2 + mResources.BODY[4] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[9] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 9)
					{
						string text2 = text;
						text = text2 + mResources.BODY[4] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[3] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					num = mFont.tahoma_7_white.getWidth(text) + 15;
					if (num > inforW && !GameCanvas.isTouchControlLargeScreen)
					{
						inforW = num;
					}
					paintMultiLine(g, mFont.tahoma_7_white, text, inforX + 8, yPaint += 12, mFont.LEFT);
					indexRowMax++;
				}
				if (!flag2 && itemOption2.optionTemplate.type > 2 && itemOption2.optionTemplate.type < 8)
				{
					flag2 = true;
					mFont.tahoma_7_white.drawString(g, mResources.LINE[1], inforX + 8, yPaint += 12, mFont.LEFT);
					indexRowMax++;
				}
				if (itemOption2.optionTemplate.id == 65)
				{
					paintMultiLine(g, mFont.tahoma_7_blue, (item.template.id != 485) ? itemOption2.getOptionString() : NinjaUtil.replace(itemOption2.getOptionString(), mResources.EXP, mResources.MACHINE), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.id == 66)
				{
					paintMultiLine(g, mFont.tahoma_7_blue1, (item.template.id != 485) ? itemOption2.getOptionString() : NinjaUtil.replace(itemOption2.getOptionString(), mResources.VITALITY, mResources.POWER), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 0)
				{
					paintMultiLine(g, mFont.tahoma_7_blue1, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 1)
				{
					paintMultiLine(g, mFont.tahoma_7_green, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 8)
				{
					if (itemOption2.optionTemplate.id == 85)
					{
						paintMultiLine(g, mFont.tahoma_7_yellow, (!item.isTypeUIShopView()) ? itemOption2.getOptionShopString1() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
					}
					else
					{
						paintMultiLine(g, mFont.tahoma_7b_blue, (!item.isTypeUIShopView()) ? itemOption2.getOptionShopString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
					}
				}
				else if ((itemOption2.optionTemplate.type == 2 && item.typeUI == 5 && itemOption2.active == 1) || (itemOption2.optionTemplate.type == 3 && item.upgrade >= 4) || (itemOption2.optionTemplate.type == 4 && item.upgrade >= 8) || (itemOption2.optionTemplate.type == 5 && item.upgrade >= 12) || (itemOption2.optionTemplate.type == 6 && item.upgrade >= 14) || (itemOption2.optionTemplate.type == 7 && item.upgrade >= 16))
				{
					paintMultiLine(g, mFont.tahoma_7_green, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.id >= 106 && itemOption2.optionTemplate.id <= 112)
				{
					paintMultiLine(g, mFont.tahoma_7_blue, itemOption2.optionTemplate.name + " [" + itemOption2.param + "]", inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					paintMultiLine(g, mFont.tahoma_7_grey, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
		}
		if (isPaintLuckySpin)
		{
			if (item.template.id == 12)
			{
				mFont.tahoma_7_red.drawString(g, NinjaUtil.numberToString(yenValue[indexSelect]) + " " + mResources.YEN, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			if (item.template.type >= 0 && item.template.type <= 9)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.MAX_OPTIONS, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (indexRow >= 0 && (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.w < 320)))
		{
			SmallImage.drawSmallImage(g, 942, inforX + 1, inforY + 5 + indexRow * 12, 0, StaticObj.TOP_LEFT);
		}
		scrInfo.setStyle(indexRowMax, 12, inforX, inforY + 2, inforW, inforH - 4, true, 1);
	}

	private void paintInforFrame(mGraphics g)
	{
		int num = 0;
		if ((indexMenu == 4 && !isPaintAuctionBuy) || indexMenu == 5 || indexMenu == 6)
		{
			num = 0;
		}
		if (isPaintSplit && indexMenu == 0)
		{
			num = -2;
		}
		resetTranslate(g);
		Paint.paintSubFrame(g, inforX - 1, inforY - 1, inforW + 2, inforH + 2 - num, 6);
	}

	private void setInfoFrameForLargeScreen()
	{
		if (!GameCanvas.isTouchControlLargeScreen || (isPaintClan && indexMenu == 0))
		{
			return;
		}
		inforX = popupX + 178;
		inforW = popupW - 184;
		inforY = popupY + 34;
		inforH = System.Math.Max(138, popupH - 64);
		if (isPaintTrade && indexMenu == 0)
		{
			inforX = popupX + 6 + 3 * indexSize;
			inforW = popupW - (11 + 6 * indexSize);
		}
		if (isPaintInfoMe)
		{
			if (indexMenu == 4)
			{
				int num = indexSize - 2;
				int stepY = num + 3;
				int frameH_kb = popupH - 40;
				int totalItemsH_kb = 5 * stepY + num;
				int verticalMargin_kb = (frameH_kb - totalItemsH_kb) / 2;
				int rightColX = popupX + 2 * verticalMargin_kb + 6 * (num + 3) - 2;
				inforX = rightColX + 6;
				inforY = popupY + 36;
				inforW = popupX + popupW - inforX - 7;
				inforH = 4 * stepY + num - 1;
				
			}
			else if (indexMenu == 5 || indexMenu == 6)
			{
				inforH = popupH - 39;
			}
		}
	}

	public void setLCR()
	{
		center = null;
		if (indexTitle == 0 && (indexMenu == 1 || indexMenu == 3 || indexMenu == 4))
		{
			left = null;
			if (indexMenu == 1 && indexTiemNang >= 1)
			{
				left = new Command(mResources.UPPOINT, 11084);
			}
			return;
		}
		switch (indexMenu)
		{
		case 0:
		{
			if (indexTitle != 1)
			{
				break;
			}
			Item item = getItemFocus(3);
			if (item != null)
			{
				left = cmdBagSelectItem;
				if ((GameCanvas.isTouch && GameCanvas.w < 320) || !GameCanvas.isTouch)
				{
					center = cmdBagViewItemInfo;
				}
			}
			else
			{
				isPaintItemInfo = false;
				left = cmdBagSortItem;
			}
			break;
		}
		case 1:
		{
			if (indexTitle != 1)
			{
				if (indexTiemNang >= 1)
				{
					left = new Command(mResources.UPPOINT, 11084);
				}
				break;
			}
			left = null;
			if (indexSelect < 0)
			{
				if (indexTiemNang >= 1)
				{
					left = new Command(mResources.UPPOINT, 11084);
				}
				break;
			}
			SkillTemplate skillTemplate3 = Char.getMyChar().nClass.skillTemplates[indexSelect];
			Skill skill3 = Char.getMyChar().getSkill(skillTemplate3);
			if (skill3 != null)
			{
				if (skill3.point < skillTemplate3.maxPoint)
				{
					left = new Command(mResources.UPPOINT, 14001);
				}
				if (skill3.template.type == 1 || skill3.template.type == 4 || skill3.template.type == 2 || skill3.template.type == 3)
				{
					center = new Command(mResources.SHORCUT, 11081, skillTemplate3);
				}
				else
				{
					center = null;
				}
			}
			break;
		}
		case 2:
			if (indexTitle >= 1)
			{
				left = new Command(mResources.UPPOINT, 11084);
				center = new Command(string.Empty, 11084);
			}
			break;
		case 3:
			left = null;
			// center = new Command(mResources.CHANGE, 110854);
			break;
		case 4:
		{
			if (indexTitle != 1)
			{
				break;
			}
			left = null;
			Item item2 = getItemFocus(5);
			if (item2 != null)
			{
				if (currentCharViewInfo.charID == Char.getMyChar().charID)
				{
					left = new Command(mResources.SELECT, 11082);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(5, item2);
					}
					else
					{
						center = new Command(mResources.VIEW, 11083);
					}
				}
				else if (GameCanvas.isTouchControlLargeScreen)
				{
					updateItemInfo(5, item2);
				}
				else
				{
					center = new Command(mResources.VIEW, 11083);
				}
			}
			else
			{
				isPaintItemInfo = false;
				if (!GameCanvas.isTouch && indextabTrangbi > 0)
				{
					left = new Command(mResources.tbi1, 2003);
				}
			}
			break;
		}
		case 5:
			left = null;
			if (indexTitle == 1 && indexSelect >= 0 && currentCharViewInfo.arrItemMounts[indexSelect] != null)
			{
				if (Char.getMyChar().charID == currentCharViewInfo.charID)
				{
					left = new Command(mResources.MOVEOUT, 1516);
				}
				center = new Command((!GameCanvas.isTouchControlLargeScreen) ? mResources.VIEW : string.Empty, 1515);
			}
			break;
		case 6:
		{
			if (indexBijuuMenu == 0)
			{
				left = null;
				if (indexTitle == 1 && indexSelect >= 0 && currentCharViewInfo.arrItemViThu[indexSelect] != null)
				{
					if (Char.getMyChar().charID == currentCharViewInfo.charID)
					{
						left = new Command(mResources.MOVEOUT, 508);
					}
					center = new Command((!GameCanvas.isTouchControlLargeScreen) ? mResources.VIEW : string.Empty, 503);
				}
				break;
			}
			if (indexBijuuMenu == 1)
			{
				if (indexTitle >= 1)
				{
					left = new Command(mResources.UPPOINT, 504);
				}
				break;
			}
			if (indexTitle == 1)
			{
				left = null;
				if (indexSelect >= 0)
				{
					SkillTemplate skillTemplate = Char.getMyChar().nClass.skillTemplates[indexSelect];
					Skill skill = Char.getMyChar().getSkill(skillTemplate);
					if (skill != null)
					{
						if (skill.point < skillTemplate.maxPoint)
						{
							left = new Command(mResources.UPPOINT, 14001);
						}
						if (skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3)
						{
							center = new Command(mResources.SHORCUT, 11081, skillTemplate);
						}
						else
						{
							center = null;
						}
					}
				}
			}
			if (indexTitle != 1)
			{
				break;
			}
			left = null;
			if (indexSelect < 0)
			{
				break;
			}
			SkillTemplate skillTemplate2 = Char.getMyChar().nClass.skillTemplates[indexSelect];
			Skill skill2 = Char.getMyChar().getSkill(skillTemplate2);
			if (skill2 != null)
			{
				if (skill2.point < skillTemplate2.maxPoint)
				{
					left = new Command(mResources.UPPOINT, 505);
				}
				center = null;
			}
			break;
		}
		}
		if (indexMenu == 6)
		{
			right = cmdCloseAll;
		}
		else if (currentCharViewInfo.charID == Char.getMyChar().charID)
		{
			right = new Command(mResources.BACK, 11086);
		}
		else
		{
			right = cmdCloseAll;
		}
	}

	public void doOpenUI(int typeUI)
	{
		bool preserveBoxFocus = (typeUI == 4 && isPaintBox);
		int savedBoxSelect = indexSelect;
		if (typeUI != 4)
		{
			svTitle = string.Empty;
			svAction = string.Empty;
		}
		resetButton();
		if (preserveBoxFocus && savedBoxSelect >= 0)
		{
			indexSelect = savedBoxSelect;
		}
		indexTitle = 0;
		right = cmdCloseAll;
		switch (typeUI)
		{
		case 52:
			isPaintStore = true;
			indexMenu = 52;
			if (arrItemFashion == null)
			{
				Service.gI().requestItem(32);
			}
			break;
		case 40:
			isPaintAuto = true;
			indexTitle = 1;
			_autoTabIndex = 0;
			indexRow = 0;
			scrMain.clear();
			right = null;
			updateCommandForUI();
			setPopupSize(FRAME_XL_W, FRAME_XL_H);
			break;
		case 38:
			arrItemSprin = null;
			isPaintLuckySpin = true;
			indexTitle = 1;
			updateCommandForUI();
			break;
		case 14:
			isPaintStore = true;
			indexMenu = 0;
			if (arrItemStore == null)
			{
				Service.gI().requestItem(14);
			}
			break;
		case 35:
			isPaintEliteShop = true;
			indexMenu = 0;
			if (arrItemElites == null)
			{
				Service.gI().requestItem(35);
			}
			break;
		case 15:
			isPaintStore = true;
			indexMenu = 1;
			if (arrItemBook == null)
			{
				Service.gI().requestItem(15);
			}
			break;
		case 32:
			isPaintStore = true;
			indexMenu = 2;
			if (arrItemFashion == null)
			{
				Service.gI().requestItem(32);
			}
			break;
		case 34:
			isPaintStore = true;
			indexMenu = 3;
			if (arrItemClanShop == null)
			{
				Service.gI().requestItem(34);
			}
			break;
		case 2:
			indexMenu = 0;
			isPaintWeapon = true;
			if (arrItemWeapon == null)
			{
				Service.gI().requestItem(2);
			}
			break;
		case 20:
			indexMenu = 0;
			isPaintNonNam = true;
			if (arrItemNonNam == null)
			{
				Service.gI().requestItem(20);
			}
			break;
		case 21:
			indexMenu = 0;
			isPaintNonNu = true;
			if (arrItemNonNu == null)
			{
				Service.gI().requestItem(21);
			}
			break;
		case 22:
			indexMenu = 0;
			isPaintAoNam = true;
			if (arrItemAoNam == null)
			{
				Service.gI().requestItem(22);
			}
			break;
		case 23:
			indexMenu = 0;
			isPaintAoNu = true;
			if (arrItemAoNu == null)
			{
				Service.gI().requestItem(23);
			}
			break;
		case 24:
			indexMenu = 0;
			isPaintGangTayNam = true;
			if (arrItemGangTayNam == null)
			{
				Service.gI().requestItem(24);
			}
			break;
		case 25:
			indexMenu = 0;
			isPaintGangTayNu = true;
			if (arrItemGangTayNu == null)
			{
				Service.gI().requestItem(25);
			}
			break;
		case 26:
			indexMenu = 0;
			isPaintQuanNam = true;
			if (arrItemQuanNam == null)
			{
				Service.gI().requestItem(26);
			}
			break;
		case 27:
			indexMenu = 0;
			isPaintQuanNu = true;
			if (arrItemQuanNu == null)
			{
				Service.gI().requestItem(27);
			}
			break;
		case 28:
			indexMenu = 0;
			isPaintGiayNam = true;
			if (arrItemGiayNam == null)
			{
				Service.gI().requestItem(28);
			}
			break;
		case 29:
			indexMenu = 0;
			isPaintGiayNu = true;
			if (arrItemGiayNu == null)
			{
				Service.gI().requestItem(29);
			}
			break;
		case 16:
			indexMenu = 0;
			isPaintLien = true;
			if (arrItemLien == null)
			{
				Service.gI().requestItem(16);
			}
			break;
		case 17:
			indexMenu = 0;
			isPaintNhan = true;
			if (arrItemNhan == null)
			{
				Service.gI().requestItem(17);
			}
			break;
		case 18:
			indexMenu = 0;
			isPaintNgocBoi = true;
			if (arrItemNgocBoi == null)
			{
				Service.gI().requestItem(18);
			}
			break;
		case 19:
			indexMenu = 0;
			isPaintPhu = true;
			if (arrItemPhu == null)
			{
				Service.gI().requestItem(19);
			}
			break;
		case 6:
			indexMenu = 0;
			isPaintStack = true;
			if (arrItemStack == null)
			{
				Service.gI().requestItem(6);
			}
			break;
		case 7:
			indexMenu = 0;
			isPaintStackLock = true;
			if (arrItemStackLock == null)
			{
				Service.gI().requestItem(7);
			}
			break;
		case 8:
			indexMenu = 0;
			isPaintGrocery = true;
			if (arrItemGrocery == null)
			{
				Service.gI().requestItem(8);
			}
			break;
		case 9:
			indexMenu = 0;
			isPaintGroceryLock = true;
			if (arrItemGroceryLock == null)
			{
				Service.gI().requestItem(9);
			}
			break;
		case 4:
			indexMenu = 0;
			isPaintBox = true;
			if (Char.getMyChar().arrItemBox == null)
			{
				Service.gI().requestItem(4);
			}
			break;
		case 10:
			indexMenu = 0;
			isPaintUpGrade = true;
			arrItemUpGrade = new Item[18];
			break;
		case 36:
			indexMenu = 0;
			openItemSaleUI();
			break;
		case 37:
			isPaintAuctionBuy = true;
			updateCommandForUI();
			break;
		case 33:
			indexMenu = 0;
			isPaintConvert = true;
			arrItemConvert = new Item[3];
			break;
		case 31:
			indexMenu = 0;
			isPaintUpGrade = true;
			isPaintUpGradeGold = true;
			arrItemUpGrade = new Item[18];
			break;
		case 11:
			indexMenu = 0;
			isPaintUpPearl = true;
			isTypeXu = true;
			arrItemUpPeal = new Item[24];
			break;
		case 12:
			indexMenu = 0;
			isPaintUpPearl = true;
			isTypeXu = false;
			arrItemUpPeal = new Item[24];
			break;
		case 13:
			indexMenu = 0;
			setPopupSize(FRAME_L_W, FRAME_L_H);
			isPaintSplit = true;
			arrItemSplit = new Item[24];
			break;
		case 43:
			indexMenu = 0;
			isPaintLuyenThach = true;
			arrItemUpPeal = new Item[24];
			break;
		case 44:
			indexMenu = 0;
			isPaintTinhluyen = true;
			arrItemSplit = new Item[24];
			break;
		case 45:
			indexMenu = 0;
			isPaintDichChuyen = true;
			arrItemSplit = new Item[24];
			break;
		case 46:
			indexMenu = 0;
			isPaintLuyenNgoc = true;
			arrItemSplit = new Item[24];
			break;
		case 47:
			indexMenu = 0;
			isPaintKhamNgoc = true;
			arrItemUpGrade = new Item[18];
			break;
		case 48:
			indexMenu = 0;
			isPaintGiaoDo = true;
			arrItemSplit = new Item[18];
			break;
		case 49:
			indexMenu = 0;
			openGotNgocUI();
			break;
		case 50:
			indexMenu = 0;
			openThaoNgocUI();
			break;
		}
		if (!isPaintAuto)
		{
			setPopupSize(FRAME_L_W, FRAME_L_H);
		}
	}

	private void openItemSaleUI()
	{
		isPaintAuctionSale = true;
		itemSell = null;
		tfText = new TField();
		tfText.setMaxTextLenght(15);
		tfText.setIputType(TField.INPUT_TYPE_NUMERIC);
		tfText.width = 100;
		int num = ((!Main.isPC) ? (130 - indexSize) : 130);
		tfText.height = mScreen.ITEM_HEIGHT + 2;
	}

	public static Char findCharInMap(int charId)
	{
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj.charID == charId)
			{
				return obj;
			}
		}
		return null;
	}

	public static Char findCharInMap(string name)
	{
		if (name == null)
		{
			return null;
		}
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj != null && obj.cName != null && obj.cName.Equals(name))
			{
				return obj;
			}
		}
		return null;
	}


	public static BuNhin findBuNhinInMap(int index)
	{
		if (vBuNhin.size() > 0)
		{
			return (BuNhin)vBuNhin.elementAt(index);
		}
		return null;
	}

	public void onChatFromMe(string text, string to)
	{
		MainFuctions.Chat(text);
        if (text.StartsWith("gt "))
        {
            int gtIdx;
            if (int.TryParse(text.Substring(3).Trim(), out gtIdx) && gtIdx >= 0 && gtIdx < vCharInMap.size())
            {
                Char @char = (Char)vCharInMap.elementAt(gtIdx);
                if (@char != null)
                {
                    Handle.Paint("Goto: " + @char.cName);
                    if (Math.abs(Char.getMyChar().cx - @char.cx) > 22 || Math.abs(Char.getMyChar().cy - @char.cy) > 22)
                    {
                        Char.Move(@char.cx, @char.cy);
                        Char.getMyChar().charFocus = @char;
                    }
                }
            }
            text = string.Empty;
        }
		if (text.Equals("angiaodien"))
		{
			hideInterface = !hideInterface;
		}
		if ((!isPaintTinNhan || GameCanvas.isTouch) && !Main.isPC)
		{
			ChatTextField.gI().isShow = false;
		}
		if (text.Equals(string.Empty))
		{
			return;
		}
		sbyte chatItemSource;
		int chatItemIndex;
		bool hasChatItem = TinNhan.TryTakePendingChatItemRef(text, out chatItemSource, out chatItemIndex);
		if (to.Equals(mResources.PUBLICCHAT[0]))
        {
            if (IsLocalAkCommand(text))
            {
                StopTabFarmNow();
                isTudanh = !isTudanh;
                akNextCheckMs = 0;
                ChatPopup.addChatPopupMultiLine("[NSO] Tự Đánh: " + (isTudanh ? "Bật" : "Tắt"), 1000, Char.getMyChar());
                return;
            }
            if (TanSatLocal.Handle.ParseChat(text, out bool farmStop, out int farmTemplate, out string farmFeedback))
            {
                StopTabFarmNow();
                Handle.Abort();
                AutoLatHinh.Stop();
                auto = 0;
                lockAutoMove = false;
                isTudanh = false;
                if (!farmStop && !wFarm.Start(farmTemplate)) farmFeedback = "Chưa sẵn sàng Tàn Sát";
                ChatPopup.addChatPopupMultiLine("[NSO] " + farmFeedback, 1000, Char.getMyChar());
                return;
            }
            if (!Handle.ChatMod(text))
            {
                Service.gI().chat(text, hasChatItem, chatItemSource, chatItemIndex);
            }
            //Service.gI().chat(text);
        }
		else if (to.Equals(mResources.PARTYCHAT[0]))
		{
			if (vParty.size() == 0)
			{
				ChatManager.gI().getCurrentChatTab().addInfo(mResources.NOT_IN_PARTY);
			}
			else
			{
				Service.gI().chatParty(text, hasChatItem, chatItemSource, chatItemIndex);
			}
		}
		else if (to.Equals(mResources.GLOBALCHAT[0]))
		{
			Service.gI().chatGlobal(text, hasChatItem, chatItemSource, chatItemIndex);
		}
		else if (to.Equals(mResources.CLANCHAT[0]))
		{
			if (Char.getMyChar().cClanName.Equals(string.Empty))
			{
				ChatManager.gI().getCurrentChatTab().addInfo(mResources.NOT_IN_CLAN);
			}
			else
			{
				Service.gI().chatClan(text, hasChatItem, chatItemSource, chatItemIndex);
			}
		}
		else
		{
			ChatManager.gI().addChat(to, Char.getMyChar().cName, text, hasChatItem ? TinNhan.GetChatItemPreview(chatItemSource, chatItemIndex) : null);
			Service.gI().chatPrivate(to, text, hasChatItem, chatItemSource, chatItemIndex);
		}
	}

	public void onCancelChat()
	{
		if (!Main.isPC)
		{
			if (isPaintTinNhan)
			{
				doCloseAlert();
				ChatTextField.gI().center = null;
			}
		}
		else if (isPaintTinNhan)
		{
			ChatTextField.gI().center = null;
		}
	}

	public void openWeb(string strLeft, string strRight, string url, string title, string str)
	{
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;

		setPopupSize(FRAME_S_W, FRAME_S_H);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
		center = null;
		left = new Command(strLeft, 11068, url);
		right = new Command(strRight, 11069);
	}

	public void sendSms(string strLeft, string strRight, short port, string syntax, string title, string str)
	{
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;

		setPopupSize(FRAME_S_W, FRAME_S_H);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
		center = null;
		MyVector myVector = new MyVector();
		myVector.addElement(port + string.Empty);
		myVector.addElement(syntax);
		left = new Command(strLeft, 11074);
		right = new Command(strRight, 11075);
	}

	public void indexPointer(int x, int y, int numCols, int numRows, int title)
	{
		if (!isPaintUpPearl && !isPaintLuyenThach && !isPaintTinhluyen && !isPaintDichChuyen && !isPaintSplit && !isPaintTrade && !isPaintUpGrade && !isPaintConvert && !isPaintAuctionSale && !isPaintLuyenNgoc && !isPaintKhamNgoc && !isPaintGotNgoc && !isPaintThaoNgoc)
		{
			return;
		}
		int w = numCols * indexSize;
		int h = numRows * indexSize;
		scrMain.clear();
		if (!GameCanvas.isPointerHoldIn(x, y, w, h))
		{
			return;
		}
		indexTitle = title;
		if (!GameCanvas.isPointerClick)
		{
			return;
		}
		trans = false;
		int num = (GameCanvas.pxLast - x) / indexSize + (GameCanvas.pyLast - y) / indexSize * numCols;
		if (num / columns < rows)
		{
			indexSelect = num;
		}
		left = (center = null);
		if (isPaintTrade)
		{
			if (indexSelect < 0)
			{
				indexSelect = 11;
			}
			if (indexSelect > 11)
			{
				indexSelect = 11;
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			Sound.play(Sound.MBClick, 0.5f);
		}
		updateCommandForUI();
	}

	private void domenuClan()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLAN[0], 11000661));
		myVector.addElement(new Command(mResources.CLAN[1], 11000662));
		myVector.addElement(new Command(mResources.CLAN[2], 11000663));
		myVector.addElement(new Command(mResources.CLAN[3], 11000664));
		myVector.addElement(new Command(mResources.CLAN[4], 11000666));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void changeTaskInfo()
	{
		if (indexMenu == 0)
		{
			indexMenu = 1;
		}
		else
		{
			indexMenu = 0;
		}
		indexRow = 0;
		idTypeTask = indexMenu;
	}

	private void viewMemberInfo()
	{
		Party party = (Party)vParty.elementAt(indexRow);
		if (party.c != null && party.c != Char.getMyChar())
		{
			Service.gI().viewInfo(party.c.cName);
			isPaintTeam = false;
			gI().resetButton();
		}
	}

	private void doShowClan()
	{
		arrClanInfo = (arrClanDongGop = null);
		isPaintClan = true;
		isRequestMember = true;
		isSortClanByPointWeek = false;
		arrClanInfo = (arrClanDongGop = null);
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		Service.gI().requestClanInfo();
	}

	public void doPhucLoi()
	{
		resetButton();
		PhucLoi.resetState();
		isPaintPhucLoi = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;
	}

	public void doTinNhan()
	{
		resetButton();
		isPaintTinNhan = true;
		isLockKey = true;
		TinNhan.ApplyFrameXLLayout();
		TinNhan.resetState();
		updateCommandForUI();
		right = null;
		center = null;
		left = null;
	}

	public void doHoatDong()
	{
		resetButton();
		isPaintHoatDong = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		HoatDong.resetState();
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		HoatDong.syncCommandBar();
	}

	public void doRanking()
	{
		resetButton();
		Ranking.resetState();
		isPaintRanking = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;
	}

	public void doAdminPanel()
	{
		if (Char.getMyChar() == null || !Char.getMyChar().isAdmin)
		{
			return;
		}
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintAdminPanel = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		AdminPanel.resetState();
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;
	}

	public void doDameLog()
	{
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintDameLog = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		DameLogScr.syncCommandBar();
	}

	public void stopAllLocalAutoForOffline()
	{
		try
        {
            Handle.Abort();
            AutoLatHinh.Stop();
        }
        catch (Exception)
        {
        }
		StopTabFarmNow();
		auto = 0;
		isTudanh = false;
		saveAuto = 0;
	}

	public void doOfflineAuto()
	{
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintOfflineAuto = true;
		isLockKey = true;
		setPopupSize(FRAME_XL_W, FRAME_XL_H);
		updateCommandForUI();
		left = null;
		center = null;
		right = null;
	}

	public void doOfflineAutoReport()
	{
		resetButton();
		svTitle = string.Empty;
		svAction = string.Empty;
		isPaintOfflineAutoReport = true;
		isLockKey = true;
		setPopupSize(FRAME_XL_W, FRAME_XL_H);
		updateCommandForUI();
		left = null;
		center = null;
		right = null;
	}

	public void doClanList()
	{
		resetButton();
		isPaintClanList = true;
		isLockKey = true;
		indexRow = 0;
		indexRowMax = 0;
		setPopupSize(ClanList.POPUP_W, ClanList.POPUP_H);
		scrMain.clear();
		ClanList.setupScroll();
		updateCommandForUI();
		right = cmdCloseAll;
		left = new Command("Làm mới", 99901);
		ClanList.resetState();
		ClanList.updateButtons();
	}

	public void doClanJoinRequestList()
	{
		resetButton();
		isPaintClanList = true;
		isLockKey = true;
		indexRow = 0;
		indexRowMax = 0;
		setPopupSize(ClanList.REQUEST_POPUP_W, ClanList.REQUEST_POPUP_H);
		scrMain.clear();
		ClanList.setupScroll();
		updateCommandForUI();
		right = cmdCloseAll;
		left = null;
		center = null;
		ClanList.resetJoinRequestState();
		ClanList.updateButtons();
	}

	/// <summary>Gọi từ ClanList.onMessage khi server trả dữ liệu về.</summary>
	public void onClanListDataReceived()
	{
		ClanList.setupScroll();
	}

	public void updateKeyClanList()
	{
		ClanList.updateKey();
	}
	

	public void doDauGia()
	{
		resetButton();
		DauGiaScr.resetState();
		isDauGia = true;
		isLockKey = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		updateCommandForUI();
		right = cmdCloseAll;
		center = null;
		left = null;

	}

	private void doUnfocusChar()
	{
		Char.getMyChar().charFocus = null;
		Char.isManualFocus = false;
		cLastFocusID = -1;
		isPaintCharInMap = false;
		resetButton();
	}

	private void actTrangBiCenter()
	{
		indexRow = 0;
		scrMain.clear();
		if (typeViewInfo == 0)
		{
			typeViewInfo = 1;
		}
		else
		{
			typeViewInfo = 0;
		}
	}

	public void actionPerform(int idAction, object p)
	{
		Item item = null;
		string empty = string.Empty;
		MyVector myVector = null;
		switch (idAction)
		{
		
		case 99901: // Làm mới danh sách gia tộc
			ClanList.refresh();
			break;
		case 99902: // Xin vào gia tộc đã chọn
			UnityEngine.Debug.LogError("[GameScr] actionPerform: 99902 (Xin vào)");
			ClanList.requestJoinSelected();
			break;
		case 99903:
			ClanList.clearJoinRequests();
			break;
		case 99904:
			ClanList.showJoinRequestMenu();
			break;
		case 99905:
			ClanList.answerSelectedJoinRequest(true);
			break;
		case 99906:
			ClanList.answerSelectedJoinRequest(false);
			break;
		case 20252:
			GameCanvas.endDlg();
			break;
		case 20251:
			GameCanvas.startOKDlg(mResources.textxoa);
			break;
		case 2025:
			GameCanvas.startYesNoDlg(mResources.hoixoa, new Command("yes", 20251), new Command("no", 20252));
			break;
		case 2003:
			if (indextabTrangbi == 0)
			{
				indextabTrangbi = 16;
				cmdTrangbi2.caption = mResources.tbi1;
				break;
			}
			indextabTrangbi = 0;
			cmdTrangbi2.caption = mResources.tbi2;
			if (!GameCanvas.isTouch)
			{
				left = new Command(mResources.SELECT, 11082);
			}
			break;
		case 2002:
			GameCanvas.endDlg();
			break;
		case 2001:
			GameCanvas.endDlg();
			Service.gI().throwItem(indexSelect);
			break;
		case 1100181:
			GameCanvas.startYesNoDlg(mResources.noti_reg, new Command(mResources.COUNTINUE, 1100182), new Command(mResources.NO, GameCanvas.instance, 8882, null));
			break;
		case 1100182:
			GameCanvas.currentDialog = null;
			GameCanvas.loginScr.switchToMe(true);
			break;
		case 110021:
                {
                    MyVector var0 = new MyVector();
                    var0.addElement(new Command("Lật Hình", 11000800));
                    var0.addElement(new Command("Set Time Lật", 11000802));
                    GameCanvas.menu.startAt(var0, 0);
                }
                break;
            case 11000800:
                GameCanvas.inputDlg.show("Nhập số phiếu cần lật", new Command("OK", 11000801), TField.INPUT_TYPE_NUMERIC);
                break;
            case 11000801:
                {
                    int lap = 0;
                    try
                    {
                        lap = int.Parse(GameCanvas.inputDlg.tfInput.getText());
                    }
                    catch (Exception) { }
                    GameCanvas.endDlg();
                    AutoLatHinh.Start(lap);
                    if (AutoLatHinh.bat)
                    {
                        Handle.Paint("Auto Lật " + lap + " Phiếu");
                    }
                }
                break;
            case 11000802:
                GameCanvas.inputDlg.show("Tốc Độ Lật Hình (ms)", new Command("OK", 11000803), TField.INPUT_TYPE_NUMERIC);
                break;
            case 11000803:
                {
                    long timeVal = AutoLatHinh.MIN_SAFE_DELAY_MS;
                    try
                    {
                        timeVal = long.Parse(GameCanvas.inputDlg.tfInput.getText());
                    }
                    catch (Exception) { }
                    if (timeVal < AutoLatHinh.MIN_SAFE_DELAY_MS)
                    {
                        timeVal = AutoLatHinh.MIN_SAFE_DELAY_MS;
                    }
                    AutoLatHinh.time = timeVal;
                    Handle.Paint("Tốc độ lật hình: " + AutoLatHinh.time + "ms");
                    GameCanvas.endDlg();
                }
                break;
        case 110022:
                gI().doOpenUI(4);
                break;
            case 110023:
                {
                    Char myCharDie = Char.getMyChar();
                    if (myCharDie != null && myCharDie.cHP > 0 && myCharDie.statusMe != 14 && myCharDie.statusMe != 5)
                    {
                        ChatPopup.addChatPopupMultiLine("[NSO] Tự sát", 1000, myCharDie);
                        Service.gI().requestSelfDie();
                    }
                    break;
                }
            case 110024:
                {
                    if (!Char.HasChangeZoneItem())
                    {
                        Npc npc2 = Char.FindNpc(13);
                        if (npc2 == null)
                        {
                            InfoMe.addInfo("Không thể chuyển khu tại đây");
                            break;
                        }
                        if (Math.abs(Char.getMyChar().cx - npc2.cx) > 22 || Math.abs(Char.getMyChar().cy - npc2.cy) > 22)
                        {
                            Char.Move(npc2.cx, npc2.cy);
                        }
                    }
                    Service.gI().openUIZone();
                    break;
                }	
		case 909090:
			doOpenUI(38);
			break;
		case 1:
			GameCanvas.endDlg();
			break;
		case 2:
			GameCanvas.endDlg();
			left = (center = null);
			updateCommandForUI();
			break;
		case 3:
			doCloseAlert();
			break;
		case 1000:
			Service.gI().rewardPB();
			resetButton();
			break;
		case 2000:
			Service.gI().rewardCT();
			resetButton();
			break;
		case 11000:
			actMenu();
			break;
		case 110001:
			doMenuInforMe();
			break;
		case 1100011:
			doBag();
			break;
		case 1100012:
			doskill();
			break;
		case 1100013:
			doTiemnangMe();
			break;
		case 1100014:
			doInfo();
			break;
		case 1100015:
			doTrangbi();
			break;
		case 1100016:
			doThucuoi();
			break;
		case 1100017:
			doBiJuu();
			break;
		case 110002:
			doShowMap();
			break;
		case 110003:
			doMenusynthesis();
			break;
		case 1100032:
			doShowTaskUI();
			break;
		case 1100033:
			if (Char.getMyChar().cClanName.Equals(string.Empty))
			{
				doClanList();
			}
			else
			{
				domenuClan();
			}
			break;
		case 1100034:
			domenuLucky_Draw();
			break;
		case 1100035:
			DCTK.open();
			break;
		case 110004:
			actMenu4();
			break;
		case 1100041:
			actMenu41();
			break;
		case 110005:
			doOpenUI(14);
			break;
		case 110006:
			actOrder();
			break;
		case 1100061:
			doShowFindTeamUI();
			break;
		case 1100062:
			doShowTeamUI();
			break;
		case 1100063:
			doShowFriendUI();
			break;
		case 1100064:
			doShowEnemiesUI();
			break;
		case 1100065:
			actsubMenuOrder();
			break;
		case 11000651:
			actsubMenuOrder_PK(1);
			break;
		case 11000652:
			actsubMenuOrder_PK(2);
			break;
		case 11000653:
			actsubMenuOrder_PK(3);
			break;
		case 1100067:
			domenuPrivateLock();
			break;
		case 11000671:
			GameCanvas.startYesNoDlg(mResources.ACTIVE_PROTECT_ACC, 88836, null, 8882, null);
			break;
		case 11000672:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(6);
			GameCanvas.inputDlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.ACCEPT, GameCanvas.instance, 88837, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 11000673:
			GameCanvas.input2Dlg.setTitle(mResources.OLD_PASS, mResources.NEW_PASS);
			GameCanvas.input2Dlg.tfInput.setMaxTextLenght(6);
			GameCanvas.input2Dlg.tfInput2.setMaxTextLenght(6);
			GameCanvas.input2Dlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command(mResources.ACCEPT, GameCanvas.instance, 88838, null), TField.INPUT_TYPE_NUMERIC, TField.INPUT_TYPE_NUMERIC);
			break;
		case 11000674:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(6);
			GameCanvas.inputDlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.ACCEPT, GameCanvas.instance, 88839, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 1100068:
			doOpenUI(40);
			break;
		case 11000661:
			indexMenu = 0;
			doShowClan();
			break;
		case 11000662:
			indexMenu = 1;
			doShowClan();
			Service.gI().requestClanMember();
			break;
		case 11000663:
			indexMenu = 2;
			doShowClan();
			Service.gI().requestClanItem();
			break;
		case 11000664:
			indexMenu = 3;
			doShowClan();
			Service.gI().requestClanLog();
			break;
		case 11000665:
			isViewClanInvite = !isViewClanInvite;
			if (isViewClanInvite)
			{
				RMS.saveRMSInt(Char.getMyChar().cName + "vci", 1);
			}
			else
			{
				RMS.saveRMSInt(Char.getMyChar().cName + "vci", 0);
			}
			break;
		case 11000666:
			indexMenu = 4;
			doShowClan();
			Service.gI().requestClanItem();
			break;
		case 110007:
			doOpenUI(7);
			break;
		case 110008:
			doOpenUI(6);
			break;
		case 110009:
			doOpenUI(9);
			break;
		case 110010:
			doOpenUI(8);
			break;
		case 110011:
			doOpenUI(10);
			break;
		case 110012:
			doOpenUI(11);
			break;
		case 110013:
			doOpenUI(12);
			break;
		case 110014:
			doOpenUI(4);
			break;
		case 110015:
			doOpenUI(13);
			break;
		case 110016:
			Service.gI().openUIZone();
			break;
		case 110017:
			openUITrade();
			break;
		case 110018:
			doTinNhan();
			break;
		case 110019:
			changeTaskInfo();
			break;
		case 11001:
			Char.getMyChar().findNextFocusByKey();
			break;
		case 11002:
			actAddFriendAccept();
			break;
		case 11003:
			actSkillUpPoint();
			break;
		case 11004:
			actView(25);
			break;
		case 11005:
			actGangTayNuBuy();
			break;
		case 110051:
			actBuy(25);
			break;
		case 110052:
			actBuys(25);
			break;
		case 11006:
			actAddPotential();
			break;
		case 11007:
			actView(24);
			break;
		case 11008:
			actGangTayNamBuy();
			break;
		case 110081:
			actBuy(24);
			break;
		case 110082:
			actBuys(24);
			break;
		case 11009:
			actView(23);
			break;
		case 11010:
			actAoNuBuy();
			break;
		case 110101:
			actBuy(23);
			break;
		case 110102:
			actBuys(23);
			break;
		case 11011:
			actView(22);
			break;
		case 11012:
			actAoNamBuy();
			break;
		case 110121:
			actBuy(22);
			break;
		case 110122:
			actBuys(22);
			break;
		case 11013:
			actView(21);
			break;
		case 11014:
			actNonNuBuy();
			break;
		case 110141:
			actBuy(21);
			break;
		case 110142:
			actBuys(21);
			break;
		case 11015:
			actView(20);
			break;
		case 11016:
			actNonNamBuy();
			break;
		case 110161:
			actBuy(20);
			break;
		case 110162:
			actBuys(20);
			break;
		case 11017:
			actView(15);
			break;
		case 11018:
			actStoreLockBuy();
			break;
		case 110181:
			actBuy(15);
			break;
		case 110182:
			actBuys(15);
			break;
		case 11019:
			actView(14);
			break;
		case 11020:
			actStoreBuy();
			break;
		case 110201:
			actBuy(14);
			break;
		case 110202:
			actBuys(14);
			break;
		case 11021:
			svTitle = string.Empty;
			svAction = string.Empty;
			resetButton();
			break;
		case 11022:
			actBagSelectItem();
			break;
		case 110221:
			actBagSortItem();
			break;
		case 11023:
			actBagViewItemInfo();
			break;
		case 11024:
			actBagThrowItem();
			break;
		case 110244:
			actBagSplitItem();
			break;
		case 11025:
			doCloseItemInfo();
			break;
		case 11026:
			actBagUseItem();
			break;
		 case 110261:
                actBagUseAllItem();
                break;
            case 110262:
                Item var9;
                if ((var9 = getItemFocus(3)) != null)
                {
                    addAutoUse((int)var9.template.id);
                }

                return;
            case 110263:
                Item var10;
                if ((var10 = getItemFocus(3)) != null)
                {
                    removeAutoUse(var10.template.id);
                }



                return;	
		case 11027:
			actTradeSelectInList();
			break;
		case 11028:
			actTradeSelectInBag();
			break;
		case 11029:
			actTradeSelectItem();
			break;
		case 11030:
			actTradeViewItemInfo();
			break;
		case 11032:
			actTradeLock();
			break;
		case 11033:
			actTradeAccept();
			break;
		case 11034:
			actUpgradeMoveOut();
			break;
		case 11035:
			actSplitMoveOut();
			break;
		case 11036:
			actionCoinTrade();
			break;
		case 110361:
			actionCoinTradeAccept();
			break;
		case 11037:
			actTradeMoveOut();
			break;
		case 11038:
			actDead();
			GameCanvas.isPointerJustRelease = false;
			break;
		case 110382:
			Service.gI().returnTownFromDead();
			break;
		case 110383:
			Service.gI().wakeUpFromDead();
			break;
		case 110391:
			actmenuAttack(1);
			break;
		case 110392:
			actmenuAttack(2);
			break;
		case 110393:
			actmenuAttack(3);
			break;
		case 110394:
			actmenuAttack(4);
			break;
		case 110395:
			actmenuAttack(5);
			break;
		case 110396:
			actmenuAttack(6);
			break;
		case 110397:
			actmenuAttack(7);
			break;
		case 110398:
			actmenuAttack(8);
			break;
		case 110399:
			actmenuAttack(9);
			break;
		case 1103991:
			actmenuAttack(10);
			break;
		case 11040:
			actleftItemInfo();
			break;
		case 11041:
			actrightItemInfo();
			break;
		case 11042:
			actCoinOut();
			break;
		case 11043:
			actCoinIn();
			break;
		case 11044:
			domenuFriendLeft();
			break;
		case 110441:
			doAddFriend();
			break;
		case 11045:
			domenuFindTeam();
			break;
		case 110451:
			actInputTeam();
			break;
		case 110452:
			actRefreshFindTeam();
			break;
		case 11046:
			domenuFindTeamCenter();
			break;
		case 11047:
			domenuTeamLeft();
			break;
		case 110471:
			actCreateTeam();
			break;
		case 11048:
			actBoxSort();
			break;
		case 11049:
			actionCoinOut();
			break;
		case 11050:
			actionCoinIn();
			break;
		case 11051:
			actUseItem();
			break;
		case 11052:
		{
			Item item13 = (Item)p;
			Service.gI().useItemChangeMap(item13.indexUI, GameCanvas.menu.menuSelectedItem);
			break;
		}
		case 11053:
		{
			Item itemBag = (Item)p;
			doItemChangeMap(itemBag);
			break;
		}
		case 110531:
		{
			Item item12 = (Item)p;
			Service.gI().useItemChangeMap(item12.indexUI, GameCanvas.menu.menuSelectedItem + 3);
			break;
		}
		case 11054:
			doOpenUIZone();
			break;
		case 11055:
		{
			Item item11 = (Item)p;
			doActionBuy(item11);
			break;
		}
		case 110561:
			GameCanvas.endDlg();
			updateCommandForUI();
			break;
		case 110562:
		{
			Item item10 = (Item)p;
			doActionSaleOk(item10);
			break;
		}
		case 11057:
		{
			Npc npc3 = (Npc)p;
			Service.gI().getTask(npc3.template.npcTemplateId, GameCanvas.menu.menuSelectedItem, -1);
			break;
		}
		case 11058:
		{
			Item item9 = p as Item;
			GameCanvas.endDlg();
			int qtySale;
			if (item9 != null && !item9.isdontSale() && int.TryParse(GameCanvas.inputDlg.tfInput.getText(), out qtySale) && qtySale > 0 && qtySale <= item9.quantity)
			{
				Service.gI().saleItem(item9.indexUI, qtySale);
			}
			break;
		}
		case 11059:
			actdoChooseSkill();
			break;
		case 11060:
			actdoMiniInfo();
			break;
		case 11061:
		{
			Item item8 = (Item)p;
			actSaleConfirm(item8);
			break;
		}
		case 11062:
			upPearl();
			break;
		case 11063:
			actConfirmUpgrade();
			break;
		case 11064:
			Service.gI().upPotential(indexMenu == 1 ? indexTiemNang - 1 : indexTitle - 1, 1);
			setLCR();
			break;
		case 11065:
			doUpPotential();
			break;
		case 11066:
			doCloseAlert();
				ChatTextField.gI().center = null;
			break;
		case 11067:
			if (TileMap.zoneID != indexSelect)
			{
				Service.gI().requestChangeZone(indexSelect, indexItemUse);
			}
			else
			{
				InfoMe.addInfo(mResources.ZONE_HERE);
			}
			break;
		case 11068:
			empty = (string)p;
			actOpenWeb(empty);
			break;
		case 11069:
			actOpenWebCancel();
			break;
		case 11070:
		{
			Party pt = (Party)p;
			actRefresh_TeamLeader(pt);
			break;
		}
		case 110701:
			Service.gI().outParty();
			break;
		case 110702:
			Service.gI().lockParty(true);
			break;
		case 110703:
			Service.gI().lockParty(false);
			break;
		case 110704:
			isAutoAcceptPartyRequest = !isAutoAcceptPartyRequest;
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
			actPartyAutoAcceptConfig();
			break;
		case 110705:
			actPartyAutoAcceptClassMenu();
			break;
		case 110706:
			GameCanvas.inputDlg.show("Duyệt từ level", new Command(mResources.OK, 110709), TField.INPUT_TYPE_NUMERIC);
			break;
		case 110707:
			GameCanvas.inputDlg.show("Duyệt đến level", new Command(mResources.OK, 110710), TField.INPUT_TYPE_NUMERIC);
			break;
		case 110708:
			autoAcceptPartySameClan = !autoAcceptPartySameClan;
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
			actPartyAutoAcceptConfig();
			break;
		case 110709:
			actSetPartyAutoAcceptLevel(true);
			break;
		case 110710:
			actSetPartyAutoAcceptLevel(false);
			break;
		case 110711:
			actPartyAutoAcceptConfig();
			break;
		case 110714:
			autoAcceptPartyClass = (int)p;
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
			actPartyAutoAcceptConfig();
			break;
		case 11071:
			Service.gI().outParty();
			break;
		case 11072:
			actSaleItem();
			break;
		case 110721:
		{
			Item sale1 = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (sale1 != null && !sale1.isdontSale())
			{
				Service.gI().saleItem(sale1.indexUI, 1);
			}
			break;
		}
		case 110722:
		{
			Item sale2 = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (sale2 != null && !sale2.isdontSale())
			{
				actionSale(sale2);
			}
			break;
		}
		case 110723:
		{
			Item saleAll = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (saleAll != null && !saleAll.isdontSale() && saleAll.quantity > 0)
			{
				Service.gI().saleItem(saleAll.indexUI, saleAll.quantity);
			}
			break;
		}
		case 11073:
		{
			Item saleSingle = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (saleSingle != null && !saleSingle.isdontSale())
			{
				actionSale(saleSingle);
			}
			break;
		}
		case 11074:
		{
			MyVector myVector4 = (MyVector)p;
			short port = short.Parse(string.Empty + myVector4.elementAt(0));
			string syntax = string.Empty + myVector4.elementAt(1);
			actSendSMSLeft(port, syntax);
			break;
		}
		case 11075:
			actSendSMSRight();
			break;
		case 11076:
			empty = (string)p;
			Service.gI().addParty(empty);
			break;
		case 11077:
			empty = (string)p;
			actConfirmRemoveFriend(empty);
			break;
		case 110771:
			empty = (string)p;
			GameCanvas.endDlg();
			Service.gI().removeFriend(empty);
			break;
		case 11078:
			actSetEnemiesCommand();
			break;
		case 11079:
			actSetFriendCommand();
			break;
		case 110791:
			empty = (string)p;
			Service.gI().addParty(empty);
			break;
		case 110792:
			empty = (string)p;
			actSetDeleteFriend(empty);
			break;
		case 1107921:
			empty = (string)p;
			GameCanvas.endDlg();
			Service.gI().removeFriend(empty);
			actRemoveWaitAcceptFriend(empty);
			break;
		case 1107931:
			empty = (string)p;
			Service.gI().addFriend(empty);
			break;
		case 1107932:
			empty = (string)p;
			actRemoveWaitAcceptFriend(empty);
			break;
		case 11080:
			empty = (string)p;
			actSetPartyCommand(empty);
			break;
		case 110801:
			Service.gI().moveMember(indexRow);
			break;
		case 110802:
			Service.gI().changeTeamLeader(indexRow);
			break;
		case 110803:
			empty = (string)p;
			Service.gI().addFriend(empty);
			break;
		case 110804:
			viewMemberInfo();
			break;
		case 1108041:
			empty = (string)p;
			Service.gI().viewInfo(empty);
			gI().resetButton();
			break;
		case 110806:
			actAcceptPartyRequest();
			break;
		case 110807:
			actRejectPartyRequest();
			break;
		case 110808:
			actSetPartyRequestCommand();
			break;
		case 110809:
			actClearPartyRequestList();
			break;
		case 110805:
			viewMemberClanInfo();
			break;
		case 11081:
		{
			SkillTemplate skillTplGan = resolveSelectedSkillTemplate(p);
			actdoGan(skillTplGan);
			break;
		}
		case 110811:
		{
			SkillTemplate skillTemplate2 = resolveSelectedSkillTemplate(p);
			if (skillTemplate2 != null)
			{
				doSetKeySkill(skillTemplate2);
			}
			break;
		}
		case 110812:
		{
			SkillTemplate skillTemplate = resolveSelectedSkillTemplate(p);
			if (skillTemplate != null)
			{
				doSetOnScreenSkill(skillTemplate);
			}
			break;
		}
		case 11082:
			actTrangBiSelect();
			break;
		case 110821:
			Service.gI().itemBodyToBag(indexSelect + indextabTrangbi);
			break;
		case 11083:
			actView(5);
			break;
		case 11084:
			actdoUpPoint();
			break;
		case 110841:
			Service.gI().upPotential(indexMenu == 1 ? indexTiemNang - 1 : indexTitle - 1, 1);
			setLCR();
			break;
		case 110842:
			doUpPotential();
			break;
		case 11085:
		{
			Item item7 = (Item)p;
			actBuyQuanNam(item7);
			break;
		}
		case 110851:
		{
			Item item6 = (Item)p;
			Service.gI().buyItem(item6.typeUI, item6.indexUI, 1);
			break;
		}
		case 110852:
		{
			Item item5 = (Item)p;
			actionBuy(item5);
			break;
		}
		case 110854:
			actTrangBiCenter();
			break;
		case 11086:
			actTrangBiRight();
			break;
		case 11087:
		{
			Item item4 = (Item)p;
			GameCanvas.endDlg();
			Service.gI().splitItem(item4);
			break;
		}
		case 11088:
			actView(26);
			break;
		case 11089:
			actView(27);
			break;
		case 11090:
			actView(28);
			break;
		case 11091:
			actView(29);
			break;
		case 11092:
		{
			Item itemBuy = (Item)p;
			actBuyLeft(itemBuy);
			break;
		}
		case 110921:
		{
			Item item3 = (Item)p;
			Service.gI().buyItem(item3.typeUI, item3.indexUI, 1);
			break;
		}
		case 110922:
		{
			Item item2 = (Item)p;
			actionBuy(item2);
			break;
		}
		case 110923:
			actView(16);
			break;
		case 110924:
			actView(17);
			break;
		case 110925:
			actView(18);
			break;
		case 110926:
			actView(19);
			break;
		case 11093:
			actView(2);
			break;
		case 11094:
			actView(6);
			break;
		case 11095:
			actView(7);
			break;
		case 11096:
			actView(8);
			break;
		case 11097:
			actView(9);
			break;
		case 11098:
			actUpgradeLeft();
			break;
		case 110981:
			upGrade();
			break;
		case 11099:
			isViewNext = false;
			updateItemInfo(3, itemUpGrade);
			break;
		case 110991:
			isViewNext = true;
			updateItemInfo(3, itemUpGrade);
			break;
		case 11100:
			actUpgradeBag();
			break;
		case 111001:
			actItemUpgradeMoveOut();
			break;
		case 11101:
			item = getItemFocus(10);
			updateItemInfo(3, item);
			break;
		case 11102:
			actUpgrade_HanhTrang();
			break;
		case 111021:
			actUpgrade_HanhTrang_Manual();
			break;
		case 111022:
			AutoUpgrade.PromptTargetLevel(p as Item);
			break;
		case 111023:
			AutoUpgrade.OnTargetLevelInput(p as Item);
			break;
		case 111024:
			AutoUpgrade.ConfirmStartUnlocked();
			break;
		case 111025:
			AutoUpgrade.Stop("Đã dừng Auto nâng cấp.");
			break;
		case 11103:
			actSplitItem();
			break;
		case 111031:
			if (isPaintTinhluyen)
			{
				Service.gI().tinhluyen(itemSplit, arrItemSplit);
			}
			else if (isPaintDichChuyen)
			{
				Service.gI().dichchuyen(itemSplit, arrItemSplit);
			}
			else if (isPaintLuyenNgoc)
			{
				Service.gI().ngockham(1, null, itemSplit, arrItemSplit);
			}
			else if (isPaintGotNgoc)
			{
				Service.gI().ngockham(2, null, itemSplit, null);
			}
			else if (isPaintThaoNgoc)
			{
				Service.gI().ngockham(3, null, itemSplit, null);
			}
			break;
		case 11104:
			updateItemInfo(3, (Item)p);
			break;
		case 311104:
			DauGiaScr.onCmdViewInfo();
			break;
		case 11105:
			split();
			break;
		case 11106:
			actSplitItemBag();
			break;
		case 11107:
			actUpPearlSelect();
			break;
		case 111071:
			actUpPearlMoveOut();
			break;
		case 11108:
			actView(3);
			break;
		case 11109:
			actUpPearlItems();
			break;
		case 11110:
			item = arrItemTradeOrder[indexSelect];
			updateItemInfo(30, item);
			break;
		case 111101:
			item = getItemFocus(4);
			Service.gI().itemBoxToBag(item.indexUI);
			break;
		case 11111:
			item = getItemFocus(4);
			updateItemInfo(4, item);
			break;
		case 11112:
			Service.gI().boxSort();
			break;
		case 11113:
			Service.gI().itemBagToBox(Char.getMyChar().arrItemBag[indexSelect].indexUI);
			break;
		case 1234567:
			if (indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				addItemDellLocal(Char.getMyChar().arrItemBag[indexSelect].template.id);
			}
			break;
		case 1234568:
			if (indexSelect >= 0 && indexSelect < cfgArrItemDell.Length)
			{
				removeItemDellLocal(cfgArrItemDell[indexSelect]);
			}
			break;
		case 1234578:
			sortItemDellLocal();
			break;	
		case 11114:
			updateItemInfo(3, Char.getMyChar().arrItemBag[indexSelect]);
			break;
		case 11115:
			actBuyItemUILeft();
			break;
		case 11116:
			actBuyItemLeft2();
			break;
		case 11120:
		{
			object[] array2 = (object[])p;
			Skill skill2 = (Skill)array2[0];
			int num4 = int.Parse((string)array2[1]);
			onScreenSkill[num4] = skill2;
			saveOnScreenSkillToRMS();
			break;
		}
		case 11121:
		{
			object[] array = (object[])p;
			Skill skill = (Skill)array[0];
			int num3 = int.Parse((string)array[1]);
			keySkill[num3] = skill;
			saveKeySkillToRMS();
			break;
		}
		case 12000:
			actOpenAlertURL();
			break;
		case 12001:
		{
			int index = (int)p;
			ChatTab ct = (ChatTab)ChatManager.gI().chatTabs.elementAt(index);
			TinNhan.Show(ct.type, (ct.type == 2) ? ct : null);
			break;
		}
		case 12002:
		case 12004:
		{
			empty = (string)p;
			ChatTab chatTab = ChatManager.gI().findTab(empty);
			if (chatTab == null)
			{
				chatTab = ChatManager.gI().addNewTab(empty);
			}
			TinNhan.Show(2, chatTab);
			isPaintTeam = (isPaintFriend = (isPaintEnemies = (isPaintClan = (isPaintFindTeam = false))));
			isDauGia = false;
			ChatTextField.gI().center = null;
			break;
		}
		case 12003:
			doShowFriendUI();
			break;
		case 12005:
			break;
		case 120051:
		{
			ChatTab o = (ChatTab)p;
			ChatManager.gI().chatTabs.removeElement(o);
			if (ChatManager.gI().currentTabIndex > ChatManager.gI().chatTabs.size() - 1)
			{
				ChatManager.gI().switchToPreviousTab();
			}
			o = ChatManager.gI().getCurrentChatTab();
			if (o != null)
			{
				TinNhan.Show(o.type, o);
				break;
			}
			ChatTextField.gI().isShow = false;
			resetButton();
			break;
		}
		case 12006:
			doShowBlockMessageMenu();
			break;
		case 120061:
			ChatManager.blockGlobalChat = !ChatManager.blockGlobalChat;
			GameCanvas.startOKDlg(mResources.BLOCK_GLOBAL_CHAT + ((!ChatManager.blockGlobalChat) ? mResources.OFF : mResources.ON));
			break;
		case 120062:
			ChatManager.blockPrivateChat = !ChatManager.blockPrivateChat;
			GameCanvas.startOKDlg(mResources.BLOCK_PRIVATE_CHAT + ((!ChatManager.blockPrivateChat) ? mResources.OFF : mResources.ON));
			break;
		case 12007:
			step = 1;
			strErrCard = string.Empty;
			doShowErrorInput();
			break;
		case 120071:
			step = 2;
			if (GameCanvas.input2Dlg.tfInput.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDINFO);
				break;
			}
			if (GameCanvas.input2Dlg.tfInput2.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDMONEY);
				break;
			}
			strErrCard = "Loại thẻ: " + GameCanvas.input2Dlg.tfInput.getText();
			strErrCard = strErrCard + ", Mệnh giá: " + GameCanvas.input2Dlg.tfInput2.getText();
			GameCanvas.endDlg();
			doShowErrorInput();
			break;
		case 120072:
			if (GameCanvas.input2Dlg.tfInput.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDSERI);
				break;
			}
			if (GameCanvas.input2Dlg.tfInput2.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDTIME);
				break;
			}
			strErrCard = strErrCard + ", Số seri: " + GameCanvas.input2Dlg.tfInput.getText();
			strErrCard = strErrCard + ", Khoảng thời gian nạp: " + GameCanvas.input2Dlg.tfInput2.getText();
			Service.gI().adminChat(strErrCard);
			Out.println("strERRCard: " + strErrCard);
			GameCanvas.endDlg();
			break;
		case 12008:
			domenuErrorAdim();
			break;
		case 120081:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(11);
			GameCanvas.inputDlg.show(mResources.INPUT_REG_NUMPHONE, new Command("OK", null, 120082, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 120082:
			empty = GameCanvas.inputDlg.tfInput.getText();
			if (empty.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_NUMPHONE);
				break;
			}
			Service.gI().adminChat("Số điện thoại đăng ký: " + empty);
			GameCanvas.endDlg();
			break;
		case 12009:
		{
			empty = (string)p;
			MyVector myVector3 = new MyVector();
			myVector3.addElement(new Command(mResources.CHAR_ORDER[7], 12002, empty));
			myVector3.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, empty));
			if (isPaintTeam)
			{
				myVector3.addElement(new Command(mResources.CHAR_ORDER[6], 110804));
			}
			if (isPaintTinNhan)
			{
				myVector3.addElement(new Command(mResources.MOVETO, 14020, empty));
				myVector3.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, empty));
			}
			GameCanvas.menu.startAt(myVector3, 0);
			break;
		}
		case 130011:
		{
			Npc npc2 = (Npc)p;
			Service.gI().getTask(npc2.template.npcTemplateId, 0, -1);
			npc2.chatPopup = null;
			resetButton();
			break;
		}
		case 130012:
		{
			Npc npc = (Npc)p;
			npc.chatPopup = null;
			resetButton();
			break;
		}
		case 13001:
			actView(32);
			break;
		case 13002:
			actStoreFashionBuy();
			break;
		case 130021:
			actBuy(32);
			break;
		case 130022:
			actBuys(32);
			break;
		case 14001:
			actdoKyNang();
			break;
		case 140011:
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, 1);
			setLCR();
			break;
		case 140012:
			doUpSkill();
			break;
		case 14002:
			doUnfocusChar();
			break;
		case 14003:
			doCharFocusList();
			break;
		case 14004:
			domenuClanNotice();
			break;
		case 140041:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(180);
			GameCanvas.inputDlg.show(mResources.INPUT_CLAN_TEXT, new Command(mResources.ACCEPT, GameCanvas.instance, 88832, null), TField.INPUT_TYPE_ANY);
			break;
		case 140042:
			Service.gI().clanUpLevel();
			break;
		case 140043:
			GameCanvas.inputDlg.show(mResources.INPUT_CLAN_MONEY, new Command(mResources.ACCEPT, GameCanvas.instance, 88834, null), TField.INPUT_TYPE_ANY);
			break;
		case 140044:
			Service.gI().unlockClanItem();
			break;
		case 14005:
			domenuClanLeader();
			break;
		case 14006:
			empty = (string)p;
			actSetClanCommand(empty);
			break;
		case 14007:
			domenuClanConfig();
			break;
		case 140071:
			indexRow = 0;
			indexSelect = 0;
			scrMain.clear();
			isViewClanMemOnline = !isViewClanMemOnline;
			sortClan();
			break;
		case 140072:
			indexRow = 0;
			indexSelect = 0;
			scrMain.clear();
			isSortClanByPointWeek = !isSortClanByPointWeek;
			sortClan();
			break;
		case 140073:
			doClanList();
			break;
		case 140074:
			if (Char.getMyChar().ctypeClan != 2 && Char.getMyChar().ctypeClan != 3 && Char.getMyChar().ctypeClan != 4)
			{
				InfoMe.addInfo("Chỉ có chức vụ mới dùng chức năng này.", 20, mFont.tahoma_7_yellow);
				break;
			}
			doClanJoinRequestList();
			break;
		case 14008:
			GameCanvas.startYesNoDlg(mResources.MOVE_OUT_CLAN1, new Command(mResources.YES, 140081), new Command(mResources.NO, 1));
			break;
		case 140081:
			Service.gI().outClan();
			GameCanvas.endDlg();
			break;
		case 14009:
			domenuClanPermission();
			break;
		case 140091:
			Service.gI().changeClanType(((Member)vClan.elementAt(indexRow)).name, 3);
			break;
		case 140092:
			Service.gI().changeClanType(((Member)vClan.elementAt(indexRow)).name, 2);
			break;
		case 140093:
			GameCanvas.startYesNoDlg(mResources.CLEAR_CLAN_TYPE, new Command(mResources.YES, 1400931), new Command(mResources.NO, 1));
			break;
		case 140094:
			GameCanvas.startYesNoDlg(mResources.MOVE_OUT_CLAN, new Command(mResources.YES, 1400941), new Command(mResources.NO, 1));
			break;
		case 1400931:
			Service.gI().changeClanType(((Member)vClan.elementAt(indexRow)).name, 0);
			GameCanvas.endDlg();
			break;
		case 1400941:
			Service.gI().moveOutClan(((Member)vClan.elementAt(indexRow)).name);
			GameCanvas.endDlg();
			break;
		case 140095:
		{
			Member member2 = (Member)vClan.elementAt(indexRow);
			Service.gI().inviteClanDun(member2.name);
			break;
		}
		case 140096:
			myVector = new MyVector();
			myVector.addElement(new Command(mResources.INVITE_THIS_PERSON, 1400961));
			myVector.addElement(new Command(mResources.INVITE_ALL, 1400962));
			GameCanvas.menu.startAt(myVector, 0);
			break;
		case 1400961:
		{
			Member member = (Member)vClan.elementAt(indexRow);
			Service.gI().inviteClanBattlefield(member.name);
			break;
		}
		case 1400962:
			Service.gI().inviteClanBattlefieldAll();
			break;
		case 14010:
			GameCanvas.inputDlg.show(mResources.INPUT_CLAN_CONTRIBUTE, new Command(mResources.ACCEPT, GameCanvas.instance, 88833, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 140101:
		{
			item = new Item();
			item.template = ItemTemplates.get(0);
			item.expires = -1L;
			if (item.template != null)
			{
				updateItemInfo(39, item);
			}
			break;
		}
		case 14011:
				break;
		case 14012:
			actConvert_HanhTrang();
			break;
		case 14013:
			actConvertLeft();
			break;
		case 140131:
			GameCanvas.startYesNoDlg(mResources.CONFIRMCONVERT, new Command(mResources.YES, 140132), new Command(mResources.NO, 1));
			break;
		case 140132:
			Convert();
			break;
		case 14014:
			actConvertMoveOut();
			break;
		case 14015:
			actItemConvertMoveOut();
			break;
		case 140151:
			actItemConvertMoveOut2();
			break;
		case 14016:
			updateItemInfo(3, arrItemConvert[indexSelect]);
			break;
		case 140161:
			updateItemInfo(3, arrItemConvert[2]);
			break;
		case 14017:
			domenuEnemieLeft();
			break;
		case 14018:
			actView(34);
			break;
		case 14019:
			actClanStoreBuy();
			break;
		case 140191:
			actBuy(34);
			break;
		case 140192:
			actBuys(34);
			break;
		case 14020:
			if (isHaveVanBienLenh())
			{
				empty = (string)p;
				Service.gI().textBoxId(1, empty);
			}
			else
			{
				GameCanvas.startOKDlg(mResources.ALERT_MOVETO);
			}
			break;
		case 14021:
			actSetDunListCommand();
			break;
		case 14022:
			actEliteShopBuy();
			break;
		case 140221:
			actBuy(35);
			break;
		case 140222:
			actBuys(35);
			break;
		case 14023:
			actView(35);
			break;
		case 14024:
			actSetRankedListCommand(1);
			break;
		case 14025:
			actSetRankedListCommand(0);
			break;
		case 1500:
			myVector = new MyVector();
			myVector.addElement(new Command(mResources.MOVEOUT, 15001));
			if (Char.getMyChar().xu >= 1000)
			{
				myVector.addElement(new Command(mResources.SALE, 15002));
			}
			GameCanvas.menu.startAt(myVector, 1);
			break;
		case 15001:
			doStandToBag();
			break;
		case 15002:
			try
			{
				string rawSale = (tfText.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
				long value = 0L;
				if (!long.TryParse(rawSale, out value) || value <= 0L || value > 1000000000000L)
				{
					GameCanvas.startOKDlg((value > 1000000000000L) ? "Giá bán tối đa 1.000.000.000.000 Xu!" : mResources.INVALID_NUM);
					break;
				}
				GameCanvas.startYesNoDlg(mResources.replace(mResources.SALE_ASK, NinjaUtil.numberToString(value + string.Empty)), new Command(mResources.YES, 150021), new Command(mResources.NO, 1));
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 150021:
		{
			GameCanvas.startWaitDlg();
			long value = 0L;
			try
			{
				string rawSale = (tfText.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
				long.TryParse(rawSale, out value);
			}
			catch (Exception)
			{
			}
			Service.gI().sendToSaleItem(itemSell, value);
			break;
		}
		case 1501:
			updateItemInfo(3, itemSell);
			break;
		case 1502:
			tfText.isFocus = true;
			break;
		case 1503:
			doBagToStand();
			break;
		case 1504:
			domenuItemStand();
			break;
		case 15041:
			domenuSortItemStand();
			break;
		case 150411:
			typeSortLevel = 0;
			typeSortName = 0;
			if (typeSortPrice == 0)
			{
				typeSortPrice = 1;
			}
			else if (typeSortPrice == 1)
			{
				typeSortPrice = 2;
			}
			else if (typeSortPrice == 2)
			{
				typeSortPrice = 1;
			}
			sortItemStand();
			break;
		case 150412:
			typeSortLevel = 0;
			typeSortPrice = 0;
			if (typeSortName == 0)
			{
				typeSortName = 1;
			}
			else if (typeSortName == 1)
			{
				typeSortName = 2;
			}
			else if (typeSortName == 2)
			{
				typeSortName = 1;
			}
			sortItemStand();
			break;
		case 150413:
			typeSortPrice = 0;
			typeSortName = 0;
			if (typeSortLevel == 0)
			{
				typeSortLevel = 1;
			}
			else if (typeSortLevel == 1)
			{
				typeSortLevel = 2;
			}
			else if (typeSortLevel == 2)
			{
				typeSortLevel = 1;
			}
			sortItemStand();
			break;
		case 15042:
			GameCanvas.startYesNoDlg(mResources.replace(mResources.BUY_ASK, NinjaUtil.numberToString(arrItemStands[indexSelect].price + string.Empty)), new Command(mResources.YES, 150421), new Command(mResources.NO, 1));
			break;
		case 150421:
			GameCanvas.endDlg();
			Service.gI().buyItemAuction(arrItemStands[indexSelect].item.itemId);
			break;
		case 1505:
			updateItemInfo(3, arrItemStands[indexSelect].item);
			break;
		case 1506:
			if (arrItemSprin != null)
			{
				yenTemp = 0;
				isPaintItemInfo = false;
				indexCard = -1;
				arrItemSprin = null;
				gI().left = new Command(mResources.SELECT, 1506);
			}
			else
			{
				indexCard = indexSelect;
				Service.gI().selectCard();
				GameCanvas.startWaitDlgWithoutCancel();
			}
			break;
		case 1507:
			doviewCardsInfo();
			break;
		case 1508:
		{
			MyVector myVector2 = new MyVector();
			item = Char.clan.items[indexSelect];
			if (item.template.id == 281)
			{
				myVector2.addElement(new Command(mResources.USE, 15081));
			}
			else
			{
				myVector2.addElement(new Command(mResources.CLAN_BOX, 15082));
			}
			GameCanvas.menu.startAt(myVector2, 0);
			break;
		}
		case 15081:
			Service.gI().useClanItem();
			break;
		case 15082:
			GameCanvas.inputDlg.show(mResources.INPUT_MEM_NAME, new Command(mResources.OK, GameCanvas.instance, 88843, indexSelect), TField.INPUT_TYPE_ANY);
			break;
		case 1509:
			if (indexSelect >= 0 && Char.clan != null)
			{
				updateItemInfo(39, Char.clan.items[indexSelect]);
			}
			else
			{
				isPaintItemInfo = false;
			}
			break;
		case 1510:
			doAutoSelect();
			break;
		case 1100075:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int numSp2 = int.Parse(empty);
				if (numSp2 <= 0)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				spNextMap = numSp2;
				SaveAutoSettings();
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 15150:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int numSp = int.Parse(empty);
				if (numSp <= 0 || numSp > 20)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
				}
				else
				{
					gameSpeedValue = numSp;
					isGameSpeed = true;
					UnityEngine.Time.timeScale = (gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f);
				}
				SaveAutoSettings();
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 15160:
		{
			string rawIds = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			ItemAutoUse.removeAllElements();
			if (!string.IsNullOrEmpty(rawIds))
			{
				string[] tokens = rawIds.Split(new char[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				for (int ti = 0; ti < tokens.Length; ti++)
				{
					string cleaned = tokens[ti].Trim().Trim('"', '\'');
					short parsedId;
					if (short.TryParse(cleaned, out parsedId) && parsedId > 0 && !ItemAutoUse.contains((int)parsedId))
					{
						ItemAutoUse.addElement((int)parsedId);
					}
				}
			}
			if (ItemAutoUse.size() > 0)
			{
				isAutoUseItem = true;
			}
			SaveAutoSettings();
			break;
		}
		case 15164:
		{
			string rawLootIds = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			string normalized = string.Empty;
			if (!string.IsNullOrEmpty(rawLootIds))
			{
				string[] toks = rawLootIds.Split(new char[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				MyVector uniq = new MyVector();
				for (int ti = 0; ti < toks.Length && uniq.size() < 64; ti++)
				{
					int parsed;
					if (int.TryParse(toks[ti].Trim(), out parsed) && parsed >= 0 && !uniq.contains(parsed))
					{
						uniq.addElement(parsed);
					}
				}
				for (int ti = 0; ti < uniq.size(); ti++)
				{
					if (ti > 0) normalized += ",";
					normalized += uniq.elementAt(ti).ToString();
				}
			}
			Char.cfgLootItemIds = normalized;
			if (!string.IsNullOrEmpty(normalized))
			{
				Char.isANoPick = false;
				Char.cfgLootById = true;
			}
			SaveAutoSettings();
			InfoMe.addInfo("Đã lưu danh sách ID nhặt đồ!", 20, mFont.tahoma_7_yellow);
			break;
		}
		case 15161:
			isPaintAutoUseConfig = false;
			doOpenUI(40);
			_autoTabIndex = 1;
			scrMain.clear();
			break;
		case 15162:
			openAutoUseIdInputDlg();
			break;
		case 15163:
		{
			MyVector npcsMove = getUniqueNpcsInMap();
			if (indexRow >= 0 && indexRow < npcsMove.size())
			{
				selectAndFlyToNpc((Npc)npcsMove.elementAt(indexRow));
			}
			break;
		}
		case 1511:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int num2 = int.Parse(empty);
				if (num2 < 10 || num2 > 90)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
				}
				else
				{
					Char.aHpValue = num2;
					SaveAutoSettings();
				}
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 1512:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int num = int.Parse(empty);
				if (num < 10 || num > 90)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
				}
				else
				{
					Char.aMpValue = num;
					SaveAutoSettings();
				}
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 151301:
			Service.gI().sendCatkeo(Char.getMyChar().mobFocus.getTemplate().mobTemplateId);
			break;
		case 15130:
			Char.aFoodValue = 1;
			SaveAutoSettings();
			break;
		case 15131:
			Char.aFoodValue = 10;
			SaveAutoSettings();
			break;
		case 15132:
			Char.aFoodValue = 20;
			SaveAutoSettings();
			break;
		case 15133:
			Char.aFoodValue = 30;
			SaveAutoSettings();
			break;
		case 15134:
			Char.aFoodValue = 40;
			SaveAutoSettings();
			break;
		case 15135:
			Char.aFoodValue = 50;
			SaveAutoSettings();
			break;
		case 15136:
			Char.aFoodValue = 60;
			SaveAutoSettings();
			break;
		case 15137:
			Char.aFoodValue = 70;
			SaveAutoSettings();
			break;
		case 1515:
			updateItemInfo(41, currentCharViewInfo.arrItemMounts[indexSelect]);
			break;
		case 1516:
			Service.gI().itemMonToBag(indexSelect);
			break;
		case 1600:
			doLuyenThach();
			break;
		case 1601:
			actLuyenThachSelect();
			break;
		case 1602:
			item = getItemFocus(43);
			updateItemInfo(3, item);
			break;
		case 1603:
			actgetLuyenThachItems();
			break;
		case 1604:
		{
			MyVector myVector2 = new MyVector();
			if (arrItemSplit[indexSelect] != null)
			{
				myVector2.addElement(new Command(mResources.MOVEOUT, 1605));
			}
			myVector2.addElement(new Command(mResources.BEGIN, 11105));
			GameCanvas.menu.startAt(myVector2, 0);
			break;
		}
		case 1605:
			actTinhLuyenMoveOut();
			break;
		case 1606:
			actDichChuyenTrangBiLeft();
			break;
		case 999:
			doOpenUI(35);
			break;
		case 1700:
			luckyDraw_refresh();
			break;
		case 1701:
				luckyDraw_Tf();
			break;
		case 1702:
			doCloseLucky_Draw();
			break;
		case 222:
			actSplitItemBag_luyenngoc();
			break;
		case 333:
			doOpenUI(47);
			break;
		case 334:
			actUpgrade_HanhTrang();
			break;
		case 335:
			isViewNext = false;
			updateItemInfo(3, itemSplit);
			break;
		case 336:
			isViewNext = false;
			updateItemInfo(3, itemUpGrade);
			break;
		case 337:
			act_update_khamngoc();
			break;
		case 338:
			setCMD_act_KhamNgoc(0);
			break;
		case 344:
			setCMD_act_KhamNgoc(1);
			break;
		case 345:
			setCMD_act_KhamNgoc(2);
			break;
		case 339:
			actKhamNgocMoveOut(0);
			break;
		case 340:
			actKhamNgocMoveOut(1);
			break;
		case 343:
			actKhamNgocMoveOut(2);
			break;
		case 341:
			khamngoc();
			break;
		case 342:
			actConfirmKhamNgoc();
			break;
		case 400:
			act_update_giaodo();
			break;
		case 401:
			setCMD_act_GiaoDo();
			break;
		case 402:
			actGiaoDoMoveOut();
			break;
		case 403:
			sendGiaoDo();
			break;
		case 405:
			actSplitItemBag_gotngoc();
			break;
		case 508:
			Service.gI().doRemoveVithu(indexSelect);
			break;
		case 500:
			actBijuuSelect();
			break;
		case 501:
			Service.gI().itemMonToBag(indexSelect);
			break;
		case 502:
			doBiJuu();
			break;
		case 5021:
			doBiJuu_Point();
			break;
		case 5022:
			doBiJuu_Skill();
			break;
		case 503:
			updateItemInfo(51, currentCharViewInfo.arrItemViThu[indexSelect]);
			break;
		case 504:
			actBijuuMenuPoint();
			break;
		case 5041:
			Service.gI().upPotential(indexTitle - 1, 1);
			setLCR();
			break;
		case 5042:
			doBijuuUpPoint();
			break;
		case 5043:
			actBijuuUpPoint();
			break;
		case 505:
			actBijuuKyNang();
			break;
		case 5051:
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, 1);
			setLCR();
			break;
		case 5052:
			doBijuuUpSkill();
			break;
		case 5053:
			actBijSkillUpPoint();
			break;
		}
	}

	private void actDichChuyenTrangBiLeft()
	{
		try
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.id == 454)
			{
				if (arrItemSplit == null)
				{
					arrItemSplit = new Item[24];
				}
				for (int i = 0; i < arrItemSplit.Length; i++)
				{
					if (i == 20)
					{
						GameCanvas.startOKDlg(mResources.CRYSTAL_FULL);
						break;
					}
					if (arrItemSplit[i] == null)
					{
						arrItemSplit[i] = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						left = (center = null);
						updateCommandForUI();
						break;
					}
				}
			}
			else if (Char.getMyChar().arrItemBag[indexSelect].upgrade > 11)
			{
				if (itemSplit == null)
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				else
				{
					Item item = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = item;
				}
				Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
			}
			else
			{
				GameCanvas.startOKDlg(mResources.CAN_NOT_DICHCHUYEN);
			}
		}
		catch (Exception)
		{
		}
	}

	private void actTinhLuyenMoveOut()
	{
		Item item = getItemFocus(44);
		arrItemSplit[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void doAutoSelect()
	{
		if (_autoTabIndex == 1) // Tự động tab
		{
			switch (indexRow)
			{
				case 0:
					Char.isAHP = !Char.isAHP;
					if (typeActive == 1)
					{
						Char.isAHP = false;
						InfoMe.addInfo(mResources.AOPENACC, 20, mFont.tahoma_7_yellow);
					}
					Char.isAMP = Char.isAHP;
					break;
				case 1:
					Char.isAFood = !Char.isAFood;
					if (typeActive == 1)
					{
						Char.isAFood = false;
						InfoMe.addInfo(mResources.AOPENACC, 20, mFont.tahoma_7_yellow);
					}
					break;
				case 2:
					autoReconnect = !autoReconnect;
					break;
			}
		}
		else if (_autoTabIndex == 2) // Nhặt đồ tab
		{
			switch (indexRow)
			{
				case 0:
					Char.isANoPick = !Char.isANoPick;
					if (Char.isANoPick)
					{
						Char.cfgLootGood = false;
						Char.cfgLootAll = false;
						Char.cfgLootById = false;
					}
					else if (!Char.cfgLootGood && !Char.cfgLootAll && !Char.cfgLootById)
					{
						Char.cfgLootGood = true;
					}
					break;
				case 1:
					Char.isANoPick = false;
					Char.cfgLootGood = !Char.cfgLootGood;
					if (Char.cfgLootGood) Char.cfgLootAll = false;
					break;
				case 2:
					Char.isANoPick = false;
					Char.cfgLootById = !Char.cfgLootById;
					break;
				case 3:
					HutVatPham = !HutVatPham;
					break;
				case 4:
					cfgAutoSellItem = !cfgAutoSellItem;
					break;
			}
		}
		SaveAutoSettings();
	}

	private void doviewCardsInfo()
	{
		short[] cards = arrItemSprin;
		if (cards != null && indexSelect >= 0 && indexSelect < cards.Length)
		{
			ItemTemplate tpl = ItemTemplates.get(cards[indexSelect]);
			if (tpl != null)
			{
				Item item = new Item();
				item.template = tpl;
				updateItemInfo(38, item);
			}
		}
	}

	private void sortItemStand()
	{
		if (typeSortLevel == 0 && typeSortPrice == 0 && typeSortName == 0)
		{
			return;
		}
		for (int i = 0; i < arrItemStands.Length - 1; i++)
		{
			for (int j = i + 1; j < arrItemStands.Length; j++)
			{
				if (typeSortPrice == 1)
				{
					if (arrItemStands[i].price < arrItemStands[j].price)
					{
						ItemStands itemStands = arrItemStands[i];
						arrItemStands[i] = arrItemStands[j];
						arrItemStands[j] = itemStands;
					}
				}
				else if (typeSortPrice == 2 && arrItemStands[i].price > arrItemStands[j].price)
				{
					ItemStands itemStands2 = arrItemStands[i];
					arrItemStands[i] = arrItemStands[j];
					arrItemStands[j] = itemStands2;
				}
				if (typeSortName == 1)
				{
					if (!arrItemStands[i].item.template.name.Equals(arrItemStands[j].item.template.name) && arrItemStands[i].item.template.name.CompareTo(arrItemStands[j].item.template.name) > 0)
					{
						ItemStands itemStands3 = arrItemStands[i];
						arrItemStands[i] = arrItemStands[j];
						arrItemStands[j] = itemStands3;
					}
				}
				else if (typeSortName == 2 && !arrItemStands[i].item.template.name.Equals(arrItemStands[j].item.template.name) && arrItemStands[i].item.template.name.CompareTo(arrItemStands[j].item.template.name) < 0)
				{
					ItemStands itemStands4 = arrItemStands[i];
					arrItemStands[i] = arrItemStands[j];
					arrItemStands[j] = itemStands4;
				}
				if (typeSortLevel == 1)
				{
					if (arrItemStands[i].item.template.level < arrItemStands[j].item.template.level)
					{
						ItemStands itemStands5 = arrItemStands[i];
						arrItemStands[i] = arrItemStands[j];
						arrItemStands[j] = itemStands5;
					}
				}
				else if (typeSortLevel == 2 && arrItemStands[i].item.template.level > arrItemStands[j].item.template.level)
				{
					ItemStands itemStands6 = arrItemStands[i];
					arrItemStands[i] = arrItemStands[j];
					arrItemStands[j] = itemStands6;
				}
			}
		}
	}

	private void domenuSortItemStand()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT_BY_PRICE, 150411));
		myVector.addElement(new Command(mResources.SORT_BY_NAME, 150412));
		myVector.addElement(new Command(mResources.SORT_BY_LEVEL, 150413));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuItemStand()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT, 15041));
		myVector.addElement(new Command(mResources.BUY, 15042));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void doStandToBag()
	{
		Char.getMyChar().arrItemBag[itemSell.indexUI] = itemSell;
		itemSell = null;
		left = (center = null);
	}

	private void doBagToStand()
	{
		Item item = Char.getMyChar().arrItemBag[indexSelect];
		if (item != null)
		{
			if (item.isLock || item.isExpires)
			{
				GameCanvas.startOKDlg(mResources.ONLY_NO_EXPIRE);
				return;
			}
			if (itemSell == null)
			{
				itemSell = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				return;
			}
			item = Char.getMyChar().arrItemBag[indexSelect];
			Char.getMyChar().arrItemBag[indexSelect] = null;
			Char.getMyChar().arrItemBag[itemSell.indexUI] = itemSell;
			itemSell = item;
		}
	}

	private void actClanStoreBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 140191));
		myVector.addElement(new Command(mResources.BUYS, 140192));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuErrorAdim()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BAG_CODE, null, 120081, null));
		myVector.addElement(new Command(mResources.CARD, null, 12007, null));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuClanConfig()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLAN_MENU[0] + ": " + ((!isViewClanMemOnline) ? mResources.ON : mResources.OFF), 140071));
		myVector.addElement(new Command(mResources.CLAN_SORTTYPE, 140072));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuEnemieLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLAN_MENU[0] + ": " + ((!isViewClanMemOnline) ? mResources.ON : mResources.OFF), 140071));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void doShowErrorInput()
	{
		if (step == 1)
		{
			GameCanvas.input2Dlg.setTitle(mResources.CARD_TYPE, mResources.CARD_MONEY);
			GameCanvas.input2Dlg.show(mResources.INPUT_CARDTYPE_MONEY, new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null), new Command(mResources.NEXT, null, 120071, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
		}
		else
		{
			GameCanvas.input2Dlg.setTitle(mResources.CARD_SERI, mResources.CARD_TIME);
			GameCanvas.input2Dlg.show(mResources.INPUT_CARDSERI_TIME, new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null), new Command(mResources.OK, null, 120072, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
		}
	}

	public void actRemoveWaitAcceptFriend(string strFWname)
	{
		for (int i = 0; i < vFriend.size(); i++)
		{
			Friend friend = (Friend)vFriend.elementAt(i);
			if (friend.friendName.Equals(strFWname) && friend.type == 4)
			{
				vFriend.removeElementAt(i);
				break;
			}
		}
		for (int j = 0; j < vFriendWait.size(); j++)
		{
			Friend friend2 = (Friend)vFriendWait.elementAt(j);
			if (friend2.friendName.Equals(strFWname))
			{
				vFriendWait.removeElementAt(j);
				break;
			}
		}
	}

	private void actItemConvertMoveOut2()
	{
		Item item = null;
		item = arrItemConvert[2];
		arrItemConvert[2] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actConvertLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdConvertMoveOut);
		for (int i = 0; i < arrItemConvert.Length; i++)
		{
			if (arrItemConvert[i] == null)
			{
				left = null;
				break;
			}
			if (i == arrItemConvert.Length - 1)
			{
				myVector.addElement(new Command(mResources.BEGIN, 140131));
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actConvertMoveOut()
	{
		Item item = arrItemConvert[indexSelect];
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		arrItemConvert[indexSelect] = null;
		left = (center = null);
		updateCommandForUI();
	}

	private void Convert()
	{
		GameCanvas.endDlg();
		Service.gI().doConvertUpgrade(arrItemConvert[0].indexUI, arrItemConvert[1].indexUI, arrItemConvert[2].indexUI);
	}

	public void convert(int index)
	{
		if (arrItemConvert[index] == null)
		{
			arrItemConvert[index] = Char.getMyChar().arrItemBag[indexSelect];
			Char.getMyChar().arrItemBag[indexSelect] = null;
		}
		else
		{
			Item item = Char.getMyChar().arrItemBag[indexSelect];
			Char.getMyChar().arrItemBag[indexSelect] = null;
			Char.getMyChar().arrItemBag[arrItemConvert[index].indexUI] = arrItemConvert[index];
			arrItemConvert[index] = item;
		}
		left = (center = null);
		updateCommandForUI();
	}

	private void actConvert_HanhTrang()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
		{
			if (Char.getMyChar().arrItemBag[indexSelect].upgrade > 0)
			{
				convert(0);
			}
			else
			{
				convert(1);
			}
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].template.id == 269 || Char.getMyChar().arrItemBag[indexSelect].template.id == 270 || Char.getMyChar().arrItemBag[indexSelect].template.id == 271)
		{
			convert(2);
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_CONVERT, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actItemConvertMoveOut()
	{
		Item item = null;
		item = arrItemConvert[indexSelect];
		arrItemConvert[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actStoreFashionBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 130021));
		myVector.addElement(new Command(mResources.BUYS, 130022));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuClanNotice()
	{
		MyVector myVector = new MyVector();
		if (Char.getMyChar().ctypeClan == 3 || Char.getMyChar().ctypeClan == 4)
		{
			if (indexTitle == 1)
			{
				myVector.addElement(new Command(mResources.CLAN_MENU[8], 140044));
			}
			myVector.addElement(new Command(mResources.CLAN_MENU[2], 140041));
			myVector.addElement(new Command(mResources.CLAN_MENU[5], 140042));
			if (Char.getMyChar().ctypeClan == 4)
			{
				myVector.addElement(new Command(mResources.CLAN_MENU[4], 140043));
			}
			myVector.addElement(new Command(mResources.CHAR_ORDER[10] + ": " + ((!isViewClanInvite) ? mResources.ON : mResources.OFF), 11000665));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void domenuFindTeam()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.REFRESH, 110452));
		if (vPtMap.size() > 0)
		{
			myVector.addElement(new Command(mResources.INPUT_TEAM, 110451));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void domenuClanPermission()
	{
		Member member = (Member)vClan.elementAt(indexRow);
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CLANS[1], 140091, member.name));
		myVector.addElement(new Command(mResources.CLANS[2], 140092, member.name));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void viewMemberClanInfo()
	{
		if (indexRow >= 0 && indexRow < vClan.size())
		{
			Member member = curMemberSelected();
			if (member != null && !member.name.Equals(string.Empty))
			{
				Service.gI().viewInfo(member.name);
				isPaintClan = false;
				gI().resetButton();
			}
		}
	}

	private void domenuFindTeamCenter()
	{
		Party party = (Party)vPtMap.elementAt(indexRow);
		if (party != null && !Char.getMyChar().cName.Equals(party.name))
		{
			MyVector myVector = new MyVector();
			myVector.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, party.name));
			myVector.addElement(new Command(mResources.CHAT, 12002, party.name));
			myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, party.name));
			GameCanvas.menu.startAt(myVector, 3);
		}
	}

	private void domenuClanLeader()
	{
		Member member = curMemberSelected();
		MyVector myVector = new MyVector();
		if (Char.getMyChar().ctypeClan == 4)
		{
			if (member.type != 4)
			{
				if (member.type != 3 && member.type != 2)
				{
					myVector.addElement(new Command(mResources.SET_TYPE_CLAN, 14009, member.name));
				}
				else
				{
					myVector.addElement(new Command(mResources.CLEAR_TYPE_CLAN, 140093, member.name));
				}
				if (TileMap.mapID == 98 || TileMap.mapID == 104)
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[7], 140096, member.name));
				}
				else
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[6], 140095, member.name));
				}
				myVector.addElement(new Command(mResources.FIRED_CLAN, 140094, member.name));
			}
			myVector.addElement(new Command(mResources.CONFIG, 14007));
		}
		else if (Char.getMyChar().ctypeClan == 3)
		{
			if (member.type != 4 && !member.name.Equals(Char.getMyChar().cName))
			{
				myVector.addElement(new Command(mResources.FIRED_CLAN, 140094, member.name));
				if (TileMap.mapID == 98 || TileMap.mapID == 104)
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[7], 140096, member.name));
				}
				else
				{
					myVector.addElement(new Command(mResources.CLAN_MENU[6], 140095, member.name));
				}
			}
			myVector.addElement(new Command(mResources.CONFIG, 14007));
			myVector.addElement(new Command(mResources.CLAN_MENU[1], 14008, member.name));
		}
		else
		{
			myVector.addElement(new Command(mResources.CONFIG, 14007));
			myVector.addElement(new Command(mResources.CLAN_MENU[1], 14008, member.name));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private bool isHaveVanBienLenh()
	{
		for (int i = 0; i < Char.getMyChar().arrItemBag.Length; i++)
		{
			Item item = Char.getMyChar().arrItemBag[i];
			if (item != null && item.template.id == 279 && item.template.level <= Char.getMyChar().clevel)
			{
				return true;
			}
		}
		return false;
	}

	private void actSetClanCommand(string mName)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CHAR_ORDER[6], 110805));
		myVector.addElement(new Command(mResources.CHAT, 12002, mName));
		myVector.addElement(new Command(mResources.PT, 110791, mName));
		myVector.addElement(new Command(mResources.MOVETO, 14020, mName));
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, mName));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void doCharFocusList()
	{
		MyVector filtered = getFilteredCharsInMap();
		if (indexRow >= 0 && indexRow < filtered.size())
		{
			Char obj = (Char)filtered.elementAt(indexRow);
			if (obj != null && !obj.isNhanbanz())
			{
				cLastFocusID = obj.charID;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().deFocusNPC();
				Char.getMyChar().itemFocus = null;
				Char.isManualFocus = true;
				isPaintCharInMap = false;
				Char.getMyChar().charFocus = obj;
			}
		}
		resetButton();
	}

	private void actBuyItemLeft2()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT, 110221));
		myVector.addElement(new Command(mResources.GETINMONEY, 11050));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actBuyItemUILeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SORT, 11048));
		myVector.addElement(new Command(mResources.GETOUTMONEY, 11049));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actgetLuyenThachItems()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 || Char.getMyChar().arrItemBag[indexSelect].template.id == 455 || Char.getMyChar().arrItemBag[indexSelect].template.id == 456)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 && Char.getMyChar().arrItemBag[indexSelect].template.id < 10)
			{
				GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH5);
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = ((arrItemUpPeal[12] != null) ? 1 : 0);
			for (int i = 0; i < arrItemUpPeal.Length; i++)
			{
				if (arrItemUpPeal[i] != null && arrItemUpPeal[i].template.type != 26)
				{
					num = arrItemUpPeal[i].template.id;
					num2++;
				}
			}
			for (int j = 0; j < arrItemUpPeal.Length; j++)
			{
				if (arrItemUpPeal[j] != null)
				{
					continue;
				}
				if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26)
				{
					if (arrItemUpPeal[12] == null)
					{
						arrItemUpPeal[12] = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
					}
					else
					{
						Item item = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[arrItemUpPeal[12].indexUI] = arrItemUpPeal[12];
						arrItemUpPeal[12] = item;
					}
				}
				else if (num > 0 && Char.getMyChar().arrItemBag[indexSelect].template.id != num)
				{
					GameCanvas.startOKDlg(mResources.ONLY_LUYENTHACH6);
				}
				else if ((num3 == 1 && num2 >= 3) || num2 >= 9)
				{
					GameCanvas.startOKDlg(mResources.MAX_LUYENTHACH1);
				}
				else
				{
					arrItemUpPeal[j] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				left = (center = null);
				updateCommandForUI();
				return;
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.id == 457)
			{
				GameCanvas.msgdlg.setInfo(mResources.ONLY_LUYENTHACH1, null, new Command(mResources.CLOSE, 2), null);
			}
			else
			{
				GameCanvas.msgdlg.setInfo(mResources.ONLY_LUYENTHACH2, null, new Command(mResources.CLOSE, 2), null);
			}
			GameCanvas.msgdlg.show();
		}
	}

	private void actUpPearlItems()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26)
		{
			for (int i = 0; i < arrItemUpPeal.Length; i++)
			{
				if (arrItemUpPeal[i] == null)
				{
					arrItemUpPeal[i] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_CRYSTAL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actUpPearlMoveOut()
	{
		Item item = getItemFocus(11);
		arrItemUpPeal[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actLuyenThachSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVEOUT, 111071));
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			if (arrItemUpPeal[i] != null)
			{
				myVector.addElement(new Command(mResources.BEGIN, 1600));
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actUpPearlSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVEOUT, 111071));
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			if (arrItemUpPeal[i] != null)
			{
				myVector.addElement(new Command(mResources.BEGIN, 11062));
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSplitItemBag()
	{
		try
		{
			if (isPaintTinhluyen)
			{
				if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody() || Char.getMyChar().arrItemBag[indexSelect].isTypeMounts() || Char.getMyChar().arrItemBag[indexSelect].template.id == 455 || Char.getMyChar().arrItemBag[indexSelect].template.id == 456 || Char.getMyChar().arrItemBag[indexSelect].template.id == 457)
				{
					if (Char.getMyChar().arrItemBag[indexSelect].template.id == 455 || Char.getMyChar().arrItemBag[indexSelect].template.id == 456 || Char.getMyChar().arrItemBag[indexSelect].template.id == 457)
					{
						if (arrItemSplit == null)
						{
							arrItemSplit = new Item[24];
						}
						for (int i = 0; i < arrItemSplit.Length; i++)
						{
							if (arrItemSplit[i] == null)
							{
								arrItemSplit[i] = Char.getMyChar().arrItemBag[indexSelect];
								Char.getMyChar().arrItemBag[indexSelect] = null;
								left = (center = null);
								updateCommandForUI();
								break;
							}
							if (i == arrItemSplit.Length - 1)
							{
								GameCanvas.startOKDlg(mResources.CRYSTAL_FULL);
							}
						}
						return;
					}
					ItemOption itemOption = null;
					for (int j = 0; j < Char.getMyChar().arrItemBag[indexSelect].options.size(); j++)
					{
						itemOption = (ItemOption)Char.getMyChar().arrItemBag[indexSelect].options.elementAt(j);
						if (itemOption.optionTemplate.id == 85)
						{
							break;
						}
						itemOption = null;
					}
					if (itemOption != null && itemOption.param >= 9)
					{
						GameCanvas.startOKDlg(mResources.MAX_TINHLUYEN);
						return;
					}
					if (itemSplit == null)
					{
						itemSplit = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
					}
					else
					{
						Item item = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
						itemSplit = item;
					}
					Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
				}
				else
				{
					GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_TINHLUYEN, null, new Command(mResources.CLOSE, 2), null);
					GameCanvas.msgdlg.show();
				}
			}
			else if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody() && Char.getMyChar().arrItemBag[indexSelect].upgrade > 0)
			{
				if (itemSplit == null)
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				else
				{
					Item item2 = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
					itemSplit = item2;
				}
				if (itemSplit != null)
				{
					int num = 0;
					if (itemSplit.isTypeClothe())
					{
						for (int k = 0; k < itemSplit.upgrade; k++)
						{
							num += upClothe[k];
						}
					}
					else if (itemSplit.isTypeAdorn())
					{
						for (int l = 0; l < itemSplit.upgrade; l++)
						{
							num += upAdorn[l];
						}
					}
					else if (itemSplit.isTypeWeapon())
					{
						for (int m = 0; m < itemSplit.upgrade; m++)
						{
							num += upWeapon[m];
						}
					}
					num /= 2;
					int num2 = 0;
					arrItemSplit = new Item[24];
					for (int num3 = crystals.Length - 1; num3 >= 0; num3--)
					{
						if (num >= crystals[num3])
						{
							arrItemSplit[num2] = new Item();
							arrItemSplit[num2].typeUI = 3;
							arrItemSplit[num2].template = ItemTemplates.get((short)num3);
							arrItemSplit[num2].isLock = itemSplit.isLock;
							arrItemSplit[num2].expires = -1L;
							num -= crystals[num3];
							num3++;
							num2++;
						}
					}
				}
				left = (center = null);
				updateCommandForUI();
			}
			else
			{
				GameCanvas.msgdlg.setInfo(mResources.ONLY_BODY, null, new Command(mResources.CLOSE, 2), null);
				GameCanvas.msgdlg.show();
			}
		}
		catch (Exception)
		{
			GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_TINHLUYEN, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actSplitItem()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdSplitMoveOut);
		if (itemSplit != null)
		{
			myVector.addElement(new Command(mResources.BEGIN, 111031));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actUpgrade_HanhTrang()
	{
		Item sel = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length)
			? Char.getMyChar().arrItemBag[indexSelect]
			: null;
		if (sel == null)
		{
			return;
		}
		if (AutoUpgrade.CanAutoUpgradeItem(sel))
		{
			MyVector menu = new MyVector();
			menu.addElement(new Command("Đập tay", 111021));
			menu.addElement(new Command("Auto đập", 111022, sel));
			GameCanvas.menu.startAt(menu, 0);
			return;
		}
		actUpgrade_HanhTrang_Manual();
	}

	private void actUpgrade_HanhTrang_Manual()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.level < 10 || Char.getMyChar().arrItemBag[indexSelect].template.type >= 10)
			{
				GameCanvas.msgdlg.setInfo(mResources.BODY_NOTUPGRADE, null, new Command(mResources.CLOSE, 2), null);
				GameCanvas.msgdlg.show();
				return;
			}
			if (Char.getMyChar().arrItemBag[indexSelect].upgrade >= Char.getMyChar().arrItemBag[indexSelect].getUpMax())
			{
				GameCanvas.msgdlg.setInfo(mResources.BODY_MAXUPGRADE, null, new Command(mResources.CLOSE, 2), null);
				GameCanvas.msgdlg.show();
				return;
			}
			if (itemUpGrade == null)
			{
				itemUpGrade = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
			else
			{
				Item item = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
				itemUpGrade = item;
			}
			left = (center = null);
			updateCommandForUI();
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 || Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
			{
				for (int i = 0; i < arrItemUpGrade.Length; i++)
				{
					if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 28)
					{
						Item item2 = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[arrItemUpGrade[i].indexUI] = arrItemUpGrade[i];
						arrItemUpGrade[i] = item2;
						return;
					}
				}
			}
			for (int j = 0; j < arrItemUpGrade.Length; j++)
			{
				if (arrItemUpGrade[j] == null)
				{
					arrItemUpGrade[j] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_UPGRADE, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actItemUpgradeMoveOut()
	{
		Item item = getItemFocus(10);
		arrItemUpGrade[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actUpgradeBag()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVEOUT, 111001));
		if (itemUpGrade != null)
		{
			for (int i = 0; i < arrItemUpGrade.Length; i++)
			{
				if (arrItemUpGrade[i] != null)
				{
					myVector.addElement(new Command(mResources.BEGIN, 110981));
					break;
				}
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actUpgradeLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdUpgradeMoveOut);
		for (int i = 0; i < arrItemUpGrade.Length; i++)
		{
			if (arrItemUpGrade[i] != null)
			{
				myVector.addElement(new Command(mResources.BEGIN, 110981));
				break;
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBuyLeft(Item itemBuy)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110921, itemBuy));
		myVector.addElement(new Command(mResources.BUYS, 110922, itemBuy));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTrangBiRight()
	{
		indexMenu = 0;
		isPaintInfoMe = false;
		left = menu;
		right = cmdFocus;
		center = null;
		resetButton();
		doMenuInforMe();
	}

	private void actBuyQuanNam(Item item)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110851));
		myVector.addElement(new Command(mResources.BUYS, 110852));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actdoUpPoint()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 110841));
		myVector.addElement(new Command(mResources.UPPOINTS, 110842));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTrangBiSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVETOBAG, 110821));
		if (!GameCanvas.isTouch)
		{
			if (indextabTrangbi == 0)
			{
				myVector.addElement(new Command(mResources.tbi2, 2003));
			}
			else
			{
				myVector.addElement(new Command(mResources.tbi1, 2003));
			}
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private SkillTemplate resolveSelectedSkillTemplate(object p)
	{
		if (p is SkillTemplate tpl)
		{
			return tpl;
		}
		Char myChar = Char.getMyChar();
		if (myChar != null && myChar.nClass != null && myChar.nClass.skillTemplates != null
			&& indexSelect >= 0 && indexSelect < myChar.nClass.skillTemplates.Length)
		{
			return myChar.nClass.skillTemplates[indexSelect];
		}
		return null;
	}

	private void actdoGan(SkillTemplate skillTemplate = null)
	{
		SkillTemplate tpl = skillTemplate ?? resolveSelectedSkillTemplate(null);
		if (tpl == null)
		{
			return;
		}
		Skill sk = Char.getMyChar().getSkill(tpl);
		if (sk == null)
		{
			InfoMe.addInfo("Kỹ năng chưa được học.", 20, mFont.tahoma_7_yellow);
			return;
		}
		if (sk.template != null && sk.template.maxPoint > 0 && sk.point <= 0)
		{
			InfoMe.addInfo("Cần cộng ít nhất 1 điểm kỹ năng trước khi gán.", 20, mFont.tahoma_7_yellow);
			return;
		}
		if (Main.isPC)
		{
			doSetOnScreenSkill(tpl);
			return;
		}
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ASSIGN_KEY[0], 110811, tpl));
		myVector.addElement(new Command(mResources.ASSIGN_KEY[1], 110812, tpl));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetPartyCommand(string partyName)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[0], 110801));
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[1], 110802));
		myVector.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, partyName));
		myVector.addElement(new Command(mResources.CHAR_ORDER[7], 12002, partyName));
		myVector.addElement(new Command(mResources.CHAR_ORDER[6], 110804));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actdoKyNang()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 140011));
		myVector.addElement(new Command(mResources.UPPOINTS, 140012));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetDeleteFriend(string friendName)
	{
		GameCanvas.startYesNoDlg(mResources.CONFIRM_REMOVE_FRIEND, new Command(mResources.YES, 1107921, friendName), new Command(mResources.NO, 1));
	}

	private void actSetFriendCommand()
	{
		Friend friend = (Friend)vFriend.elementAt(indexRow);
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, friend.friendName));
		myVector.addElement(new Command(mResources.CHAT, 12002, friend.friendName));
		if (friend.type == 4)
		{
			myVector.addElement(new Command(mResources.ACCEPT, 1107931, friend.friendName));
			myVector.addElement(new Command(mResources.CANCEL, 1107932, friend.friendName));
		}
		else
		{
			myVector.addElement(new Command(mResources.PT, 110791, friend.friendName));
			myVector.addElement(new Command(mResources.MOVETO, 14020, friend.friendName));
			myVector.addElement(new Command(mResources.DELETE, 110792, friend.friendName));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetRankedListCommand(sbyte index)
	{
		if (indexRow < 0 || indexRow >= vList.size())
		{
			return;
		}
		Ranked ranked = null;
		try
		{
			ranked = (Ranked)vList.elementAt(indexRow);
			string empty = string.Empty;
			empty = ((ranked == null) ? "raned=null" : ranked.name);
			Service.gI().requestRanked(index, empty);
			resetButton();
		}
		catch (Exception)
		{
		}
	}

	private void actSetDunListCommand()
	{
		if (indexRow >= 0 && indexRow < vList.size())
		{
			int id = ((DunItem)vList.elementAt(indexRow)).id;
			Service.gI().requestMatchInfo(id);
		}
	}

	private void actSetEnemiesCommand()
	{
		Friend friend = (Friend)vEnemies.elementAt(indexRow);
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CHAT, 12002, friend.friendName));
		myVector.addElement(new Command(mResources.PT, 11076, friend.friendName));
		myVector.addElement(new Command(mResources.MOVETO, 14020, friend.friendName));
		myVector.addElement(new Command(mResources.DELETE, 11077, friend.friendName));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actConfirmRemoveFriend(string strFriendNameDel)
	{
		GameCanvas.startYesNoDlg(mResources.CONFIRM_REMOVE_FRIEND, new Command(mResources.YES, 110771, strFriendNameDel), new Command(mResources.NO, 1));
	}

	private void actSendSMSRight()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actSendSMSLeft(short port, string syntax)
	{
		NinjaUtil.sendMsDK(syntax, port);
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actSaleItem()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SALE, 110721));
		myVector.addElement(new Command(mResources.SALES, 110722));
		myVector.addElement(new Command(mResources.SALEALL, 110723));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actRefresh_TeamLeader(Party pt)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.OUT_TEAM, 110701));
		if (!pt.isLock)
		{
			myVector.addElement(new Command(mResources.LOCK_TEAM, 110702));
		}
		else
		{
			myVector.addElement(new Command(mResources.UNLOCK_TEAM, 110703));
		}
		myVector.addElement(new Command("Cài tự duyệt", 110711));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actPartyAutoAcceptConfig()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command("Tự duyệt: " + (isAutoAcceptPartyRequest ? mResources.ON : mResources.OFF), 110704));
		myVector.addElement(new Command("Phái: " + getPartyAutoAcceptClassText(), 110705));
		myVector.addElement(new Command("Level từ: " + autoAcceptPartyMinLevel, 110706));
		myVector.addElement(new Command("Level đến: " + autoAcceptPartyMaxLevel, 110707));
		myVector.addElement(new Command("Cùng gia tộc: " + (autoAcceptPartySameClan ? mResources.ON : mResources.OFF), 110708));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actPartyAutoAcceptClassMenu()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command("Tất cả phái", 110714, -1));
		int num = (nClasss == null) ? 7 : nClasss.Length;
		for (int i = 0; i < num && i < 7; i++)
		{
			string text = (nClasss != null && nClasss[i] != null) ? nClasss[i].name : ("Phái " + i);
			myVector.addElement(new Command(text, 110714, i));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actSetPartyAutoAcceptLevel(bool isMin)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		GameCanvas.endDlg();
		try
		{
			if (text.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				return;
			}
			int num = int.Parse(text);
			if (num <= 0 || num > 200)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				return;
			}
			if (isMin)
			{
				autoAcceptPartyMinLevel = num;
				if (autoAcceptPartyMinLevel > autoAcceptPartyMaxLevel)
				{
					autoAcceptPartyMaxLevel = autoAcceptPartyMinLevel;
				}
			}
			else
			{
				autoAcceptPartyMaxLevel = num;
				if (autoAcceptPartyMaxLevel < autoAcceptPartyMinLevel)
				{
					autoAcceptPartyMinLevel = autoAcceptPartyMaxLevel;
				}
			}
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
		}
		catch (Exception)
		{
			GameCanvas.startOKDlg(mResources.INVALID_NUM);
		}
	}

	private void actOpenWebCancel()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actOpenWeb(string url)
	{
		NinjaUtil.downloadGame(url);
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actConfirmUpgrade()
	{
		GameCanvas.endDlg();
		Service.gI().upgradeItem(itemUpGrade, arrItemUpGrade, isPaintUpGradeGold);
	}

	private void actSaleConfirm(Item item)
	{
		GameCanvas.endDlg();
		Service.gI().saleItem(item.indexUI, 1);
	}

	private void actdoMiniInfo()
	{
		indexMenu = 0;
		isPaintInfoMe = false;
		resetButton();
		// if (currentCharViewInfo.charID == Char.getMyChar().charID)
		// {
		// 	doMenuInforMe();
		// }
	}

	private void actdoChooseSkill()
	{
		if (selectedIndexSkill >= 0 && selectedIndexSkill < onScreenSkill.Length)
		{
			Skill skill = onScreenSkill[selectedIndexSkill];
			doUseSkill(skill, false, true);
		}
	}

	private void doActionSaleOk(Item item)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (!text.Trim().Equals(string.Empty))
		{
			int num = 0;
			try
			{
				num = int.Parse(text);
			}
			catch (Exception)
			{
				GameCanvas.inputDlg.hide();
				return;
			}
			if (num <= 0)
			{
				GameCanvas.inputDlg.hide();
				return;
			}
			if (num > item.quantity)
			{
				GameCanvas.startOKDlg(mResources.NOT_ENOUGH_QUANTITY);
				return;
			}
			GameCanvas.inputDlg.hide();
			GameCanvas.startYesNoDlg(mResources.CONFIRMSALEITEM, new Command(mResources.YES, 11058, item), new Command(mResources.NO, 1));
		}
	}

	private void doActionBuy(Item item)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_INPUT_QUANTITY, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num <= 0)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		Service.gI().buyItem(item.typeUI, item.indexUI, num);
		GameCanvas.inputDlg.hide();
	}

	private void doOpenUIZone()
	{
		int num = indexSelect;
		resetButton();
		indexItemUse = num;
		Service.gI().openUIZone();
	}

	private void doItemChangeMap(Item itemBag)
	{
		MyVector myVector = new MyVector();
		for (int i = 1; i < mResources.TELEPORT[3].Length; i++)
		{
			myVector.addElement(new Command(mResources.TELEPORT[3][i], 110531, itemBag));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void doShowBlockMessageMenu()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BLOCK_GLOBAL_CHAT + ((!ChatManager.blockGlobalChat) ? mResources.OFF : mResources.ON), 120061));
		myVector.addElement(new Command(mResources.BLOCK_PRIVATE_CHAT + ((!ChatManager.blockPrivateChat) ? mResources.OFF : mResources.ON), 120062));
		GameCanvas.menu.startAt(myVector, 0);
	}




	private void actOpenAlertURL()
	{
		GameMidlet.flatForm(alertURL);
	}

	private void actUseItem()
	{
		GameCanvas.endDlg();
		Service.gI().useItem(indexSelect);
	}

	private void actBoxSort()
	{
		Service.gI().boxSort();
	}

	private void actCreateTeam()
	{
		Service.gI().createParty();
	}

	private void actRefreshFindTeam()
	{
		Service.gI().openFindParty();
	}

	private void actInputTeam()
	{
		if (indexRow >= 0 && indexRow < vPtMap.size())
		{
			Party party = (Party)vPtMap.elementAt(indexRow);
			if (party != null)
			{
				Service.gI().pleaseInputParty(party.name);
			}
		}
	}

	private void actsubMenuOrder_PK(int type)
	{
		switch (type)
		{
		case 1:
			Service.gI().changePk(0);
			break;
		case 2:
			Service.gI().changePk(Char.PK_NHOM);
			break;
		case 3:
			Service.gI().changePk(3);
			break;
		}
	}

	private void actCoinIn()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num > 10000000000000L)
		{
			num = 10000000000000L;
		}
		if (Char.getMyChar().xu <= 0L || num > Char.getMyChar().xu)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_IN);
			return;
		}
		Service.gI().boxCoinIn(num);
		GameCanvas.inputDlg.hide();
	}

	private void actionCoinTradeAccept()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (coinTrade + num > 1000000000000L)
		{
			GameCanvas.startOKDlg("Số Xu giao dịch tối đa 1.000.000.000.000 Xu!");
			return;
		}
		if (Char.getMyChar().xu <= 0L || num > Char.getMyChar().xu)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_IN1);
			return;
		}
		coinTrade += num;
		Char.getMyChar().xu -= num;
		GameCanvas.inputDlg.hide();
	}

	private void actCoinOut()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num > 10000000000000L)
		{
			num = 10000000000000L;
		}
		if (Char.getMyChar().xuInBox <= 0L || num > Char.getMyChar().xuInBox)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_OUT);
			return;
		}
		Service.gI().boxCoinOut(num);
		GameCanvas.inputDlg.hide();
	}

	private void actsubMenuOrder()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.PKS[0], 11000651));
		myVector.addElement(new Command(mResources.PKS[1], 11000652));
		myVector.addElement(new Command(mResources.PKS[3], 11000653));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actOrder()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ACTIONS[6], 1100067));
		myVector.addElement(new Command(mResources.ACTIONS[3], 1100062));
		myVector.addElement(new Command(mResources.ACTIONS[1], 1100063));
		myVector.addElement(new Command(mResources.ACTIONS[2], 1100064));
		myVector.addElement(new Command(mResources.ACTIONS[0], 1100065));
		myVector.addElement(new Command(mResources.ACTIONS[7], 1100068));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actrightItemInfo()
	{
		doCloseItemInfo();
		if (right != null)
		{
			right.performAction();
		}
	}

	private void actleftItemInfo()
	{
		doCloseItemInfo();
		if (left != null)
		{
			left.performAction();
		}
	}

	private void actmenuAttack(int idAction)
	{
		if (Char.getMyChar().charFocus != null && !Char.getMyChar().charFocus.isNhanbanz())
		{
			switch (idAction)
			{
			case 1:
				Service.gI().addParty(Char.getMyChar().charFocus.cName);
				break;
			case 2:
				Service.gI().tradeInvite(Char.getMyChar().charFocus.charID);
				break;
			case 3:
				Service.gI().testInvite(Char.getMyChar().charFocus.charID);
				break;
			case 4:
				Service.gI().addCuuSat(Char.getMyChar().charFocus.charID);
				break;
			case 5:
				doRescuedOtherChar(Char.getMyChar().charFocus.charID);
				break;
			case 6:
				Service.gI().addFriend(Char.getMyChar().charFocus.cName);
				break;
			case 7:
				Service.gI().viewInfo(Char.getMyChar().charFocus.cName);
				gI().resetButton();
				break;
			case 8:
				Service.gI().clanInvite(Char.getMyChar().charFocus.charID);
				break;
			case 9:
				Service.gI().clanPlease(Char.getMyChar().charFocus.charID);
				break;
			case 10:
				Char.isAResuscitate = !Char.isAResuscitate;
				Char.aCID = Char.getMyChar().charFocus.charID;
				break;
			}
		}
	}

	public void doRescuedOtherChar(int charID)
	{
		if (mSystem.currentTimeMillis() - timeLastBuff > 500)
		{
			Service.gI().buffLive(charID);
			timeLastBuff = mSystem.currentTimeMillis();
		}
		if ((TileMap.tileTypeAtPixel(Char.getMyChar().cx, Char.getMyChar().cy) & TileMap.T_TOP) == TileMap.T_TOP)
		{
			Char.getMyChar().setSkillPaint(sks[49], 0);
		}
		else
		{
			Char.getMyChar().setSkillPaint(sks[49], 1);
		}
	}

	private void actMenu41()
	{
		GameCanvas.startWaitDlg();
		ChatManager.gI().clear();
		Session_ME.gI().close();
		Timer.setTimer(null, 9999, 1000L);
	}

	private void actMenu4()
	{
		GameCanvas.startYesNoDlg(mResources.DOYOUWANTEXIT2, new Command(mResources.YES, 1100041), new Command(mResources.NO, 1));
	}

	private void actDead()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.DIES[1], 110381));
		myVector.addElement(new Command(mResources.DIES[2], 110382));
		myVector.addElement(new Command((TileMap.mapID == 185 || TileMap.mapID == 186) ? "Hồi sinh tại chỗ (100 lượng)" : "Hồi sinh tại chỗ (5 lượng)", 110383)); // GKK-PATCH
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actBagSortItem()
	{
		Service.gI().bagSort();
	}

	private void actTradeMoveOut()
	{
		Item item = arrItemTradeMe[indexSelect];
		arrItemTradeMe[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	private void actSplitMoveOut()
	{
		Item item = itemSplit;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		itemSplit = null;
		if (isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
		{
			return;
		}
		if (arrItemSplit != null)
		{
			for (int i = 0; i < arrItemSplit.Length; i++)
			{
				arrItemSplit[i] = null;
			}
		}
		left = (center = null);
		updateCommandForUI();
	}

	private void actUpgradeMoveOut()
	{
		Item item = itemUpGrade;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		itemUpGrade = null;
		left = (center = null);
		updateCommandForUI();
	}

	private void actTradeAccept()
	{
		Service.gI().tradeAccept();
		typeTrade = 2;
		if (gI().typeTrade >= 2 && gI().typeTradeOrder >= 2)
		{
			InfoDlg.showWait();
		}
	}

	private void actTradeLock()
	{
		Service.gI().tradeItemLock(coinTrade, arrItemTradeMe);
		typeTrade = 1;
		if (gI().typeTrade == 1 && gI().typeTradeOrder == 1)
		{
			gI().timeTrade = (int)(mSystem.getCurrentTimeMillis() / 1000 + 5);
		}
		left = cmdTradeAccept;
	}

	private void actTradeViewItemInfo()
	{
		Item item = arrItemTradeMe[indexSelect];
		updateItemInfo(3, item);
	}

	private void actTradeSelectItem()
	{
		if (!Char.getMyChar().arrItemBag[indexSelect].isLock)
		{
			for (int i = 0; i < arrItemTradeMe.Length; i++)
			{
				if (arrItemTradeMe[i] == null)
				{
					arrItemTradeMe[i] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.TRADE_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_NO_LOCK, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void actTradeSelectInBag()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdTradeSelectItem);
		myVector.addElement(cmdTradeSendMoney);
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTradeSelectInList()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdTradeMoveOut);
		if (typeTrade == 0)
		{
			myVector.addElement(cmdTradeLock);
		}
		else if (typeTrade == 1 && typeTradeOrder >= 1 && timeTrade - mSystem.getCurrentTimeMillis() / 1000 <= 0)
		{
			myVector.addElement(cmdTradeAccept);
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBagUseItem()
	{
		try
		{
			Item item = getItemFocus(3);
			if (item.template.gender != 2 && item.template.gender != Char.getMyChar().cgender)
			{
				GameCanvas.msgdlg.setInfo(mResources.BODY_ERROR, null, new Command(mResources.CLOSE, 1), null);
				GameCanvas.msgdlg.show();
			}
			else if (item.template.level > Char.getMyChar().clevel)
			{
				GameCanvas.msgdlg.setInfo(mResources.LEVEL_ENOUGH, null, new Command(mResources.CLOSE, 1), null);
				GameCanvas.msgdlg.show();
			}
			else if ((item.isTypeBody() || item.isTypeMounts()) && !item.isLock)
			{
				GameCanvas.startYesNoDlg(mResources.LOCKITEM, new Command(mResources.YES, 11051, null), new Command(mResources.NO, 1));
			}
			else if (item.template.id == 35 || item.template.id == 37)
			{
				MyVector myVector = new MyVector();
				for (int i = 0; i < 3; i++)
				{
					myVector.addElement(new Command(mResources.TELEPORT[i][0], 11052, item));
				}
				myVector.addElement(new Command(mResources.TELEPORT[3][0], 11053, item));
				myVector.addElement(new Command(mResources.TELEPORT[4][0], 11054));
				GameCanvas.menu.startAt(myVector, 3);
			}
			else if (item.template.id == 514)
			{
				GameCanvas.endDlg();
				GameCanvas.input2Dlg.setTitle("Đến: ", "Lời chúc: ");
				GameCanvas.input2Dlg.show("Chúc tết", new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command("Gửi", GameCanvas.instance, 1608, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
			}
			else if (item.template.id == 515)
			{
				GameCanvas.endDlg();
				GameCanvas.input2Dlg.setTitle("Đến: ", "Lời chúc: ");
				GameCanvas.input2Dlg.show("Chúc tết", new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command("Gửi", GameCanvas.instance, 16081, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
			}
			else
			{
				Service.gI().useItem(indexSelect);
			}
		}
		catch (Exception)
		{
		}
	}

	private void actBagUseAllItem()
    {
        Handle.acUse = true;
        Item var0;
        if ((var0 = getItemFocus(3)) != null)
        {

            StartAutoUseThread(var0);


        }
        else
        {
            Handle.acUse = false;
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
        new Thread(() => X6AutoUse.atcAutoUse(item)).Start();
    }

	private void actBagThrowItem()
	{
		if (Char.getMyChar().arrItemBag[indexSelect] != null)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].isLock)
			{
				InfoMe.addInfo(mResources.ITEM_LOCK);
			}
			else
			{
				GameCanvas.startYesNoDlg(mResources.REMOVEVP, new Command(mResources.YES, 2001), new Command(mResources.NO, 2002));
			}
		}
	}

	private void actBagViewItemInfo()
	{
		if (indexTitle == 1)
		{
			Item item = getItemFocus(3);
			if (GameCanvas.isTouchControlLargeScreen)
			{
				updateItemInfo(3, item, cmdBagUseItem, null);
			}
			else
			{
				updateItemInfo(3, item, null, null);
			}
		}
	}

		private void actBagSelectItem()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(cmdBagUseItem);

		Item bagItem = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
		if (bagItem != null)
		{
			if (checkAutouse((int)bagItem.template.id))
			{
				myVector.addElement(new Command("Tắt Tự dùng", 110263));
			}
			else
			{
				myVector.addElement(new Command("Tự dùng", 110262));
			}
			if (bagItem.quantity > 1)
			{
				myVector.addElement(new Command("Mở all", 110261));
				myVector.addElement(cmdBagSplitItem);
			}
			if (!bagItem.isdontSale())
			{
				myVector.addElement(new Command(mResources.SALE, (bagItem.quantity > 1) ? 11072 : 11073));
			}
		}
		myVector.addElement(cmdBagThrowItem);
		myVector.addElement(new Command(mResources.SORT, 110221));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actEliteShopBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 140221));
		myVector.addElement(new Command(mResources.BUYS, 140222));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actStoreBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110201));
		myVector.addElement(new Command(mResources.BUYS, 110202));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actStoreLockBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110181));
		myVector.addElement(new Command(mResources.BUYS, 110182));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actNonNamBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110161));
		myVector.addElement(new Command(mResources.BUYS, 110162));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actNonNuBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110141));
		myVector.addElement(new Command(mResources.BUYS, 110142));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actAoNamBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110121));
		myVector.addElement(new Command(mResources.BUYS, 110122));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actAoNuBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110101));
		myVector.addElement(new Command(mResources.BUYS, 110102));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actGangTayNamBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110081));
		myVector.addElement(new Command(mResources.BUYS, 110082));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actGangTayNuBuy()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BUY, 110051));
		myVector.addElement(new Command(mResources.BUYS, 110052));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBuy(sbyte itembuy)
	{
		Item item = getItemFocus(itembuy);
		Service.gI().buyItem(item.typeUI, item.indexUI, 1);
	}

	private void actBuys(sbyte itembuys)
	{
		Item item = getItemFocus(itembuys);
		actionBuy(item);
	}

	private void actView(sbyte itemview)
	{
		Item item = getItemFocus(itemview);
		if (item != null)
		{
			updateItemInfo(item.typeUI, item);
		}
		else
		{
			Out.println("nullll");
		}
	}

	private void actAddPotential()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num <= 0)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().pPoint == 0 || num > Char.getMyChar().pPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_POINT);
			return;
		}
		Service.gI().upPotential(indexMenu == 1 ? indexTiemNang - 1 : indexTitle - 1, num);
		GameCanvas.inputDlg.hide();
	}

	private void actSkillUpPoint()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().sPoint == 0 || num > Char.getMyChar().sPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			GameCanvas.msgdlg.show();
		}
		else if (indexSelect >= 0)
		{
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, num);
			GameCanvas.inputDlg.hide();
		}
	}

	private void actAddFriendAccept()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_NAME);
			return;
		}
		Service.gI().addFriend(text);
		GameCanvas.inputDlg.hide();
	}

	public void perform(int idAction, object p)
	{
		if (idAction == 9999)
		{
			GameCanvas.instance.resetToLoginScr();
		}
		if (idAction == 11087)
		{
			GameScr.gI().doOpenUI(40);
			_autoTabIndex = 2;
		}
	}

	public void showViewInfo()
	{
		setLCR();
		indexMenu = 3;
		isPaintInfoMe = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
	}

	private void domenuPrivateLock()
	{
		MyVector myVector = new MyVector();
		if (typeActive == 0)
		{
			myVector.addElement(new Command(mResources.ENABLE, 11000671));
		}
		else if (typeActive == 1)
		{
			myVector.addElement(new Command(mResources.UNLOCK, 11000672));
		}
		if (typeActive == 1 || typeActive == 2)
		{
			myVector.addElement(new Command(mResources.CANCEL_PRIVATE_PROTECT, 11000674));
			myVector.addElement(new Command(mResources.CHANGE_PRIVATE_PASS, 11000673));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBagSplitItem()
	{
		if (Char.getMyChar().arrItemBag[indexSelect] != null && Char.getMyChar().arrItemBag[indexSelect].quantity > 1)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_NUMSPLIT, new Command("OK", GameCanvas.instance, 88835, indexSelect + string.Empty), TField.INPUT_TYPE_NUMERIC);
		}
	}

	private void domenuTeamLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CREATE_TEAM, 110471));
		myVector.addElement(new Command(mResources.ACTIONS[4], 1100061));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuFriendLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ADDNEW, 110441));
		myVector.addElement(new Command(mResources.CLAN_MENU[0] + ": " + ((!isViewClanMemOnline) ? mResources.ON : mResources.OFF), 140071));
		GameCanvas.menu.startAt(myVector, 0);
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

	private void paintListRanked(mGraphics g)
	{
		if (!isPaintRankedList)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.RANKED_MATCH, false);
		xstart = popupX + 5;
		ystart = popupY + 40;
		if (vList.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, mFont.CENTER);
			return;
		}
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * 3 + 8);
		resetTranslate(g);
		scrMain.setStyle(vList.size(), indexSize, xstart, ystart, popupW - 3, indexSize * 3 + 4, true, 1);
		scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 3 + 6);
		indexRowMax = vList.size();
		for (int i = 0; i < vList.size(); i++)
		{
			Ranked ranked = null;
			try
			{
				ranked = (Ranked)vList.elementAt(i);
			}
			catch (Exception)
			{
			}
			if (ranked != null)
			{
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
				}
				mFont.tahoma_7_yellow.drawString(g, ranked.name, xstart + (popupW - 10) / 2 - popupW / 4, ystart + i * indexSize + indexSize / 2 - 10, 2);
				mFont.tahoma_7_yellow.drawString(g, "-", xstart + (popupW - 10) / 2, ystart + i * indexSize + indexSize / 2 - 10, 2);
				mFont.tahoma_7_yellow.drawString(g, mResources.RANKED + ": " + ranked.ranked, xstart + (popupW - 10) / 2 + popupW / 4, ystart + i * indexSize + indexSize / 2 - 10, 2);
				mFont.tahoma_7_white.drawString(g, ranked.stt, xstart + popupW / 2, ystart + i * indexSize + indexSize / 2 + 5, 2);
			}
		}
	}

	private void domenuLucky_Draw()
	{
		Service.gI().luckyDraw(102, string.Empty, typeLucky_Draw);
	}

	private void luckyDraw_refresh()
	{
		isRefresh = true;
		Service.gI().luckyDraw(101, string.Empty, typeLucky_Draw);
	}

	private void luckyDraw_Tf()
	{
		GameCanvas.inputDlg.show(mResources.Lucky_draw, new Command(mResources.Join_Now, GameCanvas.instance, 1700, 1), TField.INPUT_TYPE_NUMERIC);
	}

	public void showLucky_Draw(string title, short time, string totalMoney, short percentWin1, string percentWin2, short numPlayer, string winnerInfo, string myMoney, sbyte typeLucky)
	{
		InfoDlg.hide();
		isPaintLucky_Draw = true;
		isLockKey = true;
		indexRow = 0;
		setPopupSize(200, 210);
		left = null;
		center = null;
		right = null;
		typeLucky_Draw = typeLucky;
		textsTitle = title;
		timeLucky_Draw = time;
		totalMoneyLucky_Draw = totalMoney;
		percentWin1Lucky_Draw = percentWin1;
		percentWin2Lucky_Draw = percentWin2;
		numPlayerLucky_Draw = numPlayer;
		winnerInfoLucky_Draw = winnerInfo;
		myMoneyLucky_Draw = myMoney;
		string text = ((!(myMoneyLucky_Draw == string.Empty)) ? (mResources.Lucky_draw_Mymoney + myMoneyLucky_Draw + mResources.XU) : string.Empty);
		string src = "c3" + totalMoneyLucky_Draw + "\n" + mResources.Lucky_draw_Numplayer + numPlayer + "\n" + text + "\n\nc0" + winnerInfoLucky_Draw.Replace("Người vừa chiến thắng: ", "Người vừa chiến thắng:\n");
		texts = mFont.tahoma_7.splitFontVector(src, popupW - 30);
		timeStart = mSystem.currentTimeMillis();
		timeC = getTimeCountDown(timeStart, timeLucky_Draw);
		isRefresh = false;
	}

	public static string getDotNumber(long m)
	{
		string text = string.Empty + m;
		int num = text.Length / 3;
		if (text.Length % 3 == 0)
		{
			num--;
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = text.Length - (i + 1) * 3 - i;
			text = text.Substring(0, num2) + "." + text.Substring(num2, text.Length);
		}
		return text;
	}

	public static string getTimeCountDown(long timeStart, int secondCount)
	{
		string empty = string.Empty;
		long num = (timeStart + secondCount * 1000 - mSystem.currentTimeMillis()) / 1000;
		if (num <= 0)
		{
			return string.Empty;
		}
		long num2 = num / 60;
		long num3 = num;
		if (num2 > 0)
		{
			if (num2 < 10)
			{
				if (num % 60 >= 0 && num % 60 < 10)
				{
					return "0" + num2 + ":0" + num % 60;
				}
				return "0" + num2 + ":" + num % 60;
			}
			if (num % 60 >= 0 && num % 60 < 10)
			{
				return num2 + ":0" + num % 60;
			}
			return num2 + ":" + num % 60;
		}
		return (num3 >= 10) ? (num3 + "s") : ("0" + num3 + "s");
	}

	public void doCloseLucky_Draw()
	{
		isPaintLucky_Draw = false;
		textsTitle = null;
		texts = null;
		center = null;
		left = null;
		right = null;
		resetButton();
	}

	public void scrollDownLucky_Draw()
	{
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		indexRow = texts.size() - 1;
		scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
	}

	private static readonly string[] LUCKY_DRAW_TABS = { "Vip", "Thường" };
	private static int _ldTabW = 50;
	private static int _ldTabH = 18;
	private static int _ldTabGap = 3;

	// Lucky Draw inline button positions (computed in paint, used in updateKey)
	private static int _ldBtnJoinX, _ldBtnJoinY, _ldBtnJoinW, _ldBtnJoinH;
	private static int _ldBtnCloseX, _ldBtnCloseY, _ldBtnCloseW, _ldBtnCloseH;
	private static bool _ldBtnJoinVisible;

	public void updateLucky_Draw()
	{
		// Tab touch detection
		if (GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && isPaintLucky_Draw)
		{
			int tab = getSimpleTabIndexAt(LUCKY_DRAW_TABS, popupX, popupW, popupY + 6, _ldTabW, _ldTabH, _ldTabGap, GameCanvas.px, GameCanvas.py);
			if (tab >= 0)
			{
				if (typeLucky_Draw != tab)
				{
					typeLucky_Draw = (sbyte)tab;
					Sound.play(Sound.MBClick, 0.5f);
					luckyDraw_refresh();
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			// Inline button: Join
			if (_ldBtnJoinVisible && GameCanvas.isPointerHoldIn(_ldBtnJoinX, _ldBtnJoinY, _ldBtnJoinW, _ldBtnJoinH))
			{
				Sound.play(Sound.MBClick, 0.5f);
				luckyDraw_Tf();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			// Inline button: Close
			if (GameCanvas.isPointerHoldIn(_ldBtnCloseX, _ldBtnCloseY, _ldBtnCloseW, _ldBtnCloseH))
			{
				Sound.play(Sound.MBClick, 0.5f);
				doCloseLucky_Draw();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		if (!isRefresh)
		{
			if (numPlayerLucky_Draw > 1)
			{
				timeC = getTimeCountDown(timeStart, timeLucky_Draw);
			}
			if (timeC == string.Empty)
			{
				luckyDraw_refresh();
			}
			long num = (timeStart + timeLucky_Draw * 1000 - mSystem.currentTimeMillis()) / 1000;
			if (num > 8 && num % 5 == 0)
			{
				luckyDraw_refresh();
			}
			if (num <= 10)
			{
				_ldBtnJoinVisible = false;
			}
			else
			{
				_ldBtnJoinVisible = true;
			}
			if (num <= 20)
			{
				fnt = mFont.tahoma_7b_red;
			}
			else
			{
				fnt = mFont.tahoma_7b_yellow;
			}
		}
	}

	public void paintPercent(mGraphics g, short percent, int x, int y, int w, int h, string percentStr)
	{
		g.setColor(0);
		g.fillRect(x - w / 2, y, w, h);
		int num = percent * w / 100;
		if (num < 1)
		{
			num = 1;
		}
		g.setClip(x - w / 2, y, num, h);
		g.setColor(16711680);
		g.fillRect(x - w / 2, y, w, h);
		resetTranslate(g);
		mFont.tahoma_7_yellow.drawString(g, percentStr, popupX + popupW / 2, y, 2);
	}
    


	public void paintLucky_Draw(mGraphics g)
	{
		if (texts == null || !isPaintLucky_Draw)
		{
			return;
		}
		updateLucky_Draw();
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		int tabBarY = popupY + 6;
		int fh = mFont.tahoma_7_white.getHeight();
		paintSimpleTabs(g, LUCKY_DRAW_TABS, typeLucky_Draw, popupX, popupW, tabBarY, _ldTabW, _ldTabH, _ldTabGap);
		xstart = popupX + 15;
		ystart = tabBarY + _ldTabH + 5;
		fnt.drawString(g, timeC, popupX + popupW / 2, ystart, 2);
		mFont.tahoma_7_yellow.drawString(g, mResources.winRate, popupX + popupW / 2, ystart + 15, 2);
		paintPercent(g, percentWin1Lucky_Draw, popupX + popupW / 2, ystart + 15 + fh + 4, popupW / 2, 12, percentWin1Lucky_Draw + "." + percentWin2Lucky_Draw + "%");
		int contentTop = ystart + 40;
		int btnAreaH = 22;
		int listH = popupH - (contentTop - popupY) - btnAreaH - 4;
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, contentTop, popupW, listH, true, 1);
		scrMain.setClip(g);
		yPaint = contentTop;
		mFont mFont2 = mFont.tahoma_7_white;
		for (int i = 0; i < texts.size(); i++)
		{
			string text = (string)texts.elementAt(i);
			if (text == null || texts == null || mFont2 == null)
			{
				break;
			}
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_white;
				}
				else if (text.StartsWith("c3"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c4"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_red;
				}
				else if (text.StartsWith("c5"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_red;
				}
				else if (text.StartsWith("c6"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_grey;
				}
				else if (text.StartsWith("c7"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_blue;
				}
				else if (text.StartsWith("c8"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_blue;
				}
				else if (text.StartsWith("c9"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_green;
				}
			}
			mFont2.drawString(g, text, popupX + popupW / 2, yPaint += 12, 2);
		}
		resetTranslate(g);
		// ── Inline mini buttons (bottom) ──
		int btnImgW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnImgH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnImgH - 4;
		// Join button — bottom left
		int joinX = popupX + 6;
		if (_ldBtnJoinVisible)
		{
			bool joinFocus = GameCanvas.isPointerHoldIn(joinX, btnY, btnImgW, btnImgH) && GameCanvas.isPointerDown;
			Paint.PaintObsidianButton(g, joinX, btnY, btnImgW, btnImgH, joinFocus, 5);
			(joinFocus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, mResources.Join_Now, joinX + btnImgW / 2, btnY, btnImgH, mFont.CENTER);
		}
		_ldBtnJoinX = joinX;
		_ldBtnJoinY = btnY;
		_ldBtnJoinW = btnImgW;
		_ldBtnJoinH = btnImgH;
		// Close button — bottom right
		int closeX = popupX + popupW - btnImgW - 6;
		bool closeFocus = GameCanvas.isPointerHoldIn(closeX, btnY, btnImgW, btnImgH) && GameCanvas.isPointerDown;
		Paint.PaintObsidianButton(g, closeX, btnY, btnImgW, btnImgH, closeFocus, 5);
		(closeFocus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, mResources.CLOSE, closeX + btnImgW / 2, btnY, btnImgH, mFont.CENTER);
		_ldBtnCloseX = closeX;
		_ldBtnCloseY = btnY;
		_ldBtnCloseW = btnImgW;
		_ldBtnCloseH = btnImgH;
	}

	public void resetCaptcha()
	{
		arrowCaptcha = new sbyte[6] { -1, -1, -1, -1, -1, -1 };
	}

	public void updateKeyCaptcha()
	{
		if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
		{
			doClickCaptcha(0);
			GameCanvas.clearKeyHold();
		}
		else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
		{
			doClickCaptcha(1);
			GameCanvas.clearKeyHold();
		}
		else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
		{
			doClickCaptcha(2);
			GameCanvas.clearKeyHold();
		}
	}

	public void updateTouchCaptcha()
	{
		if (GameCanvas.isPointer(xL, yL, 34, 34) && GameCanvas.isPointerJustRelease)
		{
			doClickCaptcha(0);
			GameCanvas.clearKeyHold();
		}
		if (GameCanvas.isPointer(xU, yU, 34, 34) && GameCanvas.isPointerJustRelease)
		{
			doClickCaptcha(1);
			GameCanvas.clearKeyHold();
		}
		if (GameCanvas.isPointer(xR - 5, yR, 40, 34) && GameCanvas.isPointerJustRelease)
		{
			doClickCaptcha(2);
			GameCanvas.clearKeyHold();
		}
	}

	public void doClickCaptcha(sbyte typeKey)
	{
		for (int i = 0; i < arrowCaptcha.Length; i++)
		{
			if (i != arrowCaptcha.Length - 1)
			{
				arrowCaptcha[i] = arrowCaptcha[i + 1];
				continue;
			}
			arrowCaptcha[i] = typeKey;
			Service.gI().send_Captcha(typeKey);
		}
	}

	public void paintCaptcha(mGraphics g)
	{
		if (!Char.getMyChar().isCaptcha)
		{
			return;
		}
		for (int i = 0; i < arrowCaptcha.Length; i++)
		{
			if (arrowCaptcha[i] != -1)
			{
				int transform = 0;
				if (arrowCaptcha[i] == 0)
				{
					transform = 2;
				}
				else if (arrowCaptcha[i] == 1)
				{
					transform = 6;
				}
				else if (arrowCaptcha[i] == 2)
				{
					transform = 0;
				}
				SmallImage.drawSmallImage(g, 989, Char.getMyChar().cx + i * 10 - (arrowCaptcha.Length - 1) * 10 / 2, Char.getMyChar().cy - 40, transform, mGraphics.HCENTER | mGraphics.VCENTER);
			}
		}
	}

	public void paintThanThu_Clan(mGraphics g)
	{
		try
		{
			setInfoThanThu();
			Clan_ThanThu clan_ThanThu = ((clan_thanthu.size() <= 0 || indexThanThu > clan_thanthu.size()) ? null : ((Clan_ThanThu)clan_thanthu.elementAt(indexThanThu)));
			if (clan_ThanThu == null)
			{
				g.setColor(13606712);
				g.drawRect(xRecThanThu - 1, yRecThanThu - 1, wRecThanThu + 1, hRecThanThu + 1);
				g.setClip(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
				g.setColor(6425);
				g.fillRect(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
				return;
			}
			mFont.tahoma_7b_white.drawString(g, clan_ThanThu.name, GameCanvas.hw, yThanThu + 30, 2);
			g.setColor(13606712);
			g.drawRect(xRecThanThu - 1, yRecThanThu - 1, wRecThanThu + 1, hRecThanThu + 1);
			g.setClip(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
			g.setColor(6425);
			g.fillRect(xRecThanThu, yRecThanThu, wRecThanThu, hRecThanThu);
			SmallImage.drawSmallImage(g, clan_ThanThu.idThanThu, xRecThanThu + wRecThanThu / 2, yRecThanThu + hRecThanThu / 2 - 10, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			resetTranslate(g);
			if (clan_ThanThu.time_aptrung >= 0)
			{
				strTime = Res.getTimeCountDown(clan_ThanThu.timeStartThanThu, clan_ThanThu.time_aptrung);
				if (!strTime.Equals(string.Empty))
				{
					mFont.tahoma_7_yellow.drawString(g, clan_ThanThu.str_trungno + " " + strTime, xRecThanThu, yExpThanThu + 15, 0);
				}
				else
				{
					countSendRequests--;
					if (countSendRequests <= 0)
					{
						Service.gI().requestClanItem();
						countSendRequests = 100;
					}
				}
			}
			else
			{
				for (int i = 0; i < clan_ThanThu.stars; i++)
				{
					SmallImage.drawSmallImage(g, 628, xThanThu + 95 + i * 12 - clan_ThanThu.stars * 6, yThanThu + 50, 0, mGraphics.HCENTER | mGraphics.VCENTER);
				}
				int w = clan_ThanThu.curExp * wExpThanThu / clan_ThanThu.maxExp;
				g.setColor(2506246);
				g.fillRect(xExpThanThu, yExpThanThu, wExpThanThu, hExpThanThu);
				g.setColor(371981);
				g.fillRect(xExpThanThu, yExpThanThu, w, hExpThanThu);
				g.setColor(13606712);
				g.drawRect(xExpThanThu, yExpThanThu, wExpThanThu, hExpThanThu);
				mFont.tahoma_7_white.drawString(g, clan_ThanThu.curExp + "/" + clan_ThanThu.maxExp, xExpThanThu + wExpThanThu / 2, yExpThanThu - 2, 2);
				for (int j = 0; j < clan_ThanThu.vecInfo.size(); j++)
				{
					string st = (string)clan_ThanThu.vecInfo.elementAt(j);
					mFont.tahoma_7_yellow.drawString(g, st, xRecThanThu + wRecThanThu / 2, yExpThanThu + 15 + j * 10, 2);
				}
			}
			for (int k = 0; k < clan_thanthu.size(); k++)
			{
				Clan_ThanThu clan_ThanThu2 = ((clan_thanthu.size() <= 0 || k > clan_thanthu.size()) ? null : ((Clan_ThanThu)clan_thanthu.elementAt(k)));
				if (clan_ThanThu2 != null)
				{
					g.setColor(0);
					g.fillRect(xSelectThanThu + k * (wSelectThanThu + 5) - wSelectThanThu / 2, ySelectThanThu - wSelectThanThu / 2, wSelectThanThu, wSelectThanThu);
					SmallImage.drawSmallImage(g, 154, xSelectThanThu + k * (wSelectThanThu + 5), ySelectThanThu, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					g.setColor(12281361);
					g.drawRect(xSelectThanThu + k * (wSelectThanThu + 5) - wSelectThanThu / 2, ySelectThanThu - wSelectThanThu / 2, wSelectThanThu, wSelectThanThu);
					SmallImage.drawSmallImage(g, clan_ThanThu2.idIconItem, xSelectThanThu + k * (wSelectThanThu + 5), ySelectThanThu, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				}
			}
			g.setColor(16777215);
			g.drawRect(xSelectThanThu + indexThanThu * (wSelectThanThu + 5) - wSelectThanThu / 2, ySelectThanThu - wSelectThanThu / 2, wSelectThanThu, wSelectThanThu);
		}
		catch (Exception)
		{
		}
	}

	public void setInfoThanThu()
	{
		indexRowMax = 1;
		wThanThu = popupW;
		hThanThu = popupH;
		xThanThu = popupX;
		yThanThu = popupY;
		xRecThanThu = xThanThu + 25;
		yRecThanThu = yThanThu + 60;
		wRecThanThu = wThanThu - 50;
		hRecThanThu = 70;
		wExpThanThu = wThanThu - 49;
		hExpThanThu = 10;
		xExpThanThu = GameCanvas.hw - wExpThanThu / 2;
		yExpThanThu = yRecThanThu + hRecThanThu - hExpThanThu;
		wSelectThanThu = 18;
		xSelectThanThu = GameCanvas.hw - (clan_thanthu.size() - 1) * ((wSelectThanThu + 5) / 2);
		ySelectThanThu = yThanThu + hThanThu - wSelectThanThu / 2 - 5;
	}

	public void addInfo_ThanThu(Clan_ThanThu thanthu)
	{
		clan_thanthu.addElement(thanthu);
	}

	public void clearVecThanThu()
	{
		clan_thanthu.removeAllElements();
	}

	public void updateKeyThanThu()
	{
		if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
		{
			if (indexRow == 0)
			{
				indexTitle--;
				indexRow = -1;
			}
			else
			{
				indexRow--;
			}
			scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
		}
		else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
		{
			indexRow++;
			if (indexRow >= indexRowMax)
			{
				indexRow = 0;
			}
			scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
		}
		else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
		{
			indexThanThu--;
			if (indexThanThu < 0)
			{
				indexThanThu = 0;
			}
		}
		else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
		{
			indexThanThu++;
			if (indexThanThu > clan_thanthu.size() - 1)
			{
				indexThanThu = (sbyte)(clan_thanthu.size() - 1);
			}
		}
	}

	public void updateTouchThanThu()
	{
		int num = xSelectThanThu - wSelectThanThu / 2;
		int y = ySelectThanThu - wSelectThanThu / 2;
		int w = (wSelectThanThu + 5) * clan_thanthu.size();
		int h = wSelectThanThu;
		if (GameCanvas.isPointerHoldIn(num, y, w, h))
		{
			int num2 = (GameCanvas.px - num) / (wSelectThanThu + 5);
			if (num2 >= 0 && num2 < clan_thanthu.size())
			{
				indexThanThu = (sbyte)num2;
			}
		}
	}

	public void paintLuyenNgoc(mGraphics g, string[] titles)
	{
		try
		{
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 74;
			int num2 = ystart - indexSize - 3;
			rows = 4;
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, false, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num2, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSplit.isLock, 4);
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
				paint_exp_luyenngoc_bar(g, num + 35, num2 + 25);
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, indexSize * columns + 2, indexSize * rows + 2, 6);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int k = 0; k < arrItemSplit.Length; k++)
			{
				Item item = arrItemSplit[k];
				if (item != null)
				{
					int num3 = k / columns;
					int num4 = k - num3 * columns;
					int sx = xstart + num4 * indexSize;
					int sy = ystart + num3 * indexSize;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					paintItem(g, item, sx, sy, 0, 1);
					Paint.PaintObsidianSlotBorder(g, sx + 1, sy + 1, indexSize - 2, indexSize - 2, !item.isLock, 4);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, sx + 1, sy + 1);
					}
					if (item.quantity > 1)
					{
						mFont.number_yellow.drawString(g, string.Empty + item.quantity, sx + indexSize - 1, sy + indexSize - mFont.number_yellow.getHeight(), 1);
					}
				}
			}
			if (indexTitle == 1)
			{
				Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
			}
			else if (indexTitle == 2 && indexSelect >= 0)
			{
				int num5 = indexSelect / columns;
				int num6 = indexSelect - num5 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num6 * indexSize + 1, ystart + num5 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
		}
	}

	public void paint_exp_luyenngoc_bar(mGraphics g, int x, int y)
	{
		int num = arrNgocKhamEXP[itemSplit.upgrade][0];
		int num2 = 0;
		ItemOption itemOption = null;
		if (itemSplit.options != null)
		{
			for (int i = 0; i < itemSplit.options.size(); i++)
			{
				itemOption = (ItemOption)itemSplit.options.elementAt(i);
				if (itemOption.optionTemplate.id == 104)
				{
					num2 = itemOption.param;
				}
			}
		}
		int num3 = 0;
		for (int j = 0; j < arrItemSplit.Length; j++)
		{
			Item item = arrItemSplit[j];
			if (item != null)
			{
				num3 += arrNgocKhamEXP[item.upgrade][1];
			}
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 60;
		int num7 = 5;
		g.setColor(0);
		g.fillRect(x, y - num7, num6, num7);
		num4 = num2 * num6 / num;
		if (num4 <= 0)
		{
			num4 = 0;
		}
		else if (num4 > num6)
		{
			num4 = num6;
		}
		g.setColor(65280);
		g.fillRect(x, y - num7, num4, num7);
		num5 = num3 * num6 / num;
		if (num5 >= num6 - num4)
		{
			num5 = num6 - num4;
		}
		g.setColor(430630);
		g.fillRect(x + num4, y - num7, num5, num7);
		mFont.tahoma_7_yellow.drawString(g, num3 + num2 + "/" + num, x + num6 / 2, y - num7 - 15, 2);
	}

	public void paintKhamNgoc(mGraphics g, string[] titles)
	{
		try
		{
			rows = 3;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintTitle(g, titles[indexMenu], titles.Length > 1);
			xstart = popupX + 3;
			ystart = popupY + 34 + indexSize;
			int num = popupX + 45;
			int num2 = popupX + 100;
			int num3 = ystart - indexSize - 3;
			Paint.PaintObsidianSlot(g, num, num3, indexSize, indexSize, false, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num, num3, indexSize, indexSize, !itemSplit.isLock, 4);
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num3);
				}
			}
			Paint.PaintObsidianSlot(g, num2, num3, indexSize, indexSize, false, itemUpGrade != null && !itemUpGrade.isLock, 4);
			if (itemUpGrade != null)
			{
				paintItem(g, itemUpGrade, num2, num3, 0, 1);
				Paint.PaintObsidianSlotBorder(g, num2, num3, indexSize, indexSize, !itemUpGrade.isLock, 4);
				if (itemUpGrade.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num2, num3);
				}
			}
			mFont.tahoma_7b_yellow.drawString(g, "+", num + indexSize + 15, num3 + indexSize / 2 - 5, 2);
			if (indexTitle == 1)
			{
				if (indexSelect == 0)
				{
					Paint.PaintObsidianSlotFocus(g, num, num3, indexSize, indexSize, 4);
				}
				if (indexSelect == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num2, num3, indexSize, indexSize, 4);
				}
			}
			Paint.PaintObsidianSubBox(g, xstart - 1, ystart - 1, columns * indexSize + 2, rows * indexSize + 2, 6);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int k = 0; k < arrItemUpGrade.Length; k++)
			{
				Item item = arrItemUpGrade[k];
				if (item != null)
				{
					int num6 = k / columns;
					int num7 = k - num6 * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num7 * indexSize + 1, ystart + num6 * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num7 * indexSize + indexSize / 2, ystart + num6 * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num7 * indexSize + 1, ystart + num6 * indexSize + 1);
					}
				}
			}
			if (indexTitle == 2 && indexSelect >= 0)
			{
				int num4 = indexSelect / columns;
				int num5 = indexSelect - num4 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num5 * indexSize + 1, ystart + num4 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
			if (itemUpGrade != null && itemSplit != null)
			{
				int num8 = 0;
				for (int l = 0; l < arrItemUpGrade.Length; l++)
				{
					if (arrItemUpGrade[l] != null && arrItemUpGrade[l].template.type == 26)
					{
						num8 += crystals[arrItemUpGrade[l].template.id];
					}
				}
				int num9 = 0;
				num9 = num8 * 100 / upWeapon[itemSplit.upgrade];
				if (num9 > maxPercents[itemSplit.upgrade])
				{
					num9 = maxPercents[itemSplit.upgrade];
				}
				if (isPaintUpGradeGold)
				{
					num9 = (int)((double)num9 * 1.5);
				}
				mFont mFont2 = mFont.tahoma_7_yellow;
				int num10 = 0;
				ItemOption itemOption = null;
				if (itemSplit.options != null)
				{
					for (int m = 0; m < itemSplit.options.size(); m++)
					{
						itemOption = (ItemOption)itemSplit.options.elementAt(m);
						if (itemOption.optionTemplate.id == 123)
						{
							num10 = itemOption.param;
						}
					}
				}
				else
				{
					Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
				}
				if (num10 > Char.getMyChar().xu + Char.getMyChar().yen)
				{
					mFont2 = mFont.tahoma_7_red;
				}
				mFont2.drawString(g, mResources.replace(mResources.COINLOCKNEED, NinjaUtil.numberToString(num10 + string.Empty)), xstart, ystart + rows * indexSize + 5, mFont.LEFT);
				mFont.tahoma_7_yellow.drawString(g, mResources.PERCENT + ": " + num9 + "%", xstart, ystart + rows * indexSize + 17, mFont.LEFT);
			}
			else
			{
				for (int n = 0; n < mResources.HELPKHAMNGOC.Length; n++)
				{
					mFont.tahoma_7_white.drawString(g, mResources.HELPKHAMNGOC[n], xstart, ystart + rows * indexSize + 5 + n * 12, mFont.LEFT);
				}
			}
			if (effUpok == null)
			{
				return;
			}
			SmallImage.drawSmallImage(g, effUpok.arrEfInfo[indexEff].idImg, num2 + indexSize / 2 + effUpok.arrEfInfo[indexEff].dx + 1, num3 + indexSize / 2 + 9 + effUpok.arrEfInfo[indexEff].dy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
			if (GameCanvas.gameTick % 2 == 0)
			{
				indexEff++;
				if (indexEff >= effUpok.arrEfInfo.Length)
				{
					indexEff = 0;
					effUpok = null;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void setCMD_luyenngoc()
	{
		try
		{
			if (indexMenu == 0)
			{
				if (indexTitle == 1)
				{
					if (itemSplit != null)
					{
						left = new Command(mResources.SELECT, 11103);
					}
					else
					{
						isPaintItemInfo = false;
					}
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(3, itemSplit);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
					}
				}
				else
				{
					if (indexTitle != 2)
					{
						return;
					}
					Item item = arrItemSplit[indexSelect];
					if (item != null)
					{
						if (GameCanvas.isTouchControlLargeScreen)
						{
							updateItemInfo(3, item);
						}
						else
						{
							center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, item);
						}
						left = new Command(mResources.MOVEOUT, 1605);
					}
					else
					{
						isPaintItemInfo = false;
					}
					if (itemSplit != null)
					{
						left = new Command(mResources.SELECT, 1604);
					}
				}
			}
			else if (indexMenu == 1)
			{
				if (Char.getMyChar().arrItemBag[indexSelect] == null)
				{
					left = null;
					isPaintItemInfo = false;
				}
				else
				{
					left = new Command(mResources.SELECT, 222);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void actSplitItemBag_luyenngoc()
	{
		try
		{
			if (!isPaintLuyenNgoc || !Char.getMyChar().arrItemBag[indexSelect].isTypeNgocKham())
			{
				return;
			}
			if (itemSplit == null)
			{
				if (Char.getMyChar().arrItemBag[indexSelect].upgrade < 10)
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
				else
				{
					GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_LUYENNGOC, null, new Command(mResources.CLOSE, 2), null);
					GameCanvas.msgdlg.show();
				}
				return;
			}
			if (arrItemSplit == null)
			{
				arrItemSplit = new Item[24];
			}
			for (int i = 0; i < arrItemSplit.Length; i++)
			{
				if (arrItemSplit[i] == null)
				{
					arrItemSplit[i] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					break;
				}
				if (i == arrItemSplit.Length - 1)
				{
					GameCanvas.startOKDlg(mResources.CRYSTAL_FULL);
				}
			}
		}
		catch (Exception)
		{
			GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_LUYENNGOC, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void setCMD_khamngoc()
	{
		if (indexMenu == 0)
		{
			if (indexTitle == 1)
			{
				if (itemSplit != null && indexSelect == 0)
				{
					left = new Command(mResources.SELECT, 338);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						isViewNext = false;
						updateItemInfo(3, itemSplit);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 335);
					}
				}
				if (itemUpGrade != null && indexSelect == 1)
				{
					left = new Command(mResources.SELECT, 344);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						isViewNext = false;
						updateItemInfo(3, itemUpGrade);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 336);
					}
				}
				if (itemSplit == null && itemUpGrade == null)
				{
					isPaintItemInfo = false;
				}
			}
			else
			{
				if (indexTitle != 2)
				{
					return;
				}
				Item item = getItemFocus(47);
				isViewNext = false;
				if (item != null)
				{
					left = new Command(mResources.SELECT, 345);
					if (GameCanvas.isTouchControlLargeScreen)
					{
						updateItemInfo(3, item);
					}
					else
					{
						center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11101);
					}
					return;
				}
				left = null;
				isPaintItemInfo = false;
				if (itemUpGrade == null || itemSplit == null)
				{
					return;
				}
				for (int i = 0; i < arrItemUpGrade.Length; i++)
				{
					if (arrItemUpGrade[i] != null)
					{
						left = new Command(mResources.BEGIN, 341);
						break;
					}
				}
			}
		}
		else if (indexMenu == 1)
		{
			if (Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				left = new Command(mResources.SELECT, 337);
			}
			else
			{
				left = null;
			}
		}
	}

	private void act_update_khamngoc()
	{
		if (Char.getMyChar().arrItemBag[indexSelect].isTypeNgocKham())
		{
			if (itemSplit == null)
			{
				itemSplit = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
			else
			{
				Item item = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				Char.getMyChar().arrItemBag[itemSplit.indexUI] = itemSplit;
				itemSplit = item;
			}
			left = (center = null);
			updateCommandForUI();
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
		{
			if (itemUpGrade == null)
			{
				itemUpGrade = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
			else
			{
				Item item2 = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				Char.getMyChar().arrItemBag[itemUpGrade.indexUI] = itemUpGrade;
				itemUpGrade = item2;
			}
			left = (center = null);
			updateCommandForUI();
		}
		else if (Char.getMyChar().arrItemBag[indexSelect].template.type == 26 || Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
		{
			if (Char.getMyChar().arrItemBag[indexSelect].template.type == 28)
			{
				for (int i = 0; i < arrItemUpGrade.Length; i++)
				{
					if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 28)
					{
						Item item3 = Char.getMyChar().arrItemBag[indexSelect];
						Char.getMyChar().arrItemBag[indexSelect] = null;
						Char.getMyChar().arrItemBag[arrItemUpGrade[i].indexUI] = arrItemUpGrade[i];
						arrItemUpGrade[i] = item3;
						return;
					}
				}
			}
			for (int j = 0; j < arrItemUpGrade.Length; j++)
			{
				if (arrItemUpGrade[j] == null)
				{
					arrItemUpGrade[j] = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
					left = (center = null);
					updateCommandForUI();
					return;
				}
			}
			GameCanvas.msgdlg.setInfo(mResources.CRYSTAL_FULL, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
		else
		{
			GameCanvas.msgdlg.setInfo(mResources.ONLY_UPGRADE, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	private void setCMD_act_KhamNgoc(int type)
	{
		MyVector myVector = new MyVector();
		switch (type)
		{
		case 0:
			myVector.addElement(cmdKhamNgocMoveOut_Ngoc);
			break;
		case 1:
			myVector.addElement(cmdKhamNgocMoveOut_Item);
			break;
		case 2:
			myVector.addElement(cmdKhamNgocMoveOut_Stone);
			break;
		}
		if (itemUpGrade != null && itemSplit != null)
		{
			for (int i = 0; i < arrItemUpGrade.Length; i++)
			{
				if (arrItemUpGrade[i] != null)
				{
					myVector.addElement(new Command(mResources.BEGIN, 341));
					break;
				}
			}
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actKhamNgocMoveOut(int i)
	{
		Item item = itemSplit;
		switch (i)
		{
		case 1:
			item = itemUpGrade;
			itemUpGrade = null;
			break;
		case 2:
			item = getItemFocus(47);
			arrItemUpGrade[indexSelect] = null;
			break;
		default:
			itemSplit = null;
			break;
		}
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	public void khamngoc()
	{
		int num = 0;
		for (int i = 0; i < arrItemUpGrade.Length; i++)
		{
			if (arrItemUpGrade[i] != null && arrItemUpGrade[i].template.type == 26)
			{
				num += crystals[arrItemUpGrade[i].template.id];
			}
		}
		bool flag = false;
		bool flag2 = false;
		int num2 = 0;
		if (itemSplit != null)
		{
			if (coinUpWeapons[itemSplit.upgrade] > Char.getMyChar().xu + Char.getMyChar().yen)
			{
				flag = true;
			}
			num2 = num * 100 / upWeapon[itemSplit.upgrade];
		}
		if (flag)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_COIN_UPGRADE, 15, mFont.tahoma_7_red);
		}
		else if (flag2)
		{
			InfoMe.addInfo(mResources.NOT_ENOUGH_GOLD_UPGRADE, 15, mFont.tahoma_7_red);
		}
		else if (num2 > 250)
		{
			GameCanvas.startYesNoDlg(mResources.PERCENT_BIG, new Command(mResources.YES, 342), new Command(mResources.NO, 1));
		}
		else
		{
			sendKhamNgoc();
		}
	}

	public void sendKhamNgoc()
	{
		if (itemSplit != null && itemUpGrade != null && arrItemUpGrade.Length > 0)
		{
			if (!itemUpGrade.isLock)
			{
				GameCanvas.startYesNoDlg(mResources.CONFIRMUPGRADE, new Command(mResources.YES, 342), new Command(mResources.NO, 1));
			}
			else
			{
				Service.gI().ngockham(0, itemUpGrade, itemSplit, arrItemUpGrade);
			}
		}
	}

	private void actConfirmKhamNgoc()
	{
		GameCanvas.endDlg();
		if (itemSplit != null && itemUpGrade != null && arrItemUpGrade.Length > 0)
		{
			Service.gI().ngockham(0, itemUpGrade, itemSplit, arrItemUpGrade);
		}
	}

	public void paintLuyenNgoc(mGraphics g)
	{
		if (isPaintLuyenNgoc)
		{
			if (indexMenu == 0)
			{
				paintLuyenNgoc(g, mResources.TITLELUYENNGOC);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLELUYENNGOC);
			}
		}
	}

	public void paintKhamNgoc(mGraphics g)
	{
		if (isPaintKhamNgoc)
		{
			if (indexMenu == 0)
			{
				paintKhamNgoc(g, mResources.TITLEKHAMNGOC);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEKHAMNGOC);
			}
		}
	}

	private void openGotNgocUI()
	{
		isPaintGotNgoc = true;
		itemSplit = null;
	}

	private void openThaoNgocUI()
	{
		isPaintThaoNgoc = true;
		itemSplit = null;
	}

	public void paintGotNgoc(mGraphics g)
	{
		if (isPaintGotNgoc)
		{
			if (indexMenu == 0)
			{
				paintGotNgoc(g, mResources.TITLEGOTNGOC, 0);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGOTNGOC);
			}
		}
	}

	public void paintThaoNgoc(mGraphics g)
	{
		if (isPaintThaoNgoc)
		{
			if (indexMenu == 0)
			{
				paintGotNgoc(g, mResources.TITLETHAONGOC, 1);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLETHAONGOC);
			}
		}
	}

	public void paintGotNgoc(mGraphics g, string[] titles, sbyte typemoney)
	{
		try
		{
			rows = 5;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			paintItemFrame(g, titles, false);
			Paint.PaintObsidianSubBox(g, popupX + 3, popupY + 32, 168, 140, 6);
			int num = popupX + 74;
			int num2 = popupY + 40 + indexSize;
			Paint.PaintObsidianSlot(g, num, num2, indexSize, indexSize, indexTitle == 1, itemSplit != null && !itemSplit.isLock, 4);
			if (itemSplit != null)
			{
				paintItem(g, itemSplit, num, num2, 0, 1);
				if (indexTitle == 1)
				{
					Paint.PaintObsidianSlotFocus(g, num, num2, indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, num, num2, indexSize, indexSize, !itemSplit.isLock, 4);
				}
				if (itemSplit.isLock)
				{
					Paint.PaintObsidianLockBadge(g, num, num2);
				}
				if (itemSplit.quantity > 1)
				{
					mFont.number_yellow.drawString(g, string.Empty + itemSplit.quantity, num + indexSize, num2 + indexSize / 2 + 6, 1);
				}
			}
			if (itemSplit == null)
			{
				return;
			}
			int num3 = 0;
			ItemOption itemOption = null;
			if (itemSplit.options != null)
			{
				for (int i = 0; i < itemSplit.options.size(); i++)
				{
					itemOption = (ItemOption)itemSplit.options.elementAt(i);
					if (itemOption.optionTemplate.id == 122)
					{
						num3 = itemOption.param;
					}
				}
			}
			else
			{
				Service.gI().requestItemInfo(itemSplit.typeUI, itemSplit.indexUI);
			}
			string st = mResources.MONEY_SELL2;
			string text = num3 + mResources.YEN;
			string src = mResources.HELP_THAONGOC;
			if (typemoney == 0)
			{
				st = mResources.MONEY_SELL;
				text = coinGotngoc[itemSplit.upgrade] + mResources.XU;
				src = mResources.HELP_GOTNGOC;
			}
			mFont.tahoma_7_white.drawString(g, st, num + indexSize / 2, num2 + 3 * indexSize / 2 + 2, mFont.CENTER);
			mFont.tahoma_7_yellow.drawString(g, string.Empty + text, num + indexSize / 2, num2 + 3 * indexSize / 2 + 14, mFont.CENTER);
			string[] array = mFont.tahoma_7_white.splitFontArray(src, 130);
			for (int j = 0; j < array.Length; j++)
			{
				mFont.tahoma_7_white.drawString(g, array[j], num + indexSize / 2, popupY + popupH - 25 + j * 12 - 2, 2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void setCMD_gotngoc()
	{
		if (indexMenu == 0)
		{
			if (itemSplit != null)
			{
				left = new Command(mResources.SELECT, 11103);
			}
			else
			{
				isPaintItemInfo = false;
			}
			if (GameCanvas.isTouchControlLargeScreen)
			{
				updateItemInfo(3, itemSplit);
			}
			else
			{
				center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11104, itemSplit);
			}
		}
		else if (indexMenu == 1)
		{
			if (Char.getMyChar().arrItemBag[indexSelect] == null)
			{
				left = null;
				isPaintItemInfo = false;
			}
			else
			{
				left = new Command(mResources.SELECT, 405);
			}
		}
	}

	private void actSplitItemBag_gotngoc()
	{
		try
		{
			if (isPaintGotNgoc)
			{
				if (Char.getMyChar().arrItemBag[indexSelect].isTypeNgocKham())
				{
					itemSplit = Char.getMyChar().arrItemBag[indexSelect];
					Char.getMyChar().arrItemBag[indexSelect] = null;
				}
			}
			else if (isPaintThaoNgoc && Char.getMyChar().arrItemBag[indexSelect].isTypeBody())
			{
				itemSplit = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
			}
		}
		catch (Exception)
		{
			GameCanvas.msgdlg.setInfo(mResources.CAN_NOT_GOTNGOC, null, new Command(mResources.CLOSE, 2), null);
			GameCanvas.msgdlg.show();
		}
	}

	public void paintGiaoDo(mGraphics g)
	{
		if (isPaintGiaoDo)
		{
			if (indexMenu == 0)
			{
				paintGiaoDo(g, mResources.TITLEGIAODO, arrItemSplit);
			}
			else if (indexMenu == 1)
			{
				paintBag(g, mResources.TITLEGIAODO);
			}
		}
	}

	public void paintGiaoDo(mGraphics g, string[] titles, Item[] items)
	{
		try
		{
			resetTranslate(g);
			paintItemFrame(g, titles, true);
			if (items == null)
			{
				GameCanvas.paintShukiren(popupX + 90, popupY + 75, g, false);
				mFont.tahoma_7b_white.drawString(g, mResources.PLEASEWAIT, popupX + 90, popupY + 90, 2);
				return;
			}
			if (items.Length <= 30)
			{
				rows = 5;
			}
			else if (items.Length % columns == 0)
			{
				rows = items.Length / columns;
			}
			else
			{
				rows = items.Length / columns + 1;
			}
			scrMain.setStyle(rows, indexSize, xstart, ystart, columns * indexSize, 5 * indexSize, true, 6);
			scrMain.setClip(g, xstart, ystart, scrMain.width + 2, scrMain.height + 2);
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					Paint.PaintObsidianSlot(g, xstart + j * indexSize + 1, ystart + i * indexSize + 1, indexSize - 2, indexSize - 2, false, false, 4);
				}
			}
			for (int k = 0; k < items.Length; k++)
			{
				Item item = items[k];
				if (item != null)
				{
					int num = k / columns;
					int num2 = k - num * columns;
					if (!item.isLock)
					{
						Paint.PaintObsidianSlot(g, xstart + num2 * indexSize + 1, ystart + num * indexSize + 1, indexSize - 2, indexSize - 2, false, true, 4);
					}
					SmallImage.drawSmallImage(g, item.template.iconID, xstart + num2 * indexSize + indexSize / 2, ystart + num * indexSize + indexSize / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
					if (item.isLock)
					{
						Paint.PaintObsidianLockBadge(g, xstart + num2 * indexSize + 1, ystart + num * indexSize + 1);
					}
				}
			}
			if (indexTitle > 0 && indexSelect >= 0)
			{
				int num3 = indexSelect / columns;
				int num4 = indexSelect - num3 * columns;
				Paint.PaintObsidianSlotFocus(g, xstart + num4 * indexSize + 1, ystart + num3 * indexSize + 1, indexSize - 2, indexSize - 2, 4);
			}
		}
		catch (Exception)
		{
		}
	}

	private void act_update_giaodo()
	{
		for (int i = 0; i < arrItemSplit.Length; i++)
		{
			if (arrItemSplit[i] == null)
			{
				arrItemSplit[i] = Char.getMyChar().arrItemBag[indexSelect];
				Char.getMyChar().arrItemBag[indexSelect] = null;
				left = (center = null);
				updateCommandForUI();
				break;
			}
		}
	}

	private void setCMD_giaodo()
	{
		if (indexMenu == 0)
		{
			Item item = getItemFocus(48);
			isViewNext = false;
			if (item != null)
			{
				left = new Command(mResources.SELECT, 401);
				if (GameCanvas.isTouchControlLargeScreen)
				{
					updateItemInfo(3, item);
				}
				else
				{
					center = new Command((!GameCanvas.isTouch) ? string.Empty : mResources.VIEW, 11101);
				}
				return;
			}
			for (int i = 0; i < arrItemSplit.Length; i++)
			{
				if (arrItemSplit[i] != null)
				{
					left = new Command(mResources.TITLEGIAODO[0], 403);
					break;
				}
			}
		}
		else if (indexMenu == 1)
		{
			if (Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				left = new Command(mResources.SELECT, 400);
			}
			else
			{
				left = null;
			}
		}
	}

	private void setCMD_act_GiaoDo()
	{
		MyVector myVector = new MyVector();
		for (int i = 0; i < arrItemSplit.Length; i++)
		{
			if (arrItemSplit[i] != null)
			{
				myVector.addElement(cmdGiaoDoMoveOut);
				break;
			}
		}
		if (arrItemSplit.Length > 0)
		{
			myVector.addElement(new Command(mResources.TITLEGIAODO[0], 403));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actGiaoDoMoveOut()
	{
		Item item = getItemFocus(48);
		arrItemSplit[indexSelect] = null;
		Char.getMyChar().arrItemBag[item.indexUI] = item;
		left = (center = null);
		updateCommandForUI();
	}

	public void sendGiaoDo()
	{
		Service.gI().giaodo(arrItemSplit);
	}

	public void paintBijuu(mGraphics g)
	{
		if (indexMenu != 6)
		{
			return;
		}
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		g.setColor(Paint.COLORBACKGROUND);
		paintTitle(g, mResources.MENUME[indexMenu], true);
		resetTranslate(g);
		ensureMountSlotCoords();
		Paint.paintSubFrame(g, popupX + 3, popupY + 32, 168, popupH - 37, 6);
		if (currentCharViewInfo.arrItemViThu[4] != null)
		{
			mFont.tahoma_7b_white.drawString(g, currentCharViewInfo.arrItemViThu[4].template.name, popupX + 90, ystart + 2, 2);
			int num = currentCharViewInfo.arrItemViThu[4].sys + 1;
			for (int i = 0; i < num; i++)
			{
				SmallImage.drawSmallImage(g, 628, popupX + 90 + i * 12 - num * 6, ystart + 20, 0, mGraphics.HCENTER | mGraphics.VCENTER);
			}
		}
		for (int j = 0; j < currentCharViewInfo.arrItemViThu.Length - 1; j++)
		{
			bool bijuuSlotFocus = (indexSelect == j && indexTitle == 1 && indexSelect < 4);
			Item bijuuAcc = currentCharViewInfo.arrItemViThu[j];
			Paint.PaintObsidianSlot(g, xMounts[j], yMounts[j], indexSize, indexSize, false, bijuuAcc != null && !bijuuAcc.isLock, 4);
			if (bijuuAcc != null)
			{
				paintItem(g, bijuuAcc, xMounts[j], yMounts[j], 0, 1);
				if (bijuuSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
				else
				{
					Paint.PaintObsidianSlotBorder(g, xMounts[j], yMounts[j], indexSize, indexSize, !bijuuAcc.isLock, 4);
				}
				if (bijuuAcc.isLock)
				{
					Paint.PaintObsidianLockBadge(g, xMounts[j], yMounts[j]);
				}
			}
			else
			{
				mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[j + 24][0], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 - 10, 2);
				mFont.tahoma_7_grey.drawString(g, mResources.ITEMNAME[j + 24][1], xMounts[j] + indexSize / 2, yMounts[j] + indexSize / 2 + 2, 2);
				if (bijuuSlotFocus)
				{
					Paint.PaintObsidianSlotFocus(g, xMounts[j], yMounts[j], indexSize, indexSize, 4);
				}
			}
		}
		int num2 = xMounts[0] + indexSize + 7;
		int num3 = yMounts[0] - 5;
		Paint.PaintObsidianSlot(g, num2, num3, 84, 75, indexSelect == 4, false, 6);
		if (currentCharViewInfo.mobVithu != null)
		{
			currentCharViewInfo.mobVithu.paintInUIBox(g, num2, num3, 84, 75);
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		if (currentCharViewInfo.arrItemViThu[4] != null)
		{
			if (currentCharViewInfo.arrItemViThu[4].options != null)
			{
				for (int k = 0; k < currentCharViewInfo.arrItemViThu[4].options.size(); k++)
				{
					ItemOption itemOption = (ItemOption)currentCharViewInfo.arrItemViThu[4].options.elementAt(k);
					if (itemOption.optionTemplate.id == 151)
					{
						num4 = itemOption.param;
					}
					else if (itemOption.optionTemplate.id == 150)
					{
						num5 = itemOption.param;
					}
				}
			}
			num6 = currentCharViewInfo.arrItemViThu[4].upgrade;
		}
		int num7 = xstart + 5;
		int num8 = ystart + 112;
		mFont.tahoma_7b_white.drawString(g, mResources.Level + ": ", num7, num8, 0);
		mFont.tahoma_7b_white.drawString(g, num6 + string.Empty, num7 + 70, num8, 0);
		mFont.tahoma_7b_white.drawString(g, mResources.NAMEPOTENTIAL[2] + ": ", num7, num8 += 15, 0);
		mFont.tahoma_7b_white.drawString(g, num5 + string.Empty, num7 + 70, num8, 0);
		mFont.tahoma_7b_white.drawString(g, mResources.EXP + ": ", num7, num8 += 17, 0);
		mFont.tahoma_7b_white.drawString(g, num4 + string.Empty, num7 + 70, num8, 0);
	}

	private void actBijuuSelect()
	{
		MyVector myVector = new MyVector();
		if (indexBijuuMenu == 0)
		{
			myVector.addElement(new Command(mResources.POTENTIAL_POINT, 5021));
			myVector.addElement(new Command(mResources.MENUME[1], 5022));
			myVector.addElement(cmdCloseAll);
		}
		else if (indexBijuuMenu == 1)
		{
			myVector.addElement(new Command(mResources.MENUME[indexMenu], 502));
			myVector.addElement(new Command(mResources.MENUME[1], 5022));
			myVector.addElement(cmdCloseAll);
		}
		else if (indexBijuuMenu == 2)
		{
			myVector.addElement(new Command(mResources.MENUME[indexMenu], 502));
			myVector.addElement(new Command(mResources.POTENTIAL_POINT, 5021));
			myVector.addElement(cmdCloseAll);
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actBijuuMenuPoint()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 5041));
		myVector.addElement(new Command(mResources.UPPOINTS, 5042));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void doBijuuUpPoint()
	{
		if ((indexTitle > 0 && indexTitle <= 4) || GameCanvas.isTouch)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdBijuuAddPoint, TField.INPUT_TYPE_NUMERIC);
		}
	}

	private void actBijuuUpPoint()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num <= 0)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().bijuuPoint == 0 || num > Char.getMyChar().bijuuPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_POINT);
			return;
		}
		Service.gI().upPotential(indexTitle - 1, num);
		GameCanvas.inputDlg.hide();
	}

	private void actBijuuKyNang()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 5051));
		myVector.addElement(new Command(mResources.UPPOINTS, 5052));
		GameCanvas.menu.startAt(myVector, 0);
	}

	public void doBijuuUpSkill()
	{
		if (indexTitle > 0 && indexTitle <= 4)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_POINT, cmdBijuuSkillUp, TField.INPUT_TYPE_NUMERIC);
		}
	}

	private void actBijSkillUpPoint()
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (Char.getMyChar().bijuuSkillPoint == 0 || num > Char.getMyChar().bijuuSkillPoint)
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_POINT);
			GameCanvas.msgdlg.show();
		}
		else
		{
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, num);
			GameCanvas.inputDlg.hide();
		}
	}
}

}
