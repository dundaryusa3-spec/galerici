using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_g;

public class Type719_T : Type1441_S
{
	public class Type720_A : Type1442_A
	{
		public static readonly StringName field6972_A = "_Ready";

		public static readonly StringName field6973_a = "Tick";

		public static readonly StringName field6974_B = "Refresh";

		public static readonly StringName field6975_b = "Detach";
	}

	public class Type721_a : Type1443_a
	{
		public static readonly StringName field6976_A = "CutButton";

		public static readonly StringName field6977_a = "_game";

		public static readonly StringName field6978_B = "_name";

		public static readonly StringName field6979_b = "_count";

		public static readonly StringName field6980_C = "_goal";

		public static readonly StringName field6981_c = "_bar";
	}

	public class Type722_B : Type1444_B
	{
	}

	private WindGame field6966_A;

	private Label field6967_A;

	private Label field6968_a;

	private Label field6969_B;

	private Type247_S field6970_A;

	[CompilerGenerated]
	private Type1446_h field6971_A;

	public Type1446_h CutButton
	{
		[CompilerGenerated]
		get
		{
			return field6971_A;
		}
		[CompilerGenerated]
		private set
		{
			field6971_A = value;
		}
	}

	public Type719_T()
		: this(null)
	{
	}

	public Type719_T(WindGame P_0)
	{
		field6966_A = P_0;
		field14050_A = false;
		field14051_a = false;
		field14054_A = 20;
		base.CustomMinimumSize = new Vector2(452f, 0f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		base._Ready();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("PENGHITUNG LILITAN"), 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		field6967_A = Type1419_p.Method14071_A("", 23, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		vBoxContainer.AddChild(field6967_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		field6968_a = Type1419_p.Method14071_A("0", 78, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		field6969_B = Type1419_p.Method14071_A("/ 0", 36, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field6969_B.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(field6968_a, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(field6969_B, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field6970_A = new Type247_S
		{
			CustomMinimumSize = new Vector2(0f, 30f)
		};
		vBoxContainer.AddChild(field6970_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		CutButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Potong Kawat"), BtnStyle.Yellow, 30, delegate
		{
			field6966_A?.Method5528_f();
		});
		CutButton.Name = "CutButton";
		CutButton.CustomMinimumSize = new Vector2(0f, 88f);
		vBoxContainer.AddChild(CutButton, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			vBoxContainer.AddChild(Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[Spasi] Potong Kawat")) + "[/center]", 22), forceReadableName: false, InternalMode.Disabled);
		}
		Method5559_a();
	}

	public void Method5558_A()
	{
		if (field6968_a != null && GodotObject.IsInstanceValid(field6968_a))
		{
			Type1419_p.Method14089_A(field6968_a, 1.06f, 0.1f);
		}
	}

	public void Method5559_a()
	{
		if (field6966_A != null && field6968_a != null && GodotObject.IsInstanceValid(field6968_a))
		{
			int count = field6966_A.Count;
			int target = field6966_A.Target;
			float tolerance = field6966_A.Tolerance;
			field6967_A.Text = ((field6966_A.Targets.Count > 1) ? Type870_c.Method6859_A("{0} ({1} dari {2})", field6966_A.CoilName, field6966_A.CoilIndex + 1, field6966_A.Targets.Count) : Type870_c.Method6855_b("Satu putaran engkol = 10 lilitan"));
			field6968_a.Text = count.ToString();
			field6969_B.Text = $"/ {target}";
			Color color = (((float)Mathf.Abs(count - target) <= tolerance) ? Type1419_p.field13946_f : ((count > target) ? Type1419_p.field13948_g : Type1419_p.field13939_C));
			field6968_a.AddThemeColorOverride("font_color", color);
			float num = (float)target + 60f;
			field6970_A.Value = (float)count / num;
			field6970_A.field2030_A = ((float)target - 30f) / num;
			field6970_A.field2031_a = ((float)target + 30f) / num;
			field6970_A.field2032_B = ((float)target - tolerance) / num;
			field6970_A.field2033_b = ((float)target + tolerance) / num;
			field6970_A.field2035_a = (((float)count > (float)target + tolerance) ? Type1419_p.field13947_G : Type1419_p.field13943_E);
		}
	}

	internal void Method5560_B()
	{
		field6966_A = null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type720_A.field6972_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type720_A.field6973_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type720_A.field6974_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type720_A.field6975_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type720_A.field6972_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type720_A.field6973_a && P_1.Count == 0)
		{
			Method5558_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type720_A.field6974_B && P_1.Count == 0)
		{
			Method5559_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type720_A.field6975_b && P_1.Count == 0)
		{
			Method5560_B();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type720_A.field6972_A)
		{
			return true;
		}
		if (method == Type720_A.field6973_a)
		{
			return true;
		}
		if (method == Type720_A.field6974_B)
		{
			return true;
		}
		if (method == Type720_A.field6975_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type721_a.field6976_A)
		{
			CutButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type721_a.field6977_a)
		{
			field6966_A = VariantUtils.ConvertTo<WindGame>(in value);
			return true;
		}
		if (name == Type721_a.field6978_B)
		{
			field6967_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type721_a.field6979_b)
		{
			field6968_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type721_a.field6980_C)
		{
			field6969_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type721_a.field6981_c)
		{
			field6970_A = VariantUtils.ConvertTo<Type247_S>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type721_a.field6976_A)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(CutButton);
			return true;
		}
		if (name == Type721_a.field6977_a)
		{
			value = VariantUtils.CreateFrom(in field6966_A);
			return true;
		}
		if (name == Type721_a.field6978_B)
		{
			value = VariantUtils.CreateFrom(in field6967_A);
			return true;
		}
		if (name == Type721_a.field6979_b)
		{
			value = VariantUtils.CreateFrom(in field6968_a);
			return true;
		}
		if (name == Type721_a.field6980_C)
		{
			value = VariantUtils.CreateFrom(in field6969_B);
			return true;
		}
		if (name == Type721_a.field6981_c)
		{
			value = VariantUtils.CreateFrom(in field6970_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type721_a.field6977_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type721_a.field6978_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type721_a.field6979_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type721_a.field6980_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type721_a.field6981_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type721_a.field6976_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type721_a.field6976_A, Variant.From<Type1446_h>(CutButton));
		P_0.AddProperty(Type721_a.field6977_a, Variant.From(in field6966_A));
		P_0.AddProperty(Type721_a.field6978_B, Variant.From(in field6967_A));
		P_0.AddProperty(Type721_a.field6979_b, Variant.From(in field6968_a));
		P_0.AddProperty(Type721_a.field6980_C, Variant.From(in field6969_B));
		P_0.AddProperty(Type721_a.field6981_c, Variant.From(in field6970_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type721_a.field6976_A, out var value))
		{
			CutButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type721_a.field6977_a, out var value2))
		{
			field6966_A = value2.As<WindGame>();
		}
		if (P_0.TryGetProperty(Type721_a.field6978_B, out var value3))
		{
			field6967_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type721_a.field6979_b, out var value4))
		{
			field6968_a = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type721_a.field6980_C, out var value5))
		{
			field6969_B = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type721_a.field6981_c, out var value6))
		{
			field6970_A = value6.As<Type247_S>();
		}
	}

	[CompilerGenerated]
	private void Method5569_b()
	{
		field6966_A?.Method5528_f();
	}
}
