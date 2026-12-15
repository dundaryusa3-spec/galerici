using System;
using System.Collections.Generic;
using System.ComponentModel;
using Container = Godot.Container;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_R;
using Recovered_a;
using Recovered_c;
using Recovered_l;
using Recovered_r;
using ServisJaya;

namespace Recovered_M;

[ScriptPath("res://src/UI/Shop/ShopTour.cs")]
public class ShopTour : Control, Type294_X
{
	public class Type2040_A : MethodName
	{
		public static readonly StringName field17223_A = "Install";

		public static readonly StringName field17224_a = "_Ready";

		public static readonly StringName field17225_B = "_ExitTree";

		public static readonly StringName field17226_b = "OnScreen";

		public static readonly StringName field17227_C = "Y";

		public static readonly StringName field17228_c = "_Process";

		public static readonly StringName field17229_D = "TopModal";

		public static readonly StringName field17230_d = "Outro";

		public static readonly StringName field17231_E = "Finish";

		public static readonly StringName field17232_e = "Strip";

		public static readonly StringName field17233_F = "DropStrip";

		public static readonly StringName field17234_f = "Clear";
	}

	public class Type2041_a : PropertyName
	{
		public static readonly StringName field17235_A = "StepId";

		public static readonly StringName field17236_a = "TextNow";

		public static readonly StringName field17237_B = "NextButton";

		public static readonly StringName field17238_b = "CardGone";

		public static readonly StringName field17239_C = "Live";

		public static readonly StringName field17240_c = "Label";

		public static readonly StringName field17241_D = "Framed";

		public static readonly StringName field17242_d = "CardBottom";

		public static readonly StringName field17243_E = "ModalSettled";

		public static readonly StringName field17244_e = "_card";

		public static readonly StringName field17245_F = "_cardSig";

		public static readonly StringName field17246_f = "_strip";

		public static readonly StringName field17247_G = "_stripIn";

		public static readonly StringName field17248_g = "_pointer";

		public static readonly StringName field17249_H = "_page";

		public static readonly StringName field17250_h = "_live";

		public static readonly StringName field17251_I = "_delivered";

		public static readonly StringName field17252_i = "_framed";

		public static readonly StringName field17253_J = "_cardLow";

		public static readonly StringName field17254_j = "_modal";

		public static readonly StringName field17255_K = "_modalSince";

		public static readonly StringName field17256_k = "_shopTime";
	}

	public class Type2042_B : SignalName
	{
	}

	[CompilerGenerated]
	private static ShopTour field17203_A;

	public const int field17204_A = 8;

	private Type289_w field17205_A;

	private string field17206_A;

	private Type1689_d field17207_A;

	private Type1422_Q field17208_A;

	private Type295_x field17209_A;

	private int field17210_a;

	private bool field17211_A;

	private bool field17212_a;

	private bool field17213_B;

	private bool field17214_b;

	private Func<Rect2?> field17215_A;

	private Vector2? field17216_A;

	private Type1422_Q field17217_a;

	private ulong field17218_A;

	private double field17219_A;

	[CompilerGenerated]
	private string field17220_a = "";

	[CompilerGenerated]
	private string field17221_B = "";

	[CompilerGenerated]
	private string field17222_b;

	public static ShopTour Instance
	{
		[CompilerGenerated]
		get
		{
			return field17203_A;
		}
		[CompilerGenerated]
		private set
		{
			field17203_A = value;
		}
	}

	public string StepId
	{
		[CompilerGenerated]
		get
		{
			return field17220_a;
		}
		[CompilerGenerated]
		private set
		{
			field17220_a = value;
		}
	}

	public string TextNow
	{
		[CompilerGenerated]
		get
		{
			return field17221_B;
		}
		[CompilerGenerated]
		private set
		{
			field17221_B = value;
		}
	}

	public Button NextButton
	{
		get
		{
			if (!CardGone)
			{
				return field17205_A.NextButton;
			}
			return null;
		}
	}

	public Rect2? TargetNow
	{
		get
		{
			if (!field17211_A)
			{
				return null;
			}
			return field17215_A?.Invoke();
		}
	}

