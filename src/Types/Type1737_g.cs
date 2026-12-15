using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_c;

namespace Recovered_l;

public class Type1737_g : Type2088_v
{
	public class Type1738_A : Type2089_A
	{
		public static readonly StringName field15313_A = "_Ready";

		public static readonly StringName field15314_a = "SyncNote";

		public static readonly StringName field15315_B = "_Process";
	}

	public class Type1739_a : Type2090_a
	{
		public static readonly StringName field15316_A = "Sign";

		public static readonly StringName field15317_a = "_day";

		public static readonly StringName field15318_B = "_time";

		public static readonly StringName field15319_b = "_bar";

		public static readonly StringName field15320_C = "_lastMinute";

		public static readonly StringName field15321_c = "_lastDay";

		public static readonly StringName field15322_D = "_note";
	}

	public class Type1740_B : Type2091_B
	{
	}

	private Label field15306_A;

	private Label field15307_a;

	private Type1741_F field15308_A;

	[CompilerGenerated]
	private Type1745_i field15309_A;

	private int field15310_A = -1;

	private int field15311_a = -1;

	private Label field15312_B;

	public Type1745_i Sign
	{
		[CompilerGenerated]
		get
		{
			return field15309_A;
		}
		[CompilerGenerated]
		private set
		{
			field15309_A = value;
		}
	}

	public Type1737_g()
	{
		field17400_B = 14;
		field17398_A = 14;
		field17399_a = 12;
		field17407_b = true;
		field17401_b = 10;
	}

