using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_G;
using Recovered_c;

namespace Recovered_a;

public class Type530_H : Control
{
	public class Type531_A : MethodName
	{
		public static readonly StringName field4754_A = "Detach";

		public static readonly StringName field4755_a = "RowRect";

		public static readonly StringName field4756_B = "_Process";

		public static readonly StringName field4757_b = "Text";

		public static readonly StringName field4758_C = "_Draw";
	}

	public class Type532_a : PropertyName
	{
		public static readonly StringName field4759_A = "_game";
	}

	public class Type533_B : SignalName
	{
	}

	private ScopeGame field4750_A;

	private const float field4751_A = 28f;

	private const float field4752_a = 42f;

	private const float field4753_B = 5f;

	public Type530_H()
		: this(null)
	{
	}

	public Type530_H(ScopeGame P_0)
	{
		field4750_A = P_0;
		base.MouseFilter = MouseFilterEnum.Ignore;
		int num = P_0?.Points.Count ?? 4;
		base.CustomMinimumSize = new Vector2(0f, 28f + (float)num * 42f + (float)(num - 1) * 5f);
	}

	internal void Method3970_A()
	{
		field4750_A = null;
	}

	public Rect2 Method3971_A(int P_0)
	{
		return new Rect2(0f, 28f + (float)P_0 * 47f, base.Size.X, 42f);
	}

	public override void _Process(double P_0)
	{
		if (field4750_A == null)
		{
			return;
		}
		foreach (ScopeGame.Type521_C point in field4750_A.Points)
		{
			if (point.field4655_A > 0f)
			{
				QueueRedraw();
				break;
			}
		}
	}

	private void Method3973_A(Font P_0, string P_1, float P_2, float P_3, int P_4, Color P_5, bool P_6 = false)
	{
		float x = P_0.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		float y = P_3 + (P_0.GetAscent(P_4) - P_0.GetDescent(P_4)) * 0.5f;
		DrawString(P_0, new Vector2(P_6 ? (P_2 - x) : P_2, y), P_1, HorizontalAlignment.Left, -1f, P_4, P_5, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		if (field4750_A == null)
		{
			return;
		}
		float x = base.Size.X;
		float num = 16f;
		float num2 = x * 0.27f;
		float width = x * 0.36f;
		float num3 = x - 14f;
		Method3973_A(Type1419_p.FontBold, Type870_c.Method6855_b("Titik"), num, 12.599999f, 21, Type1419_p.field13940_c);
		Method3973_A(Type1419_p.FontBold, Type870_c.Method6855_b("Bentuk normal"), num2, 12.599999f, 21, Type1419_p.field13940_c);
		Method3973_A(Type1419_p.FontBold, field4750_A.Verdicts ? Type870_c.Method6855_b("Hasil") : Type870_c.Method6855_b("Dilihat"), num3, 12.599999f, 21, Type1419_p.field13940_c, true);
		for (int i = 0; i < field4750_A.Points.Count; i++)
		{
			ScopeGame.Type521_C type521_C = field4750_A.Points[i];
			Rect2 rect = Method3971_A(i);
			bool flag = field4750_A.Selected == type521_C && field4750_A.State == ScopeGame.Stage.Play;
			Color color = Type1419_p.field13936_a;
			Color value = Type1419_p.field13938_b;
			Color color2 = Type1419_p.field13939_C;
			if (type521_C.field4653_C)
			{
				color = Type1419_p.field13947_G;
				value = Type1419_p.field13948_g;
				color2 = Type1419_p.field13955_K;
			}
			else if (type521_C.field4652_b)
			{
				color = new Color("#DCEBC6");
				value = (flag ? Type1419_p.field13944_e : new Color("#A9C48A"));
			}
			else if (flag)
			{
				color = Type1419_p.field13943_E;
				value = Type1419_p.field13944_e;
			}
			DrawStyleBox(Type1419_p.Method14062_A(color, 10, 0, value, 0, 0f, 4), rect);
			if (type521_C.field4655_A > 0f)
			{
				DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, 0.55f * type521_C.field4655_A), 10), rect);
			}
			float num4 = rect.Position.Y + 21f - 2f;
			Method3973_A(Type1419_p.FontBold, type521_C.field4646_A, num, num4, 29, color2);
			ScopeGame.Method3920_A(this, new Rect2(num2, rect.Position.Y + 6f, width, 26f), field4750_A.Shape, new Color(color2, 0.9f), 2.5f);
			if (type521_C.field4653_C)
			{
				Method3973_A(Type1419_p.FontHeavy, Type870_c.Method6861_a("uji", "RUSAK"), num3, num4, 24, Type1419_p.field13955_K, true);
			}
			else if (type521_C.field4652_b)
			{
				Method3973_A(Type1419_p.FontBold, Type870_c.Method6861_a("uji", "bukan"), num3, num4, 22, Type1419_p.field13946_f, true);
			}
			else if (type521_C.field4651_B && field4750_A.Verdicts)
			{
				Method3973_A(Type1419_p.FontHeavy, type521_C.field4649_A ? Type870_c.Method6855_b("BEDA") : Type870_c.Method6855_b("SAMA"), num3, num4, 23, flag ? Type1419_p.field13939_C : (type521_C.field4649_A ? Type1419_p.field13948_g : Type1419_p.field13946_f), true);
			}
			else if (type521_C.field4651_B)
			{
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(num3 - 26f, num4 - 12f, 24f, 24f), Type1419_p.field13939_C);
			}
			else
			{
				Method3973_A(Type1419_p.FontRegular, flag ? "..." : "?", num3, num4, 27, new Color(color2, 0.5f), true);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type531_A.field4754_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type531_A.field4755_a, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type531_A.field4756_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type531_A.field4757_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "font", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Font"), exported: false),
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "centreY", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "right", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type531_A.field4758_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type531_A.field4754_A && P_1.Count == 0)
		{
			Method3970_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type531_A.field4755_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method3971_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type531_A.field4756_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type531_A.field4757_b && P_1.Count == 7)
		{
			Method3973_A(VariantUtils.ConvertTo<Font>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]), VariantUtils.ConvertTo<Color>(in P_1[5]), VariantUtils.ConvertTo<bool>(in P_1[6]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type531_A.field4758_C && P_1.Count == 0)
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
		if (method == Type531_A.field4754_A)
		{
			return true;
		}
		if (method == Type531_A.field4755_a)
		{
			return true;
		}
		if (method == Type531_A.field4756_B)
		{
			return true;
		}
		if (method == Type531_A.field4757_b)
		{
			return true;
		}
		if (method == Type531_A.field4758_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type532_a.field4759_A)
		{
			field4750_A = VariantUtils.ConvertTo<ScopeGame>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type532_a.field4759_A)
		{
			value = VariantUtils.CreateFrom(in field4750_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type532_a.field4759_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type532_a.field4759_A, Variant.From(in field4750_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type532_a.field4759_A, out var value))
		{
			field4750_A = value.As<ScopeGame>();
		}
	}
}
