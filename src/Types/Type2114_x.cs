using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type2114_x : Control
{
	public class Type2115_A : MethodName
	{
		public static readonly StringName field17505_A = "_Ready";

		public static readonly StringName field17506_a = "_Draw";
	}

	public class Type2116_a : PropertyName
	{
		public static readonly StringName field17507_A = "Color";

		public static readonly StringName field17508_a = "Dash";
	}

	public class Type2117_B : SignalName
	{
	}

	public Color field17503_A = new Color(Type1419_p.field13939_C, 0.35f);

	public float field17504_A = 9f;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		float y = Mathf.Round(base.Size.Y * 0.5f);
		for (float num = 0f; num < base.Size.X; num += field17504_A * 1.8f)
		{
			DrawLine(new Vector2(num, y), new Vector2(Mathf.Min(base.Size.X, num + field17504_A), y), field17503_A, 2f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type2115_A.field17505_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2115_A.field17506_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2115_A.field17505_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2115_A.field17506_a && P_1.Count == 0)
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
		if (method == Type2115_A.field17505_A)
		{
			return true;
		}
		if (method == Type2115_A.field17506_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2116_a.field17507_A)
		{
			field17503_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2116_a.field17508_a)
		{
			field17504_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2116_a.field17507_A)
		{
			value = VariantUtils.CreateFrom(in field17503_A);
			return true;
		}
		if (name == Type2116_a.field17508_a)
		{
			value = VariantUtils.CreateFrom(in field17504_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Color, Type2116_a.field17507_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2116_a.field17508_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2116_a.field17507_A, Variant.From(in field17503_A));
		P_0.AddProperty(Type2116_a.field17508_a, Variant.From(in field17504_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2116_a.field17507_A, out var value))
		{
			field17503_A = value.As<Color>();
		}
		if (P_0.TryGetProperty(Type2116_a.field17508_a, out var value2))
		{
			field17504_A = value2.As<float>();
		}
	}
}
