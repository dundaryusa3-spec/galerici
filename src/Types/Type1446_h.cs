using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_k;

public class Type1446_h : Button, Type1445_s
{
	public class Type1447_A : MethodName
	{
		public static readonly StringName field14070_A = "_HasPoint";

		public static readonly StringName field14071_a = "_Ready";

		public static readonly StringName field14072_B = "Animate";

		public static readonly StringName field14073_b = "ApplyStyle";
	}

	public class Type1448_a : PropertyName
	{
		public static readonly StringName field14074_A = "Style";

		public static readonly StringName field14075_a = "FontSize";

		public static readonly StringName field14076_B = "_style";

		public static readonly StringName field14077_b = "_fontSize";

		public static readonly StringName field14078_C = "PlaySounds";

		public static readonly StringName field14079_c = "ClickSound";
	}

	public class Type1449_B : SignalName
	{
	}

	private BtnStyle field14066_A;

	private int field14067_A = 28;

	public bool field14068_A = true;

	public string field14069_A = "ui_click";

	public BtnStyle Style
	{
		get
		{
			return field14066_A;
		}
		set
		{
			field14066_A = value;
			if (IsInsideTree())
			{
				Method14218_A();
			}
		}
	}

	public int FontSize
	{
		get
		{
			return field14067_A;
		}
		set
		{
			field14067_A = value;
			if (IsInsideTree())
			{
				Method14218_A();
			}
		}
	}

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	public override void _Ready()
	{
		base.FocusMode = FocusModeEnum.None;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		Method14218_A();
		base.MouseEntered += delegate
		{
			if (!base.Disabled)
			{
				if (field14068_A)
				{
					Type841_x.Audio?.Method561_A("ui_hover", -14f);
				}
				Method14217_A(1.035f);
			}
		};
		base.MouseExited += delegate
		{
			Method14217_A(1f);
		};
		base.ButtonDown += delegate
		{
			Method14217_A(0.97f);
		};
		base.ButtonUp += delegate
		{
			Method14217_A(IsHovered() ? 1.035f : 1f);
		};
		base.Pressed += delegate
		{
			if (field14068_A)
			{
				Type841_x.Audio?.Method561_A(field14069_A, -4f);
			}
		};
		base.Resized += delegate
		{
			base.PivotOffset = base.Size / 2f;
		};
	}

	private void Method14217_A(float P_0)
	{
		if (IsInsideTree())
		{
			base.PivotOffset = base.Size / 2f;
			CreateTween().TweenProperty(this, "scale", new Vector2(P_0, P_0), 0.09000000357627869).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
		}
	}

