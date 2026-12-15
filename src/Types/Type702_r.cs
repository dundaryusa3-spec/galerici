using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

public sealed class Type702_r : Type294_X
{
	public enum Step
	{
		Intro,
		Pull,
		Tool,
		Set,
		Cook,
		Watch,
		Again,
		Finish,
		Done
	}

	public const string field6530_A = "thermo_tour_done";

	public static bool field6531_A;

	private readonly ThermoGame field6532_A;

	private readonly BenchHud field6533_A;

	private Type289_w field6534_A;

	private Type295_x field6535_A;

	private bool field6536_a;

	private string field6537_a;

	private Func<Rect2?> field6538_A;

	private Func<Rect2?> field6539_a;

	private ulong field6540_A;

	[CompilerGenerated]
	private Step field6541_A;

	[CompilerGenerated]
	private Rect2? field6542_A;

	[CompilerGenerated]
	private Rect2? field6543_a;

	[CompilerGenerated]
	private string field6544_B;

	[CompilerGenerated]
	private bool field6545_B;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field6531_A)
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
				return !Type841_x.State.Method6804_B("thermo_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field6541_A;
		}
		[CompilerGenerated]
		private set
		{
			field6541_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field6542_A;
		}
		[CompilerGenerated]
		private set
		{
			field6542_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field6543_a;
		}
		[CompilerGenerated]
		private set
		{
			field6543_a = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field6544_B;
		}
		[CompilerGenerated]
		private set
		{
			field6544_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field6545_B;
		}
		[CompilerGenerated]
		private set
		{
			field6545_B = value;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field6540_A <= 2;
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
				return field6534_A;
			}
			return null;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field6534_A != null && GodotObject.IsInstanceValid(field6534_A))
			{
				return field6534_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field6534_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field6534_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field6534_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	internal Type702_r(ThermoGame P_0)
	{
		field6532_A = P_0;
		field6533_A = P_0.Ctx.Hud;
		field6535_A = new Type295_x(this);
		field6533_A.AddChild(field6535_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method5360_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method5361_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private Rect2 Method5362_A(Vector3 P_0, float P_1 = 40f)
	{
		return new Rect2(field6532_A.Ctx.Method638_B(P_0) - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private static int Method5363_A(Step P_0)
	{
		switch (P_0)
		{
		case Step.Intro:
			return 1;
		case Step.Pull:
			return 2;
		case Step.Tool:
			return 3;
		case Step.Set:
		case Step.Again:
			return 4;
		case Step.Cook:
		case Step.Watch:
			return 5;
		default:
			return 6;
		}
	}

	private void Method5364_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field6537_a && !CardGone)
		{
			return;
		}
		field6537_a = text;
		if (!CardGone)
		{
			field6534_A.QueueFree();
		}
		field6534_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method5363_A(P_0), 6), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field6534_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field6534_A.B(Method5369_a);
		field6533_A.Method896_A(HudSlot.Top, field6534_A);
	}

	private void Method5365_A(Func<Rect2?> P_0, string P_1, bool P_2 = false, Func<Rect2?> P_3 = null)
	{
		field6538_A = P_0;
		field6539_a = P_3;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
		Framed = P_2;
	}

	private Step Method5366_A()
	{
		switch (field6532_A.State)
		{
		case ThermoGame.Stage.Pull:
			if (!field6536_a)
			{
				return Step.Intro;
			}
			return Step.Pull;
		case ThermoGame.Stage.Fit:
		case ThermoGame.Stage.Machine:
			return Step.Tool;
		case ThermoGame.Stage.Cook:
		case ThermoGame.Stage.Read:
			return Step.Watch;
		case ThermoGame.Stage.Next:
			return Step.Set;
		case ThermoGame.Stage.Set:
		{
			ThermoGame.Type689_B now = field6532_A.Now;
			if (now.Tested && Mathf.Abs(now.LastTemp - now.Target) <= field6532_A.Tolerance)
			{
				return Step.Finish;
			}
			if (Mathf.Abs(now.Setting - now.Answer) > 0.05f || field6532_A.Dragging)
			{
				if (now.Tests <= 0)
				{
					return Step.Set;
				}
				return Step.Again;
			}
			return Step.Cook;
		}
		default:
			return Step.Done;
		}
	}

	public void Method5367_A(float P_0)
	{
		if (At != Step.Done || field6535_A != null)
		{
			At = Method5366_A();
			if (At == Step.Done)
			{
				Target = null;
				DragFrom = null;
				return;
			}
			Method5368_a(At);
			Target = field6538_A?.Invoke();
			DragFrom = field6539_a?.Invoke();
			field6540_A = Engine.GetProcessFrames();
		}
	}

	private void Method5368_a(Step P_0)
	{
		field6538_A = null;
		field6539_a = null;
		Label = null;
		Framed = false;
		ThermoGame.Type689_B field6559_A = field6532_A.Now;
		int field6558_A = field6532_A.DialIndex;
		string text = ThermoGame.Method5218_A(field6559_A.Answer);
		switch (P_0)
		{
		case Step.Intro:
			Method5364_A(P_0, Type870_c.Method6855_b("Magnet lemah"), Type870_c.Method6859_A("Termostat magnet melepas tuas saat pelat cukup panas. Yang {0} melepas terlalu cepat: nasi masih mentah. Magnetnya diganti, lalu tuasnya disetel dengan {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("lemah"), Type1419_p.field13947_G), Method5360_A(Type870_c.Method6855_b("Tes Masak"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field6536_a = true;
			});
			break;
		case Step.Pull:
			Method5364_A(P_0, Type870_c.Method6855_b("Cabut magnet lama"), Type870_c.Method6859_A("{0} termostat magnet yang kusam di tengah pelat pemanas. Yang baru langsung dipasang.", Method5360_A(Type870_c.Method6855_b("Klik"))));
			Method5365_A(delegate
			{
				Node3D weakNode = field6532_A.WeakNode;
				return (weakNode == null || !GodotObject.IsInstanceValid(weakNode)) ? ((Rect2?)null) : new Rect2?(Method5362_A(field6532_A.Ctx.Method643_A(weakNode), 44f));
			}, Type870_c.Method6855_b("Klik"));
			break;
		case Step.Tool:
			Method5364_A(P_0, Type870_c.Method6855_b("Ambil Termometer"), Type870_c.Method6859_A("Setelan baru diuji dengan memasak sedikit air. {0} Termometer di roda alat: rice cooker dibalik tegak.", Method5360_A(Type870_c.Method6855_b("Klik"))));
			Method5365_A(() => Method5361_A(field6533_A.Tools?.Method1001_A("termometer")), Type870_c.Method6855_b("Klik"));
			break;
		case Step.Set:
		case Step.Again:
			Method5364_A(P_0, (P_0 == Step.Again) ? Type870_c.Method6855_b("Geser lagi") : (field6559_A.Warm ? Type870_c.Method6855_b("Geser setelan warm") : Type870_c.Method6855_b("Geser setelan")), ((P_0 == Step.Again) ? Type870_c.Method6859_A("Belum pas. Jawabannya: {0} setelan ke garis {1}.", Method5360_A(Type870_c.Method6855_b("seret")), Method5360_A(text)) : Type870_c.Method6859_A("Tiap garis penggaris mengubah suhu cetreknya. Jawabannya untuk rice cooker ini: {0} setelan ke garis {1}.", Method5360_A(Type870_c.Method6855_b("seret")), Method5360_A(text))) + ((field6532_A.Spring > 0f) ? (" " + Type870_c.Method6855_b("Setelannya melenting balik: lebihkan sedikit, atau pakai tombol - dan +.")) : ""));
			Method5365_A(() => Method5362_A(field6532_A.Method5214_A(field6558_A, field6559_A.Answer), 34f), Type870_c.Method6855_b("Seret"), false, () => Method5362_A(field6532_A.Method5214_A(field6558_A, field6532_A.ShownSetting), 34f));
			break;
		case Step.Cook:
			Method5364_A(P_0, Type870_c.Method6855_b("Tes Masak"), Type870_c.Method6859_A("Setelan sudah di garis {0}. {1} tuas COOK ke bawah dan lihat di suhu berapa tuasnya loncat.", Method5360_A(text), Method5360_A(Type870_c.Method6855_b("Seret"))));
			Method5365_A(() => Method5362_A(field6532_A.LeverWorld), Type870_c.Method6855_b("Seret ke bawah"));
			break;
		case Step.Watch:
			Method5364_A(P_0, Type870_c.Method6855_b("Tunggu cetreknya"), field6559_A.Warm ? Type870_c.Method6859_A("Sesudah cetrek, suhu turun ke suhu warm. Yang pas: {0}.", Method5360_A(ThermoGame.Method5219_a(field6559_A.Target))) : Type870_c.Method6859_A("Air memanas, mendidih, lalu habis. Tuas harus loncat di sekitar {0}: lebih cepat nasi mentah, lebih lama berkerak.", Method5360_A(ThermoGame.Method5219_a(field6559_A.Target))));
			Method5365_A(() => Method5361_A(field6532_A.Card), null, true);
			break;
		case Step.Finish:
			Method5364_A(P_0, Type870_c.Method6855_b("Sudah pas"), Type870_c.Method6859_A("Termometer menunjukkan {0}: pas. Tekan {1}.", Method5360_A(ThermoGame.Method5219_a(field6559_A.LastTemp)), Method5360_A(Type870_c.Method6855_b("Selesai"))));
			Method5365_A(() => Method5361_A(field6532_A.Card?.DoneButton), Type870_c.Method6855_b("Klik"), true);
			break;
		}
	}

	public void Method5369_a()
	{
		Type841_x.State?.Method6805_A("thermo_tour_done");
		Method5370_B();
	}

	public void Method5370_B()
	{
		At = Step.Done;
		Target = null;
		DragFrom = null;
		if (!CardGone)
		{
			field6533_A.Method897_A(field6534_A);
		}
		field6534_A = null;
		if (field6535_A != null && GodotObject.IsInstanceValid(field6535_A))
		{
			field6535_A.QueueFree();
		}
		field6535_A = null;
	}
}
