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

public class Type1593_m : Control, Type1445_s
{
	public class Type1594_A : MethodName
	{
		public static readonly StringName field14712_A = "_HasPoint";

		public static readonly StringName field14713_a = "_Ready";

		public static readonly StringName field14714_B = "_GuiInput";

		public static readonly StringName field14715_b = "_Draw";
	}

	public class Type1595_a : PropertyName
	{
		public static readonly StringName field14716_A = "_hover";

		public static readonly StringName field14717_a = "_down";
	}

	public class Type1596_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action field14709_A;

	private bool field14710_A;

	private bool field14711_a;

	private static float Radius
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return 21f;
			}
			return 29f;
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
		Action action = field14709_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14709_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field14709_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14709_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(Radius * 2f + 6f, Radius * 2f + 6f);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.TooltipText = Type870_c.Method6855_b("Tutup (Esc)");
		base.MouseEntered += delegate
		{
			field14710_A = true;
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field14710_A = false;
			field14711_a = false;
			QueueRedraw();
		};
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field14711_a = true;
				QueueRedraw();
			}
			else if (field14711_a)
			{
				field14711_a = false;
				QueueRedraw();
				AcceptEvent();
				field14709_A?.Invoke();
			}
		}
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = Radius * (field14711_a ? 0.93f : (field14710_A ? 1.06f : 1f));
		DrawCircle(vector + new Vector2(0f, 3f), num, new Color(0f, 0f, 0f, 0.2f), filled: true, -1f, antialiased: true);
		DrawCircle(vector, num, field14710_A ? Type1419_p.field13947_G : Type1419_p.field13951_I, filled: true, -1f, antialiased: true);
		float num2 = num * 0.36f;
		DrawLine(vector + new Vector2(0f - num2, 0f - num2), vector + new Vector2(num2, num2), Type1419_p.field13956_k, 4.5f, antialiased: true);
		DrawLine(vector + new Vector2(num2, 0f - num2), vector + new Vector2(0f - num2, num2), Type1419_p.field13956_k, 4.5f, antialiased: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1594_A.field14712_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1594_A.field14713_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1594_A.field14714_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1594_A.field14715_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1594_A.field14712_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1594_A.field14713_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1594_A.field14714_B && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1594_A.field14715_b && P_1.Count == 0)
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
		if (method == Type1594_A.field14712_A)
		{
			return true;
		}
		if (method == Type1594_A.field14713_a)
		{
			return true;
		}
		if (method == Type1594_A.field14714_B)
		{
			return true;
		}
		if (method == Type1594_A.field14715_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1595_a.field14716_A)
		{
			field14710_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1595_a.field14717_a)
		{
			field14711_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1595_a.field14716_A)
		{
			value = VariantUtils.CreateFrom(in field14710_A);
			return true;
		}
		if (name == Type1595_a.field14717_a)
		{
			value = VariantUtils.CreateFrom(in field14711_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1595_a.field14716_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1595_a.field14717_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1595_a.field14716_A, Variant.From(in field14710_A));
		P_0.AddProperty(Type1595_a.field14717_a, Variant.From(in field14711_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1595_a.field14716_A, out var value))
		{
			field14710_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1595_a.field14717_a, out var value2))
		{
			field14711_a = value2.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method14986_A()
	{
		field14710_A = true;
		Type841_x.Audio?.Method561_A("ui_hover", -14f);
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method14987_a()
	{
		field14710_A = false;
		field14711_a = false;
		QueueRedraw();
	}
}
