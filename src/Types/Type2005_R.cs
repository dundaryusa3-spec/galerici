using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_r;
using ServisJaya;

namespace Recovered_t;

public class Type2005_R : Type1980_n
{
	public class Type2006_A : Type1981_A
	{
		public static readonly StringName field16950_A = "Fill";
	}

	public class Type2007_a : Type1982_a
	{
		public static readonly StringName field16951_A = "Rack";
	}

	public class Type2008_B : Type1983_B
	{
	}

	public int field16949_A;

	public Type2005_R()
	{
		field13976_A = 1060f;
	}

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Star, Type870_c.Method6855_b("RAK PAJANG"), Type870_c.Method6855_b("Koleksimu. Yang dipajang bisa dinyalakan, atau dijual ke pak loak kapan saja."), Type870_c.Method6859_A("Dipajang {0}/{1}", sim.Shelf.Count, sim.DisplayCap)), forceReadableName: false, InternalMode.Disabled);
		Method17443_C();
		if (sim.CollectorHere)
		{
			field16891_A.AddChild(Type1844_k.Method16317_A(this, sim, base.Inner), forceReadableName: false, InternalMode.Disabled);
		}
		if (sim.BookOpen)
		{
			field16891_A.AddChild(Type1863_L.Method16405_A(this, sim, base.Inner), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1300_R item in sim.CollectorOrders.OrderBy((Type1300_R P_0) => P_0.DueDay))
		{
			Control control = Type1976_Q.Method17418_A(Type1472_V.Kind.Clock, Type1844_k.Method16315_A(sim, item), Type1419_p.field13952_i, base.Inner);
			control.Name = "Order_" + item.Who;
			field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
		if (sim.Shelf.Count == 0)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Rak masih kosong. Barang yang selesai direstorasi berdiri di sini."), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		List<(string, Type1114_k)> list = new List<(string, Type1114_k)>();
		if (sim.KlubMarks)
		{
			if (sim.CollectorHere || sim.CollectorAsks)
			{
				Type1113_K collector = sim.Collector;
				if (collector != null)
				{
					list.Add((collector.Name, sim.CollectorWant));
				}
			}
			foreach (Type1300_R field16955_A in sim.CollectorOrders)
			{
				if (list.All<(string, Type1114_k)>(((string Who, Type1114_k Want) w) => w.Want != field16955_A.Want))
				{
					list.Add((Type1116_l.Method10809_A(field16955_A.Who)?.Name ?? "", field16955_A.Want));
				}
			}
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		List<Type1309_U> list2 = (from P_0 in sim.Shelf
			orderby (P_0.Slot / 3 != field16949_A) ? 1 : 0, P_0.Slot
			select P_0).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			Type1309_U field16956_A = list2[num];
			Type1160_T type1160_T = Type1161_t.Method11169_A(field16956_A.DefId);
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Shelf_" + field16956_A.Slot, field16956_A.On);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1976_Q.Method17414_A(type1160_T, 68f), forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
			vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
			Label node = Type1419_p.Method14071_A(type1160_T?.Name ?? "", 25, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
			hBoxContainer2.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("Rak {0}", field16956_A.Slot / 3 + 1), Type1419_p.field13952_i, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
			if (field16956_A.On)
			{
				hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6861_a("pajang", "MENYALA"), Type1419_p.field13946_f, Type1419_p.field13955_K, 15, Type1472_V.Kind.Bolt), forceReadableName: false, InternalMode.Disabled);
			}
			if (field16956_A.Full)
			{
				hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("HARGA LAMA"), Type1419_p.field13950_h.Darkened(0.12f), Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
			}
			foreach (var item2 in list)
			{
				if (sim.Method11870_A(item2.Item2, field16956_A.DefId, field16956_A.Cond, field16956_A.Fungsi, field16956_A.Asli).field11596_A)
				{
					hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("COCOK: {0}", item2.Item1), Type1419_p.field13946_f, Type1419_p.field13955_K, 15, Type1472_V.Kind.Check), forceReadableName: false, InternalMode.Disabled);
					break;
				}
			}
			vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A(Type1844_k.Method16316_A(field16956_A.Cond, field16956_A.Fungsi, field16956_A.Asli), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.ClipText = true;
			vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1976_Q.Method17422_A(sim, sim.Method11984_C(field16956_A), HorizontalAlignment.Left, 18);
			label2.ClipText = true;
			vBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			Type1446_h node2 = Type1976_Q.Method17419_A(field16956_A.On ? Type870_c.Method6855_b("Matikan") : Type870_c.Method6855_b("Nyalakan"), (!field16956_A.On) ? BtnStyle.Yellow : BtnStyle.Cream, delegate
			{
				Type841_x.Sim?.Method11988_D(field16956_A);
			}, "Toggle_" + field16956_A.Slot);
			hBoxContainer.AddChild(node2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1976_Q.Method17419_A(Type870_c.Method6859_A("Jual {0}", Type1077_y.Method10139_A(sim.Method11856_A(field16956_A))), BtnStyle.Cream, delegate
			{
				Method17542_A(field16956_A);
			}, "Sell_" + field16956_A.Slot, 230f), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		if (list2.Count <= 4)
		{
			field16891_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		ScrollContainer scrollContainer = new ScrollContainer
		{
			CustomMinimumSize = new Vector2(0f, (float)Math.Max(2, 4 - ((sim.CollectorOrders.Count > 0 || sim.CollectorHere) ? 1 : 0) - (sim.BookOpen ? 1 : 0)) * 106f + 24f + 6f),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false,
			Name = "List"
		};
		MarginContainer marginContainer = Type1419_p.Method14079_A(vBoxContainer, 4, 4, 14, 6);
		marginContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		scrollContainer.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(Type1419_p.Method14084_A(scrollContainer), forceReadableName: false, InternalMode.Disabled);
	}

	private void Method17542_A(Type1309_U P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (base.IsClosing || sim == null || !sim.Shelf.Contains(P_0))
		{
			return;
		}
		string field16960_A = Type1161_t.Method11169_A(P_0.DefId)?.Name ?? "";
		long field16961_A = sim.Method11856_A(P_0);
		Type2106_T type2106_T = new Type2106_T(Type870_c.Method6859_A("Jual {0}?", field16960_A), Type1976_Q.Method17423_A(sim, field16961_A, sim.Method11984_C(P_0), P_0.Full), Type870_c.Method6855_b("Jual"), delegate
		{
			Type1218_G sim2 = Type841_x.Sim;
			if (sim2 != null && sim2.Method11987_c(P_0))
			{
				field16894_A = Type870_c.Method6859_A("{0} terjual {1}.", field16960_A, Type1077_y.Method10139_A(field16961_A));
				field16895_B = false;
				Method17440_b();
			}
		}, null, BtnStyle.Yellow, Type1472_V.Kind.Coin);
		type2106_T.field13976_A = 720f;
		type2106_T.Method14110_B();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type2006_A.field16950_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2006_A.field16950_A && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2006_A.field16950_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2007_a.field16951_A)
		{
			field16949_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2007_a.field16951_A)
		{
			value = VariantUtils.CreateFrom(in field16949_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2007_a.field16951_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2007_a.field16951_A, Variant.From(in field16949_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2007_a.field16951_A, out var value))
		{
			field16949_A = value.As<int>();
		}
	}

	[CompilerGenerated]
	private int Method17551_a(Type1309_U P_0)
	{
		return (P_0.Slot / 3 != field16949_A) ? 1 : 0;
	}
}
