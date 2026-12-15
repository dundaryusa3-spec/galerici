using Godot;

namespace Recovered_B;

public static class Type1078_Z
{
	public static float Method10150_A(float P_0, float P_1, float P_2, float P_3, float P_4, bool P_5 = true)
	{
		float num = ((Mathf.Abs(P_2 - P_1) < 1E-09f) ? 0f : ((P_0 - P_1) / (P_2 - P_1)));
		if (P_5)
		{
			num = Mathf.Clamp(num, 0f, 1f);
		}
		return P_3 + (P_4 - P_3) * num;
	}

	public static float Method10151_A(float P_0, double P_1)
	{
		return 1f - Mathf.Exp((0f - P_0) * (float)P_1);
	}

	public static float Method10152_A(float P_0, float P_1, float P_2)
	{
		return Mathf.MoveToward(P_0, P_1, P_2);
	}

	public static float Method10153_A(float P_0)
	{
		return 1f + 2.70158f * Mathf.Pow(P_0 - 1f, 3f) + 1.70158f * Mathf.Pow(P_0 - 1f, 2f);
	}

	public static float Method10154_a(float P_0)
	{
		return 1f - Mathf.Pow(1f - P_0, 3f);
	}

	public static float Method10155_B(float P_0)
	{
		if (!(P_0 < 0.5f))
		{
			return 1f - Mathf.Pow(-2f * P_0 + 2f, 2f) / 2f;
		}
		return 2f * P_0 * P_0;
	}

	public static float Method10156_A(float P_0, float P_1)
	{
		float num = (P_1 - P_0) % 360f;
		if (num > 180f)
		{
			num -= 360f;
		}
		if (num < -180f)
		{
			num += 360f;
		}
		return num;
	}
}
