using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;

namespace Recovered_b;

public static class Type1161_t
{

	public const string field11842_A = "k_mejaproyek";

	public const string field11843_a = "k_lemaripart";

	public const string field11844_B = "k_lampuproyek";

	public static readonly string[] field11845_A = new string[3] { "k_rakpajang1", "k_rakpajang2", "k_rakpajang3" };

	public const int field11846_A = 2;

	public const int field11847_a = 3;

	public const int field11848_B = 4;

	public const int field11849_b = 12;

	public const int field11850_C = 15;

	public const int field11851_c = 40;

	public const float field11852_A = 0.12f;

	public static readonly string[] field11853_a = new string[3]
	{
		Type870_c.Method6860_d("Kusam"),
		Type870_c.Method6860_d("Lecet"),
		Type870_c.Method6860_d("Mulus")
	};

	public static readonly float[] field11854_A = new float[3] { 0.75f, 1f, 1.3f };

	public static readonly float[] field11855_a = new float[3] { 0.9f, 1f, 1.15f };

	public static readonly Type1159_s[] field11856_A = new Type1159_s[10]
	{
		new Type1159_s
		{
			Id = "sekring",
			Kind = "Fuse",
			Part = "part_fuse",
			Fault = Type870_c.Method6860_d("Sekring putus"),
			Symptom = Type870_c.Method6860_d("Mati total. Lampu skalanya pun tidak menyala."),
			SymptomTv = Type870_c.Method6860_d("Mati total. Lampu indikator pun tidak menyala."),
			SymptomKonsol = Type870_c.Method6860_d("Mati total. Lampu dayanya pun tidak menyala.")
		},
		new Type1159_s
		{
			Id = "transistor",
			Kind = "Q",
			Part = "part_transistor",
			Fault = Type870_c.Method6860_d("Transistor penguat mati"),
			Symptom = Type870_c.Method6860_d("Lampu skala menyala, tapi tidak ada suara sama sekali."),
			SymptomTv = Type870_c.Method6860_d("Lampu indikator menyala, tapi layarnya gelap."),
			SymptomKonsol = Type870_c.Method6860_d("Lampu daya menyala, tapi tidak ada gambar yang keluar.")
		},
		new Type1159_s
		{
			Id = "elko",
			Kind = "C",
			Part = "part_capacitor",
			Scope = true,
			Fault = Type870_c.Method6860_d("Elko filter kering"),
			Symptom = Type870_c.Method6860_d("Sekarang berbunyi, tapi mendengung keras."),
			SymptomTv = Type870_c.Method6860_d("Sekarang ada gambar, tapi menggulung ke atas terus.")
		},
		new Type1159_s
		{
			Id = "ic",
			Kind = "IC",
			Part = "part_ic",
			Fault = Type870_c.Method6860_d("IC suara rusak"),
			Symptom = Type870_c.Method6860_d("Suaranya pecah dan putus-putus."),
			SymptomTv = Type870_c.Method6860_d("Gambarnya diam, tapi suaranya hilang.")
		},
		new Type1159_s
		{
			Id = "kotor",
			Fault = Type870_c.Method6860_d("Jalur kotor dan solderan retak"),
			Symptom = Type870_c.Method6860_d("Berbunyi, tapi kresek-kresek tiap digoyang."),
			SymptomTv = Type870_c.Method6860_d("Gambar dan suara ada, tapi bergaris tiap kabinetnya diketuk."),
			SymptomKonsol = Type870_c.Method6860_d("Gambar keluar, tapi berkedip tiap kasetnya tersentuh.")
		},
		new Type1159_s
		{
			Id = "resistor",
			Fault = Type870_c.Method6860_d("Solderan resistor lepas"),
			Symptom = Type870_c.Method6860_d("Berbunyi, tapi suaranya kecil sekali."),
			SymptomTv = Type870_c.Method6860_d("Gambar ada, tapi redup sekali."),
			SymptomKonsol = Type870_c.Method6860_d("Gambar keluar, tapi warnanya pudar sekali.")
		},
		new Type1159_s
		{
			Id = "ic_video",
			Kind = "IC",
			Part = "part_ic",
			Fault = Type870_c.Method6860_d("IC video rusak"),
			Symptom = Type870_c.Method6860_d("Gambarnya pecah jadi kotak-kotak acak.")
		},
		new Type1159_s
		{
			Id = "kapasitor",
			Kind = "C",
			Part = "part_capacitor",
			Fault = Type870_c.Method6860_d("Kapasitor motor mati"),
			Symptom = Type870_c.Method6860_d("Hanya mendengung. Baling-balingnya tidak mau berputar.")
		},
		new Type1159_s
		{
			Id = "dinamo",
			Winder = true,
			Fault = Type870_c.Method6860_d("Kumparan dinamo gosong"),
			Symptom = Type870_c.Method6860_d("Berputar sebentar, lalu bau gosong dan berhenti.")
		},
		new Type1159_s
		{
			Id = "kabel",
			Fault = Type870_c.Method6860_d("Solderan kabel kecepatan retak"),
			Symptom = Type870_c.Method6860_d("Berputar, tapi pelan sekali di semua kecepatan.")
		}
	};

