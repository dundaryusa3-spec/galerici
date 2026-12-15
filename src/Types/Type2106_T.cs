using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type2106_T : Type2110_U
{
	public class Type2107_A : Type2111_A
	{
		public static readonly StringName field17492_A = "Build";

		public static readonly StringName field17493_a = "_UnhandledKeyInput";
	}

	public class Type2108_a : Type2112_a
	{
		public static readonly StringName field17494_A = "_title";

		public static readonly StringName field17495_a = "_message";

		public static readonly StringName field17496_B = "_confirm";

		public static readonly StringName field17497_b = "_cancel";

		public static readonly StringName field17498_C = "_style";

		public static readonly StringName field17499_c = "_icon";
	}

	public class Type2109_B : Type2113_B
	{
	}

	private readonly string field17485_A;

	private readonly string field17486_a;

	private readonly string field17487_B;

	private readonly string field17488_b;

	private readonly Action field17489_A;

	private readonly BtnStyle field17490_A;

	private readonly Type1472_V.Kind field17491_A;

	public Type2106_T(string P_0, string P_1, string P_2, Action P_3, string P_4 = null, BtnStyle P_5 = BtnStyle.Yellow, Type1472_V.Kind P_6 = Type1472_V.Kind.Info)
	{
		field17485_A = P_0;
		field17486_a = P_1;
		field17487_B = P_2;
		field17488_b = P_4 ?? Type870_c.Method6855_b("Batal");
		field17489_A = P_3;
		field17490_A = P_5;
		field17491_A = P_6;
		field13976_A = 640f;
		field13975_B = true;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = field17491_A,
			field17310_A = 64f,
			field17317_a = (field17491_A == Type1472_V.Kind.Door)
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(field17485_A, 44, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(field17486_a, 26, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(field13976_A - 90f, 0f);
		P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14080_A(0f, 6f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		hBoxContainer2.AddChild(Type1419_p.Method14075_A(field17488_b, BtnStyle.Cream, 28, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(field17487_B, field17490_A, 28, delegate
		{
			Method14116_C();
			field17489_A?.Invoke();
		});
		type1446_h.field14069_A = "ui_confirm";
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && (inputEventKey.Keycode == Key.Enter || inputEventKey.Keycode == Key.KpEnter) && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
			field17489_A?.Invoke();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type2107_A.field17492_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2107_A.field17493_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2107_A.field17492_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2107_A.field17493_a && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2107_A.field17492_A)
		{
			return true;
		}
		if (method == Type2107_A.field17493_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2108_a.field17494_A)
		{
			value = VariantUtils.CreateFrom(in field17485_A);
			return true;
		}
		if (name == Type2108_a.field17495_a)
		{
			value = VariantUtils.CreateFrom(in field17486_a);
			return true;
		}
		if (name == Type2108_a.field17496_B)
		{
			value = VariantUtils.CreateFrom(in field17487_B);
			return true;
		}
		if (name == Type2108_a.field17497_b)
		{
			value = VariantUtils.CreateFrom(in field17488_b);
			return true;
		}
		if (name == Type2108_a.field17498_C)
		{
			value = VariantUtils.CreateFrom(in field17490_A);
			return true;
		}
		if (name == Type2108_a.field17499_c)
		{
			value = VariantUtils.CreateFrom(in field17491_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type2108_a.field17494_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2108_a.field17495_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2108_a.field17496_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2108_a.field17497_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2108_a.field17498_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2108_a.field17499_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}

	[CompilerGenerated]
	private void Method18130_B()
	{
		Method14116_C();
		field17489_A?.Invoke();
	}
}
