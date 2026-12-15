using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_b;
using Recovered_c;

namespace Recovered_F;

public class Type226_a : Type214_p
{
	public class Type227_A : Type215_A
	{
		public static readonly StringName field1964_A = "SetKeys";

		public static readonly StringName field1965_a = "SetState";

		public static readonly StringName field1966_B = "ResetStates";
	}

	public class Type228_a : Type216_a
	{
		public static readonly StringName field1967_A = "Ring";

		public static readonly StringName field1968_a = "KeySize";

		public static readonly StringName field1969_B = "Compact";

		public static readonly StringName field1970_b = "ShowLetters";

		public static readonly StringName field1971_C = "_row";
	}

	public class Type229_B : Type217_B
	{
	}

	public float field1957_A = 96f;

	public const int field1958_A = 12;

	public bool field1959_A;

	public bool field1960_a = true;

	[CompilerGenerated]
	private readonly Type234_q field1961_A = new Type234_q();

	private readonly List<Type1454_t> field1962_A = new List<Type1454_t>();

	private readonly HBoxContainer field1963_A;

	public IReadOnlyList<Type1454_t> Keys => field1962_A;

	public Type234_q Ring
	{
		[CompilerGenerated]
		get
		{
			return field1961_A;
		}
	}

	public Type226_a()
		: base(22, 14)
	{
		field1963_A = Type1419_p.Method14077_A(0);
		field1963_A.MouseFilter = MouseFilterEnum.Ignore;
		field1963_A.Alignment = BoxContainer.AlignmentMode.Center;
		AddChild(field1963_A, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method1715_A(params string[] letters)
	{
		if (Ring.GetParent() == field1963_A)
		{
			field1963_A.RemoveChild(Ring);
		}
		field1963_A.Method10165_a();
		field1962_A.Clear();
		if (letters == null)
		{
			letters = Array.Empty<string>();
		}
		field1963_A.AddThemeConstantOverride("separation", field1959_A ? 12 : 0);
		for (int i = 0; i < letters.Length; i++)
		{
			Type1454_t type1454_t = new Type1454_t
			{
				field14117_A = letters[i],
				field14119_A = !field1960_a,
				field14118_A = field1957_A,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
			field1963_A.AddChild(type1454_t, forceReadableName: false, InternalMode.Disabled);
			if (Type976_p.IsMobile)
			{
				type1454_t.MouseFilter = MouseFilterEnum.Stop;
			}
			field1962_A.Add(type1454_t);
			if (!field1959_A)
			{
				field1963_A.AddChild(new Type230_Q
				{
					field1972_A = (i == letters.Length - 1),
					CustomMinimumSize = new Vector2(field1957_A * 0.9f, field1957_A)
				}, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (!field1959_A)
		{
			Ring.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			field1963_A.AddChild(Ring, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public void Method1716_A(int P_0, Type1454_t.State P_1)
	{
		if (P_0 >= 0 && P_0 < field1962_A.Count)
		{
			field1962_A[P_0].Status = P_1;
		}
	}

	public void Method1717_A()
	{
		foreach (Type1454_t item in field1962_A)
		{
			item.Status = Type1454_t.State.Idle;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type227_A.field1964_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.PackedStringArray, "letters", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type227_A.field1965_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "state", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type227_A.field1966_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type227_A.field1964_A && P_1.Count == 1)
		{
			Method1715_A(VariantUtils.ConvertTo<string[]>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type227_A.field1965_a && P_1.Count == 2)
		{
			Method1716_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Type1454_t.State>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type227_A.field1966_B && P_1.Count == 0)
		{
			Method1717_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type227_A.field1964_A)
		{
			return true;
		}
		if (method == Type227_A.field1965_a)
		{
			return true;
		}
		if (method == Type227_A.field1966_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type228_a.field1968_a)
		{
			field1957_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type228_a.field1969_B)
		{
			field1959_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type228_a.field1970_b)
		{
			field1960_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type228_a.field1967_A)
		{
			value = VariantUtils.CreateFrom<Type234_q>(Ring);
			return true;
		}
		if (name == Type228_a.field1968_a)
		{
			value = VariantUtils.CreateFrom(in field1957_A);
			return true;
		}
		if (name == Type228_a.field1969_B)
		{
			value = VariantUtils.CreateFrom(in field1959_A);
			return true;
		}
		if (name == Type228_a.field1970_b)
		{
			value = VariantUtils.CreateFrom(in field1960_a);
			return true;
		}
		if (name == Type228_a.field1971_C)
		{
			value = VariantUtils.CreateFrom(in field1963_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type228_a.field1968_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type228_a.field1969_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type228_a.field1970_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type228_a.field1967_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type228_a.field1971_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type228_a.field1968_a, Variant.From(in field1957_A));
		P_0.AddProperty(Type228_a.field1969_B, Variant.From(in field1959_A));
		P_0.AddProperty(Type228_a.field1970_b, Variant.From(in field1960_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type228_a.field1968_a, out var value))
		{
			field1957_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type228_a.field1969_B, out var value2))
		{
			field1959_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type228_a.field1970_b, out var value3))
		{
			field1960_a = value3.As<bool>();
		}
	}
}
