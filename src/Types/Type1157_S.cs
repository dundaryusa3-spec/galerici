using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;

namespace Recovered_b;

public static class Type1157_S
{

	public static readonly Type1156_r[] field11818_A = new Type1156_r[13]
	{
		new Type1156_r
		{
			Id = "kantor",
			Name = Type870_c.Method6860_d("Wort & Eksel"),
			CpuMin = 20,
			CpuRec = 35,
			GpuMin = 0,
			GpuRec = 4,
			RamMin = 8,
			RamRec = 8,
			GbMin = 200,
			Ask = Type870_c.Method6860_d("ngetik sama Eksel di kantor"),
			Who = new Dictionary<string, float>
			{
				["bapak_batik"] = 2f,
				["bapak_topi"] = 1.2f,
				["kakek"] = 1f
			}
		},
		new Type1156_r
		{
			Id = "sekolah",
			Name = Type870_c.Method6860_d("Sekolah Daring (Zum)"),
			CpuMin = 25,
			CpuRec = 38,
			GpuMin = 0,
			GpuRec = 5,
			RamMin = 8,
			RamRec = 8,
			GbMin = 200,
			Ask = Type870_c.Method6860_d("anak sekolah daring sama ngerjain tugas"),
			Who = new Dictionary<string, float>
			{
				["ibu_hijab"] = 2.5f,
				["kakek"] = 0.8f
			}
		},
		new Type1156_r
		{
			Id = "kasir",
			Name = Type870_c.Method6860_d("Aplikasi Kasir Warung"),
			CpuMin = 20,
			CpuRec = 30,
			GpuMin = 0,
			GpuRec = 4,
			RamMin = 8,
			RamRec = 8,
			GbMin = 120,
			Ask = Type870_c.Method6860_d("kasir di warung"),
			Who = new Dictionary<string, float>
			{
				["ibu_hijab"] = 1.5f,
				["bapak_topi"] = 1.5f
			}
		},
		new Type1156_r
		{
			Id = "ml",
			Name = Type870_c.Method6860_d("Mobile Legenda (emulator)"),
			Game = true,
			CpuRec = 54,
			GpuRec = 14,
			RamMin = 8,
			RamRec = 16,
			GbMin = 200,
			Ask = Type870_c.Method6860_d("main Mobile Legenda di emulator"),
			Who = new Dictionary<string, float>
			{
				["pelajar"] = 2.5f,
				["pemuda"] = 1.2f
			}
		},
		new Type1156_r
		{
			Id = "pb",
			Name = Type870_c.Method6860_d("Poin Bleng"),
			Game = true,
			CpuRec = 50,
			GpuRec = 12,
			RamMin = 8,
			RamRec = 16,
			GbMin = 200,
			Ask = Type870_c.Method6860_d("main Poin Bleng"),
			Who = new Dictionary<string, float>
			{
				["pelajar"] = 2f,
				["pemuda"] = 1f,
				["bapak_topi"] = 0.6f
			}
		},
		new Type1156_r
		{
			Id = "valoran",
			Name = Type870_c.Method6860_d("Valoran"),
			Game = true,
			CpuRec = 56,
			GpuRec = 36,
			RamMin = 8,
			RamRec = 16,
			GbMin = 200,
			Ask = Type870_c.Method6860_d("main Valoran"),
			Who = new Dictionary<string, float>
			{
				["pelajar"] = 2f,
				["pemuda"] = 2f
			}
		},
		new Type1156_r
		{
			Id = "maincrap",
			Name = Type870_c.Method6860_d("Maincrap"),
			Game = true,
			CpuRec = 54,
			GpuRec = 36,
			RamMin = 8,
			RamRec = 16,
			GbMin = 200,
			Ask = Type870_c.Method6860_d("anak main Maincrap"),
			Who = new Dictionary<string, float>
			{
				["ibu_hijab"] = 1.2f,
				["pelajar"] = 1.5f,
				["mbak"] = 0.6f
			}
		},
		new Type1156_r
		{
			Id = "gta",
			Name = Type870_c.Method6860_d("Maling Mobil V"),
			Game = true,
			CpuRec = 58,
			GpuRec = 58,
			RamMin = 16,
			RamRec = 16,
			GbMin = 500,
			Ask = Type870_c.Method6860_d("main Maling Mobil V"),
			Who = new Dictionary<string, float>
			{
				["pemuda"] = 2.5f,
				["pelajar"] = 1f
			}
		},
		new Type1156_r
		{
			Id = "cyber",
			Name = Type870_c.Method6860_d("Saiberpang 2077"),
			Game = true,
			CpuRec = 74,
			GpuRec = 84,
			RamMin = 16,
			RamRec = 32,
			GbMin = 500,
			Ssd = true,
			Ask = Type870_c.Method6860_d("main Saiberpang 2077 rata kanan"),
			Who = new Dictionary<string, float>
			{
				["pemuda"] = 1.6f,
				["bapak_batik"] = 0.5f
			}
		},
		new Type1156_r
		{
			Id = "desain",
			Name = Type870_c.Method6860_d("Potosop & Korel"),
			CpuMin = 44,
			CpuRec = 56,
			GpuMin = 8,
			GpuRec = 36,
			RamMin = 16,
			RamRec = 32,
			GbMin = 500,
			Ssd = true,
			Ask = Type870_c.Method6860_d("desain pakai Potosop sama Korel"),
			Who = new Dictionary<string, float>
			{
				["mbak"] = 2.5f,
				["pemuda"] = 0.8f
			}
		},
		new Type1156_r
		{
			Id = "video",
			Name = Type870_c.Method6860_d("Primir (edit video)"),
			CpuMin = 56,
			CpuRec = 74,
			GpuMin = 36,
			GpuRec = 58,
			RamMin = 16,
			RamRec = 32,
			GbMin = 1000,
			Ssd = true,
			Ask = Type870_c.Method6860_d("edit video pakai Primir"),
			Who = new Dictionary<string, float>
			{
				["mbak"] = 1.6f,
				["pemuda"] = 1.2f
			}
		},
		new Type1156_r
		{
			Id = "arsitek",
			Name = Type870_c.Method6860_d("Otokad 3D"),
			CpuMin = 56,
			CpuRec = 74,
			GpuMin = 40,
			GpuRec = 60,
			RamMin = 16,
			RamRec = 32,
			GbMin = 500,
			Ssd = true,
			Ask = Type870_c.Method6860_d("gambar bangunan di Otokad"),
			Who = new Dictionary<string, float>
			{
				["bapak_batik"] = 1.6f,
				["mbak"] = 0.8f
			}
		},
		new Type1156_r
		{
			Id = "stream",
			Name = Type870_c.Method6860_d("Live Streaming (OBeS)"),
			CpuMin = 56,
			CpuRec = 72,
			GpuMin = 38,
			GpuRec = 58,
			RamMin = 16,
			RamRec = 32,
			GbMin = 500,
			Ssd = true,
			Encoder = true,
			Ask = Type870_c.Method6860_d("live streaming"),
			Who = new Dictionary<string, float>
			{
				["pemuda"] = 1.4f,
				["mbak"] = 1f
			}
		}
	};

	public static Type1156_r Method11115_A(string P_0)
	{
		if (P_0 != null)
		{
			return field11818_A.FirstOrDefault((Type1156_r type1156_r) => type1156_r.Id == P_0);
		}
		return null;
	}
}
