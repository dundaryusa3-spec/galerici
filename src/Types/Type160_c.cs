using Recovered_A;
using Recovered_B;
using Recovered_E;
using Recovered_a;
using ServisJaya;

namespace Recovered_e;

public sealed class Type160_c : Type134_k
{
	public override string WhyButton => Type870_c.Method6855_b("Mengerti");

	private static string Method1296_C(MiniGame P_0)
	{
		return P_0.Step.Kind switch
		{
			StepKind.PcCable => "Cable", 
			StepKind.PcTest => "Test", 
			_ => P_0.Step.Target ?? "", 
		};
	}

	public override string Virtual_A(MiniGame P_0)
	{
		return Method1296_C(P_0) switch
		{
			"Board" => "pc_board", 
			"Cpu" => "pc_cpu", 
			"Cooler" => "pc_cooler", 
			"Ram" => "pc_ram", 
			"Storage" => "pc_storage", 
			"Gpu" => "pc_gpu", 
			"Cable" => "pc_cable", 
			"Test" => "pc_test", 
			_ => null, 
		};
	}

	public override (string, string) Virtual_a(MiniGame P_0)
	{
		return Method1296_C(P_0) switch
		{
			"Board" => (Type870_c.Method6855_b("Motherboard"), Type870_c.Method6859_A("{0} adalah papan induk: semua komponen lain menancap di sini. Ia disekrup ke casing di atas dudukan kecil supaya bagian bawahnya tidak menyentuh logam casing. Tips: kencangkan {1}, papan ini mudah retak kalau dipaksa.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Motherboard")), Type134_k.Method1176_A(Type870_c.Method6855_b("secukupnya")))), 
			"Cpu" => (Type870_c.Method6855_b("CPU (prosesor)"), Type870_c.Method6859_A("{0} adalah otak komputer. Kaki-kakinya sangat halus, jadi CPU {1}: buka tuas soket, letakkan sesuai tanda {2} di sudutnya, lalu tuasnya yang mengunci.", Type134_k.Method1176_A("CPU"), Type134_k.Method1178_B(Type870_c.Method6855_b("tidak pernah ditekan")), Type134_k.Method1176_A(Type870_c.Method6855_b("segitiga emas")))), 
			"Cooler" => (Type870_c.Method6855_b("Pasta termal dan pendingin"), Type870_c.Method6859_A("CPU cepat panas saat bekerja. {0} mengisi celah halus antara CPU dan pendingin supaya panasnya tersalur: sedikit saja sudah cukup. Sekrup pendingin dikencangkan {1} agar tekanannya rata.", Type134_k.Method1176_A(Type870_c.Method6855_b("Pasta termal")), Type134_k.Method1176_A(Type870_c.Method6855_b("menyilang")))), 
			"Ram" => (Type870_c.Method6855_b("RAM"), Type870_c.Method6859_A("{0} adalah meja kerja komputer: makin besar, makin banyak yang bisa dibuka sekaligus. Kepingnya hanya masuk satu arah (lihat coakannya) dan ditekan sampai pengaitnya berbunyi {1}. Dua keping dipasang {2}, bukan bersebelahan.", Type134_k.Method1176_A(Type870_c.Method6855_b("RAM")), Type134_k.Method1176_A(Type870_c.Method6861_a("bunyi", "klik")), Type134_k.Method1176_A(Type870_c.Method6855_b("berselang satu slot")))), 
			"Storage" => (Type870_c.Method6855_b("Penyimpanan"), Type870_c.Method6859_A("{0} atau harddisk menyimpan Windows, game, dan semua berkas. SSD jenis {1} berupa keping kecil yang menancap langsung ke motherboard; SSD SATA dan harddisk duduk di rak casing dan dihubungkan dengan kabel.", Type134_k.Method1176_A("SSD"), Type134_k.Method1176_A("M.2"))), 
			"Gpu" => (Type870_c.Method6855_b("Kartu grafis"), Type870_c.Method6859_A("{0} menggambar tampilan game. Ia masuk ke slot panjang di bawah CPU dan ditekan sampai pengaitnya {1}. Kartu yang besar meminta kabel daya sendiri dari PSU: itu dipasang di langkah kabel.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "Kartu grafis")), Type134_k.Method1176_A(Type870_c.Method6861_a("bunyi", "klik")))), 
			"Cable" => (Type870_c.Method6855_b("PSU dan kabel"), Type870_c.Method6859_A("{0} (power supply) mengubah listrik rumah menjadi daya untuk semua komponen. Tiap konektor bentuknya lain dan hanya masuk ke port yang cocok: yang paling lebar untuk motherboard, yang kecil di dekat CPU untuk CPU. Tips: {1}; kalau tidak masuk, itu bukan port-nya.", Type134_k.Method1176_A("PSU"), Type134_k.Method1178_B(Type870_c.Method6855_b("jangan dipaksa")))), 
			_ => (Type870_c.Method6855_b("Tes nyala"), Type870_c.Method6859_A("Sebelum casing ditutup, komputernya dinyalakan dulu. Layar tes menunjukkan apakah rakitan ini {0} untuk kebutuhan pelanggan. Angka itu ditentukan oleh komponen yang kamu pilih di Toko Komponen, bukan oleh rapinya rakitan.", Type134_k.Method1176_A(Type870_c.Method6861_a("primer", "sanggup")))), 
		};
	}

	public override Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1)
	{
		return null;
	}
}
