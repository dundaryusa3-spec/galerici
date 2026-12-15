using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1567_x : Control
{
	public class Type1568_A : MethodName
	{
		public static readonly StringName field14615_A = "_Ready";

		public static readonly StringName field14616_a = "_Draw";

		public static readonly StringName field14617_B = "Paint";

		public static readonly StringName field14618_b = "Badge";

		public static readonly StringName field14619_C = "Screwdriver";
	}

	public class Type1569_a : PropertyName
	{
		public static readonly StringName field14620_A = "Diameter";
	}

	public class Type1570_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1571_b
	{
		public float field14621_A;

		public float field14622_a;

		public Vector2 field14623_A;

		public float field14624_B;
	}

	public float field14614_A = 160f;

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field14614_A, field14614_A);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Resized += delegate
		{
			base.PivotOffset = base.Size / 2f;
		};
	}

	public override void _Draw()
	{
		Method14846_A(this, base.Size / 2f, Mathf.Min(base.Size.X, base.Size.Y) * 0.5f);
	}

	public static void Method14846_A(CanvasItem P_0, Vector2 P_1, float P_2, bool P_3 = true, float P_4 = 0f)
	{
		Type1571_b type1571_b = default(Type1571_b);
		type1571_b.field14623_A = P_1;
		Method14847_a(P_0, type1571_b.field14623_A, P_2, P_3, P_4);
		Method14848_A(P_0, type1571_b.field14623_A, P_2);
		type1571_b.field14624_B = Mathf.DegToRad(-17f);
		type1571_b.field14622_a = P_2 * 1.2f;
		type1571_b.field14621_A = P_2 * 0.88f;
		Vector2[] array = new Vector2[6]
		{
			Method14860_A(0.4f, 0.02f, ref type1571_b),
			Method14860_A(0.84f, 0.56f, ref type1571_b),
			Method14860_A(0.55f, 0.56f, ref type1571_b),
			Method14860_A(0.63f, 0.98f, ref type1571_b),
			Method14860_A(0.15f, 0.41f, ref type1571_b),
			Method14860_A(0.45f, 0.41f, ref type1571_b)
		};
		Vector2[] points = new Vector2[8]
		{
			array[0],
			array[1],
			array[2],
			array[3],
			array[4],
			array[5],
			array[0],
			array[1]
		};
		P_0.DrawPolyline(points, Type1419_p.field13953_J, P_2 * 0.085f, antialiased: true);
		Type1565_X.Method14830_A(P_0, array, Type1419_p.field13943_E);
		Type1565_X.Method14830_A(P_0, new Vector2[4]
		{
			array[2],
			array[3],
			array[4],
			array[5]
		}, Type1419_p.field13943_E.Darkened(0.1f));
		Type1565_X.Method14830_A(P_0, new Vector2[3]
		{
			array[0],
			Method14860_A(0.52f, 0.2f, ref type1571_b),
			array[5]
		}, Type1419_p.field13943_E.Lightened(0.28f));
	}

	public static void Method14847_a(CanvasItem P_0, Vector2 P_1, float P_2, bool P_3 = true, float P_4 = 0f)
	{
		if (P_3)
		{
			P_0.DrawCircle(P_1 + new Vector2(0f, P_2 * 0.09f), P_2 * 0.97f, new Color(0f, 0f, 0f, 0.32f), filled: true, -1f, antialiased: true);
		}
		float num = (float)Math.PI / 7f;
		Vector2[] array = new Vector2[56];
		for (int i = 0; i < 14; i++)
		{
			float num2 = (float)i * num + P_4;
			array[i * 4] = P_1 + Type1565_X.Method14828_A(num2 - num * 0.31f) * P_2 * 0.9f;
			array[i * 4 + 1] = P_1 + Type1565_X.Method14828_A(num2 - num * 0.19f) * P_2;
			array[i * 4 + 2] = P_1 + Type1565_X.Method14828_A(num2 + num * 0.19f) * P_2;
			array[i * 4 + 3] = P_1 + Type1565_X.Method14828_A(num2 + num * 0.31f) * P_2 * 0.9f;
		}
		Type1565_X.Method14830_A(P_0, array, Type1419_p.field13953_J);
		P_0.DrawCircle(P_1, P_2 * 0.865f, Type1419_p.field13953_J, filled: true, -1f, antialiased: true);
		P_0.DrawCircle(P_1, P_2 * 0.815f, Type1419_p.field13943_E, filled: true, -1f, antialiased: true);
		P_0.DrawCircle(P_1, P_2 * 0.755f, Type1419_p.field13951_I, filled: true, -1f, antialiased: true);
		P_0.DrawArc(P_1, P_2 * 0.66f, 3.3300881f, 4.9637165f, 24, new Color(1f, 1f, 1f, 0.09f), P_2 * 0.06f, antialiased: true);
	}

	public static void Method14848_A(CanvasItem P_0, Vector2 P_1, float P_2, float P_3 = -45f)
	{
		Vector2 vector = Type1565_X.Method14828_A(Mathf.DegToRad(P_3));
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		Color field13950_h = Type1419_p.field13950_h;
		Color color = field13950_h.Darkened(0.28f);
		P_0.DrawCircle(P_1 + vector * (-0.56f * P_2), P_2 * 0.105f, field13950_h, filled: true, -1f, antialiased: true);
		Type1565_X.Method14830_A(P_0, Type1565_X.Method14833_A(P_1, vector, -0.56f * P_2, -0.1f * P_2, P_2 * 0.21f), field13950_h);
		P_0.DrawLine(P_1 + vector * (-0.54f * P_2) + vector2 * (P_2 * 0.045f), P_1 + vector * (-0.16f * P_2) + vector2 * (P_2 * 0.045f), color, P_2 * 0.028f, antialiased: true);
		P_0.DrawLine(P_1 + vector * (-0.54f * P_2) - vector2 * (P_2 * 0.045f), P_1 + vector * (-0.16f * P_2) - vector2 * (P_2 * 0.045f), color, P_2 * 0.028f, antialiased: true);
		Type1565_X.Method14830_A(P_0, Type1565_X.Method14833_A(P_1, vector, -0.14f * P_2, -0.06f * P_2, P_2 * 0.235f), new Color("#30343D"));
		Type1565_X.Method14830_A(P_0, Type1565_X.Method14833_A(P_1, vector, -0.06f * P_2, 0.03f * P_2, P_2 * 0.13f), new Color("#8E96A1"));
		Type1565_X.Method14830_A(P_0, Type1565_X.Method14833_A(P_1, vector, 0.03f * P_2, 0.5f * P_2, P_2 * 0.062f), new Color("#DCE0E6"));
		Vector2[] array = new Vector2[6]
		{
			P_1 + vector * (0.49f * P_2) - vector2 * (P_2 * 0.031f),
			P_1 + vector * (0.56f * P_2) - vector2 * (P_2 * 0.055f),
			P_1 + vector * (0.645f * P_2) - vector2 * (P_2 * 0.012f),
			P_1 + vector * (0.645f * P_2) + vector2 * (P_2 * 0.012f),
			P_1 + vector * (0.56f * P_2) + vector2 * (P_2 * 0.055f),
			P_1 + vector * (0.49f * P_2) + vector2 * (P_2 * 0.031f)
		};
		Type1565_X.Method14830_A(P_0, array, new Color("#C2C8D0"));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1568_A.field14615_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1568_A.field14616_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1568_A.field14617_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "R", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "shadow", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "cogAngle", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1568_A.field14618_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "R", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "shadow", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "cogAngle", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1568_A.field14619_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "R", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "degrees", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1568_A.field14615_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1568_A.field14616_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1568_A.field14617_B && P_1.Count == 5)
		{
			Method14846_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1568_A.field14618_b && P_1.Count == 5)
		{
			Method14847_a(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1568_A.field14619_C && P_1.Count == 4)
		{
			Method14848_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14851_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1568_A.field14617_B && P_1.Count == 5)
		{
			Method14846_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1568_A.field14618_b && P_1.Count == 5)
		{
			Method14847_a(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1568_A.field14619_C && P_1.Count == 4)
		{
			Method14848_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1568_A.field14615_A)
		{
			return true;
		}
		if (method == Type1568_A.field14616_a)
		{
			return true;
		}
		if (method == Type1568_A.field14617_B)
		{
			return true;
		}
		if (method == Type1568_A.field14618_b)
		{
			return true;
		}
		if (method == Type1568_A.field14619_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1569_a.field14620_A)
		{
			field14614_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1569_a.field14620_A)
		{
			value = VariantUtils.CreateFrom(in field14614_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1569_a.field14620_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1569_a.field14620_A, Variant.From(in field14614_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1569_a.field14620_A, out var value))
		{
			field14614_A = value.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method14859_A()
	{
		base.PivotOffset = base.Size / 2f;
	}

	[CompilerGenerated]
	private static Vector2 Method14860_A(float P_0, float P_1, ref Type1571_b P_2)
	{
		Vector2 vector = new Vector2((P_0 - 0.5f) * P_2.field14621_A, (P_1 - 0.5f) * P_2.field14622_a);
		return P_2.field14623_A + vector.Rotated(P_2.field14624_B);
	}
}
