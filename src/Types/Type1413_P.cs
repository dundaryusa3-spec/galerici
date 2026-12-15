using Recovered_B;
using Recovered_a;

namespace Recovered_c;

public static class Type1413_P
{
	public static bool Free => Type1072_X.NoVideo;

	public static bool Configured
	{
		get
		{
			if (!Free)
			{
				return Type767_S.Configured;
			}
			return true;
		}
	}

	public static bool Available
	{
		get
		{
			if (!Free)
			{
				return Type767_S.Available;
			}
			return true;
		}
	}

	public static string Method14019_A(string P_0, string P_1)
	{
		if (!Free)
		{
			return P_0;
		}
		return P_1;
	}
}
