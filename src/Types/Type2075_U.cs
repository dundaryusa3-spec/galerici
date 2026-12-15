using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type2075_U : Control
{
	public class Type2076_A : MethodName
	{
		public static readonly StringName field17358_A = "_Ready";

		public static readonly StringName field17359_a = "_Draw";
	}

	public class Type2077_a : PropertyName
	{
		public static readonly StringName field17360_A = "Count";

		public static readonly StringName field17361_a = "Done";

		public static readonly StringName field17362_B = "Dot";

		public static readonly StringName field17363_b = "Gap";

		public static readonly StringName field17364_C = "On";

		public static readonly StringName field17365_c = "Off";

		public static readonly StringName field17366_D = "ShowCurrent";
	}

	public class Type2078_B : SignalName
	{
	}

	public int field17351_A = 4;

	public int field17352_a;

	public float field17353_A = 16f;

	public float field17354_a = 7f;

	public Color field17355_A = Type1419_p.field13946_f;

	public Color field17356_a = new Color(0f, 0f, 0f, 0.16f);

	public bool field17357_A = true;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2((float)field17351_A * field17353_A + (float)Mathf.Max(0, field17351_A - 1) * field17354_a, field17353_A);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		for (int i = 0; i < field17351_A; i++)
		{
			Vector2 vector = new Vector2(field17353_A * 0.5f + (float)i * (field17353_A + field17354_a), base.Size.Y * 0.5f);
			if (i < field17352_a)
			{
				DrawCircle(vector, field17353_A * 0.5f, field17355_A);
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(vector - new Vector2(field17353_A, field17353_A) * 0.26f, new Vector2(field17353_A, field17353_A) * 0.52f), Type1419_p.field13936_a);
			}
			else if (i == field17352_a && field17357_A && field17352_a > 0)
			{
				DrawCircle(vector, field17353_A * 0.5f, Type1419_p.field13943_E);
				DrawCircle(vector, field17353_A * 0.24f, Type1419_p.field13939_C);
			}
			else
			{
				DrawCircle(vector, field17353_A * 0.5f, field17356_a);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type2076_A.field17358_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2076_A.field17359_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2076_A.field17358_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2076_A.field17359_a && P_1.Count == 0)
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
		if (method == Type2076_A.field17358_A)
		{
			return true;
		}
		if (method == Type2076_A.field17359_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2077_a.field17360_A)
		{
			field17351_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2077_a.field17361_a)
		{
			field17352_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2077_a.field17362_B)
		{
			field17353_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2077_a.field17363_b)
		{
			field17354_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2077_a.field17364_C)
		{
			field17355_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2077_a.field17365_c)
		{
			field17356_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2077_a.field17366_D)
		{
			field17357_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2077_a.field17360_A)
		{
			value = VariantUtils.CreateFrom(in field17351_A);
			return true;
		}
		if (name == Type2077_a.field17361_a)
		{
			value = VariantUtils.CreateFrom(in field17352_a);
			return true;
		}
		if (name == Type2077_a.field17362_B)
		{
			value = VariantUtils.CreateFrom(in field17353_A);
			return true;
		}
		if (name == Type2077_a.field17363_b)
		{
			value = VariantUtils.CreateFrom(in field17354_a);
			return true;
		}
		if (name == Type2077_a.field17364_C)
		{
			value = VariantUtils.CreateFrom(in field17355_A);
			return true;
		}
		if (name == Type2077_a.field17365_c)
		{
			value = VariantUtils.CreateFrom(in field17356_a);
			return true;
		}
		if (name == Type2077_a.field17366_D)
		{
			value = VariantUtils.CreateFrom(in field17357_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2077_a.field17360_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2077_a.field17361_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2077_a.field17362_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2077_a.field17363_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2077_a.field17364_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2077_a.field17365_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2077_a.field17366_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2077_a.field17360_A, Variant.From(in field17351_A));
		P_0.AddProperty(Type2077_a.field17361_a, Variant.From(in field17352_a));
		P_0.AddProperty(Type2077_a.field17362_B, Variant.From(in field17353_A));
		P_0.AddProperty(Type2077_a.field17363_b, Variant.From(in field17354_a));
		P_0.AddProperty(Type2077_a.field17364_C, Variant.From(in field17355_A));
		P_0.AddProperty(Type2077_a.field17365_c, Variant.From(in field17356_a));
		P_0.AddProperty(Type2077_a.field17366_D, Variant.From(in field17357_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2077_a.field17360_A, out var value))
		{
			field17351_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type2077_a.field17361_a, out var value2))
		{
			field17352_a = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type2077_a.field17362_B, out var value3))
		{
			field17353_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type2077_a.field17363_b, out var value4))
		{
			field17354_a = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type2077_a.field17364_C, out var value5))
		{
			field17355_A = value5.As<Color>();
		}
		if (P_0.TryGetProperty(Type2077_a.field17365_c, out var value6))
		{
			field17356_a = value6.As<Color>();
		}
		if (P_0.TryGetProperty(Type2077_a.field17366_D, out var value7))
		{
			field17357_A = value7.As<bool>();
		}
	}
}
