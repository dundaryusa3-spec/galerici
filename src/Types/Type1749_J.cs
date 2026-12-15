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

public class Type1749_J : Control, Type1445_s
{
	public class Type1750_A : MethodName
	{
		public static readonly StringName field15358_A = "_HasPoint";

		public static readonly StringName field15359_a = "_Ready";

		public static readonly StringName field15360_B = "SetSpeed";

		public static readonly StringName field15361_b = "IndexAt";

		public static readonly StringName field15362_C = "_GetTooltip";

		public static readonly StringName field15363_c = "_GuiInput";

		public static readonly StringName field15364_D = "_Draw";
	}

	public class Type1751_a : PropertyName
	{
		public static readonly StringName field15365_A = "_sel";

		public static readonly StringName field15366_a = "_hover";

		public static readonly StringName field15367_B = "_down";
	}

	public class Type1752_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action<int> field15350_A;

	private int field15351_A = 1;

	private int field15352_a = -1;

	private int field15353_B = -1;

	private const float field15354_A = 70f;

	private const float field15355_a = 44f;

	private const float field15356_B = 5f;

	private static readonly string[] field15357_A = new string[4]
	{
		Type870_c.Method6860_d("Jeda waktu  [Spasi]"),
		Type870_c.Method6860_d("Kecepatan normal  [1]"),
		Type870_c.Method6860_d("Cepat  [2]"),
		Type870_c.Method6860_d("Sangat cepat  [3]")
	};

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<int> P_0)
	{
		Action<int> action = field15350_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15350_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<int> P_0)
	{
		Action<int> action = field15350_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15350_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(290f, 58f);
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
		base.MouseExited += delegate
		{
			field15352_a = -1;
			field15353_B = -1;
			QueueRedraw();
		};
	}

	public void Method15841_A(float P_0)
	{
		int num = Mathf.Clamp(Mathf.RoundToInt(P_0), 0, 3);
		if (num != field15351_A)
		{
			field15351_A = num;
			QueueRedraw();
		}
	}

	private int Method15842_A(Vector2 P_0)
	{
		Rect2 rect = Type1419_p.Method14067_A(this);
		if (P_0.Y < rect.Position.Y || P_0.Y > rect.End.Y)
		{
			return -1;
		}
		int num = Mathf.FloorToInt((P_0.X - 5f) / 70f);
		if (num < 0 || num >= 4)
		{
			return -1;
		}
		return num;
	}

	public override string _GetTooltip(Vector2 P_0)
	{
		int num = Method15842_A(P_0);
		if (num >= 0)
		{
			return Type870_c.Method6855_b(field15357_A[num]);
		}
		return "";
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseMotion inputEventMouseMotion)
		{
			int num = Method15842_A(inputEventMouseMotion.Position);
			if (num != field15352_a)
			{
				field15352_a = num;
				if (num >= 0)
				{
					Type841_x.Audio?.Method561_A("ui_hover", -14f);
				}
				QueueRedraw();
			}
		}
		else
		{
			if (!(P_0 is InputEventMouseButton inputEventMouseButton) || inputEventMouseButton.ButtonIndex != MouseButton.Left)
			{
				return;
			}
			int num2 = Method15842_A(inputEventMouseButton.Position);
			if (inputEventMouseButton.Pressed)
			{
				field15353_B = num2;
				QueueRedraw();
				return;
			}
			if (field15353_B >= 0 && field15353_B == num2)
			{
				field15350_A?.Invoke(num2);
			}
			field15353_B = -1;
			QueueRedraw();
			AcceptEvent();
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(0f, 0f, base.Size.X, 54f);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.25f), 16), new Rect2(rect.Position + new Vector2(0f, 4f), rect.Size));
		DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13953_J, 16), rect);
		DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13951_I, 13), rect.Grow(-3f));
		for (int i = 0; i < 4; i++)
		{
			Rect2 rect2 = new Rect2(5f + (float)i * 70f, 5f, 70f, 44f);
			bool flag = i == field15351_A;
			Color color = (flag ? Type1419_p.field13939_C : Type1419_p.field13956_k);
			if (flag)
			{
				bool num = i == 0;
				Color color2 = (num ? Type1419_p.field13950_h : Type1419_p.field13943_E);
				Color color3 = (num ? Type1419_p.field13950_h.Darkened(0.25f) : Type1419_p.field13944_e);
				DrawStyleBox(Type1419_p.Method14062_A(color3, 11), rect2.Grow(-1f));
				DrawStyleBox(Type1419_p.Method14062_A(color2, 10), new Rect2(rect2.Position + new Vector2(2f, 2f), rect2.Size - new Vector2(4f, 7f)));
			}
			else if (i == field15352_a)
			{
				DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, (i == field15353_B) ? 0.2f : 0.1f), 10), rect2.Grow(-2f));
			}
			Vector2 vector = rect2.GetCenter() + new Vector2(0f, flag ? (-2) : 0);
			if (!flag)
			{
				color = new Color(color, (i == field15352_a) ? 1f : 0.8f);
			}
			if (i == 0)
			{
				DrawRect(new Rect2(vector.X - 8f, vector.Y - 9f, 6f, 18f), color);
				DrawRect(new Rect2(vector.X + 2f, vector.Y - 9f, 6f, 18f), color);
				continue;
			}
			float num2 = 12f;
			float num3 = 18f;
			float num4 = 1f;
			float num5 = (float)i * num2 + (float)(i - 1) * num4;
			float num6 = vector.X - num5 * 0.5f;
			for (int j = 0; j < i; j++)
			{
				DrawColoredPolygon(new Vector2[3]
				{
					new Vector2(num6, vector.Y - num3 * 0.5f),
					new Vector2(num6 + num2, vector.Y),
					new Vector2(num6, vector.Y + num3 * 0.5f)
				}, color);
				num6 += num2 + num4;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type1750_A.field15358_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1750_A.field15359_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1750_A.field15360_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "speed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1750_A.field15361_b, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1750_A.field15362_C, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "atPosition", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1750_A.field15363_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1750_A.field15364_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1750_A.field15358_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1750_A.field15359_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1750_A.field15360_B && P_1.Count == 1)
		{
			Method15841_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1750_A.field15361_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method15842_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1750_A.field15362_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(_GetTooltip(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1750_A.field15363_c && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1750_A.field15364_D && P_1.Count == 0)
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
		if (method == Type1750_A.field15358_A)
		{
			return true;
		}
		if (method == Type1750_A.field15359_a)
		{
			return true;
		}
		if (method == Type1750_A.field15360_B)
		{
			return true;
		}
		if (method == Type1750_A.field15361_b)
		{
			return true;
		}
		if (method == Type1750_A.field15362_C)
		{
			return true;
		}
		if (method == Type1750_A.field15363_c)
		{
			return true;
		}
		if (method == Type1750_A.field15364_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1751_a.field15365_A)
		{
			field15351_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1751_a.field15366_a)
		{
			field15352_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1751_a.field15367_B)
		{
			field15353_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1751_a.field15365_A)
		{
			value = VariantUtils.CreateFrom(in field15351_A);
			return true;
		}
		if (name == Type1751_a.field15366_a)
		{
			value = VariantUtils.CreateFrom(in field15352_a);
			return true;
		}
		if (name == Type1751_a.field15367_B)
		{
			value = VariantUtils.CreateFrom(in field15353_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1751_a.field15365_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1751_a.field15366_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1751_a.field15367_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1751_a.field15365_A, Variant.From(in field15351_A));
		P_0.AddProperty(Type1751_a.field15366_a, Variant.From(in field15352_a));
		P_0.AddProperty(Type1751_a.field15367_B, Variant.From(in field15353_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1751_a.field15365_A, out var value))
		{
			field15351_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1751_a.field15366_a, out var value2))
		{
			field15352_a = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type1751_a.field15367_B, out var value3))
		{
			field15353_B = value3.As<int>();
		}
	}

	[CompilerGenerated]
	private void Method15856_A()
	{
		field15352_a = -1;
		field15353_B = -1;
		QueueRedraw();
	}
}
