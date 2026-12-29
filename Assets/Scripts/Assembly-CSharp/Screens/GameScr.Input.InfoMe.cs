using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void updateKeyTouchControl()
	{
		if (GameCanvas.isPortraitUI())
		{
			updateKeyPortraitTouchControl();
			return;
		}
		bool flag = false;
		mScreen.keyTouch = -1;
		if (GameCanvas.isPointerHoldIn(TileMap.posMiniMapX, TileMap.posMiniMapY, TileMap.wMiniMap, TileMap.hMiniMap))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doShowMap();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
			}
		}
		if (handleFlySwordLockBtnTouch(ref flag))
		{
			return;
		}
		if (!GameCanvas.isTouch || (GameCanvas.menu.showMenu && GameCanvas.isTouchControlSmallScreen) || GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return;
		}
		if (GameCanvas.isTouch && (GameCanvas.isPointerDown || GameCanvas.isPointerClick || GameCanvas.isPointerJustRelease))
		{
			string text = string.Empty + Char.getMyChar().clevel;
			int num = mFont.bigNumber_yellow.getWidth(text);
			int num2 = mFont.bigNumber_yellow.getHeight();
			int num3 = hpBarX - 25;
			int num4 = hpBarY + 1;
			if (GameCanvas.isPointerHoldIn(num3 - num / 2 - 6, num4 - 4, num + 12, num2 + 8))
			{
				flag = true;
				mScreen.keyTouch = 15;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					doOpenUI(40);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}
		}
		int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
		getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
		if (isPaintGridMenu)
		{
			if (GameCanvas.isPointerHoldIn(topCxChange - 16, topCy - 16, 32, 32))
			{
				flag = true;
				mScreen.keyTouch = 22;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Sound.play(Sound.MBClick, 0.5f);
					isExpandTopGrid = !isExpandTopGrid;
					if (isExpandTopGrid) isMenuCustomOpen = false;
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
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
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row1Cy - 16, 32, 32))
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
					if (GameCanvas.isPointerHoldIn(cellCx - 16, row2Cy - 16, 32, 32))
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
					int adminBtnX = pX + 8;
					int adminBtnY = row2Cy + 15 + 7;
					int adminBtnW = pW - 16;
					int adminBtnH = 22;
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
					flag = true;
					return;
				}
			}
		}
		else
		{
			isExpandTopGrid = false;
		}

		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modBtnW = (imgbtnlmini != null) ? System.Math.Max(50, mGraphics.getImageWidth(imgbtnlmini)) : 50;
		int xModMenu = getModMenuX();
		int yModMenu = GameCanvas.getBottomSafeBaselineY() - btnH;
		// Logic for buttons in Custom Mod Menu - Checked BEFORE main Mod button
		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();
			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = yModMenu - (i + 1) * (btnH + 2);
				if (GameCanvas.isPointerHoldIn(xModMenu - 3, btnY, modBtnW + 6, btnH))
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

		// Custom Mod Menu button (Toggle)
		if (GameCanvas.isPointerHoldIn(xModMenu - 3, yModMenu - 2, modBtnW + 6, btnH + 4))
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
			}
		}

		// Close Custom Menu if clicking outside
		if (isMenuCustomOpen && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && !flag)
		{
			isMenuCustomOpen = false;
		}

		// Panel Doi & HUD Danh Sach Nhan Vat
		updatePointerNhiemVuDoi(ref flag);
		updatePointerHudCharList(ref flag);

		// Hành trang button (Top-right primary bar)
		if (GameCanvas.isPointerHoldIn(topCxBag - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				doBag();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
		// Chat button (Top-right primary bar)
		if (GameCanvas.isPointerHoldIn(topCxChat - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				if (!Main.isPC)
				{
					ChatTextField.gI().startChat(this, mResources.PUBLICCHAT[0]);
				}
				else
				{
					ChatTextField.gI().startChatPC(this, mResources.PUBLICCHAT[0], true);
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}
		// Menu button (Top-right primary bar, right beside MiniMap)
		if (GameCanvas.isPointerHoldIn(topCxMenu - 16, topCy - 16, 32, 32))
		{
			flag = true;
			mScreen.keyTouch = 15;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				isExpandTopGrid = false;
				actMenu();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		// Khiên chặn click xuyên cho toàn bộ cụm nút chiến đấu (góc phải-dưới) & cụm di chuyển/joystick (góc trái-dưới)
		if (!Char.getMyChar().isCaptcha && !isNotPaintTouchControl()
			&& (GameCanvas.isPointerDown || GameCanvas.isPointerClick || GameCanvas.isPointerJustRelease))
		{
			if (isPointInCombatClusterGuard(GameCanvas.px, GameCanvas.py)
				|| isPointInCombatClusterGuard(GameCanvas.pxFirst, GameCanvas.pyFirst)
				|| isPointInMoveClusterGuard(GameCanvas.px, GameCanvas.py)
				|| isPointInMoveClusterGuard(GameCanvas.pxFirst, GameCanvas.pyFirst))
			{
				flag = true;
			}
		}

		// Jump to Focus button (Right-thumb outer combat arc)
		if (!global::J2meKeypadOverlay.IsActive && GameCanvas.isPointerHoldIn(getJumpBtnX(), getJumpBtnY(), 34, 34))
		{
			flag = true;
			mScreen.keyTouch = 21;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				doJumpToFocus();
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		if (!Char.getMyChar().isCaptcha)
		{
			if (isNotPaintTouchControl())
			{
				return;
			}
			if (!isTouchKey)
			{
				gamePad.update();
			}
			else if (!Main.isPC)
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
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxU, cyU, 34, scU))
				{
					mScreen.keyTouch = 3;
					GameCanvas.keyHold[2] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[2] = false;
				}
				if (GameCanvas.isPointerHoldIn(cxU - halfU - diagW, cyU - halfU, diagW, halfU * 2))
				{
					GameCanvas.keyHold[1] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[1] = false;
				}
				if (GameCanvas.isPointerHoldIn(cxU + halfU, cyU - halfU, diagW, halfU * 2))
				{
					GameCanvas.keyHold[3] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[3] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxL, cyL, 34, scL))
				{
					mScreen.keyTouch = 4;
					GameCanvas.keyHold[4] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[4] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxR, cyR, 38, scR))
				{
					mScreen.keyTouch = 6;
					GameCanvas.keyHold[6] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[6] = false;
				}
				if (GameCanvas.isPointerDown && global::TouchKeyLayout.IsPointerInKey(GameCanvas.px, GameCanvas.py, cxD, cyD, 38, scD))
				{
					mScreen.keyTouch = 8;
					GameCanvas.keyHold[8] = true;
					resetAuto();
					flag = true;
				}
				else if (GameCanvas.isPointerDown)
				{
					GameCanvas.keyHold[8] = false;
				}
			}
			hudButtonTab = 0;
			// Ảnh right.png kích thước logic 50x50 -> căn giữa chuẩn hitbox (xF - 2, yF - 2, 54, 54)
			if (hudButtonTab == 0 && GameCanvas.isPointerHoldIn(xF - 2, yF - 2, 54, 54))
			{
				flag = true;
				GameCanvas.keyHold[5] = true;
				mScreen.keyTouch = 5;
				if (GameCanvas.isPointerJustRelease)
				{
					GameCanvas.keyPressedz[5] = true;
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
					selectedIndexSkill = 0;
					// Kích hoạt skill index 0 ngay khi nhấn nút right (giống nhấn skill button bình thường)
					if (onScreenSkill != null && onScreenSkill.Length > 0 && onScreenSkill[0] != null)
					{
						doUseSkill(onScreenSkill[0], false, true);
					}
				}
			}
		}
		else
		{
			updateTouchCaptcha();
		}
		if (hudButtonTab == 0 && Char.getMyChar().ctaskId > 1)
		{
			if (GameCanvas.isPointerHoldIn(xMP, yMP, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 11;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doUseMP();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
			if (GameCanvas.isPointerHoldIn(xHP, yHP, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 10;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					doUseHP();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
			if (GameCanvas.isPointerHoldIn(xTG, yTG, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 13;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					Char.getMyChar().findNextFocusByKey();
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerClick = false;
					GameCanvas.isPointerJustRelease = false;
				}
			}
		}
		// Nút auto (xAutoBtn, yAutoBtn) - toggle Tàn Sát / Tắt Auto độc lập từng tab
		if (hudButtonTab == 0)
		{
			int _xBtn1 = getAutoBtnX();
			int _yBtn12 = getAutoBtnY();
			if (GameCanvas.isPointerHoldIn(_xBtn1, _yBtn12, 34, 34))
			{
				flag = true;
				mScreen.keyTouch = 20;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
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
				}
			}
		}
		if (hudButtonTab == 0 && Char.getMyChar().vSkill.size() >= 2)
		{
			for (int i = 1; i < onScreenSkill.Length; i++)
			{
				if (GameCanvas.isPointerHoldIn(xSkill + xS[i], yS[i], 34, 34))
				{
					flag = true;
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						selectedIndexSkill = i;
						GameCanvas.isPointerClick = false;
						GameCanvas.isPointerJustRelease = false;
						Skill skill = onScreenSkill[selectedIndexSkill];
						if (skill != null)
						{
							doUseSkill(skill, false, true);
						}
						isShortcut = true;
					}
					break;
				}
			}
		}
		if (hudButtonTab == 0 && Main.isPC)
		{
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 1 : 6])
			{
				GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 1 : 6] = false;
				Skill skill2 = onScreenSkill[0];
				doUseSkill(skill2, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 7 : 2])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 7 : 2] = false;
				Skill skill3 = onScreenSkill[1];
				doUseSkill(skill3, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 8 : 3])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 8 : 3] = false;
				Skill skill4 = onScreenSkill[2];
				doUseSkill(skill4, false, true);
			}
			if (GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 9 : 4])
			{
				GameCanvas.keyPressedz[GameCanvas.isChangMapKey ? 9 : 4] = false;
				Skill skill5 = onScreenSkill[3];
				doUseSkill(skill5, false, true);
			}
			if (GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 27 : 0])
			{
				GameCanvas.keyPressedz[(!GameCanvas.isChangMapKey) ? 27 : 0] = false;
				Skill skill6 = onScreenSkill[4];
				doUseSkill(skill6, false, true);
			}
		}
		if (GameCanvas.isPointerJustRelease)
		{
			GameCanvas.keyHold[Key.NUM1] = false;
			GameCanvas.keyHold[Key.NUM2] = false;
			GameCanvas.keyHold[Key.NUM3] = false;
			GameCanvas.keyHold[Key.NUM4] = false;
			GameCanvas.keyHold[Key.NUM6] = false;
			GameCanvas.keyHold[Key.NUM8] = false;
			GameCanvas.keyHold[8] = false;
			GameCanvas.keyHold[22] = false;
			GameCanvas.keyHold[23] = false;
			GameCanvas.keyHold[24] = false;
			GameCanvas.keyHold[25] = false;
		}
		if (!flag)
		{
			doFocusbyTouch();
		}
	}

	public void updateKeyUIInforMe()
	{
		if (!isPaintInfoMe || indexMenu == -1 || GameCanvas.currentDialog != null || (isselectedRow >= 1 && indexMenu == 1))
		{
			return;
		}
		if (indexTitle == 0)
		{
			left = (center = null);
			if (indexMenu == 0)
			{
				left = new Command(mResources.SORT, 110221);
			}
			if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexTitle = 1;
				indexSelect = 0;
				indexRow = 0;
				scrMain.clear();
				scrInfo.clear();
				setLCR();
			}
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu--;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu--;
				scrMain.clear();
				scrInfo.clear();
				if (currentCharViewInfo.charID != Char.getMyChar().charID)
				{
					if (indexMenu < 3)
					{
						indexMenu = 5;
					}
				}
				else if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				doMiniMenuInforMe();
			}
			if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect = 0;
				indexRow = -1;
				indexMenu++;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu++;
				scrMain.clear();
				scrInfo.clear();
				if (currentCharViewInfo.charID != Char.getMyChar().charID)
				{
					if (indexMenu > 5)
					{
						indexMenu = 3;
					}
				}
				else if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
				doMiniMenuInforMe();
			}
			setLCR();
		}
		else if (isPaintItemInfo && !hasLiveItemInfoPane())
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexRow--;
				if (indexRow < 0)
				{
					indexRow = indexRowMax - 1;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
		}
		else if (indexMenu == 0)
		{
			if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect--;
				if (indexSelect < 0)
				{
					indexSelect = Char.getMyChar().arrItemBag.Length - 1;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect++;
				if (indexSelect >= Char.getMyChar().arrItemBag.Length)
				{
					indexSelect = 0;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (indexSelect + columns <= Char.getMyChar().arrItemBag.Length - 1)
				{
					indexSelect += columns;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexSelect >= 0 && indexSelect < columns)
				{
					indexTitle = 0;
					indexSelect = 0;
				}
				else if (indexSelect - columns >= 0)
				{
					indexSelect -= columns;
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect / columns * scrMain.ITEM_SIZE);
			}
		}
		else if (indexMenu == 1)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexTitle == 1 && indexRow == -1)
				{
					indexTitle--;
				}
				else if (indexTitle == 1 && indexRow >= 0)
				{
					indexRow--;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				if (indexTitle == 0)
				{
					indexTitle++;
				}
				else if (indexTitle == 1)
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				left = (center = null);
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = Char.getMyChar().nClass.skillTemplates.Length - 1;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect++;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = 0;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
		}
		else if (indexMenu == 2)
		{
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				indexTitle--;
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexTitle++;
				if (indexTitle >= 5)
				{
					indexTitle = 1;
				}
				left = (center = null);
				setLCR();
			}
		}
		else if (indexMenu == 3)
		{
			if (indexRow < 0)
			{
				indexRow = 0;
			}
			if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexRow == 0)
				{
					indexTitle--;
					indexRow = -1;
				}
				else
				{
					indexRow--;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexRow++;
				if (indexRow >= indexRowMax)
				{
					indexRow = 0;
				}
				scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
			}
		}
		else if (indexMenu == 4)
		{
			int num = indexSelect;
			if (indexSelect == 11 || indexSelect == 12 || indexSelect == 13 || indexSelect == 14)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[24] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 9)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect -= 2;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
				{
					indexSelect = 15;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 10)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect -= 2;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect++;
				}
			}
			else if (indexSelect == 15)
			{
				if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
				{
					indexSelect = 9;
				}
				else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
				{
					indexSelect--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22] || GameCanvas.keyPressedz[25])
				{
					indexSelect = 0;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM2] || GameCanvas.keyPressedz[24])
			{
				if (indexSelect <= 1)
				{
					indexSelect = 0;
					indexTitle = 0;
				}
				else
				{
					indexSelect -= 2;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexSelect += 2;
				if (indexSelect > 15)
				{
					indexSelect = 0;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				indexSelect--;
				if (indexSelect < 0)
				{
					indexSelect = 15;
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				indexSelect++;
				if (indexSelect > 11)
				{
					indexSelect = 0;
				}
			}
			if (num != indexSelect)
			{
				left = (center = null);
				setLCR();
			}
		}
		else if (indexMenu == 5)
		{
			if (GameCanvas.keyPressedz[Key.NUM2])
			{
				if (indexSelect == 4)
				{
					indexSelect = 0;
					indexTitle--;
				}
				else
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = 0;
						indexTitle--;
					}
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4] || GameCanvas.keyPressedz[23])
			{
				if (indexSelect >= 2 && indexSelect != 4)
				{
					indexSelect = 4;
				}
				else
				{
					indexSelect = 0;
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM6] || GameCanvas.keyPressedz[22])
			{
				if (indexSelect < 2)
				{
					indexSelect = 4;
				}
				else
				{
					indexSelect = 2;
				}
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM8] || GameCanvas.keyPressedz[25])
			{
				indexSelect++;
				if (indexSelect >= 4)
				{
					indexSelect = 0;
				}
				setLCR();
			}
		}
		else if (indexMenu == 6)
		{
			if (indexBijuuMenu == 0)
			{
				if (GameCanvas.keyPressedz[Key.NUM2])
				{
					if (indexSelect == 4)
					{
						indexSelect = 0;
						indexTitle--;
					}
					else
					{
						indexSelect--;
						if (indexSelect < 0)
						{
							indexSelect = 0;
							indexTitle--;
						}
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM4])
				{
					if (indexSelect >= 2 && indexSelect != 4)
					{
						indexSelect = 4;
					}
					else
					{
						indexSelect = 0;
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM6])
				{
					if (indexSelect < 2)
					{
						indexSelect = 4;
					}
					else
					{
						indexSelect = 2;
					}
					setLCR();
				}
				else if (GameCanvas.keyPressedz[Key.NUM8])
				{
					indexSelect++;
					if (indexSelect >= 4)
					{
						indexSelect = 0;
					}
					setLCR();
				}
			}
			else if (indexBijuuMenu == 1)
			{
				if (GameCanvas.keyPressedz[Key.NUM2])
				{
					indexTitle--;
				}
				else if (GameCanvas.keyPressedz[Key.NUM8])
				{
					indexTitle++;
					if (indexTitle >= 5)
					{
						indexTitle = 1;
					}
					left = (center = null);
					setLCR();
				}
			}
			else if (GameCanvas.keyPressedz[Key.NUM2])
			{
				if (indexTitle == 1 && indexRow == -1)
				{
					indexTitle--;
				}
				else if (indexTitle == 1 && indexRow >= 0)
				{
					indexRow--;
				}
				scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
			}
			else if (GameCanvas.keyPressedz[Key.NUM8])
			{
				if (indexTitle == 0)
				{
					indexTitle++;
				}
				else if (indexTitle == 1)
				{
					indexRow++;
					if (indexRow >= indexRowMax)
					{
						indexRow = 0;
					}
					scrInfo.moveTo(indexRow * scrInfo.ITEM_SIZE);
				}
				left = (center = null);
				setLCR();
			}
			else if (GameCanvas.keyPressedz[Key.NUM4])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect--;
					if (indexSelect < 0)
					{
						indexSelect = Char.getMyChar().nClass.skillTemplates.Length - 1;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
			else if (GameCanvas.keyPressedz[Key.NUM6])
			{
				indexRow = -1;
				if (indexTitle == 1)
				{
					indexSelect++;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = 0;
					}
				}
				left = (center = null);
				setLCR();
				scrMain.moveTo(indexSelect * scrMain.ITEM_SIZE);
				scrInfo.clear();
				indexRow = 0;
			}
		}
		if (GameCanvas.isTouch)
		{
			updateKeyUIInforMeTouch();
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
	}

	private void updateKeyUIInforMeTouch()
	{
		if (GameCanvas.menu.showMenu || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX, popupY, popupW, Hitem) && (!isPaintItemInfo || GameCanvas.w >= 320 || hasLiveItemInfoPane()) && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(gW2 - 90, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu--;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu--;
				Sound.play(Sound.MBClick, 0.5f);
			}
			if (GameCanvas.isPointerHoldIn(gW2 + 20, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu++;
				if (!GameCanvas.isPortraitUI() && indexMenu == 2) indexMenu++;
				Sound.play(Sound.MBClick, 0.5f);
			}
			isPaintItemInfo = false;
			scrMain.clear();
			scrInfo.clear();
			if (currentCharViewInfo.charID != Char.getMyChar().charID)
			{
				if (indexMenu < 3)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 3;
				}
			}
			else
			{
				if (indexMenu < 0)
				{
					indexMenu = mResources.MENUME.Length - 1;
				}
				if (indexMenu > mResources.MENUME.Length - 1)
				{
					indexMenu = 0;
				}
			}
			indexTitle = 1;
			indexSelect = -1;
			_lastBagTapIndex = -1;
			_lastBagTapMs = 0L;
			ResetUiDoubleTap();
			doMiniMenuInforMe();
		}
		if (isPaintItemInfo)
		{
			ScrollResult scrollResult = scrInfo.updateKey();
			if (scrollResult.isDowning || scrollResult.isFinish)
			{
				indexRow = scrollResult.selected;
				indexTitle = 1;
			}
			if (!hasLiveItemInfoPane())
			{
				if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick && !GameCanvas.isPointerHoldIn(inforX, inforY, inforW, inforH))
				{
					doCloseItemInfo();
				}
				return;
			}
		}
		if (indexMenu == 0)
		{
			ScrollResult scrollResult2 = scrMain.updateKey();
			if (!scrollResult2.isDowning && !scrollResult2.isFinish)
			{
				return;
			}
			if (indexSelect != scrollResult2.selected)
			{
				indexSelect = scrollResult2.selected;
				left = (center = null);
				if (!hasLiveItemInfoPane())
				{
					setLCR();
				}
				else
				{
					Item item = getItemFocus(3);
					if (item != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actBagViewItemInfo();
					}
					else
					{
						isPaintItemInfo = false;
						left = cmdBagSortItem;
					}
				}
			}
			indexTitle = 1;
			if (scrollResult2.isFinish && scrollResult2.selected >= 0)
			{
				int sel = scrollResult2.selected;
				long now = mSystem.currentTimeMillis();
				if (sel == _lastBagTapIndex && now - _lastBagTapMs <= DOUBLE_CLICK_WINDOW_MS)
				{
					_lastBagTapIndex = -1;
					_lastBagTapMs = 0L;
					indexSelect = sel;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actBagUseItem();
					}
				}
				else
				{
					_lastBagTapIndex = sel;
					_lastBagTapMs = now;
				}
			}
		}
		else if (indexMenu == 1)
		{
			ScrollResult scrollResult3 = scrMain.updateKey();
			if (scrollResult3.isDowning || scrollResult3.isFinish)
			{
				bool titleWasZero = (indexTitle != 1);
				indexTitle = 1;
				if (indexSelect != scrollResult3.selected || titleWasZero || (scrollResult3.isFinish && scrollResult3.selected >= 0 && center == null))
				{
					indexSelect = scrollResult3.selected;
					indexTiemNang = -1; // Reset tiềm năng
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = -1;
					}
					left = (center = null);
					setLCR();
					scrInfo.clear();
					indexRow = 0;
					if (indexSelect > -1)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
				}
				if (scrollResult3.isFinish && scrollResult3.selected >= 0 && scrollResult3.selected < Char.getMyChar().nClass.skillTemplates.Length)
				{
					int selSkill = scrollResult3.selected;
					if (CheckUiDoubleTap(4, 0, selSkill))
					{
						SkillTemplate tpl = Char.getMyChar().nClass.skillTemplates[selSkill];
						Skill sk = Char.getMyChar().getSkill(tpl);
						if (sk != null && (sk.template.type == 1 || sk.template.type == 4 || sk.template.type == 2 || sk.template.type == 3))
						{
							Sound.play(Sound.MBClick, 0.5f);
							actionPerform(11081, tpl);
						}
					}
				}
			}
			else
			{
				ScrollResult scrollResult4 = scrInfo.updateKey();
				if ((scrollResult4.isDowning || scrollResult4.isFinish) && indexRow != scrollResult4.selected)
				{
					indexRow = scrollResult4.selected;
				}
			}
			// === XỬ LÝ CLICK TIỀM NĂNG BÊN PHẢI (chỉ ở màn ngang; màn dọc tách tab Tiềm năng riêng) ===
			if (!GameCanvas.isPortraitUI() && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				int halfW = popupW / 2;
				int rightX = popupX + halfW;
				int rightW = popupW - halfW;
				int rowH = (popupH - 80) / 5;
				int rowStep = rowH + 4;
				if (GameCanvas.isPointerHoldIn(rightX + 5, popupY + 46, rightW - 10, Char.getMyChar().potential.Length * rowStep))
				{
					int tnRow = (GameCanvas.py - (popupY + 46)) / rowStep;
					tnRow++;
					if (tnRow == indexTiemNang)
					{
						int savedIndexTitle = indexTitle;
						indexTitle = indexTiemNang;
						doUPPOINT();
						indexTitle = savedIndexTitle;
					}
					indexTiemNang = tnRow;
					indexSelect = -1; // Reset kỹ năng
					Sound.play(Sound.MBClick, 0.5f);
					setLCR();
				}
			}
		}
		else if (indexMenu == 2)
		{
			if (!GameCanvas.isPointerJustRelease)
			{
				return;
			}
			int rowH = (popupH - 80) / 5;
			int rowStep = rowH + 4;
			if (GameCanvas.isPointerHoldIn(popupX + 5, popupY + 52, popupW - 10, Char.getMyChar().potential.Length * rowStep) && GameCanvas.isPointerClick)
			{
				int num2 = (GameCanvas.py - (popupY + 52)) / rowStep;
				num2++;
				if (num2 == indexTiemNang)
				{
					doUPPOINT();
				}
				indexTitle = num2;
				indexTiemNang = num2;
				Sound.play(Sound.MBClick, 0.5f);
				setLCR();
			}
		}
		else if (indexMenu == 3)
		{
			scrMain.updateKey();
			scrInfo.updateKey();
		}
		// updateinfomenu indexmenu == 4
		else if (indexMenu == 4)
		{
			if (GameCanvas.isPointerJustRelease)
			{
				bool isPortraitEq;
				int num, stepY, itemStartY, itemLeftCol, itemRightEdge, rightColX, gemY;
				getTrangBiLayout(out isPortraitEq, out num, out stepY, out itemStartY, out itemLeftCol, out itemRightEdge, out rightColX, out gemY);
				int bottomY = itemStartY + 5 * stepY;
				int bottomX = itemLeftCol;
				int bottomW = (isPortraitEq ? 6 : 7) * (num + 3);
				int maxBottomIdx = isPortraitEq ? 5 : 6;
				indexTitle = 1;
				int tappedEquipSlot = -1;
				if (GameCanvas.isPointerHoldIn(itemLeftCol, itemStartY, indexSize, 5 * stepY))
				{
					int num3 = (GameCanvas.py - itemStartY) / stepY;
					num3 *= 2;
					indexSelect = num3;
					tappedEquipSlot = num3;
					Sound.play(Sound.MBClick, 0.5f);
					left = (center = null);
					setLCR();
				}
				if (GameCanvas.isPointerHoldIn(itemRightEdge - num, itemStartY, indexSize, 5 * stepY))
				{
					int num4 = (GameCanvas.pyLast - itemStartY) / stepY;
					num4 = num4 * 2 + 1;
					indexSelect = num4;
					tappedEquipSlot = num4;
					left = (center = null);
					setLCR();
					Sound.play(Sound.MBClick, 0.5f);
				}
				if (GameCanvas.isPointerHoldIn(bottomX, bottomY, bottomW, indexSize))
				{
					int num5 = (GameCanvas.pxLast - bottomX) / (num + 3);
					if (num5 < 0)
					{
						num5 = 0;
					}
					if (num5 > maxBottomIdx)
					{
						num5 = maxBottomIdx;
					}
					indexSelect = 10 + num5;
					tappedEquipSlot = 10 + num5;
					left = (center = null);
					setLCR();
					Sound.play(Sound.MBClick, 0.5f);
				}
				if (GameCanvas.isPointerClick && tappedEquipSlot >= 0 && currentCharViewInfo != null && Char.getMyChar() != null && currentCharViewInfo.charID == Char.getMyChar().charID)
				{
					if (CheckUiDoubleTap(1, indextabTrangbi, tappedEquipSlot) && getItemFocus(5) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						Service.gI().itemBodyToBag(tappedEquipSlot + indextabTrangbi);
					}
				}
			}
		}
		else if (indexMenu == 5)
		{
			if (!GameCanvas.isPointerJustRelease)
			{
				return;
			}
			ensureMountSlotCoords();
			for (int i = 0; i < xMounts.Length; i++)
			{
				if (i == 4)
				{
					if (GameCanvas.isPointerHoldIn(xMounts[i], yMounts[i], 84, 75) && GameCanvas.isPointerClick)
					{
						indexTitle = 1;
						indexSelect = 4;
						setLCR();
						if (hasLiveItemInfoPane())
						{
							if (currentCharViewInfo.arrItemMounts[4] != null && center != null)
							{
								if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemMounts[4])
								{
									actionPerform(center.idAction, center.p);
								}
							}
							else
							{
								isPaintItemInfo = false;
							}
						}
						if (Char.getMyChar() != null && currentCharViewInfo != null && Char.getMyChar().charID == currentCharViewInfo.charID && currentCharViewInfo.arrItemMounts[4] != null && CheckUiDoubleTap(2, 0, 4))
						{
							Sound.play(Sound.MBClick, 0.5f);
							Service.gI().itemMonToBag(4);
						}
					}
				}
				else
				{
					if (!GameCanvas.isPointerHoldIn(xMounts[i], yMounts[i], indexSize, indexSize) || !GameCanvas.isPointerClick)
					{
						continue;
					}
					indexTitle = 1;
					indexSelect = i;
					setLCR();
					if (hasLiveItemInfoPane())
					{
						if (currentCharViewInfo.arrItemMounts[indexSelect] != null)
						{
							if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemMounts[indexSelect])
							{
								actionPerform(center.idAction, center.p);
							}
						}
						else
						{
							isPaintItemInfo = false;
						}
					}
					if (Char.getMyChar() != null && currentCharViewInfo != null && Char.getMyChar().charID == currentCharViewInfo.charID && currentCharViewInfo.arrItemMounts[i] != null && CheckUiDoubleTap(2, 0, i))
					{
						Sound.play(Sound.MBClick, 0.5f);
						Service.gI().itemMonToBag(i);
					}
				}
			}
		}
		else
		{
			if (indexMenu != 6)
			{
				return;
			}
			if (indexBijuuMenu == 0)
			{
				if (!GameCanvas.isPointerJustRelease)
				{
					return;
				}
				ensureMountSlotCoords();
				for (int j = 0; j < xMounts.Length; j++)
				{
					if (j == 4)
					{
						if (GameCanvas.isPointerHoldIn(xMounts[j], yMounts[j], 84, 75) && GameCanvas.isPointerClick)
						{
							indexTitle = 1;
							indexSelect = 4;
							setLCR();
							if (hasLiveItemInfoPane())
							{
								if (currentCharViewInfo.arrItemViThu[4] != null && center != null)
								{
									if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemViThu[4])
									{
										actionPerform(center.idAction, center.p);
									}
								}
								else
								{
									isPaintItemInfo = false;
								}
							}
							if (Char.getMyChar() != null && currentCharViewInfo != null && Char.getMyChar().charID == currentCharViewInfo.charID && currentCharViewInfo.arrItemViThu[4] != null && CheckUiDoubleTap(3, 0, 4))
							{
								Sound.play(Sound.MBClick, 0.5f);
								Service.gI().doRemoveVithu(4);
							}
						}
					}
					else
					{
						if (!GameCanvas.isPointerHoldIn(xMounts[j], yMounts[j], indexSize, indexSize) || !GameCanvas.isPointerClick)
						{
							continue;
						}
						indexTitle = 1;
						indexSelect = j;
						setLCR();
						if (hasLiveItemInfoPane())
						{
							if (currentCharViewInfo.arrItemViThu[indexSelect] != null)
							{
								if (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemViThu[indexSelect])
								{
									actionPerform(center.idAction, center.p);
								}
							}
							else
							{
								isPaintItemInfo = false;
							}
						}
						if (Char.getMyChar() != null && currentCharViewInfo != null && Char.getMyChar().charID == currentCharViewInfo.charID && currentCharViewInfo.arrItemViThu[j] != null && CheckUiDoubleTap(3, 0, j))
						{
							Sound.play(Sound.MBClick, 0.5f);
							Service.gI().doRemoveVithu(j);
						}
					}
				}
				return;
			}
			if (indexBijuuMenu == 1)
			{
				if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX + 5, popupY + 52, popupW - 10, 130) && GameCanvas.isPointerClick)
				{
					int num6 = (GameCanvas.py - (popupY + 52)) / 32;
					num6++;
					if (num6 == indexTiemNang)
					{
						actBijuuMenuPoint();
					}
					indexTitle = num6;
					indexTiemNang = num6;
					setLCR();
				}
				return;
			}
			ScrollResult scrollResult6 = scrMain.updateKey();
			if (scrollResult6.isDowning || scrollResult6.isFinish)
			{
				if (indexSelect != scrollResult6.selected)
				{
					indexSelect = scrollResult6.selected;
					if (indexSelect >= Char.getMyChar().nClass.skillTemplates.Length)
					{
						indexSelect = -1;
					}
					left = (center = null);
					setLCR();
					scrInfo.clear();
					indexRow = 0;
				}
				indexTitle = 1;
			}
			else
			{
				ScrollResult scrollResult7 = scrInfo.updateKey();
				if ((scrollResult7.isDowning || scrollResult7.isFinish) && indexRow != scrollResult7.selected)
				{
					indexRow = scrollResult7.selected;
				}
			}
		}
	}
}
