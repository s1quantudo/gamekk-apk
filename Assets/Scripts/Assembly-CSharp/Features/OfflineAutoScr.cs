using System;
using System.Text;

public partial class OfflineAutoScr : IActionListener
{

    public sealed class __TabState
    {
        public bool serverSupportsV2;
        public OfflineAutoScr _listener;
        public string pendingLoginNotice;
        public bool _loadedFromServer;
        public bool _activated;
        public long _linhKhiRemainSec;
        public int _freeRemainSec;
        public long _paidRemainSec;
        public bool _canStartHere;
        public string _mapErrorMsg;
        public MobEntry[] _mobsInMap;
        public SkillEntry[] _skillsInBar;
        public bool _rmsLoaded;
        public bool cfgAutoReviveLuong;
        public bool cfgStopOnMaxDeaths;
        public int cfgMaxDeaths;
        public bool cfgAutoHpMp;
        public int cfgHpPercent;
        public int cfgMpPercent;
        public bool cfgAutoFood;
        public int cfgFoodLevel;
        public bool cfgAutoBuffSkills;
        public bool cfgUseClone;
        public bool cfgSuicideOnNoMp;
        public int cfgAttackSkillId;
        public bool cfgAutoUseItems;
        public string cfgAutoUseItemIds;
        public bool cfgUseMobIdFilter;
        public string cfgMobIds;
        public bool cfgHitNormal;
        public bool cfgHitElite;
        public bool cfgHitChief;
        public bool cfgHitTaThu;
        public bool cfgHitBoss;
        public bool cfgLootNothing;
        public bool cfgLootGood;
        public bool cfgLootAll;
        public bool cfgLootById;
        public string cfgLootItemIds;
        public bool cfgUseFarmZones;
        public string cfgFarmZones;
        public int _mapZoneCount;
        public bool _mapCanChangeZone;
        public int _pendingBuyHours;
        public long _repDurationSec;
        public string _repStopReason;
        public long _repExpGained;
        public int _repLevelsGained;
        public long _repMobsKilled;
        public int _repDeaths;
        public long _repYenGained;
        public long _repCoinGkkGained;
        public int _repValidFields;
        public long _repXuGained;
        public long _repLuongGained;
        public long _repNormalKills;
        public long _repEliteKills;
        public long _repChiefKills;
        public ReportItem[] _repItems;
        public Scroll _repScroll;
    }

