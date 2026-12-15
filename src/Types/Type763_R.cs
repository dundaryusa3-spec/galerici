using System;

namespace Recovered_a;

public static class Type763_R
{
	public const string field7178_A = "ca-app-pub-8238258781060118~1514061402";

	public const string field7179_a = "ca-app-pub-8238258781060118/2229386430";

	public const string field7180_B = "ca-app-pub-3940256099942544~3347511713";

	public const string field7181_b = "ca-app-pub-3940256099942544/5224354917";

	public const string field7182_C = "ca-app-pub-8238258781060118~9244390922";

	public const string field7183_c = "ca-app-pub-8238258781060118/2463572188";

	public const string field7184_D = "ca-app-pub-3940256099942544~1458002511";

	public const string field7185_d = "ca-app-pub-3940256099942544/1712485313";

	public const string field7186_E = "ca-app-pub-3940256099942544";

	public static bool Real => Method5831_A("ca-app-pub-8238258781060118~1514061402", "ca-app-pub-8238258781060118/2229386430");

	public static bool IosReal => Method5831_A("ca-app-pub-8238258781060118~9244390922", "ca-app-pub-8238258781060118/2463572188");

	public static bool Method5831_A(string P_0, string P_1)
	{
		if (Method5842_A(P_0, '~') && Method5842_A(P_1, '/') && !Method5841_A(P_0))
		{
			return !Method5841_A(P_1);
		}
		return false;
	}

	public static bool Method5833_A(bool P_0, string P_1, string P_2)
	{
		if (!P_0)
		{
			return Method5831_A(P_1, P_2);
		}
		return true;
	}

	public static bool Method5834_A(bool P_0)
	{
		return Method5833_A(P_0, "ca-app-pub-8238258781060118~1514061402", "ca-app-pub-8238258781060118/2229386430");
	}

	public static string Method5835_a(bool P_0)
	{
		if (!P_0)
		{
			if (!Real)
			{
				return null;
			}
			return "ca-app-pub-8238258781060118/2229386430";
		}
		return "ca-app-pub-3940256099942544/5224354917";
	}

	public static string Method5836_B(bool P_0)
	{
		if (!P_0)
		{
			if (!Real)
			{
				return null;
			}
			return "ca-app-pub-8238258781060118~1514061402";
		}
		return "ca-app-pub-3940256099942544~3347511713";
	}

	public static bool Method5838_b(bool P_0)
	{
		return Method5833_A(P_0, "ca-app-pub-8238258781060118~9244390922", "ca-app-pub-8238258781060118/2463572188");
	}

	public static string Method5839_C(bool P_0)
	{
		if (!P_0)
		{
			if (!IosReal)
			{
				return null;
			}
			return "ca-app-pub-8238258781060118/2463572188";
		}
		return "ca-app-pub-3940256099942544/1712485313";
	}

	public static string Method5840_c(bool P_0)
	{
		if (!P_0)
		{
			if (!IosReal)
			{
				return null;
			}
			return "ca-app-pub-8238258781060118~9244390922";
		}
		return "ca-app-pub-3940256099942544~1458002511";
	}

	public static bool Method5841_A(string P_0)
	{
		return P_0?.Trim().StartsWith("ca-app-pub-3940256099942544", StringComparison.Ordinal) ?? false;
	}

	private static bool Method5842_A(string P_0, char P_1)
	{
		if (string.IsNullOrEmpty(P_0) || P_0 != P_0.Trim() || !P_0.StartsWith("ca-app-pub-", StringComparison.Ordinal))
		{
			return false;
		}
		int num = P_0.IndexOf(P_1);
		if (num != "ca-app-pub-".Length + 16 || num == P_0.Length - 1)
		{
			return false;
		}
		for (int i = "ca-app-pub-".Length; i < P_0.Length; i++)
		{
			if (i != num && (P_0[i] < '0' || P_0[i] > '9'))
			{
				return false;
			}
		}
		return true;
	}
}
