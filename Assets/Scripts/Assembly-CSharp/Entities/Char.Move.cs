using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	public bool isInWaypoint()
	{
		int num = TileMap.vGo.size();
		for (sbyte b = 0; b < num; b++)
		{
			Waypoint waypoint = (Waypoint)TileMap.vGo.elementAt(b);
			if (cx >= waypoint.minX && cx <= waypoint.maxX && cy >= waypoint.minY && cy <= waypoint.maxY)
			{
				return true;
			}
		}
		return false;
	}

	private void updateCharSound()
	{
		if (me && getMyChar().statusMe == 2 && !Sound.isPlayingSound())
		{
			Sound.playSoundRun(Sound.MBuocChan, 0.8f);
		}
	}

	public void sendMove()
	{
		if (me && cHP > 0)
		{
			if (isLockMove || Char.isLockKey)
			{
				return;
			}
			int distance = getDistance(cxSend, cx);
			int distance2 = getDistance(cySend, cy);
			if ((distance > 0 || distance2 > 0) && (mSystem.currentTimeMillis() - timeSendmove >= 250 || Handle.isHackGiay))
			{
				isSendMove = true;
			}
			if (isSendMove)
			{
				isSendMove = false;
				Service.gI().charMove("--1:", cx, cy);
				timeSendmove = mSystem.currentTimeMillis();
				cxSend = cx;
				cySend = cy;
				cdirSend = cdir;
				cactFirst = statusMe;
			}
		}
	}

	public static int getDistance(int x, int x2)
	{
		return Res.abs(x - x2);
	}

	public void updateFramecharByhorse()
	{
		if (ID_HORSE == -1)
		{
			dynewhhorse = 0;
			dxnewhorse = 0;
			return;
		}
		int customMountState = (statusMe == 2 || statusMe == 10)
			? global::SpineVfxRenderer.MOUNT_STATE_RUN
			: (statusMe == 3 ? global::SpineVfxRenderer.MOUNT_STATE_JUMP
				: (statusMe == 4 ? global::SpineVfxRenderer.MOUNT_STATE_FALL : global::SpineVfxRenderer.MOUNT_STATE_IDLE));
		if (global::CustomVfxRenderer.TryGetMountRiderOffset(ID_HORSE, cdir, customMountState, charID, out int cDx, out int cDy, out int cRideCf))
		{
			dxnewhorse = cDx;
			dynewhhorse = cDy;
			FramecharRideHorse = cRideCf;
			cf = cRideCf;
			return;
		}
		DataSkillEff partEff = getPartEff(ID_HORSE, true);
		if (partEff != null && partEff.isLoadData)
		{
			if (ActionHorse == null)
			{
				ActionHorse = partEff.ActionStand;
			}
			dynewhhorse = partEff.dyHorse + partEff.Dy_Char[getFrameHores()];
			dxnewhorse = partEff.dxHorse + partEff.Dx_Char[getFrameHores()];
			if (cdir == 1)
			{
				dxnewhorse *= -1;
			}
			if (statusMe == 1 || statusMe == 6)
			{
				ActionHorse = partEff.ActionStand;
			}
			else if (statusMe == 2 || statusMe == 10)
			{
				ActionHorse = partEff.ActionMove;
			}
			else if (statusMe == 4)
			{
				ActionHorse = partEff.ActionFall;
			}
			else if (statusMe == 3)
			{
				ActionHorse = partEff.ActionJum;
			}
			else
			{
				ActionHorse = partEff.ActionStand;
			}
			if (GameCanvas.gameTick % 3 == 0)
			{
				fho = (fho + 1) % ActionHorse.Length;
				FramecharRideHorse = partEff.FrameChar[getFrameHores()];
			}
			cf = FramecharRideHorse;
		}
	}

	public void updateFrameSuSan()
	{
		if (ID_SUSANO <= -1)
		{
			return;
		}
		DataSkillEff partEff = getPartEff(ID_SUSANO, false);
		if (partEff != null && partEff.sequence != null)
		{
			fsusan++;
			if (fsusan > partEff.sequence.Length - 1)
			{
				fsusan = 0;
			}
			FrameSusan = partEff.sequence[fsusan];
		}
	}

	public void updateFrameRank()
	{
		if (ID_RANK <= -1)
		{
			return;
		}
		DataSkillEff partEff = getPartEff(ID_RANK, false);
		if (partEff != null && partEff.sequence != null)
		{
			fRank++;
			if (fRank > partEff.sequence.Length - 1)
			{
				fRank = 0;
			}
			FrameRank = partEff.sequence[fRank];
		}
	}

	public void updateFrameName()
	{
		if (ID_NAME <= -1)
		{
			return;
		}
		DataSkillEff partEff = getPartEff(ID_NAME, false);
		if (partEff != null && partEff.sequence != null)
		{
			fName++;
			if (fName > partEff.sequence.Length - 1)
			{
				fName = 0;
			}
			FrameName = partEff.sequence[fName];
		}
	}

	public int getVx(int size, int dx, int dy)
	{
		if (dy > 0 && !TileMap.tileTypeAt(cx, cy, TileMap.T_TOP))
		{
			if (dx - dy <= 10)
			{
				return 5;
			}
			if (dx - dy <= 30)
			{
				return 6;
			}
			if (dx - dy <= 50)
			{
				return 7;
			}
			if (dx - dy <= 70)
			{
				return 8;
			}
		}
		if (dx <= 30)
		{
			return 4;
		}
		if (dx <= 160)
		{
			return 5;
		}
		if (dx <= 270)
		{
			return 6;
		}
		if (dx <= 320)
		{
			return 7;
		}
		return 8;
	}

	public int getVy(int size, int dx, int dy)
	{
		if (dy <= 10)
		{
			return 5;
		}
		if (dy <= 20)
		{
			return 6;
		}
		if (dy <= 30)
		{
			return 7;
		}
		if (dy <= 40)
		{
			return 8;
		}
		if (dy <= 50)
		{
			return 9;
		}
		return 10;
	}

	public int returnAct(int xFirst, int yFirst, int xEnd, int yEnd)
	{
		int num = xEnd - xFirst;
		int num2 = yEnd - yFirst;
		if (num == 0 && num2 == 0)
		{
			return 1;
		}
		if (num2 == 0 && yFirst % 24 == 0 && TileMap.tileTypeAt(xFirst, yFirst, TileMap.T_TOP))
		{
			return 2;
		}
		if (num2 > 0 && (yFirst % 24 != 0 || !TileMap.tileTypeAt(xFirst, yFirst, TileMap.T_TOP)))
		{
			return 4;
		}
		cvy = -10;
		cp1 = 0;
		cdir = ((num > 0) ? 1 : (-1));
		if (num <= 5)
		{
			cvx = 0;
		}
		else if (num <= 10)
		{
			cvx = 3;
		}
		else
		{
			cvx = 5;
		}
		return 9;
	}

	public void setAutoJump()
	{
		int num = ((MovePoint)vMovePoints.firstElement()).xEnd - cx;
		if (canJumpHigh)
		{
			cvyJump = -10;
		}
		else
		{
			cvyJump = -8;
		}
		cp1 = 0;
		cdir = ((num > 0) ? 1 : (-1));
		if (num <= 6)
		{
			cvx = 0;
		}
		else if (num <= 20)
		{
			cvx = 3;
		}
		else
		{
			cvx = 5;
		}
	}

	public void updateCharStand()
	{
		isAttack = false;
		isAttFly = false;
		cvx = 0;
		cvy = 0;
		cp1++;
		lcx = cx;
		lcy = cy;
		if (cp1 > 30)
		{
			cp1 = 0;
		}
		if (cp1 % 15 < 5)
		{
			cf = 0;
		}
		else
		{
			cf = 1;
		}
		updateCharInBridge();
		if (mSystem.currentTimeMillis() - timeSummon > 7000)
		{
			if (GameScr.isHideMount)
			{
				isWolf = false;
				isMoto = false;
				isNewMount = false;
				isMotoBehind = false;
			}
			else
			{
				if (!isWolf && isHaveWolf() && vitaWolf >= 500)
				{
					isWolf = true;
					ServerEffect.addServerEffect(60, this, 1);
				}
				if (isMoto && isHaveMoto())
				{
					isMoto = false;
					isMotoBehind = true;
				}
			}
		}
	}

	public void updateCharRun()
	{
		int num = 0;
		if (!me && currentMovePoint != null)
		{
			num = abs(cx - currentMovePoint.xEnd);
		}
		cp1++;
		if (cp1 >= 10)
		{
			cp1 = 0;
			cBonusSpeed = 0;
		}
		cf = (cp1 >> 1) + 2;
		if ((TileMap.tileTypeAtPixel(cx, cy - 1) & TileMap.T_WATERFLOW) == TileMap.T_WATERFLOW)
		{
			cx += cvx >> 1;
		}
		else
		{
			cx += cvx;
		}
		if (cdir == 1)
		{
			if (GameScr.auto != 1)
			{
				if (TileMap.tileTypeAt(cx + chw, cy - chh, TileMap.T_LEFT))
				{
					if (me)
					{
						cvx = 0;
						cx = TileMap.tileXofPixel(cx + chw) - chw;
					}
					else
					{
						stop();
					}
				}
			}
			else if (TileMap.tileTypeAt(cx + chw, cy - chh, TileMap.T_LEFT))
			{
				if (me)
				{
					statusMe = 3;
					if (statusMe == 3)
					{
						cvy -= 10;
					}
				}
				else
				{
					stop();
				}
			}
		}
		else if (GameScr.auto != 1)
		{
			if (TileMap.tileTypeAt(cx - chw - 1, cy - chh, TileMap.T_RIGHT))
			{
				if (me)
				{
					cvx = 0;
					cx = TileMap.tileXofPixel(cx - chw - 1) + TileMap.size + chw;
				}
				else
				{
					stop();
				}
			}
		}
		else if (TileMap.tileTypeAt(cx - chw - 1, cy - chh, TileMap.T_RIGHT))
		{
			if (me)
			{
				statusMe = 3;
				if (statusMe == 3)
				{
					cvy -= 10;
				}
			}
			else
			{
				stop();
			}
		}
		if (GameScr.isHideMount)
		{
			isNewMount = false;
			isMoto = false;
			isWolf = false;
			isMotoBehind = false;
		}
		else
		{
			if (!isNewMount && isHaveNewMount())
			{
				isNewMount = true;
				isMotoBehind = false;
			}
			if (!isMoto && isHaveMoto())
			{
				isMoto = true;
				isMotoBehind = false;
			}
			if (!isWolf && isHaveWolf() && vitaWolf >= 500)
			{
				dx0 = Res.abs(cx - lcx);
				dy0 = Res.abs(cy - lcy);
				dx0 = ((dx0 <= dy0) ? dy0 : dx0);
				if ((me && dx0 > 150) || (!me && dx0 > 40))
				{
					isWolf = true;
					ServerEffect.addServerEffect(60, this, 1);
				}
				dx0 = (dy0 = 0);
			}
		}
		if (me)
		{
			if (cvx > 0)
			{
				cvx--;
			}
			else if (cvx < 0)
			{
				cvx++;
			}
			else
			{
				if (cx - cxSend != 0)
				{
				}
				changeStatusStand();
				cBonusSpeed = 0;
			}
		}
		if ((TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) != TileMap.T_TOP)
		{
			if (me)
			{
				cf = 7;
				statusMe = 4;
				cvx = 3 * cdir;
				cp2 = 0;
			}
			else
			{
				stop();
			}
		}
		if (!me && currentMovePoint != null)
		{
			int num2 = abs(cx - currentMovePoint.xEnd);
			if (num2 > num)
			{
				stop();
			}
		}
		if (isMoto || isNewMount)
		{
			if (GameCanvas.gameTick % 5 == 0)
			{
				ServerEffect.addServerEffect(120, cx - (cdir << 5), cy, 0, (sbyte)cdir);
			}
		}
		else
		{
			GameCanvas.gI().startDust(cdir, cx - (cdir << 3), cy);
		}
		updateCharInBridge();
		startCoatEffect(cx - (cdir << 4), cy);
	}

	private void stop()
	{
		statusMe = 6;
		cvx = 0;
		cvy = 0;
		cp1 = (cp2 = 0);
	}

	public static int abs(int i)
	{
		return (i <= 0) ? (-i) : i;
	}

	public void updateCharJump()
	{
		if (GameScr.auto == 1)
		{
			if (cdir == 1)
			{
				cvx = 5;
			}
			else
			{
				cvx = -5;
			}
		}
		if (GameScr.isHideMount)
		{
			isNewMount = false;
			isMoto = false;
			isMotoBehind = false;
		}
		else
		{
			if (isHaveNewMount())
			{
				isNewMount = true;
				isMotoBehind = false;
			}
			if (isHaveMoto())
			{
				isMoto = true;
				isMotoBehind = false;
			}
		}
		cx += cvx;
		cy += cvy;
		if (cy < 0)
		{
			cy = 0;
			cvy = -1;
		}
		cvy++;
		if (!me && currentMovePoint != null)
		{
			int num = currentMovePoint.xEnd - cx;
			if (num > 0)
			{
				if (cvx > num)
				{
					cvx = num;
				}
				if (cvx < 0)
				{
					cvx = num;
				}
			}
			else if (num < 0)
			{
				if (cvx < num)
				{
					cvx = num;
				}
				if (cvx > 0)
				{
					cvx = num;
				}
			}
			else
			{
				cvx = num;
			}
		}
		if (cp1 == 0)
		{
			cf = 7;
		}
		else
		{
			cf = 23;
		}
		if (canJumpHigh)
		{
			if (cvy == -3)
			{
				cf = 8;
			}
			else if (cvy == -2)
			{
				cf = 9;
			}
			else if (cvy == -1)
			{
				cf = 10;
			}
			else if (cvy == 0)
			{
				cf = 11;
			}
		}
		if (cdir == 1)
		{
			if ((TileMap.tileTypeAtPixel(cx + chw, cy - 1) & TileMap.T_LEFT) == TileMap.T_LEFT && cx <= TileMap.tileXofPixel(cx + chw) + 12)
			{
				cx = TileMap.tileXofPixel(cx + chw) - chw;
				cvx = 0;
			}
		}
		else if ((TileMap.tileTypeAtPixel(cx - chw, cy - 1) & TileMap.T_RIGHT) == TileMap.T_RIGHT && cx >= TileMap.tileXofPixel(cx - chw) + 12)
		{
			cx = TileMap.tileXofPixel(cx + 24 - chw) + chw;
			cvx = 0;
		}
		if (cvy >= 0)
		{
			if (!isAttFly)
			{
				if (me)
				{
					setCharFallFromJump();
				}
				else
				{
					stop();
				}
			}
			else
			{
				setCharFallFromJump();
			}
		}
		if (me && !ischangingMap && isInWaypoint())
		{
			InfoDlg.hide();
			Service.gI().charMove("--1:", cx, cy);
			cxSend = cx;
			cySend = cy;
			isSendMove = false;
			timeSendmove = mSystem.currentTimeMillis();
			Service.gI().requestChangeMap();
			isLockKey = true;
			ischangingMap = true;
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}
		if (cp3 < 0)
		{
			cp3++;
		}
		if (cy > ch && TileMap.tileTypeAt(cx, cy - ch, TileMap.T_BOTTOM))
		{
			if (me)
			{
				statusMe = 4;
				cp1 = 0;
				cp2 = 0;
				cvy = 1;
			}
			else
			{
				stop();
			}
		}
		if (!me && currentMovePoint != null && cy < currentMovePoint.yEnd)
		{
			stop();
		}
	}

	public bool checkInRangeJump(int x1, int xw1, int xmob, int y1, int yh1, int ymob)
	{
		if (xmob > xw1 || xmob < x1 || ymob > y1 || ymob < yh1)
		{
			return false;
		}
		return true;
	}

	public void setCharFallFromJump()
	{
		cyStartFall = cy;
		statusMe = 4;
		cp1 = 0;
		if (canJumpHigh)
		{
			cp2 = 1;
		}
		else
		{
			cp2 = 0;
		}
		cvy = 1;
		if (!me)
		{
		}
	}

	public void updateCharFall()
	{
		if (cy + 4 >= TileMap.pxh)
		{
			changeStatusStand();
			cvx = (cvy = 0);
			return;
		}
		if (cy % 24 == 0 && (TileMap.tileTypeAtPixel(cx, cy) & TileMap.T_TOP) == TileMap.T_TOP)
		{
			if (me)
			{
				cvx = (cvy = 0);
				cp1 = (cp2 = 0);
				changeStatusStand();
				return;
			}
			stop();
			cf = 0;
			GameCanvas.gI().startDust(-1, cx - -8, cy);
			GameCanvas.gI().startDust(1, cx - 8, cy);
		}
		cf = 12;
		cx += cvx;
		if (!me && currentMovePoint != null)
		{
			int num = currentMovePoint.xEnd - cx;
			if (num > 0)
			{
				if (cvx > num)
				{
					cvx = num;
				}
				if (cvx < 0)
				{
					cvx = num;
				}
			}
			else if (num < 0)
			{
				if (cvx < num)
				{
					cvx = num;
				}
				if (cvx > 0)
				{
					cvx = num;
				}
			}
			else
			{
				cvx = num;
			}
		}
		cy += cvy;
		if (cvy < 20)
		{
			cvy++;
		}
		if (cdir == 1)
		{
			if ((TileMap.tileTypeAtPixel(cx + chw, cy - 1) & TileMap.T_LEFT) == TileMap.T_LEFT && cx <= TileMap.tileXofPixel(cx + chw) + 12)
			{
				cx = TileMap.tileXofPixel(cx + chw) - chw;
				cvx = 0;
			}
		}
		else if ((TileMap.tileTypeAtPixel(cx - chw, cy - 1) & TileMap.T_RIGHT) == TileMap.T_RIGHT && cx >= TileMap.tileXofPixel(cx - chw) + 12)
		{
			cx = TileMap.tileXofPixel(cx + 24 - chw) + chw;
			cvx = 0;
		}
		if (cvy > 4 && (cyStartFall == 0 || cyStartFall <= TileMap.tileYofPixel(cy + 3)) && (TileMap.tileTypeAtPixel(cx, cy + 3) & TileMap.T_TOP) == TileMap.T_TOP)
		{
			if (me)
			{
				cyStartFall = 0;
				cvx = (cvy = 0);
				cp1 = (cp2 = 0);
				cy = TileMap.tileXofPixel(cy + 3);
				changeStatusStand();
				GameCanvas.gI().startDust(-1, cx - -8, cy);
				GameCanvas.gI().startDust(1, cx - 8, cy);
			}
			else
			{
				stop();
				cy = TileMap.tileXofPixel(cy + 3);
				cf = 0;
				GameCanvas.gI().startDust(-1, cx - -8, cy);
				GameCanvas.gI().startDust(1, cx - 8, cy);
			}
			return;
		}
		if (cp2 == 1)
		{
			if (cvy == 3)
			{
				cf = 11;
			}
			else if (cvy == 2)
			{
				cf = 8;
			}
			else if (cvy == 1)
			{
				cf = 9;
			}
			else if (cvy == 0)
			{
				cf = 10;
			}
		}
		else
		{
			cf = 12;
		}
		if (cvy > 6 && TileMap.tileTypeAt(cx, cy, TileMap.T_WATERFLOW) && cy % TileMap.size > 8)
		{
			cy = TileMap.tileYofPixel(cy) + 8;
			statusMe = 10;
			cvx = cdir << 1;
			cvy >>= 2;
			cy = TileMap.tileYofPixel(cy) + 12;
		}
		if (me)
		{
			if (!isAttack)
			{
			}
			return;
		}
		if ((TileMap.tileTypeAtPixel(cx, cy + 1) & TileMap.T_TOP) == TileMap.T_TOP)
		{
			cf = 0;
		}
		if (currentMovePoint != null && cy > currentMovePoint.yEnd)
		{
			stop();
		}
	}

	public void updateCharWaterRun()
	{
		if (!TileMap.tileTypeAt(cx, cy, TileMap.T_WATERFLOW))
		{
			statusMe = 4;
		}
		cp1++;
		if (cp1 >= 5)
		{
			cp1 = 0;
			cBonusSpeed = 0;
		}
		cf = cp1 + 2;
		if (cdir == 1)
		{
			if (TileMap.tileTypeAt(cx + chw, cy - 1, TileMap.T_LEFT))
			{
				cvx = 0;
				cx = TileMap.tileXofPixel(cx + chw) - chw;
			}
		}
		else if (TileMap.tileTypeAt(cx - chw - 1, cy - 1, TileMap.T_RIGHT))
		{
			cvx = 0;
			cx = TileMap.tileXofPixel(cx - chw - 1) + TileMap.size + chw;
		}
		cx += cvx;
		if (cvx > 0)
		{
			cvx--;
		}
		else if (cvx < 0)
		{
			cvx++;
		}
		else
		{
			if (me && mSystem.currentTimeMillis() - (timelastSendmove + delaySendmove) >= 0)
			{
				isSendMove = true;
			}
			statusMe = 11;
			cBonusSpeed = 0;
		}
		if (GameCanvas.gameTick % 8 == 0)
		{
		}
		GameCanvas.gI().startWaterSplash(cx, cy);
		GameCanvas.gI().startDust(cdir, cx - (cdir << 3), cy);
	}

	public void updateCharWaterDown()
	{
		cy += cvy;
		if (cvy < 20 && GameCanvas.gameTick % 2 == 0)
		{
			cvy++;
		}
		cf = 7;
		if (cy >= TileMap.pxh)
		{
			cHP = 0;
			statusMe = 5;
		}
		else if (TileMap.tileTypeAt(cx, cy, TileMap.T_TOP))
		{
			changeStatusStand();
			cvx = (cvy = 0);
			cp1 = (cp2 = 0);
			cy = TileMap.tileXofPixel(cy);
		}
		else if (TileMap.tileTypeAt(cx, cy, TileMap.T_UNDERWATER))
		{
			cHP = 0;
			statusMe = 5;
		}
	}

	public static bool Move(int cxSend, int cySend)
    {
        Char @char = getMyChar();
        if (@char == null || @char.isLockMove || Char.isLockKey)
        {
            return false;
        }
        if (cxSend == -1)
        {
            cxSend = @char.cx;
        }
        if (cySend == -1)
        {
            cySend = @char.cy;
        }
        if (cxSend == @char.cx && cySend == @char.cy)
        {
            return false;
        }
        int num = @char.cx;
        int n = (TileMap.tileTypeAt(cxSend, cySend - 12, 64) ? (TileMap.tileYofPixel(cySend) - 24) : cySend);
        if (cxSend > num)
        {
            do
            {
                Service.gI().charMove(num, TileMap.pMove(num, n));
            }
            while ((num += 50) < cxSend);
        }
        else
        {
            do
            {
                Service.gI().charMove(num, TileMap.pMove(num, n));
            }
            while ((num -= 50) > cxSend);
        }
        Service.gI().charMove(cxSend, cySend);
        @char.cx = (@char.cxSend = cxSend);
        @char.cy = (@char.cySend = cySend);
        @char.cvx = 0;
        @char.cvy = 0;
        @char.statusMe = 1;
        @char.timeSendmove = mSystem.currentTimeMillis();
        return true;
    }

    public bool Move2(int cxSend, int cySend)
    {
        Char @char = getMyChar();

        @char.cx = cxSend;


        @char.cy = cxSend;

        if (cxSend == @char.cx && cySend == @char.cy)
        {
            return false;
        }
        sendMove();
        return true;
    }

	 public static Npc FindNpc(int var0)
    {
        Char @char = getMyChar();
        MyVector vNpc = GameScr.vNpc;
        int num = -1;
        Npc result = null;
        for (int i = 0; i < vNpc.size(); i++)
        {
            Npc npc;
            if ((npc = (Npc)vNpc.elementAt(i)) != null && var0 == npc.template.npcTemplateId)
            {
                int num2 = pFidnNpc(@char.cx, @char.cy, npc.cx, npc.cy);
                if (num == -1 || num2 < num)
                {
                    num = num2;
                    result = npc;
                }
            }
        }
        return result;
    }

	 public static int pFidnNpc(int paramInt1, int paramInt2, int paramInt3, int paramInt4)
    {
        if ((paramInt1 = (paramInt1 - paramInt3) * (paramInt1 - paramInt3) + (paramInt2 - paramInt4) * (paramInt2 - paramInt4)) <= 0)
        {
            return 0;
        }
        paramInt2 = (paramInt1 + 1) / 2;
        do
        {
            paramInt3 = paramInt2;
            paramInt2 = paramInt2 / 2 + paramInt1 / (paramInt2 << 1);
        }
        while (Math.abs(paramInt3 - paramInt2) > 1);
        return paramInt2;
    }

	public static void PickNpc(int npcID, int menuID, int optionID)
    {
        if (mSystem.currentTimeMillis() < 500)
        {
            Handle.Sleep(500 - (int)mSystem.currentTimeMillis());
        }
        Npc npc;
        if ((npc = FindNpc(npcID)) != null)
        {
            Move(npc.cx, npc.cy);
            getMyChar().npcFocus = npc;
            Service.gI().menu(-1, npcID, menuID, optionID);
        }
    }
    public static TaskOrder FindTask(int taskId)
    {
        for (int i = 0; i < getMyChar().taskOrders.size(); i++)
        {
            TaskOrder taskOrder;
            if ((taskOrder = (TaskOrder)getMyChar().taskOrders.elementAt(i)) != null && taskOrder.taskId == taskId)
            {
                return taskOrder;
            }
        }
        return null;
    }

	public bool isoldHorse()
	{
		if (arrItemMounts[4] == null)
		{
			return false;
		}
		if (arrItemMounts[4].template.id == 485 || arrItemMounts[4].template.id == 524 || arrItemMounts[4].template.id == 523 || arrItemMounts[4].template.id == 443)
		{
			return true;
		}
		return false;
	}
}
