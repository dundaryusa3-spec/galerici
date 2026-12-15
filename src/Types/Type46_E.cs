using System;
using Godot;
using ServisJaya;

namespace Recovered_A;

public sealed class Type46_E
{
	public const int field626_A = 16;

	public const int field627_a = 1008;

	public readonly Quaternion[] field628_A = new Quaternion[16];

	public Vector3 field629_A;

	public const float field630_A = (float)Math.PI / 180f;

	public Type46_E()
	{
		Method407_A();
	}

	public void Method407_A()
	{
		for (int i = 0; i < 16; i++)
		{
			field628_A[i] = Quaternion.Identity;
		}
		field629_A = Vector3.Zero;
	}

	public void Method408_A(Type46_E P_0)
	{
		Array.Copy(P_0.field628_A, field628_A, 16);
		field629_A = P_0.field629_A;
	}

	public void Method409_a()
	{
		for (int i = 0; i < 16; i++)
		{
			field628_A[i] = Method410_A(field628_A[i]);
		}
	}

	public static Quaternion Method410_A(Quaternion P_0)
	{
		float num = P_0.X * P_0.X + P_0.Y * P_0.Y + P_0.Z * P_0.Z + P_0.W * P_0.W;
		if (num < 1E-12f || float.IsNaN(num))
		{
			return Quaternion.Identity;
		}
		float num2 = 1f / Mathf.Sqrt(num);
		return new Quaternion(P_0.X * num2, P_0.Y * num2, P_0.Z * num2, P_0.W * num2);
	}

	public static Quaternion Method411_A(Quaternion P_0, Quaternion P_1, float P_2)
	{
		if (P_2 <= 0f)
		{
			return Method410_A(P_0);
		}
		if (P_2 >= 1f)
		{
			return Method410_A(P_1);
		}
		return Method410_A(Method410_A(P_0).Slerp(Method410_A(P_1), P_2));
	}

	public void Method412_A(Type46_E P_0, float P_1)
	{
		if (P_1 <= 0f)
		{
			return;
		}
		if (P_1 >= 1f)
		{
			Method408_A(P_0);
			return;
		}
		for (int i = 0; i < 16; i++)
		{
			field628_A[i] = Method411_A(field628_A[i], P_0.field628_A[i], P_1);
		}
		field629_A = field629_A.Lerp(P_0.field629_A, P_1);
	}

	public void Method413_A(Type46_E P_0, float P_1, int P_2)
	{
		if (P_1 <= 0f)
		{
			return;
		}
		for (int i = 0; i < 16; i++)
		{
			if ((P_2 & (1 << i)) != 0)
			{
				field628_A[i] = Method411_A(field628_A[i], P_0.field628_A[i], P_1);
			}
		}
	}

	public static Quaternion Method414_A(float P_0)
	{
		return new Quaternion(Vector3.Right, P_0 * ((float)Math.PI / 180f));
	}

	public static Quaternion Method415_a(float P_0)
	{
		return new Quaternion(Vector3.Up, P_0 * ((float)Math.PI / 180f));
	}

	public static Quaternion Method416_B(float P_0)
	{
		return new Quaternion(Vector3.Back, P_0 * ((float)Math.PI / 180f));
	}

	public static Quaternion Method417_A(float P_0, float P_1, float P_2)
	{
		return Quaternion.FromEuler(new Vector3(P_0 * ((float)Math.PI / 180f), P_1 * ((float)Math.PI / 180f), P_2 * ((float)Math.PI / 180f)));
	}

	public void Method418_A(Type44_J P_0, float P_1, float P_2 = 0f, float P_3 = 0f)
	{
		field628_A[(int)P_0] = Method417_A(P_1, P_2, P_3);
	}

	public void Method419_A(Type44_J P_0, Quaternion P_1)
	{
		field628_A[(int)P_0] = field628_A[(int)P_0] * P_1;
	}

	public void Method420_A(in Type45_d m, out Vector3 P_1, out Quaternion P_2)
	{
		P_1 = m.field610_A + field629_A;
		P_2 = Method410_A(field628_A[0]);
	}

	public void Method421_a(in Type45_d m, out Vector3 P_1, out Quaternion P_2)
	{
		Quaternion quaternion = Method410_A(field628_A[0]);
		P_1 = m.field610_A + field629_A + quaternion * m.field611_a;
		P_2 = Method410_A(quaternion * field628_A[1]);
	}

	public void Method422_B(in Type45_d m, out Vector3 P_1, out Quaternion P_2)
	{
		Method421_a(in m, out var vector, out var quaternion);
		Quaternion quaternion2 = Method410_A(quaternion * field628_A[2]);
		P_1 = vector + quaternion * m.field612_B + quaternion2 * m.field613_b;
		P_2 = Method410_A(quaternion2 * field628_A[3]);
	}

