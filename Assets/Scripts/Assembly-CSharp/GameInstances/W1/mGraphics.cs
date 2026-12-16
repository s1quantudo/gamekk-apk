using System.Collections.Generic;
using UnityEngine;

namespace W1
{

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
    // Texture cache — dùng Dictionary<int,Texture2D> thay Hashtable
    // Key = ARGB int (32-bit) → không tốn GC như string concat
    // ─────────────────────────────────────────────
    private static readonly Dictionary<int, Texture2D> solidTexCache = new Dictionary<int, Texture2D>(64);
    private const int MAX_CACHE = 256;

    // Giữ lại Hashtable cũ để tương thích với code khác dùng cachedTextures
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

    private int currentBGColor = -1;

    // ─────────────────────────────────────────────
    // Solid texture helper — pack RGBA thành int key
    // ─────────────────────────────────────────────
    private static int MakeColorKey(float r, float g, float b, float a)
    {
        int ri = (int)(r * 255f) & 0xFF;
        int gi = (int)(g * 255f) & 0xFF;
        int bi = (int)(b * 255f) & 0xFF;
        int ai = (int)(a * 255f) & 0xFF;
        return (ai << 24) | (ri << 16) | (gi << 8) | bi;
    }

    private Texture2D GetSolidTex(float r, float g, float b, float a)
    {
        int key = MakeColorKey(r, g, b, a);
        if (solidTexCache.TryGetValue(key, out Texture2D tex) && tex != null)
            return tex;

        if (solidTexCache.Count >= MAX_CACHE)
            solidTexCache.Clear();

        tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, new Color(r, g, b, a));
        tex.Apply(false, true); // makeNoLongerReadable=true → GPU-only, tiết kiệm RAM
        solidTexCache[key] = tex;
        return tex;
    }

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
    // Begin/End clip group helper — tránh lặp code
    // ─────────────────────────────────────────────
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
    // fillRect
    // ─────────────────────────────────────────────
    public void fillRect(int x, int y, int w, int h)
    {
        w *= zoomLevel; h *= zoomLevel;
        if (w <= 0 || h <= 0) return;

        x = x * zoomLevel + (isTranslate ? translateX : 0);
        y = y * zoomLevel + (isTranslate ? translateY : 0);

        Texture2D tex = GetSolidTex(r, g, b, a);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(x - cx, y - cy, w, h);
        GUI.DrawTexture(_drawRect, tex);
        EndClipIfNeeded();
    }

    // fillRect1px — giống fillRect nhưng có offset X
    public void fillRect1px(int x, int y, int w, int h, int offset)
    {
        h *= zoomLevel;
        if (w <= 0 || h <= 0) return;

        x = x * zoomLevel + offset + (isTranslate ? translateX : 0);
        y = y * zoomLevel           + (isTranslate ? translateY : 0);

        Texture2D tex = GetSolidTex(r, g, b, a);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(x - cx, y - cy, w, h);
        GUI.DrawTexture(_drawRect, tex);
        EndClipIfNeeded();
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
        float radius = Mathf.Clamp(Mathf.Min(arcW, arcH) * 0.5f * zoomLevel, 0f, Mathf.Min(rw, rh) * 0.5f);
        float bw = Mathf.Max(1f, thicknessPx);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), new Vector4(bw, bw, bw, bw), radius);
        EndClipIfNeeded();
    }

    public void fillRoundRect(int x, int y, int w, int h, int arcW, int arcH)
    {
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || Event.current == null || Event.current.type != EventType.Repaint) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);
        float radius = Mathf.Clamp(Mathf.Min(arcW, arcH) * 0.5f * zoomLevel, 0f, Mathf.Min(rw, rh) * 0.5f);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(r, g, b, a), Vector4.zero, radius);
        EndClipIfNeeded();
    }

    public void fillRoundRectAlpha(int x, int y, int w, int h, int arc, int rgb, float alpha)
    {
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f || Event.current == null || Event.current.type != EventType.Repaint) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);
        float radius = Mathf.Clamp(arc * 0.5f * zoomLevel, 0f, Mathf.Min(rw, rh) * 0.5f);
        Color col = new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, alpha);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.DrawTexture(_drawRect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, col, Vector4.zero, radius);
        EndClipIfNeeded();
    }

    public void drawTextureTinted(Texture2D tex, float x, float y, float w, float h, Color tint)
    {
        if (tex == null || Event.current == null || Event.current.type != EventType.Repaint) return;
        float rw = w * zoomLevel;
        float rh = h * zoomLevel;
        if (rw <= 0f || rh <= 0f) return;

        float rx = x * zoomLevel + (isTranslate ? translateX : 0);
        float ry = y * zoomLevel + (isTranslate ? translateY : 0);

        if (isClip)
        {
            int cx = clipX + (isTranslate ? clipTX : 0);
            int cy = clipY + (isTranslate ? clipTY : 0);
            if (rx + rw <= cx || rx >= cx + clipW || ry + rh <= cy || ry >= cy + clipH) return;
        }

        BeginClipIfNeeded(out int gcx, out int gcy);
        _drawRect.Set(rx - gcx, ry - gcy, rw, rh);
        GUI.DrawTexture(_drawRect, tex, ScaleMode.StretchToFill, true, 0f, tint, Vector4.zero, 0f);
        EndClipIfNeeded();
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

            _drawRect.Set(ix, iy, ix2 - ix, iy2 - iy);
            _uvRect.Set(cu0, cvBottom, cuSpan, cvSpan);
            Color prev = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
            GUI.color = prev;
        }
        else
        {
            _drawRect.Set(rx, ry, rw, rh);
            _uvRect.Set(u0, v0, uSpan, vSpan);
            Color prev = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(_drawRect, tex, _uvRect, true);
            GUI.color = prev;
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

            _drawRect.Set(ix, iy, ix2 - ix, iy2 - iy);
            _uvRect.Set(u0, vShift - (vTop + vSpan), uSpan, vSpan);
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

            _drawRect.Set(rx, ry, rw, rh);
            _uvRect.Set(0f, vShift - vSpan, uSpan, vSpan);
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
        x1 = x1 * zoomLevel + (isTranslate ? translateX : 0);
        y1 = y1 * zoomLevel + (isTranslate ? translateY : 0);
        x2 = x2 * zoomLevel + (isTranslate ? translateX : 0);
        y2 = y2 * zoomLevel + (isTranslate ? translateY : 0);

        Texture2D tex = GetSolidTex(r, g, b, a);

        Vector2 p1  = new Vector2(x1, y1);
        Vector2 p2  = new Vector2(x2, y2);
        Vector2 dir = p2 - p1;
        float   ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        GUIUtility.RotateAroundPivot(ang, p1);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(p1.x - cx, p1.y - cy, dir.magnitude, 1f);
        Graphics.DrawTexture(_drawRect, tex);
        EndClipIfNeeded();

        GUIUtility.RotateAroundPivot(-ang, p1);
    }

    // ─────────────────────────────────────────────
    // drawString
    // ─────────────────────────────────────────────
    public void drawString(string s, int x, int y, GUIStyle style)
    {
        x = x * zoomLevel + (isTranslate ? translateX : 0);
        y = y * zoomLevel + (isTranslate ? translateY : 0);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(x - cx, y - cy, ScaleGUI.WIDTH, 100f);
        GUI.Label(_drawRect, s, style);
        EndClipIfNeeded();
    }

    public void drawString(string s, int x, int y, GUIStyle style, int w)
    {
        x = x * zoomLevel + (isTranslate ? translateX : 0);
        y = y * zoomLevel + (isTranslate ? translateY : 0);

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(x - cx, y - cy - 4, w, 100f);
        GUI.Label(_drawRect, s, style);
        EndClipIfNeeded();
    }

    public void drawStringBox(string s, int boxX, int boxY, int boxW, int boxH, GUIStyle style)
    {
        if (string.IsNullOrEmpty(s)) return;
        float rx = boxX * zoomLevel + (isTranslate ? translateX : 0);
        float ry = boxY * zoomLevel + (isTranslate ? translateY : 0);
        float rw = boxW * zoomLevel;
        float rh = boxH * zoomLevel;

        BeginClipIfNeeded(out int cx, out int cy);
        _drawRect.Set(rx - cx, ry - cy, rw, rh);
        GUI.Label(_drawRect, s, style);
        EndClipIfNeeded();
    }

    // ─────────────────────────────────────────────
    // Image drawing
    // ─────────────────────────────────────────────
    public static int getImageWidth(Image image)  => image.getWidth();
    public static int getImageHeight(Image image) => image.getHeight();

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

        float texW = image.texture.width;
        float texH = image.texture.height;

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
        _drawRect.Set(x * zoomLevel, y * zoomLevel, image.w, image.h);
        Graphics.DrawTexture(_drawRect, image.texture);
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


}
