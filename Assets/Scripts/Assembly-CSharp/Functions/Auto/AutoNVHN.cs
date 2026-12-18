using System;
using System.Threading;

namespace Functions.Auto
{
    public class AutoNVHN : Auto
    {

    public new sealed class __TabState
    {
        public bool start;
        public String[] textNpc;
        public int countNv;
        public object objTask;
        public bool isTask;
        public object objSleep;
    }

    private static void _InitTabState(__TabState s)
    {
            objTask = new object();
            objSleep = new object();

            init();

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_AutoNVHN;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_AutoNVHN = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref bool start => ref _S.start;
    private static ref String[] textNpc => ref _S.textNpc;
    private static ref int countNv => ref _S.countNv;
        private TaskOrder taskOder;
    public static ref object objTask => ref _S.objTask;
    public static ref bool isTask => ref _S.isTask;
    public static ref object objSleep => ref _S.objSleep;
        public static void init()
        {
            start = false;
            textNpc = new String[] { "Hôm nay con đã làm hết nhiệm vụ ta giao. Hãy quay lại vào ngày hôm sau.", "Đây là lần nhận nhiệm vụ thứ ", " trong ngày hôm nay. Mỗi ngày được nhận tối đa 20 lần con nhé." };
        }

        private const string TEXT_DONE_20 = "Con đã hoàn thành đủ 20 nhiệm vụ hằng ngày hôm nay rồi.";

        public static void checkText(String var0)
        {
            if (string.IsNullOrEmpty(var0))
            {
                return;
            }

            // Kiểm tra chuỗi hoàn thành hết nhiệm vụ ngày
            if (var0.Equals(textNpc[0]) || var0.Equals(TEXT_DONE_20))
            {
                countNv = 21;
                Clock.CancelLock();
            }
            else
            {
                // Tìm vị trí bắt đầu của phần chuỗi "Đây là lần nhận nhiệm vụ thứ "
                int var1 = var0.IndexOf(textNpc[1]);

                if (var1 >= 0)
                {
                    // Tìm vị trí kết thúc của phần chuỗi " trong ngày hôm nay."
                    int var2 = var0.IndexOf(textNpc[2], var1);

                    if (var2 >= 0)
                    {
                        // Lấy chuỗi số lần nhận nhiệm vụ
                        string taskCountStr = var0.Substring(var1 + textNpc[1].Length, var2 - (var1 + textNpc[1].Length)).Trim();

                        try
                        {
                            // Chuyển chuỗi thành số nguyên
                            countNv = int.Parse(taskCountStr);
                            return;
                        }
                        catch (Exception e)
                        {
                            UnityEngine.Debug.LogError("Error parsing task count: " + e.Message);
                        }
                    }
                }
            }
        }


        public void update()
        {
            countNv = 0;
            this.taskOder = Char.FindTask(0);
            this.Update();
        }
        public void getTask()
        {
            this.taskOder = Char.FindTask(0);
        }
        public void Pick(int npcId, int menuId, int optionId = 0)
        {
            Npc npc = Char.FindNpc(npcId);
            if (npc != null)
            {
                Char.Move(npc.cx, npc.cy);
                Service.gI().menu(-1, npcId, menuId, optionId);

            }
        }
        public override void Run()
        {
            if (Auto.isDie(Char.getMyChar()))
            {
                Hoisinh(isWait: true);
                Sleep(500);

            }
            else
            {
                //Actions.isThuLinh = false;
                //Actions.isTinhAnh = false;
                Default();
                Start();
            }
        }

        public void Start()
        {
            if (countNv <= 20)
            {



                if (TileMap.isTruong(TileMap.mapID))
                {
                    if (this.taskOder == null)
                    {
                        Handle.Paint("Nhận NV " + (countNv + 1) + "/20");
                        Pick(25, 0, 0);
                        Clock.Lock();
                        this.taskOder = Char.FindTask(0);
                        return;
                    }

                    if (this.taskOder.count >= this.taskOder.maxCount)
                    {
                        if (Char.checkBag() <= 0)
                        {
                            Handle.Paint("Hành trang đầy");
                            return;
                        }

                        Handle.Paint("Hoàn thành NV " + countNv + "/20");
                        Pick(25, 0, 2);
                        this.taskOder = null;
                        return;
                    }

                    Handle.Paint("Đi làm NV " + countNv + "/20");
                    Pick(25, 0, 3);
                    TileMap.LockMap(3000);
                    if (this.zoneID >= 0 && TileMap.zoneID != this.zoneID)
                    {
                        this.ChuyenKhu(this.zoneID);
                    }
                    else if (this.zoneID == -1)
                    {
                        this.RandomZone();
                    }
                    return;
                }
                if (this.taskOder != null)
                {
                    if (TileMap.mapID == this.taskOder.mapId)
                    {

                        if (this.taskOder.count >= this.taskOder.maxCount)
                        {
                            Handle.Die();
                            return;
                        }

                        this.Attack(this.taskOder.killId, -1);

                        if (start)
                        {
                            string mobName = (Mob.arrMobTemplate != null && this.taskOder.killId >= 0 && this.taskOder.killId < Mob.arrMobTemplate.Length && Mob.arrMobTemplate[this.taskOder.killId] != null) ? Mob.arrMobTemplate[this.taskOder.killId].name : string.Empty;
                            Handle.Paint("Nhiệm vụ " + countNv + "/20:" + this.taskOder.count + "/" + this.taskOder.maxCount + " " + mobName);
                            start = false;
                        }
                        return;
                    }

                }
                Go(1, -2);

            }
            else
            {
                Handle.Paint("Hoàn thành!");
                Handle.Abort();
            }
        }

        public static void Sleep(int milisSeconds = 1000)
        {
            lock (objSleep)
            {
                Monitor.Wait(objSleep, milisSeconds);
            }
        }

        public static void WakeSleep()
        {
            lock (objSleep)
            {
                Monitor.PulseAll(objSleep);
            }
        }
        public override string ToString()
        {
            return "Auto Nhiệm vụ hằng ngày: " + countNv + "/20";
        }

    }
}
