using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bộ gom batch GPU immediate-mode cho lõi vẽ 2D mGraphics / GkkDamageFont / mFont.
/// Gom liên tiếp các hình chữ nhật, sprite, số sát thương và ký tự chữ dùng chung Material/Texture
/// thành 1 lệnh vẽ GL.Begin(GL.TRIANGLES) duy nhất, giữ nguyên 100% thứ tự lớp vẽ (Painter's Order),
/// cắt clip thuần CPU (kể cả UV xoay 90 độ của font atlas) và hỗ trợ đầy đủ màn dọc J2ME.
/// </summary>
public static class GkkQuadBatcher
{
    private const int MAX_QUADS = 1024;
    private const int MAX_MAT_CACHE = 512;

    private struct Quad
    {
        public float X0, Y0, X1, Y1, X2, Y2, X3, Y3;
        public float UTL, VTL, UTR, VTR, UBR, VBR, UBL, VBL;
        public Color32 Color;
    }

    private struct MatEntry
    {
        public Texture Tex;
        public Material Mat;
    }

    private static readonly Quad[] _quads = new Quad[MAX_QUADS];
    private static int _count;
    private static Material _currentMat;

    private static bool _initAttempted;
    private static bool _supported;
    private static Shader _uiShader;
    private static Shader _addShader;
    private static Material _whiteMat;
    private static readonly Dictionary<int, MatEntry> _texMats = new Dictionary<int, MatEntry>(128);
    private static readonly Dictionary<int, MatEntry> _texAddMats = new Dictionary<int, MatEntry>(64);
    private static readonly List<int> _evictKeys = new List<int>(64);

    // Frame viewport state
    private static bool _frameActive;
    private static bool _isSubViewport;
    private static float _screenW;
    private static float _screenH;
    private static float _vpX;
    private static float _vpY;
    private static float _vpW;
    private static float _vpH;

    // 2D pivot rotation transform (dùng để nghiêng nhân vật theo góc mũi Phi Kiếm khi bay)
    private static bool _rotActive;
    private static float _rotPivotX;
    private static float _rotPivotY;
    private static float _rotCos;
    private static float _rotSin;

    public static void SetRotation(float pivotPxX, float pivotPxY, float angleDeg)
    {
        if (Mathf.Abs(angleDeg) < 0.05f)
        {
            _rotActive = false;
            return;
        }
        _rotActive = true;
        _rotPivotX = pivotPxX;
        _rotPivotY = pivotPxY;
        float rad = angleDeg * Mathf.Deg2Rad;
        _rotCos = Mathf.Cos(rad);
        _rotSin = Mathf.Sin(rad);
    }

    public static void ClearRotation()
    {
        _rotActive = false;
    }

    // Dynamic TTF glyph tracking (ngăn stale UV khi Unity mở rộng font atlas giữa frame)
    private static bool _fontCallbackHooked;
    private static readonly HashSet<ulong> _bakedGlyphs = new HashSet<ulong>(512);
    private static CharacterInfo[] _glyphBuf = new CharacterInfo[256];

    public static bool IsActive => _frameActive && _supported;
    public static bool SupportsAdditive => EnsureInitialized() && _addShader != null;

    private static bool EnsureInitialized()
    {
        if (_initAttempted) return _supported;
        _initAttempted = true;

        _uiShader = Shader.Find("UI/Default");
        if (_uiShader == null)
        {
            _uiShader = Shader.Find("Sprites/Default");
        }
        if (_uiShader == null)
        {
            _supported = false;
            return false;
        }

        _addShader = Resources.Load<Shader>("Shaders/GkkVfxAdditive");
        if (_addShader == null)
        {
            _addShader = Shader.Find("GameKK/VfxAdditive");
        }
        if (_addShader == null)
        {
            _addShader = Shader.Find("Legacy Shaders/Particles/Additive");
        }

        _whiteMat = CreateSpriteMaterial(Texture2D.whiteTexture);
        _supported = (_whiteMat != null);

        if (_supported && !_fontCallbackHooked)
        {
            Font.textureRebuilt += OnFontTextureRebuilt;
            _fontCallbackHooked = true;
        }
        return _supported;
    }

    private static Material CreateAdditiveMaterial(Texture tex)
    {
        Shader sh = _addShader != null ? _addShader : _uiShader;
        if (sh == null || tex == null) return null;
        Material m = new Material(sh);
        m.hideFlags = HideFlags.HideAndDontSave;
        m.mainTexture = tex;
        if (m.HasProperty("_Color"))
        {
            m.SetColor("_Color", Color.white);
        }
        return m;
    }

