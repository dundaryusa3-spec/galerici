using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;

namespace Recovered_A;

public class Type194_N : Control
{
	public class Type195_A : MethodName
	{
		public static readonly StringName field1859_A = "_Ready";

		public static readonly StringName field1860_a = "_Process";

		public static readonly StringName field1861_B = "_Draw";
	}

	public class Type196_a : PropertyName
	{
		public static readonly StringName field1862_A = "Dot";

		public static readonly StringName field1863_a = "Gap";

		public static readonly StringName field1864_B = "_count";

		public static readonly StringName field1865_b = "_done";

		public static readonly StringName field1866_C = "_current";

		public static readonly StringName field1867_c = "_pulse";
	}

	public class Type197_B : SignalName
	{
	}

	public float field1852_A = 18f;

	public float field1853_a = 9f;

	private int field1854_A;

	private int field1855_a;

	private int field1856_B = -1;

	private readonly List<float> field1857_A = new List<float>();

	private float field1858_B;

	public void Method1565_A(int P_0, int P_1, int P_2, IReadOnlyList<float> P_3)
	{
		field1854_A = Mathf.Max(0, P_0);
		field1855_a = Mathf.Max(0, P_1);
		field1856_B = P_2;
		field1857_A.Clear();
		if (P_3 != null)
		{
			field1857_A.AddRange(P_3);
		}
		base.CustomMinimumSize = new Vector2((float)field1854_A * field1852_A + (float)Mathf.Max(0, field1854_A - 1) * field1853_a, field1852_A + 4f);
		QueueRedraw();
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double P_0)
	{
		if (field1856_B >= 0 && field1856_B < field1854_A)
		{
			field1858_B += (float)P_0 * 4.5f;
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		for (int i = 0; i < field1854_A; i++)
		{
			Vector2 vector = new Vector2(field1852_A * 0.5f + (float)i * (field1852_A + field1853_a), base.Size.Y * 0.5f);
			float num = field1852_A * 0.5f;
			if (i < field1855_a && i < field1857_A.Count)
			{
				Color color = MiniGame.Method5673_c(field1857_A[i]);
				DrawCircle(vector, num, color.Darkened(0.28f));
				DrawCircle(vector, num - 2.5f, color);
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(vector - new Vector2(num, num) * 0.55f, new Vector2(num, num) * 1.1f), new Color(1f, 1f, 1f, 0.95f));
			}
			else if (i == field1856_B)
			{
				float num2 = 0.5f + 0.5f * Mathf.Sin(field1858_B);
				DrawCircle(vector, num + 1.5f + 2.5f * num2, new Color(Type1419_p.field13943_E, 0.35f));
				DrawCircle(vector, num, Type1419_p.field13944_e);
				DrawCircle(vector, num - 3f, Type1419_p.field13943_E);
			}
			else
			{
				DrawArc(vector, num - 2f, 0f, (float)Math.PI * 2f, 24, Type1419_p.field13941_D, 2.5f, antialiased: true);
			}
			if (i < field1854_A - 1)
			{
				DrawLine(vector + new Vector2(num + 1.5f, 0f), vector + new Vector2(num + field1853_a - 1.5f, 0f), new Color(Type1419_p.field13941_D, 0.7f), 2f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type195_A.field1859_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type195_A.field1860_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type195_A.field1861_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type195_A.field1859_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type195_A.field1860_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type195_A.field1861_B && P_1.Count == 0)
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
		if (method == Type195_A.field1859_A)
		{
			return true;
		}
		if (method == Type195_A.field1860_a)
		{
			return true;
		}
		if (method == Type195_A.field1861_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type196_a.field1862_A)
		{
			field1852_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type196_a.field1863_a)
		{
			field1853_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type196_a.field1864_B)
		{
			field1854_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type196_a.field1865_b)
		{
			field1855_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type196_a.field1866_C)
		{
			field1856_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type196_a.field1867_c)
		{
			field1858_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type196_a.field1862_A)
		{
			value = VariantUtils.CreateFrom(in field1852_A);
			return true;
		}
		if (name == Type196_a.field1863_a)
		{
			value = VariantUtils.CreateFrom(in field1853_a);
			return true;
		}
		if (name == Type196_a.field1864_B)
		{
			value = VariantUtils.CreateFrom(in field1854_A);
			return true;
		}
		if (name == Type196_a.field1865_b)
		{
			value = VariantUtils.CreateFrom(in field1855_a);
			return true;
		}
		if (name == Type196_a.field1866_C)
		{
			value = VariantUtils.CreateFrom(in field1856_B);
			return true;
		}
		if (name == Type196_a.field1867_c)
		{
			value = VariantUtils.CreateFrom(in field1858_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type196_a.field1862_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type196_a.field1863_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type196_a.field1864_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type196_a.field1865_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type196_a.field1866_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type196_a.field1867_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type196_a.field1862_A, Variant.From(in field1852_A));
		P_0.AddProperty(Type196_a.field1863_a, Variant.From(in field1853_a));
		P_0.AddProperty(Type196_a.field1864_B, Variant.From(in field1854_A));
		P_0.AddProperty(Type196_a.field1865_b, Variant.From(in field1855_a));
		P_0.AddProperty(Type196_a.field1866_C, Variant.From(in field1856_B));
		P_0.AddProperty(Type196_a.field1867_c, Variant.From(in field1858_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type196_a.field1862_A, out var value))
		{
			field1852_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type196_a.field1863_a, out var value2))
		{
			field1853_a = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type196_a.field1864_B, out var value3))
		{
			field1854_A = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type196_a.field1865_b, out var value4))
		{
			field1855_a = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type196_a.field1866_C, out var value5))
		{
			field1856_B = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type196_a.field1867_c, out var value6))
		{
			field1858_B = value6.As<float>();
		}
	}
}
