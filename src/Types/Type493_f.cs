using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type493_f : PanelContainer
{
	public enum Arrow
	{
		Right,
		Down,
		Up,
		Left
	}

	public class Type495_a : MethodName
	{
		public static readonly StringName field4396_A = "Say";

		public static readonly StringName field4397_a = "Dismiss";
	}

	public class Type496_B : PropertyName
	{
		public static readonly StringName field4398_A = "Shown";

		public static readonly StringName field4399_a = "_label";

		public static readonly StringName field4400_B = "_arrow";

		public static readonly StringName field4401_b = "_shown";

		public static readonly StringName field4402_C = "_text";
	}

	public class Type497_b : SignalName
	{
	}

	private readonly Label field4387_A;

	private readonly Type498_G field4388_A = new Type498_G();

	private bool field4389_A;

	private string field4390_A = "";

	public bool Shown => field4389_A;

	public Type493_f()
	{
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.9f), 13, 3, new Color(Type1419_p.field13943_E, 0.9f), 8, 10f);
		styleBoxFlat.ContentMarginLeft = 16f;
		styleBoxFlat.ContentMarginRight = 12f;
		AddThemeStyleboxOverride("panel", styleBoxFlat);
		base.MouseFilter = MouseFilterEnum.Ignore;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field4387_A = Type1419_p.Method14071_A("", 25, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		hBoxContainer.AddChild(field4387_A, forceReadableName: false, InternalMode.Disabled);
		field4388_A.CustomMinimumSize = new Vector2(34f, 34f);
		field4388_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(field4388_A, forceReadableName: false, InternalMode.Disabled);
		base.Visible = false;
	}

	public void Method3680_A(string P_0, Arrow P_1)
	{
		P_0 = Type1076_Y.Method10137_a(P_0);
		field4388_A.field4403_A = P_1;
		Node parent = field4388_A.GetParent();
		parent?.MoveChild(field4388_A, (P_1 != Arrow.Left) ? (parent.GetChildCount() - 1) : 0);
		if (!field4389_A || !(field4390_A == P_0))
		{
			field4390_A = P_0;
			field4387_A.Text = P_0;
			ResetSize();
			if (!field4389_A)
			{
				field4389_A = true;
				base.Visible = true;
				base.Modulate = new Color(1f, 1f, 1f, 0f);
				CreateTween().TweenProperty(this, "modulate:a", 1f, 0.18000000715255737);
			}
		}
	}

	public void Method3681_A()
	{
		if (field4389_A)
		{
			field4389_A = false;
			base.Visible = false;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type495_a.field4396_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "arrow", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type495_a.field4397_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type495_a.field4396_A && P_1.Count == 2)
		{
			Method3680_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Arrow>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type495_a.field4397_a && P_1.Count == 0)
		{
			Method3681_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type495_a.field4396_A)
		{
			return true;
		}
		if (method == Type495_a.field4397_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type496_B.field4401_b)
		{
			field4389_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type496_B.field4402_C)
		{
			field4390_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type496_B.field4398_A)
		{
			value = VariantUtils.CreateFrom<bool>(Shown);
			return true;
		}
		if (name == Type496_B.field4399_a)
		{
			value = VariantUtils.CreateFrom(in field4387_A);
			return true;
		}
		if (name == Type496_B.field4400_B)
		{
			value = VariantUtils.CreateFrom(in field4388_A);
			return true;
		}
		if (name == Type496_B.field4401_b)
		{
			value = VariantUtils.CreateFrom(in field4389_A);
			return true;
		}
		if (name == Type496_B.field4402_C)
		{
			value = VariantUtils.CreateFrom(in field4390_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type496_B.field4399_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type496_B.field4400_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type496_B.field4401_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type496_B.field4402_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type496_B.field4398_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type496_B.field4401_b, Variant.From(in field4389_A));
		P_0.AddProperty(Type496_B.field4402_C, Variant.From(in field4390_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type496_B.field4401_b, out var value))
		{
			field4389_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type496_B.field4402_C, out var value2))
		{
			field4390_A = value2.As<string>();
		}
	}
}
