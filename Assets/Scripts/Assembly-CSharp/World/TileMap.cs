using Functions.Auto;
using System;
using System.IO;
using System.Threading;
using UnityEngine;

public partial class TileMap
{

    public sealed class __TabState
    {
        public int T_EMPTY;
        public int T_TOP;
        public int T_LEFT;
        public int T_RIGHT;
        public int T_TREE;
        public int T_WATERFALL;
        public int T_WATERFLOW;
        public int T_TOPFALL;
        public int T_OUTSIDE;
        public int T_DOWN1PIXEL;
        public int T_BRIDGE;
        public int T_UNDERWATER;
        public int T_SOLIDGROUND;
        public int T_BOTTOM;
        public int T_DIE;
        public int T_HEBI;
        public int T_BANG;
        public int T_JUM8;
        public int T_NT0;
        public int T_NT1;
        public int tmw;
        public int tmh;
        public int pxw;
        public int pxh;
        public int tileID;
        public char[] maps;
        public int[] types;
        public Image imgTileSmall;
        public Image imgMiniMap;
        public Image imgWaterfall;
        public Image imgTopWaterfall;
        public Image imgWaterflow;
        public Image imgLeaf;
        public Image imgflowRiver;
        public sbyte size;
        public int bx;
        public int dbx;
        public int fx;
        public int dfx;
        public string[] instruction;
        public int[] iX;
        public int[] iY;
        public int[] iW;
        public int iCount;
        public string mapName1;
        public string mapName;
        public sbyte versionMap;
        public sbyte zoneID;
        public sbyte bgID;
        public sbyte typeMap;
        public short mapID;
        public short oldMapID;
        public int cmtoYmini;
        public int cmyMini;
        public int cmdyMini;
        public int cmvyMini;
        public int cmtoXMini;
        public int cmxMini;
        public int cmdxMini;
        public int cmvxMini;
        public int wMiniMap;
        public int hMiniMap;
        public int posMiniMapX;
        public int posMiniMapY;
        public long timeTranMini;
        public MyVector vGo;
        public string[] mapNames;
        public sbyte MAP_NORMAL;
        public sbyte MAP_DAUTRUONG;
        public sbyte MAP_PB;
        public sbyte MAP_CHIENTRUONG;
        public mHashtable locationStand;
        public mHashtable itemMap;
        public int defaultSolidTile;
        public int totalTileLoad;
        public MyVector totalWater;
        public int[] totalTile;
        public int sizeMiniMap;
        public int gssx;
        public int gssxe;
        public int gssy;
        public int gssye;
        public int countx;
        public int county;
        public int[] colorMini;
        public Image[] imgTileMap;
        public Color[][][] colorMiniMap;
        public Color[] blackAr;
        public int miniSize;
        public int saveTileId;
        public bool isStopping;
        public float volume;
        public short[][] at2Short;
        public bool[] atBool;
        public int[] atInt;
        public short[] atShort;
        public bool cj;
        public int ci;
        public bool IsDangGoMap;
        public int MapMod;
        public int Time;
        public bool isLockMap;
        public object objLockMap;
    }

