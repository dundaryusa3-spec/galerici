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

namespace Recovered_g;

[Type730_o(StepKind.Wind)]
[ScriptPath("res://src/Bench/Games/WindGame.cs")]
public class WindGame : MiniGame
{
	public enum Stage
	{
		Pull,
		Machine,
		Wind,
		Swap,
		Fit,
		Done
	}

	public class Type715_a : Type733_A
	{
		public static readonly StringName field6887_A = "Begin";

		public static readonly StringName field6888_a = "TryPull";

		public static readonly StringName field6889_B = "AskForWinder";

		public static readonly StringName field6890_b = "BringMachine";

		public static readonly StringName field6891_C = "BuildPlaceholder";

		public static readonly StringName field6892_c = "StartCoil";

		public static readonly StringName field6893_D = "ShowWindTip";

		public static readonly StringName field6894_d = "ShowStatus";

		public static readonly StringName field6895_E = "UpdateWind";

		public static readonly StringName field6896_e = "Pose";

		public static readonly StringName field6897_F = "Snap";

		public static readonly StringName field6898_f = "Cut";

		public static readonly StringName field6899_G = "BeginFit";

		public static readonly StringName field6900_g = "UpdateFit";

		public static readonly StringName field6901_H = "Complain";

		public static readonly StringName field6902_h = "OnInput";

		public static readonly StringName field6903_I = "Tick";

		public static readonly StringName field6904_i = "End";
	}

	public class Type716_B : Type734_a
	{
		public static readonly StringName field6905_A = "State";

		public static readonly StringName field6906_a = "CoilIndex";

		public static readonly StringName field6907_B = "Target";

		public static readonly StringName field6908_b = "Turns";

		public static readonly StringName field6909_C = "Count";

		public static readonly StringName field6910_c = "Tolerance";

		public static readonly StringName field6911_D = "SafeSpeed";

		public static readonly StringName field6912_d = "Speed";

		public static readonly StringName field6913_E = "Snaps";

		public static readonly StringName field6914_e = "CanSnap";

		public static readonly StringName field6915_F = "Locked";

		public static readonly StringName field6916_f = "Cranking";

		public static readonly StringName field6917_G = "Turned";

		public static readonly StringName field6918_g = "Card";

		public static readonly StringName field6919_H = "BurntCoil";

		public static readonly StringName field6920_h = "HubWorld";

		public static readonly StringName field6921_I = "HandleWorld";

		public static readonly StringName field6922_i = "HandleRadius";

		public static readonly StringName field6923_J = "CoilName";

		public static readonly StringName field6924_j = "StartTool";

		public static readonly StringName field6925_K = "PullRadius";

		public static readonly StringName field6926_k = "_good";

		public static readonly StringName field6927_L = "_bad";

		public static readonly StringName field6928_l = "_jig";

		public static readonly StringName field6929_M = "_crank";

		public static readonly StringName field6930_m = "_bobbin";

		public static readonly StringName field6931_N = "_wind";

		public static readonly StringName field6932_n = "_mark";

		public static readonly StringName field6933_O = "_hub";

		public static readonly StringName field6934_o = "_handleR";

		public static readonly StringName field6935_P = "_handleDy";

		public static readonly StringName field6936_p = "_angle";

		public static readonly StringName field6937_Q = "_lastA";

		public static readonly StringName field6938_q = "_turns";

		public static readonly StringName field6939_R = "_speed";

		public static readonly StringName field6940_r = "_strain";

		public static readonly StringName field6941_S = "_lock";

		public static readonly StringName field6942_s = "_tol";

		public static readonly StringName field6943_T = "_brake";

		public static readonly StringName field6944_t = "_vHi";

		public static readonly StringName field6945_U = "_wobble";

		public static readonly StringName field6946_u = "_phase";

		public static readonly StringName field6947_V = "_clock";

		public static readonly StringName field6948_v = "_timer";

		public static readonly StringName field6949_W = "_nag";

		public static readonly StringName field6950_w = "_warn";

		public static readonly StringName field6951_X = "_idle";

		public static readonly StringName field6952_x = "_par";

		public static readonly StringName field6953_Y = "_final";

		public static readonly StringName field6954_y = "_grab";

		public static readonly StringName field6955_Z = "_snap";

		public static readonly StringName field6956_z = "_asked";

		public static readonly StringName field6957_aA = "_onWheel";

		public static readonly StringName field6958_aa = "_consumed";

		public static readonly StringName field6959_aB = "_snapsCoil";

		public static readonly StringName field6960_ab = "_fit";

		public static readonly StringName field6961_aC = "_gauge";

		public static readonly StringName field6962_ac = "_card";

		public static readonly StringName field6963_aD = "_overlay";
	}

	public class Type717_b : Type735_B
	{
	}

	public const int field6828_A = 10;

	public const float field6829_A = 30f;

	public const float field6830_a = 30f;

	public const float field6831_B = 3.4f;

	public const float field6832_b = 22f;

	public static readonly Vector3 field6833_A = new Vector3(0.088f, 0f, 0.012f);

	[CompilerGenerated]
	private Stage field6834_A;

	[CompilerGenerated]
	private int field6835_a;

	[CompilerGenerated]
	private float field6836_C;

	[CompilerGenerated]
	private int field6837_B;

	[CompilerGenerated]
	private bool field6838_A;

	private readonly List<int> field6839_A = new List<int>();

	private readonly List<float> field6840_A = new List<float>();

	private Node3D field6841_A;

	private Node3D field6842_a;

	private Node3D field6843_B;

	private Node3D field6844_b;

	private Node3D field6845_C;

	private Node3D field6846_c;

	private Node3D field6847_D;

	private Vector3 field6848_a;

	private float field6849_c = 0.031f;

	private float field6850_D = 0.028f;

	private float field6851_d;

	private float field6852_E;

	private float field6853_e;

	private float field6854_F;

	private float field6855_f;

	private float field6856_G;

	private float field6857_g;

	private float field6858_H = 1f;

	private float field6859_h;

	private float field6860_I;

	private float field6861_i;

	private float field6862_J;

	private float field6863_j;

	private float field6864_K;

	private float field6865_k;

	private float field6866_L;

	private float field6867_l;

	private float field6868_M = 0.6f;

	private bool field6869_a;

	private bool field6870_B;

	private bool field6871_b;

	private bool field6872_C;

	private bool field6873_c;

	private int field6874_b;

	private int field6875_C;

