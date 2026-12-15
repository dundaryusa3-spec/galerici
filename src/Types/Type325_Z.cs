using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type325_Z : Control
{
	public class Type326_A : MethodName
	{
		public static readonly StringName field2526_A = "_Ready";

		public static readonly StringName field2527_a = "Finish";

		public static readonly StringName field2528_B = "_Process";

		public static readonly StringName field2529_b = "_Draw";
	}

	public class Type327_a : PropertyName
	{
		public static readonly StringName field2530_A = "Passes";

		public static readonly StringName field2531_a = "Need";

		public static readonly StringName field2532_B = "Near";

		public static readonly StringName field2533_b = "_passes";

		public static readonly StringName field2534_C = "_pop";

		public static readonly StringName field2535_c = "_near";

		public static readonly StringName field2536_D = "_fade";

		public static readonly StringName field2537_d = "_finished";
	}

	public class Type328_B : SignalName
	{
	}

	public int field2519_A = 3;

	public bool field2520_A;

	private int field2521_a;

	private float field2522_A;

	private float field2523_a;

	private float field2524_B = 1f;

	private bool field2525_a;

	public int Passes
	{
		get
		{
			return field2521_a;
		}
		set
		{
			if (value != field2521_a)
			{
				field2521_a = value;
				field2522_A = 1f;
				QueueRedraw();
			}
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(120f, 52f);
		base.Size = base.CustomMinimumSize;
		base.PivotOffset = new Vector2(base.Size.X * 0.5f, base.Size.Y);
	}

	public void Method2359_A()
	{
		field2525_a = true;
		field2521_a = field2519_A;
		field2522_A = 1f;
	}

	public override void _Process(double P_0)
	{
		float num = (float)P_0;
		field2523_a = Mathf.MoveToward(field2523_a, (field2520_A && !field2525_a) ? 1f : 0f, num * 7f);
		if (field2522_A > 0f)
		{
			field2522_A = Mathf.Max(0f, field2522_A - num * 4f);
		}
		if (field2525_a)
		{
			field2524_B = Mathf.MoveToward(field2524_B, 0f, num * 2.2f);
			base.Modulate = new Color(1f, 1f, 1f, Mathf.Clamp(field2524_B * 1.6f, 0f, 1f));
			if (field2524_B <= 0f)
			{
				base.Visible = false;
			}
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		float num = 19f;
		float num2 = (float)field2519_A * num + 14f;
		float num3 = 22f;
		Rect2 rect = new Rect2((base.Size.X - num2) * 0.5f, base.Size.Y - num3, num2, num3);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.09f, 0.1f, 0.13f, 0.86f), 11, 2, new Color(0.3f, 0.62f, 0.54f, 0.95f), 5), rect);
		for (int i = 0; i < field2519_A; i++)
		{
			Vector2 position = new Vector2(rect.Position.X + 7f + num * ((float)i + 0.5f), rect.Position.Y + num3 * 0.5f);
			bool flag = i < field2521_a;
			float radius = ((flag && i == field2521_a - 1) ? (5.5f + 3.5f * field2522_A) : 5.5f);
			DrawCircle(position, radius, flag ? Type1419_p.field13945_F.Lightened(0.2f) : new Color(1f, 1f, 1f, 0.22f));
		}
		if (!(field2523_a <= 0.01f))
		{
			Font fontBold = Type1419_p.FontBold;
			string text = Type870_c.Method6855_b("GOSOK!");
			Vector2 stringSize = fontBold.GetStringSize(text, HorizontalAlignment.Left, -1f, 20, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 pos = new Vector2((base.Size.X - stringSize.X) * 0.5f, rect.Position.Y - 9f);
			DrawStringOutline(fontBold, pos, text, HorizontalAlignment.Left, -1f, 20, 7, new Color(0.08f, 0.08f, 0.1f, 0.9f * field2523_a), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontBold, pos, text, HorizontalAlignment.Left, -1f, 20, new Color(new Color("#7FE0C4"), field2523_a), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type326_A.field2526_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type326_A.field2527_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type326_A.field2528_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type326_A.field2529_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type326_A.field2526_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type326_A.field2527_a && P_1.Count == 0)
		{
			Method2359_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type326_A.field2528_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type326_A.field2529_b && P_1.Count == 0)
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
		if (method == Type326_A.field2526_A)
		{
			return true;
		}
		if (method == Type326_A.field2527_a)
		{
			return true;
		}
		if (method == Type326_A.field2528_B)
		{
			return true;
		}
		if (method == Type326_A.field2529_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type327_a.field2530_A)
		{
			Passes = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type327_a.field2531_a)
		{
			field2519_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type327_a.field2532_B)
		{
			field2520_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type327_a.field2533_b)
		{
			field2521_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type327_a.field2534_C)
		{
			field2522_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type327_a.field2535_c)
		{
			field2523_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type327_a.field2536_D)
		{
			field2524_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type327_a.field2537_d)
		{
			field2525_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type327_a.field2530_A)
		{
			value = VariantUtils.CreateFrom<int>(Passes);
			return true;
		}
		if (name == Type327_a.field2531_a)
		{
			value = VariantUtils.CreateFrom(in field2519_A);
			return true;
		}
		if (name == Type327_a.field2532_B)
		{
			value = VariantUtils.CreateFrom(in field2520_A);
			return true;
		}
		if (name == Type327_a.field2533_b)
		{
			value = VariantUtils.CreateFrom(in field2521_a);
			return true;
		}
		if (name == Type327_a.field2534_C)
		{
			value = VariantUtils.CreateFrom(in field2522_A);
			return true;
		}
		if (name == Type327_a.field2535_c)
		{
			value = VariantUtils.CreateFrom(in field2523_a);
			return true;
		}
		if (name == Type327_a.field2536_D)
		{
			value = VariantUtils.CreateFrom(in field2524_B);
			return true;
		}
		if (name == Type327_a.field2537_d)
		{
			value = VariantUtils.CreateFrom(in field2525_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type327_a.field2531_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type327_a.field2530_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type327_a.field2532_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type327_a.field2533_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type327_a.field2534_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type327_a.field2535_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type327_a.field2536_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type327_a.field2537_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type327_a.field2530_A, Variant.From<int>(Passes));
		P_0.AddProperty(Type327_a.field2531_a, Variant.From(in field2519_A));
		P_0.AddProperty(Type327_a.field2532_B, Variant.From(in field2520_A));
		P_0.AddProperty(Type327_a.field2533_b, Variant.From(in field2521_a));
		P_0.AddProperty(Type327_a.field2534_C, Variant.From(in field2522_A));
		P_0.AddProperty(Type327_a.field2535_c, Variant.From(in field2523_a));
		P_0.AddProperty(Type327_a.field2536_D, Variant.From(in field2524_B));
		P_0.AddProperty(Type327_a.field2537_d, Variant.From(in field2525_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type327_a.field2530_A, out var value))
		{
			Passes = value.As<int>();
		}
		if (P_0.TryGetProperty(Type327_a.field2531_a, out var value2))
		{
			field2519_A = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type327_a.field2532_B, out var value3))
		{
			field2520_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type327_a.field2533_b, out var value4))
		{
			field2521_a = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type327_a.field2534_C, out var value5))
		{
			field2522_A = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type327_a.field2535_c, out var value6))
		{
			field2523_a = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type327_a.field2536_D, out var value7))
		{
			field2524_B = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type327_a.field2537_d, out var value8))
		{
			field2525_a = value8.As<bool>();
		}
	}
}
