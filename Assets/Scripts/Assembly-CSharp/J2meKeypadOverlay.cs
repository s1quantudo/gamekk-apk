using System;
using System.Globalization;
using System.Text;
using UnityEngine;

/// <summary>
/// Decoupled visual theme descriptor for Portrait J2ME Keypad.
/// Default preset: Design 06 — Hỏa Độn Làng Lá (Crimson Ember).
/// </summary>
public struct J2meKeypadTheme
{
    public string Name;
    public string BrandSubtitle;
    public string BrandMatrixTag;

    // Deck / Background palette
    public Color DeckBgTop;
    public Color DeckBgMid;
    public Color DeckBgBottom;
    public Color EmberHazeColor;
    public Color DeckVeinColor;
    public Color DividerLineColor;
    public Color SeamGlowColor;
    public Color HeaderBgLeft;
    public Color HeaderBgRight;
    public Color HeaderBorderColor;
    public Color HeaderTitleColor;
    public Color HeaderSubColor;
    public Color EmblemColor;

    // Key groups: normal (*, 0, 1..9), soft (L, R), combat (F), wings (←, →), pressed
    public Color NormalTop;
    public Color NormalBottom;
    public Color NormalRim;

    public Color SoftTop;
    public Color SoftBottom;
    public Color SoftRim;

    public Color CombatTop;
    public Color CombatBottom;
    public Color CombatRim;

    public Color WingsTop;
    public Color WingsBottom;
    public Color WingsRim;

    public Color PressedTop;
    public Color PressedBottom;
    public Color PressedRim;
    public Color PressedGlow;

    public Color KeyText;
    public Color KeySubText;
    public Color ShadowColor;
    public Color GuideColor;

    // Toolbar / Edit Mode palette
    public Color ToolbarBg;
    public Color ToolbarBorder;
    public Color ToolbarText;
    public Color ToolbarBtnBg;
    public Color ToolbarBtnBorder;
    public Color ToolbarActiveBg;
    public Color ToolbarActiveBorder;

    public static J2meKeypadTheme CreateHoaDonLangLa()
    {
        return new J2meKeypadTheme
        {
            Name           = "Hỏa Độn Làng Lá",
            BrandSubtitle  = "CRIMSON EMBER",
            BrandMatrixTag = "火 · KATON",

            // Exact RGBA values from design-06-spec.json + design-06.html
            DeckBgTop        = new Color(0.1294f, 0.1020f, 0.1020f, 1.00f), // #211A1A
            DeckBgMid        = new Color(0.0902f, 0.0745f, 0.0784f, 1.00f), // #171314 basalt
            DeckBgBottom     = new Color(0.0745f, 0.0588f, 0.0627f, 1.00f), // #130F10
            EmberHazeColor   = new Color(0.4510f, 0.2000f, 0.1333f, 0.44f), // #733322 ember haze
            DeckVeinColor    = new Color(0.4157f, 0.3176f, 0.2902f, 0.07f), // #6A514A diagonal basalt vein
            DividerLineColor = new Color(0.6941f, 0.3529f, 0.2510f, 1.00f), // #B15A40 upper seam
            SeamGlowColor    = new Color(1.0000f, 0.4863f, 0.2706f, 0.72f), // #FF7C45 hot ember
            HeaderBgLeft     = new Color(0.1647f, 0.1059f, 0.1059f, 0.78f), // #2A1B1B
            HeaderBgRight    = new Color(0.1294f, 0.1098f, 0.1137f, 0.45f), // #211C1D
            HeaderBorderColor= new Color(0.3765f, 0.2588f, 0.2196f, 0.62f), // #604238
            HeaderTitleColor = new Color(0.9765f, 0.9294f, 0.8784f, 1.00f), // #F9EDE0 highlight
            HeaderSubColor   = new Color(0.8745f, 0.6353f, 0.5451f, 0.90f), // #DFA28B
            EmblemColor      = new Color(1.0000f, 0.5059f, 0.3176f, 1.00f), // #FF8151

            NormalTop        = new Color(0.2353f, 0.2039f, 0.2039f, 1.00f), // #3C3434
            NormalBottom     = new Color(0.1686f, 0.1490f, 0.1529f, 1.00f), // #2B2627
            NormalRim        = new Color(0.4392f, 0.3490f, 0.3412f, 1.00f), // #705957

            SoftTop          = new Color(0.3451f, 0.2157f, 0.1922f, 1.00f), // #583731
            SoftBottom       = new Color(0.2157f, 0.1529f, 0.1412f, 1.00f), // #372724
            SoftRim          = new Color(0.4392f, 0.3490f, 0.3412f, 1.00f), // #705957

            CombatTop        = new Color(0.7725f, 0.2902f, 0.1608f, 1.00f), // #C54A29
            CombatBottom     = new Color(0.5098f, 0.1725f, 0.1294f, 1.00f), // #822C21
            CombatRim        = new Color(1.0000f, 0.6510f, 0.4275f, 1.00f), // #FFA66D glow

            WingsTop         = new Color(0.4039f, 0.2000f, 0.1725f, 1.00f), // #67332C
            WingsBottom      = new Color(0.2784f, 0.1608f, 0.1529f, 1.00f), // #472927
            WingsRim         = new Color(1.0000f, 0.4863f, 0.2706f, 1.00f), // #FF7C45 hot

            PressedTop       = new Color(0.4784f, 0.1725f, 0.0980f, 1.00f), // #7A2C19
            PressedBottom    = new Color(0.5098f, 0.1725f, 0.1294f, 1.00f), // #822C21
            PressedRim       = new Color(1.0000f, 0.6510f, 0.4275f, 1.00f), // #FFA66D
            PressedGlow      = new Color(1.0000f, 0.4863f, 0.2706f, 0.78f), // #FF7C45CC

            KeyText          = new Color(0.9765f, 0.9294f, 0.8784f, 1.00f), // #F9EDE0
            KeySubText       = new Color(1.0000f, 0.8863f, 0.7922f, 0.92f), // #FFE2CA
            ShadowColor      = new Color(0.0510f, 0.0392f, 0.0431f, 0.95f), // #0D0A0B
            GuideColor       = new Color(1.0000f, 0.8118f, 0.3765f, 1.00f), // #FFCF60

            ToolbarBg        = new Color(0.1294f, 0.0980f, 0.1059f, 0.96f), // #21191BF5
            ToolbarBorder    = new Color(0.7490f, 0.4863f, 0.3725f, 0.95f), // #BF7C5F
            ToolbarText      = new Color(1.0000f, 0.7765f, 0.5608f, 1.00f), // #FFC68F
            ToolbarBtnBg     = new Color(0.1412f, 0.1137f, 0.1176f, 0.96f), // #241D1E
            ToolbarBtnBorder = new Color(0.5922f, 0.4549f, 0.4078f, 0.92f), // #977468
            ToolbarActiveBg  = new Color(0.4941f, 0.1922f, 0.1294f, 0.98f), // #7E3121
            ToolbarActiveBorder = new Color(1.0000f, 0.6000f, 0.4275f, 1.00f), // #FF996D
        };
    }
}

/// <summary>
/// Portrait J2ME Split-Screen Viewport Manager + 16-Key Multi-Touch Virtual Keypad
/// styled with Design 06 — Hỏa Độn Làng Lá (Crimson Ember), featuring procedural
/// volcanic basalt deck, chamfered ember keys, true multi-touch, and Smart Snap Editor.
/// </summary>
public static class J2meKeypadOverlay
{
    public const int KEY_COUNT = 16;

    public enum KeyGroup
    {
        Normal = 0,
        Soft = 1,
        Combat = 2,
        Wings = 3,
    }

    private struct KeyDef
    {
        public string Label;
        public string SubLabel;
        public string DisplayName;
        public int KeyCode;
        public KeyGroup Group;
        public float DefNx;
        public float DefNy;
        public float DefNw;
        public float DefNh;
    }

    private struct KeyLayoutState
    {
        public float Nx;     // normalized center X within KeyCanvasRect [0..1]
        public float Ny;     // normalized center Y within KeyCanvasRect [0..1]
        public float Scale;  // per-key scale multiplier [0.70..1.40]
    }

    // 16-key coordinates normalized inside _keyCanvasRect [0..1] (tight under game viewport, clear gap above bottom gear icon)
    // Row 1: L, *, F, 0, R
    // Row 2: 1, 2, 3
    // Row 3: ←, 4, 5, 6, →
    // Row 4: 7, 8, 9
    private static readonly KeyDef[] KeyDefs = new KeyDef[KEY_COUNT]
    {
        // Row 1 (0..4)
        new KeyDef { Label = "L",  SubLabel = "F1",   DisplayName = "Trái",       KeyCode = -21, Group = KeyGroup.Soft,   DefNx = 0.1060f, DefNy = 0.1250f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "*",  SubLabel = "",     DisplayName = "Sao / HP",   KeyCode = 42,  Group = KeyGroup.Normal, DefNx = 0.3070f, DefNy = 0.1250f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "F",  SubLabel = "ĐÁNH", DisplayName = "Đánh / OK",  KeyCode = -5,  Group = KeyGroup.Combat, DefNx = 0.5000f, DefNy = 0.1250f, DefNw = 0.188f, DefNh = 0.2240f },
        new KeyDef { Label = "0",  SubLabel = "",     DisplayName = "Chat",       KeyCode = 48,  Group = KeyGroup.Normal, DefNx = 0.6930f, DefNy = 0.1250f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "R",  SubLabel = "F2",   DisplayName = "Phải",       KeyCode = -22, Group = KeyGroup.Soft,   DefNx = 0.8940f, DefNy = 0.1250f, DefNw = 0.172f, DefNh = 0.2080f },

        // Row 2 (5..7)
        new KeyDef { Label = "1",  SubLabel = "",     DisplayName = "Nhảy trái",  KeyCode = 49,  Group = KeyGroup.Normal, DefNx = 0.3070f, DefNy = 0.3750f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "2",  SubLabel = "",     DisplayName = "Lên / Nhảy", KeyCode = 50,  Group = KeyGroup.Normal, DefNx = 0.5000f, DefNy = 0.3750f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "3",  SubLabel = "",     DisplayName = "Nhảy phải",  KeyCode = 51,  Group = KeyGroup.Normal, DefNx = 0.6930f, DefNy = 0.3750f, DefNw = 0.172f, DefNh = 0.2080f },

        // Row 3 (8..12)
        new KeyDef { Label = "←",  SubLabel = "",     DisplayName = "Qua trái",   KeyCode = -3,  Group = KeyGroup.Wings,  DefNx = 0.1060f, DefNy = 0.6250f, DefNw = 0.188f, DefNh = 0.2440f },
        new KeyDef { Label = "4",  SubLabel = "",     DisplayName = "Trái",       KeyCode = 52,  Group = KeyGroup.Normal, DefNx = 0.3070f, DefNy = 0.6250f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "5",  SubLabel = "",     DisplayName = "Giữa / OK",  KeyCode = 53,  Group = KeyGroup.Normal, DefNx = 0.5000f, DefNy = 0.6250f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "6",  SubLabel = "",     DisplayName = "Phải",       KeyCode = 54,  Group = KeyGroup.Normal, DefNx = 0.6930f, DefNy = 0.6250f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "→",  SubLabel = "",     DisplayName = "Qua phải",   KeyCode = -4,  Group = KeyGroup.Wings,  DefNx = 0.8940f, DefNy = 0.6250f, DefNw = 0.188f, DefNh = 0.2440f },

        // Row 4 (13..15)
        new KeyDef { Label = "7",  SubLabel = "",     DisplayName = "Skill 1",    KeyCode = 55,  Group = KeyGroup.Normal, DefNx = 0.3070f, DefNy = 0.8750f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "8",  SubLabel = "",     DisplayName = "Xuống / SK2",KeyCode = 56,  Group = KeyGroup.Normal, DefNx = 0.5000f, DefNy = 0.8750f, DefNw = 0.172f, DefNh = 0.2080f },
        new KeyDef { Label = "9",  SubLabel = "",     DisplayName = "Skill 3",    KeyCode = 57,  Group = KeyGroup.Normal, DefNx = 0.6930f, DefNy = 0.8750f, DefNw = 0.172f, DefNh = 0.2080f },
    };

