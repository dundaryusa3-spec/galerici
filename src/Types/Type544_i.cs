using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_G;
using Recovered_c;

namespace Recovered_a;

public class Type544_i : Control
{
	public class Type545_A : MethodName
	{
		public static readonly StringName field4813_A = "Detach";

		public static readonly StringName field4814_a = "_Process";

		public static readonly StringName field4815_B = "_Draw";
	}

	public class Type546_a : PropertyName
	{
		public static readonly StringName field4816_A = "_game";

		public static readonly StringName field4817_a = "_time";

		public static readonly StringName field4818_B = "_phase";

		public static readonly StringName field4819_b = "_trace";

		public static readonly StringName field4820_C = "_ghost";
	}

	public class Type547_B : SignalName
	{
	}

	private ScopeGame field4804_A;

	private float field4805_A;

	private float field4806_a;

	private static readonly Color field4807_A = new Color("#06231B");

	private static readonly Color field4808_a = new Color("#1D5A45");

	private static readonly Color field4809_B = new Color("#2F8566");

	private static readonly Color field4810_b = new Color("#9BFFC0");

	private Vector2[] field4811_A = Array.Empty<Vector2>();

	private Vector2[] field4812_a = Array.Empty<Vector2>();

	public Type544_i()
		: this(null)
	{
	}

	public Type544_i(ScopeGame P_0)
	{
		field4804_A = P_0;
		base.Name = "ScopeScreen";
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(332f, 265.6f);
		base.ClipContents = true;
	}

	internal void Method4054_A()
	{
		field4804_A = null;
	}

