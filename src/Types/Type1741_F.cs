using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1741_F : Control
{
	public class Type1742_A : MethodName
	{
		public static readonly StringName field15324_A = "_Ready";

		public static readonly StringName field15325_a = "_Draw";
	}

	public class Type1743_a : PropertyName
	{
		public static readonly StringName field15326_A = "Value";

		public static readonly StringName field15327_a = "_value";
	}

	public class Type1744_B : SignalName
	{
	}

	private float field15323_A;

	public float Value
	{
		get
		{
			return field15323_A;
		}
		set
		{
			if (!(Mathf.Abs(value - field15323_A) < 0.0008f))
			{
				field15323_A = value;
				QueueRedraw();
			}
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		float num = Mathf.Min(base.Size.Y, 14f);
		Rect2 rect = new Rect2(0f, (base.Size.Y - num) * 0.5f, base.Size.X, num);
		float num2 = Mathf.Clamp(field15323_A, 0f, 1f);
		Color color = ((field15323_A >= 1f) ? Type1419_p.field13947_G : ((field15323_A >= 8f / 9f) ? Type1419_p.field13950_h : Type1419_p.field13943_E));
		Type2071_t.Method17960_A(this, rect, num2, color, new Color(0f, 0f, 0f, 0.16f));
		for (int i = 1; i < 9; i++)
		{
			float x = Mathf.Round(rect.Position.X + rect.Size.X * (float)i / 9f);
			DrawLine(new Vector2(x, rect.Position.Y + 3f), new Vector2(x, rect.End.Y - 3f), new Color(Type1419_p.field13939_C, 0.22f), 1.5f);
		}
		float x2 = Mathf.Clamp(rect.Position.X + rect.Size.X * num2, rect.Position.X + num * 0.5f, rect.End.X - num * 0.5f);
		Vector2 position = new Vector2(x2, rect.GetCenter().Y);
		DrawCircle(position, num * 0.5f + 3f, Type1419_p.field13939_C);
		DrawCircle(position, num * 0.5f, Type1419_p.field13936_a);
		DrawCircle(position, num * 0.24f, color);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1742_A.field15324_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1742_A.field15325_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1742_A.field15324_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1742_A.field15325_a && P_1.Count == 0)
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
		if (method == Type1742_A.field15324_A)
		{
			return true;
		}
		if (method == Type1742_A.field15325_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1743_a.field15326_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1743_a.field15327_a)
		{
			field15323_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1743_a.field15326_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type1743_a.field15327_a)
		{
			value = VariantUtils.CreateFrom(in field15323_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1743_a.field15327_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1743_a.field15326_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1743_a.field15326_A, Variant.From<float>(Value));
		P_0.AddProperty(Type1743_a.field15327_a, Variant.From(in field15323_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1743_a.field15326_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1743_a.field15327_a, out var value2))
		{
			field15323_A = value2.As<float>();
		}
	}
}
