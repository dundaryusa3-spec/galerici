using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

public sealed class Type727_V : Type294_X
{
	public enum Step
	{
		Intro,
		Pull,
		Tool,
		Crank,
		Near,
		Over,
		Cut,
		Done
	}

	public const string field6990_A = "wind_tour_done";

	public static bool field6991_A;

	private readonly WindGame field6992_A;

	private readonly BenchHud field6993_A;

	private Type289_w field6994_A;

	private Type295_x field6995_A;

	private bool field6996_a;

	private string field6997_a;

	private Func<Rect2?> field6998_A;

	private ulong field6999_A;

	[CompilerGenerated]
	private Step field7000_A;

	[CompilerGenerated]
	private Rect2? field7001_A;

	[CompilerGenerated]
	private string field7002_B;

	[CompilerGenerated]
	private bool field7003_B;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field6991_A)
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
				return !Type841_x.State.Method6804_B("wind_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field7000_A;
		}
		[CompilerGenerated]
		private set
		{
			field7000_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field7001_A;
		}
		[CompilerGenerated]
		private set
		{
			field7001_A = value;
		}
	}

	public Rect2? DragFrom => null;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field7002_B;
		}
		[CompilerGenerated]
		private set
		{
			field7002_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field7003_B;
		}
		[CompilerGenerated]
		private set
		{
			field7003_B = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field6999_A <= 2;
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
				return field6994_A;
			}
			return null;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field6994_A != null && GodotObject.IsInstanceValid(field6994_A))
			{
				return field6994_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field6994_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field6994_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field6994_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type727_V(WindGame P_0)
	{
		field6992_A = P_0;
		field6993_A = P_0.Ctx.Hud;
		field6995_A = new Type295_x(this);
		field6993_A.AddChild(field6995_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method5612_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method5613_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private static int Method5614_A(Step P_0)
	{
		switch (P_0)
		{
		case Step.Intro:
			return 1;
		case Step.Pull:
			return 2;
		case Step.Tool:
			return 3;
		case Step.Crank:
			return 4;
		case Step.Near:
		case Step.Over:
			return 5;
		default:
			return 6;
		}
	}

	private void Method5615_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field6997_a && !CardGone)
		{
			return;
		}
		field6997_a = text;
		if (!CardGone)
		{
			field6994_A.QueueFree();
		}
		field6994_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method5614_A(P_0), 6), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field6994_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field6994_A.B(Method5620_a);
		field6993_A.Method896_A(HudSlot.Top, field6994_A);
	}

	private void Method5616_A(Func<Rect2?> P_0, string P_1, bool P_2 = false)
	{
		field6998_A = P_0;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Framed = P_2;
	}

	private Step Method5617_A()
	{
		switch (field6992_A.State)
		{
		case WindGame.Stage.Pull:
			if (!field6996_a)
			{
				return Step.Intro;
			}
			return Step.Pull;
		case WindGame.Stage.Machine:
			return Step.Tool;
		case WindGame.Stage.Swap:
			return Step.Crank;
		case WindGame.Stage.Wind:
		{
			float num = field6992_A.Turns - (float)field6992_A.Target;
			if (num > field6992_A.Tolerance)
			{
				return Step.Over;
			}
			if (Mathf.Abs(num) <= field6992_A.Tolerance)
			{
				if (!field6992_A.Cranking)
				{
					return Step.Cut;
				}
				return Step.Near;
			}
			if (!(num > -30f))
			{
				return Step.Crank;
			}
			return Step.Near;
		}
		default:
			return Step.Done;
		}
	}

	public void Method5618_A(float P_0)
	{
		if (At != Step.Done || field6995_A != null)
		{
			At = Method5617_A();
			if (At == Step.Done)
			{
				Target = null;
				return;
			}
			Method5619_a(At);
			Target = field6998_A?.Invoke();
			field6999_A = Engine.GetProcessFrames();
		}
	}

	private void Method5619_a(Step P_0)
	{
		field6998_A = null;
		Label = null;
		Framed = false;
		int target = field6992_A.Target;
		string text = ((field6992_A.Targets.Count > 1) ? field6992_A.CoilName.ToLowerInvariant() : Type870_c.Method6855_b("kumparan"));
		switch (P_0)
		{
		case Step.Intro:
			Method5615_A(P_0, Type870_c.Method6855_b("Dinamo terbakar"), Type870_c.Method6859_A("Kumparan yang {0} tidak bisa diperbaiki: dicabut, lalu digulung baru dengan {1} yang sama. Kurang lilitan, kipasnya lemah; kelebihan, cepat panas.", BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G), Method5612_A(Type870_c.Method6855_b("jumlah lilitan"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field6996_a = true;
			});
			break;
		case Step.Pull:
			Method5615_A(P_0, Type870_c.Method6855_b("Cabut kumparan gosong"), Type870_c.Method6859_A("{0} kumparan yang hitam di stator. Tiga yang lain masih bagus.", Method5612_A(Type870_c.Method6855_b("Klik"))));
			Method5616_A(delegate
			{
				Node3D burntCoil = field6992_A.BurntCoil;
				return (burntCoil == null || !GodotObject.IsInstanceValid(burntCoil)) ? ((Rect2?)null) : new Rect2?(new Rect2(field6992_A.Ctx.Method638_B(field6992_A.Ctx.Method643_A(burntCoil)) - new Vector2(44f, 44f), new Vector2(88f, 88f)));
			}, Type870_c.Method6855_b("Klik"));
			break;
		case Step.Tool:
			Method5615_A(P_0, Type870_c.Method6855_b("Ambil Alat Gulung"), Type870_c.Method6859_A("Kumparan baru digulung di mesin. {0} Alat Gulung di roda alat: mesinnya naik ke meja.", Method5612_A(Type870_c.Method6855_b("Klik"))));
			Method5616_A(() => Method5613_A(field6993_A.Tools?.Method1001_A("gulung")), Type870_c.Method6855_b("Klik"));
			break;
		case Step.Crank:
			Method5615_A(P_0, Type870_c.Method6855_b("Putar engkol"), field6992_A.CanSnap ? Type870_c.Method6859_A("{0} searah jarum jam mengelilingi roda. Satu putaran = {1}. Jaga jarum {2} di zona {3}: di zona merah {4}.", Method5612_A(Type870_c.Method6855_b("Seret melingkar")), Method5612_A(Type870_c.Method6859_A("{0} lilitan", 10)), Method5612_A(Type870_c.Method6855_b("PUTARAN")), BenchHud.Method874_A(Type870_c.Method6855_b("hijau"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("kawat putus"), Type1419_p.field13947_G)) : Type870_c.Method6859_A("{0} searah jarum jam mengelilingi roda. Satu putaran = {1}. Jaga jarum {2} di zona {3}.", Method5612_A(Type870_c.Method6855_b("Seret melingkar")), Method5612_A(Type870_c.Method6859_A("{0} lilitan", 10)), Method5612_A(Type870_c.Method6855_b("PUTARAN")), BenchHud.Method874_A(Type870_c.Method6855_b("hijau"), Type1419_p.field13945_F)));
			break;
		case Step.Near:
			Method5615_A(P_0, Type870_c.Method6855_b("Hampir sampai"), Type870_c.Method6859_A("Jawabannya: {0} ini butuh {1}. Pelankan engkol dan berhenti tepat di {2} (lihat penghitung di kiri).", text, Method5612_A(Type870_c.Method6859_A("{0} lilitan", target)), Method5612_A(target.ToString())));
			Method5616_A(() => Method5613_A(field6992_A.Card), null, true);
			break;
		case Step.Over:
			Method5615_A(P_0, Type870_c.Method6861_a("gulung", "Kelebihan"), Type870_c.Method6859_A("Sudah lewat dari {0}. {1} (berlawanan arah jarum jam) sampai penghitung kembali ke {0}.", Method5612_A(target.ToString()), Method5612_A(Type870_c.Method6855_b("Putar balik"))));
			Method5616_A(() => Method5613_A(field6992_A.Card), null, true);
			break;
		case Step.Cut:
			Method5615_A(P_0, Type870_c.Method6855_b("Potong kawat"), Type870_c.Method6859_A("Penghitung menunjukkan {0} dari {1}: pas. Tekan {2}.", Method5612_A(field6992_A.Count.ToString()), Method5612_A(target.ToString()), Method5612_A(Type870_c.Method6855_b("Potong Kawat"))));
			Method5616_A(() => Method5613_A(field6992_A.Card?.CutButton), Type870_c.Method6855_b("Klik"), true);
			break;
		}
	}

	public void Method5620_a()
	{
		Type841_x.State?.Method6805_A("wind_tour_done");
		Method5621_B();
	}

	public void Method5621_B()
	{
		At = Step.Done;
		Target = null;
		if (!CardGone)
		{
			field6993_A.Method897_A(field6994_A);
		}
		field6994_A = null;
		if (field6995_A != null && GodotObject.IsInstanceValid(field6995_A))
		{
			field6995_A.QueueFree();
		}
		field6995_A = null;
	}

	[CompilerGenerated]
	private void Method5622_b()
	{
		field6996_a = true;
	}

	[CompilerGenerated]
	private Rect2? Method5623_C()
	{
		Node3D burntCoil = field6992_A.BurntCoil;
		if (burntCoil == null || !GodotObject.IsInstanceValid(burntCoil))
		{
			return null;
		}
		return new Rect2(field6992_A.Ctx.Method638_B(field6992_A.Ctx.Method643_A(burntCoil)) - new Vector2(44f, 44f), new Vector2(88f, 88f));
	}

	[CompilerGenerated]
	private Rect2? Method5624_c()
	{
		return Method5613_A(field6993_A.Tools?.Method1001_A("gulung"));
	}

	[CompilerGenerated]
	private Rect2? Method5625_D()
	{
		return Method5613_A(field6992_A.Card);
	}

	[CompilerGenerated]
	private Rect2? Method5626_d()
	{
		return Method5613_A(field6992_A.Card);
	}

	[CompilerGenerated]
	private Rect2? Method5627_E()
	{
		return Method5613_A(field6992_A.Card?.CutButton);
	}
}
