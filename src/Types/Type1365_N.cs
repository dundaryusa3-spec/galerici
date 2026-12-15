using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_K;
using Recovered_a;

namespace Recovered_c;

public class Type1365_N : Control
{
	public class Type1366_A : MethodName
	{
		public static readonly StringName field13400_A = "Tag";

		public static readonly StringName field13401_a = "Bar";

		public static readonly StringName field13402_B = "Outlined";

		public static readonly StringName field13403_b = "Iron";

		public static readonly StringName field13404_C = "Wire";

		public static readonly StringName field13405_c = "Sucker";

		public static readonly StringName field13406_D = "Grip";

		public static readonly StringName field13407_d = "Bolt";

		public static readonly StringName field13408_E = "Ring";

		public static readonly StringName field13409_e = "_Draw";
	}

	public class Type1367_a : PropertyName
	{
		public static readonly StringName field13410_A = "_h";
	}

	public class Type1368_B : SignalName
	{
	}

	private readonly TearHud field13397_A;

	private static readonly Color field13398_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	private static readonly Color field13399_a = new Color(0f, 0f, 0f, 0.28f);

	public Type1365_N()
	{
	}

	public Type1365_N(TearHud P_0)
	{
		field13397_A = P_0;
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	private void Method13613_A(Vector2 P_0, string P_1, Color P_2, Color P_3, int P_4 = 22)
	{
		Font fontBold = Type1419_p.FontBold;
		Vector2 stringSize = fontBold.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Rect2 rect = new Rect2(P_0 - new Vector2(stringSize.X * 0.5f + 12f, stringSize.Y * 0.5f + 6f), stringSize + new Vector2(24f, 12f));
		rect.Position = new Vector2(Mathf.Clamp(rect.Position.X, 8f, base.Size.X - rect.Size.X - 8f), Mathf.Clamp(rect.Position.Y, 8f, base.Size.Y - rect.Size.Y - 8f));
		DrawStyleBox(Type1419_p.Method14062_A(P_2, 10), rect);
		DrawString(fontBold, rect.Position + new Vector2(12f, 6f + fontBold.GetAscent(P_4)), P_1, HorizontalAlignment.Left, -1f, P_4, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	private void Method13614_A(Vector2 P_0, Vector2 P_1, float P_2, float P_3, Color P_4)
	{
		Vector2 vector = (P_1 - P_0).Normalized();
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		DrawColoredPolygon(new Vector2[4]
		{
			P_0 + vector2 * P_2,
			P_1 + vector2 * P_3,
			P_1 - vector2 * P_3,
			P_0 - vector2 * P_2
		}, P_4);
	}

	private void Method13615_A(Vector2 P_0, string P_1, int P_2, Color P_3)
	{
		Font fontBold = Type1419_p.FontBold;
		Vector2 stringSize = fontBold.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Vector2 pos = P_0 + new Vector2((0f - stringSize.X) * 0.5f, stringSize.Y * 0.25f);
		DrawStringOutline(fontBold, pos, P_1, HorizontalAlignment.Left, -1f, P_2, 8, new Color(0f, 0f, 0f, 0.85f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontBold, pos, P_1, HorizontalAlignment.Left, -1f, P_2, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	private void Method13616_A(Vector2 P_0, bool P_1, bool P_2, float P_3)
	{
		Vector2 field13487_b = TearScene.field13487_b;
		float num = Mathf.Max(300f, TearScene.GripLen + 96f);
		Vector2 vector = P_0 + (P_1 ? Vector2.Zero : new Vector2(0f, -7f));
		Vector2 vector2 = new Vector2(5f, 8f) + (P_1 ? Vector2.Zero : new Vector2(3f, 6f));
		Method13614_A(vector + vector2, vector + vector2 + field13487_b * num, 4f, 17f, field13399_a);
		Method13614_A(vector + field13487_b * 128f, vector + field13487_b * num, 17f, 17f, new Color("#2F6FB8"));
		DrawCircle(vector + field13487_b * num, 17f, new Color("#2F6FB8"));
		Method13614_A(vector + field13487_b * 150f, vector + field13487_b * (num - 26f), 5f, 5f, new Color("#4F8FD6"));
		Method13614_A(vector + field13487_b * 108f, vector + field13487_b * 130f, 13f, 14f, new Color("#22262C"));
		Method13614_A(vector + field13487_b * 44f, vector + field13487_b * 110f, 6f, 6f, new Color("#AEB6C0"));
		Color color = (P_2 ? new Color("#FFB347") : (P_1 ? new Color("#E8C9A0") : new Color("#D9DEE4")));
		Method13614_A(vector, vector + field13487_b * 46f, 1.5f, 8f, color);
		if (P_2)
		{
			DrawCircle(vector, 7f + 2f * Mathf.Sin(P_3 * 18f), new Color(1f, 0.75f, 0.3f, 0.45f));
		}
	}

	private void Method13617_A(Vector2 P_0, bool P_1)
	{
		Vector2 field13488_C = TearScene.field13488_C;
		float num = Mathf.Max(250f, TearScene.GripLen + 70f);
		Vector2 vector = P_0 + field13488_C * num;
		DrawLine(P_0 + new Vector2(4f, 7f), vector + new Vector2(4f, 7f), field13399_a, 9f, antialiased: true);
		DrawLine(P_0, vector, field13398_A, 11f, antialiased: true);
		DrawLine(P_0, vector, new Color("#E4E9EE"), 6f, antialiased: true);
		DrawCircle(vector, 30f, field13398_A);
		DrawCircle(vector, 26f, new Color("#8E97A3"));
		DrawArc(vector, 18f, 0f, (float)Math.PI * 2f, 24, new Color("#D9DEE4"), 7f, antialiased: true);
		DrawCircle(vector, 8f, new Color("#22262C"));
		if (P_1)
		{
			DrawCircle(P_0, 6f, new Color("#F1F4F7"));
		}
	}

	private void Method13618_a(Vector2 P_0, bool P_1)
	{
		Vector2 field13488_C = TearScene.field13488_C;
		float num = Mathf.Max(250f, TearScene.GripLen + 70f);
		Vector2 vector = new Vector2(5f, 8f);
		Method13614_A(P_0 + vector, P_0 + vector + field13488_C * num, 4f, 19f, field13399_a);
		Method13614_A(P_0, P_0 + field13488_C * 40f, 2.5f, 8f, new Color("#E9EDF1"));
		Method13614_A(P_0 + field13488_C * 38f, P_0 + field13488_C * 56f, 12f, 19f, new Color("#22262C"));
		Method13614_A(P_0 + field13488_C * 54f, P_0 + field13488_C * (num - 44f), 19f, 19f, new Color("#3C8F86"));
		Method13614_A(P_0 + field13488_C * 74f, P_0 + field13488_C * (num - 64f), 6f, 6f, new Color("#62B8AE"));
		Method13614_A(P_0 + field13488_C * (num - 46f), P_0 + field13488_C * (num - 30f), 15f, 15f, new Color("#22262C"));
		Method13614_A(P_0 + field13488_C * (num - 30f), P_0 + field13488_C * num, 6f, 6f, new Color("#AEB6C0"));
		DrawCircle(P_0 + field13488_C * num, 14f, new Color("#D9534A"));
		if (P_1)
		{
			DrawCircle(P_0, 6f, new Color("#F1F4F7"));
		}
	}

	private void Method13619_A(Vector2 P_0, bool P_1, string P_2, float P_3)
	{
		float num = Type1419_p.FingerSize * 0.5f;
		if (P_1)
		{
			DrawArc(P_0, num, 0f, (float)Math.PI * 2f, 32, new Color(Type1419_p.field13945_F, 0.8f), 5f, antialiased: true);
			return;
		}
		float num2 = 1f + 0.06f * Mathf.Sin(P_3 * 5f);
		DrawArc(P_0, num * num2, 0f, (float)Math.PI * 2f, 32, field13398_A, 9f, antialiased: true);
		DrawArc(P_0, num * num2, 0f, (float)Math.PI * 2f, 32, Type1419_p.field13943_E, 5f, antialiased: true);
		Method13615_A(P_0 + new Vector2(0f, num + 30f), P_2, 22, Type1419_p.field13943_E);
	}

	private void Method13620_A(TearScene P_0, TearScene.Type1374_b P_1, int P_2)
	{
		TearScene.Type1371_A field13556_A = P_1.field13556_A;
		bool isMobile = Type976_p.IsMobile;
		float num = (float)Time.GetTicksMsec() / 1000f;
		float num2 = Mathf.Max(P_0.Method13768_H(field13556_A).Length(), 1f);
		float num3 = 1f + 0.12f * Mathf.Sin(num * 6f);
		int num4 = P_1.field13558_A.Length;
		bool flag = false;
		for (int i = 0; i < num4; i++)
		{
			Vector2 vector = P_0.Method13766_A(field13556_A, i);
			Vector2 position = vector + new Vector2(0f, (0f - num2) * 2.05f);
			if (P_1.field13558_A[i] == 1)
			{
				DrawCircle(position, 11f, field13398_A);
				DrawCircle(position, 8f, Type1419_p.field13945_F);
			}
			else if (P_1.field13558_A[i] == 2 && i != P_1.field13561_B)
			{
				float radius = Mathf.Max(15f, num2 * 0.5f) * num3;
				DrawArc(vector, radius, 0f, (float)Math.PI * 2f, 20, field13398_A, 7f, antialiased: true);
				DrawArc(vector, radius, 0f, (float)Math.PI * 2f, 20, Type1419_p.field13947_G, 4f, antialiased: true);
				if (!flag && P_1.field13561_B < 0 && P_2 >= 1)
				{
					flag = true;
					Method13615_A(vector + new Vector2(0f, num2 * 2.6f), (P_1.field13557_A == 1) ? Type870_c.Method6855_b("BELUM LEPAS") : Type870_c.Method6855_b("BELUM KENA"), 20, Type1419_p.field13947_G);
				}
			}
		}
		int next = P_1.Next;
		if (next >= 0 && P_1.field13561_B < 0 && (P_2 >= 2 || !P_1.field13563_A))
		{
			Vector2 vector2 = P_0.Method13766_A(field13556_A, next) + new Vector2(0f, (0f - num2) * 2.45f - 6f * num3);
			DrawColoredPolygon(new Vector2[3]
			{
				vector2 + new Vector2(0f, 20f),
				vector2 + new Vector2(-15f, -6f),
				vector2 + new Vector2(15f, -6f)
			}, field13398_A);
			DrawColoredPolygon(new Vector2[3]
			{
				vector2 + new Vector2(0f, 14f),
				vector2 + new Vector2(-10f, -3f),
				vector2 + new Vector2(10f, -3f)
			}, Type1419_p.field13943_E);
		}
		bool flag2 = P_1.field13561_B >= 0;
		if (P_1.field13557_A == 1)
		{
			Method13618_a(P_0.WireTip, flag2);
		}
		else
		{
			Method13617_A(P_0.WireTip, flag2);
		}
		Method13616_A(P_0.IronTip, P_0.IronDown, flag2, num);
		string text = ((P_1.field13557_A == 1) ? Type870_c.Method6855_b("PENYEDOT") : Type870_c.Method6855_b("TIMAH"));
		if (isMobile)
		{
			Method13619_A(P_0.IronGrip, P_0.IronHeld, Type870_c.Method6855_b("SOLDER"), num);
			Method13619_A(P_0.WireGrip, P_0.WireHeld, text, num);
		}
		else
		{
			Vector2 vector3 = P_0.WireTip + TearScene.field13488_C * 150f + new Vector2(-64f, 30f);
			Method13615_A(vector3, text + ": W A S D", 22, Type1419_p.field13943_E);
		}
		if (P_0.WireMissing && !flag2)
		{
			Method13615_A(P_0.IronTip + new Vector2(0f, (0f - num2) * 2.2f - 34f), (!isMobile) ? ((P_1.field13557_A == 1) ? Type870_c.Method6855_b("Bawa penyedot ke kaki ini: W A S D") : Type870_c.Method6855_b("Bawa timah ke kaki ini: W A S D")) : ((P_1.field13557_A == 1) ? Type870_c.Method6855_b("Penyedotnya belum di kaki ini") : Type870_c.Method6855_b("Timahnya belum di kaki ini")), 24, Type1419_p.field13943_E);
		}
		if (flag2)
		{
			Vector2 vector4 = P_0.Method13766_A(field13556_A, P_1.field13561_B) + new Vector2(0f, 0f - Mathf.Max(104f, num2 * 2.4f));
			float fillMax = P_0.FillMax;
			float field13562_A = P_1.field13562_A;
			float greenAt = P_0.GreenAt;
			float overAt = P_0.OverAt;
			DrawCircle(vector4, 46f, field13398_A);
			if (P_2 >= 1 || field13562_A >= greenAt)
			{
				DrawArc(vector4, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * greenAt / fillMax, -(float)Math.PI / 2f + (float)Math.PI * 2f * overAt / fillMax, 20, new Color(Type1419_p.field13945_F, 0.5f), 12f, antialiased: true);
				DrawArc(vector4, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * overAt / fillMax, 4.712389f, 12, new Color(Type1419_p.field13947_G, 0.7f), 12f, antialiased: true);
			}
			Color color = ((field13562_A < greenAt) ? Type1419_p.field13943_E : ((field13562_A <= overAt) ? Type1419_p.field13945_F : Type1419_p.field13947_G));
			if (field13562_A > 0.01f)
			{
				DrawArc(vector4, 34f, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Min(field13562_A, fillMax) / fillMax, 32, color, 8f, antialiased: true);
			}
			DrawCircle(vector4, 14f, color);
			Method13615_A(vector4 + new Vector2(0f, -56f), (field13562_A < greenAt) ? Type870_c.Method6855_b("TAHAN") : ((field13562_A <= overAt) ? Type870_c.Method6855_b("ANGKAT!") : Type870_c.Method6855_b("KELAMAAN")), 26, color);
		}
	}

	private void Method13621_A(Vector2 P_0, Vector2 P_1, Color P_2, float P_3, int P_4, RandomNumberGenerator P_5 = null)
	{
		Vector2 vector = P_1 - P_0;
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X).Normalized();
		Vector2[] array = new Vector2[P_4 + 1];
		for (int i = 0; i <= P_4; i++)
		{
			float num = (float)i / (float)P_4;
			float num2 = ((i == 0 || i == P_4) ? 0f : ((P_5?.RandfRange(-1f, 1f) ?? ((i % 2 == 0) ? (-1f) : 1f)) * Mathf.Min(vector.Length() * 0.16f, 14f)));
			array[i] = P_0 + vector * num + vector2 * num2;
		}
		DrawPolyline(array, new Color(P_2, P_2.A * 0.3f), P_3 + 5f, antialiased: true);
		DrawPolyline(array, P_2, P_3, antialiased: true);
	}

	private void Method13622_A(Vector2 P_0, float P_1, float P_2, Color P_3, float P_4 = 9f)
	{
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 48, new Color(0f, 0f, 0f, 0.55f), P_4 + 5f, antialiased: true);
		if (P_2 > 0.001f)
		{
			DrawArc(P_0, P_1, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Clamp(P_2, 0f, 1f), 48, P_3, P_4, antialiased: true);
		}
	}

	private void Method13623_A(TearScene P_0, TearScene.Type1371_A P_1)
	{
		(TearScene.Type1371_A On, Type1313_W Wave, float T, float Left) scoped = P_0.Scoped;
		Type1313_W item = scoped.Wave;
		float item2 = scoped.T;
		int num = Type841_x.Sim?.TearHints ?? 1;
		bool flag = item2 >= 0.9f;
		Vector2 center = P_0.Method13689_A(P_1).GetCenter();
		Vector2 size = new Vector2(250f, 150f);
		Rect2 rect = new Rect2(center + new Vector2((0f - size.X) * 0.5f, 0f - size.Y - 64f), size);
		if (rect.Position.Y < 96f)
		{
			rect.Position = new Vector2(rect.Position.X, center.Y + 64f);
		}
		rect.Position = new Vector2(Mathf.Clamp(rect.Position.X, 12f, base.Size.X - size.X - 12f), Mathf.Clamp(rect.Position.Y, 12f, base.Size.Y - size.Y - 12f));
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.16f, 0.17f, 0.19f, 0.96f), 12, 3, new Color(0.3f, 0.33f, 0.37f)), rect.Grow(8f));
		DrawRect(rect, new Color("#0B1F16"));
		Color color = new Color(0.35f, 0.75f, 0.5f, 0.2f);
		for (int i = 1; i < 6; i++)
		{
			DrawLine(new Vector2(rect.Position.X + rect.Size.X * (float)i / 6f, rect.Position.Y), new Vector2(rect.Position.X + rect.Size.X * (float)i / 6f, rect.End.Y), color, 1f);
		}
		for (int j = 1; j < 4; j++)
		{
			DrawLine(new Vector2(rect.Position.X, rect.Position.Y + rect.Size.Y * (float)j / 4f), new Vector2(rect.End.X, rect.Position.Y + rect.Size.Y * (float)j / 4f), color, 1f);
		}
		float num2 = rect.Position.Y + rect.Size.Y * 0.5f;
		float num3 = rect.Size.Y * 0.44f;
		if (num >= 1 && !item.Dead)
		{
			Color color2 = new Color(Type1419_p.field13943_E, 0.75f);
			float[] array = new float[2] { -1f, 1f };
			foreach (float num4 in array)
			{
				DrawDashedLine(new Vector2(rect.Position.X, num2 + num4 * num3 * 0.34f), new Vector2(rect.End.X, num2 + num4 * num3 * 0.34f), color2, 2f, 8f);
			}
		}
		Vector2[] array2 = new Vector2[73];
		float num5 = (flag ? 0f : (item2 * 7.3f));
		float num6 = (flag ? 0f : 0.25f);
		for (int l = 0; l <= 72; l++)
		{
			float num7 = (float)l / 72f;
			float num8;
			if (item.Dead)
			{
				num8 = 0.82f + (flag ? 0f : (0.03f * Mathf.Sin(num7 * 40f + item2 * 30f)));
			}
			else
			{
				float num9 = Mathf.PosMod(num7 * 3.5f + num5, 1f);
				num8 = (0f - (((num9 < 0.18f) ? (num9 / 0.18f) : (1f - (num9 - 0.18f) / 0.82f)) - 0.5f)) * 2f * item.Ripple * (1f + num6 * Mathf.Sin(item2 * 23f + num7 * 9f)) + 0.012f * Mathf.Sin(num7 * 90f + item2 * 50f);
			}
			array2[l] = new Vector2(rect.Position.X + rect.Size.X * num7, item.Dead ? (rect.Position.Y + rect.Size.Y * num8) : (num2 + num3 * num8));
		}
		Color color3 = new Color("#7CFFB0");
		DrawPolyline(array2, new Color(color3, 0.25f), 7f, antialiased: true);
		DrawPolyline(array2, color3, 2.5f, antialiased: true);
		Font fontBold = Type1419_p.FontBold;
		if (!flag)
		{
			DrawString(fontBold, rect.Position + new Vector2(8f, 22f), Type870_c.Method6855_b("Tahan..."), HorizontalAlignment.Left, -1f, 18, new Color(color3, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
		else if (item.Dead)
		{
			DrawString(fontBold, rect.Position + new Vector2(8f, 22f), "0 V", HorizontalAlignment.Left, -1f, 20, color3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
		else if (num >= 1)
		{
			string text = Type870_c.Method6859_A("Riak {0} Vpp · batas {1}", TearHud.Method13546_a(item.Ripple), TearHud.Method13546_a(0.34f));
			DrawRect(new Rect2(rect.Position, new Vector2(rect.Size.X, 28f)), new Color(0.04f, 0.12f, 0.08f, 0.85f));
			DrawString(fontBold, rect.Position + new Vector2(8f, 21f), text, HorizontalAlignment.Left, -1f, 19, color3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
		if (flag && num >= 2 && !item.Dead)
		{
			Method13613_A(new Vector2(rect.End.X - 58f, rect.End.Y - 24f), item.Bad ? Type870_c.Method6855_b("KERING") : Type870_c.Method6855_b("BAGUS"), item.Bad ? Type1419_p.field13948_g : Type1419_p.field13946_f, Type1419_p.field13955_K);
		}
		DrawLine(new Vector2(Mathf.Clamp(center.X, rect.Position.X, rect.End.X), (rect.Position.Y > center.Y) ? (rect.Position.Y - 8f) : (rect.End.Y + 8f)), center, new Color(0.3f, 0.33f, 0.37f), 3f, antialiased: true);
	}

	public override void _Draw()
	{
		TearScene tearScene = field13397_A?.Scene;
		if (tearScene == null || !GodotObject.IsInstanceValid(tearScene) || tearScene.State == null || tearScene.Camera == null)
		{
			return;
		}
		TearScene.Type1371_A hovered = tearScene.Hovered;
		if (hovered != null && !field13397_A.CardUp && tearScene.Dropping == null)
		{
			string text = Type870_c.Method6855_b(hovered.field13531_A.Name);
			if (tearScene.State.Off.Contains(hovered.Node))
			{
				text = Type870_c.Method6859_A("{0}: pasang lagi", text);
			}
			Method13613_A(tearScene.Pointer + new Vector2(0f, -38f), text, new Color(0.08f, 0.09f, 0.12f, 0.92f), Type1419_p.field13956_k, 20);
		}
		(TearScene.Type1371_A, string, bool, float) reading = tearScene.Reading;
		if (reading.Item1 != null && reading.Item4 > 0f)
		{
			Rect2 rect = tearScene.Method13689_A(reading.Item1);
			Method13613_A(new Vector2(rect.GetCenter().X, rect.Position.Y - 24f), reading.Item2, reading.Item3 ? Type1419_p.field13946_f : Type1419_p.field13948_g, Type1419_p.field13955_K, 24);
		}
		TearScene.Type1371_A rubOn = tearScene.RubOn;
		if (rubOn != null)
		{
			(float Clean, float Over) tuple = tearScene.Method13740_f(rubOn);
			float item = tuple.Clean;
			float item2 = tuple.Over;
			Vector2 vector = tearScene.Method13689_A(rubOn, 60f).GetCenter() + new Vector2(0f, -70f);
			Method13622_A(vector, 30f, item, (item >= 1f) ? Type1419_p.field13945_F : Type1419_p.field13943_E);
			if (item2 > 0f)
			{
				Method13622_A(vector, 30f, item2, Type1419_p.field13947_G);
			}
			Type1419_p.Method14093_A(this, Type1419_p.FontBold, (!(item >= 1f)) ? Type1077_y.Method10146_B(item) : ((item2 > 0.05f) ? Type870_c.Method6855_b("STOP") : Type870_c.Method6855_b("BERSIH")), vector + new Vector2(0f, 52f), 20, Type1419_p.field13956_k);
		}
		TearScene.Type1371_A holdOn = tearScene.HoldOn;
		if (holdOn != null && tearScene.Hold >= 0f)
		{
			Vector2 vector2 = tearScene.Method13689_A(holdOn).GetCenter() + new Vector2(0f, -74f);
			var (num, num2) = tearScene.HoldZone;
			DrawArc(vector2, 34f, 0f, (float)Math.PI * 2f, 48, new Color(0f, 0f, 0f, 0.55f), 16f, antialiased: true);
			DrawArc(vector2, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * num, -(float)Math.PI / 2f + (float)Math.PI * 2f * num2, 24, new Color(Type1419_p.field13945_F, 0.85f), 12f, antialiased: true);
			float s = -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Clamp(tearScene.Hold, 0f, 1f);
			DrawLine(vector2 + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * 22f, vector2 + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * 46f, Type1419_p.field13955_K, 5f, antialiased: true);
			Type1419_p.Method14093_A(this, Type1419_p.FontBold, Type870_c.Method6855_b("Lepas di hijau"), vector2 + new Vector2(0f, 62f), 20, Type1419_p.field13956_k);
		}
		TearScene.Type1373_B dropping = tearScene.Dropping;
		if (dropping != null && dropping.field13555_B)
		{
			Vector2 center = tearScene.Method13689_A(dropping.field13550_A, 60f).GetCenter();
			float num3 = tearScene.DropTolerance * (float)Math.PI;
			float num4 = tearScene.DropLimit * (float)Math.PI;
			(float Mark, float Stripe) dropAngles = tearScene.DropAngles;
			float item3 = dropAngles.Mark;
			float item4 = dropAngles.Stripe;
			Vector2 vector3 = new Vector2(Mathf.Clamp(center.X, 100f, base.Size.X - 100f), Mathf.Max(center.Y - 150f, 170f));
			DrawArc(vector3, 46f, 0f, (float)Math.PI * 2f, 56, new Color(0f, 0f, 0f, 0.62f), 24f, antialiased: true);
			DrawArc(vector3, 46f, item3 + num4, item3 + (float)Math.PI * 2f - num4, 40, new Color(Type1419_p.field13947_G, 0.6f), 16f, antialiased: true);
			DrawArc(vector3, 46f, item3 - num4, item3 + num4, 40, new Color(Type1419_p.field13943_E, 0.45f), 16f, antialiased: true);
			DrawArc(vector3, 46f, item3 - num3, item3 + num3, 20, Type1419_p.field13945_F, 16f, antialiased: true);
			Vector2 vector4 = Vector2.FromAngle(item4);
			DrawLine(vector3 + vector4 * 12f, vector3 + vector4 * 60f, Type1419_p.field13955_K, 8f, antialiased: true);
			DrawCircle(vector3, 9f, Type1419_p.field13955_K);
			Method13613_A(vector3 + Vector2.FromAngle(item3) * 80f, "−", Type1419_p.field13955_K, Type1419_p.field13939_C, 26);
			Method13613_A(vector3 + new Vector2(0f, -84f), Type870_c.Method6855_b("Garis putih ke tanda minus"), new Color(0.08f, 0.09f, 0.12f, 0.92f), Type1419_p.field13956_k, 20);
		}
		else
		{
			TearScene.Type1373_B dropping2 = tearScene.Dropping;
			if (dropping2 != null)
			{
				Vector2 center2 = tearScene.Method13689_A(dropping2.field13550_A, 60f).GetCenter();
				float num5 = 260f;
				float dropTolerance = tearScene.DropTolerance;
				Rect2 rect2 = new Rect2(center2 + new Vector2((0f - num5) * 0.5f, 84f), new Vector2(num5, 18f));
				rect2.Position = new Vector2(Mathf.Clamp(rect2.Position.X, 12f, base.Size.X - num5 - 12f), Mathf.Min(rect2.Position.Y, base.Size.Y - 220f));
				DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.6f), 9), rect2.Grow(5f));
				DrawStyleBox(Type1419_p.Method14062_A(new Color(Type1419_p.field13943_E, 0.35f), 6), new Rect2(rect2.Position + new Vector2(num5 * 0.13999999f, 0f), new Vector2(num5 * 0.72f, rect2.Size.Y)));
				DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13945_F, 6), new Rect2(rect2.Position + new Vector2(num5 * 0.5f * (1f - dropTolerance), 0f), new Vector2(num5 * dropTolerance, rect2.Size.Y)));
				float x = rect2.Position.X + num5 * 0.5f * (1f + tearScene.DropOffset);
				DrawLine(new Vector2(x, rect2.Position.Y - 8f), new Vector2(x, rect2.End.Y + 8f), Type1419_p.field13955_K, 6f, antialiased: true);
			}
		}
		TearScene.Type1376_C tuning = tearScene.Tuning;
		if (tuning != null && !tuning.field13573_a && !tuning.field13572_A && !field13397_A.CardUp && (Type841_x.Sim?.TearHints ?? 1) >= 2)
		{
			Vector2 vector5 = tearScene.Method13803_E(tuning.field13567_A);
			Vector2 tuneDir = tearScene.TuneDir;
			Vector2 vector6 = new Vector2(0f - tuneDir.Y, tuneDir.X);
			if (vector6.Y > 0f || (Mathf.IsZeroApprox(vector6.Y) && vector6.X > 0f))
			{
				vector6 = -vector6;
			}
			Vector2 vector7 = vector5 + vector6 * 20f;
			DrawColoredPolygon(color: new Color(Type1419_p.field13945_F.Lightened(0.2f), 0.75f + 0.25f * Mathf.Sin((float)Time.GetTicksMsec() / 160f)), points: new Vector2[3]
			{
				vector7,
				vector7 + vector6 * 22f + tuneDir * 13f,
				vector7 + vector6 * 22f - tuneDir * 13f
			});
			Method13613_A(vector7 + vector6 * 40f, Type870_c.Method6855_b("Siaran"), Type1419_p.field13946_f, Type1419_p.field13955_K, 20);
		}
		TearScene.Type1371_A item5 = tearScene.Scoped.On;
		if (item5 != null && !field13397_A.CardUp)
		{
			Method13623_A(tearScene, item5);
		}
		int num6 = Type841_x.Sim?.TearHints ?? 1;
		TearScene.Type1376_C tuning2 = tearScene.Tuning;
		if (tuning2 != null && !tuning2.field13573_a && tuning2.field13574_B && !field13397_A.CardUp && num6 >= 1)
		{
			Rect2 holdTrack = field13397_A.HoldTrack;
			DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.62f), 10), holdTrack.Grow(7f));
			DrawStyleBox(Type1419_p.Method14062_A(new Color(0.32f, 0.35f, 0.4f), 6), holdTrack);
			if (num6 >= 2 && !tuning2.field13572_A)
			{
				float num7 = tearScene.TuneLock * holdTrack.Size.X;
				Rect2 rect3 = new Rect2(field13397_A.Method13540_A(tuning2.field13567_A).X - num7, holdTrack.Position.Y, num7 * 2f, holdTrack.Size.Y);
				DrawStyleBox(Type1419_p.Method14062_A(new Color(Type1419_p.field13945_F.Lightened(0.15f), 0.75f + 0.25f * Mathf.Sin((float)Time.GetTicksMsec() / 160f)), 6), rect3);
				Method13613_A(new Vector2(rect3.GetCenter().X, holdTrack.End.Y + 24f), Type870_c.Method6855_b("Diam di sini"), Type1419_p.field13946_f, Type1419_p.field13955_K, 18);
			}
			Vector2 vector8 = field13397_A.Method13540_A(tearScene.Dial);
			DrawCircle(vector8, 15f, new Color(0f, 0f, 0f, 0.7f));
			DrawCircle(vector8, 11f, Type1419_p.field13955_K);
			DrawLine(vector8 + new Vector2(0f, -9f), vector8 + new Vector2(0f, 2f), Type1419_p.field13939_C, 3f, antialiased: true);
			Method13613_A(new Vector2(holdTrack.Position.X - 62f, holdTrack.GetCenter().Y), "V-HOLD", new Color(0.08f, 0.09f, 0.12f, 0.92f), Type1419_p.field13956_k, 18);
		}
		if (tearScene.Def.Discharge != null && num6 >= 1 && !field13397_A.CardUp && !tearScene.Testing)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.TearCharged && tearScene.Pieces.TryGetValue(tearScene.Def.Discharge, out var value) && tearScene.Method13688_B(value))
			{
				Rect2 rect4 = tearScene.Method13689_A(value);
				float a = 0.78f + 0.22f * Mathf.Sin((float)Time.GetTicksMsec() / 130f);
				Vector2 vector9 = new Vector2(rect4.GetCenter().X, rect4.Position.Y - 26f);
				Method13613_A(vector9, Type870_c.Method6855_b("BERMUATAN"), new Color(Type1419_p.field13948_g, a), Type1419_p.field13955_K, 20);
				Method13621_A(vector9 + new Vector2(0f, 16f), rect4.GetCenter(), new Color(Type1419_p.field13943_E, a), 3f, 7);
			}
		}
		TearScene.Type1374_b working = tearScene.Working;
		if (working != null && !field13397_A.CardUp && tearScene.LegsReady)
		{
			Method13620_A(tearScene, working, num6);
		}
		TearScene.Type1371_A item6 = tearScene.Spark.On;
		if (item6 != null && tearScene.Spark.Left > 0f)
		{
			Vector2 center3 = tearScene.Method13689_A(item6).GetCenter();
			float num8 = Mathf.Clamp(tearScene.Spark.Left / (tearScene.Spark.Shock ? 0.55f : 0.32f), 0f, 1f);
			if (tearScene.Spark.Shock)
			{
				DrawRect(new Rect2(Vector2.Zero, base.Size), new Color(0.78f, 0.88f, 1f, 0.5f * num8 * num8));
			}
			RandomNumberGenerator randomNumberGenerator = new RandomNumberGenerator
			{
				Seed = Time.GetTicksMsec() / 45
			};
			int num9 = (tearScene.Spark.Shock ? 9 : 6);
			for (int i = 0; i < num9; i++)
			{
				float angle = (float)Math.PI * 2f * (float)i / (float)num9 + randomNumberGenerator.RandfRange(-0.3f, 0.3f);
				float num10 = (tearScene.Spark.Shock ? 150f : 70f) * randomNumberGenerator.RandfRange(0.5f, 1f);
				Method13621_A(center3, center3 + Vector2.FromAngle(angle) * num10, new Color(0.86f, 0.93f, 1f, num8), tearScene.Spark.Shock ? 4f : 3f, 5, randomNumberGenerator);
			}
			DrawCircle(center3, (tearScene.Spark.Shock ? 26f : 16f) * num8, new Color(1f, 1f, 1f, 0.85f * num8));
		}
		foreach (var grade in field13397_A.Grades)
		{
			float num11 = grade.Age / 1.3f;
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, grade.Text, grade.At + new Vector2(0f, -40f - 60f * num11), 34, new Color(grade.Color.Lightened(0.15f), 1f - num11 * num11));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type1366_A.field13400_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "back", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "ink", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13401_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "halfA", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "halfB", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13402_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13403_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "down", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "melting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13404_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "melting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13405_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "melting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13406_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "held", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13407_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "joints", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "rng", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RandomNumberGenerator"), exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13408_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1366_A.field13409_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1366_A.field13400_A && P_1.Count == 5)
		{
			Method13613_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13401_a && P_1.Count == 5)
		{
			Method13614_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13402_B && P_1.Count == 4)
		{
			Method13615_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13403_b && P_1.Count == 4)
		{
			Method13616_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13404_C && P_1.Count == 2)
		{
			Method13617_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13405_c && P_1.Count == 2)
		{
			Method13618_a(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13406_D && P_1.Count == 4)
		{
			Method13619_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13407_d && P_1.Count == 6)
		{
			Method13621_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]), VariantUtils.ConvertTo<RandomNumberGenerator>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13408_E && P_1.Count == 5)
		{
			Method13622_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1366_A.field13409_e && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1366_A.field13400_A)
		{
			return true;
		}
		if (method == Type1366_A.field13401_a)
		{
			return true;
		}
		if (method == Type1366_A.field13402_B)
		{
			return true;
		}
		if (method == Type1366_A.field13403_b)
		{
			return true;
		}
		if (method == Type1366_A.field13404_C)
		{
			return true;
		}
		if (method == Type1366_A.field13405_c)
		{
			return true;
		}
		if (method == Type1366_A.field13406_D)
		{
			return true;
		}
		if (method == Type1366_A.field13407_d)
		{
			return true;
		}
		if (method == Type1366_A.field13408_E)
		{
			return true;
		}
		if (method == Type1366_A.field13409_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1367_a.field13410_A)
		{
			value = VariantUtils.CreateFrom(in field13397_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1367_a.field13410_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}
}
