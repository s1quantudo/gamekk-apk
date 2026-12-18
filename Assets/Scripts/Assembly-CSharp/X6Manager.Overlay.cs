using System;
using System.Text;
using UnityEngine;

public static partial class X6Manager
{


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

    private static Font _uiDynamicFont;
    private static bool _uiDynamicFontTried;

    public static Font GetCleanUiFont()
    {
        if (!_uiDynamicFontTried)
        {
            _uiDynamicFontTried = true;
            _uiDynamicFont = Resources.Load<Font>("res/x2/normalFont1");
        }
        return _uiDynamicFont;
    }

    private static void EnsureGuiStyle()
    {
        int z = GetUiScale();
        if (whiteTex == null)
        {
            whiteTex = Texture2D.whiteTexture;
        }
        EnsureProceduralAssets();
        GetCleanUiFont();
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

    private static bool btnPosLoaded;
    private static float cachedBtnX;
    private static float cachedBtnY;
    private static bool btnPortPosLoaded;
    private static float cachedPortBtnX;
    private static float cachedPortBtnY;

    private static Rect GetTabButtonRect()
    {
        int z = GetUiScale();
        if (J2meKeypadOverlay.IsActive)
        {
            if (!btnPortPosLoaded)
            {
                float defX = 4f * z;
                float defY = J2meKeypadOverlay.GameViewportTopPx + 3f * z;
                cachedPortBtnX = PlayerPrefs.GetFloat(PREF_BTN_X_PORT, defX);
                cachedPortBtnY = PlayerPrefs.GetFloat(PREF_BTN_Y_PORT, defY);
                btnPortPosLoaded = true;
            }
            return new Rect(ClampBtnX(cachedPortBtnX), ClampBtnY(cachedPortBtnY), TAB_BTN_W, TAB_BTN_H);
        }

        // Mặc định nằm ngay bên phải thanh HP/MP (logical x=148, y=4), hoàn toàn thoáng và không đè Minimap/Menu/Timer.
        if (!btnPosLoaded)
        {
            float defX = 148f * z;
            float defY = 4f * z;
            cachedBtnX = PlayerPrefs.GetFloat(PREF_BTN_X, defX);
            cachedBtnY = PlayerPrefs.GetFloat(PREF_BTN_Y, defY);
            btnPosLoaded = true;
        }

        float x = ClampBtnX(cachedBtnX);
        float y = ClampBtnY(cachedBtnY);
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
        float minY = J2meKeypadOverlay.IsActive ? (J2meKeypadOverlay.GameViewportTopPx + 4f) : 4f;
        float limitH = J2meKeypadOverlay.IsActive ? J2meKeypadOverlay.KeypadTopPx : Screen.height;
        float maxY = limitH - TAB_BTN_H - 4f;
        if (maxY < minY) maxY = minY;
        if (y < minY) y = minY;
        if (y > maxY) y = maxY;
        return y;
    }

    private static void SaveBtnPos(float x, float y, bool flushPrefs = true)
    {
        if (IsResetting) return;
        x = ClampBtnX(x);
        y = ClampBtnY(y);
        if (J2meKeypadOverlay.IsActive)
        {
            cachedPortBtnX = x;
            cachedPortBtnY = y;
            btnPortPosLoaded = true;
            if (flushPrefs)
            {
                PlayerPrefs.SetFloat(PREF_BTN_X_PORT, x);
                PlayerPrefs.SetFloat(PREF_BTN_Y_PORT, y);
                PlayerPrefs.Save();
            }
            return;
        }
        cachedBtnX = x;
        cachedBtnY = y;
        btnPosLoaded = true;
        if (flushPrefs)
        {
            PlayerPrefs.SetFloat(PREF_BTN_X, x);
            PlayerPrefs.SetFloat(PREF_BTN_Y, y);
            PlayerPrefs.Save();
        }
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
                        SaveBtnPos(nx, ny, false);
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
                        if (J2meKeypadOverlay.IsActive) SaveBtnPos(cachedPortBtnX, cachedPortBtnY, true);
                        else SaveBtnPos(cachedBtnX, cachedBtnY, true);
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

    private static string _toastMsg = string.Empty;
    private static double _toastUntil = 0d;
    private static GUIStyle _toastStyle;
    private static GUIStyle _topTabNumStyle;
    private static GUIStyle _topTabAddStyle;

    private static void ShowTabToast(int tab, bool openingNew)
    {
        string cname = GetLiveCharName(tab);
        if (!string.IsNullOrEmpty(cname))
        {
            _toastMsg = "Tab " + (tab + 1) + " - " + cname;
        }
        else if (openingNew)
        {
            _toastMsg = "Mở Tab " + (tab + 1) + " / " + MAX_TAB;
        }
        else
        {
            _toastMsg = "Tab " + (tab + 1) + " / " + MAX_TAB;
        }
        _toastUntil = Time.realtimeSinceStartupAsDouble + 1.45d;
    }

    public static void ShowHintToast(string msg, double durationSec = 1.1d)
    {
        if (string.IsNullOrEmpty(msg)) return;
        _toastMsg = msg;
        _toastUntil = Time.realtimeSinceStartupAsDouble + durationSec;
    }

    private static void DrawPortraitTabToast()
    {
        double remain = _toastUntil - Time.realtimeSinceStartupAsDouble;
        if (string.IsNullOrEmpty(_toastMsg) || remain <= 0d)
        {
            return;
        }
        EnsureGuiStyle();
        int z = GetUiScale();
        Font cleanFont = GetCleanUiFont();
        if (_toastStyle == null)
        {
            _toastStyle = new GUIStyle(GUI.skin.label);
            _toastStyle.alignment = TextAnchor.MiddleCenter;
            _toastStyle.fontStyle = FontStyle.Normal;
            _toastStyle.padding = new RectOffset(0, 0, 0, 0);
            _toastStyle.margin = new RectOffset(0, 0, 0, 0);
            _toastStyle.wordWrap = false;
            _toastStyle.clipping = TextClipping.Overflow;
        }
        if (cleanFont != null)
        {
            _toastStyle.font = cleanFont;
        }
        _toastStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(7.0f * z), 13, 28);
        float alpha = (remain < 0.25d) ? Mathf.Clamp01((float)(remain / 0.25d)) : 1f;
        Vector2 sz = _toastStyle.CalcSize(new GUIContent(_toastMsg));
        float padX = Mathf.Max(14f, 6.5f * z);
        float padY = Mathf.Max(5f, 2.4f * z);
        float w = Mathf.Min(Screen.width - 28f, sz.x + padX * 2f);
        float h = sz.y + padY * 2f;
        float x = (Screen.width - w) * 0.5f;
        float y = J2meKeypadOverlay.GameViewportTopPx + Mathf.Max(8f, 7f * z);
        Rect r = new Rect(x, y, w, h);
        float rad = h * 0.48f;
        DrawRoundFill(new Rect(r.x, r.y + 2f, r.width, r.height), new Color(0f, 0f, 0f, 0.42f * alpha), rad);
        DrawRoundFill(r, new Color(0.08f, 0.06f, 0.08f, 0.90f * alpha), rad);
        DrawRoundBorder(r, new Color(0.95f, 0.74f, 0.34f, 0.92f * alpha), Mathf.Max(1.2f, z * 0.35f), rad);
        // Subtle 1px drop shadow for razor-sharp readability
        _toastStyle.normal.textColor = new Color(0f, 0f, 0f, 0.70f * alpha);
        GUI.Label(new Rect(r.x, r.y + Mathf.Max(1f, z * 0.3f), r.width, r.height), _toastMsg, _toastStyle);
        _toastStyle.normal.textColor = new Color(1f, 0.95f, 0.80f, alpha);
        GUI.Label(r, _toastMsg, _toastStyle);
    }

    private static int GetEffectiveTabRowH(int limitH, int pad, int gap)
    {
        int avail = limitH - 16 - pad * 2 - (MAX_TAB - 1) * gap;
        if (avail <= 0) return TAB_ROW_H;
        int fit = avail / MAX_TAB;
        return Mathf.Clamp(Mathf.Min(TAB_ROW_H, fit), 18, TAB_ROW_H);
    }

    private static Rect GetTabPanelRect()
    {
        Rect btn = GetTabButtonRect();
        int z = GetUiScale();
        int pad = Mathf.Max(5, z * 3);
        int gap = Mathf.Max(2, z);
        int minY = J2meKeypadOverlay.IsActive ? (J2meKeypadOverlay.GameViewportTopPx + 4) : 4;
        int limitH = J2meKeypadOverlay.IsActive ? J2meKeypadOverlay.KeypadTopPx : Screen.height;
        int rowH = GetEffectiveTabRowH(limitH, pad, gap);
        int panelH = MAX_TAB * rowH + (MAX_TAB - 1) * gap + pad * 2;
        int x = (int)btn.x;
        int maxX = Screen.width - TAB_PANEL_W - 4;
        if (maxX < 4) maxX = 4;
        if (x < 4) x = 4;
        if (x > maxX) x = maxX;
        int y = (int)(btn.y + TAB_BTN_H + Mathf.Max(3, z));
        if (y + panelH > limitH - 4)
        {
            int aboveY = (int)(btn.y - panelH - Mathf.Max(3, z));
            y = (aboveY >= minY) ? aboveY : Mathf.Max(minY, limitH - panelH - 4);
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

    private static bool TryGetTopCutoutSpan(float rectY, float rectH, out float cutMinX, out float cutMaxX)
    {
        cutMinX = 0f;
        cutMaxX = 0f;
        Rect[] cutouts = Screen.cutouts;
        if (cutouts == null || cutouts.Length == 0) return false;
        int sh = Screen.height;
        bool found = false;
        for (int c = 0; c < cutouts.Length; c++)
        {
            Rect cr = cutouts[c];
            if (cr.width <= 0f || cr.height <= 0f) continue;
            float cgTop = sh - cr.yMax;
            float cgBot = sh - cr.yMin;
            if (rectY < cgBot + 2f && rectY + rectH > cgTop - 2f)
            {
                if (!found)
                {
                    cutMinX = cr.xMin;
                    cutMaxX = cr.xMax;
                    found = true;
                }
                else
                {
                    if (cr.xMin < cutMinX) cutMinX = cr.xMin;
                    if (cr.xMax > cutMaxX) cutMaxX = cr.xMax;
                }
            }
        }
        return found;
    }

    private static bool DrawPortraitTopTabBar(Event ev, bool isRepaint, bool isMouse)
    {
        int barH = J2meKeypadOverlay.GameViewportTopPx;
        if (barH <= 0) return false;
        EnsureGuiStyle();

        int sw = Screen.width;
        bool eaten = false;

        // Nền kín hoàn toàn (không trong suốt) vùng né tai thỏ / đục lỗ
        if (isRepaint)
        {
            DrawRoundFill(new Rect(0f, 0f, sw, barH), new Color(0.085f, 0.055f, 0.062f, 1.00f), 0f);
            DrawRoundFill(new Rect(0f, barH * 0.45f, sw, barH * 0.55f), new Color(0.115f, 0.072f, 0.078f, 1.00f), 0f);
            float seamH = Mathf.Clamp(barH * 0.04f, 1.8f, 3.2f);
            DrawRoundFill(new Rect(0f, barH - seamH, sw, seamH), new Color(0.66f, 0.37f, 0.21f, 0.96f), 0f);
        }

        // Các ô Tab mở rộng +50% cho dễ bấm + dấu '+' (ẩn khi đủ 9 tab) + nút 'X' góc phải đóng tab đang focus
        float rectH = Mathf.Clamp(barH * 0.72f, 26f, 82f);
        float rectY = Mathf.Max(2f, barH - rectH - Mathf.Clamp(barH * 0.10f, 3f, 8f));
        float padX = Mathf.Clamp(sw * 0.016f, 8f, 20f);
        float closeW = Mathf.Clamp(rectH * 0.86f, 24f, 68f);
        Rect closeR = new Rect(sw - padX - closeW, rectY, closeW, rectH);

        float idealW = Mathf.Clamp(rectH * 1.02f, 27f, 84f);
        float gap = Mathf.Clamp(idealW * 0.11f, 4f, 10f);
        float cutMinX, cutMaxX;
        bool hasCutout = TryGetTopCutoutSpan(rectY, rectH, out cutMinX, out cutMaxX);
        // Khoảng cách đối xứng hai bên đục lỗ / viên thuốc / tai thỏ (tự động hoàn toàn theo Screen.cutouts)
        float symCutPad = Mathf.Clamp(sw * 0.012f, 8f, 18f);
        float leftEdge = padX;
        float rightLimit = closeR.x - Mathf.Clamp(sw * 0.012f, 7f, 16f);
        float leftLimit = rightLimit;
        float rightStart = leftEdge;
        float rectW = idealW;
        int leftCap = 99;

        if (hasCutout && cutMinX - symCutPad > leftEdge + rectH * 0.65f)
        {
            leftLimit = cutMinX - symCutPad;
            rightStart = cutMaxX + symCutPad;
            float leftAvail = leftLimit - leftEdge;
            float rightAvail = Mathf.Max(0f, rightLimit - rightStart);

            int lcIdeal = Mathf.Max(1, Mathf.FloorToInt((leftAvail + gap) / (idealW + gap)));
            int rcIdeal = Mathf.Max(0, Mathf.FloorToInt((rightAvail + gap) / (idealW + gap)));
            if (lcIdeal + rcIdeal >= MAX_TAB)
            {
                leftCap = Mathf.Min(lcIdeal, MAX_TAB);
                int needRight = Mathf.Max(0, MAX_TAB - leftCap);
                float wFitLeft = (leftAvail - (leftCap - 1) * gap) / leftCap;
                float wMaxRight = (needRight > 0) ? ((rightAvail - (needRight - 1) * gap) / needRight) : (rectH * 1.15f);
                rectW = Mathf.Clamp(Mathf.Min(wFitLeft, wMaxRight), 22f, rectH * 1.15f);
                // Căn đều khoảng cách phía trái để mép ô cuối chạm đúng leftLimit (đối xứng 2 bên đục lỗ)
                if (leftCap > 1 && leftCap * rectW + (leftCap - 1) * gap < leftAvail)
                {
                    float stretchedGap = Mathf.Clamp((leftAvail - leftCap * rectW) / (leftCap - 1), gap, 16f);
                    if (needRight == 0 || needRight * rectW + (needRight - 1) * stretchedGap <= rightAvail + 1f)
                    {
                        gap = stretchedGap;
                    }
                }
            }
            else
            {
                // Đục lỗ rộng (viên thuốc / Dynamic Island): tối ưu chia trái-phải để đủ cả 9 tab rộng nhất có thể
                float bestW = 18f;
                int bestLc = Mathf.Clamp(lcIdeal, 1, MAX_TAB);
                for (int lc = 1; lc <= MAX_TAB; lc++)
                {
                    int rc = MAX_TAB - lc;
                    float wL = (leftAvail - (lc - 1) * gap) / lc;
                    float wR = (rc > 0) ? ((rightAvail - (rc - 1) * gap) / rc) : wL;
                    float cand = Mathf.Min(wL, wR);
                    if (cand > bestW)
                    {
                        bestW = cand;
                        bestLc = lc;
                    }
                }
                leftCap = bestLc;
                rectW = Mathf.Clamp(bestW, 18f, rectH * 1.15f);
            }
        }
        else if (!hasCutout)
        {
            float totalAvail = rightLimit - leftEdge;
            float maxAll = (totalAvail - (MAX_TAB - 1) * gap) / MAX_TAB;
            if (maxAll < rectW)
            {
                rectW = Mathf.Max(18f, maxAll);
            }
        }
        else
        {
            // Đục lỗ nằm sát mép trái: xếp tất cả từ sau đục lỗ
            leftEdge = cutMaxX + symCutPad;
            leftLimit = rightLimit;
            rightStart = leftEdge;
            hasCutout = false;
            float totalAvail = rightLimit - leftEdge;
            float maxAll = (totalAvail - (MAX_TAB - 1) * gap) / MAX_TAB;
            if (maxAll < rectW)
            {
                rectW = Mathf.Max(18f, maxAll);
            }
        }

        float minDim = Mathf.Min(rectW, rectH);
        float rad = Mathf.Clamp(minDim * 0.16f, 4f, 10f);
        Font cleanFont = GetCleanUiFont();

        if (_topTabNumStyle == null)
        {
            _topTabNumStyle = new GUIStyle(GUI.skin.label);
            _topTabNumStyle.alignment = TextAnchor.MiddleCenter;
            _topTabNumStyle.fontStyle = FontStyle.Normal;
            _topTabNumStyle.padding = new RectOffset(0, 0, 0, 0);
            _topTabNumStyle.margin = new RectOffset(0, 0, 0, 0);
            _topTabNumStyle.clipping = TextClipping.Overflow;
        }
        if (cleanFont != null) _topTabNumStyle.font = cleanFont;
        _topTabNumStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(minDim * 0.44f), 12, 30);

        if (_topTabAddStyle == null)
        {
            _topTabAddStyle = new GUIStyle(GUI.skin.label);
            _topTabAddStyle.alignment = TextAnchor.MiddleCenter;
            _topTabAddStyle.fontStyle = FontStyle.Normal;
            _topTabAddStyle.padding = new RectOffset(0, 0, 0, 0);
            _topTabAddStyle.margin = new RectOffset(0, 0, 0, 0);
            _topTabAddStyle.clipping = TextClipping.Overflow;
        }
        if (cleanFont != null) _topTabAddStyle.font = cleanFont;
        _topTabAddStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(Mathf.Min(closeW, rectH) * 0.50f), 14, 34);

        int openedCount = 0;
        int slotIdx = 0;
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (!booted[i]) continue;
            openedCount++;

            float itemX;
            if (hasCutout && slotIdx >= leftCap)
            {
                itemX = rightStart + (slotIdx - leftCap) * (rectW + gap);
            }
            else
            {
                itemX = leftEdge + slotIdx * (rectW + gap);
            }
            slotIdx++;
            if (itemX + rectW > rightLimit + 1f) break;

            Rect r = new Rect(itemX, rectY, rectW, rectH);
            if (isMouse && Clicked(r))
            {
                SwitchTabFromHotkey(i);
                consumeTouchUntilRelease = true;
                eaten = true;
            }

            if (isRepaint)
            {
                bool isActive = (i == currentTab);
                bool isOnline = IsTabOnline(i);
                Color bg = isActive
                    ? new Color(0.68f, 0.19f, 0.10f, 0.98f)
                    : (isOnline ? new Color(0.09f, 0.24f, 0.19f, 0.96f) : new Color(0.18f, 0.14f, 0.11f, 0.95f));
                Color bd = isActive
                    ? new Color(1.00f, 0.87f, 0.44f, 1.00f)
                    : (isOnline ? new Color(0.26f, 0.72f, 0.54f, 0.90f) : new Color(0.66f, 0.52f, 0.34f, 0.85f));
                float bw = isActive ? Mathf.Clamp(minDim * 0.045f, 1.6f, 3.2f) : Mathf.Clamp(minDim * 0.030f, 1.1f, 2.2f);
                DrawRoundFill(r, bg, rad);
                DrawRoundBorder(r, bd, bw, rad);

                _topTabNumStyle.normal.textColor = isActive
                    ? new Color(1.00f, 0.96f, 0.82f, 1f)
                    : new Color(0.84f, 0.96f, 0.90f, 0.96f);
                Rect lblR = new Rect(r.x, r.y, r.width, r.height * 0.78f);
                GUI.Label(lblR, (i + 1).ToString(), _topTabNumStyle);

                float dotSz = Mathf.Clamp(minDim * 0.14f, 3.5f, 7f);
                Rect dotR = new Rect(r.x + (r.width - dotSz) * 0.5f, r.yMax - dotSz - Mathf.Max(2f, rectH * 0.09f), dotSz, dotSz);
                Color dotCol = isActive
                    ? new Color(1f, 0.89f, 0.42f, 1f)
                    : (isOnline ? new Color(0.32f, 0.95f, 0.62f, 1f) : new Color(0.88f, 0.65f, 0.28f, 0.85f));
                DrawRoundFill(dotR, dotCol, dotSz * 0.5f);
            }
        }

        // Bên phải tab cuối cùng có dấu '+' để thêm tab mới; đủ 9 tab thì ẩn dấu '+'
        if (openedCount < MAX_TAB)
        {
            float addX = (hasCutout && slotIdx >= leftCap)
                ? (rightStart + (slotIdx - leftCap) * (rectW + gap))
                : (leftEdge + slotIdx * (rectW + gap));
            if (addX + rectW <= rightLimit + 1f)
            {
                Rect addR = new Rect(addX, rectY, rectW, rectH);
                if (isMouse && Clicked(addR))
                {
                    OpenNextAvailableTab();
                    consumeTouchUntilRelease = true;
                    eaten = true;
                }
                if (isRepaint)
                {
                    DrawRoundFill(addR, new Color(0.17f, 0.11f, 0.09f, 0.96f), rad);
                    DrawRoundBorder(addR, new Color(0.82f, 0.60f, 0.30f, 0.92f), Mathf.Clamp(minDim * 0.032f, 1.2f, 2.4f), rad);
                    _topTabAddStyle.normal.textColor = new Color(1.00f, 0.88f, 0.48f, 1f);
                    GUI.Label(addR, "+", _topTabAddStyle);
                }
            }
        }

        // Nút '×' góc phải thanh trên cùng: đóng tab đang focus -> tự chuyển về tab gần nhất bên trái
        bool canCloseFocused = (currentTab > 0 && booted[currentTab]);
        if (isMouse && Clicked(closeR))
        {
            RequestCloseActiveTab();
            consumeTouchUntilRelease = true;
            eaten = true;
        }
        if (isRepaint)
        {
            Color closeBg = canCloseFocused
                ? new Color(0.56f, 0.13f, 0.12f, 0.96f)
                : new Color(0.16f, 0.12f, 0.12f, 0.72f);
            Color closeBd = canCloseFocused
                ? new Color(0.98f, 0.52f, 0.42f, 0.96f)
                : new Color(0.46f, 0.36f, 0.32f, 0.62f);
            DrawRoundFill(closeR, closeBg, rad);
            DrawRoundBorder(closeR, closeBd, Mathf.Max(1.2f, closeW * 0.045f), rad);
            _topTabAddStyle.normal.textColor = canCloseFocused
                ? new Color(1.00f, 0.92f, 0.88f, 1f)
                : new Color(0.65f, 0.55f, 0.52f, 0.70f);
            GUI.Label(closeR, "X", _topTabAddStyle);
        }

        if (!eaten && isMouse && ev.type == EventType.MouseDown && ev.mousePosition.y < barH)
        {
            consumeTouchUntilRelease = true;
            ev.Use();
            eaten = true;
        }
        return eaten;
    }

