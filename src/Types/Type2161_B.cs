using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_d;

public static class Type2161_B
{
	public enum Step
	{
		None,
		Open,
		Menu,
		Page,
		Data
	}

	public const string field17659_A = "trx_hint_done";

	public const string field17660_a = "trx_upgrade_arrow";

	public const string field17661_B = "trx_data_done";

	public const string field17662_b = "trx_opened";

	public const string field17663_C = "trx_tour_done";

	public const string field17664_c = "trx_qris";

	public static readonly string field17665_D = Type870_c.Method6860_d("Pelanggan Mau Bayar QRIS");

	private static Type867_b field17666_A;

	private static string field17667_d;

	public static bool Enabled => Type1963_P.Enabled;

	private static bool Live
	{
		get
		{
			if (Enabled && Type841_x.State != null)
			{
				return Type841_x.Sim != null;
			}
			return false;
		}
	}

	public static bool HintPending
	{
		get
		{
			if (Live)
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && !sim.HasTransaksi && !Type841_x.State.Method6804_B("trx_hint_done"))
				{
					Type1348_L trx = Type841_x.State.Trx;
					if (trx != null)
					{
						return trx.QrisRefused > 0;
					}
					return false;
				}
			}
			return false;
		}
	}

	public static bool HintValid
	{
		get
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null)
			{
				return !sim.HasTransaksi;
			}
			return false;
		}
	}

	public static bool UpgradePending
	{
		get
		{
			if (Live && Type841_x.State.Method6804_B("trx_upgrade_arrow"))
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && !sim.HasTransaksi)
				{
					return Method18373_a(sim);
				}
			}
			return false;
		}
	}

	public static bool DataPending
	{
		get
		{
			if (Live && Type841_x.Sim.HasTransaksi)
			{
				return !Type841_x.State.Method6804_B("trx_data_done");
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			if (Live && Type841_x.Sim.HasTransaksi && !Type841_x.State.Method6804_B("trx_tour_done"))
			{
				if (!Type841_x.State.Method6804_B("trx_data_done"))
				{
					Type1348_L trx = Type841_x.State.Trx;
					if (trx != null)
					{
						return trx.Sold > 0;
					}
					return false;
				}
				return true;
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
				return !Type841_x.State.Method6804_B("trx_opened");
			}
			return false;
		}
	}

	public static string OutroText => Type870_c.Method6859_A("Semua pembayaran tercatat di sini. Saldo paket data diisi di {0}.", Method18384_A(Type870_c.Method6855_b("Stok Part")));

	public static string Outro
	{
		get
		{
			if (field17667_d == null || field17666_A == null || field17666_A != Type841_x.State)
			{
				return null;
			}
			return field17667_d;
		}
	}

	public static string Method18372_A(Type1218_G P_0)
	{
		if (!P_0.Diff.TrxNotice)
		{
			return Type870_c.Method6855_b("Ada pelanggan yang mau bayar QRIS, toko hanya terima tunai. Lapak POS: Transaksi di menu Upgrade menerimanya.");
		}
		long num = P_0.Method12362_c(Type1082_a.Method10208_c("transaksi"));
		return Type870_c.Method6859_A("Ada pelanggan mau bayar QRIS, tapi toko hanya terima tunai: bintangnya turun setengah dan tip hilang. Lapak POS: Transaksi (menu Upgrade, tab Toko, {0}) menerima QRIS dan menjual paket data.", Type1077_y.Method10139_A(num));
	}

	private static bool Method18373_a(Type1218_G P_0)
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c("transaksi");
		string text;
		if (type1095_e != null)
		{
			return P_0.Method12247_A(type1095_e, out text);
		}
		return false;
	}

	public static void Method18374_A()
	{
		if (Type841_x.State != null && Type841_x.Sim != null)
		{
			Type841_x.State.Method6805_A("trx_hint_done");
			if (Type841_x.Sim.Diff.TrxNotice && !Type841_x.Sim.HasTransaksi && Method18373_a(Type841_x.Sim))
			{
				Type841_x.State.Method6805_A("trx_upgrade_arrow");
			}
		}
	}

	public static void Method18376_a()
	{
		if (Type841_x.State != null && Type841_x.State.Method6804_B("trx_upgrade_arrow"))
		{
			Type841_x.State.Method6805_A("trx_upgrade_arrow", false);
		}
	}

	public static int Method18378_A(Type1218_G P_0, Type1340_h P_1)
	{
		if (P_0 == null || P_1 == null)
		{
			return -1;
		}
		Type1343_J[] array = P_0.Method12416_A(P_1);
		int need = P_1.Need;
		if (need < 0 || need >= array.Length || !array[need].field13156_A)
		{
			return -1;
		}
		return need;
	}

	public static void Method18379_B()
	{
		if (DataPending)
		{
			Type841_x.State.Method6805_A("trx_data_done");
		}
	}

	public static void Method18380_b()
	{
		Type841_x.State?.Method6805_A("trx_data_done");
	}

	public static void Method18383_C()
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("trx_opened");
		}
	}

	private static string Method18384_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	public static string Method18385_A(Type1218_G P_0, Type1340_h P_1, int P_2)
	{
		string text = Method18384_A(Type870_c.Method6855_b(Type1339_H.field13139_A[P_2]));
		Type1099_G diff = P_0.Diff;
		if (!diff.TrxClue)
		{
			return Type870_c.Method6859_A("Yang pas untuk pembeli ini: {0}.", text);
		}
		string text2 = Type870_c.Method6855_b(Type1339_H.field13143_B[P_2]);
		if (!diff.TrxSuggest)
		{
			return Type870_c.Method6859_A("{0} {1} {2}. Lain kali baca petunjuk di ucapannya: paket yang terlalu besar ia tolak.", text2, Type1963_P.Click, text);
		}
		return Type870_c.Method6859_A("{0} {1} {2}: paket yang pas selalu bertanda {3}.", text2, Type1963_P.Click, text, Method18384_A(Type870_c.Method6855_b("Saran")));
	}

	public static string Method18386_B(Type1218_G P_0)
	{
		if (!P_0.Diff.TrxNotice)
		{
			return Type870_c.Method6859_A("Catatan transaksi ada di {0}.", Method18384_A(Type870_c.Method6855_b("Menu")));
		}
		return Type870_c.Method6859_A("Tiap pembayaran dan paket data yang terjual dicatat. Catatannya ada di {0}.", Method18384_A(Type870_c.Method6855_b("Menu")));
	}

	public static string Method18387_b(Type1218_G P_0)
	{
		if (!P_0.Diff.TrxNotice)
		{
			return Type870_c.Method6859_A("Buka {0}.", Method18384_A(Type870_c.Method6855_b("Transaksi")));
		}
		return Type870_c.Method6859_A("{0}: pembayaran servis dan paket data, hari ini dan kemarin.", Method18384_A(Type870_c.Method6855_b("Transaksi")));
	}

	public static void Method18390_c()
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("trx_tour_done");
			field17667_d = OutroText;
			field17666_A = Type841_x.State;
		}
	}

	public static void Method18391_D()
	{
		Type841_x.State?.Method6805_A("trx_tour_done");
		Method18392_d();
	}

	public static void Method18392_d()
	{
		field17667_d = null;
		field17666_A = null;
	}
}
