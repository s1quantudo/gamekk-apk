using Functions.Auto;
using System.Collections;
using System.Threading;
using UnityEngine;

public class Main : MonoBehaviour
{

    public sealed class __TabState
    {
        public GameCanvas canvas;
        public mGraphics g;
        public GameMidlet midlet;
        public bool started;
        public int a;
    }

    private static void _InitTabState(__TabState s)
    {
        s.a = 1;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Main;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Main = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static Main main;
    public static ref GameCanvas canvas => ref _S.canvas;
    public static ref mGraphics g => ref _S.g;
    public static ref GameMidlet midlet => ref _S.midlet;
    public static string res = "res";
    public static string mainThreadName;
    public static ref bool started => ref _S.started;
    public static bool isIpod;
    public static bool isPC;
    public static string IMEI;
    public static int level;
    public bool isWorldver;
    public static ref int a => ref _S.a;
    public static bool isCompactDevice = true;
    public static bool isMayTinh = true;

    private int updateCount;
    private int paintCount;
    private Vector2 lastMousePos = default(Vector2);

    // Tách riêng tracking để tránh duplicate event
    private bool wasMouseDown = false;
    private int gameViewportTouchId = -1;
    private int lastScreenW = -1;
    private int lastScreenH = -1;
    private Rect lastSafeArea = default(Rect);
    private bool lastPortraitJ2me = false;
    private Coroutine unlockAutoLandscapeCo;

    public const int ORIENTATION_LANDSCAPE_LEFT = 0;
    public const int ORIENTATION_LANDSCAPE_RIGHT = 1;
    public const int ORIENTATION_AUTO_LANDSCAPE = 2;
    public const int ORIENTATION_PORTRAIT = 3;
    public const int ORIENTATION_PORTRAIT_UPSIDE_DOWN = 4;
    public const int ORIENTATION_AUTO_ALL = 5;

    private static bool booting;
    private static int _cachedOrientationMode = -1;

    private static bool IsMobilePlatform()
    {
        return Application.platform == RuntimePlatform.Android
            || Application.platform == RuntimePlatform.IPhonePlayer;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private static void ApplyMobileOrientationBeforeSplash()
    {
        if (!IsMobilePlatform()) return;
        ApplyMobileOrientationDirect(LoadMobileOrientationModeDirect());
    }

    private static int NormalizeOrientationMode(int mode)
    {
        if (mode == ORIENTATION_PORTRAIT || mode == ORIENTATION_PORTRAIT_UPSIDE_DOWN)
            return ORIENTATION_PORTRAIT;
        return ORIENTATION_AUTO_LANDSCAPE;
    }

    private static int LoadMobileOrientationModeDirect()
    {
        try
        {
            string hex = PlayerPrefs.GetString("mobileOrientationMode", string.Empty);
            if (!string.IsNullOrEmpty(hex) && hex.Length >= 2)
            {
                _cachedOrientationMode = NormalizeOrientationMode(System.Convert.ToInt32(hex.Substring(0, 2), 16));
                return _cachedOrientationMode;
            }
        }
        catch { }
        _cachedOrientationMode = ORIENTATION_AUTO_LANDSCAPE;
        return _cachedOrientationMode;
    }

    private static int LoadMobileOrientationMode()
    {
        _cachedOrientationMode = NormalizeOrientationMode(RMS.loadRMSInt("mobileOrientationMode"));
        return _cachedOrientationMode;
    }

    public static bool IsPortraitJ2meMode()
    {
        if (isPC || !IsMobilePlatform()) return false;
        if (_cachedOrientationMode < 0)
        {
            LoadMobileOrientationModeDirect();
        }
        return _cachedOrientationMode == ORIENTATION_PORTRAIT;
    }

    private void ScheduleUnlockAutoLandscape()
    {
        if (unlockAutoLandscapeCo != null)
        {
            StopCoroutine(unlockAutoLandscapeCo);
        }
        unlockAutoLandscapeCo = StartCoroutine(UnlockAutoLandscapeAfterRotate());
    }

    private IEnumerator UnlockAutoLandscapeAfterRotate()
    {
        for (int i = 0; i < 30; i++)
        {
            if (_cachedOrientationMode != ORIENTATION_AUTO_LANDSCAPE)
            {
                unlockAutoLandscapeCo = null;
                yield break;
            }
            if (Screen.width >= Screen.height)
            {
                break;
            }
            yield return null;
        }
        if (_cachedOrientationMode == ORIENTATION_AUTO_LANDSCAPE)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
        unlockAutoLandscapeCo = null;
    }

    private static void ApplyMobileOrientationDirect(int mode)
    {
        mode = NormalizeOrientationMode(mode);
        _cachedOrientationMode = mode;

        if (mode == ORIENTATION_PORTRAIT)
        {
            if (main != null && main.unlockAutoLandscapeCo != null)
            {
                main.StopCoroutine(main.unlockAutoLandscapeCo);
                main.unlockAutoLandscapeCo = null;
            }
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            Screen.orientation = ScreenOrientation.Portrait;
        }
        else
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            if (Screen.height > Screen.width)
            {
                // Ép quay sang ngang trước khi mở tự đảo trái/phải để Android không bị kẹt dọc
                Screen.orientation = ScreenOrientation.LandscapeLeft;
                if (main != null)
                {
                    main.ScheduleUnlockAutoLandscape();
                }
            }
            else
            {
                Screen.orientation = ScreenOrientation.AutoRotation;
            }
        }
    }

    public static int GetMobileOrientationMode()
    {
        return LoadMobileOrientationMode();
    }

    public static void ApplyMobileOrientation()
    {
        ApplyMobileOrientationDirect(LoadMobileOrientationMode());
    }

    public static void SetMobileOrientationMode(int mode)
    {
        if (MultiTabManager.IsResetting) return;
        int normalized = NormalizeOrientationMode(mode);
        _cachedOrientationMode = normalized;
        if (normalized != ORIENTATION_PORTRAIT)
        {
            J2meKeypadOverlay.ExitEditMode();
        }
        J2meKeypadOverlay.ReleaseAllKeys();
        RMS.saveRMSInt("mobileOrientationMode", normalized);
        PlayerPrefs.Save();
        ApplyMobileOrientationDirect(normalized);
    }

    private static bool IsScreenReadyForOrientationMode(int mode)
    {
        mode = NormalizeOrientationMode(mode);
        if (Screen.width <= 0 || Screen.height <= 0) return false;
        if (mode == ORIENTATION_PORTRAIT)
            return Screen.height >= Screen.width;
        return Screen.width >= Screen.height;
    }

    private void Start()
    {
        if (started || booting) return;

        if (Thread.CurrentThread.Name != "Main")
            Thread.CurrentThread.Name = "Main";

        mainThreadName = Thread.CurrentThread.Name;

        if (main == null)
            main = this;

        isPC = !IsMobilePlatform();
        isMayTinh = isPC;

        level = RMS.loadRMSInt("levelScreenKN");

        if (isPC)
        {
            int sw, sh;
            LoadPcResolution(out sw, out sh);
            ApplyPcResolution(sw, sh);
            StartCoroutine(BootWithAssetPackPc(sw, sh));
        }
        else
        {
            ApplyMobileOrientation();
            StartCoroutine(BootGameWhenMobileScreenReady());
        }
    }

    private IEnumerator BootWithAssetPackPc(int sw, int sh)
    {
        booting = true;
        for (int i = 0; i < 15 && (Screen.width != sw || Screen.height != sh); i++)
        {
            yield return null;
        }
        yield return StartCoroutine(GkkAssetPackManager.EnsurePackReadyCoroutine(BootGame));
    }

    private IEnumerator BootGameWhenPcScreenReady(int sw, int sh)
    {
        booting = true;
        for (int i = 0; i < 45 && (Screen.width != sw || Screen.height != sh); i++)
        {
            Screen.fullScreen = false;
            Screen.SetResolution(sw, sh, false);
            yield return null;
        }
        BootGame();
    }

    private IEnumerator BootGameWhenMobileScreenReady()
    {
        booting = true;
        int mode = LoadMobileOrientationMode();
        for (int i = 0; i < 45 && !IsScreenReadyForOrientationMode(mode); i++)
        {
            ApplyMobileOrientationDirect(mode);
            yield return null;
        }
        if (mode == ORIENTATION_AUTO_LANDSCAPE && Screen.width >= Screen.height)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
        yield return StartCoroutine(GkkAssetPackManager.EnsurePackReadyCoroutine(BootGame));
    }

    private void BootGame()
    {
        if (started) return;
        booting = false;

        if (iPhoneSettings.generation == iPhoneGeneration.iPodTouch4Gen)
            isIpod = true;

        QualitySettings.antiAliasing = 0;
        Camera mainCam = GetComponent<Camera>();
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.allowMSAA = false;
            mainCam.useOcclusionCulling = false;
            mainCam.cullingMask = 0;
        }

        Application.runInBackground = true;
        NsoFPS.ApplyLoaded();
        Time.maximumDeltaTime = 0.12f;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // Tắt hoàn toàn OnGUI layout để tiết kiệm CPU
        base.useGUILayout = false;

        isCompactDevice = detectCompactDevice();

        ScaleGUI.initScaleGUI();
        IMEI = SystemInfo.deviceUniqueIdentifier;

        g = new mGraphics();
        midlet = new GameMidlet();
        canvas = new GameCanvas();
        TileMap.loadTileMapArr();
        SplashScr.gI().switchToMe();
        Sound.init();
        GameScr.LoadAutoSettings();
        MultiTabManager.InitAfterMainBoot();

        // Tăng fixedDeltaTime để FixedUpdate không chạy quá thường (mặc định 0.02 = 50/s)
        // Đổi thành ~33ms = 30/s, đồng bộ với targetFrameRate
        Time.fixedDeltaTime = 0.033f;
        lastScreenW = Screen.width;
        lastScreenH = Screen.height;
        lastSafeArea = Screen.safeArea;
        lastPortraitJ2me = J2meKeypadOverlay.IsActive;
        started = true;
    }

