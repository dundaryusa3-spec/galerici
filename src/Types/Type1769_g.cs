using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_c;
using Recovered_l;

namespace Recovered_D;

public class Type1769_g : Control
{
	public class Type1770_A : MethodName
	{
		public static readonly StringName field15468_A = "MarkDirty";

		public static readonly StringName field15469_a = "_Ready";

		public static readonly StringName field15470_B = "Reset";

		public static readonly StringName field15471_b = "Sync";

		public static readonly StringName field15472_C = "_Process";
	}

	public class Type1771_a : PropertyName
	{
		public static readonly StringName field15473_A = "_header";

		public static readonly StringName field15474_a = "_count";

		public static readonly StringName field15475_B = "_more";

		public static readonly StringName field15476_b = "_dirty";

		public static readonly StringName field15477_C = "_first";
	}

	public class Type1772_B : SignalName
	{
	}

	public const float field15457_A = 326f;

	public const int field15458_A = 5;

	private const float field15459_a = 40f;

	private const float field15460_B = 8f;

	private readonly List<Type1765_N> field15461_A = new List<Type1765_N>();

	private Control field15462_A;

	private Label field15463_A;

	private Label field15464_a;

	private bool field15465_A = true;

	private bool field15466_a = true;

	[CompilerGenerated]
	private Action field15467_A;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field15467_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15467_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field15467_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15467_A, value, action2);
		}
		while ((object)action != action2);
	}

	public void Method15946_A()
	{
		field15465_A = true;
	}

	public Rect2? Method15947_a()
	{
		if (field15462_A == null || !field15462_A.Visible)
		{
			return null;
		}
		float y = 40f;
		foreach (Type1765_N item in field15461_A)
		{
			if (!item.field15431_A)
			{
				y = Mathf.Max(y, item.field15430_A + item.Size.Y);
			}
		}
		if (field15464_a != null && field15464_a.Visible)
		{
			y = Mathf.Max(y, field15464_a.Position.Y + 30f);
		}
		return new Rect2(base.GlobalPosition, new Vector2(326f, y));
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(326f, 40f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.List,
			field14190_A = Type1419_p.field13956_k,
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14072_A(Type870_c.Method6855_b("SERVISAN"), 24, Type1419_p.field13956_k), forceReadableName: false, InternalMode.Disabled);
		field15463_A = Type1419_p.Method14072_A("", 24, Type1419_p.field13943_E);
		hBoxContainer.AddChild(field15463_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14080_A(4f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2067_T("Tab", 16), forceReadableName: false, InternalMode.Disabled);
		field15462_A = hBoxContainer;
		field15462_A.Visible = false;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field15464_a = Type1419_p.Method14072_A("", 20, Type1419_p.field13956_k);
		field15464_a.HorizontalAlignment = HorizontalAlignment.Left;
		field15464_a.Visible = false;
		AddChild(field15464_a, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method15949_B()
	{
		foreach (Type1765_N item in field15461_A)
		{
			item.QueueFree();
		}
		field15461_A.Clear();
		field15466_a = true;
		field15465_A = true;
	}

	private void Method15950_b()
	{
		field15465_A = false;
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		List<Type863_A> list = sim.QueuedTickets.Concat(from P_0 in sim.DoneTickets
			orderby P_0.DueDay, P_0.DueMinute
			select P_0).ToList();
		foreach (Type1765_N item in field15461_A)
		{
			if (!item.field15431_A && !list.Contains(item.Ticket))
			{
				item.field15431_A = true;
			}
		}
		float num = 40f;
		int num2 = 0;
		foreach (Type863_A field15481_A in list)
		{
			if (num2 >= 5)
			{
				break;
			}
			Type1765_N type1765_N = field15461_A.FirstOrDefault((Type1765_N P_0) => !P_0.field15431_A && P_0.Ticket == field15481_A);
			if (type1765_N == null)
			{
				type1765_N = new Type1765_N(field15481_A);
				type1765_N.A(delegate
				{
					field15467_A?.Invoke();
				});
				AddChild(type1765_N, forceReadableName: false, InternalMode.Disabled);
				type1765_N.Position = new Vector2(-396f - (float)(field15466_a ? (num2 * 90) : 0), num);
				type1765_N.Modulate = new Color(1f, 1f, 1f, 0f);
				field15461_A.Add(type1765_N);
				if (!field15466_a && IsVisibleInTree())
				{
					Type841_x.Audio?.Method561_A("paper_rustle", -8f);
				}
			}
			else if (type1765_N.Method15929_A() && IsVisibleInTree())
			{
				Type1419_p.Method14089_A(type1765_N, 1.06f, 0.24f);
			}
			type1765_N.field15430_A = num;
			num += type1765_N.GetCombinedMinimumSize().Y + 8f;
			num2++;
		}
		foreach (Type1765_N item2 in field15461_A)
		{
			if (!item2.field15431_A && list.IndexOf(item2.Ticket) >= 5)
			{
				item2.field15431_A = true;
			}
		}
		int num3 = list.Count - num2;
		field15464_a.Visible = num3 > 0;
		if (num3 > 0)
		{
			field15464_a.Text = Type870_c.Method6859_A("+{0} servisan lain", num3);
			field15464_a.Position = new Vector2(6f, num);
		}
		field15462_A.Visible = list.Count > 0;
		field15463_A.Text = list.Count.ToString();
		field15466_a = false;
	}

	public override void _Process(double P_0)
	{
		if (!IsVisibleInTree())
		{
			return;
		}
		if (field15465_A)
		{
			Method15950_b();
		}
		float weight = Type1078_Z.Method10151_A(11f, P_0);
		for (int num = field15461_A.Count - 1; num >= 0; num--)
		{
			Type1765_N type1765_N = field15461_A[num];
			float num2 = (type1765_N.field15431_A ? (-406f) : 0f);
			Vector2 position = type1765_N.Position;
			position.X = Mathf.Lerp(position.X, num2, weight);
			position.Y = Mathf.Lerp(position.Y, type1765_N.field15430_A, weight);
			if (Mathf.Abs(position.X - num2) < 0.5f)
			{
				position.X = num2;
			}
			type1765_N.Position = position;
			float num3 = Mathf.Clamp(1f + position.X / 195.6f, 0f, 1f);
			if (Mathf.Abs(type1765_N.Modulate.A - num3) > 0.004f)
			{
				type1765_N.Modulate = new Color(1f, 1f, 1f, num3);
			}
			if (type1765_N.field15431_A && position.X <= -386f)
			{
				field15461_A.RemoveAt(num);
				type1765_N.QueueFree();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1770_A.field15468_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1770_A.field15469_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1770_A.field15470_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1770_A.field15471_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1770_A.field15472_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1770_A.field15468_A && P_1.Count == 0)
		{
			Method15946_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1770_A.field15469_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1770_A.field15470_B && P_1.Count == 0)
		{
			Method15949_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1770_A.field15471_b && P_1.Count == 0)
		{
			Method15950_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1770_A.field15472_C && P_1.Count == 1)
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
		if (method == Type1770_A.field15468_A)
		{
			return true;
		}
		if (method == Type1770_A.field15469_a)
		{
			return true;
		}
		if (method == Type1770_A.field15470_B)
		{
			return true;
		}
		if (method == Type1770_A.field15471_b)
		{
			return true;
		}
		if (method == Type1770_A.field15472_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1771_a.field15473_A)
		{
			field15462_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1771_a.field15474_a)
		{
			field15463_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1771_a.field15475_B)
		{
			field15464_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1771_a.field15476_b)
		{
			field15465_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1771_a.field15477_C)
		{
			field15466_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1771_a.field15473_A)
		{
			value = VariantUtils.CreateFrom(in field15462_A);
			return true;
		}
		if (name == Type1771_a.field15474_a)
		{
			value = VariantUtils.CreateFrom(in field15463_A);
			return true;
		}
		if (name == Type1771_a.field15475_B)
		{
			value = VariantUtils.CreateFrom(in field15464_a);
			return true;
		}
		if (name == Type1771_a.field15476_b)
		{
			value = VariantUtils.CreateFrom(in field15465_A);
			return true;
		}
		if (name == Type1771_a.field15477_C)
		{
			value = VariantUtils.CreateFrom(in field15466_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1771_a.field15473_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1771_a.field15474_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1771_a.field15475_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1771_a.field15476_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1771_a.field15477_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1771_a.field15473_A, Variant.From(in field15462_A));
		P_0.AddProperty(Type1771_a.field15474_a, Variant.From(in field15463_A));
		P_0.AddProperty(Type1771_a.field15475_B, Variant.From(in field15464_a));
		P_0.AddProperty(Type1771_a.field15476_b, Variant.From(in field15465_A));
		P_0.AddProperty(Type1771_a.field15477_C, Variant.From(in field15466_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1771_a.field15473_A, out var value))
		{
			field15462_A = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1771_a.field15474_a, out var value2))
		{
			field15463_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1771_a.field15475_B, out var value3))
		{
			field15464_a = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1771_a.field15476_b, out var value4))
		{
			field15465_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1771_a.field15477_C, out var value5))
		{
			field15466_a = value5.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method15961_C()
	{
		field15467_A?.Invoke();
	}
}
