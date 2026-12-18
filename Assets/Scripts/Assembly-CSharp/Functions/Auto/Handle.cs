using System;
using System.IO;

using System.Text;
using System.Threading;

using UnityEngine;

namespace Functions.Auto
{
    public class Handle
    {

    public sealed class __TabState
    {
        public int dem;
        public int count;
        public Thread GetThread;
        public ThreadStart GetthreadStart;
        public Auto T;
        public bool DkChay;
        public TanSat tanSat;
        public long timeAutouse;
        public long w;
        public MyVector s;
        public long timeChangeZone;
        public int demTask;
        public AutoNVHN autoNVHN;
        public AutoTimBoss autoTimBoss;
        public AutoPKBoss autoPKBoss;
        public int ccc;
        public int CharIDSave;
        public bool isHackGiay;
        public int HackGiay;
        public MyVector vCharInMap;
        public MyVector vItemMap;
        public bool FirstZone;
        public bool bagshort;
        public int test;
        public MyVector Item;
        public long timeDo;
        public bool acUse;
        public bool isAutoSellItem;
        public long lastimeAutoDel;
        public int SpNextMap;
        public short[] arrItemDell;
        public long statYenStart;
        public long statYenTime;
        public long statExpStart;
        public long statExpTime;
        public System.Collections.Generic.Dictionary<short, int[]> origSkillRanges;
        public System.Collections.Generic.Queue<string> pendingPaintQueue;
        public int runToken;
        public long lastTimeSelfDie;
    }