    private const string PREF_LAYOUT_KEY = "j2me_pad_layout_ember06_v2";
    private const float MIN_KEY_SCALE = 0.70f;
    private const float MAX_KEY_SCALE = 1.40f;
    private const float MIN_OPACITY = 0.25f;
    private const float MAX_OPACITY = 1.00f;
    private const float VIEWPORT_USABLE_RATIO = 0.62f;
    private const float GRID_STEP = 0.04f; // 4% grid matching design-06-spec.json
    private const int MAX_FINGERS = 10;

    public static J2meKeypadTheme ActiveTheme = J2meKeypadTheme.CreateHoaDonLangLa();

    // Viewport & Keypad pixel metrics (GUI coordinates: Y=0 at top of screen)
    public static bool IsActive { get; private set; }
    public static bool IsEditing { get; private set; }
    public static int GameViewportTopPx { get; private set; }
    public static int GameViewportHeightPx { get; private set; }
    public static Rect GameViewportRect { get; private set; }
    public static int KeypadTopPx { get; private set; }
    public static int KeypadHeightPx { get; private set; }
    public static int KeypadSafeBottomPx { get; private set; }

    private static Rect _headerRect;
    private static Rect _editToggleBtnRect;
    private static Rect _keyCanvasRect;
    private static readonly Rect[] _keyRects = new Rect[KEY_COUNT];

    // Persisted layout state
    private static bool _layoutLoaded;
    private static readonly KeyLayoutState[] _layout = new KeyLayoutState[KEY_COUNT];
    private static float _keypadOpacity = 1.00f;
    private static bool _smartSnapEnabled = true;
    private static bool _gridSnapEnabled = false;

    // Zero-GC multi-touch tracking
    private static readonly int[] _fingerIds = new int[MAX_FINGERS];
    private static readonly int[] _fingerKeyIdx = new int[MAX_FINGERS];
    private static int _activeFingerCount;
    private static int _mouseKeyIdx = -1;
    private static readonly int[] _keyHoldCount = new int[KEY_COUNT];
    private static readonly bool[] _keyIsDown = new bool[KEY_COUNT];
    private static readonly int[] _nextFingerIds = new int[MAX_FINGERS];
    private static readonly int[] _nextFingerKeys = new int[MAX_FINGERS];
    private static readonly int[] _nextHoldCount = new int[KEY_COUNT];

    // Hold '*' >= 0.5s + digit '1'..'9' -> switch/open Tab 1..Tab 9
    private const int KEY_STAR_IDX = 1;
    private const double STAR_HOLD_ACTIVATE_SEC = 0.50d;
    private static bool _starComboActive;
    private static bool _starComboConsumed;
    private static double _starDownTime;
    private static readonly bool[] _digitSuppressed = new bool[KEY_COUNT];
    private static GUIStyle _tabCornerStyle;

    private static int GetDigitTabIndex(int keyIdx)
    {
        int kc = KeyDefs[keyIdx].KeyCode;
        return (kc >= 49 && kc <= 57) ? (kc - 49) : -1;
    }

    // Edit mode state
    private static int _selectedKeyIdx = 2; // default select 'F'
    private static bool _editDragging;
    private static Vector2 _editDragOffset;
    private static bool _hasSnapGuideX;
    private static float _snapGuideX;
    private static bool _snapGuideXIsCenter;
    private static bool _hasSnapGuideY;
    private static float _snapGuideY;
    private static bool _snapGuideYIsCenter;
    private static double _lastToggleTime;

    // Cached procedural GPU textures & GUIStyles
    private static Texture2D _whiteTex;
    private static Texture2D _deckBackdropTex;
    private static Texture2D _seamGlowTex;
    private static Texture2D _flameEmblemTex;
    private static Texture2D _gearIconTex;
    private static Texture2D _heatVentTex;
    private static Texture2D _keyShadowTex;
    private static Texture2D _keyPressedGlowTex;
    private static Texture2D _keyNormalTex;
    private static Texture2D _keySoftTex;
    private static Texture2D _keyCombatTex;
    private static Texture2D _keyWingsTex;
    private static Texture2D _keyPressedTex;
    private static Texture2D _keySelectedRingTex;

    private static GUIStyle _labelStyle;
    private static GUIStyle _subLabelStyle;
    private static GUIStyle _headerTitleStyle;
    private static GUIStyle _headerSubStyle;
    private static GUIStyle _matrixStyle;
    private static GUIStyle _btnStyle;
    private static GUIStyle _tagStyle;
    private static GUIStyle _stampStyle;
    private static int _lastStyleWidth = -1;
    private static int _metricsW = -1;
    private static int _metricsH = -1;
    private static Rect _metricsSafeArea;
    private static int _metricsZoom = -1;
    private static bool _metricsMode;

    static J2meKeypadOverlay()
    {
        ResetDefaultsInternal();
        for (int i = 0; i < MAX_FINGERS; i++)
        {
            _fingerIds[i] = -1;
            _fingerKeyIdx[i] = -1;
        }
    }

    private static void ResetDefaultsInternal()
    {
        for (int i = 0; i < KEY_COUNT; i++)
        {
            _layout[i].Nx = KeyDefs[i].DefNx;
            _layout[i].Ny = KeyDefs[i].DefNy;
            _layout[i].Scale = 1.0f;
        }
        _keypadOpacity = 1.00f;
        _smartSnapEnabled = true;
        _gridSnapEnabled = false;
    }

