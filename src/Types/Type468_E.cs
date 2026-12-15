using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type468_E : Control
{
	public enum Pip
	{
		Locked,
		Perfect,
		Good,
		Forced
	}

	public class Type470_a : MethodName
	{
		public static readonly StringName field3876_A = "Setup";

		public static readonly StringName field3877_a = "Set";

		public static readonly StringName field3878_B = "_Ready";

		public static readonly StringName field3879_b = "_Process";

		public static readonly StringName field3880_C = "_Draw";
	}

	public class Type471_B : PropertyName
	{
		public static readonly StringName field3881_A = "Cell";

		public static readonly StringName field3882_a = "Left";

		public static readonly StringName field3883_B = "Tail";

		public static readonly StringName field3884_b = "Next";

		public static readonly StringName field3885_C = "Cracks";

		public static readonly StringName field3886_c = "_next";

		public static readonly StringName field3887_D = "_cracks";

		public static readonly StringName field3888_d = "_pulse";

		public static readonly StringName field3889_E = "Compact";
	}

	public class Type472_b : SignalName
	{
	}

	private Pip[] field3866_A = Array.Empty<Pip>();

	private int field3867_A = -1;

	private int field3868_a;

	private float field3869_A;

	public bool field3870_A;

	private float Cell
	{
		get
		{
			if (!field3870_A)
			{
				return 58f;
			}
			return 50f;
		}
	}

	private float Left
	{
		get
		{
			if (!field3870_A)
			{
				return 150f;
			}
			return 22f;
		}
	}

	private float Tail
	{
		get
		{
			if (!field3870_A)
			{
				return 150f;
			}
			return 128f;
		}
	}

	public int Next
	{
		get
		{
			return field3867_A;
		}
		set
		{
			if (field3867_A != value)
			{
				field3867_A = value;
				QueueRedraw();
			}
		}
	}

	public int Cracks
	{
		get
		{
			return field3868_a;
		}
		set
		{
			if (field3868_a != value)
			{
				field3868_a = value;
				QueueRedraw();
			}
		}
	}

	public void Method3459_A(int P_0)
	{
		field3866_A = new Pip[Mathf.Max(0, P_0)];
		base.CustomMinimumSize = new Vector2(Left + (float)field3866_A.Length * Cell + Tail, field3870_A ? 70f : 78f);
		QueueRedraw();
	}

	public void Method3460_A(int P_0, Pip P_1)
	{
		if (P_0 >= 0 && P_0 < field3866_A.Length && field3866_A[P_0] != P_1)
		{
			field3866_A[P_0] = P_1;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double P_0)
	{
		field3869_A += (float)P_0 * 6f;
		if (field3867_A >= 0)
		{
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		DrawStyleBox(rect: new Rect2(Vector2.Zero, base.Size), styleBox: Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.86f), 20, 3, new Color(0.24f, 0.28f, 0.34f, 0.9f), 10));
		float y = base.Size.Y * 0.5f;
		if (!field3870_A)
		{
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, Type870_c.Method6855_b("PENGAIT"), new Vector2(Left * 0.5f + 6f, y), 30, Type1419_p.field13956_k);
		}
		for (int i = 0; i < field3866_A.Length; i++)
		{
			Vector2 vector = new Vector2(Left + Cell * ((float)i + 0.5f), y);
			Rect2 rect = new Rect2(vector - new Vector2(22f, 22f), new Vector2(44f, 44f));
			if (field3866_A[i] == Pip.Locked)
			{
				bool flag = i == field3867_A;
				float num = 0.5f + 0.5f * Mathf.Sin(field3869_A);
				if (flag)
				{
					DrawStyleBox(Type1419_p.Method14062_A(new Color(Type1419_p.field13943_E, 0.25f + 0.35f * num), 13), rect.Grow(5f));
				}
				DrawStyleBox(Type1419_p.Method14062_A(new Color("#3B4759"), 10, 3, flag ? Type1419_p.field13943_E : new Color("#232B38")), rect);
				DrawRect(new Rect2(vector.X - 9f, vector.Y - 3f, 18f, 10f), flag ? Type1419_p.field13943_E : new Color("#8A93A3"));
				DrawArc(vector + new Vector2(0f, -3f), 6.5f, (float)Math.PI, (float)Math.PI * 2f, 12, flag ? Type1419_p.field13943_E : new Color("#8A93A3"), 3.5f, antialiased: true);
			}
			else
			{
				Color color = ((field3866_A[i] == Pip.Perfect) ? Type1419_p.field13945_F : ((field3866_A[i] == Pip.Good) ? new Color("#8FCB3A") : Type1419_p.field13950_h));
				DrawStyleBox(Type1419_p.Method14062_A(color, 10, 3, color.Darkened(0.35f)), rect);
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, rect.Grow(-10f), Type1419_p.field13955_K);
			}
		}
		float num2 = Left + (float)field3866_A.Length * Cell + 14f;
		Color color2 = ((field3868_a > 0) ? Type1419_p.field13947_G.Lightened(0.15f) : new Color(Type1419_p.field13956_k, 0.55f));
		Type1419_p.Method14093_A(this, Type1419_p.FontBold, Type870_c.Method6859_A("Retak: {0}", field3868_a), new Vector2(num2 + (float)(field3870_A ? 50 : 60), y), 26, color2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type470_a.field3876_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "count", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type470_a.field3877_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type470_a.field3878_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type470_a.field3879_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type470_a.field3880_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type470_a.field3876_A && P_1.Count == 1)
		{
			Method3459_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type470_a.field3877_a && P_1.Count == 2)
		{
			Method3460_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Pip>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type470_a.field3878_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type470_a.field3879_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type470_a.field3880_C && P_1.Count == 0)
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
		if (method == Type470_a.field3876_A)
		{
			return true;
		}
		if (method == Type470_a.field3877_a)
		{
			return true;
		}
		if (method == Type470_a.field3878_B)
		{
			return true;
		}
		if (method == Type470_a.field3879_b)
		{
			return true;
		}
		if (method == Type470_a.field3880_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type471_B.field3884_b)
		{
			Next = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type471_B.field3885_C)
		{
			Cracks = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type471_B.field3886_c)
		{
			field3867_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type471_B.field3887_D)
		{
			field3868_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type471_B.field3888_d)
		{
			field3869_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type471_B.field3889_E)
		{
			field3870_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type471_B.field3881_A)
		{
			from = Cell;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type471_B.field3882_a)
		{
			from = Left;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type471_B.field3883_B)
		{
			from = Tail;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		int from2;
		if (name == Type471_B.field3884_b)
		{
			from2 = Next;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type471_B.field3885_C)
		{
			from2 = Cracks;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type471_B.field3886_c)
		{
			value = VariantUtils.CreateFrom(in field3867_A);
			return true;
		}
		if (name == Type471_B.field3887_D)
		{
			value = VariantUtils.CreateFrom(in field3868_a);
			return true;
		}
		if (name == Type471_B.field3888_d)
		{
			value = VariantUtils.CreateFrom(in field3869_A);
			return true;
		}
		if (name == Type471_B.field3889_E)
		{
			value = VariantUtils.CreateFrom(in field3870_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type471_B.field3886_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type471_B.field3887_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type471_B.field3888_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type471_B.field3889_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type471_B.field3881_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type471_B.field3882_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type471_B.field3883_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type471_B.field3884_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type471_B.field3885_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type471_B.field3884_b, Variant.From<int>(Next));
		P_0.AddProperty(Type471_B.field3885_C, Variant.From<int>(Cracks));
		P_0.AddProperty(Type471_B.field3886_c, Variant.From(in field3867_A));
		P_0.AddProperty(Type471_B.field3887_D, Variant.From(in field3868_a));
		P_0.AddProperty(Type471_B.field3888_d, Variant.From(in field3869_A));
		P_0.AddProperty(Type471_B.field3889_E, Variant.From(in field3870_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type471_B.field3884_b, out var value))
		{
			Next = value.As<int>();
		}
		if (P_0.TryGetProperty(Type471_B.field3885_C, out var value2))
		{
			Cracks = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type471_B.field3886_c, out var value3))
		{
			field3867_A = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type471_B.field3887_D, out var value4))
		{
			field3868_a = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type471_B.field3888_d, out var value5))
		{
			field3869_A = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type471_B.field3889_E, out var value6))
		{
			field3870_A = value6.As<bool>();
		}
	}
}
