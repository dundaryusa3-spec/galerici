using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type2092_W : PanelContainer
{
	public class Type2093_A : MethodName
	{
		public static readonly StringName field17450_A = "_Ready";

		public static readonly StringName field17451_a = "_GuiInput";

		public static readonly StringName field17452_B = "Say";

		public static readonly StringName field17453_b = "Skip";

		public static readonly StringName field17454_C = "_Process";

		public static readonly StringName field17455_c = "_Draw";
	}

	public class Type2094_a : PropertyName
	{
		public static readonly StringName field17456_A = "Typing";

		public static readonly StringName field17457_a = "FontSize";

		public static readonly StringName field17458_B = "TailY";

		public static readonly StringName field17459_b = "Fill";

		public static readonly StringName field17460_C = "_label";

		public static readonly StringName field17461_c = "_full";

		public static readonly StringName field17462_D = "_shown";

		public static readonly StringName field17463_d = "_typing";

		public static readonly StringName field17464_E = "CharsPerSecond";
	}

	public class Type2095_B : SignalName
	{
	}

	public int field17442_A = 28;

	public float field17443_A = 46f;

	public Color field17444_A = Type2049_R.field17278_c;

	private Label field17445_A;

	private string field17446_A = "";

	private double field17447_A;

	private bool field17448_A;

	public float field17449_a = 46f;

	public bool Typing => field17448_A;

	public override void _Ready()
	{
		StyleBoxEmpty styleBoxEmpty = new StyleBoxEmpty();
		styleBoxEmpty.ContentMarginLeft = 26f;
		styleBoxEmpty.ContentMarginRight = 24f;
		styleBoxEmpty.ContentMarginTop = 16f;
		styleBoxEmpty.ContentMarginBottom = 18f;
		AddThemeStyleboxOverride("panel", styleBoxEmpty);
		base.MouseFilter = MouseFilterEnum.Stop;
		field17445_A = Type1419_p.Method14073_A(field17446_A, field17442_A, Type1419_p.field13939_C);
		field17445_A.VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsAfterShaping;
		AddChild(field17445_A, forceReadableName: false, InternalMode.Disabled);
		base.Resized += base.QueueRedraw;
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (field17448_A && P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			Method18061_A();
			AcceptEvent();
		}
	}

	public void Method18060_A(string P_0, bool P_1 = true)
	{
		field17446_A = P_0 ?? "";
		if (field17445_A != null)
		{
			field17445_A.Text = field17446_A;
			if (P_1 && field17446_A.Length > 0)
			{
				field17447_A = 0.0;
				field17448_A = true;
				field17445_A.VisibleCharacters = 0;
			}
			else
			{
				field17448_A = false;
				field17445_A.VisibleCharacters = -1;
			}
			QueueRedraw();
		}
	}

	public void Method18061_A()
	{
		field17448_A = false;
		if (field17445_A != null)
		{
			field17445_A.VisibleCharacters = -1;
		}
	}

	public override void _Process(double P_0)
	{
		if (!field17448_A)
		{
			return;
		}
		int num = (int)field17447_A;
		field17447_A += P_0 * (double)field17449_a;
		int num2 = Math.Min(field17446_A.Length, (int)field17447_A);
		if (num2 != num)
		{
			field17445_A.VisibleCharacters = num2;
			if (num2 % 3 == 0 && num2 < field17446_A.Length && field17446_A[num2] != ' ')
			{
				Type841_x.Audio?.Method561_A("timer_tick", -22f, 1.7f, 0.12f, 0.05f);
			}
		}
		if (num2 >= field17446_A.Length)
		{
			field17448_A = false;
			field17445_A.VisibleCharacters = -1;
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(8f, 0f, base.Size.X - 8f, base.Size.Y);
		Color color = new Color(Type1419_p.field13939_C, 0.85f);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.1f), 20), new Rect2(rect.Position + new Vector2(0f, 5f), rect.Size));
		StyleBoxFlat styleBox = Type1419_p.Method14062_A(field17444_A, 20, 3, color);
		DrawStyleBox(styleBox, rect);
		float num = Mathf.Clamp(field17443_A, 26f, Mathf.Max(26f, base.Size.Y - 26f));
		Vector2[] points = new Vector2[3]
		{
			new Vector2(11f, num - 13f),
			new Vector2(-12f, num + 4f),
			new Vector2(11f, num + 13f)
		};
		DrawColoredPolygon(points, field17444_A);
		DrawPolyline(points, color, 3f, antialiased: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type2093_A.field17450_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2093_A.field17451_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2093_A.field17452_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "typewriter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2093_A.field17453_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2093_A.field17454_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2093_A.field17455_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2093_A.field17450_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2093_A.field17451_a && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2093_A.field17452_B && P_1.Count == 2)
		{
			Method18060_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2093_A.field17453_b && P_1.Count == 0)
		{
			Method18061_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2093_A.field17454_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2093_A.field17455_c && P_1.Count == 0)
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
		if (method == Type2093_A.field17450_A)
		{
			return true;
		}
		if (method == Type2093_A.field17451_a)
		{
			return true;
		}
		if (method == Type2093_A.field17452_B)
		{
			return true;
		}
		if (method == Type2093_A.field17453_b)
		{
			return true;
		}
		if (method == Type2093_A.field17454_C)
		{
			return true;
		}
		if (method == Type2093_A.field17455_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2094_a.field17457_a)
		{
			field17442_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2094_a.field17458_B)
		{
			field17443_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2094_a.field17459_b)
		{
			field17444_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2094_a.field17460_C)
		{
			field17445_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type2094_a.field17461_c)
		{
			field17446_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2094_a.field17462_D)
		{
			field17447_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2094_a.field17463_d)
		{
			field17448_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2094_a.field17464_E)
		{
			field17449_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2094_a.field17456_A)
		{
			value = VariantUtils.CreateFrom<bool>(Typing);
			return true;
		}
		if (name == Type2094_a.field17457_a)
		{
			value = VariantUtils.CreateFrom(in field17442_A);
			return true;
		}
		if (name == Type2094_a.field17458_B)
		{
			value = VariantUtils.CreateFrom(in field17443_A);
			return true;
		}
		if (name == Type2094_a.field17459_b)
		{
			value = VariantUtils.CreateFrom(in field17444_A);
			return true;
		}
		if (name == Type2094_a.field17460_C)
		{
			value = VariantUtils.CreateFrom(in field17445_A);
			return true;
		}
		if (name == Type2094_a.field17461_c)
		{
			value = VariantUtils.CreateFrom(in field17446_A);
			return true;
		}
		if (name == Type2094_a.field17462_D)
		{
			value = VariantUtils.CreateFrom(in field17447_A);
			return true;
		}
		if (name == Type2094_a.field17463_d)
		{
			value = VariantUtils.CreateFrom(in field17448_A);
			return true;
		}
		if (name == Type2094_a.field17464_E)
		{
			value = VariantUtils.CreateFrom(in field17449_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2094_a.field17457_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2094_a.field17458_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2094_a.field17459_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2094_a.field17460_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2094_a.field17461_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2094_a.field17462_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2094_a.field17463_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2094_a.field17464_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2094_a.field17456_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2094_a.field17457_a, Variant.From(in field17442_A));
		P_0.AddProperty(Type2094_a.field17458_B, Variant.From(in field17443_A));
		P_0.AddProperty(Type2094_a.field17459_b, Variant.From(in field17444_A));
		P_0.AddProperty(Type2094_a.field17460_C, Variant.From(in field17445_A));
		P_0.AddProperty(Type2094_a.field17461_c, Variant.From(in field17446_A));
		P_0.AddProperty(Type2094_a.field17462_D, Variant.From(in field17447_A));
		P_0.AddProperty(Type2094_a.field17463_d, Variant.From(in field17448_A));
		P_0.AddProperty(Type2094_a.field17464_E, Variant.From(in field17449_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2094_a.field17457_a, out var value))
		{
			field17442_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17458_B, out var value2))
		{
			field17443_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17459_b, out var value3))
		{
			field17444_A = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17460_C, out var value4))
		{
			field17445_A = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17461_c, out var value5))
		{
			field17446_A = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17462_D, out var value6))
		{
			field17447_A = value6.As<double>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17463_d, out var value7))
		{
			field17448_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type2094_a.field17464_E, out var value8))
		{
			field17449_a = value8.As<float>();
		}
	}
}
