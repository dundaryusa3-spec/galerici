using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_L;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_k;

[ScriptPath("res://src/UI/Menus/HowToPlayPanel.cs")]
public class HowToPlayPanel : Type1422_Q
{
	private sealed class Type1514_A
	{
		public string field14366_A;

		public string[] field14367_A = Array.Empty<string>();

		public (string[] Keys, string Text)[] field14368_A;

		public string field14369_a;
	}

	public class Type1515_a : Type1423_A
	{
		public static readonly StringName field14370_A = "Build";

		public static readonly StringName field14371_a = "Go";

		public static readonly StringName field14372_B = "ShowPage";

		public static readonly StringName field14373_b = "PointRow";

		public static readonly StringName field14374_C = "KeyRow";

		public static readonly StringName field14375_c = "_UnhandledKeyInput";
	}

	public class Type1516_B : Type1424_a
	{
		public static readonly StringName field14376_A = "Page";

		public static readonly StringName field14377_a = "_page";

		public static readonly StringName field14378_B = "_art";

		public static readonly StringName field14379_b = "_title";

		public static readonly StringName field14380_C = "_counter";

		public static readonly StringName field14381_c = "_tipText";

		public static readonly StringName field14382_D = "_list";

		public static readonly StringName field14383_d = "_textCol";

		public static readonly StringName field14384_E = "_dots";

		public static readonly StringName field14385_e = "_prev";

		public static readonly StringName field14386_F = "_next";
	}

	public class Type1517_b : Type1425_B
	{
	}