    private static Material CreateSpriteMaterial(Texture tex)
    {
        if (_uiShader == null || tex == null) return null;
        Material m = new Material(_uiShader);
        m.hideFlags = HideFlags.HideAndDontSave;
        m.mainTexture = tex;
        m.SetColor("_Color", Color.white);
        if (m.HasProperty("_TextureSampleAdd"))
        {
            m.SetVector("_TextureSampleAdd", Vector4.zero);
        }
        if (m.HasProperty("_StencilComp"))
        {
            m.SetInt("_StencilComp", 8); // CompareFunction.Always
        }
        if (m.HasProperty("_ColorMask"))
        {
            m.SetInt("_ColorMask", 15); // RGBA
        }
        if (m.HasProperty("unity_GUIZTestMode"))
        {
            m.SetInt("unity_GUIZTestMode", 8); // CompareFunction.Always
        }
        return m;
    }

    private static Material GetMaterialForTexture(Texture tex, bool additive = false)
    {
        if (tex == null) return null;
        if (!additive && ReferenceEquals(tex, Texture2D.whiteTexture))
        {
            return _whiteMat;
        }

        Dictionary<int, MatEntry> cache = additive ? _texAddMats : _texMats;
        int id = tex.GetInstanceID();
        if (cache.TryGetValue(id, out MatEntry entry))
        {
            if (entry.Mat != null && ReferenceEquals(entry.Tex, tex))
            {
                return entry.Mat;
            }
            if (entry.Mat != null)
            {
                UnityEngine.Object.Destroy(entry.Mat);
            }
            cache.Remove(id);
        }

        if (cache.Count >= MAX_MAT_CACHE)
        {
            PruneMaterialCache(cache);
        }

        Material mat = additive ? CreateAdditiveMaterial(tex) : CreateSpriteMaterial(tex);
        if (mat != null)
        {
            cache[id] = new MatEntry { Tex = tex, Mat = mat };
        }
        return mat;
    }

    private static void PruneMaterialCache(Dictionary<int, MatEntry> cache)
    {
        // Flush trước khi dọn Material để không xóa Material đang nằm trong batch
        Flush();
        _evictKeys.Clear();
        foreach (var kv in cache)
        {
            if (kv.Value.Tex == null || kv.Value.Mat == null)
            {
                _evictKeys.Add(kv.Key);
            }
        }
        for (int i = 0; i < _evictKeys.Count; i++)
        {
            int k = _evictKeys[i];
            if (cache.TryGetValue(k, out MatEntry e) && e.Mat != null)
            {
                UnityEngine.Object.Destroy(e.Mat);
            }
            cache.Remove(k);
        }

        if (cache.Count >= MAX_MAT_CACHE)
        {
            foreach (var kv in cache)
            {
                if (kv.Value.Mat != null)
                {
                    UnityEngine.Object.Destroy(kv.Value.Mat);
                }
            }
            cache.Clear();
        }
    }

    private static void OnFontTextureRebuilt(Font rebuiltFont)
    {
        // Xóa cache ký tự đã bake để frame/chuỗi sau tự RequestCharactersInTexture lại an toàn
        _bakedGlyphs.Clear();
    }

    public static void BeginFrame(bool isSubViewport, Rect vpRect)
    {
        _count = 0;
        _currentMat = null;
        _rotActive = false;
        if (Event.current == null || Event.current.type != EventType.Repaint || !EnsureInitialized())
        {
            _frameActive = false;
            return;
        }

        _screenW = Screen.width;
        _screenH = Screen.height;
        _isSubViewport = isSubViewport;
        if (isSubViewport)
        {
            _vpX = vpRect.x;
            _vpY = vpRect.y;
            _vpW = vpRect.width;
            _vpH = vpRect.height;
        }
        else
        {
            _vpX = 0f;
            _vpY = 0f;
            _vpW = _screenW;
            _vpH = _screenH;
        }

        _frameActive = (_screenW > 0f && _screenH > 0f && _vpW > 0f && _vpH > 0f);
    }

    public static void EndFrame()
    {
        Flush();
        _frameActive = false;
    }

