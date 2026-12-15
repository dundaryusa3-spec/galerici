using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_a;

public class Type498_G : Control
{
	public class Type499_A : MethodName
	{
		public static readonly StringName field4405_A = "_Ready";

		public static readonly StringName field4406_a = "_Process";

		public static readonly StringName field4407_B = "_Draw";
	}

	public class Type500_a : PropertyName
	{
		public static readonly StringName field4408_A = "Direction";

		public static readonly StringName field4409_a = "_time";
	}

	public class Type501_B : SignalName
	{
	}

	public Type493_f.Arrow field4403_A;

	private float field4404_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double P_0)
	{
		if (IsVisibleInTree())
		{
			field4404_A += (float)P_0;
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Vector2 vector = field4403_A switch
		{
			Type493_f.Arrow.Down => Vector2.Down, 
			Type493_f.Arrow.Up => Vector2.Up, 
			Type493_f.Arrow.Left => Vector2.Left, 
			_ => Vector2.Right, 
		};
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		Vector2 vector3 = base.Size / 2f + vector * (Mathf.Sin(field4404_A * 6.5f) * 4f);
		Color field13943_E = Type1419_p.field13943_E;
		DrawLine(vector3 - vector * 12f, vector3 + vector * 3f, field13943_E, 5f, antialiased: true);
		DrawColoredPolygon(new Vector2[3]
		{
			vector3 + vector * 14f,
			vector3 + vector * 1f - vector2 * 11f,
			vector3 + vector * 1f + vector2 * 11f
		}, field13943_E);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type499_A.field4405_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type499_A.field4406_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type499_A.field4407_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type499_A.field4405_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type499_A.field4406_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type499_A.field4407_B && P_1.Count == 0)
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
		if (method == Type499_A.field4405_A)
		{
			return true;
		}
		if (method == Type499_A.field4406_a)
		{
			return true;
		}
		if (method == Type499_A.field4407_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type500_a.field4408_A)
		{
			field4403_A = VariantUtils.ConvertTo<Type493_f.Arrow>(in value);
			return true;
		}
		if (name == Type500_a.field4409_a)
		{
			field4404_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type500_a.field4408_A)
		{
			value = VariantUtils.CreateFrom(in field4403_A);
			return true;
		}
		if (name == Type500_a.field4409_a)
		{
			value = VariantUtils.CreateFrom(in field4404_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type500_a.field4408_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type500_a.field4409_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type500_a.field4408_A, Variant.From(in field4403_A));
		P_0.AddProperty(Type500_a.field4409_a, Variant.From(in field4404_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type500_a.field4408_A, out var value))
		{
			field4403_A = value.As<Type493_f.Arrow>();
		}
		if (P_0.TryGetProperty(Type500_a.field4409_a, out var value2))
		{
			field4404_A = value2.As<float>();
		}
	}
}
