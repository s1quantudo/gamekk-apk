using UnityEngine;
using UnityEngine.Networking;


namespace W5
{
internal class Net
{
	public static UnityWebRequest request;

	public static HTTPHandler h;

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
}
