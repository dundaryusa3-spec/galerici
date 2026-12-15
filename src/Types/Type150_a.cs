using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_E;
using Recovered_a;
using Recovered_b;
using Recovered_f;

namespace Recovered_e;

public sealed class Type150_a : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		return "pry";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Buka casing belakang"), Type870_c.Method6859_A("Lemnya sudah lunak, tapi casing masih dipegang {0} kecil di sekelilingnya. Casing diangkat sedikit dengan {1} (mangkuk karet penghisap), lalu pengaitnya dilepas satu per satu.", Type134_k.Method1176_A(Type870_c.Method6861_a("pm", "pengait")), Type134_k.Method1176_A("suction cup")));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is PryGame pryGame)
		{
			return pryGame.Phase != PryGame.Stage.Stick;
		}
		return false;
	}

	private static int Method1248_A(PryGame P_0)
	{
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < P_0.ClipCount; i++)
		{
			if (!P_0.Method3493_B(i))
			{
				float num2 = P_0.Path.Method5400_A(P_0.MarkerS, P_0.Method3492_a(i));
				float num3 = ((num2 < 0f - P_0.Window) ? (num2 + P_0.Path.Length) : num2);
				if (num3 < num)
				{
					num = num3;
					result = i;
				}
			}
		}
		return result;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		PryGame field1466_A = (PryGame)P_0;
		switch (field1466_A.Phase)
		{
		case PryGame.Stage.Stick:
		{
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tempelkan suction cup");
			type131_A.field1434_a = Type870_c.Method6859_A("{0} lingkaran kuning di bagian bawah casing. Suction cup menempel di sana, supaya casing bisa ditarik.", Type134_k.Method1176_A(Type870_c.Method6855_b("Klik")));
			type131_A.field1437_A = () => Type130_X.Method1155_A(field1466_A.Ctx.Method638_B(field1466_A.StickPoint), 44f);
			type131_A.field1439_b = Type870_c.Method6855_b("Klik");
			return type131_A;
		}
		case PryGame.Stage.Lift:
		{
			Type130_X.Type131_A type131_A;
			if (field1466_A.Ctx.MouseDown)
			{
				type131_A = new Type130_X.Type131_A();
				type131_A.field1433_A = Type870_c.Method6855_b("Tarik sampai PAS");
				type131_A.field1434_a = Type870_c.Method6859_A("Tetap tahan dan tarik pelan {0}. Batang di kiri menunjukkan lebar celah: bawa ke {1} dan tahan 1 detik sampai lingkarannya penuh. Masuk {2} berarti terlalu kuat dan casing bisa {3}: kendorkan.", Type134_k.Method1176_A(Type870_c.Method6855_b("ke atas")), Type134_k.Method1177_a(Type870_c.Method6855_b("PAS")), Type134_k.Method1178_B(Type870_c.Method6855_b("merah")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm", "retak")));
				type131_A.field1437_A = () => Type130_X.Method1154_A(field1466_A.GapGauge);
				type131_A.field1440_A = true;
				type131_A.field1441_a = true;
				return type131_A;
			}
			float field1467_A = field1466_A.Method3489_A((field1466_A.GreenFrom + field1466_A.GreenTo) * 0.5f);
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tarik casingnya");
			type131_A.field1434_a = Type870_c.Method6859_A("Suction cup sudah menempel. {0} di sana, lalu tarik pelan {1} sampai batang di kiri masuk zona {2}.", Type134_k.Method1176_A(Type870_c.Method6855_b("Tekan dan tahan")), Type134_k.Method1176_A(Type870_c.Method6855_b("ke atas")), Type134_k.Method1177_a(Type870_c.Method6855_b("PAS"))) + ((field1466_A.OverPulls > 0) ? Type870_c.Method6859_A(" Tadi terlalu kuat sampai {0}: tarik lebih sedikit.", Type134_k.Method1178_B(Type870_c.Method6861_a("pm tadi", "retak"))) : "");
			type131_A.field1438_a = () => Type130_X.Method1155_A(field1466_A.Ctx.Method638_B(field1466_A.StickPoint), 40f);
			type131_A.field1437_A = () => Type130_X.Method1155_A(field1466_A.Ctx.Method638_B(field1466_A.StickPoint) - new Vector2(0f, field1467_A));
			type131_A.field1439_b = Type870_c.Method6855_b("Tarik ke sini");
			return type131_A;
		}
		case PryGame.Stage.Handover:
		{
			string text2 = Type870_c.Method6855_b(Type1082_a.Method10207_C("spudger")?.Name ?? "Spudger");
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Ganti alat: spudger");
			type131_A.field1434_a = Type870_c.Method6859_A("Celahnya terbuka dan tangan kiri menahannya. Sekarang {0} {1} di roda alat: bilah plastik pipih untuk mencongkel pengait tanpa menggores casing.", Type134_k.Method1176_A(Type870_c.Method6855_b("klik")), Type134_k.Method1176_A(text2));
			type131_A.field1437_A = () => Type130_X.Method1154_A(field1466_A.Ctx.Hud.Tools?.Method1001_A("spudger"));
			type131_A.field1439_b = Type870_c.Method6855_b("Klik");
			return type131_A;
		}
		case PryGame.Stage.Insert:
		case PryGame.Stage.Clips:
		{
			string text = (Type976_p.IsMobile ? Type870_c.Method6859_A("{0} layar", Type134_k.Method1176_A(Type870_c.Method6855_b("Ketuk"))) : Type870_c.Method6859_A("{0} (atau tekan {1})", Type134_k.Method1176_A(Type870_c.Method6855_b("Klik")), Type134_k.Method1176_A(Type870_c.Method6855_b("Spasi"))));
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Lepas pengaitnya");
			type131_A.field1434_a = Type870_c.Method6859_A("Titik terang berjalan sendiri mengelilingi tepi casing. {0} tepat saat titik itu berada di dalam {1}: lingkarannya berubah {2}. Di luar lingkaran, casingnya {3}. Sabar, tunggu sampai pas.", text, Type134_k.Method1176_A(Type870_c.Method6855_b("lingkaran pengait")), Type134_k.Method1177_a(Type870_c.Method6855_b("hijau")), Type134_k.Method1178_B(Type870_c.Method6861_a("pm", "retak")));
			type131_A.field1437_A = delegate
			{
				int num = ((field1466_A.Phase == PryGame.Stage.Clips) ? Method1248_A(field1466_A) : (-1));
				return (num < 0) ? ((Rect2?)null) : new Rect2?(Type130_X.Method1155_A(field1466_A.Ctx.Method638_B(field1466_A.Path.Method5398_a(field1466_A.Method3492_a(num))), 26f));
			};
			type131_A.field1441_a = true;
			return type131_A;
		}
		default:
			return null;
		}
	}
}
