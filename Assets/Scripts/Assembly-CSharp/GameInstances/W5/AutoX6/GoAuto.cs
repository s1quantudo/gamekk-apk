using System;
using System.Threading;

namespace W5.AutoX6
{
    public class GoAuto : Auto
    {
        public int targetMapID;
        public int targetZoneID;
        public int targetX;
        public int targetY;
        private int reachCount = 0;

        public GoAuto(int mapID, int zoneID, int x, int y)
        {
            this.targetMapID = mapID;
            this.targetZoneID = zoneID;
            this.targetX = x;
            this.targetY = y;
        }

        public override void Run()
        {
            try
            {
                Char me = Char.getMyChar();
                if (me == null || isDie(me)) return;

                // Step 1: Map Change
                if (TileMap.mapID != targetMapID)
                {
                    if (!TileMap.IsDangGoMap)
                    {
                        TileMap.GoMap(targetMapID);
                    }
                    reachCount = 0;
                    return;
                }

                // Step 2: Zone Change (if target zone is specified and mismatch)
                if (targetZoneID != -1 && TileMap.zoneID != targetZoneID)
                {
                    ChuyenKhu(targetZoneID);
                    reachCount = 0;
                    return;
                }

                // Step 3: Positional Movement
                if (global::W5.Math.abs(me.cx - targetX) > 10 || global::W5.Math.abs(me.cy - targetY) > 15)
                {
                    Char.Move(targetX, targetY);
                    reachCount = 0;
                }
                else
                {
                    // Confirm reach after a few ticks
                    reachCount++;
                    if (reachCount > 5)
                    {
                        Handle.T = null; // Stop navigation
                        Handle.Paint("Đã tới: " + targetX + "," + targetY);
                    }
                }
            }
            catch (Exception ex)
            {
                Out.LogError("GoAuto Run Error: " + ex.Message);
            }
        }
    }
}