	public Vector3 Method423_A(in Type45_d m, int P_1)
	{
		Method421_a(in m, out var vector, out var quaternion);
		return vector + quaternion * m.Method404_A(P_1);
	}

	public void Method424_A(int P_0, float P_1, float P_2, float P_3, float P_4 = 0f, float P_5 = 0f)
	{
		int num = ((P_0 > 0) ? 4 : 7);
		field628_A[num] = Method417_A(0f - P_1, (float)P_0 * P_5, (float)P_0 * P_2);
		field628_A[num + 1] = Method417_A(0f - Mathf.Max(0f, P_3), (float)(-P_0) * P_4, 0f);
		field628_A[num + 2] = Quaternion.Identity;
	}

	public void Method425_A(in Type45_d m, int P_1, Vector3 P_2, Vector3 P_3)
	{
		Method421_a(in m, out var vector, out var quaternion);
		Vector3 vector2 = vector + quaternion * m.Method404_A(P_1);
		float field618_a = m.field618_a;
		float num = m.field619_B + m.field620_b;
		Vector3 vector3 = P_2 - vector2;
		float num2 = vector3.Length();
		if (num2 < 0.0001f)
		{
			vector3 = Vector3.Down;
			num2 = 1f;
		}
		Vector3 vector4 = vector3 / num2;
		float num3 = Mathf.Clamp(num2, Mathf.Abs(field618_a - num) + 0.03f, field618_a + num - 0.004f);
		float num4 = (float)Math.PI - Mathf.Acos(Mathf.Clamp((field618_a * field618_a + num * num - num3 * num3) / (2f * field618_a * num), -1f, 1f));
		float angle = Mathf.Acos(Mathf.Clamp((field618_a * field618_a + num3 * num3 - num * num) / (2f * field618_a * num3), -1f, 1f));
		Vector3 vector5 = -vector4;
		Vector3 vector6 = P_3 - vector5 * P_3.Dot(vector5);
		if (vector6.LengthSquared() < 1E-06f)
		{
			vector6 = Vector3.Forward - vector5 * Vector3.Forward.Dot(vector5);
		}
		vector6 = vector6.Normalized();
		Vector3 vector7 = -vector6;
		Quaternion quaternion2 = Method410_A(new Quaternion(new Basis(vector5.Cross(vector7), vector5, vector7))) * new Quaternion(Vector3.Right, angle);
		int num5 = ((P_1 > 0) ? 4 : 7);
		field628_A[num5] = Method410_A(quaternion.Inverse() * quaternion2);
		field628_A[num5 + 1] = new Quaternion(Vector3.Right, 0f - num4);
		field628_A[num5 + 2] = Quaternion.Identity;
	}

	public void Method426_A(in Type45_d m, int P_1, Vector3 P_2, Vector3 P_3, float P_4)
	{
		if (!(P_4 <= 0.001f))
		{
			int num = ((P_1 > 0) ? 4 : 7);
			Quaternion quaternion = field628_A[num];
			Quaternion quaternion2 = field628_A[num + 1];
			Quaternion quaternion3 = field628_A[num + 2];
			Method425_A(in m, P_1, P_2, P_3);
			if (!(P_4 >= 0.999f))
			{
				field628_A[num] = Method411_A(quaternion, field628_A[num], P_4);
				field628_A[num + 1] = Method411_A(quaternion2, field628_A[num + 1], P_4);
				field628_A[num + 2] = Method411_A(quaternion3, field628_A[num + 2], P_4);
			}
		}
	}

	public void Method427_A(in Type45_d m, int P_1, float P_2, float P_3, float P_4, float P_5 = 0.5f, float P_6 = 0.6f, float P_7 = 0.6f)
	{
		Vector3 vector = Method423_A(in m, P_1);
		float field609_A = m.field609_A;
		Method425_A(in m, P_1, vector + new Vector3((float)P_1 * P_2 * field609_A, P_3 * field609_A, P_4 * field609_A), new Vector3((float)P_1 * P_5, 0f - P_6, 0f - P_7));
	}

	public void Method428_A(int P_0, float P_1, float P_2 = 0f, float P_3 = 0f)
	{
		int num = ((P_0 > 0) ? 6 : 9);
		field628_A[num] = Method417_A(0f - P_1, (float)P_0 * P_2, (float)P_0 * P_3);
	}

