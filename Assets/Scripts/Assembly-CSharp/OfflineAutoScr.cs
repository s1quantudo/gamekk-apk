using System;
using System.Text;

public class OfflineAutoScr : IActionListener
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
			if (ver != 1)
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
			dos.writeByte(1);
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

	private const int PORTRAIT_OFFLINE_ROWS = 18;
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

		// Row 9: Divider + Header ĐÁNH QUÁI
		int r9 = y0 + 9 * PORTRAIT_OFFLINE_STEP;
		g.setColor(Paint.OBSIDIAN_SUB_BORDER);
		g.fillRect(lx, r9 + 1, rx - lx, 1);
		mFont.tahoma_7b_yellow.drawString(g, "ĐÁNH QUÁI", lx + 2, r9 + 5, mFont.LEFT);
		mFont.tahoma_7_silver.drawString(g, "(ID và Loại)", lx + 62, r9 + 5, mFont.LEFT);

		// Row 10: ID quái + [Nhập ID] + hint
		int r10 = y0 + 10 * PORTRAIT_OFFLINE_STEP;
		int mobBtnW = 52;
		int mobBtnX = rx - mobBtnW;
		int mobCnt = CountIdTokens(cfgMobIds);
		string mobLbl = (!cfgUseMobIdFilter || mobCnt == 0) ? "ID quái (Full map)" : ("ID quái (" + mobCnt + " ID)");
		DrawCheckbox(g, lx, r10, mobLbl, cfgUseMobIdFilter, mobBtnX - lx - 4, true);
		Paint.PaintObsidianButton(g, mobBtnX, r10 - 1, mobBtnW, 15, false, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Nhập ID", mobBtnX + mobBtnW / 2, r10 - 1, 15, mFont.CENTER);

		// Row 11..13: 5 loại quái (2 cột rộng thoáng)
		int r11 = y0 + 11 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r11, "Quái thường", cfgHitNormal, midX - lx - 4, true);
		DrawCheckbox(g, midX, r11, "Tinh anh", cfgHitElite, rx - midX, true);
		int r12 = y0 + 12 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r12, "Thủ lĩnh", cfgHitChief, midX - lx - 4, true);
		DrawCheckbox(g, midX, r12, "Tà thú", cfgHitTaThu, rx - midX, true);
		int r13 = y0 + 13 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r13, "Boss", cfgHitBoss, midX - lx - 4, true);

		// Row 14: Divider + Header NHẶT ĐỒ
		int r14 = y0 + 14 * PORTRAIT_OFFLINE_STEP;
		g.setColor(Paint.OBSIDIAN_SUB_BORDER);
		g.fillRect(lx, r14 + 1, rx - lx, 1);
		mFont.tahoma_7b_yellow.drawString(g, "NHẶT ĐỒ", lx + 2, r14 + 5, mFont.LEFT);

		// Row 15..17: Nhặt đồ
		int r15 = y0 + 15 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r15, "Không nhặt gì", cfgLootNothing, rx - lx, true);
		int r16 = y0 + 16 * PORTRAIT_OFFLINE_STEP;
		DrawCheckbox(g, lx, r16, "Nhặt đồ Xịn", cfgLootGood, midX - lx - 4, !cfgLootNothing);
		DrawCheckbox(g, midX, r16, "Nhặt tất cả", cfgLootAll, rx - midX, !cfgLootNothing);
		int r17 = y0 + 17 * PORTRAIT_OFFLINE_STEP;
		int lootBtnW = 52;
		int lootBtnX = rx - lootBtnW;
		bool lootBtnEnabled = !cfgLootNothing && cfgLootById;
		int lootCnt = CountIdTokens(cfgLootItemIds);
		string lootLbl = (lootBtnEnabled && lootCnt > 0) ? ("Nhặt theo ID (" + lootCnt + ")") : "Nhặt theo ID";
		DrawCheckbox(g, lx, r17, lootLbl, cfgLootById, lootBtnX - lx - 4, !cfgLootNothing);
		Paint.PaintObsidianButton(g, lootBtnX, r17 - 1, lootBtnW, 15, false, 4, lootBtnEnabled);
		(lootBtnEnabled ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", lootBtnX + lootBtnW / 2, r17 - 1, 15, mFont.CENTER);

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

	private static void updateKeyOfflineAutoPortrait()
	{
		GameScr gs = GameScr.gI();
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		if (GameCanvas.keyPressedz[13] || GameCanvas.keyPressedz[15])
		{
			GameCanvas.clearKeyPressed();
			gs.resetButton();
			return;
		}

		int boxX = px + 8;
		int boxY = py + 36;
		int boxW = pw - 16;
		int boxH = ph - 74;
		bool releaseBeforeScroll = GameCanvas.isPointerJustRelease;
		ScrollResult sr = null;
		if (_repScroll != null)
		{
			_repScroll.setStyle(PORTRAIT_OFFLINE_ROWS, PORTRAIT_OFFLINE_STEP, boxX + 2, boxY + 2, boxW - 4, boxH - 4, true, 1);
			sr = _repScroll.updateKey();
			_repScroll.updatecm();
		}

		if (releaseBeforeScroll)
		{
			if (Paint.isPointInCloseButtonX(px, py, pw, GameCanvas.px, GameCanvas.py))
			{
				ClearPointer();
				gs.resetButton();
				return;
			}
			int buyW = 76;
			int buyH = 16;
			int buyX = px + pw - 28 - buyW - 4;
			int buyY = py + 5;
			if (GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH))
			{
				ClearPointer();
				if (!_activated)
				{
					GameCanvas.startOKDlg("Tài khoản chưa kích hoạt, không thể mua thời gian Treo OFF.");
					return;
				}
				Command ok = new Command(mResources.OK, _listener, CMD_BUY_INPUT_OK, null);
				GameCanvas.inputDlg.show("Nhập số giờ muốn mua (10.000 Lượng/giờ, 1-720):", ok, TField.INPUT_TYPE_NUMERIC);
				return;
			}
			int startW = 132;
			int startH = 19;
			int startX = px + (pw - startW) / 2;
			int startY = py + ph - 23;
			if (GameCanvas.isPointerHoldIn(startX, startY, startW, startH))
			{
				ClearPointer();
				if (!_loadedFromServer) { GameCanvas.startOKDlg("Đang tải thông tin từ máy chủ, vui lòng đợi giây lát."); return; }
				if (!_activated) { GameCanvas.startOKDlg("Tài khoản chưa kích hoạt! Vui lòng kích hoạt tài khoản trước khi sử dụng Treo OFF."); return; }
				if (!_canStartHere) { GameCanvas.startOKDlg(string.IsNullOrEmpty(_mapErrorMsg) ? "Không thể Treo OFF tại bản đồ này." : _mapErrorMsg); return; }
				if (!cfgHitNormal && !cfgHitElite && !cfgHitChief && !cfgHitTaThu && !cfgHitBoss) { GameCanvas.startOKDlg("Vui lòng tích chọn ít nhất 1 loại quái để đánh."); return; }
				if (_linhKhiRemainSec <= 0 && _freeRemainSec <= 0 && _paidRemainSec <= 0) { GameCanvas.startOKDlg("Bạn đã hết thời gian Treo OFF! Hãy bấm 'Mua thêm giờ' (10.000 Lượng/giờ)."); return; }
				SaveRms();
				GameCanvas.startYesNoDlg(
					"Bạn chắc chứ!!!\nBắt đầu Treo OFF tại bản đồ này? Game sẽ thoát về màn hình đăng nhập.",
					new Command(mResources.YES, _listener, CMD_START_CONFIRM_YES, null),
					new Command(mResources.NO, _listener, CMD_START_CONFIRM_NO, null));
				return;
			}
		}

		if (sr == null || !sr.isFinish || _repScroll.isDownWhenRunning)
		{
			return;
		}
		if (GameCanvas.px < boxX || GameCanvas.px > boxX + boxW || GameCanvas.py < boxY || GameCanvas.py > boxY + boxH)
		{
			return;
		}

		int lx = boxX + 6;
		int rx = boxX + boxW - 6;
		int midX = boxX + boxW / 2 + 2;
		int y0 = boxY + 5;
		int relY = GameCanvas.py - y0 + _repScroll.cmy;
		int row = (relY >= -2) ? (relY / PORTRAIT_OFFLINE_STEP) : -1;
		int tx = GameCanvas.px;

		switch (row)
		{
		case 3:
		{
			int mpX = rx - 32;
			int hpX = mpX - 35;
			if (tx >= mpX - 2)
			{
				ClearPointer();
				GameCanvas.inputDlg.show("Nhập %MP tự bơm (1 - 99):", new Command(mResources.OK, _listener, CMD_INPUT_MP_OK, null), TField.INPUT_TYPE_NUMERIC);
				GameCanvas.inputDlg.tfInput.setText(cfgMpPercent.ToString());
			}
			else if (tx >= hpX - 2)
			{
				ClearPointer();
				GameCanvas.inputDlg.show("Nhập %HP tự bơm (1 - 99):", new Command(mResources.OK, _listener, CMD_INPUT_HP_OK, null), TField.INPUT_TYPE_NUMERIC);
				GameCanvas.inputDlg.tfInput.setText(cfgHpPercent.ToString());
			}
			else
			{
				ClearPointer();
				cfgAutoHpMp = !cfgAutoHpMp;
				SaveRms();
			}
			break;
		}
		case 4:
		{
			int foodX = rx - 42;
			ClearPointer();
			if (tx >= foodX - 2) CycleFoodLevel();
			else cfgAutoFood = !cfgAutoFood;
			SaveRms();
			break;
		}
		case 5:
			ClearPointer();
			if (tx >= midX - 4) cfgUseClone = !cfgUseClone;
			else cfgAutoBuffSkills = !cfgAutoBuffSkills;
			SaveRms();
			break;
		case 6:
			ClearPointer();
			cfgSuicideOnNoMp = !cfgSuicideOnNoMp;
			SaveRms();
			break;
		case 7:
		{
			int skIdX = rx - 26;
			ClearPointer();
			if (tx >= skIdX - 2)
			{
				GameCanvas.inputDlg.show(BuildSkillHelpPrompt(), new Command(mResources.OK, _listener, CMD_INPUT_SKILL_OK, null), TField.INPUT_TYPE_NUMERIC);
				if (cfgAttackSkillId > 0) GameCanvas.inputDlg.tfInput.setText(cfgAttackSkillId.ToString());
			}
			else
			{
				CycleAttackSkill();
				SaveRms();
			}
			break;
		}
		case 8:
		{
			int aiBtnX = rx - 54;
			ClearPointer();
			if (tx >= aiBtnX - 2)
			{
				GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm tự dùng (cách nhau dấu phẩy, vd: 275,276,538):", new Command(mResources.OK, _listener, CMD_INPUT_AUTO_ITEM_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgAutoUseItemIds ?? string.Empty);
			}
			else
			{
				cfgAutoUseItems = !cfgAutoUseItems;
				SaveRms();
			}
			break;
		}
		case 10:
		{
			int mobBtnX = rx - 52;
			ClearPointer();
			if (tx >= mobBtnX - 2)
			{
				GameCanvas.inputDlg.show(BuildMobMapHelpPrompt(), new Command(mResources.OK, _listener, CMD_INPUT_MOB_IDS_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgMobIds ?? string.Empty);
			}
			else
			{
				cfgUseMobIdFilter = !cfgUseMobIdFilter;
				SaveRms();
			}
			break;
		}
		case 11:
			ClearPointer();
			if (tx >= midX - 4) cfgHitElite = !cfgHitElite;
			else cfgHitNormal = !cfgHitNormal;
			SaveRms();
			break;
		case 12:
			ClearPointer();
			if (tx >= midX - 4) cfgHitTaThu = !cfgHitTaThu;
			else cfgHitChief = !cfgHitChief;
			SaveRms();
			break;
		case 13:
			ClearPointer();
			cfgHitBoss = !cfgHitBoss;
			SaveRms();
			break;
		case 15:
			ClearPointer();
			cfgLootNothing = !cfgLootNothing;
			if (cfgLootNothing) { cfgLootGood = false; cfgLootAll = false; cfgLootById = false; }
			else if (!cfgLootGood && !cfgLootAll && !cfgLootById) cfgLootGood = true;
			SaveRms();
			break;
		case 16:
			ClearPointer();
			cfgLootNothing = false;
			if (tx >= midX - 4) { cfgLootAll = !cfgLootAll; if (cfgLootAll) cfgLootGood = false; }
			else { cfgLootGood = !cfgLootGood; if (cfgLootGood) cfgLootAll = false; }
			SaveRms();
			break;
		case 17:
		{
			int lootBtnX = rx - 52;
			ClearPointer();
			if (!cfgLootNothing && cfgLootById && tx >= lootBtnX - 2)
			{
				GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, _listener, CMD_INPUT_LOOT_IDS_OK, null), TField.INPUT_TYPE_ANY);
				GameCanvas.inputDlg.tfInput.setText(cfgLootItemIds ?? string.Empty);
			}
			else if (!cfgLootNothing)
			{
				cfgLootById = !cfgLootById;
				SaveRms();
			}
			break;
		}
		}
	}

	private static void paintOfflineAutoXL(mGraphics g)
	{
		if (GameCanvas.isPortraitUI())
		{
			paintOfflineAutoPortrait(g);
			return;
		}
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		Paint.paintCloseButtonX(g, px, py, pw, Paint.isDownCloseButtonX(px, py, pw));

		// --- Top Strip: Title + Quota Time + Buy Hours button ---
		int topY = py + 6;
		mFont.tahoma_7b_yellow.drawString(g, "TREO OFF", px + 10, topY + 3, mFont.LEFT);

		string timeStr = BuildQuotaSummaryText();
		mFont timeFont = !_activated
			? mFont.tahoma_7_red
			: (_linhKhiRemainSec > 0 ? mFont.tahoma_7_green : mFont.tahoma_7_white);
		timeFont.drawString(g, timeStr, px + 68, topY + 3, mFont.LEFT);

		int buyW = 78;
		int buyH = 17;
		int buyX = px + pw - 28 - buyW - 4;
		int buyY = py + 5;
		bool buyHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH);
		Paint.PaintObsidianButton(g, buyX, buyY, buyW, buyH, buyHold, 5, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Mua thêm giờ", buyX + buyW / 2, buyY, buyH, mFont.CENTER);

		// --- Main 2-Column Content Area ---
		int boxY = py + 27;
		int boxH = ph - 56; // 230 - 56 = 174px
		int gap = 6;
		int colW = (pw - 16 - gap) / 2;
		int leftX = px + 8;
		int rightX = leftX + colW + gap;

		Paint.paintSubFrame(g, leftX, boxY, colW, boxH, 6);
		Paint.paintSubFrame(g, rightX, boxY, colW, boxH, 6);

		// === LEFT COLUMN: Survival & Skills (8 clean rows @ 20px) ===
		int rowStep = 20;
		int ly = boxY + 6;

		// Row 0: Hồi Sinh Lượng (always checked & locked)
		GameCanvas.paintz.paintCheckPass(g, leftX + 6, ly + 1, true, false);
		mFont.tahoma_7b_white.drawString(g, "Hồi Sinh Lượng", leftX + 22, ly, mFont.LEFT);
		mFont.tahoma_7_yellow.drawString(g, "Bắt buộc·Hết lượng dừng", leftX + 102, ly + 1, mFont.LEFT);

		// Row 1: Chết quá [15] lần tự dừng (DISABLED & LOCKED visuals)
		int r1Y = ly + rowStep * 1;
		g.fillRoundRectAlpha(leftX + 6, r1Y + 1, 13, 13, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.85f);
		g.setColor(0x555E6E);
		g.drawRoundRect(leftX + 6, r1Y + 1, 13, 13, 4, 4);
		mFont.tahoma_7_grey.drawString(g, "Chết quá", leftX + 22, r1Y + 1, mFont.LEFT);
		g.fillRoundRectAlpha(leftX + 68, r1Y, 24, 14, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.75f);
		g.setColor(0x4E5766);
		g.drawRoundRect(leftX + 68, r1Y, 24, 14, 4, 4);
		mFont.tahoma_7_grey.drawStringVCenter(g, cfgMaxDeaths.ToString(), leftX + 80, r1Y, 14, mFont.CENTER);
		mFont.tahoma_7_grey.drawString(g, "lần dừng (Khóa)", leftX + 95, r1Y + 1, mFont.LEFT);

		// Row 2: Auto HP, MP + [%HP] [%MP]
		int r2Y = ly + rowStep * 2;
		DrawCheckbox(g, leftX + 6, r2Y, "Auto HP, MP", cfgAutoHpMp, 86, true);
		int hpBoxX = leftX + 94;
		int mpBoxX = leftX + 132;
		bool hpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(hpBoxX, r2Y - 1, 34, 16);
		Paint.PaintObsidianInputBox(g, hpBoxX, r2Y, 34, 14, cfgAutoHpMp, Paint.OBSIDIAN_GOLD_BORDER, hpHold);
		(cfgAutoHpMp ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, cfgHpPercent + "%", hpBoxX + 17, r2Y, 14, mFont.CENTER);
		bool mpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(mpBoxX, r2Y - 1, 34, 16);
		Paint.PaintObsidianInputBox(g, mpBoxX, r2Y, 34, 14, cfgAutoHpMp, Paint.OBSIDIAN_GOLD_BORDER, mpHold);
		(cfgAutoHpMp ? mFont.tahoma_7_blue1 : mFont.tahoma_7_silver).drawStringVCenter(g, cfgMpPercent + "%", mpBoxX + 17, r2Y, 14, mFont.CENTER);

		// Row 3: Auto dùng thức ăn + [Lv.70]
		int r3Y = ly + rowStep * 3;
		DrawCheckbox(g, leftX + 6, r3Y, "Auto dùng thức ăn", cfgAutoFood, 114, true);
		int foodX = leftX + 124;
		bool foodHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(foodX, r3Y - 1, 42, 16);
		Paint.PaintObsidianButton(g, foodX, r3Y - 1, 42, 15, foodHold, 4, cfgAutoFood);
		(cfgAutoFood ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Lv." + cfgFoodLevel, foodX + 21, r3Y - 1, 15, mFont.CENTER);

		// Row 4: Chiêu hỗ trợ + Phân thân
		int r4Y = ly + rowStep * 4;
		DrawCheckbox(g, leftX + 6, r4Y, "Chiêu hỗ trợ", cfgAutoBuffSkills, 90, true);
		DrawCheckbox(g, leftX + 102, r4Y, "Phân thân", cfgUseClone, 90, true);

		// Row 5: Tự sát khi hết MP
		int r5Y = ly + rowStep * 5;
		DrawCheckbox(g, leftX + 6, r5Y, "Tự sát khi hết MP", cfgSuicideOnNoMp, 140, true);

		// Row 6: Skill đánh + selector pill + ID mini btn
		int r6Y = ly + rowStep * 6;
		mFont.tahoma_7_white.drawString(g, "Skill:", leftX + 8, r6Y + 1, mFont.LEFT);
		int skBtnX = leftX + 38;
		int skBtnW = colW - 72;
		bool skHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(skBtnX, r6Y - 1, skBtnW, 16);
		Paint.PaintObsidianButton(g, skBtnX, r6Y - 1, skBtnW, 15, skHold, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, TrimLabel(GetSelectedSkillLabel(), 18), skBtnX + skBtnW / 2, r6Y - 1, 15, mFont.CENTER);
		int skIdX = skBtnX + skBtnW + 3;
		bool skIdHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(skIdX, r6Y - 1, 24, 16);
		Paint.PaintObsidianButton(g, skIdX, r6Y - 1, 24, 15, skIdHold, 4, true);
		mFont.tahoma_7_white.drawStringVCenter(g, "ID", skIdX + 12, r6Y - 1, 15, mFont.CENTER);

		// Row 7: Auto dùng vật phẩm + [Nhập ID]
		int r7Y = ly + rowStep * 7;
		DrawCheckbox(g, leftX + 6, r7Y, "Auto dùng item", cfgAutoUseItems, 96, true);
		int autoItBtnX = leftX + 106;
		int autoItBtnW = 54;
		bool aiHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(autoItBtnX, r7Y - 1, autoItBtnW, 16);
		Paint.PaintObsidianButton(g, autoItBtnX, r7Y - 1, autoItBtnW, 15, aiHold, 4, cfgAutoUseItems);
		(cfgAutoUseItems ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", autoItBtnX + autoItBtnW / 2, r7Y - 1, 15, mFont.CENTER);
		int aiCount = CountIdTokens(cfgAutoUseItemIds);
		if (aiCount > 0)
		{
			mFont.tahoma_7_green.drawString(g, "(" + aiCount + ")", autoItBtnX + autoItBtnW + 4, r7Y + 1, mFont.LEFT);
		}

		// === RIGHT COLUMN: Combat (Part 1 + Part 2 AND) + Loot (4 modes) ===
		int ry = boxY + 5;
		mFont.tahoma_7b_yellow.drawString(g, "ĐÁNH QUÁI", rightX + 8, ry, mFont.LEFT);
		mFont.tahoma_7_silver.drawString(g, "(ID và Loại)", rightX + 66, ry, mFont.LEFT);

		// Part 1: ID quái + [Nhập ID] + count/Full map
		int mIdY = ry + 16;
		DrawCheckbox(g, rightX + 6, mIdY, "ID quái", cfgUseMobIdFilter, 58, true);
		int mobBtnX = rightX + 68;
		int mobBtnW = 52;
		bool mobBtnHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(mobBtnX, mIdY - 1, mobBtnW, 16);
		Paint.PaintObsidianButton(g, mobBtnX, mIdY - 1, mobBtnW, 15, mobBtnHold, 4, true);
		mFont.tahoma_7_yellow.drawStringVCenter(g, "Nhập ID", mobBtnX + mobBtnW / 2, mIdY - 1, 15, mFont.CENTER);
		int mobCnt = CountIdTokens(cfgMobIds);
		string mobHint = (!cfgUseMobIdFilter || mobCnt == 0) ? "Full map" : (mobCnt + " ID");
		(cfgUseMobIdFilter && mobCnt > 0 ? mFont.tahoma_7_green : mFont.tahoma_7_silver).drawString(g, mobHint, mobBtnX + mobBtnW + 5, mIdY + 1, mFont.LEFT);

		// Part 2: 5 Mob Types (2 columns x 3 rows)
		int mt1Y = ry + 36;
		int mt2Y = ry + 54;
		int mt3Y = ry + 72;
		int rightCol2X = rightX + colW / 2 + 2;
		DrawCheckbox(g, rightX + 6, mt1Y, "Quái thường", cfgHitNormal, 90, true);
		DrawCheckbox(g, rightCol2X, mt1Y, "Tinh anh", cfgHitElite, 86, true);
		DrawCheckbox(g, rightX + 6, mt2Y, "Thủ lĩnh", cfgHitChief, 90, true);
		DrawCheckbox(g, rightCol2X, mt2Y, "Tà thú", cfgHitTaThu, 86, true);
		DrawCheckbox(g, rightX + 6, mt3Y, "Boss", cfgHitBoss, 90, true);

		// Divider
		int divY = ry + 91;
		g.setColor(Paint.OBSIDIAN_SUB_BORDER);
		g.fillRect(rightX + 8, divY, colW - 16, 1);

		// Section 2: NHẶT ĐỒ (4 checkboxes)
		int lootHdrY = divY + 4;
		mFont.tahoma_7b_yellow.drawString(g, "NHẶT ĐỒ", rightX + 8, lootHdrY, mFont.LEFT);

		int l1Y = lootHdrY + 15;
		int l2Y = lootHdrY + 33;
		int l3Y = lootHdrY + 51;
		DrawCheckbox(g, rightX + 6, l1Y, "Không nhặt gì", cfgLootNothing, 120, true);
		DrawCheckbox(g, rightX + 6, l2Y, "Nhặt đồ Xịn", cfgLootGood, 90, !cfgLootNothing);
		DrawCheckbox(g, rightCol2X, l2Y, "Nhặt tất cả", cfgLootAll, 86, !cfgLootNothing);
		DrawCheckbox(g, rightX + 6, l3Y, "Nhặt theo ID", cfgLootById, 86, !cfgLootNothing);

		int lootBtnX = rightX + 96;
		int lootBtnW = 52;
		bool lootBtnEnabled = !cfgLootNothing && cfgLootById;
		bool lootBtnHold = lootBtnEnabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lootBtnX, l3Y - 1, lootBtnW, 16);
		Paint.PaintObsidianButton(g, lootBtnX, l3Y - 1, lootBtnW, 15, lootBtnHold, 4, lootBtnEnabled);
		(lootBtnEnabled ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Nhập ID", lootBtnX + lootBtnW / 2, l3Y - 1, 15, mFont.CENTER);
		int lootCnt = CountIdTokens(cfgLootItemIds);
		if (lootBtnEnabled && lootCnt > 0)
		{
			mFont.tahoma_7_green.drawString(g, "(" + lootCnt + ")", lootBtnX + lootBtnW + 4, l3Y + 1, mFont.LEFT);
		}

		// --- Bottom Strip: Status hint + prominent gold-bordered "Bắt đầu TREO" button ---
		int botY = py + ph - 25;
		int startW = 114;
		int startH = 20;
		int startX = px + pw - 10 - startW;

		string statusHint;
		mFont statusFont;
		if (!_loadedFromServer)
		{
			statusHint = "Đang đồng bộ dữ liệu...";
			statusFont = mFont.tahoma_7_silver;
		}
		else if (!_activated)
		{
			statusHint = "Tài khoản chưa kích hoạt!";
			statusFont = mFont.tahoma_7_red;
		}
		else if (!_canStartHere)
		{
			statusHint = TrimLabel(_mapErrorMsg, 48);
			statusFont = mFont.tahoma_7_red;
		}
		else
		{
			statusHint = "Tốc độ 100ms · Lưu cài đặt riêng từng Tab";
			statusFont = mFont.tahoma_7_silver;
		}
		statusFont.drawStringVCenter(g, statusHint, px + 10, botY, startH, mFont.LEFT);

		bool canClickStart = _loadedFromServer && _activated && _canStartHere;
		bool startHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(startX, botY, startW, startH);
		Paint.PaintObsidianButton(g, startX, botY, startW, startH, startHold || canClickStart, 5, canClickStart);
		if (canClickStart)
		{
			g.setColor(Paint.OBSIDIAN_GOLD_BRIGHT);
			g.drawRoundRect(startX, botY, startW, startH, 10, 10);
		}
		(canClickStart ? mFont.tahoma_7b_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, "Bắt đầu TREO", startX + startW / 2, botY, startH, mFont.CENTER);
	}

	private static void updateKeyOfflineAutoXL()
	{
		if (GameCanvas.isPortraitUI())
		{
			updateKeyOfflineAutoPortrait();
			return;
		}
		GameScr gs = GameScr.gI();
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		if (GameCanvas.keyPressedz[13] || GameCanvas.keyPressedz[15])
		{
			GameCanvas.clearKeyPressed();
			gs.resetButton();
			return;
		}

		if (!GameCanvas.isPointerJustRelease)
		{
			return;
		}

		// Close X button
		if (Paint.isPointInCloseButtonX(px, py, pw, GameCanvas.px, GameCanvas.py))
		{
			ClearPointer();
			gs.resetButton();
			return;
		}

		// Buy Hours button
		int buyW = 78;
		int buyH = 17;
		int buyX = px + pw - 28 - buyW - 4;
		int buyY = py + 5;
		if (GameCanvas.isPointerHoldIn(buyX, buyY, buyW, buyH))
		{
			ClearPointer();
			if (!_activated)
			{
				GameCanvas.startOKDlg("Tài khoản chưa kích hoạt, không thể mua thời gian Treo OFF.");
				return;
			}
			Command ok = new Command(mResources.OK, _listener, CMD_BUY_INPUT_OK, null);
			GameCanvas.inputDlg.show("Nhập số giờ muốn mua (10.000 Lượng/giờ, 1-720):", ok, TField.INPUT_TYPE_NUMERIC);
			return;
		}

		// Bottom Start button
		int botY = py + ph - 25;
		int startW = 114;
		int startH = 20;
		int startX = px + pw - 10 - startW;
		if (GameCanvas.isPointerHoldIn(startX, botY, startW, startH))
		{
			ClearPointer();
			if (!_loadedFromServer)
			{
				GameCanvas.startOKDlg("Đang tải thông tin từ máy chủ, vui lòng đợi giây lát.");
				return;
			}
			if (!_activated)
			{
				GameCanvas.startOKDlg("Tài khoản chưa kích hoạt! Vui lòng kích hoạt tài khoản trước khi sử dụng Treo OFF.");
				return;
			}
			if (!_canStartHere)
			{
				GameCanvas.startOKDlg(string.IsNullOrEmpty(_mapErrorMsg) ? "Không thể Treo OFF tại bản đồ này." : _mapErrorMsg);
				return;
			}
			if (!cfgHitNormal && !cfgHitElite && !cfgHitChief && !cfgHitTaThu && !cfgHitBoss)
			{
				GameCanvas.startOKDlg("Vui lòng tích chọn ít nhất 1 loại quái để đánh.");
				return;
			}
			if (_linhKhiRemainSec <= 0 && _freeRemainSec <= 0 && _paidRemainSec <= 0)
			{
				GameCanvas.startOKDlg("Bạn đã hết thời gian Treo OFF! Hãy bấm 'Mua thêm giờ' (10.000 Lượng/giờ).");
				return;
			}
			SaveRms();
			GameCanvas.startYesNoDlg(
				"Bạn chắc chứ!!!\nBắt đầu Treo OFF tại bản đồ này? Game sẽ thoát về màn hình đăng nhập.",
				new Command(mResources.YES, _listener, CMD_START_CONFIRM_YES, null),
				new Command(mResources.NO, _listener, CMD_START_CONFIRM_NO, null));
			return;
		}

		int boxY = py + 27;
		int gap = 6;
		int colW = (pw - 16 - gap) / 2;
		int leftX = px + 8;
		int rightX = leftX + colW + gap;
		int rowStep = 20;
		int ly = boxY + 6;

		// Left Row 0 (HSL locked) & Row 1 (Max deaths locked disabled) -> ignore clicks cleanly!

		// Left Row 2: Auto HP, MP + [%HP] [%MP]
		int r2Y = ly + rowStep * 2;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r2Y - 2, 86, 18))
		{
			ClearPointer();
			cfgAutoHpMp = !cfgAutoHpMp;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 94, r2Y - 2, 34, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_HP_OK, null);
			GameCanvas.inputDlg.show("Nhập %HP tự bơm (1 - 99):", ok, TField.INPUT_TYPE_NUMERIC);
			GameCanvas.inputDlg.tfInput.setText(cfgHpPercent.ToString());
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 132, r2Y - 2, 34, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_MP_OK, null);
			GameCanvas.inputDlg.show("Nhập %MP tự bơm (1 - 99):", ok, TField.INPUT_TYPE_NUMERIC);
			GameCanvas.inputDlg.tfInput.setText(cfgMpPercent.ToString());
			return;
		}

		// Left Row 3: Auto Food + Level cycle
		int r3Y = ly + rowStep * 3;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r3Y - 2, 114, 18))
		{
			ClearPointer();
			cfgAutoFood = !cfgAutoFood;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 124, r3Y - 2, 44, 18))
		{
			ClearPointer();
			CycleFoodLevel();
			SaveRms();
			return;
		}

		// Left Row 4: Chiêu hỗ trợ + Phân thân
		int r4Y = ly + rowStep * 4;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r4Y - 2, 92, 18))
		{
			ClearPointer();
			cfgAutoBuffSkills = !cfgAutoBuffSkills;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 100, r4Y - 2, 94, 18))
		{
			ClearPointer();
			cfgUseClone = !cfgUseClone;
			SaveRms();
			return;
		}

		// Left Row 5: Tự sát khi hết MP
		int r5Y = ly + rowStep * 5;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r5Y - 2, 140, 18))
		{
			ClearPointer();
			cfgSuicideOnNoMp = !cfgSuicideOnNoMp;
			SaveRms();
			return;
		}

		// Left Row 6: Skill selector pill + ID button
		int r6Y = ly + rowStep * 6;
		int skBtnX = leftX + 38;
		int skBtnW = colW - 72;
		if (GameCanvas.isPointerHoldIn(skBtnX, r6Y - 2, skBtnW, 18))
		{
			ClearPointer();
			CycleAttackSkill();
			SaveRms();
			return;
		}
		int skIdX = skBtnX + skBtnW + 3;
		if (GameCanvas.isPointerHoldIn(skIdX, r6Y - 2, 26, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_SKILL_OK, null);
			GameCanvas.inputDlg.show(BuildSkillHelpPrompt(), ok, TField.INPUT_TYPE_NUMERIC);
			if (cfgAttackSkillId > 0)
			{
				GameCanvas.inputDlg.tfInput.setText(cfgAttackSkillId.ToString());
			}
			return;
		}

		// Left Row 7: Auto dùng item + [Nhập ID]
		int r7Y = ly + rowStep * 7;
		if (GameCanvas.isPointerHoldIn(leftX + 4, r7Y - 2, 96, 18))
		{
			ClearPointer();
			cfgAutoUseItems = !cfgAutoUseItems;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(leftX + 106, r7Y - 2, 54, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_AUTO_ITEM_OK, null);
			GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm tự dùng (cách nhau dấu phẩy, vd: 275,276,538):", ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgAutoUseItemIds ?? string.Empty);
			return;
		}

		// Right Column: Combat
		int ry = boxY + 5;
		int mIdY = ry + 16;
		if (GameCanvas.isPointerHoldIn(rightX + 4, mIdY - 2, 60, 18))
		{
			ClearPointer();
			cfgUseMobIdFilter = !cfgUseMobIdFilter;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 68, mIdY - 2, 52, 18))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_MOB_IDS_OK, null);
			GameCanvas.inputDlg.show(BuildMobMapHelpPrompt(), ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgMobIds ?? string.Empty);
			return;
		}

		int mt1Y = ry + 36;
		int mt2Y = ry + 54;
		int mt3Y = ry + 72;
		int rightCol2X = rightX + colW / 2 + 2;
		if (GameCanvas.isPointerHoldIn(rightX + 4, mt1Y - 2, 92, 17))
		{
			ClearPointer();
			cfgHitNormal = !cfgHitNormal;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightCol2X - 2, mt1Y - 2, 88, 17))
		{
			ClearPointer();
			cfgHitElite = !cfgHitElite;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, mt2Y - 2, 92, 17))
		{
			ClearPointer();
			cfgHitChief = !cfgHitChief;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightCol2X - 2, mt2Y - 2, 88, 17))
		{
			ClearPointer();
			cfgHitTaThu = !cfgHitTaThu;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, mt3Y - 2, 92, 17))
		{
			ClearPointer();
			cfgHitBoss = !cfgHitBoss;
			SaveRms();
			return;
		}

		// Right Column: Loot (4 modes)
		int divY = ry + 91;
		int lootHdrY = divY + 4;
		int l1Y = lootHdrY + 15;
		int l2Y = lootHdrY + 33;
		int l3Y = lootHdrY + 51;

		if (GameCanvas.isPointerHoldIn(rightX + 4, l1Y - 2, 120, 17))
		{
			ClearPointer();
			cfgLootNothing = !cfgLootNothing;
			if (cfgLootNothing)
			{
				cfgLootGood = false;
				cfgLootAll = false;
				cfgLootById = false;
			}
			else if (!cfgLootGood && !cfgLootAll && !cfgLootById)
			{
				cfgLootGood = true;
			}
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, l2Y - 2, 92, 17))
		{
			ClearPointer();
			cfgLootNothing = false;
			cfgLootGood = !cfgLootGood;
			if (cfgLootGood) cfgLootAll = false;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightCol2X - 2, l2Y - 2, 88, 17))
		{
			ClearPointer();
			cfgLootNothing = false;
			cfgLootAll = !cfgLootAll;
			if (cfgLootAll) cfgLootGood = false;
			SaveRms();
			return;
		}
		if (GameCanvas.isPointerHoldIn(rightX + 4, l3Y - 2, 88, 17))
		{
			ClearPointer();
			if (!cfgLootNothing)
			{
				cfgLootById = !cfgLootById;
				SaveRms();
			}
			return;
		}
		if (!cfgLootNothing && cfgLootById && GameCanvas.isPointerHoldIn(rightX + 96, l3Y - 2, 54, 17))
		{
			ClearPointer();
			Command ok = new Command(mResources.OK, _listener, CMD_INPUT_LOOT_IDS_OK, null);
			GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", ok, TField.INPUT_TYPE_ANY);
			GameCanvas.inputDlg.tfInput.setText(cfgLootItemIds ?? string.Empty);
			return;
		}
	}

	// ==================== HARVEST REPORT PANEL (SIZE XL - 3 COLUMNS) ====================

	private static void paintReportPanel(mGraphics g)
	{
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		Paint.paintCloseButtonX(g, px, py, pw, Paint.isDownCloseButtonX(px, py, pw));

		mFont.tahoma_7b_yellow.drawString(g, "BÁO CÁO THU HOẠCH TREO OFF", px + pw / 2, py + 8, mFont.CENTER);

		// Summary sub-box: màn dọc xếp 2 cột x 5 dòng thoáng; màn ngang giữ nguyên 3 cột
		bool portRep = GameCanvas.isPortraitUI();
		int sumX = px + 8;
		int sumY = py + 26;
		int sumW = pw - 16;
		int sumH = portRep ? 80 : 58;
		Paint.paintSubFrame(g, sumX, sumY, sumW, sumH, 6);

		string timeText = "Thời gian: " + FormatDuration(_repDurationSec);
		string expText = "Exp: +" + FormatLong(_repExpGained) + (_repLevelsGained > 0 ? (" (+" + _repLevelsGained + " Lv)") : string.Empty);
		string yenText = "Yên: +" + FormatLong(_repYenGained);
		string xuText = (_repValidFields & 1) != 0 ? ("Xu: +" + FormatLong(_repXuGained)) : "Xu: --";
		string luongText = (_repValidFields & 2) != 0 ? ("Lượng: +" + FormatLong(_repLuongGained)) : "Lượng: --";
		string coinText = "CoinGKK: +" + FormatLong(_repCoinGkkGained);
		string reasonText = "Lí do: " + _repStopReason;
		string deathText = "Hi sinh: " + _repDeaths + " lần";
		string mobText = (_repValidFields & 4) != 0
			? ("Quái: " + _repNormalKills + "-" + _repEliteKills + "-" + _repChiefKills)
			: ("Quái: " + FormatLong(_repMobsKilled));

		if (portRep)
		{
			int colW2 = sumW / 2;
			int c1X = sumX + 6;
			int c2X = sumX + colW2 + 6;
			int maxW1 = colW2 - 10;
			int maxW2 = (sumX + sumW) - c2X - 4;
			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(sumX + colW2, sumY + 5, 1, sumH - 10);
			int ry0 = sumY + 5;
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, timeText, maxW1), c1X, ry0 + 0 * 14, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, expText, maxW1), c1X, ry0 + 1 * 14, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, yenText, maxW1), c1X, ry0 + 2 * 14, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, xuText, maxW1), c1X, ry0 + 3 * 14, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, luongText, maxW1), c1X, ry0 + 4 * 14, mFont.LEFT);

			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, coinText, maxW2), c2X, ry0 + 0 * 14, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, reasonText, maxW2), c2X, ry0 + 1 * 14, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, deathText, maxW2), c2X, ry0 + 2 * 14, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, mobText, maxW2), c2X, ry0 + 3 * 14, mFont.LEFT);
		}
		else
		{
			int colW = sumW / 3;
			int col1X = sumX + 6;
			int col2X = sumX + colW + 6;
			int col3X = sumX + colW * 2 + 6;
			int col1MaxW = colW - 10;
			int col2MaxW = colW - 10;
			int col3MaxW = (sumX + sumW) - col3X - 4;
			int r1Y = sumY + 6;
			int r2Y = sumY + 22;
			int r3Y = sumY + 38;

			g.setColor(Paint.OBSIDIAN_SUB_BORDER);
			g.fillRect(sumX + colW, sumY + 5, 1, sumH - 10);
			g.fillRect(sumX + colW * 2, sumY + 5, 1, sumH - 10);

			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, timeText, col1MaxW), col1X, r1Y, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, expText, col1MaxW), col1X, r2Y, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, yenText, col1MaxW), col1X, r3Y, mFont.LEFT);

			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, xuText, col2MaxW), col2X, r1Y, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, luongText, col2MaxW), col2X, r2Y, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, coinText, col2MaxW), col2X, r3Y, mFont.LEFT);

			mFont.tahoma_7_yellow.drawString(g, TrimToWidth(mFont.tahoma_7_yellow, reasonText, col3MaxW), col3X, r1Y, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, deathText, col3MaxW), col3X, r2Y, mFont.LEFT);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, mobText, col3MaxW), col3X, r3Y, mFont.LEFT);
		}

		// Items sub-box (scrollable)
		int listX = px + 8;
		int listY = sumY + sumH + 6;
		int listW = pw - 16;
		int listH = ph - (listY - py) - 10;
		Paint.paintSubFrame(g, listX, listY, listW, listH, 6);

		if (_repItems == null || _repItems.Length == 0)
		{
			mFont.tahoma_7_silver.drawStringVCenter(g, "Không có vật phẩm mới thu hoạch trong phiên này.", listX + listW / 2, listY, listH, mFont.CENTER);
			return;
		}

		int rowH = 22;
		int cols = portRep ? 1 : 2;
		int rows = (_repItems.Length + cols - 1) / cols;
		_repScroll.setStyle(rows, rowH, listX + 2, listY + 2, listW - 4, listH - 4, true, 1);
		_repScroll.setClip(g, listX + 2, listY + 2, listW - 4, listH - 4);

		int cellW = (cols == 1) ? (listW - 12) : ((listW - 12) / 2);
		for (int i = 0; i < _repItems.Length; i++)
		{
			int row = i / cols;
			int col = i % cols;
			int ix = listX + 6 + col * (cellW + 4);
			int iy = listY + 4 + row * rowH;
			ReportItem it = _repItems[i];
			if (it.iconId > 0)
			{
				SmallImage.drawSmallImage(g, it.iconId, ix + 9, iy + 9, 0, StaticObj.VCENTER_HCENTER);
			}
			string qtyStr = "x" + FormatLong(it.qty);
			int qtyW = mFont.tahoma_7_yellow.getWidth(qtyStr);
			mFont.tahoma_7_white.drawString(g, TrimToWidth(mFont.tahoma_7_white, it.name, cellW - 28 - qtyW), ix + 22, iy + 4, mFont.LEFT);
			mFont.tahoma_7_yellow.drawString(g, qtyStr, ix + cellW - 4, iy + 4, mFont.RIGHT);
		}
		GameScr.resetTranslate(g);
	}

	private static void updateKeyReportPanel()
	{
		GameScr gs = GameScr.gI();
		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;

		if (_repScroll != null)
		{
			_repScroll.updateKey();
			_repScroll.updatecm();
		}

		if (GameCanvas.keyPressedz[13] || GameCanvas.keyPressedz[15])
		{
			GameCanvas.clearKeyPressed();
			gs.resetButton();
			return;
		}
		if (GameCanvas.isPointerJustRelease && Paint.isPointInCloseButtonX(px, py, pw, GameCanvas.px, GameCanvas.py))
		{
			ClearPointer();
			gs.resetButton();
		}
	}

	// ==================== UI HELPERS ====================

	private static void ClearPointer()
	{
		GameCanvas.isPointerClick = false;
		GameCanvas.isPointerJustRelease = false;
		GameCanvas.isPointerDown = false;
	}

	private static void DrawCheckbox(mGraphics g, int x, int y, string label, bool isChecked, int hitW, bool enabled)
	{
		bool hold = enabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x - 2, y - 2, hitW, 18);
		if (enabled)
		{
			GameCanvas.paintz.paintCheckPass(g, x, y + 1, isChecked, hold);
			(isChecked ? mFont.tahoma_7_white : mFont.tahoma_7_silver).drawString(g, label, x + 16, y + 1, mFont.LEFT);
		}
		else
		{
			g.fillRoundRectAlpha(x, y + 1, 13, 13, 4, Paint.OBSIDIAN_BTN_DISABLED, 0.8f);
			g.setColor(0x555E6E);
			g.drawRoundRect(x, y + 1, 13, 13, 4, 4);
			mFont.tahoma_7_grey.drawString(g, label, x + 16, y + 1, mFont.LEFT);
		}
	}

	private static string BuildQuotaSummaryText()
	{
		if (!_loadedFromServer)
		{
			return "Đang tải quỹ thời gian...";
		}
		if (!_activated)
		{
			return "Tài khoản chưa kích hoạt!";
		}
		if (_linhKhiRemainSec > 0)
		{
			long days = _linhKhiRemainSec / 86400L;
			long hours = (_linhKhiRemainSec % 86400L) / 3600L;
			if (days > 0)
			{
				return "Thẻ Linh Khí: Còn " + days + " ngày " + hours + "h";
			}
			long mins = (_linhKhiRemainSec % 3600L) / 60L;
			return "Thẻ Linh Khí: Còn " + hours + "h " + mins + "p";
		}
		return "Miễn phí: " + FormatHHMM(_freeRemainSec) + " | Đã mua: " + FormatHHMM(_paidRemainSec);
	}

	private static string GetSelectedSkillLabel()
	{
		if (cfgAttackSkillId <= 0)
		{
			return "Tự động (Max 5 ô)";
		}
		if (_skillsInBar != null)
		{
			for (int i = 0; i < _skillsInBar.Length; i++)
			{
				if (_skillsInBar[i].id == cfgAttackSkillId)
				{
					return "[" + _skillsInBar[i].id + "] " + _skillsInBar[i].name;
				}
			}
		}
		return "Skill ID " + cfgAttackSkillId;
	}

	private static void CycleFoodLevel()
	{
		int idx = -1;
		for (int i = 0; i < FOOD_LEVELS.Length; i++)
		{
			if (FOOD_LEVELS[i] == cfgFoodLevel)
			{
				idx = i;
				break;
			}
		}
		cfgFoodLevel = FOOD_LEVELS[(idx + 1) % FOOD_LEVELS.Length];
	}

	private static void CycleAttackSkill()
	{
		if (_skillsInBar == null || _skillsInBar.Length == 0)
		{
			cfgAttackSkillId = 0;
			return;
		}
		if (cfgAttackSkillId <= 0)
		{
			cfgAttackSkillId = _skillsInBar[0].id;
			return;
		}
		for (int i = 0; i < _skillsInBar.Length; i++)
		{
			if (_skillsInBar[i].id == cfgAttackSkillId)
			{
				if (i + 1 < _skillsInBar.Length)
				{
					cfgAttackSkillId = _skillsInBar[i + 1].id;
				}
				else
				{
					cfgAttackSkillId = 0;
				}
				return;
			}
		}
		cfgAttackSkillId = 0;
	}

	private static string BuildSkillHelpPrompt()
	{
		StringBuilder sb = new StringBuilder("Nhập ID skill đánh (để trống = Tự động):");
		if (_skillsInBar != null && _skillsInBar.Length > 0)
		{
			sb.Append("\n");
			for (int i = 0; i < _skillsInBar.Length; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append("[").Append(_skillsInBar[i].id).Append("] ").Append(_skillsInBar[i].name);
			}
		}
		return sb.ToString();
	}

	private static string BuildMobMapHelpPrompt()
	{
		StringBuilder sb = new StringBuilder("Nhập ID quái (vd: 12,15):");
		if (_mobsInMap != null && _mobsInMap.Length > 0)
		{
			sb.Append("\nMap này: ");
			int maxShow = System.Math.Min(_mobsInMap.Length, 8);
			for (int i = 0; i < maxShow; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append("[").Append(_mobsInMap[i].id).Append("] ").Append(_mobsInMap[i].name);
			}
			if (_mobsInMap.Length > maxShow)
			{
				sb.Append("...");
			}
		}
		else
		{
			sb.Append("\nKhông có quái trong map này.");
		}
		return sb.ToString();
	}

	private static string CleanIdText(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return string.Empty;
		}
		StringBuilder sb = new StringBuilder();
		string[] parts = raw.Split(new char[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			int v;
			if (int.TryParse(parts[i].Trim(), out v) && v >= 0)
			{
				if (sb.Length > 0) sb.Append(',');
				sb.Append(v);
			}
		}
		return sb.ToString();
	}

	private static int CountIdTokens(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return 0;
		}
		string[] parts = raw.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		return parts.Length;
	}

	private static int Clamp(int v, int min, int max)
	{
		if (v < min) return min;
		if (v > max) return max;
		return v;
	}

	private static string TrimLabel(string text, int maxChars)
	{
		if (string.IsNullOrEmpty(text)) return string.Empty;
		if (text.Length <= maxChars) return text;
		return text.Substring(0, maxChars - 2) + "..";
	}

	private static string TrimToWidth(mFont font, string text, int maxW)
	{
		if (string.IsNullOrEmpty(text) || font == null || maxW <= 8)
		{
			return text ?? string.Empty;
		}
		if (font.getWidth(text) <= maxW)
		{
			return text;
		}
		int ellipsisW = font.getWidth("..");
		if (ellipsisW >= maxW)
		{
			return "..";
		}
		int lo = 0;
		int hi = text.Length;
		while (lo < hi)
		{
			int mid = (lo + hi + 1) / 2;
			if (font.getWidth(text.Substring(0, mid)) + ellipsisW <= maxW)
			{
				lo = mid;
			}
			else
			{
				hi = mid - 1;
			}
		}
		return (lo > 0 ? text.Substring(0, lo) : string.Empty) + "..";
	}

	private static string FormatHHMM(long totalSec)
	{
		if (totalSec < 0) totalSec = 0;
		long h = totalSec / 3600L;
		long m = (totalSec % 3600L) / 60L;
		return (h < 10 ? "0" : "") + h + ":" + (m < 10 ? "0" : "") + m;
	}

	private static string FormatDuration(long totalSec)
	{
		if (totalSec < 0) totalSec = 0;
		long h = totalSec / 3600L;
		long m = (totalSec % 3600L) / 60L;
		long s = totalSec % 60L;
		return (h < 10 ? "0" : "") + h + ":" + (m < 10 ? "0" : "") + m + ":" + (s < 10 ? "0" : "") + s;
	}

	private static string FormatLong(long value)
	{
		string s = value.ToString();
		if (s.Length <= 3) return s;
		StringBuilder sb = new StringBuilder();
		int start = (value < 0) ? 1 : 0;
		if (start == 1) sb.Append('-');
		int len = s.Length - start;
		for (int i = 0; i < len; i++)
		{
			if (i > 0 && (len - i) % 3 == 0) sb.Append('.');
			sb.Append(s[start + i]);
		}
		return sb.ToString();
	}
}
