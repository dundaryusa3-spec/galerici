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

namespace Recovered_f;

[Type730_o(StepKind.Repaste)]
[ScriptPath("res://src/Bench/Games/PasteGame.cs")]
public class PasteGame : MiniGame
{
	public enum Stage
	{
		Loosen,
		Lift,
		Clean,
		Dose,
		Lower,
		Tighten,
		Test,
		Done
	}

	public class Type371_a : Type733_A
	{
		public static readonly StringName field3165_A = "ScrewWorld";

		public static readonly StringName field3166_a = "Depth";

		public static readonly StringName field3167_B = "Out";

		public static readonly StringName field3168_b = "Dirt";

		public static readonly StringName field3169_C = "CellWorld";

		public static readonly StringName field3170_c = "Begin";

		public static readonly StringName field3171_D = "FrameOn";

		public static readonly StringName field3172_d = "Place";

		public static readonly StringName field3173_E = "StartTurn";

		public static readonly StringName field3174_e = "ShowLoosenTip";

		public static readonly StringName field3175_F = "UpdateLoosen";

		public static readonly StringName field3176_f = "BuildOldPaste";

		public static readonly StringName field3177_G = "BeginClean";

		public static readonly StringName field3178_g = "ShowCleanTip";

		public static readonly StringName field3179_H = "PaintCell";

		public static readonly StringName field3180_h = "UpdateClean";

		public static readonly StringName field3181_I = "CleanDone";

		public static readonly StringName field3182_i = "BeginDose";

		public static readonly StringName field3183_J = "ShowDoseTip";

		public static readonly StringName field3184_j = "DropRadius";

		public static readonly StringName field3185_K = "UpdateDose";

		public static readonly StringName field3186_k = "Mount";

		public static readonly StringName field3187_L = "UpdateLower";

		public static readonly StringName field3188_l = "ShowTightenTip";

		public static readonly StringName field3189_M = "ShowTightenStatus";

		public static readonly StringName field3190_m = "TryTighten";

		public static readonly StringName field3191_N = "UpdateTighten";

		public static readonly StringName field3192_n = "Finish";

		public static readonly StringName field3193_O = "UpdateTest";

		public static readonly StringName field3194_o = "Complain";

		public static readonly StringName field3195_P = "Restore";

		public static readonly StringName field3196_p = "OnToolChanged";

		public static readonly StringName field3197_Q = "OnInput";

		public static readonly StringName field3198_q = "Tick";

		public static readonly StringName field3199_R = "End";
	}

	public class Type372_B : Type734_a
	{
		public static readonly StringName field3200_A = "State";

		public static readonly StringName field3201_a = "ScrewCount";

		public static readonly StringName field3202_B = "NextScrew";

		public static readonly StringName field3203_b = "Rounds";

		public static readonly StringName field3204_C = "Round";

		public static readonly StringName field3205_c = "Wrongs";

		public static readonly StringName field3206_D = "Arrow";

		public static readonly StringName field3207_d = "Badges";

		public static readonly StringName field3208_E = "Gauge";

		public static readonly StringName field3209_e = "Marks";

		public static readonly StringName field3210_F = "Subtle";

		public static readonly StringName field3211_f = "CellCount";

		public static readonly StringName field3212_G = "Residue";

		public static readonly StringName field3213_g = "Wiping";

		public static readonly StringName field3214_H = "Wiped";

		public static readonly StringName field3215_h = "Amount";

		public static readonly StringName field3216_I = "ZoneLo";

		public static readonly StringName field3217_i = "ZoneHi";

		public static readonly StringName field3218_J = "Squeezing";

		public static readonly StringName field3219_j = "DieWorld";

		public static readonly StringName field3220_K = "DieLeft";

		public static readonly StringName field3221_k = "DieRight";

		public static readonly StringName field3222_L = "DieEdge";

		public static readonly StringName field3223_l = "Temperature";

		public static readonly StringName field3224_M = "Card";

		public static readonly StringName field3225_m = "CleanScore";

		public static readonly StringName field3226_N = "AmountScore";

		public static readonly StringName field3227_n = "StartTool";

		public static readonly StringName field3228_O = "ScrewRadius";

		public static readonly StringName field3229_o = "_sink";

		public static readonly StringName field3230_P = "_marks";

		public static readonly StringName field3231_p = "_die";

		public static readonly StringName field3232_Q = "_rig";

		public static readonly StringName field3233_q = "_dirt";

		public static readonly StringName field3234_R = "_dirt0";

		public static readonly StringName field3235_r = "_cellAt";

		public static readonly StringName field3236_S = "_cell";

		public static readonly StringName field3237_s = "_drop";

		public static readonly StringName field3238_T = "_film";

		public static readonly StringName field3239_t = "_dieTop";

		public static readonly StringName field3240_U = "_hx";

		public static readonly StringName field3241_u = "_hz";

		public static readonly StringName field3242_V = "_ppm";

		public static readonly StringName field3243_v = "_timer";

		public static readonly StringName field3244_W = "_clock";

		public static readonly StringName field3245_w = "_nag";

		public static readonly StringName field3246_X = "_turn";

		public static readonly StringName field3247_x = "_rate";

		public static readonly StringName field3248_Y = "_spread";

		public static readonly StringName field3249_y = "_par";

		public static readonly StringName field3250_Z = "_final";

		public static readonly StringName field3251_z = "_turning";

		public static readonly StringName field3252_aA = "_due";

		public static readonly StringName field3253_aa = "_fit";

		public static readonly StringName field3254_aB = "_lastMouse";

		public static readonly StringName field3255_ab = "_consumed";

		public static readonly StringName field3256_aC = "_named";

		public static readonly StringName field3257_ac = "_missing";

		public static readonly StringName field3258_aD = "_card";

		public static readonly StringName field3259_ad = "_overlay";
	}

	public class Type373_b : Type735_B
	{
	}

	public const int field3091_A = 6;

	public const int field3092_a = 5;

	public const float field3093_A = 0.4f;

	public const int field3094_B = 3;

	private const float field3095_a = 0.42f;

	private const float field3096_B = 0.004f;

	private static readonly Color field3097_A = new Color("#A9A592");

	private static readonly Color field3098_a = new Color("#6F6A58");

	private static readonly Color field3099_B = new Color("#D9DDE2");

	[CompilerGenerated]
	private Stage field3100_A;

	[CompilerGenerated]
	private int field3101_b = 1;

	[CompilerGenerated]
	private int field3102_C;

	[CompilerGenerated]
	private int field3103_c;

	[CompilerGenerated]
	private bool field3104_A;

	[CompilerGenerated]
	private bool field3105_a = true;

	[CompilerGenerated]
	private bool field3106_B = true;

	[CompilerGenerated]
	private bool field3107_b;

	[CompilerGenerated]
	private bool field3108_C;

	[CompilerGenerated]
	private bool field3109_c;

	[CompilerGenerated]
	private bool field3110_D;

	[CompilerGenerated]
	private float field3111_b;

	[CompilerGenerated]
	private float field3112_C = 0.39f;

	[CompilerGenerated]
	private float field3113_c = 0.61f;

	[CompilerGenerated]
	private bool field3114_d;

	[CompilerGenerated]
	private float field3115_D;

	[CompilerGenerated]
	private float field3116_d = 1f;

	[CompilerGenerated]
	private float field3117_E = 1f;

	private Node3D field3118_A;

	private Node3D field3119_a;

	private Node3D field3120_B;

	private Node3D field3121_b;

	private readonly List<Node3D> field3122_A = new List<Node3D>();

	private readonly List<Vector3> field3123_A = new List<Vector3>();

	private readonly List<bool> field3124_A = new List<bool>();

	private readonly List<int> field3125_A = new List<int>();

	private float[] field3126_A = Array.Empty<float>();

	private float[] field3127_a = Array.Empty<float>();

	private Vector3[] field3128_A = Array.Empty<Vector3>();

	private MeshInstance3D[] field3129_A = Array.Empty<MeshInstance3D>();

	private MeshInstance3D field3130_A;

	private MeshInstance3D field3131_a;

	private readonly List<MeshInstance3D> field3132_A = new List<MeshInstance3D>();

	private Vector3 field3133_A;

	private float field3134_e = 0.012f;

	private float field3135_F = 0.01f;

	private float field3136_f = 3000f;

	private float field3137_G;

	private float field3138_g;

	private float field3139_H;

	private float field3140_h;

	private float field3141_I = 0.4f;

	private float field3142_i = -1f;

	private float field3143_J = 48f;

	private float field3144_j = 0.6f;

	private int field3145_D = -1;

	private int field3146_d;

	private int field3147_E;

	private Vector2 field3148_A;

	private bool field3149_E;

	private bool field3150_e;

