using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;
using ServisJaya;

namespace Recovered_b;

public static class Type1152_R
{

	public const string field11795_A = "cool_box";

	public static readonly string[] field11796_A = new string[3] { "LGA17", "AM4", "AM5" };

	public static readonly Type1151_q[] field11797_A = new Type1151_q[49]
	{
		new Type1151_q
		{
			Id = "mb_h61m",
			Slot = PcSlot.Mobo,
			Brand = "Azus",
			Name = "Praim H61M-K",
			Price = 500000L,
			Socket = "LGA17",
			RamType = "DDR4",
			RamSlots = 2,
			RamMaxGb = 64,
			RamMaxSpeed = 3200,
			M2Slots = 1,
			SataPorts = 4,
			Form = "mATX",
			FanHeaders = 2,
			Vrm = 1
		},
		new Type1151_q
		{
			Id = "mb_b66m",
			Slot = PcSlot.Mobo,
			Brand = "MSY",
			Name = "B66M Mortir",
			Price = 840000L,
			Socket = "LGA17",
			RamType = "DDR4",
			RamSlots = 4,
			RamMaxGb = 128,
			RamMaxSpeed = 3600,
			M2Slots = 2,
			SataPorts = 4,
			Form = "mATX",
			FanHeaders = 4,
			Vrm = 2,
			Argb = true
		},
		new Type1151_q
		{
			Id = "mb_b76",
			Slot = PcSlot.Mobo,
			Brand = "Gigabit",
			Name = "B76 Gaming X",
			Price = 1150000L,
			Socket = "LGA17",
			RamType = "DDR5",
			RamSlots = 4,
			RamMaxGb = 192,
			RamMaxSpeed = 6000,
			M2Slots = 3,
			SataPorts = 4,
			Form = "ATX",
			FanHeaders = 5,
			Vrm = 2,
			Argb = true
		},
		new Type1151_q
		{
			Id = "mb_z79",
			Slot = PcSlot.Mobo,
			Brand = "Azus",
			Name = "ROK Z79-A",
			Price = 1850000L,
			Inden = true,
			Socket = "LGA17",
			RamType = "DDR5",
			RamSlots = 4,
			RamMaxGb = 192,
			RamMaxSpeed = 7200,
			M2Slots = 4,
			SataPorts = 6,
			Form = "ATX",
			FanHeaders = 6,
			Vrm = 3,
			Argb = true
		},
		new Type1151_q
		{
			Id = "mb_a52m",
			Slot = PcSlot.Mobo,
			Brand = "AsBatu",
			Name = "A52M-HDV",
			Price = 380000L,
			Socket = "AM4",
			RamType = "DDR4",
			RamSlots = 2,
			RamMaxGb = 64,
			RamMaxSpeed = 3200,
			M2Slots = 1,
			SataPorts = 4,
			Form = "mATX",
			FanHeaders = 2,
			Vrm = 1
		},
		new Type1151_q
		{
			Id = "mb_b55m",
			Slot = PcSlot.Mobo,
			Brand = "MSY",
			Name = "B55M Pro",
			Price = 620000L,
			Socket = "AM4",
			RamType = "DDR4",
			RamSlots = 4,
			RamMaxGb = 128,
			RamMaxSpeed = 3600,
			M2Slots = 2,
			SataPorts = 4,
			Form = "mATX",
			FanHeaders = 4,
			Vrm = 2,
			Argb = true
		},
		new Type1151_q
		{
			Id = "mb_b65m",
			Slot = PcSlot.Mobo,
			Brand = "Gigabit",
			Name = "B65M DS3",
			Price = 960000L,
			Socket = "AM5",
			RamType = "DDR5",
			RamSlots = 4,
			RamMaxGb = 192,
			RamMaxSpeed = 6000,
			M2Slots = 2,
			SataPorts = 4,
			Form = "mATX",
			FanHeaders = 4,
			Vrm = 2,
			Argb = true
		},
		new Type1151_q
		{
			Id = "mb_x67",
			Slot = PcSlot.Mobo,
			Brand = "Azus",
			Name = "TUV X67-P",
			Price = 1700000L,
			Inden = true,
			Socket = "AM5",
			RamType = "DDR5",
			RamSlots = 4,
			RamMaxGb = 192,
			RamMaxSpeed = 6400,
			M2Slots = 3,
			SataPorts = 6,
			Form = "ATX",
			FanHeaders = 6,
			Vrm = 3,
			Argb = true
		},
		new Type1151_q
		{
			Id = "cpu_i3",
			Slot = PcSlot.Cpu,
			Brand = "Intul",
			Name = "Kor i3-121",
			Price = 650000L,
			Socket = "LGA17",
			Score = 38,
			Tdp = 60,
			Igpu = 6,
			BoxCooler = 75,
			Vrm = 1
		},
		new Type1151_q
		{
			Id = "cpu_i5f",
			Slot = PcSlot.Cpu,
			Brand = "Intul",
			Name = "Kor i5-124F",
			Price = 850000L,
			Socket = "LGA17",
			Score = 58,
			Tdp = 65,
			Igpu = 0,
			BoxCooler = 80,
			Vrm = 1
		},
		new Type1151_q
		{
			Id = "cpu_i5k",
			Slot = PcSlot.Cpu,
			Brand = "Intul",
			Name = "Kor i5-136K",
			Price = 1700000L,
			Socket = "LGA17",
			Score = 76,
			Tdp = 125,
			Igpu = 7,
			BoxCooler = 0,
			Vrm = 2
		},
		new Type1151_q
		{
			Id = "cpu_i7k",
			Slot = PcSlot.Cpu,
			Brand = "Intul",
			Name = "Kor i7-147K",
			Price = 2550000L,
			Inden = true,
			Socket = "LGA17",
			Score = 95,
			Tdp = 190,
			Igpu = 7,
			BoxCooler = 0,
			Vrm = 3
		},
		new Type1151_q
		{
			Id = "cpu_r5g",
			Slot = PcSlot.Cpu,
			Brand = "Amb",
			Name = "Raizen 5 56G",
			Price = 760000L,
			Socket = "AM4",
			Score = 44,
			Tdp = 65,
			Igpu = 14,
			BoxCooler = 80,
			Vrm = 1
		},
		new Type1151_q
		{
			Id = "cpu_r5",
			Slot = PcSlot.Cpu,
			Brand = "Amb",
			Name = "Raizen 5 56",
			Price = 680000L,
			Socket = "AM4",
			Score = 54,
			Tdp = 65,
			Igpu = 0,
			BoxCooler = 80,
			Vrm = 1
		},
		new Type1151_q
		{
			Id = "cpu_r5n",
			Slot = PcSlot.Cpu,
			Brand = "Amb",
			Name = "Raizen 5 76",
			Price = 1300000L,
			Socket = "AM5",
			Score = 72,
			Tdp = 88,
			Igpu = 5,
			BoxCooler = 95,
			Vrm = 2
		},
		new Type1151_q
		{
			Id = "cpu_r7x",
			Slot = PcSlot.Cpu,
			Brand = "Amb",
			Name = "Raizen 7 78X3D",
			Price = 2750000L,
			Inden = true,
			Socket = "AM5",
			Score = 98,
			Tdp = 120,
			Igpu = 5,
			BoxCooler = 0,
			Vrm = 2
		},
		new Type1151_q
		{
			Id = "cool_box",
			Slot = PcSlot.Cooler,
			Brand = "Bawaan",
			Name = Type870_c.Method6860_d("Pendingin dari kotak CPU"),
			Price = 0L,
			Sockets = field11796_A,
			Height = 70
		},
		new Type1151_q
		{
			Id = "cool_ag4",
			Slot = PcSlot.Cooler,
			Brand = "Dipkul",
			Name = "AG-400",
			Price = 140000L,
			Cap = 150,
			Sockets = field11796_A,
			Height = 150
		},
		new Type1151_q
		{
			Id = "cool_212",
			Slot = PcSlot.Cooler,
			Brand = "Kuler Master",
			Name = "Hiper 212",
			Price = 180000L,
			Cap = 165,
			Sockets = new string[2] { "LGA17", "AM4" },
			Height = 158
		},
		new Type1151_q
		{
			Id = "cool_d15",
			Slot = PcSlot.Cooler,
			Brand = "Noktua",
			Name = "NH-D15",
			Price = 640000L,
			Inden = true,
			Cap = 250,
			Sockets = field11796_A,
			Height = 165
		},
		new Type1151_q
		{
			Id = "ram_d4_8",
			Slot = PcSlot.Ram,
			Brand = "Kingstun",
			Name = "Fiuri 8GB (1x8) DDR4-2666",
			Price = 130000L,
			RamType = "DDR4",
			Gb = 8,
			Sticks = 1,
			Speed = 2666
		},
		new Type1151_q
		{
			Id = "ram_d4_16",
			Slot = PcSlot.Ram,
			Brand = "Krusial",
			Name = "Balistik 16GB (2x8) DDR4-3200",
			Price = 250000L,
			RamType = "DDR4",
			Gb = 16,
			Sticks = 2,
			Speed = 3200
		},
		new Type1151_q
		{
			Id = "ram_d4_32",
			Slot = PcSlot.Ram,
			Brand = "Korser",
			Name = "Vengens 32GB (2x16) DDR4-3600",
			Price = 460000L,
			RamType = "DDR4",
			Gb = 32,
			Sticks = 2,
			Speed = 3600
		},
		new Type1151_q
		{
			Id = "ram_d5_16",
			Slot = PcSlot.Ram,
			Brand = "Kingstun",
			Name = "Fiuri 16GB (2x8) DDR5-5200",
			Price = 380000L,
			RamType = "DDR5",
			Gb = 16,
			Sticks = 2,
			Speed = 5200
		},
		new Type1151_q
		{
			Id = "ram_d5_32",
			Slot = PcSlot.Ram,
			Brand = "Korser",
			Name = "Vengens 32GB (2x16) DDR5-6000",
			Price = 700000L,
			RamType = "DDR5",
			Gb = 32,
			Sticks = 2,
			Speed = 6000
		},
		new Type1151_q
		{
			Id = "ram_d5_64",
			Slot = PcSlot.Ram,
			Brand = "Jiskil",
			Name = "Traiden 64GB (2x32) DDR5-6400",
			Price = 1350000L,
			Inden = true,
			RamType = "DDR5",
			Gb = 64,
			Sticks = 2,
			Speed = 6400
		},
		new Type1151_q
		{
			Id = "st_hdd1",
			Slot = PcSlot.Storage,
			Brand = "Sigit",
			Name = "Barakuda HDD 1TB",
			Price = 260000L,
			Kind = "HDD",
			Gb = 1000
		},
		new Type1151_q
		{
			Id = "st_hdd2",
			Slot = PcSlot.Storage,
			Brand = "Wetan Digital",
			Name = "Biru HDD 2TB",
			Price = 380000L,
			Kind = "HDD",
			Gb = 2000
		},
		new Type1151_q
		{
			Id = "st_sata256",
			Slot = PcSlot.Storage,
			Brand = "Adata",
			Name = "SU SSD SATA 256GB",
			Price = 130000L,
			Kind = "SATA",
			Gb = 256
		},
		new Type1151_q
		{
			Id = "st_sata500",
			Slot = PcSlot.Storage,
			Brand = "Samsul",
			Name = "87 Evo SSD SATA 500GB",
			Price = 280000L,
			Kind = "SATA",
			Gb = 500
		},
		new Type1151_q
		{
			Id = "st_nvme500",
			Slot = PcSlot.Storage,
			Brand = "Kingstun",
			Name = "NV SSD M.2 NVMe 500GB",
			Price = 240000L,
			Kind = "NVMe",
			Gb = 500
		},
		new Type1151_q
		{
			Id = "st_nvme1t",
			Slot = PcSlot.Storage,
			Brand = "Samsul",
			Name = "98 Pro SSD M.2 NVMe 1TB",
			Price = 580000L,
			Kind = "NVMe",
			Gb = 1000
		},
		new Type1151_q
		{
			Id = "gpu_gt103",
			Slot = PcSlot.Gpu,
			Brand = "Nvidea",
			Name = "GiFors GT 103",
			Price = 400000L,
			Score = 10,
			Watt = 30,
			Length = 150,
			Plugs = 0,
			Encoder = false
		},
		new Type1151_q
		{
			Id = "gpu_rx66",
			Slot = PcSlot.Gpu,
			Brand = "Amb",
			Name = "Radeom RX 66",
			Price = 1250000L,
			Score = 38,
			Watt = 130,
			Length = 190,
			Plugs = 1
		},
		new Type1151_q
		{
			Id = "gpu_306",
			Slot = PcSlot.Gpu,
			Brand = "Nvidea",
			Name = "GiFors RTeX 306",
			Price = 1700000L,
			Score = 42,
			Watt = 170,
			Length = 240,
			Plugs = 1,
			Encoder = true
		},
		new Type1151_q
		{
			Id = "gpu_rx76",
			Slot = PcSlot.Gpu,
			Brand = "Amb",
			Name = "Radeom RX 76 XT",
			Price = 2150000L,
			Score = 60,
			Watt = 190,
			Length = 270,
			Plugs = 2
		},
		new Type1151_q
		{
			Id = "gpu_406",
			Slot = PcSlot.Gpu,
			Brand = "Nvidea",
			Name = "GiFors RTeX 406 Ti",
			Price = 2650000L,
			Score = 62,
			Watt = 160,
			Length = 245,
			Plugs = 1,
			Encoder = true
		},
		new Type1151_q
		{
			Id = "gpu_407",
			Slot = PcSlot.Gpu,
			Brand = "Nvidea",
			Name = "GiFors RTeX 407 Super",
			Price = 4200000L,
			Inden = true,
			Score = 86,
			Watt = 220,
			Length = 305,
			Plugs = 2,
			Encoder = true
		},
		new Type1151_q
		{
			Id = "gpu_rx79",
			Slot = PcSlot.Gpu,
			Brand = "Amb",
			Name = "Radeom RX 79 XT",
			Price = 4600000L,
			Inden = true,
			Score = 90,
			Watt = 300,
			Length = 320,
			Plugs = 2
		},
		new Type1151_q
		{
			Id = "psu_abal",
			Slot = PcSlot.Psu,
			Brand = "Pawer-Ap",
			Name = Type870_c.Method6860_d("450W (tanpa sertifikat)"),
			Price = 75000L,
			Watt = 450,
			RealWatt = 230,
			Plugs = 0,
			Cpu8 = false
		},
		new Type1151_q
		{
			Id = "psu_500",
			Slot = PcSlot.Psu,
			Brand = "Kuler Master",
			Name = "Elit 500W 80+",
			Price = 240000L,
			Watt = 500,
			Plugs = 1
		},
		new Type1151_q
		{
			Id = "psu_650",
			Slot = PcSlot.Psu,
			Brand = "Dipkul",
			Name = "PK 650W Bronze",
			Price = 340000L,
			Watt = 650,
			Plugs = 2
		},
		new Type1151_q
		{
			Id = "psu_750",
			Slot = PcSlot.Psu,
			Brand = "Sisonik",
			Name = "Fokus 750W Gold",
			Price = 640000L,
			Watt = 750,
			Plugs = 3
		},
		new Type1151_q
		{
			Id = "psu_850",
			Slot = PcSlot.Psu,
			Brand = "Korser",
			Name = "RM 850W Gold",
			Price = 880000L,
			Watt = 850,
			Plugs = 4
		},
		new Type1151_q
		{
			Id = "case_mini",
			Slot = PcSlot.Case,
			Brand = "Dipkul",
			Name = "Matrex Mini (mATX)",
			Price = 140000L,
			Forms = new string[1] { "mATX" },
			MaxGpu = 250,
			MaxCooler = 155,
			Fans = 1
		},
		new Type1151_q
		{
			Id = "case_mid",
			Slot = PcSlot.Case,
			Brand = "NZXD",
			Name = "H5 Mid Tower",
			Price = 300000L,
			Forms = new string[2] { "mATX", "ATX" },
			MaxGpu = 330,
			MaxCooler = 165,
			Fans = 2
		},
		new Type1151_q
		{
			Id = "case_full",
			Slot = PcSlot.Case,
			Brand = "Lian-Lie",
			Name = "O11 Kaca",
			Price = 840000L,
			Inden = true,
			Forms = new string[2] { "mATX", "ATX" },
			MaxGpu = 420,
			MaxCooler = 167,
			Fans = 0
		},
		new Type1151_q
		{
			Id = "fan_1",
			Slot = PcSlot.Fan,
			Brand = "Dipkul",
			Name = Type870_c.Method6860_d("Kipas Casing 12 cm"),
			Price = 25000L,
			Fans = 1
		},
		new Type1151_q
		{
			Id = "fan_rgb3",
			Slot = PcSlot.Fan,
			Brand = "Korser",
			Name = Type870_c.Method6860_d("Kipas RGB 12 cm (isi 3)"),
			Price = 120000L,
			Fans = 3,
			Rgb = true
		}
	};

