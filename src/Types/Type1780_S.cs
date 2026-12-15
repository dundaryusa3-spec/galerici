using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_D;
using Recovered_c;

namespace Recovered_l;

public class Type1780_S : Type1450_T
{
	public class Type1781_A : Type1451_A
	{
		public static readonly StringName field15506_A = "_Draw";
	}

	public class Type1782_a : Type1452_a
	{
		public static readonly StringName field15507_A = "Gauge";

		public static readonly StringName field15508_a = "DoorGlyph";

		public static readonly StringName field15509_B = "_gauge";
	}

	public class Type1783_B : Type1453_B
	{
	}

	public bool field15504_A;

	private float field15505_A = -1f;

	public float Gauge
	{
		get
		{
			return field15505_A;
		}
		set
		{
			float num = ((value < 0f) ? (-1f) : Mathf.Clamp(value, 0f, 1f));
			if (!(Mathf.Abs(num - field15505_A) < 0.004f))
			{
				field15505_A = num;
				QueueRedraw();
			}
		}
	}

	public override void _Draw()
	{
		base._Draw();
		float num = field14080_A * 0.5f;
		Vector2 vector = new Vector2(base.Size.X * 0.5f, num + 4f);
		float num2 = (field14088_a ? 0.45f : 1f);
		if (field15504_A)
		{
			Type2049_R.Method17871_A(this, new Rect2(vector - new Vector2(num, num) * 0.5f, new Vector2(num, num)), new Color(Type1419_p.field13956_k, num2), new Color(field14085_A, num2));
		}
		if (!(field15505_A < 0f))
		{
			DrawArc(vector, num - 2.5f, 0f, (float)Math.PI * 2f, 56, new Color(Type1419_p.field13953_J, num2), 6.5f, antialiased: true);
			if (field15505_A > 0.005f)
			{
				DrawArc(vector, num - 2.5f, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * field15505_A, 56, new Color(Type1419_p.Method14094_A(field15505_A), num2), 5f, antialiased: true);
			}
			if (!string.IsNullOrEmpty(field14090_a))
			{
				Vector2 vector2 = vector + new Vector2(num * 0.72f, (0f - num) * 0.72f);
				DrawCircle(vector2, 19f, Type1419_p.field13953_J);
				DrawCircle(vector2, 16f, Type1419_p.field13943_E);
				Type1419_p.Method14093_A(this, Type1419_p.FontBold, field14090_a, vector2, 20, Type1419_p.field13939_C);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type1781_A.field15506_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1781_A.field15506_A && P_1.Count == 0)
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
		if (method == Type1781_A.field15506_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1782_a.field15507_A)
		{
			Gauge = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1782_a.field15508_a)
		{
			field15504_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1782_a.field15509_B)
		{
			field15505_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1782_a.field15507_A)
		{
			value = VariantUtils.CreateFrom<float>(Gauge);
			return true;
		}
		if (name == Type1782_a.field15508_a)
		{
			value = VariantUtils.CreateFrom(in field15504_A);
			return true;
		}
		if (name == Type1782_a.field15509_B)
		{
			value = VariantUtils.CreateFrom(in field15505_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1782_a.field15508_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1782_a.field15509_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1782_a.field15507_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1782_a.field15507_A, Variant.From<float>(Gauge));
		P_0.AddProperty(Type1782_a.field15508_a, Variant.From(in field15504_A));
		P_0.AddProperty(Type1782_a.field15509_B, Variant.From(in field15505_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1782_a.field15507_A, out var value))
		{
			Gauge = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1782_a.field15508_a, out var value2))
		{
			field15504_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1782_a.field15509_B, out var value3))
		{
			field15505_A = value3.As<float>();
		}
	}
}
