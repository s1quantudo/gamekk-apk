public class Key
{

    public sealed class __TabState
    {
        public int NUM0;
        public int NUM1;
        public int NUM2;
        public int NUM3;
        public int NUM4;
        public int NUM6;
        public int NUM8;
    }

    private static void _InitTabState(__TabState s)
    {
        s.NUM1 = 1;
        s.NUM2 = 2;
        s.NUM3 = 3;
        s.NUM4 = 4;
        s.NUM6 = 6;
        s.NUM8 = 8;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Key;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Key = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref int NUM0 => ref _S.NUM0;
    public static ref int NUM1 => ref _S.NUM1;
    public static ref int NUM2 => ref _S.NUM2;
    public static ref int NUM3 => ref _S.NUM3;
    public static ref int NUM4 => ref _S.NUM4;

	public static int NUM5 = 5;
    public static ref int NUM6 => ref _S.NUM6;

	public static int NUM7 = 7;
    public static ref int NUM8 => ref _S.NUM8;

	public static int NUM9 = 9;

	public static int STAR = 10;

	public static int BOUND = 11;

	public static int UP = 12;

	public static int DOWN = 13;

	public static int LEFT = 14;

	public static int RIGHT = 15;

	public static int FIRE = 16;

	public static int LEFT_SOFTKEY = 17;

	public static int RIGHT_SOFTKEY = 18;

	public static int CLEAR = 19;

	public static int BACK = 20;

	public static void mapKeyPC()
	{
		if (Main.isPC)
		{
			NUM2 = 16;
			NUM1 = 14;
			NUM3 = 15;
			NUM4 = 18;
			NUM6 = 19;
			NUM8 = 17;
		}
	}
}
