using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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
using Recovered_m;
using ServisJaya;

namespace Recovered_R;

[ScriptPath("res://src/UI/Shop/DaySummaryPanel.cs")]
public class DaySummaryPanel : Type2110_U
{
	public class Type1700_A : Type2111_A
	{
		public static readonly StringName field15185_A = "_Ready";

		public static readonly StringName field15186_a = "Build";

		public static readonly StringName field15187_B = "SponsorRow";

		public static readonly StringName field15188_b = "SupporterRow";

		public static readonly StringName field15189_C = "SponsorButtonSync";

		public static readonly StringName field15190_c = "_Process";

		public static readonly StringName field15191_D = "WatchSponsor";

		public static readonly StringName field15192_d = "SponsorPaid";

		public static readonly StringName field15193_E = "OnClosed";

		public static readonly StringName field15194_e = "_ExitTree";

		public static readonly StringName field15195_F = "Side";

		public static readonly StringName field15196_f = "ConflictRow";

		public static readonly StringName field15197_G = "SoftPanel";

		public static readonly StringName field15198_g = "StatTile";

		public static readonly StringName field15199_H = "PlayReveal";

		public static readonly StringName field15200_h = "OpenCashBook";

		public static readonly StringName field15201_I = "NextDay";

		public static readonly StringName field15202_i = "_UnhandledKeyInput";
	}

	public class Type1701_a : Type2112_a
	{
		public static readonly StringName field15203_A = "SponsorPending";

		public static readonly StringName field15204_a = "_stampHost";

		public static readonly StringName field15205_B = "_netRow";

		public static readonly StringName field15206_b = "_netValue";

		public static readonly StringName field15207_C = "_xpBar";

		public static readonly StringName field15208_c = "_avgStars";

		public static readonly StringName field15209_D = "_leaving";

		public static readonly StringName field15210_d = "_sponsorRow";

		public static readonly StringName field15211_E = "_sponsorLine";

		public static readonly StringName field15212_e = "_cashWarn";

		public static readonly StringName field15213_F = "_sponsorHead";

		public static readonly StringName field15214_f = "_sponsorSub";

		public static readonly StringName field15215_G = "_sponsorValue";

		public static readonly StringName field15216_g = "_cashValue";

		public static readonly StringName field15217_H = "_sponsorWatch";

		public static readonly StringName field15218_h = "_sponsorBusy";

		public static readonly StringName field15219_I = "_sponsorShown";

		public static readonly StringName field15220_i = "_sponsorLive";

		public static readonly StringName field15221_J = "_sponsorPaid";

		public static readonly StringName field15222_j = "_sponsorFade";
	}

	public class Type1702_B : Type2113_B
	{
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1704_C
	{
		public VBoxContainer field15224_A;

		public DaySummaryPanel field15225_A;
	}

	private readonly Type866_B field15163_A;

	private Control field15164_A;

	private Control field15165_a;

	private Label field15166_A;

	private readonly List<Control> field15167_A = new List<Control>();

	private readonly List<Control> field15168_a = new List<Control>();

	private Type2071_t field15169_A;

	private Type1464_u field15170_A;

	private bool field15171_A;

	private Control field15172_B;

	private Control field15173_b;

	private Control field15174_C;

	private Label field15175_a;

	private Label field15176_B;

	private Label field15177_b;

	private Label field15178_C;

	private Type1446_h field15179_A;

	private bool field15180_a;

	private bool field15181_B;

	private bool field15182_b;

	private bool field15183_C;

	private Tween field15184_A;

	private bool SponsorPending
	{
		get
		{
			if (!field15180_a)
			{
				return Type767_S.Showing;
			}
			return true;
		}
	}

	public DaySummaryPanel(Type866_B P_0)
	{
		field15163_A = P_0 ?? new Type866_B();
		field13976_A = 1240f;
		field13974_a = false;
		field13975_B = false;
		field13973_A = false;
		field13979_A = "paper_rustle";
	}

