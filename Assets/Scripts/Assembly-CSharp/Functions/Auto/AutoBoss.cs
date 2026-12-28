using System;

namespace Functions.Auto
{
    public static class BossScanHelper
    {

    public sealed class __TabState
    {
        public volatile int cachedZoneMapId;
        public volatile int cachedZoneCount;
        public volatile int blockedZoneMapId;
        public long blockedZoneAtMs;
        public long lastZoneReqMs;
    }

    private static void _InitTabState(__TabState s)
    {
        s.cachedZoneMapId = -1;
        s.cachedZoneCount = -1;
        s.blockedZoneMapId = -1;
        s.blockedZoneAtMs = 0L;
        s.lastZoneReqMs = 0L;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_BossScanHelper;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_BossScanHelper = s;
                _InitTabState(s);
            }
            return s;
        }
    }
        public const int MAX_START_ZONE = 29;
        public const long ZONE_COOLDOWN_MS = 580L;
    private static int cachedZoneMapId { get => _S.cachedZoneMapId; set => _S.cachedZoneMapId = value; }
    private static int cachedZoneCount { get => _S.cachedZoneCount; set => _S.cachedZoneCount = value; }
    private static int blockedZoneMapId { get => _S.blockedZoneMapId; set => _S.blockedZoneMapId = value; }
    private static ref long blockedZoneAtMs => ref _S.blockedZoneAtMs;
    private static ref long lastZoneReqMs => ref _S.lastZoneReqMs;

        public static void OnZoneListReceived(int mapId, int[] zones)
        {
            if (zones != null && zones.Length > 0)
            {
                cachedZoneMapId = mapId;
                cachedZoneCount = zones.Length;
                if (blockedZoneMapId == mapId)
                {
                    blockedZoneMapId = -1;
                    global::System.Threading.Interlocked.Exchange(ref blockedZoneAtMs, 0L);
                }
            }
        }

        public static void MarkMapZoneBlocked(int mapId)
        {
            blockedZoneMapId = mapId;
            global::System.Threading.Interlocked.Exchange(ref blockedZoneAtMs, mSystem.currentTimeMillis());
        }

        public static void ResetTransientState()
        {
            blockedZoneMapId = -1;
            global::System.Threading.Interlocked.Exchange(ref blockedZoneAtMs, 0L);
        }

        public static bool IsMapZoneBlocked(int mapId)
        {
            return blockedZoneMapId == mapId
                && (mSystem.currentTimeMillis() - global::System.Threading.Interlocked.Read(ref blockedZoneAtMs)) < 10000L;
        }

        public static bool CanRequestZone(int expectedMap)
        {
            int currentMap = TileMap.mapID;
            return currentMap == expectedMap
                && !TileMap.isHD(currentMap)
                && !GameCanvas.isLoading
                && !Char.ischangingMap
                && !IsMapZoneBlocked(expectedMap);
        }

        public static Mob FindAliveBoss()
        {
            Char myChar = Char.getMyChar();
            Mob best = null;
            int bestDist = int.MaxValue;
            try
            {
                if (GameScr.vMob == null)
                {
                    return null;
                }
                int count = GameScr.vMob.size();
                for (int i = 0; i < count; i++)
                {
                    Mob mob = GameScr.vMob.elementAt(i) as Mob;
                    if (mob == null || !mob.isBoss || mob.hp <= 0 || mob.status == 0 || mob.status == 1)
                    {
                        continue;
                    }
                    if (myChar == null)
                    {
                        return mob;
                    }
                    int mx = (mob.x > 0 || mob.y > 0) ? mob.x : mob.xFirst;
                    int my = (mob.x > 0 || mob.y > 0) ? mob.y : mob.yFirst;
                    int dist = global::Math.abs(myChar.cx - mx) + global::Math.abs(myChar.cy - my);
                    if (best == null || dist < bestDist)
                    {
                        best = mob;
                        bestDist = dist;
                    }
                }
            }
            catch (Exception)
            {
            }
            return best;
        }

        public static string GetMobName(Mob mob)
        {
            if (mob == null)
            {
                return "Boss";
            }
            try
            {
                MobTemplate tpl = mob.getTemplate();
                if (tpl != null && !string.IsNullOrEmpty(tpl.name))
                {
                    return tpl.name;
                }
            }
            catch (Exception)
            {
            }
            return "Boss #" + mob.templateId;
        }

        public static int FindChangeZoneItemSlot()
        {
            int slot = Char.FindValidBagItemIndex(37);
            if (slot >= 0)
            {
                return slot;
            }
            return Char.FindValidBagItemIndex(35);
        }

        /// <summary>
        /// Ensures the character can legally open/change zones without triggering the server's
        /// &lt; 50px NPC 13 anti-cheat kill check.
        /// Returns: &gt;= 0 bag slot of item 37/35, -1 if positioned within 40px of NPC 13, -2 if unavailable.
        /// </summary>
        public static int PrepareChangeZone(int expectedMap)
        {
            if (!CanRequestZone(expectedMap))
            {
                return -2;
            }
            Char myChar = Char.getMyChar();
            if (myChar == null || Auto.isDie(myChar))
            {
                return -2;
            }
            int itemSlot = FindChangeZoneItemSlot();
            if (itemSlot >= 0)
            {
                return itemSlot;
            }
            Npc npc = Char.FindNpc(13);
            if (npc == null)
            {
                return -2;
            }
            if (global::Math.abs(myChar.cx - npc.cx) > 22 || global::Math.abs(myChar.cy - npc.cy) > 22)
            {
                if (!CanRequestZone(expectedMap))
                {
                    return -2;
                }
                Char.Move(npc.cx, npc.cy);
                Handle.Sleep(40);
            }
            myChar = Char.getMyChar();
            if (myChar == null || Auto.isDie(myChar) || TileMap.mapID != expectedMap)
            {
                return -2;
            }
            if (global::Math.abs(myChar.cx - npc.cx) > 40 || global::Math.abs(myChar.cy - npc.cy) > 40)
            {
                return -2;
            }
            return -1;
        }

        public static int QueryMaxZoneIndex(int expectedMap, int itemSlot)
        {
            if (!CanRequestZone(expectedMap))
            {
                return -1;
            }
            if (cachedZoneMapId == expectedMap && cachedZoneCount > 0)
            {
                return global::System.Math.Min(MAX_START_ZONE, cachedZoneCount - 1);
            }
            if (itemSlot < 0)
            {
                int checkSlot = PrepareChangeZone(expectedMap);
                if (checkSlot == -2)
                {
                    return -1;
                }
            }
            Clock.isAutoZoneRequest = true;
            try
            {
                Clock.BeginWaitZone();
                if (!CanRequestZone(expectedMap))
                {
                    return -1;
                }
                Service.gI().openUIZone();
                Clock.WaitZone(1500);
            }
            finally
            {
                Clock.HuyLockZone();
                Clock.isAutoZoneRequest = false;
            }
            if (IsMapZoneBlocked(expectedMap) || TileMap.mapID != expectedMap)
            {
                return -1;
            }
            if (cachedZoneMapId == expectedMap && cachedZoneCount > 0)
            {
                return global::System.Math.Min(MAX_START_ZONE, cachedZoneCount - 1);
            }
            Handle.Sleep(80);
            if (cachedZoneMapId == expectedMap && cachedZoneCount > 0)
            {
                return global::System.Math.Min(MAX_START_ZONE, cachedZoneCount - 1);
            }
            return -1;
        }

        public static bool SwitchZoneSafe(int targetZone, int expectedMap, Auto owner)
        {
            if (targetZone < 0 || Handle.T != owner || !CanRequestZone(expectedMap))
            {
                return false;
            }
            Char myChar = Char.getMyChar();
            if (myChar == null || Auto.isDie(myChar))
            {
                return false;
            }
            if (TileMap.zoneID == targetZone)
            {
                return true;
            }
            int slot = PrepareChangeZone(expectedMap);
            if (slot == -2)
            {
                return false;
            }

            long now = mSystem.currentTimeMillis();
            long wait1 = ZONE_COOLDOWN_MS - (now - lastZoneReqMs);
            long wait2 = ZONE_COOLDOWN_MS - (now - Handle.timeChangeZone);
            long waitMs = (wait1 > wait2) ? wait1 : wait2;
            while (waitMs > 0L)
            {
                if (Handle.T != owner || !CanRequestZone(expectedMap))
                {
                    return false;
                }
                myChar = Char.getMyChar();
                if (myChar == null || Auto.isDie(myChar))
                {
                    return false;
                }
                int chunk = (waitMs > 50L) ? 50 : (int)waitMs;
                Handle.Sleep(chunk);
                now = mSystem.currentTimeMillis();
                wait1 = ZONE_COOLDOWN_MS - (now - lastZoneReqMs);
                wait2 = ZONE_COOLDOWN_MS - (now - Handle.timeChangeZone);
                waitMs = (wait1 > wait2) ? wait1 : wait2;
            }

            if (Handle.T != owner || !CanRequestZone(expectedMap))
            {
                return false;
            }
            lastZoneReqMs = mSystem.currentTimeMillis();
            Handle.timeChangeZone = lastZoneReqMs;
            Service.gI().requestChangeZone(targetZone, (slot >= 0) ? slot : -1);

            if (TileMap.mapID != expectedMap || Handle.T != owner || IsMapZoneBlocked(expectedMap))
            {
                return false;
            }
            if (TileMap.zoneID != targetZone)
            {
                TileMap.LockMap(1500);
            }
            if (TileMap.mapID != expectedMap || Handle.T != owner)
            {
                return false;
            }
            if (TileMap.zoneID == targetZone)
            {
                Handle.timeChangeZone = mSystem.currentTimeMillis();
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// Lệnh chat `tb` (Tìm Boss): quét giảm dần từ min(29, maxZone) về k0,
    /// tới khu có boss sống thì dừng lại (không tự đánh).
    /// </summary>
    public class AutoTimBoss : Auto
    {
        private bool initialized;
        private bool checkedStartZone;
        private int maxZone;
        private int nextZone;
        private int currentScanZone;

        public void StartOnCurrentMap()
        {
            Update();
            mapID = TileMap.mapID;
            zoneID = TileMap.zoneID;
            initialized = false;
            checkedStartZone = false;
            maxZone = BossScanHelper.MAX_START_ZONE;
            nextZone = BossScanHelper.MAX_START_ZONE;
            currentScanZone = TileMap.zoneID;
            BossScanHelper.ResetTransientState();
        }

        private void StopSelf()
        {
            if (isGroup && Handle.IsCurrentPartyLeader() && GameScr.vParty != null && GameScr.vParty.size() > 1)
            {
                Service.gI().chatParty("pke", false, -1, -1);
            }
            if (Handle.T == this)
            {
                Handle.T = null;
            }
        }

        public override void Run()
        {
            Char myChar = Char.getMyChar();
            if (myChar == null || isDie(myChar))
            {
                Handle.Paint("Dừng Tìm Boss (nhân vật đã chết)");
                StopSelf();
                return;
            }
            if (TileMap.mapID != mapID)
            {
                StopSelf();
                return;
            }

            if (!checkedStartZone)
            {
                checkedStartZone = true;
                Mob hereBoss = BossScanHelper.FindAliveBoss();
                if (hereBoss != null)
                {
                    Handle.Paint("Tìm thấy Boss: " + BossScanHelper.GetMobName(hereBoss) + " (k" + TileMap.zoneID + ")");
                    StopSelf();
                    return;
                }
            }

            if (!initialized)
            {
                if (TileMap.isHD(mapID))
                {
                    Handle.Paint("Bản đồ này không thể chuyển khu");
                    StopSelf();
                    return;
                }
                int slot = BossScanHelper.PrepareChangeZone(mapID);
                if (slot == -2)
                {
                    Handle.Paint("Không thể chuyển khu (thiếu NPC/Thẻ chuyển khu)");
                    StopSelf();
                    return;
                }
                int queriedMax = BossScanHelper.QueryMaxZoneIndex(mapID, slot);
                if (queriedMax < 0)
                {
                    Handle.Paint("Bản đồ này không thể chuyển khu");
                    StopSelf();
                    return;
                }
                maxZone = queriedMax;
                nextZone = maxZone;
                currentScanZone = maxZone;
                initialized = true;
                Handle.Paint("Tìm Boss: k" + maxZone + " -> k0");
            }

            if (nextZone < 0)
            {
                Handle.Paint("Không tìm thấy Boss (k" + maxZone + " -> k0)");
                StopSelf();
                return;
            }

            int z = nextZone;
            currentScanZone = z;

            if (TileMap.zoneID != z)
            {
                bool ok = BossScanHelper.SwitchZoneSafe(z, mapID, this);
                if (Handle.T != this || TileMap.mapID != mapID)
                {
                    return;
                }
                if (BossScanHelper.IsMapZoneBlocked(mapID))
                {
                    Handle.Paint("Bản đồ này không thể chuyển khu");
                    StopSelf();
                    return;
                }
                if (!ok)
                {
                    if (BossScanHelper.PrepareChangeZone(mapID) == -2)
                    {
                        Handle.Paint("Dừng Tìm Boss: không thể chuyển khu");
                        StopSelf();
                        return;
                    }
                    nextZone = z - 1;
                    return;
                }
            }

            if (Handle.T != this || TileMap.mapID != mapID)
            {
                return;
            }

            Mob boss = BossScanHelper.FindAliveBoss();
            if (boss != null)
            {
                Handle.Paint("Tìm thấy Boss: " + BossScanHelper.GetMobName(boss) + " (k" + TileMap.zoneID + ")");
                StopSelf();
                return;
            }

            nextZone = z - 1;
        }

        public override string ToString()
        {
            if (!initialized)
            {
                return "Tìm Boss...";
            }
            return "Tìm Boss (k" + currentScanZone + " -> k0)";
        }
    }

    /// <summary>
    /// Lệnh chat `pkb` (PK Boss) và `pkk<khu>`: quét giảm dần từ min(29, maxZone) về k0
    /// (tối đa 2 lượt), khóa khu có boss, tự động đánh boss, hồi sinh/HP/MP và nhặt đồ rơi.
    /// </summary>
    public class AutoPKBoss : Auto
    {
        private const int MAX_SWEEPS = 2;
        private const long NO_BOSS_FINISH_MS = 4500L;

        private bool scanInitialized;
        private bool checkedStartZone;
        private int maxZone;
        private int nextZone;
        private int sweepsDone;
        private int currentScanZone;
        private long bossDeadSinceMs;
        private bool foughtBossInZone;
        private string lockedBossName;

        public void StartOnCurrentMap(int targetZone = -2)
        {
            Update();
            mapID = TileMap.mapID;
            zoneID = targetZone;
            scanInitialized = false;
            checkedStartZone = false;
            maxZone = BossScanHelper.MAX_START_ZONE;
            nextZone = BossScanHelper.MAX_START_ZONE;
            sweepsDone = 0;
            currentScanZone = TileMap.zoneID;
            bossDeadSinceMs = 0L;
            foughtBossInZone = false;
            lockedBossName = null;
            BossScanHelper.ResetTransientState();
        }

        private void StopSelf()
        {
            if (isGroup && Handle.IsCurrentPartyLeader() && GameScr.vParty != null && GameScr.vParty.size() > 1)
            {
                Service.gI().chatParty("pke", false, -1, -1);
            }
            if (Handle.T == this)
            {
                Handle.T = null;
            }
        }

        private void AdvanceSearchZone(int z)
        {
            if (z <= 0)
            {
                sweepsDone++;
                if (sweepsDone >= MAX_SWEEPS)
                {
                    Handle.Paint("Hết " + MAX_SWEEPS + " lượt PK Boss (k" + maxZone + " -> k0)");
                    StopSelf();
                    return;
                }
                nextZone = maxZone;
            }
            else
            {
                nextZone = z - 1;
            }
        }

        public override void Run()
        {
            Char myChar = Char.getMyChar();
            if (myChar == null)
            {
                return;
            }
            if (isDie(myChar))
            {
                bossDeadSinceMs = 0L;
                Hoisinh(isWait: true);
                return;
            }
            if (TileMap.mapID != mapID)
            {
                bossDeadSinceMs = 0L;
                if (!TileMap.isHD(TileMap.mapID) && !TileMap.isHD(mapID))
                {
                    try
                    {
                        TileMap.GoMap(mapID);
                    }
                    catch (Exception)
                    {
                    }
                }
                return;
            }

            UseAuto();

            // Giai đoạn 1: Quét khu giảm dần từ min(29, maxZone) về k0
            if (zoneID == -2)
            {
                if (IsGroupMember())
                {
                    Mob hereBossMember = BossScanHelper.FindAliveBoss();
                    if (hereBossMember != null)
                    {
                        zoneID = TileMap.zoneID;
                        lockedBossName = BossScanHelper.GetMobName(hereBossMember);
                        foughtBossInZone = true;
                        bossDeadSinceMs = 0L;
                        AttackBoss(hereBossMember);
                    }
                    return;
                }
                if (!checkedStartZone)
                {
                    checkedStartZone = true;
                    Mob hereBoss = BossScanHelper.FindAliveBoss();
                    if (hereBoss != null)
                    {
                        zoneID = TileMap.zoneID;
                        lockedBossName = BossScanHelper.GetMobName(hereBoss);
                        foughtBossInZone = true;
                        bossDeadSinceMs = 0L;
                        Handle.Paint("PK Boss: " + lockedBossName + " (k" + zoneID + ")");
                        if (isGroup && Handle.IsCurrentPartyLeader())
                        {
                            Handle.BroadcastPartyPkBossZone(zoneID);
                        }
                        AttackBoss(hereBoss);
                        return;
                    }
                }

                if (!scanInitialized)
                {
                    if (TileMap.isHD(mapID))
                    {
                        Handle.Paint("Bản đồ này không thể chuyển khu");
                        StopSelf();
                        return;
                    }
                    int slot = BossScanHelper.PrepareChangeZone(mapID);
                    if (slot == -2)
                    {
                        Handle.Paint("Không thể chuyển khu (thiếu NPC/Thẻ chuyển khu)");
                        StopSelf();
                        return;
                    }
                    int queriedMax = BossScanHelper.QueryMaxZoneIndex(mapID, slot);
                    if (queriedMax < 0)
                    {
                        Handle.Paint("Bản đồ này không thể chuyển khu");
                        StopSelf();
                        return;
                    }
                    maxZone = queriedMax;
                    nextZone = maxZone;
                    currentScanZone = maxZone;
                    sweepsDone = 0;
                    scanInitialized = true;
                    Handle.Paint("PK Boss: tìm k" + maxZone + " -> k0");
                }

                int z = nextZone;
                currentScanZone = z;

                if (TileMap.zoneID != z)
                {
                    bool ok = BossScanHelper.SwitchZoneSafe(z, mapID, this);
                    if (Handle.T != this || TileMap.mapID != mapID)
                    {
                        return;
                    }
                    if (BossScanHelper.IsMapZoneBlocked(mapID))
                    {
                        Handle.Paint("Bản đồ này không thể chuyển khu");
                        StopSelf();
                        return;
                    }
                    if (!ok)
                    {
                        if (BossScanHelper.PrepareChangeZone(mapID) == -2)
                        {
                            Handle.Paint("Dừng PK Boss: không thể chuyển khu");
                            StopSelf();
                            return;
                        }
                        AdvanceSearchZone(z);
                        return;
                    }
                }

                if (Handle.T != this || TileMap.mapID != mapID)
                {
                    return;
                }

                Mob boss = BossScanHelper.FindAliveBoss();
                if (boss != null)
                {
                    zoneID = TileMap.zoneID;
                    lockedBossName = BossScanHelper.GetMobName(boss);
                    foughtBossInZone = true;
                    bossDeadSinceMs = 0L;
                    Handle.Paint("PK Boss: " + lockedBossName + " (k" + zoneID + ")");
                    if (isGroup && Handle.IsCurrentPartyLeader())
                    {
                        Handle.BroadcastPartyPkBossZone(zoneID);
                    }
                    AttackBoss(boss);
                    return;
                }

                AdvanceSearchZone(z);
                return;
            }

            // Giai đoạn 2: Đã khóa khu boss -> quay lại khu nếu bị lệch, đánh boss và nhặt đồ
            if (TileMap.zoneID != zoneID)
            {
                bossDeadSinceMs = 0L;
                bool ok = BossScanHelper.SwitchZoneSafe(zoneID, mapID, this);
                if (!ok && BossScanHelper.IsMapZoneBlocked(mapID))
                {
                    Handle.Paint("Bản đồ này không thể chuyển khu");
                    StopSelf();
                }
                return;
            }

            Mob activeBoss = BossScanHelper.FindAliveBoss();
            if (activeBoss != null)
            {
                bossDeadSinceMs = 0L;
                foughtBossInZone = true;
                lockedBossName = BossScanHelper.GetMobName(activeBoss);
                AttackBoss(activeBoss);
                return;
            }

            bool picked = PickBossLoot(true);
            if (!picked)
            {
                PickByTab3();
            }

            if (bossDeadSinceMs == 0L)
            {
                bossDeadSinceMs = mSystem.currentTimeMillis();
            }
            else if (!picked && (mSystem.currentTimeMillis() - bossDeadSinceMs) >= NO_BOSS_FINISH_MS)
            {
                if (foughtBossInZone)
                {
                    Handle.Paint("Đã hạ Boss" + (string.IsNullOrEmpty(lockedBossName) ? "" : (": " + lockedBossName)) + "!");
                }
                else
                {
                    Handle.Paint("Không có Boss ở khu " + zoneID);
                }
                StopSelf();
            }
        }

        private Skill ResolveAttackSkill(Char myChar)
        {
            if (myChar == null)
            {
                return null;
            }
            if (myChar.myskill != null && myChar.myskill.template != null && myChar.myskill.template.type == 1)
            {
                return myChar.myskill;
            }
            try
            {
                if (myChar.vSkillFight != null)
                {
                    for (int i = myChar.vSkillFight.size() - 1; i >= 0; i--)
                    {
                        Skill sk = myChar.vSkillFight.elementAt(i) as Skill;
                        if (sk != null && sk.template != null && sk.template.type == 1)
                        {
                            myChar.myskill = sk;
                            return sk;
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return myChar.myskill;
        }

        private void AttackBoss(Mob boss)
        {
            Char myChar = Char.getMyChar();
            if (myChar == null || boss == null)
            {
                return;
            }
            Skill atkSkill = ResolveAttackSkill(myChar);
            if (atkSkill == null || atkSkill.template == null)
            {
                return;
            }

            int tx = (boss.x > 0 || boss.y > 0) ? boss.x : boss.xFirst;
            int ty = (boss.x > 0 || boss.y > 0) ? boss.y : boss.yFirst;
            int rangeX = myChar.isUseLongRangeWeapon() ? (myChar.getdxSkill() + 30) : (myChar.getdxSkill() + 10);
            int rangeY = myChar.isUseLongRangeWeapon() ? (myChar.getdySkill() + 30) : (myChar.getdySkill() + 10);
            if (rangeX < 40) rangeX = 40;
            if (rangeY < 40) rangeY = 40;

            if (global::Math.abs(tx - myChar.cx) > rangeX || global::Math.abs(ty - myChar.cy) > rangeY)
            {
                if (!Char.b(tx, ty))
                {
                    Char.Move(tx, ty);
                }
                Handle.Sleep(20);
            }

            myChar.mobFocus = boss;
            myChar.cdir = (tx >= myChar.cx) ? 1 : -1;

            if (atkSkill.isCooldown(100L))
            {
                PickByTab3();
                return;
            }

            if (myChar.cMP < atkSkill.manaUse)
            {
                if (Char.isAMP)
                {
                    GameScr.gI().doUseMP();
                }
                if (myChar.cMP < atkSkill.manaUse)
                {
                    if (Actions.isDieMP)
                    {
                        Handle.Die();
                    }
                    return;
                }
            }

            Quai.removeAllElements();
            Nguoi.removeAllElements();
            Quai.addElement(boss);
            if (atkSkill.maxFight > 1 && GameScr.vMob != null)
            {
                try
                {
                    int total = GameScr.vMob.size();
                    for (int i = 0; i < total && Quai.size() < atkSkill.maxFight; i++)
                    {
                        Mob other = GameScr.vMob.elementAt(i) as Mob;
                        if (other != null && other != boss && other.isBoss && other.hp > 0 && other.status != 0 && other.status != 1)
                        {
                            int ox = (other.x > 0 || other.y > 0) ? other.x : other.xFirst;
                            int oy = (other.x > 0 || other.y > 0) ? other.y : other.yFirst;
                            if (global::Math.abs(ox - tx) <= atkSkill.dx && global::Math.abs(oy - ty) <= atkSkill.dy)
                            {
                                Quai.addElement(other);
                            }
                        }
                    }
                }
                catch (Exception)
                {
                }
            }

            Service.gI().selectSkill(atkSkill.template.id);
            if (atkSkill.template.type == 2)
            {
                Service.gI().sendUseSkillMyBuff();
            }
            else if (atkSkill.template.type == 1)
            {
                Service.gI().sendPlayerAttack(Quai, Nguoi, 1);
            }

            if (!Actions.HideSkill)
            {
                atkSkill.Paint();
            }
            else
            {
                atkSkill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                atkSkill.paintCanNotUseSkill = true;
            }
        }

        private bool PickBossLoot(bool aggressive)
        {
            if (Char.isANoPick || Char.isNoAutoPickBossZone())
            {
                return false;
            }
            Char myChar = Char.getMyChar();
            if (myChar == null || GameScr.vItemMap == null)
            {
                return false;
            }
            bool bagFull = GameScr.gI().isBagFull();
            int maxDist = aggressive ? 320 : 120;
            try
            {
                int count = GameScr.vItemMap.size();
                long now = mSystem.currentTimeMillis();
                for (int i = 0; i < count; i++)
                {
                    ItemMap itemMap = GameScr.vItemMap.elementAt(i) as ItemMap;
                    if (itemMap == null || itemMap.template == null || itemMap.status == 2 || (itemMap.isWait && !itemMap.isNoMyItem()))
                    {
                        continue;
                    }
                    if (now - itemMap.lastPickRequestTime < 500L)
                    {
                        continue;
                    }
                    if (bagFull && itemMap.template.type != Item.TYPE_MONEY)
                    {
                        continue;
                    }
                    if (!aggressive && !Char.shouldPickItemMap(itemMap))
                    {
                        continue;
                    }
                    if (global::Math.abs(itemMap.x - myChar.cx) <= maxDist && global::Math.abs(itemMap.y - myChar.cy) <= maxDist)
                    {
                        if (global::Math.abs(itemMap.x - myChar.cx) > 22 || global::Math.abs(itemMap.y - myChar.cy) > 22)
                        {
                            Char.Move(itemMap.x, itemMap.y);
                            myChar.itemFocus = itemMap;
                        }
                        itemMap.lastPickRequestTime = now;
                        Service.gI().pickItem(itemMap.itemMapID);
                        ItemMap.s(250);
                        return true;
                    }
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        public override string ToString()
        {
            string prefix = isGroup ? "[Nhóm] " : "";
            if (zoneID >= 0)
            {
                string label = string.IsNullOrEmpty(lockedBossName)
                    ? ("k" + zoneID)
                    : (lockedBossName + " (k" + zoneID + ")");
                return prefix + "PK Boss: " + label + " | HS: " + (GameScr.HoiSinhLuong ? "Bật" : "Tắt");
            }
            if (IsGroupMember())
            {
                return prefix + "PK Boss: chờ nhóm trưởng...";
            }
            if (!scanInitialized)
            {
                return prefix + "PK Boss: chuẩn bị...";
            }
            return prefix + "PK Boss (k" + currentScanZone + " -> k0) [" + (sweepsDone + 1) + "/" + MAX_SWEEPS + "]";
        }
    }

    /// <summary>
    /// Auto Quạt nhóm: hỗ trợ buff (buff/bux) và hồi sinh đồng đội (buff/hsx), bám theo nhóm trưởng.
    /// </summary>
    public class AutoBuffGroup : Auto
    {
        public bool canBuff;
        public bool canRevive;
        private long lastTeamBuffMs;

        public void Start(bool buff, bool revive, int targetMapId, int targetZoneId)
        {
            Update();
            isGroup = true;
            canBuff = buff;
            canRevive = revive;
            mapID = targetMapId;
            zoneID = targetZoneId;
            lastTeamBuffMs = 0L;
        }

        private Char FindPartyMemberChar(Party p)
        {
            if (p == null)
            {
                return null;
            }
            if (p.c != null)
            {
                return p.c;
            }
            Char found = GameScr.findCharInMap(p.charId);
            if (found != null)
            {
                p.c = found;
            }
            return found;
        }

        public override void Run()
        {
            Char myChar = Char.getMyChar();
            if (myChar == null)
            {
                return;
            }
            if (isDie(myChar))
            {
                Hoisinh(isWait: true);
                return;
            }
            if (!TileMap.isHD(TileMap.mapID) && !TileMap.isHD(mapID) &&
                (TileMap.mapID != mapID || (zoneID >= 0 && TileMap.zoneID != zoneID)))
            {
                Go(mapID, zoneID);
                return;
            }

            Default();
            PickByTab3();

            if (myChar.nClass == null || myChar.nClass.classId != 6 || myChar.vSkill == null)
            {
                return;
            }

            // 1. Ưu tiên hồi sinh đồng đội đã chết
            if (canRevive && GameScr.vParty != null && GameScr.vParty.size() > 0)
            {
                Skill reviveSkill = null;
                for (int i = 0; i < myChar.vSkill.size(); i++)
                {
                    Skill sk = myChar.vSkill.elementAt(i) as Skill;
                    if (sk != null && sk.template != null && sk.template.type == 4)
                    {
                        reviveSkill = sk;
                        break;
                    }
                }
                if (reviveSkill != null && !reviveSkill.isCooldown(100L))
                {
                    for (int i = 0; i < GameScr.vParty.size(); i++)
                    {
                        Party pt = GameScr.vParty.elementAt(i) as Party;
                        if (pt == null || pt.charId == myChar.charID)
                        {
                            continue;
                        }
                        Char mate = FindPartyMemberChar(pt);
                        if (mate == null || mate.isNhanbanz() || !isDie(mate))
                        {
                            continue;
                        }
                        if (myChar.cMP < reviveSkill.manaUse)
                        {
                            if (Char.isAMP) GameScr.gI().doUseMP();
                            if (myChar.cMP < reviveSkill.manaUse) return;
                        }
                        int rangeX = (reviveSkill.dx > 30) ? (reviveSkill.dx - 15) : 40;
                        int rangeY = (reviveSkill.dy > 30) ? (reviveSkill.dy - 15) : 40;
                        if (global::Math.abs(myChar.cx - mate.cx) > rangeX || global::Math.abs(myChar.cy - mate.cy) > rangeY)
                        {
                            Char.Move(mate.cx, mate.cy);
                            Handle.Sleep(60);
                        }
                        Service.gI().selectSkill(reviveSkill.template.id);
                        Service.gI().buffLive(mate.charID);
                        reviveSkill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                        reviveSkill.paintCanNotUseSkill = true;
                        Handle.Sleep(250);
                        return;
                    }
                }
            }

            // 2. Bám gần nhóm trưởng / thành viên còn sống & buff hỗ trợ
            if (canBuff)
            {
                Char anchor = GetGroupLeaderChar();
                bool anyLowHp = false;
                if (GameScr.vParty != null)
                {
                    for (int i = 0; i < GameScr.vParty.size(); i++)
                    {
                        Party pt = GameScr.vParty.elementAt(i) as Party;
                        if (pt == null) continue;
                        Char mate = FindPartyMemberChar(pt);
                        if (mate != null && !isDie(mate))
                        {
                            if (anchor == null && mate != myChar)
                            {
                                anchor = mate;
                            }
                            if (mate.cMaxHP > 0 && mate.cHP < mate.cMaxHP * 85 / 100)
                            {
                                anyLowHp = true;
                            }
                        }
                    }
                }
                if (anchor != null && anchor != myChar && !isDie(anchor))
                {
                    if (global::Math.abs(myChar.cx - anchor.cx) > 110 || global::Math.abs(myChar.cy - anchor.cy) > 70)
                    {
                        Char.Move(anchor.cx, anchor.cy);
                        Handle.Sleep(50);
                    }
                }
                long nowMs = mSystem.currentTimeMillis();
                int nowSec = (int)(nowMs / 1000L);
                for (int i = 0; i < myChar.vSkill.size(); i++)
                {
                    Skill sk = myChar.vSkill.elementAt(i) as Skill;
                    if (sk == null || sk.template == null || sk.template.type != 2)
                    {
                        continue;
                    }
                    int tid = sk.template.id;
                    if ((tid >= 67 && tid <= 72) || tid == 6 || tid == 15 || tid == 31)
                    {
                        continue;
                    }
                    if (sk.isCooldown(100L))
                    {
                        continue;
                    }
                    if (myChar.cMP < sk.manaUse)
                    {
                        if (Char.isAMP) GameScr.gI().doUseMP();
                        if (myChar.cMP < sk.manaUse) continue;
                    }
                    bool hasActiveEff = false;
                    if (myChar.vEff != null)
                    {
                        for (int e = 0; e < myChar.vEff.size(); e++)
                        {
                            Effect eff = myChar.vEff.elementAt(e) as Effect;
                            if (eff != null && eff.template != null && eff.template.iconId == sk.template.iconId)
                            {
                                if (eff.timeLenght - (nowSec - eff.timeStart) >= 4)
                                {
                                    hasActiveEff = true;
                                    break;
                                }
                            }
                        }
                    }
                    bool periodicTeamRefresh = (GameScr.vParty != null && GameScr.vParty.size() > 1 && nowMs - lastTeamBuffMs >= 15000L);
                    if (!hasActiveEff || anyLowHp || periodicTeamRefresh)
                    {
                        Service.gI().selectSkill(tid);
                        Service.gI().sendUseSkillMyBuff();
                        sk.lastTimeUseThisSkill = nowMs;
                        sk.paintCanNotUseSkill = true;
                        lastTeamBuffMs = nowMs;
                        Handle.Sleep(250);
                        break;
                    }
                }
            }
        }

        public override string ToString()
        {
            if (canBuff && canRevive) return "[Nhóm] Quạt Buff + HS";
            if (canBuff) return "[Nhóm] Quạt Buff";
            return "[Nhóm] Quạt HS";
        }
    }
}
