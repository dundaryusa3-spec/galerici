using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_c;
using ServisJaya;

namespace Recovered_M;

public class Type1972_o : Type2088_v
{
	public class Type1973_A : Type2089_A
	{
		public static readonly StringName field16871_A = "SetPrice";

		public static readonly StringName field16872_a = "_Ready";

		public static readonly StringName field16873_B = "MarkRefused";

		public static readonly StringName field16874_b = "MarkChosen";
	}

	public class Type1974_a : Type2090_a
	{
		public static readonly StringName field16875_A = "_tier";

		public static readonly StringName field16876_a = "_price";

		public static readonly StringName field16877_B = "_profit";

		public static readonly StringName field16878_b = "_chance";

		public static readonly StringName field16879_C = "_face";

		public static readonly StringName field16880_c = "_mood";

		public static readonly StringName field16881_D = "_priceLabel";

		public static readonly StringName field16882_d = "_profitCaption";

		public static readonly StringName field16883_E = "_profitValue";

		public static readonly StringName field16884_e = "_band";
	}

	public class Type1975_B : Type2091_B
	{
	}

	private readonly PriceTier field16861_A;

	private long field16862_A;

	private long field16863_a;

	private readonly float field16864_A;

	private Type1472_V field16865_A;

	private Label field16866_A;

	private Label field16867_a;

	private Label field16868_B;

	private Label field16869_b;

	private PanelContainer field16870_A;

	public void Method17393_A(long P_0, long P_1)
	{
		field16862_A = P_0;
		field16863_a = P_1;
		if (field16867_a != null)
		{
			field16867_a.Text = Type1077_y.Method10139_A(P_0);
			field16868_B.Text = ((P_1 >= 0) ? Type870_c.Method6855_b("Perkiraan untung") : Type870_c.Method6855_b("Perkiraan rugi"));
			field16869_b.Text = Type1077_y.Method10139_A(Math.Abs(P_1));
			field16869_b.AddThemeColorOverride("font_color", (P_1 >= 0) ? Type1419_p.field13946_f : Type1419_p.field13948_g);
			if (IsInsideTree())
			{
				Type1419_p.Method14089_A(field16867_a, 1.08f, 0.2f);
			}
		}
	}

	public Type1972_o(PriceTier P_0, long P_1, long P_2, float P_3)
	{
		field16861_A = P_0;
		field16862_A = P_1;
		field16863_a = P_2;
		field16864_A = P_3;
		field17406_B = true;
		field17398_A = 14;
		field17399_a = 12;
		field17400_B = 12;
		field17401_b = 8;
		field17396_A = Type1419_p.field13936_a;
		field17408_A = "ui_confirm";
	}

