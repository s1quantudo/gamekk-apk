using System;
using UnityEngine;

public partial class GameCanvas
{

	public TField GetActivePcTField()
	{
		if (currentDialog != null)
		{
			if (currentDialog is InputDlg inputDlg && inputDlg.tfInput != null && inputDlg.tfInput.isFocus)
			{
				return inputDlg.tfInput;
			}
			if (currentDialog is Input2Dlg input2Dlg)
			{
				if (input2Dlg.tfInput != null && input2Dlg.tfInput.isFocus)
				{
					return input2Dlg.tfInput;
				}
				if (input2Dlg.tfInput2 != null && input2Dlg.tfInput2.isFocus)
				{
					return input2Dlg.tfInput2;
				}
			}
			return null;
		}
		if (menu != null && menu.showMenu)
		{
			return null;
		}
		if (ChatTextField.gI().isShow)
		{
			return ChatTextField.gI().tfChat;
		}
		if (currentScreen is LoginScr loginScr)
		{
			if (loginScr.tfUser != null && loginScr.tfUser.isFocus)
			{
				return loginScr.tfUser;
			}
			if (loginScr.tfPass != null && loginScr.tfPass.isFocus)
			{
				return loginScr.tfPass;
			}
			if (loginScr.isRes && loginScr.tfRegPass != null && loginScr.tfRegPass.isFocus)
			{
				return loginScr.tfRegPass;
			}
			if (loginScr.isRes && loginScr.tfEmail != null && loginScr.tfEmail.isFocus)
			{
				return loginScr.tfEmail;
			}
			return null;
		}
		if (currentScreen is CreateCharScr && CreateCharScr.tAddName != null && CreateCharScr.tAddName.isFocus)
		{
			return CreateCharScr.tAddName;
		}
		if (currentScreen is RegisterScr regScr && regScr.tf != null)
		{
			for (int i = 0; i < regScr.tf.Length; i++)
			{
				if (regScr.tf[i] != null && regScr.tf[i].isFocus)
				{
					return regScr.tf[i];
				}
			}
			return null;
		}
		if (currentScreen is GameScr gameScr)
		{
			if (GameScr.isPaintTinNhan)
			{
				return TinNhan.GetActivePcTField();
			}
			if (GameScr.isPaintAuctionSale && gameScr.tfText != null && gameScr.tfText.isFocus)
			{
				return gameScr.tfText;
			}
		}
		return null;
	}

	public bool HasFocusedPcTField()
	{
		return GetActivePcTField() != null;
	}

	public void FocusedPcTFieldKeyPressed(int keyCode)
	{
		TField tf = GetActivePcTField();
		if (tf != null)
		{
			tf.keyPressed(keyCode);
		}
	}

	public void PasteFocusedPcTField(string clip)
	{
		TField tf = GetActivePcTField();
		if (tf != null)
		{
			tf.PasteFromPcClipboard(clip);
		}
	}

	public void keyPressed(int keyCode)
	{
		lastTimePress = mSystem.getCurrentTimeMillis();
		if ((keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 122) || keyCode == 10 || keyCode == 8 || keyCode == 13 || keyCode == 32 || keyCode == -8)
		{
			keyAsciiPress = keyCode;
		}
		mapKeyPress(keyCode);
	}

	public int getWidth()
	{
		return (int)ScaleGUI.WIDTH;
	}

	public int getHeight()
	{
		return (int)ScaleGUI.HEIGHT;
	}

