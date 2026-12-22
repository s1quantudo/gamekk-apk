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
            EnsurePartyGroupLoaded();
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
        public static bool IsItemUnsellableByServer(Item item)
        {
            if (item == null || item.template == null || item.isdontSale())
            {
                return true;
            }
            int id = item.template.id;
            int type = item.template.type;
            if (item.upgrade > 0 && !item.isTypeMounts() && type != global::Item.TYPE_BIKIP && type != global::Item.TYPE_UNKNOW2)
            {
                return true;
            }
            if (id == 652 || id == 653 || id == 654 || id == 655 || id == 477)
            {
                return true;
            }
            if (id == 383 || id == 384 || id == 385 || id == 1382 || id == 1383 || id == 1384 || id == 1385)
            {
                return true;
            }
            return false;
        }

        public static bool IsItemInAutoDelList(Item item)
        {
            if (item == null || item.template == null)
            {
                return false;
            }
            int itemId = item.template.id;
            short[] list = arrItemDell;
            if (list != null)
            {
                for (int i = 0; i < list.Length; ++i)
                {
                    if (list[i] > 0 && itemId == list[i])
                    {
                        return true;
                    }
                }
            }
            short[] cfgList = GameScr.cfgArrItemDell;
            if (cfgList != null && !object.ReferenceEquals(cfgList, list))
            {
                for (int i = 0; i < cfgList.Length; ++i)
                {
                    if (cfgList[i] > 0 && itemId == cfgList[i])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static void DisableAutoSell(string reason, bool saveNow)
        {
            __TabState st = _S;
            bool wasEnabled = st.isAutoSellItem || GameScr.cfgAutoSellItem;
            st.isAutoSellItem = false;
            GameScr.cfgAutoSellItem = false;
            st.lastAutoSellSendMs = 0L;
            st.lastAutoSellSlot = -1;
            st.lastAutoSellItemId = -1;
            st.lastAutoSellQty = 0;
            st.autoSellStallCount = 0;
            if (!wasEnabled)
            {
                return;
            }
            if (saveNow)
            {
                st.pendingSaveAutoSellOff = false;
                try
                {
                    GameScr.SaveAutoSettings();
                }
                catch (Exception)
                {
                }
            }
            else
            {
                st.pendingSaveAutoSellOff = true;
            }
            if (!string.IsNullOrEmpty(reason))
            {
                Paint(reason);
            }
        }

        public static void FlushPendingAutoSellSave()
        {
            __TabState st = _S;
            if (st.pendingSaveAutoSellOff)
            {
                st.pendingSaveAutoSellOff = false;
                try
                {
                    GameScr.SaveAutoSettings();
                }
                catch (Exception)
                {
                }
            }
        }

        public static void OnAutoSellSuccess()
        {
            __TabState st = _S;
            st.lastAutoSellSlot = -1;
            st.lastAutoSellItemId = -1;
            st.lastAutoSellQty = 0;
            st.autoSellStallCount = 0;
        }

        public static bool IsActiveAutoUseSlot(Item item)
        {
            __TabState st = _S;
            return st.acUse && item != null && item.template != null
                && item.indexUI == st.autoUseActiveSlot
                && item.template.id == st.autoUseActiveItemId;
        }

        private static bool HasSellableAutoDelItemExcluding(int excludeSlot)
        {
            Char me = Char.getMyChar();
            if (me == null || me.arrItemBag == null)
            {
                return false;
            }
            for (int i = 0; i < me.arrItemBag.Length; i++)
            {
                Item it = me.arrItemBag[i];
                if (it == null || it.template == null || it.indexUI == excludeSlot)
                {
                    continue;
                }
                if (IsItemInAutoDelList(it) && !IsItemUnsellableByServer(it))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool TrySendAutoSellItem(Item item, bool onMainThread)
        {
            if (item == null || item.template == null)
            {
                return false;
            }
            if (IsActiveAutoUseSlot(item))
            {
                return false;
            }
            if (IsItemUnsellableByServer(item))
            {
                DisableAutoSell("Đã tự tắt Auto bán đồ: gặp vật phẩm không thể bán (" + item.template.name + ").", onMainThread);
                return false;
            }
            __TabState st = _S;
            long now = mSystem.currentTimeMillis();
            if (st.lastAutoSellSlot == item.indexUI && st.lastAutoSellItemId == item.template.id && st.lastAutoSellQty == item.quantity)
            {
                if (now - st.lastAutoSellSendMs < 300L)
                {
                    return false;
                }
                st.autoSellStallCount++;
                if (st.autoSellStallCount >= 2)
                {
                    DisableAutoSell("Đã tự tắt Auto bán đồ: không thể bán vật phẩm (" + item.template.name + ").", onMainThread);
                    return false;
                }
            }
            else
            {
                st.autoSellStallCount = 0;
            }
            st.lastAutoSellSendMs = now;
            st.lastAutoSellSlot = item.indexUI;
            st.lastAutoSellItemId = item.template.id;
            st.lastAutoSellQty = item.quantity;
            int sellQty = item.quantity > 1 ? item.quantity : 1;
            Service.gI().saleItem2(item.indexUI, sellQty);
            return true;
        }

        public static void OnAutoSellServerNotice(string message, bool isDialog)
        {
            __TabState st = _S;
            if (!st.isAutoSellItem && !GameScr.cfgAutoSellItem)
            {
                return;
            }
            long now = mSystem.currentTimeMillis();
            if (st.lastAutoSellSendMs <= 0L || now - st.lastAutoSellSendMs > 3000L)
            {
                return;
            }
            if (IsAutoSellRejectMessage(message, isDialog))
            {
                DisableAutoSell("Đã tự tắt Auto bán đồ: gặp vật phẩm không thể bán.", true);
            }
        }

        private static bool IsAutoSellRejectMessage(string message, bool isDialog)
        {
            if (string.IsNullOrEmpty(message))
            {
                return false;
            }
            string lower = message.ToLowerInvariant();
            if (lower.Contains("không thể bán")
                || lower.Contains("khảm ngọc")
                || lower.Contains("đã nâng cấp")
                || lower.Contains("bát bảo")
                || lower.Contains("số lượng bán")
                || lower.Contains("vật phẩm nhiệm vụ")
                || lower.Contains("vật phẩm quý giá")
                || lower.Contains("đang được bảo vệ")
                || lower.Contains("khi đang giao dịch")
                || lower.Contains("chế độ thứ thân")
                || lower.Contains("vượt giới hạn")
                || lower.Contains("số dư yên"))
            {
                return true;
            }
            return isDialog && lower.Contains("không thể") && lower.Contains("bán");
        }

        private static bool check_del(Item item)
        {
            return IsItemInAutoDelList(item);
        }

        private static void autoDell()
        {
            Char myChar = Char.getMyChar();
            try
            {
                if (myChar == null || myChar.arrItemBag == null)
                {
                    return;
                }
                if (!acUse && (isAutoSellItem || GameScr.cfgAutoSellItem) && (T != null || GameScr.isTudanh || GameScr.auto > 0))
                {
                    for (int i = 0; i < myChar.arrItemBag.Length; ++i)
                    {
                        if (!isAutoSellItem && !GameScr.cfgAutoSellItem)
                        {
                            break;
                        }
                        Item var20 = myChar.arrItemBag[i];
                        if (check_del(var20))
                        {
                            if (TrySendAutoSellItem(var20, false))
                            {
                                Thread.Sleep(80);
                            }
                            else if (!isAutoSellItem && !GameScr.cfgAutoSellItem)
                            {
                                break;
                            }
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
                        MaintainPartyGroup();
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
            EnsurePartyGroupLoaded();
        }

        public static void SaveAuto()
        {
            timeChangeZone = 0L;
            global::GameScr.SaveAutoSettings();
        }



        public static int GetMinFreeSlotsForAutoUse(short itemId)
        {
            // Túi Quà Hạ Vũ (434) / Bảo Rương Hạ Vũ (435) yêu cầu tối thiểu 6 ô trống trên server.
            if (itemId == 434 || itemId == 435)
            {
                return 6;
            }
            return 0;
        }

        public static void StopAutoUse()
        {
            __TabState st = _S;
            st.autoUseRunToken++;
            st.acUse = false;
            st.autoUseStoppedByServer = false;
            st.autoUseActiveSlot = -1;
            st.autoUseActiveItemId = -1;
        }

        public static void OnAutoUseServerNotice(string message, bool isDialog)
        {
            __TabState st = _S;
            if (!st.acUse)
            {
                return;
            }
            if (isDialog || IsAutoUseStopMessage(message))
            {
                st.autoUseStoppedByServer = true;
                st.acUse = false;
                st.autoUseActiveSlot = -1;
                st.autoUseActiveItemId = -1;
                st.autoUseRunToken++;
            }
        }

        private static bool IsAutoUseStopMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return false;
            }
            string lower = message.ToLowerInvariant();
            return lower.Contains("hành trang")
                || lower.Contains("ô trống")
                || lower.Contains("chỗ trống")
                || lower.Contains("đã đầy")
                || lower.Contains("không đủ")
                || lower.Contains("không thể")
                || lower.Contains("giới hạn")
                || lower.Contains("kết thúc")
                || lower.Contains("chìa khóa")
                || lower.Contains("chỉ chính thân")
                || lower.Contains("giao dịch")
                || lower.Contains("không còn");
        }

        private static Item GetMatchingBagItem(int slotIndex, short targetItemId, bool targetLock)
        {
            Char me = Char.getMyChar();
            if (me == null || me.arrItemBag == null || slotIndex < 0 || slotIndex >= me.arrItemBag.Length)
            {
                return null;
            }
            Item cur = me.arrItemBag[slotIndex];
            if (cur == null || cur.template == null || cur.template.id != targetItemId || cur.isLock != targetLock)
            {
                return null;
            }
            return cur;
        }

        public static void atcAutoUse(Item item)
        {
            __TabState st = _S;
            if (item == null || item.template == null)
            {
                st.acUse = false;
                st.autoUseActiveSlot = -1;
                st.autoUseActiveItemId = -1;
                return;
            }

            const long OPEN_PACE_MS = 20L;
            const int MAX_IN_FLIGHT = 6;

            int slotIndex = item.indexUI;
            short targetItemId = item.template.id;
            bool targetLock = item.isLock;
            int minFreeSlots = GetMinFreeSlotsForAutoUse(targetItemId);
            int myToken = ++st.autoUseRunToken;
            st.autoUseStoppedByServer = false;
            st.autoUseActiveSlot = slotIndex;
            st.autoUseActiveItemId = targetItemId;
            st.acUse = true;

            int sentTotal = 0;
            int consumedTotal = 0;
            int lastObservedQty = item.quantity;
            long lastProgressMs = mSystem.currentTimeMillis();
            long fullBagWaitStartMs = 0L;

            try
            {
                while (st.acUse && st.autoUseRunToken == myToken && !st.autoUseStoppedByServer)
                {
                    if (!(GameCanvas.currentScreen is GameScr) || Session_ME.gI() == null || !Session_ME.gI().isConnected())
                    {
                        break;
                    }

                    long now = mSystem.currentTimeMillis();
                    Item cur = GetMatchingBagItem(slotIndex, targetItemId, targetLock);
                    if (cur == null || cur.quantity <= 0)
                    {
                        break;
                    }

                    if (cur.quantity < lastObservedQty)
                    {
                        consumedTotal += (lastObservedQty - cur.quantity);
                        lastObservedQty = cur.quantity;
                        lastProgressMs = now;
                    }
                    else if (cur.quantity > lastObservedQty)
                    {
                        lastObservedQty = cur.quantity;
                    }

                    if (minFreeSlots > 0 && Char.solg_hanhtrang() < minFreeSlots)
                    {
                        bool autoSellOn = st.isAutoSellItem || GameScr.cfgAutoSellItem;
                        if (autoSellOn && HasSellableAutoDelItemExcluding(slotIndex))
                        {
                            if (fullBagWaitStartMs == 0L)
                            {
                                fullBagWaitStartMs = now;
                            }
                            if (now - fullBagWaitStartMs < 1500L)
                            {
                                Thread.Sleep(20);
                                continue;
                            }
                        }
                        Paint("Dừng Mở all: hành trang cần trống tối thiểu " + minFreeSlots + " ô.");
                        break;
                    }
                    fullBagWaitStartMs = 0L;

                    int inFlight = sentTotal - consumedTotal;
                    if (inFlight < 0)
                    {
                        inFlight = 0;
                    }

                    if (cur.quantity - inFlight <= 0)
                    {
                        if (now - lastProgressMs >= 900L)
                        {
                            break;
                        }
                        Thread.Sleep(10);
                        continue;
                    }

                    if (inFlight >= MAX_IN_FLIGHT)
                    {
                        if (now - lastProgressMs >= 1200L)
                        {
                            break;
                        }
                        Thread.Sleep(5);
                        continue;
                    }

                    long sentAt = mSystem.currentTimeMillis();
                    timeAutouse = sentAt;
                    Service.gI().useItem(slotIndex);
                    sentTotal++;

                    long elapsed = mSystem.currentTimeMillis() - sentAt;
                    if (elapsed < OPEN_PACE_MS)
                    {
                        Sleep((int)(OPEN_PACE_MS - elapsed));
                    }
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                if (st.autoUseRunToken == myToken)
                {
                    st.acUse = false;
                    st.autoUseActiveSlot = -1;
                    st.autoUseActiveItemId = -1;
                }
            }
        }

        // ==================== CORE PARTY GROUP SYSTEM ====================
        private const string RMS_PARTY_GROUP_KEY = "GameKK_V6Group";
        private static long s_partyConfigVersion = 0L;

        public static string NormalizePartyName(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }
            string s = raw.Trim();
            while (s.StartsWith("["))
            {
                int closeIdx = s.IndexOf(']');
                if (closeIdx < 0)
                {
                    break;
                }
                s = s.Substring(closeIdx + 1).Trim();
            }
            return s;
        }

        public static string GetMyNormalizedName()
        {
            Char me = Char.getMyChar();
            return (me != null) ? NormalizePartyName(me.cName) : string.Empty;
        }

        public static bool IsCurrentPartyLeader()
        {
            Char me = Char.getMyChar();
            if (me == null || GameScr.vParty == null || GameScr.vParty.size() <= 0)
            {
                return false;
            }
            Party leader = GameScr.vParty.elementAt(0) as Party;
            if (leader == null)
            {
                return false;
            }
            if (leader.charId == me.charID)
            {
                return true;
            }
            string myNorm = NormalizePartyName(me.cName);
            string leaderNorm = NormalizePartyName(leader.name);
            return !string.IsNullOrEmpty(myNorm) && string.Equals(myNorm, leaderNorm, StringComparison.OrdinalIgnoreCase);
        }

        public static string GetCurrentPartyLeaderNormalized()
        {
            if (GameScr.vParty == null || GameScr.vParty.size() <= 0)
            {
                return string.Empty;
            }
            Party leader = GameScr.vParty.elementAt(0) as Party;
            return (leader != null) ? NormalizePartyName(leader.name) : string.Empty;
        }

        public static bool IsNameInCurrentParty(string normName)
        {
            if (string.IsNullOrEmpty(normName) || GameScr.vParty == null)
            {
                return false;
            }
            for (int i = 0; i < GameScr.vParty.size(); i++)
            {
                Party pt = GameScr.vParty.elementAt(i) as Party;
                if (pt != null && string.Equals(NormalizePartyName(pt.name), normName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static void EnsurePartyGroupLoaded()
        {
            __TabState st = _S;
            long ver = System.Threading.Interlocked.Read(ref s_partyConfigVersion);
            if (st.partyConfigLoaded && st.loadedPartyConfigVersion == ver)
            {
                return;
            }
            st.partyConfigLoaded = true;
            st.loadedPartyConfigVersion = ver;
            try
            {
                string raw = RMS.loadRMSString(RMS_PARTY_GROUP_KEY);
                lock (st.savedPartyMembers)
                {
                    st.savedPartyLeader = string.Empty;
                    st.savedPartyMembers.Clear();
                    if (!string.IsNullOrEmpty(raw))
                    {
                        string[] parts = raw.Split('|');
                        if (parts.Length >= 1)
                        {
                            st.savedPartyLeader = NormalizePartyName(parts[0]);
                        }
                        if (parts.Length >= 2 && !string.IsNullOrEmpty(parts[1]))
                        {
                            string[] mems = parts[1].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int i = 0; i < mems.Length; i++)
                            {
                                string mn = NormalizePartyName(mems[i]);
                                if (!string.IsNullOrEmpty(mn) && !ContainsIgnoreCase(st.savedPartyMembers, mn))
                                {
                                    st.savedPartyMembers.Add(mn);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private static bool ContainsIgnoreCase(System.Collections.Generic.List<string> list, string target)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], target, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void SavePartyGroupConfig()
        {
            __TabState st = _S;
            string payload;
            lock (st.savedPartyMembers)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(st.savedPartyLeader ?? string.Empty).Append('|');
                for (int i = 0; i < st.savedPartyMembers.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(st.savedPartyMembers[i]);
                }
                payload = sb.ToString();
            }
            try
            {
                RMS.saveRMSString(RMS_PARTY_GROUP_KEY, payload);
            }
            catch (Exception)
            {
            }
            long newVer = System.Threading.Interlocked.Increment(ref s_partyConfigVersion);
            st.partyConfigLoaded = true;
            st.loadedPartyConfigVersion = newVer;
        }

        public static bool IsSavedPartyLeader(string rawName)
        {
            EnsurePartyGroupLoaded();
            string norm = NormalizePartyName(rawName);
            __TabState st = _S;
            return !string.IsNullOrEmpty(norm)
                && !string.IsNullOrEmpty(st.savedPartyLeader)
                && string.Equals(norm, st.savedPartyLeader, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSavedPartyMember(string rawName)
        {
            EnsurePartyGroupLoaded();
            string norm = NormalizePartyName(rawName);
            if (string.IsNullOrEmpty(norm))
            {
                return false;
            }
            __TabState st = _S;
            lock (st.savedPartyMembers)
            {
                return ContainsIgnoreCase(st.savedPartyMembers, norm);
            }
        }

        public static bool AmISavedLeader()
        {
            string myNorm = GetMyNormalizedName();
            return !string.IsNullOrEmpty(myNorm) && IsSavedPartyLeader(myNorm);
        }

        public static void AddSavedPartyMember(string rawName)
        {
            EnsurePartyGroupLoaded();
            string norm = NormalizePartyName(rawName);
            string myNorm = GetMyNormalizedName();
            if (string.IsNullOrEmpty(norm))
            {
                Paint("Tên thành viên không hợp lệ");
                return;
            }
            if (string.Equals(norm, myNorm, StringComparison.OrdinalIgnoreCase))
            {
                Paint("Không thể tự thêm chính mình vào danh sách nhóm");
                return;
            }
            __TabState st = _S;
            lock (st.savedPartyMembers)
            {
                if (string.IsNullOrEmpty(st.savedPartyLeader))
                {
                    st.savedPartyLeader = myNorm;
                }
                if (!ContainsIgnoreCase(st.savedPartyMembers, norm))
                {
                    if (st.savedPartyMembers.Count >= 5)
                    {
                        Paint("Danh sách nhóm đã đủ 5 thành viên");
                        return;
                    }
                    st.savedPartyMembers.Add(norm);
                }
            }
            SavePartyGroupConfig();
            Service.gI().addParty(norm);
            Paint("Đã thêm & mời nhóm: " + norm);
        }

        public static void SaveCurrentPartyGroup()
        {
            EnsurePartyGroupLoaded();
            __TabState st = _S;
            if (GameScr.vParty != null && GameScr.vParty.size() > 0)
            {
                Party leader = GameScr.vParty.elementAt(0) as Party;
                string leaderNorm = (leader != null) ? NormalizePartyName(leader.name) : GetMyNormalizedName();
                int count = 0;
                lock (st.savedPartyMembers)
                {
                    st.savedPartyLeader = leaderNorm;
                    st.savedPartyMembers.Clear();
                    for (int i = 1; i < GameScr.vParty.size(); i++)
                    {
                        Party pt = GameScr.vParty.elementAt(i) as Party;
                        if (pt == null) continue;
                        string mn = NormalizePartyName(pt.name);
                        if (!string.IsNullOrEmpty(mn) && !string.Equals(mn, leaderNorm, StringComparison.OrdinalIgnoreCase) && !ContainsIgnoreCase(st.savedPartyMembers, mn))
                        {
                            st.savedPartyMembers.Add(mn);
                        }
                    }
                    count = st.savedPartyMembers.Count;
                }
                SavePartyGroupConfig();
                Paint("Đã lưu nhóm: NT " + leaderNorm + " (" + count + " TV)");
                return;
            }
            int savedCount = 0;
            string savedLeader;
            lock (st.savedPartyMembers)
            {
                if (string.IsNullOrEmpty(st.savedPartyLeader) && st.savedPartyMembers.Count > 0)
                {
                    st.savedPartyLeader = GetMyNormalizedName();
                }
                savedLeader = st.savedPartyLeader;
                savedCount = st.savedPartyMembers.Count;
            }
            if (!string.IsNullOrEmpty(savedLeader) && savedCount > 0)
            {
                SavePartyGroupConfig();
                Paint("Đã lưu lại nhóm: NT " + savedLeader + " (" + savedCount + " TV)");
            }
            else
            {
                Paint("Chưa có nhóm để lưu (dùng addn để thêm TV trước)");
            }
        }

        public static void ClearSavedPartyGroup()
        {
            EnsurePartyGroupLoaded();
            __TabState st = _S;
            lock (st.savedPartyMembers)
            {
                st.savedPartyLeader = string.Empty;
                st.savedPartyMembers.Clear();
            }
            SavePartyGroupConfig();
            Paint("Đã xóa danh sách nhóm đã lưu");
        }

        public static void SendPartyInviteOrPull()
        {
            EnsurePartyGroupLoaded();
            __TabState st = _S;
            System.Collections.Generic.List<string> membersCopy;
            lock (st.savedPartyMembers)
            {
                membersCopy = new System.Collections.Generic.List<string>(st.savedPartyMembers);
            }
            if (membersCopy.Count > 0 && (IsCurrentPartyLeader() || AmISavedLeader()))
            {
                if (GameScr.vParty == null || GameScr.vParty.size() == 0)
                {
                    Service.gI().createParty();
                }
                bool isPkBoss = (T is AutoPKBoss);
                int targetZone = isPkBoss ? T.zoneID : TileMap.zoneID;
                for (int i = 0; i < membersCopy.Count; i++)
                {
                    string mem = membersCopy[i];
                    if (!IsNameInCurrentParty(mem))
                    {
                        Service.gI().addParty(mem);
                    }
                    if (isPkBoss)
                    {
                        Service.gI().chatPrivate(mem, "pkm " + TileMap.mapID, false, -1, -1);
                        if (targetZone >= 0)
                        {
                            Service.gI().chatPrivate(mem, "pkk " + targetZone, false, -1, -1);
                        }
                    }
                    else
                    {
                        Service.gI().chatPrivate(mem, "map " + TileMap.mapID, false, -1, -1);
                        Service.gI().chatPrivate(mem, "khu " + TileMap.zoneID, false, -1, -1);
                    }
                }
                Paint("Đã mời & kéo nhóm (" + membersCopy.Count + " TV) về Map " + TileMap.mapID + " K" + TileMap.zoneID);
                return;
            }
            Char myChar = Char.getMyChar();
            if (myChar != null && myChar.charFocus != null)
            {
                Service.gI().addParty(myChar.charFocus.cName);
                Paint("Mời nhóm: " + myChar.charFocus.cName);
            }
            else
            {
                Paint("Chọn người chơi, dùng addn/sn, hoặc gõ: pt <tên>");
            }
        }

        public static bool RequirePartyLeaderForCommand(string cmdName)
        {
            if (GameScr.vParty == null || GameScr.vParty.size() <= 0)
            {
                Paint("Bạn chưa có nhóm để dùng lệnh " + cmdName);
                return false;
            }
            if (!IsCurrentPartyLeader())
            {
                Paint("Chỉ nhóm trưởng mới được dùng lệnh " + cmdName);
                return false;
            }
            return true;
        }

        public static void StartGroupTanSat(int templateId, bool isTaThu, int targetMapId, int targetZoneId, bool broadcast)
        {
            GameScr.isTudanh = false;
            GameScr.auto = 0;
            AutoLatHinh.Stop();
            DkChay = true;
            Abort();
            if (tanSat == null)
            {
                tanSat = new TanSat();
            }
            tanSat.update(templateId, -1);
            tanSat.mapID = targetMapId;
            tanSat.zoneID = targetZoneId;
            tanSat.isGroup = true;
            tanSat.isTaThuGroup = isTaThu;
            tanSat.T = null;
            T = tanSat;
            EnsureWorkerRunning();
            if (broadcast && IsCurrentPartyLeader() && GameScr.vParty != null && GameScr.vParty.size() > 1)
            {
                if (isTaThu)
                {
                    Service.gI().chatParty("att " + targetMapId + " " + targetZoneId + " " + templateId, false, -1, -1);
                }
                else if (templateId == -1)
                {
                    Service.gI().chatParty("tsa " + targetMapId + " " + targetZoneId, false, -1, -1);
                }
                else
                {
                    Service.gI().chatParty("ts " + targetMapId + " " + targetZoneId + " " + templateId, false, -1, -1);
                }
            }
        }

        public static void StartBuffGroup(bool canBuff, bool canRevive, int targetMapId, int targetZoneId)
        {
            GameScr.isTudanh = false;
            GameScr.auto = 0;
            AutoLatHinh.Stop();
            DkChay = true;
            Abort();
            if (autoBuffGroup == null)
            {
                autoBuffGroup = new AutoBuffGroup();
            }
            autoBuffGroup.Start(canBuff, canRevive, targetMapId, targetZoneId);
            autoBuffGroup.T = null;
            T = autoBuffGroup;
            EnsureWorkerRunning();
        }

        public static void SyncPartyPkBossStart(int mapId, int zoneId)
        {
            if (!IsCurrentPartyLeader() || GameScr.vParty == null || GameScr.vParty.size() <= 1)
            {
                return;
            }
            if (autoPKBoss != null)
            {
                autoPKBoss.isGroup = true;
            }
            Service.gI().chatParty("pkm " + mapId, false, -1, -1);
            if (zoneId >= 0)
            {
                Service.gI().chatParty("pkk " + zoneId, false, -1, -1);
            }
        }

        public static void BroadcastPartyZoneChange(int newZone)
        {
            if (newZone < 0 || !IsCurrentPartyLeader() || GameScr.vParty == null || GameScr.vParty.size() <= 1)
            {
                return;
            }
            Service.gI().chatParty("khu " + newZone, false, -1, -1);
        }

        public static void BroadcastPartyPkBossZone(int newZone)
        {
            if (newZone < 0 || !IsCurrentPartyLeader() || GameScr.vParty == null || GameScr.vParty.size() <= 1)
            {
                return;
            }
            Service.gI().chatParty("pkk " + newZone, false, -1, -1);
        }

        public static bool TryAutoAcceptSavedPartyInvite(int charId, string inviterName)
        {
            try
            {
                EnsurePartyGroupLoaded();
                if (IsSavedPartyLeader(inviterName))
                {
                    Service.gI().addPartyAccept(charId);
                    Paint("Tự nhận lời mời nhóm từ " + NormalizePartyName(inviterName));
                    return true;
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        public static bool IsSavedMemberPartyRequest(string requesterName)
        {
            try
            {
                EnsurePartyGroupLoaded();
                return IsSavedPartyMember(requesterName);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void OnPartyOrPrivateChat(string whoChat, string text, bool isPartyChat)
        {
            try
            {
                if (string.IsNullOrEmpty(whoChat) || string.IsNullOrEmpty(text))
                {
                    return;
                }
                EnsurePartyGroupLoaded();
                string senderNorm = NormalizePartyName(whoChat);
                string myNorm = GetMyNormalizedName();
                if (string.IsNullOrEmpty(senderNorm) || string.Equals(senderNorm, myNorm, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
                string curLeader = GetCurrentPartyLeaderNormalized();
                bool isCurLeader = !string.IsNullOrEmpty(curLeader) && string.Equals(senderNorm, curLeader, StringComparison.OrdinalIgnoreCase);
                bool isSavedLeader = IsSavedPartyLeader(senderNorm);
                if (!isCurLeader && !isSavedLeader)
                {
                    return;
                }
                string[] tok = text.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (tok.Length == 0)
                {
                    return;
                }
                string cmd = tok[0].ToLower();
                if (cmd.Equals("pe"))
                {
                    GameScr.isTudanh = false;
                    GameScr.auto = 0;
                    AutoLatHinh.Stop();
                    Abort();
                    Paint("Nhóm trưởng dừng auto");
                    return;
                }
                if (cmd.Equals("pke"))
                {
                    if (T is AutoPKBoss)
                    {
                        Abort();
                        Paint("Nhóm trưởng dừng PK Boss");
                    }
                    return;
                }
                if (cmd.Equals("tsa") && tok.Length >= 3)
                {
                    int mId, zId;
                    if (int.TryParse(tok[1], out mId) && int.TryParse(tok[2], out zId))
                    {
                        if (T is AutoBuffGroup bg)
                        {
                            bg.mapID = mId;
                            bg.zoneID = zId;
                            Paint("Quạt nhóm theo NT -> Map " + mId + " K" + zId);
                        }
                        else
                        {
                            StartGroupTanSat(-1, false, mId, zId, false);
                            Paint("Tàn sát nhóm (all) Map " + mId + " K" + zId);
                        }
                    }
                    return;
                }
                if (cmd.Equals("ts") && tok.Length >= 4)
                {
                    int mId, zId, tplId;
                    if (int.TryParse(tok[1], out mId) && int.TryParse(tok[2], out zId) && int.TryParse(tok[3], out tplId))
                    {
                        if (T is AutoBuffGroup bg)
                        {
                            bg.mapID = mId;
                            bg.zoneID = zId;
                            Paint("Quạt nhóm theo NT -> Map " + mId + " K" + zId);
                        }
                        else
                        {
                            StartGroupTanSat(tplId, false, mId, zId, false);
                            Paint("Tàn sát nhóm Map " + mId + " K" + zId);
                        }
                    }
                    return;
                }
                if (cmd.Equals("att") && tok.Length >= 4)
                {
                    int mId, zId, tplId;
                    if (int.TryParse(tok[1], out mId) && int.TryParse(tok[2], out zId) && int.TryParse(tok[3], out tplId))
                    {
                        if (T is AutoBuffGroup bg)
                        {
                            bg.mapID = mId;
                            bg.zoneID = zId;
                            Paint("Quạt nhóm theo NT -> Map " + mId + " K" + zId);
                        }
                        else
                        {
                            StartGroupTanSat(tplId, true, mId, zId, false);
                            Paint("Tà thú nhóm Map " + mId + " K" + zId);
                        }
                    }
                    return;
                }
                if (cmd.Equals("khu") && tok.Length >= 2)
                {
                    int zId;
                    if (int.TryParse(tok[1], out zId) && zId >= 0)
                    {
                        if (T != null && T.isGroup)
                        {
                            T.zoneID = zId;
                            Paint("Theo nhóm trưởng sang khu " + zId);
                        }
                        else if (!isPartyChat)
                        {
                            int targetZ = zId;
                            global::GameContext.StartThread((ThreadStart)delegate
                            {
                                try
                                {
                                    long waitStart = mSystem.currentTimeMillis();
                                    while ((TileMap.IsDangGoMap || GameCanvas.isLoading || Char.ischangingMap) && mSystem.currentTimeMillis() - waitStart < 12000L)
                                    {
                                        Sleep(100);
                                    }
                                    if (TileMap.isHD(TileMap.mapID) || TileMap.zoneID == targetZ)
                                    {
                                        return;
                                    }
                                    if (!Char.HasChangeZoneItem())
                                    {
                                        Npc npc13 = Char.FindNpc(13);
                                        Char me = Char.getMyChar();
                                        if (npc13 == null || me == null)
                                        {
                                            return;
                                        }
                                        if (global::Math.abs(me.cx - npc13.cx) > 22 || global::Math.abs(me.cy - npc13.cy) > 22)
                                        {
                                            Char.Move(npc13.cx, npc13.cy);
                                            Sleep(60);
                                        }
                                    }
                                    Service.gI().requestChangeZone(targetZ, -1);
                                }
                                catch (Exception)
                                {
                                }
                            }, isBackground: true);
                        }
                    }
                    return;
                }
                if (cmd.Equals("map") && tok.Length >= 2)
                {
                    int mId;
                    if (int.TryParse(tok[1], out mId) && mId >= 0)
                    {
                        if (T != null && T.isGroup)
                        {
                            T.mapID = mId;
                        }
                        else if (!isPartyChat && TileMap.mapID != mId && !TileMap.isHD(TileMap.mapID) && !TileMap.isHD(mId))
                        {
                            GoMap(mId);
                        }
                    }
                    return;
                }
                if (cmd.Equals("pkm") && tok.Length >= 2)
                {
                    int mId;
                    if (int.TryParse(tok[1], out mId) && mId >= 0)
                    {
                        if (T is AutoBuffGroup bg)
                        {
                            bg.mapID = mId;
                            Paint("Quạt nhóm theo PK Boss Map " + mId);
                        }
                        else
                        {
                            PKBoss(-2);
                            if (autoPKBoss != null)
                            {
                                autoPKBoss.mapID = mId;
                                autoPKBoss.isGroup = true;
                            }
                            Paint("PK Boss nhóm -> Map " + mId);
                        }
                    }
                    return;
                }
                if (cmd.Equals("pkk") && tok.Length >= 2)
                {
                    int zId;
                    if (int.TryParse(tok[1], out zId) && zId >= 0)
                    {
                        if (T is AutoBuffGroup bg)
                        {
                            bg.zoneID = zId;
                            Paint("Quạt nhóm sang khu Boss " + zId);
                        }
                        else if (T is AutoPKBoss pkb)
                        {
                            pkb.zoneID = zId;
                            pkb.isGroup = true;
                            Paint("PK Boss nhóm -> Khu " + zId);
                        }
                        else
                        {
                            PKBoss(zId);
                            if (autoPKBoss != null)
                            {
                                autoPKBoss.isGroup = true;
                            }
                            Paint("PK Boss nhóm -> Khu " + zId);
                        }
                    }
                    return;
                }
            }
            catch (Exception)
            {
            }
        }

        private static bool CanSendPartyActionWithCooldown(__TabState st, string key, long cooldownMs, long now)
        {
            long last;
            if (st.partyInviteCooldowns.TryGetValue(key, out last) && now - last < cooldownMs)
            {
                return false;
            }
            st.partyInviteCooldowns[key] = now;
            return true;
        }

        private static void MaintainPartyGroup()
        {
            __TabState st = _S;
            long now = mSystem.currentTimeMillis();
            if (now - st.lastPartyMaintainMs < 5000L)
            {
                return;
            }
            st.lastPartyMaintainMs = now;
            if (!st.partyConfigLoaded || string.IsNullOrEmpty(st.savedPartyLeader))
            {
                return;
            }
            if (!(GameCanvas.currentScreen is GameScr) || GameCanvas.isLoading || Char.ischangingMap)
            {
                return;
            }
            Char myChar = Char.getMyChar();
            if (myChar == null)
            {
                return;
            }
            string myNorm = NormalizePartyName(myChar.cName);
            if (string.IsNullOrEmpty(myNorm))
            {
                return;
            }
            string leaderNorm;
            System.Collections.Generic.List<string> membersCopy;
            lock (st.savedPartyMembers)
            {
                leaderNorm = st.savedPartyLeader;
                membersCopy = new System.Collections.Generic.List<string>(st.savedPartyMembers);
            }
            if (string.IsNullOrEmpty(leaderNorm))
            {
                return;
            }
            if (string.Equals(myNorm, leaderNorm, StringComparison.OrdinalIgnoreCase))
            {
                if (membersCopy.Count == 0)
                {
                    return;
                }
                if (GameScr.vParty == null || GameScr.vParty.size() == 0)
                {
                    if (CanSendPartyActionWithCooldown(st, "__create__", 10000L, now))
                    {
                        Service.gI().createParty();
                    }
                    return;
                }
                if (!IsCurrentPartyLeader() || GameScr.vParty.size() >= 6)
                {
                    return;
                }
                if (GameScr.vCharInMap == null)
                {
                    return;
                }
                for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                {
                    Char ch = GameScr.vCharInMap.elementAt(i) as Char;
                    if (ch == null || !ch.isHuman) continue;
                    string cn = NormalizePartyName(ch.cName);
                    if (string.IsNullOrEmpty(cn) || IsNameInCurrentParty(cn)) continue;
                    if (ContainsIgnoreCase(membersCopy, cn) && CanSendPartyActionWithCooldown(st, "inv:" + cn, 31000L, now))
                    {
                        Service.gI().addParty(cn);
                    }
                }
            }
            else if (ContainsIgnoreCase(membersCopy, myNorm))
            {
                if (GameScr.vParty != null && GameScr.vParty.size() > 0)
                {
                    return;
                }
                if (GameScr.vCharInMap == null)
                {
                    return;
                }
                for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                {
                    Char ch = GameScr.vCharInMap.elementAt(i) as Char;
                    if (ch == null || !ch.isHuman) continue;
                    string cn = NormalizePartyName(ch.cName);
                    if (string.Equals(cn, leaderNorm, StringComparison.OrdinalIgnoreCase))
                    {
                        if (CanSendPartyActionWithCooldown(st, "req:" + leaderNorm, 31000L, now))
                        {
                            Service.gI().pleaseInputParty(leaderNorm);
                        }
                        break;
                    }
                }
            }
        }
    }
}
