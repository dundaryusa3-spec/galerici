using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type2083_V : Control
{
	public class Type2084_A : MethodName
	{
		public static readonly StringName field17387_A = "_Ready";

		public static readonly StringName field17388_a = "_Draw";

		public static readonly StringName field17389_B = "Slam";
	}

	public class Type2085_a : PropertyName
	{
		public static readonly StringName field17390_A = "Text";

		public static readonly StringName field17391_a = "Ink";

		public static readonly StringName field17392_B = "FontSize";

		public static readonly StringName field17393_b = "Angle";

		public static readonly StringName field17394_C = "Sub";
	}

	public class Type2086_B : SignalName
	{
	}

	public string field17381_A = "LUNAS";

	public Color field17382_A = Type1419_p.field13946_f;

	public int field17383_A = 56;

	public float field17384_A = -9f;

	public string field17385_a = "";

	public Color? field17386_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		Vector2 stringSize = Type1419_p.FontHeavy.GetStringSize(field17381_A, HorizontalAlignment.Left, -1f, field17383_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		float num = (string.IsNullOrEmpty(field17385_a) ? 0f : ((float)field17383_A * 0.42f));
		float b = (string.IsNullOrEmpty(field17385_a) ? 0f : Type1419_p.FontBold.GetStringSize(field17385_a, HorizontalAlignment.Left, -1f, (int)((float)field17383_A * 0.36f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X);
		base.CustomMinimumSize = new Vector2(Mathf.Max(stringSize.X, b) + (float)field17383_A * 0.9f, (float)field17383_A * 1.34f + num);
		base.Size = base.CustomMinimumSize;
		base.PivotOffset = base.CustomMinimumSize / 2f;
		base.RotationDegrees = field17384_A;
	}

	public override void _Draw()
	{
		Color color = new Color(field17382_A, 0.88f);
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		if (field17386_A.HasValue)
		{
			DrawStyleBox(Type1419_p.Method14062_A(field17386_A.Value, field17383_A / 5), rect);
		}
		StyleBoxFlat styleBoxFlat = new StyleBoxFlat
		{
			DrawCenter = false,
			BorderColor = color,
			AntiAliasing = true
		};
		styleBoxFlat.SetBorderWidthAll(Mathf.Max(3, field17383_A / 11));
		styleBoxFlat.SetCornerRadiusAll(field17383_A / 5);
		DrawStyleBox(styleBoxFlat, rect);
		StyleBoxFlat styleBoxFlat2 = new StyleBoxFlat
		{
			DrawCenter = false,
			BorderColor = new Color(color, 0.7f),
			AntiAliasing = true
		};
		styleBoxFlat2.SetBorderWidthAll(2);
		styleBoxFlat2.SetCornerRadiusAll(Mathf.Max(2, field17383_A / 5 - 5));
		DrawStyleBox(styleBoxFlat2, rect.Grow(-(field17383_A / 11 + 4)));
		bool num = !string.IsNullOrEmpty(field17385_a);
		float y = (num ? (base.Size.Y * 0.42f) : (base.Size.Y * 0.5f));
		Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, field17381_A, new Vector2(base.Size.X * 0.5f, y), field17383_A, color);
		if (num)
		{
			Type1419_p.Method14093_A(this, Type1419_p.FontBold, field17385_a, new Vector2(base.Size.X * 0.5f, base.Size.Y - (float)field17383_A * 0.42f), (int)((float)field17383_A * 0.36f), color);
		}
	}

	public void Method18010_A(float P_0 = 0f, bool P_1 = true)
	{
		base.Modulate = new Color(base.Modulate, 0f);
		base.Scale = new Vector2(2.3f, 2.3f);
		Tween tween = CreateTween();
		tween.TweenInterval(Mathf.Max(0.001f, P_0));
		tween.TweenCallback(Callable.From(delegate
		{
			if (P_1)
			{
				Type841_x.Audio?.Method561_A("stamp", -2f);
			}
		}));
		tween.SetParallel();
		tween.TweenProperty(this, "scale", Vector2.One, 0.1599999964237213).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
		tween.TweenProperty(this, "modulate:a", 1f, 0.10000000149011612);
		tween.Chain().TweenProperty(this, "scale", new Vector2(1.06f, 1.06f), 0.05000000074505806);
		tween.Chain().TweenProperty(this, "scale", Vector2.One, 0.10000000149011612);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2084_A.field17387_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2084_A.field17388_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2084_A.field17389_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sound", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2084_A.field17387_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2084_A.field17388_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2084_A.field17389_B && P_1.Count == 2)
		{
			Method18010_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2084_A.field17387_A)
		{
			return true;
		}
		if (method == Type2084_A.field17388_a)
		{
			return true;
		}
		if (method == Type2084_A.field17389_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2085_a.field17390_A)
		{
			field17381_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2085_a.field17391_a)
		{
			field17382_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2085_a.field17392_B)
		{
			field17383_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2085_a.field17393_b)
		{
			field17384_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2085_a.field17394_C)
		{
			field17385_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2085_a.field17390_A)
		{
			value = VariantUtils.CreateFrom(in field17381_A);
			return true;
		}
		if (name == Type2085_a.field17391_a)
		{
			value = VariantUtils.CreateFrom(in field17382_A);
			return true;
		}
		if (name == Type2085_a.field17392_B)
		{
			value = VariantUtils.CreateFrom(in field17383_A);
			return true;
		}
		if (name == Type2085_a.field17393_b)
		{
			value = VariantUtils.CreateFrom(in field17384_A);
			return true;
		}
		if (name == Type2085_a.field17394_C)
		{
			value = VariantUtils.CreateFrom(in field17385_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type2085_a.field17390_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2085_a.field17391_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2085_a.field17392_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2085_a.field17393_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2085_a.field17394_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2085_a.field17390_A, Variant.From(in field17381_A));
		P_0.AddProperty(Type2085_a.field17391_a, Variant.From(in field17382_A));
		P_0.AddProperty(Type2085_a.field17392_B, Variant.From(in field17383_A));
		P_0.AddProperty(Type2085_a.field17393_b, Variant.From(in field17384_A));
		P_0.AddProperty(Type2085_a.field17394_C, Variant.From(in field17385_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2085_a.field17390_A, out var value))
		{
			field17381_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type2085_a.field17391_a, out var value2))
		{
			field17382_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type2085_a.field17392_B, out var value3))
		{
			field17383_A = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type2085_a.field17393_b, out var value4))
		{
			field17384_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type2085_a.field17394_C, out var value5))
		{
			field17385_a = value5.As<string>();
		}
	}
}
