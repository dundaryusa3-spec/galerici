using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type317_Y : Control
{
	public class Type318_A : MethodName
	{
		public static readonly StringName field2494_A = "_Ready";

		public static readonly StringName field2495_a = "Pulse";

		public static readonly StringName field2496_B = "_Process";

		public static readonly StringName field2497_b = "_Draw";
	}

	public class Type319_a : PropertyName
	{
		public static readonly StringName field2498_A = "Value";

		public static readonly StringName field2499_a = "Target";

		public static readonly StringName field2500_B = "_value";

		public static readonly StringName field2501_b = "_drawn";

		public static readonly StringName field2502_C = "_pulse";
	}

	public class Type320_B : SignalName
	{
	}

	public float field2490_A = 0.95f;

	private float field2491_a;

	private float field2492_B;

	private float field2493_b;

	public float Value
	{
		get
		{
			return field2491_a;
		}
		set
		{
			field2491_a = Mathf.Clamp(value, 0f, 1f);
		}
	}

	public Type317_Y()
	{
		base.CustomMinimumSize = new Vector2(700f, 66f);
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public void Method2322_A()
	{
		field2493_b = 1f;
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		float num = (float)P_0;
		float num2 = Mathf.Lerp(field2492_B, field2491_a, Type1078_Z.Method10151_A(12f, num));
		if (Mathf.Abs(num2 - field2491_a) < 0.0005f)
		{
			num2 = field2491_a;
		}
		if (!Mathf.IsEqualApprox(num2, field2492_B) || field2493_b > 0f)
		{
			field2492_B = num2;
			field2493_b = Mathf.Max(0f, field2493_b - num * 2.6f);
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.88f), 18, 3, new Color(0.24f, 0.28f, 0.34f, 0.9f), 10), rect);
		Font fontBold = Type1419_p.FontBold;
		string text = Type870_c.Method6855_b("KOTOR");
		string text2 = Type870_c.Method6855_b("KINCLONG");
		float x = fontBold.GetStringSize(text, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		float x2 = fontBold.GetStringSize(text2, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		float y = base.Size.Y * 0.5f + (fontBold.GetAscent(24) - fontBold.GetDescent(24)) * 0.5f;
		bool flag = field2492_B >= field2490_A - 0.001f;
		DrawString(fontBold, new Vector2(22f, y), text, HorizontalAlignment.Left, -1f, 24, new Color(Type1419_p.field13956_k, flag ? 0.45f : 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontBold, new Vector2(base.Size.X - 22f - x2, y), text2, HorizontalAlignment.Left, -1f, 24, flag ? Type1419_p.field13945_F.Lightened(0.25f) : new Color(Type1419_p.field13956_k, 0.55f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		Rect2 rect2 = new Rect2(22f + x + 16f, base.Size.Y * 0.5f - 13f, base.Size.X - 44f - x - x2 - 32f, 26f);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.04f, 0.05f, 0.07f, 0.9f), 9), rect2);
		Rect2 rect3 = rect2.Grow(-4f);
		if (field2492_B > 0.003f)
		{
			Color color = Type1419_p.field13943_E.Lerp(Type1419_p.field13945_F, Mathf.SmoothStep(0.45f, 0.95f, field2492_B)).Lightened(0.25f * field2493_b);
			Rect2 rect4 = new Rect2(rect3.Position, new Vector2(rect3.Size.X * field2492_B, rect3.Size.Y));
			DrawStyleBox(Type1419_p.Method14062_A(color, 6), rect4);
			DrawRect(new Rect2(rect4.Position + new Vector2(3f, 2f), new Vector2(Mathf.Max(0f, rect4.Size.X - 6f), 4f)), new Color(1f, 1f, 1f, 0.28f));
		}
		for (int i = 1; i < 4; i++)
		{
			float x3 = rect3.Position.X + rect3.Size.X * (float)i * 0.25f;
			DrawLine(new Vector2(x3, rect3.Position.Y + 3f), new Vector2(x3, rect3.End.Y - 3f), new Color(0f, 0f, 0f, 0.35f), 2f);
		}
		float num = rect3.Position.X + rect3.Size.X * field2490_A;
		DrawLine(new Vector2(num, rect2.Position.Y - 7f), new Vector2(num, rect2.End.Y + 7f), Type1419_p.field13953_J, 7f);
		DrawLine(new Vector2(num, rect2.Position.Y - 7f), new Vector2(num, rect2.End.Y + 7f), flag ? Type1419_p.field13945_F.Lightened(0.3f) : Type1419_p.field13956_k, 3f);
		Vector2[] points = new Vector2[3]
		{
			new Vector2(num, rect2.Position.Y - 8f),
			new Vector2(num - 9f, rect2.Position.Y - 20f),
			new Vector2(num + 9f, rect2.Position.Y - 20f)
		};
		DrawColoredPolygon(points, flag ? Type1419_p.field13945_F.Lightened(0.3f) : Type1419_p.field13943_E);
		if (field2493_b > 0f)
		{
			DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, 0.16f * field2493_b), 18), rect);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type318_A.field2494_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type318_A.field2495_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type318_A.field2496_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type318_A.field2497_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type318_A.field2494_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type318_A.field2495_a && P_1.Count == 0)
		{
			Method2322_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type318_A.field2496_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type318_A.field2497_b && P_1.Count == 0)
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
		if (method == Type318_A.field2494_A)
		{
			return true;
		}
		if (method == Type318_A.field2495_a)
		{
			return true;
		}
		if (method == Type318_A.field2496_B)
		{
			return true;
		}
		if (method == Type318_A.field2497_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type319_a.field2498_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type319_a.field2499_a)
		{
			field2490_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type319_a.field2500_B)
		{
			field2491_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type319_a.field2501_b)
		{
			field2492_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type319_a.field2502_C)
		{
			field2493_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type319_a.field2498_A)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == Type319_a.field2499_a)
		{
			value = VariantUtils.CreateFrom(in field2490_A);
			return true;
		}
		if (name == Type319_a.field2500_B)
		{
			value = VariantUtils.CreateFrom(in field2491_a);
			return true;
		}
		if (name == Type319_a.field2501_b)
		{
			value = VariantUtils.CreateFrom(in field2492_B);
			return true;
		}
		if (name == Type319_a.field2502_C)
		{
			value = VariantUtils.CreateFrom(in field2493_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type319_a.field2499_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type319_a.field2498_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type319_a.field2500_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type319_a.field2501_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type319_a.field2502_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type319_a.field2498_A, Variant.From<float>(Value));
		P_0.AddProperty(Type319_a.field2499_a, Variant.From(in field2490_A));
		P_0.AddProperty(Type319_a.field2500_B, Variant.From(in field2491_a));
		P_0.AddProperty(Type319_a.field2501_b, Variant.From(in field2492_B));
		P_0.AddProperty(Type319_a.field2502_C, Variant.From(in field2493_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type319_a.field2498_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type319_a.field2499_a, out var value2))
		{
			field2490_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type319_a.field2500_B, out var value3))
		{
			field2491_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type319_a.field2501_b, out var value4))
		{
			field2492_B = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type319_a.field2502_C, out var value5))
		{
			field2493_b = value5.As<float>();
		}
	}
}
