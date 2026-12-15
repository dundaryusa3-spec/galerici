using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

public class Type1534_a : Type1422_Q
{
	public class Type1535_A : Type1423_A
	{
		public static readonly StringName field14547_A = "Build";

		public static readonly StringName field14548_a = "Confirm";

		public static readonly StringName field14549_B = "_UnhandledKeyInput";
	}

	public class Type1536_a : Type1424_a
	{
		public static readonly StringName field14550_A = "_title";

		public static readonly StringName field14551_a = "_message";

		public static readonly StringName field14552_B = "_confirmText";

		public static readonly StringName field14553_b = "_cancelText";

		public static readonly StringName field14554_C = "_danger";

		public static readonly StringName field14555_c = "_icon";

		public static readonly StringName field14556_D = "_done";
	}

	public class Type1537_B : Type1425_B
	{
	}

	private readonly string field14539_A;

	private readonly string field14540_a;

	private readonly string field14541_B;

	private readonly string field14542_b;

	private readonly Action field14543_A;

	private readonly bool field14544_A;

	private readonly Type1472_V.Kind field14545_A;

	private bool field14546_a;

	public Type1534_a(string P_0, string P_1, string P_2, Action P_3, string P_4 = null, bool P_5 = false, Type1472_V.Kind P_6 = Type1472_V.Kind.Info)
	{
		field14539_A = P_0;
		field14540_a = P_1;
		field14541_B = P_2;
		field14542_b = P_4 ?? Type870_c.Method6855_b("Batal");
		field14543_A = P_3;
		field14544_A = P_5;
		field14545_A = P_6;
		field13976_A = 700f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 18);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		HBoxContainer hBoxContainer2 = hBoxContainer;
		Type1472_V.Kind kind = field14545_A;
		Color? color = (field14544_A ? Type1419_p.field13947_G : Type1419_p.field13951_I);
		Type1472_V.Kind kind2 = field14545_A;
		bool flag = ((kind2 == Type1472_V.Kind.Warning || kind2 == Type1472_V.Kind.Door) ? true : false);
		hBoxContainer2.AddChild(Type1613_A.Method15105_A(kind, 62f, color, flag ? Type1419_p.field13943_E : Type1419_p.field13956_k), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(field14539_A, 42, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(field14540_a, 27, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(16);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(field14542_b, BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(field14541_B, (!field14544_A) ? BtnStyle.Yellow : BtnStyle.Red, 28, Method14697_a);
		type1446_h2.field14069_A = "ui_confirm";
		type1446_h2.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer3.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method14697_a()
	{
		if (!field14546_a)
		{
			field14546_a = true;
			field13980_a = null;
			Method14116_C();
			field14543_A?.Invoke();
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		if (!field14546_a && !field14544_A)
		{
			bool flag = ((P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } && (ulong)(keycode - 4194309) <= 1uL) ? true : false);
			if (flag && Method14114_b())
			{
				GetViewport().SetInputAsHandled();
				Type841_x.Audio?.Method561_A("ui_confirm", -4f);
				Method14697_a();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1535_A.field14547_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1535_A.field14548_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1535_A.field14549_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1535_A.field14547_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1535_A.field14548_a && P_1.Count == 0)
		{
			Method14697_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1535_A.field14549_B && P_1.Count == 1)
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
		if (method == Type1535_A.field14547_A)
		{
			return true;
		}
		if (method == Type1535_A.field14548_a)
		{
			return true;
		}
		if (method == Type1535_A.field14549_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1536_a.field14556_D)
		{
			field14546_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1536_a.field14550_A)
		{
			value = VariantUtils.CreateFrom(in field14539_A);
			return true;
		}
		if (name == Type1536_a.field14551_a)
		{
			value = VariantUtils.CreateFrom(in field14540_a);
			return true;
		}
		if (name == Type1536_a.field14552_B)
		{
			value = VariantUtils.CreateFrom(in field14541_B);
			return true;
		}
		if (name == Type1536_a.field14553_b)
		{
			value = VariantUtils.CreateFrom(in field14542_b);
			return true;
		}
		if (name == Type1536_a.field14554_C)
		{
			value = VariantUtils.CreateFrom(in field14544_A);
			return true;
		}
		if (name == Type1536_a.field14555_c)
		{
			value = VariantUtils.CreateFrom(in field14545_A);
			return true;
		}
		if (name == Type1536_a.field14556_D)
		{
			value = VariantUtils.CreateFrom(in field14546_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1536_a.field14550_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1536_a.field14551_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1536_a.field14552_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1536_a.field14553_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1536_a.field14554_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1536_a.field14555_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1536_a.field14556_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1536_a.field14556_D, Variant.From(in field14546_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1536_a.field14556_D, out var value))
		{
			field14546_a = value.As<bool>();
		}
	}
}
