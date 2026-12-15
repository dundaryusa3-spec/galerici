using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_l;
using Recovered_m;
using Recovered_r;
using ServisJaya;

namespace Recovered_T;

public class Type1847_K : Type1980_n
{
	private sealed class Type1848_A
	{
		public Type1309_U field15731_A;

		public Type1160_T field15732_A;

		public int field15733_A;

		public int field15734_a;

		public int field15735_B;

		public long field15736_A;

		public Type1115_L field15737_A;

		public string field15738_A;
	}

	public class Type1849_a : Type1981_A
	{
		public static readonly StringName field15739_A = "Build";

		public static readonly StringName field15740_a = "Fill";

		public static readonly StringName field15741_B = "TakeOrder";

		public static readonly StringName field15742_b = "Press";
	}

	public class Type1850_B : Type1982_a
	{
		public static readonly StringName field15743_A = "Strip";

		public static readonly StringName field15744_a = "GuideTarget";

		public static readonly StringName field15745_B = "_guideTarget";

		public static readonly StringName field15746_b = "_builtAt";
	}

	public class Type1851_b : Type1983_B
	{
	}

	private Control field15729_A;

	private ulong field15730_A;

	public static bool GuidePending
	{
		get
		{
			if (!Type1045_v.Active || Type1844_k.field15725_A)
			{
				Type1039_U settings = Type841_x.Settings;
				if ((settings == null || settings.ShowTutorial) && Type841_x.State != null)
				{
					return !Type841_x.State.Method6804_B("klub_g_deal");
				}
			}
			return false;
		}
	}

	public Type1689_d Strip => this.Method10164_A<Type1689_d>().FirstOrDefault((Type1689_d P_0) => !P_0.IsQueuedForDeletion());

	public Control GuideTarget
	{
		get
		{
			if (field15729_A == null || !GodotObject.IsInstanceValid(field15729_A) || field15729_A.IsQueuedForDeletion())
			{
				return null;
			}
			return field15729_A;
		}
	}

	public Type1847_K()
	{
		field13976_A = 1100f;
		field13975_B = false;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		base.Virtual_A(P_0);
		string field15765_A = Type870_c.Method6855_b("Tekan ini");
		Type1688_B field15764_A = null;
		field15764_A = new Type1688_B
		{
			Label = field15765_A,
			field15130_A = () => GuidePending && base.AcceptsKeys && GuideTarget != null && Time.GetTicksMsec() - field15730_A >= 320,
			field15131_A = delegate
			{
				Type1688_B type1688_B = field15764_A;
				Control guideTarget = GuideTarget;
				type1688_B.FrameOnly = guideTarget != null && guideTarget.Name != (StringName)"TakeOrder";
				return Type1688_B.Method15547_A(GuideTarget);
			},
			field15132_A = (Rect2 rect) => (!(rect.Position.X >= Type1688_B.Method15548_A(field15765_A) + 8f)) ? ((!(rect.Position.Y >= 164f)) ? Vector2.Down : Vector2.Up) : Vector2.Left
		};
		AddChild(new Type295_x(field15764_A)
		{
			Name = "DealPointer"
		}, forceReadableName: false, InternalMode.Disabled);
	}

