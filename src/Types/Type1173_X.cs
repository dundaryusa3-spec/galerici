using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;
using ServisJaya;

namespace Recovered_b;

public static class Type1173_X
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Type1174_A
	{
		public static readonly Type1174_A field11941_A = new Type1174_A();

		internal int Method11295_A(Type1168_u P_0)
		{
			return P_0.Size;
		}

		internal int Method11296_a(Type1168_u P_0)
		{
			return P_0.Size;
		}

		internal bool Method11297_B(Type1168_u P_0)
		{
			return P_0 != null;
		}

		internal bool Method11298_A(Type1169_V P_0)
		{
			return Method11287_A(SoftPlat.J11, P_0, 8);
		}

		internal int Method11299_A(int P_0)
		{
			return P_0;
		}

		internal IEnumerable<string> Method11300_A((string Kind, string[] Chips) h)
		{
			return h.Chips;
		}
	}

	[CompilerGenerated]
	private sealed class Type1177_b
	{
		public SoftPlat field11951_A;

		internal Type1168_u Method11305_A(SoftNeed P_0)
		{
			Type1178_C type1178_C = new Type1178_C
			{
				field11953_A = this,
				field11952_A = P_0
			};
			return field11936_A.Where(type1178_C.Method11307_A).OrderBy(Type1174_A.field11941_A.Method11296_a).FirstOrDefault();
		}
	}

	[CompilerGenerated]
	private sealed class Type1178_C
	{
		public SoftNeed field11952_A;

		public Type1177_b field11953_A;

		internal bool Method11307_A(Type1168_u P_0)
		{
			if (P_0.Need == field11952_A)
			{
				return Method11283_A(P_0, field11953_A.field11951_A);
			}
			return false;
		}
	}

	public static readonly Type1167_U[] field11934_A = new Type1167_U[8]
	{
		new Type1167_U
		{
			Id = SoftPlat.J11,
			Name = "Winslow 11",
			Blurb = Type870_c.Method6860_d("Terbaru. Semua program jalan."),
			Ram = 8,
			Size = 30,
			License = true
		},
		new Type1167_U
		{
			Id = SoftPlat.J10,
			Name = "Winslow 10 Lite",
			Blurb = Type870_c.Method6860_d("Lebih ringan. Hampir semua program jalan."),
			Ram = 4,
			Size = 20,
			License = true
		},
		new Type1167_U
		{
			Id = SoftPlat.Pinguin,
			Name = "Linox OS",
			Blurb = Type870_c.Method6860_d("Gratis dan ringan. Tanpa game dan program berat."),
			Ram = 2,
			Size = 10
		},
		new Type1167_U
		{
			Id = SoftPlat.Mentol,
			Name = "Linox Minty",
			Blurb = Type870_c.Method6860_d("Desktop lengkap, tampilannya mirip Winslow."),
			Ram = 4,
			Size = 12,
			Distro = true
		},
		new Type1167_U
		{
			Id = SoftPlat.Enteng,
			Name = "Linox Lite",
			Blurb = Type870_c.Method6860_d("Sangat ringan. Hanya program dasar."),
			Ram = 2,
			Size = 6,
			Distro = true
		},
		new Type1167_U
		{
			Id = SoftPlat.Studio,
			Name = "Linox Studio",
			Blurb = Type870_c.Method6860_d("Untuk gambar, video, dan musik."),
			Ram = 8,
			Size = 16,
			Distro = true
		},
		new Type1167_U
		{
			Id = SoftPlat.Kala,
			Name = "Kalo Linox",
			Blurb = Type870_c.Method6860_d("Alat uji jaringan. Tanpa program kantor."),
			Ram = 4,
			Size = 14,
			Distro = true,
			OnlyFor = new SoftNeed[2]
			{
				SoftNeed.Jaringan,
				SoftNeed.Koding
			}
		},
		new Type1167_U
		{
			Id = SoftPlat.Lengkung,
			Name = "Arcus",
			Blurb = Type870_c.Method6860_d("Dirakit sendiri lewat terminal. Tanpa penginstal."),
			Ram = 2,
			Size = 4,
			Distro = true,
			Terminal = true,
			OnlyFor = new SoftNeed[1] { SoftNeed.Koding }
		}
	};

	private const SoftPlat field11935_A = SoftPlat.PMain | SoftPlat.Jendela;

	public static readonly Type1168_u[] field11936_A = new Type1168_u[13]
	{
		new Type1168_u
		{
			Id = "kantor",
			Name = "Offiz Suite",
			Blurb = Type870_c.Method6860_d("Olah kata, tabel, presentasi."),
			Need = SoftNeed.Kantor,
			Size = 4,
			On = SoftPlat.Jendela
		},
		new Type1168_u
		{
			Id = "bebas",
			Name = "FreeOffiz",
			Blurb = Type870_c.Method6860_d("Olah kata dan tabel, gratis."),
			Need = SoftNeed.Kantor,
			Size = 2,
			On = (SoftPlat.PMain | SoftPlat.Jendela | SoftPlat.Enteng | SoftPlat.Studio)
		},
		new Type1168_u
		{
			Id = "rapat",
			Name = "Zuum",
			Blurb = Type870_c.Method6860_d("Panggilan video beramai-ramai."),
			Need = SoftNeed.Rapat,
			Size = 1,
			On = (SoftPlat.PMain | SoftPlat.Jendela)
		},
		new Type1168_u
		{
			Id = "rubah",
			Name = "Firefax",
			Blurb = Type870_c.Method6860_d("Peramban web."),
			Need = SoftNeed.Internet,
			Size = 1,
			On = SoftPlat.All
		},
		new Type1168_u
		{
			Id = "foto",
			Name = "PhotoShoppe",
			Blurb = Type870_c.Method6860_d("Olah foto dan desain cetak."),
			Need = SoftNeed.Desain,
			Size = 6,
			On = SoftPlat.Jendela
		},
		new Type1168_u
		{
			Id = "gimpul",
			Name = "Gimpy",
			Blurb = Type870_c.Method6860_d("Olah gambar, gratis."),
			Need = SoftNeed.Desain,
			Size = 2,
			On = (SoftPlat.PMain | SoftPlat.Jendela | SoftPlat.Studio)
		},
		new Type1168_u
		{
			Id = "potong",
			Name = "Premiero",
			Blurb = Type870_c.Method6860_d("Menyunting rekaman video."),
			Need = SoftNeed.Video,
			Size = 8,
			On = (SoftPlat.J11 | SoftPlat.Studio)
		},
		new Type1168_u
		{
			Id = "uap",
			Name = "Steem",
			Blurb = Type870_c.Method6860_d("Toko dan peluncur game."),
			Need = SoftNeed.Game,
			Size = 12,
			On = SoftPlat.Jendela
		},
		new Type1168_u
		{
			Id = "lapak",
			Name = "Lapak POS",
			Blurb = Type870_c.Method6860_d("Kasir, stok, dan absensi toko."),
			Need = SoftNeed.Kasir,
			Size = 1,
			On = SoftPlat.All,
			Real = true
		},
		new Type1168_u
		{
			Id = "hiu",
			Name = "WireShork",
			Blurb = Type870_c.Method6860_d("Menangkap dan membaca paket jaringan."),
			Need = SoftNeed.Jaringan,
			Size = 1,
			On = (SoftPlat.PMain | SoftPlat.Jendela | SoftPlat.Kala)
		},
		new Type1168_u
		{
			Id = "kode",
			Name = "CodeStudio",
			Blurb = Type870_c.Method6860_d("Penyunting kode program."),
			Need = SoftNeed.Koding,
			Size = 2,
			On = (SoftPlat.PMain | SoftPlat.Jendela | SoftPlat.Studio | SoftPlat.Kala)
		},
		new Type1168_u
		{
			Id = "vlk",
			Name = "VLK Player",
			Blurb = Type870_c.Method6860_d("Memutar film dan musik."),
			Need = SoftNeed.Film,
			Size = 1,
			On = SoftPlat.All
		},
		new Type1168_u
		{
			Id = "pdf",
			Name = "PDF Reader",
			Blurb = Type870_c.Method6860_d("Membuka berkas PDF."),
			Need = SoftNeed.Pdf,
			Size = 1,
			On = (SoftPlat.PMain | SoftPlat.Jendela | SoftPlat.Enteng | SoftPlat.Studio)
		}
	};

	public static readonly Type1169_V[] field11937_A = new Type1169_V[8]
	{
		new Type1169_V
		{
			Id = "skripsi",
			Needs = new SoftNeed[3]
			{
				SoftNeed.Kantor,
				SoftNeed.Rapat,
				SoftNeed.Pdf
			},
			Ram = new int[2] { 4, 8 },
			Story = Type870_c.Method6860_d("Buat ngetik skripsi, bimbingan lewat video, dan baca jurnal PDF."),
			Vague = Type870_c.Method6860_d("Saya lagi skripsi, Mas. Bimbingannya sekarang tatap muka lewat layar, jurnalnya numpuk."),
			Wish = Type870_c.Method6860_d("Teman saya pakai Kalo, kelihatannya keren. Samakan ya, Mas.")
		},
		new Type1169_V
		{
			Id = "warung",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Kasir,
				SoftNeed.Internet
			},
			Ram = new int[2] { 2, 4 },
			Story = Type870_c.Method6860_d("Buat kasir warung saya, dan buka internet untuk pesan barang."),
			Vague = Type870_c.Method6860_d("Warung makin ramai, Mas, nyatat di buku sudah tidak keburu. Pesan barang juga lewat web sekarang.")
		},
		new Type1169_V
		{
			Id = "gamer",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Game,
				SoftNeed.Internet
			},
			Ram = new int[2] { 8, 16 },
			Story = Type870_c.Method6860_d("Buat main game, dan buka internet."),
			Vague = Type870_c.Method6860_d("Yang penting bisa mabar lagi sama teman, Mas, sambil buka web panduannya.")
		},
		new Type1169_V
		{
			Id = "desain",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Desain,
				SoftNeed.Pdf
			},
			Ram = new int[3] { 4, 8, 16 },
			Story = Type870_c.Method6860_d("Buat desain spanduk, hasilnya dikirim dan dicek dalam PDF."),
			Vague = Type870_c.Method6860_d("Saya buka usaha sablon dan spanduk, Mas. Contoh gambarnya dikirim pelanggan dalam berkas yang tidak bisa diubah.")
		},
		new Type1169_V
		{
			Id = "video",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Video,
				SoftNeed.Internet
			},
			Ram = new int[2] { 8, 16 },
			Story = Type870_c.Method6860_d("Buat edit video, lalu diunggah ke internet."),
			Vague = Type870_c.Method6860_d("Anak saya mau jadi konten kreator, Mas. Rekamannya dipotong-potong, lalu diunggah.")
		},
		new Type1169_V
		{
			Id = "smk",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Jaringan,
				SoftNeed.Internet
			},
			Ram = new int[2] { 4, 8 },
			Story = Type870_c.Method6860_d("Buat praktik jaringan di sekolah, dan buka internet."),
			Vague = Type870_c.Method6860_d("Buat praktik di SMK, Mas, jurusan TKJ. Disuruh menangkap paket data segala, sama cari bahan di web.")
		},
		new Type1169_V
		{
			Id = "ortu",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Internet,
				SoftNeed.Film
			},
			Ram = new int[2] { 2, 4 },
			Story = Type870_c.Method6860_d("Buat ibu saya buka internet dan nonton film."),
			Vague = Type870_c.Method6860_d("Buat ibu di rumah, Mas. Paling baca berita, sama nonton sinetron yang sudah diunduhkan."),
			Wish = Type870_c.Method6860_d("Katanya Winslow 11 yang paling baru. Pasang itu saja ya, Mas.")
		},
		new Type1169_V
		{
			Id = "koding",
			Needs = new SoftNeed[2]
			{
				SoftNeed.Koding,
				SoftNeed.Internet
			},
			Ram = new int[3] { 4, 8, 16 },
			Story = Type870_c.Method6860_d("Buat belajar bikin program, dan baca dokumentasi di web."),
			Vague = Type870_c.Method6860_d("Saya lagi belajar ngoding, Mas. Maunya sistem yang bisa saya oprek sendiri, sambil buka dokumentasi di web.")
		}
	};

	public static readonly string[] field11938_A = new string[4]
	{
		Type870_c.Method6860_d("Toolbar SearchyBar"),
		Type870_c.Method6860_d("PC Turbo Pro (coba 30 hari)"),
		Type870_c.Method6860_d("MyHomePage jadi halaman awal"),
		Type870_c.Method6860_d("Antivirus ShieldMax versi iklan")
	};

	public static readonly (string Cmd, string What)[] field11939_A = new(string, string)[3]
	{
		("partdisk /dev/sda", Type870_c.Method6860_d("membagi disk")),
		("basestrap /mnt", Type870_c.Method6860_d("menyalin sistem dasar")),
		("bootinst /dev/sda", Type870_c.Method6860_d("memasang pemuat boot"))
	};

	private static readonly (string Kind, string[] Chips)[] field11940_A = new(string, string[])[3]
	{
		(Type870_c.Method6860_d("Wi-Fi"), new string[3] { "Realtik RT-8821", "Realtik RT-8812", "Atheras AR-9565" }),
		(Type870_c.Method6860_d("Grafis"), new string[3] { "Intul UHD 620", "Intul HD 520", "Amb Radeom R5" }),
		(Type870_c.Method6860_d("Suara"), new string[3] { "Konexa CX-2070", "Konexa CX-2072", "Realtik ALC-269" })
	};

	public static string Method11280_A(SoftNeed P_0)
	{
		return P_0 switch
		{
			SoftNeed.Kantor => Type870_c.Method6860_d("Mengetik & tabel"), 
			SoftNeed.Rapat => Type870_c.Method6860_d("Rapat video"), 
			SoftNeed.Internet => Type870_c.Method6860_d("Buka internet"), 
			SoftNeed.Desain => Type870_c.Method6860_d("Desain gambar"), 
			SoftNeed.Video => Type870_c.Method6860_d("Edit video"), 
			SoftNeed.Game => Type870_c.Method6860_d("Main game"), 
			SoftNeed.Kasir => Type870_c.Method6860_d("Kasir toko"), 
			SoftNeed.Jaringan => Type870_c.Method6860_d("Praktik jaringan"), 
			SoftNeed.Koding => Type870_c.Method6860_d("Menulis program"), 
			SoftNeed.Film => Type870_c.Method6860_d("Nonton film"), 
			_ => Type870_c.Method6860_d("Baca PDF"), 
		};
	}

	public static Type1167_U Method11281_A(SoftPlat P_0)
	{
		return field11934_A.FirstOrDefault((Type1167_U type1167_U) => type1167_U.Id == P_0);
	}

	public static Type1168_u Method11282_A(string P_0)
	{
		return field11936_A.FirstOrDefault((Type1168_u type1168_u) => type1168_u.Id == P_0);
	}

	public static bool Method11283_A(Type1168_u P_0, SoftPlat P_1)
	{
		if (P_0 != null)
		{
			return (P_0.On & P_1) != 0;
		}
		return false;
	}

	public static int Method11284_A(Type1169_V P_0, SoftPlat P_1)
	{
		int num = 0;
		SoftNeed[] needs = P_0.Needs;
		foreach (SoftNeed field11949_A in needs)
		{
			List<Type1168_u> list = field11936_A.Where((Type1168_u type1168_u) => type1168_u.Need == field11949_A && Method11283_A(type1168_u, P_1)).ToList();
			if (list.Count == 0)
			{
				return -1;
			}
			num += list.Min((Type1168_u type1168_u) => type1168_u.Size);
		}
		return num;
	}

	public static List<Type1168_u> Method11285_a(Type1169_V P_0, SoftPlat P_1)
	{
		Type1177_b CS_0024_003C_003E8__locals0 = new Type1177_b { field11951_A = P_1 };
		return (from type1168_u in P_0.Needs.Select(delegate(SoftNeed field11952_A)
			{
				Type1178_C type1178_C = new Type1178_C();
				type1178_C.field11953_A = CS_0024_003C_003E8__locals0;
				type1178_C.field11952_A = field11952_A;
				return field11936_A.Where(type1178_C.Method11307_A).OrderBy(Type1174_A.field11941_A.Method11296_a).FirstOrDefault();
			})
			where type1168_u != null
			select type1168_u).ToList();
	}

	public static float Method11286_A(Type1167_U P_0, Type1169_V P_1, int P_2)
	{
		if (P_0 == null)
		{
			return 0f;
		}
		if (P_0.OnlyFor != null && !P_0.OnlyFor.Any((SoftNeed value) => MemoryExtensions.Contains(P_1.Needs, value, null)))
		{
			return 0.3f;
		}
		if (P_2 >= P_0.Ram)
		{
			return 1f;
		}
		return 0.5f;
	}

	public static bool Method11287_A(SoftPlat P_0, Type1169_V P_1, int P_2)
	{
		if (Method11286_A(Method11281_A(P_0), P_1, P_2) >= 1f)
		{
			return Method11284_A(P_1, P_0) >= 0;
		}
		return false;
	}

	public static SoftPlat[] Method11288_A(bool P_0)
	{
		if (P_0)
		{
			return new SoftPlat[7]
			{
				SoftPlat.J11,
				SoftPlat.J10,
				SoftPlat.Mentol,
				SoftPlat.Enteng,
				SoftPlat.Studio,
				SoftPlat.Kala,
				SoftPlat.Lengkung
			};
		}
		return new SoftPlat[3]
		{
			SoftPlat.J11,
			SoftPlat.J10,
			SoftPlat.Pinguin
		};
	}

	public static int Method11289_A(Type1172_w P_0, SoftPlat P_1)
	{
		int num = Math.Max(0, Method11284_A(P_0.Profile, P_1));
		if (!P_0.Reinstall)
		{
			return P_0.SysGb;
		}
		return Math.Max(P_0.SysGb - (Method11281_A(P_1)?.Size ?? 0), num + 1);
	}

	public static Type1172_w Method11290_A(int P_0, bool P_1, Type1099_G P_2)
	{
		Random field11957_A = new Random(P_0 * 31 + 977);
		Type1169_V[] array = (P_1 ? field11937_A : field11937_A.Where((Type1169_V type1169_V) => Method11287_A(SoftPlat.J11, type1169_V, 8)).ToArray());
		Type1169_V field11955_A = array[field11957_A.Next(array.Length)];
		int field11956_A = (P_1 ? field11955_A.Ram[field11957_A.Next(field11955_A.Ram.Length)] : 8);
		List<SoftPlat> list = (P_1 ? Method11288_A(P_2.SoftDistro) : new SoftPlat[1] { SoftPlat.J11 }).Where((SoftPlat softPlat) => Method11287_A(softPlat, field11955_A, field11956_A)).ToList();
		if (list.Count == 0)
		{
			list.Add((!P_1) ? SoftPlat.J11 : SoftPlat.J10);
		}
		int num = Math.Max(1, P_2.SoftDiskSlack);
		int num2 = (P_1 ? (list.Max((SoftPlat softPlat) => Method11281_A(softPlat).Size + Math.Max(0, Method11284_A(field11955_A, softPlat))) + num) : (Math.Max(0, Method11284_A(field11955_A, SoftPlat.J11)) + num));
		int num3 = (new int[3] { 120, 150, 200 })[field11957_A.Next(3)];
		if (num3 <= num2 + 20)
		{
			num3 = num2 + 60;
		}
		List<Type1170_v> list2 = new List<Type1170_v>
		{
			new Type1170_v
			{
				Kind = 0,
				Gb = 1,
				UsedGb = 1,
				Letter = ""
			},
			new Type1170_v
			{
				Kind = 1,
				Gb = num2,
				UsedGb = Math.Max(4, num2 - field11957_A.Next(2, 6)),
				Letter = "C:"
			},
			new Type1170_v
			{
				Kind = 2,
				Gb = num3,
				UsedGb = (int)((double)num3 * (0.35 + 0.3 * field11957_A.NextDouble())),
				Letter = "D:"
			}
		};
		if (P_2.SoftData >= 2 && field11957_A.Next(2) == 0)
		{
			List<Type1170_v> list3 = list2;
			Type1170_v value = list2[2];
			Type1170_v value2 = list2[1];
			list2[1] = value;
			list3[2] = value2;
		}
		List<Type1171_W> list4 = new List<Type1171_W>();
		List<string> field11958_A = new List<string>();
		foreach (int item3 in (from result in (from num8 in Enumerable.Range(0, field11940_A.Length)
				orderby field11957_A.Next()
				select num8).Take(Math.Clamp(P_2.SoftDrivers, 0, field11940_A.Length))
			orderby result
			select result).ToList())
		{
			(string Kind, string[] Chips) tuple = field11940_A[item3];
			string item = tuple.Kind;
			string[] item2 = tuple.Chips;
			string text = item2[field11957_A.Next(item2.Length)];
			list4.Add(new Type1171_W
			{
				Kind = item,
				Chip = text
			});
			if (P_2.SoftDriverDecoys)
			{
				field11958_A.AddRange(item2);
			}
			else
			{
				field11958_A.Add(text);
			}
		}
		if (list4.Count > 0 && !P_2.SoftDriverDecoys)
		{
			List<string> list5 = (from item3 in field11940_A.SelectMany(((string Kind, string[] Chips) h) => h.Chips)
				where !field11958_A.Contains(item3)
				select item3).ToList();
			field11958_A.Add(list5[field11957_A.Next(list5.Count)]);
		}
		string[] drivers = field11958_A.OrderBy((string text2) => field11957_A.Next()).ToArray();
		Dictionary<string, string[]> field11959_A = new Dictionary<string, string[]>();
		Type1168_u[] array2 = field11936_A;
		foreach (Type1168_u type1168_u in array2)
		{
			if (type1168_u.Real)
			{
				continue;
			}
			int num5 = field11957_A.Next(10);
			int num6 = ((num5 >= 4) ? ((num5 < 8) ? 1 : 2) : 0);
			int num7 = num6;
			if (num7 > 0)
			{
				field11959_A[type1168_u.Id] = field11938_A.OrderBy((string text2) => field11957_A.Next()).Take(num7).ToArray();
			}
		}
		List<Type1168_u> field11960_A = field11936_A.Where((Type1168_u type1168_u2) => MemoryExtensions.Contains(field11955_A.Needs, type1168_u2.Need, null) && !type1168_u2.Real).ToList();
		if (field11960_A.Count > 0 && !field11960_A.Any((Type1168_u type1168_u2) => field11959_A.ContainsKey(type1168_u2.Id)))
		{
			foreach (Type1168_u item4 in field11960_A.Where((Type1168_u type1168_u2) => type1168_u2.Need == field11960_A[0].Need))
			{
				field11959_A[item4.Id] = new string[1] { field11938_A[field11957_A.Next(field11938_A.Length)] };
			}
		}
		string[] array3 = new string[4] { "F2", "F9", "F10", "F12" };
		Type1172_w type1172_w = new Type1172_w
		{
			Profile = field11955_A,
			Reinstall = P_1,
			Ram = field11956_A,
			SysGb = num2,
			DataGb = num3,
			Wish = P_1 && P_2.SoftNeeds >= 2 && field11955_A.Wish != null && field11957_A.Next(100) < 60,
			Parts = list2.ToArray(),
			Devices = list4,
			Drivers = drivers,
			BootKeys = ((P_2.SoftBootKeys > 1) ? array3 : new string[1] { "F12" }),
			BootKey = ((P_2.SoftBootKeys > 1) ? array3[field11957_A.Next(array3.Length)] : "F12"),
			Traps = field11959_A,
			CommandOrder = (from num8 in Enumerable.Range(0, field11939_A.Length)
			orderby field11957_A.Next()
			select num8).ToArray()
		};
		return type1172_w;
	}

	public static bool Method11291_A(Type1171_W P_0, string P_1)
	{
		if (P_0 != null)
		{
			return P_0.Chip == P_1;
		}
		return false;
	}
}
