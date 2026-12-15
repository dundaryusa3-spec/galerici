using Godot;

namespace Recovered_d;

public struct Type2249_J
{
	public float field18720_A;

	public Color field18721_A;

	public float field18722_a;

	public Color field18723_a;

	public float field18724_B;

	public Color field18725_B;

	public float field18726_b;

	public Color field18727_b;

	public float field18728_C;

	public float field18729_c;

	public float field18730_D;

	public float field18731_d;

	public static readonly Type2249_J[] field18732_A = new Type2249_J[7]
	{
		Method19057_A(7.5f, "#DCE6FA", 0.84f, "#CCD6EE", 0.3f, "#A8B2D0", 0.26f, "#D6E4FF", 1.2f, 22f, 10f, 1.35f),
		Method19057_A(9f, "#E6EDFA", 1.02f, "#D2DAEC", 0.33f, "#AEB8D2", 0.26f, "#E2ECFF", 1.5f, 27f, 8f, 1.32f),
		Method19057_A(12.5f, "#FFF6E6", 1.2f, "#E2DED8", 0.35f, "#B8BCCC", 0.26f, "#FFF6E0", 1.1f, 62f, 0f, 1.22f),
		Method19057_A(15f, "#FFEED2", 1.08f, "#E4DAD0", 0.34f, "#BEBCC6", 0.26f, "#FFE2B0", 1.5f, 38f, 12f, 1.25f),
		Method19057_A(16.75f, "#FFDCB0", 0.7f, "#E0CCC0", 0.33f, "#C2B4B0", 0.31f, "#FFB25C", 2.2f, 21f, 20f, 1.22f),
		Method19057_A(17.6f, "#D8B0BE", 0.36f, "#B4A6C8", 0.27f, "#A49CB8", 0.31f, "#D07E86", 1f, 11f, 24f, 1.28f),
		Method19057_A(18.2f, "#8890C4", 0.22f, "#9098C6", 0.19f, "#8286B0", 0.28f, "#6672BA", 0.45f, 7f, 26f, 1.35f)
	};

	public const float field18733_E = 984f;

	private static Type2249_J Method19057_A(float P_0, string P_1, float P_2, string P_3, float P_4, string P_5, float P_6, string P_7, float P_8, float P_9, float P_10, float P_11)
	{
		return new Type2249_J
		{
			field18720_A = P_0 * 60f,
			field18721_A = new Color(P_1),
			field18722_a = P_2,
			field18723_a = new Color(P_3),
			field18724_B = P_4,
			field18725_B = new Color(P_5),
			field18726_b = P_6,
			field18727_b = new Color(P_7),
			field18728_C = P_8,
			field18729_c = P_9,
			field18730_D = P_10,
			field18731_d = P_11
		};
	}

	public static Type2249_J Method19058_A(float P_0)
	{
		Type2249_J[] array = field18732_A;
		if (P_0 <= array[0].field18720_A)
		{
			return array[0];
		}
		if (P_0 >= array[^1].field18720_A)
		{
			return array[^1];
		}
		for (int i = 0; i + 1 < array.Length; i++)
		{
			if (!(P_0 > array[i + 1].field18720_A))
			{
				float num = (P_0 - array[i].field18720_A) / Mathf.Max(1f, array[i + 1].field18720_A - array[i].field18720_A);
				num = num * num * (3f - 2f * num);
				Type2249_J type2249_J = array[i];
				Type2249_J type2249_J2 = array[i + 1];
				return new Type2249_J
				{
					field18720_A = P_0,
					field18721_A = type2249_J.field18721_A.Lerp(type2249_J2.field18721_A, num),
					field18722_a = Mathf.Lerp(type2249_J.field18722_a, type2249_J2.field18722_a, num),
					field18723_a = type2249_J.field18723_a.Lerp(type2249_J2.field18723_a, num),
					field18724_B = Mathf.Lerp(type2249_J.field18724_B, type2249_J2.field18724_B, num),
					field18725_B = type2249_J.field18725_B.Lerp(type2249_J2.field18725_B, num),
					field18726_b = Mathf.Lerp(type2249_J.field18726_b, type2249_J2.field18726_b, num),
					field18727_b = type2249_J.field18727_b.Lerp(type2249_J2.field18727_b, num),
					field18728_C = Mathf.Lerp(type2249_J.field18728_C, type2249_J2.field18728_C, num),
					field18729_c = Mathf.Lerp(type2249_J.field18729_c, type2249_J2.field18729_c, num),
					field18730_D = Mathf.Lerp(type2249_J.field18730_D, type2249_J2.field18730_D, num),
					field18731_d = Mathf.Lerp(type2249_J.field18731_d, type2249_J2.field18731_d, num)
				};
			}
		}
		return array[^1];
	}
}
