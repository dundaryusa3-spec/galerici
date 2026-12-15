using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_D;

public class Type1757_G : Control
{
	public class Type1758_A : MethodName
	{
		public static readonly StringName field15382_A = "_Ready";

		public static readonly StringName field15383_a = "_Process";

		public static readonly StringName field15384_B = "SetSlide";

		public static readonly StringName field15385_b = "Agenda";

		public static readonly StringName field15386_C = "Announce";

		public static readonly StringName field15387_c = "Dismiss";
	}

	public class Type1759_a : PropertyName
	{
		public static readonly StringName field15388_A = "_title";

		public static readonly StringName field15389_a = "_sub";

		public static readonly StringName field15390_B = "_tween";

		public static readonly StringName field15391_b = "_content";
	}

	public class Type1760_B : SignalName
	{
	}

	private const float field15375_A = 204f;

	private const float field15376_a = 150f;

	private Label field15377_A;

	private Label field15378_a;

	private Tween field15379_A;

	private Control field15380_A;

	private static Type1757_G field15381_A;

	public static bool Showing
	{
		get
		{
			if (field15381_A != null && GodotObject.IsInstanceValid(field15381_A) && field15381_A.Visible)
			{
				return field15381_A.IsVisibleInTree();
			}
			return false;
		}
	}

