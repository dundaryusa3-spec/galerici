using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_l;

public class Type1765_N : Type2088_v
{
	public class Type1766_A : Type2089_A
	{
		public static readonly StringName field15442_A = "_Ready";

		public static readonly StringName field15443_a = "Refresh";

		public static readonly StringName field15444_B = "_Process";
	}

	public class Type1767_a : Type2090_a
	{
		public static readonly StringName field15445_A = "TargetY";

		public static readonly StringName field15446_a = "Leaving";

		public static readonly StringName field15447_B = "_no";

		public static readonly StringName field15448_b = "_name";

		public static readonly StringName field15449_C = "_due";

		public static readonly StringName field15450_c = "_status";

		public static readonly StringName field15451_D = "_wait";

		public static readonly StringName field15452_d = "_patience";

		public static readonly StringName field15453_E = "_lastState";

		public static readonly StringName field15454_e = "_lastAssist";

		public static readonly StringName field15455_F = "_lastRush";

		public static readonly StringName field15456_f = "_blink";
	}

	public class Type1768_B : Type2091_B
	{
	}

	[CompilerGenerated]
	private readonly Type863_A field15429_A;

	public float field15430_A;

	public bool field15431_A;

	private Label field15432_A;

	private Label field15433_a;

	private Label field15434_B;

	private PanelContainer field15435_A;

	private PanelContainer field15436_a;

	private Type2071_t field15437_A;

	private TicketState field15438_A;

	private bool field15439_a;

	private bool field15440_B;

	private double field15441_A;

	public Type863_A Ticket
	{
		[CompilerGenerated]
		get
		{
			return field15429_A;
		}
	}

	public Type1765_N(Type863_A P_0)
	{
		field15429_A = P_0;
		field17406_B = true;
		field17407_b = true;
		field17398_A = 10;
		field17399_a = 9;
		field17400_B = 10;
		field17401_b = 6;
		field17408_A = "paper_rustle";
		field15438_A = P_0.State;
		field15439_a = P_0.ByAssistant;
	}