	public override void _Ready()
	{
		base._Ready();
		base.CustomMinimumSize = new Vector2(408f, 0f);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Calendar,
			field14190_A = Type1419_p.field13939_C,
			field14191_A = 28f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field15306_A = Type1419_p.Method14071_A("HARI 1 · SENIN", 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		hBoxContainer.AddChild(field15306_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		Sign = new Type1745_i();
		hBoxContainer.AddChild(Sign, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
		hBoxContainer2.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Clock,
			field14190_A = Type1419_p.field13939_C,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field15307_a = Type1419_p.Method14071_A("08:00", 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		field15307_a.CustomMinimumSize = new Vector2(112f, 0f);
		hBoxContainer2.AddChild(field15307_a, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(1);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15308_A = new Type1741_F
		{
			CustomMinimumSize = new Vector2(180f, 18f)
		};
		vBoxContainer2.AddChild(field15308_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(0);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A("08:00", 16, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A("17:00", 16, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field15312_B = Type1419_p.Method14071_A("", 16, Type1419_p.field13950_h.Darkened(0.25f), true, HorizontalAlignment.Left);
		field15312_B.Name = "ClockNote";
		field15312_B.Visible = false;
		hBoxContainer3.AddChild(field15312_B, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.MoveChild(field15312_B, 2);
		Control control = Type2049_R.Method17853_A(Type1419_p.Method14080_A());
		hBoxContainer3.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.MoveChild(control, 3);
	}

	private void Method15774_A()
	{
		Type1218_G sim = Type841_x.Sim;
		string text = ((sim == null || !sim.DayActive) ? "" : (sim.OvertimeActive ? Type870_c.Method6859_A("LEMBUR s/d {0}", Type1077_y.Method10143_A(1260f)) : (sim.NightActive ? Type870_c.Method6859_A("PROYEK s/d {0}", Type1077_y.Method10143_A(1320f)) : (sim.TiredNow ? sim.TiredShort : ""))));
		if (!(field15312_B.Text == text))
		{
			field15312_B.Text = text;
			field15312_B.Visible = text != "";
		}
	}

	public override void _Process(double P_0)
	{
		Type867_b state = Type841_x.State;
		if (state != null && IsVisibleInTree())
		{
			int num = Mathf.FloorToInt(state.Minute);
			if (num != field15310_A)
			{
				field15310_A = num;
				field15307_a.Text = Type1077_y.Method10143_A(state.Minute);
				bool flag = state.Minute >= 1020f;
				field15307_a.AddThemeColorOverride("font_color", flag ? Type1419_p.field13948_g : Type1419_p.field13939_C);
			}
			Method15774_A();
			field15308_A.Value = (state.Minute - 480f) / 540f;
			if (state.Day != field15311_a)
			{
				field15311_a = state.Day;
				field15306_A.Text = Type870_c.Method6859_A("HARI {0} · {1}", state.Day, Type870_c.Method6861_a("hari-hud", Type1207_C.Method11551_A(state.Day)).ToUpperInvariant());
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1738_A.field15313_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1738_A.field15314_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1738_A.field15315_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1738_A.field15313_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1738_A.field15314_a && P_1.Count == 0)
		{
			Method15774_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1738_A.field15315_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1738_A.field15313_A)
		{
			return true;
		}
		if (method == Type1738_A.field15314_a)
		{
			return true;
		}
		if (method == Type1738_A.field15315_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1739_a.field15316_A)
		{
			Sign = VariantUtils.ConvertTo<Type1745_i>(in value);
			return true;
		}
		if (name == Type1739_a.field15317_a)
		{
			field15306_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1739_a.field15318_B)
		{
			field15307_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1739_a.field15319_b)
		{
			field15308_A = VariantUtils.ConvertTo<Type1741_F>(in value);
			return true;
		}
		if (name == Type1739_a.field15320_C)
		{
			field15310_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1739_a.field15321_c)
		{
			field15311_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1739_a.field15322_D)
		{
			field15312_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1739_a.field15316_A)
		{
			value = VariantUtils.CreateFrom<Type1745_i>(Sign);
			return true;
		}
		if (name == Type1739_a.field15317_a)
		{
			value = VariantUtils.CreateFrom(in field15306_A);
			return true;
		}
		if (name == Type1739_a.field15318_B)
		{
			value = VariantUtils.CreateFrom(in field15307_a);
			return true;
		}
		if (name == Type1739_a.field15319_b)
		{
			value = VariantUtils.CreateFrom(in field15308_A);
			return true;
		}
		if (name == Type1739_a.field15320_C)
		{
			value = VariantUtils.CreateFrom(in field15310_A);
			return true;
		}
		if (name == Type1739_a.field15321_c)
		{
			value = VariantUtils.CreateFrom(in field15311_a);
			return true;
		}
		if (name == Type1739_a.field15322_D)
		{
			value = VariantUtils.CreateFrom(in field15312_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1739_a.field15317_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1739_a.field15318_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1739_a.field15319_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1739_a.field15316_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1739_a.field15320_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1739_a.field15321_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1739_a.field15322_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1739_a.field15316_A, Variant.From<Type1745_i>(Sign));
		P_0.AddProperty(Type1739_a.field15317_a, Variant.From(in field15306_A));
		P_0.AddProperty(Type1739_a.field15318_B, Variant.From(in field15307_a));
		P_0.AddProperty(Type1739_a.field15319_b, Variant.From(in field15308_A));
		P_0.AddProperty(Type1739_a.field15320_C, Variant.From(in field15310_A));
		P_0.AddProperty(Type1739_a.field15321_c, Variant.From(in field15311_a));
		P_0.AddProperty(Type1739_a.field15322_D, Variant.From(in field15312_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1739_a.field15316_A, out var value))
		{
			Sign = value.As<Type1745_i>();
		}
		if (P_0.TryGetProperty(Type1739_a.field15317_a, out var value2))
		{
			field15306_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1739_a.field15318_B, out var value3))
		{
			field15307_a = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1739_a.field15319_b, out var value4))
		{
			field15308_A = value4.As<Type1741_F>();
		}
		if (P_0.TryGetProperty(Type1739_a.field15320_C, out var value5))
		{
			field15310_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1739_a.field15321_c, out var value6))
		{
			field15311_a = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type1739_a.field15322_D, out var value7))
		{
			field15312_B = value7.As<Label>();
		}
	}
}
