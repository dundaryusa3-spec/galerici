using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

public sealed class Type683_o : Type294_X
{
	public enum Step
	{
		Intro,
		Pick,
		Cut,
		Strip,
		Done
	}

	public const string field6298_A = "strip_tour_done";

	public static bool field6299_A;

	private readonly StripGame field6300_A;

	private readonly BenchHud field6301_A;

	private Type289_w field6302_A;

	private Type295_x field6303_A;

	private bool field6304_a;

	private string field6305_a;

	private Func<Rect2?> field6306_A;

	private Func<Rect2?> field6307_a;

	private ulong field6308_A;

	[CompilerGenerated]
	private Step field6309_A;

	[CompilerGenerated]
	private Rect2? field6310_A;

	[CompilerGenerated]
	private Rect2? field6311_a;

	[CompilerGenerated]
	private string field6312_B;

	[CompilerGenerated]
	private Vector2? field6313_A;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field6299_A)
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
				return !Type841_x.State.Method6804_B("strip_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field6309_A;
		}
		[CompilerGenerated]
		private set
		{
			field6309_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field6310_A;
		}
		[CompilerGenerated]
		private set
		{
			field6310_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field6311_a;
		}
		[CompilerGenerated]
		private set
		{
			field6311_a = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field6312_B;
		}
		[CompilerGenerated]
		private set
		{
			field6312_B = value;
		}
	}

	public Vector2? Side
	{
		[CompilerGenerated]
		get
		{
			return field6313_A;
		}
		[CompilerGenerated]
		private set
		{
			field6313_A = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field6308_A <= 2;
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
				return field6302_A;
			}
			return null;
		}
	}

	public bool Started => field6304_a;

	private bool CardGone
	{
		get
		{
			if (field6302_A != null && GodotObject.IsInstanceValid(field6302_A))
			{
				return field6302_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field6302_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field6302_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field6302_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type683_o(StripGame P_0)
	{
		field6300_A = P_0;
		field6301_A = P_0.Ctx.Hud;
		field6303_A = new Type295_x(this);
		field6301_A.AddChild(field6303_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method5175_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2 Method5176_A(Vector2 P_0, float P_1 = 44f)
	{
		return new Rect2(P_0 - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private static int Method5177_A(Step P_0)
	{
		return P_0 switch
		{
			Step.Intro => 1, 
			Step.Pick => 2, 
			Step.Cut => 3, 
			_ => 4, 
		};
	}

	private void Method5178_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field6305_a && !CardGone)
		{
			return;
		}
		field6305_a = text;
		if (!CardGone)
		{
			field6302_A.QueueFree();
		}
		field6302_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method5177_A(P_0), 4), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field6302_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field6302_A.B(Method5183_a);
		field6301_A.Method896_A(HudSlot.Top, field6302_A);
	}

	private void Method5179_A(Func<Rect2?> P_0, string P_1, Func<Rect2?> P_2 = null, Vector2? P_3 = null)
	{
		field6306_A = P_0;
		field6307_a = P_2;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Side = P_3;
	}

	private Step Method5180_A()
	{
		return field6300_A.State switch
		{
			StripGame.Stage.Pick => field6304_a ? Step.Pick : Step.Intro, 
			StripGame.Stage.Cut => Step.Cut, 
			StripGame.Stage.Strip => Step.Strip, 
			_ => Step.Done, 
		};
	}

	public void Method5181_A(float P_0)
	{
		if (At != Step.Done || field6303_A != null)
		{
			At = Method5180_A();
			if (At == Step.Done)
			{
				Rect2? target = (DragFrom = null);
				Target = target;
				return;
			}
			Method5182_a(At);
			Target = field6306_A?.Invoke();
			DragFrom = ((!Target.HasValue) ? ((Rect2?)null) : field6307_a?.Invoke());
			field6308_A = Engine.GetProcessFrames();
		}
	}

	private void Method5182_a(Step P_0)
	{
		field6306_A = (field6307_a = null);
		Label = null;
		Side = null;
		switch (P_0)
		{
		case Step.Intro:
			Method5178_A(P_0, Type870_c.Method6855_b("Kabel putus di pangkal"), Type870_c.Method6859_A("Kabel setrika paling sering putus tepat di pangkalnya, di dalam. Ujung yang {0} tidak bisa disambung: kabel {1} lewat bagian itu, tiap kawat {2}, lalu disolder lagi ke terminal.", BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G), Method5175_A(Type870_c.Method6855_b("dipotong")), Method5175_A(Type870_c.Method6855_b("dikupas"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field6304_a = true;
			});
			break;
		case Step.Pick:
			Method5178_A(P_0, Type870_c.Method6855_b("Lepas kabel yang gosong"), Type870_c.Method6859_A("{0} ujung kabel yang hitam di terminal setrika. Ia lepas, lalu dikerjakan di alas potong.", Method5175_A(Type870_c.Method6855_b("Klik"))));
			Method5179_A(() => (!field6300_A.Picking) ? ((Rect2?)null) : new Rect2?(Method5176_A(field6300_A.Ctx.Method638_B(field6300_A.CordPoint))), Type870_c.Method6855_b("Klik"));
			break;
		case Step.Cut:
			Method5178_A(P_0, Type870_c.Method6855_b("Potong lewat yang gosong"), field6300_A.Snap ? Type870_c.Method6859_A("{0} di kabel, lalu lepas: tang sudah berdiri di {1}. Jawabannya: potong tepat di garis kuning, lewat bagian yang {2}.", Method5175_A(Type870_c.Method6855_b("Tahan LMB")), Method5175_A(Type870_c.Method6855_b("garis kuning")), BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G)) : Type870_c.Method6859_A("{0} di kabel, geser tang ke {1}, lalu lepas. Jawabannya: potong tepat di garis kuning, lewat bagian yang {2}. Kena yang gosong harus potong lagi; terlalu jauh, kabelnya terbuang.", Method5175_A(Type870_c.Method6855_b("Tahan LMB")), Method5175_A(Type870_c.Method6855_b("garis kuning")), BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G)));
			if (!field6300_A.Busy)
			{
				Method5179_A(() => Method5176_A(field6300_A.CutLineScreen, 36f), (field6300_A.Snap && !field6300_A.Holding) ? Type870_c.Method6855_b("Tahan di sini") : Type870_c.Method6861_a("kabel", "Lepas di sini"), () => (!field6300_A.Holding && !field6300_A.Snap) ? new Rect2?(Method5176_A(StripGame.Method5066_B(field6300_A) + field6300_A.Lift, 36f)) : ((Rect2?)null), Vector2.Down);
			}
			break;
		case Step.Strip:
		{
			StripGame.Type666_b current = field6300_A.Current;
			if (current == null)
			{
				break;
			}
			string text = Method5175_A(Type870_c.Method6859_A("{0} mm", Mathf.RoundToInt(current.field5999_A)));
			Method5178_A(P_0, Type870_c.Method6855_b("Kupas tiap kawat"), field6300_A.Mixed ? Type870_c.Method6859_A("{0} di kawat, lalu {1}: gerakan pendek dan cepat, bukan tarikan pelan. Jawabannya: kawat {2} dijepit {3} dari ujung (angka di kartu; angka di tang menunjukkan jepitannya). Sentak lurus dan jangan terlalu keras, isolasinya getas: jarum TENAGA berhenti di {4}.", Method5175_A(Type870_c.Method6855_b("Tahan LMB")), Method5175_A(Type870_c.Method6855_b("Sentak ke kanan")), Type870_c.Method6855_b(current.field5997_A).ToLowerInvariant(), text, BenchHud.Method874_A(Type870_c.Method6855_b("hijau"), Type1419_p.field13945_F)) : (field6300_A.AnySpeed ? Type870_c.Method6859_A("{0} di kawat, lalu {1}: gerakan pendek dan cepat. Jawabannya: jepit di tanda, {2} dari ujung (tang sudah di sana). Ditarik pelan juga bisa, asal terus sampai ujung panah.", Method5175_A(Type870_c.Method6855_b("Tahan LMB")), Method5175_A(Type870_c.Method6855_b("Sentak ke kanan")), text) : Type870_c.Method6859_A("{0} di kawat, lalu {1}: gerakan pendek dan cepat, bukan tarikan pelan. Jawabannya: jepit di tanda, {2} dari ujung. Ditarik pelan, isolasinya tidak akan lepas: jarum TENAGA harus masuk {3}.", Method5175_A(Type870_c.Method6855_b("Tahan LMB")), Method5175_A(Type870_c.Method6855_b("Sentak ke kanan")), text, BenchHud.Method874_A(Type870_c.Method6855_b("hijau"), Type1419_p.field13945_F))));
			if (!field6300_A.Busy && !field6300_A.Holding)
			{
				Method5179_A(() => (field6300_A.Current != null) ? new Rect2?(Method5176_A(field6300_A.Ctx.Method638_B(field6300_A.Method4981_B(field6300_A.WireIndex)), 34f)) : ((Rect2?)null), Type870_c.Method6855_b("Jepit di sini"), null, Vector2.Down);
			}
			break;
		}
		}
	}

	public void Method5183_a()
	{
		Type841_x.State?.Method6805_A("strip_tour_done");
		Method5184_B();
	}

	public void Method5184_B()
	{
		At = Step.Done;
		Rect2? target = (DragFrom = null);
		Target = target;
		if (!CardGone)
		{
			field6301_A.Method897_A(field6302_A);
		}
		field6302_A = null;
		if (field6303_A != null && GodotObject.IsInstanceValid(field6303_A))
		{
			field6303_A.QueueFree();
		}
		field6303_A = null;
	}

	[CompilerGenerated]
	private void Method5185_b()
	{
		field6304_a = true;
	}

	[CompilerGenerated]
	private Rect2? Method5186_C()
	{
		if (!field6300_A.Picking)
		{
			return null;
		}
		return Method5176_A(field6300_A.Ctx.Method638_B(field6300_A.CordPoint));
	}

	[CompilerGenerated]
	private Rect2? Method5187_c()
	{
		return Method5176_A(field6300_A.CutLineScreen, 36f);
	}

	[CompilerGenerated]
	private Rect2? Method5188_D()
	{
		if (!field6300_A.Holding && !field6300_A.Snap)
		{
			return Method5176_A(StripGame.Method5066_B(field6300_A) + field6300_A.Lift, 36f);
		}
		return null;
	}

	[CompilerGenerated]
	private Rect2? Method5189_d()
	{
		if (field6300_A.Current != null)
		{
			return Method5176_A(field6300_A.Ctx.Method638_B(field6300_A.Method4981_B(field6300_A.WireIndex)), 34f);
		}
		return null;
	}
}
