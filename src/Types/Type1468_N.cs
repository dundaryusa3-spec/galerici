using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_Q;

public class Type1468_N : Type1446_h
{
	public class Type1469_A : Type1447_A
	{
		public static readonly StringName field14176_A = "Fit";
	}

	public class Type1470_a : Type1448_a
	{
		public static readonly StringName field14177_A = "Title";

		public static readonly StringName field14178_a = "Sub";

		public static readonly StringName field14179_B = "Badge";

		public static readonly StringName field14180_b = "Gold";

		public static readonly StringName field14181_C = "CardWidth";

		public static readonly StringName field14182_c = "Wanted";

		public static readonly StringName field14183_D = "_icon";

		public static readonly StringName field14184_d = "_title";

		public static readonly StringName field14185_E = "_sub";

		public static readonly StringName field14186_e = "_pad";

		public static readonly StringName field14187_F = "_badge";

		public static readonly StringName field14188_f = "_cardWidth";
	}

	public class Type1471_B : Type1449_B
	{
	}

	private readonly Type1472_V field14170_A;

	private readonly Label field14171_A;

	private readonly Label field14172_a;

	private readonly MarginContainer field14173_A;

	private readonly Control field14174_A;

	private float field14175_A;

	public string Title
	{
		get
		{
			return field14171_A.Text;
		}
		set
		{
			field14171_A.Text = value;
			Method14334_A();
		}
	}

	public string Sub
	{
		get
		{
			return field14172_a.Text;
		}
		set
		{
			field14172_a.Text = value ?? "";
			field14172_a.Visible = field14172_a.Text.Length > 0;
			Method14334_A();
		}
	}

	public bool Badge
	{
		get
		{
			return field14174_A.Visible;
		}
		set
		{
			field14174_A.Visible = value;
			field14170_A.field14190_A = (value ? Type1419_p.field13943_E : Type1419_p.field13956_k);
			field14170_A.QueueRedraw();
		}
	}

	public bool Gold
	{
		set
		{
			field14171_A.AddThemeColorOverride("font_color", value ? Type1419_p.field13943_E : Type1419_p.field13956_k);
			field14170_A.field14190_A = (value ? Type1419_p.field13943_E : Type1419_p.field13956_k);
			field14170_A.QueueRedraw();
		}
	}

	public float CardWidth
	{
		get
		{
			return field14175_A;
		}
		set
		{
			field14175_A = value;
			Method14334_A();
		}
	}

	public Vector2 Wanted
	{
		get
		{
			Vector2 combinedMinimumSize = field14173_A.GetCombinedMinimumSize();
			return new Vector2(combinedMinimumSize.X, Mathf.Max(combinedMinimumSize.Y, 58f));
		}
	}

	public Type1468_N()
		: this(Type1472_V.Kind.Star, "")
	{
	}