	public static readonly Type1160_T[] field11857_A = new Type1160_T[5]
	{
		new Type1160_T
		{
			Id = "r_transistor",
			Name = "Nadara T-7",
			Kind = Type870_c.Method6860_d("Radio transistor"),
			Era = Type870_c.Method6860_d("tahun 70-an"),
			DeviceId = "radio",
			Price = 2400000L,
			Layers = new string[2][]
			{
				new string[2] { "sekring", "transistor" },
				new string[2] { "kotor", "resistor" }
			},
			Model = "res://assets/models/devices/resto_r_transistor_junk.glb",
			ModelOk = "res://assets/models/devices/resto_r_transistor_ok.glb",
			Icon = "resto_r_transistor"
		},
		new Type1160_T
		{
			Id = "r_tape",
			Name = "Velkon Duo 80",
			Kind = Type870_c.Method6860_d("Radio tape"),
			Era = Type870_c.Method6860_d("tahun 80-an"),
			DeviceId = "boombox",
			Price = 5600000L,
			Layers = new string[3][]
			{
				new string[2] { "sekring", "transistor" },
				new string[1] { "elko" },
				new string[2] { "kotor", "resistor" }
			},
			Model = "res://assets/models/devices/resto_r_tape_junk.glb",
			ModelOk = "res://assets/models/devices/resto_r_tape_ok.glb",
			Icon = "resto_r_tape"
		},
		new Type1160_T
		{
			Id = "r_tv",
			Name = "Arunika K-14",
			Kind = Type870_c.Method6860_d("TV tabung kabinet kayu"),
			Era = Type870_c.Method6860_d("tahun 70-an"),
			DeviceId = "tv",
			Price = 10000000L,
			Layers = new string[4][]
			{
				new string[1] { "sekring" },
				new string[1] { "elko" },
				new string[1] { "ic" },
				new string[1] { "kotor" }
			},
			LastChance = 0.5f,
			Donor = 3,
			Model = "res://assets/models/devices/resto_r_tv_junk.glb",
			ModelOk = "res://assets/models/devices/resto_r_tv_ok.glb",
			Icon = "resto_r_tv"
		},
		new Type1160_T
		{
			Id = "r_konsol",
			Name = "Lumora G8",
			Kind = Type870_c.Method6860_d("Konsol gim 8-bit"),
			Era = Type870_c.Method6860_d("tahun 80-an"),
			DeviceId = "konsol",
			Price = 7200000L,
			Layers = new string[3][]
			{
				new string[2] { "sekring", "transistor" },
				new string[1] { "ic_video" },
				new string[2] { "kotor", "resistor" }
			},
			BenchModel = "res://assets/models/bench_dev/dev_pcb_console8.glb",
			Model = "res://assets/models/devices/resto_r_konsol_junk.glb",
			ModelOk = "res://assets/models/devices/resto_r_konsol_ok.glb",
			Icon = "resto_r_konsol"
		},
		new Type1160_T
		{
			Id = "r_kipas",
			Name = "Maruta B-12",
			Kind = Type870_c.Method6860_d("Kipas besi"),
			Era = Type870_c.Method6860_d("tahun 60-an"),
			DeviceId = "kipas",
			Price = 3600000L,
			Layers = new string[2][]
			{
				new string[1] { "kapasitor" },
				new string[2] { "dinamo", "kabel" }
			},
			Donor = 0,
			Model = "res://assets/models/devices/resto_r_kipas_junk.glb",
			ModelOk = "res://assets/models/devices/resto_r_kipas_ok.glb",
			Icon = "resto_r_kipas"
		}
	};

