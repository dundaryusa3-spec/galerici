using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_a;

public class Type657_M : Control
{
	public class Type658_A : MethodName
	{
		public static readonly StringName field5813_A = "_Ready";

		public static readonly StringName field5814_a = "SetBand";

		public static readonly StringName field5815_B = "Flash";

		public static readonly StringName field5816_b = "_Process";

		public static readonly StringName field5817_C = "_Draw";
	}

	public class Type659_a : PropertyName
	{
		public static readonly StringName field5818_A = "Value";

		public static readonly StringName field5819_a = "Active";

		public static readonly StringName field5820_B = "Hovering";

		public static readonly StringName field5821_b = "Cooling";

		public static readonly StringName field5822_C = "Mirrored";

		public static readonly StringName field5823_c = "_from";

		public static readonly StringName field5824_D = "_to";

		public static readonly StringName field5825_d = "_coreFrom";

		public static readonly StringName field5826_E = "_coreTo";

		public static readonly StringName field5827_e = "_value";

		public static readonly StringName field5828_F = "_flash";

		public static readonly StringName field5829_f = "_time";

		public static readonly StringName field5830_G = "_cooling";

		public static readonly StringName field5831_g = "_active";

		public static readonly StringName field5832_H = "_mirrored";

		public static readonly StringName field5833_h = "_hovering";
	}

	public class Type660_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type661_b
	{
		public Rect2 field5834_A;

		public Type657_M field5835_A;

		public float field5836_A;
	}

	private static readonly Color field5799_A = new Color("#4E8DDC");

	private const float field5800_A = 40f;

	private const float field5801_a = 12f;

	private float field5802_B = 0.55f;

	private float field5803_b = 0.75f;

	private float field5804_C = 0.61f;

	private float field5805_c = 0.69f;

	private float field5806_D;

	private float field5807_d;

	private float field5808_E;

	private float field5809_e;

	private bool field5810_A;

	private bool field5811_a;

	private bool field5812_B;

