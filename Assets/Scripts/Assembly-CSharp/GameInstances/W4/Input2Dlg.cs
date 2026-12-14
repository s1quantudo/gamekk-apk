namespace W4
{
public class Input2Dlg : Dialog, IActionListener
{
	public const int FRAME_S_W = 230;
	public const int FRAME_S_MIN_H = 108;
	public const int FRAME_S_MAX_H = 145;

	protected string[] info;

	public TField tfInput;

	public TField tfInput2;

	private int padLeft;

	private int focus;

	private int line;

	private int titleLenght;

	public Command cmdClose = new Command(string.Empty, 1000, null);

	public Input2Dlg()
	{
		tfInput = new TField();
		tfInput2 = new TField();
	}

	private void computeFrameAndFields(out int dlgX, out int dlgY, out int dlgW, out int dlgH)
	{
		int visW = GameCanvas.getVisibleWidth();
		dlgW = System.Math.Min(FRAME_S_W, System.Math.Max(164, visW - 16));
		dlgX = (visW - dlgW) / 2;
		int lines = System.Math.Max(1, line);
		dlgH = System.Math.Clamp(92 + lines * 14, FRAME_S_MIN_H, FRAME_S_MAX_H);
		dlgY = System.Math.Max(8, GameCanvas.getCmdBarY() - dlgH - 20);

		int labelSpan = (titleLenght > 0) ? (titleLenght + 10) : 0;
		int fieldX = dlgX + 10 + labelSpan;
		int fieldW = System.Math.Max(64, dlgW - 20 - labelSpan);
		int visFieldH = tfInput.getVisualHeight();

		tfInput.x = fieldX;
		tfInput.width = fieldW;
		tfInput.height = mScreen.ITEM_HEIGHT + 2;
		tfInput.y = dlgY + dlgH - visFieldH * 2 - 13;

		tfInput2.x = fieldX;
		tfInput2.width = fieldW;
		tfInput2.height = mScreen.ITEM_HEIGHT + 2;
		tfInput2.y = dlgY + dlgH - visFieldH - 8;
		padLeft = dlgX;
	}

	public void setTitle(string title, string title2)
	{
		titleLenght = ((mFont.tahoma_8b.getWidth(title) <= mFont.tahoma_8b.getWidth(title2)) ? mFont.tahoma_8b.getWidth(title2) : mFont.tahoma_8b.getWidth(title));
		focus = 0;
		tfInput.isFocus = true;
		tfInput.title = title;
		tfInput2.title = title2;
		int dlgX, dlgY, dlgW, dlgH;
		computeFrameAndFields(out dlgX, out dlgY, out dlgW, out dlgH);
		right = Main.isPC ? tfInput.cmdClear : null;
	}

	public void show(string info, Command left, Command ok, int type1, int type2)
	{
		int visW = GameCanvas.getVisibleWidth();
		int dlgW = System.Math.Min(FRAME_S_W, System.Math.Max(164, visW - 16));
		tfInput.setText(string.Empty);
		tfInput.setIputType(type1);
		tfInput2.setText(string.Empty);
		tfInput2.setIputType(type2);
		this.info = mFont.tahoma_8b.splitFontArray(info ?? string.Empty, dlgW - 24);
		line = (this.info != null) ? this.info.Length : 1;
		int dlgX, dlgY, outW, dlgH;
		computeFrameAndFields(out dlgX, out dlgY, out outW, out dlgH);
		base.left = left;
		center = ok;
		show();
	}

	public override void paint(mGraphics g)
	{
		int dlgX, dlgY, dlgW, dlgH;
		computeFrameAndFields(out dlgX, out dlgY, out dlgW, out dlgH);
		GameCanvas.paintz.paintInputDlg(g, dlgX, dlgY, dlgW, dlgH, info, GameCanvas.testCapcha);
		if (!string.IsNullOrEmpty(tfInput.title))
		{
			mFont.tahoma_8b.drawStringVCenter(g, tfInput.title + ":", dlgX + 10, tfInput.y + 1, tfInput.getVisualHeight() - 2, mFont.LEFT);
		}
		tfInput.paint(g);
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		if (!string.IsNullOrEmpty(tfInput2.title))
		{
			mFont.tahoma_8b.drawStringVCenter(g, tfInput2.title + ":", dlgX + 10, tfInput2.y + 1, tfInput2.getVisualHeight() - 2, mFont.LEFT);
		}
		tfInput2.paint(g);
		base.paint(g);
	}

	public override void keyPress(int keyCode)
	{
		if (focus == 0)
		{
			tfInput.keyPressed(keyCode);
		}
		else
		{
			tfInput2.keyPressed(keyCode);
		}
		base.keyPress(keyCode);
	}

	public override void update()
	{
		int dlgX, dlgY, dlgW, dlgH;
		computeFrameAndFields(out dlgX, out dlgY, out dlgW, out dlgH);

		if (GameCanvas.keyPressedz[2] || (Main.isPC && GameCanvas.keyPressedz[24]))
		{
			focus = 0;
		}
		if (GameCanvas.keyPressedz[8] || (Main.isPC && GameCanvas.keyPressedz[25]))
		{
			focus = 1;
		}
		if (Main.isPC && GameCanvas.keyPressedz[32])
		{
			GameCanvas.keyPressedz[32] = false;
			focus = (focus == 0) ? 1 : 0;
		}
		if (GameCanvas.isTouch && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(tfInput.x, tfInput.y, tfInput.width, tfInput.getVisualHeight()))
			{
				focus = 0;
			}
			else if (GameCanvas.isPointerHoldIn(tfInput2.x, tfInput2.y, tfInput2.width, tfInput2.getVisualHeight()))
			{
				focus = 1;
			}
		}
		if (focus == 0)
		{
			tfInput.isFocus = true;
			tfInput2.isFocus = false;
			right = Main.isPC ? tfInput.cmdClear : null;
			tfInput.update();
		}
		else
		{
			tfInput.isFocus = false;
			tfInput2.isFocus = true;
			right = Main.isPC ? tfInput2.cmdClear : null;
			tfInput2.update();
		}
		int cmdY = GameCanvas.getCmdBarY();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		int visW = GameCanvas.getVisibleWidth();
		if (left != null)
		{
			left.x = System.Math.Max(GameCanvas.getSafeLeftPad(), visW / 2 - btnW - 44);
			left.y = cmdY;
		}
		if (center != null)
		{
			center.x = visW / 2 - btnW / 2;
			center.y = cmdY;
		}
		if (right != null)
		{
			right.x = System.Math.Min(GameCanvas.getSafeRightX(btnW), visW / 2 + 44);
			right.y = cmdY;
		}
		base.update();
	}

	public override void show()
	{
		GameCanvas.currentDialog = this;
	}

	public void hide()
	{
		GameCanvas.endDlg();
	}

	public void perform(int idAction, object p)
	{
	}
}

}
