namespace W1
{
public class MsgDlg : Dialog
{
	public const int FRAME_S_W = 230;
	public const int FRAME_S_MIN_H = 85;
	public const int FRAME_S_MAX_H = 145;

	public string[] info;

	public bool isWait;

	public int timeShow;

	private int h;

	private int padLeft;

	public bool isPaintBlackBg;

	public bool isIpad;

	public MsgDlg()
	{
		padLeft = 60;
	}

	private static int getDialogW()
	{
		int visW = GameCanvas.getVisibleWidth();
		return System.Math.Min(FRAME_S_W, System.Math.Max(150, visW - 16));
	}

	private void computeHeight()
	{
		int lines = (this.info != null) ? this.info.Length : 1;
		int lineH = mFont.tahoma_8b.getHeight();
		int rawH = lines * lineH + (isWait ? 44 : 34);
		if (rawH < FRAME_S_MIN_H) rawH = FRAME_S_MIN_H;
		if (rawH > FRAME_S_MAX_H && lines <= 7) rawH = FRAME_S_MAX_H;
		int maxScreenH = System.Math.Max(FRAME_S_MIN_H, GameCanvas.getCmdBarY() - 12);
		if (rawH > maxScreenH) rawH = maxScreenH;
		h = rawH;
	}

	public void pleasewait()
	{
		setInfo(mResources.PLEASEWAIT, null, null, null);
		isWait = true;
		timeShow = 250;
		computeHeight();
		GameCanvas.currentDialog = this;
	}

	public override void show()
	{
		GameCanvas.currentDialog = this;
	}

	public void setInfo(string info, Command left, Command center, Command right)
	{
		int dlgW = getDialogW();
		this.info = mFont.tahoma_8b.splitFontArray(info ?? string.Empty, dlgW - 24);
		base.left = left;
		base.center = center;
		base.right = right;
		int cmdY = GameCanvas.getCmdBarY();
		int visW = GameCanvas.getVisibleWidth();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		bool hasCenterBtn = center != null && !string.IsNullOrEmpty(center.caption);
		if (hasCenterBtn)
		{
			base.center.x = visW / 2 - btnW / 2;
			base.center.y = cmdY;
			if (left != null)
			{
				base.left.x = System.Math.Max(GameCanvas.getSafeLeftPad(), visW / 2 - btnW - 44);
				base.left.y = cmdY;
			}
			if (right != null)
			{
				base.right.x = System.Math.Min(GameCanvas.getSafeRightX(btnW), visW / 2 + 44);
				base.right.y = cmdY;
			}
		}
		else
		{
			if (center != null)
			{
				base.center.x = visW / 2 - btnW / 2;
				base.center.y = cmdY;
			}
			if (left != null)
			{
				base.left.x = System.Math.Max(GameCanvas.getSafeLeftPad(), visW / 2 - btnW - 8);
				base.left.y = cmdY;
			}
			if (right != null)
			{
				base.right.x = System.Math.Min(GameCanvas.getSafeRightX(btnW), visW / 2 + 8);
				base.right.y = cmdY;
			}
		}
		isWait = false;
		timeShow = 0;
		computeHeight();
	}

	public void RecalculateLayout()
	{
		int cmdY = GameCanvas.getCmdBarY();
		int visW = GameCanvas.getVisibleWidth();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		bool hasCenterBtn = base.center != null && !string.IsNullOrEmpty(base.center.caption);
		if (hasCenterBtn)
		{
			base.center.x = visW / 2 - btnW / 2;
			base.center.y = cmdY;
			if (base.left != null)
			{
				base.left.x = System.Math.Max(GameCanvas.getSafeLeftPad(), visW / 2 - btnW - 44);
				base.left.y = cmdY;
			}
			if (base.right != null)
			{
				base.right.x = System.Math.Min(GameCanvas.getSafeRightX(btnW), visW / 2 + 44);
				base.right.y = cmdY;
			}
		}
		else
		{
			if (base.center != null)
			{
				base.center.x = visW / 2 - btnW / 2;
				base.center.y = cmdY;
			}
			if (base.left != null)
			{
				base.left.x = System.Math.Max(GameCanvas.getSafeLeftPad(), visW / 2 - btnW - 8);
				base.left.y = cmdY;
			}
			if (base.right != null)
			{
				base.right.x = System.Math.Min(GameCanvas.getSafeRightX(btnW), visW / 2 + 8);
				base.right.y = cmdY;
			}
		}
		computeHeight();
	}

	public void setInfoIpad(string info, Command left, Command center, Command right, bool isIpad)
	{
		int dlgW = getDialogW();
		this.info = mFont.tahoma_8b.splitFontArray(info ?? string.Empty, dlgW - 24);
		base.left = left;
		base.center = center;
		base.right = right;
		isWait = false;
		timeShow = 0;
		computeHeight();
		this.isIpad = isIpad;
	}

	public override void paint(mGraphics g)
	{
		if (isIpad)
		{
			g.setColor(0);
			g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
			GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.hh, g, false);
			mFont.tahoma_7b_yellow.drawString(g, mResources.PLEASEWAIT, GameCanvas.hw, GameCanvas.hh + mFont.tahoma_7b_yellow.getHeight(), 2);
		}
		else
		{
			computeHeight();
			int visW = GameCanvas.getVisibleWidth();
			int dlgW = getDialogW();
			int dlgX = (visW - dlgW) / 2;
			int cmdY = GameCanvas.getCmdBarY();
			int dlgY = System.Math.Max(8, cmdY - h - 20);

			GameCanvas.paintz.paintFrame(dlgX, dlgY, dlgW, h, g);
			int lineCount = (info != null) ? info.Length : 0;
			int lineH = mFont.tahoma_8b.getHeight();
			int centerX = dlgX + dlgW / 2;
			int textStartY = dlgY + (h - lineCount * lineH) / 2;
			if (isWait)
			{
				textStartY += 9;
				GameCanvas.paintShukiren(centerX, textStartY - 14, g, false);
			}
			for (int i = 0; i < lineCount; i++)
			{
				mFont.tahoma_8b.drawString(g, info[i], centerX, textStartY + i * lineH, mFont.CENTER);
			}
		}
		base.paint(g);
	}

	public override void update()
	{
		if (timeShow > 0)
		{
			timeShow--;
			if (timeShow == 1)
			{
				GameCanvas.endDlg();
				timeShow = 0;
			}
		}
		base.update();
	}
}

}
