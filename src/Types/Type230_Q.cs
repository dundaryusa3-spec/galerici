using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type230_Q : Control
{
	public class Type231_A : MethodName
	{
		public static readonly StringName field1973_A = "_Ready";

		public static readonly StringName field1974_a = "_Draw";
	}

	public class Type232_a : PropertyName
	{
		public static readonly StringName field1975_A = "Accent";
	}

	public class Type233_B : SignalName
	{
	}

	public bool field1972_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Color color = (field1972_A ? Type1419_p.field13943_E : new Color("#8A93A3"));
		float num = base.Size.Y * 0.5f;
		float x = 10f;
		float num2 = base.Size.X - 10f;
		DrawLine(new Vector2(x, num), new Vector2(num2 - 12f, num), color, 4f, antialiased: true);
		DrawColoredPolygon(new Vector2[3]
		{
			new Vector2(num2, num),
			new Vector2(num2 - 16f, num - 10f),
			new Vector2(num2 - 16f, num + 10f)
		}, color);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type231_A.field1973_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type231_A.field1974_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type231_A.field1973_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type231_A.field1974_a && P_1.Count == 0)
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
		if (method == Type231_A.field1973_A)
		{
			return true;
		}
		if (method == Type231_A.field1974_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type232_a.field1975_A)
		{
			field1972_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type232_a.field1975_A)
		{
			value = VariantUtils.CreateFrom(in field1972_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type232_a.field1975_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type232_a.field1975_A, Variant.From(in field1972_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type232_a.field1975_A, out var value))
		{
			field1972_A = value.As<bool>();
		}
	}
}