	private Type238_R field6876_A;

	private Type719_T field6877_A;

	private Type723_O field6878_A;

	private Type727_V field6879_A;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field6834_A;
		}
		[CompilerGenerated]
		private set
		{
			field6834_A = value;
		}
	}

	public int CoilIndex
	{
		[CompilerGenerated]
		get
		{
			return field6835_a;
		}
		[CompilerGenerated]
		private set
		{
			field6835_a = value;
		}
	}

	public IReadOnlyList<int> Targets => field6839_A;

	public int Target => field6839_A[Mathf.Clamp(CoilIndex, 0, field6839_A.Count - 1)];

	public float Turns => field6853_e;

	public int Count => Mathf.RoundToInt(field6853_e);

	public float Tolerance => field6857_g;

	public float SafeSpeed
	{
		[CompilerGenerated]
		get
		{
			return field6836_C;
		}
		[CompilerGenerated]
		private set
		{
			field6836_C = value;
		}
	}

	public float Speed => field6854_F;

	public int Snaps
	{
		[CompilerGenerated]
		get
		{
			return field6837_B;
		}
		[CompilerGenerated]
		private set
		{
			field6837_B = value;
		}
	}

	public bool CanSnap => field6870_B;

	public bool Locked => field6856_G > 0f;

	public bool Cranking => field6869_a;

	public bool Turned
	{
		[CompilerGenerated]
		get
		{
			return field6838_A;
		}
		[CompilerGenerated]
		private set
		{
			field6838_A = value;
		}
	}

	public Type719_T Card => field6877_A;

	public Type727_V Guide => field6879_A;

	public Node3D BurntCoil => field6842_a;

	public Vector3 HubWorld => field6848_a;

	public Vector3 HandleWorld => field6848_a + new Vector3(Mathf.Cos(field6851_d) * field6849_c, field6850_D, Mathf.Sin(field6851_d) * field6849_c);

	public float HandleRadius => field6849_c;

	public string CoilName
	{
		get
		{
			if (field6839_A.Count >= 2)
			{
				if (CoilIndex != 0)
				{
					return Type870_c.Method6855_b("Kumparan bantu");
				}
				return Type870_c.Method6855_b("Kumparan utama");
			}
			return Type870_c.Method6861_a("gulung", "Kumparan");
		}
	}

	public override string StartTool => "pinset";

	private float PullRadius => Mathf.Max(64f, 0.02f * base.Ctx.Method640_C(base.Ctx.Method643_A(field6842_a)));

	public override void Virtual_A()
	{
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		int num = Type841_x.Sim?.Method12176_aD("gulung") ?? 1;
		field6870_B = type1099_G.WindSnap;
		field6858_H = (type1099_G.WindBrake ? 0.45f : ((num >= 2) ? 0.6f : 1f));
		field6857_g = Mathf.Max(1f, Method5662_B(type1099_G.WindTolerance));
		field6860_I = Mathf.Clamp(base.Ctx.Method625_a("gulung"), 0f, 1f);
		field6861_i = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
		field6859_h = Mathf.Clamp(1.9f * Mathf.Sqrt(Mathf.Max(0.2f, base.Prop1006_L)) / base.SpeedMul, 1.2f, 2.6f);
		SafeSpeed = field6859_h;
		field6839_A.Add(10 * base.Ctx.Rng.Next(15, 25));
		if (type1099_G.WindCoils > 1)
		{
			field6839_A.Add(10 * base.Ctx.Rng.Next(9, 14));
		}
		field6867_l = 7f + field6839_A.Sum((int P_0) => (float)P_0 / 10f / (0.62f * field6859_h) + 3f);
		Type1089_C device = base.Ctx.Device;
		bool? obj;
		if (device == null)
		{
			obj = null;
		}
		else
		{
			string[] tools = device.Tools;
			obj = ((tools != null) ? new bool?(((ReadOnlySpan<string>)tools).Contains("gulung")) : ((bool?)null));
		}
		bool? flag = obj;
		field6872_C = flag == true;
		field6841_A = base.Ctx.Fault.Method1863_B("Coil");
		field6842_a = base.Ctx.Fault.Method1864_b("Coil");
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Cabut kumparan yang gosong"), (field6839_A.Count > 1) ? Type870_c.Method6855_b("Gulung dua kumparan baru") : Type870_c.Method6855_b("Gulung kumparan baru"), Type870_c.Method6855_b("Pasang ke stator"));
		if (Type727_V.Pending)
		{
			field6879_A = new Type727_V(this);
		}
		if (field6842_a == null || !field6842_a.Visible)
		{
			base.Ctx.Hud.Method884_A(0);
			State = Stage.Machine;
			field6863_j = 0.1f;
			return;
		}
		State = Stage.Pull;
		Vector3 vector = base.Ctx.Method643_A(field6842_a);
		base.Ctx.Method647_A(field6842_a, true, Type1419_p.field13947_G);
		field6847_D = base.Ctx.Method650_A(vector + Vector3.Up * 0.0008f, 0.02f, Type1419_p.field13947_G);
		base.Ctx.Method658_A(vector);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} kumparan yang {1} untuk mencabutnya dari stator.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G)));
	}

	private void Method5518_b()
	{
		if (base.Ctx.Method639_b(base.Ctx.Method643_A(field6842_a)) > PullRadius)
		{
			Method5531_A(Type870_c.Method6855_b("Klik kumparan yang gosong"), base.Ctx.Method643_A(field6842_a) + Vector3.Up * 0.012f);
			return;
		}
		Vector3 vector = base.Ctx.Method643_A(field6842_a);
		base.Ctx.Method647_A(field6842_a, false);
		if (field6847_D != null && GodotObject.IsInstanceValid(field6847_D))
		{
			field6847_D.QueueFree();
		}
		field6847_D = null;
		base.Ctx.Hands.Right.Method804_B();
		base.Ctx.Method663_A("part_pick", -3f);
		base.Ctx.Method661_A(vector, 7);
		base.Ctx.Method671_a(field6842_a);
		base.Ctx.Method655_A(Type870_c.Method6855_b("GOSONG"), Type1419_p.field13950_h, vector + Vector3.Up * 0.012f, 32);
		base.Ctx.Hud.Method884_A(0);
		State = Stage.Machine;
		field6863_j = 0.6f;
	}

	private void Method5519_C()
	{
		field6871_b = true;
		if (field6872_C)
		{
			base.Ctx.Method679_D("gulung");
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Ambil {0} di roda alat: mesinnya naik ke meja.", BenchHud.Method874_A(Type870_c.Method6855_b("Alat Gulung"), Type1419_p.field13943_E)));
		}
	}

	private void Method5520_c()
	{
		base.Ctx.Method658_A(null);
		base.Ctx.Method680_A();
		field6843_B = base.Ctx.Method682_A("jig_winder", field6833_A);
		if (field6843_B != null)
		{
			field6844_b = field6843_B.Method10163_a("Crank");
			field6845_C = field6843_B.Method10163_a("Bobbin");
			field6846_c = field6843_B.Method10163_a("Wind");
			field6848_a = base.Ctx.Method683_A(field6843_B, "Hub");
			Vector3 vector = base.Ctx.Method683_A(field6843_B, "HandleTop");
			float num = new Vector2(vector.X - field6848_a.X, vector.Z - field6848_a.Z).Length();
			if (field6844_b != null && num > 0.008f)
			{
				field6849_c = num;
				field6850_D = vector.Y - field6848_a.Y;
			}
		}
		if (field6843_B == null || field6844_b == null)
		{
			Method5521_D();
		}
		if (field6846_c != null)
		{
			field6846_c.Visible = false;
			field6846_c.Scale = new Vector3(0.44f, 1f, 0.44f);
		}
		Type86_g right = base.Ctx.Hands.Right;
		right.Method772_A(HandPose.Point);
		right.field900_b = 0.035f;
		right.field901_C = 0.4f;
		right.Method799_A(HandleWorld);
		field6876_A = base.Ctx.Hud.Method896_A(HudSlot.Side, new Type238_R
		{
			Caption = Type870_c.Method6855_b("PUTARAN")
		});
		float num2 = field6859_h / 3.4f;
		field6876_A.Method1775_A(0f, num2, Type1419_p.field13945_F, Type870_c.Method6855_b("PAS"), Type870_c.Method6855_b("(lilitan rapi)"));
		field6876_A.Method1775_A(num2, 1f, Type1419_p.field13947_G, Type870_c.Method6855_b("CEPAT!"), field6870_B ? Type870_c.Method6855_b("(kawat putus)") : Type870_c.Method6855_b("(roda selip)"));
		field6877_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type719_T(this));
		base.Ctx.Hud.Method928_a(false);
		field6878_A = new Type723_O(this);
		base.Ctx.Hud.World.AddChild(field6878_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Method658_A(base.Ctx.Method627_A(field6833_A + new Vector3(-0.05f, 0.02f, 0f)), 0.16f);
		Method5522_A(0);
		State = Stage.Wind;
	}

	private void Method5521_D()
	{
		Node3D node3D = new Node3D
		{
			Name = "WinderPlaceholder",
			Position = field6833_A + new Vector3(0.062f, 0.02f, 0f)
		};
		AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = new CylinderMesh
			{
				TopRadius = 0.04f,
				BottomRadius = 0.04f,
				Height = 0.006f,
				RadialSegments = 20
			}
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#3E4650"),
			Roughness = 0.6f
		};
		node3D.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D2 = new MeshInstance3D
		{
			Mesh = new CylinderMesh
			{
				TopRadius = 0.006f,
				BottomRadius = 0.007f,
				Height = 0.024f,
				RadialSegments = 10
			},
			Position = new Vector3(0.031f, 0.015f, 0f)
		};
		meshInstance3D2.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#B5352B"),
			Roughness = 0.5f
		};
		meshInstance3D.AddChild(meshInstance3D2, forceReadableName: false, InternalMode.Disabled);
		field6844_b = meshInstance3D;
		field6848_a = node3D.GlobalPosition;
		field6849_c = 0.031f;
		field6850_D = 0.028f;
	}

	private void Method5522_A(int P_0)
	{
		CoilIndex = P_0;
		field6853_e = 0f;
		field6854_F = (field6855_f = 0f);
		field6874_b = 0;
		field6869_a = false;
		field6866_L = 0f;
		if (field6846_c != null)
		{
			field6846_c.Visible = false;
			field6846_c.Scale = new Vector3(0.44f, 1f, 0.44f);
		}
		if (field6839_A.Count > 1)
		{
			base.Ctx.Method655_A(CoilName.ToUpperInvariant(), Type1419_p.field13956_k, field6848_a + new Vector3(-0.1f, 0.03f, -0.03f), 32);
		}
		field6877_A?.Method5559_a();
		Method5523_d();
		Method5524_E();
	}

	private void Method5523_d()
	{
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} searah jarum jam. Berhenti di {1}, lalu {2}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Seret melingkar[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6859_A("{0} lilitan", Target), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Potong Kawat"), Type1419_p.field13943_E)) + (Type976_p.IsMobile ? "" : Type870_c.Method6855_b(" Kelebihan? Putar balik.")));
	}

	private void Method5524_E()
	{
		string text = BenchHud.Method874_A(Count.ToString(), Type1419_p.field13943_E);
		base.Ctx.Hud.Method918_b((field6839_A.Count > 1) ? Type870_c.Method6859_A("{0} ({1}/{2})  ·  Lilitan: {3} / {4}", CoilName, CoilIndex + 1, field6839_A.Count, text, Target) : Type870_c.Method6859_A("Lilitan: {0} / {1}", text, Target));
	}

	private void Method5525_A(float P_0)
	{
		field6862_J += P_0;
		if (field6856_G > 0f)
		{
			field6856_G -= P_0;
			field6869_a = false;
			if (field6856_G <= 0f)
			{
				Method5523_d();
			}
		}
		SafeSpeed = field6859_h * (1f - 0.28f * field6860_I * (0.5f + 0.5f * Mathf.Sin(field6862_J * 1.9f + field6861_i)));
		if (field6876_A != null && GodotObject.IsInstanceValid(field6876_A))
		{
			float num = SafeSpeed / 3.4f;
			field6876_A.Method1776_A(0, 0f, num);
			field6876_A.Method1776_A(1, num, 1f);
		}
		float num2 = 0f;
		if (base.Ctx.MouseDown && field6856_G <= 0f)
		{
			Vector2 vector = base.Ctx.MouseScreen - base.Ctx.Method638_B(field6848_a);
			if (vector.Length() >= 22f)
			{
				float num3 = Mathf.Atan2(vector.Y, vector.X);
				if (field6869_a)
				{
					num2 = Mathf.Clamp(Mathf.Wrap(num3 - field6852_E, -(float)Math.PI, (float)Math.PI), -1.1f, 1.1f);
				}
				field6869_a = true;
				field6852_E = num3;
				Vector3 vector2 = base.Ctx.Method636_A(base.Ctx.Method628_a(field6848_a).Y);
				Vector2 vector3 = new Vector2(vector2.X - field6848_a.X, vector2.Z - field6848_a.Z);
				if (vector3.Length() > 0.003f)
				{
					field6851_d = Mathf.LerpAngle(field6851_d, Mathf.Atan2(vector3.Y, vector3.X), Type1078_Z.Method10151_A(22f, P_0));
				}
			}
		}
		else
		{
			field6869_a = false;
		}
		field6854_F = Mathf.Lerp(field6854_F, (P_0 > 0f) ? (num2 / ((float)Math.PI * 2f) / P_0) : 0f, Type1078_Z.Method10151_A(9f, P_0));
		if (!field6870_B && num2 > 0f)
		{
			float num4 = SafeSpeed * ((float)Math.PI * 2f) * P_0;
			field6865_k -= P_0;
			if (num2 > num4 * 1.15f && field6854_F > SafeSpeed && field6865_k <= 0f)
			{
				field6865_k = 1.6f;
				base.Ctx.Method655_A(Type870_c.Method6855_b("Roda selip, pelan-pelan!"), Type1419_p.field13943_E, HandleWorld + Vector3.Up * 0.02f, 30);
			}
			num2 = Mathf.Min(num2, num4);
		}
		float num5 = num2 / ((float)Math.PI * 2f);
		if (field6870_B && field6874_b < 4)
		{
			if (field6854_F > SafeSpeed)
			{
				field6855_f += P_0 * (0.9f + (field6854_F - SafeSpeed) * 1.6f);
			}
			else
			{
				field6855_f = Mathf.Max(0f, field6855_f - P_0 * 1.4f);
			}
			field6865_k -= P_0;
			if (field6855_f > 0.2f && field6865_k <= 0f)
			{
				field6865_k = 1.4f;
				base.Ctx.Method655_A(Type870_c.Method6855_b("Pelan-pelan!"), Type1419_p.field13943_E, HandleWorld + Vector3.Up * 0.02f, 30);
			}
			if (field6855_f >= 0.55f)
			{
				Method5527_F();
				num5 = 0f;
				num2 = 0f;
			}
		}
		if (num5 != 0f)
		{
			float num6 = ((field6858_H < 1f && num5 > 0f && (float)Target - field6853_e < 30f) ? field6858_H : 1f);
			float num7 = field6853_e;
			field6853_e = Mathf.Clamp(field6853_e + num5 * 10f * num6, 0f, (float)Target + 80f);
			if (Mathf.Abs(field6853_e - num7) > 0.0001f)
			{
				Turned = true;
				field6866_L = 0f;
				if ((int)(field6853_e / 10f) != (int)(num7 / 10f))
				{
					bool flag = Mathf.Abs(field6853_e - (float)Target) < 5f;
					base.Ctx.Method663_A("pry_click", flag ? (-8) : (-17), flag ? 1.25f : (0.92f + 0.1f * Mathf.Min(1f, field6853_e / (float)Target)));
					field6877_A?.Method5558_A();
				}
				Method5524_E();
			}
		}
		if (!field6869_a)
		{
			field6866_L += P_0;
		}
		if (field6876_A != null && GodotObject.IsInstanceValid(field6876_A))
		{
			field6876_A.Value = Mathf.Lerp(field6876_A.Value, Mathf.Clamp(Mathf.Abs(field6854_F) / 3.4f, 0f, 1f), Type1078_Z.Method10151_A(12f, P_0));
		}
		Method5526_e();
		field6877_A?.Method5559_a();
	}

	private void Method5526_e()
	{
		if (field6844_b != null && GodotObject.IsInstanceValid(field6844_b))
		{
			field6844_b.Rotation = new Vector3(0f, 0f - field6851_d, 0f);
		}
		float y = (0f - field6853_e) / 10f * ((float)Math.PI * 2f) * 2f;
		if (field6845_C != null && GodotObject.IsInstanceValid(field6845_C))
		{
			field6845_C.Rotation = new Vector3(0f, y, 0f);
		}
		if (field6846_c != null && GodotObject.IsInstanceValid(field6846_c))
		{
			float num = ((Target > 0) ? (field6853_e / (float)Target) : 0f);
			float num2 = Mathf.Lerp(0.44f, 1f, Mathf.Clamp(num, 0f, 1f)) + 0.1f * Mathf.Clamp(num - 1f, 0f, 0.6f);
			field6846_c.Visible = field6853_e > 0.5f;
			field6846_c.Scale = new Vector3(num2, 1f, num2);
			field6846_c.Rotation = new Vector3(0f, y, 0f);
		}
		base.Ctx.Hands.Right.Method799_A(HandleWorld);
	}

	private void Method5527_F()
	{
		Snaps++;
		field6874_b++;
		field6855_f = 0f;
		field6854_F = 0f;
		field6869_a = false;
		field6856_G = 0.9f;
		float num = Mathf.Min(field6853_e, 20f);
		field6853_e -= num;
		base.Ctx.Method656_A(Hit.Miss, HandleWorld + Vector3.Up * 0.01f, Type870_c.Method6855_b("KAWAT PUTUS!"));
		base.Ctx.Method663_A("tab_snap", -4f);
		if (field6877_A != null && GodotObject.IsInstanceValid(field6877_A))
		{
			Type1419_p.Method14090_a(field6877_A, 8f, 0.28f);
		}
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Kawat putus, {0} terurai. Putar lebih pelan: jaga jarum {1} di zona {2}.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} lilitan", Mathf.RoundToInt(num)), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("PUTARAN"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)));
		Method5524_E();
	}

	public void Method5528_f()
	{
		if (State != Stage.Wind || field6856_G > 0f)
		{
			return;
		}
		int num = Count - Target;
		Vector3 vector = field6848_a + new Vector3(-0.1f, 0.03f, 0f);
		if ((float)num < -30f)
		{
			Method5531_A(Type870_c.Method6859_A("Masih kurang {0} lilitan", -num), vector);
			return;
		}
		if (!field6873_c)
		{
			field6873_c = true;
			Method5658_b();
		}
		float num2 = Mathf.Abs(num);
		bool flag = num2 <= field6857_g;
		float num3 = (flag ? 1f : Type1078_Z.Method10150_A(num2, field6857_g, 30f, 0.88f, 0.35f));
		field6840_A.Add(Mathf.Max(0.15f, num3 - 0.15f * (float)field6874_b));
		base.Ctx.Method656_A((!flag) ? ((num2 <= field6857_g + 8f) ? Hit.Good : Hit.Ok) : Hit.Perfect, vector, flag ? Type870_c.Method6855_b("PAS!") : ((num < 0) ? Type870_c.Method6859_A("KURANG {0}", -num) : Type870_c.Method6859_A("LEBIH {0}", num)));
		base.Ctx.Method663_A("tab_release", -8f);
		field6869_a = false;
		field6854_F = 0f;
		if (field6876_A != null && GodotObject.IsInstanceValid(field6876_A))
		{
			field6876_A.Value = 0f;
		}
		field6877_A?.Method5559_a();
		bool num4 = CoilIndex + 1 < field6839_A.Count;
		if (field6846_c != null && GodotObject.IsInstanceValid(field6846_c))
		{
			Tween tween = field6846_c.CreateTween();
			tween.TweenProperty(field6846_c, "position:y", field6846_c.Position.Y + 0.05f, 0.30000001192092896).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
			tween.Parallel().TweenProperty(field6846_c, "scale", new Vector3(0.05f, 0.05f, 0.05f), 0.30000001192092896).SetDelay(0.11999999731779099);
			float field6965_A = field6846_c.Position.Y;
			tween.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field6846_c))
				{
					field6846_c.Visible = false;
					field6846_c.Position = new Vector3(field6846_c.Position.X, field6965_A, field6846_c.Position.Z);
				}
			}));
		}
		if (num4)
		{
			State = Stage.Swap;
			field6863_j = 0.85f;
		}
		else
		{
			Method5529_G();
		}
	}

	private void Method5529_G()
	{
		State = Stage.Fit;
		field6875_C = 0;
		field6863_j = 0.55f;
		float num = ((field6840_A.Count == 0) ? 0.6f : field6840_A.Average());
		field6868_M = Mathf.Max(0.15f, num - ((field6879_A != null) ? 0f : Method5672_a(field6867_l, 0.15f)));
		base.Ctx.Hud.Method884_A(1);
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(null);
		field6879_A?.Method5620_a();
		if (field6878_A != null && GodotObject.IsInstanceValid(field6878_A))
		{
			field6878_A.QueueFree();
		}
		field6878_A = null;
		if (field6876_A != null && GodotObject.IsInstanceValid(field6876_A))
		{
			base.Ctx.Hud.Method897_A(field6876_A);
		}
		if (field6877_A != null && GodotObject.IsInstanceValid(field6877_A))
		{
			base.Ctx.Hud.Method897_A(field6877_A);
		}
		field6876_A = null;
		field6877_A = null;
		base.Ctx.Hud.Method928_a(true);
		base.Ctx.Hands.Right.field901_C = 1f;
		base.Ctx.Hands.Right.Method800_a();
	}

	private void Method5530_a(float P_0)
	{
		field6863_j -= P_0;
		if (field6863_j > 0f)
		{
			return;
		}
		switch (field6875_C++)
		{
		case 0:
			base.Ctx.Method658_A(null);
			if (field6843_B != null && GodotObject.IsInstanceValid(field6843_B))
			{
				base.Ctx.Method684_c(field6843_B);
			}
			field6843_B = (field6844_b = (field6845_C = (field6846_c = null)));
			base.Ctx.Method680_A(false);
			field6863_j = 0.55f;
			break;
		case 1:
			if (field6841_A != null && GodotObject.IsInstanceValid(field6841_A))
			{
				base.Ctx.Fault.Method1893_b(false);
				field6841_A.Position = base.Ctx.Fault.Method1876_a(field6841_A).Origin + Vector3.Up * 0.06f;
				base.Ctx.Method670_A(field6841_A, 0.32f);
				Vector3 vector = base.Ctx.Method643_A(field6842_a ?? field6841_A);
				base.Ctx.Method660_A(vector + Vector3.Up * 0.004f, new Color("#FFD9A0"), 0.04f);
				base.Ctx.Method655_A(Type870_c.Method6855_b("TERPASANG!"), Type1419_p.field13945_F, vector + Vector3.Up * 0.014f, 34);
			}
			base.Ctx.Method663_A("part_snap", -2f);
			base.Ctx.Hud.Method884_A(2);
			field6863_j = 0.9f;
			break;
		default:
			State = Stage.Done;
			Method5656_A(field6868_M);
			break;
		}
	}

	private void Method5531_A(string P_0, Vector3 P_1)
	{
		if (!(field6864_K > 0f))
		{
			field6864_K = 0.7f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, P_1, 30);
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode })
		{
			bool flag = ((keycode == Key.Space || (ulong)(keycode - 4194309) <= 1uL) ? true : false);
			if (flag && State == Stage.Wind)
			{
				Method5528_f();
			}
		}
		else if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && State == Stage.Pull)
		{
			Method5518_b();
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field6864_K -= num;
		switch (State)
		{
		case Stage.Machine:
			if (!field6871_b)
			{
				field6863_j -= num;
				if (field6863_j <= 0f)
				{
					Method5519_C();
				}
			}
			else if (!field6872_C || base.Ctx.CurrentTool == "gulung")
			{
				Method5520_c();
			}
			break;
		case Stage.Wind:
			Method5525_A(num);
			break;
		case Stage.Swap:
			field6863_j -= num;
			if (field6863_j <= 0f)
			{
				Method5522_A(CoilIndex + 1);
				State = Stage.Wind;
			}
			break;
		case Stage.Fit:
			Method5530_a(num);
			break;
		}
		field6879_A?.Method5618_A(num);
	}

	public override void Virtual_a()
	{
		field6879_A?.Method5621_B();
		if (field6878_A != null && GodotObject.IsInstanceValid(field6878_A))
		{
			field6878_A.QueueFree();
		}
		field6878_A = null;
		if (!base.Finished)
		{
			base.Ctx.Fault?.Method1893_b(true);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(Type715_a.field6887_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6888_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6889_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6890_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6891_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6892_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type715_a.field6893_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6894_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6895_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type715_a.field6896_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6897_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6898_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6899_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type715_a.field6900_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type715_a.field6901_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type715_a.field6902_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type715_a.field6903_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type715_a.field6904_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type715_a.field6887_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6888_a && P_1.Count == 0)
		{
			Method5518_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6889_B && P_1.Count == 0)
		{
			Method5519_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6890_b && P_1.Count == 0)
		{
			Method5520_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6891_C && P_1.Count == 0)
		{
			Method5521_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6892_c && P_1.Count == 1)
		{
			Method5522_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6893_D && P_1.Count == 0)
		{
			Method5523_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6894_d && P_1.Count == 0)
		{
			Method5524_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6895_E && P_1.Count == 1)
		{
			Method5525_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6896_e && P_1.Count == 0)
		{
			Method5526_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6897_F && P_1.Count == 0)
		{
			Method5527_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6898_f && P_1.Count == 0)
		{
			Method5528_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6899_G && P_1.Count == 0)
		{
			Method5529_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6900_g && P_1.Count == 1)
		{
			Method5530_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6901_H && P_1.Count == 2)
		{
			Method5531_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6902_h && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6903_I && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type715_a.field6904_i && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type715_a.field6887_A)
		{
			return true;
		}
		if (method == Type715_a.field6888_a)
		{
			return true;
		}
		if (method == Type715_a.field6889_B)
		{
			return true;
		}
		if (method == Type715_a.field6890_b)
		{
			return true;
		}
		if (method == Type715_a.field6891_C)
		{
			return true;
		}
		if (method == Type715_a.field6892_c)
		{
			return true;
		}
		if (method == Type715_a.field6893_D)
		{
			return true;
		}
		if (method == Type715_a.field6894_d)
		{
			return true;
		}
		if (method == Type715_a.field6895_E)
		{
			return true;
		}
		if (method == Type715_a.field6896_e)
		{
			return true;
		}
		if (method == Type715_a.field6897_F)
		{
			return true;
		}
		if (method == Type715_a.field6898_f)
		{
			return true;
		}
		if (method == Type715_a.field6899_G)
		{
			return true;
		}
		if (method == Type715_a.field6900_g)
		{
			return true;
		}
		if (method == Type715_a.field6901_H)
		{
			return true;
		}
		if (method == Type715_a.field6902_h)
		{
			return true;
		}
		if (method == Type715_a.field6903_I)
		{
			return true;
		}
		if (method == Type715_a.field6904_i)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type716_B.field6905_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type716_B.field6906_a)
		{
			CoilIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type716_B.field6911_D)
		{
			SafeSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6913_E)
		{
			Snaps = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type716_B.field6917_G)
		{
			Turned = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type716_B.field6926_k)
		{
			field6841_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6927_L)
		{
			field6842_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6928_l)
		{
			field6843_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6929_M)
		{
			field6844_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6930_m)
		{
			field6845_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6931_N)
		{
			field6846_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6932_n)
		{
			field6847_D = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type716_B.field6933_O)
		{
			field6848_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type716_B.field6934_o)
		{
			field6849_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6935_P)
		{
			field6850_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6936_p)
		{
			field6851_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6937_Q)
		{
			field6852_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6938_q)
		{
			field6853_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6939_R)
		{
			field6854_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6940_r)
		{
			field6855_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6941_S)
		{
			field6856_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6942_s)
		{
			field6857_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6943_T)
		{
			field6858_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6944_t)
		{
			field6859_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6945_U)
		{
			field6860_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6946_u)
		{
			field6861_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6947_V)
		{
			field6862_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6948_v)
		{
			field6863_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6949_W)
		{
			field6864_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6950_w)
		{
			field6865_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6951_X)
		{
			field6866_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6952_x)
		{
			field6867_l = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6953_Y)
		{
			field6868_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type716_B.field6954_y)
		{
			field6869_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type716_B.field6955_Z)
		{
			field6870_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type716_B.field6956_z)
		{
			field6871_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type716_B.field6957_aA)
		{
			field6872_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type716_B.field6958_aa)
		{
			field6873_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type716_B.field6959_aB)
		{
			field6874_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type716_B.field6960_ab)
		{
			field6875_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type716_B.field6961_aC)
		{
			field6876_A = VariantUtils.ConvertTo<Type238_R>(in value);
			return true;
		}
		if (name == Type716_B.field6962_ac)
		{
			field6877_A = VariantUtils.ConvertTo<Type719_T>(in value);
			return true;
		}
		if (name == Type716_B.field6963_aD)
		{
			field6878_A = VariantUtils.ConvertTo<Type723_O>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type716_B.field6905_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type716_B.field6906_a)
		{
			from = CoilIndex;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type716_B.field6907_B)
		{
			from = Target;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type716_B.field6908_b)
		{
			from2 = Turns;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type716_B.field6909_C)
		{
			from = Count;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type716_B.field6910_c)
		{
			from2 = Tolerance;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type716_B.field6911_D)
		{
			from2 = SafeSpeed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type716_B.field6912_d)
		{
			from2 = Speed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type716_B.field6913_E)
		{
			from = Snaps;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from3;
		if (name == Type716_B.field6914_e)
		{
			from3 = CanSnap;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type716_B.field6915_F)
		{
			from3 = Locked;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type716_B.field6916_f)
		{
			from3 = Cranking;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type716_B.field6917_G)
		{
			from3 = Turned;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type716_B.field6918_g)
		{
			value = VariantUtils.CreateFrom<Type719_T>(Card);
			return true;
		}
		if (name == Type716_B.field6919_H)
		{
			value = VariantUtils.CreateFrom<Node3D>(BurntCoil);
			return true;
		}
		Vector3 from4;
		if (name == Type716_B.field6920_h)
		{
			from4 = HubWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type716_B.field6921_I)
		{
			from4 = HandleWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type716_B.field6922_i)
		{
			from2 = HandleRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		string from5;
		if (name == Type716_B.field6923_J)
		{
			from5 = CoilName;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type716_B.field6924_j)
		{
			from5 = StartTool;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type716_B.field6925_K)
		{
			from2 = PullRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type716_B.field6926_k)
		{
			value = VariantUtils.CreateFrom(in field6841_A);
			return true;
		}
		if (name == Type716_B.field6927_L)
		{
			value = VariantUtils.CreateFrom(in field6842_a);
			return true;
		}
		if (name == Type716_B.field6928_l)
		{
			value = VariantUtils.CreateFrom(in field6843_B);
			return true;
		}
		if (name == Type716_B.field6929_M)
		{
			value = VariantUtils.CreateFrom(in field6844_b);
			return true;
		}
		if (name == Type716_B.field6930_m)
		{
			value = VariantUtils.CreateFrom(in field6845_C);
			return true;
		}
		if (name == Type716_B.field6931_N)
		{
			value = VariantUtils.CreateFrom(in field6846_c);
			return true;
		}
		if (name == Type716_B.field6932_n)
		{
			value = VariantUtils.CreateFrom(in field6847_D);
			return true;
		}
		if (name == Type716_B.field6933_O)
		{
			value = VariantUtils.CreateFrom(in field6848_a);
			return true;
		}
		if (name == Type716_B.field6934_o)
		{
			value = VariantUtils.CreateFrom(in field6849_c);
			return true;
		}
		if (name == Type716_B.field6935_P)
		{
			value = VariantUtils.CreateFrom(in field6850_D);
			return true;
		}
		if (name == Type716_B.field6936_p)
		{
			value = VariantUtils.CreateFrom(in field6851_d);
			return true;
		}
		if (name == Type716_B.field6937_Q)
		{
			value = VariantUtils.CreateFrom(in field6852_E);
			return true;
		}
		if (name == Type716_B.field6938_q)
		{
			value = VariantUtils.CreateFrom(in field6853_e);
			return true;
		}
		if (name == Type716_B.field6939_R)
		{
			value = VariantUtils.CreateFrom(in field6854_F);
			return true;
		}
		if (name == Type716_B.field6940_r)
		{
			value = VariantUtils.CreateFrom(in field6855_f);
			return true;
		}
		if (name == Type716_B.field6941_S)
		{
			value = VariantUtils.CreateFrom(in field6856_G);
			return true;
		}
		if (name == Type716_B.field6942_s)
		{
			value = VariantUtils.CreateFrom(in field6857_g);
			return true;
		}
		if (name == Type716_B.field6943_T)
		{
			value = VariantUtils.CreateFrom(in field6858_H);
			return true;
		}
		if (name == Type716_B.field6944_t)
		{
			value = VariantUtils.CreateFrom(in field6859_h);
			return true;
		}
		if (name == Type716_B.field6945_U)
		{
			value = VariantUtils.CreateFrom(in field6860_I);
			return true;
		}
		if (name == Type716_B.field6946_u)
		{
			value = VariantUtils.CreateFrom(in field6861_i);
			return true;
		}
		if (name == Type716_B.field6947_V)
		{
			value = VariantUtils.CreateFrom(in field6862_J);
			return true;
		}
		if (name == Type716_B.field6948_v)
		{
			value = VariantUtils.CreateFrom(in field6863_j);
			return true;
		}
		if (name == Type716_B.field6949_W)
		{
			value = VariantUtils.CreateFrom(in field6864_K);
			return true;
		}
		if (name == Type716_B.field6950_w)
		{
			value = VariantUtils.CreateFrom(in field6865_k);
			return true;
		}
		if (name == Type716_B.field6951_X)
		{
			value = VariantUtils.CreateFrom(in field6866_L);
			return true;
		}
		if (name == Type716_B.field6952_x)
		{
			value = VariantUtils.CreateFrom(in field6867_l);
			return true;
		}
		if (name == Type716_B.field6953_Y)
		{
			value = VariantUtils.CreateFrom(in field6868_M);
			return true;
		}
		if (name == Type716_B.field6954_y)
		{
			value = VariantUtils.CreateFrom(in field6869_a);
			return true;
		}
		if (name == Type716_B.field6955_Z)
		{
			value = VariantUtils.CreateFrom(in field6870_B);
			return true;
		}
		if (name == Type716_B.field6956_z)
		{
			value = VariantUtils.CreateFrom(in field6871_b);
			return true;
		}
		if (name == Type716_B.field6957_aA)
		{
			value = VariantUtils.CreateFrom(in field6872_C);
			return true;
		}
		if (name == Type716_B.field6958_aa)
		{
			value = VariantUtils.CreateFrom(in field6873_c);
			return true;
		}
		if (name == Type716_B.field6959_aB)
		{
			value = VariantUtils.CreateFrom(in field6874_b);
			return true;
		}
		if (name == Type716_B.field6960_ab)
		{
			value = VariantUtils.CreateFrom(in field6875_C);
			return true;
		}
		if (name == Type716_B.field6961_aC)
		{
			value = VariantUtils.CreateFrom(in field6876_A);
			return true;
		}
		if (name == Type716_B.field6962_ac)
		{
			value = VariantUtils.CreateFrom(in field6877_A);
			return true;
		}
		if (name == Type716_B.field6963_aD)
		{
			value = VariantUtils.CreateFrom(in field6878_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type716_B.field6905_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type716_B.field6906_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type716_B.field6907_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6908_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type716_B.field6909_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6910_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6911_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6912_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type716_B.field6913_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6914_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6915_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6916_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6917_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6918_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6919_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type716_B.field6920_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type716_B.field6921_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6922_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type716_B.field6923_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6926_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6927_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6928_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6929_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6930_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6931_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6932_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type716_B.field6933_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6934_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6935_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6936_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6937_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6938_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6939_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6940_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6941_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6942_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6943_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6944_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6945_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6946_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6947_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6948_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6949_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6950_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6951_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6952_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6953_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6954_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6955_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6956_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6957_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type716_B.field6958_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type716_B.field6959_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type716_B.field6960_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6961_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6962_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type716_B.field6963_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type716_B.field6924_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type716_B.field6925_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type716_B.field6905_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type716_B.field6906_a, Variant.From<int>(CoilIndex));
		P_0.AddProperty(Type716_B.field6911_D, Variant.From<float>(SafeSpeed));
		P_0.AddProperty(Type716_B.field6913_E, Variant.From<int>(Snaps));
		P_0.AddProperty(Type716_B.field6917_G, Variant.From<bool>(Turned));
		P_0.AddProperty(Type716_B.field6926_k, Variant.From(in field6841_A));
		P_0.AddProperty(Type716_B.field6927_L, Variant.From(in field6842_a));
		P_0.AddProperty(Type716_B.field6928_l, Variant.From(in field6843_B));
		P_0.AddProperty(Type716_B.field6929_M, Variant.From(in field6844_b));
		P_0.AddProperty(Type716_B.field6930_m, Variant.From(in field6845_C));
		P_0.AddProperty(Type716_B.field6931_N, Variant.From(in field6846_c));
		P_0.AddProperty(Type716_B.field6932_n, Variant.From(in field6847_D));
		P_0.AddProperty(Type716_B.field6933_O, Variant.From(in field6848_a));
		P_0.AddProperty(Type716_B.field6934_o, Variant.From(in field6849_c));
		P_0.AddProperty(Type716_B.field6935_P, Variant.From(in field6850_D));
		P_0.AddProperty(Type716_B.field6936_p, Variant.From(in field6851_d));
		P_0.AddProperty(Type716_B.field6937_Q, Variant.From(in field6852_E));
		P_0.AddProperty(Type716_B.field6938_q, Variant.From(in field6853_e));
		P_0.AddProperty(Type716_B.field6939_R, Variant.From(in field6854_F));
		P_0.AddProperty(Type716_B.field6940_r, Variant.From(in field6855_f));
		P_0.AddProperty(Type716_B.field6941_S, Variant.From(in field6856_G));
		P_0.AddProperty(Type716_B.field6942_s, Variant.From(in field6857_g));
		P_0.AddProperty(Type716_B.field6943_T, Variant.From(in field6858_H));
		P_0.AddProperty(Type716_B.field6944_t, Variant.From(in field6859_h));
		P_0.AddProperty(Type716_B.field6945_U, Variant.From(in field6860_I));
		P_0.AddProperty(Type716_B.field6946_u, Variant.From(in field6861_i));
		P_0.AddProperty(Type716_B.field6947_V, Variant.From(in field6862_J));
		P_0.AddProperty(Type716_B.field6948_v, Variant.From(in field6863_j));
		P_0.AddProperty(Type716_B.field6949_W, Variant.From(in field6864_K));
		P_0.AddProperty(Type716_B.field6950_w, Variant.From(in field6865_k));
		P_0.AddProperty(Type716_B.field6951_X, Variant.From(in field6866_L));
		P_0.AddProperty(Type716_B.field6952_x, Variant.From(in field6867_l));
		P_0.AddProperty(Type716_B.field6953_Y, Variant.From(in field6868_M));
		P_0.AddProperty(Type716_B.field6954_y, Variant.From(in field6869_a));
		P_0.AddProperty(Type716_B.field6955_Z, Variant.From(in field6870_B));
		P_0.AddProperty(Type716_B.field6956_z, Variant.From(in field6871_b));
		P_0.AddProperty(Type716_B.field6957_aA, Variant.From(in field6872_C));
		P_0.AddProperty(Type716_B.field6958_aa, Variant.From(in field6873_c));
		P_0.AddProperty(Type716_B.field6959_aB, Variant.From(in field6874_b));
		P_0.AddProperty(Type716_B.field6960_ab, Variant.From(in field6875_C));
		P_0.AddProperty(Type716_B.field6961_aC, Variant.From(in field6876_A));
		P_0.AddProperty(Type716_B.field6962_ac, Variant.From(in field6877_A));
		P_0.AddProperty(Type716_B.field6963_aD, Variant.From(in field6878_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type716_B.field6905_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type716_B.field6906_a, out var value2))
		{
			CoilIndex = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type716_B.field6911_D, out var value3))
		{
			SafeSpeed = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6913_E, out var value4))
		{
			Snaps = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type716_B.field6917_G, out var value5))
		{
			Turned = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type716_B.field6926_k, out var value6))
		{
			field6841_A = value6.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6927_L, out var value7))
		{
			field6842_a = value7.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6928_l, out var value8))
		{
			field6843_B = value8.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6929_M, out var value9))
		{
			field6844_b = value9.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6930_m, out var value10))
		{
			field6845_C = value10.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6931_N, out var value11))
		{
			field6846_c = value11.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6932_n, out var value12))
		{
			field6847_D = value12.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type716_B.field6933_O, out var value13))
		{
			field6848_a = value13.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type716_B.field6934_o, out var value14))
		{
			field6849_c = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6935_P, out var value15))
		{
			field6850_D = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6936_p, out var value16))
		{
			field6851_d = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6937_Q, out var value17))
		{
			field6852_E = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6938_q, out var value18))
		{
			field6853_e = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6939_R, out var value19))
		{
			field6854_F = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6940_r, out var value20))
		{
			field6855_f = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6941_S, out var value21))
		{
			field6856_G = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6942_s, out var value22))
		{
			field6857_g = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6943_T, out var value23))
		{
			field6858_H = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6944_t, out var value24))
		{
			field6859_h = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6945_U, out var value25))
		{
			field6860_I = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6946_u, out var value26))
		{
			field6861_i = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6947_V, out var value27))
		{
			field6862_J = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6948_v, out var value28))
		{
			field6863_j = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6949_W, out var value29))
		{
			field6864_K = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6950_w, out var value30))
		{
			field6865_k = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6951_X, out var value31))
		{
			field6866_L = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6952_x, out var value32))
		{
			field6867_l = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6953_Y, out var value33))
		{
			field6868_M = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type716_B.field6954_y, out var value34))
		{
			field6869_a = value34.As<bool>();
		}
		if (P_0.TryGetProperty(Type716_B.field6955_Z, out var value35))
		{
			field6870_B = value35.As<bool>();
		}
		if (P_0.TryGetProperty(Type716_B.field6956_z, out var value36))
		{
			field6871_b = value36.As<bool>();
		}
		if (P_0.TryGetProperty(Type716_B.field6957_aA, out var value37))
		{
			field6872_C = value37.As<bool>();
		}
		if (P_0.TryGetProperty(Type716_B.field6958_aa, out var value38))
		{
			field6873_c = value38.As<bool>();
		}
		if (P_0.TryGetProperty(Type716_B.field6959_aB, out var value39))
		{
			field6874_b = value39.As<int>();
		}
		if (P_0.TryGetProperty(Type716_B.field6960_ab, out var value40))
		{
			field6875_C = value40.As<int>();
		}
		if (P_0.TryGetProperty(Type716_B.field6961_aC, out var value41))
		{
			field6876_A = value41.As<Type238_R>();
		}
		if (P_0.TryGetProperty(Type716_B.field6962_ac, out var value42))
		{
			field6877_A = value42.As<Type719_T>();
		}
		if (P_0.TryGetProperty(Type716_B.field6963_aD, out var value43))
		{
			field6878_A = value43.As<Type723_O>();
		}
	}

	[CompilerGenerated]
	private float Method5545_a(int P_0)
	{
		return (float)P_0 / 10f / (0.62f * field6859_h) + 3f;
	}
}
