using System;
using UnityEngine;

public partial class GameCanvas
{

	public void paint(mGraphics g)
	{
		try
		{
			debugPaint.removeAllElements();
			debug("PA", 1);
			if (currentScreen != null && !isLoading)
			{
				currentScreen.paint(g);
				g.setClip(0, 0, w, h);
			}
			debug("PB", 1);
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			g.setClip(0, 0, w, h);
			InfoDlg.paint(g);
			if (currentDialog != null)
			{
				debug("PC", 1);
				currentDialog.paint(g);
			}
			else if (menu.showMenu)
			{
				debug("PD", 1);
				menu.paintMenu(g);
			}
			debug("PE", 1);
			paintKiemduyetTime(g);
			global::WorldVipBossVisuals.PaintTopMostOverlay(g);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public static void resetTrans(mGraphics g)
	{
		Scroll.FlushPendingScrollbar(g);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.setClip(0, 0, w, h);
	}

	public static void endDlg()
	{
		if (inputDlg != null)
		{
			inputDlg.tfInput.setMaxTextLenght(500);
		}
		if (input2Dlg != null)
		{
			input2Dlg.tfInput.setMaxTextLenght(500);
			input2Dlg.tfInput2.setMaxTextLenght(500);
		}
		if (msgdlg != null)
		{
			msgdlg.isIpad = false;
			msgdlg.isWait = false;
			msgdlg.timeShow = 0;
		}
		currentDialog = null;
	}

	public static void startOKDlg(string info)
	{
		msgdlg.setInfo(info, null, new Command(mResources.OK, instance, 8882, null), null);
		LoginScr.isAutoLogin = false;
		currentDialog = msgdlg;
	}

	public static void startWaitDlg(string info)
	{
		msgdlg.setInfo(info, null, new Command(mResources.CANCEL, instance, 8882, null), null);
		currentDialog = msgdlg;
		msgdlg.isWait = true;
	}

	public static void startWaitDlgIpad(string info, bool isIpad)
	{
		msgdlg.setInfoIpad(info, null, null, null, isIpad);
		currentDialog = msgdlg;
		msgdlg.isWait = true;
	}

	public static void startOKDlg(string info, bool isError)
	{
		startOKDlg(info);
	}

	public static void startWaitDlg()
	{
		startWaitDlg(mResources.PLEASEWAIT);
	}

	public static void startWaitDlgWithoutCancel()
	{
		msgdlg.setInfo(mResources.PLEASEWAIT, null, null, null);
		msgdlg.timeShow = 500;
		msgdlg.isWait = true;
		currentDialog = msgdlg;
	}

	public void openWeb(string strLeft, string strRight, string url, string str)
	{
		msgdlg.setInfo(str, new Command(strLeft, this, 8881, url), null, new Command(strRight, this, 8882, null));
		currentDialog = msgdlg;
	}

	public void sendSms(string strLeft, string strRight, short port, string syntax, string str)
	{
		MyVector myVector = new MyVector();
		myVector.addElement(port);
		myVector.addElement(syntax);
		msgdlg.setInfo(str, new Command(strLeft, this, 8883, myVector), null, new Command(strRight, this, 8882, null));
		currentDialog = msgdlg;
	}

	public static void startOK(string info, int actionID, object p)
	{
		msgdlg.setInfo(info, null, new Command(mResources.OK, instance, actionID, p, w / 2 - 35, GameCanvas.getCmdBarY()), null);
		msgdlg.show();
	}

	public static void startYesNoDlg(string info, int iYes, object pYes, int iNo, object pNo)
	{
		msgdlg.setInfo(info, new Command(mResources.YES, instance, iYes, pYes), null, new Command(mResources.NO, instance, iNo, pNo));
		msgdlg.show();
	}

	public static void startYesNoDlg(string info, Command cmdYes, Command cmdNo)
	{
		msgdlg.setInfo(info, cmdYes, null, cmdNo);
		msgdlg.show();
	}

	public static void sendSms(string syntax, string firNum)
	{
		startWaitDlg(mResources.SENDINGMSG);
		GameMidlet.sendSMS(syntax, firNum, new Command(string.Empty, gI(), 88823, null), new Command(string.Empty, gI(), 88824, null));
	}

	public static Image loadImage(string path)
	{
		path = Main.res + "/x" + mGraphics.zoomLevel + path;
		Image result = null;
		try
		{
			result = Image.createImage(path);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			Debug.LogError("ERROR LOAD:" + path);
		}
		return result;
	}

	public static Image loadImage2(string path)
    {
        path = Main.res + path;

        Image result = null;
        try
        {
            result = Image.createImage(path);
        }
        catch (Exception ex)
        {
            Out.println(ex.Message + ex.StackTrace);
            Debug.LogError("ERROR LOAD:" + path);
        }
        return result;
    }

	public bool startDust(int dir, int x, int y)
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return false;
		}
		int num = ((dir != 1) ? 1 : 0);
		if (dustState[num] != -1)
		{
			return false;
		}
		dustState[num] = 0;
		dustX[num] = x;
		dustY[num] = y;
		return true;
	}

