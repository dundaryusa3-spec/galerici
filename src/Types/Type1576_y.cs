using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_c;

public class Type1576_y : Control
{
	public class Type1577_A : MethodName
	{
		public static readonly StringName field14650_A = "_Ready";

		public static readonly StringName field14651_a = "_Draw";
	}

	public class Type1578_a : PropertyName
	{
		public static readonly StringName field14652_A = "_vignette";
	}

	public class Type1579_B : SignalName
	{
	}

	private GradientTexture2D field14649_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		Gradient gradient = new Gradient();
		gradient.SetColor(0, new Color(0.04f, 0.045f, 0.07f, 0f));
		gradient.SetOffset(0, 0.45f);
		gradient.SetColor(1, new Color(0.04f, 0.045f, 0.07f, 0.72f));
		gradient.SetOffset(1, 1f);
		field14649_A = new GradientTexture2D
		{
			Gradient = gradient,
			Width = 256,
			Height = 256,
			Fill = GradientTexture2D.FillEnum.Radial,
			FillFrom = new Vector2(0.5f, 0.5f),
			FillTo = new Vector2(1.08f, 0.5f)
		};
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		Color c = new Color(0.045f, 0.05f, 0.075f);
		DrawRect(new Rect2(0f, 0f, x, y), new Color(c, 0.26f));
		float num = Mathf.Min(x * 0.3f, 620f);
		float x2 = Mathf.Max(x * 0.68f, num + 400f);
		DrawPolygon(new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(num, 0f),
			new Vector2(num, y),
			new Vector2(0f, y)
		}, new Color[4]
		{
			new Color(c, 0.9f),
			new Color(c, 0.7f),
			new Color(c, 0.7f),
			new Color(c, 0.9f)
		});
		DrawPolygon(new Vector2[4]
		{
			new Vector2(num, 0f),
			new Vector2(x2, 0f),
			new Vector2(x2, y),
			new Vector2(num, y)
		}, new Color[4]
		{
			new Color(c, 0.7f),
			new Color(c, 0f),
			new Color(c, 0f),
			new Color(c, 0.7f)
		});
		float y2 = y - 300f;
		DrawPolygon(new Vector2[4]
		{
			new Vector2(0f, y2),
			new Vector2(x, y2),
			new Vector2(x, y),
			new Vector2(0f, y)
		}, new Color[4]
		{
			new Color(c, 0f),
			new Color(c, 0f),
			new Color(c, 0.62f),
			new Color(c, 0.62f)
		});
		if (field14649_A != null)
		{
			DrawTextureRect(field14649_A, new Rect2(0f, 0f, x, y), tile: false);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1577_A.field14650_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1577_A.field14651_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1577_A.field14650_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1577_A.field14651_a && P_1.Count == 0)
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
		if (method == Type1577_A.field14650_A)
		{
			return true;
		}
		if (method == Type1577_A.field14651_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1578_a.field14652_A)
		{
			field14649_A = VariantUtils.ConvertTo<GradientTexture2D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1578_a.field14652_A)
		{
			value = VariantUtils.CreateFrom(in field14649_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1578_a.field14652_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1578_a.field14652_A, Variant.From(in field14649_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1578_a.field14652_A, out var value))
		{
			field14649_A = value.As<GradientTexture2D>();
		}
	}
}
