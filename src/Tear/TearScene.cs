using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_K;
using Recovered_a;
using Recovered_b;
using Recovered_d;
using ServisJaya;

namespace Recovered_c;

[ScriptPath("res://src/Tear/TearScene.cs")]
public class TearScene : Node3D
{
	public sealed class Type1371_A
	{
		public Type1185_x field13531_A;

		public Node3D field13532_A;

		public MeshInstance3D field13533_A;

		public MeshInstance3D field13534_a;

		public Transform3D field13535_A;

		public Aabb field13536_A;

		public int field13537_A;

		public int field13538_a = 1;

		public bool field13539_A;

		public Tween field13540_A;

		public float field13541_A;

		public string Node => field13531_A.Node;
	}

	private enum Mode
	{
		None,
		Pending,
		Turning,
		Rubbing,
		Holding,
		Probing,
		Tuning
	}

	public sealed class Type1373_B
	{
		public Type1371_A field13550_A;

		public bool field13551_A;

		public float field13552_A;

		public float field13553_a;

		public bool field13554_a;

		public bool field13555_B;
	}

	public sealed class Type1374_b
	{

		public Type1371_A field13556_A;

		public int field13557_A;

		public int[] field13558_A;

		public float[] field13559_A;

		public int field13560_a;

		public int field13561_B = -1;

		public float field13562_A;

		public bool field13563_A;

		public int Next
		{
			get
			{
				int num = Array.IndexOf(field13558_A, 0);
				if (num < 0)
				{
					return Array.IndexOf(field13558_A, 2);
				}
				return num;
			}
		}

		public int Done => field13558_A.Count((int P_0) => P_0 == 1);
	}

	public sealed class Type1376_C
	{
		public Type1312_v field13566_A;

		public float field13567_A;

		public float field13568_a;

		public float field13569_B;

		public float field13570_b;

		public float field13571_C;

		public bool field13572_A;

		public bool field13573_a;

		public bool field13574_B;
	}

	public class Type1377_c : MethodName
	{
		public static readonly StringName field13575_A = "Begin";

		public static readonly StringName field13576_a = "_ExitTree";

		public static readonly StringName field13577_B = "OnChanged";

		public static readonly StringName field13578_b = "StopLoops";

		public static readonly StringName field13579_C = "BuildWorld";

		public static readonly StringName field13580_c = "Overlay";

		public static readonly StringName field13581_D = "BuildThing";

		public static readonly StringName field13582_d = "RelTo";

		public static readonly StringName field13583_E = "BuildTray";

		public static readonly StringName field13584_e = "Normal";

		public static readonly StringName field13585_F = "TrayRot";

		public static readonly StringName field13586_f = "SyncLooks";

		public static readonly StringName field13587_G = "Facing";

		public static readonly StringName field13588_g = "RectOf";

		public static readonly StringName field13589_H = "_Process";

		public static readonly StringName field13590_h = "TurnTo";

		public static readonly StringName field13591_I = "TickMarks";

		public static readonly StringName field13592_i = "_UnhandledInput";

		public static readonly StringName field13593_J = "Mine";

		public static readonly StringName field13594_j = "Zoom";

		public static readonly StringName field13595_K = "Press";

		public static readonly StringName field13596_k = "Move";

		public static readonly StringName field13597_L = "Release";

		public static readonly StringName field13598_l = "StopWork";

		public static readonly StringName field13599_M = "SelectTool";

		public static readonly StringName field13600_m = "TickSpark";

		public static readonly StringName field13601_N = "StartDrop";

		public static readonly StringName field13602_n = "TickDrop";

		public static readonly StringName field13603_O = "DropNow";

		public static readonly StringName field13604_o = "CancelDrop";

		public static readonly StringName field13605_P = "EndRub";

		public static readonly StringName field13606_p = "RubBy";

		public static readonly StringName field13607_Q = "TickHold";

		public static readonly StringName field13608_q = "EndHold";

		public static readonly StringName field13609_R = "HoldTo";

		public static readonly StringName field13610_r = "LeaveLegs";

		public static readonly StringName field13611_S = "EndLegs";

		public static readonly StringName field13612_s = "TickLegs";

		public static readonly StringName field13613_T = "KeepGrip";

		public static readonly StringName field13614_t = "LegFingerDown";

		public static readonly StringName field13615_U = "LegFingerMove";

		public static readonly StringName field13616_u = "_Input";

		public static readonly StringName field13617_V = "WireTo";

		public static readonly StringName field13618_v = "LegsBy";

		public static readonly StringName field13619_W = "TickProbe";

		public static readonly StringName field13620_w = "EndProbe";

		public static readonly StringName field13621_X = "Test";

		public static readonly StringName field13622_x = "BuildDial";

		public static readonly StringName field13623_Y = "DialAt";

		public static readonly StringName field13624_y = "DialPoint";

		public static readonly StringName field13625_Z = "SetDial";

		public static readonly StringName field13626_z = "PickStation";

		public static readonly StringName field13627_aA = "TickTune";

		public static readonly StringName field13628_aa = "EndTune";

		public static readonly StringName field13629_aB = "StopTuneSound";

		public static readonly StringName field13630_ab = "BuildPicture";

		public static readonly StringName field13631_aC = "TickPicture";

		public static readonly StringName field13632_ac = "EndPicture";

		public static readonly StringName field13633_aD = "TuneBy";

		public static readonly StringName field13634_ad = "EndTest";

		public static readonly StringName field13635_aE = "TickLamp";

		public static readonly StringName field13636_ae = "Suspend";

		public static readonly StringName field13637_aF = "Finish";

		public static readonly StringName field13638_af = "Leave";
	}

	public class Type1378_D : PropertyName
	{
		public static readonly StringName field13639_A = "Hud";

		public static readonly StringName field13640_a = "Camera";

		public static readonly StringName field13641_B = "Tool";

		public static readonly StringName field13642_b = "Pointer";

		public static readonly StringName field13643_C = "Hold";

		public static readonly StringName field13644_c = "Testing";

		public static readonly StringName field13645_D = "CamPos";

		public static readonly StringName field13646_d = "BottomUsed";

		public static readonly StringName field13647_E = "TopUsed";

		public static readonly StringName field13648_e = "LeftUsed";

		public static readonly StringName field13649_F = "Settled";

		public static readonly StringName field13650_f = "PointerOnUi";

		public static readonly StringName field13651_G = "Nearness";

		public static readonly StringName field13652_g = "DropOffset";

		public static readonly StringName field13653_H = "DropTolerance";

		public static readonly StringName field13654_h = "DropLimit";

		public static readonly StringName field13655_I = "DropSpeed";

		public static readonly StringName field13656_i = "TurnSpeed";

		public static readonly StringName field13657_J = "RubOver";

		public static readonly StringName field13658_j = "IronTip";

		public static readonly StringName field13659_K = "WireTip";

		public static readonly StringName field13660_k = "IronGrip";

		public static readonly StringName field13661_L = "WireGrip";

		public static readonly StringName field13662_l = "IronDown";

		public static readonly StringName field13663_M = "WireOn";

		public static readonly StringName field13664_m = "IronHeld";

		public static readonly StringName field13665_N = "WireHeld";

		public static readonly StringName field13666_n = "WireMissing";

		public static readonly StringName field13667_O = "GreenAt";

		public static readonly StringName field13668_o = "OverAt";

		public static readonly StringName field13669_P = "FillMax";

		public static readonly StringName field13670_p = "LegsReady";

		public static readonly StringName field13671_Q = "ProbeLocked";

		public static readonly StringName field13672_q = "Dial";

		public static readonly StringName field13673_R = "TuneLock";

		public static readonly StringName field13674_r = "TuneDir";

		public static readonly StringName field13675_S = "TunePx";

		public static readonly StringName field13676_s = "TuneDb";

		public static readonly StringName field13677_T = "RollSpeed";

		public static readonly StringName field13678_t = "_rows";

		public static readonly StringName field13679_U = "_pivot";

		public static readonly StringName field13680_u = "_model";

		public static readonly StringName field13681_V = "_tray";

		public static readonly StringName field13682_v = "_glow";

		public static readonly StringName field13683_W = "_glowMat";

		public static readonly StringName field13684_w = "_hoverMat";

		public static readonly StringName field13685_X = "_nextMat";

		public static readonly StringName field13686_x = "_dial";

		public static readonly StringName field13687_Y = "_yaw";

		public static readonly StringName field13688_y = "_pitch";

		public static readonly StringName field13689_Z = "_yawTo";

		public static readonly StringName field13690_z = "_pitchTo";

		public static readonly StringName field13691_aA = "_dist";

		public static readonly StringName field13692_aa = "_distTo";

		public static readonly StringName field13693_aB = "_t";

		public static readonly StringName field13694_ab = "_closing";

		public static readonly StringName field13695_aC = "_mode";

		public static readonly StringName field13696_ac = "_pressAt";

		public static readonly StringName field13697_aD = "_last";

		public static readonly StringName field13698_ad = "_pinch";

		public static readonly StringName field13699_aE = "_lamp";

		public static readonly StringName field13700_ae = "_lampTo";

		public static readonly StringName field13701_aF = "_flicker";

		public static readonly StringName field13702_af = "_look";

		public static readonly StringName field13703_aG = "_camDist";

		public static readonly StringName field13704_ag = "_shift";

		public static readonly StringName field13705_aH = "_nextAge";

		public static readonly StringName field13706_ah = "_sparkLamp";

		public static readonly StringName field13707_aI = "_jolt";

		public static readonly StringName field13708_ai = "_rubWarned";

		public static readonly StringName field13709_aJ = "_ironTip";

		public static readonly StringName field13710_aj = "_wireTip";

		public static readonly StringName field13711_aK = "_sway";

		public static readonly StringName field13712_ak = "_ironPressed";

		public static readonly StringName field13713_aL = "_toolsSet";

		public static readonly StringName field13714_al = "_focus";

		public static readonly StringName field13715_aM = "_focusLen";

		public static readonly StringName field13716_am = "_focusTall";

		public static readonly StringName field13717_aN = "_alone";

		public static readonly StringName field13718_an = "_puff";

		public static readonly StringName field13719_aO = "_already";

		public static readonly StringName field13720_ao = "_focusAt";

		public static readonly StringName field13721_aP = "_block";

		public static readonly StringName field13722_ap = "_dialPrev";

		public static readonly StringName field13723_aQ = "_dialSpeed";

		public static readonly StringName field13724_aq = "_needle";

		public static readonly StringName field13725_aR = "_needleRest";

		public static readonly StringName field13726_ar = "_dialAxis";

		public static readonly StringName field13727_aS = "_dialMid";

		public static readonly StringName field13728_as = "_dialTravel";

		public static readonly StringName field13729_aT = "_tuneSound";

		public static readonly StringName field13730_at = "_crackle";

		public static readonly StringName field13731_aU = "_radioMine";

		public static readonly StringName field13732_au = "_screen";

		public static readonly StringName field13733_aV = "_screenMat";

		public static readonly StringName field13734_av = "_roll";

		public static readonly StringName field13735_aW = "_slip";

		public static readonly StringName field13736_aw = "_lines";

		public static readonly StringName field13737_aX = "_knock";
	}

	public class Type1379_d : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1384_G
	{
		public TearScene field13753_A;

		public Transform3D field13754_A;

		public Transform3D field13755_a;

		public Vector2 field13756_A;
	}

	public const float field13417_A = 120f;

	private const float field13418_a = 0.68f;

	private const float field13419_B = 0.34f;

	private const float field13420_b = 34f;

	private const float field13421_C = 0.04f;

	private const int field13422_A = 4;

	private int field13423_a = 5;

	private static readonly Vector3 field13424_A = new Vector3(0.055f, -0.012f, 0f);

	private static readonly Vector3 field13425_a = new Vector3(0.305f, -0.02f, 0f);

	[CompilerGenerated]
	private Type1308_t field13426_A;

	[CompilerGenerated]
	private Type1186_Y field13427_A;

	[CompilerGenerated]
	private TearHud field13428_A;

	[CompilerGenerated]
	private Camera3D field13429_A;

	[CompilerGenerated]
	private TearTool field13430_A;

	[CompilerGenerated]
	private Vector2? field13431_A;

	[CompilerGenerated]
	private Vector2 field13432_A;

	private readonly Dictionary<string, Type1371_A> field13433_A = new Dictionary<string, Type1371_A>();

	private Node3D field13434_A;

	private Node3D field13435_a;

	private Node3D field13436_B;

	private MeshInstance3D field13437_A;

	private StandardMaterial3D field13438_A;

	private StandardMaterial3D field13439_a;

	private StandardMaterial3D field13440_B;

	private OmniLight3D field13441_A;

	private float field13442_c;

	private float field13443_D;

	private float field13444_d;

	private float field13445_E;

	private float field13446_e = 0.68f;

	private float field13447_F = 0.68f;

	private float field13448_f;

	private bool field13449_A;

	private Mode field13450_A;

	private Vector2 field13451_a;

	private Vector2 field13452_B;

	private Type1371_A field13453_A;

	private Type1371_A field13454_a;

	private readonly Dictionary<int, Vector2> field13455_A = new Dictionary<int, Vector2>();

	private float field13456_G;

	[CompilerGenerated]
	private Type1373_B field13457_A;

	[CompilerGenerated]
	private float field13458_g = -1f;

	[CompilerGenerated]
	private Type1371_A field13459_B;

	[CompilerGenerated]
	private Type1371_A field13460_b;

	[CompilerGenerated]
	private bool field13461_a;

	private float field13462_H;

	private float field13463_h;

	private bool field13464_B;

	private const string field13465_A = "tube_hum_loop";

	private static readonly Vector3 field13466_B = new Vector3(0f, 0.26f, 1f).Normalized();

	private Vector3 field13467_b = field13424_A;

	private float field13468_I = 0.68f;

	[CompilerGenerated]
	private float field13469_i;

	[CompilerGenerated]
	private float field13470_J;

	[CompilerGenerated]
	private float field13471_j;

	private float field13472_K = -1f;

	private Type1371_A field13473_C;

	private Type1371_A field13474_c;

	private float field13475_k;

	[CompilerGenerated]
	private (string What, string Node) field13476_A;

	[CompilerGenerated]
	private (Type1371_A On, float Left, bool Shock) field13477_A;

	private OmniLight3D field13478_a;

	private float field13479_L;

	private const float field13480_l = 0.7f;

	[CompilerGenerated]
	private (Type1371_A On, string Text, bool Good, float Left) field13481_A;

	private const float field13482_M = 0.03f;

	private bool field13483_b;

	private const float field13484_m = 1.7f;

	[CompilerGenerated]
	private Type1374_b field13485_A;

	private Type1374_b field13486_a;

	public static readonly Vector2 field13487_b = new Vector2(0.77f, 0.64f).Normalized();

	public static readonly Vector2 field13488_C = new Vector2(-0.77f, 0.64f).Normalized();

	[CompilerGenerated]
	private bool field13489_C;

	[CompilerGenerated]
	private bool field13490_c;

	private Vector2 field13491_c;

	private Vector2 field13492_D;

	private Vector2 field13493_d;

	private bool field13494_D;

	private bool field13495_d;

	private float field13496_N;

	private float field13497_n = 0.05f;

	private float field13498_O = 0.03f;

	private float field13499_o;

	private float field13500_P;

	private float field13501_p;

	private Vector3 field13502_C;

	private readonly Dictionary<int, (int Role, Vector2 Off)> field13503_A = new Dictionary<int, (int, Vector2)>();

	private const float field13504_Q = 3.4f;

	private bool field13505_E;

	public const float field13506_q = 0.9f;

	[CompilerGenerated]
	private Type1371_A field13507_D;

	[CompilerGenerated]
	private (Type1371_A On, Type1313_W Wave, float T, float Left) field13508_A;

	[CompilerGenerated]
	private Type1376_C field13509_A;

	[CompilerGenerated]
	private float field13510_R = 0.22f;

	private const string field13511_a = "radio_tune_loop";

	private float field13512_r;

	private float field13513_S;

	private const float field13514_s = 0.2f;

	private const float field13515_T = 0.7f;

	private MeshInstance3D field13516_a;

	private Vector3 field13517_c;

	private Vector3 field13518_D;

	private Vector3 field13519_d;

	private float field13520_t;

	private float field13521_U;

	private float field13522_u;

	private bool field13523_e;

	public const float field13524_V = 440f;

	private MeshInstance3D field13525_B;

	private ShaderMaterial field13526_A;

	private float field13527_v;

	private float field13528_W;

	private float field13529_w;

	private float field13530_X;

	public Type1308_t Project
	{
		[CompilerGenerated]
		get
		{
			return field13426_A;
		}
		[CompilerGenerated]
		private set
		{
			field13426_A = value;
		}
	}

	public Type1186_Y Def
	{
		[CompilerGenerated]
		get
		{
			return field13427_A;
		}
		[CompilerGenerated]
		private set
		{
			field13427_A = value;
		}
	}

	public Type1190_y State => Project?.Tear;

	public TearHud Hud
	{
		[CompilerGenerated]
		get
		{
			return field13428_A;
		}
		[CompilerGenerated]
		private set
		{
			field13428_A = value;
		}
	}

	public Camera3D Camera
	{
		[CompilerGenerated]
		get
		{
			return field13429_A;
		}
		[CompilerGenerated]
		private set
		{
			field13429_A = value;
		}
	}

	public TearTool Tool
	{
		[CompilerGenerated]
		get
		{
			return field13430_A;
		}
		[CompilerGenerated]
		private set
		{
			field13430_A = value;
		}
	}

	public IReadOnlyDictionary<string, Type1371_A> Pieces => field13433_A;

	public Vector2? ScriptedPointer
	{
		[CompilerGenerated]
		get
		{
			return field13431_A;
		}
		[CompilerGenerated]
		set
		{
			field13431_A = value;
		}
	}

	public Vector2 Pointer
	{
		[CompilerGenerated]
		get
		{
			return field13432_A;
		}
		[CompilerGenerated]
		private set
		{
			field13432_A = value;
		}
	}

	private static Type1218_G Sim => Type841_x.Sim;

	public Type1373_B Dropping
	{
		[CompilerGenerated]
		get
		{
			return field13457_A;
		}
		[CompilerGenerated]
		private set
		{
			field13457_A = value;
		}
	}

	public float Hold
	{
		[CompilerGenerated]
		get
		{
			return field13458_g;
		}
		[CompilerGenerated]
		private set
		{
			field13458_g = value;
		}
	}

	public Type1371_A HoldOn
	{
		[CompilerGenerated]
		get
		{
			return field13459_B;
		}
		[CompilerGenerated]
		private set
		{
			field13459_B = value;
		}
	}

	public Type1371_A RubOn
	{
		[CompilerGenerated]
		get
		{
			return field13460_b;
		}
		[CompilerGenerated]
		private set
		{
			field13460_b = value;
		}
	}

	public bool Testing
	{
		[CompilerGenerated]
		get
		{
			return field13461_a;
		}
		[CompilerGenerated]
		private set
		{
			field13461_a = value;
		}
	}

	private static float Prop2752_K
	{
		get
		{
			if (!Type1045_v.Fast)
			{
				return 1f;
			}
			return 0.3f;
		}
	}

	private Vector3 CamPos => field13467_b + field13466_B * field13468_I;

	public float BottomUsed
	{
		[CompilerGenerated]
		get
		{
			return field13469_i;
		}
		[CompilerGenerated]
		set
		{
			field13469_i = value;
		}
	}

	public float TopUsed
	{
		[CompilerGenerated]
		get
		{
			return field13470_J;
		}
		[CompilerGenerated]
		set
		{
			field13470_J = value;
		}
	}

	public float LeftUsed
	{
		[CompilerGenerated]
		get
		{
			return field13471_j;
		}
		[CompilerGenerated]
		set
		{
			field13471_j = value;
		}
	}

	public bool Settled
	{
		get
		{
			if (Mathf.Abs(field13442_c - field13444_d) < 0.004f && Mathf.Abs(field13443_D - field13445_E) < 0.004f && Mathf.Abs(field13446_e - field13447_F) < 0.003f && field13433_A.Values.All((Type1371_A P_0) => !P_0.field13539_A))
			{
				Type1373_B dropping = Dropping;
				if (dropping == null || !dropping.field13554_a)
				{
					if (Working == null)
					{
						return field13496_N < 0.01f;
					}
					return field13496_N > 0.99f;
				}
			}
			return false;
		}
	}

