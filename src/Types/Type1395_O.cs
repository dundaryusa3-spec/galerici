using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_k;
using ServisJaya;

namespace Recovered_c;

public class Type1395_O : HBoxContainer
{
	public class Type1396_A : MethodName
	{
		public static readonly StringName field13831_A = "_Ready";

		public static readonly StringName field13832_a = "Make";

		public static readonly StringName field13833_B = "_Process";

		public static readonly StringName field13834_b = "Refresh";

		public static readonly StringName field13835_C = "Fit";
	}

	public class Type1397_a : PropertyName
	{
		public static readonly StringName field13836_A = "_debt";

		public static readonly StringName field13837_a = "_news";

		public static readonly StringName field13838_B = "_slow";

		public static readonly StringName field13839_b = "_turn";

		public static readonly StringName field13840_C = "_newsIndex";

		public static readonly StringName field13841_c = "_debtText";

		public static readonly StringName field13842_D = "_newsText";

		public static readonly StringName field13843_d = "_urgent";
	}

	public class Type1398_B : SignalName
	{
	}

	private Type1446_h field13822_A;

	private Type1446_h field13823_a;

	private double field13824_A;

	private double field13825_a;

	private int field13826_A;

	private string field13827_A = "";

	private string field13828_a = "";

	private bool field13829_A;

	[CompilerGenerated]
	private Action field13830_A;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field13830_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field13830_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field13830_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field13830_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Rect2? Method13925_A()
	{
		if (field13822_A == null)
		{
			return null;
		}
		Rect2? result = null;
		Type1446_h[] array = new Type1446_h[2] { field13822_A, field13823_a };
		foreach (Type1446_h type1446_h in array)
		{
			if (type1446_h.Visible)
			{
				result = ((!result.HasValue) ? type1446_h.GetGlobalRect() : result.Value.Merge(type1446_h.GetGlobalRect()));
			}
		}
		return result;
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Alignment = AlignmentMode.Center;
		AddThemeConstantOverride("separation", 10);
		field13822_A = Method13927_A("Debt");
		field13823_a = Method13927_A("News");
		Method13929_a();
	}

	private Type1446_h Method13927_A(string P_0)
	{
		Type1446_h type1446_h = Type1419_p.Method14075_A("", BtnStyle.Dark, 21, delegate
		{
			field13830_A?.Invoke();
		});
		type1446_h.Name = P_0;
		type1446_h.Visible = false;
		type1446_h.field14069_A = "paper_rustle";
		type1446_h.SizeFlagsVertical = SizeFlags.ShrinkBegin;
		type1446_h.TooltipText = Type870_c.Method6855_b("Buka Buku Usaha");
		AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		return type1446_h;
	}

	public override void _Process(double P_0)
	{
		if (IsVisibleInTree())
		{
			field13825_a += P_0;
			field13824_A -= P_0;
			if (!(field13824_A > 0.0))
			{
				field13824_A = 0.25;
				Method13929_a();
			}
		}
	}

	private void Method13929_a()
	{
		Type1218_G sim = Type841_x.Sim;
		string text = sim?.Method11717_F() ?? "";
		bool flag = sim?.DebtUrgent ?? false;
		if (text != field13827_A || flag != field13829_A)
		{
			field13827_A = text;
			field13829_A = flag;
			field13822_A.Text = text;
			field13822_A.Style = (flag ? BtnStyle.Red : BtnStyle.Dark);
		}
		List<string> list = sim?.Method11737_I() ?? new List<string>();
		if (field13825_a >= 4.5)
		{
			field13825_a = 0.0;
			field13826_A++;
		}
		string text2 = ((list.Count == 0) ? "" : list[field13826_A % list.Count]);
		if (text2 != field13828_a)
		{
			field13828_a = text2;
			field13823_a.Text = text2;
		}
		Method13930_A(text != "", text2 != "", flag);
	}

