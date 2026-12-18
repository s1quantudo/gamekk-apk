using System;
using UnityEngine;

public partial class LoginScr : mScreen, IActionListener
{

    public new sealed class __TabState
    {
        public LoginScr gI;
        public int indexLocal;
        public Image imgTitle;
        public bool isAutoLogin;
        public bool isPlayMusic;
        public bool isLoggingIn;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_LoginScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_LoginScr = s;
            }
            return s;
        }
    }
	public TField tfUser;

	public TField tfPass;

	public TField tfRegPass;

	public TField tfEmail;
    public static ref LoginScr gI => ref _S.gI;

	private int focus;

	private int wC;

	private int yL;

	private int defYL;

	public bool isCheck;

	public bool isRes;

	private Command cmdLogin;

	private Command cmdCheck;

	private Command cmdFogetPass;

	private Command cmdRes;

	private Command cmdChangePass;

	private Command cmdMenu;

	public string listFAQ = string.Empty;

	public string titleFAQ;

	public string subtitleFAQ;

	private string numSupport = string.Empty;

	private string strUser;

	private string strPass;
    public static ref int indexLocal => ref _S.indexLocal;
    public static ref Image imgTitle => ref _S.imgTitle;
    public static ref bool isAutoLogin => ref _S.isAutoLogin;
    public static ref bool isPlayMusic => ref _S.isPlayMusic;

	private int yt;

	private int yy = GameCanvas.hh - mScreen.ITEM_HEIGHT - 5;

	private string passRe = string.Empty;

	public bool isFAQ;

	private string[] currentTip;

	private int tipid = -1;

	private int v = 2;

	private int g;

	private int ylogo = -40;

	private int dir = 1;
    public static ref bool isLoggingIn => ref _S.isLoggingIn;

	private string strNick = string.Empty;

	private string oldpass;

	private string newpass;

	private int loginBtnTouch = -1;

	private void getLoginFrameRect(out int frameX, out int frameY, out int frameW, out int frameH)
	{
		// Khung S chuẩn OCD: rộng cố định ~230px, cao 96px (Đăng nhập) / 145px (Đăng ký)
		int visW = GameCanvas.getVisibleWidth();
		frameW = System.Math.Min(230, System.Math.Max(184, visW - 16));
		frameH = isRes ? 145 : 96;
		frameX = GameCanvas.hw - frameW / 2;
		frameY = tfUser.y - (isRes ? 10 : 14);
	}

	private void getAnchoredButtonLayout(out int leftBtnX, out int rightBtnX, out int btnY, out int btnW, out int btnH)
	{
		int frameX, frameY, frameW, frameH;
		getLoginFrameRect(out frameX, out frameY, out frameW, out frameH);
		int vLeft;
		int vRight;
		int vBottom;
		if (mGraphics.zoomLevel == 1)
		{
			vLeft = frameX - 2;
			vRight = frameX + frameW + 2;
			vBottom = frameY + frameH + 2;
		}
		else
		{
			int zoomOff = mGraphics.zoomLevel - 2;
			vLeft = frameX - 3 + MotherCanvas.addL + zoomOff;
			vRight = frameX + frameW + 2 + MotherCanvas.addR - zoomOff;
			vBottom = frameY + frameH + 1;
		}
		int totalSpan = vRight - vLeft;
		btnW = System.Math.Min(104, System.Math.Max(86, (totalSpan - 12) / 2));
		btnH = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;
		btnY = vBottom + 8;
		leftBtnX = vLeft;
		rightBtnX = vRight - btnW;
	}

	private void drawAnchoredButton(mGraphics g, int bx, int by, int bw, int bh, string caption, bool focused)
	{
		int drawH = (bh > 0) ? bh : ((mScreen.cmdH > 0) ? mScreen.cmdH : 22);
		Paint.PaintObsidianButton(g, bx, by, bw, drawH, focused, 6);
		if (!string.IsNullOrEmpty(caption))
		{
			mFont.tahoma_7b_yellow.drawStringVCenter(g, caption, bx + bw / 2, by, drawH, mFont.CENTER);
		}
	}

	public LoginScr()
	{   
		imgTitle = GameCanvas.loadImage("/tt");
		gI = this;
		TileMap.bgID = (sbyte)(mSystem.getCurrentTimeMillis() % 9);
		if (TileMap.bgID == 5 || TileMap.bgID == 6)
		{
			TileMap.bgID = 4;
		}
		GameScr.loadCamera(true);
		GameScr.cmx = 100;
		if (GameCanvas.h > 200)
		{
			defYL = GameCanvas.hh - 80;
		}
		else
		{
			defYL = GameCanvas.hh - 65;
		}
		resetLogo();
		int frameWInit = System.Math.Min(230, System.Math.Max(184, GameCanvas.getVisibleWidth() - 16));
		wC = frameWInit - 34;
		if (wC < 140)
		{
			wC = 140;
		}
		if (wC > 196)
		{
			wC = 196;
		}
		int tfStartX = GameCanvas.hw - wC / 2;
		yt = GameCanvas.hh - mScreen.ITEM_HEIGHT - 5;
		if (GameCanvas.h <= 160)
		{
			yt = 20;
		}
		tfUser = new TField();
		tfUser.name = mResources.USERNAME;
		tfUser.x = tfStartX;
		tfUser.y = yt;
		tfUser.width = wC;
		tfUser.height = mScreen.ITEM_HEIGHT + 2;
		tfUser.isFocus = true;
		tfUser.setIputType(TField.INPUT_ALPHA_NUMBER_ONLY);
		tfUser.showSubTextField = false;
		tfUser.setText(string.Empty);
		tfUser.cmdDoneAction = new Command(string.Empty, 4001);
		tfPass = new TField();
		tfPass.name = mResources.PASSWORD;
		tfPass.x = tfStartX;
		tfPass.y = (yt += 35);
		tfPass.width = wC;
		tfPass.height = mScreen.ITEM_HEIGHT + 2;
		tfPass.isFocus = false;
		tfPass.setIputType(TField.INPUT_TYPE_PASSWORD);
		tfPass.showSubTextField = false;
		tfPass.setText(string.Empty);
		tfRegPass = new TField();
		tfRegPass.name = mResources.REPASSWORD;
		tfRegPass.x = tfStartX;
		tfRegPass.y = (yt += 35);
		tfRegPass.width = wC;
		tfRegPass.height = mScreen.ITEM_HEIGHT + 2;
		tfRegPass.isFocus = false;
		tfRegPass.setIputType(TField.INPUT_TYPE_PASSWORD);
		tfPass.cmdDoneAction = new Command(string.Empty, 4002);
		tfRegPass.cmdDoneAction = new Command(string.Empty, 4003);
		tfEmail = new TField();
		tfEmail.name = "Email/số di động";
		tfEmail.x = tfStartX;
		tfEmail.y = (yt += 35);
		tfEmail.width = wC;
		tfEmail.height = mScreen.ITEM_HEIGHT + 2;
		tfEmail.isFocus = false;
		tfEmail.setIputType(TField.INPUT_ALPHA_NUMBER_ONLY);
		isCheck = true;
		isAutoLogin = false;
		switch (RMS.loadRMSInt("check"))
		{
		case 1:
			isCheck = true;
			isAutoLogin = false;
			break;
		case 2:
			isCheck = false;
			break;
		}
		if (SelectServerScr.uname != null)
		{
			if (SelectServerScr.uname.StartsWith("tmpusr"))
			{
				tfUser.setText(string.Empty);
				tfPass.setText(string.Empty);
			}
			else
			{
				tfUser.setText(SelectServerScr.uname);
				tfPass.setText(SelectServerScr.pass);
			}
		}
		loadPass();
		focus = 0;
		cmdLogin = new Command(mResources.OK, this, 2000, null);
		cmdCheck = new Command(mResources.REMEMBER, this, 2001, null);
		cmdRes = new Command(mResources.OK, this, 2002, null);
		cmdChangePass = new Command(mResources.CHANGEPASS, this, 2004, null);
		cmdFogetPass = new Command(mResources.FORGETPASS, this, 2004, null);
		if (!isRes)
		{
			left = (cmdMenu = new Command(mResources.FORGETPASS, this, 2005, null));
		}
		else
		{
			left = (cmdMenu = new Command(mResources.CANCEL, this, 20051, null));
		}
		if (GameCanvas.isTouch && GameCanvas.w >= 320)
		{
			center = null;
			right = cmdLogin;
		}
		else
		{
			center = cmdLogin;
			right = tfUser.cmdClear;
		}
	}

	public void RecalculateLayout()
	{
		defYL = (GameCanvas.h > 200) ? (GameCanvas.hh - 80) : (GameCanvas.hh - 65);
		int frameWInit = System.Math.Min(230, System.Math.Max(184, GameCanvas.getVisibleWidth() - 16));
		wC = frameWInit - 34;
		if (wC < 140)
		{
			wC = 140;
		}
		if (wC > 196)
		{
			wC = 196;
		}
		int tfStartX = GameCanvas.hw - wC / 2;
		yt = (GameCanvas.h <= 160) ? 20 : (GameCanvas.hh - mScreen.ITEM_HEIGHT - 5);
		yy = yt;
		if (tfUser != null)
		{
			tfUser.x = tfStartX;
			tfUser.y = yt;
			tfUser.width = wC;
		}
		if (tfPass != null)
		{
			tfPass.x = tfStartX;
			tfPass.y = (yt += 35);
			tfPass.width = wC;
		}
		if (tfRegPass != null)
		{
			tfRegPass.x = tfStartX;
			tfRegPass.y = (yt += 35);
			tfRegPass.width = wC;
		}
		if (tfEmail != null)
		{
			tfEmail.x = tfStartX;
			tfEmail.y = (yt += 35);
			tfEmail.width = wC;
		}
	}

	public static LoginScr mgI()
	{
		return gI;
	}

	protected void saveLastServer(string serverInfo)
	{
		RMS.saveRMSString("lastServer", serverInfo);
	}

	public override void switchToMe()
	{
		isRes = false;
		int num = RMS.loadRMSInt("isSound");
		if (num < 0)
		{
			RMS.saveRMSInt("isSound", 2);
			Sound.isSound = false;
			Sound.bMuzikDisable = true;
			GameMidlet.isPlaySound = false;
		}
		else
		{
			switch (num)
			{
			case 1:
				Sound.isSound = true;
				Sound.bMuzikDisable = false;
				GameMidlet.isPlaySound = true;
				break;
			case 2:
				Sound.isSound = false;
				Sound.bMuzikDisable = true;
				GameMidlet.isPlaySound = false;
				break;
			}
		}
		if (RMS.loadRMSString("random") == null)
		{
			RMS.saveRMSString("random", SelectServerScr.randomNumberlist());
		}
		resetLogo();
		RecalculateLayout();
		GameScr.gH = GameCanvas.h;
		GameCanvas.saveIDBg = -100;
		if (GameCanvas.typeBg == 2)
		{
			GameCanvas.loadBG(0);
		}
		else
		{
			GameCanvas.loadBG(TileMap.bgID);
		}
		base.switchToMe();
		if (GameScr.instance != null)
		{
			GameScr.instance = null;
		}
		if (GameCanvas.menu != null)
		{
			GameCanvas.menu = new Menu();
		}
		GameCanvas.isGPRS = false;
		if (Main.isPC)
		{
			int num2 = RMS.loadRMSInt("mapKey");
			GameCanvas.isChangMapKey = ((num2 != 1) ? true : false);
			Out.println(num2 + " loai map key nao");
		}
		int num3 = RMS.loadRMSInt("isSoftKey");
		if (num3 <= 0)
		{
			RMS.saveRMSInt("isSoftKey", 2);
			GameScr.isTouchKey = false;
		}
		else
		{
			switch (num3)
			{
			case 1:
				GameScr.isTouchKey = true;
				break;
			case 2:
				GameScr.isTouchKey = false;
				break;
			}
		}
		// Tắt tự động đăng nhập tại màn hình LoginScr (Auto Login chỉ kích hoạt qua Session_ME khi đang bật Auto + Auto Reconnect)
		isAutoLogin = false;
		Sound.stopAllBg();
		Sound.play(Sound.MLogin, 0.5f);
		if (Main.isPC)
		{
			focus = 0;
		}
		left = (cmdMenu = new Command(mResources.FORGETPASS, this, 2005, null));
		GameScr.VecTime.removeAllElements();
	}

	public void switchToMe(bool isRes)
	{
		this.isRes = isRes;
		resetLogo();
		RecalculateLayout();
		GameScr.gH = GameCanvas.h;
		if (GameCanvas.typeBg == 2)
		{
			GameCanvas.loadBG(0);
		}
		else
		{
			GameCanvas.loadBG(TileMap.bgID);
		}
		base.switchToMe();
		if (GameScr.instance != null)
		{
			GameScr.instance = null;
		}
		if (GameCanvas.menu != null)
		{
			GameCanvas.menu = new Menu();
		}
		GameCanvas.isGPRS = false;
		left = (cmdMenu = new Command(mResources.CANCEL, this, 20051, null));
	}

	public void updateTfWhenOpenKb()
	{
		int frameX, frameY, frameW, frameH;
		getLoginFrameRect(out frameX, out frameY, out frameW, out frameH);
		wC = System.Math.Clamp(frameW - 34, 140, 196);
		int tfX = GameCanvas.hw - wC / 2;
		tfUser.width = (tfPass.width = (tfRegPass.width = (tfEmail.width = wC)));
		tfUser.x = (tfPass.x = (tfRegPass.x = (tfEmail.x = tfX)));

		int step = isRes ? 32 : 36;
		int num = (GameCanvas.h / 2 - 60) / 2;
		if (num < 16) num = 16;
		if (TouchScreenKeyboard.visible)
		{
			if (yy != num)
			{
				if (num - yy >> 1 == 0)
				{
					yy = num;
				}
				else
				{
					yy += num - yy >> 1;
				}
			}
			tfUser.y = yy;
			tfPass.y = yy + step;
			tfRegPass.y = yy + step * 2;
			tfEmail.y = yy + step * 3;
			yt = yy + step * 2;
		}
		else
		{
			int btnH = (mScreen.cmdH > 0) ? mScreen.cmdH : 22;
			int maxYY = GameCanvas.getBottomSafeBaselineY() - frameH - btnH + 4;
			int targetYY = GameCanvas.getVisibleHeight() / 2 - mScreen.ITEM_HEIGHT - 10;
			if (isRes && targetYY > 34) targetYY = 34;
			if (targetYY > maxYY) targetYY = maxYY;
			if (targetYY < 18) targetYY = 18;
			yy = targetYY;
			tfUser.y = yy;
			tfPass.y = yy + step;
			tfRegPass.y = yy + step * 2;
			tfEmail.y = yy + step * 3;
			yt = yy + step * 2;
		}
	}
}
