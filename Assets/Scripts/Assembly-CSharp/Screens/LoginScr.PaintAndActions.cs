using System;
using UnityEngine;

public partial class LoginScr
{

	public override void update()
	{
		GameScr.cmx++;
		if (GameScr.cmx > GameCanvas.w * 3 + 100)
		{
			GameScr.cmx = 60;
		}
		GameCanvas.debug("LGU1", 0);
		tfUser.update();
		tfPass.update();
		GameCanvas.debug("LGU2", 0);
		if (isRes)
		{
			tfRegPass.update();
			tfEmail.update();
		}
		GameCanvas.debug("LGU3", 0);
		updateLogo();
		GameCanvas.debug("LGU4", 0);
		if (GameCanvas.isTouch)
		{
			center = null;
			if (isRes)
			{
				right = cmdRes;
			}
			else
			{
				right = cmdLogin;
			}
		}
		else if (isRes)
		{
			center = cmdRes;
		}
		else if (focus == 2)
		{
			center = cmdCheck;
			if (isCheck)
			{
				center.caption = mResources.UNCHECK;
			}
			else
			{
				center.caption = mResources.REMEMBER;
			}
		}
		else
		{
			center = cmdLogin;
		}
		GameCanvas.debug("LGU5", 0);
		if (g >= 0)
		{
			ylogo += dir * g;
			g += dir * v;
			if (g <= 0)
			{
				dir *= -1;
			}
			if (ylogo > 0)
			{
				dir *= -1;
				g -= 2 * v;
			}
		}
		GameCanvas.debug("LGU6", 0);
		if (tipid >= 0 && GameCanvas.gameTick % 100 == 0)
		{
			tipid++;
			if (tipid >= mResources.tips[Main.isPC ? 1 : 0].Length)
			{
				tipid = 0;
			}
			currentTip = mFont.tahoma_7_white.splitStrInLine(mResources.tips[Main.isPC ? 1 : 0][tipid], GameCanvas.w - ((!Main.isPC) ? 100 : 40));
		}
		updateTfWhenOpenKb();
	}

	public void updateLogo()
	{
		if (defYL != yL)
		{
			yL += defYL - yL >> 1;
		}
	}

	public override void keyPress(int keyCode)
	{
		if (tfUser.isFocus)
		{
			tfUser.keyPressed(keyCode);
		}
		else if (tfPass.isFocus)
		{
			tfPass.keyPressed(keyCode);
		}
		else if (isRes && tfRegPass.isFocus)
		{
			tfRegPass.keyPressed(keyCode);
		}
		else if (isRes && tfEmail.isFocus)
		{
			tfEmail.keyPressed(keyCode);
		}
		base.keyPress(keyCode);
	}

