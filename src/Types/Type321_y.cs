using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type321_y : Control
{
	public class Type322_A : MethodName
	{
		public static readonly StringName field2509_A = "_Ready";

		public static readonly StringName field2510_a = "Warn";

		public static readonly StringName field2511_B = "_Process";

		public static readonly StringName field2512_b = "_Draw";
	}

	public class Type323_a : PropertyName
	{
		public static readonly StringName field2513_A = "Active";

		public static readonly StringName field2514_a = "Speed";

		public static readonly StringName field2515_B = "_open";

		public static readonly StringName field2516_b = "_warn";

		public static readonly StringName field2517_C = "_shown";

		public static readonly StringName field2518_c = "_time";
	}

	public class Type324_B : SignalName
	{
	}

	public bool field2503_A;

	public float field2504_A;

	private float field2505_a;

	private float field2506_B;

	private float field2507_b;

	private float field2508_C;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(132f, 58f);
		base.Size = base.CustomMinimumSize;
		base.PivotOffset = new Vector2(base.Size.X * 0.5f, base.Size.Y);
	}

	public void Method2339_A()
	{
		field2506_B = 1f;
		Type1419_p.Method14089_A(this, 1.25f, 0.25f);
	}

	public override void _Process(double P_0)
	{
		float num = (float)P_0;
		field2508_C += num;
		field2505_a = Mathf.MoveToward(field2505_a, field2503_A ? 1f : 0f, num * 7f);
		field2507_b = Mathf.Lerp(field2507_b, field2504_A, Type1078_Z.Method10151_A(14f, num));
		if (field2506_B > 0f)
		{
			field2506_B = Mathf.Max(0f, field2506_B - num * 1.6f);
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		Font fontBold = Type1419_p.FontBold;
		string text = Type870_c.Method6855_b("RAPUH");
		float num = fontBold.GetStringSize(text, HorizontalAlignment.Left, -1f, 20, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 46f;
		float num2 = 30f;
		Vector2 vector = new Vector2(Mathf.Sin(field2508_C * 60f) * 5f * field2506_B, 0f);
		Rect2 rect = new Rect2(new Vector2((base.Size.X - num) * 0.5f, 0f) + vector, new Vector2(num, num2));
		Color value = Type1419_p.field13950_h.Lerp(Type1419_p.field13947_G, Mathf.Max(field2506_B, Mathf.Clamp((field2507_b - 0.8f) / 0.2f, 0f, 1f) * field2505_a));
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.09f, 0.1f, 0.13f, 0.9f).Lerp(new Color(Type1419_p.field13948_g, 0.95f), field2506_B), 13, 3, value, 6), rect);
		Vector2 vector2 = rect.Position + new Vector2(20f, num2 * 0.5f + 1f);
		DrawColoredPolygon(new Vector2[3]
		{
			vector2 + new Vector2(0f, -10f),
			vector2 + new Vector2(10f, 8f),
			vector2 + new Vector2(-10f, 8f)
		}, value.Lightened(0.15f));
		DrawLine(vector2 + new Vector2(0f, -4f), vector2 + new Vector2(0f, 2f), Type1419_p.field13953_J, 2.6f);
		DrawCircle(vector2 + new Vector2(0f, 5.2f), 1.5f, Type1419_p.field13953_J);
		float y = rect.Position.Y + num2 * 0.5f + (fontBold.GetAscent(20) - fontBold.GetDescent(20)) * 0.5f;
		DrawString(fontBold, new Vector2(rect.Position.X + 36f, y), text, HorizontalAlignment.Left, -1f, 20, value.Lightened(0.3f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		if (!(field2505_a <= 0.01f))
		{
			Rect2 rect2 = new Rect2(new Vector2((base.Size.X - 120f) * 0.5f, num2 + 7f) + vector, new Vector2(120f, 14f));
			float num3 = field2505_a;
			DrawStyleBox(Type1419_p.Method14062_A(new Color(0.06f, 0.07f, 0.09f, 0.9f * num3), 6, 2, new Color(0.26f, 0.3f, 0.36f, num3)), rect2);
			Rect2 rect3 = rect2.Grow(-3f);
			float num4 = rect3.Size.X * (2f / 3f);
			DrawRect(new Rect2(rect3.Position, new Vector2(num4, rect3.Size.Y)), new Color(Type1419_p.field13945_F.Darkened(0.35f), num3));
			DrawRect(new Rect2(rect3.Position + new Vector2(num4, 0f), new Vector2(rect3.Size.X - num4, rect3.Size.Y)), new Color(Type1419_p.field13947_G.Darkened(0.25f), num3));
			float x = rect3.Position.X + rect3.Size.X * Mathf.Clamp(field2507_b / 1.5f, 0f, 1f);
			DrawLine(new Vector2(x, rect2.Position.Y - 3f), new Vector2(x, rect2.End.Y + 3f), new Color(Type1419_p.field13953_J, num3), 7f);
			DrawLine(new Vector2(x, rect2.Position.Y - 3f), new Vector2(x, rect2.End.Y + 3f), new Color((field2507_b > 1f) ? Type1419_p.field13947_G.Lightened(0.4f) : Type1419_p.field13956_k, num3), 3.5f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type322_A.field2509_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type322_A.field2510_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type322_A.field2511_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type322_A.field2512_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type322_A.field2509_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type322_A.field2510_a && P_1.Count == 0)
		{
			Method2339_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type322_A.field2511_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type322_A.field2512_b && P_1.Count == 0)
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
		if (method == Type322_A.field2509_A)
		{
			return true;
		}
		if (method == Type322_A.field2510_a)
		{
			return true;
		}
		if (method == Type322_A.field2511_B)
		{
			return true;
		}
		if (method == Type322_A.field2512_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type323_a.field2513_A)
		{
			field2503_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type323_a.field2514_a)
		{
			field2504_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type323_a.field2515_B)
		{
			field2505_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type323_a.field2516_b)
		{
			field2506_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type323_a.field2517_C)
		{
			field2507_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type323_a.field2518_c)
		{
			field2508_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type323_a.field2513_A)
		{
			value = VariantUtils.CreateFrom(in field2503_A);
			return true;
		}
		if (name == Type323_a.field2514_a)
		{
			value = VariantUtils.CreateFrom(in field2504_A);
			return true;
		}
		if (name == Type323_a.field2515_B)
		{
			value = VariantUtils.CreateFrom(in field2505_a);
			return true;
		}
		if (name == Type323_a.field2516_b)
		{
			value = VariantUtils.CreateFrom(in field2506_B);
			return true;
		}
		if (name == Type323_a.field2517_C)
		{
			value = VariantUtils.CreateFrom(in field2507_b);
			return true;
		}
		if (name == Type323_a.field2518_c)
		{
			value = VariantUtils.CreateFrom(in field2508_C);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type323_a.field2513_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type323_a.field2514_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type323_a.field2515_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type323_a.field2516_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type323_a.field2517_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type323_a.field2518_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type323_a.field2513_A, Variant.From(in field2503_A));
		P_0.AddProperty(Type323_a.field2514_a, Variant.From(in field2504_A));
		P_0.AddProperty(Type323_a.field2515_B, Variant.From(in field2505_a));
		P_0.AddProperty(Type323_a.field2516_b, Variant.From(in field2506_B));
		P_0.AddProperty(Type323_a.field2517_C, Variant.From(in field2507_b));
		P_0.AddProperty(Type323_a.field2518_c, Variant.From(in field2508_C));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type323_a.field2513_A, out var value))
		{
			field2503_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type323_a.field2514_a, out var value2))
		{
			field2504_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type323_a.field2515_B, out var value3))
		{
			field2505_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type323_a.field2516_b, out var value4))
		{
			field2506_B = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type323_a.field2517_C, out var value5))
		{
			field2507_b = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type323_a.field2518_c, out var value6))
		{
			field2508_C = value6.As<float>();
		}
	}
}