	public override void _Ready()
	{
		field15381_A = this;
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide, LayoutPresetMode.Minsize);
		Method15883_A(1f);
		CenterContainer centerContainer = new CenterContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(centerContainer);
		AddChild(centerContainer, forceReadableName: false, InternalMode.Disabled);
		field15380_A = centerContainer;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		centerContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13943_E, 10, 0, Type1419_p.field13944_e, 12, 0f, 6);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 34f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 0f;
		styleBoxFlat.ContentMarginBottom = 8f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		field15377_A = Type1419_p.Method14071_A("", 60, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true);
		panelContainer.AddChild(field15377_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		field15378_a = Type1419_p.Method14072_A("", 28, Type1419_p.field13956_k, true, 10);
		vBoxContainer.AddChild(field15378_a, forceReadableName: false, InternalMode.Disabled);
		base.Visible = false;
		base.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	public override void _Process(double P_0)
	{
		if (base.Visible && field15380_A != null)
		{
			float a = Mathf.MoveToward(field15380_A.Modulate.A, Type1422_Q.AnyOpen ? 0f : 1f, (float)P_0 / 0.15f);
			if (!Mathf.IsEqualApprox(a, field15380_A.Modulate.A))
			{
				field15380_A.Modulate = new Color(1f, 1f, 1f, a);
			}
		}
	}

	private void Method15883_A(float P_0)
	{
		base.OffsetTop = 204f - 30f * (1f - P_0);
		base.OffsetBottom = base.OffsetTop + 150f;
	}

	private static string Method15884_A(int P_0)
	{
		Type867_b state = Type841_x.State;
		if (state == null)
		{
			return "";
		}
		int num = 0;
		int num2 = 0;
		foreach (Type863_A ticket in state.Tickets)
		{
			TicketState state2 = ticket.State;
			if ((uint)(state2 - 1) <= 1u)
			{
				num++;
				continue;
			}
			state2 = ticket.State;
			if ((uint)(state2 - 3) <= 1u)
			{
				num2++;
			}
		}
		if (num > 0 && num2 > 0)
		{
			return Type870_c.Method6859_A("{0} servisan menunggu dikerjakan  ·  {1} siap diambil", num, num2);
		}
		if (num > 0)
		{
			return Type870_c.Method6859_A("{0} servisan menunggu dikerjakan di rak antrian", num);
		}
		if (num2 > 0)
		{
			return Type870_c.Method6859_A("{0} servisan siap diambil pemiliknya", num2);
		}
		if (P_0 > 1)
		{
			return Type870_c.Method6855_b("Rak antrian kosong. Siap menyambut pelanggan!");
		}
		return Type870_c.Method6859_A("Hari pertama buka. Semoga laris, {0}!", "Mas Raka");
	}

	public void Method15885_a(int P_0)
	{
		if (field15377_A != null && IsInsideTree())
		{
			field15379_A?.Kill();
			field15377_A.Text = Type870_c.Method6859_A("HARI {0}  ·  {1}", P_0, Type870_c.Method6855_b(Type1207_C.Method11551_A(P_0)).ToUpperInvariant());
			field15378_a.Text = Method15884_A(P_0);
			base.Visible = true;
			base.Modulate = new Color(1f, 1f, 1f, 0f);
			Method15883_A(0f);
			field15379_A = CreateTween();
			field15379_A.TweenInterval(0.6000000238418579);
			field15379_A.TweenMethod(Callable.From<float>(Method15883_A), 0f, 1f, 0.41999998688697815).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
			field15379_A.Parallel().TweenProperty(this, "modulate:a", 1f, 0.25);
			field15379_A.TweenInterval(2.200000047683716);
			field15379_A.TweenProperty(this, "modulate:a", 0f, 0.5).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.In);
			field15379_A.TweenCallback(Callable.From(() => base.Visible = false));
		}
	}

	public void Method15886_A()
	{
		field15379_A?.Kill();
		field15379_A = null;
		base.Visible = false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1758_A.field15382_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1758_A.field15383_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1758_A.field15384_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "k", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1758_A.field15385_b, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1758_A.field15386_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1758_A.field15387_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1758_A.field15382_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1758_A.field15383_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1758_A.field15384_B && P_1.Count == 1)
		{
			Method15883_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1758_A.field15385_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15884_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1758_A.field15386_C && P_1.Count == 1)
		{
			Method15885_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1758_A.field15387_c && P_1.Count == 0)
		{
			Method15886_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15889_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1758_A.field15385_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15884_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1758_A.field15382_A)
		{
			return true;
		}
		if (method == Type1758_A.field15383_a)
		{
			return true;
		}
		if (method == Type1758_A.field15384_B)
		{
			return true;
		}
		if (method == Type1758_A.field15385_b)
		{
			return true;
		}
		if (method == Type1758_A.field15386_C)
		{
			return true;
		}
		if (method == Type1758_A.field15387_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1759_a.field15388_A)
		{
			field15377_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1759_a.field15389_a)
		{
			field15378_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1759_a.field15390_B)
		{
			field15379_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type1759_a.field15391_b)
		{
			field15380_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1759_a.field15388_A)
		{
			value = VariantUtils.CreateFrom(in field15377_A);
			return true;
		}
		if (name == Type1759_a.field15389_a)
		{
			value = VariantUtils.CreateFrom(in field15378_a);
			return true;
		}
		if (name == Type1759_a.field15390_B)
		{
			value = VariantUtils.CreateFrom(in field15379_A);
			return true;
		}
		if (name == Type1759_a.field15391_b)
		{
			value = VariantUtils.CreateFrom(in field15380_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1759_a.field15388_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1759_a.field15389_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1759_a.field15390_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1759_a.field15391_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1759_a.field15388_A, Variant.From(in field15377_A));
		P_0.AddProperty(Type1759_a.field15389_a, Variant.From(in field15378_a));
		P_0.AddProperty(Type1759_a.field15390_B, Variant.From(in field15379_A));
		P_0.AddProperty(Type1759_a.field15391_b, Variant.From(in field15380_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1759_a.field15388_A, out var value))
		{
			field15377_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type1759_a.field15389_a, out var value2))
		{
			field15378_a = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1759_a.field15390_B, out var value3))
		{
			field15379_A = value3.As<Tween>();
		}
		if (P_0.TryGetProperty(Type1759_a.field15391_b, out var value4))
		{
			field15380_A = value4.As<Control>();
		}
	}

	[CompilerGenerated]
	private bool Method15897_a()
	{
		return base.Visible = false;
	}
}
