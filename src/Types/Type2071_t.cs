using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type2071_t : Control
{
	public class Type2072_A : MethodName
	{
		public static readonly StringName field17342_A = "_Ready";

		public static readonly StringName field17343_a = "_Draw";

		public static readonly StringName field17344_B = "Paint";
	}

	public class Type2073_a : PropertyName
	{
		public static readonly StringName field17345_A = "Value";

		public static readonly StringName field17346_a = "Back";

		public static readonly StringName field17347_B = "FillColor";

		public static readonly StringName field17348_b = "Mood";

		public static readonly StringName field17349_C = "BarHeight";

		public static readonly StringName field17350_c = "_value";
	}

	public class Type2074_B : SignalName
	{
	}

	public Color field17337_A = new Color(0f, 0f, 0f, 0.16f);

	public Color field17338_a = Type1419_p.field13945_F;

	public bool field17339_A;

	public float field17340_A = 12f;

	private float field17341_a;

	public float Value
	{
		get
		{
			return field17341_a;
		}
		set
		{
			float num = Mathf.Clamp(value, 0f, 1f);
			if (!(Mathf.Abs(num - field17341_a) < 0.0005f))
			{
				field17341_a = num;
				QueueRedraw();
			}
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (base.CustomMinimumSize.Y <= 0f)
		{
			base.CustomMinimumSize = new Vector2(base.CustomMinimumSize.X, field17340_A);
		}
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		Method17960_A(this, new Rect2(0f, (base.Size.Y - field17340_A) * 0.5f, base.Size.X, field17340_A), field17341_a, field17339_A ? Type1419_p.Method14094_A(field17341_a) : field17338_a, field17337_A);
	}

	public static void Method17960_A(CanvasItem P_0, Rect2 P_1, float P_2, Color P_3, Color P_4)
	{
		int num = Mathf.Max(1, (int)(P_1.Size.Y * 0.5f));
		P_0.DrawStyleBox(Type1419_p.Method14062_A(P_4, num), P_1);
		float num2 = P_1.Size.X * Mathf.Clamp(P_2, 0f, 1f);
		if (!(num2 < 1f))
		{
			num2 = Mathf.Max(num2, Mathf.Min(P_1.Size.X, P_1.Size.Y));
			P_0.DrawStyleBox(Type1419_p.Method14062_A(P_3, num), new Rect2(P_1.Position, new Vector2(num2, P_1.Size.Y)));
			P_0.DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, 0.22f), num), new Rect2(P_1.Position + new Vector2(2f, 1.5f), new Vector2(Mathf.Max(0f, num2 - 4f), P_1.Size.Y * 0.32f)));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2072_A.field17342_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2072_A.field17343_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2072_A.field17344_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "fill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "back", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2072_A.field17342_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2072_A.field17343_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2072_A.field17344_B && P_1.Count == 5)
		{
			Method17960_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17963_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2072_A.field17344_B && P_1.Count == 5)
		{
			Method17960_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2072_A.field17342_A)
		{
			return true;
		}
		if (method == Type2072_A.field17343_a)
		{
			return true;
		}
		if (method == Type2072_A.field17344_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2073_a.field17345_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2073_a.field17346_a)
		{
			field17337_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2073_a.field17347_B)
		{
			field17338_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2073_a.field17348_b)
		{
			field17339_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2073_a.field17349_C)
		{
			field17340_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2073_a.field17350_c)
		{
			field17341_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2073_a.field17345_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type2073_a.field17346_a)
		{
			value = VariantUtils.CreateFrom(in field17337_A);
			return true;
		}
		if (name == Type2073_a.field17347_B)
		{
			value = VariantUtils.CreateFrom(in field17338_a);
			return true;
		}
		if (name == Type2073_a.field17348_b)
		{
			value = VariantUtils.CreateFrom(in field17339_A);
			return true;
		}
		if (name == Type2073_a.field17349_C)
		{
			value = VariantUtils.CreateFrom(in field17340_A);
			return true;
		}
		if (name == Type2073_a.field17350_c)
		{
			value = VariantUtils.CreateFrom(in field17341_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Color, Type2073_a.field17346_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2073_a.field17347_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2073_a.field17348_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2073_a.field17349_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2073_a.field17350_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2073_a.field17345_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2073_a.field17345_A, Variant.From<float>(Value));
		P_0.AddProperty(Type2073_a.field17346_a, Variant.From(in field17337_A));
		P_0.AddProperty(Type2073_a.field17347_B, Variant.From(in field17338_a));
		P_0.AddProperty(Type2073_a.field17348_b, Variant.From(in field17339_A));
		P_0.AddProperty(Type2073_a.field17349_C, Variant.From(in field17340_A));
		P_0.AddProperty(Type2073_a.field17350_c, Variant.From(in field17341_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2073_a.field17345_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type2073_a.field17346_a, out var value2))
		{
			field17337_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type2073_a.field17347_B, out var value3))
		{
			field17338_a = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type2073_a.field17348_b, out var value4))
		{
			field17339_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type2073_a.field17349_C, out var value5))
		{
			field17340_A = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type2073_a.field17350_c, out var value6))
		{
			field17341_a = value6.As<float>();
		}
	}
}
