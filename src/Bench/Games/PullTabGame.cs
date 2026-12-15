using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_F;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_f;

[Type730_o(StepKind.PullTab)]
[ScriptPath("res://src/Bench/Games/PullTabGame.cs")]
public class PullTabGame : MiniGame
{
	private enum Stage
	{
		Play,
		Finale
	}

	public class Type482_a : Type733_A
	{
		public static readonly StringName field4191_A = "Begin";

		public static readonly StringName field4192_a = "SetupDevice";

		public static readonly StringName field4193_B = "BuildRibbon";

		public static readonly StringName field4194_b = "BuildHud";

		public static readonly StringName field4195_C = "ApplyKeys";

		public static readonly StringName field4196_c = "FollowKeysSetting";

		public static readonly StringName field4197_D = "OnInput";

		public static readonly StringName field4198_d = "LetterOf";

		public static readonly StringName field4199_E = "TryGrip";

		public static readonly StringName field4200_e = "Ungrip";

		public static readonly StringName field4201_F = "OnToolChanged";

		public static readonly StringName field4202_f = "Tick";

		public static readonly StringName field4203_G = "UpdateTension";

		public static readonly StringName field4204_g = "GlueEvent";

		public static readonly StringName field4205_H = "Snap";

		public static readonly StringName field4206_h = "RespawnTab";

		public static readonly StringName field4207_I = "SettleTab";

		public static readonly StringName field4208_i = "NewSequence";

		public static readonly StringName field4209_J = "RestartSequence";

		public static readonly StringName field4210_j = "PauseSequence";

		public static readonly StringName field4211_K = "UpdateQte";

		public static readonly StringName field4212_k = "PressKey";

		public static readonly StringName field4213_L = "HitKey";

		public static readonly StringName field4214_l = "MissKey";

		public static readonly StringName field4215_M = "SkipKey";

		public static readonly StringName field4216_m = "Wiggle";

		public static readonly StringName field4217_N = "GaugeTop";

		public static readonly StringName field4218_n = "UpdateHud";

		public static readonly StringName field4219_O = "BeginFinale";

		public static readonly StringName field4220_o = "TickFinale";

		public static readonly StringName field4221_P = "_Process";

		public static readonly StringName field4222_p = "PoseBattery";

		public static readonly StringName field4223_Q = "AnchorDev";

		public static readonly StringName field4224_q = "PoseTab";

		public static readonly StringName field4225_R = "FloorAt";

		public static readonly StringName field4226_r = "DrawRibbon";

		public static readonly StringName field4227_S = "End";
	}

	public class Type483_B : Type734_a
	{
		public static readonly StringName field4228_A = "Tension";

		public static readonly StringName field4229_a = "Progress";

		public static readonly StringName field4230_B = "StableFrom";

		public static readonly StringName field4231_b = "StableTo";

		public static readonly StringName field4232_C = "Gripped";

		public static readonly StringName field4233_c = "CanGrip";

		public static readonly StringName field4234_D = "GrabPoint";

		public static readonly StringName field4235_d = "Snaps";

		public static readonly StringName field4236_E = "Misses";

		public static readonly StringName field4237_e = "Skipped";

		public static readonly StringName field4238_F = "LateKeyCounts";

		public static readonly StringName field4239_f = "KeysEnabled";

		public static readonly StringName field4240_G = "Hits";

		public static readonly StringName field4241_g = "Combo";

		public static readonly StringName field4242_H = "BestCombo";

		public static readonly StringName field4243_h = "ActiveKey";

		public static readonly StringName field4244_I = "KeyTimeToHit";

		public static readonly StringName field4245_i = "KeysRunning";

		public static readonly StringName field4246_J = "KeySerial";

		public static readonly StringName field4247_j = "Releasing";

		public static readonly StringName field4248_K = "Gauge";

		public static readonly StringName field4249_k = "KeyStrip";

		public static readonly StringName field4250_L = "Hand";

		public static readonly StringName field4251_l = "SnapTime";

		public static readonly StringName field4252_M = "GrabHeight";

		public static readonly StringName field4253_m = "KeysWanted";

		public static readonly StringName field4254_N = "GripRadiusPx";

		public static readonly StringName field4255_n = "_stage";

		public static readonly StringName field4256_O = "_ready";

		public static readonly StringName field4257_o = "_gripped";

		public static readonly StringName field4258_P = "_forced";

		public static readonly StringName field4259_p = "_batGone";

		public static readonly StringName field4260_Q = "_tabGone";

		public static readonly StringName field4261_q = "_warned";

		public static readonly StringName field4262_R = "_usedForced";

		public static readonly StringName field4263_r = "_keysOn";

		public static readonly StringName field4264_S = "_keysTold";

		public static readonly StringName field4265_s = "_lateCounts";

		public static readonly StringName field4266_T = "_keys";

		public static readonly StringName field4267_t = "_tab";

		public static readonly StringName field4268_U = "_battery";

		public static readonly StringName field4269_u = "_space";

		public static readonly StringName field4270_V = "_marker";

		public static readonly StringName field4271_v = "_tabRest";

		public static readonly StringName field4272_W = "_batRest";

		public static readonly StringName field4273_w = "_spaceXf";

		public static readonly StringName field4274_X = "_spaceInv";

		public static readonly StringName field4275_x = "_grabLocal";

		public static readonly StringName field4276_Y = "_backLocal";

		public static readonly StringName field4277_y = "_restGrab";

		public static readonly StringName field4278_Z = "_anchorNear";

		public static readonly StringName field4279_z = "_anchorFar";

		public static readonly StringName field4280_aA = "_batPivot";

		public static readonly StringName field4281_aa = "_batFront";

		public static readonly StringName field4282_aB = "_grabDev";

		public static readonly StringName field4283_ab = "_lastGrabDev";

		public static readonly StringName field4284_aC = "_offset";

		public static readonly StringName field4285_ac = "_tabWidth";

		public static readonly StringName field4286_aD = "_frameTop";

		public static readonly StringName field4287_ad = "_edgeZ";

		public static readonly StringName field4288_aE = "_batEdgeZ";

		public static readonly StringName field4289_ae = "_tension";

		public static readonly StringName field4290_aF = "_progress";

		public static readonly StringName field4291_af = "_progressShown";

		public static readonly StringName field4292_aG = "_stableTo";

		public static readonly StringName field4293_ag = "_strain";

		public static readonly StringName field4294_aH = "_spike";

		public static readonly StringName field4295_ah = "_pull";

		public static readonly StringName field4296_aI = "_range";

		public static readonly StringName field4297_ai = "_attach";

		public static readonly StringName field4298_aJ = "_recoil";

		public static readonly StringName field4299_aj = "_respawn";

		public static readonly StringName field4300_aK = "_gripTime";

		public static readonly StringName field4301_ak = "_evt";

		public static readonly StringName field4302_aL = "_ph1";

		public static readonly StringName field4303_al = "_ph2";

		public static readonly StringName field4304_aM = "_kendorTime";

		public static readonly StringName field4305_am = "_tegangTime";

		public static readonly StringName field4306_aN = "_greenTime";

		public static readonly StringName field4307_an = "_time";

		public static readonly StringName field4308_aO = "_warnGap";

		public static readonly StringName field4309_ao = "_slackHint";

		public static readonly StringName field4310_aP = "_dustGap";

		public static readonly StringName field4311_ap = "_beat";

		public static readonly StringName field4312_aQ = "_lead";

		public static readonly StringName field4313_aq = "_late";

		public static readonly StringName field4314_aR = "_perfectWin";

		public static readonly StringName field4315_ar = "_goodWin";

		public static readonly StringName field4316_aS = "_seqClock";

		public static readonly StringName field4317_as = "_toHit";

		public static readonly StringName field4318_aT = "_tilt";

		public static readonly StringName field4319_at = "_tiltKick";

		public static readonly StringName field4320_aU = "_wigAmp";

		public static readonly StringName field4321_au = "_wigT";

		public static readonly StringName field4322_aV = "_finT";

		public static readonly StringName field4323_av = "_final";

		public static readonly StringName field4324_aW = "_retract";

		public static readonly StringName field4325_aw = "_tiltAtRelease";

		public static readonly StringName field4326_aX = "_batLift";

		public static readonly StringName field4327_ax = "_snaps";

		public static readonly StringName field4328_aY = "_misses";

		public static readonly StringName field4329_ay = "_skipped";

		public static readonly StringName field4330_aZ = "_hits";

		public static readonly StringName field4331_az = "_combo";

		public static readonly StringName field4332_BA = "_bestCombo";

		public static readonly StringName field4333_Ba = "_active";

		public static readonly StringName field4334_BB = "_seqHits";

		public static readonly StringName field4335_Bb = "_keySerial";

		public static readonly StringName field4336_BC = "_finStep";

		public static readonly StringName field4337_Bc = "_lastPct";

		public static readonly StringName field4338_BD = "_seq";

		public static readonly StringName field4339_Bd = "_gripScreen";

		public static readonly StringName field4340_BE = "_gauge";

		public static readonly StringName field4341_Be = "_alarm";

		public static readonly StringName field4342_BF = "_strip";

		public static readonly StringName field4343_Bf = "_timing";

		public static readonly StringName field4344_BG = "_hint";

		public static readonly StringName field4345_Bg = "_ribbon";

		public static readonly StringName field4346_BH = "_ribbonMesh";

		public static readonly StringName field4347_Bh = "_ribbonMat";

		public static readonly StringName field4348_BI = "_litter";

		public static readonly StringName field4349_Bi = "_tabTween";
	}

	public class Type484_b : Type735_B
	{
	}

	private const float field4072_A = 0.2f;

	private const float field4073_a = 0.42f;

	private const float field4074_B = 35f;

	private const float field4075_b = 0.024f;

	private const float field4076_C = 0.3f;

	private const float field4077_c = 0.15f;

	private const int field4078_A = 4;

	private const float field4079_D = 300f;

	private const float field4080_d = 13f;

	private const float field4081_E = 0.8f;

	private const float field4082_e = 0.5f;

	private const float field4083_F = 0.55f;

	private const float field4084_f = 0.15f;

	private const float field4085_G = 0.3f;

	private static readonly string[] field4086_A = new string[4] { "W", "A", "S", "D" };

	private static readonly Color field4087_A = new Color("#ECE8DD");

	private static readonly Color field4088_a = new Color("#D9D2BF");

	private static readonly Color field4089_B = new Color("#E8604A");

	public static string[] field4090_a;

	private Stage field4091_A;

	private bool field4092_A;

	private bool field4093_a;

	private bool field4094_B;

	private bool field4095_b;

	private bool field4096_C;

	private bool field4097_c;

	private bool field4098_D;

	private bool field4099_d;

	private bool field4100_E;

	private bool field4101_e;

	private bool field4102_F = true;

	private Node3D field4103_A;

	private Node3D field4104_a;

	private Node3D field4105_B;

	private Node3D field4106_b;

	private Transform3D field4107_A;

	private Transform3D field4108_a;

	private Transform3D field4109_B;

	private Transform3D field4110_b;

	private Vector3 field4111_A;

	private Vector3 field4112_a;

	private Vector3 field4113_B;

	private Vector3 field4114_b;

	private Vector3 field4115_C;

	private Vector3 field4116_c;

	private Vector3 field4117_D;

	private Vector3 field4118_d;

	private Vector3 field4119_E;

	private Vector3 field4120_e;

	private float field4121_g = 0.013f;

	private float field4122_H = 0.008f;

	private float field4123_h = 0.0826f;

	private float field4124_I = 0.0436f;

	private float field4125_i;

	private float field4126_J;

	private float field4127_j;

	private float field4128_K;

	private float field4129_k;

	private float field4130_L;

	private float field4131_l;

	private float field4132_M = 300f;

	private float field4133_m;

	private float field4134_N;

	private float field4135_n;

	private float field4136_O;

	private float field4137_o;

	private float field4138_P;

	private float field4139_p;

	private float field4140_Q;

	private float field4141_q;

	private float field4142_R;

	private float field4143_r;

	private float field4144_S;

	private float field4145_s;

	private float field4146_T;

	private float field4147_t;

	private float field4148_U;

	private float field4149_u;

	private float field4150_V;

	private float field4151_v;

	private float field4152_W;

	private float field4153_w;

	private float field4154_X;

	private float field4155_x;

	private float field4156_Y;

	private float field4157_y;

	private float field4158_Z;

	private float field4159_z = 0.6f;

	private float field4160_aA;

	private float field4161_aa;

	private float field4162_aB;

	private int field4163_a;

	private int field4164_B;

	private int field4165_b;

	private int field4166_C;

	private int field4167_c;

	private int field4168_D;

	private int field4169_d = -1;

	private int field4170_E;

