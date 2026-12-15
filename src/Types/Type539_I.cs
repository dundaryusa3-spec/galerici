using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_G;
using Recovered_c;

namespace Recovered_a;

public class Type539_I : PanelContainer
{
	public class Type540_A : MethodName
	{
		public static readonly StringName field4787_A = "_Ready";

		public static readonly StringName field4788_a = "Refresh";

		public static readonly StringName field4789_B = "TriggerText";

		public static readonly StringName field4790_b = "Detach";
	}

	public class Type541_a : PropertyName
	{
		public static readonly StringName field4791_A = "Screen";

		public static readonly StringName field4792_a = "VoltDown";

		public static readonly StringName field4793_B = "VoltUp";

		public static readonly StringName field4794_b = "TimeDown";

		public static readonly StringName field4795_C = "TimeUp";

		public static readonly StringName field4796_c = "TrigDown";

		public static readonly StringName field4797_D = "TrigUp";

		public static readonly StringName field4798_d = "_game";

		public static readonly StringName field4799_E = "_voltValue";

		public static readonly StringName field4800_e = "_timeValue";

		public static readonly StringName field4801_F = "_trigValue";
	}

	public class Type542_B : SignalName
	{
	}

	private ScopeGame field4776_A;

	private Label field4777_A;

	private Label field4778_a;

	private Label field4779_B;

	[CompilerGenerated]
	private Type544_i field4780_A;

	[CompilerGenerated]
	private Type534_h field4781_A;

	[CompilerGenerated]
	private Type534_h field4782_a;

	[CompilerGenerated]
	private Type534_h field4783_B;

	[CompilerGenerated]
	private Type534_h field4784_b;

	[CompilerGenerated]
	private Type534_h field4785_C;

	[CompilerGenerated]
	private Type534_h field4786_c;

	public Type544_i Screen
	{
		[CompilerGenerated]
		get
		{
			return field4780_A;
		}
		[CompilerGenerated]
		private set
		{
			field4780_A = value;
		}
	}

	public Type534_h VoltDown
	{
		[CompilerGenerated]
		get
		{
			return field4781_A;
		}
		[CompilerGenerated]
		private set
		{
			field4781_A = value;
		}
	}

	public Type534_h VoltUp
	{
		[CompilerGenerated]
		get
		{
			return field4782_a;
		}
		[CompilerGenerated]
		private set
		{
			field4782_a = value;
		}
	}

	public Type534_h TimeDown
	{
		[CompilerGenerated]
		get
		{
			return field4783_B;
		}
		[CompilerGenerated]
		private set
		{
			field4783_B = value;
		}
	}

	public Type534_h TimeUp
	{
		[CompilerGenerated]
		get
		{
			return field4784_b;
		}
		[CompilerGenerated]
		private set
		{
			field4784_b = value;
		}
	}

	public Type534_h TrigDown
	{
		[CompilerGenerated]
		get
		{
			return field4785_C;
		}
		[CompilerGenerated]
		private set
		{
			field4785_C = value;
		}
	}

	public Type534_h TrigUp
	{
		[CompilerGenerated]
		get
		{
			return field4786_c;
		}
		[CompilerGenerated]
		private set
		{
			field4786_c = value;
		}
	}

	public Type539_I()
		: this(null)
	{
	}

