using System.Collections.Generic;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_D;

public static class Type1687_D
{
	public const string field15126_A = "assign_tour_done";

	public static bool field15127_A;

	private static Type867_b field15128_A;

	private static string field15129_a;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field15127_A)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			if (Enabled && Type841_x.State != null && !Type841_x.State.Method6804_B("assign_tour_done"))
			{
				return Type841_x.Sim?.AnyTech ?? false;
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

	public static string Outro
	{
		get
		{
			if (field15129_a == null || field15128_A == null || field15128_A != Type841_x.State)
			{
				return null;
			}
			return field15129_a;
		}
	}

	private static string Method15525_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	public static bool Method15526_A(Type1218_G P_0, Type863_A P_1)
	{
		if (P_0 == null || P_1 == null || P_1.State != TicketState.Queued || P_1.ByAssistant)
		{
			return false;
		}
		foreach (Type1198_z hiredTech in P_0.HiredTechs)
		{
			if (P_0.Method12396_b(hiredTech, P_1).Can)
			{
				return true;
			}
		}
		return false;
	}

	public static bool Method15527_A(Type863_A P_0)
	{
		if (P_0 != null)
		{
			if (!P_0.Rush)
			{
				if (P_0.WaitInShop)
				{
					return Type2049_R.Method17843_A(P_0) != null;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static Type1198_z Method15528_A(Type1218_G P_0, Type863_A P_1, out Type1218_G.Type1220_a P_2, out bool P_3)
	{
		Type1198_z type1198_z = null;
		P_2 = default(Type1218_G.Type1220_a);
		bool flag = Method15527_A(P_1);
		bool flag2 = false;
		foreach (Type1198_z hiredTech in P_0.HiredTechs)
		{
			Type1218_G.Type1220_a type1220_a = P_0.Method12396_b(hiredTech, P_1);
			if (type1220_a.Can && type1220_a.Over <= 0)
			{
				flag2 = true;
				if ((!flag || P_0.Method12382_i(hiredTech) == null) && (type1198_z == null || ((type1220_a.Specialist != P_2.Specialist) ? type1220_a.Specialist : ((!Mathf.IsEqualApprox(type1220_a.Quality, P_2.Quality)) ? (type1220_a.Quality > P_2.Quality) : (type1220_a.Minutes < P_2.Minutes)))))
				{
					type1198_z = hiredTech;
					P_2 = type1220_a;
				}
			}
		}
		P_3 = type1198_z == null && flag2;
		return type1198_z;
	}

	public static Type863_A Method15529_A(Type1218_G P_0, IEnumerable<Type863_A> P_1)
	{
		if (P_0 == null || P_1 == null)
		{
			return null;
		}
		Type863_A result = null;
		int num = -1;
		foreach (Type863_A item in P_1)
		{
			if (Method15526_A(P_0, item))
			{
				int num2 = ((!Method15527_A(item)) ? 16 : 0) + ((P_0.Method12385_u(item) == null) ? 8 : 0);
				Type1218_G.Type1220_a type1220_a;
				bool flag;
				Type1198_z type1198_z = Method15528_A(P_0, item, out type1220_a, out flag);
				if (type1198_z != null)
				{
					num2 += 32 + (type1220_a.Specialist ? 4 : 0) + ((P_0.Method12382_i(type1198_z) == null) ? 2 : 0) + ((!type1220_a.WaitsForParts) ? 1 : 0);
				}
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public static string Method15530_a(Type863_A P_0)
	{
		return Type870_c.Method6859_A("{0} Tombol bergambar orang di tiap nota menentukan siapa yang mengerjakannya. {1} tombol itu di nota {2}.", Method15525_A(Type870_c.Method6855_b("Bagi tugas ke teknisi.")), Click, Method15525_A(Type1077_y.Method10145_A(P_0.No)));
	}

	public static string Method15531_A(Type1218_G P_0, Type863_A P_1, Type1198_z P_2, Type1218_G.Type1220_a P_3, bool P_4 = false)
	{
		string text = P_1.Device?.Short ?? P_1.Device?.Name;
		text = ((text != null) ? Type870_c.Method6855_b(text) : Type870_c.Method6855_b("servisan"));
		if (P_2 == null && P_4)
		{
			if (!P_1.Rush)
			{
				return Type870_c.Method6859_A("Tiap baris satu pilihan. {0} ini ditunggu pemiliknya dan teknisi yang sanggup masih sibuk: jawabannya {1}. {2} barisnya, lalu kerjakan sendiri.", text, Method15525_A(Type870_c.Method6855_b("Saya")), Click);
			}
			return Type870_c.Method6859_A("Tiap baris satu pilihan. {0} ini servis kilat dan teknisi yang sanggup masih sibuk: jawabannya {1}. {2} barisnya, lalu kerjakan sendiri.", text, Method15525_A(Type870_c.Method6855_b("Saya")), Click);
		}
		if (P_2 == null)
		{
			return Type870_c.Method6859_A("Tiap baris satu pilihan. {0} ini di atas kemampuan teknisimu (tanda merah): jawabannya {1}. {2} barisnya, lalu kerjakan sendiri.", text, Method15525_A(Type870_c.Method6855_b("Saya")), Click);
		}
		string text2 = (P_3.Specialist ? Type870_c.Method6855_b("ia spesialisnya, hasilnya paling bagus") : Type870_c.Method6855_b("servisan ini masih dalam kemampuannya"));
		string text3 = (P_3.WaitsForParts ? Type870_c.Method6855_b(" Ia mulai begitu part-nya lengkap di laci.") : ((P_0.Method12382_i(P_2) != null) ? Type870_c.Method6855_b(" Ia mengerjakannya sesudah servisannya yang sekarang.") : ""));
		return Type870_c.Method6859_A("Tiap baris satu pilihan. Untuk {0} ini jawabannya {1}: {2}. {3} barisnya.", text, Method15525_A(P_2.Name), text2, Click) + text3;
	}

	public static string Method15532_a(Type1218_G P_0, Type863_A P_1)
	{
		string text = Method15525_A(Type1077_y.Method10145_A(P_1.No));
		string text2 = Type870_c.Method6855_b("Petugas bisa diganti kapan saja lewat tombol yang sama.");
		string text3 = P_0.Method12385_u(P_1);
		if (text3 == null)
		{
			Type1218_G.Type1220_a type1220_a;
			bool flag2;
			bool flag = Method15528_A(P_0, P_1, out type1220_a, out flag2) != null || flag2;
			string text4 = (P_1.Rush ? Type870_c.Method6855_b("servis kilat tidak diambil teknisi dengan sendirinya, jadi ia menunggu kamu") : ((!flag) ? Type870_c.Method6855_b("tidak ada teknisi yang sanggup, jadi ia menunggu kamu") : Type870_c.Method6855_b("teknisi yang kosong dan sanggup mengambilnya sendiri")));
			return Type870_c.Method6859_A("Nota {0} di {1}: {2}. {3}", text, Method15525_A(Type870_c.Method6855_b("Otomatis")), text4, text2);
		}
		if (text3 == "boss")
		{
			return Type870_c.Method6859_A("Beres: nota {0} khusus {1}, teknisi tidak akan menyentuhnya. {2}", text, Method15525_A(Type870_c.Method6861_a("petugas", "kamu")), text2);
		}
		return Type870_c.Method6859_A("Beres: nota {0} sekarang dipegang {1}, namanya tertulis di tombolnya. {2}", text, Method15525_A(Type1202_b.Method11531_A(text3).Name), text2);
	}

	public static void Method15534_B(Type863_A P_0)
	{
		if (Type841_x.State != null && Type841_x.Sim != null && P_0 != null)
		{
			Type841_x.State.Method6805_A("assign_tour_done");
			field15129_a = Method15532_a(Type841_x.Sim, P_0);
			field15128_A = Type841_x.State;
		}
	}

	public static void Method15535_A()
	{
		Type841_x.State?.Method6805_A("assign_tour_done");
		Method15536_a();
	}

	public static void Method15536_a()
	{
		field15129_a = null;
		field15128_A = null;
	}
}