    public static void SavePcResolution(int sw, int sh)
    {
        if (MultiTabManager.IsResetting) return;
        if (sw <= 0 || sh <= 0)
        {
            sw = 1024;
            sh = 600;
        }

        // KHÔNG dùng RMS.saveRMSInt cho width/height vì hàm đó chỉ lưu 1 byte.
        // 1024/1280/1440 sẽ bị tràn byte, lần mở sau đọc sai và game tự về size cũ/default.
        PlayerPrefs.SetInt("pc_screen_w", sw);
        PlayerPrefs.SetInt("pc_screen_h", sh);

        // Lưu thêm key Screenmanager của Unity để bản PC standalone không tự kéo về resolution cũ trước khi script chạy.
        PlayerPrefs.SetInt("Screenmanager Resolution Width_h182942802", sw);
        PlayerPrefs.SetInt("Screenmanager Resolution Height_h2627697771", sh);
        PlayerPrefs.SetInt("Screenmanager Is Fullscreen mode_h3981298716", 0);
        PlayerPrefs.SetInt("Screenmanager Fullscreen mode_h3630240806", 3);
        PlayerPrefs.Save();
    }

    public static void GetSavedPcResolution(out int sw, out int sh)
    {
        sw = PlayerPrefs.GetInt("pc_screen_w", -1);
        sh = PlayerPrefs.GetInt("pc_screen_h", -1);
        if (sw <= 0 || sh <= 0)
        {
            int oldW = RMS.loadRMSInt("screenW");
            int oldH = RMS.loadRMSInt("screenH");
            if (oldW >= 320 && oldH >= 240)
            {
                sw = oldW;
                sh = oldH;
            }
        }
        if (!IsValidPcResolution(sw, sh))
        {
            sw = 1024;
            sh = 600;
        }
    }