    public static void ReleaseAll()
    {
        _count = 0;
        _currentMat = null;
        _frameActive = false;
        _rotActive = false;
        _bakedGlyphs.Clear();

        if (_fontCallbackHooked)
        {
            Font.textureRebuilt -= OnFontTextureRebuilt;
            _fontCallbackHooked = false;
        }

        if (_whiteMat != null)
        {
            UnityEngine.Object.Destroy(_whiteMat);
            _whiteMat = null;
        }
        foreach (var kv in _texMats)
        {
            if (kv.Value.Mat != null)
            {
                UnityEngine.Object.Destroy(kv.Value.Mat);
            }
        }
        _texMats.Clear();
        foreach (var kv in _texAddMats)
        {
            if (kv.Value.Mat != null)
            {
                UnityEngine.Object.Destroy(kv.Value.Mat);
            }
        }
        _texAddMats.Clear();
        _initAttempted = false;
        _supported = false;
    }

    public static void Flush()
    {
        int count = _count;
        if (count <= 0)
        {
            _currentMat = null;
            return;
        }

        Material mat = _currentMat;
        _count = 0;
        _currentMat = null;
        if (mat == null) return;

        GL.PushMatrix();
        GL.LoadPixelMatrix(0f, _screenW, _screenH, 0f);
        mat.SetPass(0);
        GL.Begin(GL.TRIANGLES);

        Color32 lastCol = default(Color32);
        for (int i = 0; i < count; i++)
        {
            ref Quad q = ref _quads[i];
            if (i == 0 || q.Color.r != lastCol.r || q.Color.g != lastCol.g || q.Color.b != lastCol.b || q.Color.a != lastCol.a)
            {
                lastCol = q.Color;
                GL.Color(lastCol);
            }

            // Tam giác 1: TL -> TR -> BR
            GL.TexCoord2(q.UTL, q.VTL); GL.Vertex3(q.X0, q.Y0, 0f);
            GL.TexCoord2(q.UTR, q.VTR); GL.Vertex3(q.X1, q.Y1, 0f);
            GL.TexCoord2(q.UBR, q.VBR); GL.Vertex3(q.X2, q.Y2, 0f);

            // Tam giác 2: TL -> BR -> BL
            GL.TexCoord2(q.UTL, q.VTL); GL.Vertex3(q.X0, q.Y0, 0f);
            GL.TexCoord2(q.UBR, q.VBR); GL.Vertex3(q.X2, q.Y2, 0f);
            GL.TexCoord2(q.UBL, q.VBL); GL.Vertex3(q.X3, q.Y3, 0f);
        }

        GL.End();
        GL.PopMatrix();
    }

