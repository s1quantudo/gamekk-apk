using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller : IMessageHandler
{

    public sealed class __TabState
    {
        public Controller me;
        public String[] c;
        public String d;
        public String e;
        public String f;
        public String g;
        public String h;
        public int map;
    }

    private static void _InitTabState(__TabState s)
    {
        s.c = new String[] { "Bạn chỉ có thể vào lại game sau ", " giây nữa" };
        s.d = "Bạn chưa thể đi đến khu vực này.Hãy hoàn thành nhiệm vụ trước.";
        s.e = "Cửa này vẫn chưa được mở.";
        s.f = "Cửa này chỉ chứa được tối đa 2 người.";
        s.g = "Số nhóm của khu vực này";
        s.h = "Khu vực này đã đầy.";
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Controller;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Controller = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    protected static ref Controller me => ref _S.me;

	public Message messWait;

	private int move;

	private int total;

	public const int ID_NEWMOB = 236;
    private static ref String[] c => ref _S.c;
    private static ref String d => ref _S.d;
    private static ref String e => ref _S.e;
    private static ref String f => ref _S.f;
    private static ref String g => ref _S.g;
    private static ref String h => ref _S.h;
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
    public static ref int map => ref _S.map;
}
