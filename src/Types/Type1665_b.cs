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
using Recovered_k;
using ServisJaya;

namespace Recovered_D;

public class Type1665_b : Control
{
	public class Type1666_A : MethodName
	{
		public static readonly StringName field15056_A = "_Ready";

		public static readonly StringName field15057_a = "Hurry";

		public static readonly StringName field15058_B = "_Process";

		public static readonly StringName field15059_b = "Dismiss";
	}

	public class Type1667_a : PropertyName
	{
		public static readonly StringName field15060_A = "Id";

		public static readonly StringName field15061_a = "PaperHeight";

		public static readonly StringName field15062_B = "Closing";

		public static readonly StringName field15063_b = "FromLeft";

		public static readonly StringName field15064_C = "_title";

		public static readonly StringName field15065_c = "_body";

		public static readonly StringName field15066_D = "_icon";

		public static readonly StringName field15067_d = "_accent";

		public static readonly StringName field15068_E = "_ink";

		public static readonly StringName field15069_e = "_seconds";

		public static readonly StringName field15070_F = "_left";

		public static readonly StringName field15071_f = "_hover";

		public static readonly StringName field15072_G = "_closing";

		public static readonly StringName field15073_g = "_paper";

		public static readonly StringName field15074_H = "_ok";

		public static readonly StringName field15075_h = "_bar";
	}

	public class Type1668_B : SignalName
	{
	}

	public const float field15040_A = 480f;

	[CompilerGenerated]
	private readonly string field15041_A;

	[CompilerGenerated]
	private Action field15042_A;

	public bool field15043_A;

	private readonly string field15044_a;

	private readonly string field15045_B;

	private readonly Type1472_V.Kind field15046_A;

	private readonly Color field15047_A;

	private readonly Color field15048_a;

	private readonly float field15049_a;

	private float field15050_B;

	private bool field15051_a;

	private bool field15052_B;

	private Type1441_S field15053_A;

	private Type1446_h field15054_A;

