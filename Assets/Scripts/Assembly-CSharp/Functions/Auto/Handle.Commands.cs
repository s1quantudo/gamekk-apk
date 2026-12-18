using System;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Functions.Auto
{
    public partial class Handle
    {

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

        public static void EnsureWorkerRunning()
        {
            if (!DkChay || GetThread == null || !GetThread.IsAlive)
            {
                System.Threading.Interlocked.Increment(ref runToken);
                DkChay = true;
                GetthreadStart = Run;
                GetThread = global::GameContext.CreateThread(GetthreadStart, isBackground: true);
                GetThread.Start();
            }
        }

        public static void SwitchToMe()
        {
            EnsureWorkerRunning();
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
            EnsureWorkerRunning();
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
            EnsureWorkerRunning();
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
            EnsureWorkerRunning();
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