	public override void paint(mGraphics g)
	{
		g.setColor(0);
		g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
		GameCanvas.paintBGGameScr(g);
		int num = tfUser.y - 45;
		if (GameCanvas.h <= 220)
		{
			num += 5;
		}
		if (GameCanvas.currentDialog == null)
		{
			int frameX, frameY, frameW, frameH;
			getLoginFrameRect(out frameX, out frameY, out frameW, out frameH);
			GameCanvas.paintz.paintFrame(frameX, frameY, frameW, frameH, g);
			if (GameCanvas.h > 160 && imgTitle != null)
			{
				int logoCy = System.Math.Max(imgTitle.getHeight() / 2 + 2, frameY - imgTitle.getHeight() / 2 - 4);
				g.drawImage(imgTitle, GameCanvas.hw, logoCy, mGraphics.HCENTER | mGraphics.VCENTER);
			}
			GameCanvas.debug("PLG4", 1);
			tfUser.paint(g);
			g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
			tfPass.paint(g);
			if (isRes)
			{
				tfRegPass.paint(g);
				tfEmail.paint(g);
			}
			g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
			if (GameCanvas.w > 200)
			{
				int innerH = tfUser.getVisualHeight() - 2;
				if (tfUser.getText().Equals(string.Empty))
				{
					if (!tfUser.isFocus)
					{
						mFont.tahoma_7b_white.drawStringVCenter(g, mResources.USERNAME, tfUser.x + 7, tfUser.y + 1, innerH, mFont.LEFT);
					}
					else
					{
						mFont.tahoma_7_grey.drawStringVCenter(g, mResources.USERNAME, tfUser.x + 7, tfUser.y + 1, innerH, mFont.LEFT);
					}
				}
				if (tfPass.getText().Equals(string.Empty))
				{
					if (!tfPass.isFocus)
					{
						mFont.tahoma_7b_white.drawStringVCenter(g, mResources.PASSWORD, tfPass.x + 7, tfPass.y + 1, innerH, mFont.LEFT);
					}
					else
					{
						mFont.tahoma_7_grey.drawStringVCenter(g, mResources.PASSWORD, tfPass.x + 7, tfPass.y + 1, innerH, mFont.LEFT);
					}
				}
				if (isRes)
				{
					if (tfRegPass.getText().Equals(string.Empty))
					{
						if (!tfRegPass.isFocus)
						{
							mFont.tahoma_7b_white.drawStringVCenter(g, mResources.REPASS, tfRegPass.x + 7, tfRegPass.y + 1, innerH, mFont.LEFT);
						}
						else
						{
							mFont.tahoma_7_grey.drawStringVCenter(g, mResources.REPASS, tfRegPass.x + 7, tfRegPass.y + 1, innerH, mFont.LEFT);
						}
					}
					if (tfEmail.getText().Equals(string.Empty))
					{
						if (!tfEmail.isFocus)
						{
							mFont.tahoma_7b_white.drawStringVCenter(g, "Email/số di động", tfEmail.x + 7, tfEmail.y + 1, innerH, mFont.LEFT);
						}
						else
						{
							mFont.tahoma_7_grey.drawStringVCenter(g, "Email/số di động", tfEmail.x + 7, tfEmail.y + 1, innerH, mFont.LEFT);
						}
					}
				}
			}
			if (!GameCanvas.menu.showMenu)
			{
				int leftBtnX, rightBtnX, btnY, btnW, btnH;
				getAnchoredButtonLayout(out leftBtnX, out rightBtnX, out btnY, out btnW, out btnH);
				Command leftCmd = left;
				Command okCmd = isRes ? cmdRes : cmdLogin;
				if (leftCmd != null && !string.IsNullOrEmpty(leftCmd.caption))
				{
					drawAnchoredButton(g, leftBtnX, btnY, btnW, btnH, leftCmd.caption, loginBtnTouch == 0);
				}
				if (okCmd != null && !string.IsNullOrEmpty(okCmd.caption))
				{
					drawAnchoredButton(g, rightBtnX, btnY, btnW, btnH, okCmd.caption, loginBtnTouch == 1);
				}
			}
		}
		else if (currentTip != null)
		{
			for (int i = 0; i < currentTip.Length; i++)
			{
				mFont.tahoma_7_white.drawString(g, currentTip[i], GameCanvas.w / 2, tfUser.y - 15 + 10 * i, 2, mFont.tahoma_7_grey);
			}
		}
		string st = "2.5.1";
		if (isLoggingIn)
		{
			st = Session_ME.strRecvByteCount;
		}
		mFont.tahoma_7_grey.drawString(g, st, GameCanvas.getVisibleWidth() - 5, 5, 1);
		if (ChatPopup.currentMultilineChatPopup != null || ChatTextField.gI().isShow)
		{
			base.paint(g);
		}
	}

