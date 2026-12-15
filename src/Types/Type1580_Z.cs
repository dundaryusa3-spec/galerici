using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1580_Z : Control
{
	public class Type1581_A : MethodName
	{
		public static readonly StringName field14655_A = "_Ready";

		public static readonly StringName field14656_a = "_Process";

		public static readonly StringName field14657_B = "Hash";

		public static readonly StringName field14658_b = "_Draw";
	}

	public class Type1582_a : PropertyName
	{
		public static readonly StringName field14659_A = "_time";
	}

	public class Type1583_B : SignalName
	{
	}

	private const int field14653_A = 34;

	private float field14654_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field14654_A += (float)P_0;
		QueueRedraw();
	}

	private static float Method14906_A(int P_0, float P_1)
	{
		float num = Mathf.Sin((float)P_0 * 127.1f + P_1 * 311.7f) * 43758.547f;
		return num - Mathf.Floor(num);
	}

	public override void _Draw()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		if (!(x < 10f) && !(y < 10f))
		{
			Color c = new Color("#FFE9B8");
			for (int i = 0; i < 34; i++)
			{
				float num = 7f + 14f * Method14906_A(i, 1f);
				float num2 = Method14906_A(i, 2f) * 40f;
				float num3 = (y + 80f) / num;
				float num4 = (field14654_A + num2 * num3) % num3 / num3;
				float x2 = (0.34f + 0.66f * Method14906_A(i, 3f)) * x + Mathf.Sin(field14654_A * (0.25f + 0.3f * Method14906_A(i, 4f)) + (float)i) * 26f;
				float y2 = y + 40f - num4 * (y + 80f);
				float num5 = 1.6f + 3.2f * Method14906_A(i, 5f);
				float num6 = 0.6f + 0.4f * Mathf.Sin(field14654_A * (0.8f + Method14906_A(i, 6f)) + (float)i * 1.7f);
				float num7 = (0.05f + 0.09f * Method14906_A(i, 7f)) * num6 * Mathf.Sin(num4 * (float)Math.PI);
				DrawCircle(new Vector2(x2, y2), num5 * 2.2f, new Color(c, num7 * 0.35f), filled: true, -1f, antialiased: true);
				DrawCircle(new Vector2(x2, y2), num5, new Color(c, num7), filled: true, -1f, antialiased: true);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1581_A.field14655_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1581_A.field14656_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1581_A.field14657_B, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "k", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1581_A.field14658_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1581_A.field14655_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1581_A.field14656_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1581_A.field14657_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method14906_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1581_A.field14658_b && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14910_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1581_A.field14657_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method14906_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1581_A.field14655_A)
		{
			return true;
		}
		if (method == Type1581_A.field14656_a)
		{
			return true;
		}
		if (method == Type1581_A.field14657_B)
		{
			return true;
		}
		if (method == Type1581_A.field14658_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1582_a.field14659_A)
		{
			field14654_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1582_a.field14659_A)
		{
			value = VariantUtils.CreateFrom(in field14654_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1582_a.field14659_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1582_a.field14659_A, Variant.From(in field14654_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1582_a.field14659_A, out var value))
		{
			field14654_A = value.As<float>();
		}
	}
}
