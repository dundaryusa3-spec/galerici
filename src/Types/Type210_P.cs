using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type210_P : Control
{
	public class Type211_A : MethodName
	{
		public static readonly StringName field1905_A = "_Ready";

		public static readonly StringName field1906_a = "A";

		public static readonly StringName field1907_B = "_Draw";
	}

	public class Type212_a : PropertyName
	{
		public static readonly StringName field1908_A = "Value";

		public static readonly StringName field1909_a = "Needle";

		public static readonly StringName field1910_B = "Text";

		public static readonly StringName field1911_b = "Diameter";

		public static readonly StringName field1912_C = "Thickness";

		public static readonly StringName field1913_c = "ZoneFrom";

		public static readonly StringName field1914_D = "ZoneTo";

		public static readonly StringName field1915_d = "ZoneColor";

		public static readonly StringName field1916_E = "ZoneCore";

		public static readonly StringName field1917_e = "FillColor";

		public static readonly StringName field1918_F = "TextAbove";

		public static readonly StringName field1919_f = "_value";

		public static readonly StringName field1920_G = "_needle";

		public static readonly StringName field1921_g = "_text";
	}

	public class Type213_B : SignalName
	{
	}

	public float field1894_A = 120f;

	public float field1895_a = 14f;

	public float field1896_B;

	public float field1897_b;

	public Color field1898_A = Type1419_p.field13945_F;

	public float field1899_C;

	public Color field1900_a = Type1419_p.field13943_E;

	public bool field1901_A;

	private float field1902_c;

	private float field1903_D = -1f;

	private string field1904_A = "";

	public float Value
	{
		get
		{
			return field1902_c;
		}
		set
		{
			field1902_c = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public float Needle
	{
		get
		{
			return field1903_D;
		}
		set
		{
			field1903_D = value;
			QueueRedraw();
		}
	}

	public string Text
	{
		get
		{
			return field1904_A;
		}
		set
		{
			field1904_A = value;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(field1894_A, field1894_A);
		base.Size = base.CustomMinimumSize;
		base.PivotOffset = base.Size / 2f;
	}

	public void Method1643_A(float P_0, float P_1, Color? P_2 = null, float P_3 = 0f)
	{
		field1896_B = P_0;
		field1897_b = P_1;
		field1899_C = P_3;
		if (P_2.HasValue)
		{
			field1898_A = P_2.Value;
		}
		QueueRedraw();
	}

	private static float Method1644_A(float P_0)
	{
		return -(float)Math.PI / 2f + P_0 * ((float)Math.PI * 2f);
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f;
		float num = field1894_A * 0.5f - field1895_a * 0.5f - 3f;
		DrawArc(vector, num, 0f, (float)Math.PI * 2f, 64, new Color(0.07f, 0.08f, 0.11f, 0.78f), field1895_a + 6f, antialiased: true);
		DrawArc(vector, num, 0f, (float)Math.PI * 2f, 64, new Color(1f, 1f, 1f, 0.1f), field1895_a - 2f, antialiased: true);
		if (field1897_b > field1896_B)
		{
			DrawArc(vector, num, Method1644_A(field1896_B), Method1644_A(field1897_b), 32, field1898_A.Darkened(0.15f), field1895_a - 2f, antialiased: true);
			if (field1899_C > 0f)
			{
				float num2 = (field1896_B + field1897_b) * 0.5f;
				float num3 = (field1897_b - field1896_B) * 0.5f * Mathf.Clamp(field1899_C, 0f, 1f);
				DrawArc(vector, num, Method1644_A(num2 - num3), Method1644_A(num2 + num3), 20, field1898_A.Lightened(0.35f), field1895_a - 2f, antialiased: true);
			}
		}
		if (field1902_c > 0.001f)
		{
			DrawArc(vector, num, Method1644_A(0f), Method1644_A(field1902_c), 48, field1900_a, field1895_a - 5f, antialiased: true);
		}
		if (field1903_D >= 0f)
		{
			float s = Method1644_A(field1903_D % 1f);
			Vector2 vector2 = new Vector2(Mathf.Cos(s), Mathf.Sin(s));
			DrawLine(vector + vector2 * (num - field1895_a * 0.8f), vector + vector2 * (num + field1895_a * 0.8f), Type1419_p.field13953_J, 9f, antialiased: true);
			DrawLine(vector + vector2 * (num - field1895_a * 0.8f), vector + vector2 * (num + field1895_a * 0.8f), Type1419_p.field13956_k, 5f, antialiased: true);
		}
		if (!string.IsNullOrEmpty(field1904_A))
		{
			int fontSize = (int)(field1894_A * (field1901_A ? 0.26f : 0.2f));
			Font fontHeavy = Type1419_p.FontHeavy;
			Vector2 stringSize = fontHeavy.GetStringSize(field1904_A, HorizontalAlignment.Left, -1f, fontSize, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			float y = (field1901_A ? (vector.Y - field1894_A * 0.5f - 8f - fontHeavy.GetDescent(fontSize)) : (vector.Y + (fontHeavy.GetAscent(fontSize) - fontHeavy.GetDescent(fontSize)) * 0.5f));
			Vector2 pos = new Vector2(vector.X - stringSize.X * 0.5f, y);
			DrawStringOutline(fontHeavy, pos, field1904_A, HorizontalAlignment.Left, -1f, fontSize, 8, new Color(0.08f, 0.08f, 0.1f, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontHeavy, pos, field1904_A, HorizontalAlignment.Left, -1f, fontSize, Type1419_p.field13956_k, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type211_A.field1905_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type211_A.field1906_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "turn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type211_A.field1907_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type211_A.field1905_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type211_A.field1906_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method1644_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type211_A.field1907_B && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method1648_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type211_A.field1906_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method1644_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type211_A.field1905_A)
		{
			return true;
		}
		if (method == Type211_A.field1906_a)
		{
			return true;
		}
		if (method == Type211_A.field1907_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type212_a.field1908_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1909_a)
		{
			Needle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1910_B)
		{
			Text = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type212_a.field1911_b)
		{
			field1894_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1912_C)
		{
			field1895_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1913_c)
		{
			field1896_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1914_D)
		{
			field1897_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1915_d)
		{
			field1898_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type212_a.field1916_E)
		{
			field1899_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1917_e)
		{
			field1900_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type212_a.field1918_F)
		{
			field1901_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type212_a.field1919_f)
		{
			field1902_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1920_G)
		{
			field1903_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type212_a.field1921_g)
		{
			field1904_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type212_a.field1908_A)
		{
			from = Value;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type212_a.field1909_a)
		{
			from = Needle;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type212_a.field1910_B)
		{
			value = VariantUtils.CreateFrom<string>(Text);
			return true;
		}
		if (name == Type212_a.field1911_b)
		{
			value = VariantUtils.CreateFrom(in field1894_A);
			return true;
		}
		if (name == Type212_a.field1912_C)
		{
			value = VariantUtils.CreateFrom(in field1895_a);
			return true;
		}
		if (name == Type212_a.field1913_c)
		{
			value = VariantUtils.CreateFrom(in field1896_B);
			return true;
		}
		if (name == Type212_a.field1914_D)
		{
			value = VariantUtils.CreateFrom(in field1897_b);
			return true;
		}
		if (name == Type212_a.field1915_d)
		{
			value = VariantUtils.CreateFrom(in field1898_A);
			return true;
		}
		if (name == Type212_a.field1916_E)
		{
			value = VariantUtils.CreateFrom(in field1899_C);
			return true;
		}
		if (name == Type212_a.field1917_e)
		{
			value = VariantUtils.CreateFrom(in field1900_a);
			return true;
		}
		if (name == Type212_a.field1918_F)
		{
			value = VariantUtils.CreateFrom(in field1901_A);
			return true;
		}
		if (name == Type212_a.field1919_f)
		{
			value = VariantUtils.CreateFrom(in field1902_c);
			return true;
		}
		if (name == Type212_a.field1920_G)
		{
			value = VariantUtils.CreateFrom(in field1903_D);
			return true;
		}
		if (name == Type212_a.field1921_g)
		{
			value = VariantUtils.CreateFrom(in field1904_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type212_a.field1911_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1912_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1908_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1913_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1914_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type212_a.field1915_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1916_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type212_a.field1917_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1909_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type212_a.field1910_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type212_a.field1918_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1919_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type212_a.field1920_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type212_a.field1921_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type212_a.field1908_A, Variant.From<float>(Value));
		P_0.AddProperty(Type212_a.field1909_a, Variant.From<float>(Needle));
		P_0.AddProperty(Type212_a.field1910_B, Variant.From<string>(Text));
		P_0.AddProperty(Type212_a.field1911_b, Variant.From(in field1894_A));
		P_0.AddProperty(Type212_a.field1912_C, Variant.From(in field1895_a));
		P_0.AddProperty(Type212_a.field1913_c, Variant.From(in field1896_B));
		P_0.AddProperty(Type212_a.field1914_D, Variant.From(in field1897_b));
		P_0.AddProperty(Type212_a.field1915_d, Variant.From(in field1898_A));
		P_0.AddProperty(Type212_a.field1916_E, Variant.From(in field1899_C));
		P_0.AddProperty(Type212_a.field1917_e, Variant.From(in field1900_a));
		P_0.AddProperty(Type212_a.field1918_F, Variant.From(in field1901_A));
		P_0.AddProperty(Type212_a.field1919_f, Variant.From(in field1902_c));
		P_0.AddProperty(Type212_a.field1920_G, Variant.From(in field1903_D));
		P_0.AddProperty(Type212_a.field1921_g, Variant.From(in field1904_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type212_a.field1908_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1909_a, out var value2))
		{
			Needle = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1910_B, out var value3))
		{
			Text = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type212_a.field1911_b, out var value4))
		{
			field1894_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1912_C, out var value5))
		{
			field1895_a = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1913_c, out var value6))
		{
			field1896_B = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1914_D, out var value7))
		{
			field1897_b = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1915_d, out var value8))
		{
			field1898_A = value8.As<Color>();
		}
		if (P_0.TryGetProperty(Type212_a.field1916_E, out var value9))
		{
			field1899_C = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1917_e, out var value10))
		{
			field1900_a = value10.As<Color>();
		}
		if (P_0.TryGetProperty(Type212_a.field1918_F, out var value11))
		{
			field1901_A = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type212_a.field1919_f, out var value12))
		{
			field1902_c = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1920_G, out var value13))
		{
			field1903_D = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type212_a.field1921_g, out var value14))
		{
			field1904_A = value14.As<string>();
		}
	}
}
