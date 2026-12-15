using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using ServisJaya;
using ServisJaya.Shared;

namespace Recovered_B;

public sealed class Type989_s
{
	[Flags]
	public enum Mark
	{
		None = 0,
		Plain = 1,
		Money = 2,
		Memory = 4,
		State = 8
	}

	public const int field8754_A = 10;

	public const float field8755_A = 0.92f;

	public const int field8756_a = 7;

	public const int field8757_B = 75;

	public const int field8758_b = 60;

	public const int field8759_C = 30;

	public const long field8760_A = 300000000L;

	public const double field8761_A = 60.0;

	public const int field8762_c = 30;

	private Type986_r field8763_A;

	private Type986_r field8764_a;

	private Type986_r field8765_B;

	private Type986_r field8766_b;

	private Type986_r field8767_C;

	private Type986_r field8768_c;

	[CompilerGenerated]
	private List<long> field8769_A = new List<long>();

	[CompilerGenerated]
	private int field8770_D = 1;

	[CompilerGenerated]
	private int field8771_d;

	[CompilerGenerated]
	private string field8772_A = "";

	[CompilerGenerated]
	private List<Type987_S> field8773_A = new List<Type987_S>();

	[CompilerGenerated]
	private Type987_S field8774_A;

	public long Career
	{
		get
		{
			return Method7795_A(ref field8763_A);
		}
		set
		{
			field8763_A.Method7760_A(value);
		}
	}

	public long Perfects
	{
		get
		{
			return Method7795_A(ref field8764_a);
		}
		set
		{
			field8764_a.Method7760_A(value);
		}
	}

	public long BestWeek
	{
		get
		{
			return Method7795_A(ref field8765_B);
		}
		set
		{
			field8765_B.Method7760_A(value);
		}
	}

	public long Jobs
	{
		get
		{
			return Method7795_A(ref field8766_b);
		}
		set
		{
			field8766_b.Method7760_A(value);
		}
	}

	public long Hand
	{
		get
		{
			return Method7795_A(ref field8767_C);
		}
		set
		{
			field8767_C.Method7760_A(value);
		}
	}

	public long Days
	{
		get
		{
			return Method7795_A(ref field8768_c);
		}
		set
		{
			field8768_c.Method7760_A(value);
		}
	}

	public List<long> Nets
	{
		[CompilerGenerated]
		get
		{
			return field8769_A;
		}
		[CompilerGenerated]
		set
		{
			field8769_A = value;
		}
	}

	public int FromDay
	{
		[CompilerGenerated]
		get
		{
			return field8770_D;
		}
		[CompilerGenerated]
		set
		{
			field8770_D = value;
		}
	}

	public int Marks
	{
		[CompilerGenerated]
		get
		{
			return field8771_d;
		}
		[CompilerGenerated]
		set
		{
			field8771_d = value;
		}
	}

	public string Shop
	{
		[CompilerGenerated]
		get
		{
			return field8772_A;
		}
		[CompilerGenerated]
		set
		{
			field8772_A = value;
		}
	}

	public List<Type987_S> Log
	{
		[CompilerGenerated]
		get
		{
			return field8773_A;
		}
		[CompilerGenerated]
		set
		{
			field8773_A = value;
		}
	}

	public Type987_S Open
	{
		[CompilerGenerated]
		get
		{
			return field8774_A;
		}
		[CompilerGenerated]
		set
		{
			field8774_A = value;
		}
	}

	[JsonIgnore]
	public bool Marked => Marks != 0;

	public static string Method7789_A(Type867_b P_0)
	{
		if (P_0 == null || !P_0.Rintisan)
		{
			return "sedang";
		}
		return (Difficulty)P_0.Difficulty switch
		{
			Difficulty.Mudah => "mudah", 
			Difficulty.Wni => "wni", 
			_ => "sedang", 
		};
	}

	public static float Method7790_a(Type867_b P_0)
	{
		return RankRules.LevelFactor(Method7789_A(P_0));
	}

	public static int Method7791_A(Type867_b P_0, Type863_A P_1, float P_2, bool P_3, bool P_4)
	{
		if (P_1?.Fault != null)
		{
			return RankRules.JobPoints(Method7792_A(P_1), Type987_S.Method7777_A(P_2), Method7789_A(P_0), P_3, P_4);
		}
		return 0;
	}

	private static int Method7792_A(Type863_A P_0)
	{
		return Math.Clamp(P_0.Fault.Difficulty, 1, 5);
	}

