using System;
using System.Text;
using UnityEngine;

public static partial class X6Manager
{
    public const int MAX_TAB = 9;
    public static int currentTab = 0; // 0 = Tab 1 (Root), 1..8 = Tab 2..9

    private static readonly GameContext[] Tabs = new GameContext[MAX_TAB]
    {
        GameContext.Root,
        new GameContext(1),
        new GameContext(2),
        new GameContext(3),
        new GameContext(4),
        new GameContext(5),
        new GameContext(6),
        new GameContext(7),
        new GameContext(8)
    };

    public static GameContext GetTabContext(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB) return GameContext.Root;
        return Tabs[tab];
    }

    private static bool mainBooted;
    private static bool[] booted = new bool[MAX_TAB];
    private static bool showPanel;
    private static int logicTick;
    private static int pendingSwitchTab = -1;
    private static int pendingCloseTab = -1;
    public static bool IsResetting { get; private set; }

    private static readonly string[] SharedDisplayKeys = new string[]
    {
        "lastZoomlevel", "mobileOrientationMode", "levelScreenKN", "nso_target_fps"
    };
    private static readonly string[] TabPrefixes = new string[]
    {
        "x6_t2_", "x6_t3_", "x6_t4_", "x6_t5_", "x6_t6_", "x6_t7_", "x6_t8_", "x6_t9_"
    };

    // Không đọc W1..W5.RMS trong OnGUI. Khi tab chưa boot, W*.Main.mainThreadName còn null
    // nên RMS sẽ chạy nhánh async và đợi update => đơ 2-3s + spam TOO LONG TO LOAD RMS.
    // Cache trực tiếp PlayerPrefs để vẽ trạng thái tab nhẹ và không khóa UI.
    private static readonly string[] accountKeys = new string[MAX_TAB]
    {
        "acc", "x6_t2_acc", "x6_t3_acc", "x6_t4_acc", "x6_t5_acc", "x6_t6_acc", "x6_t7_acc", "x6_t8_acc", "x6_t9_acc"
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
        return (z > 0) ? z : 1;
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
        btnPosLoaded = false;
        btnPortPosLoaded = false;
        Main.exit();
    }

    public static void SyncScreenMetricsAllTabs()
    {
        if (!mainBooted || IsResetting) return;
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (!booted[i]) continue;
            try
            {
                using (GameContext.Enter(Tabs[i]))
                {
                    if (Main.canvas != null) Main.canvas.OnScreenResized();
                }
            }
            catch (Exception e)
            {
                Debug.LogError("X6 resize tab " + (i + 1) + " error: " + e);
            }
        }
    }

    private static void ClearTabPointerState(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB || !booted[tab]) return;
        using (GameContext.Enter(Tabs[tab]))
        {
            GameCanvas.isPointerDown = false;
            GameCanvas.isPointerJustDown = false;
            GameCanvas.isPointerJustRelease = false;
            GameCanvas.isPointerClick = false;
        }
    }

    public static bool IsTabBooted(int tab)
    {
        return tab >= 0 && tab < MAX_TAB && booted[tab];
    }

    public static int GetOpenedTabCount()
    {
        int cnt = 0;
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (booted[i]) cnt++;
        }
        return cnt;
    }

    public static int OpenNextAvailableTab()
    {
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (!booted[i])
            {
                SwitchTabFromHotkey(i);
                return i;
            }
        }
        return -1;
    }

    public static void SwitchTab(int tab)
    {
        RequestSwitchTab(tab);
    }

    public static void SwitchTabFromHotkey(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB) return;
        bool openingNew = !booted[tab];
        RequestSwitchTab(tab);
        ShowTabToast(tab, openingNew);
    }

    public static bool RequestCloseActiveTab()
    {
        if (!mainBooted) return false;
        int tab = currentTab;
        if (tab <= 0 || tab >= MAX_TAB || !booted[tab])
        {
            ShowHintToast("Tab 1 là tab gốc, không thể đóng");
            return false;
        }
        pendingCloseTab = tab;
        showPanel = false;
        return true;
    }

    private static void RequestSwitchTab(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB) return;
        pendingSwitchTab = tab;
        showPanel = false;
    }

    private static void ProcessPendingSwitch()
    {
        if (pendingCloseTab >= 0)
        {
            int closeTab = pendingCloseTab;
            pendingCloseTab = -1;
            if (closeTab > 0 && closeTab < MAX_TAB && booted[closeTab])
            {
                ClearTabPointerState(closeTab);
                try
                {
                    using (GameContext.Enter(Tabs[closeTab]))
                    {
                        GameScr.auto = 0;
                        GameScr.isTudanh = false;
                        Session_ME.suppressAutoReconnectOnce = true;
                        Session_ME.isRelogin = false;
                        Session_ME.huyLock();
                        Session_ME.gI().close();
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError("X6 close tab " + (closeTab + 1) + " error: " + e);
                }
                booted[closeTab] = false;
                Tabs[closeTab] = new GameContext(closeTab);
                if (currentTab == closeTab)
                {
                    int nextTab = 0;
                    for (int k = closeTab - 1; k >= 0; k--)
                    {
                        if (booted[k])
                        {
                            nextTab = k;
                            break;
                        }
                    }
                    currentTab = nextTab;
                    ClearTabPointerState(currentTab);
                    ShowHintToast("Đã đóng Tab " + (closeTab + 1) + " -> Tab " + (nextTab + 1));
                }
            }
        }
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
            using (GameContext.Enter(Tabs[tab]))
            {
                BootActiveTabContext();
            }
            booted[tab] = true;
        }
        catch (Exception e)
        {
            Debug.LogError("X6 boot tab " + (tab + 1) + " error: " + e);
        }
    }

    private static void BootActiveTabContext()
    {
        ScaleGUI.initScaleGUI();
        Main.g = new mGraphics();
        Main.midlet = new GameMidlet();
        Main.canvas = new GameCanvas();
        TileMap.loadTileMapArr();
        SplashScr.gI().switchToMe();
        Sound.init();
        GameScr.LoadAutoSettings();
        Main.started = true;
    }

    private static int TAB_BTN_W { get { return Application.isMobilePlatform ? ((J2meKeypadOverlay.IsActive ? 50 : 60) * GetUiScale()) : 94; } }
    private static int TAB_BTN_H { get { return Application.isMobilePlatform ? ((J2meKeypadOverlay.IsActive ? 17 : 19) * GetUiScale()) : 26; } }
    private static int TAB_PANEL_W { get { return Application.isMobilePlatform ? ((J2meKeypadOverlay.IsActive ? 66 : 70) * GetUiScale()) : 104; } }
    private static int TAB_ROW_H { get { return Application.isMobilePlatform ? ((J2meKeypadOverlay.IsActive ? 19 : 21) * GetUiScale()) : 28; } }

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
    private const string PREF_BTN_X_PORT = "x6_btn_x_port_v1";
    private const string PREF_BTN_Y_PORT = "x6_btn_y_port_v1";
    private static bool dragCandidate;
    private static bool dragMoved;
    private static bool consumeTouchUntilRelease;
    private static Vector2 dragOffset;
    private static Vector2 dragStartMouse;
    private static Rect dragStartRect;
}
