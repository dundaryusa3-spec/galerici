using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_f;
using Recovered_k;
using ServisJaya;

namespace Recovered_A;

public class Type268_v : VBoxContainer
{
	public class Type269_A : MethodName
	{
		public static readonly StringName field2160_A = "Cell";

		public static readonly StringName field2161_a = "ShowSchematic";

		public static readonly StringName field2162_B = "Refresh";
	}

	public class Type270_a : PropertyName
	{
		public static readonly StringName field2163_A = "SchematicShown";

		public static readonly StringName field2164_a = "_card";
	}

	public class Type271_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action field2154_A;

	[CompilerGenerated]
	private Action field2155_a;

	private readonly Type262_V field2156_A;

	private readonly Type863_A field2157_A;

	private Type1441_S field2158_A;

	private readonly Dictionary<int, Label> field2159_A = new Dictionary<int, Label>();

	public bool SchematicShown
	{
		get
		{
			if (field2158_A != null)
			{
				return field2158_A.Visible;
			}
			return false;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field2154_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field2154_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field2154_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field2154_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action P_0)
	{
		Action action = field2155_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field2155_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action P_0)
	{
		Action action = field2155_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field2155_a, value, action2);
		}
		while ((object)action != action2);
	}

	public Type268_v()
		: this(null, null)
	{
	}

	public Type268_v(Type262_V P_0, Type863_A P_1)
	{
		field2156_A = P_0;
		field2157_A = P_1;
		base.Name = "FreePanel";
		base.MouseFilter = MouseFilterEnum.Ignore;
		AddThemeConstantOverride("separation", 10);
		base.CustomMinimumSize = new Vector2(452f, 0f);
		if (P_0 == null || P_1 == null)
		{
			return;
		}
		field2158_A = new Type1441_S
		{
			Name = "Skema",
			field14050_A = false,
			field14051_a = false,
			field14054_A = 16,
			field14055_A = Type1419_p.field13936_a,
			MouseFilter = MouseFilterEnum.Ignore,
			Visible = false
		};
		AddChild(field2158_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field2158_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("SKEMA"), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method2012_A(Type870_c.Method6861_a("skema", "normal"), 17, Type1419_p.field13940_c, 78f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method2012_A(Type870_c.Method6861_a("skema", "terukur"), 17, Type1419_p.field13940_c, 92f), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		Type1102_h[] points = P_0.Device.Points;
		int num = Mathf.Clamp(P_0.Device.SupplyRows, 1, points.Length);
		for (int i = 0; i < points.Length; i++)
		{
			Type1102_h type1102_h = points[i];
			if (i == num && num < points.Length)
			{
				Label label2 = Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} memberi catu ke {1} titik di bawah ini:", points[num - 1].Name, points.Length - num), 17, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
				label2.Name = "SkemaFeed";
				vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
			hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
			if (i >= num)
			{
				hBoxContainer2.AddChild(Type1419_p.Method14080_A(12f), forceReadableName: false, InternalMode.Disabled);
			}
			Label label3 = Type1419_p.Method14071_A(type1102_h.Name, 21, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
			label3.CustomMinimumSize = new Vector2(48f, 0f);
			hBoxContainer2.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			Label label4 = Type1419_p.Method14071_A(Type870_c.Method6855_b(type1102_h.Label), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
			label4.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label4.ClipText = true;
			label4.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer2.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Method2012_A(ProbeGame.Method3324_a(type1102_h.Nominal), 21, Type1419_p.field13939_C, 78f), forceReadableName: false, InternalMode.Disabled);
			Label label5 = Method2012_A("-", 21, Type1419_p.field13939_C, 92f, true);
			field2159_A[type1102_h.Index] = label5;
			hBoxContainer2.AddChild(label5, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.MouseFilter = MouseFilterEnum.Ignore;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tes Nyala"), BtnStyle.Cream, 24, delegate
		{
			Type814_X.Method6304_A(field2154_A, delegate(Action action)
			{
				action();
			});
		});
		type1446_h.Name = "FreeTest";
		type1446_h.TooltipText = Type870_c.Method6855_b("Nyalakan radionya sekarang, apa adanya");
		type1446_h.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 24, delegate
		{
			Type814_X.Method6304_A(field2155_a, delegate(Action action)
			{
				action();
			});
		});
		type1446_h2.Name = "FreeFinish";
		type1446_h2.TooltipText = Type870_c.Method6855_b("Tutup servis ini dan buat laporannya (cover harus sudah terpasang)");
		type1446_h2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer3.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		Method2015_A();
	}

	private static Label Method2012_A(string P_0, int P_1, Color P_2, float P_3, bool P_4 = false)
	{
		Label label = Type1419_p.Method14071_A(P_0, P_1, P_2, P_4, HorizontalAlignment.Right);
		label.CustomMinimumSize = new Vector2(P_3, 0f);
		return label;
	}

	public void Method2014_A(bool P_0)
	{
		if (field2158_A != null && field2158_A.Visible != P_0)
		{
			field2158_A.Visible = P_0;
			if (P_0)
			{
				Method2015_A();
			}
		}
	}

	public void Method2015_A()
	{
		List<float> list = field2157_A?.Free?.Readings;
		if (list == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Label> item in field2159_A)
		{
			float num = ((item.Key < list.Count) ? list[item.Key] : (-1f));
			item.Value.Text = ((num <= -1.5f) ? Type870_c.Method6861_a("skema", "goyang") : ((num < 0f) ? "-" : (Type262_V.Method1983_B(num) + " V")));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type269_A.field2160_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "bold", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type269_A.field2161_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type269_A.field2162_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type269_A.field2160_A && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method2012_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4])));
			return true;
		}
		if (method == Type269_A.field2161_a && P_1.Count == 1)
		{
			Method2014_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type269_A.field2162_B && P_1.Count == 0)
		{
			Method2015_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method2018_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type269_A.field2160_A && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method2012_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type269_A.field2160_A)
		{
			return true;
		}
		if (method == Type269_A.field2161_a)
		{
			return true;
		}
		if (method == Type269_A.field2162_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type270_a.field2164_a)
		{
			field2158_A = VariantUtils.ConvertTo<Type1441_S>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type270_a.field2163_A)
		{
			value = VariantUtils.CreateFrom<bool>(SchematicShown);
			return true;
		}
		if (name == Type270_a.field2164_a)
		{
			value = VariantUtils.CreateFrom(in field2158_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type270_a.field2164_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type270_a.field2163_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type270_a.field2164_a, Variant.From(in field2158_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type270_a.field2164_a, out var value))
		{
			field2158_A = value.As<Type1441_S>();
		}
	}

	[CompilerGenerated]
	private void Method2025_a()
	{
		Type814_X.Method6304_A(field2154_A, delegate(Action P_0)
		{
			P_0();
		});
	}

	[CompilerGenerated]
	private void Method2026_B()
	{
		Type814_X.Method6304_A(field2155_a, delegate(Action P_0)
		{
			P_0();
		});
	}
}
