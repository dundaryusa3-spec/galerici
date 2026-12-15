using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_c;

namespace Recovered_l;

public class Type1745_i : Control, Type1445_s
{
	public class Type1746_A : MethodName
	{
		public static readonly StringName field15336_A = "_HasPoint";

		public static readonly StringName field15337_a = "_Process";

		public static readonly StringName field15338_B = "_Ready";

		public static readonly StringName field15339_b = "_GuiInput";

		public static readonly StringName field15340_C = "_Draw";
	}

	public class Type1747_a : PropertyName
	{
		public static readonly StringName field15341_A = "Nudge";

		public static readonly StringName field15342_a = "Open";

		public static readonly StringName field15343_B = "_open";

		public static readonly StringName field15344_b = "_shown";

		public static readonly StringName field15345_C = "_hover";

		public static readonly StringName field15346_c = "_down";

		public static readonly StringName field15347_D = "_nudge";

		public static readonly StringName field15348_d = "_flip";

		public static readonly StringName field15349_E = "_pulse";
	}

	public class Type1748_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action field15328_A;

	private bool field15329_A = true;

	private bool field15330_a = true;

	private bool field15331_B;

	private bool field15332_b;

	private bool field15333_C;

	private float field15334_A = 1f;

	private float field15335_a;

	public bool Nudge
	{
		get
		{
			return field15333_C;
		}
		set
		{
			if (field15333_C != value)
			{
				field15333_C = value;
				field15335_a = 0f;
				SetProcess(value);
				QueueRedraw();
			}
		}
	}

