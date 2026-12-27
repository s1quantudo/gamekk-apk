using System;
using UnityEngine;

public partial class GameCanvas
{

	public void update()
	{
		try
		{
			debugUpdate.removeAllElements();
			long currentTimeMillis = mSystem.getCurrentTimeMillis();
			if (currentTimeMillis - timeTickEff1 >= 780 && !isEff1)
			{
				timeTickEff1 = currentTimeMillis;
				isEff1 = true;
			}
			else
			{
				isEff1 = false;
			}
			if (currentTimeMillis - timeTickEff2 >= 7800 && !isEff2)
			{
				timeTickEff2 = currentTimeMillis;
				isEff2 = true;
			}
			else
			{
				isEff2 = false;
			}
			if (taskTick > 0)
			{
				taskTick--;
			}
			gameTick++;
			if (gameTick > 10000)
			{
				if (mSystem.getCurrentTimeMillis() - lastTimePress > 20000 && currentScreen == loginScr)
				{
					GameMidlet.instance.exit();
				}
				gameTick = 0;
			}
			debug("A", 0);
			if (currentScreen != null)
			{
				if (currentDialog != null)
				{
					debug("B", 0);
					currentDialog.update();
				}
				else if (menu.showMenu)
				{
					debug("C", 0);
					menu.updateMenu();
					debug("D", 0);
					menu.updateMenuKey();
				}
				debug("E", 0);
				if (!isLoading)
				{
					currentScreen.update();
				}
				debug("F", 0);
				if (!menu.showMenu)
				{
					currentScreen.updateKey();
				}
			}
			debug("Ix", 0);
			Timer.update();
			debug("Hx", 0);
			InfoDlg.update();
			debug("G", 0);
			if (resetToLoginScrz)
			{
				resetToLoginScrz = false;
				doResetToLoginScr();
			}
			debug("Zz", 0);
			if (isConnectFail)
			{
				isConnectFail = false;
				startOK(mResources.SERVER_MAINTENANCE, 8884, null);
			}
		}
		catch (Exception)
		{
		}
	}

	private void doResetToLoginScr()
	{
		selectsvScr.switchToMe();
		try
		{
			TileMap.resetDataImg();
			Char.clearMyChar();
			GameScr.clearGameScr();
			GameScr.resetAllvector();
			endDlg();
			InfoDlg.hide();
			GameScr.loadCamera(true);
			GameScr.cmx = 100;
			loadBG(TileMap.bgID);
			GameScr.vParty.removeAllElements();
			GameScr.vClan.removeAllElements();
			GameScr.vFriend.removeAllElements();
			GameScr.vEnemies.removeAllElements();
			Char.clan = null;
			global::WorldVipBossVisuals.ClearCurrentTab();
			OfflineAutoScr.showPendingLoginNoticeIfAny();
		}
		catch (Exception)
		{
			Out.println("loi doResetToLoginScr tai class GameCanvas");
		}
	}

	public static void showErrorForm(int type, string moreInfo)
	{
		Out.println("SHOW ERROR FORM  " + moreInfo);
	}

	public void updateBallEffect()
	{
		if (isBallEffect)
		{
			timeBallEffect--;
			if (timeBallEffect < 0)
			{
				isBallEffect = false;
			}
		}
	}

	public static void updateBG()
	{
		if (lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1 || imgCloud == null)
		{
			return;
		}
		for (int i = 0; i < cloudX.Length; i++)
		{
			if (gameTick % (i + 2 << 3) == 0)
			{
				cloudX[i]++;
				if (cloudX[i] > GameScr.gW + (mGraphics.getImageWidth(imgCloud) >> 1))
				{
					cloudX[i] = -(mGraphics.getImageWidth(imgCloud) >> 1);
				}
			}
		}
	}

