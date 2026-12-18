public class Text
{

    public sealed class __TabState
    {
        public string[][] info;
    }

    private static void _InitTabState(__TabState s)
    {
        s.info = new string[3][]
	{
		new string[3] { "nhiem vu 1", "nhiem vu 2", "nhiem vu 3" },
		new string[2] { "ninja ", "ninja 2" },
		new string[2] { "trung minh ", "minh trung" }
	};
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Text;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Text = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref string[][] info => ref _S.info;
}
