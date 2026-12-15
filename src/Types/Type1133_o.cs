using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Recovered_B;
using ServisJaya;

namespace Recovered_b;

public static class Type1133_o
{

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1135_a
	{
		public List<Type1128_n> field11683_A;
	}

	public static List<Type1128_n> Method10902_A(IReadOnlyDictionary<string, string> P_0)
	{
		Type1135_a type1135_a = default(Type1135_a);
		type1135_a.field11683_A = new List<Type1128_n>();
		if (P_0 == null)
		{
			return type1135_a.field11683_A;
		}
		Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Mobo);
		Type1151_q type1151_q2 = P_0.Method10881_A(PcSlot.Cpu);
		Type1151_q type1151_q3 = P_0.Method10881_A(PcSlot.Cooler);
		Type1151_q type1151_q4 = P_0.Method10881_A(PcSlot.Ram);
		Type1151_q type1151_q5 = P_0.Method10881_A(PcSlot.Gpu);
		Type1151_q type1151_q6 = P_0.Method10881_A(PcSlot.Psu);
		Type1151_q type1151_q7 = P_0.Method10881_A(PcSlot.Case);
		Type1151_q type1151_q8 = P_0.Method10881_A(PcSlot.Fan);
		List<Type1151_q> list = P_0.Method10885_B().ToList();
		if (type1151_q != null && type1151_q2 != null && type1151_q2.Socket != type1151_q.Socket)
		{
			Method10907_A("socket", PcSeverity.Block, PcSlot.Cpu, PcSlot.Mobo, "Cpu", Type870_c.Method6859_A("Soket CPU {0}, soket motherboard {1}.", Type1152_R.Method11073_a(type1151_q2.Socket), Type1152_R.Method11073_a(type1151_q.Socket)), Type870_c.Method6855_b("Jumlah dan letak kaki tiap soket berbeda: CPU hanya masuk ke motherboard dengan soket yang sama."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q4 != null && type1151_q4.RamType != type1151_q.RamType)
		{
			Method10907_A("ramtype", PcSeverity.Block, PcSlot.Ram, PcSlot.Mobo, "Ram", Type870_c.Method6859_A("RAM {0}, slot motherboard {1}.", type1151_q4.RamType, type1151_q.RamType), Type870_c.Method6855_b("Takik DDR4 dan DDR5 di tempat yang berbeda: keping yang salah jenis tidak bisa masuk ke slotnya."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q4 != null && type1151_q4.RamType == type1151_q.RamType && type1151_q4.Speed > type1151_q.RamMaxSpeed)
		{
			Method10907_A("ramspeed", PcSeverity.Warn, PcSlot.Ram, PcSlot.Mobo, null, Type870_c.Method6859_A("RAM {0} MHz, motherboard maksimal {1} MHz: jalan di {1}.", type1151_q4.Speed, type1151_q.RamMaxSpeed), Type870_c.Method6855_b("RAM yang lebih kencang dari batas papan tetap menyala, tetapi diturunkan ke kecepatan papan. Selisih harganya terbuang."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q2 != null && type1151_q2.Socket == type1151_q.Socket && type1151_q2.Vrm > type1151_q.Vrm)
		{
			Method10907_A("vrm", PcSeverity.Warn, PcSlot.Cpu, PcSlot.Mobo, null, Type870_c.Method6855_b("CPU kelas atas di motherboard dengan VRM lemah: tenaganya dipangkas sekitar 15%."), Type870_c.Method6855_b("VRM adalah pengatur daya CPU di motherboard. Papan murah kepanasan menyuplai CPU rakus, lalu menurunkan kecepatannya."), ref type1135_a);
		}
		int num = list.Count((Type1151_q type1151_q9) => type1151_q9.IsM2);
		if (type1151_q != null && num > type1151_q.M2Slots)
		{
			Method10907_A("m2", PcSeverity.Block, PcSlot.Storage, PcSlot.Mobo, "Storage", Type870_c.Method6859_A("{0} SSD M.2, motherboard hanya punya {1} slot M.2.", num, type1151_q.M2Slots), Type870_c.Method6855_b("SSD NVMe dipasang di slot M.2 motherboard. Lebih banyak SSD daripada slot berarti ada yang tidak punya tempat."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q7 != null && !((ReadOnlySpan<string>)type1151_q7.Forms).Contains(type1151_q.Form))
		{
			Method10907_A("form", PcSeverity.Block, PcSlot.Case, PcSlot.Mobo, "Board", Type870_c.Method6859_A("Motherboard {0}, casing hanya untuk {1}.", type1151_q.Form, string.Join(" / ", type1151_q7.Forms)), Type870_c.Method6855_b("Papan ATX lebih tinggi 6 cm dari mATX. Casing kecil tidak punya ruang dan lubang sekrup untuknya."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q3 != null && type1151_q3.Id != "cool_box" && !((ReadOnlySpan<string>)type1151_q3.Sockets).Contains(type1151_q.Socket))
		{
			Method10907_A("bracket", PcSeverity.Block, PcSlot.Cooler, PcSlot.Mobo, "Cooler", Type870_c.Method6859_A("Pendingin ini tidak membawa braket soket {0}.", Type1152_R.Method11073_a(type1151_q.Socket)), Type870_c.Method6855_b("Tiap soket punya jarak lubang sendiri. Pendingin hanya bisa dipasang bila braket untuk soket itu ada di kotaknya."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q6 != null && !type1151_q6.Cpu8)
		{
			Method10907_A("cpu8", PcSeverity.Block, PcSlot.Psu, PcSlot.Mobo, "Cable", Type870_c.Method6855_b("Motherboard minta colokan CPU 8-pin, PSU ini hanya punya 4-pin."), Type870_c.Method6855_b("CPU mengambil dayanya dari colokan 8-pin di pojok papan. PSU murahan yang hanya 4-pin tidak sanggup menyalakannya."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q8 != null && type1151_q7 != null && P_0.Method10888_c() + 1 > type1151_q.FanHeaders)
		{
			Method10907_A("fans", PcSeverity.Warn, PcSlot.Fan, PcSlot.Mobo, null, Type870_c.Method6859_A("{0} kipas casing + pendingin CPU, motherboard hanya punya {1} header kipas.", P_0.Method10888_c(), type1151_q.FanHeaders), Type870_c.Method6855_b("Tiap kipas dicolok ke satu header di motherboard. Kipas tanpa header tidak berputar, kecuali memakai kabel cabang."), ref type1135_a);
		}
		if (type1151_q != null && type1151_q8 != null && type1151_q8.Rgb && !type1151_q.Argb)
		{
			Method10907_A("argb", PcSeverity.Warn, PcSlot.Fan, PcSlot.Mobo, null, Type870_c.Method6855_b("Kipas RGB di motherboard tanpa header ARGB: kipasnya berputar, lampunya tidak bisa diatur."), Type870_c.Method6855_b("Lampu kipas RGB diatur lewat header ARGB di motherboard. Tanpa header itu warnanya tidak bisa dikendalikan."), ref type1135_a);
		}
		if (type1151_q2 != null && (type1151_q3 == null || type1151_q3.Id == "cool_box") && type1151_q2.BoxCooler == 0)
		{
			Method10907_A("nocooler", PcSeverity.Block, PcSlot.Cooler, PcSlot.Cpu, "Cooler", Type870_c.Method6855_b("CPU ini dijual tanpa pendingin, dan pendingin belum dipilih."), Type870_c.Method6855_b("CPU kelas atas tidak menyertakan pendingin di kotaknya. Tanpa pendingin CPU mati dalam hitungan detik."), ref type1135_a);
		}
		else if (type1151_q2 != null)
		{
			int num2 = P_0.Method10886_b();
			if ((float)num2 < (float)type1151_q2.Tdp * 0.6f)
			{
				Method10907_A("heat", PcSeverity.Block, PcSlot.Cooler, PcSlot.Cpu, "Test", Type870_c.Method6859_A("Pendingin sanggup {0} W, CPU mengeluarkan {1} W: komputer mati sendiri karena panas.", num2, type1151_q2.Tdp), Type870_c.Method6855_b("Panas CPU harus dibuang pendinginnya. Bila jauh lebih besar dari kemampuan pendingin, komputer mematikan diri."), ref type1135_a);
			}
			else if (num2 < type1151_q2.Tdp)
			{
				Method10907_A("hot", PcSeverity.Warn, PcSlot.Cooler, PcSlot.Cpu, null, Type870_c.Method6859_A("Pendingin sanggup {0} W, CPU mengeluarkan {1} W: CPU kepanasan dan melambat.", num2, type1151_q2.Tdp), Type870_c.Method6855_b("CPU yang kepanasan menurunkan kecepatannya sendiri supaya tidak rusak."), ref type1135_a);
			}
		}
		if (type1151_q7 != null && type1151_q3 != null && type1151_q3.Id != "cool_box" && type1151_q3.Height > type1151_q7.MaxCooler)
		{
			Method10907_A("coolerh", PcSeverity.Block, PcSlot.Cooler, PcSlot.Case, "Cooler", Type870_c.Method6859_A("Pendingin setinggi {0} mm, ruang casing {1} mm: panel samping tidak bisa ditutup.", type1151_q3.Height, type1151_q7.MaxCooler), Type870_c.Method6855_b("Pendingin menara berdiri tegak di atas CPU. Bila lebih tinggi dari lebar casing, panel sampingnya tidak menutup."), ref type1135_a);
		}
		if (type1151_q7 != null && P_0.Method10888_c() == 0)
		{
			Method10907_A("airflow", PcSeverity.Warn, PcSlot.Case, PcSlot.Fan, null, Type870_c.Method6855_b("Casing ini tanpa kipas dan kipas belum dibeli: udara panas tidak keluar."), Type870_c.Method6855_b("Kipas casing membuang udara panas dari dalam. Tanpa itu semua komponen bekerja lebih panas dan lebih lambat."), ref type1135_a);
		}
		if (type1151_q2 != null && type1151_q5 == null && type1151_q2.Igpu == 0)
		{
			Method10907_A("display", PcSeverity.Block, PcSlot.Gpu, PcSlot.Cpu, "Test", Type870_c.Method6855_b("CPU ini tanpa grafis bawaan dan kartu grafis belum dipilih: layar tidak menyala."), Type870_c.Method6855_b("Gambar ke monitor dibuat grafis bawaan CPU atau kartu grafis. Bila dua-duanya tidak ada, komputer menyala tanpa gambar."), ref type1135_a);
		}
		if (type1151_q7 != null && type1151_q5 != null && type1151_q5.Length > type1151_q7.MaxGpu)
		{
			Method10907_A("gpulen", PcSeverity.Block, PcSlot.Gpu, PcSlot.Case, "Gpu", Type870_c.Method6859_A("Kartu grafis {0} mm, ruang casing {1} mm.", type1151_q5.Length, type1151_q7.MaxGpu), Type870_c.Method6855_b("Kartu grafis kelas atas panjang. Casing kecil tidak punya ruang dari slot sampai panel depan."), ref type1135_a);
		}
		if (type1151_q2 != null && type1151_q5 != null)
		{
			if ((float)type1151_q5.Score > (float)type1151_q2.Score * 1.6f)
			{
				Method10907_A("bottleneck", PcSeverity.Warn, PcSlot.Cpu, PcSlot.Gpu, null, Type870_c.Method6855_b("CPU jauh di bawah kartu grafis: CPU menahan kartu grafis, FPS tidak setinggi harganya."), Type870_c.Method6855_b("Game dihitung CPU dan digambar GPU. Yang lebih lemah menentukan FPS: kartu mahal dengan CPU lemah sia-sia."), ref type1135_a);
			}
			else if ((float)type1151_q2.Score > (float)type1151_q5.Score * 2.4f && type1151_q5.Score < 30)
			{
				Method10907_A("bottleneck", PcSeverity.Warn, PcSlot.Gpu, PcSlot.Cpu, null, Type870_c.Method6855_b("Kartu grafis jauh di bawah CPU: untuk game, kartunya yang menahan."), Type870_c.Method6855_b("Game dihitung CPU dan digambar GPU. Yang lebih lemah menentukan FPS."), ref type1135_a);
			}
		}
		if (type1151_q6 != null && type1151_q5 != null && type1151_q6.Plugs < type1151_q5.Plugs)
		{
			Method10907_A("pcie", PcSeverity.Block, PcSlot.Psu, PcSlot.Gpu, "Cable", Type870_c.Method6859_A("Kartu grafis minta {0} colokan PCIe 8-pin, PSU punya {1}.", type1151_q5.Plugs, type1151_q6.Plugs), Type870_c.Method6855_b("Kartu grafis mengambil daya langsung dari PSU lewat kabel PCIe. Kurang satu colokan saja kartunya tidak mau menyala."), ref type1135_a);
		}
		if (type1151_q6 != null && type1151_q2 != null)
		{
			int num3 = P_0.Method10887_C();
			if (type1151_q6.Delivers < num3)
			{
				Method10907_A("watt", PcSeverity.Block, PcSlot.Psu, PcSlot.Cpu, "Test", Type870_c.Method6859_A("Komputer butuh sekitar {0} W, PSU ini memberi {1} W: mati sendiri saat bekerja berat.", num3, type1151_q6.Delivers), Type870_c.Method6855_b("Daya PSU harus di atas jumlah daya CPU dan kartu grafis. Bila kurang, komputer mati mendadak saat game mulai."), ref type1135_a);
			}
			else if ((float)type1151_q6.Delivers < (float)num3 * 1.25f)
			{
				Method10907_A("headroom", PcSeverity.Warn, PcSlot.Psu, PcSlot.Cpu, null, Type870_c.Method6859_A("Komputer butuh sekitar {0} W, PSU {1} W: cadangannya di bawah 25%.", num3, type1151_q6.Delivers), Type870_c.Method6855_b("PSU yang bekerja di batasnya lebih panas, lebih berisik, dan lebih cepat rusak. Sisakan seperempat dayanya."), ref type1135_a);
			}
		}
		if (type1151_q6 != null && type1151_q6.RealWatt > 0)
		{
			Method10907_A("abal", PcSeverity.Warn, PcSlot.Psu, PcSlot.Psu, null, Type870_c.Method6859_A("PSU tanpa sertifikat: labelnya {0} W, daya nyatanya sekitar {1} W.", type1151_q6.Watt, type1151_q6.RealWatt), Type870_c.Method6855_b("PSU tanpa sertifikat 80+ sering menulis angka yang tidak pernah dicapainya, dan bisa merusak komponen lain saat jebol."), ref type1135_a);
		}
		if (type1151_q4 != null && type1151_q4.Sticks == 1)
		{
			Method10907_A("single", PcSeverity.Warn, PcSlot.Ram, PcSlot.Ram, null, Type870_c.Method6855_b("RAM satu keping (single channel): lebih lambat dari dua keping berkapasitas sama."), Type870_c.Method6855_b("Dua keping RAM bekerja berpasangan (dual channel). Satu keping memotong lebar jalurnya jadi separuh; grafis bawaan paling terasa."), ref type1135_a);
		}
		if (list.Count > 0 && list.All((Type1151_q type1151_q9) => !type1151_q9.IsSsd))
		{
			Method10907_A("hdd", PcSeverity.Warn, PcSlot.Storage, PcSlot.Storage, null, Type870_c.Method6855_b("Sistem dipasang di harddisk: menyala dan membuka program terasa lambat."), Type870_c.Method6855_b("Harddisk berputar jauh lebih lambat dari SSD. SSD untuk sistem dan program, harddisk untuk menyimpan berkas besar."), ref type1135_a);
		}
		return type1135_a.field11683_A;
	}

	public static PcSeverity Method10903_A(IEnumerable<Type1128_n> P_0)
	{
		PcSeverity pcSeverity = PcSeverity.Ok;
		foreach (Type1128_n item in P_0)
		{
			if (item.field11664_A > pcSeverity)
			{
				pcSeverity = item.field11664_A;
			}
		}
		return pcSeverity;
	}

	public static List<Type1128_n> Method10904_A(IReadOnlyDictionary<string, string> P_0, PcSlot P_1, string P_2)
	{
		Dictionary<string, string> obj = ((P_0 == null) ? new Dictionary<string, string>() : new Dictionary<string, string>(P_0));
		obj.Method10882_A(P_1, P_2);
		return Method10902_A(obj).Where(delegate(Type1128_n type1128_n)
		{
			bool flag = type1128_n.Method10878_A(P_1);
			if (flag)
			{
				bool flag2;
				switch (type1128_n.field11663_A)
				{
				case "display":
				case "nocooler":
				case "airflow":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = !flag2;
			}
			return flag;
		}).ToList();
	}

	public static List<PcSlot> Method10905_a(IReadOnlyDictionary<string, string> P_0)
	{
		List<PcSlot> list = new List<PcSlot>();
		PcSlot[] array = new PcSlot[6]
		{
			PcSlot.Mobo,
			PcSlot.Cpu,
			PcSlot.Ram,
			PcSlot.Storage,
			PcSlot.Psu,
			PcSlot.Case
		};
		foreach (PcSlot pcSlot in array)
		{
			if (P_0.Method10881_A(pcSlot) == null)
			{
				list.Add(pcSlot);
			}
		}
		return list;
	}

	public static Type1128_n Method10906_A(IReadOnlyDictionary<string, string> P_0, string P_1)
	{
		return Method10902_A(P_0).FirstOrDefault((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Block && type1128_n.field11667_a == P_1);
	}

	[CompilerGenerated]
	private static void Method10907_A(string P_0, PcSeverity P_1, PcSlot P_2, PcSlot P_3, string P_4, string P_5, string P_6, ref Type1135_a P_7)
	{
		P_7.field11683_A.Add(new Type1128_n
		{
			field11663_A = P_0,
			field11664_A = P_1,
			field11665_A = P_2,
			field11666_a = P_3,
			field11667_a = P_4,
			field11668_B = P_5,
			field11669_b = P_6
		});
	}
}
