using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_l;
using ServisJaya;

namespace Recovered_D;

public class Type1656_B : Control
{
	private sealed class Type1657_A
	{
		public string field14982_A;

		public string field14983_a;

		public string field14984_B;

		public Type1472_V.Kind field14985_A = Type1472_V.Kind.Info;

		public Color field14986_A = Type1419_p.field13951_I;

		public Color field14987_a = Type1419_p.field13956_k;

		public float field14988_A = 16f;

		public GameRoot.Screen? field14989_A;

		public Func<bool> field14990_A;

		public bool field14991_A;

		public bool field14992_a = true;

		public Action field14993_A;

		public bool field14994_B;
	}

	public class Type1658_a : MethodName
	{
		public static readonly StringName field14995_A = "Install";

		public static readonly StringName field14996_a = "_Ready";

		public static readonly StringName field14997_B = "_ExitTree";

		public static readonly StringName field14998_b = "Show";

		public static readonly StringName field14999_C = "DismissCurrent";

		public static readonly StringName field15000_c = "Clear";

		public static readonly StringName field15001_D = "_Process";

		public static readonly StringName field15002_d = "PlaceCard";

		public static readonly StringName field15003_E = "OnScreen";

		public static readonly StringName field15004_e = "ShowMissingPart";

		public static readonly StringName field15005_F = "CheckDayOne";

		public static readonly StringName field15006_f = "ShowPrep";

		public static readonly StringName field15007_G = "OnDayStarted";

		public static readonly StringName field15008_g = "ShowAbsenHint";

		public static readonly StringName field15009_H = "ShowTrxHint";

		public static readonly StringName field15010_h = "ShowPosHint";

		public static readonly StringName field15011_I = "OnMinute";

		public static readonly StringName field15012_i = "OnLevelUp";

		public static readonly StringName field15013_J = "OnUpgrade";

		public static readonly StringName field15014_j = "OnStaff";

		public static readonly StringName field15015_K = "ShowStaffHint";

		public static readonly StringName field15016_k = "OnSettingsChanged";
	}

	public class Type1659_B : PropertyName
	{
		public static readonly StringName field15017_A = "CurrentId";

		public static readonly StringName field15018_a = "Pending";

		public static readonly StringName field15019_B = "_card";

		public static readonly StringName field15020_b = "_cooldown";

		public static readonly StringName field15021_C = "_stale";

		public static readonly StringName field15022_c = "_introOpen";

		public static readonly StringName field15023_D = "_cardPlaced";
	}

	public class Type1660_b : SignalName
	{
	}


	public const string field14967_A = "tut_";

	[CompilerGenerated]
	private static Type1656_B field14968_A;

	public static bool field14969_A;

	public static Vector2 field14970_A = new Vector2(40f, 222f);

	public static float field14971_A = 156f;

	public static Vector2 field14972_a = new Vector2(40f, 92f);

	private static readonly Dictionary<string, Type1657_A> field14973_A = Method15332_A();

	private readonly Queue<Type1657_A> field14974_A = new Queue<Type1657_A>();

	private Type1665_b field14975_A;

	private Type1657_A field14976_A;

	private double field14977_A;

	private double field14978_a;

	private bool field14979_a;

	private bool field14980_B;

	private static readonly string[] field14981_A = new string[7] { "welcome", "persiapan", "customer", "ticket", "repaired", "pickup", "handover" };

	public static Type1656_B Instance
	{
		[CompilerGenerated]
		get
		{
			return field14968_A;
		}
		[CompilerGenerated]
		private set
		{
			field14968_A = value;
		}
	}

	public static bool Enabled
	{
		get
		{
			if (Type1045_v.Active)
			{
				return field14969_A;
			}
			return true;
		}
	}

	public string CurrentId
	{
		get
		{
			if (field14975_A == null || !GodotObject.IsInstanceValid(field14975_A))
			{
				return null;
			}
			return field14975_A.Id;
		}
	}

	public int Pending => field14974_A.Count;