    private static void EnsureLayoutLoaded()
    {
        if (_layoutLoaded) return;
        _layoutLoaded = true;
        ResetDefaultsInternal();
        try
        {
            string raw = PlayerPrefs.GetString(PREF_LAYOUT_KEY, string.Empty);
            if (string.IsNullOrEmpty(raw)) return;
            string[] parts = raw.Split('|');
            if (parts.Length < 5 || parts[0] != "v1") return;
            if (float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float op))
                _keypadOpacity = Mathf.Clamp(op, MIN_OPACITY, MAX_OPACITY);
            _smartSnapEnabled = (parts[2] == "1");
            _gridSnapEnabled = (parts[3] == "1");

            string[] items = parts[4].Split(';');
            int count = Mathf.Min(items.Length, KEY_COUNT);
            for (int i = 0; i < count; i++)
            {
                string[] nums = items[i].Split(',');
                if (nums.Length < 3) continue;
                if (float.TryParse(nums[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float nx)
                    && float.TryParse(nums[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float ny)
                    && float.TryParse(nums[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float sc))
                {
                    _layout[i].Nx = Mathf.Clamp(nx, 0.04f, 0.96f);
                    _layout[i].Ny = Mathf.Clamp(ny, 0.04f, 0.96f);
                    _layout[i].Scale = Mathf.Clamp(sc, MIN_KEY_SCALE, MAX_KEY_SCALE);
                }
            }
        }
        catch { }
    }

    private static void SaveLayout()
    {
        if (X6Manager.IsResetting) return;
        try
        {
            var sb = new StringBuilder(384);
            sb.Append("v1|");
            sb.Append(_keypadOpacity.ToString("0.00", CultureInfo.InvariantCulture));
            sb.Append('|');
            sb.Append(_smartSnapEnabled ? '1' : '0');
            sb.Append('|');
            sb.Append(_gridSnapEnabled ? '1' : '0');
            sb.Append('|');
            for (int i = 0; i < KEY_COUNT; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(_layout[i].Nx.ToString("0.0000", CultureInfo.InvariantCulture));
                sb.Append(',');
                sb.Append(_layout[i].Ny.ToString("0.0000", CultureInfo.InvariantCulture));
                sb.Append(',');
                sb.Append(_layout[i].Scale.ToString("0.00", CultureInfo.InvariantCulture));
            }
            PlayerPrefs.SetString(PREF_LAYOUT_KEY, sb.ToString());
            PlayerPrefs.Save();
        }
        catch { }
    }

    public static void RefreshMetrics()
    {
        EnsureLayoutLoaded();

        int sw = Screen.width;
        int sh = Screen.height;
        bool wantPortrait = Main.IsPortraitJ2meMode();
        bool active = wantPortrait && sw > 0 && sh > sw;
        int zoom = Mathf.Max(1, X6Manager.GetActiveZoomLevel());
        Rect sa = Screen.safeArea;

        if (_metricsW == sw && _metricsH == sh && _metricsZoom == zoom && _metricsMode == active
            && Mathf.Abs(sa.yMin - _metricsSafeArea.yMin) < 1f
            && Mathf.Abs(sa.yMax - _metricsSafeArea.yMax) < 1f)
        {
            RecomputeKeyRects();
            return;
        }

        _metricsW = sw;
        _metricsH = sh;
        _metricsZoom = zoom;
        _metricsMode = active;
        _metricsSafeArea = sa;

        IsActive = active;
        if (!active)
        {
            GameViewportTopPx = 0;
            GameViewportHeightPx = sh;
            GameViewportRect = new Rect(0f, 0f, sw, sh);
            KeypadTopPx = sh;
            KeypadHeightPx = 0;
            KeypadSafeBottomPx = 0;
            return;
        }

        // Vùng né tai thỏ / đục lỗ phía trên -> làm thanh Tab nền kín (hình chữ nhật đứng + dấu cộng)
        int rawTopInset = Mathf.Max(0, Mathf.RoundToInt(sh - sa.yMax));
        int minTopBar = Mathf.Clamp(Mathf.RoundToInt(zoom * 24f), 48, 128);
        int topInset = Mathf.Max(rawTopInset, minTopBar);
        int bottomInset = Mathf.Max(0, Mathf.RoundToInt(sa.yMin));
        int usableH = Mathf.Max(200, sh - topInset - bottomInset);

        int rawVpH = Mathf.RoundToInt(usableH * VIEWPORT_USABLE_RATIO);
        int minVpH = Mathf.RoundToInt(usableH * 0.54f);
        int maxVpH = Mathf.RoundToInt(usableH * 0.66f);
        int vpH = Mathf.Clamp(rawVpH, minVpH, maxVpH);
        vpH = Mathf.Max(zoom * 160, (vpH / zoom) * zoom);
        if (topInset + vpH > sh - bottomInset - 190)
        {
            vpH = Mathf.Max(zoom * 120, ((sh - bottomInset - 190 - topInset) / zoom) * zoom);
        }

        GameViewportTopPx = topInset;
        GameViewportHeightPx = vpH;
        GameViewportRect = new Rect(0f, topInset, sw, vpH);
        KeypadTopPx = topInset + vpH;
        KeypadHeightPx = Mathf.Max(0, sh - KeypadTopPx);
        KeypadSafeBottomPx = bottomInset;

        float usableDeckH = Mathf.Max(180f, sh - bottomInset - KeypadTopPx);
        _headerRect = Rect.zero;

        // Nút bánh răng ⚙ dịch lên gần ngay phía dưới phím 8 (vẫn giữ khe thoáng gọn, xa thanh cử chỉ đáy)
        float padTop = Mathf.Clamp(usableDeckH * 0.018f, 5f, 12f);
        float padBot = Mathf.Clamp(usableDeckH * 0.042f, 16f, 34f);
        float gearH = Mathf.Clamp(Mathf.Round(usableDeckH * 0.092f), 34f, 52f);
        float gearW = Mathf.Clamp(Mathf.Round(gearH * 1.25f), 44f, 68f);
        float gearGap = Mathf.Clamp(Mathf.Round(usableDeckH * 0.015f), 6f, 14f);

        float canvasTop = KeypadTopPx + padTop;
        float maxGearTop = (sh - bottomInset - padBot) - gearH;
        float canvasH = Mathf.Max(120f, (maxGearTop - gearGap) - canvasTop);
        _keyCanvasRect = new Rect(0f, canvasTop, sw, canvasH);

        RecomputeKeyRects();

        // Neo trực tiếp sát dưới đáy phím số 8 (index 14) cho gần và cân đối
        float key8Bottom = (_keyRects != null && _keyRects.Length > 14 && _keyRects[14].height > 0f)
            ? _keyRects[14].yMax
            : _keyCanvasRect.yMax;
        float gearTop = Mathf.Min(sh - bottomInset - 6f - gearH, key8Bottom + gearGap);
        _editToggleBtnRect = new Rect((sw - gearW) * 0.5f, gearTop, gearW, gearH);
    }

    private static void RecomputeKeyRects()
    {
        if (!IsActive) return;
        float cw = _keyCanvasRect.width;
        float ch = _keyCanvasRect.height;
        float ox = _keyCanvasRect.x;
        float oy = _keyCanvasRect.y;

        for (int i = 0; i < KEY_COUNT; i++)
        {
            float sc = _layout[i].Scale;
            float kw = KeyDefs[i].DefNw * cw * sc;
            float kh = KeyDefs[i].DefNh * ch * sc;
            kw = Mathf.Clamp(kw, 36f, cw * 0.45f);
            kh = Mathf.Clamp(kh, 36f, ch * 0.45f);
            float cx = ox + _layout[i].Nx * cw;
            float cy = oy + _layout[i].Ny * ch;
            float rx = Mathf.Clamp(cx - kw * 0.5f, ox, ox + cw - kw);
            float ry = Mathf.Clamp(cy - kh * 0.5f, oy, oy + ch - kh);
            _keyRects[i] = new Rect(rx, ry, kw, kh);
        }
    }

    public static void EnterEditMode()
    {
        if (!IsActive || IsEditing) return;
        ReleaseAllKeys();
        IsEditing = true;
        _editDragging = false;
        _hasSnapGuideX = false;
        _hasSnapGuideY = false;
    }

    public static void ExitEditMode()
    {
        if (!IsEditing) return;
        IsEditing = false;
        _editDragging = false;
        _hasSnapGuideX = false;
        _hasSnapGuideY = false;
        SaveLayout();
    }

    public static void ReleaseAllKeys()
    {
        _activeFingerCount = 0;
        _mouseKeyIdx = -1;
        for (int i = 0; i < MAX_FINGERS; i++)
        {
            _fingerIds[i] = -1;
            _fingerKeyIdx[i] = -1;
        }
        _starComboActive = false;
        _starComboConsumed = false;
        for (int k = 0; k < KEY_COUNT; k++)
        {
            _keyHoldCount[k] = 0;
            bool wasSuppressed = _digitSuppressed[k];
            _digitSuppressed[k] = false;
            if (_keyIsDown[k])
            {
                _keyIsDown[k] = false;
                if (k != KEY_STAR_IDX && !wasSuppressed)
                {
                    X6Manager.KeyReleased(KeyDefs[k].KeyCode);
                }
            }
        }
    }

    private static int HitTestKey(float guiX, float guiY)
    {
        if (guiY < _keyCanvasRect.y - 6f || guiY >= _editToggleBtnRect.y - 3f) return -1;
        if (_editToggleBtnRect.Contains(new Vector2(guiX, guiY))) return -1;
        int bestIdx = -1;
        float bestDistSq = float.MaxValue;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            Rect r = _keyRects[i];
            if (guiX >= r.x - 4f && guiX <= r.xMax + 4f && guiY >= r.y - 4f && guiY <= r.yMax + 4f)
            {
                float dx = guiX - (r.x + r.width * 0.5f);
                float dy = guiY - (r.y + r.height * 0.5f);
                float d2 = dx * dx + dy * dy;
                if (d2 < bestDistSq)
                {
                    bestDistSq = d2;
                    bestIdx = i;
                }
            }
        }
        return bestIdx;
    }

    /// <summary>
    /// Called once per frame in Main.Update(). Zero-GC true multi-touch input dispatcher.
    /// </summary>
    public static void UpdateInput()
    {
        if (!IsActive || IsEditing || TouchScreenKeyboard.visible)
        {
            ReleaseAllKeys();
            return;
        }

        for (int k = 0; k < KEY_COUNT; k++) _nextHoldCount[k] = 0;

        int tc = Input.touchCount;
        if (tc > 0)
        {
            _mouseKeyIdx = -1;
            int nextCount = 0;
            for (int i = 0; i < tc && nextCount < MAX_FINGERS; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;

                float gx = t.position.x;
                float gy = Screen.height - t.position.y;

                bool alreadyOwned = false;
                for (int f = 0; f < _activeFingerCount; f++)
                {
                    if (_fingerIds[f] == t.fingerId)
                    {
                        alreadyOwned = true;
                        break;
                    }
                }

                if (!alreadyOwned && (t.phase != TouchPhase.Began || gy < _keyCanvasRect.y - 4f))
                    continue;

                int hit = HitTestKey(gx, gy);
                _nextFingerIds[nextCount] = t.fingerId;
                _nextFingerKeys[nextCount] = hit;
                nextCount++;
                if (hit >= 0) _nextHoldCount[hit]++;
            }

            _activeFingerCount = nextCount;
            for (int i = 0; i < nextCount; i++)
            {
                _fingerIds[i] = _nextFingerIds[i];
                _fingerKeyIdx[i] = _nextFingerKeys[i];
            }
        }
        else
        {
            _activeFingerCount = 0;
            if (Input.GetMouseButton(0))
            {
                Vector3 mp = Input.mousePosition;
                float gx = mp.x;
                float gy = Screen.height - mp.y;
                if (Input.GetMouseButtonDown(0))
                {
                    _mouseKeyIdx = (gy >= _keyCanvasRect.y - 4f) ? HitTestKey(gx, gy) : -1;
                }
                else if (_mouseKeyIdx >= 0)
                {
                    _mouseKeyIdx = HitTestKey(gx, gy);
                }
                if (_mouseKeyIdx >= 0) _nextHoldCount[_mouseKeyIdx] = 1;
            }
            else
            {
                _mouseKeyIdx = -1;
            }
        }

        // 1. Xử lý phím '*': giữ đủ 0.5s mới kích hoạt chế độ chọn Tab1..Tab9
        bool starNowDown = _nextHoldCount[KEY_STAR_IDX] > 0;
        bool starWasDown = _keyIsDown[KEY_STAR_IDX];
        _keyHoldCount[KEY_STAR_IDX] = _nextHoldCount[KEY_STAR_IDX];
        if (starNowDown && !starWasDown)
        {
            _keyIsDown[KEY_STAR_IDX] = true;
            _starComboActive = false;
            _starComboConsumed = false;
            _starDownTime = Time.realtimeSinceStartupAsDouble;
        }
        else if (starNowDown && starWasDown && !_starComboActive)
        {
            if (Time.realtimeSinceStartupAsDouble - _starDownTime >= STAR_HOLD_ACTIVATE_SEC)
            {
                _starComboActive = true;
                X6Manager.ShowHintToast("Chọn phím 1-9 để mở Tab 1 - Tab 9", 1.0d);
            }
        }

        // 2. Xử lý tất cả các phím còn lại (chỉ kích hoạt chuyển Tab khi đã giữ '*' >= 0.5s)
        for (int k = 0; k < KEY_COUNT; k++)
        {
            if (k == KEY_STAR_IDX) continue;
            bool nowDown = _nextHoldCount[k] > 0;
            bool wasDown = _keyIsDown[k];
            _keyHoldCount[k] = _nextHoldCount[k];
            if (nowDown && !wasDown)
            {
                _keyIsDown[k] = true;
                int digitTab = GetDigitTabIndex(k);
                if (starNowDown && _starComboActive && digitTab >= 0)
                {
                    _digitSuppressed[k] = true;
                    _starComboConsumed = true;
                    X6Manager.SwitchTabFromHotkey(digitTab);
                }
                else
                {
                    _digitSuppressed[k] = false;
                    X6Manager.KeyPressed(KeyDefs[k].KeyCode);
                }
            }
            else if (!nowDown && wasDown)
            {
                _keyIsDown[k] = false;
                if (_digitSuppressed[k])
                {
                    _digitSuppressed[k] = false;
                }
                else
                {
                    X6Manager.KeyReleased(KeyDefs[k].KeyCode);
                }
            }
        }

        // 3. Nhả phím '*': nếu nhả trước 0.5s (chưa kích hoạt chế độ Tab) thì gửi phím '*' bình thường vào game
        if (!starNowDown && starWasDown)
        {
            _keyIsDown[KEY_STAR_IDX] = false;
            bool wasActive = _starComboActive;
            bool consumed = _starComboConsumed;
            _starComboActive = false;
            _starComboConsumed = false;
            if (!wasActive && !consumed)
            {
                X6Manager.KeyPressed(KeyDefs[KEY_STAR_IDX].KeyCode);
                X6Manager.KeyReleased(KeyDefs[KEY_STAR_IDX].KeyCode);
            }
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Edit Mode GUI Events (Header toggle + Edit Toolbar + Smart Snap Dragging)
    // ─────────────────────────────────────────────────────────────────────────

    private static Rect GetEditToolbarRect()
    {
        float pad = Mathf.Clamp(Screen.width * 0.02f, 8f, 24f);
        float barH = Mathf.Clamp(Screen.width * 0.23f, 134f, 246f);
        float y = Mathf.Max(GameViewportTopPx + 6f, KeypadTopPx - barH - 4f);
        return new Rect(pad, y, Screen.width - pad * 2f, barH);
    }

    private static void ComputeEditToolbarButtons(
        Rect bar,
        out Rect titleRect, out Rect btnDone,
        out Rect btnSnap, out Rect btnGrid, out Rect btnCenterOne, out Rect btnCenterAll,
        out Rect btnSizeMinus, out Rect btnSizePlus, out Rect btnOpMinus, out Rect btnOpPlus, out Rect btnReset)
    {
        float pad = Mathf.Clamp(bar.width * 0.018f, 8f, 18f);
        float gap = Mathf.Clamp(bar.width * 0.012f, 5f, 12f);
        float innerW = bar.width - pad * 2f;
        float rowH = (bar.height - pad * 2f - gap * 2f) / 3f;

        float y0 = bar.y + pad;
        float y1 = y0 + rowH + gap;
        float y2 = y1 + rowH + gap;

        // Row 0: Selected key info + Done
        float doneW = innerW * 0.28f;
        titleRect = new Rect(bar.x + pad, y0, innerW - doneW - gap, rowH);
        btnDone   = new Rect(bar.x + pad + innerW - doneW, y0, doneW, rowH);

        // Row 1: Dính, Hít lưới, Giữa phím, Giữa cụm
        float w1 = (innerW - gap * 3f) / 4f;
        btnSnap      = new Rect(bar.x + pad, y1, w1, rowH);
        btnGrid      = new Rect(bar.x + pad + (w1 + gap), y1, w1, rowH);
        btnCenterOne = new Rect(bar.x + pad + (w1 + gap) * 2f, y1, w1, rowH);
        btnCenterAll = new Rect(bar.x + pad + (w1 + gap) * 3f, y1, w1, rowH);

        // Row 2: Cỡ -, Cỡ +, Mờ -, Đậm +, Mặc định
        float w2 = (innerW - gap * 4f) / 5f;
        btnSizeMinus = new Rect(bar.x + pad, y2, w2, rowH);
        btnSizePlus  = new Rect(bar.x + pad + (w2 + gap), y2, w2, rowH);
        btnOpMinus   = new Rect(bar.x + pad + (w2 + gap) * 2f, y2, w2, rowH);
        btnOpPlus    = new Rect(bar.x + pad + (w2 + gap) * 3f, y2, w2, rowH);
        btnReset     = new Rect(bar.x + pad + (w2 + gap) * 4f, y2, w2, rowH);
    }

    private static void CenterClusterAll()
    {
        float cw = _keyCanvasRect.width;
        float ch = _keyCanvasRect.height;
        float ox = _keyCanvasRect.x;
        float oy = _keyCanvasRect.y;
        if (cw <= 1f || ch <= 1f) return;

        float minL = float.MaxValue, maxR = float.MinValue;
        float minT = float.MaxValue, maxB = float.MinValue;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            Rect r = _keyRects[i];
            if (r.x < minL) minL = r.x;
            if (r.xMax > maxR) maxR = r.xMax;
            if (r.y < minT) minT = r.y;
            if (r.yMax > maxB) maxB = r.yMax;
        }
        float dxPx = (ox + cw * 0.5f) - (minL + maxR) * 0.5f;
        float dyPx = (oy + ch * 0.5f) - (minT + maxB) * 0.5f;
        dxPx = Mathf.Clamp(dxPx, ox - minL, (ox + cw) - maxR);
        dyPx = Mathf.Clamp(dyPx, oy - minT, (oy + ch) - maxB);

        float dnx = dxPx / cw;
        float dny = dyPx / ch;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            _layout[i].Nx = Mathf.Clamp(_layout[i].Nx + dnx, 0.04f, 0.96f);
            _layout[i].Ny = Mathf.Clamp(_layout[i].Ny + dny, 0.04f, 0.96f);
        }
        RecomputeKeyRects();
        SaveLayout();
    }

    private static void ApplySmartSnapAndStore(int idx, float targetCx, float targetCy)
    {
        float cw = _keyCanvasRect.width;
        float ch = _keyCanvasRect.height;
        float ox = _keyCanvasRect.x;
        float oy = _keyCanvasRect.y;

        Rect myRect = _keyRects[idx];
        float halfW = myRect.width * 0.5f;
        float halfH = myRect.height * 0.5f;

        targetCx = Mathf.Clamp(targetCx, ox + halfW, ox + cw - halfW);
        targetCy = Mathf.Clamp(targetCy, oy + halfH, oy + ch - halfH);

        _hasSnapGuideX = false;
        _hasSnapGuideY = false;
        _snapGuideXIsCenter = false;
        _snapGuideYIsCenter = false;

        if (_smartSnapEnabled)
        {
            float thresh = Mathf.Clamp(Screen.width * 0.015f, 11f, 22f);
            float padGap = Mathf.Clamp(Screen.width * 0.008f, 4f, 10f);

            float bestDx = thresh + 1f;
            float snappedCx = targetCx;
            float guideX = 0f;
            bool guideXCenter = false;

            float canvasMidX = ox + cw * 0.5f;
            float dMidX = Mathf.Abs(targetCx - canvasMidX);
            if (dMidX < bestDx)
            {
                bestDx = dMidX;
                snappedCx = canvasMidX;
                guideX = canvasMidX;
                guideXCenter = true;
            }

            for (int j = 0; j < KEY_COUNT; j++)
            {
                if (j == idx) continue;
                Rect o = _keyRects[j];
                float ocx = o.x + o.width * 0.5f;

                float d1 = Mathf.Abs(targetCx - ocx);
                if (d1 < bestDx) { bestDx = d1; snappedCx = ocx; guideX = ocx; guideXCenter = false; }

                float d2 = Mathf.Abs((targetCx - halfW) - o.x);
                if (d2 < bestDx) { bestDx = d2; snappedCx = o.x + halfW; guideX = o.x; guideXCenter = false; }

                float d3 = Mathf.Abs((targetCx + halfW) - o.xMax);
                if (d3 < bestDx) { bestDx = d3; snappedCx = o.xMax - halfW; guideX = o.xMax; guideXCenter = false; }

                float d4 = Mathf.Abs((targetCx - halfW) - (o.xMax + padGap));
                if (d4 < bestDx) { bestDx = d4; snappedCx = o.xMax + padGap + halfW; guideX = o.xMax + padGap * 0.5f; guideXCenter = false; }

                float d5 = Mathf.Abs((targetCx + halfW) - (o.x - padGap));
                if (d5 < bestDx) { bestDx = d5; snappedCx = o.x - padGap - halfW; guideX = o.x - padGap * 0.5f; guideXCenter = false; }
            }

            if (bestDx <= thresh)
            {
                targetCx = Mathf.Clamp(snappedCx, ox + halfW, ox + cw - halfW);
                _hasSnapGuideX = true;
                _snapGuideX = guideX;
                _snapGuideXIsCenter = guideXCenter;
            }
            else if (_gridSnapEnabled)
            {
                float stepX = cw * GRID_STEP;
                targetCx = Mathf.Clamp(ox + Mathf.Round((targetCx - ox) / stepX) * stepX, ox + halfW, ox + cw - halfW);
                _hasSnapGuideX = true;
                _snapGuideX = targetCx;
            }

            float bestDy = thresh + 1f;
            float snappedCy = targetCy;
            float guideY = 0f;
            bool guideYCenter = false;

            float canvasMidY = oy + ch * 0.5f;
            float dMidY = Mathf.Abs(targetCy - canvasMidY);
            if (dMidY < bestDy)
            {
                bestDy = dMidY;
                snappedCy = canvasMidY;
                guideY = canvasMidY;
                guideYCenter = true;
            }

            for (int j = 0; j < KEY_COUNT; j++)
            {
                if (j == idx) continue;
                Rect o = _keyRects[j];
                float ocy = o.y + o.height * 0.5f;

                float d1 = Mathf.Abs(targetCy - ocy);
                if (d1 < bestDy) { bestDy = d1; snappedCy = ocy; guideY = ocy; guideYCenter = false; }

                float d2 = Mathf.Abs((targetCy - halfH) - o.y);
                if (d2 < bestDy) { bestDy = d2; snappedCy = o.y + halfH; guideY = o.y; guideYCenter = false; }

                float d3 = Mathf.Abs((targetCy + halfH) - o.yMax);
                if (d3 < bestDy) { bestDy = d3; snappedCy = o.yMax - halfH; guideY = o.yMax; guideYCenter = false; }

                float d4 = Mathf.Abs((targetCy - halfH) - (o.yMax + padGap));
                if (d4 < bestDy) { bestDy = d4; snappedCy = o.yMax + padGap + halfH; guideY = o.yMax + padGap * 0.5f; guideYCenter = false; }

                float d5 = Mathf.Abs((targetCy + halfH) - (o.y - padGap));
                if (d5 < bestDy) { bestDy = d5; snappedCy = o.y - padGap - halfH; guideY = o.y - padGap * 0.5f; guideYCenter = false; }
            }

            if (bestDy <= thresh)
            {
                targetCy = Mathf.Clamp(snappedCy, oy + halfH, oy + ch - halfH);
                _hasSnapGuideY = true;
                _snapGuideY = guideY;
                _snapGuideYIsCenter = guideYCenter;
            }
            else if (_gridSnapEnabled)
            {
                float stepY = ch * GRID_STEP;
                targetCy = Mathf.Clamp(oy + Mathf.Round((targetCy - oy) / stepY) * stepY, oy + halfH, oy + ch - halfH);
                _hasSnapGuideY = true;
                _snapGuideY = targetCy;
            }
        }
        else if (_gridSnapEnabled)
        {
            float stepX = cw * GRID_STEP;
            float stepY = ch * GRID_STEP;
            targetCx = Mathf.Clamp(ox + Mathf.Round((targetCx - ox) / stepX) * stepX, ox + halfW, ox + cw - halfW);
            targetCy = Mathf.Clamp(oy + Mathf.Round((targetCy - oy) / stepY) * stepY, oy + halfH, oy + ch - halfH);
            _hasSnapGuideX = true; _snapGuideX = targetCx;
            _hasSnapGuideY = true; _snapGuideY = targetCy;
        }

        _layout[idx].Nx = Mathf.Clamp01((targetCx - ox) / cw);
        _layout[idx].Ny = Mathf.Clamp01((targetCy - oy) / ch);
        RecomputeKeyRects();
    }

    public static bool HandleGUIEvent()
    {
        if (!IsActive) return false;
        Event e = Event.current;
        if (e == null || e.type == EventType.Repaint || e.type == EventType.Layout) return false;

        Vector2 mp = e.mousePosition;

        if (e.type == EventType.MouseDown && e.button == 0)
        {
            Rect gearHit = new Rect(_editToggleBtnRect.x - 10f, _editToggleBtnRect.y - 6f, _editToggleBtnRect.width + 20f, _editToggleBtnRect.height + 12f);
            if (gearHit.Contains(mp))
            {
                if (Time.realtimeSinceStartupAsDouble - _lastToggleTime >= 0.18d)
                {
                    _lastToggleTime = Time.realtimeSinceStartupAsDouble;
                    if (IsEditing) ExitEditMode();
                    else EnterEditMode();
                }
                return true;
            }
        }

        if (!IsEditing)
        {
            if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag || e.type == EventType.MouseUp)
                && mp.y >= KeypadTopPx)
            {
                return true;
            }
            return false;
        }

