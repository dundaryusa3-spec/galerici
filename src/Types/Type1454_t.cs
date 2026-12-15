using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1454_t : Control
{
	public enum State
	{
		Idle,
		Active,
		Hit,
		Miss
	}

	public class Type1456_a : MethodName
	{
		public static readonly StringName field14126_A = "_Ready";

		public static readonly StringName field14127_a = "_Draw";

		public static readonly StringName field14128_B = "Hex";

		public static readonly StringName field14129_b = "Close";
	}

	public class Type1457_B : PropertyName
	{
		public static readonly StringName field14130_A = "Status";

		public static readonly StringName field14131_a = "Letter";

		public static readonly StringName field14132_B = "Diameter";

		public static readonly StringName field14133_b = "Blank";

		public static readonly StringName field14134_C = "_state";
	}

	public class Type1458_b : SignalName
	{
	}

	public string field14117_A = "W";

	public float field14118_A = 96f;

	public bool field14119_A;

	private State field14120_A;

	public State Status
	{
		get
		{
			return field14120_A;
		}
		set
		{
			if (field14120_A != value)
			{
				field14120_A = value;
				QueueRedraw();
				if ((uint)(value - 1) <= 1u)
				{
					Type1419_p.Method14089_A(this, (value == State.Hit) ? 1.25f : 1.12f);
				}
				if (value == State.Miss)
				{
					Type1419_p.Method14090_a(this, 6f, 0.25f);
				}
			}
		}
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field14118_A, field14118_A);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field14118_A * 0.5f;
		Color color = field14120_A switch
		{
			State.Active => Type1419_p.field13943_E, 
			State.Hit => Type1419_p.field13945_F, 
			State.Miss => Type1419_p.field13947_G, 
			_ => new Color("#3B4759"), 
		};
		Color color2 = ((field14120_A == State.Idle) ? new Color("#232B38") : color.Darkened(0.35f));
		Color color3 = ((field14120_A == State.Active) ? Type1419_p.field13939_C : Type1419_p.field13956_k);
		DrawColoredPolygon(Method14267_A(vector + new Vector2(0f, 5f), num), new Color(0f, 0f, 0f, 0.3f));
		DrawColoredPolygon(Method14267_A(vector, num), color2);
		DrawColoredPolygon(Method14267_A(vector + new Vector2(0f, -2f), num - 7f), color);
		DrawPolyline(Method14268_A(Method14267_A(vector + new Vector2(0f, -2f), num - 12f)), new Color(1f, 1f, 1f, 0.14f), 2f, antialiased: true);
		if (!field14119_A)
		{
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, field14117_A, vector + new Vector2(0f, -2f), (int)(num * 1.05f), color3);
		}
	}

	private static Vector2[] Method14267_A(Vector2 P_0, float P_1)
	{
		Vector2[] array = new Vector2[8];
		for (int i = 0; i < 8; i++)
		{
			float s = (float)Math.PI * 2f * ((float)i + 0.5f) / 8f;
			array[i] = P_0 + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * P_1;
		}
		return array;
	}

	private static Vector2[] Method14268_A(Vector2[] P_0)
	{
		Vector2[] array = new Vector2[P_0.Length + 1];
		P_0.CopyTo(array, 0);
		array[^1] = P_0[0];
		return array;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1456_a.field14126_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1456_a.field14127_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1456_a.field14128_B, new PropertyInfo(Variant.Type.PackedVector2Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1456_a.field14129_b, new PropertyInfo(Variant.Type.PackedVector2Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.PackedVector2Array, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1456_a.field14126_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1456_a.field14127_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1456_a.field14128_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14267_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1456_a.field14129_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14268_A(VariantUtils.ConvertTo<Vector2[]>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14271_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1456_a.field14128_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14267_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1456_a.field14129_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method14268_A(VariantUtils.ConvertTo<Vector2[]>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1456_a.field14126_A)
		{
			return true;
		}
		if (method == Type1456_a.field14127_a)
		{
			return true;
		}
		if (method == Type1456_a.field14128_B)
		{
			return true;
		}
		if (method == Type1456_a.field14129_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1457_B.field14130_A)
		{
			Status = VariantUtils.ConvertTo<State>(in value);
			return true;
		}
		if (name == Type1457_B.field14131_a)
		{
			field14117_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1457_B.field14132_B)
		{
			field14118_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1457_B.field14133_b)
		{
			field14119_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1457_B.field14134_C)
		{
			field14120_A = VariantUtils.ConvertTo<State>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1457_B.field14130_A)
		{
			value = VariantUtils.CreateFrom<State>(Status);
			return true;
		}
		if (name == Type1457_B.field14131_a)
		{
			value = VariantUtils.CreateFrom(in field14117_A);
			return true;
		}
		if (name == Type1457_B.field14132_B)
		{
			value = VariantUtils.CreateFrom(in field14118_A);
			return true;
		}
		if (name == Type1457_B.field14133_b)
		{
			value = VariantUtils.CreateFrom(in field14119_A);
			return true;
		}
		if (name == Type1457_B.field14134_C)
		{
			value = VariantUtils.CreateFrom(in field14120_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1457_B.field14131_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1457_B.field14132_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1457_B.field14133_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1457_B.field14134_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1457_B.field14130_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1457_B.field14130_A, Variant.From<State>(Status));
		P_0.AddProperty(Type1457_B.field14131_a, Variant.From(in field14117_A));
		P_0.AddProperty(Type1457_B.field14132_B, Variant.From(in field14118_A));
		P_0.AddProperty(Type1457_B.field14133_b, Variant.From(in field14119_A));
		P_0.AddProperty(Type1457_B.field14134_C, Variant.From(in field14120_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1457_B.field14130_A, out var value))
		{
			Status = value.As<State>();
		}
		if (P_0.TryGetProperty(Type1457_B.field14131_a, out var value2))
		{
			field14117_A = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1457_B.field14132_B, out var value3))
		{
			field14118_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type1457_B.field14133_b, out var value4))
		{
			field14119_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1457_B.field14134_C, out var value5))
		{
			field14120_A = value5.As<State>();
		}
	}
}