	public void mapKeyPress(int keyCode)
	{
		if (currentDialog != null)
		{
			currentDialog.keyPress(keyCode);
			keyAsciiPress = 0;
			return;
		}
		currentScreen.keyPress(keyCode);
		timePutKeyPc = 100;
		switch (keyCode)
		{
		case 48:
			keyHold[0] = true;
			keyPressedz[0] = true;
			break;
		case 49:
			if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow)
			{
				keyHold[1] = true;
				keyPressedz[1] = true;
			}
			break;
		case 51:
			if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow)
			{
				keyHold[3] = true;
				keyPressedz[3] = true;
			}
			break;
		case 55:
			keyHold[7] = true;
			keyPressedz[7] = true;
			break;
		case 57:
			keyHold[9] = true;
			keyPressedz[9] = true;
			break;
		case 42:
			keyHold[10] = true;
			keyPressedz[10] = true;
			break;
		case 35:
			keyHold[11] = true;
			keyPressedz[11] = true;
			break;
		case -21:
		case -6:
			keyHold[12] = true;
			keyPressedz[12] = true;
			break;
		case -22:
		case -7:
			keyHold[13] = true;
			keyPressedz[13] = true;
			break;
		case -5:
		case 10:
		case 13:
			if (currentScreen is GameScr && Char.getMyChar().isAttack && !ChatTextField.gI().isShow && !GameScr.isPaintTinNhan && !GameScr.isPaintInfoMe && !menu.showMenu && currentDialog == null)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[5] = true;
				keyPressedz[5] = true;
			}
			break;
		case -1:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[24] = true;
				keyPressedz[24] = true;
			}
			break;
		case -2:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[25] = true;
				keyPressedz[25] = true;
			}
			break;
		case -3:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[23] = true;
				keyPressedz[23] = true;
			}
			break;
		case -4:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[22] = true;
				keyPressedz[22] = true;
			}
			break;
		case 50:
			if (((currentScreen == GameScr.instance && isMoveNumberPad) || (global::J2meKeypadOverlay.IsActive && !HasFocusedPcTField())) && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale)
			{
				keyHold[2] = true;
				keyPressedz[2] = true;
			}
			break;
		case 52:
			if (((currentScreen == GameScr.instance && isMoveNumberPad) || (global::J2meKeypadOverlay.IsActive && !HasFocusedPcTField())) && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale)
			{
				keyHold[4] = true;
				keyPressedz[4] = true;
			}
			break;
		case 54:
			if (((currentScreen == GameScr.instance && isMoveNumberPad) || (global::J2meKeypadOverlay.IsActive && !HasFocusedPcTField())) && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale)
			{
				keyHold[6] = true;
				keyPressedz[6] = true;
			}
			break;
		case 56:
			if (((currentScreen == GameScr.instance && isMoveNumberPad) || (global::J2meKeypadOverlay.IsActive && !HasFocusedPcTField())) && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale)
			{
				keyHold[8] = true;
				keyPressedz[8] = true;
			}
			break;
		case 53:
			if (global::J2meKeypadOverlay.IsActive && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale && !HasFocusedPcTField())
			{
				keyHold[5] = true;
				keyPressedz[5] = true;
			}
			else if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale)
			{
				keyHold[27] = true;
				keyPressedz[27] = true;
			}
			break;
		case 32:
			if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow && !GameScr.isPaintAuctionSale)
			{
				keyHold[20] = true;
				keyPressedz[20] = true;
			}
			break;
		case 113:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[14] = true;
				keyPressedz[14] = true;
			}
			break;
		case 101:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[15] = true;
				keyPressedz[15] = true;
			}
			break;
		case 119:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[16] = true;
				keyPressedz[16] = true;
			}
			break;
		case 115:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[17] = true;
				keyPressedz[17] = true;
			}
			break;
		case 97:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[18] = true;
				keyPressedz[18] = true;
			}
			break;
		case 100:
			if (currentScreen is GameScr && Char.getMyChar().isAttack)
			{
				clearKeyHold();
				clearKeyPressed();
			}
			else
			{
				keyHold[19] = true;
				keyPressedz[19] = true;
			}
			break;
		case 112:
			if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow)
			{
				keyHold[21] = true;
				keyPressedz[21] = true;
			}
			break;
		case 111:
			if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow)
			{
				keyHold[26] = true;
				keyPressedz[26] = true;
			}
			break;
		case -8:
			if (currentScreen == GameScr.instance && isMoveNumberPad && !ChatTextField.gI().isShow)
			{
				keyHold[27] = true;
				keyPressedz[27] = true;
			}
			break;
		case -23:
			keyHold[29] = true;
			keyPressedz[29] = true;
			break;
		case -24:
			keyHold[30] = true;
			keyPressedz[30] = true;
			break;
		case -25:
			keyHold[31] = true;
			keyPressedz[31] = true;
			break;
		case -26:
			keyHold[32] = true;
			break;
		}
	}

	public void keyReleased(int keyCode)
	{
		keyAsciiPress = 0;
		mapKeyRelease(keyCode);
	}

	public void mapKeyRelease(int keyCode)
	{
		switch (keyCode)
		{
		case 48:
			keyHold[Key.NUM0] = false;
			keyReleasedz[Key.NUM0] = true;
			break;
		case 49:
			keyHold[Key.NUM1] = false;
			keyReleasedz[Key.NUM1] = true;
			break;
		case 51:
			keyHold[Key.NUM3] = false;
			keyReleasedz[Key.NUM3] = true;
			break;
		case 55:
			keyHold[7] = false;
			keyReleasedz[7] = true;
			break;
		case 57:
			keyHold[9] = false;
			keyReleasedz[9] = true;
			break;
		case 42:
			keyHold[10] = false;
			keyReleasedz[10] = true;
			break;
		case 35:
			keyHold[11] = false;
			keyReleasedz[11] = true;
			break;
		case -21:
		case -6:
			keyHold[12] = false;
			keyReleasedz[12] = true;
			break;
		case -22:
		case -7:
			keyHold[13] = false;
			keyReleasedz[13] = true;
			break;
		case -5:
		case 10:
		case 13:
			keyHold[5] = false;
			keyReleasedz[5] = true;
			break;
		case -1:
			keyHold[24] = false;
			break;
		case -38:
			keyHold[2] = false;
			break;
		case -2:
			keyHold[25] = false;
			break;
		case -39:
			keyHold[8] = false;
			break;
		case -3:
			keyHold[23] = false;
			break;
		case -4:
			keyHold[22] = false;
			break;
		case 50:
			keyHold[2] = false;
			keyHold[Key.NUM2] = false;
			keyReleasedz[Key.NUM2] = true;
			break;
		case 52:
			keyHold[4] = false;
			keyHold[Key.NUM4] = false;
			keyReleasedz[Key.NUM4] = true;
			break;
		case 54:
			keyHold[6] = false;
			keyHold[Key.NUM6] = false;
			keyReleasedz[Key.NUM6] = true;
			break;
		case 56:
			keyHold[8] = false;
			keyHold[Key.NUM8] = false;
			keyReleasedz[Key.NUM8] = true;
			break;
		case 53:
			if (global::J2meKeypadOverlay.IsActive)
			{
				keyHold[5] = false;
				keyReleasedz[5] = true;
			}
			keyHold[27] = false;
			keyReleasedz[27] = true;
			break;
		case 32:
			keyHold[20] = false;
			keyReleasedz[20] = true;
			break;
		case 113:
			keyHold[14] = false;
			keyReleasedz[14] = true;
			break;
		case 101:
			keyHold[15] = false;
			keyReleasedz[15] = true;
			break;
		case 119:
			keyHold[16] = false;
			keyReleasedz[16] = true;
			break;
		case 115:
			keyHold[17] = false;
			keyReleasedz[17] = true;
			break;
		case 97:
			keyHold[18] = false;
			keyReleasedz[18] = true;
			break;
		case 100:
			keyHold[19] = false;
			keyReleasedz[19] = true;
			break;
		case 112:
			keyHold[21] = false;
			keyReleasedz[21] = true;
			break;
		case 111:
			keyHold[26] = false;
			keyReleasedz[26] = true;
			break;
		case -8:
			keyHold[27] = true;
			keyPressedz[27] = true;
			break;
		case -23:
			keyHold[29] = false;
			keyReleasedz[29] = true;
			break;
		case -24:
			keyHold[30] = false;
			keyReleasedz[30] = true;
			break;
		case -25:
			keyHold[31] = false;
			keyReleasedz[31] = true;
			break;
		case -26:
			keyHold[32] = false;
			keyPressedz[32] = true;
			break;
		}
	}

	public void pointerDragged(int x, int y)
	{
		if (Res.abs(x - pxLast) >= 10 || Res.abs(y - pyLast) >= 10)
		{
			isPointerClick = false;
		}
		px = x;
		py = y;
		curPos++;
		if (curPos > 3)
		{
			curPos = 0;
		}
		arrPos[curPos] = new Position(x, y);
	}

	public void pointerPressed(int x, int y)
	{
		isPointerJustDown = true;
		isPointerDown = true;
		isPointerJustRelease = false;
		isPointerClick = true;
		lastTimePress = mSystem.getCurrentTimeMillis();
		pxFirst = x;
		pyFirst = y;
		pxLast = x;
		pyLast = y;
		px = x;
		py = y;
	}

	public void pointerReleased(int x, int y)
	{
		isPointerDown = false;
		isPointerJustRelease = true;
		mScreen.keyTouch = -1;
		px = x;
		py = y;
	}

	public static bool isPointerInGame(int x, int y, int w, int h)
	{
		int num;
		int num2;
		if (Screen.width > TileMap.pxw && mGraphics.zoomLevel != 3 && TileMap.mapID == 6)
		{
			num = px + GameScr.cmx + 40;
			num2 = GameScr.cmy + py;
		}
		else
		{
			num = px + GameScr.cmx;
			num2 = GameScr.cmy + py;
		}
		if (!isPointerDown && !isPointerJustRelease)
		{
			return false;
		}
		if (num >= x && num <= x + w && num2 >= y && num2 <= y + h)
		{
			return true;
		}
		return false;
	}

	public static bool isPointerHoldIn(int x, int y, int w, int h)
	{
		if (!isPointerDown && !isPointerJustRelease)
		{
			return false;
		}
		if (px >= x && px <= x + w && py >= y && py <= y + h)
		{
			return true;
		}
		return false;
	}

	public static void clearKeyPressed()
	{
		for (int i = 0; i < keyPressedz.Length; i++)
		{
			keyPressedz[i] = false;
		}
		isPointerJustRelease = false;
	}

	public static void clearKeyHold()
	{
		for (int i = 0; i < keyHold.Length; i++)
		{
			keyHold[i] = false;
		}
	}
}
