namespace W2
{
public class InputDlg : Dialog
{
	public const int FRAME_S_W = 230;
	public const int FRAME_S_MIN_H = 85;
	public const int FRAME_S_MAX_H = 145;

	protected string[] info;

	public TField tfInput;

	private int padLeft;

	public InputDlg()
	{
		padLeft = 40;
		tfInput = new TField();
		tfInput.height = mScreen.ITEM_HEIGHT + 2;
		tfInput.isFocus = true;
		right = tfInput.cmdClear;
		updateLayout();
	}

	private void updateLayout()
	{
		int visW = GameCanvas.getVisibleWidth();
		int dlgW = System.Math.Min(FRAME_S_W, System.Math.Max(156, visW - 16));
		int dlgX = (visW - dlgW) / 2;
		int lines = (info != null && info.Length > 0) ? info.Length : 1;
		int lineH = mFont.tahoma_8b.getHeight();
		int dlgH = System.Math.Clamp(56 + lines * lineH, FRAME_S_MIN_H, FRAME_S_MAX_H);
		int cmdY = GameCanvas.getCmdBarY();
		int dlgY = System.Math.Max(8, cmdY - dlgH - 20);

		padLeft = dlgX;
		tfInput.width = dlgW - 24;
		tfInput.x = dlgX + 12;
		tfInput.y = dlgY + dlgH - tfInput.getVisualHeight() - 10;
	}

	public void show(string info, Command ok, int type)
	{
		int visW = GameCanvas.getVisibleWidth();
		int dlgW = System.Math.Min(FRAME_S_W, System.Math.Max(156, visW - 16));
		tfInput.setMaxTextLenght(500);
		tfInput.setText(string.Empty);
		tfInput.setIputType(type);
		this.info = mFont.tahoma_8b.splitFontArray(info ?? string.Empty, dlgW - 24);
		left = new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null);
		center = ok;
		updateLayout();
		show();
	}

	public override void paint(mGraphics g)
	{
		int visW = GameCanvas.getVisibleWidth();
		int dlgW = System.Math.Min(FRAME_S_W, System.Math.Max(156, visW - 16));
		int dlgX = (visW - dlgW) / 2;
		int lines = (info != null && info.Length > 0) ? info.Length : 1;
		int lineH = mFont.tahoma_8b.getHeight();
		int dlgH = System.Math.Clamp(56 + lines * lineH, FRAME_S_MIN_H, FRAME_S_MAX_H);
		int cmdY = GameCanvas.getCmdBarY();
		int dlgY = System.Math.Max(8, cmdY - dlgH - 20);

		tfInput.width = dlgW - 24;
		tfInput.x = dlgX + 12;
		tfInput.y = dlgY + dlgH - tfInput.getVisualHeight() - 10;

		GameCanvas.paintz.paintInputDlg(g, dlgX, dlgY, dlgW, dlgH, info, GameCanvas.testCapcha);
		tfInput.paint(g);
		base.paint(g);
	}

	public override void keyPress(int keyCode)
	{
		tfInput.keyPressed(keyCode);
		base.keyPress(keyCode);
	}

	public override void update()
	{
		updateLayout();
		tfInput.update();
		base.update();
	}

	public override void show()
	{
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
		GameCanvas.currentDialog = this;
	}

	public void RecalculateLayout()
	{
		updateLayout();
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
	}

	public void hide()
	{
		GameCanvas.endDlg();
	}
}

}
