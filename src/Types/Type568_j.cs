using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type568_j : Control
{
	public enum Mode
	{
		Hidden,
		Preview,
		Live
	}

	public class Type570_a : MethodName
	{
		public static readonly StringName field5062_A = "_Ready";

		public static readonly StringName field5063_a = "Configure";

		public static readonly StringName field5064_B = "SetMode";

		public static readonly StringName field5065_b = "Hit";

		public static readonly StringName field5066_C = "Miss";

		public static readonly StringName field5067_c = "_Process";

		public static readonly StringName field5068_D = "A";

		public static readonly StringName field5069_d = "_Draw";
	}

	public class Type571_B : PropertyName
	{
		public static readonly StringName field5070_A = "Shown";

		public static readonly StringName field5071_a = "Needle";

		public static readonly StringName field5072_B = "Off";

		public static readonly StringName field5073_b = "Diameter";

		public static readonly StringName field5074_C = "Thickness";

		public static readonly StringName field5075_c = "ZoneCenter";

		public static readonly StringName field5076_D = "ZoneHalf";

		public static readonly StringName field5077_d = "CoreFrac";

		public static readonly StringName field5078_E = "_needle";

		public static readonly StringName field5079_e = "_alpha";

		public static readonly StringName field5080_F = "_flash";

		public static readonly StringName field5081_f = "_miss";

		public static readonly StringName field5082_G = "_linger";

		public static readonly StringName field5083_g = "_time";

		public static readonly StringName field5084_H = "_flashPerfect";

		public static readonly StringName field5085_h = "_slips";

		public static readonly StringName field5086_I = "_mode";
	}

	public class Type572_b : SignalName
	{
	}

	private const float field5042_A = 0.7f;

	public bool field5043_A;

	public float field5044_a = 152f;

	public float field5045_B = 16f;

	public float field5046_b;

	public float field5047_C = 0.1f;

	public float field5048_c = 1f / 3f;

	private float field5049_D = -1f;

	private float field5050_d;

	private float field5051_E;

	private float field5052_e;

	private float field5053_F;

	private float field5054_f;

	private bool field5055_a;

	private int field5056_A;

	private Mode field5057_A;

	public bool Shown
	{
		get
		{
			if (!field5043_A)
			{
				if (field5057_A == Mode.Hidden)
				{
					return field5053_F > 0f;
				}
				return true;
			}
			return false;
		}
	}

	public float Needle
	{
		get
		{
			return field5049_D;
		}
		set
		{
			field5049_D = value;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(field5044_a, field5044_a);
		base.Size = base.CustomMinimumSize;
		base.PivotOffset = base.Size / 2f;
		base.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	public void Method4222_A(float P_0, int P_1)
	{
		field5046_b = P_0;
		field5056_A = P_1;
		QueueRedraw();
	}

	public void Method4223_A(Mode P_0)
	{
		field5057_A = P_0;
		if (P_0 != Mode.Hidden)
		{
			field5053_F = 0f;
		}
		QueueRedraw();
	}

	public void Method4224_A(bool P_0)
	{
		field5051_E = 1f;
		field5055_a = P_0;
		field5053_F = 0.32f;
		field5057_A = Mode.Hidden;
		QueueRedraw();
	}

	public void Method4225_A(int P_0, bool P_1)
	{
		field5056_A = P_0;
		field5052_e = 1f;
		field5053_F = (P_1 ? 0.45f : 0.3f);
		field5057_A = ((!P_1) ? Mode.Preview : Mode.Hidden);
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		if (field5043_A)
		{
			if (base.Visible)
			{
				base.Visible = false;
			}
			return;
		}
		float num = (float)P_0;
		field5054_f += num;
		if (field5053_F > 0f)
		{
			field5053_F -= num;
		}
		float num2 = ((field5057_A == Mode.Live || field5053_F > 0f) ? 1f : ((field5057_A == Mode.Preview) ? 0.7f : 0f));
		float num3 = Mathf.MoveToward(field5050_d, num2, num * ((num2 > field5050_d) ? 9f : 6f));
		bool flag = field5051_E > 0f || field5052_e > 0f;
		if (field5051_E > 0f)
		{
			field5051_E = Mathf.Max(0f, field5051_E - num * 3.4f);
		}
		if (field5052_e > 0f)
		{
			field5052_e = Mathf.Max(0f, field5052_e - num * 3f);
		}
		if (!Mathf.IsEqualApprox(num3, field5050_d) || flag)
		{
			field5050_d = num3;
			base.Modulate = new Color(1f, 1f, 1f, num3);
			float num4 = 0.86f + 0.14f * Mathf.Clamp(num3 / 0.7f, 0f, 1f);
			base.Scale = new Vector2(num4, num4);
			QueueRedraw();
		}
		base.Visible = field5050_d > 0.004f;
	}

	private static float Method4227_A(float P_0)
	{
		return -(float)Math.PI / 2f + P_0 * ((float)Math.PI * 2f);
	}

	public override void _Draw()
	{
		Vector2 vector = base.Size / 2f + new Vector2(Mathf.Sin(field5054_f * 62f) * 7f * field5052_e, 0f);
		float num = field5045_B;
		float num2 = field5044_a * 0.5f - num * 0.5f - 4f;
		DrawArc(vector, num2, 0f, (float)Math.PI * 2f, 72, new Color(0.07f, 0.08f, 0.11f, 0.82f), num + 8f, antialiased: true);
		DrawArc(vector, num2, 0f, (float)Math.PI * 2f, 72, new Color(1f, 1f, 1f, 0.1f), num - 2f, antialiased: true);
		if (field5047_C > 0f)
		{
			Color field13945_F = Type1419_p.field13945_F;
			DrawArc(vector, num2, Method4227_A(field5046_b - field5047_C), Method4227_A(field5046_b + field5047_C), 30, field13945_F.Darkened(0.18f), num - 2f, antialiased: true);
			float num3 = field5047_C * Mathf.Clamp(field5048_c, 0f, 1f);
			if (num3 > 0f)
			{
				DrawArc(vector, num2, Method4227_A(field5046_b - num3), Method4227_A(field5046_b + num3), 18, field13945_F.Lightened(0.38f), num - 2f, antialiased: true);
			}
			float[] array = new float[2]
			{
				field5046_b - field5047_C,
				field5046_b + field5047_C
			};
			foreach (float num4 in array)
			{
				Vector2 vector2 = new Vector2(Mathf.Cos(Method4227_A(num4)), Mathf.Sin(Method4227_A(num4)));
				DrawLine(vector + vector2 * (num2 - num * 0.5f), vector + vector2 * (num2 + num * 0.5f), new Color(Type1419_p.field13956_k, 0.85f), 2f, antialiased: true);
			}
		}
		if (field5052_e > 0f)
		{
			DrawArc(vector, num2, 0f, (float)Math.PI * 2f, 72, new Color(Type1419_p.field13947_G, 0.55f * field5052_e), num - 2f, antialiased: true);
		}
		if (field5051_E > 0f)
		{
			Color c = (field5055_a ? Type1419_p.field13945_F.Lightened(0.45f) : Type1419_p.field13945_F.Lightened(0.2f));
			DrawArc(vector, num2 + 12f * (1f - field5051_E), 0f, (float)Math.PI * 2f, 72, new Color(c, 0.85f * field5051_E), 5f + 6f * field5051_E, antialiased: true);
		}
		if (field5049_D >= 0f)
		{
			float s = Method4227_A(field5049_D % 1f);
			Vector2 vector3 = new Vector2(Mathf.Cos(s), Mathf.Sin(s));
			Vector2 vector4 = vector + vector3 * (num2 - num * 0.95f);
			Vector2 vector5 = vector + vector3 * (num2 + num * 0.95f);
			DrawLine(vector4, vector5, Type1419_p.field13953_J, 10f, antialiased: true);
			DrawLine(vector4, vector5, Type1419_p.field13956_k, 5.5f, antialiased: true);
			DrawCircle(vector5, 6.5f, Type1419_p.field13953_J);
			DrawCircle(vector5, 4.2f, Type1419_p.field13943_E);
		}
		float num5 = vector.Y + field5044_a * 0.5f + 13f;
		for (int j = 0; j < 3; j++)
		{
			Vector2 position = new Vector2(vector.X + (float)(j - 1) * 19f, num5);
			DrawCircle(position, 7.5f, new Color(0.07f, 0.08f, 0.11f, 0.85f));
			DrawCircle(position, 5f, (j < field5056_A) ? Type1419_p.field13947_G : Type1419_p.field13956_k);
		}
		if (field5057_A == Mode.Preview && field5052_e <= 0.01f)
		{
			Font fontBold = Type1419_p.FontBold;
			string hold = Type1076_Y.Hold;
			Vector2 stringSize = fontBold.GetStringSize(hold, HorizontalAlignment.Left, -1f, 21, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 pos = new Vector2(vector.X - stringSize.X * 0.5f, num5 + 32f);
			DrawStringOutline(fontBold, pos, hold, HorizontalAlignment.Left, -1f, 21, 7, new Color(0.08f, 0.08f, 0.1f, 0.9f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontBold, pos, hold, HorizontalAlignment.Left, -1f, 21, Type1419_p.field13956_k, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(Type570_a.field5062_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type570_a.field5063_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "zoneCenter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "slips", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type570_a.field5064_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "mode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type570_a.field5065_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "perfect", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type570_a.field5066_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slips", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "hideAfter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type570_a.field5067_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type570_a.field5068_D, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "turn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type570_a.field5069_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type570_a.field5062_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type570_a.field5063_a && P_1.Count == 2)
		{
			Method4222_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type570_a.field5064_B && P_1.Count == 1)
		{
			Method4223_A(VariantUtils.ConvertTo<Mode>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type570_a.field5065_b && P_1.Count == 1)
		{
			Method4224_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type570_a.field5066_C && P_1.Count == 2)
		{
			Method4225_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type570_a.field5067_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type570_a.field5068_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4227_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type570_a.field5069_d && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4231_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type570_a.field5068_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4227_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type570_a.field5062_A)
		{
			return true;
		}
		if (method == Type570_a.field5063_a)
		{
			return true;
		}
		if (method == Type570_a.field5064_B)
		{
			return true;
		}
		if (method == Type570_a.field5065_b)
		{
			return true;
		}
		if (method == Type570_a.field5066_C)
		{
			return true;
		}
		if (method == Type570_a.field5067_c)
		{
			return true;
		}
		if (method == Type570_a.field5068_D)
		{
			return true;
		}
		if (method == Type570_a.field5069_d)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type571_B.field5071_a)
		{
			Needle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5072_B)
		{
			field5043_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type571_B.field5073_b)
		{
			field5044_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5074_C)
		{
			field5045_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5075_c)
		{
			field5046_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5076_D)
		{
			field5047_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5077_d)
		{
			field5048_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5078_E)
		{
			field5049_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5079_e)
		{
			field5050_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5080_F)
		{
			field5051_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5081_f)
		{
			field5052_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5082_G)
		{
			field5053_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5083_g)
		{
			field5054_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type571_B.field5084_H)
		{
			field5055_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type571_B.field5085_h)
		{
			field5056_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type571_B.field5086_I)
		{
			field5057_A = VariantUtils.ConvertTo<Mode>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type571_B.field5070_A)
		{
			value = VariantUtils.CreateFrom<bool>(Shown);
			return true;
		}
		if (name == Type571_B.field5071_a)
		{
			value = VariantUtils.CreateFrom<float>(Needle);
			return true;
		}
		if (name == Type571_B.field5072_B)
		{
			value = VariantUtils.CreateFrom(in field5043_A);
			return true;
		}
		if (name == Type571_B.field5073_b)
		{
			value = VariantUtils.CreateFrom(in field5044_a);
			return true;
		}
		if (name == Type571_B.field5074_C)
		{
			value = VariantUtils.CreateFrom(in field5045_B);
			return true;
		}
		if (name == Type571_B.field5075_c)
		{
			value = VariantUtils.CreateFrom(in field5046_b);
			return true;
		}
		if (name == Type571_B.field5076_D)
		{
			value = VariantUtils.CreateFrom(in field5047_C);
			return true;
		}
		if (name == Type571_B.field5077_d)
		{
			value = VariantUtils.CreateFrom(in field5048_c);
			return true;
		}
		if (name == Type571_B.field5078_E)
		{
			value = VariantUtils.CreateFrom(in field5049_D);
			return true;
		}
		if (name == Type571_B.field5079_e)
		{
			value = VariantUtils.CreateFrom(in field5050_d);
			return true;
		}
		if (name == Type571_B.field5080_F)
		{
			value = VariantUtils.CreateFrom(in field5051_E);
			return true;
		}
		if (name == Type571_B.field5081_f)
		{
			value = VariantUtils.CreateFrom(in field5052_e);
			return true;
		}
		if (name == Type571_B.field5082_G)
		{
			value = VariantUtils.CreateFrom(in field5053_F);
			return true;
		}
		if (name == Type571_B.field5083_g)
		{
			value = VariantUtils.CreateFrom(in field5054_f);
			return true;
		}
		if (name == Type571_B.field5084_H)
		{
			value = VariantUtils.CreateFrom(in field5055_a);
			return true;
		}
		if (name == Type571_B.field5085_h)
		{
			value = VariantUtils.CreateFrom(in field5056_A);
			return true;
		}
		if (name == Type571_B.field5086_I)
		{
			value = VariantUtils.CreateFrom(in field5057_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type571_B.field5070_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type571_B.field5072_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5073_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5074_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5075_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5076_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5077_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5071_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5078_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5079_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5080_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5081_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5082_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type571_B.field5083_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type571_B.field5084_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type571_B.field5085_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type571_B.field5086_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type571_B.field5071_a, Variant.From<float>(Needle));
		P_0.AddProperty(Type571_B.field5072_B, Variant.From(in field5043_A));
		P_0.AddProperty(Type571_B.field5073_b, Variant.From(in field5044_a));
		P_0.AddProperty(Type571_B.field5074_C, Variant.From(in field5045_B));
		P_0.AddProperty(Type571_B.field5075_c, Variant.From(in field5046_b));
		P_0.AddProperty(Type571_B.field5076_D, Variant.From(in field5047_C));
		P_0.AddProperty(Type571_B.field5077_d, Variant.From(in field5048_c));
		P_0.AddProperty(Type571_B.field5078_E, Variant.From(in field5049_D));
		P_0.AddProperty(Type571_B.field5079_e, Variant.From(in field5050_d));
		P_0.AddProperty(Type571_B.field5080_F, Variant.From(in field5051_E));
		P_0.AddProperty(Type571_B.field5081_f, Variant.From(in field5052_e));
		P_0.AddProperty(Type571_B.field5082_G, Variant.From(in field5053_F));
		P_0.AddProperty(Type571_B.field5083_g, Variant.From(in field5054_f));
		P_0.AddProperty(Type571_B.field5084_H, Variant.From(in field5055_a));
		P_0.AddProperty(Type571_B.field5085_h, Variant.From(in field5056_A));
		P_0.AddProperty(Type571_B.field5086_I, Variant.From(in field5057_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type571_B.field5071_a, out var value))
		{
			Needle = value.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5072_B, out var value2))
		{
			field5043_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type571_B.field5073_b, out var value3))
		{
			field5044_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5074_C, out var value4))
		{
			field5045_B = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5075_c, out var value5))
		{
			field5046_b = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5076_D, out var value6))
		{
			field5047_C = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5077_d, out var value7))
		{
			field5048_c = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5078_E, out var value8))
		{
			field5049_D = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5079_e, out var value9))
		{
			field5050_d = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5080_F, out var value10))
		{
			field5051_E = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5081_f, out var value11))
		{
			field5052_e = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5082_G, out var value12))
		{
			field5053_F = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5083_g, out var value13))
		{
			field5054_f = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type571_B.field5084_H, out var value14))
		{
			field5055_a = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type571_B.field5085_h, out var value15))
		{
			field5056_A = value15.As<int>();
		}
		if (P_0.TryGetProperty(Type571_B.field5086_I, out var value16))
		{
			field5057_A = value16.As<Mode>();
		}
	}
}