	private static bool HintsOn
	{
		get
		{
			if (Enabled && Type841_x.InGame)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
			}
			return false;
		}
	}

	private static Dictionary<string, Type1657_A> Method15332_A()
	{
		Type2155_a.Step step;
		Type1657_A[] obj = new Type1657_A[16]
		{
			new Type1657_A
			{
				field14982_A = "welcome",
				field14983_a = Type870_c.Method6860_d("Selamat Bekerja!"),
				field14985_A = Type1472_V.Kind.Home,
				field14989_A = GameRoot.Screen.Shop,
				field14984_B = Type870_c.Method6860_d("Layani pelanggan, perbaiki barang mereka, lalu serahkan kembali. Kumpulkan uang dan reputasi sebelum toko tutup jam 17:00.")
			},
			new Type1657_A
			{
				field14982_A = "persiapan",
				field14983_a = Type870_c.Method6860_d("Toko Belum Buka"),
				field14985_A = Type1472_V.Kind.Door,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 22f,
				field14991_A = true,
				field14984_B = Type870_c.Method6860_d("Pagi hari waktu belum berjalan. Pesan part di Lapak POS dan siapkan toko dengan tenang, lalu klik papan TUTUP di kiri atas untuk buka toko."),
				field14990_A = delegate
				{
					Type1218_G sim = Type841_x.Sim;
					return sim != null && sim.DayActive && sim.Preparing;
				}
			},
			new Type1657_A
			{
				field14982_A = "customer",
				field14983_a = Type870_c.Method6860_d("Pelanggan Pertama!"),
				field14985_A = Type1472_V.Kind.Person,
				field14989_A = GameRoot.Screen.Shop,
				field14984_B = Type870_c.Method6860_d("Ada yang menunggu di konter. Klik konter untuk menanyakan keluhannya, lalu tentukan ongkos servisnya."),
				field14990_A = delegate
				{
					Type1279_k type1279_k = Type841_x.Sim?.CounterVisit;
					return type1279_k != null && type1279_k.Purpose == VisitPurpose.DropOff && type1279_k.Phase == VisitPhase.AtCounter;
				}
			},
			new Type1657_A
			{
				field14982_A = "ticket",
				field14983_a = Type870_c.Method6860_d("Nota Servis Dibuat"),
				field14985_A = Type1472_V.Kind.List,
				field14989_A = GameRoot.Screen.Shop,
				field14984_B = Type870_c.Method6860_d("Barangnya masuk rak antrian. Pergi ke meja kerja dan pilih notanya untuk mulai memperbaiki.")
			},
			new Type1657_A
			{
				field14982_A = "bench",
				field14983_a = Type870_c.Method6860_d("Meja Kerja"),
				field14985_A = Type1472_V.Kind.Wrench,
				field14989_A = GameRoot.Screen.Bench,
				field14988_A = 18f,
				field14984_B = Type870_c.Method6860_d("Pilih alat yang diminta nota, lalu ikuti petunjuk di tiap langkah. Makin rapi kerjamu, makin tinggi kualitas servisnya.")
			},
			new Type1657_A
			{
				field14982_A = "repaired",
				field14983_a = Type870_c.Method6860_d("Servis Selesai!"),
				field14985_A = Type1472_V.Kind.Check,
				field14986_A = Type1419_p.field13946_f,
				field14987_a = Type1419_p.field13955_K,
				field14989_A = GameRoot.Screen.Shop,
				field14984_B = Type870_c.Method6860_d("Barang pindah ke rak siap ambil. Pemiliknya akan datang ke konter untuk mengambil dan membayar.")
			},
			new Type1657_A
			{
				field14982_A = "pickup",
				field14983_a = Type870_c.Method6860_d("Waktunya Serah Terima"),
				field14985_A = Type1472_V.Kind.Box,
				field14988_A = 14f,
				field14989_A = GameRoot.Screen.Shop,
				field14991_A = true,
				field14984_B = Type870_c.Method6860_d("Pelanggan datang mengambil barangnya. Klik konter untuk menyerahkan dan menerima pembayaran."),
				field14990_A = delegate
				{
					Type1279_k type1279_k = Type841_x.Sim?.CounterVisit;
					return type1279_k != null && type1279_k.Purpose == VisitPurpose.Pickup && type1279_k.Phase == VisitPhase.AtCounter;
				}
			},
			new Type1657_A
			{
				field14982_A = "handover",
				field14983_a = Type870_c.Method6860_d("Pembayaran Diterima!"),
				field14985_A = Type1472_V.Kind.Star,
				field14986_A = Type1419_p.field13943_E,
				field14987_a = Type1419_p.field13939_C,
				field14989_A = GameRoot.Screen.Shop,
				field14984_B = Type870_c.Method6860_d("Bintang dari pelanggan menaikkan reputasi, dan reputasi yang bagus mendatangkan lebih banyak pelanggan.")
			},
			new Type1657_A
			{
				field14982_A = "missing_part",
				field14983_a = Type870_c.Method6860_d("Part Habis"),
				field14985_A = Type1472_V.Kind.Monitor,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14988_A = 18f,
				field14989_A = GameRoot.Screen.Bench,
				field14984_B = Type870_c.Method6860_d("Servis ini butuh part yang stoknya kosong. Tunda dulu dan pesan di Lapak POS, komputer di konter: kurir kilat dari meja kerja lebih mahal.")
			},
			new Type1657_A
			{
				field14982_A = "belanja_sendiri",
				field14983_a = Type870_c.Method6860_d("Belanja Part Sendiri"),
				field14985_A = Type1472_V.Kind.Monitor,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14988_A = 20f,
				field14984_B = Type870_c.Method6860_d("Part servis ini belum ada di laci. Lihat part-nya di Papan Servis, pesan di Lapak POS: apa dan berapa, terserah kamu.")
			},
			new Type1657_A
			{
				field14982_A = "closing",
				field14983_a = Type870_c.Method6860_d("Jam Tutup Toko"),
				field14985_A = Type1472_V.Kind.Clock,
				field14991_A = true,
				field14984_B = Type870_c.Method6860_d("Sudah jam 17:00, tidak ada pelanggan baru. Layani yang masih di toko, setelah itu laporan harian muncul."),
				field14990_A = delegate
				{
					Type1218_G sim = Type841_x.Sim;
					return sim != null && sim.DayActive && Type841_x.State != null && Type841_x.State.Minute >= 1020f;
				}
			},
			new Type1657_A
			{
				field14982_A = "levelup",
				field14983_a = Type870_c.Method6860_d("Naik Level!"),
				field14985_A = Type1472_V.Kind.ArrowUp,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14989_A = GameRoot.Screen.Shop,
				field14984_B = Type870_c.Method6860_d("Jenis barang dan upgrade baru terbuka. Buka menu Upgrade untuk memperkuat tokomu.")
			},
			new Type1657_A
			{
				field14982_A = "teknisi",
				field14983_a = Type870_c.Method6860_d("Bagi Tugas ke Teknisi"),
				field14985_A = Type1472_V.Kind.Person,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 18f,
				field14991_A = true,
				field14984_B = Type870_c.Method6860_d("Teknisimu mengambil sendiri servisan yang ia sanggup. Mau mengatur siapa mengerjakan apa? Buka Papan Servis: tiap nota punya tombol petugas."),
				field14990_A = () => Type1687_D.Pending
			},
			new Type1657_A
			{
				field14982_A = "pangkat",
				field14983_a = Type870_c.Method6860_d("Teknisi Siap Naik Pangkat"),
				field14985_A = Type1472_V.Kind.ArrowUp,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 18f,
				field14991_A = true,
				field14984_B = Type870_c.Method6860_d("Jam terbang teknisimu sudah penuh. Buka menu Upgrade, tab Staf: di kartunya ada tombol Naik pangkat."),
				field14990_A = () => Type2155_a.Method18340_A(out step) != null && step == Type2155_a.Step.Promote
			},
			new Type1657_A
			{
				field14982_A = "kursus",
				field14983_a = Type870_c.Method6860_d("Teknisi Butuh Kursus"),
				field14985_A = Type1472_V.Kind.Star,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 18f,
				field14991_A = true,
				field14984_B = Type870_c.Method6860_d("Jam terbang teknisimu penuh, tapi ia belum punya keahlian. Buka menu Upgrade, tab Staf: kirim ia kursus lewat tombol di kartunya."),
				field14990_A = () => Type2155_a.Method18340_A(out step) != null && step == Type2155_a.Step.Course
			},
			new Type1657_A
			{
				field14982_A = "stok_pintar",
				field14983_a = Type1963_P.field16783_C,
				field14985_A = Type1472_V.Kind.Monitor,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 18f,
				field14991_A = true,
				field14984_B = Type1963_P.field16784_c,
				field14990_A = () => Type1963_P.BuyPending
			}
		};
		Dictionary<string, Type1657_A> dictionary = new Dictionary<string, Type1657_A>();
		Type1657_A[] array = obj;
		foreach (Type1657_A type1657_A in array)
		{
			type1657_A.field14994_B = true;
			dictionary[type1657_A.field14982_A] = type1657_A;
		}
		return dictionary;
	}

	[Type842_Y(50)]
	private static void Method15335_A(GameRoot P_0)
	{
		if (P_0?.TopLayer != null)
		{
			Type1656_B node = new Type1656_B
			{
				Name = "Tutorial"
			};
			P_0.TopLayer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			Type1218_G.field12242_A = () => Type1678_c.Enabled;
		}
	}

	public override void _Ready()
	{
		Instance = this;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Resized += Method15346_b;
		Type814_X.B(Method15356_A);
		Type814_X.A(Method15357_A);
		Type814_X.B(Method15358_a);
		Type814_X.A(Method15359_A);
		Type814_X.A((Action<float>)Method15360_a);
		Type814_X.A(Method15361_a);
		Type814_X.B(Method15362_a);
		Type814_X.A(Method15365_A);
		Type814_X.B(Method15352_A);
		Type814_X.F(Method15363_B);
		Type814_X.B(Method15353_D);
		Type814_X.K(Method15354_d);
		Type1039_U.A(Method15366_F);
		if (Type841_x.Root != null)
		{
			Type841_x.Root.A(Method15348_A);
		}
	}

	public override void _ExitTree()
	{
		Type814_X.b(Method15356_A);
		Type814_X.a(Method15357_A);
		Type814_X.b(Method15358_a);
		Type814_X.a(Method15359_A);
		Type814_X.a((Action<float>)Method15360_a);
		Type814_X.a(Method15361_a);
		Type814_X.b(Method15362_a);
		Type814_X.a(Method15365_A);
		Type814_X.b(Method15352_A);
		Type814_X.f(Method15363_B);
		Type814_X.b(Method15353_D);
		Type814_X.k(Method15354_d);
		Type1039_U.a(Method15366_F);
		if (Type841_x.Root != null)
		{
			Type841_x.Root.a(Method15348_A);
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public bool Method15339_A(string P_0)
	{
		if (P_0 == null || !field14973_A.TryGetValue(P_0, out var value))
		{
			return false;
		}
		return Method15343_A(value);
	}

	public bool Method15340_A(string P_0, string P_1, string P_2, Type1472_V.Kind P_3 = Type1472_V.Kind.Info, float P_4 = 14f, bool P_5 = true, GameRoot.Screen? P_6 = null)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		return Method15343_A(new Type1657_A
		{
			field14982_A = P_0,
			field14983_a = P_1,
			field14984_B = P_2,
			field14985_A = P_3,
			field14988_A = P_4,
			field14992_a = P_5,
			field14989_A = P_6
		});
	}

	public void Method15341_a()
	{
		if (field14975_A != null && GodotObject.IsInstanceValid(field14975_A))
		{
			field14975_A.Method15410_A(false);
		}
	}

	public void Method15342_B()
	{
		field14974_A.Clear();
		field14979_a = false;
		if (field14975_A != null && GodotObject.IsInstanceValid(field14975_A))
		{
			field14975_A.QueueFree();
		}
		field14975_A = null;
		field14976_A = null;
	}

	private bool Method15343_A(Type1657_A P_0)
	{
		if (!HintsOn)
		{
			return false;
		}
		string text = "tut_" + P_0.field14982_A;
		if (P_0.field14992_a && ((Type775_U.TourRunning && Array.IndexOf(field14981_A, P_0.field14982_A) >= 0) || (P_0.field14982_A == "bench" && Type775_U.Method5950_A(Type841_x.State))))
		{
			Type841_x.State.Method6805_A(text);
			return false;
		}
		if (P_0.field14992_a && Type841_x.State.Method6804_B(text))
		{
			return false;
		}
		if (CurrentId == P_0.field14982_A)
		{
			return false;
		}
		foreach (Type1657_A item in field14974_A)
		{
			if (item.field14982_A == P_0.field14982_A)
			{
				return false;
			}
		}
		if (P_0.field14992_a)
		{
			Type841_x.State.Method6805_A(text);
		}
		field14974_A.Enqueue(P_0);
		if ((!P_0.field14989_A.HasValue || P_0.field14989_A == Type841_x.Root?.Current) && field14975_A != null && GodotObject.IsInstanceValid(field14975_A))
		{
			field14975_A.Method15407_A(3f);
		}
		return true;
	}

	public override void _Process(double P_0)
	{
		if (field14975_A != null && !GodotObject.IsInstanceValid(field14975_A))
		{
			field14975_A = null;
		}
		if (field14977_A > 0.0)
		{
			field14977_A -= P_0;
		}
		GameRoot root = Type841_x.Root;
		if (root == null || !Type841_x.InGame)
		{
			return;
		}
		bool flag = root.Transitioning || Type1422_Q.AnyOpen;
		if (field14975_A != null)
		{
			Method15347_A((float)P_0 * 900f);
			if (field14976_A != null && !field14975_A.Closing && !Method15345_A(field14976_A, root))
			{
				field14978_a += P_0;
				if (field14978_a > 0.6)
				{
					field14975_A.Method15410_A(true, flag);
				}
			}
			else
			{
				field14978_a = 0.0;
			}
		}
		else
		{
			if (field14974_A.Count == 0 || field14977_A > 0.0 || flag)
			{
				return;
			}
			GameRoot.Screen current = root.Current;
			if ((uint)(current - 2) > 1u)
			{
				return;
			}
			Type1657_A type1657_A = null;
			for (int num = field14974_A.Count; num > 0; num--)
			{
				Type1657_A type1657_A2 = field14974_A.Dequeue();
				if (type1657_A == null && (!type1657_A2.field14989_A.HasValue || type1657_A2.field14989_A == root.Current))
				{
					type1657_A = type1657_A2;
				}
				else
				{
					field14974_A.Enqueue(type1657_A2);
				}
			}
			if (type1657_A == null)
			{
				return;
			}
			if (!Method15345_A(type1657_A, root))
			{
				if (type1657_A.field14992_a && type1657_A.field14991_A)
				{
					Type841_x.State.Method6805_A("tut_" + type1657_A.field14982_A, false);
				}
				return;
			}
			string text = (type1657_A.field14994_B ? Type870_c.Method6855_b(type1657_A.field14983_a) : type1657_A.field14983_a);
			string text2 = (type1657_A.field14994_B ? Type870_c.Method6855_b(type1657_A.field14984_B) : type1657_A.field14984_B);
			Type1665_b field15038_A = new Type1665_b(type1657_A.field14982_A, text, text2, type1657_A.field14985_A, type1657_A.field14986_A, type1657_A.field14987_a, type1657_A.field14988_A)
			{
				Name = "Hint_" + type1657_A.field14982_A,
				field15043_A = (root.Current == GameRoot.Screen.Shop)
			};
			field15038_A.A(delegate
			{
				if (field14975_A == field15038_A)
				{
					field14975_A = null;
					field14976_A = null;
				}
				field14977_A = 0.45;
			});
			field14975_A = field15038_A;
			field14976_A = type1657_A;
			type1657_A.field14993_A?.Invoke();
			field14978_a = 0.0;
			field14980_B = false;
			AddChild(field15038_A, forceReadableName: false, InternalMode.Disabled);
			Method15346_b();
		}
	}

	private static bool Method15345_A(Type1657_A P_0, GameRoot P_1)
	{
		if (P_0.field14989_A.HasValue && P_0.field14989_A != P_1.Current)
		{
			return false;
		}
		if (P_0.field14990_A == null)
		{
			return true;
		}
		try
		{
			return P_0.field14990_A();
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Tutorial] hint check failed: " + ex.Message);
			return false;
		}
	}

	private void Method15346_b()
	{
		Method15347_A(float.MaxValue);
	}

	private void Method15347_A(float P_0)
	{
		if (field14975_A == null || !GodotObject.IsInstanceValid(field14975_A))
		{
			return;
		}
		float num = Type976_p.Method7682_A(field14972_a.X);
		float num2 = Type976_p.Method7683_a(field14970_A.X);
		float num3 = Type1419_p.ButtonTouchPad * 2;
		Vector2 vector;
		if (field14975_A.field15043_A)
		{
			vector = new Vector2(field14972_a.X + num, base.Size.Y - field14972_a.Y - Type976_p.SafeBottom - field14975_A.PaperHeight);
		}
		else
		{
			BenchScene bench = Type841_x.Bench;
			bool flag = bench != null && GodotObject.IsInstanceValid(bench) && bench.Hud != null && GodotObject.IsInstanceValid(bench.Hud) && bench.Hud.AlertShown;
			vector = new Vector2(base.Size.X - 480f - field14970_A.X - num2, field14970_A.Y + Type976_p.SafeTop + num3 + (flag ? (field14971_A + num3) : 0f));
			if (field14980_B && Mathf.IsEqualApprox(field14975_A.Position.X, vector.X))
			{
				vector.Y = Mathf.MoveToward(field14975_A.Position.Y, vector.Y, P_0);
			}
		}
		field14980_B = true;
		if (field14975_A.Position != vector)
		{
			field14975_A.Position = vector;
		}
	}

	private void Method15348_A(GameRoot.Screen P_0)
	{
		if ((uint)P_0 <= 1u)
		{
			Method15342_B();
			return;
		}
		if (field14975_A != null && GodotObject.IsInstanceValid(field14975_A) && field14976_A != null && Type841_x.Root != null && !Method15345_A(field14976_A, Type841_x.Root))
		{
			field14975_A.QueueFree();
			field14975_A = null;
			field14976_A = null;
			field14977_A = 0.45;
		}
		if (field14975_A != null && GodotObject.IsInstanceValid(field14975_A))
		{
			field14975_A.field15043_A = P_0 == GameRoot.Screen.Shop;
			field14980_B = false;
			Method15346_b();
		}
		if (!Enabled || !Type841_x.InGame)
		{
			return;
		}
		switch (P_0)
		{
		case GameRoot.Screen.Shop:
			Callable.From(Method15350_C).CallDeferred();
			if (Type1687_D.Pending)
			{
				Method15339_A("teknisi");
			}
			Method15364_e();
			Method15355_E();
			Method15353_D();
			Method15354_d();
			break;
		case GameRoot.Screen.Bench:
		{
			Type863_A playerTicket = Type841_x.Sim.PlayerTicket;
			if (!Type1106_j.Method10747_A(playerTicket))
			{
				Method15339_A("bench");
			}
			if (playerTicket != null && Type841_x.Sim.Method12234_P(playerTicket).Count > 0)
			{
				Method15349_A(true);
			}
			break;
		}
		}
	}

	private void Method15349_A(bool P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !sim.BuyHints)
		{
			Method15339_A("belanja_sendiri");
		}
		else if (P_0)
		{
			Method15339_A("missing_part");
		}
	}

	private void Method15350_C()
	{
		Type867_b state = Type841_x.State;
		if (state == null || Type841_x.Root == null || Type841_x.Root.Current != GameRoot.Screen.Shop)
		{
			return;
		}
		if (state.Day != 1)
		{
			Method15351_c();
		}
		else if (!state.Method6804_B("intro_seen"))
		{
			if (!field14979_a)
			{
				field14979_a = true;
				Type1673_a type1673_a = new Type1673_a();
				type1673_a.A(delegate
				{
					field14979_a = false;
					Method15339_A("welcome");
					Method15351_c();
				});
				type1673_a.Method14110_B();
			}
		}
		else
		{
			if (state.Minute < 540f)
			{
				Method15339_A("welcome");
			}
			Method15351_c();
		}
	}

	private void Method15351_c()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.DayActive && sim.Preparing)
		{
			Method15339_A("persiapan");
		}
	}

	private void Method15352_A(int P_0)
	{
		if (Enabled && Type841_x.InGame && P_0 > 1)
		{
			Callable.From(Method15351_c).CallDeferred();
		}
		if (Enabled && Type841_x.InGame && P_0 > 1)
		{
			Callable.From(Method15355_E).CallDeferred();
		}
		if (Enabled && Type841_x.InGame && P_0 > 1)
		{
			Callable.From(Method15353_D).CallDeferred();
		}
		if (Enabled && Type841_x.InGame && P_0 > 1)
		{
			Callable.From(Method15354_d).CallDeferred();
		}
	}

	private void Method15353_D()
	{
		if (!HintsOn || Type841_x.Sim == null)
		{
			return;
		}
		string field15039_A = Type1678_c.HintWho;
		if (field15039_A != null)
		{
			Method15343_A(new Type1657_A
			{
				field14982_A = "absen",
				field14983_a = Type870_c.Method6855_b(Type1678_c.field15094_c),
				field14984_B = Type1678_c.Method15469_A(Type841_x.Sim, field15039_A),
				field14985_A = Type1472_V.Kind.Person,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 24f,
				field14992_a = false,
				field14990_A = () => Type1678_c.Method15468_A(field15039_A),
				field14993_A = Type1678_c.Method15471_A
			});
		}
	}

	private void Method15354_d()
	{
		if (HintsOn && Type841_x.Sim != null && Type2161_B.HintPending)
		{
			Method15343_A(new Type1657_A
			{
				field14982_A = "trx_qris",
				field14983_a = Type870_c.Method6855_b(Type2161_B.field17665_D),
				field14984_B = Type2161_B.Method18372_A(Type841_x.Sim),
				field14985_A = Type1472_V.Kind.Monitor,
				field14986_A = Type1419_p.field13950_h,
				field14987_a = Type1419_p.field13939_C,
				field14989_A = GameRoot.Screen.Shop,
				field14988_A = 24f,
				field14992_a = false,
				field14990_A = () => Type2161_B.HintValid,
				field14993_A = Type2161_B.Method18374_A
			});
		}
	}

	private void Method15355_E()
	{
		if (Type1963_P.BuyPending)
		{
			Method15339_A("stok_pintar");
		}
	}

	private void Method15356_A(Type1279_k P_0)
	{
		bool flag = P_0 == null || P_0.Phase != VisitPhase.AtCounter;
		if (!flag)
		{
			VisitPurpose purpose = P_0.Purpose;
			bool flag2 = (((uint)(purpose - 2) <= 2u || purpose == VisitPurpose.Scammer) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			Method15339_A((P_0.Purpose == VisitPurpose.DropOff) ? "customer" : "pickup");
		}
	}

	private void Method15357_A(Type863_A P_0)
	{
		Method15339_A("ticket");
		if (P_0 != null && Type841_x.Sim != null && Type841_x.Sim.Method12234_P(P_0).Count > 0)
		{
			Method15349_A(false);
		}
	}

	private void Method15358_a(Type863_A P_0)
	{
		if (P_0 != null && P_0.State == TicketState.Repaired)
		{
			Method15339_A("repaired");
		}
	}

	private void Method15359_A(Type863_A P_0, Type1284_m P_1)
	{
		if (P_1 != null && P_1.field12774_A > 0)
		{
			Method15339_A("handover");
		}
	}

	private void Method15360_a(float P_0)
	{
		if (P_0 >= 1020f)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.DayActive && Type841_x.Sim.Visits.Count > 0)
			{
				Method15339_A("closing");
			}
		}
	}

	private void Method15361_a(int P_0)
	{
		Method15339_A("levelup");
		Method15355_E();
	}

	private void Method15362_a(string P_0)
	{
		if (Type1202_b.Method11532_a(P_0) != null && Type1687_D.Pending)
		{
			Method15339_A("teknisi");
		}
	}

	private void Method15363_B(string P_0)
	{
		Method15364_e();
	}

	private void Method15364_e()
	{
		if (Type2155_a.Method18340_A(out var step) != null)
		{
			Method15339_A((step == Type2155_a.Step.Course) ? "kursus" : "pangkat");
		}
	}

	private void Method15365_A(Type866_B P_0)
	{
		Type867_b state = Type841_x.State;
		foreach (Type1657_A item in field14974_A)
		{
			if (item.field14992_a)
			{
				state?.Method6805_A("tut_" + item.field14982_A, false);
			}
		}
		field14974_A.Clear();
		if (field14975_A != null && GodotObject.IsInstanceValid(field14975_A))
		{
			field14975_A.Method15410_A(true, true);
		}
	}

	private void Method15366_F()
	{
		if (Type841_x.Settings != null && !Type841_x.Settings.ShowTutorial && (field14974_A.Count > 0 || field14975_A != null))
		{
			field14974_A.Clear();
			Method15341_a();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(23)
		{
			new MethodInfo(Type1658_a.field14995_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(Type1658_a.field14996_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field14997_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field14998_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field14999_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15000_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15001_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15002_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15002_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "maxStep", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15003_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15004_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "atBench", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15005_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15006_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15007_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15008_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15009_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15010_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15011_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "minute", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15012_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "level", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15013_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15014_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "techId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1658_a.field15015_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1658_a.field15016_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1658_a.field14995_A && P_1.Count == 1)
		{
			Method15335_A(VariantUtils.ConvertTo<GameRoot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field14996_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field14997_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field14998_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15339_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1658_a.field14999_C && P_1.Count == 0)
		{
			Method15341_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15000_c && P_1.Count == 0)
		{
			Method15342_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15001_D && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15002_d && P_1.Count == 0)
		{
			Method15346_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15002_d && P_1.Count == 1)
		{
			Method15347_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15003_E && P_1.Count == 1)
		{
			Method15348_A(VariantUtils.ConvertTo<GameRoot.Screen>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15004_e && P_1.Count == 1)
		{
			Method15349_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15005_F && P_1.Count == 0)
		{
			Method15350_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15006_f && P_1.Count == 0)
		{
			Method15351_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15007_G && P_1.Count == 1)
		{
			Method15352_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15008_g && P_1.Count == 0)
		{
			Method15353_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15009_H && P_1.Count == 0)
		{
			Method15354_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15010_h && P_1.Count == 0)
		{
			Method15355_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15011_I && P_1.Count == 1)
		{
			Method15360_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15012_i && P_1.Count == 1)
		{
			Method15361_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15013_J && P_1.Count == 1)
		{
			Method15362_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15014_j && P_1.Count == 1)
		{
			Method15363_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15015_K && P_1.Count == 0)
		{
			Method15364_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1658_a.field15016_k && P_1.Count == 0)
		{
			Method15366_F();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15369_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1658_a.field14995_A && P_1.Count == 1)
		{
			Method15335_A(VariantUtils.ConvertTo<GameRoot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1658_a.field14995_A)
		{
			return true;
		}
		if (method == Type1658_a.field14996_a)
		{
			return true;
		}
		if (method == Type1658_a.field14997_B)
		{
			return true;
		}
		if (method == Type1658_a.field14998_b)
		{
			return true;
		}
		if (method == Type1658_a.field14999_C)
		{
			return true;
		}
		if (method == Type1658_a.field15000_c)
		{
			return true;
		}
		if (method == Type1658_a.field15001_D)
		{
			return true;
		}
		if (method == Type1658_a.field15002_d)
		{
			return true;
		}
		if (method == Type1658_a.field15003_E)
		{
			return true;
		}
		if (method == Type1658_a.field15004_e)
		{
			return true;
		}
		if (method == Type1658_a.field15005_F)
		{
			return true;
		}
		if (method == Type1658_a.field15006_f)
		{
			return true;
		}
		if (method == Type1658_a.field15007_G)
		{
			return true;
		}
		if (method == Type1658_a.field15008_g)
		{
			return true;
		}
		if (method == Type1658_a.field15009_H)
		{
			return true;
		}
		if (method == Type1658_a.field15010_h)
		{
			return true;
		}
		if (method == Type1658_a.field15011_I)
		{
			return true;
		}
		if (method == Type1658_a.field15012_i)
		{
			return true;
		}
		if (method == Type1658_a.field15013_J)
		{
			return true;
		}
		if (method == Type1658_a.field15014_j)
		{
			return true;
		}
		if (method == Type1658_a.field15015_K)
		{
			return true;
		}
		if (method == Type1658_a.field15016_k)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1659_B.field15019_B)
		{
			field14975_A = VariantUtils.ConvertTo<Type1665_b>(in value);
			return true;
		}
		if (name == Type1659_B.field15020_b)
		{
			field14977_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1659_B.field15021_C)
		{
			field14978_a = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1659_B.field15022_c)
		{
			field14979_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1659_B.field15023_D)
		{
			field14980_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1659_B.field15017_A)
		{
			value = VariantUtils.CreateFrom<string>(CurrentId);
			return true;
		}
		if (name == Type1659_B.field15018_a)
		{
			value = VariantUtils.CreateFrom<int>(Pending);
			return true;
		}
		if (name == Type1659_B.field15019_B)
		{
			value = VariantUtils.CreateFrom(in field14975_A);
			return true;
		}
		if (name == Type1659_B.field15020_b)
		{
			value = VariantUtils.CreateFrom(in field14977_A);
			return true;
		}
		if (name == Type1659_B.field15021_C)
		{
			value = VariantUtils.CreateFrom(in field14978_a);
			return true;
		}
		if (name == Type1659_B.field15022_c)
		{
			value = VariantUtils.CreateFrom(in field14979_a);
			return true;
		}
		if (name == Type1659_B.field15023_D)
		{
			value = VariantUtils.CreateFrom(in field14980_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1659_B.field15019_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1659_B.field15020_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1659_B.field15021_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1659_B.field15022_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1659_B.field15023_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1659_B.field15017_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1659_B.field15018_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1659_B.field15019_B, Variant.From(in field14975_A));
		P_0.AddProperty(Type1659_B.field15020_b, Variant.From(in field14977_A));
		P_0.AddProperty(Type1659_B.field15021_C, Variant.From(in field14978_a));
		P_0.AddProperty(Type1659_B.field15022_c, Variant.From(in field14979_a));
		P_0.AddProperty(Type1659_B.field15023_D, Variant.From(in field14980_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1659_B.field15019_B, out var value))
		{
			field14975_A = value.As<Type1665_b>();
		}
		if (P_0.TryGetProperty(Type1659_B.field15020_b, out var value2))
		{
			field14977_A = value2.As<double>();
		}
		if (P_0.TryGetProperty(Type1659_B.field15021_C, out var value3))
		{
			field14978_a = value3.As<double>();
		}
		if (P_0.TryGetProperty(Type1659_B.field15022_c, out var value4))
		{
			field14979_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1659_B.field15023_D, out var value5))
		{
			field14980_B = value5.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method15378_f()
	{
		field14979_a = false;
		Method15339_A("welcome");
		Method15351_c();
	}
}
