using System;

namespace GameKK.CaveRouting
{
    // The table maps documented directed edges to the original server rectangles.
    // No transport or game objects are held here. Each local farm owns its own instance.
    internal readonly struct CaveDoor
    {
        internal readonly int From, To, MinX, MinY, MaxX, MaxY;
        internal CaveDoor(int from, int to, int minX, int minY, int maxX, int maxY)
        { From = from; To = to; MinX = minX; MinY = minY; MaxX = maxX; MaxY = maxY; }
        internal bool Contains(int x, int y) => x >= MinX && x <= MaxX && y >= MinY && y <= MaxY;
        internal bool Matches(int x1, int y1, int x2, int y2) =>
            x1 == MinX && y1 == MinY && x2 == MaxX && y2 == MaxY;
    }

    internal sealed class CaveRoute
    {
        internal enum Decision { Farm, Hold, Approach, Await }
        private enum Phase { Idle, Toward, Sent }
        private const int Settle = 650, ApproachTimeout = 8400, ArrivalTimeout = 6000;
        private const int RetryDelay = 1250, MaxAttempts = 2, MaxRingHops = 3;
        private static readonly CaveDoor[] Doors =
        {
            new CaveDoor(91, 92, 1008, 192, 1032, 216),
            new CaveDoor(92, 91, 0, 144, 24, 168),
            new CaveDoor(92, 93, 1176, 264, 1200, 288),
            new CaveDoor(93, 92, 0, 288, 24, 312),
            new CaveDoor(94, 95, 1176, 408, 1200, 432),
            new CaveDoor(95, 94, 0, 552, 24, 576),
            new CaveDoor(95, 96, 816, 408, 840, 432),
            new CaveDoor(96, 95, 0, 96, 24, 120),
            new CaveDoor(96, 97, 1200, 240, 1224, 264),
            new CaveDoor(97, 96, 0, 96, 24, 120),
            new CaveDoor(105, 107, 648, 24, 672, 48),
            new CaveDoor(105, 106, 648, 192, 672, 216),
            new CaveDoor(105, 108, 648, 360, 672, 384),
            new CaveDoor(106, 105, 0, 48, 24, 72),
            new CaveDoor(106, 109, 984, 48, 1008, 72),
            new CaveDoor(107, 105, 0, 120, 24, 144),
            new CaveDoor(107, 109, 1416, 384, 1440, 408),
            new CaveDoor(108, 105, 0, 312, 24, 336),
            new CaveDoor(108, 109, 1176, 144, 1200, 168),
            new CaveDoor(109, 106, 0, 48, 24, 72),
            new CaveDoor(109, 107, 0, 48, 24, 72),
            new CaveDoor(109, 108, 0, 48, 24, 72),
            new CaveDoor(114, 115, 1032, 552, 1056, 600),
            new CaveDoor(115, 114, 0, 288, 24, 312),
            new CaveDoor(115, 116, 2520, 168, 2544, 192),
            new CaveDoor(116, 115, 0, 648, 24, 672),
            new CaveDoor(125, 126, 1176, 360, 1200, 384),
            new CaveDoor(126, 125, 0, 384, 24, 408),
            new CaveDoor(126, 127, 1416, 240, 1440, 264),
            new CaveDoor(127, 126, 0, 360, 24, 384),
            new CaveDoor(127, 128, 1176, 288, 1200, 312),
            new CaveDoor(128, 127, 0, 528, 24, 552),
            new CaveDoor(157, 158, 0, 240, 24, 264),
            new CaveDoor(157, 159, 1824, 240, 1848, 264),
            new CaveDoor(158, 159, 0, 408, 24, 432),
            new CaveDoor(158, 157, 1776, 360, 1800, 384),
            new CaveDoor(159, 157, 0, 144, 24, 168),
            new CaveDoor(159, 158, 1104, 144, 1128, 168),
        };

        private int map = -1, zone = -1, completedBranches, ringHops, attempts, clearScans;
        private long readyAt, clearAt = -1, lastScan, deadline, nextAttempt;
        private bool liveSeen, snapshotHasRoster, bossSeen, sawLeaving;
        private Phase phase;
        private CaveDoor target;

        internal static bool IsCave(int map) => (map >= 91 && map <= 97) || (map >= 105 && map <= 109) ||
            (map >= 114 && map <= 116) || (map >= 125 && map <= 128) || (map >= 157 && map <= 159);

        internal void Reset()
        {
            map = zone = -1;
            completedBranches = ringHops = attempts = clearScans = 0;
            readyAt = deadline = nextAttempt = lastScan = 0;
            clearAt = -1;
            liveSeen = snapshotHasRoster = bossSeen = sawLeaving = false;
            phase = Phase.Idle;
            target = default;
        }

        private static bool BranchMap(int value) => value >= 105 && value <= 109;
        private static bool RingMap(int value) => value >= 157 && value <= 159;

