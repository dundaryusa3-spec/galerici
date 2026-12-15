using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type2131_Z : Control
{
	private struct Type2132_A
	{
		public Vector2 field17567_A;

		public Vector2 field17568_a;

		public float field17569_A;

		public float field17570_a;

		public float field17571_B;

		public float field17572_b;

		public Color field17573_A;
	}

	public class Type2133_a : MethodName
	{
		public static readonly StringName field17574_A = "_Ready";

		public static readonly StringName field17575_a = "_Process";

		public static readonly StringName field17576_B = "_Draw";
	}

	public class Type2134_B : PropertyName
	{
		public static readonly StringName field17577_A = "Count";

		public static readonly StringName field17578_a = "Origin";

		public static readonly StringName field17579_B = "Spread";
	}

	public class Type2135_b : SignalName
	{
	}

	private readonly List<Type2132_A> field17562_A = new List<Type2132_A>();

	public int field17563_A = 70;

	public Vector2 field17564_A;

	public float field17565_A = 620f;

	private static readonly Color[] field17566_A = new Color[6]
	{
		Type1419_p.field13943_E,
		Type1419_p.field13945_F,
		Type1419_p.field13947_G,
		Type1419_p.field13949_H,
		Type1419_p.field13950_h,
		Type1419_p.field13956_k
	};

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		Random field7594_A = Type841_x.field7594_A;
		for (int i = 0; i < field17563_A; i++)
		{
			float s = -(float)Math.PI / 2f + field7594_A.Method10157_A(-1.15f, 1.15f);
			float num = field7594_A.Method10157_A(0.35f, 1f) * field17565_A;
			field17562_A.Add(new Type2132_A
			{
				field17567_A = field17564_A + new Vector2(field7594_A.Method10157_A(-30f, 30f), field7594_A.Method10157_A(-10f, 10f)),
				field17568_a = new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * num,
				field17569_A = field7594_A.Method10157_A(0f, (float)Math.PI * 2f),
				field17570_a = field7594_A.Method10157_A(-9f, 9f),
				field17571_B = field7594_A.Method10157_A(8f, 15f),
				field17572_b = field7594_A.Method10157_A(1.6f, 2.6f),
				field17573_A = field17566_A[field7594_A.Next(field17566_A.Length)]
			});
		}
	}

	public override void _Process(double P_0)
	{
		float num = (float)P_0;
		bool flag = false;
		for (int i = 0; i < field17562_A.Count; i++)
		{
			Type2132_A value = field17562_A[i];
			if (!(value.field17572_b <= 0f))
			{
				value.field17568_a.Y += 900f * num;
				value.field17568_a *= 1f - 1.3f * num;
				value.field17567_A += value.field17568_a * num;
				value.field17569_A += value.field17570_a * num;
				value.field17572_b -= num;
				field17562_A[i] = value;
				flag = true;
			}
		}
		QueueRedraw();
		if (!flag)
		{
			QueueFree();
		}
	}

	public override void _Draw()
	{
		foreach (Type2132_A item in field17562_A)
		{
			if (!(item.field17572_b <= 0f))
			{
				float a = Mathf.Clamp(item.field17572_b / 0.5f, 0f, 1f);
				DrawSetTransform(item.field17567_A, item.field17569_A, new Vector2(1f, 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(item.field17569_A * 1.7f))));
				DrawRect(new Rect2((0f - item.field17571_B) * 0.5f, (0f - item.field17571_B) * 0.3f, item.field17571_B, item.field17571_B * 0.6f), new Color(item.field17573_A, a));
			}
		}
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2133_a.field17574_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2133_a.field17575_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2133_a.field17576_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2133_a.field17574_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2133_a.field17575_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2133_a.field17576_B && P_1.Count == 0)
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
		if (method == Type2133_a.field17574_A)
		{
			return true;
		}
		if (method == Type2133_a.field17575_a)
		{
			return true;
		}
		if (method == Type2133_a.field17576_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2134_B.field17577_A)
		{
			field17563_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2134_B.field17578_a)
		{
			field17564_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2134_B.field17579_B)
		{
			field17565_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2134_B.field17577_A)
		{
			value = VariantUtils.CreateFrom(in field17563_A);
			return true;
		}
		if (name == Type2134_B.field17578_a)
		{
			value = VariantUtils.CreateFrom(in field17564_A);
			return true;
		}
		if (name == Type2134_B.field17579_B)
		{
			value = VariantUtils.CreateFrom(in field17565_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2134_B.field17577_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2134_B.field17578_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2134_B.field17579_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2134_B.field17577_A, Variant.From(in field17563_A));
		P_0.AddProperty(Type2134_B.field17578_a, Variant.From(in field17564_A));
		P_0.AddProperty(Type2134_B.field17579_B, Variant.From(in field17565_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2134_B.field17577_A, out var value))
		{
			field17563_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type2134_B.field17578_a, out var value2))
		{
			field17564_A = value2.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2134_B.field17579_B, out var value3))
		{
			field17565_A = value3.As<float>();
		}
	}
}
