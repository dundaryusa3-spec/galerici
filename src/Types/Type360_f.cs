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

public sealed class Type360_f : Type294_X
{
	public enum Step
	{
		Intro,
		Pick,
		Heat,
		Solder,
		Fix,
		Test,
		Done
	}

	public const string field2959_A = "hdmi_tour_done";

	public static bool field2960_A;

	private readonly HdmiGame field2961_A;

	private readonly BenchHud field2962_A;

	private Type289_w field2963_A;

	private Type295_x field2964_A;

	private bool field2965_a;

	private string field2966_a;

	private Func<Rect2?> field2967_A;

	private Func<Rect2?> field2968_a;

	private ulong field2969_A;

	[CompilerGenerated]
	private Step field2970_A;

	[CompilerGenerated]
	private Rect2? field2971_A;

	[CompilerGenerated]
	private Rect2? field2972_a;

	[CompilerGenerated]
	private string field2973_B;

	[CompilerGenerated]
	private bool field2974_B;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field2960_A)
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
				return !Type841_x.State.Method6804_B("hdmi_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field2970_A;
		}
		[CompilerGenerated]
		private set
		{
			field2970_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field2971_A;
		}
		[CompilerGenerated]
		private set
		{
			field2971_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field2972_a;
		}
		[CompilerGenerated]
		private set
		{
			field2972_a = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field2973_B;
		}
		[CompilerGenerated]
		private set
		{
			field2973_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field2974_B;
		}
		[CompilerGenerated]
		private set
		{
			field2974_B = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field2969_A <= 2;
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
				return field2963_A;
			}
			return null;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field2963_A != null && GodotObject.IsInstanceValid(field2963_A))
			{
				return field2963_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field2963_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field2963_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field2963_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type360_f(HdmiGame P_0)
	{
		field2961_A = P_0;
		field2962_A = P_0.Ctx.Hud;
		field2964_A = new Type295_x(this);
		field2962_A.AddChild(field2964_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method2670_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method2671_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private Rect2 Method2672_A(Vector3 P_0, float P_1)
	{
		return new Rect2(field2961_A.Ctx.Method638_B(P_0) - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private static int Method2673_A(Step P_0)
	{
		return P_0 switch
		{
			Step.Intro => 1, 
			Step.Pick => 2, 
			Step.Heat => 3, 
			Step.Solder => 4, 
			Step.Fix => 5, 
			_ => 6, 
		};
	}

	private void Method2674_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field2966_a && !CardGone)
		{
			return;
		}
		field2966_a = text;
		if (!CardGone)
		{
			field2963_A.QueueFree();
		}
		field2963_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method2673_A(P_0), 6), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field2963_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field2963_A.B(Method2679_a);
		field2962_A.Method896_A(HudSlot.Top, field2963_A);
	}

	private void Method2675_A(Func<Rect2?> P_0, string P_1, bool P_2 = false, Func<Rect2?> P_3 = null)
	{
		field2967_A = P_0;
		field2968_a = P_3;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Framed = P_2;
	}

	private Step Method2676_A()
	{
		switch (field2961_A.State)
		{
		case HdmiGame.Stage.Pick:
			if (!field2965_a)
			{
				return Step.Intro;
			}
			return Step.Pick;
		case HdmiGame.Stage.Arrive:
		case HdmiGame.Stage.Heat:
			if (!field2965_a)
			{
				return Step.Intro;
			}
			return Step.Heat;
		case HdmiGame.Stage.Swap:
			return Step.Solder;
		case HdmiGame.Stage.Solder:
			if (!field2961_A.AllTouched)
			{
				return Step.Solder;
			}
			if (field2961_A.Defects <= 0)
			{
				return Step.Test;
			}
			return Step.Fix;
		case HdmiGame.Stage.Test:
			return Step.Test;
		default:
			return Step.Done;
		}
	}

	public void Method2677_A(float P_0)
	{
		if (At != Step.Done || field2964_A != null)
		{
			At = Method2676_A();
			if (At == Step.Done)
			{
				Target = null;
				DragFrom = null;
				return;
			}
			Method2678_a(At);
			Target = field2967_A?.Invoke();
			DragFrom = field2968_a?.Invoke();
			field2969_A = Engine.GetProcessFrames();
		}
	}

	private void Method2678_a(Step P_0)
	{
		field2967_A = null;
		field2968_a = null;
		Label = null;
		Framed = false;
		switch (P_0)
		{
		case Step.Intro:
			Method2674_A(P_0, Type870_c.Method6855_b("Tidak ada gambar di TV"), Type870_c.Method6859_A("Port HDMI yang {0} tidak bisa dibetulkan. Dilepas dengan {1}, diganti baru, lalu ke-19 kakinya disolder dan gambarnya dites.", BenchHud.Method874_A(Type870_c.Method6855_b("goyang"), Type1419_p.field13947_G), Method2670_A(Type870_c.Method6855_b("blower"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field2965_a = true;
			});
			break;
		case Step.Pick:
			Method2674_A(P_0, Type870_c.Method6855_b("Cari port yang rusak"), Type870_c.Method6859_A("{0} port HDMI di tepi papan: yang miring dan kakinya terangkat.", Method2670_A(Type870_c.Method6855_b("Klik"))));
			Method2675_A(delegate
			{
				Node3D badPort = field2961_A.BadPort;
				return (badPort == null || !GodotObject.IsInstanceValid(badPort)) ? ((Rect2?)null) : new Rect2?(Method2672_A(field2961_A.Ctx.Method643_A(badPort), 44f));
			}, Type870_c.Method6855_b("Klik"));
			break;
		case Step.Heat:
			Method2674_A(P_0, Type870_c.Method6855_b("Panaskan merata"), (field2961_A.ZoneCount <= 2) ? Type870_c.Method6859_A("{0} dan gerakkan blower dari sisi ke sisi. Jawabannya: {1} harus {2} bersamaan, jadi panaskan yang {3} dulu dan jangan diam di satu sisi.", Method2670_A(Type870_c.Method6855_b("Tahan LMB")), Type870_c.Method6855_b("kedua sisi"), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), Method2670_A(Type870_c.Method6855_b("lebih dingin"))) : Type870_c.Method6859_A("{0} dan putar-putar blower di atas port. Jawabannya: {1} harus {2} bersamaan, jadi panaskan yang {3} dulu dan jangan diam di satu sudut.", Method2670_A(Type870_c.Method6855_b("Tahan LMB")), Type870_c.Method6855_b("keempat sudut"), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), Method2670_A(Type870_c.Method6855_b("paling dingin"))));
			if (field2961_A.State == HdmiGame.Stage.Heat)
			{
				Method2675_A(() => Method2672_A(field2961_A.Method2414_a(field2961_A.Aim), 46f), Type870_c.Method6855_b("Panaskan di sini"));
			}
			break;
		case Step.Solder:
		{
			bool fingers = HdmiGame.Fingers;
			Type1076_Y.Verbatim = Type976_p.IsMobile && !fingers;
			if (field2961_A.State == HdmiGame.Stage.Solder && !field2961_A.Close)
			{
				Method2674_A(P_0, Type870_c.Method6855_b("Perbesar dulu"), fingers ? Type870_c.Method6859_A("Ke-19 kakinya terlalu kecil untuk disolder dari sini. {0} di barisan kaki, atau ketuk barisannya.", Method2670_A(Type870_c.Method6855_b("Cubit dengan dua jari"))) : Type870_c.Method6859_A("Ke-19 kakinya terlalu kecil untuk disolder dari sini. {0} di barisan kaki, atau klik barisannya.", Method2670_A(Type870_c.Method6855_b("Putar roda mouse"))));
				Method2675_A(() => Method2672_A(field2961_A.RowWorld, 34f), fingers ? Type870_c.Method6855_b("Ketuk") : Type870_c.Method6855_b("Klik"));
				break;
			}
			Method2674_A(P_0, Type870_c.Method6855_b("Solder satu per satu"), fingers ? Type870_c.Method6859_A("Pegang {0} dengan satu jari dan {1} dengan jari lain, lalu pertemukan kedua ujungnya di kaki yang ditunjuk. Jawabannya: tahan sampai cincinnya {2}, lalu angkat. Terlalu cepat, kaki {3}; terlalu lama, timahnya {4}.", Method2670_A(Type870_c.Method6855_b("SOLDER")), Method2670_A(Type870_c.Method6855_b("TIMAH")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("belum kena"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("menumpuk"), Type1419_p.field13947_G)) : Type870_c.Method6859_A("{0} di kaki yang ditunjuk, lalu {1} (atau klik kanan) supaya timah maju ke ujung solder. Jawabannya: lepas saat cincinnya {2}. Terlalu cepat, kaki {3}; terlalu lama, timahnya {4}.", Method2670_A(Type870_c.Method6855_b("Tahan LMB")), Method2670_A(Type870_c.Method6855_b("tahan Spasi")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("belum kena"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("menumpuk"), Type1419_p.field13947_G)));
			if (field2961_A.State == HdmiGame.Stage.Solder && field2961_A.OnPin < 0 && field2961_A.NextPin >= 0)
			{
				Method2675_A(delegate
				{
					int nextPin = field2961_A.NextPin;
					return (nextPin < 0) ? ((Rect2?)null) : new Rect2?(Method2672_A(field2961_A.Method2428_C(nextPin), 26f));
				}, Type870_c.Method6855_b("Solder + timah di sini"));
			}
			break;
		}
		case Step.Fix:
		{
			int field2984_A = Enumerable.Range(0, 18).FirstOrDefault((int num) => field2961_A.Method2427_b(num), -1);
			int field2985_a = Enumerable.Range(0, 19).FirstOrDefault((int num) => field2961_A.Method2426_B(num) == HdmiGame.Joint.Dry, -1);
			if (field2984_A >= 0)
			{
				Method2674_A(P_0, Type870_c.Method6855_b("Jembatan timah"), Type870_c.Method6859_A("Jawabannya: dua kaki ini {0} oleh timah. {1} tepat di gumpalannya untuk mengangkat timahnya.", BenchHud.Method874_A(Type870_c.Method6855_b("tersambung"), Type1419_p.field13947_G), Method2670_A(Type870_c.Method6855_b("Klik"))));
				Method2675_A(() => Method2672_A(field2961_A.Method2429_c(field2984_A), 30f), Type870_c.Method6855_b("Klik"));
			}
			else
			{
				if (field2985_a < 0)
				{
					break;
				}
				Method2674_A(P_0, Type870_c.Method6855_b("Kaki belum kena"), Type870_c.Method6859_A("Jawabannya: kaki ke-{0} dari kiri {1}. Solder ulang kaki itu, dan kali ini tahan sampai cincinnya {2}.", field2985_a + 1, BenchHud.Method874_A(Type870_c.Method6855_b("belum kena timah"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
				if (field2961_A.OnPin < 0)
				{
					Method2675_A(() => Method2672_A(field2961_A.Method2428_C(field2985_a), 26f), Type870_c.Method6855_b("Solder + timah di sini"));
				}
			}
			break;
		}
		case Step.Test:
			Method2674_A(P_0, Type870_c.Method6855_b("Tes gambar"), Type870_c.Method6859_A("Ke-19 kaki sudah rapi. Tekan {0}: TV tes dicolok ke port baru.", Method2670_A(Type870_c.Method6855_b("Tes Gambar"))));
			if (field2961_A.State == HdmiGame.Stage.Solder)
			{
				Method2675_A(() => Method2671_A(field2961_A.Card?.TestButton), Type870_c.Method6855_b("Klik"), true);
			}
			break;
		}
		Type1076_Y.Verbatim = false;
	}

	public void Method2679_a()
	{
		Type841_x.State?.Method6805_A("hdmi_tour_done");
		Method2680_B();
	}

	public void Method2680_B()
	{
		At = Step.Done;
		Target = null;
		DragFrom = null;
		if (!CardGone)
		{
			field2962_A.Method897_A(field2963_A);
		}
		field2963_A = null;
		if (field2964_A != null && GodotObject.IsInstanceValid(field2964_A))
		{
			field2964_A.QueueFree();
		}
		field2964_A = null;
	}

	[CompilerGenerated]
	private void Method2681_b()
	{
		field2965_a = true;
	}

	[CompilerGenerated]
	private Rect2? Method2682_C()
	{
		Node3D badPort = field2961_A.BadPort;
		if (badPort == null || !GodotObject.IsInstanceValid(badPort))
		{
			return null;
		}
		return Method2672_A(field2961_A.Ctx.Method643_A(badPort), 44f);
	}

	[CompilerGenerated]
	private Rect2? Method2683_c()
	{
		return Method2672_A(field2961_A.Method2414_a(field2961_A.Aim), 46f);
	}

	[CompilerGenerated]
	private Rect2? Method2684_D()
	{
		return Method2672_A(field2961_A.RowWorld, 34f);
	}

	[CompilerGenerated]
	private Rect2? Method2685_d()
	{
		int nextPin = field2961_A.NextPin;
		if (nextPin < 0)
		{
			return null;
		}
		return Method2672_A(field2961_A.Method2428_C(nextPin), 26f);
	}

	[CompilerGenerated]
	private bool Method2686_A(int P_0)
	{
		return field2961_A.Method2427_b(P_0);
	}

	[CompilerGenerated]
	private bool Method2687_a(int P_0)
	{
		return field2961_A.Method2426_B(P_0) == HdmiGame.Joint.Dry;
	}

	[CompilerGenerated]
	private Rect2? Method2688_E()
	{
		return Method2671_A(field2961_A.Card?.TestButton);
	}
}
