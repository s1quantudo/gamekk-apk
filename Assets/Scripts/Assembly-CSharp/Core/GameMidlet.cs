using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using UnityEngine;

public class GameMidlet
{

    public sealed class __TabState
    {
        public sbyte CLIENT_TYPE;
        public sbyte indexClient;
        public string IP;
        public int PORT;
        public sbyte userProvider;
        public string clientAgent;
        public bool isWorldver;
        public sbyte serverLogin;
        public GameMidlet instance;
        public int muzic;
        public bool isPlaySound;
        public string inFoSMS;
        public string latitude;
        public string longitude;
        public string linkDefault;
        public string java;
        public string smartPhone;
        public string[] nameServer;
        public string[] ipList;
        public short[] portList;
        public sbyte[] serverLoginList;
        public sbyte[] language;
        public sbyte[] serverST;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_GameMidlet;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_GameMidlet = s;
            }
            return s;
        }
    }
    public static ref sbyte CLIENT_TYPE => ref _S.CLIENT_TYPE;
    public static ref sbyte indexClient => ref _S.indexClient;
    public static ref string IP => ref _S.IP;
    public static ref int PORT => ref _S.PORT;
    public static ref sbyte userProvider => ref _S.userProvider;
    public static ref string clientAgent => ref _S.clientAgent;
    public static ref bool isWorldver => ref _S.isWorldver;
    public static ref sbyte serverLogin => ref _S.serverLogin;

	public const string VERSION = "2.5.1";
    public static ref GameMidlet instance => ref _S.instance;
    public static ref int muzic => ref _S.muzic;
    public static ref bool isPlaySound => ref _S.isPlaySound;
    public static ref string inFoSMS => ref _S.inFoSMS;
    public static ref string latitude => ref _S.latitude;
    public static ref string longitude => ref _S.longitude;
    public static ref string linkDefault => ref _S.linkDefault;
    public static ref string java => ref _S.java;
    public static ref string smartPhone => ref _S.smartPhone;
    public static ref string[] nameServer => ref _S.nameServer;
    public static ref string[] ipList => ref _S.ipList;
    public static ref short[] portList => ref _S.portList;
    public static ref sbyte[] serverLoginList => ref _S.serverLoginList;
    public static ref sbyte[] language => ref _S.language;
    public static ref sbyte[] serverST => ref _S.serverST;

	public GameMidlet()
	{
		MotherCanvas.instance = new MotherCanvas();
		Session_ME.gI().setHandler(Controller.gI());
		instance = this;
		mFont.init();
		mScreen.ITEM_HEIGHT = mFont.tahoma_8b.getHeight() + 6;
		clientAgent = readFileText("agent");
		userProvider = sbyte.Parse(readFileText("provider"));
		Debug.Log("AGENT: " + clientAgent + ", PROVIDER: " + userProvider);
		SplashScr.loadSplashScr();
		GameCanvas.currentScreen = new SplashScr();
		Key.mapKeyPC();
	}

	public void exit()
	{
		GameCanvas.bRun = false;
		Main.exit();
	}

	public static void sendSMSRe(string data, string to, Command successAction, Command failAction)
	{
		if (to.Contains("sms://"))
		{
			to = to.Remove(0, 6);
		}
		GameCanvas.endDlg();
		GameCanvas.startOKDlg(inFoSMS + data + mResources.SEND_TO + to);
	}

	public static void sendSMS(string data, string to, Command successAction, Command failAction)
	{
		Out.println("Send SMS >> " + data + "  " + to);
	}

	public static void flatForm(string url)
	{
		Out.println("PLATFORM " + url);
	}

	public void platformRequest(string url)
	{
		Out.LogWarning("PLATFORM REQUEST: " + url);
		Application.OpenURL(url);
	}

	public void notifyDestroyed()
	{
		GameCanvas.endDlg();
		Main.exit();
	}

	public string readFileText(string fileName)
	{
		try
		{
			string text = new StringReader(((TextAsset)Resources.Load(Main.res + "/" + fileName, typeof(TextAsset))).text).ReadLine();
			return text.ToString();
		}
		catch (IOException)
		{
			return string.Empty;
		}
	}

	public void CheckPerGPS()
	{
		getLocation();
	}

	public void getLocation()
	{
		longitude = GPS.Longitude;
		latitude = GPS.Latitude;
		Service.gI().sendGPS();
	}

	public static void getServerList(string str)
	{
		if (str == null)
		{
			str = string.Empty;
		}
		str = str.Trim().Trim('\ufeff');

		// Hỗ trợ nhiều server trong 1 dòng hoặc nhiều dòng:
		// NsoDragons:160.30.113.65:14444:0:0,local:127.0.0.1:14444:0:0
		string[] rawServers = str.Split(new char[]
		{
			',',
			'\n',
			'\r',
			';'
		}, StringSplitOptions.RemoveEmptyEntries);

		List<string> listName = new List<string>();
		List<string> listIp = new List<string>();
		List<short> listPort = new List<short>();
		List<sbyte> listLogin = new List<sbyte>();
		List<sbyte> listLanguage = new List<sbyte>();
		List<sbyte> listST = new List<sbyte>();

		sbyte viIndex = 0;
		sbyte enIndex = 0;

		for (int i = 0; i < rawServers.Length; i++)
		{
			string oneServer = rawServers[i].Trim();
			if (oneServer.Length == 0)
			{
				continue;
			}

			string[] parts = oneServer.Split(new char[]
			{
				':'
			});

			if (parts.Length < 5)
			{
				Debug.Log("Skip invalid server config: " + oneServer);
				continue;
			}

			string svName = parts[0].Trim();
			string svIp = parts[1].Trim();
			int svPortInt = int.Parse(parts[2].Trim());
			sbyte svLogin = sbyte.Parse(parts[3].Trim());
			sbyte svLanguage = sbyte.Parse(parts[4].Trim());

			listName.Add(svName);
			listIp.Add(svIp);
			listPort.Add((short)svPortInt);
			listLogin.Add(svLogin);
			listLanguage.Add(svLanguage);

			if (svLanguage == mResources.Lang_VI)
			{
				listST.Add(viIndex);
				viIndex++;
			}
			else if (svLanguage == mResources.Lang_EN)
			{
				listST.Add(enIndex);
				enIndex++;
			}
			else
			{
				listST.Add(0);
			}
		}

		if (listName.Count == 0)
		{
			throw new Exception("Server list empty or invalid: " + str);
		}

		nameServer = listName.ToArray();
		ipList = listIp.ToArray();
		portList = listPort.ToArray();
		serverLoginList = listLogin.ToArray();
		language = listLanguage.ToArray();
		serverST = listST.ToArray();

		Debug.Log("Loaded server count: " + nameServer.Length);
		saveIP();
	}

	public static void saveIP()
	{
		DataOutputStream dataOutputStream = new DataOutputStream();
		try
		{
			dataOutputStream.writeByte(nameServer.Length);
			for (int i = 0; i < nameServer.Length; i++)
			{
				dataOutputStream.writeUTF(nameServer[i]);
				dataOutputStream.writeUTF(ipList[i]);
				dataOutputStream.writeShort(portList[i]);
				dataOutputStream.writeByte(serverLoginList[i]);
				dataOutputStream.writeByte(language[i]);
				dataOutputStream.writeByte(serverST[i]);
			}
			RMS.saveRMS("NJlink", dataOutputStream.toByteArray());
			dataOutputStream.close();
			SelectServerScr.loadIP();
		}
		catch (Exception)
		{
		}
	}

	public static void getStrSv()
	{
		// IP/port lấy từ 1 nơi duy nhất: NsoServerConfig (giải mã động qua GameKKSecurity).
		GameKKSecurity.WarmUp();
		getServerList(NsoServerConfig.ServerList());
	}

	public static void loadLinkRMS()
	{
		// Luôn lấy lại danh sách server online trước.
		// Nếu chỉ đọc RMS thì máy đã cache danh sách cũ sẽ chỉ thấy server đầu tiên.
		try
		{
			getStrSv();
			if (nameServer != null && nameServer.Length > 0)
			{
				return;
			}
		}
		catch (Exception ex)
		{
			Debug.Log("Load server online failed, fallback RMS: " + ex.Message);
		}

		sbyte[] array = RMS.loadRMS("NJlink");
		if (array == null)
		{
			getStrSv();
			return;
		}
		DataInputStream dataInputStream = new DataInputStream(array);
		if (dataInputStream == null)
		{
			return;
		}
		try
		{
			sbyte b = dataInputStream.readByte();
			nameServer = new string[b];
			ipList = new string[b];
			portList = new short[b];
			serverLoginList = new sbyte[b];
			language = new sbyte[b];
			serverST = new sbyte[b];
			for (int i = 0; i < b; i++)
			{
				nameServer[i] = dataInputStream.readUTF();
				ipList[i] = dataInputStream.readUTF();
				portList[i] = dataInputStream.readShort();
				serverLoginList[i] = dataInputStream.readByte();
				language[i] = dataInputStream.readByte();
				serverST[i] = dataInputStream.readByte();
			}
			dataInputStream.close();
			SelectServerScr.loadIP();
		}
		catch (IOException)
		{
		}
	}

	public static int GetWorldIndex()
	{
		int result = 0;
		int num = mResources.Lang_VI;
		if (isWorldver)
		{
			num = mResources.Lang_EN;
		}
		for (int i = 0; i <= language.Length - 1; i++)
		{
			if (language[i] == num)
			{
				return i;
			}
		}
		return result;
	}

	public static int GetLastIndex()
	{
		if (language == null || language.Length == 0)
		{
			return 0;
		}
		for (int i = 0; i <= language.Length - 1; i++)
		{
			if (language[i] == mResources.Lang_EN)
			{
				return i - 1;
			}
		}

		// Nếu danh sách không có server Lang_EN thì trả về server cuối.
		// Bản cũ trả về 0 nên menu chỉ hiện server đầu tiên.
		return language.Length - 1;
	}

	public static string connectHTTP(string link)
	{
		try
		{
			using (WebClient webClient = new WebClient())
			{
				webClient.Headers[HttpRequestHeader.CacheControl] = "no-cache";
				webClient.Headers[HttpRequestHeader.Pragma] = "no-cache";

				// Chống cache file txt trên APK/iOS.
				string url = link;
				if (url.IndexOf("?") < 0)
				{
					url += "?t=" + DateTime.UtcNow.Ticks;
				}
				else
				{
					url += "&t=" + DateTime.UtcNow.Ticks;
				}
				return webClient.DownloadString(url).Trim();
			}
		}
		catch (Exception ex)
		{
			Debug.Log("connectHTTP failed: " + ex.Message);
			return string.Empty;
		}
	}
}