	public override void _Ready()
	{
		base._Ready();
		base.CustomMinimumSize = new Vector2(326f, 0f);
		base.TooltipText = Type870_c.Method6855_b("Buka papan servis");
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2058_S(Ticket.Device, 54f)
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(5);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		field15432_A = Type1419_p.Method14071_A(Type1077_y.Method10145_A(Ticket.No), 25, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		hBoxContainer2.AddChild(field15432_A, forceReadableName: false, InternalMode.Disabled);
		string text = Type870_c.Method6855_b(Ticket.Device?.Short ?? "");
		field15433_a = Type1419_p.Method14071_A(Ticket.IsWarranty ? Type870_c.Method6859_A("{0} · garansi", text) : text, 20, Ticket.IsWarranty ? Type1419_p.field13948_g : Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field15433_a.ClipText = true;
		field15433_a.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.AddChild(field15433_a, forceReadableName: false, InternalMode.Disabled);
		field15436_a = Type2049_R.Method17855_A(Type870_c.Method6855_b("DITUNGGU"), Type1419_p.field13947_G, Type1419_p.field13955_K, 15);
		hBoxContainer2.AddChild(field15436_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(8);
		hBoxContainer3.MouseFilter = MouseFilterEnum.Ignore;
		field15435_A = Type2049_R.Method17855_A(Type870_c.Method6855_b("Antri"), Type1419_p.field13951_I, Type1419_p.field13956_k, 16);
		hBoxContainer3.AddChild(field15435_A, forceReadableName: false, InternalMode.Disabled);
		field15437_A = new Type2071_t
		{
			field17339_A = true,
			field17340_A = 10f,
			CustomMinimumSize = new Vector2(40f, 10f),
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		hBoxContainer3.AddChild(field15437_A, forceReadableName: false, InternalMode.Disabled);
		field15434_B = Type1419_p.Method14071_A("", 18, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		field15434_B.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer3.AddChild(field15434_B, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		Method15929_A();
	}

	public bool Method15929_A()
	{
		if (field15435_A == null)
		{
			return false;
		}
		Type863_A ticket = Ticket;
		Type1279_k type1279_k = Type2049_R.Method17843_A(ticket);
		var (text, color) = ticket.State switch
		{
			TicketState.InRepair => (!ticket.ByAssistant) ? (Type870_c.Method6855_b("Dikerjakan"), Type1419_p.field13949_H) : (Type870_c.Method6859_A("Dikerjakan {0} {1}", ticket.WorkerName, Type1077_y.Method10146_B(ticket.AssistProgress)), Type1419_p.field13949_H), 
			TicketState.Repaired => (Type870_c.Method6855_b("Selesai"), Type1419_p.field13946_f), 
			TicketState.Failed => (Type870_c.Method6855_b("Gagal"), Type1419_p.field13947_G), 
			_ => (ticket.StepIndex > 0 || Type1106_j.Method10752_C(ticket)) ? (Type870_c.Method6855_b("Ditunda"), Type1419_p.field13950_h.Darkened(0.12f)) : (Type870_c.Method6855_b("Antri"), Type1419_p.field13951_I), 
		};
		Type2049_R.Method17856_A(field15435_A, text, color);
		TicketState state = ticket.State;
		bool flag = (uint)(state - 3) <= 1u;
		bool flag2 = flag;
		bool flag3 = !flag2 && ticket.WaitInShop && type1279_k != null;
		bool flag4 = !flag2 && ticket.Rush;
		if (flag4 != field15440_B || flag4)
		{
			field15440_B = flag4;
			bool flag5 = flag4 && Type841_x.Sim != null && Type841_x.Sim.Method11681_b(ticket);
			Type2049_R.Method17856_A(field15436_a, (!flag4) ? Type870_c.Method6855_b("DITUNGGU") : (flag5 ? Type870_c.Method6855_b("KILAT TELAT") : Type870_c.Method6859_A("KILAT {0}", Type1077_y.Method10143_A(ticket.RushMinute))), (flag4 && !flag5) ? Type1419_p.field13950_h : Type1419_p.field13947_G);
		}
		field15436_a.Visible = flag3 || flag4;
		field15437_A.Visible = flag3;
		field15434_B.Visible = !flag3;
		if (flag3)
		{
			field15437_A.Value = type1279_k.Patience01;
		}
		else if (flag2)
		{
			Label label = field15434_B;
			Type1316_w pc = ticket.Pc;
			label.Text = ((pc == null || !pc.Own) ? ((type1279_k != null) ? Type870_c.Method6855_b("Mau diambil") : Type2049_R.Method17845_B(ticket)) : ((type1279_k != null) ? Type870_c.Method6855_b("Mau dibeli") : Type870_c.Method6859_A("Dipajang {0}", Type1077_y.Method10139_A(ticket.Pc.Ask))));
			field15434_B.AddThemeColorOverride("font_color", Type1419_p.field13940_c);
		}
		else
		{
			Type1316_w pc = ticket.Pc;
			if (pc != null && pc.Own)
			{
				field15434_B.Text = Type870_c.Method6855_b("Untuk dipajang");
				field15434_B.AddThemeColorOverride("font_color", Type1419_p.field13940_c);
			}
			else
			{
				bool flag6 = Type2049_R.Method17844_a(ticket);
				field15434_B.Text = (flag6 ? Type870_c.Method6855_b("Telat!") : Type2049_R.Method17845_B(ticket));
				field15434_B.AddThemeColorOverride("font_color", flag6 ? Type1419_p.field13948_g : Type1419_p.field13940_c);
			}
		}
		bool result = ticket.State != field15438_A || ticket.ByAssistant != field15439_a;
		field15438_A = ticket.State;
		field15439_a = ticket.ByAssistant;
		return result;
	}

	public override void _Process(double P_0)
	{
		if (field15437_A == null || !field15437_A.Visible)
		{
			return;
		}
		Type1279_k type1279_k = Type2049_R.Method17843_A(Ticket);
		if (type1279_k != null)
		{
			float patience = type1279_k.Patience01;
			field15437_A.Value = patience;
			if (patience < 0.3f)
			{
				field15441_A += P_0 * 7.0;
				field15436_a.Modulate = new Color(1f, 1f, 1f, 0.55f + 0.45f * Mathf.Abs(Mathf.Sin((float)field15441_A)));
			}
			else if (field15436_a.Modulate.A < 1f)
			{
				field15436_a.Modulate = Colors.White;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1766_A.field15442_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1766_A.field15443_a, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1766_A.field15444_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1766_A.field15442_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1766_A.field15443_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15929_A());
			return true;
		}
		if (method == Type1766_A.field15444_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1766_A.field15442_A)
		{
			return true;
		}
		if (method == Type1766_A.field15443_a)
		{
			return true;
		}
		if (method == Type1766_A.field15444_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1767_a.field15445_A)
		{
			field15430_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1767_a.field15446_a)
		{
			field15431_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1767_a.field15447_B)
		{
			field15432_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1767_a.field15448_b)
		{
			field15433_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1767_a.field15449_C)
		{
			field15434_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1767_a.field15450_c)
		{
			field15435_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1767_a.field15451_D)
		{
			field15436_a = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1767_a.field15452_d)
		{
			field15437_A = VariantUtils.ConvertTo<Type2071_t>(in value);
			return true;
		}
		if (name == Type1767_a.field15453_E)
		{
			field15438_A = VariantUtils.ConvertTo<TicketState>(in value);
			return true;
		}
		if (name == Type1767_a.field15454_e)
		{
			field15439_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1767_a.field15455_F)
		{
			field15440_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1767_a.field15456_f)
		{
			field15441_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1767_a.field15445_A)
		{
			value = VariantUtils.CreateFrom(in field15430_A);
			return true;
		}
		if (name == Type1767_a.field15446_a)
		{
			value = VariantUtils.CreateFrom(in field15431_A);
			return true;
		}
		if (name == Type1767_a.field15447_B)
		{
			value = VariantUtils.CreateFrom(in field15432_A);
			return true;
		}
		if (name == Type1767_a.field15448_b)
		{
			value = VariantUtils.CreateFrom(in field15433_a);
			return true;
		}
		if (name == Type1767_a.field15449_C)
		{
			value = VariantUtils.CreateFrom(in field15434_B);
			return true;
		}
		if (name == Type1767_a.field15450_c)
		{
			value = VariantUtils.CreateFrom(in field15435_A);
			return true;
		}
		if (name == Type1767_a.field15451_D)
		{
			value = VariantUtils.CreateFrom(in field15436_a);
			return true;
		}
		if (name == Type1767_a.field15452_d)
		{
			value = VariantUtils.CreateFrom(in field15437_A);
			return true;
		}
		if (name == Type1767_a.field15453_E)
		{
			value = VariantUtils.CreateFrom(in field15438_A);
			return true;
		}
		if (name == Type1767_a.field15454_e)
		{
			value = VariantUtils.CreateFrom(in field15439_a);
			return true;
		}
		if (name == Type1767_a.field15455_F)
		{
			value = VariantUtils.CreateFrom(in field15440_B);
			return true;
		}
		if (name == Type1767_a.field15456_f)
		{
			value = VariantUtils.CreateFrom(in field15441_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1767_a.field15445_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1767_a.field15446_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1767_a.field15447_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1767_a.field15448_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1767_a.field15449_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1767_a.field15450_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1767_a.field15451_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1767_a.field15452_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1767_a.field15453_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1767_a.field15454_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1767_a.field15455_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1767_a.field15456_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1767_a.field15445_A, Variant.From(in field15430_A));
		P_0.AddProperty(Type1767_a.field15446_a, Variant.From(in field15431_A));
		P_0.AddProperty(Type1767_a.field15447_B, Variant.From(in field15432_A));
		P_0.AddProperty(Type1767_a.field15448_b, Variant.From(in field15433_a));
		P_0.AddProperty(Type1767_a.field15449_C, Variant.From(in field15434_B));
		P_0.AddProperty(Type1767_a.field15450_c, Variant.From(in field15435_A));
		P_0.AddProperty(Type1767_a.field15451_D, Variant.From(in field15436_a));
		P_0.AddProperty(Type1767_a.field15452_d, Variant.From(in field15437_A));
		P_0.AddProperty(Type1767_a.field15453_E, Variant.From(in field15438_A));
		P_0.AddProperty(Type1767_a.field15454_e, Variant.From(in field15439_a));
		P_0.AddProperty(Type1767_a.field15455_F, Variant.From(in field15440_B));
		P_0.AddProperty(Type1767_a.field15456_f, Variant.From(in field15441_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1767_a.field15445_A, out var value))
		{
			field15430_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15446_a, out var value2))
		{
			field15431_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15447_B, out var value3))
		{
			field15432_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15448_b, out var value4))
		{
			field15433_a = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15449_C, out var value5))
		{
			field15434_B = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15450_c, out var value6))
		{
			field15435_A = value6.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15451_D, out var value7))
		{
			field15436_a = value7.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15452_d, out var value8))
		{
			field15437_A = value8.As<Type2071_t>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15453_E, out var value9))
		{
			field15438_A = value9.As<TicketState>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15454_e, out var value10))
		{
			field15439_a = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15455_F, out var value11))
		{
			field15440_B = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type1767_a.field15456_f, out var value12))
		{
			field15441_A = value12.As<double>();
		}
	}
}
