using System;
using UnityEngine;

public partial class GameCanvas : IActionListener
{

    public sealed class __TabState
    {
        public Image testCapcha;
        public bool lowGraphic;
        public bool isMoveNumberPad;
        public bool isLoading;
        public bool isChangMapKey;
        public bool isGPRS;
        public bool isBallEffect;
        public bool isTouchControl;
        public GameCanvas instance;
        public Readmsg readMessenge;
        public bool bRun;
        public bool[] keyPressedz;
        public bool[] keyReleasedz;
        public bool[] keyHold;
        public bool isPointerDown;
        public bool isPointerClick;
        public bool isPointerJustRelease;
        public int px;
        public int py;
        public int pxFirst;
        public int pyFirst;
        public int pxLast;
        public int pyLast;
        public Position[] arrPos;
        public int gameTick;
        public int taskTick;
        public bool isEff1;
        public bool isEff2;
        public long timeTickEff1;
        public long timeTickEff2;
        public mScreen currentScreen;
        public Menu menu;
        public SelectServerScr selectsvScr;
        public LoginScr loginScr;
        public Dialog currentDialog;
        public MsgDlg msgdlg;
        public InputDlg inputDlg;
        public Input2Dlg input2Dlg;
        public MyVector currentPopup;
        public int requestLoseCount;
        public MyVector listPoint;
        public Paint paintz;
        public Position pos;
        public Image[] imgBG;
        public int skyColor;
        public int curPos;
        public int timeBallEffect;
        public int borderConnerW;
        public int borderConnerH;
        public int borderLineW;
        public int borderLineH;
        public int[] imgBGWidth;
        public bool isConnectFail;
        public Image efArr;
        public Image[] imghealth;
        public RegisterScr regScr;
        public int himgShuriken;
        public MyVector debugUpdate;
        public MyVector debugPaint;
        public MyVector debugSession;
        public bool paintBG;
        public int gsskyHeight;
        public int gsgreenField1Y;
        public int gsgreenField2Y;
        public int gshouseY;
        public int gsmountainY;
        public int bgLayer0y;
        public int bgLayer1y;
        public Image imgCloud1;
        public Image imgCloud2;
        public Image imgfog;
        public Image imgfog1;
        public Image imgfog2;
        public Image imgCloud;
        public Image imgSun;
        public Image imgClear;
        public Image[] imgBorder;
        public int[] cloudX;
        public int[] cloudY;
        public int sunX;
        public int sunY;
        public int hImgimgBorder;
        public int wImgimgBorder;
        public int wImBd4;
        public int hImgBd4;
        public int typeBg;
        public int saveIDBg;
        public long lastTimePress;
        public int keyAsciiPress;
        public int timePutKeyPc;
        public Image imgSignal;
        public MyVector flyTexts;
        public bool isPointerJustDown;
        public int[] bgSpeed;
        public int cmdBarX;
        public int cmdBarY;
        public int cmdBarW;
        public int cmdBarH;
        public int cmdBarLeftW;
        public int cmdBarRightW;
        public int cmdBarCenterW;
        public int hpBarX;
        public int hpBarY;
        public int hpBarW;
        public int expBarW;
        public int lvPosX;
        public int moneyPosX;
        public int hpBarH;
        public int girlHPBarY;
        public int[] wsX;
        public int[] wsY;
        public int[] wsState;
        public int[] wsF;
        public Image[] imgWS;
        public Image imgShuriken;
        public Image[][] imgDust;
        public bool isKiemduyet;
        public bool isKiemduyet_info;
        public Image imgPlus12;
        public Image backitem;
        public int secondRemain;
        public int xKd;
        public int yKd;
        public int wStr;
        public long currT;
        public long lastT;
    }

