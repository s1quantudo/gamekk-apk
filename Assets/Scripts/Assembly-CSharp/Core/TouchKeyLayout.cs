using System;
using UnityEngine;

/// <summary>
/// Global HUD Layout Editor for the 3 touch movement keys (Left, Right, Jump).
/// Uses pure UnityEngine types so both root GameScr and X6 W1..W5.GameScr share
/// the exact same live state and persisted PlayerPrefs layout across all 6 tabs.
/// </summary>
public static class TouchKeyLayout
{
    public const int KEY_LEFT  = 0;
    public const int KEY_RIGHT = 1;
    public const int KEY_JUMP  = 2;
    public const int KEY_DOWN  = 3;
    public const int KEY_COUNT = 4;

    public const float MIN_SCALE = 0.60f;
    public const float MAX_SCALE = 1.80f;

    public const int MIN_NUDGE_PX = 1;
    public const int MAX_NUDGE_PX = 200;

    private const string PREF_HAS_CUSTOM = "gkk_tkey_v1_custom";
    private const string PREF_RX_PREFIX  = "gkk_tkey_v1_rx_";
    private const string PREF_RY_PREFIX  = "gkk_tkey_v1_ry_";
    private const string PREF_SC_PREFIX  = "gkk_tkey_v1_sc_";
    private const string PREF_NUDGE_PX   = "gkk_tkey_v1_nudge_px";

    private static readonly string[] KEY_NAMES = new string[KEY_COUNT] { "Trái", "Phải", "Nhảy", "Xuống" };

    private static bool loaded;
    private static bool hasCustom;
    private static readonly float[] savedRx = new float[KEY_COUNT];
    private static readonly float[] savedRy = new float[KEY_COUNT];
    private static readonly float[] savedSc = new float[KEY_COUNT] { 1f, 1f, 1f, 1f };
    private static int nudgeStepPx = 2;

    // Working buffers while HUD Layout Editor is open
    public static bool IsEditing { get; private set; }
    private static bool workHasCustom;
    private static readonly float[] workRx = new float[KEY_COUNT];
    private static readonly float[] workRy = new float[KEY_COUNT];
    private static readonly float[] workSc = new float[KEY_COUNT] { 1f, 1f, 1f, 1f };

    private static int selectedKey = KEY_LEFT;
    private static int draggingKey = -1;
    private static bool draggingSlider;
    private static float dragOffX;
    private static float dragOffY;
    private static bool wasPointerDown;
    private static bool cardAtBottom;

    // OCD Numeric Input state for Nudge Step (supports both mobile NumberPad & PC keyboard typing)
    private static bool editingNudgeInput;
    private static string nudgeInputBuffer = "2";
    private static UnityEngine.TouchScreenKeyboard nudgeMobileKb;

    private static GUIStyle titleStyle;
    private static GUIStyle subStyle;
    private static GUIStyle labelLeftStyle;
    private static GUIStyle inputBoxStyle;
    private static GUIStyle pillStyle;
    private static GUIStyle badgeStyle;
    private static int lastFontZoom = -1;

