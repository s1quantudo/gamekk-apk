using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public override void updateKey()
	{
		if (InfoDlg.isLock)
		{
			return;
		}
		if (isPaintTinNhan)
		{
			TinNhan.updateKey();
			return;
		}
		if (FeaturePanel.isShow)
		{
			FeaturePanel.updateKey();
			return;
		}
		if (global::TouchKeyLayout.IsEditing)
		{
			int edRes = global::TouchKeyLayout.UpdateEditor(
				GameCanvas.getVisibleWidth(), GameCanvas.getVisibleHeight(),
				xL, yL, xR, yR, xU, yU, xD, yD, 34,
				GameCanvas.px, GameCanvas.py,
				GameCanvas.isPointerDown, GameCanvas.isPointerJustRelease, GameCanvas.isPointerClick);
			if (edRes == 1)
			{
				isTouchKey = true;
				RMS.saveRMSInt("isSoftKey", 1);
				SaveAutoSettings();
				InfoMe.addInfo("Đã lưu bố cục phím di chuyển!", 20, mFont.tahoma_7_yellow);
			}
			GameCanvas.clearKeyPressed();
			GameCanvas.clearKeyHold();
			return;
		}
		if (isExpandChat && scrollChatSummary != null)
		{
			scrollChatSummary.updateKey();
		}
		if (GameCanvas.isTouch && !ChatTextField.gI().isShow && !GameCanvas.menu.showMenu && GameCanvas.currentDialog == null)
		{
			doViewMessagebyTouch();
			updateKeyTouchControl();
		}
		checkAuto();
		showCharList();
		GameCanvas.debug("F2", 0);
		if (GameCanvas.currentDialog != null)
		{
			return;
		}
		if (ChatPopup.currentMultilineChatPopup != null)
		{
			Command cmdNextLine = ChatPopup.currentMultilineChatPopup.cmdNextLine;
			if ((GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(cmdNextLine)) && cmdNextLine != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.keyPressedz[5] = false;
				mScreen.keyTouch = -1;
				if (cmdNextLine != null)
				{
					cmdNextLine.performAction();
				}
			}
		}
		else if (!ChatTextField.gI().isShow)
		{
			if (Main.isPC && GameCanvas.keyPressedz[13] && isPaintItemInfo)
			{
				if (isPaintPhucLoi || isPaintHoatDong || isDauGia)
				{
					GameCanvas.keyPressedz[13] = false;
					isPaintItemInfo = false;
					if (scrInfo != null)
					{
						scrInfo.clear();
					}
					Sound.play(Sound.MBClick, 0.5f);
				}
				else if (right == null && cmdItemInfoClose != null)
				{
					GameCanvas.keyPressedz[13] = false;
					cmdItemInfoClose.performAction();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
			if ((GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.left)) && left != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[12] = false;
				mScreen.keyTouch = -1;
				if (left != null)
				{
					left.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
			bool allowTouchRightCmd = !(GameCanvas.isTouch && right == cmdFocus);
			if ((GameCanvas.keyPressedz[13] || (allowTouchRightCmd && mScreen.getCmdPointerLast(GameCanvas.currentScreen.right))) && right != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[13] = false;
				mScreen.keyTouch = -1;
				if (right != null)
				{
					right.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
			if ((GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.center)) && center != null)
			{
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				GameCanvas.keyPressedz[5] = false;
				mScreen.keyTouch = -1;
				if (center != null)
				{
					center.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
			}
		}
		else if (!Main.isMayTinh)
		{
			if (ChatTextField.gI().left != null && (GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(ChatTextField.gI().left)) && ChatTextField.gI().left != null)
			{
				ChatTextField.gI().left.performAction();
			}
			if (ChatTextField.gI().right != null && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(ChatTextField.gI().right)) && ChatTextField.gI().right != null)
			{
				ChatTextField.gI().right.performAction();
			}
			if (ChatTextField.gI().right != null && GameCanvas.keyPressedz[5])
			{
				Out.println("chat>>>>>>>>>>>> " + auto);
				ChatTextField.gI().cmdFireChat.performAction();
				GameCanvas.keyPressedz[5] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
			if (ChatTextField.gI().center != null && (GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(ChatTextField.gI().center)) && ChatTextField.gI().center != null)
			{
				ChatTextField.gI().center.performAction();
			}
		}
		else
		{
			if (ChatTextField.gI().left != null && (GameCanvas.keyPressedz[12] || mScreen.getCmdPointerLast(ChatTextField.gI().left)))
			{
				ChatTextField.gI().left.performAction();
				GameCanvas.keyPressedz[12] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
			if (ChatTextField.gI().right != null && (GameCanvas.keyPressedz[13] || mScreen.getCmdPointerLast(ChatTextField.gI().right)))
			{
				if (ChatTextField.gI().right != null)
				{
					ChatTextField.gI().right.performAction();
				}
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
			}
			if (ChatTextField.gI().right != null && GameCanvas.keyPressedz[5])
			{
				Out.println("chat>>>>>>>>>>>> " + auto);
				ChatTextField.gI().cmdFireChat.performAction();
				GameCanvas.keyPressedz[5] = false;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				auto = saveAuto;
				return;
			}
		}
		updateKeySelectZone();
		updateNpcListModal();
		updateAutoUseConfig();
		GameCanvas.debug("F4", 0);
		updateSelectList();
		updateKeyBuyItemUI();
		GameCanvas.debug("F5", 0);
		updateKeyUIInforMe();
		updateKeyClanInfo();
		DauGiaScr.updateKey();
		PhucLoi.updateKey();
		DCTK.updateKey();
		HoatDong.updateKey();
		Ranking.updateKey();
		AdminPanel.updateKey();
		DameLogScr.updateKey();
		OfflineAutoScr.updateKey();
		FlySwordUi.updateKey();
		updateKeyClanList();
		updateKeyTask();
		GameCanvas.debug("F6", 0);
		updateKeyAlert();
		updateSelectList();
		GameCanvas.debug("F7", 0);
		if (Char.getMyChar().currentMovePoint != null)
		{
			for (int i = 0; i < GameCanvas.keyPressedz.Length; i++)
			{
				if (GameCanvas.keyPressedz[i])
				{
					Char.getMyChar().currentMovePoint = null;
					break;
				}
			}
		}
		GameCanvas.debug("F8", 0);
		if (ChatTextField.gI().isShow && GameCanvas.keyAsciiPress != 0)
		{
			// PC chat đã xử lý trực tiếp trong Main.OnGUI bằng Event.character để giữ tiếng Việt có dấu.
			// Không xử lý lại keyAsciiPress ở đây, nếu không sẽ bị nhân đôi ký tự.
			if (Main.isPC)
			{
				GameCanvas.keyAsciiPress = 0;
			}
			else
			{
				int numChatAscii = GameCanvas.keyAsciiPress;
				if (numChatAscii != 10 && numChatAscii != 13)
				{
					ChatTextField.gI().keyPressed(numChatAscii);
				}
				GameCanvas.keyAsciiPress = 0;
			}
		}
		if (isLockKey)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}
		GameCanvas.debug("F9", 0);
		if (GameCanvas.menu.showMenu || isOpenUI() || Char.isLockKey)
		{
			return;
		}
		if (GameCanvas.keyPressedz[(!Main.isMayTinh) ? 10 : ((!GameCanvas.isChangMapKey) ? 6 : 30)])
		{
			GameCanvas.keyPressedz[(!Main.isMayTinh) ? 10 : ((!GameCanvas.isChangMapKey) ? 6 : 30)] = false;
			Sound.play(Sound.MBClick, 0.5f);
			doUseHP();
		}
		if (GameCanvas.keyPressedz[(!Main.isMayTinh) ? 11 : ((!GameCanvas.isChangMapKey) ? 7 : 31)])
		{
			GameCanvas.keyPressedz[(!Main.isMayTinh) ? 11 : ((!GameCanvas.isChangMapKey) ? 7 : 31)] = false;
			Sound.play(Sound.MBClick, 0.5f);
			doUseMP();
		}
		if (Char.getMyChar().skillPaint != null)
		{
			return;
		}
		if (Main.isMayTinh && ChatTextField.gI().isShow)
		{
			GameCanvas.clearKeyPressed();
			return;
		}
		if (!Char.getMyChar().isCaptcha)
		{
			if (Char.getMyChar().tryHandleSwordFlightInput())
			{
			}
			else if (Char.getMyChar().statusMe == 1)
			{
				GameCanvas.debug("F10", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(0);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM1])
				{
					Char.getMyChar().cdir = -1;
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(-4);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM3])
				{
					Char.getMyChar().cdir = 1;
					if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						setCharJump(4);
					}
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					Char.getMyChar().isAttack = false;
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						Char.getMyChar().statusMe = 2;
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					Char.getMyChar().isAttack = false;
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else if (!Char.getMyChar().isLockMove && !Char.getMyChar().isBlinking)
					{
						Char.getMyChar().statusMe = 2;
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
			}
			else if (Char.getMyChar().statusMe == 2)
			{
				GameCanvas.debug("F11", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM1])
				{
					Char.getMyChar().cdir = -1;
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().cvx = -4;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM3])
				{
					Char.getMyChar().cdir = 1;
					Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
					Char.getMyChar().cvx = 4;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed() + Char.getMyChar().cBonusSpeed;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed() + Char.getMyChar().cBonusSpeed;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 3)
			{
				GameCanvas.debug("F12", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[Key.NUM1] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[Key.NUM3] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
				if ((GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[Key.NUM1] || GameCanvas.keyHold[Key.NUM3] || GameCanvas.keyHold[24]) && Char.getMyChar().canJumpHigh && Char.getMyChar().cp1 == 0 && Char.getMyChar().cvy > -4)
				{
					Char.getMyChar().cp1++;
					Char.getMyChar().cvy = -7;
				}
			}
			else if (Char.getMyChar().statusMe == 4)
			{
				GameCanvas.debug("F13", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyPressedz[2] || GameCanvas.keyHold[24])
				{
					GameCanvas.clearKeyPressed();
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().getSpeed();
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().getSpeed();
					}
				}
			}
			else if (Char.getMyChar().statusMe == 10)
			{
				GameCanvas.debug("F14", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = -10;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
				else if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -5;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = 5;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 7)
			{
				GameCanvas.debug("F15", 0);
				if (GameCanvas.keyPressedz[5])
				{
					GameCanvas.keyPressedz[5] = false;
				}
				if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
				{
					if (Char.getMyChar().cdir == 1)
					{
						Char.getMyChar().cdir = -1;
					}
					else
					{
						Char.getMyChar().cvx = -Char.getMyChar().cspeed + 2;
					}
				}
				else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
				{
					if (Char.getMyChar().cdir == -1)
					{
						Char.getMyChar().cdir = 1;
					}
					else
					{
						Char.getMyChar().cvx = Char.getMyChar().cspeed - 2;
					}
				}
			}
			else if (Char.getMyChar().statusMe == 11)
			{
				GameCanvas.debug("F16", 0);
				if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
				{
					GameCanvas.keyPressedz[5] = false;
					GameCanvas.keyPressedz[20] = false;
					doFire(false);
				}
				if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
				{
					Char.getMyChar().cvy = -10;
					Char.getMyChar().statusMe = 3;
					Char.getMyChar().cp1 = 0;
				}
			}
		}
		else
		{
			updateKeyCaptcha();
		}
		GameCanvas.debug("F17", 0);
		// Đã bỏ cơ chế ấn nút xuống / phím 8 để đổi chiêu nhằm dành trọn nút xuống cho Ngự Kiếm Phi Hành.
		GameCanvas.debug("F20", 0);
		if (GameCanvas.keyAsciiPress != 0)
		{
			if (!Main.isPC)
			{
				if (TField.isQwerty && !global::J2meKeypadOverlay.IsActive)
				{
					if (GameCanvas.keyAsciiPress == 113)
					{
						isShortcut = true;
						if (keySkill[0] != null)
						{
							doUseSkill(keySkill[0], true, true);
						}
					}
					else if (GameCanvas.keyAsciiPress == 119)
					{
						isShortcut = true;
						if (keySkill[1] != null)
						{
							doUseSkill(keySkill[1], true, true);
						}
					}
					else if (GameCanvas.keyAsciiPress == 101)
					{
						isShortcut = true;
						if (keySkill[2] != null)
						{
							doUseSkill(keySkill[2], true, true);
						}
					}
					else
					{
						if (!Main.isPC)
						{
							ChatTextField.gI().startChat(GameCanvas.keyAsciiPress, this, mResources.PUBLICCHAT[0]);
						}
						Out.println("day >>>>  " + GameCanvas.keyAsciiPress);
					}
				}
				else if (!GameCanvas.isMoveNumberPad)
				{
					ChatTextField.gI().startChat(GameCanvas.keyAsciiPress, this, mResources.PUBLICCHAT[0]);
				}
				else if (GameCanvas.keyAsciiPress == 55)
				{
					isShortcut = true;
					if (keySkill[0] != null)
					{
						doUseSkill(keySkill[0], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 56)
				{
					// Bản dọc (J2ME): bỏ cơ chế phím 8 là phím tắt W (keySkill[1]), dành phím 8 cho thao tác đi/bay xuống.
					if (!GameCanvas.isPortraitUI() && !global::J2meKeypadOverlay.IsActive)
					{
						isShortcut = true;
						if (keySkill[1] != null)
						{
							doUseSkill(keySkill[1], true, true);
						}
					}
				}
				else if (GameCanvas.keyAsciiPress == 57)
				{
					isShortcut = true;
					if (keySkill[2] != null)
					{
						doUseSkill(keySkill[2], true, true);
					}
				}
				else if (GameCanvas.keyAsciiPress == 48)
				{
					ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				}
			}
			else if (!GameCanvas.isChangMapKey)
			{
				if (GameCanvas.keyAsciiPress == 48)
				{
					saveAuto = 0;
					saveAuto = auto;
					Sound.play(Sound.MBClick, 0.5f);
					ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
				}
			}
			else if (GameCanvas.keyAsciiPress == 49)
			{
				saveAuto = 0;
				saveAuto = auto;
				Sound.play(Sound.MBClick, 0.5f);
				ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
			}
			GameCanvas.keyAsciiPress = 0;
		}
		GameCanvas.clearKeyPressed();
		GameCanvas.debug("F23", 0);
	}

	public void resetKeyNotRelease()
	{
		if (GameCanvas.timePutKeyPc > 0)
		{
			GameCanvas.timePutKeyPc--;
		}
		if (GameCanvas.timePutKeyPc <= 0)
		{
			GameCanvas.timePutKeyPc = 0;
			if (Main.isPC && (Char.getMyChar().statusMe == 2 || Char.getMyChar().statusMe == 3 || Char.getMyChar().statusMe == 4))
			{
				bool[] keyHold = GameCanvas.keyHold;
				int nUM = Key.NUM2;
				bool[] keyHold2 = GameCanvas.keyHold;
				int nUM2 = Key.NUM4;
				bool[] keyHold3 = GameCanvas.keyHold;
				int nUM3 = Key.NUM6;
				bool[] keyHold4 = GameCanvas.keyHold;
				bool flag;
				GameCanvas.keyHold[23] = (flag = (GameCanvas.keyHold[24] = false));
				GameCanvas.keyHold[25] = false;
				GameCanvas.keyHold[Key.NUM8] = false;
				GameCanvas.keyHold[8] = false;
				keyHold4[22] = flag;
				keyHold3[nUM3] = flag;
				keyHold2[nUM2] = flag;
				keyHold[nUM] = flag;
			}
		}
	}

	private bool isPointInCombatClusterGuard(int px, int py)
	{
		if (px < 0 || py < 0 || hudButtonTab != 0)
		{
			return false;
		}
		// Nút Đánh (right.png 50x50) + đệm chống xuyên xung quanh
		if (Res.inRect(xF - 6, yF - 6, 62, 62, px, py))
		{
			return true;
		}
		if (GameCanvas.isTouchControlSmallScreen)
		{
			if (Char.getMyChar().vSkill.size() >= 2 && onScreenSkill != null)
			{
				for (int i = 1; i < onScreenSkill.Length; i++)
				{
					if (Res.inRect(xSkill + xS[i] - 4, yS[i] - 4, 42, 42, px, py))
					{
						return true;
					}
				}
			}
			return false;
		}
		// Khối chính góc dưới-phải (bao kín nút Đánh, 4 ô Skill và toàn bộ khe hở giữa chúng tới mép màn hình)
		int s2x = (xS != null && xS.Length > 2) ? (xSkill + xS[2]) : (gW - 110);
		int s3y = (yS != null && yS.Length > 3) ? yS[3] : (gH - 96);
		if (px >= s2x - 6 && py >= s3y - 6)
		{
			return true;
		}
		// Vòng cung trên của cụm chiến đấu (Auto, Đổi mục tiêu xTG, Nhảy tới mục tiêu Jump)
		if (px >= getAutoBtnX() - 6 && py >= yTG - 6)
		{
			return true;
		}
		if (px >= getJumpBtnX() - 6 && py >= getJumpBtnY() - 6)
		{
			return true;
		}
		// Cánh trái dưới của cụm chiến đấu (HP, MP)
		if (Char.getMyChar().ctaskId > 1 && px >= xHP - 6 && py >= yHP - 6)
		{
			return true;
		}
		return false;
	}

	private bool isPointInMoveClusterGuard(int px, int py)
	{
		if (px < 0 || py < 0)
		{
			return false;
		}
		int modX = getModMenuX();
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modY = GameCanvas.getBottomSafeBaselineY() - btnH;
		int modW = (imgbtnlmini != null) ? System.Math.Max(50, mGraphics.getImageWidth(imgbtnlmini)) : 50;
		if (Res.inRect(modX - 3, modY - 2, modW + 6, btnH + 4, px, py))
		{
			return true;
		}
		if (!isTouchKey)
		{
			return px <= 128 && py >= GameCanvas.h - 128;
		}
		if (!Main.isPC)
		{
			int visW = GameCanvas.getVisibleWidth();
			int visH = GameCanvas.getVisibleHeight();
			int cxL, cyL, cxR, cyR, cxU, cyU, cxD, cyD;
			float scL, scR, scU, scD;
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);
			global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_DOWN,  xD, yD, 34, visW, visH, out cxD, out cyD, out scD);

			int halfU = System.Math.Max(12, (int)(17f * scU));
			int diagW = System.Math.Max(16, (int)(26f * scU));
			if (Res.inRect(cxU - halfU - diagW - 4, cyU - halfU - 4, (halfU + diagW) * 2 + 8, halfU * 2 + 8, px, py))
			{
				return true;
			}
			int rL = System.Math.Max(18, (int)(19f * scL)) + 4;
			int rR = System.Math.Max(19, (int)(21f * scR)) + 4;
			int rD = System.Math.Max(19, (int)(21f * scD)) + 4;
			if (Res.inRect(cxL - rL, cyL - rL, rL * 2, rL * 2, px, py)
				|| Res.inRect(cxR - rR, cyR - rR, rR * 2, rR * 2, px, py)
				|| Res.inRect(cxD - rD, cyD - rD, rD * 2, rD * 2, px, py))
			{
				return true;
			}
			// Vùng nối giữa phím Trái, Xuống và phím Phải dưới đáy trái
			int minMoveX = System.Math.Min(System.Math.Min(cxL - rL, cxD - rD), cxU - halfU - diagW);
			int maxMoveX = System.Math.Max(System.Math.Max(cxR + rR, cxD + rD), cxU + halfU + diagW);
			int minMoveY = System.Math.Min(System.Math.Min(cyL - rL, cyR - rR), cyD - rD);
			if (px >= minMoveX && px <= maxMoveX && py >= minMoveY)
			{
				return true;
			}
		}
		return false;
	}

	private void updateKeyPortraitTouchControl()
	{
		bool flag = false;
		mScreen.keyTouch = -1;
		if (GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null
			|| GameCanvas.menu.showMenu || isPaintPopup() || ChatTextField.gI().isShow || FeaturePanel.isShow)
		{
			return;
		}

		// 1. MiniMap (góc trên-phải)
		if (GameCanvas.isPointerHoldIn(TileMap.posMiniMapX - 2, TileMap.posMiniMapY - 2, TileMap.wMiniMap + 4, TileMap.hMiniMap + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doShowMap();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				return;
			}
		}
		if (handleFlySwordLockBtnTouch(ref flag))
		{
			return;
		}

		// 2. Cụm 4 icon góc dưới-trái: Hàng trên [10 Tab][Auto] | Hàng dưới đáy [Menu][Túi đồ] + Góc dưới-phải [Mod]
		int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
		getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);

		if (isPaintGridMenu)
		{
			if (GameCanvas.isPointerHoldIn(xTray - 2, yTray - 2, btnSz + 4, btnSz + 4))
			{
				flag = true;
				mScreen.keyTouch = 22;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					isExpandTopGrid = !isExpandTopGrid;
					isMenuCustomOpen = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					return;
				}
			}
			if (isExpandTopGrid)
			{
				int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
				getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);
				bool hitTray = false;
				for (int col = 0; col < 5; col++)
				{
					int cellCx = col0Cx + col * colPitch;
					if (GameCanvas.isPointerHoldIn(cellCx - 14, row1Cy - 14, 28, 28))
					{
						mScreen.keyTouch = 15;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							if (col == 0) doPhucLoi();
							else if (col == 1) doHoatDong();
							else if (col == 2) doDauGia();
							else if (col == 3) { svTitle = string.Empty; svAction = string.Empty; doOpenUI(4); }
							else if (col == 4) Service.gI().luckyDraw(101, string.Empty, typeLucky_Draw);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
					if (GameCanvas.isPointerHoldIn(cellCx - 14, row2Cy - 14, 28, 28))
					{
						mScreen.keyTouch = 30 + col;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							performHudShortcut(col);
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
				{
					int adminBtnX = pX + 6;
					int adminBtnY = row2Cy + 13 + 5;
					int adminBtnW = pW - 12;
					int adminBtnH = 20;
					if (GameCanvas.isPointerHoldIn(adminBtnX, adminBtnY, adminBtnW, adminBtnH))
					{
						mScreen.keyTouch = 39;
						hitTray = true;
						flag = true;
						if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
						{
							Sound.play(Sound.MBClick, 0.5f);
							isExpandTopGrid = false;
							doAdminPanel();
							GameCanvas.isPointerJustRelease = false;
							GameCanvas.isPointerClick = false;
							return;
						}
					}
				}
				if (!hitTray && GameCanvas.isPointerHoldIn(pX, pY, pW, pH))
				{
					flag = true;
				}
				else if (!hitTray && !flag && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					isExpandTopGrid = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
					return;
				}
			}
		}
		else
		{
			isExpandTopGrid = false;
		}

		// Icon Auto nhanh (hàng trên bên phải 10 Tab)
		if (GameCanvas.isPointerHoldIn(xAuto - 2, yAuto - 2, btnSz + 4, btnSz + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				isExpandTopGrid = false;
				isMenuCustomOpen = false;
				bool isAnyAutoActive = IsAutoActiveState();
				if (isAnyAutoActive)
				{
					Handle.Abort();
					auto = 0;
					isTudanh = false;
					ChatPopup.addChatPopupMultiLine("[NSO] Tắt Auto", 1000, Char.getMyChar());
				}
				else
				{
					Handle.TS(-1);
					ChatPopup.addChatPopupMultiLine("[NSO] Bật Tàn Sát", 1000, Char.getMyChar());
				}
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}

		// Icon Menu (dưới đáy góc trái) -> mở Menu ngang bản 40
		if (GameCanvas.isPointerHoldIn(xMenu - 2, yMenu - 2, btnSz + 4, btnSz + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				isMenuCustomOpen = false;
				actMenu();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}

		// Icon Túi đồ / Hành trang (bên phải Menu)
		if (GameCanvas.isPointerHoldIn(xBag - 2, yBag - 2, btnSz + 4, btnSz + 4))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				isMenuCustomOpen = false;
				doBag();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}

		// Các mục popup dọc của nút Mod (kiểm tra trước nút Mod chính)
		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();
			int subX, subW, subH, baseY;
			getPortraitModPopupLayout(out subX, out subW, out subH, out baseY);
			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = baseY - (i + 1) * (subH + 2);
				if (GameCanvas.isPointerHoldIn(subX - 2, btnY, subW + 4, subH))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						Sound.play(Sound.MBClick, 0.5f);
						handleCustomMenuClick(label);
						GameCanvas.isPointerJustRelease = false;
						GameCanvas.isPointerClick = false;
						return;
					}
				}
			}
		}

		// Nút Mod (góc dưới-phải) -> bật/tắt danh sách popup dọc ngay trên nút Mod
		if (GameCanvas.isPointerHoldIn(xMod - 2, yMod - 2, modW + 4, modH + 4))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isMenuCustomOpen = !isMenuCustomOpen;
				if (isMenuCustomOpen) isExpandTopGrid = false;
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
				return;
			}
		}

		// Chạm ra ngoài sẽ đóng popup Mod gọn gàng
		if (isMenuCustomOpen && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && !flag)
		{
			isMenuCustomOpen = false;
			GameCanvas.isPointerJustRelease = false;
			GameCanvas.isPointerClick = false;
			flag = true;
			return;
		}

		// Danh sách nhân vật trong khu (nếu đang bật)
		updatePointerHudCharList(ref flag);

		// 3. 5 ô kỹ năng ở giữa dưới cùng (hoặc 2 nút chức năng Quay về / Hồi sinh ở giữa khi chết)
		if (center != cmdDead)
		{
			for (int i = 0; i < 5; i++)
			{
				int sx, sy, sz;
				getPortraitSkillSlotRect(i, out sx, out sy, out sz);
				if (GameCanvas.isPointerHoldIn(sx - 1, sy - 1, sz + 2, sz + 2))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						Skill sk = getPortraitHotbarSkill(i);
						if (sk != null)
						{
							doUseSkill(sk, true, true);
						}
						Sound.play(Sound.MBClick, 0.4f);
						GameCanvas.isPointerClick = false;
						GameCanvas.isPointerJustRelease = false;
						return;
					}
				}
			}
		}
		else
		{
			int btn1X, btn2X, btnY, btnW, btnH;
			getPortraitDeadButtonsLayout(out btn1X, out btn2X, out btnY, out btnW, out btnH);
			if (GameCanvas.isPointerHoldIn(btn1X - 2, btnY - 2, btnW + 4, btnH + 4))
			{
				flag = true;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					Service.gI().returnTownFromDead();
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					return;
				}
			}
			if (GameCanvas.isPointerHoldIn(btn2X - 2, btnY - 2, btnW + 4, btnH + 4))
			{
				flag = true;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					Service.gI().wakeUpFromDead();
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					return;
				}
			}
		}

		// 4. Thanh HP/MP góc trên-trái (chạm ô cấp mở Thông tin, phần còn lại chặn xuyên chạm)
		int barX, barY, barW, barH, miniX, miniY, miniW, miniH;
		getPortraitHudBarRect(out barX, out barY, out barW, out barH, out miniX, out miniY, out miniW, out miniH);
		if (GameCanvas.isPointerHoldIn(barX, barY, 32, barH))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				doOpenUI(40);
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				return;
			}
		}
		else if (GameCanvas.isPointerHoldIn(barX, barY, barW, barH))
		{
			flag = true;
		}

		if (!flag)
		{
			doFocusbyTouch();
		}
	}
}
