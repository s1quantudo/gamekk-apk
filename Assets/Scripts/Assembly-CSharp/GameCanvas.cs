using System;
using UnityEngine;

public partial class GameCanvas : IActionListener
{
	public static Image testCapcha = null;

	public static bool lowGraphic = false;

	public static bool isMoveNumberPad = true;

	public static bool isLoading;

	public static bool isChangMapKey;

	public static bool isGPRS = true;

	public static bool isBallEffect = false;

	public static bool isTouch = true;

	public static bool isTouchControl;

	public static bool isTouchControlSmallScreen;

	public static bool isTouchControlLargeScreen;

	public static GameCanvas instance;

	public static Readmsg readMessenge;

	public static bool bRun;

	public static bool[] keyPressedz = new bool[33];

	public static bool[] keyReleasedz = new bool[33];

	public static bool[] keyHold = new bool[33];

	public static bool isPointerDown;

	public static bool isPointerClick;

	public static bool isPointerJustRelease;

	public static int px;

	public static int py;

	public static bool isPoint(int x, int y, int w, int h)
	{
		if (px >= x && px <= x + w && py >= y && py <= y + h)
		{
			return true;
		}
		return false;
	}

	public static int pxFirst;

	public static int pyFirst;

	public static int pxLast;

	public static int pyLast;

	public static Position[] arrPos = new Position[4];

	public static int gameTick;

	public static int taskTick;

	public static bool isEff1;

	public static bool isEff2;

	public static long timeTickEff1;

	public static long timeTickEff2;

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
		int sh = (Screen.height > 0) ? (Screen.height / z) : h;
		return (sh > 0 && sh <= h) ? sh : h;
	}

	public static int getSafeInsetBottom()
	{
		if (Main.isPC || Screen.width <= 0 || Screen.height <= 0)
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
		if (Main.isPC || Screen.width <= 0)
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
		if (Main.isPC || Screen.width <= 0)
		{
			return 0;
		}
		Rect sa = Screen.safeArea;
		int z = System.Math.Max(1, mGraphics.zoomLevel);
		int px = Mathf.Max(0, Mathf.RoundToInt(Screen.width - sa.xMax));
		return (px + z - 1) / z;
	}

	public static int getBottomSafeBaselineY()
	{
		int bottomMargin = Main.isPC ? 4 : System.Math.Max(6, getSafeInsetBottom() + 2);
		return getVisibleHeight() - bottomMargin;
	}

	public static int getCmdBarY()
	{
		return getBottomSafeBaselineY() - mScreen.cmdH;
	}

	public static int getSafeLeftPad()
	{
		return Main.isPC ? 6 : System.Math.Max(14, getSafeInsetLeft() + 6);
	}

	public static int getSafeRightPad()
	{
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

	public static mScreen currentScreen;

	public static Menu menu = new Menu();

	public static SelectServerScr selectsvScr;

	public static LoginScr loginScr;

	public static Dialog currentDialog;

	public static MsgDlg msgdlg;

	public static InputDlg inputDlg;

	public static Input2Dlg input2Dlg;

	public static MyVector currentPopup = new MyVector();

	public static int requestLoseCount;

	public static MyVector listPoint = new MyVector();

	public static Paint paintz;

	public static Position pos;

	public static Image[] imgBG;

	public static int skyColor;

	public static int curPos = 0;

	public static int timeBallEffect;

	public static int borderConnerW;

	public static int borderConnerH;

	public static int borderLineW;

	public static int borderLineH;

	public static int[] imgBGWidth;

	private mGraphics g = new mGraphics();

	public static bool isConnectFail;

	public static Image efArr;

	public static Image[] imghealth;

	public static RegisterScr regScr;

	public static int himgShuriken = 0;

	public static MyVector debugUpdate;

	public static MyVector debugPaint;

	public static MyVector debugSession;

	public static bool paintBG;

	public static int gsskyHeight;

	public static int gsgreenField1Y;

	public static int gsgreenField2Y;

	public static int gshouseY;

	public static int gsmountainY;

	public static int bgLayer0y;

	public static int bgLayer1y;

	public static Image imgCloud1;

	public static Image imgCloud2;

	public static Image imgfog;

	public static Image imgfog1;

	public static Image imgfog2;

	public static Image imgCloud;

	public static Image imgSun;

	public static Image imgClear;

	public static Image[] imgBorder = new Image[5];

	public static int[] cloudX;

	public static int[] cloudY;

	public static int sunX;

	public static int sunY;

	public static int hImgimgBorder;

	public static int wImgimgBorder;

	public static int wImBd4;

	public static int hImgBd4;

	public static int typeBg = -1;

	public static int saveIDBg = -10;

	private static long lastTimePress = 0L;

	public static int keyAsciiPress;

	public static int timePutKeyPc;

	public int UP = -1;

	public int DOWN = -2;

	public int LEFT = -3;

	public int RIGHT = -4;

	private static Image imgSignal;

	public static MyVector flyTexts = new MyVector();

	public static bool isPointerJustDown = false;

	public static int[] bgSpeed;

	public static int cmdBarX;

	public static int cmdBarY;

	public static int cmdBarW;

	public static int cmdBarH;

	public static int cmdBarLeftW;

	public static int cmdBarRightW;

	public static int cmdBarCenterW;

	public static int hpBarX;

	public static int hpBarY;

	public static int hpBarW;

	public static int expBarW;

	public static int lvPosX;

	public static int moneyPosX;

	public static int hpBarH;

	public static int girlHPBarY;

	public int timeOut;

	public int[] dustX;

	public int[] dustY;

	public int[] dustState;

	public static int[] wsX;

	public static int[] wsY;

	public static int[] wsState;

	public static int[] wsF;

	public static Image[] imgWS;

	public static Image imgShuriken;

	public static Image[][] imgDust;

	private bool resetToLoginScrz;

	public static bool isKiemduyet = false;

	public static bool isKiemduyet_info = false;

	public static Image imgPlus12;

	public static Image backitem;

	public static int secondRemain;

	public static int xKd = w;

	public static int yKd = 0;

	public static int wStr;

	public static long currT;

	public static long lastT;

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
		if (w < 320)
		{
			isTouchControlSmallScreen = true;
		}
		if (w >= 320)
		{
			isTouchControlLargeScreen = true;
		}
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
		isTouchControlSmallScreen = (w < 320);
		isTouchControlLargeScreen = (w >= 320);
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
