using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_D;
using Recovered_a;
using Recovered_c;

namespace Recovered_M;

public class Type1893_G : Button, Type1445_s
{
	public enum Style
	{
		Primary,
		Quiet,
		Chip,
		ChipOn,
		Link,
		ChipRed
	}

	public enum Sign
	{
		None,
		Minus,
		Plus,
		Cross
	}

	public class Type1896_B : MethodName
	{
		public static readonly StringName field16345_A = "_HasPoint";

		public static readonly StringName field16346_a = "Enable";

		public static readonly StringName field16347_B = "_Ready";

		public static readonly StringName field16348_b = "Prime";

		public static readonly StringName field16349_C = "Apply";

		public static readonly StringName field16350_c = "Boxes";

		public static readonly StringName field16351_D = "Box";

		public static readonly StringName field16352_d = "DrawGlyph";
	}

	public class Type1897_b : PropertyName
	{
		public static readonly StringName field16353_A = "Look";

		public static readonly StringName field16354_a = "FontSize";

		public static readonly StringName field16355_B = "Ink";

		public static readonly StringName field16356_b = "_look";

		public static readonly StringName field16357_C = "_fontSize";

		public static readonly StringName field16358_c = "_glyph";

		public static readonly StringName field16359_D = "Glyph";

		public static readonly StringName field16360_d = "ClickSound";

		public static readonly StringName field16361_E = "_applied";
	}

	public class Type1898_C : SignalName
	{
	}

	private Style field16324_A = Style.Quiet;

	private int field16325_A = 22;

	private Control field16326_A;

	public Sign field16327_A;

	public string field16328_A = "ui_click";

	private bool field16329_A;

	private static readonly string[] field16330_A = new string[5] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color", "font_hover_pressed_color" };

	private static readonly StyleBoxEmpty field16331_A = new StyleBoxEmpty();

	private static readonly Dictionary<(Style, bool), StyleBoxFlat[]> field16332_A = new Dictionary<(Style, bool), StyleBoxFlat[]>();

	public Style Look
	{
		get
		{
			return field16324_A;
		}
		set
		{
			if (field16324_A != value)
			{
				field16324_A = value;
				if (IsInsideTree())
				{
					Method16847_a();
				}
			}
		}
	}

	public int FontSize
	{
		get
		{
			return field16325_A;
		}
		set
		{
			field16325_A = value;
			if (IsInsideTree())
			{
				Method16847_a();
			}
		}
	}

