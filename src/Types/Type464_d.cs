using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_f;

namespace Recovered_a;

public class Type464_d : Control
{
	public class Type465_A : MethodName
	{
		public static readonly StringName field3853_A = "Detach";

		public static readonly StringName field3854_a = "_Process";

		public static readonly StringName field3855_B = "TagRect";

		public static readonly StringName field3856_b = "BadgeSize";

		public static readonly StringName field3857_C = "BadgeRect";

		public static readonly StringName field3858_c = "Badge";

		public static readonly StringName field3859_D = "TagBox";

		public static readonly StringName field3860_d = "Ring";

		public static readonly StringName field3861_E = "Tag";

		public static readonly StringName field3862_e = "_Draw";
	}

	public class Type466_a : PropertyName
	{
		public static readonly StringName field3863_A = "_game";

		public static readonly StringName field3864_a = "_time";

		public static readonly StringName field3865_B = "_badgeBox";
	}

	public class Type467_B : SignalName
	{
	}

	public const float field3844_A = 132f;

	public const float field3845_a = 30f;

	public const float field3846_B = 25f;

	private ProbeGame field3847_A;

	private float field3848_b;

	private const int field3849_A = 23;

	private StyleBoxFlat field3850_A;

	private static readonly Color field3851_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	private readonly Dictionary<(Color, float), StyleBoxFlat> field3852_A = new Dictionary<(Color, float), StyleBoxFlat>();

	public Type464_d()
		: this(null)
	{
	}

