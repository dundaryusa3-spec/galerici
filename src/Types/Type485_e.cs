using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_c;

namespace Recovered_a;

public class Type485_e : Control
{
	public class Type486_A : MethodName
	{
		public static readonly StringName field4355_A = "_Ready";

		public static readonly StringName field4356_a = "_Process";

		public static readonly StringName field4357_B = "_Draw";
	}

	public class Type487_a : PropertyName
	{
		public static readonly StringName field4358_A = "Strain";

		public static readonly StringName field4359_a = "Gauge";

		public static readonly StringName field4360_B = "BoostFrom";

		public static readonly StringName field4361_b = "BoostTo";

		public static readonly StringName field4362_C = "_strain";

		public static readonly StringName field4363_c = "_time";
	}

	public class Type488_B : SignalName
	{
	}

	public Type238_R field4350_A;

	public float field4351_A;

	public float field4352_a;

	private float field4353_B;

	private float field4354_b;

	public float Strain
	{
		get
		{
			return field4353_B;
		}
		set
		{
			if (!Mathf.IsEqualApprox(field4353_B, value))
			{
				field4353_B = value;
				QueueRedraw();
			}
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double P_0)
	{
		if (!(field4353_B <= 0.001f))
		{
			field4354_b += (float)P_0;
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		Rect2 rect2 = rect.Grow(-12f);
		float num = field4350_A?.field1990_A ?? 46f;
		float num2 = rect2.End.Y - rect2.Size.Y * field4352_a;
		float num3 = rect2.End.Y - rect2.Size.Y * field4351_A;
		if (num3 > num2 + 4f)
		{
			DrawRect(new Rect2(rect2.Position.X, num2, num, num3 - num2), new Color(1f, 1f, 1f, 0.17f));
			float num4 = rect2.Position.X + num * 0.5f;
			for (int i = 0; i < 2; i++)
			{
				float num5 = num2 + (num3 - num2) * (0.34f + 0.3f * (float)i);
				Vector2[] points = new Vector2[3]
				{
					new Vector2(num4 - 9f, num5 + 5f),
					new Vector2(num4, num5 - 5f),
					new Vector2(num4 + 9f, num5 + 5f)
				};
				DrawPolyline(points, new Color(1f, 1f, 1f, 0.75f), 3.5f, antialiased: true);
			}
		}
		if (field4353_B > 0.001f)
		{
			float num6 = Mathf.Clamp(field4353_B, 0f, 1f) * (0.6f + 0.4f * Mathf.Sin(field4354_b * 20f));
			StyleBoxFlat styleBox = Type1419_p.Method14062_A(new Color(Type1419_p.field13947_G, 0.1f * num6), 16, 7, new Color(Type1419_p.field13947_G.Lightened(0.15f), num6));
			DrawStyleBox(styleBox, rect);
			Rect2 rect3 = new Rect2(rect2.Position.X, 3f, rect2.Size.X, 5f);
			DrawRect(new Rect2(rect3.Position, new Vector2(rect3.Size.X * Mathf.Clamp(field4353_B, 0f, 1f), rect3.Size.Y)), new Color(1f, 0.93f, 0.85f, 0.95f));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type486_A.field4355_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type486_A.field4356_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type486_A.field4357_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type486_A.field4355_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type486_A.field4356_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type486_A.field4357_B && P_1.Count == 0)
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
		if (method == Type486_A.field4355_A)
		{
			return true;
		}
		if (method == Type486_A.field4356_a)
		{
			return true;
		}
		if (method == Type486_A.field4357_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type487_a.field4358_A)
		{
			Strain = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type487_a.field4359_a)
		{
			field4350_A = VariantUtils.ConvertTo<Type238_R>(in value);
			return true;
		}
		if (name == Type487_a.field4360_B)
		{
			field4351_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type487_a.field4361_b)
		{
			field4352_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type487_a.field4362_C)
		{
			field4353_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type487_a.field4363_c)
		{
			field4354_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type487_a.field4358_A)
		{
			value = VariantUtils.CreateFrom<float>(Strain);
			return true;
		}
		if (name == Type487_a.field4359_a)
		{
			value = VariantUtils.CreateFrom(in field4350_A);
			return true;
		}
		if (name == Type487_a.field4360_B)
		{
			value = VariantUtils.CreateFrom(in field4351_A);
			return true;
		}
		if (name == Type487_a.field4361_b)
		{
			value = VariantUtils.CreateFrom(in field4352_a);
			return true;
		}
		if (name == Type487_a.field4362_C)
		{
			value = VariantUtils.CreateFrom(in field4353_B);
			return true;
		}
		if (name == Type487_a.field4363_c)
		{
			value = VariantUtils.CreateFrom(in field4354_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type487_a.field4359_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type487_a.field4360_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type487_a.field4361_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type487_a.field4358_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type487_a.field4362_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type487_a.field4363_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type487_a.field4358_A, Variant.From<float>(Strain));
		P_0.AddProperty(Type487_a.field4359_a, Variant.From(in field4350_A));
		P_0.AddProperty(Type487_a.field4360_B, Variant.From(in field4351_A));
		P_0.AddProperty(Type487_a.field4361_b, Variant.From(in field4352_a));
		P_0.AddProperty(Type487_a.field4362_C, Variant.From(in field4353_B));
		P_0.AddProperty(Type487_a.field4363_c, Variant.From(in field4354_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type487_a.field4358_A, out var value))
		{
			Strain = value.As<float>();
		}
		if (P_0.TryGetProperty(Type487_a.field4359_a, out var value2))
		{
			field4350_A = value2.As<Type238_R>();
		}
		if (P_0.TryGetProperty(Type487_a.field4360_B, out var value3))
		{
			field4351_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type487_a.field4361_b, out var value4))
		{
			field4352_a = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type487_a.field4362_C, out var value5))
		{
			field4353_B = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type487_a.field4363_c, out var value6))
		{
			field4354_b = value6.As<float>();
		}
	}
}
