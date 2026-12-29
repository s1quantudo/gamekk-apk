using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr : mScreen, IChatable, IActionListener
{

    public new sealed class __TabState
    {
        public GameScr instance;
        public int gW;
        public int gH;
        public bool nhanvat;
        public bool isTudanh;
        public bool HoiSinhLuong;
        public bool HutVatPham;
        public Image night;
        public int gW2;
        public int gssw;
        public bool autoReconnect;
        public int gssh;
        public int gH34;
        public int gW3;
        public int gH3;
        public int gH23;
        public int gW23;
        public int gH2;
        public int csPadMaxH;
        public int cmdBarH;
        public int gW34;
        public int gW6;
        public int gH6;
        public int cmx;
        public int cmy;
        public int cmdx;
        public int cmdy;
        public int cmvx;
        public int cmvy;
        public int cmtoX;
        public int cmtoY;
        public int cmxLim;
        public int cmyLim;
        public int gssx;
        public int gssy;
        public int gssxe;
        public int gssye;
        public Command cmdGridPhucLoi;
        public Command cmdGridHoatDong;
        public Command cmdGridDauGia;
        public Command cmdGridChest;
        public Command cmdGridInventory;
        public Command cmdGridLucky;
        public int d;
        public int mpPotion;
        public int hpPotion;
        public SkillPaint[] sks;
        public Arrowpaint[] arrs;
        public Part[] parts;
        public EffectCharPaint[] efs;
        public CharCountDown charcountdonw;
        public MyVector vMobSoul;
        public MyVector vClan;
        public MyVector vParty;
        public MyVector vPartyRequest;
        public MyVector vPtMap;
        public MyVector vFriend;
        public MyVector vList;
        public MyVector vFriendWait;
        public MyVector vEnemies;
        public MyVector vCharInMap;
        public MyVector vItemMap;
        public MyVector vMobAttack;
        public MyVector vSet;
        public MyVector vMob;
        public MyVector vNpc;
        public MyVector vBuNhin;
        public MyVector vLanterns;
        public NClass[] nClasss;
        public int indexSize;
        public int indexTitle;
        public int _autoTabW;
        public int _autoTabH;
        public int _autoTabGap;
        public int _autoTabIndex;
        public bool isVoicePublic;
        public bool isAutoPK;
        public int autoPkMode;
        public bool _autoPkSyncedOnce;
        public bool isAutoPotential;
        public int autoPotentialMode;
        public bool isAutoSkill;
        public int autoSkillMode;
        public int[] autoSkillLevels;
        public long lastTimeAutoSkill;
        public bool isAutoManaShield;
        public bool isAutoBurnAndHide;
        public bool isAutoClone;
        public bool isAutoUseItem;
        public bool isAutoSellItem;
        public bool isAutoDropItem;
        public bool isAutoAcceptPartyRequest;
        public int autoAcceptPartyClass;
        public int autoAcceptPartyMinLevel;
        public int autoAcceptPartyMaxLevel;
        public bool autoAcceptPartySameClan;
        public bool isNightMode;
        public bool isVoiceWorld;
        public bool isChangeMapSameUI;
        public bool isGameSpeed;
        public int gameSpeedValue;
        public bool isVoiceClan;
        public bool isHideWeaponFashion;
        public bool isHidePlayer;
        public bool isVoiceGroup;
        public bool isVoicePrivate;
        public bool isHideMask;
        public bool isPaintChatSummary;
        public bool isHideNotifyBar;
        public bool isDisableFlySwordFlight;
        public bool _flySwordFlightLockLoaded;
        public bool isPaintGridMenu;
        public bool isExpandTopGrid;
        public bool isHideFashion;
        public int spNextMap;
        public bool cfgAutoSellItem;
        public short[] cfgArrItemDell;
        public bool cfgDieMP;
        public bool cfgReMap;
        public bool cfgChuyenMapHetBoss;
        public bool cfgDanhQuai;
        public bool cfgTinhAnh;
        public bool cfgThuLinh;
        public bool cfgPriorityBoss;
        public bool cfgDongBang;
        public bool cfgPriorityPlayer;
        public bool cfgHideSkill;
        public bool isPaintNpcList;
        public bool isPaintAutoUseConfig;
        public long _lastLocalAutoSellMs;
        public int indexSelect;
        public int indexRow;
        public int indexRowMax;
        public int indexMenu;
        public int indexCard;
        public ItemOptionTemplate[] iOptionTemplates;
        public SkillOptionTemplate[] sOptionTemplates;
        public Scroll scrInfo;
        public Scroll scrMain;
        public GamePad gamePad;
        public Item[] arrItemNonNam;
        public Item[] arrItemNonNu;
        public Item[] arrItemAoNam;
        public Item[] arrItemAoNu;
        public Item[] arrItemGangTayNam;
        public Item[] arrItemGangTayNu;
        public Item[] arrItemQuanNam;
        public Item[] arrItemQuanNu;
        public Item[] arrItemGiayNam;
        public Item[] arrItemGiayNu;
        public Item[] arrItemLien;
        public Item[] arrItemNhan;
        public Item[] arrItemNgocBoi;
        public Item[] arrItemPhu;
        public Item[] arrItemWeapon;
        public Item[] arrItemStack;
        public Item[] arrItemStackLock;
        public Item[] arrItemGrocery;
        public Item[] arrItemGroceryLock;
        public Item[] arrItemStore;
        public Item[] arrItemElites;
        public Item[] arrItemClanShop;
        public Item[] arrItemBook;
        public Item[] arrItemFashion;
        public Item[] arrItemUpPeal;
        public Item[] arrItemUpGrade;
        public Item[] arrItemSplit;
        public Item[] arrItemTradeMe;
        public Item[] arrItemTradeOrder;
        public Item[] arrItemConvert;
        public ItemStands[] arrItemStands;
        public Item itemUpGrade;
        public Item itemSplit;
        public Item itemSell;
        public short[] arrItemSprin;
        public MyVector vItemUpGrade;
        public bool isTypeXu;
        public bool isViewNext;
        public bool isViewClanMemOnline;
        public bool isSortClanByPointWeek;
        public bool isViewClanInvite;
        public bool isChop;
        public MyVector VecTime;
        public string titleInputText;
        public bool isPaintRankedList;
        public bool isPaintAuctionSale;
        public bool isPaintAlert;
        public bool isPaintTask;
        public bool isPaintTeam;
        public bool isPaintClanList;
        public bool isPaintFindTeam;
        public bool isPaintFriend;
        public bool isPaintList;
        public bool isPaintEnemies;
        public bool isPaintItemInfo;
        public bool isPaintSelectSkill;
        public bool isPaintInfoMe;
        public bool isPaintStore;
        public bool isPaintEliteShop;
        public bool isPaintNonNam;
        public bool isPaintNonNu;
        public bool isPaintAoNam;
        public bool isPaintAoNu;
        public bool isPaintGangTayNam;
        public bool isPaintGangTayNu;
        public bool isPaintQuanNam;
        public bool isPaintQuanNu;
        public bool isPaintGiayNam;
        public bool isPaintGiayNu;
        public bool isPaintLien;
        public bool isPaintNhan;
        public bool isPaintNgocBoi;
        public bool isPaintPhu;
        public bool isPaintWeapon;
        public bool isPaintStack;
        public bool isPaintStackLock;
        public bool isPaintGrocery;
        public bool isPaintGroceryLock;
        public bool isPaintUpGrade;
        public bool isPaintConvert;
        public bool isPaintUpGradeGold;
        public bool isPaintUpPearl;
        public bool isPaintBox;
        public bool isPaintItemDell;
        public bool isPaintSplit;
        public bool isPaintCharInMap;
        public bool isPaintTrade;
        public bool isPaintZone;
        public bool isPaintAuto;
        public bool isPaintTinNhan;
        public bool isPaintClan;
        public bool isPaintPhucLoi;
        public bool isDauGia;
        public bool isPaintHoatDong;
        public bool isPaintRanking;
        public bool isPaintAdminPanel;
        public bool isPaintDameLog;
        public bool isPaintOfflineAuto;
        public bool isPaintOfflineAutoReport;
        public bool isPaintFlySwordUi;
        public long virtualBoxBalance;
        public bool isRequestMember;
        public bool isPaintLuckySpin;
        public bool isPaintAuctionBuy;
        public bool isPaintLuyenThach;
        public bool isPaintTinhluyen;
        public bool isPaintDichChuyen;
        public bool isPaintLuyenNgoc;
        public bool isPaintKhamNgoc;
        public bool isPaintGotNgoc;
        public bool isPaintThaoNgoc;
        public bool isPaintLucky_Draw;
        public bool isPaintGiaoDo;
        public bool isShopOnline;
        public Char currentCharViewInfo;
        public long[] exps;
        public int[] crystals;
        public int[] upClothe;
        public int[] upAdorn;
        public int[] upWeapon;
        public int[] coinUpCrystals;
        public int[] coinUpClothes;
        public int[] coinUpAdorns;
        public int[] coinUpWeapons;
        public int[] maxPercents;
        public int[] goldUps;
        public int[] coinGotngoc;
        public sbyte[][] tasks;
        public sbyte[][] mapTasks;
        public sbyte vcData;
        public sbyte vcMap;
        public sbyte vcSkill;
        public sbyte vcItem;
        public sbyte vsData;
        public sbyte vsMap;
        public sbyte vsSkill;
        public sbyte vsItem;
        public Image imgTopBar;
        public Image imgArrow;
        public Image imgArrow2;
        public Image imgChat;
        public Image imgMenu;
        public Image imgFocus;
        public Image imgButton;
        public Image imgButton2;
        public Image _btnAuto2Img;
        public int[][] _btnAuto2Frames;
        public int _btnAuto2ZoomLoaded;
        public int _btnAuto2FrameIdx;
        public Image imgHpp;
        public Image imgMpp;
        public Image imgRight;
        public Image imgRight2;
        public Image imgSkill;
        public Image imgMapBorder;
        public Image imgLbtn;
        public Image imgLbtnFocus;
        public Image imgSelect;
        public Image imgAnalog1;
        public Image imgAnalog2;
        public Image imgbtnlmini;
        public Image imgbtnlfmini;
        public Image imgMenu1;
        public Image imgMenu2;
        public Image imgTf;
        public Image imgMatcho;
        public Image imgFiremoto;
        public Image imgGridPhucLoi;
        public Image imgGridHoatDong;
        public Image imgGridDauGia;
        public Image imgGridInventory;
        public Image imgGridLuckyDraw;
        public Image imgGridChest;
        public Image imgJump;
        public Image imgJumpf;
        public Image imgButtonChange;
        public Image imgButtonChangeF;
        public Image imgBtnRanked;
        public Image imgBtnRankedF;
        public Image imgBtnStore2;
        public Image imgBtnStore2F;
        public Image imgBtnAnvil2;
        public Image imgBtnAnvil2F;
        public Image imgBtnFriend2;
        public Image imgBtnFriend2F;
        public Image imgBtnClan2;
        public Image imgBtnClan2F;
        public Image imgChatMini;
        public int hudButtonTab;
        public int nvdTabIdx;
        public bool nvdExpanded;
        public int nvdX;
        public int nvdY;
        public Image imgInvArrow;
        public Image imgInvArrowF;
        public Image imgFlagKey;
        public bool isExpandChat;
        public bool isHideMount;
        public sbyte typeViewInfo;
        public sbyte typeActive;
        public MyVector vItemTreeFront;
        public MyVector vItemTreeBehind;
        public MyVector vItemTreeBetwen;
        public GamePad tgamePad;
        public bool isTouchKey;
        public Image imgEggMonters;
        public Image imgEffMob;
        public Image imgEffMob1;
        public Image imgEffMob2;
        public Image imgEffMob3;
        public Image imgsmokeFollow;
        public Command cmd240;
        public Command cmd360;
        public Command cmdallmap;
        public bool isUseitemAuto;
        public bool isAllmap;
        public Skill[] keySkill;
        public Skill[] onScreenSkill;
        public int shaking;
        public int count;
        public int deltaY;
        public int pa;
        public int auto;
        public bool isManualFocus;
        public int hMiniMap;
        public int yTouchBar;
        public int xL;
        public int yL;
        public int xC;
        public int yC;
        public bool isMenuCustomOpen;
        public int xInvBtn;
        public int yInvBtn;
        public int xR;
        public int yR;
        public int xF;
        public int yF;
        public int xU;
        public int yU;
        public int xD;
        public int yD;
        public int xHP;
        public int yHP;
        public int xMP;
        public int yMP;
        public int xTG;
        public int yTG;
        public int[] xS;
        public int[] yS;
        public int xSkill;
        public int ySkill;
        public int padSkill;
        public string[] flyTextString;
        public int[] flyTextX;
        public int[] flyTextY;
        public int[] flyTextDx;
        public int[] flyTextDy;
        public int[] flyTextState;
        public int[] flyTextColor;
        public int[] splashX;
        public int[] splashY;
        public int[] splashState;
        public int[] splashF;
        public int[] splashDir;
        public Image[] imgSplash;
        public int cmdBarX;
        public int cmdBarY;
        public int cmdBarW;
        public int hpBarX;
        public int hpBarY;
        public int hpBarW;
        public int mpBarW;
        public int expBarW;
        public int lvPosX;
        public int moneyPosX;
        public int hpBarH;
        public int girlHPBarY;
        public int popupY;
        public int popupX;
        public int isborderIndex;
        public int isselectedRow;
        public Image imgNolearn;
        public int indextabTrangbi;
        public bool trans;
        public int xstart;
        public int ystart;
        public int popupW;
        public int popupH;
        public int cmySK;
        public int cmtoYSK;
        public int cmdySK;
        public int cmvySK;
        public int cmyLimSK;
        public int columns;
        public int rows;
        public string Name_store;
        public MyVector vecShop;
        public int indexEff;
        public EffectCharPaint effUpok;
        public int inforX;
        public int inforY;
        public int inforW;
        public int inforH;
        public int dauGiaItemRectX;
        public int dauGiaItemRectY;
        public int dauGiaItemRectW;
        public int dauGiaItemRectH;
        public bool isMailItemInfo;
        public int mailItemRectX;
        public int mailItemRectY;
        public int mailItemRectW;
        public int mailItemRectH;
        public int phucLoiItemRectX;
        public int phucLoiItemRectY;
        public int phucLoiItemRectW;
        public int phucLoiItemRectH;
        public MyVector ItemAutoUse;
        public long lastimeAutouse;
        public string svTitle;
        public string svAction;
        public int INFO;
        public int STORE;
        public int ZONE;
        public int UPGRADE;
        public long lastAutoMove;
        public int index;
        public int[] fardistandsX;
        public int[] fardistandsY;
        public bool isItemNearMe;
        public int pointCenterX;
        public int pointCenterY;
        public int rangeSearch;
        public sbyte typeLucky_Draw;
        public int indexBijuuMenu;
        public int _lastBagTapIndex;
        public long _lastBagTapMs;
        public int _lastShopTapIndex;
        public int _lastShopTapMenu;
        public long _lastShopTapMs;
        public int _lastWorldNpcId;
        public long _lastWorldNpcTapMs;
        public int _lastUiTapKind;
        public int _lastUiTapMenu;
        public int _lastUiTapIndex;
        public long _lastUiTapMs;
        public long thoigian;
        public long akLastAttackMs;
        public long akLastDelayMs;
        public long akNextCheckMs;
        public Char akObservedActor;
        public int akObservedMap;
        public int akObservedZone;
        public long TimeAk;
        public Texture2D s_texSoftTriUp;
        public Texture2D s_texSoftTriDown;
        public object objKhu;
        public bool isLockKhu;
        public int teamTabIndex;
        public int _ldTabW;
        public int _ldTabH;
        public int _ldTabGap;
        public int _ldBtnJoinX;
        public int _ldBtnJoinY;
        public int _ldBtnJoinW;
        public int _ldBtnJoinH;
        public int _ldBtnCloseX;
        public int _ldBtnCloseY;
        public int _ldBtnCloseW;
        public int _ldBtnCloseH;
        public bool _ldBtnJoinVisible;
        public int serverReviveLuongCost;
    }

    private static void _InitTabState(__TabState s)
    {
        s._autoTabW = 76;
        s._autoTabH = 18;
        s._autoTabGap = 3;
        s.autoPkMode = 0;
        s.autoPotentialMode = 0;
        s.autoSkillMode = 0;
        s.autoSkillLevels = new int[12]
	{
		10, 15, 20, 25, 30, 35, 40, 45, 50, 70, 80, 100
	};
        s.autoAcceptPartyClass = -1;
        s.autoAcceptPartyMinLevel = 1;
        s.autoAcceptPartyMaxLevel = 200;
        s.isGameSpeed = true;
        s.gameSpeedValue = 8;
        s.isPaintChatSummary = true;
        s.isHideNotifyBar = false;
        s.isDisableFlySwordFlight = false;
        s._flySwordFlightLockLoaded = false;
        s.isPaintGridMenu = true;
        s.isExpandTopGrid = false;
        s.spNextMap = 200;
        s.cfgAutoSellItem = false;
        s.cfgArrItemDell = CreateEmptyItemDellArray(120);
        s.cfgDieMP = true;
        s.cfgReMap = true;
        s.cfgChuyenMapHetBoss = true;
        s.cfgDanhQuai = true;
        s.cfgTinhAnh = true;
        s.cfgThuLinh = true;
        s.cfgPriorityBoss = false;
        s.cfgDongBang = false;
        s.cfgPriorityPlayer = false;
        s.cfgHideSkill = false;
        s.isPaintNpcList = false;
        s.isPaintAutoUseConfig = false;
        s._lastLocalAutoSellMs = 0L;
        s._btnAuto2ZoomLoaded = -99;
        s._btnAuto2FrameIdx = -1;
        s.nvdTabIdx = 0;
        s.nvdExpanded = false;
        s.nvdX = 6;
        s.nvdY = 0;
        s.isExpandChat = false;
        s.isHideMount = false;
        s.isMenuCustomOpen = false;
        s.ItemAutoUse = new MyVector();
        s.lastimeAutouse = 0;
        s._lastBagTapIndex = -1;
        s._lastBagTapMs = 0L;
        s._lastShopTapIndex = -1;
        s._lastShopTapMenu = -1;
        s._lastShopTapMs = 0L;
        s._lastWorldNpcId = -1;
        s._lastWorldNpcTapMs = 0L;
        s._lastUiTapKind = 0;
        s._lastUiTapMenu = -1;
        s._lastUiTapIndex = -1;
        s._lastUiTapMs = 0L;
        s.akLastAttackMs = -1;
        s.akObservedMap = -1;
        s.akObservedZone = -1;
        s._ldTabW = 50;
        s._ldTabH = 18;
        s._ldTabGap = 3;
        s.serverReviveLuongCost = -1;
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
		isPaintFlySwordUi = false;
		virtualBoxBalance = 0;
		isRequestMember = false;
		isPaintLuckySpin = false;
		isPaintAuctionBuy = false;
		isPaintLucky_Draw = false;
		isPaintGiaoDo = false;
		coinGotngoc = new int[12]
		{
			10000000, 10000000, 10000000, 10000000, 10000000, 10000000, 10000000, 10000000, 10000000, 10000000,
			10000000, 10000000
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

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_GameScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_GameScr = s;
                _InitTabState(s);
            }
            return s;
        }
    }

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

	private int moveUp;

	private int moveDow;

	private int idTypeTask;

	private bool isstarOpen;

	private bool isChangeSkill;

	private bool isShortcut;

	private static readonly string[] AUTO_UI_TABS = new string[4] { "Cài đặt", "Tự động", "Nhặt đồ", "Chiến đấu" };
    private static ref int _autoTabW => ref _S._autoTabW;
    private static ref int _autoTabH => ref _S._autoTabH;
    private static ref int _autoTabGap => ref _S._autoTabGap;
    private static ref int _autoTabIndex => ref _S._autoTabIndex;

	private const int CLAN_TAB_W = 62;

	private const int CLAN_TAB_H = 18;

	private const int CLAN_TAB_GAP = 3;

	private const int CLAN_MEMBER_ROW_H = 18;

	private const int CLAN_MEMBER_VISIBLE_ROWS = 7;

	private const int CLAN_MEMBER_BTN_GAP = 6;

	private const int HUD_SHORTCUT_GAP = 6;
    private static ref bool _autoPkSyncedOnce => ref _S._autoPkSyncedOnce;
    private static ref long _lastLocalAutoSellMs => ref _S._lastLocalAutoSellMs;

	private const string RMS_AUTO_V2_KEY = "NjAutoV2";

	public Item itemFocus;
	private bool featurePanelInfoItem;
	private int featureInfoX;
	private int featureInfoY;
	private int featureInfoW;
	private int featureInfoH;
    private static ref GamePad gamePad => ref _S.gamePad;

	public int numSprinLeft;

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

	public MyVector texts;

	public string textsTitle;

	public TField tfText;
    private static ref Image _btnAuto2Img => ref _S._btnAuto2Img;
    private static ref int[][] _btnAuto2Frames => ref _S._btnAuto2Frames;
    private static ref int _btnAuto2ZoomLoaded => ref _S._btnAuto2ZoomLoaded;
    private static ref int _btnAuto2FrameIdx => ref _S._btnAuto2FrameIdx;
    private static ref int hudButtonTab => ref _S.hudButtonTab;

	public Scroll scrollChatSummary;

	public string tradeName = string.Empty;

	public string tradeItemName = string.Empty;

	public int timeLengthMap;

	public int timeStartMap;

	private int[] xM = new int[2];

	private int[] yM = new int[2];

	public long timePoint;

	private int[] xMounts;

	private int[] yMounts;

	public string[] YenCards = new string[9] { "10000", "20000", "30000", "50000", "100000", "200000", "500000", "1000000", "5000000" };

	public long yenTemp;

	public int typeba;

	public string[] yenValue;
    private static ref GamePad tgamePad => ref _S.tgamePad;

	public int wColoerMp = 85;

	public int hColorMp = 11;
    private static ref Skill[] keySkill => ref _S.keySkill;
    private static ref Skill[] onScreenSkill => ref _S.onScreenSkill;

	public Command menu;

	private Command cmdPotentialAdd;

	private Command cmdSkillUp;

	private Command cmdAddFriend;

	private Command cmdBijuuAddPoint;

	private Command cmdBijuuSkillUp;

	private int saveAuto;

	private long lastMove;

	private long lastFire;

	public bool lockAutoMove;

	private int nSkill;

	private int selectedIndexSkill = -1;

	private long longPress;

	private long lastSendUpdatePostion;

	public int runArrow;
    private static ref int yTouchBar => ref _S.yTouchBar;
    private static ref int xL => ref _S.xL;
    private static ref int yL => ref _S.yL;
    private static ref int xInvBtn => ref _S.xInvBtn;
    private static ref int yInvBtn => ref _S.yInvBtn;
    private static ref int xR => ref _S.xR;
    private static ref int yR => ref _S.yR;
    private static ref int xF => ref _S.xF;
    private static ref int yF => ref _S.yF;
    private static ref int xU => ref _S.xU;
    private static ref int yU => ref _S.yU;
    private static ref int xD => ref _S.xD;
    private static ref int yD => ref _S.yD;
    private static ref int xHP => ref _S.xHP;
    private static ref int yHP => ref _S.yHP;
    private static ref int xMP => ref _S.xMP;
    private static ref int yMP => ref _S.yMP;
    private static ref int xTG => ref _S.xTG;
    private static ref int yTG => ref _S.yTG;
    private static ref int[] xS => ref _S.xS;
    private static ref int[] yS => ref _S.yS;
    private static ref int xSkill => ref _S.xSkill;
    private static ref int ySkill => ref _S.ySkill;
    private static ref int padSkill => ref _S.padSkill;
    private static ref Image imgNolearn => ref _S.imgNolearn;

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

	private string alertURL;

	private string fnick;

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

	private int yhelp;

	public bool isPaintInfoHelpNotIphone;

	public Command cmdDead = new Command(mResources.DIES[0], 11038);

	protected Command cmdBagUseItem;

	protected Command cmdBagSortItem;

	private Command cmdItemInfoClose;

	protected Command cmdBagThrowItem;

	protected Command cmdBagSplitItem;

	private Command cmdBagViewItemInfo;

	private Command cmdBagSelectItem;

	private int Hitem = 30;

	private int isTranKyNang;

	private bool isTran;

	private int cmY_Old;

	private int cmX_Old;

	private int step;

	private Input2Dlg ipError;

	private string strErrCard = string.Empty;

	private long timeLastBuff;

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
    private static ref int indexBijuuMenu => ref _S.indexBijuuMenu;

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

	public const int FRAME_S_W = 230;
	public const int FRAME_S_H = 145;
	public const int FRAME_M_W = 200;
	public const int FRAME_M_H = 210;
	public const int FRAME_L_W = 355;
	public const int FRAME_L_H = 215;
	public const int FRAME_XL_W = 430;
	public const int FRAME_XL_H = 230;

	private const long DOUBLE_CLICK_WINDOW_MS = 380L;
    private static ref int _lastBagTapIndex => ref _S._lastBagTapIndex;
    private static ref long _lastBagTapMs => ref _S._lastBagTapMs;
    private static ref int _lastShopTapIndex => ref _S._lastShopTapIndex;
    private static ref int _lastShopTapMenu => ref _S._lastShopTapMenu;
    private static ref long _lastShopTapMs => ref _S._lastShopTapMs;
    private static ref int _lastWorldNpcId => ref _S._lastWorldNpcId;
    private static ref long _lastWorldNpcTapMs => ref _S._lastWorldNpcTapMs;
    private static ref int _lastUiTapKind => ref _S._lastUiTapKind;
    private static ref int _lastUiTapMenu => ref _S._lastUiTapMenu;
    private static ref int _lastUiTapIndex => ref _S._lastUiTapIndex;
    private static ref long _lastUiTapMs => ref _S._lastUiTapMs;

	private bool CheckUiDoubleTap(int kind, int menuKey, int slotIndex)
	{
		long now = mSystem.currentTimeMillis();
		if (kind == _lastUiTapKind && menuKey == _lastUiTapMenu && slotIndex == _lastUiTapIndex && now - _lastUiTapMs <= DOUBLE_CLICK_WINDOW_MS)
		{
			ResetUiDoubleTap();
			return true;
		}
		_lastUiTapKind = kind;
		_lastUiTapMenu = menuKey;
		_lastUiTapIndex = slotIndex;
		_lastUiTapMs = now;
		return false;
	}

	private void ResetUiDoubleTap()
	{
		_lastUiTapKind = 0;
		_lastUiTapMenu = -1;
		_lastUiTapIndex = -1;
		_lastUiTapMs = 0L;
	}
    private static ref long akLastAttackMs => ref _S.akLastAttackMs;
    private static ref long akLastDelayMs => ref _S.akLastDelayMs;
    private static ref long akNextCheckMs => ref _S.akNextCheckMs;
    private static ref Char akObservedActor => ref _S.akObservedActor;
    private static ref int akObservedMap => ref _S.akObservedMap;
    private static ref int akObservedZone => ref _S.akObservedZone;
    public static class CalendarHelper
    {
        public static DateTime GetCurrentTimeInTimeZone()
        {
            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            DateTime currentTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, timeZone);
            return currentTime;
        }
    }

	private const int AUTO_UI_ROW_STEP = 27;

	private int _lastNpcTapRow = -1;
	private long _lastNpcTapMs = 0L;
    private static ref Texture2D s_texSoftTriUp => ref _S.s_texSoftTriUp;
    private static ref Texture2D s_texSoftTriDown => ref _S.s_texSoftTriDown;

	// ==========================================================
	// Bảng Danh Sách Nhân Vật trên màn hình chính (hoạt động đồng nhất trên mọi tab)
	// ==========================================================
	private Scroll hudCharScroll = new Scroll();

	private static readonly string[] TEAM_TABS = { "Nhóm", "Xin Vào" };
    private static ref int teamTabIndex => ref _S.teamTabIndex;
	private const int TEAM_TAB_W = 72;
	private const int TEAM_TAB_H = 22;
	private const int TEAM_TAB_GAP = 4;
	private const int TEAM_ROW_H = 28;

	private static readonly string[] LUCKY_DRAW_TABS = { "Vip", "Thường" };
    private static ref int _ldTabW => ref _S._ldTabW;
    private static ref int _ldTabH => ref _S._ldTabH;
    private static ref int _ldTabGap => ref _S._ldTabGap;
    private static ref int _ldBtnJoinX => ref _S._ldBtnJoinX;
    private static ref int _ldBtnJoinY => ref _S._ldBtnJoinY;
    private static ref int _ldBtnJoinW => ref _S._ldBtnJoinW;
    private static ref int _ldBtnJoinH => ref _S._ldBtnJoinH;
    private static ref int _ldBtnCloseX => ref _S._ldBtnCloseX;
    private static ref int _ldBtnCloseY => ref _S._ldBtnCloseY;
    private static ref int _ldBtnCloseW => ref _S._ldBtnCloseW;
    private static ref int _ldBtnCloseH => ref _S._ldBtnCloseH;
    private static ref bool _ldBtnJoinVisible => ref _S._ldBtnJoinVisible;
}
