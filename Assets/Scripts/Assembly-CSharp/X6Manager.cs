using System;
using System.Text;
using UnityEngine;

public static partial class X6Manager
{
    public const int MAX_TAB = 6;
    public static int currentTab = 0; // 0 = tab gốc, 1..5 = W1..W5

    private static bool mainBooted;
    private static bool[] booted = new bool[MAX_TAB];
    private static bool showPanel;
    private static int logicTick;
    private static int pendingSwitchTab = -1;
    public static bool IsResetting { get; private set; }

    private static readonly string[] SharedDisplayKeys = new string[]
    {
        "lastZoomlevel", "mobileOrientationMode", "levelScreenKN", "nso_target_fps"
    };
    private static readonly string[] TabPrefixes = new string[]
    {
        "x6_t2_", "x6_t3_", "x6_t4_", "x6_t5_", "x6_t6_"
    };

    // Không đọc W1..W5.RMS trong OnGUI. Khi tab chưa boot, W*.Main.mainThreadName còn null
    // nên RMS sẽ chạy nhánh async và đợi update => đơ 2-3s + spam TOO LONG TO LOAD RMS.
    // Cache trực tiếp PlayerPrefs để vẽ trạng thái tab nhẹ và không khóa UI.
    private static readonly string[] accountKeys = new string[MAX_TAB]
    {
        "acc", "x6_t2_acc", "x6_t3_acc", "x6_t4_acc", "x6_t5_acc", "x6_t6_acc"
    };
    private static readonly string[] accountCache = new string[MAX_TAB];
    private static int accountCacheFrame = -999999;

    public static void InitAfterMainBoot()
    {
        mainBooted = true;
        booted[0] = true;
        CleanupLegacyTabDisplayPrefs();
    }

    public static void CleanupLegacyTabDisplayPrefs()
    {
        if (IsResetting) return;
        bool deletedAny = false;
        try
        {
            for (int p = 0; p < TabPrefixes.Length; p++)
            {
                for (int k = 0; k < SharedDisplayKeys.Length; k++)
                {
                    string legacyKey = TabPrefixes[p] + SharedDisplayKeys[k];
                    if (PlayerPrefs.HasKey(legacyKey))
                    {
                        PlayerPrefs.DeleteKey(legacyKey);
                        deletedAny = true;
                    }
                }
            }
            if (deletedAny)
            {
                PlayerPrefs.Save();
            }
        }
        catch (Exception e)
        {
            Debug.LogError("X6 cleanup legacy display prefs error: " + e);
        }
    }

    public static int GetActiveZoomLevel()
    {
        int z = mGraphics.zoomLevel;
        if (currentTab >= 1 && currentTab < MAX_TAB && booted[currentTab])
        {
            switch (currentTab)
            {
                case 1: z = W1.mGraphics.zoomLevel; break;
                case 2: z = W2.mGraphics.zoomLevel; break;
                case 3: z = W3.mGraphics.zoomLevel; break;
                case 4: z = W4.mGraphics.zoomLevel; break;
                case 5: z = W5.mGraphics.zoomLevel; break;
            }
        }
        if (z <= 0) z = (mGraphics.zoomLevel > 0) ? mGraphics.zoomLevel : 1;
        return z;
    }

    public static void ApplySharedZoom(int zoom)
    {
        zoom = Mathf.Clamp(zoom, 1, 4);
        RMS.saveRMSInt("lastZoomlevel", zoom);
        CleanupLegacyTabDisplayPrefs();
        PlayerPrefs.Save();
        CloseAll();
        Main.exit();
    }

    public static void ApplySharedPcResolution(int w, int h)
    {
        if (!Main.isMayTinh) return;
        RMS.saveRMSInt("levelScreenKN", (w == 480 && h == 320) ? 1 : 0);
        CleanupLegacyTabDisplayPrefs();
        Main.ApplyPcResolution(w, h);
        CloseAll();
        Main.exit();
    }

    public static void ApplySharedMobileOrientation(int mode)
    {
        Main.SetMobileOrientationMode(mode);
        CleanupLegacyTabDisplayPrefs();
        SyncScreenMetricsAllTabs();
    }

    public static void ApplySharedFPS(int fps)
    {
        NsoFPS.Apply(fps, true);
        CleanupLegacyTabDisplayPrefs();
    }

