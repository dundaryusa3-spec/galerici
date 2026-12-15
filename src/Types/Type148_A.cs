using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_E;
using Recovered_a;
using Recovered_g;
using ServisJaya;

namespace Recovered_e;

public sealed class Type148_A : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		return "seal";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Rekatkan casing kembali"), Type870_c.Method6859_A("Casing belakang harus menempel rapat lagi, supaya debu dan air tidak masuk. {0} ditarik segaris di sekeliling tepinya, lalu casing ditekan sampai rekat.", Type134_k.Method1176_A(Type870_c.Method6861_a("pm", "Lem"))));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		TraceGame traceGame = P_0 as TraceGame;
		bool flag = traceGame != null;
		if (flag)
		{
			bool flag2 = traceGame.Laying || traceGame.Progress01 > 0f;
			if (!flag2)
			{
				string sealPhase = traceGame.SealPhase;
				bool flag3 = ((sealPhase == "Press" || sealPhase == "Done") ? true : false);
				flag2 = flag3;
			}
			flag = flag2;
		}
		return flag;
	}

	public override HudSlot Virtual_b(MiniGame P_0)
	{
		if (!(P_0 is TraceGame { AtFinger: not false, SealPhase: var sealPhase }) || (!(sealPhase == "Prep") && !(sealPhase == "Trace")) || 1 == 0)
		{
			return HudSlot.Top;
		}
		return HudSlot.Right;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		TraceGame field1465_A = (TraceGame)P_0;
		switch (field1465_A.SealPhase)
		{
		case "Prep":
			return new Type130_X.Type131_A
			{
				field1433_A = Type870_c.Method6855_b("Casing diletakkan dulu"),
				field1434_a = Type870_c.Method6855_b("Casing belakang kembali ke tempatnya, tapi masih longgar. Sebentar lagi garis lemnya ditarik.")
			};
		case "Trace":
		{
			Type130_X.Type131_A type131_A;
			if (field1465_A.Laying)
			{
				type131_A = new Type130_X.Type131_A();
				type131_A.field1433_A = Type870_c.Method6855_b("Jaga kecepatan di PAS");
				type131_A.field1434_a = (field1465_A.AtFinger ? Type870_c.Method6859_A("Ikuti garis putus-putus. Selama lingkaran di sekeliling jarimu {0}, lemnya menempel. Jarum {1} ada di samping HP, setinggi jarimu: jaga di {2}. Terlalu cepat garis lemnya {3}, terlalu lambat lemnya {4}. Bagian yang putus (merah) bisa ditambal: lewati sekali lagi dengan rapi.", Type134_k.Method1177_a(Type870_c.Method6855_b("hijau")), Type134_k.Method1176_A(Type870_c.Method6855_b("kecepatan")), Type134_k.Method1177_a(Type870_c.Method6855_b("PAS")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm lem", "putus")), Type134_k.Method1178_B(Type870_c.Method6855_b("menumpuk"))) : Type870_c.Method6859_A("Ikuti garis putus-putus sambil melirik jarum {0} di kiri: jaga di {1}. Terlalu cepat garis lemnya {2}, terlalu lambat lemnya {3}. Bagian yang putus (merah) bisa ditambal: lewati sekali lagi dengan rapi.", Type134_k.Method1176_A(Type870_c.Method6855_b("kecepatan")), Type134_k.Method1177_a(Type870_c.Method6855_b("PAS")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm lem", "putus")), Type134_k.Method1178_B(Type870_c.Method6855_b("menumpuk"))));
				type131_A.field1437_A = () => Type130_X.Method1154_A(field1465_A.Meter);
				type131_A.field1440_A = true;
				type131_A.field1441_a = true;
				return type131_A;
			}
			bool flag = field1465_A.Progress01 > 0f;
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = (flag ? Type870_c.Method6855_b("Sambung garis lemnya") : Type870_c.Method6855_b("Tarik garis lem"));
			type131_A.field1434_a = Type870_c.Method6859_A("Tempelkan ujung lem tepat di {0}, {1}, lalu ikuti garisnya mengelilingi casing sampai tersambung penuh. Keluar dari garis membuat lemnya putus.", Type134_k.Method1176_A(Type870_c.Method6855_b("garis putus-putus")), Type134_k.Method1176_A(Type870_c.Method6855_b("tekan dan tahan"))) + ((field1465_A.Breaks > 0) ? Type870_c.Method6859_A(" Ada bagian {0} yang putus: lewati lagi untuk menambalnya.", Type134_k.Method1178_B(Type870_c.Method6855_b("merah"))) : "");
			type131_A.field1437_A = delegate
			{
				Vector3? nextGluePoint = field1465_A.NextGluePoint;
				if (!nextGluePoint.HasValue)
				{
					return (Rect2?)null;
				}
				Vector3 valueOrDefault = nextGluePoint.GetValueOrDefault();
				return Type130_X.Method1155_A(field1465_A.Ctx.Method638_B(valueOrDefault), 28f);
			};
			type131_A.field1439_b = Type870_c.Method6855_b("Tahan di sini");
			return type131_A;
		}
		case "Press":
		{
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tekan casingnya");
			type131_A.field1434_a = Type870_c.Method6859_A("Garis lemnya sudah keliling. {0} di tengah casing sampai lingkarannya penuh dan terdengar {1}. Dilepas terlalu cepat, lemnya {2} dan harus ditekan lagi.", Type134_k.Method1176_A(Type870_c.Method6855_b("Tekan dan tahan")), Type134_k.Method1177_a(Type870_c.Method6855_b("KLIK")), Type134_k.Method1178_B(Type870_c.Method6855_b("belum rekat")));
			type131_A.field1437_A = () => (!field1465_A.Pressing) ? new Rect2?(Type130_X.Method1155_A(field1465_A.Ctx.Method638_B(field1465_A.PressPoint), 62f)) : ((Rect2?)null);
			type131_A.field1441_a = true;
			return type131_A;
		}
		default:
			return null;
		}
	}
}
