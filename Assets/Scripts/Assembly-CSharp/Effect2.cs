public abstract class Effect2
{

    public sealed class __TabState
    {
        public MyVector vEffect2;
        public MyVector vRemoveEffect2;
        public MyVector vEffect2Outside;
        public MyVector vAnimateEffect;
    }

    private static void _InitTabState(__TabState s)
    {
        s.vEffect2 = new MyVector();
        s.vRemoveEffect2 = new MyVector();
        s.vEffect2Outside = new MyVector();
        s.vAnimateEffect = new MyVector();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Effect2;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Effect2 = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref MyVector vEffect2 => ref _S.vEffect2;
    public static ref MyVector vRemoveEffect2 => ref _S.vRemoveEffect2;
    public static ref MyVector vEffect2Outside => ref _S.vEffect2Outside;
    public static ref MyVector vAnimateEffect => ref _S.vAnimateEffect;

	public virtual void update()
	{
	}

	public virtual void paint(mGraphics g)
	{
	}
}