	public override void _Ready()
	{
		base._Ready();
		Method15610_C();
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1704_C type1704_C = default(Type1704_C);
		type1704_C.field15225_A = this;
		Type867_b state = Type841_x.State;
		bool flag = Type841_x.Sim != null && state != null && field15163_A == state.Today && Type841_x.Sim.CanOfferSponsor;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(34);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1707_E type1707_E = new Type1707_E
		{
			CustomMinimumSize = new Vector2(560f, 0f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer.AddChild(type1707_E, forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A = Type1419_p.Method14078_a(7);
		type1707_E.AddChild(type1704_C.field15224_A, forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A.AddChild(Type1419_p.Method14071_A("Sosy's Workbench".ToUpperInvariant(), 36, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Bengkel Elektronik  ·  Terima servis segala merek"), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A.AddChild(Type2049_R.Method17872_A(14f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("LAPORAN HARI {0}", field15163_A.Day), 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11551_A(field15163_A.Day)), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A.AddChild(Type2049_R.Method17872_A(14f), forceReadableName: false, InternalMode.Disabled);
		Method15624_A(Type870_c.Method6855_b("Pendapatan servis"), field15163_A.Income, true, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Tip pelanggan"), field15163_A.Tips, false, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Penjualan paket data"), field15163_A.DataSales, false, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Belanja part"), -field15163_A.PartsCost, true, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Isi saldo paket data"), -field15163_A.DataCost, false, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Upgrade & alat"), -field15163_A.UpgradeCost, false, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Sewa ruko"), -field15163_A.Rent, true, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Listrik"), -field15163_A.Power, true, ref type1704_C);
		long num = 0L;
		if (state != null)
		{
			foreach (string upgrade in state.Upgrades)
			{
				Type1095_e type1095_e = Type1082_a.Method10208_c(upgrade);
				if (type1095_e == null || type1095_e.Category != UpgradeCategory.Staf)
				{
					continue;
				}
				if (upgrade == "staff_kasir")
				{
					Type1293_o kasir = field15163_A.Kasir;
					if (kasir != null && kasir.Home)
					{
						continue;
					}
				}
				long num2 = num;
				Type1198_z type1198_z = Type1202_b.Method11532_a(upgrade);
				num = num2 + ((type1198_z != null && Type841_x.Sim != null) ? Type841_x.Sim.Method12326_D(type1198_z) : type1095_e.DailyCost);
			}
		}
		num -= field15163_A.Unpaid;
		num = Math.Clamp(num, 0L, Math.Max(0L, field15163_A.Salaries));
		Method15624_A((field15163_A.Unpaid > 0) ? Type870_c.Method6855_b("Gaji staf (1 orang cuti)") : Type870_c.Method6855_b("Gaji staf"), -num, false, ref type1704_C);
		Method15624_A(Type870_c.Method6859_A("Upah lembur ({0} jam)", field15163_A.OvertimeHours), -field15163_A.Overtime, false, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Biaya perawatan"), -(field15163_A.Salaries - num), false, ref type1704_C);
		Method15624_A(Type870_c.Method6855_b("Biaya tak terduga"), -field15163_A.EventCost, false, ref type1704_C);
		type1704_C.field15224_A.AddChild(Type2049_R.Method17872_A(14f), forceReadableName: false, InternalMode.Disabled);
		bool flag2 = field15163_A.Net >= 0;
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(flag2 ? Type870_c.Method6855_b("LABA BERSIH") : Type870_c.Method6855_b("RUGI BERSIH"), 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		field15166_A = Type1419_p.Method14071_A(Type1077_y.Method10139_A(0L), 40, flag2 ? Type1419_p.field13946_f : Type1419_p.field13948_g, false, HorizontalAlignment.Left, true);
		hBoxContainer3.AddChild(field15166_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.Modulate = new Color(1f, 1f, 1f, 0f);
		field15165_a = hBoxContainer3;
		type1704_C.field15224_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		field15164_A = Type1419_p.Method14080_A(0f, 108f);
		type1704_C.field15224_A.AddChild(field15164_A, forceReadableName: false, InternalMode.Disabled);
		if (field15163_A.Installment > 0)
		{
			HBoxContainer hBoxContainer4 = Type2049_R.Method17857_A(Type870_c.Method6855_b("Cicilan koperasi, dari kas"), Type1077_y.Method10139_A(-field15163_A.Installment), 22, Type1419_p.field13940_c, true);
			hBoxContainer4.Modulate = new Color(1f, 1f, 1f, 0f);
			type1704_C.field15224_A.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
			field15168_a.Add(hBoxContainer4);
		}
		if (field15163_A.RestoCost > 0 || field15163_A.RestoSales > 0)
		{
			if (field15163_A.RestoCost > 0)
			{
				Method15625_A("RestoBuy", Type870_c.Method6855_b("Hobi restorasi: beli (di luar laba)"), -field15163_A.RestoCost, ref type1704_C);
			}
			if (field15163_A.RestoSales > 0)
			{
				Method15625_A("RestoSell", Type870_c.Method6855_b("Hobi restorasi: jual (di luar laba)"), field15163_A.RestoSales, ref type1704_C);
			}
		}
		if (flag || field15163_A.Sponsor > 0)
		{
			field15173_b = Type2049_R.Method17857_A(field15163_A.SponsorAuto ? Type870_c.Method6855_b("Uang sponsor (Pendukung)") : Type870_c.Method6855_b("Uang sponsor"), Type1077_y.Method10139_A(field15163_A.Sponsor), 22, Type1419_p.field13940_c, true);
			field15173_b.Name = "SponsorLine";
			field15177_b = field15173_b.GetChild(field15173_b.GetChildCount() - 1) as Label;
			field15173_b.Modulate = new Color(1f, 1f, 1f, 0f);
			type1704_C.field15224_A.AddChild(field15173_b, forceReadableName: false, InternalMode.Disabled);
			if (field15163_A.Sponsor > 0)
			{
				field15168_a.Add(field15173_b);
			}
		}
		type1704_C.field15224_A.AddChild(new Type1711_e
		{
			CustomMinimumSize = new Vector2(0f, 40f),
			field15234_A = field15163_A.Day * 131 + 7
		}, forceReadableName: false, InternalMode.Disabled);
		type1704_C.field15224_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("No. {0:0000}  ·  Terima kasih sudah bekerja keras hari ini!", field15163_A.Day), 17, Type1419_p.field13941_D, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(14);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("TOKO TUTUP"), 52, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Hari {0}  ·  {1}  ·  begini hasil hari ini", field15163_A.Day, Type870_c.Method6855_b(Type1207_C.Method11551_A(field15163_A.Day))), 23, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(12);
		hBoxContainer5.AddChild(Method15609_A(Type870_c.Method6861_a("laporan", "Dilayani"), field15163_A.Served.ToString(), Type1472_V.Kind.Check, Type1419_p.field13946_f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer5.AddChild(Method15609_A(Type870_c.Method6855_b("Kabur / batal"), field15163_A.Lost.ToString(), Type1472_V.Kind.Door, (field15163_A.Lost > 0) ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer5.AddChild(Method15609_A(Type870_c.Method6855_b("Sempurna"), field15163_A.Perfects.ToString(), Type1472_V.Kind.Star, Type1419_p.field13944_e), forceReadableName: false, InternalMode.Disabled);
		Method15606_A(vBoxContainer, hBoxContainer5);
		PanelContainer panelContainer = Method15608_b();
		HBoxContainer hBoxContainer6 = Type1419_p.Method14077_A(14);
		hBoxContainer6.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Rata-rata bintang"), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer6.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		if (field15163_A.StarsCount > 0)
		{
			field15170_A = new Type1464_u
			{
				field14157_A = 32f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter,
				field14158_A = Type1419_p.field13943_E
			};
			hBoxContainer6.AddChild(field15170_A, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer6.AddChild(Type1419_p.Method14071_A(Type2049_R.Method17868_a(field15163_A.AvgStars), 32, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer6.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada penilaian"), 24, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		panelContainer.AddChild(hBoxContainer6, forceReadableName: false, InternalMode.Disabled);
		Method15606_A(vBoxContainer, panelContainer);
		float num3 = field15163_A.RepEnd - field15163_A.RepStart;
		PanelContainer panelContainer2 = Method15608_b();
		HBoxContainer hBoxContainer7 = Type1419_p.Method14077_A(12);
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(0);
		vBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Reputasi"), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11550_b(field15163_A.RepEnd)), 26, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer7.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer7.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		if (Mathf.Abs(num3) >= 0.05f)
		{
			hBoxContainer7.AddChild(new Type2101_X
			{
				field17475_A = (num3 > 0f),
				field17476_A = ((num3 > 0f) ? Type1419_p.field13946_f : Type1419_p.field13948_g),
				field17477_A = 22f
			}, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer7.AddChild(Type1419_p.Method14071_A(Type2049_R.Method17867_A(num3), 32, (num3 > 0f) ? Type1419_p.field13946_f : Type1419_p.field13948_g, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer7.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Tetap"), 28, Type1419_p.field13941_D, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		}
		panelContainer2.AddChild(hBoxContainer7, forceReadableName: false, InternalMode.Disabled);
		Method15606_A(vBoxContainer, panelContainer2);
		PanelContainer panelContainer3 = Method15608_b();
		HBoxContainer hBoxContainer8 = Type1419_p.Method14077_A(14);
		hBoxContainer8.AddChild(new Type1753_f
		{
			field15368_A = 64f,
			Level = (state?.Level ?? 1)
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer4 = Type1419_p.Method14078_a(4);
		vBoxContainer4.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer4.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer9 = Type1419_p.Method14077_A(8);
		hBoxContainer9.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(state?.LevelDef.Title ?? ""), 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer9.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer9.AddChild(Type1419_p.Method14071_A($"+{field15163_A.XpGained} XP", 26, Type1419_p.field13949_H.Darkened(0.15f), false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer4.AddChild(hBoxContainer9, forceReadableName: false, InternalMode.Disabled);
		field15169_A = new Type2071_t
		{
			field17338_a = Type1419_p.field13949_H,
			field17340_A = 14f,
			CustomMinimumSize = new Vector2(0f, 14f)
		};
		vBoxContainer4.AddChild(field15169_A, forceReadableName: false, InternalMode.Disabled);
		string text = ((state == null) ? "" : ((state.Level >= Type1082_a.MaxLevel) ? Type870_c.Method6855_b("Level maksimal") : Type870_c.Method6859_A("{0} / {1} XP menuju {2}", state.Xp, state.XpForNext, Type870_c.Method6855_b(Type1082_a.Method10213_A(state.Level + 1).Title))));
		vBoxContainer4.AddChild(Type1419_p.Method14071_A(text, 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer8.AddChild(vBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		panelContainer3.AddChild(hBoxContainer8, forceReadableName: false, InternalMode.Disabled);
		Method15606_A(vBoxContainer, panelContainer3);
		if (field15163_A.NoTool > 0)
		{
			Method15606_A(vBoxContainer, Method15607_A(Type1472_V.Kind.Wrench, Type870_c.Method6859_A("{0} servis ditolak: belum punya osiloskop", field15163_A.NoTool), Type870_c.Method6859_A("± {0} lewat begitu saja. Osiloskop dijual di menu Upgrade, tab Alat.", Type1077_y.Method10139_A(field15163_A.NoToolValue)), "", Type1419_p.field13950_h.Darkened(0.2f)));
		}
		(string, string)? tuple = Type1835_j.Method16272_A(field15163_A.Kasir, Type841_x.Sim?.KasirReportMoney ?? true);
		if (tuple.HasValue)
		{
			(string, string) valueOrDefault = tuple.GetValueOrDefault();
			Method15606_A(vBoxContainer, Method15607_A(Type1472_V.Kind.Person, valueOrDefault.Item1, valueOrDefault.Item2, "", field15163_A.Kasir.Home ? Type1419_p.field13948_g : Type1419_p.field13940_c));
		}
		if (field15163_A.NoPc > 0)
		{
			Method15606_A(vBoxContainer, Method15607_A(Type1472_V.Kind.Wrench, Type870_c.Method6859_A("{0} pesanan PC ditolak: belum punya Set Rakit PC", field15163_A.NoPc), Type870_c.Method6855_b("Set Rakit PC dijual di menu Upgrade, tab Alat."), "", Type1419_p.field13950_h.Darkened(0.2f)));
		}
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.ConflictOn && state != null)
		{
			Type1269_h conflict = state.Conflict;
			if (sim.LastDebt != DebtOutcome.None || sim.DebtActive)
			{
				var (text2, text3, text4, color) = sim.LastDebt switch
				{
					DebtOutcome.Cleared => (Type870_c.Method6855_b("Utang koperasi lunas!"), Type870_c.Method6855_b("Cicilan terakhir sudah dipotong dari kas."), Type870_c.Method6855_b("LUNAS"), Type1419_p.field13946_f), 
					DebtOutcome.Paid => (Type870_c.Method6859_A("Cicilan {0} dibayar", Type1077_y.Method10139_A(sim.LastDebtAmount)), Type870_c.Method6859_A("Berikutnya {0}, jatuh tempo hari ke-{1}.", Type1077_y.Method10139_A(conflict.DebtDueAmount), conflict.DebtDueDay), Type870_c.Method6855_b("DIBAYAR"), Type1419_p.field13946_f), 
					DebtOutcome.Missed => (Type870_c.Method6855_b("Kas kurang: cicilan menunggak!"), Type870_c.Method6859_A("Dengan denda jadi {0}. Harus tersisa di kas saat toko tutup hari ke-{1}, setelah biaya harian, atau toko disita.", Type1077_y.Method10139_A(conflict.DebtDueAmount), conflict.DebtDueDay), Type870_c.Method6855_b("MENUNGGAK"), Type1419_p.field13948_g), 
					_ => (Type870_c.Method6859_A("Cicilan berikutnya {0}", Type1077_y.Method10139_A(conflict.DebtDueAmount)), (sim.DebtDaysLeft <= 1) ? Type870_c.Method6855_b("Jatuh tempo besok saat toko tutup.") : Type870_c.Method6859_A("Jatuh tempo hari ke-{0} saat toko tutup.", conflict.DebtDueDay), conflict.DebtOverdue ? Type870_c.Method6855_b("MENUNGGAK") : "", (conflict.DebtOverdue || (sim.DebtDaysLeft <= 2 && state.Money < conflict.DebtDueAmount)) ? Type1419_p.field13948_g : Type1419_p.field13940_c), 
				};
				Method15606_A(vBoxContainer, Method15607_A(Type1472_V.Kind.Coin, text2, text3, text4, color));
			}
			Type1273_J lastRanking = sim.LastRanking;
			if (lastRanking != null)
			{
				Method15606_A(vBoxContainer, Method15607_A(Type1472_V.Kind.Star, lastRanking.field12650_A ? Type870_c.Method6855_b("Minggu ini tokomu lebih disukai") : Type870_c.Method6859_A("Minggu ini {0} lebih disukai", Type1270_I.field12618_B), Type870_c.Method6859_A("{0} {1} bintang  ·  {2} {3} bintang", "Sosy's Workbench", Type2049_R.Method17868_a(lastRanking.field12648_A), Type1270_I.field12618_B, Type2049_R.Method17868_a(lastRanking.field12649_a)), lastRanking.field12650_A ? Type870_c.Method6855_b("MENANG") : Type870_c.Method6855_b("KALAH"), lastRanking.field12650_A ? Type1419_p.field13946_f : Type1419_p.field13948_g));
			}
		}
		if (flag)
		{
			Method15606_A(vBoxContainer, Method15598_A(Type841_x.Sim.Method12309_d(field15163_A)));
		}
		else if (field15163_A.SponsorAuto && field15163_A.Sponsor > 0 && state != null && field15163_A == state.Today)
		{
			Method15606_A(vBoxContainer, Method15599_a(field15163_A.Sponsor));
		}
		HBoxContainer hBoxContainer10 = Type1419_p.Method14077_A(16);
		VBoxContainer vBoxContainer5 = Type1419_p.Method14078_a(0);
		vBoxContainer5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		long num4 = state?.Money ?? 0;
		vBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kas toko sekarang"), 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		field15178_C = Type1419_p.Method14071_A(Type1077_y.Method10139_A(num4), 38, (num4 < 0) ? Type1419_p.field13948_g : Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		field15178_C.Name = "CashNow";
		vBoxContainer5.AddChild(field15178_C, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer10.AddChild(vBoxContainer5, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer10.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Buku Kas"), BtnStyle.Cream, 22, Method15612_c);
		type1446_h.Name = "CashBook";
		type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer10.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Hari Berikutnya"), BtnStyle.Yellow, 32, Method15613_D);
		type1446_h2.field14069_A = "ui_confirm";
		type1446_h2.Name = "NextDay";
		type1446_h2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer10.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		Method15606_A(vBoxContainer, hBoxContainer10);
		if (num4 < 0)
		{
			Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Awas, kas minus! Kalau utang melewati {0}, toko bangkrut.", Type1077_y.Method10139_A(400000L)), 21, Type1419_p.field13948_g, true);
			label.CustomMinimumSize = new Vector2(500f, 0f);
			field15174_C = label;
			Method15606_A(vBoxContainer, label);
		}
	}

	private Control Method15598_A(long P_0)
	{
		PanelContainer panelContainer = Method15608_b();
		panelContainer.Name = "SponsorRow";
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Monitor,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15175_a = Type1419_p.Method14071_A(Type870_c.Method6855_b("Titip iklan sponsor malam ini"), 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		field15175_a.Name = "SponsorHead";
		vBoxContainer.AddChild(field15175_a, forceReadableName: false, InternalMode.Disabled);
		field15176_B = Type1419_p.Method14073_A(Type870_c.Method6859_A("Tonton satu video, sponsor membayar {0} ke kas toko.", Type1077_y.Method10139_A(P_0)), 19, Type1419_p.field13940_c);
		field15176_B.Name = "SponsorSub";
		field15176_B.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(field15176_B, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field15179_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tonton"), BtnStyle.Cream, 22, Method15602_B);
		field15179_A.Name = "SponsorWatch";
		field15179_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15179_A.MouseFilter = MouseFilterEnum.Ignore;
		field15179_A.Modulate = new Color(1f, 1f, 1f, 0f);
		hBoxContainer.AddChild(field15179_A, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field15172_B = panelContainer;
		return panelContainer;
	}

	private Control Method15599_a(long P_0)
	{
		PanelContainer panelContainer = Method15608_b();
		panelContainer.Name = "SupporterRow";
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Heart,
			field14190_A = Type1419_p.field13947_G,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6859_A("Uang sponsor: {0} (Pendukung)", Type1077_y.Method10139_A(P_0)), 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.Name = "SupporterHead";
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b("Sudah masuk kas toko, tanpa iklan. Terima kasih sudah mendukung kami!"), 19, Type1419_p.field13940_c);
		label2.Name = "SupporterSub";
		label2.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method15600_a()
	{
		if (field15179_A != null && !field15183_C)
		{
			bool flag = field15181_B && !field15171_A && !field15180_a && !Type767_S.Showing && (Type841_x.Sim?.CanOfferSponsor ?? false);
			if (flag != field15182_b)
			{
				field15182_b = flag;
				field15179_A.MouseFilter = (MouseFilterEnum)(flag ? 0 : 2);
				field15184_A?.Kill();
				field15184_A = field15179_A.CreateTween();
				field15184_A.TweenProperty(field15179_A, "modulate:a", flag ? 1f : 0f, 0.15000000596046448);
			}
		}
	}

	public override void _Process(double P_0)
	{
		Method15600_a();
	}

	private void Method15602_B()
	{
		if (field15171_A || field15180_a || Type767_S.Showing || !field15182_b)
		{
			return;
		}
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || sim.SponsorTaken)
		{
			return;
		}
		if (!sim.CanOfferSponsor)
		{
			Type767_S.Method5890_B();
			return;
		}
		field15180_a = true;
		Method15600_a();
		Type767_S.Method5892_A(delegate(bool P_0)
		{
			field15180_a = false;
			if (GodotObject.IsInstanceValid(this) && IsInsideTree() && !field15171_A)
			{
				if (!P_0)
				{
					Type767_S.Method5890_B();
				}
				else
				{
					long num = Type841_x.Sim?.Method12313_Bc() ?? 0;
					if (num > 0)
					{
						Method15603_B(num);
						if (Type841_x.Root != null && Type841_x.Root.Method6500_J())
						{
							Type792_W.Method6065_C(Type1041_u.Slot);
						}
					}
				}
			}
		});
	}

	private void Method15603_B(long P_0)
	{
		field15183_C = true;
		field15182_b = false;
		field15184_A?.Kill();
		if (field15172_B != null)
		{
			field15172_B.CustomMinimumSize = new Vector2(0f, field15172_B.Size.Y);
			field15175_a.Text = Type870_c.Method6859_A("Uang sponsor diterima: {0}", Type1077_y.Method10139_A(P_0));
			field15176_B.Text = Type870_c.Method6855_b("Sudah masuk kas toko.");
			field15179_A.Disabled = true;
			field15179_A.MouseFilter = MouseFilterEnum.Ignore;
			field15179_A.Modulate = new Color(1f, 1f, 1f, 0f);
		}
		if (field15173_b != null)
		{
			if (field15177_b != null)
			{
				field15177_b.Text = Type1077_y.Method10139_A(P_0);
			}
			field15173_b.CreateTween().TweenProperty(field15173_b, "modulate:a", 1f, 0.2199999988079071);
		}
		long num = Type841_x.State?.Money ?? 0;
		if (field15178_C != null)
		{
			field15178_C.AddThemeColorOverride("font_color", (num < 0) ? Type1419_p.field13948_g : Type1419_p.field13939_C);
			Type2049_R.Method17858_A(field15178_C, num - P_0, num, 0.6f, Type1077_y.Method10139_A);
		}
		if (field15174_C != null && num >= 0)
		{
			field15174_C.CreateTween().TweenProperty(field15174_C, "modulate:a", 0f, 0.2199999988079071);
		}
		Type841_x.Audio?.Method561_A("coins", -8f);
	}

	protected override void Virtual_A()
	{
		Type767_S.Method5893_C();
	}

	public override void _ExitTree()
	{
		Type767_S.Method5893_C();
		base._ExitTree();
	}

	private void Method15606_A(VBoxContainer P_0, Control P_1)
	{
		P_1.Modulate = new Color(1f, 1f, 1f, 0f);
		P_0.AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
		field15168_a.Add(P_1);
	}

	private static Control Method15607_A(Type1472_V.Kind P_0, string P_1, string P_2, string P_3, Color P_4)
	{
		PanelContainer panelContainer = Method15608_b();
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = P_4,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 24, (P_4 == Type1419_p.field13940_c) ? Type1419_p.field13939_C : P_4, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_2, 19, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(360f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (!string.IsNullOrEmpty(P_3))
		{
			hBoxContainer.AddChild(Type2049_R.Method17855_A(P_3, P_4, Type1419_p.field13955_K, 17, Type1472_V.Kind.None, true), forceReadableName: false, InternalMode.Disabled);
		}
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private static PanelContainer Method15608_b()
	{
		PanelContainer panelContainer = new PanelContainer();
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.05f), 12);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 18f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 10f;
		styleBoxFlat.ContentMarginBottom = 12f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		return panelContainer;
	}

	private static Control Method15609_A(string P_0, string P_1, Type1472_V.Kind P_2, Color P_3)
	{
		PanelContainer panelContainer = Method15608_b();
		panelContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_2,
			field14190_A = P_3,
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 46, P_3, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method15610_C()
	{
		float num = 0.45f;
		foreach (Control item in field15167_A)
		{
			Control field15226_A = item;
			Type2049_R.Method17870_A(this, num, delegate
			{
				field15226_A.Modulate = Colors.White;
				Type841_x.Audio?.Method561_A("typing", -12f, 1.1f, 0.08f, 0f);
			});
			num += 0.2f;
		}
		num += 0.15f;
		Type2049_R.Method17870_A(this, num, delegate
		{
			field15165_a.Modulate = Colors.White;
			Type841_x.Audio?.Method561_A((field15163_A.Net >= 0) ? "coins" : "ui_error", -6f);
			Type2049_R.Method17858_A(field15166_A, 0.0, field15163_A.Net, 0.7f, Type1077_y.Method10139_A);
		});
		num += 0.8f;
		Type2049_R.Method17870_A(this, num, delegate
		{
			bool flag = field15163_A.Net >= 0;
			Type2083_V type2083_V = new Type2083_V
			{
				field17381_A = (flag ? Type870_c.Method6855_b("UNTUNG") : Type870_c.Method6855_b("RUGI")),
				field17382_A = (flag ? Type1419_p.field13946_f : Type1419_p.field13948_g),
				field17383_A = 58,
				field17384_A = -7f
			};
			type2083_V.ZIndex = 1;
			field15164_A.AddChild(type2083_V, forceReadableName: false, InternalMode.Disabled);
			type2083_V.Position = new Vector2(field15164_A.Size.X * 0.5f - type2083_V.Size.X * 0.5f, 9f);
			type2083_V.Method18010_A(0.02f);
		});
		num += 0.35f;
		foreach (Control item2 in field15168_a)
		{
			Control field15227_A = item2;
			Type2049_R.Method17870_A(this, num, delegate
			{
				Tween tween = field15227_A.CreateTween();
				tween.TweenProperty(field15227_A, "modulate:a", 1f, 0.2199999988079071);
				if (field15227_A == field15172_B)
				{
					tween.TweenCallback(Callable.From(() => field15181_B = true));
				}
			});
			num += 0.12f;
		}
		Type2049_R.Method17870_A(this, num - 0.3f, delegate
		{
			if (field15170_A != null)
			{
				field15170_A.Value = field15163_A.AvgStars;
				Type1419_p.Method14089_A(field15170_A, 1.15f, 0.25f);
				Type841_x.Audio?.Method561_A("star_gain", -10f);
			}
			if (field15169_A != null && Type841_x.State != null)
			{
				field15169_A.CreateTween().TweenMethod(Callable.From(delegate(float P_0)
				{
					field15169_A.Value = P_0;
				}), 0f, Type841_x.State.LevelProgress, 0.699999988079071).SetTrans(Tween.TransitionType.Cubic)
					.SetEase(Tween.EaseType.Out);
			}
		});
	}

	private void Method15612_c()
	{
		if (!field15171_A && !SponsorPending && base.AcceptsKeys)
		{
			CashBookDialog cashBookDialog = new CashBookDialog(field15163_A.Day);
			cashBookDialog.field13973_A = false;
			cashBookDialog.Method14110_B();
		}
	}

	private void Method15613_D()
	{
		if (!field15171_A && Type841_x.Root != null && !Type841_x.Root.Transitioning && !SponsorPending)
		{
			field15171_A = true;
			Method14116_C();
			Type841_x.Root.Method6483_e();
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && (inputEventKey.Keycode == Key.Enter || inputEventKey.Keycode == Key.KpEnter) && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			if (!SponsorPending)
			{
				Type841_x.Audio?.Method561_A("ui_confirm", -4f);
				Method15613_D();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(Type1700_A.field15185_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15186_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15187_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "amount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15188_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "amount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15189_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15190_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15191_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15192_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "paid", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15193_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15194_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15195_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false),
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15196_f, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "head", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "chip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "tint", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15197_G, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1700_A.field15198_g, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "caption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1700_A.field15199_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15200_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15201_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1700_A.field15202_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1700_A.field15185_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15186_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15187_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15598_A(VariantUtils.ConvertTo<long>(in P_1[0])));
			return true;
		}
		if (method == Type1700_A.field15188_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15599_a(VariantUtils.ConvertTo<long>(in P_1[0])));
			return true;
		}
		if (method == Type1700_A.field15189_C && P_1.Count == 0)
		{
			Method15600_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15190_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15191_D && P_1.Count == 0)
		{
			Method15602_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15192_d && P_1.Count == 1)
		{
			Method15603_B(VariantUtils.ConvertTo<long>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15193_E && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15194_e && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15195_F && P_1.Count == 2)
		{
			Method15606_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15196_f && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15607_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4])));
			return true;
		}
		if (method == Type1700_A.field15197_G && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method15608_b());
			return true;
		}
		if (method == Type1700_A.field15198_g && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15609_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3])));
			return true;
		}
		if (method == Type1700_A.field15199_H && P_1.Count == 0)
		{
			Method15610_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15200_h && P_1.Count == 0)
		{
			Method15612_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15201_I && P_1.Count == 0)
		{
			Method15613_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1700_A.field15202_i && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15617_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1700_A.field15196_f && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15607_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4])));
			return true;
		}
		if (method == Type1700_A.field15197_G && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method15608_b());
			return true;
		}
		if (method == Type1700_A.field15198_g && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15609_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1700_A.field15185_A)
		{
			return true;
		}
		if (method == Type1700_A.field15186_a)
		{
			return true;
		}
		if (method == Type1700_A.field15187_B)
		{
			return true;
		}
		if (method == Type1700_A.field15188_b)
		{
			return true;
		}
		if (method == Type1700_A.field15189_C)
		{
			return true;
		}
		if (method == Type1700_A.field15190_c)
		{
			return true;
		}
		if (method == Type1700_A.field15191_D)
		{
			return true;
		}
		if (method == Type1700_A.field15192_d)
		{
			return true;
		}
		if (method == Type1700_A.field15193_E)
		{
			return true;
		}
		if (method == Type1700_A.field15194_e)
		{
			return true;
		}
		if (method == Type1700_A.field15195_F)
		{
			return true;
		}
		if (method == Type1700_A.field15196_f)
		{
			return true;
		}
		if (method == Type1700_A.field15197_G)
		{
			return true;
		}
		if (method == Type1700_A.field15198_g)
		{
			return true;
		}
		if (method == Type1700_A.field15199_H)
		{
			return true;
		}
		if (method == Type1700_A.field15200_h)
		{
			return true;
		}
		if (method == Type1700_A.field15201_I)
		{
			return true;
		}
		if (method == Type1700_A.field15202_i)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1701_a.field15204_a)
		{
			field15164_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1701_a.field15205_B)
		{
			field15165_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1701_a.field15206_b)
		{
			field15166_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1701_a.field15207_C)
		{
			field15169_A = VariantUtils.ConvertTo<Type2071_t>(in value);
			return true;
		}
		if (name == Type1701_a.field15208_c)
		{
			field15170_A = VariantUtils.ConvertTo<Type1464_u>(in value);
			return true;
		}
		if (name == Type1701_a.field15209_D)
		{
			field15171_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1701_a.field15210_d)
		{
			field15172_B = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1701_a.field15211_E)
		{
			field15173_b = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1701_a.field15212_e)
		{
			field15174_C = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1701_a.field15213_F)
		{
			field15175_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1701_a.field15214_f)
		{
			field15176_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1701_a.field15215_G)
		{
			field15177_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1701_a.field15216_g)
		{
			field15178_C = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1701_a.field15217_H)
		{
			field15179_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1701_a.field15218_h)
		{
			field15180_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1701_a.field15219_I)
		{
			field15181_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1701_a.field15220_i)
		{
			field15182_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1701_a.field15221_J)
		{
			field15183_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1701_a.field15222_j)
		{
			field15184_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1701_a.field15203_A)
		{
			value = VariantUtils.CreateFrom<bool>(SponsorPending);
			return true;
		}
		if (name == Type1701_a.field15204_a)
		{
			value = VariantUtils.CreateFrom(in field15164_A);
			return true;
		}
		if (name == Type1701_a.field15205_B)
		{
			value = VariantUtils.CreateFrom(in field15165_a);
			return true;
		}
		if (name == Type1701_a.field15206_b)
		{
			value = VariantUtils.CreateFrom(in field15166_A);
			return true;
		}
		if (name == Type1701_a.field15207_C)
		{
			value = VariantUtils.CreateFrom(in field15169_A);
			return true;
		}
		if (name == Type1701_a.field15208_c)
		{
			value = VariantUtils.CreateFrom(in field15170_A);
			return true;
		}
		if (name == Type1701_a.field15209_D)
		{
			value = VariantUtils.CreateFrom(in field15171_A);
			return true;
		}
		if (name == Type1701_a.field15210_d)
		{
			value = VariantUtils.CreateFrom(in field15172_B);
			return true;
		}
		if (name == Type1701_a.field15211_E)
		{
			value = VariantUtils.CreateFrom(in field15173_b);
			return true;
		}
		if (name == Type1701_a.field15212_e)
		{
			value = VariantUtils.CreateFrom(in field15174_C);
			return true;
		}
		if (name == Type1701_a.field15213_F)
		{
			value = VariantUtils.CreateFrom(in field15175_a);
			return true;
		}
		if (name == Type1701_a.field15214_f)
		{
			value = VariantUtils.CreateFrom(in field15176_B);
			return true;
		}
		if (name == Type1701_a.field15215_G)
		{
			value = VariantUtils.CreateFrom(in field15177_b);
			return true;
		}
		if (name == Type1701_a.field15216_g)
		{
			value = VariantUtils.CreateFrom(in field15178_C);
			return true;
		}
		if (name == Type1701_a.field15217_H)
		{
			value = VariantUtils.CreateFrom(in field15179_A);
			return true;
		}
		if (name == Type1701_a.field15218_h)
		{
			value = VariantUtils.CreateFrom(in field15180_a);
			return true;
		}
		if (name == Type1701_a.field15219_I)
		{
			value = VariantUtils.CreateFrom(in field15181_B);
			return true;
		}
		if (name == Type1701_a.field15220_i)
		{
			value = VariantUtils.CreateFrom(in field15182_b);
			return true;
		}
		if (name == Type1701_a.field15221_J)
		{
			value = VariantUtils.CreateFrom(in field15183_C);
			return true;
		}
		if (name == Type1701_a.field15222_j)
		{
			value = VariantUtils.CreateFrom(in field15184_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15204_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15205_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15206_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15207_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15208_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1701_a.field15209_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15210_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15211_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15212_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15213_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15214_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15215_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15216_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15217_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1701_a.field15218_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1701_a.field15219_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1701_a.field15220_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1701_a.field15221_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1701_a.field15222_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1701_a.field15203_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1701_a.field15204_a, Variant.From(in field15164_A));
		P_0.AddProperty(Type1701_a.field15205_B, Variant.From(in field15165_a));
		P_0.AddProperty(Type1701_a.field15206_b, Variant.From(in field15166_A));
		P_0.AddProperty(Type1701_a.field15207_C, Variant.From(in field15169_A));
		P_0.AddProperty(Type1701_a.field15208_c, Variant.From(in field15170_A));
		P_0.AddProperty(Type1701_a.field15209_D, Variant.From(in field15171_A));
		P_0.AddProperty(Type1701_a.field15210_d, Variant.From(in field15172_B));
		P_0.AddProperty(Type1701_a.field15211_E, Variant.From(in field15173_b));
		P_0.AddProperty(Type1701_a.field15212_e, Variant.From(in field15174_C));
		P_0.AddProperty(Type1701_a.field15213_F, Variant.From(in field15175_a));
		P_0.AddProperty(Type1701_a.field15214_f, Variant.From(in field15176_B));
		P_0.AddProperty(Type1701_a.field15215_G, Variant.From(in field15177_b));
		P_0.AddProperty(Type1701_a.field15216_g, Variant.From(in field15178_C));
		P_0.AddProperty(Type1701_a.field15217_H, Variant.From(in field15179_A));
		P_0.AddProperty(Type1701_a.field15218_h, Variant.From(in field15180_a));
		P_0.AddProperty(Type1701_a.field15219_I, Variant.From(in field15181_B));
		P_0.AddProperty(Type1701_a.field15220_i, Variant.From(in field15182_b));
		P_0.AddProperty(Type1701_a.field15221_J, Variant.From(in field15183_C));
		P_0.AddProperty(Type1701_a.field15222_j, Variant.From(in field15184_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1701_a.field15204_a, out var value))
		{
			field15164_A = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15205_B, out var value2))
		{
			field15165_a = value2.As<Control>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15206_b, out var value3))
		{
			field15166_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15207_C, out var value4))
		{
			field15169_A = value4.As<Type2071_t>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15208_c, out var value5))
		{
			field15170_A = value5.As<Type1464_u>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15209_D, out var value6))
		{
			field15171_A = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15210_d, out var value7))
		{
			field15172_B = value7.As<Control>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15211_E, out var value8))
		{
			field15173_b = value8.As<Control>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15212_e, out var value9))
		{
			field15174_C = value9.As<Control>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15213_F, out var value10))
		{
			field15175_a = value10.As<Label>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15214_f, out var value11))
		{
			field15176_B = value11.As<Label>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15215_G, out var value12))
		{
			field15177_b = value12.As<Label>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15216_g, out var value13))
		{
			field15178_C = value13.As<Label>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15217_H, out var value14))
		{
			field15179_A = value14.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15218_h, out var value15))
		{
			field15180_a = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15219_I, out var value16))
		{
			field15181_B = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15220_i, out var value17))
		{
			field15182_b = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15221_J, out var value18))
		{
			field15183_C = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type1701_a.field15222_j, out var value19))
		{
			field15184_A = value19.As<Tween>();
		}
	}

	[CompilerGenerated]
	private void Method15624_A(string P_0, long P_1, bool P_2, ref Type1704_C P_3)
	{
		if (P_2 || P_1 != 0L)
		{
			HBoxContainer hBoxContainer = Type2049_R.Method17857_A(P_0, (P_1 < 0) ? Type1077_y.Method10139_A(P_1) : Type1077_y.Method10139_A(P_1), 24, (P_1 > 0) ? Type1419_p.field13946_f : ((P_1 < 0) ? Type1419_p.field13948_g : Type1419_p.field13940_c), true);
			hBoxContainer.Modulate = new Color(1f, 1f, 1f, 0f);
			P_3.field15224_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			field15167_A.Add(hBoxContainer);
		}
	}

	[CompilerGenerated]
	private void Method15625_A(string P_0, string P_1, long P_2, ref Type1704_C P_3)
	{
		HBoxContainer hBoxContainer = Type2049_R.Method17857_A(P_1, Type1077_y.Method10139_A(P_2), 22, Type1419_p.field13940_c, true);
		hBoxContainer.Name = P_0;
		hBoxContainer.Modulate = new Color(1f, 1f, 1f, 0f);
		P_3.field15224_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field15168_a.Add(hBoxContainer);
	}

	[CompilerGenerated]
	private void Method15626_A(bool P_0)
	{
		field15180_a = false;
		if (!GodotObject.IsInstanceValid(this) || !IsInsideTree() || field15171_A)
		{
			return;
		}
		if (!P_0)
		{
			Type767_S.Method5890_B();
			return;
		}
		long num = Type841_x.Sim?.Method12313_Bc() ?? 0;
		if (num > 0)
		{
			Method15603_B(num);
			if (Type841_x.Root != null && Type841_x.Root.Method6500_J())
			{
				Type792_W.Method6065_C(Type1041_u.Slot);
			}
		}
	}

	[CompilerGenerated]
	private void Method15627_d()
	{
		field15165_a.Modulate = Colors.White;
		Type841_x.Audio?.Method561_A((field15163_A.Net >= 0) ? "coins" : "ui_error", -6f);
		Type2049_R.Method17858_A(field15166_A, 0.0, field15163_A.Net, 0.7f, Type1077_y.Method10139_A);
	}

	[CompilerGenerated]
	private void Method15628_E()
	{
		bool flag = field15163_A.Net >= 0;
		Type2083_V type2083_V = new Type2083_V
		{
			field17381_A = (flag ? Type870_c.Method6855_b("UNTUNG") : Type870_c.Method6855_b("RUGI")),
			field17382_A = (flag ? Type1419_p.field13946_f : Type1419_p.field13948_g),
			field17383_A = 58,
			field17384_A = -7f
		};
		type2083_V.ZIndex = 1;
		field15164_A.AddChild(type2083_V, forceReadableName: false, InternalMode.Disabled);
		type2083_V.Position = new Vector2(field15164_A.Size.X * 0.5f - type2083_V.Size.X * 0.5f, 9f);
		type2083_V.Method18010_A(0.02f);
	}

	[CompilerGenerated]
	private bool Method15629_e()
	{
		return field15181_B = true;
	}

	[CompilerGenerated]
	private void Method15630_F()
	{
		if (field15170_A != null)
		{
			field15170_A.Value = field15163_A.AvgStars;
			Type1419_p.Method14089_A(field15170_A, 1.15f, 0.25f);
			Type841_x.Audio?.Method561_A("star_gain", -10f);
		}
		if (field15169_A != null && Type841_x.State != null)
		{
			field15169_A.CreateTween().TweenMethod(Callable.From(delegate(float P_0)
			{
				field15169_A.Value = P_0;
			}), 0f, Type841_x.State.LevelProgress, 0.699999988079071).SetTrans(Tween.TransitionType.Cubic)
				.SetEase(Tween.EaseType.Out);
		}
	}

	[CompilerGenerated]
	private void Method15631_A(float P_0)
	{
		field15169_A.Value = P_0;
	}
}
