using System;
using System.Threading;

namespace W2
{
    public sealed class X6AutoCommand : IActionListener
    {
        private static X6AutoCommand instance;

        public static X6AutoCommand gI()
        {
            if (instance == null) instance = new X6AutoCommand();
            return instance;
        }

        public void perform(int idAction, object p)
        {
            try
            {
                if (idAction == 6)
                {
                    Npc npc = p as Npc;
                    if (npc == null) return;
                    if (Math.abs(npc.cx - Char.getMyChar().cx) > 22)
                    {
                        Char.Move(npc.cx, npc.cy);
                    }
                    Service.gI().openMenu(npc.template.npcTemplateId);
                }
            }
            catch (Exception)
            {
            }
        }
    }

    public static class X6AutoUse
    {
        private static long timeAutouse;

        public static void atcAutoUse(Item item)
        {
            try
            {
                int used = 0;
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
                        used++;
                        if (used >= item.quantity) break;
                    }
                } while (Char.solg_hanhtrang() > 0);
            }
            catch (Exception)
            {
            }
        }
    }
}