    private static void _InitTabState(__TabState s)
    {
        s.T_EMPTY = 0;
        s.T_TOP = 2;
        s.T_LEFT = 4;
        s.T_RIGHT = 8;
        s.T_TREE = 16;
        s.T_WATERFALL = 32;
        s.T_WATERFLOW = 64;
        s.T_TOPFALL = 128;
        s.T_OUTSIDE = 256;
        s.T_DOWN1PIXEL = 512;
        s.T_BRIDGE = 1024;
        s.T_UNDERWATER = 2048;
        s.T_SOLIDGROUND = 4096;
        s.T_BOTTOM = 8192;
        s.T_DIE = 16384;
        s.T_HEBI = 32768;
        s.T_BANG = 65536;
        s.T_JUM8 = 131072;
        s.T_NT0 = 262144;
        s.T_NT1 = 524288;
        s.size = 24;
        s.mapName1 = null;
        s.mapName = string.Empty;
        s.versionMap = 1;
        s.vGo = new MyVector();
        s.MAP_NORMAL = 0;
        s.MAP_DAUTRUONG = 1;
        s.MAP_PB = 2;
        s.MAP_CHIENTRUONG = 3;
        s.locationStand = new mHashtable();
        s.itemMap = new mHashtable();
        s.totalTileLoad = 0;
        s.totalWater = new MyVector();
        s.totalTile = new int[6] { 120, 141, 143, 103, 130, 130 };
        s.sizeMiniMap = 2;
        s.colorMini = new int[2] { 5257738, 8807192 };
        s.imgTileMap = new Image[150];
        s.colorMiniMap = new Color[5][][];
        s.miniSize = 2;
        s.saveTileId = -1;
        MapMod = -1;
        Time = 10;
        objLockMap = new object();
        T_EMPTY = 0;
        T_TOP = 2;
        T_LEFT = 4;
        T_RIGHT = 8;
        T_TREE = 16;
        T_WATERFALL = 32;
        T_WATERFLOW = 64;
        T_TOPFALL = 128;
        T_OUTSIDE = 256;
        T_DOWN1PIXEL = 512;
        T_BRIDGE = 1024;
        T_UNDERWATER = 2048;
        T_SOLIDGROUND = 4096;
        T_BOTTOM = 8192;
        T_DIE = 16384;
        T_HEBI = 32768;
        T_BANG = 65536;
        T_JUM8 = 131072;
        T_NT0 = 262144;
        T_NT1 = 524288;
        size = 24;
        mapName1 = null;
        mapName = string.Empty;
        versionMap = 1;
        vGo = new MyVector();
        MAP_NORMAL = 0;
        MAP_DAUTRUONG = 1;
        MAP_PB = 2;
        MAP_CHIENTRUONG = 3;
        locationStand = new mHashtable();
        itemMap = new mHashtable();
        totalTileLoad = 0;
        totalWater = new MyVector();
        totalTile = new int[4] { 120, 141, 143, 103 };
        sizeMiniMap = 2;
        colorMini = new int[2] { 5257738, 8807192 };
        imgTileMap = new Image[150];
        colorMiniMap = new Color[4][][];
        miniSize = 2;
        saveTileId = -1;
        at2Short = new short[160][];
        atBool = new bool[160];
        atInt = new int[160];
        atShort = new short[160];
        cj = true;
        ci = 1;
        at2Short[0] = new short[1] { 27 };
        at2Short[1] = new short[13]
        {
            2, 3, 27, 72, 91, 94, 105, 114, 125, 157,
            139, 113, 80
        };
        at2Short[2] = new short[2] { 6, 1 };
        at2Short[3] = new short[2] { 1, 4 };
        at2Short[4] = new short[2] { 3, 5 };
        at2Short[5] = new short[2] { 7, 4 };
        at2Short[6] = new short[4] { 7, 2, 20, 21 };
        at2Short[7] = new short[3] { 6, 5, 8 };
        at2Short[8] = new short[2] { 7, 9 };
        at2Short[9] = new short[2] { 8, 10 };
        at2Short[10] = new short[9] { 9, 11, 17, 22, 32, 38, 43, 48, 139 };
        at2Short[11] = new short[2] { 12, 10 };
        at2Short[12] = new short[2] { 11, 57 };
        at2Short[13] = new short[2] { 57, 14 };
        at2Short[14] = new short[2] { 13, 15 };
        at2Short[15] = new short[2] { 14, 16 };
        at2Short[16] = new short[2] { 15, 17 };
        at2Short[17] = new short[9] { 16, 18, 10, 22, 32, 38, 43, 48, 139 };
        at2Short[18] = new short[2] { 17, 19 };
        at2Short[19] = new short[2] { 18, 58 };
        at2Short[20] = new short[1] { 6 };
        at2Short[21] = new short[2] { 22, 6 };
        at2Short[22] = new short[9] { 23, 21, 10, 17, 32, 38, 43, 48, 139 };
        at2Short[23] = new short[3] { 22, 69, 25 };
        at2Short[24] = new short[2] { 59, 36 };
        at2Short[25] = new short[2] { 23, 26 };
        at2Short[26] = new short[2] { 27, 25 };
        at2Short[27] = new short[13]
        {
            26, 28, 1, 72, 91, 94, 105, 114, 125, 157,
            139, 113, 80
        };
        at2Short[28] = new short[2] { 27, 60 };
        at2Short[29] = new short[2] { 60, 30 };
        at2Short[30] = new short[2] { 29, 31 };
        at2Short[31] = new short[2] { 32, 30 };
        at2Short[32] = new short[9] { 31, 61, 10, 17, 22, 38, 43, 48, 139 };
        at2Short[33] = new short[2] { 61, 34 };
        at2Short[34] = new short[2] { 35, 33 };
        at2Short[35] = new short[2] { 34, 66 };
        at2Short[36] = new short[2] { 37, 24 };
        at2Short[37] = new short[1] { 36 };
        at2Short[38] = new short[9] { 67, 68, 10, 17, 22, 32, 43, 48, 139 };
        at2Short[39] = new short[3] { 72, 46, 40 };
        at2Short[40] = new short[3] { 39, 65, 41 };
        at2Short[41] = new short[3] { 42, 40, 43 };
        at2Short[42] = new short[2] { 62, 41 };
        at2Short[43] = new short[9] { 41, 44, 10, 17, 22, 32, 38, 48, 139 };
        at2Short[44] = new short[2] { 43, 45 };
        at2Short[45] = new short[2] { 44, 53 };
        at2Short[46] = new short[3] { 63, 39, 47 };
        at2Short[47] = new short[2] { 46, 48 };
        at2Short[48] = new short[9] { 47, 50, 10, 17, 22, 32, 38, 43, 139 };
        at2Short[49] = new short[2] { 50, 51 };
        at2Short[50] = new short[2] { 48, 49 };
        at2Short[51] = new short[2] { 52, 49 };
        at2Short[52] = new short[2] { 51, 64 };
        at2Short[53] = new short[2] { 54, 45 };
        at2Short[54] = new short[2] { 55, 53 };
        at2Short[55] = new short[1] { 54 };
        at2Short[56] = new short[1] { 72 };
        at2Short[57] = new short[2] { 12, 13 };
        at2Short[58] = new short[1] { 19 };
        at2Short[59] = new short[2] { 68, 24 };
        at2Short[60] = new short[2] { 28, 29 };
        at2Short[61] = new short[2] { 33, 32 };
        at2Short[62] = new short[1] { 42 };
        at2Short[63] = new short[1] { 46 };
        at2Short[64] = new short[1] { 52 };
        at2Short[65] = new short[1] { 40 };
        at2Short[66] = new short[2] { 67, 35 };
        at2Short[67] = new short[2] { 66, 38 };
        at2Short[68] = new short[2] { 59, 38 };
        at2Short[69] = new short[2] { 70, 23 };
        at2Short[70] = new short[2] { 69, 71 };
        at2Short[71] = new short[2] { 72, 70 };
        at2Short[72] = new short[13]
        {
            71, 39, 1, 27, 91, 94, 105, 114, 125, 157,
            139, 113, 80
        };
        at2Short[73] = new short[1] { 1 };
        at2Short[74] = new short[0];
        at2Short[75] = new short[0];
        at2Short[76] = new short[0];
        at2Short[77] = new short[0];
        at2Short[78] = new short[0];
        at2Short[79] = new short[0];
        at2Short[80] = new short[3] { 81, 82, 83 };
        at2Short[81] = new short[2] { 80, 84 };
        at2Short[82] = new short[2] { 80, 85 };
        at2Short[83] = new short[2] { 80, 86 };
        at2Short[84] = new short[2] { 81, 87 };
        at2Short[85] = new short[2] { 82, 88 };
        at2Short[86] = new short[2] { 83, 89 };
        at2Short[87] = new short[2] { 84, 90 };
        at2Short[88] = new short[2] { 85, 90 };
        at2Short[89] = new short[2] { 86, 90 };
        at2Short[90] = new short[0];
        at2Short[91] = new short[1] { 92 };
        at2Short[92] = new short[2] { 91, 93 };
        at2Short[93] = new short[1] { 92 };
        at2Short[94] = new short[1] { 95 };
        at2Short[95] = new short[2] { 94, 96 };
        at2Short[96] = new short[2] { 95, 97 };
        at2Short[97] = new short[1] { 96 };
        at2Short[98] = new short[1] { 99 };
        at2Short[99] = new short[4] { 98, 101, 100, 102 };
        at2Short[100] = new short[2] { 99, 103 };
        at2Short[101] = new short[2] { 99, 103 };
        at2Short[102] = new short[2] { 99, 103 };
        at2Short[103] = new short[4] { 101, 102, 104, 100 };
        at2Short[104] = new short[1] { 103 };
        at2Short[105] = new short[3] { 107, 106, 108 };
        at2Short[106] = new short[2] { 105, 109 };
        at2Short[107] = new short[2] { 105, 109 };
        at2Short[108] = new short[2] { 105, 109 };
        at2Short[109] = new short[3] { 106, 107, 108 };
        at2Short[110] = new short[0];
        at2Short[111] = new short[0];
        at2Short[112] = new short[1] { 113 };
        at2Short[113] = new short[1] { 112 };
        at2Short[114] = new short[1] { 115 };
        at2Short[115] = new short[2] { 114, 116 };
        at2Short[116] = new short[1] { 115 };
        at2Short[117] = new short[0];
        at2Short[118] = new short[0];
        at2Short[119] = new short[0];
        at2Short[120] = new short[0];
        at2Short[121] = new short[0];
        at2Short[122] = new short[0];
        at2Short[123] = new short[0];
        at2Short[124] = new short[0];
        at2Short[125] = new short[1] { 126 };
        at2Short[126] = new short[2] { 125, 127 };
        at2Short[127] = new short[2] { 126, 128 };
        at2Short[128] = new short[1] { 127 };
        at2Short[129] = new short[0];
        at2Short[130] = new short[0];
        at2Short[131] = new short[0];
        at2Short[132] = new short[0];
        at2Short[133] = new short[0];
        at2Short[134] = new short[1] { 138 };
        at2Short[135] = new short[1] { 138 };
        at2Short[136] = new short[1] { 138 };
        at2Short[137] = new short[1] { 138 };
        at2Short[138] = new short[4] { 134, 135, 136, 137 };
        at2Short[139] = new short[1] { 140 };
        at2Short[140] = new short[2] { 139, 141 };
        at2Short[141] = new short[2] { 140, 142 };
        at2Short[142] = new short[2] { 141, 143 };
        at2Short[143] = new short[2] { 142, 144 };
        at2Short[144] = new short[2] { 143, 145 };
        at2Short[145] = new short[2] { 144, 146 };
        at2Short[146] = new short[2] { 145, 147 };
        at2Short[147] = new short[2] { 146, 148 };
        at2Short[148] = new short[1] { 147 };
        at2Short[149] = new short[0];
        at2Short[150] = new short[0];
        at2Short[151] = new short[0];
        at2Short[152] = new short[0];
        at2Short[153] = new short[0];
        at2Short[154] = new short[0];
        at2Short[155] = new short[0];
        at2Short[156] = new short[0];
        at2Short[157] = new short[2] { 158, 159 };
        at2Short[158] = new short[2] { 157, 159 };
        at2Short[159] = new short[2] { 158, 157 };

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_TileMap;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_TileMap = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public class PosWater
	{
		public int x = -1;

		public int y = -1;
	}
    public static ref int T_EMPTY => ref _S.T_EMPTY;
    public static ref int T_TOP => ref _S.T_TOP;
    public static ref int T_LEFT => ref _S.T_LEFT;
    public static ref int T_RIGHT => ref _S.T_RIGHT;
    public static ref int T_TREE => ref _S.T_TREE;
    public static ref int T_WATERFALL => ref _S.T_WATERFALL;
    public static ref int T_WATERFLOW => ref _S.T_WATERFLOW;
    public static ref int T_TOPFALL => ref _S.T_TOPFALL;
    public static ref int T_OUTSIDE => ref _S.T_OUTSIDE;
    public static ref int T_DOWN1PIXEL => ref _S.T_DOWN1PIXEL;
    public static ref int T_BRIDGE => ref _S.T_BRIDGE;
    public static ref int T_UNDERWATER => ref _S.T_UNDERWATER;
    public static ref int T_SOLIDGROUND => ref _S.T_SOLIDGROUND;
    public static ref int T_BOTTOM => ref _S.T_BOTTOM;
    public static ref int T_DIE => ref _S.T_DIE;
    public static ref int T_HEBI => ref _S.T_HEBI;
    public static ref int T_BANG => ref _S.T_BANG;
    public static ref int T_JUM8 => ref _S.T_JUM8;
    public static ref int T_NT0 => ref _S.T_NT0;
    public static ref int T_NT1 => ref _S.T_NT1;
    public static ref int tmw => ref _S.tmw;
    public static ref int tmh => ref _S.tmh;
    public static ref int pxw => ref _S.pxw;
    public static ref int pxh => ref _S.pxh;
    public static ref int tileID => ref _S.tileID;
    public static ref char[] maps => ref _S.maps;
    public static ref int[] types => ref _S.types;
    public static ref Image imgTileSmall => ref _S.imgTileSmall;
    public static ref Image imgMiniMap => ref _S.imgMiniMap;
    public static ref Image imgWaterfall => ref _S.imgWaterfall;
    public static ref Image imgTopWaterfall => ref _S.imgTopWaterfall;
    public static ref Image imgWaterflow => ref _S.imgWaterflow;
    public static ref Image imgLeaf => ref _S.imgLeaf;
    public static ref Image imgflowRiver => ref _S.imgflowRiver;
    public static ref sbyte size => ref _S.size;
    private static ref int bx => ref _S.bx;
    private static ref int dbx => ref _S.dbx;
    private static ref int fx => ref _S.fx;
    private static ref int dfx => ref _S.dfx;
    public static ref string[] instruction => ref _S.instruction;
    public static ref int[] iX => ref _S.iX;
    public static ref int[] iY => ref _S.iY;
    public static ref int[] iW => ref _S.iW;
    public static ref int iCount => ref _S.iCount;
    public static ref string mapName1 => ref _S.mapName1;
    public static ref string mapName => ref _S.mapName;
    public static ref sbyte versionMap => ref _S.versionMap;
    public static ref sbyte zoneID => ref _S.zoneID;
    public static ref sbyte bgID => ref _S.bgID;
    public static ref sbyte typeMap => ref _S.typeMap;
    public static ref short mapID => ref _S.mapID;
    public static ref short oldMapID => ref _S.oldMapID;
    public static ref int cmtoYmini => ref _S.cmtoYmini;
    public static ref int cmyMini => ref _S.cmyMini;
    public static ref int cmdyMini => ref _S.cmdyMini;
    public static ref int cmvyMini => ref _S.cmvyMini;
    public static ref int cmtoXMini => ref _S.cmtoXMini;
    public static ref int cmxMini => ref _S.cmxMini;
    public static ref int cmdxMini => ref _S.cmdxMini;
    public static ref int cmvxMini => ref _S.cmvxMini;
    public static ref int wMiniMap => ref _S.wMiniMap;
    public static ref int hMiniMap => ref _S.hMiniMap;
    public static ref int posMiniMapX => ref _S.posMiniMapX;
    public static ref int posMiniMapY => ref _S.posMiniMapY;
    public static ref long timeTranMini => ref _S.timeTranMini;
    public static ref MyVector vGo => ref _S.vGo;
    public static ref string[] mapNames => ref _S.mapNames;
    public static ref sbyte MAP_NORMAL => ref _S.MAP_NORMAL;
    public static ref sbyte MAP_DAUTRUONG => ref _S.MAP_DAUTRUONG;
    public static ref sbyte MAP_PB => ref _S.MAP_PB;
    public static ref sbyte MAP_CHIENTRUONG => ref _S.MAP_CHIENTRUONG;
    public static ref mHashtable locationStand => ref _S.locationStand;
    public static ref mHashtable itemMap => ref _S.itemMap;
    private static ref int defaultSolidTile => ref _S.defaultSolidTile;
    public static ref int totalTileLoad => ref _S.totalTileLoad;
    public static ref MyVector totalWater => ref _S.totalWater;
    public static ref int[] totalTile => ref _S.totalTile;
    public static ref int sizeMiniMap => ref _S.sizeMiniMap;
    public static ref int gssx => ref _S.gssx;
    public static ref int gssxe => ref _S.gssxe;
    public static ref int gssy => ref _S.gssy;
    public static ref int gssye => ref _S.gssye;
    public static ref int countx => ref _S.countx;
    public static ref int county => ref _S.county;
    private static ref int[] colorMini => ref _S.colorMini;
    public static ref Image[] imgTileMap => ref _S.imgTileMap;
    public static ref Color[][][] colorMiniMap => ref _S.colorMiniMap;
    public static ref Color[] blackAr => ref _S.blackAr;
    public static ref int miniSize => ref _S.miniSize;
    public static ref int saveTileId => ref _S.saveTileId;
    public static ref bool isStopping => ref _S.isStopping;
    public static ref float volume => ref _S.volume;
    public static ref short[][] at2Short => ref _S.at2Short;
    private static ref bool[] atBool => ref _S.atBool;
    private static ref int[] atInt => ref _S.atInt;
    private static ref short[] atShort => ref _S.atShort;
    public static ref bool cj => ref _S.cj;
    public static ref int ci => ref _S.ci;
    public static ref bool IsDangGoMap => ref _S.IsDangGoMap;
    public static ref int MapMod => ref _S.MapMod;
    public static ref int Time => ref _S.Time;
    public static ref bool isLockMap => ref _S.isLockMap;
    public static ref object objLockMap => ref _S.objLockMap;

       

	public static void setPosMiniMap(int x, int y, int w, int h)
	{
		wMiniMap = w;
		hMiniMap = h;
		posMiniMapX = x;
		posMiniMapY = y;
	}

	public static void updateMiniMap()
	{
		cmtoXMini = Char.getMyChar().cx / 12;
		cmtoYmini = Char.getMyChar().cy / 12;
		if (cmtoXMini > tmw * sizeMiniMap - wMiniMap / 2)
		{
			cmtoXMini = tmw * sizeMiniMap - wMiniMap;
		}
		else if (cmtoXMini < wMiniMap / 2)
		{
			cmtoXMini = 0;
		}
		else
		{
			cmtoXMini -= wMiniMap / 2;
		}
		if (cmtoYmini < hMiniMap / 2)
		{
			cmtoYmini = 0;
		}
		else
		{
			cmtoYmini -= hMiniMap / 2;
		}
		if (cmtoYmini > tmh * sizeMiniMap - hMiniMap)
		{
			cmtoYmini = tmh * sizeMiniMap - hMiniMap;
		}
	}

	public static void updateCmMiniMap()
	{
		if (tmw * sizeMiniMap >= wMiniMap || tmh * sizeMiniMap >= hMiniMap)
		{
			if (cmyMini != cmtoYmini)
			{
				cmvyMini = cmtoYmini - cmyMini << 2;
				cmdyMini += cmvyMini;
				cmyMini += cmdyMini >> 4;
				cmdyMini &= 15;
			}
			if (cmxMini != cmtoXMini)
			{
				cmvxMini = cmtoXMini - cmxMini << 2;
				cmdxMini += cmvxMini;
				cmxMini += cmdxMini >> 4;
				cmdxMini &= 15;
			}
		}
	}

	public static void freeTilemap()
	{
	}

	public static void loadTileImage()
	{
		if (imgWaterfall == null)
		{
			imgWaterfall = GameCanvas.loadImage("/t/wtf");
		}
		if (imgTopWaterfall == null)
		{
			imgTopWaterfall = GameCanvas.loadImage("/t/twtf");
		}
		if (imgWaterflow == null)
		{
			imgWaterflow = GameCanvas.loadImage("/t/wts");
		}
		if (imgflowRiver == null)
		{
			imgflowRiver = GameCanvas.loadImage("/t/wts1");
		}
	}

	public static void resetDataImg()
	{
		InvalidateStaticTileCacheIfActiveTab();
		if (imgTileMap != null)
		{
			mGraphics.cachedTextures.Clear();
			for (int i = 0; i < imgTileMap.Length; i++)
			{
				if (imgTileMap[i] != null)
				{
					imgTileMap[i].texture = null;
					imgTileMap[i] = null;
				}
			}
			Resources.UnloadUnusedAssets();
			GC.Collect();
		}
		else
		{
			imgTileMap = new Image[150];
		}
	}

	public static void loadTileUse(int id)
	{
		if (id >= 0 && imgTileMap[id] == null)
		{
			if (mGraphics.zoomLevel == 1)
			{
				imgTileMap[id] = GameCanvas.loadImage("/t/tile" + tileID + "/" + id);
			}
			else
			{
				imgTileMap[id] = GameCanvas.loadImage("/t/tile" + tileID + "/" + (id + 1));
			}
			totalTileLoad++;
		}
	}

	public static void setPosWater()
	{
		totalWater = new MyVector();
		for (int i = 0; i < tmw; i++)
		{
			for (int j = 0; j < tmh; j++)
			{
				int num = maps[j * tmw + i] - 1;
				if ((tileTypeAt(i, j) & T_OUTSIDE) != T_OUTSIDE && (tileTypeAt(i, j) & T_WATERFALL) == T_WATERFALL)
				{
					putPosIntoVector(i * size, j * size);
				}
			}
		}
	}

	public static bool getPosVsMainChar()
	{
		for (int i = 0; i < totalWater.size(); i++)
		{
			PosWater posWater = (PosWater)totalWater.elementAt(i);
			int num = posWater.x - GameCanvas.w;
			int num2 = posWater.x + GameCanvas.w;
			int num3 = posWater.y - GameCanvas.h;
			int num4 = posWater.y + GameCanvas.h;
			if (Char.getMyChar().cx >= num && Char.getMyChar().cx <= num2 && Char.getMyChar().cy >= num3 && Char.getMyChar().cy <= num4 && posWater.x <= GameScr.cmx + GameCanvas.w && posWater.x >= GameScr.cmx && posWater.y >= GameScr.cmy && posWater.y <= GameScr.cmy + GameCanvas.h)
			{
				return true;
			}
		}
		return false;
	}

	public static void putPosIntoVector(int x, int y)
	{
		PosWater posWater = new PosWater();
		posWater.x = x;
		posWater.y = y;
		totalWater.addElement(posWater);
	}

	public static bool isStand(int index)
	{
		if (locationStand != null)
		{
			return locationStand.get(index + string.Empty) != null;
		}
		return false;
	}

	public static void loadMap(int tileId)
	{
		InvalidateStaticTileCacheIfActiveTab();
		totalTileLoad = 0;
		resetDataImg();
		pxh = tmh * size;
		pxw = tmw * size;
		try
		{
			for (int i = 0; i < tmw * tmh; i++)
			{
				if (isStand(i))
				{
					types[i] |= T_TOP;
				}
				loadTileUse(maps[i] - 1);
				if (tileId == 5)
				{
					if (maps[i] == '\u0006' || maps[i] == '\a' || maps[i] == '\b' || maps[i] == '$' || maps[i] == '2' || maps[i] == '3' || maps[i] == '7' || maps[i] == '8' || maps[i] == '9' || maps[i] == ':' || maps[i] == ';' || maps[i] == 'D' || maps[i] == 'F' || maps[i] == 'M' || maps[i] == 'I' || maps[i] == 'J' || maps[i] == 'K' || maps[i] == 'N' || maps[i] == 'u' || maps[i] == 'v' || maps[i] == '\u0082')
					{
						types[i] |= T_TOP;
					}
					if (maps[i] == '\u0006' || maps[i] == 'u')
					{
						types[i] |= T_LEFT;
					}
					if (maps[i] == '\v' || maps[i] == '\n')
					{
						types[i] |= T_WATERFALL;
					}
					if (maps[i] == '\f' || maps[i] == '\r')
					{
						types[i] |= T_WATERFLOW;
					}
					if (maps[i] == '\a' || maps[i] == 'u')
					{
						types[i] |= T_RIGHT;
					}
				}
				if (tileId == 4)
				{
					if (maps[i] == '\u0001' || maps[i] == '\u0002' || maps[i] == '\u0003' || maps[i] == '\u0004' || maps[i] == '\u0005' || maps[i] == '\u0006' || maps[i] == '\t' || maps[i] == '\n' || maps[i] == 'O' || maps[i] == 'P' || maps[i] == '\r' || maps[i] == '\u000e' || maps[i] == '+' || maps[i] == ',' || maps[i] == '-' || maps[i] == '2')
					{
						types[i] |= T_TOP;
					}
					if (maps[i] == '\t' || maps[i] == '\v')
					{
						types[i] |= T_LEFT;
					}
					if (maps[i] == '\n' || maps[i] == '\f')
					{
						types[i] |= T_RIGHT;
					}
					if (maps[i] == '\r' || maps[i] == '\u000e')
					{
						types[i] |= T_BRIDGE;
					}
					if (maps[i] == 'L' || maps[i] == 'M')
					{
						types[i] |= T_WATERFLOW;
						if (maps[i] == 'N')
						{
							types[i] |= T_SOLIDGROUND;
						}
					}
				}
				if (tileId == 1)
				{
					if (maps[i] == '\u0016')
					{
						defaultSolidTile = maps[i] - 1;
					}
					if (maps[i] == '\u0001' || maps[i] == '\u0002' || maps[i] == '\u0003' || maps[i] == '\u0004' || maps[i] == '\u0005' || maps[i] == '\u0006' || maps[i] == '\a' || maps[i] == '$' || maps[i] == '%' || maps[i] == '6' || maps[i] == '[' || maps[i] == '\\' || maps[i] == ']' || maps[i] == '^' || maps[i] == 'I' || maps[i] == 'J' || maps[i] == 'a' || maps[i] == 'b' || maps[i] == 't' || maps[i] == 'u' || maps[i] == 'v' || maps[i] == 'x' || maps[i] == '=')
					{
						types[i] |= T_TOP;
					}
					if (maps[i] == '\u0002' || maps[i] == '\u0003' || maps[i] == '\u0004' || maps[i] == '\u0005' || maps[i] == '\u0006' || maps[i] == '\u0014' || maps[i] == '\u0015' || maps[i] == '\u0016' || maps[i] == '\u0017' || maps[i] == '$' || maps[i] == '%' || maps[i] == '&' || maps[i] == '\'' || maps[i] == '=')
					{
						types[i] |= T_SOLIDGROUND;
					}
					if (maps[i] == '\b' || maps[i] == '\t' || maps[i] == '\n' || maps[i] == '\f' || maps[i] == '\r' || maps[i] == '\u000e' || maps[i] == '\u001e')
					{
						types[i] |= T_TREE;
					}
					if (maps[i] == '\u0011')
					{
						types[i] |= T_WATERFALL;
					}
					if (maps[i] == '\u0012')
					{
						types[i] |= T_TOPFALL;
					}
					if (maps[i] == '%' || maps[i] == '&' || maps[i] == '=')
					{
						types[i] |= T_LEFT;
					}
					if (maps[i] == '$' || maps[i] == '\'' || maps[i] == '=')
					{
						types[i] |= T_RIGHT;
					}
					if (maps[i] == '\u0013')
					{
						types[i] |= T_WATERFLOW;
						if ((types[i - tmw] & T_SOLIDGROUND) == T_SOLIDGROUND)
						{
							types[i] |= T_SOLIDGROUND;
						}
					}
					if (maps[i] == '#')
					{
						types[i] |= T_UNDERWATER;
					}
					if (maps[i] == '\a')
					{
						types[i] |= T_BRIDGE;
					}
					if (maps[i] == ' ' || maps[i] == '!' || maps[i] == '"')
					{
						types[i] |= T_OUTSIDE;
					}
				}
				if (tileId == 2)
				{
					if (maps[i] == '\u0016' || maps[i] == 'g' || maps[i] == 'o')
					{
						defaultSolidTile = maps[i] - 1;
					}
					if (maps[i] == '\u0001' || maps[i] == '\u0002' || maps[i] == '\u0003' || maps[i] == '\u0004' || maps[i] == '\u0005' || maps[i] == '\u0006' || maps[i] == '\a' || maps[i] == '$' || maps[i] == '%' || maps[i] == '6' || maps[i] == '=' || maps[i] == 'I' || maps[i] == 'L' || maps[i] == 'M' || maps[i] == 'N' || maps[i] == 'O' || maps[i] == 'R' || maps[i] == 'S' || maps[i] == 'b' || maps[i] == 'c' || maps[i] == 'd' || maps[i] == 'f' || maps[i] == 'g' || maps[i] == 'l' || maps[i] == 'm' || maps[i] == 'n' || maps[i] == 'p' || maps[i] == 'q' || maps[i] == 't' || maps[i] == 'u' || maps[i] == '}' || maps[i] == '~' || maps[i] == '\u007f' || maps[i] == '\u0081' || maps[i] == '\u0082')
					{
						types[i] |= T_TOP;
					}
					if (maps[i] == '\u0001' || maps[i] == '\u0003' || maps[i] == '\u0004' || maps[i] == '\u0005' || maps[i] == '\u0006' || maps[i] == '\u0014' || maps[i] == '\u0015' || maps[i] == '\u0016' || maps[i] == '\u0017' || maps[i] == '$' || maps[i] == '%' || maps[i] == '&' || maps[i] == '\'' || maps[i] == '7' || maps[i] == 'm' || maps[i] == 'o' || maps[i] == 'p' || maps[i] == 'q' || maps[i] == 'r' || maps[i] == 's' || maps[i] == 't' || maps[i] == '\u007f' || maps[i] == '\u0081' || maps[i] == '\u0082')
					{
						types[i] |= T_SOLIDGROUND;
					}
					if (maps[i] == '\b' || maps[i] == '\t' || maps[i] == '\n' || maps[i] == '\f' || maps[i] == '\r' || maps[i] == '\u000e' || maps[i] == '\u001e' || maps[i] == '\u0087')
					{
						types[i] |= T_TREE;
					}
					if (maps[i] == '\u0011')
					{
						types[i] |= T_WATERFALL;
					}
					if (maps[i] == '\u0012')
					{
						types[i] |= T_TOPFALL;
					}
					if (maps[i] == '=' || maps[i] == '%' || maps[i] == '&' || maps[i] == '\u007f' || maps[i] == '\u0082' || maps[i] == '\u0083')
					{
						types[i] |= T_LEFT;
					}
					if (maps[i] == '=' || maps[i] == '$' || maps[i] == '\'' || maps[i] == '\u007f' || maps[i] == '\u0081' || maps[i] == '\u0084')
					{
						types[i] |= T_RIGHT;
					}
					if (maps[i] == '\u0013')
					{
						types[i] |= T_WATERFLOW;
						if ((types[i - tmw] & T_SOLIDGROUND) == T_SOLIDGROUND)
						{
							types[i] |= T_SOLIDGROUND;
						}
					}
					if (maps[i] == '\u0086')
					{
						types[i] |= T_WATERFLOW;
						if ((types[i - tmw] & T_SOLIDGROUND) == T_SOLIDGROUND)
						{
							types[i] |= T_SOLIDGROUND;
						}
					}
					if (maps[i] == '#')
					{
						types[i] |= T_UNDERWATER;
					}
					if (maps[i] == '\a')
					{
						types[i] |= T_BRIDGE;
					}
					if (maps[i] == ' ' || maps[i] == '!' || maps[i] == '"')
					{
						types[i] |= T_OUTSIDE;
					}
					if (maps[i] == '=' || maps[i] == '\u007f')
					{
						types[i] |= T_BOTTOM;
					}
				}
				if (tileId != 3)
				{
					continue;
				}
				if (maps[i] == '\f' || maps[i] == '3' || maps[i] == 'X' || maps[i] == 't' || maps[i] == '\u0080')
				{
					defaultSolidTile = maps[i] - 1;
				}
				if (maps[i] == 'm' || maps[i] == 'n')
				{
					defaultSolidTile = maps[i];
				}
				if (maps[i] == '\u0001' || maps[i] == '\u0002' || maps[i] == '\u0003' || maps[i] == '\u0004' || maps[i] == '\u0005' || maps[i] == '\u0006' || maps[i] == '\a' || maps[i] == '\v' || maps[i] == '\u000e' || maps[i] == '\u0011' || maps[i] == '+' || maps[i] == '3' || maps[i] == '?' || maps[i] == 'A' || maps[i] == 'C' || maps[i] == 'D' || maps[i] == 'G' || maps[i] == 'H' || maps[i] == 'S' || maps[i] == 'T' || maps[i] == 'U' || maps[i] == 'W' || maps[i] == '[' || maps[i] == '^' || maps[i] == 'a' || maps[i] == 'b' || maps[i] == 'j' || maps[i] == 'k' || maps[i] == 'o' || maps[i] == 'q' || maps[i] == 'u' || maps[i] == 'v' || maps[i] == 'w' || maps[i] == '}' || maps[i] == '~' || maps[i] == '\u0081' || maps[i] == '\u0082' || maps[i] == '\u0083' || maps[i] == '\u0085' || maps[i] == '\u0088' || maps[i] == '\u008a' || maps[i] == '\u008b' || maps[i] == '\u008e')
				{
					types[i] |= T_TOP;
				}
				if (maps[i] == '|' || maps[i] == 't' || maps[i] == '{' || maps[i] == ',' || maps[i] == '\f' || maps[i] == '\u000f' || maps[i] == '\u0010' || maps[i] == '-' || maps[i] == '\n' || maps[i] == '\t')
				{
					types[i] |= T_SOLIDGROUND;
				}
				if (maps[i] == '\u0017')
				{
					types[i] |= T_WATERFALL;
				}
				if (maps[i] == '\u0018')
				{
					types[i] |= T_TOPFALL;
				}
				if (maps[i] == '\u0006' || maps[i] == '\u000f' || maps[i] == '3' || maps[i] == '_' || maps[i] == 'a' || maps[i] == 'j' || maps[i] == 'o' || maps[i] == '{' || maps[i] == '}' || maps[i] == '\u008a' || maps[i] == '\u008c')
				{
					types[i] |= T_LEFT;
				}
				if (maps[i] == '\a' || maps[i] == '\u0010' || maps[i] == '3' || maps[i] == '`' || maps[i] == 'b' || maps[i] == 'k' || maps[i] == 'o' || maps[i] == '|' || maps[i] == '~' || maps[i] == '\u008b' || maps[i] == '\u008d')
				{
					types[i] |= T_RIGHT;
				}
				if (maps[i] == '\u0019')
				{
					types[i] |= T_WATERFLOW;
					if ((types[i - tmw] & T_SOLIDGROUND) == T_SOLIDGROUND)
					{
						types[i] |= T_SOLIDGROUND;
					}
				}
				if (maps[i] == '"')
				{
					types[i] |= T_UNDERWATER;
				}
				if (maps[i] == '\u0011')
				{
					types[i] |= T_BRIDGE;
				}
				if (maps[i] == '!' || maps[i] == 'g' || maps[i] == 'h' || maps[i] == 'i' || maps[i] == '\u001a' || maps[i] == '!')
				{
					types[i] |= T_OUTSIDE;
				}
				if (maps[i] == '3' || maps[i] == 'o' || maps[i] == 'D')
				{
					types[i] |= T_BOTTOM;
				}
				if (maps[i] == 'R' || maps[i] == 'n' || maps[i] == '\u008f')
				{
					types[i] |= T_DIE;
				}
				if (maps[i] == 'q')
				{
					types[i] |= T_BANG;
				}
				if (maps[i] == '\u008e')
				{
					types[i] |= T_HEBI;
				}
				if (maps[i] == '(' || maps[i] == ')')
				{
					types[i] |= T_JUM8;
				}
				if (maps[i] == 'n')
				{
					types[i] |= T_NT0;
				}
				if (maps[i] == '\u008f')
				{
					types[i] |= T_NT1;
				}
			}
			if (imgMiniMap != null)
			{
				imgMiniMap.texture = null;
				imgMiniMap = null;
				Resources.UnloadUnusedAssets();
				GC.Collect();
			}
			loadMiniMap();
			if (!GameCanvas.lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
			{
				if (mapID == 0 || mapID <= 4 || (mapID >= 16 && mapID <= 18) || (mapID >= 24 && mapID <= 27) || mapID == 22 || mapID == 33 || mapID == 34 || mapID == 38 || mapID == 57 || mapID == 58 || mapID == 60 || mapID == 68 || (mapID >= 70 && mapID <= 75) || mapID == 81)
				{
					 Effect2.vAnimateEffect.addElement(new AnimateEffect(1, isStart: true, 10, 200));
				}
				if ((mapID >= 39 && mapID <= 44) || (mapID >= 46 && mapID <= 48) || mapID == 56 || (mapID >= 62 && mapID <= 65))
				{
					 Effect2.vAnimateEffect.addElement(new AnimateEffect(3, isStart: true, Res.random(150, 200), 200));
				}
			}
			setPosWater();
		}
		catch (Exception ex)
		{
			Out.println("Error Load Map>>>>>>>>>>>>>>>>>>>>>.");
			Debug.Log(ex.Message + ex.StackTrace);
			GameMidlet.instance.exit();
		}
	}

	public static void loadColorMiniMap(int tileId)
	{
		if (colorMiniMap[tileId - 1] == null)
		{
			Image[] array = new Image[totalTile[tileId - 1]];
			colorMiniMap[tileId - 1] = new Color[totalTile[tileId - 1]][];
			for (int i = 0; i < totalTile[tileId - 1]; i++)
			{
				array[i] = GameCanvas.loadImage("/t/mini" + tileId + "/" + (i + 1));
				colorMiniMap[tileId - 1][i] = array[i].texture.GetPixels();
				array[i].texture = null;
				array[i] = null;
			}
			Resources.UnloadUnusedAssets();
			GC.Collect();
		}
	}

	public static void loadMiniMap()
	{
		loadColorMiniMap(tileID);
		imgMiniMap = Image.createImage(tmw * sizeMiniMap * mGraphics.zoomLevel, tmh * sizeMiniMap * mGraphics.zoomLevel);
		for (int i = 0; i < tmw; i++)
		{
			for (int j = 0; j < tmh; j++)
			{
				int num = maps[j * tmw + i] - 1;
				if (num != -1 && num < colorMiniMap[tileID - 1].Length && num >= 0)
				{
					imgMiniMap.texture.SetPixels(i * sizeMiniMap * mGraphics.zoomLevel, (tmh - 1 - j) * sizeMiniMap * mGraphics.zoomLevel, sizeMiniMap * mGraphics.zoomLevel, sizeMiniMap * mGraphics.zoomLevel, colorMiniMap[tileID - 1][num]);
				}
				else
				{
					imgMiniMap.texture.SetPixels(i * sizeMiniMap * mGraphics.zoomLevel, (tmh - 1 - j) * sizeMiniMap * mGraphics.zoomLevel, sizeMiniMap * mGraphics.zoomLevel, sizeMiniMap * mGraphics.zoomLevel, blackAr);
				}
			}
		}
		imgMiniMap.texture.Apply();
	}

	public static void paintTilemapLOW(mGraphics g)
	{
		for (int i = GameScr.gssx; i < GameScr.gssxe; i++)
		{
			for (int j = GameScr.gssy; j < GameScr.gssye; j++)
			{
				int num = maps[j * tmw + i] - 1;
				if (num != -1)
				{
					g.drawImage(imgTileMap[num], i * size, j * size, 0);
				}
				if ((tileTypeAt(i, j) & T_WATERFALL) == T_WATERFALL)
				{
					g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
				}
				else if ((tileTypeAt(i, j) & T_WATERFLOW) == T_WATERFLOW)
				{
					if ((tileTypeAt(i, j - 1) & T_WATERFALL) == T_WATERFALL)
					{
						g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
					}
					else if ((tileTypeAt(i, j - 1) & T_SOLIDGROUND) == T_SOLIDGROUND)
					{
						g.drawImage(imgTileMap[21], i * size, j * size, 0);
					}
					g.drawRegion(imgWaterflow, 0, (GameCanvas.gameTick % 8 >> 2) * 24, 24, 24, 0, i * size, j * size, 0);
				}
				if ((tileTypeAt(i, j) & T_UNDERWATER) == T_UNDERWATER)
				{
					if ((tileTypeAt(i, j - 1) & T_WATERFALL) == T_WATERFALL)
					{
						g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
					}
					else if ((tileTypeAt(i, j - 1) & T_SOLIDGROUND) == T_SOLIDGROUND)
					{
						g.drawImage(imgTileMap[21], i * size, j * size, 0);
					}
					g.drawImage(imgTileMap[maps[j * tmw + i] - 1], i * size, j * size, 0);
				}
			}
		}
	}

    private static readonly short[] KHA_DI_MAPS = new short[10] { 1, 27, 72, 10, 17, 22, 32, 38, 43, 48 };
}
