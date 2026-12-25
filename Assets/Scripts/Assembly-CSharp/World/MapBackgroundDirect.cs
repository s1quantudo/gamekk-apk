using UnityEngine;

// Dynamic map background renderer loaded from unified custom-assets.gkkpak (bg_hd/*).
public static class MapBackgroundDirect
{
    private const int CacheCap = 10;
    private static readonly string[] CacheKeys = new string[CacheCap];
    private static readonly Texture2D[] CacheTex = new Texture2D[CacheCap];
    private static readonly int[] CacheStamp = new int[CacheCap];
    private static int _tick;
    private static readonly Color NightTint = new Color(0.58f, 0.66f, 0.84f, 1f);

    public static void ClearCache()
    {
        for (int i = 0; i < CacheCap; i++)
        {
            CacheKeys[i] = null;
            CacheTex[i] = null;
            CacheStamp[i] = 0;
        }
    }

    private static string ResolveName(int mapId, int bgId)
    {
        if (mapId >= 0)
        {
            switch (mapId)
            {
            case 1: case 2: return "bg_map_1";
            case 10: return "bg_map_10";
            case 164: case 210: return "bg_map_164";
            case 166: case 168: return "bg_map_168";
            case 17: return "bg_map_17";
            case 22: return "bg_map_22";
            case 27: case 28: return "bg_map_27";
            case 32: return "bg_map_32";
            case 38: case 162: return "bg_map_38";
            case 4: return "bg_map_4";
            case 43: return "bg_map_43";
            case 48: case 138: return "bg_map_48";
            case 5: return "bg_map_5";
            case 72: return "bg_map_72";
            case 9: case 167: return "bg_map_9";
            case 0: case 56: case 73: case 75: case 76: case 77: case 79: case 111: case 129: case 149: case 160: case 161: case 177: case 202: case 203: case 204: case 205: case 206: case 207: return "bg_map_arena";
            case 84: case 112: case 114: case 115: case 116: case 125: case 126: case 127: case 128: return "bg_map_dungeon_fire";
            case 130: case 131: case 132: case 133: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 200: case 201: return "bg_map_festival";
            case 163: case 169: case 170: case 171: case 172: case 173: case 174: case 175: case 176: return "bg_map_karasumori";
            case 98: case 99: case 100: case 101: case 102: case 103: case 104: case 150: case 151: case 152: case 153: case 154: case 155: case 156: case 208: case 209: return "bg_map_war";
            }
        }
        switch (bgId)
        {
            case 0: return "bg_0";
            case 1: return "bg_1";
            case 2: return "bg_2";
            case 3: return "bg_3";
            case 4: return "bg_4";
            case 5: return "bg_5";
            case 6: return "bg_6";
            case 7: return "bg_7";
            case 8: return "bg_8";
            case 9: return "bg_9";
            case 10: return "bg_10";
            case 11: return "bg_11";
            case 12: return "bg_12";
            case 13: return "bg_13";
            case 14: return "bg_14";
            case 16: return "bg_16";
            default: return "bg_0";
        }
    }

    private static Texture2D LoadBg(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        _tick++;
        int freeSlot = -1;
        int oldestSlot = 0;
        int oldestStamp = int.MaxValue;
        for (int i = 0; i < CacheCap; i++)
        {
            if (CacheKeys[i] == name && CacheTex[i] != null)
            {
                CacheStamp[i] = _tick;
                return CacheTex[i];
            }
            if (CacheTex[i] == null && freeSlot < 0) freeSlot = i;
            if (CacheStamp[i] < oldestStamp)
            {
                oldestStamp = CacheStamp[i];
                oldestSlot = i;
            }
        }

        Texture2D tex = GkkAssetPackManager.LoadCustomTexture("bg_hd/" + name, false);
        if (tex == null)
        {
            tex = Resources.Load<Texture2D>("bg_hd/" + name);
        }
        if (tex == null) return null;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        int slot = freeSlot >= 0 ? freeSlot : oldestSlot;
        CacheKeys[slot] = name;
        CacheTex[slot] = tex;
        CacheStamp[slot] = _tick;
        return tex;
    }

    public static bool TryPaint(mGraphics g, int mapId, int bgId, int camX, int camY, int viewW, int viewH, bool isNightMode)
    {
        if (g == null || viewW <= 0 || viewH <= 0) return false;
        Texture2D tex = LoadBg(ResolveName(mapId, bgId));
        if (tex == null || tex.width <= 0 || tex.height <= 0) return false;

        bool menu = mapId < 0;
        float cover = Mathf.Max(viewW / (float)tex.width, viewH / (float)tex.height) * 1.04f;
        float dw = tex.width * cover;
        float dh = tex.height * cover;
        float uSpan = Mathf.Clamp01(viewW / dw);
        float vSpan = Mathf.Clamp01(viewH / dh);

        float ax = menu
            ? Mathf.Sin(Time.realtimeSinceStartup * 0.1f)
            : 2f * Mathf.Clamp01(camX / (float)Mathf.Max(1, TileMap.pxw - viewW)) - 1f;
        float ay = menu
            ? Mathf.Sin(Time.realtimeSinceStartup * 0.06f) * 0.5f
            : 2f * Mathf.Clamp01(camY / (float)Mathf.Max(1, TileMap.pxh - viewH)) - 1f;

        float u0 = (1f - uSpan) * (0.5f + ax * 0.35f);
        float v0 = (1f - vSpan) * (0.5f - ay * 0.25f);
        g.drawTextureRegionTinted(tex, 0f, 0f, viewW, viewH, u0, v0, uSpan, vSpan, isNightMode ? NightTint : Color.white);
        return true;
    }
}
