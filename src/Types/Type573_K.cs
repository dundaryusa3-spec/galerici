using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type573_K : Control
{
	public enum Mode
	{
		Hidden,
		Preview,
		Live
	}

	public class Type575_a : MethodName
	{
		public static readonly StringName field5110_A = "_Ready";

		public static readonly StringName field5111_a = "Configure";

		public static readonly StringName field5112_B = "SetMode";

		public static readonly StringName field5113_b = "Hit";

		public static readonly StringName field5114_C = "Miss";

		public static readonly StringName field5115_c = "_Process";

		public static readonly StringName field5116_D = "Text";

		public static readonly StringName field5117_d = "_Draw";
	}

	public class Type576_B : PropertyName
	{
		public static readonly StringName field5118_A = "Shown";

		public static readonly StringName field5119_a = "Value";

		public static readonly StringName field5120_B = "Off";

		public static readonly StringName field5121_b = "From";

		public static readonly StringName field5122_C = "To";

		public static readonly StringName field5123_c = "CoreFrac";

		public static readonly StringName field5124_D = "_value";

		public static readonly StringName field5125_d = "_alpha";

		public static readonly StringName field5126_E = "_flash";

		public static readonly StringName field5127_e = "_miss";

		public static readonly StringName field5128_F = "_linger";

		public static readonly StringName field5129_f = "_time";

		public static readonly StringName field5130_G = "_flashPerfect";

		public static readonly StringName field5131_g = "_missEarly";

		public static readonly StringName field5132_H = "_slips";

		public static readonly StringName field5133_h = "_mode";
	}

	public class Type577_b : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type578_C
	{
		public Type573_K field5134_A;

		public float field5135_A;

		public float field5136_a;

		public float field5137_B;

		public float field5138_b;
	}

	private const float field5087_A = 0.88f;

	public bool field5088_A;

	public const float field5089_a = 304f;

	public const float field5090_B = 38f;

	public const float field5091_b = 30f;

	public const float field5092_C = 30f;

	public float field5093_c = 0.6f;

	public float field5094_D = 0.75f;

	public float field5095_d = 1f / 3f;

	private float field5096_E;

	private float field5097_e;

	private float field5098_F;

	private float field5099_f;

	private float field5100_G;

	private float field5101_g;

	private bool field5102_a;

	private bool field5103_B;

	private int field5104_A;

	private Mode field5105_A;

	public bool Shown
	{
		get
		{
			if (!field5088_A)
			{
				if (field5105_A == Mode.Hidden)
				{
					return field5100_G > 0f;
				}
				return true;
			}
			return false;
		}
	}

	public float Value
	{
		get
		{
			return field5096_E;
		}
		set
		{
			field5096_E = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(304f, 38f);
		base.Size = base.CustomMinimumSize;
		base.PivotOffset = base.Size / 2f;
		base.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	public void Method4248_A(float P_0, float P_1, float P_2, int P_3)
	{
		field5093_c = P_0;
		field5094_D = P_1;
		field5095_d = P_2;
		field5104_A = P_3;
		QueueRedraw();
	}

	public void Method4249_A(Mode P_0)
	{
		field5105_A = P_0;
		if (P_0 != Mode.Hidden)
		{
			field5100_G = 0f;
		}
		QueueRedraw();
	}

	public void Method4250_A(bool P_0)
	{
		field5098_F = 1f;
		field5102_a = P_0;
		field5100_G = 0.34f;
		field5105_A = Mode.Hidden;
		QueueRedraw();
	}

	public void Method4251_A(int P_0, bool P_1, bool P_2 = false)
	{
		field5104_A = P_0;
		field5099_f = 1f;
		field5103_B = P_1;
		field5100_G = (P_2 ? 0.45f : 0.3f);
		field5105_A = ((!P_2) ? Mode.Preview : Mode.Hidden);
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		if (field5088_A)
		{
			if (base.Visible)
			{
				base.Visible = false;
			}
			return;
		}
		float num = (float)P_0;
		field5101_g += num;
		if (field5100_G > 0f)
		{
			field5100_G -= num;
		}
		float num2 = ((field5105_A == Mode.Live || field5100_G > 0f) ? 1f : ((field5105_A == Mode.Preview) ? 0.88f : 0f));
		float num3 = Mathf.MoveToward(field5097_e, num2, num * ((num2 > field5097_e) ? 9f : 6f));
		bool flag = field5098_F > 0f || field5099_f > 0f;
		if (field5098_F > 0f)
		{
			field5098_F = Mathf.Max(0f, field5098_F - num * 3.4f);
		}
		if (field5099_f > 0f)
		{
			field5099_f = Mathf.Max(0f, field5099_f - num * 3f);
		}
		if (!Mathf.IsEqualApprox(num3, field5097_e) || flag)
		{
			field5097_e = num3;
			base.Modulate = new Color(1f, 1f, 1f, num3);
			float num4 = 0.88f + 0.12f * Mathf.Clamp(num3 / 0.88f, 0f, 1f);
			base.Scale = new Vector2(num4, num4);
			QueueRedraw();
		}
		base.Visible = field5097_e > 0.004f;
	}

	private void Method4253_A(string P_0, float P_1, float P_2, int P_3, Color P_4)
	{
		Font fontBold = Type1419_p.FontBold;
		Vector2 pos = new Vector2(P_1 - fontBold.GetStringSize(P_0, HorizontalAlignment.Left, -1f, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X * 0.5f, P_2);
		DrawStringOutline(fontBold, pos, P_0, HorizontalAlignment.Left, -1f, P_3, 7, new Color(0.08f, 0.08f, 0.1f, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontBold, pos, P_0, HorizontalAlignment.Left, -1f, P_3, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		Type578_C type578_C = default(Type578_C);
		type578_C.field5134_A = this;
		Vector2 position = new Vector2(Mathf.Sin(field5101_g * 62f) * 7f * field5099_f, 0f);
		Rect2 rect = new Rect2(position, base.Size);
		DrawStyleBox(rect: new Rect2(position, base.Size + new Vector2(30f, 30f)), styleBox: Type1419_p.Method14062_A(new Color(0.07f, 0.08f, 0.11f, 0.9f), 11, 3, new Color(0.26f, 0.3f, 0.36f, 0.95f), 6));
		Rect2 rect2 = rect.Grow(-6f);
		type578_C.field5135_A = rect2.Position.X;
		type578_C.field5136_a = rect2.Size.X;
		type578_C.field5137_B = rect2.Position.Y;
		type578_C.field5138_b = rect2.Size.Y;
		float num = (field5093_c + field5094_D) * 0.5f;
		float num2 = (field5094_D - field5093_c) * 0.5f * Mathf.Clamp(field5095_d, 0f, 1f);
		Method4264_A(0f, field5093_c, Type1419_p.field13943_E.Darkened(0.66f), Type1419_p.field13943_E.Darkened(0.06f), ref type578_C);
		Method4264_A(field5093_c, field5094_D, Type1419_p.field13945_F.Darkened(0.2f), Type1419_p.field13945_F.Lightened(0.1f), ref type578_C);
		Method4264_A(num - num2, num + num2, Type1419_p.field13945_F.Lightened(0.36f), Type1419_p.field13945_F.Lightened(0.56f), ref type578_C);
		Method4264_A(field5094_D, 1f, Type1419_p.field13947_G.Darkened(0.42f), Type1419_p.field13947_G.Lightened(0.08f), ref type578_C);
		float[] array = new float[2] { field5093_c, field5094_D };
		foreach (float num3 in array)
		{
			DrawLine(new Vector2(type578_C.field5135_A + type578_C.field5136_a * num3, type578_C.field5137_B), new Vector2(type578_C.field5135_A + type578_C.field5136_a * num3, type578_C.field5137_B + type578_C.field5138_b), new Color(Type1419_p.field13956_k, 0.8f), 2f);
		}
		if (field5096_E > 0.002f)
		{
			DrawRect(new Rect2(type578_C.field5135_A, type578_C.field5137_B, type578_C.field5136_a * field5096_E, 4f), new Color(1f, 1f, 1f, 0.28f));
		}
		if (field5099_f > 0f)
		{
			DrawRect(rect2, new Color(field5103_B ? Type1419_p.field13943_E : Type1419_p.field13947_G, 0.5f * field5099_f));
		}
		if (field5098_F > 0f)
		{
			DrawRect(rect2, new Color(field5102_a ? Type1419_p.field13945_F.Lightened(0.5f) : Type1419_p.field13945_F.Lightened(0.25f), 0.7f * field5098_F));
		}
		float num4 = type578_C.field5135_A + type578_C.field5136_a * field5096_E;
		DrawLine(new Vector2(num4, position.Y - 5f), new Vector2(num4, position.Y + base.Size.Y + 5f), Type1419_p.field13953_J, 9f);
		DrawLine(new Vector2(num4, position.Y - 5f), new Vector2(num4, position.Y + base.Size.Y + 5f), Type1419_p.field13956_k, 5f);
		Vector2[] points = new Vector2[3]
		{
			new Vector2(num4, position.Y - 4f),
			new Vector2(num4 - 9f, position.Y - 18f),
			new Vector2(num4 + 9f, position.Y - 18f)
		};
		DrawColoredPolygon(points, Type1419_p.field13943_E);
		float num5 = position.Y + base.Size.Y + 21f;
		Method4253_A(Type870_c.Method6855_b("LONGGAR"), type578_C.field5135_A + type578_C.field5136_a * field5093_c * 0.5f, num5, 21, Type1419_p.field13943_E.Lightened(0.1f));
		Method4253_A(Type870_c.Method6855_b("PAS"), type578_C.field5135_A + type578_C.field5136_a * num, num5, 21, Type1419_p.field13945_F.Lightened(0.3f));
		if (1f - field5094_D > 0.12f)
		{
			string text = Type870_c.Method6855_b("PAS");
			string text2 = Type870_c.Method6855_b("DOL");
			float a = Mathf.Max(type578_C.field5135_A + type578_C.field5136_a * (field5094_D + 1f) * 0.5f, type578_C.field5135_A + type578_C.field5136_a * num + Method4265_A(text) + 16f + Method4265_A(text2));
			a = Mathf.Min(a, position.X + base.Size.X + 15f - 14f - Method4265_A(text2));
			Method4253_A(text2, a, num5, 21, Type1419_p.field13947_G.Lightened(0.25f));
		}
		for (int j = 0; j < 3; j++)
		{
			Vector2 position2 = new Vector2(position.X + base.Size.X + 15f - 2f, position.Y + (base.Size.Y + 30f) * 0.5f + (float)(j - 1) * 17f);
			DrawCircle(position2, 5f, (j < field5104_A) ? Type1419_p.field13947_G : new Color(Type1419_p.field13956_k, 0.9f));
		}
		if (field5105_A == Mode.Preview && field5099_f <= 0.01f)
		{
			Method4253_A(Type1076_Y.Hold, position.X + base.Size.X * 0.5f, position.Y - 24f, 20, Type1419_p.field13956_k);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(Type575_a.field5110_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type575_a.field5111_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "coreFrac", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "slips", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type575_a.field5112_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "mode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type575_a.field5113_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "perfect", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type575_a.field5114_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slips", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "early", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "hideAfter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type575_a.field5115_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type575_a.field5116_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "centreX", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "baseline", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type575_a.field5117_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type575_a.field5110_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5111_a && P_1.Count == 4)
		{
			Method4248_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5112_B && P_1.Count == 1)
		{
			Method4249_A(VariantUtils.ConvertTo<Mode>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5113_b && P_1.Count == 1)
		{
			Method4250_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5114_C && P_1.Count == 3)
		{
			Method4251_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5115_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5116_D && P_1.Count == 5)
		{
			Method4253_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type575_a.field5117_d && P_1.Count == 0)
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
		if (method == Type575_a.field5110_A)
		{
			return true;
		}
		if (method == Type575_a.field5111_a)
		{
			return true;
		}
		if (method == Type575_a.field5112_B)
		{
			return true;
		}
		if (method == Type575_a.field5113_b)
		{
			return true;
		}
		if (method == Type575_a.field5114_C)
		{
			return true;
		}
		if (method == Type575_a.field5115_c)
		{
			return true;
		}
		if (method == Type575_a.field5116_D)
		{
			return true;
		}
		if (method == Type575_a.field5117_d)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type576_B.field5119_a)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5120_B)
		{
			field5088_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type576_B.field5121_b)
		{
			field5093_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5122_C)
		{
			field5094_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5123_c)
		{
			field5095_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5124_D)
		{
			field5096_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5125_d)
		{
			field5097_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5126_E)
		{
			field5098_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5127_e)
		{
			field5099_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5128_F)
		{
			field5100_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5129_f)
		{
			field5101_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type576_B.field5130_G)
		{
			field5102_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type576_B.field5131_g)
		{
			field5103_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type576_B.field5132_H)
		{
			field5104_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type576_B.field5133_h)
		{
			field5105_A = VariantUtils.ConvertTo<Mode>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type576_B.field5118_A)
		{
			value = VariantUtils.CreateFrom<bool>(Shown);
			return true;
		}
		if (name == Type576_B.field5119_a)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type576_B.field5120_B)
		{
			value = VariantUtils.CreateFrom(in field5088_A);
			return true;
		}
		if (name == Type576_B.field5121_b)
		{
			value = VariantUtils.CreateFrom(in field5093_c);
			return true;
		}
		if (name == Type576_B.field5122_C)
		{
			value = VariantUtils.CreateFrom(in field5094_D);
			return true;
		}
		if (name == Type576_B.field5123_c)
		{
			value = VariantUtils.CreateFrom(in field5095_d);
			return true;
		}
		if (name == Type576_B.field5124_D)
		{
			value = VariantUtils.CreateFrom(in field5096_E);
			return true;
		}
		if (name == Type576_B.field5125_d)
		{
			value = VariantUtils.CreateFrom(in field5097_e);
			return true;
		}
		if (name == Type576_B.field5126_E)
		{
			value = VariantUtils.CreateFrom(in field5098_F);
			return true;
		}
		if (name == Type576_B.field5127_e)
		{
			value = VariantUtils.CreateFrom(in field5099_f);
			return true;
		}
		if (name == Type576_B.field5128_F)
		{
			value = VariantUtils.CreateFrom(in field5100_G);
			return true;
		}
		if (name == Type576_B.field5129_f)
		{
			value = VariantUtils.CreateFrom(in field5101_g);
			return true;
		}
		if (name == Type576_B.field5130_G)
		{
			value = VariantUtils.CreateFrom(in field5102_a);
			return true;
		}
		if (name == Type576_B.field5131_g)
		{
			value = VariantUtils.CreateFrom(in field5103_B);
			return true;
		}
		if (name == Type576_B.field5132_H)
		{
			value = VariantUtils.CreateFrom(in field5104_A);
			return true;
		}
		if (name == Type576_B.field5133_h)
		{
			value = VariantUtils.CreateFrom(in field5105_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type576_B.field5118_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type576_B.field5120_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5121_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5122_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5123_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5119_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5124_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5125_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5126_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5127_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5128_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type576_B.field5129_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type576_B.field5130_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type576_B.field5131_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type576_B.field5132_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type576_B.field5133_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type576_B.field5119_a, Variant.From<float>(Value));
		P_0.AddProperty(Type576_B.field5120_B, Variant.From(in field5088_A));
		P_0.AddProperty(Type576_B.field5121_b, Variant.From(in field5093_c));
		P_0.AddProperty(Type576_B.field5122_C, Variant.From(in field5094_D));
		P_0.AddProperty(Type576_B.field5123_c, Variant.From(in field5095_d));
		P_0.AddProperty(Type576_B.field5124_D, Variant.From(in field5096_E));
		P_0.AddProperty(Type576_B.field5125_d, Variant.From(in field5097_e));
		P_0.AddProperty(Type576_B.field5126_E, Variant.From(in field5098_F));
		P_0.AddProperty(Type576_B.field5127_e, Variant.From(in field5099_f));
		P_0.AddProperty(Type576_B.field5128_F, Variant.From(in field5100_G));
		P_0.AddProperty(Type576_B.field5129_f, Variant.From(in field5101_g));
		P_0.AddProperty(Type576_B.field5130_G, Variant.From(in field5102_a));
		P_0.AddProperty(Type576_B.field5131_g, Variant.From(in field5103_B));
		P_0.AddProperty(Type576_B.field5132_H, Variant.From(in field5104_A));
		P_0.AddProperty(Type576_B.field5133_h, Variant.From(in field5105_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type576_B.field5119_a, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5120_B, out var value2))
		{
			field5088_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type576_B.field5121_b, out var value3))
		{
			field5093_c = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5122_C, out var value4))
		{
			field5094_D = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5123_c, out var value5))
		{
			field5095_d = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5124_D, out var value6))
		{
			field5096_E = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5125_d, out var value7))
		{
			field5097_e = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5126_E, out var value8))
		{
			field5098_F = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5127_e, out var value9))
		{
			field5099_f = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5128_F, out var value10))
		{
			field5100_G = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5129_f, out var value11))
		{
			field5101_g = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type576_B.field5130_G, out var value12))
		{
			field5102_a = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type576_B.field5131_g, out var value13))
		{
			field5103_B = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type576_B.field5132_H, out var value14))
		{
			field5104_A = value14.As<int>();
		}
		if (P_0.TryGetProperty(Type576_B.field5133_h, out var value15))
		{
			field5105_A = value15.As<Mode>();
		}
	}

	[CompilerGenerated]
	private void Method4264_A(float P_0, float P_1, Color P_2, Color P_3, ref Type578_C P_4)
	{
		if (!(P_1 <= P_0))
		{
			DrawRect(new Rect2(P_4.field5135_A + P_4.field5136_a * P_0, P_4.field5137_B, P_4.field5136_a * (P_1 - P_0), P_4.field5138_b), P_2);
			float num = Mathf.Min(P_1, field5096_E);
			if (num > P_0)
			{
				DrawRect(new Rect2(P_4.field5135_A + P_4.field5136_a * P_0, P_4.field5137_B, P_4.field5136_a * (num - P_0), P_4.field5138_b), P_3);
			}
		}
	}

	[CompilerGenerated]
	internal static float Method4265_A(string P_0)
	{
		return Type1419_p.FontBold.GetStringSize(P_0, HorizontalAlignment.Left, -1f, 21, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X * 0.5f;
	}
}
