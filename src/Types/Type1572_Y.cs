using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;

namespace Recovered_c;

public class Type1572_Y : Control
{
	public class Type1573_A : MethodName
	{
		public static readonly StringName field14636_A = "_Ready";

		public static readonly StringName field14637_a = "Measure";

		public static readonly StringName field14638_B = "_Process";

		public static readonly StringName field14639_b = "_Draw";
	}

	public class Type1574_a : PropertyName
	{
		public static readonly StringName field14640_A = "TitleSize";

		public static readonly StringName field14641_a = "EmblemSize";

		public static readonly StringName field14642_B = "TitlePos";

		public static readonly StringName field14643_b = "Unit";

		public static readonly StringName field14644_C = "Tagline";

		public static readonly StringName field14645_c = "_shine";

		public static readonly StringName field14646_D = "_shineMat";

		public static readonly StringName field14647_d = "_spin";

		public static readonly StringName field14648_E = "_clock";
	}

	public class Type1575_B : SignalName
	{
	}

	public float field14625_A = 1f;

	public string field14626_A = Type870_c.Method6855_b("BENGKEL ELEKTRONIK SIMULATOR");

	private const string field14627_a = "SOSY'S WORKBENCH";

	private const float field14628_a = 3.4f;

	private const float field14629_B = 8.5f;

	private const float field14630_b = 1.15f;

	private const string field14631_B = "\nshader_type canvas_item;\nrender_mode blend_add;\nuniform float sweep = -100000.0;\nuniform float band = 70.0;\nvarying vec2 lp;\nvoid vertex() { lp = VERTEX; }\nvoid fragment() {\n    float d = abs((lp.x - lp.y * 0.45) - sweep);\n    float k = 1.0 - smoothstep(0.0, band, d);\n    COLOR = vec4(1.0, 0.97, 0.86, COLOR.a * k * 0.6);\n}";

	private Control field14632_A;

	private ShaderMaterial field14633_A;

	private float field14634_C;

	private float field14635_c;

	private int TitleSize => Mathf.RoundToInt(142f * field14625_A);

	private float EmblemSize => 184f * field14625_A;

