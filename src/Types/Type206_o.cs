using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type206_o : Control
{
	public class Type207_A : MethodName
	{
		public static readonly StringName field1891_A = "_Ready";

		public static readonly StringName field1892_a = "_Draw";
	}

	public class Type208_a : PropertyName
	{
		public static readonly StringName field1893_A = "Checked";
	}

	public class Type209_B : SignalName
	{
	}

	public bool field1890_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(3f, 5f, base.Size.X - 8f, base.Size.X - 8f);
		DrawRect(rect, new Color(1f, 1f, 1f, 0.35f));
		DrawRect(rect, Type1419_p.field13939_C, filled: false, 2.5f);
		if (field1890_A)
		{
			Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(rect.Position + new Vector2(1f, -5f), rect.Size + new Vector2(6f, 4f)), Type1419_p.field13946_f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type207_A.field1891_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type207_A.field1892_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type207_A.field1891_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type207_A.field1892_a && P_1.Count == 0)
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
		if (method == Type207_A.field1891_A)
		{
			return true;
		}
		if (method == Type207_A.field1892_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type208_a.field1893_A)
		{
			field1890_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type208_a.field1893_A)
		{
			value = VariantUtils.CreateFrom(in field1890_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type208_a.field1893_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type208_a.field1893_A, Variant.From(in field1890_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type208_a.field1893_A, out var value))
		{
			field1890_A = value.As<bool>();
		}
	}
}
