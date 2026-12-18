using System.Threading;

public class ItemMap
{

    public sealed class __TabState
    {
        public int Da;
        public object b;
        public bool isb;
    }

    private static void _InitTabState(__TabState s)
    {
		b = new object();

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ItemMap;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ItemMap = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public int x;

	public int y;

	public int xEnd;

	public int yEnd;

	public int f;

	public int vx;

	public int vy;

	public int itemMapID;

	public int IdCharMove;

	public ItemTemplate template;

	public sbyte status;

	public int sizeItem = 24;

	public MyImage imgCaptcha;

	private int frame;
    public static ref int Da => ref _S.Da;

	public long TimeStart;
    public static ref object b => ref _S.b;
    public static ref bool isb => ref _S.isb;

	public bool isWait;

	public long lastPickRequestTime;

	public ItemMap(short itemMapID, short itemTemplateID, int x, int y, int xEnd, int yEnd)
	{
		this.itemMapID = itemMapID;
		template = ItemTemplates.get(itemTemplateID);
		this.x = xEnd;
		this.y = y;
		this.xEnd = xEnd;
		this.yEnd = yEnd;
		vx = xEnd - x >> 2;
		vy = 5;
		TimeStart = mSystem.currentTimeMillis();
	}

	public ItemMap(short itemMapID, short itemTemplateID, int x, int y)
	{
		this.itemMapID = itemMapID;
		template = ItemTemplates.get(itemTemplateID);
		this.x = (xEnd = x);
		this.y = (yEnd = y);
		status = 1;
	}

	public void setPoint(int xEnd, int yEnd)
	{
		this.xEnd = xEnd;
		this.yEnd = yEnd;
		vx = xEnd - x >> 2;
		vy = yEnd - y >> 2;
		status = 2;
	}

	public void update()
	{
		if (status == 2 && x == xEnd && y == yEnd)
		{
			GameScr.vItemMap.removeElement(this);
			if (Char.getMyChar().itemFocus != null && Char.getMyChar().itemFocus.Equals(this))
			{
				Char.getMyChar().itemFocus = null;
			}
			return;
		}
		if (status > 0)
		{
			if (vx == 0)
			{
				x = xEnd;
			}
			if (vy == 0)
			{
				y = yEnd;
			}
			if (x != xEnd)
			{
				x += vx;
				if ((vx > 0 && x > xEnd) || (vx < 0 && x < xEnd))
				{
					x = xEnd;
				}
			}
			if (y != yEnd)
			{
				y += vy;
				if ((vy > 0 && y > yEnd) || (vy < 0 && y < yEnd))
				{
					y = yEnd;
				}
			}
		}
		else
		{
			status -= 4;
			if (status < -12)
			{
				y -= 12;
				status = 1;
			}
		}
		if (GameCanvas.gameTick % 5 == 0)
		{
			frame++;
			if (frame > 2)
			{
				frame = 0;
			}
		}
	}

	public void paint(mGraphics g)
	{
		if (x < GameScr.cmx - 32 || x > GameScr.cmx + GameScr.gW + 32 || y < GameScr.cmy - 32 || y > GameScr.cmy + GameScr.gH + 48)
		{
			return;
		}
		if (imgCaptcha != null && imgCaptcha.img != null)
		{
			int num = 0;
			if (status <= 0)
			{
				num = status;
			}
			g.drawImage(imgCaptcha.img, x, y + num, mGraphics.BOTTOM | mGraphics.HCENTER);
			return;
		}
		int num2 = 0;
		if (status <= 0)
		{
			num2 = status;
		}
		SmallImage.drawSmallImage(g, template.iconID, x, y + num2, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
		if (Char.getMyChar().itemFocus != null && Char.getMyChar().itemFocus.Equals(this) && status != 2)
		{
			SmallImage.drawSmallImage(g, 988, x, y - 20, 0, mGraphics.VCENTER | mGraphics.HCENTER);
		}
	}
	public bool isNoMyItem()
	{
		return mSystem.currentTimeMillis() - TimeStart >= 15000;
	}

	public static void s(int milisSeconds = 1000)
	{
		if (Thread.CurrentThread.Name == Main.mainThreadName)
		{
			return;
		}
		int waitMs = milisSeconds;
		if (waitMs <= 0)
		{
			return;
		}
		if (waitMs > 300)
		{
			waitMs = 300;
		}
		isb = true;
		lock (b)
		{
			Monitor.Wait(b, waitMs);
		}
		isb = false;
	}

	public static void d()
	{
		if (isb)
		{
			lock (b)
			{
				Monitor.PulseAll(b);
			}
			isb = false;
		}
	}
}
