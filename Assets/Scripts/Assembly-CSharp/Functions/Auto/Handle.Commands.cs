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

        private static bool IsItemInAutoDelList(Item item)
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

        public static bool TrySendAutoSellItem(Item item, bool onMainThread)
        {
            if (item == null || item.template == null)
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
            Service.gI().saleItem2(item.indexUI, 1);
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
                if ((isAutoSellItem || GameScr.cfgAutoSellItem) && (T != null || GameScr.isTudanh || GameScr.auto > 0))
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
                return;
            }

            int slotIndex = item.indexUI;
            short targetItemId = item.template.id;
            bool targetLock = item.isLock;
            int minFreeSlots = GetMinFreeSlotsForAutoUse(targetItemId);
            int myToken = ++st.autoUseRunToken;
            st.autoUseStoppedByServer = false;
            st.acUse = true;

            try
            {
                while (st.acUse && st.autoUseRunToken == myToken)
                {
                    if (!(GameCanvas.currentScreen is GameScr) || Session_ME.gI() == null || !Session_ME.gI().isConnected())
                    {
                        break;
                    }

                    Item cur = GetMatchingBagItem(slotIndex, targetItemId, targetLock);
                    if (cur == null || cur.quantity <= 1)
                    {
                        break;
                    }

                    if (minFreeSlots > 0 && Char.solg_hanhtrang() < minFreeSlots)
                    {
                        Paint("Dừng Mở all: hành trang cần trống tối thiểu " + minFreeSlots + " ô.");
                        break;
                    }

                    int qtyBefore = cur.quantity;
                    long sentAt = mSystem.currentTimeMillis();
                    timeAutouse = sentAt;
                    Service.gI().useItem(slotIndex);

                    bool consumed = false;
                    while (st.acUse && st.autoUseRunToken == myToken && !st.autoUseStoppedByServer)
                    {
                        Thread.Sleep(25);
                        if (!(GameCanvas.currentScreen is GameScr) || Session_ME.gI() == null || !Session_ME.gI().isConnected())
                        {
                            return;
                        }
                        Item after = GetMatchingBagItem(slotIndex, targetItemId, targetLock);
                        if (after == null || after.quantity < qtyBefore)
                        {
                            consumed = true;
                            break;
                        }
                        if (mSystem.currentTimeMillis() - sentAt >= 900L)
                        {
                            break;
                        }
                    }

                    if (!consumed || st.autoUseStoppedByServer || !st.acUse || st.autoUseRunToken != myToken)
                    {
                        break;
                    }

                    Item nextCheck = GetMatchingBagItem(slotIndex, targetItemId, targetLock);
                    if (nextCheck == null || nextCheck.quantity <= 1)
                    {
                        break;
                    }

                    long elapsed = mSystem.currentTimeMillis() - sentAt;
                    if (elapsed < 50L)
                    {
                        Sleep((int)(50L - elapsed));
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
                }
            }
        }
    }
}
