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

namespace Recovered_T;

public class Type1866_m : Type1980_n
{
	public class Type1867_A : Type1981_A
	{
		public static readonly StringName field15808_A = "GoTo";

		public static readonly StringName field15809_a = "Fill";
	}

	public class Type1868_a : Type1982_a
	{
		public static readonly StringName field15810_A = "Page";
	}

	public class Type1869_B : Type1983_B
	{
	}

	public int field15806_A;

	private static readonly string[] field15807_A = new string[3]
	{
		Type870_c.Method6860_d("Koleksi"),
		Type870_c.Method6860_d("Set"),
		Type870_c.Method6860_d("Catatan")
	};

	public Type1866_m()
	{
		field13976_A = 1180f;
	}

	public void Method16412_A(int P_0)
	{
		field15806_A = Math.Clamp(P_0, 0, field15807_A.Length - 1);
		Method17440_b();
	}

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		field16891_A.AddChild(Method17442_A(Type1472_V.Kind.List, Type870_c.Method6855_b("BUKU KOLEKSI"), Type870_c.Method6859_A("{0}. Tiap jenis barang yang selesai direstorasi tercatat dengan hasil terbaiknya.", "Klub Antika"), Type870_c.Method6859_A("{0} dari {1} entri  ·  {2} emas", sim.Book.Count, 10, sim.BookGold)), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.Name = "Tabs";
		for (int i = 0; i < field15807_A.Length; i++)
		{
			int field15814_A = i;
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b(field15807_A[i]), (i == field15806_A) ? BtnStyle.Yellow : BtnStyle.Cream, Type976_p.IsMobile ? 24 : 22, delegate
			{
				Method16412_A(field15814_A);
			});
			type1446_h.Name = "Tab_" + i;
			type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
			hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		field16891_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		switch (field15806_A)
		{
		case 1:
			Method16416_a(sim);
			break;
		case 2:
			Method16417_B(sim);
			break;
		default:
			Method16414_A(sim);
			break;
		}
	}

