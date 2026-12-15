using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_l;

namespace Recovered_D;

public class Type1775_H : HBoxContainer
{
	public class Type1776_A : MethodName
	{
		public static readonly StringName field15491_A = "_Ready";

		public static readonly StringName field15492_a = "Make";

		public static readonly StringName field15493_B = "ShowPcShop";

		public static readonly StringName field15494_b = "Set";
	}

	public class Type1777_a : PropertyName
	{
		public static readonly StringName field15495_A = "Counter";

		public static readonly StringName field15496_a = "Bench";

		public static readonly StringName field15497_B = "PcShop";

		public static readonly StringName field15498_b = "Pos";

		public static readonly StringName field15499_C = "Upgrade";

		public static readonly StringName field15500_c = "CloseShop";
	}

	public class Type1778_B : SignalName
	{
	}

	[CompilerGenerated]
	private Type1450_T field15482_A;

	[CompilerGenerated]
	private Type1450_T field15483_a;

	[CompilerGenerated]
	private Type1450_T field15484_B;

	[CompilerGenerated]
	private Type1450_T field15485_b;

	[CompilerGenerated]
	private Type1450_T field15486_C;

	[CompilerGenerated]
	private Type1450_T field15487_c;

	[CompilerGenerated]
	private Action<string> field15488_A;

	[CompilerGenerated]
	private Action<string, Control> field15489_A;

	private const float field15490_A = 98f;

	public Type1450_T Counter
	{
		[CompilerGenerated]
		get
		{
			return field15482_A;
		}
		[CompilerGenerated]
		private set
		{
			field15482_A = value;
		}
	}

	public Type1450_T Bench
	{
		[CompilerGenerated]
		get
		{
			return field15483_a;
		}
		[CompilerGenerated]
		private set
		{
			field15483_a = value;
		}
	}

	public Type1450_T PcShop
	{
		[CompilerGenerated]
		get
		{
			return field15484_B;
		}
		[CompilerGenerated]
		private set
		{
			field15484_B = value;
		}
	}

	public Type1450_T Pos
	{
		[CompilerGenerated]
		get
		{
			return field15485_b;
		}
		[CompilerGenerated]
		private set
		{
			field15485_b = value;
		}
	}

	public Type1450_T Upgrade
	{
		[CompilerGenerated]
		get
		{
			return field15486_C;
		}
		[CompilerGenerated]
		private set
		{
			field15486_C = value;
		}
	}

