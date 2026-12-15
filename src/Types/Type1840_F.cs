using System;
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
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type1840_F : Type2110_U
{
	public class Type1841_A : Type2111_A
	{
		public static readonly StringName field15713_A = "Build";

		public static readonly StringName field15714_a = "Decide";

		public static readonly StringName field15715_B = "OnClosed";

		public static readonly StringName field15716_b = "Choose";
	}

	public class Type1842_a : Type2112_a
	{
		public static readonly StringName field15717_A = "Line";

		public static readonly StringName field15718_a = "Answered";

		public static readonly StringName field15719_B = "_yes";

		public static readonly StringName field15720_b = "_no";

		public static readonly StringName field15721_C = "_line";

		public static readonly StringName field15722_c = "_answers";

		public static readonly StringName field15723_D = "_done";

		public static readonly StringName field15724_d = "_answered";
	}

	public class Type1843_B : Type2113_B
	{
	}

	private readonly Type1279_k field15706_A;

	private Type1446_h field15707_A;

	private Type1446_h field15708_a;

	private Label field15709_A;

	private Control field15710_A;

	private Control field15711_a;

	private bool field15712_A;

	public string Line => field15709_A?.Text ?? "";

	public bool Answered => field15712_A;

	public Type1840_F(Type1279_k P_0)
	{
		field15706_A = P_0;
		field13976_A = 940f;
		field13975_B = false;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		P_0.AddThemeConstantOverride("separation", 14);
		string text = sim?.Method11814_G(field15706_A);
		if (sim == null || text == null)
		{
			Type2049_R.Method17870_A(this, 0.05f, base.Method14116_C);
			return;
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (Type2049_R.Method17842_A("res://assets/models/chars/char_anak.glb"))
		{
			vBoxContainer.AddChild(new Type1959_o("res://assets/models/chars/char_anak.glb", "Naila", new Vector2(200f, 236f), Portrait3D.Method17248_A(1))
			{
				field16761_A = 2f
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
		PanelContainer panelContainer = Type2049_R.Method17855_A(Type870_c.Method6859_A("ANAK {0}", "Pak Budi".ToUpperInvariant()), Type1419_p.field13950_h.Darkened(0.1f), Type1419_p.field13955_K, 16);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(12);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("{0}, anak bungsu {1}, mampir sepulang sekolah. Ia tidak membawa barang rusak. Ia ikut mengantre hanya untuk bertanya.", "Naila", "Pak Budi"), 21, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(520f, 0f);
		vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type2049_R.Method17872_A(8f, new Color(Type1419_p.field13939_C, 0.18f)), forceReadableName: false, InternalMode.Disabled);
		field15709_A = Type1419_p.Method14073_A("\"" + text + "\"", 28, Type1419_p.field13939_C, true);
		field15709_A.Name = "ChildLine";
		field15709_A.CustomMinimumSize = new Vector2(520f, 110f);
		field15709_A.VerticalAlignment = VerticalAlignment.Center;
		vBoxContainer2.AddChild(field15709_A, forceReadableName: false, InternalMode.Disabled);
		Control control = new Control
		{
			CustomMinimumSize = new Vector2(0f, 104f)
		};
		vBoxContainer2.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1419_p.Method14083_A(hBoxContainer2);
		bool canAnswerChildYes = sim.CanAnswerChildYes;
		hBoxContainer2.AddChild(Method16294_A(out field15708_a, Type870_c.Method6855_b("Belum sekarang, Dik"), BtnStyle.Cream, "ChildNo", Type870_c.Method6859_A("Ia pulang. {0} tetap dirumahkan.", "Pak Budi"), delegate
		{
			Method16295_A(false);
		}), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method16294_A(out field15707_A, Type870_c.Method6855_b("Besok Bapak kerja lagi"), BtnStyle.Green, "ChildYes", canAnswerChildYes ? Type870_c.Method6859_A("{0} dipanggil: besok pagi ia sudah di konter.", "Pak Budi") : Type870_c.Method6859_A("{0} memang sudah dipanggil.", "Pak Budi"), delegate
		{
			Method16295_A(true);
		}), forceReadableName: false, InternalMode.Disabled);
		field15707_A.Disabled = !canAnswerChildYes;
		control.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field15710_A = hBoxContainer2;
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(14);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.End;
		Type1419_p.Method14083_A(hBoxContainer3);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjut"), BtnStyle.Yellow, 26, base.Method14116_C);
		type1446_h.Name = "ChildDone";
		type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.Visible = false;
		control.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		field15711_a = hBoxContainer3;
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private static Control Method16294_A(out Type1446_h P_0, string P_1, BtnStyle P_2, string P_3, string P_4, Action P_5)
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkBegin;
		P_0 = Type1419_p.Method14075_A(P_1, P_2, 24, P_5);
		P_0.Name = P_3;
		P_0.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(P_0, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_4, 18, Type1419_p.field13940_c);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.CustomMinimumSize = new Vector2(250f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private void Method16295_A(bool P_0)
	{
		if (!base.IsClosing && !field15712_A)
		{
			string text = Type841_x.Sim?.Method11816_A(field15706_A, P_0);
			if (text == null)
			{
				Method14116_C();
				return;
			}
			field15712_A = true;
			field13974_a = true;
			field15709_A.Text = "\"" + text + "\"";
			field15710_A.Visible = false;
			field15711_a.Visible = true;
		}
	}

	protected override void Virtual_A()
	{
		if (!field15712_A)
		{
			Type841_x.Sim?.Method12226_p(field15706_A);
		}
	}

	public bool Method16297_a(bool P_0)
	{
		Type1446_h type1446_h = (P_0 ? field15707_A : field15708_a);
		if (type1446_h == null || type1446_h.Disabled || field15712_A)
		{
			return false;
		}
		type1446_h.EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1841_A.field15713_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1841_A.field15714_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "back", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1841_A.field15715_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1841_A.field15716_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "back", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1841_A.field15713_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1841_A.field15714_a && P_1.Count == 1)
		{
			Method16295_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1841_A.field15715_B && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1841_A.field15716_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16297_a(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1841_A.field15713_A)
		{
			return true;
		}
		if (method == Type1841_A.field15714_a)
		{
			return true;
		}
		if (method == Type1841_A.field15715_B)
		{
			return true;
		}
		if (method == Type1841_A.field15716_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1842_a.field15719_B)
		{
			field15707_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1842_a.field15720_b)
		{
			field15708_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1842_a.field15721_C)
		{
			field15709_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1842_a.field15722_c)
		{
			field15710_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1842_a.field15723_D)
		{
			field15711_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1842_a.field15724_d)
		{
			field15712_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1842_a.field15717_A)
		{
			value = VariantUtils.CreateFrom<string>(Line);
			return true;
		}
		if (name == Type1842_a.field15718_a)
		{
			value = VariantUtils.CreateFrom<bool>(Answered);
			return true;
		}
		if (name == Type1842_a.field15719_B)
		{
			value = VariantUtils.CreateFrom(in field15707_A);
			return true;
		}
		if (name == Type1842_a.field15720_b)
		{
			value = VariantUtils.CreateFrom(in field15708_a);
			return true;
		}
		if (name == Type1842_a.field15721_C)
		{
			value = VariantUtils.CreateFrom(in field15709_A);
			return true;
		}
		if (name == Type1842_a.field15722_c)
		{
			value = VariantUtils.CreateFrom(in field15710_A);
			return true;
		}
		if (name == Type1842_a.field15723_D)
		{
			value = VariantUtils.CreateFrom(in field15711_a);
			return true;
		}
		if (name == Type1842_a.field15724_d)
		{
			value = VariantUtils.CreateFrom(in field15712_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1842_a.field15719_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1842_a.field15720_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1842_a.field15721_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1842_a.field15722_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1842_a.field15723_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1842_a.field15724_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1842_a.field15717_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1842_a.field15718_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1842_a.field15719_B, Variant.From(in field15707_A));
		P_0.AddProperty(Type1842_a.field15720_b, Variant.From(in field15708_a));
		P_0.AddProperty(Type1842_a.field15721_C, Variant.From(in field15709_A));
		P_0.AddProperty(Type1842_a.field15722_c, Variant.From(in field15710_A));
		P_0.AddProperty(Type1842_a.field15723_D, Variant.From(in field15711_a));
		P_0.AddProperty(Type1842_a.field15724_d, Variant.From(in field15712_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1842_a.field15719_B, out var value))
		{
			field15707_A = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1842_a.field15720_b, out var value2))
		{
			field15708_a = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1842_a.field15721_C, out var value3))
		{
			field15709_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1842_a.field15722_c, out var value4))
		{
			field15710_A = value4.As<Control>();
		}
		if (P_0.TryGetProperty(Type1842_a.field15723_D, out var value5))
		{
			field15711_a = value5.As<Control>();
		}
		if (P_0.TryGetProperty(Type1842_a.field15724_d, out var value6))
		{
			field15712_A = value6.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method16306_a()
	{
		Method16295_A(false);
	}

	[CompilerGenerated]
	private void Method16307_B()
	{
		Method16295_A(true);
	}
}
