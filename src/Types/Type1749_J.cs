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

	private const float ButtonWidth = 70f;

	private const float ButtonHeight = 44f;

	private const float Inset = 5f;

	private const float DragThreshold = 12f;
	private int? pressedPointer;
	private Vector2 pressOrigin;

	private static readonly string[] field15357_A = new string[2]
	{
		Type870_c.Method6860_d("Jeda waktu  [Spasi]"),
		Type870_c.Method6860_d("Kecepatan normal  [1]")
	};

	public override bool _HasPoint(Vector2 P_0)
	{
		return Method15842_A(P_0) >= 0;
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
		base.CustomMinimumSize = new Vector2(2 * Inset + field15357_A.Length * ButtonWidth, 58f);
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
		base.MouseExited += Method15856_A;
		base.VisibilityChanged += Method15856_A;
	}

	public void Method15841_A(float P_0)
	{
		int num = P_0 > 0f ? 1 : 0;
		if (num != field15351_A)
		{
			field15351_A = num;
			QueueRedraw();
		}
	}

	private static Rect2 ButtonRect(int index)
	{
		return new Rect2(Inset + index * ButtonWidth, Inset, ButtonWidth, ButtonHeight);
	}

	private int Method15842_A(Vector2 P_0)
	{
		for (int i = 0; i < field15357_A.Length; i++)
			if (ButtonRect(i).HasPoint(P_0)) return i;
		return -1;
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
		// Handle each physical pointer once when touch and mouse emulation are both active.
		if (P_0.Device == InputEvent.DeviceIdEmulation) return;
		if (P_0 is InputEventMouseMotion motion)
		{
			int hover = Method15842_A(motion.Position);
			if (hover != field15352_a)
			{
				field15352_a = hover;
				if (hover >= 0) Type841_x.Audio?.Method561_A("ui_hover", -14f);
				QueueRedraw();
			}
			CheckDrag(-1, motion.Position);
		}
		else if (P_0 is InputEventScreenDrag drag)
			CheckDrag(drag.Index, drag.Position);
		else if (P_0 is InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse)
			HandleButton(-1, mouse.Position, mouse.Pressed, mouse.Canceled);
		else if (P_0 is InputEventScreenTouch touch)
			HandleButton(touch.Index, touch.Position, touch.Pressed, touch.Canceled);
	}

	private void CheckDrag(int pointer, Vector2 position)
	{
		if (pressedPointer == pointer && (Method15842_A(position) != field15353_B ||
			position.DistanceSquaredTo(pressOrigin) > DragThreshold * DragThreshold))
			Method15856_A();
	}

	private void HandleButton(int pointer, Vector2 position, bool pressed, bool canceled)
	{
		if (pressedPointer.HasValue && pressedPointer != pointer) return;
		int index = Method15842_A(position);
		if (pressed && !canceled && index >= 0)
		{
			pressOrigin = position;
			pressedPointer = pointer;
			field15353_B = index;
		}
		else
		{
			bool activate = !canceled && !pressed && index >= 0 && pressedPointer == pointer &&
				field15353_B == index && position.DistanceSquaredTo(pressOrigin) <= DragThreshold * DragThreshold;
			pressedPointer = null;
			field15353_B = -1;
			if (activate) field15350_A?.Invoke(index);
		}
		QueueRedraw();
		AcceptEvent();
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(0f, 0f, base.CustomMinimumSize.X, 54f);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.25f), 16), new Rect2(rect.Position + new Vector2(0f, 4f), rect.Size));
		DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13953_J, 16), rect);
		DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13951_I, 13), rect.Grow(-3f));
		for (int i = 0; i < field15357_A.Length; i++)
		{
			Rect2 rect2 = ButtonRect(i);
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
			else if (i == field15352_a || i == field15353_B)
			{
				DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, (i == field15353_B) ? 0.2f : 0.1f), 10), rect2.Grow(-2f));
			}
			Vector2 vector = rect2.GetCenter() + new Vector2(0f, flag ? (-2) : 0);
			if (!flag)
			{
				color = new Color(color, (i == field15352_a || i == field15353_B) ? 1f : 0.8f);
			}
			if (i == 0)
			{
				DrawRect(new Rect2(vector.X - 8f, vector.Y - 9f, 6f, 18f), color);
				DrawRect(new Rect2(vector.X + 2f, vector.Y - 9f, 6f, 18f), color);
				continue;
			}
			DrawColoredPolygon(new Vector2[]
			{
				vector + new Vector2(-6f, -9f),
				vector + new Vector2(6f, 0f),
				vector + new Vector2(-6f, 9f)
			}, color);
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

	private void Method15856_A()
	{
		pressedPointer = null;
		field15352_a = -1;
		field15353_B = -1;
		QueueRedraw();
	}
}