	public bool Open
	{
		get
		{
			return field15329_A;
		}
		set
		{
			if (field15329_A == value)
			{
				return;
			}
			field15329_A = value;
			if (!IsInsideTree())
			{
				field15330_a = value;
				return;
			}
			Tween tween = CreateTween();
			tween.TweenMethod(Callable.From(delegate(float P_0)
			{
				field15334_A = P_0;
				QueueRedraw();
			}), 1f, 0f, 0.09000000357627869);
			tween.TweenCallback(Callable.From(() => field15330_a = field15329_A));
			tween.TweenMethod(Callable.From(delegate(float P_0)
			{
				field15334_A = P_0;
				QueueRedraw();
			}), 0f, 1f, 0.1599999964237213).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		}
	}

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field15328_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15328_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field15328_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15328_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Process(double P_0)
	{
		field15335_a += (float)P_0;
		QueueRedraw();
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(112f, 48f);
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.TooltipText = Type870_c.Method6855_b("Klik untuk membuka atau menutup toko");
		SetProcess(field15333_C);
		base.MouseEntered += delegate
		{
			field15331_B = true;
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field15331_B = false;
			field15332_b = false;
			QueueRedraw();
		};
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field15332_b = true;
				QueueRedraw();
			}
			else if (field15332_b)
			{
				field15332_b = false;
				QueueRedraw();
				AcceptEvent();
				field15328_A?.Invoke();
			}
		}
	}

	public override void _Draw()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		Vector2 vector = new Vector2(x * 0.5f, 3f);
		Rect2 rect = new Rect2(4f, 14f, x - 8f, y - 16f);
		Color color = new Color(Type1419_p.field13939_C, 0.75f);
		DrawLine(vector, new Vector2(rect.Position.X + 16f, rect.Position.Y + 2f), color, 2f, antialiased: true);
		DrawLine(vector, new Vector2(rect.End.X - 16f, rect.Position.Y + 2f), color, 2f, antialiased: true);
		DrawCircle(vector, 3.5f, Type1419_p.field13939_C);
		Color color2 = (field15330_a ? Type1419_p.field13945_F : Type1419_p.field13947_G);
		Color color3 = (field15330_a ? Type1419_p.field13946_f : Type1419_p.field13948_g);
		if (field15331_B)
		{
			color2 = color2.Lightened(0.1f);
		}
		Vector2 center = rect.GetCenter();
		float y2 = Mathf.Max(0.02f, field15334_A) * (field15332_b ? 0.94f : 1f);
		DrawSetTransform(center, 0f, new Vector2(field15332_b ? 0.96f : 1f, y2));
		Rect2 rect2 = new Rect2(-rect.Size * 0.5f, rect.Size);
		if (field15333_C)
		{
			float num = 0.5f + 0.5f * Mathf.Sin(field15335_a * 5.2f);
			DrawStyleBox(Type1419_p.Method14062_A(new Color(Type1419_p.field13943_E, 0.45f + 0.5f * num), 11), rect2.Grow(3f + 2.5f * num));
		}
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.2f), 8), new Rect2(rect2.Position + new Vector2(0f, 3f), rect2.Size));
		DrawStyleBox(Type1419_p.Method14062_A(color3, 8), rect2);
		DrawStyleBox(Type1419_p.Method14062_A(color2, 7), new Rect2(rect2.Position + new Vector2(2f, 2f), rect2.Size - new Vector2(4f, 7f)));
		Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, field15330_a ? Type870_c.Method6855_b("BUKA") : Type870_c.Method6855_b("TUTUP"), new Vector2(0f, -2f), 22, Type1419_p.field13955_K);
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1746_A.field15336_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1746_A.field15337_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1746_A.field15338_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1746_A.field15339_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1746_A.field15340_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1746_A.field15336_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1746_A.field15337_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1746_A.field15338_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1746_A.field15339_b && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1746_A.field15340_C && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1746_A.field15336_A)
		{
			return true;
		}
		if (method == Type1746_A.field15337_a)
		{
			return true;
		}
		if (method == Type1746_A.field15338_B)
		{
			return true;
		}
		if (method == Type1746_A.field15339_b)
		{
			return true;
		}
		if (method == Type1746_A.field15340_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1747_a.field15341_A)
		{
			Nudge = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15342_a)
		{
			Open = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15343_B)
		{
			field15329_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15344_b)
		{
			field15330_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15345_C)
		{
			field15331_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15346_c)
		{
			field15332_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15347_D)
		{
			field15333_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1747_a.field15348_d)
		{
			field15334_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1747_a.field15349_E)
		{
			field15335_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type1747_a.field15341_A)
		{
			from = Nudge;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1747_a.field15342_a)
		{
			from = Open;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1747_a.field15343_B)
		{
			value = VariantUtils.CreateFrom(in field15329_A);
			return true;
		}
		if (name == Type1747_a.field15344_b)
		{
			value = VariantUtils.CreateFrom(in field15330_a);
			return true;
		}
		if (name == Type1747_a.field15345_C)
		{
			value = VariantUtils.CreateFrom(in field15331_B);
			return true;
		}
		if (name == Type1747_a.field15346_c)
		{
			value = VariantUtils.CreateFrom(in field15332_b);
			return true;
		}
		if (name == Type1747_a.field15347_D)
		{
			value = VariantUtils.CreateFrom(in field15333_C);
			return true;
		}
		if (name == Type1747_a.field15348_d)
		{
			value = VariantUtils.CreateFrom(in field15334_A);
			return true;
		}
		if (name == Type1747_a.field15349_E)
		{
			value = VariantUtils.CreateFrom(in field15335_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15343_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15344_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15345_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15346_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15347_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1747_a.field15348_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1747_a.field15349_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15341_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1747_a.field15342_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1747_a.field15341_A, Variant.From<bool>(Nudge));
		P_0.AddProperty(Type1747_a.field15342_a, Variant.From<bool>(Open));
		P_0.AddProperty(Type1747_a.field15343_B, Variant.From(in field15329_A));
		P_0.AddProperty(Type1747_a.field15344_b, Variant.From(in field15330_a));
		P_0.AddProperty(Type1747_a.field15345_C, Variant.From(in field15331_B));
		P_0.AddProperty(Type1747_a.field15346_c, Variant.From(in field15332_b));
		P_0.AddProperty(Type1747_a.field15347_D, Variant.From(in field15333_C));
		P_0.AddProperty(Type1747_a.field15348_d, Variant.From(in field15334_A));
		P_0.AddProperty(Type1747_a.field15349_E, Variant.From(in field15335_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1747_a.field15341_A, out var value))
		{
			Nudge = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15342_a, out var value2))
		{
			Open = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15343_B, out var value3))
		{
			field15329_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15344_b, out var value4))
		{
			field15330_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15345_C, out var value5))
		{
			field15331_B = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15346_c, out var value6))
		{
			field15332_b = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15347_D, out var value7))
		{
			field15333_C = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15348_d, out var value8))
		{
			field15334_A = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type1747_a.field15349_E, out var value9))
		{
			field15335_a = value9.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method15827_A(float P_0)
	{
		field15334_A = P_0;
		QueueRedraw();
	}

	[CompilerGenerated]
	private bool Method15828_A()
	{
		return field15330_a = field15329_A;
	}

	[CompilerGenerated]
	private void Method15829_a(float P_0)
	{
		field15334_A = P_0;
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method15830_a()
	{
		field15331_B = true;
		Type841_x.Audio?.Method561_A("ui_hover", -14f);
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method15831_B()
	{
		field15331_B = false;
		field15332_b = false;
		QueueRedraw();
	}
}
