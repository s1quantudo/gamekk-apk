public class StaticObj
{

    public sealed class __TabState
    {
        public int TOP_CENTER;
        public int TOP_LEFT;
        public int TOP_RIGHT;
        public int BOTTOM_HCENTER;
        public int BOTTOM_LEFT;
        public int BOTTOM_RIGHT;
        public int VCENTER_HCENTER;
        public int VCENTER_LEFT;
        public int[][] TYPEBG;
        public int[] SKYCOLOR;
    }

    private static void _InitTabState(__TabState s)
    {
        s.TOP_CENTER = mGraphics.TOP | mGraphics.HCENTER;
        s.TOP_LEFT = mGraphics.TOP | mGraphics.LEFT;
        s.TOP_RIGHT = mGraphics.TOP | mGraphics.RIGHT;
        s.BOTTOM_HCENTER = mGraphics.BOTTOM | mGraphics.HCENTER;
        s.BOTTOM_LEFT = mGraphics.BOTTOM | mGraphics.LEFT;
        s.BOTTOM_RIGHT = mGraphics.BOTTOM | mGraphics.RIGHT;
        s.VCENTER_HCENTER = mGraphics.VCENTER | mGraphics.HCENTER;
        s.VCENTER_LEFT = mGraphics.VCENTER | mGraphics.LEFT;
        s.TYPEBG = new int[17][]
	{
		new int[4] { 0, 0, 0, 0 },
		new int[4] { 1, 1, 1, 1 },
		new int[4] { 0, 0, 0, 0 },
		new int[4] { 2, 2, 2, 2 },
		new int[4] { 3, 3, 3, 3 },
		new int[4] { 4, -1, -1, 4 },
		new int[4] { 5, 5, 5, -1 },
		new int[4] { 6, 6, 6, 5 },
		new int[4] { 7, 7, -1, -1 },
		new int[4] { 8, 8, 8, 7 },
		new int[4] { 9, -1, -1, 8 },
		new int[4] { 10, -1, -1, 9 },
		new int[4] { 11, -1, -1, -1 },
		new int[4] { 13, 13, -1, -1 },
		new int[4] { 14, 14, 14, -1 },
		new int[4] { 15, 15, -1, -1 },
		new int[4] { 16, 16, 16, -1 }
	};
        s.SKYCOLOR = new int[17]
	{
		5944047, 4751608, 1052688, 2672631, 3262455, 0, 12451839, 3248838, 1513480, 16760764,
		0, 1285290, 1285290, 0, 4882101, 3018762, 4352644
	};
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_StaticObj;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_StaticObj = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref int TOP_CENTER => ref _S.TOP_CENTER;
    public static ref int TOP_LEFT => ref _S.TOP_LEFT;
    public static ref int TOP_RIGHT => ref _S.TOP_RIGHT;
    public static ref int BOTTOM_HCENTER => ref _S.BOTTOM_HCENTER;
    public static ref int BOTTOM_LEFT => ref _S.BOTTOM_LEFT;
    public static ref int BOTTOM_RIGHT => ref _S.BOTTOM_RIGHT;
    public static ref int VCENTER_HCENTER => ref _S.VCENTER_HCENTER;
    public static ref int VCENTER_LEFT => ref _S.VCENTER_LEFT;

	public const string SAVE_SKILL = "skill";

	public const string SAVE_VERSIONUPDATE = "versionUpdate";

	public const string SAVE_KEYKILL = "keyskill";

	public const string SAVE_ITEM = "item";

	public const int NORMAL = 0;

	public const int UP_FALL = 1;

	public const int UP_RUN = 2;

	public const int FALL_RIGHT = 3;

	public const int FALL_LEFT = 4;

	public const int MOD_ATTACK_ME = 100;

	public const int TYPE_PLAYER = 3;

	public const int TYPE_NON = 0;

	public const int TYPE_VUKHI = 1;

	public const int TYPE_AO = 2;

	public const int TYPE_LIEN = 3;

	public const int TYPE_TAY = 4;

	public const int TYPE_NHAN = 5;

	public const int TYPE_QUAN = 6;

	public const int TYPE_BOI = 7;

	public const int TYPE_GIAY = 8;

	public const int TYPE_PHU = 9;

	public const int TYPE_OTHER = 11;

	public const int TYPE_CRYSTAL = 15;

	public const int FOCUS_MOD = 1;

	public const int FOCUS_ITEM = 2;

	public const int FOCUS_PLAYER = 3;

	public const int FOCUS_ZONE = 4;

	public const int FOCUS_NPC = 5;
    public static ref int[][] TYPEBG => ref _S.TYPEBG;
    public static ref int[] SKYCOLOR => ref _S.SKYCOLOR;
}