	private static Dictionary<string, Type1151_q> field11798_A;

	public static readonly PcSlot[] field11799_A = (PcSlot[])Enum.GetValues(typeof(PcSlot));

	public static Type1151_q Method11066_A(string P_0)
	{
		if (field11798_A == null)
		{
			field11798_A = field11797_A.ToDictionary((Type1151_q type1151_q) => type1151_q.Id);
		}
		if (P_0 == null || !field11798_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static IEnumerable<Type1151_q> Method11067_A(PcSlot P_0)
	{
		PcSlot field11803_A = ((P_0 == PcSlot.Storage2) ? PcSlot.Storage : P_0);
		return field11797_A.Where((Type1151_q type1151_q) => type1151_q.Slot == field11803_A);
	}

	public static string Method11068_a(PcSlot P_0)
	{
		return P_0 switch
		{
			PcSlot.Mobo => Type870_c.Method6860_d("Motherboard"), 
			PcSlot.Cpu => Type870_c.Method6860_d("Prosesor (CPU)"), 
			PcSlot.Cooler => Type870_c.Method6860_d("Pendingin CPU"), 
			PcSlot.Ram => Type870_c.Method6860_d("RAM"), 
			PcSlot.Storage => Type870_c.Method6860_d("Penyimpanan"), 
			PcSlot.Storage2 => Type870_c.Method6860_d("Penyimpanan ke-2"), 
			PcSlot.Gpu => Type870_c.Method6860_d("Kartu Grafis (GPU)"), 
			PcSlot.Psu => Type870_c.Method6860_d("Power Supply (PSU)"), 
			PcSlot.Case => Type870_c.Method6860_d("Casing"), 
			_ => Type870_c.Method6860_d("Kipas Casing"), 
		};
	}

	public static string Method11069_B(PcSlot P_0)
	{
		return P_0 switch
		{
			PcSlot.Mobo => Type870_c.Method6860_d("Papan"), 
			PcSlot.Cpu => Type870_c.Method6860_d("CPU"), 
			PcSlot.Cooler => Type870_c.Method6860_d("Pendingin"), 
			PcSlot.Ram => Type870_c.Method6860_d("RAM"), 
			PcSlot.Storage => Type870_c.Method6860_d("Disk"), 
			PcSlot.Storage2 => Type870_c.Method6860_d("Disk 2"), 
			PcSlot.Gpu => Type870_c.Method6860_d("GPU"), 
			PcSlot.Psu => Type870_c.Method6860_d("PSU"), 
			PcSlot.Case => Type870_c.Method6860_d("Casing"), 
			_ => Type870_c.Method6860_d("Kipas"), 
		};
	}

	public static bool Method11070_b(PcSlot P_0)
	{
		if (P_0 == PcSlot.Cooler || (uint)(P_0 - 5) <= 1u || P_0 == PcSlot.Fan)
		{
			return true;
		}
		return false;
	}

	public static string Method11071_A(Type1151_q P_0)
	{
		string text = ((P_0 != null) ? (P_0.Slot switch
		{
			PcSlot.Mobo => "pc_mobo", 
			PcSlot.Cpu => "pc_cpu", 
			PcSlot.Cooler => "pc_cooler", 
			PcSlot.Ram => "pc_ram", 
			PcSlot.Storage => P_0.IsM2 ? "pc_m2" : "pc_hdd", 
			PcSlot.Gpu => "pc_gpu", 
			PcSlot.Psu => "pc_psu", 
			PcSlot.Case => "pc_case", 
			_ => "pc_fan", 
		}) : "pc_case");
		return Type1082_a.Method10182_A(text);
	}

	public static string Method11072_C(PcSlot P_0)
	{
		string text;
		switch (P_0)
		{
		case PcSlot.Mobo:
			text = "pc_mobo";
			break;
		case PcSlot.Cpu:
			text = "pc_cpu";
			break;
		case PcSlot.Cooler:
			text = "pc_cooler";
			break;
		case PcSlot.Ram:
			text = "pc_ram";
			break;
		case PcSlot.Storage:
		case PcSlot.Storage2:
			text = "pc_hdd";
			break;
		case PcSlot.Gpu:
			text = "pc_gpu";
			break;
		case PcSlot.Psu:
			text = "pc_psu";
			break;
		case PcSlot.Case:
			text = "pc_case";
			break;
		default:
			text = "pc_fan";
			break;
		}
		return Type1082_a.Method10182_A(text);
	}

	public static string Method11073_a(string P_0)
	{
		return P_0 switch
		{
			"LGA17" => "LGA-17", 
			"AM4" => "AM-4", 
			"AM5" => "AM-5", 
			_ => P_0 ?? "?", 
		};
	}

	public static string Method11074_B(string P_0)
	{
		return P_0 switch
		{
			"Intul" => "#1E6FD9", 
			"Amb" => "#D8452B", 
			"Nvidea" => "#5E9E1A", 
			_ => "#4A4640", 
		};
	}

	public static string Method11075_a(Type1151_q P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		switch (P_0.Slot)
		{
		case PcSlot.Mobo:
			return Type870_c.Method6859_A("Soket {0} · {1} maks {2} · {3} slot RAM · {4} M.2 · {5}", Method11073_a(P_0.Socket), P_0.RamType, P_0.RamMaxSpeed, P_0.RamSlots, P_0.M2Slots, P_0.Form);
		case PcSlot.Cpu:
			return Type870_c.Method6859_A("Soket {0} · skor {1} · {2} W · {3} · {4}", Method11073_a(P_0.Socket), P_0.Score, P_0.Tdp, (P_0.Igpu > 0) ? Type870_c.Method6859_A("grafis bawaan (skor {0})", P_0.Igpu) : Type870_c.Method6855_b("tanpa grafis bawaan"), (P_0.BoxCooler > 0) ? Type870_c.Method6855_b("ada pendingin") : Type870_c.Method6855_b("tanpa pendingin"));
		case PcSlot.Cooler:
			if (!(P_0.Id == "cool_box"))
			{
				return Type870_c.Method6859_A("Sanggup {0} W · braket {1} · tinggi {2} mm", P_0.Cap, string.Join(", ", P_0.Sockets.Select(Method11073_a)), P_0.Height);
			}
			return Type870_c.Method6855_b("Ikut di kotak CPU tertentu · gratis");
		case PcSlot.Ram:
			return Type870_c.Method6859_A("{0} · {1} GB ({2}) · {3} MHz", P_0.RamType, P_0.Gb, (P_0.Sticks == 1) ? Type870_c.Method6855_b("1 keping") : Type870_c.Method6859_A("{0} keping", P_0.Sticks), P_0.Speed);
		case PcSlot.Storage:
			return ((P_0.Kind == "NVMe") ? Type870_c.Method6855_b("SSD M.2 NVMe: slot M.2") : ((P_0.Kind == "SATA") ? Type870_c.Method6855_b("SSD SATA: kabel SATA") : Type870_c.Method6855_b("Harddisk: kabel SATA, lambat"))) + " · " + ((P_0.Gb >= 1000) ? (P_0.Gb / 1000 + " TB") : (P_0.Gb + " GB"));
		case PcSlot.Gpu:
			return Type870_c.Method6859_A("Skor {0} · {1} W · panjang {2} mm · {3}", P_0.Score, P_0.Watt, P_0.Length, (P_0.Plugs == 0) ? Type870_c.Method6855_b("tanpa kabel daya") : Type870_c.Method6859_A("{0} colokan PCIe 8-pin", P_0.Plugs)) + (P_0.Encoder ? (" · " + Type870_c.Method6855_b("encoder streaming")) : "");
		case PcSlot.Psu:
			if (P_0.RealWatt <= 0)
			{
				return Type870_c.Method6859_A("{0} W · {1} colokan PCIe · CPU {2}", P_0.Watt, P_0.Plugs, P_0.Cpu8 ? "8-pin" : Type870_c.Method6855_b("4-pin saja"));
			}
			return Type870_c.Method6859_A("{0} W di label · {1} colokan PCIe · CPU {2}", P_0.Watt, P_0.Plugs, P_0.Cpu8 ? "8-pin" : Type870_c.Method6855_b("4-pin saja"));
		case PcSlot.Case:
			return Type870_c.Method6859_A("Papan {0} · GPU maks {1} mm · pendingin maks {2} mm · {3}", string.Join(" / ", P_0.Forms), P_0.MaxGpu, P_0.MaxCooler, (P_0.Fans == 0) ? Type870_c.Method6855_b("tanpa kipas") : Method11076_A(P_0.Fans));
		default:
			return Method11076_A(P_0.Fans) + (P_0.Rgb ? (" · " + Type870_c.Method6855_b("RGB (butuh header ARGB)")) : "");
		}
	}

	private static string Method11076_A(int P_0)
	{
		if (P_0 != 1)
		{
			return Type870_c.Method6859_A("{0} kipas", P_0);
		}
		return Type870_c.Method6855_b("1 kipas");
	}

	public static List<(string Label, string Value, PcSlot For)> Method11077_B(Type1151_q P_0)
	{
		List<(string, string, PcSlot)> list = new List<(string, string, PcSlot)>();
		if (P_0 == null || P_0.Slot != PcSlot.Mobo)
		{
			return list;
		}
		list.Add((Type870_c.Method6860_d("Soket CPU"), Method11073_a(P_0.Socket) + ((P_0.Socket == "LGA17") ? " (Intul)" : " (Amb)"), PcSlot.Cpu));
		List<(string, string, PcSlot)> list2 = list;
		string item = Type870_c.Method6860_d("Daya CPU");
		list2.Add((item, P_0.Vrm switch
		{
			1 => Type870_c.Method6855_b("VRM dasar: CPU kelas bawah dan menengah"), 
			2 => Type870_c.Method6855_b("VRM menengah: sampai CPU kelas atas"), 
			_ => Type870_c.Method6855_b("VRM kuat: semua CPU"), 
		}, PcSlot.Cpu));
		list.Add((Type870_c.Method6860_d("Jenis RAM"), P_0.RamType, PcSlot.Ram));
		list.Add((Type870_c.Method6860_d("Slot RAM"), Type870_c.Method6859_A("{0} slot, maks {1} GB", P_0.RamSlots, P_0.RamMaxGb), PcSlot.Ram));
		list.Add((Type870_c.Method6860_d("Kecepatan RAM"), Type870_c.Method6859_A("maks {0} MHz", P_0.RamMaxSpeed), PcSlot.Ram));
		list.Add((Type870_c.Method6860_d("Slot M.2"), Type870_c.Method6859_A("{0} (SSD NVMe)", P_0.M2Slots), PcSlot.Storage));
		list.Add((Type870_c.Method6860_d("Port SATA"), Type870_c.Method6859_A("{0} (SSD SATA, harddisk)", P_0.SataPorts), PcSlot.Storage));
		list.Add((Type870_c.Method6860_d("Slot grafis"), "1 PCIe x16", PcSlot.Gpu));
		list.Add((Type870_c.Method6860_d("Ukuran papan"), (P_0.Form == "ATX") ? Type870_c.Method6859_A("{0} (30,5 x 24,4 cm)", P_0.Form) : Type870_c.Method6859_A("{0} (24,4 x 24,4 cm)", P_0.Form), PcSlot.Case));
		list.Add((Type870_c.Method6860_d("Colokan daya"), Type870_c.Method6855_b("24-pin + CPU 8-pin"), PcSlot.Psu));
		list.Add((Type870_c.Method6860_d("Header kipas"), Type870_c.Method6859_A("{0} (1 untuk pendingin CPU)", P_0.FanHeaders), PcSlot.Fan));
		list.Add((Type870_c.Method6860_d("Header ARGB"), P_0.Argb ? Type870_c.Method6855_b("ada") : Type870_c.Method6861_a("pc", "tidak ada"), PcSlot.Fan));
		return list;
	}
}
