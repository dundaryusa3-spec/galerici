using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_d;

public static class Type2155_a
{
	public enum Step
	{
		None,
		Course,
		Promote
	}

	public const string field17645_A = "rank_tour_done";

	public static bool field17646_A;

	private static Type867_b field17647_A;

	private static string field17648_a;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field17646_A)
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
				return !Type841_x.State.Method6804_B("rank_tour_done");
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			Step step;
			return Method18340_A(out step) != null;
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
			if (field17648_a == null || field17647_A == null || field17647_A != Type841_x.State)
			{
				return null;
			}
			return field17648_a;
		}
	}

	public static Type1198_z Method18340_A(out Step P_0)
	{
		P_0 = Step.None;
		if (!Running)
		{
			return null;
		}
		Type1218_G sim = Type841_x.Sim;
		foreach (Type1198_z hiredTech in sim.HiredTechs)
		{
			if (sim.Method12338_G(hiredTech) && sim.Method12333_A(hiredTech, out var _))
			{
				P_0 = Step.Promote;
				return hiredTech;
			}
		}
		foreach (Type1198_z hiredTech2 in sim.HiredTechs)
		{
			if (sim.Method12338_G(hiredTech2) && sim.Method12330_E(hiredTech2) && sim.Method12319_b(hiredTech2).Skills.Count == 0 && !sim.Method12336_F(hiredTech2) && sim.Method12339_g(hiredTech2).Any())
			{
				P_0 = Step.Course;
				return hiredTech2;
			}
		}
		return null;
	}

	private static string Method18343_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	public static bool Method18344_A(Type1218_G P_0, Type1198_z P_1, out string P_2)
	{
		long num = P_0.Method12332_e(P_1) - P_0.Method12326_D(P_1);
		object obj;
		if (P_0.State.History.Count <= 0)
		{
			obj = null;
		}
		else
		{
			List<Type866_B> history = P_0.State.History;
			obj = history[history.Count - 1];
		}
		Type866_B type866_B = (Type866_B)obj;
		if (type866_B == null)
		{
			bool flag = P_0.State.Money >= num * 10;
			P_2 = (flag ? Type870_c.Method6859_A("uangmu {0}, tambahan gajinya {1} per hari masih ringan", Type1077_y.Method10139_A(P_0.State.Money), Type1077_y.Method10139_A(num)) : Type870_c.Method6859_A("uangmu {0} belum longgar untuk tambahan {1} per hari", Type1077_y.Method10139_A(P_0.State.Money), Type1077_y.Method10139_A(num)));
			return flag;
		}
		bool flag2 = type866_B.Net >= num * 3;
		string text = ((type866_B.Net >= 0) ? Type870_c.Method6859_A("laba kemarin {0}", Type1077_y.Method10139_A(type866_B.Net)) : Type870_c.Method6855_b("kemarin toko rugi"));
		P_2 = (flag2 ? Type870_c.Method6859_A("{0}, tambahan gajinya {1} per hari masih tertutup", text, Type1077_y.Method10139_A(num)) : Type870_c.Method6859_A("{0}, belum longgar untuk tambahan {1} per hari", text, Type1077_y.Method10139_A(num)));
		return flag2;
	}

	public static int Method18345_A(Type1218_G P_0, Type1198_z P_1)
	{
		int num = P_0.Method12321_c(P_1);
		if (P_0.Method12330_E(P_1))
		{
			num = Math.Min(P_1.MaxRank, num + 1);
		}
		return Type1200_a.Method11506_A(num).MaxDifficulty;
	}

	public static int Method18346_a(string P_0)
	{
		return (from type1090_c in Type1082_a.field11244_A
			where type1090_c.DeviceId == P_0
			select type1090_c.Difficulty).DefaultIfEmpty(1).Min();
	}

	public static string Method18347_a(Type1218_G P_0, Type1198_z P_1, out string P_2)
	{
		string text = null;
		string text2 = null;
		float num = float.MinValue;
		int num2 = 0;
		int field17656_A = Method18345_A(P_0, P_1);
		bool flag = false;
		foreach (string field17657_A in P_0.Method12339_g(P_1))
		{
			if (!P_0.Method12341_A(P_1, field17657_A, out var text3))
			{
				if (text2 == null)
				{
					text2 = text3;
				}
				continue;
			}
			bool flag2 = Method18346_a(field17657_A) <= field17656_A;
			int num3 = P_0.State.Tickets.Count(delegate(Type863_A type863_A)
			{
				bool flag3 = type863_A.DeviceId == field17657_A;
				if (flag3)
				{
					TicketState state = type863_A.State;
					bool flag4 = (uint)(state - 1) <= 1u;
					flag3 = flag4;
				}
				return flag3 && (type863_A.Fault?.Difficulty ?? 9) <= field17656_A;
			});
			float num4 = (flag2 ? 1000f : 0f) + (float)num3 * 10f + (Type1082_a.Method10204_a(field17657_A)?.Weight ?? 0f);
			if (num4 > num)
			{
				num = num4;
				text = field17657_A;
				num2 = num3;
				flag = flag2;
			}
		}
		P_2 = ((text == null) ? (text2 ?? Type870_c.Method6855_b("tidak ada kursus yang bisa diambil")) : ((num2 > 0) ? Type870_c.Method6859_A("{0} servisan {1} di rak sekarang akan sanggup ia kerjakan", num2, Type1202_b.Method11534_B(text)) : (flag ? Type870_c.Method6855_b("perangkat itu sering datang ke tokomu dan ada servisannya yang sanggup ia kerjakan") : Type870_c.Method6855_b("perangkat itu yang paling sering datang (servisannya baru sanggup ia kerjakan di pangkat yang lebih tinggi)"))));
		return text;
	}

	public static string Method18348_A(Type1218_G P_0, Type1198_z P_1, Step P_2)
	{
		if (P_2 != Step.Course)
		{
			return Type870_c.Method6859_A("{0} siap naik pangkat: jam terbangnya penuh. Pangkat lebih tinggi berarti servisan lebih sulit dan hasil lebih rapi, dengan gaji lebih besar. {1} {2} di kartunya.", Method18343_A(P_1.Name), Click, Method18343_A(Type870_c.Method6855_b("Naik pangkat")));
		}
		return Type870_c.Method6859_A("Jam terbang {0} sudah penuh, tapi ia belum punya keahlian: pangkat hanya berlaku untuk perangkat yang ia kuasai. {1} {2} di kartunya.", Method18343_A(P_1.Name), Click, Method18343_A(Type870_c.Method6855_b("Kursus")));
	}

	public static string Method18349_A(Type1198_z P_0)
	{
		return Type870_c.Method6859_A("{0} menunggu di tab {1}: jam terbangnya penuh. {2} tab itu.", Method18343_A(P_0.Name), Method18343_A(Type870_c.Method6855_b("Staf")), Click);
	}

	public static string Method18350_A(Type1218_G P_0, Type1198_z P_1, out bool P_2)
	{
		P_2 = Method18344_A(P_0, P_1, out var text);
		if (!P_2)
		{
			return Type870_c.Method6859_A("Tabel ini isi kenaikannya. Jawabannya {0}: {1}. Tombolnya tetap ada di kartunya, dan jam terbangnya tidak hilang.", Method18343_A(Type870_c.Method6855_b("Nanti saja")), text);
		}
		return Type870_c.Method6859_A("Tabel ini isi kenaikannya. Jawabannya {0}: {1}. Ingat, gaji tidak bisa turun lagi.", Method18343_A(Type870_c.Method6855_b("Naikkan pangkat")), text);
	}

	public static string Method18351_B(Type1218_G P_0, Type1198_z P_1, out string P_2)
	{
		P_2 = Method18347_a(P_0, P_1, out var text);
		if (P_2 == null)
		{
			return Type870_c.Method6859_A("Kursus memberi {0} satu keahlian, tapi sekarang belum bisa: {1}. Tutup dulu dan kembali lagi nanti.", P_1.Name, Method18352_B(text));
		}
		return Type870_c.Method6859_A("Tiap baris satu perangkat. Jawabannya {0}: {1}. {2} {3} di barisnya. Besok {4} tidak masuk, lusa ia kembali.", Method18343_A(Type870_c.Method6855_b(Type1082_a.Method10204_a(P_2)?.Short ?? P_2)), text, Click, Method18343_A(Type870_c.Method6855_b("Daftar")), P_1.Name);
	}

	private static string Method18352_B(string P_0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			return char.ToLowerInvariant(P_0[0]) + P_0.Substring(1);
		}
		return P_0;
	}

	private static void Method18354_b(string P_0)
	{
		field17648_a = P_0;
		field17647_A = Type841_x.State;
	}

	public static void Method18355_a(Type1198_z P_0)
	{
		if (Type841_x.State != null && Type841_x.Sim != null && P_0 != null)
		{
			Type841_x.State.Method6805_A("rank_tour_done");
			Type1218_G sim = Type841_x.Sim;
			Type1201_B type1201_B = sim.Method12319_b(P_0);
			int num = sim.Method12329_d(P_0);
			string text = ((num > 0) ? Type870_c.Method6859_A("Pangkat berikutnya butuh {0} jam terbang.", num) : Type870_c.Method6855_b("Itu pangkat tertingginya."));
			Method18354_b(Type870_c.Method6859_A("Beres: {0} kini {1}, gajinya {2} per hari. {3}", Method18343_A(P_0.Name), Method18343_A(Type870_c.Method6855_b(Type1200_a.Method11506_A(type1201_B.Rank).Name)), Type1077_y.Method10139_A(sim.Method12326_D(P_0)), text));
		}
	}

	public static void Method18356_B(Type1198_z P_0)
	{
		if (Type841_x.State != null && P_0 != null)
		{
			Type841_x.State.Method6805_A("rank_tour_done");
			Method18354_b(Type870_c.Method6859_A("Baik, {0} belum naik. Jam terbangnya tidak hilang: tombol {1} tetap ada di kartunya.", Method18343_A(P_0.Name), Method18343_A(Type870_c.Method6855_b("Naik pangkat"))));
		}
	}

	public static void Method18357_A(Type1198_z P_0, string P_1)
	{
		if (Type841_x.State != null && P_0 != null)
		{
			Method18354_b(Type870_c.Method6859_A("Beres: besok {0} kursus {1} dan tidak masuk, lusa ia kembali. Sesudah itu ia bisa naik pangkat.", Method18343_A(P_0.Name), Method18343_A(Type1202_b.Method11534_B(P_1))));
		}
	}

	public static void Method18358_A()
	{
		Type841_x.State?.Method6805_A("rank_tour_done");
		Method18359_a();
	}

	public static void Method18359_a()
	{
		field17648_a = null;
		field17647_A = null;
	}
}