	public Type1450_T CloseShop
	{
		[CompilerGenerated]
		get
		{
			return field15487_c;
		}
		[CompilerGenerated]
		private set
		{
			field15487_c = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<string> P_0)
	{
		Action<string> action = field15488_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15488_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<string> P_0)
	{
		Action<string> action = field15488_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15488_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<string, Control> P_0)
	{
		Action<string, Control> action = field15489_A;
		Action<string, Control> action2;
		do
		{
			action2 = action;
			Action<string, Control> value = (Action<string, Control>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15489_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<string, Control> P_0)
	{
		Action<string, Control> action = field15489_A;
		Action<string, Control> action2;
		do
		{
			action2 = action;
			Action<string, Control> value = (Action<string, Control>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15489_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		AddThemeConstantOverride("separation", 4);
		Counter = Method15990_A("counter", Type870_c.Method6855_b("Konter"), Type1472_V.Kind.Bell, "K");
		Bench = Method15990_A("bench", Type870_c.Method6855_b("Meja Kerja"), Type1472_V.Kind.Wrench, "M");
		Pos = Method15990_A("pos", "Lapak POS", Type1472_V.Kind.Monitor, "L");
		PcShop = Method15990_A("pcshop", Type870_c.Method6855_b("Toko PC"), Type1472_V.Kind.Box, "P");
		Method15991_A(false);
		Upgrade = Method15990_A("upgrade", Type870_c.Method6855_b("Upgrade"), Type1472_V.Kind.ArrowUp, "U");
		CloseShop = Method15990_A("close", Type870_c.Method6855_b("Tutup Toko"), Type1472_V.Kind.Door, "X");
        (Pos.GetParent() as Control)?.Hide();
        (Upgrade.GetParent() as Control)?.Hide();
	}

	private Type1450_T Method15990_A(string P_0, string P_1, Type1472_V.Kind P_2, string P_3)
	{
		Control control = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore,
			CustomMinimumSize = new Vector2(116f, 141f)
		};
		bool flag = P_2 == Type1472_V.Kind.Door;
		Type1780_S field15503_A = new Type1780_S
		{
			field14080_A = 98f,
			field14083_A = P_1,
			field14084_A = 21,
			field14082_A = ((!flag) ? P_2 : Type1472_V.Kind.None),
			field15504_A = flag
		};
		field15503_A.A(delegate
		{
			field15488_A?.Invoke(P_0);
		});
		field15503_A.MouseEntered += delegate
		{
			field15489_A?.Invoke(P_0, field15503_A);
		};
		field15503_A.MouseExited += delegate
		{
			field15489_A?.Invoke(null, field15503_A);
		};
		control.AddChild(field15503_A, forceReadableName: false, InternalMode.Disabled);
		field15503_A.Position = new Vector2(1f, 0f);
		if (P_3 != null)
		{
			Type2067_T type2067_T = new Type2067_T(P_3, 16);
			control.AddChild(type2067_T, forceReadableName: false, InternalMode.Disabled);
			type2067_T.Position = new Vector2(4f, 0f);
		}
		AddChild(control, forceReadableName: false, InternalMode.Disabled);
		return field15503_A;
	}

	public void Method15991_A(bool P_0)
	{
		if (PcShop?.GetParent() is Control control && control.Visible != P_0)
		{
			control.Visible = P_0;
		}
	}

	public static void Method15992_A(Type1450_T P_0, string P_1, bool P_2, bool P_3)
	{
		if (P_0 != null && (!(P_0.field14090_a == P_1) || P_0.field14089_B != P_2 || P_0.field14088_a != P_3))
		{
			P_0.field14090_a = P_1;
			P_0.field14089_B = P_2;
			P_0.field14088_a = P_3;
			P_0.MouseDefaultCursorShape = (CursorShape)(P_3 ? 0 : 2);
			P_0.Method14244_a();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1776_A.field15491_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1776_A.field15492_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "caption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1776_A.field15493_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1776_A.field15494_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "b", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.String, "badge", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "highlight", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "dimmed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1776_A.field15491_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1776_A.field15492_a && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Type1450_T>(Method15990_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3])));
			return true;
		}
		if (method == Type1776_A.field15493_B && P_1.Count == 1)
		{
			Method15991_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1776_A.field15494_b && P_1.Count == 4)
		{
			Method15992_A(VariantUtils.ConvertTo<Type1450_T>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15995_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1776_A.field15494_b && P_1.Count == 4)
		{
			Method15992_A(VariantUtils.ConvertTo<Type1450_T>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1776_A.field15491_A)
		{
			return true;
		}
		if (method == Type1776_A.field15492_a)
		{
			return true;
		}
		if (method == Type1776_A.field15493_B)
		{
			return true;
		}
		if (method == Type1776_A.field15494_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1777_a.field15495_A)
		{
			Counter = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type1777_a.field15496_a)
		{
			Bench = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type1777_a.field15497_B)
		{
			PcShop = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type1777_a.field15498_b)
		{
			Pos = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type1777_a.field15499_C)
		{
			Upgrade = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type1777_a.field15500_c)
		{
			CloseShop = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type1450_T from;
		if (name == Type1777_a.field15495_A)
		{
			from = Counter;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1777_a.field15496_a)
		{
			from = Bench;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1777_a.field15497_B)
		{
			from = PcShop;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1777_a.field15498_b)
		{
			from = Pos;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1777_a.field15499_C)
		{
			from = Upgrade;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1777_a.field15500_c)
		{
			from = CloseShop;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1777_a.field15495_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1777_a.field15496_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1777_a.field15497_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1777_a.field15498_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1777_a.field15499_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1777_a.field15500_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1777_a.field15495_A, Variant.From<Type1450_T>(Counter));
		P_0.AddProperty(Type1777_a.field15496_a, Variant.From<Type1450_T>(Bench));
		P_0.AddProperty(Type1777_a.field15497_B, Variant.From<Type1450_T>(PcShop));
		P_0.AddProperty(Type1777_a.field15498_b, Variant.From<Type1450_T>(Pos));
		P_0.AddProperty(Type1777_a.field15499_C, Variant.From<Type1450_T>(Upgrade));
		P_0.AddProperty(Type1777_a.field15500_c, Variant.From<Type1450_T>(CloseShop));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1777_a.field15495_A, out var value))
		{
			Counter = value.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type1777_a.field15496_a, out var value2))
		{
			Bench = value2.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type1777_a.field15497_B, out var value3))
		{
			PcShop = value3.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type1777_a.field15498_b, out var value4))
		{
			Pos = value4.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type1777_a.field15499_C, out var value5))
		{
			Upgrade = value5.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type1777_a.field15500_c, out var value6))
		{
			CloseShop = value6.As<Type1450_T>();
		}
	}
}
