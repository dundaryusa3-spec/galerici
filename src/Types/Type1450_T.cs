using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;

namespace Recovered_c;

public class Type1450_T : Control
{
	public class Type1451_A : MethodName
	{
		public static readonly StringName field14096_A = "_Ready";

		public static readonly StringName field14097_a = "_GuiInput";

		public static readonly StringName field14098_B = "Press";

		public static readonly StringName field14099_b = "Refresh";

		public static readonly StringName field14100_C = "_Process";

		public static readonly StringName field14101_c = "_Draw";
	}

	public class Type1452_a : PropertyName
	{
		public static readonly StringName field14102_A = "Diameter";

		public static readonly StringName field14103_a = "IconTexture";

		public static readonly StringName field14104_B = "VectorIcon";

		public static readonly StringName field14105_b = "Caption";

		public static readonly StringName field14106_C = "CaptionSize";

		public static readonly StringName field14107_c = "Fill";

		public static readonly StringName field14108_D = "Ring";

		public static readonly StringName field14109_d = "Selected";

		public static readonly StringName field14110_E = "Dimmed";

		public static readonly StringName field14111_e = "Highlight";

		public static readonly StringName field14112_F = "Badge";

		public static readonly StringName field14113_f = "CaptionBacking";

		public static readonly StringName field14114_G = "_hover";

		public static readonly StringName field14115_g = "_down";

		public static readonly StringName field14116_H = "_pulse";
	}

	public class Type1453_B : SignalName
	{
	}

	public float field14080_A = 132f;

	public Texture2D field14081_A;

	public Type1472_V.Kind field14082_A;

	public string field14083_A = "";

	public int field14084_A = 24;

	public Color field14085_A = Type1419_p.field13951_I;

	public Color field14086_a = Type1419_p.field13952_i;

	public bool field14087_A;

	public bool field14088_a;

	public bool field14089_B;

	public string field14090_a = "";

	public bool field14091_b;

	[CompilerGenerated]
	private Action field14092_A;

	private bool field14093_C;

	private bool field14094_c;

