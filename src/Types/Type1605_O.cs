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

public class Type1605_O : Control, Type1445_s
{
	public class Type1606_A : MethodName
	{
		public static readonly StringName field14759_A = "_HasPoint";

		public static readonly StringName field14760_a = "SetInstant";

		public static readonly StringName field14761_B = "_Ready";

		public static readonly StringName field14762_b = "IndexAt";

		public static readonly StringName field14763_C = "_GuiInput";

		public static readonly StringName field14764_c = "_Process";

		public static readonly StringName field14765_D = "_Draw";
	}

	public class Type1607_a : PropertyName
	{
		public static readonly StringName field14766_A = "Selected";

		public static readonly StringName field14767_a = "Options";

		public static readonly StringName field14768_B = "SegmentWidth";

		public static readonly StringName field14769_b = "_sel";

		public static readonly StringName field14770_C = "_hover";

		public static readonly StringName field14771_c = "_pos";
	}

	public class Type1608_B : SignalName
	{
	}

	public string[] field14753_A = Array.Empty<string>();

	public float field14754_A = 150f;

	[CompilerGenerated]
	private Action<int> field14755_A;

	private int field14756_A;

	private int field14757_a = -1;

	private float field14758_a;

	public int Selected
	{
		get
		{
			return field14756_A;
		}
		set
		{
			field14756_A = Mathf.Clamp(value, 0, Math.Max(0, field14753_A.Length - 1));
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
	public void A(Action<int> P_0)
	{
		Action<int> action = field14755_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14755_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<int> P_0)
	{
		Action<int> action = field14755_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14755_A, value, action2);
		}
		while ((object)action != action2);
	}

