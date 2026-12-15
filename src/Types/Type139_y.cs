using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_g;

namespace Recovered_E;

public sealed class Type139_y : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		return "solder";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Menyolder"), Type870_c.Method6859_A("{0} itu seperti lem dari logam: timah dilelehkan supaya kaki komponen menempel kuat ke papan. Sambungan yang kusam atau retak dilelehkan ulang sampai mengilap lagi.", Type134_k.Method1176_A("Solder")));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is SolderGame solderGame)
		{
			if (!solderGame.Heating && solderGame.JointsDone <= 0)
			{
				return solderGame.FailedAttempts > 0;
			}
			return true;
		}
		return false;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		SolderGame field1449_A = (SolderGame)P_0;
		if (field1449_A.Closing || field1449_A.JointsDone >= field1449_A.JointCount)
		{
			return null;
		}
		Type130_X.Type131_A type131_A;
		if (field1449_A.Heating)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Angkat saat meleleh");
			type131_A.field1434_a = Type870_c.Method6859_A("Batang panas di samping titik itu naik selama ditahan. {0} saat isinya berada di pita {1}: terlalu cepat timahnya belum meleleh, terlalu lama papannya {2}.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Lepas")), Type134_k.Method1177_a(Type870_c.Method6855_b("HIJAU (MELELEH)")), Type134_k.Method1178_B(Type870_c.Method6855_b("gosong")));
			return type131_A;
		}
		if (Enumerable.Range(0, field1449_A.JointCount).FirstOrDefault((int num2) => !field1449_A.Method4778_c(num2) && field1449_A.Method4780_d(num2) <= 0f, -1) < 0)
		{
			return new Type130_X.Type131_A
			{
				field1433_A = Type870_c.Method6855_b("Tunggu sebentar"),
				field1434_a = Type870_c.Method6855_b("Titik itu terlalu panas. Biarkan dingin sebentar, lalu coba lagi dan lepas lebih cepat.")
			};
		}
		int num = field1449_A.JointCount - field1449_A.JointsDone;
		type131_A = new Type130_X.Type131_A();
		type131_A.field1433_A = Type870_c.Method6855_b("Tempelkan ujung solder");
		type131_A.field1434_a = Type870_c.Method6859_A("Arahkan ujung solder ke {0} yang ditunjuk panah, lalu {1}.", Type134_k.Method1176_A(Type870_c.Method6855_b("titik bercincin kuning")), Type134_k.Method1176_A(Type870_c.Method6855_b("tekan dan tahan"))) + ((num > 1) ? Type870_c.Method6859_A(" Ada {0} titik yang harus dilelehkan ulang.", num) : Type870_c.Method6855_b(" Tinggal satu titik."));
		return type131_A;
	}
}
