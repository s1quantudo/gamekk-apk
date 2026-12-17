using System;
using System.Collections.Generic;
namespace W4.TanSatLocal
{
    internal abstract class Auto
    {
        // Preferences are the native per-tab GameScr values already persisted by that tab.
        internal static class Actions
        {
            internal static bool reMap => GameScr.cfgReMap;
            internal static bool ChuyenMapHetBoss => GameScr.cfgChuyenMapHetBoss;
            internal static bool isDieMP => GameScr.cfgDieMP;
            internal static bool isTinhAnh => GameScr.cfgTinhAnh;
            internal static bool isThuLinh => GameScr.cfgThuLinh;
            internal static bool PriorityBoss => GameScr.cfgPriorityBoss;
            internal static bool isDanhQuai => GameScr.cfgDanhQuai;
            internal static bool HideSkill => GameScr.cfgHideSkill;
            // Root LoadAutoSettings fixes SanBoss=false; AttackParty is not a saved W option.
            internal static bool SanBoss => false;
            internal static bool AttackParty => false;
        }

        private int xMob, yMob, jdField_c_of_type_Int, jdField_d_of_type_Int;
        private readonly MyVector Quai = new MyVector();
        private readonly MyVector Nguoi = new MyVector();
        private readonly List<int> visited = new List<int>();
        private readonly Random zoneRandom = new Random();
        private long timeWaitHS, timeUseHp, timeChangeZone, lastVisitedDecay, lastTimeSelfDie;
        private bool isHoiSinh;
        protected int mapID, zoneID;
        private enum Wait { None, ZoneList, ZoneArrival, MapArrival, Revive }
        private Wait waiting;
        private int requestMap, requestZone, destination, pendingRevision;
        private long deadline;
        private bool sawReady, randomZone;
        private int[] receivedZones;

        public abstract void Run();

        protected void UseAuto()
        {
            Char myChar = Char.getMyChar();
            if (Char.isAHP && myChar.cHP < myChar.cMaxHP * Char.aHpValue / 100 && mSystem.currentTimeMillis() - timeUseHp > 2500 && myChar.statusMe != 14 && myChar.statusMe != 5 && myChar.cHP > 0)
            {
                for (int i = 0; i < myChar.arrItemBag.Length; i++)
                {
                    Item item = myChar.arrItemBag[i];
                    if (item != null && item.template.type == 16 && item.template.level <= myChar.clevel)
                    {
                        Service.gI().useItem(i);
                        timeUseHp = mSystem.currentTimeMillis();
                        break;
                    }
                }
            }
            if (Char.isAFood && myChar.statusMe != 14 && myChar.statusMe != 5 && myChar.cHP > 0)
            {
                bool hasFoodEff = false;
                for (int k = 0; k < myChar.vEff.size(); k++)
                {
                    Effect eff = (Effect)myChar.vEff.elementAt(k);
                    if (eff != null && eff.template != null && eff.template.type == 0)
                    {
                        hasFoodEff = true;
                        break;
                    }
                }
                if (!hasFoodEff)
                {
                    int foodIdx = -1;
                    for (int l = 0; l < myChar.arrItemBag.Length; l++)
                    {
                        Item item3 = myChar.arrItemBag[l];
                        if (item3 != null && item3.template != null && item3.template.type == 18)
                        {
                            if (item3.template.level == Char.aFoodValue && item3.template.level <= myChar.clevel)
                            {
                                foodIdx = l;
                                break;
                            }
                            if (foodIdx == -1 && item3.template.level <= myChar.clevel)
                            {
                                foodIdx = l;
                            }
                        }
                    }
                    if (foodIdx >= 0)
                    {
                        Service.gI().useItem(foodIdx);
                    }
                }
            }
            if (Char.isAMP && myChar.cMP < myChar.cMaxMP * Char.aMpValue / 100 && myChar.statusMe != 14 && myChar.statusMe != 5 && myChar.cHP > 0)
            {
                GameScr.gI().doUseMP();
            }
        }

        public static bool isDie(Char @char)
        {
            if (@char.cHP > 0 && @char.statusMe != 14)
            {
                return @char.statusMe == 5;
            }
            return true;
        }

