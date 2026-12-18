using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void paintListRanked(mGraphics g)
	{
		if (!isPaintRankedList)
		{
			return;
		}
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, mResources.RANKED_MATCH, false);
		xstart = popupX + 5;
		ystart = popupY + 40;
		if (vList.size() == 0)
		{
			mFont.tahoma_7_white.drawString(g, mResources.EMPTY_INFO, popupX + popupW / 2, popupY + 40, mFont.CENTER);
			return;
		}
		g.setColor(6425);
		g.fillRect(xstart - 2, ystart - 2, popupW - 6, indexSize * 3 + 8);
		resetTranslate(g);
		scrMain.setStyle(vList.size(), indexSize, xstart, ystart, popupW - 3, indexSize * 3 + 4, true, 1);
		scrMain.setClip(g, xstart, ystart, popupW - 3, indexSize * 3 + 6);
		indexRowMax = vList.size();
		for (int i = 0; i < vList.size(); i++)
		{
			Ranked ranked = null;
			try
			{
				ranked = (Ranked)vList.elementAt(i);
			}
			catch (Exception)
			{
			}
			if (ranked != null)
			{
				if (indexRow == i)
				{
					g.setColor(Paint.COLORLIGHT);
					g.fillRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(16777215);
					g.drawRect(xstart + 2, ystart + indexRow * indexSize + 2, popupW - 15, indexSize - 4);
				}
				else
				{
					g.setColor(Paint.COLORBACKGROUND);
					g.fillRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
					g.setColor(13932896);
					g.drawRect(xstart + 2, ystart + i * indexSize + 2, popupW - 15, indexSize - 4);
				}
				mFont.tahoma_7_yellow.drawString(g, ranked.name, xstart + (popupW - 10) / 2 - popupW / 4, ystart + i * indexSize + indexSize / 2 - 10, 2);
				mFont.tahoma_7_yellow.drawString(g, "-", xstart + (popupW - 10) / 2, ystart + i * indexSize + indexSize / 2 - 10, 2);
				mFont.tahoma_7_yellow.drawString(g, mResources.RANKED + ": " + ranked.ranked, xstart + (popupW - 10) / 2 + popupW / 4, ystart + i * indexSize + indexSize / 2 - 10, 2);
				mFont.tahoma_7_white.drawString(g, ranked.stt, xstart + popupW / 2, ystart + i * indexSize + indexSize / 2 + 5, 2);
			}
		}
	}

	private void domenuLucky_Draw()
	{
		Service.gI().luckyDraw(102, string.Empty, typeLucky_Draw);
	}

	private void luckyDraw_refresh()
	{
		isRefresh = true;
		Service.gI().luckyDraw(101, string.Empty, typeLucky_Draw);
	}

	private void luckyDraw_Tf()
	{
		GameCanvas.inputDlg.show(mResources.Lucky_draw, new Command(mResources.Join_Now, GameCanvas.instance, 1700, 1), TField.INPUT_TYPE_NUMERIC);
	}

	public void showLucky_Draw(string title, short time, string totalMoney, short percentWin1, string percentWin2, short numPlayer, string winnerInfo, string myMoney, sbyte typeLucky)
	{
		InfoDlg.hide();
		isPaintLucky_Draw = true;
		isLockKey = true;
		indexRow = 0;
		setPopupSize(200, 210);
		left = null;
		center = null;
		right = null;
		typeLucky_Draw = typeLucky;
		textsTitle = title;
		timeLucky_Draw = time;
		totalMoneyLucky_Draw = totalMoney;
		percentWin1Lucky_Draw = percentWin1;
		percentWin2Lucky_Draw = percentWin2;
		numPlayerLucky_Draw = numPlayer;
		winnerInfoLucky_Draw = winnerInfo;
		myMoneyLucky_Draw = myMoney;
		string text = ((!(myMoneyLucky_Draw == string.Empty)) ? (mResources.Lucky_draw_Mymoney + myMoneyLucky_Draw + mResources.XU) : string.Empty);
		string src = "c3" + totalMoneyLucky_Draw + "\n" + mResources.Lucky_draw_Numplayer + numPlayer + "\n" + text + "\n\nc0" + winnerInfoLucky_Draw.Replace("Người vừa chiến thắng: ", "Người vừa chiến thắng:\n");
		texts = mFont.tahoma_7.splitFontVector(src, popupW - 30);
		timeStart = mSystem.currentTimeMillis();
		timeC = getTimeCountDown(timeStart, timeLucky_Draw);
		isRefresh = false;
	}

	public static string getDotNumber(long m)
	{
		string text = string.Empty + m;
		int num = text.Length / 3;
		if (text.Length % 3 == 0)
		{
			num--;
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = text.Length - (i + 1) * 3 - i;
			text = text.Substring(0, num2) + "." + text.Substring(num2, text.Length);
		}
		return text;
	}

	public static string getTimeCountDown(long timeStart, int secondCount)
	{
		string empty = string.Empty;
		long num = (timeStart + secondCount * 1000 - mSystem.currentTimeMillis()) / 1000;
		if (num <= 0)
		{
			return string.Empty;
		}
		long num2 = num / 60;
		long num3 = num;
		if (num2 > 0)
		{
			if (num2 < 10)
			{
				if (num % 60 >= 0 && num % 60 < 10)
				{
					return "0" + num2 + ":0" + num % 60;
				}
				return "0" + num2 + ":" + num % 60;
			}
			if (num % 60 >= 0 && num % 60 < 10)
			{
				return num2 + ":0" + num % 60;
			}
			return num2 + ":" + num % 60;
		}
		return (num3 >= 10) ? (num3 + "s") : ("0" + num3 + "s");
	}

	public void doCloseLucky_Draw()
	{
		isPaintLucky_Draw = false;
		textsTitle = null;
		texts = null;
		center = null;
		left = null;
		right = null;
		resetButton();
	}

	public void scrollDownLucky_Draw()
	{
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		indexRow = texts.size() - 1;
		scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
	}

	public void updateLucky_Draw()
	{
		// Tab touch detection
		if (GameCanvas.isTouch && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && isPaintLucky_Draw)
		{
			int tab = getSimpleTabIndexAt(LUCKY_DRAW_TABS, popupX, popupW, popupY + 6, _ldTabW, _ldTabH, _ldTabGap, GameCanvas.px, GameCanvas.py);
			if (tab >= 0)
			{
				if (typeLucky_Draw != tab)
				{
					typeLucky_Draw = (sbyte)tab;
					Sound.play(Sound.MBClick, 0.5f);
					luckyDraw_refresh();
				}
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			// Inline button: Join
			if (_ldBtnJoinVisible && GameCanvas.isPointerHoldIn(_ldBtnJoinX, _ldBtnJoinY, _ldBtnJoinW, _ldBtnJoinH))
			{
				Sound.play(Sound.MBClick, 0.5f);
				luckyDraw_Tf();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
			// Inline button: Close
			if (GameCanvas.isPointerHoldIn(_ldBtnCloseX, _ldBtnCloseY, _ldBtnCloseW, _ldBtnCloseH))
			{
				Sound.play(Sound.MBClick, 0.5f);
				doCloseLucky_Draw();
				GameCanvas.isPointerJustRelease = false;
				GameCanvas.isPointerClick = false;
			}
		}

		if (!isRefresh)
		{
			if (numPlayerLucky_Draw > 1)
			{
				timeC = getTimeCountDown(timeStart, timeLucky_Draw);
			}
			if (timeC == string.Empty)
			{
				luckyDraw_refresh();
			}
			long num = (timeStart + timeLucky_Draw * 1000 - mSystem.currentTimeMillis()) / 1000;
			if (num > 8 && num % 5 == 0)
			{
				luckyDraw_refresh();
			}
			if (num <= 10)
			{
				_ldBtnJoinVisible = false;
			}
			else
			{
				_ldBtnJoinVisible = true;
			}
			if (num <= 20)
			{
				fnt = mFont.tahoma_7b_red;
			}
			else
			{
				fnt = mFont.tahoma_7b_yellow;
			}
		}
	}

	public void paintPercent(mGraphics g, short percent, int x, int y, int w, int h, string percentStr)
	{
		g.setColor(0);
		g.fillRect(x - w / 2, y, w, h);
		int num = percent * w / 100;
		if (num < 1)
		{
			num = 1;
		}
		g.setClip(x - w / 2, y, num, h);
		g.setColor(16711680);
		g.fillRect(x - w / 2, y, w, h);
		resetTranslate(g);
		mFont.tahoma_7_yellow.drawString(g, percentStr, popupX + popupW / 2, y, 2);
	}
    


	public void paintLucky_Draw(mGraphics g)
	{
		if (texts == null || !isPaintLucky_Draw)
		{
			return;
		}
		updateLucky_Draw();
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		int tabBarY = popupY + 6;
		int fh = mFont.tahoma_7_white.getHeight();
		paintSimpleTabs(g, LUCKY_DRAW_TABS, typeLucky_Draw, popupX, popupW, tabBarY, _ldTabW, _ldTabH, _ldTabGap);
		xstart = popupX + 15;
		ystart = tabBarY + _ldTabH + 5;
		fnt.drawString(g, timeC, popupX + popupW / 2, ystart, 2);
		mFont.tahoma_7_yellow.drawString(g, mResources.winRate, popupX + popupW / 2, ystart + 15, 2);
		paintPercent(g, percentWin1Lucky_Draw, popupX + popupW / 2, ystart + 15 + fh + 4, popupW / 2, 12, percentWin1Lucky_Draw + "." + percentWin2Lucky_Draw + "%");
		int contentTop = ystart + 40;
		int btnAreaH = 22;
		int listH = popupH - (contentTop - popupY) - btnAreaH - 4;
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, contentTop, popupW, listH, true, 1);
		scrMain.setClip(g);
		yPaint = contentTop;
		mFont mFont2 = mFont.tahoma_7_white;
		for (int i = 0; i < texts.size(); i++)
		{
			string text = (string)texts.elementAt(i);
			if (text == null || texts == null || mFont2 == null)
			{
				break;
			}
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_white;
				}
				else if (text.StartsWith("c3"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c4"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_red;
				}
				else if (text.StartsWith("c5"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_red;
				}
				else if (text.StartsWith("c6"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_grey;
				}
				else if (text.StartsWith("c7"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_blue;
				}
				else if (text.StartsWith("c8"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_blue;
				}
				else if (text.StartsWith("c9"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_green;
				}
			}
			mFont2.drawString(g, text, popupX + popupW / 2, yPaint += 12, 2);
		}
		resetTranslate(g);
		// ── Inline mini buttons (bottom) ──
		int btnImgW = (imgbtnlmini != null) ? mGraphics.getImageWidth(imgbtnlmini) : 54;
		int btnImgH = (imgbtnlmini != null) ? mGraphics.getImageHeight(imgbtnlmini) : 20;
		int btnY = popupY + popupH - btnImgH - 4;
		// Join button — bottom left
		int joinX = popupX + 6;
		if (_ldBtnJoinVisible)
		{
			bool joinFocus = GameCanvas.isPointerHoldIn(joinX, btnY, btnImgW, btnImgH) && GameCanvas.isPointerDown;
			Paint.PaintObsidianButton(g, joinX, btnY, btnImgW, btnImgH, joinFocus, 5);
			(joinFocus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, mResources.Join_Now, joinX + btnImgW / 2, btnY, btnImgH, mFont.CENTER);
		}
		_ldBtnJoinX = joinX;
		_ldBtnJoinY = btnY;
		_ldBtnJoinW = btnImgW;
		_ldBtnJoinH = btnImgH;
		// Close button — bottom right
		int closeX = popupX + popupW - btnImgW - 6;
		bool closeFocus = GameCanvas.isPointerHoldIn(closeX, btnY, btnImgW, btnImgH) && GameCanvas.isPointerDown;
		Paint.PaintObsidianButton(g, closeX, btnY, btnImgW, btnImgH, closeFocus, 5);
		(closeFocus ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawStringVCenter(g, mResources.CLOSE, closeX + btnImgW / 2, btnY, btnImgH, mFont.CENTER);
		_ldBtnCloseX = closeX;
		_ldBtnCloseY = btnY;
		_ldBtnCloseW = btnImgW;
		_ldBtnCloseH = btnImgH;
	}

	public void resetCaptcha()
	{
		arrowCaptcha = new sbyte[6] { -1, -1, -1, -1, -1, -1 };
	}

	public void updateKeyCaptcha()
	{
		if (GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23])
		{
			doClickCaptcha(0);
			GameCanvas.clearKeyHold();
		}
		else if (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24])
		{
			doClickCaptcha(1);
			GameCanvas.clearKeyHold();
		}
		else if (GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22])
		{
			doClickCaptcha(2);
			GameCanvas.clearKeyHold();
		}
	}

	public void updateTouchCaptcha()
	{
		if (GameCanvas.isPointer(xL, yL, 34, 34) && GameCanvas.isPointerJustRelease)
		{
			doClickCaptcha(0);
			GameCanvas.clearKeyHold();
		}
		if (GameCanvas.isPointer(xU, yU, 34, 34) && GameCanvas.isPointerJustRelease)
		{
			doClickCaptcha(1);
			GameCanvas.clearKeyHold();
		}
		if (GameCanvas.isPointer(xR - 5, yR, 40, 34) && GameCanvas.isPointerJustRelease)
		{
			doClickCaptcha(2);
			GameCanvas.clearKeyHold();
		}
	}

	public void doClickCaptcha(sbyte typeKey)
	{
		for (int i = 0; i < arrowCaptcha.Length; i++)
		{
			if (i != arrowCaptcha.Length - 1)
			{
				arrowCaptcha[i] = arrowCaptcha[i + 1];
				continue;
			}
			arrowCaptcha[i] = typeKey;
			Service.gI().send_Captcha(typeKey);
		}
	}

	public void paintCaptcha(mGraphics g)
	{
		if (!Char.getMyChar().isCaptcha)
		{
			return;
		}
		for (int i = 0; i < arrowCaptcha.Length; i++)
		{
			if (arrowCaptcha[i] != -1)
			{
				int transform = 0;
				if (arrowCaptcha[i] == 0)
				{
					transform = 2;
				}
				else if (arrowCaptcha[i] == 1)
				{
					transform = 6;
				}
				else if (arrowCaptcha[i] == 2)
				{
					transform = 0;
				}
				SmallImage.drawSmallImage(g, 989, Char.getMyChar().cx + i * 10 - (arrowCaptcha.Length - 1) * 10 / 2, Char.getMyChar().cy - 40, transform, mGraphics.HCENTER | mGraphics.VCENTER);
			}
		}
	}
}