    public static bool IsGuiPointOnOverlay(float mx, float my)
    {
        if (!mainBooted || TouchKeyLayout.IsEditing || J2meKeypadOverlay.IsEditing) return false;
        if (J2meKeypadOverlay.IsActive)
        {
            return J2meKeypadOverlay.GameViewportTopPx > 0 && my < J2meKeypadOverlay.GameViewportTopPx;
        }
        Vector2 pos = new Vector2(mx, my);
        if (GetTabButtonRect().Contains(pos)) return true;
        if (showPanel && GetTabPanelRect().Contains(pos)) return true;
        return false;
    }

    public static bool IsUnityPointerOnOverlay()
    {
        if (!mainBooted) return false;
        Vector3 mp = Input.mousePosition;
        return IsGuiPointOnOverlay(mp.x, Screen.height - mp.y);
    }

    public static bool ShouldBlockGamePointer()
    {
        if (!mainBooted) return false;
        if (TouchKeyLayout.IsEditing || J2meKeypadOverlay.IsEditing) return false;
        if (J2meKeypadOverlay.IsActive)
        {
            return IsUnityPointerOnOverlay();
        }
        if (TouchKeyLayout.IsEditing || J2meKeypadOverlay.IsEditing) return false;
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
            using (GameContext.Enter(Tabs[tab]))
            {
                return Session_ME.connected;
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
            using (GameContext.Enter(Tabs[tab]))
            {
                Char me = Char.getMyChar();
                cname = (me != null) ? me.cName : null;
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
        if (TouchKeyLayout.IsEditing || J2meKeypadOverlay.IsEditing) return false;
        Event ev = Event.current;
        if (ev == null) return false;
        bool isRepaint = (ev.type == EventType.Repaint);
        bool isMouse = (ev.type == EventType.MouseDown || ev.type == EventType.MouseDrag || ev.type == EventType.MouseUp);
        if (!isRepaint && !isMouse) return false;
        if (isRepaint) EnsureGuiStyle();

        // Màn dọc: vùng né đục lỗ phía trên hiển thị thanh Tab hình chữ nhật đứng + dấu '+' (ẩn khi đủ 9 tab)
        if (J2meKeypadOverlay.IsActive)
        {
            showPanel = false;
            bool barEaten = DrawPortraitTopTabBar(ev, isRepaint, isMouse);
            if (isRepaint)
            {
                DrawPortraitTabToast();
            }
            return barEaten;
        }

        bool eaten = false;
        int z = GetUiScale();
        Rect btn = GetTabButtonRect();

        // Nút X6 giữ nguyên cơ chế kéo-thả tự do; click thường sẽ bung/ẩn panel.
        if (isMouse && HandleDrag(btn))
        {
            eaten = true;
            btn = GetTabButtonRect();
        }

        if (isRepaint)
        {
            float borderW = Mathf.Max(1.4f, z * 0.45f);
            float headerRadius = Application.isMobilePlatform ? (6f * z) : 7f;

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
            GUI.Label(labelRect, "X9 Tab" + (currentTab + 1), tabButtonStyle);

            Rect chevRect = new Rect(btn.x + btn.width - padR - chevSize, btn.y + (btn.height - chevSize) * 0.5f, chevSize, chevSize);
            GUI.DrawTexture(chevRect, showPanel ? texChevronUp : texChevronDown, ScaleMode.StretchToFill, true);
        }

        if (showPanel)
        {
            Rect panel = GetTabPanelRect();
            int pad = Mathf.Max(5, z * 3);
            int gap = Mathf.Max(2, z);
            int rowH = GetEffectiveTabRowH(Screen.height, pad, gap);

            if (isRepaint)
            {
                float panelRadius = Application.isMobilePlatform ? (7f * z) : 8f;
                DrawRoundFill(new Rect(panel.x, panel.y + Mathf.Max(2f, z * 0.7f), panel.width, panel.height), new Color(0f, 0f, 0f, 0.48f), panelRadius);
                DrawRoundFill(panel, new Color(0.06f, 0.08f, 0.13f, 0.94f), panelRadius);
                DrawRoundBorder(panel, new Color(0.76f, 0.62f, 0.36f, 0.74f), Mathf.Max(1.2f, z * 0.38f), panelRadius);
            }

            float rowRadius = Application.isMobilePlatform ? (5f * z) : 6f;
            int gradFrame = ((int)(Time.realtimeSinceStartup * 18f)) % GRAD_FRAMES;
            float activeBorderW = Mathf.Max(2.0f, z * 0.62f);
            float openBorderW = Mathf.Max(1.2f, z * 0.38f);
            float emptyBorderW = Mathf.Max(1.0f, z * 0.28f);

            for (int i = 0; i < MAX_TAB; i++)
            {
                Rect row = new Rect(panel.x + pad, panel.y + pad + i * (rowH + gap), panel.width - pad * 2, rowH);

                if (isMouse && Clicked(row))
                {
                    RequestSwitchTab(i);
                    consumeTouchUntilRelease = true;
                    eaten = true;
                }

                if (!isRepaint) continue;

                bool isActive = (i == currentTab);
                bool isOpened = booted[i];
                bool isOnline = isOpened && IsTabOnline(i);

                float iconSize;
                Texture2D iconTex;
                Color textColor;

                if (isActive)
                {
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
            if (!eaten && ev.type == EventType.MouseDown && ev.button == 0
                && !btn.Contains(ev.mousePosition) && !panel.Contains(ev.mousePosition))
            {
                showPanel = false;
                consumeTouchUntilRelease = true;
                ev.Use();
                eaten = true;
            }
        }
        return eaten;
    }
}
