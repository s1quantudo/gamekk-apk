using Functions.Auto;
using System;
using System.Threading;

namespace Functions
{
    internal class MainFuctions : mSystem
    {

    public sealed class __TabState
    {
        public int X;
        public int Y;
        public long time_ktg;
        public bool showLogo;
        public bool showktg;
        public Image cachedLogo;
    }

    private static void _InitTabState(__TabState s)
    {
        s.X = 0;
        s.Y = 0;
        s.showLogo = false;
        s.showktg = true;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Functions_MainFuctions;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Functions_MainFuctions = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref int X => ref _S.X;
    public static ref int Y => ref _S.Y;
    public static ref long time_ktg => ref _S.time_ktg;
    public static ref bool showLogo => ref _S.showLogo;
    public static ref bool showktg => ref _S.showktg;
    private static ref Image cachedLogo => ref _S.cachedLogo;
        public static void Chat(string text)
        {
        }

        public static void Paint(mGraphics g)
        {
            GameScr.resetTranslate(g);

            if (showLogo)
            {
                if (cachedLogo == null)
                {
                    cachedLogo = GameCanvas.loadImage2("/logo");
                }
                if (cachedLogo != null)
                {
                    g.drawImage(cachedLogo, GameCanvas.w / 2, ((!GameCanvas.isKiemduyet) ? Info.hI : 16) + 35, 3);
                }
            }
        }
    }
}
