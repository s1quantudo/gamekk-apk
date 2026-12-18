using System;

public class Timer
{

    public sealed class __TabState
    {
        public IActionListener timeListener;
        public int idAction;
        public long timeExecute;
        public bool isON;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Timer;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Timer = s;
            }
            return s;
        }
    }
    public static ref IActionListener timeListener => ref _S.timeListener;
    public static ref int idAction => ref _S.idAction;
    public static ref long timeExecute => ref _S.timeExecute;
    public static ref bool isON => ref _S.isON;

	public static void setTimer(IActionListener actionListener, int action, long timeEllapse)
	{
		timeListener = actionListener;
		idAction = action;
		timeExecute = Environment.TickCount + timeEllapse;
		isON = true;
	}

	public static void update()
	{
		long num = Environment.TickCount;
		if (!isON || num <= timeExecute)
		{
			return;
		}
		isON = false;
		try
		{
			if (idAction > 0)
			{
				GameScr.gI().perform(idAction, null);
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}
}
