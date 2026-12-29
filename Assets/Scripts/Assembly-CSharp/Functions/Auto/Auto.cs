using System;
namespace Functions.Auto
{
    public abstract class Auto
    {

    public sealed class __TabState
    {
        public MyVector Quai;
        public MyVector Nguoi;
        public bool isHoiSinh;
        public long thoigian;
    }

    private static void _InitTabState(__TabState s)
    {
            Quai = new MyVector();
            Nguoi = new MyVector();

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_Auto;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_Auto = s;
                _InitTabState(s);
            }
            return s;
        }
    }
        public class Actions
        {

    public sealed class __TabState
    {
        public bool reMap;
        public bool isBuff;
        public bool TanSatMapTrong;
        public bool ChuyenMapHetBoss;
        public bool AttackParty;
        public bool isDieMP;
        public bool isTinhAnh;
        public bool isThuLinh;
        public bool PriorityBoss;
        public bool isDanhQuai;
        public bool DongBang;
        public bool PriorityPlayer;
        public bool SanBoss;
        public bool HideSkill;
    }

    private static void _InitTabState(__TabState s)
    {
        s.TanSatMapTrong = true;
        s.ChuyenMapHetBoss = true;
        s.isDieMP = true;
        s.isTinhAnh = true;
        s.isThuLinh = true;
        s.PriorityBoss = false;
        s.isDanhQuai = true;
        s.DongBang = false;
        s.PriorityPlayer = false;
        s.SanBoss = false;
        s.HideSkill = false;
                reMap = true;

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_Auto_Actions;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_Auto_Actions = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref bool reMap => ref _S.reMap;
    public static ref bool isBuff => ref _S.isBuff;
    public static ref bool TanSatMapTrong => ref _S.TanSatMapTrong;
    public static ref bool ChuyenMapHetBoss => ref _S.ChuyenMapHetBoss;
    public static ref bool AttackParty => ref _S.AttackParty;
    public static ref bool isDieMP => ref _S.isDieMP;
    public static ref bool isTinhAnh => ref _S.isTinhAnh;
    public static ref bool isThuLinh => ref _S.isThuLinh;
    public static ref bool PriorityBoss => ref _S.PriorityBoss;
    public static ref bool isDanhQuai => ref _S.isDanhQuai;
    public static ref bool DongBang => ref _S.DongBang;
    public static ref bool PriorityPlayer => ref _S.PriorityPlayer;
    public static ref bool SanBoss => ref _S.SanBoss;
    public static ref bool HideSkill => ref _S.HideSkill;
        }

        public int xMob;

        public int yMob;

        public int jdField_c_of_type_Int;

        public int jdField_d_of_type_Int;
    public static ref MyVector Quai => ref _S.Quai;
    public static ref MyVector Nguoi => ref _S.Nguoi;

        public Auto T;

        public long timeWaitHS;
    public static ref bool isHoiSinh => ref _S.isHoiSinh;

        public int mapID;

        public int zoneID;

        public bool isGroup;

        public bool isTaThuGroup;

        public long timecall;

        public long timeUseHp;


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
                Handle.Sleep(20);
            }
            else
            {
                Char.getMyChar().mobFocus = null;
            }
        }

        protected bool IsGroupMember()
        {
            return isGroup && GameScr.vParty != null && GameScr.vParty.size() > 0 && !Handle.IsCurrentPartyLeader();
        }

        protected Char GetGroupLeaderChar()
        {
            if (GameScr.vParty == null || GameScr.vParty.size() <= 0)
            {
                return null;
            }
            Party leaderPt = GameScr.vParty.elementAt(0) as Party;
            if (leaderPt == null)
            {
                return null;
            }
            if (leaderPt.c != null)
            {
                return leaderPt.c;
            }
            Char byId = GameScr.findCharInMap(leaderPt.charId);
            if (byId != null)
            {
                leaderPt.c = byId;
                return byId;
            }
            string leaderNorm = Handle.NormalizePartyName(leaderPt.name);
            if (!string.IsNullOrEmpty(leaderNorm) && GameScr.vCharInMap != null)
            {
                for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                {
                    Char ch = GameScr.vCharInMap.elementAt(i) as Char;
                    if (ch != null && string.Equals(Handle.NormalizePartyName(ch.cName), leaderNorm, StringComparison.OrdinalIgnoreCase))
                    {
                        leaderPt.c = ch;
                        return ch;
                    }
                }
            }
            return null;
        }

        protected static bool IsValidTargetMob(Mob mob, int templateId, int mobID, bool allowBoss = false)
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
                return allowBoss || Actions.PriorityBoss;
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
                if (mob != null && mob.xFirst == X && mob.yFirst == Y && IsValidTargetMob(mob, templateID, mobID, isTaThuGroup))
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
            int refX = myChar.cx;
            int refY = myChar.cy;
            Mob leaderFocus = null;
            if (IsGroupMember())
            {
                myChar.charFocus = null;
                Char leader = GetGroupLeaderChar();
                if (leader == null)
                {
                    EndMob();
                    return null;
                }
                refX = leader.cx;
                refY = leader.cy;
                leaderFocus = leader.mobFocus;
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
                    if (!IsValidTargetMob(mob, templateId, mobID, isTaThuGroup))
                    {
                        continue;
                    }
                    if (requireGround && !TileMap.tileTypeAt(mob.xFirst, mob.yFirst, 2))
                    {
                        continue;
                    }
                    int dist = Math.abs(refX - mob.xFirst) + Math.abs(refY - mob.yFirst);
                    int bossBonus = (mob.isBoss || mob.levelBoss == 3) ? 6000 : ((mob.levelBoss > 0) ? (mob.levelBoss * 2000) : 0);
                    int leaderBonus = (leaderFocus != null && mob == leaderFocus) ? 1500 : 0;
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
                            if (IsValidTargetMob(other, templateId, mobID, isTaThuGroup) && Math.abs(other.xFirst - mob.xFirst) <= 100 && Math.abs(other.yFirst - mob.yFirst) <= 50)
                            {
                                nearCount++;
                            }
                        }
                        clusterBonus = nearCount * 120;
                    }
                    int score = bossBonus + leaderBonus + clusterBonus - dist;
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
            if (mob != null && !IsValidTargetMob(mob, templateId, mobID, isTaThuGroup))
            {
                mob = null;
                myChar.mobFocus = null;
            }
            if (mob == null)
            {
                mob = Fight(templateId, mobID);
            }
            if (mob != null && !IsValidTargetMob(mob, templateId, mobID, isTaThuGroup))
            {
                mob = null;
                myChar.mobFocus = null;
            }
            Q(mob);
            Check(templateId, mobID);
            if (!IsValidTargetMob(mob, templateId, mobID, isTaThuGroup))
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
                    if (mob2 != null && !mob2.Equals(mob) && IsValidTargetMob(mob2, templateId, mobID, isTaThuGroup) && mob.xFirst - 100 <= mob2.xFirst && mob2.xFirst <= mob.xFirst + 100 && mob.yFirst - 50 <= mob2.yFirst && mob2.yFirst <= mob.yFirst + 50)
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
                    Handle.Die();
                }
                return;
            }
            Service.gI().selectSkill(myskill.template.id);
            if (myskill.template.type == 2)
            {
                Service.gI().sendUseSkillMyBuff();
            }
            else if (myskill.template.type == 1)
            {
                Service.gI().sendPlayerAttack(Quai, Nguoi, 1);
            }
            if (!Actions.HideSkill)
            {
                myskill.Paint();
            }
            else
            {
                myskill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                myskill.paintCanNotUseSkill = true;
            }
        }

        protected void Q(Mob mob)
        {
            Char myChar = Char.getMyChar();
            if (mob != null)
            {
                int num = (myChar.isUseLongRangeWeapon() ? (myChar.getdxSkill() + 30) : (myChar.getdxSkill() + 10));
                int num2 = (myChar.isUseLongRangeWeapon() ? (myChar.getdySkill() + 30) : (myChar.getdySkill() + 10));
                if (Math.abs(mob.xFirst - myChar.cx) > num || Math.abs(mob.yFirst - myChar.cy) > num2)
                {
                    c(mob);
                }
            }
        }

        protected void Hoisinh(bool isWait)
        {
            if (isWait)
            {
                if (!isHoiSinh)
                {
                    if (mSystem.currentTimeMillis() - timeWaitHS < 200)
                    {
                        return;
                    }
                    isHoiSinh = true;
                }
                else if (!Actions.AttackParty && containFan())
                {
                    Handle.Paint("Chờ hồi sinh!");
                    isHoiSinh = false;
                    timeWaitHS = mSystem.currentTimeMillis();
                    return;
                }
            }
            if (GameScr.HoiSinhLuong && isDie(Char.getMyChar()) && Char.getMyChar().luong >= GameScr.ResolveReviveLuongCost())
            {
                Service.gI().wakeUpFromDead();
                isHoiSinh = false;
                long waitEnd = mSystem.currentTimeMillis() + 1200L;
                while (Handle.DkChay && Handle.T == this && mSystem.currentTimeMillis() < waitEnd)
                {
                    Char cur = Char.getMyChar();
                    if (cur != null && !isDie(cur) && !Char.isLockKey)
                    {
                        break;
                    }
                    Handle.Sleep(25);
                }
            }
            else
            {
                Service.gI().returnTownFromDead();
                TileMap.LockMap(5000);
                Handle.Sleep(300);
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

        protected void Default()
        {
            UseAuto();
            try
            {
                if (Handle.w == 0L)
                {
                    Handle.w = mSystem.currentTimeMillis();
                }
                if (mSystem.currentTimeMillis() - Handle.w >= (long)GameScr.gI().zones.Length * 1000L && Handle.s.size() > 0)
                {
                    Handle.s.removeElementAt(new Random().Next(0, Handle.s.size() - 1));
                    Handle.w = mSystem.currentTimeMillis();
                }
            }
            catch (Exception)
            {
            }
        }

        // Only the root Auto worker uses this; the manual zone action and map doors do not.
        private static bool CanAutoRequestZone(int expectedMap)
        {
            int currentMap = TileMap.mapID;
            return currentMap == expectedMap && !TileMap.isHD(currentMap) && !GameCanvas.isLoading && !Char.ischangingMap;
        }
        
        protected void RandomZone()
        {
            if (IsGroupMember())
            {
                return;
            }
            int startMap = TileMap.mapID;
            if (!CanAutoRequestZone(startMap)) return;
            if (mSystem.currentTimeMillis() - Handle.timeChangeZone < 150L)
            {
                return;
            }
            if (!Char.HasChangeZoneItem())
            {
                Npc npc = Char.FindNpc(13);
                if (npc == null)
                {
                    return;
                }
                if (Math.abs(Char.getMyChar().cx - npc.cx) > 22 || Math.abs(Char.getMyChar().cy - npc.cy) > 22)
                {
                    if (!CanAutoRequestZone(startMap)) return;
                    Char.Move(npc.cx, npc.cy);
                }
            }
            if (!CanAutoRequestZone(startMap)) return;
            Clock.isAutoZoneRequest = true;
            try
            {
                Clock.BeginWaitZone();
                if (!CanAutoRequestZone(startMap)) return;
                Service.gI().openUIZone();
                Clock.WaitZone(1200);
            }
            finally
            {
                Clock.HuyLockZone();
                Clock.isAutoZoneRequest = false;
            }
            if (!CanAutoRequestZone(startMap)) return;
            int[] zones = GameScr.gI().zones;
            if (zones == null || zones.Length <= 1)
            {
                return;
            }
            if (Handle.s.size() >= zones.Length - 1)
            {
                Handle.s.removeAllElements();
            }
            int bestZone = -1;
            for (int attempt = 0; attempt < 2 && bestZone < 0; attempt++)
            {
                int minPlayers = int.MaxValue;
                for (int i = 0; i < zones.Length; i++)
                {
                    if (i == TileMap.zoneID)
                    {
                        continue;
                    }
                    int num = zones[i];
                    if (num >= 20)
                    {
                        continue;
                    }
                    bool visited = false;
                    for (int j = 0; j < Handle.s.size(); j++)
                    {
                        if (i == (int)Handle.s.elementAt(j))
                        {
                            visited = true;
                            break;
                        }
                    }
                    if (!visited && num < minPlayers)
                    {
                        minPlayers = num;
                        bestZone = i;
                    }
                }
                if (bestZone < 0 && Handle.s.size() > 0)
                {
                    Handle.s.removeAllElements();
                }
                else
                {
                    break;
                }
            }
            if (bestZone >= 0)
            {
                if (!CanAutoRequestZone(startMap)) return;
                Service.gI().requestChangeZone(bestZone, -1);
                if (TileMap.mapID != startMap || TileMap.isHD(TileMap.mapID)) return;
                if (TileMap.zoneID != bestZone)
                {
                    TileMap.LockMap(1500);
                }
                if (TileMap.zoneID == bestZone)
                {
                    zoneID = bestZone;
                    Handle.s.addElement(bestZone);
                    Handle.timeChangeZone = mSystem.currentTimeMillis();
                    if (isGroup && Handle.IsCurrentPartyLeader())
                    {
                        Handle.BroadcastPartyZoneChange(bestZone);
                    }
                }
            }
        }


        protected void Go(int mapID, int zone = -1, int cx = -1, int cy = -1)
        {
            if (TileMap.isHD(TileMap.mapID) || TileMap.isHD(mapID)) return;
            if (mapID <= -1)
            {
                this.mapID = TileMap.mapID;
            }
            if (zone <= -2)
            {
                zoneID = TileMap.zoneID;
            }
            if (TileMap.mapID != mapID && mapID >= 0)
            {
                try
                {
                    if (!TileMap.GoMap(mapID))
                    {
                        return;
                    }
                }
                catch (Exception)
                {
                    return;
                }
            }
            if (TileMap.isHD(TileMap.mapID)) return;
            if (zone == -1)
            {
                RandomZone();
            }
            else if (zone > -1 && TileMap.zoneID != zone)
            {
                ChuyenKhu(zone);
            }
        }

        protected void ChuyenKhu(int zoneID)
        {
            int startMap = TileMap.mapID;
            if (!CanAutoRequestZone(startMap)) return;
            if (zoneID < 0 || TileMap.zoneID == zoneID)
            {
                return;
            }
            if (mSystem.currentTimeMillis() - Handle.timeChangeZone < 250L)
            {
                return;
            }
            if (!Char.HasChangeZoneItem())
            {
                Npc npc = Char.FindNpc(13);
                if (npc == null)
                {
                    return;
                }
                if (Math.abs(Char.getMyChar().cx - npc.cx) > 22 || Math.abs(Char.getMyChar().cy - npc.cy) > 22)
                {
                    if (!CanAutoRequestZone(startMap)) return;
                    Char.Move(npc.cx, npc.cy);
                }
                if (!CanAutoRequestZone(startMap)) return;
                Clock.isAutoZoneRequest = true;
                try
                {
                    Clock.BeginWaitZone();
                    if (!CanAutoRequestZone(startMap)) return;
                    Service.gI().openUIZone();
                    Clock.WaitZone(1200);
                }
                finally
                {
                    Clock.HuyLockZone();
                    Clock.isAutoZoneRequest = false;
                }
            }
            if (!CanAutoRequestZone(startMap)) return;
            Service.gI().requestChangeZone(zoneID, -1);
            if (TileMap.mapID != startMap || TileMap.isHD(TileMap.mapID)) return;
            if (TileMap.zoneID != zoneID)
            {
                TileMap.LockMap(1500);
            }
            if (TileMap.zoneID == zoneID)
            {
                this.zoneID = zoneID;
                Handle.timeChangeZone = mSystem.currentTimeMillis();
            }
        }
        protected static bool checkChar()
        {
            return Char.getMyChar().cHP <= 0 || Char.getMyChar().statusMe == 14 || Char.getMyChar().statusMe == 5;
        }
        public void Update()
        {
            mapID = -1;
            zoneID = -1;
            isGroup = false;
            isTaThuGroup = false;
            Handle.s.removeAllElements();
        }

        protected void Check(int templateId, int mobID)
        {
            if (TileMap.isHD(TileMap.mapID) || IsGroupMember()) return;
            bool flag = false;
            for (int i = 0; i < GameScr.vMob.size(); i++)
            {
                Mob mob = (Mob)GameScr.vMob.elementAt(i);
                if (IsValidTargetMob(mob, templateId, mobID, isTaThuGroup))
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

        public void PickItemNv()
        {
            if (Char.isNoAutoPickBossZone())
            {
                return;
            }
            for (int i = 0; i < GameScr.vItemMap.size(); i++)
            {
                ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
                if (itemMap != null && itemMap.template.isVatPhamNhiemVu())
                {
                    if (Math.abs(itemMap.x - Char.getMyChar().cx) > 22 || Math.abs(itemMap.y - Char.getMyChar().cy) > 22)
                    {
                        Char.Move(itemMap.x, itemMap.y);
                    }
                    Service.gI().pickItem(itemMap.itemMapID);
                    Handle.Sleep(1000);
                    break;
                }
            }
        }

        public void PickByTab3()
        {
            if (Char.isNoAutoPickBossZone())
            {
                return;
            }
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
                if (Math.abs(itemMap.x - myChar.cx) <= 150 && Math.abs(itemMap.y - myChar.cy) <= 150)
                {
                    if (Math.abs(itemMap.x - myChar.cx) > 22 || Math.abs(itemMap.y - myChar.cy) > 22)
                    {
                        Char.Move(itemMap.x, itemMap.y);
                        myChar.itemFocus = itemMap;
                    }
                    itemMap.lastPickRequestTime = now;
                    Service.gI().pickItem(itemMap.itemMapID);
                    ItemMap.s(250);
                    break;
                }
            }
        }

        public void PickDa()
        {
            if (Char.isNoAutoPickBossZone())
            {
                return;
            }
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < GameScr.vItemMap.size(); i++)
            {
                ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
                if (itemMap != null && itemMap.template != null && itemMap.status != 2 && itemMap.template.id == 11 && (!itemMap.isWait || itemMap.isNoMyItem()) && now - itemMap.lastPickRequestTime >= 500L)
                {
                    if (Math.abs(itemMap.x - Char.getMyChar().cx) > 22 || Math.abs(itemMap.y - Char.getMyChar().cy) > 22)
                    {
                        Char.Move(itemMap.x, itemMap.y);
                        Char.getMyChar().itemFocus = itemMap;
                    }
                    itemMap.lastPickRequestTime = now;
                    Service.gI().pickItem(itemMap.itemMapID);
                    ItemMap.s(250);
                    break;
                }
            }
        }
    public static ref long thoigian => ref _S.thoigian;
        public void PickItem(int itemID)
        {
            if (!GameScr.HutVatPham || Char.isNoAutoPickBossZone())
            {
                return;
            }
            try
            {
                if (mSystem.currentTimeMillis() - thoigian > 1000)
                {
                    for (int i = 0; i < GameScr.vItemMap.size(); i++)
                    {
                        ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);

                        if (itemMap.template.id == itemID)
                        {
                            Service.gI().pickItem(itemMap.itemMapID);
                            thoigian = mSystem.currentTimeMillis();

                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }
        public void PickHpMp()
        {
            if (Char.isNoAutoPickBossZone())
            {
                return;
            }
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < GameScr.vItemMap.size(); i++)
            {
                ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
                if (itemMap != null && itemMap.template != null && itemMap.status != 2 && (itemMap.template.type == 16 || itemMap.template.type == 17) && (!itemMap.isWait || itemMap.isNoMyItem()) && now - itemMap.lastPickRequestTime >= 500L)
                {
                    if (Math.abs(itemMap.x - Char.getMyChar().cx) <= 150)
                    {
                        Char.Move(itemMap.x, itemMap.y);
                        Char.getMyChar().itemFocus = itemMap;
                    }
                    itemMap.lastPickRequestTime = now;
                    Service.gI().pickItem(itemMap.itemMapID);
                    ItemMap.s(250);
                    break;
                }
            }
        }

        public void PickNlsk()
        {
            if (Char.isNoAutoPickBossZone())
            {
                return;
            }
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < GameScr.vItemMap.size(); i++)
            {
                ItemMap itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
                if (itemMap != null && itemMap.template != null && itemMap.status != 2 && (itemMap.template.type == 27 || itemMap.template.id == 12) && (!itemMap.isWait || itemMap.isNoMyItem()) && now - itemMap.lastPickRequestTime >= 500L)
                {
                    if (Math.abs(itemMap.x - Char.getMyChar().cx) <= 150)
                    {
                        Char.Move(itemMap.x, itemMap.y);
                        Char.getMyChar().itemFocus = itemMap;
                    }
                    itemMap.lastPickRequestTime = now;
                    Service.gI().pickItem(itemMap.itemMapID);
                    ItemMap.s(250);
                    break;
                }
            }
        }
    }
}