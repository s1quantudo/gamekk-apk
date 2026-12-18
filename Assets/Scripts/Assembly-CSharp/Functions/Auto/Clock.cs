using System.Threading;
namespace Functions.Auto
{
    public class Clock
    {

    public sealed class __TabState
    {
        public object typeUI2;
        public object typeUI4;
        public object typeUI6;
        public object typeUI7;
        public object typeUI8;
        public object typeUI9;
        public object typeUI14;
        public object typeUI15;
        public object typeUI16;
        public object typeUI18;
        public object typeUI19;
        public object typeUI20;
        public object typeUI21;
        public object typeUI22;
        public object typeUI23;
        public object typeUI24;
        public object typeUI25;
        public object typeUI17;
        public object typeUI26;
        public object typeUI27;
        public object typeUI28;
        public object typeUI29;
        public object typeUI32;
        public object typeUI34;
        public object typeUI35;
        public object typeUI51;
        public bool istypeUI2;
        public bool istypeUI4;
        public bool istypeUI6;
        public bool istypeUI7;
        public bool istypeUI8;
        public bool istypeUI9;
        public bool istypeUI14;
        public bool istypeUI15;
        public bool istypeUI16;
        public bool istypeUI17;
        public bool istypeUI18;
        public bool istypeUI19;
        public bool istypeUI20;
        public bool istypeUI21;
        public bool istypeUI22;
        public bool istypeUI23;
        public bool istypeUI24;
        public bool istypeUI25;
        public bool istypeUI26;
        public bool istypeUI27;
        public bool istypeUI28;
        public bool istypeUI29;
        public bool istypeUI32;
        public bool istypeUI34;
        public bool istypeUI35;
        public bool istypeUI51;
        public object objBuy;
        public bool isBuy;
        public bool f;
        public object r;
        public object objZone;
        public volatile bool isWaitZone;
        public volatile bool isAutoZoneRequest;
    }

