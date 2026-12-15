using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1615_a : Control
{
	public class Type1616_A : MethodName
	{
		public static readonly StringName field14792_A = "_Ready";

		public static readonly StringName field14793_a = "_Draw";
	}

	public class Type1617_a : PropertyName
	{
		public static readonly StringName field14794_A = "Icon";

		public static readonly StringName field14795_a = "Diameter";

		public static readonly StringName field14796_B = "Fill";

		public static readonly StringName field14797_b = "Ink";
	}

	public class Type1618_B : SignalName
	{
	}

	public Type1472_V.Kind field14788_A = Type1472_V.Kind.Info;

	public float field14789_A = 52f;

	public Color field14790_A = Type1419_p.field13951_I;

	public Color field14791_a = Type1419_p.field13956_k;

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field14789_A, field14789_A);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field14789_A * 0.5f;
		DrawCircle(vector + new Vector2(0f, 2.5f), num - 1f, new Color(0f, 0f, 0f, 0.2f), filled: true, -1f, antialiased: true);
		DrawCircle(vector, num - 1f, field14790_A, filled: true, -1f, antialiased: true);
		float num2 = num * 1.05f;
		Type1472_V.Method14352_A(this, field14788_A, new Rect2(vector - new Vector2(num2, num2) * 0.5f, new Vector2(num2, num2)), field14791_a);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1616_A.field14792_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1616_A.field14793_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1616_A.field14792_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1616_A.field14793_a && P_1.Count == 0)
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
		if (method == Type1616_A.field14792_A)
		{
			return true;
		}
		if (method == Type1616_A.field14793_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1617_a.field14794_A)
		{
			field14788_A = VariantUtils.ConvertTo<Type1472_V.Kind>(in value);
			return true;
		}
		if (name == Type1617_a.field14795_a)
		{
			field14789_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1617_a.field14796_B)
		{
			field14790_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1617_a.field14797_b)
		{
			field14791_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1617_a.field14794_A)
		{
			value = VariantUtils.CreateFrom(in field14788_A);
			return true;
		}
		if (name == Type1617_a.field14795_a)
		{
			value = VariantUtils.CreateFrom(in field14789_A);
			return true;
		}
		if (name == Type1617_a.field14796_B)
		{
			value = VariantUtils.CreateFrom(in field14790_A);
			return true;
		}
		if (name == Type1617_a.field14797_b)
		{
			value = VariantUtils.CreateFrom(in field14791_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1617_a.field14794_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1617_a.field14795_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1617_a.field14796_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1617_a.field14797_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1617_a.field14794_A, Variant.From(in field14788_A));
		P_0.AddProperty(Type1617_a.field14795_a, Variant.From(in field14789_A));
		P_0.AddProperty(Type1617_a.field14796_B, Variant.From(in field14790_A));
		P_0.AddProperty(Type1617_a.field14797_b, Variant.From(in field14791_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1617_a.field14794_A, out var value))
		{
			field14788_A = value.As<Type1472_V.Kind>();
		}
		if (P_0.TryGetProperty(Type1617_a.field14795_a, out var value2))
		{
			field14789_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type1617_a.field14796_B, out var value3))
		{
			field14790_A = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type1617_a.field14797_b, out var value4))
		{
			field14791_a = value4.As<Color>();
		}
	}
}
