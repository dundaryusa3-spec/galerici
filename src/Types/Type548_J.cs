using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_G;
using Recovered_c;

namespace Recovered_a;

public class Type548_J : Control
{
	public class Type549_A : MethodName
	{
		public static readonly StringName field4829_A = "Detach";

		public static readonly StringName field4830_a = "_Process";

		public static readonly StringName field4831_B = "TagRect";

		public static readonly StringName field4832_b = "Ring";

		public static readonly StringName field4833_C = "Tag";

		public static readonly StringName field4834_c = "_Draw";
	}

	public class Type550_a : PropertyName
	{
		public static readonly StringName field4835_A = "_game";

		public static readonly StringName field4836_a = "_time";

		public static readonly StringName field4837_B = "_badgeBox";
	}

	public class Type551_B : SignalName
	{
	}

	public const float field4821_A = 96f;

	public const float field4822_a = 30f;

	public const float field4823_B = 25f;

	private ScopeGame field4824_A;

	private float field4825_b;

	private static readonly Color field4826_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	private StyleBoxFlat field4827_A;

	private readonly Dictionary<Color, StyleBoxFlat> field4828_A = new Dictionary<Color, StyleBoxFlat>();

	public Type548_J()
		: this(null)
	{
	}

	public Type548_J(ScopeGame P_0)
	{
		field4824_A = P_0;
		base.Name = "ScopeOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	internal void Method4073_A()
	{
		field4824_A = null;
	}

	public override void _Process(double P_0)
	{
		field4825_b += (float)P_0;
		QueueRedraw();
	}

	public static Rect2 Method4075_A(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		return new Rect2(P_0 + new Vector2(P_1.X * (25f + P_2.X * 0.5f), P_1.Y * (25f + P_2.Y * 0.5f)) - P_2 * 0.5f, P_2);
	}

	private void Method4076_A(Vector2 P_0, float P_1, Color P_2, float P_3)
	{
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 40, new Color(field4826_A, 0.75f * P_2.A), P_3 + 3.5f, antialiased: true);
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 40, P_2, P_3, antialiased: true);
	}

	private void Method4077_A(Vector2 P_0, Vector2 P_1, string P_2, bool P_3, Color P_4)
	{
		Font fontBold = Type1419_p.FontBold;
		float x = fontBold.GetStringSize(P_2, HorizontalAlignment.Left, -1f, 21, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		Vector2 vector = new Vector2(x + 20f + (float)(P_3 ? 24 : 0), 30f);
		Rect2 rect = Method4075_A(P_0, P_1, vector);
		if (!field4828_A.TryGetValue(P_4, out var value))
		{
			value = (field4828_A[P_4] = Type1419_p.Method14062_A(new Color(field4826_A, 0.9f), 9, 2, P_4));
		}
		DrawStyleBox(value, rect);
		float y = rect.GetCenter().Y + (fontBold.GetAscent(21) - fontBold.GetDescent(21)) * 0.5f;
		DrawString(fontBold, new Vector2(rect.Position.X + 10f, y), P_2, HorizontalAlignment.Left, -1f, 21, Type1419_p.field13956_k, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		if (P_3)
		{
			Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(rect.End.X - 28f, rect.GetCenter().Y - 10f, 20f, 20f), new Color("#9BE28F"));
		}
	}

	public override void _Draw()
	{
		if (field4824_A == null || !GodotObject.IsInstanceValid(field4824_A) || field4824_A.Ctx == null)
		{
			return;
		}
		float num = 0.5f + 0.5f * Mathf.Sin(field4825_b * 5.2f);
		bool flag = field4824_A.State == ScopeGame.Stage.Play;
		if (field4824_A.GroundTouched)
		{
			Method4077_A(field4824_A.Ctx.Method638_B(field4824_A.GroundWorld), Vector2.Down, "GND", false, new Color("#6C7686"));
		}
		foreach (ScopeGame.Type521_C point in field4824_A.Points)
		{
			Vector2 vector = field4824_A.Method3882_a(point);
			bool flag2 = flag && field4824_A.Hover == point;
			bool flag3 = field4824_A.Selected == point;
			float num2 = 15f;
			float num3 = 3f;
			Color color;
			if (point.field4653_C)
			{
				color = Type1419_p.field13947_G;
				num2 = 19f + 3f * num;
				num3 = 5f;
			}
			else if (point.field4652_b)
			{
				color = new Color(Type1419_p.field13945_F, 0.9f);
			}
			else if (point.field4651_B)
			{
				color = new Color(Type1419_p.field13956_k, 0.9f);
			}
			else
			{
				color = new Color(Type1419_p.field13943_E, 0.65f + 0.35f * num);
				num2 = 15f + 3f * num;
			}
			if (flag3 && !point.field4653_C)
			{
				num2 += 2f;
				num3 = 4.5f;
			}
			if (flag2)
			{
				num2 += 4f;
				num3 = 4f;
				DrawCircle(vector, num2, new Color(color, 0.22f));
			}
			Method4076_A(vector, num2, color, num3);
			if (point.field4653_C)
			{
				float num4 = 8f;
				DrawLine(vector + new Vector2(0f - num4, 0f - num4), vector + new Vector2(num4, num4), Type1419_p.field13947_G, 5f, antialiased: true);
				DrawLine(vector + new Vector2(num4, 0f - num4), vector + new Vector2(0f - num4, num4), Type1419_p.field13947_G, 5f, antialiased: true);
			}
			if (flag3 && flag && !point.field4651_B && field4824_A.Settle01 > 0f)
			{
				float radius = num2 + 11f;
				DrawArc(vector, radius, 0f, (float)Math.PI * 2f, 40, new Color(field4826_A, 0.8f), 9f, antialiased: true);
				DrawArc(vector, radius, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Clamp(field4824_A.Settle01, 0f, 1f), 40, Type1419_p.field13945_F, 5.5f, antialiased: true);
			}
			if (point.field4655_A > 0f)
			{
				DrawArc(vector, num2 + 6f + 16f * (1f - point.field4655_A), 0f, (float)Math.PI * 2f, 40, new Color(color, 0.8f * point.field4655_A), 3f, antialiased: true);
			}
			Color color2 = (point.field4653_C ? Type1419_p.field13947_G : (point.field4652_b ? Type1419_p.field13946_f : ((flag3 || flag2) ? Type1419_p.field13943_E : new Color("#56606E"))));
			Method4077_A(vector, point.field4654_A, point.field4646_A, point.field4651_B && !point.field4653_C, color2);
		}
		Vector3? culpritWorld = field4824_A.CulpritWorld;
		if (!culpritWorld.HasValue)
		{
			return;
		}
		Vector3 valueOrDefault = culpritWorld.GetValueOrDefault();
		if (!string.IsNullOrEmpty(field4824_A.CulpritText))
		{
			Vector2 vector2 = field4824_A.Ctx.Method638_B(valueOrDefault);
			float num5 = field4824_A.CulpritRadius * field4824_A.Ctx.Method640_C(valueOrDefault);
			Font fontHeavy = Type1419_p.FontHeavy;
			Vector2 size = new Vector2(fontHeavy.GetStringSize(field4824_A.CulpritText, HorizontalAlignment.Left, -1f, 23, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 26f, 34f);
			Rect2 rect = new Rect2(new Vector2(vector2.X - size.X * 0.5f, vector2.Y - num5 * 1.2f - 12f - size.Y), size);
			if (field4827_A == null)
			{
				field4827_A = Type1419_p.Method14062_A(Type1419_p.field13947_G, 10, 2, Type1419_p.field13948_g, 0, 0f, 5);
			}
			DrawStyleBox(field4827_A, rect);
			float y = rect.GetCenter().Y - 1.5f + (fontHeavy.GetAscent(23) - fontHeavy.GetDescent(23)) * 0.5f;
			DrawString(fontHeavy, new Vector2(rect.Position.X + 13f, y), field4824_A.CulpritText, HorizontalAlignment.Left, -1f, 23, Type1419_p.field13955_K, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type549_A.field4829_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type549_A.field4830_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type549_A.field4831_B, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type549_A.field4832_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type549_A.field4833_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "tick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "border", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type549_A.field4834_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type549_A.field4829_A && P_1.Count == 0)
		{
			Method4073_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type549_A.field4830_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type549_A.field4831_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method4075_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type549_A.field4832_b && P_1.Count == 4)
		{
			Method4076_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type549_A.field4833_C && P_1.Count == 5)
		{
			Method4077_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type549_A.field4834_c && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4081_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type549_A.field4831_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method4075_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type549_A.field4829_A)
		{
			return true;
		}
		if (method == Type549_A.field4830_a)
		{
			return true;
		}
		if (method == Type549_A.field4831_B)
		{
			return true;
		}
		if (method == Type549_A.field4832_b)
		{
			return true;
		}
		if (method == Type549_A.field4833_C)
		{
			return true;
		}
		if (method == Type549_A.field4834_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type550_a.field4835_A)
		{
			field4824_A = VariantUtils.ConvertTo<ScopeGame>(in value);
			return true;
		}
		if (name == Type550_a.field4836_a)
		{
			field4825_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type550_a.field4837_B)
		{
			field4827_A = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type550_a.field4835_A)
		{
			value = VariantUtils.CreateFrom(in field4824_A);
			return true;
		}
		if (name == Type550_a.field4836_a)
		{
			value = VariantUtils.CreateFrom(in field4825_b);
			return true;
		}
		if (name == Type550_a.field4837_B)
		{
			value = VariantUtils.CreateFrom(in field4827_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type550_a.field4835_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type550_a.field4836_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type550_a.field4837_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type550_a.field4835_A, Variant.From(in field4824_A));
		P_0.AddProperty(Type550_a.field4836_a, Variant.From(in field4825_b));
		P_0.AddProperty(Type550_a.field4837_B, Variant.From(in field4827_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type550_a.field4835_A, out var value))
		{
			field4824_A = value.As<ScopeGame>();
		}
		if (P_0.TryGetProperty(Type550_a.field4836_a, out var value2))
		{
			field4825_b = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type550_a.field4837_B, out var value3))
		{
			field4827_A = value3.As<StyleBoxFlat>();
		}
	}
}
