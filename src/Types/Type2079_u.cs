using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type2079_u : Control
{
	public class Type2080_A : MethodName
	{
		public static readonly StringName field17373_A = "_Ready";

		public static readonly StringName field17374_a = "_Draw";
	}

	public class Type2081_a : PropertyName
	{
		public static readonly StringName field17375_A = "Count";

		public static readonly StringName field17376_a = "Value";

		public static readonly StringName field17377_B = "Pip";

		public static readonly StringName field17378_b = "On";

		public static readonly StringName field17379_C = "Off";

		public static readonly StringName field17380_c = "Shape";
	}

	public class Type2082_B : SignalName
	{
	}

	public int field17367_A = 5;

	public int field17368_a = 1;

	public float field17369_A = 16f;

	public Color field17370_A = Type1419_p.field13950_h;

	public Color field17371_a = new Color(0f, 0f, 0f, 0.16f);

	public Type1472_V.Kind field17372_A = Type1472_V.Kind.Bolt;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2((float)field17367_A * field17369_A + (float)((field17367_A - 1) * 3), field17369_A);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		for (int i = 0; i < field17367_A; i++)
		{
			Type1472_V.Method14352_A(this, field17372_A, new Rect2((float)i * (field17369_A + 3f), (base.Size.Y - field17369_A) * 0.5f, field17369_A, field17369_A), (i < field17368_a) ? field17370_A : field17371_a);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type2080_A.field17373_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2080_A.field17374_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2080_A.field17373_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2080_A.field17374_a && P_1.Count == 0)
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
		if (method == Type2080_A.field17373_A)
		{
			return true;
		}
		if (method == Type2080_A.field17374_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2081_a.field17375_A)
		{
			field17367_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2081_a.field17376_a)
		{
			field17368_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2081_a.field17377_B)
		{
			field17369_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2081_a.field17378_b)
		{
			field17370_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2081_a.field17379_C)
		{
			field17371_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2081_a.field17380_c)
		{
			field17372_A = VariantUtils.ConvertTo<Type1472_V.Kind>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2081_a.field17375_A)
		{
			value = VariantUtils.CreateFrom(in field17367_A);
			return true;
		}
		if (name == Type2081_a.field17376_a)
		{
			value = VariantUtils.CreateFrom(in field17368_a);
			return true;
		}
		if (name == Type2081_a.field17377_B)
		{
			value = VariantUtils.CreateFrom(in field17369_A);
			return true;
		}
		if (name == Type2081_a.field17378_b)
		{
			value = VariantUtils.CreateFrom(in field17370_A);
			return true;
		}
		if (name == Type2081_a.field17379_C)
		{
			value = VariantUtils.CreateFrom(in field17371_a);
			return true;
		}
		if (name == Type2081_a.field17380_c)
		{
			value = VariantUtils.CreateFrom(in field17372_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2081_a.field17375_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2081_a.field17376_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2081_a.field17377_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2081_a.field17378_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2081_a.field17379_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2081_a.field17380_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2081_a.field17375_A, Variant.From(in field17367_A));
		P_0.AddProperty(Type2081_a.field17376_a, Variant.From(in field17368_a));
		P_0.AddProperty(Type2081_a.field17377_B, Variant.From(in field17369_A));
		P_0.AddProperty(Type2081_a.field17378_b, Variant.From(in field17370_A));
		P_0.AddProperty(Type2081_a.field17379_C, Variant.From(in field17371_a));
		P_0.AddProperty(Type2081_a.field17380_c, Variant.From(in field17372_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2081_a.field17375_A, out var value))
		{
			field17367_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type2081_a.field17376_a, out var value2))
		{
			field17368_a = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type2081_a.field17377_B, out var value3))
		{
			field17369_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type2081_a.field17378_b, out var value4))
		{
			field17370_A = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type2081_a.field17379_C, out var value5))
		{
			field17371_a = value5.As<Color>();
		}
		if (P_0.TryGetProperty(Type2081_a.field17380_c, out var value6))
		{
			field17372_A = value6.As<Type1472_V.Kind>();
		}
	}
}
