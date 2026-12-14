namespace W2.AutoX6
{
    public class TanSat : Auto
    {
        public int templateId;
        public int mobId;
        public override void Run() { }
        public void update(int templateId, int mobId = -1)
        {
            this.templateId = templateId;
            this.mobId = mobId;
        }
        public override string ToString()
        {
            if (templateId == -1) return "Tàn sát + HS lượng: " + (GameScr.HoiSinhLuong ? "Bật" : "Tắt");
            return "Tàn sát: " + Mob.MobName(templateId) + " + HS lượng: " + (GameScr.HoiSinhLuong ? "Bật" : "Tắt");
        }
    }
}