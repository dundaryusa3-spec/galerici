using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_D;

public static class Type1966_p
{
	public const string field16796_A = "pos_buy_done";

	public const string field16797_a = "pos_buy_opened";

	private static Type867_b field16798_A;

	private static ulong field16799_A;

	private static Type863_A field16800_A;

	private static Type1091_D field16801_A;

	private static int field16802_A;

	private static bool field16803_A;

	private static Type867_b field16804_a;

	private static string field16805_B;

	public static string OrderWord => Type870_c.Method6855_b("Pesan 1");

	private static bool Running
	{
		get
		{
			if (Type1963_P.Enabled && Type841_x.State != null && Type841_x.Sim != null)
			{
				return !Type841_x.State.Method6804_B("pos_buy_done");
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			if (!Running)
			{
				return false;
			}
			Method17336_a();
			if (!Type841_x.Sim.BuyHints)
			{
				return field16803_A;
			}
			return field16801_A != null;
		}
	}

	public static bool OpenPending
	{
		get
		{
			if (Pending)
			{
				return !Type841_x.State.Method6804_B("pos_buy_opened");
			}
			return false;
		}
	}

	public static bool NamesPart => Type841_x.Sim?.BuyHints ?? false;

	private static string OutroHints => Type870_c.Method6859_A("Beres. Part yang dipakai servisan di rak antrian selalu bertanda {0} dan berdiri di atas daftar ini. Selama masih ada yang kurang, tombol {1} di layar toko menampilkan tanda seru.", Method17343_A(Type870_c.Method6855_b("DIBUTUHKAN")), Method17343_A("Lapak POS"));

	public static string Outro
	{
		get
		{
			if (field16805_B == null || field16804_a == null || field16804_a != Type841_x.State)
			{
				return null;
			}
			return field16805_B;
		}
	}

	public static void Method17335_A()
	{
		field16798_A = null;
	}

	private static void Method17336_a()
	{
		Type867_b state = Type841_x.State;
		Type1218_G sim = Type841_x.Sim;
		ulong ticksMsec = Time.GetTicksMsec();
		if (field16798_A == state && ticksMsec - field16799_A < 200)
		{
			return;
		}
		field16798_A = state;
		field16799_A = ticksMsec;
		field16800_A = null;
		field16801_A = null;
		field16802_A = 0;
		field16803_A = false;
		if (state == null || sim == null)
		{
			return;
		}
		long money = state.Money;
		foreach (Type1218_G.Type1219_A item in sim.Method12104_aN())
		{
			if (item.Missing <= 0)
			{
				continue;
			}
			Type1091_D type1091_D = Type1082_a.Method10206_b(item.PartId);
			if (type1091_D != null && sim.Method12378_aN(type1091_D.Id))
			{
				field16803_A = true;
				if (field16801_A == null && money >= sim.Method12245_A(type1091_D.Id, false))
				{
					field16800_A = item.First;
					field16801_A = type1091_D;
					field16802_A = item.Missing;
				}
			}
		}
	}

	public static void Method17339_B()
	{
		if (Pending)
		{
			Type841_x.State.Method6805_A("pos_buy_opened");
			if (!NamesPart)
			{
				Type841_x.State.Method6805_A("pos_buy_done");
			}
			Method17335_A();
		}
	}

	public static void Method17340_b()
	{
		if (Running)
		{
			Type841_x.State.Method6805_A("pos_buy_opened");
			if (!NamesPart)
			{
				Type841_x.State.Method6805_A("pos_buy_done");
			}
			Method17335_A();
		}
	}

	public static bool Method17342_A(out Type863_A P_0, out Type1091_D P_1, out int P_2)
	{
		P_0 = null;
		P_1 = null;
		P_2 = 0;
		if (!Running || !NamesPart)
		{
			return false;
		}
		Method17335_A();
		Method17336_a();
		P_0 = field16800_A;
		P_1 = field16801_A;
		P_2 = field16802_A;
		return P_1 != null;
	}

	private static string Method17343_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	public static string Method17344_C()
	{
		return Type870_c.Method6859_A("{0} dan {1} selalu dari grosir. {2} {3} untuk melihatnya lagi.", Method17343_A(Type1963_P.RestockWord), Method17343_A(Type870_c.Method6855_b("Pesan Semua")), Type1963_P.Click, Method17343_A(Type870_c.Method6855_b("Grosir Resmi")));
	}

	public static string Method17345_A(Type863_A P_0, Type1091_D P_1, int P_2, bool P_3 = false)
	{
		string text = P_0?.Device?.Name;
		string text2 = ((text != null) ? Type870_c.Method6855_b(text) : Type870_c.Method6855_b("Servisan")) + ((P_0 != null) ? (" " + Type1077_y.Method10145_A(P_0.No)) : "");
		if (P_3)
		{
			return Type870_c.Method6859_A("{0} butuh {1}, di laci kurang {2}. {3} tombol {4} di barisnya: stoknya kembali ke batas minimum, dan barangnya langsung masuk ke Laci Part.", Method17343_A(text2), Method17343_A(Type870_c.Method6855_b(P_1.Name)), P_2, Type1963_P.Click, Method17343_A(Type1963_P.RestockWord));
		}
		string text3 = ((P_1.PackQty > 1) ? Type870_c.Method6859_A("1 pak berisi {0}", P_1.PackQty) : Type870_c.Method6855_b("1 biji"));
		return Type870_c.Method6859_A("{0} butuh {1}, di laci kurang {2}. {3} tombol {4} di barisnya ({5}): barangnya langsung masuk ke Laci Part.", Method17343_A(text2), Method17343_A(Type870_c.Method6855_b(P_1.Name)), P_2, Type1963_P.Click, Method17343_A(OrderWord), text3);
	}

	public static string Method17346_A(Type1091_D P_0)
	{
		return Type1963_P.Method17323_a(P_0);
	}

	public static void Method17349_c()
	{
		if (Running)
		{
			Type841_x.State.Method6805_A("pos_buy_done");
			field16805_B = OutroHints;
			field16804_a = Type841_x.State;
			Method17335_A();
		}
	}

	public static void Method17350_D()
	{
		Type841_x.State?.Method6805_A("pos_buy_done");
		Method17351_d();
		Method17335_A();
	}

	public static void Method17351_d()
	{
		field16805_B = null;
		field16804_a = null;
	}
}
