using System.Collections.Generic;
using UnityEngine;

public class mGraphics
{
    // ─────────────────────────────────────────────
    // Constants
    // ─────────────────────────────────────────────
    public static int HCENTER = 1;
    public static int VCENTER  = 2;
    public static int LEFT     = 4;
    public static int RIGHT    = 8;
    public static int TOP      = 16;
    public static int BOTTOM   = 32;

    public const int BASELINE          = 64;
    public const int SOLID             = 0;
    public const int DOTTED            = 1;
    public const int TRANS_MIRROR      = 2;
    public const int TRANS_MIRROR_ROT180 = 1;
    public const int TRANS_MIRROR_ROT270 = 4;
    public const int TRANS_MIRROR_ROT90  = 7;
    public const int TRANS_NONE        = 0;
    public const int TRANS_ROT180      = 3;
    public const int TRANS_ROT270      = 6;
    public const int TRANS_ROT90       = 5;

    public static int zoomLevel = 1;

    // ─────────────────────────────────────────────
    // Color state — lưu dưới dạng Color32 để tránh float string
    // ─────────────────────────────────────────────
    private float r, g, b, a = 1f;

    // ─────────────────────────────────────────────
    // Clip / Translate state
    // ─────────────────────────────────────────────
    public int clipX, clipY, clipW, clipH;
    private bool isClip;
    private bool isTranslate;
    private int translateX, translateY;
    private int clipTX, clipTY;

    // ─────────────────────────────────────────────
    // Texture cache — giữ lại Hashtable cũ để tương thích với code khác dùng cachedTextures
    // ─────────────────────────────────────────────
    public static System.Collections.Hashtable cachedTextures = new System.Collections.Hashtable();

    // ─────────────────────────────────────────────
    // Reusable structs — tránh new Rect() mỗi frame
    // ─────────────────────────────────────────────
    private Rect  _drawRect   = new Rect();
    private Rect  _clipRect   = new Rect();
    private Rect  _uvRect     = new Rect();
    private Rect  _intersectResult = new Rect();

    private Vector2 pos             = Vector2.zero;
    private Vector2 size            = new Vector2(128f, 128f);
    private Vector2 relativePosition= Vector2.zero;
    private Vector2 pivot           = Vector2.zero;
    private Matrix4x4 matrixBackup;

    private static readonly Color32 ColorWhite32 = new Color32(255, 255, 255, 255);

    private int currentBGColor = -1;

    // ─────────────────────────────────────────────
    // Translate / Clip
    // ─────────────────────────────────────────────
    public void translate(int tx, int ty)
    {
        translateX += tx * zoomLevel;
        translateY += ty * zoomLevel;
        isTranslate = (translateX != 0 || translateY != 0);
    }

    public int getTranslateX() => translateX / zoomLevel;
    public int getTranslateY() => translateY / zoomLevel;

    public void setClip(int x, int y, int w, int h)
    {
        clipTX = translateX;
        clipTY = translateY;
        clipX  = x * zoomLevel;
        clipY  = y * zoomLevel;
        clipW  = w * zoomLevel;
        clipH  = h * zoomLevel;
        isClip = true;
    }

    public bool getClipState(out int cx, out int cy, out int cw, out int ch, out int ctx, out int cty)
    {
        cx  = clipX;
        cy  = clipY;
        cw  = clipW;
        ch  = clipH;
        ctx = clipTX;
        cty = clipTY;
        return isClip;
    }

    public void getPixelTransformAndClip(
        out float tx, out float ty,
        out bool hasClip,
        out float cx0, out float cy0, out float cx1, out float cy1)
    {
        tx = isTranslate ? translateX : 0f;
        ty = isTranslate ? translateY : 0f;
        hasClip = isClip;
        if (isClip)
        {
            cx0 = clipX + (isTranslate ? clipTX : 0);
            cy0 = clipY + (isTranslate ? clipTY : 0);
            cx1 = cx0 + clipW;
            cy1 = cy0 + clipH;
        }
        else
        {
            cx0 = 0f;
            cy0 = 0f;
            cx1 = 0f;
            cy1 = 0f;
        }
    }

    public void restoreClipState(bool wasClip, int cx, int cy, int cw, int ch, int ctx, int cty)
    {
        isClip = wasClip;
        clipX  = cx;
        clipY  = cy;
        clipW  = cw;
        clipH  = ch;
        clipTX = ctx;
        clipTY = cty;
    }

    public void reset()
    {
        isClip      = false;
        isTranslate = false;
        translateX  = 0;
        translateY  = 0;
    }

    // ─────────────────────────────────────────────
    // Color setters
    // ─────────────────────────────────────────────
    public void setColor(int rgb)
    {
        r = ((rgb >> 16) & 0xFF) / 255f;
        g = ((rgb >>  8) & 0xFF) / 255f;
        b = ( rgb        & 0xFF) / 255f;
        a = 1f;
    }

    public void setColor(int rgb, float alpha)
    {
        r = ((rgb >> 16) & 0xFF) / 255f;
        g = ((rgb >>  8) & 0xFF) / 255f;
        b = ( rgb        & 0xFF) / 255f;
        a = alpha;
    }

    public void setColor(Color color)
    {
        r = color.r;
        g = color.g;
        b = color.b;
        a = color.a;
    }

    public void setBgColor(int rgb)
    {
        if (rgb == currentBGColor) return;
        currentBGColor = rgb;
        float cr = ((rgb >> 16) & 0xFF) / 255f;
        float cg = ((rgb >>  8) & 0xFF) / 255f;
        float cb = ( rgb        & 0xFF) / 255f;
        Main.main.GetComponent<Camera>().backgroundColor = new Color(cr, cg, cb);
    }

