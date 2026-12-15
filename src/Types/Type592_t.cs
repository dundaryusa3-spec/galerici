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

namespace Recovered_G;

public class Type592_t : Type1441_S
{
	public class Type593_A : Type1442_A
	{
		public static readonly StringName field5279_A = "_Ready";

		public static readonly StringName field5280_a = "Refresh";
	}

	public class Type594_a : Type1443_a
	{
		public static readonly StringName field5281_A = "MarkButton";

		public static readonly StringName field5282_a = "_game";

		public static readonly StringName field5283_B = "_pick";

		public static readonly StringName field5284_b = "_note";
	}

	public class Type595_B : Type1444_B
	{
	}

	private ShortGame field5275_A;

	private Label field5276_A;

	private Label field5277_a;

	[CompilerGenerated]
	private Type1446_h field5278_A;

	public Type1446_h MarkButton
	{
		[CompilerGenerated]
		get
		{
			return field5278_A;
		}
		[CompilerGenerated]
		private set
		{
			field5278_A = value;
		}
	}

	public Type592_t()
		: this(null)
	{
	}

	public Type592_t(ShortGame P_0)
	{
		field5275_A = P_0;
		field14050_A = false;
		field14051_a = false;
		field14054_A = 20;
		base.CustomMinimumSize = new Vector2(452f, 0f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		base._Ready();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("CARI KORSLET"), 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		field5276_A = Type1419_p.Method14071_A("", 34, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer.AddChild(field5276_A, forceReadableName: false, InternalMode.Disabled);
		field5277_a = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field5277_a.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		vBoxContainer.AddChild(field5277_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		MarkButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tandai Korslet"), BtnStyle.Yellow, 30, delegate
		{
			field5275_A?.Method4326_D();
		});
		MarkButton.Name = "MarkButton";
		MarkButton.CustomMinimumSize = new Vector2(0f, 88f);
		vBoxContainer.AddChild(MarkButton, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			vBoxContainer.AddChild(Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[Spasi] Tandai  ·  [↑][↓] Tegangan")) + "[/center]", 22), forceReadableName: false, InternalMode.Disabled);
		}
		Method4390_A();
	}

	public static string Method4389_A(ShortGame.Type581_a P_0)
	{
		return Type870_c.Method6855_b(P_0.field5189_a) + " " + P_0.field5188_A;
	}

	public void Method4390_A()
	{
		if (field5275_A != null && field5276_A != null && GodotObject.IsInstanceValid(field5276_A))
		{
			bool flag = field5275_A.Selected >= 0 && field5275_A.Selected < field5275_A.Spots.Count;
			field5276_A.Text = (flag ? Method4389_A(field5275_A.Spots[field5275_A.Selected]) : Type870_c.Method6855_b("Belum ada yang dipilih"));
			field5276_A.AddThemeColorOverride("font_color", (field5275_A.State != ShortGame.Stage.Hunt) ? Type1419_p.field13948_g : (flag ? Type1419_p.field13939_C : Type1419_p.field13940_c));
			field5277_a.Text = ((field5275_A.State != ShortGame.Stage.Hunt) ? Type870_c.Method6855_b("Komponen ini yang korslet.") : (flag ? Type870_c.Method6855_b("Yakin? Tandai, atau klik komponen lain.") : (field5275_A.Thermal ? Type870_c.Method6855_b("Klik komponen yang paling menyala.") : Type870_c.Method6855_b("Klik komponen yang kering paling dulu."))));
			field5277_a.Text = Type1076_Y.Method10137_a(field5277_a.Text);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type593_A.field5279_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type593_A.field5280_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type593_A.field5279_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type593_A.field5280_a && P_1.Count == 0)
		{
			Method4390_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type593_A.field5279_A)
		{
			return true;
		}
		if (method == Type593_A.field5280_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type594_a.field5281_A)
		{
			MarkButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type594_a.field5282_a)
		{
			field5275_A = VariantUtils.ConvertTo<ShortGame>(in value);
			return true;
		}
		if (name == Type594_a.field5283_B)
		{
			field5276_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type594_a.field5284_b)
		{
			field5277_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type594_a.field5281_A)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(MarkButton);
			return true;
		}
		if (name == Type594_a.field5282_a)
		{
			value = VariantUtils.CreateFrom(in field5275_A);
			return true;
		}
		if (name == Type594_a.field5283_B)
		{
			value = VariantUtils.CreateFrom(in field5276_A);
			return true;
		}
		if (name == Type594_a.field5284_b)
		{
			value = VariantUtils.CreateFrom(in field5277_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type594_a.field5282_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type594_a.field5283_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type594_a.field5284_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type594_a.field5281_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type594_a.field5281_A, Variant.From<Type1446_h>(MarkButton));
		P_0.AddProperty(Type594_a.field5282_a, Variant.From(in field5275_A));
		P_0.AddProperty(Type594_a.field5283_B, Variant.From(in field5276_A));
		P_0.AddProperty(Type594_a.field5284_b, Variant.From(in field5277_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type594_a.field5281_A, out var value))
		{
			MarkButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type594_a.field5282_a, out var value2))
		{
			field5275_A = value2.As<ShortGame>();
		}
		if (P_0.TryGetProperty(Type594_a.field5283_B, out var value3))
		{
			field5276_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type594_a.field5284_b, out var value4))
		{
			field5277_a = value4.As<Label>();
		}
	}

	[CompilerGenerated]
	private void Method4399_a()
	{
		field5275_A?.Method4326_D();
	}
}
