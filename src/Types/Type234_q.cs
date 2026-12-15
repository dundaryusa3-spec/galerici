using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type234_q : Control
{
	public class Type235_A : MethodName
	{
		public static readonly StringName field1980_A = "_Ready";

		public static readonly StringName field1981_a = "Flash";

		public static readonly StringName field1982_B = "_Process";

		public static readonly StringName field1983_b = "_Draw";
	}

	public class Type236_a : PropertyName
	{
		public static readonly StringName field1984_A = "Closing";

		public static readonly StringName field1985_a = "Diameter";

		public static readonly StringName field1986_B = "Caption";

		public static readonly StringName field1987_b = "_closing";

		public static readonly StringName field1988_C = "_flash";
	}

	public class Type237_B : SignalName
	{
	}

	public float field1976_A = 116f;

	public string field1977_A = "Target Hit";

	private float field1978_a = -1f;

	private float field1979_B;

	public float Closing
	{
		get
		{
			return field1978_a;
		}
		set
		{
			field1978_a = value;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(field1976_A, field1976_A);
	}

	public void Method1750_A()
	{
		field1979_B = 1f;
		Type1419_p.Method14089_A(this, 1.14f, 0.2f);
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		if (!(field1979_B <= 0f))
		{
			field1979_B = Mathf.Max(0f, field1979_B - (float)P_0 * 3.5f);
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field1976_A * 0.5f - 6f;
		DrawCircle(vector, num + 5f, new Color(Type1419_p.field13943_E, 0.1f + 0.3f * field1979_B));
		DrawArc(vector, num, 0f, (float)Math.PI * 2f, 64, Type1419_p.field13944_e.Darkened(0.2f), 11f, antialiased: true);
		DrawArc(vector, num, 0f, (float)Math.PI * 2f, 64, Type1419_p.field13943_E, 7f, antialiased: true);
		DrawArc(vector, num * 0.62f, 0f, (float)Math.PI * 2f, 48, Type1419_p.field13943_E, 6f, antialiased: true);
		if (field1979_B > 0f)
		{
			DrawCircle(vector, num * 0.5f, new Color(1f, 1f, 0.8f, 0.55f * field1979_B));
		}
		if (field1978_a >= 0f)
		{
			float radius = num * (1f + 0.9f * Mathf.Clamp(field1978_a, 0f, 1.5f));
			DrawArc(vector, radius, 0f, (float)Math.PI * 2f, 64, new Color(Type1419_p.field13956_k, 0.9f), 4f, antialiased: true);
		}
		if (!string.IsNullOrEmpty(field1977_A))
		{
			Font fontBold = Type1419_p.FontBold;
			Vector2 stringSize = fontBold.GetStringSize(field1977_A, HorizontalAlignment.Left, -1f, 30, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 pos = new Vector2(vector.X - stringSize.X * 0.5f, vector.Y - field1976_A * 0.5f - 34f);
			DrawStringOutline(fontBold, pos, field1977_A, HorizontalAlignment.Left, -1f, 30, 8, new Color(0.08f, 0.08f, 0.1f, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontBold, pos, field1977_A, HorizontalAlignment.Left, -1f, 30, Type1419_p.field13943_E, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type235_A.field1980_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type235_A.field1981_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type235_A.field1982_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type235_A.field1983_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type235_A.field1980_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type235_A.field1981_a && P_1.Count == 0)
		{
			Method1750_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type235_A.field1982_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type235_A.field1983_b && P_1.Count == 0)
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
		if (method == Type235_A.field1980_A)
		{
			return true;
		}
		if (method == Type235_A.field1981_a)
		{
			return true;
		}
		if (method == Type235_A.field1982_B)
		{
			return true;
		}
		if (method == Type235_A.field1983_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type236_a.field1984_A)
		{
			Closing = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type236_a.field1985_a)
		{
			field1976_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type236_a.field1986_B)
		{
			field1977_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type236_a.field1987_b)
		{
			field1978_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type236_a.field1988_C)
		{
			field1979_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type236_a.field1984_A)
		{
			value = VariantUtils.CreateFrom<float>(Closing);
			return true;
		}
		if (name == Type236_a.field1985_a)
		{
			value = VariantUtils.CreateFrom(in field1976_A);
			return true;
		}
		if (name == Type236_a.field1986_B)
		{
			value = VariantUtils.CreateFrom(in field1977_A);
			return true;
		}
		if (name == Type236_a.field1987_b)
		{
			value = VariantUtils.CreateFrom(in field1978_a);
			return true;
		}
		if (name == Type236_a.field1988_C)
		{
			value = VariantUtils.CreateFrom(in field1979_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type236_a.field1985_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type236_a.field1986_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type236_a.field1984_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type236_a.field1987_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type236_a.field1988_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type236_a.field1984_A, Variant.From<float>(Closing));
		P_0.AddProperty(Type236_a.field1985_a, Variant.From(in field1976_A));
		P_0.AddProperty(Type236_a.field1986_B, Variant.From(in field1977_A));
		P_0.AddProperty(Type236_a.field1987_b, Variant.From(in field1978_a));
		P_0.AddProperty(Type236_a.field1988_C, Variant.From(in field1979_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type236_a.field1984_A, out var value))
		{
			Closing = value.As<float>();
		}
		if (P_0.TryGetProperty(Type236_a.field1985_a, out var value2))
		{
			field1976_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type236_a.field1986_B, out var value3))
		{
			field1977_A = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type236_a.field1987_b, out var value4))
		{
			field1978_a = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type236_a.field1988_C, out var value5))
		{
			field1979_B = value5.As<float>();
		}
	}
}
