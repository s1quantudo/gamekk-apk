public class AnimateEffect : Effect2
{

    public new sealed class __TabState
    {
        public FrameImage img;
        public FrameImage imgSnow;
        public Image imgTuyet;
        public Image imgCoBay;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_AnimateEffect;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_AnimateEffect = s;
            }
            return s;
        }
    }
    private static ref FrameImage img => ref _S.img;
    private static ref FrameImage imgSnow => ref _S.imgSnow;
    private static ref Image imgTuyet => ref _S.imgTuyet;
    private static ref Image imgCoBay => ref _S.imgCoBay;

	public const sbyte RAIN = 0;

	public const sbyte FALLING_LEAVES = 1;

	public const sbyte SNOW = 3;

	private sbyte type;

	private int number;

	private MyVector list = new MyVector();

	private bool isStop;

	public AnimateEffect(sbyte type, bool isStart, int number, int timeLimit)
	{
		this.type = type;
		this.number = number;
		loadAni();
		switch (type)
		{
		case 1:
			number = 10;
			if (img == null)
			{
				img = new FrameImage(imgCoBay, 16, 10);
			}
			break;
		case 3:
			if (imgSnow == null)
			{
				imgSnow = new FrameImage(imgTuyet, 5, 5);
			}
			break;
		}
		isStart = false;
		for (int i = 0; i < number; i++)
		{
			Position position = null;
			position = new Position((GameScr.cmx - 20 + Res.rnd((GameCanvas.w + 40) / 5) * 5) * 10, (GameScr.cmy - 20 + Res.rnd(GameCanvas.h / 5) * 5) * 10);
			if (type == 3)
			{
				position.h = Res.rnd(3);
			}
			else
			{
				position.h = Res.rnd(4);
			}
			position.limitY = 16 + Res.rnd(3) * 4;
			position.v = Res.random(-1, 1);
			position.color = Res.rnd(position.limitY);
			list.addElement(position);
		}
	}

	public static void loadAni()
	{
		if (imgTuyet == null)
		{
			imgTuyet = GameCanvas.loadImage("/u/tuyet");
		}
		if (imgCoBay == null)
		{
			imgCoBay = GameCanvas.loadImage("/u/cobay");
		}
	}

	public void stop()
	{
		isStop = true;
	}

	public override void paint(mGraphics g)
	{
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		switch (type)
		{
		case 1:
			paintFallingLeaves(g);
			break;
		case 3:
		{
			for (int i = 0; i < number; i++)
			{
				Position position = (Position)list.elementAt(i);
				if (position.h > 0)
				{
					GameScr.gI();
					int num = Scroll.gI().cmx * ((2 - position.h) * 20) / 120 - GameScr.cmx;
					imgSnow.drawFrame(position.h, num + position.x / 10, position.y / 10 - GameScr.cmy, 2, 0, g);
				}
			}
			break;
		}
		}
	}

	public override void update()
	{
		switch (type)
		{
		case 1:
			updateFallingLeaves();
			break;
		case 3:
			updateSnow();
			break;
		}
	}

	private void updateFallingLeaves()
	{
		for (int i = 0; i < number; i++)
		{
			Position position = (Position)list.elementAt(i);
			position.y += 10;
			position.x += position.v * 10;
			position.color++;
			if (position.color >= position.limitY)
			{
				position.color = 0;
			}
			if (position.y / 10 > GameScr.cmy + GameCanvas.h - (3 - position.h) * 40 || position.x / 10 < GameScr.cmx - GameCanvas.hw || position.x / 10 > GameScr.cmx + GameCanvas.w + GameCanvas.hw)
			{
				if (position.y / 10 > 24)
				{
					setLeaveFall(position.x / 10 + GameScr.cmx, position.y / 10 + GameScr.cmy);
				}
				rndPos(position);
			}
		}
	}

	private void paintFallingLeaves(mGraphics g)
	{
		for (int i = 0; i < number; i++)
		{
			Position position = (Position)list.elementAt(i);
			img.drawFrame(position.color / (position.limitY / 4), position.x / 10 - GameScr.cmx, position.y / 10 - GameScr.cmy, 0, 3, g);
		}
	}

	private void setLeaveFall(int x0, int y0)
	{
		Position po = new Position(x0, y0);
		po.limitY = 200;
		po.g = Res.rnd(4);
		po.layer = new Layer();
		ActionPaint acPaint = delegate(mGraphics g, int num, int num2)
		{
			img.drawFrame(po.g, x0, y0, 0, 3, g);
		};
		ActionUpdate acUpdate = delegate
		{
			po.limitY--;
			if (po.limitY > 0)
			{
			}
		};
		po.layer.acPaint = acPaint;
		po.layer.acUpdate = acUpdate;
	}

	private void rndPos(Position pos)
	{
		if (isStop)
		{
			list.removeElement(pos);
			number = list.size();
			return;
		}
		pos.x = (GameScr.cmx - 20 + Res.rnd((GameCanvas.w + 40) / 5) * 5) * 10;
		pos.y = (GameScr.cmy - GameCanvas.hh + Res.rnd(GameCanvas.h / 5) * 5) * 10;
		if (type == 3)
		{
			pos.h = Res.rnd(3);
		}
		else
		{
			pos.h = Res.rnd(4);
		}
	}

	private void setLimitX(Position pos)
	{
		int num = GameScr.cmx * ((2 - pos.h) * 20) / 120;
		if (pos.x / 10 + num < GameScr.cmx - 10)
		{
			pos.x += (GameCanvas.w + 20) * 10;
		}
		if (pos.x / 10 + num > GameScr.cmx + GameCanvas.w + 10)
		{
			pos.x -= (GameCanvas.w + 20) * 10;
		}
	}

	private void updateSnow()
	{
		for (int i = 0; i < number; i++)
		{
			Position position = (Position)list.elementAt(i);
			position.y += (position.h + 1) * 5;
			position.x += (position.h + 1) * 2;
			if (position.y / 10 > GameScr.cmy + GameCanvas.h - (3 - position.h) * 30)
			{
				rndPos(position);
			}
			setLimitX(position);
		}
	}
}
