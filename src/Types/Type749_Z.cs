using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_G;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

public sealed class Type749_Z : Type294_X
{
	public enum Step
	{
		Intro,
		Probe,
		Volt,
		Time,
		Trigger,
		Read,
		Trace,
		Answer,
		Done
	}

	public const string field7128_A = "scope_tour_done";

	public static bool field7129_A;

	private readonly ScopeGame field7130_A;

	private readonly BenchHud field7131_A;

	private Type289_w field7132_A;

	private Type295_x field7133_A;

	private bool field7134_a;

	private bool field7135_B;

	private string field7136_a;

	private Func<Rect2?> field7137_A;

	private ulong field7138_A;

	[CompilerGenerated]
	private Step field7139_A;

	[CompilerGenerated]
	private ScopeGame.Type521_C field7140_A;

	[CompilerGenerated]
	private Rect2? field7141_A;

	[CompilerGenerated]
	private string field7142_B;

	[CompilerGenerated]
	private bool field7143_b;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field7129_A)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			if (Enabled && Type841_x.State != null)
			{
				return !Type841_x.State.Method6804_B("scope_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field7139_A;
		}
		[CompilerGenerated]
		private set
		{
			field7139_A = value;
		}
	}

	public ScopeGame.Type521_C Point
	{
		[CompilerGenerated]
		get
		{
			return field7140_A;
		}
		[CompilerGenerated]
		private set
		{
			field7140_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field7141_A;
		}
		[CompilerGenerated]
		private set
		{
			field7141_A = value;
		}
	}

	public Rect2? DragFrom => null;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field7142_B;
		}
		[CompilerGenerated]
		private set
		{
			field7142_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field7143_b;
		}
		[CompilerGenerated]
		private set
		{
			field7143_b = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field7138_A <= 2;
			}
			return false;
		}
	}

	public Type289_w CardNow
	{
		get
		{
			if (!CardGone)
			{
				return field7132_A;
			}
			return null;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field7132_A != null && GodotObject.IsInstanceValid(field7132_A))
			{
				return field7132_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field7132_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field7132_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field7132_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type749_Z(ScopeGame P_0)
	{
		field7130_A = P_0;
		field7131_A = P_0.Ctx.Hud;
		field7133_A = new Type295_x(this);
		field7131_A.AddChild(field7133_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method5786_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method5787_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private Rect2? Method5788_A(ScopeGame.Type521_C P_0, float P_1 = 30f)
	{
		return new Rect2(field7130_A.Method3882_a(P_0) - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private static int Method5789_A(Step P_0)
	{
		switch (P_0)
		{
		case Step.Intro:
			return 1;
		case Step.Probe:
			return 2;
		case Step.Volt:
			return 3;
		case Step.Time:
		case Step.Trigger:
			return 4;
		case Step.Read:
		case Step.Trace:
			return 5;
		default:
			return 6;
		}
	}

	private void Method5790_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field7136_a && !CardGone)
		{
			return;
		}
		field7136_a = text;
		if (!CardGone)
		{
			field7132_A.QueueFree();
		}
		field7132_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method5789_A(P_0), 6), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field7132_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field7132_A.B(Method5795_a);
		field7131_A.Method896_A(HudSlot.Top, field7132_A);
	}

	private void Method5791_A(Func<Rect2?> P_0, string P_1, bool P_2 = false)
	{
		field7137_A = P_0;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Framed = P_2;
	}

	private Step Method5792_A()
	{
		if (field7130_A.State != ScopeGame.Stage.Play)
		{
			return Step.Done;
		}
		if (!field7134_a && (field7130_A.Selected != null || field7130_A.Points.Any((ScopeGame.Type521_C P_0) => P_0.field4651_B)))
		{
			field7134_a = true;
		}
		if (!field7134_a)
		{
			return Step.Intro;
		}
		ScopeGame.Type521_C selected = field7130_A.Selected;
		if (selected == null)
		{
			Point = field7130_A.Points.FirstOrDefault((ScopeGame.Type521_C P_0) => !P_0.field4651_B) ?? field7130_A.Culprit;
			return Step.Probe;
		}
		if (!field7130_A.VoltOk && !field7130_A.AutoVolt)
		{
			return Step.Volt;
		}
		if (!field7130_A.TimeOk && !field7130_A.AutoTime)
		{
			return Step.Time;
		}
		if (!field7130_A.Locked)
		{
			return Step.Trigger;
		}
		if (!selected.field4651_B)
		{
			Point = selected;
			return Step.Read;
		}
		if (!field7135_B)
		{
			if (!selected.field4649_A && field7130_A.Points.Count((ScopeGame.Type521_C P_0) => P_0.field4651_B) <= 1)
			{
				Point = selected;
				return Step.Read;
			}
			field7135_B = true;
		}
		ScopeGame.Type521_C field7161_A = field7130_A.Culprit;
		if (field7161_A == null)
		{
			return Step.Done;
		}
		if (field7161_A.field4651_B)
		{
			Point = field7161_A;
			return Step.Answer;
		}
		Point = field7130_A.Points.TakeWhile((ScopeGame.Type521_C P_0) => P_0 != field7161_A).FirstOrDefault((ScopeGame.Type521_C P_0) => !P_0.field4651_B) ?? field7161_A;
		return Step.Trace;
	}

	public void Method5793_A(float P_0)
	{
		if (At != Step.Done || field7133_A != null)
		{
			Point = null;
			At = Method5792_A();
			if (At == Step.Done)
			{
				Target = null;
				return;
			}
			Method5794_a(At);
			Target = field7137_A?.Invoke();
			field7138_A = Engine.GetProcessFrames();
		}
	}

	private void Method5794_a(Step P_0)
	{
		field7137_A = null;
		Label = null;
		Framed = false;
		Type539_I field7163_A = field7130_A.Panel;
		switch (P_0)
		{
		case Step.Intro:
			Method5790_A(P_0, Type870_c.Method6855_b("Osiloskop"), Type870_c.Method6859_A("Multimeter memberi angka, osiloskop memberi {0} sinyal. Di servis seperti ini tegangannya normal: yang salah bentuk sinyalnya. Sinyal diikuti dari titik pertama; titik pertama yang bentuknya lain menunjukkan tahap yang rusak.", Method5786_A(Type870_c.Method6861_a("scope", "bentuk"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field7134_a = true;
			});
			break;
		case Step.Probe:
		{
			ScopeGame.Type521_C field7164_A = Point;
			Method5790_A(P_0, Type870_c.Method6855_b("Tempel probe"), Type870_c.Method6859_A("{0} {1}: titik pertama rantai sinyal. Urutannya sama dengan kartu Skema, dari atas ke bawah.", Method5786_A(Type870_c.Method6855_b("Klik")), Method5786_A(field7164_A.field4646_A)));
			Method5791_A(() => Method5788_A(field7164_A), Type870_c.Method6859_A("Klik {0}", field7164_A.field4646_A));
			break;
		}
		case Step.Volt:
		{
			bool field7166_A = field7130_A.PeakDiv < 1.2f;
			Method5790_A(P_0, Type870_c.Method6855_b("Setel tingginya"), field7166_A ? Type870_c.Method6859_A("Gelombangnya masih {0} untuk dibaca. Tekan tombol ini sampai tingginya kira-kira {1}.", Method5786_A(Type870_c.Method6855_b("terlalu pendek")), Method5786_A(Type870_c.Method6855_b("4 kotak"))) : Type870_c.Method6859_A("Gelombangnya {0}. Tekan tombol ini sampai tingginya kira-kira {1}.", Method5786_A(Type870_c.Method6855_b("keluar layar")), Method5786_A(Type870_c.Method6855_b("4 kotak"))));
			Method5791_A(() => Method5787_A((!field7166_A) ? field7163_A?.VoltDown : field7163_A?.VoltUp), null);
			break;
		}
		case Step.Time:
		{
			bool field7168_A = field7130_A.Waves > 5f;
			Method5790_A(P_0, Type870_c.Method6855_b("Setel lebarnya"), Type870_c.Method6859_A("Gelombangnya {0}. Tekan tombol ini sampai terlihat {1}.", Method5786_A(field7168_A ? Type870_c.Method6855_b("terlalu rapat") : Type870_c.Method6855_b("terlalu renggang")), Method5786_A(Type870_c.Method6855_b("2 sampai 5 gelombang"))));
			Method5791_A(() => Method5787_A((!field7168_A) ? field7163_A?.TimeDown : field7163_A?.TimeUp), null);
			break;
		}
		case Step.Trigger:
		{
			bool field7170_A = field7130_A.Trigger > 0;
			Method5790_A(P_0, Type870_c.Method6855_b("Hentikan gelombangnya"), Type870_c.Method6859_A("Gelombangnya {0}: garis trigger (bendera di tepi kiri layar) ada di luar gelombang. Geser ke {1} sampai gambarnya diam.", Method5786_A(Type870_c.Method6861_a("scope", "lari")), Method5786_A(Type870_c.Method6861_a("scope", "tengah"))));
			Method5791_A(() => Method5787_A((!field7170_A) ? field7163_A?.TrigUp : field7163_A?.TrigDown), null);
			break;
		}
		case Step.Read:
		{
			ScopeGame.Type521_C field7172_A = Point;
			if (field7135_B)
			{
				Method5790_A(P_0, Type870_c.Method6855_b("Bandingkan bentuknya"), Type870_c.Method6859_A("Bandingkan lagi dengan gambar {0} di kartu {1}: {2}, {3} dari garis tengah.", Method5786_A(field7172_A.field4646_A), Method5786_A(Type870_c.Method6855_b("Skema")), field7130_A.ShapeName, Method5786_A(Type526_E.HealthyText)));
			}
			else
			{
				Method5790_A(P_0, Type870_c.Method6855_b("Bandingkan bentuknya"), Type870_c.Method6859_A("Sekarang terbaca. Bandingkan gelombang di layar dengan gambar {0} di kartu {1}: {2}, {3} dari garis tengah. Sama? Berarti titik ini sehat.", Method5786_A(field7172_A.field4646_A), Method5786_A(Type870_c.Method6855_b("Skema")), field7130_A.ShapeName, Method5786_A(Type526_E.HealthyText)), Type870_c.Method6855_b("Lanjut"), delegate
				{
					field7135_B = true;
				});
			}
			Method5791_A(() => field7130_A.Card?.Method3952_A(field7172_A), null, true);
			break;
		}
		case Step.Trace:
		{
			ScopeGame.Type521_C field7174_A = Point;
			ScopeGame.Type521_C type521_C = field7130_A.Points.TakeWhile((ScopeGame.Type521_C type521_C2) => type521_C2 != field7174_A).LastOrDefault((ScopeGame.Type521_C type521_C2) => type521_C2.field4651_B);
			string text = ((type521_C != null) ? Type870_c.Method6859_A("{0} {1} dengan Skema: tahap itu sehat. ", Method5786_A(type521_C.field4646_A), BenchHud.Method874_A(Type870_c.Method6861_a("scope", "sama"), Type1419_p.field13945_F)) : "");
			Method5790_A(P_0, Type870_c.Method6855_b("Lanjut ke titik berikutnya"), text + Type870_c.Method6859_A("{0} {1}, titik berikutnya di rantai.", Method5786_A(Type870_c.Method6855_b("Klik")), Method5786_A(field7174_A.field4646_A)));
			Method5791_A(() => Method5788_A(field7174_A), Type870_c.Method6859_A("Klik {0}", field7174_A.field4646_A));
			break;
		}
		case Step.Answer:
		{
			ScopeGame.Type521_C field7176_A = Point;
			if (field7130_A.Selected != field7176_A)
			{
				Method5790_A(P_0, Type870_c.Method6859_A("Kembali ke {0}", field7176_A.field4646_A), Type870_c.Method6859_A("Titik pertama yang bentuknya lain adalah {0}. {1} titik itu lagi.", Method5786_A(field7176_A.field4646_A), Method5786_A(Type870_c.Method6855_b("Klik"))));
				Method5791_A(() => Method5788_A(field7176_A), Type870_c.Method6859_A("Klik {0}", field7176_A.field4646_A));
			}
			else
			{
				bool flag = field7130_A.Points.Count > 0 && field7130_A.Points[field7130_A.Points.Count - 1] != field7176_A;
				Method5790_A(P_0, Type870_c.Method6855_b("Ini titiknya"), Type870_c.Method6859_A("Di {0} {1} (garis kuning = bentuk sehat). ", Method5786_A(field7176_A.field4646_A), BenchHud.Method874_A(field7130_A.Method3890_b(field7176_A), Type1419_p.field13947_G)) + (flag ? Type870_c.Method6855_b("Titik sebelumnya sehat, jadi tahap ini yang rusak; titik sesudahnya ikut salah.") : Type870_c.Method6855_b("Titik sebelumnya sehat, jadi tahap ini yang rusak.")) + Type870_c.Method6859_A(" Yang rusak: {0}. Tekan {1}.", Method5786_A(Type870_c.Method6855_b(field7130_A.PartName)), Method5786_A(Type870_c.Method6855_b("Tandai Rusak"))));
				Method5791_A(() => Method5787_A(field7130_A.Card?.MarkButton), Type870_c.Method6855_b("Klik"), true);
			}
			break;
		}
		}
	}

	public void Method5795_a()
	{
		Type841_x.State?.Method6805_A("scope_tour_done");
		Method5796_B();
	}

	public void Method5796_B()
	{
		At = Step.Done;
		Target = null;
		if (!CardGone)
		{
			field7131_A.Method897_A(field7132_A);
		}
		field7132_A = null;
		if (field7133_A != null && GodotObject.IsInstanceValid(field7133_A))
		{
			field7133_A.QueueFree();
		}
		field7133_A = null;
	}
}
