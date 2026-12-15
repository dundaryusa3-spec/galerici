using System.Collections.Generic;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_G;
using Recovered_g;

namespace Recovered_a;

public static class Type762_q
{
	private static string Method5827_A(float P_0)
	{
		return Mathf.RoundToInt((P_0 - 1f) * 100f) + "%";
	}

	public static List<string> Method5828_A(Type1218_G P_0, string P_1, int P_2, int P_3)
	{
		if (P_0 == null || !Type1218_G.Method12184_ae(P_1))
		{
			return null;
		}
		P_2 = Mathf.Max(1, P_2);
		List<string> list = new List<string>();
		float num = P_0.Method12183_b(P_1, P_2);
		float num2 = P_0.Method12183_b(P_1, P_3);
		float num3 = Type1218_G.Method12186_C(P_1, P_3) / Type1218_G.Method12186_C(P_1, P_2);
		int num4 = P_0.Method12188_c(P_1, P_3);
		int num5 = P_0.Method12188_c(P_1, P_2);
		switch (P_1)
		{
		case "solder":
			list.Add(Type870_c.Method6859_A("Panas {0} jadi {1} dtk", Type2049_R.Method17868_a(SolderGame.Method4811_A(P_0, P_2)), Type2049_R.Method17868_a(SolderGame.Method4811_A(P_0, P_3))));
			Method5829_A(list, Type870_c.Method6855_b("Zona +{0}"), SolderGame.Method4812_a(num2) / SolderGame.Method4812_a(num));
			if (num4 > num5)
			{
				list.Add((num4 >= 2) ? Type870_c.Method6855_b("Suhu terkunci") : Type870_c.Method6855_b("Suhu ditahan"));
			}
			break;
		case "obeng":
		{
			if (num3 > 1.01f)
			{
				list.Add(Type870_c.Method6859_A("Putar {0} lebih cepat", Method5827_A(num3)));
			}
			Method5829_A(list, Type870_c.Method6855_b("Zona +{0}"), ScrewsGame.Method4094_A(num2) / ScrewsGame.Method4094_A(num));
			float num6 = P_0.Method12372_D(P_1, P_2);
			float num7 = P_0.Method12372_D(P_1, P_3);
			if (num7 < num6)
			{
				list.Add((num7 <= 0f) ? Type870_c.Method6855_b("Tidak goyang lagi") : Type870_c.Method6855_b("Goyang berkurang"));
			}
			if (num4 > num5)
			{
				list.Add((num4 >= 2) ? Type870_c.Method6855_b("Sekrup putar sendiri") : Type870_c.Method6855_b("Cover ringan otomatis"));
			}
			break;
		}
		case "heatgun":
		{
			if (num3 > 1.01f)
			{
				list.Add(Type870_c.Method6859_A("Panas {0} lebih cepat", Method5827_A(num3)));
			}
			(float, float) tuple = TraceGame.Method5420_a(num);
			(float, float) tuple2 = TraceGame.Method5420_a(num2);
			Method5829_A(list, Type870_c.Method6855_b("Zona PAS +{0}"), (tuple2.Item2 - tuple2.Item1) / Mathf.Max(0.01f, tuple.Item2 - tuple.Item1));
			if (num4 > num5)
			{
				list.Add((num4 >= 2) ? Type870_c.Method6855_b("Tidak bisa gosong") : Type870_c.Method6855_b("Suhu ditahan"));
			}
			break;
		}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private static void Method5829_A(List<string> P_0, string P_1, float P_2)
	{
		if (P_2 >= 1.03f)
		{
			P_0.Add(string.Format(P_1, Method5827_A(P_2)));
		}
	}

	public static string Method5830_A(Type1218_G P_0, string P_1, int P_2)
	{
		List<string> list = Method5828_A(P_0, P_1, P_2 - 1, P_2);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}
}
