using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type2136_z : Control
{
	public class Type2137_A : MethodName
	{
		public static readonly StringName field17587_A = "_Ready";

		public static readonly StringName field17588_a = "SetT";

		public static readonly StringName field17589_B = "_Draw";
	}

	public class Type2138_a : PropertyName
	{
		public static readonly StringName field17590_A = "StarSize";

		public static readonly StringName field17591_a = "Color";

		public static readonly StringName field17592_B = "_from";

		public static readonly StringName field17593_b = "_to";

		public static readonly StringName field17594_C = "_ctrl";

		public static readonly StringName field17595_c = "_t";

		public static readonly StringName field17596_D = "_spin";
	}

	public class Type2139_B : SignalName
	{
	}

	public float field17580_A = 40f;

	public Color field17581_A = Type1419_p.field13943_E;

	private Vector2 field17582_A;

	private Vector2 field17583_a;

	private Vector2 field17584_B;

	private float field17585_a;

	private float field17586_B;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Size = new Vector2(field17580_A, field17580_A);
		base.PivotOffset = base.Size / 2f;
	}

	public void Method18253_A(Vector2 P_0, Vector2 P_1, float P_2, float P_3, Action P_4)
	{
		field17582_A = P_0;
		field17583_a = P_1;
		Vector2 vector = (P_0 + P_1) * 0.5f;
		field17584_B = vector + new Vector2(Type841_x.field7594_A.Method10157_A(-140f, 140f), 0f - Type841_x.field7594_A.Method10157_A(160f, 300f));
		field17586_B = Type841_x.field7594_A.Method10157_A(-5f, 5f);
		base.Position = P_0 - base.Size / 2f;
		base.Scale = Vector2.Zero;
		Tween tween = CreateTween();
		tween.TweenInterval(Mathf.Max(0.001f, P_2));
		tween.TweenProperty(this, "scale", new Vector2(1.25f, 1.25f), 0.1599999964237213).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.TweenInterval(0.11999999731779099);
		tween.TweenMethod(Callable.From<float>(Method18254_A), 0f, 1f, P_3).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
		tween.TweenCallback(Callable.From(delegate
		{
			P_4?.Invoke();
			QueueFree();
		}));
	}

	private void Method18254_A(float P_0)
	{
		field17585_a = P_0;
		Vector2 vector = field17582_A.Lerp(field17584_B, P_0);
		Vector2 to = field17584_B.Lerp(field17583_a, P_0);
		base.Position = vector.Lerp(to, P_0) - base.Size / 2f;
		float num = Mathf.Lerp(1.25f, 0.55f, P_0);
		base.Scale = new Vector2(num, num);
		base.Rotation = field17586_B * P_0;
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		DrawColoredPolygon(Type1472_V.Method14351_A(vector + new Vector2(0f, 2f), field17580_A * 0.5f + 3f), new Color(0.08f, 0.08f, 0.1f, 0.85f));
		DrawColoredPolygon(Type1472_V.Method14351_A(vector, field17580_A * 0.5f), field17581_A);
		DrawColoredPolygon(Type1472_V.Method14351_A(vector + new Vector2(-2f, -3f), field17580_A * 0.2f), new Color(1f, 1f, 1f, 0.35f));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2137_A.field17587_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2137_A.field17588_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2137_A.field17589_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2137_A.field17587_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2137_A.field17588_a && P_1.Count == 1)
		{
			Method18254_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2137_A.field17589_B && P_1.Count == 0)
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
		if (method == Type2137_A.field17587_A)
		{
			return true;
		}
		if (method == Type2137_A.field17588_a)
		{
			return true;
		}
		if (method == Type2137_A.field17589_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2138_a.field17590_A)
		{
			field17580_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2138_a.field17591_a)
		{
			field17581_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2138_a.field17592_B)
		{
			field17582_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2138_a.field17593_b)
		{
			field17583_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2138_a.field17594_C)
		{
			field17584_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2138_a.field17595_c)
		{
			field17585_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2138_a.field17596_D)
		{
			field17586_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2138_a.field17590_A)
		{
			value = VariantUtils.CreateFrom(in field17580_A);
			return true;
		}
		if (name == Type2138_a.field17591_a)
		{
			value = VariantUtils.CreateFrom(in field17581_A);
			return true;
		}
		if (name == Type2138_a.field17592_B)
		{
			value = VariantUtils.CreateFrom(in field17582_A);
			return true;
		}
		if (name == Type2138_a.field17593_b)
		{
			value = VariantUtils.CreateFrom(in field17583_a);
			return true;
		}
		if (name == Type2138_a.field17594_C)
		{
			value = VariantUtils.CreateFrom(in field17584_B);
			return true;
		}
		if (name == Type2138_a.field17595_c)
		{
			value = VariantUtils.CreateFrom(in field17585_a);
			return true;
		}
		if (name == Type2138_a.field17596_D)
		{
			value = VariantUtils.CreateFrom(in field17586_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type2138_a.field17590_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2138_a.field17591_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2138_a.field17592_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2138_a.field17593_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2138_a.field17594_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2138_a.field17595_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2138_a.field17596_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2138_a.field17590_A, Variant.From(in field17580_A));
		P_0.AddProperty(Type2138_a.field17591_a, Variant.From(in field17581_A));
		P_0.AddProperty(Type2138_a.field17592_B, Variant.From(in field17582_A));
		P_0.AddProperty(Type2138_a.field17593_b, Variant.From(in field17583_a));
		P_0.AddProperty(Type2138_a.field17594_C, Variant.From(in field17584_B));
		P_0.AddProperty(Type2138_a.field17595_c, Variant.From(in field17585_a));
		P_0.AddProperty(Type2138_a.field17596_D, Variant.From(in field17586_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2138_a.field17590_A, out var value))
		{
			field17580_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type2138_a.field17591_a, out var value2))
		{
			field17581_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type2138_a.field17592_B, out var value3))
		{
			field17582_A = value3.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2138_a.field17593_b, out var value4))
		{
			field17583_a = value4.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2138_a.field17594_C, out var value5))
		{
			field17584_B = value5.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2138_a.field17595_c, out var value6))
		{
			field17585_a = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type2138_a.field17596_D, out var value7))
		{
			field17586_B = value7.As<float>();
		}
	}
}