    public Color setColorMiniMap(int rgb)
    {
        return new Color(
            ((rgb >> 16) & 0xFF) / 255f,
            ((rgb >>  8) & 0xFF) / 255f,
            ( rgb        & 0xFF) / 255f);
    }

    public float[] getRGB(Color cl)
    {
        return new float[3] { cl.r * 256f, cl.g * 256f, cl.b * 256f };
    }

    // ─────────────────────────────────────────────
    // Fast CPU clip helpers — bỏ GUI.BeginGroup khi nằm trọn trong clip & bỏ vẽ khi nằm ngoài clip
    // ─────────────────────────────────────────────
    public bool isClipActive() => isClip;

    public bool isOutsideClip(int x, int y, int w, int h)
    {
        if (!isClip) return false;
        int rx = x * zoomLevel + (isTranslate ? translateX : 0);
        int ry = y * zoomLevel + (isTranslate ? translateY : 0);
        int rw = w * zoomLevel;
        int rh = h * zoomLevel;
        int cx = clipX + (isTranslate ? clipTX : 0);
        int cy = clipY + (isTranslate ? clipTY : 0);
        return rx + rw <= cx || rx >= cx + clipW || ry + rh <= cy || ry >= cy + clipH;
    }

    // Returns: -1 = completely outside clip (skip draw), 0 = no BeginGroup needed (unclipped or fully inside), 1 = BeginGroup pushed
    private int BeginClipSmart(float rx, float ry, float rw, float rh, out int cx, out int cy)
    {
        if (!isClip)
        {
            cx = 0;
            cy = 0;
            return 0;
        }
        cx = clipX + (isTranslate ? clipTX : 0);
        cy = clipY + (isTranslate ? clipTY : 0);
        if (rx + rw <= cx || rx >= cx + clipW || ry + rh <= cy || ry >= cy + clipH)
        {
            return -1;
        }
        if (rx >= cx && rx + rw <= cx + clipW && ry >= cy && ry + rh <= cy + clipH)
        {
            cx = 0;
            cy = 0;
            return 0;
        }
        _clipRect.Set(cx, cy, clipW, clipH);
        GUI.BeginGroup(_clipRect);
        return 1;
    }

    private void BeginClipIfNeeded(out int cx, out int cy)
    {
        if (isClip)
        {
            cx = clipX + (isTranslate ? clipTX : 0);
            cy = clipY + (isTranslate ? clipTY : 0);
            _clipRect.Set(cx, cy, clipW, clipH);
            GUI.BeginGroup(_clipRect);
        }
        else
        {
            cx = 0;
            cy = 0;
        }
    }

    private void EndClipIfNeeded()
    {
        if (isClip) GUI.EndGroup();
    }

