using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_D;
using Recovered_c;

namespace Recovered_K;

public class Type1391_U : Type2088_v
{
	public class Type1392_A : Type2089_A
	{
		public static readonly StringName field13814_A = "_Ready";

		public static readonly StringName field13815_a = "SetHint";
	}

	public class Type1393_a : Type2090_a
	{
		public static readonly StringName field13816_A = "_title";

		public static readonly StringName field13817_a = "_cost";

		public static readonly StringName field13818_B = "_hintText";

		public static readonly StringName field13819_b = "_band";

		public static readonly StringName field13820_C = "_bandInk";

		public static readonly StringName field13821_c = "_hint";
	}

	public class Type1394_B : Type2091_B
	{
	}

	private readonly string field13808_A;

	private readonly string field13809_a;

	private readonly string field13810_B;

	private readonly Color field13811_A;

	private readonly Color field13812_a;

	private Label field13813_A;

	public Type1391_U(string P_0, Color P_1, Color P_2, string P_3, string P_4)
	{
		field13808_A = P_0;
		field13811_A = P_1;
		field13812_a = P_2;
		field13809_a = P_3;
		field13810_B = P_4;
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
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(field13811_A, 8);
		styleBoxFlat.BorderWidthBottom = 4;
		styleBoxFlat.BorderColor = field13811_A.Darkened(0.22f);
		styleBoxFlat.ContentMarginLeft = 10f;
		styleBoxFlat.ContentMarginRight = 10f;
		styleBoxFlat.ContentMarginTop = 3f;
		styleBoxFlat.ContentMarginBottom = 7f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		panelContainer.AddChild(Type1419_p.Method14071_A(field13808_A, 28, field13812_a, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(field13809_a, 40, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type2049_R.Method17872_A(10f, new Color(Type1419_p.field13939_C, 0.2f)), forceReadableName: false, InternalMode.Disabled);
		field13813_A = Type1419_p.Method14073_A(field13810_B, 21, Type1419_p.field13940_c);
		field13813_A.HorizontalAlignment = HorizontalAlignment.Center;
		field13813_A.CustomMinimumSize = new Vector2(270f, 84f);
		vBoxContainer.AddChild(field13813_A, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method13909_A(string P_0)
	{
		if (field13813_A != null)
		{
			field13813_A.Text = P_0;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1392_A.field13814_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1392_A.field13815_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1392_A.field13814_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1392_A.field13815_a && P_1.Count == 1)
		{
			Method13909_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1392_A.field13814_A)
		{
			return true;
		}
		if (method == Type1392_A.field13815_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1393_a.field13821_c)
		{
			field13813_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1393_a.field13816_A)
		{
			value = VariantUtils.CreateFrom(in field13808_A);
			return true;
		}
		if (name == Type1393_a.field13817_a)
		{
			value = VariantUtils.CreateFrom(in field13809_a);
			return true;
		}
		if (name == Type1393_a.field13818_B)
		{
			value = VariantUtils.CreateFrom(in field13810_B);
			return true;
		}
		if (name == Type1393_a.field13819_b)
		{
			value = VariantUtils.CreateFrom(in field13811_A);
			return true;
		}
		if (name == Type1393_a.field13820_C)
		{
			value = VariantUtils.CreateFrom(in field13812_a);
			return true;
		}
		if (name == Type1393_a.field13821_c)
		{
			value = VariantUtils.CreateFrom(in field13813_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1393_a.field13816_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1393_a.field13817_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1393_a.field13818_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1393_a.field13819_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1393_a.field13820_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1393_a.field13821_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1393_a.field13821_c, Variant.From(in field13813_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1393_a.field13821_c, out var value))
		{
			field13813_A = value.As<Label>();
		}
	}
}