        Rect bar = GetEditToolbarRect();
        ComputeEditToolbarButtons(bar,
            out _, out Rect btnDone,
            out Rect btnSnap, out Rect btnGrid, out Rect btnCenterOne, out Rect btnCenterAll,
            out Rect btnSizeMinus, out Rect btnSizePlus, out Rect btnOpMinus, out Rect btnOpPlus, out Rect btnReset);

        if (e.type == EventType.MouseDown && e.button == 0)
        {
            if (btnDone.Contains(mp)) { ExitEditMode(); return true; }
            if (btnSnap.Contains(mp)) { _smartSnapEnabled = !_smartSnapEnabled; SaveLayout(); return true; }
            if (btnGrid.Contains(mp)) { _gridSnapEnabled = !_gridSnapEnabled; SaveLayout(); return true; }
            if (btnCenterOne.Contains(mp))
            {
                if (_selectedKeyIdx >= 0 && _selectedKeyIdx < KEY_COUNT)
                {
                    _layout[_selectedKeyIdx].Nx = 0.50f;
                    RecomputeKeyRects();
                    SaveLayout();
                }
                return true;
            }
            if (btnCenterAll.Contains(mp)) { CenterClusterAll(); return true; }
            if (btnSizeMinus.Contains(mp))
            {
                if (_selectedKeyIdx >= 0 && _selectedKeyIdx < KEY_COUNT)
                {
                    _layout[_selectedKeyIdx].Scale = Mathf.Clamp(_layout[_selectedKeyIdx].Scale - 0.05f, MIN_KEY_SCALE, MAX_KEY_SCALE);
                    RecomputeKeyRects();
                    SaveLayout();
                }
                return true;
            }
            if (btnSizePlus.Contains(mp))
            {
                if (_selectedKeyIdx >= 0 && _selectedKeyIdx < KEY_COUNT)
                {
                    _layout[_selectedKeyIdx].Scale = Mathf.Clamp(_layout[_selectedKeyIdx].Scale + 0.05f, MIN_KEY_SCALE, MAX_KEY_SCALE);
                    RecomputeKeyRects();
                    SaveLayout();
                }
                return true;
            }
            if (btnOpMinus.Contains(mp)) { _keypadOpacity = Mathf.Clamp(_keypadOpacity - 0.10f, MIN_OPACITY, MAX_OPACITY); SaveLayout(); return true; }
            if (btnOpPlus.Contains(mp))  { _keypadOpacity = Mathf.Clamp(_keypadOpacity + 0.10f, MIN_OPACITY, MAX_OPACITY); SaveLayout(); return true; }
            if (btnReset.Contains(mp))   { ResetDefaultsInternal(); RecomputeKeyRects(); SaveLayout(); return true; }
            if (bar.Contains(mp)) return true;

            int hit = HitTestKey(mp.x, mp.y);
            if (hit >= 0)
            {
                _selectedKeyIdx = hit;
                _editDragging = true;
                Rect r = _keyRects[hit];
                _editDragOffset = new Vector2(mp.x - (r.x + r.width * 0.5f), mp.y - (r.y + r.height * 0.5f));
                return true;
            }
            return true;
        }