	public static string Method7793_A()
	{
		return Base64Url.Encode(RandomNumberGenerator.GetBytes(16));
	}

	public Type989_s()
	{
		field8763_A.Method7760_A(0L);
		field8764_a.Method7760_A(0L);
		field8765_B.Method7760_A(0L);
		field8766_b.Method7760_A(0L);
		field8767_C.Method7760_A(0L);
		field8768_c.Method7760_A(0L);
	}

	private long Method7795_A(ref Type986_r P_0)
	{
		if (P_0.Method7761_A(out var result))
		{
			return result;
		}
		Marks |= 4;
		P_0.Method7760_A(0L);
		return 0L;
	}

	public void Method7821_A(Mark P_0)
	{
		Marks |= (int)P_0;
	}

	public static Type989_s Method7822_B(Type867_b P_0)
	{
		return new Type989_s
		{
			FromDay = Math.Max(1, P_0?.Day ?? 1),
			Shop = Method7793_A()
		};
	}

	public void Method7823_A(Type863_A P_0, float P_1, bool P_2, bool P_3)
	{
		if (P_0?.Fault != null)
		{
			if (Open == null)
			{
				Type987_S type987_S = (Open = new Type987_S());
			}
			if (Open.JobCount < 100)
			{
				Open.Prop1424_J += Type987_S.Method7778_A(Method7792_A(P_0), P_1, P_2, P_3);
			}
		}
	}

	public void Method7824_A(bool P_0)
	{
		if (Open == null)
		{
			Type987_S type987_S = (Open = new Type987_S());
		}
		Open.Prop1422_H++;
		if (P_0)
		{
			Open.Prop1423_F++;
		}
	}

	public void Method7825_A(int P_0, long P_1, double P_2)
	{
		Type987_S type987_S = Open ?? new Type987_S();
		Open = null;
		type987_S.Prop1419_D = P_0;
		type987_S.Prop1420_N = P_1;
		type987_S.Prop1421_P = (long)Math.Max(0.0, P_2);
		if (Log == null)
		{
			List<Type987_S> list = (Log = new List<Type987_S>());
		}
		Log.RemoveAll((Type987_S type987_S2) => type987_S2 == null || type987_S2.Prop1419_D >= P_0);
		Log.Add(type987_S);
		while (Log.Count > 30)
		{
			Log.RemoveAt(0);
		}
	}

	public long Method7826_A(long P_0)
	{
		Days++;
		if (Nets == null)
		{
			List<long> list = (Nets = new List<long>());
		}
		Nets.Add(P_0);
		while (Nets.Count > 7)
		{
			Nets.RemoveAt(0);
		}
		if (Nets.Count < 7)
		{
			return 0L;
		}
		long num = Nets.Sum();
		if (num <= BestWeek)
		{
			return 0L;
		}
		BestWeek = num;
		return num;
	}

	public bool Method7827_A(Type867_b P_0, out string P_1)
	{
		long career = Career;
		long perfects = Perfects;
		long bestWeek = BestWeek;
		long jobs = Jobs;
		long hand = Hand;
		long days = Days;
		P_1 = null;
		if (Marked)
		{
			P_1 = "marked " + (Mark)Marks/*cast due to .constrained prefix*/;
		}
		else if (P_0 == null)
		{
			P_1 = "no shop";
		}
		else if (career < 0 || perfects < 0 || bestWeek < 0 || jobs < 0 || hand < 0 || days < 0)
		{
			P_1 = "a number below zero";
		}
		else if (days > Math.Max(0, P_0.Day - FromDay + 1))
		{
			P_1 = "more days closed than the shop has";
		}
		else if ((double)days * 60.0 > P_0.PlaySeconds + 1.0)
		{
			P_1 = "days shorter than a day can be";
		}
		else if (jobs > (days + 1) * 60)
		{
			P_1 = "more jobs than the days hold";
		}
		else if (hand > (days + 1) * 30)
		{
			P_1 = "more repairs by hand than the days hold";
		}
		else if (perfects > hand)
		{
			P_1 = "more perfect repairs than repairs";
		}
		else if (career > jobs * 75)
		{
			P_1 = "more points than the jobs can bring";
		}
		else if (bestWeek > 300000000)
		{
			P_1 = "a week no shop can have";
		}
		else if (bestWeek > 0 && days < 7)
		{
			P_1 = "a best week before a week was played";
		}
		return P_1 == null;
	}
}
