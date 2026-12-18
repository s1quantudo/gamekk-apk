using System.Threading;
using UnityEngine;
namespace Functions.Auto
{
    public class AutoCommand : IActionListener
    {

    public sealed class __TabState
    {
        public AutoCommand select;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_AutoCommand;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_AutoCommand = s;
            }
            return s;
        }
    }
    private static ref AutoCommand select => ref _S.select;

        public static AutoCommand gI()
        {
            if (select == null)
            {
                select = new AutoCommand();
            }
            return select;
        }

        public void perform(int idAction, object p)
        {
            if (idAction == 1)
            {
                string text = " ";
                MyVector myVector;
                (myVector = new MyVector()).addElement(new Command("Tàn sát all", gI(), 2, 0));
                for (int i = 0; i < GameScr.vMob.size(); i++)
                {
                    Mob mob = (Mob)GameScr.vMob.elementAt(i);
                    if (!mob.isBoss && !text.Contains(mob.getTemplate().name))
                    {
                        myVector.addElement(new Command(mob.getTemplate().name, gI(), 3, mob));
                        text += mob.getTemplate().name;
                    }
                }
                GameCanvas.menu.startAt(myVector, 1);
            }
            switch (idAction)
            {
                case 2:
                    Handle.TS(-1);
                    return;
                case 3:
                    Handle.TS(((Mob)p).getTemplate().mobTemplateId);
                    return;
                case 4:
                    Handle.Abort();
                    return;
            }
            Npc npc2;
            if (idAction == 6 && (npc2 = (Npc)p) != null)
            {
                if (Math.abs(npc2.cx - Char.getMyChar().cx) > 22)
                {
                    Char.Move(npc2.cx, npc2.cy);
                }
                Service.gI().openMenu(npc2.template.npcTemplateId);
            }
            switch (idAction)
            {
                case 51:
                    GameScr.HutVatPham = !GameScr.HutVatPham;
                    Handle.Paint(GameScr.HutVatPham ? "Bật hút VP" : "Bật nhặt xa");
                    break;
              
            }
        }

        public static void Menuauto()
        {
            MyVector myVector = new MyVector();
            myVector.addElement(new Command(GameScr.HutVatPham ? "Hút VP" : " Nhặt Xa", gI(), 51, 0));
           
            GameCanvas.menu.startAt(myVector, 11);
        }
    }
}