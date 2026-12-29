using Functions.Auto;
public class SelectCharScr : mScreen, IActionListener
{

    public new sealed class __TabState
    {
        public SelectCharScr instance;
        public bool isPlayMusic;
        public string nameSelect;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_SelectCharScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_SelectCharScr = s;
            }
            return s;
        }
    }
    public static ref SelectCharScr instance => ref _S.instance;

	public int w1char;

	public int h1char;

	public int padchar;

	public int x;

	public int y;

	public int indexSelect;

	public int[] parthead;

	public int[] partleg;

	public int[] partbody;

	public int[] partWp;

	public int[] level;

	public string[] name;

	public string[] phai;

	public sbyte[] gender;
    public static ref bool isPlayMusic => ref _S.isPlayMusic;

	private Command cmdSelect;

	private int waitToPerform;

	public bool isNullChar = true;

	private int moveUp = GameCanvas.h / 2 - 2;

	private int moveDow = GameCanvas.h / 2 + 2;

	private bool isstarOpen;
    public static ref string nameSelect => ref _S.nameSelect;

	public SelectCharScr()
	{
		left = null;
		cmdSelect = new Command(mResources.SELECT, this, 1000, null);
		center = new Command(string.Empty, this, 1000, null);
		right = new Command(mResources.EXIT, this, 1001, null);
		left = cmdSelect;
		if (GameCanvas.isTouch && !Main.isPC)
		{
			center = null;
			left = null;
		}
		layoutCards();
	}

	private void layoutCards()
	{
		int visW = GameCanvas.getVisibleWidth();
		int cmdY = GameCanvas.getCmdBarY();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		w1char = 48;
		h1char = 85;
		if (visW < 160)
		{
			w1char = 32;
		}
		padchar = 7;
		x = (visW - (3 * w1char + 2 * padchar)) / 2;
		y = System.Math.Max(10, (cmdY - 6 - h1char) / 2);
		if (GameCanvas.isTouch && visW > 200)
		{
			w1char = (visW >= 320) ? 84 : System.Math.Min(72, (visW - 24) / 3);
			padchar = (visW >= 320) ? 18 : ((visW < 260) ? 6 : 8);
			h1char = 120;
			x = (visW - (3 * w1char + 2 * padchar)) / 2;
			y = System.Math.Max(12, (cmdY - h1char) / 2);
		}
		if (GameCanvas.isTouch && visW >= 320)
		{
			if (Main.isPC)
			{
				if (left != null)
				{
					left.x = GameCanvas.getSafeLeftPad();
					left.y = cmdY;
				}
				if (center != null)
				{
					center.x = visW / 2 - btnW / 2;
					center.y = cmdY;
				}
			}
			if (right != null)
			{
				right.x = GameCanvas.getSafeRightX(btnW);
				right.y = cmdY;
			}
		}
	}

	public void RecalculateLayout()
	{
		layoutCards();
	}

	public static SelectCharScr gI()
	{
		if (instance == null)
		{
			instance = new SelectCharScr();
		}
		return instance;
	}

	public void initSelectChar()
	{
		name = new string[3];
		parthead = new int[3];
		partleg = new int[3];
		partbody = new int[3];
		partWp = new int[3];
		level = new int[3];
		phai = new string[3];
		gender = new sbyte[3];
		if (GameCanvas.isTouch)
		{
			indexSelect = ((!Main.isPC) ? (-1) : 0);
		}
		else
		{
			indexSelect = 0;
		}
		GameScr.gI().readPart();
		SmallImage.init();
	}

	protected void doSelect()
	{
		if (Main.isPC && (indexSelect < 0 || indexSelect >= 3))
		{
			indexSelect = 0;
		}
		if (name[indexSelect] != null)
		{
			 nameSelect = this.name[this.indexSelect];
			Service.gI().selectCharToPlay(name[indexSelect]);
			GameCanvas.isLoading = true;
		}
		else
		{
			CreateCharScr.gI().switchToMe();
		}
	}

	public override void updateKey()
	{
		base.updateKey();
		if (GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[25] || GameCanvas.keyPressedz[22] || (Main.isPC && GameCanvas.keyPressedz[19]))
		{
			indexSelect++;
			if (indexSelect >= 3)
			{
				indexSelect = 0;
			}
			Out.println("update key");
		}
		if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[Main.isPC ? 24 : 25] || GameCanvas.keyPressedz[23] || (Main.isPC && GameCanvas.keyPressedz[18]))
		{
			indexSelect--;
			if (indexSelect < 0)
			{
				indexSelect = 2;
			}
		}
		int totalCardsW = 3 * w1char + 2 * padchar;
		if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, totalCardsW, h1char))
		{
			int num = (GameCanvas.px - x) / (w1char + padchar);
			if (num > 2)
			{
				num = 2;
			}
			if (num < 0)
			{
				num = 0;
			}
			indexSelect = num;
		}
		if (GameCanvas.isPointerJustRelease)
		{
			if (GameCanvas.isPointerHoldIn(x, y, totalCardsW, h1char))
			{
				waitToPerform = 5;
				Sound.play(Sound.MBClick, 0.4f);
			}
			else if (!Main.isPC)
			{
				indexSelect = -1;
			}
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	public override void update()
	{
		GameScr.cmx++;
		if (GameScr.cmx > GameCanvas.w * 3 + 100)
		{
			GameScr.cmx = 100;
		}
		updateOpen();
		if (waitToPerform > 0)
		{
			waitToPerform--;
			if (waitToPerform == 0 && indexSelect >= 0)
			{
				doSelect();
			}
		}
	}

	public override void switchToMe()
	{   
		Handle.Stop();
		LoginScr.isAutoLogin = false;
		layoutCards();
		base.switchToMe();
		for (int i = 0; i < name.Length; i++)
		{
			if (name[i] != null)
			{
				isNullChar = false;
				break;
			}
		}
		if (isNullChar)
		{
			CreateCharScr.gI().switchToMe();
		}
	}

	public override void paint(mGraphics g)
	{
		GameCanvas.paintBGGameScr(g);
		for (int i = 0; i < 3; i++)
		{
			if (indexSelect == i)
			{
				GameCanvas.paintz.paintFrameInsideSelected(x + i * (w1char + padchar), y, w1char, h1char, g);
			}
			else
			{
				GameCanvas.paintz.paintFrameInside(x + i * (w1char + padchar), y, w1char, h1char, g);
			}
			GameCanvas.paintz.paintFrameBorder(x + i * (w1char + padchar), y, w1char, h1char, g);
		}
		for (int j = 0; j < 3; j++)
		{
			if (name[j] == null)
			{
				continue;
			}
			Part part = GameScr.parts[parthead[j]];
			Part part2 = GameScr.parts[partleg[j]];
			Part part3 = GameScr.parts[partbody[j]];
			Part part4 = GameScr.parts[partWp[j]];
			if (part.pi == null || part.pi.Length < 8)
			{
				part = Char.getMyChar().getDefaultHead(gender[j]);
			}
			else
			{
				for (int k = 0; k < part.pi.Length; k++)
				{
					if (part.pi[k] == null || !SmallImage.isExitsImage(part.pi[k].id))
					{
						part = Char.getMyChar().getDefaultHead(gender[j]);
						break;
					}
				}
			}
			int cardX = x + j * (w1char + padchar);
			int num = cardX + w1char / 2;
			int num2 = 0;
			int hName = System.Math.Max(11, mFont.tahoma_8b.getHeight());
			int hLv = System.Math.Max(9, mFont.tahoma_7b_white.getHeight());
			int hPhai = System.Math.Max(9, mFont.tahoma_7_yellow.getHeight());
			if (!GameCanvas.isTouch)
			{
				num2 = y + h1char / 2 + 16;
				SmallImage.drawSmallImage(g, part4.pi[Char.CharInfo[0][3][0]].id, num + Char.CharInfo[0][3][1] + part4.pi[Char.CharInfo[0][3][0]].dx, num2 - Char.CharInfo[0][3][2] + part4.pi[Char.CharInfo[0][3][0]].dy, 0, 0);
				SmallImage.drawSmallImage(g, part2.pi[Char.CharInfo[0][1][0]].id, num + Char.CharInfo[0][1][1] + part2.pi[Char.CharInfo[0][1][0]].dx, num2 - Char.CharInfo[0][1][2] + part2.pi[Char.CharInfo[0][1][0]].dy, 0, 0);
				SmallImage.drawSmallImage(g, part3.pi[Char.CharInfo[0][2][0]].id, num + Char.CharInfo[0][2][1] + part3.pi[Char.CharInfo[0][2][0]].dx, num2 - Char.CharInfo[0][2][2] + part3.pi[Char.CharInfo[0][2][0]].dy, 0, 0);
				SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num + Char.CharInfo[0][0][1] + part.pi[Char.CharInfo[0][0][0]].dx, num2 - Char.CharInfo[0][0][2] + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
				if (indexSelect == j)
				{
					int ntGap = 3;
					int ntPhaiY = y - 10 - hPhai;
					int ntLvY = ntPhaiY - ntGap - hLv;
					int ntNameY = ntLvY - ntGap - hName;
					mFont.tahoma_8b.drawString(g, mResources.CHARINGFO[0] + ": " + name[j], GameCanvas.hw, ntNameY, mFont.CENTER);
					mFont.tahoma_7b_white.drawString(g, mResources.CHARINGFO[1] + ": " + level[j], GameCanvas.hw, ntLvY, mFont.CENTER, mFont.tahoma_7b_blue);
					mFont.tahoma_7_yellow.drawString(g, phai[j], GameCanvas.hw, ntPhaiY, mFont.CENTER, mFont.tahoma_7b_blue);
				}
			}
			else
			{
				int lineGap = (h1char >= 110) ? 4 : 2;
				int bottomPad = (h1char >= 110) ? 14 : 8;
				int phaiY = y + h1char - bottomPad - hPhai;
				int lvY = phaiY - lineGap - hLv;
				int nameY = lvY - lineGap - hName;
				int dividerY = nameY - 5;
				num2 = dividerY - 6;
				SmallImage.drawSmallImage(g, part4.pi[Char.CharInfo[0][3][0]].id, num + Char.CharInfo[0][3][1] + part4.pi[Char.CharInfo[0][3][0]].dx, num2 - Char.CharInfo[0][3][2] + part4.pi[Char.CharInfo[0][3][0]].dy, 0, 0);
				SmallImage.drawSmallImage(g, part2.pi[Char.CharInfo[0][1][0]].id, num + Char.CharInfo[0][1][1] + part2.pi[Char.CharInfo[0][1][0]].dx, num2 - Char.CharInfo[0][1][2] + part2.pi[Char.CharInfo[0][1][0]].dy, 0, 0);
				SmallImage.drawSmallImage(g, part3.pi[Char.CharInfo[0][2][0]].id, num + Char.CharInfo[0][2][1] + part3.pi[Char.CharInfo[0][2][0]].dx, num2 - Char.CharInfo[0][2][2] + part3.pi[Char.CharInfo[0][2][0]].dy, 0, 0);
				SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num + Char.CharInfo[0][0][1] + part.pi[Char.CharInfo[0][0][0]].dx, num2 - Char.CharInfo[0][0][2] + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
				int divInset = System.Math.Min(10, w1char / 6);
				if (indexSelect == j)
				{
					g.setColor(Paint.OBSIDIAN_GOLD_BRIGHT, 0.55f);
				}
				else
				{
					g.setColor(Paint.OBSIDIAN_GOLD_BORDER, 0.30f);
				}
				g.fillRect(cardX + divInset, dividerY, w1char - divInset * 2, 1);
				g.setClip(cardX + 4, y + 4, w1char - 8, h1char - 8);
				mFont.tahoma_8b.drawString(g, name[j], num, nameY, mFont.CENTER);
				mFont.tahoma_7b_white.drawString(g, mResources.CHARINGFO[1] + ": " + level[j], num, lvY, mFont.CENTER);
				if (w1char >= 44 && !string.IsNullOrEmpty(phai[j]))
				{
					mFont.tahoma_7_yellow.drawString(g, phai[j], num, phaiY, mFont.CENTER);
				}
				g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
			}
		}
		base.paint(g);
	}

	public void updateOpen()
	{
		if (isstarOpen)
		{
			if (moveUp > -1)
			{
				moveUp -= 4;
			}
			if (moveDow < GameCanvas.h)
			{
				moveDow += 4;
			}
		}
	}

	public void perform(int idAction, object p)
	{
		switch (idAction)
		{
		case 1000:
			doSelect();
			break;
		case 1001:
			Session_ME.gI().close();
			GameCanvas.instance.resetToLoginScr();
			break;
		}
	}
}
