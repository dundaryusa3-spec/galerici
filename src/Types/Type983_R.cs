using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_a;
using ServisJaya;

namespace Recovered_B;

public static class Type983_R
{
	public sealed class Type984_A
	{
		public string field8726_A;

		public string field8727_a;

		public string field8728_B;

		public string field8729_b;

		public string field8730_C;

		public long field8731_A;

		public Func<Type989_s, long> field8732_A;

		public Func<long, string> field8733_A;
	}

	private const string field8718_A = "CgkIxu_MzvMXEAIQAQ";

	private const string field8719_a = "CgkIxu_MzvMXEAIQAg";

	private const string field8720_B = "CgkIxu_MzvMXEAIQAw";

	public static readonly Type984_A[] field8721_A = new Type984_A[3]
	{
		new Type984_A
		{
			field8726_A = "career",
			field8729_b = "karier",
			field8727_a = Type870_c.Method6860_d("Skor Karier"),
			field8730_C = "CgkIxu_MzvMXEAIQAQ",
			field8731_A = 5000000L,
			field8728_B = Type870_c.Method6860_d("Poin dari tiap servisan yang diserahkan: makin sulit kerusakannya, makin banyak bintangnya, dan makin berat tingkat kesulitannya, makin besar poinnya."),
			field8732_A = (Type989_s P_0) => P_0.Career,
			field8733_A = (long P_0) => Type870_c.Method6859_A("{0} poin", Type1077_y.Method10140_a(P_0))
		},
		new Type984_A
		{
			field8726_A = "week",
			field8729_b = "minggu",
			field8727_a = Type870_c.Method6860_d("Untung 7 Hari Terbaik"),
			field8730_C = "CgkIxu_MzvMXEAIQAg",
			field8731_A = 300000000L,
			field8728_B = Type870_c.Method6860_d("Untung bersih terbesar dalam tujuh hari berturut-turut, setelah sewa, listrik, gaji, part, dan belanja toko."),
			field8732_A = (Type989_s P_0) => P_0.BestWeek,
			field8733_A = (long P_0) => Type1077_y.Method10139_A(P_0)
		},
		new Type984_A
		{
			field8726_A = "perfect",
			field8729_b = "sempurna",
			field8727_a = Type870_c.Method6860_d("Servisan Sempurna"),
			field8730_C = "CgkIxu_MzvMXEAIQAw",
			field8731_A = 200000L,
			field8728_B = Type870_c.Method6860_d("Jumlah servisan yang kamu kerjakan sendiri di meja kerja dengan hasil sempurna. Kerjaan teknisi tidak dihitung."),
			field8732_A = (Type989_s P_0) => P_0.Perfects,
			field8733_A = (long P_0) => Type870_c.Method6859_A("{0} servisan", Type1077_y.Method10140_a(P_0))
		}
	};

	private static Type982_q field8722_A;

	private static readonly Dictionary<string, long> field8723_A = new Dictionary<string, long>();

	private static bool field8724_A;

	private static string field8725_b;

	public static Type982_q Store
	{
		get
		{
			return field8722_A ?? (Type792_W.Games as Type982_q);
		}
		set
		{
			field8722_A = value;
		}
	}

	public static bool Configured => Array.Exists(field8721_A, (Type984_A P_0) => !string.IsNullOrEmpty(P_0.field8730_C));

	public static bool Online
	{
		get
		{
			if (Store != null && Configured)
			{
				return Type792_W.GamesSignedIn;
			}
			return false;
		}
	}

	private static void Method7740_A(string P_0)
	{
		GD.Print("[Rank] " + P_0);
	}

	public static void Method7741_A(Type982_q P_0)
	{
		field8722_A = P_0;
		field8723_A.Clear();
		field8724_A = false;
		field8725_b = null;
	}

	public static long Method7742_A(Type984_A P_0, Type867_b P_1)
	{
		if (P_0 == null || P_1?.Rank == null || !P_1.Rank.Method7827_A(P_1, out var _))
		{
			return 0L;
		}
		long num = P_0.field8732_A(P_1.Rank);
		if (num <= 0 || num > P_0.field8731_A)
		{
			return 0L;
		}
		return num;
	}

	public static void Method7743_A(Type867_b P_0)
	{
		if (P_0?.Rank == null)
		{
			return;
		}
		if (!P_0.Rank.Method7827_A(P_0, out var text))
		{
			if (text != field8725_b)
			{
				field8725_b = text;
				Method7740_A("a shop is not ranked: " + text);
			}
		}
		else
		{
			if (!Online)
			{
				return;
			}
			Type982_q store = Store;
			string gamesPlayerId = Type792_W.GamesPlayerId;
			Type984_A[] array = field8721_A;
			foreach (Type984_A type984_A in array)
			{
				if (string.IsNullOrEmpty(type984_A.field8730_C))
				{
					continue;
				}
				long num = type984_A.field8732_A(P_0.Rank);
				if (num <= 0)
				{
					continue;
				}
				long value;
				if (num > type984_A.field8731_A)
				{
					Method7740_A($"{type984_A.field8726_A}: {num} is above what a shop can have, not sent");
				}
				else if (!field8723_A.TryGetValue(type984_A.field8726_A, out value) || value < num)
				{
					field8723_A[type984_A.field8726_A] = num;
					try
					{
						store.Virtual_A(type984_A.field8730_C, num, (gamesPlayerId == null) ? null : Type1038_t.Method9849_a($"{gamesPlayerId}|{type984_A.field8726_A}|{num}"));
					}
					catch (Exception ex)
					{
						Method7740_A(type984_A.field8726_A + ": " + ex.Message);
					}
				}
			}
		}
	}

	public static void Method7744_A()
	{
		for (int i = 1; i <= Type1041_u.Slots; i++)
		{
			try
			{
				Method7743_A(Type1041_u.Method9925_D(i));
			}
			catch (Exception ex)
			{
				Method7740_A("slot " + i + ": " + ex.Message);
			}
		}
	}

	public static void Method7745_a()
	{
		if (!field8724_A && Type792_W.Looked && Online)
		{
			field8724_A = true;
			Method7744_A();
		}
	}

	public static long Method7746_A(Type984_A P_0)
	{
		long num = 0L;
		for (int i = 1; i <= Type1041_u.Slots; i++)
		{
			try
			{
				num = Math.Max(num, Method7742_A(P_0, Type1041_u.Method9925_D(i)));
			}
			catch (Exception ex)
			{
				Method7740_A("slot " + i + ": " + ex.Message);
			}
		}
		return num;
	}

	public static void Method7747_B()
	{
		if (!Online)
		{
			return;
		}
		Method7744_A();
		Store.Virtual_A(delegate(string P_0)
		{
			if (P_0 != null)
			{
				Method7740_A("the leaderboards did not open: " + P_0);
				Type814_X.Method6302_A(Type870_c.Method6855_b("Papan peringkat belum bisa dibuka. Periksa internet, lalu coba lagi."), ToastKind.Bad);
			}
		});
	}
}
