using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_M;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/ReceptionDialog.cs")]
public class ReceptionDialog : Type2110_U
{
	public class Type1968_A : Type2111_A
	{
		public static readonly StringName field16824_A = "PriceCard";

		public static readonly StringName field16825_a = "_Ready";

		public static readonly StringName field16826_B = "Build";

		public static readonly StringName field16827_b = "BuildRushBanner";

		public static readonly StringName field16828_C = "SetRush";

		public static readonly StringName field16829_c = "Fact";

		public static readonly StringName field16830_D = "BuildToolBanner";

		public static readonly StringName field16831_d = "BuildPcBanner";

		public static readonly StringName field16832_E = "BuildFullBanner";

		public static readonly StringName field16833_e = "Choose";

		public static readonly StringName field16834_F = "Reject";

		public static readonly StringName field16835_f = "ShowQueueFull";

		public static readonly StringName field16836_G = "LockAll";

		public static readonly StringName field16837_g = "Stamp";

		public static readonly StringName field16838_H = "_UnhandledKeyInput";

		public static readonly StringName field16839_h = "OnClosed";
	}

	public class Type1969_a : Type2112_a
	{
		public static readonly StringName field16840_A = "ToolBanner";

		public static readonly StringName field16841_a = "RejectButton";

		public static readonly StringName field16842_B = "Decided";

		public static readonly StringName field16843_b = "RushToggle";

		public static readonly StringName field16844_C = "PcBanner";

		public static readonly StringName field16845_c = "_decided";

		public static readonly StringName field16846_D = "_locked";

		public static readonly StringName field16847_d = "_photo";

		public static readonly StringName field16848_E = "_bubble";

		public static readonly StringName field16849_e = "_cards";

		public static readonly StringName field16850_F = "_status";

		public static readonly StringName field16851_f = "_overlay";

		public static readonly StringName field16852_G = "_priceRow";

		public static readonly StringName field16853_g = "_reject";

		public static readonly StringName field16854_H = "_fullBanner";

		public static readonly StringName field16855_h = "_rush";

		public static readonly StringName field16856_I = "_rushToggle";

		public static readonly StringName field16857_i = "_rushText";

		public static readonly StringName field16858_J = "_rushBanner";
	}

	public class Type1970_B : Type2113_B
	{
	}

	private readonly Type1279_k field16806_A;

	private Type1280_L field16807_A;

	private bool field16808_A;

	private bool field16809_a;

	private Type1959_o field16810_A;

	private Type2092_W field16811_A;

	private readonly Type1972_o[] field16812_A = new Type1972_o[3];

	private Label field16813_A;

	private Control field16814_A;

	private Control field16815_a;

	private Type1446_h field16816_A;

	private Control field16817_B;

	[CompilerGenerated]
	private Control field16818_b;

	private bool field16819_B;

	private Type1446_h field16820_a;

	private Label field16821_a;

	private PanelContainer field16822_A;

	[CompilerGenerated]
	private Control field16823_C;

	public Control ToolBanner
	{
		[CompilerGenerated]
		get
		{
			return field16818_b;
		}
		[CompilerGenerated]
		private set
		{
			field16818_b = value;
		}
	}

	public Type1446_h RejectButton => field16816_A;

	public bool Decided => field16808_A;

	public Type1446_h RushToggle => field16820_a;

	public Control PcBanner
	{
		[CompilerGenerated]
		get
		{
			return field16823_C;
		}
		[CompilerGenerated]
		private set
		{
			field16823_C = value;
		}
	}

	public Control Method17355_A(PriceTier P_0)
	{
		return field16812_A[(int)P_0];
	}

	public ReceptionDialog(Type1279_k P_0)
	{
		field16806_A = P_0;
		field13976_A = 1240f;
		field13974_a = true;
		field13979_A = "paper_rustle";
	}

