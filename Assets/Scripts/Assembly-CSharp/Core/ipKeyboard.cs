public class ipKeyboard

{

    public sealed class __TabState
    {
        public UnityEngine.TouchScreenKeyboard tk;
        public int TEXT;
        public Command act;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ipKeyboard;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ipKeyboard = s;
            }
            return s;
        }
    }
    private static ref UnityEngine.TouchScreenKeyboard tk => ref _S.tk;
    public static ref int TEXT => ref _S.TEXT;

	public static int NUMBERIC = 1;

	public static int PASS = 2;
    private static ref Command act => ref _S.act;

	public static void openKeyBoard(string caption, int type, string text, Command action)
	{
		act = action;
		TouchScreenKeyboardType t = ((type == 0 || type == 2) ? TouchScreenKeyboardType.ASCIICapable : TouchScreenKeyboardType.NumberPad);
		TouchScreenKeyboard.hideInput = false;
		tk = TouchScreenKeyboard.Open(text, t, false, false, type == 2, false, caption);
	}

	public static void update()
	{
		if (tk != null && tk.done)
		{
			if (act != null)
			{
				act.perform(tk.text);
			}
			tk.text = string.Empty;
			tk = null;
		}
	}
}