	private void Method13930_A(bool P_0, bool P_1, bool P_2)
	{
		bool flag = P_0;
		bool flag2 = P_1;
		(float, float)? topGap = ShopHud.TopGap;
		if (topGap.HasValue)
		{
			(float, float) valueOrDefault = topGap.GetValueOrDefault();
			Control parentControl = GetParentControl();
			if (parentControl != null)
			{
				Rect2 globalRect = parentControl.GetGlobalRect();
				base.OffsetLeft = valueOrDefault.Item1 - globalRect.Position.X;
				base.OffsetRight = valueOrDefault.Item2 - globalRect.End.X;
				float num = field13822_A.GetCombinedMinimumSize().X + (float)GetThemeConstant("separation") + field13823_a.GetCombinedMinimumSize().X;
				if (P_0 && P_1 && num > valueOrDefault.Item2 - valueOrDefault.Item1)
				{
					flag2 = !P_2 && field13826_A % 2 == 1;
					flag = !flag2;
				}
				goto IL_00e1;
			}
		}
		float offsetLeft = (base.OffsetRight = 0f);
		base.OffsetLeft = offsetLeft;
		goto IL_00e1;
		IL_00e1:
		if (field13822_A.Visible != flag)
		{
			field13822_A.Visible = flag;
		}
		if (field13823_a.Visible != flag2)
		{
			field13823_a.Visible = flag2;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1396_A.field13831_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1396_A.field13832_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1396_A.field13833_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1396_A.field13834_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1396_A.field13835_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "debt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "news", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "urgent", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1396_A.field13831_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1396_A.field13832_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method13927_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1396_A.field13833_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1396_A.field13834_b && P_1.Count == 0)
		{
			Method13929_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1396_A.field13835_C && P_1.Count == 3)
		{
			Method13930_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1396_A.field13831_A)
		{
			return true;
		}
		if (method == Type1396_A.field13832_a)
		{
			return true;
		}
		if (method == Type1396_A.field13833_B)
		{
			return true;
		}
		if (method == Type1396_A.field13834_b)
		{
			return true;
		}
		if (method == Type1396_A.field13835_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1397_a.field13836_A)
		{
			field13822_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1397_a.field13837_a)
		{
			field13823_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1397_a.field13838_B)
		{
			field13824_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1397_a.field13839_b)
		{
			field13825_a = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1397_a.field13840_C)
		{
			field13826_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1397_a.field13841_c)
		{
			field13827_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1397_a.field13842_D)
		{
			field13828_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1397_a.field13843_d)
		{
			field13829_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1397_a.field13836_A)
		{
			value = VariantUtils.CreateFrom(in field13822_A);
			return true;
		}
		if (name == Type1397_a.field13837_a)
		{
			value = VariantUtils.CreateFrom(in field13823_a);
			return true;
		}
		if (name == Type1397_a.field13838_B)
		{
			value = VariantUtils.CreateFrom(in field13824_A);
			return true;
		}
		if (name == Type1397_a.field13839_b)
		{
			value = VariantUtils.CreateFrom(in field13825_a);
			return true;
		}
		if (name == Type1397_a.field13840_C)
		{
			value = VariantUtils.CreateFrom(in field13826_A);
			return true;
		}
		if (name == Type1397_a.field13841_c)
		{
			value = VariantUtils.CreateFrom(in field13827_A);
			return true;
		}
		if (name == Type1397_a.field13842_D)
		{
			value = VariantUtils.CreateFrom(in field13828_a);
			return true;
		}
		if (name == Type1397_a.field13843_d)
		{
			value = VariantUtils.CreateFrom(in field13829_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1397_a.field13836_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1397_a.field13837_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1397_a.field13838_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1397_a.field13839_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1397_a.field13840_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1397_a.field13841_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1397_a.field13842_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1397_a.field13843_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1397_a.field13836_A, Variant.From(in field13822_A));
		P_0.AddProperty(Type1397_a.field13837_a, Variant.From(in field13823_a));
		P_0.AddProperty(Type1397_a.field13838_B, Variant.From(in field13824_A));
		P_0.AddProperty(Type1397_a.field13839_b, Variant.From(in field13825_a));
		P_0.AddProperty(Type1397_a.field13840_C, Variant.From(in field13826_A));
		P_0.AddProperty(Type1397_a.field13841_c, Variant.From(in field13827_A));
		P_0.AddProperty(Type1397_a.field13842_D, Variant.From(in field13828_a));
		P_0.AddProperty(Type1397_a.field13843_d, Variant.From(in field13829_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1397_a.field13836_A, out var value))
		{
			field13822_A = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13837_a, out var value2))
		{
			field13823_a = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13838_B, out var value3))
		{
			field13824_A = value3.As<double>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13839_b, out var value4))
		{
			field13825_a = value4.As<double>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13840_C, out var value5))
		{
			field13826_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13841_c, out var value6))
		{
			field13827_A = value6.As<string>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13842_D, out var value7))
		{
			field13828_a = value7.As<string>();
		}
		if (P_0.TryGetProperty(Type1397_a.field13843_d, out var value8))
		{
			field13829_A = value8.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method13940_B()
	{
		field13830_A?.Invoke();
	}
}
