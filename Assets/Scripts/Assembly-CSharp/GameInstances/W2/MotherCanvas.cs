

namespace W2
{
public class MotherCanvas
{
	public static MotherCanvas instance;

	public GameCanvas tCanvas;

	public int zoomLevel = 1;

	public Image imgCache;

	public static int w;

	public static int h;

	private int newWidth;

	private int newHeight;

	public static int addR;

	public static int addL;

	public MotherCanvas()
	{
		mSystem.setScale();
		w = getWidth();
		h = getHeight();
		int num = global::mGraphics.zoomLevel;
		if (num < 1 || num > 4)
		{
			num = RMS.loadRMSInt("lastZoomlevel");
		}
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
		if (!flag && w * h >= 1228800)
		{
			mGraphics.zoomLevel = (zoomLevel = 4);
			newWidth = w / zoomLevel + 2;
			newHeight = h / zoomLevel + 2;
		}
		else if (!flag && w * h >= 691200)
		{
			mGraphics.zoomLevel = (zoomLevel = 3);
			newWidth = w / zoomLevel + 2;
			newHeight = h / zoomLevel + 2;
		}
		else if (!flag && w * h >= 240000)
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
}