        if (e.type == EventType.MouseDrag && _editDragging && _selectedKeyIdx >= 0)
        {
            ApplySmartSnapAndStore(_selectedKeyIdx, mp.x - _editDragOffset.x, mp.y - _editDragOffset.y);
            return true;
        }

        if (e.type == EventType.MouseUp && _editDragging)
        {
            _editDragging = false;
            _hasSnapGuideX = false;
            _hasSnapGuideY = false;
            SaveLayout();
            return true;
        }

        return (e.type == EventType.MouseDown || e.type == EventType.MouseDrag || e.type == EventType.MouseUp);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Procedural Baking — Hỏa Độn Làng Lá (Crimson Ember, Design 06)
    // ─────────────────────────────────────────────────────────────────────────

    // Signed distance to the chamfered polygon of design-06:
    // upper-right & lower-left corners cut diagonally by `cut`, other corners softly rounded.
    // Input coordinates are normalized to [0..size] with top-left = (0, 0).
    private static float ChamferedKeySDF(float px, float py, float w, float h, float cut, float cornerR)
    {
        float dBox = Mathf.Max(Mathf.Max(-px, px - w), Mathf.Max(-py, py - h));

        // Upper-right diagonal cut: (w - cut, 0) -> (w, cut)
        // Outward normal is (1, -1) / sqrt(2)
        float dUR = ((px - (w - cut)) - py) * 0.70710678f;

        // Lower-left diagonal cut: (0, h - cut) -> (cut, h)
        // Outward normal is (-1, 1) / sqrt(2)
        float dLL = ((py - (h - cut)) - px) * 0.70710678f;

        // Soft rounding on upper-left & lower-right corners
        float dUL = -1000f;
        if (px < cornerR && py < cornerR)
        {
            float dx = cornerR - px;
            float dy = cornerR - py;
            dUL = Mathf.Sqrt(dx * dx + dy * dy) - cornerR;
        }
        float dLR = -1000f;
        if (px > w - cornerR && py > h - cornerR)
        {
            float dx = px - (w - cornerR);
            float dy = py - (h - cornerR);
            dLR = Mathf.Sqrt(dx * dx + dy * dy) - cornerR;
        }

        return Mathf.Max(Mathf.Max(dBox, Mathf.Max(dUR, dLL)), Mathf.Max(dUL, dLR));
    }

    private static Texture2D BakeChamferedKeyTexture(
        Color topCol, Color botCol, Color rimCol, float gradAngleDeg, float rimWidth, bool bevel)
    {
        const int sz = 96;
        const float pad = 2f;
        const float w = sz - pad * 2f;
        const float h = sz - pad * 2f;
        const float cut = 13.5f;   // matches 8 design px chamfer scaled cleanly
        const float cornerR = 5.0f; // matches 3 design px radius on opposite corners

        float rad = gradAngleDeg * Mathf.Deg2Rad;
        float gx = Mathf.Sin(rad);
        float gy = -Mathf.Cos(rad);

        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];

