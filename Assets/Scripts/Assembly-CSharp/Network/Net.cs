using UnityEngine;
using UnityEngine.Networking;

internal class Net
{

    public sealed class __TabState
    {
        public UnityWebRequest request;
        public HTTPHandler h;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Net;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Net = s;
            }
            return s;
        }
    }
    public static ref UnityWebRequest request => ref _S.request;
    public static ref HTTPHandler h => ref _S.h;

	public static void update()
	{
		if (request != null && request.isDone)
		{
			string s = string.Empty;
			if (request.result == UnityWebRequest.Result.Success)
			{
				s = request.downloadHandler.text;
			}
			request.Dispose();
			request = null;
			h.onGetText(s);
		}
	}

	public static void connectHTTP(string link, HTTPHandler h)
	{
		if (request != null)
		{
			Debug.LogError("GET HTTP BUSY");
		}
		Debug.LogWarning("REQUEST " + link);
		request = UnityWebRequest.Get(link);
		request.SendWebRequest();
		Net.h = h;
	}
}
