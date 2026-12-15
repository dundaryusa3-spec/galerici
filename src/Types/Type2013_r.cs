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

public class Type2013_r : Type1980_n
{
	public class Type2014_A : Type1981_A
	{
		public static readonly StringName field16962_A = "PartIcon";

		public static readonly StringName field16963_a = "Fill";

		public static readonly StringName field16964_B = "Order";
	}

	public class Type2015_a : Type1982_a
	{
	}

	public class Type2016_B : Type1983_B
	{
	}

	public Type2013_r()
	{
		field13976_A = 900f;
	}

	private static string Method17569_A(string P_0)
	{
		string text = Type1161_t.field11856_A.FirstOrDefault((Type1159_s type1159_s) => type1159_s.Kind == P_0)?.Part;
		if (text == null)
		{
			return null;
		}
		return Type1082_a.Method10182_A(text);
	}

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		Type867_b state = Type841_x.State;
		if (sim == null || state?.Loft == null)
		{
			return;
		}
		field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Box, Type870_c.Method6855_b("PART LAWAS"), Type870_c.Method6859_A("Dengan part lawas Keaslian tetap. Part baru memotongnya {0}.", 15), Type870_c.Method6859_A("Tersimpan {0}/{1}", sim.OldPartCount, sim.OldPartCap)), forceReadableName: false, InternalMode.Disabled);
		Method17443_C();
		bool oldPartsByCourier = sim.OldPartsByCourier;
		string[] field11859_B = Type1161_t.field11859_B;
		foreach (string field16969_A in field11859_B)
		{
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Kind_" + field16969_A);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			string text = Method17569_A(field16969_A);
			if (Type2049_R.Method17842_A(text))
			{
				hBoxContainer.AddChild(Type1419_p.Method14076_A(text, 52f), forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				hBoxContainer.AddChild(new Type2063_s
				{
					field17311_A = Type1472_V.Kind.Box,
					field17310_A = 46f
				}, forceReadableName: false, InternalMode.Disabled);
			}
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1161_t.Method11171_B(field16969_A)), 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			int num = state.Loft.Orders.Count((Type1310_u P_0) => P_0.Kind == field16969_A);
			vBoxContainer.AddChild(Type1419_p.Method14071_A((num > 0) ? Type870_c.Method6859_A("Stok {0}  ·  {1} di jalan", sim.Method11953_R(field16969_A), num) : Type870_c.Method6859_A("Stok {0}", sim.Method11953_R(field16969_A)), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			if (oldPartsByCourier)
			{
				string text2;
				bool flag = sim.Method11967_b(field16969_A, out text2);
				VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
				vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(sim.Method11959_r(field16969_A)), 24, (flag || state.Money >= sim.Method11959_r(field16969_A)) ? Type1419_p.field13939_C : Type1419_p.field13948_g, false, HorizontalAlignment.Right, true), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6859_A("datang {0} hari lagi", sim.OldPartDays) : text2, 18, flag ? Type1419_p.field13940_c : Type1419_p.field13948_g, true, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
				Type1446_h type1446_h = Type1976_Q.Method17419_A(Type870_c.Method6855_b("Pesan"), BtnStyle.Yellow, delegate
				{
					Method17571_a(field16969_A);
				}, "Order_" + field16969_A, 130f);
				type1446_h.field14069_A = "";
				type1446_h.Disabled = !flag;
				hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
			field16891_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		if (state.Loft.Orders.Count > 0)
		{
			string text3 = string.Join(",  ", from P_0 in state.Loft.Orders
				orderby P_0.Day
				select Type870_c.Method6859_A("{0} (hari ke-{1})", Type870_c.Method6855_b(Type1161_t.Method11171_B(P_0.Kind)), P_0.Day));
			Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Pesanan di jalan: {0}", text3), 21, Type1419_p.field13939_C, true);
			label.CustomMinimumSize = new Vector2(base.Inner, 0f);
			label.Name = "Orders";
			field16891_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
		string text4 = (oldPartsByCourier ? Type870_c.Method6855_b("Part lawas juga keluar dari rongsokan yang dibongkar di rak rongsokan.") : Type870_c.Method6855_b("Tidak ada yang menjual part lawas. Ambil dari rongsokan lain."));
		Control control = Type1976_Q.Method17418_A(Type1472_V.Kind.Info, text4, Type1419_p.field13952_i, base.Inner);
		control.Name = "Source";
		field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method17571_a(string P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (!base.IsClosing && sim != null)
		{
			if (sim.Method11969_S(P_0))
			{
				Type841_x.Audio?.Method561_A("purchase", -6f);
				field16894_A = Type870_c.Method6859_A("{0} dipesan. Datang pagi hari ke-{1}.", Type870_c.Method6855_b(Type1161_t.Method11171_B(P_0)), sim.State.Day + Math.Max(1, sim.OldPartDays));
				field16895_B = false;
			}
			else
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
			}
			Method17440_b();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2014_A.field16962_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "kind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2014_A.field16963_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2014_A.field16964_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "kind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2014_A.field16962_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17569_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2014_A.field16963_a && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2014_A.field16964_B && P_1.Count == 1)
		{
			Method17571_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17574_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2014_A.field16962_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17569_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2014_A.field16962_A)
		{
			return true;
		}
		if (method == Type2014_A.field16963_a)
		{
			return true;
		}
		if (method == Type2014_A.field16964_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}
}
