using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;

namespace Recovered_r;

public class Type1980_n : Type2110_U
{
	public class Type1981_A : Type2111_A
	{
		public static readonly StringName field16896_A = "Build";

		public static readonly StringName field16897_a = "_ExitTree";

		public static readonly StringName field16898_B = "OnChanged";

		public static readonly StringName field16899_b = "OnMoney";

		public static readonly StringName field16900_C = "_Process";

		public static readonly StringName field16901_c = "Refill";

		public static readonly StringName field16902_D = "Fill";

		public static readonly StringName field16903_d = "Head";

		public static readonly StringName field16904_E = "AddSaid";

		public static readonly StringName field16905_e = "ButtonNamed";
	}

	public class Type1982_a : Type2112_a
	{
		public static readonly StringName field16906_A = "Inner";

		public static readonly StringName field16907_a = "SaidText";

		public static readonly StringName field16908_B = "Content";

		public static readonly StringName field16909_b = "_dirty";

		public static readonly StringName field16910_C = "_listening";

		public static readonly StringName field16911_c = "Said";

		public static readonly StringName field16912_D = "SaidBad";
	}

	public class Type1983_B : Type2113_B
	{
	}

	protected VBoxContainer field16891_A;

	private bool field16892_A;

	private bool field16893_a;

	protected string field16894_A;

	protected bool field16895_B;

	protected float Inner => field13976_A - 68f;

	public string SaidText => field16894_A ?? "";

	public Type1980_n()
	{
		field13976_A = 980f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 10);
		field16891_A = P_0;
		Virtual_a();
		Type814_X.F(Method17437_B);
		Type814_X.A(Method17438_A);
		field16893_a = true;
	}

	public override void _ExitTree()
	{
		if (field16893_a)
		{
			Type814_X.f(Method17437_B);
			Type814_X.a(Method17438_A);
			field16893_a = false;
		}
		base._ExitTree();
	}

	private void Method17437_B()
	{
		field16892_A = true;
	}

	private void Method17438_A(long P_0, long P_1, string P_2)
	{
		field16892_A = true;
	}

	public override void _Process(double P_0)
	{
		if (field16892_A && !base.IsClosing && field16891_A != null)
		{
			field16892_A = false;
			Method17440_b();
		}
	}

	public void Method17440_b()
	{
		if (field16891_A == null)
		{
			return;
		}
		foreach (Node child in field16891_A.GetChildren())
		{
			field16891_A.RemoveChild(child);
			child.QueueFree();
		}
		Virtual_a();
	}

	protected virtual void Virtual_a()
	{
	}

	protected Control Method17442_A(Type1472_V.Kind P_0, string P_1, string P_2, string P_3 = null)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = P_0,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		if (!string.IsNullOrEmpty(P_2))
		{
			Label label = Type1419_p.Method14073_A(P_2, 21, Type1419_p.field13940_c);
			label.CustomMinimumSize = new Vector2(Inner - ((P_3 != null) ? 360f : 170f), 0f);
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (P_3 != null)
		{
			PanelContainer panelContainer = Type2049_R.Method17855_A(P_3, Type1419_p.field13951_I, Type1419_p.field13956_k, 20);
			panelContainer.Name = "Count";
			hBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		}
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	protected void Method17443_C()
	{
		if (!string.IsNullOrEmpty(field16894_A))
		{
			Control control = Type1976_Q.Method17418_A(field16895_B ? Type1472_V.Kind.Warning : Type1472_V.Kind.Check, field16894_A, field16895_B ? Type1419_p.field13950_h.Darkened(0.15f) : Type1419_p.field13946_f, Inner);
			control.Name = "Said";
			field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public Type1446_h Method17444_A(string P_0)
	{
		return this.Method10164_A<Type1446_h>().FirstOrDefault((Type1446_h type1446_h) => type1446_h.Name == (StringName)P_0 && !type1446_h.IsQueuedForDeletion() && type1446_h.IsVisibleInTree());
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type1981_A.field16896_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1981_A.field16897_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1981_A.field16898_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1981_A.field16899_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1981_A.field16900_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1981_A.field16901_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1981_A.field16902_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1981_A.field16903_d, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "right", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1981_A.field16904_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1981_A.field16905_e, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1981_A.field16896_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16897_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16898_B && P_1.Count == 0)
		{
			Method17437_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16899_b && P_1.Count == 3)
		{
			Method17438_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16900_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16901_c && P_1.Count == 0)
		{
			Method17440_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16902_D && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16903_d && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17442_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3])));
			return true;
		}
		if (method == Type1981_A.field16904_E && P_1.Count == 0)
		{
			Method17443_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1981_A.field16905_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method17444_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1981_A.field16896_A)
		{
			return true;
		}
		if (method == Type1981_A.field16897_a)
		{
			return true;
		}
		if (method == Type1981_A.field16898_B)
		{
			return true;
		}
		if (method == Type1981_A.field16899_b)
		{
			return true;
		}
		if (method == Type1981_A.field16900_C)
		{
			return true;
		}
		if (method == Type1981_A.field16901_c)
		{
			return true;
		}
		if (method == Type1981_A.field16902_D)
		{
			return true;
		}
		if (method == Type1981_A.field16903_d)
		{
			return true;
		}
		if (method == Type1981_A.field16904_E)
		{
			return true;
		}
		if (method == Type1981_A.field16905_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1982_a.field16908_B)
		{
			field16891_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1982_a.field16909_b)
		{
			field16892_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1982_a.field16910_C)
		{
			field16893_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1982_a.field16911_c)
		{
			field16894_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1982_a.field16912_D)
		{
			field16895_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1982_a.field16906_A)
		{
			value = VariantUtils.CreateFrom<float>(Inner);
			return true;
		}
		if (name == Type1982_a.field16907_a)
		{
			value = VariantUtils.CreateFrom<string>(SaidText);
			return true;
		}
		if (name == Type1982_a.field16908_B)
		{
			value = VariantUtils.CreateFrom(in field16891_A);
			return true;
		}
		if (name == Type1982_a.field16909_b)
		{
			value = VariantUtils.CreateFrom(in field16892_A);
			return true;
		}
		if (name == Type1982_a.field16910_C)
		{
			value = VariantUtils.CreateFrom(in field16893_a);
			return true;
		}
		if (name == Type1982_a.field16911_c)
		{
			value = VariantUtils.CreateFrom(in field16894_A);
			return true;
		}
		if (name == Type1982_a.field16912_D)
		{
			value = VariantUtils.CreateFrom(in field16895_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1982_a.field16908_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1982_a.field16909_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1982_a.field16910_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1982_a.field16911_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1982_a.field16912_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1982_a.field16906_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1982_a.field16907_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1982_a.field16908_B, Variant.From(in field16891_A));
		P_0.AddProperty(Type1982_a.field16909_b, Variant.From(in field16892_A));
		P_0.AddProperty(Type1982_a.field16910_C, Variant.From(in field16893_a));
		P_0.AddProperty(Type1982_a.field16911_c, Variant.From(in field16894_A));
		P_0.AddProperty(Type1982_a.field16912_D, Variant.From(in field16895_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1982_a.field16908_B, out var value))
		{
			field16891_A = value.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1982_a.field16909_b, out var value2))
		{
			field16892_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1982_a.field16910_C, out var value3))
		{
			field16893_a = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1982_a.field16911_c, out var value4))
		{
			field16894_A = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type1982_a.field16912_D, out var value5))
		{
			field16895_B = value5.As<bool>();
		}
	}
}
