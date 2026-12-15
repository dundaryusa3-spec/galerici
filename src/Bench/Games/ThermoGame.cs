using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

[Type730_o(StepKind.Thermo)]
[ScriptPath("res://src/Bench/Games/ThermoGame.cs")]
public class ThermoGame : MiniGame
{
	public enum Stage
	{
		Pull,
		Fit,
		Machine,
		Set,
		Cook,
		Read,
		Next,
		Back,
		Done
	}

	private enum Grab
	{
		None,
		Setter,
		Lever
	}

	public sealed class Type689_B
	{
		[CompilerGenerated]
		private readonly bool field6393_A;

		[CompilerGenerated]
		private readonly float field6394_A;

		[CompilerGenerated]
		private readonly float field6395_a;

		[CompilerGenerated]
		private readonly float field6396_B;

		[CompilerGenerated]
		private readonly float field6397_b;

		[CompilerGenerated]
		private float field6398_C;

		[CompilerGenerated]
		private float field6399_c = -1f;

		[CompilerGenerated]
		private float field6400_D = float.NaN;

		[CompilerGenerated]
		private int field6401_A;

		[CompilerGenerated]
		private int field6402_a;

		[CompilerGenerated]
		private readonly List<Vector2> field6403_A = new List<Vector2>();

		public bool Warm
		{
			[CompilerGenerated]
			get
			{
				return field6393_A;
			}
			[CompilerGenerated]
			init
			{
				field6393_A = value;
			}
		}

		public float Target
		{
			[CompilerGenerated]
			get
			{
				return field6394_A;
			}
			[CompilerGenerated]
			init
			{
				field6394_A = value;
			}
		}

		public float Answer
		{
			[CompilerGenerated]
			get
			{
				return field6395_a;
			}
			[CompilerGenerated]
			init
			{
				field6395_a = value;
			}
		}

		public float Slope
		{
			[CompilerGenerated]
			get
			{
				return field6396_B;
			}
			[CompilerGenerated]
			init
			{
				field6396_B = value;
			}
		}

		public float Curve
		{
			[CompilerGenerated]
			get
			{
				return field6397_b;
			}
			[CompilerGenerated]
			init
			{
				field6397_b = value;
			}
		}

		public float Setting
		{
			[CompilerGenerated]
			get
			{
				return field6398_C;
			}
			[CompilerGenerated]
			internal set
			{
				field6398_C = value;
			}
		}

		public float TestedAt
		{
			[CompilerGenerated]
			get
			{
				return field6399_c;
			}
			[CompilerGenerated]
			internal set
			{
				field6399_c = value;
			}
		}

		public float LastTemp
		{
			[CompilerGenerated]
			get
			{
				return field6400_D;
			}
			[CompilerGenerated]
			internal set
			{
				field6400_D = value;
			}
		}

		public int Tests
		{
			[CompilerGenerated]
			get
			{
				return field6401_A;
			}
			[CompilerGenerated]
			internal set
			{
				field6401_A = value;
			}
		}

		public int Burns
		{
			[CompilerGenerated]
			get
			{
				return field6402_a;
			}
			[CompilerGenerated]
			internal set
			{
				field6402_a = value;
			}
		}

		public List<Vector2> History
		{
			[CompilerGenerated]
			get
			{
				return field6403_A;
			}
		}

		public bool Tested
		{
			get
			{
				if (Tests > 0)
				{
					return Mathf.Abs(TestedAt - Setting) < 0.001f;
				}
				return false;
			}
		}

		public float Method5286_A(float P_0)
		{
			float num = P_0 - Answer;
			return Mathf.Clamp(Target + Slope * num + Curve * num * Mathf.Abs(num), Warm ? 40f : 60f, Warm ? 98f : 180f);
		}
	}

	public class Type690_b : Type733_A
	{
		public static readonly StringName field6404_A = "RulerWorld";

		public static readonly StringName field6405_a = "Num";

		public static readonly StringName field6406_B = "Deg";

		public static readonly StringName field6407_b = "Snap";

		public static readonly StringName field6408_C = "Begin";

		public static readonly StringName field6409_c = "TryPull";

		public static readonly StringName field6410_D = "FitNew";

		public static readonly StringName field6411_d = "AskForThermometer";

		public static readonly StringName field6412_E = "BringMachine";

		public static readonly StringName field6413_e = "Rule";

		public static readonly StringName field6414_F = "BuildPlaceholder";

		public static readonly StringName field6415_f = "StartDial";

		public static readonly StringName field6416_G = "ShowSetTip";

		public static readonly StringName field6417_g = "ShowStatus";

		public static readonly StringName field6418_H = "DistToSegment";

		public static readonly StringName field6419_h = "UpdateSet";

		public static readonly StringName field6420_I = "ReleaseSetter";

		public static readonly StringName field6421_i = "Nudge";

		public static readonly StringName field6422_J = "StartCook";

		public static readonly StringName field6423_j = "UpdateCook";

		public static readonly StringName field6424_K = "Click";

		public static readonly StringName field6425_k = "Burn";

		public static readonly StringName field6426_L = "BlowFuse";

		public static readonly StringName field6427_l = "EndTest";

		public static readonly StringName field6428_M = "Accept";

		public static readonly StringName field6429_m = "BeginBack";

		public static readonly StringName field6430_N = "UpdateBack";

		public static readonly StringName field6431_n = "Pose";

		public static readonly StringName field6432_O = "Complain";

		public static readonly StringName field6433_o = "OnInput";

		public static readonly StringName field6434_P = "Tick";

		public static readonly StringName field6435_p = "End";
	}

	public class Type691_C : Type734_a
	{
		public static readonly StringName field6436_A = "State";

		public static readonly StringName field6437_a = "DialIndex";

		public static readonly StringName field6438_B = "Temp";

		public static readonly StringName field6439_b = "Tolerance";

		public static readonly StringName field6440_C = "Par";

		public static readonly StringName field6441_c = "Ghost";

		public static readonly StringName field6442_D = "Words";

		public static readonly StringName field6443_d = "Logs";

		public static readonly StringName field6444_E = "Spring";

		public static readonly StringName field6445_e = "FusesBlown";

		public static readonly StringName field6446_F = "Moved";

		public static readonly StringName field6447_f = "Dragging";

		public static readonly StringName field6448_G = "Card";

		public static readonly StringName field6449_g = "WeakNode";

		public static readonly StringName field6450_H = "LeverWorld";

		public static readonly StringName field6451_h = "ShownSetting";

		public static readonly StringName field6452_I = "StartTool";

		public static readonly StringName field6453_i = "PullRadius";

		public static readonly StringName field6454_J = "_setters";

		public static readonly StringName field6455_j = "_min";

		public static readonly StringName field6456_K = "_max";

		public static readonly StringName field6457_k = "_shown";

		public static readonly StringName field6458_L = "_good";

		public static readonly StringName field6459_l = "_bad";

		public static readonly StringName field6460_M = "_jig";

		public static readonly StringName field6461_m = "_lever";

		public static readonly StringName field6462_N = "_water";

		public static readonly StringName field6463_n = "_lampCook";

		public static readonly StringName field6464_O = "_lampWarm";

		public static readonly StringName field6465_o = "_mark";

		public static readonly StringName field6466_P = "_leverRest";

		public static readonly StringName field6467_p = "_leverTip";

		public static readonly StringName field6468_Q = "_steamAt";

		public static readonly StringName field6469_q = "_steam";

		public static readonly StringName field6470_R = "_tol";

		public static readonly StringName field6471_r = "_spring";

		public static readonly StringName field6472_S = "_temp";

		public static readonly StringName field6473_s = "_clickAt";

		public static readonly StringName field6474_T = "_warmAt";

		public static readonly StringName field6475_t = "_waterLevel";

		public static readonly StringName field6476_U = "_press";

		public static readonly StringName field6477_u = "_warmT";

		public static readonly StringName field6478_V = "_timer";

		public static readonly StringName field6479_v = "_nag";

		public static readonly StringName field6480_W = "_parTime";

		public static readonly StringName field6481_w = "_final";

		public static readonly StringName field6482_X = "_grabSetting";

		public static readonly StringName field6483_x = "_level";

		public static readonly StringName field6484_Y = "_par";

		public static readonly StringName field6485_y = "_burnMode";

		public static readonly StringName field6486_Z = "_back";

		public static readonly StringName field6487_z = "_lamp";

		public static readonly StringName field6488_aA = "_ghost";

		public static readonly StringName field6489_aa = "_words";

		public static readonly StringName field6490_aB = "_asked";

		public static readonly StringName field6491_ab = "_onWheel";

		public static readonly StringName field6492_aC = "_clicked";

		public static readonly StringName field6493_ac = "_wasDown";

		public static readonly StringName field6494_aD = "_consumed";

		public static readonly StringName field6495_ad = "_grab";

		public static readonly StringName field6496_aE = "_grabAt";

		public static readonly StringName field6497_ae = "_card";

