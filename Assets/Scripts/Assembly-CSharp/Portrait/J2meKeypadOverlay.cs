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
public static partial class J2meKeypadOverlay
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
        new KeyDef { Label = "8",  SubLabel = "",     DisplayName = "Xuống",      KeyCode = 56,  Group = KeyGroup.Normal, DefNx = 0.5000f, DefNy = 0.8750f, DefNw = 0.172f, DefNh = 0.2080f },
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
        if (MultiTabManager.IsResetting) return;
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
        int zoom = Mathf.Max(1, MultiTabManager.GetActiveZoomLevel());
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
                    MultiTabManager.KeyReleased(KeyDefs[k].KeyCode);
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
                MultiTabManager.ShowHintToast("Chọn phím 1-9 để mở Tab 1 - Tab 9", 1.0d);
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
                    MultiTabManager.SwitchTabFromHotkey(digitTab);
                }
                else
                {
                    _digitSuppressed[k] = false;
                    MultiTabManager.KeyPressed(KeyDefs[k].KeyCode);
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
                    MultiTabManager.KeyReleased(KeyDefs[k].KeyCode);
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
                MultiTabManager.KeyPressed(KeyDefs[KEY_STAR_IDX].KeyCode);
                MultiTabManager.KeyReleased(KeyDefs[KEY_STAR_IDX].KeyCode);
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
}
