using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type2118_Y : PanelContainer
{
	public class Type2119_A : MethodName
	{
		public static readonly StringName field17512_A = "_Ready";

		public static readonly StringName field17513_a = "_ExitTree";

		public static readonly StringName field17514_B = "OnMoney";

		public static readonly StringName field17515_b = "_Process";
	}

	public class Type2120_a : PropertyName
	{
		public static readonly StringName field17516_A = "_label";

		public static readonly StringName field17517_a = "_shown";

		public static readonly StringName field17518_B = "FontSize";
	}

	public class Type2121_B : SignalName
	{
	}

	private Label field17509_A;

	private double field17510_A;

	public int field17511_A = 28;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13951_I, 12);
		styleBoxFlat.ContentMarginLeft = 12f;
		styleBoxFlat.ContentMarginRight = 18f;
		styleBoxFlat.ContentMarginTop = 6f;
		styleBoxFlat.ContentMarginBottom = 8f;
		AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Coin,
			field14191_A = field17511_A + 6,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field17510_A = Type841_x.State?.Money ?? 0;
		field17509_A = Type1419_p.Method14071_A(Type1077_y.Method10139_A((long)field17510_A), field17511_A, Type1419_p.field13956_k, false, HorizontalAlignment.Left, true);
		hBoxContainer.AddChild(field17509_A, forceReadableName: false, InternalMode.Disabled);
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Type814_X.A(Method18168_A);
	}

	public override void _ExitTree()
	{
		Type814_X.a(Method18168_A);
	}

	private void Method18168_A(long P_0, long P_1, string P_2)
	{
		if (IsInsideTree())
		{
			Type1419_p.Method14089_A(this, 1.08f, 0.2f);
			field17509_A.AddThemeColorOverride("font_color", (P_1 < 0) ? new Color("#FFB3A8") : new Color("#B9F2C4"));
			Tween tween = CreateTween();
			tween.TweenInterval(0.5);
			tween.TweenCallback(Callable.From(delegate
			{
				field17509_A.AddThemeColorOverride("font_color", Type1419_p.field13956_k);
			}));
		}
	}

	public override void _Process(double P_0)
	{
		if (Type841_x.State == null)
		{
			return;
		}
		double num = Type841_x.State.Money;
		if (!(Math.Abs(num - field17510_A) < 0.5))
		{
			double num2 = (num - field17510_A) * (double)Type1078_Z.Method10151_A(12f, P_0);
			if (Math.Abs(num2) < 1.0)
			{
				num2 = Math.Sign(num - field17510_A);
			}
			field17510_A += num2;
			if (Math.Abs(num - field17510_A) < 1.0)
			{
				field17510_A = num;
			}
			field17509_A.Text = Type1077_y.Method10139_A((long)Math.Round(field17510_A));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type2119_A.field17512_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2119_A.field17513_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2119_A.field17514_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2119_A.field17515_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2119_A.field17512_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2119_A.field17513_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2119_A.field17514_B && P_1.Count == 3)
		{
			Method18168_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2119_A.field17515_b && P_1.Count == 1)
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
		if (method == Type2119_A.field17512_A)
		{
			return true;
		}
		if (method == Type2119_A.field17513_a)
		{
			return true;
		}
		if (method == Type2119_A.field17514_B)
		{
			return true;
		}
		if (method == Type2119_A.field17515_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2120_a.field17516_A)
		{
			field17509_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type2120_a.field17517_a)
		{
			field17510_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2120_a.field17518_B)
		{
			field17511_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2120_a.field17516_A)
		{
			value = VariantUtils.CreateFrom(in field17509_A);
			return true;
		}
		if (name == Type2120_a.field17517_a)
		{
			value = VariantUtils.CreateFrom(in field17510_A);
			return true;
		}
		if (name == Type2120_a.field17518_B)
		{
			value = VariantUtils.CreateFrom(in field17511_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type2120_a.field17516_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2120_a.field17517_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2120_a.field17518_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2120_a.field17516_A, Variant.From(in field17509_A));
		P_0.AddProperty(Type2120_a.field17517_a, Variant.From(in field17510_A));
		P_0.AddProperty(Type2120_a.field17518_B, Variant.From(in field17511_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2120_a.field17516_A, out var value))
		{
			field17509_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type2120_a.field17517_a, out var value2))
		{
			field17510_A = value2.As<double>();
		}
		if (P_0.TryGetProperty(Type2120_a.field17518_B, out var value3))
		{
			field17511_A = value3.As<int>();
		}
	}

	[CompilerGenerated]
	private void Method18179_A()
	{
		field17509_A.AddThemeColorOverride("font_color", Type1419_p.field13956_k);
	}
}