	private List<Type1848_A> Method16328_A(Type1218_G P_0)
	{
		List<Type1848_A> list = new List<Type1848_A>();
		foreach (Type1309_U item in P_0.Shelf.OrderBy((Type1309_U type1309_U) => type1309_U.Slot))
		{
			list.Add(new Type1848_A
			{
				field15731_A = item,
				field15732_A = Type1161_t.Method11169_A(item.DefId),
				field15733_A = item.Cond,
				field15734_a = item.Fungsi,
				field15735_B = item.Asli,
				field15736_A = P_0.Method11984_C(item),
				field15737_A = P_0.Method11871_a(item),
				field15738_A = "S" + item.Slot
			});
		}
		Type1308_t project = P_0.Project;
		if (project != null && project.Done)
		{
			list.Add(new Type1848_A
			{
				field15732_A = Type1161_t.Method11169_A(project.Item.DefId),
				field15733_A = project.Item.Cond,
				field15734_a = project.Fungsi,
				field15735_B = project.Asli,
				field15736_A = P_0.ProjectValue,
				field15737_A = P_0.FitOfProject,
				field15738_A = "Desk"
			});
		}
		return list.OrderBy((Type1848_A type1848_A) => (!type1848_A.field15737_A.field11598_B) ? ((!type1848_A.field15737_A.field11596_A) ? (type1848_A.field15737_A.field11597_a ? 1 : 2) : 0) : 3).ToList();
	}

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		field15729_A = null;
		field15730_A = Time.GetTicksMsec();
		Type1113_K collector = sim.Collector;
		if (collector == null || !sim.CollectorHere)
		{
			field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Star, "Klub Antika".ToUpperInvariant(), Type870_c.Method6855_b("Kolektornya sudah pulang. Ia mampir lagi lain hari.")), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		Type841_x.State?.Method6805_A("klub_g_meet");
		Type1114_k collectorWant = sim.CollectorWant;
		string text = Type1161_t.Method11169_A(collectorWant.DefId)?.Name ?? "";
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.AddChild(new Type1959_o(collector.Model, collector.Name, new Vector2(124f, 138f), Type1844_k.Method16313_A(collector))
		{
			SizeFlagsVertical = SizeFlags.ShrinkBegin
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
		Label node = Type1419_p.Method14071_A(collector.Name.ToUpperInvariant(), 34, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		hBoxContainer2.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(collector.Role), 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.ClipText = true;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(Type870_c.Method6855_b("Kepercayaan"), 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1844_k.Method16314_A(sim.Method11849_l(collector.Id)), forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer2.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Type2092_W field15752_A = new Type2092_W
		{
			field17442_A = 24,
			CustomMinimumSize = new Vector2(base.Inner - 190f, 0f)
		};
		vBoxContainer.AddChild(field15752_A, forceReadableName: false, InternalMode.Disabled);
		string field15753_A = (sim.CollectorForOrder ? Type870_c.Method6859_A("Saya datang untuk {0} yang saya pesan. Sudah ada, Mas?", text) : Type870_c.Method6859_A(collector.Ask, text));
		field15752_A.Ready += delegate
		{
			field15752_A.Method18060_A(field15753_A, false);
		};
		int num = (int)Math.Round((sim.CollectorMul - 1.0) * 100.0);
		string text2 = ((num > 0) ? Type870_c.Method6859_A("nilai kolektor + {0}%", num) : Type870_c.Method6855_b("nilai kolektor"));
		if (sim.CollectorForOrder)
		{
			text2 = text2 + "  " + Type870_c.Method6855_b("(termasuk bonus pesanan)");
		}
		if (sim.KlubMarks)
		{
			text2 = text2 + "  ·  " + Type870_c.Method6859_A("yang kurang sedikit ia tawar {0}% lebih murah", (int)Math.Round(15.0));
		}
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(Type870_c.Method6859_A("[b]DICARI[/b]   {0}\n[b]TAWARAN[/b]   {1}", sim.Method11881_A(collectorWant), text2), 23, Type1419_p.field13939_C);
		richTextLabel.CustomMinimumSize = new Vector2(base.Inner - 190f, 0f);
		richTextLabel.Name = "Terms";
		vBoxContainer.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Method17443_C();
		List<Type1848_A> list = Method16328_A(sim);
		Type1848_A type1848_A = list.FirstOrDefault((Type1848_A P_0) => P_0.field15737_A.Sells);
		bool flag = GuidePending && (type1848_A != null || sim.CanTakeOrder);
		if (flag)
		{
			string text3 = ((type1848_A != null) ? Type870_c.Method6859_A("Ia minta: {0}. [b]{1}[/b] ({2}) memenuhinya: [b]cocok[/b]. Tekan tombol di barisnya.", sim.Method11881_A(collectorWant), type1848_A.field15732_A?.Name ?? "", Type1844_k.Method16316_A(type1848_A.field15733_A, type1848_A.field15734_a, type1848_A.field15735_B)) : Type870_c.Method6859_A("Ia minta: {0}. Belum ada barangmu yang cocok. Tekan [b]{1}[/b]: ia kembali {2} hari lagi dan membayar {3}% lebih.", sim.Method11881_A(collectorWant), Type870_c.Method6855_b("Terima Pesanan"), sim.KlubOrderDays, (int)Math.Round(10.0)));
			if (type1848_A != null && type1848_A.field15737_A.field11597_a)
			{
				text3 = Type870_c.Method6859_A("Ia minta: {0}. [b]{1}[/b] ({2}) kurang sedikit, tetapi ia mau menawar. Tekan tombol di barisnya.", sim.Method11881_A(collectorWant), type1848_A.field15732_A?.Name ?? "", Type1844_k.Method16316_A(type1848_A.field15733_A, type1848_A.field15734_a, type1848_A.field15735_B));
			}
			Type1689_d type1689_d = new Type1689_d(text3, false, base.Inner - 260f);
			type1689_d.A(delegate
			{
				Type841_x.State?.Method6805_A("klub_g_deal");
				Method17440_b();
			});
			field16891_A.AddChild(type1689_d, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		if (list.Count == 0)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada barang jadi di rak pajang atau di Meja Proyek."), 23, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1848_A field15755_A in list)
		{
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Item_" + field15755_A.field15738_A, sim.KlubMarks && field15755_A.field15737_A.field11596_A);
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
			type2088_v.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(Type1976_Q.Method17414_A(field15755_A.field15732_A, 64f), forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(2);
			vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
			hBoxContainer4.AddChild(Type1419_p.Method14071_A(field15755_A.field15732_A?.Name ?? "", 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(Type2049_R.Method17855_A((field15755_A.field15731_A != null) ? Type870_c.Method6859_A("Rak {0}", field15755_A.field15731_A.Slot / 3 + 1) : Type870_c.Method6855_b("Meja Proyek"), Type1419_p.field13952_i, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
			if (sim.KlubMarks && field15755_A.field15737_A.field11596_A)
			{
				hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("COCOK"), Type1419_p.field13946_f, Type1419_p.field13955_K, 15, Type1472_V.Kind.Check), forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer3.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
			Label label3 = Type1419_p.Method14071_A(Type1844_k.Method16316_A(field15755_A.field15733_A, field15755_A.field15734_a, field15755_A.field15735_B) + "  ·  " + Type870_c.Method6859_A("nilai kolektor {0}", Type1077_y.Method10139_A(field15755_A.field15736_A)), 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label3.ClipText = true;
			vBoxContainer3.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h = null;
			if (field15755_A.field15737_A.field11598_B)
			{
				Label label4 = Type1419_p.Method14071_A(Type870_c.Method6855_b("bukan yang ia cari"), 19, Type1419_p.field13941_D, true, HorizontalAlignment.Left);
				label4.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				hBoxContainer3.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
			}
			else if (sim.KlubMarks)
			{
				if (field15755_A.field15737_A.Sells)
				{
					if (field15755_A.field15737_A.field11597_a)
					{
						Label label5 = Type1419_p.Method14071_A(Type870_c.Method6859_A("{0}: ia menawar", sim.Method11882_A(field15755_A.field15737_A)), 18, Type1419_p.field13950_h.Darkened(0.2f), true, HorizontalAlignment.Left);
						label5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
						hBoxContainer4.AddChild(label5, forceReadableName: false, InternalMode.Disabled);
					}
					type1446_h = Type1976_Q.Method17419_A(Type870_c.Method6859_A("Jual {0}", Type1077_y.Method10139_A(sim.Method11874_A(field15755_A.field15736_A, field15755_A.field15737_A.field11597_a))), BtnStyle.Yellow, delegate
					{
						Method16332_A(field15755_A);
					}, "Sell_" + field15755_A.field15738_A, 240f);
				}
				else
				{
					Label label6 = Type1419_p.Method14071_A(sim.Method11882_A(field15755_A.field15737_A), 18, Type1419_p.field13948_g, true, HorizontalAlignment.Left);
					label6.SizeFlagsVertical = SizeFlags.ShrinkCenter;
					hBoxContainer4.AddChild(label6, forceReadableName: false, InternalMode.Disabled);
				}
			}
			else
			{
				type1446_h = Type1976_Q.Method17419_A(Type870_c.Method6855_b("Tawarkan"), (field15755_A == type1848_A && flag) ? BtnStyle.Yellow : BtnStyle.Cream, delegate
				{
					Method16332_A(field15755_A);
				}, "Offer_" + field15755_A.field15738_A, 170f);
			}
			if (type1446_h != null)
			{
				type1446_h.field14069_A = "";
				hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
				if (flag && field15755_A == type1848_A)
				{
					field15729_A = type1446_h;
				}
			}
			vBoxContainer2.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		if (list.Count <= 3)
		{
			field16891_A.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			ScrollContainer scrollContainer = new ScrollContainer
			{
				CustomMinimumSize = new Vector2(0f, 298f),
				HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
				FollowFocus = false,
				Name = "List"
			};
			MarginContainer marginContainer = Type1419_p.Method14079_A(vBoxContainer2, 4, 4, 14, 6);
			marginContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			scrollContainer.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(Type1419_p.Method14084_A(scrollContainer), forceReadableName: false, InternalMode.Disabled);
		}
		if (sim.CollectorForOrder)
		{
			string text4 = ((Method16330_a(sim) >= 2) ? Type870_c.Method6855_b("Kalau sampai jam tutup tidak ada yang cocok, pesanannya batal dan Kepercayaannya turun satu.") : Type870_c.Method6855_b("Kalau sampai jam tutup tidak ada yang cocok, pesanannya batal."));
			Control control = Type1976_Q.Method17418_A(Type1472_V.Kind.Clock, text4, Type1419_p.field13952_i, base.Inner);
			control.Name = "OrderNote";
			field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(14);
		hBoxContainer5.Alignment = BoxContainer.AlignmentMode.End;
		if (sim.CanTakeOrder)
		{
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6859_A("Terima Pesanan: kembali {0} hari lagi, +{1}%", sim.KlubOrderDays, (int)Math.Round(10.0)), (flag && type1848_A == null) ? BtnStyle.Yellow : BtnStyle.Cream, 24, Method16334_B);
			type1446_h2.Name = "TakeOrder";
			type1446_h2.field14069_A = "";
			hBoxContainer5.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			if (flag && type1848_A == null)
			{
				field15729_A = type1446_h2;
			}
		}
		Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tidak Dulu"), BtnStyle.Cream, 24, base.Method14116_C);
		type1446_h3.Name = "NotNow";
		hBoxContainer5.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
	}

	private static int Method16330_a(Type1218_G P_0)
	{
		if (!P_0.KlubWords)
		{
			return (!P_0.KlubMarks) ? 1 : 0;
		}
		return 2;
	}

	private Type1848_A Method16331_A(Type1218_G P_0, Type1848_A P_1)
	{
		if (P_1.field15731_A == null)
		{
			Type1308_t project = P_0.Project;
			if (project == null || !project.Done)
			{
				return null;
			}
			return P_1;
		}
		if (!P_0.Shelf.Contains(P_1.field15731_A))
		{
			return null;
		}
		return P_1;
	}

	private void Method16332_A(Type1848_A P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (base.IsClosing || sim == null || !sim.CollectorHere || Method16331_A(sim, P_0) == null)
		{
			return;
		}
		Type1113_K collector = sim.Collector;
		string text = P_0.field15732_A?.Name ?? "";
		Type1115_L type1115_L = ((P_0.field15731_A != null) ? sim.Method11871_a(P_0.field15731_A) : sim.FitOfProject);
		long num = sim.Method11874_A(P_0.field15736_A, type1115_L.field11597_a);
		if (sim.KlubWords)
		{
			Type2106_T type2106_T = new Type2106_T(Type870_c.Method6859_A("Tawarkan {0}?", text), Type870_c.Method6859_A("{0} memeriksanya dulu. Kalau cocok dengan yang ia cari, ia langsung membelinya seharga {1}, di luar laba hari ini.", collector.Name, Type1077_y.Method10139_A(num)), Type870_c.Method6855_b("Tawarkan"), delegate
			{
				Method16333_A(P_0, true);
			});
			type2106_T.field13976_A = 760f;
			type2106_T.Method14110_B();
			return;
		}
		if (!type1115_L.Sells)
		{
			Type841_x.Audio?.Method561_A("ui_error", -6f);
			field16894_A = Type870_c.Method6859_A("{0}: {1} ({2})", collector.Name, Type870_c.Method6855_b(collector.Refused), sim.Method11882_A(type1115_L));
			field16895_B = true;
			Method17440_b();
			return;
		}
		Type841_x.Audio?.Method561_A("ui_click", -6f);
		Type2106_T type2106_T2 = new Type2106_T(Type870_c.Method6859_A("Jual {0}?", text), Type870_c.Method6859_A("{0} membayar {1}. Barangnya tidak kembali. Uangnya masuk kas, di luar laba hari ini.", collector.Name, Type1077_y.Method10139_A(num)), Type870_c.Method6855_b("Jual"), delegate
		{
			Method16333_A(P_0, false);
		}, null, BtnStyle.Yellow, Type1472_V.Kind.Coin);
		type2106_T2.field13976_A = 720f;
		type2106_T2.Method14110_B();
	}

	private void Method16333_A(Type1848_A P_0, bool P_1)
	{
		Type1218_G field15759_A = Type841_x.Sim;
		if (base.IsClosing || field15759_A == null || !field15759_A.CollectorHere || Method16331_A(field15759_A, P_0) == null)
		{
			return;
		}
		Type1113_K collector = field15759_A.Collector;
		string field15760_A = P_0.field15732_A?.Name ?? "";
		Type1115_L type1115_L = ((P_0.field15731_A != null) ? field15759_A.Method11871_a(P_0.field15731_A) : field15759_A.FitOfProject);
		List<string> list = new List<string>();
		if (P_1)
		{
			list.Add(Type870_c.Method6859_A("{0} mengangkat {1} itu ke dekat jendela, membuka tutup belakangnya, dan lama sekali tidak berkata apa-apa.", collector.Name, field15760_A));
		}
		long field15761_A = ((P_0.field15731_A != null) ? field15759_A.Method11877_b(P_0.field15731_A) : field15759_A.Method11878_u());
		if (field15761_A <= 0)
		{
			if (!P_1)
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
				Method17440_b();
				return;
			}
			list.Add(Type870_c.Method6855_b(collector.Refused) + "\n" + Type870_c.Method6859_A("({0})", field15759_A.Method11882_A(type1115_L)));
			Method14116_C();
			Type1858_f type1858_f = new Type1858_f(collector, list, null, Type870_c.Method6855_b("Baik"));
			type1858_f.A(delegate
			{
				Callable.From(delegate
				{
					if (Type841_x.Sim == field15759_A && field15759_A.CollectorHere)
					{
						new Type1847_K().Method14110_B();
					}
				}).CallDeferred();
			});
			Callable.From(type1858_f.Method14110_B).CallDeferred();
			return;
		}
		Type841_x.State?.Method6805_A("klub_g_deal");
		string[] sold = collector.Sold;
		foreach (string text in sold)
		{
			list.Add(Type870_c.Method6859_A(text, field15760_A));
		}
		string text2 = Type870_c.Method6859_A("{0} terjual {1}. Kepercayaan naik.", field15760_A, Type1077_y.Method10139_A(field15761_A));
		Method14116_C();
		Type1858_f type1858_f2 = new Type1858_f(collector, list, text2, Type870_c.Method6855_b("Sampai jumpa"));
		type1858_f2.field15778_a = field15759_A.Method11849_l(collector.Id);
		type1858_f2.A(delegate
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} terjual {1}.", field15760_A, Type1077_y.Method10139_A(field15761_A)), ToastKind.Money, "resto_sold");
		});
		Callable.From(type1858_f2.Method14110_B).CallDeferred();
	}

	private void Method16334_B()
	{
		Type1218_G sim = Type841_x.Sim;
		if (!base.IsClosing && sim != null && sim.CanTakeOrder)
		{
			Type1113_K collector = sim.Collector;
			Type1300_R type1300_R = sim.Method11880_V();
			if (type1300_R == null)
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
				Method17440_b();
				return;
			}
			Type841_x.State?.Method6805_A("klub_g_deal");
			string text = Type1161_t.Method11169_A(type1300_R.Want.DefId)?.Name ?? "";
			Method14116_C();
			Callable.From(new Type1858_f(collector, new List<string> { Type870_c.Method6859_A(collector.Ordered, text, sim.KlubOrderDays) }, Type870_c.Method6859_A("Pesanan dicatat: {0}. Ia kembali hari ke-{1}. Lihat di kartu Rak Pajang.", sim.Method11881_A(type1300_R.Want), type1300_R.DueDay), Type870_c.Method6855_b("Baik")).Method14110_B).CallDeferred();
		}
	}

	public bool Method16335_A(string P_0)
	{
		Type1446_h type1446_h = Method17444_A("Sell_" + P_0) ?? Method17444_A("Offer_" + P_0);
		if (type1446_h == null || type1446_h.Disabled)
		{
			return false;
		}
		type1446_h.EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1849_a.field15739_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1849_a.field15740_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1849_a.field15741_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1849_a.field15742_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1849_a.field15739_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1849_a.field15740_a && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1849_a.field15741_B && P_1.Count == 0)
		{
			Method16334_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1849_a.field15742_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16335_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1849_a.field15739_A)
		{
			return true;
		}
		if (method == Type1849_a.field15740_a)
		{
			return true;
		}
		if (method == Type1849_a.field15741_B)
		{
			return true;
		}
		if (method == Type1849_a.field15742_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1850_B.field15745_B)
		{
			field15729_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1850_B.field15746_b)
		{
			field15730_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1850_B.field15743_A)
		{
			value = VariantUtils.CreateFrom<Type1689_d>(Strip);
			return true;
		}
		if (name == Type1850_B.field15744_a)
		{
			value = VariantUtils.CreateFrom<Control>(GuideTarget);
			return true;
		}
		if (name == Type1850_B.field15745_B)
		{
			value = VariantUtils.CreateFrom(in field15729_A);
			return true;
		}
		if (name == Type1850_B.field15746_b)
		{
			value = VariantUtils.CreateFrom(in field15730_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1850_B.field15745_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1850_B.field15746_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1850_B.field15743_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1850_B.field15744_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1850_B.field15745_B, Variant.From(in field15729_A));
		P_0.AddProperty(Type1850_B.field15746_b, Variant.From(in field15730_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1850_B.field15745_B, out var value))
		{
			field15729_A = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1850_B.field15746_b, out var value2))
		{
			field15730_A = value2.As<ulong>();
		}
	}
}
