using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_E;
using Recovered_F;
using Recovered_a;

namespace Recovered_e;

public sealed class Type155_b : Type134_k
{
	[CompilerGenerated]
	private sealed class Type156_A
	{
		public CleanGame field1470_A;

		public int field1471_A;

		public Vector3 field1472_A;

		public Vector3 field1473_a;

		internal bool Method1275_A(int P_0)
		{
			return !field1470_A.Method2213_a(P_0);
		}

		internal Rect2? Method1276_A()
		{
			return Type130_X.Method1154_A(field1470_A.Meter);
		}

		internal Rect2? Method1277_a()
		{
			return Type130_X.Method1155_A(field1470_A.Ctx.Method638_B(field1470_A.Method2212_A(field1471_A)), 30f);
		}

		internal Rect2? Method1278_B()
		{
			List<Vector3> list = field1470_A.Method2222_b();
			if (list == null || list.Count <= 0)
			{
				return null;
			}
			return Type130_X.Method1155_A(field1470_A.Ctx.Method638_B(list[0]), 28f);
		}

		internal Vector3 Method1279_A(float P_0, float P_1)
		{
			return new Vector3(Mathf.Lerp(field1472_A.X, field1473_a.X, P_0), field1472_A.Y, Mathf.Lerp(field1472_A.Z, field1473_a.Z, P_1));
		}

		internal Rect2? Method1280_b()
		{
			return Type130_X.Method1155_A(field1470_A.Ctx.Method638_B(Method1279_A(0.22f, 0.62f)), 30f);
		}

		internal Rect2? Method1281_C()
		{
			return Type130_X.Method1155_A(field1470_A.Ctx.Method638_B(Method1279_A(0.78f, 0.62f)), 30f);
		}
	}

