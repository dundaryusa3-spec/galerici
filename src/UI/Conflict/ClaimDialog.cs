using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_K;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_Q;

[ScriptPath("res://src/UI/Conflict/ClaimDialog.cs")]
public class ClaimDialog : Type2110_U
{
	public class Type1388_A : Type2111_A
	{
		public static readonly StringName field13779_A = "_Ready";

		public static readonly StringName field13780_a = "Build";

		public static readonly StringName field13781_B = "Fact";

		public static readonly StringName field13782_b = "ShowState";

		public static readonly StringName field13783_C = "DoCheck";

		public static readonly StringName field13784_c = "DoRedo";

		public static readonly StringName field13785_D = "DoRefund";

		public static readonly StringName field13786_d = "DoRefuse";

		public static readonly StringName field13787_E = "Finish";

		public static readonly StringName field13788_e = "_UnhandledKeyInput";

		public static readonly StringName field13789_F = "OnClosed";
	}

	public class Type1389_a : Type2112_a
	{
		public static readonly StringName field13790_A = "Redo";

		public static readonly StringName field13791_a = "Refund";

		public static readonly StringName field13792_B = "Refuse";

		public static readonly StringName field13793_b = "CheckButton";

		public static readonly StringName field13794_C = "_decided";

		public static readonly StringName field13795_c = "_photo";

		public static readonly StringName field13796_D = "_bubble";

		public static readonly StringName field13797_d = "_redo";

		public static readonly StringName field13798_E = "_refund";

		public static readonly StringName field13799_e = "_refuse";

		public static readonly StringName field13800_F = "_check";

		public static readonly StringName field13801_f = "_later";

		public static readonly StringName field13802_G = "_status";

		public static readonly StringName field13803_g = "_verdict";

		public static readonly StringName field13804_H = "_verdictText";

		public static readonly StringName field13805_h = "_verdictIcon";

		public static readonly StringName field13806_I = "_overlay";

		public static readonly StringName field13807_i = "_cardRow";
	}

	public class Type1390_B : Type2113_B
	{
	}

	private readonly Type1279_k field13763_A;

	private Type1271_i field13764_A;

	private bool field13765_A;

	private Type1959_o field13766_A;

	private Type2092_W field13767_A;

	private Type1391_U field13768_A;

	private Type1391_U field13769_a;

	private Type1391_U field13770_B;

	private Type1446_h field13771_A;

	private Type1446_h field13772_a;

	private Label field13773_A;

	private PanelContainer field13774_A;

	private Label field13775_a;

	private Type1472_V field13776_A;

	private Control field13777_A;

	private Control field13778_a;

	public Type1391_U Redo => field13768_A;

	public Type1391_U Refund => field13769_a;

	public Type1391_U Refuse => field13770_B;

	public Type1446_h CheckButton => field13771_A;

	public ClaimDialog(Type1279_k P_0)
	{
		field13763_A = P_0;
		field13976_A = 1240f;
		field13979_A = "paper_rustle";
	}

