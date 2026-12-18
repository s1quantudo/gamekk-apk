using Functions.Auto;
using System;
using System.Collections;

public partial class Char : MainObject
{
	public bool isPantEffclonechar;

	public short[] idpartThoitrang = new short[4] { -1, -1, -1, -1 };

	public bool isHuman;

	public bool isNhanban;

	public bool isCaptcha;

	private int tickEffWolf;

	private int timeBocdau;

	public long lastUpdateTime;

	public const sbyte A_STAND = 1;

	public const sbyte A_RUN = 2;

	public const sbyte A_JUMP = 3;

	public const sbyte A_FALL = 4;

	public const sbyte A_DEADFLY = 5;

	public const sbyte A_NOTHING = 6;

	public const sbyte A_ATTK = 7;

	public const sbyte A_INJURE = 8;

	public const sbyte A_AUTOJUMP = 9;

	public const sbyte A_WATERRUN = 10;

	public const sbyte A_WATERDOWN = 11;

	public const sbyte SKILL_STAND = 12;

	public const sbyte SKILL_FALL = 13;

	public const sbyte A_DEAD = 14;

	public const sbyte A_HIDE = 15;

	public ChatPopup chatPopup;

	public long cEXP;

	public long cExpDown;

	public long cExpR;

	public int lcx;

	public int lcy;

	public int cx = 24;

	public int cy = 24;

	public int cvx;

	public int cvy;

	public int cp1;

	public int cp2;

	public int cp3;

	public int statusMe = 5;

	public int cdir = 1;

	public int charID;

	public int cgender;

	public int ctaskId;

	public int cBonusSpeed;

	public int cspeed;

	public int ccurrentAttack;

	public int cdame;

	public int cdameDown;

	public int clevel;

	public int cMP;

	public int cMaxMP;

	public int cHP;

	public int cHpNew;

	public int cMaxHP;

	public int cMaxEXP;

	public int HPShow;

	public int xReload;

	public int yReload;

	public int cyStartFall;

	public int saveStatus;

	public int eff5BuffHp;

	public int eff5BuffMp;

	public int autoUpHp;

	public int pPoint;

	public int sPoint;

	public int pointUydanh;

	public int pointNon;

	public int pointVukhi;

	public int pointAo;

	public int pointLien;

	public int pointGangtay;

	public int pointNhan;

	public int pointQuan;

	public int pointNgocboi;

	public int pointGiay;

	public int pointPhu;

	public int pointTinhTu;

	public int countFinishDay;

	public int countLoopBoos;

	public int limitTiemnangso;

	public int limitKynangso;

	public int limitPhongLoi;

	public int limitBangHoa;

	public int countPB;

	public int[] potential = new int[4];

	public int bijuuPoint;

	public int bijuuSkillPoint;

	public int[] bijuupotential = new int[4];

	public MyVector vSkillBijuu = new MyVector();

	public string cName;

	public int cw = 22;

	public int ch = 32;

	public int chw = 11;

	public int chh = 16;

	public bool canJumpHigh = true;

	public bool cmtoChar;

	public bool me;

	public bool cchistlast;

	public bool isAttack;

	public bool isAttFly;

	public int cf;

	public int tick;

	public static bool fallAttack;

	public bool isJump;

	public bool autoFall;

	public bool isMoto;

	public bool isWolf;

	public bool isMotoBehind;

	public bool isBocdau;

	public bool isNewMount;

	public long xu;

	public long xuInBox;

	public long yen;

	public int gold_lock;

	public long luong;

	public long coin;

	public long coinGKK;

	public long tongnap;

	public bool isAdmin;

	public bool canMintGkk;

	public bool adminPinRequired;

	public bool adminPinUnlocked;

	public NClass nClass;

	public MyVector vSkill = new MyVector();

	public MyVector vSkillFight = new MyVector();

	public MyVector vEff = new MyVector();

	public MyVector vDomsang = new MyVector();

	public Skill myskill;

	public Task taskMaint;

	public bool paintName = true;

	public Item[] arrItemBag;

	public Item[] arrItemBox;

	public Item[] arrItemBody;

	public Item[] arrItemMounts = new Item[5];

	public Item[] arrItemViThu = new Item[5];

	public sbyte[] mountsPoint = new sbyte[10];

