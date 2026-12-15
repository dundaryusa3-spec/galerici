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

namespace Recovered_L;

public class Type1609_o : Control, Type1445_s
{
	public class Type1610_A : MethodName
	{
		public static readonly StringName field14776_A = "_HasPoint";

		public static readonly StringName field14777_a = "DotPos";

		public static readonly StringName field14778_B = "_Ready";

		public static readonly StringName field14779_b = "_GuiInput";

		public static readonly StringName field14780_C = "_Process";

		public static readonly StringName field14781_c = "_Draw";
	}

	public class Type1611_a : PropertyName
	{
		public static readonly StringName field14782_A = "Current";

		public static readonly StringName field14783_a = "Count";

		public static readonly StringName field14784_B = "_current";

		public static readonly StringName field14785_b = "_pos";
	}

	public class Type1612_B : SignalName
	{
	}

	public int field14772_A = 1;

	[CompilerGenerated]
	private Action<int> field14773_A;

	private int field14774_a;

	private float field14775_A;

	private static float Gap
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return 30f;
			}
			return 46f;
		}
	}

	public int Current
	{
		get
		{
			return field14774_a;
		}
		set
		{
			field14774_a = Mathf.Clamp(value, 0, Math.Max(0, field14772_A - 1));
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
		Action<int> action = field14773_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14773_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<int> P_0)
	{
		Action<int> action = field14773_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14773_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Vector2 Method15078_A(int P_0)
	{
		return new Vector2(10f + Gap * ((float)P_0 + 0.5f), base.Size.Y * 0.5f);
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(Gap * (float)field14772_A + 20f, Type976_p.IsMobile ? 48 : 36);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		field14775_A = field14774_a;
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			int num = Mathf.Clamp(Mathf.RoundToInt((inputEventMouseButton.Position.X - 10f - Gap * 0.5f) / Gap), 0, field14772_A - 1);
			AcceptEvent();
			if (num != field14774_a)
			{
				field14773_A?.Invoke(num);
			}
		}
	}

	public override void _Process(double P_0)
	{
		field14775_A = Mathf.Lerp(field14775_A, field14774_a, Type1078_Z.Method10151_A(16f, P_0));
		if (Mathf.Abs(field14775_A - (float)field14774_a) < 0.004f)
		{
			field14775_A = field14774_a;
			SetProcess(enable: false);
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		float num = base.Size.Y * 0.5f;
		for (int i = 0; i < field14772_A; i++)
		{
			DrawCircle(new Vector2(10f + Gap * ((float)i + 0.5f), num), 6f, new Color(Type1419_p.field13941_D, 0.75f), filled: true, -1f, antialiased: true);
		}
		float num2 = 10f + Gap * (field14775_A + 0.5f);
		Type1565_X.Method14832_A(this, new Rect2(num2 - 15f, num - 8f, 30f, 16f), 8f, Type1419_p.field13944_e);
		Type1565_X.Method14832_A(this, new Rect2(num2 - 15f, num - 9f, 30f, 15f), 7.5f, Type1419_p.field13943_E);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1610_A.field14776_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1610_A.field14777_a, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1610_A.field14778_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1610_A.field14779_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1610_A.field14780_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1610_A.field14781_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1610_A.field14776_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1610_A.field14777_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method15078_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1610_A.field14778_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1610_A.field14779_b && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1610_A.field14780_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1610_A.field14781_c && P_1.Count == 0)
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
		if (method == Type1610_A.field14776_A)
		{
			return true;
		}
		if (method == Type1610_A.field14777_a)
		{
			return true;
		}
		if (method == Type1610_A.field14778_B)
		{
			return true;
		}
		if (method == Type1610_A.field14779_b)
		{
			return true;
		}
		if (method == Type1610_A.field14780_C)
		{
			return true;
		}
		if (method == Type1610_A.field14781_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1611_a.field14782_A)
		{
			Current = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1611_a.field14783_a)
		{
			field14772_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1611_a.field14784_B)
		{
			field14774_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1611_a.field14785_b)
		{
			field14775_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1611_a.field14782_A)
		{
			value = VariantUtils.CreateFrom<int>(Current);
			return true;
		}
		if (name == Type1611_a.field14783_a)
		{
			value = VariantUtils.CreateFrom(in field14772_A);
			return true;
		}
		if (name == Type1611_a.field14784_B)
		{
			value = VariantUtils.CreateFrom(in field14774_a);
			return true;
		}
		if (name == Type1611_a.field14785_b)
		{
			value = VariantUtils.CreateFrom(in field14775_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1611_a.field14783_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1611_a.field14784_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1611_a.field14785_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1611_a.field14782_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1611_a.field14782_A, Variant.From<int>(Current));
		P_0.AddProperty(Type1611_a.field14783_a, Variant.From(in field14772_A));
		P_0.AddProperty(Type1611_a.field14784_B, Variant.From(in field14774_a));
		P_0.AddProperty(Type1611_a.field14785_b, Variant.From(in field14775_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1611_a.field14782_A, out var value))
		{
			Current = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1611_a.field14783_a, out var value2))
		{
			field14772_A = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type1611_a.field14784_B, out var value3))
		{
			field14774_a = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type1611_a.field14785_b, out var value4))
		{
			field14775_A = value4.As<float>();
		}
	}
}
