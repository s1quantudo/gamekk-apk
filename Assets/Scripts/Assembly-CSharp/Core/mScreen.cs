public class mScreen
{

    public sealed class __TabState
    {
        public int ITEM_HEIGHT;
        public int cmdW;
        public int cmdH;
        public int keyTouch;
    }

    private static void _InitTabState(__TabState s)
    {
        s.keyTouch = -1;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_mScreen;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_mScreen = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public Command left;

	public Command center;

	public Command right;

	public Command cmdClose;
    public static ref int ITEM_HEIGHT => ref _S.ITEM_HEIGHT;
    public static ref int cmdW => ref _S.cmdW;
    public static ref int cmdH => ref _S.cmdH;
    public static ref int keyTouch => ref _S.keyTouch;

	public static int height;

	public static int width;

	public virtual void switchToMe()
	{
		GameCanvas.clearKeyPressed();
		GameCanvas.clearKeyHold();
		if (GameCanvas.currentScreen != null)
		{
			GameCanvas.currentScreen.unLoad();
		}
		GameCanvas.currentScreen = this;
	}

	public virtual void unLoad()
	{
	}

	public static void initPos()
	{
		if (GameCanvas.isTouch)
		{
			cmdH = 22;
		}
		else
		{
			cmdH = 24;
		}
	}

	public virtual void keyPress(int keyCode)
	{
	}

	public virtual void update()
	{
	}

	public virtual void updateKey()
	{
		if (GameCanvas.keyPressedz[5] || getCmdPointerLast(GameCanvas.currentScreen.center))
		{
			GameCanvas.keyPressedz[5] = false;
			keyTouch = -1;
			GameCanvas.isPointerJustRelease = false;
			if (center != null)
			{
				center.performAction();
			}
			Sound.play(Sound.MBClick, 0.5f);
		}
		if (GameCanvas.keyPressedz[12] || getCmdPointerLast(GameCanvas.currentScreen.left))
		{
			GameCanvas.keyPressedz[12] = false;
			keyTouch = -1;
			GameCanvas.isPointerJustRelease = false;
			if (ChatTextField.gI().isShow)
			{
				if (ChatTextField.gI().left != null)
				{
					ChatTextField.gI().left.performAction();
				}
			}
			else if (left != null)
			{
				left.performAction();
			}
			Sound.play(Sound.MBClick, 0.5f);
		}
		if (!GameCanvas.keyPressedz[13] && !getCmdPointerLast(GameCanvas.currentScreen.right))
		{
			return;
		}
		GameCanvas.keyPressedz[13] = false;
		keyTouch = -1;
		GameCanvas.isPointerJustRelease = false;
		Sound.play(Sound.MBClick, 0.5f);
		if (ChatTextField.gI().isShow)
		{
			if (ChatTextField.gI().right != null)
			{
				ChatTextField.gI().right.performAction();
			}
		}
		else if (right != null)
		{
			right.performAction();
		}
	}

	public static bool getCmdPointerLast(Command cmd)
	{
		if (cmd == null)
		{
			return false;
		}
		if (cmd.x != 0 && cmd.y != 0)
		{
			return cmd.input();
		}
		int btnW = GameCanvas.getCmdButtonW();
		int btnH = GameCanvas.getCmdButtonH();
		int cmdY = GameCanvas.getCmdBarY();
		int leftX = GameCanvas.getSafeLeftPad();
		int centerX = GameCanvas.getVisibleWidth() / 2 - btnW / 2;
		int rightX = GameCanvas.getSafeRightX(btnW);
		if (GameCanvas.currentDialog != null)
		{
			if (GameCanvas.currentDialog.center != null && GameCanvas.isPointerHoldIn(centerX - 4, cmdY - 4, btnW + 8, btnH + 8))
			{
				keyTouch = 1;
				if (cmd == GameCanvas.currentDialog.center && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					return true;
				}
			}
			if (GameCanvas.currentDialog.left != null && GameCanvas.isPointerHoldIn(leftX - 4, cmdY - 4, btnW + 8, btnH + 8))
			{
				keyTouch = 0;
				if (cmd == GameCanvas.currentDialog.left && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					return true;
				}
			}
			if (GameCanvas.currentDialog.right != null && GameCanvas.isPointerHoldIn(rightX - 4, cmdY - 4, btnW + 8, btnH + 8))
			{
				keyTouch = 2;
				if ((cmd == GameCanvas.currentDialog.right || cmd == ChatTextField.gI().right) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					return true;
				}
			}
		}
		else
		{
			GameScr gsCur = GameCanvas.currentScreen as GameScr;
			if (gsCur != null && gsCur.isPortraitHideMapCmdBar() && ChatPopup.currentMultilineChatPopup == null && !ChatTextField.gI().isShow)
			{
				return false;
			}
			if (cmd == GameCanvas.currentScreen.left && GameCanvas.isPointerHoldIn(leftX - 4, cmdY - 4, btnW + 8, btnH + 8))
			{
				keyTouch = 0;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					return true;
				}
			}
			if (cmd == GameCanvas.currentScreen.right && GameCanvas.isPointerHoldIn(rightX - 4, cmdY - 4, btnW + 8, btnH + 8))
			{
				keyTouch = 2;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					return true;
				}
			}
			if ((cmd == GameCanvas.currentScreen.center || ChatPopup.currentMultilineChatPopup != null) && GameCanvas.isPointerHoldIn(centerX - 4, cmdY - 4, btnW + 8, btnH + 8))
			{
				keyTouch = 1;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual void paint(mGraphics g)
	{
		Scroll.FlushPendingScrollbar(g);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h + 1);
		if (ChatPopup.currentMultilineChatPopup != null)
		{
			GameCanvas.paintz.paintCmdBar(g, null, ChatPopup.currentMultilineChatPopup.cmdNextLine, null);
		}
		else if (ChatTextField.gI().isShow)
		{
			GameCanvas.paintz.paintCmdBar(g, ChatTextField.gI().left, ChatTextField.gI().center, ChatTextField.gI().right);
		}
		else if (GameCanvas.currentDialog == null && !GameCanvas.menu.showMenu)
		{
			GameScr gsCur = GameCanvas.currentScreen as GameScr;
			if (gsCur == null || !gsCur.isPortraitHideMapCmdBar())
			{
				GameCanvas.paintz.paintCmdBar(g, left, center, right);
			}
		}
	}
}