        protected void c(Mob paramMob)
        {
            if (paramMob == null)
            {
                return;
            }
            int paramInt = paramMob.xFirst;
            int paramInt2 = paramMob.yFirst;
            Char myChar = Char.getMyChar();
            if (TileMap.mapID == 35)
            {
                if (paramMob.xFirst == 1428 && paramMob.yFirst == 528)
                {
                    paramInt = 1452;
                    paramInt2 = 552;
                }
                else if (paramMob.xFirst == 1284 && paramMob.yFirst == 528)
                {
                    paramInt = 1308;
                    paramInt2 = 552;
                }
                else if (paramMob.xFirst == 1836 && paramMob.yFirst == 648)
                {
                    paramInt = 1812;
                    paramInt2 = 672;
                }
            }
            else if (TileMap.mapID == 37)
            {
                if ((paramMob.xFirst == 876 || paramMob.xFirst == 900) && paramMob.yFirst == 408)
                {
                    paramInt = 900;
                    paramInt2 = 432;
                }
                else if ((paramMob.xFirst == 828 || paramMob.xFirst == 852) && paramMob.yFirst == 360)
                {
                    paramInt = 852;
                    paramInt2 = 384;
                }
                else if ((paramMob.xFirst == 924 || paramMob.xFirst == 876) && paramMob.yFirst == 624)
                {
                    paramInt = 924;
                    paramInt2 = 648;
                }
                else if ((paramMob.xFirst == 732 && paramMob.yFirst == 600) || (paramMob.xFirst == 756 && paramMob.yFirst == 576))
                {
                    paramInt = 756;
                    paramInt2 = 600;
                }
            }
            if (Char.b(paramInt, paramInt2))
            {
                xMob = jdField_c_of_type_Int;
                yMob = jdField_d_of_type_Int;
                jdField_c_of_type_Int = myChar.cx;
                jdField_d_of_type_Int = myChar.cy;
                myChar.mobFocus = paramMob;
                // Native position was sent; continue on the next eligible tab tick.
            }
            else
            {
                Char.getMyChar().mobFocus = null;
            }
        }



        protected static bool IsValidTargetMob(Mob mob, int templateId, int mobID)
        {
            if (mob == null || mob.hp <= 0 || mob.status == 0 || mob.status == 1)
            {
                return false;
            }
            if (templateId != -1 && mob.templateId != templateId)
            {
                return false;
            }
            if (mobID != -1 && mob.mobId != mobID)
            {
                return false;
            }
            if (mob.isBoss || mob.levelBoss == 3)
            {
                return Actions.PriorityBoss;
            }
            if (Actions.SanBoss && mob.levelBoss <= 0)
            {
                return false;
            }
            if (mob.levelBoss == 0 && !Actions.isDanhQuai)
            {
                return false;
            }
            if (mob.levelBoss == 1 && !Actions.isTinhAnh)
            {
                return false;
            }
            if (mob.levelBoss == 2 && !Actions.isThuLinh)
            {
                return false;
            }
            return true;
        }

        protected Mob mobMobFirst(int X, int Y, int templateID = -1, int mobID = -1)
        {
            for (int i = 0; i < GameScr.vMob.size(); i++)
            {
                Mob mob = (Mob)GameScr.vMob.elementAt(i);
                if (mob != null && mob.xFirst == X && mob.yFirst == Y && IsValidTargetMob(mob, templateID, mobID))
                {
                    return mob;
                }
            }
            EndMob();
            return null;
        }

