using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_D;

public static class Type1678_c
{
	public enum Step
	{
		None,
		Open,
		Menu,
		Page
	}

	public const string field15089_A = "absen_hint_done";

	public const string field15090_a = "absen_upgrade_arrow";

	public const string field15091_B = "absen_tour_done";

	public const string field15092_b = "absen_opened";

	public const string field15093_C = "absen";

	public static readonly string field15094_c = Type870_c.Method6860_d("Karyawan Belum Datang");

	public const string field15095_D = "Baru pertama kali: jawabanmu berlaku untuk besok dan tercatat di Lapak POS, menu Pengajuan Cuti.";

	private static Type867_b field15096_A;

	private static string field15097_d;

	public static string UpgradeLabel => Type870_c.Method6855_b("Buka Upgrade");

	public static bool Enabled => Type1963_P.Enabled;

	public static string HintWho
	{
		get
		{
			if (Enabled && Type841_x.State != null)
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && !sim.HasAbsensi && !Type841_x.State.Method6804_B("absen_hint_done"))
				{
					string troubleId = sim.TroubleId;
					if (troubleId == null || !sim.Method11635_D(troubleId))
					{
						return null;
					}
					return troubleId;
				}
			}
			return null;
		}
	}

	public static bool UpgradePending
	{
		get
		{
			if (Enabled && Type841_x.State != null && Type841_x.State.Method6804_B("absen_upgrade_arrow"))
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && !sim.HasAbsensi)
				{
					return Method15470_A(sim);
				}
			}
			return false;
		}
	}

	private static bool Running
	{
		get
		{
			if (Enabled && Type841_x.State != null && Type841_x.Sim != null)
			{
				return !Type841_x.State.Method6804_B("absen_tour_done");
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			if (Running)
			{
				return Type841_x.Sim.HasAbsensi;
			}
			return false;
		}
	}

	public static bool OpenPending
	{
		get
		{
			if (Pending)
			{
				return !Type841_x.State.Method6804_B("absen_opened");
			}
			return false;
		}
	}

	public static string MenuText => Type870_c.Method6859_A("{0} terpasang. Halaman barunya ada di {1}.", Method15478_a(Type870_c.Method6855_b("Absensi")), Method15478_a(Type870_c.Method6855_b("Menu")));

	public static string PageText => Type870_c.Method6859_A("{0}: siapa yang masuk hari ini dan jejak 7 hari terakhir.", Method15478_a(Type870_c.Method6855_b("Kehadiran")));

	public static string Outro
	{
		get
		{
			if (field15097_d == null || field15096_A == null || field15096_A != Type841_x.State)
			{
				return null;
			}
			return field15097_d;
		}
	}

	public static bool Method15468_A(string P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !sim.HasAbsensi)
		{
			return sim.Method11635_D(P_0);
		}
		return false;
	}

	public static string Method15469_A(Type1218_G P_0, string P_1)
	{
		if (!P_0.AbsenNotice)
		{
			return Type870_c.Method6855_b("Ada karyawan yang tidak datang tanpa kabar, dan gajinya tetap kamu bayar. Lapak POS: Absensi di menu Upgrade menghentikannya.");
		}
		long num = P_0.Method12362_c(Type1082_a.Method10208_c("absensi"));
		if (Type976_p.IsMobile)
		{
			return Type870_c.Method6859_A("{0} belum datang tanpa kabar, gajinya ({1}) tetap kamu bayar. Lapak POS: Absensi (Upgrade, {2}) menghentikannya.", Type1218_G.Method11627_A(P_1), Type1077_y.Method10139_A(P_0.Method11655_E(P_1)), Type1077_y.Method10139_A(num));
		}
		return Type870_c.Method6859_A("{0} belum datang dan tidak memberi kabar. Gajinya hari ini ({1}) tetap kamu bayar penuh. Lapak POS: Absensi (menu Upgrade, tab Toko, {2}) menghentikan telat dan bolos.", Type1218_G.Method11627_A(P_1), Type1077_y.Method10139_A(P_0.Method11655_E(P_1)), Type1077_y.Method10139_A(num));
	}

	private static bool Method15470_A(Type1218_G P_0)
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c("absensi");
		string text;
		if (type1095_e != null)
		{
			return P_0.Method12247_A(type1095_e, out text);
		}
		return false;
	}

	public static void Method15471_A()
	{
		if (Type841_x.State != null && Type841_x.Sim != null)
		{
			Type841_x.State.Method6805_A("absen_hint_done");
			if (Type841_x.Sim.AbsenNotice && !Type841_x.Sim.HasAbsensi && Method15470_A(Type841_x.Sim))
			{
				Type841_x.State.Method6805_A("absen_upgrade_arrow");
			}
		}
	}

	public static void Method15473_a()
	{
		if (Type841_x.State != null && Type841_x.State.Method6804_B("absen_upgrade_arrow"))
		{
			Type841_x.State.Method6805_A("absen_upgrade_arrow", false);
		}
	}

	public static void Method15477_B()
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("absen_opened");
		}
	}

	private static string Method15478_a(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static string Method15481_a(Type1218_G P_0)
	{
		if (P_0.TroubleId == null)
		{
			return Type870_c.Method6855_b("sekarang");
		}
		return Type870_c.Method6855_b("besok");
	}

	public static string Method15482_B(Type1218_G P_0)
	{
		if (!P_0.AbsenNotice)
		{
			return Type870_c.Method6859_A("Mulai {0} tidak ada lagi yang telat atau bolos tanpa kabar. Yang perlu izin mengajukannya lewat kartu di toko. Slip mingguan ada di {1}, {2}.", Method15481_a(P_0), Method15478_a(Type870_c.Method6855_b("Menu")), Method15478_a(Type870_c.Method6855_b("Penggajian")));
		}
		return Type870_c.Method6859_A("Mulai {0} tidak ada lagi yang telat atau bolos tanpa kabar. Kalau ada yang perlu izin, kartunya datang sekitar jam 15:00 untuk besok: kamu {1} (ia tidak masuk dan tidak digaji) atau {2} (ia masuk, tapi murung). Slip mingguan ada di {3}, {4}.", Method15481_a(P_0), Method15478_a(Type870_c.Method6855_b("setujui")), Method15478_a(Type870_c.Method6855_b("tolak")), Method15478_a(Type870_c.Method6855_b("Menu")), Method15478_a(Type870_c.Method6855_b("Penggajian")));
	}

	public static void Method15484_b()
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("absen_tour_done");
			field15097_d = Method15482_B(Type841_x.Sim);
			field15096_A = Type841_x.State;
		}
	}

	public static void Method15485_C()
	{
		Type841_x.State?.Method6805_A("absen_tour_done");
		Method15486_c();
	}

	public static void Method15486_c()
	{
		field15097_d = null;
		field15096_A = null;
	}
}
