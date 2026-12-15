using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type14_B : Control
{
	public class Type15_A : MethodName
	{
		public static readonly StringName field207_A = "_Ready";

		public static readonly StringName field208_a = "Show";

		public static readonly StringName field209_B = "Dismiss";

		public static readonly StringName field210_b = "Advance";

		public static readonly StringName field211_C = "Place";

		public static readonly StringName field212_c = "_Draw";
	}

	public class Type16_a : PropertyName
	{
		public static readonly StringName field213_A = "Speaker";

		public static readonly StringName field214_a = "BubbleSize";

		public static readonly StringName field215_B = "Rect";

		public static readonly StringName field216_b = "Target";

		public static readonly StringName field217_C = "Tip";

		public static readonly StringName field218_c = "Slot";

		public static readonly StringName field219_D = "OffScreen";

		public static readonly StringName field220_d = "Stacked";

		public static readonly StringName field221_E = "NoRoom";

		public static readonly StringName field222_e = "Away";

		public static readonly StringName field223_F = "_label";

		public static readonly StringName field224_f = "_name";

		public static readonly StringName field225_G = "_age";

		public static readonly StringName field226_g = "_life";

		public static readonly StringName field227_H = "_typed";

		public static readonly StringName field228_h = "_fade";

		public static readonly StringName field229_I = "_seen";

		public static readonly StringName field230_i = "_chars";

		public static readonly StringName field231_J = "_dismissed";

		public static readonly StringName field232_j = "_placed";

		public static readonly StringName field233_K = "_tail";
	}

	public class Type17_B : SignalName
	{
	}

	public const float field176_A = 14f;

	private const float field177_a = 16f;

	private const float field178_B = 10f;

	private const float field179_b = 330f;

	private const float field180_C = 21f;

	private const float field181_c = 44f;

	private const int field182_A = 24;

	private const int field183_a = 17;

	[CompilerGenerated]
	private Actor field184_A;

	public Vector2 field185_A;

	[CompilerGenerated]
	private Vector2 field186_a;

	[CompilerGenerated]
	private Rect2 field187_A;

	[CompilerGenerated]
	private Rect2 field188_a;

	public int field189_B;

	public bool field190_A;

	public bool field191_a;

	public bool field192_B;

	public Vector2 field193_B;

	private Label field194_A;

	private string field195_A = "";

	private float field196_D;

	private float field197_d;

	private float field198_E;

	private float field199_e = 1f;

	private float field200_F = 1f;

	private int field201_b;

	private bool field202_b;

	private bool field203_C;

	private readonly Vector2[] field204_A = new Vector2[3];

	private static StyleBoxFlat field205_A;

	private static StyleBoxFlat field206_a;

	public Actor Speaker
	{
		[CompilerGenerated]
		get
		{
			return field184_A;
		}
		[CompilerGenerated]
		private set
		{
			field184_A = value;
		}
	}

	public Vector2 BubbleSize
	{
		[CompilerGenerated]
		get
		{
			return field186_a;
		}
		[CompilerGenerated]
		private set
		{
			field186_a = value;
		}
	}

	public Rect2 Rect
	{
		[CompilerGenerated]
		get
		{
			return field187_A;
		}
		[CompilerGenerated]
		private set
		{
			field187_A = value;
		}
	}

	public Rect2 Target
	{
		[CompilerGenerated]
		get
		{
			return field188_a;
		}
		[CompilerGenerated]
		private set
		{
			field188_a = value;
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (field205_A == null)
		{
			field205_A = Type1419_p.Method14062_A(Type1419_p.field13936_a, 13, 2, Type1419_p.field13938_b);
		}
		if (field206_a == null)
		{
			field206_a = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.2f));
		}
		field194_A = Type1419_p.Method14071_A("", 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		field194_A.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		field194_A.VerticalAlignment = VerticalAlignment.Top;
		field194_A.VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsAfterShaping;
		field194_A.AddThemeConstantOverride("line_spacing", 0);
		AddChild(field194_A, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method119_A(Actor P_0, string P_1, string P_2)
	{
		Speaker = P_0;
		field195_A = P_1 ?? "";
		field202_b = false;
		field201_b = P_2.Length;
		field198_E = 0f;
		field196_D = Mathf.Min(field196_D, 0.12f);
		field197_d = Mathf.Clamp(1.9f + (float)field201_b * 0.062f, 2.6f, 6.5f);
		Font fontBold = Type1419_p.FontBold;
		float num = Mathf.Min(Mathf.Ceil(fontBold.GetStringSize(P_2, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X) + 2f, 330f);
		Vector2 multilineStringSize = fontBold.GetMultilineStringSize(P_2, HorizontalAlignment.Left, num, 24, -1, TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		float b = ((field195_A.Length > 0) ? fontBold.GetStringSize(field195_A, HorizontalAlignment.Left, -1f, 17, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X : 0f);
		float num2 = Mathf.Max(num, b);
		float num3 = ((field195_A.Length > 0) ? 21f : 0f);
		BubbleSize = new Vector2(num2 + 32f, multilineStringSize.Y + num3 + 20f);
		field194_A.Text = P_2;
		field194_A.VisibleCharacters = 0;
		field194_A.Position = new Vector2(16f, 10f + num3 - 2f);
		field194_A.Size = new Vector2(num + 1f, multilineStringSize.Y);
		base.Size = BubbleSize;
	}

	public void Method120_A()
	{
		field202_b = true;
		field196_D = Mathf.Max(field196_D, field197_d - 0.2f);
	}

	public bool Method121_A(float P_0)
	{
		field196_D += P_0;
		if (Speaker == null || !GodotObject.IsInstanceValid(Speaker) || (Speaker.Removing && !field202_b))
		{
			Method120_A();
		}
		if (field196_D > 0.08f)
		{
			field198_E += P_0 * 42f;
			int num = Mathf.Min(field201_b, (int)field198_E);
			if (field194_A.VisibleCharacters != num)
			{
				field194_A.VisibleCharacters = num;
			}
		}
		if (field196_D < field197_d && Speaker != null)
		{
			return GodotObject.IsInstanceValid(Speaker);
		}
		return false;
	}

	public void Method122_A(Rect2 P_0, float P_1, bool P_2, bool P_3)
	{
		Target = P_0;
		if (!P_2 && !field203_C)
		{
			field200_F = 0f;
		}
		field200_F = Mathf.MoveToward(field200_F, P_2 ? 1f : 0f, P_1 / 0.15f);
		Vector2 position = ((field203_C && P_2 && !P_3) ? Rect.Position.Lerp(P_0.Position, Type1078_Z.Method10151_A(15f, P_1)) : P_0.Position);
		if (P_2)
		{
			field203_C = true;
		}
		Rect = new Rect2(position, P_0.Size);
		base.Position = position;
		float num = Type1078_Z.Method10153_A(Mathf.Clamp(field196_D / 0.2f, 0f, 1f));
		field199_e = 1f - Type46_E.Method432_C((field196_D - (field197_d - 0.25f)) / 0.25f);
		float num2 = (0.6f + 0.4f * num) * (0.9f + 0.1f * field199_e);
		base.PivotOffset = new Vector2(Mathf.Clamp(field185_A.X - position.X, 0f, P_0.Size.X), P_0.Size.Y + 14f);
		base.Scale = new Vector2(num2, num2);
		base.Modulate = new Color(1f, 1f, 1f, Mathf.Clamp(field196_D / 0.1f, 0f, 1f) * field199_e * field200_F);
		QueueRedraw();
	}

	public override void _Draw()
	{
		Vector2 bubbleSize = BubbleSize;
		Rect2 rect = new Rect2(Vector2.Zero, bubbleSize);
		field206_a.BgColor = new Color(0f, 0f, 0f, 0.2f * field199_e * field199_e * field200_F);
		DrawStyleBox(field206_a, new Rect2(new Vector2(-1f, 4f), bubbleSize + new Vector2(2f, 2f)));
		float value = field185_A.X - Rect.Position.X;
		float num = Mathf.Clamp(value, 22f, bubbleSize.X - 22f);
		bool flag = field185_A.Y < Rect.Position.Y;
		float num2 = (flag ? 0f : bubbleSize.Y);
		float num3 = (flag ? 1f : (-1f));
		Vector2 vector = new Vector2(Mathf.Clamp(value, num - 44f, num + 44f), flag ? (-14f) : Mathf.Clamp(field185_A.Y - Rect.Position.Y, bubbleSize.Y + 14f, bubbleSize.Y + 14f + (field191_a ? 0f : 26f)));
		field204_A[0] = new Vector2(num - 10f, num2 + 2f * num3);
		field204_A[1] = new Vector2(num + 10f, num2 + 2f * num3);
		field204_A[2] = vector;
		DrawColoredPolygon(field204_A, Type1419_p.field13938_b);
		DrawStyleBox(field205_A, rect);
		Vector2 vector2 = (vector - new Vector2(num, num2)).Normalized();
		field204_A[0] = new Vector2(num - 7.5f, num2 + 3f * num3);
		field204_A[1] = new Vector2(num + 7.5f, num2 + 3f * num3);
		field204_A[2] = vector - vector2 * 3.8f;
		DrawColoredPolygon(field204_A, Type1419_p.field13936_a);
		if (field195_A.Length > 0)
		{
			Font fontBold = Type1419_p.FontBold;
			float y = 10f + fontBold.GetAscent(17) - 1f;
			DrawString(fontBold, new Vector2(16f, y), field195_A, HorizontalAlignment.Left, -1f, 17, Type1419_p.field13941_D.Darkened(0.15f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type15_A.field207_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type15_A.field208_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "speaker", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type15_A.field209_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type15_A.field210_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type15_A.field211_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "target", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "onScreen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "snap", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type15_A.field212_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type15_A.field207_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type15_A.field208_a && P_1.Count == 3)
		{
			Method119_A(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type15_A.field209_B && P_1.Count == 0)
		{
			Method120_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type15_A.field210_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method121_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type15_A.field211_C && P_1.Count == 4)
		{
			Method122_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type15_A.field212_c && P_1.Count == 0)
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
		if (method == Type15_A.field207_A)
		{
			return true;
		}
		if (method == Type15_A.field208_a)
		{
			return true;
		}
		if (method == Type15_A.field209_B)
		{
			return true;
		}
		if (method == Type15_A.field210_b)
		{
			return true;
		}
		if (method == Type15_A.field211_C)
		{
			return true;
		}
		if (method == Type15_A.field212_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type16_a.field213_A)
		{
			Speaker = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type16_a.field214_a)
		{
			BubbleSize = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type16_a.field215_B)
		{
			Rect = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type16_a.field216_b)
		{
			Target = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type16_a.field217_C)
		{
			field185_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type16_a.field218_c)
		{
			field189_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type16_a.field219_D)
		{
			field190_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type16_a.field220_d)
		{
			field191_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type16_a.field221_E)
		{
			field192_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type16_a.field222_e)
		{
			field193_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type16_a.field223_F)
		{
			field194_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type16_a.field224_f)
		{
			field195_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type16_a.field225_G)
		{
			field196_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type16_a.field226_g)
		{
			field197_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type16_a.field227_H)
		{
			field198_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type16_a.field228_h)
		{
			field199_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type16_a.field229_I)
		{
			field200_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type16_a.field230_i)
		{
			field201_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type16_a.field231_J)
		{
			field202_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type16_a.field232_j)
		{
			field203_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type16_a.field213_A)
		{
			value = VariantUtils.CreateFrom<Actor>(Speaker);
			return true;
		}
		if (name == Type16_a.field214_a)
		{
			value = VariantUtils.CreateFrom<Vector2>(BubbleSize);
			return true;
		}
		Rect2 from;
		if (name == Type16_a.field215_B)
		{
			from = Rect;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type16_a.field216_b)
		{
			from = Target;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type16_a.field217_C)
		{
			value = VariantUtils.CreateFrom(in field185_A);
			return true;
		}
		if (name == Type16_a.field218_c)
		{
			value = VariantUtils.CreateFrom(in field189_B);
			return true;
		}
		if (name == Type16_a.field219_D)
		{
			value = VariantUtils.CreateFrom(in field190_A);
			return true;
		}
		if (name == Type16_a.field220_d)
		{
			value = VariantUtils.CreateFrom(in field191_a);
			return true;
		}
		if (name == Type16_a.field221_E)
		{
			value = VariantUtils.CreateFrom(in field192_B);
			return true;
		}
		if (name == Type16_a.field222_e)
		{
			value = VariantUtils.CreateFrom(in field193_B);
			return true;
		}
		if (name == Type16_a.field223_F)
		{
			value = VariantUtils.CreateFrom(in field194_A);
			return true;
		}
		if (name == Type16_a.field224_f)
		{
			value = VariantUtils.CreateFrom(in field195_A);
			return true;
		}
		if (name == Type16_a.field225_G)
		{
			value = VariantUtils.CreateFrom(in field196_D);
			return true;
		}
		if (name == Type16_a.field226_g)
		{
			value = VariantUtils.CreateFrom(in field197_d);
			return true;
		}
		if (name == Type16_a.field227_H)
		{
			value = VariantUtils.CreateFrom(in field198_E);
			return true;
		}
		if (name == Type16_a.field228_h)
		{
			value = VariantUtils.CreateFrom(in field199_e);
			return true;
		}
		if (name == Type16_a.field229_I)
		{
			value = VariantUtils.CreateFrom(in field200_F);
			return true;
		}
		if (name == Type16_a.field230_i)
		{
			value = VariantUtils.CreateFrom(in field201_b);
			return true;
		}
		if (name == Type16_a.field231_J)
		{
			value = VariantUtils.CreateFrom(in field202_b);
			return true;
		}
		if (name == Type16_a.field232_j)
		{
			value = VariantUtils.CreateFrom(in field203_C);
			return true;
		}
		if (name == Type16_a.field233_K)
		{
			value = VariantUtils.CreateFrom(in field204_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type16_a.field213_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type16_a.field217_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type16_a.field214_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type16_a.field215_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type16_a.field216_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type16_a.field218_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type16_a.field219_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type16_a.field220_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type16_a.field221_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type16_a.field222_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type16_a.field223_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type16_a.field224_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type16_a.field225_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type16_a.field226_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type16_a.field227_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type16_a.field228_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type16_a.field229_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type16_a.field230_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type16_a.field231_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type16_a.field232_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector2Array, Type16_a.field233_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type16_a.field213_A, Variant.From<Actor>(Speaker));
		P_0.AddProperty(Type16_a.field214_a, Variant.From<Vector2>(BubbleSize));
		P_0.AddProperty(Type16_a.field215_B, Variant.From<Rect2>(Rect));
		P_0.AddProperty(Type16_a.field216_b, Variant.From<Rect2>(Target));
		P_0.AddProperty(Type16_a.field217_C, Variant.From(in field185_A));
		P_0.AddProperty(Type16_a.field218_c, Variant.From(in field189_B));
		P_0.AddProperty(Type16_a.field219_D, Variant.From(in field190_A));
		P_0.AddProperty(Type16_a.field220_d, Variant.From(in field191_a));
		P_0.AddProperty(Type16_a.field221_E, Variant.From(in field192_B));
		P_0.AddProperty(Type16_a.field222_e, Variant.From(in field193_B));
		P_0.AddProperty(Type16_a.field223_F, Variant.From(in field194_A));
		P_0.AddProperty(Type16_a.field224_f, Variant.From(in field195_A));
		P_0.AddProperty(Type16_a.field225_G, Variant.From(in field196_D));
		P_0.AddProperty(Type16_a.field226_g, Variant.From(in field197_d));
		P_0.AddProperty(Type16_a.field227_H, Variant.From(in field198_E));
		P_0.AddProperty(Type16_a.field228_h, Variant.From(in field199_e));
		P_0.AddProperty(Type16_a.field229_I, Variant.From(in field200_F));
		P_0.AddProperty(Type16_a.field230_i, Variant.From(in field201_b));
		P_0.AddProperty(Type16_a.field231_J, Variant.From(in field202_b));
		P_0.AddProperty(Type16_a.field232_j, Variant.From(in field203_C));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type16_a.field213_A, out var value))
		{
			Speaker = value.As<Actor>();
		}
		if (P_0.TryGetProperty(Type16_a.field214_a, out var value2))
		{
			BubbleSize = value2.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type16_a.field215_B, out var value3))
		{
			Rect = value3.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type16_a.field216_b, out var value4))
		{
			Target = value4.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type16_a.field217_C, out var value5))
		{
			field185_A = value5.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type16_a.field218_c, out var value6))
		{
			field189_B = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type16_a.field219_D, out var value7))
		{
			field190_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type16_a.field220_d, out var value8))
		{
			field191_a = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type16_a.field221_E, out var value9))
		{
			field192_B = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type16_a.field222_e, out var value10))
		{
			field193_B = value10.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type16_a.field223_F, out var value11))
		{
			field194_A = value11.As<Label>();
		}
		if (P_0.TryGetProperty(Type16_a.field224_f, out var value12))
		{
			field195_A = value12.As<string>();
		}
		if (P_0.TryGetProperty(Type16_a.field225_G, out var value13))
		{
			field196_D = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type16_a.field226_g, out var value14))
		{
			field197_d = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type16_a.field227_H, out var value15))
		{
			field198_E = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type16_a.field228_h, out var value16))
		{
			field199_e = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type16_a.field229_I, out var value17))
		{
			field200_F = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type16_a.field230_i, out var value18))
		{
			field201_b = value18.As<int>();
		}
		if (P_0.TryGetProperty(Type16_a.field231_J, out var value19))
		{
			field202_b = value19.As<bool>();
		}
		if (P_0.TryGetProperty(Type16_a.field232_j, out var value20))
		{
			field203_C = value20.As<bool>();
		}
	}
}
