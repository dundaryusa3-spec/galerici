using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_R;

[ScriptPath("res://src/UI/Shop/HandoverDialog.cs")]
public class HandoverDialog : Type2110_U
{
	public class Type1716_A : Type2111_A
	{
		public static readonly StringName field15251_A = "_Ready";

		public static readonly StringName field15252_a = "Build";

		public static readonly StringName field15253_B = "Complete";

		public static readonly StringName field15254_b = "_UnhandledKeyInput";

		public static readonly StringName field15255_C = "OnClosed";
	}

	public class Type1717_a : Type2112_a
	{
		public static readonly StringName field15256_A = "ResultShown";

		public static readonly StringName field15257_a = "GoButton";

		public static readonly StringName field15258_B = "DoneButton";

		public static readonly StringName field15259_b = "DataTile";

		public static readonly StringName field15260_C = "ItemLabel";

		public static readonly StringName field15261_c = "_done";

		public static readonly StringName field15262_D = "_photo";

		public static readonly StringName field15263_d = "_bubble";

		public static readonly StringName field15264_E = "_content";

		public static readonly StringName field15265_e = "_buttons";

		public static readonly StringName field15266_F = "_overlay";
	}

	public class Type1718_B : Type2113_B
	{
	}


	[Serializable]
	[CompilerGenerated]
	private sealed class Type1720_C
	{
		public static readonly Type1720_C field15268_A = new Type1720_C();

		internal string Method15709_A(long P_0)
		{
			return "+" + Type1077_y.Method10139_A(P_0);
		}

		internal string Method15710_a(long P_0)
		{
			return "+" + Type1077_y.Method10139_A(P_0);
		}

		internal void Method15711_A()
		{
			Type841_x.Audio?.Method561_A("ui_tab", -6f, 1.3f);
		}

		internal void Method15712_a()
		{
			Type841_x.Audio?.Method561_A("ui_error", -8f);
		}
	}

	private readonly Type1279_k field15238_A;

	private Type1283_M field15239_A;

	private bool field15240_A;

	private Type1959_o field15241_A;

	private Type2092_W field15242_A;

	private VBoxContainer field15243_A;

	private HBoxContainer field15244_A;

	private Control field15245_A;

	private readonly Type1284_m field15246_A;

	[CompilerGenerated]
	private Control field15247_a;

	[CompilerGenerated]
	private Control field15248_B;

	[CompilerGenerated]
	private Control field15249_b;

	[CompilerGenerated]
	private Label field15250_A;

	public bool ResultShown => field15240_A;

	public Control GoButton
	{
		[CompilerGenerated]
		get
		{
			return field15247_a;
		}
		[CompilerGenerated]
		private set
		{
			field15247_a = value;
		}
	}

	public Control DoneButton
	{
		[CompilerGenerated]
		get
		{
			return field15248_B;
		}
		[CompilerGenerated]
		private set
		{
			field15248_B = value;
		}
	}

	public Control DataTile
	{
		[CompilerGenerated]
		get
		{
			return field15249_b;
		}
		[CompilerGenerated]
		private set
		{
			field15249_b = value;
		}
	}

	public Label ItemLabel
	{
		[CompilerGenerated]
		get
		{
			return field15250_A;
		}
		[CompilerGenerated]
		private set
		{
			field15250_A = value;
		}
	}

	public HandoverDialog(Type1279_k P_0)
	{
		field15238_A = P_0;
		field13976_A = 1120f;
		field13979_A = "paper_rustle";
	}

	public HandoverDialog(Type1279_k P_0, Type1283_M P_1, Type1284_m P_2)
		: this(P_0)
	{
		field15239_A = P_1;
		field15246_A = P_2;
	}