	private void Method14218_A()
	{
		var (color, color2, color3) = Type1419_p.Method14063_A(field14066_A);
		AddThemeStyleboxOverride("normal", Type1419_p.Method14070_A(color, color2, 0));
		AddThemeStyleboxOverride("hover", Type1419_p.Method14070_A(color.Lightened(0.12f), color2, 0));
		AddThemeStyleboxOverride("pressed", Type1419_p.Method14070_A(color.Darkened(0.08f), color2, 1));
		AddThemeStyleboxOverride("disabled", Type1419_p.Method14070_A(new Color(color, color.A * 0.45f), new Color(color2, color2.A * 0.45f), 0));
		AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
		string[] array = new string[5] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color", "font_hover_pressed_color" };
		foreach (string text in array)
		{
			AddThemeColorOverride(text, color3);
		}
		AddThemeColorOverride("font_disabled_color", new Color(color3, 0.4f));
		AddThemeFontOverride("font", Type1419_p.FontBold);
		AddThemeFontSizeOverride("font_size", field14067_A);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1447_A.field14070_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1447_A.field14071_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1447_A.field14072_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1447_A.field14073_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1447_A.field14070_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1447_A.field14071_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1447_A.field14072_B && P_1.Count == 1)
		{
			Method14217_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1447_A.field14073_b && P_1.Count == 0)
		{
			Method14218_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1447_A.field14070_A)
		{
			return true;
		}
		if (method == Type1447_A.field14071_a)
		{
			return true;
		}
		if (method == Type1447_A.field14072_B)
		{
			return true;
		}
		if (method == Type1447_A.field14073_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1448_a.field14074_A)
		{
			Style = VariantUtils.ConvertTo<BtnStyle>(in value);
			return true;
		}
		if (name == Type1448_a.field14075_a)
		{
			FontSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1448_a.field14076_B)
		{
			field14066_A = VariantUtils.ConvertTo<BtnStyle>(in value);
			return true;
		}
		if (name == Type1448_a.field14077_b)
		{
			field14067_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1448_a.field14078_C)
		{
			field14068_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1448_a.field14079_c)
		{
			field14069_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1448_a.field14074_A)
		{
			value = VariantUtils.CreateFrom<BtnStyle>(Style);
			return true;
		}
		if (name == Type1448_a.field14075_a)
		{
			value = VariantUtils.CreateFrom<int>(FontSize);
			return true;
		}
		if (name == Type1448_a.field14076_B)
		{
			value = VariantUtils.CreateFrom(in field14066_A);
			return true;
		}
		if (name == Type1448_a.field14077_b)
		{
			value = VariantUtils.CreateFrom(in field14067_A);
			return true;
		}
		if (name == Type1448_a.field14078_C)
		{
			value = VariantUtils.CreateFrom(in field14068_A);
			return true;
		}
		if (name == Type1448_a.field14079_c)
		{
			value = VariantUtils.CreateFrom(in field14069_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1448_a.field14076_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1448_a.field14077_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1448_a.field14078_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1448_a.field14079_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1448_a.field14074_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1448_a.field14075_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1448_a.field14074_A, Variant.From<BtnStyle>(Style));
		P_0.AddProperty(Type1448_a.field14075_a, Variant.From<int>(FontSize));
		P_0.AddProperty(Type1448_a.field14076_B, Variant.From(in field14066_A));
		P_0.AddProperty(Type1448_a.field14077_b, Variant.From(in field14067_A));
		P_0.AddProperty(Type1448_a.field14078_C, Variant.From(in field14068_A));
		P_0.AddProperty(Type1448_a.field14079_c, Variant.From(in field14069_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1448_a.field14074_A, out var value))
		{
			Style = value.As<BtnStyle>();
		}
		if (P_0.TryGetProperty(Type1448_a.field14075_a, out var value2))
		{
			FontSize = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type1448_a.field14076_B, out var value3))
		{
			field14066_A = value3.As<BtnStyle>();
		}
		if (P_0.TryGetProperty(Type1448_a.field14077_b, out var value4))
		{
			field14067_A = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type1448_a.field14078_C, out var value5))
		{
			field14068_A = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type1448_a.field14079_c, out var value6))
		{
			field14069_A = value6.As<string>();
		}
	}

	[CompilerGenerated]
	private void Method14228_a()
	{
		if (!base.Disabled)
		{
			if (field14068_A)
			{
				Type841_x.Audio?.Method561_A("ui_hover", -14f);
			}
			Method14217_A(1.035f);
		}
	}

	[CompilerGenerated]
	private void Method14229_B()
	{
		Method14217_A(1f);
	}

	[CompilerGenerated]
	private void Method14230_b()
	{
		Method14217_A(0.97f);
	}

	[CompilerGenerated]
	private void Method14231_C()
	{
		Method14217_A(IsHovered() ? 1.035f : 1f);
	}

	[CompilerGenerated]
	private void Method14232_c()
	{
		if (field14068_A)
		{
			Type841_x.Audio?.Method561_A(field14069_A, -4f);
		}
	}

	[CompilerGenerated]
	private void Method14233_D()
	{
		base.PivotOffset = base.Size / 2f;
	}
}
