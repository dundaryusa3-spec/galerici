using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_D;

public class Type1788_I : Control
{
	public class Type1789_A : MethodName
	{
		public static readonly StringName field15538_A = "_Ready";

		public static readonly StringName field15539_a = "_Process";

		public static readonly StringName field15540_B = "Layout";

		public static readonly StringName field15541_b = "Show";

		public static readonly StringName field15542_C = "Apply";
	}

	public class Type1790_a : PropertyName
	{
		public static readonly StringName field15543_A = "_label";

		public static readonly StringName field15544_a = "_current";

		public static readonly StringName field15545_B = "_pending";

		public static readonly StringName field15546_b = "_currentWidth";

		public static readonly StringName field15547_C = "_pendingWidth";

		public static readonly StringName field15548_c = "_tween";

		public static readonly StringName field15549_D = "RightLimit";

		public static readonly StringName field15550_d = "LeftLimit";
	}

	public class Type1791_B : SignalName
	{
	}

	private RichTextLabel field15529_A;

	private string field15530_A = "";

	private string field15531_a;

	private float field15532_A;

	private float field15533_a;

	private Tween field15534_A;

	private const int field15535_A = 26;

	public float field15536_B;

	public float field15537_b = 40f;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		field15529_A = Type2049_R.Method17863_A("");
		field15529_A.FitContent = false;
		AddChild(field15529_A, forceReadableName: false, InternalMode.Disabled);
		base.Resized += Method16056_a;
	}

	public override void _Process(double P_0)
	{
		if (IsVisibleInTree())
		{
			Method16056_a();
		}
	}

	public Rect2? Method16055_A()
	{
		if (field15529_A == null || !(field15532_A > 0f))
		{
			return null;
		}
		return field15529_A.GetGlobalRect();
	}

	public void Method16056_a()
	{
		if (field15529_A != null)
		{
			float num = ((field15536_B > 0f) ? Mathf.Min(field15536_B, base.Size.X - 24f) : (base.Size.X - 24f));
			float b = Mathf.Max(200f, num - field15537_b);
			float num2 = Mathf.Round(Mathf.Min(field15532_A + 28f, b));
			float num3 = Mathf.Clamp(base.Size.X * 0.5f, field15537_b + num2 * 0.5f, Mathf.Max(field15537_b + num2 * 0.5f, num - num2 * 0.5f));
			float num4 = Mathf.Max(36f, field15529_A.GetContentHeight());
			Vector2 vector = new Vector2(num2, num4);
			if (!field15529_A.Size.IsEqualApprox(vector))
			{
				field15529_A.Size = vector;
			}
			Vector2 vector2 = new Vector2(Mathf.Round(num3 - num2 * 0.5f), base.Size.Y - num4);
			if (!field15529_A.Position.IsEqualApprox(vector2))
			{
				field15529_A.Position = vector2;
			}
		}
	}

	public void Method16057_A(string P_0, string P_1 = null)
	{
		if (Type976_p.IsMobile && !string.IsNullOrEmpty(P_0))
		{
			P_0 = Type1076_Y.Method10137_a(Regex.Replace(P_0, "\\[[A-Z]\\]\\s+", ""));
		}
		bool flag = !string.IsNullOrEmpty(P_1);
		string text = "[center]" + (flag ? (Type1419_p.Method14091_A(P_1, Type1419_p.field13943_E) + " ") : "") + Type2049_R.Method17851_A(P_0) + "[/center]";
		if (text == field15530_A || text == field15531_a)
		{
			return;
		}
		float x = Type1419_p.FontBold.GetStringSize((flag ? (P_1 + " ") : "") + P_0, HorizontalAlignment.Left, -1f, 26, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		if (field15530_A.Length == 0 || !IsVisibleInTree())
		{
			Method16058_A(text, x);
			return;
		}
		field15531_a = text;
		field15533_a = x;
		field15534_A?.Kill();
		field15534_A = CreateTween();
		field15534_A.TweenProperty(field15529_A, "modulate:a", 0f, 0.14000000059604645);
		field15534_A.TweenCallback(Callable.From(delegate
		{
			if (field15531_a != null)
			{
				Method16058_A(field15531_a, field15533_a);
			}
		}));
		field15534_A.TweenProperty(field15529_A, "modulate:a", 1f, 0.20000000298023224);
	}

	private void Method16058_A(string P_0, float P_1)
	{
		field15530_A = P_0;
		field15532_A = P_1;
		field15531_a = null;
		field15529_A.Text = P_0;
		Method16056_a();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1789_A.field15538_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1789_A.field15539_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1789_A.field15540_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1789_A.field15541_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "prefix", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1789_A.field15542_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1789_A.field15538_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1789_A.field15539_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1789_A.field15540_B && P_1.Count == 0)
		{
			Method16056_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1789_A.field15541_b && P_1.Count == 2)
		{
			Method16057_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1789_A.field15542_C && P_1.Count == 2)
		{
			Method16058_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1789_A.field15538_A)
		{
			return true;
		}
		if (method == Type1789_A.field15539_a)
		{
			return true;
		}
		if (method == Type1789_A.field15540_B)
		{
			return true;
		}
		if (method == Type1789_A.field15541_b)
		{
			return true;
		}
		if (method == Type1789_A.field15542_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1790_a.field15543_A)
		{
			field15529_A = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type1790_a.field15544_a)
		{
			field15530_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1790_a.field15545_B)
		{
			field15531_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1790_a.field15546_b)
		{
			field15532_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1790_a.field15547_C)
		{
			field15533_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1790_a.field15548_c)
		{
			field15534_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type1790_a.field15549_D)
		{
			field15536_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1790_a.field15550_d)
		{
			field15537_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1790_a.field15543_A)
		{
			value = VariantUtils.CreateFrom(in field15529_A);
			return true;
		}
		if (name == Type1790_a.field15544_a)
		{
			value = VariantUtils.CreateFrom(in field15530_A);
			return true;
		}
		if (name == Type1790_a.field15545_B)
		{
			value = VariantUtils.CreateFrom(in field15531_a);
			return true;
		}
		if (name == Type1790_a.field15546_b)
		{
			value = VariantUtils.CreateFrom(in field15532_A);
			return true;
		}
		if (name == Type1790_a.field15547_C)
		{
			value = VariantUtils.CreateFrom(in field15533_a);
			return true;
		}
		if (name == Type1790_a.field15548_c)
		{
			value = VariantUtils.CreateFrom(in field15534_A);
			return true;
		}
		if (name == Type1790_a.field15549_D)
		{
			value = VariantUtils.CreateFrom(in field15536_B);
			return true;
		}
		if (name == Type1790_a.field15550_d)
		{
			value = VariantUtils.CreateFrom(in field15537_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1790_a.field15543_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1790_a.field15544_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1790_a.field15545_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1790_a.field15546_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1790_a.field15547_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1790_a.field15548_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1790_a.field15549_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1790_a.field15550_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1790_a.field15543_A, Variant.From(in field15529_A));
		P_0.AddProperty(Type1790_a.field15544_a, Variant.From(in field15530_A));
		P_0.AddProperty(Type1790_a.field15545_B, Variant.From(in field15531_a));
		P_0.AddProperty(Type1790_a.field15546_b, Variant.From(in field15532_A));
		P_0.AddProperty(Type1790_a.field15547_C, Variant.From(in field15533_a));
		P_0.AddProperty(Type1790_a.field15548_c, Variant.From(in field15534_A));
		P_0.AddProperty(Type1790_a.field15549_D, Variant.From(in field15536_B));
		P_0.AddProperty(Type1790_a.field15550_d, Variant.From(in field15537_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1790_a.field15543_A, out var value))
		{
			field15529_A = value.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15544_a, out var value2))
		{
			field15530_A = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15545_B, out var value3))
		{
			field15531_a = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15546_b, out var value4))
		{
			field15532_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15547_C, out var value5))
		{
			field15533_a = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15548_c, out var value6))
		{
			field15534_A = value6.As<Tween>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15549_D, out var value7))
		{
			field15536_B = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type1790_a.field15550_d, out var value8))
		{
			field15537_b = value8.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method16068_B()
	{
		if (field15531_a != null)
		{
			Method16058_A(field15531_a, field15533_a);
		}
	}
}
