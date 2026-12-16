using System;
using System.Text;
using UnityEngine;

public static class X6Manager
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


    // Scale động theo mGraphics.zoomLevel để nút X6 đồng nhất tỷ lệ trên mọi điện thoại Android (x2..x4)
    private static int GetUiScale()
    {
        int z = mGraphics.zoomLevel;
        if (z <= 0)
        {
            z = (Screen.height >= 900) ? 4 : ((Screen.height >= 600) ? 3 : 2);
        }
        return Mathf.Clamp(z, 1, 6);
    }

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

    private static float DistToSegment(float px, float py, float ax, float ay, float bx, float by)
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
        float projX = ax + t * vx, projY = ay + t * vy;
        float ddx = px - projX, ddy = py - projY;
        return Mathf.Sqrt(ddx * ddx + ddy * ddy);
    }

    private static Texture2D BakeChevronTexture(bool up)
    {
        const int sz = 32;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        // Note: Texture2D y=0 is bottom, y=sz-1 is top (flipped vs GUI y)
        float ay = up ? 11.5f : 20.5f;
        float apexY = up ? 21.5f : 10.5f;
        float strokeR = 2.75f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float d1 = DistToSegment(px, py, 7.5f, ay, 16f, apexY);
                float d2 = DistToSegment(px, py, 16f, apexY, 24.5f, ay);
                float d = Mathf.Min(d1, d2);
                float alpha = Mathf.Clamp01((strokeR - d + 0.85f) / 1.7f);
                cols[y * sz + x] = new Color(1f, 0.93f, 0.72f, alpha);
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeGlowDotTexture(Color core, Color halo, bool hollow)
    {
        const int sz = 32;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        float c = (sz - 1) * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = x - c, dy = y - c;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (hollow)
                {
                    float ringDist = Mathf.Abs(dist - 8.5f);
                    float a = Mathf.Clamp01((1.8f - ringDist) / 1.4f) * core.a;
                    cols[y * sz + x] = new Color(core.r, core.g, core.b, a);
                }
                else
                {
                    float coreA = Mathf.Clamp01((6.5f - dist) / 1.6f);
                    float haloA = Mathf.Clamp01((13.5f - dist) / 8.5f) * 0.55f;
                    Color pxCol = Color.Lerp(halo, core, coreA);
                    pxCol.a = Mathf.Clamp01(Mathf.Max(coreA, haloA));
                    cols[y * sz + x] = pxCol;
                }
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeActiveBeaconTexture()
    {
        const int sz = 32;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        float c = (sz - 1) * 0.5f;
        Color goldBright = new Color(1f, 0.96f, 0.74f, 1f);
        Color goldEdge   = new Color(1f, 0.72f, 0.18f, 1f);
        Color cyanHalo   = new Color(0.32f, 0.92f, 1f, 0.65f);
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = Mathf.Abs(x - c);
                float dy = Mathf.Abs(y - c);
                // Soft rounded 4-point star / diamond beacon
                float dDiamond = (dx + dy) * 0.78f;
                float dCircle  = Mathf.Sqrt(dx * dx + dy * dy);
                float dShape   = Mathf.Lerp(dDiamond, dCircle, 0.35f);
                float coreA = Mathf.Clamp01((7.2f - dShape) / 1.8f);
                float haloA = Mathf.Clamp01((14.2f - dCircle) / 8.0f) * 0.58f;
                Color col = Color.Lerp(cyanHalo, Color.Lerp(goldEdge, goldBright, Mathf.Clamp01(1f - dShape / 6.5f)), coreA);
                col.a = Mathf.Clamp01(Mathf.Max(coreA, haloA));
                cols[y * sz + x] = col;
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Color SampleGradientRing(float t)
    {
        t = t - Mathf.Floor(t);
        Color c0 = new Color(1.00f, 0.89f, 0.42f, 1f); // Gold
        Color c1 = new Color(1.00f, 0.56f, 0.18f, 1f); // Warm Amber
        Color c2 = new Color(0.24f, 0.95f, 0.98f, 1f); // Cyan Jade
        Color c3 = new Color(0.76f, 0.52f, 1.00f, 1f); // Royal Violet
        float s = t * 4f;
        if (s < 1f) return Color.Lerp(c0, c1, s);
        if (s < 2f) return Color.Lerp(c1, c2, s - 1f);
        if (s < 3f) return Color.Lerp(c2, c3, s - 2f);
        return Color.Lerp(c3, c0, s - 3f);
    }

    private static void EnsureProceduralAssets()
    {
        if (texChevronDown == null) texChevronDown = BakeChevronTexture(false);
        if (texChevronUp == null) texChevronUp = BakeChevronTexture(true);
        if (texRingEmpty == null) texRingEmpty = BakeGlowDotTexture(new Color(0.62f, 0.68f, 0.78f, 0.42f), Color.clear, true);
        if (texDotOnline == null) texDotOnline = BakeGlowDotTexture(new Color(0.32f, 0.98f, 0.72f, 1f), new Color(0.14f, 0.82f, 0.56f, 0.75f), false);
        if (texDotAmber == null) texDotAmber = BakeGlowDotTexture(new Color(1.00f, 0.80f, 0.34f, 1f), new Color(0.92f, 0.58f, 0.16f, 0.75f), false);
        if (texActiveIcon == null) texActiveIcon = BakeActiveBeaconTexture();
        if (texRotGrad == null)
        {
            const int sz = 48;
            texRotGrad = new Texture2D[GRAD_FRAMES];
            float inv = 1f / (sz - 1);
            for (int f = 0; f < GRAD_FRAMES; f++)
            {
                Texture2D t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
                t.filterMode = FilterMode.Bilinear;
                t.wrapMode = TextureWrapMode.Clamp;
                Color[] px = new Color[sz * sz];
                float phase = (float)f / GRAD_FRAMES;
                for (int y = 0; y < sz; y++)
                {
                    float vy = y * inv - 0.5f;
                    for (int x = 0; x < sz; x++)
                    {
                        float vx = x * inv - 0.5f;
                        float ang = Mathf.Atan2(vy, vx) / (2f * Mathf.PI) + 0.5f;
                        px[y * sz + x] = SampleGradientRing(ang - phase);
                    }
                }
                t.SetPixels(px);
                t.Apply(false, true);
                texRotGrad[f] = t;
            }
        }
    }

    private static void EnsureGuiStyle()
    {
        int z = GetUiScale();
        if (whiteTex == null)
        {
            whiteTex = Texture2D.whiteTexture;
        }
        EnsureProceduralAssets();
        if (tabButtonStyle == null)
        {
            tabButtonStyle = new GUIStyle(GUI.skin.label);
            tabButtonStyle.alignment = TextAnchor.MiddleLeft;
            tabButtonStyle.fontStyle = FontStyle.Bold;
            tabButtonStyle.padding = new RectOffset(0, 0, 0, 0);
            tabButtonStyle.margin = new RectOffset(0, 0, 0, 0);
            tabButtonStyle.wordWrap = false;
            tabButtonStyle.clipping = TextClipping.Clip;
            tabButtonStyle.normal.textColor = new Color(1f, 0.95f, 0.80f, 1f);
        }
        if (tabRowStyle == null)
        {
            tabRowStyle = new GUIStyle(GUI.skin.label);
            tabRowStyle.alignment = TextAnchor.MiddleLeft;
            tabRowStyle.fontStyle = FontStyle.Normal;
            tabRowStyle.padding = new RectOffset(0, 0, 0, 0);
            tabRowStyle.margin = new RectOffset(0, 0, 0, 0);
            tabRowStyle.wordWrap = false;
            tabRowStyle.clipping = TextClipping.Clip;
            tabRowStyle.normal.textColor = Color.white;
        }
        if (tabRowActiveStyle == null)
        {
            tabRowActiveStyle = new GUIStyle(tabRowStyle);
            tabRowActiveStyle.fontStyle = FontStyle.Bold;
            tabRowActiveStyle.normal.textColor = new Color(1f, 0.95f, 0.76f, 1f);
        }
        if (lastStyleScale != z)
        {
            lastStyleScale = z;
            tabButtonStyle.fontSize = Application.isMobilePlatform ? Mathf.Max(11, 7 * z + 1) : 13;
            tabRowStyle.fontSize = Application.isMobilePlatform ? Mathf.Max(10, 6 * z + 2) : 12;
            tabRowActiveStyle.fontSize = tabRowStyle.fontSize;
        }
    }

    private static Rect GetTabButtonRect()
    {
        // Mặc định nằm ngay bên phải thanh HP/MP (logical x=148, y=4), hoàn toàn thoáng và không đè Minimap/Menu/Timer.
        int z = GetUiScale();
        float defX = 148f * z;
        float defY = 4f * z;

        float x = PlayerPrefs.GetFloat(PREF_BTN_X, defX);
        float y = PlayerPrefs.GetFloat(PREF_BTN_Y, defY);

        x = ClampBtnX(x);
        y = ClampBtnY(y);
        return new Rect(x, y, TAB_BTN_W, TAB_BTN_H);
    }

    private static float ClampBtnX(float x)
    {
        float maxX = Screen.width - TAB_BTN_W - 4f;
        if (maxX < 4f) maxX = 4f;
        if (x < 4f) x = 4f;
        if (x > maxX) x = maxX;
        return x;
    }

    private static float ClampBtnY(float y)
    {
        float maxY = Screen.height - TAB_BTN_H - 4f;
        if (maxY < 4f) maxY = 4f;
        if (y < 4f) y = 4f;
        if (y > maxY) y = maxY;
        return y;
    }

    private static void SaveBtnPos(float x, float y)
    {
        if (IsResetting) return;
        x = ClampBtnX(x);
        y = ClampBtnY(y);
        PlayerPrefs.SetFloat(PREF_BTN_X, x);
        PlayerPrefs.SetFloat(PREF_BTN_Y, y);
        PlayerPrefs.Save();
    }

    private static bool HandleDrag(Rect btn)
    {
        Event e = Event.current;
        if (e == null) return false;

        Vector2 mp = e.mousePosition;
        switch (e.type)
        {
            case EventType.MouseDown:
                if (e.button == 0 && btn.Contains(mp))
                {
                    dragCandidate = true;
                    dragMoved = false;
                    dragOffset = mp - new Vector2(btn.x, btn.y);
                    dragStartMouse = mp;
                    dragStartRect = btn;
                    e.Use();
                    return true;
                }
                break;

            case EventType.MouseDrag:
                if (dragCandidate)
                {
                    float nx = mp.x - dragOffset.x;
                    float ny = mp.y - dragOffset.y;
                    if (!dragMoved)
                    {
                        float dist = Vector2.Distance(mp, dragStartMouse);
                        if (dist >= 6f) dragMoved = true;
                    }
                    if (dragMoved)
                    {
                        SaveBtnPos(nx, ny);
                    }
                    e.Use();
                    return true;
                }
                break;

            case EventType.MouseUp:
                if (dragCandidate)
                {
                    dragCandidate = false;
                    if (dragMoved)
                    {
                        dragMoved = false;
                        e.Use();
                        return true;
                    }

                    // click thường: toggle panel
                    if (Time.realtimeSinceStartupAsDouble - lastToggleTime >= 0.12d)
                    {
                        lastToggleTime = Time.realtimeSinceStartupAsDouble;
                        showPanel = !showPanel;
                    }
                    e.Use();
                    return true;
                }
                break;
        }
        return false;
    }

    private static Rect GetTabPanelRect()
    {
        Rect btn = GetTabButtonRect();
        int z = GetUiScale();
        int pad = Mathf.Max(5, z * 3);
        int gap = Mathf.Max(2, z);
        int panelH = MAX_TAB * TAB_ROW_H + (MAX_TAB - 1) * gap + pad * 2;
        int x = (int)btn.x;
        int maxX = Screen.width - TAB_PANEL_W - 4;
        if (maxX < 4) maxX = 4;
        if (x < 4) x = 4;
        if (x > maxX) x = maxX;
        int y = (int)(btn.y + TAB_BTN_H + Mathf.Max(3, z));
        if (y + panelH > Screen.height - 4)
        {
            int aboveY = (int)(btn.y - panelH - Mathf.Max(3, z));
            y = (aboveY >= 4) ? aboveY : Mathf.Max(4, Screen.height - panelH - 4);
        }
        return new Rect(x, y, TAB_PANEL_W, panelH);
    }

    private static void DrawRoundFill(Rect r, Color color, float radius)
    {
        GUI.DrawTexture(r, whiteTex, ScaleMode.StretchToFill, true, 0f, color, Vector4.zero, radius);
    }

    private static void DrawRoundBorder(Rect r, Color color, float thickness, float radius)
    {
        GUI.DrawTexture(r, whiteTex, ScaleMode.StretchToFill, true, 0f, color, new Vector4(thickness, thickness, thickness, thickness), radius);
    }

    private static bool Clicked(Rect r)
    {
        Event e = Event.current;
        if (e == null || e.type != EventType.MouseDown || e.button != 0) return false;
        if (!r.Contains(e.mousePosition)) return false;
        e.Use();
        return true;
    }

    public static bool IsUnityPointerOnOverlay()
    {
        if (!mainBooted) return false;
        Vector3 mp = Input.mousePosition;
        float mx = mp.x;
        float my = Screen.height - mp.y;
        Vector2 pos = new Vector2(mx, my);
        if (GetTabButtonRect().Contains(pos)) return true;
        if (showPanel && GetTabPanelRect().Contains(pos)) return true;
        return false;
    }

    public static bool ShouldBlockGamePointer()
    {
        if (!mainBooted) return false;
        if (TouchKeyLayout.IsEditing) return false;
        bool downNow = Input.GetMouseButtonDown(0);
        bool heldNow = Input.GetMouseButton(0);
        bool upNow = Input.GetMouseButtonUp(0);
        if (downNow && (IsUnityPointerOnOverlay() || showPanel))
        {
            consumeTouchUntilRelease = true;
        }
        if (consumeTouchUntilRelease)
        {
            if (!downNow && !heldNow && !upNow)
            {
                consumeTouchUntilRelease = false;
            }
            else
            {
                return true;
            }
        }
        return IsUnityPointerOnOverlay() || dragCandidate;
    }

    private static bool IsTabOnline(int tab)
    {
        try
        {
            switch (tab)
            {
                case 1: return W1.Session_ME.connected;
                case 2: return W2.Session_ME.connected;
                case 3: return W3.Session_ME.connected;
                case 4: return W4.Session_ME.connected;
                case 5: return W5.Session_ME.connected;
                default: return Session_ME.connected;
            }
        }
        catch { return false; }
    }

    private static string DirectLoadRMSString(string key)
    {
        try
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            string hex = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrEmpty(hex) || hex.Length < 4 || (hex.Length & 1) != 0)
                return string.Empty;

            int lenBytes = hex.Length / 2;
            byte[] bytes = new byte[lenBytes];
            for (int i = 0; i < lenBytes; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);

            if (bytes.Length < 2) return string.Empty;
            int len = ((bytes[0] & 0xff) << 8) | (bytes[1] & 0xff);
            if (len < 0) return string.Empty;
            if (len > bytes.Length - 2) len = bytes.Length - 2;
            if (len <= 0) return string.Empty;

            return Encoding.UTF8.GetString(bytes, 2, len).Trim();
        }
        catch
        {
            return string.Empty;
        }
    }

    private static void RefreshAccountCacheIfNeeded()
    {
        int frame = Time.frameCount;
        if (frame == accountCacheFrame) return;
        // refresh khoảng 4 lần/giây là đủ để đổi màu tab, tránh PlayerPrefs mỗi OnGUI event
        if (frame - accountCacheFrame < 15) return;
        accountCacheFrame = frame;
        for (int i = 0; i < MAX_TAB; i++)
            accountCache[i] = DirectLoadRMSString(accountKeys[i]);
    }

    private static string GetTabAccount(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB) return string.Empty;
        RefreshAccountCacheIfNeeded();
        string acc = accountCache[tab];
        return acc == null ? string.Empty : acc.Trim();
    }

    private static bool HasTabAccount(int tab)
    {
        return GetTabAccount(tab).Length > 0;
    }

    private static string GetLiveCharName(int tab)
    {
        if (!booted[tab]) return string.Empty;
        try
        {
            string cname = null;
            switch (tab)
            {
                case 0: cname = (Char.getMyChar() != null) ? Char.getMyChar().cName : null; break;
                case 1: cname = (W1.Char.getMyChar() != null) ? W1.Char.getMyChar().cName : null; break;
                case 2: cname = (W2.Char.getMyChar() != null) ? W2.Char.getMyChar().cName : null; break;
                case 3: cname = (W3.Char.getMyChar() != null) ? W3.Char.getMyChar().cName : null; break;
                case 4: cname = (W4.Char.getMyChar() != null) ? W4.Char.getMyChar().cName : null; break;
                case 5: cname = (W5.Char.getMyChar() != null) ? W5.Char.getMyChar().cName : null; break;
            }
            if (!string.IsNullOrEmpty(cname)) return cname.Trim();
        }
        catch { }
        return string.Empty;
    }

    private static string GetTabDisplayLabel(int tab)
    {
        string prefix = "Tab" + (tab + 1) + ":";
        string cname = GetLiveCharName(tab);
        if (!string.IsNullOrEmpty(cname))
        {
            return prefix + " " + cname;
        }
        string acc = GetTabAccount(tab);
        if (!string.IsNullOrEmpty(acc) && !acc.StartsWith("tmpusr", StringComparison.OrdinalIgnoreCase))
        {
            return prefix + " " + acc;
        }
        return prefix;
    }

    public static bool OnGUIOverlay()
    {
        if (!mainBooted) return false;
        if (TouchKeyLayout.IsEditing) return false;
        EnsureGuiStyle();

        bool eaten = false;
        int z = GetUiScale();
        Rect btn = GetTabButtonRect();
        float borderW = Mathf.Max(1.4f, z * 0.45f);
        float headerRadius = Application.isMobilePlatform ? (6f * z) : 7f;

        // Nút X6 giữ nguyên cơ chế kéo-thả tự do; click thường sẽ bung/ẩn panel.
        if (HandleDrag(btn))
        {
            eaten = true;
            btn = GetTabButtonRect();
        }

        // Header X6 Tab1..6
        Rect btnShadow = new Rect(btn.x, btn.y + Mathf.Max(1.5f, z * 0.5f), btn.width, btn.height);
        DrawRoundFill(btnShadow, new Color(0f, 0f, 0f, 0.42f), headerRadius);
        Color headerBg = showPanel
            ? new Color(0.13f, 0.16f, 0.24f, 0.96f)
            : new Color(0.08f, 0.10f, 0.16f, 0.93f);
        DrawRoundFill(btn, headerBg, headerRadius);
        Rect sheen = new Rect(btn.x + borderW, btn.y + borderW, btn.width - borderW * 2f, btn.height * 0.45f);
        DrawRoundFill(sheen, new Color(1f, 0.93f, 0.72f, 0.08f), Mathf.Max(2f, headerRadius - 1f));
        Color headerBorder = showPanel
            ? new Color(0.98f, 0.82f, 0.44f, 0.98f)
            : new Color(0.84f, 0.68f, 0.35f, 0.90f);
        DrawRoundBorder(btn, headerBorder, borderW, headerRadius);

        float chevSize = Application.isMobilePlatform ? (9.2f * z) : 13f;
        float padL = Application.isMobilePlatform ? (6f * z) : 9f;
        float padR = Application.isMobilePlatform ? (4.5f * z) : 7f;
        Rect labelRect = new Rect(btn.x + padL, btn.y, btn.width - padL - chevSize - padR * 1.4f, btn.height);
        GUI.Label(labelRect, "X6 Tab" + (currentTab + 1), tabButtonStyle);

        Rect chevRect = new Rect(btn.x + btn.width - padR - chevSize, btn.y + (btn.height - chevSize) * 0.5f, chevSize, chevSize);
        GUI.DrawTexture(chevRect, showPanel ? texChevronUp : texChevronDown, ScaleMode.StretchToFill, true);

        if (showPanel)
        {
            Rect panel = GetTabPanelRect();
            int pad = Mathf.Max(5, z * 3);
            int gap = Mathf.Max(2, z);
            float panelRadius = Application.isMobilePlatform ? (7f * z) : 8f;
            float rowRadius = Application.isMobilePlatform ? (5f * z) : 6f;

            // Outer container
            DrawRoundFill(new Rect(panel.x, panel.y + Mathf.Max(2f, z * 0.7f), panel.width, panel.height), new Color(0f, 0f, 0f, 0.48f), panelRadius);
            DrawRoundFill(panel, new Color(0.06f, 0.08f, 0.13f, 0.94f), panelRadius);
            DrawRoundBorder(panel, new Color(0.76f, 0.62f, 0.36f, 0.74f), Mathf.Max(1.2f, z * 0.38f), panelRadius);

            int gradFrame = ((int)(Time.realtimeSinceStartup * 18f)) % GRAD_FRAMES;
            float activeBorderW = Mathf.Max(2.0f, z * 0.62f);
            float openBorderW = Mathf.Max(1.2f, z * 0.38f);
            float emptyBorderW = Mathf.Max(1.0f, z * 0.28f);

            for (int i = 0; i < MAX_TAB; i++)
            {
                Rect row = new Rect(panel.x + pad, panel.y + pad + i * (TAB_ROW_H + gap), panel.width - pad * 2, TAB_ROW_H);

                if (Clicked(row))
                {
                    RequestSwitchTab(i);
                    consumeTouchUntilRelease = true;
                    eaten = true;
                }

                bool isActive = (i == currentTab);
                bool isOpened = booted[i];
                bool isOnline = isOpened && IsTabOnline(i);

                float iconSize;
                Texture2D iconTex;
                Color textColor;

                if (isActive)
                {
                    // (3) Active Tab: deep royal obsidian-gold + animated rotating gradient border + soft beacon
                    DrawRoundFill(row, new Color(0.18f, 0.14f, 0.08f, 0.97f), rowRadius);
                    DrawRoundFill(new Rect(row.x + activeBorderW, row.y + activeBorderW, row.width - activeBorderW * 2f, row.height * 0.44f),
                        new Color(1f, 0.92f, 0.66f, 0.09f), Mathf.Max(2f, rowRadius - 1f));
                    GUI.DrawTexture(row, texRotGrad[gradFrame], ScaleMode.StretchToFill, true, 0f, Color.white,
                        new Vector4(activeBorderW, activeBorderW, activeBorderW, activeBorderW), rowRadius);
                    iconSize = Application.isMobilePlatform ? (8.2f * z) : 12f;
                    iconTex = texActiveIcon;
                    textColor = new Color(1f, 0.96f, 0.78f, 1f);
                }
                else if (isOpened)
                {
                    // (2) Opened / Background running: distinctly lit jade-teal (online) or warm bronze-amber (logged out)
                    Color bg = isOnline
                        ? new Color(0.08f, 0.28f, 0.25f, 0.94f)
                        : new Color(0.28f, 0.20f, 0.10f, 0.94f);
                    Color bd = isOnline
                        ? new Color(0.24f, 0.82f, 0.66f, 0.84f)
                        : new Color(0.88f, 0.66f, 0.28f, 0.80f);
                    DrawRoundFill(row, bg, rowRadius);
                    DrawRoundBorder(row, bd, openBorderW, rowRadius);
                    iconSize = Application.isMobilePlatform ? (7.2f * z) : 10.5f;
                    iconTex = isOnline ? texDotOnline : texDotAmber;
                    textColor = new Color(0.94f, 0.98f, 0.96f, 1f);
                }
                else
                {
                    // (1) Empty / Unopened slot: sleek dark neutral slate + thin subtle border
                    DrawRoundFill(row, new Color(0.11f, 0.13f, 0.18f, 0.74f), rowRadius);
                    DrawRoundBorder(row, new Color(0.38f, 0.43f, 0.52f, 0.38f), emptyBorderW, rowRadius);
                    iconSize = Application.isMobilePlatform ? (6.8f * z) : 10f;
                    iconTex = texRingEmpty;
                    textColor = new Color(0.62f, 0.67f, 0.75f, 0.86f);
                }

                float rPadL = Application.isMobilePlatform ? (5.5f * z) : 8f;
                float rPadR = Application.isMobilePlatform ? (4.5f * z) : 7f;
                Rect textRect = new Rect(row.x + rPadL, row.y, row.width - rPadL - iconSize - rPadR * 1.6f, row.height);
                GUIStyle style = isActive ? tabRowActiveStyle : tabRowStyle;
                style.normal.textColor = textColor;
                GUI.Label(textRect, GetTabDisplayLabel(i), style);

                Rect iconRect = new Rect(row.x + row.width - rPadR - iconSize, row.y + (row.height - iconSize) * 0.5f, iconSize, iconSize);
                GUI.DrawTexture(iconRect, iconTex, ScaleMode.StretchToFill, true);
            }

            // Chạm ra ngoài panel sẽ đóng gọn dropdown X6 và không lọt chạm xuống game
            Event e = Event.current;
            if (!eaten && e != null && e.type == EventType.MouseDown && e.button == 0
                && !btn.Contains(e.mousePosition) && !panel.Contains(e.mousePosition))
            {
                showPanel = false;
                consumeTouchUntilRelease = true;
                e.Use();
                eaten = true;
            }
        }
        return eaten;
    }

    public static void PaintCurrent()
    {
        EnsureBoot(currentTab);
        switch (currentTab)
        {
            case 1: W1.Main.canvas.paint(W1.Main.g); W1.Main.g.reset(); break;
            case 2: W2.Main.canvas.paint(W2.Main.g); W2.Main.g.reset(); break;
            case 3: W3.Main.canvas.paint(W3.Main.g); W3.Main.g.reset(); break;
            case 4: W4.Main.canvas.paint(W4.Main.g); W4.Main.g.reset(); break;
            case 5: W5.Main.canvas.paint(W5.Main.g); W5.Main.g.reset(); break;
            default: Main.canvas.paint(Main.g); Main.g.reset(); break;
        }
    }

    public static void UpdateNetworkAll()
    {
        ProcessPendingSwitch();
        if (booted[0]) Session_ME.update();
        if (booted[1]) W1.Session_ME.update();
        if (booted[2]) W2.Session_ME.update();
        if (booted[3]) W3.Session_ME.update();
        if (booted[4]) W4.Session_ME.update();
        if (booted[5]) W5.Session_ME.update();
    }

    private static bool IsTabActiveInGame(int tab)
    {
        switch (tab)
        {
            case 1: return W1.Session_ME.connected && W1.GameCanvas.currentScreen is W1.GameScr;
            case 2: return W2.Session_ME.connected && W2.GameCanvas.currentScreen is W2.GameScr;
            case 3: return W3.Session_ME.connected && W3.GameCanvas.currentScreen is W3.GameScr;
            case 4: return W4.Session_ME.connected && W4.GameCanvas.currentScreen is W4.GameScr;
            case 5: return W5.Session_ME.connected && W5.GameCanvas.currentScreen is W5.GameScr;
            default: return Session_ME.connected && GameCanvas.currentScreen is GameScr;
        }
    }

    public static void FixedUpdateAll()
    {
        logicTick++;
        // Tab đang nhìn update đủ. Tab ẩn đang trong game cũng chạy đủ nhịp logic (đã bỏ phần vẽ/hiệu ứng thừa) để auto chạy mượt khi chuyển tab.
        FixedUpdateTab(currentTab);
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (i == currentTab || !booted[i]) continue;
            if (IsTabActiveInGame(i) || (logicTick % 2) == 0)
                FixedUpdateTab(i);
        }
    }

    private static void FixedUpdateTab(int tab)
    {
        try
        {
            switch (tab)
            {
                case 1: W1.ipKeyboard.update(); W1.Main.canvas.update(); W1.RMS.update(); W1.Image.update(); W1.DataInputStream.update(); W1.SMS.update(); W1.Net.update(); W1.Sound.update(); W1.AutoX6.Handle.Fixed(); break;
                case 2: W2.ipKeyboard.update(); W2.Main.canvas.update(); W2.RMS.update(); W2.Image.update(); W2.DataInputStream.update(); W2.SMS.update(); W2.Net.update(); W2.Sound.update(); W2.AutoX6.Handle.Fixed(); break;
                case 3: W3.ipKeyboard.update(); W3.Main.canvas.update(); W3.RMS.update(); W3.Image.update(); W3.DataInputStream.update(); W3.SMS.update(); W3.Net.update(); W3.Sound.update(); W3.AutoX6.Handle.Fixed(); break;
                case 4: W4.ipKeyboard.update(); W4.Main.canvas.update(); W4.RMS.update(); W4.Image.update(); W4.DataInputStream.update(); W4.SMS.update(); W4.Net.update(); W4.Sound.update(); W4.AutoX6.Handle.Fixed(); break;
                case 5: W5.ipKeyboard.update(); W5.Main.canvas.update(); W5.RMS.update(); W5.Image.update(); W5.DataInputStream.update(); W5.SMS.update(); W5.Net.update(); W5.Sound.update(); W5.AutoX6.Handle.Fixed(); break;
                default: ipKeyboard.update(); Main.canvas.update(); RMS.update(); Image.update(); DataInputStream.update(); SMS.update(); Net.update(); Sound.update(); Functions.Auto.Handle.Fixed(); break;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("X6 fixed tab " + (tab + 1) + " error: " + e);
        }
    }

    public static void PointerPressed(int x, int y){ EnsureBoot(currentTab); switch(currentTab){case 1: W1.Main.canvas.pointerPressed(x,y); break; case 2: W2.Main.canvas.pointerPressed(x,y); break; case 3: W3.Main.canvas.pointerPressed(x,y); break; case 4: W4.Main.canvas.pointerPressed(x,y); break; case 5: W5.Main.canvas.pointerPressed(x,y); break; default: Main.canvas.pointerPressed(x,y); break;} }
    public static void PointerDragged(int x, int y){ switch(currentTab){case 1: W1.Main.canvas.pointerDragged(x,y); break; case 2: W2.Main.canvas.pointerDragged(x,y); break; case 3: W3.Main.canvas.pointerDragged(x,y); break; case 4: W4.Main.canvas.pointerDragged(x,y); break; case 5: W5.Main.canvas.pointerDragged(x,y); break; default: Main.canvas.pointerDragged(x,y); break;} }
    public static void PointerReleased(int x, int y){ switch(currentTab){case 1: W1.Main.canvas.pointerReleased(x,y); break; case 2: W2.Main.canvas.pointerReleased(x,y); break; case 3: W3.Main.canvas.pointerReleased(x,y); break; case 4: W4.Main.canvas.pointerReleased(x,y); break; case 5: W5.Main.canvas.pointerReleased(x,y); break; default: Main.canvas.pointerReleased(x,y); break;} }

    public static bool IsChatShow(){ switch(currentTab){case 1: return W1.ChatTextField.gI().isShow; case 2: return W2.ChatTextField.gI().isShow; case 3: return W3.ChatTextField.gI().isShow; case 4: return W4.ChatTextField.gI().isShow; case 5: return W5.ChatTextField.gI().isShow; default: return ChatTextField.gI().isShow;} }
    public static void SetKeyAsciiPress(int v){ switch(currentTab){case 1: W1.GameCanvas.keyAsciiPress=v; break; case 2: W2.GameCanvas.keyAsciiPress=v; break; case 3: W3.GameCanvas.keyAsciiPress=v; break; case 4: W4.GameCanvas.keyAsciiPress=v; break; case 5: W5.GameCanvas.keyAsciiPress=v; break; default: GameCanvas.keyAsciiPress=v; break;} }
    public static void ChatKeyPressed(int key){ switch(currentTab){case 1: W1.ChatTextField.gI().keyPressed(key); break; case 2: W2.ChatTextField.gI().keyPressed(key); break; case 3: W3.ChatTextField.gI().keyPressed(key); break; case 4: W4.ChatTextField.gI().keyPressed(key); break; case 5: W5.ChatTextField.gI().keyPressed(key); break; default: ChatTextField.gI().keyPressed(key); break;} }
    public static void PasteChatText(string clip){ switch(currentTab){case 1: W1.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 2: W2.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 3: W3.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 4: W4.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 5: W5.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; default: ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break;} }
    public static bool HasFocusedPcTField(){ switch(currentTab){case 1: return W1.Main.canvas!=null && W1.Main.canvas.HasFocusedPcTField(); case 2: return W2.Main.canvas!=null && W2.Main.canvas.HasFocusedPcTField(); case 3: return W3.Main.canvas!=null && W3.Main.canvas.HasFocusedPcTField(); case 4: return W4.Main.canvas!=null && W4.Main.canvas.HasFocusedPcTField(); case 5: return W5.Main.canvas!=null && W5.Main.canvas.HasFocusedPcTField(); default: return Main.canvas!=null && Main.canvas.HasFocusedPcTField();} }
    public static void FocusedPcTFieldKeyPressed(int key){ switch(currentTab){case 1: W1.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 2: W2.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 3: W3.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 4: W4.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 5: W5.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; default: Main.canvas?.FocusedPcTFieldKeyPressed(key); break;} }
    public static void PasteFocusedPcTField(string clip){ switch(currentTab){case 1: W1.Main.canvas?.PasteFocusedPcTField(clip); break; case 2: W2.Main.canvas?.PasteFocusedPcTField(clip); break; case 3: W3.Main.canvas?.PasteFocusedPcTField(clip); break; case 4: W4.Main.canvas?.PasteFocusedPcTField(clip); break; case 5: W5.Main.canvas?.PasteFocusedPcTField(clip); break; default: Main.canvas?.PasteFocusedPcTField(clip); break;} }
    public static void KeyPressed(int key){ switch(currentTab){case 1: W1.Main.canvas.keyPressed(key); break; case 2: W2.Main.canvas.keyPressed(key); break; case 3: W3.Main.canvas.keyPressed(key); break; case 4: W4.Main.canvas.keyPressed(key); break; case 5: W5.Main.canvas.keyPressed(key); break; default: Main.canvas.keyPressed(key); break;} }
    public static void KeyReleased(int key){ switch(currentTab){case 1: W1.Main.canvas.keyReleased(key); break; case 2: W2.Main.canvas.keyReleased(key); break; case 3: W3.Main.canvas.keyReleased(key); break; case 4: W4.Main.canvas.keyReleased(key); break; case 5: W5.Main.canvas.keyReleased(key); break; default: Main.canvas.keyReleased(key); break;} }

    public static void CloseAll()
    {
        try { if (booted[0]) Session_ME.gI().close(); } catch {}
        try { if (booted[1]) W1.Session_ME.gI().close(); } catch {}
        try { if (booted[2]) W2.Session_ME.gI().close(); } catch {}
        try { if (booted[3]) W3.Session_ME.gI().close(); } catch {}
        try { if (booted[4]) W4.Session_ME.gI().close(); } catch {}
        try { if (booted[5]) W5.Session_ME.gI().close(); } catch {}
    }
}
