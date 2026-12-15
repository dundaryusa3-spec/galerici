using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_L;

public class Type1597_N : Control, Type1445_s
{
	public class Type1598_A : MethodName
	{
		public static readonly StringName field14725_A = "_HasPoint";

		public static readonly StringName field14726_a = "_Ready";

		public static readonly StringName field14727_B = "_GuiInput";

		public static readonly StringName field14728_b = "Nudge";

		public static readonly StringName field14729_C = "SetFromX";

		public static readonly StringName field14730_c = "_Draw";
	}

	public class Type1599_a : PropertyName
	{
		public static readonly StringName field14731_A = "Value";

		public static readonly StringName field14732_a = "Step";

		public static readonly StringName field14733_B = "_value";

		public static readonly StringName field14734_b = "_drag";

		public static readonly StringName field14735_C = "_hover";
	}

	public class Type1600_B : SignalName
	{
	}

	public float field14718_A = 0.05f;

	[CompilerGenerated]
	private Action<float> field14719_A;

	[CompilerGenerated]
	private Action field14720_A;

	private float field14721_a;

	private bool field14722_A;

	private bool field14723_a;

	private const float field14724_B = 20f;

	public float Value
	{
		get
		{
			return field14721_a;
		}
		set
		{
			field14721_a = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<float> P_0)
	{
		Action<float> action = field14719_A;
		Action<float> action2;
		do
		{
			action2 = action;
			Action<float> value = (Action<float>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14719_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<float> P_0)
	{
		Action<float> action = field14719_A;
		Action<float> action2;
		do
		{
			action2 = action;
			Action<float> value = (Action<float>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14719_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field14720_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14720_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field14720_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14720_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		if (base.CustomMinimumSize == Vector2.Zero)
		{
			base.CustomMinimumSize = new Vector2(320f, 44f);
		}
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.MouseEntered += delegate
		{
			field14723_a = true;
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field14723_a = false;
			QueueRedraw();
		};
		base.Resized += base.QueueRedraw;
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton { ButtonIndex: var buttonIndex } inputEventMouseButton)
		{
			if (buttonIndex != MouseButton.Left)
			{
				if (inputEventMouseButton.Pressed)
				{
					switch (buttonIndex)
					{
					case MouseButton.WheelUp:
						Method15002_A(field14718_A);
						AcceptEvent();
						break;
					case MouseButton.WheelDown:
						Method15002_A(0f - field14718_A);
						AcceptEvent();
						break;
					}
				}
			}
			else
			{
				if (inputEventMouseButton.Pressed)
				{
					field14722_A = true;
					Method15003_a(inputEventMouseButton.Position.X);
				}
				else if (field14722_A)
				{
					field14722_A = false;
					field14720_A?.Invoke();
				}
				QueueRedraw();
				AcceptEvent();
			}
		}
		else if (P_0 is InputEventMouseMotion inputEventMouseMotion && field14722_A)
		{
			Method15003_a(inputEventMouseMotion.Position.X);
		}
	}

	private void Method15002_A(float P_0)
	{
		float value = Mathf.Clamp(Mathf.Round((field14721_a + P_0) / field14718_A) * field14718_A, 0f, 1f);
		if (!Mathf.IsEqualApprox(value, field14721_a))
		{
			Value = value;
			field14719_A?.Invoke(field14721_a);
			field14720_A?.Invoke();
		}
	}

	private void Method15003_a(float P_0)
	{
		float num = Mathf.Clamp((P_0 - 20f) / Mathf.Max(1f, base.Size.X - 40f), 0f, 1f);
		if (field14718_A > 0f)
		{
			num = Mathf.Round(num / field14718_A) * field14718_A;
		}
		if (!Mathf.IsEqualApprox(num, field14721_a))
		{
			Value = num;
			field14719_A?.Invoke(field14721_a);
		}
	}

	public override void _Draw()
	{
		float num = base.Size.Y * 0.5f;
		float num2 = 20f;
		float num3 = base.Size.X - 20f;
		float num4 = Mathf.Lerp(num2, num3, field14721_a);
		Type1565_X.Method14832_A(this, new Rect2(num2 - 7f, num - 7f, num3 - num2 + 14f, 14f), 7f, Type1419_p.field13938_b);
		Type1565_X.Method14832_A(this, new Rect2(num2 - 5f, num - 7f + 2f, num3 - num2 + 10f, 10f), 7f, new Color("#D8C99A"));
		if (num4 - num2 > 1f)
		{
			Type1565_X.Method14832_A(this, new Rect2(num2 - 7f, num - 7f, num4 - num2 + 7f, 14f), 7f, Type1419_p.field13944_e);
			Type1565_X.Method14832_A(this, new Rect2(num2 - 5f, num - 7f + 2f, num4 - num2 + 4f, 9f), 7f, Type1419_p.field13943_E);
		}
		for (int i = 0; i <= 4; i++)
		{
			float x = Mathf.Lerp(num2, num3, (float)i / 4f);
			DrawLine(new Vector2(x, num + 13f), new Vector2(x, num + 18f), new Color(Type1419_p.field13941_D, 0.7f), 2f);
		}
		float num5 = (field14722_A ? 18.5f : (field14723_a ? 17.5f : 16f));
		DrawCircle(new Vector2(num4, num + 3f), num5, new Color(0f, 0f, 0f, 0.22f), filled: true, -1f, antialiased: true);
		DrawCircle(new Vector2(num4, num), num5, Type1419_p.field13953_J, filled: true, -1f, antialiased: true);
		DrawCircle(new Vector2(num4, num), num5 - 3.5f, field14722_A ? Type1419_p.field13952_i : Type1419_p.field13951_I, filled: true, -1f, antialiased: true);
		DrawCircle(new Vector2(num4, num), 5.5f, Type1419_p.field13943_E, filled: true, -1f, antialiased: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1598_A.field14725_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1598_A.field14726_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1598_A.field14727_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1598_A.field14728_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1598_A.field14729_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1598_A.field14730_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1598_A.field14725_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1598_A.field14726_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1598_A.field14727_B && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1598_A.field14728_b && P_1.Count == 1)
		{
			Method15002_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1598_A.field14729_C && P_1.Count == 1)
		{
			Method15003_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1598_A.field14730_c && P_1.Count == 0)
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
		if (method == Type1598_A.field14725_A)
		{
			return true;
		}
		if (method == Type1598_A.field14726_a)
		{
			return true;
		}
		if (method == Type1598_A.field14727_B)
		{
			return true;
		}
		if (method == Type1598_A.field14728_b)
		{
			return true;
		}
		if (method == Type1598_A.field14729_C)
		{
			return true;
		}
		if (method == Type1598_A.field14730_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1599_a.field14731_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1599_a.field14732_a)
		{
			field14718_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1599_a.field14733_B)
		{
			field14721_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1599_a.field14734_b)
		{
			field14722_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1599_a.field14735_C)
		{
			field14723_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1599_a.field14731_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type1599_a.field14732_a)
		{
			value = VariantUtils.CreateFrom(in field14718_A);
			return true;
		}
		if (name == Type1599_a.field14733_B)
		{
			value = VariantUtils.CreateFrom(in field14721_a);
			return true;
		}
		if (name == Type1599_a.field14734_b)
		{
			value = VariantUtils.CreateFrom(in field14722_A);
			return true;
		}
		if (name == Type1599_a.field14735_C)
		{
			value = VariantUtils.CreateFrom(in field14723_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1599_a.field14732_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1599_a.field14733_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1599_a.field14734_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1599_a.field14735_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1599_a.field14731_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1599_a.field14731_A, Variant.From<float>(Value));
		P_0.AddProperty(Type1599_a.field14732_a, Variant.From(in field14718_A));
		P_0.AddProperty(Type1599_a.field14733_B, Variant.From(in field14721_a));
		P_0.AddProperty(Type1599_a.field14734_b, Variant.From(in field14722_A));
		P_0.AddProperty(Type1599_a.field14735_C, Variant.From(in field14723_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1599_a.field14731_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1599_a.field14732_a, out var value2))
		{
			field14718_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type1599_a.field14733_B, out var value3))
		{
			field14721_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type1599_a.field14734_b, out var value4))
		{
			field14722_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1599_a.field14735_C, out var value5))
		{
			field14723_a = value5.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method15014_A()
	{
		field14723_a = true;
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method15015_a()
	{
		field14723_a = false;
		QueueRedraw();
	}
}
