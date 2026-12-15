using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1472_V : Control
{
	public enum Kind
	{
		None,
		Money,
		Clock,
		Star,
		Wrench,
		Cart,
		ArrowUp,
		ArrowRight,
		Pause,
		Play,
		Fast,
		Gear,
		Check,
		Cross,
		Warning,
		Person,
		Box,
		Bell,
		Calendar,
		FaceHappy,
		FaceMeh,
		FaceAngry,
		Door,
		List,
		Home,
		Heart,
		Bolt,
		Lock,
		Coin,
		Info,
		Recenter,
		Monitor,
		Video,
		Cloud,
		Trophy,
		Google
	}

	public class Type1474_a : MethodName
	{
		public static readonly StringName field14229_A = "_Ready";

		public static readonly StringName field14230_a = "_Draw";

		public static readonly StringName field14231_B = "StarPoints";

		public static readonly StringName field14232_b = "DrawIcon";
	}

	public class Type1475_B : PropertyName
	{
		public static readonly StringName field14233_A = "Icon";

		public static readonly StringName field14234_a = "Color";

		public static readonly StringName field14235_B = "IconSize";
	}

	public class Type1476_b : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1477_C
	{
		public Rect2 field14236_A;
	}

	public Kind field14189_A = Kind.Star;

	public Color field14190_A = Type1419_p.field13939_C;

	public float field14191_A = 32f;

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field14191_A, field14191_A);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Method14352_A(this, field14189_A, new Rect2(Vector2.Zero, base.Size), field14190_A);
	}

	public static Vector2[] Method14351_A(Vector2 P_0, float P_1)
	{
		Vector2[] array = new Vector2[10];
		for (int i = 0; i < 10; i++)
		{
			float s = -(float)Math.PI / 2f + (float)Math.PI * 2f * (float)i / 10f;
			float num = ((i % 2 == 0) ? P_1 : (P_1 * 0.46f));
			array[i] = P_0 + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * num;
		}
		return array;
	}

	public static void Method14352_A(CanvasItem P_0, Kind P_1, Rect2 P_2, Color P_3)
	{
		Type1477_C type1477_C = default(Type1477_C);
		type1477_C.field14236_A = P_2;
		float num = Mathf.Min(type1477_C.field14236_A.Size.X, type1477_C.field14236_A.Size.Y);
		float num2 = Mathf.Max(2f, num * 0.11f);
		Vector2 center = type1477_C.field14236_A.GetCenter();
		Color color5;
		Color color6;
		switch (P_1)
		{
		case Kind.Money:
			P_0.DrawStyleBox(Type1419_p.Method14062_A(new Color("#3E9E57"), (int)(num * 0.12f)), new Rect2(Method14363_A(0.02f, 0.2f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.96f, type1477_C.field14236_A.Size.Y * 0.6f)));
			P_0.DrawCircle(center, num * 0.19f, new Color("#DDF2D6"));
			Type1419_p.Method14093_A(P_0, Type1419_p.FontHeavy, "$", center, (int)(num * 0.34f), new Color("#2B7A40"));
			break;
		case Kind.Coin:
			P_0.DrawCircle(center, num * 0.46f, Type1419_p.field13944_e);
			P_0.DrawCircle(center, num * 0.37f, Type1419_p.field13943_E);
			Type1419_p.Method14093_A(P_0, Type1419_p.FontHeavy, "Rp", center, (int)(num * 0.34f), Type1419_p.field13944_e.Darkened(0.25f));
			break;
		case Kind.Clock:
			P_0.DrawArc(center, num * 0.42f, 0f, (float)Math.PI * 2f, 40, P_3, num2, antialiased: true);
			P_0.DrawLine(center, center + new Vector2(0f, (0f - num) * 0.27f), P_3, num2, antialiased: true);
			P_0.DrawLine(center, center + new Vector2(num * 0.2f, num * 0.06f), P_3, num2, antialiased: true);
			break;
		case Kind.Star:
			P_0.DrawColoredPolygon(Method14351_A(center, num * 0.5f), P_3);
			break;
		case Kind.Wrench:
			P_0.DrawLine(Method14363_A(0.2f, 0.82f, ref type1477_C), Method14363_A(0.66f, 0.36f, ref type1477_C), P_3, num2 * 1.5f, antialiased: true);
			P_0.DrawArc(Method14363_A(0.72f, 0.28f, ref type1477_C), num * 0.2f, Mathf.DegToRad(-20f), Mathf.DegToRad(250f), 20, P_3, num2 * 1.3f, antialiased: true);
			P_0.DrawCircle(Method14363_A(0.2f, 0.82f, ref type1477_C), num2 * 0.9f, P_3);
			break;
		case Kind.Cart:
			P_0.DrawPolyline(new Vector2[6]
			{
				Method14363_A(0.04f, 0.18f, ref type1477_C),
				Method14363_A(0.2f, 0.18f, ref type1477_C),
				Method14363_A(0.32f, 0.66f, ref type1477_C),
				Method14363_A(0.84f, 0.66f, ref type1477_C),
				Method14363_A(0.94f, 0.3f, ref type1477_C),
				Method14363_A(0.24f, 0.3f, ref type1477_C)
			}, P_3, num2, antialiased: true);
			P_0.DrawCircle(Method14363_A(0.38f, 0.84f, ref type1477_C), num * 0.075f, P_3);
			P_0.DrawCircle(Method14363_A(0.78f, 0.84f, ref type1477_C), num * 0.075f, P_3);
			break;
		case Kind.ArrowUp:
			P_0.DrawColoredPolygon(new Vector2[7]
			{
				Method14363_A(0.5f, 0.06f, ref type1477_C),
				Method14363_A(0.92f, 0.5f, ref type1477_C),
				Method14363_A(0.66f, 0.5f, ref type1477_C),
				Method14363_A(0.66f, 0.94f, ref type1477_C),
				Method14363_A(0.34f, 0.94f, ref type1477_C),
				Method14363_A(0.34f, 0.5f, ref type1477_C),
				Method14363_A(0.08f, 0.5f, ref type1477_C)
			}, P_3);
			break;
		case Kind.ArrowRight:
			P_0.DrawColoredPolygon(new Vector2[7]
			{
				Method14363_A(0.94f, 0.5f, ref type1477_C),
				Method14363_A(0.5f, 0.92f, ref type1477_C),
				Method14363_A(0.5f, 0.66f, ref type1477_C),
				Method14363_A(0.06f, 0.66f, ref type1477_C),
				Method14363_A(0.06f, 0.34f, ref type1477_C),
				Method14363_A(0.5f, 0.34f, ref type1477_C),
				Method14363_A(0.5f, 0.08f, ref type1477_C)
			}, P_3);
			break;
		case Kind.Pause:
			P_0.DrawRect(new Rect2(Method14363_A(0.2f, 0.14f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.22f, type1477_C.field14236_A.Size.Y * 0.72f)), P_3);
			P_0.DrawRect(new Rect2(Method14363_A(0.58f, 0.14f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.22f, type1477_C.field14236_A.Size.Y * 0.72f)), P_3);
			break;
		case Kind.Play:
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.22f, 0.1f, ref type1477_C),
				Method14363_A(0.88f, 0.5f, ref type1477_C),
				Method14363_A(0.22f, 0.9f, ref type1477_C)
			}, P_3);
			break;
		case Kind.Fast:
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.06f, 0.14f, ref type1477_C),
				Method14363_A(0.5f, 0.5f, ref type1477_C),
				Method14363_A(0.06f, 0.86f, ref type1477_C)
			}, P_3);
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.5f, 0.14f, ref type1477_C),
				Method14363_A(0.94f, 0.5f, ref type1477_C),
				Method14363_A(0.5f, 0.86f, ref type1477_C)
			}, P_3);
			break;
		case Kind.Gear:
		{
			for (int k = 0; k < 8; k++)
			{
				float s = (float)Math.PI * 2f * (float)k / 8f;
				Vector2 vector4 = new Vector2(Mathf.Cos(s), Mathf.Sin(s));
				P_0.DrawLine(center + vector4 * num * 0.3f, center + vector4 * num * 0.48f, P_3, num2 * 1.5f);
			}
			P_0.DrawArc(center, num * 0.26f, 0f, (float)Math.PI * 2f, 28, P_3, num2 * 1.4f, antialiased: true);
			break;
		}
		case Kind.Check:
			P_0.DrawPolyline(new Vector2[3]
			{
				Method14363_A(0.1f, 0.54f, ref type1477_C),
				Method14363_A(0.4f, 0.82f, ref type1477_C),
				Method14363_A(0.92f, 0.2f, ref type1477_C)
			}, P_3, num2 * 1.6f, antialiased: true);
			break;
		case Kind.Cross:
			P_0.DrawLine(Method14363_A(0.16f, 0.16f, ref type1477_C), Method14363_A(0.84f, 0.84f, ref type1477_C), P_3, num2 * 1.6f, antialiased: true);
			P_0.DrawLine(Method14363_A(0.84f, 0.16f, ref type1477_C), Method14363_A(0.16f, 0.84f, ref type1477_C), P_3, num2 * 1.6f, antialiased: true);
			break;
		case Kind.Warning:
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.5f, 0.04f, ref type1477_C),
				Method14363_A(0.98f, 0.92f, ref type1477_C),
				Method14363_A(0.02f, 0.92f, ref type1477_C)
			}, P_3);
			P_0.DrawLine(Method14363_A(0.5f, 0.36f, ref type1477_C), Method14363_A(0.5f, 0.64f, ref type1477_C), Type1419_p.field13939_C, num2 * 1.2f, antialiased: true);
			P_0.DrawCircle(Method14363_A(0.5f, 0.79f, ref type1477_C), num2 * 0.7f, Type1419_p.field13939_C);
			break;
		case Kind.Person:
			P_0.DrawCircle(Method14363_A(0.5f, 0.28f, ref type1477_C), num * 0.2f, P_3);
			P_0.DrawColoredPolygon(new Vector2[6]
			{
				Method14363_A(0.12f, 0.96f, ref type1477_C),
				Method14363_A(0.2f, 0.62f, ref type1477_C),
				Method14363_A(0.36f, 0.52f, ref type1477_C),
				Method14363_A(0.64f, 0.52f, ref type1477_C),
				Method14363_A(0.8f, 0.62f, ref type1477_C),
				Method14363_A(0.88f, 0.96f, ref type1477_C)
			}, P_3);
			break;
		case Kind.Box:
			P_0.DrawColoredPolygon(new Vector2[4]
			{
				Method14363_A(0.5f, 0.06f, ref type1477_C),
				Method14363_A(0.94f, 0.28f, ref type1477_C),
				Method14363_A(0.5f, 0.5f, ref type1477_C),
				Method14363_A(0.06f, 0.28f, ref type1477_C)
			}, P_3);
			P_0.DrawColoredPolygon(new Vector2[4]
			{
				Method14363_A(0.06f, 0.36f, ref type1477_C),
				Method14363_A(0.46f, 0.56f, ref type1477_C),
				Method14363_A(0.46f, 0.96f, ref type1477_C),
				Method14363_A(0.06f, 0.74f, ref type1477_C)
			}, P_3.Darkened(0.12f));
			P_0.DrawColoredPolygon(new Vector2[4]
			{
				Method14363_A(0.94f, 0.36f, ref type1477_C),
				Method14363_A(0.54f, 0.56f, ref type1477_C),
				Method14363_A(0.54f, 0.96f, ref type1477_C),
				Method14363_A(0.94f, 0.74f, ref type1477_C)
			}, P_3.Darkened(0.25f));
			break;
		case Kind.Bell:
			P_0.DrawColoredPolygon(new Vector2[7]
			{
				Method14363_A(0.5f, 0.1f, ref type1477_C),
				Method14363_A(0.72f, 0.24f, ref type1477_C),
				Method14363_A(0.78f, 0.62f, ref type1477_C),
				Method14363_A(0.92f, 0.78f, ref type1477_C),
				Method14363_A(0.08f, 0.78f, ref type1477_C),
				Method14363_A(0.22f, 0.62f, ref type1477_C),
				Method14363_A(0.28f, 0.24f, ref type1477_C)
			}, P_3);
			P_0.DrawCircle(Method14363_A(0.5f, 0.88f, ref type1477_C), num * 0.09f, P_3);
			break;
		case Kind.Calendar:
			P_0.DrawStyleBox(Type1419_p.Method14062_A(P_3, (int)(num * 0.1f)), new Rect2(Method14363_A(0.08f, 0.16f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.84f, type1477_C.field14236_A.Size.Y * 0.78f)));
			P_0.DrawRect(new Rect2(Method14363_A(0.16f, 0.42f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.68f, type1477_C.field14236_A.Size.Y * 0.44f)), Type1419_p.field13936_a);
			P_0.DrawLine(Method14363_A(0.3f, 0.06f, ref type1477_C), Method14363_A(0.3f, 0.26f, ref type1477_C), P_3, num2, antialiased: true);
			P_0.DrawLine(Method14363_A(0.7f, 0.06f, ref type1477_C), Method14363_A(0.7f, 0.26f, ref type1477_C), P_3, num2, antialiased: true);
			break;
		case Kind.FaceAngry:
			color5 = Type1419_p.field13947_G;
			goto IL_0d35;
		case Kind.FaceMeh:
			color5 = Type1419_p.field13943_E;
			goto IL_0d35;
		case Kind.FaceHappy:
			color5 = Type1419_p.field13945_F;
			goto IL_0d35;
		case Kind.Door:
			P_0.DrawStyleBox(Type1419_p.Method14062_A(P_3, (int)(num * 0.06f)), new Rect2(Method14363_A(0.22f, 0.06f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.56f, type1477_C.field14236_A.Size.Y * 0.88f)));
			P_0.DrawCircle(Method14363_A(0.66f, 0.52f, ref type1477_C), num * 0.05f, Type1419_p.field13936_a);
			break;
		case Kind.List:
		{
			for (int j = 0; j < 3; j++)
			{
				float num8 = 0.24f + (float)j * 0.26f;
				P_0.DrawCircle(Method14363_A(0.14f, num8, ref type1477_C), num2 * 0.75f, P_3);
				P_0.DrawLine(Method14363_A(0.3f, num8, ref type1477_C), Method14363_A(0.92f, num8, ref type1477_C), P_3, num2, antialiased: true);
			}
			break;
		}
		case Kind.Home:
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.5f, 0.06f, ref type1477_C),
				Method14363_A(0.96f, 0.48f, ref type1477_C),
				Method14363_A(0.04f, 0.48f, ref type1477_C)
			}, P_3);
			P_0.DrawRect(new Rect2(Method14363_A(0.18f, 0.48f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.64f, type1477_C.field14236_A.Size.Y * 0.44f)), P_3);
			P_0.DrawRect(new Rect2(Method14363_A(0.42f, 0.62f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.16f, type1477_C.field14236_A.Size.Y * 0.3f)), Type1419_p.field13936_a);
			break;
		case Kind.Recenter:
		{
			float num5 = num * 0.34f;
			float num6 = Mathf.DegToRad(-20f);
			float startAngle = Mathf.DegToRad(-290f);
			P_0.DrawArc(center, num5, startAngle, num6, 28, P_3, num2 * 1.6f, antialiased: true);
			Vector2 vector = center + new Vector2(Mathf.Cos(num6), Mathf.Sin(num6)) * num5;
			Vector2 vector2 = new Vector2(0f - Mathf.Sin(num6), Mathf.Cos(num6));
			Vector2 vector3 = new Vector2(Mathf.Cos(num6), Mathf.Sin(num6));
			float num7 = num * 0.2f;
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				vector + vector2 * num7,
				vector - vector2 * num7 * 0.35f + vector3 * num7,
				vector - vector2 * num7 * 0.35f - vector3 * num7
			}, P_3);
			break;
		}
		case Kind.Google:
		{
			float num3 = num * 0.5f;
			float num4 = num3 * 0.42f;
			float radius = num3 - num4 * 0.5f;
			Color color = new Color("#EA4335");
			Color color2 = new Color("#FBBC05");
			Color color3 = new Color("#34A853");
			Color color4 = new Color("#4285F4");
			P_0.DrawArc(center, radius, Method14364_A(-46f), Method14364_A(30f), 16, color4, num4, antialiased: true);
			P_0.DrawArc(center, radius, Method14364_A(28f), Method14364_A(152f), 24, color3, num4, antialiased: true);
			P_0.DrawArc(center, radius, Method14364_A(150f), Method14364_A(212f), 16, color2, num4, antialiased: true);
			P_0.DrawArc(center, radius, Method14364_A(210f), Method14364_A(318f), 24, color, num4, antialiased: true);
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				center + new Vector2(num3 * 0.2f, (0f - num4) * 0.5f),
				center + new Vector2(num3 * 1.1f, (0f - num4) * 0.5f),
				center + new Vector2(num3 * 1.1f, (0f - num3) * 0.86f)
			}, Type1419_p.field13935_A);
			P_0.DrawRect(new Rect2(center.X, center.Y - num4 * 0.5f, num3 * 0.98f, num4), color4);
			break;
		}
		case Kind.Cloud:
			P_0.DrawCircle(Method14363_A(0.3f, 0.6f, ref type1477_C), num * 0.2f, P_3);
			P_0.DrawCircle(Method14363_A(0.52f, 0.44f, ref type1477_C), num * 0.27f, P_3);
			P_0.DrawCircle(Method14363_A(0.75f, 0.62f, ref type1477_C), num * 0.18f, P_3);
			P_0.DrawRect(new Rect2(Method14363_A(0.3f, 0.58f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.45f, type1477_C.field14236_A.Size.Y * 0.22f)), P_3);
			break;
		case Kind.Trophy:
			P_0.DrawColoredPolygon(new Vector2[6]
			{
				Method14363_A(0.24f, 0.1f, ref type1477_C),
				Method14363_A(0.76f, 0.1f, ref type1477_C),
				Method14363_A(0.7f, 0.44f, ref type1477_C),
				Method14363_A(0.58f, 0.6f, ref type1477_C),
				Method14363_A(0.42f, 0.6f, ref type1477_C),
				Method14363_A(0.3f, 0.44f, ref type1477_C)
			}, P_3);
			P_0.DrawArc(Method14363_A(0.25f, 0.26f, ref type1477_C), num * 0.15f, Mathf.DegToRad(90f), Mathf.DegToRad(270f), 14, P_3, num2 * 0.8f, antialiased: true);
			P_0.DrawArc(Method14363_A(0.75f, 0.26f, ref type1477_C), num * 0.15f, Mathf.DegToRad(-90f), Mathf.DegToRad(90f), 14, P_3, num2 * 0.8f, antialiased: true);
			P_0.DrawRect(new Rect2(Method14363_A(0.44f, 0.58f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.12f, type1477_C.field14236_A.Size.Y * 0.2f)), P_3);
			P_0.DrawRect(new Rect2(Method14363_A(0.27f, 0.78f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.46f, type1477_C.field14236_A.Size.Y * 0.11f)), P_3);
			break;
		case Kind.Heart:
			P_0.DrawCircle(Method14363_A(0.32f, 0.34f, ref type1477_C), num * 0.22f, P_3);
			P_0.DrawCircle(Method14363_A(0.68f, 0.34f, ref type1477_C), num * 0.22f, P_3);
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.1f, 0.44f, ref type1477_C),
				Method14363_A(0.9f, 0.44f, ref type1477_C),
				Method14363_A(0.5f, 0.92f, ref type1477_C)
			}, P_3);
			break;
		case Kind.Bolt:
			P_0.DrawColoredPolygon(new Vector2[6]
			{
				Method14363_A(0.6f, 0.02f, ref type1477_C),
				Method14363_A(0.18f, 0.56f, ref type1477_C),
				Method14363_A(0.46f, 0.56f, ref type1477_C),
				Method14363_A(0.38f, 0.98f, ref type1477_C),
				Method14363_A(0.84f, 0.4f, ref type1477_C),
				Method14363_A(0.54f, 0.4f, ref type1477_C)
			}, P_3);
			break;
		case Kind.Lock:
			P_0.DrawArc(Method14363_A(0.5f, 0.4f, ref type1477_C), num * 0.2f, (float)Math.PI, (float)Math.PI * 2f, 16, P_3, num2 * 1.2f, antialiased: true);
			P_0.DrawStyleBox(Type1419_p.Method14062_A(P_3, (int)(num * 0.08f)), new Rect2(Method14363_A(0.2f, 0.42f, ref type1477_C), new Vector2(type1477_C.field14236_A.Size.X * 0.6f, type1477_C.field14236_A.Size.Y * 0.5f)));
			break;
		case Kind.Info:
			P_0.DrawCircle(center, num * 0.46f, P_3);
			P_0.DrawCircle(Method14363_A(0.5f, 0.27f, ref type1477_C), num2 * 0.7f, Type1419_p.field13936_a);
			P_0.DrawLine(Method14363_A(0.5f, 0.42f, ref type1477_C), Method14363_A(0.5f, 0.76f, ref type1477_C), Type1419_p.field13936_a, num2 * 1.2f, antialiased: true);
			break;
		case Kind.Video:
		{
			Vector2[] array3 = new Vector2[5]
			{
				Method14363_A(0.06f, 0.16f, ref type1477_C),
				Method14363_A(0.94f, 0.16f, ref type1477_C),
				Method14363_A(0.94f, 0.84f, ref type1477_C),
				Method14363_A(0.06f, 0.84f, ref type1477_C),
				Method14363_A(0.06f, 0.16f, ref type1477_C)
			};
			P_0.DrawPolyline(array3, P_3, num2 * 1.15f, antialiased: true);
			Vector2[] array2 = array3;
			foreach (Vector2 position2 in array2)
			{
				P_0.DrawCircle(position2, num2 * 0.575f, P_3);
			}
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method14363_A(0.39f, 0.32f, ref type1477_C),
				Method14363_A(0.68f, 0.5f, ref type1477_C),
				Method14363_A(0.39f, 0.68f, ref type1477_C)
			}, P_3);
			break;
		}
		case Kind.Monitor:
			{
				Vector2[] array = new Vector2[5]
				{
					Method14363_A(0.07f, 0.12f, ref type1477_C),
					Method14363_A(0.93f, 0.12f, ref type1477_C),
					Method14363_A(0.93f, 0.68f, ref type1477_C),
					Method14363_A(0.07f, 0.68f, ref type1477_C),
					Method14363_A(0.07f, 0.12f, ref type1477_C)
				};
				P_0.DrawPolyline(array, P_3, num2 * 1.15f, antialiased: true);
				Vector2[] array2 = array;
				foreach (Vector2 position in array2)
				{
					P_0.DrawCircle(position, num2 * 0.575f, P_3);
				}
				P_0.DrawLine(Method14363_A(0.24f, 0.32f, ref type1477_C), Method14363_A(0.6f, 0.32f, ref type1477_C), P_3, num2 * 0.8f, antialiased: true);
				P_0.DrawLine(Method14363_A(0.24f, 0.48f, ref type1477_C), Method14363_A(0.76f, 0.48f, ref type1477_C), P_3, num2 * 0.8f, antialiased: true);
				P_0.DrawLine(Method14363_A(0.5f, 0.68f, ref type1477_C), Method14363_A(0.5f, 0.86f, ref type1477_C), P_3, num2 * 1.5f, antialiased: true);
				P_0.DrawLine(Method14363_A(0.28f, 0.89f, ref type1477_C), Method14363_A(0.72f, 0.89f, ref type1477_C), P_3, num2 * 1.15f, antialiased: true);
				P_0.DrawCircle(Method14363_A(0.28f, 0.89f, ref type1477_C), num2 * 0.575f, P_3);
				P_0.DrawCircle(Method14363_A(0.72f, 0.89f, ref type1477_C), num2 * 0.575f, P_3);
				break;
			}
			IL_0d35:
			color6 = color5;
			P_0.DrawCircle(center, num * 0.47f, color6.Darkened(0.3f));
			P_0.DrawCircle(center, num * 0.41f, color6);
			P_0.DrawCircle(Method14363_A(0.34f, 0.4f, ref type1477_C), num * 0.055f, Type1419_p.field13939_C);
			P_0.DrawCircle(Method14363_A(0.66f, 0.4f, ref type1477_C), num * 0.055f, Type1419_p.field13939_C);
			switch (P_1)
			{
			case Kind.FaceHappy:
				P_0.DrawArc(Method14363_A(0.5f, 0.52f, ref type1477_C), num * 0.2f, Mathf.DegToRad(20f), Mathf.DegToRad(160f), 14, Type1419_p.field13939_C, num2 * 0.8f, antialiased: true);
				break;
			case Kind.FaceMeh:
				P_0.DrawLine(Method14363_A(0.34f, 0.66f, ref type1477_C), Method14363_A(0.66f, 0.66f, ref type1477_C), Type1419_p.field13939_C, num2 * 0.8f, antialiased: true);
				break;
			default:
				P_0.DrawArc(Method14363_A(0.5f, 0.8f, ref type1477_C), num * 0.2f, Mathf.DegToRad(200f), Mathf.DegToRad(340f), 14, Type1419_p.field13939_C, num2 * 0.8f, antialiased: true);
				P_0.DrawLine(Method14363_A(0.24f, 0.26f, ref type1477_C), Method14363_A(0.42f, 0.34f, ref type1477_C), Type1419_p.field13939_C, num2 * 0.7f, antialiased: true);
				P_0.DrawLine(Method14363_A(0.76f, 0.26f, ref type1477_C), Method14363_A(0.58f, 0.34f, ref type1477_C), Type1419_p.field13939_C, num2 * 0.7f, antialiased: true);
				break;
			}
			break;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1474_a.field14229_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1474_a.field14230_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1474_a.field14231_B, new PropertyInfo(Variant.Type.PackedVector2Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1474_a.field14232_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Int, "k", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1474_a.field14229_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1474_a.field14230_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1474_a.field14231_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14351_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1474_a.field14232_b && P_1.Count == 4)
		{
			Method14352_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Kind>(in P_1[1]), VariantUtils.ConvertTo<Rect2>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14355_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1474_a.field14231_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14351_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1474_a.field14232_b && P_1.Count == 4)
		{
			Method14352_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Kind>(in P_1[1]), VariantUtils.ConvertTo<Rect2>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1474_a.field14229_A)
		{
			return true;
		}
		if (method == Type1474_a.field14230_a)
		{
			return true;
		}
		if (method == Type1474_a.field14231_B)
		{
			return true;
		}
		if (method == Type1474_a.field14232_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1475_B.field14233_A)
		{
			field14189_A = VariantUtils.ConvertTo<Kind>(in value);
			return true;
		}
		if (name == Type1475_B.field14234_a)
		{
			field14190_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1475_B.field14235_B)
		{
			field14191_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1475_B.field14233_A)
		{
			value = VariantUtils.CreateFrom(in field14189_A);
			return true;
		}
		if (name == Type1475_B.field14234_a)
		{
			value = VariantUtils.CreateFrom(in field14190_A);
			return true;
		}
		if (name == Type1475_B.field14235_B)
		{
			value = VariantUtils.CreateFrom(in field14191_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1475_B.field14233_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1475_B.field14234_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1475_B.field14235_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1475_B.field14233_A, Variant.From(in field14189_A));
		P_0.AddProperty(Type1475_B.field14234_a, Variant.From(in field14190_A));
		P_0.AddProperty(Type1475_B.field14235_B, Variant.From(in field14191_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1475_B.field14233_A, out var value))
		{
			field14189_A = value.As<Kind>();
		}
		if (P_0.TryGetProperty(Type1475_B.field14234_a, out var value2))
		{
			field14190_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type1475_B.field14235_B, out var value3))
		{
			field14191_A = value3.As<float>();
		}
	}

	[CompilerGenerated]
	private static Vector2 Method14363_A(float P_0, float P_1, ref Type1477_C P_2)
	{
		return P_2.field14236_A.Position + new Vector2(P_0 * P_2.field14236_A.Size.X, P_1 * P_2.field14236_A.Size.Y);
	}

	[CompilerGenerated]
	internal static float Method14364_A(float P_0)
	{
		return Mathf.DegToRad(P_0);
	}
}
