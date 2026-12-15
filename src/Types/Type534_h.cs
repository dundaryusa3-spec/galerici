using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type534_h : Control
{
	public class Type535_A : MethodName
	{
		public static readonly StringName field4765_A = "Press";

		public static readonly StringName field4766_a = "_GuiInput";

		public static readonly StringName field4767_B = "_Process";

		public static readonly StringName field4768_b = "Tri";

		public static readonly StringName field4769_C = "_Draw";
	}

	public class Type536_a : PropertyName
	{
		public static readonly StringName field4770_A = "Arrow";

		public static readonly StringName field4771_a = "Disabled";

		public static readonly StringName field4772_B = "_flash";

		public static readonly StringName field4773_b = "_hover";
	}

	public class Type537_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action field4760_A;

	public Vector2 field4761_A = Vector2.Up;

	public bool field4762_A;

	private float field4763_A;

	private bool field4764_a;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field4760_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field4760_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field4760_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field4760_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Type534_h()
	{
		base.MouseFilter = MouseFilterEnum.Stop;
		base.CustomMinimumSize = (Type976_p.IsMobile ? new Vector2(88f, 78f) : new Vector2(62f, 52f));
		base.MouseEntered += delegate
		{
			field4764_a = true;
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field4764_a = false;
			QueueRedraw();
		};
	}

	public void Method3991_A()
	{
		if (!field4762_A)
		{
			field4763_A = 1f;
			Type814_X.Method6304_A(field4760_A, delegate(Action P_0)
			{
				P_0();
			});
			QueueRedraw();
		}
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			Method3991_A();
			AcceptEvent();
		}
	}

	public override void _Process(double P_0)
	{
		if (!(field4763_A <= 0f))
		{
			field4763_A = Mathf.Max(0f, field4763_A - (float)P_0 * 5f);
			QueueRedraw();
		}
	}

	private void Method3994_A(Vector2 P_0, Vector2 P_1, float P_2, Color P_3)
	{
		Vector2 vector = new Vector2(0f - P_1.Y, P_1.X);
		DrawColoredPolygon(new Vector2[3]
		{
			P_0 + P_1 * P_2,
			P_0 - P_1 * P_2 * 0.6f + vector * P_2 * 0.85f,
			P_0 - P_1 * P_2 * 0.6f - vector * P_2 * 0.85f
		}, P_3);
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		DrawStyleBox(Type1419_p.Method14062_A((field4762_A ? new Color("#2B323C") : (field4764_a ? new Color("#56657A") : new Color("#445063"))).Lerp(Type1419_p.field13943_E, 0.6f * field4763_A), 12, 2, new Color("#1B2028"), 0, 0f, 6), rect);
		Color color = (field4762_A ? new Color(Type1419_p.field13956_k, 0.25f) : Type1419_p.field13956_k);
		Vector2 vector = rect.GetCenter() + new Vector2(0f, -2f);
		float num = Mathf.Min(base.Size.X, base.Size.Y) * 0.22f;
		if (field4761_A == Vector2.Up || field4761_A == Vector2.Down)
		{
			Method3994_A(vector, field4761_A, num * 1.15f, color);
		}
		else if (field4761_A == Vector2.Right)
		{
			Method3994_A(vector + new Vector2((0f - num) * 0.95f, 0f), Vector2.Left, num * 0.8f, color);
			Method3994_A(vector + new Vector2(num * 0.95f, 0f), Vector2.Right, num * 0.8f, color);
		}
		else
		{
			Method3994_A(vector + new Vector2((0f - num) * 0.95f, 0f), Vector2.Right, num * 0.8f, color);
			Method3994_A(vector + new Vector2(num * 0.95f, 0f), Vector2.Left, num * 0.8f, color);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type535_A.field4765_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type535_A.field4766_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type535_A.field4767_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type535_A.field4768_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type535_A.field4769_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type535_A.field4765_A && P_1.Count == 0)
		{
			Method3991_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type535_A.field4766_a && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type535_A.field4767_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type535_A.field4768_b && P_1.Count == 4)
		{
			Method3994_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type535_A.field4769_C && P_1.Count == 0)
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
		if (method == Type535_A.field4765_A)
		{
			return true;
		}
		if (method == Type535_A.field4766_a)
		{
			return true;
		}
		if (method == Type535_A.field4767_B)
		{
			return true;
		}
		if (method == Type535_A.field4768_b)
		{
			return true;
		}
		if (method == Type535_A.field4769_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type536_a.field4770_A)
		{
			field4761_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type536_a.field4771_a)
		{
			field4762_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type536_a.field4772_B)
		{
			field4763_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type536_a.field4773_b)
		{
			field4764_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type536_a.field4770_A)
		{
			value = VariantUtils.CreateFrom(in field4761_A);
			return true;
		}
		if (name == Type536_a.field4771_a)
		{
			value = VariantUtils.CreateFrom(in field4762_A);
			return true;
		}
		if (name == Type536_a.field4772_B)
		{
			value = VariantUtils.CreateFrom(in field4763_A);
			return true;
		}
		if (name == Type536_a.field4773_b)
		{
			value = VariantUtils.CreateFrom(in field4764_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2, Type536_a.field4770_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type536_a.field4771_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type536_a.field4772_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type536_a.field4773_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type536_a.field4770_A, Variant.From(in field4761_A));
		P_0.AddProperty(Type536_a.field4771_a, Variant.From(in field4762_A));
		P_0.AddProperty(Type536_a.field4772_B, Variant.From(in field4763_A));
		P_0.AddProperty(Type536_a.field4773_b, Variant.From(in field4764_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type536_a.field4770_A, out var value))
		{
			field4761_A = value.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type536_a.field4771_a, out var value2))
		{
			field4762_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type536_a.field4772_B, out var value3))
		{
			field4763_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type536_a.field4773_b, out var value4))
		{
			field4764_a = value4.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method4004_a()
	{
		field4764_a = true;
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method4005_B()
	{
		field4764_a = false;
		QueueRedraw();
	}
}