	public Item[] arrItemBijuu = new Item[5];

	public short cResFire;

	public short cResIce;

	public short cResWind;

	public short cMiss;

	public short cExactly;

	public short cFatal;

	public sbyte cPk;

	public sbyte cTypePk;

	public short cReactDame;

	public short sysUp;

	public short sysDown;

	public int skillTemplateId;

	public Mob mobFocus;

	public Mob mobMe;

	public Mob mobVithu;

	public Npc npcFocus;

	public Char charFocus;

	public ItemMap itemFocus;

	public MyVector focus = new MyVector();

	public Mob[] attMobs;

	public Char[] attChars;

	public short[] moveFast;

	public int testCharId = -9999;

	public int killCharId = -9999;

	public sbyte resultTest;

	public int countKill;

	public int countKillMax;

	public int tickCoat;

	public int tickEffmoto;

	public int tickEffFireW;

	public bool isInvisible;

	public long timeStartBlink;

	public static bool isAHP;

	public static bool isAMP;

	public static bool isAFood;

	public static bool isABuff;

	public static bool isAResuscitate;

	public static bool isAPickYen = true;

	public static bool isAPickNL = true;

	public static bool isAPickYHM;

	public static bool isAPickYHMS;

	public static bool isANoPick;

	public static bool cfgLootGood = true;

	public static bool cfgLootAll = false;

	public static bool cfgLootById = false;

	public static string cfgLootItemIds = string.Empty;

	private static int[] _parsedLootItemIds = new int[0];

	private static string _parsedLootItemIdsSrc = null;

	public static bool isAFocusDie;

	public static int aHpValue = 20;

	public static int aMpValue = 20;

	public static int aFoodValue = 70;

	public static int aCID;

	public long lastTimeUseSkill;

	public const sbyte PK_NORMAL = 0;

	public static sbyte PK_NHOM = 1;

	public const sbyte PK_PHE = 1;

	public const sbyte PK_BANG = 2;

	public const sbyte PK_DOSAT = 3;

	public static sbyte PK_PHE1 = 4;

	public static sbyte PK_PHE2 = 5;

	public static sbyte PK_PHE3 = 6;

	public static sbyte PK_PHE4 = 7;

	public MyVector taskOrders = new MyVector();

	public string cClanName = string.Empty;

	public sbyte ctypeClan;

	public static Clan clan;

	public static int pointPB;

	public static int pointChienTruong;

	public long timeSummon;

	public long timeChatReturn;

	public bool isPolycy;

