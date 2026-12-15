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

public class Type694_p : Type1441_S
{
	public class Type695_A : Type1442_A
	{
		public static readonly StringName field6508_A = "_Ready";

		public static readonly StringName field6509_a = "Flash";

		public static readonly StringName field6510_B = "Refresh";

		public static readonly StringName field6511_b = "Detach";
	}

	public class Type696_a : Type1443_a
	{
		public static readonly StringName field6512_A = "DoneButton";

		public static readonly StringName field6513_a = "MinusButton";

		public static readonly StringName field6514_B = "PlusButton";

		public static readonly StringName field6515_b = "VerdictText";

		public static readonly StringName field6516_C = "_game";

		public static readonly StringName field6517_c = "_name";

		public static readonly StringName field6518_D = "_temp";

		public static readonly StringName field6519_d = "_verdict";

		public static readonly StringName field6520_E = "_setting";
	}

	public class Type697_B : Type1444_B
	{
	}

	private ThermoGame field6500_A;

	private Label field6501_A;

	private Label field6502_a;

	private Label field6503_B;

	private Label field6504_b;

	[CompilerGenerated]
	private Type1446_h field6505_A;

	[CompilerGenerated]
	private Type1446_h field6506_a;

	[CompilerGenerated]
	private Type1446_h field6507_B;

	public Type1446_h DoneButton
	{
		[CompilerGenerated]
		get
		{
			return field6505_A;
		}
		[CompilerGenerated]
		private set
		{
			field6505_A = value;
		}
	}

	public Type1446_h MinusButton
	{
		[CompilerGenerated]
		get
		{
			return field6506_a;
		}
		[CompilerGenerated]
		private set
		{
			field6506_a = value;
		}
	}

	public Type1446_h PlusButton
	{
		[CompilerGenerated]
		get
		{
			return field6507_B;
		}
		[CompilerGenerated]
		private set
		{
			field6507_B = value;
		}
	}

	public string VerdictText => field6503_B?.Text ?? "";

	public Type694_p()
		: this(null)
	{
	}

