using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void updateKeyBuyItemUITouch()
	{
		if (GameCanvas.menu.showMenu || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(popupX, popupY, popupW, Hitem) && (!isPaintItemInfo || GameCanvas.w >= 320 || hasLiveItemInfoPane()) && GameCanvas.isPointerClick)
		{
			if (GameCanvas.isPointerHoldIn(gW2 - 80, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu--;
				updateCommandForUI();
				Sound.play(Sound.MBClick, 0.5f);
			}
			if (GameCanvas.isPointerHoldIn(gW2 + 10, popupY + 5, 60, 40))
			{
				indexSelect = 0;
				indexMenu++;
				updateCommandForUI();
				Sound.play(Sound.MBClick, 0.5f);
			}
			indexTitle = 0;
			if (!isPaintUI())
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
			else
			{
				if (isPaintStore)
				{
					if (indexMenu < 0)
					{
						indexMenu = mResources.TITLESTORE.Length - 1;
					}
					else if (indexMenu > mResources.TITLESTORE.Length - 1)
					{
						indexMenu = 0;
					}
					getCurrentStoreData();
				}
				else if (isPaintAuctionBuy)
				{
					if (indexMenu < 0)
					{
						indexMenu = mResources.MENUSTANDS.Length - 1;
					}
					else if (indexMenu > mResources.MENUSTANDS.Length - 1)
					{
						indexMenu = 0;
					}
					arrItemStands = null;
					Service.gI().menu(0, 28, 0, indexMenu);
					indexSelect = -1;
				}
				else if (isPaintEliteShop || isPaintAuto)
				{
					indexMenu = 0;
				}
				else if (indexMenu < 0)
				{
					indexMenu = 1;
				}
				else if (indexMenu > 1)
				{
					indexMenu = 0;
				}
				if (isPaintEliteShop)
				{
					indexMenu = 0;
				}
			}
			isPaintItemInfo = false;
			scrMain.clear();
			scrInfo.clear();
			if (GameCanvas.isPortraitUI())
			{
				setPopupSize(FRAME_L_W, FRAME_L_H);
			}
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
		if (isPaintAuto)
		{
			if (GameCanvas.keyPressedz[13])
			{
				GameCanvas.keyPressedz[13] = false;
				resetButton();
				return;
			}
			bool isRealClick = GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease;
			if (GameCanvas.isTouch && isRealClick && Paint.isHoldCloseButtonX(popupX, popupY, popupW))
			{
				Sound.play(Sound.MBClick, 0.5f);
				resetButton();
				GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
				return;
			}
			ScrollResult srAuto = null;
			if (GameCanvas.isTouch)
			{
				srAuto = scrMain.updateKey();
			}
			else
			{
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

			if (GameCanvas.isTouch && isRealClick)
			{
				int tab = getSimpleTabIndexAt(AUTO_UI_TABS, popupX, popupW, popupY + 6, _autoTabW, _autoTabH, _autoTabGap, GameCanvas.px, GameCanvas.py);
				if (tab >= 0)
				{
					if (_autoTabIndex != tab)
					{
						_autoTabIndex = tab;
						Sound.play(Sound.MBClick, 0.5f);
						indexRow = 0;
						scrMain.clear();
						updateCommandForUI();
					}
					GameCanvas.isPointerJustRelease = false;
					GameCanvas.isPointerClick = false;
				}
			}

			if (GameCanvas.isTouch && GameCanvas.isPortraitUI())
			{
				int pBoxX = popupX + 7;
				int pBoxY = popupY + 32;
				int pBoxW = popupW - 14;
				int pBoxH = popupH - 53;
				if (srAuto != null && srAuto.isFinish && !scrMain.isDownWhenRunning
					&& GameCanvas.px >= pBoxX && GameCanvas.px <= pBoxX + pBoxW
					&& GameCanvas.py >= pBoxY && GameCanvas.py <= pBoxY + pBoxH)
				{
					int lx = pBoxX + 8;
					int rightEdge = pBoxX + pBoxW - 8;
					int y0 = pBoxY + 6;
					int relY = GameCanvas.py - y0 + scrMain.cmy;
					int row = (relY >= -2) ? (relY / PORTRAIT_AUTO_ROW_STEP) : -1;
					if (_autoTabIndex == 0 && row >= 0 && row < 20)
					{
						if (row == 3 && isGameSpeed && GameCanvas.px >= rightEdge - 36)
						{
							GameCanvas.inputDlg.show("Nhập tốc độ game (1-20, mặc định 8)", new Command(mResources.OK, 15150), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 4 && !Main.isPC && GameCanvas.px >= rightEdge - 46)
						{
							resetButton();
							global::TouchKeyLayout.OpenEditor();
						}
						else if (row == 8 && isAutoPK && GameCanvas.px >= rightEdge - 60)
						{
							autoPkMode = (autoPkMode + 1) % 3;
							RMS.saveRMSInt("autoPkMode", autoPkMode);
							int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
							Service.gI().changePk(desiredPk);
							SaveAutoSettings();
						}
						else if (row == 10)
						{
							GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 19)
						{
							LoadSettingFromTab1();
							Sound.play(Sound.MBClick, 0.5f);
						}
						else
						{
							switch (row)
							{
							case 0:
								Sound.isSound = !Sound.isSound;
								RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
								GameMidlet.isPlaySound = Sound.isSound;
								Sound.bMuzikDisable = !Sound.isSound;
								if (!Sound.isSound) { Sound.stopAll(); Sound.stopAllBg(); }
								break;
							case 1:
								isNightMode = !isNightMode;
								if (isNightMode)
								{
									GameCanvas.typeBg = 2;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[2];
									GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl1");
									GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun1");
								}
								else
								{
									GameCanvas.typeBg = TileMap.bgID;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[TileMap.bgID];
									if (GameCanvas.typeBg >= 0 && GameCanvas.typeBg <= 1) { GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl0"); GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun0"); }
									else if (GameCanvas.typeBg == 7 || GameCanvas.typeBg == 11 || GameCanvas.typeBg == 12) { GameCanvas.imgCloud = ((TileMap.mapID == 20) ? null : GameCanvas.loadImage("/bg/cl0")); GameCanvas.imgSun = null; }
									else if (GameCanvas.typeBg == 13 || GameCanvas.typeBg == 15) { GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl2"); GameCanvas.imgSun = null; }
									else { GameCanvas.imgCloud = null; GameCanvas.imgSun = null; }
								}
								break;
							case 2:
								GameCanvas.lowGraphic = !GameCanvas.lowGraphic;
								RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
								break;
							case 3:
								isGameSpeed = !isGameSpeed;
								UnityEngine.Time.timeScale = isGameSpeed ? ((gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f)) : 1f;
								break;
							case 4:
								isTouchKey = !isTouchKey;
								RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
								break;
							case 5: isVoicePrivate = !isVoicePrivate; break;
							case 6: isVoicePublic = !isVoicePublic; break;
							case 7: isVoiceWorld = !isVoiceWorld; break;
							case 8:
								isAutoPK = !isAutoPK;
								RMS.saveRMSInt("isAutoPK", isAutoPK ? 1 : 0);
								if (isAutoPK)
								{
									int desiredPk2 = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
									Service.gI().changePk(desiredPk2);
									_autoPkSyncedOnce = true;
								}
								else _autoPkSyncedOnce = false;
								break;
							case 9: nhanvat = !nhanvat; break;
							case 11: isHidePlayer = !isHidePlayer; break;
							case 12: isPaintChatSummary = !isPaintChatSummary; break;
							case 13: isHideWeaponFashion = !isHideWeaponFashion; break;
							case 14: isHideMask = !isHideMask; break;
							case 15: isHideFashion = !isHideFashion; break;
							case 16: doToggleHideMount(); break;
							case 17:
								isHideNotifyBar = !isHideNotifyBar;
								if (isHideNotifyBar) InfoMe.clearDisplay();
								break;
							case 18:
								global::CharSpineRenderer.IsEnabled = !global::CharSpineRenderer.IsEnabled;
								break;
							}
							SaveAutoSettings();
						}
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					if (_autoTabIndex == 1 && row >= 0 && row < 12)
					{
						if (row == 0 && Char.isAHP && GameCanvas.px >= rightEdge - 68 && GameCanvas.px <= rightEdge - 35)
						{
							GameCanvas.inputDlg.show(mResources.AHP_TEXT, new Command(mResources.OK, 1511), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 0 && Char.isAHP && GameCanvas.px >= rightEdge - 34)
						{
							GameCanvas.inputDlg.show(mResources.AMP_TEXT, new Command(mResources.OK, 1512), TField.INPUT_TYPE_NUMERIC);
						}
						else if (row == 1 && Char.isAFood && GameCanvas.px >= rightEdge - 40)
						{
							MyVector myVector = new MyVector();
							for (int lv = 0; lv < 8; lv++) myVector.addElement(new Command(mResources.ALEVEL[lv], 15130 + lv));
							GameCanvas.menu.startAt(myVector, 0);
							GameCanvas.menu.disableClose = true;
						}
						else if (row == 7 && GameCanvas.px >= rightEdge - 48)
						{
							openAutoUseConfigModal();
							Sound.play(Sound.MBClick, 0.5f);
						}
						else if (row <= 2)
						{
							indexRow = row;
							indexTitle = 1;
							doAutoSelect();
						}
						else
						{
							switch (row)
							{
							case 3: Char.isABuff = !Char.isABuff; break;
							case 4: isAutoManaShield = !isAutoManaShield; break;
							case 5: isAutoBurnAndHide = !isAutoBurnAndHide; break;
							case 6: isAutoClone = !isAutoClone; break;
							case 7: isAutoUseItem = !isAutoUseItem; break;
							case 8: cfgDieMP = !cfgDieMP; break;
							case 9: cfgReMap = !cfgReMap; break;
							case 10: HoiSinhLuong = !HoiSinhLuong; break;
							case 11: cfgChuyenMapHetBoss = !cfgChuyenMapHetBoss; break;
							}
							SaveAutoSettings();
						}
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					if (_autoTabIndex == 2 && row >= 0 && row < 6)
					{
						if (row == 0)
						{
							Char.isANoPick = !Char.isANoPick;
							if (Char.isANoPick) { Char.cfgLootGood = false; Char.cfgLootAll = false; Char.cfgLootById = false; }
							else if (!Char.cfgLootGood && !Char.cfgLootAll && !Char.cfgLootById) Char.cfgLootGood = true;
							SaveAutoSettings();
						}
						else if (row == 1)
						{
							Char.isANoPick = false;
							Char.cfgLootGood = !Char.cfgLootGood;
							if (Char.cfgLootGood) Char.cfgLootAll = false;
							SaveAutoSettings();
						}
						else if (row == 2)
						{
							Char.isANoPick = false;
							Char.cfgLootAll = !Char.cfgLootAll;
							if (Char.cfgLootAll) Char.cfgLootGood = false;
							SaveAutoSettings();
						}
						else if (row == 3)
						{
							if (GameCanvas.px >= rightEdge - 60)
							{
								GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, 15164), TField.INPUT_TYPE_ANY);
								GameCanvas.inputDlg.tfInput.setText(Char.cfgLootItemIds ?? string.Empty);
							}
							else
							{
								Char.isANoPick = false;
								Char.cfgLootById = !Char.cfgLootById;
								SaveAutoSettings();
							}
						}
						else if (row == 4)
						{
							HutVatPham = !HutVatPham;
							SaveAutoSettings();
						}
						else if (row == 5)
						{
							if (GameCanvas.px >= rightEdge - 66)
							{
								right = new Command(mResources.CLOSE, gI(), 11087, null);
								indexMenu = 0;
								isPaintAuto = false;
								isPaintItemDell = true;
								setPopupSize(FRAME_M_W, FRAME_M_H);
							}
							else
							{
								cfgAutoSellItem = !cfgAutoSellItem;
								SaveAutoSettings();
							}
						}
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					if (_autoTabIndex == 3 && row >= 0 && row < 7)
					{
						switch (row)
						{
						case 0: cfgDanhQuai = !cfgDanhQuai; break;
						case 1: cfgTinhAnh = !cfgTinhAnh; break;
						case 2: cfgThuLinh = !cfgThuLinh; break;
						case 3: cfgPriorityBoss = !cfgPriorityBoss; break;
						case 4: cfgPriorityPlayer = !cfgPriorityPlayer; break;
						case 5: cfgDongBang = !cfgDongBang; break;
						case 6: cfgHideSkill = !cfgHideSkill; break;
						}
						SaveAutoSettings();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
				}
				return;
			}

			if (GameCanvas.isTouch && isRealClick)
			{
				int boxX = popupX + 7;
				int boxY = popupY + 32;
				int boxW = popupW - 14;
				int boxH = popupH - 53;
				if (GameCanvas.px < boxX || GameCanvas.px > boxX + boxW || GameCanvas.py < boxY || GameCanvas.py > boxY + boxH)
				{
					return;
				}

				int yBase = popupY + 39;
				if (_autoTabIndex == 0)
				{
					int col1X = popupX + 14;
					int col2X = popupX + popupW / 3 + 6;
					int col3X = popupX + (popupW * 2) / 3 + 4;

					// Kiểm tra các ô thông số / nút phụ trước
					int ySpeed = yBase + 3 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (isGameSpeed && GameCanvas.px >= col1X + 86 && GameCanvas.px <= col1X + 114 && GameCanvas.py >= ySpeed - 1 && GameCanvas.py <= ySpeed + 15)
					{
						GameCanvas.inputDlg.show("Nhập tốc độ game (1-20, mặc định 8)", new Command(mResources.OK, 15150), TField.INPUT_TYPE_NUMERIC);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yJoy = yBase + 4 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (!Main.isPC && GameCanvas.px >= col1X + 90 && GameCanvas.px <= col1X + 128 && GameCanvas.py >= yJoy - 2 && GameCanvas.py <= yJoy + 16)
					{
						resetButton();
						global::TouchKeyLayout.OpenEditor();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yLoad = yBase + 6 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (GameCanvas.px >= col1X && GameCanvas.px <= col1X + 102 && GameCanvas.py >= yLoad - 3 && GameCanvas.py <= yLoad + 18)
					{
						LoadSettingFromTab1();
						Sound.play(Sound.MBClick, 0.5f);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int yPk = yBase + 3 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (isAutoPK && GameCanvas.px >= col2X + 60 && GameCanvas.px <= col2X + 112 && GameCanvas.py >= yPk - 2 && GameCanvas.py <= yPk + 15)
					{
						autoPkMode = (autoPkMode + 1) % 3;
						RMS.saveRMSInt("autoPkMode", autoPkMode);
						int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
						Service.gI().changePk(desiredPk);
						SaveAutoSettings();
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}
					int ySp = yBase + 5 * AUTO_UI_ROW_STEP - scrMain.cmy;
					if (GameCanvas.px >= col2X + 84 && GameCanvas.px <= col2X + 118 && GameCanvas.py >= ySp - 1 && GameCanvas.py <= ySp + 15)
					{
						GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
						GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
						return;
					}

					// Kiểm tra click vào từng dòng 3 cột (7 hàng)
					for (int r = 0; r < 7; r++)
					{
						int yy = yBase + r * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						// Cột 1 (hàng 0..5 là checkbox, hàng 6 là LoadSetting đã xử lý trên)
						if (r < 6 && GameCanvas.px >= col1X && GameCanvas.px <= col1X + 84)
						{
							if (r == 0)
							{
								Sound.isSound = !Sound.isSound;
								RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
								GameMidlet.isPlaySound = Sound.isSound;
								Sound.bMuzikDisable = !Sound.isSound;
								if (!Sound.isSound)
								{
									Sound.stopAll();
									Sound.stopAllBg();
								}
							}
							else if (r == 1)
							{
								isNightMode = !isNightMode;
								if (isNightMode)
								{
									GameCanvas.typeBg = 2;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[2];
									GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl1");
									GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun1");
								}
								else
								{
									GameCanvas.typeBg = TileMap.bgID;
									GameCanvas.skyColor = StaticObj.SKYCOLOR[TileMap.bgID];
									if (GameCanvas.typeBg >= 0 && GameCanvas.typeBg <= 1)
									{
										GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl0");
										GameCanvas.imgSun = GameCanvas.loadImage("/bg/sun0");
									}
									else if (GameCanvas.typeBg == 7 || GameCanvas.typeBg == 11 || GameCanvas.typeBg == 12)
									{
										GameCanvas.imgCloud = ((TileMap.mapID == 20) ? null : GameCanvas.loadImage("/bg/cl0"));
										GameCanvas.imgSun = null;
									}
									else if (GameCanvas.typeBg == 13 || GameCanvas.typeBg == 15)
									{
										GameCanvas.imgCloud = GameCanvas.loadImage("/bg/cl2");
										GameCanvas.imgSun = null;
									}
									else
									{
										GameCanvas.imgCloud = null;
										GameCanvas.imgSun = null;
									}
								}
							}
							else if (r == 2)
							{
								GameCanvas.lowGraphic = !GameCanvas.lowGraphic;
								RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
							}
							else if (r == 3)
							{
								isGameSpeed = !isGameSpeed;
								UnityEngine.Time.timeScale = isGameSpeed ? ((gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f)) : 1f;
							}
							else if (r == 4)
							{
								isTouchKey = !isTouchKey;
								RMS.saveRMSInt("isSoftKey", isTouchKey ? 1 : 2);
							}
							else if (r == 5)
							{
								global::CharSpineRenderer.IsEnabled = !global::CharSpineRenderer.IsEnabled;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 2
						int col2Max = (r == 3 && isAutoPK) ? (col2X + 58) : (col2X + 84);
						if (r < 6 && GameCanvas.px >= col2X && GameCanvas.px <= col2Max)
						{
							if (r == 0) isVoicePrivate = !isVoicePrivate;
							else if (r == 1) isVoicePublic = !isVoicePublic;
							else if (r == 2) isVoiceWorld = !isVoiceWorld;
							else if (r == 3)
							{
								isAutoPK = !isAutoPK;
								RMS.saveRMSInt("isAutoPK", isAutoPK ? 1 : 0);
								if (isAutoPK)
								{
									int desiredPk2 = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
									Service.gI().changePk(desiredPk2);
									_autoPkSyncedOnce = true;
								}
								else
								{
									_autoPkSyncedOnce = false;
								}
							}
							else if (r == 4) nhanvat = !nhanvat;
							else if (r == 5)
							{
								GameCanvas.inputDlg.show("Tốc độ NextMap (milisecond)", new Command("Đặt", 1100075), TField.INPUT_TYPE_NUMERIC);
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 3: Nhóm Ẩn...
						if (GameCanvas.px >= col3X && GameCanvas.px <= popupX + popupW - 10)
						{
							if (r == 0) isHidePlayer = !isHidePlayer;
							else if (r == 1) isPaintChatSummary = !isPaintChatSummary;
							else if (r == 2) isHideWeaponFashion = !isHideWeaponFashion;
							else if (r == 3) isHideMask = !isHideMask;
							else if (r == 4) isHideFashion = !isHideFashion;
							else if (r == 5) doToggleHideMount();
							else if (r == 6)
							{
								isHideNotifyBar = !isHideNotifyBar;
								if (isHideNotifyBar)
								{
									InfoMe.clearDisplay();
								}
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}

				if (_autoTabIndex == 1)
				{
					int col1X = popupX + 14;
					int col2X = popupX + popupW / 3 + 6;
					int col3X = popupX + (popupW * 2) / 3 - 2;

					for (int i = 0; i < 5; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						// Ô thông số %HP, %MP, thức ăn & nút Chỉnh Auto dùng item
						if (i == 0 && Char.isAHP && GameCanvas.px >= col1X + 74 && GameCanvas.px <= col1X + 102)
						{
							GameCanvas.inputDlg.show(mResources.AHP_TEXT, new Command(mResources.OK, 1511), TField.INPUT_TYPE_NUMERIC);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 0 && Char.isAHP && GameCanvas.px >= col1X + 103 && GameCanvas.px <= col1X + 132)
						{
							GameCanvas.inputDlg.show(mResources.AMP_TEXT, new Command(mResources.OK, 1512), TField.INPUT_TYPE_NUMERIC);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 1 && Char.isAFood && GameCanvas.px >= col1X + 84 && GameCanvas.px <= col1X + 115)
						{
							MyVector myVector = new MyVector();
							for (int lv = 0; lv < 8; lv++)
							{
								myVector.addElement(new Command(mResources.ALEVEL[lv], 15130 + lv));
							}
							GameCanvas.menu.startAt(myVector, 0);
							GameCanvas.menu.disableClose = true;
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 0 && GameCanvas.px >= col3X + 90 && GameCanvas.px <= col3X + 132)
						{
							openAutoUseConfigModal();
							Sound.play(Sound.MBClick, 0.5f);
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 1 checkbox (0..2)
						int c1Max = (i == 0) ? (col1X + 73) : (col1X + 83);
						if (i < 3 && GameCanvas.px >= col1X && GameCanvas.px <= c1Max)
						{
							indexRow = i;
							indexTitle = 1;
							doAutoSelect();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 2 checkbox (0..3)
						if (i < 4 && GameCanvas.px >= col2X && GameCanvas.px <= col3X - 6)
						{
							if (i == 0) Char.isABuff = !Char.isABuff;
							else if (i == 1) isAutoManaShield = !isAutoManaShield;
							else if (i == 2) isAutoBurnAndHide = !isAutoBurnAndHide;
							else if (i == 3) isAutoClone = !isAutoClone;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}

						// Cột 3 checkbox (0..4)
						int c3Max = (i == 0) ? (col3X + 88) : (popupX + popupW - 10);
						if (GameCanvas.px >= col3X && GameCanvas.px <= c3Max)
						{
							if (i == 0) isAutoUseItem = !isAutoUseItem;
							else if (i == 1) cfgDieMP = !cfgDieMP;
							else if (i == 2) cfgReMap = !cfgReMap;
							else if (i == 3) HoiSinhLuong = !HoiSinhLuong;
							else if (i == 4) cfgChuyenMapHetBoss = !cfgChuyenMapHetBoss;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}

				if (_autoTabIndex == 2)
				{
					int cx = popupX + 17;
					int col2X = popupX + popupW / 2 + 4;
					for (int i = 0; i < 5; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						if (i == 0 && GameCanvas.px >= cx && GameCanvas.px <= cx + 120)
						{
							Char.isANoPick = !Char.isANoPick;
							if (Char.isANoPick)
							{
								Char.cfgLootGood = false;
								Char.cfgLootAll = false;
								Char.cfgLootById = false;
							}
							else if (!Char.cfgLootGood && !Char.cfgLootAll && !Char.cfgLootById)
							{
								Char.cfgLootGood = true;
							}
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 1)
						{
							if (GameCanvas.px >= cx && GameCanvas.px <= col2X - 8)
							{
								Char.isANoPick = false;
								Char.cfgLootGood = !Char.cfgLootGood;
								if (Char.cfgLootGood) Char.cfgLootAll = false;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							if (GameCanvas.px >= col2X && GameCanvas.px <= popupX + popupW - 12)
							{
								Char.isANoPick = false;
								Char.cfgLootAll = !Char.cfgLootAll;
								if (Char.cfgLootAll) Char.cfgLootGood = false;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
						if (i == 2)
						{
							if (GameCanvas.px >= cx + 92 && GameCanvas.px <= cx + 150)
							{
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								GameCanvas.inputDlg.show("Nhập danh sách ID vật phẩm cần nhặt (cách nhau dấu phẩy):", new Command(mResources.OK, 15164), TField.INPUT_TYPE_ANY);
								GameCanvas.inputDlg.tfInput.setText(Char.cfgLootItemIds ?? string.Empty);
								return;
							}
							if (GameCanvas.px >= cx && GameCanvas.px <= cx + 90)
							{
								Char.isANoPick = false;
								Char.cfgLootById = !Char.cfgLootById;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
						if (i == 3 && GameCanvas.px >= cx && GameCanvas.px <= cx + 120)
						{
							HutVatPham = !HutVatPham;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i == 4)
						{
							if (GameCanvas.px >= cx + 92 && GameCanvas.px <= cx + 154)
							{
								right = new Command(mResources.CLOSE, gI(), 11087, null);
								indexMenu = 0;
								isPaintAuto = false;
								isPaintItemDell = true;
								setPopupSize(FRAME_M_W, FRAME_M_H);
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
							if (GameCanvas.px >= cx && GameCanvas.px <= cx + 90)
							{
								cfgAutoSellItem = !cfgAutoSellItem;
								SaveAutoSettings();
								GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
								return;
							}
						}
					}
					return;
				}

				if (_autoTabIndex == 3)
				{
					int cx = popupX + 17;
					int col2X = popupX + popupW / 2 + 4;
					for (int i = 0; i < 4; i++)
					{
						int yy = yBase + i * AUTO_UI_ROW_STEP - scrMain.cmy;
						if (GameCanvas.py < yy - 2 || GameCanvas.py > yy + 17) continue;

						if (GameCanvas.px >= cx && GameCanvas.px <= col2X - 8)
						{
							if (i == 0) cfgDanhQuai = !cfgDanhQuai;
							else if (i == 1) cfgTinhAnh = !cfgTinhAnh;
							else if (i == 2) cfgThuLinh = !cfgThuLinh;
							else if (i == 3) cfgPriorityBoss = !cfgPriorityBoss;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
						if (i < 3 && GameCanvas.px >= col2X && GameCanvas.px <= popupX + popupW - 12)
						{
							if (i == 0) cfgPriorityPlayer = !cfgPriorityPlayer;
							else if (i == 1) cfgDongBang = !cfgDongBang;
							else if (i == 2) cfgHideSkill = !cfgHideSkill;
							SaveAutoSettings();
							GameCanvas.isPointerDown = GameCanvas.isPointerJustRelease = GameCanvas.isPointerClick = false;
							return;
						}
					}
					return;
				}
			}
		}
		if (isPaintEliteShop || isPaintStore || isPaintBox || isPaintGrocery || isPaintGroceryLock || isPaintStack || isPaintStackLock || isPaintNonNam || isPaintNonNu || isPaintAoNam || isPaintAoNu || isPaintGangTayNam || isPaintGangTayNu || isPaintQuanNam || isPaintQuanNu || isPaintGiayNam || isPaintGiayNu || isPaintWeapon || isPaintLien || isPaintNhan || isPaintNgocBoi || isPaintPhu|| isPaintItemDell)
		{
			ScrollResult scrollResult3 = scrMain.updateKey();
			if ((scrollResult3.isFinish || scrollResult3.isDowning) && indexSelect != scrollResult3.selected)
			{
				indexTitle = 1;
				indexSelect = scrollResult3.selected;
				left = (center = null);
				isPaintItemInfo = false;
				if (scrollResult3.isDowning)
				{
					Sound.play(Sound.MBClick, 0.5f);
				}
				updateCommandForUI();
			}
			if (scrollResult3.isFinish && scrollResult3.selected >= 0)
			{
				int sel = scrollResult3.selected;
				if (isPaintBox)
				{
					if (string.IsNullOrEmpty(svTitle) && CheckUiDoubleTap(6, indexMenu, sel))
					{
						indexTitle = 1;
						indexSelect = sel;
						if (indexMenu == 0)
						{
							Item boxItem = getItemFocus(4);
							if (boxItem != null)
							{
								Service.gI().itemBoxToBag(boxItem.indexUI);
								Sound.play(Sound.MBClick, 0.5f);
							}
						}
						else if (indexMenu == 1)
						{
							Item bagItem = getItemFocus(3);
							if (bagItem != null)
							{
								Service.gI().itemBagToBox(bagItem.indexUI);
								Sound.play(Sound.MBClick, 0.5f);
							}
						}
					}
				}
				else if (isPaintItemDell)
				{
					if (CheckUiDoubleTap(7, indexMenu, sel))
					{
						indexTitle = 1;
						indexSelect = sel;
						if (indexMenu == 0)
						{
							if (sel < cfgArrItemDell.Length && cfgArrItemDell[sel] > 0)
							{
								removeItemDellLocal(cfgArrItemDell[sel]);
								Sound.play(Sound.MBClick, 0.5f);
							}
						}
						else if (indexMenu == 1)
						{
							Item bagItem = getItemFocus(3);
							if (bagItem != null && bagItem.template != null)
							{
								addItemDellLocal(bagItem.template.id);
								Sound.play(Sound.MBClick, 0.5f);
							}
						}
					}
				}
				else
				{
					long now = mSystem.currentTimeMillis();
					if (sel == _lastShopTapIndex && indexMenu == _lastShopTapMenu && now - _lastShopTapMs <= DOUBLE_CLICK_WINDOW_MS)
					{
						_lastShopTapIndex = -1;
						_lastShopTapMenu = -1;
						_lastShopTapMs = 0L;
						indexTitle = 1;
						indexSelect = sel;
						if (isPaintNpcShopWithBagTab() && indexMenu == 1)
						{
							Item bagItem = getItemFocus(3);
							if (bagItem != null)
							{
								if (!bagItem.isdontSale())
								{
									Service.gI().saleItem2(bagItem.indexUI, 1);
									Sound.play(Sound.MBClick, 0.5f);
								}
								else
								{
									InfoMe.addInfo("Vật phẩm này không thể bán!", 20, mFont.tahoma_7_yellow);
								}
							}
						}
						else
						{
							int buyTypeUI = getCurrentNpcShopBuyTypeUI();
							if (buyTypeUI >= 0)
							{
								Item shopItem = getItemFocus(buyTypeUI);
								if (shopItem != null)
								{
									Service.gI().buyItem(shopItem.typeUI, shopItem.indexUI, 1);
									Sound.play(Sound.MBClick, 0.5f);
								}
							}
						}
					}
					else
					{
						_lastShopTapIndex = sel;
						_lastShopTapMenu = indexMenu;
						_lastShopTapMs = now;
					}
				}
			}
		}
		else if (isPaintTrade)
		{
			if (indexMenu == 0)
			{
				int tradeGridY = GameCanvas.isPortraitUI() ? (popupY + 55) : (popupY + Hitem + 15);
				indexPointer(popupX + 4, tradeGridY, 3, 4, 1);
				indexPointer(popupX + popupW - 3 - 3 * indexSize, tradeGridY, 3, 4, 2);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult4 = scrMain.updateKey();
				if ((scrollResult4.isFinish || scrollResult4.isDowning) && indexSelect != scrollResult4.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult4.selected;
					if (scrollResult4.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
				if (scrollResult4.isFinish && scrollResult4.selected >= 0 && typeTrade == 0 && CheckUiDoubleTap(8, 1, scrollResult4.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult4.selected;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actTradeSelectItem();
					}
				}
			}
		}
		else if (isPaintUpPearl || isPaintLuyenThach)
		{
			if (indexMenu == 0)
			{
				indexPointer(popupX + 4, popupY + Hitem + 3, 6, 4, 1);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult5 = scrMain.updateKey();
				if ((scrollResult5.isFinish || scrollResult5.isDowning) && indexSelect != scrollResult5.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult5.selected;
					if (scrollResult5.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
				if (scrollResult5.isFinish && scrollResult5.selected >= 0 && CheckUiDoubleTap(9, isPaintUpPearl ? 1 : 2, scrollResult5.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult5.selected;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						if (isPaintUpPearl)
						{
							actUpPearlItems();
						}
						else
						{
							actgetLuyenThachItems();
						}
					}
				}
			}
		}
		else if (isPaintSplit || isPaintTinhluyen || isPaintDichChuyen || isPaintLuyenNgoc)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 74, ystart - indexSize - 3, indexSize, indexSize))
				{
					indexTitle = 1;
					indexSelect = 0;
					Sound.play(Sound.MBClick, 0.5f);
					updateCommandForUI();
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && itemSplit != null && CheckUiDoubleTap(10, 1, 0))
					{
						actSplitMoveOut();
						left = (center = null);
						updateCommandForUI();
					}
				}
				indexPointer(popupX + 4, popupY + 2 * Hitem + 5, 6, 4, 2);
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult6 = scrMain.updateKey();
				if ((scrollResult6.isFinish || scrollResult6.isDowning) && indexSelect != scrollResult6.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult6.selected;
					if (scrollResult6.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
				if (scrollResult6.isFinish && scrollResult6.selected >= 0 && CheckUiDoubleTap(9, isPaintLuyenNgoc ? 5 : (isPaintDichChuyen ? 4 : 3), scrollResult6.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult6.selected;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						if (isPaintLuyenNgoc)
						{
							actSplitItemBag_luyenngoc();
						}
						else if (isPaintDichChuyen)
						{
							actDichChuyenTrangBiLeft();
						}
						else
						{
							actSplitItemBag();
						}
						updateCommandForUI();
					}
				}
			}
		}
		else if (isPaintUpGrade || isPaintConvert || isPaintKhamNgoc)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPortraitUI() && isPaintUpGrade && updateKeyPortraitUpgradeMaterials())
				{
					return;
				}
				doTouchUpgrade();
			}
			else
			{
				if (indexMenu != 1)
				{
					return;
				}
				ScrollResult scrollResult7 = scrMain.updateKey();
				if ((scrollResult7.isFinish || scrollResult7.isDowning) && indexSelect != scrollResult7.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult7.selected;
					if (scrollResult7.isDowning)
					{
						Sound.play(Sound.MBClick, 0.5f);
					}
					updateCommandForUI();
				}
				if (scrollResult7.isFinish && scrollResult7.selected >= 0 && CheckUiDoubleTap(9, isPaintUpGrade ? 6 : (isPaintConvert ? 7 : 8), scrollResult7.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult7.selected;
					if (getItemFocus(3) != null)
					{
						if (isPaintUpGrade)
						{
							if (!AutoUpgrade.isRunning)
							{
								Sound.play(Sound.MBClick, 0.5f);
								actUpgrade_HanhTrang_Manual();
							}
						}
						else if (isPaintConvert)
						{
							Sound.play(Sound.MBClick, 0.5f);
							actConvert_HanhTrang();
						}
						else
						{
							Sound.play(Sound.MBClick, 0.5f);
							act_update_khamngoc();
						}
					}
				}
			}
		}
		else if (isPaintGiaoDo)
		{
			if (indexMenu == 0)
			{
				ScrollResult scrollResult8 = scrMain.updateKey();
				if ((scrollResult8.isFinish || scrollResult8.isDowning) && indexSelect != scrollResult8.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult8.selected;
					left = (center = null);
					isPaintItemInfo = false;
					updateCommandForUI();
				}
				if (scrollResult8.isFinish && scrollResult8.selected >= 0 && CheckUiDoubleTap(12, 0, scrollResult8.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult8.selected;
					if (getItemFocus(48) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						setCMD_act_GiaoDo();
					}
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult9 = scrMain.updateKey();
				if ((scrollResult9.isFinish || scrollResult9.isDowning) && indexSelect != scrollResult9.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult9.selected;
					updateCommandForUI();
				}
				if (scrollResult9.isFinish && scrollResult9.selected >= 0 && CheckUiDoubleTap(12, 1, scrollResult9.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult9.selected;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						act_update_giaodo();
					}
				}
			}
		}
		else if (isPaintAuctionSale)
		{
			if (indexMenu == 0)
			{
				if (GameCanvas.isPointerHoldIn(popupX + 75, popupY + 69, indexSize, indexSize))
				{
					if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
					{
						indexTitle = 1;
						updateCommandForUI();
						if (itemSell != null && CheckUiDoubleTap(11, 0, 0))
						{
							Sound.play(Sound.MBClick, 0.5f);
							doStandToBag();
							updateCommandForUI();
						}
					}
				}
				else if (GameCanvas.isPointerHoldIn(tfText.x, tfText.y, tfText.width, tfText.height) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					indexTitle = 2;
					tfText.isFocus = true;
					right = tfText.cmdClear;
					updateCommandForUI();
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult10 = scrMain.updateKey();
				if ((scrollResult10.isFinish || scrollResult10.isDowning) && indexSelect != scrollResult10.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult10.selected;
					updateCommandForUI();
				}
				if (scrollResult10.isFinish && scrollResult10.selected >= 0 && CheckUiDoubleTap(11, 1, scrollResult10.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult10.selected;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						doBagToStand();
						updateCommandForUI();
					}
				}
			}
		}
		else if (isPaintLuckySpin)
		{
			int num = ((!Main.isPC) ? 36 : 40);
			if (GameCanvas.isPointerHoldIn(xstart, ystart, num * 3, num * 3) && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
			{
				int num2 = (GameCanvas.pxLast - xstart) / num + (GameCanvas.pyLast - ystart) / num * 3;
				indexSelect = num2;
				indexTitle = 1;
				updateCommandForUI();
				doviewCardsInfo();
				if (!AutoLatHinh.bat && num2 >= 0 && num2 < 9 && CheckUiDoubleTap(13, 0, num2))
				{
					Sound.play(Sound.MBClick, 0.5f);
					actionPerform(1506, null);
				}
			}
		}
		else
		{
			if (!isPaintGotNgoc && !isPaintThaoNgoc)
			{
				return;
			}
			if (indexMenu == 0)
			{
				int gnX = GameCanvas.isPortraitUI() ? (popupX + (popupW - indexSize) / 2) : (popupX + 75);
				if (GameCanvas.isPointerHoldIn(gnX, popupY + 69, indexSize, indexSize) && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
				{
					indexTitle = 1;
					updateCommandForUI();
					if (itemSplit != null && CheckUiDoubleTap(10, 9, 0))
					{
						Sound.play(Sound.MBClick, 0.5f);
						actSplitMoveOut();
						left = (center = null);
						updateCommandForUI();
					}
				}
			}
			else if (indexMenu == 1)
			{
				ScrollResult scrollResult11 = scrMain.updateKey();
				if ((scrollResult11.isFinish || scrollResult11.isDowning) && indexSelect != scrollResult11.selected)
				{
					indexTitle = 1;
					indexSelect = scrollResult11.selected;
					updateCommandForUI();
				}
				if (scrollResult11.isFinish && scrollResult11.selected >= 0 && CheckUiDoubleTap(9, isPaintGotNgoc ? 9 : 10, scrollResult11.selected))
				{
					indexTitle = 1;
					indexSelect = scrollResult11.selected;
					if (getItemFocus(3) != null)
					{
						Sound.play(Sound.MBClick, 0.5f);
						actSplitItemBag_gotngoc();
						updateCommandForUI();
					}
				}
			}
		}
	}

	private bool isCanLuyenThach()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < arrItemUpPeal.Length; i++)
		{
			Item item = arrItemUpPeal[i];
			if (item != null)
			{
				if (item.template.id == 455)
				{
					num++;
				}
				else if (item.template.id == 456)
				{
					num2++;
				}
				else if (item.template.type == 26)
				{
					num3++;
					num4 = item.template.id;
				}
			}
		}
		if (num >= 9 || num2 >= 9 || (num4 >= 10 && num >= 3 && num3 == 1) || (num4 >= 11 && num2 >= 3 && num3 == 1))
		{
			return true;
		}
		return false;
	}
}
