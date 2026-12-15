using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_b;
using Recovered_c;

namespace Recovered_D;

public class Type2058_S : Control
{
	public class Type2059_A : MethodName
	{
		public static readonly StringName field17297_A = "_Ready";

		public static readonly StringName field17298_a = "_Draw";

		public static readonly StringName field17299_B = "Glyph";
	}

	public class Type2060_a : PropertyName
	{
		public static readonly StringName field17300_A = "DeviceId";

		public static readonly StringName field17301_a = "IconSize";

		public static readonly StringName field17302_B = "Plate";

		public static readonly StringName field17303_b = "PlateColor";

		public static readonly StringName field17304_C = "ForceGlyph";

		public static readonly StringName field17305_c = "_tex";
	}

	public class Type2061_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2062_b
	{
		public Rect2 field17306_A;

		public float field17307_A;

		public CanvasItem field17308_A;

		public float field17309_a;
	}

	public string field17291_A;

	public float field17292_A = 64f;

	public bool field17293_A;

	public Color field17294_A = new Color(0f, 0f, 0f, 0.07f);

	public bool field17295_a;

	private Texture2D field17296_A;

	public Type2058_S()
	{
	}

	public Type2058_S(Type1089_C P_0, float P_1, bool P_2 = false)
	{
		field17291_A = P_0?.Id;
		field17292_A = P_1;
		field17293_A = P_2;
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field17292_A, field17292_A);
		base.MouseFilter = MouseFilterEnum.Ignore;
		field17296_A = (field17295_a ? null : Type1080_A.Method10170_b(Type1082_a.Method10204_a(field17291_A)?.Icon));
		base.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
	}

	public override void _Draw()
	{
		Method17902_A(this, field17291_A, field17296_A, new Rect2(Vector2.Zero, base.Size), field17293_A ? new Color?(field17294_A) : ((Color?)null));
	}

	public static void Method17902_A(CanvasItem P_0, string P_1, Texture2D P_2, Rect2 P_3, Color? P_4 = null, float P_5 = 1f)
	{
		float num = Mathf.Min(P_3.Size.X, P_3.Size.Y);
		Vector2 center = P_3.GetCenter();
		if (P_4.HasValue)
		{
			P_0.DrawCircle(center, num * 0.5f, P_4.Value);
		}
		if (P_2 != null)
		{
			Rect2 rect = new Rect2(center - new Vector2(num, num) * 0.5f, new Vector2(num, num));
			P_0.DrawTextureRect(P_2, rect, tile: false, new Color(1f, 1f, 1f, P_5));
		}
		else
		{
			Method17903_A(P_0, P_1, new Rect2(center - new Vector2(num, num) * 0.44f, new Vector2(num, num) * 0.88f), P_5);
		}
	}

	private static void Method17903_A(CanvasItem P_0, string P_1, Rect2 P_2, float P_3)
	{
		Type2062_b type2062_b = default(Type2062_b);
		type2062_b.field17306_A = P_2;
		type2062_b.field17307_A = P_3;
		type2062_b.field17308_A = P_0;
		type2062_b.field17309_a = Mathf.Min(type2062_b.field17306_A.Size.X, type2062_b.field17306_A.Size.Y);
		type2062_b.field17308_A.DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.12f * type2062_b.field17307_A), (int)(type2062_b.field17309_a * 0.06f)), new Rect2(Method17913_A(0.14f, 0.9f, ref type2062_b), new Vector2(type2062_b.field17306_A.Size.X * 0.72f, type2062_b.field17306_A.Size.Y * 0.07f)));
		switch (P_1)
		{
		case "hp":
			Method17915_A(0.27f, 0.04f, 0.46f, 0.9f, Method17914_A("#262C3A", ref type2062_b), 0.09f, ref type2062_b);
			Method17915_A(0.305f, 0.1f, 0.39f, 0.74f, Method17914_A("#5E97D6", ref type2062_b), 0.04f, ref type2062_b);
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[3]
			{
				Method17913_A(0.305f, 0.1f, ref type2062_b),
				Method17913_A(0.56f, 0.1f, ref type2062_b),
				Method17913_A(0.305f, 0.52f, ref type2062_b)
			}, new Color(1f, 1f, 1f, 0.2f * type2062_b.field17307_A));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.5f, 0.89f, ref type2062_b), type2062_b.field17309_a * 0.028f, Method17914_A("#8D97A8", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.5f, 0.07f, ref type2062_b), type2062_b.field17309_a * 0.014f, Method17914_A("#8D97A8", ref type2062_b));
			break;
		case "kipas":
		{
			Method17915_A(0.3f, 0.84f, 0.4f, 0.09f, Method17914_A("#39465C", ref type2062_b), 0.04f, ref type2062_b);
			type2062_b.field17308_A.DrawLine(Method17913_A(0.5f, 0.6f, ref type2062_b), Method17913_A(0.5f, 0.86f, ref type2062_b), Method17914_A("#7C8798", ref type2062_b), type2062_b.field17309_a * 0.07f, antialiased: true);
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.5f, 0.38f, ref type2062_b), type2062_b.field17309_a * 0.36f, Method17914_A("#39465C", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.5f, 0.38f, ref type2062_b), type2062_b.field17309_a * 0.31f, Method17914_A("#DCE6F2", ref type2062_b));
			for (int j = 0; j < 3; j++)
			{
				float s = (float)Math.PI * 2f * (float)j / 3f - 0.5f;
				Vector2 vector = new Vector2(Mathf.Cos(s), Mathf.Sin(s));
				Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
				Vector2 vector3 = Method17913_A(0.5f, 0.38f, ref type2062_b);
				type2062_b.field17308_A.DrawColoredPolygon(new Vector2[5]
				{
					vector3,
					vector3 + vector * type2062_b.field17309_a * 0.12f - vector2 * type2062_b.field17309_a * 0.1f,
					vector3 + vector * type2062_b.field17309_a * 0.28f - vector2 * type2062_b.field17309_a * 0.05f,
					vector3 + vector * type2062_b.field17309_a * 0.27f + vector2 * type2062_b.field17309_a * 0.09f,
					vector3 + vector * type2062_b.field17309_a * 0.1f + vector2 * type2062_b.field17309_a * 0.06f
				}, Method17914_A("#3F7FD9", ref type2062_b));
			}
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.5f, 0.38f, ref type2062_b), type2062_b.field17309_a * 0.07f, Method17914_A("#2B3547", ref type2062_b));
			type2062_b.field17308_A.DrawArc(Method17913_A(0.5f, 0.38f, ref type2062_b), type2062_b.field17309_a * 0.335f, 0f, (float)Math.PI * 2f, 40, Method17914_A("#2B3547", ref type2062_b), Mathf.Max(1.5f, type2062_b.field17309_a * 0.035f), antialiased: true);
			break;
		}
		case "setrika":
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[4]
			{
				Method17913_A(0.08f, 0.78f, ref type2062_b),
				Method17913_A(0.3f, 0.5f, ref type2062_b),
				Method17913_A(0.84f, 0.5f, ref type2062_b),
				Method17913_A(0.84f, 0.78f, ref type2062_b)
			}, Method17914_A("#3F7FD9", ref type2062_b));
			Method17915_A(0.06f, 0.76f, 0.8f, 0.08f, Method17914_A("#C9D1DC", ref type2062_b), 0.03f, ref type2062_b);
			type2062_b.field17308_A.DrawLine(Method17913_A(0.36f, 0.5f, ref type2062_b), Method17913_A(0.42f, 0.3f, ref type2062_b), Method17914_A("#2B3547", ref type2062_b), type2062_b.field17309_a * 0.07f, antialiased: true);
			type2062_b.field17308_A.DrawLine(Method17913_A(0.76f, 0.5f, ref type2062_b), Method17913_A(0.72f, 0.3f, ref type2062_b), Method17914_A("#2B3547", ref type2062_b), type2062_b.field17309_a * 0.07f, antialiased: true);
			type2062_b.field17308_A.DrawLine(Method17913_A(0.38f, 0.3f, ref type2062_b), Method17913_A(0.76f, 0.3f, ref type2062_b), Method17914_A("#2B3547", ref type2062_b), type2062_b.field17309_a * 0.1f, antialiased: true);
			type2062_b.field17308_A.DrawLine(Method17913_A(0.84f, 0.6f, ref type2062_b), Method17913_A(0.95f, 0.46f, ref type2062_b), Method17914_A("#7C8798", ref type2062_b), type2062_b.field17309_a * 0.045f, antialiased: true);
			break;
		case "ricecooker":
			Method17915_A(0.12f, 0.3f, 0.76f, 0.58f, Method17914_A("#F4EFE4", ref type2062_b), 0.14f, ref type2062_b);
			Method17915_A(0.12f, 0.2f, 0.76f, 0.24f, Method17914_A("#D8D2C6", ref type2062_b), 0.12f, ref type2062_b);
			Method17915_A(0.38f, 0.1f, 0.24f, 0.12f, Method17914_A("#39465C", ref type2062_b), 0.05f, ref type2062_b);
			Method17915_A(0.36f, 0.56f, 0.28f, 0.22f, Method17914_A("#C9C2B4", ref type2062_b), 0.04f, ref type2062_b);
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.44f, 0.67f, ref type2062_b), type2062_b.field17309_a * 0.035f, Method17914_A("#EE8F2B", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.56f, 0.67f, ref type2062_b), type2062_b.field17309_a * 0.035f, Method17914_A("#3FBF5F", ref type2062_b));
			type2062_b.field17308_A.DrawLine(Method17913_A(0.16f, 0.445f, ref type2062_b), Method17913_A(0.84f, 0.445f, ref type2062_b), Method17914_A("#B9B2A4", ref type2062_b), Mathf.Max(1.5f, type2062_b.field17309_a * 0.025f), antialiased: true);
			break;
		case "konsol":
			Method17915_A(0.08f, 0.3f, 0.84f, 0.4f, Method17914_A("#C9CED6", ref type2062_b), 0.07f, ref type2062_b);
			Method17915_A(0.08f, 0.56f, 0.84f, 0.14f, Method17914_A("#9099A6", ref type2062_b), 0.05f, ref type2062_b);
			Method17915_A(0.3f, 0.36f, 0.4f, 0.1f, Method17914_A("#39465C", ref type2062_b), 0.03f, ref type2062_b);
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.2f, 0.63f, ref type2062_b), type2062_b.field17309_a * 0.03f, Method17914_A("#DB3B30", ref type2062_b));
			Method17915_A(0.56f, 0.6f, 0.11f, 0.06f, Method17914_A("#39465C", ref type2062_b), 0.02f, ref type2062_b);
			Method17915_A(0.72f, 0.6f, 0.11f, 0.06f, Method17914_A("#39465C", ref type2062_b), 0.02f, ref type2062_b);
			Method17915_A(0.3f, 0.74f, 0.4f, 0.15f, Method17914_A("#39465C", ref type2062_b), 0.07f, ref type2062_b);
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.39f, 0.815f, ref type2062_b), type2062_b.field17309_a * 0.035f, Method17914_A("#C9CED6", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.6f, 0.8f, ref type2062_b), type2062_b.field17309_a * 0.022f, Method17914_A("#DB3B30", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.65f, 0.84f, ref type2062_b), type2062_b.field17309_a * 0.022f, Method17914_A("#F7C531", ref type2062_b));
			break;
		case "laptop":
			Method17915_A(0.16f, 0.14f, 0.68f, 0.5f, Method17914_A("#39465C", ref type2062_b), 0.05f, ref type2062_b);
			Method17915_A(0.2f, 0.18f, 0.6f, 0.4f, Method17914_A("#6FB1E8", ref type2062_b), 0.02f, ref type2062_b);
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[3]
			{
				Method17913_A(0.2f, 0.18f, ref type2062_b),
				Method17913_A(0.52f, 0.18f, ref type2062_b),
				Method17913_A(0.2f, 0.5f, ref type2062_b)
			}, new Color(1f, 1f, 1f, 0.2f * type2062_b.field17307_A));
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[4]
			{
				Method17913_A(0.16f, 0.64f, ref type2062_b),
				Method17913_A(0.84f, 0.64f, ref type2062_b),
				Method17913_A(0.96f, 0.84f, ref type2062_b),
				Method17913_A(0.04f, 0.84f, ref type2062_b)
			}, Method17914_A("#AEB6C2", ref type2062_b));
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[4]
			{
				Method17913_A(0.04f, 0.84f, ref type2062_b),
				Method17913_A(0.96f, 0.84f, ref type2062_b),
				Method17913_A(0.94f, 0.89f, ref type2062_b),
				Method17913_A(0.06f, 0.89f, ref type2062_b)
			}, Method17914_A("#7C8798", ref type2062_b));
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[4]
			{
				Method17913_A(0.4f, 0.74f, ref type2062_b),
				Method17913_A(0.6f, 0.74f, ref type2062_b),
				Method17913_A(0.63f, 0.81f, ref type2062_b),
				Method17913_A(0.37f, 0.81f, ref type2062_b)
			}, Method17914_A("#8D97A8", ref type2062_b));
			break;
		case "tv":
			Method17915_A(0.08f, 0.16f, 0.84f, 0.66f, Method17914_A("#8D8478", ref type2062_b), 0.08f, ref type2062_b);
			Method17915_A(0.14f, 0.22f, 0.56f, 0.52f, Method17914_A("#3A4A52", ref type2062_b), 0.1f, ref type2062_b);
			type2062_b.field17308_A.DrawColoredPolygon(new Vector2[3]
			{
				Method17913_A(0.16f, 0.24f, ref type2062_b),
				Method17913_A(0.44f, 0.24f, ref type2062_b),
				Method17913_A(0.16f, 0.56f, ref type2062_b)
			}, new Color(1f, 1f, 1f, 0.14f * type2062_b.field17307_A));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.81f, 0.34f, ref type2062_b), type2062_b.field17309_a * 0.045f, Method17914_A("#39465C", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.81f, 0.5f, ref type2062_b), type2062_b.field17309_a * 0.045f, Method17914_A("#39465C", ref type2062_b));
			Method17915_A(0.2f, 0.82f, 0.12f, 0.07f, Method17914_A("#5E564A", ref type2062_b), 0.02f, ref type2062_b);
			Method17915_A(0.68f, 0.82f, 0.12f, 0.07f, Method17914_A("#5E564A", ref type2062_b), 0.02f, ref type2062_b);
			break;
		case "boombox":
			Method17915_A(0.06f, 0.3f, 0.88f, 0.52f, Method17914_A("#39465C", ref type2062_b), 0.07f, ref type2062_b);
			type2062_b.field17308_A.DrawArc(Method17913_A(0.5f, 0.3f, ref type2062_b), type2062_b.field17309_a * 0.3f, (float)Math.PI, (float)Math.PI * 2f, 20, Method17914_A("#7C8798", ref type2062_b), Mathf.Max(2f, type2062_b.field17309_a * 0.05f), antialiased: true);
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.25f, 0.58f, ref type2062_b), type2062_b.field17309_a * 0.15f, Method17914_A("#1C2331", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.75f, 0.58f, ref type2062_b), type2062_b.field17309_a * 0.15f, Method17914_A("#1C2331", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.25f, 0.58f, ref type2062_b), type2062_b.field17309_a * 0.07f, Method17914_A("#7C8798", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.75f, 0.58f, ref type2062_b), type2062_b.field17309_a * 0.07f, Method17914_A("#7C8798", ref type2062_b));
			Method17915_A(0.41f, 0.4f, 0.18f, 0.16f, Method17914_A("#DCE6F2", ref type2062_b), 0.02f, ref type2062_b);
			break;
		case "radio":
		{
			Method17915_A(0.08f, 0.26f, 0.84f, 0.58f, Method17914_A("#7A4B2A", ref type2062_b), 0.08f, ref type2062_b);
			Method17915_A(0.14f, 0.34f, 0.4f, 0.42f, Method17914_A("#E3D4A6", ref type2062_b), 0.04f, ref type2062_b);
			for (int i = 0; i < 4; i++)
			{
				type2062_b.field17308_A.DrawLine(Method17913_A(0.18f, 0.42f + (float)i * 0.085f, ref type2062_b), Method17913_A(0.5f, 0.42f + (float)i * 0.085f, ref type2062_b), Method17914_A("#9A8F78", ref type2062_b), Mathf.Max(1.5f, type2062_b.field17309_a * 0.025f), antialiased: true);
			}
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.72f, 0.5f, ref type2062_b), type2062_b.field17309_a * 0.12f, Method17914_A("#F3E8C6", ref type2062_b));
			type2062_b.field17308_A.DrawLine(Method17913_A(0.72f, 0.5f, ref type2062_b), Method17913_A(0.78f, 0.43f, ref type2062_b), Method17914_A("#DB3B30", ref type2062_b), Mathf.Max(1.5f, type2062_b.field17309_a * 0.025f), antialiased: true);
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.64f, 0.74f, ref type2062_b), type2062_b.field17309_a * 0.035f, Method17914_A("#39465C", ref type2062_b));
			type2062_b.field17308_A.DrawCircle(Method17913_A(0.8f, 0.74f, ref type2062_b), type2062_b.field17309_a * 0.035f, Method17914_A("#39465C", ref type2062_b));
			break;
		}
		default:
			Type1472_V.Method14352_A(type2062_b.field17308_A, Type1472_V.Kind.Box, new Rect2(Method17913_A(0.1f, 0.08f, ref type2062_b), type2062_b.field17306_A.Size * 0.8f), new Color(Type1419_p.field13940_c, type2062_b.field17307_A));
			break;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2059_A.field17297_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2059_A.field17298_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2059_A.field17299_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2059_A.field17297_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2059_A.field17298_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2059_A.field17299_B && P_1.Count == 4)
		{
			Method17903_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Rect2>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17906_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2059_A.field17299_B && P_1.Count == 4)
		{
			Method17903_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Rect2>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2059_A.field17297_A)
		{
			return true;
		}
		if (method == Type2059_A.field17298_a)
		{
			return true;
		}
		if (method == Type2059_A.field17299_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2060_a.field17300_A)
		{
			field17291_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2060_a.field17301_a)
		{
			field17292_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2060_a.field17302_B)
		{
			field17293_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2060_a.field17303_b)
		{
			field17294_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2060_a.field17304_C)
		{
			field17295_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2060_a.field17305_c)
		{
			field17296_A = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2060_a.field17300_A)
		{
			value = VariantUtils.CreateFrom(in field17291_A);
			return true;
		}
		if (name == Type2060_a.field17301_a)
		{
			value = VariantUtils.CreateFrom(in field17292_A);
			return true;
		}
		if (name == Type2060_a.field17302_B)
		{
			value = VariantUtils.CreateFrom(in field17293_A);
			return true;
		}
		if (name == Type2060_a.field17303_b)
		{
			value = VariantUtils.CreateFrom(in field17294_A);
			return true;
		}
		if (name == Type2060_a.field17304_C)
		{
			value = VariantUtils.CreateFrom(in field17295_a);
			return true;
		}
		if (name == Type2060_a.field17305_c)
		{
			value = VariantUtils.CreateFrom(in field17296_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type2060_a.field17300_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2060_a.field17301_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2060_a.field17302_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2060_a.field17303_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2060_a.field17304_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2060_a.field17305_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2060_a.field17300_A, Variant.From(in field17291_A));
		P_0.AddProperty(Type2060_a.field17301_a, Variant.From(in field17292_A));
		P_0.AddProperty(Type2060_a.field17302_B, Variant.From(in field17293_A));
		P_0.AddProperty(Type2060_a.field17303_b, Variant.From(in field17294_A));
		P_0.AddProperty(Type2060_a.field17304_C, Variant.From(in field17295_a));
		P_0.AddProperty(Type2060_a.field17305_c, Variant.From(in field17296_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2060_a.field17300_A, out var value))
		{
			field17291_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type2060_a.field17301_a, out var value2))
		{
			field17292_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type2060_a.field17302_B, out var value3))
		{
			field17293_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type2060_a.field17303_b, out var value4))
		{
			field17294_A = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type2060_a.field17304_C, out var value5))
		{
			field17295_a = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type2060_a.field17305_c, out var value6))
		{
			field17296_A = value6.As<Texture2D>();
		}
	}

	[CompilerGenerated]
	private static Vector2 Method17913_A(float P_0, float P_1, ref Type2062_b P_2)
	{
		return P_2.field17306_A.Position + new Vector2(P_0 * P_2.field17306_A.Size.X, P_1 * P_2.field17306_A.Size.Y);
	}

	[CompilerGenerated]
	private static Color Method17914_A(string P_0, ref Type2062_b P_1)
	{
		return new Color(new Color(P_0), P_1.field17307_A);
	}

	[CompilerGenerated]
	private static void Method17915_A(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5, ref Type2062_b P_6)
	{
		P_6.field17308_A.DrawStyleBox(Type1419_p.Method14062_A(P_4, Mathf.Max(1, (int)(P_6.field17309_a * P_5))), new Rect2(Method17913_A(P_0, P_1, ref P_6), new Vector2(P_2 * P_6.field17306_A.Size.X, P_3 * P_6.field17306_A.Size.Y)));
	}
}