        for (int ty = 0; ty < sz; ty++)
        {
            // Flip Y because Texture2D y=0 is bottom while GUI y=0 is top
            float py = (sz - 1 - ty) - pad + 0.5f;
            for (int tx = 0; tx < sz; tx++)
            {
                float px = tx - pad + 0.5f;
                float sdf = ChamferedKeySDF(px, py, w, h, cut, cornerR);
                float outerAlpha = Mathf.Clamp01(0.65f - sdf);
                if (outerAlpha <= 0.001f)
                {
                    cols[ty * sz + tx] = Color.clear;
                    continue;
                }

                // Diagonal face gradient
                float nx = (px / w) - 0.5f;
                float ny = (py / h) - 0.5f;
                float tGrad = Mathf.Clamp01(0.5f + (nx * gx + ny * gy) * 1.05f);
                Color face = Color.Lerp(topCol, botCol, tGrad);

                // Subtle top/bottom inset bevel (design-06: inset 0 2px #ffffff0f, inset 0 -2px #0806064a)
                if (bevel)
                {
                    if (py >= rimWidth && py <= rimWidth + 3.5f)
                    {
                        float k = 1f - (py - rimWidth) / 3.5f;
                        face = Color.Lerp(face, Color.white, 0.08f * k);
                    }
                    else if (py >= h - rimWidth - 4.0f && py <= h - rimWidth)
                    {
                        float k = (py - (h - rimWidth - 4.0f)) / 4.0f;
                        face = Color.Lerp(face, new Color(0.03f, 0.02f, 0.02f, 1f), 0.30f * k);
                    }
                }

                // Crisp rim edge blend
                float innerMask = Mathf.Clamp01((-sdf - rimWidth) + 0.5f);
                Color finalCol = Color.Lerp(rimCol, face, innerMask);
                finalCol.a = outerAlpha;
                cols[ty * sz + tx] = finalCol;
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeChamferedShadowOrGlow(Color col, float blurPx, bool hollowRing, float ringThick)
    {
        const int sz = 96;
        float pad = Mathf.Max(2f, blurPx);
        float w = sz - pad * 2f;
        float h = sz - pad * 2f;
        float cut = w * 0.147f;
        float cornerR = w * 0.054f;

        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];

        for (int ty = 0; ty < sz; ty++)
        {
            float py = (sz - 1 - ty) - pad + 0.5f;
            for (int tx = 0; tx < sz; tx++)
            {
                float px = tx - pad + 0.5f;
                float sdf = ChamferedKeySDF(px, py, w, h, cut, cornerR);
                float a;
                if (hollowRing)
                {
                    float ringD = Mathf.Abs(sdf + ringThick * 0.5f);
                    a = Mathf.Clamp01((ringThick * 0.65f - ringD) / 1.4f);
                }
                else
                {
                    a = Mathf.Clamp01((blurPx - sdf) / (blurPx * 1.15f));
                    a = a * a;
                }
                cols[ty * sz + tx] = new Color(col.r, col.g, col.b, col.a * a);
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeBasaltEmberBackdrop(J2meKeypadTheme th)
    {
        const int w = 256;
        const int h = 256;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[w * h];

        // Deterministic ember specks (seed 6, design-06-spec.json)
        System.Random rng = new System.Random(6);
        const int speckCount = 26;
        float[] sx = new float[speckCount];
        float[] sy = new float[speckCount];
        float[] sr = new float[speckCount];
        float[] sa = new float[speckCount];
        for (int i = 0; i < speckCount; i++)
        {
            sx[i] = (float)rng.NextDouble() * w;
            sy[i] = (float)rng.NextDouble() * h;
            sr[i] = 1.0f + (float)rng.NextDouble() * 2.1f;
            sa[i] = 0.10f + (float)rng.NextDouble() * 0.24f;
        }

        for (int ty = 0; ty < h; ty++)
        {
            float vy = 1f - (ty / (float)(h - 1)); // 0=top, 1=bottom
            for (int tx = 0; tx < w; tx++)
            {
                float vx = tx / (float)(w - 1);

                // Base basalt vertical gradient (#211A1A -> #171314 @ 68% -> #130F10)
                Color c = (vy < 0.68f)
                    ? Color.Lerp(th.DeckBgTop, th.DeckBgMid, vy / 0.68f)
                    : Color.Lerp(th.DeckBgMid, th.DeckBgBottom, (vy - 0.68f) / 0.32f);

                // Elliptical ember haze lower-left (0, 1.08) and upper-right (1.10, -0.12)
                float dLL = Mathf.Sqrt((vx / 0.56f) * (vx / 0.56f) + ((vy - 1.08f) / 0.52f) * ((vy - 1.08f) / 0.52f));
                float hLL = Mathf.Clamp01(1f - dLL);
                hLL *= hLL;

                float dUR = Mathf.Sqrt(((vx - 1.10f) / 0.58f) * ((vx - 1.10f) / 0.58f) + ((vy + 0.12f) / 0.52f) * ((vy + 0.12f) / 0.52f));
                float hUR = Mathf.Clamp01(1f - dUR);
                hUR *= hUR;

                float haze = Mathf.Clamp01((hLL + hUR) * th.EmberHazeColor.a);
                c = Color.Lerp(c, new Color(th.EmberHazeColor.r, th.EmberHazeColor.g, th.EmberHazeColor.b, 1f), haze);

                // Diagonal 133deg etched basalt grain veins every ~12px
                float diagCoord = tx * 0.682f + (h - 1 - ty) * 0.731f;
                float mod = diagCoord - Mathf.Floor(diagCoord / 11.5f) * 11.5f;
                if (mod < 1.15f)
                {
                    c = Color.Lerp(c, new Color(th.DeckVeinColor.r, th.DeckVeinColor.g, th.DeckVeinColor.b, 1f), th.DeckVeinColor.a);
                }

                // Scattered glowing ember specks
                float pyGui = h - 1 - ty;
                for (int s = 0; s < speckCount; s++)
                {
                    float dx = tx - sx[s];
                    float dy = pyGui - sy[s];
                    float d2 = dx * dx + dy * dy;
                    float r2 = sr[s] * sr[s];
                    if (d2 < r2)
                    {
                        float k = (1f - Mathf.Sqrt(d2) / sr[s]) * sa[s];
                        c = Color.Lerp(c, th.SeamGlowColor, k);
                    }
                }

                c.a = 1f;
                cols[ty * w + tx] = c;
            }
        }

        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeHorizontalEdgeGlow(Color col)
    {
        const int w = 128;
        Texture2D tex = new Texture2D(w, 1, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[w];
        for (int x = 0; x < w; x++)
        {
            float t = x / (float)(w - 1);
            // design-06: linear-gradient(90deg, #ff7c45, transparent 23%, transparent 77%, #ff7c45)
            float a = 0f;
            if (t < 0.24f) a = 1f - (t / 0.24f);
            else if (t > 0.76f) a = (t - 0.76f) / 0.24f;
            cols[x] = new Color(col.r, col.g, col.b, col.a * a);
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeFlameEmblemTexture(Color col)
    {
        const int sz = 48;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        for (int ty = 0; ty < sz; ty++)
        {
            float y = (sz - 1 - ty) / (float)(sz - 1); // 0=top, 1=bottom
            for (int tx = 0; tx < sz; tx++)
            {
                float x = tx / (float)(sz - 1);
                // Stylized Katon flame teardrop with inner ember cutout
                float sway = Mathf.Sin((1f - y) * 3.8f) * 0.08f * (1f - y);
                float cx = 0.50f + sway;
                float widthAtY = Mathf.Sin(Mathf.Pow(Mathf.Clamp01(y), 0.72f) * Mathf.PI) * 0.38f;
                float dOuter = Mathf.Abs(x - cx) - widthAtY;
                float outerMask = Mathf.Clamp01((0.025f - dOuter) / 0.045f) * Mathf.Clamp01((y - 0.06f) / 0.08f) * Mathf.Clamp01((0.94f - y) / 0.08f);

                // Inner core tongue
                float inWidth = Mathf.Sin(Mathf.Pow(Mathf.Clamp01((y - 0.36f) / 0.56f), 0.8f) * Mathf.PI) * 0.16f;
                float dInner = Mathf.Abs(x - (0.50f - sway * 0.5f)) - inWidth;
                float innerCut = (y > 0.36f && y < 0.90f) ? Mathf.Clamp01((0.015f - dInner) / 0.04f) : 0f;

                Color c = Color.Lerp(col, new Color(1f, 0.84f, 0.52f, 1f), innerCut * 0.72f);
                c.a = outerMask;
                cols[ty * sz + tx] = c;
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeGearIconTexture(Color col)
    {
        const int sz = 64;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[sz * sz];
        float c = (sz - 1) * 0.5f;
        const int teeth = 8;
        const float outerR = 25.5f;
        const float bodyR = 19.2f;
        const float holeR = 8.4f;

        for (int ty = 0; ty < sz; ty++)
        {
            float dy = (ty + 0.5f) - c;
            for (int tx = 0; tx < sz; tx++)
            {
                float dx = (tx + 0.5f) - c;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                float wave = Mathf.Cos(ang * teeth);
                // Crisp trapezoidal gear tooth profile
                float toothMask = Mathf.Clamp01((wave - 0.15f) / 0.35f);
                float targetR = Mathf.Lerp(bodyR, outerR, toothMask);
                float outerAlpha = Mathf.Clamp01((targetR - r + 0.9f) / 1.8f);
                float holeAlpha = Mathf.Clamp01((r - holeR + 0.9f) / 1.8f);
                float a = outerAlpha * holeAlpha;
                cols[ty * sz + tx] = new Color(col.r, col.g, col.b, col.a * a);
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static Texture2D BakeHeatVentTexture(Color col)
    {
        const int w = 64;
        const int h = 16;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float d = (x + y * 0.55f) % 10f;
                float a = (d < 4.5f) ? 0.52f : 0f;
                cols[y * w + x] = new Color(col.r, col.g, col.b, a);
            }
        }
        tex.SetPixels(cols);
        tex.Apply(false, true);
        return tex;
    }

    private static void EnsureAssetsAndStyles()
    {
        J2meKeypadTheme th = ActiveTheme;
        if (_whiteTex == null) _whiteTex = Texture2D.whiteTexture;
        if (_deckBackdropTex == null) _deckBackdropTex = BakeBasaltEmberBackdrop(th);
        if (_seamGlowTex == null) _seamGlowTex = BakeHorizontalEdgeGlow(th.SeamGlowColor);
        if (_flameEmblemTex == null) _flameEmblemTex = BakeFlameEmblemTexture(th.EmblemColor);
        if (_gearIconTex == null) _gearIconTex = BakeGearIconTexture(th.HeaderTitleColor);
        if (_heatVentTex == null) _heatVentTex = BakeHeatVentTexture(th.SeamGlowColor);

        if (_keyNormalTex == null)   _keyNormalTex   = BakeChamferedKeyTexture(th.NormalTop,  th.NormalBottom,  th.NormalRim,  165f, 2.2f, true);
        if (_keySoftTex == null)     _keySoftTex     = BakeChamferedKeyTexture(th.SoftTop,    th.SoftBottom,    th.SoftRim,    165f, 2.2f, true);
        if (_keyCombatTex == null)   _keyCombatTex   = BakeChamferedKeyTexture(th.CombatTop,  th.CombatBottom,  th.CombatRim,  155f, 2.6f, true);
        if (_keyWingsTex == null)    _keyWingsTex    = BakeChamferedKeyTexture(th.WingsTop,   th.WingsBottom,   th.WingsRim,   145f, 2.4f, true);
        if (_keyPressedTex == null)  _keyPressedTex  = BakeChamferedKeyTexture(th.PressedTop, th.PressedBottom, th.PressedRim, 160f, 2.8f, false);
        if (_keyShadowTex == null)   _keyShadowTex   = BakeChamferedShadowOrGlow(th.ShadowColor, 3.0f, false, 0f);
        if (_keyPressedGlowTex == null) _keyPressedGlowTex = BakeChamferedShadowOrGlow(th.PressedGlow, 11.0f, false, 0f);
        if (_keySelectedRingTex == null) _keySelectedRingTex = BakeChamferedShadowOrGlow(th.GuideColor, 2.0f, true, 3.6f);

        int sw = Screen.width;
        if (_labelStyle == null || _lastStyleWidth != sw)
        {
            _lastStyleWidth = sw;
            float scale = Mathf.Clamp(sw / 1080f, 0.45f, 1.6f);

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.alignment = TextAnchor.MiddleCenter;
            _labelStyle.fontStyle = FontStyle.Bold;
            _labelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(46f * scale), 18, 68);
            _labelStyle.padding = new RectOffset(0, 0, 0, 0);
            _labelStyle.margin = new RectOffset(0, 0, 0, 0);
            _labelStyle.wordWrap = false;

            _subLabelStyle = new GUIStyle(GUI.skin.label);
            _subLabelStyle.alignment = TextAnchor.LowerCenter;
            _subLabelStyle.fontStyle = FontStyle.Bold;
            _subLabelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 9, 25);
            _subLabelStyle.padding = new RectOffset(0, 0, 0, Mathf.Clamp(Mathf.RoundToInt(8f * scale), 3, 12));
            _subLabelStyle.margin = new RectOffset(0, 0, 0, 0);
            _subLabelStyle.wordWrap = false;

            _headerTitleStyle = new GUIStyle(GUI.skin.label);
            _headerTitleStyle.alignment = TextAnchor.LowerLeft;
            _headerTitleStyle.fontStyle = FontStyle.Bold;
            _headerTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(26f * scale), 12, 38);
            _headerTitleStyle.padding = new RectOffset(0, 0, 0, 0);
            _headerTitleStyle.wordWrap = false;

            _headerSubStyle = new GUIStyle(GUI.skin.label);
            _headerSubStyle.alignment = TextAnchor.UpperLeft;
            _headerSubStyle.fontStyle = FontStyle.Bold;
            _headerSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(15f * scale), 8, 22);
            _headerSubStyle.padding = new RectOffset(0, 0, 0, 0);
            _headerSubStyle.wordWrap = false;

            _matrixStyle = new GUIStyle(GUI.skin.label);
            _matrixStyle.alignment = TextAnchor.MiddleRight;
            _matrixStyle.fontStyle = FontStyle.Bold;
            _matrixStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(18f * scale), 9, 26);
            _matrixStyle.padding = new RectOffset(0, 0, 0, 0);
            _matrixStyle.wordWrap = false;

            _btnStyle = new GUIStyle(GUI.skin.label);
            _btnStyle.alignment = TextAnchor.MiddleCenter;
            _btnStyle.fontStyle = FontStyle.Bold;
            _btnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(22f * scale), 11, 32);
            _btnStyle.padding = new RectOffset(2, 2, 0, 0);
            _btnStyle.wordWrap = false;

            _tagStyle = new GUIStyle(GUI.skin.label);
            _tagStyle.alignment = TextAnchor.MiddleCenter;
            _tagStyle.fontStyle = FontStyle.Bold;
            _tagStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 10, 24);
            _tagStyle.padding = new RectOffset(0, 0, 0, 0);
            _tagStyle.wordWrap = false;

            _stampStyle = new GUIStyle(GUI.skin.label);
            _stampStyle.alignment = TextAnchor.LowerRight;
            _stampStyle.fontStyle = FontStyle.Bold;
            _stampStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14f * scale), 8, 20);
            _stampStyle.padding = new RectOffset(0, 0, 0, 0);
            _stampStyle.wordWrap = false;
        }
    }

    public static void InvalidateThemeCache()
    {
        DestroyTex(ref _deckBackdropTex);
        DestroyTex(ref _seamGlowTex);
        DestroyTex(ref _flameEmblemTex);
        DestroyTex(ref _gearIconTex);
        DestroyTex(ref _heatVentTex);
        DestroyTex(ref _keyShadowTex);
        DestroyTex(ref _keyPressedGlowTex);
        DestroyTex(ref _keyNormalTex);
        DestroyTex(ref _keySoftTex);
        DestroyTex(ref _keyCombatTex);
        DestroyTex(ref _keyWingsTex);
        DestroyTex(ref _keyPressedTex);
        DestroyTex(ref _keySelectedRingTex);
    }

    private static void DestroyTex(ref Texture2D tex)
    {
        if (tex != null)
        {
            UnityEngine.Object.Destroy(tex);
            tex = null;
        }
    }

    private static void DrawRectFill(Rect r, Color col, float radius = 0f)
    {
        GUI.DrawTexture(r, _whiteTex, ScaleMode.StretchToFill, true, 0f, col, Vector4.zero, radius);
    }

    private static void DrawRectBorder(Rect r, Color col, float thickness, float radius = 0f)
    {
        GUI.DrawTexture(r, _whiteTex, ScaleMode.StretchToFill, true, 0f, col,
            new Vector4(thickness, thickness, thickness, thickness), radius);
    }

    private static Texture2D GetGroupKeyTexture(KeyGroup group, bool pressed)
    {
        if (pressed) return _keyPressedTex;
        switch (group)
        {
            case KeyGroup.Soft:   return _keySoftTex;
            case KeyGroup.Combat: return _keyCombatTex;
            case KeyGroup.Wings:  return _keyWingsTex;
            default:              return _keyNormalTex;
        }
    }

    public static void DrawOverlay()
    {
        if (!IsActive) return;
        EnsureAssetsAndStyles();

        int sw = Screen.width;
        float uiScale = Mathf.Clamp(sw / 1080f, 0.45f, 1.6f);
        J2meKeypadTheme th = ActiveTheme;

        // 1. Opaque Volcanic Basalt & Ember Haze Deck Backdrop
        Rect deckRect = new Rect(0f, KeypadTopPx, sw, KeypadHeightPx);
        GUI.DrawTexture(deckRect, _deckBackdropTex, ScaleMode.StretchToFill, false);

        // Top & bottom ember edge glow accents (design-06 .board:before / :after)
        float seamH = Mathf.Max(2f, 3.2f * uiScale);
        DrawRectFill(new Rect(0f, KeypadTopPx, sw, seamH), th.DividerLineColor);
        GUI.DrawTexture(new Rect(0f, KeypadTopPx, sw, Mathf.Max(2f, 2.2f * uiScale)), _seamGlowTex, ScaleMode.StretchToFill, true);
        GUI.DrawTexture(new Rect(0f, Screen.height - KeypadSafeBottomPx - Mathf.Max(3f, 4.5f * uiScale), sw, Mathf.Max(3f, 4.5f * uiScale)),
            _seamGlowTex, ScaleMode.StretchToFill, true);

        // 2. Bottom Gear Button ⚙ centered directly under Key '8' (with clean vertical gap) + subtle corner accents
        float btnRad = Mathf.Clamp(8f * uiScale, 5f, 12f);
        Color pillBg = IsEditing ? th.ToolbarActiveBg : th.ToolbarBtnBg;
        Color pillBd = IsEditing ? th.ToolbarActiveBorder : th.ToolbarBtnBorder;
        DrawRectFill(new Rect(_editToggleBtnRect.x, _editToggleBtnRect.y + 2f, _editToggleBtnRect.width, _editToggleBtnRect.height),
            new Color(0f, 0f, 0f, 0.45f), btnRad);
        DrawRectFill(_editToggleBtnRect, pillBg, btnRad);
        DrawRectBorder(_editToggleBtnRect, pillBd, Mathf.Max(1.4f, 1.8f * uiScale), btnRad);
        if (IsEditing)
        {
            _btnStyle.normal.textColor = th.HeaderTitleColor;
            GUI.Label(_editToggleBtnRect, "✓", _btnStyle);
        }
        else
        {
            float iconSz = Mathf.Min(_editToggleBtnRect.width, _editToggleBtnRect.height) * 0.66f;
            Rect gearIconR = new Rect(
                _editToggleBtnRect.x + (_editToggleBtnRect.width - iconSz) * 0.5f,
                _editToggleBtnRect.y + (_editToggleBtnRect.height - iconSz) * 0.5f,
                iconSz, iconSz);
            GUI.DrawTexture(gearIconR, _gearIconTex, ScaleMode.StretchToFill, true);
        }

        // Subtle heat vent stripes & series stamp flanking the bottom gear button
        float ventW = sw * 0.11f;
        float ventH = Mathf.Clamp(12f * uiScale, 7f, 16f);
        float cornerY = _editToggleBtnRect.y + (_editToggleBtnRect.height - ventH) * 0.5f;
        GUI.DrawTexture(new Rect(sw * 0.04f, cornerY, ventW, ventH), _heatVentTex, ScaleMode.StretchToFill, true);
        _stampStyle.normal.textColor = new Color(0.8745f, 0.6353f, 0.5451f, 0.52f);
        GUI.Label(new Rect(_editToggleBtnRect.xMax + 8f, cornerY - 4f, sw - _editToggleBtnRect.xMax - sw * 0.04f - 8f, ventH + 6f), "KATON / 06", _stampStyle);

        // Optional 4% Grid overlay in Edit Mode
        if (IsEditing && _gridSnapEnabled)
        {
            Color gridCol = new Color(1.00f, 0.827f, 0.627f, 0.10f); // #ffd3a00e
            int steps = Mathf.RoundToInt(1f / GRID_STEP);
            for (int gx = 1; gx < steps; gx++)
            {
                float x = _keyCanvasRect.x + _keyCanvasRect.width * (gx * GRID_STEP);
                DrawRectFill(new Rect(x, _keyCanvasRect.y, 1f, _keyCanvasRect.height), gridCol);
            }
            for (int gy = 1; gy < steps; gy++)
            {
                float y = _keyCanvasRect.y + _keyCanvasRect.height * (gy * GRID_STEP);
                DrawRectFill(new Rect(_keyCanvasRect.x, y, _keyCanvasRect.width, 1f), gridCol);
            }
        }

        // Faint permanent center crosshairs during Edit Mode
        if (IsEditing)
        {
            float cx = _keyCanvasRect.x + _keyCanvasRect.width * 0.5f;
            float cy = _keyCanvasRect.y + _keyCanvasRect.height * 0.5f;
            Color faintCenter = new Color(th.GuideColor.r, th.GuideColor.g, th.GuideColor.b, 0.18f);
            DrawRectFill(new Rect(cx - 0.5f, _keyCanvasRect.y, 1f, _keyCanvasRect.height), faintCenter);
            DrawRectFill(new Rect(_keyCanvasRect.x, cy - 0.5f, _keyCanvasRect.width, 1f), faintCenter);
        }

        // 3. Draw All 16 Chamfered Crimson Ember Keys
        float shadowY = Mathf.Clamp(5.5f * uiScale, 3f, 8f);
        float pressShift = Mathf.Clamp(3.5f * uiScale, 2f, 5f);
        float glowPad = Mathf.Clamp(12f * uiScale, 6f, 18f);

        Color prevGuiColor = GUI.color;

        for (int i = 0; i < KEY_COUNT; i++)
        {
            KeyDef def = KeyDefs[i];
            Rect r = _keyRects[i];
            bool pressed = !IsEditing && _keyIsDown[i];
            bool selected = IsEditing && (i == _selectedKeyIdx);

            Rect drawR = pressed ? new Rect(r.x, r.y + pressShift, r.width, r.height) : r;

            // Shadow or luminous pressed ember halo
            if (pressed)
            {
                GUI.color = new Color(1f, 1f, 1f, _keypadOpacity);
                Rect haloR = new Rect(drawR.x - glowPad, drawR.y - glowPad, drawR.width + glowPad * 2f, drawR.height + glowPad * 2f);
                GUI.DrawTexture(haloR, _keyPressedGlowTex, ScaleMode.StretchToFill, true);
            }
            else
            {
                GUI.color = new Color(1f, 1f, 1f, _keypadOpacity);
                Rect shR = new Rect(drawR.x - 1f, drawR.y + shadowY, drawR.width + 2f, drawR.height + 2f);
                GUI.DrawTexture(shR, _keyShadowTex, ScaleMode.StretchToFill, true);
            }

            // Baked chamfered key body + gradient + rim
            Texture2D faceTex = GetGroupKeyTexture(def.Group, pressed);
            GUI.color = new Color(1f, 1f, 1f, _keypadOpacity);
            GUI.DrawTexture(drawR, faceTex, ScaleMode.StretchToFill, true);

            // Golden selection highlight in Edit Mode OR Hold-'*' (>= 0.5s) Tab Picker mode
            int digitTab = GetDigitTabIndex(i);
            bool starMode = !IsEditing && _keyIsDown[KEY_STAR_IDX] && _starComboActive;
            bool starDigitActive = starMode && digitTab >= 0 && digitTab == X6Manager.currentTab;
            if (selected || starDigitActive)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(drawR.x - 2f, drawR.y - 2f, drawR.width + 4f, drawR.height + 4f),
                    _keySelectedRingTex, ScaleMode.StretchToFill, true);
            }
            else if (starMode && digitTab >= 0)
            {
                GUI.color = Color.white;
                DrawRectBorder(drawR, new Color(1f, 0.78f, 0.36f, 0.72f), Mathf.Max(1.6f, 2.0f * uiScale), Mathf.Clamp(10f * uiScale, 6f, 14f));
            }

            // Key label + legend (L/F/R only, exact design-06 typography hierarchy)
            GUI.color = Color.white;
            float baseDim = Mathf.Min(drawR.width, drawR.height);
            float fontRatio = (def.Group == KeyGroup.Wings) ? 0.44f : ((def.Group == KeyGroup.Combat) ? 0.36f : 0.34f);
            _labelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(baseDim * fontRatio), 16, 76);

            Color textCol = th.KeyText;
            textCol.a = Mathf.Clamp01(_keypadOpacity + 0.14f);
            _labelStyle.normal.textColor = textCol;

            bool hasSub = !string.IsNullOrEmpty(def.SubLabel) && drawR.height >= 60f * uiScale;
            Rect mainLblR = hasSub
                ? new Rect(drawR.x, drawR.y - drawR.height * 0.10f, drawR.width, drawR.height)
                : drawR;
            GUI.Label(mainLblR, def.Label, _labelStyle);

            if (hasSub)
            {
                Color subCol = th.KeySubText;
                subCol.a *= Mathf.Clamp01(_keypadOpacity + 0.10f);
                _subLabelStyle.normal.textColor = subCol;
                GUI.Label(drawR, def.SubLabel, _subLabelStyle);
            }

            // Hiện chữ nhỏ gọn Tab1..Tab9 ở góc trên-phải mỗi phím số sau khi giữ '*' đủ 0.5s
            if (starMode && digitTab >= 0)
            {
                if (_tabCornerStyle == null)
                {
                    _tabCornerStyle = new GUIStyle(GUI.skin.label);
                    _tabCornerStyle.alignment = TextAnchor.MiddleCenter;
                    _tabCornerStyle.fontStyle = FontStyle.Normal;
                    _tabCornerStyle.padding = new RectOffset(0, 0, 0, 0);
                    _tabCornerStyle.margin = new RectOffset(0, 0, 0, 0);
                    _tabCornerStyle.clipping = TextClipping.Overflow;
                }
                Font cornerFont = X6Manager.GetCleanUiFont();
                if (cornerFont != null) _tabCornerStyle.font = cornerFont;
                _tabCornerStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(baseDim * 0.145f), 9, 20);
                float badgeW = Mathf.Clamp(drawR.width * 0.42f, 30f, 66f);
                float badgeH = Mathf.Clamp(_tabCornerStyle.fontSize + 6f, 14f, 26f);
                Rect badgeR = new Rect(drawR.xMax - badgeW - 3f * uiScale, drawR.y + 3f * uiScale, badgeW, badgeH);
                Color badgeBg = starDigitActive
                    ? new Color(0.76f, 0.24f, 0.10f, 0.95f)
                    : (X6Manager.IsTabBooted(digitTab) ? new Color(0.10f, 0.42f, 0.28f, 0.92f) : new Color(0.18f, 0.12f, 0.12f, 0.88f));
                DrawRectFill(badgeR, badgeBg, 3f);
                DrawRectBorder(badgeR, new Color(1f, 0.82f, 0.40f, 0.90f), 1.0f, 3f);
                _tabCornerStyle.normal.textColor = new Color(1f, 0.94f, 0.74f, 1f);
                GUI.Label(badgeR, "Tab" + (digitTab + 1), _tabCornerStyle);
            }
        }