	public Type464_d(ProbeGame P_0)
	{
		field3847_A = P_0;
		base.Name = "ProbeOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	internal void Method3431_A()
	{
		field3847_A = null;
	}

	public override void _Process(double P_0)
	{
		field3848_b += (float)P_0;
		QueueRedraw();
	}

	public static Rect2 Method3433_A(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		return new Rect2(P_0 + new Vector2(P_1.X * (25f + P_2.X * 0.5f), P_1.Y * (25f + P_2.Y * 0.5f)) - P_2 * 0.5f, P_2);
	}

	public static Vector2 Method3434_A(string P_0)
	{
		return new Vector2(Type1419_p.FontHeavy.GetStringSize(P_0 ?? "", HorizontalAlignment.Left, -1f, 23, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 26f, 34f);
	}

	public static Rect2 Method3435_A(Vector2 P_0, Vector2 P_1, float P_2, Vector2 P_3)
	{
		float num = P_2 * 1.2f + 12f;
		return new Rect2(P_0 + new Vector2(P_1.X * (num + P_3.X * 0.5f), P_1.Y * (num + P_3.Y * 0.5f)) - P_3 * 0.5f, P_3);
	}

	private void Method3436_A(Rect2 P_0, string P_1, float P_2)
	{
		if (field3850_A == null)
		{
			field3850_A = Type1419_p.Method14062_A(Type1419_p.field13947_G, 10, 2, Type1419_p.field13948_g, 0, 0f, 5);
		}
		Font fontHeavy = Type1419_p.FontHeavy;
		DrawStyleBox(field3850_A, P_0);
		float x = fontHeavy.GetStringSize(P_1, HorizontalAlignment.Left, -1f, 23, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		float y = P_0.GetCenter().Y - 1.5f + (fontHeavy.GetAscent(23) - fontHeavy.GetDescent(23)) * 0.5f;
		DrawString(fontHeavy, new Vector2(P_0.GetCenter().X - x * 0.5f, y), P_1, HorizontalAlignment.Left, -1f, 23, new Color(Type1419_p.field13955_K, P_2), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	private StyleBoxFlat Method3437_A(Color P_0, float P_1)
	{
		if (!field3852_A.TryGetValue((P_0, P_1), out var value))
		{
			value = (field3852_A[(P_0, P_1)] = Type1419_p.Method14062_A(new Color(field3851_A, 0.9f * P_1), 9, 2, new Color(P_0, P_1)));
		}
		return value;
	}

	private void Method3438_A(Vector2 P_0, float P_1, Color P_2, float P_3)
	{
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 40, new Color(field3851_A, 0.75f * P_2.A), P_3 + 3.5f, antialiased: true);
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 40, P_2, P_3, antialiased: true);
	}

	private void Method3439_A(Vector2 P_0, Vector2 P_1, string P_2, string P_3, Color P_4, Color P_5, float P_6)
	{
		Font fontBold = Type1419_p.FontBold;
		float x = fontBold.GetStringSize(P_2, HorizontalAlignment.Left, -1f, 21, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		float num = (string.IsNullOrEmpty(P_3) ? 0f : (fontBold.GetStringSize(P_3, HorizontalAlignment.Left, -1f, 21, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 9f));
		Vector2 vector = new Vector2(x + num + 20f, 30f);
		Rect2 rect = Method3433_A(P_0, P_1, vector);
		DrawStyleBox(Method3437_A(P_4, P_6), rect);
		float y = rect.GetCenter().Y + (fontBold.GetAscent(21) - fontBold.GetDescent(21)) * 0.5f;
		DrawString(fontBold, new Vector2(rect.Position.X + 10f, y), P_2, HorizontalAlignment.Left, -1f, 21, new Color(Type1419_p.field13956_k, P_6), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		if (num > 0f)
		{
			DrawString(fontBold, new Vector2(rect.Position.X + 10f + x + 9f, y), P_3, HorizontalAlignment.Left, -1f, 21, new Color(P_5, P_6), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	public override void _Draw()
	{
		if (field3847_A == null || !GodotObject.IsInstanceValid(field3847_A) || field3847_A.Ctx == null)
		{
			return;
		}
		float num = 0.5f + 0.5f * Mathf.Sin(field3848_b * 5.2f);
		bool flag = field3847_A.State == ProbeGame.Stage.Play;
		if (field3847_A.GroundTouched)
		{
			Vector2 vector = field3847_A.Ctx.Method638_B(field3847_A.GroundWorld);
			Vector2 vector2 = ((Method3433_A(vector, Vector2.Left, new Vector2(64f, 30f)).Position.X < field3847_A.CardRight + 10f) ? Vector2.Down : Vector2.Left);
			Method3439_A(vector, vector2, "GND", null, new Color("#6C7686"), Type1419_p.field13956_k, 0.85f);
		}
		foreach (ProbeGame.Type450_A point in field3847_A.Points)
		{
			Vector2 vector3 = field3847_A.Method3321_a(point);
			bool flag2 = flag && field3847_A.Hover == point;
			bool flag3 = field3847_A.Measuring == point;
			float num2 = 15f;
			float num3 = 3f;
			Color color;
			if (point.field3751_C)
			{
				color = Type1419_p.field13947_G;
				num2 = 19f + 3f * num;
				num3 = 5f;
			}
			else if (point.field3748_a || point.field3750_b)
			{
				color = new Color(Type1419_p.field13945_F, 0.9f);
			}
			else if (point.field3749_B)
			{
				color = new Color(Type1419_p.field13956_k, 0.9f);
			}
			else
			{
				color = new Color(Type1419_p.field13943_E, 0.65f + 0.35f * num);
				num2 = 15f + 3f * num;
			}
			if (flag2)
			{
				num2 += 4f;
				num3 = 4f;
				DrawCircle(vector3, num2, new Color(color, 0.22f));
			}
			Method3438_A(vector3, num2, color, num3);
			if (point.field3751_C)
			{
				float num4 = 8f;
				DrawLine(vector3 + new Vector2(0f - num4, 0f - num4), vector3 + new Vector2(num4, num4), Type1419_p.field13947_G, 5f, antialiased: true);
				DrawLine(vector3 + new Vector2(num4, 0f - num4), vector3 + new Vector2(0f - num4, num4), Type1419_p.field13947_G, 5f, antialiased: true);
			}
			if (flag3)
			{
				float radius = num2 + 11f;
				DrawArc(vector3, radius, 0f, (float)Math.PI * 2f, 40, new Color(field3851_A, 0.8f), 9f, antialiased: true);
				DrawArc(vector3, radius, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Clamp(field3847_A.Settle01, 0f, 1f), 40, Type1419_p.field13945_F, 5.5f, antialiased: true);
			}
			if (point.field3753_b > 0f && !flag3)
			{
				DrawArc(vector3, num2 + 6f + 16f * (1f - point.field3753_b), 0f, (float)Math.PI * 2f, 40, new Color(color, 0.8f * point.field3753_b), 3f, antialiased: true);
			}
			string text = null;
			Color color2 = new Color("#56606E");
			Color color3 = Type1419_p.field13943_E;
			if (point.field3751_C)
			{
				text = ProbeGame.Method3323_A(point.field3746_B) + " V";
				color2 = Type1419_p.field13947_G;
				color3 = new Color("#FF8A80");
			}
			else if (point.field3749_B)
			{
				text = ProbeGame.Method3323_A(point.field3746_B) + " V";
				if (point.field3750_b || point.field3748_a)
				{
					color2 = Type1419_p.field13946_f;
					color3 = new Color("#9BE28F");
				}
				else if (field3847_A.Selected == point)
				{
					color2 = Type1419_p.field13943_E;
				}
			}
			else if (point.field3748_a)
			{
				text = Type870_c.Method6861_a("uji", "AMAN");
				color2 = Type1419_p.field13946_f;
				color3 = new Color("#9BE28F");
			}
			else if (flag2)
			{
				color2 = Type1419_p.field13943_E;
			}
			Method3439_A(vector3, point.field3752_A, point.field3741_A, text, color2, color3, 1f);
		}
		Vector3? culpritWorld = field3847_A.CulpritWorld;
		if (culpritWorld.HasValue)
		{
			Vector3 valueOrDefault = culpritWorld.GetValueOrDefault();
			if (!string.IsNullOrEmpty(field3847_A.CulpritText))
			{
				Vector2 vector4 = field3847_A.Ctx.Method638_B(valueOrDefault);
				float num5 = field3847_A.CulpritRadius * field3847_A.Ctx.Method640_C(valueOrDefault);
				Method3436_A(Method3435_A(vector4, field3847_A.CulpritDir, num5, Method3434_A(field3847_A.CulpritText)), field3847_A.CulpritText, 1f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type465_A.field3853_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type465_A.field3854_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3855_B, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3856_b, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3857_C, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "ringPx", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3858_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "rect", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3859_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StyleBoxFlat"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "border", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3860_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3861_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "border", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "valueColor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type465_A.field3862_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type465_A.field3853_A && P_1.Count == 0)
		{
			Method3431_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type465_A.field3854_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type465_A.field3855_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method3433_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type465_A.field3856_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3434_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type465_A.field3857_C && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method3435_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Vector2>(in P_1[3])));
			return true;
		}
		if (method == Type465_A.field3858_c && P_1.Count == 3)
		{
			Method3436_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type465_A.field3859_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method3437_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type465_A.field3860_d && P_1.Count == 4)
		{
			Method3438_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type465_A.field3861_E && P_1.Count == 7)
		{
			Method3439_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]), VariantUtils.ConvertTo<Color>(in P_1[5]), VariantUtils.ConvertTo<float>(in P_1[6]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type465_A.field3862_e && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3443_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type465_A.field3855_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method3433_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type465_A.field3856_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3434_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type465_A.field3857_C && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method3435_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Vector2>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type465_A.field3853_A)
		{
			return true;
		}
		if (method == Type465_A.field3854_a)
		{
			return true;
		}
		if (method == Type465_A.field3855_B)
		{
			return true;
		}
		if (method == Type465_A.field3856_b)
		{
			return true;
		}
		if (method == Type465_A.field3857_C)
		{
			return true;
		}
		if (method == Type465_A.field3858_c)
		{
			return true;
		}
		if (method == Type465_A.field3859_D)
		{
			return true;
		}
		if (method == Type465_A.field3860_d)
		{
			return true;
		}
		if (method == Type465_A.field3861_E)
		{
			return true;
		}
		if (method == Type465_A.field3862_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type466_a.field3863_A)
		{
			field3847_A = VariantUtils.ConvertTo<ProbeGame>(in value);
			return true;
		}
		if (name == Type466_a.field3864_a)
		{
			field3848_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type466_a.field3865_B)
		{
			field3850_A = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type466_a.field3863_A)
		{
			value = VariantUtils.CreateFrom(in field3847_A);
			return true;
		}
		if (name == Type466_a.field3864_a)
		{
			value = VariantUtils.CreateFrom(in field3848_b);
			return true;
		}
		if (name == Type466_a.field3865_B)
		{
			value = VariantUtils.CreateFrom(in field3850_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type466_a.field3863_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type466_a.field3864_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type466_a.field3865_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type466_a.field3863_A, Variant.From(in field3847_A));
		P_0.AddProperty(Type466_a.field3864_a, Variant.From(in field3848_b));
		P_0.AddProperty(Type466_a.field3865_B, Variant.From(in field3850_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type466_a.field3863_A, out var value))
		{
			field3847_A = value.As<ProbeGame>();
		}
		if (P_0.TryGetProperty(Type466_a.field3864_a, out var value2))
		{
			field3848_b = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type466_a.field3865_B, out var value3))
		{
			field3850_A = value3.As<StyleBoxFlat>();
		}
	}
}