	public Type539_I(ScopeGame P_0)
	{
		field4776_A = P_0;
		base.Name = "ScopePanel";
		base.MouseFilter = MouseFilterEnum.Stop;
		base.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		base.CustomMinimumSize = new Vector2(356f, 0f);
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color("#D9CBA6"), 16, 3, new Color("#8E7F5C"), 8, 12f);
		styleBoxFlat.BorderWidthBottom = 8;
		AddThemeStyleboxOverride("panel", styleBoxFlat);
	}

	public override void _Ready()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("OSILOSKOP"), 24, new Color("#4A4130"), false, HorizontalAlignment.Left, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		string text = ((field4776_A == null) ? "" : ((field4776_A.ScopeLevel >= 3) ? Type870_c.Method6855_b("2 kanal") : ((field4776_A.ScopeLevel == 2) ? "digital" : (Type870_c.English ? "analogue" : "analog"))));
		hBoxContainer.AddChild(Type1419_p.Method14071_A(text, 19, new Color("#7A6C4E"), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Screen = new Type544_i(field4776_A);
		vBoxContainer.AddChild(Screen, forceReadableName: false, InternalMode.Disabled);
		if (field4776_A != null)
		{
			vBoxContainer.AddChild(Method4031_A(Type870_c.Method6855_b("TINGGI (Volt/Div)"), Vector2.Down, Vector2.Up, ScopeGame.Knob.Volt, field4776_A.AutoVolt, out field4777_A, out var voltDown, out var voltUp), forceReadableName: false, InternalMode.Disabled);
			VoltDown = voltDown;
			VoltUp = voltUp;
			vBoxContainer.AddChild(Method4031_A(Type870_c.Method6855_b("LEBAR (Time/Div)"), Vector2.Left, Vector2.Right, ScopeGame.Knob.Time, field4776_A.AutoTime, out field4778_a, out var timeDown, out var timeUp), forceReadableName: false, InternalMode.Disabled);
			TimeDown = timeDown;
			TimeUp = timeUp;
			if (field4776_A.NeedsTrigger)
			{
				vBoxContainer.AddChild(Method4031_A("TRIGGER", Vector2.Down, Vector2.Up, ScopeGame.Knob.Trigger, false, out field4779_B, out var trigDown, out var trigUp), forceReadableName: false, InternalMode.Disabled);
				TrigDown = trigDown;
				TrigUp = trigUp;
			}
			Method4032_A();
		}
	}

	private Control Method4031_A(string P_0, Vector2 P_1, Vector2 P_2, ScopeGame.Knob P_3, bool P_4, out Label P_5, out Type534_h P_6, out Type534_h P_7)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		P_6 = new Type534_h
		{
			field4761_A = P_1,
			field4762_A = P_4,
			Name = P_3.ToString() + "Down"
		};
		P_7 = new Type534_h
		{
			field4761_A = P_2,
			field4762_A = P_4,
			Name = P_3.ToString() + "Up"
		};
		P_6.A(delegate
		{
			field4776_A?.Method3905_A(P_3, -1);
		});
		P_7.A(delegate
		{
			field4776_A?.Method3905_A(P_3, 1);
		});
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 17, new Color("#7A6C4E"), true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		P_5 = Type1419_p.Method14071_A("", 25, new Color("#33291A"), false, HorizontalAlignment.Center, true);
		vBoxContainer.AddChild(P_5, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(P_6, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(P_7, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	public void Method4032_A()
	{
		if (field4776_A != null)
		{
			if (field4777_A != null)
			{
				field4777_A.Text = (field4776_A.AutoVolt ? "AUTO" : ScopeGame.Method3892_A(field4776_A.Volt));
			}
			if (field4778_a != null)
			{
				field4778_a.Text = (field4776_A.AutoTime ? "AUTO" : ScopeGame.Method3893_a(field4776_A.Time));
			}
			if (field4779_B != null)
			{
				field4779_B.Text = ((field4776_A.Trigger == 0) ? Type870_c.Method6861_a("scope", "tengah") : Method4033_A(field4776_A.Trigger));
			}
		}
	}

	private static string Method4033_A(int P_0)
	{
		string text = ((P_0 > 0) ? "+" : "") + P_0.ToString(CultureInfo.InvariantCulture);
		if (Math.Abs(P_0) != 1)
		{
			return Type870_c.Method6859_A("{0} kotak", text);
		}
		return string.Format(CultureInfo.InvariantCulture, Type870_c.Method6861_a("satu", "{0} kotak"), text);
	}

	internal void Method4034_a()
	{
		field4776_A = null;
		Screen?.Method4054_A();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type540_A.field4787_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type540_A.field4788_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type540_A.field4789_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "squares", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type540_A.field4790_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type540_A.field4787_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type540_A.field4788_a && P_1.Count == 0)
		{
			Method4032_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type540_A.field4789_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method4033_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type540_A.field4790_b && P_1.Count == 0)
		{
			Method4034_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4037_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type540_A.field4789_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method4033_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type540_A.field4787_A)
		{
			return true;
		}
		if (method == Type540_A.field4788_a)
		{
			return true;
		}
		if (method == Type540_A.field4789_B)
		{
			return true;
		}
		if (method == Type540_A.field4790_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type541_a.field4791_A)
		{
			Screen = VariantUtils.ConvertTo<Type544_i>(in value);
			return true;
		}
		if (name == Type541_a.field4792_a)
		{
			VoltDown = VariantUtils.ConvertTo<Type534_h>(in value);
			return true;
		}
		if (name == Type541_a.field4793_B)
		{
			VoltUp = VariantUtils.ConvertTo<Type534_h>(in value);
			return true;
		}
		if (name == Type541_a.field4794_b)
		{
			TimeDown = VariantUtils.ConvertTo<Type534_h>(in value);
			return true;
		}
		if (name == Type541_a.field4795_C)
		{
			TimeUp = VariantUtils.ConvertTo<Type534_h>(in value);
			return true;
		}
		if (name == Type541_a.field4796_c)
		{
			TrigDown = VariantUtils.ConvertTo<Type534_h>(in value);
			return true;
		}
		if (name == Type541_a.field4797_D)
		{
			TrigUp = VariantUtils.ConvertTo<Type534_h>(in value);
			return true;
		}
		if (name == Type541_a.field4798_d)
		{
			field4776_A = VariantUtils.ConvertTo<ScopeGame>(in value);
			return true;
		}
		if (name == Type541_a.field4799_E)
		{
			field4777_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type541_a.field4800_e)
		{
			field4778_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type541_a.field4801_F)
		{
			field4779_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type541_a.field4791_A)
		{
			value = VariantUtils.CreateFrom<Type544_i>(Screen);
			return true;
		}
		Type534_h from;
		if (name == Type541_a.field4792_a)
		{
			from = VoltDown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type541_a.field4793_B)
		{
			from = VoltUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type541_a.field4794_b)
		{
			from = TimeDown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type541_a.field4795_C)
		{
			from = TimeUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type541_a.field4796_c)
		{
			from = TrigDown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type541_a.field4797_D)
		{
			from = TrigUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type541_a.field4798_d)
		{
			value = VariantUtils.CreateFrom(in field4776_A);
			return true;
		}
		if (name == Type541_a.field4799_E)
		{
			value = VariantUtils.CreateFrom(in field4777_A);
			return true;
		}
		if (name == Type541_a.field4800_e)
		{
			value = VariantUtils.CreateFrom(in field4778_a);
			return true;
		}
		if (name == Type541_a.field4801_F)
		{
			value = VariantUtils.CreateFrom(in field4779_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type541_a.field4798_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4799_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4800_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4801_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4791_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4792_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4793_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4794_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4795_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4796_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type541_a.field4797_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type541_a.field4791_A, Variant.From<Type544_i>(Screen));
		P_0.AddProperty(Type541_a.field4792_a, Variant.From<Type534_h>(VoltDown));
		P_0.AddProperty(Type541_a.field4793_B, Variant.From<Type534_h>(VoltUp));
		P_0.AddProperty(Type541_a.field4794_b, Variant.From<Type534_h>(TimeDown));
		P_0.AddProperty(Type541_a.field4795_C, Variant.From<Type534_h>(TimeUp));
		P_0.AddProperty(Type541_a.field4796_c, Variant.From<Type534_h>(TrigDown));
		P_0.AddProperty(Type541_a.field4797_D, Variant.From<Type534_h>(TrigUp));
		P_0.AddProperty(Type541_a.field4798_d, Variant.From(in field4776_A));
		P_0.AddProperty(Type541_a.field4799_E, Variant.From(in field4777_A));
		P_0.AddProperty(Type541_a.field4800_e, Variant.From(in field4778_a));
		P_0.AddProperty(Type541_a.field4801_F, Variant.From(in field4779_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type541_a.field4791_A, out var value))
		{
			Screen = value.As<Type544_i>();
		}
		if (P_0.TryGetProperty(Type541_a.field4792_a, out var value2))
		{
			VoltDown = value2.As<Type534_h>();
		}
		if (P_0.TryGetProperty(Type541_a.field4793_B, out var value3))
		{
			VoltUp = value3.As<Type534_h>();
		}
		if (P_0.TryGetProperty(Type541_a.field4794_b, out var value4))
		{
			TimeDown = value4.As<Type534_h>();
		}
		if (P_0.TryGetProperty(Type541_a.field4795_C, out var value5))
		{
			TimeUp = value5.As<Type534_h>();
		}
		if (P_0.TryGetProperty(Type541_a.field4796_c, out var value6))
		{
			TrigDown = value6.As<Type534_h>();
		}
		if (P_0.TryGetProperty(Type541_a.field4797_D, out var value7))
		{
			TrigUp = value7.As<Type534_h>();
		}
		if (P_0.TryGetProperty(Type541_a.field4798_d, out var value8))
		{
			field4776_A = value8.As<ScopeGame>();
		}
		if (P_0.TryGetProperty(Type541_a.field4799_E, out var value9))
		{
			field4777_A = value9.As<Label>();
		}
		if (P_0.TryGetProperty(Type541_a.field4800_e, out var value10))
		{
			field4778_a = value10.As<Label>();
		}
		if (P_0.TryGetProperty(Type541_a.field4801_F, out var value11))
		{
			field4779_B = value11.As<Label>();
		}
	}
}