	private Color Ink
	{
		get
		{
			Style style = field16324_A;
			if ((style != Style.Primary && style != Style.ChipOn && style != Style.ChipRed) || 1 == 0)
			{
				if (field16324_A != Style.Link)
				{
					return Type1872_l.field15820_b;
				}
				return Type1872_l.field15818_a;
			}
			return Type1872_l.field15824_d;
		}
	}

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	public void Method16843_A(bool P_0)
	{
		if (base.Disabled != !P_0)
		{
			base.Disabled = !P_0;
			base.MouseDefaultCursorShape = (CursorShape)(P_0 ? 2 : 0);
			field16326_A?.QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.FocusMode = FocusModeEnum.None;
		base.MouseDefaultCursorShape = (CursorShape)(base.Disabled ? 0 : 2);
		if (!field16329_A)
		{
			Method16847_a();
		}
		base.Pressed += delegate
		{
			if (!string.IsNullOrEmpty(field16328_A))
			{
				Type841_x.Audio?.Method561_A(field16328_A, -6f);
			}
		};
		if (field16327_A != Sign.None)
		{
			field16326_A = new Control
			{
				Name = "Glyph",
				MouseFilter = MouseFilterEnum.Ignore
			};
			Type1419_p.Method14083_A(field16326_A);
			field16326_A.Draw += Method16850_b;
			AddChild(field16326_A, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public Type1893_G Method16846_A()
	{
		if (!field16329_A)
		{
			Method16847_a();
		}
		return this;
	}

	private void Method16847_a()
	{
		field16329_A = true;
		BeginBulkThemeOverride();
		StyleBoxFlat[] array = Method16848_B();
		AddThemeStyleboxOverride("normal", array[0]);
		AddThemeStyleboxOverride("hover", array[1]);
		AddThemeStyleboxOverride("pressed", array[2]);
		AddThemeStyleboxOverride("disabled", array[3]);
		AddThemeStyleboxOverride("focus", field16331_A);
		string[] array2 = field16330_A;
		foreach (string text in array2)
		{
			AddThemeColorOverride(text, Ink);
		}
		AddThemeColorOverride("font_disabled_color", Type1872_l.field15822_c);
		AddThemeFontOverride("font", Type1419_p.FontBold);
		AddThemeFontSizeOverride("font_size", field16325_A);
		EndBulkThemeOverride();
		field16326_A?.QueueRedraw();
	}

	private StyleBoxFlat[] Method16848_B()
	{
		(Style, bool) key = (field16324_A, field16327_A != Sign.None);
		if (field16332_A.TryGetValue(key, out var value))
		{
			return value;
		}
		Style style = field16324_A;
		bool flag = ((style == Style.Primary || style == Style.ChipOn || style == Style.ChipRed) ? true : false);
		bool flag2 = flag;
		style = field16324_A;
		flag = (((uint)(style - 2) <= 1u || style == Style.ChipRed) ? true : false);
		bool flag3 = flag;
		bool flag4 = field16324_A == Style.Link;
		Color color = ((field16324_A == Style.Primary) ? Type1872_l.field15819_B : ((field16324_A == Style.ChipOn) ? Type1872_l.field15820_b : ((field16324_A == Style.ChipRed) ? Type1872_l.field15829_G : Type1872_l.field15824_d)));
		Color color2 = ((flag2 || flag4) ? color : new Color("#CBD5E1"));
		Color color3 = (flag2 ? color.Lightened(0.1f) : (flag4 ? Type1872_l.field15831_H : new Color("#F1F5F9")));
		Color color4 = (flag2 ? color.Darkened(0.12f) : (flag4 ? Type1872_l.field15831_H.Darkened(0.06f) : Type1872_l.field15825_E));
		Color color5 = (flag2 ? Type1872_l.field15825_E : new Color("#F8FAFC"));
		return field16332_A[key] = new StyleBoxFlat[4]
		{
			Method16849_A(color, color2, flag3),
			Method16849_A(color3, (flag2 || flag4) ? color3 : new Color("#94A3B8"), flag3),
			Method16849_A(color4, (flag2 || flag4) ? color4 : new Color("#94A3B8"), flag3),
			Method16849_A(color5, Type1872_l.field15825_E, flag3)
		};
	}

	private StyleBoxFlat Method16849_A(Color P_0, Color P_1, bool P_2)
	{
		StyleBoxFlat styleBoxFlat = new StyleBoxFlat();
		styleBoxFlat.BgColor = P_0;
		styleBoxFlat.BorderColor = P_1;
		styleBoxFlat.AntiAliasing = true;
		styleBoxFlat.SetBorderWidthAll(2);
		styleBoxFlat.SetCornerRadiusAll(P_2 ? 40 : 12);
		styleBoxFlat.CornerDetail = 8;
		bool flag = field16327_A != Sign.None;
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = ((!flag) ? (P_2 ? 20 : 18) : 0));
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = ((!flag) ? (7 + Type1419_p.ButtonTouchPad) : 0);
		styleBoxFlat.ContentMarginBottom = ((!flag) ? (9 + Type1419_p.ButtonTouchPad) : 0);
		return styleBoxFlat;
	}

	private void Method16850_b()
	{
		Vector2 vector = field16326_A.Size / 2f;
		float num = Mathf.Min(field16326_A.Size.X, field16326_A.Size.Y);
		float num2 = num * 0.2f;
		float width = Mathf.Max(3f, num * 0.075f);
		Color color = (base.Disabled ? new Color("#CBD5E1") : Ink);
		switch (field16327_A)
		{
		case Sign.Minus:
			field16326_A.DrawLine(vector - new Vector2(num2, 0f), vector + new Vector2(num2, 0f), color, width, antialiased: true);
			break;
		case Sign.Plus:
			field16326_A.DrawLine(vector - new Vector2(num2, 0f), vector + new Vector2(num2, 0f), color, width, antialiased: true);
			field16326_A.DrawLine(vector - new Vector2(0f, num2), vector + new Vector2(0f, num2), color, width, antialiased: true);
			break;
		case Sign.Cross:
			field16326_A.DrawLine(vector - new Vector2(num2, num2), vector + new Vector2(num2, num2), color, width, antialiased: true);
			field16326_A.DrawLine(vector + new Vector2(num2, 0f - num2), vector + new Vector2(0f - num2, num2), color, width, antialiased: true);
			break;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(Type1896_B.field16345_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1896_B.field16346_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1896_B.field16347_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1896_B.field16348_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1896_B.field16349_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1896_B.field16350_c, new PropertyInfo(Variant.Type.Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1896_B.field16351_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StyleBoxFlat"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "bg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "edge", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "pill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1896_B.field16352_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1896_B.field16345_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1896_B.field16346_a && P_1.Count == 1)
		{
			Method16843_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1896_B.field16347_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1896_B.field16348_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16846_A());
			return true;
		}
		if (method == Type1896_B.field16349_C && P_1.Count == 0)
		{
			Method16847_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1896_B.field16350_c && P_1.Count == 0)
		{
			StyleBoxFlat[] array = Method16848_B();
			GodotObject[] array2 = array;
			P_2 = VariantUtils.CreateFromSystemArrayOfGodotObject(array2);
			return true;
		}
		if (method == Type1896_B.field16351_D && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method16849_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type1896_B.field16352_d && P_1.Count == 0)
		{
			Method16850_b();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1896_B.field16345_A)
		{
			return true;
		}
		if (method == Type1896_B.field16346_a)
		{
			return true;
		}
		if (method == Type1896_B.field16347_B)
		{
			return true;
		}
		if (method == Type1896_B.field16348_b)
		{
			return true;
		}
		if (method == Type1896_B.field16349_C)
		{
			return true;
		}
		if (method == Type1896_B.field16350_c)
		{
			return true;
		}
		if (method == Type1896_B.field16351_D)
		{
			return true;
		}
		if (method == Type1896_B.field16352_d)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1897_b.field16353_A)
		{
			Look = VariantUtils.ConvertTo<Style>(in value);
			return true;
		}
		if (name == Type1897_b.field16354_a)
		{
			FontSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1897_b.field16356_b)
		{
			field16324_A = VariantUtils.ConvertTo<Style>(in value);
			return true;
		}
		if (name == Type1897_b.field16357_C)
		{
			field16325_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1897_b.field16358_c)
		{
			field16326_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1897_b.field16359_D)
		{
			field16327_A = VariantUtils.ConvertTo<Sign>(in value);
			return true;
		}
		if (name == Type1897_b.field16360_d)
		{
			field16328_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1897_b.field16361_E)
		{
			field16329_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1897_b.field16353_A)
		{
			value = VariantUtils.CreateFrom<Style>(Look);
			return true;
		}
		if (name == Type1897_b.field16354_a)
		{
			value = VariantUtils.CreateFrom<int>(FontSize);
			return true;
		}
		if (name == Type1897_b.field16355_B)
		{
			value = VariantUtils.CreateFrom<Color>(Ink);
			return true;
		}
		if (name == Type1897_b.field16356_b)
		{
			value = VariantUtils.CreateFrom(in field16324_A);
			return true;
		}
		if (name == Type1897_b.field16357_C)
		{
			value = VariantUtils.CreateFrom(in field16325_A);
			return true;
		}
		if (name == Type1897_b.field16358_c)
		{
			value = VariantUtils.CreateFrom(in field16326_A);
			return true;
		}
		if (name == Type1897_b.field16359_D)
		{
			value = VariantUtils.CreateFrom(in field16327_A);
			return true;
		}
		if (name == Type1897_b.field16360_d)
		{
			value = VariantUtils.CreateFrom(in field16328_A);
			return true;
		}
		if (name == Type1897_b.field16361_E)
		{
			value = VariantUtils.CreateFrom(in field16329_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1897_b.field16356_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1897_b.field16357_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1897_b.field16358_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1897_b.field16359_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1897_b.field16360_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1897_b.field16353_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1897_b.field16354_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1897_b.field16355_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1897_b.field16361_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1897_b.field16353_A, Variant.From<Style>(Look));
		P_0.AddProperty(Type1897_b.field16354_a, Variant.From<int>(FontSize));
		P_0.AddProperty(Type1897_b.field16356_b, Variant.From(in field16324_A));
		P_0.AddProperty(Type1897_b.field16357_C, Variant.From(in field16325_A));
		P_0.AddProperty(Type1897_b.field16358_c, Variant.From(in field16326_A));
		P_0.AddProperty(Type1897_b.field16359_D, Variant.From(in field16327_A));
		P_0.AddProperty(Type1897_b.field16360_d, Variant.From(in field16328_A));
		P_0.AddProperty(Type1897_b.field16361_E, Variant.From(in field16329_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1897_b.field16353_A, out var value))
		{
			Look = value.As<Style>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16354_a, out var value2))
		{
			FontSize = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16356_b, out var value3))
		{
			field16324_A = value3.As<Style>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16357_C, out var value4))
		{
			field16325_A = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16358_c, out var value5))
		{
			field16326_A = value5.As<Control>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16359_D, out var value6))
		{
			field16327_A = value6.As<Sign>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16360_d, out var value7))
		{
			field16328_A = value7.As<string>();
		}
		if (P_0.TryGetProperty(Type1897_b.field16361_E, out var value8))
		{
			field16329_A = value8.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method16861_C()
	{
		if (!string.IsNullOrEmpty(field16328_A))
		{
			Type841_x.Audio?.Method561_A(field16328_A, -6f);
		}
	}
}