	private bool field3151_F;

	private Type377_H field3152_A;

	private Type381_a field3153_A;

	private Type385_J field3154_A;

	public const float field3155_K = 4.6f;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field3100_A;
		}
		[CompilerGenerated]
		private set
		{
			field3100_A = value;
		}
	}

	public int ScrewCount => field3122_A.Count;

	public int NextScrew
	{
		get
		{
			if (State != Stage.Tighten || field3145_D >= 0)
			{
				return -1;
			}
			return field3146_d;
		}
	}

	public int Rounds
	{
		[CompilerGenerated]
		get
		{
			return field3101_b;
		}
		[CompilerGenerated]
		private set
		{
			field3101_b = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return field3102_C;
		}
		[CompilerGenerated]
		private set
		{
			field3102_C = value;
		}
	}

	public int Wrongs
	{
		[CompilerGenerated]
		get
		{
			return field3103_c;
		}
		[CompilerGenerated]
		private set
		{
			field3103_c = value;
		}
	}

	public bool Arrow
	{
		[CompilerGenerated]
		get
		{
			return field3104_A;
		}
		[CompilerGenerated]
		private set
		{
			field3104_A = value;
		}
	}

	public bool Badges
	{
		[CompilerGenerated]
		get
		{
			return field3105_a;
		}
		[CompilerGenerated]
		private set
		{
			field3105_a = value;
		}
	}

	public bool Gauge
	{
		[CompilerGenerated]
		get
		{
			return field3106_B;
		}
		[CompilerGenerated]
		private set
		{
			field3106_B = value;
		}
	}

	public bool Marks
	{
		[CompilerGenerated]
		get
		{
			return field3107_b;
		}
		[CompilerGenerated]
		private set
		{
			field3107_b = value;
		}
	}

	public bool Subtle
	{
		[CompilerGenerated]
		get
		{
			return field3108_C;
		}
		[CompilerGenerated]
		private set
		{
			field3108_C = value;
		}
	}

	public int CellCount => field3126_A.Length;

	public float Residue
	{
		get
		{
			if (field3126_A.Length != 0)
			{
				return (float)field3126_A.Count((float P_0) => P_0 > 0f) / (float)field3126_A.Length;
			}
			return 0f;
		}
	}

	public bool Wiping
	{
		[CompilerGenerated]
		get
		{
			return field3109_c;
		}
		[CompilerGenerated]
		private set
		{
			field3109_c = value;
		}
	}

	public bool Wiped
	{
		[CompilerGenerated]
		get
		{
			return field3110_D;
		}
		[CompilerGenerated]
		private set
		{
			field3110_D = value;
		}
	}

	public float Amount
	{
		[CompilerGenerated]
		get
		{
			return field3111_b;
		}
		[CompilerGenerated]
		private set
		{
			field3111_b = value;
		}
	}

	public float ZoneLo
	{
		[CompilerGenerated]
		get
		{
			return field3112_C;
		}
		[CompilerGenerated]
		private set
		{
			field3112_C = value;
		}
	}

	public float ZoneHi
	{
		[CompilerGenerated]
		get
		{
			return field3113_c;
		}
		[CompilerGenerated]
		private set
		{
			field3113_c = value;
		}
	}

	public bool Squeezing
	{
		[CompilerGenerated]
		get
		{
			return field3114_d;
		}
		[CompilerGenerated]
		private set
		{
			field3114_d = value;
		}
	}

	public Vector3 DieWorld => field3133_A;

	public Vector3 DieLeft => field3133_A - new Vector3(field3134_e * 0.85f, 0f, 0f);

	public Vector3 DieRight => field3133_A + new Vector3(field3134_e * 0.85f, 0f, 0f);

	public Vector3 DieEdge => field3133_A + new Vector3(field3134_e, 0f, 0f);

	public float Temperature
	{
		[CompilerGenerated]
		get
		{
			return field3115_D;
		}
		[CompilerGenerated]
		private set
		{
			field3115_D = value;
		}
	}

	public Type377_H Card => field3152_A;

	public Type385_J Guide => field3154_A;

	public float CleanScore
	{
		[CompilerGenerated]
		get
		{
			return field3116_d;
		}
		[CompilerGenerated]
		private set
		{
			field3116_d = value;
		}
	}

	public float AmountScore
	{
		[CompilerGenerated]
		get
		{
			return field3117_E;
		}
		[CompilerGenerated]
		private set
		{
			field3117_E = value;
		}
	}

	public override string StartTool => "obeng";

	private float ScrewRadius => Mathf.Max(Type976_p.IsMobile ? (Type1419_p.FingerSize * 0.6f) : 0f, Mathf.Max(34f, 0.007f * base.Ctx.Method640_C(field3123_A[0])));

	public Vector3 Method2748_A(int P_0)
	{
		return field3123_A[P_0];
	}

	public int Method2749_a(int P_0)
	{
		return field3125_A[P_0];
	}

	public bool Method2750_B(int P_0)
	{
		return field3124_A[P_0];
	}

	public float Method2769_b(int P_0)
	{
		return field3126_A[P_0];
	}

	public Vector3 Method2770_C(int P_0)
	{
		return field3128_A[P_0];
	}

	public override void Virtual_A()
	{
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		field3118_A = base.Ctx.Fault.Method1854_a("Sink");
		field3119_a = base.Ctx.Fault.Method1854_a("SinkMarks");
		field3120_B = base.Ctx.Fault.Method1854_a("CpuDie");
		for (int i = 0; i < 4; i++)
		{
			Node3D node3D = base.Ctx.Fault.Method1854_a("SinkScrew_" + i);
			if (node3D != null)
			{
				field3122_A.Add(node3D);
			}
		}
		if (field3118_A == null || field3120_B == null || field3122_A.Count < 2)
		{
			field3151_F = true;
			State = Stage.Test;
			field3147_E = 1;
			field3137_G = 0.2f;
			field3144_j = 1f;
			return;
		}
		foreach (Node3D item in field3122_A)
		{
			Transform3D transform3D = ((item.GetParent() is Node3D node3D2) ? node3D2.GlobalTransform : Transform3D.Identity) * base.Ctx.Fault.Method1876_a(item);
			field3123_A.Add(transform3D.Origin);
			field3124_A.Add(item: false);
			field3125_A.Add(2);
		}
		base.Ctx.Fault.Method1876_a(field3118_A);
		if (field3119_a != null)
		{
			base.Ctx.Fault.Method1876_a(field3119_a);
		}
		Arrow = type1099_G.PasteArrow;
		Badges = type1099_G.PasteBadges;
		Marks = type1099_G.PasteMarks;
		Subtle = type1099_G.PasteSubtle;
		Rounds = ((!type1099_G.PasteTwoPass) ? 1 : 2);
		float num = Mathf.Clamp(Method5662_B(type1099_G.PasteZone), 0.05f, 0.22f);
		ZoneLo = 0.5f - num;
		ZoneHi = 0.5f + num;
		field3141_I = Mathf.Clamp(Method5663_b(0.36f), 0.26f, 0.6f);
		if (Type385_J.Pending)
		{
			field3154_A = new Type385_J(this);
		}
		Gauge = type1099_G.PasteGauge || field3154_A != null;
		field3136_f = Mathf.Max(800f, base.Ctx.Method640_C(base.Ctx.Method643_A(field3118_A)));
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Lepas pendingin"), Type870_c.Method6855_b("Gosok pasta lama"), Type870_c.Method6855_b("Takar pasta baru"), Type870_c.Method6855_b("Kencangkan menurut nomor"));
		base.Ctx.Method679_D(null);
		base.Ctx.Hud.Method928_a(false);
		base.Ctx.Hud.Method929_B(false);
		Type86_g right = base.Ctx.Hands.Right;
		right.Method769_A("obeng");
		right.Method800_a();
		field3153_A = new Type381_a(this);
		base.Ctx.Hud.World.AddChild(field3153_A, forceReadableName: false, InternalMode.Disabled);
		State = Stage.Loosen;
		Method2798_A(base.Ctx.Method643_A(field3118_A), 0.075f, 430f);
		Method2803_b();
	}

	private void Method2798_A(Vector3 P_0, float P_1, float P_2)
	{
		base.Ctx.Scene.Method1412_A(P_0, Mathf.Clamp(P_2 / (P_1 * field3136_f), 1f, 4.6f), 4.6f);
	}

	private int Method2800_A(Func<int, bool> P_0)
	{
		int result = -1;
		float num = ScrewRadius;
		for (int i = 0; i < field3122_A.Count; i++)
		{
			if (P_0(i))
			{
				float num2 = base.Ctx.Method639_b(field3123_A[i]);
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	private void Method2801_A(int P_0, float P_1, float P_2 = 0f)
	{
		Node3D node3D = field3122_A[P_0];
		Transform3D transform3D = ((node3D.GetParent() is Node3D node3D2) ? node3D2.GlobalTransform : Transform3D.Identity) * base.Ctx.Fault.Method1876_a(node3D);
		node3D.GlobalTransform = new Transform3D(new Basis(Vector3.Up, P_2) * transform3D.Basis, transform3D.Origin + Vector3.Up * P_1);
	}

	private void Method2802_c(int P_0)
	{
		field3145_D = P_0;
		field3140_h = 0f;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method799_A(field3123_A[P_0]);
		right.Method802_A(0.002f);
		base.Ctx.Method664_A("screw_turn", -8f);
	}

	private void Method2803_b()
	{
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} keempat sekrup pendingin. Di bawah pelat tembaga itu ada chip dan {1} yang sudah kering.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("pasta termal"), Type1419_p.field13943_E)));
	}

	private void Method2804_A(float P_0)
	{
		if (field3145_D < 0)
		{
			if (base.Ctx.MouseDown)
			{
				int num = Method2800_A((int index2) => !field3124_A[index2]);
				if (num >= 0)
				{
					Method2802_c(num);
				}
			}
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Sekrup lepas: {0} dari {1}", BenchHud.Method874_A(field3124_A.Count((bool result) => result).ToString(), Type1419_p.field13943_E), field3122_A.Count));
			return;
		}
		field3140_h += P_0;
		float num2 = Mathf.Clamp(field3140_h / 0.42f, 0f, 1f);
		base.Ctx.Hands.Right.field902_c -= P_0 * 15f;
		Method2801_A(field3145_D, 0.0064000003f * Type1078_Z.Method10154_a(num2), (0f - field3140_h) * 20f);
		if (num2 < 1f)
		{
			return;
		}
		int index = field3145_D;
		field3145_D = -1;
		field3124_A[index] = true;
		field3125_A[index] = 0;
		field3122_A[index].Visible = false;
		base.Ctx.Method666_c("screw_turn");
		base.Ctx.Hands.Right.Method802_A(0f);
		base.Ctx.Hands.Right.Method800_a();
		base.Ctx.Method663_A("screw_done", -5f, 0.9f + 0.05f * (float)field3124_A.Count((bool result) => result));
		if (!field3124_A.All((bool result) => result))
		{
			return;
		}
		State = Stage.Lift;
		field3137_G = 0.95f;
		base.Ctx.Hud.Method884_A(0);
		base.Ctx.Hud.Method918_b(null);
		base.Ctx.Method663_A("tab_release", -6f);
		Node3D[] array = new Node3D[2] { field3118_A, field3119_a };
		foreach (Node3D node3D in array)
		{
			if (node3D == null)
			{
				continue;
			}
			Node3D field3265_A = node3D;
			Vector3 globalPosition = field3265_A.GlobalPosition;
			Tween tween = field3265_A.CreateTween();
			tween.TweenProperty(field3265_A, "global_position", globalPosition + Vector3.Up * 0.06f, 0.3499999940395355).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
			tween.TweenProperty(field3265_A, "global_position", globalPosition + new Vector3(0f, 0.12f, -0.3f), 0.4000000059604645).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
			tween.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field3265_A))
				{
					field3265_A.Visible = false;
				}
			}));
		}
		Method2805_C();
	}

	private void Method2805_C()
	{
		Aabb aabb = Type260_u.Method1930_C(field3120_B);
		field3133_A = new Vector3(aabb.GetCenter().X, aabb.End.Y, aabb.GetCenter().Z);
		field3134_e = Mathf.Max(0.004f, aabb.Size.X * 0.5f);
		field3135_F = Mathf.Max(0.004f, aabb.Size.Z * 0.5f);
		field3121_b = new Node3D
		{
			Name = "PasteStage"
		};
		AddChild(field3121_b, forceReadableName: false, InternalMode.Disabled);
		int num = 30;
		field3126_A = new float[num];
		field3127_a = new float[num];
		field3128_A = new Vector3[num];
		field3129_A = new MeshInstance3D[num];
		float num2 = 2f * field3134_e / 6f;
		float num3 = 2f * field3135_F / 5f;
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 6; j++)
			{
				int num4 = i * 6 + j;
				bool flag = base.Ctx.Rng.Method10158_A(0.3f);
				field3126_A[num4] = (field3127_a[num4] = (flag ? 2.6f : 1f));
				field3128_A[num4] = field3133_A + new Vector3(0f - field3134_e + ((float)j + 0.5f) * num2, 0.0002f, 0f - field3135_F + ((float)i + 0.5f) * num3);
				MeshInstance3D meshInstance3D = new MeshInstance3D
				{
					Mesh = new SphereMesh
					{
						Radius = 1f,
						Height = 2f,
						RadialSegments = 10,
						Rings = 5
					},
					Scale = new Vector3(num2 * base.Ctx.Rng.Method10157_A(0.62f, 0.78f), flag ? 0.0007f : 0.00045f, num3 * base.Ctx.Rng.Method10157_A(0.62f, 0.78f)),
					MaterialOverride = new StandardMaterial3D
					{
						AlbedoColor = (flag ? field3098_a : field3097_A).Darkened(base.Ctx.Rng.Method10157_A(0f, 0.12f)),
						Roughness = 0.95f,
						Transparency = BaseMaterial3D.TransparencyEnum.Alpha
					}
				};
				field3121_b.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
				meshInstance3D.GlobalPosition = field3128_A[num4];
				field3129_A[num4] = meshInstance3D;
			}
		}
	}

	private void Method2806_c()
	{
		State = Stage.Clean;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method769_A("kuas");
		right.Method800_a(Mathf.Max(0.004f, field3133_A.Y - base.Ctx.DeskY + 0.002f));
		Method2798_A(field3133_A, field3134_e * 2f, Type976_p.IsMobile ? 300f : 330f);
		field3152_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type377_H(this));
		base.Ctx.Method664_A("brush_loop", -40f);
		field3148_A = base.Ctx.MouseScreen;
		Method2807_D();
	}

	private void Method2807_D()
	{
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} dan gosok chip bolak-balik sampai mengilap. {1} perlu digosok lebih lama. Lalu tekan {2}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Kerak yang gelap"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("Sudah Bersih"), Type1419_p.field13943_E)));
	}

	private void Method2808_D(int P_0)
	{
		MeshInstance3D meshInstance3D = field3129_A[P_0];
		if (meshInstance3D != null && GodotObject.IsInstanceValid(meshInstance3D))
		{
			float num = field3126_A[P_0];
			meshInstance3D.Visible = num > 0f;
			if (meshInstance3D.MaterialOverride is StandardMaterial3D standardMaterial3D)
			{
				float weight = Mathf.Clamp(num / 0.45f, 0f, 1f);
				float a = (Subtle ? Mathf.Lerp(0.16f, 1f, weight) : Mathf.Lerp(0.6f, 1f, weight));
				Color albedoColor = standardMaterial3D.AlbedoColor;
				standardMaterial3D.AlbedoColor = new Color(albedoColor.R, albedoColor.G, albedoColor.B, a);
			}
		}
	}

	private void Method2809_a(float P_0)
	{
		Vector2 mouseScreen = base.Ctx.MouseScreen;
		float num = Mathf.Min(140f, mouseScreen.DistanceTo(field3148_A));
		field3148_A = mouseScreen;
		bool flag = base.Ctx.MouseDown && base.Ctx.Method639_b(field3133_A) < base.Ctx.Method640_C(field3133_A) * (field3134_e + field3135_F);
		Wiping = flag && num > 0.5f;
		base.Ctx.Method665_a("brush_loop", Wiping ? (-8) : (-40));
		base.Ctx.Hands.Right.Method802_A(flag ? 0.0015f : 0f);
		if (Wiping)
		{
			Wiped = true;
			float num2 = base.Ctx.Method640_C(field3133_A);
			float num3 = Mathf.Max(24f, num2 * Mathf.Min(field3134_e, field3135_F) * 0.36f) * (Type976_p.IsMobile ? 1.25f : 1f);
			bool flag2 = false;
			for (int i = 0; i < field3126_A.Length; i++)
			{
				if (!(field3126_A[i] <= 0f) && !(base.Ctx.Method639_b(field3128_A[i]) > num3))
				{
					field3126_A[i] = Mathf.Max(0f, field3126_A[i] - 0.0075f * num * Mathf.Clamp(base.Prop1006_L, 0.7f, 1.6f));
					Method2808_D(i);
					flag2 = true;
				}
			}
			if (flag2)
			{
				field3152_A?.Method2860_A();
			}
		}
		if (Marks && Wiped && Residue <= 0f)
		{
			Method2810_d();
		}
	}

	public void Method2810_d()
	{
		if (State != Stage.Clean)
		{
			return;
		}
		float residue = Residue;
		if (residue > 0.4f)
		{
			Method2823_A(Type870_c.Method6855_b("Masih banyak pasta lama"), field3133_A + Vector3.Up * 0.004f);
			return;
		}
		CleanScore = ((residue <= 0f) ? 1f : Mathf.Max(0.3f, 1f - 2f * residue));
		Wiping = false;
		base.Ctx.Method666_c("brush_loop");
		base.Ctx.Hands.Right.Method802_A(0f);
		base.Ctx.Method656_A((!(residue <= 0f)) ? ((residue < 0.12f) ? Hit.Good : Hit.Miss) : Hit.Perfect, field3133_A, (residue <= 0f) ? Type870_c.Method6855_b("MENGILAP!") : Type870_c.Method6855_b("MASIH ADA SISA"));
		if (residue > 0f)
		{
			for (int i = 0; i < field3126_A.Length; i++)
			{
				if (field3126_A[i] > 0f && field3129_A[i].MaterialOverride is StandardMaterial3D standardMaterial3D)
				{
					standardMaterial3D.AlbedoColor = new Color(standardMaterial3D.AlbedoColor.R, standardMaterial3D.AlbedoColor.G, standardMaterial3D.AlbedoColor.B);
				}
			}
		}
		base.Ctx.Hud.Method884_A(1);
		State = Stage.Lift;
		field3147_E = 1;
		field3137_G = 0.7f;
		field3152_A?.Method2860_A();
	}

	private void Method2811_E()
	{
		State = Stage.Dose;
		if (!field3149_E)
		{
			field3149_E = true;
			Method5658_b();
		}
		Type86_g right = base.Ctx.Hands.Right;
		right.Method769_A("rakit");
		right.Method800_a(Mathf.Max(0.006f, field3133_A.Y - base.Ctx.DeskY + 0.004f));
		field3130_A = new MeshInstance3D
		{
			Mesh = new SphereMesh
			{
				Radius = 1f,
				Height = 2f,
				RadialSegments = 16,
				Rings = 8
			},
			Visible = false,
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = field3099_B,
				Roughness = 0.35f
			}
		};
		field3121_b.AddChild(field3130_A, forceReadableName: false, InternalMode.Disabled);
		field3130_A.GlobalPosition = field3133_A + Vector3.Up * 0.0004f;
		field3152_A?.Method2860_A();
		Method2812_e();
	}

	private void Method2812_e()
	{
		base.Ctx.Hud.Method919_C(Gauge ? Type870_c.Method6859_A("{0} di tengah chip dan lepas saat jarum {1} di {2}. Pasta yang sudah keluar tidak bisa ditarik lagi. Lalu tekan {3}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PASTA"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("Pasang Pendingin"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0} di tengah chip. Takarannya {1}: tetesnya kira-kira {2}. Pasta yang sudah keluar tidak bisa ditarik lagi. Lalu tekan {3}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("seukuran kacang polong"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("sepertiga lebar chip"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Pasang Pendingin"), Type1419_p.field13943_E)));
	}

	public float Method2813_B(float P_0)
	{
		return Mathf.Min(field3134_e, field3135_F) * (0.1f + 0.44f * P_0);
	}

	private void Method2814_b(float P_0)
	{
		bool flag = base.Ctx.MouseDown && base.Ctx.Method639_b(field3133_A) < base.Ctx.Method640_C(field3133_A) * Mathf.Min(field3134_e, field3135_F) * 1.1f + 12f;
		float num = (Arrow ? (ZoneHi - 0.01f) : 1f);
		Squeezing = flag && Amount < num;
		base.Ctx.Hands.Right.Method802_A(flag ? 0.002f : 0f);
		if (Squeezing)
		{
			Amount = Mathf.Min(num, Amount + field3141_I * P_0);
			float num2 = Method2813_B(Amount);
			field3130_A.Visible = true;
			field3130_A.Scale = new Vector3(num2, num2 * 0.42f, num2);
			if (base.Ctx.Rng.Method10158_A(P_0 * 9f))
			{
				base.Ctx.Method663_A("ui_hover", -12f, 0.8f + 0.6f * Amount);
			}
			if (Gauge && !field3150_e && Amount >= ZoneLo)
			{
				field3150_e = true;
				base.Ctx.Method655_A(Type870_c.Method6855_b("PAS!"), Type1419_p.field13945_F, field3133_A + Vector3.Up * 0.006f, 30);
				base.Ctx.Method663_A("ui_tab", -6f);
			}
			field3152_A?.Method2860_A();
		}
	}

	public void Method2815_F()
	{
		if (State != Stage.Dose)
		{
			return;
		}
		if (Amount < 0.06f)
		{
			Method2823_A(Type870_c.Method6855_b("Belum ada pasta di chip"), field3133_A + Vector3.Up * 0.004f);
			return;
		}
		float num = ((Amount < ZoneLo) ? (ZoneLo - Amount) : ((Amount > ZoneHi) ? (Amount - ZoneHi) : 0f));
		AmountScore = ((num <= 0f) ? 1f : Mathf.Max(0.25f, 1f - num / 0.3f));
		Squeezing = false;
		base.Ctx.Hands.Right.Method802_A(0f);
		base.Ctx.Hud.Method884_A(2);
		base.Ctx.Hud.Method919_C(null);
		if (field3152_A != null && GodotObject.IsInstanceValid(field3152_A))
		{
			base.Ctx.Hud.Method897_A(field3152_A);
		}
		field3152_A = null;
		Node3D[] array = new Node3D[2] { field3118_A, field3119_a };
		foreach (Node3D node3D in array)
		{
			if (node3D != null)
			{
				node3D.Visible = true;
				base.Ctx.Fault.Method1877_B(node3D);
				node3D.Position += Vector3.Up * 0.09f;
				Type251_s.Method1832_A(node3D, 0.5f);
				base.Ctx.Method670_A(node3D, 0.5f);
			}
		}
		base.Ctx.Method663_A("device_place", -6f);
		Type86_g right = base.Ctx.Hands.Right;
		right.Method769_A("obeng");
		right.Method800_a();
		Type251_s.Method1832_A(right, 0.18f);
		State = Stage.Lower;
		field3142_i = 0f;
	}

	private void Method2816_C(float P_0)
	{
		float num = field3142_i;
		field3142_i += P_0;
		if (num < 0.5f && field3142_i >= 0.5f)
		{
			base.Ctx.Method663_A("part_snap", -3f, 0.85f);
			base.Ctx.Method657_a(0.06f);
			if (field3130_A != null)
			{
				field3130_A.Visible = false;
			}
			field3131_a = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(2f * field3134_e, 0.0003f, 2f * field3135_F)
				},
				MaterialOverride = new StandardMaterial3D
				{
					AlbedoColor = field3099_B,
					Roughness = 0.35f
				}
			};
			field3121_b.AddChild(field3131_a, forceReadableName: false, InternalMode.Disabled);
			field3131_a.GlobalPosition = field3133_A + Vector3.Up * 0.0005f;
			if (Amount > ZoneHi)
			{
				(float, float)[] array = new(float, float)[4]
				{
					(1f, 0.2f),
					(-1f, -0.3f),
					(0.3f, 1f),
					(-0.2f, -1f)
				};
				for (int i = 0; i < array.Length; i++)
				{
					(float, float) tuple = array[i];
					float item = tuple.Item1;
					float item2 = tuple.Item2;
					MeshInstance3D meshInstance3D = new MeshInstance3D
					{
						Mesh = new SphereMesh
						{
							Radius = 1f,
							Height = 2f,
							RadialSegments = 10,
							Rings = 5
						},
						Scale = Vector3.One * 0.0001f,
						MaterialOverride = new StandardMaterial3D
						{
							AlbedoColor = field3099_B,
							Roughness = 0.35f
						}
					};
					field3121_b.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
					meshInstance3D.GlobalPosition = field3133_A + new Vector3(item * field3134_e * 1.08f, -0.0002f, item2 * field3135_F * 1.08f);
					field3132_A.Add(meshInstance3D);
				}
			}
		}
		if (field3131_a != null && field3142_i >= 0.5f)
		{
			float num2 = Type1078_Z.Method10154_a(Mathf.Clamp((field3142_i - 0.5f) / 0.75f, 0f, 1f));
			float to = Mathf.Clamp(Amount / ZoneLo, 0.3f, 1f);
			float num3 = Mathf.Lerp(0.25f, to, num2);
			field3131_a.Scale = new Vector3(num3, 1f, num3);
			float num4 = Mathf.Clamp((Amount - ZoneHi) / 0.3f, 0f, 1f) * num2;
			foreach (MeshInstance3D item3 in field3132_A)
			{
				float num5 = Mathf.Min(field3134_e, field3135_F) * (0.1f + 0.3f * num4);
				item3.Scale = new Vector3(num5, num5 * 0.5f, num5);
			}
		}
		if (num < 1.25f && field3142_i >= 1.25f)
		{
			if (Amount < ZoneLo)
			{
				base.Ctx.Method656_A(Hit.Miss, field3133_A, Type870_c.Method6855_b("KURANG!"));
			}
			else if (Amount > ZoneHi)
			{
				base.Ctx.Method656_A(Hit.Miss, field3133_A, Type870_c.Method6855_b("MELUBER!"));
			}
			else
			{
				base.Ctx.Method656_A(Hit.Perfect, field3133_A, Type870_c.Method6855_b("RATA!"));
			}
			base.Ctx.Hud.Method919_C((Amount < ZoneLo) ? Type870_c.Method6859_A("Pastanya {0}: sudut chip tidak tertutup, di situ panasnya tidak tersalur.", BenchHud.Method874_A(Type870_c.Method6855_b("kurang"), Type1419_p.field13947_G)) : ((Amount > ZoneHi) ? Type870_c.Method6859_A("Pastanya {0}: meluber ke luar chip dan lapisannya terlalu tebal.", BenchHud.Method874_A(Type870_c.Method6855_b("kebanyakan"), Type1419_p.field13947_G)) : Type870_c.Method6859_A("Pastanya menutup chip sampai ke sudut, {0}.", BenchHud.Method874_A(Type870_c.Method6855_b("tipis dan rata"), Type1419_p.field13945_F))));
		}
		if (field3142_i < 2.1f)
		{
			return;
		}
		field3142_i = -1f;
		Node3D[] array2 = new Node3D[2] { field3118_A, field3119_a };
		foreach (Node3D node3D in array2)
		{
			if (node3D != null)
			{
				Type251_s.Method1832_A(node3D, 1f);
			}
		}
		Type251_s.Method1832_A(base.Ctx.Hands.Right, 1f);
		if (field3121_b != null)
		{
			field3121_b.Visible = false;
		}
		if (field3119_a != null)
		{
			field3119_a.Visible = true;
		}
		for (int j = 0; j < field3122_A.Count; j++)
		{
			field3122_A[j].Visible = true;
			Method2801_A(j, 0.004f);
		}
		State = Stage.Tighten;
		Round = 1;
		field3146_d = 0;
		Method2798_A(base.Ctx.Method643_A(field3118_A), 0.075f, 430f);
		Method2817_f();
		Method2818_G();
	}

	private void Method2817_f()
	{
		base.Ctx.Hud.Method919_C((Rounds > 1) ? Type870_c.Method6859_A("Kencangkan sekrup {0}: {1}, tiap sekrup berseberangan dengan yang sebelumnya. {2}: setengah dulu, baru sampai kencang.", BenchHud.Method874_A(Type870_c.Method6855_b("menurut nomornya"), Type1419_p.field13943_E), BenchHud.Method874_A("1 → 2 → 3 → 4", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Dua putaran"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("Kencangkan sekrup {0}: {1}, tiap sekrup berseberangan dengan yang sebelumnya, supaya pendingin menekan chip rata.", BenchHud.Method874_A(Type870_c.Method6855_b("menurut nomornya"), Type1419_p.field13943_E), BenchHud.Method874_A("1 → 2 → 3 → 4", Type1419_p.field13943_E)));
	}

	private void Method2818_G()
	{
		base.Ctx.Hud.Method918_b((Rounds > 1) ? Type870_c.Method6859_A("Putaran {0} dari {1}  ·  sekrup {2} dari {3}", Round, Rounds, BenchHud.Method874_A(field3146_d.ToString(), Type1419_p.field13943_E), field3122_A.Count) : Type870_c.Method6859_A("Sekrup kencang: {0} dari {1}", BenchHud.Method874_A(field3146_d.ToString(), Type1419_p.field13943_E), field3122_A.Count));
	}

	private void Method2819_g()
	{
		if (field3145_D >= 0)
		{
			return;
		}
		int field3267_A = ((Round < Rounds) ? 1 : 2);
		int num = Method2800_A((int P_0) => field3125_A[P_0] < field3267_A);
		if (num < 0)
		{
			return;
		}
		if (num != field3146_d)
		{
			Wrongs++;
			base.Ctx.Method656_A(Hit.Miss, field3123_A[num] + Vector3.Up * 0.004f, Type870_c.Method6855_b("URUTAN SALAH!"));
			base.Ctx.Method657_a(0.05f);
			if (Wrongs >= 3)
			{
				Arrow = true;
			}
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Sekrup yang salah urutan membuat pendingin {0}: satu sisi chip tertekan, sisi lain renggang. Sekarang giliran sekrup nomor {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("miring"), Type1419_p.field13947_G), BenchHud.Method874_A((field3146_d + 1).ToString(), Type1419_p.field13943_E)));
		}
		else
		{
			Method2802_c(num);
		}
	}

	private void Method2820_c(float P_0)
	{
		if (field3145_D < 0)
		{
			return;
		}
		field3140_h += P_0;
		float num = Mathf.Clamp(field3140_h / 0.42f, 0f, 1f);
		base.Ctx.Hands.Right.field902_c += P_0 * 15f;
		bool flag = Round >= Rounds;
		float num2 = ((field3125_A[field3145_D] == 0) ? 0.004f : 0.002f);
		float to = (flag ? 0f : 0.002f);
		Method2801_A(field3145_D, Mathf.Lerp(num2, to, Type1078_Z.Method10154_a(num)), field3140_h * 20f);
		if (!(num < 1f))
		{
			int num3 = field3145_D;
			field3145_D = -1;
			field3125_A[num3] = ((!flag) ? 1 : 2);
			if (flag)
			{
				base.Ctx.Fault.Method1877_B(field3122_A[num3]);
			}
			else
			{
				Method2801_A(num3, 0.002f);
			}
			base.Ctx.Method666_c("screw_turn");
			base.Ctx.Hands.Right.Method802_A(0f);
			base.Ctx.Hands.Right.Method800_a();
			base.Ctx.Method663_A("screw_done", -4f, 0.95f + 0.05f * (float)field3146_d);
			if (flag)
			{
				base.Ctx.Method660_A(field3123_A[num3], new Color("#FFF1C2"), 0.016f);
			}
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(12);
			}
			field3146_d++;
			if (field3146_d >= field3122_A.Count && Round < Rounds)
			{
				Round++;
				field3146_d = 0;
				base.Ctx.Method655_A(Type870_c.Method6855_b("Sekarang sampai kencang"), Type1419_p.field13943_E, base.Ctx.Method643_A(field3118_A) + Vector3.Up * 0.01f, 30);
			}
			Method2818_G();
			if (field3146_d >= field3122_A.Count)
			{
				Method2821_H();
			}
		}
	}

	private void Method2821_H()
	{
		float num = Mathf.Max(0.4f, 1f - 0.15f * (float)Wrongs);
		float num2 = 0.3f * CleanScore + 0.35f * AmountScore + 0.35f * num;
		field3144_j = Mathf.Clamp(num2 - ((field3154_A != null) ? 0f : Method5672_a(field3143_J, 0.1f)), 0.15f, 1f);
		Temperature = Mathf.Round(Mathf.Lerp(93f, 56f, Mathf.Clamp((num2 - 0.3f) / 0.7f, 0f, 1f)));
		field3154_A?.Method2926_a();
		base.Ctx.Hud.Method884_A(3);
		base.Ctx.Hud.Method918_b(null);
		State = Stage.Test;
		field3147_E = 0;
		field3137_G = 0.5f;
	}

	private void Method2822_D(float P_0)
	{
		field3137_G -= P_0;
		if (!(field3137_G > 0f))
		{
			if (field3147_E++ == 0 && !field3151_F)
			{
				Vector3 value = base.Ctx.Method643_A(field3118_A);
				bool flag = Temperature <= 65f;
				base.Ctx.Method656_A((!flag) ? ((Temperature <= 78f) ? Hit.Good : Hit.Miss) : Hit.Perfect, value, Type870_c.Method6859_A("{0}°C", Temperature));
				base.Ctx.Hud.Method919_C(flag ? Type870_c.Method6859_A("Tes beban: chip bertahan di {0}. Sebelumnya 97°C lalu mati sendiri.", BenchHud.Method874_A(Type870_c.Method6859_A("{0}°C", Temperature), Type1419_p.field13945_F)) : Type870_c.Method6859_A("Tes beban: chip masih {0}. Lebih baik dari 97°C, tapi pasta yang rata dan pendingin yang rapat memberi sekitar 56°C.", BenchHud.Method874_A(Type870_c.Method6859_A("{0}°C", Temperature), Type1419_p.field13950_h)));
				field3137_G = 1.5f;
			}
			else
			{
				State = Stage.Done;
				Method2824_h();
				Method5656_A(field3144_j);
			}
		}
	}

	private void Method2823_A(string P_0, Vector3 P_1)
	{
		if (!(field3139_H > 0f))
		{
			field3139_H = 0.7f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, P_1, 30);
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	private void Method2824_h()
	{
		if (field3153_A != null && GodotObject.IsInstanceValid(field3153_A))
		{
			field3153_A.QueueFree();
		}
		field3153_A = null;
		if (field3152_A != null && GodotObject.IsInstanceValid(field3152_A))
		{
			base.Ctx.Hud?.Method897_A(field3152_A);
		}
		field3152_A = null;
		if (field3151_F)
		{
			return;
		}
		Node3D[] array = new Node3D[2] { field3118_A, field3119_a };
		foreach (Node3D node3D in array)
		{
			if (node3D != null && GodotObject.IsInstanceValid(node3D))
			{
				Type251_s.Method1832_A(node3D, 1f);
				base.Ctx.Fault?.Method1877_B(node3D);
				node3D.Visible = true;
			}
		}
		foreach (Node3D item in field3122_A)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				base.Ctx.Fault?.Method1877_B(item);
				item.Visible = true;
			}
		}
		if (field3121_b != null && GodotObject.IsInstanceValid(field3121_b))
		{
			field3121_b.QueueFree();
		}
		field3121_b = null;
		base.Ctx.Scene?.Method1412_A(null);
		base.Ctx.Hud?.Method928_a(true);
		Type86_g type86_g = base.Ctx?.Hands?.Right;
		if (type86_g != null && GodotObject.IsInstanceValid(type86_g))
		{
			Type251_s.Method1832_A(type86_g, 1f);
			type86_g.Method802_A(0f);
			type86_g.Method769_A(base.Ctx.CurrentTool ?? "obeng");
			type86_g.Method800_a();
		}
	}

	public override void Virtual_A(string P_0)
	{
		if (!field3151_F)
		{
			Type86_g right = base.Ctx.Hands.Right;
			right.Method769_A(State switch
			{
				Stage.Clean => "kuas", 
				Stage.Dose => "rakit", 
				_ => "obeng", 
			});
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode })
		{
			if ((keycode == Key.Space || (ulong)(keycode - 4194309) <= 1uL) ? true : false)
			{
				if (State == Stage.Clean)
				{
					Method2810_d();
				}
				else if (State == Stage.Dose)
				{
					Method2815_F();
				}
			}
		}
		else if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed && State == Stage.Tighten)
		{
			Method2819_g();
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field3138_g += num;
		field3139_H -= num;
		switch (State)
		{
		case Stage.Loosen:
			Method2804_A(num);
			break;
		case Stage.Lift:
			field3137_G -= num;
			if (!(field3137_G > 0f))
			{
				if (field3147_E == 0)
				{
					Method2806_c();
				}
				else
				{
					Method2811_E();
				}
			}
			break;
		case Stage.Clean:
			Method2809_a(num);
			break;
		case Stage.Dose:
			Method2814_b(num);
			break;
		case Stage.Lower:
			Method2816_C(num);
			break;
		case Stage.Tighten:
			Method2820_c(num);
			break;
		case Stage.Test:
			Method2822_D(num);
			break;
		}
		field3154_A?.Method2924_A(num);
	}

	public override void Virtual_a()
	{
		field3154_A?.Method2927_B();
		base.Ctx?.Method666_c("screw_turn");
		base.Ctx?.Method666_c("brush_loop");
		if (!base.Finished)
		{
			Method2824_h();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(35)
		{
			new MethodInfo(Type371_a.field3165_A, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3166_a, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3167_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3168_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3169_C, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3170_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3171_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pixels", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3172_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "up", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "spin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3173_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3174_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3175_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3176_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3177_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3178_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3179_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3180_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3181_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3182_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3183_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3184_j, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "amount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3185_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3186_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3187_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3188_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3189_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3190_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3191_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3192_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3193_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3194_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3195_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type371_a.field3196_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3197_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type371_a.field3198_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type371_a.field3199_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type371_a.field3165_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2748_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type371_a.field3166_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method2749_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type371_a.field3167_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2750_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type371_a.field3168_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2769_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type371_a.field3169_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2770_C(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type371_a.field3170_c && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3171_D && P_1.Count == 3)
		{
			Method2798_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3172_d && P_1.Count == 3)
		{
			Method2801_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3173_E && P_1.Count == 1)
		{
			Method2802_c(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3174_e && P_1.Count == 0)
		{
			Method2803_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3175_F && P_1.Count == 1)
		{
			Method2804_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3176_f && P_1.Count == 0)
		{
			Method2805_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3177_G && P_1.Count == 0)
		{
			Method2806_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3178_g && P_1.Count == 0)
		{
			Method2807_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3179_H && P_1.Count == 1)
		{
			Method2808_D(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3180_h && P_1.Count == 1)
		{
			Method2809_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3181_I && P_1.Count == 0)
		{
			Method2810_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3182_i && P_1.Count == 0)
		{
			Method2811_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3183_J && P_1.Count == 0)
		{
			Method2812_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3184_j && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2813_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type371_a.field3185_K && P_1.Count == 1)
		{
			Method2814_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3186_k && P_1.Count == 0)
		{
			Method2815_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3187_L && P_1.Count == 1)
		{
			Method2816_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3188_l && P_1.Count == 0)
		{
			Method2817_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3189_M && P_1.Count == 0)
		{
			Method2818_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3190_m && P_1.Count == 0)
		{
			Method2819_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3191_N && P_1.Count == 1)
		{
			Method2820_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3192_n && P_1.Count == 0)
		{
			Method2821_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3193_O && P_1.Count == 1)
		{
			Method2822_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3194_o && P_1.Count == 2)
		{
			Method2823_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3195_P && P_1.Count == 0)
		{
			Method2824_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3196_p && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3197_Q && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3198_q && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type371_a.field3199_R && P_1.Count == 0)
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
		if (method == Type371_a.field3165_A)
		{
			return true;
		}
		if (method == Type371_a.field3166_a)
		{
			return true;
		}
		if (method == Type371_a.field3167_B)
		{
			return true;
		}
		if (method == Type371_a.field3168_b)
		{
			return true;
		}
		if (method == Type371_a.field3169_C)
		{
			return true;
		}
		if (method == Type371_a.field3170_c)
		{
			return true;
		}
		if (method == Type371_a.field3171_D)
		{
			return true;
		}
		if (method == Type371_a.field3172_d)
		{
			return true;
		}
		if (method == Type371_a.field3173_E)
		{
			return true;
		}
		if (method == Type371_a.field3174_e)
		{
			return true;
		}
		if (method == Type371_a.field3175_F)
		{
			return true;
		}
		if (method == Type371_a.field3176_f)
		{
			return true;
		}
		if (method == Type371_a.field3177_G)
		{
			return true;
		}
		if (method == Type371_a.field3178_g)
		{
			return true;
		}
		if (method == Type371_a.field3179_H)
		{
			return true;
		}
		if (method == Type371_a.field3180_h)
		{
			return true;
		}
		if (method == Type371_a.field3181_I)
		{
			return true;
		}
		if (method == Type371_a.field3182_i)
		{
			return true;
		}
		if (method == Type371_a.field3183_J)
		{
			return true;
		}
		if (method == Type371_a.field3184_j)
		{
			return true;
		}
		if (method == Type371_a.field3185_K)
		{
			return true;
		}
		if (method == Type371_a.field3186_k)
		{
			return true;
		}
		if (method == Type371_a.field3187_L)
		{
			return true;
		}
		if (method == Type371_a.field3188_l)
		{
			return true;
		}
		if (method == Type371_a.field3189_M)
		{
			return true;
		}
		if (method == Type371_a.field3190_m)
		{
			return true;
		}
		if (method == Type371_a.field3191_N)
		{
			return true;
		}
		if (method == Type371_a.field3192_n)
		{
			return true;
		}
		if (method == Type371_a.field3193_O)
		{
			return true;
		}
		if (method == Type371_a.field3194_o)
		{
			return true;
		}
		if (method == Type371_a.field3195_P)
		{
			return true;
		}
		if (method == Type371_a.field3196_p)
		{
			return true;
		}
		if (method == Type371_a.field3197_Q)
		{
			return true;
		}
		if (method == Type371_a.field3198_q)
		{
			return true;
		}
		if (method == Type371_a.field3199_R)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type372_B.field3200_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type372_B.field3203_b)
		{
			Rounds = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type372_B.field3204_C)
		{
			Round = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type372_B.field3205_c)
		{
			Wrongs = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type372_B.field3206_D)
		{
			Arrow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3207_d)
		{
			Badges = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3208_E)
		{
			Gauge = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3209_e)
		{
			Marks = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3210_F)
		{
			Subtle = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3213_g)
		{
			Wiping = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3214_H)
		{
			Wiped = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3215_h)
		{
			Amount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3216_I)
		{
			ZoneLo = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3217_i)
		{
			ZoneHi = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3218_J)
		{
			Squeezing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3223_l)
		{
			Temperature = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3225_m)
		{
			CleanScore = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3226_N)
		{
			AmountScore = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3229_o)
		{
			field3118_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type372_B.field3230_P)
		{
			field3119_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type372_B.field3231_p)
		{
			field3120_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type372_B.field3232_Q)
		{
			field3121_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type372_B.field3233_q)
		{
			field3126_A = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type372_B.field3234_R)
		{
			field3127_a = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type372_B.field3235_r)
		{
			field3128_A = VariantUtils.ConvertTo<Vector3[]>(in value);
			return true;
		}
		if (name == Type372_B.field3236_S)
		{
			field3129_A = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type372_B.field3237_s)
		{
			field3130_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type372_B.field3238_T)
		{
			field3131_a = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type372_B.field3239_t)
		{
			field3133_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type372_B.field3240_U)
		{
			field3134_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3241_u)
		{
			field3135_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3242_V)
		{
			field3136_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3243_v)
		{
			field3137_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3244_W)
		{
			field3138_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3245_w)
		{
			field3139_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3246_X)
		{
			field3140_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3247_x)
		{
			field3141_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3248_Y)
		{
			field3142_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3249_y)
		{
			field3143_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3250_Z)
		{
			field3144_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type372_B.field3251_z)
		{
			field3145_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type372_B.field3252_aA)
		{
			field3146_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type372_B.field3253_aa)
		{
			field3147_E = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type372_B.field3254_aB)
		{
			field3148_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type372_B.field3255_ab)
		{
			field3149_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3256_aC)
		{
			field3150_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3257_ac)
		{
			field3151_F = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type372_B.field3258_aD)
		{
			field3152_A = VariantUtils.ConvertTo<Type377_H>(in value);
			return true;
		}
		if (name == Type372_B.field3259_ad)
		{
			field3153_A = VariantUtils.ConvertTo<Type381_a>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type372_B.field3200_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type372_B.field3201_a)
		{
			from = ScrewCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type372_B.field3202_B)
		{
			from = NextScrew;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type372_B.field3203_b)
		{
			from = Rounds;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type372_B.field3204_C)
		{
			from = Round;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type372_B.field3205_c)
		{
			from = Wrongs;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type372_B.field3206_D)
		{
			from2 = Arrow;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3207_d)
		{
			from2 = Badges;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3208_E)
		{
			from2 = Gauge;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3209_e)
		{
			from2 = Marks;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3210_F)
		{
			from2 = Subtle;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3211_f)
		{
			from = CellCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from3;
		if (name == Type372_B.field3212_G)
		{
			from3 = Residue;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3213_g)
		{
			from2 = Wiping;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3214_H)
		{
			from2 = Wiped;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type372_B.field3215_h)
		{
			from3 = Amount;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3216_I)
		{
			from3 = ZoneLo;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3217_i)
		{
			from3 = ZoneHi;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3218_J)
		{
			from2 = Squeezing;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Vector3 from4;
		if (name == Type372_B.field3219_j)
		{
			from4 = DieWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type372_B.field3220_K)
		{
			from4 = DieLeft;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type372_B.field3221_k)
		{
			from4 = DieRight;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type372_B.field3222_L)
		{
			from4 = DieEdge;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type372_B.field3223_l)
		{
			from3 = Temperature;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3224_M)
		{
			value = VariantUtils.CreateFrom<Type377_H>(Card);
			return true;
		}
		if (name == Type372_B.field3225_m)
		{
			from3 = CleanScore;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3226_N)
		{
			from3 = AmountScore;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3227_n)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type372_B.field3228_O)
		{
			from3 = ScrewRadius;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type372_B.field3229_o)
		{
			value = VariantUtils.CreateFrom(in field3118_A);
			return true;
		}
		if (name == Type372_B.field3230_P)
		{
			value = VariantUtils.CreateFrom(in field3119_a);
			return true;
		}
		if (name == Type372_B.field3231_p)
		{
			value = VariantUtils.CreateFrom(in field3120_B);
			return true;
		}
		if (name == Type372_B.field3232_Q)
		{
			value = VariantUtils.CreateFrom(in field3121_b);
			return true;
		}
		if (name == Type372_B.field3233_q)
		{
			value = VariantUtils.CreateFrom(in field3126_A);
			return true;
		}
		if (name == Type372_B.field3234_R)
		{
			value = VariantUtils.CreateFrom(in field3127_a);
			return true;
		}
		if (name == Type372_B.field3235_r)
		{
			value = VariantUtils.CreateFrom(in field3128_A);
			return true;
		}
		if (name == Type372_B.field3236_S)
		{
			GodotObject[] array = field3129_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type372_B.field3237_s)
		{
			value = VariantUtils.CreateFrom(in field3130_A);
			return true;
		}
		if (name == Type372_B.field3238_T)
		{
			value = VariantUtils.CreateFrom(in field3131_a);
			return true;
		}
		if (name == Type372_B.field3239_t)
		{
			value = VariantUtils.CreateFrom(in field3133_A);
			return true;
		}
		if (name == Type372_B.field3240_U)
		{
			value = VariantUtils.CreateFrom(in field3134_e);
			return true;
		}
		if (name == Type372_B.field3241_u)
		{
			value = VariantUtils.CreateFrom(in field3135_F);
			return true;
		}
		if (name == Type372_B.field3242_V)
		{
			value = VariantUtils.CreateFrom(in field3136_f);
			return true;
		}
		if (name == Type372_B.field3243_v)
		{
			value = VariantUtils.CreateFrom(in field3137_G);
			return true;
		}
		if (name == Type372_B.field3244_W)
		{
			value = VariantUtils.CreateFrom(in field3138_g);
			return true;
		}
		if (name == Type372_B.field3245_w)
		{
			value = VariantUtils.CreateFrom(in field3139_H);
			return true;
		}
		if (name == Type372_B.field3246_X)
		{
			value = VariantUtils.CreateFrom(in field3140_h);
			return true;
		}
		if (name == Type372_B.field3247_x)
		{
			value = VariantUtils.CreateFrom(in field3141_I);
			return true;
		}
		if (name == Type372_B.field3248_Y)
		{
			value = VariantUtils.CreateFrom(in field3142_i);
			return true;
		}
		if (name == Type372_B.field3249_y)
		{
			value = VariantUtils.CreateFrom(in field3143_J);
			return true;
		}
		if (name == Type372_B.field3250_Z)
		{
			value = VariantUtils.CreateFrom(in field3144_j);
			return true;
		}
		if (name == Type372_B.field3251_z)
		{
			value = VariantUtils.CreateFrom(in field3145_D);
			return true;
		}
		if (name == Type372_B.field3252_aA)
		{
			value = VariantUtils.CreateFrom(in field3146_d);
			return true;
		}
		if (name == Type372_B.field3253_aa)
		{
			value = VariantUtils.CreateFrom(in field3147_E);
			return true;
		}
		if (name == Type372_B.field3254_aB)
		{
			value = VariantUtils.CreateFrom(in field3148_A);
			return true;
		}
		if (name == Type372_B.field3255_ab)
		{
			value = VariantUtils.CreateFrom(in field3149_E);
			return true;
		}
		if (name == Type372_B.field3256_aC)
		{
			value = VariantUtils.CreateFrom(in field3150_e);
			return true;
		}
		if (name == Type372_B.field3257_ac)
		{
			value = VariantUtils.CreateFrom(in field3151_F);
			return true;
		}
		if (name == Type372_B.field3258_aD)
		{
			value = VariantUtils.CreateFrom(in field3152_A);
			return true;
		}
		if (name == Type372_B.field3259_ad)
		{
			value = VariantUtils.CreateFrom(in field3153_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type372_B.field3200_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3201_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3202_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3203_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3204_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3205_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3206_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3207_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3208_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3209_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3210_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3211_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3212_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3213_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3214_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3215_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3216_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3217_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3218_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type372_B.field3219_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type372_B.field3220_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type372_B.field3221_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type372_B.field3222_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3223_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3224_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3225_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3226_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3229_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3230_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3231_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3232_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type372_B.field3233_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type372_B.field3234_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector3Array, Type372_B.field3235_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type372_B.field3236_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3237_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3238_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type372_B.field3239_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3240_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3241_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3242_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3243_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3244_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3245_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3246_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3247_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3248_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3249_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3250_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3251_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3252_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type372_B.field3253_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type372_B.field3254_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3255_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3256_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type372_B.field3257_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3258_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type372_B.field3259_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type372_B.field3227_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type372_B.field3228_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type372_B.field3200_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type372_B.field3203_b, Variant.From<int>(Rounds));
		P_0.AddProperty(Type372_B.field3204_C, Variant.From<int>(Round));
		P_0.AddProperty(Type372_B.field3205_c, Variant.From<int>(Wrongs));
		P_0.AddProperty(Type372_B.field3206_D, Variant.From<bool>(Arrow));
		P_0.AddProperty(Type372_B.field3207_d, Variant.From<bool>(Badges));
		P_0.AddProperty(Type372_B.field3208_E, Variant.From<bool>(Gauge));
		P_0.AddProperty(Type372_B.field3209_e, Variant.From<bool>(Marks));
		P_0.AddProperty(Type372_B.field3210_F, Variant.From<bool>(Subtle));
		P_0.AddProperty(Type372_B.field3213_g, Variant.From<bool>(Wiping));
		P_0.AddProperty(Type372_B.field3214_H, Variant.From<bool>(Wiped));
		P_0.AddProperty(Type372_B.field3215_h, Variant.From<float>(Amount));
		P_0.AddProperty(Type372_B.field3216_I, Variant.From<float>(ZoneLo));
		P_0.AddProperty(Type372_B.field3217_i, Variant.From<float>(ZoneHi));
		P_0.AddProperty(Type372_B.field3218_J, Variant.From<bool>(Squeezing));
		P_0.AddProperty(Type372_B.field3223_l, Variant.From<float>(Temperature));
		P_0.AddProperty(Type372_B.field3225_m, Variant.From<float>(CleanScore));
		P_0.AddProperty(Type372_B.field3226_N, Variant.From<float>(AmountScore));
		P_0.AddProperty(Type372_B.field3229_o, Variant.From(in field3118_A));
		P_0.AddProperty(Type372_B.field3230_P, Variant.From(in field3119_a));
		P_0.AddProperty(Type372_B.field3231_p, Variant.From(in field3120_B));
		P_0.AddProperty(Type372_B.field3232_Q, Variant.From(in field3121_b));
		P_0.AddProperty(Type372_B.field3233_q, Variant.From(in field3126_A));
		P_0.AddProperty(Type372_B.field3234_R, Variant.From(in field3127_a));
		P_0.AddProperty(Type372_B.field3235_r, Variant.From(in field3128_A));
		StringName field3236_S = Type372_B.field3236_S;
		GodotObject[] array = field3129_A;
		P_0.AddProperty(field3236_S, Variant.CreateFrom(array));
		P_0.AddProperty(Type372_B.field3237_s, Variant.From(in field3130_A));
		P_0.AddProperty(Type372_B.field3238_T, Variant.From(in field3131_a));
		P_0.AddProperty(Type372_B.field3239_t, Variant.From(in field3133_A));
		P_0.AddProperty(Type372_B.field3240_U, Variant.From(in field3134_e));
		P_0.AddProperty(Type372_B.field3241_u, Variant.From(in field3135_F));
		P_0.AddProperty(Type372_B.field3242_V, Variant.From(in field3136_f));
		P_0.AddProperty(Type372_B.field3243_v, Variant.From(in field3137_G));
		P_0.AddProperty(Type372_B.field3244_W, Variant.From(in field3138_g));
		P_0.AddProperty(Type372_B.field3245_w, Variant.From(in field3139_H));
		P_0.AddProperty(Type372_B.field3246_X, Variant.From(in field3140_h));
		P_0.AddProperty(Type372_B.field3247_x, Variant.From(in field3141_I));
		P_0.AddProperty(Type372_B.field3248_Y, Variant.From(in field3142_i));
		P_0.AddProperty(Type372_B.field3249_y, Variant.From(in field3143_J));
		P_0.AddProperty(Type372_B.field3250_Z, Variant.From(in field3144_j));
		P_0.AddProperty(Type372_B.field3251_z, Variant.From(in field3145_D));
		P_0.AddProperty(Type372_B.field3252_aA, Variant.From(in field3146_d));
		P_0.AddProperty(Type372_B.field3253_aa, Variant.From(in field3147_E));
		P_0.AddProperty(Type372_B.field3254_aB, Variant.From(in field3148_A));
		P_0.AddProperty(Type372_B.field3255_ab, Variant.From(in field3149_E));
		P_0.AddProperty(Type372_B.field3256_aC, Variant.From(in field3150_e));
		P_0.AddProperty(Type372_B.field3257_ac, Variant.From(in field3151_F));
		P_0.AddProperty(Type372_B.field3258_aD, Variant.From(in field3152_A));
		P_0.AddProperty(Type372_B.field3259_ad, Variant.From(in field3153_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type372_B.field3200_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type372_B.field3203_b, out var value2))
		{
			Rounds = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type372_B.field3204_C, out var value3))
		{
			Round = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type372_B.field3205_c, out var value4))
		{
			Wrongs = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type372_B.field3206_D, out var value5))
		{
			Arrow = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3207_d, out var value6))
		{
			Badges = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3208_E, out var value7))
		{
			Gauge = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3209_e, out var value8))
		{
			Marks = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3210_F, out var value9))
		{
			Subtle = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3213_g, out var value10))
		{
			Wiping = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3214_H, out var value11))
		{
			Wiped = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3215_h, out var value12))
		{
			Amount = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3216_I, out var value13))
		{
			ZoneLo = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3217_i, out var value14))
		{
			ZoneHi = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3218_J, out var value15))
		{
			Squeezing = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3223_l, out var value16))
		{
			Temperature = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3225_m, out var value17))
		{
			CleanScore = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3226_N, out var value18))
		{
			AmountScore = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3229_o, out var value19))
		{
			field3118_A = value19.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3230_P, out var value20))
		{
			field3119_a = value20.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3231_p, out var value21))
		{
			field3120_B = value21.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3232_Q, out var value22))
		{
			field3121_b = value22.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3233_q, out var value23))
		{
			field3126_A = value23.As<float[]>();
		}
		if (P_0.TryGetProperty(Type372_B.field3234_R, out var value24))
		{
			field3127_a = value24.As<float[]>();
		}
		if (P_0.TryGetProperty(Type372_B.field3235_r, out var value25))
		{
			field3128_A = value25.As<Vector3[]>();
		}
		if (P_0.TryGetProperty(Type372_B.field3236_S, out var value26))
		{
			field3129_A = value26.AsGodotObjectArray<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3237_s, out var value27))
		{
			field3130_A = value27.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3238_T, out var value28))
		{
			field3131_a = value28.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type372_B.field3239_t, out var value29))
		{
			field3133_A = value29.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type372_B.field3240_U, out var value30))
		{
			field3134_e = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3241_u, out var value31))
		{
			field3135_F = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3242_V, out var value32))
		{
			field3136_f = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3243_v, out var value33))
		{
			field3137_G = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3244_W, out var value34))
		{
			field3138_g = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3245_w, out var value35))
		{
			field3139_H = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3246_X, out var value36))
		{
			field3140_h = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3247_x, out var value37))
		{
			field3141_I = value37.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3248_Y, out var value38))
		{
			field3142_i = value38.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3249_y, out var value39))
		{
			field3143_J = value39.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3250_Z, out var value40))
		{
			field3144_j = value40.As<float>();
		}
		if (P_0.TryGetProperty(Type372_B.field3251_z, out var value41))
		{
			field3145_D = value41.As<int>();
		}
		if (P_0.TryGetProperty(Type372_B.field3252_aA, out var value42))
		{
			field3146_d = value42.As<int>();
		}
		if (P_0.TryGetProperty(Type372_B.field3253_aa, out var value43))
		{
			field3147_E = value43.As<int>();
		}
		if (P_0.TryGetProperty(Type372_B.field3254_aB, out var value44))
		{
			field3148_A = value44.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type372_B.field3255_ab, out var value45))
		{
			field3149_E = value45.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3256_aC, out var value46))
		{
			field3150_e = value46.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3257_ac, out var value47))
		{
			field3151_F = value47.As<bool>();
		}
		if (P_0.TryGetProperty(Type372_B.field3258_aD, out var value48))
		{
			field3152_A = value48.As<Type377_H>();
		}
		if (P_0.TryGetProperty(Type372_B.field3259_ad, out var value49))
		{
			field3153_A = value49.As<Type381_a>();
		}
	}

	[CompilerGenerated]
	private bool Method2839_d(int P_0)
	{
		return !field3124_A[P_0];
	}
}
