using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Recovered_B;
using ServisJaya;

namespace Recovered_C;

public static class Type1207_C
{
	public readonly struct Type1208_A : IEquatable<Type1208_A>
	{
		[CompilerGenerated]
		private readonly string field12130_A;

		[CompilerGenerated]
		private readonly string field12131_a;

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return field12130_A;
			}
			[CompilerGenerated]
			init
			{
				field12130_A = value;
			}
		}

		public string VoiceKey
		{
			[CompilerGenerated]
			get
			{
				return field12131_a;
			}
			[CompilerGenerated]
			init
			{
				field12131_a = value;
			}
		}

		public Type1208_A(string P_0, string P_1)
		{
			field12130_A = P_0;
			field12131_a = P_1;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Bark");
			stringBuilder.Append(" { ");
			if (Method11559_A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Method11559_A(StringBuilder P_0)
		{
			P_0.Append("Text = ");
			P_0.Append((object?)Text);
			P_0.Append(", VoiceKey = ");
			P_0.Append((object?)VoiceKey);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Type1208_A P_0, Type1208_A P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Type1208_A P_0, Type1208_A P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<string>.Default.GetHashCode(field12130_A) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field12131_a);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Type1208_A)
			{
				return Equals((Type1208_A)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Type1208_A P_0)
		{
			if (EqualityComparer<string>.Default.Equals(field12130_A, P_0.field12130_A))
			{
				return EqualityComparer<string>.Default.Equals(field12131_a, P_0.field12131_a);
			}
			return false;
		}

		[CompilerGenerated]
		public void Method11565_A(out string P_0, out string P_1)
		{
			P_0 = Text;
			P_1 = VoiceKey;
		}
	}

	public static readonly string[] field12093_A = new string[5]
	{
		Type870_c.Method6860_d("Permisi, Mas!"),
		Type870_c.Method6860_d("Assalamualaikum. Mas, mau servis, nih."),
		Type870_c.Method6860_d("Mas, bisa benerin ini nggak?"),
		Type870_c.Method6860_d("Selamat {waktu}, Mas. Mau minta tolong."),
		Type870_c.Method6860_d("Mas Raka, ada waktu? Ini rusak lagi.")
	};

	public static readonly string[] field12094_a = new string[3]
	{
		Type870_c.Method6860_d("Kira-kira berapa ya, Mas?"),
		Type870_c.Method6860_d("Ongkosnya berapa, Mas?"),
		Type870_c.Method6860_d("Mahal nggak, Mas?")
	};

	public static readonly string[] field12095_B = new string[3]
	{
		Type870_c.Method6860_d("Ya udah, deh. Tolong dikerjain ya, Mas."),
		Type870_c.Method6860_d("Oke, setuju. Yang penting beres."),
		Type870_c.Method6860_d("Boleh, Mas. Saya percaya sama Mas Raka.")
	};

	public static readonly string[] field12096_b = new string[3]
	{
		Type870_c.Method6860_d("Wah, murah! Makasih ya, Mas."),
		Type870_c.Method6860_d("Alhamdulillah, masih terjangkau."),
		Type870_c.Method6860_d("Sip! Langganan deh saya di sini.")
	};

	public static readonly string[] field12097_C = new string[3]
	{
		Type870_c.Method6860_d("Waduh, mahal amat. Bisa kurang, nggak?"),
		Type870_c.Method6860_d("Kok mahal, Mas? Di sebelah lebih murah, lho."),
		Type870_c.Method6860_d("Kurangin dikit lah, Mas. Langganan, nih.")
	};

	public static readonly string[] field12098_c = new string[3]
	{
		Type870_c.Method6860_d("Nggak jadi deh, Mas. Kemahalan."),
		Type870_c.Method6860_d("Ya sudah, saya cari tempat lain saja."),
		Type870_c.Method6860_d("Waduh, nggak dulu deh.")
	};

	public static readonly string[] field12099_D = new string[3]
	{
		Type870_c.Method6860_d("Yah... ya sudah, Mas."),
		Type870_c.Method6860_d("Oh, nggak bisa ya? Baiklah."),
		Type870_c.Method6860_d("Kirain bisa. Permisi, Mas.")
	};

	public static readonly string[] field12100_d = new string[3]
	{
		Type870_c.Method6860_d("Oh, alatnya belum ada ya. Ya sudah, nanti saya ke sini lagi."),
		Type870_c.Method6860_d("Belum punya alatnya? Nggak apa-apa, Mas."),
		Type870_c.Method6860_d("Ya sudah, kalau alatnya sudah ada kabari ya, Mas.")
	};

	public static readonly string[] field12101_E = new string[2]
	{
		Type870_c.Method6860_d("Alatnya belum ada juga, Mas? Ya sudah, saya bawa pulang saja."),
		Type870_c.Method6860_d("Belum dibeli juga alatnya? Saya ambil lagi barangnya, ya.")
	};

	public static readonly string[] field12102_e = new string[3]
	{
		Type870_c.Method6860_d("Saya tunggu di sini ya, Mas."),
		Type870_c.Method6860_d("Saya tungguin aja, deh."),
		Type870_c.Method6860_d("Ditunggu bisa kan, Mas?")
	};

	public static readonly string[] field12103_F = new string[3]
	{
		Type870_c.Method6860_d("Saya tinggal dulu ya, nanti saya ambil."),
		Type870_c.Method6860_d("Saya tinggal sebentar ya, Mas."),
		Type870_c.Method6860_d("Nanti saya ke sini lagi ya, Mas.")
	};

	public static readonly string[] field12104_f = new string[2]
	{
		Type870_c.Method6860_d("Nanti {waktu} saya ke sini lagi."),
		Type870_c.Method6860_d("Saya tinggal dulu ya, nanti {waktu} saya ambil.")
	};

	public static readonly string[] field12105_G = new string[2]
	{
		Type870_c.Method6860_d("Saya titip dulu ya, Mas. {n} hari lagi saya ke sini."),
		Type870_c.Method6860_d("Ya sudah, saya tinggal dulu. {n} hari lagi saya ambil.")
	};

	public static readonly string[] field12106_g = new string[2]
	{
		Type870_c.Method6860_d("Ini uang mukanya, Mas. {n} hari lagi saya ke sini."),
		Type870_c.Method6860_d("Saya DP dulu ya. {n} hari lagi saya ambil PC-nya.")
	};

	public static readonly string[] field12107_H = new string[2]
	{
		Type870_c.Method6860_d("Besok saya ambil ya, Mas."),
		Type870_c.Method6860_d("Saya tinggal dulu ya, besok saya ke sini lagi.")
	};

	public static readonly string[] field12108_h = new string[3]
	{
		Type870_c.Method6860_d("Mas, gimana? Kira-kira sudah selesai?"),
		Type870_c.Method6860_d("Mas, punya saya sudah jadi?"),
		Type870_c.Method6860_d("Permisi, Mas. Mau ambil servisan.")
	};

	public static readonly string[] field12109_I = new string[3]
	{
		Type870_c.Method6860_d("Mas, PC yang dipajang itu masih ada? Saya mau beli."),
		Type870_c.Method6860_d("Permisi, Mas. Saya mau beli PC rakitan yang di rak itu."),
		Type870_c.Method6860_d("Mas, PC pajangannya saya ambil, ya. Cocok sama harganya.")
	};

	public static readonly string[] field12110_i = new string[3]
	{
		Type870_c.Method6860_d("Mantap, langsung saya bawa pulang ya, Mas."),
		Type870_c.Method6860_d("Makasih, Mas. Rakitannya rapi."),
		Type870_c.Method6860_d("Sip, sudah lama saya cari PC begini. Makasih!")
	};

	public static readonly string[] field12111_J = new string[2]
	{
		Type870_c.Method6860_d("Ya sudah, segitu saya ambil. Nanti saya benahi sendiri."),
		Type870_c.Method6860_d("Agak ragu sih, Mas... tapi harganya cocok.")
	};

	public static readonly string[] field12112_j = new string[3]
	{
		Type870_c.Method6860_d("Lho, belum jadi juga?"),
		Type870_c.Method6860_d("Kok belum, Mas? Katanya hari ini."),
		Type870_c.Method6860_d("Yah... saya balik lagi nanti, deh.")
	};

	public static readonly string[] field12113_K = new string[3]
	{
		Type870_c.Method6860_d("Wah, nyala lagi! Makasih banyak ya, Mas!"),
		Type870_c.Method6860_d("Mantap! Kayak baru lagi."),
		Type870_c.Method6860_d("Hebat, Mas Raka. Nggak salah saya ke sini.")
	};

	public static readonly string[] field12114_k = new string[3]
	{
		Type870_c.Method6860_d("Terima kasih, Mas."),
		Type870_c.Method6860_d("Oke, makasih ya."),
		Type870_c.Method6860_d("Sip, sudah bisa. Makasih.")
	};

	public static readonly string[] field12115_L = new string[3]
	{
		Type870_c.Method6860_d("Hmm... ya sudah lah."),
		Type870_c.Method6860_d("Kok masih agak aneh ya, Mas?"),
		Type870_c.Method6860_d("Semoga awet deh...")
	};

	public static readonly string[] field12116_l = new string[3]
	{
		Type870_c.Method6860_d("Lho, kok malah tambah rusak?!"),
		Type870_c.Method6860_d("Aduh... kecewa saya, Mas."),
		Type870_c.Method6860_d("Nggak mau bayar saya kalau begini.")
	};

	public static readonly string[] field12117_M = new string[3]
	{
		Type870_c.Method6860_d("Lho, kok lama banget, sih?"),
		Type870_c.Method6860_d("Saya nggak punya waktu seharian, Mas!"),
		Type870_c.Method6860_d("Sudah, saya pergi saja!")
	};

	public static readonly string[] field12118_m = new string[4]
	{
		Type870_c.Method6860_d("Mari, Mas."),
		Type870_c.Method6860_d("Saya pamit dulu ya."),
		Type870_c.Method6860_d("Assalamualaikum."),
		Type870_c.Method6860_d("Makasih, Mas. Mari.")
	};

	public static readonly string[] field12119_N = new string[6]
	{
		Type870_c.Method6860_d("Panas ya hari ini."),
		Type870_c.Method6860_d("Ramai juga tokonya sekarang."),
		Type870_c.Method6860_d("Radio lama memang bandel-bandel."),
		Type870_c.Method6860_d("Anak saya minta HP baru terus."),
		Type870_c.Method6860_d("Listrik naik lagi katanya."),
		Type870_c.Method6860_d("Dulu saya juga suka utak-atik radio.")
	};

	private static readonly (string[] Lines, string Key)[] field12120_A = new(string[], string)[17]
	{
		(field12093_A, "greet"),
		(field12108_h, "pickup"),
		(field12095_B, "accept"),
		(field12096_b, "cheap"),
		(field12102_e, "wait"),
		(field12103_F, "return"),
		(field12104_f, "later"),
		(field12107_H, "tomorrow"),
		(field12097_C, "haggle"),
		(field12098_c, "refuse"),
		(field12099_D, "rejected"),
		(field12112_j, "notready"),
		(field12117_M, "angrywait"),
		(field12113_K, "great"),
		(field12114_k, "ok"),
		(field12115_L, "poor"),
		(field12116_l, "failed")
	};

	public static readonly string[] field12121_n = new string[3]
	{
		Type870_c.Method6860_d("Paket, Mas!"),
		Type870_c.Method6860_d("Permisi, paket!"),
		Type870_c.Method6860_d("Misi, Mas. Ada kiriman, nih.")
	};

	public static readonly string[] field12122_O = new string[2]
	{
		Type870_c.Method6860_d("Makasih, Mas. Mari!"),
		Type870_c.Method6860_d("Sip, makasih ya, Mas!")
	};

	public static readonly string[] field12123_o = new string[1] { Type870_c.Method6860_d("Nggak ada yang terima. Saya antar lagi besok, ya.") };

	private static readonly (string[] Lines, string Key)[] field12124_a = new(string[], string)[3]
	{
		(field12121_n, "parcel"),
		(field12122_O, "thanks"),
		(field12123_o, "gaveup")
	};

	private static readonly (string[] Lines, string Key)[] field12125_B = new(string[], string)[5]
	{
		(Type1295_p.field12882_E, "call"),
		(Type1295_p.field12883_e, "ask"),
		(Type1295_p.field12884_F, "happy"),
		(Type1295_p.field12885_f, "sad"),
		(Type1295_p.field12886_G, "gaveup")
	};

	public static readonly string[] field12126_P = new string[3]
	{
		Type870_c.Method6860_d("Selamat datang di Sosy's Workbench!"),
		Type870_c.Method6860_d("Silakan, Pak, Bu. Ada yang bisa dibantu?"),
		Type870_c.Method6860_d("Monggo, ditaruh di sini saja.")
	};

	public static readonly string[] field12127_p = new string[2]
	{
		Type870_c.Method6860_d("Ini notanya ya. Terima kasih!"),
		Type870_c.Method6860_d("Sudah beres. Ditunggu kedatangannya lagi!")
	};

	public static readonly string[] field12128_Q = new string[3]
	{
		Type870_c.Method6860_d("Yang ini biar saya, Mas."),
		Type870_c.Method6860_d("Siap, saya kerjain."),
		Type870_c.Method6860_d("Beres, Mas!")
	};

	public static readonly string[] field12129_q = new string[7]
	{
		Type870_c.Method6860_d("Harga MURAH bikin pelanggan senang dan reputasi cepat naik, tapi untungnya tipis."),
		Type870_c.Method6860_d("Pelanggan yang menunggu di kursi punya batas sabar. Dahulukan servis yang ditunggu!"),
		Type870_c.Method6860_d("Stok part habis? Pesan di Lapak POS sebelum mulai servis supaya tidak kena ongkos kilat."),
		Type870_c.Method6860_d("Upgrade alat membuat zona hijau di minigame lebih lebar."),
		Type870_c.Method6860_d("Kasir bisa melayani konter sendiri, jadi kamu bebas fokus di meja kerja."),
		Type870_c.Method6860_d("Hasil servis SEMPURNA sering diberi tip oleh pelanggan."),
		Type870_c.Method6860_d("Tekan [Spasi] untuk menjeda waktu, [1][2][3] untuk kecepatan.")
	};

	public static string Method11543_A(Random P_0, string[] P_1)
	{
		if (P_1.Length != 0)
		{
			return Type870_c.Method6855_b(P_1[P_0.Next(P_1.Length)]);
		}
		return "";
	}

	public static string Method11544_A(string P_0, float P_1)
	{
		if (P_0 == null || !P_0.Contains("{waktu}"))
		{
			return P_0;
		}
		return P_0.Replace("{waktu}", Type870_c.Method6861_a("waktu", Method11545_A(P_1)));
	}

	public static string Method11545_A(float P_0)
	{
		if (!(P_0 < 660f))
		{
			if (!(P_0 < 900f))
			{
				return "sore";
			}
			return "siang";
		}
		return "pagi";
	}

	public static Type1208_A Method11546_A(Random P_0, string[] P_1, float P_2)
	{
		if (P_1.Length == 0)
		{
			return new Type1208_A("", null);
		}
		int num = P_0.Next(P_1.Length);
		string text = null;
		(string[], string)[] array = field12120_A;
		for (int i = 0; i < array.Length; i++)
		{
			var (array2, text2) = array[i];
			if (array2 == P_1)
			{
				text = text2 + "_" + (num + 1);
				break;
			}
		}
		if (text == null)
		{
			array = field12124_a;
			for (int i = 0; i < array.Length; i++)
			{
				var (array3, text3) = array[i];
				if (array3 == P_1)
				{
					text = text3 + "_" + (num + 1);
					break;
				}
			}
		}
		if (text == null)
		{
			array = field12125_B;
			for (int i = 0; i < array.Length; i++)
			{
				var (array4, text4) = array[i];
				if (array4 == P_1)
				{
					text = text4 + "_" + (num + 1);
					break;
				}
			}
		}
		if (text != null && P_1[num].Contains("{waktu}"))
		{
			text = text + "_" + Method11545_A(P_2);
		}
		return new Type1208_A(Method11544_A(Type870_c.Method6855_b(P_1[num]), P_2), text);
	}

	public static string Method11547_a(float P_0)
	{
		if (!(P_0 >= 0.92f))
		{
			if (!(P_0 >= 0.78f))
			{
				if (!(P_0 >= 0.55f))
				{
					if (P_0 >= 0.35f)
					{
						return Type870_c.Method6860_d("KURANG RAPI");
					}
					return Type870_c.Method6860_d("GAGAL");
				}
				return Type870_c.Method6860_d("LUMAYAN");
			}
			return Type870_c.Method6860_d("BAGUS!");
		}
		return Type870_c.Method6860_d("SEMPURNA!");
	}

	public static string Method11548_B(float P_0)
	{
		if (!(P_0 >= 4.5f))
		{
			if (!(P_0 >= 3.5f))
			{
				if (!(P_0 >= 2.5f))
				{
					if (P_0 >= 1.5f)
					{
						return Type870_c.Method6860_d("Kurang puas");
					}
					return Type870_c.Method6860_d("Kecewa");
				}
				return Type870_c.Method6860_d("Biasa saja");
			}
			return Type870_c.Method6860_d("Puas");
		}
		return Type870_c.Method6860_d("Puas banget!");
	}

	public static string Method11549_A(PriceTier P_0)
	{
		return P_0 switch
		{
			PriceTier.Murah => Type870_c.Method6860_d("Murah"), 
			PriceTier.Wajar => Type870_c.Method6860_d("Wajar"), 
			_ => Type870_c.Method6860_d("Mahal"), 
		};
	}

	public static string Method11550_b(float P_0)
	{
		if (!(P_0 >= 85f))
		{
			if (!(P_0 >= 65f))
			{
				if (!(P_0 >= 45f))
				{
					if (P_0 >= 25f)
					{
						return Type870_c.Method6860_d("Mulai Dikenal");
					}
					return Type870_c.Method6860_d("Belum Dikenal");
				}
				return Type870_c.Method6860_d("Dipercaya");
			}
			return Type870_c.Method6860_d("Terkenal");
		}
		return Type870_c.Method6860_d("Legendaris");
	}

	public static string Method11551_A(int P_0)
	{
		return (new string[7]
		{
			Type870_c.Method6860_d("Senin"),
			Type870_c.Method6860_d("Selasa"),
			Type870_c.Method6860_d("Rabu"),
			Type870_c.Method6860_d("Kamis"),
			Type870_c.Method6860_d("Jumat"),
			Type870_c.Method6860_d("Sabtu"),
			Type870_c.Method6860_d("Minggu")
		})[((P_0 - 1) % 7 + 7) % 7];
	}
}
