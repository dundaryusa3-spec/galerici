using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1518_v : Control
{
	public class Type1519_A : MethodName
	{
		public static readonly StringName field14388_A = "_Ready";

		public static readonly StringName field14389_a = "_Draw";
	}

	public class Type1520_a : PropertyName
	{
		public static readonly StringName field14390_A = "Number";
	}

	public class Type1521_B : SignalName
	{
	}

	public int field14387_A = 1;

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(38f, 38f);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Vector2 vector = new Vector2(19f, 19f);
		DrawCircle(vector + new Vector2(0f, 2f), 17f, Type1419_p.field13944_e, filled: true, -1f, antialiased: true);
		DrawCircle(vector, 17f, Type1419_p.field13943_E, filled: true, -1f, antialiased: true);
		Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, field14387_A.ToString(), vector + new Vector2(0f, -1f), 24, Type1419_p.field13939_C);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1519_A.field14388_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1519_A.field14389_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1519_A.field14388_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1519_A.field14389_a && P_1.Count == 0)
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
		if (method == Type1519_A.field14388_A)
		{
			return true;
		}
		if (method == Type1519_A.field14389_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1520_a.field14390_A)
		{
			field14387_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1520_a.field14390_A)
		{
			value = VariantUtils.CreateFrom(in field14387_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1520_a.field14390_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1520_a.field14390_A, Variant.From(in field14387_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1520_a.field14390_A, out var value))
		{
			field14387_A = value.As<int>();
		}
	}
}