	public (string What, string Node) Next
	{
		[CompilerGenerated]
		get
		{
			return field13476_A;
		}
		[CompilerGenerated]
		private set
		{
			field13476_A = value;
		}
	}

	public Type1371_A Hovered => field13454_a;

	public bool PointerOnUi => GetViewport()?.GuiGetHoveredControl() != null;

	public float Nearness => (0.68f - field13447_F) / 0.34f;

	public (Type1371_A On, float Left, bool Shock) Spark
	{
		[CompilerGenerated]
		get
		{
			return field13477_A;
		}
		[CompilerGenerated]
		private set
		{
			field13477_A = value;
		}
	}

	public (Type1371_A On, string Text, bool Good, float Left) Reading
	{
		[CompilerGenerated]
		get
		{
			return field13481_A;
		}
		[CompilerGenerated]
		private set
		{
			field13481_A = value;
		}
	}

	public float DropOffset
	{
		get
		{
			if (Dropping != null)
			{
				if (!Dropping.field13555_B)
				{
					return Mathf.Sin(Dropping.field13552_A * DropSpeed);
				}
				return Mathf.Wrap((float)Math.PI + Dropping.field13552_A * TurnSpeed, -(float)Math.PI, (float)Math.PI) / (float)Math.PI;
			}
			return 0f;
		}
	}

	public float DropTolerance
	{
		get
		{
			Type1373_B dropping = Dropping;
			if (dropping == null || !dropping.field13555_B)
			{
				return Mathf.Clamp(0.16f * (Sim?.Method12182_aE("pinset") ?? 1f), 0.08f, 0.4f);
			}
			return Mathf.Clamp(0.11f * (Sim?.Method12182_aE("pinset") ?? 1f), 0.06f, 0.26f);
		}
	}

	public float DropLimit
	{
		get
		{
			Type1373_B dropping = Dropping;
			if (dropping == null || !dropping.field13555_B)
			{
				return 0.72f;
			}
			return 0.5f;
		}
	}

	public (float Mark, float Stripe) DropAngles
	{
		get
		{
			Type1384_G type1384_G = default(Type1384_G);
			type1384_G.field13753_A = this;
			Type1373_B dropping = Dropping;
			if (dropping == null || !dropping.field13555_B)
			{
				return (Mark: (float)Math.PI / 2f, Stripe: (float)Math.PI / 2f);
			}
			type1384_G.field13754_A = field13435_a.GlobalTransform;
			type1384_G.field13755_a = dropping.field13550_A.field13535_A;
			type1384_G.field13756_A = Camera.UnprojectPosition(type1384_G.field13754_A * type1384_G.field13755_a.Origin);
			return (Mark: Method13838_A(type1384_G.field13755_a.Basis, ref type1384_G).Angle(), Stripe: Method13838_A(new Basis(Method13675_A(dropping.field13550_A.field13531_A.Face), DropOffset * (float)Math.PI) * type1384_G.field13755_a.Basis, ref type1384_G).Angle());
		}
	}

	private float DropSpeed => 3.4f / Mathf.Clamp(Sim?.Method12182_aE("pinset") ?? 1f, 0.7f, 1.8f);

	private float TurnSpeed => 2.2f / Mathf.Clamp(Sim?.Method12182_aE("pinset") ?? 1f, 0.7f, 1.8f);

	private static float RubNeed => 1500f * Mathf.Sqrt(Type976_p.UiScale);

	private float RubOver => 900f * Mathf.Clamp(Sim?.Method12182_aE("kuas") ?? 1f, 0.7f, 1.8f);

	public (float From, float To) HoldZone
	{
		get
		{
			float num = Mathf.Clamp(0.1f * (Sim?.Method12182_aE("solder") ?? 1f), 0.05f, 0.2f);
			return (From: 0.68f - num, To: 0.68f + num);
		}
	}

	public Type1374_b Working
	{
		[CompilerGenerated]
		get
		{
			return field13485_A;
		}
		[CompilerGenerated]
		private set
		{
			field13485_A = value;
		}
	}

	public Vector2 IronTip => field13491_c + field13493_d;

	public Vector2 WireTip => field13492_D;

