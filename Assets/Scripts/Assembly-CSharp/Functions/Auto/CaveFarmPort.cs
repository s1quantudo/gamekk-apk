using System;
using System.Collections.Concurrent;
using System.Threading;
using GameKK.CaveRouting;

namespace Functions.Auto
{
    // Local game adapter. Movement and position transport are the tab's existing APIs.
    internal sealed class CaveFarmPort
    {

    public sealed class __TabState
    {
        public CaveFarmPort Local;
    }

    private static void _InitTabState(__TabState s)
    {
        s.Local = new CaveFarmPort();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_CaveFarmPort;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_CaveFarmPort = s;
                _InitTabState(s);
            }
            return s;
        }
    }
        private enum Signal { Ready, Leaving, Rejected }
        private readonly struct Notice
        {
            internal readonly Signal Kind;
            internal readonly int Revision, Map, Zone, Roster;
            internal Notice(Signal kind, int map, int zone, int roster)
            {
                Kind = kind; Map = map; Zone = zone; Roster = roster;
                Revision = Session_ME.CombatActorRevision;
            }
        }
    internal static CaveFarmPort Local => _S.Local;
        internal readonly object Gate = new object();
        private readonly CaveRoute route = new CaveRoute();
        private readonly ConcurrentQueue<Notice> notices = new ConcurrentQueue<Notice>();
        private TanSat job;
        private Char actor;
        private MovePoint ownedMove;
        private int version, revision, lastReadyMap = -1, lastReadyZone = -1;
        private int lastReadyRevision = int.MinValue, lastRoster, noticeCount;
        private bool ownsCombat, nativeIntent, waveHasLive;
        private int mainThread;
        private CaveDoor intendedDoor;
        private long commandAt, manualUntil;

        private static long Now()
        {
            return (long)(global::System.Diagnostics.Stopwatch.GetTimestamp() *
                (1000.0 / global::System.Diagnostics.Stopwatch.Frequency));
        }

        internal void MapReady(int map, int zone, int roster)
        {
            if (map == 116) Volatile.Write(ref waveHasLive, false);
            Enqueue(new Notice(Signal.Ready, map, zone, roster));
        }
        internal void LeavingMap() => Enqueue(new Notice(Signal.Leaving, -1, -1, 0));
        internal void Rejected() => Enqueue(new Notice(Signal.Rejected, -1, -1, 0));

        private void Enqueue(Notice notice)
        {
            if (Interlocked.Increment(ref noticeCount) > 16)
            {
                Interlocked.Decrement(ref noticeCount);
                return; // No queue growth and no route progress without a ready event.
            }
            notices.Enqueue(notice);
        }

        // Root's worker reads this under Gate. Other tabs run farm and physics on their canvas thread.
        internal bool Holds(TanSat candidate) => Volatile.Read(ref ownsCombat) && Object.ReferenceEquals(candidate, job);

        internal bool AllowsWaveFarm(TanSat candidate) => !GameCanvas.isLoading && !Char.ischangingMap &&
            Object.ReferenceEquals(candidate, job) && revision == Session_ME.CombatActorRevision &&
            Volatile.Read(ref waveHasLive);

        internal void AfterPhysics(TanSat current)
        {
            mainThread = Environment.CurrentManagedThreadId;
            if (!Monitor.TryEnter(Gate)) return;
            try
            {
                Step(current);
            }
            finally
            {
                Monitor.Exit(Gate);
            }
        }

        private void ResetOwner()
        {
            ReleaseMove();
            route.Reset();
            actor = null;
            job = null;
            ownsCombat = nativeIntent = false;
            Volatile.Write(ref waveHasLive, false);
            commandAt = manualUntil = 0;
        }

        private void Step(TanSat current)
        {
            long now = Now();
            Char me = Char.getMyChar();
            int newRevision = Session_ME.CombatActorRevision;
            int map = TileMap.mapID, zone = TileMap.zoneID;
            bool active = current != null && Session_ME.connected && me != null && me.isHuman &&
                me.cHP > 0 && me.statusMe != 5 && me.statusMe != 14;
            if (!active || !Object.ReferenceEquals(job, current) || !Object.ReferenceEquals(actor, me) ||
                version != current.CaveRunVersion || revision != newRevision)
            {
                ResetOwner();
                if (active)
                {
                    actor = me; job = current; version = current.CaveRunVersion; revision = newRevision;
                    if (lastReadyRevision == revision && lastReadyMap == map && lastReadyZone == zone)
                        route.Ready(map, zone, lastRoster, now);
                }
            }

            while (notices.TryDequeue(out Notice notice))
            {
                Interlocked.Decrement(ref noticeCount);
                if (notice.Revision != newRevision) continue;
                if (notice.Kind == Signal.Ready)
                {
                    lastReadyMap = notice.Map; lastReadyZone = notice.Zone;
                    lastReadyRevision = notice.Revision; lastRoster = notice.Roster;
                    ReleaseMove();
                    nativeIntent = false;
                    if (active) route.Ready(notice.Map, notice.Zone, notice.Roster, now);
                }
                else if (notice.Kind == Signal.Leaving)
                {
                    if (active) route.Leaving(now);
                    ReleaseMove();
                }
                else
                {
                    if (active) route.Rejected(now);
                    ReleaseMove();
                    nativeIntent = false;
                }
            }

            if (!active || !CaveRoute.IsCave(map))
            {
                if (active) route.Reset();
                ReleaseMove();
                ownsCombat = nativeIntent = false;
                return;
            }
            if (route.ExpireArrival(now))
            {
                ownsCombat = nativeIntent = false;
                ReleaseMove();
            }
            if (!(GameCanvas.currentScreen is GameScr) || GameCanvas.isLoading || Char.ischangingMap)
            {
                ReleaseMove();
                // No actions while native map/tiles are still arriving; next ready snapshot decides.
                return;
            }

            bool uiInput = GameCanvas.currentDialog != null || (GameCanvas.menu != null && GameCanvas.menu.showMenu) ||
                ChatTextField.gI().isShow || GameScr.gI().isPaintPopup() || GameScr.gI().isPaintUI() ||
                GameScr.gI().isOpenUI() || ChatPopup.currentMultilineChatPopup != null;
            bool manualWalk = (me.currentMovePoint != null && !Object.ReferenceEquals(me.currentMovePoint, ownedMove)) ||
                (!uiInput && (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[Key.NUM6] ||
                    GameCanvas.keyHold[22] || GameCanvas.keyHold[23] || GameCanvas.keyHold[24] ||
                    GameCanvas.isPointerDown || GameCanvas.isPointerJustRelease));
            if (manualWalk) manualUntil = now + 650L;
            bool sensitive = GameCanvas.currentDialog != null || GameScr.isPaintTrade || GameScr.isPaintZone ||
                InfoDlg.isLock || Char.isLockKey || me.isLockMove || me.isLockAttack || me.isCaptcha ||
                GameScr.auto == 1 || GameScr.isTudanh;
            bool mayApproach = now >= manualUntil && !sensitive;
            MyVector mobs = GameScr.vMob;
            int count = mobs != null ? mobs.size() : -1;
            bool rosterValid = count >= 0 && count <= 512;
            int visible = 0, lives = 0;
            bool boss = false;
            if (rosterValid)
            {
                for (int i = 0; i < count; i++)
                {
                    Mob mob = mobs.elementAt(i) as Mob;
                    if (mob == null) { rosterValid = false; break; }
                    if (mob.mobId == 127) continue; // Existing reserved summon slot, not a cave clear target.
                    visible++;
                    if (mob.hp <= 0 || mob.status == 0 || mob.status == 1) continue;
                    lives++;
                    boss |= mob.isBoss;
                }
            }

            Volatile.Write(ref waveHasLive, map == 116 && lastReadyMap == map && lastReadyZone == zone &&
                lastReadyRevision == revision && rosterValid && lives > 0);
            CaveRoute.Decision decision = route.Tick(map, zone, mayApproach, rosterValid, visible, lives, boss, now, out CaveDoor door);
            ownsCombat = decision != CaveRoute.Decision.Farm;
            if (decision != CaveRoute.Decision.Approach)
            {
                ReleaseMove();
                if (decision != CaveRoute.Decision.Await) nativeIntent = false;
                return;
            }
            if (!mayApproach || !HasExactDoor(door))
            {
                route.CancelApproach(now);
                ownsCombat = false;
                ReleaseMove();
                nativeIntent = false;
                return;
            }

            intendedDoor = door;
            if (now < commandAt || Char.ischangingMap || TileMap.IsDangGoMap) return;
            int destMap = door.To;
            if (!CaveRoute.IsCave(map) || !CaveRoute.IsCave(destMap) || map == destMap) return;
            ReleaseMove();
            commandAt = now + 1500L;
            nativeIntent = false;
            if (!route.ArmGoMap(door, now)) return;
            global::GameContext.QueueWorkItem(() =>
            {
                try
                {
                    if (CaveRoute.IsCave(TileMap.mapID) && TileMap.mapID == door.From && !TileMap.IsDangGoMap)
                    {
                        TileMap.GoMap(destMap);
                    }
                }
                catch { }
            });
        }

        private static bool Standable(int x, int y) => TileMap.tileTypeAt(x, y, TileMap.T_TOP) ||
            TileMap.tileTypeAt(x, y + 2, TileMap.T_TOP);

        private static bool HasExactDoor(CaveDoor door)
        {
            MyVector exits = TileMap.vGo;
            if (exits == null || TileMap.mapID != door.From) return false;
            int hits = 0;
            for (int i = 0; i < exits.size(); i++)
            {
                Waypoint p = exits.elementAt(i) as Waypoint;
                if (p != null && door.Matches(p.minX, p.minY, p.maxX, p.maxY)) hits++;
            }
            return hits == 1;
        }

        private static bool AirLaneClear(CaveDoor dest, int x, int y, int vx)
        {
            int left = x + (vx < 0 ? -90 : -12), right = x + (vx > 0 ? 90 : 12);
            MyVector exits = TileMap.vGo;
            for (int i = 0; i < exits.size(); i++)
            {
                Waypoint p = exits.elementAt(i) as Waypoint;
                if (p == null || dest.Matches(p.minX, p.minY, p.maxX, p.maxY)) continue;
                if (left <= p.maxX && right >= p.minX && y - 135 <= p.maxY && y + 180 >= p.minY) return false;
            }
            return true;
        }

        private static bool SafeGroundSegment(CaveDoor dest, int x1, int x2, int y, bool allowDestination)
        {
            int left = global::System.Math.Min(x1, x2), right = global::System.Math.Max(x1, x2);
            if (left < 10 || right > TileMap.pxw - 10 || y < 0 || y >= TileMap.pxh) return false;
            MyVector exits = TileMap.vGo;
            for (int i = 0; i < exits.size(); i++)
            {
                Waypoint p = exits.elementAt(i) as Waypoint;
                if (p == null || (allowDestination && dest.Matches(p.minX, p.minY, p.maxX, p.maxY))) continue;
                if (left <= p.maxX && right >= p.minX && y >= p.minY && y <= p.maxY) return false;
            }
            for (int x = left; x < right; x += 12)
                if (!Standable(x, y)) return false;
            return Standable(right, y);
        }

        private bool Walk(Char me, int x)
        {
            if (me.currentMovePoint != null && !Object.ReferenceEquals(me.currentMovePoint, ownedMove)) return false;
            if (ownedMove != null && Object.ReferenceEquals(me.currentMovePoint, ownedMove) && ownedMove.xEnd == x) return true;
            ownedMove = new MovePoint(x, me.cy);
            me.currentMovePoint = ownedMove;
            return true;
        }

        internal bool TryPrepareNative(TanSat current, out int x, out int y)
        {
            x = y = 0;
            if (Environment.CurrentManagedThreadId != mainThread || !nativeIntent || !ownsCombat ||
                current == null || !Object.ReferenceEquals(current, job) || current.CaveRunVersion != version ||
                !Session_ME.connected || Session_ME.CombatActorRevision != revision ||
                actor == null || !Object.ReferenceEquals(actor, Char.getMyChar()) || actor.cHP <= 0 ||
                actor.statusMe == 5 || actor.statusMe == 14 || actor.isCaptcha || actor.isLockMove || actor.isLockAttack ||
                !(GameCanvas.currentScreen is GameScr) || GameCanvas.isLoading || Char.ischangingMap || Char.isLockKey ||
                GameCanvas.currentDialog != null || InfoDlg.isLock || GameScr.isPaintTrade || GameScr.isPaintZone ||
                TileMap.mapID != intendedDoor.From || !CaveRoute.IsCave(intendedDoor.From) ||
                !CaveRoute.IsCave(intendedDoor.To) || lastReadyZone != TileMap.zoneID || !HasExactDoor(intendedDoor))
                return false;
            if (actor.currentMovePoint != null && !Object.ReferenceEquals(actor.currentMovePoint, ownedMove)) return false;
            bool uiInput = GameCanvas.menu != null && GameCanvas.menu.showMenu ||
                ChatTextField.gI().isShow || GameScr.gI().isPaintPopup() || GameScr.gI().isPaintUI() ||
                GameScr.gI().isOpenUI() || ChatPopup.currentMultilineChatPopup != null;
            if (!uiInput && (GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[Key.NUM6] ||
                GameCanvas.keyHold[22] || GameCanvas.keyHold[23] || GameCanvas.keyHold[24] ||
                GameCanvas.isPointerDown || GameCanvas.isPointerJustRelease)) return false;
            int reachedX = actor.cx, reachedY = actor.cy;
            if (!route.ArmNativeArrival(intendedDoor, reachedX, reachedY, Now())) return false;
            nativeIntent = false;
            x = reachedX; y = reachedY;
            return true;
        }

        private void ReleaseMove()
        {
            if (actor != null && ownedMove != null && Object.ReferenceEquals(actor.currentMovePoint, ownedMove))
            {
                actor.currentMovePoint = null;
                if (actor.statusMe == 2) actor.cvx = 0;
            }
            ownedMove = null;
        }
    }
}


