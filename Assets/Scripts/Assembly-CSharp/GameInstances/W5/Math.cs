

namespace W5
{
public class Math
{
	public static int abs(int i)
	{
		return (i <= 0) ? (-i) : i;
	}

	public static int min(int x, int y)
	{
		return (x >= y) ? y : x;
	}

	public static int max(int x, int y)
	{
		return (x <= y) ? y : x;
	}
	
	public static int Max(int x, int y)
	{
		return max(x, y);
	}

	public static int Min(int x, int y)
	{
		return min(x, y);
	}

	public static long Max(long x, long y)
	{
		return (x <= y) ? y : x;
	}

	public static long Min(long x, long y)
	{
		return (x >= y) ? y : x;
	}

	public static int pow(int data, int x)
	{
		int num = 1;
		for (int i = 0; i < x; i++)
		{
			num *= data;
		}
		return num;
	}
}
}
