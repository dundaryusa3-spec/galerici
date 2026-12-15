using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type247_S : Control
{
	public class Type248_A : MethodName
	{
		public static readonly StringName field2039_A = "_Ready";

		public static readonly StringName field2040_a = "Flash";

		public static readonly StringName field2041_B = "_Process";

		public static readonly StringName field2042_b = "_Draw";
	}

	public class Type249_a : PropertyName
	{
		public static readonly StringName field2043_A = "Value";

		public static readonly StringName field2044_a = "ZoneFrom";

		public static readonly StringName field2045_B = "ZoneTo";

		public static readonly StringName field2046_b = "CoreFrom";

		public static readonly StringName field2047_C = "CoreTo";

		public static readonly StringName field2048_c = "ZoneColor";

		public static readonly StringName field2049_D = "FillColor";

		public static readonly StringName field2050_d = "ShowZone";

		public static readonly StringName field2051_E = "_value";

		public static readonly StringName field2052_e = "_flash";
	}

	public class Type250_B : SignalName
	{
	}

	public float field2030_A = 0.7f;

	public float field2031_a = 0.9f;

	public float field2032_B = -1f;

	public float field2033_b = -1f;

	public Color field2034_A = Type1419_p.field13945_F;

	public Color field2035_a = Type1419_p.field13943_E;

	public bool field2036_A = true;

	private float field2037_C;

	private float field2038_c;

	public float Value
	{
		get
		{
			return field2037_C;
		}
		set
		{
			field2037_C = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public Type247_S()
	{
		base.CustomMinimumSize = new Vector2(560f, 44f);
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public void Method1816_A()
	{
		field2038_c = 1f;
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		if (!(field2038_c <= 0f))
		{
			field2038_c = Mathf.Max(0f, field2038_c - (float)P_0 * 4f);
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13953_J, 12, 3, new Color(0.26f, 0.3f, 0.36f)), rect);
		Rect2 rect2 = rect.Grow(-6f);
		if (field2036_A && field2031_a > field2030_A)
		{
			DrawRect(new Rect2(rect2.Position.X + rect2.Size.X * field2030_A, rect2.Position.Y, rect2.Size.X * (field2031_a - field2030_A), rect2.Size.Y), field2034_A.Darkened(0.25f));
			if (field2033_b > field2032_B)
			{
				DrawRect(new Rect2(rect2.Position.X + rect2.Size.X * field2032_B, rect2.Position.Y, rect2.Size.X * (field2033_b - field2032_B), rect2.Size.Y), field2034_A.Lightened(0.2f));
			}
		}
		if (field2037_C > 0.002f)
		{
			Rect2 rect3 = new Rect2(rect2.Position, new Vector2(rect2.Size.X * field2037_C, rect2.Size.Y));
			DrawRect(rect3, new Color(field2035_a, 0.82f));
			DrawRect(new Rect2(rect3.Position, new Vector2(rect3.Size.X, 5f)), new Color(1f, 1f, 1f, 0.28f));
		}
		float x = rect2.Position.X + rect2.Size.X * field2037_C;
		DrawLine(new Vector2(x, -5f), new Vector2(x, base.Size.Y + 5f), Type1419_p.field13953_J, 9f);
		DrawLine(new Vector2(x, -5f), new Vector2(x, base.Size.Y + 5f), Type1419_p.field13956_k, 5f);
		if (field2038_c > 0f)
		{
			DrawRect(rect2, new Color(1f, 1f, 1f, 0.45f * field2038_c));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type248_A.field2039_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type248_A.field2040_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type248_A.field2041_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type248_A.field2042_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type248_A.field2039_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type248_A.field2040_a && P_1.Count == 0)
		{
			Method1816_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type248_A.field2041_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type248_A.field2042_b && P_1.Count == 0)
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
		if (method == Type248_A.field2039_A)
		{
			return true;
		}
		if (method == Type248_A.field2040_a)
		{
			return true;
		}
		if (method == Type248_A.field2041_B)
		{
			return true;
		}
		if (method == Type248_A.field2042_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type249_a.field2043_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type249_a.field2044_a)
		{
			field2030_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type249_a.field2045_B)
		{
			field2031_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type249_a.field2046_b)
		{
			field2032_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type249_a.field2047_C)
		{
			field2033_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type249_a.field2048_c)
		{
			field2034_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type249_a.field2049_D)
		{
			field2035_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type249_a.field2050_d)
		{
			field2036_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type249_a.field2051_E)
		{
			field2037_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type249_a.field2052_e)
		{
			field2038_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type249_a.field2043_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type249_a.field2044_a)
		{
			value = VariantUtils.CreateFrom(in field2030_A);
			return true;
		}
		if (name == Type249_a.field2045_B)
		{
			value = VariantUtils.CreateFrom(in field2031_a);
			return true;
		}
		if (name == Type249_a.field2046_b)
		{
			value = VariantUtils.CreateFrom(in field2032_B);
			return true;
		}
		if (name == Type249_a.field2047_C)
		{
			value = VariantUtils.CreateFrom(in field2033_b);
			return true;
		}
		if (name == Type249_a.field2048_c)
		{
			value = VariantUtils.CreateFrom(in field2034_A);
			return true;
		}
		if (name == Type249_a.field2049_D)
		{
			value = VariantUtils.CreateFrom(in field2035_a);
			return true;
		}
		if (name == Type249_a.field2050_d)
		{
			value = VariantUtils.CreateFrom(in field2036_A);
			return true;
		}
		if (name == Type249_a.field2051_E)
		{
			value = VariantUtils.CreateFrom(in field2037_C);
			return true;
		}
		if (name == Type249_a.field2052_e)
		{
			value = VariantUtils.CreateFrom(in field2038_c);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type249_a.field2044_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type249_a.field2045_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type249_a.field2046_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type249_a.field2047_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type249_a.field2048_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type249_a.field2049_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type249_a.field2050_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type249_a.field2051_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type249_a.field2052_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type249_a.field2043_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type249_a.field2043_A, Variant.From<float>(Value));
		P_0.AddProperty(Type249_a.field2044_a, Variant.From(in field2030_A));
		P_0.AddProperty(Type249_a.field2045_B, Variant.From(in field2031_a));
		P_0.AddProperty(Type249_a.field2046_b, Variant.From(in field2032_B));
		P_0.AddProperty(Type249_a.field2047_C, Variant.From(in field2033_b));
		P_0.AddProperty(Type249_a.field2048_c, Variant.From(in field2034_A));
		P_0.AddProperty(Type249_a.field2049_D, Variant.From(in field2035_a));
		P_0.AddProperty(Type249_a.field2050_d, Variant.From(in field2036_A));
		P_0.AddProperty(Type249_a.field2051_E, Variant.From(in field2037_C));
		P_0.AddProperty(Type249_a.field2052_e, Variant.From(in field2038_c));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type249_a.field2043_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type249_a.field2044_a, out var value2))
		{
			field2030_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type249_a.field2045_B, out var value3))
		{
			field2031_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type249_a.field2046_b, out var value4))
		{
			field2032_B = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type249_a.field2047_C, out var value5))
		{
			field2033_b = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type249_a.field2048_c, out var value6))
		{
			field2034_A = value6.As<Color>();
		}
		if (P_0.TryGetProperty(Type249_a.field2049_D, out var value7))
		{
			field2035_a = value7.As<Color>();
		}
		if (P_0.TryGetProperty(Type249_a.field2050_d, out var value8))
		{
			field2036_A = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type249_a.field2051_E, out var value9))
		{
			field2037_C = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type249_a.field2052_e, out var value10))
		{
			field2038_c = value10.As<float>();
		}
	}
}
