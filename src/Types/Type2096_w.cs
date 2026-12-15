using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_D;

public class Type2096_w : HBoxContainer
{
	public class Type2097_A : MethodName
	{
		public static readonly StringName field17469_A = "AddTab";

		public static readonly StringName field17470_a = "SetTitle";

		public static readonly StringName field17471_B = "Select";
	}

	public class Type2098_a : PropertyName
	{
		public static readonly StringName field17472_A = "Selected";
	}

	public class Type2099_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action<int> field17465_A;

	[CompilerGenerated]
	private int field17466_A;

	private readonly List<Type1446_h> field17467_A = new List<Type1446_h>();

	private readonly List<string> field17468_A = new List<string>();

	public int Selected
	{
		[CompilerGenerated]
		get
		{
			return field17466_A;
		}
		[CompilerGenerated]
		private set
		{
			field17466_A = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<int> P_0)
	{
		Action<int> action = field17465_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field17465_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<int> P_0)
	{
		Action<int> action = field17465_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field17465_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Type2096_w()
	{
		AddThemeConstantOverride("separation", 10);
	}

	public void Method18083_A(string P_0)
	{
		int field17474_A = field17467_A.Count;
		Type1446_h type1446_h = Type1419_p.Method14075_A(P_0, (field17474_A == Selected) ? BtnStyle.Yellow : BtnStyle.Cream, 26);
		type1446_h.field14069_A = "ui_tab";
		type1446_h.Pressed += delegate
		{
			Method18085_A(field17474_A);
		};
		field17467_A.Add(type1446_h);
		field17468_A.Add(P_0);
		AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method18084_A(int P_0, string P_1)
	{
		if (P_0 >= 0 && P_0 < field17467_A.Count)
		{
			field17468_A[P_0] = P_1;
			field17467_A[P_0].Text = P_1;
		}
	}

	public void Method18085_A(int P_0, bool P_1 = true)
	{
		if (P_0 >= 0 && P_0 < field17467_A.Count)
		{
			bool flag = P_0 != Selected;
			Selected = P_0;
			for (int i = 0; i < field17467_A.Count; i++)
			{
				field17467_A[i].Style = ((i == P_0) ? BtnStyle.Yellow : BtnStyle.Cream);
			}
			if (flag && P_1)
			{
				field17465_A?.Invoke(P_0);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2097_A.field17469_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2097_A.field17470_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "idx", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2097_A.field17471_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "idx", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "notify", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2097_A.field17469_A && P_1.Count == 1)
		{
			Method18083_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2097_A.field17470_a && P_1.Count == 2)
		{
			Method18084_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2097_A.field17471_B && P_1.Count == 2)
		{
			Method18085_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2097_A.field17469_A)
		{
			return true;
		}
		if (method == Type2097_A.field17470_a)
		{
			return true;
		}
		if (method == Type2097_A.field17471_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2098_a.field17472_A)
		{
			Selected = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2098_a.field17472_A)
		{
			value = VariantUtils.CreateFrom<int>(Selected);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2098_a.field17472_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2098_a.field17472_A, Variant.From<int>(Selected));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2098_a.field17472_A, out var value))
		{
			Selected = value.As<int>();
		}
	}
}