        protected Mob Fight(int templateId, int mobID)
        {
            Char myChar = Char.getMyChar();
            if (myChar == null)
            {
                return null;
            }
            int maxFight = (myChar.myskill != null && myChar.myskill.maxFight > 1) ? myChar.myskill.maxFight : 1;
            int totalMobs = GameScr.vMob.size();
            for (int pass = 0; pass < 2; pass++)
            {
                bool requireGround = (pass == 0);
                Mob bestMob = null;
                int bestScore = int.MinValue;
                for (int i = 0; i < totalMobs; i++)
                {
                    Mob mob = (Mob)GameScr.vMob.elementAt(i);
                    if (!IsValidTargetMob(mob, templateId, mobID))
                    {
                        continue;
                    }
                    if (requireGround && !TileMap.tileTypeAt(mob.xFirst, mob.yFirst, 2))
                    {
                        continue;
                    }
                    int dist = global::W4.Math.abs(myChar.cx - mob.xFirst) + global::W4.Math.abs(myChar.cy - mob.yFirst);
                    int bossBonus = (mob.isBoss || mob.levelBoss == 3) ? 6000 : ((mob.levelBoss > 0) ? (mob.levelBoss * 2000) : 0);
                    int clusterBonus = 0;
                    if (maxFight > 1)
                    {
                        int nearCount = 0;
                        for (int k = 0; k < totalMobs && nearCount < maxFight - 1; k++)
                        {
                            if (k == i)
                            {
                                continue;
                            }
                            Mob other = (Mob)GameScr.vMob.elementAt(k);
                            if (IsValidTargetMob(other, templateId, mobID) && global::W4.Math.abs(other.xFirst - mob.xFirst) <= 100 && global::W4.Math.abs(other.yFirst - mob.yFirst) <= 50)
                            {
                                nearCount++;
                            }
                        }
                        clusterBonus = nearCount * 120;
                    }
                    int score = bossBonus + clusterBonus - dist;
                    if (bestMob == null || score > bestScore)
                    {
                        bestScore = score;
                        bestMob = mob;
                    }
                }
                if (bestMob != null)
                {
                    c(bestMob);
                    return bestMob;
                }
            }
            EndMob();
            return null;
        }

        protected void EndMob()
        {
            Char.getMyChar().mobFocus = null;
            xMob = 0;
            yMob = 0;
            jdField_c_of_type_Int = 0;
            jdField_d_of_type_Int = 0;
        }

        protected void Attack(int templateId, int mobID)
        {
            Char myChar = Char.getMyChar();
            if (myChar == null || myChar.myskill == null || myChar.isLockAttack || myChar.isLockMove || Char.isLockKey)
            {
                return;
            }
            Mob mob = myChar.mobFocus;
            if (jdField_c_of_type_Int > 0 && jdField_d_of_type_Int > 0)
            {
                mob = mobMobFirst(jdField_c_of_type_Int, jdField_d_of_type_Int, templateId, mobID);
            }
            if (mob != null && !IsValidTargetMob(mob, templateId, mobID))
            {
                mob = null;
                myChar.mobFocus = null;
            }
            if (mob == null)
            {
                mob = Fight(templateId, mobID);
            }
            if (mob != null && !IsValidTargetMob(mob, templateId, mobID))
            {
                mob = null;
                myChar.mobFocus = null;
            }
            Q(mob);
            Check(templateId, mobID);
            if (!IsValidTargetMob(mob, templateId, mobID))
            {
                return;
            }
            Skill myskill = myChar.myskill;
            int dx = myskill.dx;
            int dy = myskill.dy;
            Quai.removeAllElements();
            Nguoi.removeAllElements();
            Quai.addElement(mob);
            for (int i = 0; i < GameScr.vMob.size(); i++)
            {
                if (Quai.size() + Nguoi.size() < myskill.maxFight)
                {
                    Mob mob2 = (Mob)GameScr.vMob.elementAt(i);
                    if (mob2 != null && !mob2.Equals(mob) && IsValidTargetMob(mob2, templateId, mobID) && mob.xFirst - 100 <= mob2.xFirst && mob2.xFirst <= mob.xFirst + 100 && mob.yFirst - 50 <= mob2.yFirst && mob2.yFirst <= mob.yFirst + 50)
                    {
                        Quai.addElement(mob2);
                    }
                }
            }
            for (int j = 0; j < GameScr.vCharInMap.size(); j++)
            {
                if (Quai.size() + Nguoi.size() < myskill.maxFight)
                {
                    Char @char = (Char)GameScr.vCharInMap.elementAt(j);
                    if (@char.statusMe != 14 && @char.statusMe != 5 && @char.statusMe != 15 && !@char.isInvisible && ((myChar.cTypePk >= Char.PK_PHE1 && myChar.cTypePk <= Char.PK_PHE3 && @char.cTypePk >= Char.PK_PHE1 && @char.cTypePk <= Char.PK_PHE3 && myChar.cTypePk != @char.cTypePk) || @char.cTypePk == 3 || myChar.cTypePk == 3 || (@char.cTypePk == Char.PK_NHOM && myChar.cTypePk == Char.PK_NHOM) || (myChar.testCharId >= 0 && myChar.testCharId == @char.charID) || (myChar.killCharId >= 0 && myChar.killCharId == @char.charID)) && mob.x - dx <= @char.cx && @char.cx <= mob.x + dx && mob.y - dy <= @char.cy && @char.cy <= mob.y + dy && ((myChar.cdir == -1 && @char.cx <= myChar.cx) || (myChar.cdir == 1 && @char.cx >= myChar.cx)))
                    {
                        Nguoi.addElement(@char);
                    }
                }
            }
            if (myskill == null || myskill.isCooldown(100L))
            {
                return;
            }
            if (myChar.cMP < myskill.manaUse)
            {
                if (Actions.isDieMP)
                {
                    Die();
                }
                return;
            }
            if (myskill.template == null) return;
            bool queued = false;
            Service.gI().selectSkill(myskill.template.id);
            if (myskill.template.type == 2)
            {
                Service.gI().sendUseSkillMyBuff();
                queued = true; // Native buff send, not a damage acknowledgement.
            }
            else if (myskill.template.type == 1)
            {
                queued = Service.gI().TrySendPlayerAttack(Quai, Nguoi, 1);
            }
            if (!queued) return;
            myskill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
            myskill.paintCanNotUseSkill = true;
            if (!Actions.HideSkill && GameScr.IsTabVisible()) PaintLocal(myskill, myChar);
        }