        internal void Ready(int newMap, int newZone, int rosterCount, long now)
        {
            if (!IsCave(newMap)) { Reset(); return; }
            bool identical = newMap == map && newZone == zone;
            bool correct = phase == Phase.Sent && now < deadline &&
                target.From == map && target.To == newMap;

            // A branch can be entered by hand or be the first snapshot after enabling farm.
            // Remember only a cleared branch whose own exit received the expected map load.
            if (!BranchMap(map) || !BranchMap(newMap)) completedBranches = 0;
            else if (correct && map >= 106 && map <= 108)
                completedBranches |= 1 << (map - 106);

            if (!RingMap(newMap) || !RingMap(map)) ringHops = 0;
            else if (map != newMap && ringHops < MaxRingHops)
            {
                // A real manual crossing also consumes one of the three allowed edges.
                // A reload consumes none; an unknown edge must never restart the circuit.
                bool known = correct;
                for (int i = 0; !known && i < Doors.Length; i++)
                    known = Doors[i].From == map && Doors[i].To == newMap;
                ringHops = known ? ringHops + 1 : MaxRingHops;
            }

            if (!identical) { attempts = 0; nextAttempt = 0; }
            else if (phase != Phase.Idle) nextAttempt = now + RetryDelay;
            map = newMap; zone = newZone; readyAt = now;
            snapshotHasRoster = rosterCount > 0;
            liveSeen = bossSeen = sawLeaving = false;
            ResetClear();
            phase = Phase.Idle;
            target = default;
        }

        internal void Leaving(long now)
        {
            if (phase == Phase.Sent) sawLeaving = true;
            else if (phase == Phase.Toward) Fail(now);
        }

        internal void Rejected(long now)
        {
            if (phase == Phase.Sent || phase == Phase.Toward) Fail(now);
        }

        internal bool ExpireArrival(long now)
        {
            if (phase != Phase.Sent || now < deadline) return false;
            Fail(now);
            return true;
        }

        private void ResetClear()
        {
            clearAt = -1;
            clearScans = 0;
            lastScan = 0;
        }

        private void Fail(long now)
        {
            phase = Phase.Idle;
            sawLeaving = false;
            target = default;
            nextAttempt = now + RetryDelay;
            ResetClear();
        }

        internal void CancelApproach(long now)
        {
            if (phase == Phase.Toward) Fail(now);
        }

        private int Next()
        {
            if (map == 105)
            {
                for (int i = 0; i < 3; i++)
                    if ((completedBranches & (1 << i)) == 0) return 106 + i;
                return -1;
            }
            if (map == 106 || map == 107) return 105;
            if (map == 108) return 109;
            if (RingMap(map)) return ringHops < MaxRingHops ? (map == 159 ? 157 : map + 1) : -1;
            switch (map)
            {
                case 91: return 92;
                case 92: return 93;
                case 94: return 95;
                case 95: return 96;
                case 96: return 97;
                case 114: return 115;
                case 115: return 116;
                case 125: return 126;
                case 126: return 127;
                case 127: return 128;
                default: return -1;
            }
        }

        internal Decision Tick(int currentMap, int currentZone, bool mayApproach, bool rosterValid,
            int seenSlots, int liveCount, bool hasLiveBoss, long now, out CaveDoor door)
        {
            door = default;
            if (!IsCave(currentMap) || currentMap != map || currentZone != zone) return Decision.Farm;
            if (phase == Phase.Sent)
            {
                if (now >= deadline) { Fail(now); return Decision.Farm; }
                door = target;
                return Decision.Await;
            }
            if (liveCount > 0 || hasLiveBoss)
            {
                liveSeen = true;
                bossSeen |= hasLiveBoss;
                if (phase == Phase.Toward) CancelApproach(now);
                ResetClear();
                return Decision.Farm;
            }
            // Map 116 never returns to 115. While empty, do not move for loot or start another action.
            if (map == 116) return Decision.Hold;
            if (!rosterValid || (!snapshotHasRoster && !liveSeen && seenSlots <= 0))
            {
                CancelApproach(now);
                ResetClear();
                return Decision.Farm;
            }

            if (!mayApproach)
            {
                CancelApproach(now);
                ResetClear();
                return Decision.Farm;
            }
            if (phase == Phase.Toward)
            {
                if (now >= deadline) { Fail(now); return Decision.Farm; }
                door = target;
                return Decision.Approach;
            }

            // The ready snapshot is required; independent stable samples protect against an
            // empty table during reload, after a despawn or between boss phases.
            if (now < readyAt + Settle || now < nextAttempt || attempts >= MaxAttempts) return Decision.Farm;
            if (clearAt < 0) clearAt = now;
            if (lastScan == 0 || now - lastScan >= 125L) { lastScan = now; clearScans++; }
            if (clearScans < 3 || now - clearAt < (RingMap(map) && bossSeen ? 1400L : Settle)) return Decision.Farm;
            int dest = Next();
            if (dest < 0) return Decision.Farm;
            for (int i = 0; i < Doors.Length; i++)
            {
                if (Doors[i].From != map || Doors[i].To != dest) continue;
                target = door = Doors[i];
                phase = Phase.Toward;
                attempts++;
                deadline = now + ApproachTimeout;
                return Decision.Approach;
            }
            return Decision.Farm;
        }

        internal bool ArmNativeArrival(CaveDoor door, int actualX, int actualY, long now)
        {
            if (phase != Phase.Toward || door.From != target.From || door.To != target.To ||
                !target.Contains(actualX, actualY) || now >= deadline) return false;
            phase = Phase.Sent;
            sawLeaving = false;
            deadline = now + ArrivalTimeout;
            return true;
        }

        internal bool ArmGoMap(CaveDoor door, long now)
        {
            if (phase != Phase.Toward || door.From != target.From || door.To != target.To ||
                now >= deadline) return false;
            phase = Phase.Sent;
            sawLeaving = false;
            deadline = now + ArrivalTimeout;
            return true;
        }
    }
}