    public static void EnsureLoaded()
    {
        if (loaded) return;
        loaded = true;
        hasCustom = PlayerPrefs.GetInt(PREF_HAS_CUSTOM, 0) == 1;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            savedRx[i] = Mathf.Clamp(PlayerPrefs.GetFloat(PREF_RX_PREFIX + i, -1f), -1f, 1f);
            savedRy[i] = Mathf.Clamp(PlayerPrefs.GetFloat(PREF_RY_PREFIX + i, -1f), -1f, 1f);
            savedSc[i] = Mathf.Clamp(PlayerPrefs.GetFloat(PREF_SC_PREFIX + i, 1f), MIN_SCALE, MAX_SCALE);
        }
        nudgeStepPx = Mathf.Clamp(PlayerPrefs.GetInt(PREF_NUDGE_PX, 2), MIN_NUDGE_PX, MAX_NUDGE_PX);
        nudgeInputBuffer = nudgeStepPx.ToString();
    }

    public static void OpenEditor()
    {
        if (J2meKeypadOverlay.IsActive)
        {
            J2meKeypadOverlay.EnterEditMode();
            return;
        }
        EnsureLoaded();
        workHasCustom = hasCustom;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            workRx[i] = savedRx[i];
            workRy[i] = savedRy[i];
            workSc[i] = savedSc[i];
        }
        selectedKey = KEY_LEFT;
        draggingKey = -1;
        draggingSlider = false;
        wasPointerDown = false;
        cardAtBottom = false;
        editingNudgeInput = false;
        nudgeInputBuffer = nudgeStepPx.ToString();
        CloseMobileNudgeKb();
        IsEditing = true;
    }

    public static void CloseEditorDiscard()
    {
        CommitNudgeInputBuffer();
        CloseMobileNudgeKb();
        editingNudgeInput = false;
        IsEditing = false;
        draggingKey = -1;
        draggingSlider = false;
        wasPointerDown = false;
    }

    private static void CloseMobileNudgeKb()
    {
        if (nudgeMobileKb != null)
        {
            try { nudgeMobileKb.active = false; } catch { }
            nudgeMobileKb = null;
        }
    }

    private static void SaveNudgeStepToPrefs(int val)
    {
        nudgeStepPx = Mathf.Clamp(val, MIN_NUDGE_PX, MAX_NUDGE_PX);
        nudgeInputBuffer = nudgeStepPx.ToString();
        PlayerPrefs.SetInt(PREF_NUDGE_PX, nudgeStepPx);
        PlayerPrefs.Save();
    }

    private static void CommitNudgeInputBuffer()
    {
        if (!string.IsNullOrEmpty(nudgeInputBuffer))
        {
            int parsed;
            if (int.TryParse(nudgeInputBuffer.Trim(), out parsed))
            {
                SaveNudgeStepToPrefs(parsed);
                return;
            }
        }
        nudgeInputBuffer = nudgeStepPx.ToString();
    }

    private static void UpdateNudgeInputState()
    {
        if (nudgeMobileKb != null)
        {
            string raw = nudgeMobileKb.text ?? string.Empty;
            string digits = ExtractDigits(raw);
            nudgeInputBuffer = digits;
            if (nudgeMobileKb.status != UnityEngine.TouchScreenKeyboard.Status.Visible)
            {
                if (nudgeMobileKb.status != UnityEngine.TouchScreenKeyboard.Status.Canceled)
                {
                    CommitNudgeInputBuffer();
                }
                else
                {
                    nudgeInputBuffer = nudgeStepPx.ToString();
                }
                nudgeMobileKb = null;
                editingNudgeInput = false;
            }
            return;
        }

        if (editingNudgeInput)
        {
            string typed = Input.inputString;
            if (!string.IsNullOrEmpty(typed))
            {
                for (int i = 0; i < typed.Length; i++)
                {
                    char ch = typed[i];
                    if (ch == '\b')
                    {
                        if (nudgeInputBuffer.Length > 0)
                        {
                            nudgeInputBuffer = nudgeInputBuffer.Substring(0, nudgeInputBuffer.Length - 1);
                        }
                    }
                    else if (ch == '\n' || ch == '\r')
                    {
                        CommitNudgeInputBuffer();
                        editingNudgeInput = false;
                        break;
                    }
                    else if (ch >= '0' && ch <= '9')
                    {
                        if (nudgeInputBuffer.Length < 3)
                        {
                            nudgeInputBuffer += ch;
                        }
                    }
                }
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                nudgeInputBuffer = nudgeStepPx.ToString();
                editingNudgeInput = false;
            }
        }
    }

    private static string ExtractDigits(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        System.Text.StringBuilder sb = new System.Text.StringBuilder(4);
        for (int i = 0; i < s.Length && sb.Length < 3; i++)
        {
            char c = s[i];
            if (c >= '0' && c <= '9') sb.Append(c);
        }
        return sb.ToString();
    }

    private static void SaveWorkToPrefs(int visW, int visH, int defLX, int defLY, int defRX, int defRY, int defUX, int defUY, int defDX, int defDY, int baseSize)
    {
        CommitNudgeInputBuffer();
        hasCustom = workHasCustom;
        PlayerPrefs.SetInt(PREF_HAS_CUSTOM, hasCustom ? 1 : 0);
        int[] defX = { defLX, defRX, defUX, defDX };
        int[] defY = { defLY, defRY, defUY, defDY };
        int halfBase = baseSize / 2;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            if (hasCustom && (workRx[i] < 0f || workRy[i] < 0f))
            {
                workRx[i] = Mathf.Clamp((float)(defX[i] + halfBase) / Mathf.Max(1, visW), 0.03f, 0.97f);
                workRy[i] = Mathf.Clamp((float)(defY[i] + halfBase) / Mathf.Max(1, visH), 0.05f, 0.95f);
            }
            savedRx[i] = workRx[i];
            savedRy[i] = workRy[i];
            savedSc[i] = Mathf.Clamp(workSc[i], MIN_SCALE, MAX_SCALE);
            PlayerPrefs.SetFloat(PREF_RX_PREFIX + i, savedRx[i]);
            PlayerPrefs.SetFloat(PREF_RY_PREFIX + i, savedRy[i]);
            PlayerPrefs.SetFloat(PREF_SC_PREFIX + i, savedSc[i]);
        }
        PlayerPrefs.SetInt(PREF_NUDGE_PX, nudgeStepPx);
        PlayerPrefs.Save();
    }

    public static void GetKeyLayout(int keyIdx, int defTopLeftX, int defTopLeftY, int baseSize, int visW, int visH,
                                    out int cx, out int cy, out float scale)
    {
        EnsureLoaded();
        if (keyIdx < 0 || keyIdx >= KEY_COUNT) keyIdx = 0;

        bool custom = IsEditing ? workHasCustom : hasCustom;
        float rx = IsEditing ? workRx[keyIdx] : savedRx[keyIdx];
        float ry = IsEditing ? workRy[keyIdx] : savedRy[keyIdx];
        scale = IsEditing ? workSc[keyIdx] : (custom ? savedSc[keyIdx] : 1f);
        scale = Mathf.Clamp(scale, MIN_SCALE, MAX_SCALE);

        if (!custom || rx < 0f || ry < 0f || visW <= 0 || visH <= 0)
        {
            cx = defTopLeftX + baseSize / 2;
            cy = defTopLeftY + baseSize / 2;
        }
        else
        {
            float half = baseSize * scale * 0.5f;
            float minX = half + 2f;
            float maxX = Mathf.Max(minX, visW - half - 2f);
            float minY = half + 2f;
            float maxY = Mathf.Max(minY, visH - half - 2f);
            cx = Mathf.RoundToInt(Mathf.Clamp(rx * visW, minX, maxX));
            cy = Mathf.RoundToInt(Mathf.Clamp(ry * visH, minY, maxY));
        }
    }

    public static bool IsPointerInKey(int px, int py, int cx, int cy, int baseHitSize, float scale)
    {
        int half = Mathf.Max(12, Mathf.RoundToInt(baseHitSize * scale * 0.5f));
        return px >= cx - half && px <= cx + half && py >= cy - half && py <= cy + half;
    }

    private static void InitWorkFromDefaultsIfNeeded(int visW, int visH, int defLX, int defLY, int defRX, int defRY, int defUX, int defUY, int defDX, int defDY, int baseSize)
    {
        if (workHasCustom) return;
        int[] defX = { defLX, defRX, defUX, defDX };
        int[] defY = { defLY, defRY, defUY, defDY };
        int halfBase = baseSize / 2;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            workRx[i] = (float)(defX[i] + halfBase) / Mathf.Max(1, visW);
            workRy[i] = (float)(defY[i] + halfBase) / Mathf.Max(1, visH);
            workSc[i] = 1f;
        }
        workHasCustom = true;
    }

    private static void NudgeSelectedKey(int dirX, int dirY, int visW, int visH,
                                         int defLX, int defLY, int defRX, int defRY, int defUX, int defUY, int defDX, int defDY, int baseSize)
    {
        CommitNudgeInputBuffer();
        InitWorkFromDefaultsIfNeeded(visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);

        int[] defX = { defLX, defRX, defUX, defDX };
        int[] defY = { defLY, defRY, defUY, defDY };
        int curCx, curCy;
        float curSc;
        GetKeyLayout(selectedKey, defX[selectedKey], defY[selectedKey], baseSize, visW, visH, out curCx, out curCy, out curSc);

        int halfInt = Mathf.CeilToInt(baseSize * curSc * 0.5f);
        int minX = halfInt + 2;
        int maxX = System.Math.Max(minX, visW - halfInt - 2);
        int minY = halfInt + 2;
        int maxY = System.Math.Max(minY, visH - halfInt - 2);

        int nextCx = Mathf.Clamp(curCx + dirX * nudgeStepPx, minX, maxX);
        int nextCy = Mathf.Clamp(curCy + dirY * nudgeStepPx, minY, maxY);

        workRx[selectedKey] = (float)nextCx / System.Math.Max(1, visW);
        workRy[selectedKey] = (float)nextCy / System.Math.Max(1, visH);
    }

    private static void GetCardRect(int visW, int visH, out int cardX, out int cardY, out int cardW, out int cardH)
    {
        cardW = System.Math.Min(236, System.Math.Max(198, visW - 24));
        cardH = 158;
        cardX = (visW - cardW) / 2;
        cardY = cardAtBottom ? System.Math.Max(6, visH - cardH - 8) : 8;
    }

    private static void GetNudgeLayout(int cardX, int cardY, int cardW,
                                       out int nudgeRowY, out int inputX, out int inputW, out int inputH,
                                       out int dpadW, out int dpadH,
                                       out int upX, out int upY,
                                       out int leftX, out int rightX, out int midY,
                                       out int downX, out int downY)
    {
        nudgeRowY = cardY + 59;
        inputW = 44;
        inputH = 16;
        inputX = cardX + cardW - 8 - inputW;

        dpadW = 48;
        dpadH = 15;
        int centerX = cardX + (cardW - dpadW) / 2;
        upX = centerX;
        upY = cardY + 79;

        leftX = centerX - dpadW - 8;
        rightX = centerX + dpadW + 8;
        midY = cardY + 97;

        downX = centerX;
        downY = cardY + 115;
    }

    /// <summary>
    /// Updates touch interactions while HUD Layout Editor is open.
    /// Returns: 0 = editing, 1 = saved & closed, 2 = cancelled & closed.
    /// </summary>
    public static int UpdateEditor(int visW, int visH,
                                   int defLX, int defLY, int defRX, int defRY, int defUX, int defUY, int defDX, int defDY,
                                   int baseSize, int px, int py,
                                   bool isPointerDown, bool isPointerJustRelease, bool isPointerClick)
    {
        if (!IsEditing) return 0;
        EnsureLoaded();
        UpdateNudgeInputState();

        int[] defX = { defLX, defRX, defUX, defDX };
        int[] defY = { defLY, defRY, defUY, defDY };
        int[] cxs = new int[KEY_COUNT];
        int[] cys = new int[KEY_COUNT];
        float[] scs = new float[KEY_COUNT];
        for (int i = 0; i < KEY_COUNT; i++)
        {
            GetKeyLayout(i, defX[i], defY[i], baseSize, visW, visH, out cxs[i], out cys[i], out scs[i]);
        }

        int cardX, cardY, cardW, cardH;
        GetCardRect(visW, visH, out cardX, out cardY, out cardW, out cardH);

        // Slider rect in logical coords
        int sliderY = cardY + 40;
        int minusX = cardX + 8;
        int plusX = cardX + cardW - 60;
        int trackX = minusX + 20;
        int trackW = System.Math.Max(40, plusX - trackX - 6);

        int nudgeRowY, inputX, inputW, inputH, dpadW, dpadH, upX, upY, leftX, rightX, midY, downX, downY;
        GetNudgeLayout(cardX, cardY, cardW, out nudgeRowY, out inputX, out inputW, out inputH,
                       out dpadW, out dpadH, out upX, out upY, out leftX, out rightX, out midY, out downX, out downY);

        bool pointerJustDown = isPointerDown && !wasPointerDown;
        wasPointerDown = isPointerDown;

        if (pointerJustDown)
        {
            bool inInputBox = (px >= inputX - 2 && px <= inputX + inputW + 2 && py >= nudgeRowY - 2 && py <= nudgeRowY + inputH + 2);
            if (!inInputBox && editingNudgeInput && nudgeMobileKb == null)
            {
                CommitNudgeInputBuffer();
                editingNudgeInput = false;
            }

            // 1. Check slider track drag first
            if (px >= trackX - 6 && px <= trackX + trackW + 6 && py >= sliderY - 4 && py <= sliderY + 18)
            {
                InitWorkFromDefaultsIfNeeded(visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                draggingSlider = true;
                float t = Mathf.Clamp01((px - trackX) / (float)trackW);
                workSc[selectedKey] = Mathf.Round((MIN_SCALE + t * (MAX_SCALE - MIN_SCALE)) * 20f) / 20f;
                return 0;
            }

            // 2. Check if pointer pressed inside control card (do not start key drag through card)
            bool inCard = (px >= cardX && px <= cardX + cardW && py >= cardY && py <= cardY + cardH);
            if (!inCard)
            {
                int hit = -1;
                for (int pass = 0; pass < 2 && hit < 0; pass++)
                {
                    for (int i = 0; i < KEY_COUNT; i++)
                    {
                        if (pass == 0 && i != selectedKey) continue;
                        if (pass == 1 && i == selectedKey) continue;
                        int half = Mathf.Max(18, Mathf.RoundToInt(baseSize * scs[i] * 0.5f) + 6);
                        if (px >= cxs[i] - half && px <= cxs[i] + half && py >= cys[i] - half && py <= cys[i] + half)
                        {
                            hit = i;
                            break;
                        }
                    }
                }
                if (hit >= 0)
                {
                    InitWorkFromDefaultsIfNeeded(visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                    selectedKey = hit;
                    draggingKey = hit;
                    dragOffX = px - cxs[hit];
                    dragOffY = py - cys[hit];
                    return 0;
                }
            }
        }

        if (isPointerDown)
        {
            if (draggingSlider)
            {
                float t = Mathf.Clamp01((px - trackX) / (float)trackW);
                workSc[selectedKey] = Mathf.Round((MIN_SCALE + t * (MAX_SCALE - MIN_SCALE)) * 20f) / 20f;
                return 0;
            }
            if (draggingKey >= 0)
            {
                float half = baseSize * workSc[draggingKey] * 0.5f;
                float nx = Mathf.Clamp(px - dragOffX, half + 2f, Mathf.Max(half + 2f, visW - half - 2f));
                float ny = Mathf.Clamp(py - dragOffY, half + 2f, Mathf.Max(half + 2f, visH - half - 2f));
                int snappedX = Mathf.RoundToInt(nx);
                int snappedY = Mathf.RoundToInt(ny);
                workRx[draggingKey] = (float)snappedX / Mathf.Max(1, visW);
                workRy[draggingKey] = (float)snappedY / Mathf.Max(1, visH);

                // Auto-flip control card to opposite edge if dragging key near card
                if (!cardAtBottom && snappedY < cardY + cardH + 12) cardAtBottom = true;
                else if (cardAtBottom && snappedY > cardY - 12) cardAtBottom = false;
                return 0;
            }
        }

        if (isPointerJustRelease)
        {
            bool wasDrag = (draggingKey >= 0 || draggingSlider);
            draggingKey = -1;
            draggingSlider = false;
            wasPointerDown = false;
            if (wasDrag) return 0;

            // Key selector tabs: [Trái] [Phải] [Nhảy] [Xuống]
            int tabY = cardY + 20;
            int tabGap = 3;
            int tabW = (cardW - 16 - tabGap * (KEY_COUNT - 1)) / KEY_COUNT;
            for (int i = 0; i < KEY_COUNT; i++)
            {
                int tx = cardX + 8 + i * (tabW + tabGap);
                if (px >= tx && px <= tx + tabW && py >= tabY && py <= tabY + 16)
                {
                    selectedKey = i;
                    return 0;
                }
            }

            // '-' / '+' fine scale buttons
            if (px >= minusX - 2 && px <= minusX + 18 && py >= sliderY - 2 && py <= sliderY + 17)
            {
                InitWorkFromDefaultsIfNeeded(visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                workSc[selectedKey] = Mathf.Clamp(Mathf.Round((workSc[selectedKey] - 0.05f) * 20f) / 20f, MIN_SCALE, MAX_SCALE);
                return 0;
            }
            if (px >= plusX - 2 && px <= plusX + 18 && py >= sliderY - 2 && py <= sliderY + 17)
            {
                InitWorkFromDefaultsIfNeeded(visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                workSc[selectedKey] = Mathf.Clamp(Mathf.Round((workSc[selectedKey] + 0.05f) * 20f) / 20f, MIN_SCALE, MAX_SCALE);
                return 0;
            }

            // OCD Numeric Input Box for Nudge Step
            if (px >= inputX - 2 && px <= inputX + inputW + 2 && py >= nudgeRowY - 2 && py <= nudgeRowY + inputH + 2)
            {
                editingNudgeInput = true;
                nudgeInputBuffer = nudgeStepPx.ToString();
                if (Application.isMobilePlatform)
                {
                    CloseMobileNudgeKb();
                    nudgeMobileKb = UnityEngine.TouchScreenKeyboard.Open(
                        nudgeInputBuffer,
                        UnityEngine.TouchScreenKeyboardType.NumberPad,
                        false, false, false, false,
                        "Khoảng cách mỗi lần nhích (px)");
                }
                else
                {
                    // Clear initial buffer on PC click-to-type or keep digits ready
                    nudgeInputBuffer = string.Empty;
                }
                return 0;
            }

            // 4 Directional Nudge Buttons (3 rows: Row 1 Trên, Row 2 Trái - Phải, Row 3 Dưới)
            if (px >= upX && px <= upX + dpadW && py >= upY && py <= upY + dpadH)
            {
                NudgeSelectedKey(0, -1, visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                return 0;
            }
            if (px >= leftX && px <= leftX + dpadW && py >= midY && py <= midY + dpadH)
            {
                NudgeSelectedKey(-1, 0, visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                return 0;
            }
            if (px >= rightX && px <= rightX + dpadW && py >= midY && py <= midY + dpadH)
            {
                NudgeSelectedKey(1, 0, visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                return 0;
            }
            if (px >= downX && px <= downX + dpadW && py >= downY && py <= downY + dpadH)
            {
                NudgeSelectedKey(0, 1, visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                return 0;
            }

            // Bottom action buttons: [Lưu] [Mặc định] [Hủy/Đóng]
            int actY = cardY + 135;
            int actGap = 5;
            int actW = (cardW - 16 - actGap * 2) / 3;
            int saveX = cardX + 8;
            int resetX = saveX + actW + actGap;
            int cancelX = resetX + actW + actGap;

            if (py >= actY - 2 && py <= actY + 19)
            {
                if (px >= saveX && px <= saveX + actW)
                {
                    SaveWorkToPrefs(visW, visH, defLX, defLY, defRX, defRY, defUX, defUY, defDX, defDY, baseSize);
                    CloseMobileNudgeKb();
                    editingNudgeInput = false;
                    IsEditing = false;
                    return 1;
                }
                if (px >= resetX && px <= resetX + actW)
                {
                    workHasCustom = false;
                    for (int i = 0; i < KEY_COUNT; i++)
                    {
                        workRx[i] = -1f;
                        workRy[i] = -1f;
                        workSc[i] = 1f;
                    }
                    return 0;
                }
                if (px >= cancelX && px <= cancelX + actW)
                {
                    CloseEditorDiscard();
                    return 2;
                }
            }
        }
        return 0;
    }

    private static void EnsureStyles(int zoom)
    {
        int z = Mathf.Max(1, zoom);
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.padding = new RectOffset(0, 0, 0, 0);
            titleStyle.margin = new RectOffset(0, 0, 0, 0);
            titleStyle.normal.textColor = new Color(1f, 0.92f, 0.62f, 1f);
        }
        if (subStyle == null)
        {
            subStyle = new GUIStyle(GUI.skin.label);
            subStyle.alignment = TextAnchor.MiddleCenter;
            subStyle.padding = new RectOffset(0, 0, 0, 0);
            subStyle.margin = new RectOffset(0, 0, 0, 0);
            subStyle.normal.textColor = new Color(0.82f, 0.87f, 0.94f, 1f);
        }
        if (labelLeftStyle == null)
        {
            labelLeftStyle = new GUIStyle(GUI.skin.label);
            labelLeftStyle.alignment = TextAnchor.MiddleLeft;
            labelLeftStyle.padding = new RectOffset(0, 0, 0, 0);
            labelLeftStyle.margin = new RectOffset(0, 0, 0, 0);
            labelLeftStyle.normal.textColor = new Color(0.90f, 0.93f, 0.98f, 1f);
        }
        if (inputBoxStyle == null)
        {
            inputBoxStyle = new GUIStyle(GUI.skin.label);
            inputBoxStyle.alignment = TextAnchor.MiddleCenter;
            inputBoxStyle.fontStyle = FontStyle.Bold;
            inputBoxStyle.padding = new RectOffset(0, 0, 0, 0);
            inputBoxStyle.margin = new RectOffset(0, 0, 0, 0);
            inputBoxStyle.normal.textColor = new Color(1f, 0.95f, 0.74f, 1f);
        }
        if (pillStyle == null)
        {
            pillStyle = new GUIStyle(GUI.skin.label);
            pillStyle.alignment = TextAnchor.MiddleCenter;
            pillStyle.fontStyle = FontStyle.Bold;
            pillStyle.padding = new RectOffset(0, 0, 0, 0);
            pillStyle.margin = new RectOffset(0, 0, 0, 0);
            pillStyle.normal.textColor = Color.white;
        }
        if (badgeStyle == null)
        {
            badgeStyle = new GUIStyle(GUI.skin.label);
            badgeStyle.alignment = TextAnchor.MiddleCenter;
            badgeStyle.fontStyle = FontStyle.Bold;
            badgeStyle.padding = new RectOffset(0, 0, 0, 0);
            badgeStyle.margin = new RectOffset(0, 0, 0, 0);
            badgeStyle.normal.textColor = Color.white;
        }
        if (lastFontZoom != z)
        {
            lastFontZoom = z;
            titleStyle.fontSize = Mathf.Max(11, 7 * z + 1);
            subStyle.fontSize = Mathf.Max(10, 6 * z + 1);
            labelLeftStyle.fontSize = Mathf.Max(10, 6 * z + 1);
            inputBoxStyle.fontSize = Mathf.Max(10, 6 * z + 2);
            pillStyle.fontSize = Mathf.Max(10, 6 * z + 2);
            badgeStyle.fontSize = Mathf.Max(9, 6 * z);
        }
    }

    private static void DrawRoundFillPx(Rect r, Color col, float radius)
    {
        GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, col, Vector4.zero, radius);
    }

    private static void DrawRoundBorderPx(Rect r, Color col, float bw, float radius)
    {
        GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, col, new Vector4(bw, bw, bw, bw), radius);
    }

    public static void DrawEditorBackdrop(int visW, int visH, int zoom)
    {
        if (!IsEditing || Event.current == null || Event.current.type != EventType.Repaint) return;
        int z = Mathf.Max(1, zoom);
        float sw = visW * z;
        float sh = visH * z;
        DrawRoundFillPx(new Rect(0f, 0f, sw, sh), new Color(0.02f, 0.03f, 0.06f, 0.56f), 0f);

        // Subtle alignment grid every 32 logical px
        Color gridCol = new Color(1f, 1f, 1f, 0.06f);
        int step = 32 * z;
        for (int gx = step; gx < sw; gx += step)
            DrawRoundFillPx(new Rect(gx, 0f, 1f, sh), gridCol, 0f);
        for (int gy = step; gy < sh; gy += step)
            DrawRoundFillPx(new Rect(0f, gy, sw, 1f), gridCol, 0f);
    }

    public static void DrawEditorForeground(int visW, int visH, int zoom,
                                            int defLX, int defLY, int defRX, int defRY, int defUX, int defUY, int defDX, int defDY,
                                            int baseSize)
    {
        if (!IsEditing || Event.current == null || Event.current.type != EventType.Repaint) return;
        int z = Mathf.Max(1, zoom);
        EnsureStyles(z);

        int[] defX = { defLX, defRX, defUX, defDX };
        int[] defY = { defLY, defRY, defUY, defDY };

        // 1. Selection rings & live percentage badges for the 3 keys
        for (int i = 0; i < KEY_COUNT; i++)
        {
            int cx, cy;
            float sc;
            GetKeyLayout(i, defX[i], defY[i], baseSize, visW, visH, out cx, out cy, out sc);
            bool sel = (i == selectedKey);
            float szPx = baseSize * sc * z;
            float padPx = 3f * z;
            Rect ringRect = new Rect(cx * z - szPx * 0.5f - padPx, cy * z - szPx * 0.5f - padPx, szPx + padPx * 2f, szPx + padPx * 2f);
            float rad = ringRect.width * 0.5f;
            if (sel)
            {
                DrawRoundFillPx(ringRect, new Color(1f, 0.84f, 0.30f, 0.14f), rad);
                DrawRoundBorderPx(ringRect, new Color(1f, 0.86f, 0.34f, 0.96f), Mathf.Max(2f, z * 0.65f), rad);
            }
            else
            {
                DrawRoundBorderPx(ringRect, new Color(0.75f, 0.85f, 0.98f, 0.55f), Mathf.Max(1.2f, z * 0.35f), rad);
            }

            string tag = KEY_NAMES[i] + " " + Mathf.RoundToInt(sc * 100f) + "%";
            float bw = 44f * z;
            float bh = 12f * z;
            float bx = Mathf.Clamp(cx * z - bw * 0.5f, 2f * z, visW * z - bw - 2f * z);
            float by = ringRect.y - bh - 2f * z;
            if (by < 2f * z) by = ringRect.yMax + 2f * z;
            Rect tagR = new Rect(bx, by, bw, bh);
            DrawRoundFillPx(tagR, sel ? new Color(0.24f, 0.18f, 0.06f, 0.92f) : new Color(0.08f, 0.10f, 0.15f, 0.85f), 4f * z);
            DrawRoundBorderPx(tagR, sel ? new Color(1f, 0.84f, 0.34f, 0.90f) : new Color(0.50f, 0.58f, 0.72f, 0.55f), Mathf.Max(1f, z * 0.3f), 4f * z);
            badgeStyle.normal.textColor = sel ? new Color(1f, 0.95f, 0.74f, 1f) : new Color(0.86f, 0.90f, 0.96f, 1f);
            GUI.Label(tagR, tag, badgeStyle);
        }

        // 2. Control Card (top-center or auto-flipped bottom-center)
        int cardX, cardY, cardW, cardH;
        GetCardRect(visW, visH, out cardX, out cardY, out cardW, out cardH);
        Rect cardR = new Rect(cardX * z, cardY * z, cardW * z, cardH * z);
        float cRad = 7f * z;
        DrawRoundFillPx(new Rect(cardR.x, cardR.y + 2f * z, cardR.width, cardR.height), new Color(0f, 0f, 0f, 0.48f), cRad);
        DrawRoundFillPx(cardR, new Color(0.06f, 0.08f, 0.13f, 0.95f), cRad);
        DrawRoundBorderPx(cardR, new Color(0.86f, 0.70f, 0.35f, 0.90f), Mathf.Max(1.5f, z * 0.45f), cRad);

        // Title (clean OCD title without parentheses)
        GUI.Label(new Rect(cardR.x + 6f * z, cardR.y + 3f * z, cardR.width - 12f * z, 14f * z),
                  "CHỈNH PHÍM DI CHUYỂN", titleStyle);

        // Key selector tabs
        int tabY = cardY + 20;
        int tabGap = 3;
        int tabW = (cardW - 16 - tabGap * (KEY_COUNT - 1)) / KEY_COUNT;
        for (int i = 0; i < KEY_COUNT; i++)
        {
            int tx = cardX + 8 + i * (tabW + tabGap);
            Rect tr = new Rect(tx * z, tabY * z, tabW * z, 16f * z);
            bool sel = (i == selectedKey);
            DrawRoundFillPx(tr, sel ? new Color(0.32f, 0.23f, 0.09f, 0.96f) : new Color(0.13f, 0.16f, 0.23f, 0.88f), 4f * z);
            DrawRoundBorderPx(tr, sel ? new Color(0.98f, 0.82f, 0.38f, 0.95f) : new Color(0.38f, 0.44f, 0.56f, 0.55f), Mathf.Max(1f, z * 0.35f), 4f * z);
            pillStyle.normal.textColor = sel ? new Color(1f, 0.95f, 0.76f, 1f) : new Color(0.80f, 0.85f, 0.92f, 1f);
            GUI.Label(tr, KEY_NAMES[i], pillStyle);
        }

        // Scale slider row
        int sliderY = cardY + 40;
        int minusX = cardX + 8;
        int plusX = cardX + cardW - 60;
        int trackX = minusX + 20;
        int trackW = System.Math.Max(40, plusX - trackX - 6);
        float curSc = Mathf.Clamp(workSc[selectedKey], MIN_SCALE, MAX_SCALE);
        float norm = Mathf.Clamp01((curSc - MIN_SCALE) / (MAX_SCALE - MIN_SCALE));

        Rect minusR = new Rect(minusX * z, sliderY * z, 15f * z, 15f * z);
        DrawRoundFillPx(minusR, new Color(0.16f, 0.20f, 0.28f, 0.95f), 4f * z);
        DrawRoundBorderPx(minusR, new Color(0.65f, 0.72f, 0.84f, 0.65f), Mathf.Max(1f, z * 0.3f), 4f * z);
        pillStyle.normal.textColor = Color.white;
        GUI.Label(minusR, "-", pillStyle);

        Rect plusR = new Rect(plusX * z, sliderY * z, 15f * z, 15f * z);
        DrawRoundFillPx(plusR, new Color(0.16f, 0.20f, 0.28f, 0.95f), 4f * z);
        DrawRoundBorderPx(plusR, new Color(0.65f, 0.72f, 0.84f, 0.65f), Mathf.Max(1f, z * 0.3f), 4f * z);
        GUI.Label(plusR, "+", pillStyle);

        // Track
        float trkY = (sliderY + 5.5f) * z;
        float trkH = 4f * z;
        Rect trkBg = new Rect(trackX * z, trkY, trackW * z, trkH);
        DrawRoundFillPx(trkBg, new Color(0.20f, 0.24f, 0.33f, 0.95f), trkH * 0.5f);
        Rect trkFill = new Rect(trackX * z, trkY, Mathf.Max(trkH, trackW * z * norm), trkH);
        DrawRoundFillPx(trkFill, new Color(0.95f, 0.76f, 0.28f, 0.98f), trkH * 0.5f);

        // Knob
        float knobSz = 11f * z;
        float knobX = trackX * z + trackW * z * norm - knobSz * 0.5f;
        float knobY = (sliderY + 7.5f) * z - knobSz * 0.5f;
        Rect knobR = new Rect(knobX, knobY, knobSz, knobSz);
        DrawRoundFillPx(knobR, new Color(1f, 0.95f, 0.78f, 1f), knobSz * 0.5f);
        DrawRoundBorderPx(knobR, new Color(0.86f, 0.60f, 0.16f, 1f), Mathf.Max(1.5f, z * 0.4f), knobSz * 0.5f);

        // Percentage readout
        Rect pctR = new Rect((plusX + 18) * z, sliderY * z, 36f * z, 15f * z);
        subStyle.normal.textColor = new Color(1f, 0.92f, 0.62f, 1f);
        GUI.Label(pctR, Mathf.RoundToInt(curSc * 100f) + "%", subStyle);

        // Subtle divider before nudge section
        DrawRoundFillPx(new Rect((cardX + 8) * z, (cardY + 57) * z, (cardW - 16) * z, Mathf.Max(1f, z * 0.35f)),
            new Color(0.75f, 0.65f, 0.40f, 0.22f), 0f);

        // Nudge distance row + OCD numeric input box
        int nudgeRowY, inputX, inputW, inputH, dpadW, dpadH, upX, upY, leftX, rightX, midY, downX, downY;
        GetNudgeLayout(cardX, cardY, cardW, out nudgeRowY, out inputX, out inputW, out inputH,
                       out dpadW, out dpadH, out upX, out upY, out leftX, out rightX, out midY, out downX, out downY);

        Rect lblR = new Rect((cardX + 8) * z, nudgeRowY * z, (inputX - cardX - 12) * z, inputH * z);
        GUI.Label(lblR, "Khoảng cách mỗi lần nhích", labelLeftStyle);

        Rect inpR = new Rect(inputX * z, nudgeRowY * z, inputW * z, inputH * z);
        Color inpBg = editingNudgeInput ? new Color(0.16f, 0.14f, 0.08f, 0.98f) : new Color(0.10f, 0.13f, 0.19f, 0.96f);
        Color inpBd = editingNudgeInput ? new Color(1f, 0.84f, 0.36f, 0.98f) : new Color(0.62f, 0.69f, 0.80f, 0.72f);
        DrawRoundFillPx(inpR, inpBg, 4f * z);
        DrawRoundBorderPx(inpR, inpBd, Mathf.Max(1.2f, z * (editingNudgeInput ? 0.5f : 0.35f)), 4f * z);

        string displayVal = editingNudgeInput
            ? (nudgeInputBuffer + (((int)(Time.realtimeSinceStartup * 2.5f) % 2 == 0) ? "|" : ""))
            : (nudgeStepPx + " px");
        GUI.Label(inpR, displayVal, inputBoxStyle);

        // 3-Row Directional Nudge Buttons: Row 1 [Trên], Row 2 [Trái] - [Phải], Row 3 [Dưới]
        DrawDpadButton(new Rect(upX * z, upY * z, dpadW * z, dpadH * z), "Trên", z);
        DrawDpadButton(new Rect(leftX * z, midY * z, dpadW * z, dpadH * z), "Trái", z);
        DrawDpadButton(new Rect(rightX * z, midY * z, dpadW * z, dpadH * z), "Phải", z);
        DrawDpadButton(new Rect(downX * z, downY * z, dpadW * z, dpadH * z), "Dưới", z);

        // Action buttons: [Lưu] [Mặc định] [Hủy/Đóng]
        int actY = cardY + 135;
        int actGap = 5;
        int actW = (cardW - 16 - actGap * 2) / 3;
        int saveX = cardX + 8;
        int resetX = saveX + actW + actGap;
        int cancelX = resetX + actW + actGap;

        DrawActionPill(new Rect(saveX * z, actY * z, actW * z, 17f * z), "Lưu",
            new Color(0.11f, 0.44f, 0.28f, 0.96f), new Color(0.32f, 0.88f, 0.58f, 0.95f), z);
        DrawActionPill(new Rect(resetX * z, actY * z, actW * z, 17f * z), "Mặc định",
            new Color(0.36f, 0.25f, 0.09f, 0.95f), new Color(0.92f, 0.72f, 0.34f, 0.88f), z);
        DrawActionPill(new Rect(cancelX * z, actY * z, actW * z, 17f * z), "Hủy / Đóng",
            new Color(0.28f, 0.12f, 0.14f, 0.95f), new Color(0.82f, 0.42f, 0.44f, 0.85f), z);
    }

    private static void DrawDpadButton(Rect r, string text, int z)
    {
        float rad = 4f * z;
        DrawRoundFillPx(r, new Color(0.15f, 0.19f, 0.28f, 0.95f), rad);
        DrawRoundBorderPx(r, new Color(0.76f, 0.64f, 0.38f, 0.82f), Mathf.Max(1f, z * 0.35f), rad);
        pillStyle.normal.textColor = new Color(0.96f, 0.94f, 0.86f, 1f);
        GUI.Label(r, text, pillStyle);
    }

    private static void DrawActionPill(Rect r, string text, Color bg, Color border, int z)
    {
        float rad = 4.5f * z;
        DrawRoundFillPx(r, bg, rad);
        DrawRoundBorderPx(r, border, Mathf.Max(1.2f, z * 0.38f), rad);
        pillStyle.normal.textColor = Color.white;
        GUI.Label(r, text, pillStyle);
    }
}