    private static void PushRawQuad(
        Material mat,
        float x0, float y0, float x1, float y1,
        float utl, float vtl, float utr, float vtr,
        float ubr, float vbr, float ubl, float vbl,
        Color32 color)
    {
        if (mat == null || color.a == 0 || x1 <= x0 || y1 <= y0) return;

        if (_rotActive)
        {
            float dx0 = x0 - _rotPivotX, dy0 = y0 - _rotPivotY;
            float dx1 = x1 - _rotPivotX, dy1 = y1 - _rotPivotY;
            float rx0 = _rotPivotX + dx0 * _rotCos - dy0 * _rotSin;
            float ry0 = _rotPivotY + dx0 * _rotSin + dy0 * _rotCos;
            float rx1 = _rotPivotX + dx1 * _rotCos - dy0 * _rotSin;
            float ry1 = _rotPivotY + dx1 * _rotSin + dy0 * _rotCos;
            float rx2 = _rotPivotX + dx1 * _rotCos - dy1 * _rotSin;
            float ry2 = _rotPivotY + dx1 * _rotSin + dy1 * _rotCos;
            float rx3 = _rotPivotX + dx0 * _rotCos - dy1 * _rotSin;
            float ry3 = _rotPivotY + dx0 * _rotSin + dy1 * _rotCos;

            if (_isSubViewport)
            {
                float minX = Mathf.Min(Mathf.Min(rx0, rx1), Mathf.Min(rx2, rx3));
                float maxX = Mathf.Max(Mathf.Max(rx0, rx1), Mathf.Max(rx2, rx3));
                float minY = Mathf.Min(Mathf.Min(ry0, ry1), Mathf.Min(ry2, ry3));
                float maxY = Mathf.Max(Mathf.Max(ry0, ry1), Mathf.Max(ry2, ry3));
                if (maxX <= 0f || minX >= _vpW || maxY <= 0f || minY >= _vpH) return;
                rx0 += _vpX; rx1 += _vpX; rx2 += _vpX; rx3 += _vpX;
                ry0 += _vpY; ry1 += _vpY; ry2 += _vpY; ry3 += _vpY;
            }

            if (_count > 0 && !ReferenceEquals(_currentMat, mat))
            {
                Flush();
            }
            _currentMat = mat;

            ref Quad rq = ref _quads[_count++];
            rq.X0 = rx0; rq.Y0 = ry0;
            rq.X1 = rx1; rq.Y1 = ry1;
            rq.X2 = rx2; rq.Y2 = ry2;
            rq.X3 = rx3; rq.Y3 = ry3;
            rq.UTL = utl; rq.VTL = vtl;
            rq.UTR = utr; rq.VTR = vtr;
            rq.UBR = ubr; rq.VBR = vbr;
            rq.UBL = ubl; rq.VBL = vbl;
            rq.Color = color;

            if (_count >= MAX_QUADS)
            {
                Flush();
            }
            return;
        }

        // Màn dọc J2ME: cắt clip thuần CPU theo khung sub-viewport [0.._vpW, 0.._vpH] rồi tịnh tiến
        // sang tọa độ pixel toàn màn hình (+_vpX, +_vpY). Không gọi GL.Viewport() trong OnGUI vì
        // GL.PopMatrix() không khôi phục GL.Viewport và làm lệch/nén các lệnh GUI.DrawTexture/GUI.Label sau đó.
        if (_isSubViewport)
        {
            float ix0 = (x0 > 0f) ? x0 : 0f;
            float iy0 = (y0 > 0f) ? y0 : 0f;
            float ix1 = (x1 < _vpW) ? x1 : _vpW;
            float iy1 = (y1 < _vpH) ? y1 : _vpH;
            if (ix1 <= ix0 || iy1 <= iy0) return;

            if (ix0 != x0 || iy0 != y0 || ix1 != x1 || iy1 != y1)
            {
                float invW = 1f / (x1 - x0);
                float invH = 1f / (y1 - y0);
                float fx0 = (ix0 - x0) * invW;
                float fx1 = (ix1 - x0) * invW;
                float fy0 = (iy0 - y0) * invH;
                float fy1 = (iy1 - y0) * invH;

                float topU0 = utl + (utr - utl) * fx0;
                float topV0 = vtl + (vtr - vtl) * fx0;
                float topU1 = utl + (utr - utl) * fx1;
                float topV1 = vtl + (vtr - vtl) * fx1;

                float botU0 = ubl + (ubr - ubl) * fx0;
                float botV0 = vbl + (vbr - vbl) * fx0;
                float botU1 = ubl + (ubr - ubl) * fx1;
                float botV1 = vbl + (vbr - vbl) * fx1;

                utl = topU0 + (botU0 - topU0) * fy0;
                vtl = topV0 + (botV0 - topV0) * fy0;
                utr = topU1 + (botU1 - topU1) * fy0;
                vtr = topV1 + (botV1 - topV1) * fy0;
                ubr = topU1 + (botU1 - topU1) * fy1;
                vbr = topV1 + (botV1 - topV1) * fy1;
                ubl = topU0 + (botU0 - topU0) * fy1;
                vbl = topV0 + (botV0 - topV0) * fy1;

                x0 = ix0;
                y0 = iy0;
                x1 = ix1;
                y1 = iy1;
            }

            x0 += _vpX;
            x1 += _vpX;
            y0 += _vpY;
            y1 += _vpY;
        }

        if (_count > 0 && !ReferenceEquals(_currentMat, mat))
        {
            Flush();
        }
        _currentMat = mat;

        ref Quad q = ref _quads[_count++];
        q.X0 = x0; q.Y0 = y0;
        q.X1 = x1; q.Y1 = y0;
        q.X2 = x1; q.Y2 = y1;
        q.X3 = x0; q.Y3 = y1;
        q.UTL = utl; q.VTL = vtl;
        q.UTR = utr; q.VTR = vtr;
        q.UBR = ubr; q.VBR = vbr;
        q.UBL = ubl; q.VBL = vbl;
        q.Color = color;

        if (_count >= MAX_QUADS)
        {
            Flush();
        }
    }

