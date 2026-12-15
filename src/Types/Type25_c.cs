using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using ServisJaya;

namespace Recovered_A;

public static class Type25_c
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type26_A
	{
		public Type46_E field360_A;

		public Vector3 field361_A;

		public float field362_A;

		public Quaternion field363_A;

		public Quaternion field364_a;

		public float field365_a;
	}

	public const float field356_A = 0.27f;

	public const float field357_a = 4.2f;

	public const float field358_B = 0.13f;

	public const float field359_b = 0.85f;

	public static bool Method231_A(Anim P_0)
	{
		if ((uint)(P_0 - 6) <= 2u || P_0 == Anim.WorkSeated)
		{
			return true;
		}
		return false;
	}

	public static void Method232_A(Anim P_0, CharacterRig P_1, Type46_E P_2, float P_3, float P_4)
	{
		P_2.Method407_A();
		switch (P_0)
		{
		case Anim.Idle:
			Method239_A(P_1, P_2);
			break;
		case Anim.Walk:
			Method240_a(P_1, P_2);
			break;
		case Anim.Talk:
			Method241_B(P_1, P_2);
			break;
		case Anim.Listen:
			Method242_b(P_1, P_2);
			break;
		case Anim.Wave:
			Method244_a(P_1, P_2, P_3, P_4);
			break;
		case Anim.Nod:
			Method243_A(P_1, P_2, P_3, P_4);
			break;
		case Anim.Sit:
			Method248_C(P_1, P_2);
			break;
		case Anim.SitRead:
			Method250_c(P_1, P_2);
			break;
		case Anim.SitImpatient:
			Method251_D(P_1, P_2);
			break;
		case Anim.WorkBench:
			Method252_d(P_1, P_2);
			break;
		case Anim.WorkSeated:
			Method253_E(P_1, P_2);
			break;
		case Anim.ReachShelf:
			Method255_e(P_1, P_2);
			break;
		case Anim.Cashier:
			Method256_F(P_1, P_2);
			break;
		case Anim.Cheer:
			Method261_C(P_1, P_2, P_3, P_4);
			break;
		case Anim.Angry:
			Method262_c(P_1, P_2, P_3, P_4);
			break;
		case Anim.Shrug:
			Method245_B(P_1, P_2, P_3, P_4);
			break;
		case Anim.Drink:
			Method258_b(P_1, P_2, P_3, P_4);
			break;
		}
		P_2.Method409_a();
	}

	private static void Method233_A(CharacterRig P_0, Type46_E P_1, float P_2, float P_3 = 0f, float P_4 = 0f)
	{
		P_1.Method418_A(Type44_J.Spine, P_2 + P_0.field369_A.field347_A, P_3, P_4);
	}

	private static void Method234_a(CharacterRig P_0, Type46_E P_1, float P_2, float P_3, float P_4 = 0f)
	{
		float field347_A = P_0.field369_A.field347_A;
		P_1.Method418_A(Type44_J.Neck, P_2 * 0.4f - field347_A * 0.45f, P_3 * 0.45f, P_4 * 0.3f);
		P_1.Method418_A(Type44_J.Head, P_2 * 0.6f - field347_A * 0.25f, P_3 * 0.55f, P_4 * 0.7f + P_0.field369_A.field352_c);
	}

	private static void Method235_A(CharacterRig P_0, Type46_E P_1, float P_2 = 1f, float P_3 = 7f, float P_4 = 0f, float P_5 = 0f, float P_6 = 0f, float P_7 = 0f)
	{
		Type45_d m = P_0.field368_A;
		P_1.Method430_A(in m, 1, new Vector3(m.field616_D.X * P_2, m.field623_D + P_6, 0f), P_4, P_3);
		P_1.Method430_A(in m, -1, new Vector3(m.field617_d.X * P_2, m.field623_D + P_7, 0f), P_5, P_3);
	}

	private static void Method236_A(Type46_E P_0, int P_1, float P_2 = 0f, float P_3 = 0f)
	{
		P_0.Method424_A(P_1, 2.5f + P_2, 5.5f + P_3, 13f, 10f);
	}

	private static void Method237_A(CharacterRig P_0, float P_1, float P_2, float P_3, out float P_4, out float P_5)
	{
		float num = 3.6f / (0.55f + P_3);
		float num2 = P_1 / num + Type46_E.Method438_A(40, P_0.Seed) * 17f;
		int num3 = Mathf.FloorToInt(num2);
		float num4 = num2 - (float)num3;
		float num5 = ((Type46_E.Method438_A(num3, P_0.Seed + 41) < 0.3f + 0.45f * P_3) ? (Type46_E.Method435_A(num4, 0.04f, 0.24f, 0.66f, 0.92f) * P_2) : 0f);
		P_5 = (Type46_E.Method438_A(num3, P_0.Seed + 42) * 2f - 1f) * 42f * num5;
		P_4 = (Type46_E.Method438_A(num3, P_0.Seed + 43) * 2f - 1f) * 7f * num5;
	}

	private static float Method238_A(CharacterRig P_0, Type46_E P_1, float P_2 = 1f, float P_3 = 1f, float P_4 = 1f, float P_5 = 1f)
	{
		float field609_A = P_0.field368_A.field609_A;
		float num = P_0.field373_A * ((float)Math.PI * 2f) / (P_0.field369_A.field350_b * P_3) + Type46_E.Method438_A(30, P_0.Seed) * ((float)Math.PI * 2f);
		float num2 = Mathf.Clamp(Mathf.Sin(num) * 1.8f, -1f, 1f);
		num2 = num2 * (1.5f - 0.5f * num2 * num2) * P_4;
		float num3 = Mathf.Sin(num * 2.3f + 1.1f);
		P_1.field629_A = new Vector3(num2 * 0.032f * field609_A, (0f - (0.012f + 0.009f * Mathf.Abs(num2))) * field609_A, 0.004f * field609_A * num3);
		P_1.Method418_A(Type44_J.Hips, 0f, num2 * 1.6f, num2 * 2.8f);
		Method233_A(P_0, P_1, P_2, (0f - num2) * 2.2f, (0f - num2) * 3.6f);
		Method235_A(P_0, P_1, P_5);
		return num2;
	}

	public static void Method239_A(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		float field377_b = P_0.field377_b;
		float num = Method238_A(P_0, P_1, 1f, Mathf.Lerp(1f, 0.42f, field377_b));
		float num2 = Mathf.Sin(field373_A * 0.9f + (float)P_0.Seed) * 1.4f;
		Method236_A(P_1, 1, num2 + num * 1.5f, num * 1.2f);
		Method236_A(P_1, -1, 0f - num2 - num * 1.5f, (0f - num) * 1.2f);
		Method237_A(P_0, field373_A, 1f - P_0.LookWeight, P_0.field369_A.field351_C + field377_b * 0.5f, out var num3, out var num4);
		float num5 = num3;
		float num6 = num4;
		float num7 = num * 1.4f;
		if (field377_b > 0.3f)
		{
			float num8 = Type46_E.Method434_a(0.3f, 0.6f, field377_b);
			float num9 = Type46_E.Method436_D(field373_A / 5.6f + Type46_E.Method438_A(31, P_0.Seed));
			float num10 = Type46_E.Method435_A(num9, 0.03f, 0.11f, 0.27f, 0.36f) * num8;
			if (num10 > 0.001f)
			{
				P_1.Method421_a(in m, out var vector, out var quaternion);
				Vector3 vector2 = vector + quaternion * new Vector3(0.05f * field609_A, 0.25f * field609_A, 0.25f * field609_A);
				P_1.Method426_A(in m, 1, vector2, new Vector3(1f, -0.35f, -0.2f), num10);
				P_1.field628_A[6] = Type46_E.Method411_A(P_1.field628_A[6], Type46_E.Method417_A(-20f, -60f, 0f), num10);
				num5 = Mathf.Lerp(num5, 26f, num10);
				num6 = Mathf.Lerp(num6, 16f, num10);
			}
			float num11 = Type46_E.Method435_A(num9, 0.46f, 0.52f, 0.84f, 0.9f) * num8;
			if (num11 > 0.001f)
			{
				float num12 = 0.5f + 0.5f * Mathf.Sin(field373_A * ((float)Math.PI * 2f) * 3.1f);
				P_1.Method430_A(in m, -1, new Vector3(m.field617_d.X * 1.15f, m.field623_D, 0.05f * field609_A * num11), -13f * num12 * num11, 12f);
			}
		}
		Method234_a(P_0, P_1, num5, num6, num7);
	}

	public static void Method240_a(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field374_a = P_0.field374_a;
		float field375_B = P_0.field375_B;
		float num = P_0.Method294_A(field375_B);
		float num2 = Mathf.Clamp(field375_B / (1.25f * field609_A), 0.3f, 1.5f);
		float num3 = 2f * num * 0.6f;
		float num4 = num3 * 0.46f;
		float num5 = num3 * 0.54f;
		float leg = m.Leg;
		float num6 = 0.011f * field609_A;
		float num7 = leg - 0.004f;
		float num8 = leg - Mathf.Sqrt(Mathf.Max(0.01f, num7 * num7 - num4 * num4)) - num6;
		float num9 = Mathf.Max(0.022f * field609_A, num8 + 0.004f * field609_A);
		float num10 = 0.01f * field609_A;
		float num11 = 0.5f + 0.5f * Mathf.Cos((float)Math.PI * 4f * (field374_a - 0.03f));
		float num12 = num10 + (num9 - num10) * num11;
		float num13 = Mathf.Cos((float)Math.PI * 2f * field374_a);
		float num14 = Mathf.Sin((float)Math.PI * 2f * field374_a);
		float num15 = -5.5f * num2 * num13;
		float num16 = 2.6f * num2 * num14;
		float carryWeight = P_0.CarryWeight;
		P_1.field629_A = new Vector3(0.017f * field609_A * num2 * num14, 0f - num12, 0f);
		P_1.Method418_A(Type44_J.Hips, 0f, num15, num16);
		float num17 = 2.2f + 2.6f * num2;
		Method233_A(P_0, P_1, num17, (0f - num15) * (1.9f - 0.7f * carryWeight), (0f - num16) * 0.9f);
		float num18 = num15 * (0.9f - 0.7f * carryWeight);
		Method237_A(P_0, P_0.field373_A, (1f - P_0.LookWeight) * 0.45f, P_0.field369_A.field351_C, out var num19, out var num20);
		Method234_a(P_0, P_1, (0f - num17) * 0.7f + 1.2f * Mathf.Cos((float)Math.PI * 4f * field374_a) + num19, num18 + num20, (0f - num16) * 0.2f);
		for (int num21 = 1; num21 >= -1; num21 -= 2)
		{
			float num22 = Type46_E.Method436_D(field374_a + ((num21 > 0) ? 0f : 0.5f));
			float num23 = 0.05f * field609_A * Mathf.Min(1f, num2);
			float z;
			float num25;
			float num26;
			if (num22 < 0.6f)
			{
				float num24 = num22 / 0.6f;
				z = num4 - (num4 + num5) * num24;
				num25 = num6 * (1f - Type46_E.Method434_a(0f, 0.12f, num24)) + num23 * Type46_E.Method434_a(0.7f, 1f, num24);
				num26 = -13f * (1f - Type46_E.Method434_a(0f, 0.15f, num24)) + 27f * Type46_E.Method434_a(0.66f, 1f, num24);
			}
			else
			{
				float num27 = (num22 - 0.6f) / 0.39999998f;
				z = 0f - num5 + (num4 + num5) * Type46_E.Method432_C(num27);
				float num28 = (0.045f + 0.035f * Mathf.Min(1f, num2)) * field609_A;
				num25 = num23 * (1f - Type46_E.Method434_a(0f, 0.5f, num27)) + num28 * Mathf.Sin((float)Math.PI * Mathf.Pow(num27, 0.9f)) + num6 * Type46_E.Method434_a(0.8f, 1f, num27);
				num26 = 27f * (1f - Type46_E.Method434_a(0f, 0.5f, num27)) - 13f * Type46_E.Method434_a(0.62f, 1f, num27);
			}
			P_1.Method430_A(in m, num21, new Vector3(m.Method405_a(num21).X * 0.8f, m.field623_D + num25, z), num26, 4f);
		}
		float num29 = (0f - 23f * num2 * P_0.field369_A.field348_a) * Mathf.Cos((float)Math.PI * 2f * field374_a - 0.25f);
		float num30 = 0f - num29;
		P_1.Method424_A(1, num29 + 3f, 5.5f, 13f + 0.6f * Mathf.Max(0f, num29) + 0.15f * Mathf.Max(0f, 0f - num29), 9f);
		P_1.Method424_A(-1, num30 + 3f, 5.5f, 13f + 0.6f * Mathf.Max(0f, num30) + 0.15f * Mathf.Max(0f, 0f - num30), 9f);
	}

	public static void Method241_B(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field353_D = P_0.field369_A.field353_D;
		float num = P_0.field373_A * (0.9f + 0.25f * field353_D);
		int seed = P_0.Seed;
		float num2 = Method238_A(P_0, P_1, 1.5f, 0.8f, 0.7f);
		float num3 = 0.55f + 0.45f * Type46_E.Method434_a(-0.6f, 0f, Type46_E.Method439_A(num * 0.45f, seed + 21));
		float num4 = num3 * (0.7f + 0.3f * Type46_E.Method434_a(-0.3f, 0.4f, Type46_E.Method439_A(num * 0.8f, seed + 22)));
		float num5 = Type46_E.Method434_a(0f, 0.5f, Type46_E.Method439_A(num * 0.6f + 4f, seed + 23));
		bool num6 = (seed & 2) == 0;
		float num7 = (num6 ? num4 : num5);
		float num8 = (num6 ? num5 : num4);
		float num9 = Mathf.Sin(num * ((float)Math.PI * 2f) * 1.55f);
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method417_A(1.5f * num3, 3.5f * Type46_E.Method439_A(num * 0.4f, seed + 24), 0f));
		for (int num10 = 1; num10 >= -1; num10 -= 2)
		{
			float num11 = ((num10 > 0) ? num8 : num7);
			int num12 = ((num10 > 0) ? 50 : 60);
			Method236_A(P_1, num10, (float)num10 * num2 * 1.5f, (float)num10 * num2);
			if (!(num11 <= 0.001f))
			{
				Vector3 vector = P_1.Method423_A(in m, num10) + new Vector3((float)num10 * (0.075f + 0.1f * Type46_E.Method439_A(num * 0.9f, seed + num12) * field353_D), -0.185f + 0.11f * Type46_E.Method439_A(num * 1.1f, seed + num12 + 1) * field353_D + 0.03f * num9, 0.245f + 0.05f * Type46_E.Method439_A(num * 0.8f, seed + num12 + 2)) * field609_A;
				P_1.Method426_A(in m, num10, vector, new Vector3((float)num10 * 0.5f, -0.7f, -0.5f), num11);
				int num13 = ((num10 > 0) ? 6 : 9);
				P_1.field628_A[num13] = Type46_E.Method411_A(Quaternion.Identity, Type46_E.Method417_A(8f, (float)num10 * 55f, 0f), num11);
			}
		}
		float num14 = 3.5f * num9 * num3;
		Method234_a(P_0, P_1, num14 + 2f * Type46_E.Method439_A(num * 0.6f, seed + 25), 5f * Type46_E.Method439_A(num * 0.45f, seed + 26), num2 * 1.2f + 3f * Type46_E.Method439_A(num * 0.35f, seed + 27));
	}

	public static void Method242_b(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		float num = Method238_A(P_0, P_1, 1f, 1.1f, 0.8f);
		if ((P_0.Seed & 1) == 0)
		{
			P_1.Method420_A(in m, out var vector, out var _);
			Vector3 vector2 = new Vector3(vector.X * 0.6f, vector.Y + 0.005f * field609_A, 0.165f * field609_A);
			P_1.Method425_A(in m, 1, vector2 + new Vector3(0.03f * field609_A, 0.012f * field609_A, 0f), new Vector3(1f, -0.3f, -0.45f));
			P_1.Method425_A(in m, -1, vector2 + new Vector3(-0.03f * field609_A, 0f, 0.012f * field609_A), new Vector3(-1f, -0.3f, -0.45f));
		}
		else
		{
			Method236_A(P_1, 1, num * 1.5f, num);
			Method236_A(P_1, -1, (0f - num) * 1.5f, 0f - num);
		}
		float num2 = Type46_E.Method436_D(field373_A / 2.7f + Type46_E.Method438_A(32, P_0.Seed));
		float num3 = Type46_E.Method435_A(num2, 0f, 0.07f, 0.09f, 0.2f) + 0.6f * Type46_E.Method435_A(num2, 0.2f, 0.27f, 0.29f, 0.4f);
		Method234_a(P_0, P_1, 2f + 8f * num3, 0f, 4f + num);
	}

	public static void Method243_A(CharacterRig P_0, Type46_E P_1, float P_2, float P_3)
	{
		Method239_A(P_0, P_1);
		float num = ((P_3 > 0f) ? (P_2 / P_3) : 1f);
		float num2 = Type46_E.Method435_A(num, 0.05f, 0.25f, 0.3f, 0.5f) + 0.7f * Type46_E.Method435_A(num, 0.5f, 0.66f, 0.7f, 0.9f);
		P_1.Method419_A(Type44_J.Head, Type46_E.Method414_A(11f * num2));
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method414_A(3f * num2));
	}

	public static void Method244_a(CharacterRig P_0, Type46_E P_1, float P_2, float P_3)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float num = Type46_E.Method435_A((P_3 > 0f) ? (P_2 / P_3) : 1f, 0f, 0.2f, 0.74f, 1f);
		float num2 = Method238_A(P_0, P_1, 0.5f, 1f, 0.6f);
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method417_A(-2f * num, 0f, 2.5f * num));
		Method236_A(P_1, 1, num2, num2);
		Method236_A(P_1, -1, 0f - num2, 0f - num2);
		float num3 = Mathf.Sin(16.964602f * P_2);
		Vector3 vector = P_1.Method423_A(in m, -1) + new Vector3(0f - (0.2f + 0.085f * num3), 0.34f, 0.17f) * field609_A;
		P_1.Method426_A(in m, -1, vector, new Vector3(-0.55f, -1f, -0.15f), num);
		P_1.field628_A[9] = Type46_E.Method411_A(Quaternion.Identity, Type46_E.Method417_A(0f, 0f, 20f * Mathf.Sin(16.964602f * P_2 + 0.7f)), num);
		P_1.field629_A += new Vector3(0f, 0.006f * field609_A * num * Mathf.Abs(num3), 0f);
		Method234_a(P_0, P_1, -3f * num, -8f * num, -6f * num);
	}

	public static void Method245_B(CharacterRig P_0, Type46_E P_1, float P_2, float P_3)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float num = Type46_E.Method435_A((P_3 > 0f) ? (P_2 / P_3) : 1f, 0f, 0.22f, 0.62f, 1f);
		Method238_A(P_0, P_1, 0f, 1f, 0.5f);
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method414_A(-3f * num));
		P_1.field629_A += new Vector3(0f, 0.012f * field609_A * num, 0f);
		for (int num2 = 1; num2 >= -1; num2 -= 2)
		{
			Method236_A(P_1, num2);
			Vector3 vector = P_1.Method423_A(in m, num2) + new Vector3((float)num2 * 0.27f, -0.27f, 0.2f) * field609_A;
			P_1.Method426_A(in m, num2, vector, new Vector3((float)num2 * 0.15f, -1f, -0.5f), num);
			int num3 = ((num2 > 0) ? 6 : 9);
			P_1.field628_A[num3] = Type46_E.Method411_A(Quaternion.Identity, Type46_E.Method417_A(15f, (float)num2 * 85f, 0f), num);
		}
		Method234_a(P_0, P_1, 4f * num, 0f, 9f * num);
	}

	private static float Method246_B(CharacterRig P_0, Type46_E P_1, float P_2, float P_3, float P_4 = 1f)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		float field625_E = m.field625_E;
		float num = P_0.field378_C + 0.082f * field609_A;
		float num2 = num - m.field616_D.Y;
		float num3 = Mathf.Sin(field373_A * ((float)Math.PI * 2f) / (P_0.field369_A.field350_b * 1.3f) + Type46_E.Method438_A(33, P_0.Seed) * 6f) * P_4;
		P_1.field629_A = new Vector3(0f, num2 - m.field610_A.Y, field625_E);
		P_1.Method418_A(Type44_J.Hips, -7f - P_2 + 20f * field625_E / field609_A, 0f, num3 * 0.8f);
		Method233_A(P_0, P_1, 6.5f, num3 * 1.5f, (0f - num3) * 1.6f);
		float num4 = m.field621_C * 0.985f + P_3 * field609_A + field625_E;
		P_1.Method430_A(in m, 1, new Vector3(m.field616_D.X * 1.18f, m.field623_D, num4), 0f, 9f);
		P_1.Method430_A(in m, -1, new Vector3(m.field617_d.X * 1.18f, m.field623_D, num4 - 0.02f * field609_A), 0f, 9f);
		return num;
	}

	private static void Method247_A(CharacterRig P_0, Type46_E P_1, float P_2, int P_3 = 0)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float y = P_2 + 0.088f * field609_A;
		float field625_E = m.field625_E;
		if (P_3 >= 0)
		{
			P_1.Method425_A(in m, 1, new Vector3(0.105f * field609_A, y, 0.26f * field609_A + field625_E), new Vector3(0.8f, -0.4f, -0.6f));
		}
		if (P_3 <= 0)
		{
			P_1.Method425_A(in m, -1, new Vector3(-0.105f * field609_A, y, 0.24f * field609_A + field625_E), new Vector3(-0.8f, -0.4f, -0.6f));
		}
	}

	public static void Method248_C(CharacterRig P_0, Type46_E P_1)
	{
		float num = Method246_B(P_0, P_1, 3f, P_0.field369_A.field355_E);
		Method247_A(P_0, P_1, num);
		Method237_A(P_0, P_0.field373_A, 1f - P_0.LookWeight, P_0.field369_A.field351_C, out var num2, out var num3);
		Method234_a(P_0, P_1, 2f + num2, num3);
	}

	public static void Method249_A(CharacterRig P_0, Type46_E P_1, out Vector3 P_2, out Quaternion P_3)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		P_1.Method421_a(in m, out var vector, out var quaternion);
		P_2 = vector + quaternion * new Vector3(0f, 0.165f * field609_A, 0.315f * field609_A);
		float s = (43f + 2.5f * Mathf.Sin(P_0.field373_A * 0.6f)) * ((float)Math.PI / 180f);
		float num = Mathf.Sin(s);
		float num2 = Mathf.Cos(s);
		P_3 = Type46_E.Method410_A(quaternion * new Quaternion(new Basis(new Vector3(-1f, 0f, 0f), new Vector3(0f, num, 0f - num2), new Vector3(0f, 0f - num2, 0f - num))));
	}

	public static void Method250_c(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		Method246_B(P_0, P_1, 1f, P_0.field369_A.field355_E, 0.5f);
		Method249_A(P_0, P_1, out var vector, out var _);
		P_1.Method421_a(in m, out var _, out var quaternion2);
		float num = Type46_E.Method435_A(Type46_E.Method436_D(field373_A / 7.5f + Type46_E.Method438_A(34, P_0.Seed)), 0f, 0.06f, 0.09f, 0.16f);
		Vector3 vector3 = vector + quaternion2 * new Vector3(0.118f * field609_A, -0.004f * field609_A, -0.012f * field609_A);
		Vector3 vector4 = vector + quaternion2 * new Vector3((-0.118f + 0.14f * num) * field609_A, (-0.004f + 0.1f * num) * field609_A, (-0.012f + 0.05f * num) * field609_A);
		P_1.Method425_A(in m, 1, vector3, new Vector3(0.75f, -0.8f, -0.3f));
		P_1.Method425_A(in m, -1, vector4, new Vector3(-0.75f, -0.8f, -0.3f));
		P_1.Method428_A(1, 18f, 12f);
		P_1.Method428_A(-1, 18f, 12f);
		float num2 = (Type46_E.Method436_D(field373_A / 3.1f) - 0.5f) * 7f;
		Method237_A(P_0, field373_A, (1f - P_0.LookWeight) * 0.35f, P_0.field369_A.field351_C, out var num3, out var num4);
		Method234_a(P_0, P_1, 24f + 2f * Mathf.Sin(field373_A * 0.37f) + num3, num2 * (1f - num) + num4);
	}

	public static void Method251_D(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		float num = Mathf.Max(0.4f, P_0.field377_b);
		float num2 = Method246_B(P_0, P_1, -7f, -0.02f, 1.6f);
		Method247_A(P_0, P_1, num2);
		float num3 = Type46_E.Method436_D(field373_A / 6.2f + Type46_E.Method438_A(35, P_0.Seed));
		float num4 = Type46_E.Method435_A(num3, 0.34f, 0.4f, 0.92f, 0.98f);
		float num5 = 0.5f + 0.5f * Mathf.Sin(field373_A * ((float)Math.PI * 2f) * (3.6f + 1.6f * num));
		P_1.Method430_A(in m, -1, new Vector3(z: m.field621_C * 0.985f - 0.04f * field609_A + m.field625_E, x: m.field617_d.X * 1.18f, y: m.field623_D + 0.03f * field609_A * num5 * num4), 20f * num5 * num4, 9f);
		float num6 = Type46_E.Method435_A(num3, 0.02f, 0.09f, 0.24f, 0.32f);
		float num7 = 4f;
		float num8 = 0f;
		if (num6 > 0.001f)
		{
			P_1.Method421_a(in m, out var vector, out var quaternion);
			P_1.Method426_A(in m, 1, vector + quaternion * new Vector3(0.04f * field609_A, 0.22f * field609_A, 0.27f * field609_A), new Vector3(1f, -0.4f, -0.2f), num6);
			P_1.field628_A[6] = Type46_E.Method411_A(P_1.field628_A[6], Type46_E.Method417_A(-20f, -60f, 0f), num6);
			num7 = Mathf.Lerp(num7, 26f, num6);
			num8 = 14f * num6;
		}
		float num9 = Type46_E.Method435_A(num3, 0.42f, 0.5f, 0.72f, 0.8f) * (1f - P_0.LookWeight);
		float num10 = ((Type46_E.Method438_A(Mathf.FloorToInt(field373_A / 6.2f), P_0.Seed + 36) < 0.5f) ? (-1f) : 1f);
		Method234_a(P_0, P_1, num7 - 3f * num9, num8 + num10 * 46f * num9);
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method415_a(num10 * 8f * num9));
	}

	public static void Method252_d(CharacterRig P_0, Type46_E P_1)
	{
		float field609_A = P_0.field368_A.field609_A;
		float field373_A = P_0.field373_A;
		int seed = P_0.Seed;
		float field379_c = P_0.field379_c;
		float num = Type46_E.Method435_A(Type46_E.Method436_D(field373_A / 12f + Type46_E.Method438_A(37, seed)), 0.78f, 0.84f, 0.93f, 0.99f);
		float num2 = Mathf.Lerp(17f, 5f, num);
		P_1.field629_A = new Vector3(0f, -0.014f * field609_A, -0.035f * field609_A * (1f - num));
		P_1.Method418_A(Type44_J.Hips, 5f * (1f - num));
		Method233_A(P_0, P_1, num2);
		Method235_A(P_0, P_1, 1.3f, 10f);
		Method254_b(P_0, P_1, field379_c, 0.36f, num);
	}

	public static void Method253_E(CharacterRig P_0, Type46_E P_1)
	{
		float num = Type46_E.Method435_A(Type46_E.Method436_D(P_0.field373_A / 12f + Type46_E.Method438_A(37, P_0.Seed)), 0.78f, 0.84f, 0.93f, 0.99f);
		Method246_B(P_0, P_1, Mathf.Lerp(-13f, -5f, num), 0.02f, 0.35f);
		Method233_A(P_0, P_1, Mathf.Lerp(15f, 4f, num));
		Method254_b(P_0, P_1, P_0.field379_c, 0.4f, num);
	}

	private static void Method254_b(CharacterRig P_0, Type46_E P_1, float P_2, float P_3, float P_4)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		int seed = P_0.Seed;
		float num = Type46_E.Method434_a(-0.25f, 0.25f, Type46_E.Method439_A(field373_A * 0.45f, seed + 3));
		float num2 = Type46_E.Method435_A(Type46_E.Method436_D(field373_A / 9.5f + Type46_E.Method438_A(38, seed)), 0f, 0.07f, 0.1f, 0.18f) * (1f - P_4);
		Vector3 vector = new Vector3((-0.095f + 0.013f * Mathf.Sin(field373_A * 7.3f) * num) * field609_A, P_2 + (0.08f + 0.01f * Mathf.Sin(field373_A * 9.1f + 1f) * num) * field609_A, (P_3 + 0.012f * Mathf.Cos(field373_A * 6.1f) * num) * field609_A);
		Vector3 vector2 = new Vector3((0.115f + 0.008f * Type46_E.Method439_A(field373_A * 0.8f, seed + 5)) * field609_A, P_2 + 0.07f * field609_A, (P_3 - 0.01f + 0.008f * Type46_E.Method439_A(field373_A * 0.7f, seed + 6)) * field609_A);
		vector = vector.Lerp(new Vector3(-0.41f * field609_A, P_2 + 0.11f * field609_A, (P_3 - 0.06f) * field609_A), num2);
		if (P_4 > 0f)
		{
			vector = vector.Lerp(new Vector3(-0.15f * field609_A, P_2 + 0.07f * field609_A, (P_3 - 0.09f) * field609_A), P_4);
			vector2 = vector2.Lerp(new Vector3(0.15f * field609_A, P_2 + 0.07f * field609_A, (P_3 - 0.09f) * field609_A), P_4);
		}
		P_1.Method425_A(in m, 1, vector2, new Vector3(0.9f, -0.5f, -0.5f));
		P_1.Method425_A(in m, -1, vector, new Vector3(-0.9f, -0.5f, -0.5f));
		P_1.Method428_A(-1, 12f, 26f * Mathf.Sin(field373_A * 11f) * num * (1f - num2) * (1f - P_4));
		P_1.Method428_A(1, 10f);
		float num3 = -17f * num2;
		Method234_a(P_0, P_1, Mathf.Lerp(30f, 4f, P_4) + 1.5f * Mathf.Sin(field373_A * 0.8f), num3 + 2f * Type46_E.Method439_A(field373_A * 0.3f, seed + 9));
	}

	public static void Method255_e(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		float num = field373_A / 5.2f + Type46_E.Method438_A(39, P_0.Seed);
		int num2 = Mathf.FloorToInt(num);
		float num3 = num - (float)num2;
		int num4 = (int)(Type46_E.Method438_A(num2, P_0.Seed + 44) * 3f) % 3;
		float a = num4 switch
		{
			1 => 0.72f, 
			0 => 1.22f, 
			_ => 1.62f, 
		};
		float num5 = Type46_E.Method435_A(num3, 0.04f, 0.24f, 0.5f, 0.68f);
		float num6 = ((num4 == 1) ? num5 : 0f);
		float num7 = ((num4 == 2) ? num5 : 0f);
		float num8 = Method238_A(P_0, P_1, 1f, 1f, 0.5f * (1f - num5));
		P_1.field629_A += new Vector3(0f, (-0.17f * num6 + 0.035f * num7) * field609_A, (-0.05f * num6 + 0.03f * num5) * field609_A);
		P_1.Method419_A(Type44_J.Hips, Type46_E.Method414_A(8f * num6));
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method414_A(16f * num6 - 5f * num7 + 3f * num5));
		Method235_A(P_0, P_1, 1.2f, 9f, 20f * num7, 20f * num7, 0.05f * field609_A * num7, 0.05f * field609_A * num7);
		Vector3 vector = P_1.Method423_A(in m, 1);
		P_1.Method425_A(in m, 1, vector + new Vector3(-0.07f, -0.33f + 0.01f * Mathf.Sin(field373_A * 1.7f), 0.22f) * field609_A, new Vector3(0.8f, -0.5f, -0.5f));
		P_1.Method428_A(1, 10f, 40f);
		Vector3 vector2 = P_1.Method423_A(in m, -1);
		Vector3 vector3 = vector2 + new Vector3(-0.04f, -0.5f, 0.08f) * field609_A;
		float num9 = Type46_E.Method435_A(num3, 0.24f, 0.28f, 0.46f, 0.5f);
		Vector3 to = new Vector3((-0.1f + 0.03f * Mathf.Sin(field373_A * 4.3f) * num9) * field609_A, Mathf.Min(a, vector2.Y + 0.42f * field609_A) + 0.015f * field609_A * Mathf.Sin(field373_A * 5.1f) * num9, (0.5f + 0.02f * num9) * field609_A);
		P_1.Method425_A(in m, -1, vector3.Lerp(to, num5), new Vector3(-0.7f, -0.8f, -0.3f));
		P_1.Method428_A(-1, 12f * num5);
		float num10 = Type46_E.Method435_A(num3, 0.72f, 0.8f, 0.94f, 1f);
		float num11 = num4 switch
		{
			1 => 24f, 
			2 => -22f, 
			_ => 4f, 
		} * num5 + 24f * num10;
		Method234_a(P_0, P_1, num11, -9f * num5 + 14f * num10, num8);
	}

	public static void Method256_F(CharacterRig P_0, Type46_E P_1)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field373_A = P_0.field373_A;
		float field379_c = P_0.field379_c;
		float num = Type46_E.Method436_D(field373_A / 4.8f + Type46_E.Method438_A(45, P_0.Seed));
		float num2 = Type46_E.Method435_A(num, 0.56f, 0.66f, 0.84f, 0.96f);
		float num3 = 1f - Type46_E.Method434_a(0.5f, 0.58f, num) + Type46_E.Method434_a(0.94f, 1f, num);
		Method238_A(P_0, P_1, 6f, 1.2f, 0.35f, 1.15f);
		Vector3 vector = (P_0.field380_B ? P_0.field381_A : new Vector3(0f, field379_c + 0.1f * field609_A, 0.46f * field609_A));
		float num4 = 0.016f * field609_A * Mathf.Max(0f, Mathf.Sin(field373_A * 19f)) * num3;
		float num5 = 0.016f * field609_A * Mathf.Max(0f, Mathf.Sin(field373_A * 16f + 2.1f)) * num3;
		Vector3 vector2 = P_1.Method423_A(in m, -1);
		Vector3 vector3 = P_1.Method423_A(in m, 1);
		Vector3 vector4 = Method260_A(in m, vector2, vector + new Vector3(-0.07f * field609_A, 0.03f * field609_A + num4, -0.04f * field609_A));
		Vector3 vector5 = Method260_A(in m, vector3, vector + new Vector3(0.09f * field609_A, 0.03f * field609_A + num5, -0.02f * field609_A));
		Vector3 to = new Vector3(-0.05f * field609_A, field379_c + 0.16f * field609_A, 0.6f * field609_A);
		Vector3 to2 = new Vector3(0.14f * field609_A, field379_c + 0.045f * field609_A, 0.34f * field609_A);
		vector4 = vector4.Lerp(to, num2);
		vector5 = vector5.Lerp(to2, num2);
		P_1.Method425_A(in m, 1, vector5, new Vector3(0.9f, -0.5f, -0.5f));
		P_1.Method425_A(in m, -1, vector4, new Vector3(-0.9f, -0.5f, -0.5f));
		P_1.Method428_A(-1, 8f, 70f * num2);
		float num6 = Mathf.RadToDeg(Mathf.Atan2(vector.X, Mathf.Max(0.1f, vector.Z)));
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method415_a(num6 * 0.35f * (1f - num2)));
		Method234_a(P_0, P_1, Mathf.Lerp(20f, 3f, num2), num6 * 0.55f * (1f - num2));
		P_1.Method419_A(Type44_J.Head, Type46_E.Method414_A(7f * Type46_E.Method435_A(num, 0.7f, 0.76f, 0.78f, 0.86f)));
	}

	public static void Method257_A(float P_0, out float P_1, out float P_2, out float P_3)
	{
		P_1 = Type46_E.Method435_A(P_0, 0.11f, 0.16f, 0.36f, 0.4f);
		P_2 = Type46_E.Method435_A(P_0, 0.5f, 0.59f, 0.76f, 0.84f);
		P_3 = Type46_E.Method435_A(P_0, 0.03f, 0.1f, 0.87f, 0.95f);
	}

	public static void Method258_b(CharacterRig P_0, Type46_E P_1, float P_2, float P_3)
	{
		Type26_A type26_A = default(Type26_A);
		type26_A.field360_A = P_1;
		Type45_d m = P_0.field368_A;
		type26_A.field362_A = m.field609_A;
		float num = ((P_3 > 0f) ? Type46_E.Method431_b(P_2 / P_3) : 1f);
		Method257_A(num, out var _, out var num3, out var _);
		float num5 = Type46_E.Method435_A(num, 0f, 0.13f, 0.85f, 1f);
		float num6 = Type46_E.Method434_a(0.38f, 0.52f, num);
		float num7 = num5 * (1f - num6);
		float num8 = Mathf.Sin(P_2 * ((float)Math.PI * 2f) * 2.1f) * num3;
		float num9 = Type46_E.Method435_A(num, 0.84f, 0.89f, 0.92f, 1f);
		Vector3 vector = (P_0.field382_b ? P_0.field383_a : new Vector3(-0.05f * type26_A.field362_A, 0.78f, 0.4f * type26_A.field362_A));
		type26_A.field365_a = Mathf.RadToDeg(Mathf.Atan2(vector.X, Mathf.Max(0.05f, vector.Z)));
		Vector3 vector2 = vector + new Vector3(0f, -0.165f * type26_A.field362_A, -0.01f * type26_A.field362_A);
		float num10 = Method238_A(P_0, type26_A.field360_A, 1f, 1f, 0.4f * (1f - num5));
		type26_A.field361_A = type26_A.field360_A.field629_A;
		type26_A.field363_A = type26_A.field360_A.field628_A[0];
		type26_A.field364_a = type26_A.field360_A.field628_A[1];
		float num11 = 0f;
		for (int i = 0; i <= 14; i++)
		{
			num11 = (float)i / 10f;
			Method264_A(num11, 1f, ref type26_A);
			if (type26_A.field360_A.Method423_A(in m, -1).DistanceTo(vector2) <= m.Arm * 0.9f)
			{
				break;
			}
		}
		Method264_A(num11 * num7, num7, ref type26_A);
		type26_A.field360_A.Method419_A(Type44_J.Spine, Type46_E.Method414_A(-5f * num3 + 2f * num9));
		Method235_A(P_0, type26_A.field360_A, 1.15f, 8f);
		float num12 = 13f * num7 - 19f * num3 - 2.5f * num8 + 7f * num9;
		Method234_a(P_0, type26_A.field360_A, num12, type26_A.field365_a * 0.4f * num7, num10 * (1f - num5));
		type26_A.field360_A.Method422_B(in m, out var vector3, out var quaternion);
		Method236_A(type26_A.field360_A, 1, num10 * 1.5f, num10);
		Method236_A(type26_A.field360_A, -1, (0f - num10) * 1.5f, 0f - num10);
		Vector3 vector4 = type26_A.field360_A.Method423_A(in m, -1);
		Vector3 vector5 = Method260_A(in m, vector4, vector2);
		Vector3 to = vector3 + quaternion * new Vector3(-0.025f * type26_A.field362_A, -0.045f * type26_A.field362_A, 0.185f * type26_A.field362_A) + new Vector3(0f, 0.012f * type26_A.field362_A * num8, 0f);
		Vector3 vector6 = vector5.Lerp(to, num6);
		vector6.Y += 0.03f * type26_A.field362_A * Mathf.Sin((float)Math.PI * num6);
		type26_A.field360_A.Method426_A(in m, -1, vector6, new Vector3(-0.85f, -0.55f, -0.2f).Lerp(new Vector3(-0.42f, -1f, -0.12f), num6), num5);
		type26_A.field360_A.field628_A[9] = Type46_E.Method411_A(Quaternion.Identity, Type46_E.Method417_A(-8f - 22f * num3, 0f, 0f), num5);
	}

	public static float Method259_A(float P_0)
	{
		Method257_A(P_0, out var _, out var num2, out var _);
		return 58f * num2;
	}

	private static Vector3 Method260_A(in Type45_d m, Vector3 P_1, Vector3 P_2)
	{
		Vector3 vector = P_2 - P_1;
		float num = m.Arm * 0.94f;
		float num2 = vector.Length();
		if (!(num2 > num))
		{
			return P_2;
		}
		return P_1 + vector * (num / num2);
	}

	public static void Method261_C(CharacterRig P_0, Type46_E P_1, float P_2, float P_3)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float num = ((P_3 > 0f) ? Type46_E.Method431_b(P_2 / P_3) : 1f);
		float field353_D = P_0.field369_A.field353_D;
		float num2 = 0.075f * Type46_E.Method435_A(num, 0f, 0.14f, 0.16f, 0.26f) + 0.065f * Type46_E.Method435_A(num, 0.5f, 0.58f, 0.6f, 0.76f);
		float num3 = Type46_E.Method431_b((num - 0.2f) / 0.34f);
		float num4 = 4f * num3 * (1f - num3) * 0.115f * field353_D;
		float num5 = Type46_E.Method431_b((num - 0.7f) / 0.2f);
		float num6 = 4f * num5 * (1f - num5) * 0.03f * field353_D;
		float num7 = num4 + num6;
		float num8 = Mathf.Max(0f, num7 - 0.03f) * field609_A;
		float num9 = Type46_E.Method435_A(num, 0.04f, 0.24f, 0.66f, 0.96f);
		P_1.field629_A = new Vector3(0f, (num7 - num2) * field609_A, 0f);
		P_1.Method418_A(Type44_J.Hips, 6f * num2 / 0.075f * (1f - num3));
		Method233_A(P_0, P_1, 10f * num2 / 0.075f - 7f * num9);
		float num10 = ((num7 > 0.03f) ? 24f : 0f);
		Method235_A(P_0, P_1, 1.1f, 9f, num10, num10, num8, num8);
		bool flag = P_0.Seed % 3 != 0;
		for (int num11 = 1; num11 >= -1; num11 -= 2)
		{
			Method236_A(P_1, num11);
			Vector3 vector = P_1.Method423_A(in m, num11);
			Vector3 vector2 = ((flag || num11 < 0) ? (vector + new Vector3((float)num11 * 0.13f, 0.4f + 0.05f * Mathf.Sin(P_2 * 17f) * num9, 0.1f) * field609_A) : (vector + new Vector3((float)num11 * 0.06f, -0.1f, 0.24f) * field609_A));
			P_1.Method426_A(in m, num11, vector2, new Vector3((float)num11 * 0.7f, -0.8f, -0.25f), num9);
		}
		Method234_a(P_0, P_1, -14f * num9, 0f);
	}

	public static void Method262_c(CharacterRig P_0, Type46_E P_1, float P_2, float P_3)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float num = ((P_3 > 0f) ? Type46_E.Method431_b(P_2 / P_3) : 1f);
		float num2 = Type46_E.Method435_A(num, 0f, 0.14f, 0.17f, 0.24f);
		float num3 = Type46_E.Method435_A(num, 0.2f, 0.27f, 0.36f, 0.5f);
		float num4 = Type46_E.Method435_A(num, 0.44f, 0.56f, 0.84f, 1f);
		float num5 = Type46_E.Method435_A(num, 0.02f, 0.18f, 0.22f, 0.27f);
		float num6 = Type46_E.Method435_A(num, 0.25f, 0.29f, 0.31f, 0.44f);
		Method238_A(P_0, P_1, 2f, 1f, 0.3f, 1.1f);
		P_1.field629_A += new Vector3(0.02f * field609_A * num5, -0.035f * field609_A * num6, 0f);
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method414_A(-6f * num2 + 13f * num3 + 5f * num4));
		P_1.Method430_A(in m, -1, new Vector3(m.field617_d.X * 1.2f, m.field623_D + 0.11f * field609_A * num5, 0.06f * field609_A * num5), -6f * num5, 10f);
		for (int num7 = 1; num7 >= -1; num7 -= 2)
		{
			Method236_A(P_1, num7);
			Vector3 vector = P_1.Method423_A(in m, num7);
			Vector3 vector2 = vector + new Vector3((float)num7 * 0.25f, 0.27f, 0.13f) * field609_A;
			Vector3 to = vector + new Vector3((float)num7 * 0.24f, -0.42f, 0.16f) * field609_A;
			Vector3 to2 = vector + new Vector3((float)(-num7) * 0.03f, -0.405f, 0.03f) * field609_A;
			float num8 = Mathf.Max(num2, Mathf.Max(num3, num4));
			Vector3 vector3 = vector2;
			if (num3 >= num2)
			{
				vector3 = vector2.Lerp(to, Type46_E.Method431_b(num3));
			}
			if (num4 > 0f)
			{
				vector3 = vector3.Lerp(to2, Type46_E.Method431_b(num4));
			}
			Vector3 vector4 = new Vector3((float)num7 * 0.85f, -0.5f, -0.2f).Lerp(new Vector3((float)num7 * 1f, -0.05f, -0.5f), Type46_E.Method431_b(num4));
			P_1.Method426_A(in m, num7, vector3, vector4, Type46_E.Method431_b(num8));
			int num9 = ((num7 > 0) ? 6 : 9);
			P_1.field628_A[num9] = Type46_E.Method411_A(P_1.field628_A[num9], Type46_E.Method417_A(-18f, (float)num7 * -40f, 0f), Type46_E.Method431_b(num4));
		}
		float num10 = Mathf.Sin(19.477875f * P_2) * 21f * Type46_E.Method435_A(num, 0.46f, 0.54f, 0.8f, 0.92f);
		Method234_a(P_0, P_1, -8f * num2 + 9f * num3 + 5f * num4, num10);
	}

	public static void Method263_a(CharacterRig P_0, Type46_E P_1, out Vector3 P_2, out Quaternion P_3)
	{
		Type45_d m = P_0.field368_A;
		float field609_A = m.field609_A;
		float field384_D = P_0.field384_D;
		float field385_d = P_0.field385_d;
		float field386_E = P_0.field386_E;
		float num = Type46_E.Method431_b(field384_D * field385_d * field386_E / 0.07f);
		P_1.Method419_A(Type44_J.Spine, Type46_E.Method414_A(0f - (1.5f + 6f * num)));
		P_1.Method421_a(in m, out var vector, out var quaternion);
		float num2 = Mathf.Lerp(0.06f, -0.12f, Type46_E.Method431_b((field385_d - 0.1f) / 0.35f)) * field609_A;
		if (P_0.ShotActive && P_0.Shot == Anim.Cheer)
		{
			num2 += 0.17f * field609_A * Type46_E.Method435_A(P_0.ShotU, 0.16f, 0.36f, 0.5f, 0.78f) * (1f - 0.65f * num);
		}
		float z = 0.118f * field609_A + field386_E * 0.5f + 0.02f;
		float num3 = Mathf.Clamp(P_0.field375_B / (1.25f * field609_A), 0f, 1.4f) * P_0.MoveBlend;
		float y = -0.007f * field609_A * num3 * Mathf.Cos((float)Math.PI * 4f * (P_0.field374_a - 0.09f));
		Vector3 vector2 = quaternion * Vector3.Back;
		float angle = Mathf.Atan2(vector2.X, vector2.Z);
		P_3 = Type46_E.Method410_A(new Quaternion(Vector3.Up, angle) * new Quaternion(Vector3.Right, -(float)Math.PI / 60f));
		P_2 = vector + quaternion * new Vector3(0f, num2, 0f) + P_3 * new Vector3(0f, y, z);
		float num4 = field384_D * 0.5f + 0.012f * field609_A;
		float y2 = Mathf.Min(field385_d * 0.32f, 0.12f);
		Vector3 vector3 = P_2 + P_3 * new Vector3(num4, y2, 0f);
		Vector3 vector4 = P_2 + P_3 * new Vector3(0f - num4, y2, 0f);
		float num5 = Mathf.Lerp(0.42f, 0.8f, Type46_E.Method431_b((field384_D - 0.18f) / 0.32f));
		P_1.Method425_A(in m, 1, vector3, new Vector3(num5, -0.62f, -0.62f));
		P_1.Method425_A(in m, -1, vector4, new Vector3(0f - num5, -0.62f, -0.62f));
		P_1.Method428_A(1, 14f);
		P_1.Method428_A(-1, 14f);
	}

	[CompilerGenerated]
	private static void Method264_A(float P_0, float P_1, ref Type26_A P_2)
	{
		float num = Mathf.Min(P_0, 1f);
		float num2 = Mathf.Max(0f, P_0 - 1f);
		P_2.field360_A.field629_A = P_2.field361_A + new Vector3(0f, -0.23f * P_2.field362_A * num, (-0.13f * num + 0.34f * num2) * P_2.field362_A);
		P_2.field360_A.field628_A[0] = P_2.field363_A * Type46_E.Method414_A(9f * num);
		P_2.field360_A.field628_A[1] = P_2.field364_a * Type46_E.Method417_A(30f * P_0, P_2.field365_a * 0.45f * P_1, 0f);
	}
}
