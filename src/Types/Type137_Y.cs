using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_G;
using Recovered_a;

namespace Recovered_E;

public sealed class Type137_Y : Type134_k
{

	private static readonly CultureInfo field1446_A = CultureInfo.GetCultureInfo("id-ID");

	private static CultureInfo Culture
	{
		get
		{
			if (!Type870_c.English)
			{
				return field1446_A;
			}
			return CultureInfo.InvariantCulture;
		}
	}

	public override string Virtual_A(MiniGame P_0)
	{
		return "quiz";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Ukur resistornya"), Type870_c.Method6859_A("{0} adalah komponen kecil bergelang warna yang menahan arus listrik. Kalau nilainya berubah, barangnya bermasalah. Nilainya diukur dengan {1}: alat ukur dengan dua ujung, merah dan hitam.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Resistor")), Type134_k.Method1176_A("multimeter")));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is QuizGame quizGame)
		{
			if (!quizGame.LeftPlaced && !quizGame.RightPlaced)
			{
				return quizGame.State != QuizGame.Stage.Probe;
			}
			return true;
		}
		return false;
	}

	public static string Method1192_A(double P_0)
	{
		return P_0.ToString((P_0 >= 100.0) ? "N0" : "0.##", Culture) + " Ohm";
	}

	public static string Method1193_A(QuizGame.Type504_a P_0)
	{
		string item = QuizGame.Method3717_a(P_0.field4470_A).unit;
		string text = Method1192_A(P_0.field4470_A);
		string text2 = Type1077_y.Method10147_A(P_0.field4470_A);
		string text3 = item switch
		{
			"mΩ" => Type870_c.Method6859_A("Huruf {0} di satuannya berarti seperseribu, jadi angkanya dibagi 1.000: sekitar {1}", Type134_k.Method1176_A("m"), Type134_k.Method1176_A(text)), 
			"kΩ" => Type870_c.Method6859_A("Huruf {0} di satuannya berarti ribu, jadi angkanya dikali 1.000: sekitar {1}", Type134_k.Method1176_A("k"), Type134_k.Method1176_A(text)), 
			"MΩ" => Type870_c.Method6859_A("Huruf {0} di satuannya berarti juta, jadi angkanya dikali 1.000.000: sekitar {1}", Type134_k.Method1176_A("M"), Type134_k.Method1176_A(text)), 
			_ => Type870_c.Method6859_A("Satuannya {0} (Ohm) tanpa huruf lain, jadi angkanya langsung dibaca: sekitar {1}", Type134_k.Method1176_A("Ω"), Type134_k.Method1176_A(text)), 
		};
		if (!(text2 == text))
		{
			return Type870_c.Method6859_A("{0}, yang ditulis {1}.", text3, Type134_k.Method1176_A(text2));
		}
		return text3 + ".";
	}

	public static string Method1194_a(QuizGame.Type504_a P_0)
	{
		string text = P_0.field4473_B switch
		{
			-2 => Type870_c.Method6855_b("dibagi 100"), 
			-1 => Type870_c.Method6855_b("dibagi 10"), 
			_ => Type870_c.Method6859_A("dikali {0}", ((long)Math.Pow(10.0, Math.Max(0, P_0.field4473_B))).ToString("N0", Culture)), 
		};
		return Type870_c.Method6859_A("Gelang warnanya berkata sama: {0} = {1}, {2} = {3}, lalu {4} = {5}. Jadi {6}{7} {8} = {9}.", Type870_c.Method6855_b(QuizGame.field4410_A[P_0.field4471_A]), P_0.field4471_A, Type870_c.Method6855_b(QuizGame.field4410_A[P_0.field4472_a]), P_0.field4472_a, Type870_c.Method6855_b(QuizGame.Method3712_A(P_0.field4473_B)), text, P_0.field4471_A, P_0.field4472_a, text, Method1192_A(P_0.field4470_A));
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		QuizGame field1447_A = (QuizGame)P_0;
		QuizGame.Type504_a field1448_A = field1447_A.Current;
		switch (field1447_A.State)
		{
		case QuizGame.Stage.Probe:
		{
			_ = field1447_A.LeftPlaced;
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tempelkan kedua ujung multimeter");
			type131_A.field1434_a = Type870_c.Method6859_A("Resistornya sudah dijepit di depanmu. {0} ujung kakinya yang {1}, kiri dan kanan: ujung multimeter menempel di sana.", Type134_k.Method1176_A(Type870_c.Method6855_b("Klik")), Type134_k.Method1176_A(Type870_c.Method6855_b("berkedip")));
			return type131_A;
		}
		case QuizGame.Stage.Sync:
			return new Type130_X.Type131_A
			{
				field1433_A = Type870_c.Method6855_b("Tunggu angkanya diam"),
				field1434_a = Type870_c.Method6855_b("Angka di layar multimeter masih bergerak. Sebentar lagi ia berhenti di nilai resistornya.")
			};
		case QuizGame.Stage.Answer:
		{
			string text = Type1077_y.Method10147_A(field1448_A.field4474_A[field1448_A.field4475_b]);
			QuizGame.Method3717_a(field1448_A.field4470_A);
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Baca hasilnya");
			type131_A.field1434_a = Type870_c.Method6859_A("Lihat layar multimeter: angkanya bergoyang sedikit, itu wajar. {0} Cari jawaban yang paling dekat. {1} Jawabannya {2}: {3} pilihan itu.", Method1193_A(field1448_A), Method1194_a(field1448_A), Type134_k.Method1177_a(text), Type134_k.Method1176_A(Type870_c.Method6855_b("klik")));
			type131_A.field1437_A = () => Type130_X.Method1154_A(field1447_A.Panel?.Method1677_A(field1448_A.field4475_b));
			type131_A.field1439_b = Type870_c.Method6855_b("Klik");
			type131_A.field1440_A = true;
			return type131_A;
		}
		default:
			return null;
		}
	}
}
