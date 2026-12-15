using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type243_r : Control
{
	public class Type244_A : MethodName
	{
		public static readonly StringName field2019_A = "_Ready";

		public static readonly StringName field2020_a = "_Process";

		public static readonly StringName field2021_B = "AddZone";

		public static readonly StringName field2022_b = "_Draw";
	}

	public class Type245_a : PropertyName
	{
		public static readonly StringName field2023_A = "Value";

		public static readonly StringName field2024_a = "Finger";

		public static readonly StringName field2025_B = "RingRadius";

		public static readonly StringName field2026_b = "RingColor";

		public static readonly StringName field2027_C = "Word";

		public static readonly StringName field2028_c = "WordColor";

		public static readonly StringName field2029_D = "_value";
	}

	public class Type246_B : SignalName
	{
	}

	public readonly List<Type238_R.Type239_A> field2012_A = new List<Type238_R.Type239_A>();

	public Vector2 field2013_A;

	public float field2014_A = 110f;

	public Color field2015_A = Type1419_p.field13943_E;

	public string field2016_A;

	public Color field2017_a = Type1419_p.field13947_G;

	private float field2018_a;

	public float Value
	{
		get
		{
			return field2018_a;
		}
		set
		{
			field2018_a = Mathf.Clamp(value, 0f, 1f);
		}
	}

	public static Vector2 BarSize => new Vector2(11.5f, 7f) * Type976_p.CanvasPerMm;

	public Type243_r()
	{
		base.CustomMinimumSize = BarSize;
		base.Size = base.CustomMinimumSize;
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double P_0)
	{
		QueueRedraw();
	}

	public void Method1797_A(float P_0, float P_1, Color P_2, string P_3)
	{
		field2012_A.Add(new Type238_R.Type239_A
		{
			field1996_A = P_0,
			field1997_a = P_1,
			field1998_A = P_2,
			field1999_A = P_3,
			field2000_a = ""
		});
	}

	public override void _Draw()
	{
		float canvasPerMm = Type976_p.CanvasPerMm;
		DrawArc(color: new Color(0.06f, 0.07f, 0.1f, 0.72f), center: field2013_A, radius: field2014_A, startAngle: 0f, endAngle: (float)Math.PI * 2f, pointCount: 72, width: 1.9f * canvasPerMm, antialiased: true);
		DrawArc(field2013_A, field2014_A, 0f, (float)Math.PI * 2f, 72, field2015_A, 1.1f * canvasPerMm, antialiased: true);
		float num = 3f * canvasPerMm;
		Rect2 rect = new Rect2(0f, base.Size.Y - num - 0.5f * canvasPerMm, base.Size.X, num + 0.5f * canvasPerMm);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.92f), 7, 3, new Color(0.26f, 0.3f, 0.36f)), rect);
		Rect2 rect2 = rect.Grow(-0.4f * canvasPerMm);
		Type238_R.Type239_A? type239_A = null;
		foreach (Type238_R.Type239_A item in field2012_A)
		{
			float num2 = rect2.Position.X + rect2.Size.X * Mathf.Clamp(item.field1996_A, 0f, 1f);
			float num3 = rect2.Position.X + rect2.Size.X * Mathf.Clamp(item.field1997_a, 0f, 1f);
			DrawRect(new Rect2(num2, rect2.Position.Y, num3 - num2, rect2.Size.Y), item.field1998_A);
			if (field2018_a >= item.field1996_A && (field2018_a < item.field1997_a || item.field1997_a >= 1f))
			{
				type239_A = item;
			}
		}
		float x = rect2.Position.X + rect2.Size.X * field2018_a;
		DrawLine(new Vector2(x, rect.Position.Y - 0.5f * canvasPerMm), new Vector2(x, rect.End.Y + 0.4f * canvasPerMm), Type1419_p.field13953_J, 0.75f * canvasPerMm);
		DrawLine(new Vector2(x, rect.Position.Y - 0.5f * canvasPerMm), new Vector2(x, rect.End.Y + 0.4f * canvasPerMm), Type1419_p.field13956_k, 0.36f * canvasPerMm);
		string text = field2016_A ?? type239_A?.field1999_A;
		if (!string.IsNullOrEmpty(text))
		{
			Color value = ((field2016_A != null) ? field2017_a : (type239_A?.field1998_A ?? Type1419_p.field13956_k).Lightened(0.12f));
			Font fontHeavy = Type1419_p.FontHeavy;
			int fontSize = Mathf.RoundToInt(2.5f * canvasPerMm);
			Vector2 stringSize = fontHeavy.GetStringSize(text, HorizontalAlignment.Left, -1f, fontSize, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 pos = new Vector2(base.Size.X * 0.5f - stringSize.X * 0.5f, rect.Position.Y - 1f * canvasPerMm);
			DrawStringOutline(fontHeavy, pos, text, HorizontalAlignment.Left, -1f, fontSize, 8, new Color(0.08f, 0.08f, 0.1f, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontHeavy, pos, text, HorizontalAlignment.Left, -1f, fontSize, value, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type244_A.field2019_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type244_A.field2020_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type244_A.field2021_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type244_A.field2022_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type244_A.field2019_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type244_A.field2020_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type244_A.field2021_B && P_1.Count == 4)
		{
			Method1797_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type244_A.field2022_b && P_1.Count == 0)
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
		if (method == Type244_A.field2019_A)
		{
			return true;
		}
		if (method == Type244_A.field2020_a)
		{
			return true;
		}
		if (method == Type244_A.field2021_B)
		{
			return true;
		}
		if (method == Type244_A.field2022_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type245_a.field2023_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type245_a.field2024_a)
		{
			field2013_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type245_a.field2025_B)
		{
			field2014_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type245_a.field2026_b)
		{
			field2015_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type245_a.field2027_C)
		{
			field2016_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type245_a.field2028_c)
		{
			field2017_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type245_a.field2029_D)
		{
			field2018_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type245_a.field2023_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type245_a.field2024_a)
		{
			value = VariantUtils.CreateFrom(in field2013_A);
			return true;
		}
		if (name == Type245_a.field2025_B)
		{
			value = VariantUtils.CreateFrom(in field2014_A);
			return true;
		}
		if (name == Type245_a.field2026_b)
		{
			value = VariantUtils.CreateFrom(in field2015_A);
			return true;
		}
		if (name == Type245_a.field2027_C)
		{
			value = VariantUtils.CreateFrom(in field2016_A);
			return true;
		}
		if (name == Type245_a.field2028_c)
		{
			value = VariantUtils.CreateFrom(in field2017_a);
			return true;
		}
		if (name == Type245_a.field2029_D)
		{
			value = VariantUtils.CreateFrom(in field2018_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2, Type245_a.field2024_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type245_a.field2025_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type245_a.field2026_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type245_a.field2027_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type245_a.field2028_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type245_a.field2029_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type245_a.field2023_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type245_a.field2023_A, Variant.From<float>(Value));
		P_0.AddProperty(Type245_a.field2024_a, Variant.From(in field2013_A));
		P_0.AddProperty(Type245_a.field2025_B, Variant.From(in field2014_A));
		P_0.AddProperty(Type245_a.field2026_b, Variant.From(in field2015_A));
		P_0.AddProperty(Type245_a.field2027_C, Variant.From(in field2016_A));
		P_0.AddProperty(Type245_a.field2028_c, Variant.From(in field2017_a));
		P_0.AddProperty(Type245_a.field2029_D, Variant.From(in field2018_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type245_a.field2023_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type245_a.field2024_a, out var value2))
		{
			field2013_A = value2.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type245_a.field2025_B, out var value3))
		{
			field2014_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type245_a.field2026_b, out var value4))
		{
			field2015_A = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type245_a.field2027_C, out var value5))
		{
			field2016_A = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type245_a.field2028_c, out var value6))
		{
			field2017_a = value6.As<Color>();
		}
		if (P_0.TryGetProperty(Type245_a.field2029_D, out var value7))
		{
			field2018_a = value7.As<float>();
		}
	}
}