    public static void PushOrientedQuad(
        Texture tex,
        float x0, float y0, float x1, float y1,
        float x2, float y2, float x3, float y3,
        float uLeft, float vBottom, float uRight, float vTop,
        Color color,
        bool additive = false)
    {
        if (!_frameActive || !_supported || tex == null) return;
        Color32 c32 = color;
        if (c32.a == 0) return;

        if (_isSubViewport)
        {
            float minX = Mathf.Min(Mathf.Min(x0, x1), Mathf.Min(x2, x3));
            float maxX = Mathf.Max(Mathf.Max(x0, x1), Mathf.Max(x2, x3));
            float minY = Mathf.Min(Mathf.Min(y0, y1), Mathf.Min(y2, y3));
            float maxY = Mathf.Max(Mathf.Max(y0, y1), Mathf.Max(y2, y3));
            if (maxX <= 0f || minX >= _vpW || maxY <= 0f || minY >= _vpH) return;
            x0 += _vpX; x1 += _vpX; x2 += _vpX; x3 += _vpX;
            y0 += _vpY; y1 += _vpY; y2 += _vpY; y3 += _vpY;
        }

        Material mat = GetMaterialForTexture(tex, additive);
        if (mat == null) return;

        if (_count > 0 && !ReferenceEquals(_currentMat, mat))
        {
            Flush();
        }
        _currentMat = mat;

        ref Quad q = ref _quads[_count++];
        q.X0 = x0; q.Y0 = y0;
        q.X1 = x1; q.Y1 = y1;
        q.X2 = x2; q.Y2 = y2;
        q.X3 = x3; q.Y3 = y3;
        q.UTL = uLeft;  q.VTL = vTop;
        q.UTR = uRight; q.VTR = vTop;
        q.UBR = uRight; q.VBR = vBottom;
        q.UBL = uLeft;  q.VBL = vBottom;
        q.Color = c32;

        if (_count >= MAX_QUADS)
        {
            Flush();
        }
    }

    public static void PushWhiteRect(float x, float y, float w, float h, Color color)
    {
        if (!_frameActive || !_supported || w <= 0f || h <= 0f) return;
        Color32 c32 = color;
        if (c32.a == 0) return;
        PushRawQuad(_whiteMat, x, y, x + w, y + h, 0f, 1f, 1f, 1f, 1f, 0f, 0f, 0f, c32);
    }

    public static void PushRectUV(
        Texture tex,
        float x, float y, float w, float h,
        float uLeft, float vBottom, float uRight, float vTop,
        Color color,
        bool additive = false)
    {
        if (!_frameActive || !_supported || tex == null || w <= 0f || h <= 0f) return;
        Color32 c32 = color;
        if (c32.a == 0) return;
        Material mat = GetMaterialForTexture(tex, additive);
        if (mat == null) return;
        PushRawQuad(mat, x, y, x + w, y + h, uLeft, vTop, uRight, vTop, uRight, vBottom, uLeft, vBottom, c32);
    }

    public static void PushRectUV(
        Texture tex,
        float x, float y, float w, float h,
        float uLeft, float vBottom, float uRight, float vTop,
        Color32 c32,
        bool additive = false)
    {
        if (!_frameActive || !_supported || tex == null || w <= 0f || h <= 0f || c32.a == 0) return;
        Material mat = GetMaterialForTexture(tex, additive);
        if (mat == null) return;
        PushRawQuad(mat, x, y, x + w, y + h, uLeft, vTop, uRight, vTop, uRight, vBottom, uLeft, vBottom, c32);
    }

    public static void PushRotatedRectUV(
        Texture tex,
        float centerX, float centerY, float w, float h, float angleDeg,
        float uLeft, float vBottom, float uRight, float vTop,
        Color color,
        bool additive = false)
    {
        if (!_frameActive || !_supported || tex == null || w <= 0f || h <= 0f) return;
        float hw = w * 0.5f;
        float hh = h * 0.5f;
        if (Mathf.Abs(angleDeg) < 0.05f)
        {
            PushRectUV(tex, centerX - hw, centerY - hh, w, h, uLeft, vBottom, uRight, vTop, color, additive);
            return;
        }
        float rad = angleDeg * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        float hxCos = hw * cos, hxSin = hw * sin;
        float hyCos = hh * cos, hySin = hh * sin;
        // TL (-hw,-hh), TR (+hw,-hh), BR (+hw,+hh), BL (-hw,+hh)
        float x0 = centerX - hxCos + hySin;
        float y0 = centerY - hxSin - hyCos;
        float x1 = centerX + hxCos + hySin;
        float y1 = centerY + hxSin - hyCos;
        float x2 = centerX + hxCos - hySin;
        float y2 = centerY + hxSin + hyCos;
        float x3 = centerX - hxCos - hySin;
        float y3 = centerY - hxSin + hyCos;
        PushOrientedQuad(tex, x0, y0, x1, y1, x2, y2, x3, y3, uLeft, vBottom, uRight, vTop, color, additive);
    }