    private static void _InitTabState(__TabState s)
    {
        s._listener = new OfflineAutoScr();
        s._activated = true;
        s._mapErrorMsg = string.Empty;
        s._mobsInMap = new MobEntry[0];
        s._skillsInBar = new SkillEntry[0];
        s.cfgAutoReviveLuong = true;
        s.cfgStopOnMaxDeaths = false;
        s.cfgMaxDeaths = 15;
        s.cfgAutoHpMp = true;
        s.cfgHpPercent = 60;
        s.cfgMpPercent = 40;
        s.cfgAutoFood = false;
        s.cfgFoodLevel = 70;
        s.cfgAutoBuffSkills = true;
        s.cfgUseClone = false;
        s.cfgSuicideOnNoMp = false;
        s.cfgAttackSkillId = 0;
        s.cfgAutoUseItems = false;
        s.cfgAutoUseItemIds = string.Empty;
        s.cfgUseMobIdFilter = false;
        s.cfgMobIds = string.Empty;
        s.cfgHitNormal = true;
        s.cfgHitElite = true;
        s.cfgHitChief = true;
        s.cfgHitTaThu = true;
        s.cfgHitBoss = false;
        s.cfgLootNothing = false;
        s.cfgLootGood = true;
        s.cfgLootAll = false;
        s.cfgLootById = false;
        s.cfgLootItemIds = string.Empty;
        s.cfgUseFarmZones = false;
        s.cfgFarmZones = string.Empty;
        s._mapZoneCount = 0;
        s._mapCanChangeZone = true;
        s._repStopReason = string.Empty;
        s._repItems = new ReportItem[0];
        s._repScroll = new Scroll();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_OfflineAutoScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_OfflineAutoScr = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public const sbyte ACT_OPEN = 1;
	public const sbyte ACT_BUY_HOURS = 2;
	public const sbyte ACT_START = 3;
	public const sbyte ACT_REPORT = 4;
	public const sbyte ACT_CAPS = 5;
    public static ref bool serverSupportsV2 => ref _S.serverSupportsV2;

	public static void ResetServerCaps()
	{
		serverSupportsV2 = false;
	}

	private const string RMS_CONFIG_KEY = "GameKK_OffAutoV1";

	private const int CMD_BUY_INPUT_OK = 98401;
	private const int CMD_BUY_CONFIRM_YES = 98402;
	private const int CMD_BUY_CONFIRM_NO = 98403;
	private const int CMD_START_CONFIRM_YES = 98404;
	private const int CMD_START_CONFIRM_NO = 98405;
	private const int CMD_INPUT_HP_OK = 98406;
	private const int CMD_INPUT_MP_OK = 98407;
	private const int CMD_INPUT_SKILL_OK = 98408;
	private const int CMD_INPUT_AUTO_ITEM_OK = 98409;
	private const int CMD_INPUT_MOB_IDS_OK = 98410;
	private const int CMD_INPUT_LOOT_IDS_OK = 98411;
	private const int CMD_INPUT_FARM_ZONES_OK = 98412;
    private static OfflineAutoScr _listener => _S._listener;
	private static readonly int[] FOOD_LEVELS = new int[] { 1, 10, 20, 30, 40, 50, 60, 70 };
    public static ref string pendingLoginNotice => ref _S.pendingLoginNotice;
    private static ref bool _loadedFromServer => ref _S._loadedFromServer;
    private static ref bool _activated => ref _S._activated;
    private static ref long _linhKhiRemainSec => ref _S._linhKhiRemainSec;
    private static ref int _freeRemainSec => ref _S._freeRemainSec;
    private static ref long _paidRemainSec => ref _S._paidRemainSec;
    private static ref bool _canStartHere => ref _S._canStartHere;
    private static ref string _mapErrorMsg => ref _S._mapErrorMsg;

	public struct MobEntry
	{
		public short id;
		public string name;
	}

	public struct SkillEntry
	{
		public short id;
		public string name;
		public int point;
		public int maxPoint;
	}

	public struct ReportItem
	{
		public short itemId;
		public short iconId;
		public string name;
		public long qty;
	}
    private static ref MobEntry[] _mobsInMap => ref _S._mobsInMap;
    private static ref SkillEntry[] _skillsInBar => ref _S._skillsInBar;
    private static ref bool _rmsLoaded => ref _S._rmsLoaded;
    public static ref bool cfgAutoReviveLuong => ref _S.cfgAutoReviveLuong;
    public static ref bool cfgStopOnMaxDeaths => ref _S.cfgStopOnMaxDeaths;
    public static ref int cfgMaxDeaths => ref _S.cfgMaxDeaths;
    public static ref bool cfgAutoHpMp => ref _S.cfgAutoHpMp;
    public static ref int cfgHpPercent => ref _S.cfgHpPercent;
    public static ref int cfgMpPercent => ref _S.cfgMpPercent;
    public static ref bool cfgAutoFood => ref _S.cfgAutoFood;
    public static ref int cfgFoodLevel => ref _S.cfgFoodLevel;
    public static ref bool cfgAutoBuffSkills => ref _S.cfgAutoBuffSkills;
    public static ref bool cfgUseClone => ref _S.cfgUseClone;
    public static ref bool cfgSuicideOnNoMp => ref _S.cfgSuicideOnNoMp;
    public static ref int cfgAttackSkillId => ref _S.cfgAttackSkillId;
    public static ref bool cfgAutoUseItems => ref _S.cfgAutoUseItems;
    public static ref string cfgAutoUseItemIds => ref _S.cfgAutoUseItemIds;
    public static ref bool cfgUseMobIdFilter => ref _S.cfgUseMobIdFilter;
    public static ref string cfgMobIds => ref _S.cfgMobIds;
    public static ref bool cfgHitNormal => ref _S.cfgHitNormal;
    public static ref bool cfgHitElite => ref _S.cfgHitElite;
    public static ref bool cfgHitChief => ref _S.cfgHitChief;
    public static ref bool cfgHitTaThu => ref _S.cfgHitTaThu;
    public static ref bool cfgHitBoss => ref _S.cfgHitBoss;
    public static ref bool cfgLootNothing => ref _S.cfgLootNothing;
    public static ref bool cfgLootGood => ref _S.cfgLootGood;
    public static ref bool cfgLootAll => ref _S.cfgLootAll;
    public static ref bool cfgLootById => ref _S.cfgLootById;
    public static ref string cfgLootItemIds => ref _S.cfgLootItemIds;
    public static ref bool cfgUseFarmZones => ref _S.cfgUseFarmZones;
    public static ref string cfgFarmZones => ref _S.cfgFarmZones;
    private static ref int _mapZoneCount => ref _S._mapZoneCount;
    private static ref bool _mapCanChangeZone => ref _S._mapCanChangeZone;
    private static ref int _pendingBuyHours => ref _S._pendingBuyHours;
    private static ref long _repDurationSec => ref _S._repDurationSec;
    private static ref string _repStopReason => ref _S._repStopReason;
    private static ref long _repExpGained => ref _S._repExpGained;
    private static ref int _repLevelsGained => ref _S._repLevelsGained;
    private static ref long _repMobsKilled => ref _S._repMobsKilled;
    private static ref int _repDeaths => ref _S._repDeaths;
    private static ref long _repYenGained => ref _S._repYenGained;
    private static ref long _repCoinGkkGained => ref _S._repCoinGkkGained;
    private static ref int _repValidFields => ref _S._repValidFields;
    private static ref long _repXuGained => ref _S._repXuGained;
    private static ref long _repLuongGained => ref _S._repLuongGained;
    private static ref long _repNormalKills => ref _S._repNormalKills;
    private static ref long _repEliteKills => ref _S._repEliteKills;
    private static ref long _repChiefKills => ref _S._repChiefKills;
    private static ref ReportItem[] _repItems => ref _S._repItems;
    private static ref Scroll _repScroll => ref _S._repScroll;

	public static void clear()
	{
		_pendingBuyHours = 0;
		if (_repScroll != null)
		{
			_repScroll.clear();
		}
	}

	public static void showPendingLoginNoticeIfAny()
	{
		if (!string.IsNullOrEmpty(pendingLoginNotice))
		{
			string notice = pendingLoginNotice;
			pendingLoginNotice = null;
			GameCanvas.startOKDlg(notice);
		}
	}

	public static void requestOpen()
	{
		EnsureRmsLoaded();
		_loadedFromServer = false;
		_mapErrorMsg = "Đang tải dữ liệu máy chủ...";
		GameScr.gI().doOfflineAuto();
		Service.gI().sendOfflineAutoOpen();
	}

	public static void EnsureRmsLoaded()
	{
		if (_rmsLoaded)
		{
			return;
		}
		_rmsLoaded = true;
		try
		{
			sbyte[] data = RMS.loadRMS(RMS_CONFIG_KEY);
			if (data == null || data.Length < 4)
			{
				return;
			}
			DataInputStream dis = new DataInputStream(data);
			int ver = dis.readByte();
			if (ver != 1 && ver != 2)
			{
				return;
			}
			cfgAutoHpMp = dis.readBoolean();
			cfgHpPercent = Clamp(dis.readByte(), 1, 99);
			cfgMpPercent = Clamp(dis.readByte(), 1, 99);
			cfgAutoFood = dis.readBoolean();
			cfgFoodLevel = dis.readShort();
			if (cfgFoodLevel <= 0) cfgFoodLevel = 70;
			cfgAutoBuffSkills = dis.readBoolean();
			cfgUseClone = dis.readBoolean();
			cfgSuicideOnNoMp = dis.readBoolean();
			cfgAttackSkillId = dis.readShort();
			cfgAutoUseItems = dis.readBoolean();
			cfgAutoUseItemIds = dis.readUTF() ?? string.Empty;

			cfgUseMobIdFilter = dis.readBoolean();
			cfgMobIds = dis.readUTF() ?? string.Empty;
			cfgHitNormal = dis.readBoolean();
			cfgHitElite = dis.readBoolean();
			cfgHitChief = dis.readBoolean();
			cfgHitTaThu = dis.readBoolean();
			cfgHitBoss = dis.readBoolean();

			cfgLootNothing = dis.readBoolean();
			cfgLootGood = dis.readBoolean();
			cfgLootAll = dis.readBoolean();
			cfgLootById = dis.readBoolean();
			cfgLootItemIds = dis.readUTF() ?? string.Empty;
			if (ver >= 2)
			{
				cfgUseFarmZones = dis.readBoolean();
				cfgFarmZones = dis.readUTF() ?? string.Empty;
			}
			else
			{
				cfgUseFarmZones = false;
				cfgFarmZones = string.Empty;
			}
			if (cfgLootNothing)
			{
				cfgLootGood = false;
				cfgLootAll = false;
				cfgLootById = false;
			}
		}
		catch (Exception)
		{
		}
	}

	public static void SaveRms()
	{
		try
		{
			DataOutputStream dos = new DataOutputStream();
			dos.writeByte(2);
			dos.writeBoolean(cfgAutoHpMp);
			dos.writeByte((sbyte)Clamp(cfgHpPercent, 1, 99));
			dos.writeByte((sbyte)Clamp(cfgMpPercent, 1, 99));
			dos.writeBoolean(cfgAutoFood);
			dos.writeShort((short)cfgFoodLevel);
			dos.writeBoolean(cfgAutoBuffSkills);
			dos.writeBoolean(cfgUseClone);
			dos.writeBoolean(cfgSuicideOnNoMp);
			dos.writeShort((short)cfgAttackSkillId);
			dos.writeBoolean(cfgAutoUseItems);
			dos.writeUTF(cfgAutoUseItemIds ?? string.Empty);

			dos.writeBoolean(cfgUseMobIdFilter);
			dos.writeUTF(cfgMobIds ?? string.Empty);
			dos.writeBoolean(cfgHitNormal);
			dos.writeBoolean(cfgHitElite);
			dos.writeBoolean(cfgHitChief);
			dos.writeBoolean(cfgHitTaThu);
			dos.writeBoolean(cfgHitBoss);

			dos.writeBoolean(cfgLootNothing);
			dos.writeBoolean(cfgLootGood);
			dos.writeBoolean(cfgLootAll);
			dos.writeBoolean(cfgLootById);
			dos.writeUTF(cfgLootItemIds ?? string.Empty);
			dos.writeBoolean(cfgUseFarmZones);
			dos.writeUTF(cfgFarmZones ?? string.Empty);
			RMS.saveRMS(RMS_CONFIG_KEY, dos.toByteArray());
			dos.close();
		}
		catch (Exception)
		{
		}
	}

	public static void onMessage(Message msg)
	{
		try
		{
			sbyte act = msg.reader().readByte();
			if (act == ACT_OPEN)
			{
				_activated = msg.reader().readBoolean();
				_linhKhiRemainSec = msg.reader().readLong();
				_freeRemainSec = msg.reader().readInt();
				_paidRemainSec = msg.reader().readLong();
				_canStartHere = msg.reader().readBoolean();
				_mapErrorMsg = msg.reader().readUTF() ?? string.Empty;

				int mobCount = msg.reader().readShort();
				if (mobCount < 0) mobCount = 0;
				_mobsInMap = new MobEntry[mobCount];
				for (int i = 0; i < mobCount; i++)
				{
					_mobsInMap[i] = new MobEntry
					{
						id = msg.reader().readShort(),
						name = msg.reader().readUTF() ?? string.Empty
					};
				}

				int skillCount = msg.reader().readUnsignedByte();
				_skillsInBar = new SkillEntry[skillCount];
				for (int i = 0; i < skillCount; i++)
				{
					_skillsInBar[i] = new SkillEntry
					{
						id = msg.reader().readShort(),
						name = msg.reader().readUTF() ?? string.Empty,
						point = msg.reader().readUnsignedByte(),
						maxPoint = msg.reader().readUnsignedByte()
					};
				}
				_mapZoneCount = (GameScr.gI().zones != null && GameScr.gI().zones.Length > 0) ? GameScr.gI().zones.Length : 0;
				_mapCanChangeZone = true;
				if (msg.reader().available() >= 3)
				{
					int extVer = msg.reader().readUnsignedByte();
					int extLen = msg.reader().readUnsignedShort();
					if (extVer == 2 && extLen >= 2 && msg.reader().available() >= 2)
					{
						_mapZoneCount = msg.reader().readUnsignedByte();
						_mapCanChangeZone = msg.reader().readBoolean();
					}
				}
				_loadedFromServer = true;
			}
			else if (act == ACT_BUY_HOURS)
			{
				bool ok = msg.reader().readBoolean();
				string text = msg.reader().readUTF() ?? string.Empty;
				_linhKhiRemainSec = msg.reader().readLong();
				_freeRemainSec = msg.reader().readInt();
				_paidRemainSec = msg.reader().readLong();
				if (!string.IsNullOrEmpty(text))
				{
					GameCanvas.startOKDlg(text);
				}
			}
			else if (act == ACT_START)
			{
				bool ok = msg.reader().readBoolean();
				string text = msg.reader().readUTF() ?? string.Empty;
				if (!ok)
				{
					GameCanvas.startOKDlg(string.IsNullOrEmpty(text) ? "Không thể bật Treo OFF." : text);
					return;
				}
				// Stop ALL local auto engines & suppress Auto Reconnect once!
				GameScr.gI().stopAllLocalAutoForOffline();
				Session_ME.suppressAutoReconnectOnce = true;
				Session_ME.isRelogin = false;
				Session_ME.huyLock();
				pendingLoginNotice = string.IsNullOrEmpty(text)
					? "Đã bật Treo OFF thành công! Nhân vật đang cày trên máy chủ."
					: text;

				GameScr.isPaintOfflineAuto = false;
				GameScr.isPaintOfflineAutoReport = false;
				ResetServerCaps();
				Session_ME.gI().close();
				GameCanvas.gI().resetToLoginScr();
			}
			else if (act == ACT_REPORT)
			{
				_repDurationSec = msg.reader().readLong();
				_repStopReason = msg.reader().readUTF() ?? string.Empty;
				_repExpGained = msg.reader().readLong();
				_repLevelsGained = msg.reader().readInt();
				_repMobsKilled = msg.reader().readLong();
				_repDeaths = msg.reader().readInt();
				_repYenGained = msg.reader().readLong();
				_repCoinGkkGained = msg.reader().readLong();

				int itemCount = msg.reader().readShort();
				if (itemCount < 0) itemCount = 0;
				_repItems = new ReportItem[itemCount];
				for (int i = 0; i < itemCount; i++)
				{
					_repItems[i] = new ReportItem
					{
						itemId = msg.reader().readShort(),
						iconId = msg.reader().readShort(),
						name = msg.reader().readUTF() ?? string.Empty,
						qty = msg.reader().readLong()
					};
				}
				_repValidFields = 0;
				_repXuGained = 0L;
				_repLuongGained = 0L;
				_repNormalKills = 0L;
				_repEliteKills = 0L;
				_repChiefKills = 0L;
				if (msg.reader().available() >= 3)
				{
					int extVer = msg.reader().readUnsignedByte();
					int extLen = msg.reader().readUnsignedShort();
					if (extVer == 2 && extLen >= 41 && msg.reader().available() >= 41)
					{
						_repValidFields = msg.reader().readUnsignedByte();
						_repXuGained = msg.reader().readLong();
						_repLuongGained = msg.reader().readLong();
						_repNormalKills = msg.reader().readLong();
						_repEliteKills = msg.reader().readLong();
						_repChiefKills = msg.reader().readLong();
					}
				}
				_repScroll.clear();
				GameScr.gI().doOfflineAutoReport();
			}
			else if (act == ACT_CAPS)
			{
				int magic = msg.reader().readInt();
				int ver = msg.reader().readUnsignedByte();
				int flags = msg.reader().readUnsignedByte();
				serverSupportsV2 = (magic == 0x474B4B58 && ver == 2 && (flags & 1) != 0);
			}
		}
		catch (Exception)
		{
		}
	}

	// ==================== ACTION LISTENER (INPUT & CONFIRM DIALOGS) ====================

	public void perform(int idAction, object p)
	{
		switch (idAction)
		{
			case CMD_BUY_INPUT_OK:
			{
				string raw = GameCanvas.inputDlg.tfInput.getText();
				GameCanvas.endDlg();
				int hours;
				if (!int.TryParse(raw != null ? raw.Trim() : string.Empty, out hours) || hours < 1 || hours > 720)
				{
					GameCanvas.startOKDlg("Vui lòng nhập số giờ hợp lệ từ 1 đến 720.");
					return;
				}
				_pendingBuyHours = hours;
				long cost = (long)hours * 10000L;
				GameCanvas.startYesNoDlg(
					"Bạn chắc chứ!!!\nMua +" + hours + " giờ Treo OFF với giá " + FormatLong(cost) + " Lượng?",
					new Command(mResources.YES, _listener, CMD_BUY_CONFIRM_YES, null),
					new Command(mResources.NO, _listener, CMD_BUY_CONFIRM_NO, null));
				break;
			}
			case CMD_BUY_CONFIRM_YES:
				GameCanvas.endDlg();
				if (_pendingBuyHours >= 1 && _pendingBuyHours <= 720)
				{
					Service.gI().sendOfflineAutoBuyHours(_pendingBuyHours);
				}
				_pendingBuyHours = 0;
				break;
			case CMD_BUY_CONFIRM_NO:
				_pendingBuyHours = 0;
				GameCanvas.endDlg();
				break;
			case CMD_START_CONFIRM_YES:
				GameCanvas.endDlg();
				SaveRms();
				Service.gI().sendOfflineAutoStart();
				break;
			case CMD_START_CONFIRM_NO:
				GameCanvas.endDlg();
				break;
			case CMD_INPUT_HP_OK:
			{
				int v;
				if (int.TryParse(GameCanvas.inputDlg.tfInput.getText(), out v))
				{
					cfgHpPercent = Clamp(v, 1, 99);
					SaveRms();
				}
				GameCanvas.endDlg();
				break;
			}
			case CMD_INPUT_MP_OK:
			{
				int v;
				if (int.TryParse(GameCanvas.inputDlg.tfInput.getText(), out v))
				{
					cfgMpPercent = Clamp(v, 1, 99);
					SaveRms();
				}
				GameCanvas.endDlg();
				break;
			}
			case CMD_INPUT_SKILL_OK:
			{
				string raw = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Trim();
				if (string.IsNullOrEmpty(raw))
				{
					cfgAttackSkillId = 0;
				}
				else
				{
					int v;
					if (int.TryParse(raw, out v) && v >= 0)
					{
						cfgAttackSkillId = v;
					}
				}
				SaveRms();
				GameCanvas.endDlg();
				break;
			}
			case CMD_INPUT_AUTO_ITEM_OK:
				cfgAutoUseItemIds = CleanIdText(GameCanvas.inputDlg.tfInput.getText());
				if (!string.IsNullOrEmpty(cfgAutoUseItemIds))
				{
					cfgAutoUseItems = true;
				}
				SaveRms();
				GameCanvas.endDlg();
				break;
			case CMD_INPUT_MOB_IDS_OK:
				cfgMobIds = CleanIdText(GameCanvas.inputDlg.tfInput.getText());
				SaveRms();
				GameCanvas.endDlg();
				break;
			case CMD_INPUT_LOOT_IDS_OK:
				cfgLootItemIds = CleanIdText(GameCanvas.inputDlg.tfInput.getText());
				SaveRms();
				GameCanvas.endDlg();
				break;
			case CMD_INPUT_FARM_ZONES_OK:
			{
				string rawZones = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Trim();
				GameCanvas.endDlg();
				if (string.IsNullOrEmpty(rawZones))
				{
					cfgFarmZones = string.Empty;
					cfgUseFarmZones = false;
					SaveRms();
					break;
				}
				int[] parsedZones;
				string zoneErr;
				if (!TryParseFarmZones(rawZones, out parsedZones, out zoneErr))
				{
					GameCanvas.startOKDlg(zoneErr);
					break;
				}
				cfgFarmZones = FormatZoneList(parsedZones);
				cfgUseFarmZones = true;
				SaveRms();
				break;
			}
		}
	}

	// ==================== MAIN XL PANEL: PAINT & INPUT ====================

	public static void paint(mGraphics g)
	{
		if (GameScr.isPaintOfflineAuto)
		{
			paintOfflineAutoXL(g);
		}
		else if (GameScr.isPaintOfflineAutoReport)
		{
			paintReportPanel(g);
		}
	}

	public static void updateKey()
	{
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			return;
		}
		if (GameScr.isPaintOfflineAuto)
		{
			updateKeyOfflineAutoXL();
		}
		else if (GameScr.isPaintOfflineAutoReport)
		{
			updateKeyReportPanel();
		}
	}