    private static void _InitTabState(__TabState s)
    {
        s.testCapcha = null;
        s.lowGraphic = false;
        s.isMoveNumberPad = true;
        s.isGPRS = true;
        s.isBallEffect = false;
        s.keyPressedz = new bool[33];
        s.keyReleasedz = new bool[33];
        s.keyHold = new bool[33];
        s.arrPos = new Position[4];
        s.menu = new Menu();
        s.currentPopup = new MyVector();
        s.listPoint = new MyVector();
        s.curPos = 0;
        s.himgShuriken = 0;
        s.imgBorder = new Image[5];
        s.typeBg = -1;
        s.saveIDBg = -10;
        s.lastTimePress = 0L;
        s.flyTexts = new MyVector();
        s.isPointerJustDown = false;
        s.isKiemduyet = false;
        s.isKiemduyet_info = false;
        s.xKd = w;
        s.yKd = 0;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_GameCanvas;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_GameCanvas = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref Image testCapcha => ref _S.testCapcha;
    public static ref bool lowGraphic => ref _S.lowGraphic;
    public static ref bool isMoveNumberPad => ref _S.isMoveNumberPad;
    public static ref bool isLoading => ref _S.isLoading;
    public static ref bool isChangMapKey => ref _S.isChangMapKey;
    public static ref bool isGPRS => ref _S.isGPRS;
    public static ref bool isBallEffect => ref _S.isBallEffect;

	public static bool isTouch = true;
    public static ref bool isTouchControl => ref _S.isTouchControl;

	public static bool isTouchControlSmallScreen;

	public static bool isTouchControlLargeScreen;
    public static ref GameCanvas instance => ref _S.instance;
    public static ref Readmsg readMessenge => ref _S.readMessenge;
    public static ref bool bRun => ref _S.bRun;
    public static ref bool[] keyPressedz => ref _S.keyPressedz;
    public static ref bool[] keyReleasedz => ref _S.keyReleasedz;
    public static ref bool[] keyHold => ref _S.keyHold;
    public static ref bool isPointerDown => ref _S.isPointerDown;
    public static ref bool isPointerClick => ref _S.isPointerClick;
    public static ref bool isPointerJustRelease => ref _S.isPointerJustRelease;
    public static ref int px => ref _S.px;
    public static ref int py => ref _S.py;

	public static bool isPoint(int x, int y, int w, int h)
	{
		if (px >= x && px <= x + w && py >= y && py <= y + h)
		{
			return true;
		}
		return false;
	}
    public static ref int pxFirst => ref _S.pxFirst;
    public static ref int pyFirst => ref _S.pyFirst;
    public static ref int pxLast => ref _S.pxLast;
    public static ref int pyLast => ref _S.pyLast;
    public static ref Position[] arrPos => ref _S.arrPos;
    public static ref int gameTick => ref _S.gameTick;
    public static ref int taskTick => ref _S.taskTick;
    public static ref bool isEff1 => ref _S.isEff1;
    public static ref bool isEff2 => ref _S.isEff2;
    public static ref long timeTickEff1 => ref _S.timeTickEff1;
    public static ref long timeTickEff2 => ref _S.timeTickEff2;

	public static int w;

	public static int h;

	public static int hw;

	public static int hh;

	public static int getVisibleWidth()
	{
		int z = (mGraphics.zoomLevel > 0) ? mGraphics.zoomLevel : 1;
		int sw = (Screen.width > 0) ? (Screen.width / z) : w;
		return (sw > 0 && sw <= w) ? sw : w;
	}

	public static int getVisibleHeight()
	{
		int z = (mGraphics.zoomLevel > 0) ? mGraphics.zoomLevel : 1;
		int pixelH = global::J2meKeypadOverlay.IsActive ? global::J2meKeypadOverlay.GameViewportHeightPx : Screen.height;
		int sh = (pixelH > 0) ? (pixelH / z) : h;
		return (sh > 0 && sh <= h) ? sh : h;
	}

	public static int getSafeInsetBottom()
	{
		if (Main.isPC || Screen.width <= 0 || Screen.height <= 0 || global::J2meKeypadOverlay.IsActive)
		{
			return 0;
		}
		Rect sa = Screen.safeArea;
		int z = System.Math.Max(1, mGraphics.zoomLevel);
		int px = Mathf.Max(0, Mathf.RoundToInt(sa.yMin));
		return (px + z - 1) / z;
	}

	public static int getSafeInsetLeft()
	{
		if (Main.isPC || Screen.width <= 0 || global::J2meKeypadOverlay.IsActive)
		{
			return 0;
		}
		Rect sa = Screen.safeArea;
		int z = System.Math.Max(1, mGraphics.zoomLevel);
		int px = Mathf.Max(0, Mathf.RoundToInt(sa.xMin));
		return (px + z - 1) / z;
	}

	public static int getSafeInsetRight()
	{
		if (Main.isPC || Screen.width <= 0 || global::J2meKeypadOverlay.IsActive)
		{
			return 0;
		}
		Rect sa = Screen.safeArea;
		int z = System.Math.Max(1, mGraphics.zoomLevel);
		int px = Mathf.Max(0, Mathf.RoundToInt(Screen.width - sa.xMax));
		return (px + z - 1) / z;
	}

	public static bool isPortraitUI()
	{
		return global::J2meKeypadOverlay.IsActive || (w > 0 && w < 320);
	}

	public static int getCmdButtonW()
	{
		int baseW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		if (isPortraitUI())
		{
			int maxThird = (getVisibleWidth() - 18) / 3;
			return System.Math.Max(56, System.Math.Min(baseW, maxThird));
		}
		return baseW;
	}

	public static int getCmdButtonH()
	{
		if (isPortraitUI())
		{
			return 20;
		}
		return (mScreen.cmdH > 0) ? mScreen.cmdH : 22;
	}

	public static int getBottomSafeBaselineY()
	{
		if (isPortraitUI())
		{
			return getVisibleHeight() - 2;
		}
		int bottomMargin = Main.isPC ? 4 : System.Math.Max(6, getSafeInsetBottom() + 2);
		return getVisibleHeight() - bottomMargin;
	}

	public static int getCmdBarY()
	{
		return getBottomSafeBaselineY() - getCmdButtonH();
	}

	public static int getSafeLeftPad()
	{
		if (isPortraitUI()) return 5;
		return Main.isPC ? 6 : System.Math.Max(14, getSafeInsetLeft() + 6);
	}

	public static int getSafeRightPad()
	{
		if (isPortraitUI()) return 5;
		return Main.isPC ? 6 : System.Math.Max(14, getSafeInsetRight() + 6);
	}

	public static int getSafeRightX(int elemW)
	{
		return getVisibleWidth() - getSafeRightPad() - elemW;
	}

	public static int wd3;

	public static int hd3;

	public static int w2d3;

	public static int h2d3;

	public static int w3d4;

	public static int h3d4;

	public static int wd6;

	public static int hd6;
    public static ref mScreen currentScreen => ref _S.currentScreen;
    public static ref Menu menu => ref _S.menu;
    public static ref SelectServerScr selectsvScr => ref _S.selectsvScr;
    public static ref LoginScr loginScr => ref _S.loginScr;
    public static ref Dialog currentDialog => ref _S.currentDialog;
    public static ref MsgDlg msgdlg => ref _S.msgdlg;
    public static ref InputDlg inputDlg => ref _S.inputDlg;
    public static ref Input2Dlg input2Dlg => ref _S.input2Dlg;
    public static ref MyVector currentPopup => ref _S.currentPopup;
    public static ref int requestLoseCount => ref _S.requestLoseCount;
    public static ref MyVector listPoint => ref _S.listPoint;
    public static ref Paint paintz => ref _S.paintz;
    public static ref Position pos => ref _S.pos;
    public static ref Image[] imgBG => ref _S.imgBG;
    public static ref int skyColor => ref _S.skyColor;
    public static ref int curPos => ref _S.curPos;
    public static ref int timeBallEffect => ref _S.timeBallEffect;
    public static ref int borderConnerW => ref _S.borderConnerW;
    public static ref int borderConnerH => ref _S.borderConnerH;
    public static ref int borderLineW => ref _S.borderLineW;
    public static ref int borderLineH => ref _S.borderLineH;
    public static ref int[] imgBGWidth => ref _S.imgBGWidth;

	private mGraphics g = new mGraphics();
    public static ref bool isConnectFail => ref _S.isConnectFail;
    public static ref Image efArr => ref _S.efArr;
    public static ref Image[] imghealth => ref _S.imghealth;
    public static ref RegisterScr regScr => ref _S.regScr;
    public static ref int himgShuriken => ref _S.himgShuriken;
    public static ref MyVector debugUpdate => ref _S.debugUpdate;
    public static ref MyVector debugPaint => ref _S.debugPaint;
    public static ref MyVector debugSession => ref _S.debugSession;
    public static ref bool paintBG => ref _S.paintBG;
    public static ref int gsskyHeight => ref _S.gsskyHeight;
    public static ref int gsgreenField1Y => ref _S.gsgreenField1Y;
    public static ref int gsgreenField2Y => ref _S.gsgreenField2Y;
    public static ref int gshouseY => ref _S.gshouseY;
    public static ref int gsmountainY => ref _S.gsmountainY;
    public static ref int bgLayer0y => ref _S.bgLayer0y;
    public static ref int bgLayer1y => ref _S.bgLayer1y;
    public static ref Image imgCloud1 => ref _S.imgCloud1;
    public static ref Image imgCloud2 => ref _S.imgCloud2;
    public static ref Image imgfog => ref _S.imgfog;
    public static ref Image imgfog1 => ref _S.imgfog1;
    public static ref Image imgfog2 => ref _S.imgfog2;
    public static ref Image imgCloud => ref _S.imgCloud;
    public static ref Image imgSun => ref _S.imgSun;
    public static ref Image imgClear => ref _S.imgClear;
    public static ref Image[] imgBorder => ref _S.imgBorder;
    public static ref int[] cloudX => ref _S.cloudX;
    public static ref int[] cloudY => ref _S.cloudY;
    public static ref int sunX => ref _S.sunX;
    public static ref int sunY => ref _S.sunY;
    public static ref int hImgimgBorder => ref _S.hImgimgBorder;
    public static ref int wImgimgBorder => ref _S.wImgimgBorder;
    public static ref int wImBd4 => ref _S.wImBd4;
    public static ref int hImgBd4 => ref _S.hImgBd4;
    public static ref int typeBg => ref _S.typeBg;
    public static ref int saveIDBg => ref _S.saveIDBg;
    private static ref long lastTimePress => ref _S.lastTimePress;
    public static ref int keyAsciiPress => ref _S.keyAsciiPress;
    public static ref int timePutKeyPc => ref _S.timePutKeyPc;

	public int UP = -1;

	public int DOWN = -2;

	public int LEFT = -3;

	public int RIGHT = -4;
    private static ref Image imgSignal => ref _S.imgSignal;
    public static ref MyVector flyTexts => ref _S.flyTexts;
    public static ref bool isPointerJustDown => ref _S.isPointerJustDown;
    public static ref int[] bgSpeed => ref _S.bgSpeed;
    public static ref int cmdBarX => ref _S.cmdBarX;
    public static ref int cmdBarY => ref _S.cmdBarY;
    public static ref int cmdBarW => ref _S.cmdBarW;
    public static ref int cmdBarH => ref _S.cmdBarH;
    public static ref int cmdBarLeftW => ref _S.cmdBarLeftW;
    public static ref int cmdBarRightW => ref _S.cmdBarRightW;
    public static ref int cmdBarCenterW => ref _S.cmdBarCenterW;
    public static ref int hpBarX => ref _S.hpBarX;
    public static ref int hpBarY => ref _S.hpBarY;
    public static ref int hpBarW => ref _S.hpBarW;
    public static ref int expBarW => ref _S.expBarW;
    public static ref int lvPosX => ref _S.lvPosX;
    public static ref int moneyPosX => ref _S.moneyPosX;
    public static ref int hpBarH => ref _S.hpBarH;
    public static ref int girlHPBarY => ref _S.girlHPBarY;

	public int timeOut;

	public int[] dustX;

	public int[] dustY;

	public int[] dustState;
    public static ref int[] wsX => ref _S.wsX;
    public static ref int[] wsY => ref _S.wsY;
    public static ref int[] wsState => ref _S.wsState;
    public static ref int[] wsF => ref _S.wsF;
    public static ref Image[] imgWS => ref _S.imgWS;
    public static ref Image imgShuriken => ref _S.imgShuriken;
    public static ref Image[][] imgDust => ref _S.imgDust;

	private bool resetToLoginScrz;
    public static ref bool isKiemduyet => ref _S.isKiemduyet;
    public static ref bool isKiemduyet_info => ref _S.isKiemduyet_info;
    public static ref Image imgPlus12 => ref _S.imgPlus12;
    public static ref Image backitem => ref _S.backitem;
    public static ref int secondRemain => ref _S.secondRemain;
    public static ref int xKd => ref _S.xKd;
    public static ref int yKd => ref _S.yKd;
    public static ref int wStr => ref _S.wStr;
    public static ref long currT => ref _S.currT;
    public static ref long lastT => ref _S.lastT;

	public GameCanvas()
	{
		MotherCanvas.instance.setChildCanvas(this);
		w = MotherCanvas.instance.getWidth_new();
		h = MotherCanvas.instance.getHeight_new();
		hw = w / 2;
		hh = h / 2;
		isTouch = true;
		if (w >= 240)
		{
			isTouchControl = true;
		}
		bool initPortrait = isPortraitUI();
		isTouchControlSmallScreen = initPortrait;
		isTouchControlLargeScreen = !initPortrait;
		msgdlg = new MsgDlg();
		if (h <= 160)
		{
			Paint.hTab = 15;
			mScreen.cmdH = 17;
		}
		readMessenge = new Readmsg();
		GameScr.d = ((w <= h) ? h : w) + 20;
		instance = this;
		GameScr.load_GameScr();
		initPaint();
		loadDust();
		loadWaterSplash();
		GameMidlet.loadLinkRMS();
		imgShuriken = loadImage("/u/f");
		Paint.imgCheckPass = loadImage("/hd/check");
		himgShuriken = imgShuriken.getHeight();
		debugUpdate = new MyVector();
		debugPaint = new MyVector();
		debugSession = new MyVector();
		if (isTouch)
		{
			for (int i = 0; i < imgBorder.Length; i++)
			{
				imgBorder[i] = loadImage("/hd/bd" + i + string.Empty);
			}
			borderConnerW = imgBorder[0].getWidth();
			borderConnerH = imgBorder[0].getHeight();
			borderLineW = imgBorder[1].getWidth();
			borderLineH = imgBorder[1].getHeight();
			hImgimgBorder = imgBorder[0].getHeight();
			wImgimgBorder = imgBorder[0].getWidth();
			wImBd4 = imgBorder[4].getWidth();
			hImgBd4 = imgBorder[4].getHeight();
			Out.println(" borderLineH " + borderLineH);
		}
		if (imgClear == null)
		{
			imgClear = loadImage("/er");
		}
		SmallImage.loadBigImage();
		listPoint = new MyVector();
		mScreen.initPos();
	}

	public static GameCanvas gI()
	{
		if (instance == null)
		{
			instance = new GameCanvas();
		}
		return instance;
	}

	public void initPaint()
	{
		paintz = new Paint();
	}

	public static void connect(int i)
	{
		Session_ME.gI().connect(GameMidlet.IP, GameMidlet.PORT);
	}

	public void initGameCanvas()
	{
		w = MotherCanvas.instance.getWidth_new();
		h = MotherCanvas.instance.getHeight_new();
		hw = w / 2;
		hh = h / 2;
		wd3 = w / 3;
		hd3 = h / 3;
		w2d3 = 2 * w / 3;
		h2d3 = 2 * h / 3;
		w3d4 = 3 * w / 4;
		h3d4 = 3 * h / 4;
		wd6 = w / 6;
		hd6 = h / 6;
		loginScr = new LoginScr();
		selectsvScr = new SelectServerScr();
		regScr = new RegisterScr();
		inputDlg = new InputDlg();
		input2Dlg = new Input2Dlg();
	}

	public void OnScreenResized()
	{
		if (MotherCanvas.instance == null)
		{
			return;
		}
		int prevW = w;
		int prevH = h;
		ScaleGUI.initScaleGUI();
		MotherCanvas.instance.RecalculateSize();
		w = MotherCanvas.instance.getWidth_new();
		h = MotherCanvas.instance.getHeight_new();
		hw = w / 2;
		hh = h / 2;
		wd3 = w / 3;
		hd3 = h / 3;
		w2d3 = 2 * w / 3;
		h2d3 = 2 * h / 3;
		w3d4 = 3 * w / 4;
		h3d4 = 3 * h / 4;
		wd6 = w / 6;
		hd6 = h / 6;
		isTouchControl = (w >= 240);
		bool portraitUi = isPortraitUI();
		isTouchControlSmallScreen = portraitUi;
		isTouchControlLargeScreen = !portraitUi;
		if (h <= 160)
		{
			Paint.hTab = 15;
			mScreen.cmdH = 17;
		}
		else
		{
			Paint.hTab = 24;
			mScreen.initPos();
		}
		GameScr.d = ((w <= h) ? h : w) + 20;
		bool dimsChanged = (w != prevW || h != prevH);
		int savedCmx = GameScr.cmx;
		try
		{
			GameScr.gW = w;
			GameScr.gH = h;
			GameScr.loadCamera(true);
			if (currentScreen != GameScr.instance)
			{
				GameScr.cmx = (savedCmx > 0) ? savedCmx : 100;
			}
		}
		catch (Exception)
		{
		}
		if (dimsChanged && typeBg >= 0)
		{
			int bgToReload = typeBg;
			saveIDBg = -10;
			loadBG(bgToReload);
		}
		if (selectsvScr != null)
		{
			selectsvScr.RecalculateLayout();
		}
		if (loginScr != null)
		{
			loginScr.RecalculateLayout();
		}
		if (SelectCharScr.instance != null)
		{
			SelectCharScr.instance.RecalculateLayout();
		}
		if (CreateCharScr.instance != null)
		{
			CreateCharScr.instance.RecalculateLayout();
		}
		if (regScr != null)
		{
			regScr.RecalculateLayout();
		}
		if (menu != null && menu.showMenu)
		{
			menu.RecalculateLayout();
		}
		if (currentDialog is MsgDlg md)
		{
			md.RecalculateLayout();
		}
		else if (currentDialog is InputDlg idlg)
		{
			idlg.RecalculateLayout();
		}
		if (ChatTextField.gI() != null && ChatTextField.gI().isShow)
		{
			ChatTextField.gI().RecalculateLayout();
		}
	}

	public static void debug(string s, int type)
	{
	}

	public static bool isHoldPress()
	{
		if (mSystem.getCurrentTimeMillis() - lastTimePress >= 800)
		{
			return true;
		}
		return false;
	}
}
