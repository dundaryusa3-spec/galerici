using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1441_S : PanelContainer
{
	public class Type1442_A : MethodName
	{
		public static readonly StringName field14057_A = "_Ready";

		public static readonly StringName field14058_a = "_Draw";
	}

	public class Type1443_a : PropertyName
	{
		public static readonly StringName field14059_A = "Tape";

		public static readonly StringName field14060_a = "Fold";

		public static readonly StringName field14061_B = "Clip";

		public static readonly StringName field14062_b = "Tilt";

		public static readonly StringName field14063_C = "Pad";

		public static readonly StringName field14064_c = "PaperColor";

		public static readonly StringName field14065_D = "FoldSize";
	}

	public class Type1444_B : SignalName
	{
	}

	public bool field14050_A = true;

	public bool field14051_a = true;

	public bool field14052_B;

	public float field14053_A;

	public int field14054_A = 26;

	public Color field14055_A = Type1419_p.field13935_A;

	public float field14056_a = 34f;

	public override void _Ready()
	{
		StyleBoxEmpty styleBoxEmpty = new StyleBoxEmpty();
		styleBoxEmpty.SetContentMarginAll(field14054_A);
		styleBoxEmpty.ContentMarginTop = field14054_A + (field14050_A ? 10 : 0);
		AddThemeStyleboxOverride("panel", styleBoxEmpty);
		if (Mathf.Abs(field14053_A) > 0.01f)
		{
			base.Resized += delegate
			{
				base.PivotOffset = base.Size / 2f;
			};
			base.RotationDegrees = field14053_A;
		}
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		float num = (field14051_a ? Mathf.Min(field14056_a, Mathf.Min(x, y) * 0.4f) : 0f);
		Vector2[] array = new Vector2[5]
		{
			new Vector2(0f, 0f),
			new Vector2(x, 0f),
			new Vector2(x, y - num),
			new Vector2(x - num, y),
			new Vector2(0f, y)
		};
		for (int num2 = 3; num2 >= 1; num2--)
		{
			Vector2[] array2 = new Vector2[array.Length];
			float num3 = (float)num2 * 3f;
			Vector2 vector = new Vector2(0f, 3f + (float)num2 * 3f);
			for (int i = 0; i < array.Length; i++)
			{
				Vector2 vector2 = array[i] - new Vector2(x / 2f, y / 2f);
				array2[i] = array[i] + vector + new Vector2(Mathf.Sign(vector2.X), Mathf.Sign(vector2.Y)) * num3;
			}
			DrawColoredPolygon(array2, new Color(0f, 0f, 0f, 0.075f));
		}
		DrawColoredPolygon(array, field14055_A);
		DrawRect(new Rect2(0f, 0f, x, Mathf.Min(6f, y)), new Color(1f, 1f, 1f, 0.18f));
		if (num > 0f)
		{
			Vector2[] points = new Vector2[3]
			{
				new Vector2(x, y - num),
				new Vector2(x - num, y),
				new Vector2(x - num, y - num)
			};
			DrawColoredPolygon(points, Type1419_p.field13937_B);
			DrawPolyline(new Vector2[3]
			{
				new Vector2(x, y - num),
				new Vector2(x - num, y - num),
				new Vector2(x - num, y)
			}, Type1419_p.field13938_b, 1.5f, antialiased: true);
		}
		Vector2[] points2 = new Vector2[6]
		{
			array[0],
			array[1],
			array[2],
			array[3],
			array[4],
			array[0]
		};
		DrawPolyline(points2, new Color(Type1419_p.field13938_b, 0.9f), 1.5f, antialiased: true);
		if (field14050_A)
		{
			float num4 = Mathf.Min(150f, x * 0.45f);
			float num5 = 34f;
			DrawSetTransform(new Vector2(x * 0.5f, 2f), Mathf.DegToRad(-2.5f), Vector2.One);
			DrawRect(new Rect2((0f - num4) / 2f, (0f - num5) / 2f, num4, num5), Type1419_p.field13942_d);
			DrawRect(new Rect2((0f - num4) / 2f, (0f - num5) / 2f, 7f, num5), new Color(1f, 1f, 1f, 0.16f));
			DrawRect(new Rect2(num4 / 2f - 7f, (0f - num5) / 2f, 7f, num5), new Color(0f, 0f, 0f, 0.06f));
			DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
		}
		if (field14052_B)
		{
			Color color = new Color("#8E949C");
			float num6 = x - 70f;
			float num7 = -22f;
			DrawArc(new Vector2(num6, num7 + 14f), 14f, (float)Math.PI, (float)Math.PI * 2f, 16, color, 5f, antialiased: true);
			DrawLine(new Vector2(num6 - 14f, num7 + 14f), new Vector2(num6 - 14f, num7 + 70f), color, 5f, antialiased: true);
			DrawLine(new Vector2(num6 + 14f, num7 + 14f), new Vector2(num6 + 14f, num7 + 58f), color, 5f, antialiased: true);
			DrawArc(new Vector2(num6 - 4f, num7 + 70f), 10f, 0f, (float)Math.PI, 14, color, 5f, antialiased: true);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1442_A.field14057_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1442_A.field14058_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1442_A.field14057_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1442_A.field14058_a && P_1.Count == 0)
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
		if (method == Type1442_A.field14057_A)
		{
			return true;
		}
		if (method == Type1442_A.field14058_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1443_a.field14059_A)
		{
			field14050_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1443_a.field14060_a)
		{
			field14051_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1443_a.field14061_B)
		{
			field14052_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1443_a.field14062_b)
		{
			field14053_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1443_a.field14063_C)
		{
			field14054_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1443_a.field14064_c)
		{
			field14055_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1443_a.field14065_D)
		{
			field14056_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1443_a.field14059_A)
		{
			value = VariantUtils.CreateFrom(in field14050_A);
			return true;
		}
		if (name == Type1443_a.field14060_a)
		{
			value = VariantUtils.CreateFrom(in field14051_a);
			return true;
		}
		if (name == Type1443_a.field14061_B)
		{
			value = VariantUtils.CreateFrom(in field14052_B);
			return true;
		}
		if (name == Type1443_a.field14062_b)
		{
			value = VariantUtils.CreateFrom(in field14053_A);
			return true;
		}
		if (name == Type1443_a.field14063_C)
		{
			value = VariantUtils.CreateFrom(in field14054_A);
			return true;
		}
		if (name == Type1443_a.field14064_c)
		{
			value = VariantUtils.CreateFrom(in field14055_A);
			return true;
		}
		if (name == Type1443_a.field14065_D)
		{
			value = VariantUtils.CreateFrom(in field14056_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1443_a.field14059_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1443_a.field14060_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1443_a.field14061_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1443_a.field14062_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1443_a.field14063_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1443_a.field14064_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1443_a.field14065_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1443_a.field14059_A, Variant.From(in field14050_A));
		P_0.AddProperty(Type1443_a.field14060_a, Variant.From(in field14051_a));
		P_0.AddProperty(Type1443_a.field14061_B, Variant.From(in field14052_B));
		P_0.AddProperty(Type1443_a.field14062_b, Variant.From(in field14053_A));
		P_0.AddProperty(Type1443_a.field14063_C, Variant.From(in field14054_A));
		P_0.AddProperty(Type1443_a.field14064_c, Variant.From(in field14055_A));
		P_0.AddProperty(Type1443_a.field14065_D, Variant.From(in field14056_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1443_a.field14059_A, out var value))
		{
			field14050_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1443_a.field14060_a, out var value2))
		{
			field14051_a = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1443_a.field14061_B, out var value3))
		{
			field14052_B = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1443_a.field14062_b, out var value4))
		{
			field14053_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1443_a.field14063_C, out var value5))
		{
			field14054_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1443_a.field14064_c, out var value6))
		{
			field14055_A = value6.As<Color>();
		}
		if (P_0.TryGetProperty(Type1443_a.field14065_D, out var value7))
		{
			field14056_a = value7.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method14205_A()
	{
		base.PivotOffset = base.Size / 2f;
	}
}