    private static void _InitTabState(__TabState s)
    {
        s.f = false;
        s.r = new object();
        s.objZone = new object();
        s.isWaitZone = false;
        s.isAutoZoneRequest = false;
            objBuy = new object();
            typeUI2 = new object();
            typeUI4 = new object();
            typeUI6 = new object();
            typeUI7 = new object();
            typeUI8 = new object();
            typeUI9 = new object();
            typeUI14 = new object();
            typeUI15 = new object();
            typeUI16 = new object();
            typeUI18 = new object();
            typeUI19 = new object();
            typeUI20 = new object();
            typeUI21 = new object();
            typeUI22 = new object();
            typeUI23 = new object();
            typeUI24 = new object();
            typeUI25 = new object();
            typeUI17 = new object();
            typeUI26 = new object();
            typeUI27 = new object();
            typeUI28 = new object();
            typeUI29 = new object();
            typeUI32 = new object();
            typeUI34 = new object();
            typeUI35 = new object();
            typeUI51 = new object();

    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_Auto_Clock;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_Auto_Clock = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref object typeUI2 => ref _S.typeUI2;
    public static ref object typeUI4 => ref _S.typeUI4;
    public static ref object typeUI6 => ref _S.typeUI6;
    public static ref object typeUI7 => ref _S.typeUI7;
    public static ref object typeUI8 => ref _S.typeUI8;
    public static ref object typeUI9 => ref _S.typeUI9;
    public static ref object typeUI14 => ref _S.typeUI14;
    public static ref object typeUI15 => ref _S.typeUI15;
    public static ref object typeUI16 => ref _S.typeUI16;
    public static ref object typeUI18 => ref _S.typeUI18;
    public static ref object typeUI19 => ref _S.typeUI19;
    public static ref object typeUI20 => ref _S.typeUI20;
    public static ref object typeUI21 => ref _S.typeUI21;
    public static ref object typeUI22 => ref _S.typeUI22;
    public static ref object typeUI23 => ref _S.typeUI23;
    public static ref object typeUI24 => ref _S.typeUI24;
    public static ref object typeUI25 => ref _S.typeUI25;
    public static ref object typeUI17 => ref _S.typeUI17;
    public static ref object typeUI26 => ref _S.typeUI26;
    public static ref object typeUI27 => ref _S.typeUI27;
    public static ref object typeUI28 => ref _S.typeUI28;
    public static ref object typeUI29 => ref _S.typeUI29;
    public static ref object typeUI32 => ref _S.typeUI32;
    public static ref object typeUI34 => ref _S.typeUI34;
    public static ref object typeUI35 => ref _S.typeUI35;
    public static ref object typeUI51 => ref _S.typeUI51;
    public static ref bool istypeUI2 => ref _S.istypeUI2;
    public static ref bool istypeUI4 => ref _S.istypeUI4;
    public static ref bool istypeUI6 => ref _S.istypeUI6;
    public static ref bool istypeUI7 => ref _S.istypeUI7;
    public static ref bool istypeUI8 => ref _S.istypeUI8;
    public static ref bool istypeUI9 => ref _S.istypeUI9;
    public static ref bool istypeUI14 => ref _S.istypeUI14;
    public static ref bool istypeUI15 => ref _S.istypeUI15;
    public static ref bool istypeUI16 => ref _S.istypeUI16;
    public static ref bool istypeUI17 => ref _S.istypeUI17;
    public static ref bool istypeUI18 => ref _S.istypeUI18;
    public static ref bool istypeUI19 => ref _S.istypeUI19;
    public static ref bool istypeUI20 => ref _S.istypeUI20;
    public static ref bool istypeUI21 => ref _S.istypeUI21;
    public static ref bool istypeUI22 => ref _S.istypeUI22;
    public static ref bool istypeUI23 => ref _S.istypeUI23;
    public static ref bool istypeUI24 => ref _S.istypeUI24;
    public static ref bool istypeUI25 => ref _S.istypeUI25;
    public static ref bool istypeUI26 => ref _S.istypeUI26;
    public static ref bool istypeUI27 => ref _S.istypeUI27;
    public static ref bool istypeUI28 => ref _S.istypeUI28;
    public static ref bool istypeUI29 => ref _S.istypeUI29;
    public static ref bool istypeUI32 => ref _S.istypeUI32;
    public static ref bool istypeUI34 => ref _S.istypeUI34;
    public static ref bool istypeUI35 => ref _S.istypeUI35;
    public static ref bool istypeUI51 => ref _S.istypeUI51;
    public static ref object objBuy => ref _S.objBuy;
    public static ref bool isBuy => ref _S.isBuy;
    private static ref bool f => ref _S.f;
    private static ref object r => ref _S.r;


        public static void LockTypeUI(int typeUI, int milisSeconds = 1000)
        {
            switch (typeUI)
            {
                case 2:
                    istypeUI2 = true;
                    lock (typeUI2)
                    {
                        Monitor.Wait(typeUI2, milisSeconds);
                        break;
                    }
                case 4:
                    istypeUI4 = true;
                    lock (typeUI4)
                    {
                        Monitor.Wait(typeUI4, milisSeconds);
                        break;
                    }
                case 6:
                    istypeUI6 = true;
                    lock (typeUI6)
                    {
                        Monitor.Wait(typeUI6, milisSeconds);
                        break;
                    }
                case 7:
                    istypeUI7 = true;
                    lock (typeUI7)
                    {
                        Monitor.Wait(typeUI7, milisSeconds);
                        break;
                    }
                case 8:
                    istypeUI8 = true;
                    lock (typeUI8)
                    {
                        Monitor.Wait(typeUI8, milisSeconds);
                        break;
                    }
                case 9:
                    istypeUI9 = true;
                    lock (typeUI9)
                    {
                        Monitor.Wait(typeUI9, milisSeconds);
                        break;
                    }
                case 14:
                    istypeUI14 = true;
                    lock (typeUI14)
                    {
                        Monitor.Wait(typeUI14, milisSeconds);
                        break;
                    }
                case 15:
                    istypeUI15 = true;
                    lock (typeUI15)
                    {
                        Monitor.Wait(typeUI15, milisSeconds);
                        break;
                    }
                case 16:
                    istypeUI16 = true;
                    lock (typeUI16)
                    {
                        Monitor.Wait(typeUI16, milisSeconds);
                        break;
                    }
                case 17:
                    istypeUI17 = true;
                    lock (typeUI17)
                    {
                        Monitor.Wait(typeUI17, milisSeconds);
                        break;
                    }
                case 18:
                    istypeUI18 = true;
                    lock (typeUI18)
                    {
                        Monitor.Wait(typeUI18, milisSeconds);
                        break;
                    }
                case 19:
                    istypeUI19 = true;
                    lock (typeUI19)
                    {
                        Monitor.Wait(typeUI19, milisSeconds);
                        break;
                    }
                case 20:
                    istypeUI20 = true;
                    lock (typeUI20)
                    {
                        Monitor.Wait(typeUI20, milisSeconds);
                        break;
                    }
                case 21:
                    istypeUI21 = true;
                    lock (typeUI21)
                    {
                        Monitor.Wait(typeUI21, milisSeconds);
                        break;
                    }
                case 22:
                    istypeUI22 = true;
                    lock (typeUI22)
                    {
                        Monitor.Wait(typeUI22, milisSeconds);
                        break;
                    }
                case 23:
                    istypeUI23 = true;
                    lock (typeUI23)
                    {
                        Monitor.Wait(typeUI23, milisSeconds);
                        break;
                    }
                case 24:
                    istypeUI24 = true;
                    lock (typeUI24)
                    {
                        Monitor.Wait(typeUI24, milisSeconds);
                        break;
                    }
                case 25:
                    istypeUI25 = true;
                    lock (typeUI25)
                    {
                        Monitor.Wait(typeUI25, milisSeconds);
                        break;
                    }
                case 26:
                    istypeUI26 = true;
                    lock (typeUI26)
                    {
                        Monitor.Wait(typeUI26, milisSeconds);
                        break;
                    }
                case 27:
                    istypeUI27 = true;
                    lock (typeUI27)
                    {
                        Monitor.Wait(typeUI27, milisSeconds);
                        break;
                    }
                case 28:
                    istypeUI28 = true;
                    lock (typeUI28)
                    {
                        Monitor.Wait(typeUI28, milisSeconds);
                        break;
                    }
                case 29:
                    istypeUI29 = true;
                    lock (typeUI29)
                    {
                        Monitor.Wait(typeUI29, milisSeconds);
                        break;
                    }
                case 32:
                    istypeUI32 = true;
                    lock (typeUI32)
                    {
                        Monitor.Wait(typeUI32, milisSeconds);
                        break;
                    }
                case 34:
                    istypeUI34 = true;
                    lock (typeUI34)
                    {
                        Monitor.Wait(typeUI34, milisSeconds);
                        break;
                    }
                case 35:
                    istypeUI35 = true;
                    lock (typeUI35)
                    {
                        Monitor.Wait(typeUI35, milisSeconds);
                        break;
                    }
                case 51:
                    istypeUI51 = true;
                    lock (typeUI51)
                    {
                        Monitor.Wait(typeUI51, milisSeconds);
                        break;
                    }
            }
        }

        public static void HuyLockTypeUI(int typeUI)
        {
            switch (typeUI)
            {
                case 2:
                    if (istypeUI2)
                    {
                        lock (typeUI2)
                        {
                            Monitor.PulseAll(typeUI2);
                        }
                        istypeUI2 = false;
                    }
                    break;
                case 4:
                    if (istypeUI4)
                    {
                        lock (typeUI4)
                        {
                            Monitor.PulseAll(typeUI4);
                        }
                        istypeUI4 = false;
                    }
                    break;
                case 6:
                    if (istypeUI6)
                    {
                        lock (typeUI6)
                        {
                            Monitor.PulseAll(typeUI6);
                        }
                        istypeUI6 = false;
                    }
                    break;
                case 7:
                    if (istypeUI7)
                    {
                        lock (typeUI7)
                        {
                            Monitor.PulseAll(typeUI7);
                        }
                        istypeUI7 = false;
                    }
                    break;
                case 8:
                    if (istypeUI8)
                    {
                        lock (typeUI8)
                        {
                            Monitor.PulseAll(typeUI8);
                        }
                        istypeUI8 = false;
                    }
                    break;
                case 9:
                    if (istypeUI9)
                    {
                        lock (typeUI9)
                        {
                            Monitor.PulseAll(typeUI9);
                        }
                        typeUI9 = false;
                    }
                    break;
                case 14:
                    if (istypeUI14)
                    {
                        lock (typeUI14)
                        {
                            Monitor.PulseAll(typeUI14);
                        }
                        istypeUI14 = false;
                    }
                    break;
                case 15:
                    if (istypeUI15)
                    {
                        lock (typeUI15)
                        {
                            Monitor.PulseAll(typeUI15);
                        }
                        istypeUI15 = false;
                    }
                    break;
                case 16:
                    if (istypeUI16)
                    {
                        lock (typeUI16)
                        {
                            Monitor.PulseAll(typeUI16);
                        }
                        istypeUI16 = false;
                    }
                    break;
                case 17:
                    if (istypeUI17)
                    {
                        lock (typeUI17)
                        {
                            Monitor.PulseAll(typeUI17);
                        }
                        istypeUI17 = false;
                    }
                    break;
                case 18:
                    if (istypeUI18)
                    {
                        lock (typeUI18)
                        {
                            Monitor.PulseAll(typeUI18);
                        }
                        istypeUI18 = false;
                    }
                    break;
                case 19:
                    if (istypeUI19)
                    {
                        lock (typeUI19)
                        {
                            Monitor.PulseAll(typeUI19);
                        }
                        istypeUI19 = false;
                    }
                    break;
                case 20:
                    if (istypeUI20)
                    {
                        lock (typeUI20)
                        {
                            Monitor.PulseAll(typeUI20);
                        }
                        istypeUI20 = false;
                    }
                    break;
                case 21:
                    if (istypeUI21)
                    {
                        lock (typeUI21)
                        {
                            Monitor.PulseAll(typeUI21);
                        }
                        istypeUI21 = false;
                    }
                    break;
                case 22:
                    if (istypeUI22)
                    {
                        lock (typeUI22)
                        {
                            Monitor.PulseAll(typeUI22);
                        }
                        istypeUI22 = false;
                    }
                    break;
                case 23:
                    if (istypeUI23)
                    {
                        lock (typeUI23)
                        {
                            Monitor.PulseAll(typeUI23);
                        }
                        istypeUI23 = false;
                    }
                    break;
                case 24:
                    if (istypeUI24)
                    {
                        lock (typeUI24)
                        {
                            Monitor.PulseAll(typeUI24);
                        }
                        istypeUI24 = false;
                    }
                    break;
                case 25:
                    if (istypeUI25)
                    {
                        lock (typeUI25)
                        {
                            Monitor.PulseAll(typeUI25);
                        }
                        istypeUI25 = false;
                    }
                    break;
                case 26:
                    if (istypeUI26)
                    {
                        lock (typeUI26)
                        {
                            Monitor.PulseAll(typeUI26);
                        }
                        istypeUI26 = false;
                    }
                    break;
                case 27:
                    if (istypeUI27)
                    {
                        lock (typeUI27)
                        {
                            Monitor.PulseAll(typeUI27);
                        }
                        istypeUI27 = false;
                    }
                    break;
                case 28:
                    if (istypeUI28)
                    {
                        lock (typeUI28)
                        {
                            Monitor.PulseAll(typeUI28);
                        }
                        istypeUI28 = false;
                    }
                    break;
                case 29:
                    if (istypeUI29)
                    {
                        lock (typeUI29)
                        {
                            Monitor.PulseAll(typeUI29);
                        }
                        istypeUI29 = false;
                    }
                    break;
                case 32:
                    if (istypeUI32)
                    {
                        lock (typeUI32)
                        {
                            Monitor.PulseAll(typeUI32);
                        }
                        istypeUI32 = false;
                    }
                    break;
                case 34:
                    if (istypeUI34)
                    {
                        lock (typeUI34)
                        {
                            Monitor.PulseAll(typeUI34);
                        }
                        istypeUI34 = false;
                    }
                    break;
                case 35:
                    if (istypeUI35)
                    {
                        lock (typeUI35)
                        {
                            Monitor.PulseAll(typeUI35);
                        }
                        istypeUI35 = false;
                    }
                    break;
                case 51:
                    if (istypeUI51)
                    {
                        lock (typeUI51)
                        {
                            Monitor.PulseAll(typeUI51);
                        }
                        istypeUI51 = false;
                    }
                    break;
            }
        }

        public static void LockBuy(int milisSeconds = 4000)
        {
            isBuy = true;
            lock (objBuy)
            {
                Monitor.Wait(objBuy, milisSeconds);
            }
        }

        public static void HuyLockBuy()
        {
            if (isBuy)
            {
                lock (objBuy)
                {
                    Monitor.Pulse(objBuy);
                }
            }
            isBuy = false;
        }

        public static void Lock()
        {
            f = true;
            lock (r)
            {
                Monitor.Wait(r, 3000);

            }
        }

        public static void CancelLock()
        {
            if (f)
            {
                lock (r)
                {
                    Monitor.PulseAll(r);
                }

                f = false;
            }

        }
    private static object objZone => _S.objZone;
    private static bool isWaitZone { get => _S.isWaitZone; set => _S.isWaitZone = value; }
    public static bool isAutoZoneRequest { get => _S.isAutoZoneRequest; set => _S.isAutoZoneRequest = value; }

        public static void BeginWaitZone()
        {
            lock (objZone)
            {
                isWaitZone = true;
            }
        }

        public static void WaitZone(int milisSeconds = 1200)
        {
            lock (objZone)
            {
                if (isWaitZone)
                {
                    Monitor.Wait(objZone, milisSeconds);
                }
                isWaitZone = false;
            }
        }

        public static void HuyLockZone()
        {
            lock (objZone)
            {
                isWaitZone = false;
                Monitor.PulseAll(objZone);
            }
        }
    }
}