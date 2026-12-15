using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;
using Recovered_b;

namespace Recovered_C;

public static class Type1202_b
{

	public const string field12085_A = "boss";

	public const string field12086_a = "asisten";

	public static readonly Type1198_z[] field12087_A = new Type1198_z[3]
	{
		new Type1198_z
		{
			Id = "asisten",
			UpgradeId = "staff_asisten",
			Name = "Yoga",
			Role = Type870_c.Method6860_d("ASISTEN TEKNISI"),
			Seed = 3003,
			Blurb = Type870_c.Method6860_d("Lulusan STM yang rajin. Cekatan untuk kerjaan yang ringan-ringan, dan mau belajar apa saja."),
			Model = "res://assets/models/chars/char_asisten.glb",
			StartRank = 1,
			MaxRank = 3,
			Wages = new long[3] { 90000L, 115000L, 145000L },
			Learnable = new string[9] { "radio", "kipas", "hp", "setrika", "ricecooker", "boombox", "tv", "konsol", "laptop" },
			MaxSkills = 2,
			Quality = 0.72f,
			TimeMul = 1.6f,
			MaxDifficulty = 2,
			LegacyRank = 1,
			LegacyWage = 90000L
		},
		new Type1198_z
		{
			Id = "dimas",
			UpgradeId = "staff_teknisi_hp",
			Name = "Dimas",
			Role = Type870_c.Method6860_d("TEKNISI GADGET"),
			Seed = 3104,
			Blurb = Type870_c.Method6860_d("Bekas teknisi konter HP di mal. Jarinya halus, sabarnya tipis kalau disuruh buka TV."),
			Model = "res://assets/models/chars/char_teknisi_hp.glb",
			StartRank = 2,
			MaxRank = 5,
			Wages = new long[4] { 120000L, 150000L, 185000L, 225000L },
			StartSkills = new string[1] { "hp" },
			Learnable = new string[2] { "konsol", "laptop" },
			MaxSkills = 3,
			Quality = 0.7f,
			TimeMul = 1.6f,
			MaxDifficulty = 2,
			LegacyRank = 4,
			LegacyWage = 150000L,
			LegacySkills = new string[3] { "hp", "konsol", "laptop" },
			WorkLines = new string[3]
			{
				Type870_c.Method6860_d("Yang ini bagian saya, Mas."),
				Type870_c.Method6860_d("Siap, saya bongkar dulu."),
				Type870_c.Method6860_d("Oke, masuk meja saya.")
			},
			WorkMarker = "tech_dimas_work"
		},
		new Type1198_z
		{
			Id = "slamet",
			UpgradeId = "staff_teknisi_tv",
			Name = "Pak Slamet",
			Role = Type870_c.Method6860_d("TEKNISI TV & RADIO"),
			Seed = 3205,
			Blurb = Type870_c.Method6860_d("Tiga puluh tahun membuka radio dan TV tabung. Pelan, tapi jarang salah."),
			Model = "res://assets/models/chars/char_teknisi_tv.glb",
			StartRank = 3,
			MaxRank = 5,
			Wages = new long[3] { 150000L, 190000L, 235000L },
			StartSkills = new string[2] { "radio", "boombox" },
			Learnable = new string[3] { "tv", "kipas", "ricecooker" },
			MaxSkills = 4,
			Quality = 0.74f,
			TimeMul = 1.5f,
			MaxDifficulty = 3,
			LegacyRank = 5,
			LegacyWage = 180000L,
			LegacySkills = new string[5] { "radio", "kipas", "ricecooker", "boombox", "tv" },
			WorkLines = new string[3]
			{
				Type870_c.Method6860_d("Sini, biar Bapak lihat."),
				Type870_c.Method6860_d("Barang begini Bapak hafal."),
				Type870_c.Method6860_d("Taruh di meja Bapak saja.")
			},
			WorkMarker = "tech_slamet_work"
		}
	};

	public static Type1198_z Yoga => field12087_A[0];

	public static Type1198_z Method11531_A(string P_0)
	{
		if (P_0 != null)
		{
			return field12087_A.FirstOrDefault((Type1198_z type1198_z) => type1198_z.Id == P_0);
		}
		return null;
	}

	public static Type1198_z Method11532_a(string P_0)
	{
		if (P_0 != null)
		{
			return field12087_A.FirstOrDefault((Type1198_z type1198_z) => type1198_z.UpgradeId == P_0);
		}
		return null;
	}

	public static string Method11533_A(IEnumerable<string> P_0)
	{
		return string.Join(", ", from text in (P_0 ?? Array.Empty<string>()).Select(Method11534_B)
			where text != null
			select text);
	}

	public static string Method11534_B(string P_0)
	{
		string text = Type1082_a.Method10204_a(P_0)?.Short;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		text = Type870_c.Method6855_b(text);
		if (!(text == text.ToUpperInvariant()))
		{
			return text.ToLowerInvariant();
		}
		return text;
	}
}