    private static void PushClipped4UV(
        Material mat,
        float x0, float y0, float x1, float y1,
        Vector2 uvTL, Vector2 uvTR, Vector2 uvBR, Vector2 uvBL,
        Color32 color,
        bool hasClip, float cx0, float cy0, float cx1, float cy1)
    {
        if (!hasClip)
        {
            PushRawQuad(mat, x0, y0, x1, y1, uvTL.x, uvTL.y, uvTR.x, uvTR.y, uvBR.x, uvBR.y, uvBL.x, uvBL.y, color);
            return;
        }

        float ix0 = (x0 > cx0) ? x0 : cx0;
        float iy0 = (y0 > cy0) ? y0 : cy0;
        float ix1 = (x1 < cx1) ? x1 : cx1;
        float iy1 = (y1 < cy1) ? y1 : cy1;
        if (ix1 <= ix0 || iy1 <= iy0) return;

        if (ix0 == x0 && iy0 == y0 && ix1 == x1 && iy1 == y1)
        {
            PushRawQuad(mat, x0, y0, x1, y1, uvTL.x, uvTL.y, uvTR.x, uvTR.y, uvBR.x, uvBR.y, uvBL.x, uvBL.y, color);
            return;
        }

        // Nội suy song tuyến (bilinear) cho 4 góc UV — chính xác cả khi glyph trong dynamic font atlas bị xoay 90 độ
        float invW = 1f / (x1 - x0);
        float invH = 1f / (y1 - y0);
        float fx0 = (ix0 - x0) * invW;
        float fx1 = (ix1 - x0) * invW;
        float fy0 = (iy0 - y0) * invH;
        float fy1 = (iy1 - y0) * invH;

        Vector2 top0 = Vector2.LerpUnclamped(uvTL, uvTR, fx0);
        Vector2 top1 = Vector2.LerpUnclamped(uvTL, uvTR, fx1);
        Vector2 bot0 = Vector2.LerpUnclamped(uvBL, uvBR, fx0);
        Vector2 bot1 = Vector2.LerpUnclamped(uvBL, uvBR, fx1);

        Vector2 cTL = Vector2.LerpUnclamped(top0, bot0, fy0);
        Vector2 cTR = Vector2.LerpUnclamped(top1, bot1, fy0);
        Vector2 cBR = Vector2.LerpUnclamped(top1, bot1, fy1);
        Vector2 cBL = Vector2.LerpUnclamped(top0, bot0, fy1);

        PushRawQuad(mat, ix0, iy0, ix1, iy1, cTL.x, cTL.y, cTR.x, cTR.y, cBR.x, cBR.y, cBL.x, cBL.y, color);
    }