    private static void _InitTabState(__TabState __ts)
    {
        __ts.isHackGiay = true;
        __ts.HackGiay = 8;
        __ts.isAutoSellItem = false;
        __ts.lastimeAutoDel = 0;
        __ts.arrItemDell = new short[120];
        __ts.statYenStart = -1L;
        __ts.statYenTime = 0L;
        __ts.statExpStart = -1L;
        __ts.statExpTime = 0L;
        __ts.origSkillRanges = new System.Collections.Generic.Dictionary<short, int[]>();
        __ts.pendingPaintQueue = new System.Collections.Generic.Queue<string>();
        __ts.runToken = 0;
            Item = new MyVector();
            SpNextMap = 200;
            test = 23123213;
            autoNVHN = new AutoNVHN();
            autoTimBoss = new AutoTimBoss();
            autoPKBoss = new AutoPKBoss();
            tanSat = new TanSat();
            __ts.s = new MyVector();
            for (int i = 0; i < arrItemDell.Length; ++i)
            {
                arrItemDell[i] = -1;
            }

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_Handle;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_Handle = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref int dem => ref _S.dem;
    public static ref int count => ref _S.count;
    public static ref Thread GetThread => ref _S.GetThread;
    public static ref ThreadStart GetthreadStart => ref _S.GetthreadStart;
    public static ref Auto T => ref _S.T;
    public static ref bool DkChay => ref _S.DkChay;
    public static ref TanSat tanSat => ref _S.tanSat;
    public static ref long timeAutouse => ref _S.timeAutouse;
    public static ref long w => ref _S.w;
    public static ref MyVector s => ref _S.s;
    public static ref long timeChangeZone => ref _S.timeChangeZone;
    public static ref int demTask => ref _S.demTask;
    public static ref AutoNVHN autoNVHN => ref _S.autoNVHN;
    public static ref AutoTimBoss autoTimBoss => ref _S.autoTimBoss;
    public static ref AutoPKBoss autoPKBoss => ref _S.autoPKBoss;
    public static ref int ccc => ref _S.ccc;
    public static ref int CharIDSave => ref _S.CharIDSave;
    public static ref bool isHackGiay => ref _S.isHackGiay;
    public static ref int HackGiay => ref _S.HackGiay;
    public static ref MyVector vCharInMap => ref _S.vCharInMap;
    public static ref MyVector vItemMap => ref _S.vItemMap;
    public static ref bool FirstZone => ref _S.FirstZone;
    public static ref bool bagshort => ref _S.bagshort;
    public static ref int test => ref _S.test;
    public static ref MyVector Item => ref _S.Item;
    public static ref long timeDo => ref _S.timeDo;
    public static ref bool acUse => ref _S.acUse;
    public static ref bool isAutoSellItem => ref _S.isAutoSellItem;
    public static ref long lastimeAutoDel => ref _S.lastimeAutoDel;
    public static ref int SpNextMap => ref _S.SpNextMap;
    public static ref short[] arrItemDell => ref _S.arrItemDell;
    private static ref long statYenStart => ref _S.statYenStart;
    private static ref long statYenTime => ref _S.statYenTime;
    private static ref long statExpStart => ref _S.statExpStart;
    private static ref long statExpTime => ref _S.statExpTime;
    private static ref System.Collections.Generic.Dictionary<short, int[]> origSkillRanges => ref _S.origSkillRanges;

        public static int NextMinMaxInt => new System.Random().Next(int.MinValue, int.MaxValue);

        public static void Sleep(int milisSeconds)
        {
            try
            {
                Thread.Sleep(milisSeconds);
            }
            catch (ArgumentOutOfRangeException)
            {
            }
        }

        public static bool ChatMod(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            string rawTrim = text.Trim();
            string rawLower = rawTrim.ToLower();
            // Lệnh xoaht gửi thẳng lên kênh công cộng để Server xử lý và mở hộp thoại ConfirmPopup
            if (rawLower.Equals("xoaht"))
            {
                return false;
            }

            // Các lệnh có tham số chuỗi (phải tách trước khi tách chữ+số)
            if (rawLower.StartsWith("dg "))
            {
                string query = rawTrim.Substring(3).Trim();
                if (query.Length == 0)
                {
                    Paint("Cú pháp: dg <tên vật phẩm>");
                    return true;
                }
                string qLower = query.ToLower();
                StringBuilder found = new StringBuilder();
                int matchCount = 0;
                System.Collections.IDictionaryEnumerator en = ItemTemplates.itemTemplates.GetEnumerator();
                while (en.MoveNext())
                {
                    ItemTemplate tpl = en.Value as ItemTemplate;
                    if (tpl != null && !string.IsNullOrEmpty(tpl.name) && tpl.name.ToLower().Contains(qLower))
                    {
                        if (matchCount > 0) found.Append(", ");
                        found.Append(tpl.id).Append("(").Append(tpl.name).Append(")");
                        matchCount++;
                        if (matchCount >= 5) break;
                    }
                }
                if (matchCount == 0)
                {
                    Paint("Không tìm thấy VP: " + query);
                }
                else
                {
                    InfoMe.addInfo("Mã VP: " + found.ToString(), 60, mFont.tahoma_7_yellow);
                    Paint("Mã VP: " + found.ToString());
                }
                return true;
            }
            if (rawLower.StartsWith("pt "))
            {
                string targetName = rawTrim.Substring(3).Trim();
                if (targetName.Length > 0)
                {
                    Service.gI().addParty(targetName);
                    Paint("Mời nhóm: " + targetName);
                    return true;
                }
            }
            if (rawLower.StartsWith("go ") || rawLower.StartsWith("td "))
            {
                string[] parts = rawTrim.Substring(3).Trim().Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    int tx, ty;
                    if (int.TryParse(parts[0], out tx) && int.TryParse(parts[1], out ty))
                    {
                        Char.Move(tx, ty);
                        Paint("Dịch chuyển: " + tx + ", " + ty);
                        return true;
                    }
                }
            }

            int num = 0;
            bool hasNum = false;
            if (rawLower.Equals("lg"))
            {
                MainFuctions.showLogo = !MainFuctions.showLogo;
                return true;
            }
            if (rawLower.Equals("ktg"))
            {
                MainFuctions.showktg = !MainFuctions.showktg;
                return true;
            }
            if (rawLower.Equals("ld") || rawLower.Equals("locdo") || rawLower.Equals("asell") || rawLower.Equals("dv"))
            {
                isAutoSellItem = !isAutoSellItem;
                GameScr.cfgAutoSellItem = isAutoSellItem;
                GameScr.SaveAutoSettings();
                Paint("Lọc đồ / Auto bán: " + (isAutoSellItem ? "Bật" : "Tắt"));
                return true;
            }

            StringBuilder stringBuilder = new StringBuilder();
            StringBuilder stringBuilder2 = new StringBuilder();
            for (int i = 0; i < rawTrim.Length; i++)
            {
                char c;
                if (((c = rawTrim[i]) >= '0' && c <= '9') || c == ' ')
                {
                    while (i < rawTrim.Length && rawTrim[i] == ' ')
                    {
                        i++;
                    }
                    for (; i < rawTrim.Length; i++)
                    {
                        char c2;
                        if ((c2 = rawTrim[i]) < '0' || c2 > '9')
                        {
                            break;
                        }
                        stringBuilder2.Append(c2);
                    }
                    break;
                }
                stringBuilder.Append(c);
            }
            text = stringBuilder.ToString().ToLower();
            Debug.Log(text);
            if (stringBuilder2.Length > 0)
            {
                try
                {
                    num = int.Parse(stringBuilder2.ToString());
                    hasNum = true;
                }
                catch (Exception)
                {
                }
            }
            if (text.Equals("u"))
            {
                if (num == 0)
                {
                    num = 50;
                }
                Paint("Khinh kông " + num);
                Char.Move(Char.getMyChar().cx, Char.getMyChar().cy - num);
                return true;
            }
            if (text.Equals("d"))
            {
                if (num == 0)
                {
                    num = 50;
                }
                Paint("Độn thổ " + num);
                Char.Move(Char.getMyChar().cx, Char.getMyChar().cy + num);
                return true;
            }
            if (text.Equals("r"))
            {
                if (num == 0)
                {
                    num = 50;
                }
                Paint("Dịch phải " + num);
                Char.Move(Char.getMyChar().cx + num, Char.getMyChar().cy);
                return true;
            }
            if (text.Equals("l"))
            {
                if (num == 0)
                {
                    num = 50;
                }
                Paint("Dịch trái " + num);
                Char.Move(Char.getMyChar().cx - num, Char.getMyChar().cy);
                return true;
            }
            if (text.Equals("g"))
            {
                global::GameContext.StartThread((ThreadStart)delegate
                {
                    Char myChar = Char.getMyChar();
                    if (myChar.charFocus != null)
                    {
                        Paint("MoveTo " + myChar.charFocus.cName);
                        Char.Move(myChar.charFocus.cx, myChar.charFocus.cy);
                    }
                    else if (myChar.npcFocus != null)
                    {
                        Paint("MoveTo " + myChar.npcFocus.template.name);
                        Char.Move(myChar.npcFocus.cx, myChar.npcFocus.cy);
                    }
                    else if (myChar.mobFocus != null)
                    {
                        Paint("MoveTo " + myChar.mobFocus.getTemplate().name);
                        Char.Move(myChar.mobFocus.xFirst, myChar.mobFocus.yFirst);
                    }
                    else if (myChar.itemFocus != null)
                    {
                        Paint("MoveTo " + myChar.itemFocus.template.name);
                        Char.Move(myChar.itemFocus.x, myChar.itemFocus.y);
                    }
                }, isBackground: true);
                return true;
            }
            if (text.Equals("npc"))
            {
                Paint("Act NPC: " + num);
                Npc npc = Char.FindNpc(num);
                if (npc != null && (Math.abs(Char.getMyChar().cx - npc.cx) > 22 || Math.abs(Char.getMyChar().cy - npc.cy) > 22))
                {
                    Char.Move(npc.cx, npc.cy);
                }
                return true;
            }
            if (text.Equals("gm"))
            {
                if (TileMap.mapNames != null && num >= 0 && num < TileMap.mapNames.Length)
                {
                    Paint("Đến map: " + TileMap.mapNames[num]);
                    GoMap(num);
                }
                else
                {
                    Paint("Mã map không hợp lệ: " + num);
                }
                return true;
            }
            if (text.Equals("nm"))
            {
                Paint("Next map: " + num);
                NextMap(num);
                return true;
            }
            if (text.Equals("hs"))
            {
                Paint("Next to Hirosaki");
                GoMap(1);
                return true;
            }
            if (text.Equals("hr"))
            {
                Paint("Next to Harunna");
                GoMap(27);
                return true;
            }
            if (text.Equals("oz"))
            {
                Paint("Next to Oozaka");
                GoMap(72);
                return true;
            }
            if (text.Equals("kj"))
            {
                Paint("Next to Kojin");
                GoMap(10);
                return true;
            }
            if (text.Equals("sz"))
            {
                Paint("Next to Sanzu");
                GoMap(17);
                return true;
            }
            if (text.Equals("tn"))
            {
                Paint("Next to Tone");
                GoMap(22);
                return true;
            }
            if (text.Equals("lc"))
            {
                Paint("Next to Chài");
                GoMap(32);
                return true;
            }
            if (text.Equals("ck"))
            {
                Paint("Next to Chakumi");
                GoMap(38);
                return true;
            }
            if (text.Equals("eg"))
            {
                Paint("Next to Echigo");
                GoMap(43);
                return true;
            }
            if (text.Equals("os"))
            {
                Paint("Next to Oshin");
                GoMap(48);
                return true;
            }
            if (text.Equals("ts"))
            {
                if (hasNum && Mob.MobContain(num))
                {
                    Paint("Tàn sát: " + Mob.MobName(num));
                    TS(num);
                }
                else if (hasNum && num > 0)
                {
                    int foundTpl = -1;
                    for (int mIdx = 0; mIdx < GameScr.vMob.size(); mIdx++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(mIdx);
                        if (m != null && m.level == num)
                        {
                            foundTpl = m.templateId;
                            break;
                        }
                    }
                    if (foundTpl >= 0)
                    {
                        Paint("Tàn sát lv " + num + ": " + Mob.MobName(foundTpl));
                        TS(foundTpl);
                    }
                    else
                    {
                        Paint("Tàn sát: all");
                        TS(-1);
                    }
                }
                else
                {
                    Paint("Tàn sát: all");
                    TS(-1);
                }
                return true;
            }
            if (text.Equals("tsa"))
            {
                Paint("Tàn sát: all");
                TS(-1);
                return true;
            }
            if (text.Equals("tsx"))
            {
                if (hasNum && Mob.MobContain(num))
                {
                    Paint("Tàn sát id " + num + ": " + Mob.MobName(num));
                    TS(num);
                }
                else
                {
                    Paint("Tàn sát: all");
                    TS(-1);
                }
                return true;
            }
            if (text.Equals("anv"))
            {
                Paint("Auto Nhiệm Vụ Hằng Ngày");
                ATNVHN();
                return true;
            }
            if (text.Equals("tb"))
            {
                TimBoss();
                return true;
            }
            if (text.Equals("pkb"))
            {
                PKBoss(-2);
                return true;
            }
            if (text.Equals("pkk"))
            {
                if (hasNum && num >= 0 && num <= BossScanHelper.MAX_START_ZONE)
                {
                    Paint("PK Boss khu " + num);
                    PKBoss(num);
                }
                else
                {
                    PKBoss(-2);
                }
                return true;
            }
            if (text.Equals("die"))
            {
                Paint("Tự sát");
                Die();
                return true;
            }
            if (text.Equals("e") || text.Equals("pe"))
            {
                Paint("End Auto");
                GameScr.isTudanh = false;
                GameScr.auto = 0;
                AutoLatHinh.Stop();
                Abort();
                return true;
            }

            if (text.Equals("mnv"))
            {
                Paint("Đến map nhiệm vụ");
                GoMap(GameScr.gI().getTaskMapId());
                return true;
            }
            if (text.Equals("mnvp"))
            {
                Paint("Đến map nhiệm vụ hằng ngày");
                GoMap(Char.FindTask(0).mapId);
                return true;
            }
            if (text.Equals("mnvtt"))
            {
                Paint("Đến map nhiệm vụ tà thú");
                GoMap(Char.FindTask(1).mapId);
                return true;
            }
            if (text.Equals("s"))
            {
                if (num <= 0)
                {
                    Paint("Chạy đi đâu với tốc độ 0?");
                    return true;
                }
                if (num > 100)
                {
                    num = 100;
                }
                Paint("Fake tốc độ chạy: " + num);
                isHackGiay = true;
                HackGiay = num;
                return true;
            }

            if (text.Equals("rs"))
            {
                Paint("Reset tốc chạy");
                isHackGiay = false;
                return true;
            }
            if (text.Equals("nv"))
            {
                GameScr.nhanvat = !GameScr.nhanvat;
                GameScr.SaveAutoSettings();
                Paint("Hiển thị nhân vật trong map: " + (GameScr.nhanvat ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("ltd"))
            {
                Npc npc5 = Char.FindNpc(5);
                if (npc5 != null)
                {
                    Char.Move(npc5.cx, npc5.cy);
                    Service.gI().menu(-1, 5, 1, 0);
                    Paint("Lưu tọa độ");
                }
                return true;
            }
            if (text.Equals("ak"))
            {
                GameScr.isTudanh = !GameScr.isTudanh;
                Paint("Tự Đánh: " + (GameScr.isTudanh ? "Bật" : "Tắt"));
                return true;
            }

            if (text.Equals("tdm"))
            {
                if (num <= 0)
                {
                    Paint("Nên đặt tốc độ NextMap từ 1 đến 5000ms");
                }
                else
                {
                    Paint("Tốc độ NextMap: " + num + "ms");
                    SpNextMap = num;
                    GameScr.spNextMap = num;
                    GameScr.SaveAutoSettings();
                }
                return true;
            }


            if (text.Equals("xdh"))
            {
                GameCanvas.lowGraphic = !GameCanvas.lowGraphic;
                RMS.saveRMSInt("lowGraphic", GameCanvas.lowGraphic ? 1 : 0);
                GameScr.SaveAutoSettings();
                Paint("Xóa địa hình: " + (GameCanvas.lowGraphic ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("k"))
            {
                Paint("Chuyển khu: " + num);
                if (!Char.HasChangeZoneItem())
                {
                    Npc npc2 = Char.FindNpc(13);
                    if (npc2 != null && (Math.abs(Char.getMyChar().cx - npc2.cx) > 22 || Math.abs(Char.getMyChar().cy - npc2.cy) > 22))
                    {
                        Char.Move(npc2.cx, npc2.cy);
                    }
                }
                Service.gI().requestChangeZone(num, -1);
                return true;
            }
            if (text.Equals("cnhat"))
            {
                GameScr.HutVatPham = !GameScr.HutVatPham;
                GameScr.SaveAutoSettings();
                Paint(GameScr.HutVatPham ? "Bật hút VP" : "Bật nhặt xa");
                return true;
            }

            // === Bổ sung đầy đủ lệnh chat công cộng chuẩn từ bản JAR ===
            if (text.Equals("hsl"))
            {
                GameScr.HoiSinhLuong = !GameScr.HoiSinhLuong;
                GameScr.SaveAutoSettings();
                Paint("Hồi sinh lượng: " + (GameScr.HoiSinhLuong ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("rm"))
            {
                GameScr.cfgReMap = !GameScr.cfgReMap;
                Auto.Actions.reMap = GameScr.cfgReMap;
                GameScr.SaveAutoSettings();
                Paint("Auto quay lại map: " + (GameScr.cfgReMap ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("z"))
            {
                GameScr.cfgChuyenMapHetBoss = !GameScr.cfgChuyenMapHetBoss;
                Auto.Actions.ChuyenMapHetBoss = GameScr.cfgChuyenMapHetBoss;
                GameScr.SaveAutoSettings();
                Paint("Hết quái chuyển khu: " + (GameScr.cfgChuyenMapHetBoss ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("bang") || text.Equals("fz"))
            {
                GameScr.cfgDongBang = true;
                Auto.Actions.DongBang = true;
                GameScr.SaveAutoSettings();
                Paint("Đóng băng quái: Bật");
                return true;
            }
            if (text.Equals("pbang") || text.Equals("wz"))
            {
                GameScr.cfgDongBang = false;
                Auto.Actions.DongBang = false;
                GameScr.SaveAutoSettings();
                Paint("Đóng băng quái: Tắt");
                return true;
            }
            if (text.Equals("boss"))
            {
                GameScr.cfgPriorityBoss = !GameScr.cfgPriorityBoss;
                Auto.Actions.PriorityBoss = GameScr.cfgPriorityBoss;
                GameScr.SaveAutoSettings();
                Paint("Ưu tiên boss: " + (GameScr.cfgPriorityBoss ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("dqt"))
            {
                GameScr.cfgDanhQuai = !GameScr.cfgDanhQuai;
                Auto.Actions.isDanhQuai = GameScr.cfgDanhQuai;
                GameScr.SaveAutoSettings();
                Paint("Đánh quái thường: " + (GameScr.cfgDanhQuai ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("dta"))
            {
                GameScr.cfgTinhAnh = !GameScr.cfgTinhAnh;
                Auto.Actions.isTinhAnh = GameScr.cfgTinhAnh;
                GameScr.SaveAutoSettings();
                Paint("Đánh tinh anh: " + (GameScr.cfgTinhAnh ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("dtl"))
            {
                GameScr.cfgThuLinh = !GameScr.cfgThuLinh;
                Auto.Actions.isThuLinh = GameScr.cfgThuLinh;
                GameScr.SaveAutoSettings();
                Paint("Đánh thủ lĩnh: " + (GameScr.cfgThuLinh ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("askill"))
            {
                GameScr.cfgHideSkill = !GameScr.cfgHideSkill;
                Auto.Actions.HideSkill = GameScr.cfgHideSkill;
                GameScr.SaveAutoSettings();
                Paint("Ẩn hiệu ứng skill: " + (GameScr.cfgHideSkill ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("diemp"))
            {
                GameScr.cfgDieMP = !GameScr.cfgDieMP;
                Auto.Actions.isDieMP = GameScr.cfgDieMP;
                GameScr.SaveAutoSettings();
                Paint("Tự sát khi hết MP: " + (GameScr.cfgDieMP ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("buff"))
            {
                Char.isABuff = !Char.isABuff;
                GameScr.SaveAutoSettings();
                Paint("Dùng chiêu hỗ trợ: " + (Char.isABuff ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("hp"))
            {
                if (hasNum && num >= 10 && num <= 90)
                {
                    Char.aHpValue = num;
                    Char.isAHP = true;
                    Char.isAMP = true;
                }
                else
                {
                    Char.isAHP = !Char.isAHP;
                    Char.isAMP = Char.isAHP;
                }
                GameScr.SaveAutoSettings();
                Paint("Auto HP/MP (" + Char.aHpValue + "%/" + Char.aMpValue + "%): " + (Char.isAHP ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("mp"))
            {
                if (hasNum && num >= 10 && num <= 90)
                {
                    Char.aMpValue = num;
                    Char.isAHP = true;
                    Char.isAMP = true;
                }
                else
                {
                    Char.isAHP = !Char.isAHP;
                    Char.isAMP = Char.isAHP;
                }
                GameScr.SaveAutoSettings();
                Paint("Auto HP/MP (" + Char.aHpValue + "%/" + Char.aMpValue + "%): " + (Char.isAHP ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("food"))
            {
                if (hasNum && num > 0)
                {
                    Char.aFoodValue = num;
                    Char.isAFood = true;
                }
                else
                {
                    Char.isAFood = !Char.isAFood;
                }
                GameScr.SaveAutoSettings();
                Paint("Auto thức ăn (lv " + Char.aFoodValue + "): " + (Char.isAFood ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("arc"))
            {
                GameScr.autoReconnect = !GameScr.autoReconnect;
                GameScr.SaveAutoSettings();
                Paint("Auto Reconnect: " + (GameScr.autoReconnect ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("pk") || text.Equals("pka"))
            {
                GameScr.isAutoPK = !GameScr.isAutoPK;
                RMS.saveRMSInt("isAutoPK", GameScr.isAutoPK ? 1 : 0);
                if (GameScr.isAutoPK)
                {
                    int desiredPk = (GameScr.autoPkMode == 0) ? 0 : ((GameScr.autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT);
                    Service.gI().changePk(desiredPk);
                }
                GameScr.SaveAutoSettings();
                Paint("Auto PK: " + (GameScr.isAutoPK ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("kpk"))
            {
                int mode = hasNum ? num : ((GameScr.autoPkMode + 1) % 3);
                if (mode < 0 || mode > 2) mode = 0;
                GameScr.autoPkMode = mode;
                RMS.saveRMSInt("autoPkMode", mode);
                int desiredPk = (mode == 0) ? 0 : ((mode == 1) ? Char.PK_NHOM : Char.PK_DOSAT);
                Service.gI().changePk(desiredPk);
                GameScr.SaveAutoSettings();
                string modeLabel = (mode == 0) ? "Thường" : ((mode == 1) ? "Phe/Nhóm" : "Đồ sát");
                Paint("Chế độ PK: " + modeLabel);
                return true;
            }
            if (text.Equals("n") || text.Equals("c") || text.Equals("m"))
            {
                Char myChar = Char.getMyChar();
                Skill sk = (myChar != null) ? myChar.myskill : null;
                if (sk == null)
                {
                    Paint("Chưa chọn kỹ năng");
                    return true;
                }
                if (!origSkillRanges.ContainsKey(sk.skillId))
                {
                    origSkillRanges[sk.skillId] = new int[] { sk.dx, sk.dy, sk.maxFight };
                }
                if (text.Equals("n"))
                {
                    if (num <= 0) num = 300;
                    sk.dx = num;
                    Paint("Fake tầm ngang skill: " + num);
                }
                else if (text.Equals("c"))
                {
                    if (num <= 0) num = 300;
                    sk.dy = num;
                    Paint("Fake tầm cao skill: " + num);
                }
                else
                {
                    if (num <= 0) num = 5;
                    sk.maxFight = num;
                    Paint("Fake lan skill: " + num);
                }
                return true;
            }
            if (text.Equals("rsk"))
            {
                Char myChar = Char.getMyChar();
                if (myChar != null && myChar.vSkill != null)
                {
                    for (int si = 0; si < myChar.vSkill.size(); si++)
                    {
                        Skill sk = myChar.vSkill.elementAt(si) as Skill;
                        if (sk != null && origSkillRanges.ContainsKey(sk.skillId))
                        {
                            int[] orig = origSkillRanges[sk.skillId];
                            sk.dx = orig[0];
                            sk.dy = orig[1];
                            sk.maxFight = orig[2];
                        }
                    }
                }
                origSkillRanges.Clear();
                Paint("Reset fake tầm/lan skill");
                return true;
            }
            if (text.Equals("gs") || text.Equals("speed"))
            {
                if (hasNum && num >= 1 && num <= 20)
                {
                    GameScr.isGameSpeed = true;
                    GameScr.gameSpeedValue = num;
                }
                else
                {
                    GameScr.isGameSpeed = !GameScr.isGameSpeed;
                }
                GameScr.SaveAutoSettings();
                Paint("Tốc độ game (" + GameScr.gameSpeedValue + "): " + (GameScr.isGameSpeed ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("rgs"))
            {
                GameScr.isGameSpeed = false;
                GameScr.SaveAutoSettings();
                Paint("Reset tốc độ game: 1x");
                return true;
            }
            if (text.Equals("aq"))
            {
                Char myChar = Char.getMyChar();
                if (myChar != null && myChar.mobFocus != null)
                {
                    GameScr.vMob.removeElement(myChar.mobFocus);
                    myChar.mobFocus = null;
                    Paint("Đã ẩn quái đang chọn");
                }
                else
                {
                    Paint("Chưa chọn quái để ẩn");
                }
                return true;
            }
            if (text.Equals("ruong"))
            {
                GameScr.gI().doOpenUI(4);
                return true;
            }
            if (text.Equals("ta"))
            {
                GameScr.gI().doOpenUI(9);
                return true;
            }
            if (text.Equals("sw"))
            {
                GameScr.gI().doOpenUI(36);
                return true;
            }
            if (text.Equals("f"))
            {
                if (hasNum && num > 0)
                {
                    GameScr.gI().doOpenUI(num);
                    return true;
                }
                Paint("Cú pháp: f<id> (vd: f4 rương, f9 thức ăn, f36 chợ)");
                return true;
            }
            if (text.Equals("lh") || text.Equals("lathinh"))
            {
                int lapCount = (hasNum && num > 0) ? num : 10;
                AutoLatHinh.Start(lapCount);
                Paint("Auto Lật " + lapCount + " Phiếu");
                return true;
            }
            if (text.Equals("lht"))
            {
                long delayMs = (hasNum && num > 0) ? (long)num : 550L;
                if (delayMs < 500L) delayMs = 500L;
                AutoLatHinh.time = delayMs;
                Paint("Tốc độ lật hình: " + AutoLatHinh.time + "ms");
                return true;
            }
            if (text.Equals("lhstop"))
            {
                AutoLatHinh.Stop();
                Paint("Đã dừng Auto Lật Hình");
                return true;
            }
            if (text.Equals("ait") || text.Equals("add"))
            {
                short itemId = -1;
                if (hasNum && num > 0)
                {
                    itemId = (short)num;
                }
                else if (Char.getMyChar() != null && Char.getMyChar().itemFocus != null && Char.getMyChar().itemFocus.template != null)
                {
                    itemId = Char.getMyChar().itemFocus.template.id;
                }
                if (itemId > 0)
                {
                    ItemTemplate tpl = ItemTemplates.get(itemId);
                    GameScr.addItemDellLocal(itemId);
                    Paint("Thêm vào DS lọc/bán: " + (tpl != null ? tpl.name : ("ID " + itemId)));
                }
                else
                {
                    Paint("Cú pháp: ait<id> hoặc chọn VP dưới đất");
                }
                return true;
            }
            if (text.Equals("dit") || text.Equals("del"))
            {
                short itemId = -1;
                if (hasNum && num > 0)
                {
                    itemId = (short)num;
                }
                else if (Char.getMyChar() != null && Char.getMyChar().itemFocus != null && Char.getMyChar().itemFocus.template != null)
                {
                    itemId = Char.getMyChar().itemFocus.template.id;
                }
                if (itemId > 0)
                {
                    ItemTemplate tpl = ItemTemplates.get(itemId);
                    GameScr.removeItemDellLocal(itemId);
                    Paint("Xóa khỏi DS lọc/bán: " + (tpl != null ? tpl.name : ("ID " + itemId)));
                }
                else
                {
                    Paint("Cú pháp: dit<id> hoặc chọn VP dưới đất");
                }
                return true;
            }
            if (text.Equals("nyen"))
            {
                Char.isAPickYen = !Char.isAPickYen;
                if (Char.isAPickYen) Char.isANoPick = false;
                GameScr.SaveAutoSettings();
                Paint("Nhặt Yên: " + (Char.isAPickYen ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("nnl"))
            {
                Char.isAPickNL = !Char.isAPickNL;
                if (Char.isAPickNL) Char.isANoPick = false;
                GameScr.SaveAutoSettings();
                Paint("Nhặt N.Liệu: " + (Char.isAPickNL ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("knhat"))
            {
                Char.isANoPick = !Char.isANoPick;
                GameScr.SaveAutoSettings();
                Paint("Không nhặt: " + (Char.isANoPick ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("pt"))
            {
                Char myChar = Char.getMyChar();
                if (myChar != null && myChar.charFocus != null)
                {
                    Service.gI().addParty(myChar.charFocus.cName);
                    Paint("Mời nhóm: " + myChar.charFocus.cName);
                }
                else
                {
                    Paint("Chọn người chơi hoặc gõ: pt <tên>");
                }
                return true;
            }
            if (text.Equals("opt"))
            {
                Service.gI().outParty();
                Paint("Đã rời nhóm");
                return true;
            }
            if (text.Equals("h") || text.Equals("td"))
            {
                Char myChar = Char.getMyChar();
                DateTime now = DateTime.Now;
                string info = "Giờ " + now.ToString("HH:mm:ss") + " | Map " + TileMap.mapID + " Khu " + TileMap.zoneID;
                if (myChar != null)
                {
                    info += " (" + myChar.cx + "," + myChar.cy + ")";
                }
                Paint(info);
                return true;
            }
            if (text.Equals("lb"))
            {
                StringBuilder sbBoss = new StringBuilder();
                int bCount = 0;
                for (int mIdx = 0; mIdx < GameScr.vMob.size(); mIdx++)
                {
                    Mob m = GameScr.vMob.elementAt(mIdx) as Mob;
                    if (m != null && (m.isBoss || m.levelBoss > 0))
                    {
                        if (bCount > 0) sbBoss.Append(", ");
                        MobTemplate mt = m.getTemplate();
                        string mName = (mt != null && !string.IsNullOrEmpty(mt.name)) ? mt.name : ("Mob#" + m.templateId);
                        sbBoss.Append(mName).Append(" lv:").Append(m.level);
                        bCount++;
                    }
                }
                Paint(bCount > 0 ? ("Boss/TA/TL: " + sbBoss.ToString()) : "Khu này không có Boss/TA/TL");
                return true;
            }
            if (text.Equals("cy"))
            {
                Char myChar = Char.getMyChar();
                if (myChar == null) return true;
                long nowMs = mSystem.currentTimeMillis();
                if (statYenStart < 0L || (hasNum && num == 0))
                {
                    statYenStart = myChar.yen;
                    statYenTime = nowMs;
                    Paint("Đã bắt đầu tính Yên (mốc " + NinjaUtil.numberToString(statYenStart.ToString()) + ")");
                }
                else
                {
                    long deltaYen = myChar.yen - statYenStart;
                    long sec = (nowMs - statYenTime) / 1000L;
                    if (sec < 1L) sec = 1L;
                    long perHour = deltaYen * 3600L / sec;
                    Paint("Up " + NinjaUtil.numberToString(deltaYen.ToString()) + " yên trong " + sec + "s (" + NinjaUtil.numberToString(perHour.ToString()) + "/h)");
                }
                return true;
            }
            if (text.Equals("clv"))
            {
                Char myChar = Char.getMyChar();
                if (myChar == null) return true;
                long nowMs = mSystem.currentTimeMillis();
                if (statExpStart < 0L || (hasNum && num == 0))
                {
                    statExpStart = myChar.cEXP;
                    statExpTime = nowMs;
                    Paint("Đã bắt đầu tính EXP (Lv " + myChar.clevel + ")");
                }
                else
                {
                    long deltaExp = myChar.cEXP - statExpStart;
                    long sec = (nowMs - statExpTime) / 1000L;
                    if (sec < 1L) sec = 1L;
                    long perHour = deltaExp * 3600L / sec;
                    Paint("Up " + NinjaUtil.numberToString(deltaExp.ToString()) + " EXP trong " + sec + "s (" + NinjaUtil.numberToString(perHour.ToString()) + "/h)");
                }
                return true;
            }
            if (text.Equals("info") || text.Equals("tt"))
            {
                Char myChar = Char.getMyChar();
                if (myChar != null)
                {
                    string msg = myChar.cName + " Lv." + myChar.clevel + " | Map " + TileMap.mapID + " K" + TileMap.zoneID
                        + " (" + myChar.cx + "," + myChar.cy + ") | Trống: " + Char.solg_hanhtrang() + " ô";
                    Paint(msg);
                }
                return true;
            }
            if (text.Equals("anng"))
            {
                GameScr.isHidePlayer = !GameScr.isHidePlayer;
                GameScr.SaveAutoSettings();
                Paint("Ẩn người chơi: " + (GameScr.isHidePlayer ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("antn"))
            {
                GameScr.isPaintChatSummary = !GameScr.isPaintChatSummary;
                GameScr.SaveAutoSettings();
                Paint("Ẩn tin nhắn: " + (!GameScr.isPaintChatSummary ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("attb"))
            {
                GameScr.isHideNotifyBar = !GameScr.isHideNotifyBar;
                if (GameScr.isHideNotifyBar)
                {
                    InfoMe.clearDisplay();
                }
                GameScr.SaveAutoSettings();
                Paint("Tắt thanh thông báo: " + (GameScr.isHideNotifyBar ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("dem"))
            {
                GameScr.isNightMode = !GameScr.isNightMode;
                GameScr.SaveAutoSettings();
                Paint("Chế độ đêm: " + (GameScr.isNightMode ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("am"))
            {
                Sound.isSound = !Sound.isSound;
                RMS.saveRMSInt("isSound", Sound.isSound ? 1 : 2);
                if (!Sound.isSound)
                {
                    Sound.stopAll();
                    Sound.stopAllBg();
                }
                GameScr.SaveAutoSettings();
                Paint("Âm thanh: " + (Sound.isSound ? "Bật" : "Tắt"));
                return true;
            }
            if (text.Equals("cmd") || text.Equals("lenh"))
            {
                InfoMe.addInfo("Lệnh: ts/tsa/tsx, tb, pkb, ak, anv, e, hsl, rm, z, bang/pbang, k<khu>, gm<map>, ruong, ta, sw, ld, dg <tên>, lb, cy, clv, lh<số>, h, info, attb", 80, mFont.tahoma_7_yellow);
                Paint("Đã in danh sách lệnh nhanh (xem mục Hệ Thống)");
                return true;
            }

            return false;
        }
    private static System.Collections.Generic.Queue<string> pendingPaintQueue => _S.pendingPaintQueue;
    private static ref int runToken => ref _S.runToken;

        public static void Paint(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            if (!string.IsNullOrEmpty(global::Main.mainThreadName) && Thread.CurrentThread.Name == global::Main.mainThreadName)
            {
                Char me = Char.getMyChar();
                if (me != null)
                {
                    ChatPopup.addChatPopupMultiLine("[NSO] " + text, 1000, me);
                }
                return;
            }
            lock (pendingPaintQueue)
            {
                if (pendingPaintQueue.Count >= 16)
                {
                    pendingPaintQueue.Dequeue();
                }
                pendingPaintQueue.Enqueue(text);
            }
        }

        private static void FlushPendingPaintQueue()
        {
            Char me = Char.getMyChar();
            if (me == null)
            {
                return;
            }
            while (true)
            {
                string next = null;
                lock (pendingPaintQueue)
                {
                    if (pendingPaintQueue.Count > 0)
                    {
                        next = pendingPaintQueue.Dequeue();
                    }
                }
                if (next == null)
                {
                    break;
                }
                ChatPopup.addChatPopupMultiLine("[NSO] " + next, 1000, me);
            }
        }

        public static void addItemDell(short var0)
        {
            int var1;
            for (var1 = 0; var1 < arrItemDell.Length; ++var1)
            {
                if (arrItemDell[var1] == var0)
                {
                    return;
                }
            }

            var1 = -1;

            for (int var2 = 0; var2 < arrItemDell.Length; ++var2)
            {
                if (arrItemDell[var2] < 0)
                {
                    var1 = var2;
                    break;
                }
            }

            if (var1 == -1)
            {
                var1 = arrItemDell.Length;
                short[] var4;
                Array.Copy(arrItemDell, 0, var4 = new short[arrItemDell.Length + 10], 0, arrItemDell.Length);

                for (int var3 = arrItemDell.Length; var3 < var4.Length; ++var3)
                {
                    var4[var3] = -1;
                }

                arrItemDell = var4;
            }

            arrItemDell[var1] = var0;
        }


        public static void removeItemDell(short var0)
        {
            for (int var1 = 0; var1 < arrItemDell.Length; ++var1)
            {
                if (arrItemDell[var1] == var0)
                {
                    arrItemDell[var1] = -1;
                }
            }

        }

        public static void sortItemDel()
        {
            for (int var0 = 0; var0 < arrItemDell.Length; ++var0)
            {
                if (arrItemDell[var0] > 0)
                {
                    for (int var1 = 0; var1 <= var0; ++var1)
                    {
                        if (arrItemDell[var1] == -1)
                        {
                            arrItemDell[var1] = arrItemDell[var0];
                            arrItemDell[var0] = -1;
                            break;
                        }
                    }
                }
            }

        }
        public static void GoMap(int mapID)
        {
            global::GameContext.StartThread((ThreadStart)delegate
            {
                try
                {
                    TileMap.GoMap(mapID);
                }
                catch (Exception value)
                {
                    Console.WriteLine(value);
                }
                GC.Collect();
                if (Session_ME.connecting)
                {
                    GameScr.gI().switchToMe();
                }
                GameCanvas.isLoading = false;
            }, isBackground: true);
        }

    
        public static void Fixed()
        {
            FlushPendingPaintQueue();
            dem = new System.Random().Next(0, 7);
            global::Functions.Auto.CaveFarmPort.Local.AfterPhysics(T as TanSat);
            if (Auto.isDie(Char.getMyChar()) && (TileMap.IsDangGoMap || TileMap.MapMod != TileMap.mapID))
            {
                TileMap.HuyLockMap();
            }
        }

        public static void NextMap(int way)
        {
            global::GameContext.StartThread((ThreadStart)delegate
            {
                GameCanvas.startWaitDlgWithoutCancel();
                try
                {
                    TileMap.NextMap(way);
                }
                catch (Exception value)
                {
                    Console.WriteLine(value);
                }
                GC.Collect();
                if (Session_ME.connecting)
                {
                    GameScr.gI().switchToMe();
                }
                GameCanvas.endDlg();
                GameCanvas.isLoading = false;
            }, isBackground: true);
        }
        public static bool delItem(Item var0)
        {
            if (var0 == null)
            {
                return false;
            }
            else if (var0.upgrade > 0)
            {
                var0.v = true;
                return false;
            }
            else
            {
                for (int var1 = 0; var1 < arrItemDell.Length; ++var1)
                {
                    if (arrItemDell[var1] > 0 && var0.template.id == arrItemDell[var1])
                    {
                        return true;
                    }
                }
                if (!var0.v && mSystem.currentTimeMillis() - var0.u >= 5000L)
                {
                    if (var0.template.type == 26 && var0.template.id < 11)
                    {
                        return true;
                    }
                    else
                    {
                        if (var0.template.type < 10 || var0.template.type >= 29 && var0.template.type <= 32)
                        {
                            if (var0.template.type < 10)
                            {
                                if (var0.template.level < 50)
                                {
                                    return true;
                                }

                                return false;
                            }

                            if (!var0.s && mSystem.currentTimeMillis() - var0.t > 5000L)
                            {
                                var0.t = mSystem.currentTimeMillis();
                                Service.gI().requestItemInfo(var0.typeUI, var0.indexUI);
                                if (!var0.s)
                                {
                                    return false;
                                }
                            }

                            if (var0.checkOption(85))
                            {
                                var0.v = true;
                                return false;
                            }

                            if (var0.template.type >= 29 && var0.template.type <= 32)
                            {
                                if (var0.saleCoinLock != 0)
                                {
                                    var0.v = true;
                                    return false;
                                }

                                return true;
                            }

                            if (var0.saleCoinLock >= 0)
                            {
                                return true;
                            }

                            bool var5;
                            if (var0.checkOption(2))
                            {
                                var5 = true;
                            }
                            else
                            {
                                var5 = false;
                            }


                            if (!var5)
                            {
                                return true;
                            }

                            if (var0.template.type == 1)
                            {
                                if (var0.checkOption(0) && var0.checkOption(1))
                                {
                                    if (!var0.checkOption(8) && !var0.checkOption(9))
                                    {
                                        return true;
                                    }

                                    if (!var0.checkOption(10))
                                    {
                                        return true;
                                    }

                                    var0.v = true;
                                    return false;
                                }

                                return true;
                            }

                            if (!var0.checkOption(6) || !var0.checkOption(7))
                            {
                                return true;
                            }

                            if (var0.countOptions(0) < 2)
                            {
                                return true;
                            }

                            if (var0.template.type == 8 && !var0.checkOption(16))
                            {
                                return true;
                            }
                        }

                        var0.v = true;
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }
        private static bool check_del(Item item)
        {
            if (item == null)
            {
                return false;
            }
            else
            {
                for (int i = 0; i < arrItemDell.Length; ++i)
                {
                    if (arrItemDell[i] > 0 && item.template.id == arrItemDell[i] && !item.isdontSale())
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        private static void autoDell()
        {
            Char myChar = Char.getMyChar();
            try
            {
                if ((isAutoSellItem || GameScr.cfgAutoSellItem) && (T != null || GameScr.isTudanh || GameScr.auto > 0))
                {

                    for (int i = 0; i < myChar.arrItemBag.Length; ++i)
                    {
                        Item var20 = myChar.arrItemBag[i];
                        if (check_del(var20))
                        {
                            Service.gI().saleItem2(var20.indexUI, 1);
                            Thread.Sleep(50);
                        }
                    }
                }
            }
            catch (Exception var4)
            {
                Out.LogError(var4.Message);
            }
        }
        public static void Run()
        {
            int myToken = System.Threading.Volatile.Read(ref runToken);
            try
            {
                while (DkChay && myToken == System.Threading.Volatile.Read(ref runToken))
                {
                    long num = mSystem.currentTimeMillis();
                    try
                    {
                        Char var3 = Char.getMyChar();
                        if (T != null)
                        {

                            T.Run();
                        }
                        autoDell();
                    }
                    catch (Exception)
                    {
                    }
                    long num2 = mSystem.currentTimeMillis() - num;
                    if (mSystem.currentTimeMillis() - num < 100)
                    {
                        Thread.Sleep((int)(100 - num2));
                    }
                    else
                    {
                        Thread.Sleep(0);
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        public static void SwitchToMe()
        {
            if (!DkChay || GetThread == null || !GetThread.IsAlive)
            {
                System.Threading.Interlocked.Increment(ref runToken);
                DkChay = true;
                GetthreadStart = Run;
                GetThread = global::GameContext.CreateThread(GetthreadStart, isBackground: true);
                GetThread.Start();
            }
            CharIDSave = Char.getMyChar().charID;

        }

        public static void Abort()
        {
            if (T != null)
            {
                T = null;
            }
            Clock.isAutoZoneRequest = false;
            Clock.CancelLock();
            Clock.HuyLockZone();
            TileMap.HuyLockMap();
            AutoNVHN.WakeSleep();
            if (DkChay && (GetThread == null || !GetThread.IsAlive))
            {
                System.Threading.Interlocked.Increment(ref runToken);
                GetthreadStart = Run;
                GetThread = global::GameContext.CreateThread(GetthreadStart, isBackground: true);
                GetThread.Start();
            }
        }

        public static void Stop()
        {
            Auto t = T;
            DkChay = false;
            System.Threading.Interlocked.Increment(ref runToken);
            if (T != null)
            {
                T = null;
            }
            Clock.isAutoZoneRequest = false;
            Clock.CancelLock();
            Clock.HuyLockZone();
            TileMap.HuyLockMap();
            AutoNVHN.WakeSleep();
            GetThread = null;
            GetthreadStart = null;
            T = t;

        }

        public static void S(Auto auto)
        {
            auto.T = T;
            T = auto;
        }

        public static bool boolItemBagId(int paramInt)
        {
            Item[] arrItemBag = Char.getMyChar().arrItemBag;
            for (int i = 0; i < arrItemBag.Length; i++)
            {
                if (arrItemBag[i] != null && arrItemBag[i].template.id == paramInt)
                {
                    return true;
                }
            }
            return false;
        }
    private static ref long lastTimeSelfDie => ref _S.lastTimeSelfDie;

        public static void Die()
        {
            Char myChar = Char.getMyChar();
            if (myChar == null || Auto.isDie(myChar))
            {
                return;
            }
            long now = mSystem.currentTimeMillis();
            if (now - lastTimeSelfDie < 400L)
            {
                return;
            }
            lastTimeSelfDie = now;
            Service.gI().requestSelfDie();
        }

        public static int YDirt(int cx, int cy)
        {
            cy = TileMap.tileYofPixel(cy);
            for (int i = 0; i < 240; i++)
            {
                int num = cy + i * 12;
                if (TileMap.tileTypeAt(cx, num, 2))
                {
                    return num;
                }
            }
            for (int j = 0; j < 240; j++)
            {
                int num2 = cy + j * 12;
                if (TileMap.tileTypeAt(cx, num2, 2))
                {
                    return num2;
                }
            }
            return cy;
        }

        public static void PaintG(mGraphics g)
        {
        }
        public static void Update()
        {

        }
        public static void TS(int templateId, int mobId = -1)
        {
            tanSat.update(templateId, mobId);
            S(tanSat);
        }


        public static void ATNVHN()
        {
            autoNVHN.update();
            S(autoNVHN);
        }

        public static void TimBoss()
        {
            GameScr.isTudanh = false;
            GameScr.auto = 0;
            AutoLatHinh.Stop();
            DkChay = true;
            Abort();
            if (autoTimBoss == null)
            {
                autoTimBoss = new AutoTimBoss();
            }
            autoTimBoss.StartOnCurrentMap();
            autoTimBoss.T = null;
            T = autoTimBoss;
        }

        public static void PKBoss(int targetZone = -2)
        {
            GameScr.isTudanh = false;
            GameScr.auto = 0;
            AutoLatHinh.Stop();
            DkChay = true;
            Abort();
            if (autoPKBoss == null)
            {
                autoPKBoss = new AutoPKBoss();
            }
            autoPKBoss.StartOnCurrentMap(targetZone);
            autoPKBoss.T = null;
            T = autoPKBoss;
        }

        public static bool ToBoolean(int value)
        {
            return value.Equals(0);
        }

        public static int ToInt32(bool value)
        {
            if (value.Equals(obj: true))
            {
                return 0;
            }
            return 1;
        }

        public static void LoadAuto()
        {
            bagshort = false;
            global::GameScr.LoadAutoSettings();
        }

        public static void SaveAuto()
        {
            timeChangeZone = 0L;
            global::GameScr.SaveAutoSettings();
        }



        public static void atcAutoUse(Item item)
        {

            try
            {
                int var1 = 0;
                do
                {
                    if (!(GameCanvas.currentScreen is GameScr))
                    {
                        return;
                    }
                    if (mSystem.currentTimeMillis() - timeAutouse >= 50)
                    {
                        Service.gI().useItem(item.indexUI);
                        Thread.Sleep(50);
                        timeAutouse = mSystem.currentTimeMillis();
                        var1++;
                        if ((var1 >= item.quantity))
                        {
                            break;
                        }
                    }
                } while (Char.solg_hanhtrang() > 0);
            }
            catch (Exception)
            {

            }
        }
    }
}
