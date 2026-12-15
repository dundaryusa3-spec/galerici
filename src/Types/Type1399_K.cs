using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_Q;

public class Type1399_K : Type2110_U
{
	public class Type1400_A : Type2111_A
	{
		public static readonly StringName field13844_A = "Build";

		public static readonly StringName field13845_a = "Note";

		public static readonly StringName field13846_B = "_UnhandledKeyInput";
	}

	public class Type1401_a : Type2112_a
	{
	}

	public class Type1402_B : Type2113_B
	{
	}

	public Type1399_K()
	{
		field13976_A = 1280f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		Type867_b state = Type841_x.State;
		Type1269_h type1269_h = state?.Conflict;
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.List,
			field17310_A = 66f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("BUKU USAHA"), 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Yang menekan tokomu, dan seberapa dekat tenggatnya."), 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (sim == null || type1269_h == null || !sim.ConflictOn)
		{
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada catatan."), 26, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(22);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		float num = (field13976_A - 68f - 22f) * 0.5f;
		(PanelContainer, VBoxContainer) tuple = Method13948_A(Type870_c.Method6855_b("CICILAN KOPERASI"), Type1472_V.Kind.Coin, num);
		hBoxContainer2.AddChild(tuple.Item1, forceReadableName: false, InternalMode.Disabled);
		int num2 = Type1267_g.field12485_A.Length;
		for (int i = 0; i < num2; i++)
		{
			bool flag = i < type1269_h.DebtStep;
			bool flag2 = i == type1269_h.DebtStep && !type1269_h.DebtCleared;
			long num3 = (flag2 ? type1269_h.DebtDueAmount : (Type841_x.Sim?.Method12364_H(i) ?? Type1267_g.field12485_A[i]));
			int num4 = (flag2 ? type1269_h.DebtDueDay : (type1269_h.DebtBaseDay + 7 * (i + 1) - 1));
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Cicilan {0}", i + 1), 24, flag ? Type1419_p.field13941_D : Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("hari ke-{0}", num4), 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(new Type2054_r
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
				CustomMinimumSize = new Vector2(20f, 24f)
			}, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(num3), 24, flag ? Type1419_p.field13941_D : Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			int num5 = num4 - state.Day;
			PanelContainer panelContainer = (flag ? Type2049_R.Method17855_A(Type870_c.Method6855_b("LUNAS"), Type1419_p.field13946_f, Type1419_p.field13955_K, 16) : ((flag2 && type1269_h.DebtOverdue) ? Type2049_R.Method17855_A(Type870_c.Method6855_b("MENUNGGAK"), Type1419_p.field13947_G, Type1419_p.field13955_K, 16) : (flag2 ? Type2049_R.Method17855_A((num5 <= 0) ? Type870_c.Method6855_b("HARI INI") : ((num5 == 1) ? Type870_c.Method6855_b("1 HARI LAGI") : Type870_c.Method6859_A("{0} HARI LAGI", num5)), (num5 <= 1) ? Type1419_p.field13950_h : Type1419_p.field13951_I, Type1419_p.field13955_K, 16) : Type2049_R.Method17855_A(Type870_c.Method6855_b("NANTI"), new Color(0f, 0f, 0f, 0.18f), Type1419_p.field13940_c, 16))));
			panelContainer.CustomMinimumSize = new Vector2(138f, 0f);
			hBoxContainer3.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			tuple.Item2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		}
		tuple.Item2.AddChild(Type2049_R.Method17872_A(10f, new Color(Type1419_p.field13939_C, 0.2f)), forceReadableName: false, InternalMode.Disabled);
		if (type1269_h.DebtCleared)
		{
			tuple.Item2.AddChild(Method13949_A(Type870_c.Method6859_A("Utang lunas. Sebagai anggota teladan, harga part di Lapak POS turun {0}%.", Mathf.RoundToInt(10.000002f)), num, Type1419_p.field13946_f), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			tuple.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Sisa utang"), Type1077_y.Method10139_A(sim.DebtLeft), 26, Type1419_p.field13939_C, false, true), forceReadableName: false, InternalMode.Disabled);
			if (sim.DebtDueToday)
			{
				tuple.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Biaya harian (dipotong dulu)"), Type1077_y.Method10139_A(sim.FixedCostToday), 24, null, true), forceReadableName: false, InternalMode.Disabled);
				tuple.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Kas yang dibutuhkan saat tutup"), Type1077_y.Method10139_A(sim.DebtCashNeeded), 24, Type1419_p.field13939_C, false, true), forceReadableName: false, InternalMode.Disabled);
				tuple.Item2.AddChild((sim.DebtShortToday > 0) ? Type2049_R.Method17857_A(Type870_c.Method6855_b("Kas masih kurang"), Type1077_y.Method10139_A(sim.DebtShortToday), 24, Type1419_p.field13948_g, false, true) : Type2049_R.Method17857_A(Type870_c.Method6855_b("Kas sekarang"), Type870_c.Method6859_A("{0} · cukup", Type1077_y.Method10139_A(state.Money)), 24, Type1419_p.field13946_f, false, true), forceReadableName: false, InternalMode.Disabled);
			}
			tuple.Item2.AddChild(Method13949_A(type1269_h.DebtOverdue ? Type870_c.Method6859_A("Cicilan ini sudah kena denda. Saat toko tutup di hari ke-{0}, sewa, listrik, dan gaji dipotong dulu. Kalau sisa kas masih kurang, toko disita.", type1269_h.DebtDueDay) : Type870_c.Method6859_A("Dipotong sendiri dari kas saat toko tutup di hari jatuh tempo, setelah sewa, listrik, dan gaji. Sisa kas kurang: denda {0}% dan tenggang {1} hari. Gagal lagi, toko disita.", Mathf.RoundToInt(15.000001f), 3), num, type1269_h.DebtOverdue ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(14);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		(PanelContainer, VBoxContainer) tuple2 = Method13948_A(Type870_c.Method6855_b("TOKO SAINGAN"), Type1472_V.Kind.Home, num);
		vBoxContainer2.AddChild(tuple2.Item1, forceReadableName: false, InternalMode.Disabled);
		string text = Type870_c.Method6855_b(Type1270_I.field12618_B);
		if (!sim.RivalOpen)
		{
			tuple2.Item2.AddChild(Method13949_A(type1269_h.Seen.Contains("rival_banner") ? Type870_c.Method6859_A("{0} buka di hari ke-{1}.", text, type1269_h.RivalOpenDay) : Type870_c.Method6855_b("Belum ada saingan di jalan ini."), num, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			tuple2.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6859_A("Bintang {0}", text), Type2049_R.Method17868_a(sim.RivalStars), 24, null, true), forceReadableName: false, InternalMode.Disabled);
			tuple2.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Bintang tokomu"), Type2049_R.Method17868_a(state.Stars), 24, (state.Stars >= sim.RivalStars) ? Type1419_p.field13946_f : Type1419_p.field13948_g, true), forceReadableName: false, InternalMode.Disabled);
			tuple2.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Pelanggan yang direbut"), Type870_c.Method6859_A("± {0}", Type1077_y.Method10146_B(sim.RivalSteal)), 24, null, true), forceReadableName: false, InternalMode.Disabled);
			tuple2.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Perbandingan mingguan"), Type870_c.Method6859_A("menang {0} · kalah {1}", type1269_h.WeekWins, type1269_h.WeekLosses), 24, null, true), forceReadableName: false, InternalMode.Disabled);
			if (sim.RivalPromoActive)
			{
				tuple2.Item2.AddChild(Method13949_A(sim.MyDiscountActive ? Type870_c.Method6859_A("Sedang banting harga. Kamu ikut: semua hargamu turun {0}%.", Mathf.RoundToInt(19.999998f)) : (sim.BannerActive ? Type870_c.Method6855_b("Sedang banting harga. Spanduk tandinganmu menahan pelanggan.") : Type870_c.Method6855_b("Sedang banting harga: pelanggan lebih banyak pindah, harga Wajar / Mahal lebih sering ditolak.")), num, Type1419_p.field13948_g), forceReadableName: false, InternalMode.Disabled);
			}
		}
		(PanelContainer, VBoxContainer) tuple3 = Method13948_A(Type870_c.Method6855_b("KABAR HARI INI"), Type1472_V.Kind.Bell, num);
		vBoxContainer2.AddChild(tuple3.Item1, forceReadableName: false, InternalMode.Disabled);
		List<string> list = sim.Method11737_I();
		if (list.Count == 0)
		{
			tuple3.Item2.AddChild(Method13949_A(Type870_c.Method6855_b("Hari yang tenang."), num, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (string item in list)
		{
			tuple3.Item2.AddChild(Method13949_A(item, num, Type1419_p.field13939_C), forceReadableName: false, InternalMode.Disabled);
		}
		(PanelContainer, VBoxContainer) tuple4 = Method13948_A(Type870_c.Method6855_b("GARANSI & PART"), Type1472_V.Kind.Wrench, num);
		vBoxContainer2.AddChild(tuple4.Item1, forceReadableName: false, InternalMode.Disabled);
		tuple4.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Klaim dikerjakan ulang"), type1269_h.ClaimsHonored.ToString(), 24, null, true), forceReadableName: false, InternalMode.Disabled);
		tuple4.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Klaim ditolak"), type1269_h.ClaimsRefused.ToString(), 24, null, true), forceReadableName: false, InternalMode.Disabled);
		tuple4.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Klaim akal-akalan ketahuan"), type1269_h.ScamsCaught.ToString(), 24, null, true), forceReadableName: false, InternalMode.Disabled);
		int num6 = 0;
		foreach (KeyValuePair<string, int> item2 in type1269_h.KwStock)
		{
			num6 += sim.Method11683_f(item2.Key);
		}
		tuple4.Item2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Part KW di laci"), num6.ToString(), 24, (num6 > 0) ? Type1419_p.field13950_h.Darkened(0.2f) : Type1419_p.field13939_C, true), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(12);
		hBoxContainer4.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Yellow, 28, base.Method14116_C);
		type1446_h.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer4.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
	}

	private static (PanelContainer panel, VBoxContainer body) Method13948_A(string P_0, Type1472_V.Kind P_1, float P_2)
	{
		PanelContainer obj = new PanelContainer
		{
			CustomMinimumSize = new Vector2(P_2, 0f),
			SizeFlagsVertical = SizeFlags.ShrinkBegin
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.05f), 12);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 18f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 12f;
		styleBoxFlat.ContentMarginBottom = 14f;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(7);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_1,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17864_A(P_0), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		obj.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return (panel: obj, body: vBoxContainer);
	}

	private static Label Method13949_A(string P_0, float P_1, Color P_2)
	{
		Label label = Type1419_p.Method14073_A(P_0, 22, P_2);
		label.CustomMinimumSize = new Vector2(P_1 - 40f, 0f);
		return label;
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && inputEventKey.Keycode == Key.B && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1400_A.field13844_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1400_A.field13845_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1400_A.field13846_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1400_A.field13844_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1400_A.field13845_a && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method13949_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		if (method == Type1400_A.field13846_B && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method13953_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1400_A.field13845_a && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method13949_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1400_A.field13844_A)
		{
			return true;
		}
		if (method == Type1400_A.field13845_a)
		{
			return true;
		}
		if (method == Type1400_A.field13846_B)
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