    public static void ResetGameAllTabs()
    {
        IsResetting = true;
        CloseAll();
        try
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError("X6 reset game error: " + e);
        }
        for (int i = 0; i < MAX_TAB; i++)
        {
            accountCache[i] = string.Empty;
        }
        Main.exit();
    }

    public static void SyncScreenMetricsAllTabs()
    {
        if (!mainBooted || IsResetting) return;
        try { if (booted[0] && Main.canvas != null) Main.canvas.OnScreenResized(); } catch (Exception e) { Debug.LogError("X6 resize tab 1 error: " + e); }
        try { if (booted[1] && W1.Main.canvas != null) W1.Main.canvas.OnScreenResized(); } catch (Exception e) { Debug.LogError("X6 resize tab 2 error: " + e); }
        try { if (booted[2] && W2.Main.canvas != null) W2.Main.canvas.OnScreenResized(); } catch (Exception e) { Debug.LogError("X6 resize tab 3 error: " + e); }
        try { if (booted[3] && W3.Main.canvas != null) W3.Main.canvas.OnScreenResized(); } catch (Exception e) { Debug.LogError("X6 resize tab 4 error: " + e); }
        try { if (booted[4] && W4.Main.canvas != null) W4.Main.canvas.OnScreenResized(); } catch (Exception e) { Debug.LogError("X6 resize tab 5 error: " + e); }
        try { if (booted[5] && W5.Main.canvas != null) W5.Main.canvas.OnScreenResized(); } catch (Exception e) { Debug.LogError("X6 resize tab 6 error: " + e); }
    }

    private static void ClearTabPointerState(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB || !booted[tab]) return;
        switch (tab)
        {
            case 1:
                W1.GameCanvas.isPointerDown = false;
                W1.GameCanvas.isPointerJustDown = false;
                W1.GameCanvas.isPointerJustRelease = false;
                W1.GameCanvas.isPointerClick = false;
                break;
            case 2:
                W2.GameCanvas.isPointerDown = false;
                W2.GameCanvas.isPointerJustDown = false;
                W2.GameCanvas.isPointerJustRelease = false;
                W2.GameCanvas.isPointerClick = false;
                break;
            case 3:
                W3.GameCanvas.isPointerDown = false;
                W3.GameCanvas.isPointerJustDown = false;
                W3.GameCanvas.isPointerJustRelease = false;
                W3.GameCanvas.isPointerClick = false;
                break;
            case 4:
                W4.GameCanvas.isPointerDown = false;
                W4.GameCanvas.isPointerJustDown = false;
                W4.GameCanvas.isPointerJustRelease = false;
                W4.GameCanvas.isPointerClick = false;
                break;
            case 5:
                W5.GameCanvas.isPointerDown = false;
                W5.GameCanvas.isPointerJustDown = false;
                W5.GameCanvas.isPointerJustRelease = false;
                W5.GameCanvas.isPointerClick = false;
                break;
            default:
                GameCanvas.isPointerDown = false;
                GameCanvas.isPointerJustDown = false;
                GameCanvas.isPointerJustRelease = false;
                GameCanvas.isPointerClick = false;
                break;
        }
    }

    public static void SwitchTab(int tab)
    {
        RequestSwitchTab(tab);
    }

    private static void RequestSwitchTab(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB) return;
        pendingSwitchTab = tab;
        showPanel = false;
    }

    private static void ProcessPendingSwitch()
    {
        if (pendingSwitchTab < 0) return;
        int tab = pendingSwitchTab;
        pendingSwitchTab = -1;
        if (tab < 0 || tab >= MAX_TAB) return;
        if (tab == currentTab) return;
        ClearTabPointerState(currentTab);
        EnsureBoot(tab);
        currentTab = tab;
        ClearTabPointerState(currentTab);
    }

    private static void EnsureBoot(int tab)
    {
        if (!mainBooted || tab <= 0 || tab >= MAX_TAB || booted[tab]) return;
        try
        {
            switch (tab)
            {
                case 1: BootW1(); break;
                case 2: BootW2(); break;
                case 3: BootW3(); break;
                case 4: BootW4(); break;
                case 5: BootW5(); break;
            }
            booted[tab] = true;
        }
        catch (Exception e)
        {
            Debug.LogError("X6 boot tab " + (tab + 1) + " error: " + e);
        }
    }

    private static void BootW1(){ W1.Main.mainThreadName=Main.mainThreadName; W1.Main.isPC=Main.isPC; W1.Main.isMayTinh=Main.isMayTinh; W1.Main.isCompactDevice=Main.isCompactDevice; W1.Main.IMEI=Main.IMEI; W1.Main.level=Main.level; W1.ScaleGUI.initScaleGUI(); W1.Main.g=new W1.mGraphics(); W1.Main.midlet=new W1.GameMidlet(); W1.Main.canvas=new W1.GameCanvas(); W1.TileMap.loadTileMapArr(); W1.SplashScr.gI().switchToMe(); W1.Sound.init(); W1.GameScr.LoadAutoSettings(); W1.Main.started=true; }
    private static void BootW2(){ W2.Main.mainThreadName=Main.mainThreadName; W2.Main.isPC=Main.isPC; W2.Main.isMayTinh=Main.isMayTinh; W2.Main.isCompactDevice=Main.isCompactDevice; W2.Main.IMEI=Main.IMEI; W2.Main.level=Main.level; W2.ScaleGUI.initScaleGUI(); W2.Main.g=new W2.mGraphics(); W2.Main.midlet=new W2.GameMidlet(); W2.Main.canvas=new W2.GameCanvas(); W2.TileMap.loadTileMapArr(); W2.SplashScr.gI().switchToMe(); W2.Sound.init(); W2.GameScr.LoadAutoSettings(); W2.Main.started=true; }
    private static void BootW3(){ W3.Main.mainThreadName=Main.mainThreadName; W3.Main.isPC=Main.isPC; W3.Main.isMayTinh=Main.isMayTinh; W3.Main.isCompactDevice=Main.isCompactDevice; W3.Main.IMEI=Main.IMEI; W3.Main.level=Main.level; W3.ScaleGUI.initScaleGUI(); W3.Main.g=new W3.mGraphics(); W3.Main.midlet=new W3.GameMidlet(); W3.Main.canvas=new W3.GameCanvas(); W3.TileMap.loadTileMapArr(); W3.SplashScr.gI().switchToMe(); W3.Sound.init(); W3.GameScr.LoadAutoSettings(); W3.Main.started=true; }
    private static void BootW4(){ W4.Main.mainThreadName=Main.mainThreadName; W4.Main.isPC=Main.isPC; W4.Main.isMayTinh=Main.isMayTinh; W4.Main.isCompactDevice=Main.isCompactDevice; W4.Main.IMEI=Main.IMEI; W4.Main.level=Main.level; W4.ScaleGUI.initScaleGUI(); W4.Main.g=new W4.mGraphics(); W4.Main.midlet=new W4.GameMidlet(); W4.Main.canvas=new W4.GameCanvas(); W4.TileMap.loadTileMapArr(); W4.SplashScr.gI().switchToMe(); W4.Sound.init(); W4.GameScr.LoadAutoSettings(); W4.Main.started=true; }
    private static void BootW5(){ W5.Main.mainThreadName=Main.mainThreadName; W5.Main.isPC=Main.isPC; W5.Main.isMayTinh=Main.isMayTinh; W5.Main.isCompactDevice=Main.isCompactDevice; W5.Main.IMEI=Main.IMEI; W5.Main.level=Main.level; W5.ScaleGUI.initScaleGUI(); W5.Main.g=new W5.mGraphics(); W5.Main.midlet=new W5.GameMidlet(); W5.Main.canvas=new W5.GameCanvas(); W5.TileMap.loadTileMapArr(); W5.SplashScr.gI().switchToMe(); W5.Sound.init(); W5.GameScr.LoadAutoSettings(); W5.Main.started=true; }

    private static int TAB_BTN_W { get { return Application.isMobilePlatform ? (60 * GetUiScale()) : 94; } }
    private static int TAB_BTN_H { get { return Application.isMobilePlatform ? (19 * GetUiScale()) : 26; } }
    private static int TAB_PANEL_W { get { return Application.isMobilePlatform ? (70 * GetUiScale()) : 104; } }
    private static int TAB_ROW_H { get { return Application.isMobilePlatform ? (21 * GetUiScale()) : 28; } }

    private static GUIStyle tabButtonStyle;
    private static GUIStyle tabRowStyle;
    private static GUIStyle tabRowActiveStyle;
    private static int lastStyleScale = -1;
    private static Texture2D whiteTex;
    private static Texture2D texChevronDown;
    private static Texture2D texChevronUp;
    private static Texture2D texRingEmpty;
    private static Texture2D texDotOnline;
    private static Texture2D texDotAmber;
    private static Texture2D texActiveIcon;
    private static Texture2D[] texRotGrad;
    private const int GRAD_FRAMES = 24;
    private static double lastToggleTime;
    private const string PREF_BTN_X = "x6_btn_x_v2";
    private const string PREF_BTN_Y = "x6_btn_y_v2";
    private static bool dragCandidate;
    private static bool dragMoved;
    private static bool consumeTouchUntilRelease;
    private static Vector2 dragOffset;
    private static Vector2 dragStartMouse;
    private static Rect dragStartRect;
}