    // ─────────────────────────────────────────────
    // fillRect — cắt clip thuần CPU + Texture2D.whiteTexture tint (0 BeginGroup, 0 Texture2D alloc)
    // ─────────────────────────────────────────────
    public void fillRect(int x, int y, int w, int h)
    {
        w *= zoomLevel; h *= zoomLevel;
        if (w <= 0 || h <= 0) return;

        x = x * zoomLevel + (isTranslate ? translateX : 0);
        y = y * zoomLevel + (isTranslate ? translateY : 0);

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            int ix = (x > cx) ? x : cx;
            int iy = (y > cy) ? y : cy;
            int ix2 = (x + w < cx + clipW) ? (x + w) : (cx + clipW);
            int iy2 = (y + h < cy + clipH) ? (y + h) : (cy + clipH);
            if (ix2 <= ix || iy2 <= iy) return;
            x = ix; y = iy; w = ix2 - ix; h = iy2 - iy;
        }

        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushWhiteRect(x, y, w, h, new Color(r, g, b, a));
            return;
        }

        _drawRect.Set(x, y, w, h);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), Vector4.zero, 0f);
    }

    // fillRect1px — giống fillRect nhưng có offset X
    public void fillRect1px(int x, int y, int w, int h, int offset)
    {
        h *= zoomLevel;
        if (w <= 0 || h <= 0) return;

        x = x * zoomLevel + offset + (isTranslate ? translateX : 0);
        y = y * zoomLevel           + (isTranslate ? translateY : 0);

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            int ix = (x > cx) ? x : cx;
            int iy = (y > cy) ? y : cy;
            int ix2 = (x + w < cx + clipW) ? (x + w) : (cx + clipW);
            int iy2 = (y + h < cy + clipH) ? (y + h) : (cy + clipH);
            if (ix2 <= ix || iy2 <= iy) return;
            x = ix; y = iy; w = ix2 - ix; h = iy2 - iy;
        }

        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushWhiteRect(x, y, w, h, new Color(r, g, b, a));
            return;
        }

        _drawRect.Set(x, y, w, h);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), Vector4.zero, 0f);
    }

    // ─────────────────────────────────────────────
    // drawRect — 4 fillRect
    // ─────────────────────────────────────────────
    public void drawRect(int x, int y, int w, int h)
    {
        fillRect(x,     y,     w,     1);
        fillRect(x,     y,     1,     h);
        fillRect(x + w, y,     1,     h + 1);
        fillRect(x,     y + h, w + 1, 1);
    }

    public void drawRoundRect(int x, int y, int w, int h, int arcW, int arcH)
    {
        drawRoundRectThickness(x, y, w, h, arcW, arcH, (zoomLevel >= 3) ? 1.5f : 1f);
    }

    public void drawRoundRectThickness(int x, int y, int w, int h, int arcW, int arcH, float thicknessPx)
    {
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || Event.current == null || Event.current.type != EventType.Repaint) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);
        GkkQuadBatcher.Flush();
        int clipState = BeginClipSmart(rx, ry, rw, rh, out int cx, out int cy);
        if (clipState < 0) return;

        float radius = Mathf.Clamp(Mathf.Min(arcW, arcH) * 0.5f * zoomLevel, 0f, Mathf.Min(rw, rh) * 0.5f);
        float bw = Mathf.Max(1f, thicknessPx);

        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), new Vector4(bw, bw, bw, bw), radius);
        if (clipState > 0) GUI.EndGroup();
    }

    public void fillRoundRect(int x, int y, int w, int h, int arcW, int arcH)
    {
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || Event.current == null || Event.current.type != EventType.Repaint) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);
        GkkQuadBatcher.Flush();
        int clipState = BeginClipSmart(rx, ry, rw, rh, out int cx, out int cy);
        if (clipState < 0) return;

        float radius = Mathf.Clamp(Mathf.Min(arcW, arcH) * 0.5f * zoomLevel, 0f, Mathf.Min(rw, rh) * 0.5f);

        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), Vector4.zero, radius);
        if (clipState > 0) GUI.EndGroup();
    }

    public void fillRoundRectAlpha(int x, int y, int w, int h, int arc, int rgb, float alpha)
    {
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || Event.current == null || Event.current.type != EventType.Repaint) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);
        GkkQuadBatcher.Flush();
        int clipState = BeginClipSmart(rx, ry, rw, rh, out int cx, out int cy);
        if (clipState < 0) return;

        float radius = Mathf.Clamp(arc * 0.5f * zoomLevel, 0f, Mathf.Min(rw, rh) * 0.5f);
        Color col = new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, alpha);

        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, col, Vector4.zero, radius);
        if (clipState > 0) GUI.EndGroup();
    }

    public void drawTextureTinted(Texture2D tex, float x, float y, float w, float h, Color tint)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);

        if (GkkQuadBatcher.IsActive)
        {
            if (isClip)
            {
                int cx = clipX + (isTranslate ? clipTX : 0);
                int cy = clipY + (isTranslate ? clipTY : 0);
                float ix = Mathf.Max(rx, cx);
                float iy = Mathf.Max(ry, cy);
                float ix2 = Mathf.Min(rx + rw, cx + clipW);
                float iy2 = Mathf.Min(ry + rh, cy + clipH);
                if (ix2 <= ix || iy2 <= iy) return;
                float u0 = (ix - rx) / rw;
                float u1 = (ix2 - rx) / rw;
                float vTop = 1f - (iy - ry) / rh;
                float vBot = 1f - (iy2 - ry) / rh;
                GkkQuadBatcher.PushRectUV(tex, ix, iy, ix2 - ix, iy2 - iy, u0, vBot, u1, vTop, tint);
            }
            else
            {
                GkkQuadBatcher.PushRectUV(tex, rx, ry, rw, rh, 0f, 0f, 1f, 1f, tint);
            }
            return;
        }

        int clipState = BeginClipSmart(rx, ry, rw, rh, out int gcx, out int gcy);
        if (clipState < 0) return;

        _drawRect.Set(rx - gcx, ry - gcy, rw, rh);
        GUI.DrawTexture(_drawRect, tex, ScaleMode.StretchToFill, true, 0f, tint, Vector4.zero, 0f);
        if (clipState > 0) GUI.EndGroup();
    }

    public void drawTextureRotated(Texture2D tex, float centerX, float centerY, float w, float h, float angleDeg, bool flipX, Color tint)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || tint.a <= 0.002f) return;

        float cx = centerX * zoomLevel + (isTranslate ? translateX : 0);
        float cy = centerY * zoomLevel + (isTranslate ? translateY : 0);

        if (GkkQuadBatcher.IsActive)
        {
            float hw = rw * 0.5f;
            float hh = rh * 0.5f;
            float rad = angleDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            float dxW = hw * cos;
            float dyW = hw * sin;
            float dxH = -hh * sin;
            float dyH = hh * cos;

            float x0 = cx - dxW - dxH; float y0 = cy - dyW - dyH;
            float x1 = cx + dxW - dxH; float y1 = cy + dyW - dyH;
            float x2 = cx + dxW + dxH; float y2 = cy + dyW + dyH;
            float x3 = cx - dxW + dxH; float y3 = cy - dyW + dyH;

            float uL = flipX ? 1f : 0f;
            float uR = flipX ? 0f : 1f;
            GkkQuadBatcher.PushOrientedQuad(tex, x0, y0, x1, y1, x2, y2, x3, y3, uL, 0f, uR, 1f, tint);
            return;
        }

        Matrix4x4 savedMatrix = GUI.matrix;
        try
        {
            Vector2 pivot = new Vector2(cx, cy);
            if (Mathf.Abs(angleDeg) > 0.01f)
            {
                GUIUtility.RotateAroundPivot(angleDeg, pivot);
            }
            if (flipX)
            {
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), pivot);
            }
            _drawRect.Set(cx - rw * 0.5f, cy - rh * 0.5f, rw, rh);
            GUI.DrawTexture(_drawRect, tex, ScaleMode.StretchToFill, true, 0f, tint, Vector4.zero, 0f);
        }
        finally
        {
            GUI.matrix = savedMatrix;
        }
    }

    public bool drawGkkDamage(string text, int x, int y, int colorCode, int flyState)
    {
        return global::GkkDamageFont.Paint(
            zoomLevel, isTranslate, translateX, translateY,
            isClip, clipX, clipY, clipW, clipH, clipTX, clipTY,
            text, x, y, colorCode, flyState);
    }

    public void drawTextureRegionTinted(Texture2D tex, float x, float y, float w, float h, float u0, float v0, float uSpan, float vSpan, Color tint)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || uSpan <= 0f || vSpan <= 0f) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            float ix = Mathf.Max(rx, cx);
            float iy = Mathf.Max(ry, cy);
            float ix2 = Mathf.Min(rx + rw, cx + clipW);
            float iy2 = Mathf.Min(ry + rh, cy + clipH);
            if (ix2 <= ix || iy2 <= iy) return;

            float fu0 = (ix - rx) / rw;
            float fu1 = (ix2 - rx) / rw;
            float fvTop0 = (iy - ry) / rh;
            float fvTop1 = (iy2 - ry) / rh;

            float cu0 = u0 + fu0 * uSpan;
            float cuSpan = (fu1 - fu0) * uSpan;
            float cvBottom = v0 + (1f - fvTop1) * vSpan;
            float cvSpan = (fvTop1 - fvTop0) * vSpan;

            if (GkkQuadBatcher.IsActive)
            {
                GkkQuadBatcher.PushRectUV(tex, ix, iy, ix2 - ix, iy2 - iy, cu0, cvBottom, cu0 + cuSpan, cvBottom + cvSpan, tint);
                return;
            }
            _drawRect.Set(ix, iy, ix2 - ix, iy2 - iy);
            _uvRect.Set(cu0, cvBottom, cuSpan, cvSpan);
            Color prev = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
            GUI.color = prev;
        }
        else
        {
            if (GkkQuadBatcher.IsActive)
            {
                GkkQuadBatcher.PushRectUV(tex, rx, ry, rw, rh, u0, v0, u0 + uSpan, v0 + vSpan, tint);
                return;
            }
            _drawRect.Set(rx, ry, rw, rh);
            _uvRect.Set(u0, v0, uSpan, vSpan);
            Color prev = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
            GUI.color = prev;
        }
    }

    public void drawTextureRegionUV(Texture2D tex, float x, float y, float w, float h, float u0, float v0, float uSpan, float vSpan, bool flipX, Color tint, bool additive = false)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || uSpan <= 0f || vSpan <= 0f || tint.a <= 0.002f) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);

        float drawX = rx;
        float drawY = ry;
        float drawW = rw;
        float drawH = rh;
        float uL = flipX ? (u0 + uSpan) : u0;
        float uR = flipX ? u0 : (u0 + uSpan);
        float vBot = v0;
        float vTop = v0 + vSpan;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            float ix = Mathf.Max(rx, cx);
            float iy = Mathf.Max(ry, cy);
            float ix2 = Mathf.Min(rx + rw, cx + clipW);
            float iy2 = Mathf.Min(ry + rh, cy + clipH);
            if (ix2 <= ix || iy2 <= iy) return;

            float fu0 = (ix - rx) / rw;
            float fu1 = (ix2 - rx) / rw;
            float fvTop0 = (iy - ry) / rh;
            float fvTop1 = (iy2 - ry) / rh;

            if (flipX)
            {
                uL = u0 + (1f - fu0) * uSpan;
                uR = u0 + (1f - fu1) * uSpan;
            }
            else
            {
                uL = u0 + fu0 * uSpan;
                uR = u0 + fu1 * uSpan;
            }
            vBot = v0 + (1f - fvTop1) * vSpan;
            vTop = v0 + (1f - fvTop0) * vSpan;
            drawX = ix;
            drawY = iy;
            drawW = ix2 - ix;
            drawH = iy2 - iy;
        }

        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushRectUV(tex, drawX, drawY, drawW, drawH, uL, vBot, uR, vTop, tint, additive);
            return;
        }

        Matrix4x4 savedMatrix = GUI.matrix;
        Color prev = GUI.color;
        try
        {
            GUI.color = tint;
            if (flipX)
            {
                Vector2 pivot = new Vector2(drawX + drawW * 0.5f, drawY + drawH * 0.5f);
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), pivot);
                _uvRect.Set(uR, vBot, uL - uR, vTop - vBot);
            }
            else
            {
                _uvRect.Set(uL, vBot, uR - uL, vTop - vBot);
            }
            _drawRect.Set(drawX, drawY, drawW, drawH);
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
        }
        finally
        {
            GUI.color = prev;
            GUI.matrix = savedMatrix;
        }
    }

    public void drawTextureRegionUVRotated(Texture2D tex, float centerX, float centerY, float w, float h, float angleDeg, float u0, float v0, float uSpan, float vSpan, bool flipX, Color tint, bool additive = false)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || uSpan <= 0f || vSpan <= 0f || tint.a <= 0.002f) return;

        float rcx = centerX * zoomLevel + (isTranslate ? translateX : 0);
        float rcy = centerY * zoomLevel + (isTranslate ? translateY : 0);
        float halfExtent = Mathf.Max(rw, rh) * 0.72f;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            if (rcx + halfExtent <= cx || rcx - halfExtent >= cx + clipW
                || rcy + halfExtent <= cy || rcy - halfExtent >= cy + clipH)
            {
                return;
            }
        }

        float uL = flipX ? (u0 + uSpan) : u0;
        float uR = flipX ? u0 : (u0 + uSpan);
        float vBot = v0;
        float vTop = v0 + vSpan;

        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushRotatedRectUV(tex, rcx, rcy, rw, rh, angleDeg, uL, vBot, uR, vTop, tint, additive);
            return;
        }

        Matrix4x4 savedMatrix = GUI.matrix;
        Color prev = GUI.color;
        try
        {
            GUI.color = tint;
            if (Mathf.Abs(angleDeg) >= 0.05f)
            {
                GUIUtility.RotateAroundPivot(angleDeg, new Vector2(rcx, rcy));
            }
            if (flipX)
            {
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), new Vector2(rcx, rcy));
                _uvRect.Set(uR, vBot, uL - uR, vTop - vBot);
            }
            else
            {
                _uvRect.Set(uL, vBot, uR - uL, vTop - vBot);
            }
            _drawRect.Set(rcx - rw * 0.5f, rcy - rh * 0.5f, rw, rh);
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
        }
        finally
        {
            GUI.color = prev;
            GUI.matrix = savedMatrix;
        }
    }

    public void drawTextureTiled(Texture2D tex, float x, float y, float w, float h, float tileLogicalW, float tileLogicalH, Color tint)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || tileLogicalW <= 0f || tileLogicalH <= 0f) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);
        float tilePxW = tileLogicalW * zoomLevel;
        float tilePxH = tileLogicalH * zoomLevel;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            float ix = Mathf.Max(rx, cx);
            float iy = Mathf.Max(ry, cy);
            float ix2 = Mathf.Min(rx + rw, cx + clipW);
            float iy2 = Mathf.Min(ry + rh, cy + clipH);
            if (ix2 <= ix || iy2 <= iy) return;

            float u0 = (ix - rx) / tilePxW;
            float uSpan = (ix2 - ix) / tilePxW;
            float vTop = (iy - ry) / tilePxH;
            float vSpan = (iy2 - iy) / tilePxH;
            float vShift = Mathf.Ceil(vTop + vSpan);
            float vBot = vShift - (vTop + vSpan);

            if (GkkQuadBatcher.IsActive)
            {
                GkkQuadBatcher.PushRectUV(tex, ix, iy, ix2 - ix, iy2 - iy, u0, vBot, u0 + uSpan, vBot + vSpan, tint);
                return;
            }

            _drawRect.Set(ix, iy, ix2 - ix, iy2 - iy);
            _uvRect.Set(u0, vBot, uSpan, vSpan);
            Color prev = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
            GUI.color = prev;
        }
        else
        {
            float uSpan = rw / tilePxW;
            float vSpan = rh / tilePxH;
            float vShift = Mathf.Ceil(vSpan);
            float vBot = vShift - vSpan;

            if (GkkQuadBatcher.IsActive)
            {
                GkkQuadBatcher.PushRectUV(tex, rx, ry, rw, rh, 0f, vBot, uSpan, vBot + vSpan, tint);
                return;
            }

            _drawRect.Set(rx, ry, rw, rh);
            _uvRect.Set(0f, vBot, uSpan, vSpan);
            Color prev = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
            GUI.color = prev;
        }
    }

    // ─────────────────────────────────────────────
    // drawLine
    // ─────────────────────────────────────────────
    public void drawLine(int x1, int y1, int x2, int y2)
    {
        // Đường ngang/dọc: dùng fillRect, không cần rotate
        if (y1 == y2)
        {
            if (x1 > x2) { int t = x1; x1 = x2; x2 = t; }
            fillRect(x1, y1, (x2 - x1) * zoomLevel, zoomLevel);
            return;
        }
        if (x1 == x2)
        {
            if (y1 > y2) { int t = y1; y1 = y2; y2 = t; }
            fillRect(x1, y1, zoomLevel, (y2 - y1) * zoomLevel);
            return;
        }

        // Đường chéo: vẫn cần rotate
        GkkQuadBatcher.Flush();
        x1 = x1 * zoomLevel + (isTranslate ? translateX : 0);
        y1 = y1 * zoomLevel + (isTranslate ? translateY : 0);
        x2 = x2 * zoomLevel + (isTranslate ? translateX : 0);
        y2 = y2 * zoomLevel + (isTranslate ? translateY : 0);

        Vector2 p1  = new Vector2(x1, y1);
        Vector2 p2  = new Vector2(x2, y2);
        Vector2 dir = p2 - p1;
        float   ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        GUIUtility.RotateAroundPivot(ang, p1);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(p1.x - cx, p1.y - cy, dir.magnitude, 1f);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), Vector4.zero, 0f);
        EndClipIfNeeded();

        GUIUtility.RotateAroundPivot(-ang, p1);
    }

    // ─────────────────────────────────────────────
    // drawString
    // ─────────────────────────────────────────────
    public bool tryDrawBatchedText(
        Font font, string st, int reqSize, Color color,
        float logicalRectX, float logicalRectY, float pixelRectW, int align,
        bool isVCenter, float pixelBoxH, float padLeft, float padRight, float padTop)
    {
        if (!GkkQuadBatcher.IsActive) return false;
        int z = zoomLevel;
        float rx = logicalRectX * z + (isTranslate ? translateX : 0);
        float ry = logicalRectY * z + (isTranslate ? translateY : 0);
        if (isClip)
        {
            float cx0 = clipX + (isTranslate ? clipTX : 0);
            float cy0 = clipY + (isTranslate ? clipTY : 0);
            return GkkQuadBatcher.TryDrawString(
                font, st, reqSize, color, rx, ry, pixelRectW, align,
                isVCenter, pixelBoxH, padLeft, padRight, padTop,
                true, cx0, cy0, cx0 + clipW, cy0 + clipH);
        }
        return GkkQuadBatcher.TryDrawString(
            font, st, reqSize, color, rx, ry, pixelRectW, align,
            isVCenter, pixelBoxH, padLeft, padRight, padTop,
            false, 0f, 0f, 0f, 0f);
    }

    public void drawStringSmart(string s, int x, int y, int boxLeft, int boxW, int boxH, GUIStyle style)
    {
        if (string.IsNullOrEmpty(s)) return;
        GkkQuadBatcher.Flush();
        int z = zoomLevel;
        int tx = isTranslate ? translateX : 0;
        int ty = isTranslate ? translateY : 0;
        int px = x * z + tx;
        int py = y * z + ty;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            int bh = boxH * z;
            int cullH = (bh > 48 * z) ? bh : (48 * z);
            if (py >= cy + clipH || py + cullH <= cy) return;

            int bl = boxLeft * z + tx;
            int bw = boxW * z;
            if (bl >= cx && bl + bw <= cx + clipW && py >= cy && py + bh <= cy + clipH)
            {
                _drawRect.Set(px, py, ScaleGUI.WIDTH, 100f);
                GUI.Label(_drawRect, s, style);
                return;
            }
            _clipRect.Set(cx, cy, clipW, clipH);
            GUI.BeginGroup(_clipRect);
            _drawRect.Set(px - cx, py - cy, ScaleGUI.WIDTH, 100f);
            GUI.Label(_drawRect, s, style);
            GUI.EndGroup();
            return;
        }

        _drawRect.Set(px, py, ScaleGUI.WIDTH, 100f);
        GUI.Label(_drawRect, s, style);
    }

    public void drawString(string s, int x, int y, GUIStyle style)
    {
        if (string.IsNullOrEmpty(s)) return;
        GkkQuadBatcher.Flush();
        x = x * zoomLevel + (isTranslate ? translateX : 0);
        y = y * zoomLevel + (isTranslate ? translateY : 0);

        if (isClip)
        {
            int cy = clipY + (isTranslate ? clipTY : 0);
            if (y >= cy + clipH || y + 48 * zoomLevel <= cy) return;
            // Full-screen clip fast path (e.g. GameCanvas.setClip(0, -200, w, h+200)): skip BeginGroup!
            int cx = clipX + (isTranslate ? clipTX : 0);
            if (cx <= 0 && cx + clipW >= (int)ScaleGUI.WIDTH && y >= cy && y + 24 * zoomLevel <= cy + clipH)
            {
                _drawRect.Set(x, y, ScaleGUI.WIDTH, 100f);
                GUI.Label(_drawRect, s, style);
                return;
            }
            _clipRect.Set(cx, cy, clipW, clipH);
            GUI.BeginGroup(_clipRect);
            _drawRect.Set(x - cx, y - cy, ScaleGUI.WIDTH, 100f);
            GUI.Label(_drawRect, s, style);
            GUI.EndGroup();
            return;
        }

        _drawRect.Set(x, y, ScaleGUI.WIDTH, 100f);
        GUI.Label(_drawRect, s, style);
    }

    public void drawString(string s, int x, int y, GUIStyle style, int w)
    {
        if (string.IsNullOrEmpty(s)) return;
        GkkQuadBatcher.Flush();
        x = x * zoomLevel + (isTranslate ? translateX : 0);
        y = y * zoomLevel + (isTranslate ? translateY : 0);

        if (isClip)
        {
            int cy = clipY + (isTranslate ? clipTY : 0);
            if (y >= cy + clipH || y + 48 * zoomLevel <= cy) return;
        }

        BeginClipIfNeeded(out int cx, out int cy2);
        _drawRect.Set(x - cx, y - cy2 - 4, w, 100f);
        GUI.Label(_drawRect, s, style);
        EndClipIfNeeded();
    }

    public void drawStringBox(string s, int boxX, int boxY, int boxW, int boxH, GUIStyle style)
    {
        if (string.IsNullOrEmpty(s)) return;
        GkkQuadBatcher.Flush();
        float rx = boxX * zoomLevel + (isTranslate ? translateX : 0);
        float ry = boxY * zoomLevel + (isTranslate ? translateY : 0);
        float rw = boxW * zoomLevel;
        float rh = boxH * zoomLevel;

        int clipState = BeginClipSmart(rx, ry, rw, rh, out int cx, out int cy);
        if (clipState < 0) return;

        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.Label(_drawRect, s, style);
        if (clipState > 0) GUI.EndGroup();
    }

    // ─────────────────────────────────────────────
    // Image drawing
    // ─────────────────────────────────────────────
    public static int getImageWidth(Image image)  => (image != null) ? image.getWidth() : 0;
    public static int getImageHeight(Image image) => (image != null) ? image.getHeight() : 0;

    public void drawImage(Image image, int x, int y, int anchor)
    {
        if (image != null)
            drawRegion(image, 0, 0, getImageWidth(image), getImageHeight(image), 0, x, y, anchor);
    }

    public void drawImage(Image image, int x, int y)
    {
        if (image != null)
            drawRegion(image, 0, 0, getImageWidth(image), getImageHeight(image), 0, x, y, TOP | LEFT);
    }

    public void drawRegion(Image arg0, int x0, int y0, int w0, int h0, int arg5, int x, int y, int arg8)
    {
        x  *= zoomLevel; y  *= zoomLevel;
        x0 *= zoomLevel; y0 *= zoomLevel;
        w0 *= zoomLevel; h0 *= zoomLevel;
        _drawRegion(arg0, x0, y0, w0, h0, arg5, x, y, arg8, w0, h0);
    }

    public void drawRegion(Image image, int xSrc, int ySrc, int wSrc, int hSrc, int transform, int xDest, int yDest, int anchor, int wDest, int hDest)
    {
        xDest *= zoomLevel; yDest *= zoomLevel;
        xSrc  *= zoomLevel; ySrc  *= zoomLevel;
        wSrc  *= zoomLevel; hSrc  *= zoomLevel;
        wDest *= zoomLevel; hDest *= zoomLevel;
        _drawRegion(image, xSrc, ySrc, wSrc, hSrc, transform, xDest, yDest, anchor, wDest, hDest);
    }

    public void _drawRegion(Image image, float x0, float y0, int w, int h, int transform, int x, int y, int anchor)
    {
        _drawRegion(image, x0, y0, w, h, transform, x, y, anchor, w, h);
    }

    public void _drawRegion(Image image, float x0, float y0, int w, int h,
                             int transform, int x, int y, int anchor,
                             float wDest, float hDest)
    {
        if (image == null) return;

        if (isTranslate) { x += translateX; y += translateY; }

        float dw = wDest, dh = hDest;
        float offX = 0f, offY = 0f;

        // Anchor offsets
        if ((anchor & HCENTER) == HCENTER) offX -= dw * 0.5f;
        if ((anchor & VCENTER) == VCENTER) offY -= dh * 0.5f;
        if ((anchor & RIGHT)   == RIGHT)   offX -= dw;
        if ((anchor & BOTTOM)  == BOTTOM)  offY -= dh;

        x += (int)offX;
        y += (int)offY;

        float srcOffX = 0f, srcOffY = 0f;

        // Clip — cắt source region theo tỉ lệ, tránh GUI.BeginGroup overhead
        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);

            float ix  = Mathf.Max(x,  cx);
            float iy  = Mathf.Max(y,  cy);
            float ix2 = Mathf.Min(x + dw, cx + clipW);
            float iy2 = Mathf.Min(y + dh, cy + clipH);

            if (ix2 <= ix || iy2 <= iy) return; // Hoàn toàn ngoài clip → bỏ qua

            float ratioX = w / dw;
            float ratioY = h / dh;

            srcOffX = (ix - x) * ratioX;
            srcOffY = (iy - y) * ratioY;
            w  = (int)((ix2 - ix) * ratioX);
            h  = (int)((iy2 - iy) * ratioY);
            x  = (int)ix;
            y  = (int)iy;
            dw = ix2 - ix;
            dh = iy2 - iy;
        }

        float flipX = 1f, flipY = 1f;
        float fOffX = 0f, fOffY = 0f;

        switch (transform)
        {
            case TRANS_MIRROR:      fOffX = dw; flipX = -1f; break;
            case TRANS_MIRROR_ROT180: fOffY = dh; flipY = -1f; break; // actually rot180 = flip both? keep original logic
            case TRANS_ROT180:      fOffX = dw; flipX = -1f; fOffY = dh; flipY = -1f; break;
        }

        bool needRotate = transform == TRANS_ROT90 || transform == TRANS_ROT270
                       || transform == TRANS_MIRROR_ROT270 || transform == TRANS_MIRROR_ROT90;

        float texW = image.texture.width;
        float texH = image.texture.height;

        if (!needRotate && GkkQuadBatcher.IsActive)
        {
            float u0 = (x0 + srcOffX) / texW;
            float v0 = (texH - h - y0 - srcOffY) / texH;
            float u1 = u0 + (float)w / texW;
            float v1 = v0 + (float)h / texH;
            float uL = (flipX < 0f) ? u1 : u0;
            float uR = (flipX < 0f) ? u0 : u1;
            float vB = (flipY < 0f) ? v1 : v0;
            float vT = (flipY < 0f) ? v0 : v1;
            GkkQuadBatcher.PushRectUV(image.texture, x, y, dw, dh, uL, vB, uR, vT, ColorWhite32);
            return;
        }

        GkkQuadBatcher.Flush();

        if (needRotate)
        {
            matrixBackup      = GUI.matrix;
            size              = new Vector2(dw, dh);
            relativePosition  = new Vector2(x, y);
            UpdatePos(3);

            switch (transform)
            {
                case TRANS_ROT90:            GUIUtility.RotateAroundPivot( 90f, pivot); break;
                case TRANS_ROT270:           GUIUtility.RotateAroundPivot(270f, pivot); break;
                case TRANS_MIRROR_ROT270:    GUIUtility.RotateAroundPivot(270f, pivot); fOffX = dw; flipX = -1f; break;
                case TRANS_MIRROR_ROT90:     GUIUtility.RotateAroundPivot(270f, pivot); fOffY = dh; flipY = -1f; break;
            }
        }

        _uvRect.Set(
            (x0 + srcOffX) / texW,
            (texH - h - y0 - srcOffY) / texH,
            (float)w / texW,
            (float)h / texH);

        _drawRect.Set(x + fOffX, y + fOffY, dw * flipX, dh * flipY);

        Graphics.DrawTexture(_drawRect, image.texture, _uvRect, 0, 0, 0, 0);

        if (needRotate)
            GUI.matrix = matrixBackup;
    }

    /// <summary>
    /// Vẽ trực tiếp 1 vùng pixel (srcPxX, srcPxY, srcPxW, srcPxH) từ Texture/RenderTexture lên tọa độ logic (destX, destY).
    /// Dùng cho TileMap static RenderTexture cache để giảm 300-600 draw calls xuống còn 1 lệnh vẽ duy nhất.
    /// </summary>
    public void drawTextureRegion(Texture tex, int srcPxX, int srcPxY, int srcPxW, int srcPxH, int destX, int destY)
    {
        if (tex == null || srcPxW <= 0 || srcPxH <= 0) return;

        int x = destX * zoomLevel + (isTranslate ? translateX : 0);
        int y = destY * zoomLevel + (isTranslate ? translateY : 0);
        float dw = srcPxW;
        float dh = srcPxH;
        float srcOffX = 0f, srcOffY = 0f;
        int w = srcPxW;
        int h = srcPxH;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);

            float ix  = Mathf.Max(x,  cx);
            float iy  = Mathf.Max(y,  cy);
            float ix2 = Mathf.Min(x + dw, cx + clipW);
            float iy2 = Mathf.Min(y + dh, cy + clipH);

            if (ix2 <= ix || iy2 <= iy) return;

            srcOffX = ix - x;
            srcOffY = iy - y;
            w  = (int)(ix2 - ix);
            h  = (int)(iy2 - iy);
            x  = (int)ix;
            y  = (int)iy;
            dw = ix2 - ix;
            dh = iy2 - iy;
        }

        float texW = tex.width;
        float texH = tex.height;
        if (texW <= 0f || texH <= 0f) return;

        float u0 = (srcPxX + srcOffX) / texW;
        float v0 = (texH - h - srcPxY - srcOffY) / texH;
        float uW = (float)w / texW;
        float vH = (float)h / texH;

        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushRectUV(tex, x, y, dw, dh, u0, v0, u0 + uW, v0 + vH, ColorWhite32);
            return;
        }

        _uvRect.Set(u0, v0, uW, vH);
        _drawRect.Set(x, y, dw, dh);
        Graphics.DrawTexture(_drawRect, tex, _uvRect, 0, 0, 0, 0);
    }

    // ─────────────────────────────────────────────
    // drawImageScale / drawImageSimple
    // ─────────────────────────────────────────────
    public void drawImageScale(Image image, int x, int y, int w, int h, int transform)
    {
        if (image == null) return;
        x *= zoomLevel; y *= zoomLevel;
        w *= zoomLevel; h *= zoomLevel;
        int tx = isTranslate ? translateX : 0;
        int ty = isTranslate ? translateY : 0;

        if (!isClip && transform == 0 && GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushRectUV(image.texture, x + tx, y + ty, w, h, 0f, 0f, 1f, 1f, ColorWhite32);
            return;
        }

        GkkQuadBatcher.Flush();
        float fw = (transform != 0) ? -w : w;

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            _clipRect.Set(cx, cy, clipW, clipH);
            GUI.BeginGroup(_clipRect);
            _drawRect.Set(x + tx - cx, y + ty - cy, fw, h);
            GUI.DrawTexture(_drawRect, image.texture);
            GUI.EndGroup();
        }
        else
        {
            _drawRect.Set(x + tx, y + ty, fw, h);
            Graphics.DrawTexture(_drawRect, image.texture);
        }
    }

    public void drawImageSimple(Image image, int x, int y)
    {
        if (image == null) return;
        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.PushRectUV(image.texture, x * zoomLevel, y * zoomLevel, image.w, image.h, 0f, 0f, 1f, 1f, ColorWhite32);
            return;
        }
        _drawRect.Set(x * zoomLevel, y * zoomLevel, image.w, image.h);
        Graphics.DrawTexture(_drawRect, image.texture);
    }

    private Matrix4x4 _customRotSavedMatrix;
    private bool _customRotPushed;

    public void pushRotation(float logicalPivotX, float logicalPivotY, float angleDeg)
    {
        if (Mathf.Abs(angleDeg) < 0.05f)
        {
            _customRotPushed = false;
            return;
        }
        float px = logicalPivotX * zoomLevel + (isTranslate ? translateX : 0);
        float py = logicalPivotY * zoomLevel + (isTranslate ? translateY : 0);
        _customRotSavedMatrix = GUI.matrix;
        _customRotPushed = true;
        if (GkkQuadBatcher.IsActive)
        {
            GkkQuadBatcher.SetRotation(px, py, angleDeg);
        }
        GUIUtility.RotateAroundPivot(angleDeg, new Vector2(px, py));
    }

    public void popRotation()
    {
        if (!_customRotPushed)
        {
            return;
        }
        _customRotPushed = false;
        GkkQuadBatcher.ClearRotation();
        GUI.matrix = _customRotSavedMatrix;
    }

    // ─────────────────────────────────────────────
    // Helpers
    // ─────────────────────────────────────────────
    private void UpdatePos(int anchor)
    {
        Vector2 v;
        switch (anchor)
        {
            case 3:  v = new Vector2(size.x * 0.5f, size.y * 0.5f); break;
            case 20: v = Vector2.zero; break;
            case 17: v = new Vector2(Screen.width * 0.5f, 0f); break;
            case 24: v = new Vector2(Screen.width, 0f); break;
            case 6:  v = new Vector2(0f, Screen.height * 0.5f); break;
            case 10: v = new Vector2(Screen.width, Screen.height * 0.5f); break;
            case 36: v = new Vector2(0f, Screen.height); break;
            case 33: v = new Vector2(Screen.width * 0.5f, Screen.height); break;
            case 40: v = new Vector2(Screen.width, Screen.height); break;
            default: v = Vector2.zero; break;
        }
        pos  = v + relativePosition;
        float rx = pos.x - size.x * 0.5f;
        float ry = pos.y - size.y * 0.5f;
        pivot.Set(rx + size.x * 0.5f, ry + size.y * 0.5f);
    }

    // intersectRect — vẫn giữ lại để tương thích nếu class khác gọi
    public Rect intersectRect(Rect r1, Rect r2)
    {
        float x  = Mathf.Max(r1.x, r2.x);
        float y  = Mathf.Max(r1.y, r2.y);
        float x2 = Mathf.Min(r1.xMax, r2.xMax);
        float y2 = Mathf.Min(r1.yMax, r2.yMax);
        _intersectResult.Set(x, y, Mathf.Max(x2 - x, -30000f), Mathf.Max(y2 - y, -30000f));
        return _intersectResult;
    }
}
