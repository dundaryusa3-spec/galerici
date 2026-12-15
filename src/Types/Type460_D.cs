using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_f;

namespace Recovered_a;

public class Type460_D : Control
{
	public class Type461_A : MethodName
	{
		public static readonly StringName field3839_A = "Detach";

		public static readonly StringName field3840_a = "_Process";

		public static readonly StringName field3841_B = "Text";

		public static readonly StringName field3842_b = "_Draw";
	}

	public class Type462_a : PropertyName
	{
		public static readonly StringName field3843_A = "_game";
	}

	public class Type463_B : SignalName
	{
	}

	private ProbeGame field3835_A;

	private const float field3836_A = 28f;

	private const float field3837_a = 44f;

	private const float field3838_B = 6f;

	public Type460_D()
		: this(null)
	{
	}

	public Type460_D(ProbeGame P_0)
	{
		field3835_A = P_0;
		base.MouseFilter = MouseFilterEnum.Ignore;
		int num = P_0?.Points.Count ?? 6;
		base.CustomMinimumSize = new Vector2(0f, 28f + (float)num * 44f + (float)(num - 1) * 6f);
	}

	internal void Method3412_A()
	{
		field3835_A = null;
	}

	public override void _Process(double P_0)
	{
		if (field3835_A == null)
		{
			return;
		}
		foreach (ProbeGame.Type450_A point in field3835_A.Points)
		{
			if (point.field3753_b > 0f)
			{
				QueueRedraw();
				break;
			}
		}
	}

	private void Method3414_A(Font P_0, string P_1, float P_2, float P_3, int P_4, Color P_5, bool P_6 = false)
	{
		float x = P_0.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		float y = P_3 + (P_0.GetAscent(P_4) - P_0.GetDescent(P_4)) * 0.5f;
		DrawString(P_0, new Vector2(P_6 ? (P_2 - x) : P_2, y), P_1, HorizontalAlignment.Left, -1f, P_4, P_5, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		if (field3835_A == null)
		{
			return;
		}
		float x = base.Size.X;
		float num = 16f;
		float num2 = x * 0.27f;
		float num3 = x * 0.53f;
		float num4 = x - 14f;
		Method3414_A(Type1419_p.FontBold, Type870_c.Method6855_b("Titik"), num, 12.599999f, 21, Type1419_p.field13940_c);
		Method3414_A(Type1419_p.FontBold, "Normal", num2, 12.599999f, 21, Type1419_p.field13940_c);
		Method3414_A(Type1419_p.FontBold, Type870_c.Method6855_b("Terukur"), num3, 12.599999f, 21, Type1419_p.field13940_c);
		float num5 = 28f;
		foreach (ProbeGame.Type450_A point in field3835_A.Points)
		{
			Rect2 rect = new Rect2(0f, num5, x, 44f);
			bool flag = field3835_A.Selected == point && field3835_A.State == ProbeGame.Stage.Play;
			Color color = Type1419_p.field13936_a;
			Color value = Type1419_p.field13938_b;
			Color color2 = Type1419_p.field13939_C;
			if (point.field3751_C)
			{
				color = Type1419_p.field13947_G;
				value = Type1419_p.field13948_g;
				color2 = Type1419_p.field13955_K;
			}
			else if (point.field3748_a || point.field3750_b)
			{
				color = new Color("#DCEBC6");
				value = (flag ? Type1419_p.field13944_e : new Color("#A9C48A"));
			}
			else if (flag)
			{
				color = Type1419_p.field13943_E;
				value = Type1419_p.field13944_e;
			}
			StyleBoxFlat styleBox = Type1419_p.Method14062_A(color, 10, 0, value, 0, 0f, 4);
			DrawStyleBox(styleBox, rect);
			if (point.field3753_b > 0f)
			{
				DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, 0.55f * point.field3753_b), 10), rect);
			}
			float num6 = num5 + 22f - 2f;
			Method3414_A(Type1419_p.FontBold, point.field3741_A, num, num6, 29, color2);
			Method3414_A(Type1419_p.FontRegular, ProbeGame.Method3324_a(point.field3744_A), num2, num6, 29, color2);
			if (point.field3749_B)
			{
				Method3414_A(Type1419_p.FontBold, ProbeGame.Method3323_A(point.field3746_B) + " V", num3, num6, 29, color2);
				if (point.field3751_C)
				{
					Method3414_A(Type1419_p.FontHeavy, Type870_c.Method6861_a("uji", "RUSAK"), num4, num6, 24, Type1419_p.field13955_K, true);
				}
				else if (point.field3750_b || point.field3748_a)
				{
					Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(num4 - 26f, num6 - 12f, 24f, 24f), Type1419_p.field13946_f);
				}
				else if (field3835_A.MeterLevel >= 2)
				{
					Method3414_A(Type1419_p.FontBold, ProbeGame.Method3325_B(point.Deviation), num4, num6, 24, flag ? Type1419_p.field13939_C : Type1419_p.field13940_c, true);
				}
			}
			else if (point.field3748_a)
			{
				Method3414_A(Type1419_p.FontBold, Type870_c.Method6861_a("uji", "AMAN"), num3, num6, 26, Type1419_p.field13946_f);
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(num4 - 26f, num6 - 12f, 24f, 24f), Type1419_p.field13946_f);
			}
			else if (field3835_A.Measuring == point)
			{
				Method3414_A(Type1419_p.FontRegular, Type870_c.Method6855_b("mengukur..."), num3, num6, 25, Type1419_p.field13940_c);
			}
			else
			{
				Method3414_A(Type1419_p.FontRegular, "?", num3, num6, 29, new Color(color2, 0.45f));
			}
			num5 += 50f;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type461_A.field3839_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type461_A.field3840_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type461_A.field3841_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "font", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Font"), exported: false),
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "centreY", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "right", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type461_A.field3842_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type461_A.field3839_A && P_1.Count == 0)
		{
			Method3412_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type461_A.field3840_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type461_A.field3841_B && P_1.Count == 7)
		{
			Method3414_A(VariantUtils.ConvertTo<Font>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]), VariantUtils.ConvertTo<Color>(in P_1[5]), VariantUtils.ConvertTo<bool>(in P_1[6]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type461_A.field3842_b && P_1.Count == 0)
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
		if (method == Type461_A.field3839_A)
		{
			return true;
		}
		if (method == Type461_A.field3840_a)
		{
			return true;
		}
		if (method == Type461_A.field3841_B)
		{
			return true;
		}
		if (method == Type461_A.field3842_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type462_a.field3843_A)
		{
			field3835_A = VariantUtils.ConvertTo<ProbeGame>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type462_a.field3843_A)
		{
			value = VariantUtils.CreateFrom(in field3835_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type462_a.field3843_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type462_a.field3843_A, Variant.From(in field3835_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type462_a.field3843_A, out var value))
		{
			field3835_A = value.As<ProbeGame>();
		}
	}
}
