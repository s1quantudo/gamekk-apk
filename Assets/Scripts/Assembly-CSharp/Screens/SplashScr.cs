public class SplashScr : mScreen
{

    public new sealed class __TabState
    {
        public int splashScrStat;
        public SplashScr instance;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_SplashScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_SplashScr = s;
            }
            return s;
        }
    }
    public static ref int splashScrStat => ref _S.splashScrStat;
    public static ref SplashScr instance => ref _S.instance;

	public Image imgTitle = GameCanvas.loadImage("/tt");

	public SplashScr()
	{
		instance = this;
	}

	public static SplashScr gI()
	{
		return (instance != null) ? instance : (instance = new SplashScr());
	}

	public override void switchToMe()
	{
		base.switchToMe();
	}

	public static void loadSplashScr()
	{
		splashScrStat = 0;
	}

	public override void update()
	{
		if (splashScrStat > 5)
		{
			if (RMS.loadRMSInt("indLanguage") < 0)
			{
				mResources.loadLanguage(mResources.Lang_VI);
			}
			GameCanvas.instance.initGameCanvas();
			GameCanvas.selectsvScr.switchToMe();
		}
		splashScrStat++;
	}

	public override void paint(mGraphics g)
	{
		g.setColor(0);
		g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
		if (Main.isPC && imgTitle != null)
		{
			g.drawImage(imgTitle, GameCanvas.hw, GameCanvas.h / 2, 3);
		}
	}
}
