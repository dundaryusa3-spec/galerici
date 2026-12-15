using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

[Type730_o(StepKind.Heat)]
[Type730_o(StepKind.Seal)]
[ScriptPath("res://src/Bench/Games/TraceGame.cs")]
public class TraceGame : MiniGame
{
	private enum SealStage
	{
		Prep,
		Trace,
		Press,
		Done
	}

	private enum Cell : byte
	{
		Empty,
		Good,
		Thick,
		Gap,
		Patched
	}

	public class Type710_B : Type733_A
	{
		public static readonly StringName field6678_A = "Begin";

		public static readonly StringName field6679_a = "Tick";

		public static readonly StringName field6680_B = "OnInput";

		public static readonly StringName field6681_b = "End";

		public static readonly StringName field6682_C = "TipOnSeam";

		public static readonly StringName field6683_c = "MountGauge";

		public static readonly StringName field6684_D = "Xray";

		public static readonly StringName field6685_d = "AddRibbon";

		public static readonly StringName field6686_E = "SoftDot";

		public static readonly StringName field6687_e = "SegmentDone";

		public static readonly StringName field6688_F = "SegmentTemp";

		public static readonly StringName field6689_f = "SegmentCentre";

		public static readonly StringName field6690_G = "BeginHeat";

		public static readonly StringName field6691_g = "ShowHeatStatus";

		public static readonly StringName field6692_H = "HeatAt";

		public static readonly StringName field6693_h = "TickHeat";

		public static readonly StringName field6694_I = "FadeHeatFx";

		public static readonly StringName field6695_i = "PaintSegment";

		public static readonly StringName field6696_J = "FinishSegment";

		public static readonly StringName field6697_j = "Overheat";

		public static readonly StringName field6698_K = "FinishHeat";

		public static readonly StringName field6699_k = "Count";

		public static readonly StringName field6700_L = "BeginSeal";

		public static readonly StringName field6701_l = "FloatCover";

		public static readonly StringName field6702_M = "CoverLanded";

		public static readonly StringName field6703_m = "SeamOnScreen";

		public static readonly StringName field6704_N = "FrameSeam";

		public static readonly StringName field6705_n = "SeamFramed";

		public static readonly StringName field6706_O = "EnterTrace";

		public static readonly StringName field6707_o = "ShowCell";

		public static readonly StringName field6708_P = "CellOf";

		public static readonly StringName field6709_p = "TickSeal";

		public static readonly StringName field6710_Q = "TickTrace";

		public static readonly StringName field6711_q = "TickFinger";

		public static readonly StringName field6712_R = "Lay";

		public static readonly StringName field6713_r = "LineScore";

		public static readonly StringName field6714_S = "EnterPress";

		public static readonly StringName field6715_s = "PressRadiusPx";

		public static readonly StringName field6716_T = "TryPress";

		public static readonly StringName field6717_t = "StopPress";

		public static readonly StringName field6718_U = "TickPress";

		public static readonly StringName field6719_u = "Sealed";
	}

	public class Type711_b : Type734_a
	{
		public static readonly StringName field6720_A = "Progress01";

		public static readonly StringName field6721_a = "FinalScore";

		public static readonly StringName field6722_B = "Meter";

		public static readonly StringName field6723_b = "AtFinger";

		public static readonly StringName field6724_C = "HeatLocked";

		public static readonly StringName field6725_c = "Overheats";

		public static readonly StringName field6726_D = "SegmentCount";

		public static readonly StringName field6727_d = "PasFrom";

		public static readonly StringName field6728_E = "PasTo";

		public static readonly StringName field6729_e = "SealPhase";

		public static readonly StringName field6730_F = "Gaps";

		public static readonly StringName field6731_f = "Blobs";

		public static readonly StringName field6732_G = "SpeedFrom";

		public static readonly StringName field6733_g = "SpeedTo";

		public static readonly StringName field6734_H = "Tolerance";

		public static readonly StringName field6735_h = "PressPoint";

		public static readonly StringName field6736_I = "Laying";

		public static readonly StringName field6737_i = "Pressing";

		public static readonly StringName field6738_J = "Breaks";

		public static readonly StringName field6739_j = "PressWait";

		public static readonly StringName field6740_K = "PressPalm";

		public static readonly StringName field6741_k = "_cover";

		public static readonly StringName field6742_L = "_hand";

		public static readonly StringName field6743_l = "_meter";

		public static readonly StringName field6744_M = "_pathH";

		public static readonly StringName field6745_m = "_timer";

		public static readonly StringName field6746_N = "_final";

		public static readonly StringName field6747_n = "_clock";

		public static readonly StringName field6748_O = "_heat";

		public static readonly StringName field6749_o = "_tween";

		public static readonly StringName field6750_P = "_temp";

		public static readonly StringName field6751_p = "_inPas";

		public static readonly StringName field6752_Q = "_segPts";

		public static readonly StringName field6753_q = "_segMid";

		public static readonly StringName field6754_R = "_segMat";

		public static readonly StringName field6755_r = "_pasLo";

		public static readonly StringName field6756_S = "_pasHi";

		public static readonly StringName field6757_s = "_heatRate";

		public static readonly StringName field6758_T = "_coolRate";

		public static readonly StringName field6759_t = "_radius";

		public static readonly StringName field6760_U = "_core";

		public static readonly StringName field6761_u = "_heatFast";

		public static readonly StringName field6762_V = "_heatHold";

		public static readonly StringName field6763_v = "_heatLocked";

		public static readonly StringName field6764_W = "_burnGrace";

		public static readonly StringName field6765_w = "_loopVol";

		public static readonly StringName field6766_X = "_loopPitch";

		public static readonly StringName field6767_x = "_sizzle";

		public static readonly StringName field6768_Y = "_spot";

		public static readonly StringName field6769_y = "_overheats";

		public static readonly StringName field6770_Z = "_doneCount";

		public static readonly StringName field6771_z = "_shimmer";

		public static readonly StringName field6772_aA = "_hotSpot";

		public static readonly StringName field6773_aa = "_hotMat";

		public static readonly StringName field6774_aB = "_stage";

		public static readonly StringName field6775_ab = "_cellMesh";

		public static readonly StringName field6776_aC = "_thin";

		public static readonly StringName field6777_ac = "_bead";

		public static readonly StringName field6778_aD = "_thick";

		public static readonly StringName field6779_ad = "_beads";

		public static readonly StringName field6780_aE = "_matGuide";

		public static readonly StringName field6781_ae = "_matGap";

		public static readonly StringName field6782_aF = "_matBead";

		public static readonly StringName field6783_af = "_matPatch";

		public static readonly StringName field6784_aG = "_ringMat";

		public static readonly StringName field6785_ag = "_ring";

		public static readonly StringName field6786_aH = "_pressRing";

		public static readonly StringName field6787_ah = "_pressLabel";

		public static readonly StringName field6788_aI = "_closed";

		public static readonly StringName field6789_ai = "_loose";

		public static readonly StringName field6790_aJ = "_coverFrom";

		public static readonly StringName field6791_aj = "_coverWasOpen";

		public static readonly StringName field6792_aK = "_stroke";

		public static readonly StringName field6793_ak = "_pressing";

		public static readonly StringName field6794_aL = "_hasPrev";

		public static readonly StringName field6795_al = "_prevTip";

		public static readonly StringName field6796_aM = "_prevS";

		public static readonly StringName field6797_am = "_traceH";

		public static readonly StringName field6798_aN = "_tol";

		public static readonly StringName field6799_an = "_reach";

		public static readonly StringName field6800_aO = "_vLo";

		public static readonly StringName field6801_ao = "_vHi";

		public static readonly StringName field6802_aP = "_vMax";

		public static readonly StringName field6803_ap = "_speed";

		public static readonly StringName field6804_aQ = "_lastS";

		public static readonly StringName field6805_aq = "_strokeTime";

		public static readonly StringName field6806_aR = "_warnCool";

		public static readonly StringName field6807_ar = "_press";

		public static readonly StringName field6808_aS = "_tapeVol";

		public static readonly StringName field6809_as = "_lastGood";

		public static readonly StringName field6810_aT = "_empty";

		public static readonly StringName field6811_at = "_streak";

		public static readonly StringName field6812_aU = "_early";

		public static readonly StringName field6813_au = "_gapEvents";

		public static readonly StringName field6814_aV = "_glass";

		public static readonly StringName field6815_av = "_finger";

		public static readonly StringName field6816_aW = "_band";

		public static readonly StringName field6817_aw = "_zoomAt";

		public static readonly StringName field6818_aX = "_barAt";

		public static readonly StringName field6819_ax = "_zoomAsk";

		public static readonly StringName field6820_aY = "_frameClock";

		public static readonly StringName field6821_ay = "_fingerShown";

		public static readonly StringName field6822_aZ = "_fingerValue";

		public static readonly StringName field6823_az = "_handAlpha";

		public static readonly StringName field6824_BA = "_handShown";

		public static readonly StringName field6825_Ba = "_refits";

		public static readonly StringName field6826_BB = "_barInside";

		public static readonly StringName field6827_Bb = "_barLeft";
	}

	public class Type712_C : Type735_B
	{
	}

	private Type706_n field6567_A;

	private Node3D field6568_A;

	private Type86_g field6569_A;

	private Type238_R field6570_A;

	private float field6571_A;

	private float field6572_a = -1f;

	private float field6573_B = 0.6f;

	private float field6574_b;

	private bool field6575_A;

	private Tween field6576_A;

	private static Texture2D field6577_A;

	private const int field6578_A = 16;

	private const int field6579_a = 5;

	private const float field6580_C = 0.6f;

	private float[] field6581_A;

	private float[] field6582_a;

	private bool[] field6583_A;

	private bool[] field6584_a;

	private Vector3[] field6585_A;

	private Vector3[] field6586_a;

	private StandardMaterial3D[] field6587_A;

	private float field6588_c;

	private float field6589_D;

	private float field6590_d;

	private float field6591_E;

	private float field6592_e;

	private float field6593_F;

	private float field6594_f;

	private float field6595_G = 1f;

	private bool field6596_a;

	private float field6597_g;

	private float field6598_H = -40f;

	private float field6599_h = 0.85f;

	private float field6600_I = -40f;

	private float field6601_i;

	private int field6602_B;

	private int field6603_b;

	private CpuParticles3D field6604_A;

	private MeshInstance3D field6605_A;

	private StandardMaterial3D field6606_A;

	private const float field6607_J = 0.0016f;

	private const float field6608_j = 1f;

	private SealStage field6609_A;

	private Cell[] field6610_A;

	private MeshInstance3D[] field6611_A;

	private ArrayMesh[] field6612_A;

	private ArrayMesh[] field6613_a;

	private ArrayMesh[] field6614_B;

	private Node3D field6615_a;

	private Material field6616_A;

	private Material field6617_a;

	private Material field6618_B;

	private Material field6619_b;

	private StandardMaterial3D field6620_a;

	private Node3D field6621_B;

	private Type210_P field6622_A;

	private Label field6623_A;

	private readonly List<Node3D> field6624_A = new List<Node3D>();

	private Transform3D field6625_A;

	private Transform3D field6626_a;

	private Transform3D field6627_B;

	private bool field6628_B;

	private bool field6629_b;

	private bool field6630_C;

	private bool field6631_c;

	private Vector3 field6632_A;

	private float field6633_K;

	private float field6634_k;

	private float field6635_L;

	private float field6636_l;

	private float field6637_M;

	private float field6638_m;

	private float field6639_N;

	private float field6640_n;

	private float field6641_O;

	private float field6642_o;

	private float field6643_P;

	private float field6644_p;

	private float field6645_Q = -40f;

	private float field6646_q;

	private int field6647_C;

	private int field6648_c;

	private int field6649_D;

	private int field6650_d;

	private bool field6651_D;

	private Type243_r field6652_A;

	private MeshInstance3D field6653_a;

	private Vector3 field6654_a;

	private Vector2 field6655_A;

	private float field6656_R = 1f;

	private float field6657_r;

	private float field6658_S;

	private float field6659_s;

	private float field6660_T = 1f;

	private float field6661_t = 1f;

	private int field6662_E;

	private bool field6663_d;

	private bool field6664_E;

	private const float field6665_U = 0.4f;

	private const float field6666_u = 1f;

	public Type706_n Path => field6567_A;

	public float Progress01
	{
		get
		{
			if (!field6575_A)
			{
				if (field6610_A != null)
				{
					return 1f - (float)field6647_C / (float)field6610_A.Length;
				}
				return 0f;
			}
			return (float)field6603_b / 16f;
		}
	}

	public float FinalScore => field6573_B;

	public Control Meter
	{
		get
		{
			if (!GodotObject.IsInstanceValid(field6570_A))
			{
				if (!GodotObject.IsInstanceValid(field6652_A) || !field6652_A.Visible)
				{
					return null;
				}
				return field6652_A;
			}
			return field6570_A;
		}
	}

	public bool AtFinger => field6651_D;

	public bool HeatLocked => field6596_a;

	public int Overheats => field6602_B;

	public int SegmentCount => 16;

	public float PasFrom => field6588_c;

	public float PasTo => field6589_D;

	public string SealPhase => field6609_A.ToString();

	public int Gaps => Method5448_A(Cell.Gap);

	public int Blobs => Method5448_A(Cell.Thick);

	public float SpeedFrom => field6637_M;

	public float SpeedTo => field6638_m;

	public float Tolerance => field6635_L;

	public Vector3 PressPoint
	{
		get
		{
			if (field6568_A == null)
			{
				return field6567_A.Centre + Vector3.Up * 0.002f;
			}
			return base.Ctx.Method643_A(field6568_A);
		}
	}

	public bool Laying
	{
		get
		{
			if (field6609_A == SealStage.Trace)
			{
				return field6629_b;
			}
			return false;
		}
	}

