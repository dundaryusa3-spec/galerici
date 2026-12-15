using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;

namespace Recovered_b;

public static class Type1116_l
{

	public const string field11602_A = "Klub Antika";

	public const string field11603_a = "k_klub";

	public const string field11604_B = "lastri";

	public const double field11605_A = 0.5;

	public const int field11606_A = 5;

	public const double field11607_a = 0.03;

	public const double field11608_B = 0.1;

	public const double field11609_b = 1.25;

	public const int field11610_a = 5;

	public const double field11611_C = 0.15;

	public const int field11612_B = 600;

	public const int field11613_b = 9;

	public static readonly Type1113_K[] field11614_A = new Type1113_K[3]
	{
		new Type1113_K
		{
			Id = "gofur",
			Name = "Pak Gofur",
			Role = Type870_c.Method6860_d("pensiunan penyiar radio"),
			Model = "res://assets/models/chars/char_gofur.glb",
			Seed = 7411,
			Taste = new string[2] { "r_transistor", "r_tape" },
			Focus = "asli",
			Ask = Type870_c.Method6860_d("Saya cari {0} yang dalamnya masih asli. Suaranya lain, Mas."),
			Sold = new string[3]
			{
				Type870_c.Method6860_d("Ia mengangkat {0} itu dengan dua tangan, memutar tombolnya pelan-pelan, lalu tersenyum sendiri."),
				Type870_c.Method6860_d("\"Dulu suara saya keluar dari kotak seperti ini tiap pagi. Sekarang gantian saya yang mendengarkan.\""),
				Type870_c.Method6860_d("\"Saya taruh di ruang tengah, di sebelah piala lomba baca berita. Terima kasih, Mas Raka.\"")
			},
			Ordered = Type870_c.Method6860_d("\"Baik, saya tunggu. {1} hari lagi saya mampir. Jangan diganti macam-macam dalamnya, ya.\""),
			Refused = Type870_c.Method6860_d("\"Bagus, Mas, tapi bukan ini yang saya cari.\"")
		},
		new Type1113_K
		{
			Id = "lastri",
			Name = "Bu Lastri",
			Role = Type870_c.Method6860_d("pemilik kafe lawas"),
			Model = "res://assets/models/chars/char_lastri.glb",
			Seed = 7412,
			Taste = new string[3] { "r_tv", "r_tape", "r_kipas" },
			Focus = "fungsi",
			Ask = Type870_c.Method6860_d("Saya butuh {0} untuk kafe. Harus benar-benar nyala, tiap hari, dari buka sampai tutup."),
			Sold = new string[3]
			{
				Type870_c.Method6860_d("Ia menyalakan {0} itu, menunggu sebentar, lalu mengangguk puas."),
				Type870_c.Method6860_d("\"Ini saya pasang di pojok dekat jendela. Pelanggan saya suka berfoto di sana.\""),
				Type870_c.Method6860_d("\"Kalau mampir ke kafe, kopi pertama saya yang traktir.\"")
			},
			Ordered = Type870_c.Method6860_d("\"Oke, saya catat. {1} hari lagi saya ke sini. Yang penting nyalanya, ya.\""),
			Refused = Type870_c.Method6860_d("\"Hmm, belum bisa saya pajang di kafe yang ini.\"")
		},
		new Type1113_K
		{
			Id = "windut",
			Name = "Windut",
			Role = Type870_c.Method6860_d("kolektor gim dan barang 80-an"),
			Model = "res://assets/models/chars/char_windut.glb",
			Seed = 7413,
			Taste = new string[3] { "r_tape", "r_tv", "r_konsol" },
			Focus = "mulus",
			Ask = Type870_c.Method6860_d("Gue cari {0} yang mulus, Bang. Yang kayak baru keluar dari dus."),
			Sold = new string[3]
			{
				Type870_c.Method6860_d("Ia memutar {0} itu di bawah lampu, mencari baret, dan tidak menemukan satu pun."),
				Type870_c.Method6860_d("\"Gila, ini sih kayak baru dibeli kemarin. Masuk lemari kaca, paling depan.\""),
				Type870_c.Method6860_d("\"Nanti gue kabarin anak-anak klub. Toko lo bakal ramai, Bang.\"")
			},
			Ordered = Type870_c.Method6860_d("\"Sip. {1} hari lagi gue balik. Ingat, yang mulus.\""),
			Refused = Type870_c.Method6860_d("\"Wah, bukan yang ini, Bang.\"")
		}
	};

	public static readonly (string Key, string Words, string Meaning)[] field11615_A = new(string, string, string)[6]
	{
		("asli100", Method10811_A(100), Type870_c.Method6860_d("Keaslian 100")),
		("asli85", Method10811_A(85), Type870_c.Method6860_d("Keaslian 85 ke atas")),
		("fungsi90", Method10812_a(90), Type870_c.Method6860_d("Fungsi 90 ke atas")),
		("fungsi85", Method10812_a(85), Type870_c.Method6860_d("Fungsi 85 ke atas")),
		("cond2", Method10813_B(2), Type870_c.Method6860_d("rupa Mulus")),
		("cond1", Method10813_B(1), Type870_c.Method6860_d("rupa Lecet atau Mulus"))
	};

	public static Type1113_K Method10809_A(string P_0)
	{
		return field11614_A.FirstOrDefault((Type1113_K type1113_K) => type1113_K.Id == P_0);
	}

	public static int Method10810_A(Type1160_T P_0)
	{
		if (P_0 != null)
		{
			return Math.Max(40, 100 - 15 * P_0.Layers.Count((string[] source) => source.Any((string text) => Type1161_t.Method11170_a(text)?.Kind != null)));
		}
		return 100;
	}

	public static string Method10811_A(int P_0)
	{
		if (P_0 < 100)
		{
			if (P_0 <= 0)
			{
				return null;
			}
			return Type870_c.Method6860_d("boleh satu komponen pengganti, tidak lebih");
		}
		return Type870_c.Method6860_d("harus asli luar dalam");
	}

	public static string Method10812_a(int P_0)
	{
		if (P_0 < 90)
		{
			if (P_0 <= 0)
			{
				return null;
			}
			return Type870_c.Method6860_d("nyalanya harus bagus");
		}
		return Type870_c.Method6860_d("yang penting nyala sempurna");
	}

	public static string Method10813_B(int P_0)
	{
		if (P_0 < 2)
		{
			if (P_0 != 1)
			{
				return null;
			}
			return Type870_c.Method6860_d("jangan yang kusam");
		}
		return Type870_c.Method6860_d("harus mulus seperti baru");
	}

	public static IEnumerable<string> Method10814_A(Type1114_k P_0)
	{
		if (P_0 != null)
		{
			if (P_0.MinAsli >= 100)
			{
				yield return "asli100";
			}
			else if (P_0.MinAsli > 0)
			{
				yield return "asli85";
			}
			if (P_0.MinFungsi >= 90)
			{
				yield return "fungsi90";
			}
			else if (P_0.MinFungsi > 0)
			{
				yield return "fungsi85";
			}
			if (P_0.MinCond >= 2)
			{
				yield return "cond2";
			}
			else if (P_0.MinCond == 1)
			{
				yield return "cond1";
			}
		}
	}
}