	public override void _Ready()
	{
		base._Ready();
		field16814_A = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field16814_A);
		AddChild(field16814_A, forceReadableName: false, InternalMode.Disabled);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		field16807_A = Type841_x.Sim?.Method12220_o(field16806_A);
		if (field16807_A == null)
		{
			field16808_A = true;
			P_0.AddChild(Method14115_A(Type870_c.Method6855_b("KONTER")), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Pelanggan sudah tidak ada di konter."), 28, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		Type863_A field12723_A = field16807_A.field12723_A;
		P_0.AddThemeConstantOverride("separation", 12);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16810_A = new Type1959_o(field16806_A.Profile, new Vector2(248f, 272f))
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer.AddChild(field16810_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(12);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.AddChild(Type2049_R.Method17864_A(Type870_c.Method6855_b("Pelanggan di konter"), 18, Type1419_p.field13941_D), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(field16806_A.NameText, 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(field16807_A.field12729_a ? Type2049_R.Method17855_A(field16807_A.field12730_A ?? Type870_c.Method6855_b("Ditunggu di toko"), Type1419_p.field13947_G, Type1419_p.field13955_K, 22, Type1472_V.Kind.Person) : Type2049_R.Method17855_A(field16807_A.field12730_A ?? Type870_c.Method6855_b("Diambil nanti"), Type1419_p.field13951_I, Type1419_p.field13956_k, 22, Type1472_V.Kind.Clock), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field16811_A = new Type2092_W
		{
			field17442_A = 28,
			CustomMinimumSize = new Vector2(0f, 124f),
			field17443_A = 44f
		};
		vBoxContainer.AddChild(field16811_A, forceReadableName: false, InternalMode.Disabled);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13936_a
		};
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(16);
		hBoxContainer3.AddChild(new Type2058_S(field12723_A.Device, 84f, true), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(4);
		vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(field12723_A.Device?.Name) ?? Type870_c.Method6855_b("Perangkat"), 30, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(18);
		if (field16807_A.field12742_A != null)
		{
			hBoxContainer4.AddChild(Method17363_A(Type1472_V.Kind.Coin, Type870_c.Method6859_A("Budget komponen {0}", Type1077_y.Method10139_A(field16807_A.field12742_A.Budget))), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(Method17363_A(Type1472_V.Kind.Money, Type870_c.Method6859_A("Uang muka {0}", Type1077_y.Method10139_A(field16807_A.field12743_B))), forceReadableName: false, InternalMode.Disabled);
			if (field16807_A.field12742_A.Brand != null)
			{
				hBoxContainer4.AddChild(Method17363_A(Type1472_V.Kind.Star, Type870_c.Method6859_A("Harus {0}", field16807_A.field12742_A.Brand)), forceReadableName: false, InternalMode.Disabled);
			}
		}
		else
		{
			HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(8);
			hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kesulitan"), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer5.AddChild(new Type2079_u
			{
				field17368_a = (field12723_A.Fault?.Difficulty ?? 1),
				field17369_A = 18f
			}, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(Method17363_A(Type1472_V.Kind.Clock, Type870_c.Method6859_A("± {0}", Type1077_y.Method10144_a(field12723_A.Fault?.WorkMinutes ?? 30))), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(Method17363_A(Type1472_V.Kind.Box, field16807_A.field12728_A ? Type870_c.Method6855_b("Modal part belum tahu") : ((field16807_A.field12727_A > 0) ? Type870_c.Method6859_A("Modal part ± {0}", Type1077_y.Method10139_A(field16807_A.field12727_A)) : Type870_c.Method6855_b("Tanpa part"))), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer3.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		type2088_v.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer6 = Type1419_p.Method14077_A(12);
		hBoxContainer6.AddChild(Type2049_R.Method17864_A((field16807_A.field12742_A != null) ? Type870_c.Method6855_b("Tawarkan jasa rakit") : Type870_c.Method6855_b("Tawarkan harga"), 22), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer6.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer6.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Raut wajah menunjukkan reaksi pelanggan terhadap harga"), 20, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer6, forceReadableName: false, InternalMode.Disabled);
		field16817_B = Method17368_C();
		field16817_B.Visible = false;
		P_0.AddChild(field16817_B, forceReadableName: false, InternalMode.Disabled);
		if (field16807_A.field12735_C && !field16807_A.field12733_B)
		{
			P_0.AddChild(Method17361_a(), forceReadableName: false, InternalMode.Disabled);
		}
		if (field16807_A.field12739_A != null && !field16807_A.field12733_B)
		{
			Control node = (ToolBanner = Method17364_B());
			P_0.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		}
		else if (field16807_A.field12742_A != null)
		{
			Control node = (PcBanner = Method17367_b());
			P_0.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer7 = (HBoxContainer)(field16815_a = Type1419_p.Method14077_A(18));
		for (int i = 0; i < 3; i++)
		{
			PriceTier field16859_A = (PriceTier)i;
			Type1972_o type1972_o = new Type1972_o(field16859_A, field16807_A.field12724_A[i], field16807_A.field12726_a[i], field16807_A.field12725_A[i])
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill
			};
			type1972_o.A(delegate
			{
				Method17369_a(field16859_A);
			});
			field16812_A[i] = type1972_o;
			hBoxContainer7.AddChild(type1972_o, forceReadableName: false, InternalMode.Disabled);
			if (!field16807_A.field12733_B)
			{
				Type1419_p.Method14085_A(type1972_o, 0.12f + 0.06f * (float)i, 0.9f, 0.24f);
			}
		}
		P_0.AddChild(hBoxContainer7, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer8 = Type1419_p.Method14077_A(16);
		field16813_A = Type1419_p.Method14073_A(Type870_c.Method6855_b("Pilih harga dengan klik kartu atau tombol [1] [2] [3]."), 22, Type1419_p.field13940_c);
		field16813_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field16813_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field16813_A.CustomMinimumSize = new Vector2(300f, 0f);
		hBoxContainer8.AddChild(field16813_A, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti Dulu"), BtnStyle.Cream, 26, base.Method14116_C);
		type1446_h.TooltipText = Type870_c.Method6855_b("Tutup tanpa memutuskan, pelanggan tetap menunggu di konter [Esc]");
		type1446_h.Name = "Later";
		hBoxContainer8.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		field16816_A = Type1419_p.Method14075_A(Type870_c.Method6861_a("konter", "Tolak"), BtnStyle.Red, 26, Method17370_c);
		field16816_A.field14069_A = "ui_cancel";
		field16816_A.TooltipText = Type870_c.Method6855_b("Minta maaf, servisan ini tidak diterima");
		if (field16807_A.field12739_A != null)
		{
			field16816_A.Text = Type870_c.Method6855_b("Tolak: Alat Belum Ada");
			field16816_A.TooltipText = Type870_c.Method6855_b("Bilang terus terang alatnya belum ada. Nama toko tidak turun.");
		}
		hBoxContainer8.AddChild(field16816_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer8, forceReadableName: false, InternalMode.Disabled);
		string text = "";
		if (field16807_A.field12735_C)
		{
			text = " " + Type870_c.Method6855_b(Type1270_I.field12626_d[field16806_A.Id % Type1270_I.field12626_d.Length]).Replace("{jam}", Type1077_y.Method10143_A(field16807_A.field12736_A));
		}
		field16811_A.Method18060_A(field16807_A.field12731_a + " " + ((field16807_A.field12723_A != null) ? Type1218_G.Method12066_h(field16807_A.field12723_A) : Type870_c.Method6855_b(field16807_A.field12732_B)) + text);
		Type841_x.Audio?.Method585_A(field16806_A.Profile?.Voice, "explain", -4f);
		if (field16807_A.field12733_B)
		{
			Method17371_a(false);
		}
	}

	private Control Method17361_a()
	{
		field16822_A = new PanelContainer();
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Bolt,
			field14190_A = Type1419_p.field13950_h.Darkened(0.1f),
			field14191_A = 36f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field16821_a = Type1419_p.Method14073_A("", 23, Type1419_p.field13939_C, true);
		field16821_a.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field16821_a.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field16821_a.CustomMinimumSize = new Vector2(520f, 0f);
		hBoxContainer.AddChild(field16821_a, forceReadableName: false, InternalMode.Disabled);
		field16820_a = Type1419_p.Method14075_A("", BtnStyle.Cream, 24, delegate
		{
			Method17362_A(!field16819_B);
		});
		field16820_a.Name = "RushToggle";
		field16820_a.CustomMinimumSize = new Vector2(300f, 0f);
		field16820_a.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(field16820_a, forceReadableName: false, InternalMode.Disabled);
		field16822_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Method17362_A(false);
		return field16822_A;
	}

	private void Method17362_A(bool P_0)
	{
		if (!field16808_A && !(field16809_a && P_0))
		{
			field16819_B = P_0;
			int num = Mathf.RoundToInt(50f);
			int num2 = Mathf.RoundToInt(50f);
			string text = Type1077_y.Method10143_A(field16807_A.field12736_A);
			Color color = (P_0 ? Type1419_p.field13950_h : Type1419_p.field13941_D);
			StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(color, P_0 ? 0.16f : 0.1f), 10, 2, color);
			styleBoxFlat.SetContentMarginAll(12f);
			field16822_A.AddThemeStyleboxOverride("panel", styleBoxFlat);
			field16821_a.Text = (P_0 ? Type870_c.Method6859_A("SERVIS KILAT: dijanjikan selesai sebelum {0}. Bayaran +{1}%. Kalau telat, dibayar {2}% saja dan pelanggan kecewa.", text, num, 100 - num2) : Type870_c.Method6859_A("Dia minta KILAT: selesai sebelum {0} dengan bayaran +{1}%. Tanpa janji itu dia lebih gampang batal.", text, num));
			field16820_a.Text = (P_0 ? Type870_c.Method6855_b("Batal Janji Kilat") : Type870_c.Method6855_b("Sanggupi Kilat"));
			field16820_a.Style = ((!P_0) ? BtnStyle.Yellow : BtnStyle.Cream);
			for (int i = 0; i < 3; i++)
			{
				field16812_A[i]?.Method17393_A(P_0 ? field16807_A.field12737_B[i] : field16807_A.field12724_A[i], (P_0 ? field16807_A.field12737_B[i] : field16807_A.field12724_A[i]) - field16807_A.field12727_A);
			}
		}
	}

	private static Control Method17363_A(Type1472_V.Kind P_0, string P_1)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(6);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 20f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private Control Method17364_B()
	{
		PanelContainer panelContainer = new PanelContainer
		{
			Name = "ToolBanner"
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(Type1419_p.field13950_h, 0.14f), 10, 2, Type1419_p.field13950_h);
		styleBoxFlat.SetContentMarginAll(12f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Wrench,
			field14190_A = Type1419_p.field13950_h.Darkened(0.15f),
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		string text = Type870_c.Method6855_b(field16807_A.field12739_A.Name);
		int num = Mathf.Max(1, field16807_A.field12741_A - (Type841_x.State?.Day ?? 0));
		string text2 = ((field16807_A.field12742_A != null) ? Type870_c.Method6859_A("Pilih harga = pesanan diterima dan uang muka {0} masuk, tetapi PC baru bisa dirakit setelah alatnya dibeli; kalau {1} hari lagi alatnya belum ada, pesanan batal dan uang muka dikembalikan.", Type1077_y.Method10139_A(field16807_A.field12743_B), num) : Type870_c.Method6859_A("Pilih harga = barang dititip {0} hari di rak dan baru bisa dikerjakan setelah alatnya dibeli; kalau saat diambil alatnya belum ada, barang dibawa pulang dan pelanggan kecewa.", num));
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("BUTUH {0}: tokomu belum punya ({1}, menu Upgrade, tab Alat).", text.ToUpperInvariant(), Type1077_y.Method10139_A(field16807_A.field12740_a)) + " " + text2 + " " + Type870_c.Method6855_b("Atau tolak: nama toko tidak turun."), 22, Type1419_p.field13939_C, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(400f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private Control Method17367_b()
	{
		PanelContainer panelContainer = new PanelContainer
		{
			Name = "PcBanner"
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(Type1419_p.field13949_H, 0.12f), 10, 2, Type1419_p.field13949_H);
		styleBoxFlat.SetContentMarginAll(12f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Box,
			field14190_A = Type1419_p.field13949_H.Darkened(0.2f),
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		int num = Mathf.Max(1, field16807_A.field12741_A - (Type841_x.State?.Day ?? 0));
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("PESANAN RAKIT PC: harga di bawah adalah jasa rakit. Uang muka {0} dibayar sekarang; komponennya kamu rancang dan pesan di Toko Komponen (sampai {1} ditagihkan ke pelanggan, lebihnya ditanggung toko). PC dijanjikan {2} hari lagi.", Type1077_y.Method10139_A(field16807_A.field12743_B), Type1077_y.Method10139_A(field16807_A.field12742_A.Budget), num), 22, Type1419_p.field13939_C, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(400f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private Control Method17368_C()
	{
		PanelContainer panelContainer = new PanelContainer();
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(Type1419_p.field13947_G, 0.12f), 10, 2, Type1419_p.field13947_G);
		styleBoxFlat.SetContentMarginAll(12f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Warning,
			field14190_A = Type1419_p.field13950_h,
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		int num = Type841_x.Sim?.ActiveJobCount ?? 0;
		int num2 = Type841_x.Sim?.QueueCapacity ?? 0;
		string text = ((Type841_x.Sim != null && Type841_x.Sim.InKios && !Type841_x.Sim.LandBought) ? (" " + Type870_c.Method6855_b("Rak kios memang kecil: ruko sebelah (menu Upgrade, Ekspansi) memberi rak yang lebih besar.")) : "");
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Rak antrian servis penuh ({0}/{1}). Selesaikan dulu satu servisan selagi pelanggan ini menunggu (Nanti Dulu), atau tolak.", num, num2) + text, 24, Type1419_p.field13948_g, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(400f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method17369_a(PriceTier P_0)
    {
        if(field16806_A?.Ticket?.PaymentRequired==true && field16806_A.Ticket.AdvancePaid==0)
        {Type814_X.Method6302_A("Tap the cash register to collect payment.",ToastKind.Info);Method14116_C();return;}
        if(Type841_x.Shop?.AtCounter==false)
        {
            Type814_X.Method6302_A("Walk to the counter to accept the device.",ToastKind.Bad);
            Method14116_C();return;
        }
		if (field16808_A || field16809_a || field16807_A == null || Type841_x.Sim == null)
		{
			return;
		}
		Type1972_o type1972_o = field16812_A[(int)P_0];
		if (type1972_o == null || type1972_o.Disabled)
		{
			return;
		}
		Type1282_l type1282_l = Type841_x.Sim.Method12224_A(field16806_A, P_0, field16819_B);
		switch (type1282_l.field12749_A)
		{
		case QuoteOutcome.Accepted:
		{
			field16808_A = true;
			Method17372_A(type1972_o);
			type1972_o.Method17397_a();
			field16811_A.Method18060_A(type1282_l.field12750_A ?? "");
			field16810_A.Portrait.Method17257_b();
			Type863_A field12751_A = type1282_l.field12751_A;
            if(field12751_A != null && !field12751_A.IsPc) field12751_A.PaymentRequired=true;
			field16813_A.Text = ((field12751_A == null) ? Type870_c.Method6855_b("Servisan diterima.") : (field12751_A.Rush ? Type870_c.Method6859_A("Nota {0} dibuat. KILAT: harus selesai sebelum {1}. {2} menunggu.", Type1077_y.Method10145_A(field12751_A.No), Type1077_y.Method10143_A(field12751_A.RushMinute), field16806_A.NameText) : (field12751_A.WaitInShop ? Type870_c.Method6859_A("Nota {0} dibuat. {1} menunggu di kursi tunggu.", Type1077_y.Method10145_A(field12751_A.No), field16806_A.NameText) : ((field16807_A.field12739_A != null) ? Type870_c.Method6859_A("Nota {0} dibuat, menunggu {1}. Diambil {2}.", Type1077_y.Method10145_A(field12751_A.No), Type870_c.Method6855_b(field16807_A.field12739_A.Name).ToLowerInvariant(), Type2049_R.Method17845_B(field12751_A).ToLowerInvariant()) : (field12751_A.IsPc ? Type870_c.Method6859_A("Pesanan {0} diterima, uang muka {1} masuk. Rancang rakitannya di Toko Komponen.", Type1077_y.Method10145_A(field12751_A.No), Type1077_y.Method10139_A(field12751_A.Pc.Deposit)) : Type870_c.Method6859_A("Nota {0} dibuat. Janji selesai: {1}.", Type1077_y.Method10145_A(field12751_A.No), Type2049_R.Method17845_B(field12751_A).ToLowerInvariant()))))));
			field16813_A.AddThemeColorOverride("font_color", Type1419_p.field13946_f);
			Method17373_A(Type870_c.Method6855_b("DITERIMA"), Type1419_p.field13946_f, (field12751_A != null) ? Type870_c.Method6859_A("NOTA {0}", Type1077_y.Method10145_A(field12751_A.No)) : "", type1972_o);
            Type2049_R.Method17870_A(this, 2.1f, () => {
                base.Method14116_C();
                if (field12751_A != null && !field12751_A.IsPc)
                    Type841_x.Shop.CarriedTicket = field12751_A;
            });
			break;
		}
		case QuoteOutcome.Haggle:
		{
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			field16811_A.Method18060_A(type1282_l.field12750_A ?? "");
			field16810_A.Portrait.Method17258_C();
			Type1419_p.Method14090_a(field13983_A, 12f, 0.34f);
			for (int i = (int)P_0; i < 3; i++)
			{
				field16812_A[i]?.Method17396_A();
			}
			field16813_A.Text = Type870_c.Method6855_b("Pelanggan menawar. Coba harga yang lebih ramah. Kalau masih kemahalan, dia pergi.");
			field16813_A.AddThemeColorOverride("font_color", Type1419_p.field13948_g);
			break;
		}
		case QuoteOutcome.Refused:
			field16808_A = true;
			Method17372_A(null);
			if (string.IsNullOrEmpty(type1282_l.field12750_A))
			{
				Method14116_C();
				break;
			}
			Type841_x.Audio?.Method561_A("ui_cancel", -4f);
			type1972_o.Method17396_A();
			field16811_A.Method18060_A(type1282_l.field12750_A);
			field16810_A.Portrait.Method17258_C();
			field16813_A.Text = ((field16807_A.field12742_A != null) ? Type870_c.Method6859_A("{0} tidak jadi pesan.", field16806_A.NameText) : Type870_c.Method6859_A("{0} tidak jadi servis dan pergi membawa barangnya.", field16806_A.NameText));
			field16813_A.AddThemeColorOverride("font_color", Type1419_p.field13948_g);
			Method17373_A(Type870_c.Method6861_a("tawar", "BATAL"), Type1419_p.field13948_g, "");
			Type2049_R.Method17870_A(this, 2f, base.Method14116_C);
			break;
		case QuoteOutcome.QueueFull:
			Method17371_a(true);
			break;
		}
	}

	private void Method17370_c()
	{
		if (!field16808_A && field16807_A != null)
		{
			field16808_A = true;
			Method17372_A(null);
			Type841_x.Sim?.Method12225_P(field16806_A);
			field16811_A.Method18060_A(field16806_A.LastLine ?? Type870_c.Method6855_b("Yah... ya sudah, Mas."));
			field16813_A.Text = ((field16807_A.field12739_A == null) ? Type870_c.Method6859_A("{0} ditolak dengan sopan.", field16806_A.NameText) : ((field16807_A.field12742_A != null) ? Type870_c.Method6859_A("{0} pulang: {1} belum ada. Nama toko tidak turun.", field16806_A.NameText, Type870_c.Method6855_b(field16807_A.field12739_A.Name)) : Type870_c.Method6859_A("{0} pulang membawa barangnya: {1} belum ada. Nama toko tidak turun.", field16806_A.NameText, Type870_c.Method6855_b(field16807_A.field12739_A.Name).ToLowerInvariant())));
			Type2049_R.Method17870_A(this, 1.5f, base.Method14116_C);
		}
	}

	private void Method17371_a(bool P_0)
	{
		field16809_a = true;
		Type1972_o[] array = field16812_A;
		foreach (Type1972_o type1972_o in array)
		{
			if (type1972_o != null)
			{
				type1972_o.Disabled = true;
			}
		}
		if (field16820_a != null)
		{
			field16820_a.Disabled = true;
		}
		field16817_B.Visible = true;
		field16813_A.Text = Type870_c.Method6855_b("Rak penuh: belum bisa diterima. \"Nanti Dulu\" = pelanggan menunggu di konter selagi kamu menyelesaikan satu servisan. \"Tolak\" = dia pulang.");
		field16813_A.AddThemeColorOverride("font_color", Type1419_p.field13948_g);
		if (P_0)
		{
			Type841_x.Audio?.Method561_A("ui_error", -6f);
			Type1419_p.Method14090_a(field13983_A);
		}
	}

	private void Method17372_A(Type1972_o P_0)
	{
		field16809_a = true;
		Type1972_o[] array = field16812_A;
		foreach (Type1972_o type1972_o in array)
		{
			if (type1972_o != null && type1972_o != P_0)
			{
				type1972_o.Disabled = true;
			}
		}
		if (P_0 != null)
		{
			P_0.field17406_B = false;
		}
		if (field16816_A != null)
		{
			field16816_A.Disabled = true;
		}
		if (field16820_a != null)
		{
			field16820_a.Disabled = true;
		}
		if (field13984_A.FindChild("Later", recursive: true, owned: false) is BaseButton baseButton)
		{
			baseButton.Disabled = true;
		}
	}

	private void Method17373_A(string P_0, Color P_1, string P_2, Control P_3 = null)
	{
		if (field16814_A != null && field16815_a != null)
		{
			bool flag = P_3 != null && GodotObject.IsInstanceValid(P_3);
			Type2083_V type2083_V = new Type2083_V
			{
				field17381_A = P_0,
				field17382_A = P_1,
				field17383_A = (flag ? 56 : 78),
				field17385_a = P_2,
				field17384_A = (flag ? (-6f) : (-8f)),
				field17386_A = new Color(Type1419_p.field13936_a, 0.95f)
			};
			field16814_A.AddChild(type2083_V, forceReadableName: false, InternalMode.Disabled);
			Vector2 vector = (flag ? (P_3.GlobalPosition + new Vector2(P_3.Size.X * 0.5f, P_3.Size.Y - type2083_V.Size.Y * 0.5f - 8f) - field16814_A.GlobalPosition) : (field16815_a.GlobalPosition + field16815_a.Size * new Vector2(0.5f, 0.5f) - field16814_A.GlobalPosition));
			type2083_V.Position = vector - type2083_V.Size / 2f;
			type2083_V.Method18010_A(0.25f);
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && base.AcceptsKeys && !field16808_A && !field16809_a)
		{
			Key keycode = inputEventKey.Keycode;
			Key num = keycode - 49;
			if ((ulong)num <= 2uL)
			{
				switch (num)
				{
				case Key.None:
					goto IL_008e;
				case (Key)1L:
					goto IL_0092;
				case (Key)2L:
					goto IL_0096;
				}
			}
			Key num2 = keycode - 4194439;
			if ((ulong)num2 > 2uL)
			{
				goto IL_009a;
			}
			switch (num2)
			{
			case Key.None:
				break;
			case (Key)1L:
				goto IL_0092;
			case (Key)2L:
				goto IL_0096;
			default:
				goto IL_009a;
			}
			goto IL_008e;
		}
		goto IL_00c5;
		IL_009c:
		int num4;
		int num3 = num4;
		if (num3 >= 0 && field16812_A[num3] != null)
		{
			GetViewport().SetInputAsHandled();
			field16812_A[num3].Method18037_A();
			return;
		}
		goto IL_00c5;
		IL_009a:
		num4 = -1;
		goto IL_009c;
		IL_00c5:
		if (field16808_A && P_0 is InputEventKey { Pressed: not false } inputEventKey2 && inputEventKey2.Keycode == Key.Escape)
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
		return;
		IL_008e:
		num4 = 0;
		goto IL_009c;
		IL_0092:
		num4 = 1;
		goto IL_009c;
		IL_0096:
		num4 = 2;
		goto IL_009c;
	}

	protected override void Virtual_A()
	{
		if (!field16808_A)
		{
			Type841_x.Sim?.Method12226_p(field16806_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(16)
		{
			new MethodInfo(Type1968_A.field16824_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "tier", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16825_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1968_A.field16826_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16827_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1968_A.field16828_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16829_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16830_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1968_A.field16831_d, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1968_A.field16832_E, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1968_A.field16833_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "tier", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16834_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1968_A.field16835_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "feedback", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16836_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "keep", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16837_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "ink", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "onCard", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16838_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1968_A.field16839_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1968_A.field16824_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17355_A(VariantUtils.ConvertTo<PriceTier>(in P_1[0])));
			return true;
		}
		if (method == Type1968_A.field16825_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16826_B && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16827_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17361_a());
			return true;
		}
		if (method == Type1968_A.field16828_C && P_1.Count == 1)
		{
			Method17362_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16829_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17363_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1968_A.field16830_D && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17364_B());
			return true;
		}
		if (method == Type1968_A.field16831_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17367_b());
			return true;
		}
		if (method == Type1968_A.field16832_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17368_C());
			return true;
		}
		if (method == Type1968_A.field16833_e && P_1.Count == 1)
		{
			Method17369_a(VariantUtils.ConvertTo<PriceTier>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16834_F && P_1.Count == 0)
		{
			Method17370_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16835_f && P_1.Count == 1)
		{
			Method17371_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16836_G && P_1.Count == 1)
		{
			Method17372_A(VariantUtils.ConvertTo<Type1972_o>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16837_g && P_1.Count == 4)
		{
			Method17373_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<Control>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16838_H && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1968_A.field16839_h && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17378_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1968_A.field16829_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17363_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1968_A.field16824_A)
		{
			return true;
		}
		if (method == Type1968_A.field16825_a)
		{
			return true;
		}
		if (method == Type1968_A.field16826_B)
		{
			return true;
		}
		if (method == Type1968_A.field16827_b)
		{
			return true;
		}
		if (method == Type1968_A.field16828_C)
		{
			return true;
		}
		if (method == Type1968_A.field16829_c)
		{
			return true;
		}
		if (method == Type1968_A.field16830_D)
		{
			return true;
		}
		if (method == Type1968_A.field16831_d)
		{
			return true;
		}
		if (method == Type1968_A.field16832_E)
		{
			return true;
		}
		if (method == Type1968_A.field16833_e)
		{
			return true;
		}
		if (method == Type1968_A.field16834_F)
		{
			return true;
		}
		if (method == Type1968_A.field16835_f)
		{
			return true;
		}
		if (method == Type1968_A.field16836_G)
		{
			return true;
		}
		if (method == Type1968_A.field16837_g)
		{
			return true;
		}
		if (method == Type1968_A.field16838_H)
		{
			return true;
		}
		if (method == Type1968_A.field16839_h)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1969_a.field16840_A)
		{
			ToolBanner = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1969_a.field16844_C)
		{
			PcBanner = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1969_a.field16845_c)
		{
			field16808_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1969_a.field16846_D)
		{
			field16809_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1969_a.field16847_d)
		{
			field16810_A = VariantUtils.ConvertTo<Type1959_o>(in value);
			return true;
		}
		if (name == Type1969_a.field16848_E)
		{
			field16811_A = VariantUtils.ConvertTo<Type2092_W>(in value);
			return true;
		}
		if (name == Type1969_a.field16850_F)
		{
			field16813_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1969_a.field16851_f)
		{
			field16814_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1969_a.field16852_G)
		{
			field16815_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1969_a.field16853_g)
		{
			field16816_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1969_a.field16854_H)
		{
			field16817_B = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1969_a.field16855_h)
		{
			field16819_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1969_a.field16856_I)
		{
			field16820_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1969_a.field16857_i)
		{
			field16821_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1969_a.field16858_J)
		{
			field16822_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Control from;
		if (name == Type1969_a.field16840_A)
		{
			from = ToolBanner;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Type1446_h from2;
		if (name == Type1969_a.field16841_a)
		{
			from2 = RejectButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1969_a.field16842_B)
		{
			value = VariantUtils.CreateFrom<bool>(Decided);
			return true;
		}
		if (name == Type1969_a.field16843_b)
		{
			from2 = RushToggle;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1969_a.field16844_C)
		{
			from = PcBanner;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1969_a.field16845_c)
		{
			value = VariantUtils.CreateFrom(in field16808_A);
			return true;
		}
		if (name == Type1969_a.field16846_D)
		{
			value = VariantUtils.CreateFrom(in field16809_a);
			return true;
		}
		if (name == Type1969_a.field16847_d)
		{
			value = VariantUtils.CreateFrom(in field16810_A);
			return true;
		}
		if (name == Type1969_a.field16848_E)
		{
			value = VariantUtils.CreateFrom(in field16811_A);
			return true;
		}
		if (name == Type1969_a.field16849_e)
		{
			GodotObject[] array = field16812_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1969_a.field16850_F)
		{
			value = VariantUtils.CreateFrom(in field16813_A);
			return true;
		}
		if (name == Type1969_a.field16851_f)
		{
			value = VariantUtils.CreateFrom(in field16814_A);
			return true;
		}
		if (name == Type1969_a.field16852_G)
		{
			value = VariantUtils.CreateFrom(in field16815_a);
			return true;
		}
		if (name == Type1969_a.field16853_g)
		{
			value = VariantUtils.CreateFrom(in field16816_A);
			return true;
		}
		if (name == Type1969_a.field16854_H)
		{
			value = VariantUtils.CreateFrom(in field16817_B);
			return true;
		}
		if (name == Type1969_a.field16855_h)
		{
			value = VariantUtils.CreateFrom(in field16819_B);
			return true;
		}
		if (name == Type1969_a.field16856_I)
		{
			value = VariantUtils.CreateFrom(in field16820_a);
			return true;
		}
		if (name == Type1969_a.field16857_i)
		{
			value = VariantUtils.CreateFrom(in field16821_a);
			return true;
		}
		if (name == Type1969_a.field16858_J)
		{
			value = VariantUtils.CreateFrom(in field16822_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1969_a.field16845_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1969_a.field16846_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16847_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16848_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1969_a.field16849_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16850_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16851_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16852_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16853_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16854_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16840_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16841_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1969_a.field16842_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1969_a.field16855_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16856_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16857_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16858_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16843_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1969_a.field16844_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1969_a.field16840_A, Variant.From<Control>(ToolBanner));
		P_0.AddProperty(Type1969_a.field16844_C, Variant.From<Control>(PcBanner));
		P_0.AddProperty(Type1969_a.field16845_c, Variant.From(in field16808_A));
		P_0.AddProperty(Type1969_a.field16846_D, Variant.From(in field16809_a));
		P_0.AddProperty(Type1969_a.field16847_d, Variant.From(in field16810_A));
		P_0.AddProperty(Type1969_a.field16848_E, Variant.From(in field16811_A));
		P_0.AddProperty(Type1969_a.field16850_F, Variant.From(in field16813_A));
		P_0.AddProperty(Type1969_a.field16851_f, Variant.From(in field16814_A));
		P_0.AddProperty(Type1969_a.field16852_G, Variant.From(in field16815_a));
		P_0.AddProperty(Type1969_a.field16853_g, Variant.From(in field16816_A));
		P_0.AddProperty(Type1969_a.field16854_H, Variant.From(in field16817_B));
		P_0.AddProperty(Type1969_a.field16855_h, Variant.From(in field16819_B));
		P_0.AddProperty(Type1969_a.field16856_I, Variant.From(in field16820_a));
		P_0.AddProperty(Type1969_a.field16857_i, Variant.From(in field16821_a));
		P_0.AddProperty(Type1969_a.field16858_J, Variant.From(in field16822_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1969_a.field16840_A, out var value))
		{
			ToolBanner = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16844_C, out var value2))
		{
			PcBanner = value2.As<Control>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16845_c, out var value3))
		{
			field16808_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16846_D, out var value4))
		{
			field16809_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16847_d, out var value5))
		{
			field16810_A = value5.As<Type1959_o>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16848_E, out var value6))
		{
			field16811_A = value6.As<Type2092_W>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16850_F, out var value7))
		{
			field16813_A = value7.As<Label>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16851_f, out var value8))
		{
			field16814_A = value8.As<Control>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16852_G, out var value9))
		{
			field16815_a = value9.As<Control>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16853_g, out var value10))
		{
			field16816_A = value10.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16854_H, out var value11))
		{
			field16817_B = value11.As<Control>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16855_h, out var value12))
		{
			field16819_B = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16856_I, out var value13))
		{
			field16820_a = value13.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16857_i, out var value14))
		{
			field16821_a = value14.As<Label>();
		}
		if (P_0.TryGetProperty(Type1969_a.field16858_J, out var value15))
		{
			field16822_A = value15.As<PanelContainer>();
		}
	}

	[CompilerGenerated]
	private void Method17385_D()
	{
		Method17362_A(!field16819_B);
	}
}
