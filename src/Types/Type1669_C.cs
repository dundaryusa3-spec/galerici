using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1669_C : Control
{
	public class Type1670_A : MethodName
	{
		public static readonly StringName field15077_A = "_Ready";

		public static readonly StringName field15078_a = "_Draw";
	}

	public class Type1671_a : PropertyName
	{
		public static readonly StringName field15079_A = "Value";

		public static readonly StringName field15080_a = "_value";
	}

	public class Type1672_B : SignalName
	{
	}

	private float field15076_A = 1f;

	public float Value
	{
		get
		{
			return field15076_A;
		}
		set
		{
			field15076_A = value;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(80f, 8f);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(0f, (base.Size.Y - 6f) * 0.5f, base.Size.X, 6f);
		Type1565_X.Method14832_A(this, rect, 3f, new Color(Type1419_p.field13938_b, 0.9f));
		float num = rect.Size.X * Mathf.Clamp(field15076_A, 0f, 1f);
		if (num > 6f)
		{
			Type1565_X.Method14832_A(this, new Rect2(rect.Position, new Vector2(num, 6f)), 3f, Type1419_p.field13941_D);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1670_A.field15077_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1670_A.field15078_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1670_A.field15077_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1670_A.field15078_a && P_1.Count == 0)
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
		if (method == Type1670_A.field15077_A)
		{
			return true;
		}
		if (method == Type1670_A.field15078_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1671_a.field15079_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1671_a.field15080_a)
		{
			field15076_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1671_a.field15079_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type1671_a.field15080_a)
		{
			value = VariantUtils.CreateFrom(in field15076_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1671_a.field15080_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1671_a.field15079_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1671_a.field15079_A, Variant.From<float>(Value));
		P_0.AddProperty(Type1671_a.field15080_a, Variant.From(in field15076_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1671_a.field15079_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1671_a.field15080_a, out var value2))
		{
			field15076_A = value2.As<float>();
		}
	}
}
