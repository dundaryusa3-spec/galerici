using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_Q;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_f;

public class Type456_q : Type1441_S
{
	public class Type457_A : Type1442_A
	{
		public static readonly StringName field3828_A = "_Ready";

		public static readonly StringName field3829_a = "AddHintButton";

		public static readonly StringName field3830_B = "Refresh";

		public static readonly StringName field3831_b = "Detach";
	}

	public class Type458_a : Type1443_a
	{
		public static readonly StringName field3832_A = "HintButton";

		public static readonly StringName field3833_a = "_game";

		public static readonly StringName field3834_B = "_table";
	}

	public class Type459_B : Type1444_B
	{
	}

	private ProbeGame field3825_A;

	private Type460_D field3826_A;

	[CompilerGenerated]
	private Type1414_L field3827_A;

	public Type1414_L HintButton
	{
		[CompilerGenerated]
		get
		{
			return field3827_A;
		}
		[CompilerGenerated]
		private set
		{
			field3827_A = value;
		}
	}

	public Type456_q()
		: this(null)
	{
	}

	public Type456_q(ProbeGame P_0)
	{
		field3825_A = P_0;
		field14050_A = false;
		field14051_a = false;
		field14054_A = 20;
		base.CustomMinimumSize = new Vector2(452f, 0f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		base._Ready();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("SKEMA TEGANGAN"), 33, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A("Normal ±5%", 23, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label2.SizeFlagsVertical = SizeFlags.ShrinkEnd;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field3826_A = new Type460_D(field3825_A);
		vBoxContainer.AddChild(field3826_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		if (Type976_p.IsMobile)
		{
			RichTextLabel node = Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[Ketuk] titik uji untuk mengukur")) + "[/center]");
			vBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tandai Rusak"), BtnStyle.Red, 30, delegate
			{
				field3825_A?.Method3344_e();
			});
			type1446_h.Name = "MarkButton";
			type1446_h.CustomMinimumSize = new Vector2(0f, 92f);
			vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			Method3391_A(vBoxContainer);
		}
		else
		{
			RichTextLabel node2 = Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[LMB] Ukur titik uji\n[RMB] / [Spasi] Tandai Rusak")) + "[/center]");
			vBoxContainer.AddChild(node2, forceReadableName: false, InternalMode.Disabled);
			Method3391_A(vBoxContainer);
		}
	}

	private void Method3391_A(VBoxContainer P_0)
	{
		if (Type1413_P.Configured && field3825_A != null)
		{
			P_0.AddChild(Type1419_p.Method14080_A(0f, 12f), forceReadableName: false, InternalMode.Disabled);
			HintButton = new Type1414_L(Type870_c.Method6855_b("Petunjuk (tonton iklan)"), () => field3825_A?.CanHint ?? false, delegate
			{
				field3825_A?.Method3343_E();
			}, Type976_p.IsMobile ? 24 : 22)
			{
				Name = "HintButton",
				field13884_A = true,
				field13885_A = 6f,
				field13887_A = Type870_c.Method6855_b("Yakin? Tekan lagi"),
				field13891_a = Type870_c.Method6855_b("Petunjuk (Pendukung)")
			};
			if (Type976_p.IsMobile)
			{
				HintButton.CustomMinimumSize = new Vector2(0f, 64f);
			}
			P_0.AddChild(HintButton, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public void Method3392_A()
	{
		field3826_A?.QueueRedraw();
	}

	internal void Method3393_a()
	{
		field3825_A = null;
		field3826_A?.Method3412_A();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type457_A.field3828_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type457_A.field3829_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "v", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type457_A.field3830_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type457_A.field3831_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type457_A.field3828_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type457_A.field3829_a && P_1.Count == 1)
		{
			Method3391_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type457_A.field3830_B && P_1.Count == 0)
		{
			Method3392_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type457_A.field3831_b && P_1.Count == 0)
		{
			Method3393_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type457_A.field3828_A)
		{
			return true;
		}
		if (method == Type457_A.field3829_a)
		{
			return true;
		}
		if (method == Type457_A.field3830_B)
		{
			return true;
		}
		if (method == Type457_A.field3831_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type458_a.field3832_A)
		{
			HintButton = VariantUtils.ConvertTo<Type1414_L>(in value);
			return true;
		}
		if (name == Type458_a.field3833_a)
		{
			field3825_A = VariantUtils.ConvertTo<ProbeGame>(in value);
			return true;
		}
		if (name == Type458_a.field3834_B)
		{
			field3826_A = VariantUtils.ConvertTo<Type460_D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type458_a.field3832_A)
		{
			value = VariantUtils.CreateFrom<Type1414_L>(HintButton);
			return true;
		}
		if (name == Type458_a.field3833_a)
		{
			value = VariantUtils.CreateFrom(in field3825_A);
			return true;
		}
		if (name == Type458_a.field3834_B)
		{
			value = VariantUtils.CreateFrom(in field3826_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type458_a.field3833_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type458_a.field3834_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type458_a.field3832_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type458_a.field3832_A, Variant.From<Type1414_L>(HintButton));
		P_0.AddProperty(Type458_a.field3833_a, Variant.From(in field3825_A));
		P_0.AddProperty(Type458_a.field3834_B, Variant.From(in field3826_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type458_a.field3832_A, out var value))
		{
			HintButton = value.As<Type1414_L>();
		}
		if (P_0.TryGetProperty(Type458_a.field3833_a, out var value2))
		{
			field3825_A = value2.As<ProbeGame>();
		}
		if (P_0.TryGetProperty(Type458_a.field3834_B, out var value3))
		{
			field3826_A = value3.As<Type460_D>();
		}
	}

	[CompilerGenerated]
	private void Method3402_B()
	{
		field3825_A?.Method3344_e();
	}

	[CompilerGenerated]
	private bool Method3403_b()
	{
		return field3825_A?.CanHint ?? false;
	}

	[CompilerGenerated]
	private void Method3404_C()
	{
		field3825_A?.Method3343_E();
	}
}