	public static readonly int[][][] CharInfo = new int[30][][]
	{
		new int[4][]
		{
			new int[3] { 0, -10, 32 },
			new int[3] { 1, -7, 7 },
			new int[3] { 1, -11, 15 },
			new int[3] { 1, -9, 45 }
		},
		new int[4][]
		{
			new int[3] { 0, -10, 33 },
			new int[3] { 1, -7, 7 },
			new int[3] { 1, -11, 16 },
			new int[3] { 1, -9, 46 }
		},
		new int[4][]
		{
			new int[3] { 1, -10, 33 },
			new int[3] { 2, -10, 11 },
			new int[3] { 2, -9, 16 },
			new int[3] { 1, -12, 49 }
		},
		new int[4][]
		{
			new int[3] { 1, -10, 32 },
			new int[3] { 3, -11, 9 },
			new int[3] { 3, -11, 16 },
			new int[3] { 1, -13, 47 }
		},
		new int[4][]
		{
			new int[3] { 1, -10, 34 },
			new int[3] { 4, -9, 9 },
			new int[3] { 4, -8, 16 },
			new int[3] { 1, -12, 47 }
		},
		new int[4][]
		{
			new int[3] { 1, -10, 34 },
			new int[3] { 5, -11, 11 },
			new int[3] { 5, -10, 17 },
			new int[3] { 1, -13, 49 }
		},
		new int[4][]
		{
			new int[3] { 1, -10, 33 },
			new int[3] { 6, -9, 9 },
			new int[3] { 6, -8, 16 },
			new int[3] { 1, -12, 47 }
		},
		new int[4][]
		{
			new int[3] { 0, -9, 36 },
			new int[3] { 7, -5, 15 },
			new int[3] { 7, -10, 21 },
			new int[3] { 1, -8, 49 }
		},
		new int[4][]
		{
			new int[3] { 4, -13, 26 },
			new int[3],
			new int[3],
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 5, -13, 25 },
			new int[3],
			new int[3],
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 6, -12, 26 },
			new int[3],
			new int[3],
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 7, -13, 25 },
			new int[3],
			new int[3],
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 0, -9, 35 },
			new int[3] { 8, -4, 13 },
			new int[3] { 8, -14, 27 },
			new int[3] { 1, -9, 49 }
		},
		new int[4][]
		{
			new int[3] { 0, -9, 31 },
			new int[3] { 9, -11, 8 },
			new int[3] { 10, -10, 17 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -7, 33 },
			new int[3] { 9, -11, 8 },
			new int[3] { 11, -8, 15 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -8, 32 },
			new int[3] { 9, -11, 8 },
			new int[3] { 12, -8, 14 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -7, 32 },
			new int[3] { 9, -11, 8 },
			new int[3] { 13, -12, 15 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 0, -11, 31 },
			new int[3] { 9, -11, 8 },
			new int[3] { 14, -15, 18 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -9, 32 },
			new int[3] { 9, -11, 8 },
			new int[3] { 15, -13, 19 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -9, 31 },
			new int[3] { 9, -11, 8 },
			new int[3] { 16, -7, 22 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -9, 32 },
			new int[3] { 9, -11, 8 },
			new int[3] { 17, -11, 18 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 3, -12, 34 },
			new int[3] { 8, -4, 13 },
			new int[3] { 8, -15, 25 },
			new int[3] { 1, -10, 46 }
		},
		new int[4][]
		{
			new int[3] { 0, -9, 32 },
			new int[3] { 8, -4, 9 },
			new int[3] { 10, -10, 18 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -7, 34 },
			new int[3] { 8, -4, 9 },
			new int[3] { 11, -8, 16 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -8, 33 },
			new int[3] { 8, -4, 9 },
			new int[3] { 12, -8, 15 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -7, 33 },
			new int[3] { 8, -4, 9 },
			new int[3] { 13, -12, 16 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 0, -11, 32 },
			new int[3] { 7, -5, 9 },
			new int[3] { 14, -15, 19 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -9, 33 },
			new int[3] { 7, -5, 9 },
			new int[3] { 15, -13, 20 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -9, 32 },
			new int[3] { 7, -5, 9 },
			new int[3] { 16, -7, 23 },
			new int[3]
		},
		new int[4][]
		{
			new int[3] { 2, -9, 33 },
			new int[3] { 7, -5, 9 },
			new int[3] { 17, -11, 19 },
			new int[3]
		}
	};

	public int[] CHAR_WEAPONX = new int[11]
	{
		-2, -6, 22, 21, 19, 22, 10, -2, -2, 5,
		19
	};

	public int[] CHAR_WEAPONY = new int[11]
	{
		9, 22, 25, 17, 26, 37, 36, 49, 50, 52,
		36
	};

	private static Char myChar;

	public static int[] listAttack;

	public static int[][] listIonC;

	public int cvyJump;

	public int cxSend;

	public int cySend;

	public int cdirSend = 1;

	public int cxFocus;

	public int cyFocus;

	public int cxMoveLast;

	public int cyMoveLast;

	public int cactFirst = 5;

	public MyVector vMovePoints = new MyVector();

	public static bool flag;

	public static bool ischangingMap;

	public static bool isLockKey;

	public bool isLockMove;

	public bool isLockAttack;

	public bool isBlinking;

	public MovePoint currentMovePoint;

	public int bom;

	public int count;

	public bool isEffBatTu;

	public long lastUseHP = mSystem.currentTimeMillis();

	public bool beginSound;

	public long timeBeGinRun;

	public int vitaWolf;

	public long timeSendmove;

	public static bool isSendMove = true;

	public long time;

	private int cX0;

	private int cY0;

	private int fbyhorse;

	private int FramecharRideHorse;

	private int inAir;

	private long currMove;

	public bool isLastMove;

	public static sbyte[] locate = new sbyte[12]
	{
		0, 0, 0, -1, -1, -1, -2, -2, -2, -1,
		-1, -1
	};

	private long timeLastCheck;

	public long timelastSendmove;

	public static short delaySendmove = 250;

	public short head;

	public short leg;

	public short body;

	public short wp;

	public short coat = -1;

	public short glove = -1;

	public int indexEff = -1;

	public int indexEffTask = -1;

	public EffectCharPaint eff;

	public EffectCharPaint effTask;

	public int indexSkill;

	public int i0;

	public int i1;

	public int i2;

	public int dx0;

	public int dx1;

	public int dx2;

	public int dy0;

	public int dy1;

	public int dy2;

	public EffectCharPaint eff0;

	public EffectCharPaint eff1;

	public EffectCharPaint eff2;

	public Arrow arr;

	public SkillPaint skillPaint;

	public EffectPaint[] effPaints;

	public int sType;

	public sbyte isInjure;

	public static mHashtable ALL_PART_EFF = new mHashtable();

	private int heightCharName;

	private int dxHead;

	private int dyHead;

	private int dxBody;

	private int dyBody;

	private int tickWolf;

	private int dy;

	private int hdx;

	private int hdy;

	private int[] idWolfW = new int[4] { 1715, 1737, 1714, 1738 };

	public int FrameName;

	public int fName;

	public int FrameRank;

	public int fRank;

	public int FrameMatna;

	public int fMatNa;

	public int FrameBienHinh;

	public int fBienhinh;

	public int FrameWeaPone;

	public int fWeapone;

	public int FrameSusan;

	public int fsusan;

	public int FrameLeg;

	public int fLeg;

	public int FrameBody;

	public int fBody;

	public int FrameHair;

	public int fHair;

	public short ID_Body = -1;

	public short ID_PP = -1;

	public short ID_HAIR = -1;

	public short ID_LEG = -1;

	public short ID_HORSE = -1;

	public short ID_NAME = -1;

	public short ID_RANK = -1;

	public short ID_MAT_NA = -1;

	public short ID_Bien_Hinh = -1;

	public short ID_WEA_PONE = -1;

	public short ID_SUSANO = -1;

	public int FramePP;

	public int fPP;

	public int FrameHorse;

	public int fho;

	private sbyte[] ActionHorse;

	public sbyte ColorName;

	public static mFont[] color_font_name = new mFont[4]
	{
		mFont.tahoma_7_white,
		mFont.tahoma_7_blue1,
		mFont.tahoma_7b_purple,
		mFont.tahoma_7b_yellow
	};

	public sbyte inDexActionn;

	private int fHorseUI;

	private sbyte[] fhorseui;

	private int fhorsetrangbi;

	public short[] fRun_PP = new short[10] { 2, 2, 3, 3, 4, 4, 5, 5, 6, 6 };

	private int FbodyUI;

	private int FlegUI;

	private int fHeadUI;

	private int fPPUI;

	private byte fWeaponUI;

	private byte fMatNaUI;

	private int dynewhhorse;

	private int dxnewhorse;

	private sbyte frameFix = 2;

	public static bool isManualFocus = false;

	private int nInjure;

	public short wdx;

	public short wdy;

	public bool isDirtyPostion;

	public Skill lastNormalSkill;

	public bool currentFireByShortcut;

	private int EffdefautX;

	private int EffdefautY;

	private int Effx;

	private int Effy;

	private int tickEffyesWolfmove;

	private int EffdefautX1;

	private int EffdefautY1;

	private FrameImage img;

	private static Image imgNo;

	private int f;

	private int countNo;

	private int dyNo;

	private int dxNo;

	private int[][] frameMount = new int[6][]
	{
		new int[2] { 3049, 3050 },
		new int[6] { 3051, 3051, 3052, 3052, 3053, 3053 },
		new int[1] { 3054 },
		new int[1] { 3055 },
		new int[1] { 3056 },
		new int[6] { 3049, 3049, 3049, 3050, 3050, 3050 }
	};

	private int tickNewMount;

	private int fNewMount;

	private int dxMount;

	private int dyMount;

	public Char()
	{
		statusMe = 6;
	}

	static Char()
    {
        GameScr.LoadAutoSettings();
    }


	public int getdxSkill()
	{
		if (myskill != null)
		{
			return myskill.dx;
		}
		return 0;
	}

	public int getdySkill()
	{
		if (myskill != null)
		{
			return myskill.dy;
		}
		return 0;
	}

	public int getSys()
	{
		if (nClass.classId == 1 || nClass.classId == 2)
		{
			return 1;
		}
		if (nClass.classId == 3 || nClass.classId == 4)
		{
			return 2;
		}
		if (nClass.classId == 5 || nClass.classId == 6)
		{
			return 3;
		}
		return 0;
	}

	public int getSpeed()
	{   
		if (Handle.isHackGiay)
        {
            return Handle.HackGiay;
        }
		if (isWolf || isMoto)
		{
			return cspeed + 2;
		}
		return cspeed;
	}

	public bool isUseLongRangeWeapon()
	{
		return nClass.classId == 2 || nClass.classId == 4 || nClass.classId == 6;
	}

	public static Char getMyChar()
	{
		if (myChar == null)
		{
			myChar = new Char();
			myChar.me = true;
			myChar.cmtoChar = true;
			myChar.timelastSendmove = mSystem.currentTimeMillis();
		}
		return myChar;
	}

	public void fixMove()
	{
		if (me)
		{
			return;
		}
		if (cf == 12 && cX0 == cx && cY0 == cy)
		{
			inAir++;
		}
		else if (cf == 0 && (TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) != TileMap.T_TOP)
		{
			inAir++;
		}
		else
		{
			inAir = 0;
		}
		if (inAir <= 1)
		{
			return;
		}
		for (int i = cy; i < cy + 150; i += 24)
		{
			if ((TileMap.tileTypeAtPixel(cx, i) & TileMap.T_TOP) == TileMap.T_TOP)
			{
				continue;
			}
			int num = TileMap.tileYofPixel(i) + 24;
			if (num - cy > 24)
			{
				cy += (num - cy) / 2;
				if (!isMoto && !isWolf && !isNewMount)
				{
					cf = 12;
				}
				vMovePoints.removeAllElements();
				currentMovePoint = null;
			}
			else
			{
				statusMe = 1;
				vMovePoints.removeAllElements();
				currentMovePoint = null;
				cvx = 0;
				cvy = 0;
				cp1 = 0;
				cp2 = 0;
				cp3 = 0;
				inAir = 0;
				cxMoveLast = 0;
				cyMoveLast = 0;
				cy = num;
			}
			lcy = cy;
			break;
		}
	}

	private void autoPickItemMap()
	{
		if (!me || cHP <= 0 || statusMe == 14 || statusMe == 5 || testCharId != -9999)
		{
			return;
		}
		int num = 70;
		if (GameScr.isUseitemAuto)
		{
			num = 240;
		}
		if (!isAPickYen && !isAPickYHM && !isAPickYHMS)
		{
			return;
		}
		for (int i = 0; i < GameScr.vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
			if (itemMap == null || (itemMap.isWait && !itemMap.isNoMyItem()))
			{
				continue;
			}
			int num2 = Math.abs(getMyChar().cx - itemMap.x);
			int num3 = Math.abs(getMyChar().cy - itemMap.y);
			if (num2 <= num && num3 <= num && shouldPickItemMap(itemMap))
			{
				Service.gI().pickItem(itemMap.itemMapID);
			}
		}
	}

	public static bool b(int paramInt1, int paramInt2)
    {
        if (paramInt1 == -1)
        {
            paramInt1 = myChar.cx;
        }
        if (paramInt2 == -1)
        {
            paramInt2 = myChar.cy;
        }
        int[] array = new int[2];
        if (TileMap.a(paramInt1, paramInt2, array))
        {
            return Move(array[0], array[1]);
        }
        return false;
    }

	// Owned by the currently installed AK paint, or by the particular Arrow it created.
	private bool akAttackVisualOnly;
	private Arrow akVisualAttackArrow;
	private Arrow updatingAttackArrow;


	private const sbyte VIP_NAME_NONE = 0;
	private const sbyte VIP_NAME_V = 1;
	private const sbyte VIP_NAME_S = 2;
	private const string VIP_NAME_PREFIX_V = "[V_VIP]";
	private const string VIP_NAME_PREFIX_S = "[S_VIP]";
	private static Image vipNameIconV;
	private static Image vipNameIconS;
	private static Image vipNameTick;
	private static bool vipNameIconLoaded;
}
