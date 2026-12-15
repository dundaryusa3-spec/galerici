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

public class Type2088_v : PanelContainer
{
	public class Type2089_A : MethodName
	{
		public static readonly StringName field17416_A = "_Ready";

		public static readonly StringName field17417_a = "_GuiInput";

		public static readonly StringName field17418_B = "_Notification";

		public static readonly StringName field17419_b = "Press";

		public static readonly StringName field17420_C = "Animate";

		public static readonly StringName field17421_c = "_Draw";
	}

	public class Type2090_a : PropertyName
	{
		public static readonly StringName field17422_A = "Disabled";

		public static readonly StringName field17423_a = "Hovered";

		public static readonly StringName field17424_B = "PaperColor";

		public static readonly StringName field17425_b = "EdgeColor";

		public static readonly StringName field17426_C = "Pad";

		public static readonly StringName field17427_c = "PadTop";

		public static readonly StringName field17428_D = "Radius";

		public static readonly StringName field17429_d = "ShadowSize";

		public static readonly StringName field17430_E = "Pin";

		public static readonly StringName field17431_e = "PinColor";

		public static readonly StringName field17432_F = "MiniTape";

		public static readonly StringName field17433_f = "Tilt";

		public static readonly StringName field17434_G = "Clickable";

		public static readonly StringName field17435_g = "BlockMouse";

		public static readonly StringName field17436_H = "ClickSound";

		public static readonly StringName field17437_h = "_disabled";

		public static readonly StringName field17438_I = "_hover";

		public static readonly StringName field17439_i = "_down";

		public static readonly StringName field17440_J = "_box";

		public static readonly StringName field17441_j = "MaxGrow";
	}

	public class Type2091_B : SignalName
	{
	}

	public Color field17396_A = Type1419_p.field13936_a;

	public Color field17397_a = new Color(Type1419_p.field13938_b, 0.9f);

	public int field17398_A = 16;

	public int field17399_a = -1;

	public int field17400_B = 8;

	public int field17401_b = 7;

	public bool field17402_A;

	public Color field17403_B = Type1419_p.field13947_G;

	public bool field17404_a;

	public float field17405_A;

	public bool field17406_B;

	public bool field17407_b;

	public string field17408_A = "ui_click";

	[CompilerGenerated]
	private Action field17409_A;

	private Color? field17410_A;

	private bool field17411_C;

	private bool field17412_c;

	private bool field17413_D;

	private StyleBoxFlat field17414_A;

	public float field17415_a;

	public Color? Accent
	{
		get
		{
			return field17410_A;
		}
		set
		{
			field17410_A = value;
			field17414_A = null;
			QueueRedraw();
		}
	}

	public bool Disabled
	{
		get
		{
			return field17411_C;
		}
		set
		{
			field17411_C = value;
			base.MouseDefaultCursorShape = (CursorShape)((field17406_B && !value) ? 2 : 0);
			base.Modulate = new Color(1f, 1f, 1f, value ? 0.55f : 1f);
			if (value && IsInsideTree())
			{
				base.Scale = Vector2.One;
			}
		}
	}

