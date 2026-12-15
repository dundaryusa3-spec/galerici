using System;
using Recovered_B;

namespace Recovered_C;

public static class Type1200_a
{
	public const float field12065_A = 0.14f;

	public const float field12066_a = 0.35f;

	public const int field12067_A = 5;

	public static readonly Type1199_A[] field12068_A = new Type1199_A[5]
	{
		new Type1199_A
		{
			Name = Type870_c.Method6860_d("Pemula"),
			MaxDifficulty = 2,
			Quality = 0.75f,
			TimeMul = 1.5f,
			Hours = 0
		},
		new Type1199_A
		{
			Name = Type870_c.Method6860_d("Junior"),
			MaxDifficulty = 3,
			Quality = 0.77f,
			TimeMul = 1.45f,
			Hours = 6
		},
		new Type1199_A
		{
			Name = Type870_c.Method6860_d("Madya"),
			MaxDifficulty = 4,
			Quality = 0.8f,
			TimeMul = 1.35f,
			Hours = 14
		},
		new Type1199_A
		{
			Name = Type870_c.Method6860_d("Senior"),
			MaxDifficulty = 5,
			Quality = 0.84f,
			TimeMul = 1.25f,
			Hours = 26
		},
		new Type1199_A
		{
			Name = Type870_c.Method6860_d("Ahli"),
			MaxDifficulty = 5,
			Quality = 0.88f,
			TimeMul = 1.15f,
			Hours = 40
		}
	};

	public const float field12069_B = 0.55f;

	public const int field12070_a = 2;

	public const int field12071_B = 3;

	public const long field12072_A = 100000L;

	public const int field12073_b = 2;

	public const float field12074_b = 1.5f;

	public static Type1199_A Method11506_A(int P_0)
	{
		return field12068_A[Math.Clamp(P_0, 1, 5) - 1];
	}

	public static long Method11507_A(string P_0)
	{
		int num;
		switch (P_0)
		{
		case "kipas":
		case "radio":
		case "setrika":
			num = 400000;
			break;
		case "ricecooker":
			num = 500000;
			break;
		case "boombox":
			num = 550000;
			break;
		case "hp":
			num = 600000;
			break;
		case "konsol":
			num = 650000;
			break;
		case "tv":
			num = 800000;
			break;
		case "laptop":
			num = 900000;
			break;
		default:
			num = 500000;
			break;
		}
		return num;
	}
}
