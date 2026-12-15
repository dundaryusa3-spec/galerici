using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_Q;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_g;

[ScriptPath("res://src/Bench/RepairReport.cs")]
public class RepairReport : Type1422_Q
{
	public class Type738_A : Type1423_A
	{
		public static readonly StringName field7079_A = "Build";

		public static readonly StringName field7080_a = "Confirm";

		public static readonly StringName field7081_B = "Retry";

		public static readonly StringName field7082_b = "RevealCause";

		public static readonly StringName field7083_C = "GoBack";

		public static readonly StringName field7084_c = "BuildFree";

		public static readonly StringName field7085_D = "BuildResto";
	}

	public class Type739_a : Type1424_a
	{
		public static readonly StringName field7086_A = "Offer";

		public static readonly StringName field7087_a = "_done";

		public static readonly StringName field7088_B = "_offer";

		public static readonly StringName field7089_b = "_freeFound";

		public static readonly StringName field7090_C = "_offerHead";

		public static readonly StringName field7091_c = "_offerSub";
	}

	public class Type740_B : Type1425_B
	{
	}

	[CompilerGenerated]
	private sealed class Type744_D
	{
		public Type1087_B[] field7110_A;

		public HBoxContainer field7111_A;

		public Type1459_U field7112_A;

		public float field7113_A;

		public Label field7114_A;

		public Type1459_U field7115_a;

		public float field7116_a;

		public Label field7117_a;

		public Type745_Q field7118_A;

		internal bool Method5746_A(int P_0)
		{
			return field7110_A[P_0].Weight > 0f;
		}

		internal (Type1459_U bar, Label pct) Method5747_A(string P_0, Color P_1)
		{
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
			Label label = Type1419_p.Method14071_A(P_0, 30, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
			label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A("0%", 46, Type1419_p.field13939_C, false, HorizontalAlignment.Right, true);
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Type1459_U type1459_U = new Type1459_U
			{
				field14137_a = true,
				field14140_B = false,
				field14138_A = P_1,
				field14139_a = new Color(0f, 0f, 0f, 0.18f),
				CustomMinimumSize = new Vector2(240f, 22f)
			};
			vBoxContainer.AddChild(type1459_U, forceReadableName: false, InternalMode.Disabled);
			field7111_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			return (bar: type1459_U, pct: label2);
		}

		internal void Method5748_A(float P_0)
		{
			field7112_A.Value = field7113_A * P_0;
			field7114_A.Text = Type1077_y.Method10146_B(field7113_A * P_0);
			field7115_a.Value = field7116_a * P_0;
			field7117_a.Text = Type1077_y.Method10146_B(field7116_a * P_0);
		}

		internal void Method5749_A()
		{
			field7118_A.Method5751_A();
			Type841_x.Audio?.Method561_A("stamp", -2f);
			Type841_x.Audio?.Method561_A("repair_success", -4f);
		}
	}

	[CompilerGenerated]
	private Action field7070_A;

	[CompilerGenerated]
	private Action field7071_a;

	[CompilerGenerated]
	private Action field7072_B;

	private readonly Type863_A field7073_A;

	private bool field7074_A;

	private Type1414_L field7075_A;

	private RichTextLabel field7076_A;

	private Label field7077_A;

	private Label field7078_a;

	public Type1414_L Offer => field7075_A;

