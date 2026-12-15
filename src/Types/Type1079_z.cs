using System;
using System.Collections.Generic;
using Godot;

namespace Recovered_B;

public static class Type1079_z
{
	public static float Method10157_A(this Random P_0, float P_1, float P_2)
	{
		return P_1 + (float)P_0.NextDouble() * (P_2 - P_1);
	}

	public static bool Method10158_A(this Random P_0, float P_1)
	{
		return P_0.NextDouble() < (double)P_1;
	}

	public static A Method10159_A<A>(this Random P_0, IReadOnlyList<A> P_1)
	{
		if (P_1.Count != 0)
		{
			return P_1[P_0.Next(P_1.Count)];
		}
		return default(A);
	}

	public static A Method10160_A<A>(this Random P_0, IReadOnlyList<A> P_1, Func<A, float> P_2)
	{
		float num = 0f;
		foreach (A item in P_1)
		{
			num += Mathf.Max(0f, P_2(item));
		}
		if (num <= 0f)
		{
			return P_0.Method10159_A(P_1);
		}
		float num2 = (float)P_0.NextDouble() * num;
		foreach (A item2 in P_1)
		{
			num2 -= Mathf.Max(0f, P_2(item2));
			if (num2 <= 0f)
			{
				return item2;
			}
		}
		return P_1[P_1.Count - 1];
	}

	public static void Method10161_A<A>(this Random P_0, IList<A> P_1)
	{
		for (int num = P_1.Count - 1; num > 0; num--)
		{
			int num2 = P_0.Next(num + 1);
			int index = num;
			int index2 = num2;
			A value = P_1[num2];
			A value2 = P_1[num];
			P_1[index] = value;
			P_1[index2] = value2;
		}
	}
}