    /// <summary>
    /// Vẽ chuỗi chữ đơn dòng trực tiếp bằng glyph atlas của Unity Font (gộp vào GkkQuadBatcher).
    /// Trả về false nếu gặp ký tự xuống dòng, thẻ rich-text hoặc ký tự ngoài font (tự fallback sang GUI.Label).
    /// </summary>
    public static bool TryDrawString(
        Font font, string st, int reqSize, Color color,
        float rectX, float rectY, float rectW, int align,
        bool isVCenter, float boxH, float padLeft, float padRight, float padTop,
        bool hasClip, float cx0, float cy0, float cx1, float cy1)
    {
        if (!_frameActive || !_supported || font == null || string.IsNullOrEmpty(st))
        {
            return false;
        }

        int len = st.Length;
        // Bỏ qua chuỗi nhiều dòng, tab hoặc có khả năng chứa rich-text (<color=...>) -> fallback GUI.Label
        for (int i = 0; i < len; i++)
        {
            char c = st[i];
            if (c == '\n' || c == '\r' || c == '\t' || c == '<')
            {
                return false;
            }
        }

        Material fontMat = font.material;
        if (fontMat == null)
        {
            return false;
        }

        if (len > _glyphBuf.Length)
        {
            int newSize = _glyphBuf.Length;
            while (newSize < len) newSize *= 2;
            _glyphBuf = new CharacterInfo[newSize];
        }

        bool isDynamic = font.dynamic;
        int querySize = isDynamic ? ((reqSize > 0) ? reqSize : font.fontSize) : 0;

        if (isDynamic)
        {
            ulong keyPrefix = ((ulong)(uint)font.GetInstanceID() << 32) | ((ulong)(uint)(querySize & 0xFFFF) << 16);
            bool needRequest = false;
            for (int i = 0; i < len; i++)
            {
                if (!_bakedGlyphs.Contains(keyPrefix | st[i]))
                {
                    needRequest = true;
                    break;
                }
            }
            if (needRequest)
            {
                // Flush trước khi RequestCharactersInTexture phòng trường hợp Unity mở rộng/tái tạo texture atlas
                Flush();
                font.RequestCharactersInTexture(st, querySize, FontStyle.Normal);
                if (_bakedGlyphs.Count > 8192)
                {
                    _bakedGlyphs.Clear();
                }
                for (int i = 0; i < len; i++)
                {
                    _bakedGlyphs.Add(keyPrefix | st[i]);
                }
            }
        }

        int totalAdvance = 0;
        for (int i = 0; i < len; i++)
        {
            if (!font.GetCharacterInfo(st[i], out _glyphBuf[i], querySize, FontStyle.Normal))
            {
                // Ký tự không có trong font (VD: emoji, ký tự đặc biệt cần OS fallback font) -> fallback GUI.Label
                return false;
            }
            totalAdvance += _glyphBuf[i].advance;
        }

        float scale = (isDynamic && querySize > 0 && font.fontSize > 0)
            ? ((float)querySize / (float)font.fontSize)
            : 1f;
        float scaledAscent = font.ascent * scale;
        float scaledLineH = font.lineHeight * scale;
        if (scaledAscent <= 0f)
        {
            scaledAscent = ((querySize > 0) ? querySize : font.fontSize) * 0.85f;
        }
        if (scaledLineH <= 0f)
        {
            scaledLineH = scaledAscent * 1.2f;
        }

        float baselineY;
        float penX;
        if (isVCenter)
        {
            float lineTopY = rectY + (boxH - scaledLineH) * 0.5f;
            baselineY = Mathf.Round(lineTopY + scaledAscent);
            switch (align)
            {
                case 0:
                    penX = rectX;
                    break;
                case 1:
                    penX = rectX + rectW - totalAdvance;
                    break;
                default:
                    penX = rectX + (rectW - totalAdvance) * 0.5f;
                    break;
            }
        }
        else
        {
            baselineY = Mathf.Round(rectY + padTop + scaledAscent);
            switch (align)
            {
                case 0:
                    penX = rectX + padLeft;
                    break;
                case 1:
                    penX = rectX + rectW - padRight - totalAdvance;
                    break;
                default:
                    penX = rectX + padLeft + (rectW - padLeft - padRight - totalAdvance) * 0.5f;
                    break;
            }
        }
        penX = Mathf.Round(penX);

        // Bỏ nhanh toàn bộ chuỗi nếu nằm hoàn toàn ngoài vùng clip
        if (hasClip)
        {
            if (penX + totalAdvance + 4f <= cx0
                || penX - 4f >= cx1
                || baselineY + scaledLineH <= cy0
                || baselineY - scaledAscent - 4f >= cy1)
            {
                return true;
            }
        }

        Color32 c32 = color;
        if (c32.a == 0) return true;

        for (int i = 0; i < len; i++)
        {
            ref CharacterInfo ci = ref _glyphBuf[i];
            if (ci.maxX > ci.minX && ci.maxY > ci.minY)
            {
                float gx0 = penX + ci.minX;
                float gx1 = penX + ci.maxX;
                float gy0 = baselineY - ci.maxY;
                float gy1 = baselineY - ci.minY;
                PushClipped4UV(
                    fontMat, gx0, gy0, gx1, gy1,
                    ci.uvTopLeft, ci.uvTopRight, ci.uvBottomRight, ci.uvBottomLeft,
                    c32, hasClip, cx0, cy0, cx1, cy1);
            }
            penX += ci.advance;
        }
        return true;
    }
}
