using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_a;

public class Type489_F : Control
{
	public class Type490_A : MethodName
	{
		public static readonly StringName field4373_A = "_Ready";

		public static readonly StringName field4374_a = "CentreOf";

		public static readonly StringName field4375_B = "Burst";

		public static readonly StringName field4376_b = "_Process";

		public static readonly StringName field4377_C = "_Draw";
	}

	public class Type491_a : PropertyName
	{
		public static readonly StringName field4378_A = "Target";

		public static readonly StringName field4379_a = "Closing";

		public static readonly StringName field4380_B = "Late";

		public static readonly StringName field4381_b = "KeySize";

		public static readonly StringName field4382_C = "PerfectFraction";

		public static readonly StringName field4383_c = "_burst";

		public static readonly StringName field4384_D = "_burstR";

		public static readonly StringName field4385_d = "_burstAt";

		public static readonly StringName field4386_E = "_burstPerfect";
	}

	public class Type492_B : SignalName
	{
	}

	public Control field4364_A;

	public float field4365_A = 1f;

	public float field4366_a;

	public float field4367_B = 96f;

	public float field4368_b = 0.2f;

	private float field4369_C;

	private float field4370_c;

	private Vector2 field4371_A;

	private bool field4372_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	private Vector2 Method3660_A(Control P_0)
	{
		return P_0.GlobalPosition + P_0.Size * 0.5f - base.GlobalPosition;
	}

	public void Method3661_A(bool P_0)
	{
		if (field4364_A != null && GodotObject.IsInstanceValid(field4364_A))
		{
			field4371_A = Method3660_A(field4364_A);
			field4369_C = 1f;
			field4372_A = P_0;
		}
	}

	public override void _Process(double P_0)
	{
		if (field4369_C > 0f)
		{
			field4369_C = Mathf.Max(0f, field4369_C - (float)P_0 * 4.2f);
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		float num = field4367_B * 0.5f + 4f;
		if (field4369_C > 0f)
		{
			float num2 = 1f - field4369_C;
			Color c = (field4372_A ? Type1419_p.field13945_F.Lightened(0.25f) : Type1419_p.field13956_k);
			DrawArc(field4371_A, num + 34f * num2, 0f, (float)Math.PI * 2f, 48, new Color(c, field4369_C * 0.9f), 6f * field4369_C + 1.5f, antialiased: true);
		}
		if (field4364_A != null && GodotObject.IsInstanceValid(field4364_A))
		{
			Vector2 center = Method3660_A(field4364_A);
			bool flag = field4365_A <= field4368_b;
			Color c2 = ((field4366_a > 0.35f) ? Type1419_p.field13947_G.Lightened(0.2f) : (flag ? Type1419_p.field13945_F.Lightened(0.3f) : Type1419_p.field13956_k));
			float radius = num + field4367_B * 0.32f * Mathf.Clamp(field4365_A, 0f, 1f);
			float num3 = Mathf.Clamp(1.15f - field4365_A * 0.8f, 0f, 1f) * (1f - 0.6f * field4366_a);
			DrawArc(center, num, 0f, (float)Math.PI * 2f, 48, new Color(Type1419_p.field13943_E, 0.95f), 3f, antialiased: true);
			DrawArc(center, radius, 0f, (float)Math.PI * 2f, 64, new Color(0.07f, 0.08f, 0.11f, 0.6f * num3), 9f, antialiased: true);
			DrawArc(center, radius, 0f, (float)Math.PI * 2f, 64, new Color(c2, num3), 5f, antialiased: true);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type490_A.field4373_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type490_A.field4374_a, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type490_A.field4375_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "perfect", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type490_A.field4376_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type490_A.field4377_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type490_A.field4373_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type490_A.field4374_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3660_A(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		if (method == Type490_A.field4375_B && P_1.Count == 1)
		{
			Method3661_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type490_A.field4376_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type490_A.field4377_C && P_1.Count == 0)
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
		if (method == Type490_A.field4373_A)
		{
			return true;
		}
		if (method == Type490_A.field4374_a)
		{
			return true;
		}
		if (method == Type490_A.field4375_B)
		{
			return true;
		}
		if (method == Type490_A.field4376_b)
		{
			return true;
		}
		if (method == Type490_A.field4377_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type491_a.field4378_A)
		{
			field4364_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type491_a.field4379_a)
		{
			field4365_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type491_a.field4380_B)
		{
			field4366_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type491_a.field4381_b)
		{
			field4367_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type491_a.field4382_C)
		{
			field4368_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type491_a.field4383_c)
		{
			field4369_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type491_a.field4384_D)
		{
			field4370_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type491_a.field4385_d)
		{
			field4371_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type491_a.field4386_E)
		{
			field4372_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type491_a.field4378_A)
		{
			value = VariantUtils.CreateFrom(in field4364_A);
			return true;
		}
		if (name == Type491_a.field4379_a)
		{
			value = VariantUtils.CreateFrom(in field4365_A);
			return true;
		}
		if (name == Type491_a.field4380_B)
		{
			value = VariantUtils.CreateFrom(in field4366_a);
			return true;
		}
		if (name == Type491_a.field4381_b)
		{
			value = VariantUtils.CreateFrom(in field4367_B);
			return true;
		}
		if (name == Type491_a.field4382_C)
		{
			value = VariantUtils.CreateFrom(in field4368_b);
			return true;
		}
		if (name == Type491_a.field4383_c)
		{
			value = VariantUtils.CreateFrom(in field4369_C);
			return true;
		}
		if (name == Type491_a.field4384_D)
		{
			value = VariantUtils.CreateFrom(in field4370_c);
			return true;
		}
		if (name == Type491_a.field4385_d)
		{
			value = VariantUtils.CreateFrom(in field4371_A);
			return true;
		}
		if (name == Type491_a.field4386_E)
		{
			value = VariantUtils.CreateFrom(in field4372_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type491_a.field4378_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type491_a.field4379_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type491_a.field4380_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type491_a.field4381_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type491_a.field4382_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type491_a.field4383_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type491_a.field4384_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type491_a.field4385_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type491_a.field4386_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type491_a.field4378_A, Variant.From(in field4364_A));
		P_0.AddProperty(Type491_a.field4379_a, Variant.From(in field4365_A));
		P_0.AddProperty(Type491_a.field4380_B, Variant.From(in field4366_a));
		P_0.AddProperty(Type491_a.field4381_b, Variant.From(in field4367_B));
		P_0.AddProperty(Type491_a.field4382_C, Variant.From(in field4368_b));
		P_0.AddProperty(Type491_a.field4383_c, Variant.From(in field4369_C));
		P_0.AddProperty(Type491_a.field4384_D, Variant.From(in field4370_c));
		P_0.AddProperty(Type491_a.field4385_d, Variant.From(in field4371_A));
		P_0.AddProperty(Type491_a.field4386_E, Variant.From(in field4372_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type491_a.field4378_A, out var value))
		{
			field4364_A = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type491_a.field4379_a, out var value2))
		{
			field4365_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type491_a.field4380_B, out var value3))
		{
			field4366_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type491_a.field4381_b, out var value4))
		{
			field4367_B = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type491_a.field4382_C, out var value5))
		{
			field4368_b = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type491_a.field4383_c, out var value6))
		{
			field4369_C = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type491_a.field4384_D, out var value7))
		{
			field4370_c = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type491_a.field4385_d, out var value8))
		{
			field4371_A = value8.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type491_a.field4386_E, out var value9))
		{
			field4372_A = value9.As<bool>();
		}
	}
}
