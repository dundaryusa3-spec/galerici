using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type238_R : Control
{
	public struct Type239_A
	{
		public float field1996_A;

		public float field1997_a;

		public Color field1998_A;

		public string field1999_A;

		public string field2000_a;
	}

	public class Type240_a : MethodName
	{
		public static readonly StringName field2001_A = "_Ready";

		public static readonly StringName field2002_a = "AddZone";

		public static readonly StringName field2003_B = "SetZone";

		public static readonly StringName field2004_b = "_Draw";
	}

	public class Type241_B : PropertyName
	{
		public static readonly StringName field2005_A = "Value";

		public static readonly StringName field2006_a = "Caption";

		public static readonly StringName field2007_B = "Compact";

		public static readonly StringName field2008_b = "BarWidth";

		public static readonly StringName field2009_C = "_value";

		public static readonly StringName field2010_c = "_caption";

		public static readonly StringName field2011_D = "_compact";
	}

	public class Type242_b : SignalName
	{
	}

	public readonly List<Type239_A> field1989_A = new List<Type239_A>();

	public float field1990_A = 46f;

	private float field1991_a;

	private string field1992_A = "";

	public const float field1993_B = 264f;

	public const float field1994_b = 108f;

	private bool field1995_A;

	public float Value
	{
		get
		{
			return field1991_a;
		}
		set
		{
			field1991_a = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public string Caption
	{
		get
		{
			return field1992_A;
		}
		set
		{
			if (!(field1992_A == (value ?? "")))
			{
				field1992_A = value ?? "";
				QueueRedraw();
			}
		}
	}

	public bool Compact
	{
		get
		{
			return field1995_A;
		}
		set
		{
			if (field1995_A != value)
			{
				field1995_A = value;
				base.CustomMinimumSize = new Vector2(value ? 108f : 264f, 452f);
				base.Size = base.CustomMinimumSize;
				QueueRedraw();
			}
		}
	}

	public Type238_R()
	{
		base.CustomMinimumSize = new Vector2(264f, 452f);
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public void Method1775_A(float P_0, float P_1, Color P_2, string P_3, string P_4 = "")
	{
		field1989_A.Add(new Type239_A
		{
			field1996_A = P_0,
			field1997_a = P_1,
			field1998_A = P_2,
			field1999_A = P_3,
			field2000_a = P_4
		});
		QueueRedraw();
	}

	public void Method1776_A(int P_0, float P_1, float P_2)
	{
		if (P_0 >= 0 && P_0 < field1989_A.Count)
		{
			Type239_A value = field1989_A[P_0];
			value.field1996_A = P_1;
			value.field1997_a = P_2;
			field1989_A[P_0] = value;
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.9f), 16, 4, new Color(0.26f, 0.3f, 0.36f), 10), rect);
		Rect2 rect2 = rect.Grow(-12f);
		float x = rect2.Position.X;
		foreach (Type239_A item in field1989_A)
		{
			float num = rect2.End.Y - rect2.Size.Y * Mathf.Clamp(item.field1997_a, 0f, 1f);
			float num2 = rect2.End.Y - rect2.Size.Y * Mathf.Clamp(item.field1996_A, 0f, 1f);
			DrawRect(new Rect2(x, num, field1990_A, num2 - num), item.field1998_A);
			if (!field1995_A)
			{
				Rect2 rect3 = new Rect2(x + field1990_A + 8f, num + 3f, rect2.Size.X - field1990_A - 8f, num2 - num - 6f);
				DrawRect(rect3, new Color(item.field1998_A.Darkened(0.55f), 0.55f));
				Vector2 center = rect3.GetCenter();
				bool flag = !string.IsNullOrEmpty(item.field2000_a) && rect3.Size.Y > 70f;
				Color color = item.field1998_A.Lightened(0.12f);
				Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, item.field1999_A ?? "", center + new Vector2(0f, flag ? (-15) : 0), 38, color);
				if (flag)
				{
					Type1419_p.Method14093_A(this, Type1419_p.FontRegular, item.field2000_a, center + new Vector2(0f, 22f), 25, color);
				}
			}
		}
		float y = rect2.End.Y - rect2.Size.Y * field1991_a;
		Vector2 vector = new Vector2(x + field1990_A + 2f, y);
		Vector2[] points = new Vector2[3]
		{
			vector,
			vector + new Vector2(30f, -15f),
			vector + new Vector2(30f, 15f)
		};
		Vector2[] points2 = new Vector2[3]
		{
			vector + new Vector2(-5f, 0f),
			vector + new Vector2(34f, -20f),
			vector + new Vector2(34f, 20f)
		};
		DrawColoredPolygon(points2, Type1419_p.field13953_J);
		DrawColoredPolygon(points, Type1419_p.field13943_E);
		DrawLine(new Vector2(x - 2f, y), new Vector2(x + field1990_A, y), Type1419_p.field13953_J, 7f);
		DrawLine(new Vector2(x - 2f, y), new Vector2(x + field1990_A, y), Type1419_p.field13956_k, 3f);
		if (field1992_A.Length > 0)
		{
			Font fontHeavy = Type1419_p.FontHeavy;
			int fontSize = (field1995_A ? 21 : 30);
			Vector2 stringSize = fontHeavy.GetStringSize(field1992_A, HorizontalAlignment.Left, -1f, fontSize, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 pos = new Vector2(base.Size.X * 0.5f - stringSize.X * 0.5f, -12f);
			DrawStringOutline(fontHeavy, pos, field1992_A, HorizontalAlignment.Left, -1f, fontSize, 8, new Color(0.08f, 0.08f, 0.1f, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontHeavy, pos, field1992_A, HorizontalAlignment.Left, -1f, fontSize, Type1419_p.field13943_E, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type240_a.field2001_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type240_a.field2002_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type240_a.field2003_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type240_a.field2004_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type240_a.field2001_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type240_a.field2002_a && P_1.Count == 5)
		{
			Method1775_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<string>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type240_a.field2003_B && P_1.Count == 3)
		{
			Method1776_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type240_a.field2004_b && P_1.Count == 0)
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
		if (method == Type240_a.field2001_A)
		{
			return true;
		}
		if (method == Type240_a.field2002_a)
		{
			return true;
		}
		if (method == Type240_a.field2003_B)
		{
			return true;
		}
		if (method == Type240_a.field2004_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type241_B.field2005_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type241_B.field2006_a)
		{
			Caption = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type241_B.field2007_B)
		{
			Compact = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type241_B.field2008_b)
		{
			field1990_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type241_B.field2009_C)
		{
			field1991_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type241_B.field2010_c)
		{
			field1992_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type241_B.field2011_D)
		{
			field1995_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type241_B.field2005_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type241_B.field2006_a)
		{
			value = VariantUtils.CreateFrom<string>(Caption);
			return true;
		}
		if (name == Type241_B.field2007_B)
		{
			value = VariantUtils.CreateFrom<bool>(Compact);
			return true;
		}
		if (name == Type241_B.field2008_b)
		{
			value = VariantUtils.CreateFrom(in field1990_A);
			return true;
		}
		if (name == Type241_B.field2009_C)
		{
			value = VariantUtils.CreateFrom(in field1991_a);
			return true;
		}
		if (name == Type241_B.field2010_c)
		{
			value = VariantUtils.CreateFrom(in field1992_A);
			return true;
		}
		if (name == Type241_B.field2011_D)
		{
			value = VariantUtils.CreateFrom(in field1995_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type241_B.field2008_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type241_B.field2009_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type241_B.field2010_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type241_B.field2005_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type241_B.field2006_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type241_B.field2011_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type241_B.field2007_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type241_B.field2005_A, Variant.From<float>(Value));
		P_0.AddProperty(Type241_B.field2006_a, Variant.From<string>(Caption));
		P_0.AddProperty(Type241_B.field2007_B, Variant.From<bool>(Compact));
		P_0.AddProperty(Type241_B.field2008_b, Variant.From(in field1990_A));
		P_0.AddProperty(Type241_B.field2009_C, Variant.From(in field1991_a));
		P_0.AddProperty(Type241_B.field2010_c, Variant.From(in field1992_A));
		P_0.AddProperty(Type241_B.field2011_D, Variant.From(in field1995_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type241_B.field2005_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type241_B.field2006_a, out var value2))
		{
			Caption = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type241_B.field2007_B, out var value3))
		{
			Compact = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type241_B.field2008_b, out var value4))
		{
			field1990_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type241_B.field2009_C, out var value5))
		{
			field1991_a = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type241_B.field2010_c, out var value6))
		{
			field1992_A = value6.As<string>();
		}
		if (P_0.TryGetProperty(Type241_B.field2011_D, out var value7))
		{
			field1995_A = value7.As<bool>();
		}
	}
}
