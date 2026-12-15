using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using ServisJaya;

namespace Recovered_b;

public static class Type1082_a
{

	public const string field11212_A = "res://assets/models/";

	public const string field11213_a = "res://assets/icons/";

	public const string field11214_B = "osiloskop";

	public const string field11215_b = "gulung";

	public const string field11216_C = "part_wire";

	public const string field11217_c = "tang";

	public const string field11218_D = "blower";

	public const string field11219_d = "part_hdmi";

	public const string field11220_E = "psudc";

	public const string field11221_e = "part_pasta";

	public const string field11222_F = "flashdisk";

	public const string field11223_f = "part_lisensi";

	public const string field11224_G = "Os";

	public const string field11225_g = "Apps";

	public const string field11226_H = "termometer";

	public const string field11227_h = "part_magnet";

	public static readonly string[] field11228_A = new string[3] { "solder", "obeng", "heatgun" };

	public static readonly Type1093_E[] field11229_A = new Type1093_E[17]
	{
		new Type1093_E
		{
			Id = "heatgun",
			Name = Type870_c.Method6860_d("Heat Gun"),
			Icon = Method10182_A("tool_heatgun"),
			Model = "res://assets/models/bench_tools/tool_heatgun.glb",
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Heat Gun Standar"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Panasnya naik pelan dan gampang kelewatan.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Heat Gun 2 Mode"),
					Price = 300000L,
					Desc = Type870_c.Method6860_d("Panas naik lebih cepat, zona aman lebih lebar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Hot Air Station Digital"),
					Price = 1300000L,
					Desc = Type870_c.Method6860_d("Panas naik dua kali lebih cepat dan suhunya terkunci.")
				}
			}
		},
		new Type1093_E
		{
			Id = "suction",
			Name = Type870_c.Method6860_d("Suction Cup"),
			Icon = Method10182_A("tool_suction"),
			Model = "res://assets/models/bench_tools/tool_suction.glb",
			Levels = new Type1092_d[1]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Suction Cup"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Pengangkat casing & layar.")
				}
			}
		},
		new Type1093_E
		{
			Id = "spudger",
			Name = Type870_c.Method6860_d("Spudger"),
			Icon = Method10182_A("tool_spudger"),
			Model = "res://assets/models/bench_tools/tool_spudger.glb",
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Spudger Plastik"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Pencongkel plastik biasa.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Spudger Nilon Halus"),
					Price = 120000L,
					Desc = Type870_c.Method6860_d("Jendela waktu congkel lebih lebar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Set Pry Tool Baja Tipis"),
					Price = 320000L,
					Desc = Type870_c.Method6860_d("Pengait hampir tidak pernah patah.")
				}
			}
		},
		new Type1093_E
		{
			Id = "obeng",
			Name = Type870_c.Method6860_d("Obeng Presisi"),
			Icon = Method10182_A("tool_screwdriver"),
			Model = "res://assets/models/bench_tools/tool_screwdriver.glb",
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Obeng Presisi"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Set obeng kecil standar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Obeng Magnetik"),
					Price = 150000L,
					Desc = Type870_c.Method6860_d("Putaran lebih cepat, zona hijau lebih lebar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Obeng Elektrik Mini"),
					Price = 800000L,
					Desc = Type870_c.Method6860_d("Memutar jauh lebih cepat dan akurat.")
				}
			}
		},
		new Type1093_E
		{
			Id = "pinset",
			Name = Type870_c.Method6860_d("Pinset"),
			Icon = Method10182_A("tool_tweezers"),
			Model = "res://assets/models/bench_tools/tool_tweezers.glb",
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Pinset Biasa"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Pinset baja standar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Pinset Anti-Statis"),
					Price = 120000L,
					Desc = Type870_c.Method6860_d("Cengkeraman mantap, zona STABIL lebih lebar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Pinset Titanium Presisi"),
					Price = 300000L,
					Desc = Type870_c.Method6860_d("Kendali penuh, part gampang terpasang.")
				}
			}
		},
		new Type1093_E
		{
			Id = "lem",
			Name = Type870_c.Method6860_d("Perekat / Lem"),
			Icon = Method10182_A("tool_tape"),
			Model = "res://assets/models/bench_tools/tool_tape.glb",
			Levels = new Type1092_d[1]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Perekat / Lem"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Double tape & lem B-7000.")
				}
			}
		},
		new Type1093_E
		{
			Id = "solder",
			Name = Type870_c.Method6860_d("Solder"),
			Icon = Method10182_A("tool_solder_iron"),
			Model = "res://assets/models/bench_tools/tool_solder_iron.glb",
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Solder 30W"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Panasnya lambat dan gampang kelewatan.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Solder Station 60W"),
					Price = 250000L,
					Desc = Type870_c.Method6860_d("Panas lebih cepat, zona hijau lebih lebar.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Solder Station Digital"),
					Price = 1200000L,
					Desc = Type870_c.Method6860_d("Kontrol suhu presisi. Hampir mustahil gosong.")
				}
			}
		},
		new Type1093_E
		{
			Id = "multimeter",
			Name = Type870_c.Method6860_d("Multimeter"),
			Icon = Method10182_A("bench_multimeter"),
			Model = "res://assets/models/bench_tools/bench_multimeter.glb",
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Multimeter Analog"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Harus teliti membaca.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Multimeter Digital"),
					Price = 200000L,
					Desc = Type870_c.Method6860_d("Pembacaan muncul lebih cepat & memberi petunjuk.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Multimeter Auto-Range"),
					Price = 500000L,
					Desc = Type870_c.Method6860_d("Menandai titik yang mencurigakan.")
				}
			}
		},
		new Type1093_E
		{
			Id = "kuas",
			Name = Type870_c.Method6860_d("Kuas Pembersih"),
			Icon = Method10182_A("tool_brush"),
			Model = "res://assets/models/bench_tools/tool_brush.glb",
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Kuas Anti-Statis"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Kuas pembersih papan.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Kuas + Blower"),
					Price = 110000L,
					Desc = Type870_c.Method6860_d("Sapuan lebih lebar.")
				}
			}
		},
		new Type1093_E
		{
			Id = "osiloskop",
			Name = Type870_c.Method6860_d("Osiloskop"),
			Icon = Method10182_A("oscilloscope"),
			Model = "res://assets/models/workshop/oscilloscope.glb",
			Buy = true,
			Levels = new Type1092_d[3]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Osiloskop Analog Bekas"),
					Price = 1500000L,
					Desc = Type870_c.Method6860_d("Melihat bentuk sinyal. Membuka servis mahal yang tidak terbaca multimeter.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Osiloskop Digital"),
					Price = 900000L,
					Desc = Type870_c.Method6860_d("Tombol AUTO: lebar gelombang dan trigger disetel sendiri.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Osiloskop Digital 2 Kanal"),
					Price = 1400000L,
					Desc = Type870_c.Method6860_d("Bentuk normal tampil samar di layar untuk dibandingkan.")
				}
			}
		},
		new Type1093_E
		{
			Id = "rakit",
			Name = Type870_c.Method6860_d("Set Rakit PC"),
			Icon = Method10182_A("tool_rakit"),
			Model = "res://assets/models/bench_tools/tool_paste.glb",
			Buy = true,
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Set Rakit PC"),
					Price = 600000L,
					Desc = Type870_c.Method6860_d("Monitor tes, gelang anti-statis, pasta termal. Membuka pesanan rakit PC.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Kartu POST & PSU Tester"),
					Price = 450000L,
					Desc = Type870_c.Method6860_d("Toko Komponen menandai komponen yang tidak bisa dipasang di tingkat mana pun. Merakit lebih longgar.")
				}
			}
		},
		new Type1093_E
		{
			Id = "gulung",
			Name = Type870_c.Method6860_d("Alat Gulung Dinamo"),
			Icon = Method10182_A("jig_winder"),
			Model = "res://assets/models/bench_dev/jig_winder.glb",
			Buy = true,
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Alat Gulung Engkol"),
					Price = 300000L,
					Desc = Type870_c.Method6860_d("Mesin gulung manual dengan penghitung. Membuka servis gulung ulang dinamo kipas.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Alat Gulung + Rem"),
					Price = 250000L,
					Desc = Type870_c.Method6860_d("Penghitung digital dan rem: zona pas lebih lebar, kawat lebih jarang putus.")
				}
			}
		},
		new Type1093_E
		{
			Id = "tang",
			Name = Type870_c.Method6860_d("Tang Potong"),
			Icon = Method10182_A("tool_cutter"),
			Model = "res://assets/models/bench_tools/tool_cutter.glb",
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Tang Potong"),
					Price = 0L,
					Desc = Type870_c.Method6860_d("Memotong dan mengupas kabel. Harus pas menjepitnya.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Tang Kupas Kabel"),
					Price = 130000L,
					Desc = Type870_c.Method6860_d("Lubang kupas bertakik: sentakan ringan sudah cukup, serabut tidak ikut terpotong, zona pas lebih lebar.")
				}
			}
		},
		new Type1093_E
		{
			Id = "blower",
			Name = Type870_c.Method6860_d("Blower Udara Panas"),
			Icon = Method10182_A("tool_heatgun"),
			Model = "res://assets/models/bench_tools/tool_heatgun.glb",
			Buy = true,
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Blower Analog"),
					Price = 750000L,
					Desc = Type870_c.Method6860_d("Udara panas untuk melepas port dan IC. Membuka servis ganti port HDMI konsol.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Blower Digital"),
					Price = 550000L,
					Desc = Type870_c.Method6860_d("Suhu terkunci: zona meleleh lebih lebar dan port lebih lambat kepanasan.")
				}
			}
		},
		new Type1093_E
		{
			Id = "psudc",
			Name = Type870_c.Method6860_d("Power Supply DC"),
			Icon = Method10182_A("bench_multimeter"),
			Model = "res://assets/models/bench_tools/bench_multimeter.glb",
			Buy = true,
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Power Supply DC 30V 5A"),
					Price = 650000L,
					Desc = Type870_c.Method6860_d("Menyuntik tegangan ke papan yang korslet. Membuka servis laptop mati total karena korslet.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Power Supply + Kamera Termal"),
					Price = 900000L,
					Desc = Type870_c.Method6860_d("Komponen yang panas terlihat menyala di papan, tanpa perlu alkohol.")
				}
			}
		},
		new Type1093_E
		{
			Id = "flashdisk",
			Name = Type870_c.Method6860_d("Flashdisk Installer"),
			Icon = Method10182_A("tool_flashdisk"),
			Model = "res://assets/models/bench_dev/tool_flashdisk.glb",
			Buy = true,
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Flashdisk Installer"),
					Price = 150000L,
					Desc = Type870_c.Method6860_d("Berisi penginstal sistem dan program. Membuka servis instal ulang dan pasang software laptop.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("SSD Master"),
					Price = 450000L,
					Desc = Type870_c.Method6860_d("Menyalin jauh lebih cepat, dan driver ikut terpasang sendiri.")
				}
			}
		},
		new Type1093_E
		{
			Id = "termometer",
			Name = Type870_c.Method6860_d("Termometer Digital"),
			Icon = Method10182_A("tool_thermo"),
			Model = "res://assets/models/bench_dev/tool_thermo.glb",
			Buy = true,
			Levels = new Type1092_d[2]
			{
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Termometer Termokopel"),
					Price = 350000L,
					Desc = Type870_c.Method6860_d("Membaca suhu pelat pemanas. Membuka servis setel cetrek rice cooker.")
				},
				new Type1092_d
				{
					Name = Type870_c.Method6860_d("Termometer + Pencatat"),
					Price = 300000L,
					Desc = Type870_c.Method6860_d("Tiap tes tercatat di penggaris setelan, dan zona pas lebih lebar.")
				}
			}
		}
	};

	public const string field11230_I = "rakit";

	public const string field11231_i = "pc";

	public const string field11232_J = "pc_rakit";

	public const string field11233_j = "res://assets/models/devices/pc_parcel.glb";

	private static readonly string[] field11234_a = new string[2] { "obeng", "rakit" };

	private static readonly string[] field11235_B = new string[6] { "heatgun", "suction", "spudger", "obeng", "pinset", "lem" };

	private static readonly string[] field11236_b = new string[5] { "obeng", "multimeter", "solder", "pinset", "kuas" };

	private static readonly string[] field11237_C = new string[5] { "obeng", "multimeter", "solder", "pinset", "gulung" };

	private static readonly string[] field11238_c = new string[5] { "obeng", "multimeter", "solder", "pinset", "tang" };

	private static readonly string[] field11239_D = new string[5] { "obeng", "multimeter", "solder", "pinset", "termometer" };

	private static readonly string[] field11240_d = new string[6] { "obeng", "multimeter", "solder", "pinset", "kuas", "osiloskop" };

	public static readonly Type1091_D[] field11241_A = new Type1091_D[17]
	{
		new Type1091_D
		{
			Id = "part_battery",
			Name = Type870_c.Method6860_d("Baterai 4000mAh"),
			Desc = Type870_c.Method6860_d("Baterai HP pengganti."),
			Price = 55000L
		},
		new Type1091_D
		{
			Id = "part_lcd",
			Name = Type870_c.Method6860_d("Layar LCD"),
			Desc = Type870_c.Method6860_d("Modul layar + touchscreen."),
			Price = 95000L
		},
		new Type1091_D
		{
			Id = "part_flex",
			Name = Type870_c.Method6860_d("Flexible Cable"),
			Desc = Type870_c.Method6860_d("Kabel fleksibel konektor."),
			Price = 12000L
		},
		new Type1091_D
		{
			Id = "part_port",
			Name = Type870_c.Method6860_d("Port Cas USB"),
			Desc = Type870_c.Method6860_d("Konektor charger."),
			Price = 9000L
		},
		new Type1091_D
		{
			Id = "part_screw",
			Name = Type870_c.Method6860_d("Sekrup Mikro"),
			Desc = Type870_c.Method6860_d("Isi 10 biji."),
			Price = 3000L,
			PackQty = 10,
			Retired = true
		},
		new Type1091_D
		{
			Id = "part_resistor",
			Name = Type870_c.Method6860_d("Resistor"),
			Desc = Type870_c.Method6860_d("Isi 5, aneka nilai."),
			Price = 2500L,
			PackQty = 5
		},
		new Type1091_D
		{
			Id = "part_capacitor",
			Name = Type870_c.Method6860_d("Kapasitor Elko"),
			Desc = Type870_c.Method6860_d("Elko pengganti."),
			Price = 2500L
		},
		new Type1091_D
		{
			Id = "part_transistor",
			Name = Type870_c.Method6860_d("Transistor"),
			Desc = Type870_c.Method6860_d("Transistor serbaguna."),
			Price = 4000L
		},
		new Type1091_D
		{
			Id = "part_ic",
			Name = Type870_c.Method6860_d("IC"),
			Desc = Type870_c.Method6860_d("IC penguat / regulator."),
			Price = 18000L
		},
		new Type1091_D
		{
			Id = "part_fuse",
			Name = Type870_c.Method6860_d("Sekring"),
			Desc = Type870_c.Method6860_d("Sekring kaca."),
			Price = 1500L
		},
		new Type1091_D
		{
			Id = "part_speaker",
			Name = Type870_c.Method6860_d("Speaker Mini"),
			Desc = Type870_c.Method6860_d("Speaker 8 ohm."),
			Price = 15000L
		},
		new Type1091_D
		{
			Id = "part_solder",
			Name = Type870_c.Method6860_d("Timah Solder"),
			Desc = Type870_c.Method6860_d("Isi 5 kali pakai."),
			Price = 6000L,
			PackQty = 5
		},
		new Type1091_D
		{
			Id = "part_wire",
			Name = Type870_c.Method6860_d("Kawat Email"),
			Desc = Type870_c.Method6860_d("Kawat tembaga untuk satu kali gulung dinamo."),
			Price = 12000L
		},
		new Type1091_D
		{
			Id = "part_hdmi",
			Name = Type870_c.Method6860_d("Port HDMI"),
			Desc = Type870_c.Method6860_d("Soket HDMI pengganti, 19 kaki."),
			Price = 14000L
		},
		new Type1091_D
		{
			Id = "part_pasta",
			Name = Type870_c.Method6860_d("Pasta Termal"),
			Desc = Type870_c.Method6860_d("Satu suntikan kecil, untuk sekali ganti."),
			Price = 15000L
		},
		new Type1091_D
		{
			Id = "part_lisensi",
			Name = Type870_c.Method6860_d("Lisensi Winslow"),
			Desc = Type870_c.Method6860_d("Kunci resmi untuk satu laptop. Tidak perlu kalau memasang Linox."),
			Price = 120000L
		},
		new Type1091_D
		{
			Id = "part_magnet",
			Name = Type870_c.Method6860_d("Termostat Magnet"),
			Desc = Type870_c.Method6860_d("Magnet berpegas di tengah pelat rice cooker."),
			Price = 18000L
		}
	};

	public static readonly Dictionary<string, int> field11242_A = new Dictionary<string, int>
	{
		["part_battery"] = 1,
		["part_lcd"] = 1,
		["part_flex"] = 2,
		["part_port"] = 1,
		["part_resistor"] = 6,
		["part_capacitor"] = 3,
		["part_fuse"] = 3,
		["part_transistor"] = 1,
		["part_ic"] = 0,
		["part_speaker"] = 0,
		["part_solder"] = 8
	};

	public static readonly Type1089_C[] field11243_A = new Type1089_C[10]
	{
		new Type1089_C
		{
			Id = "radio",
			Name = Type870_c.Method6860_d("Radio Transistor"),
			Short = Type870_c.Method6860_d("Radio"),
			UnlockLevel = 1,
			BasePrice = 50000L,
			Weight = 1.2f,
			ShopModel = "res://assets/models/devices/dev_radio_wood.glb",
			Icon = Method10182_A("dev_radio_wood"),
			BenchModel = "res://assets/models/bench_dev/dev_pcb_radio.glb",
			Tools = field11236_b
		},
		new Type1089_C
		{
			Id = "kipas",
			Name = Type870_c.Method6860_d("Kipas Angin"),
			Short = Type870_c.Method6860_d("Kipas"),
			UnlockLevel = 1,
			BasePrice = 40000L,
			Weight = 1f,
			ShopModel = "res://assets/models/devices/dev_fan.glb",
			Icon = Method10182_A("dev_fan"),
			BenchModel = "res://assets/models/bench_dev/dev_fan_motor.glb",
			Tools = field11237_C
		},
		new Type1089_C
		{
			Id = "hp",
			Name = Type870_c.Method6860_d("Smartphone Android"),
			Short = Type870_c.Method6860_d("HP"),
			UnlockLevel = 2,
			BasePrice = 90000L,
			Weight = 1.6f,
			IsPhone = true,
			ShopModel = "res://assets/models/devices/dev_smartphone.glb",
			Icon = Method10182_A("dev_smartphone"),
			BenchModel = "res://assets/models/bench_dev/dev_phone_open.glb",
			Tools = field11235_B
		},
		new Type1089_C
		{
			Id = "ricecooker",
			Name = Type870_c.Method6860_d("Rice Cooker"),
			Short = Type870_c.Method6860_d("Rice Cooker"),
			UnlockLevel = 3,
			BasePrice = 55000L,
			Weight = 0.9f,
			ShopModel = "res://assets/models/devices/dev_rice_cooker.glb",
			Icon = Method10182_A("dev_rice_cooker"),
			BenchModel = "res://assets/models/bench_dev/dev_ricecooker_open.glb",
			Tools = field11239_D
		},
		new Type1089_C
		{
			Id = "boombox",
			Name = Type870_c.Method6860_d("Radio Tape"),
			Short = Type870_c.Method6860_d("Tape"),
			UnlockLevel = 3,
			BasePrice = 80000L,
			Weight = 0.8f,
			ShopModel = "res://assets/models/devices/dev_boombox.glb",
			Icon = Method10182_A("dev_boombox"),
			BenchModel = "res://assets/models/bench_dev/dev_pcb_radio.glb",
			Tools = field11240_d
		},
		new Type1089_C
		{
			Id = "tv",
			Name = Type870_c.Method6860_d("TV Tabung 14 Inci"),
			Short = Type870_c.Method6860_d("TV"),
			UnlockLevel = 4,
			BasePrice = 140000L,
			Weight = 0.9f,
			NeedsWorkshop = true,
			ShopModel = "res://assets/models/devices/dev_tv_crt_grey.glb",
			Icon = Method10182_A("dev_tv_crt_grey"),
			BenchModel = "res://assets/models/bench_dev/dev_pcb_tv.glb",
			Tools = field11240_d
		},
		new Type1089_C
		{
			Id = "konsol",
			Name = Type870_c.Method6860_d("Konsol Game"),
			Short = Type870_c.Method6860_d("Konsol"),
			UnlockLevel = 5,
			BasePrice = 120000L,
			Weight = 0.8f,
			NeedsWorkshop = true,
			ShopModel = "res://assets/models/devices/dev_console.glb",
			Icon = Method10182_A("dev_console"),
			BenchModel = "res://assets/models/bench_dev/dev_pcb_console.glb",
			Tools = field11240_d
		},
		new Type1089_C
		{
			Id = "laptop",
			Name = Type870_c.Method6860_d("Laptop"),
			Short = Type870_c.Method6860_d("Laptop"),
			UnlockLevel = 6,
			BasePrice = 230000L,
			Weight = 0.7f,
			NeedsWorkshop = true,
			ShopModel = "res://assets/models/devices/dev_laptop.glb",
			Icon = Method10182_A("dev_laptop"),
			BenchModel = "res://assets/models/bench_dev/dev_pcb_laptop.glb",
			Tools = field11240_d
		},
		new Type1089_C
		{
			Id = "setrika",
			Name = Type870_c.Method6860_d("Setrika Listrik"),
			Short = Type870_c.Method6860_d("Setrika"),
			UnlockLevel = 2,
			BasePrice = 35000L,
			Weight = 1f,
			ShopModel = "res://assets/models/devices/dev_iron.glb",
			Icon = Method10182_A("dev_iron"),
			BenchModel = "res://assets/models/bench_dev/dev_iron_open.glb",
			Tools = field11238_c
		},
		new Type1089_C
		{
			Id = "pc",
			Name = Type870_c.Method6860_d("Rakit PC"),
			Short = Type870_c.Method6860_d("PC"),
			UnlockLevel = 4,
			BasePrice = 300000L,
			Weight = 0.55f,
			NeedsWorkshop = true,
			ShopModel = "res://assets/models/devices/dev_pc_tower.glb",
			Icon = Method10182_A("dev_pc_tower"),
			BenchModel = "res://assets/models/bench_dev/dev_pc_case.glb",
			Tools = field11234_a
		}
	};

	public static readonly Type1090_c[] field11244_A = new Type1090_c[36]
	{
		new Type1090_c
		{
			Id = "radio_suara",
			DeviceId = "radio",
			Name = Type870_c.Method6860_d("Suara kecil / hilang"),
			Difficulty = 1,
			WorkMinutes = 30,
			PriceMul = 1f,
			Weight = 1.3f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Suaranya kecil banget, Mas, kadang malah hilang."),
				Type870_c.Method6860_d("Radionya nyala tapi suaranya nggak keluar.")
			},
			Diagnosis = Type870_c.Method6860_d("Resistor penguat audio nilainya sudah berubah."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_resistor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10189_C(),
				Method10201_A("part_resistor", "R", Type870_c.Method6860_d("Ganti Resistor Penguat")),
				Method10192_A(2, "R"),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "radio_mati",
			DeviceId = "radio",
			Name = Type870_c.Method6860_d("Mati total"),
			Difficulty = 1,
			WorkMinutes = 30,
			PriceMul = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Radionya mati total, Mas. Padahal baterainya baru."),
				Type870_c.Method6860_d("Dicolok listrik juga nggak mau nyala.")
			},
			Diagnosis = Type870_c.Method6860_d("Sekring putus di jalur catu daya."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_fuse")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_fuse", "Fuse", Type870_c.Method6860_d("Ganti Sekring Putus")),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "radio_kresek",
			DeviceId = "radio",
			Name = Type870_c.Method6860_d("Suara kresek-kresek"),
			Difficulty = 1,
			WorkMinutes = 25,
			PriceMul = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Bunyinya kresek-kresek terus kalau volumenya diputar."),
				Type870_c.Method6860_d("Suaranya putus-nyambung, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("Papan kotor dan ada solderan retak."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10193_d(),
				Method10192_A(3),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "radio_speaker",
			DeviceId = "radio",
			Name = Type870_c.Method6860_d("Suara pecah"),
			Difficulty = 1,
			WorkMinutes = 30,
			PriceMul = 1.05f,
			Weight = 0.8f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Suaranya pecah dan bergetar, Mas, kayak kaleng."),
				Type870_c.Method6860_d("Radionya bunyi, tapi serak banget kalau dikerasin.")
			},
			Diagnosis = Type870_c.Method6860_d("Konus speaker sobek."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_speaker"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10201_A("part_speaker", "Speaker", Type870_c.Method6860_d("Ganti Speaker Sobek")),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "kipas_mati",
			DeviceId = "kipas",
			Name = Type870_c.Method6860_d("Tidak mau berputar"),
			Difficulty = 1,
			WorkMinutes = 30,
			PriceMul = 1f,
			Weight = 1.2f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Kipasnya nggak mau muter, cuma dengung doang."),
				Type870_c.Method6860_d("Harus diputar tangan dulu baru jalan, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("Kapasitor start motor sudah lemah."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_capacitor")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Kapasitor Motor")),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "kipas_lemah",
			DeviceId = "kipas",
			Name = Type870_c.Method6860_d("Putaran lemah"),
			Difficulty = 1,
			WorkMinutes = 20,
			PriceMul = 0.85f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Anginnya pelan banget sekarang."),
				Type870_c.Method6860_d("Tombol nomor tiga rasanya sama kayak nomor satu.")
			},
			Diagnosis = Type870_c.Method6860_d("Solderan kabel kecepatan di terminal motor retak."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[3]
			{
				Method10184_A(),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "hp_baterai",
			DeviceId = "hp",
			Name = Type870_c.Method6860_d("Baterai kembung"),
			Difficulty = 3,
			WorkMinutes = 55,
			PriceMul = 1f,
			Weight = 1.5f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Baterainya kembung, Mas. Casing belakangnya sampai ngangkat."),
				Type870_c.Method6860_d("HP-nya cepat panas, terus layarnya mati sendiri.")
			},
			Diagnosis = Type870_c.Method6860_d("Baterai kembung dan menekan layar."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_battery")
			},
			Steps = new Type1087_B[7]
			{
				Method10185_A(),
				Method10186_a(),
				Method10183_A("Flex_Batt"),
				Method10187_B(),
				Method10201_A("part_battery", "Battery", Type870_c.Method6860_d("Pasang Baterai Baru")),
				Method10183_A("Flex_Batt", true),
				Method10188_b()
			}
		},
		new Type1090_c
		{
			Id = "hp_layar",
			DeviceId = "hp",
			Name = Type870_c.Method6860_d("Layar mati / retak"),
			Difficulty = 3,
			WorkMinutes = 60,
			PriceMul = 1.25f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Layarnya gelap, Mas, tapi masih ada bunyi notifikasi."),
				Type870_c.Method6860_d("Habis jatuh, layarnya retak dan nggak bisa disentuh.")
			},
			Diagnosis = Type870_c.Method6860_d("Modul LCD rusak, harus diganti."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_lcd")
			},
			Steps = new Type1087_B[6]
			{
				Method10185_A(),
				Method10186_a(),
				Method10183_A("Shield"),
				Method10201_A("part_lcd", "Flex_LCD", Type870_c.Method6860_d("Pasang Layar LCD Baru")),
				Method10183_A("Shield", true),
				Method10188_b()
			}
		},
		new Type1090_c
		{
			Id = "hp_cas",
			DeviceId = "hp",
			Name = Type870_c.Method6860_d("Tidak bisa dicas"),
			Difficulty = 2,
			WorkMinutes = 45,
			PriceMul = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Dicas semalaman nggak nambah-nambah, Mas."),
				Type870_c.Method6860_d("Kabelnya harus diganjal dulu baru mau ngecas.")
			},
			Diagnosis = Type870_c.Method6860_d("Port cas longgar dan berkarat."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_port")
			},
			Steps = new Type1087_B[6]
			{
				Method10185_A(),
				Method10186_a(),
				Method10183_A("Port"),
				Method10201_A("part_port", "Port", Type870_c.Method6860_d("Ganti Port Cas")),
				Method10183_A("Port", true),
				Method10188_b()
			}
		},
		new Type1090_c
		{
			Id = "hp_flex",
			DeviceId = "hp",
			Name = Type870_c.Method6860_d("Tombol tidak berfungsi"),
			Difficulty = 2,
			WorkMinutes = 40,
			PriceMul = 0.85f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Tombol power-nya nggak bisa dipencet lagi."),
				Type870_c.Method6860_d("Kadang nyala kadang nggak, harus ditekan keras.")
			},
			Diagnosis = Type870_c.Method6860_d("Kabel fleksibel putus."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_flex")
			},
			Steps = new Type1087_B[6]
			{
				Method10185_A(),
				Method10186_a(),
				Method10183_A("Flex_Batt"),
				Method10201_A("part_flex", "Flex_Batt", Type870_c.Method6860_d("Ganti Kabel Fleksibel")),
				Method10183_A("Flex_Batt", true),
				Method10188_b()
			}
		},
		new Type1090_c
		{
			Id = "rc_dingin",
			DeviceId = "ricecooker",
			Name = Type870_c.Method6860_d("Tidak mau panas"),
			Difficulty = 2,
			WorkMinutes = 35,
			PriceMul = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Nasinya nggak mateng-mateng, Mas. Nggak panas sama sekali."),
				Type870_c.Method6860_d("Lampunya nyala tapi nggak mau masak.")
			},
			Diagnosis = Type870_c.Method6860_d("Sekring termal putus."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_fuse")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(false, true),
				Method10190_c(),
				Method10201_A("part_fuse", "Fuse", Type870_c.Method6860_d("Ganti Sekring Termal")),
				Method10184_A(true, true)
			}
		},
		new Type1090_c
		{
			Id = "rc_lampu",
			DeviceId = "ricecooker",
			Name = Type870_c.Method6860_d("Tidak mau pindah ke 'warm'"),
			Difficulty = 2,
			WorkMinutes = 40,
			PriceMul = 1.05f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Nasinya gosong terus, nggak mau pindah ke warm."),
				Type870_c.Method6860_d("Lampu indikatornya mati dua-duanya.")
			},
			Diagnosis = Type870_c.Method6860_d("Resistor rangkaian kontrol rusak."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_resistor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(false, true),
				Method10189_C(),
				Method10201_A("part_resistor", "R", Type870_c.Method6860_d("Ganti Resistor Kontrol")),
				Method10192_A(2, "R"),
				Method10184_A(true, true)
			}
		},
		new Type1090_c
		{
			Id = "bb_sember",
			DeviceId = "boombox",
			Name = Type870_c.Method6860_d("Suara sember"),
			Difficulty = 2,
			WorkMinutes = 45,
			PriceMul = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Suaranya sember, pecah kalau agak keras."),
				Type870_c.Method6860_d("Yang kiri bunyi, yang kanan mati, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("Resistor penguat akhir rusak & papan kotor."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_resistor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[6]
			{
				Method10184_A(),
				Method10193_d(),
				Method10189_C(),
				Method10201_A("part_resistor", "R", Type870_c.Method6860_d("Ganti Resistor Penguat Akhir")),
				Method10192_A(3, "R"),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "bb_mati",
			DeviceId = "boombox",
			Name = Type870_c.Method6860_d("Mati total"),
			Difficulty = 3,
			WorkMinutes = 55,
			PriceMul = 1.2f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Tape-nya mati total habis kesetrum petir."),
				Type870_c.Method6860_d("Nggak ada tanda-tanda hidup sama sekali.")
			},
			Diagnosis = Type870_c.Method6860_d("Transistor regulator jebol."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_transistor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_transistor", "Q", Type870_c.Method6860_d("Ganti Transistor Regulator")),
				Method10192_A(3),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "bb_speaker",
			DeviceId = "boombox",
			Name = Type870_c.Method6860_d("Suara pecah"),
			Difficulty = 2,
			WorkMinutes = 35,
			PriceMul = 0.95f,
			Weight = 0.8f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Bass-nya pecah, Mas, speakernya kayak sobek."),
				Type870_c.Method6860_d("Kalau lagunya kencang, bunyinya bergetar semua.")
			},
			Diagnosis = Type870_c.Method6860_d("Konus speaker sobek."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_speaker"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10201_A("part_speaker", "Speaker", Type870_c.Method6860_d("Ganti Speaker Sobek")),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "tv_garis",
			DeviceId = "tv",
			Name = Type870_c.Method6860_d("Gambar bergaris"),
			Difficulty = 4,
			WorkMinutes = 80,
			PriceMul = 1f,
			Weight = 1.2f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Gambarnya bergaris-garis dan goyang, Mas."),
				Type870_c.Method6860_d("Layarnya menyempit, atas-bawah hitam.")
			},
			Diagnosis = Type870_c.Method6860_d("Elko bagian vertikal kembung."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_capacitor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[6]
			{
				Method10184_A(),
				Method10193_d(),
				Method10190_c(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Elko Kembung")),
				Method10192_A(4),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "tv_mati",
			DeviceId = "tv",
			Name = Type870_c.Method6860_d("Mati total"),
			Difficulty = 4,
			WorkMinutes = 85,
			PriceMul = 1.1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("TV-nya mati total, lampu standby juga nggak nyala."),
				Type870_c.Method6860_d("Bunyi 'tek' terus mati, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("Sekring putus dan resistor power terbakar."),
			Parts = new Type1088_b[3]
			{
				new Type1088_b("part_fuse"),
				new Type1088_b("part_resistor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[7]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_fuse", "Fuse", Type870_c.Method6860_d("Ganti Sekring Putus")),
				Method10189_C(),
				Method10201_A("part_resistor", "R", Type870_c.Method6860_d("Ganti Resistor Power")),
				Method10192_A(3, "R"),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "tv_suara",
			DeviceId = "tv",
			Name = Type870_c.Method6860_d("Tidak ada suara"),
			Difficulty = 5,
			WorkMinutes = 95,
			PriceMul = 1.25f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Gambarnya bagus, tapi nggak ada suaranya sama sekali."),
				Type870_c.Method6860_d("Suaranya mendengung terus, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("IC audio rusak."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_ic"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_ic", "IC", Type870_c.Method6860_d("Ganti IC Audio")),
				Method10192_A(5),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "ks_mati",
			DeviceId = "konsol",
			Name = Type870_c.Method6860_d("Tidak mau nyala"),
			Difficulty = 3,
			WorkMinutes = 50,
			PriceMul = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Konsolnya nggak mau nyala, padahal adaptornya normal."),
				Type870_c.Method6860_d("Lampu merahnya kedip sekali terus mati.")
			},
			Diagnosis = Type870_c.Method6860_d("Sekring internal putus, solderan power retak."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_fuse"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_fuse", "Fuse", Type870_c.Method6860_d("Ganti Sekring Internal")),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "ks_kedip",
			DeviceId = "konsol",
			Name = Type870_c.Method6860_d("Gambar berkedip"),
			Difficulty = 3,
			WorkMinutes = 55,
			PriceMul = 1.1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Gambarnya kedip-kedip, kadang blank."),
				Type870_c.Method6860_d("Harus ditiup dulu baru mau jalan, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("Slot kotor dan elko video kering."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_capacitor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10193_d(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Elko Video")),
				Method10192_A(3),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "lp_mati",
			DeviceId = "laptop",
			Name = Type870_c.Method6860_d("Mati total"),
			Difficulty = 5,
			WorkMinutes = 110,
			PriceMul = 1.2f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Laptopnya mati total, dicas juga lampunya nggak nyala."),
				Type870_c.Method6860_d("Kemarin ketumpahan kopi, sekarang nggak mau hidup.")
			},
			Diagnosis = Type870_c.Method6860_d("IC power korslet."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_ic"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[6]
			{
				Method10184_A(),
				Method10193_d(),
				Method10190_c(),
				Method10201_A("part_ic", "IC", Type870_c.Method6860_d("Ganti IC Power")),
				Method10192_A(5),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "lp_panas",
			DeviceId = "laptop",
			Name = Type870_c.Method6860_d("Cepat panas & mati sendiri"),
			Difficulty = 4,
			WorkMinutes = 90,
			PriceMul = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Baru lima menit sudah panas terus mati sendiri."),
				Type870_c.Method6860_d("Kipasnya berisik banget, Mas.")
			},
			Diagnosis = Type870_c.Method6860_d("Debu menumpuk dan pasta termal sudah kering."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_pasta")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10193_d(),
				Method10198_G(),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "bb_dengung",
			DeviceId = "boombox",
			Name = Type870_c.Method6860_d("Suara mendengung"),
			Difficulty = 3,
			WorkMinutes = 55,
			PriceMul = 1.45f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Ada dengung terus di speakernya, Mas, walau volumenya kecil."),
				Type870_c.Method6860_d("Suaranya ada nguuung-nya, ganggu banget.")
			},
			Diagnosis = Type870_c.Method6860_d("Elko filter kering: sinyal audionya beriak."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_capacitor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10191_D(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Elko Filter")),
				Method10192_A(3),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "tv_gulung",
			DeviceId = "tv",
			Name = Type870_c.Method6860_d("Gambar menggulung"),
			Difficulty = 4,
			WorkMinutes = 85,
			PriceMul = 1.4f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Gambarnya jalan terus ke atas, Mas, nggak mau diam."),
				Type870_c.Method6860_d("Gambarnya menggulung, kadang terlipat di tengah.")
			},
			Diagnosis = Type870_c.Method6860_d("Elko osilator vertikal kering: gigi gergajinya cacat."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_capacitor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[6]
			{
				Method10184_A(),
				Method10193_d(),
				Method10191_D(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Elko Vertikal")),
				Method10192_A(3),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "ks_garis",
			DeviceId = "konsol",
			Name = Type870_c.Method6860_d("Gambar bergaris acak"),
			Difficulty = 3,
			WorkMinutes = 60,
			PriceMul = 1.4f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Gambarnya bergaris-garis acak, kadang warnanya hilang."),
				Type870_c.Method6860_d("Layarnya semut semua kalau baru dinyalakan.")
			},
			Diagnosis = Type870_c.Method6860_d("Elko jalur video kering: sinyal sinkronnya berisik."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_capacitor"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10191_D(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Elko Video")),
				Method10192_A(3),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "lp_kedip",
			DeviceId = "laptop",
			Name = Type870_c.Method6860_d("Layar berkedip"),
			Difficulty = 5,
			WorkMinutes = 100,
			PriceMul = 1.35f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Layarnya kedip-kedip terus, Mas, apalagi kalau dicas."),
				Type870_c.Method6860_d("Kadang redup sendiri, padahal baterainya penuh.")
			},
			Diagnosis = Type870_c.Method6860_d("IC regulator rusak: denyut catu layarnya terpotong."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_ic"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[6]
			{
				Method10184_A(),
				Method10193_d(),
				Method10191_D(),
				Method10201_A("part_ic", "IC", Type870_c.Method6860_d("Ganti IC Regulator")),
				Method10192_A(5),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "kipas_gosong",
			DeviceId = "kipas",
			Name = Type870_c.Method6860_d("Dinamo terbakar"),
			Difficulty = 2,
			WorkMinutes = 60,
			PriceMul = 2.2f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Kipasnya bau gosong, Mas, terus mati total."),
				Type870_c.Method6860_d("Tadi keluar asap dari belakang, sekarang nggak mau nyala sama sekali.")
			},
			Diagnosis = Type870_c.Method6860_d("Kumparan dinamo terbakar: harus digulung ulang."),
			Parts = new Type1088_b[2]
			{
				new Type1088_b("part_wire"),
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10190_c(),
				Method10194_E(),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "setrika_kabel",
			DeviceId = "setrika",
			Name = Type870_c.Method6860_d("Kabel putus di pangkal"),
			Difficulty = 1,
			WorkMinutes = 35,
			PriceMul = 1.3f,
			Weight = 1.3f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Setrikanya nyala-mati kalau kabelnya kegoyang, Mas."),
				Type870_c.Method6860_d("Kabelnya sudah getas di dekat setrikanya, kemarin sempat keluar percikan.")
			},
			Diagnosis = Type870_c.Method6860_d("Kabel putus di dalam, tepat di pangkal setrika: dipotong, dikupas, disambung lagi."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[5]
			{
				Method10184_A(),
				Method10190_c(),
				Method10195_e(),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "setrika_dingin",
			DeviceId = "setrika",
			Name = Type870_c.Method6860_d("Tidak mau panas"),
			Difficulty = 1,
			WorkMinutes = 30,
			PriceMul = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Setrikanya nggak panas sama sekali, Mas, lampunya juga mati."),
				Type870_c.Method6860_d("Sudah dicolok lama tetap dingin, baju nggak ada yang licin.")
			},
			Diagnosis = Type870_c.Method6860_d("Sekring termal setrika putus."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_fuse")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10190_c(),
				Method10201_A("part_fuse", "Fuse", Type870_c.Method6860_d("Ganti Sekring Termal")),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "setrika_kendor",
			DeviceId = "setrika",
			Name = Type870_c.Method6860_d("Kadang panas kadang tidak"),
			Difficulty = 1,
			WorkMinutes = 20,
			PriceMul = 0.85f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Kadang panas kadang nggak, Mas, harus digetok dulu."),
				Type870_c.Method6860_d("Lagi dipakai nyetrika tiba-tiba dingin sendiri.")
			},
			Diagnosis = Type870_c.Method6860_d("Solderan kabel di terminal setrika retak."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_solder")
			},
			Steps = new Type1087_B[3]
			{
				Method10184_A(),
				Method10192_A(2),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "ks_hdmi",
			DeviceId = "konsol",
			Name = Type870_c.Method6860_d("Tidak ada gambar di TV"),
			Difficulty = 4,
			WorkMinutes = 70,
			PriceMul = 1.7f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Konsolnya nyala, Mas, tapi di TV nggak ada gambar sama sekali."),
				Type870_c.Method6860_d("Kabel HDMI-nya harus diganjal dulu baru muncul gambar. Portnya goyang.")
			},
			Diagnosis = Type870_c.Method6860_d("Port HDMI rusak: kakinya patah dan lepas dari papan."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_hdmi")
			},
			Steps = new Type1087_B[3]
			{
				Method10184_A(),
				Method10196_F(),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "lp_korslet",
			DeviceId = "laptop",
			Name = Type870_c.Method6860_d("Mati total kena tumpahan"),
			Difficulty = 5,
			WorkMinutes = 95,
			PriceMul = 1.6f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Laptopnya ketumpahan teh, Mas. Sekarang mati total."),
				Type870_c.Method6860_d("Lampu chargernya langsung mati kalau dicolok ke laptop.")
			},
			Diagnosis = Type870_c.Method6860_d("MOSFET jalur daya korslet ke ground."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_transistor")
			},
			Steps = new Type1087_B[4]
			{
				Method10184_A(),
				Method10197_f(),
				Method10201_A("part_transistor", "Q", Type870_c.Method6860_d("Ganti MOSFET Korslet")),
				Method10184_A(true)
			}
		},
		new Type1090_c
		{
			Id = "lp_lemot",
			DeviceId = "laptop",
			Name = Type870_c.Method6860_d("Lemot & banyak iklan"),
			Difficulty = 3,
			WorkMinutes = 70,
			PriceMul = 0.6f,
			Weight = 1f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Laptopnya lemot banget, Mas, terus muncul iklan sendiri."),
				Type870_c.Method6860_d("Tiap nyala lama sekali, banyak program aneh yang ikut terbuka.")
			},
			Diagnosis = Type870_c.Method6860_d("Sistem penuh program sampah: instal ulang dan pasang program yang dibutuhkan."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_lisensi")
			},
			Steps = new Type1087_B[1] { Method10199_A(true) }
		},
		new Type1090_c
		{
			Id = "lp_software",
			DeviceId = "laptop",
			Name = Type870_c.Method6860_d("Minta dipasang program"),
			Difficulty = 2,
			WorkMinutes = 35,
			PriceMul = 0.35f,
			Weight = 0.9f,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Laptop baru, Mas, masih kosong. Tolong isikan programnya."),
				Type870_c.Method6860_d("Baru beli, belum ada program apa-apa. Bisa dipasangkan?")
			},
			Diagnosis = Type870_c.Method6860_d("Laptop baru: pasang program sesuai kebutuhan pelanggan."),
			Steps = new Type1087_B[1] { Method10199_A(false) }
		},
		new Type1090_c
		{
			Id = "rc_mentah",
			DeviceId = "ricecooker",
			Name = Type870_c.Method6860_d("Nasi masih mentah"),
			Difficulty = 2,
			WorkMinutes = 50,
			PriceMul = 1.9f,
			Weight = 0.9f,
			EveryShop = true,
			Complaints = new string[2]
			{
				Type870_c.Method6860_d("Baru ditekan sebentar, tuasnya udah naik lagi, Mas."),
				Type870_c.Method6860_d("Nasinya masih keras, padahal lampunya sudah pindah ke warm.")
			},
			Diagnosis = Type870_c.Method6860_d("Termostat magnet lemah: cetreknya terlalu cepat."),
			Parts = new Type1088_b[1]
			{
				new Type1088_b("part_magnet")
			},
			Steps = new Type1087_B[3]
			{
				Method10184_A(false, true),
				Method10200_g(),
				Method10184_A(true, true)
			}
		},
		new Type1090_c
		{
			Id = "pc_rakit",
			DeviceId = "pc",
			Name = Type870_c.Method6860_d("Rakit baru"),
			Difficulty = 4,
			WorkMinutes = 180,
			PriceMul = 1f,
			Complaints = new string[1] { Type870_c.Method6860_d("Mau rakit PC, Mas.") },
			Diagnosis = Type870_c.Method6860_d("Rakitan baru sesuai pesanan."),
			Steps = Type1322_y.field13059_A
		}
	};

	public static readonly Type1095_e[] field11245_A = new Type1095_e[52]
	{
		new Type1095_e
		{
			Id = "plant",
			Name = Type870_c.Method6860_d("Tanaman Hias"),
			Desc = Type870_c.Method6860_d("Ruang tunggu lebih asri. Pelanggan sedikit lebih sabar."),
			Price = 90000L,
			Category = UpgradeCategory.Toko,
			PatienceMul = 1.06f,
			Icon = Method10182_A("up_plant")
		},
		new Type1095_e
		{
			Id = "notice",
			Name = Type870_c.Method6860_d("Papan Promo"),
			Desc = Type870_c.Method6860_d("Papan pengumuman & promo. Pelanggan +10%."),
			Price = 120000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Toko,
			CustomerMul = 1.1f,
			Icon = Method10182_A("up_notice")
		},
		new Type1095_e
		{
			Id = "chairs2",
			Name = Type870_c.Method6860_d("Kursi Tunggu Tambahan"),
			Desc = Type870_c.Method6860_d("+2 kursi tunggu."),
			Price = 180000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Toko,
			ExtraSeats = 2,
			PatienceMul = 1.05f,
			Icon = Method10182_A("up_chairs")
		},
		new Type1095_e
		{
			Id = "kipas",
			Name = Type870_c.Method6860_d("Kipas Angin Berdiri"),
			Desc = Type870_c.Method6860_d("Toko lebih adem. Kesabaran pelanggan +15%."),
			Price = 220000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Toko,
			PatienceMul = 1.15f,
			NeedsLand = true,
			Icon = Method10182_A("up_kipas")
		},
		new Type1095_e
		{
			Id = "lampu",
			Name = Type870_c.Method6860_d("Lampu Kerja LED"),
			Desc = Type870_c.Method6860_d("Meja kerja lebih terang. Semua minigame sedikit lebih mudah."),
			Price = 160000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Toko,
			LeniencyAdd = 0.08f,
			NeedsLand = true,
			Icon = Method10182_A("up_lampu")
		},
		new Type1095_e
		{
			Id = "komputer",
			Name = Type870_c.Method6860_d("Lapak POS: Stok Pintar"),
			Desc = Type870_c.Method6860_d("Stok minimum per part, peringatan menipis, pesan sampai batas."),
			Price = 300000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Toko,
			Icon = Method10182_A("up_komputer")
		},
		new Type1095_e
		{
			Id = "absensi",
			Name = Type870_c.Method6860_d("Lapak POS: Absensi"),
			Desc = Type870_c.Method6860_d("Tak ada lagi telat dan bolos. Cuti diajukan, gaji ikut hadir."),
			Price = 500000L,
			UnlockLevel = 3,
			Category = UpgradeCategory.Toko,
			Icon = Method10182_A("up_komputer")
		},
		new Type1095_e
		{
			Id = "transaksi",
			Name = Type870_c.Method6860_d("Lapak POS: Transaksi"),
			Desc = Type870_c.Method6860_d("Terima QRIS dan jual paket data di konter. Semua transaksi tercatat."),
			Price = 400000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Toko,
			Icon = Method10182_A("up_komputer")
		},
		new Type1095_e
		{
			Id = "rak2",
			Name = Type870_c.Method6860_d("Rak Antrian Tambahan"),
			Desc = Type870_c.Method6860_d("Kapasitas antrian servis naik dari 4 jadi 6 perangkat."),
			Price = 350000L,
			UnlockLevel = 3,
			Category = UpgradeCategory.Toko,
			ExtraQueue = 2,
			NeedsLand = true,
			Icon = Method10182_A("up_rak")
		},
		new Type1095_e
		{
			Id = "neon",
			Name = Type870_c.Method6860_d("Papan Neon \"SERVIS\""),
			Desc = Type870_c.Method6860_d("Terlihat dari jalan raya. Pelanggan +25%."),
			Price = 450000L,
			UnlockLevel = 3,
			Category = UpgradeCategory.Toko,
			CustomerMul = 1.25f,
			Icon = Method10182_A("up_neon")
		},
		new Type1095_e
		{
			Id = "ac",
			Name = Type870_c.Method6860_d("AC Split"),
			Desc = Type870_c.Method6860_d("Sejuk dan nyaman. Kesabaran pelanggan +40%."),
			Price = 1200000L,
			DailyCost = 15000L,
			UnlockLevel = 4,
			Category = UpgradeCategory.Toko,
			PatienceMul = 1.4f,
			Icon = Method10182_A("up_ac")
		},
		new Type1095_e
		{
			Id = "staff_kasir",
			Name = Type870_c.Method6860_d("Rekrut Kasir: Pak Budi"),
			Desc = Type870_c.Method6860_d("Melayani pelanggan di konter mengikuti perintahmu (harga wajar)."),
			Price = 400000L,
			DailyCost = 70000L,
			UnlockLevel = 3,
			Category = UpgradeCategory.Staf,
			Icon = Method10182_A("up_kasir")
		},
		new Type1095_e
		{
			Id = "staff_asisten",
			Name = Type870_c.Method6860_d("Rekrut Asisten: Yoga"),
			Desc = Type870_c.Method6860_d("Mengerjakan servis ringan (tingkat 1-2) sendiri. Bisa dikursuskan dan naik pangkat."),
			Price = 750000L,
			DailyCost = 90000L,
			UnlockLevel = 4,
			Category = UpgradeCategory.Staf,
			NeedsLand = true,
			Icon = Method10182_A("up_asisten")
		},
		new Type1095_e
		{
			Id = "staff_teknisi_hp",
			Name = Type870_c.Method6860_d("Rekrut Teknisi Gadget: Dimas"),
			Desc = Type870_c.Method6860_d("Ahli HP sejak hari pertama. Konsol dan laptop lewat kursus."),
			Price = 1800000L,
			DailyCost = 120000L,
			UnlockLevel = 5,
			Category = UpgradeCategory.Staf,
			NeedsLand = true,
			Icon = Method10182_A("up_teknisi_hp")
		},
		new Type1095_e
		{
			Id = "staff_teknisi_tv",
			Name = Type870_c.Method6860_d("Rekrut Teknisi TV & Radio: Pak Slamet"),
			Desc = Type870_c.Method6860_d("Ahli radio dan tape. TV, kipas, rice cooker lewat kursus."),
			Price = 2400000L,
			DailyCost = 150000L,
			UnlockLevel = 7,
			Category = UpgradeCategory.Staf,
			NeedsLand = true,
			Icon = Method10182_A("up_teknisi_tv")
		},
		new Type1095_e
		{
			Id = "garansi",
			Name = Type870_c.Method6860_d("Program Garansi 30 Hari"),
			Desc = Type870_c.Method6860_d("Kenaikan reputasi +25%. Klaim garansi yang benar wajib dilayani."),
			Price = 300000L,
			UnlockLevel = 3,
			Category = UpgradeCategory.Usaha,
			RepGainMul = 1.25f,
			Icon = Method10182_A("up_garansi")
		},
		new Type1095_e
		{
			Id = "promo",
			Name = Type870_c.Method6860_d("Iklan Radio Lokal"),
			Desc = Type870_c.Method6860_d("Nama toko disebut tiap pagi. Pelanggan +15%."),
			Price = 250000L,
			UnlockLevel = 3,
			Category = UpgradeCategory.Usaha,
			CustomerMul = 1.15f,
			Icon = Method10182_A("up_promo")
		},
		new Type1095_e
		{
			Id = "lahan",
			Name = Type870_c.Method6860_d("Sewa Ruko Sebelah"),
			Desc = Type870_c.Method6860_d("Meja kerja besar, antrian 4 servisan, bisa terima TV & laptop."),
			Price = 2500000L,
			UnlockLevel = 4,
			Category = UpgradeCategory.Perabot,
			Icon = Method10182_A("up_lahan")
		},
		new Type1095_e
		{
			Id = "f_kursi",
			Name = Type870_c.Method6860_d("Kursi Tunggu"),
			Desc = Type870_c.Method6860_d("Dua kursi lagi di deretan tunggu."),
			Price = 90000L,
			Category = UpgradeCategory.Perabot,
			ExtraSeats = 2,
			Icon = Method10182_A("up_f_kursi")
		},
		new Type1095_e
		{
			Id = "f_kipasdinding",
			Name = Type870_c.Method6860_d("Kipas Dinding"),
			Desc = Type870_c.Method6860_d("Sudut tunggu tidak gerah lagi. Kesabaran pelanggan +6%."),
			Price = 120000L,
			Category = UpgradeCategory.Perabot,
			PatienceMul = 1.06f,
			Icon = Method10182_A("up_f_kipasdinding")
		},
		new Type1095_e
		{
			Id = "f_teras",
			Name = Type870_c.Method6860_d("Bangku Teras"),
			Desc = Type870_c.Method6860_d("Bangku di depan toko dan tempat payung. Pelanggan +6%."),
			Price = 150000L,
			Category = UpgradeCategory.Perabot,
			CustomerMul = 1.06f,
			Icon = Method10182_A("up_f_teras")
		},
		new Type1095_e
		{
			Id = "f_dispenser",
			Name = Type870_c.Method6860_d("Dispenser Air"),
			Desc = Type870_c.Method6860_d("Air minum untuk yang menunggu. Kesabaran pelanggan +8%."),
			Price = 200000L,
			Category = UpgradeCategory.Perabot,
			PatienceMul = 1.08f,
			Icon = Method10182_A("up_f_dispenser")
		},
		new Type1095_e
		{
			Id = "f_baca",
			Name = Type870_c.Method6860_d("Sudut Baca"),
			Desc = Type870_c.Method6860_d("Dua kursi, meja kecil, dan majalah. Kesabaran pelanggan +4%."),
			Price = 180000L,
			UnlockLevel = 2,
			Category = UpgradeCategory.Perabot,
			ExtraSeats = 2,
			PatienceMul = 1.04f,
			Icon = Method10182_A("up_f_baca")
		},
		new Type1095_e
		{
			Id = "f_rakpajang",
			Name = Type870_c.Method6860_d("Rak Pajang Kedua"),
			Desc = Type870_c.Method6860_d("Rak selesai muat 2 perangkat lagi. Pelanggan +5%."),
			Price = 300000L,
			Category = UpgradeCategory.Perabot,
			ExtraDone = 2,
			CustomerMul = 1.05f,
			NeedsLand = true,
			Icon = Method10182_A("up_f_rakpajang")
		},
		new Type1095_e
		{
			Id = "f_poster",
			Name = Type870_c.Method6860_d("Poster & Kalender"),
			Desc = Type870_c.Method6860_d("Dinding bengkel tidak polos lagi. Kenaikan reputasi +5%."),
			Price = 120000L,
			Category = UpgradeCategory.Perabot,
			RepGainMul = 1.05f,
			NeedsLand = true,
			Icon = Method10182_A("up_f_poster")
		},
		new Type1095_e
		{
			Id = "f_kulkas",
			Name = Type870_c.Method6860_d("Kulkas"),
			Desc = Type870_c.Method6860_d("Es teh selalu ada: kerja lebih segar. Semua minigame sedikit lebih mudah."),
			Price = 350000L,
			Category = UpgradeCategory.Perabot,
			LeniencyAdd = 0.03f,
			NeedsLand = true,
			Icon = Method10182_A("up_f_kulkas")
		},
		new Type1095_e
		{
			Id = "lantai2",
			Name = Type870_c.Method6860_d("Renovasi Lantai Atas"),
			Desc = Type870_c.Method6860_d("Tangga di bengkel dan kamar Mas Raka di atas toko."),
			Price = 40000000L,
			UnlockLevel = 7,
			Category = UpgradeCategory.Loteng,
			NeedsLand = true,
			Icon = Method10182_A("up_lantai2")
		},
		new Type1095_e
		{
			Id = "k_kasur",
			Name = Type870_c.Method6860_d("Kasur Busa"),
			Desc = Type870_c.Method6860_d("Lebih empuk dari tikar. Capek sehabis lembur -25%."),
			Price = 4000000L,
			Category = UpgradeCategory.Loteng,
			TiredMul = 0.75f,
			Icon = Method10182_A("up_k_kasur")
		},
		new Type1095_e
		{
			Id = "k_springbed",
			Name = Type870_c.Method6860_d("Springbed"),
			Desc = Type870_c.Method6860_d("Ranjang sungguhan. Capek sehabis lembur -50%."),
			Price = 12000000L,
			Category = UpgradeCategory.Loteng,
			TiredMul = 0.5f,
			Icon = Method10182_A("up_k_springbed")
		},
		new Type1095_e
		{
			Id = "k_nakas",
			Name = Type870_c.Method6860_d("Nakas & Lampu Tidur"),
			Desc = Type870_c.Method6860_d("Meja kecil di samping kasur, dengan lampu dan jam weker."),
			Price = 1600000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_nakas")
		},
		new Type1095_e
		{
			Id = "k_lemari",
			Name = Type870_c.Method6860_d("Lemari Pakaian"),
			Desc = Type870_c.Method6860_d("Dua pintu. Baju tidak lagi digantung di paku."),
			Price = 5000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_lemari")
		},
		new Type1095_e
		{
			Id = "k_meja",
			Name = Type870_c.Method6860_d("Meja & Kursi"),
			Desc = Type870_c.Method6860_d("Tempat menulis nota, membaca skema, dan menaruh kopi."),
			Price = 3600000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_meja")
		},
		new Type1095_e
		{
			Id = "k_rakbuku",
			Name = Type870_c.Method6860_d("Rak Buku"),
			Desc = Type870_c.Method6860_d("Buku servis, majalah elektronika lama, dan satu pot kecil."),
			Price = 2400000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_rakbuku")
		},
		new Type1095_e
		{
			Id = "k_tanaman",
			Name = Type870_c.Method6860_d("Tanaman Kamar"),
			Desc = Type870_c.Method6860_d("Beberapa pot hijau di sudut kamar."),
			Price = 1000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_tanaman")
		},
		new Type1095_e
		{
			Id = "k_sofa",
			Name = Type870_c.Method6860_d("Kursi Santai & Meja Kopi"),
			Desc = Type870_c.Method6860_d("Dua kursi dan meja rendah untuk duduk sehabis tutup toko."),
			Price = 6000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_sofa")
		},
		new Type1095_e
		{
			Id = "k_karpet_a",
			Name = Type870_c.Method6860_d("Karpet Klasik"),
			Desc = Type870_c.Method6860_d("Motif hangat seperti di ruang tamu nenek."),
			Price = 1800000L,
			Category = UpgradeCategory.Loteng,
			Group = "karpet",
			Icon = Method10182_A("up_k_karpet_a")
		},
		new Type1095_e
		{
			Id = "k_karpet_b",
			Name = Type870_c.Method6860_d("Karpet Retro"),
			Desc = Type870_c.Method6860_d("Jingga, cokelat, dan toska ala tahun 70-an."),
			Price = 1800000L,
			Category = UpgradeCategory.Loteng,
			Group = "karpet",
			Icon = Method10182_A("up_k_karpet_b")
		},
		new Type1095_e
		{
			Id = "k_karpet_c",
			Name = Type870_c.Method6860_d("Karpet Gamer"),
			Desc = Type870_c.Method6860_d("Gelap dengan garis neon."),
			Price = 1800000L,
			Category = UpgradeCategory.Loteng,
			Group = "karpet",
			Icon = Method10182_A("up_k_karpet_c")
		},
		new Type1095_e
		{
			Id = "k_gorden_a",
			Name = Type870_c.Method6860_d("Gorden Klasik"),
			Desc = Type870_c.Method6860_d("Kain krem bermotif untuk kedua jendela."),
			Price = 1200000L,
			Category = UpgradeCategory.Loteng,
			Group = "gorden",
			Icon = Method10182_A("up_k_gorden_a")
		},
		new Type1095_e
		{
			Id = "k_gorden_b",
			Name = Type870_c.Method6860_d("Gorden Retro"),
			Desc = Type870_c.Method6860_d("Jingga tua bergaris untuk kedua jendela."),
			Price = 1200000L,
			Category = UpgradeCategory.Loteng,
			Group = "gorden",
			Icon = Method10182_A("up_k_gorden_b")
		},
		new Type1095_e
		{
			Id = "k_gorden_c",
			Name = Type870_c.Method6860_d("Gorden Gamer"),
			Desc = Type870_c.Method6860_d("Gelap dan tebal: kamar tetap redup di siang hari."),
			Price = 1200000L,
			Category = UpgradeCategory.Loteng,
			Group = "gorden",
			Icon = Method10182_A("up_k_gorden_c")
		},
		new Type1095_e
		{
			Id = "k_poster_a",
			Name = Type870_c.Method6860_d("Poster Klasik"),
			Desc = Type870_c.Method6860_d("Lukisan pemandangan dan foto berbingkai."),
			Price = 1000000L,
			Category = UpgradeCategory.Loteng,
			Group = "poster",
			Icon = Method10182_A("up_k_poster_a")
		},
		new Type1095_e
		{
			Id = "k_poster_b",
			Name = Type870_c.Method6860_d("Poster Retro"),
			Desc = Type870_c.Method6860_d("Cetakan bergaya iklan elektronik tempo dulu."),
			Price = 1000000L,
			Category = UpgradeCategory.Loteng,
			Group = "poster",
			Icon = Method10182_A("up_k_poster_b")
		},
		new Type1095_e
		{
			Id = "k_poster_c",
			Name = Type870_c.Method6860_d("Poster Gamer"),
			Desc = Type870_c.Method6860_d("Cetakan piksel dan neon."),
			Price = 1000000L,
			Category = UpgradeCategory.Loteng,
			Group = "poster",
			Icon = Method10182_A("up_k_poster_c")
		},
		new Type1095_e
		{
			Id = "k_mejaproyek",
			Name = Type870_c.Method6860_d("Meja Proyek"),
			Desc = Type870_c.Method6860_d("Meja kerja dan rak untuk dua rongsokan. Pak loak mulai mampir."),
			Price = 12000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_mejaproyek")
		},
		new Type1095_e
		{
			Id = "k_rakpajang1",
			Name = Type870_c.Method6860_d("Rak Pajang"),
			Desc = Type870_c.Method6860_d("Tempat tiga barang hasil restorasi. Yang dipajang bisa dinyalakan."),
			Price = 6000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_rakpajang")
		},
		new Type1095_e
		{
			Id = "k_rakpajang2",
			Name = Type870_c.Method6860_d("Rak Pajang 2"),
			Desc = Type870_c.Method6860_d("Tiga tempat lagi untuk koleksimu."),
			Price = 6000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_rakpajang")
		},
		new Type1095_e
		{
			Id = "k_rakpajang3",
			Name = Type870_c.Method6860_d("Rak Pajang 3"),
			Desc = Type870_c.Method6860_d("Tiga tempat lagi: sembilan barang semuanya."),
			Price = 6000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_rakpajang")
		},
		new Type1095_e
		{
			Id = "k_lemaripart",
			Name = Type870_c.Method6860_d("Lemari Part Lawas"),
			Desc = Type870_c.Method6860_d("Laci-laci kecil untuk part lawas: muat dua belas, bukan empat."),
			Price = 8000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_lemaripart")
		},
		new Type1095_e
		{
			Id = "k_lampuproyek",
			Name = Type870_c.Method6860_d("Lampu Meja Proyek"),
			Desc = Type870_c.Method6860_d("Lampu berkaca pembesar. Kerja di Meja Proyek sedikit lebih mudah."),
			Price = 3000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_lampuproyek")
		},
		new Type1095_e
		{
			Id = "k_klub",
			Name = Type870_c.Method6860_d("Keanggotaan Klub Antika"),
			Desc = Type870_c.Method6860_d("Kolektor naik ke rak pajangmu dan membayar nilai penuh."),
			Price = 20000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_klub")
		},
		new Type1095_e
		{
			Id = "k_papankoleksi",
			Name = Type870_c.Method6860_d("Papan Koleksi"),
			Desc = Type870_c.Method6860_d("Foto tiap barang di Buku Koleksi dan pita tiap set, di dinding atas rak rongsokan."),
			Price = 8000000L,
			Category = UpgradeCategory.Loteng,
			Icon = Method10182_A("up_k_papankoleksi")
		}
	};

	public const string field11246_K = "lantai2";

	public const string field11247_k = "lahan";

	public static readonly Type1096_F[] field11248_A = new Type1096_F[7]
	{
		new Type1096_F
		{
			Id = "kakek",
			Model = "res://assets/models/chars/char_kakek.glb",
			Voice = "kakek",
			PatienceMul = 1.3f,
			BudgetMul = 0.9f,
			Weight = 1f,
			Names = new string[5] { "Pak Slamet", "Mbah Karto", "Pak Harjo", "Pak Wiryo", "Mbah Darmo" },
			Likes = new Dictionary<string, float>
			{
				["radio"] = 2.5f,
				["tv"] = 1.8f,
				["kipas"] = 1.3f,
				["hp"] = 0.4f,
				["laptop"] = 0.1f,
				["konsol"] = 0.1f
			}
		},
		new Type1096_F
		{
			Id = "bapak_topi",
			Model = "res://assets/models/chars/char_bapak_topi.glb",
			Voice = "bapak",
			PatienceMul = 1f,
			BudgetMul = 1f,
			Weight = 1f,
			Names = new string[5] { "Pak Bambang", "Pak Sutrisno", "Pak Joko", "Pak Agus", "Pak Wahyu" },
			Likes = new Dictionary<string, float>
			{
				["radio"] = 1.5f,
				["tv"] = 1.5f,
				["boombox"] = 1.6f,
				["kipas"] = 1.2f
			}
		},
		new Type1096_F
		{
			Id = "bapak_batik",
			Model = "res://assets/models/chars/char_bapak_batik.glb",
			Voice = "bapak",
			PatienceMul = 0.9f,
			BudgetMul = 1.3f,
			Weight = 0.8f,
			Names = new string[4] { "Pak Haji Mahmud", "Pak Rahmat", "Pak Yusuf", "Pak Hendra" },
			Likes = new Dictionary<string, float>
			{
				["tv"] = 1.6f,
				["laptop"] = 1.4f,
				["hp"] = 1.2f
			}
		},
		new Type1096_F
		{
			Id = "ibu_hijab",
			Model = "res://assets/models/chars/char_ibu_hijab.glb",
			Voice = "ibu",
			PatienceMul = 1f,
			BudgetMul = 0.82f,
			Weight = 1.1f,
			Names = new string[5] { "Bu Siti", "Bu Aminah", "Bu Nur", "Bu Fatimah", "Bu Wati" },
			Likes = new Dictionary<string, float>
			{
				["ricecooker"] = 3f,
				["kipas"] = 1.8f,
				["setrika"] = 2.2f,
				["hp"] = 1.2f,
				["konsol"] = 0.2f
			}
		},
		new Type1096_F
		{
			Id = "pemuda",
			Model = "res://assets/models/chars/char_pemuda.glb",
			Voice = "pemuda",
			PatienceMul = 0.8f,
			BudgetMul = 1f,
			Weight = 1f,
			Names = new string[5] { "Mas Dimas", "Mas Rizky", "Mas Bayu", "Mas Fajar", "Mas Andi" },
			Likes = new Dictionary<string, float>
			{
				["hp"] = 2.2f,
				["konsol"] = 2f,
				["laptop"] = 1.6f,
				["radio"] = 0.3f
			}
		},
		new Type1096_F
		{
			Id = "mbak",
			Model = "res://assets/models/chars/char_mbak.glb",
			Voice = "mbak",
			PatienceMul = 0.9f,
			BudgetMul = 1.1f,
			Weight = 1f,
			Names = new string[5] { "Mbak Ayu", "Mbak Rina", "Mbak Dewi", "Mbak Putri", "Mbak Lia" },
			Likes = new Dictionary<string, float>
			{
				["hp"] = 2.4f,
				["laptop"] = 1.7f,
				["ricecooker"] = 1.2f,
				["setrika"] = 1.3f,
				["radio"] = 0.3f
			}
		},
		new Type1096_F
		{
			Id = "pelajar",
			Model = "res://assets/models/chars/char_pelajar.glb",
			Voice = "pelajar",
			PatienceMul = 0.8f,
			BudgetMul = 0.7f,
			Weight = 0.6f,
			Names = new string[4] { "Dek Rafi", "Dek Farel", "Dek Gilang", "Dek Bima" },
			Likes = new Dictionary<string, float>
			{
				["hp"] = 2f,
				["konsol"] = 2.4f,
				["radio"] = 0.2f,
				["tv"] = 0.3f,
				["setrika"] = 0.3f
			}
		}
	};

	public const string field11249_L = "res://assets/models/chars/char_tech.glb";

	public const string field11250_l = "res://assets/models/chars/char_kasir.glb";

	public const string field11251_M = "res://assets/models/chars/char_anak.glb";

	public const string field11252_m = "Naila";

	public const string field11253_N = "res://assets/models/chars/char_asisten.glb";

	public const string field11254_n = "res://assets/models/chars/char_kurir.glb";

	public const string field11255_O = "res://assets/models/chars/char_loak.glb";

	public const string field11256_o = "res://assets/models/events/prop_gerobak_loak.glb";

	public const string field11257_P = "Mas Raka";

	public const string field11258_p = "Pak Budi";

	public const string field11259_Q = "Yoga";

	public const string field11260_q = "Sosy's Workbench";

	public static readonly Type1097_f[] field11261_A = new Type1097_f[7]
	{
		new Type1097_f
		{
			Level = 1,
			XpNeeded = 0,
			Title = Type870_c.Method6860_d("Bengkel Rintisan")
		},
		new Type1097_f
		{
			Level = 2,
			XpNeeded = 40,
			Title = Type870_c.Method6860_d("Tukang Servis Kampung")
		},
		new Type1097_f
		{
			Level = 3,
			XpNeeded = 140,
			Title = Type870_c.Method6860_d("Langganan Warga")
		},
		new Type1097_f
		{
			Level = 4,
			XpNeeded = 360,
			Title = Type870_c.Method6860_d("Teknisi Andalan")
		},
		new Type1097_f
		{
			Level = 5,
			XpNeeded = 780,
			Title = Type870_c.Method6860_d("Bengkel Terpercaya")
		},
		new Type1097_f
		{
			Level = 6,
			XpNeeded = 1450,
			Title = Type870_c.Method6860_d("Jagoan Elektronik")
		},
		new Type1097_f
		{
			Level = 7,
			XpNeeded = 2800,
			Title = Type870_c.Method6860_d("Legenda Servis Kota")
		}
	};

	private static Dictionary<string, Type1089_C> field11262_A;

	private static Dictionary<string, Type1090_c> field11263_A;

	private static Dictionary<string, Type1091_D> field11264_A;

	private static Dictionary<string, Type1093_E> field11265_A;

	private static Dictionary<string, Type1095_e> field11266_A;

	private static Dictionary<string, Type1096_F> field11267_A;

	public static readonly Type1096_F field11268_A = new Type1096_F
	{
		Id = "kurir",
		Model = "res://assets/models/chars/char_kurir.glb",
		Voice = "kurir",
		PatienceMul = 0.7f,
		BudgetMul = 1f,
		Weight = 0f,
		Names = new string[1] { Type870_c.Method6860_d("Kurir") }
	};

	public static readonly Type1096_F field11269_a = new Type1096_F
	{
		Id = "anak_budi",
		Model = "res://assets/models/chars/char_anak.glb",
		Voice = "anak",
		PatienceMul = 1.4f,
		BudgetMul = 1f,
		Weight = 0f,
		Names = new string[1] { "Naila" }
	};

	public const string field11270_R = "Wong Baim";

	public const string field11271_r = "res://assets/models/chars/char_wongbaim.glb";

	public const string field11272_S = "res://assets/models/devices/dev_smartphone.glb";

	public const string field11273_s = "Mas Jeki";

	public const string field11274_T = "res://assets/models/chars/char_oknum.glb";

	public static readonly Type1096_F field11275_B = new Type1096_F
	{
		Id = "oknum",
		Model = "res://assets/models/chars/char_oknum.glb",
		Voice = "pemuda",
		PatienceMul = 1.2f,
		BudgetMul = 1f,
		Weight = 0f,
		Names = new string[1] { "Mas Jeki" }
	};

	public static int MaxLevel => field11261_A.Length;

	public static string Method10182_A(string P_0)
	{
		return "res://assets/icons/" + P_0 + ".png";
	}

	private static Type1087_B Method10183_A(string P_0, bool P_1 = false)
	{
		Type1087_B type1087_B = new Type1087_B
		{
			Kind = StepKind.Screws,
			Tool = "obeng",
			Target = P_0,
			Count = Type256_U.Method1868_c(P_0),
			Closing = P_1,
			Weight = (P_1 ? 0.6f : 0.8f),
			Title = ((P_0 == "Flex_Batt") ? (P_1 ? Type870_c.Method6860_d("Pasang Sekrup Konektor") : Type870_c.Method6860_d("Buka Sekrup Konektor")) : ((!(P_0 == "Port")) ? (P_1 ? Type870_c.Method6860_d("Pasang Pelat & Sekrup") : Type870_c.Method6860_d("Buka Sekrup Pelat")) : (P_1 ? Type870_c.Method6860_d("Pasang Sekrup Papan Cas") : Type870_c.Method6860_d("Buka Sekrup Papan Cas")))),
			Instruction = (P_1 ? Type870_c.Method6860_d("[Tahan LMB] di tiap lubang sekrup. Lepas saat jarum di zona HIJAU agar tidak slek.") : Type870_c.Method6860_d("[Tahan LMB] di tiap sekrup. Lepas saat jarum di zona HIJAU agar kepala sekrup tidak rusak."))
		};
		return type1087_B;
	}

	private static Type1087_B Method10184_A(bool P_0 = false, bool P_1 = false)
	{
		return new Type1087_B
		{
			Kind = StepKind.Screws,
			Tool = "obeng",
			Count = (P_1 ? 3 : 4),
			Closing = P_0,
			Target = "CoverScrew",
			Weight = (P_0 ? 0.6f : 0.8f),
			Title = ((!P_1) ? (P_0 ? Type870_c.Method6860_d("Pasang Cover Belakang") : Type870_c.Method6860_d("Buka Cover Belakang")) : (P_0 ? Type870_c.Method6860_d("Pasang Cover Bawah") : Type870_c.Method6860_d("Buka Cover Bawah"))),
			Instruction = (P_0 ? Type870_c.Method6860_d("[Tahan LMB] di tiap lubang sekrup. Lepas saat jarum di zona HIJAU agar tidak slek.") : Type870_c.Method6860_d("[Tahan LMB] di tiap sekrup cover. Lepas saat jarum di zona HIJAU agar kepala sekrup tidak rusak."))
		};
	}

	private static Type1087_B Method10185_A()
	{
		return new Type1087_B
		{
			Kind = StepKind.Heat,
			Tool = "heatgun",
			Weight = 0.8f,
			Title = Type870_c.Method6860_d("Panaskan Lem Casing (Heat Gun)"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] dan gerakkan heat gun mengelilingi tepi casing. Jaga suhu di zona HIJAU.")
		};
	}

	private static Type1087_B Method10186_a()
	{
		return new Type1087_B
		{
			Kind = StepKind.Pry,
			Tool = "suction",
			Weight = 1f,
			Title = Type870_c.Method6860_d("Angkat & Congkel Casing Belakang"),
			Instruction = Type870_c.Method6860_d("Tempel suction cup dan [Tahan LMB + Tarik] perlahan. Lalu pakai spudger: [Klik] tiap pengait tepat saat penanda melewatinya.")
		};
	}

	private static Type1087_B Method10187_B()
	{
		return new Type1087_B
		{
			Kind = StepKind.PullTab,
			Tool = "pinset",
			Weight = 1.4f,
			Title = Type870_c.Method6860_d("Cabut Baterai Kembung (Pull-Tab Removal)"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] di pull-tab, tarik ke bawah sampai jarum di HIJAU.\nTekan tombol yang menyala.")
		};
	}

	private static Type1087_B Method10188_b()
	{
		return new Type1087_B
		{
			Kind = StepKind.Seal,
			Tool = "lem",
			Weight = 0.7f,
			Title = Type870_c.Method6860_d("Rekatkan Casing Kembali"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] dan telusuri tepi casing dengan perekat. Jaga kecepatan tetap stabil.")
		};
	}

	private static Type1087_B Method10189_C()
	{
		return new Type1087_B
		{
			Kind = StepKind.Quiz,
			Tool = "multimeter",
			Weight = 1f,
			Title = Type870_c.Method6860_d("Tes Nilai Resistor"),
			Instruction = Type870_c.Method6860_d("Tempelkan probe ke kedua kaki resistor, baca gelang warna, lalu pilih nilainya.")
		};
	}

	private static Type1087_B Method10190_c()
	{
		return new Type1087_B
		{
			Kind = StepKind.Probe,
			Tool = "multimeter",
			Weight = 1f,
			Title = Type870_c.Method6860_d("Lacak Kerusakan (Cek Tegangan)"),
			Instruction = Type870_c.Method6860_d("[Klik] titik uji TP untuk mengukur. Temukan titik yang tegangannya tidak normal.")
		};
	}

	private static Type1087_B Method10191_D()
	{
		return new Type1087_B
		{
			Kind = StepKind.Scope,
			Tool = "osiloskop",
			Weight = 1f,
			Title = Type870_c.Method6860_d("Lacak Sinyal (Osiloskop)"),
			Instruction = Type870_c.Method6860_d("[Klik] titik uji, setel gelombangnya sampai terbaca, lalu cari titik pertama yang bentuknya tidak sama dengan kartu Skema.")
		};
	}

	private static Type1087_B Method10192_A(int P_0, string P_1 = "Pad")
	{
		return new Type1087_B
		{
			Kind = StepKind.Solder,
			Tool = "solder",
			Count = P_0,
			Target = P_1,
			Part = "part_solder",
			Weight = 1.2f,
			Title = Type870_c.Method6860_d("Solder Ulang Titik Sambungan"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] di titik solder sampai timah meleleh. Lepas di zona HIJAU, jangan sampai gosong.")
		};
	}

	private static Type1087_B Method10193_d()
	{
		return new Type1087_B
		{
			Kind = StepKind.Clean,
			Tool = "kuas",
			Weight = 0.6f,
			Title = Type870_c.Method6860_d("Bersihkan Debu & Kotoran"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] dan sapukan kuas ke seluruh papan sampai bersih.")
		};
	}

	private static Type1087_B Method10194_E()
	{
		return new Type1087_B
		{
			Kind = StepKind.Wind,
			Tool = "gulung",
			Part = "part_wire",
			Target = "Coil",
			Weight = 1.4f,
			Title = Type870_c.Method6860_d("Gulung Ulang Dinamo"),
			Instruction = Type870_c.Method6860_d("[Klik] kumparan yang gosong untuk mencabutnya. Lalu [Seret melingkar] untuk memutar engkol sampai jumlah lilitannya pas.")
		};
	}

	private static Type1087_B Method10195_e()
	{
		return new Type1087_B
		{
			Kind = StepKind.Strip,
			Tool = "tang",
			Target = "Cord",
			Weight = 1.4f,
			Title = Type870_c.Method6860_d("Potong & Kupas Kabel"),
			Instruction = Type870_c.Method6860_d("[Klik] kabel yang gosong untuk melepasnya. Potong lewat bagian gosong, lalu jepit tiap kawat di tandanya dan [Sentak ke kanan].")
		};
	}

	private static Type1087_B Method10196_F()
	{
		return new Type1087_B
		{
			Kind = StepKind.Hdmi,
			Tool = "blower",
			Part = "part_hdmi",
			Target = "Hdmi",
			Weight = 1.6f,
			Title = Type870_c.Method6860_d("Ganti Port HDMI"),
			Instruction = Type870_c.Method6860_d("[Klik] port yang rusak. Panaskan merata dengan blower sampai lepas, lalu perbesar dan solder kaki port baru satu per satu, dan tes gambarnya.")
		};
	}

	private static Type1087_B Method10197_f()
	{
		return new Type1087_B
		{
			Kind = StepKind.Short,
			Tool = "psudc",
			Weight = 1.4f,
			Title = Type870_c.Method6860_d("Cari Korslet (Suntik Tegangan)"),
			Instruction = Type870_c.Method6860_d("Naikkan tegangan sampai jarum ARUS di zona PAS. [Tahan LMB] dan oleskan alkohol ke papan, lalu tandai komponen yang kering paling dulu.")
		};
	}

	private static Type1087_B Method10198_G()
	{
		return new Type1087_B
		{
			Kind = StepKind.Repaste,
			Tool = "obeng",
			Part = "part_pasta",
			Target = "Sink",
			Weight = 1.5f,
			Title = Type870_c.Method6860_d("Ganti Pasta Termal"),
			Instruction = Type870_c.Method6860_d("Lepas sekrup pendingin, gosok pasta lama sampai bersih, [Tahan LMB] untuk menakar pasta baru, lalu kencangkan sekrup menurut nomornya.")
		};
	}

	private static Type1087_B Method10199_A(bool P_0)
	{
		return new Type1087_B
		{
			Kind = StepKind.Soft,
			Tool = "flashdisk",
			Target = (P_0 ? "Os" : "Apps"),
			Weight = (P_0 ? 2f : 1.4f),
			Title = (P_0 ? Type870_c.Method6860_d("Instal Ulang & Pasang Software") : Type870_c.Method6860_d("Pasang Software")),
			Instruction = (P_0 ? Type870_c.Method6860_d("Colok flashdisk, boot dari sana, pilih sistem yang cocok dengan laptopnya, jaga data pelanggan, lalu pasang program yang ia butuhkan.") : Type870_c.Method6860_d("Colok flashdisk lalu pasang program yang dibutuhkan pelanggan. Buang centang tawaran tambahan di tiap pemasang."))
		};
	}

	private static Type1087_B Method10200_g()
	{
		return new Type1087_B
		{
			Kind = StepKind.Thermo,
			Tool = "termometer",
			Part = "part_magnet",
			Target = "Thermo",
			Weight = 1.5f,
			Title = Type870_c.Method6860_d("Setel Cetrek"),
			Instruction = Type870_c.Method6860_d("[Klik] termostat magnet yang lemah untuk menggantinya. Geser setelan tuas, tekan tuas COOK, baca suhu saat tuasnya loncat, dan ulangi sampai pas.")
		};
	}

	private static Type1087_B Method10201_A(string P_0, string P_1, string P_2)
	{
		return new Type1087_B
		{
			Kind = StepKind.Install,
			Tool = "pinset",
			Part = P_0,
			Target = P_1,
			Weight = 1f,
			Title = P_2,
			Instruction = Type870_c.Method6860_d("[Seret] part dari Laci Part ke posisi yang berkedip, lalu tekan sampai terpasang.")
		};
	}

	public static Type1093_E Method10202_A(Type1090_c P_0, int P_1 = 0)
	{
		if (P_0?.Steps == null)
		{
			return null;
		}
		for (int i = Math.Max(0, P_1); i < P_0.Steps.Length; i++)
		{
			Type1093_E type1093_E = Method10207_C(P_0.Steps[i].Tool);
			if (type1093_E != null && type1093_E.Buy)
			{
				return type1093_E;
			}
		}
		return null;
	}

	private static void Method10203_H()
	{
		if (field11262_A == null)
		{
			field11262_A = field11243_A.ToDictionary((Type1089_C P_0) => P_0.Id);
			field11263_A = field11244_A.ToDictionary((Type1090_c P_0) => P_0.Id);
			field11264_A = field11241_A.ToDictionary((Type1091_D P_0) => P_0.Id);
			field11265_A = field11229_A.ToDictionary((Type1093_E P_0) => P_0.Id);
			field11266_A = field11245_A.ToDictionary((Type1095_e P_0) => P_0.Id);
			field11267_A = field11248_A.ToDictionary((Type1096_F P_0) => P_0.Id);
		}
	}

	public static Type1089_C Method10204_a(string P_0)
	{
		Method10203_H();
		if (P_0 == null || !field11262_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static Type1090_c Method10205_B(string P_0)
	{
		Method10203_H();
		if (P_0 == null || !field11263_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static Type1091_D Method10206_b(string P_0)
	{
		Method10203_H();
		if (P_0 == null || !field11264_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static Type1093_E Method10207_C(string P_0)
	{
		Method10203_H();
		if (P_0 == null || !field11265_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static Type1095_e Method10208_c(string P_0)
	{
		Method10203_H();
		if (P_0 == null || !field11266_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static Type1096_F Method10209_D(string P_0)
	{
		Method10203_H();
		if (!(P_0 == field11268_A.Id))
		{
			if (!(P_0 == field11269_a.Id))
			{
				if (!(P_0 == field11275_B.Id))
				{
					if (P_0 == null || !field11267_A.TryGetValue(P_0, out var value))
					{
						return null;
					}
					return value;
				}
				return field11275_B;
			}
			return field11269_a;
		}
		return field11268_A;
	}

	public static IEnumerable<Type1090_c> Method10210_d(string P_0)
	{
		return field11244_A.Where((Type1090_c type1090_c) => type1090_c.DeviceId == P_0);
	}

	public static string Method10211_E(string P_0)
	{
		return Method10182_A(P_0);
	}

	public static string Method10212_e(string P_0)
	{
		return "res://assets/models/bench_dev/" + P_0 + ".glb";
	}

	public static Type1097_f Method10213_A(int P_0)
	{
		return field11261_A[Math.Clamp(P_0, 1, field11261_A.Length) - 1];
	}

	private static Type1087_B Method10215_h()
	{
		return new Type1087_B
		{
			Kind = StepKind.Power,
			Weight = 0f,
			Title = Type870_c.Method6860_d("Tes Nyala"),
			Instruction = Type870_c.Method6860_d("[Klik] sakelarnya. Dengarkan dan lihat apa yang masih salah.")
		};
	}

	private static Type1087_B[] Method10216_A(Type1159_s P_0)
	{
		return P_0.Id switch
		{
			"sekring" => new Type1087_B[2]
			{
				Method10190_c(),
				Method10201_A("part_fuse", "Fuse", Type870_c.Method6860_d("Ganti Sekring Putus"))
			}, 
			"transistor" => new Type1087_B[2]
			{
				Method10190_c(),
				Method10201_A("part_transistor", "Q", Type870_c.Method6860_d("Ganti Transistor Penguat"))
			}, 
			"elko" => new Type1087_B[2]
			{
				Method10191_D(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Elko Filter"))
			}, 
			"ic" => new Type1087_B[1] { Method10201_A("part_ic", "IC", Type870_c.Method6860_d("Ganti IC Suara")) }, 
			"kotor" => new Type1087_B[2]
			{
				Method10193_d(),
				Method10192_A(3)
			}, 
			"resistor" => new Type1087_B[2]
			{
				Method10189_C(),
				Method10192_A(2, "R")
			}, 
			"ic_video" => new Type1087_B[1] { Method10201_A("part_ic", "IC", Type870_c.Method6860_d("Ganti IC Video")) }, 
			"kapasitor" => new Type1087_B[2]
			{
				Method10190_c(),
				Method10201_A("part_capacitor", "C", Type870_c.Method6860_d("Ganti Kapasitor Motor"))
			}, 
			"dinamo" => new Type1087_B[2]
			{
				Method10194_E(),
				Method10192_A(2)
			}, 
			"kabel" => new Type1087_B[1] { Method10192_A(2) }, 
			_ => Array.Empty<Type1087_B>(), 
		};
	}

	public static Type1087_B[] Method10217_A(IReadOnlyList<string> P_0)
	{
		List<Type1087_B> list = new List<Type1087_B> { Method10184_A() };
		foreach (string item in P_0 ?? Array.Empty<string>())
		{
			Type1159_s type1159_s = Type1161_t.Method11170_a(item);
			if (type1159_s != null)
			{
				list.AddRange(Method10216_A(type1159_s));
				list.Add(Method10215_h());
			}
		}
		list.Add(Method10184_A(true));
		return list.ToArray();
	}

	public static int Method10218_A(IReadOnlyList<string> P_0, int P_1)
	{
		int num = 1;
		for (int i = 0; i < (P_0?.Count ?? 0); i++)
		{
			Type1159_s type1159_s = Type1161_t.Method11170_a(P_0[i]);
			if (type1159_s != null)
			{
				int num2 = Method10216_A(type1159_s).Length + 1;
				if (P_1 >= num && P_1 < num + num2)
				{
					return i;
				}
				num += num2;
			}
		}
		return -1;
	}
}
