using Functions;
using Functions.Auto;
public class InfoMe
{

    public sealed class __TabState
    {
        public int hI;
        public int rowGap;
        public int limLeft;
        public MyVector rows;
    }

    private static void _InitTabState(__TabState s)
    {
        s.hI = 12;
        s.rowGap = 4;
        s.limLeft = 2;
        s.rows = new MyVector();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_InfoMe;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_InfoMe = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static int SLIDE_IN_FRAMES  = 15;
    public static int MAIN_FRAMES      = 50;
    public static int SLIDE_OUT_FRAMES = 8;
    public static int MAX_ROWS         = 4;
    public static ref int hI => ref _S.hI;
    public static ref int rowGap => ref _S.rowGap;
    public static ref int limLeft => ref _S.limLeft;

    private class ActiveRow
    {
        public string s;
        public mFont  f;
        public float  alpha;
        public float  ySlide;
        public int    timer;
        public int    totalTimer;
        public int    textWidth;
        public State  state;

        public enum State { SlideIn, Main, SlideOut }

        public ActiveRow(InfoItem item)
        {
            s          = item.s;
            f          = item.f;
            alpha      = 0f;
            ySlide     = InfoMe.hI + InfoMe.rowGap;
            state      = State.SlideIn;
            timer      = InfoMe.SLIDE_IN_FRAMES;
            totalTimer = InfoMe.SLIDE_IN_FRAMES;
            textWidth  = f.getWidth(s);
        }
    }
    private static ref MyVector rows => ref _S.rows;

    private static float easeOut(float t)
    {
        if (t < 0f) t = 0f; if (t > 1f) t = 1f;
        return 1f - (1f - t) * (1f - t);
    }

    private static float easeInOut(float t)
    {
        if (t < 0f) t = 0f; if (t > 1f) t = 1f;
        return t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;
    }

    public static void clearDisplay()
    {
        rows.removeAllElements();
    }

    public static void paint(mGraphics g)
    {
        if (GameScr.isHideNotifyBar || rows.size() == 0) return;

        int w     = 200;
        int yBase = 65;

        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

        int step = hI + rowGap;

        // Chỉ vẽ tối đa MAX_ROWS dòng để tránh đè (Cuốn chiếu)
        int visibleCount = rows.size();
        if (visibleCount > MAX_ROWS) visibleCount = MAX_ROWS;

        for (int i = 0; i < visibleCount; i++)
        {
            ActiveRow row = (ActiveRow)rows.elementAt(i);
            if (row.alpha <= 0.05f) continue;

            // Nếu đang SlideOut ở vị trí cuối, cho mờ nhanh hơn nữa
            float currentAlpha = row.alpha;
            if (i == MAX_ROWS - 1 && row.state == ActiveRow.State.SlideOut)
                currentAlpha *= (1f - row.alpha); // Fade out double fast at edge

            int yDest = yBase - i * step;
            int yRow  = yDest + (int)row.ySlide;
            int xRow  = (GameCanvas.w - w) / 2;

            if (yRow + hI < 0 || yRow > GameCanvas.h) continue;

            // Nền center 200px
            g.setColor(0, 0.45f * row.alpha);
            g.fillRect(xRow, yRow, w, hI);

            // Clip để chữ không tràn
            g.setClip(xRow, yRow, w, hI);

            // Tính vị trí X để căn giữa chữ theo chiều ngang, nếu dài quá thì hiện từ đầu
            int strW  = row.textWidth;
            int xText = xRow + (w - strW) / 2;
            if (xText < xRow + limLeft)
            {
                int overflow = strW - (w - limLeft * 2);
                int offset = 0;
                if (overflow > 0 && row.state == ActiveRow.State.Main)
                {
                    int elapsed = row.totalTimer - row.timer;
                    int hold = 12;
                    offset = elapsed - hold;
                    if (offset < 0) offset = 0;
                    if (offset > overflow) offset = overflow;
                }
                xText = xRow + limLeft - offset;
            }

            // Vị trí Y căn giữa chiều cao thanh và fix cao lên 2px
            int yText = yRow + (hI - row.f.getHeight()) / 2 - 2;

            row.f.drawString(g, row.s, xText, yText, 0);

            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        }
    }

    public static void update()
    {
        int step = hI + rowGap;
        int count = rows.size();

        for (int i = count - 1; i >= 0; i--)
        {
            ActiveRow row = (ActiveRow)rows.elementAt(i);
            
            // Càng nhiều thông báo thì biến mất càng nhanh (Dynamic Aging)
            int speed = (count > MAX_ROWS) ? 2 : 1;
            row.timer -= speed;
            
            float t = 1f - (float)row.timer / (float)row.totalTimer;

            switch (row.state)
            {
                case ActiveRow.State.SlideIn:
                    row.ySlide = step * (1f - easeOut(t));
                    row.alpha  = easeOut(t);
                    if (row.timer <= 0)
                    {
                        row.ySlide = 0f;
                        row.alpha  = 1f;
                        row.state  = ActiveRow.State.Main;
                        int overflow = row.textWidth - 200 + limLeft * 2;
                        row.timer  = MAIN_FRAMES + ((overflow > 0) ? (overflow + 24) : 0);
                        row.totalTimer = row.timer;
                    }
                    break;

                case ActiveRow.State.Main:
                    if (row.ySlide != 0f)
                    {
                        float friction = 0.35f; // Cực kỳ bén để chống đè khi spam nhanh
                        row.ySlide -= row.ySlide * friction;
                        if (System.Math.Abs(row.ySlide) < 0.1f) row.ySlide = 0f;
                    }

                    row.alpha  = 1f;
                    // Tự động rút ngắn thời gian nếu đang ở trạng thái Main mà có quá nhiều thông báo
                    if (count > MAX_ROWS && row.timer > SLIDE_OUT_FRAMES)
                        row.timer = SLIDE_OUT_FRAMES;

                    if (row.timer <= 0)
                    {
                        row.state  = ActiveRow.State.SlideOut;
                        row.timer  = SLIDE_OUT_FRAMES;
                        row.totalTimer = SLIDE_OUT_FRAMES;
                    }
                    break;

                case ActiveRow.State.SlideOut:
                    // Bay lên biến mất (Y)
                    row.ySlide = -easeInOut(t) * step * 1.5f;
                    row.alpha  = 1f - easeInOut(t);
                    if (row.timer <= 0)
                    {
                        rows.removeElementAt(i);
                        count = rows.size();
                        // Bù đắp bước nhảy khi xóa
                        for (int j = i; j < count; j++)
                        {
                            ((ActiveRow)rows.elementAt(j)).ySlide -= step;
                        }
                    }
                    break;
            }
        }
    }

    public static void addInfo(string s)
    {
        if (s != null && s.Equals("Cần có Phân thân lệnh để thực hiện."))
        {
            GameScr.isAutoClone = false;
            Handle.SaveAuto();
        }
        if (GameScr.isHideNotifyBar)
        {
            return;
        }
        _addInfo(new InfoItem(s));
    }

    public static void addInfo(string s, int speed, mFont f)
    {
        if (GameCanvas.msgdlg != null && GameCanvas.msgdlg.isIpad)
            GameCanvas.endDlg();
        if (s != null && s.Equals("Cần có Phân thân lệnh để thực hiện."))
        {
            GameScr.isAutoClone = false;
            Handle.SaveAuto();
        }
        if (GameScr.isHideNotifyBar)
        {
            return;
        }
        _addInfo(new InfoItem(s, f, speed));
    }

    private static void _addInfo(InfoItem item)
    {  
        if (item == null || item.s == null) return;
        if (item.s.Equals("Cần có Phân thân lệnh để thực hiện."))
        {
            GameScr.isAutoClone = false;
            Handle.SaveAuto();
        }
        if (GameScr.isHideNotifyBar)
        {
            return;
        }
        ChatManager.gI().addChatSummary("[HT]", "", item.s, 11, 11, 11);
        ChatTab systemTab = ChatManager.gI().findTab("Hệ Thống");
        if (systemTab != null) systemTab.addInfo(item.s);
        if (GameCanvas.w == 128) limLeft = 1;

        int step = hI + rowGap;

        // "Cuốn chiếu" (Rolling): Nếu đã có MAX_ROWS dòng, buộc cái cũ nhất (index cuối) biến mất ngay lập tức
        // Để nhường chỗ cho cái mới mà không gây chồng chéo alpha
        if (rows.size() >= MAX_ROWS)
        {
            for (int i = rows.size() - 1; i >= MAX_ROWS - 1; i--)
            {
                ActiveRow r = (ActiveRow)rows.elementAt(i);
                if (r.state != ActiveRow.State.SlideOut)
                {
                    r.state = ActiveRow.State.SlideOut;
                    r.timer = SLIDE_OUT_FRAMES;
                    r.totalTimer = SLIDE_OUT_FRAMES;
                }
            }
            
            // Xóa ngay lập tức nếu vector quá dài để đảm bảo hiệu suất
            while (rows.size() > MAX_ROWS + 2)
            {
                int lastIdx = rows.size() - 1;
                rows.removeElementAt(lastIdx);
            }
        }

        // Đẩy các dòng hiện tại lên bằng cách tăng ySlide
        for (int i = 0; i < rows.size(); i++)
        {
            ActiveRow r = (ActiveRow)rows.elementAt(i);
            r.ySlide += (float)step;
        }

        rows.insertElementAt(new ActiveRow(item), 0);
    }

    public static bool isEmpty()
    {
        return rows.size() == 0;
    }
}
