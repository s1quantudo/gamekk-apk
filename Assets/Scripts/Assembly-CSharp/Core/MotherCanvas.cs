public class MotherCanvas
{

    public sealed class __TabState
    {
        public MotherCanvas instance;
        public int w;
        public int h;
        public int addR;
        public int addL;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_MotherCanvas;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_MotherCanvas = s;
            }
            return s;
        }
    }
    public static ref MotherCanvas instance => ref _S.instance;

	public GameCanvas tCanvas;

	public int zoomLevel = 1;

	public Image imgCache;
    public static ref int w => ref _S.w;
    public static ref int h => ref _S.h;

	private int newWidth;

	private int newHeight;
    public static ref int addR => ref _S.addR;
    public static ref int addL => ref _S.addL;

	public MotherCanvas()
	{
		mSystem.setScale();
		w = getWidth();
		h = getHeight();
		int num = RMS.loadRMSInt("lastZoomlevel");
		bool flag = num >= 1 && num <= 4;
		if (flag)
		{
			mGraphics.zoomLevel = (zoomLevel = num);
			if (zoomLevel > 1)
			{
				newWidth = w / zoomLevel + 2;
				newHeight = h / zoomLevel + 2;
			}
		}
		long screenArea = ((long)UnityEngine.Screen.width * (long)UnityEngine.Screen.height > 0L)
			? ((long)UnityEngine.Screen.width * (long)UnityEngine.Screen.height)
			: ((long)w * (long)h);
		if (!flag && screenArea >= 1228800L)
		{
			mGraphics.zoomLevel = (zoomLevel = 4);
			newWidth = w / zoomLevel + 2;
			newHeight = h / zoomLevel + 2;
		}
		else if (!flag && screenArea >= 691200L)
		{
			mGraphics.zoomLevel = (zoomLevel = 3);
			newWidth = w / zoomLevel + 2;
			newHeight = h / zoomLevel + 2;
		}
		else if (!flag && screenArea >= 240000L)
		{
			mGraphics.zoomLevel = (zoomLevel = 2);
			newWidth = w / zoomLevel + 2;
			newHeight = h / zoomLevel + 2;
		}
		else if (!flag)
		{
			mGraphics.zoomLevel = (zoomLevel = 1);
		}
		if (Main.main != null)
		{
			Main.main.doClearRMS();
		}
		addR = 0;
		addL = 0;
		if (mGraphics.zoomLevel == 3)
		{
			addR = 1;
			addL = 1;
		}
		else if (mGraphics.zoomLevel == 2)
		{
			addR = 0;
			addL = 1;
		}
	}

	public void RecalculateSize()
	{
		w = getWidth();
		h = getHeight();
		if (zoomLevel < 1)
		{
			zoomLevel = (mGraphics.zoomLevel >= 1) ? mGraphics.zoomLevel : 1;
		}
		if (zoomLevel > 1)
		{
			newWidth = w / zoomLevel + 2;
			newHeight = h / zoomLevel + 2;
		}
		else
		{
			newWidth = w;
			newHeight = h;
		}
	}

	public int getWidth()
	{
		return (int)ScaleGUI.WIDTH;
	}

	public int getHeight()
	{
		return (int)ScaleGUI.HEIGHT;
	}

	public void setChildCanvas(GameCanvas tCanvas)
	{
		this.tCanvas = tCanvas;
	}

	protected void paint(mGraphics g)
	{
		tCanvas.paint(g);
	}

	protected void keyPressed(int keyCode)
	{
		tCanvas.keyPressed(keyCode);
	}

	protected void keyReleased(int keyCode)
	{
		tCanvas.keyReleased(keyCode);
	}

	protected void pointerDragged(int x, int y)
	{
		x /= zoomLevel;
		y /= zoomLevel;
		tCanvas.pointerDragged(x, y);
	}

	protected void pointerPressed(int x, int y)
	{
		x /= zoomLevel;
		y /= zoomLevel;
		tCanvas.pointerPressed(x, y);
	}

	protected void pointerReleased(int x, int y)
	{
		x /= zoomLevel;
		y /= zoomLevel;
		tCanvas.pointerReleased(x, y);
	}

	public int getHeight_new()
	{
		if (zoomLevel == 1)
		{
			return getHeight();
		}
		return newHeight;
	}

	public int getWidth_new()
	{
		if (zoomLevel == 1)
		{
			return getWidth();
		}
		return newWidth;
	}
}