	public override void _Ready()
	{
		base._Ready();
		field13777_A = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field13777_A);
		AddChild(field13777_A, forceReadableName: false, InternalMode.Disabled);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		field13764_A = Type841_x.Sim?.Method11670_a(field13763_A);
		if (field13764_A == null)
		{
			field13765_A = true;
			P_0.AddChild(Method14115_A(Type870_c.Method6855_b("KONTER")), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Pelanggan sudah tidak ada di konter."), 28, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		Type863_A field12633_A = field13764_A.field12633_A;
		P_0.AddThemeConstantOverride("separation", 12);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field13766_A = new Type1959_o(field13763_A.Profile, new Vector2(228f, 250f))
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer.AddChild(field13766_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(12);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.AddChild(Type2049_R.Method17864_A(Type870_c.Method6855_b("Servisan lama dibawa kembali"), 18, Type1419_p.field13948_g), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(field13763_A.Name, 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("KLAIM GARANSI"), Type1419_p.field13947_G, Type1419_p.field13955_K, 22, Type1472_V.Kind.Warning, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field13767_A = new Type2092_W
		{
			field17442_A = 28,
			CustomMinimumSize = new Vector2(0f, 112f),
			field17443_A = 44f
		};
		vBoxContainer.AddChild(field13767_A, forceReadableName: false, InternalMode.Disabled);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13936_a
		};
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(16);
		hBoxContainer3.AddChild(new Type2058_S(field12633_A.Device, 76f, true), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(4);
		vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer3.AddChild(Type1419_p.Method14071_A(((field12633_A.Device != null) ? Type870_c.Method6855_b(field12633_A.Device.Name) : Type870_c.Method6855_b("Perangkat")) + "  ·  " + Type870_c.Method6855_b(field12633_A.Fault?.Name ?? ""), 28, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(18);
		hBoxContainer4.AddChild(Method13884_A(Type1472_V.Kind.List, Type870_c.Method6859_A("Nota lama {0}", Type1077_y.Method10145_A(field13764_A.field12634_A))), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Method13884_A(Type1472_V.Kind.Coin, Type870_c.Method6859_A("Dibayar {0}", Type1077_y.Method10139_A(field13764_A.field12635_A))), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(8);
		hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Hasil servis waktu itu"), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer5.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(field12633_A.OriginQuality)), Type2049_R.Method17849_B(field12633_A.OriginQuality), Type1419_p.field13955_K, 16, Type1472_V.Kind.None, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		type2088_v.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		field13774_A = new PanelContainer
		{
			Visible = false
		};
		HBoxContainer hBoxContainer6 = Type1419_p.Method14077_A(12);
		field13776_A = new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Check,
			field14190_A = Type1419_p.field13946_f,
			field14191_A = 32f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer6.AddChild(field13776_A, forceReadableName: false, InternalMode.Disabled);
		field13775_a = Type1419_p.Method14073_A("", 24, Type1419_p.field13939_C, true);
		field13775_a.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field13775_a.CustomMinimumSize = new Vector2(field13976_A - 160f, 0f);
		hBoxContainer6.AddChild(field13775_a, forceReadableName: false, InternalMode.Disabled);
		field13774_A.AddChild(hBoxContainer6, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(field13774_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer7 = Type1419_p.Method14077_A(12);
		hBoxContainer7.AddChild(Type2049_R.Method17864_A(Type870_c.Method6855_b("Jawab klaimnya"), 22), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer7.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer7.AddChild(Type1419_p.Method14071_A(field13764_A.field12638_B ? Type870_c.Method6855_b("Program Garansi 30 Hari: klaim yang benar wajib dilayani") : Type870_c.Method6855_b("Keluhannya bisa benar, bisa juga akal-akalan"), 20, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer7, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer8 = (HBoxContainer)(field13778_a = Type1419_p.Method14077_A(18));
		field13768_A = new Type1391_U(field13764_A.field12639_b ? Type870_c.Method6855_b("BESOK SAJA") : Type870_c.Method6855_b("KERJAKAN ULANG"), Type1419_p.field13945_F, Type1419_p.field13955_K, field13764_A.field12639_b ? Type870_c.Method6855_b("Rak penuh") : Type870_c.Method6855_b("Gratis"), field13764_A.field12639_b ? Type870_c.Method6855_b("Rak antrian penuh: minta dia datang lagi besok. Tidak ada yang hilang.") : Type870_c.Method6855_b("Masuk rak antrian tanpa bayaran. Part dan waktumu terpakai lagi."));
		field13769_a = new Type1391_U(Type870_c.Method6855_b("KEMBALIKAN UANG"), Type1419_p.field13943_E, Type1419_p.field13939_C, Type1077_y.Method10139_A(-field13764_A.field12635_A), Type870_c.Method6855_b("Barang dibawa pulang. Uang keluar, nama toko tetap bersih."));
		field13770_B = new Type1391_U(Type870_c.Method6855_b("TOLAK KLAIM"), Type1419_p.field13947_G, Type1419_p.field13955_K, Type870_c.Method6855_b("Tanpa biaya"), Type870_c.Method6855_b("Kalau keluhannya benar, reputasi turun jauh."));
		field13768_A.A(Method13887_b);
		field13769_a.A(Method13888_C);
		field13770_B.A(Method13889_c);
		int num = 0;
		Type1391_U[] array = new Type1391_U[3] { field13768_A, field13769_a, field13770_B };
		foreach (Type1391_U type1391_U in array)
		{
			type1391_U.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer8.AddChild(type1391_U, forceReadableName: false, InternalMode.Disabled);
			Type1419_p.Method14085_A(type1391_U, 0.12f + 0.06f * (float)num++, 0.9f, 0.24f);
		}
		P_0.AddChild(hBoxContainer8, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer9 = Type1419_p.Method14077_A(16);
		field13773_A = Type1419_p.Method14073_A("", 22, Type1419_p.field13940_c);
		field13773_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field13773_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field13773_A.CustomMinimumSize = new Vector2(300f, 0f);
		hBoxContainer9.AddChild(field13773_A, forceReadableName: false, InternalMode.Disabled);
		field13772_a = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti Dulu"), BtnStyle.Cream, 26, base.Method14116_C);
		field13772_a.TooltipText = Type870_c.Method6855_b("Tutup tanpa memutuskan, pelanggan tetap menunggu di konter");
		hBoxContainer9.AddChild(field13772_a, forceReadableName: false, InternalMode.Disabled);
		field13771_A = Type1419_p.Method14075_A(Type870_c.Method6859_A("Periksa Dulu ({0})", Type1077_y.Method10144_a(20f)), BtnStyle.Dark, 26, Method13886_B);
		field13771_A.TooltipText = Type870_c.Method6855_b("Buka barangnya dan lihat: makan waktu, tapi ketahuan keluhannya benar atau tidak");
		hBoxContainer9.AddChild(field13771_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer9, forceReadableName: false, InternalMode.Disabled);
		field13767_A.Method18060_A(field13764_A.field12640_A + " " + Type870_c.Method6855_b(field13764_A.field12641_a));
		Type841_x.Audio?.Method585_A(field13763_A.Profile?.Voice, "explain", -4f);
		Method13885_a();
	}

	private static Control Method13884_A(Type1472_V.Kind P_0, string P_1)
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

	private void Method13885_a()
	{
		if (field13764_A == null || field13765_A)
		{
			return;
		}
		bool flag = Type841_x.Sim != null && Type841_x.Sim.Method11673_b(field13763_A);
		field13770_B.Disabled = !flag;
		field13771_A.Disabled = field13764_A.field12636_A;
		if (field13764_A.field12636_A)
		{
			bool field12637_a = field13764_A.field12637_a;
			Color color = (field12637_a ? Type1419_p.field13948_g : Type1419_p.field13946_f);
			StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(color, 0.12f), 10, 2, color);
			styleBoxFlat.SetContentMarginAll(12f);
			field13774_A.AddThemeStyleboxOverride("panel", styleBoxFlat);
			field13776_A.field14189_A = (field12637_a ? Type1472_V.Kind.Warning : Type1472_V.Kind.Check);
			field13776_A.field14190_A = color;
			field13776_A.QueueRedraw();
			field13775_a.Text = (field12637_a ? Type870_c.Method6855_b("Hasil periksa: keluhannya benar. Kerusakan yang sama kambuh, ini tanggungan toko.") : Type870_c.Method6855_b("Hasil periksa: bukan salah servisan. Ada bekas jatuh dan kena air, sedangkan hasil kerjamu masih utuh."));
			field13775_a.AddThemeColorOverride("font_color", color);
			if (!field13774_A.Visible)
			{
				field13774_A.Visible = true;
				Type1419_p.Method14085_A(field13774_A, 0f, 0.92f, 0.22f);
			}
			field13770_B.Method13909_A(field12637_a ? Type870_c.Method6855_b("Keluhannya terbukti benar: menolak berarti reputasi turun jauh.") : Type870_c.Method6855_b("Terbukti akal-akalan: tolak saja, tidak ada yang dirugikan."));
			field13773_A.Text = (field12637_a ? Type870_c.Method6855_b("Sekarang kamu tahu: keluhannya benar.") : Type870_c.Method6855_b("Sekarang kamu tahu: dia mencoba-coba."));
		}
		else
		{
			field13773_A.Text = ((!flag) ? Type870_c.Method6855_b("Dengan Program Garansi, klaim hanya boleh ditolak kalau sudah diperiksa dan terbukti bukan salah servisan.") : Type870_c.Method6855_b("Ragu? Periksa dulu barangnya. Memeriksa makan waktu, dan pelanggan lain terus menunggu."));
		}
	}

	private void Method13886_B()
	{
		if (field13765_A || Type841_x.Sim == null)
		{
			return;
		}
		Type1271_i type1271_i = Type841_x.Sim.Method11671_B(field13763_A);
		if (type1271_i != null)
		{
			field13764_A = type1271_i;
			Type841_x.Audio?.Method561_A("screw_done", -8f);
			if (type1271_i.field12637_a)
			{
				field13766_A.Portrait.Method17257_b();
			}
			else
			{
				field13766_A.Portrait.Method17258_C();
			}
			Method13885_a();
		}
	}

	private void Method13887_b()
	{
		if (field13765_A || Type841_x.Sim == null)
		{
			return;
		}
		if (field13764_A.field12639_b)
		{
			string text = Type841_x.Sim.Method11677_d(field13763_A);
			Method13890_A(field13768_A, text, Type870_c.Method6859_A("{0} akan datang lagi besok.", field13763_A.Name), null, Type1419_p.field13940_c);
			return;
		}
		Type1282_l type1282_l = Type841_x.Sim.Method11674_C(field13763_A);
		if (type1282_l.field12749_A == QuoteOutcome.QueueFull)
		{
			Type841_x.Audio?.Method561_A("ui_error", -6f);
			Type1419_p.Method14090_a(field13983_A);
			field13773_A.Text = Type870_c.Method6855_b("Rak antrian penuh. Selesaikan dulu servisan yang ada, atau jawab dengan cara lain.");
			field13773_A.AddThemeColorOverride("font_color", Type1419_p.field13948_g);
			return;
		}
		if (type1282_l.field12749_A != QuoteOutcome.Accepted)
		{
			Method14116_C();
			return;
		}
		field13766_A.Portrait.Method17257_b();
		Type863_A field12751_A = type1282_l.field12751_A;
		Method13890_A(field13768_A, type1282_l.field12750_A, field12751_A.WaitInShop ? Type870_c.Method6859_A("Nota {0} dibuat tanpa bayaran. {1} menunggu di kursi tunggu.", Type1077_y.Method10145_A(field12751_A.No), field13763_A.Name) : Type870_c.Method6859_A("Nota {0} dibuat tanpa bayaran. Janji selesai: {1}.", Type1077_y.Method10145_A(field12751_A.No), Type2049_R.Method17845_B(field12751_A).ToLowerInvariant()), Type870_c.Method6855_b("GARANSI"), Type1419_p.field13946_f, Type870_c.Method6859_A("NOTA {0}", Type1077_y.Method10145_A(field12751_A.No)));
	}

	private void Method13888_C()
	{
		if (!field13765_A && Type841_x.Sim != null)
		{
			string text = Type841_x.Sim.Method11676_D(field13763_A);
			field13766_A.Portrait.Method17257_b();
			Method13890_A(field13769_a, text, Type870_c.Method6859_A("{0} dikembalikan. {1} membawa pulang barangnya.", Type1077_y.Method10139_A(field13764_A.field12635_A), field13763_A.Name), Type870_c.Method6855_b("UANG KEMBALI"), Type1419_p.field13944_e.Darkened(0.15f));
		}
	}

	private void Method13889_c()
	{
		if (!field13765_A && Type841_x.Sim != null && Type841_x.Sim.Method11673_b(field13763_A))
		{
			bool flag = field13764_A.field12636_A && !field13764_A.field12637_a;
			string text = Type841_x.Sim.Method11675_c(field13763_A);
			if (flag)
			{
				field13766_A.Portrait.Method17257_b();
			}
			else
			{
				field13766_A.Portrait.Method17258_C();
			}
			Method13890_A(field13770_B, text, flag ? Type870_c.Method6859_A("{0} pulang dengan malu. Warga yang mendengar jadi makin percaya.", field13763_A.Name) : Type870_c.Method6859_A("{0} pergi dengan kesal membawa barangnya.", field13763_A.Name), Type870_c.Method6855_b("DITOLAK"), Type1419_p.field13948_g);
		}
	}

	private void Method13890_A(Type1391_U P_0, string P_1, string P_2, string P_3, Color P_4, string P_5 = "")
	{
		field13765_A = true;
		Type1391_U[] array = new Type1391_U[3] { field13768_A, field13769_a, field13770_B };
		foreach (Type1391_U type1391_U in array)
		{
			if (type1391_U != P_0)
			{
				type1391_U.Disabled = true;
			}
			type1391_U.field17406_B = false;
		}
		field13771_A.Disabled = true;
		field13772_a.Disabled = true;
		field13767_A.Method18060_A(P_1 ?? "");
		field13773_A.Text = P_2;
		field13773_A.AddThemeColorOverride("font_color", P_4);
		if (P_3 != null && field13777_A != null && GodotObject.IsInstanceValid(P_0))
		{
			Rect2 globalRect = P_0.GetGlobalRect();
			float num = Mathf.Clamp(globalRect.Size.X / Mathf.Max(1f, P_0.Size.X), 0.5f, 1f);
			Type2083_V type2083_V = new Type2083_V
			{
				field17381_A = P_3,
				field17382_A = P_4,
				field17383_A = Mathf.RoundToInt(48f * num),
				field17385_a = P_5,
				field17384_A = -6f,
				field17386_A = new Color(Type1419_p.field13936_a, 0.95f)
			};
			field13777_A.AddChild(type2083_V, forceReadableName: false, InternalMode.Disabled);
			type2083_V.Position = new Vector2(globalRect.GetCenter().X, globalRect.End.Y - type2083_V.Size.Y * 0.5f - 8f * num) - field13777_A.GlobalPosition - type2083_V.Size / 2f;
			type2083_V.Method18010_A(0.2f);
		}
		Type2049_R.Method17870_A(this, 2.1f, base.Method14116_C);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && base.AcceptsKeys && !field13765_A && field13764_A != null)
		{
			Key keycode = inputEventKey.Keycode;
			Key num = keycode - 49;
			if ((ulong)num <= 2uL)
			{
				switch (num)
				{
				case Key.None:
					goto IL_008b;
				case (Key)1L:
					goto IL_0094;
				case (Key)2L:
					goto IL_009d;
				}
			}
			Key num2 = keycode - 4194439;
			if ((ulong)num2 > 2uL)
			{
				goto IL_00a6;
			}
			switch (num2)
			{
			case Key.None:
				break;
			case (Key)1L:
				goto IL_0094;
			case (Key)2L:
				goto IL_009d;
			default:
				goto IL_00a6;
			}
			goto IL_008b;
		}
		goto IL_00bf;
		IL_00a8:
		Type1391_U type1391_U2;
		Type1391_U type1391_U = type1391_U2;
		if (type1391_U != null)
		{
			GetViewport().SetInputAsHandled();
			type1391_U.Method18037_A();
			return;
		}
		goto IL_00bf;
		IL_00a6:
		type1391_U2 = null;
		goto IL_00a8;
		IL_00bf:
		if (field13765_A && P_0 is InputEventKey { Pressed: not false } inputEventKey2 && inputEventKey2.Keycode == Key.Escape)
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
		return;
		IL_008b:
		type1391_U2 = field13768_A;
		goto IL_00a8;
		IL_0094:
		type1391_U2 = field13769_a;
		goto IL_00a8;
		IL_009d:
		type1391_U2 = field13770_B;
		goto IL_00a8;
	}

	protected override void Virtual_A()
	{
		if (!field13765_A)
		{
			Type841_x.Sim?.Method12226_p(field13763_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type1388_A.field13779_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1388_A.field13780_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1388_A.field13781_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1388_A.field13782_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1388_A.field13783_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1388_A.field13784_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1388_A.field13785_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1388_A.field13786_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1388_A.field13787_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "chosen", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false),
				new PropertyInfo(Variant.Type.String, "said", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "status", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "stamp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "ink", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1388_A.field13788_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1388_A.field13789_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1388_A.field13779_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13780_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13781_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method13884_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1388_A.field13782_b && P_1.Count == 0)
		{
			Method13885_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13783_C && P_1.Count == 0)
		{
			Method13886_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13784_c && P_1.Count == 0)
		{
			Method13887_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13785_D && P_1.Count == 0)
		{
			Method13888_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13786_d && P_1.Count == 0)
		{
			Method13889_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13787_E && P_1.Count == 6)
		{
			Method13890_A(VariantUtils.ConvertTo<Type1391_U>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]), VariantUtils.ConvertTo<string>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13788_e && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1388_A.field13789_F && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method13895_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1388_A.field13781_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method13884_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1388_A.field13779_A)
		{
			return true;
		}
		if (method == Type1388_A.field13780_a)
		{
			return true;
		}
		if (method == Type1388_A.field13781_B)
		{
			return true;
		}
		if (method == Type1388_A.field13782_b)
		{
			return true;
		}
		if (method == Type1388_A.field13783_C)
		{
			return true;
		}
		if (method == Type1388_A.field13784_c)
		{
			return true;
		}
		if (method == Type1388_A.field13785_D)
		{
			return true;
		}
		if (method == Type1388_A.field13786_d)
		{
			return true;
		}
		if (method == Type1388_A.field13787_E)
		{
			return true;
		}
		if (method == Type1388_A.field13788_e)
		{
			return true;
		}
		if (method == Type1388_A.field13789_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1389_a.field13794_C)
		{
			field13765_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1389_a.field13795_c)
		{
			field13766_A = VariantUtils.ConvertTo<Type1959_o>(in value);
			return true;
		}
		if (name == Type1389_a.field13796_D)
		{
			field13767_A = VariantUtils.ConvertTo<Type2092_W>(in value);
			return true;
		}
		if (name == Type1389_a.field13797_d)
		{
			field13768_A = VariantUtils.ConvertTo<Type1391_U>(in value);
			return true;
		}
		if (name == Type1389_a.field13798_E)
		{
			field13769_a = VariantUtils.ConvertTo<Type1391_U>(in value);
			return true;
		}
		if (name == Type1389_a.field13799_e)
		{
			field13770_B = VariantUtils.ConvertTo<Type1391_U>(in value);
			return true;
		}
		if (name == Type1389_a.field13800_F)
		{
			field13771_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1389_a.field13801_f)
		{
			field13772_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1389_a.field13802_G)
		{
			field13773_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1389_a.field13803_g)
		{
			field13774_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1389_a.field13804_H)
		{
			field13775_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1389_a.field13805_h)
		{
			field13776_A = VariantUtils.ConvertTo<Type1472_V>(in value);
			return true;
		}
		if (name == Type1389_a.field13806_I)
		{
			field13777_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1389_a.field13807_i)
		{
			field13778_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type1391_U from;
		if (name == Type1389_a.field13790_A)
		{
			from = Redo;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1389_a.field13791_a)
		{
			from = Refund;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1389_a.field13792_B)
		{
			from = Refuse;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1389_a.field13793_b)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(CheckButton);
			return true;
		}
		if (name == Type1389_a.field13794_C)
		{
			value = VariantUtils.CreateFrom(in field13765_A);
			return true;
		}
		if (name == Type1389_a.field13795_c)
		{
			value = VariantUtils.CreateFrom(in field13766_A);
			return true;
		}
		if (name == Type1389_a.field13796_D)
		{
			value = VariantUtils.CreateFrom(in field13767_A);
			return true;
		}
		if (name == Type1389_a.field13797_d)
		{
			value = VariantUtils.CreateFrom(in field13768_A);
			return true;
		}
		if (name == Type1389_a.field13798_E)
		{
			value = VariantUtils.CreateFrom(in field13769_a);
			return true;
		}
		if (name == Type1389_a.field13799_e)
		{
			value = VariantUtils.CreateFrom(in field13770_B);
			return true;
		}
		if (name == Type1389_a.field13800_F)
		{
			value = VariantUtils.CreateFrom(in field13771_A);
			return true;
		}
		if (name == Type1389_a.field13801_f)
		{
			value = VariantUtils.CreateFrom(in field13772_a);
			return true;
		}
		if (name == Type1389_a.field13802_G)
		{
			value = VariantUtils.CreateFrom(in field13773_A);
			return true;
		}
		if (name == Type1389_a.field13803_g)
		{
			value = VariantUtils.CreateFrom(in field13774_A);
			return true;
		}
		if (name == Type1389_a.field13804_H)
		{
			value = VariantUtils.CreateFrom(in field13775_a);
			return true;
		}
		if (name == Type1389_a.field13805_h)
		{
			value = VariantUtils.CreateFrom(in field13776_A);
			return true;
		}
		if (name == Type1389_a.field13806_I)
		{
			value = VariantUtils.CreateFrom(in field13777_A);
			return true;
		}
		if (name == Type1389_a.field13807_i)
		{
			value = VariantUtils.CreateFrom(in field13778_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1389_a.field13794_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13795_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13796_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13797_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13798_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13799_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13800_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13801_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13802_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13803_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13804_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13805_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13806_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13807_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13790_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13791_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13792_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1389_a.field13793_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1389_a.field13794_C, Variant.From(in field13765_A));
		P_0.AddProperty(Type1389_a.field13795_c, Variant.From(in field13766_A));
		P_0.AddProperty(Type1389_a.field13796_D, Variant.From(in field13767_A));
		P_0.AddProperty(Type1389_a.field13797_d, Variant.From(in field13768_A));
		P_0.AddProperty(Type1389_a.field13798_E, Variant.From(in field13769_a));
		P_0.AddProperty(Type1389_a.field13799_e, Variant.From(in field13770_B));
		P_0.AddProperty(Type1389_a.field13800_F, Variant.From(in field13771_A));
		P_0.AddProperty(Type1389_a.field13801_f, Variant.From(in field13772_a));
		P_0.AddProperty(Type1389_a.field13802_G, Variant.From(in field13773_A));
		P_0.AddProperty(Type1389_a.field13803_g, Variant.From(in field13774_A));
		P_0.AddProperty(Type1389_a.field13804_H, Variant.From(in field13775_a));
		P_0.AddProperty(Type1389_a.field13805_h, Variant.From(in field13776_A));
		P_0.AddProperty(Type1389_a.field13806_I, Variant.From(in field13777_A));
		P_0.AddProperty(Type1389_a.field13807_i, Variant.From(in field13778_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1389_a.field13794_C, out var value))
		{
			field13765_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13795_c, out var value2))
		{
			field13766_A = value2.As<Type1959_o>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13796_D, out var value3))
		{
			field13767_A = value3.As<Type2092_W>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13797_d, out var value4))
		{
			field13768_A = value4.As<Type1391_U>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13798_E, out var value5))
		{
			field13769_a = value5.As<Type1391_U>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13799_e, out var value6))
		{
			field13770_B = value6.As<Type1391_U>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13800_F, out var value7))
		{
			field13771_A = value7.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13801_f, out var value8))
		{
			field13772_a = value8.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13802_G, out var value9))
		{
			field13773_A = value9.As<Label>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13803_g, out var value10))
		{
			field13774_A = value10.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13804_H, out var value11))
		{
			field13775_a = value11.As<Label>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13805_h, out var value12))
		{
			field13776_A = value12.As<Type1472_V>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13806_I, out var value13))
		{
			field13777_A = value13.As<Control>();
		}
		if (P_0.TryGetProperty(Type1389_a.field13807_i, out var value14))
		{
			field13778_a = value14.As<Control>();
		}
	}
}
