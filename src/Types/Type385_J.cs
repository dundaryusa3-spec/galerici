using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_f;

public sealed class Type385_J : Type294_X
{
	public enum Step
	{
		Intro,
		Loosen,
		Rub,
		Clean,
		Squeeze,
		Mount,
		Tighten,
		Done
	}

	public const string field3292_A = "paste_tour_done";

	public static bool field3293_A;

	private readonly PasteGame field3294_A;

	private readonly BenchHud field3295_A;

	private Type289_w field3296_A;

	private Type295_x field3297_A;

	private bool field3298_a;

	private string field3299_a;

	private Func<Rect2?> field3300_A;

	private Func<Rect2?> field3301_a;

	private ulong field3302_A;

	[CompilerGenerated]
	private Step field3303_A;

	[CompilerGenerated]
	private Rect2? field3304_A;

	[CompilerGenerated]
	private Rect2? field3305_a;

	[CompilerGenerated]
	private string field3306_B;

	[CompilerGenerated]
	private bool field3307_B;

	[CompilerGenerated]
	private int field3308_A = -1;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field3293_A)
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
				return !Type841_x.State.Method6804_B("paste_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field3303_A;
		}
		[CompilerGenerated]
		private set
		{
			field3303_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field3304_A;
		}
		[CompilerGenerated]
		private set
		{
			field3304_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field3305_a;
		}
		[CompilerGenerated]
		private set
		{
			field3305_a = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field3306_B;
		}
		[CompilerGenerated]
		private set
		{
			field3306_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field3307_B;
		}
		[CompilerGenerated]
		private set
		{
			field3307_B = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field3302_A <= 2;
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
				return field3296_A;
			}
			return null;
		}
	}

	public int LeftCell
	{
		[CompilerGenerated]
		get
		{
			return field3308_A;
		}
		[CompilerGenerated]
		private set
		{
			field3308_A = value;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field3296_A != null && GodotObject.IsInstanceValid(field3296_A))
			{
				return field3296_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field3296_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field3296_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field3296_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type385_J(PasteGame P_0)
	{
		field3294_A = P_0;
		field3295_A = P_0.Ctx.Hud;
		field3297_A = new Type295_x(this);
		field3295_A.AddChild(field3297_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method2917_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method2918_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private Rect2 Method2919_A(Vector3 P_0, float P_1)
	{
		return new Rect2(field3294_A.Ctx.Method638_B(P_0) - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private static int Method2920_A(Step P_0)
	{
		return P_0 switch
		{
			Step.Intro => 1, 
			Step.Loosen => 2, 
			Step.Rub => 3, 
			Step.Clean => 4, 
			Step.Squeeze => 5, 
			Step.Mount => 6, 
			_ => 7, 
		};
	}

	private void Method2921_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field3299_a && !CardGone)
		{
			return;
		}
		field3299_a = text;
		if (!CardGone)
		{
			field3296_A.QueueFree();
		}
		field3296_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method2920_A(P_0), 7), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field3296_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field3296_A.B(Method2926_a);
		field3295_A.Method896_A(HudSlot.Top, field3296_A);
	}

	private void Method2922_A(Func<Rect2?> P_0, string P_1, bool P_2 = false, Func<Rect2?> P_3 = null)
	{
		field3300_A = P_0;
		field3301_a = P_3;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Framed = P_2;
	}

	private Step Method2923_A()
	{
		switch (field3294_A.State)
		{
		case PasteGame.Stage.Loosen:
			if (!field3298_a)
			{
				return Step.Intro;
			}
			return Step.Loosen;
		case PasteGame.Stage.Lift:
			if (!(field3294_A.Amount > 0f) && !(field3294_A.CleanScore < 1f) && (!(field3294_A.Residue <= 0f) || !field3294_A.Wiped))
			{
				return Step.Rub;
			}
			return Step.Squeeze;
		case PasteGame.Stage.Clean:
			if (!(field3294_A.Residue <= 0f))
			{
				return Step.Rub;
			}
			return Step.Clean;
		case PasteGame.Stage.Dose:
			if (!(field3294_A.Amount >= field3294_A.ZoneLo))
			{
				return Step.Squeeze;
			}
			return Step.Mount;
		case PasteGame.Stage.Lower:
		case PasteGame.Stage.Tighten:
			return Step.Tighten;
		default:
			return Step.Done;
		}
	}

	public void Method2924_A(float P_0)
	{
		if (At != Step.Done || field3297_A != null)
		{
			At = Method2923_A();
			if (At == Step.Done)
			{
				Target = null;
				DragFrom = null;
				return;
			}
			Method2925_a(At);
			Target = field3300_A?.Invoke();
			DragFrom = field3301_a?.Invoke();
			field3302_A = Engine.GetProcessFrames();
		}
	}

	private void Method2925_a(Step P_0)
	{
		field3300_A = null;
		field3301_a = null;
		Label = null;
		Framed = false;
		LeftCell = -1;
		switch (P_0)
		{
		case Step.Intro:
			Method2921_A(P_0, Type870_c.Method6855_b("Cepat panas & mati sendiri"), Type870_c.Method6859_A("{0} di antara chip dan pendinginnya sudah {1}: panas chip tidak tersalur. Pendingin dilepas, pasta lama digosok bersih, lalu diganti {2} pasta baru.", Method2917_A(Type870_c.Method6855_b("Pasta termal")), BenchHud.Method874_A(Type870_c.Method6855_b("kering"), Type1419_p.field13947_G), Method2917_A(Type870_c.Method6855_b("setetes"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field3298_a = true;
			});
			break;
		case Step.Loosen:
			Method2921_A(P_0, Type870_c.Method6855_b("Lepas pendingin"), Type870_c.Method6859_A("{0} keempat sekrup di ujung lengan pendingin. Melepasnya boleh urutan mana saja.", Method2917_A(Type870_c.Method6855_b("Klik"))));
			Method2922_A(delegate
			{
				int num = Enumerable.Range(0, field3294_A.ScrewCount).FirstOrDefault((int num2) => !field3294_A.Method2750_B(num2), -1);
				return (num >= 0) ? new Rect2?(Method2919_A(field3294_A.Method2748_A(num), 34f)) : ((Rect2?)null);
			}, Type870_c.Method6855_b("Klik"));
			break;
		case Step.Rub:
			Method2921_A(P_0, Type870_c.Method6855_b("Gosok pasta lama"), Type870_c.Method6859_A("{0} dan gosok chip bolak-balik. Jawabannya: {1} perlu digosok dua kali, dan chip baru bersih kalau sudah {2} seluruhnya.", Method2917_A(Type870_c.Method6855_b("Tahan LMB")), BenchHud.Method874_A(Type870_c.Method6855_b("kerak yang gelap"), Type1419_p.field13947_G), Method2917_A(Type870_c.Method6855_b("mengilap"))));
			if (field3294_A.State != PasteGame.Stage.Clean || field3294_A.Wiping)
			{
				break;
			}
			if (field3294_A.Wiped && field3294_A.Residue < 0.34f)
			{
				int field3319_A = Enumerable.Range(0, field3294_A.CellCount).FirstOrDefault((int num) => field3294_A.Method2769_b(num) > 0f, -1);
				LeftCell = field3319_A;
				if (field3319_A >= 0)
				{
					Method2922_A(() => Method2919_A(field3294_A.Method2770_C(field3319_A), 26f), Type870_c.Method6855_b("Masih ada di sini"));
				}
			}
			else
			{
				Method2922_A(() => Method2919_A(field3294_A.DieRight, 30f), Type870_c.Method6855_b("Gosok ke sini"), false, () => Method2919_A(field3294_A.DieLeft, 30f));
			}
			break;
		case Step.Clean:
			Method2921_A(P_0, Type870_c.Method6855_b("Chip sudah mengilap"), Type870_c.Method6859_A("Tidak ada pasta lama yang tersisa. Tekan {0}.", Method2917_A(Type870_c.Method6855_b("Sudah Bersih"))));
			if (field3294_A.State == PasteGame.Stage.Clean)
			{
				Method2922_A(() => Method2918_A(field3294_A.Card?.Button), Type870_c.Method6855_b("Klik"), true);
			}
			break;
		case Step.Squeeze:
			Method2921_A(P_0, Type870_c.Method6855_b("Takar pasta baru"), Type870_c.Method6859_A("{0} di tengah chip. Jawabannya: lepas begitu jarum {1} masuk zona {2}. Kurang, sudut chip tidak tertutup; kebanyakan, pastanya {3}, dan yang sudah keluar tidak bisa ditarik lagi.", Method2917_A(Type870_c.Method6855_b("Tahan LMB")), Method2917_A(Type870_c.Method6855_b("PASTA")), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("meluber"), Type1419_p.field13947_G)));
			if (field3294_A.State == PasteGame.Stage.Dose)
			{
				Method2922_A(() => Method2919_A(field3294_A.DieWorld, 40f), Type870_c.Method6855_b("Tahan di sini"));
			}
			break;
		case Step.Mount:
			Method2921_A(P_0, Type870_c.Method6855_b("Pasang pendingin"), (field3294_A.Amount > field3294_A.ZoneHi) ? Type870_c.Method6859_A("Pastanya sudah {0}. Tekan {1}: pendingin dipasang di atasnya.", BenchHud.Method874_A(Type870_c.Method6855_b("kebanyakan"), Type1419_p.field13947_G), Method2917_A(Type870_c.Method6855_b("Pasang Pendingin"))) : Type870_c.Method6859_A("Takarannya {0}: berhenti di sini. Tekan {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F), Method2917_A(Type870_c.Method6855_b("Pasang Pendingin"))));
			if (!field3294_A.Squeezing)
			{
				Method2922_A(() => Method2918_A(field3294_A.Card?.Button), Type870_c.Method6855_b("Klik"), true);
			}
			break;
		case Step.Tighten:
			Method2921_A(P_0, Type870_c.Method6855_b("Kencangkan menurut nomor"), (field3294_A.Rounds > 1) ? Type870_c.Method6859_A("Jawabannya: {0}, selalu ke sekrup yang {1}. Dua putaran: semuanya setengah dulu, baru semuanya sampai kencang.", Method2917_A("1 → 2 → 3 → 4"), Method2917_A(Type870_c.Method6855_b("berseberangan"))) : Type870_c.Method6859_A("Jawabannya: {0}, selalu ke sekrup yang {1}, supaya pendingin menekan chip rata. Nomornya tertera di samping tiap sekrup.", Method2917_A("1 → 2 → 3 → 4"), Method2917_A(Type870_c.Method6855_b("berseberangan"))));
			if (field3294_A.NextScrew >= 0)
			{
				Method2922_A(() => (field3294_A.NextScrew >= 0) ? new Rect2?(Method2919_A(field3294_A.Method2748_A(field3294_A.NextScrew), 34f)) : ((Rect2?)null), Type870_c.Method6859_A("Sekrup {0}", field3294_A.NextScrew + 1));
			}
			break;
		}
	}

	public void Method2926_a()
	{
		Type841_x.State?.Method6805_A("paste_tour_done");
		Method2927_B();
	}

	public void Method2927_B()
	{
		At = Step.Done;
		Target = null;
		DragFrom = null;
		if (!CardGone)
		{
			field3295_A.Method897_A(field3296_A);
		}
		field3296_A = null;
		if (field3297_A != null && GodotObject.IsInstanceValid(field3297_A))
		{
			field3297_A.QueueFree();
		}
		field3297_A = null;
	}

	[CompilerGenerated]
	private void Method2928_b()
	{
		field3298_a = true;
	}

	[CompilerGenerated]
	private Rect2? Method2929_C()
	{
		int num = Enumerable.Range(0, field3294_A.ScrewCount).FirstOrDefault((int P_0) => !field3294_A.Method2750_B(P_0), -1);
		if (num >= 0)
		{
			return Method2919_A(field3294_A.Method2748_A(num), 34f);
		}
		return null;
	}

	[CompilerGenerated]
	private bool Method2930_A(int P_0)
	{
		return !field3294_A.Method2750_B(P_0);
	}

	[CompilerGenerated]
	private bool Method2931_a(int P_0)
	{
		return field3294_A.Method2769_b(P_0) > 0f;
	}

	[CompilerGenerated]
	private Rect2? Method2932_c()
	{
		return Method2919_A(field3294_A.DieRight, 30f);
	}

	[CompilerGenerated]
	private Rect2? Method2933_D()
	{
		return Method2919_A(field3294_A.DieLeft, 30f);
	}

	[CompilerGenerated]
	private Rect2? Method2934_d()
	{
		return Method2918_A(field3294_A.Card?.Button);
	}

	[CompilerGenerated]
	private Rect2? Method2935_E()
	{
		return Method2919_A(field3294_A.DieWorld, 40f);
	}

	[CompilerGenerated]
	private Rect2? Method2936_e()
	{
		return Method2918_A(field3294_A.Card?.Button);
	}

	[CompilerGenerated]
	private Rect2? Method2937_F()
	{
		if (field3294_A.NextScrew >= 0)
		{
			return Method2919_A(field3294_A.Method2748_A(field3294_A.NextScrew), 34f);
		}
		return null;
	}
}
