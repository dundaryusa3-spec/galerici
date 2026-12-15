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

namespace Recovered_L;

public class Type1601_n : Control, Type1445_s
{
	public class Type1602_A : MethodName
	{
		public static readonly StringName field14741_A = "_HasPoint";

		public static readonly StringName field14742_a = "SetInstant";

		public static readonly StringName field14743_B = "_Ready";

		public static readonly StringName field14744_b = "_GuiInput";

		public static readonly StringName field14745_C = "Flip";

		public static readonly StringName field14746_c = "_Process";

		public static readonly StringName field14747_D = "_Draw";
	}

	public class Type1603_a : PropertyName
	{
		public static readonly StringName field14748_A = "On";

		public static readonly StringName field14749_a = "_on";

		public static readonly StringName field14750_B = "_hover";

		public static readonly StringName field14751_b = "_down";

		public static readonly StringName field14752_C = "_k";
	}

	public class Type1604_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action<bool> field14736_A;

	private bool field14737_A;

	private bool field14738_a;

	private bool field14739_B;

	private float field14740_A;

	public bool On
	{
		get
		{
			return field14737_A;
		}
		set
		{
			field14737_A = value;
			SetProcess(enable: true);
			QueueRedraw();
		}
	}

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<bool> P_0)
	{
		Action<bool> action = field14736_A;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14736_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<bool> P_0)
	{
		Action<bool> action = field14736_A;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14736_A, value, action2);
		}
		while ((object)action != action2);
	}

	public void Method15026_A(bool P_0)
	{
		field14737_A = P_0;
		field14740_A = (P_0 ? 1f : 0f);
		QueueRedraw();
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(92f, Type976_p.IsMobile ? 84 : 46);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.MouseEntered += delegate
		{
			field14738_a = true;
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field14738_a = false;
			field14739_B = false;
			QueueRedraw();
		};
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field14739_B = true;
			}
			else if (field14739_B)
			{
				field14739_B = false;
				AcceptEvent();
				Method15029_A();
			}
		}
	}

	public void Method15029_A()
	{
		On = !field14737_A;
		Type841_x.Audio?.Method561_A("ui_tab", -4f);
		field14736_A?.Invoke(field14737_A);
	}

	public override void _Process(double P_0)
	{
		float num = (field14737_A ? 1f : 0f);
		field14740_A = Mathf.MoveToward(field14740_A, num, (float)P_0 * 7f);
		QueueRedraw();
		if (Mathf.IsEqualApprox(field14740_A, num))
		{
			SetProcess(enable: false);
		}
	}

	public override void _Draw()
	{
		float num = 38f;
		float num2 = 78f;
		Rect2 rect = new Rect2(base.Size.X - num2 - 1f, (base.Size.Y - num) * 0.5f, num2, num);
		float num3 = Type1078_Z.Method10155_B(field14740_A);
		Color color = new Color("#B4A887").Lerp(Type1419_p.field13945_F, num3);
		Color color2 = new Color("#8F8467").Lerp(Type1419_p.field13946_f, num3);
		Type1565_X.Method14832_A(this, rect, num * 0.5f, color2);
		Type1565_X.Method14832_A(this, new Rect2(rect.Position + new Vector2(2.5f, 2.5f), rect.Size - new Vector2(5f, 7f)), num * 0.5f, color);
		float x = Mathf.Lerp(rect.Position.X + num * 0.5f, rect.End.X - num * 0.5f, num3);
		Vector2 vector = new Vector2(x, rect.GetCenter().Y - 1f);
		float radius = num * 0.5f - 5f + (field14738_a ? 1f : 0f);
		DrawCircle(vector + new Vector2(0f, 2.5f), radius, new Color(0f, 0f, 0f, 0.22f), filled: true, -1f, antialiased: true);
		DrawCircle(vector, radius, Type1419_p.field13936_a, filled: true, -1f, antialiased: true);
		if (num3 > 0.5f)
		{
			DrawPolyline(new Vector2[3]
			{
				vector + new Vector2(-5.5f, 0.5f),
				vector + new Vector2(-1.5f, 4.5f),
				vector + new Vector2(6f, -4f)
			}, Type1419_p.field13946_f, 3f, antialiased: true);
		}
		else
		{
			DrawLine(vector + new Vector2(-5f, 0f), vector + new Vector2(5f, 0f), new Color("#8F8467"), 3f, antialiased: true);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type1602_A.field14741_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1602_A.field14742_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1602_A.field14743_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1602_A.field14744_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1602_A.field14745_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1602_A.field14746_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1602_A.field14747_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1602_A.field14741_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1602_A.field14742_a && P_1.Count == 1)
		{
			Method15026_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1602_A.field14743_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1602_A.field14744_b && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1602_A.field14745_C && P_1.Count == 0)
		{
			Method15029_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1602_A.field14746_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1602_A.field14747_D && P_1.Count == 0)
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
		if (method == Type1602_A.field14741_A)
		{
			return true;
		}
		if (method == Type1602_A.field14742_a)
		{
			return true;
		}
		if (method == Type1602_A.field14743_B)
		{
			return true;
		}
		if (method == Type1602_A.field14744_b)
		{
			return true;
		}
		if (method == Type1602_A.field14745_C)
		{
			return true;
		}
		if (method == Type1602_A.field14746_c)
		{
			return true;
		}
		if (method == Type1602_A.field14747_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1603_a.field14748_A)
		{
			On = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1603_a.field14749_a)
		{
			field14737_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1603_a.field14750_B)
		{
			field14738_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1603_a.field14751_b)
		{
			field14739_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1603_a.field14752_C)
		{
			field14740_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1603_a.field14748_A)
		{
			value = VariantUtils.CreateFrom<bool>(On);
			return true;
		}
		if (name == Type1603_a.field14749_a)
		{
			value = VariantUtils.CreateFrom(in field14737_A);
			return true;
		}
		if (name == Type1603_a.field14750_B)
		{
			value = VariantUtils.CreateFrom(in field14738_a);
			return true;
		}
		if (name == Type1603_a.field14751_b)
		{
			value = VariantUtils.CreateFrom(in field14739_B);
			return true;
		}
		if (name == Type1603_a.field14752_C)
		{
			value = VariantUtils.CreateFrom(in field14740_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1603_a.field14749_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1603_a.field14750_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1603_a.field14751_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1603_a.field14752_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1603_a.field14748_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1603_a.field14748_A, Variant.From<bool>(On));
		P_0.AddProperty(Type1603_a.field14749_a, Variant.From(in field14737_A));
		P_0.AddProperty(Type1603_a.field14750_B, Variant.From(in field14738_a));
		P_0.AddProperty(Type1603_a.field14751_b, Variant.From(in field14739_B));
		P_0.AddProperty(Type1603_a.field14752_C, Variant.From(in field14740_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1603_a.field14748_A, out var value))
		{
			On = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1603_a.field14749_a, out var value2))
		{
			field14737_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1603_a.field14750_B, out var value3))
		{
			field14738_a = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1603_a.field14751_b, out var value4))
		{
			field14739_B = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1603_a.field14752_C, out var value5))
		{
			field14740_A = value5.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method15041_a()
	{
		field14738_a = true;
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method15042_B()
	{
		field14738_a = false;
		field14739_B = false;
		QueueRedraw();
	}
}
