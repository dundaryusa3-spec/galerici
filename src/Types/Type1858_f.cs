using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type1858_f : Type2110_U
{
	public class Type1859_A : Type2111_A
	{
		public static readonly StringName field15779_A = "_Ready";

		public static readonly StringName field15780_a = "Build";

		public static readonly StringName field15781_B = "OnNext";

		public static readonly StringName field15782_b = "Next";

		public static readonly StringName field15783_C = "_UnhandledKeyInput";
	}

	public class Type1860_a : Type2112_a
	{
		public static readonly StringName field15784_A = "Shown";

		public static readonly StringName field15785_a = "Count";

		public static readonly StringName field15786_B = "Finished";

		public static readonly StringName field15787_b = "Message";

		public static readonly StringName field15788_C = "Summary";

		public static readonly StringName field15789_c = "_summary";

		public static readonly StringName field15790_D = "_last";

		public static readonly StringName field15791_d = "_text";

		public static readonly StringName field15792_E = "_page";

		public static readonly StringName field15793_e = "_sum";

		public static readonly StringName field15794_F = "_stars";

		public static readonly StringName field15795_f = "_next";

		public static readonly StringName field15796_G = "_index";

		public static readonly StringName field15797_g = "_swapping";

		public static readonly StringName field15798_H = "_tween";

		public static readonly StringName field15799_h = "Trust";
	}

	public class Type1861_B : Type2113_B
	{
	}

	private readonly Type1113_K field15766_A;

	private readonly List<string> field15767_A;

	private readonly string field15768_A;

	private readonly string field15769_a;

	private Label field15770_A;

	private Label field15771_a;

	private Label field15772_B;

	private Control field15773_A;

	private Type1446_h field15774_A;

	private int field15775_A = -1;

	private bool field15776_A;

	private Tween field15777_A;

	public int field15778_a = -1;

	public int Shown => field15775_A + 1;

	public int Count => field15767_A.Count;

	public bool Finished => field15775_A >= field15767_A.Count - 1;

	public string Message => field15770_A?.Text ?? "";

	public string Summary
	{
		get
		{
			Label label = field15772_B;
			if (label == null || !label.Visible)
			{
				return "";
			}
			return field15772_B.Text;
		}
	}

	public Type1858_f()
		: this(null, new List<string> { "" }, null, null)
	{
	}

	public Type1858_f(Type1113_K P_0, List<string> P_1, string P_2, string P_3)
	{
		field15766_A = P_0;
		field15767_A = ((P_1 != null && P_1.Count > 0) ? P_1 : new List<string> { "" });
		field15768_A = P_2;
		field15769_a = P_3 ?? Type870_c.Method6855_b("Lanjut");
		field13976_A = 980f;
		field13974_a = false;
		field13975_B = false;
		field13979_A = "paper_rustle";
	}

	public override void _Ready()
	{
		base._Ready();
		Type2049_R.Method17870_A(this, 0.35f, delegate
		{
			if (field15775_A < 0)
			{
				Method16383_B();
			}
		});
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (field15766_A != null && Type2049_R.Method17842_A(field15766_A.Model))
		{
			vBoxContainer.AddChild(new Type1959_o(field15766_A.Model, field15766_A.Name, new Vector2(210f, 244f), Type1844_k.Method16313_A(field15766_A))
			{
				field16761_A = -1.5f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			vBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Person,
				field17310_A = 150f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		PanelContainer panelContainer = Type2049_R.Method17855_A("Klub Antika".ToUpperInvariant(), Type1419_p.field13951_I, Type1419_p.field13956_k, 16);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(12);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(field15766_A?.Name ?? "", 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		field15771_a = Type1419_p.Method14071_A("", 20, Type1419_p.field13941_D, true, HorizontalAlignment.Left);
		field15771_a.Name = "StoryPage";
		hBoxContainer2.AddChild(field15771_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type2049_R.Method17872_A(8f, new Color(Type1419_p.field13939_C, 0.18f)), forceReadableName: false, InternalMode.Disabled);
		field15770_A = Type1419_p.Method14073_A("", 27, Type1419_p.field13939_C);
		field15770_A.Name = "StoryText";
		field15770_A.CustomMinimumSize = new Vector2(620f, 170f);
		field15770_A.VerticalAlignment = VerticalAlignment.Center;
		field15770_A.Modulate = new Color(1f, 1f, 1f, 0f);
		vBoxContainer2.AddChild(field15770_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		hBoxContainer3.CustomMinimumSize = new Vector2(0f, 34f);
		field15772_B = Type1419_p.Method14073_A(field15768_A ?? "", 21, Type1419_p.field13946_f, true);
		field15772_B.Name = "StorySummary";
		field15772_B.CustomMinimumSize = new Vector2((field15778_a >= 0) ? 470 : 620, 0f);
		field15772_B.Visible = false;
		hBoxContainer3.AddChild(field15772_B, forceReadableName: false, InternalMode.Disabled);
		if (field15778_a >= 0)
		{
			field15773_A = Type1844_k.Method16314_A(field15778_a, 26f);
			field15773_A.Visible = false;
			hBoxContainer3.AddChild(field15773_A, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(14);
		hBoxContainer4.Alignment = BoxContainer.AlignmentMode.End;
		field15774_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjut"), BtnStyle.Cream, 26, Method16382_a);
		field15774_A.Name = "StoryNext";
		field15774_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer4.AddChild(field15774_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method16382_a()
	{
		if (!base.IsClosing && !field15776_A)
		{
			if (Finished)
			{
				Method14116_C();
			}
			else
			{
				Method16383_B();
			}
		}
	}

	public void Method16383_B()
	{
		if (base.IsClosing || Finished)
		{
			return;
		}
		field15775_A++;
		bool field15802_A = Finished;
		field15771_a.Text = $"{field15775_A + 1} / {field15767_A.Count}";
		field15774_A.Text = (field15802_A ? field15769_a : Type870_c.Method6855_b("Lanjut"));
		field15774_A.Style = (field15802_A ? BtnStyle.Yellow : BtnStyle.Cream);
		string field15801_A = field15767_A[field15775_A];
		field15777_A?.Kill();
		field15777_A = CreateTween();
		field15776_A = true;
		field15777_A.TweenProperty(field15770_A, "modulate:a", 0f, (field15770_A.Modulate.A > 0.01f) ? 0.18f : 0.01f);
		field15777_A.TweenCallback(Callable.From(delegate
		{
			field15770_A.Text = field15801_A;
			field15772_B.Visible = field15802_A && !string.IsNullOrEmpty(field15768_A);
			if (field15773_A != null)
			{
				field15773_A.Visible = field15772_B.Visible;
			}
			field15776_A = false;
		}));
		field15777_A.TweenProperty(field15770_A, "modulate:a", 1f, 0.3499999940395355);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && (inputEventKey.Keycode == Key.Enter || inputEventKey.Keycode == Key.KpEnter || inputEventKey.Keycode == Key.Space) && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			Method16382_a();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1859_A.field15779_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1859_A.field15780_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1859_A.field15781_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1859_A.field15782_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1859_A.field15783_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1859_A.field15779_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1859_A.field15780_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1859_A.field15781_B && P_1.Count == 0)
		{
			Method16382_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1859_A.field15782_b && P_1.Count == 0)
		{
			Method16383_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1859_A.field15783_C && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1859_A.field15779_A)
		{
			return true;
		}
		if (method == Type1859_A.field15780_a)
		{
			return true;
		}
		if (method == Type1859_A.field15781_B)
		{
			return true;
		}
		if (method == Type1859_A.field15782_b)
		{
			return true;
		}
		if (method == Type1859_A.field15783_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1860_a.field15791_d)
		{
			field15770_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1860_a.field15792_E)
		{
			field15771_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1860_a.field15793_e)
		{
			field15772_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1860_a.field15794_F)
		{
			field15773_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1860_a.field15795_f)
		{
			field15774_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1860_a.field15796_G)
		{
			field15775_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1860_a.field15797_g)
		{
			field15776_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1860_a.field15798_H)
		{
			field15777_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type1860_a.field15799_h)
		{
			field15778_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		int from;
		if (name == Type1860_a.field15784_A)
		{
			from = Shown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1860_a.field15785_a)
		{
			from = Count;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1860_a.field15786_B)
		{
			value = VariantUtils.CreateFrom<bool>(Finished);
			return true;
		}
		string from2;
		if (name == Type1860_a.field15787_b)
		{
			from2 = Message;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1860_a.field15788_C)
		{
			from2 = Summary;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1860_a.field15789_c)
		{
			value = VariantUtils.CreateFrom(in field15768_A);
			return true;
		}
		if (name == Type1860_a.field15790_D)
		{
			value = VariantUtils.CreateFrom(in field15769_a);
			return true;
		}
		if (name == Type1860_a.field15791_d)
		{
			value = VariantUtils.CreateFrom(in field15770_A);
			return true;
		}
		if (name == Type1860_a.field15792_E)
		{
			value = VariantUtils.CreateFrom(in field15771_a);
			return true;
		}
		if (name == Type1860_a.field15793_e)
		{
			value = VariantUtils.CreateFrom(in field15772_B);
			return true;
		}
		if (name == Type1860_a.field15794_F)
		{
			value = VariantUtils.CreateFrom(in field15773_A);
			return true;
		}
		if (name == Type1860_a.field15795_f)
		{
			value = VariantUtils.CreateFrom(in field15774_A);
			return true;
		}
		if (name == Type1860_a.field15796_G)
		{
			value = VariantUtils.CreateFrom(in field15775_A);
			return true;
		}
		if (name == Type1860_a.field15797_g)
		{
			value = VariantUtils.CreateFrom(in field15776_A);
			return true;
		}
		if (name == Type1860_a.field15798_H)
		{
			value = VariantUtils.CreateFrom(in field15777_A);
			return true;
		}
		if (name == Type1860_a.field15799_h)
		{
			value = VariantUtils.CreateFrom(in field15778_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1860_a.field15789_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1860_a.field15790_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1860_a.field15791_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1860_a.field15792_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1860_a.field15793_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1860_a.field15794_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1860_a.field15795_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1860_a.field15796_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1860_a.field15797_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1860_a.field15798_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1860_a.field15799_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1860_a.field15784_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1860_a.field15785_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1860_a.field15786_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1860_a.field15787_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1860_a.field15788_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1860_a.field15791_d, Variant.From(in field15770_A));
		P_0.AddProperty(Type1860_a.field15792_E, Variant.From(in field15771_a));
		P_0.AddProperty(Type1860_a.field15793_e, Variant.From(in field15772_B));
		P_0.AddProperty(Type1860_a.field15794_F, Variant.From(in field15773_A));
		P_0.AddProperty(Type1860_a.field15795_f, Variant.From(in field15774_A));
		P_0.AddProperty(Type1860_a.field15796_G, Variant.From(in field15775_A));
		P_0.AddProperty(Type1860_a.field15797_g, Variant.From(in field15776_A));
		P_0.AddProperty(Type1860_a.field15798_H, Variant.From(in field15777_A));
		P_0.AddProperty(Type1860_a.field15799_h, Variant.From(in field15778_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1860_a.field15791_d, out var value))
		{
			field15770_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15792_E, out var value2))
		{
			field15771_a = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15793_e, out var value3))
		{
			field15772_B = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15794_F, out var value4))
		{
			field15773_A = value4.As<Control>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15795_f, out var value5))
		{
			field15774_A = value5.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15796_G, out var value6))
		{
			field15775_A = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15797_g, out var value7))
		{
			field15776_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15798_H, out var value8))
		{
			field15777_A = value8.As<Tween>();
		}
		if (P_0.TryGetProperty(Type1860_a.field15799_h, out var value9))
		{
			field15778_a = value9.As<int>();
		}
	}

	[CompilerGenerated]
	private void Method16393_b()
	{
		if (field15775_A < 0)
		{
			Method16383_B();
		}
	}
}