	public Type694_p(ThermoGame P_0)
	{
		field6500_A = P_0;
		field14050_A = false;
		field14051_a = false;
		field14054_A = 18;
		base.CustomMinimumSize = new Vector2(452f, 0f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		base._Ready();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("TERMOMETER"), 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		field6501_A = Type1419_p.Method14071_A("", 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		vBoxContainer.AddChild(field6501_A, forceReadableName: false, InternalMode.Disabled);
		field6502_a = Type1419_p.Method14071_A("--", 72, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		field6502_a.HorizontalAlignment = HorizontalAlignment.Center;
		vBoxContainer.AddChild(field6502_a, forceReadableName: false, InternalMode.Disabled);
		field6503_B = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field6503_B.HorizontalAlignment = HorizontalAlignment.Center;
		field6503_B.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		vBoxContainer.AddChild(field6503_B, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		MinusButton = Type1419_p.Method14075_A("-", BtnStyle.Dark, 30, delegate
		{
			field6500_A?.Method5235_a(-1);
		});
		MinusButton.Name = "MinusButton";
		MinusButton.CustomMinimumSize = new Vector2(84f, 64f);
		PlusButton = Type1419_p.Method14075_A("+", BtnStyle.Dark, 30, delegate
		{
			field6500_A?.Method5235_a(1);
		});
		PlusButton.Name = "PlusButton";
		PlusButton.CustomMinimumSize = new Vector2(84f, 64f);
		field6504_b = Type1419_p.Method14071_A("", 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		field6504_b.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field6504_b.CustomMinimumSize = new Vector2(170f, 0f);
		field6504_b.HorizontalAlignment = HorizontalAlignment.Center;
		hBoxContainer.AddChild(MinusButton, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(field6504_b, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(PlusButton, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		DoneButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 30, delegate
		{
			field6500_A?.Method5243_h();
		});
		DoneButton.Name = "DoneButton";
		DoneButton.CustomMinimumSize = new Vector2(0f, 80f);
		vBoxContainer.AddChild(DoneButton, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			vBoxContainer.AddChild(Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[Spasi] Tes Masak  [Enter] Selesai")) + "[/center]", 20), forceReadableName: false, InternalMode.Disabled);
		}
		Method5304_a();
	}

	public void Method5303_A()
	{
		if (field6502_a != null && GodotObject.IsInstanceValid(field6502_a))
		{
			Type1419_p.Method14089_A(field6502_a, 1.08f, 0.14f);
		}
	}

	public void Method5304_a()
	{
		if (field6500_A != null && field6502_a != null && GodotObject.IsInstanceValid(field6502_a))
		{
			ThermoGame.Type689_B now = field6500_A.Now;
			bool flag = field6500_A.State == ThermoGame.Stage.Cook;
			field6501_A.Text = Type870_c.Method6859_A("{0}: pas di {1}", field6500_A.Method5213_A(now), ThermoGame.Method5219_a(now.Target));
			bool flag2 = flag || now.Tests > 0;
			float num = (flag ? field6500_A.Temp : now.LastTemp);
			field6502_a.Text = (flag2 ? ThermoGame.Method5219_a(num) : "--");
			float num2 = ((flag2 && !flag) ? (now.LastTemp - now.Target) : 0f);
			bool flag3 = flag2 && !flag && Mathf.Abs(num2) <= field6500_A.Tolerance;
			field6502_a.AddThemeColorOverride("font_color", flag ? Type1419_p.field13939_C : (flag3 ? Type1419_p.field13946_f : (flag2 ? Type1419_p.field13948_g : Type1419_p.field13940_c)));
			string text = (flag ? Type870_c.Method6855_b("Tes Masak berjalan ...") : ((now.Tests == 0) ? Type870_c.Method6855_b("Belum dites") : ((!now.Tested) ? Type870_c.Method6859_A("Tes ke-{0}: {1} (setelan sudah digeser)", now.Tests, ThermoGame.Method5219_a(now.LastTemp)) : ((now.LastTemp >= 150f) ? Type870_c.Method6859_A("Tes ke-{0}: air habis, kebablasan", now.Tests) : ((!(field6500_A.Words || flag3)) ? Type870_c.Method6859_A("Tes ke-{0}", now.Tests) : Type870_c.Method6859_A("Tes ke-{0}: {1}", now.Tests, field6500_A.Method5242_A(now, num2)))))));
			field6503_B.Text = text;
			field6503_B.AddThemeColorOverride("font_color", (flag3 && now.Tested) ? Type1419_p.field13946_f : Type1419_p.field13940_c);
			field6504_b.Text = Type870_c.Method6859_A("Setelan {0}", ThermoGame.Method5218_A(now.Setting));
			bool flag4 = field6500_A.State == ThermoGame.Stage.Set;
			DoneButton.Disabled = !flag4;
			Type1446_h minusButton = MinusButton;
			bool disabled = (PlusButton.Disabled = !flag4);
			minusButton.Disabled = disabled;
		}
	}

	internal void Method5305_B()
	{
		field6500_A = null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type695_A.field6508_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type695_A.field6509_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type695_A.field6510_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type695_A.field6511_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type695_A.field6508_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type695_A.field6509_a && P_1.Count == 0)
		{
			Method5303_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type695_A.field6510_B && P_1.Count == 0)
		{
			Method5304_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type695_A.field6511_b && P_1.Count == 0)
		{
			Method5305_B();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type695_A.field6508_A)
		{
			return true;
		}
		if (method == Type695_A.field6509_a)
		{
			return true;
		}
		if (method == Type695_A.field6510_B)
		{
			return true;
		}
		if (method == Type695_A.field6511_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type696_a.field6512_A)
		{
			DoneButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type696_a.field6513_a)
		{
			MinusButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type696_a.field6514_B)
		{
			PlusButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type696_a.field6516_C)
		{
			field6500_A = VariantUtils.ConvertTo<ThermoGame>(in value);
			return true;
		}
		if (name == Type696_a.field6517_c)
		{
			field6501_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type696_a.field6518_D)
		{
			field6502_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type696_a.field6519_d)
		{
			field6503_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type696_a.field6520_E)
		{
			field6504_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type1446_h from;
		if (name == Type696_a.field6512_A)
		{
			from = DoneButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type696_a.field6513_a)
		{
			from = MinusButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type696_a.field6514_B)
		{
			from = PlusButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type696_a.field6515_b)
		{
			value = VariantUtils.CreateFrom<string>(VerdictText);
			return true;
		}
		if (name == Type696_a.field6516_C)
		{
			value = VariantUtils.CreateFrom(in field6500_A);
			return true;
		}
		if (name == Type696_a.field6517_c)
		{
			value = VariantUtils.CreateFrom(in field6501_A);
			return true;
		}
		if (name == Type696_a.field6518_D)
		{
			value = VariantUtils.CreateFrom(in field6502_a);
			return true;
		}
		if (name == Type696_a.field6519_d)
		{
			value = VariantUtils.CreateFrom(in field6503_B);
			return true;
		}
		if (name == Type696_a.field6520_E)
		{
			value = VariantUtils.CreateFrom(in field6504_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type696_a.field6516_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6517_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6518_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6519_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6520_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6512_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6513_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type696_a.field6514_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type696_a.field6515_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type696_a.field6512_A, Variant.From<Type1446_h>(DoneButton));
		P_0.AddProperty(Type696_a.field6513_a, Variant.From<Type1446_h>(MinusButton));
		P_0.AddProperty(Type696_a.field6514_B, Variant.From<Type1446_h>(PlusButton));
		P_0.AddProperty(Type696_a.field6516_C, Variant.From(in field6500_A));
		P_0.AddProperty(Type696_a.field6517_c, Variant.From(in field6501_A));
		P_0.AddProperty(Type696_a.field6518_D, Variant.From(in field6502_a));
		P_0.AddProperty(Type696_a.field6519_d, Variant.From(in field6503_B));
		P_0.AddProperty(Type696_a.field6520_E, Variant.From(in field6504_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type696_a.field6512_A, out var value))
		{
			DoneButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type696_a.field6513_a, out var value2))
		{
			MinusButton = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type696_a.field6514_B, out var value3))
		{
			PlusButton = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type696_a.field6516_C, out var value4))
		{
			field6500_A = value4.As<ThermoGame>();
		}
		if (P_0.TryGetProperty(Type696_a.field6517_c, out var value5))
		{
			field6501_A = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type696_a.field6518_D, out var value6))
		{
			field6502_a = value6.As<Label>();
		}
		if (P_0.TryGetProperty(Type696_a.field6519_d, out var value7))
		{
			field6503_B = value7.As<Label>();
		}
		if (P_0.TryGetProperty(Type696_a.field6520_E, out var value8))
		{
			field6504_b = value8.As<Label>();
		}
	}

	[CompilerGenerated]
	private void Method5314_b()
	{
		field6500_A?.Method5235_a(-1);
	}

	[CompilerGenerated]
	private void Method5315_C()
	{
		field6500_A?.Method5235_a(1);
	}

	[CompilerGenerated]
	private void Method5316_c()
	{
		field6500_A?.Method5243_h();
	}
}
