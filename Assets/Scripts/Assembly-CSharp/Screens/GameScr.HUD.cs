using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public static int getChatSummaryW()
	{
		int visW = GameCanvas.getVisibleWidth();
		return (visW >= 520) ? 120 : ((visW >= 460) ? 103 : 80);
	}

	public static int getChatSummaryX()
	{
		int w = getChatSummaryW();
		return (GameCanvas.getVisibleWidth() - w) / 2;
	}

	public static int getChatSummaryY(int h)
	{
		int bottomGap = System.Math.Max(2, GameCanvas.getSafeInsetBottom() / 2);
		return GameCanvas.getVisibleHeight() - h - bottomGap;
	}

	public static int getModMenuX()
	{
		int chatX = isPaintChatSummary ? getChatSummaryX() : ((GameCanvas.getVisibleWidth() - 103) / 2);
		return System.Math.Max(GameCanvas.getSafeLeftPad(), chatX - 58);
	}

	public static int getHudBottomLift()
	{
		int baseY = GameCanvas.getBottomSafeBaselineY();
		int lift = (gH - 36) - (baseY - 32);
		return (lift > 0) ? lift : 0;
	}

	public static int getAutoBtnX() { return gW - 75; }
	public static int getAutoBtnY() { return gH - 133 - getHudBottomLift(); }
	public static int getJumpBtnX() { return gW - 112; }
	public static int getJumpBtnY() { return gH - 109 - getHudBottomLift(); }

	public static void ensureFlySwordFlightLockLoaded()
	{
		if (!_flySwordFlightLockLoaded)
		{
			_flySwordFlightLockLoaded = true;
			isDisableFlySwordFlight = (RMS.loadRMSInt("disableFlySwordFlight") == 1);
		}
	}

	public static void toggleFlySwordFlightLock()
	{
		ensureFlySwordFlightLockLoaded();
		isDisableFlySwordFlight = !isDisableFlySwordFlight;
		RMS.saveRMSInt("disableFlySwordFlight", isDisableFlySwordFlight ? 1 : 0);
		Char myChar = Char.getMyChar();
		if (isDisableFlySwordFlight && myChar != null && myChar.isSwordFlying)
		{
			myChar.cancelSwordFlightToFall();
		}
		InfoMe.addInfo(isDisableFlySwordFlight
			? "Đã khóa bay Phi Kiếm (ưu tiên thú cưỡi)"
			: "Đã bật lại tính năng bay Phi Kiếm", 20, mFont.tahoma_7_yellow);
	}

	public bool shouldShowFlySwordLockBtn()
	{
		if (hideInterface || TileMap.wMiniMap <= 0 || TileMap.hMiniMap <= 0)
		{
			return false;
		}
		Char myChar = Char.getMyChar();
		if (myChar == null || myChar.isCaptcha || !myChar.hasEquippedFlySword())
		{
			return false;
		}
		if (isPaintPopup() || isOpenUI() || (GameCanvas.menu != null && GameCanvas.menu.showMenu)
			|| GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null
			|| ChatTextField.gI().isShow || FeaturePanel.isShow || global::TouchKeyLayout.IsEditing
			|| (GameCanvas.isPortraitUI() && isMenuCustomOpen))
		{
			return false;
		}
		return true;
	}

	public static void getFlySwordLockBtnRect(out int bx, out int by, out int bw, out int bh)
	{
		bool portrait = GameCanvas.isPortraitUI();
		bw = portrait ? 19 : 21;
		bh = portrait ? 22 : 24;
		int safeRight = GameCanvas.getSafeInsetRight();
		int rightAlignedX = TileMap.posMiniMapX + TileMap.wMiniMap - bw - 2;
		bx = portrait ? rightAlignedX : System.Math.Min(rightAlignedX, GameCanvas.w - safeRight - bw - 4);
		by = TileMap.posMiniMapY + TileMap.hMiniMap + 3;
	}

	public void paintFlySwordLockBtn(mGraphics g)
	{
		if (!shouldShowFlySwordLockBtn())
		{
			return;
		}
		ensureFlySwordFlightLockLoaded();
		resetTranslate(g);

		int bx, by, bw, bh;
		getFlySwordLockBtnRect(out bx, out by, out bw, out bh);

		bool locked = isDisableFlySwordFlight;
		bool pressed = GameCanvas.isPointerHoldIn(bx - 3, by - 3, bw + 6, bh + 6) && GameCanvas.isPointerDown;
		int inset = pressed ? 1 : 0;
		int dx = bx + inset;
		int dy = by + inset;
		int dw = bw - inset * 2;
		int dh = bh - inset * 2;

		if (locked)
		{
			g.fillRoundRectAlpha(dx - 2, dy - 2, dw + 4, dh + 4, 6, 0x22C55E, 0.34f);
			g.setColor(0x4ADE80, 0.85f);
			g.drawRoundRect(dx - 1, dy - 1, dw + 2, dh + 2, 5, 5);
		}

		Texture2D iconTex = FlySwordVisuals.GetMountLockIconTex();
		if (iconTex != null)
		{
			Color tint = locked ? Color.white : new Color(0.90f, 0.90f, 0.90f, 0.86f);
			g.drawTextureTinted(iconTex, dx, dy, dw, dh, tint);
		}
		else
		{
			Paint.PaintObsidianButton(g, dx, dy, dw, dh, locked || pressed, 5);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, "Thú", dx + dw / 2, dy, dh, mFont.CENTER);
		}

		if (locked)
		{
			int badgeSz = 9;
			int badgeX = dx + dw - badgeSz + 2;
			int badgeY = dy + dh - badgeSz + 2;
			g.fillRoundRectAlpha(badgeX - 1, badgeY - 1, badgeSz + 2, badgeSz + 2, 5, 0x052E16, 0.95f);
			g.fillRoundRectAlpha(badgeX, badgeY, badgeSz, badgeSz, 4, 0x22C55E, 1.0f);

			Texture2D tickTex = FlySwordVisuals.GetMountTickIconTex();
			if (tickTex != null)
			{
				g.drawTextureTinted(tickTex, badgeX - 2, badgeY - 1, badgeSz + 4, badgeSz + 2, Color.white);
			}
			else
			{
				g.setColor(0xFFFFFF);
				g.fillRect(badgeX + 2, badgeY + 4, 2, 2);
				g.fillRect(badgeX + 3, badgeY + 5, 2, 2);
				g.fillRect(badgeX + 4, badgeY + 4, 2, 2);
				g.fillRect(badgeX + 5, badgeY + 3, 2, 2);
				g.fillRect(badgeX + 6, badgeY + 2, 2, 2);
			}
		}
	}

	private bool handleFlySwordLockBtnTouch(ref bool flag)
	{
		if (!shouldShowFlySwordLockBtn())
		{
			return false;
		}
		int bx, by, bw, bh;
		getFlySwordLockBtnRect(out bx, out by, out bw, out bh);
		if (GameCanvas.isPointerHoldIn(bx - 3, by - 3, bw + 6, bh + 6))
		{
			flag = true;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				Sound.play(Sound.MBClick, 0.5f);
				toggleFlySwordFlightLock();
				GameCanvas.isPointerClick = false;
				GameCanvas.isPointerJustRelease = false;
				return true;
			}
		}
		return false;
	}

	public bool isPortraitHideMapCmdBar()
	{
		return GameCanvas.isPortraitUI() && !isPaintPopup() && !isOpenUI()
			&& !GameCanvas.menu.showMenu && GameCanvas.currentDialog == null
			&& ChatPopup.currentMultilineChatPopup == null && !ChatTextField.gI().isShow
			&& !FeaturePanel.isShow;
	}

	public static void getPortraitHudBarRect(out int barX, out int barY, out int barW, out int barH,
	                                         out int miniX, out int miniY, out int miniW, out int miniH)
	{
		// Kịch sát thanh Tab trên cùng và sát góc vuông 2 bên (khung bao vẫn bo tròn)
		int topY = (!GameCanvas.isKiemduyet) ? Info.hI : 12;
		miniW = 58;
		miniH = 40;
		miniX = gW - miniW;
		miniY = topY;
		barX = 0;
		barY = topY;
		barH = 31;
		barW = System.Math.Min(126, System.Math.Max(98, miniX - 6));
	}

	public static void getPortraitBottomHudLayout(
		out int btnSz,
		out int xTray, out int yTray,
		out int xAuto, out int yAuto,
		out int xMenu, out int yMenu,
		out int xBag, out int yBag,
		out int xMod, out int yMod, out int modW, out int modH)
	{
		btnSz = (gW >= 260) ? 24 : 22;
		const int gap = 3;
		int leftX = 4;
		int botY = gH - btnSz - 4;
		int topRowY = botY - btnSz - gap;
		// Hàng dưới đáy: Menu (trái) | Túi đồ (bên phải Menu)
		xMenu = leftX;
		yMenu = botY;
		xBag = leftX + btnSz + gap;
		yBag = botY;
		// Hàng trên Menu: 10 Tab (trên Menu) | Auto nhanh (bên phải 10 Tab)
		xTray = leftX;
		yTray = topRowY;
		xAuto = leftX + btnSz + gap;
		yAuto = topRowY;
		// Góc dưới-phải: Mod
		modW = 30;
		modH = 26;
		xMod = gW - modW - 4;
		yMod = gH - modH - 4;
	}

	public static void getPortraitDeadButtonsLayout(out int btn1X, out int btn2X, out int btnY, out int btnW, out int btnH)
	{
		int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
		getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);
		int leftLimit = xBag + btnSz + 4;
		int rightLimit = xMod - 4;
		int availW = System.Math.Max(92, rightLimit - leftLimit);
		const int gap = 4;
		btnW = System.Math.Min(68, System.Math.Max(44, (availW - gap) / 2));
		btnH = 24;
		int totalW = btnW * 2 + gap;
		int startX = leftLimit + (availW - totalW) / 2;
		btn1X = startX;
		btn2X = startX + btnW + gap;
		btnY = gH - btnH - 4;
	}

	public static void getPortraitSkillSlotRect(int idx, out int sx, out int sy, out int sz)
	{
		sz = (gW >= 260) ? 26 : 23;
		int gap = (gW >= 260) ? 4 : 2;
		int totalW = 5 * sz + 4 * gap;
		int startX = (gW - totalW) / 2;
		sx = startX + idx * (sz + gap);
		sy = gH - sz - 4;
	}

	private static Skill getPortraitHotbarSkill(int idx)
	{
		if (onScreenSkill != null && idx >= 0 && idx < onScreenSkill.Length && onScreenSkill[idx] != null)
		{
			return onScreenSkill[idx];
		}
		if (keySkill != null && idx >= 0 && idx < keySkill.Length && keySkill[idx] != null)
		{
			return keySkill[idx];
		}
		return null;
	}

	public static void getTopRight4Centers(out int cy, out int cxChange, out int cxChat, out int cxBag, out int cxMenu)
	{
		if (GameCanvas.isPortraitUI())
		{
			int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
			getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);
			int half = btnSz / 2;
			cy = yMenu + half;
			cxMenu = xMenu + half;
			cxBag = xBag + half;
			cxChange = xTray + half;
			cxChat = -1000;
			return;
		}
		int topY2 = ((!GameCanvas.isKiemduyet) ? Info.hI : 16);
		cy = topY2 + 18;
		int pitch = 34;
		cxMenu = gW - 80;
		cxBag = cxMenu - pitch;
		cxChat = cxBag - pitch;
		cxChange = cxChat - pitch;
	}

	public static string stripVipPrefix(string rawName)
	{
		if (string.IsNullOrEmpty(rawName))
		{
			return string.Empty;
		}
		string s = rawName.Trim();
		if (s.StartsWith("["))
		{
			int closeIdx = s.IndexOf(']');
			if (closeIdx > 0 && closeIdx + 1 < s.Length)
			{
				return s.Substring(closeIdx + 1).Trim();
			}
		}
		return s;
	}

	public static void getTopTrayGridRect(out int panelX, out int panelY, out int panelW, out int panelH,
	                                      out int col0Cx, out int colPitch, out int row1Cy, out int row2Cy)
	{
		bool showAdminRow = Char.getMyChar() != null && Char.getMyChar().isAdmin;
		if (GameCanvas.isPortraitUI())
		{
			const int PCELL = 26;
			const int PCOL_GAP = 4;
			const int PROW_GAP = 5;
			const int PPAD_X = 6;
			const int PPAD_Y = 6;
			panelW = PPAD_X * 2 + 5 * PCELL + 4 * PCOL_GAP;
			panelH = PPAD_Y * 2 + 2 * PCELL + PROW_GAP + (showAdminRow ? (PROW_GAP + 20) : 0);
			int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
			getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);
			// Bảng 10 tab bung LÊN TRÊN ngay phía trên cụm 4 icon góc dưới-trái
			panelX = 4;
			panelY = System.Math.Max(4, yTray - panelH - 4);
			colPitch = PCELL + PCOL_GAP;
			col0Cx = panelX + PPAD_X + PCELL / 2;
			row1Cy = panelY + PPAD_Y + PCELL / 2;
			row2Cy = panelY + PPAD_Y + PCELL + PROW_GAP + PCELL / 2;
			return;
		}
		const int CELL = 30;
		const int COL_GAP = 6;
		const int ROW_GAP = 7;
		const int PAD_X = 8;
		const int PAD_Y = 8;
		panelW = PAD_X * 2 + 5 * CELL + 4 * COL_GAP;
		panelH = PAD_Y * 2 + 2 * CELL + ROW_GAP + (showAdminRow ? (ROW_GAP + 22) : 0);
		int cy, c1, c2, c3, c4;
		getTopRight4Centers(out cy, out c1, out c2, out c3, out c4);
		// Right edge sits at gW - 69, leaving 8px clean clearance to the left of the clock (gW - 61)
		panelX = gW - 69 - panelW;
		panelY = cy + 18;
		colPitch = CELL + COL_GAP;
		col0Cx = panelX + PAD_X + CELL / 2;
		row1Cy = panelY + PAD_Y + CELL / 2;
		row2Cy = panelY + PAD_Y + CELL + ROW_GAP + CELL / 2;
	}

	public static int getTopTrayToggleX()
	{
		int cy, cxChange, cxChat, cxBag, cxMenu;
		getTopRight4Centers(out cy, out cxChange, out cxChat, out cxBag, out cxMenu);
		return cxChange - 17;
	}

	public static int getTopTrayToggleY()
	{
		int cy, cxChange, cxChat, cxBag, cxMenu;
		getTopRight4Centers(out cy, out cxChange, out cxChat, out cxBag, out cxMenu);
		return cy - 17;
	}

	private void paintSingleTouchKey(mGraphics g, int cx, int cy, float scale, int arrowTrans, int offX, int offY, bool pressed)
	{
		Image bg = pressed ? imgButton2 : imgButton;
		Image arr = pressed ? imgArrow2 : imgArrow;
		if (bg != null)
		{
			int bw = mGraphics.getImageWidth(bg);
			int bh = mGraphics.getImageHeight(bg);
			int dw = System.Math.Max(14, (int)System.Math.Round(bw * scale));
			int dh = System.Math.Max(14, (int)System.Math.Round(bh * scale));
			g.drawRegion(bg, 0, 0, bw, bh, 0, cx, cy, mGraphics.HCENTER | mGraphics.VCENTER, dw, dh);
		}
		if (arr != null)
		{
			int aw = mGraphics.getImageWidth(arr);
			int ah = mGraphics.getImageHeight(arr);
			int daw = System.Math.Max(8, (int)System.Math.Round(aw * scale));
			int dah = System.Math.Max(8, (int)System.Math.Round(ah * scale));
			int sox = (int)System.Math.Round(offX * scale);
			int soy = (int)System.Math.Round(offY * scale);
			g.drawRegion(arr, 0, 0, aw, ah, arrowTrans, cx + sox, cy + soy, mGraphics.HCENTER | mGraphics.VCENTER, daw, dah);
		}
	}

	private void paintTouchMoveKeys(mGraphics g)
	{
		int visW = GameCanvas.getVisibleWidth();
		int visH = GameCanvas.getVisibleHeight();
		int cxL, cyL, cxR, cyR, cxU, cyU, cxD, cyD;
		float scL, scR, scU, scD;
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_LEFT,  xL, yL, 34, visW, visH, out cxL, out cyL, out scL);
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_RIGHT, xR, yR, 34, visW, visH, out cxR, out cyR, out scR);
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_JUMP,  xU, yU, 34, visW, visH, out cxU, out cyU, out scU);
		global::TouchKeyLayout.GetKeyLayout(global::TouchKeyLayout.KEY_DOWN,  xD, yD, 34, visW, visH, out cxD, out cyD, out scD);

		paintSingleTouchKey(g, cxL, cyL, scL, 2, -2, 0, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 4);
		paintSingleTouchKey(g, cxR, cyR, scR, 0,  0, 0, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 6);
		paintSingleTouchKey(g, cxU, cyU, scU, 7,  0, -2, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 3);
		paintSingleTouchKey(g, cxD, cyD, scD, 5,  0,  2, !global::TouchKeyLayout.IsEditing && mScreen.keyTouch == 8);
	}

	private void paintTouchControl(mGraphics g)
	{
		if (!GameCanvas.isTouch || (GameCanvas.menu.showMenu && GameCanvas.isTouchControlSmallScreen) || GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup())
		{
			return;
		}
		resetTranslate(g);
		if (GameCanvas.isPortraitUI())
		{
			paintPortraitTopQuickBar(g);
			return;
		}
		if (!ChatTextField.gI().isShow)
		{
			int topCy, topCxChange, topCxChat, topCxBag, topCxMenu;
			getTopRight4Centers(out topCy, out topCxChange, out topCxChat, out topCxBag, out topCxMenu);
			menu.img = imgMenu;
			menu.x = topCxMenu - 14;
			menu.y = topCy - 14;
			menu.w = 28;
			menu.h = 28;
			xInvBtn = topCxBag - 14;
			yInvBtn = topCy - 14;
			xC = topCxChat - 14;
			yC = topCy - 14;

			// Top-right 4 round buttons: identical 28px diameter, identical centerY, uniform 34px pitch
			g.drawImage(imgGridInventory, topCxBag, topCy, mGraphics.HCENTER | mGraphics.VCENTER);
			g.drawImage(imgChat, topCxChat, topCy, mGraphics.HCENTER | mGraphics.VCENTER);

			if (isPaintGridMenu)
			{
				Image tImg = ((mScreen.keyTouch == 22 && imgButtonChangeF != null) ? imgButtonChangeF : imgButtonChange);
				if (tImg == null)
				{
					tImg = (mScreen.keyTouch == 22) ? imgButton2 : imgButton;
				}
				if (tImg != null)
				{
					int tw = mGraphics.getImageWidth(tImg);
					int th = mGraphics.getImageHeight(tImg);
					int tTransform = isExpandTopGrid ? 3 : 0;
					g.drawRegion(tImg, 0, 0, tw, th, tTransform, topCxChange, topCy, mGraphics.VCENTER | mGraphics.HCENTER);
				}

				if (isExpandTopGrid)
				{
					int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
					getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);

					// Sleek rounded dark translucent container + warm gold border, clear of right clock
					g.fillRoundRectAlpha(pX + 1, pY + 2, pW, pH, 14, 0x000000, 0.36f);
					g.fillRoundRectAlpha(pX, pY, pW, pH, 14, Paint.OBSIDIAN_BG, 0.88f);
					g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
					g.drawRoundRect(pX, pY, pW, pH, 14, 14);

					// Uniform 2x5 Grid: all 10 normalized 30x30 buttons centered at identical column centerX & row centerY
					Image[] row1Icons = { imgGridPhucLoi, imgGridHoatDong, imgGridDauGia, imgGridChest, imgGridLuckyDraw };
					Image[] row2Normal = { imgBtnRanked, imgBtnStore2, imgBtnClan2, imgBtnFriend2, imgBtnAnvil2 };
					Image[] row2Focus  = { imgBtnRankedF, imgBtnStore2F, imgBtnClan2F, imgBtnFriend2F, imgBtnAnvil2F };
					for (int col = 0; col < 5; col++)
					{
						int cellCx = col0Cx + col * colPitch;
						if (row1Icons[col] != null)
						{
							g.drawImage(row1Icons[col], cellCx, row1Cy, mGraphics.HCENTER | mGraphics.VCENTER);
						}
						Image r2Img = (isHudShortcutPressed(col) && row2Focus[col] != null) ? row2Focus[col] : row2Normal[col];
						if (r2Img != null)
						{
							g.drawImage(r2Img, cellCx, row2Cy, mGraphics.HCENTER | mGraphics.VCENTER);
						}
					}
					if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
					{
						int adminBtnX = pX + 8;
						int adminBtnY = row2Cy + 15 + 7;
						int adminBtnW = pW - 16;
						int adminBtnH = 22;
						paintOcdMiniBtn(g, "Admin", adminBtnX, adminBtnY, adminBtnW, adminBtnH, true);
					}
				}
			}

			// Jump to Focus Button (Outer right-thumb arc)
			if (!global::J2meKeypadOverlay.IsActive)
			{
				Image jImg = (mScreen.keyTouch == 21) ? imgJumpf : imgJump;
				if (jImg != null)
				{
					g.drawImage(jImg, getJumpBtnX() + 17, getJumpBtnY() + 17, mGraphics.VCENTER | mGraphics.HCENTER);
				}
			}
		}
		if (isNotPaintTouchControl())
		{
			if (global::TouchKeyLayout.IsEditing)
			{
				int visW = GameCanvas.getVisibleWidth();
				int visH = GameCanvas.getVisibleHeight();
				global::TouchKeyLayout.DrawEditorBackdrop(visW, visH, mGraphics.zoomLevel);
				paintTouchMoveKeys(g);
				global::TouchKeyLayout.DrawEditorForeground(visW, visH, mGraphics.zoomLevel, xL, yL, xR, yR, xU, yU, xD, yD, 34);
			}
			return;
		}

			if (!isTouchKey)
			{
				gamePad.paint(g);
			}
			else
			{
				paintTouchMoveKeys(g);
			}
			hudButtonTab = 0;
			if (hudButtonTab == 0)
			{
			if (Char.getMyChar().ctaskId > 1)
			{
				g.drawImage(imgButton, xTG, yTG, 0);
				if (mScreen.keyTouch == 13)
				{
					g.drawImage(imgButton2, xTG, yTG, 0);
				}
				g.drawImage(imgFocus, xTG + 16, yTG + 16, mGraphics.HCENTER | mGraphics.VCENTER);
			}
			g.drawImage(imgRight, xF, yF, 0);
			if (mScreen.keyTouch == 5)
			{
				g.drawImage(imgRight2, xF, yF, 0);
			}
			if (onScreenSkill != null && onScreenSkill.Length > 0 && onScreenSkill[0] != null)
			{
			
				onScreenSkill[0].paint(xF + imgRight.getWidth() / 2, yF + imgRight.getHeight() / 2, g);
			}
            // nút auto
            int xBtn1 = getAutoBtnX();
			int yBtn12 = getAutoBtnY();
			
			// Determine the label and animation state
			string autoLabel = "Tắt";
			bool isAutoActive = false;
			if (Handle.T is GoAuto)
			{
				autoLabel = "Go";
				isAutoActive = true;
			}
			else if (Handle.T is TanSat)
			{
				autoLabel = "Treo";
				isAutoActive = true;
			}
			else if (auto > 0)
			{
				autoLabel = ((!lockAutoMove) ? "Đánh" : "Đứng");
				isAutoActive = true;
			}
			else if (isTudanh)
			{
				autoLabel = "AK";
				isAutoActive = true;
			}
			else if (Handle.T != null)
			{
				autoLabel = "Auto";
				isAutoActive = true;
			}

			// Drawing background only if inactive
			if (!isAutoActive)
			{
				g.drawImage(imgButton, xBtn1, yBtn12, 0);
				if (mScreen.keyTouch == 20)
				{
					g.drawImage(imgButton2, xBtn1, yBtn12, 0);
				}
			}
			else
			{
				// Drawing animation effect FIRST
				PaintBtnAuto2EffectAt(g, xBtn1 + 17, yBtn12 + 16);
			}

			// Drawing label LAST (on top)
			mFont.tahoma_7_yellow.drawString(g, autoLabel, xBtn1 + 19, yBtn12 + 8, mFont.CENTER, mFont.tahoma_7_grey);
		if (isPcLevelSmall())
		{
			g.drawImage(imgButton, xHP, yHP, 0);
			if (mScreen.keyTouch == 10)
			{
				g.drawImage(imgButton2, xHP, yHP, 0);
			}
			g.drawImage(imgHpp, xHP + 17, yHP + 15, mGraphics.HCENTER | mGraphics.VCENTER);
			mFont.number_white.drawString(g, string.Empty + hpPotion, xHP + 30, yHP + 22, 1);
			g.drawImage(imgButton, xMP, yMP, 0);
			if (mScreen.keyTouch == 11)
			{
				g.drawImage(imgButton2, xMP, yMP, 0);
			}
			g.drawImage(imgMpp, xMP + 17, yMP + 15, mGraphics.HCENTER | mGraphics.VCENTER);
			mFont.number_white.drawString(g, string.Empty + mpPotion, xMP + 30, yMP + 22, 1);
		}
		}
		else
		{
			paintHudShortcutButtons(g);
		}
		paintMenuButton(g);
		paintChatSummary(g);
		if (global::TouchKeyLayout.IsEditing)
		{
			int visW = GameCanvas.getVisibleWidth();
			int visH = GameCanvas.getVisibleHeight();
			global::TouchKeyLayout.DrawEditorBackdrop(visW, visH, mGraphics.zoomLevel);
			paintTouchMoveKeys(g);
			global::TouchKeyLayout.DrawEditorForeground(visW, visH, mGraphics.zoomLevel, xL, yL, xR, yR, xU, yU, xD, yD, 34);
		}
	}

	private void paintHudChangeButton(mGraphics g)
	{
		Image img = ((mScreen.keyTouch == 22 && imgButtonChangeF != null) ? imgButtonChangeF : imgButtonChange);
		if (img == null)
		{
			img = (mScreen.keyTouch == 22) ? imgButton2 : imgButton;
		}
		int w = mGraphics.getImageWidth(img);
		int h = mGraphics.getImageHeight(img);
		int x = xTG + 17 - w / 2;
		int y = yTG - 50;
		int transform = (hudButtonTab == 0) ? 0 : 3;
		g.drawRegion(img, 0, 0, w, h, transform, x + w / 2, y + h / 2, mGraphics.VCENTER | mGraphics.HCENTER);
	}

	private void paintHudShortcutButtons(mGraphics g)
	{
		int btnW = getHudShortcutW();
		int btnH = getHudShortcutH();
		int rightX = GameCanvas.w - btnW - 8;
		int rankedY = yTG + 22;
		int storeY = rankedY + btnH + HUD_SHORTCUT_GAP;
		int bottomY = GameCanvas.h - btnH - 8;
		int friendX = rightX - btnW - HUD_SHORTCUT_GAP;
		int clanX = friendX - btnW - HUD_SHORTCUT_GAP;
		paintHudShortcutButton(g, 0, imgBtnRanked, imgBtnRankedF, rightX, rankedY);
		paintHudShortcutButton(g, 1, imgBtnStore2, imgBtnStore2F, rightX, storeY);
		paintHudShortcutButton(g, 2, imgBtnClan2, imgBtnClan2F, clanX, bottomY);
		paintHudShortcutButton(g, 3, imgBtnFriend2, imgBtnFriend2F, friendX, bottomY);
		paintHudShortcutButton(g, 4, imgBtnAnvil2, imgBtnAnvil2F, rightX, bottomY);
	}

	private int getHudShortcutW()
	{
		Image img = imgBtnRanked;
		if (img == null)
		{
			img = imgBtnStore2;
		}
		if (img == null)
		{
			img = imgBtnAnvil2;
		}
		if (img == null)
		{
			img = imgBtnFriend2;
		}
		if (img == null)
		{
			img = imgBtnClan2;
		}
		if (img == null)
		{
			img = imgButton;
		}
		return (img != null) ? mGraphics.getImageWidth(img) : 34;
	}

	private int getHudShortcutH()
	{
		Image img = imgBtnRanked;
		if (img == null)
		{
			img = imgBtnStore2;
		}
		if (img == null)
		{
			img = imgBtnAnvil2;
		}
		if (img == null)
		{
			img = imgBtnFriend2;
		}
		if (img == null)
		{
			img = imgBtnClan2;
		}
		if (img == null)
		{
			img = imgButton;
		}
		return (img != null) ? mGraphics.getImageHeight(img) : 34;
	}

	private void paintHudShortcutButton(mGraphics g, int index, Image normal, Image focus, int x, int y)
	{
		bool press = isHudShortcutPressed(index);
		Image img = (press && focus != null) ? focus : normal;
		if (img != null)
		{
			g.drawImage(img, x, y, 0);
			return;
		}
	}

	private bool updateHudButtonPointer()
	{
		if (!GameCanvas.isTouch)
		{
			return false;
		}
		Image changeImg = imgButtonChange;
		if (changeImg == null)
		{
			changeImg = imgButton;
		}
		int changeW = (changeImg != null) ? mGraphics.getImageWidth(changeImg) : 34;
		int changeH = (changeImg != null) ? mGraphics.getImageHeight(changeImg) : 34;
		int changeX = xTG + 17 - changeW / 2;
		int changeY = yTG - 50;
		if (GameCanvas.isPointerHoldIn(changeX, changeY, changeW, changeH))
		{
			mScreen.keyTouch = 22;
			if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				hudButtonTab = (hudButtonTab == 0) ? 1 : 0;
				Sound.play(Sound.MBClick, 0.5f);
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			return true;
		}
		if (hudButtonTab != 1)
		{
			return false;
		}
		int btnW = getHudShortcutW();
		int btnH = getHudShortcutH();
		int rightX = GameCanvas.w - btnW - 8;
		int rankedY = yTG + 22;
		int storeY = rankedY + btnH + HUD_SHORTCUT_GAP;
		int bottomY = GameCanvas.h - btnH - 8;
		int friendX = rightX - btnW - HUD_SHORTCUT_GAP;
		int clanX = friendX - btnW - HUD_SHORTCUT_GAP;
		int[] xs = { rightX, rightX, clanX, friendX, rightX };
		int[] ys = { rankedY, storeY, bottomY, bottomY, bottomY };
		for (int i = 0; i < xs.Length; i++)
		{
			if (isPointerInHudButton(xs[i], ys[i], btnW, btnH))
			{
				mScreen.keyTouch = 30 + i;
				if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					performHudShortcut(i);
					Sound.play(Sound.MBClick, 0.5f);
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
				return true;
			}
		}
		return false;
	}

	private void performHudShortcut(int index)
	{
		switch (index)
		{
		case 0:
			doRanking();
			break;
		case 1:
			doOpenUI(14);
			break;
		case 2:
			if (Char.getMyChar().cClanName.Equals(string.Empty))
			{
				doClanList();
			}
			else
			{
				indexMenu = 0;
				doShowClan();
			}
			break;
		case 3:
			doShowFriendUI();
			break;
		case 4:
			doOpenUI(10);
			break;
		}
	}

	private bool isHudShortcutPressed(int index)
	{
		return mScreen.keyTouch == 30 + index;
	}

	private bool isPointerInHudButton(int x, int y, int w, int h)
	{
		return GameCanvas.isPointerHoldIn(x, y, w, h);
	}

	private void paintMenuButton(mGraphics g)
	{
		int btnW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 50;
		int btnH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 22;
		int modHitW = System.Math.Max(50, btnW) + 6;
		int xMenu = getModMenuX();
		int yMenu = GameCanvas.getBottomSafeBaselineY() - btnH;

		bool modFocused = (GameCanvas.isPointerHoldIn(xMenu - 3, yMenu - 2, modHitW, btnH + 4) && GameCanvas.isPointerDown) || isMenuCustomOpen;
		Paint.PaintObsidianButton(g, xMenu, yMenu, btnW, btnH, modFocused, 5);
		mFont.tahoma_7b_yellow.drawStringVCenter(g, "Mod", xMenu + btnW / 2, yMenu, btnH, mFont.CENTER);

		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();

			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = yMenu - (i + 1) * (btnH + 2);
				bool subFocused = GameCanvas.isPointerHoldIn(xMenu - 3, btnY, modHitW, btnH) && GameCanvas.isPointerDown;
				Paint.PaintObsidianButton(g, xMenu, btnY, btnW, btnH, subFocused, 5);
				(subFocused ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, label, xMenu + btnW / 2, btnY, btnH, mFont.CENTER);
			}
		}
	}

	private static float distToSeg2D(float px, float py, float ax, float ay, float bx, float by)
	{
		float vx = bx - ax, vy = by - ay;
		float wx = px - ax, wy = py - ay;
		float c1 = vx * wx + vy * wy;
		if (c1 <= 0f) return Mathf.Sqrt(wx * wx + wy * wy);
		float c2 = vx * vx + vy * vy;
		if (c2 <= c1)
		{
			float dx = px - bx, dy = py - by;
			return Mathf.Sqrt(dx * dx + dy * dy);
		}
		float t = c1 / c2;
		float ddx = px - (ax + t * vx), ddy = py - (ay + t * vy);
		return Mathf.Sqrt(ddx * ddx + ddy * ddy);
	}

	private static Texture2D bakeSoftTriangleTex(bool pointUp)
	{
		const int sz = 48;
		Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
		tex.filterMode = FilterMode.Bilinear;
		tex.wrapMode = TextureWrapMode.Clamp;
		Color[] cols = new Color[sz * sz];

		// Core triangle in 48x48 space (y=0 bottom, y=47 top in Texture2D)
		// Rounded corner radius = 3.8f gives a smooth, crisp, anti-aliased rounded triangle.
		const float x0 = 11.5f, y0 = 17.0f;
		const float x1 = 36.5f, y1 = 17.0f;
		const float x2 = 24.0f, y2 = 33.0f;
		const float cornerR = 3.8f;

		for (int y = 0; y < sz; y++)
		{
			for (int x = 0; x < sz; x++)
			{
				float px = x + 0.5f;
				float py = pointUp ? (y + 0.5f) : (sz - (y + 0.5f));

				float d0 = distToSeg2D(px, py, x0, y0, x1, y1);
				float d1 = distToSeg2D(px, py, x1, y1, x2, y2);
				float d2 = distToSeg2D(px, py, x2, y2, x0, y0);
				float dMin = Mathf.Min(d0, Mathf.Min(d1, d2));

				float e0 = (x1 - x0) * (py - y0) - (y1 - y0) * (px - x0);
				float e1 = (x2 - x1) * (py - y1) - (y2 - y1) * (px - x1);
				float e2 = (x0 - x2) * (py - y2) - (y0 - y2) * (px - x2);
				bool inside = (e0 >= 0f && e1 >= 0f && e2 >= 0f);

				float sd = (inside ? -dMin : dMin) - cornerR;
				float alpha = Mathf.Clamp01(0.5f - sd / 1.45f);
				cols[y * sz + x] = new Color(1f, 1f, 1f, alpha);
			}
		}
		tex.SetPixels(cols);
		tex.Apply(false, true);
		return tex;
	}

	private static void drawSoftChevron(mGraphics g, int cx, int cy, bool pointUp, int rgb)
	{
		if (Event.current == null || Event.current.type != EventType.Repaint) return;
		if (s_texSoftTriUp == null) s_texSoftTriUp = bakeSoftTriangleTex(true);
		if (s_texSoftTriDown == null) s_texSoftTriDown = bakeSoftTriangleTex(false);

		int z = System.Math.Max(1, mGraphics.zoomLevel);
		Texture2D tex = pointUp ? s_texSoftTriUp : s_texSoftTriDown;
		Color fg = new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 0.98f);
		float tx = g.getTranslateX() * z;
		float ty = g.getTranslateY() * z;
		float sz = 10.5f * z;
		float rx = cx * z + tx - sz * 0.5f;
		float ry = cy * z + ty - sz * 0.5f;

		GkkQuadBatcher.Flush();
		GUI.DrawTexture(new Rect(rx, ry + Mathf.Max(0.8f, 0.35f * z), sz, sz), tex, ScaleMode.StretchToFill, true, 0f,
			new Color(0f, 0f, 0f, 0.45f), Vector4.zero, 0f);
		GUI.DrawTexture(new Rect(rx, ry, sz, sz), tex, ScaleMode.StretchToFill, true, 0f,
			fg, Vector4.zero, 0f);
	}

	public bool isPcLevelSmall()
	{
		if (Char.getMyChar().ctaskId > 1)
		{
			return true;
		}
		return false;
	}

	

	public static void getPortraitModPopupLayout(out int subX, out int subW, out int subH, out int baseY)
	{
		int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
		getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);
		subW = 56;
		subH = 20;
		subX = gW - subW - 4;
		baseY = yMod;
	}

	private void paintPortraitIconMenuGlyph(mGraphics g, int x, int y, int sz, int col)
	{
		g.setColor(col);
		int lx = x + 4;
		int lw = sz - 8;
		g.fillRect(lx, y + 5, lw, 2);
		g.fillRect(lx, y + sz / 2 - 1, lw, 2);
		g.fillRect(lx, y + sz - 7, lw, 2);
	}

	private void paintPortraitTopQuickBar(mGraphics g)
	{
		if (ChatTextField.gI().isShow)
		{
			return;
		}
		int btnSz, xTray, yTray, xAuto, yAuto, xMenu, yMenu, xBag, yBag, xMod, yMod, modW, modH;
		getPortraitBottomHudLayout(out btnSz, out xTray, out yTray, out xAuto, out yAuto, out xMenu, out yMenu, out xBag, out yBag, out xMod, out yMod, out modW, out modH);
		int half = btnSz / 2;

		// === GÓC DƯỚI-TRÁI: CỤM 4 ICON 2x2 (dùng đúng sprite màn ngang, full ô vuông) ===
		// Hàng dưới đáy: [Menu] | [Túi đồ]
		bool menuFocus = GameCanvas.isPointerHoldIn(xMenu - 2, yMenu - 2, btnSz + 4, btnSz + 4) && GameCanvas.isPointerDown;
		if (imgMenu != null)
		{
			int mw = mGraphics.getImageWidth(imgMenu);
			int mh = mGraphics.getImageHeight(imgMenu);
			g.drawRegion(imgMenu, 0, 0, mw, mh, 0, xMenu + half, yMenu + half, mGraphics.HCENTER | mGraphics.VCENTER, btnSz, btnSz);
			if (menuFocus)
			{
				g.setColor(Paint.OBSIDIAN_GOLD_BRIGHT);
				g.drawRoundRect(xMenu, yMenu, btnSz, btnSz, 5, 5);
			}
		}
		else
		{
			Paint.PaintObsidianButton(g, xMenu, yMenu, btnSz, btnSz, menuFocus, 5);
			paintPortraitIconMenuGlyph(g, xMenu, yMenu, btnSz, menuFocus ? 0xFFF6D4 : 0xFFE599);
		}

		bool bagFocus = GameCanvas.isPointerHoldIn(xBag - 2, yBag - 2, btnSz + 4, btnSz + 4) && GameCanvas.isPointerDown;
		if (imgGridInventory != null)
		{
			int iw = mGraphics.getImageWidth(imgGridInventory);
			int ih = mGraphics.getImageHeight(imgGridInventory);
			g.drawRegion(imgGridInventory, 0, 0, iw, ih, 0, xBag + half, yBag + half, mGraphics.HCENTER | mGraphics.VCENTER, btnSz, btnSz);
			if (bagFocus)
			{
				g.setColor(Paint.OBSIDIAN_GOLD_BRIGHT);
				g.drawRoundRect(xBag, yBag, btnSz, btnSz, 5, 5);
			}
		}
		else
		{
			Paint.PaintObsidianButton(g, xBag, yBag, btnSz, btnSz, bagFocus, 5);
		}

		// Hàng trên Menu: [10 Tab] (đúng icon imgButtonChange bản màn ngang) | [Auto] (đúng nút Auto bản màn ngang)
		if (isPaintGridMenu)
		{
			bool trayPress = (mScreen.keyTouch == 22)
				|| (GameCanvas.isPointerHoldIn(xTray - 2, yTray - 2, btnSz + 4, btnSz + 4) && GameCanvas.isPointerDown);
			Image tImg = ((trayPress && imgButtonChangeF != null) ? imgButtonChangeF : imgButtonChange);
			if (tImg == null)
			{
				tImg = trayPress ? imgButton2 : imgButton;
			}
			if (tImg != null)
			{
				int tw = mGraphics.getImageWidth(tImg);
				int th = mGraphics.getImageHeight(tImg);
				int tTransform = isExpandTopGrid ? 3 : 0;
				g.drawRegion(tImg, 0, 0, tw, th, tTransform, xTray + half, yTray + half, mGraphics.VCENTER | mGraphics.HCENTER, btnSz, btnSz);
			}
			else
			{
				Paint.PaintObsidianButton(g, xTray, yTray, btnSz, btnSz, trayPress || isExpandTopGrid, 5);
			}
		}

		string autoLabel = "Tắt";
		bool isAutoActive = false;
		if (Handle.T is GoAuto)
		{
			autoLabel = "Go";
			isAutoActive = true;
		}
		else if (Handle.T is TanSat)
		{
			autoLabel = "Treo";
			isAutoActive = true;
		}
		else if (auto > 0)
		{
			autoLabel = ((!lockAutoMove) ? "Đánh" : "Đứng");
			isAutoActive = true;
		}
		else if (isTudanh)
		{
			autoLabel = "AK";
			isAutoActive = true;
		}
		else if (Handle.T != null)
		{
			autoLabel = "Auto";
			isAutoActive = true;
		}

		bool autoPress = (mScreen.keyTouch == 20)
			|| (GameCanvas.isPointerHoldIn(xAuto - 2, yAuto - 2, btnSz + 4, btnSz + 4) && GameCanvas.isPointerDown);
		if (!isAutoActive)
		{
			Image aImg = (autoPress && imgButton2 != null) ? imgButton2 : imgButton;
			if (aImg != null)
			{
				int aw = mGraphics.getImageWidth(aImg);
				int ah = mGraphics.getImageHeight(aImg);
				g.drawRegion(aImg, 0, 0, aw, ah, 0, xAuto + half, yAuto + half, mGraphics.VCENTER | mGraphics.HCENTER, btnSz, btnSz);
			}
			else
			{
				Paint.PaintObsidianButton(g, xAuto, yAuto, btnSz, btnSz, autoPress, 5);
			}
		}
		else
		{
			PaintBtnAuto2EffectAt(g, xAuto + half, yAuto + half, btnSz + 4, btnSz + 4);
		}
		mFont.tahoma_7_yellow.drawStringVCenter2(g, autoLabel, xAuto + half, yAuto, btnSz, mFont.CENTER, mFont.tahoma_7_grey, 5.4f);

		// === GÓC DƯỚI-PHẢI: NÚT MOD (Danh sách popup dọc ngay phía trên nút Mod như màn ngang) ===
		bool modFocused = (GameCanvas.isPointerHoldIn(xMod - 2, yMod - 2, modW + 4, modH + 4) && GameCanvas.isPointerDown) || isMenuCustomOpen;
		Paint.PaintObsidianButton(g, xMod, yMod, modW, modH, modFocused, 5);
		mFont.tahoma_7b_yellow.drawStringVCenter(g, "Mod", xMod + modW / 2, yMod, modH, mFont.CENTER);

		if (isMenuCustomOpen)
		{
			MyVector vLabels = getCustomMenuLabels();
			int subX, subW, subH, baseY;
			getPortraitModPopupLayout(out subX, out subW, out subH, out baseY);
			for (int i = 0; i < vLabels.size(); i++)
			{
				string label = (string)vLabels.elementAt(i);
				int btnY = baseY - (i + 1) * (subH + 2);
				bool subFocused = GameCanvas.isPointerHoldIn(subX - 2, btnY, subW + 4, subH) && GameCanvas.isPointerDown;
				Paint.PaintObsidianButton(g, subX, btnY, subW, subH, subFocused, 5);
				(subFocused ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, label, subX + subW / 2, btnY, subH, mFont.CENTER);
			}
		}

		// Bảng 10 tab (2x5) bung LÊN TRÊN ngay phía trên cụm 4 icon góc dưới-trái
		if (isPaintGridMenu && isExpandTopGrid)
		{
			int pX, pY, pW, pH, col0Cx, colPitch, row1Cy, row2Cy;
			getTopTrayGridRect(out pX, out pY, out pW, out pH, out col0Cx, out colPitch, out row1Cy, out row2Cy);

			g.fillRoundRectAlpha(pX + 1, pY + 2, pW, pH, 12, 0x000000, 0.40f);
			g.fillRoundRectAlpha(pX, pY, pW, pH, 12, Paint.OBSIDIAN_BG, 0.94f);
			g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
			g.drawRoundRect(pX, pY, pW, pH, 12, 12);

			Image[] row1Icons = { imgGridPhucLoi, imgGridHoatDong, imgGridDauGia, imgGridChest, imgGridLuckyDraw };
			Image[] row2Normal = { imgBtnRanked, imgBtnStore2, imgBtnClan2, imgBtnFriend2, imgBtnAnvil2 };
			Image[] row2Focus  = { imgBtnRankedF, imgBtnStore2F, imgBtnClan2F, imgBtnFriend2F, imgBtnAnvil2F };
			for (int col = 0; col < 5; col++)
			{
				int cellCx = col0Cx + col * colPitch;
				if (row1Icons[col] != null)
				{
					int w1 = mGraphics.getImageWidth(row1Icons[col]);
					int h1 = mGraphics.getImageHeight(row1Icons[col]);
					g.drawRegion(row1Icons[col], 0, 0, w1, h1, 0, cellCx, row1Cy, mGraphics.HCENTER | mGraphics.VCENTER, 24, 24);
				}
				Image r2Img = (isHudShortcutPressed(col) && row2Focus[col] != null) ? row2Focus[col] : row2Normal[col];
				if (r2Img != null)
				{
					int w2 = mGraphics.getImageWidth(r2Img);
					int h2 = mGraphics.getImageHeight(r2Img);
					g.drawRegion(r2Img, 0, 0, w2, h2, 0, cellCx, row2Cy, mGraphics.HCENTER | mGraphics.VCENTER, 24, 24);
				}
			}
			if (Char.getMyChar() != null && Char.getMyChar().isAdmin)
			{
				int adminBtnX = pX + 6;
				int adminBtnY = row2Cy + 13 + 5;
				int adminBtnW = pW - 12;
				int adminBtnH = 20;
				paintOcdMiniBtn(g, "Admin", adminBtnX, adminBtnY, adminBtnW, adminBtnH, true);
			}
		}
	}

	private void paintPortraitJarBottomHud(mGraphics g)
	{
		if (isPaintPopup() || GameCanvas.menu.showMenu || GameCanvas.currentDialog != null
			|| ChatTextField.gI().isShow || FeaturePanel.isShow || ChatPopup.currentMultilineChatPopup != null)
		{
			return;
		}
		resetTranslate(g);
		loadInforBar();

		int barX, barY, barW, barH, miniX, miniY, miniW, miniH;
		getPortraitHudBarRect(out barX, out barY, out barW, out barH, out miniX, out miniY, out miniW, out miniH);

		// 1. Góc trên-trái: Thanh HP / MP / LV / EXP kịch trần
		g.fillRoundRectAlpha(barX, barY + 1, barW, barH, 8, 0x000000, 0.42f);
		g.fillRoundRectAlpha(barX, barY, barW, barH, 8, Paint.OBSIDIAN_BG, 0.90f);
		g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
		g.drawRoundRect(barX, barY, barW, barH, 8, 8);

		Char me = Char.getMyChar();
		if (me != null)
		{
			const int lvColW = 30;
			g.setColor(Paint.OBSIDIAN_SLOT_BORDER, 0.7f);
			g.fillRect(barX + lvColW, barY + 3, 1, barH - 6);

			mFont.bigNumber_yellow.drawString(g, string.Empty + me.clevel, barX + lvColW / 2, barY + 2, mFont.CENTER);
			long expDen = (me.clevel >= 0 && me.clevel < exps.Length && exps[me.clevel] > 0) ? exps[me.clevel] : 1L;
			long expVal = (me.cExpDown <= 0) ? (me.cExpR * 10000L / expDen) : (me.cExpDown * 10000L / expDen);
			int expDec = (int)(expVal % 100L);
			string expStr = ((me.cExpDown <= 0) ? (string.Empty + expVal / 100L) : ("-" + expVal / 100L)) + "." + ((expDec >= 10) ? (string.Empty + expDec) : ("0" + expDec)) + "%";
			mFont.number_white.drawString(g, expStr, barX + lvColW / 2, barY + 19, mFont.CENTER);

			int gx = barX + lvColW + 4;
			int gw = System.Math.Max(40, barW - lvColW - 8);
			int maxHp = (me.cMaxHP > 0) ? me.cMaxHP : 1;
			int maxMp = (me.cMaxMP > 0) ? me.cMaxMP : 1;
			int fillHp = System.Math.Max(0, System.Math.Min(gw, (int)((long)me.cHP * gw / maxHp)));
			int fillMp = System.Math.Max(0, System.Math.Min(gw, (int)((long)me.cMP * gw / maxMp)));
			int fillExp = System.Math.Max(0, System.Math.Min(gw, (int)(me.cExpR * gw / expDen)));

			int hpY = barY + 3;
			g.setColor(0x161B26);
			g.fillRect(gx, hpY, gw, 9);
			if (fillHp > 0)
			{
				g.setColor(0xD92B2B);
				g.fillRect(gx, hpY, fillHp, 9);
				g.setColor(0xFF6B6B, 0.35f);
				g.fillRect(gx, hpY, fillHp, 3);
			}
			mFont.number_white.drawString(g, string.Empty + me.cHP, gx + gw / 2, hpY, mFont.CENTER);

			int mpY = barY + 14;
			g.setColor(0x161B26);
			g.fillRect(gx, mpY, gw, 9);
			if (fillMp > 0)
			{
				g.setColor(0x1976D2);
				g.fillRect(gx, mpY, fillMp, 9);
				g.setColor(0x64B5F6, 0.35f);
				g.fillRect(gx, mpY, fillMp, 2);
			}
			mFont.number_white.drawString(g, string.Empty + me.cMP, gx + gw / 2, mpY, mFont.CENTER);

			int expY = barY + 25;
			g.setColor(0x162426);
			g.fillRect(gx, expY, gw, 3);
			if (fillExp > 0)
			{
				g.setColor(0x2EE69A);
				g.fillRect(gx, expY, fillExp, 3);
			}
			g.setColor(0x0B1018);
			for (int t = 1; t < 10; t++)
			{
				g.fillRect(gx + t * gw / 10, expY, 1, 3);
			}
		}

		// 2. Giữa dưới cùng (sát mép trên bàn phím J2ME): 5 ô kỹ năng khi sống, hoặc 2 nút chức năng ở giữa khi chết (không đè Mod)
		if (center != cmdDead)
		{
			for (int i = 0; i < 5; i++)
			{
				int sx, sy, sz;
				getPortraitSkillSlotRect(i, out sx, out sy, out sz);
				Skill sk = getPortraitHotbarSkill(i);
				bool isActiveSk = (me != null && sk != null && me.myskill == sk);
				Paint.PaintObsidianSlot(g, sx, sy, sz, sz, isActiveSk, false, 4);
				if (sk != null)
				{
					sk.paint(sx + sz / 2, sy + sz / 2, g);
				}
				if (isActiveSk)
				{
					Paint.PaintObsidianSlotFocus(g, sx, sy, sz, sz, 4);
				}
				mFont.number_yellow.drawString(g, (i + 1).ToString(), sx + 2, sy + 1, mFont.LEFT);
			}
		}
		else
		{
			int btn1X, btn2X, btnY, btnW, btnH;
			getPortraitDeadButtonsLayout(out btn1X, out btn2X, out btnY, out btnW, out btnH);
			bool f1 = GameCanvas.isPointerHoldIn(btn1X - 2, btnY - 2, btnW + 4, btnH + 4) && GameCanvas.isPointerDown;
			bool f2 = GameCanvas.isPointerHoldIn(btn2X - 2, btnY - 2, btnW + 4, btnH + 4) && GameCanvas.isPointerDown;
			Paint.PaintObsidianButton(g, btn1X, btnY, btnW, btnH, f1, 5);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, mResources.DIES[2], btn1X + btnW / 2, btnY, btnH, mFont.CENTER);
			Paint.PaintObsidianButton(g, btn2X, btnY, btnW, btnH, f2, 5);
			mFont.tahoma_7b_yellow.drawStringVCenter(g, "Hồi sinh", btn2X + btnW / 2, btnY, btnH, mFont.CENTER);
		}
	}

	private void paintInfoBar(mGraphics g)
	{
		if (GameCanvas.isPortraitUI())
		{
			paintPortraitJarBottomHud(g);
			return;
		}
		if (GameCanvas.isTouch)
		{
			resetTranslate(g);
			loadInforBar();
			int num = Char.getMyChar().cHP * hpBarW / Char.getMyChar().cMaxHP;
			int w = Char.getMyChar().cMP * mpBarW / Char.getMyChar().cMaxMP;
			int w2 = (int)(Char.getMyChar().cExpR * expBarW / exps[Char.getMyChar().clevel]);
			if (num > hpBarW)
			{
				num = 0;
			}
			g.setColor(6191872);
			g.fillRect(0, hpBarY - 10, expBarW, 3);
			g.setColor(6350080);
			g.fillRect(0, hpBarY - 10, w2, 3);
			g.setColor(7020544);
			g.fillRect(0, hpBarY - 10, expBarW, 1);
			g.fillRect(0, hpBarY - 7, expBarW, 1);
			for (int i = 0; i < 10; i++)
			{
				g.fillRect(i * expBarW / 10 - 1, hpBarY - 10, 1, 3);
			}
			g.setColor(0, 0.8f);
			g.fillRect(hpBarX - 1, hpBarY, wColoerMp, hColorMp);
			g.setColor(15007764);
			g.fillRect(hpBarX, hpBarY, num, 9);
			g.setColor(0, 0.8f);
			g.fillRect(hpBarX - 28, hpBarY + 13, wColoerMp, hColorMp);
			g.setColor(21989);
			g.fillRect(hpBarX, hpBarY + 16, w, 7);
			g.drawImage(imgTopBar, 0, hpBarY - 7, 0);
			mFont.number_white.drawString(g, string.Empty + Char.getMyChar().cHP, hpBarX + hpBarW / 2 - 30, hpBarY + 1, 0);
			mFont.number_white.drawString(g, string.Empty + Char.getMyChar().cMP, hpBarX + hpBarW / 2 - 30, hpBarY + 16, 0);
			mFont.bigNumber_yellow.drawString(g, string.Empty + Char.getMyChar().clevel, hpBarX - 25, hpBarY + 1, 2);
			long num2 = 0L;
			num2 = ((Char.getMyChar().cExpDown <= 0) ? (Char.getMyChar().cExpR * 10000 / exps[Char.getMyChar().clevel]) : (Char.getMyChar().cExpDown * 10000 / exps[Char.getMyChar().clevel]));
			int num3 = (int)(num2 % 100);
			mFont.number_white.drawString(g, ((Char.getMyChar().cExpDown <= 0) ? (string.Empty + num2 / 100) : ("-" + num2 / 100)) + "." + ((num3 >= 10) ? (string.Empty + num3) : ("0" + num3)) + "%", hpBarX - 25, hpBarY + 20, 2);
			// Bản ngang: hiển thị giờ ngay dưới thanh MP để không đè bảng nhân vật dưới MiniMap
			mFont.tahoma_7_yellow.drawString2(g, System.DateTime.Now.ToString("HH:mm:ss"), hpBarX, hpBarY + 26, 0, mFont.tahoma_7_grey, 6.0f);
		}
	}

	private void paintSelectedSkill(mGraphics g)
	{
		if (GameCanvas.isPortraitUI() || hudButtonTab == 1)
		{
			return;
		}
		if (GameCanvas.currentDialog != null || ChatPopup.currentMultilineChatPopup != null || GameCanvas.menu.showMenu || isPaintPopup() || center == cmdDead || (GameCanvas.isTouch && Char.getMyChar().vSkill.size() < 2) || !isPaintSelectSkill)
		{
			return;
		}
		for (int i = 1; i < onScreenSkill.Length; i++)
		{
			int num = xSkill + xS[i];
			int num2 = yS[i];
			if (GameCanvas.isTouchControlSmallScreen)
			{
				if (Info.hI > 0)
				{
					yS[i] = 55 + Info.hI;
				}
				else
				{
					yS[i] = 55;
				}
			}
			if (GameCanvas.isTouch && GameCanvas.isTouchControl)
			{
				g.drawImage(imgButton, num, num2, 0);
			}
			else
			{
				g.setColor(16764040);
				g.drawRect(num, num2, 34, 32);
			}
			Skill skill = onScreenSkill[i];

			if (!GameCanvas.isTouch)
			{
				g.setColor(0);
				g.fillRect(num, num2, 34, 32);
			}
			if (skill == null)
			{
				continue;
			}
			if (i == selectedIndexSkill)
			{
				g.drawImage(imgButton2, num, num2, 0);
			}
			skill.paint(num + 17, num2 + 16, g);
			if (Main.isPC)
			{
				int num3 = i + ((!GameCanvas.isChangMapKey) ? 1 : 6);
				if (num3 >= 10)
				{
					num3 = 0;
				}
				mFont.numberb_white.drawString(g, num3 + string.Empty, xSkill + xS[i] + 11, yS[i] - mFont.numberb_white.getHeight() - 2, 0);
			}
		}
	}

	public void paintOpen(mGraphics g)
	{
		if (isstarOpen)
		{
			g.translate(-g.getTranslateX(), -g.getTranslateY());
			g.fillRect(0, 0, GameCanvas.w, moveUp);
			g.setColor(10275899);
			g.fillRect(0, moveUp - 1, GameCanvas.w, 1);
			g.fillRect(0, moveDow + 1, GameCanvas.w, 1);
		}
	}
}
