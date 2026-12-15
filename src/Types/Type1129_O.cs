using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ServisJaya;

namespace Recovered_b;

public static class Type1129_O
{

	public static string Method10880_A(PcSlot P_0)
	{
		return P_0.ToString();
	}

	public static Type1151_q Method10881_A(this IReadOnlyDictionary<string, string> P_0, PcSlot P_1)
	{
		if (P_0 == null || !P_0.TryGetValue(Method10880_A(P_1), out var value))
		{
			return null;
		}
		return Type1152_R.Method11066_A(value);
	}

	public static void Method10882_A(this Dictionary<string, string> P_0, PcSlot P_1, string P_2)
	{
		if (string.IsNullOrEmpty(P_2))
		{
			P_0.Remove(Method10880_A(P_1));
		}
		else
		{
			P_0[Method10880_A(P_1)] = P_2;
		}
	}

	public static IEnumerable<Type1151_q> Method10883_A(this IReadOnlyDictionary<string, string> P_0)
	{
		if (P_0 != null)
		{
			return from type1151_q in P_0.Values.Select(Type1152_R.Method11066_A)
				where type1151_q != null
				select type1151_q;
		}
		return Enumerable.Empty<Type1151_q>();
	}

	public static List<string> Method10884_a(this IReadOnlyDictionary<string, string> P_0)
	{
		return (from type1151_q in P_0.Method10883_A()
			where type1151_q.Id != "cool_box"
			select type1151_q.Id).ToList();
	}

	public static IEnumerable<Type1151_q> Method10885_B(this IReadOnlyDictionary<string, string> P_0)
	{
		Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Storage);
		if (type1151_q != null)
		{
			yield return type1151_q;
		}
		Type1151_q type1151_q2 = P_0.Method10881_A(PcSlot.Storage2);
		if (type1151_q2 != null)
		{
			yield return type1151_q2;
		}
	}

	public static int Method10886_b(this IReadOnlyDictionary<string, string> P_0)
	{
		Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Cooler);
		if (type1151_q == null || type1151_q.Id == "cool_box")
		{
			return P_0.Method10881_A(PcSlot.Cpu)?.BoxCooler ?? 0;
		}
		return type1151_q.Cap;
	}

	public static int Method10887_C(this IReadOnlyDictionary<string, string> P_0)
	{
		return (int)MathF.Round((float)(P_0.Method10881_A(PcSlot.Cpu)?.Tdp ?? 0) * 1.25f) + (P_0.Method10881_A(PcSlot.Gpu)?.Watt ?? 0) + 60;
	}

	public static int Method10888_c(this IReadOnlyDictionary<string, string> P_0)
	{
		return (P_0.Method10881_A(PcSlot.Case)?.Fans ?? 0) + (P_0.Method10881_A(PcSlot.Fan)?.Fans ?? 0);
	}
}