	public override string Virtual_A(MiniGame P_0)
	{
		return "clean";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Bersihkan papan"), Type870_c.Method6859_A("Debu dan {0} (karat kehijauan) di papan rangkaian membuat arus listrik tersendat, dan barangnya jadi bermasalah. Papan disapu dengan kuas sampai bersih.", Type134_k.Method1176_A(Type870_c.Method6855_b("korosi"))));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		if (P_0 is CleanGame cleanGame)
		{
			if (!(cleanGame.Cleanliness > 0.01f))
			{
				return cleanGame.Warnings > 0;
			}
			return true;
		}
		return false;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		Type156_A CS_0024_003C_003E8__locals27 = new Type156_A();
		CS_0024_003C_003E8__locals27.field1470_A = (CleanGame)P_0;
		if (CS_0024_003C_003E8__locals27.field1470_A.Done)
		{
			return null;
		}
		CS_0024_003C_003E8__locals27.field1471_A = ((CS_0024_003C_003E8__locals27.field1470_A.Cleanliness >= 0.6f) ? Enumerable.Range(0, CS_0024_003C_003E8__locals27.field1470_A.StainCount).FirstOrDefault((int num) => !CS_0024_003C_003E8__locals27.field1470_A.Method2213_a(num), -1) : (-1));
		Type130_X.Type131_A type131_A;
		if (CS_0024_003C_003E8__locals27.field1471_A < 0 && CS_0024_003C_003E8__locals27.field1470_A.Ctx.MouseDown && CS_0024_003C_003E8__locals27.field1470_A.Ctx.ToolOk)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Sapu sampai KINCLONG");
			type131_A.field1434_a = Type870_c.Method6859_A("Kuas hanya membersihkan saat {0}. ", Type134_k.Method1176_A(Type870_c.Method6855_b("digerakkan"))) + ((CS_0024_003C_003E8__locals27.field1470_A.Meter != null) ? Type870_c.Method6859_A("Batang {0} ke {1} terisi sampai benderanya: di situ selesai. ", Type134_k.Method1176_A(Type870_c.Method6855_b("KOTOR")), Type134_k.Method1176_A(Type870_c.Method6855_b("KINCLONG"))) : Type870_c.Method6859_A("Angka {0} di bawah naik: selesai di 95%. ", Type134_k.Method1176_A(Type870_c.Method6855_b("Kebersihan")))) + Type870_c.Method6859_A("Di part bertanda {0} sapukan pelan, garis kecilnya harus tetap di {1}. Terlalu cepat itu {2}: nilai berkurang.", Type134_k.Method1176_A(Type870_c.Method6855_b("RAPUH")), Type134_k.Method1177_a(Type870_c.Method6855_b("hijau")), Type134_k.Method1178_B(Type870_c.Method6855_b("kasar")));
			type131_A.field1437_A = () => Type130_X.Method1154_A(CS_0024_003C_003E8__locals27.field1470_A.Meter);
			type131_A.field1440_A = true;
			type131_A.field1441_a = true;
			return type131_A;
		}
		if (CS_0024_003C_003E8__locals27.field1471_A >= 0)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Gosok noda korosi");
			type131_A.field1434_a = Type870_c.Method6859_A("Bercak {0} itu korosi. Debu cukup disapu sekali, tapi noda ini harus {1} tepat di atasnya, sampai semua titik kecil di atasnya menyala {2}.", Type134_k.Method1176_A(Type870_c.Method6855_b("kehijauan")), Type134_k.Method1176_A(Type870_c.Method6855_b("digosok bolak-balik")), Type134_k.Method1177_a(Type870_c.Method6855_b("hijau")));
			type131_A.field1437_A = () => Type130_X.Method1155_A(CS_0024_003C_003E8__locals27.field1470_A.Ctx.Method638_B(CS_0024_003C_003E8__locals27.field1470_A.Method2212_A(CS_0024_003C_003E8__locals27.field1471_A)), 30f);
			type131_A.field1439_b = Type870_c.Method6855_b("Gosok di sini");
			return type131_A;
		}
		if (CS_0024_003C_003E8__locals27.field1470_A.Cleanliness >= 0.8f)
		{
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tinggal sedikit");
			type131_A.field1434_a = Type870_c.Method6859_A("Sisa kotoran sekarang {0}. Sapu tiap lingkaran sampai habis: setelah itu papannya bersih.", Type134_k.Method1176_A(Type870_c.Method6855_b("dilingkari kuning")));
			type131_A.field1437_A = delegate
			{
				List<Vector3> list = CS_0024_003C_003E8__locals27.field1470_A.Method2222_b();
				return (list == null || list.Count <= 0) ? ((Rect2?)null) : new Rect2?(Type130_X.Method1155_A(CS_0024_003C_003E8__locals27.field1470_A.Ctx.Method638_B(list[0]), 28f));
			};
			type131_A.field1439_b = Type870_c.Method6855_b("Sapu di sini");
			return type131_A;
		}
		CS_0024_003C_003E8__locals27.field1472_A = CS_0024_003C_003E8__locals27.field1470_A.BoardMin;
		CS_0024_003C_003E8__locals27.field1473_a = CS_0024_003C_003E8__locals27.field1470_A.BoardMax;
		type131_A = new Type130_X.Type131_A();
		type131_A.field1433_A = ((CS_0024_003C_003E8__locals27.field1470_A.Cleanliness > 0.01f) ? Type870_c.Method6855_b("Sapu bagian yang masih kotor") : Type870_c.Method6855_b("Sapu debunya"));
		type131_A.field1434_a = Type870_c.Method6859_A("{0} di atas papan, lalu {1} kuas ke kiri dan kanan seperti mengecat, sampai seluruh permukaannya bersih. Kuas yang diam tidak membersihkan apa-apa.", Type134_k.Method1176_A(Type870_c.Method6855_b("Tekan dan tahan")), Type134_k.Method1176_A(Type870_c.Method6855_b("sapukan")));
		type131_A.field1438_a = () => Type130_X.Method1155_A(CS_0024_003C_003E8__locals27.field1470_A.Ctx.Method638_B(CS_0024_003C_003E8__locals27.Method1279_A(0.22f, 0.62f)), 30f);
		type131_A.field1437_A = () => Type130_X.Method1155_A(CS_0024_003C_003E8__locals27.field1470_A.Ctx.Method638_B(CS_0024_003C_003E8__locals27.Method1279_A(0.78f, 0.62f)), 30f);
		type131_A.field1439_b = Type870_c.Method6855_b("Sapukan ke sini");
		return type131_A;
	}
}