	public override void updateKey()
	{
		int maxFocus = (Main.isPC && !isRes) ? 1 : 3;
		if (GameCanvas.keyPressedz[2] || GameCanvas.keyPressedz[24])
		{
			focus--;
			if (focus < 0)
			{
				focus = maxFocus;
			}
		}
		else if (GameCanvas.keyPressedz[8] || GameCanvas.keyPressedz[25] || GameCanvas.keyPressedz[32])
		{
			focus++;
			if (focus > maxFocus)
			{
				focus = 0;
			}
		}
		if (GameCanvas.keyPressedz[2] || GameCanvas.keyPressedz[8] || GameCanvas.keyPressedz[25] || GameCanvas.keyPressedz[24] || GameCanvas.keyPressedz[32])
		{
			GameCanvas.clearKeyPressed();
			if (focus == 1)
			{
				tfUser.isFocus = false;
				tfPass.isFocus = true;
				tfRegPass.isFocus = false;
				tfEmail.isFocus = false;
				right = tfPass.cmdClear;
			}
			else if (focus == 0)
			{
				tfUser.isFocus = true;
				tfPass.isFocus = false;
				tfRegPass.isFocus = false;
				tfEmail.isFocus = false;
				right = tfUser.cmdClear;
			}
			else
			{
				tfUser.isFocus = false;
				tfPass.isFocus = false;
				if (isRes)
				{
					if (focus == 2)
					{
						tfRegPass.isFocus = true;
						tfEmail.isFocus = false;
						right = tfRegPass.cmdClear;
					}
					else if (focus == 3)
					{
						tfEmail.isFocus = true;
						tfRegPass.isFocus = false;
						right = tfEmail.cmdClear;
					}
				}
			}
		}
		loginBtnTouch = -1;
		if (GameCanvas.currentDialog == null && !GameCanvas.menu.showMenu)
		{
			int leftBtnX, rightBtnX, btnY, btnW, btnH;
			getAnchoredButtonLayout(out leftBtnX, out rightBtnX, out btnY, out btnW, out btnH);
			Command leftCmd = left;
			Command okCmd = isRes ? cmdRes : cmdLogin;
			if (leftCmd != null && GameCanvas.isPointerHoldIn(leftBtnX - 3, btnY - 3, btnW + 6, btnH + 6))
			{
				loginBtnTouch = 0;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					loginBtnTouch = -1;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					Sound.play(Sound.MBClick, 0.5f);
					leftCmd.performAction();
					GameCanvas.clearKeyPressed();
					return;
				}
			}
			else if (okCmd != null && GameCanvas.isPointerHoldIn(rightBtnX - 3, btnY - 3, btnW + 6, btnH + 6))
			{
				loginBtnTouch = 1;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					loginBtnTouch = -1;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					Sound.play(Sound.MBClick, 0.5f);
					okCmd.performAction();
					GameCanvas.clearKeyPressed();
					return;
				}
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			int tfH = tfUser.getVisualHeight();
			bool clickedField = false;
			if (GameCanvas.isPointerHoldIn(tfUser.x, tfUser.y, tfUser.width, tfH))
			{
				focus = 0;
				clickedField = true;
			}
			else if (GameCanvas.isPointerHoldIn(tfPass.x, tfPass.y, tfPass.width, tfH))
			{
				focus = 1;
				clickedField = true;
			}
			else if (isRes)
			{
				if (GameCanvas.isPointerHoldIn(tfRegPass.x, tfRegPass.y, tfRegPass.width, tfH))
				{
					focus = 2;
					clickedField = true;
				}
				else if (GameCanvas.isPointerHoldIn(tfEmail.x, tfEmail.y, tfEmail.width, tfH))
				{
					focus = 3;
					clickedField = true;
				}
			}
			if (Main.isPC && clickedField)
			{
				tfUser.isFocus = (focus == 0);
				tfPass.isFocus = (focus == 1);
				tfRegPass.isFocus = (isRes && focus == 2);
				tfEmail.isFocus = (isRes && focus == 3);
			}
		}
		if (Main.isPC && !tfUser.isFocus && !tfPass.isFocus && (!isRes || (!tfRegPass.isFocus && !tfEmail.isFocus)))
		{
			if (!isRes && focus > 1)
			{
				focus = 0;
			}
			tfUser.isFocus = (focus == 0);
			tfPass.isFocus = (focus == 1);
			tfRegPass.isFocus = (isRes && focus == 2);
			tfEmail.isFocus = (isRes && focus == 3);
		}
		if (GameCanvas.keyPressedz[5])
		{
			GameCanvas.keyPressedz[5] = false;
			if (Main.isPC && !isRes && focus == 0 && !tfUser.getText().Equals(string.Empty) && tfPass.getText().Equals(string.Empty))
			{
				focus = 1;
				tfUser.isFocus = false;
				tfPass.isFocus = true;
				tfRegPass.isFocus = false;
				tfEmail.isFocus = false;
			}
			else
			{
				Command okCmd = isRes ? cmdRes : cmdLogin;
				if (okCmd != null)
				{
					Sound.play(Sound.MBClick, 0.5f);
					okCmd.performAction();
				}
			}
		}
		else if (GameCanvas.keyPressedz[12] && left != null)
		{
			GameCanvas.keyPressedz[12] = false;
			Sound.play(Sound.MBClick, 0.5f);
			left.performAction();
		}
		else if (GameCanvas.keyPressedz[13] && right != null)
		{
			GameCanvas.keyPressedz[13] = false;
			Sound.play(Sound.MBClick, 0.5f);
			right.performAction();
		}
		GameCanvas.clearKeyPressed();
	}

	public void resetLogo()
	{
		yL = -50;
	}

	public void perform(int idAction, object p)
	{
		switch (idAction)
		{
		case 1002:
			actRegister();
			break;
		case 10021:
			actRegisterLeft();
			break;
		case 1003:
			try
			{
				GameMidlet.instance.platformRequest(GameKKSecurity.GetHomeUrl());
				break;
			}
			catch (Exception ex)
			{
				Out.println(ex.ToString() + " loi tai perform cua login");
				break;
			}
		case 1004:
			domenuConfig();
			break;
		case 10041:
			RMS.saveRMSInt("lowGraphic", 0);
			GameCanvas.startOK(mResources.RESTART, 8885, null);
			break;
		case 10042:
			RMS.saveRMSInt("lowGraphic", 1);
			GameCanvas.startOK(mResources.RESTART, 8885, null);
			break;
		case 1005:
			doAskForGPRS();
			break;
		case 1006:
			domenuConfig();
			break;
		case 10061:
			GameScr.SetTouchKeyPreference(true);
			break;
		case 1009:
			RMS.clearRMS();
			break;
		case 10062:
			GameScr.SetTouchKeyPreference(false);
			break;
		case 10063:
			global::TouchKeyLayout.OpenEditor();
			break;
		case 1006190:
			RMS.saveRMSInt("mapKey", 1);
			GameCanvas.isChangMapKey = false;
			break;
		case 1006291:
			RMS.saveRMSInt("mapKey", 2);
			GameCanvas.isChangMapKey = true;
			break;
		case 1007:
			Sound.isSound = !Sound.isSound;
			if (Sound.isSound)
			{
				RMS.saveRMSInt("isSound", 1);
				GameMidlet.isPlaySound = true;
				Sound.bMuzikDisable = false;
				if (GameCanvas.currentScreen == GameCanvas.loginScr)
				{
					Sound.play(Sound.MLogin, 0.5f);
				}
				Out.println("mo am thanh");
			}
			else
			{
				RMS.saveRMSInt("isSound", 2);
				Sound.bMuzikDisable = true;
				Sound.stopAll();
				Sound.stopAllBg();
				GameMidlet.isPlaySound = false;
			}
			GameMidlet.isPlaySound = Sound.isSound;
			break;
		case 10071:
			AskChangeScreen();
			break;
		case 10072:
			doChangeScreen();
			break;
		case 1008:
			GameCanvas.startYesNoDlg(mResources.SELECT_LANGUAGE, new Command(mResources.ACCEPT, this, 10081, null), new Command(mResources.NO, GameCanvas.gI(), 8882, null));
			break;
		case 10081:
			GameCanvas.endDlg();
			doResetToSelectLanguage();
			break;
		case 10082:
			RMS.saveRMSInt("indLanguage", mResources.Lang_EN);
			RMS.clearRMS();
			GameCanvas.startOK(mResources.RESTART2, 8885, null);
			break;
		case 2000:
			if (!tfUser.getText().Equals(string.Empty) && !tfPass.getText().Equals(string.Empty))
			{
				SelectServerScr.unameChange = tfUser.getText();
				SelectServerScr.passChange = tfPass.getText();
			}
			GameCanvas.selectsvScr.switchToMe();
			break;
		case 2001:
			if (isCheck)
			{
				isCheck = false;
			}
			else
			{
				isCheck = true;
			}
			break;
		case 2002:
			doRegister();
			break;
		case 2003:
			GameMidlet.flatForm(GameKKSecurity.GetHomeUrl());
			break;
		case 2004:
			if (Main.isPC)
			{
				GameCanvas.inputDlg.show(mResources.INPUT_NICK, new Command(mResources.OK, this, 20041, null), TField.INPUT_TYPE_ANY);
				break;
			}
			GameCanvas.input2Dlg.setTitle(mResources.INPUT_NICK, mResources.NEWPASS);
			GameCanvas.input2Dlg.show(mResources.CLAN[0], new Command(mResources.CLOSE, GameCanvas.gI(), 8882, null), new Command(mResources.OK, mgI(), 200423, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_ANY);
			break;
		case 200423:
			strNick = GameCanvas.input2Dlg.tfInput.getText().ToString();
			newpass = GameCanvas.input2Dlg.tfInput2.getText().ToString();
			GameCanvas.endDlg();
			if (strNick.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_USERNAME);
				break;
			}
			if (newpass.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_PASS);
				break;
			}
			GameCanvas.endDlg();
			if (Main.isPC)
			{
				doGetForgetPass(strNick);
			}
			else
			{
				doGetForgetPassByIMEI(strNick, newpass);
			}
			break;
		case 20041:
			strNick = GameCanvas.inputDlg.tfInput.getText().ToString();
			GameCanvas.endDlg();
			if (strNick.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_USERNAME);
				break;
			}
			GameCanvas.startYesNoDlg(mResources.ASK_REG_NUM, new Command(mResources.YES, this, 200421, null), new Command(mResources.NO, this, 200422, null));
			GameCanvas.endDlg();
			doGetForgetPass(strNick);
			break;
		case 200421:
			GameCanvas.endDlg();
			if (Main.isPC)
			{
				doGetForgetPass(strNick);
			}
			else
			{
				doGetForgetPassByIMEI(strNick, newpass);
			}
			break;
		case 200422:
			GameCanvas.startOKDlg(mResources.replace(mResources.GETPASS_BY_NUMPHONE, strNick));
			break;
		case 2005:
			GameCanvas.startYesNoDlg("Bạn có muốn reset mật khẩu?", new Command(mResources.OK, this, 20052, null), new Command(mResources.NO, GameCanvas.instance, 8882, null));
			break;
		case 20051:
			GameScr.gI().switchToMe();
			break;
		case 20052:
			Application.OpenURL(GameKKSecurity.GetHomeUrl());
			break;
		case 3000:
			doSetGPRS(false);
			GameCanvas.endDlg();
			break;
		case 3001:
			doSetGPRS(true);
			GameCanvas.endDlg();
			break;
		case 4000:
			doRegister(tfUser.getText());
			break;
		case 4001:
			tfUser.setFocus(false);
			tfPass.setFocusWithKb(true);
			break;
		case 4002:
			tfPass.setFocus(false);
			if (isRes)
			{
				tfRegPass.setFocusWithKb(true);
			}
			break;
		case 4003:
			tfRegPass.setFocus(false);
			tfRegPass.setFocusWithKb(true);
			break;
		case 200411:
			oldpass = GameCanvas.input2Dlg.tfInput.getText().ToString();
			newpass = GameCanvas.input2Dlg.tfInput2.getText().ToString();
			GameCanvas.endDlg();
			if (oldpass.Equals(string.Empty) || newpass.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_PASS1);
			}
			else
			{
				GameCanvas.startYesNoDlg(mResources.replace(mResources.ASK_ACC_CHANGE, strNick), new Command(string.Empty, this, 200421, null), new Command(string.Empty, this, 200422, null));
			}
			break;
		}
	}

	private void doResetToSelectLanguage()
	{
		RMS.saveRMSInt("indLanguage", -1);
		GameMidlet.instance.notifyDestroyed();
	}

	private void domenuConfig()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.SOFT_KEY, this, 10061, null));
		myVector.addElement(new Command(mResources.ANALOG_KEY, this, 10062, null));
		if (!Main.isPC)
		{
			myVector.addElement(new Command("Chỉnh phím di chuyển", this, 10063, null));
		}
		// myVector.addElement(new Command((mGraphics.zoomLevel != 1) ? mResources.SCREEN1 : mResources.SCREEN2, this, 10071, null));
		myVector.addElement(new Command(mResources.SOUND + (Sound.isSound ? mResources.OFF : mResources.ON), this, 1007, null));
		// myVector.addElement(new Command(mResources.LANGUAGE, this, 1008, null));
		myVector.addElement(new Command(mResources.BLOCK_MESSAGE, null, 12006, null));
		myVector.addElement(new Command(mResources.CHAT_ADMIN, null, 12008, null)); 
		// if (GameCanvas.currentScreen == this)
		// {
		// 	myVector.addElement(new Command(mResources.RMSGAME, this, 1009, null));
		// }
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void doChangeScreen()
	{
		int sw;
		int sh;

		if (mGraphics.zoomLevel != 1)
		{
			sw = 480;
			sh = 320;
			RMS.saveRMSInt("levelScreenKN", 1);
		}
		else
		{
			sw = 1024;
			sh = 600;
			RMS.saveRMSInt("levelScreenKN", 0);
		}

		Main.ApplyPcResolution(sw, sh);
		Main.exit();
	}

	private void AskChangeScreen()
	{
		GameCanvas.startYesNoDlg(mResources.Noti_ResizeScr + ((mGraphics.zoomLevel != 1) ? mResources.large : mResources.small), new Command(mResources.YES, this, 10072, null), new Command(mResources.NO, GameCanvas.gI(), 8882, null));
	}

	private void actRegisterLeft()
	{
		isRes = false;
		tfRegPass.isFocus = false;
		tfPass.isFocus = false;
		tfUser.isFocus = true;
		right = tfUser.cmdClear;
		left = cmdMenu;
	}

	private void actRegister()
	{
		isRes = true;
		tfRegPass.isFocus = false;
		tfEmail.isFocus = false;
		tfPass.isFocus = false;
		tfUser.isFocus = true;
		right = tfUser.cmdClear;
		left = new Command(mResources.CANCEL, this, 10021, null);
	}
}