	private const int PORTRAIT_OFFLINE_ROWS = 19;
	private const int PORTRAIT_OFFLINE_STEP = 20;

	private static void paintOfflineAutoPortrait(mGraphics g)
	{
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		Paint.paintCloseButtonX(g, px, py, pw, Paint.isDownCloseButtonX(px, py, pw));

		// Dòng 1 Header: TREO OFF + nút Mua thêm giờ (gọn trái của nút X)
		mFont.tahoma_7b_yellow.drawString(g, "TREO OFF", px + 10, py + 8, mFont.LEFT);
		int buyW = 76;
		int buyH = 16;
		int buyX = px + pw - 28 - buyW - 4;
		int buyY = py + 5;
		bool buyHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH);
		Paint.PaintObsidianButton(g, buyX, buyY, buyW, buyH, buyHold, 5, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Mua thêm giờ", buyX + buyW / 2, buyY, buyH, mFont.CENTER);

		// Dòng 2 Header: Thời gian Linh Khí tách riêng hoàn toàn khỏi nút Mua thêm giờ
		string timeStr = BuildQuotaSummaryText();
		mFont timeFont = !_activated
			? mFont.tahoma_7_red
			: (_linhKhiRemainSec > 0 ? mFont.tahoma_7_green : mFont.tahoma_7_white);
		timeFont.drawString(g, TrimToWidth(timeFont, timeStr, pw - 20), px + 10, py + 23, mFont.LEFT);

		// Khung cuộn 1 cột gọn gàng xếp chồng 3 phần (Sinh tồn -> Đánh quái -> Nhặt đồ)
		int boxX = px + 8;
		int boxY = py + 36;
		int boxW = pw - 16;
		int boxH = ph - 74;
		Paint.paintSubFrame(g, boxX, boxY, boxW, boxH, 6);

		_repScroll.setStyle(PORTRAIT_OFFLINE_ROWS, PORTRAIT_OFFLINE_STEP, boxX + 2, boxY + 2, boxW - 4, boxH - 4, true, 1);
		_repScroll.setClip(g, boxX + 2, boxY + 2, boxW - 4, boxH - 4);

		int lx = boxX + 6;
		int rx = boxX + boxW - 6;
		int midX = boxX + boxW / 2 + 2;
		int y0 = boxY + 5;

		// Row 0: Header Sinh tồn
		mFont.tahoma_7b_yellow.drawString(g, "SINH TỒN & HỖ TRỢ", lx + 2, y0 + 0 * PORTRAIT_OFFLINE_STEP + 2, mFont.LEFT);

		// Row 1: Hồi Sinh Lượng
		int r1 = y0 + 1 * PORTRAIT_OFFLINE_STEP;
		GameCanvas.paintz.paintCheckPass(g, lx, r1 + 1, true, false);
		mFont.tahoma_7b_white.drawString(g, "Hồi Sinh Lượng", lx + 16, r1 + 1, mFont.LEFT);
		mFont.tahoma_7_yellow.drawString2(g, "Bắt buộc", rx, r1 + 2, mFont.RIGHT, 5.8f);

		// Row 2: Chết quá [15] lần dừng (Khóa)
		int r2 = y0 + 2 * PORTRAIT_OFFLINE_STEP;
		g.fillRoundRectAlpha(lx, r2 + 1, 13, 13, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.85f);
		g.setColor(0x555E6E);
		g.drawRoundRect(lx, r2 + 1, 13, 13, 4, 4);
		mFont.tahoma_7_grey.drawString(g, "Chết quá", lx + 16, r2 + 1, mFont.LEFT);
		g.fillRoundRectAlpha(lx + 64, r2, 22, 14, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.75f);
		g.setColor(0x4E5766);
		g.drawRoundRect(lx + 64, r2, 22, 14, 4, 4);
		mFont.tahoma_7_grey.drawStringVCenter(g, cfgMaxDeaths.ToString(), lx + 75, r2, 14, mFont.CENTER);
		mFont.tahoma_7_grey.drawString(g, "lần dừng (Khóa)", lx + 90, r2 + 1, mFont.LEFT);

		// Row 3: Auto HP, MP + [60%] [40%]
		int r3 = y0 + 3 * PORTRAIT_OFFLINE_STEP;
		int mpX = rx - 32;
		int hpX = mpX - 35;
		DrawCheckbox(g, lx, r3, "Auto HP, MP", cfgAutoHpMp, hpX - lx - 4, true);
		Paint.PaintObsidianInputBox(g, hpX, r3, 32, 14, cfgAutoHpMp, Paint.OBSIDIAN_GOLD_BORDER, false);
		(cfgAutoHpMp ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, cfgHpPercent + "%", hpX + 16, r3, 14, mFont.CENTER);
		Paint.PaintObsidianInputBox(g, mpX, r3, 32, 14, cfgAutoHpMp, Paint.OBSIDIAN_GOLD_BORDER, false);
		(cfgAutoHpMp ? mFont.tahoma_7_blue1 : mFont.tahoma_7_silver).drawStringVCenter(g, cfgMpPercent + "%", mpX + 16, r3, 14, mFont.CENTER);

		// Row 4: Auto dùng thức ăn + [Lv.70]
		int r4 = y0 + 4 * PORTRAIT_OFFLINE_STEP;
		int foodX = rx - 42;
		DrawCheckbox(g, lx, r4, "Auto dùng thức ăn", cfgAutoFood, foodX - lx - 4, true);
		Paint.PaintObsidianButton(g, foodX, r4 - 1, 42, 15, false, 4, cfgAutoFood);
		(cfgAutoFood ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Lv." + cfgFoodLevel, foodX + 21, r4 - 1, 15, mFont.CENTER);

		// Row 5: Chiêu hỗ trợ | Phân thân
		int r5 = y0 + 5 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r5, "Chiêu hỗ trợ", cfgAutoBuffSkills, midX - lx - 4, true);
		DrawCheckbox(g, midX, r5, "Phân thân", cfgUseClone, rx - midX, true);

		// Row 6: Tự sát khi hết MP
		int r6 = y0 + 6 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r6, "Tự sát khi hết MP", cfgSuicideOnNoMp, rx - lx, true);