	public void loadWaterSplash()
	{
		if (!lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
		{
			imgWS = new Image[3];
			for (int i = 0; i < 3; i++)
			{
				imgWS[i] = loadImage("/e/w" + i + string.Empty);
			}
			wsX = new int[2];
			wsY = new int[2];
			wsState = new int[2];
			wsF = new int[2];
			wsState[0] = (wsState[1] = -1);
		}
	}

	public bool startWaterSplash(int x, int y)
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return false;
		}
		int num = ((wsState[0] != -1) ? 1 : 0);
		if (wsState[num] != -1)
		{
			return false;
		}
		wsState[num] = 0;
		wsX[num] = x;
		wsY[num] = y;
		return true;
	}

	public void updateWaterSplash()
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (wsState[i] == -1)
			{
				continue;
			}
			wsY[i]--;
			if (gameTick % 2 == 0)
			{
				wsState[i]++;
				if (wsState[i] > 2)
				{
					wsState[i] = -1;
				}
				else
				{
					wsF[i] = wsState[i];
				}
			}
		}
	}

	public void updateDust()
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (dustState[i] != -1)
			{
				dustState[i]++;
				if (dustState[i] >= 5)
				{
					dustState[i] = -1;
				}
				if (i == 0)
				{
					dustX[i]--;
				}
				else
				{
					dustX[i]++;
				}
				dustY[i]--;
			}
		}
	}

	public static bool isPaint(int x, int y)
	{
		if (x < GameScr.cmx)
		{
			return false;
		}
		if (x > GameScr.cmx + GameScr.gW)
		{
			return false;
		}
		if (y < GameScr.cmy)
		{
			return false;
		}
		if (y > GameScr.cmy + GameScr.gH + 30)
		{
			return false;
		}
		return true;
	}

	public void paintDust(mGraphics g)
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (dustState[i] != -1 && isPaint(dustX[i], dustY[i]))
			{
				g.drawImage(imgDust[i][dustState[i]], dustX[i], dustY[i], 3);
			}
		}
	}

	public void loadDust()
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return;
		}
		if (imgDust == null)
		{
			imgDust = new Image[2][];
			for (int i = 0; i < 2; i++)
			{
				imgDust[i] = new Image[5];
				for (int j = 0; j < 5; j++)
				{
					imgDust[i][j] = loadImage("/e/d" + i + j + string.Empty);
				}
			}
		}
		dustX = new int[2];
		dustY = new int[2];
		dustState = new int[2];
		dustState[0] = (dustState[1] = -1);
	}

	public static void paintShukiren(int x, int y, mGraphics g, bool noRotate)
	{
		g.drawRegion(y0: ((!noRotate) ? (gameTick % 3) : 0) * 16, arg0: imgShuriken, x0: 0, w0: 16, h0: 16, arg5: 0, x: x, y: y, arg8: mGraphics.HCENTER | mGraphics.VCENTER);
	}
}