	private static readonly Type1514_A[] field14353_A = new Type1514_A[7]
	{
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Layani Pelanggan"),
			field14367_A = new string[3]
			{
				Type870_c.Method6860_d("Pelanggan datang membawa barang rusak dan antre di konter. Klik konter untuk melayani sebelum kesabarannya habis."),
				Type870_c.Method6860_d("Dengarkan keluhannya, lalu tentukan ongkos servis: Murah, Wajar, atau Mahal."),
				Type870_c.Method6860_d("Harga murah bikin pelanggan senang dan reputasi cepat naik. Harga mahal untungnya besar, tapi bisa ditawar atau ditolak.")
			},
			field14369_a = Type870_c.Method6860_d("Rak antrian penuh? Lebih baik menolak dengan sopan daripada pelanggan menunggu terlalu lama.")
		},
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Antrian Servis & Meja Kerja"),
			field14367_A = new string[3]
			{
				Type870_c.Method6860_d("Setiap servisan yang diterima mendapat nota bernomor dan disimpan di rak antrian."),
				Type870_c.Method6860_d("Pergi ke meja kerja, pilih nota yang mau dikerjakan, lalu mulai memperbaiki."),
				Type870_c.Method6860_d("Dahulukan barang berlabel DITUNGGU. Pemiliknya menunggu di kursi dan bisa pulang kalau terlalu lama.")
			},
			field14369_a = Type870_c.Method6860_d("Pekerjaan boleh ditunda. Kemajuan servis tersimpan dan bisa dilanjutkan nanti.")
		},
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Minigame Reparasi"),
			field14367_A = new string[3]
			{
				Type870_c.Method6860_d("Setiap servis terdiri dari beberapa langkah: buka sekrup, lacak kerusakan, solder, pasang part baru, dan lainnya."),
				Type870_c.Method6860_d("Pilih alat yang diminta nota, lalu ikuti petunjuknya. Jaga jarum di zona hijau dan tekan tombol tepat waktu."),
				Type870_c.Method6860_d("Nilai tiap langkah menentukan kualitas servis, dari LUMAYAN sampai SEMPURNA!")
			},
			field14369_a = Type870_c.Method6860_d("Hasil servis SEMPURNA sering diberi tip oleh pelanggan.")
		},
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Part & Upgrade"),
			field14367_A = new string[4]
			{
				Type870_c.Method6860_d("Beberapa perbaikan butuh part pengganti dari Laci Part: baterai, layar, sekring, sampai timah solder."),
				Type870_c.Method6860_d("Isi ulang stok lewat Lapak POS di komputer konter. Kalau kehabisan di tengah servis, kurir kilat bisa mengantar, tapi harganya lebih mahal."),
				Type870_c.Method6860_d("Pakai keuntungan untuk membeli alat yang lebih baik, perabot toko, dan merekrut kasir atau asisten."),
				Type870_c.Method6860_d("Lapak POS punya modul di menu Upgrade: Stok Pintar, Absensi (karyawan tidak lagi telat), dan Transaksi (QRIS dan paket data).")
			},
			field14369_a = Type870_c.Method6860_d("Upgrade alat membuat zona hijau di minigame lebih lebar.")
		},
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Reputasi & Level"),
			field14367_A = new string[3]
			{
				Type870_c.Method6860_d("Saat barang diambil, pelanggan membayar dan memberi 1 sampai 5 bintang sesuai kualitas, harga, dan ketepatan waktu."),
				Type870_c.Method6860_d("Bintang menaikkan reputasi. Makin tinggi reputasi, makin ramai pelanggan yang datang."),
				Type870_c.Method6860_d("Setiap servis memberi XP. Naik level membuka jenis barang baru dan upgrade baru.")
			},
			field14369_a = Type870_c.Method6860_d("Tiap sore ada biaya sewa dan listrik. Jaga supaya kas toko tidak minus terlalu dalam!")
		},
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Lantai Atas & Restorasi"),
			field14367_A = new string[5]
			{
				Type870_c.Method6860_d("Di level tertinggi, toko bisa direnovasi: tangga di ruang bengkel menuju kamar Mas Raka dan ruang kerja di lantai atas."),
				Type870_c.Method6860_d("Beli Meja Proyek di menu Upgrade, tab Ekspansi. Sejak itu pak loak mampir tiap beberapa hari membawa barang lawas: luarnya terlihat, kerusakannya tidak."),
				Type870_c.Method6860_d("Rongsokan dikerjakan di Meja Proyek tanpa tenggat. Tiap perbaikan diikuti Tes Nyala, yang memunculkan kerusakan berikutnya."),
				Type870_c.Method6860_d("Part lawas menjaga Keaslian, part baru memotongnya. Barang yang jadi dipajang dan bisa dinyalakan."),
				Type870_c.Method6860_d("Pak loak membeli barang jadi separuh nilainya. Nilai penuh dibayar kolektor Klub Antika (keanggotaannya di tab Ekspansi): mereka naik melihat rak pajangmu, mencari barang dengan syarat tertentu, dan bisa memesan.")
			},
			field14369_a = Type870_c.Method6860_d("Jam tutup dan ada proyek di atas? Pilih Naik ke Atas: kerja sampai 22:00, tanpa Capek besoknya.")
		},
		new Type1514_A
		{
			field14366_A = Type870_c.Method6860_d("Kontrol & Tombol Pintas"),
			field14368_A = new(string[], string)[7]
			{
				(new string[1] { Type870_c.Method6860_d("Klik Kiri") }, Type870_c.Method6860_d("Jalan, pilih, dan pakai alat")),
				(new string[1] { Type870_c.Method6860_d("Spasi") }, Type870_c.Method6860_d("Jeda atau lanjutkan waktu")),
				(new string[3] { "1", "2", "3" }, Type870_c.Method6860_d("Kecepatan waktu di toko")),
				(new string[3] { "1", "-", "6" }, Type870_c.Method6860_d("Pilih alat di meja kerja")),
				(new string[4] { "W", "A", "S", "D" }, Type870_c.Method6860_d("Tombol aksi saat minigame")),
				(new string[1] { "Esc" }, Type870_c.Method6860_d("Menu jeda, atau tutup panel")),
				(new string[1] { "F11" }, Type870_c.Method6860_d("Layar penuh"))
			},
			field14369_a = Type870_c.Method6860_d("Semua bisa dimainkan hanya dengan mouse.")
		}
	};

	private static readonly Type1514_A field14354_A = new Type1514_A
	{
		field14366_A = Type870_c.Method6860_d("Kontrol Sentuh"),
		field14368_A = new(string[], string)[5]
		{
			(new string[1] { Type870_c.Method6860_d("Ketuk") }, Type870_c.Method6860_d("Jalan, pilih, dan pakai alat")),
			(new string[1] { Type870_c.Method6860_d("Seret") }, Type870_c.Method6860_d("Geser pandangan toko")),
			(new string[1] { Type870_c.Method6860_d("Cubit") }, Type870_c.Method6860_d("Perbesar atau perkecil pandangan")),
			(new string[1] { Type870_c.Method6860_d("Tahan") }, Type870_c.Method6860_d("Alat yang harus ditahan saat minigame")),
			(new string[1] { Type870_c.Method6860_d("Kembali") }, Type870_c.Method6860_d("Menu jeda, atau tutup panel"))
		},
		field14369_a = Type870_c.Method6860_d("Jeda, kecepatan waktu, dan menu ada di tombol kiri atas layar.")
	};

	private static readonly HashSet<string> field14355_A = new HashSet<string> { "Klik Kiri", "Spasi", "Ketuk", "Seret", "Cubit", "Tahan", "Kembali" };

	private int field14356_A;

	private Type1522_W field14357_A;

	private Label field14358_A;

	private Label field14359_a;

	private Label field14360_B;

	private VBoxContainer field14361_A;

	private Control field14362_A;

	private Type1609_o field14363_A;

	private Type1446_h field14364_A;

	private Type1446_h field14365_a;

	public static int PageCount => field14353_A.Length;

	public int Page => field14356_A;

	private static Type1514_A Method14539_A(int P_0)
	{
		if (!Type976_p.IsMobile || P_0 != field14353_A.Length - 1)
		{
			return field14353_A[P_0];
		}
		return field14354_A;
	}

	public HowToPlayPanel()
	{
		field13976_A = 1280f;
	}

	public HowToPlayPanel(int P_0)
		: this()
	{
		field14356_A = Mathf.Clamp(P_0, 0, field14353_A.Length - 1);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1613_A.Method15101_A(Type870_c.Method6855_b("CARA BERMAIN"), null, base.Method14116_C);
		field14359_a = Type1419_p.Method14071_A("", 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field14359_a.SizeFlagsVertical = SizeFlags.ShrinkEnd;
		hBoxContainer.AddChild(Type1419_p.Method14079_A(field14359_a, 0, 0, 0, 8), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.MoveChild(hBoxContainer.GetChild(hBoxContainer.GetChildCount() - 1), 1);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(44);
		field14357_A = new Type1522_W
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer2.AddChild(field14357_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(14);
		vBoxContainer.CustomMinimumSize = new Vector2(620f, 476f);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field14362_A = vBoxContainer;
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
		field14358_A = Type1419_p.Method14071_A("", 44, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer2.AddChild(field14358_A, forceReadableName: false, InternalMode.Disabled);
		ColorRect node = new ColorRect
		{
			Color = Type1419_p.field13943_E,
			CustomMinimumSize = new Vector2(96f, 7f),
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin,
			MouseFilter = MouseFilterEnum.Ignore
		};
		vBoxContainer2.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field14361_A = Type1419_p.Method14078_a(14);
		vBoxContainer.AddChild(Type1419_p.Method14079_A(field14361_A, 0, 6, 0, 0), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.8f), 10, 14);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		hBoxContainer3.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Bolt,
			field14190_A = Type1419_p.field13944_e,
			field14191_A = 28f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field14360_B = Type1419_p.Method14073_A("", 23, Type1419_p.field13940_c, true);
		field14360_B.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field14360_B.CustomMinimumSize = new Vector2(500f, 0f);
		hBoxContainer3.AddChild(field14360_B, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14079_A(hBoxContainer2, 6, 8, 6, 10), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(16);
		field14364_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Sebelumnya"), BtnStyle.Cream, 26, delegate
		{
			Method14545_a(-1);
		});
		field14364_A.field14069_A = null;
		field14364_A.CustomMinimumSize = new Vector2(210f, 0f);
		hBoxContainer4.AddChild(field14364_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
		field14363_A = new Type1609_o
		{
			field14772_A = field14353_A.Length
		};
		field14363_A.A(delegate(int num)
		{
			Method14546_A(num, true);
		});
		hBoxContainer4.AddChild(field14363_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
		field14365_a = Type1419_p.Method14075_A(Type870_c.Method6855_b("Berikutnya"), BtnStyle.Yellow, 26, delegate
		{
			Method14545_a(1);
		});
		field14365_a.field14069_A = null;
		field14365_a.CustomMinimumSize = new Vector2(210f, 0f);
		hBoxContainer4.AddChild(field14365_a, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		Method14546_A(field14356_A, false);
	}

	public void Method14545_a(int P_0)
	{
		int num = field14356_A + P_0;
		if (num >= field14353_A.Length)
		{
			Method14116_C();
		}
		else if (num >= 0)
		{
			Method14546_A(num, true);
		}
	}

	public void Method14546_A(int P_0, bool P_1)
	{
		P_0 = Mathf.Clamp(P_0, 0, field14353_A.Length - 1);
		field14356_A = P_0;
		Type1514_A type1514_A = Method14539_A(P_0);
		field14359_a.Text = $"{P_0 + 1} / {field14353_A.Length}";
		field14358_A.Text = Type870_c.Method6855_b(type1514_A.field14366_A);
		field14361_A.Method10165_a();
		if (type1514_A.field14368_A != null)
		{
			field14361_A.AddThemeConstantOverride("separation", 4);
			(string[], string)[] field14368_A = type1514_A.field14368_A;
			for (int i = 0; i < field14368_A.Length; i++)
			{
				var (array, text) = field14368_A[i];
				field14361_A.AddChild(Method14548_A(array, Type870_c.Method6855_b(text)), forceReadableName: false, InternalMode.Disabled);
			}
		}
		else
		{
			field14361_A.AddThemeConstantOverride("separation", 16);
			for (int j = 0; j < type1514_A.field14367_A.Length; j++)
			{
				field14361_A.AddChild(Method14547_A(j + 1, Type870_c.Method6855_b(type1514_A.field14367_A[j])), forceReadableName: false, InternalMode.Disabled);
			}
		}
		field14360_B.Text = Type870_c.Method6855_b(type1514_A.field14369_a ?? "");
		field14363_A.Current = P_0;
		field14364_A.Disabled = P_0 == 0;
		field14365_a.Text = ((P_0 == field14353_A.Length - 1) ? Type870_c.Method6855_b("Mengerti!") : Type870_c.Method6855_b("Berikutnya"));
		field14357_A.Method14586_A(P_0, P_1);
		if (P_1)
		{
			Type841_x.Audio?.Method561_A("paper_rustle", -7f);
			field14362_A.Modulate = new Color(1f, 1f, 1f, 0f);
			field14362_A.CreateTween().TweenProperty(field14362_A, "modulate:a", 1f, 0.23999999463558197);
		}
	}

	private static Control Method14547_A(int P_0, string P_1)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type1518_v
		{
			field14387_A = P_0,
			SizeFlagsVertical = SizeFlags.ShrinkBegin
		}, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_1, 25, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(520f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private static Control Method14548_A(string[] P_0, string P_1)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(6);
		hBoxContainer2.CustomMinimumSize = new Vector2(218f, 0f);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		foreach (string text in P_0)
		{
			if (text == "-")
			{
				hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("s.d."), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				continue;
			}
			hBoxContainer2.AddChild(new Type1588_z
			{
				field14690_A = (field14355_A.Contains(text) ? Type870_c.Method6855_b(text) : text),
				field14694_A = 38f,
				field14693_A = 20
			}, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		if (!(P_0 is InputEventKey { Pressed: not false } inputEventKey) || !Method14114_b() || !IsInsideTree())
		{
			return;
		}
		Key keycode = inputEventKey.Keycode;
		if (keycode <= Key.A)
		{
			if (keycode != Key.Space)
			{
				if (keycode != Key.A)
				{
					return;
				}
				goto IL_0084;
			}
		}
		else
		{
			if (keycode == Key.D)
			{
				goto IL_008d;
			}
			if ((ulong)(keycode - 4194309) > 1uL)
			{
				Key num = keycode - 4194319;
				if ((ulong)num > 5uL)
				{
					return;
				}
				switch (num)
				{
				default:
					return;
				case Key.None:
				case (Key)4L:
					break;
				case (Key)2L:
				case (Key)5L:
					goto IL_008d;
				case (Key)1L:
				case (Key)3L:
					return;
				}
				goto IL_0084;
			}
		}
		if (!inputEventKey.Echo)
		{
			Method14545_a(1);
			goto IL_00b9;
		}
		return;
		IL_00b9:
		GetViewport().SetInputAsHandled();
		return;
		IL_0084:
		Method14545_a(-1);
		goto IL_00b9;
		IL_008d:
		if (field14356_A < field14353_A.Length - 1)
		{
			Method14545_a(1);
		}
		goto IL_00b9;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1515_a.field14370_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1515_a.field14371_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1515_a.field14372_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1515_a.field14373_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "number", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1515_a.field14374_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.PackedStringArray, "keys", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1515_a.field14375_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1515_a.field14370_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1515_a.field14371_a && P_1.Count == 1)
		{
			Method14545_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1515_a.field14372_B && P_1.Count == 2)
		{
			Method14546_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1515_a.field14373_b && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14547_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1515_a.field14374_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14548_A(VariantUtils.ConvertTo<string[]>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1515_a.field14375_c && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14552_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1515_a.field14373_b && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14547_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1515_a.field14374_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14548_A(VariantUtils.ConvertTo<string[]>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1515_a.field14370_A)
		{
			return true;
		}
		if (method == Type1515_a.field14371_a)
		{
			return true;
		}
		if (method == Type1515_a.field14372_B)
		{
			return true;
		}
		if (method == Type1515_a.field14373_b)
		{
			return true;
		}
		if (method == Type1515_a.field14374_C)
		{
			return true;
		}
		if (method == Type1515_a.field14375_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1516_B.field14377_a)
		{
			field14356_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1516_B.field14378_B)
		{
			field14357_A = VariantUtils.ConvertTo<Type1522_W>(in value);
			return true;
		}
		if (name == Type1516_B.field14379_b)
		{
			field14358_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1516_B.field14380_C)
		{
			field14359_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1516_B.field14381_c)
		{
			field14360_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1516_B.field14382_D)
		{
			field14361_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1516_B.field14383_d)
		{
			field14362_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1516_B.field14384_E)
		{
			field14363_A = VariantUtils.ConvertTo<Type1609_o>(in value);
			return true;
		}
		if (name == Type1516_B.field14385_e)
		{
			field14364_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1516_B.field14386_F)
		{
			field14365_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1516_B.field14376_A)
		{
			value = VariantUtils.CreateFrom<int>(Page);
			return true;
		}
		if (name == Type1516_B.field14377_a)
		{
			value = VariantUtils.CreateFrom(in field14356_A);
			return true;
		}
		if (name == Type1516_B.field14378_B)
		{
			value = VariantUtils.CreateFrom(in field14357_A);
			return true;
		}
		if (name == Type1516_B.field14379_b)
		{
			value = VariantUtils.CreateFrom(in field14358_A);
			return true;
		}
		if (name == Type1516_B.field14380_C)
		{
			value = VariantUtils.CreateFrom(in field14359_a);
			return true;
		}
		if (name == Type1516_B.field14381_c)
		{
			value = VariantUtils.CreateFrom(in field14360_B);
			return true;
		}
		if (name == Type1516_B.field14382_D)
		{
			value = VariantUtils.CreateFrom(in field14361_A);
			return true;
		}
		if (name == Type1516_B.field14383_d)
		{
			value = VariantUtils.CreateFrom(in field14362_A);
			return true;
		}
		if (name == Type1516_B.field14384_E)
		{
			value = VariantUtils.CreateFrom(in field14363_A);
			return true;
		}
		if (name == Type1516_B.field14385_e)
		{
			value = VariantUtils.CreateFrom(in field14364_A);
			return true;
		}
		if (name == Type1516_B.field14386_F)
		{
			value = VariantUtils.CreateFrom(in field14365_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1516_B.field14377_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14378_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14379_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14380_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14381_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14382_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14383_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14384_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14385_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1516_B.field14386_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1516_B.field14376_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1516_B.field14377_a, Variant.From(in field14356_A));
		P_0.AddProperty(Type1516_B.field14378_B, Variant.From(in field14357_A));
		P_0.AddProperty(Type1516_B.field14379_b, Variant.From(in field14358_A));
		P_0.AddProperty(Type1516_B.field14380_C, Variant.From(in field14359_a));
		P_0.AddProperty(Type1516_B.field14381_c, Variant.From(in field14360_B));
		P_0.AddProperty(Type1516_B.field14382_D, Variant.From(in field14361_A));
		P_0.AddProperty(Type1516_B.field14383_d, Variant.From(in field14362_A));
		P_0.AddProperty(Type1516_B.field14384_E, Variant.From(in field14363_A));
		P_0.AddProperty(Type1516_B.field14385_e, Variant.From(in field14364_A));
		P_0.AddProperty(Type1516_B.field14386_F, Variant.From(in field14365_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1516_B.field14377_a, out var value))
		{
			field14356_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14378_B, out var value2))
		{
			field14357_A = value2.As<Type1522_W>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14379_b, out var value3))
		{
			field14358_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14380_C, out var value4))
		{
			field14359_a = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14381_c, out var value5))
		{
			field14360_B = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14382_D, out var value6))
		{
			field14361_A = value6.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14383_d, out var value7))
		{
			field14362_A = value7.As<Control>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14384_E, out var value8))
		{
			field14363_A = value8.As<Type1609_o>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14385_e, out var value9))
		{
			field14364_A = value9.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1516_B.field14386_F, out var value10))
		{
			field14365_a = value10.As<Type1446_h>();
		}
	}

	[CompilerGenerated]
	private void Method14560_a()
	{
		Method14545_a(-1);
	}

	[CompilerGenerated]
	private void Method14561_B(int P_0)
	{
		Method14546_A(P_0, true);
	}

	[CompilerGenerated]
	private void Method14562_B()
	{
		Method14545_a(1);
	}
}
