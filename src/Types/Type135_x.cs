using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_G;
using Recovered_a;

namespace Recovered_E;

public sealed class Type135_x : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		Type73_F ctx = P_0.Ctx;
		if (ctx == null || ctx.Ticket?.IsPc != true)
		{
			if (!((ScrewsGame)P_0).Step.Closing)
			{
				return "screws_open";
			}
			return "screws_close";
		}
		return null;
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		if (!((ScrewsGame)P_0).Step.Closing)
		{
			return (Type870_c.Method6855_b("Buka penutupnya"), Type870_c.Method6855_b("Bagian dalam barang ini tertutup dan dipegang beberapa sekrup. Semua sekrup dilepas dulu supaya bisa dibuka."));
		}
		return (Type870_c.Method6855_b("Tutup kembali"), Type870_c.Method6855_b("Perbaikannya beres. Yang tadi dibuka dipasang lagi: penutupnya kembali ke tempatnya dan sekrupnya dikencangkan satu per satu."));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is ScrewsGame screwsGame)
		{
			if (screwsGame.ActiveIndex < 0)
			{
				return screwsGame.DoneCount > 0;
			}
			return true;
		}
		return false;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		ScrewsGame field1445_A = (ScrewsGame)P_0;
		int num = field1445_A.Count - field1445_A.DoneCount;
		if (num <= 0)
		{
			return null;
		}
		bool closing = field1445_A.Closing;
		Type130_X.Type131_A type131_A;
		if (field1445_A.ActiveIndex >= 0)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Lepas di zona hijau");
			type131_A.field1434_a = (closing ? Type870_c.Method6859_A("Batangnya terisi selama ditahan. {0} saat isinya berada di pita {1}: terlalu cepat sekrupnya longgar, terlalu lama kepalanya rusak.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Lepas")), Type134_k.Method1177_a(Type870_c.Method6855_b("HIJAU"))) : Type870_c.Method6859_A("Jarumnya berputar selama ditahan. {0} tepat saat jarum berada di busur {1}. Di luar hijau obengnya selip dan kepala sekrup bisa rusak.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Lepas")), Type134_k.Method1177_a(Type870_c.Method6855_b("HIJAU"))));
			type131_A.field1437_A = () => field1445_A.GaugeRect;
			type131_A.field1440_A = true;
			type131_A.field1441_a = true;
			return type131_A;
		}
		if (Enumerable.Range(0, field1445_A.Count).FirstOrDefault((int num2) => !field1445_A.Method4103_a(num2), -1) < 0)
		{
			return null;
		}
		type131_A = new Type130_X.Type131_A();
		type131_A.field1433_A = (closing ? Type870_c.Method6855_b("Kencangkan sekrupnya") : Type870_c.Method6855_b("Lepas sekrupnya"));
		type131_A.field1434_a = (closing ? Type870_c.Method6859_A("Arahkan obeng ke {0} yang menyala, lalu {1}. Sekrupnya masuk dan sebuah batang mulai terisi.", Type134_k.Method1176_A(Type870_c.Method6855_b("lubang sekrup")), Type134_k.Method1176_A(Type870_c.Method6855_b("tekan dan tahan"))) : Type870_c.Method6859_A("Arahkan obeng ke {0} yang menyala, lalu {1}. Sebuah jarum mulai berputar mengelilingi sekrup.", Type134_k.Method1176_A(Type870_c.Method6855_b("sekrup")), Type134_k.Method1176_A(Type870_c.Method6855_b("tekan dan tahan")))) + ((num > 1) ? Type870_c.Method6859_A(" Masih {0} sekrup, urutannya bebas.", num) : Type870_c.Method6855_b(" Tinggal satu."));
		return type131_A;
	}
}