        protected void Q(Mob mob)
        {
            Char myChar = Char.getMyChar();
            if (mob != null)
            {
                int num = (myChar.isUseLongRangeWeapon() ? (myChar.getdxSkill() + 30) : (myChar.getdxSkill() + 10));
                int num2 = (myChar.isUseLongRangeWeapon() ? (myChar.getdySkill() + 30) : (myChar.getdySkill() + 10));
                if (global::W4.Math.abs(mob.xFirst - myChar.cx) > num || global::W4.Math.abs(mob.yFirst - myChar.cy) > num2)
                {
                    c(mob);
                }
            }
        }
        protected bool containFan()
        {
            for (int i = 0; i < GameScr.vParty.size(); i++)
            {
                Party party = (Party)GameScr.vParty.elementAt(i);
                if (party != null && party.c != null && party.c.nClass.classId == 6 && !isDie(party.c))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool CanAutoRequestZone(int expectedMap)
        {
            int currentMap = TileMap.mapID;
            return currentMap == expectedMap && !TileMap.isHD(currentMap) && !GameCanvas.isLoading && !Char.ischangingMap;
        }

        private void Begin(Wait kind, int dest, int milliseconds)
        {
            waiting = kind;
            requestMap = TileMap.mapID;
            requestZone = TileMap.zoneID;
            pendingRevision = Session_ME.CombatActorRevision;
            destination = dest;
            deadline = Handle.Now + milliseconds;
            sawReady = false;
            receivedZones = null;
        }

        internal void ResetPending()
        {
            waiting = Wait.None;
            sawReady = false;
            receivedZones = null;
        }

        internal void LeavingMap()
        {
            if (waiting == Wait.ZoneList) ResetPending();
            sawReady = false;
        }

        internal void LoadedMap()
        {
            // Snapshot is decoded by this tab before marking an arrival.
            if (waiting == Wait.ZoneArrival || waiting == Wait.MapArrival || waiting == Wait.Revive) sawReady = true;
            EndMob();
        }

        internal bool AcceptZones(int[] zones)
        {
            if (waiting != Wait.ZoneList || pendingRevision != Session_ME.CombatActorRevision ||
                Handle.Now >= deadline || requestZone != TileMap.zoneID || !CanAutoRequestZone(requestMap)) return false;
            receivedZones = zones;
            return true;
        }

        private long nextZoneAfterManual;

        internal void ManualOverride(long resumeZoneAt)
        {
            // Do not issue any second request while a previously dispatched change awaits its snapshot.
            if (waiting == Wait.ZoneList) ResetPending();
            nextZoneAfterManual = resumeZoneAt;
        }

        internal bool AdvancePending(bool allowSend)
        {
            if (waiting == Wait.None) return false;
            if (pendingRevision != Session_ME.CombatActorRevision) { ResetPending(); return true; }
            long now = Handle.Now;
            switch (waiting)
            {
                case Wait.ZoneList:
                    if (!CanAutoRequestZone(requestMap) || requestZone != TileMap.zoneID ||
                        now >= deadline) { ResetPending(); return true; }
                    if (receivedZones != null && allowSend)
                    {
                        int expected = requestMap;
                        int selected = randomZone ? PickRandomZone(receivedZones) : destination;
                        bool remember = randomZone;
                        ResetPending();
                        SendZone(expected, selected, remember);
                    }
                    return true;
                case Wait.ZoneArrival:
                    if (TileMap.mapID != requestMap || TileMap.isHD(TileMap.mapID)) { ResetPending(); return true; }
                    if (sawReady && CanAutoRequestZone(requestMap) && TileMap.zoneID == destination)
                    {
                        zoneID = destination;
                        if (randomZone) visited.Add(destination);
                        timeChangeZone = now;
                        ResetPending();
                    }
                    else if (sawReady || now >= deadline) ResetPending();
                    return true;
                case Wait.MapArrival:
                    if (TileMap.isHD(TileMap.mapID) || TileMap.isHD(destination) || sawReady || now >= deadline)
                    {
                        // Existing inter-hop preference, with no blocking wait on the canvas.
                        timeNextHop = now + (mapUsingItem ? 30L : GameScr.spNextMap);
                        ResetPending();
                    }
                    return true;
                case Wait.Revive:
                    if (!isDie(Char.getMyChar()) || sawReady || now >= deadline)
                    {
                        timeWaitHS = now + 300;
                        ResetPending();
                    }
                    return true;
            }
            return false;
        }

        protected void RandomZone()
        {
            int startMap = TileMap.mapID;
            if (!CanAutoRequestZone(startMap) || Handle.Now < nextZoneAfterManual || Handle.Now - timeChangeZone < 150L) return;
            if (!Char.HasChangeZoneItem() && !ApproachZoneNpc(startMap)) return;
            OpenZoneList(startMap, true, -1);
        }

        private int PickRandomZone(int[] zones)
        {
            if (zones == null || zones.Length <= 1) return -1;
            if (visited.Count >= zones.Length - 1) visited.Clear();
            int bestZone = -1;
            for (int attempt = 0; attempt < 2 && bestZone < 0; ++attempt)
            {
                int minPlayers = int.MaxValue;
                for (int i = 0; i < zones.Length; ++i)
                {
                    if (i == TileMap.zoneID || zones[i] >= 20 || visited.Contains(i)) continue;
                    if (zones[i] < minPlayers)
                    {
                        minPlayers = zones[i];
                        bestZone = i;
                    }
                }
                if (bestZone < 0 && visited.Count > 0) visited.Clear();
                else break;
            }
            return bestZone;
        }

        private static bool ApproachZoneNpc(int expected)
        {
            Npc npc = Char.FindNpc(13);
            if (npc == null) return false;
            Char me = Char.getMyChar();
            if (global::W4.Math.abs(me.cx - npc.cx) > 22 || global::W4.Math.abs(me.cy - npc.cy) > 22)
            {
                if (!CanAutoRequestZone(expected)) return false;
                Char.Move(npc.cx, npc.cy);
            }
            return true;
        }

        private void OpenZoneList(int expected, bool choose, int zone)
        {
            if (!CanAutoRequestZone(expected)) return;
            Begin(Wait.ZoneList, zone, 1200);
            randomZone = choose;
            Service.gI().openUIZone();
        }

        private void SendZone(int expected, int zone, bool choose)
        {
            if (!CanAutoRequestZone(expected) || zone < 0 || TileMap.zoneID == zone) return;
            Begin(Wait.ZoneArrival, zone, 1500);
            randomZone = choose;
            Service.gI().requestChangeZone(zone, -1);
        }

        protected void ChuyenKhu(int zoneID)
        {
            int startMap = TileMap.mapID;
            if (!CanAutoRequestZone(startMap) || zoneID < 0 || TileMap.zoneID == zoneID ||
                Handle.Now < nextZoneAfterManual || Handle.Now - timeChangeZone < 250L) return;
            if (!Char.HasChangeZoneItem())
            {
                if (!ApproachZoneNpc(startMap)) return;
                OpenZoneList(startMap, false, zoneID);
                return;
            }
            SendZone(startMap, zoneID, false);
        }

        protected void Hoisinh(bool isWait)
        {
            long now = Handle.Now;
            if (now < timeWaitHS) return;
            if (isWait)
            {
                if (!isHoiSinh) isHoiSinh = true;
                else if (!Actions.AttackParty && containFan())
                {
                    InfoMe.addInfo("Chờ hồi sinh!");
                    isHoiSinh = false;
                    timeWaitHS = now + 200;
                    return;
                }
            }
            Char me = Char.getMyChar();
            if (!isDie(me)) return;
            Begin(Wait.Revive, -1, 5000);
            if (GameScr.HoiSinhLuong && me.luong > 0)
            {
                Service.gI().wakeUpFromDead();
                isHoiSinh = false;
            }
            else Service.gI().returnTownFromDead();
        }

        private void Die()
        {
            long now = Handle.Now;
            if (now - lastTimeSelfDie < 400L || isDie(Char.getMyChar())) return;
            lastTimeSelfDie = now;
            Service.gI().requestSelfDie();
        }

        protected void Default()
        {
            UseAuto();
            if (lastVisitedDecay == 0L) lastVisitedDecay = Handle.Now;
            int[] zones = GameScr.gI().zones;
            if (zones != null && visited.Count > 0 && Handle.Now - lastVisitedDecay >= (long)zones.Length * 1000L)
            {
                visited.RemoveAt(zoneRandom.Next(0, visited.Count - 1));
                lastVisitedDecay = Handle.Now;
            }
        }

        public void Update()
        {
            mapID = -1;
            zoneID = -1;
            visited.Clear();
            ResetPending();
            xMob = yMob = jdField_c_of_type_Int = jdField_d_of_type_Int = 0;
            timeWaitHS = timeUseHp = timeChangeZone = lastVisitedDecay = lastTimeSelfDie = timeNextHop = nextZoneAfterManual = 0;
            isHoiSinh = false;
        }

        private static readonly short[] KHA_DI_MAPS = { 1, 27, 72, 10, 17, 22, 32, 38, 43, 48 };
        private static int GetKhaDiMenuIndex(int map) => global::System.Array.IndexOf(KHA_DI_MAPS, (short)map);
        private long timeNextHop;
        private bool mapUsingItem;

        // GoMap's native planner is copied below; perform a single authorized hop, then
        // wait for this tab's ready snapshot instead of sleeping on the Unity thread.
        protected void Go(int mapID, int zone = -1, int cx = -1, int cy = -1)
        {
            int current = TileMap.mapID;
            if (!CanAutoRequestZone(current) || TileMap.isHD(mapID)) return;
            if (mapID <= -1) this.mapID = current;
            if (zone <= -2) zoneID = TileMap.zoneID;
            if (current != mapID && mapID >= 0)
            {
                if (Handle.Now >= timeNextHop) StartNextHop(mapID);
                return;
            }
            if (zone == -1) RandomZone();
            else if (zone > -1 && TileMap.zoneID != zone) ChuyenKhu(zone);
        }

        private void StartNextHop(int mapGo)
        {
            short from = TileMap.mapID;
            if (!CanAutoRequestZone(from) || TileMap.isHD(mapGo)) return;
            int encoded;
            int next;
            if (!PlanHop(mapGo, out encoded, out next)) { timeNextHop = Handle.Now + 10000; return; }
            if (!CanAutoRequestZone(from) || TileMap.isHD(next)) return;
            mapUsingItem = encoded < 0 && ((encoded >> 24) & 0x7F) == 0x7F;
            Begin(Wait.MapArrival, next, mapUsingItem ? 3000 : 10000);
            if (!SendHop(encoded, next, from)) ResetPending();
        }

        private static bool PlanHop(int mapGo, out int encoded, out int destination)
        {
            encoded = destination = -1;
            short num = TileMap.mapID;
            short[][] at2Short = TileMap.at2Short;
            if (at2Short == null || mapGo < 0 || mapGo >= at2Short.Length || mapGo == num ||
                TileMap.isHD(num) || TileMap.isHD(mapGo)) return false;
            bool[] atBool = new bool[at2Short.Length];
            int[] atInt = new int[at2Short.Length];
            short[] atShort = new short[at2Short.Length];
            Char me = Char.getMyChar();
            int idx37 = Char.FindValidBagItemIndex(37);
            bool canUseVHKDL = me != null && me.isHuman && me.cHP > 0 && me.statusMe != 14 && me.statusMe != 5 &&
                !TileMap.IsNotChangeMapByItem(num) && idx37 >= 0;
            int direct = GetKhaDiMenuIndex(mapGo);
            if (canUseVHKDL && direct >= 0)
            {
                encoded = num | int.MinValue | (0x7F << 24) | ((direct & 0xF) << 20);
                destination = mapGo;
                return true;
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
                    bool flag = TileMap.isTruong(num3);
                    short[] array = at2Short[num3] ?? global::System.Array.Empty<short>();
                    foreach (short num4 in array)
                    {
                        if (TileMap.isHD(num4) || !atBool[num4])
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
                        if (flag2 && (!flag || !TileMap.isTruong(num4) || Char.getMyChar().ctaskId >= 9) && (atInt[num4] == -1 || atInt[num4] > atInt[num3] + 1))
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
                    if (flag && taskOrder != null && taskOrder.mapId >= 0 && !TileMap.isHD(taskOrder.mapId) && taskOrder.mapId < atBool.Length && atBool[taskOrder.mapId] && (atInt[taskOrder.mapId] == -1 || atInt[taskOrder.mapId] > atInt[num3] + 1))
                    {
                        atInt[taskOrder.mapId] = atInt[num3] + 1;
                        atShort[taskOrder.mapId] = num3;
                        usedKhaDi[taskOrder.mapId] = false;
                    }
                    if (flag)
                    {
                        int num5 = (TileMap.cj ? 98 : 104);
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
                    if (TileMap.isLang(num7))
                    {
                        if (TileMap.isLang(num6))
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
                    else if (TileMap.isTruong(num7))
                    {
                        if (TileMap.isTruong(num6))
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
                                    num7 = num7 | int.MinValue | 0x19000000 | ((TileMap.ci + 2 << 20) & 0xF00000) | 0x10000;
                                    break;
                                case 98:
                                    num7 = num7 | int.MinValue | 0x19000000 | ((TileMap.ci + 2 << 20) & 0xF00000);
                                    break;
                                case 94:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x20000;
                                    break;
                                case 114:
                                    num7 = num7 | int.MinValue | 0x200000 | 0x40000;
                                    break;
                                case 113:
                                    num7 = num7 | int.MinValue | 0x19000000 | ((TileMap.ci + 3 << 20) & 0xF00000);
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
            if (myVector == null || myVector.size() < 2) return false;
            encoded = (int)myVector.elementAt(0);
            destination = (int)myVector.elementAt(1) & 0xFFFF;
            return !TileMap.isHD(destination);
        }

        private static bool SendHop(int num12, int num11, int expectedMap)
        {
            if (!CanAutoRequestZone(expectedMap) || TileMap.isHD(num11)) return false;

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

                        Service.gI().useItemChangeMap(idx37Now, (num12 >> 20) & 0xF);
                    }
                    else
                    {
                        Npc destinationNpc = Char.FindNpc(actionType);
                        if (destinationNpc == null) return false;
                        Char.Move(destinationNpc.cx, destinationNpc.cy);
                        if (!CanAutoRequestZone(expectedMap)) return false;
                        Char.getMyChar().npcFocus = destinationNpc;
                        Service.gI().menu(-1, actionType, (num12 >> 20) & 0xF, (num12 >> 16) & 0xF);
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
                    for (int m = 0; m < TileMap.at2Short[num12].Length; m++)
                    {
                        if (TileMap.at2Short[num12][m] == num11)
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
                    if (num13 >= TileMap.vGo.size()) return false; TileMap.NM(num13);
                }
                else if (GameScr.vNpc.size() > 0 && (npc = GameScr.vNpc.elementAt(0) as Npc) != null && npc.statusMe != 15)
                {
                    Char.Move(npc.cx, npc.cy);
                    if (!CanAutoRequestZone(expectedMap)) return false;
                    Char.getMyChar().npcFocus = npc;
                    Service.gI().requestItem(npc.template.npcTemplateId);
                    Service.gI().menu(-1, npc.template.npcTemplateId, 0, 0);
                    Service.gI().getTask(npc.template.npcTemplateId, 0, 0);
                }
                else return false;
            return true;
        }
        protected void Check(int templateId, int mobID)
        {
            if (TileMap.isHD(TileMap.mapID)) return;
            bool flag = false;
            for (int i = 0; i < GameScr.vMob.size(); i++)
            {
                Mob mob = (Mob)GameScr.vMob.elementAt(i);
                if (IsValidTargetMob(mob, templateId, mobID))
                {
                    flag = true;
                    break;
                }
            }
            if (!flag && Actions.ChuyenMapHetBoss)
            {
                RandomZone();
            }

        }

        public void PickByTab3()
        {
            if (Char.isANoPick || (!Char.isAPickYen && !Char.isAPickNL))
            {
                return;
            }
            Char myChar = Char.getMyChar();
            if (myChar == null)
            {
                return;
            }
            bool bagFull = GameScr.gI().isBagFull();
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < GameScr.vItemMap.size(); i++)
            {
                ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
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
                if (!Char.shouldPickItemMap(itemMap))
                {
                    continue;
                }
                if (global::W4.Math.abs(itemMap.x - myChar.cx) <= 150 && global::W4.Math.abs(itemMap.y - myChar.cy) <= 150)
                {
                    if (global::W4.Math.abs(itemMap.x - myChar.cx) > 22 || global::W4.Math.abs(itemMap.y - myChar.cy) > 22)
                    {
                        Char.Move(itemMap.x, itemMap.y);
                        myChar.itemFocus = itemMap;
                    }
                    itemMap.lastPickRequestTime = now;
                    Service.gI().pickItem(itemMap.itemMapID);
                    break;
                }
            }
        }

        private void PaintLocal(Skill skill, Char actor)
        {
            if (skill.template == null || GameScr.sks == null || skill.template.id < 0 ||
                skill.template.id >= GameScr.sks.Length || GameScr.sks[skill.template.id] == null) return;
            actor.setAutoSkillPaint(GameScr.sks[skill.template.id], 0, true);
            actor.effPaints = null;
            if (actor.skillPaint == null || GameScr.efs == null) return;
            int idx = actor.skillPaint.effId - 1;
            if (idx < 0 || idx >= GameScr.efs.Length) return;
            int nm = Quai.size(), np = Nguoi.size();
            actor.effPaints = new EffectPaint[nm + np];
            for (int i = 0; i < nm; ++i)
                actor.effPaints[i] = new EffectPaint { effCharPaint = GameScr.efs[idx], eMob = Quai.elementAt(i) as Mob };
            for (int i = 0; i < np; ++i)
                actor.effPaints[nm + i] = new EffectPaint { effCharPaint = GameScr.efs[idx], eChar = Nguoi.elementAt(i) as Char };
            if (actor.effPaints.Length <= 1) return;
            EffectPaint first = actor.effPaints[0];
            EPosition origin = first.eMob != null ? new EPosition(first.eMob.x, first.eMob.y) : new EPosition(first.eChar.cx, first.eChar.cy);
            MyVector lines = new MyVector();
            for (int i = 1; i < actor.effPaints.Length && i <= 6; ++i)
            {
                EffectPaint effect = actor.effPaints[i];
                if (effect.eMob != null) lines.addElement(new EPosition(effect.eMob.x, effect.eMob.y));
                else if (effect.eChar != null) lines.addElement(new EPosition(effect.eChar.cx, effect.eChar.cy));
            }
            Lightning.addLight(lines, origin, isContinue: true, actor.getClassColor());
        }

    }
}
