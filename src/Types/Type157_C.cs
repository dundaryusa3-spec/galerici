using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_E;
using Recovered_a;
using Recovered_b;
using Recovered_f;

namespace Recovered_e;

public sealed class Type157_C : Type134_k
{

	public override string Virtual_A(MiniGame P_0)
	{
		return "install";
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return (Type870_c.Method6855_b("Pasang part baru"), Type870_c.Method6859_A("Part pengganti ada di {0}, di kanan layar. Part lama yang rusak diangkat dulu dengan {1} (penjepit kecil), lalu part baru diletakkan di tempatnya dan ditekan sampai terkunci.", Type134_k.Method1176_A(Type870_c.Method6855_b("Laci Part")), Type134_k.Method1176_A(Type870_c.Method6855_b("pinset"))));
	}

	public override bool Virtual_B(MiniGame P_0)
	{
		InstallGame installGame = P_0 as InstallGame;
		bool flag = installGame != null;
		if (flag)
		{
			string stageName = installGame.StageName;
			bool flag2 = ((stageName == "Press" || stageName == "Done") ? true : false);
			flag = flag2 || installGame.Ctx.Hud.Drawer?.Dragging != null;
		}
		return flag;
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		InstallGame field1474_A = (InstallGame)P_0;
		string text = field1474_A.StageName;
		if (text == "Done")
		{
			if (field1474_A.Seated)
			{
				return null;
			}
			text = "Place";
		}
		switch (text)
		{
		case "Remove":
		{
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Angkat part yang lama");
			type131_A.field1434_a = Type870_c.Method6859_A("Part yang {0} adalah yang harus diganti. {1} tepat di atasnya: pinset menjepit dan mengangkatnya keluar.", Type134_k.Method1178_B(Type870_c.Method6855_b("berkedip merah")), Type134_k.Method1176_A(Type870_c.Method6855_b("Klik")));
			type131_A.field1437_A = () => Type130_X.Method1155_A(field1474_A.Ctx.Method638_B(field1474_A.OldWorld));
			type131_A.field1439_b = Type870_c.Method6855_b("Klik");
			return type131_A;
		}
		case "Place":
		{
			string field1476_A = field1474_A.Step.Part;
			Type1091_D type1091_D = Type1082_a.Method10206_b(field1476_A);
			string text2 = ((type1091_D != null) ? Type870_c.Method6855_b(type1091_D.Name) : Type870_c.Method6855_b("part baru"));
			Type116_i field1475_A = field1474_A.Ctx.Hud.Drawer;
			Type130_X.Type131_A type131_A;
			if (field1475_A?.Dragging == field1476_A)
			{
				type131_A = new Type130_X.Type131_A();
				type131_A.field1433_A = Type870_c.Method6855_b("Letakkan di tempatnya");
				type131_A.field1434_a = Type870_c.Method6859_A("Bawa part ke {0}, lalu lepaskan di sana. Makin pas letaknya, makin bagus hasilnya. Terlalu jauh, part {1}.", Type134_k.Method1176_A(Type870_c.Method6855_b("bayangan yang berkedip")), Type134_k.Method1178_B(Type870_c.Method6855_b("kembali ke laci"))) + (Type976_p.IsMobile ? Type870_c.Method6855_b(" Part melayang sedikit di atas jarimu supaya tetap terlihat.") : "");
				type131_A.field1437_A = () => Type130_X.Method1155_A(field1474_A.Ctx.Method638_B(field1474_A.SlotWorld), 36f);
				type131_A.field1439_b = Type870_c.Method6855_b("Lepas di sini");
				return type131_A;
			}
			if ((Type841_x.State?.Method6802_A(field1476_A) ?? 0) <= 0)
			{
				type131_A = new Type130_X.Type131_A();
				type131_A.field1433_A = Type870_c.Method6855_b("Part-nya habis");
				type131_A.field1434_a = Type870_c.Method6859_A("Stok {0} kosong. Di kartunya di {1} ada tombol {2}: {3} untuk memesannya lewat kurir kilat, lalu seret part-nya ke barang.", Type134_k.Method1176_A(text2), Type134_k.Method1176_A(Type870_c.Method6855_b("Laci Part")), Type134_k.Method1176_A(Type870_c.Method6855_b("Beli")), Type134_k.Method1176_A(Type870_c.Method6855_b("klik")));
				type131_A.field1437_A = () => Type130_X.Method1154_A(field1475_A?.Method1051_c(field1476_A));
				type131_A.field1439_b = Type870_c.Method6855_b("Klik");
				type131_A.field1440_A = true;
				return type131_A;
			}
			type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Ambil part baru dari laci");
			type131_A.field1434_a = Type870_c.Method6859_A("Di {0} kartu {1} berkedip. {2} kartunya, {3} ke bayangan yang berkedip di barang, lalu lepaskan di sana.", Type134_k.Method1176_A(Type870_c.Method6855_b("Laci Part")), Type134_k.Method1176_A(text2), Type134_k.Method1176_A(Type870_c.Method6855_b("Tekan dan tahan")), Type134_k.Method1176_A(Type870_c.Method6855_b("seret")));
			type131_A.field1438_a = () => Type130_X.Method1154_A(field1475_A?.Method1051_c(field1476_A));
			type131_A.field1437_A = () => Type130_X.Method1155_A(field1474_A.Ctx.Method638_B(field1474_A.SlotWorld), 36f);
			type131_A.field1439_b = Type870_c.Method6855_b("Seret ke sini");
			return type131_A;
		}
		case "Press":
		{
			Type130_X.Type131_A type131_A = new Type130_X.Type131_A();
			type131_A.field1433_A = Type870_c.Method6855_b("Tekan sampai terkunci");
			type131_A.field1434_a = Type870_c.Method6859_A("Part-nya masih longgar. {0} di atasnya sampai lingkarannya penuh dan terdengar {1}. Jangan digeser dan jangan dilepas sebelum penuh, nanti {2}.", Type134_k.Method1176_A(Type870_c.Method6855_b("Tekan dan tahan")), Type134_k.Method1177_a(Type870_c.Method6855_b("KLIK")), Type134_k.Method1178_B(Type870_c.Method6855_b("harus diulang")));
			type131_A.field1437_A = () => (!field1474_A.Holding) ? new Rect2?(Type130_X.Method1155_A(field1474_A.Ctx.Method638_B(field1474_A.SlotWorld), 40f)) : ((Rect2?)null);
			type131_A.field1439_b = Type870_c.Method6855_b("Tahan di sini");
			return type131_A;
		}
		default:
			return null;
		}
	}
}