	private Type1669_C field15055_A;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field15041_A;
		}
	}

	public float PaperHeight
	{
		get
		{
			if (field15053_A != null)
			{
				return Mathf.Max(field15053_A.Size.Y, field15053_A.GetCombinedMinimumSize().Y);
			}
			return 0f;
		}
	}

	public bool Closing => field15052_B;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field15042_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15042_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field15042_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15042_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Type1665_b(string P_0, string P_1, string P_2, Type1472_V.Kind P_3, Color P_4, Color P_5, float P_6)
	{
		field15041_A = P_0;
		field15044_a = P_1;
		field15045_B = P_2;
		field15046_A = P_3;
		field15047_A = P_4;
		field15048_a = P_5;
		field15049_a = Mathf.Max(3f, P_6);
		field15050_B = field15049_a;
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		field15053_A = new Type1441_S
		{
			field14050_A = true,
			field14051_a = true,
			field14053_A = -1.2f,
			field14054_A = 22,
			CustomMinimumSize = new Vector2(480f, 0f)
		};
		field15053_A.MouseFilter = MouseFilterEnum.Stop;
		field15053_A.MouseEntered += delegate
		{
			field15051_a = true;
		};
		field15053_A.MouseExited += delegate
		{
			field15051_a = false;
		};
		AddChild(field15053_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		field15053_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(Type1613_A.Method15105_A(field15046_A, 54f, field15047_A, field15048_a), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("PETUNJUK"), 17, Type1419_p.field13941_D, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(field15044_a, 31, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(field15045_B, 24, Type1419_p.field13939_C);
		label2.CustomMinimumSize = new Vector2(436f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		field15055_A = new Type1669_C
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer2.AddChild(field15055_A, forceReadableName: false, InternalMode.Disabled);
		field15054_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Mengerti"), BtnStyle.Yellow, 23, delegate
		{
			Method15410_A(false);
		});
		field15054_A.CustomMinimumSize = new Vector2(150f, 0f);
		hBoxContainer2.AddChild(field15054_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14079_A(hBoxContainer2, 0, 2, 18, 0), forceReadableName: false, InternalMode.Disabled);
		float x = 600f * (field15043_A ? (-1f) : 1f);
		field15053_A.Position = new Vector2(x, 0f);
		field15053_A.Modulate = new Color(1f, 1f, 1f, 0f);
		Tween tween = CreateTween().SetParallel();
		tween.TweenProperty(field15053_A, "position:x", 0f, 0.5).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(field15053_A, "modulate:a", 1f, 0.20000000298023224);
		Type841_x.Audio?.Method561_A("notification", -7f);
	}

	public void Method15407_A(float P_0)
	{
		if (field15050_B > P_0)
		{
			field15050_B = P_0;
		}
	}

	public override void _Process(double P_0)
	{
		if (field15052_B)
		{
			return;
		}
		bool anyOpen = Type1422_Q.AnyOpen;
		float num = Mathf.MoveToward(base.Modulate.A, anyOpen ? 0f : 1f, (float)P_0 * 6f);
		if (!Mathf.IsEqualApprox(num, base.Modulate.A))
		{
			base.Modulate = new Color(1f, 1f, 1f, num);
		}
		field15053_A.Visible = num > 0.02f;
		if (anyOpen)
		{
			field15051_a = false;
		}
		if (!(field15051_a || anyOpen))
		{
			GameRoot root = Type841_x.Root;
			if (root == null || !root.Transitioning)
			{
				field15050_B -= (float)P_0;
			}
		}
		if (field15055_A != null)
		{
			field15055_A.Value = Mathf.Clamp(field15050_B / field15049_a, 0f, 1f);
		}
		if (field15050_B <= 0f)
		{
			Method15410_A(true);
		}
	}

	public void Method15410_A(bool P_0, bool P_1 = false)
	{
		if (!field15052_B)
		{
			field15052_B = true;
			if (P_0 && !P_1)
			{
				Type841_x.Audio?.Method561_A("paper_rustle", -12f);
			}
			field15053_A.MouseFilter = MouseFilterEnum.Ignore;
			field15054_A.MouseFilter = MouseFilterEnum.Ignore;
			Tween tween = CreateTween().SetParallel();
			tween.TweenProperty(field15053_A, "position:x", 600f * (field15043_A ? (-1f) : 1f), 0.2800000011920929).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.In);
			tween.TweenProperty(field15053_A, "modulate:a", 0f, 0.25999999046325684);
			tween.Chain().TweenCallback(Callable.From(delegate
			{
				field15042_A?.Invoke();
				QueueFree();
			}));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1666_A.field15056_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1666_A.field15057_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "maxSeconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1666_A.field15058_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1666_A.field15059_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "auto", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "silent", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1666_A.field15056_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1666_A.field15057_a && P_1.Count == 1)
		{
			Method15407_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1666_A.field15058_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1666_A.field15059_b && P_1.Count == 2)
		{
			Method15410_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1666_A.field15056_A)
		{
			return true;
		}
		if (method == Type1666_A.field15057_a)
		{
			return true;
		}
		if (method == Type1666_A.field15058_B)
		{
			return true;
		}
		if (method == Type1666_A.field15059_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1667_a.field15063_b)
		{
			field15043_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1667_a.field15070_F)
		{
			field15050_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1667_a.field15071_f)
		{
			field15051_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1667_a.field15072_G)
		{
			field15052_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1667_a.field15073_g)
		{
			field15053_A = VariantUtils.ConvertTo<Type1441_S>(in value);
			return true;
		}
		if (name == Type1667_a.field15074_H)
		{
			field15054_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1667_a.field15075_h)
		{
			field15055_A = VariantUtils.ConvertTo<Type1669_C>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1667_a.field15060_A)
		{
			value = VariantUtils.CreateFrom<string>(Id);
			return true;
		}
		if (name == Type1667_a.field15061_a)
		{
			value = VariantUtils.CreateFrom<float>(PaperHeight);
			return true;
		}
		if (name == Type1667_a.field15062_B)
		{
			value = VariantUtils.CreateFrom<bool>(Closing);
			return true;
		}
		if (name == Type1667_a.field15063_b)
		{
			value = VariantUtils.CreateFrom(in field15043_A);
			return true;
		}
		if (name == Type1667_a.field15064_C)
		{
			value = VariantUtils.CreateFrom(in field15044_a);
			return true;
		}
		if (name == Type1667_a.field15065_c)
		{
			value = VariantUtils.CreateFrom(in field15045_B);
			return true;
		}
		if (name == Type1667_a.field15066_D)
		{
			value = VariantUtils.CreateFrom(in field15046_A);
			return true;
		}
		if (name == Type1667_a.field15067_d)
		{
			value = VariantUtils.CreateFrom(in field15047_A);
			return true;
		}
		if (name == Type1667_a.field15068_E)
		{
			value = VariantUtils.CreateFrom(in field15048_a);
			return true;
		}
		if (name == Type1667_a.field15069_e)
		{
			value = VariantUtils.CreateFrom(in field15049_a);
			return true;
		}
		if (name == Type1667_a.field15070_F)
		{
			value = VariantUtils.CreateFrom(in field15050_B);
			return true;
		}
		if (name == Type1667_a.field15071_f)
		{
			value = VariantUtils.CreateFrom(in field15051_a);
			return true;
		}
		if (name == Type1667_a.field15072_G)
		{
			value = VariantUtils.CreateFrom(in field15052_B);
			return true;
		}
		if (name == Type1667_a.field15073_g)
		{
			value = VariantUtils.CreateFrom(in field15053_A);
			return true;
		}
		if (name == Type1667_a.field15074_H)
		{
			value = VariantUtils.CreateFrom(in field15054_A);
			return true;
		}
		if (name == Type1667_a.field15075_h)
		{
			value = VariantUtils.CreateFrom(in field15055_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1667_a.field15060_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1667_a.field15063_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1667_a.field15061_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1667_a.field15064_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1667_a.field15065_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1667_a.field15066_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1667_a.field15067_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1667_a.field15068_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1667_a.field15069_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1667_a.field15070_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1667_a.field15071_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1667_a.field15072_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1667_a.field15073_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1667_a.field15074_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1667_a.field15075_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1667_a.field15062_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1667_a.field15063_b, Variant.From(in field15043_A));
		P_0.AddProperty(Type1667_a.field15070_F, Variant.From(in field15050_B));
		P_0.AddProperty(Type1667_a.field15071_f, Variant.From(in field15051_a));
		P_0.AddProperty(Type1667_a.field15072_G, Variant.From(in field15052_B));
		P_0.AddProperty(Type1667_a.field15073_g, Variant.From(in field15053_A));
		P_0.AddProperty(Type1667_a.field15074_H, Variant.From(in field15054_A));
		P_0.AddProperty(Type1667_a.field15075_h, Variant.From(in field15055_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1667_a.field15063_b, out var value))
		{
			field15043_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1667_a.field15070_F, out var value2))
		{
			field15050_B = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type1667_a.field15071_f, out var value3))
		{
			field15051_a = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1667_a.field15072_G, out var value4))
		{
			field15052_B = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1667_a.field15073_g, out var value5))
		{
			field15053_A = value5.As<Type1441_S>();
		}
		if (P_0.TryGetProperty(Type1667_a.field15074_H, out var value6))
		{
			field15054_A = value6.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1667_a.field15075_h, out var value7))
		{
			field15055_A = value7.As<Type1669_C>();
		}
	}

	[CompilerGenerated]
	private void Method15419_A()
	{
		field15051_a = true;
	}

	[CompilerGenerated]
	private void Method15420_a()
	{
		field15051_a = false;
	}

	[CompilerGenerated]
	private void Method15421_B()
	{
		Method15410_A(false);
	}

	[CompilerGenerated]
	private void Method15422_b()
	{
		field15042_A?.Invoke();
		QueueFree();
	}
}
