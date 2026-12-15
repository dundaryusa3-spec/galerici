using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_B;

public class Type894_e : Control
{
	public class Type895_A : MethodName
	{
		public static readonly StringName field8115_A = "Say";

		public static readonly StringName field8116_a = "_Ready";

		public static readonly StringName field8117_B = "_Process";

		public static readonly StringName field8118_b = "_Draw";
	}

	public class Type896_a : PropertyName
	{
		public static readonly StringName field8119_A = "Stage";

		public static readonly StringName field8120_a = "Mode";

		public static readonly StringName field8121_B = "Quiet";

		public static readonly StringName field8122_b = "_label";

		public static readonly StringName field8123_C = "_progress";

		public static readonly StringName field8124_c = "_shown";

		public static readonly StringName field8125_D = "_t";

		public static readonly StringName field8126_d = "_device";
	}

	public class Type897_B : SignalName
	{
	}

	public string field8107_A = "";

	public string field8108_a = "";

	public bool field8109_A;

	private string field8110_B = "";

	private float field8111_A;

	private float field8112_a;

	private double field8113_A;

	private readonly string field8114_b = Loader.Method6915_B();

	public void Method6969_A(string P_0, float P_1)
	{
		if (P_0 != null)
		{
			field8110_B = P_0;
		}
		field8111_A = Mathf.Max(field8111_A, Mathf.Clamp(P_1, 0f, 1f));
		QueueRedraw();
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Stop;
		base.ProcessMode = ProcessModeEnum.Always;
	}

	public override void _Process(double P_0)
	{
		field8113_A += P_0;
		field8112_a = Mathf.Lerp(field8112_a, field8111_A, Type1078_Z.Method10151_A(10f, P_0));
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawRect(new Rect2(Vector2.Zero, base.Size), new Color(0.086f, 0.09f, 0.118f));
		if (!field8109_A)
		{
			Vector2 vector = new Vector2(base.Size.X * 0.5f, base.Size.Y * 0.4f);
			float num = Mathf.Min(base.Size.X, base.Size.Y) * 0.13f;
			Type1567_x.Method14846_A(this, vector, num, true, (float)field8113_A * 0.9f);
			Type1565_X.Method14838_a(this, Type1419_p.FontHeavy, "SOSY'S WORKBENCH", vector + new Vector2(0f, num + 62f), 46, Type1419_p.field13956_k);
			float num2 = Mathf.Min(560f, base.Size.X * 0.6f);
			float num3 = 14f;
			Rect2 rect = new Rect2(vector.X - num2 * 0.5f, vector.Y + num + 118f, num2, num3);
			Type1565_X.Method14832_A(this, rect, num3 * 0.5f, new Color(1f, 1f, 1f, 0.1f));
			float x = Mathf.Max(num3, num2 * field8112_a);
			Type1565_X.Method14832_A(this, new Rect2(rect.Position, new Vector2(x, num3)), num3 * 0.5f, Type1419_p.field13943_E);
			Type1565_X.Method14838_a(this, Type1419_p.FontBold, field8110_B + new string('.', 1 + (int)(field8113_A * 2.5) % 3), new Vector2(vector.X, rect.End.Y + 34f), 24, new Color(1f, 1f, 1f, 0.82f));
			if (field8113_A > 6.0)
			{
				Type1565_X.Method14838_a(this, Type1419_p.FontRegular, Type870_c.Method6855_b("Sebentar ya. Saat pertama dibuka memang lebih lama."), new Vector2(vector.X, rect.End.Y + 72f), 20, new Color(1f, 1f, 1f, 0.5f));
			}
			DrawString(Type1419_p.FontRegular, new Vector2(Type976_p.Method7682_A(18f) + 18f, base.Size.Y - Type976_p.SafeBottom - 16f), field8107_A + ((field8108_a != "") ? ("  ·  " + field8108_a) : "") + "  ·  " + field8114_b, HorizontalAlignment.Left, -1f, 15, new Color(1f, 1f, 1f, 0.28f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type895_A.field8115_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "label", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "progress", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type895_A.field8116_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type895_A.field8117_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type895_A.field8118_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type895_A.field8115_A && P_1.Count == 2)
		{
			Method6969_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type895_A.field8116_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type895_A.field8117_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type895_A.field8118_b && P_1.Count == 0)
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
		if (method == Type895_A.field8115_A)
		{
			return true;
		}
		if (method == Type895_A.field8116_a)
		{
			return true;
		}
		if (method == Type895_A.field8117_B)
		{
			return true;
		}
		if (method == Type895_A.field8118_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type896_a.field8119_A)
		{
			field8107_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type896_a.field8120_a)
		{
			field8108_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type896_a.field8121_B)
		{
			field8109_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type896_a.field8122_b)
		{
			field8110_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type896_a.field8123_C)
		{
			field8111_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type896_a.field8124_c)
		{
			field8112_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type896_a.field8125_D)
		{
			field8113_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type896_a.field8119_A)
		{
			value = VariantUtils.CreateFrom(in field8107_A);
			return true;
		}
		if (name == Type896_a.field8120_a)
		{
			value = VariantUtils.CreateFrom(in field8108_a);
			return true;
		}
		if (name == Type896_a.field8121_B)
		{
			value = VariantUtils.CreateFrom(in field8109_A);
			return true;
		}
		if (name == Type896_a.field8122_b)
		{
			value = VariantUtils.CreateFrom(in field8110_B);
			return true;
		}
		if (name == Type896_a.field8123_C)
		{
			value = VariantUtils.CreateFrom(in field8111_A);
			return true;
		}
		if (name == Type896_a.field8124_c)
		{
			value = VariantUtils.CreateFrom(in field8112_a);
			return true;
		}
		if (name == Type896_a.field8125_D)
		{
			value = VariantUtils.CreateFrom(in field8113_A);
			return true;
		}
		if (name == Type896_a.field8126_d)
		{
			value = VariantUtils.CreateFrom(in field8114_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type896_a.field8119_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type896_a.field8120_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type896_a.field8121_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type896_a.field8122_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type896_a.field8123_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type896_a.field8124_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type896_a.field8125_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type896_a.field8126_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type896_a.field8119_A, Variant.From(in field8107_A));
		P_0.AddProperty(Type896_a.field8120_a, Variant.From(in field8108_a));
		P_0.AddProperty(Type896_a.field8121_B, Variant.From(in field8109_A));
		P_0.AddProperty(Type896_a.field8122_b, Variant.From(in field8110_B));
		P_0.AddProperty(Type896_a.field8123_C, Variant.From(in field8111_A));
		P_0.AddProperty(Type896_a.field8124_c, Variant.From(in field8112_a));
		P_0.AddProperty(Type896_a.field8125_D, Variant.From(in field8113_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type896_a.field8119_A, out var value))
		{
			field8107_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type896_a.field8120_a, out var value2))
		{
			field8108_a = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type896_a.field8121_B, out var value3))
		{
			field8109_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type896_a.field8122_b, out var value4))
		{
			field8110_B = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type896_a.field8123_C, out var value5))
		{
			field8111_A = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type896_a.field8124_c, out var value6))
		{
			field8112_a = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type896_a.field8125_D, out var value7))
		{
			field8113_A = value7.As<double>();
		}
	}
}
