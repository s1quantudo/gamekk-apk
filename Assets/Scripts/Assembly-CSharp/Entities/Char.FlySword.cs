using System;
using UnityEngine;

public partial class Char
{
    public int flySwordEquippedTier = -1;
    public int flySwordDisplayTier = -1;
    public int flySwordUnlockedMax = -1;
    public bool isSwordFlying = false;
    public sbyte flySwordDirAngle = 0;
    public long flyHoverStartMs = 0L;
    public bool flySwordLastSyncedFlying = false;
    public sbyte flySwordLastSyncedAngle = 0;

    public readonly float[] flyTrailX = new float[8];
    public readonly float[] flyTrailY = new float[8];
    public int flyTrailCount = 0;
    public float flySwordSmoothPitch = 0f;

    private static readonly int[] FLY_SPEED_BONUS_PCT = new int[17]
    {
        0, 0, 0, 0,
        10, 10, 10, 10,
        20, 20, 20, 20,
        30, 30,
        35, 35, 45
    };

    public int getEquippedFlySwordTierLocal()
    {
        if (me && arrItemBody != null && arrItemBody.Length > 33)
        {
            Item it = arrItemBody[33];
            if (it != null && it.template != null && FlySwordVisuals.IsFlySwordItemId(it.template.id))
            {
                return FlySwordVisuals.TierForItemId(it.template.id);
            }
            return -1;
        }
        return flySwordEquippedTier;
    }

    public bool hasEquippedFlySword()
    {
        return getEquippedFlySwordTierLocal() >= 0;
    }

    public int getEffectiveFlySwordDisplayTier()
    {
        int eq = getEquippedFlySwordTierLocal();
        if (eq < 0)
        {
            return -1;
        }
        if (flySwordDisplayTier >= 0 && flySwordDisplayTier < FlySwordVisuals.FORM_COUNT)
        {
            return flySwordDisplayTier;
        }
        return eq;
    }

    private float getFlySpeedMultiplier()
    {
        int tier = getEquippedFlySwordTierLocal();
        if (tier < 0) tier = 0;
        if (tier >= FLY_SPEED_BONUS_PCT.Length) tier = FLY_SPEED_BONUS_PCT.Length - 1;
        return 1f + (FLY_SPEED_BONUS_PCT[tier] / 100f);
    }

    public void syncFlySwordStateToServer(bool force)
    {
        if (!me) return;
        if (!force && flySwordLastSyncedFlying == isSwordFlying && flySwordLastSyncedAngle == flySwordDirAngle)
        {
            return;
        }
        flySwordLastSyncedFlying = isSwordFlying;
        flySwordLastSyncedAngle = flySwordDirAngle;
        Service.gI().sendFlySwordState(isSwordFlying, flySwordDirAngle);
    }

    public void cancelSwordFlightToFall()
    {
        if (!isSwordFlying)
        {
            return;
        }
        isSwordFlying = false;
        flySwordDirAngle = 0;
        flySwordSmoothPitch = 0f;
        flyHoverStartMs = 0L;
        flyTrailCount = 0;
        if (me)
        {
            syncFlySwordStateToServer(true);
            if (statusMe != 5 && statusMe != 14)
            {
                cyStartFall = cy;
                statusMe = 4;
                cvx = 0;
                cvy = 2;
                cp1 = 0;
                cp2 = 0;
            }
        }
    }

