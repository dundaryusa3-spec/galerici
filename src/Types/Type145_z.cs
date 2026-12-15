using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_g;

namespace Recovered_E;

public sealed class Type145_z : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		return "heat";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Lunakkan lem casing"), Type870_c.Method6859_A("Casing belakang HP ditempel dengan lem di sekeliling tepinya. {0} (alat peniup udara panas) melunakkan lem itu, supaya casing bisa dibuka tanpa retak.", Type134_k.Method1176_A(Type870_c.Method6861_a("pm", "Heat gun"))));
	}

	private static bool Method1225_A(TraceGame P_0)
	{
		return Enumerable.Range(0, P_0.SegmentCount).Any((int num) => P_0.Method5424_a(num) > 0.04f);
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is TraceGame traceGame)
		{
			if (!(traceGame.Progress01 > 0f) && traceGame.Overheats <= 0)
			{
				return Method1225_A(traceGame);
			}
			return true;
		}
		return false;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		TraceGame field1463_A = (TraceGame)P_0;
		if (field1463_A.Path == null || field1463_A.Progress01 >= 0.999f)
		{
			return null;
		}
		Type130_X.Type131_A type131_A;
		if (field1463_A.Ctx.MouseDown && field1463_A.Ctx.ToolOk)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Jaga suhu di PAS");
			type131_A.field1434_a = Type870_c.Method6859_A("Geser pelan mengikuti tepi HP. Jarum {0} di kiri naik selama heat gun di atas satu bagian: tahan di {1} sampai garisnya berubah oranye, lalu lanjut. Diam terlalu lama sampai {2} membuat casing {3}.", Type134_k.Method1176_A(Type870_c.Method6855_b("suhu")), Type134_k.Method1177_a(Type870_c.Method6855_b("PAS")), Type134_k.Method1178_B(Type870_c.Method6855_b("PANAS!")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm", "gosong")));
			type131_A.field1437_A = () => Type130_X.Method1154_A(field1463_A.Meter);
			type131_A.field1440_A = true;
			type131_A.field1441_a = true;
			return type131_A;
		}
		int field1464_A = Enumerable.Range(0, field1463_A.SegmentCount).FirstOrDefault((int num) => !field1463_A.Method5423_A(num), -1);
		if (field1464_A < 0)
		{
			return null;
		}
		bool flag = field1463_A.Progress01 > 0f;
		type131_A = new Type130_X.Type131_A();
		type131_A.field1433_A = (flag ? Type870_c.Method6855_b("Lanjutkan bagian yang belum") : Type870_c.Method6855_b("Panaskan tepi casing"));
		type131_A.field1434_a = Type870_c.Method6859_A("Arahkan heat gun ke {0}, {1}, lalu geser pelan mengelilinginya. Bagian yang lemnya sudah lunak berubah {2}; yang masih pucat belum.", Type134_k.Method1176_A(Type870_c.Method6855_b("garis di tepi HP")), Type134_k.Method1176_A(Type870_c.Method6855_b("tekan dan tahan")), Type134_k.Method1177_a(Type870_c.Method6855_b("oranye"))) + ((field1463_A.Overheats > 0) ? Type870_c.Method6859_A(" Tadi ada yang {0}: jangan berhenti lama di satu titik.", Type134_k.Method1178_B(Type870_c.Method6861_a("pm", "gosong"))) : "");
		type131_A.field1437_A = () => Type130_X.Method1155_A(field1463_A.Ctx.Method638_B(field1463_A.Method5425_B(field1464_A)), 30f);
		type131_A.field1439_b = Type870_c.Method6855_b("Tahan di sini");
		return type131_A;
	}
}
