namespace Functions.Auto
{
    public class TanSat : Auto
    {
        public int templateId;

        public int mobId;

        private int caveRunVersion;
        internal int CaveRunVersion => global::System.Threading.Volatile.Read(ref caveRunVersion);

        public override void Run()
        {
            if (!global::GameKK.CaveRouting.CaveRoute.IsCave(TileMap.mapID) || Auto.isDie(Char.getMyChar()))
            {
                RunFarm();
                return;
            }
            CaveFarmPort port = CaveFarmPort.Local;
            if (TileMap.mapID == 116 && !port.AllowsWaveFarm(this)) return;
            if (port.Holds(this)) return;
            lock (port.Gate)
            {
                if (!port.Holds(this)) RunFarm();
            }
        }
        private void RunFarm()
        {
            if (Auto.isDie(Char.getMyChar()))
            {
                Hoisinh(isWait: true);
                return;
            }
            if ((Actions.reMap || isGroup) && !TileMap.isHD(TileMap.mapID) && !TileMap.isHD(mapID) &&
                (TileMap.mapID != mapID || (zoneID >= 0 && TileMap.zoneID != zoneID)))
            {
                Go(mapID, zoneID);
                return;
            }

            Default();
            PickByTab3();
            Attack(templateId, mobId);
        }

        public override string ToString()
        {
            string prefix = isGroup ? (isTaThuGroup ? "[Nhóm TT] " : "[Nhóm] ") : "";
            if (templateId == -1)
            {
                return prefix + "Tàn sát + HS lượng: " + (GameScr.HoiSinhLuong ? "Bật" : "Tắt");
            }
            return prefix + "Tàn sát: " + Mob.MobName(templateId) + " + HS lượng: " + (GameScr.HoiSinhLuong ? "Bật" : "Tắt");
        }

        public void update(int temlpateId, int mobId = -1)
        {
            global::System.Threading.Interlocked.Increment(ref caveRunVersion);
            Update();
            zoneID = TileMap.zoneID;
            mapID = TileMap.mapID;
            templateId = temlpateId;
            this.mobId = mobId;
        }
    }
}