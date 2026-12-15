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
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_G;

[Type730_o(StepKind.Soft)]
[ScriptPath("res://src/Bench/Games/SoftGame.cs")]
public class SoftGame : MiniGame
{
	public enum Stage
	{
		Plug,
		Post,
		Wait,
		OsPick,
		Distro,
		Parts,
		Terminal,
		Drivers,
		Store,
		Handover,
		Done
	}

	public enum WaitKind
	{
		Install,
		OldSystem,
		Setup,
		Splash
	}

	public class Type608_B : Type733_A
	{
		public static readonly StringName field5392_A = "Ticked";

		public static readonly StringName field5393_a = "Begin";

		public static readonly StringName field5394_B = "Y";

		public static readonly StringName field5395_b = "ShowTip";

		public static readonly StringName field5396_C = "Enter";

		public static readonly StringName field5397_c = "Complain";

		public static readonly StringName field5398_D = "Check";

		public static readonly StringName field5399_d = "Plug";

		public static readonly StringName field5400_E = "AfterPlug";

		public static readonly StringName field5401_e = "StartPost";

		public static readonly StringName field5402_F = "PressKey";

		public static readonly StringName field5403_f = "UpdatePost";

		public static readonly StringName field5404_G = "FitsJob";

		public static readonly StringName field5405_g = "SelectOs";

		public static readonly StringName field5406_H = "ConfirmOs";

		public static readonly StringName field5407_h = "BackToOs";

		public static readonly StringName field5408_I = "SelectPart";

		public static readonly StringName field5409_i = "FormatPart";

		public static readonly StringName field5410_J = "WarnAnswer";

		public static readonly StringName field5411_j = "DoFormat";

		public static readonly StringName field5412_K = "TermPick";

		public static readonly StringName field5413_k = "AfterInstall";

		public static readonly StringName field5414_L = "SelectDevice";

		public static readonly StringName field5415_l = "PickDriver";

		public static readonly StringName field5416_M = "EnterStore";

		public static readonly StringName field5417_m = "IsInstalled";

		public static readonly StringName field5418_N = "NeedMet";

		public static readonly StringName field5419_n = "OpenApp";

		public static readonly StringName field5420_O = "ToggleTrap";

		public static readonly StringName field5421_o = "ShowCustom";

		public static readonly StringName field5422_P = "CloseWizard";

		public static readonly StringName field5423_p = "WizardNext";

		public static readonly StringName field5424_Q = "UpdateWizard";

		public static readonly StringName field5425_q = "Remove";

		public static readonly StringName field5426_R = "Handover";

		public static readonly StringName field5427_r = "UpdateHandover";

		public static readonly StringName field5428_S = "OnInput";

		public static readonly StringName field5429_s = "Tick";

		public static readonly StringName field5430_T = "End";
	}

	public class Type609_b : Type734_a
	{
		public static readonly StringName field5431_A = "State";

		public static readonly StringName field5432_a = "Reinstall";

		public static readonly StringName field5433_B = "Fast";

		public static readonly StringName field5434_b = "Plugged";

		public static readonly StringName field5435_C = "PlugK";

		public static readonly StringName field5436_c = "PostT";

		public static readonly StringName field5437_D = "BootWindow";

		public static readonly StringName field5438_d = "KeyOpen";

		public static readonly StringName field5439_E = "KeyLeft";

		public static readonly StringName field5440_e = "KeyHeld";

		public static readonly StringName field5441_F = "BootMisses";

		public static readonly StringName field5442_f = "WrongKeys";

		public static readonly StringName field5443_G = "Waiting";

		public static readonly StringName field5444_g = "WaitTitle";

		public static readonly StringName field5445_H = "WaitK";

		public static readonly StringName field5446_h = "OsSel";

		public static readonly StringName field5447_I = "Plat";

		public static readonly StringName field5448_i = "PartSel";

		public static readonly StringName field5449_J = "Warning";

		public static readonly StringName field5450_j = "DataLost";

		public static readonly StringName field5451_K = "TermDone";

		public static readonly StringName field5452_k = "TermWrongs";

		public static readonly StringName field5453_L = "DevSel";

		public static readonly StringName field5454_l = "DriverWrongs";

		public static readonly StringName field5455_M = "FreeGb";

		public static readonly StringName field5456_m = "UsedGb";

		public static readonly StringName field5457_N = "Wizard";

		public static readonly StringName field5458_n = "WizardCustom";

		public static readonly StringName field5459_O = "WizardK";

		public static readonly StringName field5460_o = "ResultsShown";

		public static readonly StringName field5461_P = "Final";

		public static readonly StringName field5462_p = "Verdict";

		public static readonly StringName field5463_Q = "AppsScore";

		public static readonly StringName field5464_q = "OsScore";

		public static readonly StringName field5465_R = "Screen";

		public static readonly StringName field5466_r = "Card";

		public static readonly StringName field5467_S = "StartTool";

		public static readonly StringName field5468_s = "BestPlat";

		public static readonly StringName field5469_T = "LicenseStock";

		public static readonly StringName field5470_t = "LicensePrice";

		public static readonly StringName field5471_U = "LicensePaid";

		public static readonly StringName field5472_u = "NeedsLicense";

		public static readonly StringName field5473_V = "SystemPart";

		public static readonly StringName field5474_v = "DataPart";

		public static readonly StringName field5475_W = "TermDueSlot";

		public static readonly StringName field5476_w = "AllMet";

		public static readonly StringName field5477_X = "_waitT";

		public static readonly StringName field5478_x = "_waitDur";

		public static readonly StringName field5479_Y = "_appT";

		public static readonly StringName field5480_y = "_appDur";

		public static readonly StringName field5481_Z = "_nag";

		public static readonly StringName field5482_z = "_timer";

		public static readonly StringName field5483_aA = "_par";

		public static readonly StringName field5484_aa = "_ckBoot";

		public static readonly StringName field5485_aB = "_ckOs";

		public static readonly StringName field5486_ab = "_ckDrv";

		public static readonly StringName field5487_aC = "_ckApps";

		public static readonly StringName field5488_ac = "_ckDone";

		public static readonly StringName field5489_aD = "_screen";

		public static readonly StringName field5490_ad = "_card";
	}

	public class Type610_C : Type735_B
	{
	}


	public const int field5320_A = 3;

	public const int field5321_a = 3;

	public const int field5322_B = 3;

	private const float field5323_A = 1.5f;

	[CompilerGenerated]
	private Stage field5324_A;

	[CompilerGenerated]
	private Type1172_w field5325_A;

	[CompilerGenerated]
	private Type1099_G field5326_A;

	[CompilerGenerated]
	private bool field5327_A;

	[CompilerGenerated]
	private bool field5328_a;

	[CompilerGenerated]
	private float field5329_a;

	[CompilerGenerated]
	private float field5330_B;

	[CompilerGenerated]
	private float field5331_b;

	[CompilerGenerated]
	private int field5332_b;

	[CompilerGenerated]
	private int field5333_C;

	[CompilerGenerated]
	private WaitKind field5334_A;

	[CompilerGenerated]
	private string field5335_A;

	[CompilerGenerated]
	private SoftPlat field5336_A;

	[CompilerGenerated]
	private SoftPlat field5337_a;

	[CompilerGenerated]
	private int field5338_c = -1;

	[CompilerGenerated]
	private bool field5339_B;

	[CompilerGenerated]
	private bool field5340_b;

	[CompilerGenerated]
	private int field5341_D;

	[CompilerGenerated]
	private int field5342_d;

	[CompilerGenerated]
	private int field5343_E = -1;

	[CompilerGenerated]
	private int field5344_e;

	[CompilerGenerated]
	private int field5345_F;

	[CompilerGenerated]
	private string field5346_a;

	[CompilerGenerated]
	private bool field5347_C;

	[CompilerGenerated]
	private int field5348_f;

	[CompilerGenerated]
	private float field5349_C = 0.6f;

	[CompilerGenerated]
	private bool field5350_c;

	[CompilerGenerated]
	private float field5351_c;

	[CompilerGenerated]
	private float field5352_D = 1f;

	private readonly List<string> field5353_A = new List<string>();

	private readonly List<string> field5354_a = new List<string>();

	private readonly List<string> field5355_B = new List<string>();

	private readonly List<bool> field5356_A = new List<bool>();

	private readonly List<(string Text, int Mark)> field5357_A = new List<(string, int)>();

