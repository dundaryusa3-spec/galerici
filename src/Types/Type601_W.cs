using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_G;

public sealed class Type601_W : Type294_X
{
	public enum Step
	{
		Intro,
		Volt,
		Wipe,
		Pick,
		Mark,
		Done
	}

	public const string field5294_A = "short_tour_done";

	public static bool field5295_A;

	private readonly ShortGame field5296_A;

	private readonly BenchHud field5297_A;

	private Type289_w field5298_A;

	private Type295_x field5299_A;

	private bool field5300_a;

	private string field5301_a;

	private Func<Rect2?> field5302_A;

	private Func<Rect2?> field5303_a;

	private ulong field5304_A;

	[CompilerGenerated]
	private Step field5305_A;

	[CompilerGenerated]
	private Rect2? field5306_A;

	[CompilerGenerated]
	private Rect2? field5307_a;

	[CompilerGenerated]
	private string field5308_B;

	[CompilerGenerated]
	private bool field5309_B;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field5295_A)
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
				return !Type841_x.State.Method6804_B("short_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field5305_A;
		}
		[CompilerGenerated]
		private set
		{
			field5305_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field5306_A;
		}
		[CompilerGenerated]
		private set
		{
			field5306_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field5307_a;
		}
		[CompilerGenerated]
		private set
		{
			field5307_a = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field5308_B;
		}
		[CompilerGenerated]
		private set
		{
			field5308_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field5309_B;
		}
		[CompilerGenerated]
		private set
		{
			field5309_B = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field5304_A <= 2;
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
				return field5298_A;
			}
			return null;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field5298_A != null && GodotObject.IsInstanceValid(field5298_A))
			{
				return field5298_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field5298_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field5298_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field5298_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type601_W(ShortGame P_0)
	{
		field5296_A = P_0;
		field5297_A = P_0.Ctx.Hud;
		field5299_A = new Type295_x(this);
		field5297_A.AddChild(field5299_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method4445_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method4446_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private Rect2 Method4447_A(Vector3 P_0, float P_1)
	{
		return new Rect2(field5296_A.Ctx.Method638_B(P_0) - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private static int Method4448_A(Step P_0)
	{
		return P_0 switch
		{
			Step.Intro => 1, 
			Step.Volt => 2, 
			Step.Wipe => 3, 
			Step.Pick => 4, 
			_ => 5, 
		};
	}

	private void Method4449_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field5301_a && !CardGone)
		{
			return;
		}
		field5301_a = text;
		if (!CardGone)
		{
			field5298_A.QueueFree();
		}
		field5298_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method4448_A(P_0), 5), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field5298_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field5298_A.B(Method4454_a);
		field5297_A.Method896_A(HudSlot.Top, field5298_A);
	}

	private void Method4450_A(Func<Rect2?> P_0, string P_1, bool P_2 = false, Func<Rect2?> P_3 = null)
	{
		field5302_A = P_0;
		field5303_a = P_3;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Framed = P_2;
	}

	private Step Method4451_A()
	{
		if (field5296_A.State != ShortGame.Stage.Hunt)
		{
			return Step.Done;
		}
		if (!field5300_a)
		{
			return Step.Intro;
		}
		if (!field5296_A.InBand)
		{
			return Step.Volt;
		}
		if (field5296_A.Selected == field5296_A.Culprit)
		{
			return Step.Mark;
		}
		if (!field5296_A.Thermal && !field5296_A.Wiped)
		{
			return Step.Wipe;
		}
		return Step.Pick;
	}

	public void Method4452_A(float P_0)
	{
		if (At != Step.Done || field5299_A != null)
		{
			At = Method4451_A();
			if (At == Step.Done)
			{
				Target = null;
				DragFrom = null;
				return;
			}
			Method4453_a(At);
			Target = field5302_A?.Invoke();
			DragFrom = field5303_a?.Invoke();
			field5304_A = Engine.GetProcessFrames();
		}
	}

	private void Method4453_a(Step P_0)
	{
		field5302_A = null;
		field5303_a = null;
		Label = null;
		Framed = false;
		switch (P_0)
		{
		case Step.Intro:
			Method4449_A(P_0, Type870_c.Method6855_b("Mati total kena tumpahan"), Type870_c.Method6859_A("Ada komponen yang {0} ke ground, tapi dari luar semuanya tampak sama. Papan disuntik tegangan kecil: komponen yang korslet jadi {1}, dan {2} di atasnya kering paling dulu.", BenchHud.Method874_A(Type870_c.Method6855_b("korslet"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("panas"), Type1419_p.field13947_G), Method4445_A(Type870_c.Method6855_b("alkohol"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field5300_a = true;
			});
			break;
		case Step.Volt:
		{
			bool field5318_A = field5296_A.Current > field5296_A.BandHi;
			Method4449_A(P_0, Type870_c.Method6855_b("Suntik tegangan"), field5318_A ? Type870_c.Method6859_A("Arusnya terlalu besar: jalur papan bisa gosong. Tekan {0} sampai jarum {1} kembali ke {2}.", Method4445_A(Type870_c.Method6855_b("Turun")), Method4445_A(Type870_c.Method6855_b("ARUS")), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)) : (field5296_A.AutoLimit ? Type870_c.Method6859_A("Tekan dan tahan {0}. Jawabannya: naikkan terus sampai lampu {1} menyala; power supply menjaga arusnya di {2}.", Method4445_A(Type870_c.Method6855_b("Naik")), Method4445_A("CC"), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("Tekan {0} sedikit demi sedikit. Jawabannya: berhenti begitu jarum {1} masuk zona {2}. Di {3}, jalur papannya gosong.", Method4445_A(Type870_c.Method6855_b("Naik")), Method4445_A(Type870_c.Method6855_b("ARUS")), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("BAHAYA"), Type1419_p.field13947_G))));
			Method4450_A(() => Method4446_A((!field5318_A) ? field5296_A.Psu?.Plus : field5296_A.Psu?.Minus), Type870_c.Method6855_b("Klik"), true);
			break;
		}
		case Step.Wipe:
			Method4449_A(P_0, Type870_c.Method6855_b("Oles alkohol"), Type870_c.Method6859_A("{0} dan sapukan kuas ke {1}, sekali jalan. Lalu perhatikan mana yang kering paling dulu.", Method4445_A(Type870_c.Method6855_b("Tahan LMB")), Method4445_A(Type870_c.Method6855_b("semua komponen"))));
			if (!field5296_A.Wiping && field5296_A.Spots.Count > 1)
			{
				Method4450_A(() => Method4447_A(field5296_A.Method4310_A(field5296_A.Spots.Count - 1), 30f), Type870_c.Method6855_b("Oles sampai sini"), false, () => Method4447_A(field5296_A.Method4310_A(0), 30f));
			}
			break;
		case Step.Pick:
		{
			ShortGame.Type581_a type581_a = field5296_A.Spots[field5296_A.Culprit];
			Method4449_A(P_0, Type870_c.Method6855_b("Yang kering duluan"), field5296_A.Thermal ? Type870_c.Method6859_A("Jawabannya: {0} paling menyala di kamera termal. Di situlah arusnya menjadi panas. {1} komponen itu.", Method4445_A(type581_a.field5188_A), Method4445_A(Type870_c.Method6855_b("Klik"))) : Type870_c.Method6859_A("Jawabannya: {0} kering dalam sekejap, yang lain masih basah. Di situlah arusnya menjadi panas. {1} komponen itu.", Method4445_A(type581_a.field5188_A), Method4445_A(Type870_c.Method6855_b("Klik"))));
			Method4450_A(() => Method4447_A(field5296_A.Method4310_A(field5296_A.Culprit), 38f), Type870_c.Method6855_b("Klik"));
			break;
		}
		case Step.Mark:
			Method4449_A(P_0, Type870_c.Method6855_b("Tandai korsletnya"), Type870_c.Method6859_A("{0} sudah dipilih. Tekan {1}.", Method4445_A(field5296_A.Spots[field5296_A.Culprit].field5188_A), Method4445_A(Type870_c.Method6855_b("Tandai Korslet"))));
			Method4450_A(() => Method4446_A(field5296_A.Card?.MarkButton), Type870_c.Method6855_b("Klik"), true);
			break;
		}
	}

	public void Method4454_a()
	{
		Type841_x.State?.Method6805_A("short_tour_done");
		Method4455_B();
	}

	public void Method4455_B()
	{
		At = Step.Done;
		Target = null;
		DragFrom = null;
		if (!CardGone)
		{
			field5297_A.Method897_A(field5298_A);
		}
		field5298_A = null;
		if (field5299_A != null && GodotObject.IsInstanceValid(field5299_A))
		{
			field5299_A.QueueFree();
		}
		field5299_A = null;
	}

	[CompilerGenerated]
	private void Method4456_b()
	{
		field5300_a = true;
	}

	[CompilerGenerated]
	private Rect2? Method4457_C()
	{
		return Method4447_A(field5296_A.Method4310_A(field5296_A.Spots.Count - 1), 30f);
	}

	[CompilerGenerated]
	private Rect2? Method4458_c()
	{
		return Method4447_A(field5296_A.Method4310_A(0), 30f);
	}

	[CompilerGenerated]
	private Rect2? Method4459_D()
	{
		return Method4447_A(field5296_A.Method4310_A(field5296_A.Culprit), 38f);
	}

	[CompilerGenerated]
	private Rect2? Method4460_d()
	{
		return Method4446_A(field5296_A.Card?.MarkButton);
	}
}
