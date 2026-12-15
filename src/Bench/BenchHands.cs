using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_b;

namespace Recovered_A;

[ScriptPath("res://src/Bench/BenchHands.cs")]
public class BenchHands : Node3D
{
	public class Type83_A : MethodName
	{
	}

	public class Type84_a : PropertyName
	{
		public static readonly StringName field890_A = "Left";

		public static readonly StringName field891_a = "Right";
	}

	public class Type85_B : SignalName
	{
	}

	[CompilerGenerated]
	private Type86_g field886_A;

	[CompilerGenerated]
	private Type86_g field887_a;

	public static Vector3 field888_A = new Vector3(0.066f, 0f, 0.034f);

	public static Vector3 field889_a = new Vector3(0f, 0f, 0.1f);

	public Type86_g Left
	{
		[CompilerGenerated]
		get
		{
			return field886_A;
		}
		[CompilerGenerated]
		private set
		{
			field886_A = value;
		}
	}

	public Type86_g Right
	{
		[CompilerGenerated]
		get
		{
			return field887_a;
		}
		[CompilerGenerated]
		private set
		{
			field887_a = value;
		}
	}

	internal void Method739_A(BenchScene P_0, Type129_K P_1)
	{
		base.Name = "Hands";
		Left = new Type86_g
		{
			Name = "HandL"
		};
		Right = new Type86_g
		{
			Name = "HandR"
		};
		AddChild(Left, forceReadableName: false, InternalMode.Disabled);
		AddChild(Right, forceReadableName: false, InternalMode.Disabled);
		Vector3 vector = P_1.Method1122_A("hand_l_rest") + field888_A;
		Type1089_C type1089_C = P_0.Ticket?.Device;
		if (type1089_C != null && !type1089_C.IsPhone)
		{
			vector += field889_a;
		}
		Left.Method768_A(P_0, true, vector, -30f);
		Right.Method768_A(P_0, false, P_1.Method1122_A("hand_r_rest"), 38f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type84_a.field890_A)
		{
			Left = VariantUtils.ConvertTo<Type86_g>(in value);
			return true;
		}
		if (name == Type84_a.field891_a)
		{
			Right = VariantUtils.ConvertTo<Type86_g>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type86_g from;
		if (name == Type84_a.field890_A)
		{
			from = Left;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type84_a.field891_a)
		{
			from = Right;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type84_a.field890_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type84_a.field891_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type84_a.field890_A, Variant.From<Type86_g>(Left));
		P_0.AddProperty(Type84_a.field891_a, Variant.From<Type86_g>(Right));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type84_a.field890_A, out var value))
		{
			Left = value.As<Type86_g>();
		}
		if (P_0.TryGetProperty(Type84_a.field891_a, out var value2))
		{
			Right = value2.As<Type86_g>();
		}
	}
}
