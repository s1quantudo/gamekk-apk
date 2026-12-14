// ============================================================================
//  NsoServerConfig — CẤU HÌNH SERVER DÙNG CHUNG
//  Dùng cho CẢ bản game gốc lẫn 6 tab X6 (W1..W5 = mở 6 nick cùng lúc).
//  Đợt 10: IP/Port giải mã động từ GameKKSecurity (không chứa IP trần trong binary).
// ============================================================================
public static class NsoServerConfig
{
    public static string NAME = GameKKSecurity.GetServerName();
    public static string IP   = GameKKSecurity.GetServerHost();
    public static int    PORT = GameKKSecurity.GetServerPort();

    public static string ServerList()
    {
        return NAME + ":" + IP + ":" + PORT + ":0:0";
    }
}
