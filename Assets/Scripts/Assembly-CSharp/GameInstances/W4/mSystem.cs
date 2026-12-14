using System;
using System.Text;
using UnityEngine;


namespace W4
{
public class mSystem
{
	public static void arraycopy(sbyte[] scr, int scrPos, sbyte[] dest, int destPos, int lenght)
	{
		Array.Copy(scr, scrPos, dest, destPos, lenght);
	}

	public static void arrayReplace(sbyte[] scr, int scrPos, ref sbyte[] dest, int destPos, int lenght)
	{
		if (scr != null && dest != null && scrPos + lenght <= scr.Length)
		{
			sbyte[] array = new sbyte[dest.Length + lenght];
			for (int i = 0; i < destPos; i++)
			{
				array[i] = dest[i];
			}
			for (int j = destPos; j < destPos + lenght; j++)
			{
				array[j] = scr[scrPos + j - destPos];
			}
			for (int k = destPos + lenght; k < array.Length; k++)
			{
				array[k] = dest[destPos + k - lenght];
			}
		}
	}

	public static readonly DateTime JavaEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static long getCurrentTimeMillis()
	{
		return (DateTime.UtcNow.Ticks - JavaEpoch.Ticks) / 10000;
	}

	public static DateTime MillisToLocal(long millis)
	{
		return JavaEpoch.AddMilliseconds(millis).ToLocalTime();
	}

	public static string FormatDateOnly(long millis)
	{
		if (millis <= 0) return string.Empty;
		DateTime dt = MillisToLocal(millis);
		return string.Format("{0:D2}/{1:D2}/{2}", dt.Day, dt.Month, dt.Year);
	}

	public static string FormatDateTime(long millis)
	{
		if (millis <= 0) return string.Empty;
		DateTime dt = MillisToLocal(millis);
		return string.Format("{0:D2}:{1:D2} {2:D2}/{3:D2}/{4}", dt.Hour, dt.Minute, dt.Day, dt.Month, dt.Year);
	}

	public static string FormatCompactMoney(long money)
	{
		if (money <= 0) return "0";
		const long B = 1000000000L;
		const long M = 1000000L;
		const long K = 1000L;
		if (money >= B)
		{
			long major = money / B;
			long dec = (money % B) / 100000000L;
			return (dec > 0) ? (major + "B" + dec) : (major + "B");
		}
		if (money >= M)
		{
			long major = money / M;
			long dec = (money % M) / 100000L;
			return (dec > 0) ? (major + "M" + dec) : (major + "M");
		}
		if (money >= 100000L)
		{
			long major = money / K;
			long dec = (money % K) / 100L;
			return (dec > 0) ? (major + "K" + dec) : (major + "K");
		}
		return money.ToString();
	}

	public static void freeData()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public static sbyte[] convertToSbyte(byte[] scr)
	{
		sbyte[] array = new sbyte[scr.Length];
		for (int i = 0; i < scr.Length; i++)
		{
			array[i] = (sbyte)scr[i];
		}
		return array;
	}

	public static sbyte[] convertToSbyte(string scr)
	{
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		byte[] bytes = aSCIIEncoding.GetBytes(scr);
		return convertToSbyte(bytes);
	}

	public static byte[] convetToByte(sbyte[] scr)
	{
		byte[] array = new byte[scr.Length];
		for (int i = 0; i < scr.Length; i++)
		{
			if (scr[i] > 0)
			{
				array[i] = (byte)scr[i];
			}
			else
			{
				array[i] = (byte)(scr[i] + 256);
			}
		}
		return array;
	}

	public static char[] ToCharArray(sbyte[] scr)
	{
		char[] array = new char[scr.Length];
		for (int i = 0; i < scr.Length; i++)
		{
			array[i] = (char)scr[i];
		}
		return array;
	}

	public static long currentTimeMillis()
	{
		return getCurrentTimeMillis();
	}

	public static int currentHour()
	{
		return DateTime.Now.Hour;
	}

	public static void println(object str)
	{
	}

	public static void gc()
	{
		GC.Collect();
	}

	public static void setScale()
	{
	}
}
}