	public void Method429_A(int P_0, float P_1, float P_2, float P_3 = 0f, float P_4 = 0f)
	{
		int num = ((P_0 > 0) ? 10 : 13);
		field628_A[num] = Method417_A(0f - P_1, 0f, (float)P_0 * P_4);
		field628_A[num + 1] = Method417_A(Mathf.Max(0f, P_2), 0f, 0f);
		field628_A[num + 2] = Method417_A(P_3, 0f, 0f);
	}

	public void Method430_A(in Type45_d m, int P_1, Vector3 P_2, float P_3 = 0f, float P_4 = 6f)
	{
		Method420_A(in m, out var vector, out var quaternion);
		Vector3 vector2 = vector + quaternion * m.Method405_a(P_1);
		float field621_C = m.field621_C;
		float field622_c = m.field622_c;
		Vector3 vector3 = P_2 - vector2;
		float num = vector3.Length();
		if (num < 0.0001f)
		{
			vector3 = Vector3.Down;
			num = 1f;
		}
		Vector3 vector4 = vector3 / num;
		float num2 = Mathf.Clamp(num, Mathf.Abs(field621_C - field622_c) + 0.05f, field621_C + field622_c - 0.003f);
		float angle = (float)Math.PI - Mathf.Acos(Mathf.Clamp((field621_C * field621_C + field622_c * field622_c - num2 * num2) / (2f * field621_C * field622_c), -1f, 1f));
		float num3 = Mathf.Acos(Mathf.Clamp((field621_C * field621_C + num2 * num2 - field622_c * field622_c) / (2f * field621_C * num2), -1f, 1f));
		float num4 = (float)P_1 * P_4 * ((float)Math.PI / 180f);
		Vector3 vector5 = new Vector3(Mathf.Sin(num4), 0f, Mathf.Cos(num4));
		Vector3 vector6 = -vector4;
		Vector3 vector7 = vector5 - vector6 * vector5.Dot(vector6);
		if (vector7.LengthSquared() < 1E-06f)
		{
			vector7 = Vector3.Up - vector6 * Vector3.Up.Dot(vector6);
		}
		vector7 = vector7.Normalized();
		Quaternion quaternion2 = Method410_A(Method410_A(new Quaternion(new Basis(vector6.Cross(vector7), vector6, vector7))) * new Quaternion(Vector3.Right, 0f - num3));
		Quaternion quaternion3 = new Quaternion(Vector3.Right, angle);
		int num5 = ((P_1 > 0) ? 10 : 13);
		field628_A[num5] = Method410_A(quaternion.Inverse() * quaternion2);
		field628_A[num5 + 1] = quaternion3;
		Quaternion quaternion4 = new Quaternion(Vector3.Up, num4) * new Quaternion(Vector3.Right, P_3 * ((float)Math.PI / 180f));
		field628_A[num5 + 2] = Method410_A(Method410_A(quaternion2 * quaternion3).Inverse() * quaternion4);
	}

	public static float Method431_b(float P_0)
	{
		if (!(P_0 < 0f))
		{
			if (!(P_0 > 1f))
			{
				return P_0;
			}
			return 1f;
		}
		return 0f;
	}

	public static float Method432_C(float P_0)
	{
		P_0 = Method431_b(P_0);
		return P_0 * P_0 * (3f - 2f * P_0);
	}

	public static float Method433_c(float P_0)
	{
		P_0 = Method431_b(P_0);
		return P_0 * P_0 * P_0 * (P_0 * (P_0 * 6f - 15f) + 10f);
	}

	public static float Method434_a(float P_0, float P_1, float P_2)
	{
		return Method432_C((P_2 - P_0) / (P_1 - P_0));
	}

	public static float Method435_A(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		return Method434_a(P_1, P_2, P_0) * (1f - Method434_a(P_3, P_4, P_0));
	}

	public static float Method436_D(float P_0)
	{
		return P_0 - Mathf.Floor(P_0);
	}

	private static float Method437_A(int P_0)
	{
		int num = (P_0 ^ (P_0 >>> 16)) * 2146121005;
		int num2 = (num ^ (num >>> 15)) * -2073254261;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFFFF) / 16777216f;
	}

	public static float Method438_A(int P_0, int P_1)
	{
		return Method437_A((P_0 * 73856093) ^ (P_1 * 19349663));
	}

	public static float Method439_A(float P_0, int P_1)
	{
		int num = Mathf.FloorToInt(P_0);
		float num2 = P_0 - (float)num;
		float num3 = Method438_A(num, P_1);
		float num4 = Method438_A(num + 1, P_1);
		return (num3 + (num4 - num3) * (num2 * num2 * (3f - 2f * num2))) * 2f - 1f;
	}
}