	private float field5358_d;

	private float field5359_E;

	private float field5360_e;

	private float field5361_F;

	private float field5362_f;

	private float field5363_G;

	private float field5364_g;

	private Action field5365_A;

	private int field5366_G = -1;

	private int field5367_g = -1;

	private int field5368_H = -1;

	private int field5369_h = -1;

	private int field5370_I = -1;

	private SoftScreen field5371_A;

	private Type616_X field5372_A;

	private Type621_x field5373_A;

	public const string field5374_B = "soft_lic_";

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field5324_A;
		}
		[CompilerGenerated]
		private set
		{
			field5324_A = value;
		}
	}

	public Type1172_w Job
	{
		[CompilerGenerated]
		get
		{
			return field5325_A;
		}
		[CompilerGenerated]
		private set
		{
			field5325_A = value;
		}
	}

	public bool Reinstall => Job?.Reinstall ?? false;

	public Type1099_G Diff
	{
		[CompilerGenerated]
		get
		{
			return field5326_A;
		}
		[CompilerGenerated]
		private set
		{
			field5326_A = value;
		}
	}

	public bool Fast
	{
		[CompilerGenerated]
		get
		{
			return field5327_A;
		}
		[CompilerGenerated]
		private set
		{
			field5327_A = value;
		}
	}

	public bool Plugged
	{
		[CompilerGenerated]
		get
		{
			return field5328_a;
		}
		[CompilerGenerated]
		private set
		{
			field5328_a = value;
		}
	}

	public float PlugK
	{
		[CompilerGenerated]
		get
		{
			return field5329_a;
		}
		[CompilerGenerated]
		private set
		{
			field5329_a = value;
		}
	}

	public float PostT
	{
		[CompilerGenerated]
		get
		{
			return field5330_B;
		}
		[CompilerGenerated]
		private set
		{
			field5330_B = value;
		}
	}

	public float BootWindow
	{
		[CompilerGenerated]
		get
		{
			return field5331_b;
		}
		[CompilerGenerated]
		private set
		{
			field5331_b = value;
		}
	}

	public bool KeyOpen
	{
		get
		{
			if (State == Stage.Post)
			{
				return PostT >= 1.5f;
			}
			return false;
		}
	}

	public float KeyLeft
	{
		get
		{
			if (KeyOpen)
			{
				if (!KeyHeld)
				{
					return Mathf.Clamp(1f - (PostT - 1.5f) / BootWindow, 0f, 1f);
				}
				return 1f;
			}
			return 1f;
		}
	}

	public bool KeyHeld
	{
		get
		{
			if (field5373_A == null)
			{
				return BootMisses + WrongKeys >= 3;
			}
			return true;
		}
	}

	public int BootMisses
	{
		[CompilerGenerated]
		get
		{
			return field5332_b;
		}
		[CompilerGenerated]
		private set
		{
			field5332_b = value;
		}
	}

	public int WrongKeys
	{
		[CompilerGenerated]
		get
		{
			return field5333_C;
		}
		[CompilerGenerated]
		private set
		{
			field5333_C = value;
		}
	}

	public WaitKind Waiting
	{
		[CompilerGenerated]
		get
		{
			return field5334_A;
		}
		[CompilerGenerated]
		private set
		{
			field5334_A = value;
		}
	}

	public string WaitTitle
	{
		[CompilerGenerated]
		get
		{
			return field5335_A;
		}
		[CompilerGenerated]
		private set
		{
			field5335_A = value;
		}
	}

	public float WaitK
	{
		get
		{
			if (!(field5359_E <= 0f))
			{
				return Mathf.Clamp(field5358_d / field5359_E, 0f, 1f);
			}
			return 1f;
		}
	}

	public SoftPlat OsSel
	{
		[CompilerGenerated]
		get
		{
			return field5336_A;
		}
		[CompilerGenerated]
		private set
		{
			field5336_A = value;
		}
	}

	public SoftPlat Plat
	{
		[CompilerGenerated]
		get
		{
			return field5337_a;
		}
		[CompilerGenerated]
		private set
		{
			field5337_a = value;
		}
	}

	public Type1167_U Os => Type1173_X.Method11281_A(Plat);

	public int PartSel
	{
		[CompilerGenerated]
		get
		{
			return field5338_c;
		}
		[CompilerGenerated]
		private set
		{
			field5338_c = value;
		}
	}

	public bool Warning
	{
		[CompilerGenerated]
		get
		{
			return field5339_B;
		}
		[CompilerGenerated]
		private set
		{
			field5339_B = value;
		}
	}

	public bool DataLost
	{
		[CompilerGenerated]
		get
		{
			return field5340_b;
		}
		[CompilerGenerated]
		private set
		{
			field5340_b = value;
		}
	}

	public int TermDone
	{
		[CompilerGenerated]
		get
		{
			return field5341_D;
		}
		[CompilerGenerated]
		private set
		{
			field5341_D = value;
		}
	}

	public int TermWrongs
	{
		[CompilerGenerated]
		get
		{
			return field5342_d;
		}
		[CompilerGenerated]
		private set
		{
			field5342_d = value;
		}
	}

	public int DevSel
	{
		[CompilerGenerated]
		get
		{
			return field5343_E;
		}
		[CompilerGenerated]
		private set
		{
			field5343_E = value;
		}
	}

	public int DriverWrongs
	{
		[CompilerGenerated]
		get
		{
			return field5344_e;
		}
		[CompilerGenerated]
		private set
		{
			field5344_e = value;
		}
	}

	public IReadOnlyList<string> Installed => field5353_A;

	public IReadOnlyList<string> JunkInstalled => field5354_a;

	public int FreeGb
	{
		[CompilerGenerated]
		get
		{
			return field5345_F;
		}
		[CompilerGenerated]
		private set
		{
			field5345_F = value;
		}
	}

	public int UsedGb => field5353_A.Sum((string P_0) => Type1173_X.Method11282_A(P_0)?.Size ?? 0) + field5354_a.Count;

	public string Wizard
	{
		[CompilerGenerated]
		get
		{
			return field5346_a;
		}
		[CompilerGenerated]
		private set
		{
			field5346_a = value;
		}
	}

	public IReadOnlyList<string> WizardTraps => field5355_B;

	public bool WizardCustom
	{
		[CompilerGenerated]
		get
		{
			return field5347_C;
		}
		[CompilerGenerated]
		private set
		{
			field5347_C = value;
		}
	}

	public float WizardK
	{
		get
		{
			if (!(field5361_F <= 0f))
			{
				return Mathf.Clamp(field5360_e / field5361_F, 0f, 1f);
			}
			return -1f;
		}
	}

	public IReadOnlyList<(string Text, int Mark)> Results => field5357_A;

	public int ResultsShown
	{
		[CompilerGenerated]
		get
		{
			return field5348_f;
		}
		[CompilerGenerated]
		private set
		{
			field5348_f = value;
		}
	}

	public float Final
	{
		[CompilerGenerated]
		get
		{
			return field5349_C;
		}
		[CompilerGenerated]
		private set
		{
			field5349_C = value;
		}
	}

	public bool Verdict
	{
		[CompilerGenerated]
		get
		{
			return field5350_c;
		}
		[CompilerGenerated]
		private set
		{
			field5350_c = value;
		}
	}

	public float AppsScore
	{
		[CompilerGenerated]
		get
		{
			return field5351_c;
		}
		[CompilerGenerated]
		private set
		{
			field5351_c = value;
		}
	}

	public float OsScore
	{
		[CompilerGenerated]
		get
		{
			return field5352_D;
		}
		[CompilerGenerated]
		private set
		{
			field5352_D = value;
		}
	}

	public SoftScreen Screen => field5371_A;

	public Type616_X Card => field5372_A;

	public Type621_x Guide => field5373_A;

	public override string StartTool => null;

	public SoftPlat[] Offered
	{
		get
		{
			if (State == Stage.Distro)
			{
				return new SoftPlat[5]
				{
					SoftPlat.Mentol,
					SoftPlat.Enteng,
					SoftPlat.Studio,
					SoftPlat.Kala,
					SoftPlat.Lengkung
				};
			}
			return new SoftPlat[3]
			{
				SoftPlat.J11,
				SoftPlat.J10,
				SoftPlat.Pinguin
			};
		}
	}

	public SoftPlat BestPlat
	{
		get
		{
			SoftPlat[] array = ((!Diff.SoftDistro) ? new SoftPlat[3]
			{
				SoftPlat.Pinguin,
				SoftPlat.J10,
				SoftPlat.J11
			} : new SoftPlat[7]
			{
				SoftPlat.Mentol,
				SoftPlat.Enteng,
				SoftPlat.Studio,
				SoftPlat.Kala,
				SoftPlat.Lengkung,
				SoftPlat.J10,
				SoftPlat.J11
			});
			foreach (SoftPlat softPlat in array)
			{
				if (Type1173_X.Method11287_A(softPlat, Job.Profile, Job.Ram))
				{
					return softPlat;
				}
			}
			return SoftPlat.J10;
		}
	}

	public int LicenseStock => Type841_x.State?.Method6802_A("part_lisensi") ?? 0;

	public long LicensePrice => Type841_x.Sim?.Method12245_A("part_lisensi", true) ?? 0;

	public bool LicensePaid
	{
		get
		{
			if (Type841_x.State != null && base.Ctx?.Ticket != null)
			{
				return Type841_x.State.Method6804_B("soft_lic_" + base.Ctx.Ticket.No);
			}
			return false;
		}
	}

	public bool NeedsLicense
	{
		get
		{
			Type1167_U type1167_U = Type1173_X.Method11281_A(OsSel);
			if (type1167_U != null && type1167_U.License && !LicensePaid)
			{
				return LicenseStock <= 0;
			}
			return false;
		}
	}

	public int SystemPart => Array.FindIndex(Job.Parts, (Type1170_v P_0) => P_0.Kind == 1);

	public int DataPart => Array.FindIndex(Job.Parts, (Type1170_v P_0) => P_0.Kind == 2);

	public int TermDueSlot => Array.IndexOf(Job.CommandOrder, TermDone);

	public bool AllMet => Job.Profile.Needs.All(Method4576_A);

	public bool Method4521_A(int P_0)
	{
		if (P_0 >= 0 && P_0 < field5356_A.Count)
		{
			return field5356_A[P_0];
		}
		return false;
	}

	public override void Virtual_A()
	{
		Diff = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		Fast = (Type841_x.Sim?.Method12176_aD("flashdisk") ?? 1) >= 2;
		Job = Type1173_X.Method11290_A(base.Ctx.Ticket?.Seed ?? 1, base.Step?.Target != "Apps", Diff);
		if (Fast)
		{
			Job.Devices.Clear();
		}
		BootWindow = Mathf.Clamp(Method5662_B(Diff.SoftBootWindow), 1f, 6f);
		field5364_g = (Reinstall ? 95f : 50f);
		List<string> list = new List<string>();
		if (Reinstall)
		{
			field5366_G = list.Count;
			list.Add(Type870_c.Method6855_b("Boot dari flashdisk"));
			field5367_g = list.Count;
			list.Add(Type870_c.Method6855_b("Pasang sistem, jaga data"));
			if (Job.Devices.Count > 0)
			{
				field5368_H = list.Count;
				list.Add(Type870_c.Method6855_b("Pasang driver"));
			}
		}
		else
		{
			field5366_G = list.Count;
			list.Add(Type870_c.Method6855_b("Colok flashdisk"));
		}
		field5369_h = list.Count;
		list.Add(Type870_c.Method6855_b("Pasang program yang diminta"));
		field5370_I = list.Count;
		list.Add(Type870_c.Method6855_b("Serahkan ke pelanggan"));
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(list.ToArray());
		base.Ctx.Method679_D(null);
		base.Ctx.Hud.Method928_a(false);
		base.Ctx.Hud.Method929_B(false);
		if (Type976_p.IsMobile)
		{
			base.Ctx.Hud.Method930_b(false);
		}
		base.Ctx.Hands.Right.Method771_A();
		base.Ctx.Hands.Right.Method801_a();
		field5372_A = base.Ctx.Hud.Method896_A(Type976_p.IsMobile ? HudSlot.Right : HudSlot.Note, new Type616_X(this));
		field5371_A = new SoftScreen(this);
		base.Ctx.Hud.World.AddChild(field5371_A, forceReadableName: false, InternalMode.Disabled);
		if (Type621_x.Pending)
		{
			field5373_A = new Type621_x(this);
		}
		State = Stage.Plug;
		Method4542_b();
	}

	private static string Method4541_a(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private void Method4542_b()
	{
		string text = State switch
		{
			Stage.Plug => Type870_c.Method6859_A("{0} flashdisk installer di sisi laptop untuk mencoloknya.", Method4541_a(Type870_c.Method6855_b("[lb]Klik[rb]"))), 
			Stage.Post => (Job.BootKeys.Length > 1) ? Type870_c.Method6859_A("Baca layar BIOS: tekan tombol yang membuka {0}, sebelum sistem lama menyala.", Method4541_a(Type870_c.Method6855_b("Boot Menu"))) : Type870_c.Method6859_A("Tekan {0} begitu BIOS memintanya, sebelum sistem lama menyala.", Method4541_a("F12")), 
			Stage.OsPick => Type870_c.Method6859_A("Pilih sistem yang {0} laptop ini kuat menjalankannya dan yang punya program untuk kebutuhan pelanggan.", Method4541_a(Type870_c.Method6855_b("RAM"))), 
			Stage.Distro => Type870_c.Method6859_A("Tiap distro untuk orang yang berbeda. Cocokkan dengan {0} dan dengan RAM laptopnya.", Method4541_a(Type870_c.Method6855_b("cerita pelanggan"))), 
			Stage.Parts => Type870_c.Method6859_A("Pasang di partisi {0}. Partisi {1} pelanggan jangan diformat: isinya tidak bisa kembali.", Method4541_a(Type870_c.Method6855_b("sistem lama")), BenchHud.Method874_A(Type870_c.Method6855_b("data"), Type1419_p.field13947_G)), 
			Stage.Terminal => Type870_c.Method6859_A("Tanpa penginstal: jalankan perintahnya {0}. Disk dibagi dulu, sistem disalin, pemuat boot terakhir.", Method4541_a(Type870_c.Method6855_b("berurutan"))), 
			Stage.Drivers => Type870_c.Method6859_A("{0} perangkat bertanda seru, lalu driver yang {1} dengan chip-nya.", Method4541_a(Type870_c.Method6855_b("[lb]Klik[rb]")), Method4541_a(Type870_c.Method6855_b("namanya sama"))), 
			Stage.Store => Type870_c.Method6859_A("Pasang program untuk tiap kebutuhan pelanggan. Di tiap pemasang, {0} tawaran tambahan. Lalu tekan {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("buang centang"), Type1419_p.field13947_G), Method4541_a(Type870_c.Method6855_b("Serahkan"))), 
			_ => null, 
		};
		base.Ctx.Hud.Method919_C(text);
	}

	private void Method4543_A(Stage P_0)
	{
		State = P_0;
		Method4542_b();
	}

	private void Method4544_B(string P_0)
	{
		if (!(field5362_f > 0f))
		{
			field5362_f = 0.6f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13943_E, null, 30);
			base.Ctx.Method663_A("ui_error", -9f);
			if (field5371_A != null && GodotObject.IsInstanceValid(field5371_A))
			{
				field5371_A.Method4682_A();
			}
		}
	}

	private void Method4545_a(int P_0)
	{
		if (P_0 >= 0 && !base.Ctx.Hud.Method885_A(P_0))
		{
			base.Ctx.Hud.Method884_A(P_0);
		}
	}

	private void Method4546_A(WaitKind P_0, string P_1, float P_2, Action P_3)
	{
		Waiting = P_0;
		WaitTitle = P_1;
		field5358_d = 0f;
		field5359_E = P_2;
		field5365_A = P_3;
		Method4543_A(Stage.Wait);
	}

	public void Method4547_C()
	{
		if (State == Stage.Plug && !Plugged)
		{
			Plugged = true;
			base.Ctx.Method663_A("part_snap", -4f);
		}
	}

	private void Method4548_c()
	{
		if (Reinstall)
		{
			Method4549_D();
			return;
		}
		Plat = SoftPlat.J11;
		Method4545_a(field5366_G);
		base.Ctx.Method663_A("power_on", -8f);
		Method4546_A(WaitKind.Splash, Type870_c.Method6859_A("Menyalakan {0}", Os.Name), Fast ? 0.7f : 1.2f, Method4573_G);
	}

	private void Method4549_D()
	{
		PostT = 0f;
		Method4543_A(Stage.Post);
		base.Ctx.Method663_A("power_on", -8f);
	}

	public void Method4550_b(string P_0)
	{
		if (State == Stage.Post && KeyOpen && ((ReadOnlySpan<string>)Job.BootKeys).Contains(P_0))
		{
			if (P_0 == Job.BootKey)
			{
				Method4545_a(field5366_G);
				base.Ctx.Method663_A("ui_confirm", -6f);
				Method4543_A(Stage.OsPick);
			}
			else
			{
				WrongKeys++;
				base.Ctx.Method663_A("ui_error", -8f);
				Method4546_A(WaitKind.Setup, Type870_c.Method6855_b("Bukan tombol itu"), 1.8f, Method4549_D);
			}
		}
	}

	private void Method4551_A(float P_0)
	{
		PostT += P_0;
		if (!KeyHeld && !(PostT < 1.5f + BootWindow))
		{
			BootMisses++;
			base.Ctx.Method656_A(Hit.Miss, null, Type870_c.Method6855_b("TERLEWAT!"));
			Method4546_A(WaitKind.OldSystem, Type870_c.Method6855_b("Sistem lama menyala"), 2.2f, Method4549_D);
		}
	}

	public bool Method4553_A(SoftPlat P_0)
	{
		if (P_0 != SoftPlat.Pinguin || !Diff.SoftDistro)
		{
			return Type1173_X.Method11287_A(P_0, Job.Profile, Job.Ram);
		}
		return Type1173_X.Method11288_A(true).Any((SoftPlat softPlat) => (softPlat & SoftPlat.Jendela) == 0 && Type1173_X.Method11287_A(softPlat, Job.Profile, Job.Ram));
	}

	public void Method4559_a(SoftPlat P_0)
	{
		Stage state = State;
		bool flag = (uint)(state - 3) <= 1u;
		if (flag && MemoryExtensions.Contains(Offered, P_0, null))
		{
			OsSel = P_0;
			base.Ctx.Method663_A("ui_click", -8f);
		}
	}

	public void Method4560_d()
	{
		Stage state = State;
		if ((uint)(state - 3) <= 1u)
		{
			if (OsSel == SoftPlat.None || !MemoryExtensions.Contains(Offered, OsSel, null))
			{
				Method4544_B(Type870_c.Method6855_b("Pilih dulu sistemnya"));
			}
			else if (OsSel == SoftPlat.Pinguin && Diff.SoftDistro)
			{
				OsSel = SoftPlat.None;
				base.Ctx.Method663_A("ui_confirm", -8f);
				Method4543_A(Stage.Distro);
			}
			else if (!NeedsLicense || (Type841_x.Sim != null && Type841_x.Sim.Method12246_A("part_lisensi", 1, true)))
			{
				Plat = OsSel;
				base.Ctx.Method663_A("ui_confirm", -6f);
				Method4543_A(Stage.Parts);
			}
		}
	}

	public void Method4561_E()
	{
		if (State == Stage.Distro)
		{
			OsSel = SoftPlat.None;
			Method4543_A(Stage.OsPick);
		}
	}

	public void Method4564_B(int P_0)
	{
		if (State == Stage.Parts && !Warning && P_0 >= 0 && P_0 < Job.Parts.Length)
		{
			Type1170_v type1170_v = Job.Parts[P_0];
			if (type1170_v.Kind == 0)
			{
				Method4544_B(Type870_c.Method6855_b("Terlalu kecil untuk sistem"));
				return;
			}
			if (type1170_v.Kind == 2 && Diff.SoftData == 0)
			{
				Method4544_B(Type870_c.Method6855_b("Terkunci: data pelanggan"));
				return;
			}
			PartSel = P_0;
			base.Ctx.Method663_A("ui_click", -8f);
		}
	}

	public void Method4565_e()
	{
		if (State == Stage.Parts && !Warning)
		{
			if (PartSel < 0)
			{
				Method4544_B(Type870_c.Method6855_b("Pilih dulu partisinya"));
			}
			else if (Job.Parts[PartSel].Kind == 2 && Diff.SoftData == 1)
			{
				Warning = true;
				base.Ctx.Method663_A("ui_error", -10f);
			}
			else
			{
				Method4567_F();
			}
		}
	}

	public void Method4566_A(bool P_0)
	{
		if (State == Stage.Parts && Warning)
		{
			Warning = false;
			if (P_0)
			{
				Method4567_F();
			}
			else
			{
				base.Ctx.Method663_A("ui_click", -8f);
			}
		}
	}

	private void Method4567_F()
	{
		if (Job.Parts[PartSel].Kind == 2)
		{
			DataLost = true;
			base.Ctx.Method656_A(Hit.Miss, null, Type870_c.Method6855_b("DATA PELANGGAN HILANG!"));
		}
		else
		{
			base.Ctx.Method663_A("ui_confirm", -6f);
		}
		if (Os.Terminal)
		{
			Method4543_A(Stage.Terminal);
			return;
		}
		Method4546_A(WaitKind.Install, Type870_c.Method6859_A("Memasang {0}", Os.Name), Fast ? 2f : 5f, Method4570_f);
	}

	public void Method4568_b(int P_0)
	{
		if (State != Stage.Terminal || P_0 < 0 || P_0 >= Job.CommandOrder.Length)
		{
			return;
		}
		int num = Job.CommandOrder[P_0];
		if (num < TermDone)
		{
			return;
		}
		if (num != TermDone)
		{
			TermWrongs++;
			base.Ctx.Method656_A(Hit.Miss, null, Type870_c.Method6855_b("URUTAN SALAH!"));
			return;
		}
		TermDone++;
		base.Ctx.Method663_A("typing", -6f);
		if (TermDone >= Type1173_X.field11939_A.Length)
		{
			Method4546_A(WaitKind.Splash, Type870_c.Method6859_A("Menyalakan {0}", Os.Name), 1.2f, Method4570_f);
		}
	}

	private void Method4570_f()
	{
		if (Os.License && !LicensePaid && Type841_x.Sim != null && Type841_x.Sim.Method12244_A("part_lisensi", 1, base.Ctx.Ticket))
		{
			Type841_x.State?.Method6805_A("soft_lic_" + base.Ctx.Ticket.No);
		}
		Method4545_a(field5367_g);
		base.Ctx.Method663_A("star_gain", -10f);
		if (Job.Devices.Count > 0)
		{
			DevSel = -1;
			Method4543_A(Stage.Drivers);
		}
		else
		{
			Method4573_G();
		}
	}

	public void Method4571_C(int P_0)
	{
		if (State == Stage.Drivers && P_0 >= 0 && P_0 < Job.Devices.Count && !Job.Devices[P_0].Done)
		{
			DevSel = P_0;
			base.Ctx.Method663_A("ui_click", -8f);
		}
	}

	public void Method4572_c(int P_0)
	{
		if (State != Stage.Drivers || P_0 < 0 || P_0 >= Job.Drivers.Length)
		{
			return;
		}
		if (DevSel < 0)
		{
			Method4544_B(Type870_c.Method6855_b("Klik dulu perangkatnya"));
			return;
		}
		Type1171_W type1171_W = Job.Devices[DevSel];
		if (Type1173_X.Method11291_A(type1171_W, Job.Drivers[P_0]))
		{
			type1171_W.Done = true;
			base.Ctx.Method663_A("quiz_correct", -8f);
		}
		else
		{
			DriverWrongs++;
			type1171_W.Wrongs++;
			base.Ctx.Method656_A(Hit.Miss, null, Type870_c.Method6855_b("DRIVER TIDAK COCOK"));
			if (type1171_W.Wrongs < 3)
			{
				return;
			}
			type1171_W.Done = true;
		}
		DevSel = Job.Devices.FindIndex((Type1171_W type1171_W2) => !type1171_W2.Done);
		if (DevSel >= 0)
		{
			DevSel = -1;
			return;
		}
		Method4545_a(field5368_H);
		Method4573_G();
	}

	private void Method4573_G()
	{
		FreeGb = Type1173_X.Method11289_A(Job, Plat);
		Method4543_A(Stage.Store);
	}

	public bool Method4574_C(string P_0)
	{
		return field5353_A.Contains(P_0);
	}

	public bool Method4575_A(Type1168_u P_0)
	{
		if (P_0 != null)
		{
			return MemoryExtensions.Contains(Job.Profile.Needs, P_0.Need, null);
		}
		return false;
	}

	public bool Method4576_A(SoftNeed P_0)
	{
		return field5353_A.Any(delegate(string text)
		{
			Type1168_u type1168_u = Type1173_X.Method11282_A(text);
			return type1168_u != null && type1168_u.Need == P_0;
		});
	}

	public void Method4578_c(string P_0)
	{
		if (State != Stage.Store || Wizard != null)
		{
			return;
		}
		Type1168_u type1168_u = Type1173_X.Method11282_A(P_0);
		if (type1168_u == null)
		{
			return;
		}
		if (Method4574_C(P_0))
		{
			Method4544_B(Type870_c.Method6855_b("Sudah terpasang"));
			return;
		}
		if (!Type1173_X.Method11283_A(type1168_u, Plat))
		{
			Method4544_B(Type870_c.Method6855_b("Tidak ada untuk sistem ini"));
			return;
		}
		if (UsedGb + type1168_u.Size > FreeGb)
		{
			Method4544_B(Type870_c.Method6855_b("Disk tidak cukup"));
			return;
		}
		Wizard = P_0;
		field5355_B.Clear();
		field5356_A.Clear();
		if (Job.Traps.TryGetValue(P_0, out var value))
		{
			foreach (string item in value.Where((string item) => !field5354_a.Contains(item)))
			{
				field5355_B.Add(item);
				field5356_A.Add(item: true);
			}
		}
		WizardCustom = Diff.SoftTraps < 2;
		field5361_F = 0f;
		base.Ctx.Method663_A("ui_click", -8f);
	}

	public void Method4579_D(int P_0)
	{
		if (Wizard != null && !(WizardK >= 0f) && P_0 >= 0 && P_0 < field5356_A.Count)
		{
			field5356_A[P_0] = !field5356_A[P_0];
			base.Ctx.Method663_A("ui_click", -10f, field5356_A[P_0] ? 1f : 1.2f);
		}
	}

	public void Method4580_g()
	{
		if (Wizard != null && !(WizardK >= 0f))
		{
			WizardCustom = true;
			base.Ctx.Method663_A("ui_click", -8f);
		}
	}

	public void Method4581_H()
	{
		if (Wizard != null && !(WizardK >= 0f))
		{
			Wizard = null;
			base.Ctx.Method663_A("ui_cancel", -8f);
		}
	}

	public void Method4582_h()
	{
		if (Wizard != null && !(WizardK >= 0f))
		{
			Type1168_u type1168_u = Type1173_X.Method11282_A(Wizard);
			field5360_e = 0f;
			field5361_F = (0.7f + 0.07f * (float)type1168_u.Size) * (Fast ? 0.45f : 1f);
			base.Ctx.Method663_A("ui_confirm", -8f);
		}
	}

	private void Method4583_a(float P_0)
	{
		if (Wizard == null || field5361_F <= 0f)
		{
			return;
		}
		field5360_e += P_0;
		if (field5360_e < field5361_F)
		{
			return;
		}
		field5361_F = 0f;
		field5353_A.Add(Wizard);
		List<string> list = new List<string>();
		for (int i = 0; i < field5355_B.Count; i++)
		{
			if (field5356_A[i] && !field5354_a.Contains(field5355_B[i]))
			{
				field5354_a.Add(field5355_B[i]);
				list.Add(field5355_B[i]);
			}
		}
		Wizard = null;
		base.Ctx.Method663_A("part_snap", -6f, 1.15f);
		if (list.Count > 0 && Diff.SoftTraps < 2)
		{
			base.Ctx.Method655_A(Type870_c.Method6859_A("Ikut terpasang: {0}", string.Join(", ", list.Select((string text) => Type870_c.Method6855_b(text)))), Type1419_p.field13943_E, null, 28);
			base.Ctx.Method663_A("ui_error", -12f);
		}
		if (AllMet && field5354_a.Count == 0)
		{
			Method4545_a(field5369_h);
		}
	}

	public void Method4584_D(string P_0)
	{
		if (State == Stage.Store && Wizard == null && (field5353_A.Remove(P_0) || field5354_a.Remove(P_0)))
		{
			base.Ctx.Method663_A("ui_cancel", -8f);
			if (AllMet && field5354_a.Count == 0)
			{
				Method4545_a(field5369_h);
			}
		}
	}

	public void Method4585_I()
	{
		if (State != Stage.Store || Wizard != null)
		{
			return;
		}
		if (field5353_A.Count == 0)
		{
			Method4544_B(Type870_c.Method6855_b("Belum ada program yang terpasang"));
			return;
		}
		SoftNeed[] field5500_A = Job.Profile.Needs;
		int num = field5500_A.Count(Method4576_A);
		int num2 = field5353_A.Count((string P_0) => !MemoryExtensions.Contains(field5500_A, Type1173_X.Method11282_A(P_0).Need, null));
		AppsScore = Mathf.Clamp((float)num / (float)field5500_A.Length - 0.12f * (float)field5354_a.Count - 0.04f * (float)num2, 0f, 1f);
		float num3 = AppsScore;
		field5357_A.Clear();
		if (Reinstall)
		{
			OsScore = Type1173_X.Method11286_A(Os, Job.Profile, Job.Ram);
			field5357_A.Add((OsScore >= 1f) ? (Type870_c.Method6859_A("{0}: lancar", Os.Name), 1) : ((OsScore >= 0.5f) ? (Type870_c.Method6859_A("{0}: lemot, RAM hanya {1} GB", Os.Name, Job.Ram), 0) : (Type870_c.Method6859_A("{0}: pelanggan bingung, sistem ini khusus untuk {1}", Os.Name, string.Join(" / ", (Os.OnlyFor ?? Array.Empty<SoftNeed>()).Select((SoftNeed P_0) => Type870_c.Method6855_b(Type1173_X.Method11280_A(P_0))))), 0)));
			field5357_A.Add(DataLost ? (Type870_c.Method6855_b("Data pelanggan: HILANG"), 0) : (Type870_c.Method6855_b("Data pelanggan: utuh"), 1));
			float num4 = ((Job.Devices.Count == 0) ? 1f : Mathf.Max(0f, 1f - 0.25f * (float)DriverWrongs));
			if (Job.Devices.Count > 0)
			{
				field5357_A.Add((DriverWrongs == 0) ? (Type870_c.Method6855_b("Driver: lengkap"), 1) : (Type870_c.Method6859_A("Driver: {0} kali salah pasang", DriverWrongs), 2));
			}
			num3 = 0.25f * OsScore + 0.25f * (DataLost ? 0f : 1f) + 0.1f * num4 + 0.4f * AppsScore - 0.05f * (float)(BootMisses + WrongKeys) - 0.05f * (float)TermWrongs;
			if (DataLost)
			{
				num3 = Mathf.Min(num3, 0.35f);
			}
		}
		SoftNeed[] array = field5500_A;
		foreach (SoftNeed field5501_A in array)
		{
			Type1168_u type1168_u = field5353_A.Select(Type1173_X.Method11282_A).FirstOrDefault((Type1168_u P_0) => P_0.Need == field5501_A);
			string text = Type870_c.Method6855_b(Type1173_X.Method11280_A(field5501_A));
			field5357_A.Add((type1168_u != null) ? (Type870_c.Method6859_A("{0}: {1}", text, type1168_u.Name), 1) : (Type870_c.Method6859_A("{0}: tidak ada programnya", text), 0));
		}
		if (field5354_a.Count > 0)
		{
			field5357_A.Add((Type870_c.Method6859_A("Program sampah ikut terpasang: {0}", field5354_a.Count), 0));
		}
		if (num2 > 0)
		{
			field5357_A.Add((Type870_c.Method6859_A("Program yang tidak diminta: {0}", num2), 2));
		}
		float num6 = ((field5373_A != null) ? 0f : Method5672_a(field5364_g, 0.1f));
		List<string> list = new List<string>();
		if (Reinstall && BootMisses + WrongKeys > 0)
		{
			list.Add(Type870_c.Method6859_A("boot gagal {0} kali", BootMisses + WrongKeys));
		}
		if (Reinstall && TermWrongs > 0)
		{
			list.Add(Type870_c.Method6859_A("perintah salah urutan {0} kali", TermWrongs));
		}
		if (num6 >= 0.01f)
		{
			list.Add(Type870_c.Method6855_b("pengerjaan terlalu lama"));
		}
		if (list.Count > 0)
		{
			field5357_A.Add((Type870_c.Method6859_A("Nilai dipotong: {0}", string.Join(", ", list)), 2));
		}
		Final = Mathf.Clamp(num3 - num6, 0.15f, 1f);
		field5373_A?.Method4667_a();
		Method4545_a(field5369_h);
		ResultsShown = 0;
		field5363_G = 0.7f;
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Method663_A("ui_confirm", -6f);
		State = Stage.Handover;
	}

	private void Method4586_B(float P_0)
	{
		field5363_G -= P_0;
		if (!(field5363_G > 0f))
		{
			if (ResultsShown < field5357_A.Count)
			{
				int item = field5357_A[ResultsShown++].Mark;
				base.Ctx.Method663_A((item == 1) ? "pen_scribble" : "ui_error", (item == 1) ? (-6) : (-10));
				field5363_G = ((ResultsShown < field5357_A.Count) ? 0.42f : 0.9f);
			}
			else if (Verdict)
			{
				State = Stage.Done;
				Method5656_A(Final);
			}
			else
			{
				Verdict = true;
				field5363_G = 1.3f;
				Method4545_a(field5370_I);
				base.Ctx.Method656_A((!(Final >= 0.92f)) ? ((Final >= 0.78f) ? Hit.Good : ((Final >= 0.55f) ? Hit.Ok : Hit.Miss)) : Hit.Perfect, null, (Final >= 0.92f) ? Type870_c.Method6855_b("PELANGGAN PUAS!") : ((Final >= 0.78f) ? Type870_c.Method6855_b("BAGUS!") : ((Final >= 0.55f) ? Type870_c.Method6855_b("LUMAYAN") : Type870_c.Method6855_b("PELANGGAN KECEWA"))));
			}
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (!(P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode }))
		{
			return;
		}
		if (keycode <= Key.KpEnter)
		{
			if (keycode != Key.Space && (ulong)(keycode - 4194309) > 1uL)
			{
				return;
			}
			if (State == Stage.Plug)
			{
				Method4547_C();
				return;
			}
			Stage state = State;
			if ((uint)(state - 3) <= 1u)
			{
				Method4560_d();
			}
			else if (State == Stage.Parts && !Warning)
			{
				Method4565_e();
			}
			else if (State == Stage.Store && Wizard != null)
			{
				Method4582_h();
			}
		}
		else if (keycode != Key.F2)
		{
			Key num = keycode - 4194340;
			if ((ulong)num <= 3uL)
			{
				switch (num)
				{
				case Key.None:
					Method4550_b("F9");
					break;
				case (Key)1L:
					Method4550_b("F10");
					break;
				case (Key)3L:
					Method4550_b("F12");
					break;
				case (Key)2L:
					break;
				}
			}
		}
		else
		{
			Method4550_b("F2");
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field5362_f -= num;
		switch (State)
		{
		case Stage.Plug:
			if (Plugged)
			{
				PlugK = Mathf.MoveToward(PlugK, 1f, num * 3f);
				if (PlugK >= 1f)
				{
					Method4548_c();
				}
			}
			break;
		case Stage.Post:
			Method4551_A(num);
			break;
		case Stage.Wait:
			field5358_d += num;
			if (!(field5358_d < field5359_E))
			{
				Action action = field5365_A;
				field5365_A = null;
				action?.Invoke();
			}
			break;
		case Stage.Store:
			Method4583_a(num);
			break;
		case Stage.Handover:
			Method4586_B(num);
			break;
		}
		field5373_A?.Method4665_A(num);
	}

	public override void Virtual_a()
	{
		field5373_A?.Method4668_B();
		if (field5371_A != null && GodotObject.IsInstanceValid(field5371_A))
		{
			field5371_A.QueueFree();
		}
		field5371_A = null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(39)
		{
			new MethodInfo(Type608_B.field5392_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5393_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5394_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "word", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5395_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5396_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5397_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5398_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5399_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5400_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5401_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5402_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5403_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5404_G, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5405_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5406_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5407_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5408_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5409_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5410_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "yes", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5411_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5412_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5413_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5414_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5415_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "j", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5416_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5417_m, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5418_N, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "n", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5419_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5420_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5421_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5422_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5423_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5424_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5425_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5426_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type608_B.field5427_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5428_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type608_B.field5429_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type608_B.field5430_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type608_B.field5392_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method4521_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type608_B.field5393_a && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5394_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method4541_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type608_B.field5395_b && P_1.Count == 0)
		{
			Method4542_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5396_C && P_1.Count == 1)
		{
			Method4543_A(VariantUtils.ConvertTo<Stage>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5397_c && P_1.Count == 1)
		{
			Method4544_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5398_D && P_1.Count == 1)
		{
			Method4545_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5399_d && P_1.Count == 0)
		{
			Method4547_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5400_E && P_1.Count == 0)
		{
			Method4548_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5401_e && P_1.Count == 0)
		{
			Method4549_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5402_F && P_1.Count == 1)
		{
			Method4550_b(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5403_f && P_1.Count == 1)
		{
			Method4551_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5404_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method4553_A(VariantUtils.ConvertTo<SoftPlat>(in P_1[0])));
			return true;
		}
		if (method == Type608_B.field5405_g && P_1.Count == 1)
		{
			Method4559_a(VariantUtils.ConvertTo<SoftPlat>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5406_H && P_1.Count == 0)
		{
			Method4560_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5407_h && P_1.Count == 0)
		{
			Method4561_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5408_I && P_1.Count == 1)
		{
			Method4564_B(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5409_i && P_1.Count == 0)
		{
			Method4565_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5410_J && P_1.Count == 1)
		{
			Method4566_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5411_j && P_1.Count == 0)
		{
			Method4567_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5412_K && P_1.Count == 1)
		{
			Method4568_b(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5413_k && P_1.Count == 0)
		{
			Method4570_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5414_L && P_1.Count == 1)
		{
			Method4571_C(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5415_l && P_1.Count == 1)
		{
			Method4572_c(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5416_M && P_1.Count == 0)
		{
			Method4573_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5417_m && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method4574_C(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type608_B.field5418_N && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method4576_A(VariantUtils.ConvertTo<SoftNeed>(in P_1[0])));
			return true;
		}
		if (method == Type608_B.field5419_n && P_1.Count == 1)
		{
			Method4578_c(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5420_O && P_1.Count == 1)
		{
			Method4579_D(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5421_o && P_1.Count == 0)
		{
			Method4580_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5422_P && P_1.Count == 0)
		{
			Method4581_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5423_p && P_1.Count == 0)
		{
			Method4582_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5424_Q && P_1.Count == 1)
		{
			Method4583_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5425_q && P_1.Count == 1)
		{
			Method4584_D(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5426_R && P_1.Count == 0)
		{
			Method4585_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5427_r && P_1.Count == 1)
		{
			Method4586_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5428_S && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5429_s && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type608_B.field5430_T && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4592_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type608_B.field5394_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method4541_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type608_B.field5392_A)
		{
			return true;
		}
		if (method == Type608_B.field5393_a)
		{
			return true;
		}
		if (method == Type608_B.field5394_B)
		{
			return true;
		}
		if (method == Type608_B.field5395_b)
		{
			return true;
		}
		if (method == Type608_B.field5396_C)
		{
			return true;
		}
		if (method == Type608_B.field5397_c)
		{
			return true;
		}
		if (method == Type608_B.field5398_D)
		{
			return true;
		}
		if (method == Type608_B.field5399_d)
		{
			return true;
		}
		if (method == Type608_B.field5400_E)
		{
			return true;
		}
		if (method == Type608_B.field5401_e)
		{
			return true;
		}
		if (method == Type608_B.field5402_F)
		{
			return true;
		}
		if (method == Type608_B.field5403_f)
		{
			return true;
		}
		if (method == Type608_B.field5404_G)
		{
			return true;
		}
		if (method == Type608_B.field5405_g)
		{
			return true;
		}
		if (method == Type608_B.field5406_H)
		{
			return true;
		}
		if (method == Type608_B.field5407_h)
		{
			return true;
		}
		if (method == Type608_B.field5408_I)
		{
			return true;
		}
		if (method == Type608_B.field5409_i)
		{
			return true;
		}
		if (method == Type608_B.field5410_J)
		{
			return true;
		}
		if (method == Type608_B.field5411_j)
		{
			return true;
		}
		if (method == Type608_B.field5412_K)
		{
			return true;
		}
		if (method == Type608_B.field5413_k)
		{
			return true;
		}
		if (method == Type608_B.field5414_L)
		{
			return true;
		}
		if (method == Type608_B.field5415_l)
		{
			return true;
		}
		if (method == Type608_B.field5416_M)
		{
			return true;
		}
		if (method == Type608_B.field5417_m)
		{
			return true;
		}
		if (method == Type608_B.field5418_N)
		{
			return true;
		}
		if (method == Type608_B.field5419_n)
		{
			return true;
		}
		if (method == Type608_B.field5420_O)
		{
			return true;
		}
		if (method == Type608_B.field5421_o)
		{
			return true;
		}
		if (method == Type608_B.field5422_P)
		{
			return true;
		}
		if (method == Type608_B.field5423_p)
		{
			return true;
		}
		if (method == Type608_B.field5424_Q)
		{
			return true;
		}
		if (method == Type608_B.field5425_q)
		{
			return true;
		}
		if (method == Type608_B.field5426_R)
		{
			return true;
		}
		if (method == Type608_B.field5427_r)
		{
			return true;
		}
		if (method == Type608_B.field5428_S)
		{
			return true;
		}
		if (method == Type608_B.field5429_s)
		{
			return true;
		}
		if (method == Type608_B.field5430_T)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type609_b.field5431_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type609_b.field5433_B)
		{
			Fast = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type609_b.field5434_b)
		{
			Plugged = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type609_b.field5435_C)
		{
			PlugK = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5436_c)
		{
			PostT = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5437_D)
		{
			BootWindow = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5441_F)
		{
			BootMisses = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5442_f)
		{
			WrongKeys = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5443_G)
		{
			Waiting = VariantUtils.ConvertTo<WaitKind>(in value);
			return true;
		}
		if (name == Type609_b.field5444_g)
		{
			WaitTitle = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type609_b.field5446_h)
		{
			OsSel = VariantUtils.ConvertTo<SoftPlat>(in value);
			return true;
		}
		if (name == Type609_b.field5447_I)
		{
			Plat = VariantUtils.ConvertTo<SoftPlat>(in value);
			return true;
		}
		if (name == Type609_b.field5448_i)
		{
			PartSel = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5449_J)
		{
			Warning = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type609_b.field5450_j)
		{
			DataLost = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type609_b.field5451_K)
		{
			TermDone = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5452_k)
		{
			TermWrongs = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5453_L)
		{
			DevSel = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5454_l)
		{
			DriverWrongs = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5455_M)
		{
			FreeGb = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5457_N)
		{
			Wizard = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type609_b.field5458_n)
		{
			WizardCustom = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type609_b.field5460_o)
		{
			ResultsShown = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5461_P)
		{
			Final = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5462_p)
		{
			Verdict = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type609_b.field5463_Q)
		{
			AppsScore = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5464_q)
		{
			OsScore = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5477_X)
		{
			field5358_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5478_x)
		{
			field5359_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5479_Y)
		{
			field5360_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5480_y)
		{
			field5361_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5481_Z)
		{
			field5362_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5482_z)
		{
			field5363_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5483_aA)
		{
			field5364_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type609_b.field5484_aa)
		{
			field5366_G = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5485_aB)
		{
			field5367_g = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5486_ab)
		{
			field5368_H = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5487_aC)
		{
			field5369_h = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5488_ac)
		{
			field5370_I = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type609_b.field5489_aD)
		{
			field5371_A = VariantUtils.ConvertTo<SoftScreen>(in value);
			return true;
		}
		if (name == Type609_b.field5490_ad)
		{
			field5372_A = VariantUtils.ConvertTo<Type616_X>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type609_b.field5431_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		bool from;
		if (name == Type609_b.field5432_a)
		{
			from = Reinstall;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5433_B)
		{
			from = Fast;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5434_b)
		{
			from = Plugged;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type609_b.field5435_C)
		{
			from2 = PlugK;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5436_c)
		{
			from2 = PostT;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5437_D)
		{
			from2 = BootWindow;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5438_d)
		{
			from = KeyOpen;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5439_E)
		{
			from2 = KeyLeft;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5440_e)
		{
			from = KeyHeld;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		int from3;
		if (name == Type609_b.field5441_F)
		{
			from3 = BootMisses;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5442_f)
		{
			from3 = WrongKeys;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5443_G)
		{
			value = VariantUtils.CreateFrom<WaitKind>(Waiting);
			return true;
		}
		string from4;
		if (name == Type609_b.field5444_g)
		{
			from4 = WaitTitle;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type609_b.field5445_H)
		{
			from2 = WaitK;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		SoftPlat from5;
		if (name == Type609_b.field5446_h)
		{
			from5 = OsSel;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type609_b.field5447_I)
		{
			from5 = Plat;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type609_b.field5448_i)
		{
			from3 = PartSel;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5449_J)
		{
			from = Warning;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5450_j)
		{
			from = DataLost;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5451_K)
		{
			from3 = TermDone;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5452_k)
		{
			from3 = TermWrongs;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5453_L)
		{
			from3 = DevSel;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5454_l)
		{
			from3 = DriverWrongs;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5455_M)
		{
			from3 = FreeGb;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5456_m)
		{
			from3 = UsedGb;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5457_N)
		{
			from4 = Wizard;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type609_b.field5458_n)
		{
			from = WizardCustom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5459_O)
		{
			from2 = WizardK;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5460_o)
		{
			from3 = ResultsShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5461_P)
		{
			from2 = Final;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5462_p)
		{
			from = Verdict;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5463_Q)
		{
			from2 = AppsScore;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5464_q)
		{
			from2 = OsScore;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type609_b.field5465_R)
		{
			value = VariantUtils.CreateFrom<SoftScreen>(Screen);
			return true;
		}
		if (name == Type609_b.field5466_r)
		{
			value = VariantUtils.CreateFrom<Type616_X>(Card);
			return true;
		}
		if (name == Type609_b.field5467_S)
		{
			from4 = StartTool;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type609_b.field5468_s)
		{
			from5 = BestPlat;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type609_b.field5469_T)
		{
			from3 = LicenseStock;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5470_t)
		{
			value = VariantUtils.CreateFrom<long>(LicensePrice);
			return true;
		}
		if (name == Type609_b.field5471_U)
		{
			from = LicensePaid;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5472_u)
		{
			from = NeedsLicense;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5473_V)
		{
			from3 = SystemPart;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5474_v)
		{
			from3 = DataPart;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5475_W)
		{
			from3 = TermDueSlot;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type609_b.field5476_w)
		{
			from = AllMet;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type609_b.field5477_X)
		{
			value = VariantUtils.CreateFrom(in field5358_d);
			return true;
		}
		if (name == Type609_b.field5478_x)
		{
			value = VariantUtils.CreateFrom(in field5359_E);
			return true;
		}
		if (name == Type609_b.field5479_Y)
		{
			value = VariantUtils.CreateFrom(in field5360_e);
			return true;
		}
		if (name == Type609_b.field5480_y)
		{
			value = VariantUtils.CreateFrom(in field5361_F);
			return true;
		}
		if (name == Type609_b.field5481_Z)
		{
			value = VariantUtils.CreateFrom(in field5362_f);
			return true;
		}
		if (name == Type609_b.field5482_z)
		{
			value = VariantUtils.CreateFrom(in field5363_G);
			return true;
		}
		if (name == Type609_b.field5483_aA)
		{
			value = VariantUtils.CreateFrom(in field5364_g);
			return true;
		}
		if (name == Type609_b.field5484_aa)
		{
			value = VariantUtils.CreateFrom(in field5366_G);
			return true;
		}
		if (name == Type609_b.field5485_aB)
		{
			value = VariantUtils.CreateFrom(in field5367_g);
			return true;
		}
		if (name == Type609_b.field5486_ab)
		{
			value = VariantUtils.CreateFrom(in field5368_H);
			return true;
		}
		if (name == Type609_b.field5487_aC)
		{
			value = VariantUtils.CreateFrom(in field5369_h);
			return true;
		}
		if (name == Type609_b.field5488_ac)
		{
			value = VariantUtils.CreateFrom(in field5370_I);
			return true;
		}
		if (name == Type609_b.field5489_aD)
		{
			value = VariantUtils.CreateFrom(in field5371_A);
			return true;
		}
		if (name == Type609_b.field5490_ad)
		{
			value = VariantUtils.CreateFrom(in field5372_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type609_b.field5431_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5432_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5433_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5434_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5435_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5436_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5437_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5438_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5439_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5440_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5441_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5442_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5443_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type609_b.field5444_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5445_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5446_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5447_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5448_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5449_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5450_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5451_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5452_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5453_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5454_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5455_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5456_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type609_b.field5457_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5458_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5459_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5460_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5461_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5462_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5463_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5464_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type609_b.field5465_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type609_b.field5466_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5477_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5478_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5479_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5480_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5481_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5482_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type609_b.field5483_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5484_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5485_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5486_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5487_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5488_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type609_b.field5489_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type609_b.field5490_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type609_b.field5467_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5468_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5469_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5470_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5471_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5472_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5473_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5474_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type609_b.field5475_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type609_b.field5476_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type609_b.field5431_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type609_b.field5433_B, Variant.From<bool>(Fast));
		P_0.AddProperty(Type609_b.field5434_b, Variant.From<bool>(Plugged));
		P_0.AddProperty(Type609_b.field5435_C, Variant.From<float>(PlugK));
		P_0.AddProperty(Type609_b.field5436_c, Variant.From<float>(PostT));
		P_0.AddProperty(Type609_b.field5437_D, Variant.From<float>(BootWindow));
		P_0.AddProperty(Type609_b.field5441_F, Variant.From<int>(BootMisses));
		P_0.AddProperty(Type609_b.field5442_f, Variant.From<int>(WrongKeys));
		P_0.AddProperty(Type609_b.field5443_G, Variant.From<WaitKind>(Waiting));
		P_0.AddProperty(Type609_b.field5444_g, Variant.From<string>(WaitTitle));
		P_0.AddProperty(Type609_b.field5446_h, Variant.From<SoftPlat>(OsSel));
		P_0.AddProperty(Type609_b.field5447_I, Variant.From<SoftPlat>(Plat));
		P_0.AddProperty(Type609_b.field5448_i, Variant.From<int>(PartSel));
		P_0.AddProperty(Type609_b.field5449_J, Variant.From<bool>(Warning));
		P_0.AddProperty(Type609_b.field5450_j, Variant.From<bool>(DataLost));
		P_0.AddProperty(Type609_b.field5451_K, Variant.From<int>(TermDone));
		P_0.AddProperty(Type609_b.field5452_k, Variant.From<int>(TermWrongs));
		P_0.AddProperty(Type609_b.field5453_L, Variant.From<int>(DevSel));
		P_0.AddProperty(Type609_b.field5454_l, Variant.From<int>(DriverWrongs));
		P_0.AddProperty(Type609_b.field5455_M, Variant.From<int>(FreeGb));
		P_0.AddProperty(Type609_b.field5457_N, Variant.From<string>(Wizard));
		P_0.AddProperty(Type609_b.field5458_n, Variant.From<bool>(WizardCustom));
		P_0.AddProperty(Type609_b.field5460_o, Variant.From<int>(ResultsShown));
		P_0.AddProperty(Type609_b.field5461_P, Variant.From<float>(Final));
		P_0.AddProperty(Type609_b.field5462_p, Variant.From<bool>(Verdict));
		P_0.AddProperty(Type609_b.field5463_Q, Variant.From<float>(AppsScore));
		P_0.AddProperty(Type609_b.field5464_q, Variant.From<float>(OsScore));
		P_0.AddProperty(Type609_b.field5477_X, Variant.From(in field5358_d));
		P_0.AddProperty(Type609_b.field5478_x, Variant.From(in field5359_E));
		P_0.AddProperty(Type609_b.field5479_Y, Variant.From(in field5360_e));
		P_0.AddProperty(Type609_b.field5480_y, Variant.From(in field5361_F));
		P_0.AddProperty(Type609_b.field5481_Z, Variant.From(in field5362_f));
		P_0.AddProperty(Type609_b.field5482_z, Variant.From(in field5363_G));
		P_0.AddProperty(Type609_b.field5483_aA, Variant.From(in field5364_g));
		P_0.AddProperty(Type609_b.field5484_aa, Variant.From(in field5366_G));
		P_0.AddProperty(Type609_b.field5485_aB, Variant.From(in field5367_g));
		P_0.AddProperty(Type609_b.field5486_ab, Variant.From(in field5368_H));
		P_0.AddProperty(Type609_b.field5487_aC, Variant.From(in field5369_h));
		P_0.AddProperty(Type609_b.field5488_ac, Variant.From(in field5370_I));
		P_0.AddProperty(Type609_b.field5489_aD, Variant.From(in field5371_A));
		P_0.AddProperty(Type609_b.field5490_ad, Variant.From(in field5372_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type609_b.field5431_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type609_b.field5433_B, out var value2))
		{
			Fast = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type609_b.field5434_b, out var value3))
		{
			Plugged = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type609_b.field5435_C, out var value4))
		{
			PlugK = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5436_c, out var value5))
		{
			PostT = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5437_D, out var value6))
		{
			BootWindow = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5441_F, out var value7))
		{
			BootMisses = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5442_f, out var value8))
		{
			WrongKeys = value8.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5443_G, out var value9))
		{
			Waiting = value9.As<WaitKind>();
		}
		if (P_0.TryGetProperty(Type609_b.field5444_g, out var value10))
		{
			WaitTitle = value10.As<string>();
		}
		if (P_0.TryGetProperty(Type609_b.field5446_h, out var value11))
		{
			OsSel = value11.As<SoftPlat>();
		}
		if (P_0.TryGetProperty(Type609_b.field5447_I, out var value12))
		{
			Plat = value12.As<SoftPlat>();
		}
		if (P_0.TryGetProperty(Type609_b.field5448_i, out var value13))
		{
			PartSel = value13.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5449_J, out var value14))
		{
			Warning = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type609_b.field5450_j, out var value15))
		{
			DataLost = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type609_b.field5451_K, out var value16))
		{
			TermDone = value16.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5452_k, out var value17))
		{
			TermWrongs = value17.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5453_L, out var value18))
		{
			DevSel = value18.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5454_l, out var value19))
		{
			DriverWrongs = value19.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5455_M, out var value20))
		{
			FreeGb = value20.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5457_N, out var value21))
		{
			Wizard = value21.As<string>();
		}
		if (P_0.TryGetProperty(Type609_b.field5458_n, out var value22))
		{
			WizardCustom = value22.As<bool>();
		}
		if (P_0.TryGetProperty(Type609_b.field5460_o, out var value23))
		{
			ResultsShown = value23.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5461_P, out var value24))
		{
			Final = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5462_p, out var value25))
		{
			Verdict = value25.As<bool>();
		}
		if (P_0.TryGetProperty(Type609_b.field5463_Q, out var value26))
		{
			AppsScore = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5464_q, out var value27))
		{
			OsScore = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5477_X, out var value28))
		{
			field5358_d = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5478_x, out var value29))
		{
			field5359_E = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5479_Y, out var value30))
		{
			field5360_e = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5480_y, out var value31))
		{
			field5361_F = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5481_Z, out var value32))
		{
			field5362_f = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5482_z, out var value33))
		{
			field5363_G = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5483_aA, out var value34))
		{
			field5364_g = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type609_b.field5484_aa, out var value35))
		{
			field5366_G = value35.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5485_aB, out var value36))
		{
			field5367_g = value36.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5486_ab, out var value37))
		{
			field5368_H = value37.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5487_aC, out var value38))
		{
			field5369_h = value38.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5488_ac, out var value39))
		{
			field5370_I = value39.As<int>();
		}
		if (P_0.TryGetProperty(Type609_b.field5489_aD, out var value40))
		{
			field5371_A = value40.As<SoftScreen>();
		}
		if (P_0.TryGetProperty(Type609_b.field5490_ad, out var value41))
		{
			field5372_A = value41.As<Type616_X>();
		}
	}

	[CompilerGenerated]
	private bool Method4600_B(SoftPlat P_0)
	{
		if ((P_0 & SoftPlat.Jendela) == 0)
		{
			return Type1173_X.Method11287_A(P_0, Job.Profile, Job.Ram);
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method4601_d(string P_0)
	{
		return !field5354_a.Contains(P_0);
	}
}