        GUI.color = prevGuiColor;

        // 4. Smart Snap Golden Alignment Guide Lines (#FFCF60)
        if (IsEditing && _editDragging)
        {
            if (_hasSnapGuideX)
            {
                Color lineCol = th.GuideColor;
                DrawRectFill(new Rect(_snapGuideX - 1f, _keyCanvasRect.y, 2.2f, _keyCanvasRect.height), lineCol);
                if (_snapGuideXIsCenter)
                {
                    Rect tagR = new Rect(_snapGuideX - 46f * uiScale, _keyCanvasRect.y + 4f, 92f * uiScale, 28f * uiScale);
                    DrawRectFill(tagR, th.ToolbarBg, 5f);
                    DrawRectBorder(tagR, lineCol, 1.2f, 5f);
                    _tagStyle.normal.textColor = lineCol;
                    GUI.Label(tagR, "GIỮA X", _tagStyle);
                }
            }
            if (_hasSnapGuideY)
            {
                Color lineCol = th.GuideColor;
                DrawRectFill(new Rect(_keyCanvasRect.x, _snapGuideY - 1f, _keyCanvasRect.width, 2.2f), lineCol);
                if (_snapGuideYIsCenter)
                {
                    Rect tagR = new Rect(_keyCanvasRect.x + 6f, _snapGuideY - 14f * uiScale, 92f * uiScale, 28f * uiScale);
                    DrawRectFill(tagR, th.ToolbarBg, 5f);
                    DrawRectBorder(tagR, lineCol, 1.2f, 5f);
                    _tagStyle.normal.textColor = lineCol;
                    GUI.Label(tagR, "GIỮA Y", _tagStyle);
                }
            }
        }