    public static void LoadPcResolution(out int sw, out int sh)
    {
        GetSavedPcResolution(out sw, out sh);
        SavePcResolution(sw, sh);
    }

    public static bool IsValidPcResolution(int sw, int sh)
    {
        return (sw == 480 && sh == 320)
            || (sw == 960 && sh == 640)
            || (sw == 1024 && sh == 600)
            || (sw == 1280 && sh == 720)
            || (sw == 1440 && sh == 810)
            || (sw == 1778 && sh == 1000);
    }

    public static void ApplyPcResolution(int sw, int sh)
    {
        if (!IsValidPcResolution(sw, sh))
        {
            sw = 1024;
            sh = 600;
        }
        SavePcResolution(sw, sh);
        Screen.fullScreen = false;
        Screen.SetResolution(sw, sh, false);
    }

    public void doClearRMS()
    {
        int num = RMS.loadRMSInt("lastZoomlevel");
        if (num != mGraphics.zoomLevel)
        {
            RMS.clearRMS();
            RMS.saveRMSInt("lastZoomlevel", mGraphics.zoomLevel);
            RMS.saveRMSInt("levelScreenKN", level);
            PlayerPrefs.Save();
        }
    }

    private void CheckScreenMetricsChanged()
    {
        int sw = Screen.width;
        int sh = Screen.height;
        if (sw <= 0 || sh <= 0) return;
        J2meKeypadOverlay.RefreshMetrics();
        bool portraitActive = J2meKeypadOverlay.IsActive;
        Rect sa = Screen.safeArea;
        bool sizeChanged = (sw != lastScreenW || sh != lastScreenH);
        bool portraitChanged = (portraitActive != lastPortraitJ2me);
        bool safeAreaChanged = !isPC && (
            Mathf.Abs(sa.x - lastSafeArea.x) >= 1f
            || Mathf.Abs(sa.y - lastSafeArea.y) >= 1f
            || Mathf.Abs(sa.width - lastSafeArea.width) >= 1f
            || Mathf.Abs(sa.height - lastSafeArea.height) >= 1f);
        if (sizeChanged || safeAreaChanged || portraitChanged)
        {
            lastScreenW = sw;
            lastScreenH = sh;
            lastSafeArea = sa;
            lastPortraitJ2me = portraitActive;
            if (!portraitActive)
            {
                J2meKeypadOverlay.ExitEditMode();
                J2meKeypadOverlay.ReleaseAllKeys();
            }
            gameViewportTouchId = -1;
            MultiTabManager.SyncScreenMetricsAllTabs();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            J2meKeypadOverlay.ReleaseAllKeys();
            gameViewportTouchId = -1;
            if (started && !MultiTabManager.IsResetting && isPC)
            {
                NsoFPS.SetBackgroundThrottle(true);
            }
            return;
        }
        if (!started || MultiTabManager.IsResetting) return;
        NsoFPS.SetBackgroundThrottle(false);
        NsoFPS.ReapplyRuntime();
        TileMap.InvalidateStaticTileCache();
        if (!isPC)
        {
            ApplyMobileOrientation();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            J2meKeypadOverlay.ReleaseAllKeys();
            gameViewportTouchId = -1;
            return;
        }
        if (!started || MultiTabManager.IsResetting) return;
        NsoFPS.ReapplyRuntime();
        TileMap.InvalidateStaticTileCache();
        if (!isPC)
        {
            ApplyMobileOrientation();
        }
    }

