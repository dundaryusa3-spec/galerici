using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_l;

public class Type1761_m : Type2088_v
{
	public class Type1762_A : Type2089_A
	{
		public static readonly StringName field15406_A = "_Ready";

		public static readonly StringName field15407_a = "Snap";

		public static readonly StringName field15408_B = "PunchMoney";

		public static readonly StringName field15409_b = "PunchStars";

		public static readonly StringName field15410_C = "PunchLevel";

		public static readonly StringName field15411_c = "_Process";
	}

	public class Type1763_a : Type2090_a
	{
		public static readonly StringName field15412_A = "MoneyLabel";

		public static readonly StringName field15413_a = "Stars";

		public static readonly StringName field15414_B = "XpBar";

		public static readonly StringName field15415_b = "_money";

		public static readonly StringName field15416_C = "_repTitle";

		public static readonly StringName field15417_c = "_lvlTitle";

		public static readonly StringName field15418_D = "_xpText";

		public static readonly StringName field15419_d = "_stars";

		public static readonly StringName field15420_E = "_badge";

		public static readonly StringName field15421_e = "_xp";

		public static readonly StringName field15422_F = "_shownMoney";

		public static readonly StringName field15423_f = "_shownStars";

		public static readonly StringName field15424_G = "_shownXp";

		public static readonly StringName field15425_g = "_lastMoneyText";

		public static readonly StringName field15426_H = "_lastXp";

		public static readonly StringName field15427_h = "_lastLevel";

		public static readonly StringName field15428_I = "_lastRepTitle";
	}

	public class Type1764_B : Type2091_B
	{
	}

	private Label field15392_A;

	private Label field15393_a;

	private Label field15394_B;

	private Label field15395_b;

	private Type1464_u field15396_A;

	private Type1753_f field15397_A;

	private Type2071_t field15398_A;

	private double field15399_A;

	private float field15400_A = -1f;

	private float field15401_a = -1f;

	private long field15402_A = long.MinValue;

	private int field15403_A = -1;

	private int field15404_a = -1;

	private string field15405_A;

	public Control MoneyLabel => field15392_A;

	public Control Stars => field15396_A;

	public Control XpBar => field15398_A;

	public Type1761_m()
	{
		field17400_B = 14;
		field17398_A = 16;
		field17399_a = 12;
		field17407_b = true;
		field17401_b = 10;
	}