        // 5. Floating Crimson Ember Edit Toolbar docked at bottom of Upper Viewport
        if (IsEditing)
        {
            DrawRectFill(GameViewportRect, new Color(0.05f, 0.03f, 0.04f, 0.44f));

            Rect bar = GetEditToolbarRect();
            float barRad = Mathf.Clamp(8f * uiScale, 5f, 12f);
            DrawRectFill(new Rect(bar.x, bar.y + 4f, bar.width, bar.height), new Color(0f, 0f, 0f, 0.56f), barRad);
            DrawRectFill(bar, th.ToolbarBg, barRad);
            DrawRectBorder(bar, th.ToolbarBorder, Mathf.Max(1.5f, 2f * uiScale), barRad);

            ComputeEditToolbarButtons(bar,
                out Rect titleRect, out Rect btnDone,
                out Rect btnSnap, out Rect btnGrid, out Rect btnCenterOne, out Rect btnCenterAll,
                out Rect btnSizeMinus, out Rect btnSizePlus, out Rect btnOpMinus, out Rect btnOpPlus, out Rect btnReset);

            int sel = Mathf.Clamp(_selectedKeyIdx, 0, KEY_COUNT - 1);
            int pctSize = Mathf.RoundToInt(_layout[sel].Scale * 100f);
            int pctOp = Mathf.RoundToInt(_keypadOpacity * 100f);
            _headerTitleStyle.alignment = TextAnchor.MiddleLeft;
            _headerTitleStyle.normal.textColor = th.ToolbarText;
            GUI.Label(titleRect, "Phím [" + KeyDefs[sel].Label + "] " + KeyDefs[sel].DisplayName + "  •  " + pctSize + "%  •  Mờ " + pctOp + "%", _headerTitleStyle);
            _headerTitleStyle.alignment = TextAnchor.LowerLeft;

            DrawToolbarButton(btnDone, "✓ Lưu & Xong", th.ToolbarActiveBg, th.ToolbarActiveBorder, uiScale);
            DrawToolbarButton(btnSnap, _smartSnapEnabled ? "Dính: BẬT" : "Dính: TẮT",
                _smartSnapEnabled ? th.ToolbarActiveBg : th.ToolbarBtnBg,
                _smartSnapEnabled ? th.ToolbarActiveBorder : th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnGrid, _gridSnapEnabled ? "Lưới: BẬT" : "Lưới: TẮT",
                _gridSnapEnabled ? th.ToolbarActiveBg : th.ToolbarBtnBg,
                _gridSnapEnabled ? th.ToolbarActiveBorder : th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnCenterOne, "Giữa phím", th.ToolbarBtnBg, th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnCenterAll, "Giữa cụm",  th.ToolbarBtnBg, th.ToolbarBtnBorder, uiScale);

            DrawToolbarButton(btnSizeMinus, "Cỡ -", th.ToolbarBtnBg, th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnSizePlus,  "Cỡ +", th.ToolbarBtnBg, th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnOpMinus,   "Mờ -", th.ToolbarBtnBg, th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnOpPlus,    "Đậm +", th.ToolbarBtnBg, th.ToolbarBtnBorder, uiScale);
            DrawToolbarButton(btnReset,     "Mặc định", new Color(0.42f, 0.14f, 0.12f, 0.96f), th.CombatRim, uiScale);
        }
    }

    private static void DrawToolbarButton(Rect r, string label, Color bg, Color border, float uiScale)
    {
        float rad = Mathf.Clamp(6f * uiScale, 4f, 10f);
        DrawRectFill(r, bg, rad);
        DrawRectBorder(r, border, Mathf.Max(1.2f, 1.5f * uiScale), rad);
        _btnStyle.normal.textColor = ActiveTheme.KeyText;
        GUI.Label(r, label, _btnStyle);
    }
}
