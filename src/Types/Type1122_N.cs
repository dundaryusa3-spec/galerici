using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;

namespace Recovered_b;

public static class Type1122_N
{

	[CompilerGenerated]
	private sealed class Type1126_b
	{
		public string field11658_A;

		internal bool Method10877_A(Type1120_M P_0)
		{
			return P_0.Key == field11658_A;
		}
	}

	public const string field11638_A = "k_papankoleksi";

	public const string field11639_a = "+";

	public const int field11640_A = 0;

	public const int field11641_a = 1;

	public const int field11642_B = 2;

	public const int field11643_b = 3;

	public const int field11644_C = 85;

	public static readonly string[] field11645_A = new string[5] { "r_transistor", "r_kipas", "r_tape", "r_konsol", "r_tv" };

	public const int field11646_c = 10;

	public const string field11647_B = "suara";

	public const string field11648_b = "keluarga";

	public const string field11649_C = "lima";

	public const string field11650_c = "langka";

	public const string field11651_D = "lengkap";

	public static readonly Type1121_m[] field11652_A = new Type1121_m[5]
	{
		new Type1121_m
		{
			Id = "suara",
			Name = Type870_c.Method6860_d("Suara"),
			Keys = new string[2] { "r_transistor", "r_tape" },
			Reward = Type870_c.Method6860_d("Radio pajangan memutar tiga lagu: tiap dinyalakan, lagunya berganti.")
		},
		new Type1121_m
		{
			Id = "keluarga",
			Name = Type870_c.Method6860_d("Ruang Keluarga"),
			Keys = new string[2] { "r_tv", "r_konsol" },
			Reward = Type870_c.Method6860_d("Konsol dan TV yang menyala di rak yang sama: TV-nya menampilkan gim."),
			Effect = Type870_c.Method6860_d("Bu Lastri datang sehari lebih cepat.")
		},
		new Type1121_m
		{
			Id = "lima",
			Name = Type870_c.Method6860_d("Lima Jenis"),
			Keys = field11645_A,
			Reward = Type870_c.Method6860_d("Pita di Papan Koleksi."),
			Effect = Type870_c.Method6860_d("Pak loak selalu membawa paling sedikit dua barang.")
		},
		new Type1121_m
		{
			Id = "langka",
			Name = Type870_c.Method6860_d("Langka"),
			Rare = 3,
			Reward = Type870_c.Method6860_d("Gaya Antik untuk kamar: karpet, gorden, dan poster yang tidak dijual."),
			Effect = Type870_c.Method6860_d("Lelang datang lebih sering.")
		},
		new Type1121_m
		{
			Id = "lengkap",
			Name = Type870_c.Method6860_d("Lengkap"),
			Total = 10,
			Reward = Type870_c.Method6860_d("Plakat dan gelar dari Klub Antika.")
		}
	};

	public const bool field11653_A = false;

	public static Type1121_m Method10858_A(string P_0)
	{
		return field11652_A.FirstOrDefault((Type1121_m type1121_m) => type1121_m.Id == P_0);
	}

	public static string Method10859_A(string P_0, bool P_1)
	{
		if (!P_1)
		{
			return P_0;
		}
		return P_0 + "+";
	}

	public static bool Method10860_a(string P_0)
	{
		return P_0?.EndsWith("+", StringComparison.Ordinal) ?? false;
	}

	public static string Method10861_B(string P_0)
	{
		if (!Method10860_a(P_0))
		{
			return P_0;
		}
		int length = "+".Length;
		return P_0.Substring(0, P_0.Length - length);
	}

	public static int Method10862_b(string P_0)
	{
		int num = Array.IndexOf(field11645_A, Method10861_B(P_0));
		if (num >= 0)
		{
			if (!Method10860_a(P_0))
			{
				return num;
			}
			return num + field11645_A.Length;
		}
		return -1;
	}

	public static string Method10863_A(int P_0)
	{
		if (P_0 >= 0 && P_0 < 10)
		{
			return Method10859_A(field11645_A[P_0 % field11645_A.Length], P_0 >= field11645_A.Length);
		}
		return null;
	}

	public static int Method10864_A(int P_0, int P_1, int P_2)
	{
		if (P_0 < 100 || P_1 < P_2)
		{
			if (P_0 < 85 || P_1 < 85)
			{
				return 1;
			}
			return 2;
		}
		return 3;
	}

	public static string Method10865_a(int P_0)
	{
		return P_0 switch
		{
			3 => Type870_c.Method6860_d("Emas"), 
			2 => Type870_c.Method6860_d("Perak"), 
			1 => Type870_c.Method6860_d("Perunggu"), 
			_ => "", 
		};
	}

	public static bool Method10866_A(int P_0, int P_1, int P_2, Type1120_M P_3)
	{
		if (P_3 != null && P_0 <= P_3.Medal)
		{
			if (P_0 == P_3.Medal)
			{
				return P_1 + P_2 > P_3.Asli + P_3.Fungsi;
			}
			return false;
		}
		return true;
	}

	public static (int Have, int Need) Method10867_A(Type1121_m P_0, IReadOnlyCollection<Type1120_M> P_1)
	{
		if (P_0 == null || P_1 == null)
		{
			return (Have: 0, Need: 1);
		}
		if (P_0.Keys != null)
		{
			return (Have: P_0.Keys.Count(delegate(string field11658_A)
			{
				Type1126_b type1126_b = new Type1126_b();
				type1126_b.field11658_A = field11658_A;
				return P_1.Any(type1126_b.Method10877_A);
			}), Need: P_0.Keys.Length);
		}
		if (P_0.Rare > 0)
		{
			return (Have: Math.Min(P_0.Rare, P_1.Count((Type1120_M type1120_M) => Method10860_a(type1120_M.Key))), Need: P_0.Rare);
		}
		return (Have: Math.Min(P_0.Total, P_1.Count), Need: P_0.Total);
	}
}