	private int field4171_e;

	private int field4172_F;

	private int field4173_f = -1;

	private string[] field4174_B = Array.Empty<string>();

	private bool[] field4175_A = Array.Empty<bool>();

	private Vector2 field4176_A;

	private Type238_R field4177_A;

	private Type485_e field4178_A;

	private Type226_a field4179_A;

	private Type489_F field4180_A;

	private Type493_f field4181_A;

	private MeshInstance3D field4182_A;

	private ImmediateMesh field4183_A;

	private StandardMaterial3D field4184_A;

	private Node3D field4185_C;

	private Tween field4186_A;

	private static readonly Vector3 field4187_F = new Vector3(0.05f, 0.016f, -0.012f);

	public float Tension => field4125_i;

	public float Progress => field4126_J;

	public float StableFrom => 0.2f;

	public float StableTo => field4128_K;

	public bool Gripped => field4093_a;

	public bool CanGrip
	{
		get
		{
			if (field4091_A == Stage.Play && !field4093_a && field4135_n <= 0f && field4134_N <= 0f && field4092_A)
			{
				return base.Ctx?.ToolOk ?? false;
			}
			return false;
		}
	}

	public Vector3 GrabPoint => field4109_B * field4113_B;

	public int Snaps => field4163_a;

	public int Misses => field4164_B;

	public int Skipped => field4165_b;

	public bool LateKeyCounts => field4101_e;

	public bool KeysEnabled => field4102_F;

	public int Hits => field4166_C;

	public int Combo => field4167_c;

	public int BestCombo => field4168_D;

	public string ActiveKey
	{
		get
		{
			if (!field4093_a || field4169_d < 0 || field4169_d >= field4174_B.Length || field4175_A[field4169_d])
			{
				return null;
			}
			return field4174_B[field4169_d];
		}
	}

	public float KeyTimeToHit => field4153_w;

	public bool KeysRunning
	{
		get
		{
			if (field4093_a)
			{
				return field4099_d;
			}
			return false;
		}
	}

	public int KeySerial => field4171_e;

	public bool Releasing => field4091_A == Stage.Finale;

	public Control Gauge
	{
		get
		{
			if (!GodotObject.IsInstanceValid(field4177_A))
			{
				return null;
			}
			return field4177_A;
		}
	}

	public Control KeyStrip
	{
		get
		{
			if (!GodotObject.IsInstanceValid(field4179_A))
			{
				return null;
			}
			return field4179_A;
		}
	}

	private Type86_g Hand => base.Ctx.Hands.Right;

	private float SnapTime => 1f * base.Prop1006_L + 0.2f * (float)field4163_a;

	private float GrabHeight => base.Ctx.Method628_a(GrabPoint).Y;

	private bool KeysWanted
	{
		get
		{
			if (!field4101_e)
			{
				return Type841_x.Settings?.PullTabKeys ?? true;
			}
			return true;
		}
	}

	private float GripRadiusPx => Mathf.Max(96f, 0.036f * base.Ctx.Method640_C(GrabPoint)) * Mathf.Min(base.Prop1006_L, 1.5f);

	public override void Virtual_A()
	{
		field4101_e = Type841_x.Sim?.LateKeyCounts ?? false;
		field4102_F = KeysWanted;
		field4128_K = Mathf.Min(0.86f, 0.2f + Method5662_B(0.42f));
		field4147_t = 0.95f / base.SpeedMul;
		field4148_U = field4147_t * 0.62f;
		field4150_V = Mathf.Min(0.085f * base.Prop1006_L, field4148_U * 0.45f);
		field4151_v = Mathf.Min(0.19f * base.Prop1006_L, field4148_U - 0.03f);
		field4149_u = Mathf.Min(field4151_v, field4147_t - field4148_U - 0.03f);
		field4138_P = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
		field4139_p = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
		field4137_o = base.Ctx.Rng.Method10157_A(3f, 4.4f) / base.SpeedMul;
		Method3585_b();
		Method3586_C();
		Method3587_c();
		Method3603_a(0.7f);
		base.Ctx.Method664_A("tape_stretch_loop", -60f);
		Hand.Method800_a(GrabHeight + 0.003f);
		base.Ctx.Method658_A(base.Ctx.Method629_A(base.Ctx.Method628_a(GrabPoint).X + 0.02f, 0.15f));
		field4106_b = base.Ctx.Method650_A(GrabPoint + Vector3.Up * 0.0008f, 0.0095f);
		if (field4103_A != null)
		{
			base.Ctx.Method647_A(field4103_A, true);
		}
		field4092_A = true;
		Method3613_C(0f);
	}

	private void Method3585_b()
	{
		field4103_A = base.Ctx.Method641_b("PullTab");
		field4104_a = base.Ctx.Method641_b("Battery_Swollen");
		field4105_B = (field4103_A?.GetParent() as Node3D) ?? (field4104_a?.GetParent() as Node3D) ?? base.Ctx.DeviceRoot;
		field4109_B = ((field4105_B != null) ? field4105_B.GlobalTransform : new Transform3D(Basis.Identity, base.Ctx.Method630_B("device")));
		field4110_b = field4109_B.AffineInverse();
		if (field4103_A != null)
		{
			field4107_A = base.Ctx.Fault.Method1876_a(field4103_A);
			field4103_A.Transform = field4107_A;
			field4103_A.Visible = true;
			Aabb aabb = Type260_u.Method1929_b(field4103_A);
			float x = aabb.Position.X + aabb.Size.X * 0.5f;
			field4111_A = new Vector3(x, aabb.End.Y - 0.0012f, aabb.End.Z - 0.0045f);
			field4112_a = new Vector3(x, aabb.Position.Y + 0.0006f, aabb.Position.Z + 0.0025f);
			field4121_g = Mathf.Clamp(aabb.Size.X, 0.006f, 0.02f);
		}
		else
		{
			field4107_A = new Transform3D(Basis.Identity, new Vector3(0.01f, 0.003f, 0.043f));
			field4111_A = new Vector3(0f, 0.007f, 0.024f);
			field4112_a = new Vector3(0f, 0.0005f, -0.0045f);
		}
		field4113_B = field4107_A * field4111_A;
		field4114_b = field4107_A * field4112_a;
		field4115_C = field4114_b + new Vector3(0f, 0f, -0.05f);
		if (field4104_a != null)
		{
			field4108_a = base.Ctx.Fault.Method1876_a(field4104_a);
			field4104_a.Transform = field4108_a;
			field4104_a.Visible = true;
			Aabb aabb2 = Type260_u.Method1929_b(field4104_a);
			float x2 = aabb2.Position.X + aabb2.Size.X * 0.5f;
			field4116_c = field4108_a * new Vector3(x2, aabb2.Position.Y, aabb2.Position.Z);
			field4117_D = field4108_a * new Vector3(x2, aabb2.Position.Y + aabb2.Size.Y * 0.6f, aabb2.End.Z);
			field4124_I = field4117_D.Z;
			field4115_C = new Vector3(field4114_b.X, field4114_b.Y, Mathf.Lerp(field4116_c.Z, field4117_D.Z, 0.22f));
		}
		else
		{
			field4117_D = field4114_b + new Vector3(0f, 0.006f, 0.004f);
		}
		Node3D node3D = base.Ctx.Method641_b("Chassis");
		if (node3D != null)
		{
			Aabb aabb3 = Type260_u.Method1929_b(node3D);
			Transform3D transform = node3D.Transform;
			field4122_H = (transform * new Vector3(0f, aabb3.End.Y, 0f)).Y;
			field4123_h = (transform * new Vector3(0f, 0f, aabb3.End.Z)).Z;
		}
	}

