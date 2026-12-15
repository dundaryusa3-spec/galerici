using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_b;
using ServisJaya;

namespace Recovered_c;

public class Type1522_W : Control
{
	public class Type1523_A : MethodName
	{
		public static readonly StringName field14402_A = "_Ready";

		public static readonly StringName field14403_a = "SetPage";

		public static readonly StringName field14404_B = "_Process";

		public static readonly StringName field14405_b = "_Draw";

		public static readonly StringName field14406_C = "Caption";

		public static readonly StringName field14407_c = "Disc";

		public static readonly StringName field14408_D = "Bar";

		public static readonly StringName field14409_d = "Oct";

		public static readonly StringName field14410_E = "KeyOct";

		public static readonly StringName field14411_e = "ArrowLine";

		public static readonly StringName field14412_F = "PageCustomer";

		public static readonly StringName field14413_f = "PageQueue";

		public static readonly StringName field14414_G = "PageMinigame";

		public static readonly StringName field14415_g = "PageParts";

		public static readonly StringName field14416_H = "PageReputation";

		public static readonly StringName field14417_h = "PageLoft";

		public static readonly StringName field14418_I = "PageControls";

		public static readonly StringName field14419_i = "Fingertip";

		public static readonly StringName field14420_J = "PageTouch";
	}

	public class Type1524_a : PropertyName
	{
		public static readonly StringName field14421_A = "_page";

		public static readonly StringName field14422_a = "_time";

		public static readonly StringName field14423_B = "_pageTime";

		public static readonly StringName field14424_b = "_pop";

		public static readonly StringName field14425_C = "_cap";
	}

	public class Type1525_B : SignalName
	{
	}

	public const float field14391_A = 520f;

	public const float field14392_a = 476f;

	private const float field14393_B = 18f;

	private int field14394_A;

	private float field14395_b;

	private float field14396_C;

	private float field14397_c = 1f;

	private static readonly Color field14398_A = new Color("#2E394C");

	private static readonly Color field14399_a = new Color("#222B3A");

	private static readonly Color field14400_B = new Color("#52637F");

