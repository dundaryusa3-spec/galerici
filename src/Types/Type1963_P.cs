using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_D;

public static class Type1963_P
{
	public enum Step
	{
		None,
		Buy,
		Open,
		SetMin,
		Order,
		Shop
	}

	public const string field16777_A = "pos_tour_done";

	public const string field16778_a = "pos_opened";

	public const string field16779_B = "stok_pintar";

	public const string field16780_b = "part_solder";

	public const int field16781_A = 3;

	public static bool field16782_A;

	public static readonly string field16783_C = Type870_c.Method6860_d("Stok Pintar");

	public static readonly string field16784_c = Type870_c.Method6860_d("Lapak POS: Stok Pintar sudah bisa dibeli di menu Upgrade, tab Toko. Ia menambah stok minimum per part dan peringatan sebelum part habis.");

	private static Type867_b field16785_A;

	private static string field16786_D;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field16782_A)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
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
				return !Type841_x.State.Method6804_B("pos_tour_done");
			}
			return false;
		}
	}

	public static bool BuyPending
	{
		get
		{
			if (!Running || Type841_x.Sim.HasSmartStock)
			{
				return false;
			}
			Type1095_e type1095_e = Type1082_a.Method10208_c("komputer");
			string text;
			if (type1095_e != null)
			{
				return Type841_x.Sim.Method12247_A(type1095_e, out text);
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
				return Type841_x.Sim.HasSmartStock;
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
				return !Type841_x.State.Method6804_B("pos_opened");
			}
			return false;
		}
	}

	public static string Click
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return Type870_c.Method6855_b("Klik");
			}
			return Type870_c.Method6855_b("Ketuk");
		}
	}

	public static string RestockWord => Type870_c.Method6855_b("Isi stok");

	public static string OpenLabel => Type870_c.Method6855_b("Buka Lapak POS");

	private static string Prefilled => Type870_c.Method6855_b("Stok minimum sudah diisi angka saran; ubah kapan saja lewat tombol − dan +. ");

	public static string Outro
	{
		get
		{
			if (field16786_D == null || field16785_A == null || field16785_A != Type841_x.State)
			{
				return null;
			}
			return field16786_D;
		}
	}

	public static void Method17313_A()
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("pos_opened");
		}
	}

	public static Step Method17314_A(bool P_0, out Type1091_D P_1, Type1091_D P_2 = null)
	{
		P_1 = null;
		if (!Running)
		{
			return Step.None;
		}
		Type1218_G sim = Type841_x.Sim;
		if (!sim.HasSmartStock)
		{
			if (!BuyPending)
			{
				return Step.None;
			}
			return Step.Buy;
		}
		if (!P_0)
		{
			if (!OpenPending)
			{
				return Step.None;
			}
			return Step.Open;
		}
		Type1091_D type1091_D = Method17315_A(sim);
		if (type1091_D != null)
		{
			P_1 = type1091_D;
			return Step.SetMin;
		}
		Type1091_D type1091_D2 = Method17316_A(sim, P_2);
		if (type1091_D2 != null)
		{
			P_1 = type1091_D2;
			return Step.Order;
		}
		return Step.None;
	}

	public static Type1091_D Method17315_A(Type1218_G P_0)
	{
		if (P_0 == null || !P_0.HasSmartStock)
		{
			return null;
		}
		Type1091_D type1091_D = null;
		foreach (Type1091_D item in P_0.Method12101_aM())
		{
			if (item.Id == "part_solder")
			{
				type1091_D = item;
			}
			else if (P_0.Method12105_Y(item.Id) > 0)
			{
				return null;
			}
		}
		if (type1091_D == null || P_0.Method12105_Y(type1091_D.Id) >= 3)
		{
			return null;
		}
		return type1091_D;
	}

	public static Type1091_D Method17316_A(Type1218_G P_0, Type1091_D P_1 = null)
	{
		if (P_0 == null || !P_0.HasSmartStock)
		{
			return null;
		}
		long field16794_A = P_0.State.Money;
		if (P_1 != null && P_0.Method12109_Z(P_1.Id) && field16794_A >= P_0.Method12113_aa(P_1.Id))
		{
			return P_1;
		}
		return P_0.Method12111_an().FirstOrDefault((Type1091_D type1091_D) => field16794_A >= P_0.Method12113_aa(type1091_D.Id));
	}

	private static string Method17319_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	public static string Method17322_A(Type1091_D P_0)
	{
		return Type870_c.Method6859_A("{0} adalah batas bawah stok sebuah part: di bawah angka itu ia ditandai menipis. {1} dipakai di banyak servis. Isi stok minimumnya {2}: {3} tombol {4} di barisnya.", Method17319_A(Type870_c.Method6855_b("Stok minimum")), Method17319_A(Type870_c.Method6855_b(P_0.Name)), Method17319_A(3.ToString()), Click.ToLowerInvariant(), Method17319_A("+"));
	}

	public static string Method17323_a(Type1091_D P_0)
	{
		return Type870_c.Method6859_A("Baris {0} tidak tampil di saringan ini. {1} {2} untuk melihat semua part.", Method17319_A(Type870_c.Method6855_b(P_0.Name)), Click, Method17319_A(Type870_c.Method6855_b("Semua")));
	}

	public static string Method17324_A(Type1218_G P_0, Type1091_D P_1, bool P_2)
	{
		int num = P_0.State.Method6802_A(P_1.Id);
		int num2 = P_0.Method12105_Y(P_1.Id);
		string text = ((num <= 0) ? Type870_c.Method6859_A("{0} habis, di bawah stok minimumnya ({1}). {2} tombol {3} di barisnya: jumlahnya sudah dihitung supaya stok kembali ke batas itu.", Method17319_A(Type870_c.Method6855_b(P_1.Name)), num2, Click, Method17319_A(RestockWord)) : Type870_c.Method6859_A("{0} tinggal {1}, di bawah stok minimumnya ({2}). {3} tombol {4} di barisnya: jumlahnya sudah dihitung supaya stok kembali ke batas itu.", Method17319_A(Type870_c.Method6855_b(P_1.Name)), num, num2, Click, Method17319_A(RestockWord)));
		return (P_2 ? Prefilled : "") + text + (P_0.PosBulkOrder ? Type870_c.Method6859_A(" {0} memesan semua yang menipis sekaligus.", Method17319_A(Type870_c.Method6855_b("Pesan Semua"))) : "");
	}

	public static string Method17325_A(Type1218_G P_0, bool P_1)
	{
		return (P_1 ? Prefilled : Type870_c.Method6855_b("Beres. ")) + (P_0.PosHudAlert ? Type870_c.Method6859_A("Begitu sebuah part turun di bawah stok minimumnya, tombol {0} di layar toko menampilkan angka peringatan dan muncul pemberitahuan.", Method17319_A("Lapak POS")) : Type870_c.Method6859_A("Di tingkat ini tidak ada peringatan di luar komputer: part yang menipis hanya terlihat di sini. Buka {0} sendiri sebelum stok habis.", Method17319_A("Lapak POS")));
	}

	public static void Method17327_A(bool P_0)
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("pos_tour_done");
			field16786_D = Method17325_A(Type841_x.Sim, P_0);
			field16785_A = Type841_x.State;
		}
	}

	public static void Method17328_a()
	{
		Type841_x.State?.Method6805_A("pos_tour_done");
		Method17329_B();
	}

	public static void Method17329_B()
	{
		field16786_D = null;
		field16785_A = null;
	}
}
