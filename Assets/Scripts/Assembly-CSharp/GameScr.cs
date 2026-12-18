using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr : mScreen, IChatable, IActionListener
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

	public const int FRAME_S_W = 230;
	public const int FRAME_S_H = 145;
	public const int FRAME_M_W = 200;
	public const int FRAME_M_H = 210;
	public const int FRAME_L_W = 355;
	public const int FRAME_L_H = 215;
	public const int FRAME_XL_W = 430;
	public const int FRAME_XL_H = 230;

	private const long DOUBLE_CLICK_WINDOW_MS = 380L;

	private static int _lastBagTapIndex = -1;

	private static long _lastBagTapMs = 0L;

	private static int _lastShopTapIndex = -1;

	private static int _lastShopTapMenu = -1;

	private static long _lastShopTapMs = 0L;

	private static int _lastWorldNpcId = -1;

	private static long _lastWorldNpcTapMs = 0L;

	public static long thoigian;

    // AKCHATNPC: each generated GameScr namespace owns its own clock and flag.
    private static long akLastAttackMs = -1;
    private static long akLastDelayMs;
    private static long akNextCheckMs;
    private static Char akObservedActor;
    private static int akObservedMap = -1;
    private static int akObservedZone = -1;


    public static long TimeAk;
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

	// ==========================================================
	// Panel Đội (góc trái HUD) & Bảng DS Nhân vật HUD (góc phải HUD)
	// ==========================================================
	private static Texture2D s_texSoftTriUp;
	private static Texture2D s_texSoftTriDown;

	// ==========================================================
	// Bảng Danh Sách Nhân Vật trên màn hình chính (hoạt động đồng nhất cả 6 cửa sổ X6)
	// ==========================================================
	private Scroll hudCharScroll = new Scroll();

    public static object objKhu;

    public static bool isLockKhu;

	private static readonly string[] TEAM_TABS = { "Nhóm", "Xin Vào" };
	private static int teamTabIndex;
	private const int TEAM_TAB_W = 72;
	private const int TEAM_TAB_H = 22;
	private const int TEAM_TAB_GAP = 4;
	private const int TEAM_ROW_H = 28;

	private static readonly string[] LUCKY_DRAW_TABS = { "Vip", "Thường" };
	private static int _ldTabW = 50;
	private static int _ldTabH = 18;
	private static int _ldTabGap = 3;

	// Lucky Draw inline button positions (computed in paint, used in updateKey)
	private static int _ldBtnJoinX, _ldBtnJoinY, _ldBtnJoinW, _ldBtnJoinH;
	private static int _ldBtnCloseX, _ldBtnCloseY, _ldBtnCloseW, _ldBtnCloseH;
	private static bool _ldBtnJoinVisible;
}
