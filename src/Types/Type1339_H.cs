using System;
using Recovered_B;
using Recovered_b;

namespace Recovered_c;

public static class Type1339_H
{
	public const int field13135_A = 0;

	public const int field13136_a = 1;

	public const int field13137_B = 2;

	public const int field13138_b = 3;

	public static readonly string[] field13139_A = new string[3]
	{
		Type870_c.Method6860_d("Harian"),
		Type870_c.Method6860_d("Mingguan"),
		Type870_c.Method6860_d("Bulanan")
	};

	public static readonly string[] field13140_a = new string[3] { "3 GB", "12 GB", "30 GB" };

	public static readonly Type1338_g[] field13141_A = new Type1338_g[4]
	{
		new Type1338_g
		{
			Id = "telbomcell",
			Name = "Telbomcell",
			Color = "#0E8C7A",
			Weight = 40,
			YoungWeight = 30,
			Packs = Method13403_A(22000L, 17000L, 55000L, 46000L, 110000L, 94000L)
		},
		new Type1338_g
		{
			Id = "xcell",
			Name = "X-Cell",
			Color = "#C9661A",
			Weight = 25,
			YoungWeight = 20,
			Packs = Method13403_A(20000L, 16000L, 50000L, 42000L, 100000L, 85000L)
		},
		new Type1338_g
		{
			Id = "empati",
			Name = "Empati",
			Color = "#4B55C4",
			Weight = 20,
			YoungWeight = 15,
			Packs = Method13403_A(20000L, 16000L, 48000L, 40000L, 95000L, 81000L)
		},
		new Type1338_g
		{
			Id = "bayme",
			Name = "Bay-me",
			Color = "#3E8F3A",
			Weight = 15,
			YoungWeight = 35,
			Packs = Method13403_A(17000L, 14000L, 42000L, 36000L, 85000L, 73000L)
		}
	};

	public static readonly string[][] field13142_A = new string[3][]
	{
		new string[3]
		{
			Type870_c.Method6860_d("Buat hari ini saja, kuota saya tinggal sedikit."),
			Type870_c.Method6860_d("Cuma perlu sampai nanti malam, besok sudah ada wifi."),
			Type870_c.Method6860_d("Buat jaga-jaga hari ini saja, besok saya pulang kampung.")
		},
		new string[3]
		{
			Type870_c.Method6860_d("Kuota saya sering habis sebelum akhir minggu."),
			Type870_c.Method6860_d("Buat seminggu ini, saya lagi banyak urusan di luar."),
			Type870_c.Method6860_d("Biasanya saya isi tiap Senin, cukup sampai Minggu.")
		},
		new string[3]
		{
			Type870_c.Method6860_d("Anak-anak streaming terus, sebulan cepat habis."),
			Type870_c.Method6860_d("Buat sebulan penuh, saya malas isi berkali-kali."),
			Type870_c.Method6860_d("Di rumah tidak ada wifi, sebulan ini semua pakai HP.")
		}
	};

	public static readonly string[] field13143_B = new string[3]
	{
		Type870_c.Method6860_d("Ia hanya butuh untuk hari ini: paket Harian sudah cukup."),
		Type870_c.Method6860_d("Kuotanya habis dalam seminggu: paket Mingguan yang pas."),
		Type870_c.Method6860_d("Ia butuh untuk sebulan: paket Bulanan yang pas.")
	};

	private static Type1337_G[] Method13403_A(long P_0, long P_1, long P_2, long P_3, long P_4, long P_5)
	{
		return new Type1337_G[3]
		{
			new Type1337_G
			{
				Name = field13139_A[0],
				Quota = field13140_a[0],
				Price = P_0,
				Cost = P_1
			},
			new Type1337_G
			{
				Name = field13139_A[1],
				Quota = field13140_a[1],
				Price = P_2,
				Cost = P_3
			},
			new Type1337_G
			{
				Name = field13139_A[2],
				Quota = field13140_a[2],
				Price = P_4,
				Cost = P_5
			}
		};
	}

	public static Type1338_g Method13404_A(int P_0)
	{
		return field13141_A[Math.Clamp(P_0, 0, field13141_A.Length - 1)];
	}

	public static Type1337_G Method13405_A(int P_0, int P_1)
	{
		return Method13404_A(P_0).Packs[Math.Clamp(P_1, 0, 2)];
	}

	public static string Method13406_a(int P_0, int P_1)
	{
		return $"{Method13404_A(P_0).Name} {Type870_c.Method6855_b(Method13405_A(P_0, P_1).Name)} {Method13405_A(P_0, P_1).Quota}";
	}

	public static bool Method13407_A(Type1096_F P_0)
	{
		switch (P_0?.Id)
		{
		case "pelajar":
		case "pemuda":
		case "mbak":
			return true;
		default:
			return false;
		}
	}
}
