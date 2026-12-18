using System;

public class CreateCharScr : mScreen, IActionListener
{

    public new sealed class __TabState
    {
        public CreateCharScr instance;
        public TField tAddName;
        public int indexGender;
        public int indexHair;
        public int selected;
        public int popupW;
        public int popupH;
        public int popupX;
        public int popupY;
        public int[][] hairID;
        public int[] defaultLeg;
        public int[] defaultBody;
    }

    private static void _InitTabState(__TabState s)
    {
        s.hairID = new int[2][]
	{
		new int[4] { 11, 26, 27, 28 },
		new int[4] { 2, 23, 24, 25 }
	};
        s.defaultLeg = new int[2] { 9, 0 };
        s.defaultBody = new int[2] { 10, 1 };
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_CreateCharScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_CreateCharScr = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref CreateCharScr instance => ref _S.instance;
    public static ref TField tAddName => ref _S.tAddName;
    public static ref int indexGender => ref _S.indexGender;
    public static ref int indexHair => ref _S.indexHair;
    public static ref int selected => ref _S.selected;
    public static ref int popupW => ref _S.popupW;
    public static ref int popupH => ref _S.popupH;
    public static ref int popupX => ref _S.popupX;
    public static ref int popupY => ref _S.popupY;
    private static ref int[][] hairID => ref _S.hairID;
    private static ref int[] defaultLeg => ref _S.defaultLeg;
    private static ref int[] defaultBody => ref _S.defaultBody;

	private Command cmdGender;

	private Command cmdHair;

	private int curIndex;

	private void updateLayoutFrameM()
	{
		if (GameCanvas.w == 128)
		{
			popupW = 128;
			popupH = 120;
			popupX = (GameCanvas.w - 128) / 2;
			popupY = 0;
		}
		else
		{
			// Khung M chuẩn OCD: 200 x 210 px
			popupW = 200;
			popupH = 210;
			int visW = GameCanvas.getVisibleWidth();
			int cmdY = GameCanvas.getCmdBarY();
			int maxH = System.Math.Max(175, cmdY - 6);
			if (popupH > maxH) popupH = maxH;
			popupX = (visW - popupW) / 2;
			popupY = System.Math.Max(4, (cmdY - popupH) / 2);
		}
		if (tAddName != null)
		{
			tAddName.width = (GameCanvas.w == 128) ? 60 : 144;
			tAddName.x = popupX + (popupW - tAddName.width) / 2;
			tAddName.y = popupY + 86;
		}
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		if (cmdGender != null)
		{
			cmdGender.x = popupX + (popupW - btnW) / 2;
			cmdGender.y = popupY + 124;
		}
		if (cmdHair != null)
		{
			cmdHair.x = popupX + (popupW - btnW) / 2;
			cmdHair.y = popupY + 158;
		}
	}

	public CreateCharScr()
	{
		indexGender = 1;
		tAddName = new TField();
		tAddName.name = mResources.CHARNAME;
		tAddName.height = 26;
		tAddName.isFocus = true;
		tAddName.setIputType(TField.INPUT_TYPE_ANY);
		indexGender = 1;
		indexHair = 0;
		center = new Command(mResources.NEWCHAR, this, 8000, null);
		left = new Command(mResources.BACK, this, 8001, null);
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		cmdGender = new Command(string.Empty, this, 8002, null, 0, 0);
		cmdHair = new Command(string.Empty, this, 8003, null, 0, 0);
		updateLayoutFrameM();
		right = tAddName.cmdClear;
	}

	public void RecalculateLayout()
	{
		updateLayoutFrameM();
	}

	public static CreateCharScr gI()
	{
		if (instance == null)
		{
			instance = new CreateCharScr();
		}
		return instance;
	}

	public override void switchToMe()
	{
		updateLayoutFrameM();
		indexGender = GameCanvas.gameTick % 2;
		indexHair = GameCanvas.gameTick % 4;
		base.switchToMe();
	}

	public override void keyPress(int keyCode)
	{
		tAddName.keyPressed(keyCode);
	}

	public override void update()
	{
		GameScr.cmx++;
		if (GameScr.cmx > GameCanvas.w * 3 + 100)
		{
			GameScr.cmx = 100;
		}
		if (GameCanvas.isTouch && GameCanvas.w >= 320)
		{
			int cmdY = GameCanvas.getCmdBarY();
			int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
			if (left != null)
			{
				left.x = GameCanvas.getSafeLeftPad();
				left.y = cmdY;
			}
			if (center != null)
			{
				center.x = GameCanvas.getVisibleWidth() / 2 - btnW / 2;
				center.y = cmdY;
			}
			if (right != null)
			{
				right.x = GameCanvas.getSafeRightX(btnW);
				right.y = cmdY;
			}
		}
		if (cmdHair != null)
		{
			cmdHair.updatePointer();
		}
		if (cmdGender != null)
		{
			cmdGender.updatePointer();
		}
	}

	public override void updateKey()
	{
		if (GameCanvas.keyPressedz[Key.NUM2] || (Main.isPC && GameCanvas.keyPressedz[24]))
		{
			selected--;
			if (selected < 0)
			{
				selected = mResources.MENUNEWCHAR.Length - 1;
			}
		}
		if (GameCanvas.keyPressedz[Key.NUM8] || (Main.isPC && (GameCanvas.keyPressedz[25] || GameCanvas.keyPressedz[32])))
		{
			selected++;
			if (selected >= mResources.MENUNEWCHAR.Length)
			{
				selected = 0;
			}
		}
		if (GameCanvas.isTouch && GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(tAddName.x, tAddName.y, tAddName.width, tAddName.getVisualHeight()))
		{
			selected = 0;
		}
		if (Main.isPC && tAddName != null)
		{
			tAddName.isFocus = (selected == 0);
		}
		if (selected == 0)
		{
			right = Main.isPC ? tAddName.cmdClear : null;
			tAddName.update();
		}
		if (selected == 1)
		{
			if (GameCanvas.keyPressedz[Key.NUM4] || (Main.isPC && (GameCanvas.keyPressedz[23] || GameCanvas.keyPressedz[18])))
			{
				indexGender--;
				if (indexGender < 0)
				{
					indexGender = mResources.MENUGENDER.Length - 1;
				}
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || (Main.isPC && (GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[19])))
			{
				indexGender++;
				if (indexGender > mResources.MENUGENDER.Length - 1)
				{
					indexGender = 0;
				}
			}
			right = null;
		}
		if (selected == 2)
		{
			if (GameCanvas.keyPressedz[Key.NUM4] || (Main.isPC && (GameCanvas.keyPressedz[23] || GameCanvas.keyPressedz[18])))
			{
				indexHair--;
				if (indexHair < 0)
				{
					indexHair = mResources.HAIR_STYLE[0].Length - 1;
				}
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || (Main.isPC && (GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[19])))
			{
				indexHair++;
				if (indexHair > mResources.HAIR_STYLE[0].Length - 1)
				{
					indexHair = 0;
				}
			}
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(tAddName.x - 4, tAddName.y - 2, tAddName.width + 8, mScreen.ITEM_HEIGHT + 4))
		{
			selected = 0;
		}
		base.updateKey();
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	public override void paint(mGraphics g)
	{
		int num = 0;
		try
		{
			GameCanvas.paintBGGameScr(g);
			updateLayoutFrameM();
			num = 1;
			GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
			// Header tiêu đề chuẩn OCD đồng nhất
			string headerTitle = mResources.NEWCHAR;
			int titleW = mFont.tahoma_8b.getWidth(headerTitle) + 24;
			int titleX = popupX + (popupW - titleW) / 2;
			int titleY = popupY + 5;
			g.setColor(Paint.COLORDARK);
			g.fillRoundRect(titleX, titleY, titleW, 22, 6, 6);
			g.setColor(Paint.COLORBORDER);
			g.drawRoundRect(titleX, titleY, titleW, 22, 6, 6);
			mFont.tahoma_8b.drawStringVCenter(g, headerTitle, popupX + popupW / 2, titleY, 22, mFont.CENTER);

			int num2 = 34;
			if (GameCanvas.w == 128)
			{
				num2 = 20;
			}
			num = 2;
			int num3 = hairID[indexGender][indexHair];
			int num4 = defaultLeg[indexGender];
			int num5 = defaultBody[indexGender];
			num = 3;
			Part part = GameScr.parts[num3];
			Part part2 = GameScr.parts[num4];
			Part part3 = GameScr.parts[num5];
			int num6 = popupX + popupW / 2;
			int num7 = popupY + 72;
			num = 4;
			SmallImage.drawSmallImage(g, part2.pi[Char.CharInfo[0][1][0]].id, num6 + Char.CharInfo[0][1][1] + part2.pi[Char.CharInfo[0][1][0]].dx, num7 - Char.CharInfo[0][1][2] + part2.pi[Char.CharInfo[0][1][0]].dy, 0, 0);
			SmallImage.drawSmallImage(g, part3.pi[Char.CharInfo[0][2][0]].id, num6 + Char.CharInfo[0][2][1] + part3.pi[Char.CharInfo[0][2][0]].dx, num7 - Char.CharInfo[0][2][2] + part3.pi[Char.CharInfo[0][2][0]].dy, 0, 0);
			SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num6 + Char.CharInfo[0][0][1] + part.pi[Char.CharInfo[0][0][0]].dx, num7 - Char.CharInfo[0][0][2] + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
			num = 5;
			if (!GameCanvas.isTouch)
			{
				for (int i = 0; i < mResources.MENUNEWCHAR.Length; i++)
				{
					int num8 = ((i > 0) ? (-5) : 0);
					if (selected == i)
					{
						SmallImage.drawSmallImage(g, 989, popupX + 10 + ((GameCanvas.gameTick % 7 > 3) ? 1 : 0), popupY + 76 + i * num2 + num8, 2, StaticObj.VCENTER_HCENTER);
						SmallImage.drawSmallImage(g, 989, popupX + popupW - 15 - ((GameCanvas.gameTick % 7 > 3) ? 1 : 0), popupY + 76 + i * num2 + num8, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			num = 6;
			num = 7;
			if (GameCanvas.isTouch)
			{
				cmdGender.caption = mResources.MENUGENDER[indexGender];
				cmdGender.paint(g);
				cmdHair.caption = mResources.HAIR_STYLE[indexGender][indexHair];
				cmdHair.paint(g);
			}
			else
			{
				GameCanvas.paintz.paintFrameBorder(cmdGender.x, cmdGender.y, cmdGender.w, cmdGender.h, g);
				if (selected == 1)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(cmdGender.x, cmdGender.y, cmdGender.w, cmdGender.h);
					GameCanvas.paintz.paintFrameBorder(cmdGender.x, cmdGender.y, cmdGender.w, cmdGender.h, g);
				}
				GameCanvas.paintz.paintFrameBorder(cmdHair.x, cmdHair.y, cmdHair.w, cmdHair.h, g);
				if (selected == 2)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(cmdHair.x, cmdHair.y, cmdHair.w, cmdHair.h);
					GameCanvas.paintz.paintFrameBorder(cmdHair.x, cmdHair.y, cmdHair.w, cmdHair.h, g);
				}
				mFont.tahoma_7b_white.drawString(g, mResources.MENUGENDER[indexGender], popupX + 85, popupY + 66 + num2, mFont.CENTER);
				mFont.tahoma_7b_white.drawString(g, mResources.HAIR_STYLE[indexGender][indexHair], popupX + 85, popupY + 66 + 2 * num2, mFont.CENTER);
			}
			tAddName.x = popupX + popupW / 2 - tAddName.width / 2;
			tAddName.y = popupY + 62;
			tAddName.title_Null = mResources.CHARNAME;
			tAddName.paint(g);
			base.paint(g);
			g.setColor(0);
		}
		catch (Exception)
		{
			Out.println("CreateCharScr.paint(): " + num);
		}
	}

	public void perform(int idAction, object p)
	{
		switch (idAction)
		{
		case 8000:
			Service.gI().createChar(tAddName.getText(), indexGender, hairID[indexGender][indexHair]);
			break;
		case 8001:
			if (SelectCharScr.gI().isNullChar)
			{
				GameCanvas.selectsvScr.switchToMe();
			}
			else
			{
				SelectCharScr.gI().switchToMe();
			}
			break;
		case 8002:
			curIndex = 1;
			selected = 1;
			if (curIndex == selected)
			{
				indexGender--;
				if (indexGender < 0)
				{
					indexGender = mResources.MENUGENDER.Length - 1;
				}
			}
			break;
		case 8003:
			curIndex = 2;
			selected = 2;
			if (curIndex == selected)
			{
				indexHair++;
				if (indexHair > mResources.HAIR_STYLE[0].Length - 1)
				{
					indexHair = 0;
				}
			}
			break;
		}
	}
}
