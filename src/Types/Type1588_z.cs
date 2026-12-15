using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1588_z : Control
{
	public enum Arrow
	{
		None,
		Up,
		Down,
		Left,
		Right
	}

	public class Type1590_a : MethodName
	{
		public static readonly StringName field14701_A = "_Ready";

		public static readonly StringName field14702_a = "_Draw";

		public static readonly StringName field14703_B = "Paint";
	}

	public class Type1591_B : PropertyName
	{
		public static readonly StringName field14704_A = "Text";

		public static readonly StringName field14705_a = "Glyph";

		public static readonly StringName field14706_B = "Dark";

		public static readonly StringName field14707_b = "FontSize";

		public static readonly StringName field14708_C = "KeyHeight";
	}

	public class Type1592_b : SignalName
	{
	}

	public string field14690_A = "";

	public Arrow field14691_A;

	public bool field14692_A;

	public int field14693_A = 22;

	public float field14694_A = 42f;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		float x = ((field14691_A != Arrow.None) ? field14694_A : Mathf.Max(field14694_A, Type1565_X.Method14839_A(Type1419_p.FontBold, field14690_A, field14693_A) + 24f));
		base.CustomMinimumSize = new Vector2(x, field14694_A);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		Method14954_A(this, new Rect2(Vector2.Zero, base.Size), field14690_A, field14691_A, field14692_A, field14693_A);
	}

	public static void Method14954_A(CanvasItem P_0, Rect2 P_1, string P_2, Arrow P_3, bool P_4, int P_5)
	{
		Color color = (P_4 ? Type1419_p.field13953_J : Type1419_p.field13938_b);
		Color color2 = (P_4 ? Type1419_p.field13952_i : Type1419_p.field13936_a);
		Color color3 = (P_4 ? Type1419_p.field13956_k : Type1419_p.field13939_C);
		float num = Mathf.Min(9f, P_1.Size.Y * 0.25f);
		Type1565_X.Method14832_A(P_0, new Rect2(P_1.Position + new Vector2(0f, 2f), P_1.Size), num, new Color(0f, 0f, 0f, 0.2f));
		Type1565_X.Method14832_A(P_0, P_1, num, color);
		Rect2 rect = new Rect2(P_1.Position + new Vector2(2f, 1f), P_1.Size - new Vector2(4f, 7f));
		Type1565_X.Method14832_A(P_0, rect, num - 1f, color2);
		Vector2 center = rect.GetCenter();
		if (P_3 == Arrow.None)
		{
			Type1565_X.Method14838_a(P_0, Type1419_p.FontBold, P_2, center, P_5, color3);
			return;
		}
		float num2 = rect.Size.Y * 0.26f;
		Vector2 vector = P_3 switch
		{
			Arrow.Up => new Vector2(0f, -1f), 
			Arrow.Down => new Vector2(0f, 1f), 
			Arrow.Left => new Vector2(-1f, 0f), 
			_ => new Vector2(1f, 0f), 
		};
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		Type1565_X.Method14830_A(P_0, new Vector2[3]
		{
			center + vector * num2,
			center - vector * num2 * 0.75f + vector2 * num2,
			center - vector * num2 * 0.75f - vector2 * num2
		}, color3);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1590_a.field14701_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1590_a.field14702_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1590_a.field14703_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "glyph", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "dark", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fontSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1590_a.field14701_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1590_a.field14702_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1590_a.field14703_B && P_1.Count == 6)
		{
			Method14954_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<Arrow>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4]), VariantUtils.ConvertTo<int>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14957_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1590_a.field14703_B && P_1.Count == 6)
		{
			Method14954_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<Arrow>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4]), VariantUtils.ConvertTo<int>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1590_a.field14701_A)
		{
			return true;
		}
		if (method == Type1590_a.field14702_a)
		{
			return true;
		}
		if (method == Type1590_a.field14703_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1591_B.field14704_A)
		{
			field14690_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1591_B.field14705_a)
		{
			field14691_A = VariantUtils.ConvertTo<Arrow>(in value);
			return true;
		}
		if (name == Type1591_B.field14706_B)
		{
			field14692_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1591_B.field14707_b)
		{
			field14693_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1591_B.field14708_C)
		{
			field14694_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1591_B.field14704_A)
		{
			value = VariantUtils.CreateFrom(in field14690_A);
			return true;
		}
		if (name == Type1591_B.field14705_a)
		{
			value = VariantUtils.CreateFrom(in field14691_A);
			return true;
		}
		if (name == Type1591_B.field14706_B)
		{
			value = VariantUtils.CreateFrom(in field14692_A);
			return true;
		}
		if (name == Type1591_B.field14707_b)
		{
			value = VariantUtils.CreateFrom(in field14693_A);
			return true;
		}
		if (name == Type1591_B.field14708_C)
		{
			value = VariantUtils.CreateFrom(in field14694_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1591_B.field14704_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1591_B.field14705_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1591_B.field14706_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1591_B.field14707_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1591_B.field14708_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1591_B.field14704_A, Variant.From(in field14690_A));
		P_0.AddProperty(Type1591_B.field14705_a, Variant.From(in field14691_A));
		P_0.AddProperty(Type1591_B.field14706_B, Variant.From(in field14692_A));
		P_0.AddProperty(Type1591_B.field14707_b, Variant.From(in field14693_A));
		P_0.AddProperty(Type1591_B.field14708_C, Variant.From(in field14694_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1591_B.field14704_A, out var value))
		{
			field14690_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type1591_B.field14705_a, out var value2))
		{
			field14691_A = value2.As<Arrow>();
		}
		if (P_0.TryGetProperty(Type1591_B.field14706_B, out var value3))
		{
			field14692_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1591_B.field14707_b, out var value4))
		{
			field14693_A = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type1591_B.field14708_C, out var value5))
		{
			field14694_A = value5.As<float>();
		}
	}
}