	private Vector2 TitlePos => new Vector2(EmblemSize + 30f * field14625_A, 12f * field14625_A + (float)TitleSize * 0.74f);

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = Method14870_A();
		base.Size = base.CustomMinimumSize;
		try
		{
			field14633_A = new ShaderMaterial
			{
				Shader = new Shader
				{
					Code = "\nshader_type canvas_item;\nrender_mode blend_add;\nuniform float sweep = -100000.0;\nuniform float band = 70.0;\nvarying vec2 lp;\nvoid vertex() { lp = VERTEX; }\nvoid fragment() {\n    float d = abs((lp.x - lp.y * 0.45) - sweep);\n    float k = 1.0 - smoothstep(0.0, band, d);\n    COLOR = vec4(1.0, 0.97, 0.86, COLOR.a * k * 0.6);\n}"
				}
			};
			field14633_A.SetShaderParameter("band", 70f * field14625_A);
			field14632_A = new Control
			{
				Name = "Shine",
				MouseFilter = MouseFilterEnum.Ignore,
				Material = field14633_A
			};
			field14632_A.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
			field14632_A.Draw += delegate
			{
				field14632_A.DrawString(Type1419_p.FontHeavy, TitlePos, "SOSY'S WORKBENCH", HorizontalAlignment.Left, -1f, TitleSize, Colors.White, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			};
			AddChild(field14632_A, forceReadableName: false, InternalMode.Disabled);
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Menus] logo shine unavailable: " + ex.Message);
			field14633_A = null;
		}
	}

	public Vector2 Method14870_A()
	{
		float num = Type1565_X.Method14839_A(Type1419_p.FontHeavy, "SOSY'S WORKBENCH", TitleSize);
		return new Vector2(EmblemSize + 30f * field14625_A + num + 16f * field14625_A, 196f * field14625_A);
	}

	public override void _Process(double P_0)
	{
		field14634_C = Mathf.PosMod(field14634_C + (float)P_0 * 0.09f, (float)Math.PI * 2f);
		field14635_c += (float)P_0;
		if (field14633_A != null)
		{
			float num = ((field14635_c < 3.4f) ? (-1f) : ((field14635_c - 3.4f) % 8.5f));
			float num2 = -100000f;
			if (num >= 0f && num < 1.15f)
			{
				float weight = Type1078_Z.Method10155_B(num / 1.15f);
				num2 = Mathf.Lerp(TitlePos.X - 160f * field14625_A, base.Size.X + 120f * field14625_A, weight);
			}
			field14633_A.SetShaderParameter("sweep", num2);
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		float emblemSize = EmblemSize;
		Type1567_x.Method14846_A(this, new Vector2(emblemSize * 0.5f, emblemSize * 0.5f + 4f * field14625_A), emblemSize * 0.5f, true, field14634_C);
		Font fontHeavy = Type1419_p.FontHeavy;
		int titleSize = Mathf.RoundToInt(TitleSize * 0.59f);
		float num = emblemSize + 30f * field14625_A;
		float y = TitlePos.Y;
		Vector2 titlePos = TitlePos;
		Vector2 pos = titlePos + new Vector2(0f, 7f * field14625_A);
		Color value = new Color(Type1419_p.field13953_J, 0.96f);
		DrawStringOutline(fontHeavy, pos, "SOSY'S WORKBENCH", HorizontalAlignment.Left, -1f, titleSize, Mathf.RoundToInt(16f * field14625_A), value, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, pos, "SOSY'S WORKBENCH", HorizontalAlignment.Left, -1f, titleSize, value, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		float x = Type1565_X.Method14839_A(fontHeavy, "SOSY'S ", titleSize);
		DrawString(fontHeavy, titlePos, "SOSY'S", HorizontalAlignment.Left, -1f, titleSize, Type1419_p.field13956_k, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, titlePos + new Vector2(x, 0f), "WORKBENCH", HorizontalAlignment.Left, -1f, titleSize, Type1419_p.field13943_E, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		Font font = Type1565_X.Method14827_A(Type1419_p.FontBold, Mathf.RoundToInt(5f * field14625_A));
		int num2 = Mathf.RoundToInt(30f * field14625_A);
		float num3 = Type1565_X.Method14839_A(font, field14626_A, num2);
		float num4 = 46f * field14625_A;
		float num5 = num3 + 44f * field14625_A;
		Vector2 position = new Vector2(num + 4f * field14625_A, y + 30f * field14625_A + num4 * 0.5f);
		DrawSetTransform(position, Mathf.DegToRad(-1.6f), Vector2.One);
		DrawRect(new Rect2(0f, (0f - num4) * 0.5f + 5f * field14625_A, num5, num4), new Color(0f, 0f, 0f, 0.28f));
		DrawRect(new Rect2(0f, (0f - num4) * 0.5f, num5, num4), Type1419_p.field13943_E);
		DrawRect(new Rect2(0f, num4 * 0.5f - 5f * field14625_A, num5, 5f * field14625_A), Type1419_p.field13944_e);
		DrawRect(new Rect2(0f, (0f - num4) * 0.5f, 8f * field14625_A, num4), new Color(1f, 1f, 1f, 0.22f));
		DrawRect(new Rect2(num5 - 8f * field14625_A, (0f - num4) * 0.5f, 8f * field14625_A, num4), new Color(0f, 0f, 0f, 0.08f));
		Type1565_X.Method14837_A(this, font, field14626_A, new Vector2(22f * field14625_A, -3f * field14625_A), num2, Type1419_p.field13939_C);
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1573_A.field14636_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1573_A.field14637_a, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1573_A.field14638_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1573_A.field14639_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1573_A.field14636_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1573_A.field14637_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method14870_A());
			return true;
		}
		if (method == Type1573_A.field14638_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1573_A.field14639_b && P_1.Count == 0)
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
		if (method == Type1573_A.field14636_A)
		{
			return true;
		}
		if (method == Type1573_A.field14637_a)
		{
			return true;
		}
		if (method == Type1573_A.field14638_B)
		{
			return true;
		}
		if (method == Type1573_A.field14639_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1574_a.field14643_b)
		{
			field14625_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1574_a.field14644_C)
		{
			field14626_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1574_a.field14645_c)
		{
			field14632_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1574_a.field14646_D)
		{
			field14633_A = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type1574_a.field14647_d)
		{
			field14634_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1574_a.field14648_E)
		{
			field14635_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1574_a.field14640_A)
		{
			value = VariantUtils.CreateFrom<int>(TitleSize);
			return true;
		}
		if (name == Type1574_a.field14641_a)
		{
			value = VariantUtils.CreateFrom<float>(EmblemSize);
			return true;
		}
		if (name == Type1574_a.field14642_B)
		{
			value = VariantUtils.CreateFrom<Vector2>(TitlePos);
			return true;
		}
		if (name == Type1574_a.field14643_b)
		{
			value = VariantUtils.CreateFrom(in field14625_A);
			return true;
		}
		if (name == Type1574_a.field14644_C)
		{
			value = VariantUtils.CreateFrom(in field14626_A);
			return true;
		}
		if (name == Type1574_a.field14645_c)
		{
			value = VariantUtils.CreateFrom(in field14632_A);
			return true;
		}
		if (name == Type1574_a.field14646_D)
		{
			value = VariantUtils.CreateFrom(in field14633_A);
			return true;
		}
		if (name == Type1574_a.field14647_d)
		{
			value = VariantUtils.CreateFrom(in field14634_C);
			return true;
		}
		if (name == Type1574_a.field14648_E)
		{
			value = VariantUtils.CreateFrom(in field14635_c);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1574_a.field14643_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1574_a.field14644_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1574_a.field14640_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1574_a.field14641_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1574_a.field14642_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1574_a.field14645_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1574_a.field14646_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1574_a.field14647_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1574_a.field14648_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1574_a.field14643_b, Variant.From(in field14625_A));
		P_0.AddProperty(Type1574_a.field14644_C, Variant.From(in field14626_A));
		P_0.AddProperty(Type1574_a.field14645_c, Variant.From(in field14632_A));
		P_0.AddProperty(Type1574_a.field14646_D, Variant.From(in field14633_A));
		P_0.AddProperty(Type1574_a.field14647_d, Variant.From(in field14634_C));
		P_0.AddProperty(Type1574_a.field14648_E, Variant.From(in field14635_c));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1574_a.field14643_b, out var value))
		{
			field14625_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1574_a.field14644_C, out var value2))
		{
			field14626_A = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1574_a.field14645_c, out var value3))
		{
			field14632_A = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type1574_a.field14646_D, out var value4))
		{
			field14633_A = value4.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type1574_a.field14647_d, out var value5))
		{
			field14634_C = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type1574_a.field14648_E, out var value6))
		{
			field14635_c = value6.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method14882_a()
	{
		field14632_A.DrawString(Type1419_p.FontHeavy, TitlePos, "SOSY'S WORKBENCH", HorizontalAlignment.Left, -1f, TitleSize, Colors.White, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}
}