	public override void _Ready()
	{
		base._Ready();
		base.CustomMinimumSize = new Vector2(396f, 0f);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Money,
			field14191_A = 42f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field15399_A = Type841_x.State?.Money ?? 0;
		field15392_A = Type1419_p.Method14071_A(Type1077_y.Method10139_A((long)field15399_A), 42, Type1419_p.field13939_C, false, HorizontalAlignment.Right, true);
		field15392_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(field15392_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		field15396_A = new Type1464_u
		{
			field14157_A = 26f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer2.AddChild(field15396_A, forceReadableName: false, InternalMode.Disabled);
		field15393_a = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		field15393_a.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.AddChild(field15393_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type2049_R.Method17872_A(8f, new Color(Type1419_p.field13939_C, 0.22f)), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		field15397_A = new Type1753_f();
		hBoxContainer3.AddChild(field15397_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15394_B = Type1419_p.Method14071_A("", 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		field15394_B.ClipText = true;
		vBoxContainer2.AddChild(field15394_B, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
		field15398_A = new Type2071_t
		{
			field17338_a = Type1419_p.field13949_H,
			field17340_A = 12f,
			CustomMinimumSize = new Vector2(120f, 12f),
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		hBoxContainer4.AddChild(field15398_A, forceReadableName: false, InternalMode.Disabled);
		field15395_b = Type1419_p.Method14071_A("", 18, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		hBoxContainer4.AddChild(field15395_b, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method15908_A()
	{
		if (Type841_x.State != null)
		{
			field15399_A = Type841_x.State.Money;
			field15400_A = -1f;
			field15401_a = -1f;
		}
	}

	public void Method15909_a()
	{
		Type1419_p.Method14089_A(field15392_A, 1.07f, 0.2f);
	}

	public void Method15910_B()
	{
		Type1419_p.Method14089_A(field15396_A, 1.18f, 0.24f);
	}

	public void Method15911_b()
	{
		Type1419_p.Method14089_A(field15397_A, 1.3f, 0.3f);
	}

	public override void _Process(double P_0)
	{
		Type867_b state = Type841_x.State;
		if (state == null || !IsVisibleInTree())
		{
			return;
		}
		double num = state.Money;
		if (Math.Abs(num - field15399_A) > 0.5)
		{
			double num2 = (num - field15399_A) * (double)Type1078_Z.Method10151_A(9f, P_0);
			if (Math.Abs(num2) < 1.0)
			{
				num2 = Math.Sign(num - field15399_A);
			}
			field15399_A += num2;
			if (Math.Abs(num - field15399_A) < 1.0)
			{
				field15399_A = num;
			}
		}
		long num3 = (long)Math.Round(field15399_A);
		if (num3 != field15402_A)
		{
			field15402_A = num3;
			field15392_A.Text = Type1077_y.Method10139_A(num3);
			field15392_A.AddThemeColorOverride("font_color", (num3 < 0) ? Type1419_p.field13948_g : Type1419_p.field13939_C);
		}
		float stars = state.Stars;
		field15400_A = ((field15400_A < 0f) ? stars : Mathf.Lerp(field15400_A, stars, Type1078_Z.Method10151_A(6f, P_0)));
		field15396_A.Value = Mathf.Round(field15400_A * 2f) / 2f;
		string text = Type1207_C.Method11550_b(state.Reputation);
		if (text != field15405_A)
		{
			field15405_A = text;
			field15393_a.Text = Type870_c.Method6855_b(text);
		}
		float levelProgress = state.LevelProgress;
		field15401_a = ((field15401_a < 0f) ? levelProgress : Mathf.Lerp(field15401_a, levelProgress, Type1078_Z.Method10151_A(7f, P_0)));
		field15398_A.Value = field15401_a;
		if (state.Level != field15404_a || state.Xp != field15403_A)
		{
			field15404_a = state.Level;
			field15403_A = state.Xp;
			field15397_A.Level = state.Level;
			field15394_B.Text = Type870_c.Method6855_b(state.LevelDef.Title);
			field15395_b.Text = ((state.Level >= Type1082_a.MaxLevel) ? Type870_c.Method6855_b("MAKS") : $"{state.Xp} / {state.XpForNext} XP");
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1762_A.field15406_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1762_A.field15407_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1762_A.field15408_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1762_A.field15409_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1762_A.field15410_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1762_A.field15411_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1762_A.field15406_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1762_A.field15407_a && P_1.Count == 0)
		{
			Method15908_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1762_A.field15408_B && P_1.Count == 0)
		{
			Method15909_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1762_A.field15409_b && P_1.Count == 0)
		{
			Method15910_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1762_A.field15410_C && P_1.Count == 0)
		{
			Method15911_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1762_A.field15411_c && P_1.Count == 1)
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
		if (method == Type1762_A.field15406_A)
		{
			return true;
		}
		if (method == Type1762_A.field15407_a)
		{
			return true;
		}
		if (method == Type1762_A.field15408_B)
		{
			return true;
		}
		if (method == Type1762_A.field15409_b)
		{
			return true;
		}
		if (method == Type1762_A.field15410_C)
		{
			return true;
		}
		if (method == Type1762_A.field15411_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1763_a.field15415_b)
		{
			field15392_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1763_a.field15416_C)
		{
			field15393_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1763_a.field15417_c)
		{
			field15394_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1763_a.field15418_D)
		{
			field15395_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1763_a.field15419_d)
		{
			field15396_A = VariantUtils.ConvertTo<Type1464_u>(in value);
			return true;
		}
		if (name == Type1763_a.field15420_E)
		{
			field15397_A = VariantUtils.ConvertTo<Type1753_f>(in value);
			return true;
		}
		if (name == Type1763_a.field15421_e)
		{
			field15398_A = VariantUtils.ConvertTo<Type2071_t>(in value);
			return true;
		}
		if (name == Type1763_a.field15422_F)
		{
			field15399_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1763_a.field15423_f)
		{
			field15400_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1763_a.field15424_G)
		{
			field15401_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1763_a.field15425_g)
		{
			field15402_A = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type1763_a.field15426_H)
		{
			field15403_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1763_a.field15427_h)
		{
			field15404_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1763_a.field15428_I)
		{
			field15405_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Control from;
		if (name == Type1763_a.field15412_A)
		{
			from = MoneyLabel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1763_a.field15413_a)
		{
			from = Stars;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1763_a.field15414_B)
		{
			from = XpBar;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1763_a.field15415_b)
		{
			value = VariantUtils.CreateFrom(in field15392_A);
			return true;
		}
		if (name == Type1763_a.field15416_C)
		{
			value = VariantUtils.CreateFrom(in field15393_a);
			return true;
		}
		if (name == Type1763_a.field15417_c)
		{
			value = VariantUtils.CreateFrom(in field15394_B);
			return true;
		}
		if (name == Type1763_a.field15418_D)
		{
			value = VariantUtils.CreateFrom(in field15395_b);
			return true;
		}
		if (name == Type1763_a.field15419_d)
		{
			value = VariantUtils.CreateFrom(in field15396_A);
			return true;
		}
		if (name == Type1763_a.field15420_E)
		{
			value = VariantUtils.CreateFrom(in field15397_A);
			return true;
		}
		if (name == Type1763_a.field15421_e)
		{
			value = VariantUtils.CreateFrom(in field15398_A);
			return true;
		}
		if (name == Type1763_a.field15422_F)
		{
			value = VariantUtils.CreateFrom(in field15399_A);
			return true;
		}
		if (name == Type1763_a.field15423_f)
		{
			value = VariantUtils.CreateFrom(in field15400_A);
			return true;
		}
		if (name == Type1763_a.field15424_G)
		{
			value = VariantUtils.CreateFrom(in field15401_a);
			return true;
		}
		if (name == Type1763_a.field15425_g)
		{
			value = VariantUtils.CreateFrom(in field15402_A);
			return true;
		}
		if (name == Type1763_a.field15426_H)
		{
			value = VariantUtils.CreateFrom(in field15403_A);
			return true;
		}
		if (name == Type1763_a.field15427_h)
		{
			value = VariantUtils.CreateFrom(in field15404_a);
			return true;
		}
		if (name == Type1763_a.field15428_I)
		{
			value = VariantUtils.CreateFrom(in field15405_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15415_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15416_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15417_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15418_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15419_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15420_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15421_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1763_a.field15422_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1763_a.field15423_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1763_a.field15424_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1763_a.field15425_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1763_a.field15426_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1763_a.field15427_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1763_a.field15428_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15412_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15413_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1763_a.field15414_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1763_a.field15415_b, Variant.From(in field15392_A));
		P_0.AddProperty(Type1763_a.field15416_C, Variant.From(in field15393_a));
		P_0.AddProperty(Type1763_a.field15417_c, Variant.From(in field15394_B));
		P_0.AddProperty(Type1763_a.field15418_D, Variant.From(in field15395_b));
		P_0.AddProperty(Type1763_a.field15419_d, Variant.From(in field15396_A));
		P_0.AddProperty(Type1763_a.field15420_E, Variant.From(in field15397_A));
		P_0.AddProperty(Type1763_a.field15421_e, Variant.From(in field15398_A));
		P_0.AddProperty(Type1763_a.field15422_F, Variant.From(in field15399_A));
		P_0.AddProperty(Type1763_a.field15423_f, Variant.From(in field15400_A));
		P_0.AddProperty(Type1763_a.field15424_G, Variant.From(in field15401_a));
		P_0.AddProperty(Type1763_a.field15425_g, Variant.From(in field15402_A));
		P_0.AddProperty(Type1763_a.field15426_H, Variant.From(in field15403_A));
		P_0.AddProperty(Type1763_a.field15427_h, Variant.From(in field15404_a));
		P_0.AddProperty(Type1763_a.field15428_I, Variant.From(in field15405_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1763_a.field15415_b, out var value))
		{
			field15392_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15416_C, out var value2))
		{
			field15393_a = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15417_c, out var value3))
		{
			field15394_B = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15418_D, out var value4))
		{
			field15395_b = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15419_d, out var value5))
		{
			field15396_A = value5.As<Type1464_u>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15420_E, out var value6))
		{
			field15397_A = value6.As<Type1753_f>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15421_e, out var value7))
		{
			field15398_A = value7.As<Type2071_t>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15422_F, out var value8))
		{
			field15399_A = value8.As<double>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15423_f, out var value9))
		{
			field15400_A = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15424_G, out var value10))
		{
			field15401_a = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15425_g, out var value11))
		{
			field15402_A = value11.As<long>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15426_H, out var value12))
		{
			field15403_A = value12.As<int>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15427_h, out var value13))
		{
			field15404_a = value13.As<int>();
		}
		if (P_0.TryGetProperty(Type1763_a.field15428_I, out var value14))
		{
			field15405_A = value14.As<string>();
		}
	}
}