	private Font field14401_A;

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(520f, 476f);
		base.MouseFilter = MouseFilterEnum.Ignore;
		field14401_A = Type1565_X.Method14827_A(Type1419_p.FontBold, 2);
	}

	public void Method14586_A(int P_0, bool P_1)
	{
		field14394_A = P_0;
		field14396_C = 0f;
		field14397_c = (P_1 ? 0f : 1f);
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		field14395_b += (float)P_0;
		field14396_C += (float)P_0;
		field14397_c = Mathf.MoveToward(field14397_c, 1f, (float)P_0 * 4.5f);
		QueueRedraw();
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(0f, 0f, 520f, 476f);
		Type1565_X.Method14832_A(this, new Rect2(0f, 7f, 520f, 476f), 20f, new Color(0f, 0f, 0f, 0.2f));
		Type1565_X.Method14832_A(this, rect, 20f, Type1419_p.field13953_J);
		Type1565_X.Method14832_A(this, rect.Grow(-4f), 17f, field14398_A);
		float num = Type1078_Z.Method10154_a(field14397_c);
		float num2 = 0.94f + 0.06f * num;
		DrawSetTransform(new Vector2(520f, 476f) * 0.5f * (1f - num2) + new Vector2(0f, 18f * num2), 0f, new Vector2(num2, num2));
		switch (field14394_A)
		{
		case 0:
			Method14595_A();
			break;
		case 1:
			Method14596_a();
			break;
		case 2:
			Method14597_B();
			break;
		case 3:
			Method14598_b();
			break;
		case 4:
			Method14599_C();
			break;
		case 5:
			Method14600_c();
			break;
		default:
			Method14601_D();
			break;
		}
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
		DrawSetTransform(new Vector2(260f, 1f), Mathf.DegToRad(-2.2f), Vector2.One);
		DrawRect(new Rect2(-72f, -17f, 144f, 32f), Type1419_p.field13942_d);
		DrawRect(new Rect2(-72f, -17f, 7f, 32f), new Color(1f, 1f, 1f, 0.16f));
		DrawRect(new Rect2(65f, -17f, 7f, 32f), new Color(0f, 0f, 0f, 0.06f));
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	private void Method14589_A(string P_0, Vector2 P_1, int P_2 = 18, float P_3 = 0.9f)
	{
		Type1565_X.Method14838_a(this, field14401_A, P_0, P_1, P_2, new Color(Type1419_p.field13956_k, P_3));
	}

	private void Method14590_A(Vector2 P_0, float P_1, Texture2D P_2, bool P_3, string P_4 = null)
	{
		DrawCircle(P_0 + new Vector2(0f, 5f), P_1 + 1f, new Color(0f, 0f, 0f, 0.28f), filled: true, -1f, antialiased: true);
		DrawCircle(P_0, P_1, P_3 ? Type1419_p.field13943_E : Type1419_p.field13952_i, filled: true, -1f, antialiased: true);
		DrawCircle(P_0, P_1 - 5f, field14400_B, filled: true, -1f, antialiased: true);
		DrawCircle(P_0 + new Vector2((0f - P_1) * 0.1f, (0f - P_1) * 0.14f), P_1 * 0.66f, new Color(1f, 1f, 1f, 0.1f), filled: true, -1f, antialiased: true);
		DrawArc(P_0, P_1 - 10f, 3.2986722f, 5.340708f, 20, new Color(1f, 1f, 1f, 0.12f), 4f, antialiased: true);
		Type1565_X.Method14836_a(this, P_2, P_0, P_1 * 1.36f);
		if (!string.IsNullOrEmpty(P_4))
		{
			Vector2 vector = P_0 + new Vector2((0f - P_1) * 0.72f, (0f - P_1) * 0.72f);
			DrawCircle(vector, 17f, Type1419_p.field13953_J, filled: true, -1f, antialiased: true);
			DrawCircle(vector, 14f, Type1419_p.field13943_E, filled: true, -1f, antialiased: true);
			Type1565_X.Method14838_a(this, Type1419_p.FontBold, P_4, vector, 19, Type1419_p.field13939_C);
		}
	}

	private void Method14591_A(Rect2 P_0, float P_1, Color P_2)
	{
		Type1565_X.Method14832_A(this, P_0, P_0.Size.Y * 0.5f, Type1419_p.field13953_J);
		Rect2 rect = P_0.Grow(-3f);
		float num = rect.Size.X * Mathf.Clamp(P_1, 0f, 1f);
		if (num > rect.Size.Y)
		{
			Type1565_X.Method14832_A(this, new Rect2(rect.Position, new Vector2(num, rect.Size.Y)), rect.Size.Y * 0.5f, P_2);
		}
	}

	private static Vector2[] Method14592_A(Vector2 P_0, float P_1)
	{
		Vector2[] array = new Vector2[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = P_0 + Type1565_X.Method14828_A((float)Math.PI * 2f * ((float)i + 0.5f) / 8f) * P_1;
		}
		return array;
	}

	private void Method14593_A(Vector2 P_0, float P_1, string P_2, int P_3)
	{
		Color color = P_3 switch
		{
			2 => Type1419_p.field13945_F, 
			1 => Type1419_p.field13943_E, 
			_ => new Color("#3F4C61"), 
		};
		Color color2 = ((P_3 == 0) ? new Color("#1B222E") : color.Darkened(0.35f));
		float num = P_1 * ((P_3 == 1) ? 1.08f : 1f);
		DrawColoredPolygon(Method14592_A(P_0 + new Vector2(0f, 5f), num), new Color(0f, 0f, 0f, 0.3f));
		Type1565_X.Method14830_A(this, Method14592_A(P_0, num), color2);
		Type1565_X.Method14830_A(this, Method14592_A(P_0 + new Vector2(0f, -2f), num - 6f), color);
		Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, P_2, P_0 + new Vector2(0f, -3f), (int)(num * 1f), (P_3 == 1) ? Type1419_p.field13939_C : Type1419_p.field13956_k);
	}

	private void Method14594_A(Vector2 P_0, Vector2 P_1, Color P_2, float P_3 = 4f)
	{
		Vector2 vector = (P_1 - P_0).Normalized();
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		DrawLine(P_0, P_1 - vector * 8f, P_2, P_3, antialiased: true);
		DrawColoredPolygon(new Vector2[3]
		{
			P_1,
			P_1 - vector * 12f + vector2 * 7f,
			P_1 - vector * 12f - vector2 * 7f
		}, P_2);
	}

	private void Method14595_A()
	{
		Type1472_V.Method14352_A(this, Type1472_V.Kind.Person, new Rect2(46f, 56f, 128f, 128f), Type1419_p.field13956_k);
		string text = "Pak Slamet";
		try
		{
			Type1096_F type1096_F = Type1082_a.Method10209_D("kakek");
			object obj;
			if (type1096_F == null)
			{
				obj = null;
			}
			else
			{
				string[] names = type1096_F.Names;
				obj = ((names != null) ? names[0] : null);
			}
			if (obj == null)
			{
				obj = text;
			}
			text = (string)obj;
		}
		catch
		{
		}
		Method14589_A(text, new Vector2(110f, 206f), 20);
		Type1472_V.Method14352_A(this, Type1472_V.Kind.Clock, new Rect2(44f, 222f, 18f, 18f), new Color(Type1419_p.field13956_k, 0.85f));
		float num = 0.9f - 0.55f * (field14395_b * 0.12f % 1f);
		Method14591_A(new Rect2(70f, 223f, 108f, 16f), num, Type1419_p.Method14094_A(num));
		Rect2 rect = new Rect2(204f, 38f, 286f, 160f);
		Type1565_X.Method14832_A(this, new Rect2(rect.Position + new Vector2(0f, 5f), rect.Size), 22f, new Color(0f, 0f, 0f, 0.25f));
		Type1565_X.Method14830_A(this, new Vector2[3]
		{
			new Vector2(206f, 108f),
			new Vector2(180f, 132f),
			new Vector2(206f, 142f)
		}, Type1419_p.field13936_a);
		Type1565_X.Method14832_A(this, rect, 22f, Type1419_p.field13936_a);
		float num2 = Mathf.Sin(field14395_b * 2.2f) * 2.5f;
		Type1565_X.Method14834_A(this, Type1565_X.Method14829_A("dev_radio_wood"), new Vector2(274f, 118f + num2), 132f);
		string[] array = Type870_c.Method6855_b("\"Suaranya\nhilang,\nMas...\"").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			Type1565_X.Method14837_A(this, Type1419_p.FontBold, array[i], new Vector2(346f, 92 + i * 27), 22, Type1419_p.field13939_C);
		}
		long num3 = 50000L;
		try
		{
			Type1089_C type1089_C = Type1082_a.Method10204_a("radio");
			Type1090_c type1090_c = Type1082_a.Method10205_B("radio_suara");
			if (type1089_C != null && type1090_c != null)
			{
				num3 = Type1218_G.Method12194_A(type1089_C, type1090_c);
			}
		}
		catch
		{
		}
		Type1472_V.Kind[] array2 = new Type1472_V.Kind[3]
		{
			Type1472_V.Kind.FaceHappy,
			Type1472_V.Kind.FaceMeh,
			Type1472_V.Kind.FaceAngry
		};
		for (int j = 0; j < 3; j++)
		{
			bool flag = j == 1;
			float num4 = (flag ? (-8f + Mathf.Sin(field14395_b * 2.6f) * 2.5f) : 0f);
			Rect2 rect2 = new Rect2(28 + j * 158, 262f + num4, 148f, 150f);
			Type1565_X.Method14832_A(this, new Rect2(rect2.Position + new Vector2(0f, 6f - num4 * 0.5f), rect2.Size), 14f, new Color(0f, 0f, 0f, 0.28f));
			Type1565_X.Method14832_A(this, rect2, 14f, flag ? Type1419_p.field13944_e : Type1419_p.field13938_b);
			Type1565_X.Method14832_A(this, new Rect2(rect2.Position, rect2.Size - new Vector2(0f, 6f)), 14f, flag ? Type1419_p.field13943_E : Type1419_p.field13936_a);
			Vector2 center = rect2.GetCenter();
			Type1472_V.Method14352_A(this, array2[j], new Rect2(center.X - 23f, rect2.Position.Y + 14f, 46f, 46f), Type1419_p.field13939_C);
			Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, Type870_c.Method6855_b(Type1207_C.Method11549_A((PriceTier)j)).ToUpperInvariant(), new Vector2(center.X, rect2.Position.Y + 84f), 28, Type1419_p.field13939_C);
			Type1565_X.Method14838_a(this, Type1419_p.FontBold, Type1077_y.Method10139_A(Type1218_G.Method12195_A(num3, (PriceTier)j)), new Vector2(center.X, rect2.Position.Y + 116f), 21, Type1419_p.field13940_c);
			if (flag)
			{
				Vector2 vector = new Vector2(rect2.End.X - 8f, rect2.Position.Y + 6f);
				DrawCircle(vector, 17f, Type1419_p.field13953_J, filled: true, -1f, antialiased: true);
				DrawCircle(vector, 14f, Type1419_p.field13945_F, filled: true, -1f, antialiased: true);
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(vector - new Vector2(8f, 8f), new Vector2(16f, 16f)), Type1419_p.field13955_K);
			}
		}
	}

	private void Method14596_a()
	{
		Color color = new Color("#8F5E39");
		Color color2 = new Color("#5E3B22");
		DrawRect(new Rect2(26f, 44f, 10f, 272f), color2);
		DrawRect(new Rect2(262f, 44f, 10f, 272f), color2);
		DrawRect(new Rect2(22f, 40f, 254f, 12f), color);
		DrawRect(new Rect2(22f, 166f, 254f, 12f), color);
		DrawRect(new Rect2(22f, 304f, 254f, 12f), color);
		DrawRect(new Rect2(22f, 176f, 254f, 4f), new Color(0f, 0f, 0f, 0.18f));
		DrawRect(new Rect2(22f, 314f, 254f, 4f), new Color(0f, 0f, 0f, 0.18f));
		Type1565_X.Method14834_A(this, Type1565_X.Method14829_A("dev_tv_crt_grey"), new Vector2(92f, 110f), 116f);
		Type1565_X.Method14834_A(this, Type1565_X.Method14829_A("dev_fan"), new Vector2(206f, 106f), 116f);
		Type1565_X.Method14834_A(this, Type1565_X.Method14829_A("dev_radio_wood"), new Vector2(92f, 250f), 112f);
		Type1565_X.Method14834_A(this, Type1565_X.Method14829_A("dev_boombox"), new Vector2(206f, 250f), 116f);
		Type1565_X.Method14840_A(this, new Vector2(122f, 146f), "#058", 16, Type1419_p.field13936_a, Type1419_p.field13939_C);
		Type1565_X.Method14840_A(this, new Vector2(238f, 146f), "#059", 16, Type1419_p.field13936_a, Type1419_p.field13939_C);
		Type1565_X.Method14840_A(this, new Vector2(122f, 286f), "#060", 16, Type1419_p.field13936_a, Type1419_p.field13939_C);
		Type1565_X.Method14840_A(this, new Vector2(238f, 286f), "#061", 16, Type1419_p.field13936_a, Type1419_p.field13939_C);
		float num = 0.5f + 0.5f * Mathf.Sin(field14395_b * 4f);
		Type1565_X.Method14840_A(this, new Vector2(92f, 200f), Type870_c.Method6855_b("DITUNGGU"), 15, Type1419_p.field13947_G.Lerp(Type1419_p.field13950_h, num * 0.6f), Type1419_p.field13955_K, 8f);
		Method14589_A(Type870_c.Method6855_b("RAK ANTRIAN"), new Vector2(149f, 338f));
		float num2 = Mathf.Sin(field14395_b * 3.2f) * 5f;
		Type1472_V.Method14352_A(this, Type1472_V.Kind.ArrowRight, new Rect2(292f + num2, 152f, 52f, 52f), Type1419_p.field13943_E);
		Rect2 rect = new Rect2(362f, 60f, 136f, 256f);
		Type1565_X.Method14832_A(this, new Rect2(rect.Position + new Vector2(0f, 5f), rect.Size), 12f, new Color(0f, 0f, 0f, 0.25f));
		Type1565_X.Method14832_A(this, rect, 12f, new Color("#2F6B4F"));
		for (float num3 = rect.Position.X + 22f; num3 < rect.End.X - 4f; num3 += 23f)
		{
			DrawLine(new Vector2(num3, rect.Position.Y + 8f), new Vector2(num3, rect.End.Y - 8f), new Color(1f, 1f, 1f, 0.07f), 1.5f);
		}
		for (float num4 = rect.Position.Y + 22f; num4 < rect.End.Y - 4f; num4 += 23f)
		{
			DrawLine(new Vector2(rect.Position.X + 8f, num4), new Vector2(rect.End.X - 8f, num4), new Color(1f, 1f, 1f, 0.07f), 1.5f);
		}
		Type1565_X.Method14836_a(this, Type1565_X.Method14829_A("tool_solder_iron"), new Vector2(430f, 126f), 108f);
		Type1565_X.Method14836_a(this, Type1565_X.Method14829_A("bench_multimeter"), new Vector2(430f, 246f), 104f);
		Method14589_A(Type870_c.Method6855_b("MEJA KERJA"), new Vector2(430f, 338f));
		Type1472_V.Kind[] array = new Type1472_V.Kind[4]
		{
			Type1472_V.Kind.Person,
			Type1472_V.Kind.Box,
			Type1472_V.Kind.Wrench,
			Type1472_V.Kind.Money
		};
		string[] array2 = new string[4] { "Terima", "Antre", "Servis", "Serahkan" };
		int num5 = (int)(field14395_b / 1.1f) % 4;
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector = new Vector2(74 + i * 124, 386f);
			if (i < 3)
			{
				DrawDashedLine(vector + new Vector2(28f, 0f), vector + new Vector2(96f, 0f), new Color(Type1419_p.field13956_k, 0.4f), 3f, 7f);
			}
			bool flag = i == num5;
			DrawCircle(vector, flag ? 23 : 20, flag ? Type1419_p.field13943_E : Type1419_p.field13952_i, filled: true, -1f, antialiased: true);
			Type1472_V.Method14352_A(this, array[i], new Rect2(vector - new Vector2(12f, 12f), new Vector2(24f, 24f)), flag ? Type1419_p.field13939_C : Type1419_p.field13956_k);
			Method14589_A(Type870_c.Method6861_a("panduan", array2[i]), vector + new Vector2(0f, 34f), 15, flag ? 1f : 0.7f);
		}
	}

	private void Method14597_B()
	{
		string[] array = new string[3] { "tool_heatgun", "tool_screwdriver", "tool_solder_iron" };
		string[] array2 = new string[3] { "Heat Gun", "Obeng Presisi", "Solder" };
		for (int i = 0; i < 3; i++)
		{
			Vector2 vector = new Vector2(104 + i * 156, 90f);
			Method14590_A(vector, 58f, Type1565_X.Method14829_A(array[i]), i == 1, (i + 1).ToString());
			Method14589_A(Type870_c.Method6861_a("panduan", array2[i]), vector + new Vector2(0f, 76f), 17, (i == 1) ? 1f : 0.75f);
		}
		Rect2 rect = new Rect2(52f, 216f, 416f, 42f);
		Type1565_X.Method14832_A(this, rect, 10f, Type1419_p.field13953_J);
		Rect2 rect2 = rect.Grow(-5f);
		(float, float, Color)[] array3 = new(float, float, Color)[5]
		{
			(0f, 0.22f, Type1419_p.field13947_G),
			(0.22f, 0.38f, Type1419_p.field13943_E),
			(0.38f, 0.66f, Type1419_p.field13945_F),
			(0.66f, 0.8f, Type1419_p.field13943_E),
			(0.8f, 1f, Type1419_p.field13947_G)
		};
		for (int j = 0; j < array3.Length; j++)
		{
			(float, float, Color) tuple = array3[j];
			DrawRect(new Rect2(rect2.Position.X + rect2.Size.X * tuple.Item1, rect2.Position.Y, rect2.Size.X * (tuple.Item2 - tuple.Item1), rect2.Size.Y), tuple.Item3);
		}
		float num = 0.52f + 0.2f * Mathf.Sin(field14395_b * 1.7f);
		float num2 = rect2.Position.X + rect2.Size.X * num;
		DrawLine(new Vector2(num2, rect.Position.Y - 5f), new Vector2(num2, rect.End.Y + 5f), Type1419_p.field13953_J, 9f);
		DrawLine(new Vector2(num2, rect.Position.Y - 5f), new Vector2(num2, rect.End.Y + 5f), Type1419_p.field13956_k, 4.5f);
		Type1565_X.Method14830_A(this, new Vector2[3]
		{
			new Vector2(num2, rect.Position.Y - 7f),
			new Vector2(num2 - 12f, rect.Position.Y - 26f),
			new Vector2(num2 + 12f, rect.Position.Y - 26f)
		}, Type1419_p.field13943_E);
		bool flag = num > 0.38f && num < 0.66f;
		Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, flag ? Type870_c.Method6855_b("STABIL") : Type870_c.Method6855_b("HATI-HATI!"), new Vector2(260f, 288f), 28, flag ? Type1419_p.field13945_F : Type1419_p.field13943_E);
		string[] array4 = new string[4] { "D", "S", "A", "W" };
		int num3 = (int)(field14395_b * 1.5f) % 6;
		for (int k = 0; k < 4; k++)
		{
			Vector2 vector2 = new Vector2(92 + k * 112, 372f);
			if (k < 3)
			{
				Method14594_A(vector2 + new Vector2(44f, 0f), vector2 + new Vector2(68f, 0f), new Color(Type1419_p.field13956_k, 0.5f));
			}
			int num4 = ((num3 >= 4 || k < num3) ? 2 : ((k == num3) ? 1 : 0));
			Method14593_A(vector2, 36f, array4[k], num4);
		}
	}

	private void Method14598_b()
	{
		Rect2 rect = new Rect2(26f, 38f, 234f, 366f);
		Type1565_X.Method14832_A(this, new Rect2(rect.Position + new Vector2(0f, 6f), rect.Size), 14f, new Color(0f, 0f, 0f, 0.28f));
		Type1565_X.Method14832_A(this, rect, 14f, Type1419_p.field13935_A);
		Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, Type870_c.Method6855_b("Laci Part"), new Vector2(rect.GetCenter().X, rect.Position.Y + 30f), 28, Type1419_p.field13939_C);
		string[] array = new string[4] { "part_battery", "part_lcd", "part_flex", "part_port" };
		string[] array2 = new string[4] { "Baterai", "Layar LCD", "Flexible", "Port Cas" };
		for (int i = 0; i < 4; i++)
		{
			Rect2 rect2 = new Rect2(rect.Position.X + 14f + (float)(i % 2 * 106), rect.Position.Y + 58f + (float)(i / 2 * 150), 100f, 142f);
			Type1565_X.Method14832_A(this, rect2, 10f, Type1419_p.field13937_B);
			Vector2 center = rect2.GetCenter();
			Type1565_X.Method14834_A(this, Type1565_X.Method14829_A(array[i]), new Vector2(center.X, rect2.Position.Y + 50f), 92f);
			int num = 1;
			try
			{
				num = ((!Type1082_a.field11242_A.TryGetValue(array[i], out var value)) ? 1 : Math.Max(1, value));
			}
			catch
			{
			}
			Type1565_X.Method14838_a(this, Type1419_p.FontBold, Type870_c.Method6861_a("panduan", array2[i]), new Vector2(center.X, rect2.End.Y - 38f), 17, Type1419_p.field13940_c);
			Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, num + "x", new Vector2(center.X, rect2.End.Y - 16f), 22, Type1419_p.field13939_C);
		}
		Method14589_A(Type870_c.Method6855_b("UPGRADE ALAT"), new Vector2(386f, 54f));
		Method14590_A(new Vector2(386f, 148f), 66f, Type1565_X.Method14829_A("tool_screwdriver"), true);
		float num2 = Mathf.Sin(field14395_b * 3f) * 4f;
		Vector2 vector = new Vector2(440f, 96f + num2);
		DrawCircle(vector + new Vector2(0f, 3f), 24f, new Color(0f, 0f, 0f, 0.25f), filled: true, -1f, antialiased: true);
		DrawCircle(vector, 24f, Type1419_p.field13946_f, filled: true, -1f, antialiased: true);
		DrawCircle(vector, 20f, Type1419_p.field13945_F, filled: true, -1f, antialiased: true);
		Type1472_V.Method14352_A(this, Type1472_V.Kind.ArrowUp, new Rect2(vector - new Vector2(11f, 11f), new Vector2(22f, 22f)), Type1419_p.field13955_K);
		for (int j = 0; j < 3; j++)
		{
			Rect2 rect3 = new Rect2(300 + j * 60, 234f, 52f, 28f);
			bool flag = j == 1;
			Type1565_X.Method14832_A(this, rect3, 14f, flag ? Type1419_p.field13943_E : ((j == 0) ? Type1419_p.field13952_i : field14399_a));
			Type1565_X.Method14838_a(this, Type1419_p.FontBold, "Lv " + (j + 1), rect3.GetCenter() + new Vector2(0f, -1f), 17, flag ? Type1419_p.field13939_C : new Color(Type1419_p.field13956_k, (j == 0) ? 0.9f : 0.45f));
		}
		string text = "Obeng Magnetik";
		long num3 = 150000L;
		try
		{
			Type1092_d[] array3 = Type1082_a.Method10207_C("obeng")?.Levels;
			if (array3 != null && array3.Length > 1)
			{
				text = array3[1].Name;
				num3 = array3[1].Price;
			}
		}
		catch
		{
		}
		Method14589_A(Type870_c.Method6855_b(text), new Vector2(386f, 288f), 19);
		Rect2 rect4 = new Rect2(298f, 310f, 176f, 48f);
		Type1565_X.Method14832_A(this, new Rect2(rect4.Position + new Vector2(0f, 4f), rect4.Size), 12f, Type1419_p.field13944_e);
		Type1565_X.Method14832_A(this, rect4, 12f, Type1419_p.field13943_E);
		Type1472_V.Method14352_A(this, Type1472_V.Kind.Coin, new Rect2(rect4.Position.X + 10f, rect4.Position.Y + 8f, 32f, 32f), Type1419_p.field13939_C);
		Type1565_X.Method14837_A(this, Type1419_p.FontBold, Type1077_y.Method10139_A(num3), new Vector2(rect4.Position.X + 50f, rect4.GetCenter().Y - 1f), 23, Type1419_p.field13939_C);
		Type1472_V.Method14352_A(this, Type1472_V.Kind.Monitor, new Rect2(310f, 378f, 28f, 28f), new Color(Type1419_p.field13956_k, 0.85f));
		Type1565_X.Method14837_A(this, field14401_A, Type870_c.Method6855_b("Lapak POS & Upgrade"), new Vector2(348f, 392f), 16, new Color(Type1419_p.field13956_k, 0.85f));
	}

	private void Method14599_C()
	{
		float num = 91f;
		for (int i = 0; i < 5; i++)
		{
			Vector2 vector = new Vector2(num + 29f + (float)i * 70f, 62f);
			float num2 = Mathf.Clamp((field14396_C - 0.15f - (float)i * 0.13f) / 0.32f, 0f, 1f);
			float num3 = ((num2 <= 0f) ? 0f : Type1078_Z.Method10153_A(num2));
			DrawColoredPolygon(Type1472_V.Method14351_A(vector, 29f), new Color(1f, 1f, 1f, 0.1f));
			if (num3 <= 0.01f)
			{
				continue;
			}
			Vector2[] array = Type1472_V.Method14351_A(vector, 29f * num3);
			if (i < 4)
			{
				Type1565_X.Method14830_A(this, array, Type1419_p.field13943_E);
				continue;
			}
			Vector2[] array2 = new Vector2[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = new Vector2(Mathf.Min(array[j].X, vector.X), array[j].Y);
			}
			DrawColoredPolygon(array2, Type1419_p.field13943_E);
		}
		Method14589_A("\"" + Type870_c.Method6855_b(Type1207_C.Method11548_B(4.5f)) + "\"", new Vector2(260f, 114f), 21);
		float num4 = 48f;
		float num5 = Type1078_Z.Method10154_a(Mathf.Clamp((field14396_C - 0.5f) / 0.9f, 0f, 1f));
		Type1565_X.Method14837_A(this, field14401_A, Type870_c.Method6855_b("REPUTASI"), new Vector2(54f, 154f), 17, new Color(Type1419_p.field13956_k, 0.9f));
		string text = Type870_c.Method6855_b(Type1207_C.Method11550_b(num4));
		Type1565_X.Method14837_A(this, Type1419_p.FontBold, text, new Vector2(468f - Type1565_X.Method14839_A(Type1419_p.FontBold, text, 20), 154f), 20, Type1419_p.field13943_E);
		Method14591_A(new Rect2(52f, 168f, 416f, 24f), num4 / 100f * num5, Type1419_p.field13943_E);
		Vector2 vector2 = new Vector2(94f, 248f);
		DrawCircle(vector2 + new Vector2(0f, 4f), 42f, new Color(0f, 0f, 0f, 0.28f), filled: true, -1f, antialiased: true);
		DrawCircle(vector2, 42f, Type1419_p.field13944_e, filled: true, -1f, antialiased: true);
		DrawCircle(vector2, 36f, Type1419_p.field13943_E, filled: true, -1f, antialiased: true);
		Type1565_X.Method14838_a(this, field14401_A, "LEVEL", vector2 + new Vector2(0f, -19f), 13, Type1419_p.field13939_C);
		Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, 3.ToString(), vector2 + new Vector2(0f, 7f), 42, Type1419_p.field13939_C);
		string text2 = "Langganan Warga";
		try
		{
			text2 = Type1082_a.Method10213_A(3).Title;
		}
		catch
		{
		}
		Type1565_X.Method14837_A(this, Type1419_p.FontBold, Type870_c.Method6855_b(text2), new Vector2(154f, 230f), 24, Type1419_p.field13956_k);
		Method14591_A(new Rect2(152f, 248f, 316f, 24f), 0.62f * num5, Type1419_p.field13945_F);
		Type1565_X.Method14837_A(this, field14401_A, "XP", new Vector2(154f, 286f), 14, new Color(Type1419_p.field13956_k, 0.7f));
		Rect2 rect = new Rect2(40f, 310f, 440f, 112f);
		Type1565_X.Method14832_A(this, rect, 14f, new Color("#465570"));
		string[] array3 = Type870_c.Method6855_b("BARANG\nBARU").Split('\n');
		for (int k = 0; k < array3.Length; k++)
		{
			Type1565_X.Method14837_A(this, field14401_A, array3[k], new Vector2(60f, 354 + k * 22), 15, new Color(Type1419_p.field13956_k, 0.8f));
		}
		string[] array4 = new string[3] { "dev_smartphone", "dev_rice_cooker", "dev_tv_crt_grey" };
		int[] array5 = new int[3] { 2, 3, 4 };
		for (int l = 0; l < 3; l++)
		{
			Vector2 vector3 = new Vector2(198 + l * 108, 362f);
			bool flag = array5[l] > 3;
			Type1565_X.Method14834_A(this, Type1565_X.Method14829_A(array4[l]), vector3 + new Vector2(0f, -4f), 94f, flag ? new Color(0.45f, 0.5f, 0.6f, 0.45f) : Colors.White);
			if (flag)
			{
				DrawCircle(vector3 + new Vector2(0f, -6f), 19f, new Color(Type1419_p.field13953_J, 0.85f), filled: true, -1f, antialiased: true);
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Lock, new Rect2(vector3 + new Vector2(-11f, -18f), new Vector2(22f, 22f)), Type1419_p.field13956_k);
			}
			Type1565_X.Method14840_A(this, vector3 + new Vector2(32f, 34f), "Lv " + array5[l], 14, flag ? Type1419_p.field13952_i : Type1419_p.field13943_E, flag ? Type1419_p.field13956_k : Type1419_p.field13939_C, 7f);
		}
	}

	private void Method14600_c()
	{
		string[] array = new string[3] { "resto_r_transistor", "resto_r_tape", "resto_r_tv" };
		for (int i = 0; i < 3; i++)
		{
			Vector2 vector = new Vector2(104 + i * 156, 92f);
			Method14590_A(vector, 58f, Type1565_X.Method14829_A(array[i]), i == 1);
		}
		Method14589_A(Type870_c.Method6855_b("BAWAAN PAK LOAK"), new Vector2(260f, 172f));
		float num = Type1078_Z.Method10154_a(Mathf.Clamp((field14396_C - 0.3f) / 0.9f, 0f, 1f));
		Type1565_X.Method14837_A(this, field14401_A, Type870_c.Method6855_b("Fungsi").ToUpperInvariant(), new Vector2(54f, 212f), 17, new Color(Type1419_p.field13956_k, 0.9f));
		Method14591_A(new Rect2(52f, 226f, 416f, 22f), 0.9f * num, Type1419_p.field13945_F);
		Type1565_X.Method14837_A(this, field14401_A, Type870_c.Method6855_b("Keaslian").ToUpperInvariant(), new Vector2(54f, 272f), 17, new Color(Type1419_p.field13956_k, 0.9f));
		Method14591_A(new Rect2(52f, 286f, 416f, 22f), (1f - 0.15f * (0.5f + 0.5f * Mathf.Sin(field14395_b * 1.3f))) * num, Type1419_p.field13943_E);
		Type1472_V.Kind[] array2 = new Type1472_V.Kind[4]
		{
			Type1472_V.Kind.Cart,
			Type1472_V.Kind.Wrench,
			Type1472_V.Kind.Bolt,
			Type1472_V.Kind.Star
		};
		string[] array3 = new string[4]
		{
			Type870_c.Method6855_b("Beli"),
			Type870_c.Method6855_b("Perbaiki"),
			Type870_c.Method6855_b("Tes Nyala"),
			Type870_c.Method6855_b("Pajang")
		};
		int num2 = (int)(field14395_b / 1.1f) % 4;
		for (int j = 0; j < 4; j++)
		{
			Vector2 vector2 = new Vector2(74 + j * 124, 368f);
			if (j < 3)
			{
				DrawDashedLine(vector2 + new Vector2(28f, 0f), vector2 + new Vector2(96f, 0f), new Color(Type1419_p.field13956_k, 0.4f), 3f, 7f);
			}
			bool flag = j == num2;
			DrawCircle(vector2, flag ? 23 : 20, flag ? Type1419_p.field13943_E : Type1419_p.field13952_i, filled: true, -1f, antialiased: true);
			Type1472_V.Method14352_A(this, array2[j], new Rect2(vector2 - new Vector2(12f, 12f), new Vector2(24f, 24f)), flag ? Type1419_p.field13939_C : Type1419_p.field13956_k);
			Method14589_A(array3[j], vector2 + new Vector2(0f, 34f), 15, flag ? 1f : 0.7f);
		}
	}

	private void Method14601_D()
	{
		if (Type976_p.IsMobile)
		{
			Method14603_d();
			return;
		}
		float num = 0.5f + 0.5f * Mathf.Sin(field14395_b * 3.5f);
		DrawLine(new Vector2(135f, 74f), new Vector2(135f, 38f), Type1419_p.field13952_i, 6f, antialiased: true);
		DrawArc(new Vector2(165f, 38f), 30f, (float)Math.PI, 4.712389f, 12, Type1419_p.field13952_i, 6f, antialiased: true);
		Type1565_X.Method14841_A(this, new Rect2(60f, 72f, 150f, 232f), Type1419_p.field13956_k, Type1419_p.field13937_B.Lerp(Type1419_p.field13943_E, 0.45f + 0.55f * num), Type1419_p.field13953_J);
		Method14589_A(Type870_c.Method6855_b("KLIK KIRI"), new Vector2(135f, 336f), 20);
		Method14589_A(Type870_c.Method6855_b("jalan · pilih · pakai alat"), new Vector2(135f, 362f), 15, 0.7f);
		Type1588_z.Method14954_A(this, new Rect2(262f, 60f, 92f, 62f), "Esc", Type1588_z.Arrow.None, true, 24);
		Type1588_z.Method14954_A(this, new Rect2(374f, 60f, 100f, 62f), "F11", Type1588_z.Arrow.None, true, 24);
		Method14589_A(Type870_c.Method6855_b("menu jeda"), new Vector2(308f, 140f), 15, 0.75f);
		Method14589_A(Type870_c.Method6855_b("layar penuh"), new Vector2(424f, 140f), 15, 0.75f);
		int num2 = (int)(field14395_b * 1.2f) % 3;
		for (int i = 0; i < 3; i++)
		{
			Rect2 rect = new Rect2(262 + i * 74, 172f, 64f, 62f);
			Type1588_z.Method14954_A(this, rect, (i + 1).ToString(), Type1588_z.Arrow.None, i != num2, 26);
		}
		Method14589_A(Type870_c.Method6855_b("kecepatan waktu"), new Vector2(367f, 252f), 15, 0.75f);
		Type1588_z.Method14954_A(this, new Rect2(262f, 284f, 212f, 62f), Type870_c.Method6855_b("Spasi"), Type1588_z.Arrow.None, true, 24);
		Method14589_A(Type870_c.Method6855_b("jeda / lanjutkan waktu"), new Vector2(367f, 364f), 15, 0.75f);
	}

	private void Method14602_a(Vector2 P_0, float P_1)
	{
		DrawCircle(P_0, 30f + 14f * P_1, new Color(Type1419_p.field13943_E, 0.28f * (1f - P_1)), filled: true, -1f, antialiased: true);
		DrawArc(P_0, 30f + 14f * P_1, 0f, (float)Math.PI * 2f, 40, new Color(Type1419_p.field13943_E, 0.9f * (1f - P_1)), 3f, antialiased: true);
		DrawCircle(P_0 + new Vector2(0f, 4f), 21f, new Color(0f, 0f, 0f, 0.28f), filled: true, -1f, antialiased: true);
		DrawCircle(P_0, 21f, Type1419_p.field13937_B, filled: true, -1f, antialiased: true);
		DrawCircle(P_0, 17f, Type1419_p.field13956_k, filled: true, -1f, antialiased: true);
	}

	private void Method14603_d()
	{
		Vector2 vector = new Vector2(135f, 112f);
		Method14602_a(vector, field14395_b * 0.9f % 1f);
		Method14589_A(Type870_c.Method6855_b("KETUK"), new Vector2(135f, 184f), 20);
		Method14589_A(Type870_c.Method6855_b("jalan · pilih · pakai alat"), new Vector2(135f, 210f), 15, 0.7f);
		float x = Mathf.Sin(field14395_b * 1.6f) * 46f;
		Vector2 vector2 = new Vector2(385f, 112f);
		Method14594_A(vector2 + new Vector2(-28f, 0f), vector2 + new Vector2(-84f, 0f), new Color(Type1419_p.field13956_k, 0.45f));
		Method14594_A(vector2 + new Vector2(28f, 0f), vector2 + new Vector2(84f, 0f), new Color(Type1419_p.field13956_k, 0.45f));
		Method14602_a(vector2 + new Vector2(x, 0f), 1f);
		Method14589_A(Type870_c.Method6855_b("SERET"), new Vector2(385f, 184f), 20);
		Method14589_A(Type870_c.Method6855_b("geser pandangan toko"), new Vector2(385f, 210f), 15, 0.7f);
		float num = 0.5f + 0.5f * Mathf.Sin(field14395_b * 1.8f);
		Vector2 vector3 = new Vector2(260f, 316f);
		Vector2 vector4 = new Vector2(0.86f, -0.5f);
		float num2 = 44f + 52f * num;
		DrawDashedLine(vector3 - vector4 * 118f, vector3 + vector4 * 118f, new Color(Type1419_p.field13956_k, 0.3f), 3f, 8f);
		Method14602_a(vector3 - vector4 * num2, 1f);
		Method14602_a(vector3 + vector4 * num2, 1f);
		Color color = new Color(Type1419_p.field13943_E, 0.9f);
		DrawLine(vector3 + new Vector2(-11f, 0f), vector3 + new Vector2(11f, 0f), color, 5f, antialiased: true);
		if (Mathf.Cos(field14395_b * 1.8f) > 0f)
		{
			DrawLine(vector3 + new Vector2(0f, -11f), vector3 + new Vector2(0f, 11f), color, 5f, antialiased: true);
		}
		Method14589_A(Type870_c.Method6855_b("CUBIT"), new Vector2(260f, 398f), 20);
		Method14589_A(Type870_c.Method6855_b("perbesar · perkecil"), new Vector2(260f, 424f), 15, 0.7f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(19)
		{
			new MethodInfo(Type1523_A.field14402_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14403_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14404_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14405_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14406_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "center", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14407_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "tex", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Texture2D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "selected", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "badge", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14408_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14409_d, new PropertyInfo(Variant.Type.PackedVector2Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14410_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "letter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "state", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14411_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "w", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14412_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14413_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14414_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14415_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14416_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14417_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14418_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1523_A.field14419_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "press", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1523_A.field14420_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1523_A.field14402_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14403_a && P_1.Count == 2)
		{
			Method14586_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14404_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14405_b && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14406_C && P_1.Count == 4)
		{
			Method14589_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14407_c && P_1.Count == 5)
		{
			Method14590_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Texture2D>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<string>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14408_D && P_1.Count == 3)
		{
			Method14591_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14409_d && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14592_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1523_A.field14410_E && P_1.Count == 4)
		{
			Method14593_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14411_e && P_1.Count == 4)
		{
			Method14594_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14412_F && P_1.Count == 0)
		{
			Method14595_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14413_f && P_1.Count == 0)
		{
			Method14596_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14414_G && P_1.Count == 0)
		{
			Method14597_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14415_g && P_1.Count == 0)
		{
			Method14598_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14416_H && P_1.Count == 0)
		{
			Method14599_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14417_h && P_1.Count == 0)
		{
			Method14600_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14418_I && P_1.Count == 0)
		{
			Method14601_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14419_i && P_1.Count == 2)
		{
			Method14602_a(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1523_A.field14420_J && P_1.Count == 0)
		{
			Method14603_d();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14606_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1523_A.field14409_d && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14592_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1523_A.field14402_A)
		{
			return true;
		}
		if (method == Type1523_A.field14403_a)
		{
			return true;
		}
		if (method == Type1523_A.field14404_B)
		{
			return true;
		}
		if (method == Type1523_A.field14405_b)
		{
			return true;
		}
		if (method == Type1523_A.field14406_C)
		{
			return true;
		}
		if (method == Type1523_A.field14407_c)
		{
			return true;
		}
		if (method == Type1523_A.field14408_D)
		{
			return true;
		}
		if (method == Type1523_A.field14409_d)
		{
			return true;
		}
		if (method == Type1523_A.field14410_E)
		{
			return true;
		}
		if (method == Type1523_A.field14411_e)
		{
			return true;
		}
		if (method == Type1523_A.field14412_F)
		{
			return true;
		}
		if (method == Type1523_A.field14413_f)
		{
			return true;
		}
		if (method == Type1523_A.field14414_G)
		{
			return true;
		}
		if (method == Type1523_A.field14415_g)
		{
			return true;
		}
		if (method == Type1523_A.field14416_H)
		{
			return true;
		}
		if (method == Type1523_A.field14417_h)
		{
			return true;
		}
		if (method == Type1523_A.field14418_I)
		{
			return true;
		}
		if (method == Type1523_A.field14419_i)
		{
			return true;
		}
		if (method == Type1523_A.field14420_J)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1524_a.field14421_A)
		{
			field14394_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1524_a.field14422_a)
		{
			field14395_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1524_a.field14423_B)
		{
			field14396_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1524_a.field14424_b)
		{
			field14397_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1524_a.field14425_C)
		{
			field14401_A = VariantUtils.ConvertTo<Font>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1524_a.field14421_A)
		{
			value = VariantUtils.CreateFrom(in field14394_A);
			return true;
		}
		if (name == Type1524_a.field14422_a)
		{
			value = VariantUtils.CreateFrom(in field14395_b);
			return true;
		}
		if (name == Type1524_a.field14423_B)
		{
			value = VariantUtils.CreateFrom(in field14396_C);
			return true;
		}
		if (name == Type1524_a.field14424_b)
		{
			value = VariantUtils.CreateFrom(in field14397_c);
			return true;
		}
		if (name == Type1524_a.field14425_C)
		{
			value = VariantUtils.CreateFrom(in field14401_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1524_a.field14421_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1524_a.field14422_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1524_a.field14423_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1524_a.field14424_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1524_a.field14425_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1524_a.field14421_A, Variant.From(in field14394_A));
		P_0.AddProperty(Type1524_a.field14422_a, Variant.From(in field14395_b));
		P_0.AddProperty(Type1524_a.field14423_B, Variant.From(in field14396_C));
		P_0.AddProperty(Type1524_a.field14424_b, Variant.From(in field14397_c));
		P_0.AddProperty(Type1524_a.field14425_C, Variant.From(in field14401_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1524_a.field14421_A, out var value))
		{
			field14394_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1524_a.field14422_a, out var value2))
		{
			field14395_b = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type1524_a.field14423_B, out var value3))
		{
			field14396_C = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type1524_a.field14424_b, out var value4))
		{
			field14397_c = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1524_a.field14425_C, out var value5))
		{
			field14401_A = value5.As<Font>();
		}
	}
}
