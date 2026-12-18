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
            if (!ChatTextField.gI().isShow)
            {
                switch (text)
                {
                    case "list":
                        ListCharFunctions.ShowChar = !ListCharFunctions.ShowChar;

                        break;
                }
            }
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
           
            // Bảng danh sách nhân vật đã được chuyển trực tiếp vào GameScr.paintHudCharList(g)
            // để hoạt động đồng nhất trên cả 6 cửa sổ X6 (Tab 1 + W1..W5).
            
        }
       
        public static void paintUser(mGraphics a)
        {
            if (GameScr.instance == null || GameScr.gI().isPaintPopup() || GameCanvas.menu.showMenu || FeaturePanel.isShow || GameCanvas.currentDialog != null)
            {
                return;
            }
            int totalCount = GameScr.vCharInMap.size();
            if (totalCount <= 0)
            {
                return;
            }
            int topY = ((!GameCanvas.isKiemduyet) ? Info.hI : 16) + TileMap.hMiniMap + 4 + GameScr.VecTime.size() * 18;
            int headerH = 14;
            int rowH = 13;
            int maxBottom = GameCanvas.h - 138;
            int availHeight = maxBottom - (topY + headerH);
            if (availHeight < rowH)
            {
                return;
            }
            int maxShow = availHeight / rowH;
            if (maxShow > 5) maxShow = 5;
            if (maxShow > totalCount) maxShow = totalCount;

            int cardW = 118;
            int cardX = GameCanvas.w - cardW - 4;
            int cardH = headerH + maxShow * rowH + 2;

            X = cardW;
            Y = rowH;

            a.setColor(0, 0.58f);
            a.fillRect(cardX, topY, cardW, cardH);
            a.setColor(10249521);
            a.drawRect(cardX, topY, cardW, cardH);
            mFont.tahoma_7_yellow.drawString(a, "Trong khu (" + totalCount + ")", cardX + 4, topY + 1, 0);

            int num = topY + headerH;
            for (int i = 0; i < maxShow; i++)
            {
                Char char2 = (Char)GameScr.vCharInMap.elementAt(i);
                if (char2 == null) continue;

                a.setColor(char2.getClassColor(), 0.45f);
                a.fillRect(cardX + 2, num + 1, cardW - 4, rowH - 2);

                string shortName = char2.cName ?? string.Empty;
                if (shortName.Length > 10) shortName = shortName.Substring(0, 9) + ".";
                string str = (i + 1) + ". " + shortName + " [" + char2.clevel + "]";

                bool isFocused = Char.getMyChar().charFocus != null && Char.getMyChar().charFocus.cName == char2.cName;
                if (isFocused)
                {
                    a.setColor(14155776);
                    a.drawLine(Char.getMyChar().cx - GameScr.cmx, Char.getMyChar().cy - GameScr.cmy + 1, char2.cx - GameScr.cmx, char2.cy - GameScr.cmy);
                    mFont.tahoma_7_yellow.drawString(a, str, cardX + 4, num, 0);
                }
                else
                {
                    mFont.tahoma_7_white.drawString(a, str, cardX + 4, num, 0, mFont.tahoma_7_grey);
                }

                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(cardX + 2, num, cardW - 4, rowH))
                {
                    Char myChar = Char.getMyChar();
                    myChar.mobFocus = null;
                    myChar.npcFocus = null;
                    myChar.itemFocus = null;
                    myChar.charFocus = char2;
                    Char.Move(char2.cx, char2.cy);
                    Handle.Paint("Tới " + char2.cName);
                    GameCanvas.isPointerClick = false;
                    GameCanvas.isPointerJustRelease = false;
                    break;
                }
                num += rowH;
            }
        }
    }
}