		// Row 7: Skill + [Tự động] + [ID]
		int r7 = y0 + 7 * PORTRAIT_OFFLINE_STEP;
		mFont.tahoma_7_white.drawString(g, "Skill:", lx + 2, r7 + 1, mFont.LEFT);
		int skIdX = rx - 26;
		int skBtnX = lx + 32;
		int skBtnW = System.Math.Max(60, skIdX - 4 - skBtnX);
		Paint.PaintObsidianButton(g, skBtnX, r7 - 1, skBtnW, 15, false, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, TrimToWidth(mFont.tahoma_7_yellow, GetSelectedSkillLabel(), skBtnW - 6), skBtnX + skBtnW / 2, r7 - 1, 15, mFont.CENTER);
		Paint.PaintObsidianButton(g, skIdX, r7 - 1, 26, 15, false, 4, true);
		mFont.tahoma_7_white.drawStringVCenter(g, "ID", skIdX + 13, r7 - 1, 15, mFont.CENTER);

		// Row 8: Auto dùng item + [Nhập ID]
		int r8 = y0 + 8 * PORTRAIT_OFFLINE_STEP;
		int aiBtnW = 54;
		int aiBtnX = rx - aiBtnW;
		int aiCount = CountIdTokens(cfgAutoUseItemIds);
		string aiLbl = aiCount > 0 ? ("Auto dùng item (" + aiCount + ")") : "Auto dùng item";
		DrawCheckbox(g, lx, r8, aiLbl, cfgAutoUseItems, aiBtnX - lx - 4, true);
		Paint.PaintObsidianButton(g, aiBtnX, r8 - 1, aiBtnW, 15, false, 4, cfgAutoUseItems);
		(cfgAutoUseItems ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", aiBtnX + aiBtnW / 2, r8 - 1, 15, mFont.CENTER);

		// Row 9: Chọn khu + [5 8 12 / Nhập khu]
		int r9z = y0 + 9 * PORTRAIT_OFFLINE_STEP;
		bool zoneCtrlEnabled = serverSupportsV2 && _mapCanChangeZone;
		int zBtnW = 74;
		int zBtnX = rx - zBtnW;
		string zChkLbl = zoneCtrlEnabled ? "Chọn khu" : "Khu cố định";
		DrawCheckbox(g, lx, r9z, zChkLbl, zoneCtrlEnabled && cfgUseFarmZones, zBtnX - lx - 4, zoneCtrlEnabled);
		Paint.PaintObsidianButton(g, zBtnX, r9z - 1, zBtnW, 15, false, 4, zoneCtrlEnabled && cfgUseFarmZones);
		string zBtnTxt = string.IsNullOrEmpty(cfgFarmZones) ? "Nhập khu" : TrimToWidth(mFont.tahoma_7_yellow, cfgFarmZones, zBtnW - 6);
		((zoneCtrlEnabled && cfgUseFarmZones) ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, zBtnTxt, zBtnX + zBtnW / 2, r9z - 1, 15, mFont.CENTER);

		// Row 10: Divider + Header ĐÁNH QUÁI
		int r10h = y0 + 10 * PORTRAIT_OFFLINE_STEP;
		g.setColor(Paint.OBSIDIAN_SUB_BORDER);
		g.fillRect(lx, r10h + 1, rx - lx, 1);
		mFont.tahoma_7b_yellow.drawString(g, "ĐÁNH QUÁI", lx + 2, r10h + 5, mFont.LEFT);
		mFont.tahoma_7_silver.drawString(g, "(ID và Loại)", lx + 62, r10h + 5, mFont.LEFT);

		// Row 11: ID quái + [Nhập ID] + hint
		int r11m = y0 + 11 * PORTRAIT_OFFLINE_STEP;
		int mobBtnW = 52;
		int mobBtnX = rx - mobBtnW;
		int mobCnt = CountIdTokens(cfgMobIds);
		string mobLbl = (!cfgUseMobIdFilter || mobCnt == 0) ? "ID quái (Full map)" : ("ID quái (" + mobCnt + " ID)");
		DrawCheckbox(g, lx, r11m, mobLbl, cfgUseMobIdFilter, mobBtnX - lx - 4, true);
		Paint.PaintObsidianButton(g, mobBtnX, r11m - 1, mobBtnW, 15, false, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Nhập ID", mobBtnX + mobBtnW / 2, r11m - 1, 15, mFont.CENTER);

		// Row 12..14: 5 loại quái (2 cột rộng thoáng)
		int r12t = y0 + 12 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r12t, "Quái thường", cfgHitNormal, midX - lx - 4, true);
		DrawCheckbox(g, midX, r12t, "Tinh anh", cfgHitElite, rx - midX, true);
		int r13t = y0 + 13 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r13t, "Thủ lĩnh", cfgHitChief, midX - lx - 4, true);
		DrawCheckbox(g, midX, r13t, "Tà thú", cfgHitTaThu, rx - midX, true);
		int r14t = y0 + 14 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r14t, "Boss", cfgHitBoss, midX - lx - 4, true);

		// Row 15: Divider + Header NHẶT ĐỒ
		int r15d = y0 + 15 * PORTRAIT_OFFLINE_STEP;
		g.setColor(Paint.OBSIDIAN_SUB_BORDER);
		g.fillRect(lx, r15d + 1, rx - lx, 1);
		mFont.tahoma_7b_yellow.drawString(g, "NHẶT ĐỒ", lx + 2, r15d + 5, mFont.LEFT);

		// Row 16..18: Nhặt đồ
		int r16l = y0 + 16 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r16l, "Không nhặt gì", cfgLootNothing, rx - lx, true);
		int r17l = y0 + 17 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r17l, "Nhặt đồ Xịn", cfgLootGood, midX - lx - 4, !cfgLootNothing);
		DrawCheckbox(g, midX, r17l, "Nhặt tất cả", cfgLootAll, rx - midX, !cfgLootNothing);
		int r18l = y0 + 18 * PORTRAIT_OFFLINE_STEP;
		int lootBtnW = 52;
		int lootBtnX = rx - lootBtnW;
		bool lootBtnEnabled = !cfgLootNothing && cfgLootById;
		int lootCnt = CountIdTokens(cfgLootItemIds);
		string lootLbl = (lootBtnEnabled && lootCnt > 0) ? ("Nhặt theo ID (" + lootCnt + ")") : "Nhặt theo ID";
		DrawCheckbox(g, lx, r18l, lootLbl, cfgLootById, lootBtnX - lx - 4, !cfgLootNothing);
		Paint.PaintObsidianButton(g, lootBtnX, r18l - 1, lootBtnW, 15, false, 4, lootBtnEnabled);
		(lootBtnEnabled ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", lootBtnX + lootBtnW / 2, r18l - 1, 15, mFont.CENTER);

		// --- Footer 2 tầng tách bạch: dòng trạng thái/cảnh báo ở trên + nút Bắt đầu TREO căn giữa ở dưới ---
		GameScr.resetTranslate(g);
		string statusHint;
		mFont statusFont;
		if (!_loadedFromServer) { statusHint = "Đang đồng bộ dữ liệu..."; statusFont = mFont.tahoma_7_silver; }
		else if (!_activated) { statusHint = "Tài khoản chưa kích hoạt!"; statusFont = mFont.tahoma_7_red; }
		else if (!_canStartHere) { statusHint = _mapErrorMsg; statusFont = mFont.tahoma_7_red; }
		else { statusHint = "Tốc độ 100ms · Lưu cài đặt riêng từng Tab"; statusFont = mFont.tahoma_7_silver; }
		statusFont.drawString2(g, TrimToWidth(statusFont, statusHint, pw - 16), px + pw / 2, py + ph - 35, mFont.CENTER, 6.0f);

		int startW = 132;
		int startH = 19;
		int startX = px + (pw - startW) / 2;
		int startY = py + ph - 23;
		bool canClickStart = _loadedFromServer && _activated && _canStartHere;
		bool startHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(startX, startY, startW, startH);
		Paint.PaintObsidianButton(g, startX, startY, startW, startH, startHold || canClickStart, 5, canClickStart);
		if (canClickStart)
		{
			g.setColor(Paint.OBSIDIAN_GOLD_BRIGHT);
			g.drawRoundRect(startX, startY, startW, startH, 10, 10);
		}
		(canClickStart ? mFont.tahoma_7b_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Bắt đầu TREO", startX + startW / 2, startY, startH, mFont.CENTER);
	}
}