	public Type1468_N(Type1472_V.Kind P_0, string P_1, Action P_2 = null)
	{
		base.Style = BtnStyle.Dark;
		field14170_A = new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = Type1419_p.field13956_k,
			field14191_A = 26f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		field14171_A = Type1419_p.Method14071_A(P_1, 22, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		field14172_a = Type1419_p.Method14071_A("", 16, new Color(Type1419_p.field13956_k, 0.66f), false, HorizontalAlignment.Left);
		field14172_a.Visible = false;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(-3, field14171_A, field14172_a);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14, field14170_A, vBoxContainer);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field14173_A = new MarginContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		field14173_A.AddThemeConstantOverride("margin_left", 18);
		field14173_A.AddThemeConstantOverride("margin_right", 24);
		field14173_A.AddThemeConstantOverride("margin_top", 9);
		field14173_A.AddThemeConstantOverride("margin_bottom", 12);
		field14173_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field14173_A.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		field14173_A.MinimumSizeChanged += Method14334_A;
		AddChild(field14173_A, forceReadableName: false, InternalMode.Disabled);
		field14174_A = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore,
			Visible = false
		};
		field14174_A.SetAnchorsPreset(LayoutPreset.TopRight);
		field14174_A.OffsetLeft = -20f;
		field14174_A.OffsetRight = 12f;
		field14174_A.OffsetTop = -12f;
		field14174_A.OffsetBottom = 20f;
		field14174_A.Draw += delegate
		{
			Vector2 vector = field14174_A.Size / 2f;
			field14174_A.DrawCircle(vector, 16f, Type1419_p.field13953_J);
			field14174_A.DrawCircle(vector, 13f, Type1419_p.field13943_E);
			Type1419_p.Method14093_A(field14174_A, Type1419_p.FontHeavy, "!", vector, 20, Type1419_p.field13939_C);
		};
		AddChild(field14174_A, forceReadableName: false, InternalMode.Disabled);
		if (P_2 != null)
		{
			base.Pressed += P_2;
		}
	}

	private void Method14334_A()
	{
		Vector2 wanted = Wanted;
		base.CustomMinimumSize = new Vector2(Mathf.Max(wanted.X, field14175_A), wanted.Y);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type1469_A.field14176_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1469_A.field14176_A && P_1.Count == 0)
		{
			Method14334_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1469_A.field14176_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1470_a.field14177_A)
		{
			Title = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1470_a.field14178_a)
		{
			Sub = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1470_a.field14179_B)
		{
			Badge = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1470_a.field14180_b)
		{
			Gold = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1470_a.field14181_C)
		{
			CardWidth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1470_a.field14188_f)
		{
			field14175_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type1470_a.field14177_A)
		{
			from = Title;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1470_a.field14178_a)
		{
			from = Sub;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1470_a.field14179_B)
		{
			value = VariantUtils.CreateFrom<bool>(Badge);
			return true;
		}
		if (name == Type1470_a.field14181_C)
		{
			value = VariantUtils.CreateFrom<float>(CardWidth);
			return true;
		}
		if (name == Type1470_a.field14182_c)
		{
			value = VariantUtils.CreateFrom<Vector2>(Wanted);
			return true;
		}
		if (name == Type1470_a.field14183_D)
		{
			value = VariantUtils.CreateFrom(in field14170_A);
			return true;
		}
		if (name == Type1470_a.field14184_d)
		{
			value = VariantUtils.CreateFrom(in field14171_A);
			return true;
		}
		if (name == Type1470_a.field14185_E)
		{
			value = VariantUtils.CreateFrom(in field14172_a);
			return true;
		}
		if (name == Type1470_a.field14186_e)
		{
			value = VariantUtils.CreateFrom(in field14173_A);
			return true;
		}
		if (name == Type1470_a.field14187_F)
		{
			value = VariantUtils.CreateFrom(in field14174_A);
			return true;
		}
		if (name == Type1470_a.field14188_f)
		{
			value = VariantUtils.CreateFrom(in field14175_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1470_a.field14183_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1470_a.field14184_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1470_a.field14185_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1470_a.field14186_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1470_a.field14187_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1470_a.field14177_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1470_a.field14178_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1470_a.field14179_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1470_a.field14180_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1470_a.field14188_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1470_a.field14181_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1470_a.field14182_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1470_a.field14177_A, Variant.From<string>(Title));
		P_0.AddProperty(Type1470_a.field14178_a, Variant.From<string>(Sub));
		P_0.AddProperty(Type1470_a.field14179_B, Variant.From<bool>(Badge));
		P_0.AddProperty(Type1470_a.field14181_C, Variant.From<float>(CardWidth));
		P_0.AddProperty(Type1470_a.field14188_f, Variant.From(in field14175_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1470_a.field14177_A, out var value))
		{
			Title = value.As<string>();
		}
		if (P_0.TryGetProperty(Type1470_a.field14178_a, out var value2))
		{
			Sub = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1470_a.field14179_B, out var value3))
		{
			Badge = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1470_a.field14181_C, out var value4))
		{
			CardWidth = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1470_a.field14188_f, out var value5))
		{
			field14175_A = value5.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method14343_a()
	{
		Vector2 vector = field14174_A.Size / 2f;
		field14174_A.DrawCircle(vector, 16f, Type1419_p.field13953_J);
		field14174_A.DrawCircle(vector, 13f, Type1419_p.field13943_E);
		Type1419_p.Method14093_A(field14174_A, Type1419_p.FontHeavy, "!", vector, 20, Type1419_p.field13939_C);
	}
}
