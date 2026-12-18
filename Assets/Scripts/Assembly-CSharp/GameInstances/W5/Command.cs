namespace W5
{
public class Command
{
	public string caption;

	public string[] subCaption;

	public ActionChat actionChat;

	public IActionListener actionListener;

	public int idAction;

	public Image back;

	public Image focus;

	public Image img;

	public int x;

	public int y;

	public int w = mScreen.cmdW;

	public int h = mScreen.cmdH;

	private int lenCaption;

	private bool isFocus;

	public object p;

	public Command(string caption, IActionListener actionListener, int action, object p, int x, int y)
	{
		this.caption = caption;
		idAction = action;
		this.actionListener = actionListener;
		this.p = p;
		this.x = x;
		this.y = y;
		w = mScreen.cmdW;
		h = mScreen.cmdH;
		back = null;
		focus = null;
	}

	public Command()
	{
	}

	public Command(string caption)
	{
		this.caption = caption;
	}

	public Command(string caption, IActionListener actionListener, int action, object p)
	{
		this.caption = caption;
		idAction = action;
		this.actionListener = actionListener;
		this.p = p;
	}

	public Command(string caption, int action, object p)
	{
		this.caption = caption;
		idAction = action;
		this.p = p;
	}

	public Command(string caption, int action)
	{
		this.caption = caption;
		idAction = action;
	}

	public Command(string caption, int action, int x, int y)
	{
		this.caption = caption;
		idAction = action;
		this.x = x;
		this.y = y;
	}

	public void perform(string str)
	{
		if (actionChat != null)
		{
			actionChat(str);
		}
	}

	public void setpos(int x, int y)
	{
		this.x = x;
		this.y = y;
	}

	public void performAction()
	{
		if (idAction > 0)
		{
			if (actionListener != null)
			{
				actionListener.perform(idAction, p);
			}
			else
			{
				GameScr.gI().actionPerform(idAction, p);
			}
		}
	}

	public void performAction(string str)
	{
		if (idAction > 0)
		{
			if (actionListener != null)
			{
				actionListener.perform(idAction, p);
			}
			else
			{
				GameScr.gI().actionPerform(idAction, p);
			}
		}
	}

	public void paint(mGraphics g)
	{
		if (back != null)
		{
			g.drawImage(back, x, y, 0);
		}
		if (focus != null && isFocus)
		{
			g.drawImage(focus, x, y, 0);
		}
		if (img != null)
		{
			g.drawImage(img, x + mGraphics.getImageWidth(img) / 2, y + mGraphics.getImageHeight(img) / 2, mGraphics.HCENTER | mGraphics.VCENTER);
		}
		else if (caption != string.Empty)
		{
			int bw = (w > 0) ? w : ((mScreen.cmdW > 0) ? mScreen.cmdW : 72);
			int bh = (h > 0) ? h : ((mScreen.cmdH > 0) ? mScreen.cmdH : 22);
			Paint.PaintObsidianButton(g, x, y, bw, bh, isFocus, 6);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, caption, x + bw / 2, y, bh, mFont.CENTER);
		}
	}

	public bool input()
	{
		int bw = (w > 0) ? w : ((mScreen.cmdW > 0) ? mScreen.cmdW : 72);
		int bh = (h > 0) ? h : ((mScreen.cmdH > 0) ? mScreen.cmdH : 22);
		if (GameCanvas.isPointerHoldIn(x - 3, y - 3, bw + 6, bh + 6))
		{
			isFocus = GameCanvas.isPointerDown;
			if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				isFocus = false;
				Sound.play(Sound.MBClick, 0.5f);
				return true;
			}
		}
		else
		{
			isFocus = false;
		}
		return false;
	}

	public bool isPosCmd()
	{
		if (x > 0 && y > 0)
		{
			return true;
		}
		return false;
	}

	public void updatePointer()
	{
		if (isPosCmd() && input())
		{
			performAction();
			GameCanvas.isPointerDown = false;
			isFocus = false;
		}
	}
}

}