	private bool CardGone
	{
		get
		{
			if (field17205_A != null && GodotObject.IsInstanceValid(field17205_A))
			{
				return field17205_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public bool Live
	{
		get
		{
			if (field17211_A)
			{
				return base.Visible;
			}
			return false;
		}
	}

	public Rect2? Target => field17215_A?.Invoke();

	public Rect2? DragFrom => null;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field17222_b;
		}
		[CompilerGenerated]
		private set
		{
			field17222_b = value;
		}
	}

	public Vector2? Side => field17216_A;

	public bool Framed => field17213_B;

	public float CardBottom
	{
		get
		{
			if (CardGone || field17214_b || !field17205_A.Visible)
			{
				return 0f;
			}
			return field17205_A.Position.Y + field17205_A.Size.Y;
		}
	}

	private static string Click
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return Type870_c.Method6855_b("Klik");
			}
			return Type870_c.Method6855_b("Ketuk");
		}
	}

	private bool ModalSettled => Time.GetTicksMsec() - field17218_A >= 320;

	[Type842_Y(55)]
	private static void Method17787_A(GameRoot P_0)
	{
		if (P_0?.TopLayer != null)
		{
			P_0.TopLayer.AddChild(new ShopTour
			{
				Name = "ShopTour"
			}, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public override void _Ready()
	{
		Instance = this;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Theme = Type1419_p.Theme;
		field17209_A = new Type295_x(this)
		{
			Name = "TourPointer"
		};
		AddChild(field17209_A, forceReadableName: false, InternalMode.Disabled);
		Type814_X.A(Method17790_A);
		Type814_X.A(Method17791_A);
		if (Type841_x.Root != null)
		{
			Type841_x.Root.A(Method17792_A);
		}
	}

	public override void _ExitTree()
	{
		Type814_X.a(Method17790_A);
		Type814_X.a(Method17791_A);
		if (Type841_x.Root != null)
		{
			Type841_x.Root.a(Method17792_A);
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void Method17790_A(Type863_A P_0, Type1284_m P_1)
	{
		field17212_a = true;
	}

	private void Method17791_A(Type866_B P_0)
	{
		Type775_U.Method5953_A();
		Method17806_b();
	}

	private void Method17792_A(GameRoot.Screen P_0)
	{
		field17219_A = 0.0;
		if ((uint)P_0 <= 1u)
		{
			field17210_a = 0;
			field17212_a = false;
			Method17806_b();
		}
	}

	private static string Method17793_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static (string title, string body, string button) Method17795_A(int P_0)
	{
		return P_0 switch
		{
			0 => (title: Type870_c.Method6855_b("Selamat datang di tokomu"), body: Type870_c.Method6859_A("Aku temani sampai servisan pertamamu selesai dan dibayar. Selama panduan ini berjalan {0} dan waktu belum berjalan, jadi tidak perlu buru-buru.", Method17793_A(Type870_c.Method6855_b("pelanggan lain belum datang"))), button: Type870_c.Method6855_b("Mulai")), 
			1 => (title: Type870_c.Method6855_b("Uang, bintang, dan level"), body: Type870_c.Method6859_A("{0} bertambah tiap servisan dibayar, dan berkurang untuk membeli suku cadang serta sewa dan listrik tiap sore. {1} adalah nama baik toko: kerja rapi menaikkannya dan pelanggan makin ramai, pelanggan kecewa menurunkannya.", Method17793_A(Type870_c.Method6861_a("tur", "Uang")), Method17793_A(Type870_c.Method6861_a("tur", "Bintang"))), button: Type870_c.Method6855_b("Lanjut")), 
			2 => (title: Type870_c.Method6855_b("Jam dan hari"), body: Type870_c.Method6859_A("Toko buka {0}. Sorenya muncul laporan harian: pemasukan dikurangi biaya hari itu. Tombol di bawah jam mempercepat atau menjeda waktu.", Method17793_A(Type870_c.Method6855_b("08:00 sampai 17:00"))), button: Type870_c.Method6855_b("Lanjut")), 
			3 => (title: Type870_c.Method6855_b("Konter"), body: Type870_c.Method6859_A("Di sini kamu {0} barang rusak dan {1} barang yang sudah jadi. Tanda {2} berarti ada yang menunggu: kalau dibiarkan terlalu lama ia pergi dan bintangmu turun.", Method17793_A(Type870_c.Method6861_a("tur", "menerima")), Method17793_A(Type870_c.Method6861_a("tur", "menyerahkan")), Method17793_A("!")), button: Type870_c.Method6855_b("Lanjut")), 
			4 => (title: Type870_c.Method6855_b("Meja Kerja"), body: Type870_c.Method6859_A("Tempat {0} barang. Angka di tombolnya adalah servisan yang menunggu dikerjakan. Tiap perbaikan terdiri dari beberapa langkah kecil, dan tiap langkah baru dijelaskan dulu.", Method17793_A(Type870_c.Method6861_a("tur", "memperbaiki"))), button: Type870_c.Method6855_b("Lanjut")), 
			5 => (title: "Lapak POS", body: Type870_c.Method6859_A("Tempat membeli {0} (part). Servisan tidak bisa dikerjakan kalau part-nya habis: tanda {1} di tombol ini berarti ada part yang kurang. Untuk awal, lacimu sudah diisi.", Method17793_A(Type870_c.Method6861_a("tur", "suku cadang")), Method17793_A("!")), button: Type870_c.Method6855_b("Lanjut")), 
			6 => (title: Type870_c.Method6855_b("Upgrade"), body: Type870_c.Method6855_b("Alat yang lebih bagus, perabot, dan karyawan dibeli di sini. Belum perlu sekarang: kumpulkan uang dari servisan dulu."), button: Type870_c.Method6855_b("Lanjut")), 
			_ => (title: Type870_c.Method6855_b("Buka toko"), body: Type870_c.Method6859_A("Sekarang buka tokonya: {0} papan {1}. Waktu mulai berjalan dan pelanggan pertamamu datang.", Click.ToLowerInvariant(), Method17793_A(Type870_c.Method6855_b("TUTUP"))), button: null), 
		};
	}

	public override void _Process(double P_0)
	{
		field17211_A = false;
		GameRoot root = Type841_x.Root;
		if (root == null || !Type841_x.InGame || !Type775_U.TourRunning)
		{
			Method17806_b();
			if (!CardGone)
			{
				field17205_A.QueueFree();
				field17205_A = null;
				field17206_A = null;
			}
			return;
		}
		if (!Type775_U.Enabled || Type841_x.State.Day > 1)
		{
			Type775_U.Method5953_A();
			Method17806_b();
			return;
		}
		Type1218_G sim = Type841_x.Sim;
		ShopHud current = ShopHud.Current;
		if (root.Transitioning || root.Current != GameRoot.Screen.Shop || !sim.DayActive || current == null || !current.IsVisibleInTree())
		{
			field17219_A = 0.0;
			Method17806_b();
			return;
		}
		field17219_A += P_0;
		if (field17219_A < 1.1 || Type1757_G.Showing)
		{
			Method17806_b();
			return;
		}
		Type1422_Q type1422_Q = Method17797_A();
		if (type1422_Q != field17217_a)
		{
			field17217_a = type1422_Q;
			field17218_A = Time.GetTicksMsec();
		}
		Method17799_A(sim, current, type1422_Q);
	}

	private static Type1422_Q Method17797_A()
	{
		Control control = Type841_x.Root?.ModalLayer;
		if (control == null || !Type1422_Q.AnyOpen)
		{
			return null;
		}
		for (int num = control.GetChildCount() - 1; num >= 0; num--)
		{
			if (control.GetChild(num) is Type1422_Q { Leaving: false } type1422_Q && !type1422_Q.IsQueuedForDeletion())
			{
				return type1422_Q;
			}
		}
		return null;
	}

	private void Method17799_A(Type1218_G P_0, ShopHud P_1, Type1422_Q P_2)
	{
		Type867_b state = Type841_x.State;
		Type863_A field17260_A = state.Tickets.OrderBy((Type863_A type863_A) => type863_A.No).FirstOrDefault();
		Type1279_k type1279_k = P_0.Visits.FirstOrDefault(delegate(Type1279_k type1279_k3)
		{
			if (type1279_k3.Purpose == VisitPurpose.DropOff)
			{
				Type863_A ticket = type1279_k3.Ticket;
				if (ticket != null)
				{
					return ticket.State == TicketState.Offered;
				}
				return false;
			}
			return false;
		});
		string text = ((field17260_A == null) ? type1279_k?.Name : (Type2049_R.Method17843_A(field17260_A)?.Name ?? field17260_A.Customer?.Name)) ?? Type870_c.Method6855_b("Pelanggan");
		JobBoardPanel field17264_A;
		bool flag;
		if (P_2 != null)
		{
			ReceptionDialog field17263_A = P_2 as ReceptionDialog;
			if (field17263_A == null)
			{
				field17264_A = P_2 as JobBoardPanel;
				if (field17264_A != null)
				{
					if (field17260_A != null)
					{
						TicketState state2 = field17260_A.State;
						if ((uint)(state2 - 1) <= 1u)
						{
							flag = true;
							goto IL_0221;
						}
					}
					flag = false;
					goto IL_0221;
				}
				HandoverDialog field17265_A = P_2 as HandoverDialog;
				if (field17265_A != null && field17260_A != null)
				{
					if (!field17265_A.ResultShown)
					{
						bool flag2 = field17260_A.State == TicketState.Failed;
						Method17804_A(P_2, "handover", flag2 ? Type870_c.Method6859_A("Perbaikannya gagal, jadi {0} tidak membayar. Tidak apa-apa, ini bagian dari belajar. {1} tombol {2}.", text, Click, Method17793_A(Type870_c.Method6855_b("Minta Maaf"))) : Type870_c.Method6859_A("Ini rekap servisnya. {0} kerjamu di meja kerja menentukan bintang yang ia beri. {1} {2}.", Method17793_A(Type870_c.Method6861_a("tur", "Kualitas")), Click, Method17793_A(Type870_c.Method6861_a("tur", "Serahkan"))));
						Method17802_A(() => Type1688_B.Method15547_A(field17265_A.GoButton), Click, true);
					}
					else
					{
						Method17804_A(P_2, "result", Type870_c.Method6859_A("Uangnya masuk ke kas, dan bintang dari {0} dihitung ke nama baik toko. {1} {2}.", text, Click, Method17793_A(Type870_c.Method6855_b("Selesai"))));
						Method17802_A(delegate
						{
							Control doneButton = field17265_A.DoneButton;
							return (doneButton == null || !GodotObject.IsInstanceValid(doneButton) || !(doneButton.Modulate.A > 0.9f)) ? ((Rect2?)null) : Type1688_B.Method15547_A(doneButton);
						}, Click, true);
					}
					return;
				}
			}
			else if (field17260_A == null && type1279_k != null)
			{
				if (field17263_A.Decided)
				{
					Method17806_b();
					return;
				}
				Method17804_A(P_2, "price", Type870_c.Method6859_A("{0} menjelaskan keluhannya di atas. Kamu yang menentukan ongkosnya: {1} pasti diterima tapi untungnya tipis, {2} untungnya besar tapi bisa ditolak. Untuk yang pertama, {3} {4}.", Method17793_A(text), Method17793_A(Type870_c.Method6855_b("Murah")), Method17793_A(Type870_c.Method6855_b("Mahal")), Click.ToLowerInvariant(), Method17793_A(Type870_c.Method6855_b("Wajar"))));
				Method17802_A(() => Type1688_B.Method15547_A(field17263_A.Method17355_A(PriceTier.Wajar)), Click, true);
				return;
			}
			goto IL_041e;
		}
		Method17805_B();
		if (P_0.Preparing && field17260_A == null && type1279_k == null)
		{
			int field17267_A = Mathf.Clamp(field17210_a, 0, 7);
			(string title, string body, string button) tuple = Method17795_A(field17267_A);
			string item = tuple.title;
			string item2 = tuple.body;
			string item3 = tuple.button;
			Control field17268_A = field17267_A switch
			{
				1 => P_1.WalletPanel, 
				2 => P_1.ClockPanel, 
				3 => P_1.CounterNavButton, 
				4 => P_1.BenchNavButton, 
				5 => P_1.PosNavButton, 
				6 => P_1.UpgradeNavButton, 
				7 => P_1.SignControl, 
				_ => null, 
			};
			Method17803_A("page" + field17267_A, field17267_A + 1, item, item2, item3, delegate
			{
				field17210_a = field17267_A + 1;
			}, field17268_A);
			if (field17268_A != null)
			{
				Func<Rect2?> func = () => Type1688_B.Method15547_A(field17268_A);
				string text2 = ((field17267_A == 7) ? Click : null);
				int num = field17267_A;
				flag = (uint)(num - 1) <= 1u;
				Method17802_A(func, text2, flag, (field17267_A == 7) ? new Vector2?(Vector2.Right) : ((Vector2?)null));
			}
			return;
		}
		if (field17260_A == null)
		{
			if (type1279_k == null && state.Method6804_B("first_customer"))
			{
				Method17800_A(false);
			}
			else if (type1279_k != null && type1279_k.Phase == VisitPhase.AtCounter)
			{
				Method17803_A("counter", 9, Type870_c.Method6855_b("Layani di konter"), Type870_c.Method6859_A("{0} sudah menunggu di konter membawa barangnya. {1} tombol {2}.", Method17793_A(text), Click, Method17793_A(Type870_c.Method6855_b("Konter"))), null, null, P_1.CounterNavButton);
				Method17802_A(() => Type1688_B.Method15547_A(P_1.CounterNavButton), Click);
			}
			else
			{
				Method17803_A("walkin", 9, Type870_c.Method6855_b("Pelanggan pertama"), Type870_c.Method6855_b("Toko sudah buka. Lihat, pelanggan pertamamu sedang berjalan ke konter."), null, null, null);
			}
			return;
		}
		switch (field17260_A.State)
		{
		case TicketState.Queued:
		case TicketState.InRepair:
			Method17803_A("tobench", 10, Type870_c.Method6855_b("Nota servis dibuat"), Type870_c.Method6859_A("Radionya masuk rak antrian dan notanya muncul di kiri layar. {0} {1}, jadi langsung kerjakan: {2} {3}.", text, Method17793_A(Type870_c.Method6855_b("menunggu di kursi")), Click.ToLowerInvariant(), Method17793_A(Type870_c.Method6855_b("Meja Kerja"))), null, null, P_1.BenchNavButton);
			Method17802_A(() => Type1688_B.Method15547_A(P_1.BenchNavButton), Click);
			break;
		case TicketState.Repaired:
		case TicketState.Failed:
		{
			Type1279_k type1279_k2 = Type2049_R.Method17843_A(field17260_A);
			if (type1279_k2 == null)
			{
				Method17800_A(field17212_a);
			}
			else if (type1279_k2 != null && type1279_k2.Phase == VisitPhase.AtCounter && type1279_k2.Purpose == VisitPurpose.Pickup)
			{
				Method17803_A("pickup", 11, Type870_c.Method6855_b("Serah terima"), Type870_c.Method6859_A("{0} sudah di konter untuk mengambil radionya. {1} tombol {2}.", Method17793_A(text), Click, Method17793_A(Type870_c.Method6855_b("Konter"))), null, null, P_1.CounterNavButton);
				Method17802_A(() => Type1688_B.Method15547_A(P_1.CounterNavButton), Click);
			}
			else if (field17260_A.State == TicketState.Failed)
			{
				Method17803_A("pickup_wait", 11, Type870_c.Method6855_b("Servis belum berhasil"), Type870_c.Method6859_A("{0} berjalan ke konter untuk mengambil radionya.", text), null, null, null);
			}
			else
			{
				Method17803_A("pickup_wait", 11, Type870_c.Method6855_b("Servis selesai!"), Type870_c.Method6859_A("{0} berjalan ke konter untuk mengambil radionya dan membayar.", text), null, null, null);
			}
			break;
		}
		default:
			Method17800_A(true);
			break;
		}
		return;
		IL_041e:
		Method17806_b();
		return;
		IL_0221:
		if (flag)
		{
			Method17804_A(P_2, "board", Type976_p.IsMobile ? Type870_c.Method6859_A("Ini {0}: semua servisan yang menunggu dikerjakan. {1} {2} radio ini untuk membawanya ke meja kerja.", Method17793_A(Type870_c.Method6855_b("Papan Servis")), Click, Method17793_A(Type870_c.Method6861_a("tur", "nota"))) : Type870_c.Method6859_A("Ini {0}: semua servisan yang menunggu dikerjakan. {1} {2} di nota radio ini untuk membawanya ke meja kerja.", Method17793_A(Type870_c.Method6855_b("Papan Servis")), Click, Method17793_A(Type870_c.Method6855_b("Kerjakan"))));
			Method17802_A(() => Type1688_B.Method15547_A(field17264_A.Method16076_A(field17260_A)), Click, true);
			return;
		}
		goto IL_041e;
	}

	private void Method17800_A(bool P_0)
	{
		if (P_0)
		{
			Method17803_A("outro", 12, Type870_c.Method6855_b("Panduan selesai"), Type870_c.Method6859_A("Begitulah satu putaran: {0}, {1}, lalu {0} lagi. Mulai sekarang pelanggan lain berdatangan. Tiap jenis perbaikan yang baru dijelaskan dulu saat pertama kali muncul, dan jam 17:00 laporan harian menutup hari.", Method17793_A(Type870_c.Method6855_b("Konter")), Method17793_A(Type870_c.Method6855_b("Meja Kerja"))), Type870_c.Method6855_b("Mulai Bekerja"), Method17801_a, null);
		}
		else
		{
			Method17803_A("lost", 12, Type870_c.Method6855_b("Pelanggan pertama sudah pergi"), Type870_c.Method6859_A("Tidak apa-apa. Pelanggan berikutnya datang sebentar lagi dan alurnya selalu sama: terima di {0}, perbaiki di {1}, serahkan di {0}.", Method17793_A(Type870_c.Method6855_b("Konter")), Method17793_A(Type870_c.Method6855_b("Meja Kerja"))), Type870_c.Method6855_b("Mulai Bekerja"), Method17801_a, null);
		}
	}

	public void Method17801_a()
	{
		string stepId = StepId;
		bool flag = ((stepId == "outro" || stepId == "lost") ? true : false);
		bool num = !flag;
		Type775_U.Method5953_A();
		Method17806_b();
		if (num)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Panduan dilewati. Pelanggan mulai berdatangan seperti biasa."), ToastKind.Info, "tour_end");
		}
	}

	private void Method17802_A(Func<Rect2?> P_0, string P_1, bool P_2 = false, Vector2? P_3 = null)
	{
		field17215_A = () => (field17217_a == null || ModalSettled) ? P_0() : ((Rect2?)null);
		Label = P_1;
		field17213_B = P_2;
		field17216_A = P_3 ?? ((field17217_a == null && !P_2) ? new Vector2?(Vector2.Up) : ((Vector2?)null));
		field17211_A = true;
	}

	private void Method17803_A(string P_0, int P_1, string P_2, string P_3, string P_4, Action P_5, Control P_6)
	{
		StepId = P_0;
		TextNow = P_3;
		field17215_A = null;
		Label = null;
		field17211_A = false;
		string text = $"{P_0}|{P_2}|{P_3}|{P_4}";
		if (text != field17206_A || CardGone)
		{
			field17206_A = text;
			if (!CardGone)
			{
				field17205_A.QueueFree();
			}
			field17205_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/12", P_1), P_2, Type1076_Y.Method10137_a(P_3), P_4)
			{
				Name = "TourCard"
			};
			if (P_5 != null)
			{
				field17205_A.A(delegate
				{
					Type841_x.Audio?.Method561_A("ui_click", -6f);
					P_5();
				});
			}
			field17205_A.B(Method17801_a);
			AddChild(field17205_A, forceReadableName: false, InternalMode.Disabled);
			MoveChild(field17209_A, -1);
			Type1419_p.Method14085_A(field17205_A, 0f, 0.92f, 0.2f);
			Type841_x.Audio?.Method561_A("notification", -9f);
		}
		field17205_A.Visible = true;
		field17205_A.ResetSize();
		Vector2 size = field17205_A.Size;
		field17214_b = P_6 != null && GodotObject.IsInstanceValid(P_6) && P_6.GetGlobalRect().GetCenter().Y < base.Size.Y * 0.45f;
		float y = (field17214_b ? (base.Size.Y - size.Y - 150f - Type976_p.SafeBottom) : (96f + Type976_p.SafeTop));
		field17205_A.Position = new Vector2((base.Size.X - size.X) * 0.5f, y);
	}

	private void Method17804_A(Type1422_Q P_0, string P_1, string P_2)
	{
		StepId = P_1;
		TextNow = P_2;
		if (!CardGone)
		{
			field17205_A.Visible = false;
		}
		field17215_A = null;
		field17211_A = false;
		Container guideHost = P_0.GuideHost;
		if (guideHost != null && GodotObject.IsInstanceValid(guideHost) && (field17207_A == null || !GodotObject.IsInstanceValid(field17207_A) || field17208_A != P_0 || !(field17207_A.Text == P_2)))
		{
			Method17805_B();
			field17207_A = new Type1689_d(Type1076_Y.Method10137_a(P_2), false, Mathf.Max(520f, P_0.field13976_A - 420f))
			{
				Name = "TourStrip"
			};
			field17207_A.A(Method17801_a);
			field17208_A = P_0;
			guideHost.AddChild(field17207_A, forceReadableName: false, InternalMode.Disabled);
			guideHost.MoveChild(field17207_A, 0);
		}
	}

	private void Method17805_B()
	{
		if (field17207_A != null && GodotObject.IsInstanceValid(field17207_A))
		{
			field17207_A.QueueFree();
		}
		field17207_A = null;
		field17208_A = null;
	}

	private void Method17806_b()
	{
		field17211_A = false;
		field17215_A = null;
		StepId = "";
		TextNow = "";
		if (!CardGone)
		{
			field17205_A.Visible = false;
		}
		Method17805_B();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(Type2040_A.field17223_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(Type2040_A.field17224_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2040_A.field17225_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2040_A.field17226_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2040_A.field17227_C, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "word", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2040_A.field17228_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2040_A.field17229_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type2040_A.field17230_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "paid", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2040_A.field17231_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2040_A.field17232_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "modal", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2040_A.field17233_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2040_A.field17234_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2040_A.field17223_A && P_1.Count == 1)
		{
			Method17787_A(VariantUtils.ConvertTo<GameRoot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17224_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17225_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17226_b && P_1.Count == 1)
		{
			Method17792_A(VariantUtils.ConvertTo<GameRoot.Screen>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17227_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17793_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2040_A.field17228_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17229_D && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Type1422_Q>(Method17797_A());
			return true;
		}
		if (method == Type2040_A.field17230_d && P_1.Count == 1)
		{
			Method17800_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17231_E && P_1.Count == 0)
		{
			Method17801_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17232_e && P_1.Count == 3)
		{
			Method17804_A(VariantUtils.ConvertTo<Type1422_Q>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17233_F && P_1.Count == 0)
		{
			Method17805_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17234_f && P_1.Count == 0)
		{
			Method17806_b();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17809_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2040_A.field17223_A && P_1.Count == 1)
		{
			Method17787_A(VariantUtils.ConvertTo<GameRoot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2040_A.field17227_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17793_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2040_A.field17229_D && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Type1422_Q>(Method17797_A());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2040_A.field17223_A)
		{
			return true;
		}
		if (method == Type2040_A.field17224_a)
		{
			return true;
		}
		if (method == Type2040_A.field17225_B)
		{
			return true;
		}
		if (method == Type2040_A.field17226_b)
		{
			return true;
		}
		if (method == Type2040_A.field17227_C)
		{
			return true;
		}
		if (method == Type2040_A.field17228_c)
		{
			return true;
		}
		if (method == Type2040_A.field17229_D)
		{
			return true;
		}
		if (method == Type2040_A.field17230_d)
		{
			return true;
		}
		if (method == Type2040_A.field17231_E)
		{
			return true;
		}
		if (method == Type2040_A.field17232_e)
		{
			return true;
		}
		if (method == Type2040_A.field17233_F)
		{
			return true;
		}
		if (method == Type2040_A.field17234_f)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2041_a.field17235_A)
		{
			StepId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2041_a.field17236_a)
		{
			TextNow = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2041_a.field17240_c)
		{
			Label = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2041_a.field17244_e)
		{
			field17205_A = VariantUtils.ConvertTo<Type289_w>(in value);
			return true;
		}
		if (name == Type2041_a.field17245_F)
		{
			field17206_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2041_a.field17246_f)
		{
			field17207_A = VariantUtils.ConvertTo<Type1689_d>(in value);
			return true;
		}
		if (name == Type2041_a.field17247_G)
		{
			field17208_A = VariantUtils.ConvertTo<Type1422_Q>(in value);
			return true;
		}
		if (name == Type2041_a.field17248_g)
		{
			field17209_A = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type2041_a.field17249_H)
		{
			field17210_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2041_a.field17250_h)
		{
			field17211_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2041_a.field17251_I)
		{
			field17212_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2041_a.field17252_i)
		{
			field17213_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2041_a.field17253_J)
		{
			field17214_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2041_a.field17254_j)
		{
			field17217_a = VariantUtils.ConvertTo<Type1422_Q>(in value);
			return true;
		}
		if (name == Type2041_a.field17255_K)
		{
			field17218_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type2041_a.field17256_k)
		{
			field17219_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type2041_a.field17235_A)
		{
			from = StepId;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2041_a.field17236_a)
		{
			from = TextNow;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2041_a.field17237_B)
		{
			value = VariantUtils.CreateFrom<Button>(NextButton);
			return true;
		}
		bool from2;
		if (name == Type2041_a.field17238_b)
		{
			from2 = CardGone;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2041_a.field17239_C)
		{
			from2 = Live;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2041_a.field17240_c)
		{
			from = Label;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2041_a.field17241_D)
		{
			from2 = Framed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2041_a.field17242_d)
		{
			value = VariantUtils.CreateFrom<float>(CardBottom);
			return true;
		}
		if (name == Type2041_a.field17243_E)
		{
			from2 = ModalSettled;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2041_a.field17244_e)
		{
			value = VariantUtils.CreateFrom(in field17205_A);
			return true;
		}
		if (name == Type2041_a.field17245_F)
		{
			value = VariantUtils.CreateFrom(in field17206_A);
			return true;
		}
		if (name == Type2041_a.field17246_f)
		{
			value = VariantUtils.CreateFrom(in field17207_A);
			return true;
		}
		if (name == Type2041_a.field17247_G)
		{
			value = VariantUtils.CreateFrom(in field17208_A);
			return true;
		}
		if (name == Type2041_a.field17248_g)
		{
			value = VariantUtils.CreateFrom(in field17209_A);
			return true;
		}
		if (name == Type2041_a.field17249_H)
		{
			value = VariantUtils.CreateFrom(in field17210_a);
			return true;
		}
		if (name == Type2041_a.field17250_h)
		{
			value = VariantUtils.CreateFrom(in field17211_A);
			return true;
		}
		if (name == Type2041_a.field17251_I)
		{
			value = VariantUtils.CreateFrom(in field17212_a);
			return true;
		}
		if (name == Type2041_a.field17252_i)
		{
			value = VariantUtils.CreateFrom(in field17213_B);
			return true;
		}
		if (name == Type2041_a.field17253_J)
		{
			value = VariantUtils.CreateFrom(in field17214_b);
			return true;
		}
		if (name == Type2041_a.field17254_j)
		{
			value = VariantUtils.CreateFrom(in field17217_a);
			return true;
		}
		if (name == Type2041_a.field17255_K)
		{
			value = VariantUtils.CreateFrom(in field17218_A);
			return true;
		}
		if (name == Type2041_a.field17256_k)
		{
			value = VariantUtils.CreateFrom(in field17219_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type2041_a.field17244_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2041_a.field17245_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2041_a.field17246_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2041_a.field17247_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2041_a.field17248_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2041_a.field17249_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17250_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17251_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17252_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17253_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2041_a.field17254_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2041_a.field17255_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2041_a.field17256_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2041_a.field17235_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2041_a.field17236_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2041_a.field17237_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17238_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17239_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2041_a.field17240_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17241_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2041_a.field17242_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2041_a.field17243_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2041_a.field17235_A, Variant.From<string>(StepId));
		P_0.AddProperty(Type2041_a.field17236_a, Variant.From<string>(TextNow));
		P_0.AddProperty(Type2041_a.field17240_c, Variant.From<string>(Label));
		P_0.AddProperty(Type2041_a.field17244_e, Variant.From(in field17205_A));
		P_0.AddProperty(Type2041_a.field17245_F, Variant.From(in field17206_A));
		P_0.AddProperty(Type2041_a.field17246_f, Variant.From(in field17207_A));
		P_0.AddProperty(Type2041_a.field17247_G, Variant.From(in field17208_A));
		P_0.AddProperty(Type2041_a.field17248_g, Variant.From(in field17209_A));
		P_0.AddProperty(Type2041_a.field17249_H, Variant.From(in field17210_a));
		P_0.AddProperty(Type2041_a.field17250_h, Variant.From(in field17211_A));
		P_0.AddProperty(Type2041_a.field17251_I, Variant.From(in field17212_a));
		P_0.AddProperty(Type2041_a.field17252_i, Variant.From(in field17213_B));
		P_0.AddProperty(Type2041_a.field17253_J, Variant.From(in field17214_b));
		P_0.AddProperty(Type2041_a.field17254_j, Variant.From(in field17217_a));
		P_0.AddProperty(Type2041_a.field17255_K, Variant.From(in field17218_A));
		P_0.AddProperty(Type2041_a.field17256_k, Variant.From(in field17219_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2041_a.field17235_A, out var value))
		{
			StepId = value.As<string>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17236_a, out var value2))
		{
			TextNow = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17240_c, out var value3))
		{
			Label = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17244_e, out var value4))
		{
			field17205_A = value4.As<Type289_w>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17245_F, out var value5))
		{
			field17206_A = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17246_f, out var value6))
		{
			field17207_A = value6.As<Type1689_d>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17247_G, out var value7))
		{
			field17208_A = value7.As<Type1422_Q>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17248_g, out var value8))
		{
			field17209_A = value8.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17249_H, out var value9))
		{
			field17210_a = value9.As<int>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17250_h, out var value10))
		{
			field17211_A = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17251_I, out var value11))
		{
			field17212_a = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17252_i, out var value12))
		{
			field17213_B = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17253_J, out var value13))
		{
			field17214_b = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17254_j, out var value14))
		{
			field17217_a = value14.As<Type1422_Q>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17255_K, out var value15))
		{
			field17218_A = value15.As<ulong>();
		}
		if (P_0.TryGetProperty(Type2041_a.field17256_k, out var value16))
		{
			field17219_A = value16.As<double>();
		}
	}
}