	public override void _Ready()
	{
		base._Ready();
		field15245_A = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field15245_A);
		AddChild(field15245_A, forceReadableName: false, InternalMode.Disabled);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		if (field15246_A == null)
		{
			field15239_A = Type841_x.Sim?.Method12227_Q(field15238_A);
		}
		if (field15239_A == null)
		{
			field15240_A = true;
			P_0.AddChild(Method14115_A(Type870_c.Method6855_b("KONTER")), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Pelanggan sudah tidak ada di konter."), 28, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		Type863_A field12753_A = field15239_A.field12753_A;
		P_0.AddThemeConstantOverride("separation", 12);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field15241_A = new Type1959_o(field15238_A.Profile, new Vector2(220f, 236f))
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer.AddChild(field15241_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(12);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.AddChild(Type2049_R.Method17864_A(field15238_A.BuysShelfPc ? Type870_c.Method6855_b("Membeli PC pajangan") : Type870_c.Method6855_b("Mengambil servisan"), 18, Type1419_p.field13941_D), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(field15238_A.NameText, 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		if (field15246_A != null)
		{
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
			hBoxContainer3.Name = "Item";
			hBoxContainer3.AddChild(new Type2058_S(field12753_A.Device, 44f, true)
			{
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A((Type870_c.Method6855_b(field12753_A.Device?.Name) ?? "-") + " · " + (Type870_c.Method6855_b(field12753_A.Fault?.Name) ?? "-"), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer3.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			ItemLabel = label;
		}
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("NOTA {0}", Type1077_y.Method10145_A(field12753_A.No)), Type1419_p.field13951_I, Type1419_p.field13956_k, 24, Type1472_V.Kind.None, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field15242_A = new Type2092_W
		{
			field17442_A = 28,
			CustomMinimumSize = new Vector2(0f, 110f),
			field17443_A = 44f
		};
		vBoxContainer.AddChild(field15242_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(), forceReadableName: false, InternalMode.Disabled);
		field15243_A = Type1419_p.Method14078_a(12);
		field15243_A.CustomMinimumSize = new Vector2(0f, 250f);
		P_0.AddChild(field15243_A, forceReadableName: false, InternalMode.Disabled);
		field15244_A = Type1419_p.Method14077_A(14);
		field15244_A.Alignment = BoxContainer.AlignmentMode.End;
		if (field15246_A != null)
		{
			field15240_A = true;
			P_0.AddChild(field15244_A, forceReadableName: false, InternalMode.Disabled);
			field15243_A.Alignment = BoxContainer.AlignmentMode.Center;
			field15242_A.Method18060_A(field15246_A.field12779_A ?? "");
			Method15688_A(field12753_A, field15246_A);
			return;
		}
		Method15686_A(field12753_A);
		P_0.AddChild(field15244_A, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti Dulu"), BtnStyle.Cream, 26, base.Method14116_C);
		type1446_h.TooltipText = Type870_c.Method6855_b("Tutup tanpa menyerahkan, pelanggan tetap menunggu di konter [Esc]");
		field15244_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(field15239_A.field12754_A ? Type870_c.Method6855_b("Serahkan") : (field15239_A.field12760_c ? Type870_c.Method6855_b("Kembalikan Barang") : Type870_c.Method6855_b("Minta Maaf")), (!field15239_A.field12754_A) ? BtnStyle.Yellow : BtnStyle.Green, 30, Method15687_a);
		type1446_h2.field14069_A = "ui_confirm";
		type1446_h2.CustomMinimumSize = new Vector2(240f, 0f);
		field15244_A.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		GoButton = type1446_h2;
		field15242_A.Method18060_A(field15239_A.field12757_A ?? "");
	}

	private void Method15686_A(Type863_A P_0)
	{
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 18,
			field17400_B = 10,
			field17401_b = 5,
			field17396_A = Type1419_p.field13936_a
		};
		field15243_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(22);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(new Type2058_S(P_0.Device, 118f, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(7);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Barang"), Type870_c.Method6855_b(P_0.Device?.Name) ?? "-", 26, null, true), forceReadableName: false, InternalMode.Disabled);
		bool buysShelfPc = field15238_A.BuysShelfPc;
		if (!buysShelfPc)
		{
			vBoxContainer2.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Kerusakan"), (P_0.Diagnosed || field15239_A.field12754_A) ? (Type870_c.Method6855_b(P_0.Fault?.Name) ?? "-") : Type870_c.Method6855_b("Belum diperiksa"), 26, null, true), forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(buysShelfPc ? Type870_c.Method6855_b("Hasil rakitan") : Type870_c.Method6855_b("Hasil servis"), 26, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(new Type2054_r
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			CustomMinimumSize = new Vector2(20f, 26f)
		}, forceReadableName: false, InternalMode.Disabled);
		if (field15239_A.field12754_A)
		{
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(field15239_A.field12755_a ? Type870_c.Method6855_b("GAGAL") : Type870_c.Method6855_b(Type1207_C.Method11547_a(P_0.Quality)), Type2049_R.Method17849_B(field15239_A.field12755_a ? 0f : P_0.Quality), Type1419_p.field13955_K, 22, Type1472_V.Kind.None, true), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			Type1087_B[] steps = P_0.Steps;
			if (P_0.ByAssistant)
			{
				hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} masih mengerjakan ({1})", P_0.WorkerName, Type1077_y.Method10146_B(P_0.AssistProgress)), 24, Type1419_p.field13950_h.Darkened(0.2f), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				if (P_0.Free == null)
				{
					hBoxContainer2.AddChild(new Type2075_U
					{
						field17351_A = steps.Length,
						field17352_a = P_0.StepIndex,
						field17353_A = 18f
					}, forceReadableName: false, InternalMode.Disabled);
				}
				hBoxContainer2.AddChild(Type1419_p.Method14071_A((P_0.StepIndex > 0 || Type1106_j.Method10752_C(P_0)) ? Type870_c.Method6855_b("Belum selesai") : Type870_c.Method6855_b("Belum dikerjakan"), 24, Type1419_p.field13950_h.Darkened(0.2f), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
		}
		vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(buysShelfPc ? Type870_c.Method6855_b("Harga pajangan") : Type870_c.Method6855_b("Harga disepakati"), 26, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(new Type2054_r
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			CustomMinimumSize = new Vector2(20f, 26f)
		}, forceReadableName: false, InternalMode.Disabled);
		if (field15239_A.field12759_C)
		{
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("GARANSI: GRATIS"), Type1419_p.field13947_G, Type1419_p.field13955_K), forceReadableName: false, InternalMode.Disabled);
		}
		else if (!buysShelfPc)
		{
			if (field15239_A.field12758_b)
			{
				hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("KILAT"), Type1419_p.field13950_h, Type1419_p.field13955_K, 18, Type1472_V.Kind.Bolt), forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b(Type1207_C.Method11549_A(P_0.Tier)), Type2049_R.Method17848_A(P_0.Tier), (P_0.Tier == PriceTier.Wajar) ? Type1419_p.field13939_C : Type1419_p.field13955_K), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(P_0.Price), 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		Type1316_w pc = P_0.Pc;
		if (pc != null && !pc.Own)
		{
			HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
			hBoxContainer4.Name = "PcSettle";
			hBoxContainer4.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Jasa {0} + komponen {1}, uang muka {2}", Type1077_y.Method10139_A(pc.Fee), Type1077_y.Method10139_A(pc.Billed), Type1077_y.Method10139_A(pc.Deposit)), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(new Type2054_r
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
				CustomMinimumSize = new Vector2(20f, 22f)
			}, forceReadableName: false, InternalMode.Disabled);
			long num = pc.Fee + pc.Billed - pc.Deposit;
			hBoxContainer4.AddChild(Type1419_p.Method14071_A((num >= 0) ? Type870_c.Method6859_A("sisa {0}", Type1077_y.Method10139_A(num)) : Type870_c.Method6859_A("kembalian {0}", Type1077_y.Method10139_A(-num)), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(10);
		hBoxContainer5.Name = "Due";
		hBoxContainer5.Visible = !buysShelfPc;
		hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Janji selesai"), 26, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer5.AddChild(new Type2054_r
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			CustomMinimumSize = new Vector2(20f, 26f)
		}, forceReadableName: false, InternalMode.Disabled);
		if (field15239_A.field12756_B)
		{
			hBoxContainer5.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("TERLAMBAT"), Type1419_p.field13947_G, Type1419_p.field13955_K), forceReadableName: false, InternalMode.Disabled);
		}
		bool flag = !field15239_A.field12758_b && P_0.WaitInShop && P_0.DueDay == (Type841_x.State?.Day ?? P_0.DueDay);
		hBoxContainer5.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b("Ditunggu di toko") : (field15239_A.field12758_b ? Type870_c.Method6859_A("Kilat, sebelum {0}", Type1077_y.Method10143_A(P_0.RushMinute)) : Type2049_R.Method17845_B(P_0)), 26, field15239_A.field12756_B ? Type1419_p.field13948_g : Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(field15239_A.field12760_c ? Type870_c.Method6855_b("Alat untuk servis ini belum dibeli. Kalau barang dikembalikan sekarang, nota batal dan nama toko turun sedikit. \"Nanti Dulu\" = pelanggan menunggu di konter selagi kamu membeli alatnya di menu Upgrade.") : ((buysShelfPc && field15239_A.field12754_A) ? (field15239_A.field12755_a ? Type870_c.Method6855_b("Rakitannya gagal di Tes Nyala. Pembeli tetap mengambilnya, tetapi hanya membayar 60% dari harga pajangan.") : Type870_c.Method6855_b("PC pajangan siap dijual. Hasil rakitan dan harganya menentukan bintang dari pembeli.")) : ((!field15239_A.field12754_A) ? Type870_c.Method6855_b("Servisan ini belum beres. Minta maaf dulu, pelanggan akan kembali lagi nanti. Tiga kali bolak-balik, servis dibatalkan.") : (field15239_A.field12755_a ? Type870_c.Method6855_b("Perbaikannya gagal. Barang dikembalikan apa adanya dan pelanggan tidak membayar.") : (field15239_A.field12759_C ? Type870_c.Method6855_b("Servis ulang garansi: pelanggan tidak membayar. Hasil yang rapi memulihkan nama toko.") : ((field15239_A.field12758_b && field15239_A.field12756_B) ? Type870_c.Method6855_b("Tenggat kilat terlewat. Pelanggan hanya membayar separuh dan bintangnya turun.") : (field15239_A.field12758_b ? Type870_c.Method6855_b("Selesai sebelum tenggat kilat: bayaran penuh dengan bonusnya.") : (field15239_A.field12756_B ? Type870_c.Method6855_b("Selesainya melewati janji. Pelanggan biasanya mengurangi satu bintang.") : Type870_c.Method6855_b("Sudah siap diserahkan. Kualitas servis dan harga menentukan bintang dari pelanggan.")))))))), 22, (!field15239_A.field12754_A || field15239_A.field12755_a || (field15239_A.field12758_b && field15239_A.field12756_B)) ? Type1419_p.field13948_g : Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(field13976_A - 90f, 0f);
		field15243_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method15687_a()
	{
		if (field15240_A || field15239_A == null || Type841_x.Sim == null)
		{
			return;
		}
		field15240_A = true;
		Type863_A field12753_A = field15239_A.field12753_A;
		Type1284_m type1284_m = Type841_x.Sim.Method12229_A(field15238_A);
		Type979_Q.Method7718_a((type1284_m.field12771_A || type1284_m.field12772_a) ? "serah: ditunda" : $"serah: hasil {type1284_m.field12776_A:0.#} bintang");
		foreach (Node child in field15243_A.GetChildren())
		{
			field15243_A.RemoveChild(child);
			child.QueueFree();
		}
		foreach (Node child2 in field15244_A.GetChildren())
		{
			field15244_A.RemoveChild(child2);
			child2.QueueFree();
		}
		field15243_A.Alignment = BoxContainer.AlignmentMode.Center;
		field15242_A.Method18060_A((type1284_m.field12772_a && !type1284_m.field12773_B) ? Type870_c.Method6855_b("Sudah tiga kali saya ke sini, Mas. Saya ambil saja barangnya!") : (type1284_m.field12779_A ?? ""));
		if (type1284_m.field12771_A || type1284_m.field12772_a)
		{
			Method15691_a(field12753_A, type1284_m);
		}
		else
		{
			Method15688_A(field12753_A, type1284_m);
		}
	}

	private void Method15688_A(Type863_A P_0, Type1284_m P_1)
	{
		bool field12755_a = field15239_A.field12755_a;
		// The simulation has already posted the advance and only settles the difference at pickup.
		long advance = P_0.AdvancePaid;
		long settlement = P_1.field12774_A;
		long totalPaid = advance + settlement;
		if (P_1.field12776_A >= 4f)
		{
			field15241_A.Portrait.Method17259_c();
		}
		else if (P_1.field12776_A < 2.5f)
		{
			field15241_A.Portrait.Method17258_C();
		}
		else
		{
			field15241_A.Portrait.Method17257_b();
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		Type2126_y type2126_y = new Type2126_y
		{
			SizeFlagsHorizontal = SizeFlags.ShrinkCenter
		};
		vBoxContainer.AddChild(type2126_y, forceReadableName: false, InternalMode.Disabled);
		Label field15273_A = Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11548_B(P_1.field12776_A)), 34, (P_1.field12776_A >= 3.5f) ? Type1419_p.field13946_f : ((P_1.field12776_A >= 2.5f) ? Type1419_p.field13939_C : Type1419_p.field13948_g), false, HorizontalAlignment.Center, true);
		field15273_A.Modulate = new Color(1f, 1f, 1f, 0f);
		vBoxContainer.AddChild(field15273_A, forceReadableName: false, InternalMode.Disabled);
		string text = (P_1.field12782_c ? Type870_c.Method6855_b("Part KW ketahuan pelanggan!") : (P_1.field12781_C ? Type870_c.Method6855_b("Tenggat kilat terlewat: dibayar separuh") : (P_1.field12780_b ? Type870_c.Method6855_b("Kilat tepat waktu: bonus dibayar") : ((P_1.field12783_D && !field12755_a) ? Type870_c.Method6855_b("Servis ulang garansi") : null))));
		if (text != null)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(text, 22, (P_1.field12782_c || P_1.field12781_C) ? Type1419_p.field13948_g : (P_1.field12780_b ? Type1419_p.field13946_f : Type1419_p.field13940_c), true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		if (advance > 0 && settlement != 0)
		{
			string prepaid = Type1077_y.Method10139_A(advance);
			string detail = settlement < 0
				? (Type870_c.English ? "Final cost " : "Biaya akhir ") + Type1077_y.Method10139_A(totalPaid)
				: (Type870_c.English ? "At pickup " : "Saat diambil ") + Type1077_y.Method10139_A(settlement);
			string breakdown = (Type870_c.English ? "Prepaid " : "Dibayar di awal ") + prepaid + " · " + detail;
			vBoxContainer.AddChild(Type1419_p.Method14071_A(breakdown, 22, Type1419_p.field13940_c, true, HorizontalAlignment.Center));
		}
		if (P_1.field12786_a != null)
		{
			Label label = Type1419_p.Method14071_A(P_1.field12786_a, 22, Type1419_p.field13948_g, true, HorizontalAlignment.Center);
			label.Name = "PayNote";
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
		Type1345_j field12789_A;
		if (P_1.field12792_B != null)
		{
			field12789_A = P_1.field12789_A;
			if (field12789_A == null || !field12789_A.Sold || P_1.field12789_A.field13168_A)
			{
				string field12792_B = P_1.field12792_B;
				field12789_A = P_1.field12789_A;
				Label label2 = Type1419_p.Method14071_A(field12792_B, 22, (field12789_A != null && field12789_A.Sold) ? Type1419_p.field13946_f : Type1419_p.field13940_c, true, HorizontalAlignment.Center);
				label2.Name = "DataNote";
				vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
		}
		field15243_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		field15243_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label3 = null;
		Label label4 = null;
		field12789_A = P_1.field12789_A;
		int num;
		int num2;
		if (field12789_A != null && field12789_A.Sold)
		{
			num = ((P_1.field12790_B > 0) ? 1 : 0);
			if (num != 0)
			{
				num2 = ((P_1.field12775_a > 0) ? 1 : 0);
				goto IL_0358;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_0358;
		IL_0358:
		bool flag = (byte)num2 != 0;
		int num3 = (flag ? 30 : 36);
		string text2 = ((P_1.field12774_A < 0) ? Type870_c.Method6855_b("Kembalian") : ((!P_0.IsPc) ? (field12755_a ? Type870_c.Method6855_b("Tidak dibayar") : (P_1.field12783_D ? Type870_c.Method6855_b("Gratis (garansi)") : (P_1.field12781_C ? Type870_c.Method6855_b("Dibayar separuh") : Type870_c.Method6855_b("Dibayar")))) : (P_0.Pc.Own ? Type870_c.Method6855_b("Terjual") : Type870_c.Method6855_b("Pelunasan"))));
		if (advance > 0)
		{
			text2 = settlement switch
			{
				< 0 => Type870_c.English ? "Refund" : "Pengembalian",
				0 => Type870_c.English ? "Paid in advance" : "Dibayar di awal",
				_ => Type870_c.English ? "Total paid" : "Total dibayar"
			};
		}
		if (P_1.field12784_d && settlement > 0)
		{
			text2 += " · QRIS";
		}
		Label field15275_a;
		long initialAmount = settlement < 0 ? -settlement : advance;
		Control control = Method15690_A(text2, Type1077_y.Method10139_A(initialAmount), (field12755_a || P_1.field12781_C) ? Type1419_p.field13948_g : Type1419_p.field13939_C, Type1472_V.Kind.Coin, out field15275_a, flag ? 225 : 250, null, num3);
		control.Name = "PaidTile";
		hBoxContainer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		Control control2 = null;
		if (num != 0)
		{
			control2 = Method15690_A(Type870_c.Method6855_b("Paket data"), "+" + Type1077_y.Method10139_A(0L), Type1419_p.field13946_f, Type1472_V.Kind.Coin, out label4, flag ? 205 : 230, Type1419_p.field13949_H, num3);
			control2.Name = "DataTile";
			control2.TooltipText = Type1339_H.Method13406_a(P_1.field12789_A.field13165_A, P_1.field12789_A.field13166_a);
			DataTile = control2;
			hBoxContainer.AddChild(control2, forceReadableName: false, InternalMode.Disabled);
		}
		Control control3 = null;
		if (P_1.field12775_a > 0)
		{
			control3 = Method15690_A(Type870_c.Method6861_a("serah", "Tip pelanggan"), "+" + Type1077_y.Method10139_A(0L), Type1419_p.field13946_f, Type1472_V.Kind.Heart, out label3, flag ? 200 : 220, null, num3);
			hBoxContainer.AddChild(control3, forceReadableName: false, InternalMode.Disabled);
		}
		bool field15276_A = P_1.field12777_a >= 0f;
		Label label5;
		Control control4 = Method15690_A(Type870_c.Method6855_b("Reputasi"), Type2049_R.Method17867_A(P_1.field12777_a), field15276_A ? Type1419_p.field13946_f : Type1419_p.field13948_g, Type1472_V.Kind.Star, out label5, flag ? 165 : 190, field15276_A ? Type1419_p.field13944_e : Type1419_p.field13948_g, num3);
		hBoxContainer.AddChild(control4, forceReadableName: false, InternalMode.Disabled);
		Control control5 = Method15690_A(Type870_c.Method6855_b("Pengalaman"), $"+{P_1.field12778_A} XP", Type1419_p.field13949_H.Darkened(0.15f), Type1472_V.Kind.Bolt, out label5, flag ? 175 : 190, Type1419_p.field13949_H, num3);
		hBoxContainer.AddChild(control5, forceReadableName: false, InternalMode.Disabled);
		foreach (Control child in hBoxContainer.GetChildren())
		{
			child.Modulate = new Color(1f, 1f, 1f, 0f);
		}
		float num4 = 0.35f + (float)Mathf.CeilToInt(P_1.field12776_A) * type2126_y.field17541_b + 0.1f;
		type2126_y.Method18211_A(P_1.field12776_A, 0.35f);
		Type2049_R.Method17870_A(this, num4, delegate
		{
			field15273_A.Modulate = Colors.White;
			Type1419_p.Method14089_A(field15273_A, 1.25f, 0.3f);
		});
		float num5 = num4 + 0.3f;
		Method15689_A(control, num5, delegate
		{
			if (settlement > 0)
			{
				Type841_x.Audio?.Method561_A("coins", -6f);
				Type2049_R.Method17858_A(field15275_a, advance, totalPaid, 0.75f, Type1077_y.Method10139_A);
			}
		});
		num5 += ((settlement > 0) ? 0.85f : 0.35f);
		if (control2 != null)
		{
			Label field15278_A = label4;
			long field15279_A = P_1.field12790_B;
			Method15689_A(control2, num5, delegate
			{
				Type841_x.Audio?.Method561_A("coins", -8f, 1.1f);
				Type2049_R.Method17858_A(field15278_A, 0.0, field15279_A, 0.5f, Type1720_C.field15268_A.Method15709_A);
			});
			num5 += 0.6f;
		}
		if (control3 != null)
		{
			Label field15280_A = label3;
			Method15689_A(control3, num5, delegate
			{
				Type841_x.Audio?.Method561_A("coins", -8f, 1.25f);
				Type2049_R.Method17858_A(field15280_A, 0.0, P_1.field12775_a, 0.5f, Type1720_C.field15268_A.Method15710_a);
			});
			num5 += 0.6f;
		}
		Method15689_A(control4, num5, delegate
		{
			Type841_x.Audio?.Method561_A(field15276_A ? "star_gain" : "ui_error", -10f, field15276_A ? 1.2f : 1f);
		});
		num5 += 0.3f;
		Method15689_A(control5, num5, delegate
		{
			Type841_x.Audio?.Method561_A("ui_tab", -6f, 1.3f);
		});
		num5 += 0.35f;
		Type1446_h field15277_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 30, base.Method14116_C);
		field15277_A.CustomMinimumSize = new Vector2(240f, 0f);
		field15277_A.Modulate = new Color(1f, 1f, 1f, 0f);
		field15244_A.AddChild(field15277_A, forceReadableName: false, InternalMode.Disabled);
		DoneButton = field15277_A;
		Type2049_R.Method17870_A(this, num5, delegate
		{
			Type1419_p.Method14086_A(field15277_A, 0.2f);
		});
	}

	private void Method15689_A(Control P_0, float P_1, Action P_2)
	{
		Type2049_R.Method17870_A(this, P_1, delegate
		{
			if (GodotObject.IsInstanceValid(P_0))
			{
				P_0.Modulate = Colors.White;
				Type1419_p.Method14089_A(P_0, 1.1f, 0.24f);
				P_2?.Invoke();
			}
		});
	}

	private static Control Method15690_A(string P_0, string P_1, Color P_2, Type1472_V.Kind P_3, out Label P_4, float P_5, Color? P_6 = null, int P_7 = 36)
	{
		Type2088_v obj = new Type2088_v
		{
			field17398_A = 14,
			field17400_B = 10,
			field17401_b = 5,
			field17396_A = Type1419_p.field13936_a,
			CustomMinimumSize = new Vector2(P_5, 0f)
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_3,
			field14190_A = (P_6 ?? Type1419_p.field13940_c),
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_4 = Type1419_p.Method14071_A(P_1, P_7, P_2, false, HorizontalAlignment.Center, true);
		vBoxContainer.AddChild(P_4, forceReadableName: false, InternalMode.Disabled);
		obj.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return obj;
	}

	private void Method15691_a(Type863_A P_0, Type1284_m P_1)
	{
		field15241_A.Portrait.Method17258_C();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ExpandFill;
		field15243_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = (P_1.field12772_a ? Type1472_V.Kind.Cross : Type1472_V.Kind.Clock),
			field17310_A = 68f,
			field17313_A = (P_1.field12772_a ? Type1419_p.field13948_g : Type1419_p.field13951_I),
			field17314_a = (P_1.field12772_a ? Type1419_p.field13947_G : Type1419_p.field13952_i)
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1.field12772_a ? Type870_c.Method6855_b("Servis dibatalkan") : Type870_c.Method6855_b("Akan kembali lagi"), 44, P_1.field12772_a ? Type1419_p.field13948_g : Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		string text;
		if (P_1.field12773_B)
		{
			text = Type870_c.Method6859_A("Alat untuk servis ini belum juga dibeli. Nota {0} dibatalkan dan {1} membawa pulang barangnya tanpa bayar.", Type1077_y.Method10145_A(P_0.No), field15238_A.NameText);
		}
		else if (P_1.field12772_a)
		{
			text = Type870_c.Method6859_A("{0} sudah tiga kali bolak-balik. Nota {1} dibatalkan dan barangnya dibawa pulang tanpa bayar.", field15238_A.NameText, Type1077_y.Method10145_A(P_0.No));
		}
		else
		{
			int num = Type841_x.State?.Pickups.FirstOrDefault((Type865_a type865_a) => type865_a.TicketNo == P_0.No)?.Attempts ?? 1;
			text = Type870_c.Method6859_A("{0} akan kembali {1} untuk nota {2}.", field15238_A.NameText, Type2049_R.Method17845_B(P_0).ToLowerInvariant(), Type1077_y.Method10145_A(P_0.No)) + " " + ((num >= 2) ? Type870_c.Method6855_b("Ini kesempatan terakhir: sekali lagi belum beres, servis dibatalkan.") : Type870_c.Method6855_b("Usahakan sudah beres sebelum itu, ya."));
		}
		Label label = Type1419_p.Method14073_A(text, 26, Type1419_p.field13939_C);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.CustomMinimumSize = new Vector2(field13976_A - 160f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		Label label2;
		Control field15286_A = Method15690_A(Type870_c.Method6855_b("Reputasi"), Type2049_R.Method17867_A(P_1.field12777_a), Type1419_p.field13948_g, Type1472_V.Kind.Star, out label2, 200f, Type1419_p.field13948_g);
		hBoxContainer2.AddChild(field15286_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14085_A(field15286_A, 0.35f, 0.8f, 0.26f);
		Type2049_R.Method17870_A(this, 0.35f, delegate
		{
			Type841_x.Audio?.Method561_A("ui_error", -8f);
		});
		if (P_1.field12772_a)
		{
			Type2049_R.Method17870_A(this, 0.75f, delegate
			{
				Type2083_V type2083_V = new Type2083_V
				{
					field17381_A = Type870_c.Method6861_a("nota", "BATAL"),
					field17382_A = Type1419_p.field13948_g,
					field17383_A = 64,
					field17384_A = -10f
				};
				field15245_A.AddChild(type2083_V, forceReadableName: false, InternalMode.Disabled);
				type2083_V.Position = field15286_A.GlobalPosition + new Vector2(0f - type2083_V.Size.X - 70f, field15286_A.Size.Y * 0.5f - type2083_V.Size.Y * 0.5f) - field15245_A.GlobalPosition;
				type2083_V.Method18010_A(0.1f);
			});
		}
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Mengerti"), BtnStyle.Yellow, 30, base.Method14116_C);
		type1446_h.CustomMinimumSize = new Vector2(240f, 0f);
		field15244_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && (inputEventKey.Keycode == Key.Enter || inputEventKey.Keycode == Key.KpEnter) && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			if (!field15240_A && field15239_A != null)
			{
				Type841_x.Audio?.Method561_A("ui_confirm", -4f);
				Method15687_a();
			}
			else
			{
				Method14116_C();
			}
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	protected override void Virtual_A()
	{
		if (!field15240_A)
		{
			Type841_x.Sim?.Method12226_p(field15238_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1716_A.field15251_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1716_A.field15252_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1716_A.field15253_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1716_A.field15254_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1716_A.field15255_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1716_A.field15251_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1716_A.field15252_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1716_A.field15253_B && P_1.Count == 0)
		{
			Method15687_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1716_A.field15254_b && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1716_A.field15255_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1716_A.field15251_A)
		{
			return true;
		}
		if (method == Type1716_A.field15252_a)
		{
			return true;
		}
		if (method == Type1716_A.field15253_B)
		{
			return true;
		}
		if (method == Type1716_A.field15254_b)
		{
			return true;
		}
		if (method == Type1716_A.field15255_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1717_a.field15257_a)
		{
			GoButton = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1717_a.field15258_B)
		{
			DoneButton = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1717_a.field15259_b)
		{
			DataTile = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1717_a.field15260_C)
		{
			ItemLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1717_a.field15261_c)
		{
			field15240_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1717_a.field15262_D)
		{
			field15241_A = VariantUtils.ConvertTo<Type1959_o>(in value);
			return true;
		}
		if (name == Type1717_a.field15263_d)
		{
			field15242_A = VariantUtils.ConvertTo<Type2092_W>(in value);
			return true;
		}
		if (name == Type1717_a.field15264_E)
		{
			field15243_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1717_a.field15265_e)
		{
			field15244_A = VariantUtils.ConvertTo<HBoxContainer>(in value);
			return true;
		}
		if (name == Type1717_a.field15266_F)
		{
			field15245_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1717_a.field15256_A)
		{
			value = VariantUtils.CreateFrom<bool>(ResultShown);
			return true;
		}
		Control from;
		if (name == Type1717_a.field15257_a)
		{
			from = GoButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1717_a.field15258_B)
		{
			from = DoneButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1717_a.field15259_b)
		{
			from = DataTile;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1717_a.field15260_C)
		{
			value = VariantUtils.CreateFrom<Label>(ItemLabel);
			return true;
		}
		if (name == Type1717_a.field15261_c)
		{
			value = VariantUtils.CreateFrom(in field15240_A);
			return true;
		}
		if (name == Type1717_a.field15262_D)
		{
			value = VariantUtils.CreateFrom(in field15241_A);
			return true;
		}
		if (name == Type1717_a.field15263_d)
		{
			value = VariantUtils.CreateFrom(in field15242_A);
			return true;
		}
		if (name == Type1717_a.field15264_E)
		{
			value = VariantUtils.CreateFrom(in field15243_A);
			return true;
		}
		if (name == Type1717_a.field15265_e)
		{
			value = VariantUtils.CreateFrom(in field15244_A);
			return true;
		}
		if (name == Type1717_a.field15266_F)
		{
			value = VariantUtils.CreateFrom(in field15245_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1717_a.field15261_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15262_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15263_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15264_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15265_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15266_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1717_a.field15256_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15257_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15258_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15259_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1717_a.field15260_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1717_a.field15257_a, Variant.From<Control>(GoButton));
		P_0.AddProperty(Type1717_a.field15258_B, Variant.From<Control>(DoneButton));
		P_0.AddProperty(Type1717_a.field15259_b, Variant.From<Control>(DataTile));
		P_0.AddProperty(Type1717_a.field15260_C, Variant.From<Label>(ItemLabel));
		P_0.AddProperty(Type1717_a.field15261_c, Variant.From(in field15240_A));
		P_0.AddProperty(Type1717_a.field15262_D, Variant.From(in field15241_A));
		P_0.AddProperty(Type1717_a.field15263_d, Variant.From(in field15242_A));
		P_0.AddProperty(Type1717_a.field15264_E, Variant.From(in field15243_A));
		P_0.AddProperty(Type1717_a.field15265_e, Variant.From(in field15244_A));
		P_0.AddProperty(Type1717_a.field15266_F, Variant.From(in field15245_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1717_a.field15257_a, out var value))
		{
			GoButton = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15258_B, out var value2))
		{
			DoneButton = value2.As<Control>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15259_b, out var value3))
		{
			DataTile = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15260_C, out var value4))
		{
			ItemLabel = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15261_c, out var value5))
		{
			field15240_A = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15262_D, out var value6))
		{
			field15241_A = value6.As<Type1959_o>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15263_d, out var value7))
		{
			field15242_A = value7.As<Type2092_W>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15264_E, out var value8))
		{
			field15243_A = value8.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15265_e, out var value9))
		{
			field15244_A = value9.As<HBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1717_a.field15266_F, out var value10))
		{
			field15245_A = value10.As<Control>();
		}
	}
}
