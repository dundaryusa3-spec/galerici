using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_G;

public sealed class Type621_x : Type294_X
{
	public enum Step
	{
		Intro,
		Plug,
		Key,
		Os,
		Part,
		Term,
		Driver,
		App,
		Trap,
		Clean,
		Serah,
		Done
	}

	public const string field5508_A = "soft_tour_done";

	public static bool field5509_A;

	private readonly SoftGame field5510_A;

	private readonly BenchHud field5511_A;

	private Type289_w field5512_A;

	private Type295_x field5513_A;

	private bool field5514_a;

	private string field5515_a;

	private Func<Rect2?> field5516_A;

	private ulong field5517_A;

	[CompilerGenerated]
	private Step field5518_A;

	[CompilerGenerated]
	private Rect2? field5519_A;

	[CompilerGenerated]
	private string field5520_B;

	[CompilerGenerated]
	private string field5521_b;

	private const int field5522_A = 8;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field5509_A)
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
				return !Type841_x.State.Method6804_B("soft_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field5518_A;
		}
		[CompilerGenerated]
		private set
		{
			field5518_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field5519_A;
		}
		[CompilerGenerated]
		private set
		{
			field5519_A = value;
		}
	}

	public Rect2? DragFrom => null;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field5520_B;
		}
		[CompilerGenerated]
		private set
		{
			field5520_B = value;
		}
	}

	public Vector2? Side => null;

	public bool Framed => true;

	public bool FrameOnly
	{
		get
		{
			if (Hot != null)
			{
				return Hot.StartsWith("wiz:trap", StringComparison.Ordinal);
			}
			return false;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field5517_A <= 2;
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
				return field5512_A;
			}
			return null;
		}
	}

	public string Hot
	{
		[CompilerGenerated]
		get
		{
			return field5521_b;
		}
		[CompilerGenerated]
		private set
		{
			field5521_b = value;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field5512_A != null && GodotObject.IsInstanceValid(field5512_A))
			{
				return field5512_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public float CardBottom => 0f;

	internal Type621_x(SoftGame P_0)
	{
		field5510_A = P_0;
		field5511_A = P_0.Ctx.Hud;
		field5513_A = new Type295_x(this);
		field5511_A.AddChild(field5513_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static string Method4659_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static string Method4660_a(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13947_G);
	}

	private static int Method4661_A(Step P_0)
	{
		switch (P_0)
		{
		case Step.Intro:
			return 1;
		case Step.Plug:
			return 2;
		case Step.Key:
			return 3;
		case Step.Os:
			return 4;
		case Step.Part:
		case Step.Term:
			return 5;
		case Step.Driver:
			return 6;
		case Step.App:
		case Step.Trap:
		case Step.Clean:
			return 7;
		default:
			return 8;
		}
	}

	private void Method4662_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field5515_a && !CardGone)
		{
			return;
		}
		field5515_a = text;
		if (!CardGone)
		{
			field5512_A.QueueFree();
		}
		field5512_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", Method4661_A(P_0), 8), P_1, Type1076_Y.Method10137_a(P_2), P_3, 304f);
		if (P_4 != null)
		{
			field5512_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field5512_A.B(Method4667_a);
		field5511_A.Method896_A(HudSlot.Right, field5512_A);
	}

	private void Method4663_A(string P_0, string P_1)
	{
		Hot = P_0;
		field5516_A = () => (field5510_A.Screen == null || !GodotObject.IsInstanceValid(field5510_A.Screen)) ? ((Rect2?)null) : field5510_A.Screen.Method4686_A(P_0);
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
	}

	private Step Method4664_A()
	{
		switch (field5510_A.State)
		{
		case SoftGame.Stage.Plug:
			if (!field5514_a)
			{
				return Step.Intro;
			}
			return Step.Plug;
		case SoftGame.Stage.Post:
			return Step.Key;
		case SoftGame.Stage.OsPick:
		case SoftGame.Stage.Distro:
			return Step.Os;
		case SoftGame.Stage.Parts:
			return Step.Part;
		case SoftGame.Stage.Terminal:
			return Step.Term;
		case SoftGame.Stage.Drivers:
			return Step.Driver;
		case SoftGame.Stage.Store:
			if (field5510_A.Wizard != null)
			{
				return Step.Trap;
			}
			if (field5510_A.JunkInstalled.Count > 0)
			{
				return Step.Clean;
			}
			if (!field5510_A.AllMet)
			{
				return Step.App;
			}
			return Step.Serah;
		case SoftGame.Stage.Wait:
			if (At != Step.Done)
			{
				return At;
			}
			return Step.Done;
		default:
			return Step.Done;
		}
	}

	public void Method4665_A(float P_0)
	{
		if (At == Step.Done && field5513_A == null)
		{
			return;
		}
		At = Method4664_A();
		if (At == Step.Done)
		{
			Target = null;
			return;
		}
		field5516_A = null;
		Label = null;
		Hot = null;
		if (field5510_A.State != SoftGame.Stage.Wait)
		{
			Method4666_a(At);
		}
		Target = field5516_A?.Invoke();
		field5517_A = Engine.GetProcessFrames();
	}

	private void Method4666_a(Step P_0)
	{
		Type1172_w job = field5510_A.Job;
		switch (P_0)
		{
		case Step.Intro:
			Method4662_A(P_0, job.Reinstall ? Type870_c.Method6855_b("Lemot & banyak iklan") : Type870_c.Method6855_b("Minta dipasang program"), job.Reinstall ? Type870_c.Method6859_A("Sistemnya penuh program sampah. Laptop {0} dari flashdisk, lalu diisi program yang pelanggan butuhkan. Kebutuhannya ada di kartu {1}.", Method4659_A(Type870_c.Method6855_b("diinstal ulang")), Method4659_A(Type870_c.Method6855_b("PESANAN"))) : Type870_c.Method6859_A("Laptop baru yang masih kosong. Programnya dipasang dari flashdisk. Kebutuhan pelanggan ada di kartu {0}.", Method4659_A(Type870_c.Method6855_b("PESANAN"))), Type870_c.Method6855_b("Mulai"), delegate
			{
				field5514_a = true;
			});
			break;
		case Step.Plug:
			Method4662_A(P_0, Type870_c.Method6855_b("Colok flashdisk"), Type870_c.Method6859_A("{0} flashdisk di sisi kiri laptop.", Method4659_A(Type870_c.Method6855_b("Klik"))));
			if (!field5510_A.Plugged)
			{
				Method4663_A("plug", Type870_c.Method6855_b("Klik"));
			}
			break;
		case Step.Key:
			Method4662_A(P_0, Type870_c.Method6855_b("Boot dari flashdisk"), Type870_c.Method6859_A("Jawabannya: {0}. BIOS menulis tombol mana yang membuka {1}; kalau terlewat, sistem lama yang menyala.", Method4659_A(job.BootKey), Method4659_A(Type870_c.Method6855_b("Boot Menu"))));
			if (field5510_A.KeyOpen)
			{
				Method4663_A("key:" + job.BootKey, job.BootKey);
			}
			break;
		case Step.Os:
		{
			SoftPlat bestPlat = field5510_A.BestPlat;
			Type1167_U type1167_U = Type1173_X.Method11281_A(bestPlat);
			SoftPlat softPlat = ((field5510_A.State == SoftGame.Stage.OsPick && type1167_U.Distro) ? SoftPlat.Pinguin : bestPlat);
			Method4662_A(P_0, Type870_c.Method6855_b("Pilih sistem"), Type870_c.Method6859_A("Jawabannya: {0}. RAM laptop ini {1} GB, sistem itu butuh {2} GB, dan program untuk semua kebutuhan pelanggan ada di sana.", Method4659_A(type1167_U.Name), Method4659_A(job.Ram.ToString()), Method4659_A(type1167_U.Ram.ToString())));
			if (field5510_A.OsSel != softPlat)
			{
				Method4663_A("os:" + softPlat, Type870_c.Method6855_b("Klik"));
			}
			else
			{
				Method4663_A("os:ok", Type870_c.Method6855_b("Klik"));
			}
			break;
		}
		case Step.Part:
			Method4662_A(P_0, Type870_c.Method6855_b("Pilih partisi"), Type870_c.Method6859_A("Jawabannya: partisi {0}, {1} GB. Partisi {2} GB berisi {3}: jangan disentuh.", Method4659_A(Type870_c.Method6855_b("sistem lama")), Method4659_A(job.SysGb.ToString()), Method4660_a(job.DataGb.ToString()), Method4660_a(Type870_c.Method6855_b("data pelanggan"))));
			if (field5510_A.Warning)
			{
				Method4663_A("warn:no", Type870_c.Method6855_b("Batal"));
			}
			else if (field5510_A.PartSel != field5510_A.SystemPart)
			{
				Method4663_A("part:" + field5510_A.SystemPart, Type870_c.Method6855_b("Klik"));
			}
			else
			{
				Method4663_A("part:ok", Type870_c.Method6855_b("Klik"));
			}
			break;
		case Step.Term:
			Method4662_A(P_0, Type870_c.Method6855_b("Pasang lewat terminal"), Type870_c.Method6859_A("Jawabannya: {0}, lalu {1}, lalu {2}.", Method4659_A(Type870_c.Method6855_b(Type1173_X.field11939_A[0].What)), Method4659_A(Type870_c.Method6855_b(Type1173_X.field11939_A[1].What)), Method4659_A(Type870_c.Method6855_b(Type1173_X.field11939_A[2].What))));
			if (field5510_A.TermDueSlot >= 0)
			{
				Method4663_A("cmd:" + field5510_A.TermDueSlot, Type870_c.Method6855_b("Klik"));
			}
			break;
		case Step.Driver:
		{
			int num2 = ((field5510_A.DevSel >= 0) ? field5510_A.DevSel : job.Devices.FindIndex((Type1171_W type1171_W2) => !type1171_W2.Done));
			if (num2 >= 0)
			{
				Type1171_W type1171_W = job.Devices[num2];
				Method4662_A(P_0, Type870_c.Method6855_b("Pasang driver"), Type870_c.Method6859_A("{0} belum punya driver. Jawabannya: driver yang namanya sama dengan chip-nya, {1}.", Method4659_A(Type870_c.Method6855_b(type1171_W.Kind)), Method4659_A(type1171_W.Chip)));
				if (field5510_A.DevSel != num2)
				{
					Method4663_A("dev:" + num2, Type870_c.Method6855_b("Klik"));
				}
				else
				{
					Method4663_A("drv:" + Array.IndexOf(job.Drivers, type1171_W.Chip), Type870_c.Method6855_b("Klik"));
				}
			}
			break;
		}
		case Step.App:
		{
			Type1168_u type1168_u = Type1173_X.Method11285_a(job.Profile, field5510_A.Plat).FirstOrDefault((Type1168_u type1168_u2) => !field5510_A.Method4576_A(type1168_u2.Need));
			if (type1168_u != null)
			{
				Method4662_A(P_0, Type870_c.Method6855_b("Pasang program"), Type870_c.Method6859_A("Untuk {0}, jawabannya: {1}.", Method4659_A(Type870_c.Method6855_b(Type1173_X.Method11280_A(type1168_u.Need))), Method4659_A(type1168_u.Name)));
				Method4663_A("app:" + type1168_u.Id, Type870_c.Method6855_b("Klik"));
			}
			break;
		}
		case Step.Trap:
		{
			int num = Enumerable.Range(0, field5510_A.WizardTraps.Count).FirstOrDefault((int num3) => field5510_A.Method4521_A(num3), -1);
			Method4662_A(P_0, Type870_c.Method6855_b("Awas tawaran tambahan"), (num >= 0) ? Type870_c.Method6859_A("Pemasang ini mau membawa {0}. Jawabannya: {1} dulu, baru {2}.", Method4660_a(Type870_c.Method6855_b("program sampah")), Method4659_A(Type870_c.Method6855_b("buang centangnya")), Method4659_A(Type870_c.Method6855_b("Lanjut"))) : Type870_c.Method6859_A("Tidak ada lagi yang ikut terpasang. Tekan {0}.", Method4659_A(Type870_c.Method6855_b("Lanjut"))));
			if (!(field5510_A.WizardK >= 0f))
			{
				if (num >= 0 && !field5510_A.WizardCustom)
				{
					Method4663_A("wiz:custom", Type870_c.Method6855_b("Klik"));
				}
				else if (num >= 0)
				{
					Method4663_A("wiz:trap" + num, Type870_c.Method6855_b("Buang centang"));
				}
				else
				{
					Method4663_A("wiz:next", Type870_c.Method6855_b("Klik"));
				}
			}
			break;
		}
		case Step.Clean:
			Method4662_A(P_0, Type870_c.Method6855_b("Ada program sampah"), Type870_c.Method6859_A("Sesuatu ikut terpasang. Jawabannya: {0} di deretan yang terpasang untuk mencopotnya.", Method4659_A(Type870_c.Method6855_b("klik tanda silangnya"))));
			Method4663_A("rm:" + field5510_A.JunkInstalled[0], Type870_c.Method6855_b("Copot"));
			break;
		case Step.Serah:
			Method4662_A(P_0, Type870_c.Method6855_b("Serahkan"), Type870_c.Method6859_A("Semua kebutuhan sudah ada programnya. Tekan {0}.", Method4659_A(Type870_c.Method6855_b("Serahkan"))));
			Method4663_A("serah", Type870_c.Method6855_b("Klik"));
			break;
		}
	}

	public void Method4667_a()
	{
		Type841_x.State?.Method6805_A("soft_tour_done");
		Method4668_B();
	}

	public void Method4668_B()
	{
		At = Step.Done;
		Target = null;
		if (!CardGone)
		{
			field5511_A.Method897_A(field5512_A);
		}
		field5512_A = null;
		if (field5513_A != null && GodotObject.IsInstanceValid(field5513_A))
		{
			field5513_A.QueueFree();
		}
		field5513_A = null;
	}

	[CompilerGenerated]
	private void Method4669_b()
	{
		field5514_a = true;
	}

	[CompilerGenerated]
	private bool Method4670_A(Type1168_u P_0)
	{
		return !field5510_A.Method4576_A(P_0.Need);
	}

	[CompilerGenerated]
	private bool Method4671_A(int P_0)
	{
		return field5510_A.Method4521_A(P_0);
	}
}
