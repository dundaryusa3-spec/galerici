using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type2063_s : Control
{
	public class Type2064_A : MethodName
	{
		public static readonly StringName field17318_A = "_Ready";

		public static readonly StringName field17319_a = "_Draw";
	}

	public class Type2065_a : PropertyName
	{
		public static readonly StringName field17320_A = "Diameter";

		public static readonly StringName field17321_a = "Icon";

		public static readonly StringName field17322_B = "Picture";

		public static readonly StringName field17323_b = "Fill";

		public static readonly StringName field17324_C = "Ring";

		public static readonly StringName field17325_c = "IconColor";

		public static readonly StringName field17326_D = "Dim";

		public static readonly StringName field17327_d = "DoorGlyph";
	}

	public class Type2066_B : SignalName
	{
	}

	public float field17310_A = 72f;

	public Type1472_V.Kind field17311_A = Type1472_V.Kind.Star;

	public Texture2D field17312_A;

	public Color field17313_A = Type1419_p.field13951_I;

	public Color field17314_a = Type1419_p.field13952_i;

	public Color field17315_B = Type1419_p.field13956_k;

	public bool field17316_A;

	public bool field17317_a;

	public override void _Ready()
	{
		if (base.CustomMinimumSize == Vector2.Zero)
		{
			base.CustomMinimumSize = new Vector2(field17310_A, field17310_A);
		}
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field17310_A * 0.5f;
		float num2 = (field17316_A ? 0.5f : 1f);
		DrawCircle(vector + new Vector2(0f, 3f), num, new Color(0f, 0f, 0f, 0.18f * num2));
		DrawCircle(vector, num, new Color(field17314_a, num2));
		DrawCircle(vector, num - 4f, new Color(field17313_A, num2));
		DrawArc(vector, num - 8f, 3.2986722f, 5.4977875f, 18, new Color(1f, 1f, 1f, 0.1f * num2), 3f, antialiased: true);
		if (field17312_A != null)
		{
			float num3 = num * 1.5f;
			DrawTextureRect(field17312_A, new Rect2(vector - new Vector2(num3, num3) * 0.5f, new Vector2(num3, num3)), tile: false, new Color(1f, 1f, 1f, num2));
			return;
		}
		float num4 = num * 1.02f;
		Rect2 rect = new Rect2(vector - new Vector2(num4, num4) * 0.5f, new Vector2(num4, num4));
		if (field17317_a)
		{
			Type2049_R.Method17871_A(this, rect, new Color(field17315_B, num2), new Color(field17313_A, num2));
		}
		else
		{
			Type1472_V.Method14352_A(this, field17311_A, rect, new Color(field17315_B, num2));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type2064_A.field17318_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2064_A.field17319_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2064_A.field17318_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2064_A.field17319_a && P_1.Count == 0)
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
		if (method == Type2064_A.field17318_A)
		{
			return true;
		}
		if (method == Type2064_A.field17319_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2065_a.field17320_A)
		{
			field17310_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2065_a.field17321_a)
		{
			field17311_A = VariantUtils.ConvertTo<Type1472_V.Kind>(in value);
			return true;
		}
		if (name == Type2065_a.field17322_B)
		{
			field17312_A = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == Type2065_a.field17323_b)
		{
			field17313_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2065_a.field17324_C)
		{
			field17314_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2065_a.field17325_c)
		{
			field17315_B = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2065_a.field17326_D)
		{
			field17316_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2065_a.field17327_d)
		{
			field17317_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2065_a.field17320_A)
		{
			value = VariantUtils.CreateFrom(in field17310_A);
			return true;
		}
		if (name == Type2065_a.field17321_a)
		{
			value = VariantUtils.CreateFrom(in field17311_A);
			return true;
		}
		if (name == Type2065_a.field17322_B)
		{
			value = VariantUtils.CreateFrom(in field17312_A);
			return true;
		}
		if (name == Type2065_a.field17323_b)
		{
			value = VariantUtils.CreateFrom(in field17313_A);
			return true;
		}
		if (name == Type2065_a.field17324_C)
		{
			value = VariantUtils.CreateFrom(in field17314_a);
			return true;
		}
		if (name == Type2065_a.field17325_c)
		{
			value = VariantUtils.CreateFrom(in field17315_B);
			return true;
		}
		if (name == Type2065_a.field17326_D)
		{
			value = VariantUtils.CreateFrom(in field17316_A);
			return true;
		}
		if (name == Type2065_a.field17327_d)
		{
			value = VariantUtils.CreateFrom(in field17317_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type2065_a.field17320_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2065_a.field17321_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2065_a.field17322_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2065_a.field17323_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2065_a.field17324_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2065_a.field17325_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2065_a.field17326_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2065_a.field17327_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2065_a.field17320_A, Variant.From(in field17310_A));
		P_0.AddProperty(Type2065_a.field17321_a, Variant.From(in field17311_A));
		P_0.AddProperty(Type2065_a.field17322_B, Variant.From(in field17312_A));
		P_0.AddProperty(Type2065_a.field17323_b, Variant.From(in field17313_A));
		P_0.AddProperty(Type2065_a.field17324_C, Variant.From(in field17314_a));
		P_0.AddProperty(Type2065_a.field17325_c, Variant.From(in field17315_B));
		P_0.AddProperty(Type2065_a.field17326_D, Variant.From(in field17316_A));
		P_0.AddProperty(Type2065_a.field17327_d, Variant.From(in field17317_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2065_a.field17320_A, out var value))
		{
			field17310_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17321_a, out var value2))
		{
			field17311_A = value2.As<Type1472_V.Kind>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17322_B, out var value3))
		{
			field17312_A = value3.As<Texture2D>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17323_b, out var value4))
		{
			field17313_A = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17324_C, out var value5))
		{
			field17314_a = value5.As<Color>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17325_c, out var value6))
		{
			field17315_B = value6.As<Color>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17326_D, out var value7))
		{
			field17316_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type2065_a.field17327_d, out var value8))
		{
			field17317_a = value8.As<bool>();
		}
	}
}
