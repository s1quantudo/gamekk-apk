public class GamePad
{
	private int xC;

	private int yC;

	private int xM;

	private int yM;

	private int xMLast;

	private int yMLast;

	private int R;

	private int r;

	private int d;

	private int xTemp;

	private int yTemp;

	private int deltaX;

	private int deltaY;

	private int delta;

	private int angle;

	private bool isGamePad;

	public GamePad()
	{
		R = 28;
	}

		public void update()
		{
			if (GameScr.isMenuCustomOpen || GameScr.isExpandTopGrid || global::TouchKeyLayout.IsEditing)
			{
				return;
			}
			if (GameCanvas.isPointerDown && !GameCanvas.isPointerJustRelease)
			{
				xTemp = GameCanvas.pxFirst;
				yTemp = GameCanvas.pyFirst;
				int modX = GameScr.getModMenuX();
				int modY = GameCanvas.getBottomSafeBaselineY() - 22;
				if (xTemp > 125 || yTemp < GameCanvas.h - 125 || Res.inRect(modX - 3, modY - 3, 58, 28, xTemp, yTemp))
				{
					return;
				}
			if (!isGamePad)
			{
				xC = (xM = xTemp);
				yC = (yM = yTemp);
			}
			isGamePad = true;
			deltaX = GameCanvas.px - xC;
			deltaY = GameCanvas.py - yC;
			delta = Math.pow(deltaX, 2) + Math.pow(deltaY, 2);
			d = Res.sqrt(delta);
			if (Math.abs(deltaX) <= 4 && Math.abs(deltaY) <= 4)
			{
				return;
			}
			angle = Res.angle(deltaX, deltaY);
			if (!GameCanvas.isPointerHoldIn(xC - R, yC - R, 2 * R, 2 * R))
			{
				if (d != 0)
				{
					yM = deltaY * R / d;
					xM = deltaX * R / d;
					xM += xC;
					yM += yC;
					if (!Res.inRect(xC - R, yC - R, 2 * R, 2 * R, xM, yM))
					{
						xM = xMLast;
						yM = yMLast;
					}
					else
					{
						xMLast = xM;
						yMLast = yM;
					}
				}
				else
				{
					xM = xMLast;
					yM = yMLast;
				}
			}
			else
			{
				xM = GameCanvas.px;
				yM = GameCanvas.py;
			}
			resetHold();
			if ((angle <= 360 && angle > 340) || (angle >= 0 && angle <= 25))
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[6] = true;
			}
			else if (angle > 25 && angle <= 65)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[6] = true;
				GameCanvas.keyHold[Key.NUM6] = true;
				GameCanvas.keyHold[8] = true;
				GameCanvas.keyHold[Key.NUM8] = true;
			}
			else if (angle > 65 && angle <= 115)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[8] = true;
				GameCanvas.keyHold[Key.NUM8] = true;
			}
			else if (angle > 115 && angle <= 155)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[4] = true;
				GameCanvas.keyHold[Key.NUM4] = true;
				GameCanvas.keyHold[8] = true;
				GameCanvas.keyHold[Key.NUM8] = true;
			}
			else if (angle > 155 && angle <= 200)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[4] = true;
			}
			else if (angle > 200 && angle <= 250)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[1] = true;
			}
			else if (angle > 250 && angle <= 290)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[2] = true;
			}
			else if (angle > 290 && angle <= 340)
			{
				GameScr.auto = 0;
				GameCanvas.keyHold[3] = true;
			}
		}
		else
		{
			xM = (xC = System.Math.Max(56, GameCanvas.getSafeLeftPad() + 36));
			yM = (yC = GameCanvas.getBottomSafeBaselineY() - 48);
			isGamePad = false;
			resetHold();
		}
	}

	private void resetHold()
	{
		GameCanvas.keyHold[Key.NUM1] = false;
		GameCanvas.keyHold[Key.NUM2] = false;
		GameCanvas.keyHold[Key.NUM3] = false;
		GameCanvas.keyHold[Key.NUM4] = false;
		GameCanvas.keyHold[Key.NUM6] = false;
		GameCanvas.keyHold[Key.NUM8] = false;
		GameCanvas.keyHold[8] = false;
	}

	public void paint(mGraphics g)
	{

	g.drawImage(GameScr.imgAnalog1, xC, yC, mGraphics.HCENTER | mGraphics.VCENTER);
	g.drawImage(GameScr.imgAnalog2, xM, yM, mGraphics.HCENTER | mGraphics.VCENTER);
	}
}