	public static float GripLen
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return 0f;
			}
			return Type1419_p.FingerSize * 2.2f;
		}
	}

	public Vector2 IronGrip => IronTip + field13487_b * GripLen;

	public Vector2 WireGrip => WireTip + field13488_C * GripLen;

	public bool IronDown
	{
		[CompilerGenerated]
		get
		{
			return field13489_C;
		}
		[CompilerGenerated]
		private set
		{
			field13489_C = value;
		}
	}

	public bool WireOn
	{
		[CompilerGenerated]
		get
		{
			return field13490_c;
		}
		[CompilerGenerated]
		private set
		{
			field13490_c = value;
		}
	}

	public bool IronHeld => field13503_A.Values.Any(((int Role, Vector2 Off) f) => f.Role == 1);

	public bool WireHeld => field13503_A.Values.Any(((int Role, Vector2 Off) f) => f.Role == 2);

	public bool WireMissing => field13499_o > 0.35f;

	public float GreenAt => Sim.Diff.HdmiDwell;

	public float OverAt => GreenAt + 0.42f * Mathf.Clamp(Sim.Method12182_aE("solder"), 0.7f, 1.8f);

	public float FillMax => OverAt + 0.5f;

	public bool LegsReady
	{
		get
		{
			if (Working != null && field13496_N > 0.97f && Mathf.Abs(field13442_c - field13444_d) < 0.01f)
			{
				return Mathf.Abs(field13443_D - field13445_E) < 0.01f;
			}
			return false;
		}
	}

	public Type1371_A ProbeOn
	{
		[CompilerGenerated]
		get
		{
			return field13507_D;
		}
		[CompilerGenerated]
		private set
		{
			field13507_D = value;
		}
	}

	public (Type1371_A On, Type1313_W Wave, float T, float Left) Scoped
	{
		[CompilerGenerated]
		get
		{
			return field13508_A;
		}
		[CompilerGenerated]
		private set
		{
			field13508_A = value;
		}
	}

	public bool ProbeLocked
	{
		get
		{
			if (Scoped.On != null)
			{
				return Scoped.T >= 0.9f;
			}
			return false;
		}
	}

	public Type1376_C Tuning
	{
		[CompilerGenerated]
		get
		{
			return field13509_A;
		}
		[CompilerGenerated]
		private set
		{
			field13509_A = value;
		}
	}

	public float Dial
	{
		[CompilerGenerated]
		get
		{
			return field13510_R;
		}
		[CompilerGenerated]
		private set
		{
			field13510_R = value;
		}
	}

	public float TuneLock => ((Sim.TearHints >= 2) ? 0.06f : ((Sim.TearHints == 1) ? 0.04f : 0.028f)) * (Type976_p.IsMobile ? 1.3f : 1f);

	public Vector2 TuneDir
	{
		get
		{
			if (field13516_a == null)
			{
				return Vector2.Right;
			}
			Vector2 vector = Method13803_E(1f) - Method13803_E(0f);
			if (!(vector.LengthSquared() < 1f))
			{
				return vector.Normalized();
			}
			return Vector2.Right;
		}
	}

	public float TunePx
	{
		get
		{
			if (field13516_a != null)
			{
				return Mathf.Max(Method13803_E(1f).DistanceTo(Method13803_E(0f)), 300f) * 1.6f;
			}
			return 440f;
		}
	}

	private static string TuneTrack
	{
		get
		{
			if (Type841_x.Audio?.Method556_A("music", "music_radio", true) == null)
			{
				return "music_shop_b";
			}
			return "music_radio";
		}
	}

	private float TuneDb
	{
		get
		{
			if (!(Tuning?.field13566_A.Layer == "resistor"))
			{
				return ShopScene.field18056_l + 3f;
			}
			return -27f;
		}
	}

	public float RollSpeed
	{
		get
		{
			Type1376_C tuning = Tuning;
			if (tuning != null && tuning.field13574_B)
			{
				if (!tuning.field13572_A)
				{
					if (!(Mathf.Abs(Dial - tuning.field13567_A) > TuneLock))
					{
						return 0f;
					}
					return (float)Mathf.Sign(Dial - tuning.field13567_A) * (0.22f + 2.6f * (Mathf.Abs(Dial - tuning.field13567_A) - TuneLock));
				}
				return Method13815_A(tuning);
			}
			return 0f;
		}
	}

	public void Method13665_A()
	{
		Project = Sim.Project;
		Def = Type1191_Z.Method11424_A(Project);
		Sim.Method12010_aG();
		base.Position = new Vector3(0f, 120f, 0f);
		Pointer = GetViewport().GetVisibleRect().Size * 0.5f;
		Method13670_b();
		Method13672_C();
		Method13674_c();
		foreach (Type1371_A value in field13433_A.Values)
		{
			Method13678_a(value);
		}
		Method13679_D();
		field13442_c = (field13444_d = Mathf.DegToRad(-24f));
		field13443_D = (field13445_E = Mathf.DegToRad(9f));
		Hud = new TearHud(this)
		{
			Name = "TearHud"
		};
		Type841_x.Root.HudLayer.AddChild(Hud, forceReadableName: false, InternalMode.Disabled);
		Type814_X.F(Method13667_a);
	}

	public override void _ExitTree()
	{
		Type814_X.f(Method13667_a);
		Method13668_B();
		if (Hud != null && GodotObject.IsInstanceValid(Hud))
		{
			Hud.QueueFree();
		}
		Hud = null;
	}

	private void Method13667_a()
	{
		if (!field13449_A && State != null)
		{
			Method13679_D();
			field13475_k = 0f;
			Hud?.Method13542_d();
		}
	}

	private void Method13668_B()
	{
		Method13813_K();
		Type841_x.Audio?.Method566_a("brush_loop");
		Type841_x.Audio?.Method566_a("solder_sizzle_loop");
		Type841_x.Audio?.Method566_a("tube_hum_loop");
	}

	private void Method13670_b()
	{
		int num = Type841_x.Settings?.Quality ?? 2;
		bool phoneBuild = Type976_p.PhoneBuild;
		Camera = new Camera3D
		{
			Name = "TearCamera",
			Fov = 34f,
			Near = 0.02f,
			Far = 8f,
			Current = true
		};
		AddChild(Camera, forceReadableName: false, InternalMode.Disabled);
		Camera.Environment = new Godot.Environment
		{
			BackgroundMode = Godot.Environment.BGMode.Color,
			BackgroundColor = new Color("#211C1A"),
			AmbientLightSource = Godot.Environment.AmbientSource.Color,
			AmbientLightColor = new Color("#8A7C72"),
			AmbientLightEnergy = 0.75f,
			TonemapMode = (Godot.Environment.ToneMapper)(Type976_p.PlainLook ? 0 : 2),
			TonemapExposure = 0.95f,
			TonemapWhite = 2.4f,
			SsaoEnabled = (num >= 1 && !phoneBuild),
			SsaoRadius = 0.03f,
			SsaoIntensity = 1.6f,
			GlowEnabled = (num >= 1 && !phoneBuild),
			GlowIntensity = 0.4f,
			GlowStrength = 0.9f,
			GlowHdrThreshold = 1.1f,
			GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Screen,
			AdjustmentEnabled = !Type976_p.PlainLook,
			AdjustmentContrast = 1.06f,
			AdjustmentSaturation = 0.95f
		};
		DirectionalLight3D directionalLight3D = new DirectionalLight3D
		{
			Name = "Key",
			LightColor = new Color("#FFE6C2"),
			LightEnergy = 1.15f,
			ShadowEnabled = ((!phoneBuild || num >= 1) && !Type976_p.NoShadows),
			ShadowBias = 0.01f,
			ShadowNormalBias = 0.6f,
			ShadowBlur = 1.4f,
			ShadowOpacity = 0.8f,
			DirectionalShadowMode = DirectionalLight3D.ShadowMode.Orthogonal,
			DirectionalShadowMaxDistance = 2.2f
		};
		AddChild(directionalLight3D, forceReadableName: false, InternalMode.Disabled);
		directionalLight3D.Basis = Basis.LookingAt(-new Vector3(-0.5f, 0.85f, 0.55f).Normalized(), Vector3.Up);
		DirectionalLight3D directionalLight3D2 = new DirectionalLight3D
		{
			Name = "Head",
			LightColor = new Color("#F2EEE6"),
			LightEnergy = 0.75f,
			ShadowEnabled = false,
			LightSpecular = 0.2f
		};
		AddChild(directionalLight3D2, forceReadableName: false, InternalMode.Disabled);
		directionalLight3D2.Basis = Basis.LookingAt(-new Vector3(0.12f, 0.2f, 1f).Normalized(), Vector3.Up);
		DirectionalLight3D directionalLight3D3 = new DirectionalLight3D
		{
			Name = "Rim",
			LightColor = new Color("#C9D6F0"),
			LightEnergy = 0.3f,
			ShadowEnabled = false,
			LightSpecular = 0f
		};
		AddChild(directionalLight3D3, forceReadableName: false, InternalMode.Disabled);
		directionalLight3D3.Basis = Basis.LookingAt(-new Vector3(0.7f, 0.3f, -0.6f).Normalized(), Vector3.Up);
		StandardMaterial3D materialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#7A563A"),
			Roughness = 0.85f
		};
		AddChild(new MeshInstance3D
		{
			Name = "Desk",
			Mesh = new BoxMesh
			{
				Size = new Vector3(2.4f, 0.04f, 1.4f)
			},
			Position = new Vector3(0f, -0.235f, -0.2f),
			MaterialOverride = materialOverride
		}, forceReadableName: false, InternalMode.Disabled);
		StandardMaterial3D materialOverride2 = new StandardMaterial3D
		{
			AlbedoColor = new Color("#3F6B58"),
			Roughness = 0.9f
		};
		AddChild(new MeshInstance3D
		{
			Name = "Mat",
			Mesh = new BoxMesh
			{
				Size = new Vector3(0.62f, 0.004f, 0.44f)
			},
			Position = new Vector3(0f, -0.213f, 0f),
			MaterialOverride = materialOverride2
		}, forceReadableName: false, InternalMode.Disabled);
		StandardMaterial3D materialOverride3 = new StandardMaterial3D
		{
			AlbedoColor = new Color("#7D5244"),
			Roughness = 0.95f
		};
		AddChild(new MeshInstance3D
		{
			Name = "Wall",
			Mesh = new BoxMesh
			{
				Size = new Vector3(3.2f, 1.6f, 0.05f)
			},
			Position = new Vector3(0f, 0.4f, -0.85f),
			MaterialOverride = materialOverride3
		}, forceReadableName: false, InternalMode.Disabled);
		field13439_a = Method13671_A(new Color(1f, 1f, 1f, 0.16f));
		field13440_B = Method13671_A(new Color(Type1419_p.field13943_E, 0.4f));
	}

	private static StandardMaterial3D Method13671_A(Color P_0)
	{
		return new StandardMaterial3D
		{
			AlbedoColor = P_0,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled,
			NoDepthTest = false
		};
	}

	private void Method13672_C()
	{
		field13434_A = new Node3D
		{
			Name = "Pivot"
		};
		AddChild(field13434_A, forceReadableName: false, InternalMode.Disabled);
		field13435_a = Type1080_A.Method10167_A(Def.Model) ?? new Node3D();
		field13435_a.Name = "Thing";
		field13434_A.AddChild(field13435_a, forceReadableName: false, InternalMode.Disabled);
		field13435_a.Scale = Vector3.One * Def.Scale;
		if (field13435_a.FindChild("Body", recursive: true, owned: false) is MeshInstance3D meshInstance3D)
		{
			field13435_a.Position = -(Def.Scale * (Method13673_A(field13435_a, meshInstance3D) * meshInstance3D.GetAabb().GetCenter()));
		}
		int num = 0;
		Type1185_x[] parts = Def.Parts;
		foreach (Type1185_x type1185_x in parts)
		{
			if (!(field13435_a.FindChild(type1185_x.Node, recursive: true, owned: false) is Node3D node3D))
			{
				continue;
			}
			Node3D node3D2 = new Node3D
			{
				Name = type1185_x.Node + "_Piece"
			};
			field13435_a.AddChild(node3D2, forceReadableName: false, InternalMode.Disabled);
			node3D2.Transform = Method13673_A(field13435_a, node3D);
			node3D.GetParent().RemoveChild(node3D);
			node3D2.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			node3D.Transform = Transform3D.Identity;
			Type1371_A type1371_A = new Type1371_A
			{
				field13531_A = type1185_x,
				field13532_A = node3D2,
				field13533_A = (node3D as MeshInstance3D),
				field13535_A = node3D2.Transform
			};
			type1371_A.field13536_A = type1371_A.field13533_A?.GetAabb() ?? new Aabb(-Vector3.One * 0.005f, Vector3.One * 0.01f);
			if (type1185_x.Kind == TearKind.Socket && Def.Looks.TryGetValue(type1185_x.Layer, out (string, string) value) && value.Item2 == type1185_x.Node && field13435_a.FindChild(value.Item1, recursive: true, owned: false) is MeshInstance3D meshInstance3D2)
			{
				Transform3D transform = node3D2.Transform.AffineInverse() * Method13673_A(field13435_a, meshInstance3D2);
				meshInstance3D2.GetParent().RemoveChild(meshInstance3D2);
				node3D2.AddChild(meshInstance3D2, forceReadableName: false, InternalMode.Disabled);
				meshInstance3D2.Transform = transform;
				type1371_A.field13534_a = meshInstance3D2;
			}
			if (!type1185_x.Stays)
			{
				type1371_A.field13538_a = ((!((Method13676_a(type1185_x.Face) * type1371_A.field13536_A.Size).Abs().X > 0.07f)) ? 1 : 2);
				if (num % 4 + type1371_A.field13538_a > 4)
				{
					num += 4 - num % 4;
				}
				type1371_A.field13537_A = num;
				num += type1371_A.field13538_a;
			}
			field13433_A[type1185_x.Node] = type1371_A;
		}
		field13423_a = Math.Max(5, (num + 4 - 1) / 4);
		Method13801_i();
		Method13814_k();
		field13437_A = field13435_a.FindChild("Glow", recursive: true, owned: false) as MeshInstance3D;
		if (field13437_A != null)
		{
			field13438_A = new StandardMaterial3D
			{
				AlbedoColor = new Color("#CFC29A"),
				Roughness = 0.45f,
				EmissionEnabled = true,
				Emission = new Color("#FFC56A"),
				EmissionEnergyMultiplier = 0f
			};
			field13437_A.MaterialOverride = field13438_A;
			field13441_A = new OmniLight3D
			{
				Name = "DialLamp",
				LightColor = new Color("#FFC56A"),
				LightEnergy = 0f,
				OmniRange = 0.16f,
				OmniAttenuation = 1.2f,
				ShadowEnabled = false
			};
			field13437_A.AddChild(field13441_A, forceReadableName: false, InternalMode.Disabled);
			field13441_A.Position = new Vector3(0f, 0f, 0.03f);
		}
	}

	private static Transform3D Method13673_A(Node3D P_0, Node3D P_1)
	{
		Transform3D transform3D = Transform3D.Identity;
		Node node = P_1;
		while (node != null && node != P_0)
		{
			if (node is Node3D node3D)
			{
				transform3D = node3D.Transform * transform3D;
			}
			node = node.GetParent();
		}
		return transform3D;
	}

	private void Method13674_c()
	{
		field13436_B = new Node3D
		{
			Name = "Tray",
			Position = field13425_a
		};
		AddChild(field13436_B, forceReadableName: false, InternalMode.Disabled);
		field13436_B.Rotation = new Vector3(Mathf.DegToRad(-14f), Mathf.DegToRad(-10f), 0f);
		StandardMaterial3D materialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#2E3A44"),
			Roughness = 0.9f
		};
		StandardMaterial3D materialOverride2 = new StandardMaterial3D
		{
			AlbedoColor = new Color("#1E262D"),
			Roughness = 0.8f
		};
		float num = 0.174f;
		float num2 = (float)field13423_a * 0.04f + 0.014f;
		field13436_B.AddChild(new MeshInstance3D
		{
			Name = "Board",
			Mesh = new BoxMesh
			{
				Size = new Vector3(num, num2, 0.006f)
			},
			Position = new Vector3(0f, 0f, -0.003f),
			MaterialOverride = materialOverride
		}, forceReadableName: false, InternalMode.Disabled);
		field13436_B.AddChild(new MeshInstance3D
		{
			Name = "Rim",
			Mesh = new BoxMesh
			{
				Size = new Vector3(num + 0.01f, num2 + 0.01f, 0.004f)
			},
			Position = new Vector3(0f, 0f, -0.006f),
			MaterialOverride = materialOverride2
		}, forceReadableName: false, InternalMode.Disabled);
		StandardMaterial3D materialOverride3 = new StandardMaterial3D
		{
			AlbedoColor = new Color("#44535F"),
			Roughness = 0.9f
		};
		for (int i = 1; i < field13423_a; i++)
		{
			field13436_B.AddChild(new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(num - 0.016f, 0.0012f, 0.0006f)
				},
				Position = new Vector3(0f, ((float)field13423_a * 0.5f - (float)i) * 0.04f, 0.0003f),
				MaterialOverride = materialOverride3
			}, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private static Vector3 Method13675_A(TearFace P_0)
	{
		return P_0 switch
		{
			TearFace.Front => Vector3.Back, 
			TearFace.Back => Vector3.Forward, 
			TearFace.Bottom => Vector3.Down, 
			_ => Vector3.Up, 
		};
	}

	private static Basis Method13676_a(TearFace P_0)
	{
		return P_0 switch
		{
			TearFace.Back => new Basis(Vector3.Up, (float)Math.PI), 
			TearFace.Bottom => new Basis(Vector3.Right, -(float)Math.PI / 2f), 
			TearFace.Top => new Basis(Vector3.Right, (float)Math.PI / 2f), 
			_ => Basis.Identity, 
		};
	}

	private Transform3D Method13677_A(Type1371_A P_0)
	{
		Basis basis = Method13676_a(P_0.field13531_A.Face);
		Vector3 vector = (basis * P_0.field13536_A.Size).Abs();
		float num = Mathf.Clamp(Mathf.Min(0.04f * (float)P_0.field13538_a * 0.82f / Mathf.Max(vector.X, 0.0001f), 0.032f / Mathf.Max(vector.Y, 0.0001f)), 0.085f, 2.2f);
		Basis basis2 = basis.Scaled(Vector3.One * num);
		int num2 = P_0.field13537_A % 4;
		int num3 = P_0.field13537_A / 4;
		Vector3 vector2 = new Vector3(((float)num2 + (float)P_0.field13538_a * 0.5f - 2f) * 0.04f, ((float)field13423_a * 0.5f - (float)num3 - 0.5f) * 0.04f, Mathf.Min(vector.Z * num * 0.5f, 0.012f) + 0.002f);
		return new Transform3D(basis2, vector2 - basis2 * P_0.field13536_A.GetCenter());
	}

	private void Method13678_a(Type1371_A P_0)
	{
		P_0.field13540_A?.Kill();
		P_0.field13539_A = false;
		bool flag = State.Off.Contains(P_0.Node);
		Node3D node3D = (flag ? field13436_B : field13435_a);
		if (P_0.field13532_A.GetParent() != node3D)
		{
			P_0.field13532_A.Reparent(node3D, keepGlobalTransform: false);
		}
		P_0.field13532_A.Transform = (flag ? Method13677_A(P_0) : P_0.field13535_A);
	}

	public void Method13679_D()
	{
		List<string> layers = Project.Item.Layers;
		foreach (Type1371_A value in field13433_A.Values)
		{
			switch (value.field13531_A.Kind)
			{
			case TearKind.Socket:
			{
				bool flag = value.field13534_a != null && Type1191_Z.Method11426_A(Project, value.field13531_A.Layer) == value.Node && Sim.Method12016_t(value.Node) == 0;
				if (value.field13534_a != null)
				{
					value.field13534_a.Visible = flag;
				}
				if (value.field13533_A != null)
				{
					value.field13533_A.Visible = !flag;
				}
				break;
			}
			case TearKind.Rub:
			{
				float valueOrDefault = State.Rub.GetValueOrDefault(value.Node);
				value.field13532_A.Visible = layers.Contains(value.field13531_A.Layer) && valueOrDefault < 1f;
				float num = Mathf.Lerp(1f, 0.35f, valueOrDefault);
				value.field13532_A.Transform = new Transform3D(value.field13535_A.Basis.Scaled(Vector3.One * num), value.field13535_A.Origin);
				break;
			}
			}
		}
		foreach (var (item, tuple2) in Def.Looks)
		{
			if (!field13433_A.ContainsKey(tuple2.Item2))
			{
				bool flag2 = layers.Contains(item) && !State.Fixed.Contains(item);
				if (field13435_a.FindChild(tuple2.Item1, recursive: true, owned: false) is Node3D node3D)
				{
					node3D.Visible = flag2;
				}
				if (field13435_a.FindChild(tuple2.Item2, recursive: true, owned: false) is Node3D node3D2)
				{
					node3D2.Visible = !flag2;
				}
			}
		}
	}

	public float Method13687_B(TearFace P_0)
	{
		return (field13434_A.Basis * Method13675_A(P_0)).Dot(field13466_B);
	}

	public bool Method13688_B(Type1371_A P_0)
	{
		if (P_0 == null || State.Off.Contains(P_0.Node) || !P_0.field13532_A.Visible)
		{
			return false;
		}
		foreach (string item in Type1191_Z.Method11428_A(Def, P_0.Node))
		{
			Type1185_x type1185_x = Def.Method11380_A(item);
			if (type1185_x != null && type1185_x.Kind != TearKind.Screw && !State.Off.Contains(item))
			{
				return false;
			}
		}
		return Method13687_B(P_0.field13531_A.Face) > 0.3f;
	}

	public Rect2 Method13689_A(Type1371_A P_0, float P_1 = 34f)
	{
		if (Type976_p.IsMobile)
		{
			P_1 = Mathf.Max(P_1, 46f);
		}
		Transform3D globalTransform = P_0.field13532_A.GlobalTransform;
		Rect2 result = default(Rect2);
		for (int i = 0; i < 8; i++)
		{
			Vector2 vector = Camera.UnprojectPosition(globalTransform * P_0.field13536_A.GetEndpoint(i));
			result = ((i == 0) ? new Rect2(vector, Vector2.Zero) : result.Expand(vector));
		}
		if (result.Size.X < P_1)
		{
			result = result.GrowIndividual((P_1 - result.Size.X) * 0.5f, 0f, (P_1 - result.Size.X) * 0.5f, 0f);
		}
		if (result.Size.Y < P_1)
		{
			result = result.GrowIndividual(0f, (P_1 - result.Size.Y) * 0.5f, 0f, (P_1 - result.Size.Y) * 0.5f);
		}
		return result;
	}

	public Rect2 Method13690_A(string P_0)
	{
		if (!field13433_A.TryGetValue(P_0, out var value))
		{
			return default(Rect2);
		}
		return Method13689_A(value);
	}

	public Type1371_A Method13691_A(Vector2 P_0)
	{
		float num = (Type976_p.IsMobile ? 14f : 4f);
		Type1371_A result = null;
		float num2 = float.MaxValue;
		foreach (Type1371_A value in field13433_A.Values)
		{
			if (value.field13539_A)
			{
				continue;
			}
			bool flag = State.Off.Contains(value.Node);
			if (!flag && !Method13688_B(value))
			{
				continue;
			}
			bool flag2 = flag;
			if (flag2)
			{
				TearKind kind = value.field13531_A.Kind;
				bool flag3 = (uint)(kind - 4) <= 1u;
				flag2 = flag3;
			}
			if (flag2 || (value.field13531_A.Kind == TearKind.Joint && (!Project.Item.Layers.Contains(value.field13531_A.Layer) || State.Fixed.Contains(value.field13531_A.Layer))))
			{
				continue;
			}
			Rect2 rect = Method13689_A(value);
			if (rect.Grow(num).HasPoint(P_0))
			{
				float area = rect.Area;
				if (area < num2)
				{
					num2 = area;
					result = value;
				}
			}
		}
		return result;
	}

	public override void _Process(double P_0)
	{
		if (State == null)
		{
			return;
		}
		float num = (float)Math.Min(P_0, 0.1);
		field13448_f += num;
		Vector2 size = GetViewport().GetVisibleRect().Size;
		float num2 = size.X / Mathf.Max(1f, size.Y);
		float num3 = ((num2 < 1.7677778f) ? Mathf.Min(80f, Mathf.RadToDeg(2f * Mathf.Atan(Mathf.Tan(Mathf.DegToRad(34f) * 0.5f) * 1.7777778f / Mathf.Max(0.5f, num2)))) : 34f);
		if (!Mathf.IsEqualApprox(Camera.Fov, num3))
		{
			Camera.Fov = num3;
		}
		float weight = 1f - Mathf.Exp(-14f * num);
		field13442_c = Mathf.Lerp(field13442_c, field13444_d, weight);
		field13443_D = Mathf.Lerp(field13443_D, field13445_E, weight);
		field13446_e = Mathf.Lerp(field13446_e, field13447_F, weight);
		field13434_A.Basis = new Basis(Vector3.Right, field13443_D) * new Basis(Vector3.Up, field13442_c);
		float num4 = Mathf.Clamp(1f - BottomUsed, 0.6f, 1f);
		field13468_I = field13446_e * Mathf.Max(1f, 0.86f / num4);
		float num5 = 2f * field13468_I * Mathf.Tan(Mathf.DegToRad(Camera.Fov) * 0.5f);
		field13467_b = field13424_A + Vector3.Down * (BottomUsed * 0.5f * num5);
		float num6 = 0f;
		if (LeftUsed > 0f)
		{
			float num7 = Mathf.Max(0.01f, num5 * num2);
			float num8 = 0.5f - field13424_A.X / num7;
			float num9 = 0.5f + (field13425_a.X - 0.092f - field13424_A.X) / num7;
			num6 = Mathf.Clamp((0.5f * (LeftUsed + num9) - num8) * num7, 0f, 0.12f);
		}
		field13472_K = ((field13472_K < 0f && LeftUsed > 0f) ? num6 : Mathf.Lerp(Mathf.Max(0f, field13472_K), num6, weight));
		field13434_A.Position = new Vector3(field13472_K, 0f, 0f);
		if (field13496_N > 0f)
		{
			float weight2 = Mathf.SmoothStep(0f, 1f, field13496_N);
			if (Working != null)
			{
				field13502_C = ToLocal(Working.field13556_A.field13532_A.GlobalTransform * Working.field13556_A.field13536_A.GetCenter());
			}
			float num10 = Mathf.Tan(Mathf.DegToRad(Camera.Fov) * 0.5f);
			float num11 = Mathf.Clamp(1f - TopUsed - 0.05f, 0.5f, 1f);
			float num12 = Mathf.Max(field13497_n / (0.92f * num10 * num2), field13498_O / (0.5f * num11 * 2f * num10));
			Vector3 to = field13502_C + Vector3.Up * (Mathf.Max(0f, TopUsed - 0.05f) * 0.5f * 2f * num12 * num10);
			field13467_b = field13467_b.Lerp(to, weight2);
			field13468_I = Mathf.Lerp(field13468_I, num12, weight2);
		}
		Vector3 vector = ((field13479_L > 0f) ? (new Vector3(Mathf.Sin(field13448_f * 91f), Mathf.Sin(field13448_f * 67f + 1f), 0f) * (0.006f * field13479_L)) : Vector3.Zero);
		Camera.Position = CamPos + vector;
		Camera.LookAt(ToGlobal(field13467_b), Vector3.Up);
		if (Reading.Left > 0f)
		{
			(Type1371_A, string, bool, float) reading = Reading;
			reading.Item4 -= num;
			Reading = reading;
		}
		Method13734_b(num);
		Method13745_C(num);
		Method13775_c(num);
		Method13791_D(num);
		Method13811_F(num);
		Method13817_f(num);
		Method13715_B(num);
		Method13822_g(num);
		Method13697_A(num);
	}

	public void Method13694_A(TearFace P_0, bool P_1 = false)
	{
		float num = ((P_0 == TearFace.Back) ? ((float)Math.PI) : 0f);
		float num2 = P_0 switch
		{
			TearFace.Bottom => Mathf.DegToRad(-72f), 
			TearFace.Top => Mathf.DegToRad(60f), 
			_ => Mathf.DegToRad(6f), 
		};
		if (P_0 == TearFace.Back)
		{
			num += Mathf.DegToRad(12f);
		}
		field13444_d = num + (float)Math.PI * 2f * Mathf.Round((field13444_d - num) / ((float)Math.PI * 2f));
		field13445_E = num2;
		if (P_1)
		{
			field13442_c = field13444_d;
			field13443_D = field13445_E;
		}
	}

	private void Method13697_A(float P_0)
	{
		Type1371_A type1371_A = null;
		if (!Type976_p.IsMobile && Sim.TearHints >= 1 && field13450_A == Mode.None && Dropping == null && !Testing && Working == null && !PointerOnUi)
		{
			type1371_A = Method13691_A(Pointer);
		}
		field13454_a = type1371_A;
		Type1371_A type1371_A2 = null;
		if ((field13475_k -= P_0) <= 0f)
		{
			field13475_k = 0.25f;
			Next = Sim.Method12041_aI();
		}
		if (Sim.TearHints >= 2 && Dropping == null && !Testing && Next.Node != null && field13433_A.TryGetValue(Next.Node, out var value))
		{
			type1371_A2 = value;
		}
		if (type1371_A2 != field13474_c || type1371_A != field13473_C)
		{
			Method13698_A(field13474_c, null);
			Method13698_A(field13473_C, null);
			field13474_c = type1371_A2;
			field13473_C = type1371_A;
			Method13698_A(type1371_A2, field13440_B);
			if (type1371_A != null && type1371_A != type1371_A2)
			{
				Method13698_A(type1371_A, field13439_a);
			}
		}
		field13440_B.AlbedoColor = new Color(Type1419_p.field13943_E, 0.25f + 0.2f * Mathf.Sin(field13448_f * 5f));
		foreach (Type1371_A value2 in field13433_A.Values)
		{
			if (value2.field13541_A > 0f)
			{
				value2.field13541_A = Mathf.Max(0f, value2.field13541_A - P_0);
			}
		}
	}

	private static void Method13698_A(Type1371_A P_0, Material P_1)
	{
		if (P_0 != null)
		{
			if (P_0.field13533_A != null)
			{
				P_0.field13533_A.MaterialOverlay = P_1;
			}
			if (P_0.field13534_a != null)
			{
				P_0.field13534_a.MaterialOverlay = P_1;
			}
		}
	}

	public override void _UnhandledInput(InputEvent P_0)
	{
		if (P_0 is InputEventScreenTouch { Pressed: false } inputEventScreenTouch)
		{
			field13455_A.Remove(inputEventScreenTouch.Index);
		}
		if (field13449_A || State == null || Type1422_Q.AnyOpen)
		{
			return;
		}
		GameRoot root = Type841_x.Root;
		if ((root != null && root.Transitioning) || Hud == null || Hud.CardUp)
		{
			return;
		}
		InputEvent inputEvent;
		if (Working != null)
		{
			inputEvent = P_0;
			if (inputEvent is InputEventScreenTouch inputEventScreenTouch2)
			{
				if (inputEventScreenTouch2.Pressed && Type976_p.IsMobile)
				{
					Method13780_A(inputEventScreenTouch2.Index, inputEventScreenTouch2.Position);
				}
			}
			else if (inputEvent is InputEventMouseButton inputEventMouseButton)
			{
				if (inputEventMouseButton.ButtonIndex == MouseButton.Left && !Type976_p.IsMobile && Method13702_a(inputEventMouseButton.Position))
				{
					Pointer = inputEventMouseButton.Position;
					field13494_D = inputEventMouseButton.Pressed;
				}
			}
			else if (inputEvent is InputEventMouseMotion inputEventMouseMotion && !Type976_p.IsMobile && Method13702_a(inputEventMouseMotion.Position))
			{
				Pointer = inputEventMouseMotion.Position;
			}
			return;
		}
		inputEvent = P_0;
		if (!(inputEvent is InputEventScreenTouch inputEventScreenTouch3))
		{
			if (!(inputEvent is InputEventScreenDrag inputEventScreenDrag))
			{
				if (inputEvent is InputEventMouseButton { ButtonIndex: var buttonIndex } inputEventMouseButton2)
				{
					MouseButton num = buttonIndex - 1;
					if ((ulong)num > 4uL)
					{
						return;
					}
					switch (num)
					{
					case MouseButton.Middle:
						if (inputEventMouseButton2.Pressed)
						{
							Method13703_a(0.12f);
						}
						break;
					case MouseButton.WheelUp:
						if (inputEventMouseButton2.Pressed)
						{
							Method13703_a(-0.12f);
						}
						break;
					case MouseButton.None:
						if (Method13702_a(inputEventMouseButton2.Position))
						{
							Pointer = inputEventMouseButton2.Position;
							if (inputEventMouseButton2.Pressed)
							{
								Method13705_B(inputEventMouseButton2.Position);
							}
							else
							{
								Method13707_C(inputEventMouseButton2.Position);
							}
						}
						break;
					case MouseButton.Left:
					case MouseButton.Right:
						break;
					}
				}
				else if (inputEvent is InputEventMouseMotion inputEventMouseMotion2 && Method13702_a(inputEventMouseMotion2.Position))
				{
					Pointer = inputEventMouseMotion2.Position;
					Method13706_b(inputEventMouseMotion2.Position);
				}
			}
			else
			{
				if (!Type976_p.IsMobile)
				{
					return;
				}
				field13455_A[inputEventScreenDrag.Index] = inputEventScreenDrag.Position;
				if (field13455_A.Count == 2)
				{
					Vector2[] array = field13455_A.Values.ToArray();
					float num2 = array[0].DistanceTo(array[1]);
					if (field13456_G > 1f)
					{
						Method13703_a((num2 - field13456_G) / 320f);
					}
					field13456_G = num2;
				}
			}
		}
		else if (Type976_p.IsMobile)
		{
			if (inputEventScreenTouch3.Pressed)
			{
				field13455_A[inputEventScreenTouch3.Index] = inputEventScreenTouch3.Position;
			}
			else
			{
				field13455_A.Remove(inputEventScreenTouch3.Index);
			}
			if (field13455_A.Count == 2)
			{
				Vector2[] array2 = field13455_A.Values.ToArray();
				field13456_G = array2[0].DistanceTo(array2[1]);
				field13450_A = Mode.None;
				Method13708_d();
			}
		}
	}

	private bool Method13702_a(Vector2 P_0)
	{
		Vector2? scriptedPointer = ScriptedPointer;
		if (scriptedPointer.HasValue)
		{
			return scriptedPointer.GetValueOrDefault().DistanceTo(P_0) < 1.5f;
		}
		return true;
	}

	private void Method13703_a(float P_0)
	{
		field13447_F = Mathf.Clamp(field13447_F - P_0 * 0.34f, 0.34f, 0.68f);
	}

	private void Method13705_B(Vector2 P_0)
	{
		if (field13455_A.Count >= 2)
		{
			return;
		}
		field13451_a = (field13452_B = P_0);
		if (Dropping != null)
		{
			Method13735_e();
			return;
		}
		if (Testing)
		{
			Type1376_C tuning = Tuning;
			if (tuning != null && !tuning.field13573_a)
			{
				field13450_A = Mode.Tuning;
			}
			return;
		}
		field13453_A = Method13691_A(P_0);
		field13450_A = Mode.Pending;
		if (field13453_A == null || State.Off.Contains(field13453_A.Node))
		{
			return;
		}
		if (Tool == TearTool.Brush && field13453_A.field13531_A.Kind == TearKind.Rub)
		{
			if (!Method13713_C(field13453_A))
			{
				field13450_A = Mode.None;
				field13453_A = null;
			}
			else
			{
				field13450_A = Mode.Rubbing;
				RubOn = field13453_A;
				Type841_x.Audio?.Method563_A("brush_loop", -8f);
			}
		}
		else if (Tool == TearTool.Iron && field13453_A.field13531_A.Kind == TearKind.Joint)
		{
			if (!Method13713_C(field13453_A))
			{
				field13450_A = Mode.None;
				field13453_A = null;
			}
			else
			{
				Method13744_G(field13453_A);
			}
		}
		else if (Tool == TearTool.Scope && Type1191_Z.Method11434_A(field13453_A.field13531_A))
		{
			Method13790_I(field13453_A);
		}
	}

	private void Method13706_b(Vector2 P_0)
	{
		Vector2 vector = P_0 - field13452_B;
		field13452_B = P_0;
		switch (field13450_A)
		{
		case Mode.Pending:
			if (P_0.DistanceTo(field13451_a) > (Type976_p.IsMobile ? 16f : 9f))
			{
				field13450_A = Mode.Turning;
			}
			break;
		case Mode.Turning:
			field13444_d += vector.X * 0.0085f;
			field13445_E = Mathf.Clamp(field13445_E + vector.Y * 0.0085f, Mathf.DegToRad(-85f), Mathf.DegToRad(80f));
			break;
		case Mode.Rubbing:
			if (RubOn != null && Method13689_A(RubOn, 60f).Grow(20f).HasPoint(P_0))
			{
				Method13739_a(RubOn, vector.Length());
			}
			break;
		case Mode.Tuning:
		{
			Type1376_C tuning = Tuning;
			if (tuning != null && !tuning.field13573_a)
			{
				Method13806_e(Dial + vector.Dot(TuneDir) / TunePx);
			}
			break;
		}
		case Mode.Holding:
		case Mode.Probing:
			break;
		}
	}

	private void Method13707_C(Vector2 P_0)
	{
		Mode mode = field13450_A;
		field13450_A = Mode.None;
		switch (mode)
		{
		case Mode.Pending:
			Method13710_b(field13453_A);
			break;
		case Mode.Rubbing:
			Method13741_f();
			break;
		case Mode.Holding:
			Method13746_G();
			break;
		case Mode.Probing:
			Method13793_h();
			break;
		}
		field13453_A = null;
	}

	private void Method13708_d()
	{
		if (RubOn != null)
		{
			Method13741_f();
		}
		if (HoldOn != null)
		{
			HoldOn = null;
			Hold = -1f;
			Type841_x.Audio?.Method566_a("solder_sizzle_loop");
		}
		if (ProbeOn != null)
		{
			ProbeOn = null;
			Scoped = default((Type1371_A, Type1313_W, float, float));
		}
	}

	public void Method13709_A(TearTool P_0)
	{
		if (Tool != P_0)
		{
			if (Working != null)
			{
				Method13772_g();
			}
			Tool = P_0;
			if (P_0 != TearTool.Scope)
			{
				Scoped = default((Type1371_A, Type1313_W, float, float));
			}
			Type841_x.Audio?.Method561_A("tool_select", -6f);
			Hud?.Method13542_d();
		}
	}

	private void Method13710_b(Type1371_A P_0)
	{
		if (P_0 == null || P_0.field13539_A)
		{
			return;
		}
		if (Tool == TearTool.Meter && !State.Off.Contains(P_0.Node))
		{
			Method13724_F(P_0);
			return;
		}
		if (Tool == TearTool.Scope && !State.Off.Contains(P_0.Node))
		{
			if (!Type1191_Z.Method11434_A(P_0.field13531_A))
			{
				Hud.Method13545_A(Type870_c.Method6855_b("Osiloskop dipakai di elko: tahan probenya di sana."), true);
			}
			return;
		}
		if (State.Off.Contains(P_0.Node))
		{
			Method13718_d(P_0);
			return;
		}
		if (Tool == TearTool.Iron)
		{
			Type1185_x field13531_A = P_0.field13531_A;
			if (field13531_A != null && field13531_A.Kind == TearKind.Socket && field13531_A.Legs > 0)
			{
				Method13771_h(P_0);
				return;
			}
		}
		switch (P_0.field13531_A.Kind)
		{
		case TearKind.Rub:
			Hud.Method13545_A(Type870_c.Method6855_b(Def.RubSay), true);
			Hud.Method13547_a(TearTool.Brush);
			break;
		case TearKind.Joint:
			Hud.Method13545_A(Type870_c.Method6855_b(Def.JointSay), true);
			Hud.Method13547_a(TearTool.Iron);
			break;
		case TearKind.Cap:
			Method13716_c(P_0);
			break;
		default:
			Method13717_D(P_0);
			break;
		}
	}

	private bool Method13713_C(Type1371_A P_0)
	{
		string text;
		switch (Sim.Method12030_D(P_0.Node, out text))
		{
		case TearShock.None:
			return true;
		case TearShock.Refused:
			Hud.Method13545_A(text, true, 4.5f);
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return false;
		default:
			Method13714_A(P_0, 0.55f, true);
			field13479_L = 1f;
			Type841_x.Audio?.Method561_A("spark_zap", 2f, 0.8f);
			Type841_x.Audio?.Method561_A("qte_miss", -6f);
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(90);
			}
			Hud.Method13545_A(text, true, 4.5f);
			return false;
		}
	}

	private void Method13714_A(Type1371_A P_0, float P_1, bool P_2)
	{
		Spark = (On: P_0, Left: P_1, Shock: P_2);
		if (field13478_a == null)
		{
			field13478_a = new OmniLight3D
			{
				Name = "SparkLamp",
				LightColor = new Color("#BFD8FF"),
				LightEnergy = 0f,
				OmniRange = 0.5f,
				OmniAttenuation = 1.1f,
				ShadowEnabled = false
			};
			field13435_a.AddChild(field13478_a, forceReadableName: false, InternalMode.Disabled);
		}
		field13478_a.Position = P_0.field13535_A.Origin + Method13675_A(P_0.field13531_A.Face) * 0.03f;
	}

	private void Method13715_B(float P_0)
	{
		if (field13479_L > 0f)
		{
			field13479_L = Mathf.Max(0f, field13479_L - P_0 * 3.2f);
		}
		(Type1371_A, float, bool) spark = Spark;
		if (spark.Item1 != null)
		{
			spark.Item2 -= P_0;
			Spark = ((spark.Item2 <= 0f) ? default((Type1371_A, float, bool)) : spark);
			if (field13478_a != null)
			{
				field13478_a.LightEnergy = ((spark.Item2 <= 0f) ? 0f : ((spark.Item3 ? 3.2f : 2.2f) * (0.5f + 0.5f * Mathf.Sin(field13448_f * 140f))));
			}
		}
	}

	public bool Method13716_c(Type1371_A P_0)
	{
		if (P_0 == null || P_0.field13531_A.Kind != TearKind.Cap)
		{
			return false;
		}
		if (!Sim.Method12031_ag())
		{
			Hud.Method13545_A(Type870_c.Method6855_b("Tabungnya sudah kosong: aman disentuh."), false);
			Type841_x.Audio?.Method561_A("ui_click", -8f);
			return false;
		}
		Method13714_A(P_0, 0.32f, false);
		Type841_x.Audio?.Method561_A("spark_zap", -3f, 1.25f);
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(24);
		}
		Hud.Method13545_A(Type870_c.Method6855_b("Ctak! Muatan tabungnya terbuang ke ground. Sekarang aman disentuh."), false);
		return true;
	}

	public bool Method13717_D(Type1371_A P_0)
	{
		if (P_0 == null || P_0.field13539_A)
		{
			return false;
		}
		if (!Sim.Method12018_C(P_0.Node, out var text))
		{
			if (!string.IsNullOrEmpty(text))
			{
				Hud.Method13545_A(text, true);
			}
			if (P_0.field13531_A.Legs > 0 && text == Type870_c.Method6855_b(Def.LegsSay))
			{
				Hud.Method13547_a(TearTool.Iron);
			}
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			Method13719_E(P_0);
			return false;
		}
		if (!Method13713_C(P_0))
		{
			return false;
		}
		bool num = !Sim.TearForgives && !State.Ever.Contains(P_0.Node) && !Type1191_Z.Method11429_B(Project).Contains(P_0.Node);
		if (Type976_p.IsMobile && Sim.TearHints >= 1)
		{
			Hud.Method13548_A(Type870_c.Method6855_b(P_0.field13531_A.Name), Method13689_A(P_0).GetCenter());
		}
		Sim.Method12019_u(P_0.Node);
		if (Reading.On == P_0)
		{
			Reading = default((Type1371_A, string, bool, float));
		}
		if (Scoped.On == P_0)
		{
			Scoped = default((Type1371_A, Type1313_W, float, float));
		}
		if (field13486_a?.field13556_A == P_0)
		{
			field13486_a = null;
		}
		Method13720_e(P_0);
		if (P_0.field13531_A.Kind == TearKind.Screw)
		{
			Type841_x.Audio?.Method561_A("screw_turn", -6f);
		}
		else
		{
			Type841_x.Audio?.Method561_A((P_0.field13531_A.Kind == TearKind.Cover) ? "tab_release" : "part_pick", -5f);
		}
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(12);
		}
		if (num && Sim.TearHints == 1)
		{
			Hud.Method13545_A(Type870_c.Method6859_A("{0} tidak perlu dilepas untuk kerusakan ini. Fungsi -{1}.", Type870_c.Method6855_b(P_0.field13531_A.Name), 4), true);
		}
		else if (Sim.TearHints >= 1 && Sim.TearCharged)
		{
			Type1185_x type1185_x = Def.Method11380_A(Def.Discharge);
			if (type1185_x != null && ((ReadOnlySpan<string>)type1185_x.Under).Contains(P_0.Node))
			{
				Hud.Method13545_A(Type870_c.Method6855_b("Awas: tabung TV menyimpan muatan tegangan tinggi. Ketuk kop anoda dulu sebelum menyentuh bagian dalamnya."), true, 6f);
			}
		}
		return true;
	}

	public bool Method13718_d(Type1371_A P_0)
	{
		if (P_0 == null || P_0.field13539_A)
		{
			return false;
		}
		if (!Sim.Method12020_c(P_0.Node, out var text))
		{
			if (!string.IsNullOrEmpty(text))
			{
				Hud.Method13545_A(text, true);
			}
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			Method13719_E(P_0);
			return false;
		}
		if (!Method13713_C(P_0))
		{
			return false;
		}
		Sim.Method12021_V(P_0.Node);
		if (Method13687_B(P_0.field13531_A.Face) < 0.7f)
		{
			Method13694_A(P_0.field13531_A.Face);
		}
		Method13721_A(P_0);
		Type841_x.Audio?.Method561_A((P_0.field13531_A.Kind == TearKind.Screw) ? "screw_done" : ((P_0.field13531_A.Kind == TearKind.Cover) ? "tab_snap" : "part_snap"), -6f);
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(12);
		}
		return true;
	}

	private void Method13719_E(Type1371_A P_0)
	{
		if (!P_0.field13539_A)
		{
			Vector3 position = P_0.field13532_A.Position;
			Vector3 vector = P_0.field13532_A.Basis.X.Normalized() * 0.004f;
			P_0.field13540_A?.Kill();
			P_0.field13540_A = CreateTween();
			for (int i = 0; i < 3; i++)
			{
				P_0.field13540_A.TweenProperty(P_0.field13532_A, "position", position + vector, 0.04);
				P_0.field13540_A.TweenProperty(P_0.field13532_A, "position", position - vector, 0.04);
			}
			P_0.field13540_A.TweenProperty(P_0.field13532_A, "position", position, 0.04);
		}
	}

	private void Method13720_e(Type1371_A P_0)
	{
		P_0.field13540_A?.Kill();
		P_0.field13539_A = true;
		Vector3 field13745_A = Method13675_A(P_0.field13531_A.Face);
		bool num = P_0.field13531_A.Kind == TearKind.Screw;
		Tween tween = (P_0.field13540_A = CreateTween());
		if (num)
		{
			tween.TweenMethod(Callable.From(delegate(float num2)
			{
				P_0.field13532_A.Transform = new Transform3D(P_0.field13535_A.Basis * new Basis(field13745_A, (0f - num2) * ((float)Math.PI * 2f) * 2.5f), P_0.field13535_A.Origin + field13745_A * (0.016f * num2));
			}), 0f, 1f, 0.42f * Prop2752_K);
		}
		else
		{
			tween.TweenProperty(P_0.field13532_A, "position", P_0.field13535_A.Origin + field13745_A * 0.045f, 0.2f * Prop2752_K).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		}
		tween.TweenCallback(Callable.From(delegate
		{
			P_0.field13532_A.Reparent(field13436_B);
		}));
		tween.TweenProperty(P_0.field13532_A, "transform", Method13677_A(P_0), 0.32f * Prop2752_K).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
		tween.TweenCallback(Callable.From(() => P_0.field13539_A = false));
	}

	private void Method13721_A(Type1371_A P_0, Action P_1 = null)
	{
		P_0.field13540_A?.Kill();
		P_0.field13539_A = true;
		Vector3 field13749_A = Method13675_A(P_0.field13531_A.Face);
		bool flag = P_0.field13531_A.Kind == TearKind.Screw;
		Tween tween = (P_0.field13540_A = CreateTween());
		float num = (flag ? 0.016f : 0.045f);
		tween.TweenCallback(Callable.From(delegate
		{
			P_0.field13532_A.Reparent(field13435_a);
		}));
		tween.TweenProperty(P_0.field13532_A, "transform", new Transform3D(P_0.field13535_A.Basis, P_0.field13535_A.Origin + field13749_A * num), 0.3f * Prop2752_K).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
		if (flag)
		{
			tween.TweenMethod(Callable.From(delegate(float num2)
			{
				P_0.field13532_A.Transform = new Transform3D(P_0.field13535_A.Basis * new Basis(field13749_A, num2 * ((float)Math.PI * 2f) * 2.5f), P_0.field13535_A.Origin + field13749_A * (0.016f * (1f - num2)));
			}), 0f, 1f, 0.42f * Prop2752_K);
		}
		else
		{
			tween.TweenProperty(P_0.field13532_A, "position", P_0.field13535_A.Origin, 0.18f * Prop2752_K).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.In);
		}
		tween.TweenCallback(Callable.From(delegate
		{
			P_0.field13532_A.Transform = P_0.field13535_A;
			P_0.field13539_A = false;
			P_1?.Invoke();
		}));
	}

	private void Method13724_F(Type1371_A P_0)
	{
		bool flag = true;
		string item;
		switch (P_0.field13531_A.Kind)
		{
		case TearKind.Socket:
			if (Type1191_Z.Method11434_A(P_0.field13531_A))
			{
				Hud.Method13545_A(Type870_c.Method6855_b("Multimeter tidak bisa menilai elko. Lihat riaknya dengan osiloskop."), true);
				if (Hud.Method13520_A(TearTool.Scope) != null)
				{
					Hud.Method13547_a(TearTool.Scope);
				}
				return;
			}
			flag = Sim.Method12017_U(P_0.Node);
			item = (flag ? Type870_c.Method6855_b("BAGUS") : Type870_c.Method6855_b("MATI"));
			break;
		case TearKind.Piece:
			if (P_0.field13531_A.Power)
			{
				item = "1,5 V";
				break;
			}
			goto default;
		case TearKind.Joint:
			flag = false;
			item = Type870_c.Method6855_b("PUTUS");
			break;
		default:
			Hud.Method13545_A(Type870_c.Method6855_b("Tidak ada yang bisa diukur di situ. Ukur komponennya."), true);
			return;
		}
		Reading = (On: P_0, Text: item, Good: flag, Left: 2.6f);
		Type841_x.Audio?.Method561_A("probe_touch", -6f);
		Type841_x.Audio?.Method561_A("multimeter_beep", flag ? (-10) : (-14), flag ? 1f : 0.6f);
		P_0.field13541_A = 0.4f;
	}

	public Type1371_A Method13725_a(string P_0)
	{
		return field13433_A.Values.FirstOrDefault((Type1371_A type1371_A) => type1371_A.field13531_A.Kind == TearKind.Socket && type1371_A.field13531_A.Swap == P_0 && State.Off.Contains(type1371_A.Node) && !type1371_A.field13539_A);
	}

	public IEnumerable<string> Method13726_E()
	{
		return (from P_0 in field13433_A.Values
			where P_0.field13531_A.Kind == TearKind.Socket && State.Off.Contains(P_0.Node)
			select P_0.field13531_A.Swap).Distinct();
	}

	public bool Method13727_A(string P_0, bool P_1)
	{
		if (Dropping != null || Testing)
		{
			return false;
		}
		Type1371_A type1371_A = Method13725_a(P_0);
		if (type1371_A == null)
		{
			return false;
		}
		if (!Sim.Method12022_A(type1371_A.Node, P_1, out var text))
		{
			if (!string.IsNullOrEmpty(text))
			{
				Hud.Method13545_A(text, true);
			}
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return false;
		}
		if (!Method13713_C(type1371_A))
		{
			return false;
		}
		Method13694_A(type1371_A.field13531_A.Face);
		if (type1371_A.field13534_a != null)
		{
			type1371_A.field13534_a.Visible = false;
		}
		if (type1371_A.field13533_A != null)
		{
			type1371_A.field13533_A.Visible = true;
		}
		type1371_A.field13540_A?.Kill();
		type1371_A.field13532_A.Reparent(field13435_a, keepGlobalTransform: false);
		type1371_A.field13539_A = true;
		Scoped = default((Type1371_A, Type1313_W, float, float));
		Dropping = new Type1373_B
		{
			field13550_A = type1371_A,
			field13551_A = P_1,
			field13555_B = type1371_A.field13531_A.Polar
		};
		Type841_x.Audio?.Method561_A("part_pick", -5f);
		Hud.Method13542_d();
		return true;
	}

	private void Method13734_b(float P_0)
	{
		Type1373_B dropping = Dropping;
		if (dropping != null && !dropping.field13554_a)
		{
			dropping.field13552_A += P_0;
			Vector3 vector = Method13675_A(dropping.field13550_A.field13531_A.Face);
			Vector3 vector2 = dropping.field13550_A.field13535_A.Basis.X.Normalized();
			dropping.field13550_A.field13532_A.Transform = (dropping.field13555_B ? new Transform3D(new Basis(vector, DropOffset * (float)Math.PI) * dropping.field13550_A.field13535_A.Basis, dropping.field13550_A.field13535_A.Origin + vector * 0.03f) : new Transform3D(dropping.field13550_A.field13535_A.Basis, dropping.field13550_A.field13535_A.Origin + vector * 0.03f + vector2 * (0.03f * DropOffset)));
		}
	}

	public void Method13735_e()
	{
		Type1373_B field13759_A = Dropping;
		if (field13759_A == null || field13759_A.field13554_a)
		{
			return;
		}
		float num = Mathf.Abs(DropOffset);
		float dropLimit = DropLimit;
		if (num > dropLimit)
		{
			field13759_A.field13553_a += 1f;
			Hud.Method13545_A(field13759_A.field13555_B ? Type870_c.Method6855_b("Terbalik! Elko yang terbalik bisa meletus. Garis putihnya ke tanda minus. Coba lagi.") : Type870_c.Method6855_b("Meleset dari dudukannya. Coba lagi."), true);
			Type841_x.Audio?.Method561_A("qte_miss", -8f);
			return;
		}
		float dropTolerance = DropTolerance;
		float field13760_A = ((num <= dropTolerance) ? 1f : Mathf.Lerp(1f, 0.45f, (num - dropTolerance) / (dropLimit - dropTolerance)));
		field13760_A = Mathf.Max(0.3f, field13760_A - 0.12f * field13759_A.field13553_a);
		field13759_A.field13554_a = true;
		Type1371_A field13757_A = field13759_A.field13550_A;
		field13757_A.field13540_A = CreateTween();
		field13757_A.field13540_A.TweenProperty(field13757_A.field13532_A, "transform", field13757_A.field13535_A, 0.16f * Prop2752_K).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.In);
		field13757_A.field13540_A.TweenCallback(Callable.From(delegate
		{
			field13757_A.field13539_A = false;
			Dropping = null;
			Sim.Method12023_A(field13757_A.Node, field13759_A.field13551_A, field13760_A);
			Type841_x.Audio?.Method561_A("part_snap", -4f);
			Type841_x.Audio?.Method561_A((field13760_A >= 0.92f) ? "qte_perfect" : ((field13760_A >= 0.6f) ? "qte_hit" : "qte_miss"), -8f);
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(18);
			}
			Hud.Method13550_A(field13760_A, Method13689_A(field13757_A).GetCenter());
			Method13679_D();
			Hud.Method13542_d();
			if (field13757_A.field13531_A.Legs > 0 && Sim.Method12032_w(field13757_A.Node))
			{
				Method13771_h(field13757_A);
			}
		}));
	}

	public void Method13736_F()
	{
		Type1373_B dropping = Dropping;
		if (dropping != null && !dropping.field13554_a)
		{
			Dropping = null;
			Method13678_a(dropping.field13550_A);
			Method13679_D();
			Hud.Method13542_d();
		}
	}

	private void Method13739_a(Type1371_A P_0, float P_1)
	{
		float num = State.Rub.GetValueOrDefault(P_0.Node);
		float num2 = State.Over.GetValueOrDefault(P_0.Node);
		if (num < 1f)
		{
			num = Mathf.Min(1f, num + P_1 / RubNeed);
			if (num >= 1f)
			{
				Type841_x.Audio?.Method561_A("qte_perfect", -8f);
				if (Type976_p.IsMobile)
				{
					Input.VibrateHandheld(20);
				}
				Hud.Method13545_A(Type870_c.Method6855_b("Bersih. Berhenti menggosok."), false);
			}
		}
		else
		{
			num2 = Mathf.Min(1f, num2 + P_1 / RubOver);
			if (num2 > 0.25f && !field13483_b)
			{
				field13483_b = true;
				Hud.Method13545_A(Type870_c.Method6855_b("Cukup! Lapisan kontaknya mulai terkikis."), true);
				Type841_x.Audio?.Method561_A("screw_strip", -10f);
			}
		}
		Sim.Method12025_A(P_0.Node, num, num2);
		Method13679_D();
	}

	public (float Clean, float Over) Method13740_f(Type1371_A P_0)
	{
		return (Clean: State.Rub.GetValueOrDefault(P_0.Node), Over: State.Over.GetValueOrDefault(P_0.Node));
	}

	private void Method13741_f()
	{
		Type1371_A rubOn = RubOn;
		RubOn = null;
		field13483_b = false;
		Type841_x.Audio?.Method566_a("brush_loop");
		if (rubOn == null)
		{
			return;
		}
		List<string> list = Type1191_Z.Method11427_a(Project, rubOn.field13531_A.Layer);
		if (list.Count != 0 && !State.Fixed.Contains(rubOn.field13531_A.Layer) && !list.Any((string P_0) => State.Rub.GetValueOrDefault(P_0) < 1f))
		{
			float num = list.Average((string P_0) => State.Over.GetValueOrDefault(P_0));
			float num2 = Mathf.Clamp(1f - 0.65f * num, 0.3f, 1f);
			Sim.Method12026_b(rubOn.field13531_A.Layer, num2);
			Hud.Method13550_A(num2, Pointer);
			Type841_x.Audio?.Method561_A((num2 >= 0.92f) ? "star_gain" : "ui_confirm", -6f);
		}
	}

	public void Method13742_A(string P_0, float P_1, bool P_2 = true)
	{
		if (field13433_A.TryGetValue(P_0, out var value))
		{
			RubOn = value;
			Method13739_a(value, P_1);
			if (P_2)
			{
				Method13741_f();
			}
		}
	}

	private void Method13744_G(Type1371_A P_0)
	{
		if (Sim.OutageNow)
		{
			Hud.Method13545_A(Type870_c.Method6855_b("Listrik padam: solder tidak bisa dipakai."), true);
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			field13450_A = Mode.None;
			field13453_A = null;
		}
		else
		{
			field13450_A = Mode.Holding;
			HoldOn = P_0;
			Hold = 0f;
			Type841_x.Audio?.Method563_A("solder_sizzle_loop", -8f);
		}
	}

	private void Method13745_C(float P_0)
	{
		if (HoldOn != null)
		{
			Hold += P_0 / 1.7f;
			if (Hold >= 1f)
			{
				Method13746_G();
			}
		}
	}

	private void Method13746_G()
	{
		Type1371_A holdOn = HoldOn;
		float hold = Hold;
		HoldOn = null;
		Hold = -1f;
		field13450_A = Mode.None;
		Type841_x.Audio?.Method566_a("solder_sizzle_loop");
		if (holdOn == null)
		{
			return;
		}
		var (num, num2) = HoldZone;
		if (hold < num * 0.5f)
		{
			Hud.Method13545_A(Type870_c.Method6855_b("Terlalu cepat dilepas: timahnya belum meleleh. Tahan lebih lama."), true);
			return;
		}
		float num3 = ((hold >= num && hold <= num2) ? 1f : ((hold < num) ? Mathf.Lerp(0.5f, 1f, (hold - num * 0.5f) / (num * 0.5f)) : Mathf.Lerp(1f, 0.4f, (hold - num2) / Mathf.Max(0.01f, 1f - num2))));
		bool flag = hold > num2 + 0.12f;
		Sim.Method12026_b(holdOn.field13531_A.Layer, num3);
		Type841_x.Audio?.Method561_A(flag ? "solder_burn" : "solder_done", -5f);
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(18);
		}
		Hud.Method13550_A(num3, Method13689_A(holdOn).GetCenter());
		if (flag)
		{
			Hud.Method13545_A(Type870_c.Method6855_b("Kelamaan: selongsong kabelnya gosong sedikit."), true);
		}
	}

	public void Method13747_A(string P_0, float P_1)
	{
		if (field13433_A.TryGetValue(P_0, out var value))
		{
			HoldOn = value;
			Hold = P_1;
			Method13746_G();
		}
	}

	public Vector2 Method13766_A(Type1371_A P_0, int P_1)
	{
		(Vector3 Axis, float Len, float Tall) tuple = Method13767_g(P_0);
		Vector3 item = tuple.Axis;
		float item2 = tuple.Len;
		float num = ((P_0.field13531_A.LegPitch > 0f) ? P_0.field13531_A.LegPitch : (item2 / (float)Mathf.Max(1, P_0.field13531_A.Legs)));
		float num2 = ((float)P_1 - (float)(P_0.field13531_A.Legs - 1) * 0.5f) * num;
		return Camera.UnprojectPosition(P_0.field13532_A.GlobalTransform * (P_0.field13536_A.GetCenter() + item * num2));
	}

	private static (Vector3 Axis, float Len, float Tall) Method13767_g(Type1371_A P_0)
	{
		Vector3 size = P_0.field13536_A.Size;
		(Vector3, float)[] array = new(Vector3, float)[3]
		{
			(Vector3.Right, size.X),
			(Vector3.Up, size.Y),
			(Vector3.Back, size.Z)
		}.OrderByDescending(((Vector3, float) tuple) => tuple.Item2).ToArray();
		return (Axis: array[0].Item1, Len: array[0].Item2, Tall: array[1].Item2);
	}

	public Vector2 Method13768_H(Type1371_A P_0)
	{
		return Method13766_A(P_0, 1) - Method13766_A(P_0, 0);
	}

	public int Method13769_A(Type1371_A P_0, Vector2 P_1, float P_2, float P_3 = 2.3f)
	{
		Vector2 with = Method13768_H(P_0);
		float num = with.Length();
		if (num < 1f)
		{
			return -1;
		}
		Vector2 vector = P_1 - Method13766_A(P_0, 0);
		float num2 = vector.Dot(with) / (num * num);
		int num3 = Mathf.RoundToInt(num2);
		if (num3 < 0 || num3 >= P_0.field13531_A.Legs || Mathf.Abs(num2 - (float)num3) > P_2 || Mathf.Abs(vector.Cross(with)) / num > num * P_3)
		{
			return -1;
		}
		return num3;
	}

	private bool Method13770_a(Type1371_A P_0, int P_1)
	{
		Vector2 with = Method13768_H(P_0);
		float num = with.Length();
		if (num < 1f)
		{
			return false;
		}
		Vector2 vector = field13492_D - Method13766_A(P_0, P_1);
		if (Mathf.Abs(vector.Dot(with)) / num <= num * 0.9f)
		{
			return Mathf.Abs(vector.Cross(with)) / num <= num * 2.6f;
		}
		return false;
	}

	public bool Method13771_h(Type1371_A P_0)
	{
		if (P_0 == null || Working != null || Dropping != null || Testing || field13449_A)
		{
			return false;
		}
		string text;
		int num = Sim.Method12033_d(P_0.Node, out text);
		if (num == 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				Hud.Method13545_A(text, true);
			}
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return false;
		}
		if (Sim.OutageNow)
		{
			Hud.Method13545_A(Type870_c.Method6855_b("Listrik padam: solder tidak bisa dipakai."), true);
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return false;
		}
		if (!Method13713_C(P_0))
		{
			return false;
		}
		Method13708_d();
		Scoped = default((Type1371_A, Type1313_W, float, float));
		Reading = default((Type1371_A, string, bool, float));
		int legs = P_0.field13531_A.Legs;
		Type1374_b type1374_b = field13486_a;
		Working = ((type1374_b != null && type1374_b.field13556_A == P_0 && type1374_b.field13557_A == num) ? type1374_b : new Type1374_b
		{
			field13556_A = P_0,
			field13557_A = num,
			field13558_A = new int[legs],
			field13559_A = new float[legs]
		});
		field13486_a = null;
		Working.field13561_B = -1;
		Working.field13562_A = 0f;
		field13495_d = false;
		field13494_D = false;
		field13499_o = 0f;
		field13503_A.Clear();
		(Vector3, float, float) tuple = Method13767_g(P_0);
		field13497_n = tuple.Item2 * Def.Scale;
		field13498_O = tuple.Item3 * Def.Scale;
		float num2 = ((P_0.field13531_A.Face == TearFace.Back) ? ((float)Math.PI) : 0f);
		field13444_d = num2 + (float)Math.PI * 2f * Mathf.Round((field13444_d - num2) / ((float)Math.PI * 2f));
		field13445_E = 0f - Mathf.Atan2(field13466_B.Y, field13466_B.Z);
		if (Tool != TearTool.Iron)
		{
			Tool = TearTool.Iron;
		}
		Type841_x.Audio?.Method561_A("tool_select", -6f);
		Type841_x.Audio?.Method563_A("solder_sizzle_loop", -40f);
		Hud.Method13542_d();
		return true;
	}

	public void Method13772_g()
	{
		Type1374_b working = Working;
		if (working != null)
		{
			working.field13561_B = -1;
			working.field13562_A = 0f;
			field13486_a = ((working.Done > 0 || working.field13563_A) ? working : null);
			Method13773_H();
		}
	}

	private void Method13773_H()
	{
		Working = null;
		bool ironDown = (WireOn = false);
		IronDown = ironDown;
		field13494_D = false;
		field13503_A.Clear();
		Type841_x.Audio?.Method566_a("solder_sizzle_loop");
		field13445_E = Mathf.DegToRad(6f);
		Hud.Method13542_d();
	}

	private void Method13774_A(Type1374_b P_0)
	{
		field13495_d = true;
		float num = Mathf.Max(Method13768_H(P_0.field13556_A).Length(), 30f);
		Vector2 vector = Method13766_A(P_0.field13556_A, P_0.field13556_A.field13531_A.Legs / 2);
		float num2 = (float)P_0.field13556_A.field13531_A.Legs * 0.5f + 1.1f;
		field13491_c = (Type976_p.IsMobile ? Method13777_A(vector + new Vector2(num * num2, num * 0.6f), field13487_b) : Pointer);
		field13492_D = (Type976_p.IsMobile ? Method13777_A(vector + new Vector2((0f - num) * num2, num * 0.6f), field13488_C) : (vector + new Vector2((0f - num) * 2.4f, num * 3.4f)));
	}

	private void Method13775_c(float P_0)
	{
		field13496_N = Mathf.MoveToward(field13496_N, (Working != null) ? 1f : 0f, P_0 * 3f);
		Type1374_b working = Working;
		if (working == null || !LegsReady)
		{
			return;
		}
		if (!field13495_d)
		{
			Method13774_A(working);
		}
		Type1371_A field13556_A = working.field13556_A;
		float num = Mathf.Max(Method13768_H(field13556_A).Length(), 1f);
		bool flag;
		bool flag2;
		if (Type976_p.IsMobile)
		{
			flag = IronHeld;
			flag2 = WireHeld;
		}
		else
		{
			field13491_c = Pointer;
			flag = field13494_D && !PointerOnUi;
			flag2 = true;
			Vector2 zero = Vector2.Zero;
			if (Input.IsPhysicalKeyPressed(Key.A) || Input.IsPhysicalKeyPressed(Key.Left))
			{
				zero.X -= 1f;
			}
			if (Input.IsPhysicalKeyPressed(Key.D) || Input.IsPhysicalKeyPressed(Key.Right))
			{
				zero.X += 1f;
			}
			if (Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up))
			{
				zero.Y -= 1f;
			}
			if (Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down))
			{
				zero.Y += 1f;
			}
			if (zero != Vector2.Zero)
			{
				field13492_D = Method13776_A(field13556_A, field13492_D + zero.Normalized() * (3.4f * num * P_0));
			}
		}
		field13493_d = ((Sim.TearHints == 0) ? (new Vector2(Mathf.Sin(field13448_f * 2.9f), Mathf.Cos(field13448_f * 2.1f)) * (0.1f * Mathf.Min(num, 90f))) : Vector2.Zero);
		IronDown = flag;
		WireOn = flag2;
		Vector2 ironTip = IronTip;
		int num2 = (flag ? Method13769_A(field13556_A, ironTip, 0.42f) : (-1));
		if (working.field13561_B >= 0 && flag && Method13769_A(field13556_A, ironTip, 0.64f, 2.9f) == working.field13561_B)
		{
			num2 = working.field13561_B;
		}
		bool flag3 = num2 >= 0 && flag2 && Method13770_a(field13556_A, num2);
		field13499_o = ((num2 >= 0 && !flag3 && working.field13558_A[num2] != 1) ? (field13499_o + P_0) : 0f);
		if (working.field13561_B >= 0 && (num2 != working.field13561_B || !flag3))
		{
			int field13561_B = working.field13561_B;
			working.field13561_B = -1;
			Method13778_A(working, field13561_B, working.field13562_A);
			working.field13562_A = 0f;
			if (Working != working)
			{
				return;
			}
		}
		if (!flag)
		{
			field13505_E = false;
		}
		field13501_p -= P_0;
		if (working.field13561_B < 0 && flag3 && !field13505_E)
		{
			if (working.field13558_A[num2] == 1)
			{
				if (field13501_p <= 0f)
				{
					field13501_p = 1.2f;
					Hud.Method13549_A(Type870_c.Method6855_b("Sudah beres"), Type1419_p.field13956_k, Method13766_A(field13556_A, num2) + new Vector2(0f, (0f - num) * 2.2f));
				}
			}
			else
			{
				working.field13561_B = num2;
				working.field13562_A = 0f;
				field13500_P = 0f;
			}
		}
		if (working.field13561_B >= 0)
		{
			working.field13562_A += P_0;
			if (working.field13562_A >= FillMax)
			{
				int field13561_B2 = working.field13561_B;
				working.field13561_B = -1;
				field13505_E = true;
				Method13778_A(working, field13561_B2, working.field13562_A);
				working.field13562_A = 0f;
				if (Working != working)
				{
					return;
				}
			}
		}
		Type841_x.Audio?.Method564_a("solder_sizzle_loop", (working.field13561_B >= 0) ? (-9f) : (-40f), (working.field13561_B >= 0) ? (0.95f + 0.25f * Mathf.Clamp(working.field13562_A / FillMax, 0f, 1f)) : 1f);
	}

	private Vector2 Method13776_A(Type1371_A P_0, Vector2 P_1)
	{
		float num = Mathf.Max(Method13768_H(P_0).Length(), 30f);
		Vector2 position = Method13766_A(P_0, 0);
		Vector2 to = Method13766_A(P_0, P_0.field13531_A.Legs - 1);
		Rect2 rect = new Rect2(position, Vector2.Zero).Expand(to).Grow(num * 4.5f);
		return new Vector2(Mathf.Clamp(P_1.X, rect.Position.X, rect.End.X), Mathf.Clamp(P_1.Y, rect.Position.Y, rect.End.Y));
	}

	private Vector2 Method13777_A(Vector2 P_0, Vector2 P_1)
	{
		if (!Type976_p.IsMobile)
		{
			return P_0;
		}
		Vector2 size = GetViewport().GetVisibleRect().Size;
		float num = Type1419_p.FingerSize * 0.6f;
		Vector2 vector = P_0 + P_1 * GripLen;
		vector = new Vector2(Mathf.Clamp(vector.X, num, size.X - num), Mathf.Clamp(vector.Y, num, size.Y - num));
		return vector - P_1 * GripLen;
	}

	private void Method13778_A(Type1374_b P_0, int P_1, float P_2)
	{
		if (P_2 < 0.12f)
		{
			return;
		}
		int num = P_0.field13558_A[P_1];
		Type1371_A field13556_A = P_0.field13556_A;
		Vector2 vector = Method13766_A(field13556_A, P_1) + new Vector2(0f, (0f - Method13768_H(field13556_A).Length()) * 2.2f);
		P_0.field13563_A = true;
		if (P_2 < GreenAt)
		{
			if (num != 1)
			{
				P_0.field13558_A[P_1] = 2;
				P_0.field13559_A[P_1] = 0f;
			}
			Hud.Method13549_A((P_0.field13557_A == 1) ? Type870_c.Method6855_b("BELUM LEPAS") : Type870_c.Method6855_b("BELUM KENA"), Type1419_p.field13950_h, vector);
			Type841_x.Audio?.Method561_A("ui_error", -14f);
		}
		else
		{
			bool flag = P_2 > OverAt;
			P_0.field13558_A[P_1] = 1;
			P_0.field13559_A[P_1] = ((num == 2) ? 0.85f : (flag ? 0.9f : 1f));
			if (flag)
			{
				P_0.field13560_a++;
				Hud.Method13549_A((P_0.field13557_A == 1) ? Type870_c.Method6855_b("KEPANASAN") : Type870_c.Method6855_b("TIMAH MENUMPUK"), Type1419_p.field13950_h, vector);
				Type841_x.Audio?.Method561_A("solder_burn", -8f);
			}
			else
			{
				Hud.Method13549_A((P_0.field13557_A == 1) ? Type870_c.Method6855_b("LEPAS") : Type870_c.Method6855_b("RAPI"), Type1419_p.field13945_F, vector);
				Type841_x.Audio?.Method561_A("solder_done", -9f, 1f + 0.03f * (float)P_1);
			}
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(10);
			}
		}
		if (P_0.Done == P_0.field13558_A.Length)
		{
			Method13779_a(P_0);
		}
	}

	private void Method13779_a(Type1374_b P_0)
	{
		float num = Mathf.Clamp(P_0.field13559_A.Average() - 0.04f * (float)P_0.field13560_a, 0.3f, 1f);
		field13486_a = null;
		Type1371_A field13556_A = P_0.field13556_A;
		Vector2 center = Method13689_A(field13556_A).GetCenter();
		Method13773_H();
		if (Sim.Method12034_C(field13556_A.Node, num))
		{
			Type841_x.Audio?.Method561_A((num >= 0.92f) ? "qte_perfect" : "qte_hit", -8f);
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(18);
			}
			Hud.Method13550_A(num, center);
			if (P_0.field13557_A == 1)
			{
				Tool = TearTool.Hand;
				Hud.Method13545_A(Type976_p.IsMobile ? Type870_c.Method6859_A("Semua kakinya lepas dari timah. Ketuk {0} untuk mencabutnya.", Type870_c.Method6855_b(field13556_A.field13531_A.Name)) : Type870_c.Method6859_A("Semua kakinya lepas dari timah. Klik {0} untuk mencabutnya.", Type870_c.Method6855_b(field13556_A.field13531_A.Name)), false, 4.5f);
			}
			else
			{
				Hud.Method13545_A(Type870_c.Method6859_A("Semua kaki {0} tersolder.", Type870_c.Method6855_b(field13556_A.field13531_A.Name)), false);
			}
			Hud.Method13542_d();
		}
	}

	private void Method13780_A(int P_0, Vector2 P_1)
	{
		if (LegsReady)
		{
			float num = Type1419_p.FingerSize * 0.95f;
			float num2 = (IronHeld ? float.MaxValue : P_1.DistanceTo(IronGrip));
			float num3 = (WireHeld ? float.MaxValue : P_1.DistanceTo(WireGrip));
			if (num2 <= num && num2 <= num3)
			{
				field13503_A[P_0] = (1, field13491_c - P_1);
			}
			else if (num3 <= num)
			{
				field13503_A[P_0] = (2, field13492_D - P_1);
			}
		}
	}

	private void Method13781_a(int P_0, Vector2 P_1)
	{
		if (field13503_A.TryGetValue(P_0, out (int, Vector2) value))
		{
			if (value.Item1 == 1)
			{
				field13491_c = Method13777_A(P_1 + value.Item2, field13487_b);
			}
			else if (Working != null)
			{
				field13492_D = Method13777_A(Method13776_A(Working.field13556_A, P_1 + value.Item2), field13488_C);
			}
		}
	}

	public override void _Input(InputEvent P_0)
	{
		if (Working != null && Type976_p.IsMobile && field13503_A.Count != 0)
		{
			if (P_0 is InputEventScreenDrag inputEventScreenDrag)
			{
				Method13781_a(inputEventScreenDrag.Index, inputEventScreenDrag.Position);
			}
			else if (P_0 is InputEventScreenTouch { Pressed: false } inputEventScreenTouch)
			{
				field13503_A.Remove(inputEventScreenTouch.Index);
			}
		}
	}

	public void Method13783_c(Vector2 P_0)
	{
		if (Working != null)
		{
			field13492_D = Method13776_A(Working.field13556_A, P_0);
		}
	}

	public bool Method13784_a(string P_0, float P_1 = -1f)
	{
		if (!field13433_A.TryGetValue(P_0, out var value))
		{
			return false;
		}
		if (Working == null && !Method13771_h(value))
		{
			return false;
		}
		Type1374_b working = Working;
		if (working == null || working.field13556_A != value)
		{
			return false;
		}
		if (P_1 < 0f)
		{
			P_1 = (GreenAt + OverAt) * 0.5f;
		}
		for (int i = 0; i < working.field13558_A.Length; i++)
		{
			if (Working != working)
			{
				break;
			}
			if (working.field13558_A[i] != 1)
			{
				Method13778_A(working, i, P_1);
			}
		}
		return Working == null;
	}

	private void Method13790_I(Type1371_A P_0)
	{
		Type1313_W item = Sim.Method12036_A(P_0.Node, false);
		if (!item.Ran)
		{
			if (!string.IsNullOrEmpty(item.Why))
			{
				Hud.Method13545_A(item.Why, true);
			}
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			field13450_A = Mode.None;
			field13453_A = null;
		}
		else
		{
			field13450_A = Mode.Probing;
			ProbeOn = P_0;
			Scoped = (On: P_0, Wave: item, T: 0f, Left: 0f);
			Type841_x.Audio?.Method561_A("probe_touch", -6f);
		}
	}

	private void Method13791_D(float P_0)
	{
		(Type1371_A, Type1313_W, float, float) scoped = Scoped;
		if (scoped.Item1 == null)
		{
			return;
		}
		if (ProbeOn == null)
		{
			scoped.Item4 -= P_0;
			Scoped = ((scoped.Item4 <= 0f) ? default((Type1371_A, Type1313_W, float, float)) : scoped);
			return;
		}
		bool num = scoped.Item3 >= 0.9f;
		scoped.Item3 += P_0;
		Scoped = scoped;
		if (!num && scoped.Item3 >= 0.9f)
		{
			Method13792_i(scoped.Item1);
		}
	}

	private void Method13792_i(Type1371_A P_0)
	{
		Type1313_W item = Sim.Method12036_A(P_0.Node);
		Scoped = (On: P_0, Wave: item, T: Mathf.Max(Scoped.T, 0.9f), Left: 0f);
		Type841_x.Audio?.Method561_A("multimeter_beep", -12f, item.Bad ? 0.6f : 1f);
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(14);
		}
		P_0.field13541_A = 0.4f;
		if (item.Dead)
		{
			Hud.Method13545_A(Type870_c.Method6855_b("Garisnya rata di nol: tidak ada tegangan sama sekali. Barangnya masih mati total."), true);
		}
		else if (Sim.TearHints >= 2)
		{
			Hud.Method13545_A(item.Bad ? Type870_c.Method6855_b("Riaknya besar: elko ini kering. Cabut dan ganti.") : Type870_c.Method6855_b("Garisnya hampir rata: elko ini masih bagus."), item.Bad);
		}
	}

	private void Method13793_h()
	{
		Type1371_A probeOn = ProbeOn;
		ProbeOn = null;
		field13450_A = Mode.None;
		if (probeOn != null)
		{
			if (!ProbeLocked)
			{
				Scoped = default((Type1371_A, Type1313_W, float, float));
				Hud.Method13545_A(Type870_c.Method6855_b("Tahan probenya sampai gelombangnya diam."), true);
			}
			else
			{
				(Type1371_A, Type1313_W, float, float) scoped = Scoped;
				scoped.Item4 = 3.2f;
				Scoped = scoped;
			}
		}
	}

	public Type1313_W Method13794_B(string P_0)
	{
		if (!field13433_A.TryGetValue(P_0, out var value))
		{
			return default(Type1313_W);
		}
		Method13790_I(value);
		if (ProbeOn != value)
		{
			return Sim.Method12036_A(P_0, false);
		}
		Scoped = (On: value, Wave: Scoped.Wave, T: 0.9f, Left: 0f);
		Method13792_i(value);
		Type1313_W item = Scoped.Wave;
		Method13793_h();
		return item;
	}

	public void Method13795_I()
	{
		if (Testing || Dropping != null || field13449_A)
		{
			return;
		}
		if (Working != null)
		{
			Method13772_g();
		}
		if (!Sim.Method12037_B(out var text))
		{
			Hud.Method13545_A(text, true);
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return;
		}
		Type1312_v type1312_v = Sim.Method12038_aH();
		Testing = true;
		Method13708_d();
		Scoped = default((Type1371_A, Type1313_W, float, float));
		Method13694_A(TearFace.Front);
		field13447_F = 0.68f;
		Type841_x.Audio?.Method561_A("ui_click", -2f, 0.7f);
		field13463_h = ((type1312_v.Layer == "sekring") ? 0f : 1f);
		bool flag = type1312_v.Layer != null && (Def.Symptoms.ContainsKey(type1312_v.Layer) || field13525_B != null);
		field13464_B = type1312_v.Layer == "kotor" && !flag;
		switch (type1312_v.Layer)
		{
		case "sekring":
			Type841_x.Audio?.Method561_A("timer_tick", -6f, 0.6f);
			break;
		case "transistor":
			Type841_x.Audio?.Method561_A("power_on", -14f);
			break;
		case "resistor":
			Type841_x.Audio?.Method561_A("power_on", -16f);
			break;
		case "kotor":
			Type841_x.Audio?.Method561_A("power_on", -8f);
			if (!flag)
			{
				Type841_x.Audio?.Method561_A("spark_zap", -16f, 0.9f);
			}
			break;
		case "elko":
			Type841_x.Audio?.Method561_A("power_on", -8f);
			if (field13525_B == null)
			{
				Type841_x.Audio?.Method563_A("tube_hum_loop", 14f);
			}
			break;
		default:
			Type841_x.Audio?.Method561_A("power_on", -6f);
			break;
		}
		if (Def.Tune != null && field13516_a != null && type1312_v.Layer != "sekring")
		{
			Method13808_A(type1312_v);
		}
		else if (field13525_B != null && type1312_v.Layer != "sekring")
		{
			Method13816_a(type1312_v);
		}
		else
		{
			Hud.Method13552_A(type1312_v);
		}
	}

	private void Method13801_i()
	{
		field13516_a = field13435_a.FindChild("Needle", recursive: true, owned: false) as MeshInstance3D;
		if (field13516_a == null || !(field13435_a.FindChild("Glow", recursive: true, owned: false) is MeshInstance3D meshInstance3D))
		{
			field13516_a = null;
			return;
		}
		Transform3D transform = Method13673_A(field13435_a, field13516_a);
		field13516_a.GetParent().RemoveChild(field13516_a);
		field13435_a.AddChild(field13516_a, forceReadableName: false, InternalMode.Disabled);
		field13516_a.Transform = transform;
		field13517_c = transform.Origin;
		Transform3D transform3D = Method13673_A(field13435_a, meshInstance3D);
		Aabb aabb = meshInstance3D.GetAabb();
		bool flag = aabb.Size.X >= aabb.Size.Y;
		field13518_D = (transform3D.Basis * (flag ? Vector3.Right : Vector3.Up)).Normalized();
		field13519_d = transform3D * aabb.GetCenter();
		field13520_t = (flag ? aabb.Size.X : aabb.Size.Y) * 0.86f;
		field13516_a.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#C22A1E"),
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
		};
		field13516_a.Scale = (flag ? new Vector3(1.7f, 1f, 1f) : new Vector3(1f, 1.7f, 1f));
		Method13806_e(Dial);
	}

	private Vector3 Method13802_d(float P_0)
	{
		return field13517_c + field13518_D * ((field13519_d - field13517_c).Dot(field13518_D) + (P_0 - 0.5f) * field13520_t);
	}

	public Vector2 Method13803_E(float P_0)
	{
		if (field13516_a != null)
		{
			return Camera.UnprojectPosition(field13435_a.GlobalTransform * Method13802_d(P_0));
		}
		return default(Vector2);
	}

	public void Method13806_e(float P_0)
	{
		Dial = Mathf.Clamp(P_0, 0f, 1f);
		if (field13516_a != null)
		{
			field13516_a.Position = Method13802_d(Dial);
		}
		string text = Def.Tune ?? Def.Hold;
		if (text != null && field13433_A.TryGetValue(text, out var value) && !value.field13539_A && !State.Off.Contains(value.Node))
		{
			value.field13532_A.Transform = new Transform3D(new Basis(Method13675_A(value.field13531_A.Face), (0.5f - Dial) * 4.6f) * value.field13535_A.Basis, value.field13535_A.Origin);
		}
	}

	private float Method13807_J()
	{
		Random random = new Random(Project.Item.Seed * 131 + Project.Tests * 17);
		float num = 0.12f + 0.76f * (float)random.NextDouble();
		if (Mathf.Abs(num - Dial) < 0.24f)
		{
			num = ((Dial < 0.5f) ? (Dial + 0.3f + 0.2f * (float)random.NextDouble()) : (Dial - 0.3f - 0.2f * (float)random.NextDouble()));
		}
		return Mathf.Clamp(num, 0.08f, 0.92f);
	}

	private void Method13808_A(Type1312_v P_0)
	{
		Tuning = new Type1376_C
		{
			field13566_A = P_0,
			field13567_A = Method13807_J(),
			field13570_b = Dial,
			field13571_C = Dial,
			field13572_A = (P_0.Layer == "transistor")
		};
		field13521_U = 0f;
		field13522_u = 0.4f;
		if (!Tuning.field13572_A)
		{
			Type841_x.Audio?.Method563_A("radio_tune_loop", -16f);
			field13512_r = Dial;
			field13513_S = 0f;
			Type841_x.Audio?.Method576_C(TuneTrack, -50f, 0.1f);
			field13523_e = true;
		}
		Hud.Method13542_d();
	}

	private void Method13811_F(float P_0)
	{
		Type1376_C tuning = Tuning;
		if (tuning == null || tuning.field13573_a || tuning.field13574_B)
		{
			return;
		}
		tuning.field13570_b = Mathf.Min(tuning.field13570_b, Dial);
		tuning.field13571_C = Mathf.Max(tuning.field13571_C, Dial);
		float num = Mathf.Abs(Dial - tuning.field13567_A);
		if (tuning.field13572_A)
		{
			tuning.field13568_a = 0f;
			bool flag = (tuning.field13570_b <= tuning.field13567_A && tuning.field13571_C >= tuning.field13567_A) || tuning.field13571_C - tuning.field13570_b > 0.5f;
			tuning.field13569_B = (flag ? (tuning.field13569_B + P_0) : 0f);
			if (tuning.field13569_B >= 0.7f)
			{
				Method13812_j();
			}
			return;
		}
		tuning.field13568_a = Mathf.Clamp(1f - (num - TuneLock * 0.5f) / 0.2f, 0f, 1f);
		tuning.field13569_B = ((num <= TuneLock) ? (tuning.field13569_B + P_0) : 0f);
		field13513_S = Mathf.Lerp(field13513_S, Mathf.Abs(Dial - field13512_r) / Mathf.Max(P_0, 0.0001f), 1f - Mathf.Exp(-12f * P_0));
		field13512_r = Dial;
		float num2 = Mathf.Clamp(field13513_S / 0.35f, 0f, 1f);
		float a = Mathf.Lerp(Mathf.DbToLinear(-16f) * (1f - tuning.field13568_a * tuning.field13568_a), Mathf.DbToLinear(-5f) * (1f - 0.7f * tuning.field13568_a), num2);
		Type841_x.Audio?.Method564_a("radio_tune_loop", Mathf.LinearToDb(Mathf.Max(a, 0.003f)), 0.94f + 0.2f * Mathf.Sin(Dial * 23f) + 0.08f * num2);
		if ((field13521_U -= P_0) <= 0f)
		{
			field13521_U = 0.1f;
			Type841_x.Audio?.Method576_C(TuneTrack, Mathf.Lerp(-50f, TuneDb, Mathf.Pow(tuning.field13568_a, 1.5f)), 0.12f);
		}
		field13463_h = 0.78f + 0.22f * tuning.field13568_a;
		if (field13464_B && tuning.field13568_a > 0.25f && (field13522_u -= P_0) <= 0f)
		{
			field13522_u = 0.35f + 0.5f * (float)Type841_x.field7594_A.NextDouble();
			Type841_x.Audio?.Method561_A("spark_zap", -17f, 0.9f);
		}
		if (tuning.field13569_B >= 0.7f)
		{
			Method13812_j();
		}
	}

	private void Method13812_j()
	{
		Type1376_C tuning = Tuning;
		if (tuning == null || tuning.field13573_a)
		{
			return;
		}
		tuning.field13573_a = true;
		field13450_A = Mode.None;
		field13463_h = 1f;
		Type841_x.Audio?.Method566_a("radio_tune_loop", 0.25f);
		if (!tuning.field13572_A)
		{
			tuning.field13568_a = 1f;
			Type841_x.Audio?.Method576_C(TuneTrack, TuneDb, 0.2f);
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(16);
			}
		}
		Hud.Method13542_d();
		Hud.Method13552_A(tuning.field13566_A);
	}

	private void Method13813_K()
	{
		Type841_x.Audio?.Method566_a("radio_tune_loop");
		if (field13523_e)
		{
			Type841_x.Audio?.Method576_C(null, -12f, 0.3f);
		}
		field13523_e = false;
	}

	private void Method13814_k()
	{
		if (Def.Picture != null && field13435_a.FindChild(Def.Picture, recursive: true, owned: false) is MeshInstance3D meshInstance3D)
		{
			field13525_B = meshInstance3D;
			field13525_B.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
			field13526_A = new ShaderMaterial
			{
				Shader = Type2250_j.Picture
			};
			field13526_A.SetShaderParameter("energy", 0f);
			Method13806_e(Dial);
		}
	}

	private float Method13815_A(Type1376_C P_0)
	{
		return 1.1f + 0.9f * (Dial - P_0.field13567_A);
	}

	private void Method13816_a(Type1312_v P_0)
	{
		Tuning = new Type1376_C
		{
			field13574_B = true,
			field13566_A = P_0,
			field13567_A = Method13807_J(),
			field13570_b = Dial,
			field13571_C = Dial,
			field13572_A = (P_0.Layer == "elko")
		};
		field13527_v = 0.37f;
		field13528_W = 1f;
		field13529_w = 0f;
		field13530_X = 0.8f;
		if (P_0.Layer != "ic")
		{
			Type841_x.Audio?.Method576_C(TuneTrack, TuneDb - 3f, 0.8f);
			field13523_e = true;
		}
		Hud.Method13542_d();
	}

	private void Method13817_f(float P_0)
	{
		if (field13525_B == null)
		{
			return;
		}
		int num;
		object obj;
		if (Testing)
		{
			num = ((field13463_h > 0f) ? 1 : 0);
			if (num != 0)
			{
				obj = field13526_A;
				goto IL_002d;
			}
		}
		else
		{
			num = 0;
		}
		obj = null;
		goto IL_002d;
		IL_002d:
		ShaderMaterial shaderMaterial = (ShaderMaterial)obj;
		if (field13525_B.MaterialOverride != shaderMaterial)
		{
			field13525_B.MaterialOverride = shaderMaterial;
		}
		if (num == 0)
		{
			return;
		}
		Type1376_C tuning = Tuning;
		float num2 = 0f;
		if (tuning != null && tuning.field13574_B)
		{
			float s = Dial - tuning.field13567_A;
			if (tuning.field13572_A)
			{
				num2 = Method13815_A(tuning);
			}
			else if (Mathf.Abs(s) > TuneLock)
			{
				num2 = (float)Mathf.Sign(s) * (0.22f + 2.6f * (Mathf.Abs(s) - TuneLock));
			}
			if (!tuning.field13573_a)
			{
				tuning.field13570_b = Mathf.Min(tuning.field13570_b, Dial);
				tuning.field13571_C = Mathf.Max(tuning.field13571_C, Dial);
				if (tuning.field13572_A)
				{
					tuning.field13568_a = 0f;
					bool flag = (tuning.field13570_b <= tuning.field13567_A + TuneLock && tuning.field13571_C >= tuning.field13567_A - TuneLock) || tuning.field13571_C - tuning.field13570_b > 0.5f;
					tuning.field13569_B = (flag ? (tuning.field13569_B + P_0) : 0f);
					if (tuning.field13569_B >= 1.2f)
					{
						Method13819_L();
					}
				}
				else
				{
					tuning.field13568_a = Mathf.Clamp(1f - (Mathf.Abs(s) - TuneLock) / 0.3f, 0f, 1f);
					tuning.field13569_B = ((num2 == 0f) ? (tuning.field13569_B + P_0) : 0f);
					if (tuning.field13569_B >= 0.7f)
					{
						Method13819_L();
					}
				}
			}
			if (tuning.field13566_A.Layer == "kotor" && (field13530_X -= P_0) <= 0f)
			{
				field13530_X = 0.9f + 1.1f * (float)Type841_x.field7594_A.NextDouble();
				field13529_w = 1f;
				Type841_x.Audio?.Method561_A("spark_zap", -15f, 0.9f);
			}
		}
		field13529_w = Mathf.MoveToward(field13529_w, 0f, P_0 * 2.4f);
		if (num2 != 0f)
		{
			field13527_v = Mathf.PosMod(field13527_v + num2 * P_0, 1f);
			field13528_W = Mathf.MoveToward(field13528_W, 1f, P_0 * 6f);
		}
		else
		{
			float num3 = ((field13527_v < 0.5f) ? 0f : 1f);
			field13527_v = Mathf.MoveToward(field13527_v, num3, P_0 * 1.5f);
			if (Mathf.IsEqualApprox(field13527_v, num3))
			{
				field13528_W = Mathf.MoveToward(field13528_W, 0f, P_0 * 5f);
			}
		}
		field13526_A.SetShaderParameter("energy", field13462_H);
		field13526_A.SetShaderParameter("roll", field13527_v);
		field13526_A.SetShaderParameter("slip", field13528_W);
		field13526_A.SetShaderParameter("lines", field13529_w);
	}

	private void Method13819_L()
	{
		Type1376_C tuning = Tuning;
		if (tuning == null || tuning.field13573_a)
		{
			return;
		}
		tuning.field13573_a = true;
		field13450_A = Mode.None;
		if (!tuning.field13572_A)
		{
			tuning.field13568_a = 1f;
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(16);
			}
		}
		Hud.Method13542_d();
		Hud.Method13552_A(tuning.field13566_A);
	}

	public void Method13820_G(float P_0)
	{
		Type1376_C tuning = Tuning;
		if (tuning != null && !tuning.field13573_a)
		{
			Method13806_e(Dial + P_0);
		}
	}

	public void Method13821_l()
	{
		if (Testing)
		{
			Testing = false;
			Tuning = null;
			Method13813_K();
			field13463_h = 0f;
			field13464_B = false;
			Type841_x.Audio?.Method566_a("tube_hum_loop");
			Type841_x.Audio?.Method561_A("ui_click", -6f, 0.6f);
			Hud.Method13542_d();
		}
	}

	private void Method13822_g(float P_0)
	{
		field13462_H = Mathf.MoveToward(field13462_H, field13463_h, P_0 * 2.6f);
		float num = field13462_H * (field13464_B ? (0.75f + 0.25f * Mathf.Sin(field13448_f * 31f)) : 1f);
		Type1376_C tuning = Tuning;
		bool flag = tuning != null && !tuning.field13574_B;
		if (field13438_A != null)
		{
			field13438_A.EmissionEnergyMultiplier = (flag ? 0.22f : 2.4f) * num;
		}
		if (field13441_A != null)
		{
			field13441_A.LightEnergy = (flag ? 0.1f : 0.3f) * num;
		}
	}

	public void Method13823_A(bool P_0 = false)
	{
		if (field13449_A || Type841_x.Root == null || Type841_x.Root.Transitioning)
		{
			return;
		}
		if (Dropping != null)
		{
			Method13736_F();
		}
		if (Working != null)
		{
			Method13772_g();
		}
		Method13708_d();
		field13449_A = true;
		Method13668_B();
		if (P_0)
		{
			GameRoot field13761_A = Type841_x.Root;
			Action<GameRoot.Screen> field13762_A = null;
			field13762_A = delegate(GameRoot.Screen screen)
			{
				field13761_A.a(field13762_A);
				if (screen == GameRoot.Screen.Shop)
				{
					Type814_X.Method6301_b("counter");
				}
			};
			field13761_A.A(field13762_A);
		}
		Type841_x.Root.Method6481_A(P_0);
	}

	public void Method13824_M()
	{
		if (field13449_A || Testing || Dropping != null)
		{
			return;
		}
		if (Working != null)
		{
			Method13772_g();
		}
		if (!Sim.Method12039_b(out var text))
		{
			Hud.Method13545_A(text, true);
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return;
		}
		Type1308_t project = Project;
		Sim.Method12040_ah();
		if (!Type841_x.State.Method6804_B("tear_guide_done"))
		{
			Type841_x.State.Method6805_A("tear_guide_done");
		}
		Method13708_d();
		Method13694_A(TearFace.Front);
		field13444_d -= Mathf.DegToRad(22f);
		Hud.Method13553_A(project);
	}

	public void Method13825_m()
	{
		if (!field13449_A && Type841_x.Root != null && !Type841_x.Root.Transitioning)
		{
			field13449_A = true;
			Method13668_B();
			Type841_x.Root.Method6481_A();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(64)
		{
			new MethodInfo(Type1377_c.field13575_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13576_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13577_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13578_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13579_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13580_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StandardMaterial3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13581_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13582_d, new PropertyInfo(Variant.Type.Transform3D, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13583_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13584_e, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13585_F, new PropertyInfo(Variant.Type.Basis, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13586_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13587_G, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13588_g, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "node", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13589_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13590_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13591_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13592_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13593_J, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13594_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "by", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13595_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13596_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13597_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13598_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13599_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "tool", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13600_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13601_N, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "swap", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "old", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13602_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13603_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13604_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13605_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13606_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "node", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "px", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "release", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13607_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13608_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13609_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "node", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "share", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13610_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13611_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13612_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13613_T, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "tail", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13614_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13615_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13616_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13617_V, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "canvas", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13618_v, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "node", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "held", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13619_W, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13620_w, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13621_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13622_x, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13623_Y, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13624_y, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13625_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13626_z, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13627_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13628_aa, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13629_aB, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13630_ab, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13631_aC, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13632_ac, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13633_aD, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "by", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13634_ad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13635_aE, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13636_ae, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "serve", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1377_c.field13637_aF, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1377_c.field13638_af, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1377_c.field13575_A && P_1.Count == 0)
		{
			Method13665_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13576_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13577_B && P_1.Count == 0)
		{
			Method13667_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13578_b && P_1.Count == 0)
		{
			Method13668_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13579_C && P_1.Count == 0)
		{
			Method13670_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13580_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method13671_A(VariantUtils.ConvertTo<Color>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13581_D && P_1.Count == 0)
		{
			Method13672_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13582_d && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Transform3D>(Method13673_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Node3D>(in P_1[1])));
			return true;
		}
		if (method == Type1377_c.field13583_E && P_1.Count == 0)
		{
			Method13674_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13584_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method13675_A(VariantUtils.ConvertTo<TearFace>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13585_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Basis>(Method13676_a(VariantUtils.ConvertTo<TearFace>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13586_f && P_1.Count == 0)
		{
			Method13679_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13587_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method13687_B(VariantUtils.ConvertTo<TearFace>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13588_g && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method13690_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13589_H && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13590_h && P_1.Count == 2)
		{
			Method13694_A(VariantUtils.ConvertTo<TearFace>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13591_I && P_1.Count == 1)
		{
			Method13697_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13592_i && P_1.Count == 1)
		{
			_UnhandledInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13593_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method13702_a(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13594_j && P_1.Count == 1)
		{
			Method13703_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13595_K && P_1.Count == 1)
		{
			Method13705_B(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13596_k && P_1.Count == 1)
		{
			Method13706_b(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13597_L && P_1.Count == 1)
		{
			Method13707_C(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13598_l && P_1.Count == 0)
		{
			Method13708_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13599_M && P_1.Count == 1)
		{
			Method13709_A(VariantUtils.ConvertTo<TearTool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13600_m && P_1.Count == 1)
		{
			Method13715_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13601_N && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method13727_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1])));
			return true;
		}
		if (method == Type1377_c.field13602_n && P_1.Count == 1)
		{
			Method13734_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13603_O && P_1.Count == 0)
		{
			Method13735_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13604_o && P_1.Count == 0)
		{
			Method13736_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13605_P && P_1.Count == 0)
		{
			Method13741_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13606_p && P_1.Count == 3)
		{
			Method13742_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13607_Q && P_1.Count == 1)
		{
			Method13745_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13608_q && P_1.Count == 0)
		{
			Method13746_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13609_R && P_1.Count == 2)
		{
			Method13747_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13610_r && P_1.Count == 0)
		{
			Method13772_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13611_S && P_1.Count == 0)
		{
			Method13773_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13612_s && P_1.Count == 1)
		{
			Method13775_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13613_T && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method13777_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type1377_c.field13614_t && P_1.Count == 2)
		{
			Method13780_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13615_U && P_1.Count == 2)
		{
			Method13781_a(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13616_u && P_1.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13617_V && P_1.Count == 1)
		{
			Method13783_c(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13618_v && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method13784_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1377_c.field13619_W && P_1.Count == 1)
		{
			Method13791_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13620_w && P_1.Count == 0)
		{
			Method13793_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13621_X && P_1.Count == 0)
		{
			Method13795_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13622_x && P_1.Count == 0)
		{
			Method13801_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13623_Y && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method13802_d(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13624_y && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method13803_E(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13625_Z && P_1.Count == 1)
		{
			Method13806_e(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13626_z && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method13807_J());
			return true;
		}
		if (method == Type1377_c.field13627_aA && P_1.Count == 1)
		{
			Method13811_F(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13628_aa && P_1.Count == 0)
		{
			Method13812_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13629_aB && P_1.Count == 0)
		{
			Method13813_K();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13630_ab && P_1.Count == 0)
		{
			Method13814_k();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13631_aC && P_1.Count == 1)
		{
			Method13817_f(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13632_ac && P_1.Count == 0)
		{
			Method13819_L();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13633_aD && P_1.Count == 1)
		{
			Method13820_G(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13634_ad && P_1.Count == 0)
		{
			Method13821_l();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13635_aE && P_1.Count == 1)
		{
			Method13822_g(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13636_ae && P_1.Count == 1)
		{
			Method13823_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13637_aF && P_1.Count == 0)
		{
			Method13824_M();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1377_c.field13638_af && P_1.Count == 0)
		{
			Method13825_m();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method13828_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1377_c.field13580_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method13671_A(VariantUtils.ConvertTo<Color>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13582_d && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Transform3D>(Method13673_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Node3D>(in P_1[1])));
			return true;
		}
		if (method == Type1377_c.field13584_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method13675_A(VariantUtils.ConvertTo<TearFace>(in P_1[0])));
			return true;
		}
		if (method == Type1377_c.field13585_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Basis>(Method13676_a(VariantUtils.ConvertTo<TearFace>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1377_c.field13575_A)
		{
			return true;
		}
		if (method == Type1377_c.field13576_a)
		{
			return true;
		}
		if (method == Type1377_c.field13577_B)
		{
			return true;
		}
		if (method == Type1377_c.field13578_b)
		{
			return true;
		}
		if (method == Type1377_c.field13579_C)
		{
			return true;
		}
		if (method == Type1377_c.field13580_c)
		{
			return true;
		}
		if (method == Type1377_c.field13581_D)
		{
			return true;
		}
		if (method == Type1377_c.field13582_d)
		{
			return true;
		}
		if (method == Type1377_c.field13583_E)
		{
			return true;
		}
		if (method == Type1377_c.field13584_e)
		{
			return true;
		}
		if (method == Type1377_c.field13585_F)
		{
			return true;
		}
		if (method == Type1377_c.field13586_f)
		{
			return true;
		}
		if (method == Type1377_c.field13587_G)
		{
			return true;
		}
		if (method == Type1377_c.field13588_g)
		{
			return true;
		}
		if (method == Type1377_c.field13589_H)
		{
			return true;
		}
		if (method == Type1377_c.field13590_h)
		{
			return true;
		}
		if (method == Type1377_c.field13591_I)
		{
			return true;
		}
		if (method == Type1377_c.field13592_i)
		{
			return true;
		}
		if (method == Type1377_c.field13593_J)
		{
			return true;
		}
		if (method == Type1377_c.field13594_j)
		{
			return true;
		}
		if (method == Type1377_c.field13595_K)
		{
			return true;
		}
		if (method == Type1377_c.field13596_k)
		{
			return true;
		}
		if (method == Type1377_c.field13597_L)
		{
			return true;
		}
		if (method == Type1377_c.field13598_l)
		{
			return true;
		}
		if (method == Type1377_c.field13599_M)
		{
			return true;
		}
		if (method == Type1377_c.field13600_m)
		{
			return true;
		}
		if (method == Type1377_c.field13601_N)
		{
			return true;
		}
		if (method == Type1377_c.field13602_n)
		{
			return true;
		}
		if (method == Type1377_c.field13603_O)
		{
			return true;
		}
		if (method == Type1377_c.field13604_o)
		{
			return true;
		}
		if (method == Type1377_c.field13605_P)
		{
			return true;
		}
		if (method == Type1377_c.field13606_p)
		{
			return true;
		}
		if (method == Type1377_c.field13607_Q)
		{
			return true;
		}
		if (method == Type1377_c.field13608_q)
		{
			return true;
		}
		if (method == Type1377_c.field13609_R)
		{
			return true;
		}
		if (method == Type1377_c.field13610_r)
		{
			return true;
		}
		if (method == Type1377_c.field13611_S)
		{
			return true;
		}
		if (method == Type1377_c.field13612_s)
		{
			return true;
		}
		if (method == Type1377_c.field13613_T)
		{
			return true;
		}
		if (method == Type1377_c.field13614_t)
		{
			return true;
		}
		if (method == Type1377_c.field13615_U)
		{
			return true;
		}
		if (method == Type1377_c.field13616_u)
		{
			return true;
		}
		if (method == Type1377_c.field13617_V)
		{
			return true;
		}
		if (method == Type1377_c.field13618_v)
		{
			return true;
		}
		if (method == Type1377_c.field13619_W)
		{
			return true;
		}
		if (method == Type1377_c.field13620_w)
		{
			return true;
		}
		if (method == Type1377_c.field13621_X)
		{
			return true;
		}
		if (method == Type1377_c.field13622_x)
		{
			return true;
		}
		if (method == Type1377_c.field13623_Y)
		{
			return true;
		}
		if (method == Type1377_c.field13624_y)
		{
			return true;
		}
		if (method == Type1377_c.field13625_Z)
		{
			return true;
		}
		if (method == Type1377_c.field13626_z)
		{
			return true;
		}
		if (method == Type1377_c.field13627_aA)
		{
			return true;
		}
		if (method == Type1377_c.field13628_aa)
		{
			return true;
		}
		if (method == Type1377_c.field13629_aB)
		{
			return true;
		}
		if (method == Type1377_c.field13630_ab)
		{
			return true;
		}
		if (method == Type1377_c.field13631_aC)
		{
			return true;
		}
		if (method == Type1377_c.field13632_ac)
		{
			return true;
		}
		if (method == Type1377_c.field13633_aD)
		{
			return true;
		}
		if (method == Type1377_c.field13634_ad)
		{
			return true;
		}
		if (method == Type1377_c.field13635_aE)
		{
			return true;
		}
		if (method == Type1377_c.field13636_ae)
		{
			return true;
		}
		if (method == Type1377_c.field13637_aF)
		{
			return true;
		}
		if (method == Type1377_c.field13638_af)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1378_D.field13639_A)
		{
			Hud = VariantUtils.ConvertTo<TearHud>(in value);
			return true;
		}
		if (name == Type1378_D.field13640_a)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13641_B)
		{
			Tool = VariantUtils.ConvertTo<TearTool>(in value);
			return true;
		}
		if (name == Type1378_D.field13642_b)
		{
			Pointer = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1378_D.field13643_C)
		{
			Hold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13644_c)
		{
			Testing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13646_d)
		{
			BottomUsed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13647_E)
		{
			TopUsed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13648_e)
		{
			LeftUsed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13662_l)
		{
			IronDown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13663_M)
		{
			WireOn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13672_q)
		{
			Dial = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13678_t)
		{
			field13423_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1378_D.field13679_U)
		{
			field13434_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13680_u)
		{
			field13435_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13681_V)
		{
			field13436_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13682_v)
		{
			field13437_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13683_W)
		{
			field13438_A = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13684_w)
		{
			field13439_a = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13685_X)
		{
			field13440_B = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13686_x)
		{
			field13441_A = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13687_Y)
		{
			field13442_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13688_y)
		{
			field13443_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13689_Z)
		{
			field13444_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13690_z)
		{
			field13445_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13691_aA)
		{
			field13446_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13692_aa)
		{
			field13447_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13693_aB)
		{
			field13448_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13694_ab)
		{
			field13449_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13695_aC)
		{
			field13450_A = VariantUtils.ConvertTo<Mode>(in value);
			return true;
		}
		if (name == Type1378_D.field13696_ac)
		{
			field13451_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1378_D.field13697_aD)
		{
			field13452_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1378_D.field13698_ad)
		{
			field13456_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13699_aE)
		{
			field13462_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13700_ae)
		{
			field13463_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13701_aF)
		{
			field13464_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13702_af)
		{
			field13467_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1378_D.field13703_aG)
		{
			field13468_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13704_ag)
		{
			field13472_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13705_aH)
		{
			field13475_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13706_ah)
		{
			field13478_a = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13707_aI)
		{
			field13479_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13708_ai)
		{
			field13483_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13709_aJ)
		{
			field13491_c = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1378_D.field13710_aj)
		{
			field13492_D = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1378_D.field13711_aK)
		{
			field13493_d = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1378_D.field13712_ak)
		{
			field13494_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13713_aL)
		{
			field13495_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13714_al)
		{
			field13496_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13715_aM)
		{
			field13497_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13716_am)
		{
			field13498_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13717_aN)
		{
			field13499_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13718_an)
		{
			field13500_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13719_aO)
		{
			field13501_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13720_ao)
		{
			field13502_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1378_D.field13721_aP)
		{
			field13505_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13722_ap)
		{
			field13512_r = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13723_aQ)
		{
			field13513_S = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13724_aq)
		{
			field13516_a = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13725_aR)
		{
			field13517_c = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1378_D.field13726_ar)
		{
			field13518_D = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1378_D.field13727_aS)
		{
			field13519_d = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1378_D.field13728_as)
		{
			field13520_t = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13729_aT)
		{
			field13521_U = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13730_at)
		{
			field13522_u = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13731_aU)
		{
			field13523_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1378_D.field13732_au)
		{
			field13525_B = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type1378_D.field13733_aV)
		{
			field13526_A = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type1378_D.field13734_av)
		{
			field13527_v = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13735_aW)
		{
			field13528_W = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13736_aw)
		{
			field13529_w = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1378_D.field13737_aX)
		{
			field13530_X = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1378_D.field13639_A)
		{
			value = VariantUtils.CreateFrom<TearHud>(Hud);
			return true;
		}
		if (name == Type1378_D.field13640_a)
		{
			value = VariantUtils.CreateFrom<Camera3D>(Camera);
			return true;
		}
		if (name == Type1378_D.field13641_B)
		{
			value = VariantUtils.CreateFrom<TearTool>(Tool);
			return true;
		}
		Vector2 from;
		if (name == Type1378_D.field13642_b)
		{
			from = Pointer;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type1378_D.field13643_C)
		{
			from2 = Hold;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type1378_D.field13644_c)
		{
			from3 = Testing;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13645_D)
		{
			value = VariantUtils.CreateFrom<Vector3>(CamPos);
			return true;
		}
		if (name == Type1378_D.field13646_d)
		{
			from2 = BottomUsed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13647_E)
		{
			from2 = TopUsed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13648_e)
		{
			from2 = LeftUsed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13649_F)
		{
			from3 = Settled;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13650_f)
		{
			from3 = PointerOnUi;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13651_G)
		{
			from2 = Nearness;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13652_g)
		{
			from2 = DropOffset;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13653_H)
		{
			from2 = DropTolerance;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13654_h)
		{
			from2 = DropLimit;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13655_I)
		{
			from2 = DropSpeed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13656_i)
		{
			from2 = TurnSpeed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13657_J)
		{
			from2 = RubOver;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13658_j)
		{
			from = IronTip;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1378_D.field13659_K)
		{
			from = WireTip;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1378_D.field13660_k)
		{
			from = IronGrip;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1378_D.field13661_L)
		{
			from = WireGrip;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1378_D.field13662_l)
		{
			from3 = IronDown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13663_M)
		{
			from3 = WireOn;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13664_m)
		{
			from3 = IronHeld;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13665_N)
		{
			from3 = WireHeld;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13666_n)
		{
			from3 = WireMissing;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13667_O)
		{
			from2 = GreenAt;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13668_o)
		{
			from2 = OverAt;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13669_P)
		{
			from2 = FillMax;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13670_p)
		{
			from3 = LegsReady;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13671_Q)
		{
			from3 = ProbeLocked;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1378_D.field13672_q)
		{
			from2 = Dial;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13673_R)
		{
			from2 = TuneLock;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13674_r)
		{
			from = TuneDir;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1378_D.field13675_S)
		{
			from2 = TunePx;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13676_s)
		{
			from2 = TuneDb;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13677_T)
		{
			from2 = RollSpeed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1378_D.field13678_t)
		{
			value = VariantUtils.CreateFrom(in field13423_a);
			return true;
		}
		if (name == Type1378_D.field13679_U)
		{
			value = VariantUtils.CreateFrom(in field13434_A);
			return true;
		}
		if (name == Type1378_D.field13680_u)
		{
			value = VariantUtils.CreateFrom(in field13435_a);
			return true;
		}
		if (name == Type1378_D.field13681_V)
		{
			value = VariantUtils.CreateFrom(in field13436_B);
			return true;
		}
		if (name == Type1378_D.field13682_v)
		{
			value = VariantUtils.CreateFrom(in field13437_A);
			return true;
		}
		if (name == Type1378_D.field13683_W)
		{
			value = VariantUtils.CreateFrom(in field13438_A);
			return true;
		}
		if (name == Type1378_D.field13684_w)
		{
			value = VariantUtils.CreateFrom(in field13439_a);
			return true;
		}
		if (name == Type1378_D.field13685_X)
		{
			value = VariantUtils.CreateFrom(in field13440_B);
			return true;
		}
		if (name == Type1378_D.field13686_x)
		{
			value = VariantUtils.CreateFrom(in field13441_A);
			return true;
		}
		if (name == Type1378_D.field13687_Y)
		{
			value = VariantUtils.CreateFrom(in field13442_c);
			return true;
		}
		if (name == Type1378_D.field13688_y)
		{
			value = VariantUtils.CreateFrom(in field13443_D);
			return true;
		}
		if (name == Type1378_D.field13689_Z)
		{
			value = VariantUtils.CreateFrom(in field13444_d);
			return true;
		}
		if (name == Type1378_D.field13690_z)
		{
			value = VariantUtils.CreateFrom(in field13445_E);
			return true;
		}
		if (name == Type1378_D.field13691_aA)
		{
			value = VariantUtils.CreateFrom(in field13446_e);
			return true;
		}
		if (name == Type1378_D.field13692_aa)
		{
			value = VariantUtils.CreateFrom(in field13447_F);
			return true;
		}
		if (name == Type1378_D.field13693_aB)
		{
			value = VariantUtils.CreateFrom(in field13448_f);
			return true;
		}
		if (name == Type1378_D.field13694_ab)
		{
			value = VariantUtils.CreateFrom(in field13449_A);
			return true;
		}
		if (name == Type1378_D.field13695_aC)
		{
			value = VariantUtils.CreateFrom(in field13450_A);
			return true;
		}
		if (name == Type1378_D.field13696_ac)
		{
			value = VariantUtils.CreateFrom(in field13451_a);
			return true;
		}
		if (name == Type1378_D.field13697_aD)
		{
			value = VariantUtils.CreateFrom(in field13452_B);
			return true;
		}
		if (name == Type1378_D.field13698_ad)
		{
			value = VariantUtils.CreateFrom(in field13456_G);
			return true;
		}
		if (name == Type1378_D.field13699_aE)
		{
			value = VariantUtils.CreateFrom(in field13462_H);
			return true;
		}
		if (name == Type1378_D.field13700_ae)
		{
			value = VariantUtils.CreateFrom(in field13463_h);
			return true;
		}
		if (name == Type1378_D.field13701_aF)
		{
			value = VariantUtils.CreateFrom(in field13464_B);
			return true;
		}
		if (name == Type1378_D.field13702_af)
		{
			value = VariantUtils.CreateFrom(in field13467_b);
			return true;
		}
		if (name == Type1378_D.field13703_aG)
		{
			value = VariantUtils.CreateFrom(in field13468_I);
			return true;
		}
		if (name == Type1378_D.field13704_ag)
		{
			value = VariantUtils.CreateFrom(in field13472_K);
			return true;
		}
		if (name == Type1378_D.field13705_aH)
		{
			value = VariantUtils.CreateFrom(in field13475_k);
			return true;
		}
		if (name == Type1378_D.field13706_ah)
		{
			value = VariantUtils.CreateFrom(in field13478_a);
			return true;
		}
		if (name == Type1378_D.field13707_aI)
		{
			value = VariantUtils.CreateFrom(in field13479_L);
			return true;
		}
		if (name == Type1378_D.field13708_ai)
		{
			value = VariantUtils.CreateFrom(in field13483_b);
			return true;
		}
		if (name == Type1378_D.field13709_aJ)
		{
			value = VariantUtils.CreateFrom(in field13491_c);
			return true;
		}
		if (name == Type1378_D.field13710_aj)
		{
			value = VariantUtils.CreateFrom(in field13492_D);
			return true;
		}
		if (name == Type1378_D.field13711_aK)
		{
			value = VariantUtils.CreateFrom(in field13493_d);
			return true;
		}
		if (name == Type1378_D.field13712_ak)
		{
			value = VariantUtils.CreateFrom(in field13494_D);
			return true;
		}
		if (name == Type1378_D.field13713_aL)
		{
			value = VariantUtils.CreateFrom(in field13495_d);
			return true;
		}
		if (name == Type1378_D.field13714_al)
		{
			value = VariantUtils.CreateFrom(in field13496_N);
			return true;
		}
		if (name == Type1378_D.field13715_aM)
		{
			value = VariantUtils.CreateFrom(in field13497_n);
			return true;
		}
		if (name == Type1378_D.field13716_am)
		{
			value = VariantUtils.CreateFrom(in field13498_O);
			return true;
		}
		if (name == Type1378_D.field13717_aN)
		{
			value = VariantUtils.CreateFrom(in field13499_o);
			return true;
		}
		if (name == Type1378_D.field13718_an)
		{
			value = VariantUtils.CreateFrom(in field13500_P);
			return true;
		}
		if (name == Type1378_D.field13719_aO)
		{
			value = VariantUtils.CreateFrom(in field13501_p);
			return true;
		}
		if (name == Type1378_D.field13720_ao)
		{
			value = VariantUtils.CreateFrom(in field13502_C);
			return true;
		}
		if (name == Type1378_D.field13721_aP)
		{
			value = VariantUtils.CreateFrom(in field13505_E);
			return true;
		}
		if (name == Type1378_D.field13722_ap)
		{
			value = VariantUtils.CreateFrom(in field13512_r);
			return true;
		}
		if (name == Type1378_D.field13723_aQ)
		{
			value = VariantUtils.CreateFrom(in field13513_S);
			return true;
		}
		if (name == Type1378_D.field13724_aq)
		{
			value = VariantUtils.CreateFrom(in field13516_a);
			return true;
		}
		if (name == Type1378_D.field13725_aR)
		{
			value = VariantUtils.CreateFrom(in field13517_c);
			return true;
		}
		if (name == Type1378_D.field13726_ar)
		{
			value = VariantUtils.CreateFrom(in field13518_D);
			return true;
		}
		if (name == Type1378_D.field13727_aS)
		{
			value = VariantUtils.CreateFrom(in field13519_d);
			return true;
		}
		if (name == Type1378_D.field13728_as)
		{
			value = VariantUtils.CreateFrom(in field13520_t);
			return true;
		}
		if (name == Type1378_D.field13729_aT)
		{
			value = VariantUtils.CreateFrom(in field13521_U);
			return true;
		}
		if (name == Type1378_D.field13730_at)
		{
			value = VariantUtils.CreateFrom(in field13522_u);
			return true;
		}
		if (name == Type1378_D.field13731_aU)
		{
			value = VariantUtils.CreateFrom(in field13523_e);
			return true;
		}
		if (name == Type1378_D.field13732_au)
		{
			value = VariantUtils.CreateFrom(in field13525_B);
			return true;
		}
		if (name == Type1378_D.field13733_aV)
		{
			value = VariantUtils.CreateFrom(in field13526_A);
			return true;
		}
		if (name == Type1378_D.field13734_av)
		{
			value = VariantUtils.CreateFrom(in field13527_v);
			return true;
		}
		if (name == Type1378_D.field13735_aW)
		{
			value = VariantUtils.CreateFrom(in field13528_W);
			return true;
		}
		if (name == Type1378_D.field13736_aw)
		{
			value = VariantUtils.CreateFrom(in field13529_w);
			return true;
		}
		if (name == Type1378_D.field13737_aX)
		{
			value = VariantUtils.CreateFrom(in field13530_X);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1378_D.field13678_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13639_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13640_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1378_D.field13641_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13642_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13679_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13680_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13681_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13682_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13683_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13684_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13685_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13686_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13687_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13688_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13689_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13690_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13691_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13692_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13693_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13694_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1378_D.field13695_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13696_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13697_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13698_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13643_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13644_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13699_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13700_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13701_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1378_D.field13702_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13703_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1378_D.field13645_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13646_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13647_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13648_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13704_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13649_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13705_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13650_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13651_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13706_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13707_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13652_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13653_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13654_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13655_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13656_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13657_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13708_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13658_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13659_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13660_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13661_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13662_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13663_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13664_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13665_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13666_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13667_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13668_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13669_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13670_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13709_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13710_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13711_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13712_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13713_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13714_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13715_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13716_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13717_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13718_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13719_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1378_D.field13720_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13721_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13671_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13672_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13722_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13723_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13673_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13724_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1378_D.field13725_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1378_D.field13726_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1378_D.field13727_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13728_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13729_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13730_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1378_D.field13731_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1378_D.field13674_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13675_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13676_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13732_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1378_D.field13733_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13734_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13735_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13736_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13737_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1378_D.field13677_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1378_D.field13639_A, Variant.From<TearHud>(Hud));
		P_0.AddProperty(Type1378_D.field13640_a, Variant.From<Camera3D>(Camera));
		P_0.AddProperty(Type1378_D.field13641_B, Variant.From<TearTool>(Tool));
		P_0.AddProperty(Type1378_D.field13642_b, Variant.From<Vector2>(Pointer));
		P_0.AddProperty(Type1378_D.field13643_C, Variant.From<float>(Hold));
		P_0.AddProperty(Type1378_D.field13644_c, Variant.From<bool>(Testing));
		P_0.AddProperty(Type1378_D.field13646_d, Variant.From<float>(BottomUsed));
		P_0.AddProperty(Type1378_D.field13647_E, Variant.From<float>(TopUsed));
		P_0.AddProperty(Type1378_D.field13648_e, Variant.From<float>(LeftUsed));
		P_0.AddProperty(Type1378_D.field13662_l, Variant.From<bool>(IronDown));
		P_0.AddProperty(Type1378_D.field13663_M, Variant.From<bool>(WireOn));
		P_0.AddProperty(Type1378_D.field13672_q, Variant.From<float>(Dial));
		P_0.AddProperty(Type1378_D.field13678_t, Variant.From(in field13423_a));
		P_0.AddProperty(Type1378_D.field13679_U, Variant.From(in field13434_A));
		P_0.AddProperty(Type1378_D.field13680_u, Variant.From(in field13435_a));
		P_0.AddProperty(Type1378_D.field13681_V, Variant.From(in field13436_B));
		P_0.AddProperty(Type1378_D.field13682_v, Variant.From(in field13437_A));
		P_0.AddProperty(Type1378_D.field13683_W, Variant.From(in field13438_A));
		P_0.AddProperty(Type1378_D.field13684_w, Variant.From(in field13439_a));
		P_0.AddProperty(Type1378_D.field13685_X, Variant.From(in field13440_B));
		P_0.AddProperty(Type1378_D.field13686_x, Variant.From(in field13441_A));
		P_0.AddProperty(Type1378_D.field13687_Y, Variant.From(in field13442_c));
		P_0.AddProperty(Type1378_D.field13688_y, Variant.From(in field13443_D));
		P_0.AddProperty(Type1378_D.field13689_Z, Variant.From(in field13444_d));
		P_0.AddProperty(Type1378_D.field13690_z, Variant.From(in field13445_E));
		P_0.AddProperty(Type1378_D.field13691_aA, Variant.From(in field13446_e));
		P_0.AddProperty(Type1378_D.field13692_aa, Variant.From(in field13447_F));
		P_0.AddProperty(Type1378_D.field13693_aB, Variant.From(in field13448_f));
		P_0.AddProperty(Type1378_D.field13694_ab, Variant.From(in field13449_A));
		P_0.AddProperty(Type1378_D.field13695_aC, Variant.From(in field13450_A));
		P_0.AddProperty(Type1378_D.field13696_ac, Variant.From(in field13451_a));
		P_0.AddProperty(Type1378_D.field13697_aD, Variant.From(in field13452_B));
		P_0.AddProperty(Type1378_D.field13698_ad, Variant.From(in field13456_G));
		P_0.AddProperty(Type1378_D.field13699_aE, Variant.From(in field13462_H));
		P_0.AddProperty(Type1378_D.field13700_ae, Variant.From(in field13463_h));
		P_0.AddProperty(Type1378_D.field13701_aF, Variant.From(in field13464_B));
		P_0.AddProperty(Type1378_D.field13702_af, Variant.From(in field13467_b));
		P_0.AddProperty(Type1378_D.field13703_aG, Variant.From(in field13468_I));
		P_0.AddProperty(Type1378_D.field13704_ag, Variant.From(in field13472_K));
		P_0.AddProperty(Type1378_D.field13705_aH, Variant.From(in field13475_k));
		P_0.AddProperty(Type1378_D.field13706_ah, Variant.From(in field13478_a));
		P_0.AddProperty(Type1378_D.field13707_aI, Variant.From(in field13479_L));
		P_0.AddProperty(Type1378_D.field13708_ai, Variant.From(in field13483_b));
		P_0.AddProperty(Type1378_D.field13709_aJ, Variant.From(in field13491_c));
		P_0.AddProperty(Type1378_D.field13710_aj, Variant.From(in field13492_D));
		P_0.AddProperty(Type1378_D.field13711_aK, Variant.From(in field13493_d));
		P_0.AddProperty(Type1378_D.field13712_ak, Variant.From(in field13494_D));
		P_0.AddProperty(Type1378_D.field13713_aL, Variant.From(in field13495_d));
		P_0.AddProperty(Type1378_D.field13714_al, Variant.From(in field13496_N));
		P_0.AddProperty(Type1378_D.field13715_aM, Variant.From(in field13497_n));
		P_0.AddProperty(Type1378_D.field13716_am, Variant.From(in field13498_O));
		P_0.AddProperty(Type1378_D.field13717_aN, Variant.From(in field13499_o));
		P_0.AddProperty(Type1378_D.field13718_an, Variant.From(in field13500_P));
		P_0.AddProperty(Type1378_D.field13719_aO, Variant.From(in field13501_p));
		P_0.AddProperty(Type1378_D.field13720_ao, Variant.From(in field13502_C));
		P_0.AddProperty(Type1378_D.field13721_aP, Variant.From(in field13505_E));
		P_0.AddProperty(Type1378_D.field13722_ap, Variant.From(in field13512_r));
		P_0.AddProperty(Type1378_D.field13723_aQ, Variant.From(in field13513_S));
		P_0.AddProperty(Type1378_D.field13724_aq, Variant.From(in field13516_a));
		P_0.AddProperty(Type1378_D.field13725_aR, Variant.From(in field13517_c));
		P_0.AddProperty(Type1378_D.field13726_ar, Variant.From(in field13518_D));
		P_0.AddProperty(Type1378_D.field13727_aS, Variant.From(in field13519_d));
		P_0.AddProperty(Type1378_D.field13728_as, Variant.From(in field13520_t));
		P_0.AddProperty(Type1378_D.field13729_aT, Variant.From(in field13521_U));
		P_0.AddProperty(Type1378_D.field13730_at, Variant.From(in field13522_u));
		P_0.AddProperty(Type1378_D.field13731_aU, Variant.From(in field13523_e));
		P_0.AddProperty(Type1378_D.field13732_au, Variant.From(in field13525_B));
		P_0.AddProperty(Type1378_D.field13733_aV, Variant.From(in field13526_A));
		P_0.AddProperty(Type1378_D.field13734_av, Variant.From(in field13527_v));
		P_0.AddProperty(Type1378_D.field13735_aW, Variant.From(in field13528_W));
		P_0.AddProperty(Type1378_D.field13736_aw, Variant.From(in field13529_w));
		P_0.AddProperty(Type1378_D.field13737_aX, Variant.From(in field13530_X));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1378_D.field13639_A, out var value))
		{
			Hud = value.As<TearHud>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13640_a, out var value2))
		{
			Camera = value2.As<Camera3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13641_B, out var value3))
		{
			Tool = value3.As<TearTool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13642_b, out var value4))
		{
			Pointer = value4.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13643_C, out var value5))
		{
			Hold = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13644_c, out var value6))
		{
			Testing = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13646_d, out var value7))
		{
			BottomUsed = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13647_E, out var value8))
		{
			TopUsed = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13648_e, out var value9))
		{
			LeftUsed = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13662_l, out var value10))
		{
			IronDown = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13663_M, out var value11))
		{
			WireOn = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13672_q, out var value12))
		{
			Dial = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13678_t, out var value13))
		{
			field13423_a = value13.As<int>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13679_U, out var value14))
		{
			field13434_A = value14.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13680_u, out var value15))
		{
			field13435_a = value15.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13681_V, out var value16))
		{
			field13436_B = value16.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13682_v, out var value17))
		{
			field13437_A = value17.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13683_W, out var value18))
		{
			field13438_A = value18.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13684_w, out var value19))
		{
			field13439_a = value19.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13685_X, out var value20))
		{
			field13440_B = value20.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13686_x, out var value21))
		{
			field13441_A = value21.As<OmniLight3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13687_Y, out var value22))
		{
			field13442_c = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13688_y, out var value23))
		{
			field13443_D = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13689_Z, out var value24))
		{
			field13444_d = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13690_z, out var value25))
		{
			field13445_E = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13691_aA, out var value26))
		{
			field13446_e = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13692_aa, out var value27))
		{
			field13447_F = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13693_aB, out var value28))
		{
			field13448_f = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13694_ab, out var value29))
		{
			field13449_A = value29.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13695_aC, out var value30))
		{
			field13450_A = value30.As<Mode>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13696_ac, out var value31))
		{
			field13451_a = value31.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13697_aD, out var value32))
		{
			field13452_B = value32.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13698_ad, out var value33))
		{
			field13456_G = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13699_aE, out var value34))
		{
			field13462_H = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13700_ae, out var value35))
		{
			field13463_h = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13701_aF, out var value36))
		{
			field13464_B = value36.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13702_af, out var value37))
		{
			field13467_b = value37.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13703_aG, out var value38))
		{
			field13468_I = value38.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13704_ag, out var value39))
		{
			field13472_K = value39.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13705_aH, out var value40))
		{
			field13475_k = value40.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13706_ah, out var value41))
		{
			field13478_a = value41.As<OmniLight3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13707_aI, out var value42))
		{
			field13479_L = value42.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13708_ai, out var value43))
		{
			field13483_b = value43.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13709_aJ, out var value44))
		{
			field13491_c = value44.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13710_aj, out var value45))
		{
			field13492_D = value45.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13711_aK, out var value46))
		{
			field13493_d = value46.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13712_ak, out var value47))
		{
			field13494_D = value47.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13713_aL, out var value48))
		{
			field13495_d = value48.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13714_al, out var value49))
		{
			field13496_N = value49.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13715_aM, out var value50))
		{
			field13497_n = value50.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13716_am, out var value51))
		{
			field13498_O = value51.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13717_aN, out var value52))
		{
			field13499_o = value52.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13718_an, out var value53))
		{
			field13500_P = value53.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13719_aO, out var value54))
		{
			field13501_p = value54.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13720_ao, out var value55))
		{
			field13502_C = value55.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13721_aP, out var value56))
		{
			field13505_E = value56.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13722_ap, out var value57))
		{
			field13512_r = value57.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13723_aQ, out var value58))
		{
			field13513_S = value58.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13724_aq, out var value59))
		{
			field13516_a = value59.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13725_aR, out var value60))
		{
			field13517_c = value60.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13726_ar, out var value61))
		{
			field13518_D = value61.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13727_aS, out var value62))
		{
			field13519_d = value62.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13728_as, out var value63))
		{
			field13520_t = value63.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13729_aT, out var value64))
		{
			field13521_U = value64.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13730_at, out var value65))
		{
			field13522_u = value65.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13731_aU, out var value66))
		{
			field13523_e = value66.As<bool>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13732_au, out var value67))
		{
			field13525_B = value67.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13733_aV, out var value68))
		{
			field13526_A = value68.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13734_av, out var value69))
		{
			field13527_v = value69.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13735_aW, out var value70))
		{
			field13528_W = value70.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13736_aw, out var value71))
		{
			field13529_w = value71.As<float>();
		}
		if (P_0.TryGetProperty(Type1378_D.field13737_aX, out var value72))
		{
			field13530_X = value72.As<float>();
		}
	}

	[CompilerGenerated]
	private bool Method13837_J(Type1371_A P_0)
	{
		if (P_0.field13531_A.Kind == TearKind.Socket)
		{
			return State.Off.Contains(P_0.Node);
		}
		return false;
	}

	[CompilerGenerated]
	private Vector2 Method13838_A(Basis P_0, ref Type1384_G P_1)
	{
		return Camera.UnprojectPosition(P_1.field13754_A * (P_1.field13755_a.Origin + P_0 * (Vector3.Down * 0.02f))) - P_1.field13756_A;
	}

	[CompilerGenerated]
	private bool Method13839_b(string P_0)
	{
		return State.Rub.GetValueOrDefault(P_0) < 1f;
	}

	[CompilerGenerated]
	private float Method13840_C(string P_0)
	{
		return State.Over.GetValueOrDefault(P_0);
	}
}