	public void Method15053_A(int P_0)
	{
		field14756_A = Mathf.Clamp(P_0, 0, Math.Max(0, field14753_A.Length - 1));
		field14758_a = field14756_A;
		QueueRedraw();
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field14754_A * (float)Math.Max(1, field14753_A.Length) + 8f, 54f);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.MouseExited += delegate
		{
			field14757_a = -1;
			QueueRedraw();
		};
	}

	private int Method15055_A(float P_0)
	{
		return Mathf.Clamp((int)((P_0 - 4f) / field14754_A), 0, Math.Max(0, field14753_A.Length - 1));
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseMotion inputEventMouseMotion)
		{
			int num = Method15055_A(inputEventMouseMotion.Position.X);
			if (num != field14757_a)
			{
				field14757_a = num;
				QueueRedraw();
			}
		}
		else if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			int num2 = Method15055_A(inputEventMouseButton.Position.X);
			AcceptEvent();
			if (num2 != field14756_A)
			{
				Selected = num2;
				Type841_x.Audio?.Method561_A("ui_tab", -4f);
				field14755_A?.Invoke(num2);
			}
		}
	}

	public override void _Process(double P_0)
	{
		field14758_a = Mathf.Lerp(field14758_a, field14756_A, Type1078_Z.Method10151_A(18f, P_0));
		if (Mathf.Abs(field14758_a - (float)field14756_A) < 0.004f)
		{
			field14758_a = field14756_A;
			SetProcess(enable: false);
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, new Vector2(field14754_A * (float)field14753_A.Length + 8f, 50f));
		Type1565_X.Method14832_A(this, rect, 14f, Type1419_p.field13938_b);
		Type1565_X.Method14832_A(this, new Rect2(rect.Position + new Vector2(2f, 2f), rect.Size - new Vector2(4f, 4f)), 12f, new Color("#E0D2A6"));
		Rect2 rect2 = new Rect2(4f + field14758_a * field14754_A, 4f, field14754_A, 42f);
		Type1565_X.Method14832_A(this, new Rect2(rect2.Position + new Vector2(0f, 2f), rect2.Size), 11f, Type1419_p.field13953_J);
		Type1565_X.Method14832_A(this, new Rect2(rect2.Position, rect2.Size - new Vector2(0f, 3f)), 11f, Type1419_p.field13951_I);
		for (int i = 0; i < field14753_A.Length; i++)
		{
			Vector2 vector = new Vector2(4f + ((float)i + 0.5f) * field14754_A, 24f);
			float weight = 1f - Mathf.Clamp(Mathf.Abs(field14758_a - (float)i), 0f, 1f);
			Color color = ((i == field14757_a && i != field14756_A) ? Type1419_p.field13939_C : Type1419_p.field13940_c).Lerp(Type1419_p.field13956_k, weight);
			Type1565_X.Method14838_a(this, Type1419_p.FontBold, field14753_A[i], vector, 25, color);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type1606_A.field14759_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1606_A.field14760_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1606_A.field14761_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1606_A.field14762_b, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1606_A.field14763_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1606_A.field14764_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1606_A.field14765_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1606_A.field14759_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1606_A.field14760_a && P_1.Count == 1)
		{
			Method15053_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1606_A.field14761_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1606_A.field14762_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method15055_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1606_A.field14763_C && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1606_A.field14764_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1606_A.field14765_D && P_1.Count == 0)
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
		if (method == Type1606_A.field14759_A)
		{
			return true;
		}
		if (method == Type1606_A.field14760_a)
		{
			return true;
		}
		if (method == Type1606_A.field14761_B)
		{
			return true;
		}
		if (method == Type1606_A.field14762_b)
		{
			return true;
		}
		if (method == Type1606_A.field14763_C)
		{
			return true;
		}
		if (method == Type1606_A.field14764_c)
		{
			return true;
		}
		if (method == Type1606_A.field14765_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1607_a.field14766_A)
		{
			Selected = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1607_a.field14767_a)
		{
			field14753_A = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		if (name == Type1607_a.field14768_B)
		{
			field14754_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1607_a.field14769_b)
		{
			field14756_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1607_a.field14770_C)
		{
			field14757_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1607_a.field14771_c)
		{
			field14758_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1607_a.field14766_A)
		{
			value = VariantUtils.CreateFrom<int>(Selected);
			return true;
		}
		if (name == Type1607_a.field14767_a)
		{
			value = VariantUtils.CreateFrom(in field14753_A);
			return true;
		}
		if (name == Type1607_a.field14768_B)
		{
			value = VariantUtils.CreateFrom(in field14754_A);
			return true;
		}
		if (name == Type1607_a.field14769_b)
		{
			value = VariantUtils.CreateFrom(in field14756_A);
			return true;
		}
		if (name == Type1607_a.field14770_C)
		{
			value = VariantUtils.CreateFrom(in field14757_a);
			return true;
		}
		if (name == Type1607_a.field14771_c)
		{
			value = VariantUtils.CreateFrom(in field14758_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.PackedStringArray, Type1607_a.field14767_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1607_a.field14768_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1607_a.field14769_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1607_a.field14770_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1607_a.field14771_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1607_a.field14766_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1607_a.field14766_A, Variant.From<int>(Selected));
		P_0.AddProperty(Type1607_a.field14767_a, Variant.From(in field14753_A));
		P_0.AddProperty(Type1607_a.field14768_B, Variant.From(in field14754_A));
		P_0.AddProperty(Type1607_a.field14769_b, Variant.From(in field14756_A));
		P_0.AddProperty(Type1607_a.field14770_C, Variant.From(in field14757_a));
		P_0.AddProperty(Type1607_a.field14771_c, Variant.From(in field14758_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1607_a.field14766_A, out var value))
		{
			Selected = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1607_a.field14767_a, out var value2))
		{
			field14753_A = value2.As<string[]>();
		}
		if (P_0.TryGetProperty(Type1607_a.field14768_B, out var value3))
		{
			field14754_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type1607_a.field14769_b, out var value4))
		{
			field14756_A = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type1607_a.field14770_C, out var value5))
		{
			field14757_a = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1607_a.field14771_c, out var value6))
		{
			field14758_a = value6.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method15068_A()
	{
		field14757_a = -1;
		QueueRedraw();
	}
}