	private void Method3586_C()
	{
		field4183_A = new ImmediateMesh();
		field4184_A = new StandardMaterial3D
		{
			AlbedoColor = field4087_A,
			Roughness = 0.5f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
		field4182_A = new MeshInstance3D
		{
			Name = "Adhesive",
			Mesh = field4183_A,
			MaterialOverride = field4184_A,
			Visible = false
		};
		AddChild(field4182_A, forceReadableName: false, InternalMode.Disabled);
		field4185_C = new Node3D
		{
			Name = "Litter"
		};
		AddChild(field4185_C, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method3587_c()
	{
		field4177_A = new Type238_R();
		field4177_A.Method1775_A(0f, 0.2f, Type1419_p.field13943_E, Type870_c.Method6855_b("KENDOR"));
		field4177_A.Method1775_A(0.2f, field4128_K, Type1419_p.field13945_F, Type870_c.Method6855_b("STABIL"), Type870_c.Method6855_b("(zona aman)"));
		field4177_A.Method1775_A(field4128_K, 1f, Type1419_p.field13947_G, Type870_c.Method6855_b("TEGANG"), Type870_c.Method6855_b("(risiko putus!)"));
		field4178_A = new Type485_e
		{
			field4350_A = field4177_A,
			field4351_A = (0.2f + field4128_K) * 0.5f,
			field4352_a = field4128_K
		};
		field4177_A.AddChild(field4178_A, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14083_A(field4178_A);
		base.Ctx.Hud.Method896_A(HudSlot.Side, field4177_A);
		field4179_A = new Type226_a
		{
			field1959_A = Type976_p.IsMobile,
			field1960_a = !Type976_p.IsMobile
		};
		field4180_A = new Type489_F
		{
			field4367_B = field4179_A.field1957_A,
			field4368_b = field4150_V / field4148_U
		};
		field4179_A.AddChild(field4180_A, forceReadableName: false, InternalMode.Disabled);
		field4179_A.Ring.Closing = -1f;
		base.Ctx.Hud.Method896_A(Type976_p.IsMobile ? HudSlot.Note : HudSlot.Bottom, field4179_A);
		Method3589_D();
		field4181_A = new Type493_f();
		base.Ctx.Hud.Method899_A(field4181_A, () => GrabPoint, new Vector2(0f, 58f));
		field4181_A.Method3680_A(Type870_c.Method6855_b("Tahan LMB di pull-tab"), Type493_f.Arrow.Up);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Jika jarum masuk area {0}, kendorkan tarikan mouse sejenak agar karet tidak putus!", BenchHud.Method874_A(Type870_c.Method6855_b("MERAH"), Type1419_p.field13947_G)));
	}

	private void Method3589_D()
	{
		field4179_A.Visible = field4102_F;
		if (Type976_p.IsMobile)
		{
			base.Ctx.Hud.Method928_a(!field4102_F);
		}
		if (!field4102_F || !field4101_e)
		{
			string text = Type870_c.Method6855_b(base.Step?.Instruction ?? "").Split('\n')[0];
			base.Ctx.Hud.Method882_B(field4102_F ? Type870_c.Method6859_A("{0}\nBonus: tekan tombol yang menyala.", text) : text);
		}
	}

	private void Method3590_d()
	{
		if (field4102_F != KeysWanted)
		{
			field4102_F = !field4102_F;
			Method3605_h();
			field4099_d = false;
			field4142_R = 0f;
			if (field4102_F && field4093_a)
			{
				Method3604_H();
			}
			Method3589_D();
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (field4091_A != Stage.Play)
		{
			return;
		}
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed)
		{
			Method3594_E();
		}
		else if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey)
		{
			string text = Method3592_A(inputEventKey);
			if (text != null)
			{
				Method3607_a(text);
			}
		}
	}

	private static string Method3592_A(InputEventKey P_0)
	{
		Key key = ((P_0.Keycode != Key.None) ? P_0.Keycode : P_0.PhysicalKeycode);
		if (key <= Key.D)
		{
			if (key == Key.A)
			{
				goto IL_0067;
			}
			if (key == Key.D)
			{
				goto IL_0077;
			}
			goto IL_007f;
		}
		if (key != Key.S)
		{
			if (key != Key.W)
			{
				Key num = key - 4194319;
				if ((ulong)num > 3uL)
				{
					goto IL_007f;
				}
				switch (num)
				{
				case (Key)1L:
					break;
				case Key.None:
					goto IL_0067;
				case (Key)3L:
					goto IL_006f;
				case (Key)2L:
					goto IL_0077;
				default:
					goto IL_007f;
				}
			}
			return "W";
		}
		goto IL_006f;
		IL_007f:
		return null;
		IL_0077:
		return "D";
		IL_0067:
		return "A";
		IL_006f:
		return "S";
	}

	private void Method3594_E()
	{
		if (field4093_a || field4135_n > 0f || field4134_N > 0f)
		{
			return;
		}
		if (base.Ctx.Method639_b(GrabPoint) > GripRadiusPx)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Jepit ujung pull-tab dulu"), Type1419_p.field13950_h, GrabPoint, 28);
			base.Ctx.Method663_A("ui_error", -12f);
			if (field4106_b != null)
			{
				field4106_b.Visible = true;
			}
			return;
		}
		field4186_A?.Kill();
		if (field4103_A != null)
		{
			field4103_A.Scale = field4107_A.Basis.Scale;
		}
		field4093_a = true;
		field4133_m = 0f;
		field4131_l = 0f;
		field4120_e = Vector3.Zero;
		field4176_A = base.Ctx.MouseScreen;
		float num = base.Ctx.Hud.Size.Y - 28f - field4176_A.Y;
		field4132_M = Mathf.Clamp(num / 1.12f, 150f, 300f);
		field4118_d = (field4119_E = field4113_B + new Vector3(0f, 0.0035f, 0f));
		Hand.field900_b = 0.035f;
		Hand.Method799_A(field4109_B * field4118_d);
		base.Ctx.Method663_A("part_pick", -6f);
		if (field4103_A != null)
		{
			base.Ctx.Method647_A(field4103_A, false);
		}
		if (field4106_b != null)
		{
			field4106_b.Visible = false;
		}
		field4181_A.Method3681_A();
		field4140_Q = 0f;
		field4141_q = 0f;
		Method3604_H();
	}

	private void Method3595_e()
	{
		if (field4093_a)
		{
			field4093_a = false;
			field4134_N = 1f;
			field4119_E = field4118_d;
			field4129_k = 0f;
			field4130_L = 0f;
			Hand.field900_b = 0.065f;
			Hand.field901_C = 1f;
			Hand.Method800_a(GrabHeight + 0.003f);
			Method3605_h();
		}
	}

	public override void Virtual_A(string P_0)
	{
		if (P_0 != base.Step.Tool)
		{
			Method3595_e();
		}
		else if (!field4093_a && field4091_A == Stage.Play)
		{
			Hand.Method800_a(GrabHeight + 0.003f);
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field4143_r += num;
		if (field4091_A == Stage.Finale)
		{
			Method3615_c(num);
			return;
		}
		Method3590_d();
		if (field4135_n > 0f)
		{
			field4135_n -= num;
			if (field4135_n <= 0f)
			{
				Method3601_G();
			}
		}
		if (field4134_N > 0f)
		{
			field4134_N = Mathf.Max(0f, field4134_N - num / 0.16f);
			if (field4134_N <= 0f)
			{
				Method3602_g();
			}
		}
		if (field4093_a && (!base.Ctx.MouseDown || !base.Ctx.ToolOk))
		{
			Method3595_e();
		}
		Method3598_A(num);
		if (field4091_A == Stage.Play)
		{
			Method3606_B(num);
			Method3613_C(num);
		}
	}

	private void Method3598_A(float P_0)
	{
		float to = 0f;
		if (field4093_a)
		{
			field4136_O += P_0;
			field4133_m = Mathf.Min(1f, field4133_m + P_0 / 0.14f);
			field4131_l = ((field4133_m < 1f) ? 0f : (Mathf.Max(0f, base.Ctx.MouseScreen.Y - field4176_A.Y) / field4132_M));
			float grabHeight = GrabHeight;
			Vector3 vector = field4110_b.Basis * (base.Ctx.Method637_A(base.Ctx.MouseScreen, grabHeight) - base.Ctx.Method637_A(field4176_A, grabHeight));
			float num = ((field4133_m < 1f) ? 0f : (Mathf.Clamp(vector.Z, 0f, 0.2f) * 0.5f));
			float x = (Mathf.Clamp(vector.X * 0.4f, -0.02f, 0.02f) + num * 0.55f) * Mathf.SmoothStep(0f, 0.008f, num);
			float y = 0.0035f + 0.0045f * Mathf.SmoothStep(0f, 0.02f, num);
			field4120_e = field4120_e.Lerp(new Vector3(x, y, num), Type1078_Z.Method10151_A(30f, P_0));
			field4118_d = field4113_B + field4120_e;
			Hand.Method799_A(field4109_B * field4118_d);
			field4130_L *= Mathf.Exp((0f - P_0) / 0.8f);
			float num2 = base.SpeedMul / Mathf.Sqrt(base.Prop1006_L);
			float num3 = (0.034f * Mathf.Sin(field4136_O * 1.9f * num2 + field4138_P) + 0.022f * Mathf.Sin(field4136_O * 3.3f * num2 + field4139_p)) * Mathf.Clamp(field4131_l * 5f, 0f, 1f);
			to = Mathf.Clamp(field4131_l - 0.3f * field4126_J + num3 + field4130_L, 0f, 1.15f);
			if (field4125_i > 0.16000001f)
			{
				field4137_o -= P_0;
				if (field4137_o <= 0f)
				{
					Method3599_F();
					field4137_o = base.Ctx.Rng.Method10157_A(3.4f, 5.6f) / base.SpeedMul;
				}
			}
		}
		field4125_i = Mathf.Lerp(field4125_i, to, Type1078_Z.Method10151_A(field4093_a ? 9f : 16f, P_0));
		if (!field4093_a)
		{
			field4129_k = Mathf.Max(0f, field4129_k - P_0 * 3f);
			field4097_c = false;
			return;
		}
		if (field4125_i >= field4128_K)
		{
			float value = (field4125_i - field4128_K) / Mathf.Max(0.05f, 1f - field4128_K);
			field4129_k += P_0 * (1f + 1.2f * Mathf.Clamp(value, 0f, 1.5f));
			if (!field4097_c && field4129_k > SnapTime * 0.3f)
			{
				field4097_c = true;
				base.Ctx.Hud.Method922_A(Type870_c.Method6855_b("AWAS PUTUS!"), Type1419_p.field13947_G, Method3612_I(), 34);
				if (field4144_S <= 0f)
				{
					base.Ctx.Method663_A("timer_warning", -9f);
					field4144_S = 1.2f;
				}
				Type1419_p.Method14090_a(field4177_A, 7f);
			}
			if (field4129_k >= SnapTime)
			{
				Method3600_f();
				return;
			}
		}
		else
		{
			field4129_k = Mathf.Max(0f, field4129_k - P_0 * 1.6f);
			if (field4129_k < SnapTime * 0.15f)
			{
				field4097_c = false;
			}
			if (field4125_i >= 0.2f)
			{
				float num4 = (field4125_i - 0.2f) / (field4128_K - 0.2f);
				field4126_J += 0.024f * (0.6f + 0.8f * num4) * P_0;
				field4146_T -= P_0;
				if (field4146_T <= 0f)
				{
					field4146_T = 0.33f;
					base.Ctx.Method662_A(field4109_B * field4117_D, 2, new Color(0.93f, 0.9f, 0.82f, 0.85f), field4109_B.Basis.Z);
				}
			}
		}
		field4144_S -= P_0;
		if (field4126_J >= 1f)
		{
			Method3614_A(false);
		}
	}

	private void Method3599_F()
	{
		Vector3 vector = field4109_B * field4117_D;
		float num = 1f / Mathf.Sqrt(base.Prop1006_L);
		if (base.Ctx.Rng.Method10158_A(0.62f))
		{
			field4130_L += base.Ctx.Rng.Method10157_A(0.15f, 0.22f) * num;
			base.Ctx.Method655_A(Type870_c.Method6855_b("Lem membandel!"), Type1419_p.field13950_h, vector, 28);
			base.Ctx.Method663_A("pry_click", -9f, 0.7f);
			base.Ctx.Method657_a(0.1f);
			Method3611_b(0.6f);
		}
		else
		{
			field4130_L -= base.Ctx.Rng.Method10157_A(0.11f, 0.16f) * num;
			field4126_J += 0.012f;
			base.Ctx.Method655_A(Type870_c.Method6855_b("Lem mulai lepas!"), new Color("#8FCB3A"), vector, 28);
			base.Ctx.Method663_A("pry_click", -10f, 1.25f);
			base.Ctx.Method662_A(vector, 6, new Color(0.93f, 0.9f, 0.82f, 0.9f), field4109_B.Basis.Z);
			Method3611_b(0.9f);
		}
	}

	private void Method3600_f()
	{
		field4163_a++;
		field4126_J = Mathf.Max(0f, field4126_J - 0.15f);
		field4167_c = 0;
		base.Ctx.Hud.Method916_a(0);
		Vector3 tip = Hand.Tip;
		base.Ctx.Method656_A(Hit.Miss, field4109_B * field4117_D + Vector3.Up * 0.004f, Type870_c.Method6855_b("PUTUS!"));
		base.Ctx.Method663_A("tab_snap");
		base.Ctx.Method657_a(0.6f);
		base.Ctx.Method662_A((field4109_B * Method3618_i()).Lerp(tip, 0.55f), 14, new Color(0.95f, 0.92f, 0.85f, 0.95f));
		Type1419_p.Method14090_a(field4177_A, 12f, 0.35f);
		if (field4103_A != null && field4103_A.Duplicate() is Node3D node3D)
		{
			field4185_C.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			node3D.GlobalTransform = field4103_A.GlobalTransform;
			Type260_u.Method1926_a(node3D, null);
			Vector3 vector = base.Ctx.Method629_A(base.Ctx.Method628_a(tip).X + 0.03f + 0.012f * (float)field4163_a, Mathf.Min(0.2f, base.Ctx.Method628_a(tip).Z + 0.035f), 0.0015f);
			base.Ctx.Method668_A(node3D, vector, 0.42f, 0.03f, 0.4f);
		}
		if (field4103_A != null)
		{
			field4103_A.Visible = false;
			field4103_A.Transform = field4107_A;
		}
		field4182_A.Visible = false;
		field4093_a = false;
		field4134_N = 0f;
		field4129_k = 0f;
		field4130_L = 0f;
		field4125_i = 0f;
		field4097_c = false;
		Hand.field900_b = 0.065f;
		Hand.field901_C = 1f;
		Hand.Method800_a(GrabHeight + 0.003f);
		Method3605_h();
		if (field4163_a >= 4)
		{
			Method3614_A(true);
		}
		else
		{
			field4135_n = 0.9f;
		}
	}

	private void Method3601_G()
	{
		field4135_n = 0f;
		if (field4103_A != null)
		{
			field4103_A.Transform = field4107_A;
			field4103_A.Visible = true;
			field4186_A?.Kill();
			Vector3 scale = field4107_A.Basis.Scale;
			field4103_A.Scale = scale * 0.35f;
			field4186_A = field4103_A.CreateTween();
			field4186_A.TweenProperty(field4103_A, "scale", scale, 0.25999999046325684).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
			base.Ctx.Method647_A(field4103_A, true);
		}
		if (field4106_b != null)
		{
			field4106_b.Visible = true;
		}
		base.Ctx.Method655_A(Type870_c.Method6855_b("Tab baru terpasang"), Type1419_p.field13956_k, GrabPoint, 26);
		base.Ctx.Method663_A("part_snap", -10f, 1.2f);
		field4181_A.Method3680_A(Type870_c.Method6855_b("Tahan LMB di pull-tab"), Type493_f.Arrow.Up);
	}

	private void Method3602_g()
	{
		field4182_A.Visible = false;
		if (field4103_A != null && !field4096_C)
		{
			field4103_A.Transform = field4107_A;
			base.Ctx.Method647_A(field4103_A, true);
		}
		if (field4106_b != null)
		{
			field4106_b.Visible = true;
		}
		field4181_A.Method3680_A(Type870_c.Method6855_b("Tahan LMB di pull-tab"), Type493_f.Arrow.Up);
	}

	private void Method3603_a(float P_0)
	{
		string[] array2;
		if (!field4098_D)
		{
			string[] array = field4090_a;
			if (array != null && array.Length > 0)
			{
				array2 = (string[])field4090_a.Clone();
				goto IL_004c;
			}
		}
		List<string> list = new List<string>(field4086_A);
		base.Ctx.Rng.Method10161_A(list);
		array2 = list.ToArray();
		goto IL_004c;
		IL_004c:
		field4098_D = true;
		field4174_B = array2;
		field4175_A = new bool[array2.Length];
		field4170_E = 0;
		field4169_d = -1;
		field4152_W = 0f - P_0;
		field4179_A.Method1715_A(array2);
		field4180_A.field4364_A = null;
	}

	private void Method3604_H()
	{
		Array.Clear(field4175_A, 0, field4175_A.Length);
		field4170_E = 0;
		field4169_d = -1;
		field4152_W = -0.3f;
		field4099_d = false;
		field4142_R = 0f;
		field4179_A.Method1717_A();
		field4180_A.field4364_A = null;
	}

	private void Method3605_h()
	{
		field4169_d = -1;
		field4179_A.Method1717_A();
		field4180_A.field4364_A = null;
	}

	private void Method3606_B(float P_0)
	{
		field4153_w = 0f;
		if (!field4093_a || !field4102_F)
		{
			return;
		}
		if (!field4099_d)
		{
			field4142_R = ((field4125_i >= 0.2f && field4125_i < field4128_K) ? (field4142_R + P_0) : 0f);
			if (field4142_R < 0.8f)
			{
				return;
			}
			field4099_d = true;
			if (!field4100_E)
			{
				field4100_E = true;
				Rect2 globalRect = field4179_A.GetGlobalRect();
				Vector2 vector = (Type976_p.IsMobile ? new Vector2(globalRect.GetCenter().X, globalRect.End.Y + 64f) : new Vector2(globalRect.GetCenter().X, globalRect.Position.Y - 30f));
				string text = ((!field4101_e) ? (Type976_p.IsMobile ? Type870_c.Method6855_b("Bonus: ketuk tombol yang menyala!") : Type870_c.Method6855_b("Bonus: tekan tombol yang menyala!")) : (Type976_p.IsMobile ? Type870_c.Method6855_b("Ketuk tombol yang menyala!") : Type870_c.Method6855_b("Tekan tombol yang menyala!")));
				base.Ctx.Hud.Method922_A(text, Type1419_p.field13943_E, vector, 30);
			}
		}
		field4152_W += P_0;
		if (field4152_W < 0f)
		{
			return;
		}
		int num = Mathf.FloorToInt(field4152_W / field4147_t);
		if (num >= field4174_B.Length)
		{
			Method3603_a(field4147_t * 0.9f);
			Type1419_p.Method14089_A(field4179_A, 1.03f, 0.18f);
			return;
		}
		if (field4175_A[num])
		{
			field4180_A.field4364_A = null;
			return;
		}
		if (field4169_d != num)
		{
			field4169_d = num;
			field4171_e++;
			field4179_A.Method1716_A(num, Type1454_t.State.Active);
			base.Ctx.Method663_A("timer_tick", -15f, 1f + 0.06f * (float)num);
		}
		float num2 = field4152_W - (float)num * field4147_t;
		field4153_w = field4148_U - num2;
		field4180_A.field4364_A = field4179_A.Keys[num];
		field4180_A.field4365_A = Mathf.Clamp(field4153_w / field4148_U, 0f, 1f);
		field4180_A.field4366_a = Mathf.Clamp((0f - field4153_w) / Mathf.Max(0.01f, field4149_u), 0f, 1f);
		if (num2 > field4148_U + field4149_u)
		{
			if (field4101_e)
			{
				Method3609_A(num, Type870_c.Method6855_b("TELAT!"));
			}
			else
			{
				Method3610_A(num);
			}
		}
	}

	private void Method3607_a(string P_0)
	{
		if (!field4102_F)
		{
			return;
		}
		if (!field4093_a)
		{
			if (CanGrip && field4145_s <= 0f)
			{
				base.Ctx.Method655_A(Type870_c.Method6855_b("Jepit pull-tab dulu"), Type1419_p.field13950_h, GrabPoint, 26);
				field4145_s = 1.5f;
			}
			return;
		}
		int num = field4169_d;
		if (num >= 0 && num < field4174_B.Length && !field4175_A[num] && !(field4152_W < (float)num * field4147_t))
		{
			if (field4174_B[num] != P_0)
			{
				Method3609_A(num, Type870_c.Method6855_b("SALAH TOMBOL!"));
				return;
			}
			float num2 = Mathf.Abs(field4153_w);
			Method3608_A(num, (!(num2 <= field4150_V)) ? ((num2 <= field4151_v) ? Hit.Good : Hit.Ok) : Hit.Perfect);
		}
	}

	private void Method3608_A(int P_0, Hit P_1)
	{
		field4175_A[P_0] = true;
		field4170_E++;
		field4166_C++;
		field4167_c++;
		field4168_D = Mathf.Max(field4168_D, field4167_c);
		field4179_A.Method1716_A(P_0, Type1454_t.State.Hit);
		field4180_A.Method3661_A(P_1 == Hit.Perfect);
		field4180_A.field4364_A = null;
		base.Ctx.Method656_A(P_1);
		base.Ctx.Hud.Method916_a(field4167_c);
		bool flag = field4125_i >= 0.2f;
		if (flag)
		{
			field4126_J += P_1 switch
			{
				Hit.Good => 0.013f, 
				Hit.Perfect => 0.018f, 
				_ => 0.008f, 
			} * (1f + 0.03f * (float)Mathf.Min(field4167_c, 10));
			Method3611_b((P_1 == Hit.Perfect) ? 1f : 0.7f);
			base.Ctx.Method662_A(field4109_B * field4117_D, (P_1 == Hit.Perfect) ? 7 : 4, new Color(0.93f, 0.9f, 0.82f, 0.9f), field4109_B.Basis.Z);
			base.Ctx.Hands.Left.Method804_B(0.004f, 0.14f);
		}
		else if (field4145_s <= 0f)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Kendor! Tarik lagi"), Type1419_p.field13943_E, Hand.Tip, 28);
			field4145_s = 1.2f;
		}
		if (field4170_E == field4174_B.Length)
		{
			if (field4179_A.field1959_A)
			{
				Type1419_p.Method14089_A(field4179_A, 1.06f, 0.2f);
			}
			else
			{
				field4179_A.Ring.Method1750_A();
			}
			if (flag)
			{
				field4126_J += 0.015f;
				Method3611_b(1.5f);
				base.Ctx.Method660_A(field4109_B * field4117_D + Vector3.Up * 0.004f, new Color("#FFF1C2"), 0.03f);
			}
		}
		if (field4126_J >= 1f)
		{
			Method3614_A(false);
		}
	}

	private void Method3609_A(int P_0, string P_1)
	{
		field4175_A[P_0] = true;
		field4164_B++;
		field4167_c = 0;
		field4179_A.Method1716_A(P_0, Type1454_t.State.Miss);
		field4180_A.field4364_A = null;
		field4130_L += 0.2f / Mathf.Sqrt(base.Prop1006_L);
		base.Ctx.Method656_A(Hit.Miss, null, P_1);
		base.Ctx.Hud.Method916_a(0);
	}

	private void Method3610_A(int P_0)
	{
		field4175_A[P_0] = true;
		field4165_b++;
		field4179_A.Method1716_A(P_0, Type1454_t.State.Idle);
		field4180_A.field4364_A = null;
		if (field4167_c != 0)
		{
			field4167_c = 0;
			base.Ctx.Hud.Method916_a(0);
		}
	}

	private void Method3611_b(float P_0)
	{
		field4156_Y = Mathf.Max(field4156_Y, Mathf.DegToRad(1.3f) * P_0);
		field4157_y = 0f;
		field4155_x = Mathf.Max(field4155_x, Mathf.DegToRad(0.9f) * P_0);
	}

	private Vector2 Method3612_I()
	{
		Rect2 globalRect = field4177_A.GetGlobalRect();
		return new Vector2(globalRect.GetCenter().X, globalRect.Position.Y - 16f);
	}

	private void Method3613_C(float P_0)
	{
		field4145_s -= P_0;
		field4177_A.Value = field4125_i;
		field4178_A.Strain = Mathf.Clamp(field4129_k / SnapTime, 0f, 1f);
		int num = Mathf.Clamp(Mathf.FloorToInt(field4126_J * 100f + 0.001f), 0, 100);
		if (num != field4173_f)
		{
			field4173_f = num;
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Status Lem: {0}% Terlepas", num));
		}
		field4179_A.Modulate = new Color(1f, 1f, 1f, Mathf.MoveToward(field4179_A.Modulate.A, (field4093_a && field4099_d) ? 1f : 0.55f, P_0 * 4f));
		float num2 = Mathf.Clamp(field4125_i, 0f, 1f);
		base.Ctx.Method665_a("tape_stretch_loop", (field4093_a && num2 > 0.04f) ? Mathf.Lerp(-26f, -5f, num2) : (-60f), Mathf.Lerp(0.8f, 1.35f, num2));
		Hand.field901_C = (field4093_a ? (1f + 2.6f * Mathf.Clamp(field4129_k / SnapTime, 0f, 1f) + 0.6f * num2) : 1f);
		if (field4093_a)
		{
			field4140_Q = ((field4125_i < 0.2f) ? (field4140_Q + P_0) : 0f);
			field4141_q = ((field4125_i >= field4128_K) ? (field4141_q + P_0) : 0f);
			if (field4141_q > 0.12f)
			{
				field4181_A.Method3680_A(Type870_c.Method6855_b("Terlalu kencang, kendorkan"), Type493_f.Arrow.Up);
			}
			else if (field4140_Q > 1f)
			{
				field4181_A.Method3680_A(Type870_c.Method6855_b("Kurang ditarik"), Type493_f.Arrow.Down);
			}
			else if (field4140_Q <= 0f && field4141_q <= 0f)
			{
				field4181_A.Method3681_A();
			}
		}
	}

	private void Method3614_A(bool P_0)
	{
		if (field4091_A != Stage.Finale)
		{
			field4091_A = Stage.Finale;
			field4094_B = P_0;
			field4126_J = 1f;
			field4158_Z = 0f;
			field4172_F = 0;
			float num = Mathf.Min(0.06f, 0.02f * (float)(field4168_D / 5));
			float value = 1f - 0.2f * (float)field4163_a - 0.03f * (float)field4164_B + num - Method5672_a(35f, 0.2f);
			field4159_z = Mathf.Clamp(value, 0.1f, 1f);
			if (P_0)
			{
				field4159_z = Mathf.Min(field4159_z, 0.2f);
			}
			field4161_aa = field4154_X;
			base.Ctx.Method665_a("tape_stretch_loop", -60f);
			base.Ctx.Method663_A("tab_release");
			base.Ctx.Hud.Method915_a(P_0 ? Type870_c.Method6855_b("DICONGKEL PAKSA!") : Type870_c.Method6855_b("BATERAI LEPAS!"), P_0 ? Type1419_p.field13950_h : Type1419_p.field13945_F);
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Status Lem: {0}% Terlepas", 100));
			base.Ctx.Hud.Method919_C(null);
			base.Ctx.Method657_a(P_0 ? 0.4f : 0.22f);
			Vector3 vector = field4109_B * field4117_D;
			base.Ctx.Method662_A(vector, 16, new Color(0.95f, 0.92f, 0.85f, 0.95f));
			if (!P_0)
			{
				base.Ctx.Method660_A(vector + Vector3.Up * 0.006f, new Color("#FFF1C2"), 0.045f);
			}
			field4181_A.Method3681_A();
			if (field4106_b != null)
			{
				field4106_b.Visible = false;
			}
			field4180_A.field4364_A = null;
			field4179_A.Method1717_A();
			field4177_A.Value = 0f;
			field4178_A.Strain = 0f;
			field4129_k = 0f;
			field4125_i = 0f;
			field4135_n = 0f;
			Hand.field901_C = 1f;
			if (!field4093_a && field4103_A != null)
			{
				field4103_A.Visible = false;
				field4096_C = true;
				base.Ctx.Method647_A(field4103_A, false);
			}
			GD.Print($"[PullTab] done: score {field4159_z.ToString("0.00", CultureInfo.InvariantCulture)} snaps {field4163_a} misses {field4164_B} skipped {field4165_b} hits {field4166_C} best combo {field4168_D} time {base.Elapsed.ToString("0.0", CultureInfo.InvariantCulture)}s{(P_0 ? " (forced out)" : "")}");
		}
	}

	private void Method3615_c(float P_0)
	{
		field4158_Z += P_0;
		field4160_aA = Mathf.Min(1f, field4160_aA + P_0 / 0.16f);
		field4179_A.Modulate = new Color(1f, 1f, 1f, Mathf.MoveToward(field4179_A.Modulate.A, 0f, P_0 * 5f));
		float num = Type1078_Z.Method10154_a(Mathf.Clamp(field4158_Z / 0.4f, 0f, 1f));
		field4154_X = Mathf.Lerp(field4161_aa, 0f, num);
		field4162_aB = 0.024f * num;
		if (field4172_F == 0 && field4158_Z >= 0.24f)
		{
			field4172_F = 1;
			if (field4093_a || !field4096_C)
			{
				field4093_a = false;
				field4096_C = true;
				field4182_A.Visible = false;
				if (field4103_A != null)
				{
					base.Ctx.Method671_a(field4103_A, 0.45f);
				}
			}
			Hand.field900_b = 0.11f;
			Hand.Method799_A(field4109_B * field4113_B + field4187_F);
		}
		if (field4172_F == 1 && field4158_Z >= 0.46f)
		{
			field4172_F = 2;
			field4095_b = true;
			if (field4104_a != null)
			{
				base.Ctx.Method671_a(field4104_a, 0.6f);
			}
			base.Ctx.Method663_A("device_pickup", -8f, 1.15f);
		}
		if (field4172_F == 2 && field4158_Z >= 1.2f)
		{
			field4172_F = 3;
			Method5656_A(field4159_z);
		}
	}

	public override void _Process(double P_0)
	{
		if (field4092_A)
		{
			float num = (float)Math.Min(P_0, 0.1);
			field4127_j = Mathf.Lerp(field4127_j, field4126_J, Type1078_Z.Method10151_A(6f, num));
			Method3617_D(num);
			Method3619_J();
		}
	}

	private void Method3617_D(float P_0)
	{
		if (field4104_a != null && !field4095_b)
		{
			if (field4091_A == Stage.Play)
			{
				field4154_X = Mathf.Lerp(field4154_X, Mathf.DegToRad(13f) * Mathf.Clamp(field4127_j, 0f, 1f), Type1078_Z.Method10151_A(8f, P_0));
			}
			field4155_x = Mathf.Lerp(field4155_x, 0f, Type1078_Z.Method10151_A(7f, P_0));
			field4157_y += P_0;
			field4156_Y *= Mathf.Exp((0f - P_0) * 7f);
			float angle = Mathf.Sin(field4157_y * 42f) * field4156_Y;
			Transform3D transform3D = new Transform3D(new Basis(Vector3.Right, 0f - (field4154_X + field4155_x)) * new Basis(Vector3.Up, angle), Vector3.Zero);
			Transform3D transform = new Transform3D(Basis.Identity, field4116_c) * transform3D * new Transform3D(Basis.Identity, -field4116_c) * field4108_a;
			transform.Origin += new Vector3(0f, field4162_aB, 0f);
			field4104_a.Transform = transform;
		}
	}

	private Vector3 Method3618_i()
	{
		return field4114_b.Lerp(field4115_C, Mathf.Pow(Mathf.Clamp(field4127_j, 0f, 1f), 0.9f));
	}

	private void Method3619_J()
	{
		if (!field4093_a && !(field4134_N > 0f) && (field4091_A != Stage.Finale || field4096_C))
		{
			if (field4182_A.Visible)
			{
				field4182_A.Visible = false;
			}
			return;
		}
		Vector3 vector;
		if (field4093_a || field4091_A == Stage.Finale)
		{
			Vector3 to = field4110_b * Hand.Tip;
			vector = (field4119_E = field4118_d.Lerp(to, Type1078_Z.Method10155_B(field4133_m)));
		}
		else
		{
			vector = field4113_B.Lerp(field4119_E, Type1078_Z.Method10154_a(field4134_N));
		}
		Vector3 vector2 = Method3618_i();
		Vector3 vector3 = new Vector3(vector.X - vector2.X, 0f, vector.Z - vector2.Z);
		Vector3 vector4 = new Vector3(field4113_B.X - field4114_b.X, 0f, field4113_B.Z - field4114_b.Z);
		float value = Mathf.Atan2(vector3.X, vector3.Z) - Mathf.Atan2(vector4.X, vector4.Z);
		value = Mathf.Clamp(value, -0.6f, 0.6f) * Mathf.SmoothStep(0f, 0.012f, (vector - field4113_B).Length());
		Basis basis = new Basis(Vector3.Up, value) * field4107_A.Basis;
		Transform3D transform3D = new Transform3D(basis, vector - basis * field4111_A);
		if (field4103_A != null && !field4096_C)
		{
			field4103_A.Transform = transform3D;
		}
		Vector3 vector5 = transform3D * field4112_a;
		if (field4091_A == Stage.Finale)
		{
			vector2 = vector2.Lerp(vector5, Type1078_Z.Method10154_a(field4160_aA));
		}
		Method3621_A(vector2, vector5);
	}

	private float Method3620_d(float P_0)
	{
		float y = field4114_b.Y;
		float num = field4122_H * 0.86f;
		float num2 = field4122_H + 0.0012f;
		float num3 = 0.0012f;
		float num4 = field4124_I - 0.003f;
		float num5 = field4124_I + 0.003f;
		float num6 = field4123_h - 0.01f;
		float num7 = field4123_h - 0.005f;
		float num8 = field4123_h + 0.001f;
		float num9 = field4123_h + 0.008f;
		if (P_0 < num4)
		{
			return y;
		}
		if (P_0 < num5)
		{
			return Mathf.Lerp(y, num, (P_0 - num4) / (num5 - num4));
		}
		if (P_0 < num6)
		{
			return num;
		}
		if (P_0 < num7)
		{
			return Mathf.Lerp(num, num2, (P_0 - num6) / (num7 - num6));
		}
		if (P_0 < num8)
		{
			return num2;
		}
		if (P_0 < num9)
		{
			return Mathf.Lerp(num2, num3, (P_0 - num8) / (num9 - num8));
		}
		return num3;
	}

	private void Method3621_A(Vector3 P_0, Vector3 P_1)
	{
		if ((P_1 - P_0).Length() < 0.0015f)
		{
			field4182_A.Visible = false;
			return;
		}
		field4182_A.Visible = true;
		float weight = Mathf.Clamp(field4125_i, 0f, 1f);
		float num = Mathf.Clamp(field4129_k / SnapTime, 0f, 1f);
		float num2 = 1f - Mathf.Clamp(field4125_i / 0.2f, 0f, 1f);
		Color albedoColor = field4088_a.Lerp(field4087_A, 1f - num2);
		if (field4125_i > field4128_K)
		{
			albedoColor = albedoColor.Lerp(field4089_B, 0.35f + 0.65f * num);
		}
		field4184_A.AlbedoColor = albedoColor;
		Vector3 vector = new Vector3(P_1.X - P_0.X, 0f, P_1.Z - P_0.Z);
		vector = ((vector.LengthSquared() > 1E-10f) ? vector.Normalized() : Vector3.Back);
		Vector3 vector2 = Vector3.Up.Cross(vector).Normalized();
		float num3 = field4121_g * 0.4f;
		float num4 = Mathf.Lerp(0.1f, 0.58f, weight);
		Transform3D transform3D = base.GlobalTransform.AffineInverse() * field4109_B;
		Vector3[] array = new Vector3[13];
		float[] array2 = new float[13];
		for (int i = 0; i <= 12; i++)
		{
			float num5 = (float)i / 12f;
			Vector3 vector3 = P_0.Lerp(P_1, num5);
			float num6 = 4f * num5 * (1f - num5) * 0.0035f * num2;
			vector3.Y = Mathf.Max(vector3.Y - num6, Method3620_d(vector3.Z) + 0.0004f);
			array[i] = vector3;
			array2[i] = num3 * (1f - num4 * Mathf.Pow(Mathf.Max(0f, Mathf.Sin((float)Math.PI * num5)), 0.7f));
		}
		array[0] = P_0;
		array[12] = P_1;
		field4183_A.ClearSurfaces();
		field4183_A.SurfaceBegin(Mesh.PrimitiveType.Triangles);
		for (int j = 0; j < 12; j++)
		{
			Vector3 vector4 = transform3D * (array[j] - vector2 * array2[j]);
			Vector3 vector5 = transform3D * (array[j] + vector2 * array2[j]);
			Vector3 vector6 = transform3D * (array[j + 1] - vector2 * array2[j + 1]);
			Vector3 vertex = transform3D * (array[j + 1] + vector2 * array2[j + 1]);
			Vector3 vector7 = (vector6 - vector4).Cross(vector5 - vector4);
			vector7 = ((vector7.LengthSquared() > 1E-16f) ? vector7.Normalized() : Vector3.Up);
			if (vector7.Y < 0f)
			{
				vector7 = -vector7;
			}
			field4183_A.SurfaceSetNormal(vector7);
			field4183_A.SurfaceAddVertex(vector4);
			field4183_A.SurfaceAddVertex(vector5);
			field4183_A.SurfaceAddVertex(vertex);
			field4183_A.SurfaceAddVertex(vector4);
			field4183_A.SurfaceAddVertex(vertex);
			field4183_A.SurfaceAddVertex(vector6);
		}
		field4183_A.SurfaceEnd();
	}

	public override void Virtual_a()
	{
		field4092_A = false;
		field4186_A?.Kill();
		if (field4182_A != null)
		{
			field4182_A.Visible = false;
		}
		if (field4185_C != null)
		{
			field4185_C.Visible = false;
		}
		if (!base.Finished)
		{
			if (field4103_A != null)
			{
				field4103_A.Transform = field4107_A;
				field4103_A.Visible = true;
			}
			if (field4104_a != null)
			{
				field4104_a.Transform = field4108_a;
				field4104_a.Visible = true;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(37)
		{
			new MethodInfo(Type482_a.field4191_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4192_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4193_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4194_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4195_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4196_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4197_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type482_a.field4198_d, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "k", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEventKey"), exported: false)
			}, null),
			new MethodInfo(Type482_a.field4199_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4200_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4201_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4202_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4203_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4204_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4205_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4206_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4207_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4208_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "leadIn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4209_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4210_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4211_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4212_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "letter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4213_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "quality", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4214_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4215_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4216_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "amount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4217_N, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4218_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4219_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "forced", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4220_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4221_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4222_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4223_Q, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4224_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type482_a.field4225_R, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4226_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type482_a.field4227_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type482_a.field4191_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4192_a && P_1.Count == 0)
		{
			Method3585_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4193_B && P_1.Count == 0)
		{
			Method3586_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4194_b && P_1.Count == 0)
		{
			Method3587_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4195_C && P_1.Count == 0)
		{
			Method3589_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4196_c && P_1.Count == 0)
		{
			Method3590_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4197_D && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4198_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3592_A(VariantUtils.ConvertTo<InputEventKey>(in P_1[0])));
			return true;
		}
		if (method == Type482_a.field4199_E && P_1.Count == 0)
		{
			Method3594_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4200_e && P_1.Count == 0)
		{
			Method3595_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4201_F && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4202_f && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4203_G && P_1.Count == 1)
		{
			Method3598_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4204_g && P_1.Count == 0)
		{
			Method3599_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4205_H && P_1.Count == 0)
		{
			Method3600_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4206_h && P_1.Count == 0)
		{
			Method3601_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4207_I && P_1.Count == 0)
		{
			Method3602_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4208_i && P_1.Count == 1)
		{
			Method3603_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4209_J && P_1.Count == 0)
		{
			Method3604_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4210_j && P_1.Count == 0)
		{
			Method3605_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4211_K && P_1.Count == 1)
		{
			Method3606_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4212_k && P_1.Count == 1)
		{
			Method3607_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4213_L && P_1.Count == 2)
		{
			Method3608_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Hit>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4214_l && P_1.Count == 2)
		{
			Method3609_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4215_M && P_1.Count == 1)
		{
			Method3610_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4216_m && P_1.Count == 1)
		{
			Method3611_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4217_N && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3612_I());
			return true;
		}
		if (method == Type482_a.field4218_n && P_1.Count == 1)
		{
			Method3613_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4219_O && P_1.Count == 1)
		{
			Method3614_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4220_o && P_1.Count == 1)
		{
			Method3615_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4221_P && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4222_p && P_1.Count == 1)
		{
			Method3617_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4223_Q && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3618_i());
			return true;
		}
		if (method == Type482_a.field4224_q && P_1.Count == 0)
		{
			Method3619_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4225_R && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3620_d(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type482_a.field4226_r && P_1.Count == 2)
		{
			Method3621_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type482_a.field4227_S && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3625_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type482_a.field4198_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3592_A(VariantUtils.ConvertTo<InputEventKey>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type482_a.field4191_A)
		{
			return true;
		}
		if (method == Type482_a.field4192_a)
		{
			return true;
		}
		if (method == Type482_a.field4193_B)
		{
			return true;
		}
		if (method == Type482_a.field4194_b)
		{
			return true;
		}
		if (method == Type482_a.field4195_C)
		{
			return true;
		}
		if (method == Type482_a.field4196_c)
		{
			return true;
		}
		if (method == Type482_a.field4197_D)
		{
			return true;
		}
		if (method == Type482_a.field4198_d)
		{
			return true;
		}
		if (method == Type482_a.field4199_E)
		{
			return true;
		}
		if (method == Type482_a.field4200_e)
		{
			return true;
		}
		if (method == Type482_a.field4201_F)
		{
			return true;
		}
		if (method == Type482_a.field4202_f)
		{
			return true;
		}
		if (method == Type482_a.field4203_G)
		{
			return true;
		}
		if (method == Type482_a.field4204_g)
		{
			return true;
		}
		if (method == Type482_a.field4205_H)
		{
			return true;
		}
		if (method == Type482_a.field4206_h)
		{
			return true;
		}
		if (method == Type482_a.field4207_I)
		{
			return true;
		}
		if (method == Type482_a.field4208_i)
		{
			return true;
		}
		if (method == Type482_a.field4209_J)
		{
			return true;
		}
		if (method == Type482_a.field4210_j)
		{
			return true;
		}
		if (method == Type482_a.field4211_K)
		{
			return true;
		}
		if (method == Type482_a.field4212_k)
		{
			return true;
		}
		if (method == Type482_a.field4213_L)
		{
			return true;
		}
		if (method == Type482_a.field4214_l)
		{
			return true;
		}
		if (method == Type482_a.field4215_M)
		{
			return true;
		}
		if (method == Type482_a.field4216_m)
		{
			return true;
		}
		if (method == Type482_a.field4217_N)
		{
			return true;
		}
		if (method == Type482_a.field4218_n)
		{
			return true;
		}
		if (method == Type482_a.field4219_O)
		{
			return true;
		}
		if (method == Type482_a.field4220_o)
		{
			return true;
		}
		if (method == Type482_a.field4221_P)
		{
			return true;
		}
		if (method == Type482_a.field4222_p)
		{
			return true;
		}
		if (method == Type482_a.field4223_Q)
		{
			return true;
		}
		if (method == Type482_a.field4224_q)
		{
			return true;
		}
		if (method == Type482_a.field4225_R)
		{
			return true;
		}
		if (method == Type482_a.field4226_r)
		{
			return true;
		}
		if (method == Type482_a.field4227_S)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type483_B.field4255_n)
		{
			field4091_A = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type483_B.field4256_O)
		{
			field4092_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4257_o)
		{
			field4093_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4258_P)
		{
			field4094_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4259_p)
		{
			field4095_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4260_Q)
		{
			field4096_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4261_q)
		{
			field4097_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4262_R)
		{
			field4098_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4263_r)
		{
			field4099_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4264_S)
		{
			field4100_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4265_s)
		{
			field4101_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4266_T)
		{
			field4102_F = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type483_B.field4267_t)
		{
			field4103_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type483_B.field4268_U)
		{
			field4104_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type483_B.field4269_u)
		{
			field4105_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type483_B.field4270_V)
		{
			field4106_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type483_B.field4271_v)
		{
			field4107_A = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type483_B.field4272_W)
		{
			field4108_a = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type483_B.field4273_w)
		{
			field4109_B = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type483_B.field4274_X)
		{
			field4110_b = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type483_B.field4275_x)
		{
			field4111_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4276_Y)
		{
			field4112_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4277_y)
		{
			field4113_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4278_Z)
		{
			field4114_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4279_z)
		{
			field4115_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4280_aA)
		{
			field4116_c = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4281_aa)
		{
			field4117_D = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4282_aB)
		{
			field4118_d = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4283_ab)
		{
			field4119_E = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4284_aC)
		{
			field4120_e = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type483_B.field4285_ac)
		{
			field4121_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4286_aD)
		{
			field4122_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4287_ad)
		{
			field4123_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4288_aE)
		{
			field4124_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4289_ae)
		{
			field4125_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4290_aF)
		{
			field4126_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4291_af)
		{
			field4127_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4292_aG)
		{
			field4128_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4293_ag)
		{
			field4129_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4294_aH)
		{
			field4130_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4295_ah)
		{
			field4131_l = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4296_aI)
		{
			field4132_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4297_ai)
		{
			field4133_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4298_aJ)
		{
			field4134_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4299_aj)
		{
			field4135_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4300_aK)
		{
			field4136_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4301_ak)
		{
			field4137_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4302_aL)
		{
			field4138_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4303_al)
		{
			field4139_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4304_aM)
		{
			field4140_Q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4305_am)
		{
			field4141_q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4306_aN)
		{
			field4142_R = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4307_an)
		{
			field4143_r = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4308_aO)
		{
			field4144_S = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4309_ao)
		{
			field4145_s = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4310_aP)
		{
			field4146_T = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4311_ap)
		{
			field4147_t = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4312_aQ)
		{
			field4148_U = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4313_aq)
		{
			field4149_u = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4314_aR)
		{
			field4150_V = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4315_ar)
		{
			field4151_v = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4316_aS)
		{
			field4152_W = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4317_as)
		{
			field4153_w = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4318_aT)
		{
			field4154_X = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4319_at)
		{
			field4155_x = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4320_aU)
		{
			field4156_Y = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4321_au)
		{
			field4157_y = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4322_aV)
		{
			field4158_Z = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4323_av)
		{
			field4159_z = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4324_aW)
		{
			field4160_aA = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4325_aw)
		{
			field4161_aa = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4326_aX)
		{
			field4162_aB = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type483_B.field4327_ax)
		{
			field4163_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4328_aY)
		{
			field4164_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4329_ay)
		{
			field4165_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4330_aZ)
		{
			field4166_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4331_az)
		{
			field4167_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4332_BA)
		{
			field4168_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4333_Ba)
		{
			field4169_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4334_BB)
		{
			field4170_E = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4335_Bb)
		{
			field4171_e = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4336_BC)
		{
			field4172_F = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4337_Bc)
		{
			field4173_f = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type483_B.field4338_BD)
		{
			field4174_B = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		if (name == Type483_B.field4339_Bd)
		{
			field4176_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type483_B.field4340_BE)
		{
			field4177_A = VariantUtils.ConvertTo<Type238_R>(in value);
			return true;
		}
		if (name == Type483_B.field4341_Be)
		{
			field4178_A = VariantUtils.ConvertTo<Type485_e>(in value);
			return true;
		}
		if (name == Type483_B.field4342_BF)
		{
			field4179_A = VariantUtils.ConvertTo<Type226_a>(in value);
			return true;
		}
		if (name == Type483_B.field4343_Bf)
		{
			field4180_A = VariantUtils.ConvertTo<Type489_F>(in value);
			return true;
		}
		if (name == Type483_B.field4344_BG)
		{
			field4181_A = VariantUtils.ConvertTo<Type493_f>(in value);
			return true;
		}
		if (name == Type483_B.field4345_Bg)
		{
			field4182_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type483_B.field4346_BH)
		{
			field4183_A = VariantUtils.ConvertTo<ImmediateMesh>(in value);
			return true;
		}
		if (name == Type483_B.field4347_Bh)
		{
			field4184_A = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type483_B.field4348_BI)
		{
			field4185_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type483_B.field4349_Bi)
		{
			field4186_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type483_B.field4228_A)
		{
			from = Tension;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4229_a)
		{
			from = Progress;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4230_B)
		{
			from = StableFrom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4231_b)
		{
			from = StableTo;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type483_B.field4232_C)
		{
			from2 = Gripped;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type483_B.field4233_c)
		{
			from2 = CanGrip;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type483_B.field4234_D)
		{
			value = VariantUtils.CreateFrom<Vector3>(GrabPoint);
			return true;
		}
		int from3;
		if (name == Type483_B.field4235_d)
		{
			from3 = Snaps;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4236_E)
		{
			from3 = Misses;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4237_e)
		{
			from3 = Skipped;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4238_F)
		{
			from2 = LateKeyCounts;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type483_B.field4239_f)
		{
			from2 = KeysEnabled;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type483_B.field4240_G)
		{
			from3 = Hits;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4241_g)
		{
			from3 = Combo;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4242_H)
		{
			from3 = BestCombo;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4243_h)
		{
			value = VariantUtils.CreateFrom<string>(ActiveKey);
			return true;
		}
		if (name == Type483_B.field4244_I)
		{
			from = KeyTimeToHit;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4245_i)
		{
			from2 = KeysRunning;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type483_B.field4246_J)
		{
			from3 = KeySerial;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type483_B.field4247_j)
		{
			from2 = Releasing;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Control from4;
		if (name == Type483_B.field4248_K)
		{
			from4 = Gauge;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type483_B.field4249_k)
		{
			from4 = KeyStrip;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type483_B.field4250_L)
		{
			value = VariantUtils.CreateFrom<Type86_g>(Hand);
			return true;
		}
		if (name == Type483_B.field4251_l)
		{
			from = SnapTime;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4252_M)
		{
			from = GrabHeight;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4253_m)
		{
			from2 = KeysWanted;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type483_B.field4254_N)
		{
			from = GripRadiusPx;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type483_B.field4255_n)
		{
			value = VariantUtils.CreateFrom(in field4091_A);
			return true;
		}
		if (name == Type483_B.field4256_O)
		{
			value = VariantUtils.CreateFrom(in field4092_A);
			return true;
		}
		if (name == Type483_B.field4257_o)
		{
			value = VariantUtils.CreateFrom(in field4093_a);
			return true;
		}
		if (name == Type483_B.field4258_P)
		{
			value = VariantUtils.CreateFrom(in field4094_B);
			return true;
		}
		if (name == Type483_B.field4259_p)
		{
			value = VariantUtils.CreateFrom(in field4095_b);
			return true;
		}
		if (name == Type483_B.field4260_Q)
		{
			value = VariantUtils.CreateFrom(in field4096_C);
			return true;
		}
		if (name == Type483_B.field4261_q)
		{
			value = VariantUtils.CreateFrom(in field4097_c);
			return true;
		}
		if (name == Type483_B.field4262_R)
		{
			value = VariantUtils.CreateFrom(in field4098_D);
			return true;
		}
		if (name == Type483_B.field4263_r)
		{
			value = VariantUtils.CreateFrom(in field4099_d);
			return true;
		}
		if (name == Type483_B.field4264_S)
		{
			value = VariantUtils.CreateFrom(in field4100_E);
			return true;
		}
		if (name == Type483_B.field4265_s)
		{
			value = VariantUtils.CreateFrom(in field4101_e);
			return true;
		}
		if (name == Type483_B.field4266_T)
		{
			value = VariantUtils.CreateFrom(in field4102_F);
			return true;
		}
		if (name == Type483_B.field4267_t)
		{
			value = VariantUtils.CreateFrom(in field4103_A);
			return true;
		}
		if (name == Type483_B.field4268_U)
		{
			value = VariantUtils.CreateFrom(in field4104_a);
			return true;
		}
		if (name == Type483_B.field4269_u)
		{
			value = VariantUtils.CreateFrom(in field4105_B);
			return true;
		}
		if (name == Type483_B.field4270_V)
		{
			value = VariantUtils.CreateFrom(in field4106_b);
			return true;
		}
		if (name == Type483_B.field4271_v)
		{
			value = VariantUtils.CreateFrom(in field4107_A);
			return true;
		}
		if (name == Type483_B.field4272_W)
		{
			value = VariantUtils.CreateFrom(in field4108_a);
			return true;
		}
		if (name == Type483_B.field4273_w)
		{
			value = VariantUtils.CreateFrom(in field4109_B);
			return true;
		}
		if (name == Type483_B.field4274_X)
		{
			value = VariantUtils.CreateFrom(in field4110_b);
			return true;
		}
		if (name == Type483_B.field4275_x)
		{
			value = VariantUtils.CreateFrom(in field4111_A);
			return true;
		}
		if (name == Type483_B.field4276_Y)
		{
			value = VariantUtils.CreateFrom(in field4112_a);
			return true;
		}
		if (name == Type483_B.field4277_y)
		{
			value = VariantUtils.CreateFrom(in field4113_B);
			return true;
		}
		if (name == Type483_B.field4278_Z)
		{
			value = VariantUtils.CreateFrom(in field4114_b);
			return true;
		}
		if (name == Type483_B.field4279_z)
		{
			value = VariantUtils.CreateFrom(in field4115_C);
			return true;
		}
		if (name == Type483_B.field4280_aA)
		{
			value = VariantUtils.CreateFrom(in field4116_c);
			return true;
		}
		if (name == Type483_B.field4281_aa)
		{
			value = VariantUtils.CreateFrom(in field4117_D);
			return true;
		}
		if (name == Type483_B.field4282_aB)
		{
			value = VariantUtils.CreateFrom(in field4118_d);
			return true;
		}
		if (name == Type483_B.field4283_ab)
		{
			value = VariantUtils.CreateFrom(in field4119_E);
			return true;
		}
		if (name == Type483_B.field4284_aC)
		{
			value = VariantUtils.CreateFrom(in field4120_e);
			return true;
		}
		if (name == Type483_B.field4285_ac)
		{
			value = VariantUtils.CreateFrom(in field4121_g);
			return true;
		}
		if (name == Type483_B.field4286_aD)
		{
			value = VariantUtils.CreateFrom(in field4122_H);
			return true;
		}
		if (name == Type483_B.field4287_ad)
		{
			value = VariantUtils.CreateFrom(in field4123_h);
			return true;
		}
		if (name == Type483_B.field4288_aE)
		{
			value = VariantUtils.CreateFrom(in field4124_I);
			return true;
		}
		if (name == Type483_B.field4289_ae)
		{
			value = VariantUtils.CreateFrom(in field4125_i);
			return true;
		}
		if (name == Type483_B.field4290_aF)
		{
			value = VariantUtils.CreateFrom(in field4126_J);
			return true;
		}
		if (name == Type483_B.field4291_af)
		{
			value = VariantUtils.CreateFrom(in field4127_j);
			return true;
		}
		if (name == Type483_B.field4292_aG)
		{
			value = VariantUtils.CreateFrom(in field4128_K);
			return true;
		}
		if (name == Type483_B.field4293_ag)
		{
			value = VariantUtils.CreateFrom(in field4129_k);
			return true;
		}
		if (name == Type483_B.field4294_aH)
		{
			value = VariantUtils.CreateFrom(in field4130_L);
			return true;
		}
		if (name == Type483_B.field4295_ah)
		{
			value = VariantUtils.CreateFrom(in field4131_l);
			return true;
		}
		if (name == Type483_B.field4296_aI)
		{
			value = VariantUtils.CreateFrom(in field4132_M);
			return true;
		}
		if (name == Type483_B.field4297_ai)
		{
			value = VariantUtils.CreateFrom(in field4133_m);
			return true;
		}
		if (name == Type483_B.field4298_aJ)
		{
			value = VariantUtils.CreateFrom(in field4134_N);
			return true;
		}
		if (name == Type483_B.field4299_aj)
		{
			value = VariantUtils.CreateFrom(in field4135_n);
			return true;
		}
		if (name == Type483_B.field4300_aK)
		{
			value = VariantUtils.CreateFrom(in field4136_O);
			return true;
		}
		if (name == Type483_B.field4301_ak)
		{
			value = VariantUtils.CreateFrom(in field4137_o);
			return true;
		}
		if (name == Type483_B.field4302_aL)
		{
			value = VariantUtils.CreateFrom(in field4138_P);
			return true;
		}
		if (name == Type483_B.field4303_al)
		{
			value = VariantUtils.CreateFrom(in field4139_p);
			return true;
		}
		if (name == Type483_B.field4304_aM)
		{
			value = VariantUtils.CreateFrom(in field4140_Q);
			return true;
		}
		if (name == Type483_B.field4305_am)
		{
			value = VariantUtils.CreateFrom(in field4141_q);
			return true;
		}
		if (name == Type483_B.field4306_aN)
		{
			value = VariantUtils.CreateFrom(in field4142_R);
			return true;
		}
		if (name == Type483_B.field4307_an)
		{
			value = VariantUtils.CreateFrom(in field4143_r);
			return true;
		}
		if (name == Type483_B.field4308_aO)
		{
			value = VariantUtils.CreateFrom(in field4144_S);
			return true;
		}
		if (name == Type483_B.field4309_ao)
		{
			value = VariantUtils.CreateFrom(in field4145_s);
			return true;
		}
		if (name == Type483_B.field4310_aP)
		{
			value = VariantUtils.CreateFrom(in field4146_T);
			return true;
		}
		if (name == Type483_B.field4311_ap)
		{
			value = VariantUtils.CreateFrom(in field4147_t);
			return true;
		}
		if (name == Type483_B.field4312_aQ)
		{
			value = VariantUtils.CreateFrom(in field4148_U);
			return true;
		}
		if (name == Type483_B.field4313_aq)
		{
			value = VariantUtils.CreateFrom(in field4149_u);
			return true;
		}
		if (name == Type483_B.field4314_aR)
		{
			value = VariantUtils.CreateFrom(in field4150_V);
			return true;
		}
		if (name == Type483_B.field4315_ar)
		{
			value = VariantUtils.CreateFrom(in field4151_v);
			return true;
		}
		if (name == Type483_B.field4316_aS)
		{
			value = VariantUtils.CreateFrom(in field4152_W);
			return true;
		}
		if (name == Type483_B.field4317_as)
		{
			value = VariantUtils.CreateFrom(in field4153_w);
			return true;
		}
		if (name == Type483_B.field4318_aT)
		{
			value = VariantUtils.CreateFrom(in field4154_X);
			return true;
		}
		if (name == Type483_B.field4319_at)
		{
			value = VariantUtils.CreateFrom(in field4155_x);
			return true;
		}
		if (name == Type483_B.field4320_aU)
		{
			value = VariantUtils.CreateFrom(in field4156_Y);
			return true;
		}
		if (name == Type483_B.field4321_au)
		{
			value = VariantUtils.CreateFrom(in field4157_y);
			return true;
		}
		if (name == Type483_B.field4322_aV)
		{
			value = VariantUtils.CreateFrom(in field4158_Z);
			return true;
		}
		if (name == Type483_B.field4323_av)
		{
			value = VariantUtils.CreateFrom(in field4159_z);
			return true;
		}
		if (name == Type483_B.field4324_aW)
		{
			value = VariantUtils.CreateFrom(in field4160_aA);
			return true;
		}
		if (name == Type483_B.field4325_aw)
		{
			value = VariantUtils.CreateFrom(in field4161_aa);
			return true;
		}
		if (name == Type483_B.field4326_aX)
		{
			value = VariantUtils.CreateFrom(in field4162_aB);
			return true;
		}
		if (name == Type483_B.field4327_ax)
		{
			value = VariantUtils.CreateFrom(in field4163_a);
			return true;
		}
		if (name == Type483_B.field4328_aY)
		{
			value = VariantUtils.CreateFrom(in field4164_B);
			return true;
		}
		if (name == Type483_B.field4329_ay)
		{
			value = VariantUtils.CreateFrom(in field4165_b);
			return true;
		}
		if (name == Type483_B.field4330_aZ)
		{
			value = VariantUtils.CreateFrom(in field4166_C);
			return true;
		}
		if (name == Type483_B.field4331_az)
		{
			value = VariantUtils.CreateFrom(in field4167_c);
			return true;
		}
		if (name == Type483_B.field4332_BA)
		{
			value = VariantUtils.CreateFrom(in field4168_D);
			return true;
		}
		if (name == Type483_B.field4333_Ba)
		{
			value = VariantUtils.CreateFrom(in field4169_d);
			return true;
		}
		if (name == Type483_B.field4334_BB)
		{
			value = VariantUtils.CreateFrom(in field4170_E);
			return true;
		}
		if (name == Type483_B.field4335_Bb)
		{
			value = VariantUtils.CreateFrom(in field4171_e);
			return true;
		}
		if (name == Type483_B.field4336_BC)
		{
			value = VariantUtils.CreateFrom(in field4172_F);
			return true;
		}
		if (name == Type483_B.field4337_Bc)
		{
			value = VariantUtils.CreateFrom(in field4173_f);
			return true;
		}
		if (name == Type483_B.field4338_BD)
		{
			value = VariantUtils.CreateFrom(in field4174_B);
			return true;
		}
		if (name == Type483_B.field4339_Bd)
		{
			value = VariantUtils.CreateFrom(in field4176_A);
			return true;
		}
		if (name == Type483_B.field4340_BE)
		{
			value = VariantUtils.CreateFrom(in field4177_A);
			return true;
		}
		if (name == Type483_B.field4341_Be)
		{
			value = VariantUtils.CreateFrom(in field4178_A);
			return true;
		}
		if (name == Type483_B.field4342_BF)
		{
			value = VariantUtils.CreateFrom(in field4179_A);
			return true;
		}
		if (name == Type483_B.field4343_Bf)
		{
			value = VariantUtils.CreateFrom(in field4180_A);
			return true;
		}
		if (name == Type483_B.field4344_BG)
		{
			value = VariantUtils.CreateFrom(in field4181_A);
			return true;
		}
		if (name == Type483_B.field4345_Bg)
		{
			value = VariantUtils.CreateFrom(in field4182_A);
			return true;
		}
		if (name == Type483_B.field4346_BH)
		{
			value = VariantUtils.CreateFrom(in field4183_A);
			return true;
		}
		if (name == Type483_B.field4347_Bh)
		{
			value = VariantUtils.CreateFrom(in field4184_A);
			return true;
		}
		if (name == Type483_B.field4348_BI)
		{
			value = VariantUtils.CreateFrom(in field4185_C);
			return true;
		}
		if (name == Type483_B.field4349_Bi)
		{
			value = VariantUtils.CreateFrom(in field4186_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type483_B.field4228_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4229_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4230_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4231_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4232_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4233_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4234_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4235_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4236_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4237_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4238_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4239_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4240_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4241_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4242_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type483_B.field4243_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4244_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4245_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4246_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4247_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4248_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4249_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4255_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4256_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4257_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4258_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4259_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4260_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4261_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4262_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4263_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4264_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4265_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4266_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4267_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4268_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4269_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4270_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type483_B.field4271_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type483_B.field4272_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type483_B.field4273_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type483_B.field4274_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4275_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4276_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4277_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4278_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4279_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4280_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4281_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4282_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4283_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type483_B.field4284_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4285_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4286_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4287_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4288_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4289_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4290_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4291_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4292_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4293_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4294_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4295_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4296_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4297_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4298_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4299_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4300_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4301_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4302_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4303_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4304_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4305_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4306_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4307_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4308_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4309_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4310_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4311_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4312_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4313_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4314_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4315_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4316_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4317_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4318_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4319_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4320_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4321_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4322_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4323_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4324_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4325_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4326_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4327_ax, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4328_aY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4329_ay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4330_aZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4331_az, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4332_BA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4333_Ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4334_BB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4335_Bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4336_BC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type483_B.field4337_Bc, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedStringArray, Type483_B.field4338_BD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type483_B.field4339_Bd, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4340_BE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4341_Be, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4342_BF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4343_Bf, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4344_BG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4345_Bg, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4346_BH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4347_Bh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4348_BI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4349_Bi, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type483_B.field4250_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4251_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4252_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type483_B.field4253_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type483_B.field4254_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type483_B.field4255_n, Variant.From(in field4091_A));
		P_0.AddProperty(Type483_B.field4256_O, Variant.From(in field4092_A));
		P_0.AddProperty(Type483_B.field4257_o, Variant.From(in field4093_a));
		P_0.AddProperty(Type483_B.field4258_P, Variant.From(in field4094_B));
		P_0.AddProperty(Type483_B.field4259_p, Variant.From(in field4095_b));
		P_0.AddProperty(Type483_B.field4260_Q, Variant.From(in field4096_C));
		P_0.AddProperty(Type483_B.field4261_q, Variant.From(in field4097_c));
		P_0.AddProperty(Type483_B.field4262_R, Variant.From(in field4098_D));
		P_0.AddProperty(Type483_B.field4263_r, Variant.From(in field4099_d));
		P_0.AddProperty(Type483_B.field4264_S, Variant.From(in field4100_E));
		P_0.AddProperty(Type483_B.field4265_s, Variant.From(in field4101_e));
		P_0.AddProperty(Type483_B.field4266_T, Variant.From(in field4102_F));
		P_0.AddProperty(Type483_B.field4267_t, Variant.From(in field4103_A));
		P_0.AddProperty(Type483_B.field4268_U, Variant.From(in field4104_a));
		P_0.AddProperty(Type483_B.field4269_u, Variant.From(in field4105_B));
		P_0.AddProperty(Type483_B.field4270_V, Variant.From(in field4106_b));
		P_0.AddProperty(Type483_B.field4271_v, Variant.From(in field4107_A));
		P_0.AddProperty(Type483_B.field4272_W, Variant.From(in field4108_a));
		P_0.AddProperty(Type483_B.field4273_w, Variant.From(in field4109_B));
		P_0.AddProperty(Type483_B.field4274_X, Variant.From(in field4110_b));
		P_0.AddProperty(Type483_B.field4275_x, Variant.From(in field4111_A));
		P_0.AddProperty(Type483_B.field4276_Y, Variant.From(in field4112_a));
		P_0.AddProperty(Type483_B.field4277_y, Variant.From(in field4113_B));
		P_0.AddProperty(Type483_B.field4278_Z, Variant.From(in field4114_b));
		P_0.AddProperty(Type483_B.field4279_z, Variant.From(in field4115_C));
		P_0.AddProperty(Type483_B.field4280_aA, Variant.From(in field4116_c));
		P_0.AddProperty(Type483_B.field4281_aa, Variant.From(in field4117_D));
		P_0.AddProperty(Type483_B.field4282_aB, Variant.From(in field4118_d));
		P_0.AddProperty(Type483_B.field4283_ab, Variant.From(in field4119_E));
		P_0.AddProperty(Type483_B.field4284_aC, Variant.From(in field4120_e));
		P_0.AddProperty(Type483_B.field4285_ac, Variant.From(in field4121_g));
		P_0.AddProperty(Type483_B.field4286_aD, Variant.From(in field4122_H));
		P_0.AddProperty(Type483_B.field4287_ad, Variant.From(in field4123_h));
		P_0.AddProperty(Type483_B.field4288_aE, Variant.From(in field4124_I));
		P_0.AddProperty(Type483_B.field4289_ae, Variant.From(in field4125_i));
		P_0.AddProperty(Type483_B.field4290_aF, Variant.From(in field4126_J));
		P_0.AddProperty(Type483_B.field4291_af, Variant.From(in field4127_j));
		P_0.AddProperty(Type483_B.field4292_aG, Variant.From(in field4128_K));
		P_0.AddProperty(Type483_B.field4293_ag, Variant.From(in field4129_k));
		P_0.AddProperty(Type483_B.field4294_aH, Variant.From(in field4130_L));
		P_0.AddProperty(Type483_B.field4295_ah, Variant.From(in field4131_l));
		P_0.AddProperty(Type483_B.field4296_aI, Variant.From(in field4132_M));
		P_0.AddProperty(Type483_B.field4297_ai, Variant.From(in field4133_m));
		P_0.AddProperty(Type483_B.field4298_aJ, Variant.From(in field4134_N));
		P_0.AddProperty(Type483_B.field4299_aj, Variant.From(in field4135_n));
		P_0.AddProperty(Type483_B.field4300_aK, Variant.From(in field4136_O));
		P_0.AddProperty(Type483_B.field4301_ak, Variant.From(in field4137_o));
		P_0.AddProperty(Type483_B.field4302_aL, Variant.From(in field4138_P));
		P_0.AddProperty(Type483_B.field4303_al, Variant.From(in field4139_p));
		P_0.AddProperty(Type483_B.field4304_aM, Variant.From(in field4140_Q));
		P_0.AddProperty(Type483_B.field4305_am, Variant.From(in field4141_q));
		P_0.AddProperty(Type483_B.field4306_aN, Variant.From(in field4142_R));
		P_0.AddProperty(Type483_B.field4307_an, Variant.From(in field4143_r));
		P_0.AddProperty(Type483_B.field4308_aO, Variant.From(in field4144_S));
		P_0.AddProperty(Type483_B.field4309_ao, Variant.From(in field4145_s));
		P_0.AddProperty(Type483_B.field4310_aP, Variant.From(in field4146_T));
		P_0.AddProperty(Type483_B.field4311_ap, Variant.From(in field4147_t));
		P_0.AddProperty(Type483_B.field4312_aQ, Variant.From(in field4148_U));
		P_0.AddProperty(Type483_B.field4313_aq, Variant.From(in field4149_u));
		P_0.AddProperty(Type483_B.field4314_aR, Variant.From(in field4150_V));
		P_0.AddProperty(Type483_B.field4315_ar, Variant.From(in field4151_v));
		P_0.AddProperty(Type483_B.field4316_aS, Variant.From(in field4152_W));
		P_0.AddProperty(Type483_B.field4317_as, Variant.From(in field4153_w));
		P_0.AddProperty(Type483_B.field4318_aT, Variant.From(in field4154_X));
		P_0.AddProperty(Type483_B.field4319_at, Variant.From(in field4155_x));
		P_0.AddProperty(Type483_B.field4320_aU, Variant.From(in field4156_Y));
		P_0.AddProperty(Type483_B.field4321_au, Variant.From(in field4157_y));
		P_0.AddProperty(Type483_B.field4322_aV, Variant.From(in field4158_Z));
		P_0.AddProperty(Type483_B.field4323_av, Variant.From(in field4159_z));
		P_0.AddProperty(Type483_B.field4324_aW, Variant.From(in field4160_aA));
		P_0.AddProperty(Type483_B.field4325_aw, Variant.From(in field4161_aa));
		P_0.AddProperty(Type483_B.field4326_aX, Variant.From(in field4162_aB));
		P_0.AddProperty(Type483_B.field4327_ax, Variant.From(in field4163_a));
		P_0.AddProperty(Type483_B.field4328_aY, Variant.From(in field4164_B));
		P_0.AddProperty(Type483_B.field4329_ay, Variant.From(in field4165_b));
		P_0.AddProperty(Type483_B.field4330_aZ, Variant.From(in field4166_C));
		P_0.AddProperty(Type483_B.field4331_az, Variant.From(in field4167_c));
		P_0.AddProperty(Type483_B.field4332_BA, Variant.From(in field4168_D));
		P_0.AddProperty(Type483_B.field4333_Ba, Variant.From(in field4169_d));
		P_0.AddProperty(Type483_B.field4334_BB, Variant.From(in field4170_E));
		P_0.AddProperty(Type483_B.field4335_Bb, Variant.From(in field4171_e));
		P_0.AddProperty(Type483_B.field4336_BC, Variant.From(in field4172_F));
		P_0.AddProperty(Type483_B.field4337_Bc, Variant.From(in field4173_f));
		P_0.AddProperty(Type483_B.field4338_BD, Variant.From(in field4174_B));
		P_0.AddProperty(Type483_B.field4339_Bd, Variant.From(in field4176_A));
		P_0.AddProperty(Type483_B.field4340_BE, Variant.From(in field4177_A));
		P_0.AddProperty(Type483_B.field4341_Be, Variant.From(in field4178_A));
		P_0.AddProperty(Type483_B.field4342_BF, Variant.From(in field4179_A));
		P_0.AddProperty(Type483_B.field4343_Bf, Variant.From(in field4180_A));
		P_0.AddProperty(Type483_B.field4344_BG, Variant.From(in field4181_A));
		P_0.AddProperty(Type483_B.field4345_Bg, Variant.From(in field4182_A));
		P_0.AddProperty(Type483_B.field4346_BH, Variant.From(in field4183_A));
		P_0.AddProperty(Type483_B.field4347_Bh, Variant.From(in field4184_A));
		P_0.AddProperty(Type483_B.field4348_BI, Variant.From(in field4185_C));
		P_0.AddProperty(Type483_B.field4349_Bi, Variant.From(in field4186_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type483_B.field4255_n, out var value))
		{
			field4091_A = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type483_B.field4256_O, out var value2))
		{
			field4092_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4257_o, out var value3))
		{
			field4093_a = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4258_P, out var value4))
		{
			field4094_B = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4259_p, out var value5))
		{
			field4095_b = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4260_Q, out var value6))
		{
			field4096_C = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4261_q, out var value7))
		{
			field4097_c = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4262_R, out var value8))
		{
			field4098_D = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4263_r, out var value9))
		{
			field4099_d = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4264_S, out var value10))
		{
			field4100_E = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4265_s, out var value11))
		{
			field4101_e = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4266_T, out var value12))
		{
			field4102_F = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type483_B.field4267_t, out var value13))
		{
			field4103_A = value13.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4268_U, out var value14))
		{
			field4104_a = value14.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4269_u, out var value15))
		{
			field4105_B = value15.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4270_V, out var value16))
		{
			field4106_b = value16.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4271_v, out var value17))
		{
			field4107_A = value17.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4272_W, out var value18))
		{
			field4108_a = value18.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4273_w, out var value19))
		{
			field4109_B = value19.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4274_X, out var value20))
		{
			field4110_b = value20.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4275_x, out var value21))
		{
			field4111_A = value21.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4276_Y, out var value22))
		{
			field4112_a = value22.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4277_y, out var value23))
		{
			field4113_B = value23.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4278_Z, out var value24))
		{
			field4114_b = value24.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4279_z, out var value25))
		{
			field4115_C = value25.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4280_aA, out var value26))
		{
			field4116_c = value26.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4281_aa, out var value27))
		{
			field4117_D = value27.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4282_aB, out var value28))
		{
			field4118_d = value28.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4283_ab, out var value29))
		{
			field4119_E = value29.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4284_aC, out var value30))
		{
			field4120_e = value30.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type483_B.field4285_ac, out var value31))
		{
			field4121_g = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4286_aD, out var value32))
		{
			field4122_H = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4287_ad, out var value33))
		{
			field4123_h = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4288_aE, out var value34))
		{
			field4124_I = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4289_ae, out var value35))
		{
			field4125_i = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4290_aF, out var value36))
		{
			field4126_J = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4291_af, out var value37))
		{
			field4127_j = value37.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4292_aG, out var value38))
		{
			field4128_K = value38.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4293_ag, out var value39))
		{
			field4129_k = value39.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4294_aH, out var value40))
		{
			field4130_L = value40.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4295_ah, out var value41))
		{
			field4131_l = value41.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4296_aI, out var value42))
		{
			field4132_M = value42.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4297_ai, out var value43))
		{
			field4133_m = value43.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4298_aJ, out var value44))
		{
			field4134_N = value44.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4299_aj, out var value45))
		{
			field4135_n = value45.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4300_aK, out var value46))
		{
			field4136_O = value46.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4301_ak, out var value47))
		{
			field4137_o = value47.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4302_aL, out var value48))
		{
			field4138_P = value48.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4303_al, out var value49))
		{
			field4139_p = value49.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4304_aM, out var value50))
		{
			field4140_Q = value50.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4305_am, out var value51))
		{
			field4141_q = value51.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4306_aN, out var value52))
		{
			field4142_R = value52.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4307_an, out var value53))
		{
			field4143_r = value53.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4308_aO, out var value54))
		{
			field4144_S = value54.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4309_ao, out var value55))
		{
			field4145_s = value55.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4310_aP, out var value56))
		{
			field4146_T = value56.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4311_ap, out var value57))
		{
			field4147_t = value57.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4312_aQ, out var value58))
		{
			field4148_U = value58.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4313_aq, out var value59))
		{
			field4149_u = value59.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4314_aR, out var value60))
		{
			field4150_V = value60.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4315_ar, out var value61))
		{
			field4151_v = value61.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4316_aS, out var value62))
		{
			field4152_W = value62.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4317_as, out var value63))
		{
			field4153_w = value63.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4318_aT, out var value64))
		{
			field4154_X = value64.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4319_at, out var value65))
		{
			field4155_x = value65.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4320_aU, out var value66))
		{
			field4156_Y = value66.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4321_au, out var value67))
		{
			field4157_y = value67.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4322_aV, out var value68))
		{
			field4158_Z = value68.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4323_av, out var value69))
		{
			field4159_z = value69.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4324_aW, out var value70))
		{
			field4160_aA = value70.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4325_aw, out var value71))
		{
			field4161_aa = value71.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4326_aX, out var value72))
		{
			field4162_aB = value72.As<float>();
		}
		if (P_0.TryGetProperty(Type483_B.field4327_ax, out var value73))
		{
			field4163_a = value73.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4328_aY, out var value74))
		{
			field4164_B = value74.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4329_ay, out var value75))
		{
			field4165_b = value75.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4330_aZ, out var value76))
		{
			field4166_C = value76.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4331_az, out var value77))
		{
			field4167_c = value77.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4332_BA, out var value78))
		{
			field4168_D = value78.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4333_Ba, out var value79))
		{
			field4169_d = value79.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4334_BB, out var value80))
		{
			field4170_E = value80.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4335_Bb, out var value81))
		{
			field4171_e = value81.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4336_BC, out var value82))
		{
			field4172_F = value82.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4337_Bc, out var value83))
		{
			field4173_f = value83.As<int>();
		}
		if (P_0.TryGetProperty(Type483_B.field4338_BD, out var value84))
		{
			field4174_B = value84.As<string[]>();
		}
		if (P_0.TryGetProperty(Type483_B.field4339_Bd, out var value85))
		{
			field4176_A = value85.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type483_B.field4340_BE, out var value86))
		{
			field4177_A = value86.As<Type238_R>();
		}
		if (P_0.TryGetProperty(Type483_B.field4341_Be, out var value87))
		{
			field4178_A = value87.As<Type485_e>();
		}
		if (P_0.TryGetProperty(Type483_B.field4342_BF, out var value88))
		{
			field4179_A = value88.As<Type226_a>();
		}
		if (P_0.TryGetProperty(Type483_B.field4343_Bf, out var value89))
		{
			field4180_A = value89.As<Type489_F>();
		}
		if (P_0.TryGetProperty(Type483_B.field4344_BG, out var value90))
		{
			field4181_A = value90.As<Type493_f>();
		}
		if (P_0.TryGetProperty(Type483_B.field4345_Bg, out var value91))
		{
			field4182_A = value91.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4346_BH, out var value92))
		{
			field4183_A = value92.As<ImmediateMesh>();
		}
		if (P_0.TryGetProperty(Type483_B.field4347_Bh, out var value93))
		{
			field4184_A = value93.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4348_BI, out var value94))
		{
			field4185_C = value94.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type483_B.field4349_Bi, out var value95))
		{
			field4186_A = value95.As<Tween>();
		}
	}

	[CompilerGenerated]
	private Vector3 Method3634_j()
	{
		return GrabPoint;
	}
}