		public static readonly StringName field6498_aF = "_overlay";
	}

	public class Type692_c : Type735_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type693_D
	{
		public Node3D field6499_A;
	}

	public const float field6321_A = 10f;

	public const float field6322_a = 0.1f;

	public const float field6323_B = 150f;

	public const float field6324_b = 30f;

	public const float field6325_C = 0.012f;

	public static readonly Vector3 field6326_A = new Vector3(0.07f, 0f, 0.01f);

	[CompilerGenerated]
	private Stage field6327_A;

	[CompilerGenerated]
	private int field6328_A;

	[CompilerGenerated]
	private int field6329_a;

	[CompilerGenerated]
	private bool field6330_A;

	private readonly List<Type689_B> field6331_A = new List<Type689_B>();

	private readonly List<float> field6332_A = new List<float>();

	private readonly Node3D[] field6333_A = new Node3D[2];

	private readonly Vector3[] field6334_A = new Vector3[2];

	private readonly Vector3[] field6335_a = new Vector3[2];

	private readonly float[] field6336_A = new float[2];

	private Node3D field6337_A;

	private Node3D field6338_a;

	private Node3D field6339_B;

	private Node3D field6340_b;

	private Node3D field6341_C;

	private Node3D field6342_c;

	private Node3D field6343_D;

	private Node3D field6344_d;

	private Vector3 field6345_a;

	private Vector3 field6346_B;

	private Vector3 field6347_b;

	private CpuParticles3D field6348_A;

	private float field6349_c;

	private float field6350_D;

	private float field6351_d = 28f;

	private float field6352_E;

	private float field6353_e;

	private float field6354_F = 1f;

	private float field6355_f;

	private float field6356_G;

	private float field6357_g;

	private float field6358_H;

	private float field6359_h;

	private float field6360_I = 0.6f;

	private float field6361_i;

	private int field6362_B;

	private int field6363_b;

	private int field6364_C;

	private int field6365_c;

	private int field6366_D = -1;

	private bool field6367_a;

	private bool field6368_B;

	private bool field6369_b;

	private bool field6370_C;

	private bool field6371_c;

	private bool field6372_D;

	private bool field6373_d;

	private Grab field6374_A;

	private Vector2 field6375_A;

	private Type694_p field6376_A;

	private Type698_N field6377_A;