	public bool Pressing => field6630_C;

	public Vector3? NextGluePoint
	{
		get
		{
			if (field6609_A != SealStage.Trace || field6610_A == null || field6567_A == null)
			{
				return null;
			}
			int num = field6610_A.Length;
			int num2 = Method5457_c(field6641_O);
			for (int i = 0; i <= num / 2; i++)
			{
				int num3 = (num2 + i) % num;
				int num4 = (num2 - i + num) % num;
				int num5 = ((field6610_A[num3] == Cell.Empty) ? num3 : ((field6610_A[num4] == Cell.Empty) ? num4 : (-1)));
				if (num5 >= 0)
				{
					return field6567_A.Method5398_a(((float)num5 + 0.5f) * field6567_A.Length / (float)num) + Vector3.Up * 0.0016f;
				}
			}
			return null;
		}
	}

	public int Breaks
	{
		get
		{
			if (field6610_A == null)
			{
				return 0;
			}
			int num = 0;
			int num2 = field6610_A.Length;
			for (int i = 0; i < num2; i++)
			{
				if (field6610_A[i] == Cell.Gap && field6610_A[(i + num2 - 1) % num2] != Cell.Gap)
				{
					num++;
				}
			}
			if (num != 0 || num2 <= 0 || field6610_A[0] != Cell.Gap)
			{
				return num;
			}
			return 1;
		}
	}

	private Vector3 PressWait => base.Ctx.Method627_A(base.Ctx.Layout.Method1122_A("device") + new Vector3(-0.108f, 0f, 0.156f));

	private Vector3 PressPalm => PressPoint + new Vector3(-0.034f, 0.001f, 0.072f);

	public override void Virtual_A()
	{
		field6575_A = base.Step.Kind == StepKind.Heat;
		field6567_A = Type706_n.Method5396_A(base.Ctx);
		field6571_A = field6567_A.Y - base.Ctx.DeskY;
		field6568_A = base.Ctx.Method641_b("BackCover");
		field6569_A = base.Ctx.Hands.Right;
		if (field6575_A)
		{
			Method5428_C();
		}
		else
		{
			Method5449_d();
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field6574_b += num;
		if (field6575_A)
		{
			Method5431_B(num);
		}
		else
		{
			Method5458_D(num);
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (!field6575_A && field6609_A == SealStage.Press && !field6630_C && P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed)
		{
			Method5467_h();
		}
	}

	public override void Virtual_a()
	{
		field6576_A?.Kill();
		field6576_A = null;
		if (field6575_A)
		{
			return;
		}
		if (field6651_D && field6661_t < 1f)
		{
			Type251_s.Method1832_A(field6569_A, field6661_t = (field6660_T = 1f));
		}
		if (base.Finished)
		{
			base.Ctx.Fault.Method1881_D(base.Step);
			return;
		}
		foreach (Node3D item in field6624_A)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				item.Visible = false;
			}
		}
		if (field6568_A != null)
		{
			base.Ctx.Fault.Method1897_C(field6628_B);
		}
	}

	private Vector3 Method5414_A(float P_0)
	{
		return base.Ctx.Method637_A(base.Ctx.Method638_B(field6569_A.Tip), P_0);
	}

	private Type238_R Method5415_a(string P_0)
	{
		base.Ctx.Hud.SideGapMm = 4f;
		return base.Ctx.Hud.Method896_A(HudSlot.Side, new Type238_R
		{
			Caption = P_0
		});
	}

