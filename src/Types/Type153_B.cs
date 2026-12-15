using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_E;
using Recovered_a;
using Recovered_f;

namespace Recovered_e;

public sealed class Type153_B : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		return "pulltab";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Cabut baterai lama"), Type870_c.Method6859_A("Baterai ditempel ke badan HP dengan pita perekat. Ujung pita itu ({0}) ditarik pelan dan stabil sampai lemnya lepas. Baterai kembung tidak boleh dicongkel paksa: bisa {1}.", Type134_k.Method1176_A("pull-tab"), Type134_k.Method1178_B(Type870_c.Method6855_b("terbakar"))));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is PullTabGame pullTabGame)
		{
			if (!pullTabGame.Gripped && !(pullTabGame.Progress > 0f))
			{
				return pullTabGame.Snaps > 0;
			}
			return true;
		}
		return false;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		PullTabGame field1469_A = (PullTabGame)P_0;
		if (field1469_A.Releasing)
		{
			return null;
		}
		Type130_X.Type131_A type131_A;
		if (!field1469_A.Gripped)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = ((field1469_A.Progress > 0f || field1469_A.Snaps > 0) ? Type870_c.Method6855_b("Jepit lagi ujung pitanya") : Type870_c.Method6855_b("Jepit ujung pita"));
			type131_A.field1434_a = Type870_c.Method6859_A("{0} di ujung pita yang menyala, lalu tarik pelan {1}. Jarum di kiri naik makin jauh ditarik: jaga di {2}. Di {3} pitanya bisa putus.", Type134_k.Method1176_A(Type870_c.Method6855_b("Tekan dan tahan")), Type134_k.Method1176_A(Type870_c.Method6855_b("ke bawah")), Type134_k.Method1177_a(Type870_c.Method6855_b("STABIL")), Type134_k.Method1178_B(Type870_c.Method6855_b("TEGANG"))) + ((field1469_A.Snaps > 0) ? Type870_c.Method6859_A(" Tadi {0} karena terlalu kencang: tarik lebih pelan.", Type134_k.Method1178_B(Type870_c.Method6861_a("pm tadi", "putus"))) : "");
			type131_A.field1437_A = () => (!field1469_A.CanGrip) ? ((Rect2?)null) : new Rect2?(Type130_X.Method1155_A(field1469_A.Ctx.Method638_B(field1469_A.GrabPoint), 30f));
			type131_A.field1439_b = Type870_c.Method6855_b("Tahan di sini");
			return type131_A;
		}
		if (field1469_A.Tension >= field1469_A.StableTo)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Kendorkan sedikit");
			type131_A.field1434_a = Type870_c.Method6859_A("Jarum masuk {0}. Kurangi tarikan (geser sedikit ke atas, jangan dilepas) sampai jarum kembali ke {1}. Kalau dibiarkan, pitanya {2} dan sebagian lem menempel lagi.", Type134_k.Method1178_B(Type870_c.Method6855_b("TEGANG")), Type134_k.Method1177_a(Type870_c.Method6855_b("STABIL")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm pita", "putus")));
			type131_A.field1437_A = () => Type130_X.Method1154_A(field1469_A.Gauge);
			type131_A.field1440_A = true;
			type131_A.field1441_a = true;
			return type131_A;
		}
		if (field1469_A.KeysEnabled && field1469_A.KeysRunning)
		{
			string text = (Type976_p.IsMobile ? Type870_c.Method6859_A("Sambil menarik, tombol di layar menyala bergantian. {0} yang menyala dengan jari lain saat cincinnya menutup: lemnya lepas lebih cepat.", Type134_k.Method1176_A(Type870_c.Method6855_b("Ketuk"))) : Type870_c.Method6859_A("Sambil menarik, tombol di bawah menyala bergantian. Tekan tombol yang sama di keyboard ({0} atau panah) saat cincinnya menutup: lemnya lepas lebih cepat.", Type134_k.Method1176_A("W A S D")));
			string text2 = (field1469_A.LateKeyCounts ? Type870_c.Method6859_A(" Tombol yang terlewat atau salah membuat jarum {0}.", Type134_k.Method1178_B(Type870_c.Method6855_b("melonjak"))) : Type870_c.Method6859_A(" Ini {0}: dibiarkan pun tidak apa-apa. Yang utama, jarum tetap di {1}.", Type134_k.Method1176_A("bonus"), Type134_k.Method1177_a(Type870_c.Method6855_b("STABIL"))));
			return new Type130_X.Type131_A
			{
				field1433_A = (field1469_A.LateKeyCounts ? Type870_c.Method6855_b("Tekan tombol yang menyala") : Type870_c.Method6855_b("Bonus: tombol yang menyala")),
				field1434_a = text + text2,
				field1437_A = () => Type130_X.Method1154_A(field1469_A.KeyStrip),
				field1440_A = true,
				field1441_a = true
			};
		}
		type131_A = new Type130_X.Type131_A();
		type131_A.field1433_A = Type870_c.Method6855_b("Jaga jarum di STABIL");
		type131_A.field1434_a = Type870_c.Method6859_A("Makin jauh ditarik, jarum makin naik. Tahan di {0}: lemnya lepas sedikit demi sedikit (lihat {1}). Di {2} tidak terjadi apa-apa, di {3} pitanya bisa {4}.", Type134_k.Method1177_a(Type870_c.Method6855_b("STABIL")), Type134_k.Method1176_A(Type870_c.Method6855_b("Status Lem")), Type134_k.Method1176_A(Type870_c.Method6855_b("KENDOR")), Type134_k.Method1178_B(Type870_c.Method6855_b("TEGANG")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm pita", "putus")));
		type131_A.field1437_A = () => Type130_X.Method1154_A(field1469_A.Gauge);
		type131_A.field1440_A = true;
		type131_A.field1441_a = true;
		return type131_A;
	}
}