	public override void _Process(double P_0)
	{
		field4805_A += (float)P_0;
		if (field4804_A != null && !field4804_A.Locked)
		{
			field4806_a += (float)P_0 * 1.9f;
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawStyleBox(rect: new Rect2(Vector2.Zero, base.Size), styleBox: Type1419_p.Method14062_A(field4807_A, 10, 3, new Color("#11161C")));
		float num = base.Size.X / 10f;
		float num2 = base.Size.Y / 8f;
		for (int i = 1; i < 10; i++)
		{
			DrawLine(new Vector2((float)i * num, 3f), new Vector2((float)i * num, base.Size.Y - 3f), (i == 5) ? field4809_B : field4808_a, (i == 5) ? 2f : 1f);
		}
		for (int j = 1; j < 8; j++)
		{
			DrawLine(new Vector2(3f, (float)j * num2), new Vector2(base.Size.X - 3f, (float)j * num2), (j == 4) ? field4809_B : field4808_a, (j == 4) ? 2f : 1f);
		}
		if (field4804_A == null)
		{
			return;
		}
		float num3 = base.Size.Y * 0.5f;
		ScopeGame.Type521_C selected = field4804_A.Selected;
		float num4 = field4804_A.PeakDiv * num2;
		float waves = field4804_A.Waves;
		int num5 = Mathf.FloorToInt(field4805_A * 18f);
		float num6 = field4804_A.Unsteady * 0.045f;
		if (field4804_A.NeedsTrigger)
		{
			float num7 = num3 - (float)field4804_A.Trigger * num2;
			DrawColoredPolygon(new Vector2[3]
			{
				new Vector2(2f, num7 - 7f),
				new Vector2(14f, num7),
				new Vector2(2f, num7 + 7f)
			}, field4804_A.Locked ? field4810_b : Type1419_p.field13950_h);
		}
		if (selected == null)
		{
			DrawLine(new Vector2(4f, num3), new Vector2(base.Size.X - 4f, num3), new Color(field4810_b, 0.8f), 2.5f, antialiased: true);
			return;
		}
		if (waves > 24f)
		{
			float num8 = Mathf.Max(4f, num3 - num4);
			float num9 = Mathf.Min(base.Size.Y - 4f, num3 + num4);
			DrawRect(new Rect2(4f, num8, base.Size.X - 8f, Mathf.Max(3f, num9 - num8)), new Color(field4810_b, 0.55f));
			return;
		}
		int num10 = Mathf.Clamp(Mathf.CeilToInt(base.Size.X / 2f), 16, 400);
		if (field4811_A.Length != num10 + 1)
		{
			field4811_A = new Vector2[num10 + 1];
			field4812_a = new Vector2[num10 + 1];
		}
		for (int k = 0; k <= num10; k++)
		{
			float num11 = field4806_a + waves * (float)k / (float)num10;
			float num12 = field4804_A.Method3887_A(selected, num11, false, k, num5);
			if (num6 > 0f)
			{
				num12 += num6 * Mathf.Sin(field4805_A * 23f + (float)k * 0.31f) + num6 * 0.6f * Mathf.Sin(field4805_A * 7.3f);
			}
			float x = 4f + (base.Size.X - 8f) * (float)k / (float)num10;
			field4811_A[k] = new Vector2(x, Mathf.Clamp(num3 - num12 * num4, 4f, base.Size.Y - 4f));
			field4812_a[k] = new Vector2(x, Mathf.Clamp(num3 - field4804_A.Method3887_A(selected, num11, true) * num4, 4f, base.Size.Y - 4f));
		}
		if (field4804_A.ShowGhost)
		{
			DrawPolyline(field4812_a, new Color(Type1419_p.field13943_E, 0.42f), 5f, antialiased: true);
		}
		DrawPolyline(field4811_A, new Color(field4810_b, 0.25f), 7f, antialiased: true);
		DrawPolyline(field4811_A, field4810_b, 2.6f, antialiased: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type545_A.field4813_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type545_A.field4814_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type545_A.field4815_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type545_A.field4813_A && P_1.Count == 0)
		{
			Method4054_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type545_A.field4814_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type545_A.field4815_B && P_1.Count == 0)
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
		if (method == Type545_A.field4813_A)
		{
			return true;
		}
		if (method == Type545_A.field4814_a)
		{
			return true;
		}
		if (method == Type545_A.field4815_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type546_a.field4816_A)
		{
			field4804_A = VariantUtils.ConvertTo<ScopeGame>(in value);
			return true;
		}
		if (name == Type546_a.field4817_a)
		{
			field4805_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type546_a.field4818_B)
		{
			field4806_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type546_a.field4819_b)
		{
			field4811_A = VariantUtils.ConvertTo<Vector2[]>(in value);
			return true;
		}
		if (name == Type546_a.field4820_C)
		{
			field4812_a = VariantUtils.ConvertTo<Vector2[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type546_a.field4816_A)
		{
			value = VariantUtils.CreateFrom(in field4804_A);
			return true;
		}
		if (name == Type546_a.field4817_a)
		{
			value = VariantUtils.CreateFrom(in field4805_A);
			return true;
		}
		if (name == Type546_a.field4818_B)
		{
			value = VariantUtils.CreateFrom(in field4806_a);
			return true;
		}
		if (name == Type546_a.field4819_b)
		{
			value = VariantUtils.CreateFrom(in field4811_A);
			return true;
		}
		if (name == Type546_a.field4820_C)
		{
			value = VariantUtils.CreateFrom(in field4812_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type546_a.field4816_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type546_a.field4817_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type546_a.field4818_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector2Array, Type546_a.field4819_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector2Array, Type546_a.field4820_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type546_a.field4816_A, Variant.From(in field4804_A));
		P_0.AddProperty(Type546_a.field4817_a, Variant.From(in field4805_A));
		P_0.AddProperty(Type546_a.field4818_B, Variant.From(in field4806_a));
		P_0.AddProperty(Type546_a.field4819_b, Variant.From(in field4811_A));
		P_0.AddProperty(Type546_a.field4820_C, Variant.From(in field4812_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type546_a.field4816_A, out var value))
		{
			field4804_A = value.As<ScopeGame>();
		}
		if (P_0.TryGetProperty(Type546_a.field4817_a, out var value2))
		{
			field4805_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type546_a.field4818_B, out var value3))
		{
			field4806_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type546_a.field4819_b, out var value4))
		{
			field4811_A = value4.As<Vector2[]>();
		}
		if (P_0.TryGetProperty(Type546_a.field4820_C, out var value5))
		{
			field4812_a = value5.As<Vector2[]>();
		}
	}
}