	private static StandardMaterial3D Method5416_A(Color P_0, int P_1 = 1)
	{
		return new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = P_0,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			NoDepthTest = true,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled,
			RenderPriority = P_1
		};
	}

	private MeshInstance3D Method5417_A(Node3D P_0, float P_1, float P_2, float P_3, float P_4, Material P_5)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = field6567_A.Method5402_A(P_0, P_1, P_2, P_3, P_4),
			MaterialOverride = P_5,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		P_0.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		return meshInstance3D;
	}

	private static Texture2D Method5418_b()
	{
		if (field6577_A != null)
		{
			return field6577_A;
		}
		Gradient gradient = new Gradient();
		gradient.SetColor(0, new Color(1f, 1f, 1f));
		gradient.SetColor(1, new Color(1f, 1f, 1f, 0f));
		gradient.AddPoint(0.4f, new Color(1f, 1f, 1f, 0.55f));
		field6577_A = new GradientTexture2D
		{
			Gradient = gradient,
			Width = 64,
			Height = 64,
			Fill = GradientTexture2D.FillEnum.Radial,
			FillFrom = new Vector2(0.5f, 0.5f),
			FillTo = new Vector2(1f, 0.5f)
		};
		return field6577_A;
	}

	public static (float Lo, float Hi) Method5420_a(float P_0)
	{
		return (Lo: Mathf.Max(0.24f, 0.56f - 0.14f * (1f + (P_0 - 1f) * 1.3f)), Hi: Mathf.Min(0.84f, 0.56f + 0.14f * (1f + (P_0 - 1f) * 0.5f)));
	}

	public bool Method5423_A(int P_0)
	{
		if (field6583_A != null && P_0 >= 0 && P_0 < 16)
		{
			return field6583_A[P_0];
		}
		return false;
	}

	public float Method5424_a(int P_0)
	{
		if (field6581_A == null || P_0 < 0 || P_0 >= 16)
		{
			return 0f;
		}
		return field6581_A[P_0];
	}

	public Vector3 Method5425_B(int P_0)
	{
		if (field6586_a == null || P_0 < 0 || P_0 >= 16)
		{
			return Vector3.Zero;
		}
		return field6586_a[P_0];
	}

	private void Method5428_C()
	{
		(float, float) tuple = Method5420_a(base.Prop1006_L);
		field6588_c = tuple.Item1;
		field6589_D = tuple.Item2;
		field6590_d = Method5663_b(0.5f);
		field6594_f = Method5667_C(0.5f);
		int toolLock = base.ToolLock;
		field6595_G = MiniGame.Method5669_A(Mathf.Min(toolLock, 1));
		field6596_a = toolLock >= 2;
		field6591_E = 0.035f;
		field6592_e = 0.024f;
		field6593_F = 0.007f;
		field6581_A = new float[16];
		field6582_a = new float[16];
		field6583_A = new bool[16];
		field6584_a = new bool[16];
		field6587_A = new StandardMaterial3D[16];
		field6585_A = new Vector3[80];
		field6586_a = new Vector3[16];
		Node3D node3D = new Node3D
		{
			Name = "HeatLine"
		};
		AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Fx.Method695_A(node3D);
		float num = field6567_A.Length / 16f;
		for (int i = 0; i < 16; i++)
		{
			field6587_A[i] = Method5416_A(new Color(0.8f, 0.85f, 0.95f, 0.3f));
			Method5417_A(node3D, (float)i * num + 0.0011f, (float)(i + 1) * num - 0.0011f, 0.0042f, 0.0007f, field6587_A[i]);
			for (int j = 0; j < 5; j++)
			{
				field6585_A[i * 5 + j] = field6567_A.Method5398_a(((float)i + ((float)j + 0.5f) / 5f) * num);
			}
			field6586_a[i] = field6567_A.Method5398_a(((float)i + 0.5f) * num);
		}
		field6606_A = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoTexture = Method5418_b(),
			AlbedoColor = new Color(1.6f, 0.62f, 0.18f, 0f),
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			BlendMode = BaseMaterial3D.BlendModeEnum.Add,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled,
			NoDepthTest = true
		};
		field6605_A = new MeshInstance3D
		{
			Name = "HotSpot",
			Mesh = new QuadMesh
			{
				Size = Vector2.One * (field6592_e * 2.5f),
				Orientation = PlaneMesh.OrientationEnum.Y
			},
			MaterialOverride = field6606_A,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		AddChild(field6605_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Fx.Method695_A(field6605_A);
		field6604_A = base.Ctx.Fx.Method709_A(field6567_A.Centre);
		if (field6604_A != null)
		{
			field6604_A.Emitting = false;
		}
		field6570_A = Method5415_a(Type870_c.Method6855_b("SUHU"));
		field6570_A.Method1775_A(0f, field6588_c, new Color("#7E97B8"), Type870_c.Method6855_b("KURANG"), Type870_c.Method6855_b("(lem masih keras)"));
		field6570_A.Method1775_A(field6588_c, field6589_D, Type1419_p.field13945_F, Type870_c.Method6855_b("PAS"), Type870_c.Method6855_b("(lem melunak)"));
		field6570_A.Method1775_A(field6589_D, 1f, Type1419_p.field13947_G, Type870_c.Method6855_b("PANAS!"), Type870_c.Method6855_b("(casing gosong)"));
		base.Ctx.Hud.Method919_C(field6596_a ? Type870_c.Method6859_A("Tahan {0} dan sapukan heat gun ke seluruh tepi. Suhunya terkunci di zona {1}: casing tidak bisa gosong.", BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("Tahan {0}, gerakkan heat gun terus — jangan diam di satu titik! Jaga suhu di zona {1}.", BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)));
		Method5670_C();
		Method5429_c();
		base.Ctx.Method664_A("heatgun_loop", -40f);
		base.Ctx.Method664_A("solder_sizzle_loop", -40f);
		field6569_A.Method800_a(field6571_A + 0.02f);
		field6569_A.field900_b = 0.05f;
		base.Ctx.Method658_A(field6567_A.Centre, 0.08f);
		base.Ctx.Hands.Left.Method799_A(base.Ctx.Method627_A(base.Ctx.Layout.Method1122_A("device") + new Vector3(-0.132f, 0f, 0.176f)));
	}

	private void Method5429_c()
	{
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Lem Melunak: {0}", Type1077_y.Method10146_B((float)field6603_b / 16f)));
	}

	private float Method5430_A(int P_0, Vector3 P_1)
	{
		float num = float.MaxValue;
		for (int i = 0; i < 5; i++)
		{
			Vector3 vector = field6585_A[P_0 * 5 + i];
			float num2 = vector.X - P_1.X;
			float num3 = vector.Z - P_1.Z;
			float num4 = num2 * num2 + num3 * num3;
			if (num4 < num)
			{
				num = num4;
			}
		}
		float num5 = Mathf.Clamp((field6592_e - Mathf.Sqrt(num)) / (field6592_e - field6593_F), 0f, 1f);
		return num5 * num5 * (3f - 2f * num5);
	}

	private void Method5431_B(float P_0)
	{
		if (field6572_a >= 0f)
		{
			field6572_a -= P_0;
			Method5432_A(false, 0f, 0f, P_0);
			for (int i = 0; i < 16; i++)
			{
				Method5433_A(i, 0f);
			}
			if (field6572_a < 0f)
			{
				Method5656_A(field6573_B);
			}
			return;
		}
		bool flag = base.Ctx.MouseDown && base.Ctx.ToolOk;
		Vector3 vector = Method5414_A(field6571_A);
		field6567_A.Method5401_A(vector, out var num);
		field6569_A.field898_a = field6567_A.Method5403_A(vector, 86f, 72f, 92f, 104f);
		field6597_g = Mathf.Max(0f, field6597_g - P_0);
		float num2 = -1f;
		float num3 = -1f;
		float num4 = 0f;
		for (int j = 0; j < 16; j++)
		{
			float num5 = (flag ? Method5430_A(j, vector) : 0f);
			float num6 = field6581_A[j];
			if (num5 > 0.001f)
			{
				num6 += ((num6 < field6588_c) ? field6594_f : (field6590_d * field6595_G * ((num6 > field6589_D) ? 0.6f : 1f))) * num5 * P_0;
			}
			num6 = Mathf.Max(0f, num6 - ((num6 > field6589_D) ? 0.22f : field6591_E) * (1f - num5) * P_0);
			if (field6583_A[j] || field6596_a)
			{
				num6 = Mathf.Min(num6, field6589_D - 0.03f);
			}
			field6581_A[j] = num6;
			if (!field6583_A[j])
			{
				if (num6 >= 1f)
				{
					if (field6597_g <= 0f)
					{
						Method5435_C(j);
					}
					else
					{
						field6581_A[j] = 0.97f;
					}
				}
				else if (num6 >= field6588_c && num6 <= field6589_D)
				{
					field6582_a[j] += P_0;
					if (field6582_a[j] >= 0.6f)
					{
						Method5434_b(j);
					}
				}
				if (!field6583_A[j])
				{
					num4 = Mathf.Max(num4, (field6581_A[j] - field6589_D) / (1f - field6589_D));
				}
			}
			if (num5 > 0.3f)
			{
				if (field6583_A[j])
				{
					num3 = Mathf.Max(num3, field6581_A[j]);
				}
				else
				{
					num2 = Mathf.Max(num2, field6581_A[j]);
				}
			}
			Method5433_A(j, num5);
		}
		float to = ((num2 >= 0f) ? num2 : ((num3 >= 0f) ? num3 : 0f));
		field6570_A.Value = Mathf.Lerp(field6570_A.Value, to, Type1078_Z.Method10151_A((num2 >= 0f || num3 >= 0f) ? 16f : 5f, P_0));
		Method5432_A(flag, Mathf.Clamp(1f - num / 0.05f, 0f, 1f), Mathf.Clamp(num4, 0f, 1f), P_0);
		if (field6604_A != null)
		{
			field6604_A.GlobalPosition = vector + Vector3.Up * 0.004f;
		}
		field6605_A.GlobalPosition = vector + Vector3.Up * 0.0012f;
		field6569_A.field901_C = (flag ? 1.6f : 1f);
		if (field6603_b >= 16)
		{
			Method5436_D();
		}
	}

	private void Method5432_A(bool P_0, float P_1, float P_2, float P_3)
	{
		field6598_H = Mathf.Lerp(field6598_H, P_0 ? (-9f + 3f * P_1) : (-44f), Type1078_Z.Method10151_A(P_0 ? 18f : 9f, P_3));
		field6599_h = Mathf.Lerp(field6599_h, P_0 ? (0.9f + 0.22f * P_1) : 0.8f, Type1078_Z.Method10151_A(7f, P_3));
		base.Ctx.Method665_a("heatgun_loop", field6598_H, field6599_h);
		field6600_I = Mathf.Lerp(field6600_I, (P_2 > 0.02f) ? (-24f + 16f * P_2) : (-46f), Type1078_Z.Method10151_A(12f, P_3));
		base.Ctx.Method665_a("solder_sizzle_loop", field6600_I, 1.1f + 0.3f * P_2);
		field6601_i = Mathf.Lerp(field6601_i, P_0 ? 1f : 0f, Type1078_Z.Method10151_A(P_0 ? 14f : 6f, P_3));
		if (field6606_A != null)
		{
			field6606_A.AlbedoColor = new Color(1.6f + P_2, 0.62f - 0.3f * P_2, 0.18f, 0.5f * field6601_i * (0.85f + 0.15f * Mathf.Sin(field6574_b * 31f)));
		}
		if (field6604_A != null)
		{
			field6604_A.Emitting = P_0;
		}
	}

	private void Method5433_A(int P_0, float P_1)
	{
		Color albedoColor;
		if (field6584_a[P_0])
		{
			float num = 0.5f + 0.5f * Mathf.Sin(field6574_b * 5.3f + (float)P_0 * 1.9f);
			albedoColor = new Color(0.46f + 0.2f * num, 0.085f + 0.03f * num, 0.045f, 0.95f);
		}
		else if (field6583_A[P_0])
		{
			float num2 = 0.5f + 0.5f * Mathf.Sin(field6574_b * 2.4f + (float)P_0 * 0.7f);
			albedoColor = new Color(1.75f + 0.25f * num2, 0.86f + 0.1f * num2, 0.26f, 0.92f);
		}
		else
		{
			float num3 = field6581_A[P_0];
			Color color = new Color(0.8f, 0.85f, 0.95f, 0.3f + 0.12f * Mathf.Sin(field6574_b * 3.1f));
			Color to = new Color(1.25f, 0.95f, 0.35f, 0.85f);
			Color to2 = new Color(2.3f, 1.2f, 0.3f);
			Color to3 = new Color(3f, 0.3f, 0.16f);
			if (num3 < field6588_c)
			{
				albedoColor = color.Lerp(to, Mathf.Pow(num3 / field6588_c, 0.8f));
			}
			else if (num3 <= field6589_D)
			{
				albedoColor = to.Lerp(to2, (num3 - field6588_c) / (field6589_D - field6588_c));
			}
			else
			{
				albedoColor = to2.Lerp(to3, Mathf.Clamp((num3 - field6589_D) / (1f - field6589_D) * 1.6f, 0f, 1f));
				albedoColor.A = 0.65f + 0.35f * Mathf.Sin(field6574_b * 26f);
			}
		}
		field6587_A[P_0].AlbedoColor = albedoColor;
	}

	private void Method5434_b(int P_0)
	{
		field6583_A[P_0] = true;
		field6603_b++;
		base.Ctx.Method660_A(field6586_a[P_0] + Vector3.Up * 0.002f, new Color("#FFB648"), 0.017f);
		base.Ctx.Method663_A("qte_hit", -13f, 0.9f + 0.035f * (float)field6603_b);
		Method5429_c();
	}

	private void Method5435_C(int P_0)
	{
		field6602_B++;
		field6584_a[P_0] = true;
		field6583_A[P_0] = true;
		field6603_b++;
		field6581_A[P_0] = 0.5f;
		field6597_g = 1.3f;
		for (int i = -1; i <= 1; i += 2)
		{
			int num = (P_0 + i + 16) % 16;
			if (!field6583_A[num])
			{
				field6581_A[num] = Mathf.Min(field6581_A[num], field6589_D + 0.04f);
			}
		}
		Vector3 vector = field6586_a[P_0];
		Vector3 vector2 = (field6567_A.Centre - vector).Normalized();
		base.Ctx.Method656_A(Hit.Miss, vector, Type870_c.Method6855_b("TERLALU PANAS!"));
		base.Ctx.Method663_A("solder_burn", -4f);
		base.Ctx.Method661_A(vector + Vector3.Up * 0.003f, 12);
		base.Ctx.Method657_a(0.45f);
		for (int j = 0; j < 3; j++)
		{
			base.Ctx.Method651_A(vector + vector2 * (0.004f + 0.0012f * (float)j) + field6567_A.Method5399_B(field6567_A.Method5401_A(vector, out var _)) * ((float)(j - 1) * 0.0065f) + Vector3.Up * 0.0002f, 0.0042f - 0.0007f * (float)j, new Color(0.13f, 0.09f, 0.07f, 0.55f));
		}
		if (GodotObject.IsInstanceValid(field6570_A))
		{
			Type1419_p.Method14090_a(field6570_A, 8f);
		}
		Method5429_c();
	}

	private void Method5436_D()
	{
		field6573_B = Mathf.Clamp(1f - 0.12f * (float)field6602_B - Method5672_a(30f, 0.25f), 0.1f, 1f);
		field6572_a = 0.9f;
		Hit hit = ((!(field6573_B >= 0.92f)) ? ((field6573_B >= 0.78f) ? Hit.Good : Hit.Ok) : Hit.Perfect);
		base.Ctx.Method656_A(hit, null, Type870_c.Method6855_b("LEM MELUNAK!"));
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Lem Melunak: {0}", "100%"));
		base.Ctx.Hud.Method919_C(null);
		for (int i = 0; i < 16; i += 2)
		{
			base.Ctx.Method660_A(field6586_a[i] + Vector3.Up * 0.002f, new Color("#FFC870"), 0.02f);
		}
		field6569_A.Method803_a(0.02f);
		if (GodotObject.IsInstanceValid(field6570_A))
		{
			base.Ctx.Hud.Method897_A(field6570_A);
			field6570_A = null;
		}
	}

	private int Method5448_A(Cell P_0)
	{
		int num = 0;
		if (field6610_A != null)
		{
			Cell[] array = field6610_A;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == P_0)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void Method5449_d()
	{
		field6609_A = SealStage.Prep;
		float l = base.Prop1006_L;
		field6635_L = Method5662_B(0.0075f);
		field6636_l = field6635_L * 2.4f;
		float num = l / (1f + 0.05f * (float)(base.Difficulty - 1));
		field6637_M = 0.045f * Mathf.Max(0.25f, 1f - 0.48f * num);
		field6638_m = 0.045f * (1f + 0.5f * num);
		field6639_N = field6638_m * 1.45f;
		field6634_k = field6571_A + 0.0016f;
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Telusuri tepi casing dengan lem"), Type870_c.Method6855_b("Tekan casing sampai rekat"));
		base.Ctx.Hud.Method919_C(Type870_c.Method6855_b("Casing dipasang dulu, tunggu sebentar..."));
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Garis Lem: {0}", "0%"));
		field6569_A.Method800_a(field6634_k + 0.004f);
		field6569_A.field900_b = 0.05f;
		base.Ctx.Hands.Left.Method801_a();
		field6651_D = Type976_p.IsMobile;
		if (field6651_D)
		{
			field6654_a = field6567_A.Centre;
			Method5453_F();
		}
		float num2 = 0.1f;
		Node3D node3D = base.Ctx.Method641_b("Shield");
		if (node3D != null && !node3D.Visible)
		{
			field6624_A.Add(node3D);
			base.Ctx.Method675_b(node3D, 0.32f);
			num2 = 0.4f;
		}
		foreach (Node3D item in base.Ctx.Method642_C("Screw"))
		{
			if (item != null && !item.Visible)
			{
				field6624_A.Add(item);
				base.Ctx.Method675_b(item, 0.3f + base.Ctx.Rng.Method10157_A(0f, 0.22f));
				num2 = 0.62f;
			}
		}
		if (field6624_A.Count > 0)
		{
			base.Ctx.Method663_A("screw_done", -8f);
		}
		field6628_B = base.Ctx.Fault.CoverOpen;
		if (field6568_A == null)
		{
			field6572_a = num2;
			return;
		}
		field6625_A = base.Ctx.Fault.Method1896_C();
		field6626_a = new Transform3D(field6625_A.Basis * new Basis(Vector3.Up, Mathf.DegToRad(1.1f)), field6625_A.Origin + new Vector3(0.0004f, 0.0016f, 0.0005f));
		if (!field6628_B)
		{
			field6568_A.Transform = field6626_a;
			field6572_a = num2;
			return;
		}
		field6627_B = field6568_A.Transform;
		field6576_A = CreateTween();
		field6576_A.TweenInterval(num2);
		field6576_A.TweenCallback(Callable.From(delegate
		{
			base.Ctx.Method663_A("device_pickup", -8f);
		}));
		field6576_A.TweenMethod(Callable.From<float>(Method5450_b), 0f, 1f, 0.800000011920929);
		field6576_A.TweenCallback(Callable.From(Method5451_E));
	}

	private void Method5450_b(float P_0)
	{
		if (GodotObject.IsInstanceValid(field6568_A))
		{
			float weight = Type1078_Z.Method10155_B(P_0);
			Transform3D transform = field6627_B.InterpolateWith(field6626_a, weight);
			transform.Origin += Vector3.Up * (0.34f * P_0 * (1f - P_0));
			field6568_A.Transform = transform;
		}
	}

	private void Method5451_E()
	{
		if (GodotObject.IsInstanceValid(field6568_A))
		{
			base.Ctx.Fault.Method1897_C(false);
			field6568_A.Transform = field6626_a;
			base.Ctx.Method663_A("device_place", -9f, 1.35f);
			base.Ctx.Method662_A(field6567_A.Centre + Vector3.Up * 0.004f, 8, new Color(1f, 0.95f, 0.8f, 0.6f));
			field6572_a = 0.25f;
		}
	}

	private Rect2 Method5452_e()
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		for (int i = 0; i < field6567_A.Prop929_P.Length; i += 4)
		{
			Vector2 vector = base.Ctx.Method638_B(field6567_A.Prop929_P[i]);
			num = Mathf.Min(num, vector.X);
			num2 = Mathf.Min(num2, vector.Y);
			num3 = Mathf.Max(num3, vector.X);
			num4 = Mathf.Max(num4, vector.Y);
		}
		return new Rect2(num, num2, num3 - num, num4 - num2);
	}

	private bool Method5453_F()
	{
		float canvasPerMm = Type976_p.CanvasPerMm;
		BenchHud hud = base.Ctx.Hud;
		Rect2 rect = Method5452_e();
		float num = hud.TopSlotBottom + 5f * canvasPerMm;
		float num2 = hud.BottomLinesTop - 4f * canvasPerMm;
		float num3;
		float num4;
		(num3, num4) = hud.Method902_A(num, num2);
		if (rect.Size.X < 8f || rect.Size.Y < 8f || num2 - num < 40f || num4 - num3 < 40f)
		{
			return false;
		}
		float num5 = 4.5f * canvasPerMm;
		float num6 = Type243_r.BarSize.X + 2f * canvasPerMm;
		num4 -= num6;
		float a = Mathf.Min((num2 - num) / rect.Size.Y, Mathf.Max(0.5f, (num4 - num3 - 2f * num5) / rect.Size.X));
		a = Mathf.Min(a, 52f * canvasPerMm / rect.Size.Y);
		float num7 = Mathf.Clamp(field6656_R * a, 1f, 2.2f);
		Vector2 vector = rect.GetCenter() - new Vector2((num3 + num4) * 0.5f, (num + num2) * 0.5f);
		if (Mathf.Abs(num7 - field6656_R) < 0.025f * field6656_R && (num7 < 1.02f || vector.Length() < 0.8f * canvasPerMm))
		{
			return false;
		}
		field6654_a += new Vector3(vector.X * 2f * field6567_A.HalfSize.X / rect.Size.X, 0f, vector.Y * 2f * field6567_A.HalfSize.Y / rect.Size.Y);
		field6656_R = num7;
		base.Ctx.Scene.Method1412_A(field6654_a, num7);
		return true;
	}

	private bool Method5454_C(float P_0)
	{
		field6657_r += P_0;
		if (field6657_r > 3f)
		{
			return true;
		}
		if (!base.Ctx.Scene.CameraSettled)
		{
			return false;
		}
		if (field6662_E < 3 && Method5453_F())
		{
			field6662_E++;
			return false;
		}
		return true;
	}

	private void Method5455_f()
	{
		field6609_A = SealStage.Trace;
		if (field6651_D)
		{
			float num = base.Ctx.Method640_C(field6567_A.Method5398_a(0f)) / Type976_p.CanvasPerMm;
			if (num > 1f)
			{
				float num2 = Mathf.Max(32f, field6567_A.Length * num / 2.6f);
				field6638_m = Mathf.Max(field6638_m, num2 / num);
				field6635_L = Mathf.Max(field6635_L, 3.5f / num);
				field6636_l = field6635_L * 2.4f;
			}
			field6639_N = field6638_m * 1.45f;
		}
		int num3 = Mathf.Clamp(Mathf.RoundToInt(field6567_A.Length / 0.0048f), 48, 128);
		if (num3 % 2 == 1)
		{
			num3++;
		}
		field6610_A = new Cell[num3];
		field6611_A = new MeshInstance3D[num3];
		field6612_A = new ArrayMesh[num3];
		field6613_a = new ArrayMesh[num3];
		field6614_B = new ArrayMesh[num3];
		field6647_C = num3;
		field6615_a = new Node3D
		{
			Name = "GlueLine"
		};
		AddChild(field6615_a, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Fx.Method695_A(field6615_a);
		field6616_A = Method5416_A(new Color(1f, 0.97f, 0.86f, 0.7f));
		field6617_a = Method5416_A(new Color(1.7f, 0.2f, 0.14f, 0.85f), 2);
		field6618_B = new StandardMaterial3D
		{
			AlbedoColor = new Color("#F4C44E"),
			Roughness = 0.2f,
			Metallic = 0.05f,
			EmissionEnabled = true,
			Emission = new Color("#F0A92A"),
			EmissionEnergyMultiplier = 0.75f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
		field6619_b = new StandardMaterial3D
		{
			AlbedoColor = new Color("#C99A3C"),
			Roughness = 0.45f,
			EmissionEnabled = true,
			Emission = new Color("#A8741E"),
			EmissionEnergyMultiplier = 0.4f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
		float num4 = field6567_A.Length / (float)num3;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i * num4 - 0.0002f;
			float num6 = (float)(i + 1) * num4 + 0.0002f;
			float num7 = 0.0025f;
			field6612_A[i] = field6567_A.Method5402_A(field6615_a, num5, num6, 0.0022f, num7);
			field6613_a[i] = field6567_A.Method5402_A(field6615_a, num5, num6, 0.0036f, num7);
			field6614_B[i] = field6567_A.Method5402_A(field6615_a, num5, num6, 0.0058f, num7);
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = field6612_A[i],
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
			};
			field6615_a.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			field6611_A[i] = meshInstance3D;
			Method5456_c(i);
		}
		field6621_B = base.Ctx.Method650_A(field6567_A.Method5398_a(0f) + Vector3.Up * 0.0028f, field6635_L, Type1419_p.field13943_E);
		field6620_a = (field6621_B as MeshInstance3D)?.MaterialOverride as StandardMaterial3D;
		if (field6621_B != null)
		{
			field6621_B.Visible = false;
		}
		if (field6651_D)
		{
			field6653_a = new MeshInstance3D
			{
				Name = "Tolerance",
				Mesh = field6567_A.Method5402_A(field6615_a, 0f, field6567_A.Length, field6635_L * 2f, 0.0021f, 0.0025f, 0.0065f),
				MaterialOverride = Method5416_A(new Color(1f, 0.97f, 0.86f, 0.15f), 0),
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
			};
			field6615_a.AddChild(field6653_a, forceReadableName: false, InternalMode.Disabled);
			field6652_A = new Type243_r
			{
				Name = "GlueGauge",
				Visible = false,
				field2014_A = 9.5f * Type976_p.CanvasPerMm
			};
			field6652_A.Method1797_A(0f, field6637_M / field6639_N, Type1419_p.field13943_E, Type870_c.Method6855_b("LAMBAT"));
			field6652_A.Method1797_A(field6637_M / field6639_N, field6638_m / field6639_N, Type1419_p.field13945_F, Type870_c.Method6855_b("PAS"));
			field6652_A.Method1797_A(field6638_m / field6639_N, 1f, Type1419_p.field13947_G, Type870_c.Method6855_b("CEPAT"));
			base.Ctx.Hud.World.AddChild(field6652_A, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			field6570_A = Method5415_a(Type870_c.Method6855_b("KECEPATAN"));
			field6570_A.Method1775_A(0f, field6637_M / field6639_N, Type1419_p.field13943_E, Type870_c.Method6855_b("LAMBAT"), Type870_c.Method6855_b("(lem menumpuk)"));
			field6570_A.Method1775_A(field6637_M / field6639_N, field6638_m / field6639_N, Type1419_p.field13945_F, Type870_c.Method6855_b("PAS"), Type870_c.Method6855_b("(garis rapi)"));
			field6570_A.Method1775_A(field6638_m / field6639_N, 1f, Type1419_p.field13947_G, Type870_c.Method6855_b("CEPAT"), Type870_c.Method6855_b("(garis putus)"));
		}
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tahan {0}, ikuti garis putus-putus. Tarik garis lem dengan kecepatan stabil: jaga jarum di {1}!", BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)));
		base.Ctx.Method664_A("tape_stretch_loop", -40f);
		if (!field6651_D)
		{
			base.Ctx.Method658_A(field6567_A.Centre, 0.08f);
		}
	}

	private void Method5456_c(int P_0)
	{
		MeshInstance3D meshInstance3D = field6611_A[P_0];
		switch (field6610_A[P_0])
		{
		case Cell.Empty:
			meshInstance3D.Mesh = field6612_A[P_0];
			meshInstance3D.MaterialOverride = field6616_A;
			meshInstance3D.Visible = P_0 % 2 == 0;
			break;
		case Cell.Gap:
			meshInstance3D.Mesh = field6612_A[P_0];
			meshInstance3D.MaterialOverride = field6617_a;
			meshInstance3D.Visible = true;
			break;
		case Cell.Thick:
			meshInstance3D.Mesh = field6614_B[P_0];
			meshInstance3D.MaterialOverride = field6618_B;
			meshInstance3D.Visible = true;
			break;
		case Cell.Patched:
			meshInstance3D.Mesh = field6613_a[P_0];
			meshInstance3D.MaterialOverride = field6619_b;
			meshInstance3D.Visible = true;
			break;
		default:
			meshInstance3D.Mesh = field6613_a[P_0];
			meshInstance3D.MaterialOverride = field6618_B;
			meshInstance3D.Visible = true;
			break;
		}
	}

	private int Method5457_c(float P_0)
	{
		return Mathf.Clamp(Mathf.FloorToInt(field6567_A.Method5397_A(P_0) / field6567_A.Length * (float)field6610_A.Length), 0, field6610_A.Length - 1);
	}

	private void Method5458_D(float P_0)
	{
		if (field6572_a >= 0f)
		{
			field6572_a -= P_0;
			if (field6572_a >= 0f)
			{
				return;
			}
			if (field6609_A == SealStage.Prep)
			{
				if (field6651_D && !Method5454_C(P_0))
				{
					field6572_a = 0f;
				}
				else
				{
					Method5455_f();
				}
			}
			else if (field6609_A == SealStage.Done)
			{
				Method5656_A(field6573_B);
			}
		}
		else if (field6609_A == SealStage.Trace)
		{
			Method5459_d(P_0);
		}
		else if (field6609_A == SealStage.Press)
		{
			Method5469_E(P_0);
		}
	}

	private void Method5459_d(float P_0)
	{
		Vector3 vector = Method5414_A(field6634_k);
		float num2;
		float num = field6567_A.Method5401_A(vector, out num2);
		float num3 = new Vector2(vector.X - field6632_A.X, vector.Z - field6632_A.Z).Length();
		float num4 = ((field6631_c && num3 > 1E-06f) ? Mathf.Clamp(Mathf.Abs(field6567_A.Method5400_A(field6633_K, num)) / num3, 0f, 1f) : 1f);
		field6632_A = vector;
		field6633_K = num;
		field6631_c = true;
		if (P_0 < 0.099f)
		{
			field6640_n = Mathf.Lerp(field6640_n, field6569_A.Speed * num4 * ((P_0 > 0.05f) ? (0.05f / P_0) : 1f), Type1078_Z.Method10151_A(11f, P_0));
		}
		field6643_P = Mathf.Max(0f, field6643_P - P_0);
		field6569_A.field898_a = field6567_A.Method5403_A(vector, 78f, 36f, -6f, 56f);
		bool flag = num2 <= field6635_L;
		bool flag2 = base.Ctx.MouseDown && base.Ctx.ToolOk && num2 <= field6636_l && (field6629_b || flag);
		if (flag2)
		{
			if (!field6629_b)
			{
				field6629_b = true;
				field6641_O = num;
				field6642_o = 0f;
				field6640_n = 0f;
			}
			field6642_o += P_0;
			float num5 = field6567_A.Method5400_A(field6641_O, num);
			float num6 = field6567_A.Length / (float)field6610_A.Length;
			int num7 = Mathf.Min(field6610_A.Length, Mathf.FloorToInt(Mathf.Abs(num5) / num6 + 0.999f));
			bool flag3 = Mathf.Abs(num5) > num6 * 3.2f;
			int num8 = Method5457_c(field6641_O);
			int num9 = ((num5 >= 0f) ? 1 : (-1));
			int num10 = Method5457_c(num);
			for (int i = 0; i <= num7; i++)
			{
				Method5461_A(num8, flag, flag3);
				if (num8 == num10)
				{
					break;
				}
				num8 = (num8 + num9 + field6610_A.Length) % field6610_A.Length;
			}
			field6641_O = num;
		}
		else
		{
			field6629_b = false;
		}
		if (field6621_B != null)
		{
			field6621_B.Visible = num2 <= field6636_l * 1.5f;
			field6621_B.GlobalPosition = field6567_A.Method5398_a(num) + Vector3.Up * 0.0028f;
			if (field6620_a != null)
			{
				field6620_a.AlbedoColor = new Color((!flag) ? Type1419_p.field13947_G : (flag2 ? Type1419_p.field13945_F : Type1419_p.field13943_E), 0.92f);
			}
		}
		float num11 = ((flag2 || base.Ctx.MouseDown) ? (field6640_n / field6639_N) : 0f);
		if (GodotObject.IsInstanceValid(field6570_A))
		{
			field6570_A.Value = Mathf.Lerp(field6570_A.Value, num11, Type1078_Z.Method10151_A(12f, P_0));
		}
		if (field6651_D)
		{
			Method5460_A(P_0, flag2, flag, num11);
		}
		field6645_Q = Mathf.Lerp(field6645_Q, (flag2 && field6640_n > 0.006f) ? (-13f) : (-46f), Type1078_Z.Method10151_A(10f, P_0));
		base.Ctx.Method665_a("tape_stretch_loop", field6645_Q, 0.85f + Mathf.Clamp(field6640_n / field6639_N, 0f, 1f) * 0.5f);
		field6569_A.Method802_A(flag2 ? 0.0022f : 0f, 30f);
		if (field6647_C <= 0)
		{
			Method5463_g();
		}
	}

	private void Method5460_A(float P_0, bool P_1, bool P_2, float P_3)
	{
		if (!GodotObject.IsInstanceValid(field6652_A))
		{
			return;
		}
		bool flag = base.Ctx.MouseDown && base.Ctx.ToolOk;
		field6660_T = Mathf.MoveToward(field6660_T, flag ? 0.4f : 1f, P_0 * 4f);
		if (Mathf.Abs(field6660_T - field6661_t) > 0.03f || (field6661_t != field6660_T && Mathf.IsEqualApprox(field6660_T, flag ? 0.4f : 1f)))
		{
			field6661_t = field6660_T;
			Type251_s.Method1832_A(field6569_A, field6661_t);
		}
		bool flag2 = field6658_S <= 0.01f;
		field6658_S = Mathf.MoveToward(field6658_S, flag ? 1f : 0f, P_0 * (flag ? 9f : 5f));
		field6652_A.Visible = field6658_S > 0.01f;
		if (!field6652_A.Visible)
		{
			field6659_s = 0f;
			return;
		}
		field6652_A.Modulate = new Color(1f, 1f, 1f, field6658_S);
		float canvasPerMm = Type976_p.CanvasPerMm;
		Vector2 mouseScreen = base.Ctx.MouseScreen;
		Vector2 size = field6652_A.Size;
		BenchHud hud = base.Ctx.Hud;
		Rect2 rect = Method5452_e();
		float num = field6635_L * base.Ctx.Method640_C(field6567_A.Method5398_a(field6641_O)) + 1f * canvasPerMm;
		float num2 = hud.TopSlotBottom + 8f + size.Y * 0.5f;
		float b = hud.BottomLinesTop - 8f - size.Y * 0.5f;
		float num3 = Mathf.Clamp(mouseScreen.Y - (field6652_A.field2014_A + 1.5f * canvasPerMm + size.Y * 0.5f), num2, Mathf.Max(num2, b));
		float x = rect.GetCenter().X;
		float num4 = float.MinValue;
		float num5 = float.MaxValue;
		float num6 = float.MinValue;
		float num7 = (field6663_d ? 0f : (1.5f * canvasPerMm));
		for (int i = 0; i < field6567_A.Prop929_P.Length; i += 2)
		{
			Vector2 vector = base.Ctx.Method638_B(field6567_A.Prop929_P[i]);
			if (!(Mathf.Abs(vector.Y - num3) > size.Y * 0.5f + num + num7))
			{
				if (vector.X < x)
				{
					num4 = Mathf.Max(num4, vector.X);
					continue;
				}
				num5 = Mathf.Min(num5, vector.X);
				num6 = Mathf.Max(num6, vector.X);
			}
		}
		field6663_d = num4 > float.MinValue && num5 < float.MaxValue && num5 - num4 >= size.X + num + 1.2f * canvasPerMm + num7;
		if (field6664_E ? (mouseScreen.X > x + 0.1f * rect.Size.X) : (mouseScreen.X < x - 0.1f * rect.Size.X))
		{
			field6664_E = !field6664_E;
		}
		Vector2 vector2 = new Vector2(field6664_E ? (num4 + num + size.X * 0.5f) : (num5 - num - size.X * 0.5f), num3);
		if (!field6663_d)
		{
			vector2.X = ((num6 > float.MinValue) ? num6 : rect.End.X) + num + 1.5f * canvasPerMm + size.X * 0.5f;
			float item = hud.Method902_A(num3 - size.Y * 0.5f, num3 + size.Y * 0.5f).Right;
			if (vector2.X + size.X * 0.5f > item - 2f)
			{
				vector2 = BenchHud.Method904_A(mouseScreen, size, mouseScreen, hud.Size, Type976_p.SafeSide, hud.TopSlotBottom);
			}
		}
		field6655_A = (flag2 ? vector2 : field6655_A.Lerp(vector2, Type1078_Z.Method10151_A(16f, P_0)));
		field6652_A.Position = field6655_A - size * 0.5f;
		field6652_A.field2013_A = mouseScreen - field6652_A.Position;
		field6652_A.field2015_A = ((!P_2) ? Type1419_p.field13947_G : (P_1 ? Type1419_p.field13945_F : Type1419_p.field13943_E));
		field6652_A.field2016_A = ((P_2 || P_1) ? null : Type870_c.Method6855_b("MELESET!"));
		field6659_s = Mathf.Lerp(field6659_s, P_3, Type1078_Z.Method10151_A(12f, P_0));
		field6652_A.Value = field6659_s;
	}

	private void Method5461_A(int P_0, bool P_1, bool P_2)
	{
		Cell cell = field6610_A[P_0];
		if ((cell - 1 <= Cell.Good || cell == Cell.Patched) ? true : false)
		{
			return;
		}
		bool flag = P_2 || field6640_n > field6638_m;
		bool flag2 = !flag && field6640_n < field6637_M && field6642_o > 0.35f;
		Cell cell2 = ((!P_1 || flag) ? Cell.Gap : ((!flag2) ? Cell.Good : Cell.Thick));
		if (cell == Cell.Gap)
		{
			if (cell2 != Cell.Good)
			{
				return;
			}
			cell2 = Cell.Patched;
		}
		else
		{
			field6647_C--;
		}
		field6610_A[P_0] = cell2;
		Method5456_c(P_0);
		float num = field6567_A.Length / (float)field6610_A.Length;
		Vector3 vector = field6567_A.Method5398_a(((float)P_0 + 0.5f) * num) + Vector3.Up * 0.0026f;
		Vector3 vector2 = vector - field6567_A.Centre;
		vector2.Y = 0f;
		Vector3 value = vector + vector2.Normalized() * 0.03f;
		switch (cell2)
		{
		case Cell.Gap:
			field6648_c = 0;
			base.Ctx.Hud.Method916_a(0);
			if (field6643_P <= 0f)
			{
				field6643_P = 0.75f;
				field6650_d++;
				base.Ctx.Method656_A(Hit.Miss, value, flag ? Type870_c.Method6855_b("TERLALU CEPAT!") : Type870_c.Method6855_b("MELESET!"));
				base.Ctx.Method663_A("tab_snap", -12f, 1.3f);
				if (GodotObject.IsInstanceValid(field6570_A))
				{
					Type1419_p.Method14090_a(field6570_A, 7f, 0.25f);
				}
				if (field6651_D)
				{
					Input.VibrateHandheld(28);
				}
			}
			break;
		case Cell.Thick:
		{
			field6648_c = 0;
			base.Ctx.Hud.Method916_a(0);
			MeshInstance3D meshInstance3D = base.Ctx.Method651_A(vector, 0.0034f, new Color("#F4C44E"));
			if (meshInstance3D != null && GodotObject.IsInstanceValid(field6615_a))
			{
				meshInstance3D.GetParent()?.RemoveChild(meshInstance3D);
				field6615_a.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
				meshInstance3D.GlobalPosition = vector;
			}
			if (field6643_P <= 0f)
			{
				field6643_P = 0.9f;
				base.Ctx.Method655_A(Type870_c.Method6855_b("TERLALU LAMBAT!"), Type1419_p.field13950_h, value, 30);
				base.Ctx.Method663_A("ui_error", -12f);
				if (GodotObject.IsInstanceValid(field6570_A))
				{
					Type1419_p.Method14090_a(field6570_A, 5f, 0.2f);
				}
				if (field6651_D)
				{
					Input.VibrateHandheld(12);
				}
			}
			break;
		}
		default:
			field6648_c++;
			if (field6648_c % 8 == 0)
			{
				base.Ctx.Hud.Method916_a(field6648_c / 8);
				base.Ctx.Method663_A("qte_hit", -15f, 0.95f + 0.03f * (float)Mathf.Min(12, field6648_c / 8));
			}
			if (cell2 == Cell.Patched && field6574_b - field6646_q > 0.5f)
			{
				base.Ctx.Method655_A(Type870_c.Method6855_b("DITAMBAL"), new Color("#8FCB3A"), value, 26);
			}
			field6646_q = field6574_b;
			break;
		}
		int breaks = Breaks;
		string text = Type1077_y.Method10146_B(1f - (float)field6647_C / (float)field6610_A.Length);
		base.Ctx.Hud.Method918_b((breaks > 0) ? Type870_c.Method6859_A("Garis Lem: {0}   {1}", text, BenchHud.Method874_A(Type870_c.Method6859_A("Putus: {0}", breaks), Type1419_p.field13947_G)) : Type870_c.Method6859_A("Garis Lem: {0}", text));
	}

	private float Method5462_G()
	{
		if (field6610_A == null || field6610_A.Length == 0)
		{
			return 0.6f;
		}
		float num = 0f;
		Cell[] array = field6610_A;
		foreach (Cell cell in array)
		{
			float num2 = num;
			num = num2 + cell switch
			{
				Cell.Good => 1f, 
				Cell.Thick => 0.5f, 
				Cell.Patched => 0.6f, 
				_ => 0f, 
			};
		}
		return Mathf.Clamp(num / (float)field6610_A.Length / 0.95f, 0f, 1f);
	}

	private void Method5463_g()
	{
		field6609_A = SealStage.Press;
		field6629_b = false;
		base.Ctx.Method666_c("tape_stretch_loop");
		if (GodotObject.IsInstanceValid(field6570_A))
		{
			base.Ctx.Hud.Method897_A(field6570_A);
			field6570_A = null;
		}
		if (GodotObject.IsInstanceValid(field6652_A))
		{
			Type1419_p.Method14087_A(field6652_A, 0.15f);
			field6652_A = null;
		}
		if (field6651_D)
		{
			Type251_s.Method1832_A(field6569_A, field6661_t = (field6660_T = 1f));
			base.Ctx.Scene.Method1412_A(null);
		}
		if (GodotObject.IsInstanceValid(field6653_a))
		{
			field6653_a.QueueFree();
			field6653_a = null;
		}
		if (field6621_B != null)
		{
			field6621_B.QueueFree();
			field6621_B = null;
		}
		if (field6617_a is StandardMaterial3D standardMaterial3D)
		{
			standardMaterial3D.NoDepthTest = false;
		}
		base.Ctx.Hud.Method916_a(0);
		base.Ctx.Hud.Method884_A(0);
		float num = Method5462_G();
		base.Ctx.Method656_A((!(num >= 0.92f)) ? ((num >= 0.78f) ? Hit.Good : ((num >= 0.5f) ? Hit.Ok : Hit.Miss)) : Hit.Perfect, null, (num >= 0.92f) ? Type870_c.Method6855_b("GARIS RAPI!") : ((num >= 0.78f) ? Type870_c.Method6855_b("BAGUS!") : ((num >= 0.5f) ? Type870_c.Method6855_b("LUMAYAN") : Type870_c.Method6855_b("BERANTAKAN!"))));
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Tekan casing sampai rekat"));
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tahan {0} di tengah casing sampai bunyi {1}. Jangan dilepas terlalu cepat!", BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("KLIK"), Type1419_p.field13945_F)));
		field6569_A.Method802_A(0f);
		field6569_A.Method799_A(base.Ctx.Method627_A(base.Ctx.Layout.Method1122_A("device") + new Vector3(0.118f, 0.03f, 0.105f)));
		field6622_A = new Type210_P
		{
			field1894_A = 128f,
			field1895_a = 14f,
			field1900_a = Type1419_p.field13945_F
		};
		base.Ctx.Hud.Method899_A(field6622_A, () => PressPoint + Vector3.Up * 0.002f);
		field6623_A = Type1419_p.Method14072_A(Type1076_Y.HoldCaps, 30, Type1419_p.field13943_E);
		field6623_A.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		field6623_A.CustomMinimumSize = new Vector2(260f, 40f);
		field6623_A.Size = field6623_A.CustomMinimumSize;
		base.Ctx.Hud.Method899_A(field6623_A, () => PressPoint + Vector3.Up * 0.002f, new Vector2(0f, -94f));
		Type86_g left = base.Ctx.Hands.Left;
		left.Method772_A(HandPose.Flat);
		left.field898_a = -27f;
		left.Method799_A(PressWait);
	}

	private float Method5466_H()
	{
		Vector3 pressPoint = PressPoint;
		return Mathf.Max(64f, 0.03f * base.Ctx.Method640_C(pressPoint)) * base.Prop1006_L;
	}

	private void Method5467_h()
	{
		Vector3 pressPoint = PressPoint;
		if (base.Ctx.Method639_b(pressPoint) > Method5466_H())
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Tekan di tengah casing"), Type1419_p.field13943_E, pressPoint, 30);
			base.Ctx.Method663_A("ui_error", -12f);
			return;
		}
		field6630_C = true;
		base.Ctx.Method663_A("ui_click", -8f, 0.8f);
		Type86_g left = base.Ctx.Hands.Left;
		left.Method799_A(PressPalm);
		left.Method802_A(0.0015f);
	}

	private void Method5468_B(string P_0)
	{
		field6630_C = false;
		Type86_g left = base.Ctx.Hands.Left;
		left.Method802_A(0f);
		left.field901_C = 1f;
		left.Method799_A(PressWait);
		if (P_0 != null)
		{
			field6649_D++;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, PressPoint + new Vector3(0f, 0f, 0.055f), 30);
			base.Ctx.Method663_A("qte_miss", -6f);
			if (GodotObject.IsInstanceValid(field6622_A))
			{
				Type1419_p.Method14090_a(field6622_A, 6f, 0.2f);
			}
		}
	}

	private void Method5469_E(float P_0)
	{
		if (field6630_C)
		{
			if (!base.Ctx.MouseDown)
			{
				Method5468_B((field6644_p > 0.12f) ? Type870_c.Method6855_b("BELUM REKAT!") : null);
			}
			else if (base.Ctx.Method639_b(PressPoint) > Method5466_H() * 1.6f)
			{
				Method5468_B(Type870_c.Method6855_b("GESER!"));
			}
			else
			{
				field6644_p += P_0 / 1f;
			}
		}
		else
		{
			field6644_p = Mathf.Max(0f, field6644_p - P_0 * 1.5f);
		}
		float num = Mathf.Clamp(field6644_p, 0f, 1f);
		if (GodotObject.IsInstanceValid(field6622_A))
		{
			field6622_A.Value = num;
		}
		if (GodotObject.IsInstanceValid(field6623_A))
		{
			string text = (field6630_C ? Type870_c.Method6859_A("TAHAN... {0}", Type1077_y.Method10146_B(num)) : Type1076_Y.HoldCaps);
			if (field6623_A.Text != text)
			{
				field6623_A.Text = text;
				field6623_A.AddThemeColorOverride("font_color", field6630_C ? Type1419_p.field13945_F.Lightened(0.25f) : Type1419_p.field13943_E);
			}
		}
		float num2 = Type1078_Z.Method10154_a(num) * 0.72f;
		if (field6568_A != null)
		{
			field6568_A.Transform = field6626_a.InterpolateWith(field6625_A, num2);
		}
		if (field6615_a != null)
		{
			field6615_a.Position = new Vector3(0f, -0.0016f * num2, 0f);
		}
		if (field6630_C)
		{
			base.Ctx.Hands.Left.field901_C = 1f + 1.6f * num;
		}
		if (field6644_p >= 1f)
		{
			Method5470_I();
		}
	}

	private void Method5470_I()
	{
		field6630_C = false;
		field6609_A = SealStage.Done;
		if (field6568_A != null)
		{
			field6568_A.Transform = field6625_A;
		}
		if (field6615_a != null)
		{
			field6615_a.Visible = false;
		}
		Type86_g left = base.Ctx.Hands.Left;
		left.field901_C = 1f;
		left.Method802_A(0f);
		base.Ctx.Method663_A("part_snap");
		base.Ctx.Method657_a(0.24f);
		base.Ctx.Method662_A(PressPoint, 10, new Color(1f, 0.95f, 0.8f, 0.7f));
		if (field6567_A.Knots != null)
		{
			float[] knots = field6567_A.Knots;
			foreach (float num in knots)
			{
				base.Ctx.Method660_A(field6567_A.Method5398_a(num) + Vector3.Up * 0.0015f, new Color("#FFF1C2"), 0.016f);
			}
		}
		if (GodotObject.IsInstanceValid(field6622_A))
		{
			base.Ctx.Hud.Method897_A(field6622_A);
			field6622_A = null;
		}
		if (GodotObject.IsInstanceValid(field6623_A))
		{
			base.Ctx.Hud.Method897_A(field6623_A);
			field6623_A = null;
		}
		base.Ctx.Hud.Method884_A(1);
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Casing rekat!"));
		base.Ctx.Hud.Method919_C(null);
		field6573_B = Mathf.Clamp(Method5462_G() - 0.04f * (float)Mathf.Min(field6649_D, 3), 0.15f, 1f);
		base.Ctx.Method656_A((!(field6573_B >= 0.92f)) ? ((field6573_B >= 0.78f) ? Hit.Good : Hit.Ok) : Hit.Perfect, PressPoint, Type870_c.Method6855_b("KLIK!"));
		field6572_a = 0.8f;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(42)
		{
			new MethodInfo(Type710_B.field6678_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6679_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6680_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type710_B.field6681_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6682_C, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6683_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "caption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6684_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StandardMaterial3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "priority", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6685_d, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MeshInstance3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "s0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "s1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "lift", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "mat", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Material"), exported: false)
			}, null),
			new MethodInfo(Type710_B.field6686_E, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Texture2D"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type710_B.field6687_e, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6688_F, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6689_f, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6690_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6691_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6692_H, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "nozzle", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6693_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6694_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "blowing", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "near", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "danger", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6695_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "heat", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6696_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6697_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6698_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6699_k, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6700_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6701_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6702_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6703_m, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6704_N, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6705_n, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6706_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6707_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6708_P, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6709_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6710_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6711_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "laying", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "onLine", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6712_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "onLine", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "jump", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6713_r, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6714_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6715_s, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6716_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type710_B.field6717_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "why", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6718_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type710_B.field6719_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type710_B.field6678_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6679_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6680_B && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6681_b && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6682_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method5414_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6683_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type238_R>(Method5415_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6684_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method5416_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type710_B.field6685_d && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method5417_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<Material>(in P_1[5])));
			return true;
		}
		if (method == Type710_B.field6686_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Texture2D>(Method5418_b());
			return true;
		}
		if (method == Type710_B.field6687_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method5423_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6688_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5424_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6689_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method5425_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6690_G && P_1.Count == 0)
		{
			Method5428_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6691_g && P_1.Count == 0)
		{
			Method5429_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6692_H && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5430_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type710_B.field6693_h && P_1.Count == 1)
		{
			Method5431_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6694_I && P_1.Count == 4)
		{
			Method5432_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6695_i && P_1.Count == 2)
		{
			Method5433_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6696_J && P_1.Count == 1)
		{
			Method5434_b(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6697_j && P_1.Count == 1)
		{
			Method5435_C(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6698_K && P_1.Count == 0)
		{
			Method5436_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6699_k && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method5448_A(VariantUtils.ConvertTo<Cell>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6700_L && P_1.Count == 0)
		{
			Method5449_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6701_l && P_1.Count == 1)
		{
			Method5450_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6702_M && P_1.Count == 0)
		{
			Method5451_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6703_m && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method5452_e());
			return true;
		}
		if (method == Type710_B.field6704_N && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method5453_F());
			return true;
		}
		if (method == Type710_B.field6705_n && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method5454_C(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6706_O && P_1.Count == 0)
		{
			Method5455_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6707_o && P_1.Count == 1)
		{
			Method5456_c(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6708_P && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method5457_c(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type710_B.field6709_p && P_1.Count == 1)
		{
			Method5458_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6710_Q && P_1.Count == 1)
		{
			Method5459_d(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6711_q && P_1.Count == 4)
		{
			Method5460_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6712_R && P_1.Count == 3)
		{
			Method5461_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6713_r && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5462_G());
			return true;
		}
		if (method == Type710_B.field6714_S && P_1.Count == 0)
		{
			Method5463_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6715_s && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5466_H());
			return true;
		}
		if (method == Type710_B.field6716_T && P_1.Count == 0)
		{
			Method5467_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6717_t && P_1.Count == 1)
		{
			Method5468_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6718_U && P_1.Count == 1)
		{
			Method5469_E(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type710_B.field6719_u && P_1.Count == 0)
		{
			Method5470_I();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method5473_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type710_B.field6684_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method5416_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type710_B.field6686_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Texture2D>(Method5418_b());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type710_B.field6678_A)
		{
			return true;
		}
		if (method == Type710_B.field6679_a)
		{
			return true;
		}
		if (method == Type710_B.field6680_B)
		{
			return true;
		}
		if (method == Type710_B.field6681_b)
		{
			return true;
		}
		if (method == Type710_B.field6682_C)
		{
			return true;
		}
		if (method == Type710_B.field6683_c)
		{
			return true;
		}
		if (method == Type710_B.field6684_D)
		{
			return true;
		}
		if (method == Type710_B.field6685_d)
		{
			return true;
		}
		if (method == Type710_B.field6686_E)
		{
			return true;
		}
		if (method == Type710_B.field6687_e)
		{
			return true;
		}
		if (method == Type710_B.field6688_F)
		{
			return true;
		}
		if (method == Type710_B.field6689_f)
		{
			return true;
		}
		if (method == Type710_B.field6690_G)
		{
			return true;
		}
		if (method == Type710_B.field6691_g)
		{
			return true;
		}
		if (method == Type710_B.field6692_H)
		{
			return true;
		}
		if (method == Type710_B.field6693_h)
		{
			return true;
		}
		if (method == Type710_B.field6694_I)
		{
			return true;
		}
		if (method == Type710_B.field6695_i)
		{
			return true;
		}
		if (method == Type710_B.field6696_J)
		{
			return true;
		}
		if (method == Type710_B.field6697_j)
		{
			return true;
		}
		if (method == Type710_B.field6698_K)
		{
			return true;
		}
		if (method == Type710_B.field6699_k)
		{
			return true;
		}
		if (method == Type710_B.field6700_L)
		{
			return true;
		}
		if (method == Type710_B.field6701_l)
		{
			return true;
		}
		if (method == Type710_B.field6702_M)
		{
			return true;
		}
		if (method == Type710_B.field6703_m)
		{
			return true;
		}
		if (method == Type710_B.field6704_N)
		{
			return true;
		}
		if (method == Type710_B.field6705_n)
		{
			return true;
		}
		if (method == Type710_B.field6706_O)
		{
			return true;
		}
		if (method == Type710_B.field6707_o)
		{
			return true;
		}
		if (method == Type710_B.field6708_P)
		{
			return true;
		}
		if (method == Type710_B.field6709_p)
		{
			return true;
		}
		if (method == Type710_B.field6710_Q)
		{
			return true;
		}
		if (method == Type710_B.field6711_q)
		{
			return true;
		}
		if (method == Type710_B.field6712_R)
		{
			return true;
		}
		if (method == Type710_B.field6713_r)
		{
			return true;
		}
		if (method == Type710_B.field6714_S)
		{
			return true;
		}
		if (method == Type710_B.field6715_s)
		{
			return true;
		}
		if (method == Type710_B.field6716_T)
		{
			return true;
		}
		if (method == Type710_B.field6717_t)
		{
			return true;
		}
		if (method == Type710_B.field6718_U)
		{
			return true;
		}
		if (method == Type710_B.field6719_u)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type711_b.field6741_k)
		{
			field6568_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type711_b.field6742_L)
		{
			field6569_A = VariantUtils.ConvertTo<Type86_g>(in value);
			return true;
		}
		if (name == Type711_b.field6743_l)
		{
			field6570_A = VariantUtils.ConvertTo<Type238_R>(in value);
			return true;
		}
		if (name == Type711_b.field6744_M)
		{
			field6571_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6745_m)
		{
			field6572_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6746_N)
		{
			field6573_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6747_n)
		{
			field6574_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6748_O)
		{
			field6575_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6749_o)
		{
			field6576_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type711_b.field6750_P)
		{
			field6581_A = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type711_b.field6751_p)
		{
			field6582_a = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type711_b.field6752_Q)
		{
			field6585_A = VariantUtils.ConvertTo<Vector3[]>(in value);
			return true;
		}
		if (name == Type711_b.field6753_q)
		{
			field6586_a = VariantUtils.ConvertTo<Vector3[]>(in value);
			return true;
		}
		if (name == Type711_b.field6754_R)
		{
			field6587_A = VariantUtils.ConvertToSystemArrayOfGodotObject<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type711_b.field6755_r)
		{
			field6588_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6756_S)
		{
			field6589_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6757_s)
		{
			field6590_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6758_T)
		{
			field6591_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6759_t)
		{
			field6592_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6760_U)
		{
			field6593_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6761_u)
		{
			field6594_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6762_V)
		{
			field6595_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6763_v)
		{
			field6596_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6764_W)
		{
			field6597_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6765_w)
		{
			field6598_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6766_X)
		{
			field6599_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6767_x)
		{
			field6600_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6768_Y)
		{
			field6601_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6769_y)
		{
			field6602_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6770_Z)
		{
			field6603_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6771_z)
		{
			field6604_A = VariantUtils.ConvertTo<CpuParticles3D>(in value);
			return true;
		}
		if (name == Type711_b.field6772_aA)
		{
			field6605_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type711_b.field6773_aa)
		{
			field6606_A = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type711_b.field6774_aB)
		{
			field6609_A = VariantUtils.ConvertTo<SealStage>(in value);
			return true;
		}
		if (name == Type711_b.field6775_ab)
		{
			field6611_A = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type711_b.field6776_aC)
		{
			field6612_A = VariantUtils.ConvertToSystemArrayOfGodotObject<ArrayMesh>(in value);
			return true;
		}
		if (name == Type711_b.field6777_ac)
		{
			field6613_a = VariantUtils.ConvertToSystemArrayOfGodotObject<ArrayMesh>(in value);
			return true;
		}
		if (name == Type711_b.field6778_aD)
		{
			field6614_B = VariantUtils.ConvertToSystemArrayOfGodotObject<ArrayMesh>(in value);
			return true;
		}
		if (name == Type711_b.field6779_ad)
		{
			field6615_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type711_b.field6780_aE)
		{
			field6616_A = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == Type711_b.field6781_ae)
		{
			field6617_a = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == Type711_b.field6782_aF)
		{
			field6618_B = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == Type711_b.field6783_af)
		{
			field6619_b = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == Type711_b.field6784_aG)
		{
			field6620_a = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type711_b.field6785_ag)
		{
			field6621_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type711_b.field6786_aH)
		{
			field6622_A = VariantUtils.ConvertTo<Type210_P>(in value);
			return true;
		}
		if (name == Type711_b.field6787_ah)
		{
			field6623_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type711_b.field6788_aI)
		{
			field6625_A = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type711_b.field6789_ai)
		{
			field6626_a = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type711_b.field6790_aJ)
		{
			field6627_B = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type711_b.field6791_aj)
		{
			field6628_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6792_aK)
		{
			field6629_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6793_ak)
		{
			field6630_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6794_aL)
		{
			field6631_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6795_al)
		{
			field6632_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type711_b.field6796_aM)
		{
			field6633_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6797_am)
		{
			field6634_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6798_aN)
		{
			field6635_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6799_an)
		{
			field6636_l = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6800_aO)
		{
			field6637_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6801_ao)
		{
			field6638_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6802_aP)
		{
			field6639_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6803_ap)
		{
			field6640_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6804_aQ)
		{
			field6641_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6805_aq)
		{
			field6642_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6806_aR)
		{
			field6643_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6807_ar)
		{
			field6644_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6808_aS)
		{
			field6645_Q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6809_as)
		{
			field6646_q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6810_aT)
		{
			field6647_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6811_at)
		{
			field6648_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6812_aU)
		{
			field6649_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6813_au)
		{
			field6650_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6814_aV)
		{
			field6651_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6815_av)
		{
			field6652_A = VariantUtils.ConvertTo<Type243_r>(in value);
			return true;
		}
		if (name == Type711_b.field6816_aW)
		{
			field6653_a = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type711_b.field6817_aw)
		{
			field6654_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type711_b.field6818_aX)
		{
			field6655_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type711_b.field6819_ax)
		{
			field6656_R = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6820_aY)
		{
			field6657_r = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6821_ay)
		{
			field6658_S = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6822_aZ)
		{
			field6659_s = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6823_az)
		{
			field6660_T = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6824_BA)
		{
			field6661_t = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type711_b.field6825_Ba)
		{
			field6662_E = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type711_b.field6826_BB)
		{
			field6663_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type711_b.field6827_Bb)
		{
			field6664_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type711_b.field6720_A)
		{
			from = Progress01;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type711_b.field6721_a)
		{
			from = FinalScore;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type711_b.field6722_B)
		{
			value = VariantUtils.CreateFrom<Control>(Meter);
			return true;
		}
		bool from2;
		if (name == Type711_b.field6723_b)
		{
			from2 = AtFinger;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type711_b.field6724_C)
		{
			from2 = HeatLocked;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		int from3;
		if (name == Type711_b.field6725_c)
		{
			from3 = Overheats;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type711_b.field6726_D)
		{
			from3 = SegmentCount;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type711_b.field6727_d)
		{
			from = PasFrom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type711_b.field6728_E)
		{
			from = PasTo;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type711_b.field6729_e)
		{
			value = VariantUtils.CreateFrom<string>(SealPhase);
			return true;
		}
		if (name == Type711_b.field6730_F)
		{
			from3 = Gaps;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type711_b.field6731_f)
		{
			from3 = Blobs;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type711_b.field6732_G)
		{
			from = SpeedFrom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type711_b.field6733_g)
		{
			from = SpeedTo;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type711_b.field6734_H)
		{
			from = Tolerance;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector3 from4;
		if (name == Type711_b.field6735_h)
		{
			from4 = PressPoint;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type711_b.field6736_I)
		{
			from2 = Laying;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type711_b.field6737_i)
		{
			from2 = Pressing;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type711_b.field6738_J)
		{
			from3 = Breaks;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type711_b.field6739_j)
		{
			from4 = PressWait;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type711_b.field6740_K)
		{
			from4 = PressPalm;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type711_b.field6741_k)
		{
			value = VariantUtils.CreateFrom(in field6568_A);
			return true;
		}
		if (name == Type711_b.field6742_L)
		{
			value = VariantUtils.CreateFrom(in field6569_A);
			return true;
		}
		if (name == Type711_b.field6743_l)
		{
			value = VariantUtils.CreateFrom(in field6570_A);
			return true;
		}
		if (name == Type711_b.field6744_M)
		{
			value = VariantUtils.CreateFrom(in field6571_A);
			return true;
		}
		if (name == Type711_b.field6745_m)
		{
			value = VariantUtils.CreateFrom(in field6572_a);
			return true;
		}
		if (name == Type711_b.field6746_N)
		{
			value = VariantUtils.CreateFrom(in field6573_B);
			return true;
		}
		if (name == Type711_b.field6747_n)
		{
			value = VariantUtils.CreateFrom(in field6574_b);
			return true;
		}
		if (name == Type711_b.field6748_O)
		{
			value = VariantUtils.CreateFrom(in field6575_A);
			return true;
		}
		if (name == Type711_b.field6749_o)
		{
			value = VariantUtils.CreateFrom(in field6576_A);
			return true;
		}
		if (name == Type711_b.field6750_P)
		{
			value = VariantUtils.CreateFrom(in field6581_A);
			return true;
		}
		if (name == Type711_b.field6751_p)
		{
			value = VariantUtils.CreateFrom(in field6582_a);
			return true;
		}
		if (name == Type711_b.field6752_Q)
		{
			value = VariantUtils.CreateFrom(in field6585_A);
			return true;
		}
		if (name == Type711_b.field6753_q)
		{
			value = VariantUtils.CreateFrom(in field6586_a);
			return true;
		}
		if (name == Type711_b.field6754_R)
		{
			GodotObject[] array = field6587_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type711_b.field6755_r)
		{
			value = VariantUtils.CreateFrom(in field6588_c);
			return true;
		}
		if (name == Type711_b.field6756_S)
		{
			value = VariantUtils.CreateFrom(in field6589_D);
			return true;
		}
		if (name == Type711_b.field6757_s)
		{
			value = VariantUtils.CreateFrom(in field6590_d);
			return true;
		}
		if (name == Type711_b.field6758_T)
		{
			value = VariantUtils.CreateFrom(in field6591_E);
			return true;
		}
		if (name == Type711_b.field6759_t)
		{
			value = VariantUtils.CreateFrom(in field6592_e);
			return true;
		}
		if (name == Type711_b.field6760_U)
		{
			value = VariantUtils.CreateFrom(in field6593_F);
			return true;
		}
		if (name == Type711_b.field6761_u)
		{
			value = VariantUtils.CreateFrom(in field6594_f);
			return true;
		}
		if (name == Type711_b.field6762_V)
		{
			value = VariantUtils.CreateFrom(in field6595_G);
			return true;
		}
		if (name == Type711_b.field6763_v)
		{
			value = VariantUtils.CreateFrom(in field6596_a);
			return true;
		}
		if (name == Type711_b.field6764_W)
		{
			value = VariantUtils.CreateFrom(in field6597_g);
			return true;
		}
		if (name == Type711_b.field6765_w)
		{
			value = VariantUtils.CreateFrom(in field6598_H);
			return true;
		}
		if (name == Type711_b.field6766_X)
		{
			value = VariantUtils.CreateFrom(in field6599_h);
			return true;
		}
		if (name == Type711_b.field6767_x)
		{
			value = VariantUtils.CreateFrom(in field6600_I);
			return true;
		}
		if (name == Type711_b.field6768_Y)
		{
			value = VariantUtils.CreateFrom(in field6601_i);
			return true;
		}
		if (name == Type711_b.field6769_y)
		{
			value = VariantUtils.CreateFrom(in field6602_B);
			return true;
		}
		if (name == Type711_b.field6770_Z)
		{
			value = VariantUtils.CreateFrom(in field6603_b);
			return true;
		}
		if (name == Type711_b.field6771_z)
		{
			value = VariantUtils.CreateFrom(in field6604_A);
			return true;
		}
		if (name == Type711_b.field6772_aA)
		{
			value = VariantUtils.CreateFrom(in field6605_A);
			return true;
		}
		if (name == Type711_b.field6773_aa)
		{
			value = VariantUtils.CreateFrom(in field6606_A);
			return true;
		}
		if (name == Type711_b.field6774_aB)
		{
			value = VariantUtils.CreateFrom(in field6609_A);
			return true;
		}
		if (name == Type711_b.field6775_ab)
		{
			GodotObject[] array = field6611_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type711_b.field6776_aC)
		{
			GodotObject[] array = field6612_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type711_b.field6777_ac)
		{
			GodotObject[] array = field6613_a;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type711_b.field6778_aD)
		{
			GodotObject[] array = field6614_B;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type711_b.field6779_ad)
		{
			value = VariantUtils.CreateFrom(in field6615_a);
			return true;
		}
		if (name == Type711_b.field6780_aE)
		{
			value = VariantUtils.CreateFrom(in field6616_A);
			return true;
		}
		if (name == Type711_b.field6781_ae)
		{
			value = VariantUtils.CreateFrom(in field6617_a);
			return true;
		}
		if (name == Type711_b.field6782_aF)
		{
			value = VariantUtils.CreateFrom(in field6618_B);
			return true;
		}
		if (name == Type711_b.field6783_af)
		{
			value = VariantUtils.CreateFrom(in field6619_b);
			return true;
		}
		if (name == Type711_b.field6784_aG)
		{
			value = VariantUtils.CreateFrom(in field6620_a);
			return true;
		}
		if (name == Type711_b.field6785_ag)
		{
			value = VariantUtils.CreateFrom(in field6621_B);
			return true;
		}
		if (name == Type711_b.field6786_aH)
		{
			value = VariantUtils.CreateFrom(in field6622_A);
			return true;
		}
		if (name == Type711_b.field6787_ah)
		{
			value = VariantUtils.CreateFrom(in field6623_A);
			return true;
		}
		if (name == Type711_b.field6788_aI)
		{
			value = VariantUtils.CreateFrom(in field6625_A);
			return true;
		}
		if (name == Type711_b.field6789_ai)
		{
			value = VariantUtils.CreateFrom(in field6626_a);
			return true;
		}
		if (name == Type711_b.field6790_aJ)
		{
			value = VariantUtils.CreateFrom(in field6627_B);
			return true;
		}
		if (name == Type711_b.field6791_aj)
		{
			value = VariantUtils.CreateFrom(in field6628_B);
			return true;
		}
		if (name == Type711_b.field6792_aK)
		{
			value = VariantUtils.CreateFrom(in field6629_b);
			return true;
		}
		if (name == Type711_b.field6793_ak)
		{
			value = VariantUtils.CreateFrom(in field6630_C);
			return true;
		}
		if (name == Type711_b.field6794_aL)
		{
			value = VariantUtils.CreateFrom(in field6631_c);
			return true;
		}
		if (name == Type711_b.field6795_al)
		{
			value = VariantUtils.CreateFrom(in field6632_A);
			return true;
		}
		if (name == Type711_b.field6796_aM)
		{
			value = VariantUtils.CreateFrom(in field6633_K);
			return true;
		}
		if (name == Type711_b.field6797_am)
		{
			value = VariantUtils.CreateFrom(in field6634_k);
			return true;
		}
		if (name == Type711_b.field6798_aN)
		{
			value = VariantUtils.CreateFrom(in field6635_L);
			return true;
		}
		if (name == Type711_b.field6799_an)
		{
			value = VariantUtils.CreateFrom(in field6636_l);
			return true;
		}
		if (name == Type711_b.field6800_aO)
		{
			value = VariantUtils.CreateFrom(in field6637_M);
			return true;
		}
		if (name == Type711_b.field6801_ao)
		{
			value = VariantUtils.CreateFrom(in field6638_m);
			return true;
		}
		if (name == Type711_b.field6802_aP)
		{
			value = VariantUtils.CreateFrom(in field6639_N);
			return true;
		}
		if (name == Type711_b.field6803_ap)
		{
			value = VariantUtils.CreateFrom(in field6640_n);
			return true;
		}
		if (name == Type711_b.field6804_aQ)
		{
			value = VariantUtils.CreateFrom(in field6641_O);
			return true;
		}
		if (name == Type711_b.field6805_aq)
		{
			value = VariantUtils.CreateFrom(in field6642_o);
			return true;
		}
		if (name == Type711_b.field6806_aR)
		{
			value = VariantUtils.CreateFrom(in field6643_P);
			return true;
		}
		if (name == Type711_b.field6807_ar)
		{
			value = VariantUtils.CreateFrom(in field6644_p);
			return true;
		}
		if (name == Type711_b.field6808_aS)
		{
			value = VariantUtils.CreateFrom(in field6645_Q);
			return true;
		}
		if (name == Type711_b.field6809_as)
		{
			value = VariantUtils.CreateFrom(in field6646_q);
			return true;
		}
		if (name == Type711_b.field6810_aT)
		{
			value = VariantUtils.CreateFrom(in field6647_C);
			return true;
		}
		if (name == Type711_b.field6811_at)
		{
			value = VariantUtils.CreateFrom(in field6648_c);
			return true;
		}
		if (name == Type711_b.field6812_aU)
		{
			value = VariantUtils.CreateFrom(in field6649_D);
			return true;
		}
		if (name == Type711_b.field6813_au)
		{
			value = VariantUtils.CreateFrom(in field6650_d);
			return true;
		}
		if (name == Type711_b.field6814_aV)
		{
			value = VariantUtils.CreateFrom(in field6651_D);
			return true;
		}
		if (name == Type711_b.field6815_av)
		{
			value = VariantUtils.CreateFrom(in field6652_A);
			return true;
		}
		if (name == Type711_b.field6816_aW)
		{
			value = VariantUtils.CreateFrom(in field6653_a);
			return true;
		}
		if (name == Type711_b.field6817_aw)
		{
			value = VariantUtils.CreateFrom(in field6654_a);
			return true;
		}
		if (name == Type711_b.field6818_aX)
		{
			value = VariantUtils.CreateFrom(in field6655_A);
			return true;
		}
		if (name == Type711_b.field6819_ax)
		{
			value = VariantUtils.CreateFrom(in field6656_R);
			return true;
		}
		if (name == Type711_b.field6820_aY)
		{
			value = VariantUtils.CreateFrom(in field6657_r);
			return true;
		}
		if (name == Type711_b.field6821_ay)
		{
			value = VariantUtils.CreateFrom(in field6658_S);
			return true;
		}
		if (name == Type711_b.field6822_aZ)
		{
			value = VariantUtils.CreateFrom(in field6659_s);
			return true;
		}
		if (name == Type711_b.field6823_az)
		{
			value = VariantUtils.CreateFrom(in field6660_T);
			return true;
		}
		if (name == Type711_b.field6824_BA)
		{
			value = VariantUtils.CreateFrom(in field6661_t);
			return true;
		}
		if (name == Type711_b.field6825_Ba)
		{
			value = VariantUtils.CreateFrom(in field6662_E);
			return true;
		}
		if (name == Type711_b.field6826_BB)
		{
			value = VariantUtils.CreateFrom(in field6663_d);
			return true;
		}
		if (name == Type711_b.field6827_Bb)
		{
			value = VariantUtils.CreateFrom(in field6664_E);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type711_b.field6741_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6742_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6743_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6744_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6745_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6746_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6747_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6748_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6749_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6720_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6721_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6722_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6723_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type711_b.field6750_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type711_b.field6751_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector3Array, Type711_b.field6752_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector3Array, Type711_b.field6753_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type711_b.field6754_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6755_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6756_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6757_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6758_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6759_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6760_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6761_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6762_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6763_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6724_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6764_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6765_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6766_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6767_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6768_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6769_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6770_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6771_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6772_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6773_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6725_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6726_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6727_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6728_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6774_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type711_b.field6775_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type711_b.field6776_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type711_b.field6777_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type711_b.field6778_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6779_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6780_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6781_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6782_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6783_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6784_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6785_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6786_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6787_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type711_b.field6788_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type711_b.field6789_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type711_b.field6790_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6791_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6792_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6793_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6794_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type711_b.field6795_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6796_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6797_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6798_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6799_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6800_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6801_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6802_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6803_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6804_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6805_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6806_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6807_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6808_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6809_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6810_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6811_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6812_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6813_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6814_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6815_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type711_b.field6816_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type711_b.field6817_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type711_b.field6818_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6819_ax, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6820_aY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6821_ay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6822_aZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6823_az, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6824_BA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6825_Ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6826_BB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6827_Bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type711_b.field6729_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6730_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6731_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6732_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6733_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type711_b.field6734_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type711_b.field6735_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6736_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type711_b.field6737_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type711_b.field6738_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type711_b.field6739_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type711_b.field6740_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type711_b.field6741_k, Variant.From(in field6568_A));
		P_0.AddProperty(Type711_b.field6742_L, Variant.From(in field6569_A));
		P_0.AddProperty(Type711_b.field6743_l, Variant.From(in field6570_A));
		P_0.AddProperty(Type711_b.field6744_M, Variant.From(in field6571_A));
		P_0.AddProperty(Type711_b.field6745_m, Variant.From(in field6572_a));
		P_0.AddProperty(Type711_b.field6746_N, Variant.From(in field6573_B));
		P_0.AddProperty(Type711_b.field6747_n, Variant.From(in field6574_b));
		P_0.AddProperty(Type711_b.field6748_O, Variant.From(in field6575_A));
		P_0.AddProperty(Type711_b.field6749_o, Variant.From(in field6576_A));
		P_0.AddProperty(Type711_b.field6750_P, Variant.From(in field6581_A));
		P_0.AddProperty(Type711_b.field6751_p, Variant.From(in field6582_a));
		P_0.AddProperty(Type711_b.field6752_Q, Variant.From(in field6585_A));
		P_0.AddProperty(Type711_b.field6753_q, Variant.From(in field6586_a));
		StringName field6754_R = Type711_b.field6754_R;
		GodotObject[] array = field6587_A;
		P_0.AddProperty(field6754_R, Variant.CreateFrom(array));
		P_0.AddProperty(Type711_b.field6755_r, Variant.From(in field6588_c));
		P_0.AddProperty(Type711_b.field6756_S, Variant.From(in field6589_D));
		P_0.AddProperty(Type711_b.field6757_s, Variant.From(in field6590_d));
		P_0.AddProperty(Type711_b.field6758_T, Variant.From(in field6591_E));
		P_0.AddProperty(Type711_b.field6759_t, Variant.From(in field6592_e));
		P_0.AddProperty(Type711_b.field6760_U, Variant.From(in field6593_F));
		P_0.AddProperty(Type711_b.field6761_u, Variant.From(in field6594_f));
		P_0.AddProperty(Type711_b.field6762_V, Variant.From(in field6595_G));
		P_0.AddProperty(Type711_b.field6763_v, Variant.From(in field6596_a));
		P_0.AddProperty(Type711_b.field6764_W, Variant.From(in field6597_g));
		P_0.AddProperty(Type711_b.field6765_w, Variant.From(in field6598_H));
		P_0.AddProperty(Type711_b.field6766_X, Variant.From(in field6599_h));
		P_0.AddProperty(Type711_b.field6767_x, Variant.From(in field6600_I));
		P_0.AddProperty(Type711_b.field6768_Y, Variant.From(in field6601_i));
		P_0.AddProperty(Type711_b.field6769_y, Variant.From(in field6602_B));
		P_0.AddProperty(Type711_b.field6770_Z, Variant.From(in field6603_b));
		P_0.AddProperty(Type711_b.field6771_z, Variant.From(in field6604_A));
		P_0.AddProperty(Type711_b.field6772_aA, Variant.From(in field6605_A));
		P_0.AddProperty(Type711_b.field6773_aa, Variant.From(in field6606_A));
		P_0.AddProperty(Type711_b.field6774_aB, Variant.From(in field6609_A));
		StringName field6775_ab = Type711_b.field6775_ab;
		array = field6611_A;
		P_0.AddProperty(field6775_ab, Variant.CreateFrom(array));
		StringName field6776_aC = Type711_b.field6776_aC;
		array = field6612_A;
		P_0.AddProperty(field6776_aC, Variant.CreateFrom(array));
		StringName field6777_ac = Type711_b.field6777_ac;
		array = field6613_a;
		P_0.AddProperty(field6777_ac, Variant.CreateFrom(array));
		StringName field6778_aD = Type711_b.field6778_aD;
		array = field6614_B;
		P_0.AddProperty(field6778_aD, Variant.CreateFrom(array));
		P_0.AddProperty(Type711_b.field6779_ad, Variant.From(in field6615_a));
		P_0.AddProperty(Type711_b.field6780_aE, Variant.From(in field6616_A));
		P_0.AddProperty(Type711_b.field6781_ae, Variant.From(in field6617_a));
		P_0.AddProperty(Type711_b.field6782_aF, Variant.From(in field6618_B));
		P_0.AddProperty(Type711_b.field6783_af, Variant.From(in field6619_b));
		P_0.AddProperty(Type711_b.field6784_aG, Variant.From(in field6620_a));
		P_0.AddProperty(Type711_b.field6785_ag, Variant.From(in field6621_B));
		P_0.AddProperty(Type711_b.field6786_aH, Variant.From(in field6622_A));
		P_0.AddProperty(Type711_b.field6787_ah, Variant.From(in field6623_A));
		P_0.AddProperty(Type711_b.field6788_aI, Variant.From(in field6625_A));
		P_0.AddProperty(Type711_b.field6789_ai, Variant.From(in field6626_a));
		P_0.AddProperty(Type711_b.field6790_aJ, Variant.From(in field6627_B));
		P_0.AddProperty(Type711_b.field6791_aj, Variant.From(in field6628_B));
		P_0.AddProperty(Type711_b.field6792_aK, Variant.From(in field6629_b));
		P_0.AddProperty(Type711_b.field6793_ak, Variant.From(in field6630_C));
		P_0.AddProperty(Type711_b.field6794_aL, Variant.From(in field6631_c));
		P_0.AddProperty(Type711_b.field6795_al, Variant.From(in field6632_A));
		P_0.AddProperty(Type711_b.field6796_aM, Variant.From(in field6633_K));
		P_0.AddProperty(Type711_b.field6797_am, Variant.From(in field6634_k));
		P_0.AddProperty(Type711_b.field6798_aN, Variant.From(in field6635_L));
		P_0.AddProperty(Type711_b.field6799_an, Variant.From(in field6636_l));
		P_0.AddProperty(Type711_b.field6800_aO, Variant.From(in field6637_M));
		P_0.AddProperty(Type711_b.field6801_ao, Variant.From(in field6638_m));
		P_0.AddProperty(Type711_b.field6802_aP, Variant.From(in field6639_N));
		P_0.AddProperty(Type711_b.field6803_ap, Variant.From(in field6640_n));
		P_0.AddProperty(Type711_b.field6804_aQ, Variant.From(in field6641_O));
		P_0.AddProperty(Type711_b.field6805_aq, Variant.From(in field6642_o));
		P_0.AddProperty(Type711_b.field6806_aR, Variant.From(in field6643_P));
		P_0.AddProperty(Type711_b.field6807_ar, Variant.From(in field6644_p));
		P_0.AddProperty(Type711_b.field6808_aS, Variant.From(in field6645_Q));
		P_0.AddProperty(Type711_b.field6809_as, Variant.From(in field6646_q));
		P_0.AddProperty(Type711_b.field6810_aT, Variant.From(in field6647_C));
		P_0.AddProperty(Type711_b.field6811_at, Variant.From(in field6648_c));
		P_0.AddProperty(Type711_b.field6812_aU, Variant.From(in field6649_D));
		P_0.AddProperty(Type711_b.field6813_au, Variant.From(in field6650_d));
		P_0.AddProperty(Type711_b.field6814_aV, Variant.From(in field6651_D));
		P_0.AddProperty(Type711_b.field6815_av, Variant.From(in field6652_A));
		P_0.AddProperty(Type711_b.field6816_aW, Variant.From(in field6653_a));
		P_0.AddProperty(Type711_b.field6817_aw, Variant.From(in field6654_a));
		P_0.AddProperty(Type711_b.field6818_aX, Variant.From(in field6655_A));
		P_0.AddProperty(Type711_b.field6819_ax, Variant.From(in field6656_R));
		P_0.AddProperty(Type711_b.field6820_aY, Variant.From(in field6657_r));
		P_0.AddProperty(Type711_b.field6821_ay, Variant.From(in field6658_S));
		P_0.AddProperty(Type711_b.field6822_aZ, Variant.From(in field6659_s));
		P_0.AddProperty(Type711_b.field6823_az, Variant.From(in field6660_T));
		P_0.AddProperty(Type711_b.field6824_BA, Variant.From(in field6661_t));
		P_0.AddProperty(Type711_b.field6825_Ba, Variant.From(in field6662_E));
		P_0.AddProperty(Type711_b.field6826_BB, Variant.From(in field6663_d));
		P_0.AddProperty(Type711_b.field6827_Bb, Variant.From(in field6664_E));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type711_b.field6741_k, out var value))
		{
			field6568_A = value.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6742_L, out var value2))
		{
			field6569_A = value2.As<Type86_g>();
		}
		if (P_0.TryGetProperty(Type711_b.field6743_l, out var value3))
		{
			field6570_A = value3.As<Type238_R>();
		}
		if (P_0.TryGetProperty(Type711_b.field6744_M, out var value4))
		{
			field6571_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6745_m, out var value5))
		{
			field6572_a = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6746_N, out var value6))
		{
			field6573_B = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6747_n, out var value7))
		{
			field6574_b = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6748_O, out var value8))
		{
			field6575_A = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6749_o, out var value9))
		{
			field6576_A = value9.As<Tween>();
		}
		if (P_0.TryGetProperty(Type711_b.field6750_P, out var value10))
		{
			field6581_A = value10.As<float[]>();
		}
		if (P_0.TryGetProperty(Type711_b.field6751_p, out var value11))
		{
			field6582_a = value11.As<float[]>();
		}
		if (P_0.TryGetProperty(Type711_b.field6752_Q, out var value12))
		{
			field6585_A = value12.As<Vector3[]>();
		}
		if (P_0.TryGetProperty(Type711_b.field6753_q, out var value13))
		{
			field6586_a = value13.As<Vector3[]>();
		}
		if (P_0.TryGetProperty(Type711_b.field6754_R, out var value14))
		{
			field6587_A = value14.AsGodotObjectArray<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6755_r, out var value15))
		{
			field6588_c = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6756_S, out var value16))
		{
			field6589_D = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6757_s, out var value17))
		{
			field6590_d = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6758_T, out var value18))
		{
			field6591_E = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6759_t, out var value19))
		{
			field6592_e = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6760_U, out var value20))
		{
			field6593_F = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6761_u, out var value21))
		{
			field6594_f = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6762_V, out var value22))
		{
			field6595_G = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6763_v, out var value23))
		{
			field6596_a = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6764_W, out var value24))
		{
			field6597_g = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6765_w, out var value25))
		{
			field6598_H = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6766_X, out var value26))
		{
			field6599_h = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6767_x, out var value27))
		{
			field6600_I = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6768_Y, out var value28))
		{
			field6601_i = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6769_y, out var value29))
		{
			field6602_B = value29.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6770_Z, out var value30))
		{
			field6603_b = value30.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6771_z, out var value31))
		{
			field6604_A = value31.As<CpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6772_aA, out var value32))
		{
			field6605_A = value32.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6773_aa, out var value33))
		{
			field6606_A = value33.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6774_aB, out var value34))
		{
			field6609_A = value34.As<SealStage>();
		}
		if (P_0.TryGetProperty(Type711_b.field6775_ab, out var value35))
		{
			field6611_A = value35.AsGodotObjectArray<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6776_aC, out var value36))
		{
			field6612_A = value36.AsGodotObjectArray<ArrayMesh>();
		}
		if (P_0.TryGetProperty(Type711_b.field6777_ac, out var value37))
		{
			field6613_a = value37.AsGodotObjectArray<ArrayMesh>();
		}
		if (P_0.TryGetProperty(Type711_b.field6778_aD, out var value38))
		{
			field6614_B = value38.AsGodotObjectArray<ArrayMesh>();
		}
		if (P_0.TryGetProperty(Type711_b.field6779_ad, out var value39))
		{
			field6615_a = value39.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6780_aE, out var value40))
		{
			field6616_A = value40.As<Material>();
		}
		if (P_0.TryGetProperty(Type711_b.field6781_ae, out var value41))
		{
			field6617_a = value41.As<Material>();
		}
		if (P_0.TryGetProperty(Type711_b.field6782_aF, out var value42))
		{
			field6618_B = value42.As<Material>();
		}
		if (P_0.TryGetProperty(Type711_b.field6783_af, out var value43))
		{
			field6619_b = value43.As<Material>();
		}
		if (P_0.TryGetProperty(Type711_b.field6784_aG, out var value44))
		{
			field6620_a = value44.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6785_ag, out var value45))
		{
			field6621_B = value45.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6786_aH, out var value46))
		{
			field6622_A = value46.As<Type210_P>();
		}
		if (P_0.TryGetProperty(Type711_b.field6787_ah, out var value47))
		{
			field6623_A = value47.As<Label>();
		}
		if (P_0.TryGetProperty(Type711_b.field6788_aI, out var value48))
		{
			field6625_A = value48.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6789_ai, out var value49))
		{
			field6626_a = value49.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6790_aJ, out var value50))
		{
			field6627_B = value50.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6791_aj, out var value51))
		{
			field6628_B = value51.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6792_aK, out var value52))
		{
			field6629_b = value52.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6793_ak, out var value53))
		{
			field6630_C = value53.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6794_aL, out var value54))
		{
			field6631_c = value54.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6795_al, out var value55))
		{
			field6632_A = value55.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type711_b.field6796_aM, out var value56))
		{
			field6633_K = value56.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6797_am, out var value57))
		{
			field6634_k = value57.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6798_aN, out var value58))
		{
			field6635_L = value58.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6799_an, out var value59))
		{
			field6636_l = value59.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6800_aO, out var value60))
		{
			field6637_M = value60.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6801_ao, out var value61))
		{
			field6638_m = value61.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6802_aP, out var value62))
		{
			field6639_N = value62.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6803_ap, out var value63))
		{
			field6640_n = value63.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6804_aQ, out var value64))
		{
			field6641_O = value64.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6805_aq, out var value65))
		{
			field6642_o = value65.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6806_aR, out var value66))
		{
			field6643_P = value66.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6807_ar, out var value67))
		{
			field6644_p = value67.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6808_aS, out var value68))
		{
			field6645_Q = value68.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6809_as, out var value69))
		{
			field6646_q = value69.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6810_aT, out var value70))
		{
			field6647_C = value70.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6811_at, out var value71))
		{
			field6648_c = value71.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6812_aU, out var value72))
		{
			field6649_D = value72.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6813_au, out var value73))
		{
			field6650_d = value73.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6814_aV, out var value74))
		{
			field6651_D = value74.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6815_av, out var value75))
		{
			field6652_A = value75.As<Type243_r>();
		}
		if (P_0.TryGetProperty(Type711_b.field6816_aW, out var value76))
		{
			field6653_a = value76.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type711_b.field6817_aw, out var value77))
		{
			field6654_a = value77.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type711_b.field6818_aX, out var value78))
		{
			field6655_A = value78.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type711_b.field6819_ax, out var value79))
		{
			field6656_R = value79.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6820_aY, out var value80))
		{
			field6657_r = value80.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6821_ay, out var value81))
		{
			field6658_S = value81.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6822_aZ, out var value82))
		{
			field6659_s = value82.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6823_az, out var value83))
		{
			field6660_T = value83.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6824_BA, out var value84))
		{
			field6661_t = value84.As<float>();
		}
		if (P_0.TryGetProperty(Type711_b.field6825_Ba, out var value85))
		{
			field6662_E = value85.As<int>();
		}
		if (P_0.TryGetProperty(Type711_b.field6826_BB, out var value86))
		{
			field6663_d = value86.As<bool>();
		}
		if (P_0.TryGetProperty(Type711_b.field6827_Bb, out var value87))
		{
			field6664_E = value87.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method5481_i()
	{
		base.Ctx.Method663_A("device_pickup", -8f);
	}

	[CompilerGenerated]
	private Vector3 Method5482_J()
	{
		return PressPoint + Vector3.Up * 0.002f;
	}

	[CompilerGenerated]
	private Vector3 Method5483_j()
	{
		return PressPoint + Vector3.Up * 0.002f;
	}
}
