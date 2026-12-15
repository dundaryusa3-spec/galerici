using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1753_f : Control
{
	public class Type1754_A : MethodName
	{
		public static readonly StringName field15370_A = "_Ready";

		public static readonly StringName field15371_a = "_Draw";
	}

	public class Type1755_a : PropertyName
	{
		public static readonly StringName field15372_A = "Level";

		public static readonly StringName field15373_a = "Diameter";

		public static readonly StringName field15374_B = "_level";
	}

	public class Type1756_B : SignalName
	{
	}

	public float field15368_A = 58f;

	private int field15369_A = 1;

	public int Level
	{
		get
		{
			return field15369_A;
		}
		set
		{
			if (field15369_A != value)
			{
				field15369_A = value;
				QueueRedraw();
			}
		}
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field15368_A, field15368_A);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field15368_A * 0.5f;
		DrawCircle(vector + new Vector2(0f, 3f), num, new Color(0f, 0f, 0f, 0.2f));
		Vector2[] array = new Vector2[24];
		for (int i = 0; i < 24; i++)
		{
			float s = (float)Math.PI * 2f * (float)i / 24f;
			array[i] = vector + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * ((i % 2 == 0) ? num : (num * 0.9f));
		}
		DrawColoredPolygon(array, Type1419_p.field13944_e);
		DrawCircle(vector, num * 0.84f, Type1419_p.field13943_E);
		DrawCircle(vector, num * 0.7f, Type1419_p.field13951_I);
		DrawArc(vector, num * 0.6f, 3.2986722f, 5.4977875f, 16, new Color(1f, 1f, 1f, 0.12f), 2.5f, antialiased: true);
		if (field15368_A >= 80f)
		{
			Type1419_p.Method14093_A(this, Type1419_p.FontBold, "LV", vector + new Vector2(0f, (0f - num) * 0.36f), Mathf.RoundToInt(num * 0.3f), Type1419_p.field13943_E);
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, field15369_A.ToString(), vector + new Vector2(0f, num * 0.12f), Mathf.RoundToInt(num * 0.78f), Type1419_p.field13956_k);
		}
		else
		{
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, field15369_A.ToString(), vector + new Vector2(0f, (0f - num) * 0.03f), Mathf.RoundToInt(num * 0.98f), Type1419_p.field13956_k);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1754_A.field15370_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1754_A.field15371_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1754_A.field15370_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1754_A.field15371_a && P_1.Count == 0)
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
		if (method == Type1754_A.field15370_A)
		{
			return true;
		}
		if (method == Type1754_A.field15371_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1755_a.field15372_A)
		{
			Level = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1755_a.field15373_a)
		{
			field15368_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1755_a.field15374_B)
		{
			field15369_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1755_a.field15372_A)
		{
			value = VariantUtils.CreateFrom<int>(Level);
			return true;
		}
		if (name == Type1755_a.field15373_a)
		{
			value = VariantUtils.CreateFrom(in field15368_A);
			return true;
		}
		if (name == Type1755_a.field15374_B)
		{
			value = VariantUtils.CreateFrom(in field15369_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1755_a.field15373_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1755_a.field15374_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1755_a.field15372_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1755_a.field15372_A, Variant.From<int>(Level));
		P_0.AddProperty(Type1755_a.field15373_a, Variant.From(in field15368_A));
		P_0.AddProperty(Type1755_a.field15374_B, Variant.From(in field15369_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1755_a.field15372_A, out var value))
		{
			Level = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1755_a.field15373_a, out var value2))
		{
			field15368_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type1755_a.field15374_B, out var value3))
		{
			field15369_A = value3.As<int>();
		}
	}
}
