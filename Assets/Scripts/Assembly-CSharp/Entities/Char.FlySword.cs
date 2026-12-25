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

    public readonly float[] flyTrailX = new float[14];
    public readonly float[] flyTrailY = new float[14];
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
        if (!me || !hasEquippedFlySword())
        {
            if (isSwordFlying) cancelSwordFlightToFall();
            return false;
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

        bool holdUp = GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[24];
        bool holdUpLeft = GameCanvas.keyHold[Key.NUM1];
        bool holdUpRight = GameCanvas.keyHold[Key.NUM3];
        bool holdLeft = GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[23];
        bool holdRight = GameCanvas.keyHold[Key.NUM6] || GameCanvas.keyHold[22];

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

        // Record trail point smoothly every tick (with gentle ambient drift while hovering)
        int maxPts = flyTrailX.Length;
        int shiftEnd = Mathf.Min(flyTrailCount, maxPts - 1);
        float driftX = (cvx == 0 && cvy == 0) ? (-cdir * 1.45f) : (-cdir * 0.35f);
        for (int i = shiftEnd; i > 0; i--)
        {
            flyTrailX[i] = flyTrailX[i - 1] + driftX;
            flyTrailY[i] = flyTrailY[i - 1];
        }
        flyTrailX[0] = cx - cdir * 10f;
        flyTrailY[0] = cy + 2f;
        if (flyTrailCount < maxPts) flyTrailCount++;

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

        if (!hasEquippedFlySword() || cHP <= 0 || isLockMove || Char.isLockKey || statusMe == 5 || statusMe == 14)
        {
            cancelSwordFlightToFall();
            return;
        }

        // Heroic standing pose on the flying sword
        cf = 0;
        statusMe = 6;

        // Horizontal step with solid wall collision
        int nextX = cx + cvx;
        if (cvx > 0)
        {
            if (TileMap.tileTypeAt(nextX + chw, cy - chh, TileMap.T_LEFT)
                || TileMap.tileTypeAt(nextX + chw, cy - 4, TileMap.T_LEFT))
            {
                nextX = TileMap.tileXofPixel(nextX + chw) - chw;
                cvx = 0;
            }
        }
        else if (cvx < 0)
        {
            if (TileMap.tileTypeAt(nextX - chw - 1, cy - chh, TileMap.T_RIGHT)
                || TileMap.tileTypeAt(nextX - chw - 1, cy - 4, TileMap.T_RIGHT))
            {
                nextX = TileMap.tileXofPixel(nextX - chw - 1) + TileMap.size + chw;
                cvx = 0;
            }
        }

        // Vertical step: allow 1-way pass-through upward across thin T_TOP floors, block true T_BOTTOM ceilings
        int nextY = cy + cvy;
        if (cvy < 0 && nextY > ch && TileMap.tileTypeAt(nextX, nextY - ch, TileMap.T_BOTTOM))
        {
            nextY = cy;
            cvy = 0;
        }

        // Safe map ceiling & border clamp (NEVER die at ceiling!)
        if (nextY < 32)
        {
            nextY = 32;
            cvy = 0;
        }
        if (TileMap.pxh > 64 && nextY > TileMap.pxh - 24)
        {
            nextY = TileMap.pxh - 24;
            cvy = 0;
        }
        if (TileMap.pxw > 64)
        {
            bool atWaypoint = isInWaypoint();
            if (!atWaypoint)
            {
                if (nextX < 28) nextX = 28;
                if (nextX > TileMap.pxw - 28) nextX = TileMap.pxw - 28;
            }
        }

        cx = nextX;
        cy = nextY;

        // Waypoint transition while flying
        if (!ischangingMap && isInWaypoint())
        {
            InfoDlg.hide();
            isSendMove = true;
            Service.gI().requestChangeMap();
            isLockKey = true;
            ischangingMap = true;
            GameCanvas.clearKeyHold();
            GameCanvas.clearKeyPressed();
            return;
        }
    }
}
