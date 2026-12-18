using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr : mScreen, IChatable, IActionListener
{

    public sealed class __TabState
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
        s.akLastAttackMs = -1;
        s.akObservedMap = -1;
        s.akObservedZone = -1;
        s._ldTabW = 50;
        s._ldTabH = 18;
        s._ldTabGap = 3;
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
    public static ref GameScr instance => ref _S.instance;
    public static ref int gW => ref _S.gW;
    public static ref int gH => ref _S.gH;
    public static ref bool nhanvat => ref _S.nhanvat;
    public static ref bool isTudanh => ref _S.isTudanh;
    public static ref bool HoiSinhLuong => ref _S.HoiSinhLuong;
    public static ref bool HutVatPham => ref _S.HutVatPham;
    public static ref Image night => ref _S.night;
    public static ref int gW2 => ref _S.gW2;
    public static ref int gssw => ref _S.gssw;
    public static ref bool autoReconnect => ref _S.autoReconnect;
    public static ref int gssh => ref _S.gssh;
    public static ref int gH34 => ref _S.gH34;
    public static ref int gW3 => ref _S.gW3;
    public static ref int gH3 => ref _S.gH3;
    public static ref int gH23 => ref _S.gH23;
    public static ref int gW23 => ref _S.gW23;
    public static ref int gH2 => ref _S.gH2;
    public static ref int csPadMaxH => ref _S.csPadMaxH;
    public static ref int cmdBarH => ref _S.cmdBarH;
    public static ref int gW34 => ref _S.gW34;
    public static ref int gW6 => ref _S.gW6;
    public static ref int gH6 => ref _S.gH6;
    public static ref int cmx => ref _S.cmx;
    public static ref int cmy => ref _S.cmy;
    public static ref int cmdx => ref _S.cmdx;
    public static ref int cmdy => ref _S.cmdy;
    public static ref int cmvx => ref _S.cmvx;
    public static ref int cmvy => ref _S.cmvy;
    public static ref int cmtoX => ref _S.cmtoX;
    public static ref int cmtoY => ref _S.cmtoY;
    public static ref int cmxLim => ref _S.cmxLim;
    public static ref int cmyLim => ref _S.cmyLim;
    public static ref int gssx => ref _S.gssx;
    public static ref int gssy => ref _S.gssy;
    public static ref int gssxe => ref _S.gssxe;
    public static ref int gssye => ref _S.gssye;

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
    public static ref Command cmdGridPhucLoi => ref _S.cmdGridPhucLoi;
    public static ref Command cmdGridHoatDong => ref _S.cmdGridHoatDong;
    public static ref Command cmdGridDauGia => ref _S.cmdGridDauGia;
    public static ref Command cmdGridChest => ref _S.cmdGridChest;
    public static ref Command cmdGridInventory => ref _S.cmdGridInventory;
    public static ref Command cmdGridLucky => ref _S.cmdGridLucky;
    public static ref int d => ref _S.d;
    public static ref int mpPotion => ref _S.mpPotion;
    public static ref int hpPotion => ref _S.hpPotion;
    public static ref SkillPaint[] sks => ref _S.sks;
    public static ref Arrowpaint[] arrs => ref _S.arrs;
    public static ref Part[] parts => ref _S.parts;
    public static ref EffectCharPaint[] efs => ref _S.efs;
    public static ref CharCountDown charcountdonw => ref _S.charcountdonw;

	private int moveUp;

	private int moveDow;

	private int idTypeTask;

	private bool isstarOpen;

	private bool isChangeSkill;

	private bool isShortcut;
    public static ref MyVector vMobSoul => ref _S.vMobSoul;
    public static ref MyVector vClan => ref _S.vClan;
    public static ref MyVector vParty => ref _S.vParty;
    public static ref MyVector vPartyRequest => ref _S.vPartyRequest;
    public static ref MyVector vPtMap => ref _S.vPtMap;
    public static ref MyVector vFriend => ref _S.vFriend;
    public static ref MyVector vList => ref _S.vList;
    public static ref MyVector vFriendWait => ref _S.vFriendWait;
    public static ref MyVector vEnemies => ref _S.vEnemies;
    public static ref MyVector vCharInMap => ref _S.vCharInMap;
    public static ref MyVector vItemMap => ref _S.vItemMap;
    public static ref MyVector vMobAttack => ref _S.vMobAttack;
    public static ref MyVector vSet => ref _S.vSet;
    public static ref MyVector vMob => ref _S.vMob;
    public static ref MyVector vNpc => ref _S.vNpc;
    public static ref MyVector vBuNhin => ref _S.vBuNhin;
    public static ref MyVector vLanterns => ref _S.vLanterns;
    public static ref NClass[] nClasss => ref _S.nClasss;
    public static ref int indexSize => ref _S.indexSize;
    public static ref int indexTitle => ref _S.indexTitle;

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
    public static ref bool isVoicePublic => ref _S.isVoicePublic;
    public static ref bool isAutoPK => ref _S.isAutoPK;
    public static ref int autoPkMode => ref _S.autoPkMode;
    private static ref bool _autoPkSyncedOnce => ref _S._autoPkSyncedOnce;
    public static ref bool isAutoPotential => ref _S.isAutoPotential;
    public static ref int autoPotentialMode => ref _S.autoPotentialMode;
    public static ref bool isAutoSkill => ref _S.isAutoSkill;
    public static ref int autoSkillMode => ref _S.autoSkillMode;
    public static ref int[] autoSkillLevels => ref _S.autoSkillLevels;
    public static ref long lastTimeAutoSkill => ref _S.lastTimeAutoSkill;
    public static ref bool isAutoManaShield => ref _S.isAutoManaShield;
    public static ref bool isAutoBurnAndHide => ref _S.isAutoBurnAndHide;
    public static ref bool isAutoClone => ref _S.isAutoClone;
    public static ref bool isAutoUseItem => ref _S.isAutoUseItem;
    public static ref bool isAutoSellItem => ref _S.isAutoSellItem;
    public static ref bool isAutoDropItem => ref _S.isAutoDropItem;
    public static ref bool isAutoAcceptPartyRequest => ref _S.isAutoAcceptPartyRequest;
    public static ref int autoAcceptPartyClass => ref _S.autoAcceptPartyClass;
    public static ref int autoAcceptPartyMinLevel => ref _S.autoAcceptPartyMinLevel;
    public static ref int autoAcceptPartyMaxLevel => ref _S.autoAcceptPartyMaxLevel;
    public static ref bool autoAcceptPartySameClan => ref _S.autoAcceptPartySameClan;
    public static ref bool isNightMode => ref _S.isNightMode;
    public static ref bool isVoiceWorld => ref _S.isVoiceWorld;
    public static ref bool isChangeMapSameUI => ref _S.isChangeMapSameUI;
    public static ref bool isGameSpeed => ref _S.isGameSpeed;
    public static ref int gameSpeedValue => ref _S.gameSpeedValue;
    public static ref bool isVoiceClan => ref _S.isVoiceClan;
    public static ref bool isHideWeaponFashion => ref _S.isHideWeaponFashion;
    public static ref bool isHidePlayer => ref _S.isHidePlayer;
    public static ref bool isVoiceGroup => ref _S.isVoiceGroup;
    public static ref bool isVoicePrivate => ref _S.isVoicePrivate;
    public static ref bool isHideMask => ref _S.isHideMask;
    public static ref bool isPaintChatSummary => ref _S.isPaintChatSummary;
    public static ref bool isHideNotifyBar => ref _S.isHideNotifyBar;
    public static ref bool isPaintGridMenu => ref _S.isPaintGridMenu;
    public static ref bool isExpandTopGrid => ref _S.isExpandTopGrid;
    public static ref bool isHideFashion => ref _S.isHideFashion;
    public static ref int spNextMap => ref _S.spNextMap;
    public static ref bool cfgAutoSellItem => ref _S.cfgAutoSellItem;
    public static ref short[] cfgArrItemDell => ref _S.cfgArrItemDell;
    public static ref bool cfgDieMP => ref _S.cfgDieMP;
    public static ref bool cfgReMap => ref _S.cfgReMap;
    public static ref bool cfgChuyenMapHetBoss => ref _S.cfgChuyenMapHetBoss;
    public static ref bool cfgDanhQuai => ref _S.cfgDanhQuai;
    public static ref bool cfgTinhAnh => ref _S.cfgTinhAnh;
    public static ref bool cfgThuLinh => ref _S.cfgThuLinh;
    public static ref bool cfgPriorityBoss => ref _S.cfgPriorityBoss;
    public static ref bool cfgDongBang => ref _S.cfgDongBang;
    public static ref bool cfgPriorityPlayer => ref _S.cfgPriorityPlayer;
    public static ref bool cfgHideSkill => ref _S.cfgHideSkill;
    public static ref bool isPaintNpcList => ref _S.isPaintNpcList;
    public static ref bool isPaintAutoUseConfig => ref _S.isPaintAutoUseConfig;
    private static ref long _lastLocalAutoSellMs => ref _S._lastLocalAutoSellMs;

	private const string RMS_AUTO_V2_KEY = "NjAutoV2";
    public static ref int indexSelect => ref _S.indexSelect;
    public static ref int indexRow => ref _S.indexRow;
    public static ref int indexRowMax => ref _S.indexRowMax;
    public static ref int indexMenu => ref _S.indexMenu;
    public static ref int indexCard => ref _S.indexCard;

	public Item itemFocus;
	private bool featurePanelInfoItem;
	private int featureInfoX;
	private int featureInfoY;
	private int featureInfoW;
	private int featureInfoH;
    public static ref ItemOptionTemplate[] iOptionTemplates => ref _S.iOptionTemplates;
    public static ref SkillOptionTemplate[] sOptionTemplates => ref _S.sOptionTemplates;
    public static ref Scroll scrInfo => ref _S.scrInfo;
    public static ref Scroll scrMain => ref _S.scrMain;
    private static ref GamePad gamePad => ref _S.gamePad;
    public static ref Item[] arrItemNonNam => ref _S.arrItemNonNam;
    public static ref Item[] arrItemNonNu => ref _S.arrItemNonNu;
    public static ref Item[] arrItemAoNam => ref _S.arrItemAoNam;
    public static ref Item[] arrItemAoNu => ref _S.arrItemAoNu;
    public static ref Item[] arrItemGangTayNam => ref _S.arrItemGangTayNam;
    public static ref Item[] arrItemGangTayNu => ref _S.arrItemGangTayNu;
    public static ref Item[] arrItemQuanNam => ref _S.arrItemQuanNam;
    public static ref Item[] arrItemQuanNu => ref _S.arrItemQuanNu;
    public static ref Item[] arrItemGiayNam => ref _S.arrItemGiayNam;
    public static ref Item[] arrItemGiayNu => ref _S.arrItemGiayNu;
    public static ref Item[] arrItemLien => ref _S.arrItemLien;
    public static ref Item[] arrItemNhan => ref _S.arrItemNhan;
    public static ref Item[] arrItemNgocBoi => ref _S.arrItemNgocBoi;
    public static ref Item[] arrItemPhu => ref _S.arrItemPhu;
    public static ref Item[] arrItemWeapon => ref _S.arrItemWeapon;
    public static ref Item[] arrItemStack => ref _S.arrItemStack;
    public static ref Item[] arrItemStackLock => ref _S.arrItemStackLock;
    public static ref Item[] arrItemGrocery => ref _S.arrItemGrocery;
    public static ref Item[] arrItemGroceryLock => ref _S.arrItemGroceryLock;
    public static ref Item[] arrItemStore => ref _S.arrItemStore;
    public static ref Item[] arrItemElites => ref _S.arrItemElites;
    public static ref Item[] arrItemClanShop => ref _S.arrItemClanShop;
    public static ref Item[] arrItemBook => ref _S.arrItemBook;
    public static ref Item[] arrItemFashion => ref _S.arrItemFashion;
    public static ref Item[] arrItemUpPeal => ref _S.arrItemUpPeal;
    public static ref Item[] arrItemUpGrade => ref _S.arrItemUpGrade;
    public static ref Item[] arrItemSplit => ref _S.arrItemSplit;
    public static ref Item[] arrItemTradeMe => ref _S.arrItemTradeMe;
    public static ref Item[] arrItemTradeOrder => ref _S.arrItemTradeOrder;
    public static ref Item[] arrItemConvert => ref _S.arrItemConvert;
    public static ref ItemStands[] arrItemStands => ref _S.arrItemStands;
    public static ref Item itemUpGrade => ref _S.itemUpGrade;
    public static ref Item itemSplit => ref _S.itemSplit;
    public static ref Item itemSell => ref _S.itemSell;
    public static ref short[] arrItemSprin => ref _S.arrItemSprin;

	public int numSprinLeft;
    public static ref MyVector vItemUpGrade => ref _S.vItemUpGrade;
    public static ref bool isTypeXu => ref _S.isTypeXu;
    public static ref bool isViewNext => ref _S.isViewNext;
    public static ref bool isViewClanMemOnline => ref _S.isViewClanMemOnline;
    public static ref bool isSortClanByPointWeek => ref _S.isSortClanByPointWeek;
    public static ref bool isViewClanInvite => ref _S.isViewClanInvite;
    public static ref bool isChop => ref _S.isChop;
    public static ref MyVector VecTime => ref _S.VecTime;
    public static ref string titleInputText => ref _S.titleInputText;
    public static ref bool isPaintRankedList => ref _S.isPaintRankedList;
    public static ref bool isPaintAuctionSale => ref _S.isPaintAuctionSale;
    public static ref bool isPaintAlert => ref _S.isPaintAlert;
    public static ref bool isPaintTask => ref _S.isPaintTask;
    public static ref bool isPaintTeam => ref _S.isPaintTeam;
    public static ref bool isPaintClanList => ref _S.isPaintClanList;
    public static ref bool isPaintFindTeam => ref _S.isPaintFindTeam;
    public static ref bool isPaintFriend => ref _S.isPaintFriend;
    public static ref bool isPaintList => ref _S.isPaintList;
    public static ref bool isPaintEnemies => ref _S.isPaintEnemies;
    public static ref bool isPaintItemInfo => ref _S.isPaintItemInfo;
    public static ref bool isPaintSelectSkill => ref _S.isPaintSelectSkill;
    public static ref bool isPaintInfoMe => ref _S.isPaintInfoMe;
    public static ref bool isPaintStore => ref _S.isPaintStore;
    public static ref bool isPaintEliteShop => ref _S.isPaintEliteShop;
    public static ref bool isPaintNonNam => ref _S.isPaintNonNam;
    public static ref bool isPaintNonNu => ref _S.isPaintNonNu;
    public static ref bool isPaintAoNam => ref _S.isPaintAoNam;
    public static ref bool isPaintAoNu => ref _S.isPaintAoNu;
    public static ref bool isPaintGangTayNam => ref _S.isPaintGangTayNam;
    public static ref bool isPaintGangTayNu => ref _S.isPaintGangTayNu;
    public static ref bool isPaintQuanNam => ref _S.isPaintQuanNam;
    public static ref bool isPaintQuanNu => ref _S.isPaintQuanNu;
    public static ref bool isPaintGiayNam => ref _S.isPaintGiayNam;
    public static ref bool isPaintGiayNu => ref _S.isPaintGiayNu;
    public static ref bool isPaintLien => ref _S.isPaintLien;
    public static ref bool isPaintNhan => ref _S.isPaintNhan;
    public static ref bool isPaintNgocBoi => ref _S.isPaintNgocBoi;
    public static ref bool isPaintPhu => ref _S.isPaintPhu;
    public static ref bool isPaintWeapon => ref _S.isPaintWeapon;
    public static ref bool isPaintStack => ref _S.isPaintStack;
    public static ref bool isPaintStackLock => ref _S.isPaintStackLock;
    public static ref bool isPaintGrocery => ref _S.isPaintGrocery;
    public static ref bool isPaintGroceryLock => ref _S.isPaintGroceryLock;
    public static ref bool isPaintUpGrade => ref _S.isPaintUpGrade;
    public static ref bool isPaintConvert => ref _S.isPaintConvert;
    public static ref bool isPaintUpGradeGold => ref _S.isPaintUpGradeGold;
    public static ref bool isPaintUpPearl => ref _S.isPaintUpPearl;
    public static ref bool isPaintBox => ref _S.isPaintBox;
    public static ref bool isPaintItemDell => ref _S.isPaintItemDell;
    public static ref bool isPaintSplit => ref _S.isPaintSplit;
    public static ref bool isPaintCharInMap => ref _S.isPaintCharInMap;
    public static ref bool isPaintTrade => ref _S.isPaintTrade;
    public static ref bool isPaintZone => ref _S.isPaintZone;
    public static ref bool isPaintAuto => ref _S.isPaintAuto;
    public static ref bool isPaintTinNhan => ref _S.isPaintTinNhan;
    public static ref bool isPaintClan => ref _S.isPaintClan;
    public static ref bool isPaintPhucLoi => ref _S.isPaintPhucLoi;
    public static ref bool isDauGia => ref _S.isDauGia;
    public static ref bool isPaintHoatDong => ref _S.isPaintHoatDong;
    public static ref bool isPaintRanking => ref _S.isPaintRanking;
    public static ref bool isPaintAdminPanel => ref _S.isPaintAdminPanel;
    public static ref bool isPaintDameLog => ref _S.isPaintDameLog;
    public static ref bool isPaintOfflineAuto => ref _S.isPaintOfflineAuto;
    public static ref bool isPaintOfflineAutoReport => ref _S.isPaintOfflineAutoReport;
    public static ref long virtualBoxBalance => ref _S.virtualBoxBalance;
    public static ref bool isRequestMember => ref _S.isRequestMember;
    public static ref bool isPaintLuckySpin => ref _S.isPaintLuckySpin;
    public static ref bool isPaintAuctionBuy => ref _S.isPaintAuctionBuy;
    public static ref bool isPaintLuyenThach => ref _S.isPaintLuyenThach;
    public static ref bool isPaintTinhluyen => ref _S.isPaintTinhluyen;
    public static ref bool isPaintDichChuyen => ref _S.isPaintDichChuyen;
    public static ref bool isPaintLuyenNgoc => ref _S.isPaintLuyenNgoc;
    public static ref bool isPaintKhamNgoc => ref _S.isPaintKhamNgoc;
    public static ref bool isPaintGotNgoc => ref _S.isPaintGotNgoc;
    public static ref bool isPaintThaoNgoc => ref _S.isPaintThaoNgoc;
    public static ref bool isPaintLucky_Draw => ref _S.isPaintLucky_Draw;
    public static ref bool isPaintGiaoDo => ref _S.isPaintGiaoDo;
    public static ref bool isShopOnline => ref _S.isShopOnline;
    public static ref Char currentCharViewInfo => ref _S.currentCharViewInfo;
    public static ref long[] exps => ref _S.exps;
    public static ref int[] crystals => ref _S.crystals;
    public static ref int[] upClothe => ref _S.upClothe;
    public static ref int[] upAdorn => ref _S.upAdorn;
    public static ref int[] upWeapon => ref _S.upWeapon;
    public static ref int[] coinUpCrystals => ref _S.coinUpCrystals;
    public static ref int[] coinUpClothes => ref _S.coinUpClothes;
    public static ref int[] coinUpAdorns => ref _S.coinUpAdorns;
    public static ref int[] coinUpWeapons => ref _S.coinUpWeapons;
    public static ref int[] maxPercents => ref _S.maxPercents;
    public static ref int[] goldUps => ref _S.goldUps;
    public static ref int[] coinGotngoc => ref _S.coinGotngoc;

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
    public static ref sbyte[][] tasks => ref _S.tasks;
    public static ref sbyte[][] mapTasks => ref _S.mapTasks;

	public MyVector texts;

	public string textsTitle;

	public TField tfText;
    public static ref sbyte vcData => ref _S.vcData;
    public static ref sbyte vcMap => ref _S.vcMap;
    public static ref sbyte vcSkill => ref _S.vcSkill;
    public static ref sbyte vcItem => ref _S.vcItem;
    public static ref sbyte vsData => ref _S.vsData;
    public static ref sbyte vsMap => ref _S.vsMap;
    public static ref sbyte vsSkill => ref _S.vsSkill;
    public static ref sbyte vsItem => ref _S.vsItem;
    public static ref Image imgTopBar => ref _S.imgTopBar;
    public static ref Image imgArrow => ref _S.imgArrow;
    public static ref Image imgArrow2 => ref _S.imgArrow2;
    public static ref Image imgChat => ref _S.imgChat;
    public static ref Image imgMenu => ref _S.imgMenu;
    public static ref Image imgFocus => ref _S.imgFocus;
    public static ref Image imgButton => ref _S.imgButton;
    public static ref Image imgButton2 => ref _S.imgButton2;
    private static ref Image _btnAuto2Img => ref _S._btnAuto2Img;
    private static ref int[][] _btnAuto2Frames => ref _S._btnAuto2Frames;
    private static ref int _btnAuto2ZoomLoaded => ref _S._btnAuto2ZoomLoaded;
    private static ref int _btnAuto2FrameIdx => ref _S._btnAuto2FrameIdx;
    public static ref Image imgHpp => ref _S.imgHpp;
    public static ref Image imgMpp => ref _S.imgMpp;
    public static ref Image imgRight => ref _S.imgRight;
    public static ref Image imgRight2 => ref _S.imgRight2;
    public static ref Image imgSkill => ref _S.imgSkill;
    public static ref Image imgMapBorder => ref _S.imgMapBorder;
    public static ref Image imgLbtn => ref _S.imgLbtn;
    public static ref Image imgLbtnFocus => ref _S.imgLbtnFocus;
    public static ref Image imgSelect => ref _S.imgSelect;
    public static ref Image imgAnalog1 => ref _S.imgAnalog1;
    public static ref Image imgAnalog2 => ref _S.imgAnalog2;
    public static ref Image imgbtnlmini => ref _S.imgbtnlmini;
    public static ref Image imgbtnlfmini => ref _S.imgbtnlfmini;
    public static ref Image imgMenu1 => ref _S.imgMenu1;
    public static ref Image imgMenu2 => ref _S.imgMenu2;
    public static ref Image imgTf => ref _S.imgTf;
    public static ref Image imgMatcho => ref _S.imgMatcho;
    public static ref Image imgFiremoto => ref _S.imgFiremoto;
    public static ref Image imgGridPhucLoi => ref _S.imgGridPhucLoi;
    public static ref Image imgGridHoatDong => ref _S.imgGridHoatDong;
    public static ref Image imgGridDauGia => ref _S.imgGridDauGia;
    public static ref Image imgGridInventory => ref _S.imgGridInventory;
    public static ref Image imgGridLuckyDraw => ref _S.imgGridLuckyDraw;
    public static ref Image imgGridChest => ref _S.imgGridChest;
    public static ref Image imgJump => ref _S.imgJump;
    public static ref Image imgJumpf => ref _S.imgJumpf;
    public static ref Image imgButtonChange => ref _S.imgButtonChange;
    public static ref Image imgButtonChangeF => ref _S.imgButtonChangeF;
    public static ref Image imgBtnRanked => ref _S.imgBtnRanked;
    public static ref Image imgBtnRankedF => ref _S.imgBtnRankedF;
    public static ref Image imgBtnStore2 => ref _S.imgBtnStore2;
    public static ref Image imgBtnStore2F => ref _S.imgBtnStore2F;
    public static ref Image imgBtnAnvil2 => ref _S.imgBtnAnvil2;
    public static ref Image imgBtnAnvil2F => ref _S.imgBtnAnvil2F;
    public static ref Image imgBtnFriend2 => ref _S.imgBtnFriend2;
    public static ref Image imgBtnFriend2F => ref _S.imgBtnFriend2F;
    public static ref Image imgBtnClan2 => ref _S.imgBtnClan2;
    public static ref Image imgBtnClan2F => ref _S.imgBtnClan2F;
    public static ref Image imgChatMini => ref _S.imgChatMini;
    private static ref int hudButtonTab => ref _S.hudButtonTab;
    public static ref int nvdTabIdx => ref _S.nvdTabIdx;
    public static ref bool nvdExpanded => ref _S.nvdExpanded;
    public static ref int nvdX => ref _S.nvdX;
    public static ref int nvdY => ref _S.nvdY;
    public static ref Image imgInvArrow => ref _S.imgInvArrow;
    public static ref Image imgInvArrowF => ref _S.imgInvArrowF;
    public static ref Image imgFlagKey => ref _S.imgFlagKey;
    public static ref bool isExpandChat => ref _S.isExpandChat;

	public Scroll scrollChatSummary;
    public static ref bool isHideMount => ref _S.isHideMount;

	public string tradeName = string.Empty;

	public string tradeItemName = string.Empty;

	public int timeLengthMap;

	public int timeStartMap;
    public static ref sbyte typeViewInfo => ref _S.typeViewInfo;
    public static ref sbyte typeActive => ref _S.typeActive;

	private int[] xM = new int[2];

	private int[] yM = new int[2];

	public long timePoint;

	private int[] xMounts;

	private int[] yMounts;

	public string[] YenCards = new string[9] { "10000", "20000", "30000", "50000", "100000", "200000", "500000", "1000000", "5000000" };

	public long yenTemp;

	public int typeba;

	public string[] yenValue;
    public static ref MyVector vItemTreeFront => ref _S.vItemTreeFront;
    public static ref MyVector vItemTreeBehind => ref _S.vItemTreeBehind;
    public static ref MyVector vItemTreeBetwen => ref _S.vItemTreeBetwen;
    private static ref GamePad tgamePad => ref _S.tgamePad;
    public static ref bool isTouchKey => ref _S.isTouchKey;

	public int wColoerMp = 85;

	public int hColorMp = 11;
    public static ref Image imgEggMonters => ref _S.imgEggMonters;
    public static ref Image imgEffMob => ref _S.imgEffMob;
    public static ref Image imgEffMob1 => ref _S.imgEffMob1;
    public static ref Image imgEffMob2 => ref _S.imgEffMob2;
    public static ref Image imgEffMob3 => ref _S.imgEffMob3;
    public static ref Image imgsmokeFollow => ref _S.imgsmokeFollow;
    public static ref Command cmd240 => ref _S.cmd240;
    public static ref Command cmd360 => ref _S.cmd360;
    public static ref Command cmdallmap => ref _S.cmdallmap;
    public static ref bool isUseitemAuto => ref _S.isUseitemAuto;
    public static ref bool isAllmap => ref _S.isAllmap;
    private static ref Skill[] keySkill => ref _S.keySkill;
    private static ref Skill[] onScreenSkill => ref _S.onScreenSkill;

	public Command menu;

	private Command cmdPotentialAdd;

	private Command cmdSkillUp;

	private Command cmdAddFriend;

	private Command cmdBijuuAddPoint;

	private Command cmdBijuuSkillUp;
    public static ref int shaking => ref _S.shaking;
    public static ref int count => ref _S.count;
    public static ref int deltaY => ref _S.deltaY;
    public static ref int pa => ref _S.pa;

	private int saveAuto;

	private long lastMove;

	private long lastFire;
    public static ref int auto => ref _S.auto;

	public bool lockAutoMove;

	private int nSkill;

	private int selectedIndexSkill = -1;

	private long longPress;
    public static ref bool isManualFocus => ref _S.isManualFocus;

	private long lastSendUpdatePostion;

	public int runArrow;
    public static ref int hMiniMap => ref _S.hMiniMap;
    private static ref int yTouchBar => ref _S.yTouchBar;
    private static ref int xL => ref _S.xL;
    private static ref int yL => ref _S.yL;
    public static ref int xC => ref _S.xC;
    public static ref int yC => ref _S.yC;
    public static ref bool isMenuCustomOpen => ref _S.isMenuCustomOpen;
    private static ref int xInvBtn => ref _S.xInvBtn;
    private static ref int yInvBtn => ref _S.yInvBtn;
    private static ref int xR => ref _S.xR;
    private static ref int yR => ref _S.yR;
    private static ref int xF => ref _S.xF;
    private static ref int yF => ref _S.yF;
    private static ref int xU => ref _S.xU;
    private static ref int yU => ref _S.yU;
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
    public static ref string[] flyTextString => ref _S.flyTextString;
    public static ref int[] flyTextX => ref _S.flyTextX;
    public static ref int[] flyTextY => ref _S.flyTextY;
    public static ref int[] flyTextDx => ref _S.flyTextDx;
    public static ref int[] flyTextDy => ref _S.flyTextDy;
    public static ref int[] flyTextState => ref _S.flyTextState;
    public static ref int[] flyTextColor => ref _S.flyTextColor;
    public static ref int[] splashX => ref _S.splashX;
    public static ref int[] splashY => ref _S.splashY;
    public static ref int[] splashState => ref _S.splashState;
    public static ref int[] splashF => ref _S.splashF;
    public static ref int[] splashDir => ref _S.splashDir;
    public static ref Image[] imgSplash => ref _S.imgSplash;
    public static ref int cmdBarX => ref _S.cmdBarX;
    public static ref int cmdBarY => ref _S.cmdBarY;
    public static ref int cmdBarW => ref _S.cmdBarW;
    public static ref int hpBarX => ref _S.hpBarX;
    public static ref int hpBarY => ref _S.hpBarY;
    public static ref int hpBarW => ref _S.hpBarW;
    public static ref int mpBarW => ref _S.mpBarW;
    public static ref int expBarW => ref _S.expBarW;
    public static ref int lvPosX => ref _S.lvPosX;
    public static ref int moneyPosX => ref _S.moneyPosX;
    public static ref int hpBarH => ref _S.hpBarH;
    public static ref int girlHPBarY => ref _S.girlHPBarY;
    public static ref int popupY => ref _S.popupY;
    public static ref int popupX => ref _S.popupX;
    public static ref int isborderIndex => ref _S.isborderIndex;
    public static ref int isselectedRow => ref _S.isselectedRow;
    private static ref Image imgNolearn => ref _S.imgNolearn;
    public static ref int indextabTrangbi => ref _S.indextabTrangbi;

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
    public static ref bool trans => ref _S.trans;

	private string alertURL;

	private string fnick;
    public static ref int xstart => ref _S.xstart;
    public static ref int ystart => ref _S.ystart;
    public static ref int popupW => ref _S.popupW;
    public static ref int popupH => ref _S.popupH;
    public static ref int cmySK => ref _S.cmySK;
    public static ref int cmtoYSK => ref _S.cmtoYSK;
    public static ref int cmdySK => ref _S.cmdySK;
    public static ref int cmvySK => ref _S.cmvySK;
    public static ref int cmyLimSK => ref _S.cmyLimSK;
    public static ref int columns => ref _S.columns;
    public static ref int rows => ref _S.rows;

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
    public static ref string Name_store => ref _S.Name_store;
    public static ref MyVector vecShop => ref _S.vecShop;
    public static ref int indexEff => ref _S.indexEff;
    public static ref EffectCharPaint effUpok => ref _S.effUpok;

	private int yhelp;

	public bool isPaintInfoHelpNotIphone;
    public static ref int inforX => ref _S.inforX;
    public static ref int inforY => ref _S.inforY;
    public static ref int inforW => ref _S.inforW;
    public static ref int inforH => ref _S.inforH;
    public static ref int dauGiaItemRectX => ref _S.dauGiaItemRectX;
    public static ref int dauGiaItemRectY => ref _S.dauGiaItemRectY;
    public static ref int dauGiaItemRectW => ref _S.dauGiaItemRectW;
    public static ref int dauGiaItemRectH => ref _S.dauGiaItemRectH;
    public static ref bool isMailItemInfo => ref _S.isMailItemInfo;
    public static ref int mailItemRectX => ref _S.mailItemRectX;
    public static ref int mailItemRectY => ref _S.mailItemRectY;
    public static ref int mailItemRectW => ref _S.mailItemRectW;
    public static ref int mailItemRectH => ref _S.mailItemRectH;
    public static ref int phucLoiItemRectX => ref _S.phucLoiItemRectX;
    public static ref int phucLoiItemRectY => ref _S.phucLoiItemRectY;
    public static ref int phucLoiItemRectW => ref _S.phucLoiItemRectW;
    public static ref int phucLoiItemRectH => ref _S.phucLoiItemRectH;

	public Command cmdDead = new Command(mResources.DIES[0], 11038);

	protected Command cmdBagUseItem;

	protected Command cmdBagSortItem;

	private Command cmdItemInfoClose;

	protected Command cmdBagThrowItem;

	protected Command cmdBagSplitItem;

	private Command cmdBagViewItemInfo;

	private Command cmdBagSelectItem;
    public static ref MyVector ItemAutoUse => ref _S.ItemAutoUse;
    public static ref long lastimeAutouse => ref _S.lastimeAutouse;
    public static ref string svTitle => ref _S.svTitle;
    public static ref string svAction => ref _S.svAction;
    public static ref int INFO => ref _S.INFO;
    public static ref int STORE => ref _S.STORE;
    public static ref int ZONE => ref _S.ZONE;
    public static ref int UPGRADE => ref _S.UPGRADE;

	private int Hitem = 30;

	private int isTranKyNang;

	private bool isTran;

	private int cmY_Old;

	private int cmX_Old;

	private int step;

	private Input2Dlg ipError;

	private string strErrCard = string.Empty;

	private long timeLastBuff;
    public static ref long lastAutoMove => ref _S.lastAutoMove;
    public static ref int index => ref _S.index;
    public static ref int[] fardistandsX => ref _S.fardistandsX;
    public static ref int[] fardistandsY => ref _S.fardistandsY;
    public static ref bool isItemNearMe => ref _S.isItemNearMe;
    public static ref int pointCenterX => ref _S.pointCenterX;
    public static ref int pointCenterY => ref _S.pointCenterY;
    public static ref int rangeSearch => ref _S.rangeSearch;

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
    public static ref sbyte typeLucky_Draw => ref _S.typeLucky_Draw;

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
    public static ref long thoigian => ref _S.thoigian;
    private static ref long akLastAttackMs => ref _S.akLastAttackMs;
    private static ref long akLastDelayMs => ref _S.akLastDelayMs;
    private static ref long akNextCheckMs => ref _S.akNextCheckMs;
    private static ref Char akObservedActor => ref _S.akObservedActor;
    private static ref int akObservedMap => ref _S.akObservedMap;
    private static ref int akObservedZone => ref _S.akObservedZone;
    public static ref long TimeAk => ref _S.TimeAk;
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
	// Bảng Danh Sách Nhân Vật trên màn hình chính (hoạt động đồng nhất cả 6 cửa sổ X6)
	// ==========================================================
	private Scroll hudCharScroll = new Scroll();
    public static ref object objKhu => ref _S.objKhu;
    public static ref bool isLockKhu => ref _S.isLockKhu;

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