	public override void _Ready()
	{
		base._Ready();
		base.CustomMinimumSize = new Vector2(300f, 0f);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Color color = Type2049_R.Method17848_A(field16861_A);
		Color value = ((field16861_A == PriceTier.Wajar) ? Type1419_p.field13939_C : Type1419_p.field13955_K);
		field16870_A = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(color, 8);
		styleBoxFlat.BorderWidthBottom = 4;
		styleBoxFlat.BorderColor = color.Darkened(0.22f);
		styleBoxFlat.ContentMarginLeft = 10f;
		styleBoxFlat.ContentMarginRight = 10f;
		styleBoxFlat.ContentMarginTop = 3f;
		styleBoxFlat.ContentMarginBottom = 7f;
		field16870_A.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(new Type2067_T(((int)(field16861_A + 1)).ToString(), 18, true), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11549_A(field16861_A)).ToUpperInvariant(), 30, value, false, HorizontalAlignment.Center, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14080_A(30f), forceReadableName: false, InternalMode.Disabled);
		field16870_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(field16870_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		field16867_a = Type1419_p.Method14071_A(Type1077_y.Method10139_A(field16862_A), 48, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true);
		vBoxContainer.AddChild(field16867_a, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		field16868_B = Type1419_p.Method14071_A((field16863_a >= 0) ? Type870_c.Method6855_b("Perkiraan untung") : Type870_c.Method6855_b("Perkiraan rugi"), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		hBoxContainer2.AddChild(field16868_B, forceReadableName: false, InternalMode.Disabled);
		field16869_b = Type1419_p.Method14071_A(Type1077_y.Method10139_A(Math.Abs(field16863_a)), 22, (field16863_a >= 0) ? Type1419_p.field13946_f : Type1419_p.field13948_g, true, HorizontalAlignment.Left);
		hBoxContainer2.AddChild(field16869_b, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type2049_R.Method17872_A(12f, new Color(Type1419_p.field13939_C, 0.2f)), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.Center;
		field16865_A = new Type1472_V
		{
			field14189_A = Type2049_R.Method17846_A(field16864_A),
			field14191_A = 44f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer3.AddChild(field16865_A, forceReadableName: false, InternalMode.Disabled);
		field16866_A = Type1419_p.Method14071_A(Type2049_R.Method17847_a(field16864_A), 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		hBoxContainer3.AddChild(field16866_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method17396_A()
	{
		if (field16865_A != null)
		{
			field16865_A.field14189_A = Type1472_V.Kind.FaceAngry;
			field16865_A.QueueRedraw();
			field16866_A.Text = Type870_c.Method6855_b("Kemahalan!");
			field16866_A.AddThemeColorOverride("font_color", Type1419_p.field13948_g);
			base.Disabled = true;
		}
	}

	public void Method17397_a()
	{
		base.Accent = Type1419_p.field13946_f;
		if (field16865_A != null)
		{
			field16865_A.field14189_A = Type1472_V.Kind.FaceHappy;
			field16865_A.QueueRedraw();
			field16866_A.Text = Type870_c.Method6855_b("Setuju!");
			field16866_A.AddThemeColorOverride("font_color", Type1419_p.field13946_f);
		}
		if (IsInsideTree())
		{
			Type1419_p.Method14089_A(this, 1.06f, 0.26f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1973_A.field16871_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "price", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "profit", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1973_A.field16872_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1973_A.field16873_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1973_A.field16874_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1973_A.field16871_A && P_1.Count == 2)
		{
			Method17393_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1973_A.field16872_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1973_A.field16873_B && P_1.Count == 0)
		{
			Method17396_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1973_A.field16874_b && P_1.Count == 0)
		{
			Method17397_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1973_A.field16871_A)
		{
			return true;
		}
		if (method == Type1973_A.field16872_a)
		{
			return true;
		}
		if (method == Type1973_A.field16873_B)
		{
			return true;
		}
		if (method == Type1973_A.field16874_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1974_a.field16876_a)
		{
			field16862_A = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type1974_a.field16877_B)
		{
			field16863_a = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type1974_a.field16879_C)
		{
			field16865_A = VariantUtils.ConvertTo<Type1472_V>(in value);
			return true;
		}
		if (name == Type1974_a.field16880_c)
		{
			field16866_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1974_a.field16881_D)
		{
			field16867_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1974_a.field16882_d)
		{
			field16868_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1974_a.field16883_E)
		{
			field16869_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1974_a.field16884_e)
		{
			field16870_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1974_a.field16875_A)
		{
			value = VariantUtils.CreateFrom(in field16861_A);
			return true;
		}
		if (name == Type1974_a.field16876_a)
		{
			value = VariantUtils.CreateFrom(in field16862_A);
			return true;
		}
		if (name == Type1974_a.field16877_B)
		{
			value = VariantUtils.CreateFrom(in field16863_a);
			return true;
		}
		if (name == Type1974_a.field16878_b)
		{
			value = VariantUtils.CreateFrom(in field16864_A);
			return true;
		}
		if (name == Type1974_a.field16879_C)
		{
			value = VariantUtils.CreateFrom(in field16865_A);
			return true;
		}
		if (name == Type1974_a.field16880_c)
		{
			value = VariantUtils.CreateFrom(in field16866_A);
			return true;
		}
		if (name == Type1974_a.field16881_D)
		{
			value = VariantUtils.CreateFrom(in field16867_a);
			return true;
		}
		if (name == Type1974_a.field16882_d)
		{
			value = VariantUtils.CreateFrom(in field16868_B);
			return true;
		}
		if (name == Type1974_a.field16883_E)
		{
			value = VariantUtils.CreateFrom(in field16869_b);
			return true;
		}
		if (name == Type1974_a.field16884_e)
		{
			value = VariantUtils.CreateFrom(in field16870_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1974_a.field16875_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1974_a.field16876_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1974_a.field16877_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1974_a.field16878_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1974_a.field16879_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1974_a.field16880_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1974_a.field16881_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1974_a.field16882_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1974_a.field16883_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1974_a.field16884_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1974_a.field16876_a, Variant.From(in field16862_A));
		P_0.AddProperty(Type1974_a.field16877_B, Variant.From(in field16863_a));
		P_0.AddProperty(Type1974_a.field16879_C, Variant.From(in field16865_A));
		P_0.AddProperty(Type1974_a.field16880_c, Variant.From(in field16866_A));
		P_0.AddProperty(Type1974_a.field16881_D, Variant.From(in field16867_a));
		P_0.AddProperty(Type1974_a.field16882_d, Variant.From(in field16868_B));
		P_0.AddProperty(Type1974_a.field16883_E, Variant.From(in field16869_b));
		P_0.AddProperty(Type1974_a.field16884_e, Variant.From(in field16870_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1974_a.field16876_a, out var value))
		{
			field16862_A = value.As<long>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16877_B, out var value2))
		{
			field16863_a = value2.As<long>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16879_C, out var value3))
		{
			field16865_A = value3.As<Type1472_V>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16880_c, out var value4))
		{
			field16866_A = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16881_D, out var value5))
		{
			field16867_a = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16882_d, out var value6))
		{
			field16868_B = value6.As<Label>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16883_E, out var value7))
		{
			field16869_b = value7.As<Label>();
		}
		if (P_0.TryGetProperty(Type1974_a.field16884_e, out var value8))
		{
			field16870_A = value8.As<PanelContainer>();
		}
	}
}
