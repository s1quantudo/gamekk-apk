using Functions.Auto;
using System;
using System.Threading;
using UnityEngine;

public class RMS
{

    public sealed class __TabState
    {
        public int status;
        public sbyte[] data;
        public string filename;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_RMS;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_RMS = s;
            }
            return s;
        }
    }

    // TAB_RMS_PREFIX_PATCH: Each GameContext tab gets separate local storage (Tab 0 keeps legacy keys).
    private static string GetTabStoragePrefix()
    {
        return global::GameContext.Current.RmsPrefix;
    }

    private static bool IsSharedGlobalKey(string name)
    {
        return name == "lastZoomlevel"
            || name == "mobileOrientationMode"
            || name == "levelScreenKN"
            || name == "nso_target_fps";
    }

    private static string ResolveTabStorageKey(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;
        if (IsSharedGlobalKey(name)) return name;
        string p = GetTabStoragePrefix();
        if (p.Length == 0) return name;
        if (name.StartsWith(p)) return name;
        return p + name;
    }
    public static ref int status => ref _S.status;
    public static ref sbyte[] data => ref _S.data;
    public static ref string filename => ref _S.filename;

	private const int INTERVAL = 5;

	private const int MAXTIME = 500;

	public static void SaveRMSBool(string NameSave, bool Value)
    {
        saveRMSInt(NameSave, Handle.ToInt32(Value));
    }
    public static bool loadRMSBool(string NameSave)
    {
        return Handle.ToBoolean(loadRMSInt(NameSave));
    }

	public static void saveRMSImage(string idImage, sbyte[] data)
	{
		if (global::MultiTabManager.IsResetting) return;
		if (Thread.CurrentThread.Name == Main.mainThreadName)
		{
			__saveRMS(filename, data);
		}
		else
		{
			_saveRMS(filename, data);
		}
	}

	public static void saveRMS(string filename, sbyte[] data)
	{
		if (global::MultiTabManager.IsResetting) return;
		filename = ResolveTabStorageKey(filename);
		if (Thread.CurrentThread.Name == Main.mainThreadName)
		{
			__saveRMS(filename, data);
		}
		else
		{
			_saveRMS(filename, data);
		}
	}

	public static sbyte[] loadRMS(string filename)
	{
		filename = ResolveTabStorageKey(filename);
		if (Thread.CurrentThread.Name == Main.mainThreadName)
		{
			return __loadRMS(filename);
		}
		return _loadRMS(filename);
	}

	public static string loadRMSString(string fileName)
	{
		sbyte[] array = loadRMS(fileName);
		if (array == null)
		{
			return null;
		}
		DataInputStream dataInputStream = new DataInputStream(array);
		try
		{
			string result = dataInputStream.readUTF();
			dataInputStream.close();
			return result;
		}
		catch (Exception ex)
		{
			Out.println(ex.StackTrace);
		}
		return null;
	}

	public static byte[] convertSbyteToByte(sbyte[] var)
	{
		byte[] array = new byte[var.Length];
		for (int i = 0; i < var.Length; i++)
		{
			if (var[i] > 0)
			{
				array[i] = (byte)var[i];
			}
			else
			{
				array[i] = (byte)(var[i] + 256);
			}
		}
		return array;
	}

	public static void saveRMSString(string filename, string data)
	{
		DataOutputStream dataOutputStream = new DataOutputStream();
		try
		{
			dataOutputStream.writeUTF(data);
			saveRMS(filename, dataOutputStream.toByteArray());
			dataOutputStream.close();
		}
		catch (Exception ex)
		{
			Out.println(ex.StackTrace);
		}
	}

	private static void _saveRMS(string filename, sbyte[] data)
	{
		if (status != 0)
		{
			Debug.LogError("Cannot save RMS " + filename + " because current is saving " + RMS.filename);
			return;
		}
		RMS.filename = filename;
		RMS.data = data;
		status = 2;
		int i;
		for (i = 0; i < 500; i++)
		{
			Thread.Sleep(5);
			if (status == 0)
			{
				break;
			}
		}
		if (i == 500)
		{
			Debug.LogError("TOO LONG TO SAVE RMS " + filename);
		}
	}

	private static sbyte[] _loadRMS(string filename)
	{
		if (status != 0)
		{
			Debug.LogError("Cannot load RMS " + filename + " because current is loading " + RMS.filename);
			return null;
		}
		RMS.filename = filename;
		data = null;
		status = 3;
		int i;
		for (i = 0; i < 500; i++)
		{
			Thread.Sleep(5);
			if (status == 0)
			{
				break;
			}
		}
		if (i == 500)
		{
			Debug.LogError("TOO LONG TO LOAD RMS " + filename);
		}
		return data;
	}

	public static void update()
	{
		if (status == 2)
		{
			status = 1;
			__saveRMS(filename, data);
			status = 0;
		}
		else if (status == 3)
		{
			status = 1;
			data = __loadRMS(filename);
			status = 0;
		}
	}

	public static int loadRMSInt(string file)
	{
		sbyte[] array = loadRMS(file);
		return (array != null) ? array[0] : (-1);
	}

	public static void saveRMSInt(string file, int x)
	{
		try
		{
			saveRMS(file, new sbyte[1] { (sbyte)x });
		}
		catch (Exception)
		{
		}
	}

	private static void __saveRMS(string filename, sbyte[] data)
	{
		if (global::MultiTabManager.IsResetting) return;
		string value = ByteArrayToString(ArrayCast.cast(data));
		PlayerPrefs.SetString(filename, value);
		PlayerPrefs.Save();
	}

	private static sbyte[] __loadRMS(string filename)
	{
		string hex = PlayerPrefs.GetString(filename);
		byte[] array;
		try
		{
			array = StringToByteArray(hex);
		}
		catch (Exception ex)
		{
			Debug.LogError("PARSE RMS STRING FAIL " + ex.StackTrace);
			return null;
		}
		if (array.Length == 0)
		{
			return null;
		}
		return ArrayCast.cast(array);
	}

	public static void deleteAll()
	{
		Debug.LogWarning("ALL RMS CLEAR");
		PlayerPrefs.DeleteAll();
		PlayerPrefs.Save();
	}

	public static string ByteArrayToString(byte[] ba)
	{
		string text = BitConverter.ToString(ba);
		return text.Replace("-", string.Empty);
	}

	public static byte[] StringToByteArray(string hex)
	{
		int length = hex.Length;
		byte[] array = new byte[length / 2];
		for (int i = 0; i < length; i += 2)
		{
			array[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
		}
		return array;
	}

	public static void deleteRecord(string name)
	{
		try
		{
			string key = ResolveTabStorageKey(name);
			if (!string.IsNullOrEmpty(key))
			{
				PlayerPrefs.DeleteKey(key);
				PlayerPrefs.Save();
			}
		}
		catch (Exception ex)
		{
			Debug.Log("Xoa RMS Error");
			Out.println("loi xoa RMS --------------------------" + ex.ToString());
		}
	}

	public static void clearRMS()
	{
		deleteRecord("nj_arrow");
		deleteRecord("nj_effect");
		deleteRecord("nj_image");
		deleteRecord("nj_part");
		deleteRecord("nj_skill");
		deleteRecord("data");
		deleteRecord("dataVersion");
		deleteRecord("map");
		deleteRecord("mapVersion");
		deleteRecord("skill");
		deleteRecord("killVersion");
		deleteRecord("item");
		deleteRecord("itemVersion");
		 deleteRecord("NjAuto");
		PlayerPrefs.Save();
	}
}