	private void Method16414_A(Type1218_G P_0)
	{
		float num = (base.Inner - 32f) / 5f;
		for (int i = 0; i < 2; i++)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A((i == 0) ? Type870_c.Method6855_b("EDISI BIASA") : Type870_c.Method6855_b("EDISI LANGKA  ·  hanya lewat lelang klub"), 18, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
			for (int j = 0; j < Type1122_N.field11645_A.Length; j++)
			{
				hBoxContainer.AddChild(Method16415_A(P_0, i * Type1122_N.field11645_A.Length + j, num), forceReadableName: false, InternalMode.Disabled);
			}
			field16891_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		if (P_0.BookHints > 0 || P_0.Method11893_e(2))
		{
			Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Perunggu: selesai direstorasi.  {0}.", Type1863_L.Method16403_A(P_0, 2)) + (P_0.Method11893_e(3) ? ("  " + Type1863_L.Method16403_A(P_0, 3) + ".") : ""), 18, Type1419_p.field13940_c);
			label.Name = "Rule";
			label.CustomMinimumSize = new Vector2(base.Inner, 0f);
			field16891_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private Control Method16415_A(Type1218_G P_0, int P_1, float P_2)
	{
		string text = Type1122_N.Method10863_A(P_1);
		bool flag = Type1122_N.Method10860_a(text);
		Type1160_T type1160_T = Type1161_t.Method11169_A(Type1122_N.Method10861_B(text));
		Type1120_M type1120_M = P_0.Method11885_N(text);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 8,
			field17399_a = 8,
			field17400_B = 10,
			field17401_b = 4,
			Name = "Line_" + P_1,
			field17396_A = ((type1120_M != null && type1120_M.Medal >= 3) ? new Color("#F6EDC8") : ((type1120_M != null) ? Type1419_p.field13936_a : new Color("#E9E1CC"))),
			CustomMinimumSize = new Vector2(P_2, flag ? 150 : 232)
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.Begin;
		type2088_v.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (flag && type1120_M == null)
		{
			Label node = Type1419_p.Method14071_A("???", 40, new Color(Type1419_p.field13939_C, 0.3f), false, HorizontalAlignment.Center, true);
			vBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1419_p.Method14071_A(type1160_T?.Name ?? "", 18, Type1419_p.field13941_D, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14073_A(Type870_c.Method6855_b("Lelang belum dibuka"), 16, Type1419_p.field13941_D);
			label.HorizontalAlignment = HorizontalAlignment.Center;
			label.CustomMinimumSize = new Vector2(P_2 - 20f, 0f);
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			return type2088_v;
		}
		Control control = Type1976_Q.Method17414_A(type1160_T, 72f);
		control.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		if (type1120_M == null)
		{
			control.Modulate = new Color(1f, 1f, 1f, 0.3f);
		}
		vBoxContainer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(type1160_T?.Name ?? "", 20, (type1120_M != null) ? Type1419_p.field13939_C : Type1419_p.field13941_D, false, HorizontalAlignment.Center, true);
		label2.ClipText = true;
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		if (type1120_M == null)
		{
			Label label3 = Type1419_p.Method14073_A(Type870_c.Method6855_b("Belum pernah direstorasi"), 16, Type1419_p.field13941_D);
			label3.HorizontalAlignment = HorizontalAlignment.Center;
			label3.CustomMinimumSize = new Vector2(P_2 - 20f, 0f);
			vBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			return type2088_v;
		}
		Control control2 = Type1863_L.Method16402_A(type1120_M.Medal, 15);
		control2.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		control2.Name = "Medal";
		vBoxContainer.AddChild(control2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Keaslian {0}  ·  Fungsi {1}", type1120_M.Asli, type1120_M.Fungsi), 16, Type1419_p.field13940_c, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		string text2 = Type1863_L.Method16404_A(P_0, type1120_M);
		if (text2 != null)
		{
			Label label4 = Type1419_p.Method14073_A(text2, 15, Type1419_p.field13941_D);
			label4.Name = "Next";
			label4.HorizontalAlignment = HorizontalAlignment.Center;
			label4.CustomMinimumSize = new Vector2(P_2 - 20f, 0f);
			vBoxContainer.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		}
		return type2088_v;
	}

	private void Method16416_a(Type1218_G P_0)
	{
		Type1121_m[] field11652_A = Type1122_N.field11652_A;
		foreach (Type1121_m type1121_m in field11652_A)
		{
			(int Have, int Need) tuple = Type1122_N.Method10867_A(type1121_m, P_0.Book);
			int item = tuple.Have;
			int item2 = tuple.Need;
			bool flag = item >= item2;
			bool flag2 = !flag && (type1121_m.Rare > 0 || type1121_m.Total > 0);
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Set_" + type1121_m.Id, flag);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = (flag ? Type1472_V.Kind.Check : Type1472_V.Kind.Star),
				field17310_A = 44f
			}, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(1);
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Set {0}", Type870_c.Method6855_b(type1121_m.Name)), 23, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(flag ? Type870_c.Method6855_b("LENGKAP") : (item + "/" + item2), flag ? Type1419_p.field13946_f : Type1419_p.field13952_i, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
			if (flag2)
			{
				hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("Menunggu lelang"), new Color("#8A7557"), Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A((type1121_m.Keys != null) ? string.Join("  ·  ", type1121_m.Keys.Select((string text) => Type1161_t.Method11169_A(text)?.Name ?? text)) : ((type1121_m.Rare > 0) ? Type870_c.Method6859_A("{0} edisi langka apa saja", type1121_m.Rare) : Type870_c.Method6855_b("Kesepuluh entri buku")), 18, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.ClipText = true;
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14073_A(Type870_c.Method6859_A("Hadiah: {0}", Type870_c.Method6855_b(type1121_m.Reward)) + ((type1121_m.Effect != null) ? ("  " + Type870_c.Method6859_A("Di hobi: {0}", Type870_c.Method6855_b(type1121_m.Effect))) : ""), 18, Type1419_p.field13939_C);
			label2.CustomMinimumSize = new Vector2(base.Inner - 110f, 0f);
			vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void Method16417_B(Type1218_G P_0)
	{
		field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KEPERCAYAAN"), 18, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		float x = (base.Inner - 16f) / 3f;
		Type1113_K[] field11614_A = Type1116_l.field11614_A;
		foreach (Type1113_K type1113_K in field11614_A)
		{
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Who_" + type1113_K.Id);
			type2088_v.CustomMinimumSize = new Vector2(x, 0f);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
			type2088_v.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1419_p.Method14071_A(type1113_K.Name, 22, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(type1113_K.Role), 17, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.ClipText = true;
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1844_k.Method16314_A(P_0.Method11849_l(type1113_K.Id), 22f), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		field16891_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("PESANAN"), 18, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		if (P_0.CollectorOrders.Count == 0)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Tidak ada pesanan yang berjalan."), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1300_R item4 in P_0.CollectorOrders.OrderBy((Type1300_R type1300_R) => type1300_R.DueDay))
		{
			Control control = Type1976_Q.Method17418_A(Type1472_V.Kind.Clock, Type1844_k.Method16315_A(P_0, item4), Type1419_p.field13952_i, base.Inner);
			control.Name = "Order_" + item4.Who;
			field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
		if (P_0.KlubWords)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KATA PARA KOLEKTOR"), 18, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			GridContainer gridContainer = new GridContainer
			{
				Columns = 2,
				Name = "Words"
			};
			gridContainer.AddThemeConstantOverride("h_separation", 8);
			gridContainer.AddThemeConstantOverride("v_separation", 6);
			(string, string, string)[] field11615_A = Type1116_l.field11615_A;
			for (int i = 0; i < field11615_A.Length; i++)
			{
				(string, string, string) tuple = field11615_A[i];
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				string item3 = tuple.Item3;
				bool flag = P_0.Method11901_o(item);
				Type2088_v type2088_v2 = Type1976_Q.Method17416_A("Word_" + item, flag);
				type2088_v2.CustomMinimumSize = new Vector2((base.Inner - 8f) / 2f, 0f);
				VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
				type2088_v2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
				Label label2 = Type1419_p.Method14071_A("\"" + Type870_c.Method6855_b(item2) + "\"", 19, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
				label2.ClipText = true;
				vBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b(item3) : "???", 18, flag ? Type1419_p.field13946_f : Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				gridContainer.AddChild(type2088_v2, forceReadableName: false, InternalMode.Disabled);
			}
			field16891_A.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1867_A.field15808_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1867_A.field15809_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1867_A.field15808_A && P_1.Count == 1)
		{
			Method16412_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1867_A.field15809_a && P_1.Count == 0)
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
		if (method == Type1867_A.field15808_A)
		{
			return true;
		}
		if (method == Type1867_A.field15809_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1868_a.field15810_A)
		{
			field15806_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1868_a.field15810_A)
		{
			value = VariantUtils.CreateFrom(in field15806_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1868_a.field15810_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1868_a.field15810_A, Variant.From(in field15806_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1868_a.field15810_A, out var value))
		{
			field15806_A = value.As<int>();
		}
	}
}
