using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1464_u : Control
{
	public class Type1465_A : MethodName
	{
		public static readonly StringName field14162_A = "_Ready";

		public static readonly StringName field14163_a = "_Draw";
	}

	public class Type1466_a : PropertyName
	{
		public static readonly StringName field14164_A = "Value";

		public static readonly StringName field14165_a = "StarSize";

		public static readonly StringName field14166_B = "On";

		public static readonly StringName field14167_b = "Off";

		public static readonly StringName field14168_C = "Count";

		public static readonly StringName field14169_c = "_value";
	}

	public class Type1467_B : SignalName
	{
	}

	public float field14157_A = 34f;

	public Color field14158_A = Type1419_p.field13943_E;

	public Color field14159_a = new Color(0f, 0f, 0f, 0.18f);

	public int field14160_A = 5;

	private float field14161_a;

	public float Value
	{
		get
		{
			return field14161_a;
		}
		set
		{
			field14161_a = Mathf.Clamp(value, 0f, field14160_A);
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(field14157_A * (float)field14160_A + (float)(6 * (field14160_A - 1)), field14157_A);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Draw()
	{
		for (int i = 0; i < field14160_A; i++)
		{
			Vector2 vector = new Vector2(field14157_A * 0.5f + (float)i * (field14157_A + 6f), field14157_A * 0.5f);
			Vector2[] array = Type1472_V.Method14351_A(vector, field14157_A * 0.5f);
			DrawColoredPolygon(array, field14159_a);
			float num = Mathf.Clamp(field14161_a - (float)i, 0f, 1f);
			if (num >= 0.99f)
			{
				DrawColoredPolygon(array, field14158_A);
			}
			else if (num > 0.01f)
			{
				List<Vector2> list = new List<Vector2>();
				Vector2[] array2 = array;
				for (int j = 0; j < array2.Length; j++)
				{
					Vector2 vector2 = array2[j];
					list.Add(new Vector2(Mathf.Min(vector2.X, vector.X), vector2.Y));
				}
				DrawColoredPolygon(list.ToArray(), field14158_A);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1465_A.field14162_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1465_A.field14163_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1465_A.field14162_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1465_A.field14163_a && P_1.Count == 0)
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
		if (method == Type1465_A.field14162_A)
		{
			return true;
		}
		if (method == Type1465_A.field14163_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1466_a.field14164_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1466_a.field14165_a)
		{
			field14157_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1466_a.field14166_B)
		{
			field14158_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1466_a.field14167_b)
		{
			field14159_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1466_a.field14168_C)
		{
			field14160_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1466_a.field14169_c)
		{
			field14161_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1466_a.field14164_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type1466_a.field14165_a)
		{
			value = VariantUtils.CreateFrom(in field14157_A);
			return true;
		}
		if (name == Type1466_a.field14166_B)
		{
			value = VariantUtils.CreateFrom(in field14158_A);
			return true;
		}
		if (name == Type1466_a.field14167_b)
		{
			value = VariantUtils.CreateFrom(in field14159_a);
			return true;
		}
		if (name == Type1466_a.field14168_C)
		{
			value = VariantUtils.CreateFrom(in field14160_A);
			return true;
		}
		if (name == Type1466_a.field14169_c)
		{
			value = VariantUtils.CreateFrom(in field14161_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1466_a.field14165_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1466_a.field14166_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1466_a.field14167_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1466_a.field14168_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1466_a.field14169_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1466_a.field14164_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1466_a.field14164_A, Variant.From<float>(Value));
		P_0.AddProperty(Type1466_a.field14165_a, Variant.From(in field14157_A));
		P_0.AddProperty(Type1466_a.field14166_B, Variant.From(in field14158_A));
		P_0.AddProperty(Type1466_a.field14167_b, Variant.From(in field14159_a));
		P_0.AddProperty(Type1466_a.field14168_C, Variant.From(in field14160_A));
		P_0.AddProperty(Type1466_a.field14169_c, Variant.From(in field14161_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1466_a.field14164_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1466_a.field14165_a, out var value2))
		{
			field14157_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type1466_a.field14166_B, out var value3))
		{
			field14158_A = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type1466_a.field14167_b, out var value4))
		{
			field14159_a = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type1466_a.field14168_C, out var value5))
		{
			field14160_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1466_a.field14169_c, out var value6))
		{
			field14161_a = value6.As<float>();
		}
	}
}