	public static bool isPointerInRoll(int x, int y, int w, int h, Scroll scroll)
	{
		int num = px + scroll.cmx;
		int num2 = scroll.cmy + py;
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

	public static void paintBGGameScr(mGraphics g)
	{   
		if (isBallEffect)
		{
			if (gameTick % 10 > 7)
			{
				g.setColor(16777215);
			}
			else
			{
				g.setColor(0);
			}
			g.fillRect(0, 0, GameScr.gW, GameScr.gH);
		}
		else if (paintBG && !lowGraphic && MapBackgroundDirect.TryPaint(g, (currentScreen == GameScr.instance) ? (int)TileMap.mapID : -1, typeBg, GameScr.cmx, GameScr.cmy, (GameScr.gW > 0) ? GameScr.gW : w, (GameScr.gH > 0) ? GameScr.gH : h, GameScr.isNightMode))
		{
		}
		else if (paintBG && !lowGraphic && imgBG != null)
		{
			g.setColor(skyColor);
			g.fillRect(0, 0, GameScr.gW, (typeBg == 2) ? GameScr.gH : gsskyHeight);
			if (typeBg >= 0 && typeBg <= 1)
			{
				if (imgBG[0] != null)
				{
					for (int i = -((GameScr.cmx >> 1) % 24); i < GameScr.gW; i += 24)
					{
						g.drawImage(imgBG[0], i, gsgreenField1Y, 0);
					}
				}
				if (imgBG[1] != null)
				{
					for (int j = -((GameScr.cmx >> 2) % 24); j < GameScr.gW; j += 24)
					{
						g.drawImage(imgBG[1], j, gsgreenField2Y, 0);
					}
				}
				if (imgBG[3] != null)
				{
					for (int k = -((GameScr.cmx >> 4) % 64); k < GameScr.gW; k += 64)
					{
						g.drawImage(imgBG[3], k, gsmountainY, 0);
					}
				}
				if (imgSun != null)
				{
					g.drawImage(imgSun, sunX, sunY, 3);
				}
				if (imgCloud != null)
				{
					for (int l = 0; l < 2; l++)
					{
						g.drawImage(imgCloud, cloudX[l], cloudY[l], 3);
					}
				}
				if (imgBG[2] != null)
				{
					for (int m = -((GameScr.cmx >> 3) % 192); m < GameScr.gW; m += 192)
					{
						g.drawImage(imgBG[2], m, gshouseY, 0);
					}
				}
			}
			else if (typeBg >= 2 && typeBg <= 6)
			{
				if (imgSun != null)
				{
					g.drawImage(imgSun, sunX, sunY, 3);
				}
				if (imgCloud != null)
				{
					for (int n = 0; n < cloudX.Length; n++)
					{
						g.drawImage(imgCloud, cloudX[n], cloudY[n], 3);
					}
				}
				if (typeBg == 2)
				{
					return;
				}
				if (imgBG[3] != null)
				{
					for (int num = -((GameScr.cmx >> bgSpeed[3]) % imgBGWidth[3]); num < GameScr.gW; num += imgBGWidth[3])
					{
						g.drawImage(imgBG[3], num, gsmountainY, 0);
					}
				}
				if (imgBG[2] != null)
				{
					for (int num2 = -((GameScr.cmx >> bgSpeed[2]) % imgBGWidth[2]); num2 < GameScr.gW; num2 += imgBGWidth[2])
					{
						g.drawImage(imgBG[2], num2, gshouseY, 0);
					}
				}
				if (imgBG[1] != null)
				{
					for (int num3 = -((GameScr.cmx >> bgSpeed[1]) % imgBGWidth[1]); num3 < GameScr.gW; num3 += imgBGWidth[1])
					{
						g.drawImage(imgBG[1], num3, bgLayer1y, 0);
					}
				}
				if (imgBG[0] != null)
				{
					for (int num4 = -((GameScr.cmx >> bgSpeed[0]) % imgBGWidth[0]); num4 < GameScr.gW; num4 += imgBGWidth[0])
					{
						g.drawImage(imgBG[0], num4, bgLayer0y, 0);
					}
				}
			}
			else
			{
				if (typeBg < 7 || typeBg > 16)
				{
					return;
				}
				g.setColor(skyColor);
				g.fillRect(0, 0, GameScr.gW, GameScr.gH);
				if (typeBg != 8 && imgBG[3] != null)
				{
					for (int num5 = -((GameScr.cmx >> bgSpeed[3]) % imgBGWidth[3]); num5 < GameScr.gW; num5 += imgBGWidth[3])
					{
						if (typeBg == 11 || typeBg == 12)
						{
							g.drawImage(imgBG[3], num5, GameScr.gH - mGraphics.getImageHeight(imgBG[3]), 0);
						}
						else
						{
							g.drawImage(imgBG[3], num5, gsmountainY, 0);
						}
					}
				}
				if (typeBg != 8 && typeBg != 11 && typeBg != 12 && imgBG[2] != null)
				{
					if (TileMap.mapID == 45)
					{
						g.drawImage(imgBG[2], GameScr.gW, gshouseY, 0);
					}
					else
					{
						for (int num6 = -((GameScr.cmx >> bgSpeed[2]) % imgBGWidth[2]); num6 < GameScr.gW; num6 += imgBGWidth[2])
						{
							if (typeBg == 14)
							{
								g.drawImage(imgBG[2], num6, gshouseY + 12, 0);
							}
							else
							{
								g.drawImage(imgBG[2], num6, gshouseY, 0);
							}
						}
					}
				}
				if (typeBg != 11 && typeBg != 12 && imgBG[1] != null && TileMap.mapID != 52)
				{
					for (int num7 = -((GameScr.cmx >> bgSpeed[1]) % imgBGWidth[1]); num7 < GameScr.gW; num7 += imgBGWidth[1])
					{
						g.drawImage(imgBG[1], num7, bgLayer1y, 0);
					}
				}
				if (TileMap.mapID == 45 || TileMap.mapID == 55)
				{
					g.setColor(1114112);
					g.fillRect(0, bgLayer0y + 20, GameScr.gW, GameScr.gH);
				}
				if (imgBG[0] != null)
				{
					for (int num8 = -((GameScr.cmx >> bgSpeed[0]) % imgBGWidth[0]); num8 < GameScr.gW; num8 += imgBGWidth[0])
					{
						g.drawImage(imgBG[0], num8, bgLayer0y, 0);
					}
				}
				if (imgCloud == null)
				{
					return;
				}
				if (typeBg == 13 || typeBg == 15)
				{
					for (int num9 = 0; num9 < 2; num9++)
					{
						g.drawImage(imgCloud, cloudX[num9], cloudY[num9] - 130, 3);
					}
				}
				else
				{
					for (int num10 = 0; num10 < 2; num10++)
					{
						g.drawImage(imgCloud, cloudX[num10], cloudY[num10], 3);
					}
				}
			}
		}
		else
		{
			g.setColor(skyColor);
			g.fillRect(0, 0, GameScr.gW, GameScr.gH);
		}
	}

	public static void resetBg()
	{
	}

	public static void loadBG(int typeBG)
	{   
		if (GameScr.isNightMode)
		{
			typeBG = 2;
		}
		if (typeBG < 0)
		{
			typeBG = 0;
		}
		if (saveIDBg == typeBG)
		{
			return;
		}
		saveIDBg = typeBG;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		typeBg = typeBG;
		switch (typeBG)
		{
		case 2:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 3:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 4:
			num = 9;
			num2 = 6;
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 5:
			bgSpeed = new int[4] { 1, 1, 1, 1 };
			break;
		case 6:
			num = 12;
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 12:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 11:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 10:
			bgSpeed = new int[4] { 1, 1, 1, 1 };
			break;
		case 9:
			num = 16;
			num2 = 10;
			num3 = 6;
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 8:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 7:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 13:
			num = 60;
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 14:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 15:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		case 16:
			bgSpeed = new int[4] { 1, 2, 3, 4 };
			break;
		}
		skyColor = StaticObj.SKYCOLOR[typeBg];
		try
		{
			// Legacy layered map BGs (/bg/bg*, /bg/cl*, /bg/sun*) were pruned from base packs
			// and replaced by unified HD backgrounds in custom-assets.gkkpak (MapBackgroundDirect).
			imgBG = null;
			imgBGWidth = null;
			imgCloud = null;
			imgSun = null;
			if (typeBg == 12)
			{
				imgCloud1 = loadImage("/bg/may0");
				imgCloud2 = loadImage("/bg/may1");
				imgfog = loadImage("/bg/cloud0");
				imgfog1 = loadImage("/bg/cloud1");
				imgfog2 = loadImage("/bg/cloud2");
			}
			else
			{
				imgCloud1 = null;
				imgCloud2 = null;
				imgfog = null;
				imgfog1 = null;
				imgfog2 = null;
			}
		}
		catch (Exception)
		{
			Out.println("BG ERR >>>>>>>>>>>>>>>>>>>>>.");
		}
		paintBG = (!lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1);
		gsskyHeight = GameScr.gH;
		gsgreenField1Y = GameScr.gH;
		gsgreenField2Y = GameScr.gH;
		gshouseY = GameScr.gH;
		gsmountainY = GameScr.gH;
		sunX = 3 * GameScr.gW / 4;
		sunY = gsskyHeight / 3;
		cloudX = new int[2];
		cloudY = new int[2];
		cloudX[0] = GameScr.gW / 3;
		cloudY[0] = gsskyHeight / 2 - 8;
		cloudX[1] = 2 * GameScr.gW / 3;
		cloudY[1] = gsskyHeight / 2 + 8;
	}
}
