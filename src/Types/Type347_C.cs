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

namespace Recovered_f;

public class Type347_C : Type1441_S
{
	public class Type348_A : Type1442_A
	{
		public static readonly StringName field2912_A = "_Ready";

		public static readonly StringName field2913_a = "Refresh";
	}

	public class Type349_a : Type1443_a
	{
		public static readonly StringName field2914_A = "TestButton";

		public static readonly StringName field2915_a = "_game";

		public static readonly StringName field2916_B = "_count";

		public static readonly StringName field2917_b = "_note";
	}

	public class Type350_B : Type1444_B
	{
	}

	private HdmiGame field2908_A;

	private Label field2909_A;

	private Label field2910_a;

	[CompilerGenerated]
	private Type1446_h field2911_A;

	public Type1446_h TestButton
	{
		[CompilerGenerated]
		get
		{
			return field2911_A;
		}
		[CompilerGenerated]
		private set
		{
			field2911_A = value;
		}
	}

	public Type347_C()
		: this(null)
	{
	}

	public Type347_C(HdmiGame P_0)
	{
		field2908_A = P_0;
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
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("PORT HDMI BARU"), 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		field2909_A = Type1419_p.Method14071_A("", 44, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer.AddChild(field2909_A, forceReadableName: false, InternalMode.Disabled);
		field2910_a = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field2910_a.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		vBoxContainer.AddChild(field2910_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		TestButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tes Gambar"), BtnStyle.Yellow, 30, delegate
		{
			field2908_A?.Method2530_i();
		});
		TestButton.Name = "TestButton";
		TestButton.CustomMinimumSize = new Vector2(0f, 88f);
		vBoxContainer.AddChild(TestButton, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			vBoxContainer.AddChild(Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[Enter] Tes Gambar")) + "[/center]", 22), forceReadableName: false, InternalMode.Disabled);
		}
		Method2586_A();
	}

	public void Method2586_A()
	{
		if (field2908_A != null && field2909_A != null && GodotObject.IsInstanceValid(field2909_A))
		{
			if (field2908_A.Counts)
			{
				field2909_A.Text = Type870_c.Method6859_A("{0} / {1} kaki", field2908_A.GoodCount, 19);
				field2909_A.AddThemeColorOverride("font_color", (field2908_A.Defects == 0 && field2908_A.AllTouched) ? Type1419_p.field13946_f : Type1419_p.field13939_C);
				field2910_a.Text = ((!field2908_A.Tried) ? Type870_c.Method6855_b("Perbesar, lalu solder kaki satu per satu.") : ((field2908_A.Defects == 0 && field2908_A.AllTouched) ? Type870_c.Method6855_b("Semua kaki rapi. Tes gambarnya.") : Type870_c.Method6859_A("Belum kena: {0}  ·  Jembatan: {1}", field2908_A.DryCount, field2908_A.BridgeCount)));
			}
			else
			{
				field2909_A.Text = Type870_c.Method6855_b("19 kaki");
				field2910_a.Text = Type870_c.Method6855_b("Periksa sendiri: kaki yang kusam belum kena, benang timah di antara dua kaki adalah jembatan.");
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type348_A.field2912_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type348_A.field2913_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type348_A.field2912_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type348_A.field2913_a && P_1.Count == 0)
		{
			Method2586_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type348_A.field2912_A)
		{
			return true;
		}
		if (method == Type348_A.field2913_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type349_a.field2914_A)
		{
			TestButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type349_a.field2915_a)
		{
			field2908_A = VariantUtils.ConvertTo<HdmiGame>(in value);
			return true;
		}
		if (name == Type349_a.field2916_B)
		{
			field2909_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type349_a.field2917_b)
		{
			field2910_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type349_a.field2914_A)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(TestButton);
			return true;
		}
		if (name == Type349_a.field2915_a)
		{
			value = VariantUtils.CreateFrom(in field2908_A);
			return true;
		}
		if (name == Type349_a.field2916_B)
		{
			value = VariantUtils.CreateFrom(in field2909_A);
			return true;
		}
		if (name == Type349_a.field2917_b)
		{
			value = VariantUtils.CreateFrom(in field2910_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type349_a.field2915_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type349_a.field2916_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type349_a.field2917_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type349_a.field2914_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type349_a.field2914_A, Variant.From<Type1446_h>(TestButton));
		P_0.AddProperty(Type349_a.field2915_a, Variant.From(in field2908_A));
		P_0.AddProperty(Type349_a.field2916_B, Variant.From(in field2909_A));
		P_0.AddProperty(Type349_a.field2917_b, Variant.From(in field2910_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type349_a.field2914_A, out var value))
		{
			TestButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type349_a.field2915_a, out var value2))
		{
			field2908_A = value2.As<HdmiGame>();
		}
		if (P_0.TryGetProperty(Type349_a.field2916_B, out var value3))
		{
			field2909_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type349_a.field2917_b, out var value4))
		{
			field2910_a = value4.As<Label>();
		}
	}

	[CompilerGenerated]
	private void Method2595_a()
	{
		field2908_A?.Method2530_i();
	}
}