	[SpecialName]
	[CompilerGenerated]
	public new void A(Action P_0)
	{
		Action action = field7070_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7070_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public new void a(Action P_0)
	{
		Action action = field7070_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7070_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action P_0)
	{
		Action action = field7071_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7071_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action P_0)
	{
		Action action = field7071_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7071_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(Action P_0)
	{
		Action action = field7072_B;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7072_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void c(Action P_0)
	{
		Action action = field7072_B;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7072_B, value, action2);
		}
		while ((object)action != action2);
	}

	public RepairReport()
	{
	}

	public RepairReport(Type863_A P_0)
	{
		field7073_A = P_0;
		field13976_A = 900f;
		field13974_a = false;
		field13975_B = false;
		field13979_A = "paper_rustle";
	}

	public static float Method5705_A(Type863_A P_0)
	{
		if (P_0.Free != null)
		{
			return Type1106_j.Method10756_d(P_0);
		}
		Type1087_B[] steps = P_0.Steps;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < steps.Length; i++)
		{
			num += ((i < P_0.StepScores.Count) ? P_0.StepScores[i] : 0f) * steps[i].Weight;
			num2 += steps[i].Weight;
		}
		if (!(num2 <= 0f))
		{
			return num / num2;
		}
		return 0f;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		if (field7073_A == null)
		{
			return;
		}
		if (field7073_A.Free != null)
		{
			Method5712_a(P_0);
			return;
		}
		if (field7073_A.Resto != null)
		{
			Method5713_B(P_0);
			return;
		}
		Type1087_B[] steps = field7073_A.Steps;
		float num = Method5705_A(field7073_A);
		bool field7104_A = num < 0.3f;
		Color field14138_A = MiniGame.Method5673_c(num);
		P_0.AddThemeConstantOverride("separation", 10);
		P_0.AddChild(Method14115_A(field7073_A.IsPc ? Type870_c.Method6855_b("LAPORAN RAKITAN") : Type870_c.Method6855_b("LAPORAN SERVIS"), "TICKET " + Type1077_y.Method10145_A(field7073_A.No)), forceReadableName: false, InternalMode.Disabled);
		string value = Type870_c.Method6855_b(field7073_A.Device.Name);
		string text2;
		if (field7073_A.IsPc)
		{
			string value2 = field7073_A.Pc.Parts.Method10881_A(PcSlot.Gpu)?.Full ?? Type870_c.Method6855_b("grafis bawaan");
			string text = ((field7073_A.Pc.Needs.Count > 0) ? Type870_c.Method6859_A("Tes Nyala: {0}", string.Join(" · ", field7073_A.Pc.NeedDefs.Select((Type1156_r type1156_r) => (Type870_c.Method6862_E(type1156_r.Name) ? Type870_c.Method6855_b(type1156_r.Name) : type1156_r.Name) + " " + Type1139_p.Method10922_A(field7073_A.Pc.Parts, type1156_r).field11690_A))) : Type870_c.Method6855_b("Rakitan toko untuk dipajang."));
			text2 = $"[b]{value}[/b]  ·  {field7073_A.Pc.Parts.Method10881_A(PcSlot.Cpu)?.Full}, {value2}, {field7073_A.Pc.Parts.Method10881_A(PcSlot.Ram)?.Gb} GB\n" + Type1419_p.Method14091_A(text, Type1419_p.field13940_c);
		}
		else
		{
			string text3 = Type870_c.Method6859_A("Temuan: {0}", Type870_c.Method6855_b(field7073_A.Fault.Diagnosis));
			text2 = $"[b]{value}[/b]  ·  {Type870_c.Method6855_b(field7073_A.Fault.Name)}\n{Type1419_p.Method14091_A(text3, Type1419_p.field13940_c)}";
		}
		P_0.AddChild(Type1419_p.Method14074_A(text2), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(5);
		P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		for (int num2 = 0; num2 < steps.Length; num2++)
		{
			float num3 = ((num2 < field7073_A.StepScores.Count) ? field7073_A.StepScores[num2] : 0f);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			Label label = Type1419_p.Method14071_A($"{num2 + 1}.", 25, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
			label.CustomMinimumSize = new Vector2(34f, 0f);
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A(Type870_c.Method6855_b(steps[num2].Title), 25, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label2.ClipText = true;
			label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			Type1459_U type1459_U = new Type1459_U
			{
				field14137_a = true,
				field14140_B = false,
				field14138_A = MiniGame.Method5673_c(num3),
				field14139_a = new Color(0f, 0f, 0f, 0.16f),
				field14141_A = 6f,
				CustomMinimumSize = new Vector2(130f, 14f),
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
			type1459_U.Value = num3;
			hBoxContainer.AddChild(type1459_U, forceReadableName: false, InternalMode.Disabled);
			Label label3 = Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(num3)), 24, MiniGame.Method5673_c(num3).Darkened(0.28f), true, HorizontalAlignment.Right);
			label3.CustomMinimumSize = new Vector2(168f, 0f);
			hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Type1419_p.Method14086_A(hBoxContainer, 0.2f, 0.12f + (float)num2 * 0.07f);
		}
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(22);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(field7073_A.IsPc ? Type870_c.Method6855_b("Kualitas Rakitan") : Type870_c.Method6855_b("Kualitas Servis"), 30, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Type1459_U field7101_A = new Type1459_U
		{
			field14137_a = true,
			field14140_B = false,
			field14138_A = field14138_A,
			field14139_a = new Color(0f, 0f, 0f, 0.18f),
			CustomMinimumSize = new Vector2(380f, 24f)
		};
		vBoxContainer2.AddChild(field7101_A, forceReadableName: false, InternalMode.Disabled);
		object obj;
		if (!field7104_A)
		{
			Type1316_w pc = field7073_A.Pc;
			obj = ((pc != null && pc.Own) ? Type870_c.Method6859_A("PC dipajang di rak selesai dengan harga {0}. Harganya bisa diubah di Toko Komponen.", Type1077_y.Method10139_A(field7073_A.Pc.Ask)) : ((field7073_A.Pc != null) ? Type870_c.Method6859_A("Jasa {0} + komponen {1}, dikurangi uang muka {2}: sisa {3} dibayar saat PC diambil.", Type1077_y.Method10139_A(field7073_A.Pc.Fee), Type1077_y.Method10139_A(field7073_A.Pc.Billed), Type1077_y.Method10139_A(field7073_A.Pc.Deposit), Type1077_y.Method10139_A(field7073_A.Pc.Fee + field7073_A.Pc.Billed - field7073_A.Pc.Deposit)) : Type870_c.Method6859_A("Ongkos servis {0} dibayar saat barang diambil pelanggan.", Type1077_y.Method10139_A(field7073_A.Price))));
		}
		else
		{
			obj = Type870_c.Method6855_b("Perbaikan gagal. Pelanggan tidak akan membayar dan reputasi toko turun.");
		}
		vBoxContainer2.AddChild(Type1419_p.Method14073_A((string)obj, 23, field7104_A ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label field7102_A = Type1419_p.Method14071_A("0%", 76, Type1419_p.field13939_C, false, HorizontalAlignment.Right, true);
		field7102_A.CustomMinimumSize = new Vector2(170f, 0f);
		field7102_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(field7102_A, forceReadableName: false, InternalMode.Disabled);
		Type745_Q field7103_A = new Type745_Q
		{
			field7119_A = Type870_c.Method6855_b(Type1207_C.Method11547_a(num)),
			field7120_A = field14138_A.Darkened(0.22f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer2.AddChild(field7103_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		List<IGrouping<string, Type1087_B>> list = (from type1087_B in steps
			where !string.IsNullOrEmpty(type1087_B.Part)
			group type1087_B by type1087_B.Part).ToList();
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(field7073_A.IsPc ? Type870_c.Method6855_b("Komponen:") : Type870_c.Method6855_b("Part terpakai:"), 25, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		if (field7073_A.IsPc)
		{
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} buah, modal {1}", field7073_A.Pc.Parts.Method10884_a().Count, Type1077_y.Method10139_A(field7073_A.Pc.PartsCost)), 25, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (list.Count == 0)
		{
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("tidak ada"), 25, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (IGrouping<string, Type1087_B> item in list)
		{
			Type1091_D type1091_D = Type1082_a.Method10206_b(item.Key);
			if (type1091_D != null)
			{
				hBoxContainer3.AddChild(Type1419_p.Method14076_A(Type1082_a.Method10211_E(type1091_D.Id), 40f), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer3.AddChild(Type1419_p.Method14071_A($"{Type870_c.Method6855_b(type1091_D.Name)} ×{item.Count()}", 25, Type1419_p.field13939_C, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer3.AddChild(Type1419_p.Method14080_A(6f), forceReadableName: false, InternalMode.Disabled);
			}
		}
		P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		if (field7104_A && Type1413_P.Available)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.Method12129_l(field7073_A))
			{
				field7075_A = new Type1414_L(Type870_c.Method6855_b("Tonton"), () => !field7074_A && (Type841_x.Sim?.Method12129_l(field7073_A) ?? false), Method5708_B)
				{
					field13885_A = 1.3f,
					field13891_a = Type870_c.Method6855_b("Ulangi")
				};
				P_0.AddChild(Type1414_L.Method14039_A(Type870_c.Method6855_b("Ulangi servis ini"), Type1413_P.Method14019_A(Type870_c.Method6855_b("Tonton satu iklan sponsor: semua langkah diulang dari awal, part yang terpakai kembali ke laci."), Type870_c.Method6855_b("Jatah Pendukung: semua langkah diulang dari awal, part yang terpakai kembali ke laci.")), field7075_A), forceReadableName: false, InternalMode.Disabled);
			}
		}
		P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 34, Method5707_a);
		type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		type1446_h.CustomMinimumSize = new Vector2(300f, 0f);
		P_0.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		float num4 = 0f;
		Tween tween = CreateTween();
		tween.TweenInterval(0.25 + (double)steps.Length * 0.07);
		tween.TweenMethod(Callable.From(delegate(float num5)
		{
			field7101_A.Value = num5;
			field7102_A.Text = Type1077_y.Method10146_B(num5);
		}), num4, num, 0.699999988079071).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenCallback(Callable.From(delegate
		{
			field7103_A.Method5751_A();
			Type841_x.Audio?.Method561_A("stamp", -2f);
			Type841_x.Audio?.Method561_A(field7104_A ? "repair_fail" : "repair_success", -4f);
		}));
	}

	private void Method5707_a()
	{
		if (field7074_A)
		{
			return;
		}
		Type1414_L type1414_L = field7075_A;
		if (type1414_L == null || !type1414_L.Pending)
		{
			field7074_A = true;
			Method14116_C();
			Type814_X.Method6304_A(field7070_A, delegate(Action P_0)
			{
				P_0();
			});
		}
	}

	private void Method5708_B()
	{
		if (!field7074_A && Type841_x.Sim != null && Type841_x.Sim.Method12130_M(field7073_A))
		{
			field7074_A = true;
			Method14116_C();
			Type814_X.Method6304_A(field7072_B, delegate(Action P_0)
			{
				P_0();
			});
		}
	}

	private void Method5709_b()
	{
		if (!field7074_A && Type841_x.Sim != null && Type841_x.Sim.Method12132_N(field7073_A))
		{
			Type1101_H type1101_H = Type1106_j.Method10748_a(field7073_A);
			if (field7076_A != null)
			{
				field7076_A.Text = Method5710_A(true, type1101_H);
			}
			if (field7077_A != null)
			{
				field7077_A.Text = Type870_c.Method6855_b("Petunjuk sponsor");
			}
			if (field7078_a != null)
			{
				field7078_a.Text = Type870_c.Method6855_b("Penyebabnya tertulis di atas. Kembali ke meja dan perbaiki.");
			}
			Type841_x.Audio?.Method561_A("pen_scribble", -6f);
			if (Type841_x.Root != null && Type841_x.Root.Method6500_J())
			{
				Type792_W.Method6065_C(Type1041_u.Slot);
			}
		}
	}

	private string Method5710_A(bool P_0, Type1101_H P_1)
	{
		bool flag = Type1106_j.Method10751_b(field7073_A);
		string text = (flag ? Type870_c.Method6859_A("Penyebab: {0}", Type870_c.Method6855_b(P_1?.Finding) ?? "-") : (P_0 ? Type870_c.Method6859_A("Petunjuk: {0}", Type870_c.Method6855_b(P_1?.Finding) ?? "-") : Type870_c.Method6859_A("Tes akhir: {0}", Type1106_j.Method10755_D(field7073_A))));
		return $"[b]{Type870_c.Method6855_b(field7073_A.Device.Name)}[/b]  ·  {Type870_c.Method6855_b(field7073_A.Fault.Name)}\n{Type1419_p.Method14091_A(text, flag ? Type1419_p.field13940_c : Type1419_p.field13948_g)}";
	}

	private void Method5711_C()
	{
		if (field7074_A)
		{
			return;
		}
		Type1414_L type1414_L = field7075_A;
		if (type1414_L == null || !type1414_L.Pending)
		{
			field7074_A = true;
			Method14116_C();
			Type814_X.Method6304_A(field7071_a, delegate(Action P_0)
			{
				P_0();
			});
		}
	}

	private void Method5712_a(VBoxContainer P_0)
	{
		Type1105_J free = field7073_A.Free;
		Type1101_H type1101_H = Type1106_j.Method10748_a(field7073_A);
		bool flag = Type1106_j.Method10751_b(field7073_A);
		float num = Type1106_j.Method10756_d(field7073_A);
		bool field7109_A = num < 0.3f;
		Color field14138_A = MiniGame.Method5673_c(num);
		P_0.AddThemeConstantOverride("separation", 10);
		P_0.AddChild(Method14115_A(Type870_c.Method6855_b("LAPORAN SERVIS"), "TICKET " + Type1077_y.Method10145_A(field7073_A.No)), forceReadableName: false, InternalMode.Disabled);
		field7076_A = Type1419_p.Method14074_A(Method5710_A(field7073_A.AdHint, type1101_H));
		field7076_A.Name = "FreeFound";
		P_0.AddChild(field7076_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(5);
		P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		List<Type1104_i> list = Type1106_j.Method10757_E(field7073_A);
		int num2 = Math.Max(0, list.Count - 7);
		if (num2 > 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("... {0} tindakan sebelumnya", num2), 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		if (list.Count == 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada yang dikerjakan."), 25, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		for (int i = num2; i < list.Count; i++)
		{
			float score = list[i].Score;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			Label label = Type1419_p.Method14071_A($"{i + 1}.", 25, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
			label.CustomMinimumSize = new Vector2(34f, 0f);
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A(Type1106_j.Method10746_A(list[i]), 25, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label2.ClipText = true;
			label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			Type1459_U type1459_U = new Type1459_U
			{
				field14137_a = true,
				field14140_B = false,
				field14138_A = MiniGame.Method5673_c(score),
				field14139_a = new Color(0f, 0f, 0f, 0.16f),
				field14141_A = 6f,
				CustomMinimumSize = new Vector2(130f, 14f),
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
			type1459_U.Value = score;
			hBoxContainer.AddChild(type1459_U, forceReadableName: false, InternalMode.Disabled);
			Label label3 = Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(score)), 24, MiniGame.Method5673_c(score).Darkened(0.28f), true, HorizontalAlignment.Right);
			label3.CustomMinimumSize = new Vector2(168f, 0f);
			hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Type1419_p.Method14086_A(hBoxContainer, 0.2f, 0.12f + (float)(i - num2) * 0.07f);
		}
		int num3 = Type1106_j.Method10753_c(field7073_A);
		if (flag && num3 > 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} komponen sehat ikut diganti  (-{1})", num3, Type1077_y.Method10146_B(0.08f * (float)Math.Min(3, num3))), 23, Type1419_p.field13948_g, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(22);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kualitas Servis"), 30, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Type1459_U field7106_A = new Type1459_U
		{
			field14137_a = true,
			field14140_B = false,
			field14138_A = field14138_A,
			field14139_a = new Color(0f, 0f, 0f, 0.18f),
			CustomMinimumSize = new Vector2(380f, 24f)
		};
		vBoxContainer2.AddChild(field7106_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14073_A(field7109_A ? Type870_c.Method6855_b("Kerusakannya belum beres. Kalau diserahkan begini, pelanggan tidak membayar dan reputasi toko turun.") : Type870_c.Method6859_A("Ongkos servis {0} dibayar saat barang diambil pelanggan.", Type1077_y.Method10139_A(field7073_A.Price)), 23, field7109_A ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label field7107_A = Type1419_p.Method14071_A("0%", 76, Type1419_p.field13939_C, false, HorizontalAlignment.Right, true);
		field7107_A.CustomMinimumSize = new Vector2(170f, 0f);
		field7107_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(field7107_A, forceReadableName: false, InternalMode.Disabled);
		Type745_Q field7108_A = new Type745_Q
		{
			field7119_A = Type870_c.Method6855_b(Type1207_C.Method11547_a(num)),
			field7120_A = field14138_A.Darkened(0.22f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer2.AddChild(field7108_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		List<IGrouping<string, Type1104_i>> list2 = (from type1104_i in free.Log
			where !string.IsNullOrEmpty(type1104_i.Part)
			group type1104_i by type1104_i.Part).ToList();
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Part terpakai:"), 25, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		if (list2.Count == 0)
		{
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("tidak ada"), 25, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (IGrouping<string, Type1104_i> item in list2)
		{
			Type1091_D type1091_D = Type1082_a.Method10206_b(item.Key);
			if (type1091_D != null)
			{
				hBoxContainer3.AddChild(Type1419_p.Method14076_A(Type1082_a.Method10211_E(type1091_D.Id), 40f), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer3.AddChild(Type1419_p.Method14071_A($"{Type870_c.Method6855_b(type1091_D.Name)} ×{item.Count()}", 25, Type1419_p.field13939_C, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer3.AddChild(Type1419_p.Method14080_A(6f), forceReadableName: false, InternalMode.Disabled);
			}
		}
		P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		if (!flag && !free.Guided && type1101_H != null && Type1413_P.Available)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.Method12131_m(field7073_A))
			{
				field7075_A = new Type1414_L(Type870_c.Method6855_b("Tonton"), () => !field7074_A && (Type841_x.Sim?.Method12131_m(field7073_A) ?? false), Method5709_b)
				{
					field13885_A = 1.3f,
					field13891_a = Type870_c.Method6855_b("Minta")
				};
				PanelContainer panelContainer = Type1414_L.Method14039_A(Type870_c.Method6855_b("Buntu? Minta petunjuk"), Type1413_P.Method14019_A(Type870_c.Method6855_b("Tonton satu iklan sponsor: penyebab kerusakannya disebut di laporan ini."), Type870_c.Method6855_b("Jatah Pendukung: penyebab kerusakannya disebut di laporan ini.")), field7075_A);
				field7077_A = panelContainer.FindChild("SponsorHead", recursive: true, owned: false) as Label;
				field7078_a = panelContainer.FindChild("SponsorSub", recursive: true, owned: false) as Label;
				P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			}
		}
		P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(16);
		hBoxContainer4.Alignment = BoxContainer.AlignmentMode.Center;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Kembali ke Meja"), BtnStyle.Cream, 30, Method5711_C);
		type1446_h.CustomMinimumSize = new Vector2(280f, 0f);
		hBoxContainer4.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(field7109_A ? Type870_c.Method6855_b("Serahkan Apa Adanya") : Type870_c.Method6855_b("Selesai"), (!field7109_A) ? BtnStyle.Yellow : BtnStyle.Red, field7109_A ? 30 : 34, Method5707_a);
		type1446_h2.CustomMinimumSize = new Vector2(300f, 0f);
		hBoxContainer4.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		Tween tween = CreateTween();
		tween.TweenInterval(0.25 + (double)Math.Min(7, list.Count) * 0.07);
		tween.TweenMethod(Callable.From(delegate(float num4)
		{
			field7106_A.Value = num4;
			field7107_A.Text = Type1077_y.Method10146_B(num4);
		}), 0f, num, 0.699999988079071).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenCallback(Callable.From(delegate
		{
			field7108_A.Method5751_A();
			Type841_x.Audio?.Method561_A("stamp", -2f);
			Type841_x.Audio?.Method561_A(field7109_A ? "repair_fail" : "repair_success", -4f);
		}));
	}

	private void Method5713_B(VBoxContainer P_0)
	{
		Type744_D CS_0024_003C_003E8__locals33 = new Type744_D();
		Type1308_t resto = field7073_A.Resto;
		Type1160_T type1160_T = Type1161_t.Method11169_A(resto.Item.DefId);
		CS_0024_003C_003E8__locals33.field7110_A = field7073_A.Steps;
		CS_0024_003C_003E8__locals33.field7113_A = Mathf.Clamp((float)(resto.Done ? resto.Fungsi : Math.Max(0, Type1218_G.Method12002_A(resto))) / 100f, 0f, 1f);
		CS_0024_003C_003E8__locals33.field7116_a = Mathf.Clamp((float)resto.Asli / 100f, 0f, 1f);
		Color color = MiniGame.Method5673_c(CS_0024_003C_003E8__locals33.field7113_A);
		P_0.AddThemeConstantOverride("separation", 10);
		P_0.AddChild(Method14115_A(Type870_c.Method6855_b("LAPORAN RESTORASI"), type1160_T?.Name), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14074_A($"[b]{type1160_T?.Name}[/b]  ·  {Type870_c.Method6855_b(type1160_T?.Kind)}, {Type870_c.Method6855_b(type1160_T?.Era)}\n{Type1419_p.Method14091_A(Type870_c.Method6859_A("Tes akhir: {0}", Type870_c.Method6855_b("Menyala dan bekerja normal.")), Type1419_p.field13940_c)}"), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		List<int> list = (from num7 in Enumerable.Range(0, CS_0024_003C_003E8__locals33.field7110_A.Length)
			where CS_0024_003C_003E8__locals33.field7110_A[num7].Weight > 0f
			select num7).ToList();
		bool flag = list.Count > 6;
		GridContainer gridContainer = new GridContainer
		{
			Columns = ((!flag) ? 1 : 2)
		};
		gridContainer.AddThemeConstantOverride("h_separation", 28);
		gridContainer.AddThemeConstantOverride("v_separation", 5);
		P_0.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list[num];
			float num3 = ((num2 < resto.StepScores.Count) ? resto.StepScores[num2] : 0f);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
			hBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			Label label = Type1419_p.Method14071_A($"{num + 1}.", 24, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
			label.CustomMinimumSize = new Vector2(34f, 0f);
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A(Type870_c.Method6855_b(CS_0024_003C_003E8__locals33.field7110_A[num2].Title), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label2.ClipText = true;
			label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			if (!flag)
			{
				Type1459_U type1459_U = new Type1459_U
				{
					field14137_a = true,
					field14140_B = false,
					field14138_A = MiniGame.Method5673_c(num3),
					field14139_a = new Color(0f, 0f, 0f, 0.16f),
					field14141_A = 6f,
					CustomMinimumSize = new Vector2(130f, 14f),
					SizeFlagsVertical = SizeFlags.ShrinkCenter
				};
				type1459_U.Value = num3;
				hBoxContainer.AddChild(type1459_U, forceReadableName: false, InternalMode.Disabled);
			}
			Label label3 = Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(num3)), flag ? 21 : 24, MiniGame.Method5673_c(num3).Darkened(0.28f), true, HorizontalAlignment.Right);
			label3.CustomMinimumSize = new Vector2(flag ? 124 : 168, 0f);
			hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			gridContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Type1419_p.Method14086_A(hBoxContainer, 0.2f, 0.12f + (float)num * 0.05f);
		}
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals33.field7111_A = Type1419_p.Method14077_A(26);
		(CS_0024_003C_003E8__locals33.field7112_A, CS_0024_003C_003E8__locals33.field7114_A) = CS_0024_003C_003E8__locals33.Method5747_A(Type870_c.Method6855_b("Fungsi"), color);
		CS_0024_003C_003E8__locals33.field7114_A.Name = "RestoFungsi";
		(CS_0024_003C_003E8__locals33.field7115_a, CS_0024_003C_003E8__locals33.field7117_a) = CS_0024_003C_003E8__locals33.Method5747_A(Type870_c.Method6855_b("Keaslian"), (CS_0024_003C_003E8__locals33.field7116_a >= 0.85f) ? Type1419_p.field13945_F : ((CS_0024_003C_003E8__locals33.field7116_a >= 0.6f) ? Type1419_p.field13943_E : Type1419_p.field13950_h));
		CS_0024_003C_003E8__locals33.field7117_a.Name = "RestoAsli";
		CS_0024_003C_003E8__locals33.field7118_A = new Type745_Q
		{
			field7119_A = Type870_c.Method6855_b(Type1207_C.Method11547_a(CS_0024_003C_003E8__locals33.field7113_A)),
			field7120_A = color.Darkened(0.22f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		CS_0024_003C_003E8__locals33.field7111_A.AddChild(CS_0024_003C_003E8__locals33.field7118_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(CS_0024_003C_003E8__locals33.field7111_A, forceReadableName: false, InternalMode.Disabled);
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		for (int num4 = 0; num4 < resto.Item.Layers.Count; num4++)
		{
			Type1159_s type1159_s = Type1161_t.Method11170_a(resto.Item.Layers[num4]);
			if (type1159_s != null && type1159_s.Kind != null)
			{
				switch (resto.Parts.ElementAtOrDefault(num4))
				{
				case 1:
					list2.Add(Type870_c.Method6855_b(Type1082_a.Method10206_b(type1159_s.Part)?.Name ?? type1159_s.Part));
					break;
				case 2:
					list3.Add(Type870_c.Method6855_b(Type1161_t.Method11171_B(type1159_s.Kind)));
					break;
				}
			}
		}
		string text = Type870_c.Method6855_b("tidak ada");
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(Type870_c.Method6859_A("[b]Part baru:[/b] {0}   ·   [b]Part lawas:[/b] {1}", (list2.Count > 0) ? string.Join(", ", list2) : text, (list3.Count > 0) ? string.Join(", ", list3) : text), 25);
		richTextLabel.Name = "RestoParts";
		P_0.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		int num5 = Type841_x.Sim?.Method12006_B(resto) ?? 0;
		object obj = num5 switch
		{
			1 => Type870_c.Method6855_b("Belum ada rak pajang: barangnya menunggu di Meja Proyek. Beli rak pajang di menu Upgrade, atau jual barangnya."), 
			2 => Type870_c.Method6855_b("Rak pajang penuh: barangnya menunggu di Meja Proyek sampai ada tempat, atau jual barangnya."), 
			_ => Type870_c.Method6855_b("Barangnya sekarang berdiri di rak pajang lantai atas."), 
		};
		long num6 = Type841_x.Sim?.Method11960_A(resto.Item.DefId, resto.Item.Cond, resto.Done ? resto.Fungsi : ((int)Math.Round(CS_0024_003C_003E8__locals33.field7113_A * 100f)), resto.Asli) ?? 0;
		Label label4 = Type1419_p.Method14073_A((string?)obj + " " + Type870_c.Method6859_A("Nilai kolektor: {0}. Pak loak membayar separuhnya: {1}.", Type1077_y.Method10139_A(num6), Type1077_y.Method10139_A(Type1218_G.Method11855_A(num6))), 23, (num5 == 0) ? Type1419_p.field13940_c : Type1419_p.field13948_g);
		label4.Name = "RestoWhere";
		label4.CustomMinimumSize = new Vector2(field13976_A - 80f, 0f);
		P_0.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 34, Method5707_a);
		type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		type1446_h.CustomMinimumSize = new Vector2(300f, 0f);
		P_0.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Tween tween = CreateTween();
		tween.TweenInterval(0.25 + (double)list.Count * 0.05);
		tween.TweenMethod(Callable.From(delegate(float num7)
		{
			CS_0024_003C_003E8__locals33.field7112_A.Value = CS_0024_003C_003E8__locals33.field7113_A * num7;
			CS_0024_003C_003E8__locals33.field7114_A.Text = Type1077_y.Method10146_B(CS_0024_003C_003E8__locals33.field7113_A * num7);
			CS_0024_003C_003E8__locals33.field7115_a.Value = CS_0024_003C_003E8__locals33.field7116_a * num7;
			CS_0024_003C_003E8__locals33.field7117_a.Text = Type1077_y.Method10146_B(CS_0024_003C_003E8__locals33.field7116_a * num7);
		}), 0f, 1f, 0.699999988079071).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenCallback(Callable.From(delegate
		{
			CS_0024_003C_003E8__locals33.field7118_A.Method5751_A();
			Type841_x.Audio?.Method561_A("stamp", -2f);
			Type841_x.Audio?.Method561_A("repair_success", -4f);
		}));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type738_A.field7079_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type738_A.field7080_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type738_A.field7081_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type738_A.field7082_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type738_A.field7083_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type738_A.field7084_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type738_A.field7085_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type738_A.field7079_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type738_A.field7080_a && P_1.Count == 0)
		{
			Method5707_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type738_A.field7081_B && P_1.Count == 0)
		{
			Method5708_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type738_A.field7082_b && P_1.Count == 0)
		{
			Method5709_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type738_A.field7083_C && P_1.Count == 0)
		{
			Method5711_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type738_A.field7084_c && P_1.Count == 1)
		{
			Method5712_a(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type738_A.field7085_D && P_1.Count == 1)
		{
			Method5713_B(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type738_A.field7079_A)
		{
			return true;
		}
		if (method == Type738_A.field7080_a)
		{
			return true;
		}
		if (method == Type738_A.field7081_B)
		{
			return true;
		}
		if (method == Type738_A.field7082_b)
		{
			return true;
		}
		if (method == Type738_A.field7083_C)
		{
			return true;
		}
		if (method == Type738_A.field7084_c)
		{
			return true;
		}
		if (method == Type738_A.field7085_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type739_a.field7087_a)
		{
			field7074_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type739_a.field7088_B)
		{
			field7075_A = VariantUtils.ConvertTo<Type1414_L>(in value);
			return true;
		}
		if (name == Type739_a.field7089_b)
		{
			field7076_A = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type739_a.field7090_C)
		{
			field7077_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type739_a.field7091_c)
		{
			field7078_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type739_a.field7086_A)
		{
			value = VariantUtils.CreateFrom<Type1414_L>(Offer);
			return true;
		}
		if (name == Type739_a.field7087_a)
		{
			value = VariantUtils.CreateFrom(in field7074_A);
			return true;
		}
		if (name == Type739_a.field7088_B)
		{
			value = VariantUtils.CreateFrom(in field7075_A);
			return true;
		}
		if (name == Type739_a.field7089_b)
		{
			value = VariantUtils.CreateFrom(in field7076_A);
			return true;
		}
		if (name == Type739_a.field7090_C)
		{
			value = VariantUtils.CreateFrom(in field7077_A);
			return true;
		}
		if (name == Type739_a.field7091_c)
		{
			value = VariantUtils.CreateFrom(in field7078_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type739_a.field7087_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type739_a.field7088_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type739_a.field7089_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type739_a.field7090_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type739_a.field7091_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type739_a.field7086_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type739_a.field7087_a, Variant.From(in field7074_A));
		P_0.AddProperty(Type739_a.field7088_B, Variant.From(in field7075_A));
		P_0.AddProperty(Type739_a.field7089_b, Variant.From(in field7076_A));
		P_0.AddProperty(Type739_a.field7090_C, Variant.From(in field7077_A));
		P_0.AddProperty(Type739_a.field7091_c, Variant.From(in field7078_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type739_a.field7087_a, out var value))
		{
			field7074_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type739_a.field7088_B, out var value2))
		{
			field7075_A = value2.As<Type1414_L>();
		}
		if (P_0.TryGetProperty(Type739_a.field7089_b, out var value3))
		{
			field7076_A = value3.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type739_a.field7090_C, out var value4))
		{
			field7077_A = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type739_a.field7091_c, out var value5))
		{
			field7078_a = value5.As<Label>();
		}
	}
}
