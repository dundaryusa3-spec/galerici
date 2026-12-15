using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type408_B : Control
{
	public class Type409_A : MethodName
	{
		public static readonly StringName field3439_A = "_Ready";

		public static readonly StringName field3440_a = "ScreenRect";

		public static readonly StringName field3441_B = "SwitchOn";

		public static readonly StringName field3442_b = "SwitchOff";

		public static readonly StringName field3443_C = "Write";

		public static readonly StringName field3444_c = "_Process";

		public static readonly StringName field3445_D = "_Draw";
	}

	public class Type410_a : PropertyName
	{
		public static readonly StringName field3446_A = "On";

		public static readonly StringName field3447_a = "Lines";

		public static readonly StringName field3448_B = "_scroll";

		public static readonly StringName field3449_b = "_lines";

		public static readonly StringName field3450_C = "_cursorLine";

		public static readonly StringName field3451_c = "_cursorText";

		public static readonly StringName field3452_D = "_noSignal";

		public static readonly StringName field3453_d = "_t";
	}

	public class Type411_B : SignalName
	{
	}

	public const float field3421_A = 356f;

	public const float field3422_a = 392f;

	public const float field3423_B = 14f;

	public const float field3424_b = 26f;

	public const float field3425_C = 46f;

	[CompilerGenerated]
	private bool field3426_A;

	private static Font field3427_A;

	private ScrollContainer field3428_A;

	private VBoxContainer field3429_A;

	private RichTextLabel field3430_A;

	private string field3431_A;

	private Label field3432_A;

	private float field3433_c;

	private static readonly Color field3434_A = new Color("#23272F");

	private static readonly Color field3435_a = new Color("#3A404C");

	private static readonly Color field3436_B = new Color("#06090C");

	private static readonly Color field3437_b = new Color("#081410");

	private static readonly Color field3438_C = new Color("#9FE8B0");

	public bool On
	{
		[CompilerGenerated]
		get
		{
			return field3426_A;
		}
		[CompilerGenerated]
		private set
		{
			field3426_A = value;
		}
	}

	public int Lines => field3429_A?.GetChildCount() ?? 0;

	public static Font Mono
	{
		get
		{
			Font font = field3427_A;
			if (font == null)
			{
				SystemFont systemFont = new SystemFont();
				systemFont.FontNames = new string[7] { "Cascadia Mono", "Consolas", "DejaVu Sans Mono", "Roboto Mono", "Droid Sans Mono", "Courier New", "monospace" };
				systemFont.FontWeight = 500;
				systemFont.AllowSystemFallback = true;
				font = (field3427_A = systemFont);
			}
			return font;
		}
	}

	public override void _Ready()
	{
		base.Name = "PcMonitor";
		base.CustomMinimumSize = new Vector2(356f, 478f);
		base.MouseFilter = MouseFilterEnum.Ignore;
		Rect2 rect = Method3045_A();
		field3428_A = new ScrollContainer
		{
			Position = rect.Position + new Vector2(10f, 8f),
			Size = rect.Size - new Vector2(20f, 16f),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever,
			MouseFilter = MouseFilterEnum.Ignore,
			FollowFocus = false
		};
		field3429_A = Type1419_p.Method14078_a(2);
		field3429_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field3429_A.MouseFilter = MouseFilterEnum.Ignore;
		field3428_A.AddChild(field3429_A, forceReadableName: false, InternalMode.Disabled);
		AddChild(field3428_A, forceReadableName: false, InternalMode.Disabled);
		field3432_A = Type1419_p.Method14071_A(Type870_c.Method6855_b("Tidak ada sinyal"), 18, new Color("#6C8F7A"), false, HorizontalAlignment.Left);
		field3432_A.AddThemeFontOverride("font", Mono);
		field3432_A.HorizontalAlignment = HorizontalAlignment.Center;
		field3432_A.VerticalAlignment = VerticalAlignment.Center;
		field3432_A.Position = rect.Position;
		field3432_A.Size = rect.Size;
		AddChild(field3432_A, forceReadableName: false, InternalMode.Disabled);
		AddChild(new Type412_b
		{
			Position = rect.Position,
			Size = rect.Size,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
	}

	private Rect2 Method3045_A()
	{
		return new Rect2(14f, 14f, 328f, 392f);
	}

	public void Method3046_a()
	{
		On = true;
		field3432_A.Visible = false;
		QueueRedraw();
	}

	public void Method3047_B()
	{
		On = false;
		foreach (Node child in field3429_A.GetChildren())
		{
			child.QueueFree();
		}
		field3430_A = null;
		field3432_A.Visible = true;
		QueueRedraw();
	}

	public void Method3048_A(string P_0, bool P_1 = false, bool P_2 = false)
	{
		RichTextLabel richTextLabel = new RichTextLabel
		{
			BbcodeEnabled = true,
			FitContent = true,
			ScrollActive = false,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			Text = P_0
		};
		richTextLabel.AddThemeFontOverride("normal_font", Mono);
		richTextLabel.AddThemeFontSizeOverride("normal_font_size", P_1 ? 21 : 15);
		richTextLabel.AddThemeColorOverride("default_color", new Color("#D6E9DC"));
		richTextLabel.AddThemeConstantOverride("line_separation", 0);
		field3429_A.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		if (P_2)
		{
			field3430_A = richTextLabel;
			field3431_A = P_0;
		}
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(field3428_A))
			{
				field3428_A.ScrollVertical = (int)field3428_A.GetVScrollBar().MaxValue;
			}
		}).CallDeferred();
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(field3428_A))
			{
				field3428_A.ScrollVertical = (int)field3428_A.GetVScrollBar().MaxValue;
			}
		}).CallDeferred();
	}

	public override void _Process(double P_0)
	{
		field3433_c += (float)P_0;
		if (!On)
		{
			field3432_A.Modulate = new Color(1f, 1f, 1f, 0.55f + 0.45f * Mathf.Sin(field3433_c * 2.4f));
		}
		if (field3430_A != null && GodotObject.IsInstanceValid(field3430_A))
		{
			string text = field3431_A + ((Mathf.PosMod(field3433_c, 1f) < 0.55f) ? "[color=#9FE8B0]█[/color]" : " ");
			if (field3430_A.Text != text)
			{
				field3430_A.Text = text;
			}
		}
	}

	public override void _Draw()
	{
		float num = 432f;
		float num2 = 178f;
		DrawRect(new Rect2(num2 - 26f, num - 4f, 52f, 34f), new Color("#3A404C"));
		DrawStyleBox(Type1419_p.Method14062_A(new Color("#4A5160"), 8, 2, new Color("#6A7385"), 6), new Rect2(num2 - 84f, num + 46f - 16f, 168f, 16f));
		DrawStyleBox(Type1419_p.Method14062_A(field3434_A, 14, 3, field3435_a, 8), new Rect2(0f, 0f, 356f, num));
		Rect2 rect = Method3045_A();
		DrawStyleBox(Type1419_p.Method14062_A(On ? field3437_b : field3436_B, 6, 2, new Color("#0B0E12")), rect);
		if (On)
		{
			DrawStyleBox(Type1419_p.Method14062_A(new Color(field3438_C, 0.035f), 6), rect.Grow(-2f));
		}
		string text = "NUSATRON";
		Vector2 stringSize = Type1419_p.FontBold.GetStringSize(text, HorizontalAlignment.Left, -1f, 12, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		DrawString(Type1419_p.FontBold, new Vector2(num2 - stringSize.X / 2f, 423f), text, HorizontalAlignment.Left, -1f, 12, new Color("#7B8494"), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawCircle(new Vector2(332f, 419f), 4f, On ? new Color("#6CF08A") : new Color("#4A3A2A"));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type409_A.field3439_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type409_A.field3440_a, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type409_A.field3441_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type409_A.field3442_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type409_A.field3443_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "big", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "cursor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type409_A.field3444_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type409_A.field3445_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type409_A.field3439_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type409_A.field3440_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method3045_A());
			return true;
		}
		if (method == Type409_A.field3441_B && P_1.Count == 0)
		{
			Method3046_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type409_A.field3442_b && P_1.Count == 0)
		{
			Method3047_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type409_A.field3443_C && P_1.Count == 3)
		{
			Method3048_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type409_A.field3444_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type409_A.field3445_D && P_1.Count == 0)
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
		if (method == Type409_A.field3439_A)
		{
			return true;
		}
		if (method == Type409_A.field3440_a)
		{
			return true;
		}
		if (method == Type409_A.field3441_B)
		{
			return true;
		}
		if (method == Type409_A.field3442_b)
		{
			return true;
		}
		if (method == Type409_A.field3443_C)
		{
			return true;
		}
		if (method == Type409_A.field3444_c)
		{
			return true;
		}
		if (method == Type409_A.field3445_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type410_a.field3446_A)
		{
			On = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type410_a.field3448_B)
		{
			field3428_A = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == Type410_a.field3449_b)
		{
			field3429_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type410_a.field3450_C)
		{
			field3430_A = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type410_a.field3451_c)
		{
			field3431_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type410_a.field3452_D)
		{
			field3432_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type410_a.field3453_d)
		{
			field3433_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type410_a.field3446_A)
		{
			value = VariantUtils.CreateFrom<bool>(On);
			return true;
		}
		if (name == Type410_a.field3447_a)
		{
			value = VariantUtils.CreateFrom<int>(Lines);
			return true;
		}
		if (name == Type410_a.field3448_B)
		{
			value = VariantUtils.CreateFrom(in field3428_A);
			return true;
		}
		if (name == Type410_a.field3449_b)
		{
			value = VariantUtils.CreateFrom(in field3429_A);
			return true;
		}
		if (name == Type410_a.field3450_C)
		{
			value = VariantUtils.CreateFrom(in field3430_A);
			return true;
		}
		if (name == Type410_a.field3451_c)
		{
			value = VariantUtils.CreateFrom(in field3431_A);
			return true;
		}
		if (name == Type410_a.field3452_D)
		{
			value = VariantUtils.CreateFrom(in field3432_A);
			return true;
		}
		if (name == Type410_a.field3453_d)
		{
			value = VariantUtils.CreateFrom(in field3433_c);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type410_a.field3446_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type410_a.field3447_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type410_a.field3448_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type410_a.field3449_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type410_a.field3450_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type410_a.field3451_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type410_a.field3452_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type410_a.field3453_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type410_a.field3446_A, Variant.From<bool>(On));
		P_0.AddProperty(Type410_a.field3448_B, Variant.From(in field3428_A));
		P_0.AddProperty(Type410_a.field3449_b, Variant.From(in field3429_A));
		P_0.AddProperty(Type410_a.field3450_C, Variant.From(in field3430_A));
		P_0.AddProperty(Type410_a.field3451_c, Variant.From(in field3431_A));
		P_0.AddProperty(Type410_a.field3452_D, Variant.From(in field3432_A));
		P_0.AddProperty(Type410_a.field3453_d, Variant.From(in field3433_c));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type410_a.field3446_A, out var value))
		{
			On = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type410_a.field3448_B, out var value2))
		{
			field3428_A = value2.As<ScrollContainer>();
		}
		if (P_0.TryGetProperty(Type410_a.field3449_b, out var value3))
		{
			field3429_A = value3.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type410_a.field3450_C, out var value4))
		{
			field3430_A = value4.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type410_a.field3451_c, out var value5))
		{
			field3431_A = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type410_a.field3452_D, out var value6))
		{
			field3432_A = value6.As<Label>();
		}
		if (P_0.TryGetProperty(Type410_a.field3453_d, out var value7))
		{
			field3433_c = value7.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method3061_b()
	{
		if (GodotObject.IsInstanceValid(field3428_A))
		{
			field3428_A.ScrollVertical = (int)field3428_A.GetVScrollBar().MaxValue;
		}
	}

	[CompilerGenerated]
	private void Method3062_C()
	{
		if (GodotObject.IsInstanceValid(field3428_A))
		{
			field3428_A.ScrollVertical = (int)field3428_A.GetVScrollBar().MaxValue;
		}
	}
}
