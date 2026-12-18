using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller : IMessageHandler
{
	protected static Controller me;

	public Message messWait;

	private int move;

	private int total;

	public const int ID_NEWMOB = 236;

	private static String[] c = new String[] { "Bạn chỉ có thể vào lại game sau ", " giây nữa" };
    private static String d = "Bạn chưa thể đi đến khu vực này.Hãy hoàn thành nhiệm vụ trước.";
    private static String e = "Cửa này vẫn chưa được mở.";
    private static String f = "Cửa này chỉ chứa được tối đa 2 người.";
    private static String g = "Số nhóm của khu vực này";
    private static String h = "Khu vực này đã đầy.";
    // private static String i = "Thao tác quá nhanh.";

	public static Controller gI()
	{
		if (me == null)
		{
			me = new Controller();
		}
		return me;
	}

	public void onConnectOK()
	{
		Out.println("Connect ok");
	}

	public void onConnectionFail()
    {
        Debug.LogError("Kết nối thất bại");
        if (Session_ME.suppressAutoReconnectOnce)
        {
            Session_ME.suppressAutoReconnectOnce = false;
            Session_ME.isRelogin = false;
            GameCanvas.gI().resetToLoginScr();
            return;
        }

        if (GameScr.ShouldAllowAutoReconnect())
        {
            Session_ME.gI().autoReconnect();
        }
        else
        {
            Session_ME.isRelogin = false;
            GameCanvas.isConnectFail = true;
        }
    }

	public void onDisconnected()
    {
        Debug.LogError("Mất kết nối");
        if (Session_ME.suppressAutoReconnectOnce)
        {
            Session_ME.suppressAutoReconnectOnce = false;
            Session_ME.isRelogin = false;
            GameCanvas.gI().resetToLoginScr();
            return;
        }
        if (GameScr.ShouldAllowAutoReconnect())
        {
            Session_ME.gI().autoReconnect();
        }
        else
        {
            Session_ME.isRelogin = false;
            GameCanvas.gI().resetToLoginScr();
        }
    }

    public static int map;
}
