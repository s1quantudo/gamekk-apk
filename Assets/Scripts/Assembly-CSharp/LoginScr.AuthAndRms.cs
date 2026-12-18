using System;
using UnityEngine;

public partial class LoginScr
{

	private void loadPass()
	{
		sbyte[] array = RMS.loadRMS("njlogin");
		if (array == null)
		{
			return;
		}
		DataInputStream dataInputStream = new DataInputStream(array);
		try
		{
			if (isCheck)
			{
				tfUser.setText(dataInputStream.readUTF());
				tfUser.setOffset();
				tfPass.setText(dataInputStream.readUTF());
				tfPass.setOffset();
			}
			dataInputStream.close();
		}
		catch (Exception ex)
		{
			Out.println(ex.StackTrace);
		}
	}

	public void savePass()
	{
		DataOutputStream dataOutputStream = new DataOutputStream();
		try
		{
			if (isCheck)
			{
				dataOutputStream.writeUTF(tfUser.getText());
				dataOutputStream.writeUTF(tfPass.getText());
			}
			else
			{
				dataOutputStream.writeUTF(string.Empty);
				dataOutputStream.writeUTF(string.Empty);
			}
			RMS.saveRMS("njlogin", dataOutputStream.toByteArray());
			dataOutputStream.close();
		}
		catch (Exception ex)
		{
			Out.println(ex.StackTrace);
		}
	}

	private void doAskForGPRS()
	{
		GameCanvas.startYesNoDlg(mResources.ASK_NETWORK, new Command("3G/Wifi", this, 3000, null), new Command("GPRS", this, 3001, null));
	}

	protected void doSetGPRS(bool isGPRS)
	{
		GameCanvas.isGPRS = isGPRS;
		RMS.saveRMSInt("isGPRS", isGPRS ? 1 : 2);
	}

	protected void doMenu()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.NEWREGISTER, this, 1002, null));
		myVector.addElement(cmdFogetPass);
		myVector.addElement(new Command(mResources.CONFIG, this, 1006, null));
		myVector.addElement(new Command(mResources.FORUM, this, 1003, null));
		if (Main.isPC)
		{
			myVector.addElement(new Command(mResources.EXIT, GameCanvas.instance, 8885, null));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	protected void doRegister()
	{
		if (tfUser.getText().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_USERNAME);
			return;
		}
		char[] array = tfUser.getText().ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (!TField.setNormal(array[i]))
			{
				GameCanvas.startOKDlg(mResources.NOT_SPEC_CHARACTER);
				return;
			}
		}
		if (tfPass.getText().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_PASS1);
			return;
		}
		if (tfRegPass.getText().Equals(string.Empty))
		{
			GameCanvas.startOKDlg(mResources.NOT_INPUT_PASS2);
			return;
		}
		if (tfUser.getText().Length < 5)
		{
			GameCanvas.startOKDlg(mResources.USERNAME_LENGHT);
			return;
		}
		if (!tfPass.getText().Equals(tfRegPass.getText()))
		{
			GameCanvas.startOKDlg(mResources.WRONG_PASSWORD);
			return;
		}
		if (tfEmail.getText().Equals(string.Empty))
		{
			GameCanvas.startYesNoDlg("Bạn chưa nhập Email/số di động, Email/số di động giúp bạn lấy lại mật khẩu khi mất mật khẩu", new Command(mResources.CONTINUE, this, 4000, null), new Command(mResources.NO, GameCanvas.instance, 8882, null));
			return;
		}
		GameCanvas.msgdlg.setInfo(mResources.REGISTER_TEXT[0] + tfUser.getText() + mResources.REGISTER_TEXT[1], new Command(mResources.ACCEPT, this, 4000, null), null, new Command(mResources.NO, GameCanvas.instance, 8882, null));
		GameCanvas.currentDialog = GameCanvas.msgdlg;
	}

	protected void doRegister(string user)
	{
		isFAQ = false;
		GameMidlet.IP = GameMidlet.ipList[GameMidlet.GetWorldIndex()];
		GameCanvas.startWaitDlg(mResources.CONNECTING);
		GameCanvas.connect(0);
		GameCanvas.startWaitDlg(mResources.REGISTERING);
		Service.gI().setClientType();
		passRe = tfPass.getText();
		if (!Main.isPC)
		{
			Service.gI().requestRegisterNew(user, tfPass.getText(), tfEmail.getText());
		}
		else
		{
			Service.gI().requestRegisterNew(user, tfPass.getText(), tfEmail.getText());
		}
	}

	protected void doGetForgetPass(string user)
	{
		GameMidlet.inFoSMS = mResources.INFO_SEND_SMS_FOGETPASS;
		isFAQ = false;
		GameMidlet.IP = GameMidlet.ipList[GameMidlet.GetWorldIndex()];
		GameCanvas.startWaitDlg(mResources.CONNECTING);
		GameCanvas.connect(1);
		GameCanvas.startWaitDlg(mResources.PLEASEWAIT);
		Service.gI().requestForgetPass(user);
	}

	protected void doGetForgetPassByIMEI(string user, string newpass)
	{
		GameMidlet.inFoSMS = mResources.INFO_SEND_SMS_FOGETPASS;
		isFAQ = false;
		GameMidlet.IP = GameMidlet.ipList[GameMidlet.GetWorldIndex()];
		GameCanvas.startWaitDlg(mResources.CONNECTING);
		GameCanvas.connect(2);
		GameCanvas.startWaitDlg(mResources.PLEASEWAIT);
		Service.gI().requestForgetPassByIMEI(user, Main.IMEI, newpass);
	}

	public void doViewFAQ()
	{
		if (!listFAQ.Equals(string.Empty) || !listFAQ.Equals(string.Empty))
		{
		}
		if (!Session_ME.connected)
		{
			isFAQ = true;
			GameCanvas.connect(3);
		}
		GameCanvas.startWaitDlg();
	}

	protected void doLogin()
	{
		tipid = GameCanvas.gameTick % mResources.tips[Main.isPC ? 1 : 0].Length;
		currentTip = mFont.tahoma_7_white.splitStrInLine(mResources.tips[Main.isPC ? 1 : 0][tipid], GameCanvas.w - ((!Main.isPC) ? 100 : 40));
		isFAQ = false;
		string text = tfUser.getText().ToLower().Trim();
		string text2 = tfPass.getText().ToLower().Trim();
		if (text.Equals("showimei"))
		{
			GameCanvas.startOKDlg("IMEI : " + Main.IMEI);
		}
		else
		{
			if (text == null || text2 == null || false || text.Equals(string.Empty))
			{
				return;
			}
			if (text2.Equals(string.Empty))
			{
				focus = 1;
				tfUser.isFocus = false;
				tfPass.isFocus = true;
				right = tfPass.cmdClear;
				return;
			}
			if (!isAutoLogin)
			{
				GameCanvas.startWaitDlg(mResources.CONNECTING);
			}
			GameCanvas.connect(4);
			GameCanvas.startWaitDlg(mResources.LOGGING);
			Service.gI().setClientType();
			Service.gI().login(text, text2, "2.5.1");
			isLoggingIn = true;
			savePass(text, text2);
			focus = 0;
		}
	}

	public void savePass(string user, string pass)
	{
		if (isCheck)
		{
			RMS.saveRMSInt("check", 1);
			savePass();
		}
		else
		{
			RMS.saveRMSInt("check", 2);
			savePass();
		}
	}
}
