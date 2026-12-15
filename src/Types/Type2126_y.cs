using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type2126_y : Control
{
	public class Type2127_A : MethodName
	{
		public static readonly StringName field17542_A = "_Ready";

		public static readonly StringName field17543_a = "Set";

		public static readonly StringName field17544_B = "Reveal";

		public static readonly StringName field17545_b = "_Process";

		public static readonly StringName field17546_C = "_Draw";

		public static readonly StringName field17547_c = "ClipLeft";
	}

	public class Type2128_a : PropertyName
	{
		public static readonly StringName field17548_A = "StarSize";

		public static readonly StringName field17549_a = "Gap";

		public static readonly StringName field17550_B = "On";

		public static readonly StringName field17551_b = "OnEdge";

		public static readonly StringName field17552_C = "Off";

		public static readonly StringName field17553_c = "_fill";

		public static readonly StringName field17554_D = "_pop";

		public static readonly StringName field17555_d = "_target";

		public static readonly StringName field17556_E = "_next";

		public static readonly StringName field17557_e = "_timer";

		public static readonly StringName field17558_F = "Interval";
	}

	public class Type2129_B : SignalName
	{
	}

	public float field17530_A = 64f;

	public float field17531_a = 12f;

	public Color field17532_A = Type1419_p.field13943_E;

	public Color field17533_a = Type1419_p.field13944_e;

	public Color field17534_B = new Color(0f, 0f, 0f, 0.14f);

	[CompilerGenerated]
	private Action field17535_A;

	private readonly float[] field17536_A = new float[5];

	private readonly float[] field17537_a = new float[5];

	private float field17538_B;

	private int field17539_A = -1;

	private double field17540_A;

	public float field17541_b = 0.24f;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field17535_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field17535_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field17535_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field17535_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(field17530_A * 5f + field17531_a * 4f, field17530_A + 10f);
	}

	public void Method18210_A(float P_0)
	{
		for (int i = 0; i < 5; i++)
		{
			field17536_A[i] = ((Mathf.Clamp(P_0 - (float)i, 0f, 1f) >= 0.99f) ? 1f : ((Mathf.Clamp(P_0 - (float)i, 0f, 1f) > 0.01f) ? 0.5f : 0f));
		}
		field17539_A = -1;
		QueueRedraw();
	}

	public void Method18211_A(float P_0, float P_1 = 0f)
	{
		field17538_B = Mathf.Clamp(P_0, 0f, 5f);
		Array.Clear(field17536_A);
		field17539_A = 0;
		field17540_A = P_1;
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		bool flag = false;
		for (int i = 0; i < 5; i++)
		{
			if (field17537_a[i] > 0f)
			{
				field17537_a[i] = Mathf.Max(0f, field17537_a[i] - (float)P_0 * 3.2f);
				flag = true;
			}
		}
		if (field17539_A >= 0)
		{
			field17540_A -= P_0;
			if (field17540_A <= 0.0)
			{
				float num = Mathf.Clamp(field17538_B - (float)field17539_A, 0f, 1f);
				if (num > 0.01f)
				{
					field17536_A[field17539_A] = ((num >= 0.99f) ? 1f : 0.5f);
					field17537_a[field17539_A] = 1f;
					Type841_x.Audio?.Method561_A("star_gain", -7f, 0.92f + (float)field17539_A * 0.07f, 0f, 0f);
					field17539_A++;
					field17540_A = field17541_b;
					if (field17539_A >= 5 || field17538_B - (float)field17539_A <= 0.01f)
					{
						field17539_A = -1;
						Type814_X.Method6304_A(field17535_A, delegate(Action action)
						{
							action();
						});
					}
				}
				else
				{
					field17539_A = -1;
					Type814_X.Method6304_A(field17535_A, delegate(Action action)
					{
						action();
					});
				}
				flag = true;
			}
		}
		if (flag)
		{
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		for (int i = 0; i < 5; i++)
		{
			Vector2 vector = new Vector2(field17530_A * 0.5f + (float)i * (field17530_A + field17531_a), base.Size.Y * 0.5f);
			float num = field17537_a[i];
			float num2 = field17530_A * 0.5f * (1f + 0.38f * Mathf.Sin(num * (float)Math.PI) * num);
			DrawColoredPolygon(Type1472_V.Method14351_A(vector, field17530_A * 0.5f), field17534_B);
			if (field17536_A[i] <= 0f)
			{
				continue;
			}
			Vector2[] array = Type1472_V.Method14351_A(vector + new Vector2(0f, 2f), num2);
			Vector2[] array2 = Type1472_V.Method14351_A(vector, num2 - 3.5f);
			if (field17536_A[i] >= 0.99f)
			{
				DrawColoredPolygon(array, field17533_a);
				DrawColoredPolygon(array2, field17532_A);
				DrawColoredPolygon(Type1472_V.Method14351_A(vector + new Vector2((0f - num2) * 0.12f, (0f - num2) * 0.14f), num2 * 0.34f), new Color(1f, 1f, 1f, 0.28f));
			}
			else
			{
				DrawColoredPolygon(Method18214_A(array, vector.X), field17533_a);
				DrawColoredPolygon(Method18214_A(array2, vector.X), field17532_A);
			}
			if (num > 0.05f)
			{
				for (int j = 0; j < 6; j++)
				{
					float s = (float)Math.PI * 2f * (float)j / 6f + (float)i;
					Vector2 vector2 = new Vector2(Mathf.Cos(s), Mathf.Sin(s));
					float num3 = field17530_A * (0.55f + (1f - num) * 0.5f);
					DrawLine(vector + vector2 * num3, vector + vector2 * (num3 + 9f * num), new Color(field17532_A, num), 3f, antialiased: true);
				}
			}
		}
	}

	private static Vector2[] Method18214_A(Vector2[] P_0, float P_1)
	{
		Vector2[] array = new Vector2[P_0.Length];
		for (int i = 0; i < P_0.Length; i++)
		{
			array[i] = new Vector2(Mathf.Min(P_0[i].X, P_1), P_0[i].Y);
		}
		return array;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type2127_A.field17542_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2127_A.field17543_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2127_A.field17544_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2127_A.field17545_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2127_A.field17546_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2127_A.field17547_c, new PropertyInfo(Variant.Type.PackedVector2Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.PackedVector2Array, "pts", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2127_A.field17542_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2127_A.field17543_a && P_1.Count == 1)
		{
			Method18210_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2127_A.field17544_B && P_1.Count == 2)
		{
			Method18211_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2127_A.field17545_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2127_A.field17546_C && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2127_A.field17547_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method18214_A(VariantUtils.ConvertTo<Vector2[]>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18217_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2127_A.field17547_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method18214_A(VariantUtils.ConvertTo<Vector2[]>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2127_A.field17542_A)
		{
			return true;
		}
		if (method == Type2127_A.field17543_a)
		{
			return true;
		}
		if (method == Type2127_A.field17544_B)
		{
			return true;
		}
		if (method == Type2127_A.field17545_b)
		{
			return true;
		}
		if (method == Type2127_A.field17546_C)
		{
			return true;
		}
		if (method == Type2127_A.field17547_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2128_a.field17548_A)
		{
			field17530_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2128_a.field17549_a)
		{
			field17531_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2128_a.field17550_B)
		{
			field17532_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2128_a.field17551_b)
		{
			field17533_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2128_a.field17552_C)
		{
			field17534_B = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2128_a.field17555_d)
		{
			field17538_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2128_a.field17556_E)
		{
			field17539_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2128_a.field17557_e)
		{
			field17540_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2128_a.field17558_F)
		{
			field17541_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2128_a.field17548_A)
		{
			value = VariantUtils.CreateFrom(in field17530_A);
			return true;
		}
		if (name == Type2128_a.field17549_a)
		{
			value = VariantUtils.CreateFrom(in field17531_a);
			return true;
		}
		if (name == Type2128_a.field17550_B)
		{
			value = VariantUtils.CreateFrom(in field17532_A);
			return true;
		}
		if (name == Type2128_a.field17551_b)
		{
			value = VariantUtils.CreateFrom(in field17533_a);
			return true;
		}
		if (name == Type2128_a.field17552_C)
		{
			value = VariantUtils.CreateFrom(in field17534_B);
			return true;
		}
		if (name == Type2128_a.field17553_c)
		{
			value = VariantUtils.CreateFrom(in field17536_A);
			return true;
		}
		if (name == Type2128_a.field17554_D)
		{
			value = VariantUtils.CreateFrom(in field17537_a);
			return true;
		}
		if (name == Type2128_a.field17555_d)
		{
			value = VariantUtils.CreateFrom(in field17538_B);
			return true;
		}
		if (name == Type2128_a.field17556_E)
		{
			value = VariantUtils.CreateFrom(in field17539_A);
			return true;
		}
		if (name == Type2128_a.field17557_e)
		{
			value = VariantUtils.CreateFrom(in field17540_A);
			return true;
		}
		if (name == Type2128_a.field17558_F)
		{
			value = VariantUtils.CreateFrom(in field17541_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type2128_a.field17548_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2128_a.field17549_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2128_a.field17550_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2128_a.field17551_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2128_a.field17552_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type2128_a.field17553_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type2128_a.field17554_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2128_a.field17555_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2128_a.field17556_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2128_a.field17557_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2128_a.field17558_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2128_a.field17548_A, Variant.From(in field17530_A));
		P_0.AddProperty(Type2128_a.field17549_a, Variant.From(in field17531_a));
		P_0.AddProperty(Type2128_a.field17550_B, Variant.From(in field17532_A));
		P_0.AddProperty(Type2128_a.field17551_b, Variant.From(in field17533_a));
		P_0.AddProperty(Type2128_a.field17552_C, Variant.From(in field17534_B));
		P_0.AddProperty(Type2128_a.field17555_d, Variant.From(in field17538_B));
		P_0.AddProperty(Type2128_a.field17556_E, Variant.From(in field17539_A));
		P_0.AddProperty(Type2128_a.field17557_e, Variant.From(in field17540_A));
		P_0.AddProperty(Type2128_a.field17558_F, Variant.From(in field17541_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2128_a.field17548_A, out var value))
		{
			field17530_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17549_a, out var value2))
		{
			field17531_a = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17550_B, out var value3))
		{
			field17532_A = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17551_b, out var value4))
		{
			field17533_a = value4.As<Color>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17552_C, out var value5))
		{
			field17534_B = value5.As<Color>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17555_d, out var value6))
		{
			field17538_B = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17556_E, out var value7))
		{
			field17539_A = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17557_e, out var value8))
		{
			field17540_A = value8.As<double>();
		}
		if (P_0.TryGetProperty(Type2128_a.field17558_F, out var value9))
		{
			field17541_b = value9.As<float>();
		}
	}
}
