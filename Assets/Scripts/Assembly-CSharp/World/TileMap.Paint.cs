using Functions.Auto;
using System;
using System.IO;
using System.Threading;
using UnityEngine;

public partial class TileMap
{

	public static void paintTilemap(mGraphics g)
	{   
		  if (GameCanvas.lowGraphic)
        {
            return;
        }
		try
		{
			for (int i = GameScr.gssx; i < GameScr.gssxe; i++)
			{
				for (int j = GameScr.gssy; j < GameScr.gssye; j++)
				{
					int num = maps[j * tmw + i] - 1;
					if ((tileTypeAt(i, j) & T_OUTSIDE) == T_OUTSIDE)
					{
						continue;
					}
					if (tileID == 4 && (tileTypeAt(i, j) & T_WATERFLOW) == T_WATERFLOW)
					{
						int num2 = j - 1;
						num = maps[num2 * tmw + i] - 1;
						if (num == 15)
						{
							num = 17;
							g.drawImage(imgTileMap[num], i * size, j * size, 0);
							continue;
						}
						if (num == 5)
						{
							num = 7;
							g.drawImage(imgTileMap[num], i * size, j * size, 0);
							continue;
						}
						if (num == 18 || num == 22 || num == 15)
						{
							num = 17;
							g.drawImage(imgTileMap[num], i * size, j * size, 0);
							continue;
						}
						if (num == 44 || num == 52 || num == 51)
						{
							num = 56;
							g.drawImage(imgTileMap[num], i * size, j * size, 0);
							continue;
						}
						if (num == 24 || num == 23 || num == 20 || num == 21 || num == 19 || num == 12 || num == 13)
						{
							continue;
						}
						if (num != -1)
						{
							g.drawImage(imgTileMap[num], i * size, j * size, 0);
						}
						else if (num == -1)
						{
							continue;
						}
					}
					if (tileID == 1)
					{
						if ((tileTypeAt(i, j) & T_WATERFALL) == T_WATERFALL)
						{
							g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
							continue;
						}
						if ((tileTypeAt(i, j) & T_WATERFLOW) == T_WATERFLOW || (tileTypeAt(i, j) & T_UNDERWATER) == T_UNDERWATER)
						{
							if ((tileTypeAt(i, j - 1) & T_WATERFALL) == T_WATERFALL)
							{
								g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
								continue;
							}
							if ((tileTypeAt(i, j - 1) & T_SOLIDGROUND) == T_SOLIDGROUND)
							{
								g.drawImage(imgTileMap[21], i * size, j * size, 0);
								continue;
							}
						}
					}
					if (tileID == 2)
					{
						if ((tileTypeAt(i, j) & T_WATERFALL) == T_WATERFALL)
						{
							g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 8 >> 1), 24, 24, 0, i * size, j * size, 0);
							continue;
						}
						switch (num)
						{
						case 17:
							g.drawRegion(imgTopWaterfall, 0, 24 * (GameCanvas.gameTick % 8 >> 1), 24, 24, 0, i * size, j * size, 0);
							continue;
						case 133:
							g.drawImage(imgTileMap[132], i * size, j * size, 0);
							continue;
						}
						if ((tileTypeAt(i, j) & T_WATERFLOW) == T_WATERFLOW || (tileTypeAt(i, j) & T_UNDERWATER) == T_UNDERWATER)
						{
							if ((tileTypeAt(i, j - 1) & T_WATERFALL) == T_WATERFALL)
							{
								g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
								continue;
							}
							if ((tileTypeAt(i, j - 1) & T_SOLIDGROUND) == T_SOLIDGROUND)
							{
								int num3 = tileAt(i, j - 1);
								if (num3 == 55)
								{
									num3 = 54;
								}
								else if (num3 != 19 && num3 != 35)
								{
									num3 = ((num3 >= 40) ? 110 : 21);
								}
								else
								{
									num3 = tileAt(i, j - 2);
									if (num3 == 55)
									{
										num3 = 54;
									}
									else if (num3 < 40)
									{
										num3 = 21;
									}
								}
								g.drawImage(imgTileMap[num3], i * size, j * size, 0);
								continue;
							}
						}
					}
					if (tileID == 3)
					{
						if ((tileTypeAt(i, j) & T_WATERFALL) == T_WATERFALL)
						{
							g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 8 >> 1), 24, 24, 0, i * size, j * size, 0);
							continue;
						}
						if (num == 23)
						{
							g.drawRegion(imgTopWaterfall, 0, 24 * (GameCanvas.gameTick % 8 >> 1), 24, 24, 0, i * size, j * size, 0);
							continue;
						}
						if ((tileTypeAt(i, j) & T_WATERFLOW) == T_WATERFLOW || (tileTypeAt(i, j) & T_UNDERWATER) == T_UNDERWATER)
						{
							if ((tileTypeAt(i, j - 1) & T_WATERFALL) == T_WATERFALL)
							{
								g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
								continue;
							}
							if ((tileTypeAt(i, j - 1) & T_SOLIDGROUND) == T_SOLIDGROUND)
							{
								int num3 = tileAt(i, j - 1);
								if (num3 == 25)
								{
									num3 = tileAt(i, j - 2);
								}
								if (num3 == 45)
								{
									num3 = 44;
								}
								num3--;
								g.drawImage(imgTileMap[num3], i * size, j * size, 0);
								continue;
							}
						}
					}
					if ((tileTypeAt(i, j) & T_TREE) == T_TREE)
					{
						bx = i * size - GameScr.cmx;
						dbx = bx - GameScr.gW2;
						dfx = (size - 2) * dbx / size;
						fx = dfx + GameScr.gW2;
						g.drawImage(imgTileMap[num], fx + GameScr.cmx, j * size, 0);
					}
					else if ((tileTypeAt(i, j) & T_DOWN1PIXEL) == T_DOWN1PIXEL)
					{
						if (num != -1)
						{
							g.drawImage(imgTileMap[num], i * size, j * size, 0);
							g.drawImage(imgTileMap[num], i * size, j * size + 1, 0);
						}
					}
					else if (num != -1)
					{
						g.drawImage(imgTileMap[num], i * size, j * size, 0);
					}
				}
			}
			if (mapID == 6 && Screen.width > pxw && mGraphics.zoomLevel != 3)
			{
				g.setColor(0);
				g.fillRect(GameScr.cmx, 0, 80, pxh);
				g.setColor(0);
				g.fillRect(pxw - 24, 0, 50, pxh);
			}
		}
		catch (IOException)
		{
		}
	}

	public static void paintMiniMap(mGraphics g)
	{
		if (GameCanvas.isPortraitUI() && GameScr.instance != null
			&& (GameScr.instance.isPaintPopup() || GameCanvas.menu.showMenu || GameCanvas.currentDialog != null || ChatTextField.gI().isShow || FeaturePanel.isShow))
		{
			return;
		}
		Res.resetTrans(g);
		g.translate(posMiniMapX + 1, posMiniMapY + 2);
		int num = Char.getMyChar().cx / 12;
		int num2 = Char.getMyChar().cy / 12;
		g.setColor(0);
		g.fillRect(-2, -2, wMiniMap + 2, hMiniMap);
		g.setClip(-2, -2, wMiniMap + 4, hMiniMap + 4);
		for (int i = 0; i < 2; i++)
		{
			g.setColor(colorMini[i]);
			g.drawRect(i - 2, i - 2, wMiniMap + 2 - i * 2, hMiniMap - i * 2);
		}
		g.setClip(0, 0, wMiniMap - 2, hMiniMap - 3);
		if (mGraphics.getImageWidth(imgMiniMap) > wMiniMap || mGraphics.getImageHeight(imgMiniMap) > hMiniMap)
		{
			g.translate(-cmxMini, -cmyMini);
		}
		if (imgMiniMap != null)
		{
			g.drawImage(imgMiniMap, 0, 0, 0);
		}
		g.setColor(16777215);
		g.fillRect(num - 2, num2 - 2, 5, 5);
		g.setColor(16711680);
		g.fillRect(num - 1, num2 - 1, 3, 3);
		for (int j = 0; j < GameScr.vParty.size(); j++)
		{
			Party party = (Party)GameScr.vParty.elementAt(j);
			if (party.c != null && party.c != Char.getMyChar())
			{
				int num3 = party.c.cx / 12;
				int num4 = party.c.cy / 12;
				if (num3 < cmxMini)
				{
					num3 = cmxMini;
				}
				if (num4 < cmyMini)
				{
					num4 = cmyMini;
				}
				if (num3 > cmxMini + wMiniMap)
				{
					num3 = cmxMini + wMiniMap;
				}
				if (num4 > cmyMini + hMiniMap)
				{
					num4 = cmyMini + hMiniMap;
				}
				if (GameCanvas.gameTick % 10 < 8)
				{
					g.setColor(16777215);
					g.fillRect(num3 - 2, num4 - 2, 5, 5);
					g.setColor(65280);
					g.fillRect(num3 - 1, num4 - 1, 3, 3);
				}
			}
		}
		Res.resetTrans(g);
		if (GameCanvas.isPortraitUI())
		{
			g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
			g.drawRoundRect(posMiniMapX, posMiniMapY, wMiniMap, hMiniMap, 6, 6);
			int clockBgY = posMiniMapY + hMiniMap - 10;
			g.setColor(0x000000, 0.58f);
			g.fillRect(posMiniMapX + 1, clockBgY, wMiniMap - 2, 9);
			int clockX = posMiniMapX + wMiniMap / 2;
			mFont.tahoma_7_yellow.drawString2(g, System.DateTime.Now.ToString("HH:mm:ss"), clockX, clockBgY - 1, mFont.CENTER, mFont.tahoma_7_grey, 5.4f);
		}
		else if (GameCanvas.isTouch)
		{
			g.drawImage(GameScr.imgMapBorder, posMiniMapX - 1, posMiniMapY, 0);
			int borderH = (GameScr.imgMapBorder != null) ? mGraphics.getImageHeight(GameScr.imgMapBorder) : 0;
			int clockX = posMiniMapX - 1;
			int clockY = posMiniMapY + borderH + 1;
			mFont.tahoma_7_yellow.drawString2(g, System.DateTime.Now.ToString("HH:mm:ss"), clockX, clockY, 0, mFont.tahoma_7_grey, 6.2f);
		}
	}

	public static void paintOutTilemap(mGraphics g)
	{
		if (GameCanvas.lowGraphic || Main.isIpod || mGraphics.zoomLevel == 1)
		{
			return;
		}
		for (int i = GameScr.gssx; i < GameScr.gssxe; i++)
		{
			for (int j = GameScr.gssy; j < GameScr.gssye; j++)
			{
				Image image = null;
				image = ((tileID != 4) ? imgWaterflow : imgflowRiver);
				if ((tileTypeAt(i, j) & T_WATERFLOW) == T_WATERFLOW)
				{
					g.drawRegion(image, 0, (GameCanvas.gameTick % 8 >> 2) * 24, 24, 24, 0, i * size, j * size, 0);
				}
				if ((tileTypeAt(i, j) & T_OUTSIDE) == T_OUTSIDE)
				{
					g.drawImage(imgTileMap[maps[j * tmw + i] - 1], i * size, j * size, 0);
				}
			}
		}
		if (!GameCanvas.isTouch || !GameCanvas.isTouchControl || GameScr.gssye < tmh - 2)
		{
			return;
		}
		for (int k = GameScr.gssx; k < GameScr.gssxe; k++)
		{
			int num = tmh - 2;
			int num2 = maps[num * tmw + k] - 1;
			if ((tileTypeAt(k, num) & T_WATERFALL) == T_WATERFALL)
			{
				for (int l = 1; l <= 4; l++)
				{
					g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, k * size, (num + l) * size, 0);
				}
				continue;
			}
			if (mapID == 64)
			{
				defaultSolidTile = 115;
			}
			if ((tileTypeAt(k, num) & T_TOP) == T_TOP || (tileTypeAt(k, num) & T_WATERFLOW) == T_WATERFLOW)
			{
				num2 = defaultSolidTile;
			}
			if (num2 >= 0)
			{
				for (int m = 1; m <= 4; m++)
				{
					g.drawImage(imgTileMap[num2], k * size, (num + m) * size, 0);
				}
			}
		}
	}

	public static int tileAt(int x, int y)
	{
		try
		{
			return maps[y * tmw + x];
		}
		catch (Exception)
		{
			return 1000;
		}
	}

	public static int tileTypeAt(int x, int y)
	{
		try
		{
			return types[y * tmw + x];
		}
		catch (Exception)
		{
			return 1000;
		}
	}

	public static int tileTypeAtPixel(int px, int py)
	{
		try
		{
			return types[py / size * tmw + px / size];
		}
		catch (Exception)
		{
			return 1000;
		}
	}

	public static bool tileTypeAt(int px, int py, int t)
	{
		try
		{
			return (types[py / size * tmw + px / size] & t) == t;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void setTileTypeAtPixel(int px, int py, int t)
	{
		types[py / size * tmw + px / size] |= t;
	}

	public static void setTileTypeAt(int x, int y, int t)
	{
		types[y * tmw + x] = t;
	}

	public static void killTileTypeAt(int px, int py, int t)
	{
		types[py / size * tmw + px / size] &= ~t;
	}

	public static int tileYofPixel(int py)
	{
		return py / size * size;
	}

	public static int tileXofPixel(int px)
	{
		return px / size * size;
	}

	public static void loadMapFromResource(short mapID)
	{
		DataInputStream resourceAsStream = DataInputStream.getResourceAsStream(Main.res + "/map/" + TileMap.mapID);
		tmw = (ushort)resourceAsStream.read();
		tmh = (ushort)resourceAsStream.read();
		maps = new char[resourceAsStream.available()];
		for (int i = 0; i < tmw * tmh; i++)
		{
			maps[i] = (char)resourceAsStream.read();
		}
		types = new int[maps.Length];
	}

	public static void loadTileMapArr()
	{
		Image image = GameCanvas.loadImage("/black");
		blackAr = image.texture.GetPixels(0, 0, miniSize * mGraphics.zoomLevel, miniSize * mGraphics.zoomLevel);
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public static void loadMusicBackground()
	{
		if (oldMapID != mapID)
		{
			Sound.stopAllBg();
			switch (mapID)
			{
			case 1:
				Sound.play(Sound.MHirosaki, 0.8f);
				break;
			case 27:
				Sound.play(Sound.MHaruna, 0.8f);
				break;
			case 72:
				Sound.play(Sound.MOokaza, 0.8f);
				break;
			case 10:
				Sound.play(Sound.MKojin, 0.8f);
				break;
			case 17:
				Sound.play(Sound.MSanzu, 0.8f);
				break;
			case 22:
				Sound.play(Sound.MTone, 0.8f);
				break;
			case 32:
				Sound.play(Sound.MChai, 0.8f);
				break;
			case 38:
				Sound.play(Sound.MChakumi, 0.8f);
				break;
			case 43:
				Sound.play(Sound.MEchigo, 0.8f);
				break;
			case 48:
				Sound.play(Sound.MOshin, 0.8f);
				break;
			}
		}
	}

	public static void updateMusic()
	{
		if (GameCanvas.gameTick % 700 == 0 && !GameCanvas.lowGraphic && !Main.isIpod && mGraphics.zoomLevel != 1)
		{
			if (mapID == 0 || mapID <= 4 || (mapID >= 16 && mapID <= 18) || (mapID >= 24 && mapID <= 27) || mapID == 22 || mapID == 33 || mapID == 34 || mapID == 38 || mapID == 57 || mapID == 58 || mapID == 60 || mapID == 68 || (mapID >= 70 && mapID <= 75) || mapID == 81)
			{
				Sound.play(Sound.MChimKeu, 0.4f);
			}
			else if ((mapID >= 39 && mapID <= 44) || (mapID >= 46 && mapID <= 48) || mapID == 56 || (mapID >= 62 && mapID <= 65))
			{
				Sound.play(Sound.MGiotuyet, 0.4f);
			}
			else if (mapID == 29 || mapID == 35)
			{
				Sound.play(Sound.MHangdong, 0.4f);
			}
			else if (mapID == 50 || mapID == 51 || mapID == 52)
			{
				Sound.play(Sound.MDeKeu, 0.4f);
			}
			else if (mapID == 64)
			{
				if (Res.random(0, 8) % 2 == 0)
				{
					Sound.play(Sound.MDeKeu, 0.4f);
				}
				else
				{
					Sound.play(Sound.MHangdong, 0.4f);
				}
			}
		}
		if (getPosVsMainChar() && !isStopping)
		{
			volume += 0.01f;
			if (volume >= 0.1f)
			{
				volume = 0.1f;
			}
			if (!Sound.isPlayingSoundBG(Sound.MNuocChay))
			{
				Sound.playSoundBGLoop(Sound.MNuocChay, volume);
			}
			Sound.SoundBGLoop.GetComponent<AudioSource>().volume = volume;
		}
		else
		{
			Sound.SoundBGLoop.GetComponent<AudioSource>().volume -= 0.01f;
			isStopping = true;
			if (Sound.SoundBGLoop.GetComponent<AudioSource>().volume <= 0f)
			{
				Sound.SoundBGLoop.GetComponent<AudioSource>().volume = 0f;
				Sound.sTopSoundBG(Sound.MNuocChay);
				isStopping = false;
				volume = 0f;
			}
		}
	}

    public static void LockMap(int milisSeconds = 10000)
    {
        isLockMap = true;
        lock (objLockMap)
        {
            try
            {
                Monitor.Wait(objLockMap, milisSeconds);
            }
            catch (ThreadInterruptedException)
            {
            }
        }
    }

    public static void HuyLockMap()
    {
        if (isLockMap)
        {
            isLockMap = false;
            lock (objLockMap)
            {
                Monitor.PulseAll(objLockMap);
            }
        }
    }
    public static int collisionY(int x, int y)
    {
        // if (!(y % 24 != 0 && tileTypeAt(x, y, TileMap.T_TOP) && tileTypeAt(x, y,
        // TileMap.T_SOLIDGROUND))) {
        y = (y / 24 * 24);
        while (y < TileMap.pxh)
        {
            if (tileTypeAt(x, y, TileMap.T_TOP) || tileTypeAt(x, y, TileMap.T_BRIDGE)
                    || tileTypeAt(x, y, TileMap.T_WATERFLOW))
            {
                return y;
            }
            y += 24;
        }
        // }
        return (TileMap.pxh - 1);
    }
    public static int pMove(int n, int n2)
    {
        if (((uint)tileTypeAtPixel(n, n2 - 16) & 0x4002u) != 0)
        {
            n2 = tileXofPixel(n2);
            for (int i = 24; i < 240; i += 24)
            {
                int num = tileTypeAtPixel(n, n2 - i);
                if (n2 - i > 0 && (num & 0x4002) == 0)
                {
                    return n2 - i + 24;
                }
            }
            for (int j = 24; j < 120; j += 24)
            {
                int num2 = tileTypeAtPixel(n, n2 + j);
                if (n2 + j < pxh && (num2 & 0x4002) == 0)
                {
                    return n2 + j;
                }
            }
        }
        return n2;
    }

    public static bool isTruong(int paramInt)
    {
        if (paramInt != 1 && paramInt != 27)
        {
            return paramInt == 72;
        }
        return true;
    }

    public static bool isLang(int paramInt)
    {
        if (paramInt != 10 && paramInt != 17 && paramInt != 22 && paramInt != 32 && paramInt != 38 && paramInt != 43 && paramInt != 48)
        {
            return paramInt == 138;
        }
        return true;
    }

    public static void FixMove(int n, int n2)
    {
        int cx = Char.getMyChar().cx;
        int num = Math.abs(n - cx) / 50;
        cx = Char.getMyChar().cy;
        int num2 = Math.abs(n2 - cx) / 10;
        cx = Char.getMyChar().cx;
        int num3 = Char.getMyChar().cy;
        if (num2 < 3)
        {
            num3 = n2 - 60;
            Service.gI().charMove(Char.getMyChar().cx, num3);
            num2 = 3;
        }
        for (int i = 0; i < num; i++)
        {
            cx = ((n > Char.getMyChar().cx) ? (cx + 50) : (cx - 50));
            Service.gI().charMove(cx, num3);
        }
        Service.gI().charMove(n, num3);
        for (int j = 0; j < num2; j++)
        {
            num3 = ((n2 > Char.getMyChar().cy) ? (num3 + 10) : (num3 - 10));
            Service.gI().charMove(n, num3);
        }
        Service.gI().charMove(n, n2);
        Char.getMyChar().timelastSendmove = mSystem.currentTimeMillis();
        Char myChar = Char.getMyChar();
        Char.getMyChar().cxSend = n;
        myChar.cx = n;
        Char myChar2 = Char.getMyChar();
        Char.getMyChar().cySend = n2;
        myChar2.cy = n2;
    }

    public static void NextMap(int paramInt)
    {
        Waypoint waypoint = (Waypoint)vGo.elementAt(paramInt);
        int num = waypoint.minX;
        int num2 = waypoint.minY;
        if (waypoint.minY != 0 && waypoint.maxY < pxh - 24)
        {
            if (waypoint.maxX <= pxw / 2)
            {
                num = waypoint.maxX + 12;
                num2 = waypoint.maxY;
            }
            else if (waypoint.minX >= pxh / 2)
            {
                num = waypoint.minX - 12;
                num2 = waypoint.maxY;
            }
        }
        else if (waypoint.maxY <= pxh / 2)
        {
            num = (waypoint.maxX + waypoint.minX) / 2;
            num2 = waypoint.maxY + 24;
        }
        else if (waypoint.minY >= pxh / 2)
        {
            num = (waypoint.maxX + waypoint.minX) / 2 + 24;
            num2 = waypoint.maxY - 48;
        }
        if (pxw / 3 >= 1200 && Math.abs(Char.getMyChar().cx - num) > pxw / 3)
        {
            int num3 = pxw / 3;
            int num4 = pxw / 3 + pxw / 3;
            if (Char.getMyChar().cx > num)
            {
                if (Math.abs(Char.getMyChar().cx - num) > num4)
                {
                    Char.Move(num4, YDirtNeMob(num4, num2));
                    Cool();
                }
                if (Math.abs(Char.getMyChar().cx - num) > num3)
                {
                    Char.Move(num3, YDirtNeMob(num3, num2));
                    Cool();
                }
            }
            else
            {
                if (Math.abs(Char.getMyChar().cx - num) > num4)
                {
                    Char.Move(num3, YDirtNeMob(num3, num2));
                    Cool();
                }
                if (Math.abs(Char.getMyChar().cx - num) > num3)
                {
                    Char.Move(num4, YDirtNeMob(num4, num2));
                    Cool();
                }
            }
        }
        else if (pxw / 2 >= 1200 && Math.abs(Char.getMyChar().cx - num) > pxw / 2)
        {
            int num5 = pxw / 2;
            Char.Move(num5 + 35, YDirtNeMob(num5, num2));
            Cool();
        }
        if (mapID == 114 || mapID == 115 || mapID == 116)
        {
            FixMove(num, num2);
        }
        else if (mapID == 23)
        {
            Char.Move(num - 12, num2);
        }
        else if (mapID == 6)
        {
            if (paramInt == 1 || paramInt == 0)
            {
                Char.Move(num - 12, num2);
            }
            else
            {
                Char.Move(num, num2);
            }
        }
        else
        {
            Char.Move(num, num2);
        }
        Handle.Sleep(200);
        Service.gI().requestChangeMap();
    }

    public static bool IsNotChangeMapByItem(int mId)
    {
        return mId == 0 || mId == 56 || mId == 73 || mId == 111 || mId == 129 || mId == 149 || mId == 160 || (mId >= 117 && mId <= 124);
    }

    private static int GetKhaDiMenuIndex(int targetMapId)
    {
        for (int i = 0; i < KHA_DI_MAPS.Length; i++)
        {
            if (KHA_DI_MAPS[i] == targetMapId)
            {
                return i;
            }
        }
        return -1;
    }

    public static bool GoMap(int mapGo)
    {
        short num = mapID;
        MapMod = mapGo;
        if (num == mapGo)
        {
            return true;
        }
        Char me = Char.getMyChar();
        int idx37 = Char.FindValidBagItemIndex(37);
        bool canUseVHKDL = me != null && me.isHuman && me.cHP > 0 && me.statusMe != 14 && me.statusMe != 5 && !IsNotChangeMapByItem(num) && idx37 >= 0;
        if (canUseVHKDL)
        {
            int directMenu = GetKhaDiMenuIndex(mapGo);
            if (directMenu >= 0)
            {
                IsDangGoMap = true;
                try
                {
                    Service.gI().useItemChangeMap(idx37, directMenu);
                    if (mapID != mapGo)
                    {
                        LockMap(3000);
                    }
                }
                finally
                {
                    IsDangGoMap = false;
                }
                return mapID == mapGo;
            }
        }
        bool inGraph = num >= 0 && num < at2Short.Length && at2Short[num] != null && at2Short[num].Length != 0;
        MyVector myVector;
        if ((inGraph || canUseVHKDL) && mapGo >= 0 && mapGo < at2Short.Length)
        {
            TaskOrder taskOrder = Char.FindTask(0);
            bool[] usedKhaDi = new bool[atBool.Length];
            for (int i = 0; i < atBool.Length; i++)
            {
                atBool[i] = true;
                atInt[i] = -1;
                atShort[i] = -1;
                usedKhaDi[i] = false;
            }
            if (inGraph)
            {
                atInt[num] = 0;
            }
            if (canUseVHKDL)
            {
                for (int k = 0; k < KHA_DI_MAPS.Length; k++)
                {
                    short hub = KHA_DI_MAPS[k];
                    if (hub != num && hub >= 0 && hub < atBool.Length)
                    {
                        atInt[hub] = 1;
                        atShort[hub] = num;
                        usedKhaDi[hub] = true;
                    }
                }
            }
            while (true)
            {
                if (atBool[mapGo])
                {
                    int num2 = -1;
                    short num3 = -1;
                    for (int j = 0; j < at2Short.Length; j++)
                    {
                        if (atBool[j] && atInt[j] != -1 && (atInt[j] < num2 || num2 == -1))
                        {
                            num2 = atInt[j];
                            num3 = (short)j;
                        }
                    }
                    if (num3 == -1)
                    {
                        myVector = null;
                        break;
                    }
                    atBool[num3] = false;
                    bool flag = isTruong(num3);
                    short[] array = at2Short[num3];
                    foreach (short num4 in array)
                    {
                        if (!atBool[num4])
                        {
                            continue;
                        }
                        bool flag2;
                        if (Char.getMyChar().isHuman)
                        {
                            int ctaskId = Char.getMyChar().ctaskId;
                            if ((num4 == 1 || num4 == 27 || num4 == 72) && ctaskId < 6)
                            {
                                flag2 = false;
                            }
                            else if ((num4 == 10 || num4 == 32 || num4 == 48) && ctaskId < 17)
                            {
                                flag2 = false;
                            }
                            else if (num4 == 38 && ctaskId < 28)
                            {
                                flag2 = false;
                            }
                            else if (num4 == 43 && ctaskId < 33)
                            {
                                flag2 = false;
                            }
                            else if (num4 == 17 && ctaskId < 37)
                            {
                                flag2 = false;
                            }
                            else
                            {
                                if (num4 != 7 || ctaskId >= 15)
                                {
                                    goto IL_020b;
                                }
                                flag2 = false;
                            }
                            goto IL_01af;
                        }
                        goto IL_020b;
                    IL_01af:
                        if (flag2 && (!flag || !isTruong(num4) || Char.getMyChar().ctaskId >= 9) && (atInt[num4] == -1 || atInt[num4] > atInt[num3] + 1))
                        {
                            atInt[num4] = atInt[num3] + 1;
                            atShort[num4] = num3;
                            usedKhaDi[num4] = false;
                        }
                        continue;
                    IL_020b:
                        flag2 = true;
                        goto IL_01af;
                    }
                    if (flag && taskOrder != null && taskOrder.mapId >= 0 && taskOrder.mapId < atBool.Length && atBool[taskOrder.mapId] && (atInt[taskOrder.mapId] == -1 || atInt[taskOrder.mapId] > atInt[num3] + 1))
                    {
                        atInt[taskOrder.mapId] = atInt[num3] + 1;
                        atShort[taskOrder.mapId] = num3;
                        usedKhaDi[taskOrder.mapId] = false;
                    }
                    if (flag)
                    {
                        int num5 = (cj ? 98 : 104);
                        if (atInt[num5] == -1 || atInt[num5] > atInt[num3] + 1)
                        {
                            int[] array2 = atInt;
                            array2[num5] = array2[num3] + 1;
                            atShort[num5] = num3;
                            usedKhaDi[num5] = false;
                        }
                    }
                    continue;
                }
                MyVector myVector2;
                (myVector2 = new MyVector()).addElement(mapGo);
                for (int num6 = mapGo; num6 != num; num6 = atShort[num6])
                {
                    int num7 = atShort[num6];
                    if (num7 == num && num6 >= 0 && num6 < usedKhaDi.Length && usedKhaDi[num6])
                    {
                        int kMenu = GetKhaDiMenuIndex(num6);
                        if (kMenu >= 0)
                        {
                            num7 = (num7 & 0xFFFF) | int.MinValue | (0x7F << 24) | ((kMenu & 0xF) << 20);
                            myVector2.addElement(num7);
                            continue;
                        }
                    }
                    if (isLang(num7))
                    {
                        if (isLang(num6))
                        {
                            int num8 = 1;
                            switch (num6)
                            {
                                case 10:
                                    num8 = 1;
                                    break;
                                case 17:
                                    num8 = 2;
                                    break;
                                case 22:
                                    num8 = 3;
                                    break;
                                case 32:
                                    num8 = 4;
                                    break;
                                case 38:
                                    num8 = 5;
                                    break;
                                case 43:
                                    num8 = 6;
                                    break;
                                case 48:
                                    num8 = 7;
                                    break;
                            }
                            num7 = num7 | int.MinValue | 0x7000000 | ((num8 << 20) & 0xF00000);
                        }
                        else if (num6 == 139)
                        {
                            num7 = num7 | int.MinValue | 0x5000000 | 0x200000;
                        }
                    }
                    else if (isTruong(num7))
                    {
                        if (isTruong(num6))
                        {
                            int num9 = 0;
                            switch (num6)
                            {
                                case 1:
                                    num9 = 0;
                                    break;
                                case 27:
                                    num9 = 1;
                                    break;
                                case 72:
                                    num9 = 2;
                                    break;
                            }
                            num7 = num7 | int.MinValue | 0x8000000 | ((num9 << 20) & 0xF00000);
                        }
                        else if (taskOrder != null && num6 == taskOrder.mapId)
                        {
                            num7 = num7 | int.MinValue | 0x19000000 | 0x30000;
                        }
                        else
                        {
                            switch (num6)
                            {
                                case 91:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x10000;
                                    break;
                                case 80:
                                    num7 = num7 | int.MinValue | 0x100000 | 0x10000;
                                    break;
                                case 104:
                                    num7 = num7 | int.MinValue | 0x19000000 | ((ci + 2 << 20) & 0xF00000) | 0x10000;
                                    break;
                                case 98:
                                    num7 = num7 | int.MinValue | 0x19000000 | ((ci + 2 << 20) & 0xF00000);
                                    break;
                                case 94:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x20000;
                                    break;
                                case 114:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x40000;
                                    break;
                                case 113:
                                    num7 = num7 | int.MinValue | 0x19000000 | ((ci + 3 << 20) & 0xF00000);
                                    break;
                                case 105:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x30000;
                                    break;
                                case 157:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x60000;
                                    break;
                                case 139:
                                    num7 = num7 | int.MinValue | 0x5000000 | 0x200000;
                                    break;
                                case 125:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x50000;
                                    break;
                            }
                        }
                    }
                    myVector2.addElement(num7);
                }
                MyVector myVector3 = new MyVector();
                for (int num10 = myVector2.size() - 1; num10 >= 0; num10--)
                {
                    myVector3.addElement(myVector2.elementAt(num10));
                }
                myVector = myVector3;
                break;
            }
        }
        else
        {
            myVector = null;
        }
        MyVector myVector4 = myVector;
        if (myVector == null)
        {
            InfoMe.addInfo("Không thể chuyển map!");
            return false;
        }
        IsDangGoMap = true;
        try
        {
            int num11 = mapID;
            for (int l = 1; l < myVector4.size(); l++)
            {
                if (!IsDangGoMap)
                {
                    break;
                }
                if (num11 != mapID)
                {
                    break;
                }
                int num12 = (int)myVector4.elementAt(l - 1);
                num11 = (int)myVector4.elementAt(l) & 0xFFFF;
                bool usedItem37Hop = false;
                Npc npc;
                if (num12 < 0)
                {
                    int actionType = (num12 >> 24) & 0x7F;
                    if (actionType == 0x7F)
                    {
                        int idx37Now = Char.FindValidBagItemIndex(37);
                        if (idx37Now < 0)
                        {
                            return false;
                        }
                        usedItem37Hop = true;
                        Service.gI().useItemChangeMap(idx37Now, (num12 >> 20) & 0xF);
                    }
                    else
                    {
                        Char.PickNpc(actionType, (num12 >> 20) & 0xF, (num12 >> 16) & 0xF);
                    }
                }
                else if ((num12 < 134 || num12 > 138) && num11 == 138)
                {
                    if (Char.getMyChar().cPk > 0)
                    {
                        InfoMe.addInfo("Hiếu chiến quá cao!", 50, mFont.tahoma_7_yellow);
                        return false;
                    }
                    Item item = null;
                    if (Char.getMyChar().arrItemBag != null)
                    {
                        for (int i = 0; i < Char.getMyChar().arrItemBag.Length; i++)
                        {
                            Item it = Char.getMyChar().arrItemBag[i];
                            if (it != null && it.template.id == 490)
                            {
                                item = it;
                                break;
                            }
                        }
                    }
                    if (item == null)
                    {
                        InfoMe.addInfo("Không đủ cổ lệnh!", 50, mFont.tahoma_7_yellow);
                        return false;
                    }
                    Service.gI().useItem(item.indexUI);
                }
                else if (num12 != 0 && num12 != 56 && num12 != 73)
                {
                    int num13 = -1;
                    for (int m = 0; m < at2Short[num12].Length; m++)
                    {
                        if (at2Short[num12][m] == num11)
                        {
                            num13 = m;
                            break;
                        }
                    }
                    if (num13 == -1)
                    {
                        InfoMe.addInfo("Không thể chuyển map!", 50, mFont.tahoma_7_yellow);
                        return false;
                    }
                    NM(num13);
                }
                else if ((npc = (Npc)GameScr.vNpc.elementAt(0)) != null && npc.statusMe != 15)
                {
                    Char.Move(npc.cx, npc.cy);
                    Char.getMyChar().npcFocus = npc;
                    Service.gI().requestItem(npc.template.npcTemplateId);
                    Service.gI().menu(-1, npc.template.npcTemplateId, 0, 0);
                    Service.gI().getTask(npc.template.npcTemplateId, 0, 0);
                }
                if (mapID != num11)
                {
                    LockMap(usedItem37Hop ? 3000 : 10000);
                }
                if (l < myVector4.size() - 1)
                {
                    Handle.Sleep(usedItem37Hop ? 30 : GameScr.spNextMap);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            Console.Write(ex.StackTrace);
            return false;
        }
        finally
        {
            IsDangGoMap = false;
        }
        return mapID == mapGo;
    }

    public static bool a(int paramInt1, int paramInt2, int[] paramArrayOfInt)
    {
        paramInt2 = tileXofPixel(paramInt2);
        if (tileTypeAt(paramInt1, paramInt2, 2))
        {
            paramArrayOfInt[0] = paramInt1;
            paramArrayOfInt[1] = paramInt2;
            return true;
        }
        for (int i = 0; i < 5; i++)
        {
            int num = paramInt2 + i * 24;
            for (int j = 0; j < 5; j++)
            {
                int num2 = paramInt1 - 48 + j * 24;
                if (num < pxh && num2 > 24 && num2 < pxw - 24 && tileTypeAt(num2, num, 2))
                {
                    paramArrayOfInt[0] = num2;
                    paramArrayOfInt[1] = num;
                    return true;
                }
            }
        }
        return false;
    }

    public static bool FindMobnearPointXY(int cx, int cy)
    {
        for (int i = 0; i < GameScr.vMob.size(); i++)
        {
            Mob mob = (Mob)GameScr.vMob.elementAt(i);
            if (mob != null && Math.abs(cx - mob.xFirst) <= 80 && Math.abs(cy - mob.yFirst) <= 120)
            {
                return false;
            }
        }
        return true;
    }

    public static int YDirtNeMob(int cx, int cy)
    {
        cy = tileYofPixel(cy);
        for (int i = 0; i < 240; i++)
        {
            int num = cy - i * 17;
            if (tileTypeAt(cx, num, 2) && FindMobnearPointXY(cx, num) && num > 0 && num < pxh)
            {
                return num - 2;
            }
        }
        for (int j = 0; j < 240; j++)
        {
            int num2 = cy + j * 17;
            if (mapID == 7)
            {
                num2 = cy + j * 2;
            }
            if (tileTypeAt(cx, num2, 2) && FindMobnearPointXY(cx, num2) && num2 > 0 && num2 < pxh)
            {
                return num2 - 2;
            }
        }
        for (int k = 0; k < 240; k++)
        {
            int num3 = cy - k * 17;
            if (FindMobnearPointXY(cx, num3) && num3 > 0 && tileTypeAtPixel(cx, num3) != 1000 && tileTypeAtPixel(cx, num3) != 12302 && tileTypeAtPixel(cx, num3) != 4110 && num3 > 0 && num3 < pxh)
            {
                return num3;
            }
        }
        for (int l = 0; l < 240; l++)
        {
            int num4 = cy + l * 17;
            if (FindMobnearPointXY(cx, num4) && num4 > 0 && tileTypeAtPixel(cx, num4) != 1000 && tileTypeAtPixel(cx, num4) != 12302 && tileTypeAtPixel(cx, num4) != 4110 && num4 > 0 && num4 < pxh)
            {
                return num4;
            }
        }
        return cy;
    }

    public static bool W()
    {
        for (int i = 0; i < GameScr.vMob.size(); i++)
        {
            Mob mob = (Mob)GameScr.vMob.elementAt(i);
            if (mob != null && Math.abs(Char.getMyChar().cx - mob.xFirst) < 100 && Char.getMyChar().cy <= mob.yFirst)
            {
                return true;
            }
        }
        return false;
    }

    public static void Cool()
    {
        if (tileTypeAt(Char.getMyChar().cx, Char.getMyChar().cy, 2))
        {
            Handle.Sleep(2000);
        }
        else if (W())
        {
            Handle.Sleep(1000);
        }
        else
        {
            Handle.Sleep(2000);
        }
    }

    public static bool isHD(int var0)
    {
        return var0 == 91 || var0 == 92 || var0 == 93 || var0 == 94 || var0 == 95 || var0 == 96 || var0 == 97 || var0 == 105 || var0 == 106 || var0 == 107 || var0 == 108 || var0 == 109 || var0 == 114 || var0 == 115 || var0 == 116 || var0 == 125 || var0 == 126 || var0 == 127 || var0 == 128 || var0 == 157 || var0 == 158 || var0 == 159;

    }

    public static void NM(int paramInt)
    {
        Waypoint waypoint = (Waypoint)vGo.elementAt(paramInt);
        int num = waypoint.minX;
        int num2 = waypoint.minY;
        if (waypoint.minY != 0 && waypoint.maxY < pxh - 24)
        {
            if (waypoint.maxX <= pxw / 2)
            {
                num = waypoint.maxX + 12;
                num2 = waypoint.maxY;
            }
            else if (waypoint.minX >= pxh / 2)
            {
                num = waypoint.minX - 12;
                num2 = waypoint.maxY;
            }
        }
        else if (waypoint.maxY <= pxh / 2)
        {
            num = (waypoint.maxX + waypoint.minX) / 2;
            num2 = waypoint.maxY + 24;
        }
        else if (waypoint.minY >= pxh / 2)
        {
            num = (waypoint.maxX + waypoint.minX) / 2 + 24;
            num2 = waypoint.maxY - 48;
        }
        if (mapID == 114 || mapID == 115 || mapID == 116)
        {
            FixMove(num, num2);
        }
        else if (mapID == 23)
        {
            Char.Move(num - 12, num2);
        }
        else if (mapID == 6)
        {
            if (paramInt == 1 || paramInt == 0)
            {
                Char.Move(num - 12, num2);
            }
            else
            {
                Char.Move(num, num2);
            }
        }
        else
        {
            Char.Move(num, num2);
        }
      
        Service.gI().requestChangeMap();
    }
    public static int i(int var0)
    {
        if (isHD(var0))
        {
            switch (var0)
            {
                case 92:
                    return 91;
                case 93:
                    return 92;
                case 95:
                    return 94;
                case 96:
                    return 95;
                case 97:
                    return 96;
                case 106:
                    return 105;
                case 107:
                    return 106;
                case 108:
                    return 107;
                case 109:
                    return 108;
                case 115:
                    return 114;
                case 116:
                    return 115;
                case 126:
                    return 125;
                case 127:
                    return 126;
                case 128:
                    return 127;
                case 158:
                    return 157;
                case 159:
                    return 158;
            }
        }

        return -1;
    }
    public static int h(int var0)
    {
        if (isHD(var0))
        {
            switch (var0)
            {
                case 91:
                    return 92;
                case 92:
                    return 93;
                case 94:
                    return 95;
                case 95:
                    return 96;
                case 96:
                    return 97;
                case 105:
                    return 106;
                case 106:
                    return 107;
                case 107:
                    return 108;
                case 108:
                    return 109;
                case 114:
                    return 115;
                case 115:
                    return 116;
                case 125:
                    return 126;
                case 126:
                    return 127;
                case 127:
                    return 128;
                case 157:
                    return 158;
                case 158:
                    return 159;
                case 159:
                    return 157;
            }
        }

        return -1;
    }
}
