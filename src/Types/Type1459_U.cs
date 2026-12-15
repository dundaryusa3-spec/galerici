using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1459_U : Control
{
	public struct Type1460_A
	{
		public float field14143_A;

		public float field14144_a;

		public Color field14145_A;

		public Type1460_A(float P_0, float P_1, Color P_2)
		{
			field14143_A = P_0;
			field14144_a = P_1;
			field14145_A = P_2;
		}
	}

	public class Type1461_a : MethodName
	{
		public static readonly StringName field14146_A = "_Ready";

		public static readonly StringName field14147_a = "_Draw";

		public static readonly StringName field14148_B = "Slice";
	}

	public class Type1462_B : PropertyName
	{
		public static readonly StringName field14149_A = "Value";

		public static readonly StringName field14150_a = "Vertical";

		public static readonly StringName field14151_B = "ShowFill";

		public static readonly StringName field14152_b = "FillColor";

		public static readonly StringName field14153_C = "Back";

		public static readonly StringName field14154_c = "ShowNeedle";

		public static readonly StringName field14155_D = "Radius";

		public static readonly StringName field14156_d = "_value";
	}

	public class Type1463_b : SignalName
	{
	}

	public List<Type1460_A> field14135_A = new List<Type1460_A>();

	public bool field14136_A;

	public bool field14137_a;

	public Color field14138_A = Type1419_p.field13945_F;

	public Color field14139_a = Type1419_p.field13953_J;

	public bool field14140_B = true;

	public float field14141_A = 8f;

	private float field14142_a;

	public float Value
	{
		get
		{
			return field14142_a;
		}
		set
		{
			field14142_a = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (base.CustomMinimumSize == Vector2.Zero)
		{
			base.CustomMinimumSize = (field14136_A ? new Vector2(46f, 300f) : new Vector2(300f, 26f));
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		StyleBoxFlat styleBox = Type1419_p.Method14062_A(field14139_a, (int)field14141_A);
		DrawStyleBox(styleBox, rect);
		Rect2 rect2 = rect.Grow(-4f);
		foreach (Type1460_A item in field14135_A)
		{
			DrawRect(Method14288_A(rect2, item.field14143_A, item.field14144_a), item.field14145_A);
		}
		if (field14137_a)
		{
			DrawRect(Method14288_A(rect2, 0f, field14142_a), field14138_A);
		}
		if (field14140_B)
		{
			if (field14136_A)
			{
				float num = rect2.End.Y - rect2.Size.Y * field14142_a;
				DrawLine(new Vector2(-4f, num), new Vector2(base.Size.X + 4f, num), Type1419_p.field13953_J, 8f);
				DrawLine(new Vector2(-4f, num), new Vector2(base.Size.X + 4f, num), Type1419_p.field13956_k, 4f);
				Vector2[] points = new Vector2[3]
				{
					new Vector2(base.Size.X + 6f, num),
					new Vector2(base.Size.X + 26f, num - 12f),
					new Vector2(base.Size.X + 26f, num + 12f)
				};
				DrawColoredPolygon(points, Type1419_p.field13943_E);
			}
			else
			{
				float num2 = rect2.Position.X + rect2.Size.X * field14142_a;
				DrawLine(new Vector2(num2, -4f), new Vector2(num2, base.Size.Y + 4f), Type1419_p.field13953_J, 8f);
				DrawLine(new Vector2(num2, -4f), new Vector2(num2, base.Size.Y + 4f), Type1419_p.field13956_k, 4f);
				Vector2[] points2 = new Vector2[3]
				{
					new Vector2(num2, -6f),
					new Vector2(num2 - 11f, -24f),
					new Vector2(num2 + 11f, -24f)
				};
				DrawColoredPolygon(points2, Type1419_p.field13943_E);
			}
		}
	}

	private Rect2 Method14288_A(Rect2 P_0, float P_1, float P_2)
	{
		P_1 = Mathf.Clamp(P_1, 0f, 1f);
		P_2 = Mathf.Clamp(P_2, 0f, 1f);
		if (field14136_A)
		{
			float num = P_0.End.Y - P_0.Size.Y * P_2;
			float num2 = P_0.End.Y - P_0.Size.Y * P_1;
			return new Rect2(P_0.Position.X, num, P_0.Size.X, num2 - num);
		}
		return new Rect2(P_0.Position.X + P_0.Size.X * P_1, P_0.Position.Y, P_0.Size.X * (P_2 - P_1), P_0.Size.Y);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1461_a.field14146_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1461_a.field14147_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1461_a.field14148_B, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1461_a.field14146_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1461_a.field14147_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1461_a.field14148_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method14288_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1461_a.field14146_A)
		{
			return true;
		}
		if (method == Type1461_a.field14147_a)
		{
			return true;
		}
		if (method == Type1461_a.field14148_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1462_B.field14149_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1462_B.field14150_a)
		{
			field14136_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1462_B.field14151_B)
		{
			field14137_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1462_B.field14152_b)
		{
			field14138_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1462_B.field14153_C)
		{
			field14139_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1462_B.field14154_c)
		{
			field14140_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1462_B.field14155_D)
		{
			field14141_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1462_B.field14156_d)
		{
			field14142_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1462_B.field14149_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type1462_B.field14150_a)
		{
			value = VariantUtils.CreateFrom(in field14136_A);
			return true;
		}
		if (name == Type1462_B.field14151_B)
		{
			value = VariantUtils.CreateFrom(in field14137_a);
			return true;
		}
		if (name == Type1462_B.field14152_b)
		{
			value = VariantUtils.CreateFrom(in field14138_A);
			return true;
		}
		if (name == Type1462_B.field14153_C)
		{
			value = VariantUtils.CreateFrom(in field14139_a);
			return true;
		}
		if (name == Type1462_B.field14154_c)
		{
			value = VariantUtils.CreateFrom(in field14140_B);
			return true;
		}
		if (name == Type1462_B.field14155_D)
		{
			value = VariantUtils.CreateFrom(in field14141_A);
			return true;
		}
		if (name == Type1462_B.field14156_d)
		{
			value = VariantUtils.CreateFrom(in field14142_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1462_B.field14150_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1462_B.field14151_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1462_B.field14152_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1462_B.field14153_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1462_B.field14154_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1462_B.field14155_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1462_B.field14156_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1462_B.field14149_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1462_B.field14149_A, Variant.From<float>(Value));
		P_0.AddProperty(Type1462_B.field14150_a, Variant.From(in field14136_A));
		P_0.AddProperty(Type1462_B.field14151_B, Variant.From(in field14137_a));
		P_0.AddProperty(Type1462_B.field14152_b, Variant.From(in field14138_A));
		P_0.AddProperty(Type1462_B.field14153_C, Variant.From(in field14139_a));
		P_0.AddProperty(Type1462_B.field14154_c, Variant.From(in field14140_B));
		P_0.AddProperty(Type1462_B.field14155_D, Variant.From(in field14141_A));
		P_0.AddProperty(Type1462_B.field14156_d, Variant.From(in field14142_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1462_B.field14149_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14150_a, out var value2))
		{
			field14136_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14151_B, out var value3))
		{
			field14137_a = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14152_b, out var value4))
		{
			field14138_A = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14153_C, out var value5))
		{
			field14139_a = value5.As<Color>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14154_c, out var value6))
		{
			field14140_B = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14155_D, out var value7))
		{
			field14141_A = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type1462_B.field14156_d, out var value8))
		{
			field14142_a = value8.As<float>();
		}
	}
}