	private float field14095_a;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field14092_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14092_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field14092_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14092_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		float num = ((!string.IsNullOrEmpty(field14083_A)) ? (field14084_A + 14) : 0);
		base.CustomMinimumSize = new Vector2(field14080_A + 16f, field14080_A + num + 8f);
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		base.MouseEntered += delegate
		{
			field14093_C = true;
			if (!field14088_a)
			{
				Type841_x.Audio?.Method561_A("ui_hover", -14f);
			}
			QueueRedraw();
		};
		base.MouseExited += delegate
		{
			field14093_C = false;
			field14094_c = false;
			QueueRedraw();
		};
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field14094_c = true;
				QueueRedraw();
			}
			else if (field14094_c)
			{
				field14094_c = false;
				QueueRedraw();
				AcceptEvent();
				field14092_A?.Invoke();
			}
		}
	}

	public void Method14243_A()
	{
		field14092_A?.Invoke();
	}

	public void Method14244_a()
	{
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		if (field14089_B)
		{
			field14095_a += (float)P_0 * 4f;
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		float num = field14080_A * 0.5f * (field14094_c ? 0.95f : ((field14093_C && !field14088_a) ? 1.05f : 1f));
		Vector2 vector = new Vector2(base.Size.X * 0.5f, field14080_A * 0.5f + 4f);
		float num2 = (field14088_a ? 0.45f : 1f);
		DrawCircle(vector + new Vector2(0f, 5f), num + 2f, new Color(0f, 0f, 0f, 0.25f * num2));
		if (field14089_B)
		{
			float num3 = 0.5f + 0.5f * Mathf.Sin(field14095_a);
			DrawArc(vector, num + 8f + num3 * 5f, 0f, (float)Math.PI * 2f, 48, new Color(Type1419_p.field13943_E, 0.35f + 0.5f * num3), 6f, antialiased: true);
		}
		DrawCircle(vector, num, new Color(field14087_A ? Type1419_p.field13943_E : field14086_a, num2));
		DrawCircle(vector, num - 5f, new Color(field14087_A ? Type1419_p.field13952_i : field14085_A, num2));
		DrawArc(vector, num - 9f, 3.2986722f, 5.4977875f, 20, new Color(1f, 1f, 1f, 0.1f * num2), 4f, antialiased: true);
		if (field14081_A != null)
		{
			float num4 = num * 1.5f;
			DrawTextureRect(field14081_A, new Rect2(vector - new Vector2(num4, num4) * 0.5f, new Vector2(num4, num4)), tile: false, new Color(1f, 1f, 1f, num2));
		}
		else if (field14082_A != Type1472_V.Kind.None)
		{
			float num5 = num * 1.05f;
			Type1472_V.Method14352_A(this, field14082_A, new Rect2(vector - new Vector2(num5, num5) * 0.5f, new Vector2(num5, num5)), new Color(Type1419_p.field13956_k, num2));
		}
		if (!string.IsNullOrEmpty(field14090_a))
		{
			Vector2 vector2 = vector + new Vector2(num * 0.72f, (0f - num) * 0.72f);
			DrawCircle(vector2, 19f, Type1419_p.field13953_J);
			DrawCircle(vector2, 16f, Type1419_p.field13943_E);
			Type1419_p.Method14093_A(this, Type1419_p.FontBold, field14090_a, vector2, 20, Type1419_p.field13939_C);
		}
		if (!string.IsNullOrEmpty(field14083_A))
		{
			Vector2 vector3 = new Vector2(base.Size.X * 0.5f, field14080_A + 8f + (float)field14084_A * 0.5f + 4f);
			Font fontBold = Type1419_p.FontBold;
			Color value = new Color(field14087_A ? Type1419_p.field13943_E : Type1419_p.field13956_k, num2);
			Vector2 stringSize = fontBold.GetStringSize(field14083_A, HorizontalAlignment.Left, -1f, field14084_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			float y = vector3.Y + (fontBold.GetAscent(field14084_A) - fontBold.GetDescent(field14084_A)) * 0.5f;
			Vector2 pos = new Vector2(vector3.X - stringSize.X * 0.5f, y);
			if (field14091_b)
			{
				DrawStyleBox(Type1419_p.Method14062_A(new Color(0.07f, 0.08f, 0.11f, 0.6f * num2), 10), new Rect2(pos.X - 10f, vector3.Y - (float)field14084_A * 0.5f - 4f, stringSize.X + 20f, field14084_A + 9));
			}
			DrawStringOutline(fontBold, pos, field14083_A, HorizontalAlignment.Left, -1f, field14084_A, 8, new Color(0.08f, 0.08f, 0.1f, 0.85f * num2), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontBold, pos, field14083_A, HorizontalAlignment.Left, -1f, field14084_A, value, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1451_A.field14096_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1451_A.field14097_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1451_A.field14098_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1451_A.field14099_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1451_A.field14100_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1451_A.field14101_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1451_A.field14096_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1451_A.field14097_a && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1451_A.field14098_B && P_1.Count == 0)
		{
			Method14243_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1451_A.field14099_b && P_1.Count == 0)
		{
			Method14244_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1451_A.field14100_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1451_A.field14101_c && P_1.Count == 0)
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
		if (method == Type1451_A.field14096_A)
		{
			return true;
		}
		if (method == Type1451_A.field14097_a)
		{
			return true;
		}
		if (method == Type1451_A.field14098_B)
		{
			return true;
		}
		if (method == Type1451_A.field14099_b)
		{
			return true;
		}
		if (method == Type1451_A.field14100_C)
		{
			return true;
		}
		if (method == Type1451_A.field14101_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1452_a.field14102_A)
		{
			field14080_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1452_a.field14103_a)
		{
			field14081_A = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == Type1452_a.field14104_B)
		{
			field14082_A = VariantUtils.ConvertTo<Type1472_V.Kind>(in value);
			return true;
		}
		if (name == Type1452_a.field14105_b)
		{
			field14083_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1452_a.field14106_C)
		{
			field14084_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1452_a.field14107_c)
		{
			field14085_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1452_a.field14108_D)
		{
			field14086_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1452_a.field14109_d)
		{
			field14087_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1452_a.field14110_E)
		{
			field14088_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1452_a.field14111_e)
		{
			field14089_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1452_a.field14112_F)
		{
			field14090_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1452_a.field14113_f)
		{
			field14091_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1452_a.field14114_G)
		{
			field14093_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1452_a.field14115_g)
		{
			field14094_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1452_a.field14116_H)
		{
			field14095_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1452_a.field14102_A)
		{
			value = VariantUtils.CreateFrom(in field14080_A);
			return true;
		}
		if (name == Type1452_a.field14103_a)
		{
			value = VariantUtils.CreateFrom(in field14081_A);
			return true;
		}
		if (name == Type1452_a.field14104_B)
		{
			value = VariantUtils.CreateFrom(in field14082_A);
			return true;
		}
		if (name == Type1452_a.field14105_b)
		{
			value = VariantUtils.CreateFrom(in field14083_A);
			return true;
		}
		if (name == Type1452_a.field14106_C)
		{
			value = VariantUtils.CreateFrom(in field14084_A);
			return true;
		}
		if (name == Type1452_a.field14107_c)
		{
			value = VariantUtils.CreateFrom(in field14085_A);
			return true;
		}
		if (name == Type1452_a.field14108_D)
		{
			value = VariantUtils.CreateFrom(in field14086_a);
			return true;
		}
		if (name == Type1452_a.field14109_d)
		{
			value = VariantUtils.CreateFrom(in field14087_A);
			return true;
		}
		if (name == Type1452_a.field14110_E)
		{
			value = VariantUtils.CreateFrom(in field14088_a);
			return true;
		}
		if (name == Type1452_a.field14111_e)
		{
			value = VariantUtils.CreateFrom(in field14089_B);
			return true;
		}
		if (name == Type1452_a.field14112_F)
		{
			value = VariantUtils.CreateFrom(in field14090_a);
			return true;
		}
		if (name == Type1452_a.field14113_f)
		{
			value = VariantUtils.CreateFrom(in field14091_b);
			return true;
		}
		if (name == Type1452_a.field14114_G)
		{
			value = VariantUtils.CreateFrom(in field14093_C);
			return true;
		}
		if (name == Type1452_a.field14115_g)
		{
			value = VariantUtils.CreateFrom(in field14094_c);
			return true;
		}
		if (name == Type1452_a.field14116_H)
		{
			value = VariantUtils.CreateFrom(in field14095_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1452_a.field14102_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1452_a.field14103_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1452_a.field14104_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1452_a.field14105_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1452_a.field14106_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1452_a.field14107_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1452_a.field14108_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1452_a.field14109_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1452_a.field14110_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1452_a.field14111_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1452_a.field14112_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1452_a.field14113_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1452_a.field14114_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1452_a.field14115_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1452_a.field14116_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1452_a.field14102_A, Variant.From(in field14080_A));
		P_0.AddProperty(Type1452_a.field14103_a, Variant.From(in field14081_A));
		P_0.AddProperty(Type1452_a.field14104_B, Variant.From(in field14082_A));
		P_0.AddProperty(Type1452_a.field14105_b, Variant.From(in field14083_A));
		P_0.AddProperty(Type1452_a.field14106_C, Variant.From(in field14084_A));
		P_0.AddProperty(Type1452_a.field14107_c, Variant.From(in field14085_A));
		P_0.AddProperty(Type1452_a.field14108_D, Variant.From(in field14086_a));
		P_0.AddProperty(Type1452_a.field14109_d, Variant.From(in field14087_A));
		P_0.AddProperty(Type1452_a.field14110_E, Variant.From(in field14088_a));
		P_0.AddProperty(Type1452_a.field14111_e, Variant.From(in field14089_B));
		P_0.AddProperty(Type1452_a.field14112_F, Variant.From(in field14090_a));
		P_0.AddProperty(Type1452_a.field14113_f, Variant.From(in field14091_b));
		P_0.AddProperty(Type1452_a.field14114_G, Variant.From(in field14093_C));
		P_0.AddProperty(Type1452_a.field14115_g, Variant.From(in field14094_c));
		P_0.AddProperty(Type1452_a.field14116_H, Variant.From(in field14095_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1452_a.field14102_A, out var value))
		{
			field14080_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14103_a, out var value2))
		{
			field14081_A = value2.As<Texture2D>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14104_B, out var value3))
		{
			field14082_A = value3.As<Type1472_V.Kind>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14105_b, out var value4))
		{
			field14083_A = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14106_C, out var value5))
		{
			field14084_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14107_c, out var value6))
		{
			field14085_A = value6.As<Color>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14108_D, out var value7))
		{
			field14086_a = value7.As<Color>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14109_d, out var value8))
		{
			field14087_A = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14110_E, out var value9))
		{
			field14088_a = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14111_e, out var value10))
		{
			field14089_B = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14112_F, out var value11))
		{
			field14090_a = value11.As<string>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14113_f, out var value12))
		{
			field14091_b = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14114_G, out var value13))
		{
			field14093_C = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14115_g, out var value14))
		{
			field14094_c = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type1452_a.field14116_H, out var value15))
		{
			field14095_a = value15.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method14256_B()
	{
		field14093_C = true;
		if (!field14088_a)
		{
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
		}
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method14257_b()
	{
		field14093_C = false;
		field14094_c = false;
		QueueRedraw();
	}
}
