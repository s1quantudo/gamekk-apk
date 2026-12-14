using System;
using Functions.Auto;

namespace Functions.Auto
{
    public class AutoLatHinh
    {
        public const long MIN_SAFE_DELAY_MS = 520L;
        private const long NPC_OPEN_TIMEOUT_MS = 3500L;
        private const long FLIP_RESPONSE_TIMEOUT_MS = 4000L;

        public static long time = 550L;
        public static int lap;
        public static bool bat;

        private static int flippedCount;
        private static int state; // 0=Idle, 1=WaitingNpcUI, 2=ReadyToFlip, 3=WaitingResponse
        private static long stateTimeMs;
        private static long lastFlipSentMs;

        public static void Start(int count)
        {
            if (count <= 0)
            {
                Stop();
                return;
            }
            if (TileMap.mapID != 72)
            {
                Stop();
                Handle.Paint("Đứng ở Oozaka (map 72) để auto");
                return;
            }
            Char myChar = Char.getMyChar();
            if (myChar == null || myChar.cHP <= 0 || myChar.statusMe == 14 || myChar.statusMe == 5)
            {
                Stop();
                Handle.Paint("Nhân vật chưa sẵn sàng để lật hình");
                return;
            }
            if (Char.solg_hanhtrang() <= 0)
            {
                Stop();
                Handle.Paint("Hành trang đã đầy, dừng auto lật hình!");
                return;
            }

            lap = count;
            flippedCount = 0;
            bat = true;
            lastFlipSentMs = 0L;
            long now = mSystem.currentTimeMillis();
            stateTimeMs = now;

            if (GameScr.isPaintLuckySpin)
            {
                state = 2;
            }
            else
            {
                Npc npc = Char.FindNpc(30);
                if (npc == null)
                {
                    Stop();
                    Handle.Paint("Không tìm thấy NPC Lật Hình ở khu này");
                    return;
                }
                if (Math.abs(myChar.cx - npc.cx) > 22 || Math.abs(myChar.cy - npc.cy) > 22)
                {
                    Char.Move(npc.cx, npc.cy);
                }
                myChar.npcFocus = npc;
                Service.gI().menu(-1, 30, 0, 0);
                state = 1;
            }
        }

        public static void Stop(string reason = null)
        {
            bool wasRunning = bat;
            bat = false;
            state = 0;
            flippedCount = 0;
            lap = 0;
            if (wasRunning && GameCanvas.currentDialog == GameCanvas.msgdlg && GameCanvas.msgdlg != null && GameCanvas.msgdlg.isWait)
            {
                GameCanvas.endDlg();
            }
            if (!string.IsNullOrEmpty(reason))
            {
                Handle.Paint(reason);
            }
        }

        public static void OnServerFlipResponse()
        {
            if (!bat)
            {
                return;
            }
            if (state == 3)
            {
                flippedCount++;
                if (flippedCount >= lap)
                {
                    Stop("Auto lật hình hoàn tất (" + flippedCount + " phiếu)!");
                    return;
                }
                state = 2;
                stateTimeMs = mSystem.currentTimeMillis();
            }
        }

        public static void Update()
        {
            if (!bat)
            {
                return;
            }
            try
            {
                if (GameCanvas.currentScreen != GameScr.instance || !Session_ME.gI().isConnected())
                {
                    Stop();
                    return;
                }
                if (TileMap.mapID != 72)
                {
                    Stop("Đã rời Oozaka, dừng auto lật hình");
                    return;
                }
                Char myChar = Char.getMyChar();
                if (myChar == null || myChar.cHP <= 0 || myChar.statusMe == 14 || myChar.statusMe == 5)
                {
                    Stop("Nhân vật đã chết, dừng auto lật hình");
                    return;
                }
                if (GameCanvas.currentDialog == GameCanvas.msgdlg && GameCanvas.msgdlg != null && !GameCanvas.msgdlg.isWait)
                {
                    Stop("Auto lật hình dừng (" + flippedCount + "/" + lap + ")");
                    return;
                }

                long now = mSystem.currentTimeMillis();

                if (state == 1)
                {
                    if (GameScr.isPaintLuckySpin)
                    {
                        state = 2;
                        stateTimeMs = now;
                        return;
                    }
                    if (now - stateTimeMs >= NPC_OPEN_TIMEOUT_MS)
                    {
                        Stop("Không mở được giao diện Lật Hình");
                    }
                    return;
                }

                if (!GameScr.isPaintLuckySpin)
                {
                    Stop("Đã đóng giao diện Lật Hình (" + flippedCount + "/" + lap + ")");
                    return;
                }

                if (Char.solg_hanhtrang() <= 0)
                {
                    Stop("Hành trang đã đầy (" + flippedCount + "/" + lap + "), dừng auto lật hình!");
                    return;
                }

                if (state == 3)
                {
                    if (now - stateTimeMs >= FLIP_RESPONSE_TIMEOUT_MS)
                    {
                        Stop("Dừng auto lật hình do hết phiếu hoặc quá thời gian chờ (" + flippedCount + "/" + lap + ")");
                    }
                    return;
                }

                if (state == 2)
                {
                    if (flippedCount >= lap)
                    {
                        Stop("Auto lật hình hoàn tất (" + flippedCount + " phiếu)!");
                        return;
                    }
                    long effectiveDelay = (time < MIN_SAFE_DELAY_MS) ? MIN_SAFE_DELAY_MS : time;
                    if (lastFlipSentMs > 0L && now - lastFlipSentMs < effectiveDelay)
                    {
                        return;
                    }

                    GameScr.indexSelect = 0;
                    GameScr.indexCard = 0;
                    GameScr.arrItemSprin = null;
                    GameScr.isPaintItemInfo = false;
                    if (GameScr.gI() != null)
                    {
                        GameScr.gI().yenTemp = 0;
                    }

                    lastFlipSentMs = now;
                    stateTimeMs = now;
                    state = 3;
                    Service.gI().selectCard();
                }
            }
            catch (Exception)
            {
                Stop("Đã dừng auto lật hình an toàn");
            }
        }
    }
}
