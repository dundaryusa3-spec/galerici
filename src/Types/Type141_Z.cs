using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_f;

namespace Recovered_E;

public sealed class Type141_Z : Type134_k
{

	public const int field1450_A = 2;

	public override string Virtual_A(MiniGame P_0)
	{
		return "probe";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Cari bagian yang rusak"), Type870_c.Method6859_A("{0} mengukur tegangan listrik (satuan volt, {1}) di {2} pada papan. Kartu {3} di kiri mencatat angka yang seharusnya di tiap titik. Titik yang angkanya jauh berbeda menunjukkan bagian yang rusak.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Multimeter")), Type134_k.Method1176_A("V"), Type134_k.Method1176_A(Type870_c.Method6855_b("titik uji")), Type134_k.Method1176_A(Type870_c.Method6855_b("Skema"))));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is ProbeGame probeGame)
		{
			if (probeGame.Measuring == null)
			{
				return probeGame.Points.Any((ProbeGame.Type450_A type450_A) => type450_A.field3749_B);
			}
			return true;
		}
		return false;
	}

	private static string Method1210_A(ProbeGame.Type450_A P_0)
	{
		return Type134_k.Method1176_A(P_0.field3741_A);
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		ProbeGame field1456_A = (ProbeGame)P_0;
		if (field1456_A.State != ProbeGame.Stage.Play)
		{
			return null;
		}
		ProbeGame.Type450_A field1457_A = field1456_A.Points.FirstOrDefault((ProbeGame.Type450_A type450_A2) => type450_A2.field3747_A);
		if (field1457_A == null)
		{
			return null;
		}
		ProbeGame.Type450_A measuring = field1456_A.Measuring;
		Type130_X.Type131_A type131_A;
		if (measuring != null && field1456_A.Settle01 < 1f)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tunggu angkanya diam");
			type131_A.field1434_a = Type870_c.Method6859_A("Ujung merah menempel di {0}. Angka di layar multimeter masih bergerak: tahan di situ sampai berhenti.", Method1210_A(measuring));
			return type131_A;
		}
		if (field1457_A.field3749_B)
		{
			string text = ProbeGame.Method3323_A(field1457_A.field3746_B) + " V";
			string text2 = ProbeGame.Method3324_a(field1457_A.field3744_A);
			Control field1459_A = field1456_A.Card?.FindChild("MarkButton", recursive: true, owned: false) as Control;
			bool field1460_A = field1456_A.Selected == field1457_A || field1456_A.Measuring == field1457_A;
			string text3 = (Type976_p.IsMobile ? Type870_c.Method6859_A("Ketuk {0} lalu tekan {1}.", Method1210_A(field1457_A), Type134_k.Method1176_A(Type870_c.Method6855_b("Tandai Rusak"))) : Type870_c.Method6859_A("Arahkan ke {0}, lalu {1} atau tekan {2} untuk menandainya rusak.", Method1210_A(field1457_A), Type134_k.Method1176_A(Type870_c.Method6855_b("klik kanan")), Type134_k.Method1176_A(Type870_c.Method6855_b("[Spasi]"))));
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6861_a("primer", "Ini titiknya");
			type131_A.field1434_a = Type870_c.Method6859_A("Di {0} multimeter membaca {1}, padahal Skema menulis {2}. Itu {3}, bukan selisih kecil: di sinilah rusaknya. {4}", Method1210_A(field1457_A), Type134_k.Method1178_B(text), Type134_k.Method1176_A(text2), Type134_k.Method1178_B(Type870_c.Method6855_b("jauh berbeda")), text3);
			type131_A.field1437_A = () => (!(field1459_A != null && field1460_A)) ? new Rect2?(Type130_X.Method1155_A(field1456_A.Method3321_a(field1457_A))) : Type130_X.Method1154_A(field1459_A);
			type131_A.field1439_b = ((field1459_A != null && field1460_A) ? Type870_c.Method6855_b("Klik") : (Type976_p.IsMobile ? Type870_c.Method6855_b("Ketuk") : Type870_c.Method6855_b("Klik kanan")));
			type131_A.field1440_A = field1459_A != null && field1460_A;
			return type131_A;
		}
		ProbeGame.Type450_A selected = field1456_A.Selected;
		ProbeGame.Type450_A type450_A = ((selected != null && selected.field3749_B && !selected.field3747_A) ? selected : null);
		int num = field1456_A.Points.Count((ProbeGame.Type450_A type450_A2) => type450_A2.field3749_B && !type450_A2.field3747_A);
		ProbeGame.Type450_A field1458_a = ((num >= 2) ? field1457_A : (field1456_A.Points.FirstOrDefault((ProbeGame.Type450_A type450_A2) => !type450_A2.field3749_B && !type450_A2.field3748_a && !type450_A2.field3747_A) ?? field1457_A));
		string text4 = ((type450_A == null) ? "" : Type870_c.Method6859_A("{0}: multimeter {1}, Skema {2}. Hampir sama, dan selisih kecil itu wajar: titik ini {3}. ", Method1210_A(type450_A), Type134_k.Method1176_A(ProbeGame.Method3323_A(type450_A.field3746_B) + " V"), Type134_k.Method1176_A(ProbeGame.Method3324_a(type450_A.field3744_A)), Type134_k.Method1177_a(Type870_c.Method6855_b("sehat"))));
		type131_A = new Type130_X.Type131_A();
		type131_A.field1433_A = ((type450_A == null) ? Type870_c.Method6855_b("Ukur titik uji") : Type870_c.Method6861_a("primer", "Lanjut ke titik berikutnya"));
		type131_A.field1434_a = text4 + Type870_c.Method6859_A("{0} {1} di papan dan tahan di sana sampai angkanya diam. Menurut Skema, seharusnya {2}.", Type134_k.Method1176_A(Type870_c.Method6855_b("Klik")), Method1210_A(field1458_a), Type134_k.Method1176_A(ProbeGame.Method3324_a(field1458_a.field3744_A)));
		type131_A.field1437_A = () => Type130_X.Method1155_A(field1456_A.Method3321_a(field1458_a), 30f);
		type131_A.field1439_b = Type870_c.Method6859_A("Klik {0}", field1458_a.field3741_A);
		return type131_A;
	}
}