    // Update: mouse input + network drain — chạy đúng 1 lần/frame, KHÔNG dùng Event.current
    private void Update()
    {
        if (!started || canvas == null) return;
        CheckScreenMetricsChanged();
        J2meKeypadOverlay.UpdateInput();
        checkMouseInput();
        MultiTabManager.UpdateNetworkAll();
    }

    // FixedUpdate: game logic
    private void FixedUpdate()
    {
        if (!started || canvas == null) return;
        MultiTabManager.FixedUpdateAll();
        CustomVfxRenderer.TickEviction();
        updateCount++;
    }

    // LateUpdate: bake RenderTexture cache nền map tĩnh ngoài OnGUI trước Repaint
    private void LateUpdate()
    {
        if (!started || canvas == null) return;
        MultiTabManager.PrepareRenderCurrent();
    }

    private static int MapPcKeyCode(KeyCode kc)
    {
        if (Main.isPC)
        {
            if (kc == KeyCode.Escape && !TouchKeyLayout.IsEditing)
                return -22;
            if (kc == KeyCode.KeypadEnter)
                return -5;
        }
        return MyKeyMap.map(kc);
    }

    // OnGUI: render + keyboard (Event.current chỉ hợp lệ ở đây)
    private void OnGUI()
    {
        if (!started || canvas == null)
        {
            if (GkkAssetPackManager.IsDownloading)
            {
                GkkAssetPackManager.DrawDownloadOverlay();
            }
            return;
        }
        EventType type = Event.current.type;

        // Render current tab instance + Unity overlay.
        // APK/iOS nếu chặn bằng paintCount <= updateCount sẽ có frame Repaint không vẽ gì,
        // gây hiện tượng màn hình chớp/giật rất mạnh. Luôn vẽ ở mọi Repaint.
        if (type == EventType.Repaint)
        {
            MultiTabManager.PaintCurrent();
            J2meKeypadOverlay.DrawOverlay();
            paintCount++;
        }

        if (J2meKeypadOverlay.HandleGUIEvent())
        {
            Event.current.Use();
            return;
        }

        if (MultiTabManager.OnGUIOverlay())
        {
            Event.current.Use();
            return;
        }

        if (type == EventType.Repaint)
            return;

        // KeyDown
        if (type == EventType.KeyDown)
        {
            KeyCode kc = Event.current.keyCode;

            // PC chat dùng Event.current.character để nhận đủ Unicode/tiếng Việt có dấu.
            // Nếu đi qua MyKeyMap thì chỉ còn ASCII nên gõ Unikey sẽ mất dấu.
            if (Main.isPC && MultiTabManager.IsChatShow())
            {
                char ch = Event.current.character;
                if ((Event.current.control || Event.current.command) && kc == KeyCode.V)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.PasteChatText(GUIUtility.systemCopyBuffer);
                    Event.current.Use();
                    return;
                }
                if ((Event.current.control || Event.current.command) && kc != KeyCode.None
                    && kc != KeyCode.LeftControl && kc != KeyCode.RightControl
                    && kc != KeyCode.LeftCommand && kc != KeyCode.RightCommand)
                {
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.Return || kc == KeyCode.KeypadEnter)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.KeyPressed(-5);
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.Backspace)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.ChatKeyPressed(-8);
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.LeftArrow)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.ChatKeyPressed(14);
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.RightArrow)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.ChatKeyPressed(15);
                    Event.current.Use();
                    return;
                }
                if (ch >= ' ' && !char.IsControl(ch))
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.ChatKeyPressed((int)ch);
                    Event.current.Use();
                    return;
                }

                // Unity PC thường bắn thêm 1 event KeyDown chỉ có keyCode, character = 0.
                // Nếu để rơi xuống MyKeyMap/canvas.keyPressed thì GameScr sẽ ăn thêm 1 lần qua keyAsciiPress,
                // gây lỗi gõ 1 ký tự thành 2 ký tự: t -> tt.
                int mappedChatKey = MyKeyMap.map(kc);
                if ((mappedChatKey >= 32 && mappedChatKey <= 126) || kc == KeyCode.Minus || kc == KeyCode.Equals)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    Event.current.Use();
                    return;
                }
            }

            if (Main.isPC && MultiTabManager.HasFocusedPcTField())
            {
                char chField = Event.current.character;
                if ((Event.current.control || Event.current.command) && kc == KeyCode.V)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.PasteFocusedPcTField(GUIUtility.systemCopyBuffer);
                    Event.current.Use();
                    return;
                }
                if ((Event.current.control || Event.current.command) && kc != KeyCode.None
                    && kc != KeyCode.LeftControl && kc != KeyCode.RightControl
                    && kc != KeyCode.LeftCommand && kc != KeyCode.RightCommand)
                {
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.Backspace)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.FocusedPcTFieldKeyPressed(8);
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.LeftArrow)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.FocusedPcTFieldKeyPressed(14);
                    Event.current.Use();
                    return;
                }
                if (kc == KeyCode.RightArrow)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.FocusedPcTFieldKeyPressed(15);
                    Event.current.Use();
                    return;
                }
                if (chField >= ' ' && !char.IsControl(chField))
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    MultiTabManager.FocusedPcTFieldKeyPressed((int)chField);
                    Event.current.Use();
                    return;
                }

                int mappedFieldKey = MyKeyMap.map(kc);
                if ((mappedFieldKey >= 32 && mappedFieldKey <= 126) || kc == KeyCode.Minus || kc == KeyCode.Equals)
                {
                    MultiTabManager.SetKeyAsciiPress(0);
                    Event.current.Use();
                    return;
                }
            }

            int num = MapPcKeyCode(kc);
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                if (kc == KeyCode.Alpha2) num = 64;
                else if (kc == KeyCode.Minus) num = 95;
            }
            if (num != 0)
            {
                MultiTabManager.KeyPressed(num);
                if (Main.isPC && (kc == KeyCode.F1 || kc == KeyCode.F2 || kc == KeyCode.Escape))
                    Event.current.Use();
            }
        }

        // KeyUp
        if (type == EventType.KeyUp)
        {
            KeyCode kc2 = Event.current.keyCode;
            int num2 = MapPcKeyCode(kc2);
            if (num2 != 0)
            {
                MultiTabManager.KeyReleased(num2);
                if (Main.isPC && (kc2 == KeyCode.F1 || kc2 == KeyCode.F2 || kc2 == KeyCode.Escape))
                    Event.current.Use();
            }
        }
    }

    // Mouse / Touch input — dùng Input API thuần, không cần Event.current
    private void checkMouseInput()
    {
        if (J2meKeypadOverlay.IsEditing)
        {
            if (wasMouseDown)
            {
                wasMouseDown = false;
            }
            gameViewportTouchId = -1;
            return;
        }

        int zoom = MultiTabManager.GetActiveZoomLevel();

        // Chế độ Dọc (J2ME): tách hẳn touch vùng game phía trên với multi-touch bàn phím J2ME phía dưới
        if (J2meKeypadOverlay.IsActive)
        {
            float vpTop = J2meKeypadOverlay.GameViewportTopPx;
            float vpBottom = J2meKeypadOverlay.KeypadTopPx;

            if (Input.touchCount > 0)
            {
                wasMouseDown = false;
                if (gameViewportTouchId < 0)
                {
                    for (int i = 0; i < Input.touchCount; i++)
                    {
                        Touch t = Input.GetTouch(i);
                        if (t.phase != TouchPhase.Began) continue;
                        float guiY = Screen.height - t.position.y;
                        if (guiY < vpTop || guiY >= vpBottom) continue;
                        if (MultiTabManager.IsGuiPointOnOverlay(t.position.x, guiY)) continue;

                        gameViewportTouchId = t.fingerId;
                        int x = (int)(t.position.x / zoom);
                        int y = (int)((guiY - vpTop) / zoom);
                        MultiTabManager.PointerPressed(x, y);
                        lastMousePos.Set(x, y);
                        break;
                    }
                }
                else
                {
                    bool found = false;
                    for (int i = 0; i < Input.touchCount; i++)
                    {
                        Touch t = Input.GetTouch(i);
                        if (t.fingerId != gameViewportTouchId) continue;
                        found = true;
                        float guiY = Mathf.Clamp(Screen.height - t.position.y, vpTop, Mathf.Max(vpTop, vpBottom - 1f));
                        int x = (int)(t.position.x / zoom);
                        int y = (int)((guiY - vpTop) / zoom);
                        if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                        {
                            MultiTabManager.PointerDragged(x, y);
                            lastMousePos.Set(x, y);
                        }
                        else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                        {
                            MultiTabManager.PointerReleased(x, y);
                            gameViewportTouchId = -1;
                        }
                        break;
                    }
                    if (!found)
                    {
                        MultiTabManager.PointerReleased((int)lastMousePos.x, (int)lastMousePos.y);
                        gameViewportTouchId = -1;
                    }
                }
                return;
            }
            else if (gameViewportTouchId >= 0)
            {
                MultiTabManager.PointerReleased((int)lastMousePos.x, (int)lastMousePos.y);
                gameViewportTouchId = -1;
            }

            if (MultiTabManager.ShouldBlockGamePointer())
            {
                if (!Input.GetMouseButton(0) && !Input.GetMouseButtonDown(0))
                {
                    wasMouseDown = false;
                }
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mp = Input.mousePosition;
                float guiY = Screen.height - mp.y;
                if (guiY >= vpTop && guiY < vpBottom)
                {
                    int x = (int)(mp.x / zoom);
                    int y = (int)((guiY - vpTop) / zoom);
                    MultiTabManager.PointerPressed(x, y);
                    lastMousePos.Set(x, y);
                    wasMouseDown = true;
                }
            }
            else if (Input.GetMouseButton(0) && wasMouseDown)
            {
                Vector3 mp = Input.mousePosition;
                float guiY = Mathf.Clamp(Screen.height - mp.y, vpTop, Mathf.Max(vpTop, vpBottom - 1f));
                int x = (int)(mp.x / zoom);
                int y = (int)((guiY - vpTop) / zoom);
                MultiTabManager.PointerDragged(x, y);
                lastMousePos.Set(x, y);
            }
            if (Input.GetMouseButtonUp(0) && wasMouseDown)
            {
                Vector3 mp = Input.mousePosition;
                float guiY = Mathf.Clamp(Screen.height - mp.y, vpTop, Mathf.Max(vpTop, vpBottom - 1f));
                MultiTabManager.PointerReleased((int)(mp.x / zoom), (int)((guiY - vpTop) / zoom));
                wasMouseDown = false;
            }
            return;
        }

        gameViewportTouchId = -1;

        if (MultiTabManager.ShouldBlockGamePointer())
        {
            if (!Input.GetMouseButton(0) && !Input.GetMouseButtonDown(0))
            {
                wasMouseDown = false;
            }
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mp = Input.mousePosition;
            int x = (int)(mp.x / zoom);
            int y = (int)((Screen.height - mp.y) / zoom);
            MultiTabManager.PointerPressed(x, y);
            lastMousePos.Set(mp.x / zoom, mp.y / zoom);
            wasMouseDown = true;
        }
        else if (Input.GetMouseButton(0) && wasMouseDown)
        {
            Vector3 mp = Input.mousePosition;
            int x = (int)(mp.x / zoom);
            int y = (int)((Screen.height - mp.y) / zoom);
            MultiTabManager.PointerDragged(x, y);
            lastMousePos.Set(mp.x / zoom, mp.y / zoom);
        }
        if (Input.GetMouseButtonUp(0) && wasMouseDown)
        {
            Vector3 mp = Input.mousePosition;
            MultiTabManager.PointerReleased(
                (int)(mp.x / zoom),
                (int)((Screen.height - mp.y) / zoom));
            wasMouseDown = false;
        }
    }

    private void OnApplicationQuit()
    {
        Debug.Log("APP QUIT");
        GameCanvas.bRun = false;
        MultiTabManager.CloseAll();
        TileMap.ReleaseStaticTileCache();
        GkkQuadBatcher.ReleaseAll();
        GkkAssetPackManager.DisposeAll();
        Application.Quit();
    }

    public static void exit()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

    public static bool detectCompactDevice()
    {
        var gen = iPhoneSettings.generation;
        return gen != iPhoneGeneration.iPhone
            && gen != iPhoneGeneration.iPhone3G
            && gen != iPhoneGeneration.iPodTouch1Gen
            && gen != iPhoneGeneration.iPodTouch2Gen;
    }

    public static bool checkCanSendSMS()
    {
        var gen = iPhoneSettings.generation;
        return gen == iPhoneGeneration.iPhone3GS
            || gen == iPhoneGeneration.iPhone4
            || gen > iPhoneGeneration.iPodTouch4Gen;
    }
}