	public float Value
	{
		get
		{
			return field5806_D;
		}
		set
		{
			field5806_D = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public bool Active
	{
		get
		{
			return field5810_A;
		}
		set
		{
			if (field5810_A != value)
			{
				field5810_A = value;
				QueueRedraw();
			}
		}
	}

	public bool Hovering
	{
		get
		{
			return field5812_B;
		}
		set
		{
			if (field5812_B != value)
			{
				field5812_B = value;
				QueueRedraw();
			}
		}
	}

	public float Cooling
	{
		get
		{
			return field5809_e;
		}
		set
		{
			field5809_e = Mathf.Clamp(value, 0f, 1f);
			QueueRedraw();
		}
	}

	public bool Mirrored
	{
		get
		{
			return field5811_a;
		}
		set
		{
			if (field5811_a != value)
			{
				field5811_a = value;
				QueueRedraw();
			}
		}
	}

	public Type657_M()
	{
		base.CustomMinimumSize = new Vector2(188f, 236f);
		base.Size = base.CustomMinimumSize;
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Ready()
	{
		base.PivotOffset = base.Size / 2f;
	}

	public void Method4875_A(float P_0, float P_1, float P_2, float P_3)
	{
		field5802_B = P_0;
		field5803_b = P_1;
		field5804_C = P_2;
		field5805_c = P_3;
		QueueRedraw();
	}

	public void Method4876_A()
	{
		field5807_d = 1f;
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		if (IsVisibleInTree())
		{
			field5808_E += (float)P_0;
			if (field5807_d > 0f)
			{
				field5807_d = Mathf.Max(0f, field5807_d - (float)P_0 * 4f);
			}
			if (field5807_d > 0f || field5809_e > 0f || field5810_A)
			{
				QueueRedraw();
			}
		}
	}

	public override void _Draw()
	{
		Type661_b type661_b = default(Type661_b);
		type661_b.field5835_A = this;
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.95f), 14, 3, new Color(0.26f, 0.3f, 0.36f), 8), rect);
		type661_b.field5834_A = rect.Grow(-12f);
		float num = (field5811_a ? type661_b.field5834_A.Position.X : (type661_b.field5834_A.End.X - 40f));
		DrawRect(new Rect2(num, Method4888_A(field5802_B, ref type661_b), 40f, Method4888_A(0f, ref type661_b) - Method4888_A(field5802_B, ref type661_b)), field5799_A.Darkened(0.12f));
		DrawRect(new Rect2(num, Method4888_A(field5803_b, ref type661_b), 40f, Method4888_A(field5802_B, ref type661_b) - Method4888_A(field5803_b, ref type661_b)), Type1419_p.field13945_F.Darkened(0.12f));
		DrawRect(new Rect2(num, Method4888_A(field5805_c, ref type661_b), 40f, Method4888_A(field5804_C, ref type661_b) - Method4888_A(field5805_c, ref type661_b)), Type1419_p.field13945_F.Lightened(0.38f));
		DrawRect(new Rect2(num, Method4888_A(1f, ref type661_b), 40f, Method4888_A(field5803_b, ref type661_b) - Method4888_A(1f, ref type661_b)), Type1419_p.field13947_G);
		float num2 = Method4888_A(field5806_D, ref type661_b);
		if (field5806_D > 0.004f)
		{
			DrawRect(new Rect2(num, num2, 40f, Method4888_A(0f, ref type661_b) - num2), new Color(1f, 1f, 1f, 0.2f));
		}
		DrawRect(new Rect2(num, type661_b.field5834_A.Position.Y, 5f, type661_b.field5834_A.Size.Y), new Color(1f, 1f, 1f, 0.1f));
		DrawRect(new Rect2(num, type661_b.field5834_A.Position.Y, 40f, type661_b.field5834_A.Size.Y), Type1419_p.field13953_J, filled: false, 2f);
		int num3 = ((field5806_D >= field5803_b) ? 2 : ((field5806_D >= field5802_B) ? 1 : 0));
		type661_b.field5836_A = (field5811_a ? (num + 40f + 34f) : (num - 34f));
		Method4889_A(Type870_c.Method6855_b("GOSONG"), (Method4888_A(field5803_b, ref type661_b) + Method4888_A(1f, ref type661_b)) * 0.5f, Type1419_p.field13947_G.Lightened(0.2f), num3 == 2, ref type661_b);
		Method4889_A(Type870_c.Method6855_b("MELELEH"), (Method4888_A(field5802_B, ref type661_b) + Method4888_A(field5803_b, ref type661_b)) * 0.5f, Type1419_p.field13945_F.Lightened(0.25f), num3 == 1, ref type661_b);
		Method4889_A(Type870_c.Method6855_b("DINGIN"), (Method4888_A(0f, ref type661_b) + Method4888_A(field5802_B, ref type661_b)) * 0.5f, field5799_A.Lightened(0.25f), num3 == 0, ref type661_b);
		float num4 = (field5811_a ? 1f : (-1f));
		float num5 = (field5811_a ? (num + 40f) : num);
		Vector2 vector = new Vector2(num5 - num4 * 3f, num2);
		DrawColoredPolygon(new Vector2[3]
		{
			vector + new Vector2((0f - num4) * 5f, 0f),
			vector + new Vector2(num4 * 29f, -17f),
			vector + new Vector2(num4 * 29f, 17f)
		}, Type1419_p.field13953_J);
		DrawColoredPolygon(new Vector2[3]
		{
			vector,
			vector + new Vector2(num4 * 25f, -13f),
			vector + new Vector2(num4 * 25f, 13f)
		}, Type1419_p.field13943_E);
		DrawLine(new Vector2(num - 2f, num2), new Vector2(num + 40f + 2f, num2), Type1419_p.field13953_J, 7f);
		DrawLine(new Vector2(num - 2f, num2), new Vector2(num + 40f + 2f, num2), Type1419_p.field13956_k, 3f);
		if (field5809_e > 0f)
		{
			float a = 0.55f + 0.45f * Mathf.Sin(field5808_E * 14f);
			DrawStyleBox(Type1419_p.Method14062_A(new Color(Type1419_p.field13947_G, 0.08f), 14, 5, new Color(Type1419_p.field13947_G.Lightened(0.15f), a)), rect);
		}
		if (field5807_d > 0f)
		{
			DrawStyleBox(Type1419_p.Method14062_A(new Color(1f, 1f, 1f, 0.5f * field5807_d)), rect);
		}
		string text = ((field5809_e > 0f) ? Type870_c.Method6855_b("TUNGGU DINGIN...") : (field5810_A ? (num3 switch
		{
			0 => Type870_c.Method6855_b("TAHAN..."), 
			1 => Type870_c.Method6855_b("LEPAS!"), 
			_ => Type870_c.Method6855_b("ANGKAT!"), 
		}) : (field5812_B ? Type1076_Y.HoldCaps : "")));
		if (text.Length > 0)
		{
			Color value = ((field5809_e > 0f) ? Type1419_p.field13950_h : ((!field5810_A) ? Type1419_p.field13943_E : (num3 switch
			{
				2 => Type1419_p.field13947_G.Lightened(0.2f), 
				1 => Type1419_p.field13945_F.Lightened(0.3f), 
				_ => Type1419_p.field13956_k, 
			})));
			int fontSize = ((field5810_A && num3 == 1 && field5809_e <= 0f) ? (34 + (int)(3f * Mathf.Sin(field5808_E * 18f))) : 27);
			Font fontHeavy = Type1419_p.FontHeavy;
			Vector2 stringSize = fontHeavy.GetStringSize(text, HorizontalAlignment.Left, -1f, fontSize, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 pos = new Vector2(base.Size.X * 0.5f - stringSize.X * 0.5f, base.Size.Y + 8f + fontHeavy.GetAscent(fontSize));
			DrawStringOutline(fontHeavy, pos, text, HorizontalAlignment.Left, -1f, fontSize, 9, new Color(0.08f, 0.08f, 0.1f, 0.92f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(fontHeavy, pos, text, HorizontalAlignment.Left, -1f, fontSize, value, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type658_A.field5813_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type658_A.field5814_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "coreFrom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "coreTo", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type658_A.field5815_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type658_A.field5816_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type658_A.field5817_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type658_A.field5813_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type658_A.field5814_a && P_1.Count == 4)
		{
			Method4875_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type658_A.field5815_B && P_1.Count == 0)
		{
			Method4876_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type658_A.field5816_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type658_A.field5817_C && P_1.Count == 0)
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
		if (method == Type658_A.field5813_A)
		{
			return true;
		}
		if (method == Type658_A.field5814_a)
		{
			return true;
		}
		if (method == Type658_A.field5815_B)
		{
			return true;
		}
		if (method == Type658_A.field5816_b)
		{
			return true;
		}
		if (method == Type658_A.field5817_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type659_a.field5818_A)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5819_a)
		{
			Active = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type659_a.field5820_B)
		{
			Hovering = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type659_a.field5821_b)
		{
			Cooling = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5822_C)
		{
			Mirrored = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type659_a.field5823_c)
		{
			field5802_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5824_D)
		{
			field5803_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5825_d)
		{
			field5804_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5826_E)
		{
			field5805_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5827_e)
		{
			field5806_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5828_F)
		{
			field5807_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5829_f)
		{
			field5808_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5830_G)
		{
			field5809_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type659_a.field5831_g)
		{
			field5810_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type659_a.field5832_H)
		{
			field5811_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type659_a.field5833_h)
		{
			field5812_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type659_a.field5818_A)
		{
			from = Value;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type659_a.field5819_a)
		{
			from2 = Active;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type659_a.field5820_B)
		{
			from2 = Hovering;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type659_a.field5821_b)
		{
			from = Cooling;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type659_a.field5822_C)
		{
			from2 = Mirrored;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type659_a.field5823_c)
		{
			value = VariantUtils.CreateFrom(in field5802_B);
			return true;
		}
		if (name == Type659_a.field5824_D)
		{
			value = VariantUtils.CreateFrom(in field5803_b);
			return true;
		}
		if (name == Type659_a.field5825_d)
		{
			value = VariantUtils.CreateFrom(in field5804_C);
			return true;
		}
		if (name == Type659_a.field5826_E)
		{
			value = VariantUtils.CreateFrom(in field5805_c);
			return true;
		}
		if (name == Type659_a.field5827_e)
		{
			value = VariantUtils.CreateFrom(in field5806_D);
			return true;
		}
		if (name == Type659_a.field5828_F)
		{
			value = VariantUtils.CreateFrom(in field5807_d);
			return true;
		}
		if (name == Type659_a.field5829_f)
		{
			value = VariantUtils.CreateFrom(in field5808_E);
			return true;
		}
		if (name == Type659_a.field5830_G)
		{
			value = VariantUtils.CreateFrom(in field5809_e);
			return true;
		}
		if (name == Type659_a.field5831_g)
		{
			value = VariantUtils.CreateFrom(in field5810_A);
			return true;
		}
		if (name == Type659_a.field5832_H)
		{
			value = VariantUtils.CreateFrom(in field5811_a);
			return true;
		}
		if (name == Type659_a.field5833_h)
		{
			value = VariantUtils.CreateFrom(in field5812_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type659_a.field5823_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5824_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5825_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5826_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5827_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5828_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5829_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5830_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type659_a.field5831_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type659_a.field5832_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type659_a.field5833_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5818_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type659_a.field5819_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type659_a.field5820_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type659_a.field5821_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type659_a.field5822_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type659_a.field5818_A, Variant.From<float>(Value));
		P_0.AddProperty(Type659_a.field5819_a, Variant.From<bool>(Active));
		P_0.AddProperty(Type659_a.field5820_B, Variant.From<bool>(Hovering));
		P_0.AddProperty(Type659_a.field5821_b, Variant.From<float>(Cooling));
		P_0.AddProperty(Type659_a.field5822_C, Variant.From<bool>(Mirrored));
		P_0.AddProperty(Type659_a.field5823_c, Variant.From(in field5802_B));
		P_0.AddProperty(Type659_a.field5824_D, Variant.From(in field5803_b));
		P_0.AddProperty(Type659_a.field5825_d, Variant.From(in field5804_C));
		P_0.AddProperty(Type659_a.field5826_E, Variant.From(in field5805_c));
		P_0.AddProperty(Type659_a.field5827_e, Variant.From(in field5806_D));
		P_0.AddProperty(Type659_a.field5828_F, Variant.From(in field5807_d));
		P_0.AddProperty(Type659_a.field5829_f, Variant.From(in field5808_E));
		P_0.AddProperty(Type659_a.field5830_G, Variant.From(in field5809_e));
		P_0.AddProperty(Type659_a.field5831_g, Variant.From(in field5810_A));
		P_0.AddProperty(Type659_a.field5832_H, Variant.From(in field5811_a));
		P_0.AddProperty(Type659_a.field5833_h, Variant.From(in field5812_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type659_a.field5818_A, out var value))
		{
			Value = value.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5819_a, out var value2))
		{
			Active = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type659_a.field5820_B, out var value3))
		{
			Hovering = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type659_a.field5821_b, out var value4))
		{
			Cooling = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5822_C, out var value5))
		{
			Mirrored = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type659_a.field5823_c, out var value6))
		{
			field5802_B = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5824_D, out var value7))
		{
			field5803_b = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5825_d, out var value8))
		{
			field5804_C = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5826_E, out var value9))
		{
			field5805_c = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5827_e, out var value10))
		{
			field5806_D = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5828_F, out var value11))
		{
			field5807_d = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5829_f, out var value12))
		{
			field5808_E = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5830_G, out var value13))
		{
			field5809_e = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type659_a.field5831_g, out var value14))
		{
			field5810_A = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type659_a.field5832_H, out var value15))
		{
			field5811_a = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type659_a.field5833_h, out var value16))
		{
			field5812_B = value16.As<bool>();
		}
	}

	[CompilerGenerated]
	private float Method4888_A(float P_0, ref Type661_b P_1)
	{
		return P_1.field5834_A.End.Y - P_1.field5834_A.Size.Y * Mathf.Clamp(P_0, 0f, 1f);
	}

	[CompilerGenerated]
	private void Method4889_A(string P_0, float P_1, Color P_2, bool P_3, ref Type661_b P_4)
	{
		Font fontHeavy = Type1419_p.FontHeavy;
		int fontSize = (P_3 ? 25 : 22);
		Vector2 stringSize = fontHeavy.GetStringSize(P_0, HorizontalAlignment.Left, -1f, fontSize, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		float x = (field5811_a ? P_4.field5836_A : (P_4.field5836_A - stringSize.X));
		Vector2 pos = new Vector2(x, P_1 + (fontHeavy.GetAscent(fontSize) - fontHeavy.GetDescent(fontSize)) * 0.5f);
		DrawString(fontHeavy, pos, P_0, HorizontalAlignment.Left, -1f, fontSize, P_3 ? P_2 : new Color(P_2, 0.62f), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}
}