    /// <summary>
    /// Handles Ngự Kiếm Phi Hành directional input (no Down key needed):
    /// - Up: fly straight up (+25 deg pitch)
    /// - Up + Left/Right (or diag keys 1/3): fly diagonally up (+18 deg pitch)
    /// - Airborne + Left/Right only: fly horizontally (0 deg pitch)
    /// - All movement keys released: hover 1.0s then fall straight down onto valid terrain
    /// Returns true when sword flight consumed movement input for this frame.
    /// </summary>
    public bool tryHandleSwordFlightInput()
    {
        GameScr.ensureFlySwordFlightLockLoaded();
        if (!me || !hasEquippedFlySword() || GameScr.isDisableFlySwordFlight)
        {
            if (isSwordFlying) cancelSwordFlightToFall();
            return false;
        }
        if (ischangingMap)
        {
            return isSwordFlying;
        }
        if (cHP <= 0 || statusMe == 5 || statusMe == 14 || isLockMove || Char.isLockKey || isBlinking || isCaptcha)
        {
            if (isSwordFlying) cancelSwordFlightToFall();
            return false;
        }
        if (skillPaint != null)
        {
            if (isSwordFlying) cancelSwordFlightToFall();
            return false;
        }

        bool allowRawPad = !Main.isPC || global::J2meKeypadOverlay.IsActive;
        bool holdUp = GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24] || (allowRawPad && GameCanvas.keyHold[2]);
        bool holdUpLeft = GameCanvas.keyHold[Key.NUM1];
        bool holdUpRight = GameCanvas.keyHold[Key.NUM3];
        bool holdDown = GameCanvas.keyHold[Key.NUM8] || GameCanvas.keyHold[25] || (allowRawPad && GameCanvas.keyHold[8]);
        bool holdLeft = GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23] || (allowRawPad && GameCanvas.keyHold[4]);
        bool holdRight = GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22] || (allowRawPad && GameCanvas.keyHold[6]);

        bool anyUp = holdUp || holdUpLeft || holdUpRight;
        bool moveLeft = holdLeft || holdUpLeft;
        bool moveRight = holdRight || holdUpRight;

        // Takeoff from ground/water/jump/fall when pressing Up (or Up+Left / Up+Right)
        if (!isSwordFlying)
        {
            if (!anyUp)
            {
                return false;
            }
            // Start Ngự Kiếm Phi Hành
            isSwordFlying = true;
            flyHoverStartMs = 0L;
            isAttack = false;
            isWolf = false;
            isMoto = false;
            isNewMount = false;
            isMotoBehind = false;
            currentMovePoint = null;
            GameScr.auto = 0;
        }

        // Handle fire key while flying -> drop immediately & fire!
        if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20])
        {
            GameCanvas.keyPressedz[5] = false;
            GameCanvas.keyPressedz[20] = false;
            cancelSwordFlightToFall();
            GameScr.gI().doFireFromFlight();
            return true;
        }

        float mult = getFlySpeedMultiplier();
        int horizSpeed = Mathf.Max(4, Mathf.RoundToInt(getSpeed() * mult));
        int upSpeed = Mathf.Max(4, Mathf.RoundToInt(5f * mult));
        int diagUpSpeed = Mathf.Max(3, Mathf.RoundToInt(4f * mult));
        int downSpeed = Mathf.Max(4, Mathf.RoundToInt(5f * mult));
        int diagDownSpeed = Mathf.Max(3, Mathf.RoundToInt(4f * mult));

        if (anyUp && moveLeft && !moveRight)
        {
            cdir = -1;
            cvx = -horizSpeed;
            cvy = -diagUpSpeed;
            flySwordDirAngle = 18;
            flyHoverStartMs = 0L;
        }
        else if (anyUp && moveRight && !moveLeft)
        {
            cdir = 1;
            cvx = horizSpeed;
            cvy = -diagUpSpeed;
            flySwordDirAngle = 18;
            flyHoverStartMs = 0L;
        }
        else if (anyUp)
        {
            cvx = 0;
            cvy = -upSpeed;
            flySwordDirAngle = 25;
            flyHoverStartMs = 0L;
        }
        else if (holdDown && moveLeft && !moveRight)
        {
            cdir = -1;
            cvx = -horizSpeed;
            cvy = diagDownSpeed;
            flySwordDirAngle = -18;
            flyHoverStartMs = 0L;
        }
        else if (holdDown && moveRight && !moveLeft)
        {
            cdir = 1;
            cvx = horizSpeed;
            cvy = diagDownSpeed;
            flySwordDirAngle = -18;
            flyHoverStartMs = 0L;
        }
        else if (holdDown)
        {
            cvx = 0;
            cvy = downSpeed;
            flySwordDirAngle = -25;
            flyHoverStartMs = 0L;
        }
        else if (moveLeft && !moveRight)
        {
            cdir = -1;
            cvx = -horizSpeed;
            cvy = 0;
            flySwordDirAngle = 0;
            flyHoverStartMs = 0L;
        }
        else if (moveRight && !moveLeft)
        {
            cdir = 1;
            cvx = horizSpeed;
            cvy = 0;
            flySwordDirAngle = 0;
            flyHoverStartMs = 0L;
        }
        else
        {
            // All movement keys released: hover 1.0 second then fall straight down
            cvx = 0;
            cvy = 0;
            flySwordDirAngle = 0;
            long now = mSystem.currentTimeMillis();
            if (flyHoverStartMs == 0L)
            {
                flyHoverStartMs = now;
            }
            else if (now - flyHoverStartMs >= 1000L)
            {
                cancelSwordFlightToFall();
                return true;
            }
        }

        syncFlySwordStateToServer(false);
        return true;
    }

    public void updateSwordFlightPhysics()
    {
        if (!isSwordFlying)
        {
            return;
        }

        // Record trail point
        if (GameCanvas.gameTick % 2 == 0)
        {
            int maxPts = flyTrailX.Length;
            int shiftEnd = Mathf.Min(flyTrailCount, maxPts - 1);
            for (int i = shiftEnd; i > 0; i--)
            {
                flyTrailX[i] = flyTrailX[i - 1];
                flyTrailY[i] = flyTrailY[i - 1];
            }
            flyTrailX[0] = cx - cdir * 8f;
            flyTrailY[0] = cy + 2f;
            if (flyTrailCount < maxPts) flyTrailCount++;
        }

        // Keep mount hidden while flying
        isWolf = false;
        isMoto = false;
        isNewMount = false;
        isMotoBehind = false;

        if (!me)
        {
            cf = 0;
            return;
        }

        if (ischangingMap)
        {
            cvx = 0;
            cvy = 0;
            return;
        }

        if (!hasEquippedFlySword() || cHP <= 0 || isLockMove || Char.isLockKey || statusMe == 5 || statusMe == 14)
        {
            cancelSwordFlightToFall();
            return;
        }

        // Heroic standing pose on the flying sword
        cf = 0;
        statusMe = 6;

        int moveVx = cvx;
        int moveVy = cvy;
        int rawNextX = cx + moveVx;
        int rawNextY = cy + moveVy;

        // Horizontal step with solid wall collision
        int postWallNextX = rawNextX;
        if (moveVx > 0)
        {
            if (TileMap.tileTypeAt(postWallNextX + chw, cy - chh, TileMap.T_LEFT)
                || TileMap.tileTypeAt(postWallNextX + chw, cy - 4, TileMap.T_LEFT))
            {
                postWallNextX = TileMap.tileXofPixel(postWallNextX + chw) - chw;
                cvx = 0;
            }
        }
        else if (moveVx < 0)
        {
            if (TileMap.tileTypeAt(postWallNextX - chw - 1, cy - chh, TileMap.T_RIGHT)
                || TileMap.tileTypeAt(postWallNextX - chw - 1, cy - 4, TileMap.T_RIGHT))
            {
                postWallNextX = TileMap.tileXofPixel(postWallNextX - chw - 1) + TileMap.size + chw;
                cvx = 0;
            }
        }

        // Vertical step: allow 1-way pass-through across thin T_TOP aerial platforms;
        // block true T_BOTTOM ceilings upward, and cleanly land when descending onto T_SOLIDGROUND.
        int postCeilNextY = rawNextY;
        bool landedOnSolidGround = false;
        if (moveVy < 0 && postCeilNextY > ch && TileMap.tileTypeAt(postWallNextX, postCeilNextY - ch, TileMap.T_BOTTOM))
        {
            postCeilNextY = cy;
            cvy = 0;
        }
        else if (moveVy > 0 && TileMap.tileTypeAt(postWallNextX, postCeilNextY, TileMap.T_SOLIDGROUND))
        {
            int groundY = TileMap.tileYofPixel(postCeilNextY);
            if (groundY >= cy)
            {
                postCeilNextY = groundY;
                landedOnSolidGround = true;
            }
        }

        int clampedRawX = (TileMap.pxw > 0) ? Mathf.Clamp(rawNextX, 0, TileMap.pxw) : rawNextX;
        int clampedRawY = (TileMap.pxh > 0) ? Mathf.Clamp(rawNextY, 0, TileMap.pxh) : rawNextY;

        // Check portal/waypoint entry BEFORE applying non-portal border clamps so flying directly into
        // left, right, top, bottom, or interior portals transitions across maps smoothly.
        Waypoint hitWp = findFlyWaypointMatch(clampedRawX, clampedRawY, postWallNextX, postCeilNextY, moveVx, moveVy);
        if (hitWp != null)
        {
            int wpX = Mathf.Clamp(clampedRawX, hitWp.minX, hitWp.maxX);
            int wpY = Mathf.Clamp(postCeilNextY, hitWp.minY, hitWp.maxY);
            if (wpX <= 0)
            {
                int midX = (hitWp.minX + hitWp.maxX) / 2;
                wpX = (midX > 0) ? midX : Mathf.Min(hitWp.maxX, 1);
            }
            if (TileMap.pxw > 2 && wpX >= TileMap.pxw)
            {
                int midX = (hitWp.minX + hitWp.maxX) / 2;
                wpX = (midX < TileMap.pxw) ? midX : Mathf.Max(hitWp.minX, TileMap.pxw - 1);
            }
            if (TileMap.pxh > 2 && wpY >= TileMap.pxh)
            {
                int midY = (hitWp.minY + hitWp.maxY) / 2;
                wpY = (midY < TileMap.pxh) ? midY : Mathf.Max(hitWp.minY, TileMap.pxh - 1);
            }

            cx = wpX;
            cy = wpY;
            cvx = 0;
            cvy = 0;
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

        int nextX = postWallNextX;
        int nextY = postCeilNextY;

        // Safe map ceiling & border clamp when NOT entering a portal (never trigger server isCrossMap death)
        if (nextY < 24)
        {
            nextY = 24;
            cvy = 0;
        }
        int maxSafeY = (TileMap.tileID == 4 && TileMap.pxh > 80) ? (TileMap.pxh - 52) : (TileMap.pxh - 28);
        if (TileMap.pxh > 64 && nextY > maxSafeY)
        {
            nextY = maxSafeY;
            cvy = 0;
        }
        if (TileMap.pxw > 64)
        {
            if (nextX < 28) nextX = 28;
            if (nextX > TileMap.pxw - 28) nextX = TileMap.pxw - 28;
        }

        cx = nextX;
        cy = nextY;
        if (landedOnSolidGround)
        {
            isSwordFlying = false;
            flySwordDirAngle = 0;
            flySwordSmoothPitch = 0f;
            flyHoverStartMs = 0L;
            flyTrailCount = 0;
            cvx = 0;
            cvy = 0;
            statusMe = 1;
            syncFlySwordStateToServer(true);
        }
    }

    private Waypoint findFlyWaypointMatch(int rawNextX, int rawNextY, int postWallNextX, int postCeilNextY, int moveVx, int moveVy)
    {
        if (TileMap.vGo == null)
        {
            return null;
        }
        int count = TileMap.vGo.size();
        for (int i = 0; i < count; i++)
        {
            Waypoint wp = (Waypoint)TileMap.vGo.elementAt(i);
            if (wp != null
                && postWallNextX >= wp.minX && postWallNextX <= wp.maxX
                && postCeilNextY >= wp.minY && postCeilNextY <= wp.maxY)
            {
                return wp;
            }
        }
        for (int i = 0; i < count; i++)
        {
            Waypoint wp = (Waypoint)TileMap.vGo.elementAt(i);
            if (wp == null) continue;

            bool isTop = (wp.minY == 0);
            bool isBottom = !isTop && TileMap.pxh > 64 && wp.maxY >= TileMap.pxh - 24
                && ((wp.maxX - wp.minX) > (wp.maxY - wp.minY) || (wp.minX > 24 && wp.maxX < TileMap.pxw - 24));
            bool isLeft = !isTop && !isBottom && wp.minX <= 24;
            bool isRight = !isTop && !isBottom && TileMap.pxw > 64 && wp.maxX >= TileMap.pxw - 24;

            if (isTop)
            {
                if (moveVy <= 0
                    && postWallNextX >= wp.minX - 6 && postWallNextX <= wp.maxX + 6
                    && postCeilNextY <= wp.maxY + 8)
                {
                    return wp;
                }
            }
            else if (isLeft)
            {
                if (moveVx < 0
                    && postWallNextX <= wp.maxX + chw + 1
                    && rawNextX - chw <= wp.maxX
                    && postCeilNextY >= wp.minY - 48 && postCeilNextY <= wp.maxY + 12)
                {
                    return wp;
                }
            }
            else if (isRight)
            {
                if (moveVx > 0
                    && postWallNextX >= wp.minX - chw - 1
                    && rawNextX + chw >= wp.minX
                    && postCeilNextY >= wp.minY - 48 && postCeilNextY <= wp.maxY + 12)
                {
                    return wp;
                }
            }
            else if (isBottom)
            {
                if (moveVy >= 0
                    && postWallNextX >= wp.minX && postWallNextX <= wp.maxX
                    && postCeilNextY >= wp.minY - 8 && rawNextY <= TileMap.pxh)
                {
                    return wp;
                }
            }
            else
            {
                if (postWallNextX >= wp.minX && postWallNextX <= wp.maxX
                    && postCeilNextY >= wp.minY - 24 && postCeilNextY <= wp.maxY + 6)
                {
                    return wp;
                }
            }
        }
        return null;
    }
}
