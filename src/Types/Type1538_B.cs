using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

public class Type1538_B : Type1422_Q
{
	public class Type1539_A : Type1423_A
	{
		public static readonly StringName field14558_A = "Build";

		public static readonly StringName field14559_a = "Choice";

		public static readonly StringName field14560_B = "Pick";

		public static readonly StringName field14561_b = "Answer";

		public static readonly StringName field14562_C = "OnClosed";

		public static readonly StringName field14563_c = "_UnhandledKeyInput";
	}

	public class Type1540_a : Type1424_a
	{
		public static readonly StringName field14564_A = "_done";
	}

	public class Type1541_B : Type1425_B
	{
	}

	private bool field14557_A;

	public Type1538_B()
	{
		field13976_A = 780f;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 18);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(Type1419_p.Method14071_A("BAHASA  ·  LANGUAGE", 42, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(18);
		hBoxContainer2.AddChild(Method14714_A("Bahasa Indonesia", "id"), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method14714_A("English", "en"), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		vBoxContainer.AddChild(Type1419_p.Method14071_A("Bisa diganti kapan saja di Pengaturan.", 23, Type1419_p.field13940_c, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A("You can change it any time in Settings.", 23, Type1419_p.field13940_c, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14079_A(vBoxContainer, 0, 4, 0, 0), forceReadableName: false, InternalMode.Disabled);
	}

	private Type1446_h Method14714_A(string P_0, string P_1)
	{
		Type1446_h type1446_h = Type1419_p.Method14075_A(P_0, (P_1 == Type870_c.Current) ? BtnStyle.Yellow : BtnStyle.Cream, 34, delegate
		{
			Method14715_A(P_1);
		});
		type1446_h.Name = "Pick_" + P_1;
		type1446_h.field14069_A = "ui_confirm";
		type1446_h.CustomMinimumSize = new Vector2(0f, Type976_p.IsMobile ? 120 : 104);
		type1446_h.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		return type1446_h;
	}

	public void Method14715_A(string P_0)
	{
		if (field14557_A)
		{
			return;
		}
		Method14716_a(P_0);
		field13980_a = null;
		Method14116_C();
		if (Type870_c.field7938_b == null && !(P_0 == Type870_c.Current))
		{
			Type870_c.Method6853_B(P_0);
			GameRoot root = Type841_x.Root;
			if (root != null && root.Current == GameRoot.Screen.Menu)
			{
				Type841_x.Root.Method6460_a();
			}
		}
	}

	private void Method14716_a(string P_0)
	{
		field14557_A = true;
		if (Type841_x.Settings != null)
		{
			Type841_x.Settings.Language = P_0;
			Type841_x.Settings.LanguageAsked = true;
			Type841_x.Settings.Method9903_B();
		}
	}

	protected override void Virtual_A()
	{
		if (!field14557_A)
		{
			Method14716_a(Type870_c.Current);
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		bool flag = field14557_A;
		if (!flag)
		{
			bool flag2 = ((P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } && (ulong)(keycode - 4194309) <= 1uL) ? true : false);
			flag = !flag2;
		}
		if (!flag && Method14114_b())
		{
			GetViewport().SetInputAsHandled();
			Type841_x.Audio?.Method561_A("ui_confirm", -4f);
			Method14715_A(Type870_c.Current);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1539_A.field14558_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1539_A.field14559_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "lang", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1539_A.field14560_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "lang", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1539_A.field14561_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "lang", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1539_A.field14562_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1539_A.field14563_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1539_A.field14558_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1539_A.field14559_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method14714_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1539_A.field14560_B && P_1.Count == 1)
		{
			Method14715_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1539_A.field14561_b && P_1.Count == 1)
		{
			Method14716_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1539_A.field14562_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1539_A.field14563_c && P_1.Count == 1)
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
		if (method == Type1539_A.field14558_A)
		{
			return true;
		}
		if (method == Type1539_A.field14559_a)
		{
			return true;
		}
		if (method == Type1539_A.field14560_B)
		{
			return true;
		}
		if (method == Type1539_A.field14561_b)
		{
			return true;
		}
		if (method == Type1539_A.field14562_C)
		{
			return true;
		}
		if (method == Type1539_A.field14563_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1540_a.field14564_A)
		{
			field14557_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1540_a.field14564_A)
		{
			value = VariantUtils.CreateFrom(in field14557_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1540_a.field14564_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1540_a.field14564_A, Variant.From(in field14557_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1540_a.field14564_A, out var value))
		{
			field14557_A = value.As<bool>();
		}
	}
}
