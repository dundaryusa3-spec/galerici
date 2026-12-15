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

namespace Recovered_m;

public class Type2122_x : Control, Type1445_s
{
	public class Type2123_A : MethodName
	{
		public static readonly StringName field17523_A = "_HasPoint";

		public static readonly StringName field17524_a = "_Ready";

		public static readonly StringName field17525_B = "_GuiInput";

		public static readonly StringName field17526_b = "_Draw";
	}

	public class Type2124_a : PropertyName
	{
		public static readonly StringName field17527_A = "Diameter";

		public static readonly StringName field17528_a = "_hover";

		public static readonly StringName field17529_B = "_down";
	}

	public class Type2125_B : SignalName
	{
	}

	public float field17519_A = (Type976_p.IsMobile ? 68f : 52f);

	[CompilerGenerated]
	private Action field17520_A;

	private bool field17521_A;

	private bool field17522_a;

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field17520_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field17520_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field17520_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field17520_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field17519_A, field17519_A);
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.TooltipText = Type870_c.Method6855_b("Tutup [Esc]");
		base.MouseEntered += delegate
		{
			field17521_A = true;
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field17521_A = false;
			field17522_a = false;
			QueueRedraw();
		};
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field17522_a = true;
				QueueRedraw();
			}
			else if (field17522_a)
			{
				field17522_a = false;
				QueueRedraw();
				AcceptEvent();
				field17520_A?.Invoke();
			}
		}
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field17519_A * 0.5f * (field17522_a ? 0.94f : (field17521_A ? 1.06f : 1f));
		DrawCircle(vector + new Vector2(0f, 3f), num, new Color(0f, 0f, 0f, 0.22f));
		DrawCircle(vector, num, Type1419_p.field13948_g);
		DrawCircle(vector + new Vector2(0f, -2f), num - 3f, field17521_A ? Type1419_p.field13947_G.Lightened(0.12f) : Type1419_p.field13947_G);
		float num2 = num * 0.8f;
		Type1472_V.Method14352_A(this, Type1472_V.Kind.Cross, new Rect2(vector + new Vector2(0f, -2f) - new Vector2(num2, num2) * 0.5f, new Vector2(num2, num2)), Type1419_p.field13956_k);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type2123_A.field17523_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2123_A.field17524_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2123_A.field17525_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2123_A.field17526_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2123_A.field17523_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type2123_A.field17524_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2123_A.field17525_B && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2123_A.field17526_b && P_1.Count == 0)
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
		if (method == Type2123_A.field17523_A)
		{
			return true;
		}
		if (method == Type2123_A.field17524_a)
		{
			return true;
		}
		if (method == Type2123_A.field17525_B)
		{
			return true;
		}
		if (method == Type2123_A.field17526_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2124_a.field17527_A)
		{
			field17519_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2124_a.field17528_a)
		{
			field17521_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2124_a.field17529_B)
		{
			field17522_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2124_a.field17527_A)
		{
			value = VariantUtils.CreateFrom(in field17519_A);
			return true;
		}
		if (name == Type2124_a.field17528_a)
		{
			value = VariantUtils.CreateFrom(in field17521_A);
			return true;
		}
		if (name == Type2124_a.field17529_B)
		{
			value = VariantUtils.CreateFrom(in field17522_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type2124_a.field17527_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2124_a.field17528_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2124_a.field17529_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2124_a.field17527_A, Variant.From(in field17519_A));
		P_0.AddProperty(Type2124_a.field17528_a, Variant.From(in field17521_A));
		P_0.AddProperty(Type2124_a.field17529_B, Variant.From(in field17522_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2124_a.field17527_A, out var value))
		{
			field17519_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type2124_a.field17528_a, out var value2))
		{
			field17521_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type2124_a.field17529_B, out var value3))
		{
			field17522_a = value3.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method18200_A()
	{
		field17521_A = true;
		Type841_x.Audio?.Method561_A("ui_hover", -14f);
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method18201_a()
	{
		field17521_A = false;
		field17522_a = false;
		QueueRedraw();
	}
}