	public static readonly (string Id, int Odds)[] field11858_A = new(string, int)[5]
	{
		("r_transistor", 7),
		("r_kipas", 4),
		("r_tape", 4),
		("r_konsol", 3),
		("r_tv", 2)
	};

	public static readonly string[] field11859_B = new string[4] { "Fuse", "Q", "C", "IC" };

	public static Type1160_T Method11168_A(int P_0)
	{
		(string, int)[] array = field11858_A;
		for (int i = 0; i < array.Length; i++)
		{
			var (text, num) = array[i];
			if (P_0 < num)
			{
				return Method11169_A(text);
			}
			P_0 -= num;
		}
		return field11857_A[0];
	}

	public static Type1160_T Method11169_A(string P_0)
	{
		return field11857_A.FirstOrDefault((Type1160_T type1160_T) => type1160_T.Id == P_0);
	}

	public static Type1159_s Method11170_a(string P_0)
	{
		return field11856_A.FirstOrDefault((Type1159_s type1159_s) => type1159_s.Id == P_0);
	}

	public static string Method11171_B(string P_0)
	{
		return P_0 switch
		{
			"Fuse" => Type870_c.Method6860_d("Sekring lawas"), 
			"Q" => Type870_c.Method6860_d("Transistor lawas"), 
			"C" => Type870_c.Method6860_d("Elko lawas"), 
			"IC" => Type870_c.Method6860_d("IC lawas"), 
			_ => P_0, 
		};
	}

	public static long Method11172_b(string P_0)
	{
		return P_0 switch
		{
			"Fuse" => 300000, 
			"Q" => 500000, 
			"C" => 500000, 
			"IC" => 1200000, 
			_ => 0, 
		};
	}

	public static string Method11173_A(Type1160_T P_0, Type1159_s P_1)
	{
		object obj;
		if (P_1 != null)
		{
			if (!(P_0?.DeviceId == "tv"))
			{
				if (!(P_0?.DeviceId == "konsol"))
				{
					return P_1.Symptom;
				}
				obj = P_1.SymptomKonsol;
				if (obj == null)
				{
					return P_1.Symptom;
				}
			}
			else
			{
				obj = P_1.SymptomTv;
				if (obj == null)
				{
					return P_1.Symptom;
				}
			}
		}
		else
		{
			obj = "";
		}
		return (string)obj;
	}

	public static bool Method11174_A(IEnumerable<string> P_0)
	{
		return P_0?.Any((string text) => Method11170_a(text)?.Scope ?? false) ?? false;
	}

	public static bool Method11175_a(IEnumerable<string> P_0)
	{
		return P_0?.Any((string text) => Method11170_a(text)?.Winder ?? false) ?? false;
	}

	public static string Method11176_A(Type1160_T P_0)
	{
		List<string> list = P_0?.Layers.SelectMany((string[] result) => result).ToList();
		if (!Method11174_A(list))
		{
			if (!Method11175_a(list))
			{
				return null;
			}
			return "gulung";
		}
		return "osiloskop";
	}

	public static List<string> Method11177_A(Type1160_T P_0, int P_1)
	{
		Random random = new Random(P_1 * 2654435 + 97);
		List<string> list = new List<string>();
		for (int i = 0; i < P_0.Layers.Length; i++)
		{
			string[] array = P_0.Layers[i];
			string item = array[random.Next(array.Length)];
			if (i != P_0.Layers.Length - 1 || !(P_0.LastChance < 1f) || !(random.NextDouble() >= (double)P_0.LastChance))
			{
				list.Add(item);
			}
		}
		return list;
	}
}