	public bool Hovered => field17412_c;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field17409_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field17409_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field17409_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field17409_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		StyleBoxEmpty styleBoxEmpty = new StyleBoxEmpty();
		styleBoxEmpty.SetContentMarginAll(field17398_A);
		styleBoxEmpty.ContentMarginTop = ((field17399_a >= 0) ? field17399_a : (field17398_A + ((field17402_A || field17404_a) ? 8 : 0)));
		AddThemeStyleboxOverride("panel", styleBoxEmpty);
		base.MouseFilter = (MouseFilterEnum)((field17407_b || field17406_B) ? 0 : 1);
		base.Resized += delegate
		{
			base.PivotOffset = base.Size / 2f;
			QueueRedraw();
		};
		if (Mathf.Abs(field17405_A) > 0.01f)
		{
			base.RotationDegrees = field17405_A;
		}
		if (!field17406_B)
		{
			return;
		}
		base.MouseDefaultCursorShape = (CursorShape)(field17411_C ? 0 : 2);
		base.MouseEntered += delegate
		{
			field17412_c = true;
			if (!field17411_C)
			{
				Type841_x.Audio?.Method561_A("ui_hover", -14f);
				Method18038_A(1.03f);
				QueueRedraw();
			}
		};
		base.MouseExited += delegate
		{
			field17412_c = false;
			field17413_D = false;
			Method18038_A(1f);
			QueueRedraw();
		};
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (field17406_B && !field17411_C && P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field17413_D = true;
				Method18038_A(0.97f);
			}
			else if (field17413_D)
			{
				field17413_D = false;
				Method18038_A(field17412_c ? 1.03f : 1f);
				AcceptEvent();
				Method18037_A();
			}
		}
	}

	public override void _Notification(int P_0)
	{
		if ((long)P_0 == 47 && field17413_D)
		{
			field17413_D = false;
			Method18038_A(field17412_c ? 1.03f : 1f);
		}
	}

	public void Method18037_A()
	{
		if (!field17411_C)
		{
			if (!string.IsNullOrEmpty(field17408_A))
			{
				Type841_x.Audio?.Method561_A(field17408_A, -4f);
			}
			field17409_A?.Invoke();
		}
	}

	private void Method18038_A(float P_0)
	{
		if (IsInsideTree())
		{
			base.PivotOffset = base.Size / 2f;
			Vector2 vector = new Vector2(P_0, P_0);
			if (field17415_a > 0f && base.Size.X > 1f && base.Size.Y > 1f)
			{
				float value = P_0 - 1f;
				float num = 2f * field17415_a / base.Size.X;
				float num2 = 2f * field17415_a / base.Size.Y;
				vector = new Vector2(1f + Mathf.Clamp(value, 0f - num, num), 1f + Mathf.Clamp(value, 0f - num2, num2));
			}
			CreateTween().TweenProperty(this, "scale", vector, 0.10000000149011612).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		if (field17414_A == null)
		{
			field17414_A = Type1419_p.Method14062_A(field17396_A, field17400_B, field17410_A.HasValue ? 4 : 2, field17410_A ?? field17397_a, field17401_b);
			field17414_A.ShadowColor = new Color(0f, 0f, 0f, 0.2f);
		}
		field17414_A.BgColor = ((field17406_B && field17412_c && !field17411_C) ? field17396_A.Lightened(0.35f) : field17396_A);
		DrawStyleBox(field17414_A, rect);
		DrawRect(new Rect2(field17400_B, 2f, Mathf.Max(0f, base.Size.X - (float)(field17400_B * 2)), 4f), new Color(1f, 1f, 1f, 0.22f));
		if (field17404_a)
		{
			float num = Mathf.Min(86f, base.Size.X * 0.4f);
			DrawSetTransform(new Vector2(base.Size.X * 0.5f, 1f), Mathf.DegToRad(-3f), Vector2.One);
			DrawRect(new Rect2((0f - num) / 2f, -11f, num, 22f), Type1419_p.field13942_d);
			DrawRect(new Rect2((0f - num) / 2f, -11f, 5f, 22f), new Color(1f, 1f, 1f, 0.16f));
			DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
		}
		if (field17402_A)
		{
			Vector2 vector = new Vector2(base.Size.X * 0.5f, 6f);
			DrawCircle(vector + new Vector2(3f, 5f), 10f, new Color(0f, 0f, 0f, 0.22f));
			DrawCircle(vector, 10f, field17403_B.Darkened(0.25f));
			DrawCircle(vector + new Vector2(-1f, -1.5f), 8f, field17403_B);
			DrawCircle(vector + new Vector2(-3.5f, -4f), 2.6f, new Color(1f, 1f, 1f, 0.55f));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type2089_A.field17416_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2089_A.field17417_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2089_A.field17418_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2089_A.field17419_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2089_A.field17420_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2089_A.field17421_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2089_A.field17416_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2089_A.field17417_a && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2089_A.field17418_B && P_1.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2089_A.field17419_b && P_1.Count == 0)
		{
			Method18037_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2089_A.field17420_C && P_1.Count == 1)
		{
			Method18038_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2089_A.field17421_c && P_1.Count == 0)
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
		if (method == Type2089_A.field17416_A)
		{
			return true;
		}
		if (method == Type2089_A.field17417_a)
		{
			return true;
		}
		if (method == Type2089_A.field17418_B)
		{
			return true;
		}
		if (method == Type2089_A.field17419_b)
		{
			return true;
		}
		if (method == Type2089_A.field17420_C)
		{
			return true;
		}
		if (method == Type2089_A.field17421_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2090_a.field17422_A)
		{
			Disabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17424_B)
		{
			field17396_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2090_a.field17425_b)
		{
			field17397_a = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2090_a.field17426_C)
		{
			field17398_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2090_a.field17427_c)
		{
			field17399_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2090_a.field17428_D)
		{
			field17400_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2090_a.field17429_d)
		{
			field17401_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2090_a.field17430_E)
		{
			field17402_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17431_e)
		{
			field17403_B = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2090_a.field17432_F)
		{
			field17404_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17433_f)
		{
			field17405_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2090_a.field17434_G)
		{
			field17406_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17435_g)
		{
			field17407_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17436_H)
		{
			field17408_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2090_a.field17437_h)
		{
			field17411_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17438_I)
		{
			field17412_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17439_i)
		{
			field17413_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2090_a.field17440_J)
		{
			field17414_A = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		if (name == Type2090_a.field17441_j)
		{
			field17415_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type2090_a.field17422_A)
		{
			from = Disabled;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2090_a.field17423_a)
		{
			from = Hovered;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2090_a.field17424_B)
		{
			value = VariantUtils.CreateFrom(in field17396_A);
			return true;
		}
		if (name == Type2090_a.field17425_b)
		{
			value = VariantUtils.CreateFrom(in field17397_a);
			return true;
		}
		if (name == Type2090_a.field17426_C)
		{
			value = VariantUtils.CreateFrom(in field17398_A);
			return true;
		}
		if (name == Type2090_a.field17427_c)
		{
			value = VariantUtils.CreateFrom(in field17399_a);
			return true;
		}
		if (name == Type2090_a.field17428_D)
		{
			value = VariantUtils.CreateFrom(in field17400_B);
			return true;
		}
		if (name == Type2090_a.field17429_d)
		{
			value = VariantUtils.CreateFrom(in field17401_b);
			return true;
		}
		if (name == Type2090_a.field17430_E)
		{
			value = VariantUtils.CreateFrom(in field17402_A);
			return true;
		}
		if (name == Type2090_a.field17431_e)
		{
			value = VariantUtils.CreateFrom(in field17403_B);
			return true;
		}
		if (name == Type2090_a.field17432_F)
		{
			value = VariantUtils.CreateFrom(in field17404_a);
			return true;
		}
		if (name == Type2090_a.field17433_f)
		{
			value = VariantUtils.CreateFrom(in field17405_A);
			return true;
		}
		if (name == Type2090_a.field17434_G)
		{
			value = VariantUtils.CreateFrom(in field17406_B);
			return true;
		}
		if (name == Type2090_a.field17435_g)
		{
			value = VariantUtils.CreateFrom(in field17407_b);
			return true;
		}
		if (name == Type2090_a.field17436_H)
		{
			value = VariantUtils.CreateFrom(in field17408_A);
			return true;
		}
		if (name == Type2090_a.field17437_h)
		{
			value = VariantUtils.CreateFrom(in field17411_C);
			return true;
		}
		if (name == Type2090_a.field17438_I)
		{
			value = VariantUtils.CreateFrom(in field17412_c);
			return true;
		}
		if (name == Type2090_a.field17439_i)
		{
			value = VariantUtils.CreateFrom(in field17413_D);
			return true;
		}
		if (name == Type2090_a.field17440_J)
		{
			value = VariantUtils.CreateFrom(in field17414_A);
			return true;
		}
		if (name == Type2090_a.field17441_j)
		{
			value = VariantUtils.CreateFrom(in field17415_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Color, Type2090_a.field17424_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2090_a.field17425_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2090_a.field17426_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2090_a.field17427_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2090_a.field17428_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2090_a.field17429_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17430_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2090_a.field17431_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17432_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2090_a.field17433_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17434_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17435_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2090_a.field17436_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17437_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17438_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17439_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2090_a.field17440_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17422_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2090_a.field17423_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2090_a.field17441_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2090_a.field17422_A, Variant.From<bool>(Disabled));
		P_0.AddProperty(Type2090_a.field17424_B, Variant.From(in field17396_A));
		P_0.AddProperty(Type2090_a.field17425_b, Variant.From(in field17397_a));
		P_0.AddProperty(Type2090_a.field17426_C, Variant.From(in field17398_A));
		P_0.AddProperty(Type2090_a.field17427_c, Variant.From(in field17399_a));
		P_0.AddProperty(Type2090_a.field17428_D, Variant.From(in field17400_B));
		P_0.AddProperty(Type2090_a.field17429_d, Variant.From(in field17401_b));
		P_0.AddProperty(Type2090_a.field17430_E, Variant.From(in field17402_A));
		P_0.AddProperty(Type2090_a.field17431_e, Variant.From(in field17403_B));
		P_0.AddProperty(Type2090_a.field17432_F, Variant.From(in field17404_a));
		P_0.AddProperty(Type2090_a.field17433_f, Variant.From(in field17405_A));
		P_0.AddProperty(Type2090_a.field17434_G, Variant.From(in field17406_B));
		P_0.AddProperty(Type2090_a.field17435_g, Variant.From(in field17407_b));
		P_0.AddProperty(Type2090_a.field17436_H, Variant.From(in field17408_A));
		P_0.AddProperty(Type2090_a.field17437_h, Variant.From(in field17411_C));
		P_0.AddProperty(Type2090_a.field17438_I, Variant.From(in field17412_c));
		P_0.AddProperty(Type2090_a.field17439_i, Variant.From(in field17413_D));
		P_0.AddProperty(Type2090_a.field17440_J, Variant.From(in field17414_A));
		P_0.AddProperty(Type2090_a.field17441_j, Variant.From(in field17415_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2090_a.field17422_A, out var value))
		{
			Disabled = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17424_B, out var value2))
		{
			field17396_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17425_b, out var value3))
		{
			field17397_a = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17426_C, out var value4))
		{
			field17398_A = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17427_c, out var value5))
		{
			field17399_a = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17428_D, out var value6))
		{
			field17400_B = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17429_d, out var value7))
		{
			field17401_b = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17430_E, out var value8))
		{
			field17402_A = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17431_e, out var value9))
		{
			field17403_B = value9.As<Color>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17432_F, out var value10))
		{
			field17404_a = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17433_f, out var value11))
		{
			field17405_A = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17434_G, out var value12))
		{
			field17406_B = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17435_g, out var value13))
		{
			field17407_b = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17436_H, out var value14))
		{
			field17408_A = value14.As<string>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17437_h, out var value15))
		{
			field17411_C = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17438_I, out var value16))
		{
			field17412_c = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17439_i, out var value17))
		{
			field17413_D = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17440_J, out var value18))
		{
			field17414_A = value18.As<StyleBoxFlat>();
		}
		if (P_0.TryGetProperty(Type2090_a.field17441_j, out var value19))
		{
			field17415_a = value19.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method18049_a()
	{
		base.PivotOffset = base.Size / 2f;
		QueueRedraw();
	}

	[CompilerGenerated]
	private void Method18050_B()
	{
		field17412_c = true;
		if (!field17411_C)
		{
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
			Method18038_A(1.03f);
			QueueRedraw();
		}
	}

	[CompilerGenerated]
	private void Method18051_b()
	{
		field17412_c = false;
		field17413_D = false;
		Method18038_A(1f);
		QueueRedraw();
	}
}