	private Type702_r field6378_A;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field6327_A;
		}
		[CompilerGenerated]
		private set
		{
			field6327_A = value;
		}
	}

	public IReadOnlyList<Type689_B> Dials => field6331_A;

	public int DialIndex
	{
		[CompilerGenerated]
		get
		{
			return field6328_A;
		}
		[CompilerGenerated]
		private set
		{
			field6328_A = value;
		}
	}

	public Type689_B Now => field6331_A[Mathf.Clamp(DialIndex, 0, field6331_A.Count - 1)];

	public float Temp => field6351_d;

	public float Tolerance
	{
		get
		{
			if (!Now.Warm)
			{
				return field6349_c;
			}
			return field6349_c * 1.25f;
		}
	}

	public int Par => field6363_b;

	public bool Ghost => field6367_a;

	public bool Words => field6368_B;

	public bool Logs => field6362_B >= 2;

	public float Spring => field6350_D;

	public int FusesBlown
	{
		[CompilerGenerated]
		get
		{
			return field6329_a;
		}
		[CompilerGenerated]
		private set
		{
			field6329_a = value;
		}
	}

	public bool Moved
	{
		[CompilerGenerated]
		get
		{
			return field6330_A;
		}
		[CompilerGenerated]
		private set
		{
			field6330_A = value;
		}
	}

	public bool Dragging => field6374_A == Grab.Setter;

	public Type694_p Card => field6376_A;

	public Type702_r Guide => field6378_A;

	public Node3D WeakNode => field6338_a;

	public Vector3 LeverWorld => field6346_B;

	public float ShownSetting => field6336_A[Mathf.Clamp(DialIndex, 0, 1)];

	public override string StartTool => "pinset";

	private float PullRadius => Mathf.Max(64f, 0.022f * base.Ctx.Method640_C(base.Ctx.Method643_A(field6338_a)));

	public string Method5213_A(Type689_B P_0)
	{
		if (!P_0.Warm)
		{
			return Type870_c.Method6855_b("Cetrek tuas");
		}
		return Type870_c.Method6855_b("Termostat warm");
	}

	public Vector3 Method5214_A(int P_0, float P_1)
	{
		P_0 = Mathf.Clamp(P_0, 0, 1);
		Vector3 localPoint = field6334_A[P_0].Lerp(field6335_a[P_0], Mathf.Clamp(P_1 / 10f, 0f, 1f));
		Node3D node3D = field6333_A[P_0]?.GetParentNode3D();
		if (node3D == null || !GodotObject.IsInstanceValid(node3D))
		{
			return ToGlobal(localPoint);
		}
		return node3D.ToGlobal(localPoint);
	}

	public static string Method5218_A(float P_0)
	{
		return P_0.ToString("0.0", Type870_c.English ? CultureInfo.InvariantCulture : CultureInfo.GetCultureInfo("id-ID"));
	}

	public static string Method5219_a(float P_0)
	{
		return Mathf.RoundToInt(P_0) + "°C";
	}

	private static float Method5220_B(float P_0)
	{
		return Mathf.Clamp(Mathf.Round(P_0 / 0.1f) * 0.1f, 0f, 10f);
	}

	public override void Virtual_A()
	{
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		field6362_B = Type841_x.Sim?.Method12176_aD("termometer") ?? 1;
		field6349_c = Mathf.Max(1f, Method5662_B(type1099_G.ThermoTolerance));
		field6367_a = type1099_G.ThermoGhost;
		field6368_B = type1099_G.ThermoWords;
		field6350_D = Mathf.Clamp(type1099_G.ThermoSpring, 0f, 0.4f);
		field6364_C = type1099_G.ThermoBurn;
		bool flag = type1099_G.ThermoDials > 1;
		field6363_b = (flag ? 4 : 3);
		float num = 0.5f * (float)base.Ctx.Rng.Next(7, 16);
		Type689_B type689_B = new Type689_B
		{
			Target = 103f,
			Answer = num,
			Slope = base.Ctx.Rng.Method10157_A(6.5f, 9f),
			Curve = (flag ? base.Ctx.Rng.Method10157_A(0.3f, 0.55f) : 0f)
		};
		type689_B.Setting = Method5220_B(Mathf.Max(0.5f, num - 0.5f * (float)base.Ctx.Rng.Next(4, 7)));
		field6331_A.Add(type689_B);
		if (flag)
		{
			float num2 = 0.5f * (float)base.Ctx.Rng.Next(5, 13);
			Type689_B type689_B2 = new Type689_B
			{
				Warm = true,
				Target = 70f,
				Answer = num2,
				Slope = base.Ctx.Rng.Method10157_A(4f, 5.5f)
			};
			type689_B2.Setting = Method5220_B(Mathf.Min(9.5f, num2 + 0.5f * (float)base.Ctx.Rng.Next(4, 7)));
			field6331_A.Add(type689_B2);
		}
		for (int i = 0; i < field6331_A.Count; i++)
		{
			field6336_A[i] = field6331_A[i].Setting;
		}
		field6359_h = 12f + field6331_A.Sum((Type689_B P_0) => (float)field6363_b * (P_0.Warm ? 9f : 7f) + 6f);
		Type1089_C device = base.Ctx.Device;
		bool? obj;
		if (device == null)
		{
			obj = null;
		}
		else
		{
			string[] tools = device.Tools;
			obj = ((tools != null) ? new bool?(((ReadOnlySpan<string>)tools).Contains("termometer")) : ((bool?)null));
		}
		bool? flag2 = obj;
		field6370_C = flag2 == true;
		field6337_A = base.Ctx.Fault.ThermoNode;
		field6338_a = base.Ctx.Fault.ThermoBadNode;
		base.Ctx.Hud.Method882_B(null);
		if (flag)
		{
			base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Ganti termostat magnet"), Type870_c.Method6855_b("Setel cetrek sampai pas"), Type870_c.Method6855_b("Setel suhu warm"));
		}
		else
		{
			base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Ganti termostat magnet"), Type870_c.Method6855_b("Setel cetrek sampai pas"));
		}
		if (Type702_r.Pending)
		{
			field6378_A = new Type702_r(this);
		}
		if (field6338_a == null || field6338_a == field6337_A || !field6338_a.Visible)
		{
			base.Ctx.Hud.Method884_A(0);
			State = Stage.Machine;
			field6357_g = 0.1f;
			return;
		}
		State = Stage.Pull;
		Vector3 vector = base.Ctx.Method643_A(field6338_a);
		base.Ctx.Method647_A(field6338_a, true, Type1419_p.field13947_G);
		field6344_d = base.Ctx.Method650_A(vector + Vector3.Up * 0.0008f, 0.022f, Type1419_p.field13947_G);
		base.Ctx.Method658_A(vector);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} termostat magnet yang {1} di tengah pelat untuk mencabutnya.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("lemah"), Type1419_p.field13947_G)));
	}

	private void Method5223_b()
	{
		Vector3 vector = base.Ctx.Method643_A(field6338_a);
		if (base.Ctx.Method639_b(vector) > PullRadius)
		{
			Method5247_A(Type870_c.Method6855_b("Klik termostat magnet di tengah pelat"), vector + Vector3.Up * 0.012f);
			return;
		}
		base.Ctx.Method647_A(field6338_a, false);
		if (field6344_d != null && GodotObject.IsInstanceValid(field6344_d))
		{
			field6344_d.QueueFree();
		}
		field6344_d = null;
		base.Ctx.Hands.Right.Method804_B();
		base.Ctx.Method663_A("part_pick", -3f);
		base.Ctx.Method671_a(field6338_a);
		base.Ctx.Method655_A(Type870_c.Method6855_b("MAGNET LEMAH"), Type1419_p.field13950_h, vector + Vector3.Up * 0.012f, 32);
		base.Ctx.Hud.Method919_C(null);
		State = Stage.Fit;
		field6357_g = 0.7f;
	}

	private void Method5224_C()
	{
		base.Ctx.Fault.Method1889_a(false);
		if (field6337_A != null && GodotObject.IsInstanceValid(field6337_A))
		{
			field6337_A.Position = base.Ctx.Fault.Method1876_a(field6337_A).Origin + Vector3.Up * 0.06f;
			base.Ctx.Method670_A(field6337_A, 0.32f);
			Vector3 vector = base.Ctx.Method643_A(field6337_A);
			base.Ctx.Method660_A(vector + Vector3.Up * 0.004f, new Color("#FFE9B0"), 0.04f);
			base.Ctx.Method655_A(Type870_c.Method6855_b("MAGNET BARU"), Type1419_p.field13945_F, vector + Vector3.Up * 0.014f, 32);
		}
		base.Ctx.Method663_A("part_snap", -2f);
		base.Ctx.Hud.Method884_A(0);
		State = Stage.Machine;
		field6357_g = 0.8f;
	}

	private void Method5225_c()
	{
		field6369_b = true;
		if (field6370_C)
		{
			base.Ctx.Method679_D("termometer");
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Ambil {0} di roda alat: rice cooker dibalik tegak untuk Tes Masak.", BenchHud.Method874_A(Type870_c.Method6855_b("Termometer"), Type1419_p.field13943_E)));
		}
	}

	private void Method5226_D()
	{
		base.Ctx.Method658_A(null);
		base.Ctx.Method680_A();
		field6339_B = base.Ctx.Method682_A("jig_ricetest", field6326_A);
		bool flag = false;
		if (field6339_B != null)
		{
			field6340_b = field6339_B.Method10163_a("Lever");
			field6341_C = field6339_B.Method10163_a("Water");
			field6342_c = field6339_B.Method10163_a("Lamp_Cook");
			field6343_D = field6339_B.Method10163_a("Lamp_Warm");
			flag = field6340_b != null && Method5227_A(0, "Setter", "SetMin", "SetMax");
			if (flag && !Method5227_A(1, "Setter2", "Set2Min", "Set2Max"))
			{
				field6333_A[1] = field6333_A[0];
				field6334_A[1] = field6334_A[0];
				field6335_a[1] = field6335_a[0];
			}
			if (flag)
			{
				field6345_a = field6340_b.Position;
				field6346_B = base.Ctx.Method683_A(field6339_B, "LeverTip");
				field6347_b = base.Ctx.Method683_A(field6339_B, "SteamAt");
			}
		}
		if (!flag)
		{
			Method5228_d();
		}
		if (field6331_A.Count < 2 && field6333_A[1] != null && field6333_A[1] != field6333_A[0])
		{
			field6333_A[1].Visible = true;
		}
		Type86_g right = base.Ctx.Hands.Right;
		right.Method772_A(HandPose.Point);
		right.field900_b = 0.04f;
		right.field901_C = 0.4f;
		right.Method800_a();
		field6348_A = base.Ctx.Fx.Method707_A(field6347_b, new Color(0.95f, 0.96f, 1f, 0.42f));
		if (field6348_A != null)
		{
			field6348_A.Emitting = false;
		}
		base.Ctx.Method664_A("rc_boil_loop", -60f);
		field6376_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type694_p(this));
		base.Ctx.Hud.Method928_a(false);
		field6377_A = new Type698_N(this);
		base.Ctx.Hud.World.AddChild(field6377_A, forceReadableName: false, InternalMode.Disabled);
		if (Type976_p.IsMobile)
		{
			base.Ctx.Scene.Method1412_A(base.Ctx.Method627_A(field6326_A + new Vector3(-0.045f, 0.02f, 0.03f)), 1.45f);
		}
		else
		{
			base.Ctx.Method658_A(base.Ctx.Method627_A(field6326_A + new Vector3(-0.04f, 0.02f, 0.02f)), 0.18f);
		}
		Method5229_A(0);
		State = Stage.Set;
		field6357_g = 0.5f;
	}

	private bool Method5227_A(int P_0, string P_1, string P_2, string P_3)
	{
		Node3D node3D = field6339_B.Method10163_a(P_1);
		Node3D node3D2 = field6339_B.Method10163_a(P_2);
		Node3D node3D3 = field6339_B.Method10163_a(P_3);
		Node3D node3D4 = node3D?.GetParentNode3D();
		if (node3D4 == null || node3D2 == null || node3D3 == null)
		{
			return false;
		}
		field6333_A[P_0] = node3D;
		field6334_A[P_0] = node3D4.ToLocal(node3D2.GlobalPosition);
		field6335_a[P_0] = node3D4.ToLocal(node3D3.GlobalPosition);
		return field6334_A[P_0].DistanceTo(field6335_a[P_0]) > 0.02f;
	}

	private void Method5228_d()
	{
		Type693_D type693_D = default(Type693_D);
		type693_D.field6499_A = new Node3D
		{
			Name = "RiceTestPlaceholder",
			Position = field6326_A
		};
		AddChild(type693_D.field6499_A, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = new CylinderMesh
			{
				TopRadius = 0.07f,
				BottomRadius = 0.07f,
				Height = 0.09f,
				RadialSegments = 24
			},
			Position = new Vector3(0f, 0.045f, -0.03f)
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#EDE6D6"),
			Roughness = 0.5f
		};
		type693_D.field6499_A.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D2 = new MeshInstance3D
		{
			Name = "Water",
			Mesh = new CylinderMesh
			{
				TopRadius = 0.058f,
				BottomRadius = 0.058f,
				Height = 0.004f,
				RadialSegments = 24
			},
			Position = new Vector3(0f, 0.091f, -0.03f)
		};
		meshInstance3D2.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#7FB6D8"),
			Roughness = 0.2f
		};
		type693_D.field6499_A.AddChild(meshInstance3D2, forceReadableName: false, InternalMode.Disabled);
		Method5263_A("Console", new Vector3(0.2f, 0.012f, 0.06f), new Vector3(0f, 0.006f, 0.075f), "#3E4650", ref type693_D);
		field6340_b = Method5263_A("Lever", new Vector3(0.024f, 0.008f, 0.02f), new Vector3(0f, 0.05f, 0.05f), "#C8302A", ref type693_D);
		field6341_C = meshInstance3D2;
		field6342_c = Method5263_A("Lamp_Cook", new Vector3(0.008f, 0.008f, 0.004f), new Vector3(-0.03f, 0.05f, 0.043f), "#5A1410", ref type693_D);
		field6343_D = Method5263_A("Lamp_Warm", new Vector3(0.008f, 0.008f, 0.004f), new Vector3(0.03f, 0.05f, 0.043f), "#5A3A10", ref type693_D);
		field6333_A[0] = Method5263_A("Setter", new Vector3(0.008f, 0.01f, 0.016f), new Vector3(-0.09f, 0.017f, 0.075f), "#E7B416", ref type693_D);
		field6334_A[0] = new Vector3(-0.09f, 0.017f, 0.075f);
		field6335_a[0] = new Vector3(0.03f, 0.017f, 0.075f);
		field6333_A[1] = Method5263_A("Setter2", new Vector3(0.006f, 0.008f, 0.012f), new Vector3(0.045f, 0.016f, 0.09f), "#E0762A", ref type693_D);
		field6334_A[1] = new Vector3(0.045f, 0.016f, 0.09f);
		field6335_a[1] = new Vector3(0.095f, 0.016f, 0.09f);
		field6345_a = field6340_b.Position;
		field6346_B = type693_D.field6499_A.ToGlobal(field6340_b.Position + new Vector3(0f, 0.006f, 0.008f));
		field6347_b = type693_D.field6499_A.ToGlobal(new Vector3(0f, 0.1f, -0.03f));
	}

	private void Method5229_A(int P_0)
	{
		DialIndex = P_0;
		field6374_A = Grab.None;
		field6355_f = 0f;
		field6354_F = 1f;
		field6371_c = false;
		if (field6331_A.Count > 1)
		{
			base.Ctx.Method655_A(Method5213_A(Now).ToUpperInvariant(), Type1419_p.field13956_k, field6347_b + new Vector3(-0.1f, 0.03f, 0f), 32);
		}
		field6376_A?.Method5304_a();
		Method5230_E();
		Method5231_e();
	}

	private void Method5230_E()
	{
		Type689_B now = Now;
		base.Ctx.Hud.Method919_C(now.Warm ? Type870_c.Method6859_A("{0} setelan {1}, lalu {2}. Nasi hangat yang pas: {3}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Seret[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("warm"), Type1419_p.field13950_h), BenchHud.Method874_A(Type870_c.Method6855_b("tekan tuas COOK"), Type1419_p.field13943_E), BenchHud.Method874_A(Method5219_a(now.Target), Type1419_p.field13945_F)) : Type870_c.Method6859_A("{0} setelan di penggaris, lalu {1}. Cetrek yang pas: {2}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Seret[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("tekan tuas COOK"), Type1419_p.field13943_E), BenchHud.Method874_A(Method5219_a(now.Target), Type1419_p.field13945_F)));
	}

	private void Method5231_e()
	{
		Type689_B now = Now;
		string text = BenchHud.Method874_A(Method5218_A(now.Setting), Type1419_p.field13943_E);
		base.Ctx.Hud.Method918_b((field6331_A.Count > 1) ? Type870_c.Method6859_A("{0} ({1}/{2})  ·  Setelan: {3}  ·  Tes: {4}", Method5213_A(now), DialIndex + 1, field6331_A.Count, text, now.Tests) : Type870_c.Method6859_A("Setelan: {0}  ·  Tes: {1}", text, now.Tests));
	}

	private static float Method5232_A(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		Vector2 vector = P_2 - P_1;
		float num = vector.LengthSquared();
		float num2 = ((num < 0.001f) ? 0f : Mathf.Clamp((P_0 - P_1).Dot(vector) / num, 0f, 1f));
		return P_0.DistanceTo(P_1 + vector * num2);
	}

	private void Method5233_b(float P_0)
	{
		Type689_B now = Now;
		if (field6357_g > 0f)
		{
			field6357_g -= P_0;
			field6372_D = base.Ctx.MouseDown;
			return;
		}
		Vector2 vector = base.Ctx.Method638_B(Method5214_A(DialIndex, 0f));
		Vector2 vector2 = base.Ctx.Method638_B(Method5214_A(DialIndex, 10f));
		Vector2 mouseScreen = base.Ctx.MouseScreen;
		if (base.Ctx.MouseDown)
		{
			if (field6374_A == Grab.None && !field6372_D)
			{
				float num = (Type976_p.IsMobile ? 92f : 66f);
				float num2 = mouseScreen.DistanceTo(base.Ctx.Method638_B(field6346_B));
				float num3 = Method5232_A(mouseScreen, vector, vector2);
				if (num2 <= num && num2 <= num3)
				{
					field6374_A = Grab.Lever;
					field6375_A = mouseScreen;
				}
				else if (num3 <= num)
				{
					field6374_A = Grab.Setter;
					field6375_A = mouseScreen;
					field6361_i = now.Setting;
				}
			}
			if (field6374_A == Grab.Setter)
			{
				Vector2 vector3 = vector2 - vector;
				float num4 = vector3.Length();
				if (num4 > 1f)
				{
					float setting = now.Setting;
					now.Setting = Mathf.Clamp(field6361_i + (mouseScreen - field6375_A).Dot(vector3 / num4) / num4 * 10f, 0f, 10f);
					if (Mathf.Abs(now.Setting - setting) > 0.0005f)
					{
						Moved = true;
						if ((int)(now.Setting / 0.5f) != (int)(setting / 0.5f))
						{
							base.Ctx.Method663_A("pry_click", -19f, 1.3f);
						}
						Method5231_e();
					}
				}
			}
			else if (field6374_A == Grab.Lever)
			{
				float num5 = Mathf.Max(34f, 0.026400002f * base.Ctx.Method640_C(field6346_B));
				field6355_f = Mathf.Clamp((mouseScreen.Y - field6375_A.Y) / num5, 0f, 1f);
				if (field6355_f >= 0.999f)
				{
					field6374_A = Grab.None;
					Method5236_f();
				}
			}
		}
		else
		{
			if (field6374_A == Grab.Setter)
			{
				Method5234_F();
			}
			else if (field6374_A == Grab.Lever && mouseScreen.DistanceTo(field6375_A) < 12f)
			{
				field6374_A = Grab.None;
				Method5236_f();
			}
			field6374_A = Grab.None;
			if (State == Stage.Set)
			{
				field6355_f = Mathf.MoveToward(field6355_f, 0f, P_0 * 6f);
			}
		}
		field6372_D = base.Ctx.MouseDown;
	}

	private void Method5234_F()
	{
		Type689_B now = Now;
		float num = now.Setting;
		if (field6350_D > 0f)
		{
			num -= field6350_D * (num - field6361_i);
		}
		now.Setting = Method5220_B(num);
		if (Mathf.Abs(now.Setting - field6361_i) > 0.001f)
		{
			base.Ctx.Method663_A("pry_click", -13f, 1.05f);
		}
		Method5231_e();
		field6376_A?.Method5304_a();
	}

	public void Method5235_a(int P_0)
	{
		if (State == Stage.Set && field6374_A == Grab.None && P_0 != 0)
		{
			Type689_B now = Now;
			float setting = now.Setting;
			now.Setting = Method5220_B(now.Setting + (float)Math.Sign(P_0) * 0.1f);
			if (!(Mathf.Abs(now.Setting - setting) < 0.001f))
			{
				Moved = true;
				base.Ctx.Method663_A("pry_click", -17f, 1.25f);
				Method5231_e();
				field6376_A?.Method5304_a();
			}
		}
	}

	public void Method5236_f()
	{
		if (State == Stage.Set && !(field6357_g > 0f))
		{
			Type689_B type689_B = field6331_A[0];
			State = Stage.Cook;
			field6374_A = Grab.None;
			field6355_f = 1f;
			field6351_d = 28f;
			field6354_F = 1f;
			field6371_c = false;
			field6356_G = 0f;
			field6352_E = type689_B.Method5286_A(type689_B.Setting);
			field6353_e = (Now.Warm ? Now.Method5286_A(Now.Setting) : 0f);
			base.Ctx.Method663_A("pry_click", -6f, 0.8f);
			base.Ctx.Hud.Method919_C(Now.Warm ? Type870_c.Method6855_b("Sesudah cetrek, tunggu suhunya turun dan diam: itu suhu warm.") : Type870_c.Method6855_b("Tunggu cetreknya, lalu baca suhu di termometer."));
			field6376_A?.Method5304_a();
		}
	}

	private void Method5237_C(float P_0)
	{
		float num = (Now.Warm ? 2.2f : 1f);
		if (!field6371_c)
		{
			if (field6351_d < 100f)
			{
				field6351_d = Mathf.Min(100f, field6351_d + 62f * num * P_0);
			}
			else if (field6354_F > 0.18f)
			{
				field6354_F = Mathf.Max(0.18f, field6354_F - 0.9f * num * P_0);
			}
			else
			{
				field6351_d += 30f * num * P_0;
			}
			if (field6352_E >= 150f && field6351_d >= 150f)
			{
				Method5239_g();
			}
			else if (field6351_d >= field6352_E)
			{
				Method5238_G();
			}
		}
		else
		{
			field6356_G += P_0;
			field6351_d = Mathf.Lerp(field6351_d, field6353_e, Type1078_Z.Method10151_A(2.6f, P_0));
			if (field6356_G >= 2.1f)
			{
				field6351_d = field6353_e;
				Method5241_A(field6353_e);
			}
		}
	}

	private void Method5238_G()
	{
		field6371_c = true;
		field6351_d = field6352_E;
		field6355_f = 0f;
		base.Ctx.Method663_A("rc_cetrek", -2f);
		base.Ctx.Method655_A(Type870_c.Method6855_b("CETREK!"), Type1419_p.field13943_E, field6346_B + Vector3.Up * 0.02f, 34);
		if (!Now.Warm)
		{
			Method5241_A(field6352_E);
		}
	}

	private void Method5239_g()
	{
		Now.Burns++;
		field6351_d = 150f;
		field6355_f = 0f;
		field6371_c = true;
		base.Ctx.Method656_A(Hit.Miss, field6347_b, Type870_c.Method6855_b("KEBABLASAN!"));
		base.Ctx.Method661_A(field6347_b, 12);
		base.Ctx.Method663_A("solder_burn", -6f);
		if (field6364_C >= 2)
		{
			Method5240_H();
		}
		Method5241_A(150f, true);
	}

	private void Method5240_H()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && Type841_x.State != null)
		{
			if (Type841_x.State.Method6802_A("part_fuse") < 1)
			{
				sim.Method12246_A("part_fuse", 1, true);
			}
			if (sim.Method12244_A("part_fuse", 1, base.Ctx.Ticket))
			{
				FusesBlown++;
				base.Ctx.Method655_A(Type870_c.Method6855_b("SEKRING TERMAL PUTUS"), Type1419_p.field13947_G, field6347_b + new Vector3(0f, 0.03f, 0.03f), 30);
			}
		}
	}

	private void Method5241_A(float P_0, bool P_1 = false)
	{
		Type689_B now = Now;
		now.LastTemp = P_0;
		now.TestedAt = now.Setting;
		now.Tests++;
		now.History.Add(new Vector2(now.Setting, P_0));
		float num = P_0 - now.Target;
		Vector3 value = field6347_b + new Vector3(0f, 0.035f, 0f);
		if (!P_1)
		{
			if (Mathf.Abs(num) <= Tolerance)
			{
				base.Ctx.Method656_A(Hit.Perfect, value, Type870_c.Method6859_A("PAS! {0}", Method5219_a(P_0)));
			}
			else
			{
				base.Ctx.Method655_A(field6368_B ? Method5242_A(now, num).ToUpperInvariant() : Method5219_a(P_0), Type1419_p.field13943_E, value, 32);
			}
		}
		State = Stage.Read;
		field6357_g = (P_1 ? 1.3f : 0.9f);
		base.Ctx.Hud.Method919_C((!P_1) ? null : ((field6364_C >= 2) ? Type870_c.Method6859_A("Air habis dan pelatnya terus panas: {0}. Geser setelan ke arah {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("sekring termal putus"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("lebih cepat"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("Air habis dan pelatnya terus panas. Geser setelan ke arah {0}.", BenchHud.Method874_A(Type870_c.Method6855_b("lebih cepat"), Type1419_p.field13943_E))));
		Method5231_e();
		field6376_A?.Method5304_a();
		field6376_A?.Method5303_A();
	}

	public string Method5242_A(Type689_B P_0, float P_1)
	{
		if (Mathf.Abs(P_1) <= (P_0.Warm ? (field6349_c * 1.25f) : field6349_c))
		{
			return Type870_c.Method6855_b("Pas!");
		}
		if (P_0.Warm)
		{
			if (!(P_1 < 0f))
			{
				return Type870_c.Method6855_b("Terlalu panas: nasi mengering");
			}
			return Type870_c.Method6855_b("Kurang hangat: nasi cepat basi");
		}
		if (!(P_1 < 0f))
		{
			return Type870_c.Method6855_b("Terlalu lama: nasi berkerak");
		}
		return Type870_c.Method6855_b("Terlalu cepat: nasi masih mentah");
	}

	public void Method5243_h()
	{
		if (State != Stage.Set)
		{
			return;
		}
		Type689_B now = Now;
		Vector3 vector = field6347_b + new Vector3(0f, 0.035f, 0f);
		if (!now.Tested)
		{
			Method5247_A((now.Tests == 0) ? Type870_c.Method6855_b("Tes dulu: tekan tuas COOK") : Type870_c.Method6855_b("Setelan berubah: tes dulu"), vector);
			return;
		}
		float num = Mathf.Abs(now.LastTemp - now.Target);
		float tolerance = Tolerance;
		bool flag = num <= tolerance;
		float num2 = (flag ? 1f : Mathf.Clamp(Type1078_Z.Method10150_A(num, tolerance, 30f, 0.88f, 0.35f), 0.35f, 0.88f));
		num2 -= 0.06f * (float)Mathf.Clamp(now.Tests - field6363_b, 0, 4);
		num2 -= ((field6364_C >= 2) ? 0.15f : ((field6364_C == 1) ? 0.1f : 0f)) * (float)Mathf.Min(2, now.Burns);
		field6332_A.Add(Mathf.Max(0.15f, num2));
		base.Ctx.Method656_A((!flag) ? ((num <= tolerance + 6f) ? Hit.Good : Hit.Ok) : Hit.Perfect, vector, flag ? Type870_c.Method6855_b("PAS!") : ((now.LastTemp < now.Target) ? Type870_c.Method6859_A("KURANG {0}°", Mathf.RoundToInt(num)) : Type870_c.Method6859_A("LEBIH {0}°", Mathf.RoundToInt(num))));
		base.Ctx.Method663_A("tab_release", -8f);
		base.Ctx.Hud.Method884_A(DialIndex + 1);
		if (DialIndex + 1 < field6331_A.Count)
		{
			State = Stage.Next;
			field6357_g = 0.9f;
		}
		else
		{
			Method5244_I();
		}
	}

	private void Method5244_I()
	{
		State = Stage.Back;
		field6365_c = 0;
		field6357_g = 0.6f;
		if (!field6373_d)
		{
			field6373_d = true;
			Method5658_b();
		}
		float num = ((field6332_A.Count == 0) ? 0.6f : field6332_A.Average());
		field6360_I = Mathf.Max(0.15f, num - ((field6378_A != null) ? 0f : Method5672_a(field6359_h, 0.15f)));
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(null);
		field6378_A?.Method5369_a();
		if (field6377_A != null && GodotObject.IsInstanceValid(field6377_A))
		{
			field6377_A.QueueFree();
		}
		field6377_A = null;
		if (field6376_A != null && GodotObject.IsInstanceValid(field6376_A))
		{
			base.Ctx.Hud.Method897_A(field6376_A);
		}
		field6376_A = null;
		if (field6348_A != null && GodotObject.IsInstanceValid(field6348_A))
		{
			field6348_A.Emitting = false;
		}
		base.Ctx.Method665_a("rc_boil_loop", -60f);
		base.Ctx.Hud.Method928_a(true);
		base.Ctx.Hands.Right.field901_C = 1f;
		base.Ctx.Hands.Right.Method800_a();
	}

	private void Method5245_c(float P_0)
	{
		field6357_g -= P_0;
		if (field6357_g > 0f)
		{
			return;
		}
		if (field6365_c++ == 0)
		{
			base.Ctx.Method658_A(null);
			if (Type976_p.IsMobile)
			{
				base.Ctx.Scene.Method1412_A(null);
			}
			if (field6339_B != null && GodotObject.IsInstanceValid(field6339_B))
			{
				base.Ctx.Method684_c(field6339_B);
			}
			field6339_B = (field6340_b = (field6341_C = (field6342_c = (field6343_D = null))));
			field6333_A[0] = (field6333_A[1] = null);
			base.Ctx.Method680_A(false);
			field6357_g = 0.8f;
		}
		else
		{
			State = Stage.Done;
			Method5656_A(field6360_I);
		}
	}

	private void Method5246_D(float P_0)
	{
		for (int i = 0; i < 2; i++)
		{
			if (i < field6331_A.Count)
			{
				bool flag = field6374_A == Grab.Setter && i == DialIndex;
				field6336_A[i] = (flag ? field6331_A[i].Setting : Mathf.Lerp(field6336_A[i], field6331_A[i].Setting, Type1078_Z.Method10151_A(16f, P_0)));
				Node3D node3D = field6333_A[i];
				if (node3D != null && GodotObject.IsInstanceValid(node3D) && (i == 0 || field6333_A[1] != field6333_A[0]))
				{
					node3D.Position = field6334_A[i].Lerp(field6335_a[i], Mathf.Clamp(field6336_A[i] / 10f, 0f, 1f));
				}
			}
		}
		if (field6340_b != null && GodotObject.IsInstanceValid(field6340_b))
		{
			field6340_b.Position = field6340_b.Position.Lerp(field6345_a + Vector3.Down * (0.012f * field6355_f), Type1078_Z.Method10151_A((field6355_f > 0.5f) ? 30f : 44f, P_0));
		}
		if (field6341_C != null && GodotObject.IsInstanceValid(field6341_C))
		{
			Stage state = State;
			bool flag2 = (uint)(state - 4) <= 1u;
			float b = (flag2 ? field6354_F : 1f);
			field6341_C.Scale = new Vector3(1f, Mathf.Lerp(field6341_C.Scale.Y, Mathf.Max(0.05f, b), Type1078_Z.Method10151_A(8f, P_0)), 1f);
		}
		bool flag3 = State == Stage.Cook && !field6371_c;
		int num = (flag3 ? 1 : 0);
		if (num != field6366_D)
		{
			field6366_D = num;
			if (field6342_c != null && GodotObject.IsInstanceValid(field6342_c))
			{
				if (flag3)
				{
					base.Ctx.Method652_A(field6342_c, new Color("#FF4A32"));
				}
				else
				{
					base.Ctx.Method654_b(field6342_c);
				}
			}
			if (field6343_D != null && GodotObject.IsInstanceValid(field6343_D))
			{
				if (!flag3)
				{
					base.Ctx.Method652_A(field6343_D, new Color("#FFB238"));
				}
				else
				{
					base.Ctx.Method654_b(field6343_D);
				}
			}
		}
		bool flag4 = State == Stage.Cook && field6351_d >= 82f;
		if (field6348_A != null && GodotObject.IsInstanceValid(field6348_A))
		{
			field6348_A.Emitting = flag4 || State == Stage.Read;
		}
		base.Ctx.Method665_a("rc_boil_loop", (State == Stage.Cook && !field6371_c) ? Mathf.Lerp(-16f, 8f, Mathf.Clamp((field6351_d - 55f) / 45f, 0f, 1f)) : (-60f));
		Type86_g right = base.Ctx.Hands.Right;
		if (field6374_A == Grab.Setter)
		{
			Node3D node3D2 = field6333_A[DialIndex];
			if (node3D2 != null && GodotObject.IsInstanceValid(node3D2))
			{
				right.Method799_A(node3D2.GlobalPosition + Vector3.Up * 0.006f);
				goto IL_040e;
			}
		}
		if (field6374_A == Grab.Lever || (State == Stage.Cook && !field6371_c))
		{
			right.Method799_A(field6346_B + Vector3.Down * (0.012f * field6355_f));
		}
		else if (!right.FollowMouse)
		{
			right.Method800_a();
		}
		goto IL_040e;
		IL_040e:
		field6376_A?.Method5304_a();
	}

	private void Method5247_A(string P_0, Vector3 P_1)
	{
		if (!(field6358_H > 0f))
		{
			field6358_H = 0.7f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, P_1, 30);
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false } inputEventKey)
		{
			if (State != Stage.Set)
			{
				return;
			}
			Key keycode = inputEventKey.Keycode;
			if ((keycode == Key.A || keycode == Key.Left) ? true : false)
			{
				Method5235_a(-1);
				return;
			}
			keycode = inputEventKey.Keycode;
			if ((keycode == Key.D || keycode == Key.Right) ? true : false)
			{
				Method5235_a(1);
			}
			else
			{
				if (inputEventKey.Echo)
				{
					return;
				}
				if (inputEventKey.Keycode == Key.Space)
				{
					Method5236_f();
					return;
				}
				keycode = inputEventKey.Keycode;
				if (((ulong)(keycode - 4194309) <= 1uL) ? true : false)
				{
					Method5243_h();
				}
			}
		}
		else if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && State == Stage.Pull)
		{
			Method5223_b();
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field6358_H -= num;
		switch (State)
		{
		case Stage.Fit:
			field6357_g -= num;
			if (field6357_g <= 0f)
			{
				Method5224_C();
			}
			break;
		case Stage.Machine:
			if (!field6369_b)
			{
				field6357_g -= num;
				if (field6357_g <= 0f)
				{
					Method5225_c();
				}
			}
			else if (!field6370_C || base.Ctx.CurrentTool == "termometer")
			{
				Method5226_D();
			}
			break;
		case Stage.Set:
			Method5233_b(num);
			break;
		case Stage.Cook:
			Method5237_C(num);
			break;
		case Stage.Read:
			field6357_g -= num;
			if (field6357_g <= 0f)
			{
				State = Stage.Set;
				field6354_F = 1f;
				if (Now.Burns == 0 || Now.LastTemp < 150f)
				{
					Method5230_E();
				}
				field6372_D = base.Ctx.MouseDown;
			}
			break;
		case Stage.Next:
			field6357_g -= num;
			if (field6357_g <= 0f)
			{
				Method5229_A(DialIndex + 1);
				State = Stage.Set;
			}
			break;
		case Stage.Back:
			Method5245_c(num);
			break;
		}
		Stage state = State;
		if ((uint)(state - 3) <= 3u)
		{
			Method5246_D(num);
		}
		field6378_A?.Method5367_A(num);
	}

	public override void Virtual_a()
	{
		field6378_A?.Method5370_B();
		if (field6377_A != null && GodotObject.IsInstanceValid(field6377_A))
		{
			field6377_A.QueueFree();
		}
		field6377_A = null;
		if (!base.Finished)
		{
			base.Ctx.Fault?.Method1889_a(true);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(32)
		{
			new MethodInfo(Type690_b.field6404_A, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "dial", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "setting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6405_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6406_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6407_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6408_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6409_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6410_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6411_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6412_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6413_e, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "dial", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "setter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6414_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6415_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6416_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6417_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6418_H, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6419_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6420_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6421_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6422_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6423_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6424_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6425_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6426_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6427_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "reading", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "burnt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6428_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6429_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type690_b.field6430_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6431_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6432_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6433_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type690_b.field6434_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type690_b.field6435_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type690_b.field6404_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method5214_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type690_b.field6405_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method5218_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type690_b.field6406_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method5219_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type690_b.field6407_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5220_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type690_b.field6408_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6409_c && P_1.Count == 0)
		{
			Method5223_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6410_D && P_1.Count == 0)
		{
			Method5224_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6411_d && P_1.Count == 0)
		{
			Method5225_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6412_E && P_1.Count == 0)
		{
			Method5226_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6413_e && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method5227_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3])));
			return true;
		}
		if (method == Type690_b.field6414_F && P_1.Count == 0)
		{
			Method5228_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6415_f && P_1.Count == 1)
		{
			Method5229_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6416_G && P_1.Count == 0)
		{
			Method5230_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6417_g && P_1.Count == 0)
		{
			Method5231_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6418_H && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5232_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type690_b.field6419_h && P_1.Count == 1)
		{
			Method5233_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6420_I && P_1.Count == 0)
		{
			Method5234_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6421_i && P_1.Count == 1)
		{
			Method5235_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6422_J && P_1.Count == 0)
		{
			Method5236_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6423_j && P_1.Count == 1)
		{
			Method5237_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6424_K && P_1.Count == 0)
		{
			Method5238_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6425_k && P_1.Count == 0)
		{
			Method5239_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6426_L && P_1.Count == 0)
		{
			Method5240_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6427_l && P_1.Count == 2)
		{
			Method5241_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6428_M && P_1.Count == 0)
		{
			Method5243_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6429_m && P_1.Count == 0)
		{
			Method5244_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6430_N && P_1.Count == 1)
		{
			Method5245_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6431_n && P_1.Count == 1)
		{
			Method5246_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6432_O && P_1.Count == 2)
		{
			Method5247_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6433_o && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6434_P && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type690_b.field6435_p && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method5253_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type690_b.field6405_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method5218_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type690_b.field6406_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method5219_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type690_b.field6407_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5220_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type690_b.field6418_H && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5232_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type690_b.field6404_A)
		{
			return true;
		}
		if (method == Type690_b.field6405_a)
		{
			return true;
		}
		if (method == Type690_b.field6406_B)
		{
			return true;
		}
		if (method == Type690_b.field6407_b)
		{
			return true;
		}
		if (method == Type690_b.field6408_C)
		{
			return true;
		}
		if (method == Type690_b.field6409_c)
		{
			return true;
		}
		if (method == Type690_b.field6410_D)
		{
			return true;
		}
		if (method == Type690_b.field6411_d)
		{
			return true;
		}
		if (method == Type690_b.field6412_E)
		{
			return true;
		}
		if (method == Type690_b.field6413_e)
		{
			return true;
		}
		if (method == Type690_b.field6414_F)
		{
			return true;
		}
		if (method == Type690_b.field6415_f)
		{
			return true;
		}
		if (method == Type690_b.field6416_G)
		{
			return true;
		}
		if (method == Type690_b.field6417_g)
		{
			return true;
		}
		if (method == Type690_b.field6418_H)
		{
			return true;
		}
		if (method == Type690_b.field6419_h)
		{
			return true;
		}
		if (method == Type690_b.field6420_I)
		{
			return true;
		}
		if (method == Type690_b.field6421_i)
		{
			return true;
		}
		if (method == Type690_b.field6422_J)
		{
			return true;
		}
		if (method == Type690_b.field6423_j)
		{
			return true;
		}
		if (method == Type690_b.field6424_K)
		{
			return true;
		}
		if (method == Type690_b.field6425_k)
		{
			return true;
		}
		if (method == Type690_b.field6426_L)
		{
			return true;
		}
		if (method == Type690_b.field6427_l)
		{
			return true;
		}
		if (method == Type690_b.field6428_M)
		{
			return true;
		}
		if (method == Type690_b.field6429_m)
		{
			return true;
		}
		if (method == Type690_b.field6430_N)
		{
			return true;
		}
		if (method == Type690_b.field6431_n)
		{
			return true;
		}
		if (method == Type690_b.field6432_O)
		{
			return true;
		}
		if (method == Type690_b.field6433_o)
		{
			return true;
		}
		if (method == Type690_b.field6434_P)
		{
			return true;
		}
		if (method == Type690_b.field6435_p)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type691_C.field6436_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type691_C.field6437_a)
		{
			DialIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6445_e)
		{
			FusesBlown = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6446_F)
		{
			Moved = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6458_L)
		{
			field6337_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6459_l)
		{
			field6338_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6460_M)
		{
			field6339_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6461_m)
		{
			field6340_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6462_N)
		{
			field6341_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6463_n)
		{
			field6342_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6464_O)
		{
			field6343_D = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6465_o)
		{
			field6344_d = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type691_C.field6466_P)
		{
			field6345_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type691_C.field6467_p)
		{
			field6346_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type691_C.field6468_Q)
		{
			field6347_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type691_C.field6469_q)
		{
			field6348_A = VariantUtils.ConvertTo<CpuParticles3D>(in value);
			return true;
		}
		if (name == Type691_C.field6470_R)
		{
			field6349_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6471_r)
		{
			field6350_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6472_S)
		{
			field6351_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6473_s)
		{
			field6352_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6474_T)
		{
			field6353_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6475_t)
		{
			field6354_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6476_U)
		{
			field6355_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6477_u)
		{
			field6356_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6478_V)
		{
			field6357_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6479_v)
		{
			field6358_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6480_W)
		{
			field6359_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6481_w)
		{
			field6360_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6482_X)
		{
			field6361_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type691_C.field6483_x)
		{
			field6362_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6484_Y)
		{
			field6363_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6485_y)
		{
			field6364_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6486_Z)
		{
			field6365_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6487_z)
		{
			field6366_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type691_C.field6488_aA)
		{
			field6367_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6489_aa)
		{
			field6368_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6490_aB)
		{
			field6369_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6491_ab)
		{
			field6370_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6492_aC)
		{
			field6371_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6493_ac)
		{
			field6372_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6494_aD)
		{
			field6373_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type691_C.field6495_ad)
		{
			field6374_A = VariantUtils.ConvertTo<Grab>(in value);
			return true;
		}
		if (name == Type691_C.field6496_aE)
		{
			field6375_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type691_C.field6497_ae)
		{
			field6376_A = VariantUtils.ConvertTo<Type694_p>(in value);
			return true;
		}
		if (name == Type691_C.field6498_aF)
		{
			field6377_A = VariantUtils.ConvertTo<Type698_N>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type691_C.field6436_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type691_C.field6437_a)
		{
			from = DialIndex;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type691_C.field6438_B)
		{
			from2 = Temp;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type691_C.field6439_b)
		{
			from2 = Tolerance;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type691_C.field6440_C)
		{
			from = Par;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from3;
		if (name == Type691_C.field6441_c)
		{
			from3 = Ghost;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type691_C.field6442_D)
		{
			from3 = Words;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type691_C.field6443_d)
		{
			from3 = Logs;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type691_C.field6444_E)
		{
			from2 = Spring;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type691_C.field6445_e)
		{
			from = FusesBlown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type691_C.field6446_F)
		{
			from3 = Moved;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type691_C.field6447_f)
		{
			from3 = Dragging;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type691_C.field6448_G)
		{
			value = VariantUtils.CreateFrom<Type694_p>(Card);
			return true;
		}
		if (name == Type691_C.field6449_g)
		{
			value = VariantUtils.CreateFrom<Node3D>(WeakNode);
			return true;
		}
		if (name == Type691_C.field6450_H)
		{
			value = VariantUtils.CreateFrom<Vector3>(LeverWorld);
			return true;
		}
		if (name == Type691_C.field6451_h)
		{
			from2 = ShownSetting;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type691_C.field6452_I)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type691_C.field6453_i)
		{
			from2 = PullRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type691_C.field6454_J)
		{
			GodotObject[] array = field6333_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type691_C.field6455_j)
		{
			value = VariantUtils.CreateFrom(in field6334_A);
			return true;
		}
		if (name == Type691_C.field6456_K)
		{
			value = VariantUtils.CreateFrom(in field6335_a);
			return true;
		}
		if (name == Type691_C.field6457_k)
		{
			value = VariantUtils.CreateFrom(in field6336_A);
			return true;
		}
		if (name == Type691_C.field6458_L)
		{
			value = VariantUtils.CreateFrom(in field6337_A);
			return true;
		}
		if (name == Type691_C.field6459_l)
		{
			value = VariantUtils.CreateFrom(in field6338_a);
			return true;
		}
		if (name == Type691_C.field6460_M)
		{
			value = VariantUtils.CreateFrom(in field6339_B);
			return true;
		}
		if (name == Type691_C.field6461_m)
		{
			value = VariantUtils.CreateFrom(in field6340_b);
			return true;
		}
		if (name == Type691_C.field6462_N)
		{
			value = VariantUtils.CreateFrom(in field6341_C);
			return true;
		}
		if (name == Type691_C.field6463_n)
		{
			value = VariantUtils.CreateFrom(in field6342_c);
			return true;
		}
		if (name == Type691_C.field6464_O)
		{
			value = VariantUtils.CreateFrom(in field6343_D);
			return true;
		}
		if (name == Type691_C.field6465_o)
		{
			value = VariantUtils.CreateFrom(in field6344_d);
			return true;
		}
		if (name == Type691_C.field6466_P)
		{
			value = VariantUtils.CreateFrom(in field6345_a);
			return true;
		}
		if (name == Type691_C.field6467_p)
		{
			value = VariantUtils.CreateFrom(in field6346_B);
			return true;
		}
		if (name == Type691_C.field6468_Q)
		{
			value = VariantUtils.CreateFrom(in field6347_b);
			return true;
		}
		if (name == Type691_C.field6469_q)
		{
			value = VariantUtils.CreateFrom(in field6348_A);
			return true;
		}
		if (name == Type691_C.field6470_R)
		{
			value = VariantUtils.CreateFrom(in field6349_c);
			return true;
		}
		if (name == Type691_C.field6471_r)
		{
			value = VariantUtils.CreateFrom(in field6350_D);
			return true;
		}
		if (name == Type691_C.field6472_S)
		{
			value = VariantUtils.CreateFrom(in field6351_d);
			return true;
		}
		if (name == Type691_C.field6473_s)
		{
			value = VariantUtils.CreateFrom(in field6352_E);
			return true;
		}
		if (name == Type691_C.field6474_T)
		{
			value = VariantUtils.CreateFrom(in field6353_e);
			return true;
		}
		if (name == Type691_C.field6475_t)
		{
			value = VariantUtils.CreateFrom(in field6354_F);
			return true;
		}
		if (name == Type691_C.field6476_U)
		{
			value = VariantUtils.CreateFrom(in field6355_f);
			return true;
		}
		if (name == Type691_C.field6477_u)
		{
			value = VariantUtils.CreateFrom(in field6356_G);
			return true;
		}
		if (name == Type691_C.field6478_V)
		{
			value = VariantUtils.CreateFrom(in field6357_g);
			return true;
		}
		if (name == Type691_C.field6479_v)
		{
			value = VariantUtils.CreateFrom(in field6358_H);
			return true;
		}
		if (name == Type691_C.field6480_W)
		{
			value = VariantUtils.CreateFrom(in field6359_h);
			return true;
		}
		if (name == Type691_C.field6481_w)
		{
			value = VariantUtils.CreateFrom(in field6360_I);
			return true;
		}
		if (name == Type691_C.field6482_X)
		{
			value = VariantUtils.CreateFrom(in field6361_i);
			return true;
		}
		if (name == Type691_C.field6483_x)
		{
			value = VariantUtils.CreateFrom(in field6362_B);
			return true;
		}
		if (name == Type691_C.field6484_Y)
		{
			value = VariantUtils.CreateFrom(in field6363_b);
			return true;
		}
		if (name == Type691_C.field6485_y)
		{
			value = VariantUtils.CreateFrom(in field6364_C);
			return true;
		}
		if (name == Type691_C.field6486_Z)
		{
			value = VariantUtils.CreateFrom(in field6365_c);
			return true;
		}
		if (name == Type691_C.field6487_z)
		{
			value = VariantUtils.CreateFrom(in field6366_D);
			return true;
		}
		if (name == Type691_C.field6488_aA)
		{
			value = VariantUtils.CreateFrom(in field6367_a);
			return true;
		}
		if (name == Type691_C.field6489_aa)
		{
			value = VariantUtils.CreateFrom(in field6368_B);
			return true;
		}
		if (name == Type691_C.field6490_aB)
		{
			value = VariantUtils.CreateFrom(in field6369_b);
			return true;
		}
		if (name == Type691_C.field6491_ab)
		{
			value = VariantUtils.CreateFrom(in field6370_C);
			return true;
		}
		if (name == Type691_C.field6492_aC)
		{
			value = VariantUtils.CreateFrom(in field6371_c);
			return true;
		}
		if (name == Type691_C.field6493_ac)
		{
			value = VariantUtils.CreateFrom(in field6372_D);
			return true;
		}
		if (name == Type691_C.field6494_aD)
		{
			value = VariantUtils.CreateFrom(in field6373_d);
			return true;
		}
		if (name == Type691_C.field6495_ad)
		{
			value = VariantUtils.CreateFrom(in field6374_A);
			return true;
		}
		if (name == Type691_C.field6496_aE)
		{
			value = VariantUtils.CreateFrom(in field6375_A);
			return true;
		}
		if (name == Type691_C.field6497_ae)
		{
			value = VariantUtils.CreateFrom(in field6376_A);
			return true;
		}
		if (name == Type691_C.field6498_aF)
		{
			value = VariantUtils.CreateFrom(in field6377_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type691_C.field6436_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6437_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6438_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6439_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6440_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6441_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6442_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6443_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6444_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6445_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6446_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6447_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6448_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6449_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type691_C.field6450_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6451_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type691_C.field6454_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector3Array, Type691_C.field6455_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector3Array, Type691_C.field6456_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type691_C.field6457_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6458_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6459_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6460_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6461_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6462_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6463_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6464_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6465_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type691_C.field6466_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type691_C.field6467_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type691_C.field6468_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6469_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6470_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6471_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6472_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6473_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6474_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6475_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6476_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6477_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6478_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6479_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6480_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6481_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6482_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6483_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6484_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6485_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6486_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6487_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6488_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6489_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6490_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6491_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6492_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6493_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type691_C.field6494_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type691_C.field6495_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type691_C.field6496_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6497_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type691_C.field6498_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type691_C.field6452_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type691_C.field6453_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type691_C.field6436_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type691_C.field6437_a, Variant.From<int>(DialIndex));
		P_0.AddProperty(Type691_C.field6445_e, Variant.From<int>(FusesBlown));
		P_0.AddProperty(Type691_C.field6446_F, Variant.From<bool>(Moved));
		P_0.AddProperty(Type691_C.field6458_L, Variant.From(in field6337_A));
		P_0.AddProperty(Type691_C.field6459_l, Variant.From(in field6338_a));
		P_0.AddProperty(Type691_C.field6460_M, Variant.From(in field6339_B));
		P_0.AddProperty(Type691_C.field6461_m, Variant.From(in field6340_b));
		P_0.AddProperty(Type691_C.field6462_N, Variant.From(in field6341_C));
		P_0.AddProperty(Type691_C.field6463_n, Variant.From(in field6342_c));
		P_0.AddProperty(Type691_C.field6464_O, Variant.From(in field6343_D));
		P_0.AddProperty(Type691_C.field6465_o, Variant.From(in field6344_d));
		P_0.AddProperty(Type691_C.field6466_P, Variant.From(in field6345_a));
		P_0.AddProperty(Type691_C.field6467_p, Variant.From(in field6346_B));
		P_0.AddProperty(Type691_C.field6468_Q, Variant.From(in field6347_b));
		P_0.AddProperty(Type691_C.field6469_q, Variant.From(in field6348_A));
		P_0.AddProperty(Type691_C.field6470_R, Variant.From(in field6349_c));
		P_0.AddProperty(Type691_C.field6471_r, Variant.From(in field6350_D));
		P_0.AddProperty(Type691_C.field6472_S, Variant.From(in field6351_d));
		P_0.AddProperty(Type691_C.field6473_s, Variant.From(in field6352_E));
		P_0.AddProperty(Type691_C.field6474_T, Variant.From(in field6353_e));
		P_0.AddProperty(Type691_C.field6475_t, Variant.From(in field6354_F));
		P_0.AddProperty(Type691_C.field6476_U, Variant.From(in field6355_f));
		P_0.AddProperty(Type691_C.field6477_u, Variant.From(in field6356_G));
		P_0.AddProperty(Type691_C.field6478_V, Variant.From(in field6357_g));
		P_0.AddProperty(Type691_C.field6479_v, Variant.From(in field6358_H));
		P_0.AddProperty(Type691_C.field6480_W, Variant.From(in field6359_h));
		P_0.AddProperty(Type691_C.field6481_w, Variant.From(in field6360_I));
		P_0.AddProperty(Type691_C.field6482_X, Variant.From(in field6361_i));
		P_0.AddProperty(Type691_C.field6483_x, Variant.From(in field6362_B));
		P_0.AddProperty(Type691_C.field6484_Y, Variant.From(in field6363_b));
		P_0.AddProperty(Type691_C.field6485_y, Variant.From(in field6364_C));
		P_0.AddProperty(Type691_C.field6486_Z, Variant.From(in field6365_c));
		P_0.AddProperty(Type691_C.field6487_z, Variant.From(in field6366_D));
		P_0.AddProperty(Type691_C.field6488_aA, Variant.From(in field6367_a));
		P_0.AddProperty(Type691_C.field6489_aa, Variant.From(in field6368_B));
		P_0.AddProperty(Type691_C.field6490_aB, Variant.From(in field6369_b));
		P_0.AddProperty(Type691_C.field6491_ab, Variant.From(in field6370_C));
		P_0.AddProperty(Type691_C.field6492_aC, Variant.From(in field6371_c));
		P_0.AddProperty(Type691_C.field6493_ac, Variant.From(in field6372_D));
		P_0.AddProperty(Type691_C.field6494_aD, Variant.From(in field6373_d));
		P_0.AddProperty(Type691_C.field6495_ad, Variant.From(in field6374_A));
		P_0.AddProperty(Type691_C.field6496_aE, Variant.From(in field6375_A));
		P_0.AddProperty(Type691_C.field6497_ae, Variant.From(in field6376_A));
		P_0.AddProperty(Type691_C.field6498_aF, Variant.From(in field6377_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type691_C.field6436_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type691_C.field6437_a, out var value2))
		{
			DialIndex = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6445_e, out var value3))
		{
			FusesBlown = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6446_F, out var value4))
		{
			Moved = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6458_L, out var value5))
		{
			field6337_A = value5.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6459_l, out var value6))
		{
			field6338_a = value6.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6460_M, out var value7))
		{
			field6339_B = value7.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6461_m, out var value8))
		{
			field6340_b = value8.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6462_N, out var value9))
		{
			field6341_C = value9.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6463_n, out var value10))
		{
			field6342_c = value10.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6464_O, out var value11))
		{
			field6343_D = value11.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6465_o, out var value12))
		{
			field6344_d = value12.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6466_P, out var value13))
		{
			field6345_a = value13.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type691_C.field6467_p, out var value14))
		{
			field6346_B = value14.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type691_C.field6468_Q, out var value15))
		{
			field6347_b = value15.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type691_C.field6469_q, out var value16))
		{
			field6348_A = value16.As<CpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type691_C.field6470_R, out var value17))
		{
			field6349_c = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6471_r, out var value18))
		{
			field6350_D = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6472_S, out var value19))
		{
			field6351_d = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6473_s, out var value20))
		{
			field6352_E = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6474_T, out var value21))
		{
			field6353_e = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6475_t, out var value22))
		{
			field6354_F = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6476_U, out var value23))
		{
			field6355_f = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6477_u, out var value24))
		{
			field6356_G = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6478_V, out var value25))
		{
			field6357_g = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6479_v, out var value26))
		{
			field6358_H = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6480_W, out var value27))
		{
			field6359_h = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6481_w, out var value28))
		{
			field6360_I = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6482_X, out var value29))
		{
			field6361_i = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type691_C.field6483_x, out var value30))
		{
			field6362_B = value30.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6484_Y, out var value31))
		{
			field6363_b = value31.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6485_y, out var value32))
		{
			field6364_C = value32.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6486_Z, out var value33))
		{
			field6365_c = value33.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6487_z, out var value34))
		{
			field6366_D = value34.As<int>();
		}
		if (P_0.TryGetProperty(Type691_C.field6488_aA, out var value35))
		{
			field6367_a = value35.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6489_aa, out var value36))
		{
			field6368_B = value36.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6490_aB, out var value37))
		{
			field6369_b = value37.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6491_ab, out var value38))
		{
			field6370_C = value38.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6492_aC, out var value39))
		{
			field6371_c = value39.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6493_ac, out var value40))
		{
			field6372_D = value40.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6494_aD, out var value41))
		{
			field6373_d = value41.As<bool>();
		}
		if (P_0.TryGetProperty(Type691_C.field6495_ad, out var value42))
		{
			field6374_A = value42.As<Grab>();
		}
		if (P_0.TryGetProperty(Type691_C.field6496_aE, out var value43))
		{
			field6375_A = value43.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type691_C.field6497_ae, out var value44))
		{
			field6376_A = value44.As<Type694_p>();
		}
		if (P_0.TryGetProperty(Type691_C.field6498_aF, out var value45))
		{
			field6377_A = value45.As<Type698_N>();
		}
	}

	[CompilerGenerated]
	private float Method5262_a(Type689_B P_0)
	{
		return (float)field6363_b * (P_0.Warm ? 9f : 7f) + 6f;
	}

	[CompilerGenerated]
	private static MeshInstance3D Method5263_A(string P_0, Vector3 P_1, Vector3 P_2, string P_3, ref Type693_D P_4)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Name = P_0,
			Mesh = new BoxMesh
			{
				Size = P_1
			},
			Position = P_2
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color(P_3),
			Roughness = 0.6f
		};
		P_4.field6499_A.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		return meshInstance3D;
	}
}
