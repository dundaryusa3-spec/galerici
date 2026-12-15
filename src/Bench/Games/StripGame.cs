using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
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

[Type730_o(StepKind.Strip)]
[ScriptPath("res://src/Bench/Games/StripGame.cs")]
public class StripGame : MiniGame
{
	public enum Stage
	{
		Pick,
		Cut,
		Strip,
		Fit,
		Done
	}

	public enum Outcome
	{
		None,
		StillBurnt,
		CutDone,
		Weak,
		Clean,
		Torn
	}

	public enum Fail
	{
		None,
		Slow,
		Short
	}

	public sealed class Type666_b
	{
		public int field5996_A;

		public string field5997_A;

		public Color field5998_A;

		public float field5999_A;

		public float field6000_a = -1f;

		public float field6001_B;

		public float field6002_b;

		public bool field6003_A;

		public bool field6004_a;

		public bool field6005_B;

		public int field6006_a;

		public float field6007_C;

		internal float field6008_c;

		internal MeshInstance3D field6009_A;

		internal MeshInstance3D field6010_a;

		internal MeshInstance3D field6011_B;

		internal readonly List<MeshInstance3D> field6012_A = new List<MeshInstance3D>();
	}

	private sealed class Type667_C
	{
		public MeshInstance3D field6013_A;

		public Vector3 field6014_A;

		public Vector3 field6015_a;

		public Vector3 field6016_B;

		public float field6017_A;

		public float field6018_a;

		public float field6019_B;
	}

	public enum Jerked
	{
		None,
		Weak,
		Clean,
		Slanted,
		TooHard
	}

	public sealed class Type669_D
	{
		public enum Phase
		{
			Hover,
			Hold,
			Pull,
			Busy,
			Event
		}

		public sealed class Type671_a
		{
			public int field6047_A;

			public long field6048_A;

			public long field6049_a;

			public long field6050_B;

			public long field6051_b;

			public long field6052_C;

			public long field6053_c;

			public long field6054_D;

			public long field6055_d;
		}

		public readonly struct Type672_B : IEquatable<Type672_B>
		{
			[CompilerGenerated]
			private readonly string field6056_A;

			[CompilerGenerated]
			private readonly long field6057_A;

			[CompilerGenerated]
			private readonly double field6058_A;

			[CompilerGenerated]
			private readonly string field6059_a;

			public string What
			{
				[CompilerGenerated]
				get
				{
					return field6056_A;
				}
				[CompilerGenerated]
				init
				{
					field6056_A = value;
				}
			}

			public long At
			{
				[CompilerGenerated]
				get
				{
					return field6057_A;
				}
				[CompilerGenerated]
				init
				{
					field6057_A = value;
				}
			}

			public double Ms
			{
				[CompilerGenerated]
				get
				{
					return field6058_A;
				}
				[CompilerGenerated]
				init
				{
					field6058_A = value;
				}
			}

			public string Parts
			{
				[CompilerGenerated]
				get
				{
					return field6059_a;
				}
				[CompilerGenerated]
				init
				{
					field6059_a = value;
				}
			}

			public Type672_B(string P_0, long P_1, double P_2, string P_3)
			{
				field6056_A = P_0;
				field6057_A = P_1;
				field6058_A = P_2;
				field6059_a = P_3;
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Event");
				stringBuilder.Append(" { ");
				if (Method5105_A(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			private bool Method5105_A(StringBuilder P_0)
			{
				P_0.Append("What = ");
				P_0.Append((object?)What);
				P_0.Append(", At = ");
				P_0.Append(At.ToString());
				P_0.Append(", Ms = ");
				P_0.Append(Ms.ToString());
				P_0.Append(", Parts = ");
				P_0.Append((object?)Parts);
				return true;
			}

			[CompilerGenerated]
			public static bool operator !=(Type672_B P_0, Type672_B P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(Type672_B P_0, Type672_B P_1)
			{
				return P_0.Equals(P_1);
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return ((EqualityComparer<string>.Default.GetHashCode(field6056_A) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(field6057_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(field6058_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field6059_a);
			}

			[CompilerGenerated]
			public override bool Equals(object P_0)
			{
				if (P_0 is Type672_B)
				{
					return Equals((Type672_B)P_0);
				}
				return false;
			}

			[CompilerGenerated]
			public bool Equals(Type672_B P_0)
			{
				if (EqualityComparer<string>.Default.Equals(field6056_A, P_0.field6056_A) && EqualityComparer<long>.Default.Equals(field6057_A, P_0.field6057_A) && EqualityComparer<double>.Default.Equals(field6058_A, P_0.field6058_A))
				{
					return EqualityComparer<string>.Default.Equals(field6059_a, P_0.field6059_a);
				}
				return false;
			}

			[CompilerGenerated]
			public void Method5111_A(out string P_0, out long P_1, out double P_2, out string P_3)
			{
				P_0 = What;
				P_1 = At;
				P_2 = Ms;
				P_3 = Parts;
			}
		}

		public readonly Type671_a[] field6026_A = new Type671_a[5]
		{
			new Type671_a(),
			new Type671_a(),
			new Type671_a(),
			new Type671_a(),
			new Type671_a()
		};

		public readonly List<Type672_B> field6027_A = new List<Type672_B>();

		public int field6028_A;

		public long field6029_A;

		public long field6030_a;

		public long field6031_B;

		public long field6032_b;

		public readonly long[] field6033_A = new long[3];

		public Phase field6034_A = Phase.Busy;

		internal long field6035_C;

		internal long field6036_c;

		private string field6037_A;

		private long field6038_D;

		private long field6039_d;

		private readonly StringBuilder field6040_A = new StringBuilder();

		private static string Method5087_A(long P_0)
		{
			return ((double)P_0 * 1000.0 / (double)Stopwatch.Frequency).ToString("0.00", CultureInfo.InvariantCulture);
		}

		internal void Method5088_A(long P_0, long P_1)
		{
			if (field6028_A < field6033_A.Length)
			{
				field6033_A[field6028_A] = P_0;
			}
			field6028_A++;
			field6029_A += P_0;
			field6030_a = Math.Max(field6030_a, P_0);
			field6031_B += P_1;
			field6032_b = Math.Max(field6032_b, P_1);
		}

		internal void Method5089_A(Phase P_0, long P_1, long P_2)
		{
			field6034_A = P_0;
			Type671_a obj = field6026_A[(int)P_0];
			obj.field6047_A++;
			obj.field6048_A += P_1;
			obj.field6049_a = Math.Max(obj.field6049_a, P_1);
			obj.field6050_B += field6035_C;
			obj.field6051_b = Math.Max(obj.field6051_b, field6035_C);
			obj.field6052_C += P_2;
			obj.field6053_c = Math.Max(obj.field6053_c, P_2);
			obj.field6054_D += field6036_c;
			obj.field6055_d = Math.Max(obj.field6055_d, field6036_c);
		}

		internal void Method5090_A(string P_0)
		{
			field6037_A = P_0;
			field6040_A.Clear();
			field6038_D = (field6039_d = Stopwatch.GetTimestamp());
		}

		internal void Method5091_a(string P_0)
		{
			if (field6037_A != null)
			{
				long timestamp = Stopwatch.GetTimestamp();
				if (field6040_A.Length > 0)
				{
					field6040_A.Append(", ");
				}
				field6040_A.Append(P_0).Append(' ').Append(Method5087_A(timestamp - field6039_d));
				field6039_d = timestamp;
			}
		}

		internal void Method5092_B(string P_0 = null)
		{
			if (field6037_A != null)
			{
				long timestamp = Stopwatch.GetTimestamp();
				if (timestamp - field6039_d > 0 && field6040_A.Length > 0)
				{
					field6040_A.Append(", rest ").Append(Method5087_A(timestamp - field6039_d));
				}
				field6027_A.Add(new Type672_B(P_0 ?? field6037_A, field6038_D, (double)(timestamp - field6038_D) * 1000.0 / (double)Stopwatch.Frequency, field6040_A.ToString()));
				field6037_A = null;
			}
		}
	}

	public class Type673_d : Type733_A
	{
		public static readonly StringName field6060_A = "DefaultClock";

		public static readonly StringName field6061_a = "RootWorld";

		public static readonly StringName field6062_B = "TipWorld";

		public static readonly StringName field6063_b = "MarkWorld";

		public static readonly StringName field6064_C = "BiteWorld";

		public static readonly StringName field6065_c = "WireDir";

		public static readonly StringName field6066_D = "WirePpm";

		public static readonly StringName field6067_d = "Begin";

		public static readonly StringName field6068_E = "TryPick";

		public static readonly StringName field6069_e = "B";

		public static readonly StringName field6070_F = "W";

		public static readonly StringName field6071_f = "DzOf";

		public static readonly StringName field6072_G = "BringJig";

		public static readonly StringName field6073_g = "Rod";

		public static readonly StringName field6074_H = "Lay";

		public static readonly StringName field6075_h = "BuildMatPlaceholder";

		public static readonly StringName field6076_I = "BuildPliersPlaceholder";

		public static readonly StringName field6077_i = "BuildCable";

		public static readonly StringName field6078_J = "LayCable";

		public static readonly StringName field6079_j = "LayWires";

		public static readonly StringName field6080_K = "Stretch";

		public static readonly StringName field6081_k = "Fling";

		public static readonly StringName field6082_L = "UpdateChips";

		public static readonly StringName field6083_l = "ShowCutTip";

		public static readonly StringName field6084_M = "CableU";

		public static readonly StringName field6085_m = "SegmentGap";

		public static readonly StringName field6086_N = "GrabGap";

		public static readonly StringName field6087_n = "PressCut";

		public static readonly StringName field6088_O = "UpdateCut";

		public static readonly StringName field6089_o = "ReleaseCut";

		public static readonly StringName field6090_P = "CutAt";

		public static readonly StringName field6091_p = "UpdateTrim";

		public static readonly StringName field6092_Q = "StartWire";

		public static readonly StringName field6093_q = "ShowStripTip";

		public static readonly StringName field6094_R = "MmAt";

		public static readonly StringName field6095_r = "PressStrip";

		public static readonly StringName field6096_S = "Velocity";

		public static readonly StringName field6097_s = "BackSpeed";

		public static readonly StringName field6098_T = "PeakNow";

		public static readonly StringName field6099_t = "Sample";

		public static readonly StringName field6100_U = "UpdateStrip";

		public static readonly StringName field6101_u = "Rest";

		public static readonly StringName field6102_V = "BeginPull";

		public static readonly StringName field6103_v = "ReleaseStrip";

		public static readonly StringName field6104_W = "PullPeak";

		public static readonly StringName field6105_w = "Resolve";

		public static readonly StringName field6106_X = "Judge";

		public static readonly StringName field6107_x = "SegmentFromLine";

		public static readonly StringName field6108_Y = "SolveBites";

		public static readonly StringName field6109_y = "SnapLook";

		public static readonly StringName field6110_Z = "JerkLook";

		public static readonly StringName field6111_z = "Animate";

		public static readonly StringName field6112_aA = "BeginFit";

		public static readonly StringName field6113_aa = "UpdateFit";

		public static readonly StringName field6114_aB = "Complain";

		public static readonly StringName field6115_ab = "FlickPoints";

		public static readonly StringName field6116_aC = "FlickSpeed";

		public static readonly StringName field6117_ac = "FlickSeconds";

		public static readonly StringName field6118_aD = "CutPoint";

		public static readonly StringName field6119_ad = "CablePoint";

		public static readonly StringName field6120_aE = "OnInput";

		public static readonly StringName field6121_ae = "Tick";

		public static readonly StringName field6122_aF = "Advance";

		public static readonly StringName field6123_af = "End";
	}

	public class Type674_E : Type734_a
	{
		public static readonly StringName field6124_A = "StallTravel";

		public static readonly StringName field6125_a = "State";

		public static readonly StringName field6126_B = "WireCount";

		public static readonly StringName field6127_b = "WireIndex";

		public static readonly StringName field6128_C = "Mixed";

		public static readonly StringName field6129_c = "Snap";

		public static readonly StringName field6130_D = "ToolLevel";

		public static readonly StringName field6131_d = "MinFlickSpeed";

		public static readonly StringName field6132_E = "MaxFlickSpeed";

		public static readonly StringName field6133_e = "AimSpeed";

		public static readonly StringName field6134_F = "AnySpeed";

		public static readonly StringName field6135_f = "RescueAfter";

		public static readonly StringName field6136_G = "NeedSpeed";

		public static readonly StringName field6137_g = "TearSpeed";

		public static readonly StringName field6138_H = "FullPullStrips";

		public static readonly StringName field6139_h = "SlantTolerance";

		public static readonly StringName field6140_I = "ToleranceMm";

		public static readonly StringName field6141_i = "CutTolerance";

		public static readonly StringName field6142_J = "JigReady";

		public static readonly StringName field6143_j = "Busy";

		public static readonly StringName field6144_K = "Holding";

		public static readonly StringName field6145_k = "Pulling";

		public static readonly StringName field6146_L = "CutTried";

		public static readonly StringName field6147_l = "Flicked";

		public static readonly StringName field6148_M = "Last";

		public static readonly StringName field6149_m = "LastFail";

		public static readonly StringName field6150_N = "BurntCuts";

		public static readonly StringName field6151_n = "WeakJerks";

		public static readonly StringName field6152_O = "TornWires";

		public static readonly StringName field6153_o = "CutScore";

		public static readonly StringName field6154_P = "LastSpeed";

		public static readonly StringName field6155_p = "LastSlant";

		public static readonly StringName field6156_Q = "ArcTime";

		public static readonly StringName field6157_q = "PeakSpeed";

		public static readonly StringName field6158_R = "LiveSpeed";

		public static readonly StringName field6159_r = "ArcShown";

		public static readonly StringName field6160_S = "ArcNamed";

		public static readonly StringName field6161_s = "ArcSpeed";

		public static readonly StringName field6162_T = "Tug";

		public static readonly StringName field6163_t = "PullTravel";

		public static readonly StringName field6164_U = "BiteMm";

		public static readonly StringName field6165_u = "DamageMm";

		public static readonly StringName field6166_V = "Overlay";

		public static readonly StringName field6167_v = "BurntCord";

		public static readonly StringName field6168_W = "JigBench";

		public static readonly StringName field6169_w = "Zoom";

		public static readonly StringName field6170_X = "Lift";

		public static readonly StringName field6171_x = "Work";

		public static readonly StringName field6172_Y = "CableOutWorld";

		public static readonly StringName field6173_y = "CableEndWorld";

		public static readonly StringName field6174_Z = "DamageStartWorld";

		public static readonly StringName field6175_z = "CutLineWorld";

		public static readonly StringName field6176_aA = "CutLineScreen";

		public static readonly StringName field6177_aa = "PliersWorld";

		public static readonly StringName field6178_aB = "PliersScreen";

		public static readonly StringName field6179_ab = "CordPoint";

		public static readonly StringName field6180_aC = "Picking";

		public static readonly StringName field6181_ac = "PickRadius";

		public static readonly StringName field6182_aD = "MinCutU";

		public static readonly StringName field6183_ad = "GrabRadius";

		public static readonly StringName field6184_aE = "HasJaws";

		public static readonly StringName field6185_ae = "JawOpen";

		public static readonly StringName field6186_aF = "CableTouchDeg";

		public static readonly StringName field6187_af = "WireTouchDeg";

		public static readonly StringName field6188_aG = "WireHoverDeg";

		public static readonly StringName field6189_ag = "LastLunge";

		public static readonly StringName field6190_aH = "LastLungeSide";

		public static readonly StringName field6191_ah = "LastLungeUp";

		public static readonly StringName field6192_aI = "LastLungeJawDeg";

		public static readonly StringName field6193_ai = "LastJerk";

		public static readonly StringName field6194_aJ = "BackedOff";

		public static readonly StringName field6195_aj = "JawsStraddle";

		public static readonly StringName field6196_aK = "FlickArea";

		public static readonly StringName field6197_ak = "FlickEdgeGap";

		public static readonly StringName field6198_aL = "_good";

		public static readonly StringName field6199_al = "_bad";

		public static readonly StringName field6200_aM = "_jig";

		public static readonly StringName field6201_am = "_rig";

		public static readonly StringName field6202_aN = "_mark";

		public static readonly StringName field6203_an = "_pliers";

		public static readonly StringName field6204_aO = "_sheath";

		public static readonly StringName field6205_ao = "_tail";

		public static readonly StringName field6206_aP = "_brown";

		public static readonly StringName field6207_ap = "_scorch";

		public static readonly StringName field6208_aQ = "_overlay";

		public static readonly StringName field6209_aq = "_jx";

		public static readonly StringName field6210_aR = "_cy";

		public static readonly StringName field6211_ar = "_cz";

		public static readonly StringName field6212_aS = "_uOut";

		public static readonly StringName field6213_as = "_end";

		public static readonly StringName field6214_aT = "_damage";

		public static readonly StringName field6215_at = "_line";

		public static readonly StringName field6216_aU = "_sheathEnd";

		public static readonly StringName field6217_au = "_fan";

		public static readonly StringName field6218_aV = "_pliersU";

		public static readonly StringName field6219_av = "_biteMm";

		public static readonly StringName field6220_aW = "_timer";

		public static readonly StringName field6221_aw = "_nag";

		public static readonly StringName field6222_aX = "_busy";

		public static readonly StringName field6223_ax = "_arc";

		public static readonly StringName field6224_aY = "_peak";

		public static readonly StringName field6225_ay = "_par";

		public static readonly StringName field6226_aZ = "_final";

		public static readonly StringName field6227_az = "_slideFrom";

		public static readonly StringName field6228_BA = "_holdTime";

		public static readonly StringName field6229_Ba = "_trim";

		public static readonly StringName field6230_BB = "_fit";

		public static readonly StringName field6231_Bb = "_pullIndex";

		public static readonly StringName field6232_BC = "_hold";

		public static readonly StringName field6233_Bc = "_pull";

		public static readonly StringName field6234_BD = "_fastAt";

		public static readonly StringName field6235_Bd = "_pullFrom";

		public static readonly StringName field6236_BE = "_rest";

		public static readonly StringName field6237_Be = "_anchor";

		public static readonly StringName field6238_BF = "_pullStart";

		public static readonly StringName field6239_Bf = "_anchorAt";

		public static readonly StringName field6240_BG = "_movedAt";

		public static readonly StringName field6241_Bg = "_pullAt";

		public static readonly StringName field6242_BH = "_far";

		public static readonly StringName field6243_Bh = "_live";

		public static readonly StringName field6244_BI = "_arcSpeed";

		public static readonly StringName field6245_Bi = "_tug";

		public static readonly StringName field6246_BJ = "_tugMm";

		public static readonly StringName field6247_Bj = "_sleeve";

		public static readonly StringName field6248_BK = "_neck";

		public static readonly StringName field6249_Bk = "_jawDeg";

		public static readonly StringName field6250_BL = "_snap";

		public static readonly StringName field6251_Bl = "_snapRate";

		public static readonly StringName field6252_BM = "_shut";

		public static readonly StringName field6253_Bm = "_lunge";

		public static readonly StringName field6254_BN = "_slack";

		public static readonly StringName field6255_Bn = "_cutU";

		public static readonly StringName field6256_BO = "_watch";

		public static readonly StringName field6257_Bo = "_lungeJaw";

		public static readonly StringName field6258_BP = "_cableDeg";

		public static readonly StringName field6259_Bp = "_cableSide";

		public static readonly StringName field6260_BQ = "_wireDeg";

		public static readonly StringName field6261_Bq = "_wireSide";

		public static readonly StringName field6262_BR = "_right";

		public static readonly StringName field6263_Br = "_lungeOff";

		public static readonly StringName field6264_BS = "_tipAtBite";
	}

	public class Type675_e : Type735_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type677_f
	{
		public float field6270_A;

		public float field6271_a;
	}

	public const float field5837_A = 0.008f;

	public const float field5838_a = 0.09f;

	public const float field5839_B = 35f;

	public const float field5840_b = 0.0025714287f;

	public const float field5841_C = 0.016f;

	public const float field5842_c = 2f;

	public const float field5843_D = 26f;

	public const float field5844_d = 0.072f;

	public const float field5845_E = 0.09f;

	public const float field5846_e = 0.008f;

	public const float field5847_F = 110f;

	public const float field5848_f = 56f;

	public const float field5849_G = 16f;

	public const float field5850_g = 8f;

	public const float field5851_H = 32f;

	public const double field5852_A = 0.25;

	public const float field5853_h = 0.006f;

	public const float field5854_I = 0.12f;

	public const float field5855_i = 3300f;

	public const double field5856_a = 0.07;

	public const double field5857_B = 0.025;

	public const float field5858_J = 0.7f;

	public static Func<double> field5859_A = Method4896_b;

	[CompilerGenerated]
	private Stage field5860_A;

	[CompilerGenerated]
	private int field5861_A;

	[CompilerGenerated]
	private bool field5862_A;

	[CompilerGenerated]
	private bool field5863_a;

	[CompilerGenerated]
	private int field5864_a = 1;

	[CompilerGenerated]
	private float field5865_j;

	[CompilerGenerated]
	private float field5866_K;

	[CompilerGenerated]
	private bool field5867_B;

	[CompilerGenerated]
	private int field5868_B = 2;

	[CompilerGenerated]
	private float field5869_k;

	[CompilerGenerated]
	private float field5870_L;

	[CompilerGenerated]
	private float field5871_l;

	[CompilerGenerated]
	private bool field5872_b;

	[CompilerGenerated]
	private bool field5873_C;

	[CompilerGenerated]
	private bool field5874_c;

	[CompilerGenerated]
	private Outcome field5875_A;

	[CompilerGenerated]
	private Fail field5876_A;

	[CompilerGenerated]
	private int field5877_b;

	[CompilerGenerated]
	private int field5878_C;

	[CompilerGenerated]
	private float field5879_M;

	[CompilerGenerated]
	private float field5880_m;

	[CompilerGenerated]
	private float field5881_N;

	[CompilerGenerated]
	private Vector3 field5882_A;

	[CompilerGenerated]
	private float field5883_n = 1f;

	private readonly List<Type666_b> field5884_A = new List<Type666_b>();

	private readonly List<(double T, Vector2 P)> field5885_A = new List<(double, Vector2)>(128);

	private readonly List<Type667_C> field5886_A = new List<Type667_C>();

	private Node3D field5887_A;

	private Node3D field5888_a;

	private Node3D field5889_B;

	private Node3D field5890_b;

	private Node3D field5891_C;

	private Node3D field5892_c;

	private MeshInstance3D field5893_A;

	private MeshInstance3D field5894_a;

	private MeshInstance3D field5895_B;

	private MeshInstance3D field5896_b;

	private readonly List<MeshInstance3D> field5897_A = new List<MeshInstance3D>();

	private Type678_m field5898_A;

	private Type683_o field5899_A;

	private float field5900_O;

	private float field5901_o;

	private float field5902_P;

	private float field5903_p;

	private float field5904_Q;

	private float field5905_q;

	private float field5906_R;

	private float field5907_r;

	private float field5908_S = 1f;

	private float field5909_s;

	private float field5910_T;

	private float field5911_t;

	private float field5912_U;

	private float field5913_u;

	private float field5914_V;

	private float field5915_v;

	private float field5916_W;

	private float field5917_w = 0.6f;

	private float field5918_X;

	private float field5919_x;

	private int field5920_c = -1;

	private int field5921_D;

	private int field5922_d;

	private bool field5923_D;

	private bool field5924_d;

	private double field5925_b;

	private Vector2 field5926_A;

	private Vector2 field5927_a;

	private Vector2 field5928_B;

	private Vector2 field5929_b;

	private double field5930_C;

	private double field5931_c;

	private double field5932_D;

	private float field5933_Y;

	private float field5934_y;

	private float field5935_Z;

	private float field5936_z;

	private float field5937_aA;

	private MeshInstance3D field5938_C;

	private MeshInstance3D field5939_c;

	private float field5940_aa;

	private float field5941_aB;

	private float field5942_ab;

	private float field5943_aC;

	private float field5944_ac;

	private float field5945_aD;

	private float field5946_ad;

	private float field5947_aE;

	private float field5948_ae;

	private float field5949_aF;

	private float field5950_af;

	private float field5951_aG;

	private float field5952_ag;

	private Vector3 field5953_a = Vector3.Right;

	private Vector3 field5954_B;

	private Vector3 field5955_b;

	private static readonly Color field5956_A = new Color("#E6DFCF");

	private static readonly Color field5957_a = new Color("#9A7B5C");

	private static readonly Color field5958_B = new Color("#2B2521");

	private static readonly Color field5959_b = new Color("#D98B4A");

	private static readonly Color field5960_C = new Color("#2F7D52");

	public const float field5961_aH = 0.07f;

	public const float field5962_ah = 0.18f;

	public const float field5963_aI = 0.32f;

	public const float field5964_ai = 0.03f;

	public const float field5965_aJ = 0.027f;

	public const float field5966_aj = 0.0004f;

	public const float field5967_aK = 0.006f;

	public const float field5968_ak = 0.0345f;

	public const float field5969_aL = 0.0033f;

	public const float field5970_al = 0.024f;

	public const float field5971_aM = 0.007f;

	[CompilerGenerated]
	private float field5972_am;

	[CompilerGenerated]
	private float field5973_aN;

	[CompilerGenerated]
	private float field5974_an;

	[CompilerGenerated]
	private float field5975_aO;

	[CompilerGenerated]
	private Jerked field5976_A;

	[CompilerGenerated]
	private bool field5977_E;

	public static Type669_D field5978_A;

	public float StallTravel
	{
		get
		{
			if (!Mixed)
			{
				return 32f;
			}
			return 56f;
		}
	}

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field5860_A;
		}
		[CompilerGenerated]
		private set
		{
			field5860_A = value;
		}
	}

	public IReadOnlyList<Type666_b> Wires => field5884_A;

	public int WireCount => field5884_A.Count;

	public int WireIndex
	{
		[CompilerGenerated]
		get
		{
			return field5861_A;
		}
		[CompilerGenerated]
		private set
		{
			field5861_A = value;
		}
	}

	public Type666_b Current
	{
		get
		{
			if (WireIndex < 0 || WireIndex >= field5884_A.Count)
			{
				return null;
			}
			return field5884_A[WireIndex];
		}
	}

	public bool Mixed
	{
		[CompilerGenerated]
		get
		{
			return field5862_A;
		}
		[CompilerGenerated]
		private set
		{
			field5862_A = value;
		}
	}

	public bool Snap
	{
		[CompilerGenerated]
		get
		{
			return field5863_a;
		}
		[CompilerGenerated]
		private set
		{
			field5863_a = value;
		}
	}

	public int ToolLevel
	{
		[CompilerGenerated]
		get
		{
			return field5864_a;
		}
		[CompilerGenerated]
		private set
		{
			field5864_a = value;
		}
	}

	public float MinFlickSpeed
	{
		[CompilerGenerated]
		get
		{
			return field5865_j;
		}
		[CompilerGenerated]
		private set
		{
			field5865_j = value;
		}
	}

	public float MaxFlickSpeed
	{
		[CompilerGenerated]
		get
		{
			return field5866_K;
		}
		[CompilerGenerated]
		private set
		{
			field5866_K = value;
		}
	}

	public float AimSpeed => MinFlickSpeed * 0.4f;

	public bool AnySpeed
	{
		[CompilerGenerated]
		get
		{
			return field5867_B;
		}
		[CompilerGenerated]
		private set
		{
			field5867_B = value;
		}
	}

	public int RescueAfter
	{
		[CompilerGenerated]
		get
		{
			return field5868_B;
		}
		[CompilerGenerated]
		private set
		{
			field5868_B = value;
		}
	}

	public float NeedSpeed
	{
		get
		{
			Type666_b current = Current;
			if (current == null || !current.field6005_B)
			{
				return MinFlickSpeed;
			}
			return MinFlickSpeed * 0.5f;
		}
	}

	public float TearSpeed
	{
		get
		{
			Type666_b current = Current;
			if (current == null || !current.field6005_B)
			{
				return MaxFlickSpeed;
			}
			return 0f;
		}
	}

	public bool FullPullStrips
	{
		get
		{
			if (!AnySpeed)
			{
				return Current?.field6005_B ?? false;
			}
			return true;
		}
	}

	public float SlantTolerance
	{
		[CompilerGenerated]
		get
		{
			return field5869_k;
		}
		[CompilerGenerated]
		private set
		{
			field5869_k = value;
		}
	}

	public float ToleranceMm
	{
		[CompilerGenerated]
		get
		{
			return field5870_L;
		}
		[CompilerGenerated]
		private set
		{
			field5870_L = value;
		}
	}

	public float CutTolerance
	{
		[CompilerGenerated]
		get
		{
			return field5871_l;
		}
		[CompilerGenerated]
		private set
		{
			field5871_l = value;
		}
	}

	public bool JigReady
	{
		[CompilerGenerated]
		get
		{
			return field5872_b;
		}
		[CompilerGenerated]
		private set
		{
			field5872_b = value;
		}
	}

	public bool Busy
	{
		get
		{
			if (!(field5913_u > 0f))
			{
				return field5920_c >= 0;
			}
			return true;
		}
	}

	public bool Holding => field5923_D;

	public bool Pulling => field5924_d;

	public bool CutTried
	{
		[CompilerGenerated]
		get
		{
			return field5873_C;
		}
		[CompilerGenerated]
		private set
		{
			field5873_C = value;
		}
	}

	public bool Flicked
	{
		[CompilerGenerated]
		get
		{
			return field5874_c;
		}
		[CompilerGenerated]
		private set
		{
			field5874_c = value;
		}
	}

	public Outcome Last
	{
		[CompilerGenerated]
		get
		{
			return field5875_A;
		}
		[CompilerGenerated]
		private set
		{
			field5875_A = value;
		}
	}

	public Fail LastFail
	{
		[CompilerGenerated]
		get
		{
			return field5876_A;
		}
		[CompilerGenerated]
		private set
		{
			field5876_A = value;
		}
	}

	public int BurntCuts
	{
		[CompilerGenerated]
		get
		{
			return field5877_b;
		}
		[CompilerGenerated]
		private set
		{
			field5877_b = value;
		}
	}

	public int WeakJerks
	{
		[CompilerGenerated]
		get
		{
			return field5878_C;
		}
		[CompilerGenerated]
		private set
		{
			field5878_C = value;
		}
	}

	public int TornWires => field5884_A.Count((Type666_b P_0) => P_0.field6004_a);

	public float CutScore
	{
		[CompilerGenerated]
		get
		{
			return field5879_M;
		}
		[CompilerGenerated]
		private set
		{
			field5879_M = value;
		}
	}

	public IReadOnlyList<float> WireScores => (from P_0 in field5884_A
		where P_0.field6003_A
		select P_0.field6007_C).ToList();

	public float LastSpeed
	{
		[CompilerGenerated]
		get
		{
			return field5880_m;
		}
		[CompilerGenerated]
		private set
		{
			field5880_m = value;
		}
	}

	public float LastSlant
	{
		[CompilerGenerated]
		get
		{
			return field5881_N;
		}
		[CompilerGenerated]
		private set
		{
			field5881_N = value;
		}
	}

	public float ArcTime => field5914_V;

	public float PeakSpeed => field5915_v;

	public float LiveSpeed
	{
		get
		{
			if (!field5923_D)
			{
				return 0f;
			}
			return field5934_y;
		}
	}

	public bool ArcShown
	{
		get
		{
			if (State == Stage.Strip)
			{
				if (!field5923_D && !(field5914_V > 0f))
				{
					return ArcNamed;
				}
				return true;
			}
			return false;
		}
	}

	public bool ArcNamed
	{
		get
		{
			if (State == Stage.Strip)
			{
				Type666_b current = Current;
				if (current != null && !current.field6003_A)
				{
					if (current.field6006_a <= 0)
					{
						Type683_o type683_o = field5899_A;
						if (type683_o != null)
						{
							return type683_o.At == Type683_o.Step.Strip;
						}
						return false;
					}
					return true;
				}
			}
			return false;
		}
	}

	public float ArcSpeed
	{
		get
		{
			if (!field5923_D)
			{
				if (!(field5914_V > 0f))
				{
					Type666_b current = Current;
					if (current == null || current.field6003_A || current.field6006_a <= 0)
					{
						return 0f;
					}
				}
				return field5935_Z;
			}
			if (!field5924_d || !FullPullStrips)
			{
				return field5934_y;
			}
			return Mathf.Max(field5934_y, NeedSpeed * Mathf.Clamp(PullTravel / 110f, 0f, 1f));
		}
	}

	public float Tug => field5936_z;

	public float PullTravel
	{
		get
		{
			if (!field5924_d)
			{
				return 0f;
			}
			return Mathf.Max(0f, (Work - field5926_A).Dot(Method4983_b(WireIndex)));
		}
	}

	public float BiteMm => field5910_T;

	public float DamageMm => field5905_q / 0.0025714287f;

	public Type683_o Guide => field5899_A;

	public Type678_m Overlay => field5898_A;

	public Node3D BurntCord => field5888_a;

	public Vector3 JigBench
	{
		[CompilerGenerated]
		get
		{
			return field5882_A;
		}
		[CompilerGenerated]
		private set
		{
			field5882_A = value;
		}
	}

	public float Zoom
	{
		[CompilerGenerated]
		get
		{
			return field5883_n;
		}
		[CompilerGenerated]
		private set
		{
			field5883_n = value;
		}
	}

	public Vector2 Lift => base.Ctx?.PointerLift ?? Vector2.Zero;

	public Vector2 Work => base.Ctx.MouseScreen + base.Ctx.PointerLift;

	public Vector3 CableOutWorld => Method4991_a(field5903_p);

	public Vector3 CableEndWorld => Method4991_a(field5904_Q);

	public Vector3 DamageStartWorld => Method4991_a(field5904_Q - field5905_q);

	public Vector3 CutLineWorld => Method4991_a(field5906_R);

	public Vector2 CutLineScreen => base.Ctx.Method638_B(CutLineWorld);

	public Vector3 PliersWorld
	{
		get
		{
			if (State != Stage.Strip || Current == null)
			{
				return Method4991_a(field5909_s);
			}
			return Method4982_A(WireIndex, field5910_T);
		}
	}

	public Vector2 PliersScreen => base.Ctx.Method638_B(PliersWorld);

	public Vector3 CordPoint
	{
		get
		{
			if (field5888_a == null || !GodotObject.IsInstanceValid(field5888_a))
			{
				return base.Ctx.Method630_B("device");
			}
			return base.Ctx.Method643_A(field5888_a);
		}
	}

	public bool Picking
	{
		get
		{
			if (State == Stage.Pick && field5888_a != null)
			{
				return field5911_t <= 0f;
			}
			return false;
		}
	}

	private float PickRadius
	{
		get
		{
			Aabb aabb = base.Ctx.Method645_B(field5888_a);
			return Mathf.Clamp(0.5f * Mathf.Max(aabb.Size.X, aabb.Size.Z) * base.Ctx.Method640_C(CordPoint), 64f, 150f);
		}
	}

	private float MinCutU => field5903_p + 0.035f;

	public float GrabRadius => Mathf.Max(84f, Type976_p.IsMobile ? (Type1419_p.FingerSize * 1.2f) : 0f);

	public bool HasJaws => (base.Ctx?.Hands?.Right)?.HasJaws ?? false;

	public float JawOpen
	{
		get
		{
			if (!HasJaws)
			{
				return 0f;
			}
			return base.Ctx.Hands.Right.JawDeg / 22f;
		}
	}

	public float CableTouchDeg => field5949_aF;

	public float WireTouchDeg => field5951_aG;

	public float WireHoverDeg => Mathf.Min(22f, field5951_aG + 5.5f);

	public float LastLunge
	{
		[CompilerGenerated]
		get
		{
			return field5972_am;
		}
		[CompilerGenerated]
		private set
		{
			field5972_am = value;
		}
	}

	public float LastLungeSide
	{
		[CompilerGenerated]
		get
		{
			return field5973_aN;
		}
		[CompilerGenerated]
		private set
		{
			field5973_aN = value;
		}
	}

	public float LastLungeUp
	{
		[CompilerGenerated]
		get
		{
			return field5974_an;
		}
		[CompilerGenerated]
		private set
		{
			field5974_an = value;
		}
	}

	public float LastLungeJawDeg
	{
		[CompilerGenerated]
		get
		{
			return field5975_aO;
		}
		[CompilerGenerated]
		private set
		{
			field5975_aO = value;
		}
	}

	public Jerked LastJerk
	{
		[CompilerGenerated]
		get
		{
			return field5976_A;
		}
		[CompilerGenerated]
		private set
		{
			field5976_A = value;
		}
	}

	public bool BackedOff
	{
		[CompilerGenerated]
		get
		{
			return field5977_E;
		}
		[CompilerGenerated]
		private set
		{
			field5977_E = value;
		}
	}

	public bool JawsStraddle
	{
		get
		{
			if (!HasJaws || !JigReady)
			{
				return false;
			}
			Method5051_A(out var vector, out var vector2, out var vector3, out var vector4, out var vector5, out var _);
			Vector3 vector6 = Method5050_A(vector, vector2, vector5, field5953_a);
			Vector3 vector7 = Method5050_A(vector3, vector4, vector5, field5953_a);
			if (vector6.LengthSquared() < 1E-12f || vector7.LengthSquared() < 1E-12f)
			{
				return false;
			}
			return vector6.Normalized().Dot(vector7.Normalized()) < -0.5f;
		}
	}

	public Rect2 FlickArea
	{
		get
		{
			if (!JigReady)
			{
				return default(Rect2);
			}
			Rect2 result = new Rect2(base.Ctx.Method638_B(Method4982_A(0, 26f)), Vector2.Zero).Expand(base.Ctx.Method638_B(Method4982_A(0, 26f)) - Lift);
			for (int i = 0; i < field5884_A.Count; i++)
			{
				Vector2 vector = base.Ctx.Method638_B(Method4982_A(i, field5884_A[i].field5999_A));
				Vector2 vector2 = vector + Method4983_b(i) * 134f;
				result = result.Expand(vector).Expand(vector2).Expand(vector - Lift)
					.Expand(vector2 - Lift);
			}
			return result;
		}
	}

	public float FlickEdgeGap
	{
		get
		{
			Vector2 size = base.Ctx.Scene.GetViewport().GetVisibleRect().Size;
			Rect2 flickArea = FlickArea;
			return Mathf.Min(Mathf.Min(flickArea.Position.X, size.X - flickArea.End.X) - Type976_p.SafeSide, Mathf.Min(flickArea.Position.Y - Type976_p.SafeTop, size.Y - flickArea.End.Y - Type976_p.SafeBottom));
		}
	}

	public static double Method4896_b()
	{
		return (double)Time.GetTicksUsec() / 1000000.0;
	}

	public Vector3 Method4979_A(int P_0)
	{
		return Method4991_a(-0.002000006f, Method4992_c(P_0));
	}

	public Vector3 Method4980_a(int P_0)
	{
		return Method4991_a(0.072f, Method4992_c(P_0));
	}

	public Vector3 Method4981_B(int P_0)
	{
		return Method4982_A(P_0, (P_0 >= 0 && P_0 < field5884_A.Count) ? field5884_A[P_0].field5999_A : 0f);
	}

	public Vector3 Method4982_A(int P_0, float P_1)
	{
		return Method4991_a(0.072f - P_1 * 0.0025714287f, Method4992_c(P_0));
	}

	public Vector2 Method4983_b(int P_0)
	{
		Vector2 vector = base.Ctx.Method638_B(Method4980_a(P_0)) - base.Ctx.Method638_B(Method4979_A(P_0));
		if (!(vector.LengthSquared() > 1f))
		{
			return Vector2.Right;
		}
		return vector.Normalized();
	}

	public float Method4984_C(int P_0)
	{
		return Mathf.Max(200f, base.Ctx.Method638_B(Method4980_a(P_0)).DistanceTo(base.Ctx.Method638_B(Method4979_A(P_0))) / 0.074f);
	}

	public override void Virtual_A()
	{
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		ToolLevel = Type841_x.Sim?.Method12176_aD("tang") ?? 1;
		int num = Mathf.Clamp(type1099_G.StripWires, 1, 3);
		Mixed = type1099_G.StripMixed && num > 1;
		Snap = type1099_G.StripSnap;
		SlantTolerance = ((ToolLevel >= 2 || type1099_G.StripSlant <= 0f) ? 0f : Mathf.Clamp(Method5662_B(type1099_G.StripSlant), 10f, 50f));
		ToleranceMm = Mathf.Clamp(Method5662_B(type1099_G.StripTolerance), 0.8f, 5f);
		CutTolerance = Mathf.Clamp(Method5662_B(0.005f), 0.003f, 0.008f);
		MinFlickSpeed = Mathf.Max(200f, type1099_G.StripSpeed) * (Type976_p.IsMobile ? 1.35f : 1f) * ((ToolLevel >= 2) ? 0.7f : 1f) / Mathf.Clamp(Mathf.Sqrt(Mathf.Max(0.2f, base.Prop1006_L)), 0.75f, 1.35f);
		MaxFlickSpeed = ((type1099_G.StripBrittle > 1f) ? (MinFlickSpeed * type1099_G.StripBrittle * ((ToolLevel >= 2) ? 1.25f : 1f)) : 0f);
		AnySpeed = type1099_G.StripAnySpeed;
		RescueAfter = Mathf.Clamp(type1099_G.StripRescue, 1, 5);
		field5905_q = base.Ctx.Rng.Method10157_A(0.03f, 0.052f);
		int num2 = base.Ctx.Rng.Next(9, 14);
		List<int> list = new List<int> { 8, 10, 12, 14, 16 };
		base.Ctx.Rng.Method10161_A(list);
		string[] array = new string[3]
		{
			Type870_c.Method6860_d("Merah"),
			Type870_c.Method6860_d("Biru"),
			Type870_c.Method6860_d("Kuning-hijau")
		};
		Color[] array2 = new Color[3]
		{
			new Color("#CF3A30"),
			new Color("#2F6FD0"),
			new Color("#B5C63A")
		};
		float num3 = ((num >= 3) ? 0.024f : 0.014f);
		for (int i = 0; i < num; i++)
		{
			field5884_A.Add(new Type666_b
			{
				field5996_A = i,
				field5997_A = array[i],
				field5998_A = array2[i],
				field5999_A = (Mixed ? list[i] : num2),
				field6008_c = num switch
				{
					2 => (i == 0) ? (0f - num3) : num3, 
					1 => 0f, 
					_ => (float)(i - 1) * num3, 
				}
			});
		}
		field5904_Q = 0.09f;
		field5906_R = 0.09f - field5905_q - 0.008f;
		field5916_W = 16f + 5f * (float)num;
		field5887_A = base.Ctx.Fault.CordNode;
		field5888_a = base.Ctx.Fault.CordBadNode;
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Lepas kabel yang gosong"), Type870_c.Method6855_b("Potong lewat bagian gosong"), Type870_c.Method6859_A("Kupas {0} kawat", num), Type870_c.Method6855_b("Pasang ke terminal"));
		if (Type683_o.Pending)
		{
			field5899_A = new Type683_o(this);
		}
		Type86_g.Method777_A();
		State = Stage.Pick;
		if (field5888_a == null || !field5888_a.Visible)
		{
			field5888_a = null;
			base.Ctx.Hud.Method884_A(0);
			field5911_t = 0.15f;
			return;
		}
		Vector3 cordPoint = CordPoint;
		base.Ctx.Method647_A(field5888_a, true, Type1419_p.field13947_G);
		field5891_C = base.Ctx.Method650_A(cordPoint + Vector3.Up * 0.0008f, 0.016f, Type1419_p.field13947_G);
		base.Ctx.Method658_A(cordPoint);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} ujung kabel yang {1} untuk melepasnya dari terminal.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G)));
	}

	private void Method4989_C()
	{
		if (!Picking)
		{
			return;
		}
		Vector3 cordPoint = CordPoint;
		if (base.Ctx.Method639_b(cordPoint) > PickRadius && base.Ctx.Method639_b(field5888_a.GlobalPosition) > 64f)
		{
			Method5061_A(Type870_c.Method6855_b("Klik kabel yang gosong"), cordPoint + Vector3.Up * 0.012f);
			return;
		}
		base.Ctx.Method647_A(field5888_a, false);
		if (field5891_C != null && GodotObject.IsInstanceValid(field5891_C))
		{
			field5891_C.QueueFree();
		}
		field5891_C = null;
		base.Ctx.Hands.Right.Method804_B();
		base.Ctx.Method663_A("part_pick", -3f);
		base.Ctx.Method661_A(cordPoint, 7);
		base.Ctx.Method671_a(field5888_a);
		base.Ctx.Method655_A(Type870_c.Method6855_b("PUTUS DI DALAM"), Type1419_p.field13950_h, cordPoint + Vector3.Up * 0.012f, 32);
		base.Ctx.Hud.Method884_A(0);
		base.Ctx.Hud.Method919_C(null);
		field5888_a = null;
		field5911_t = 0.7f;
	}

	private Vector3 Method4990_A(float P_0, float P_1 = 0f, float P_2 = 0f)
	{
		return new Vector3(field5900_O + P_0, field5901_o + P_2, field5902_P + P_1);
	}

	private Vector3 Method4991_a(float P_0, float P_1 = 0f, float P_2 = 0f)
	{
		return base.Ctx.Method627_A(Method4990_A(P_0, P_1, P_2));
	}

	private float Method4992_c(int P_0)
	{
		if (P_0 < 0 || P_0 >= field5884_A.Count)
		{
			return 0f;
		}
		return field5884_A[P_0].field6008_c * field5908_S;
	}

	private void Method4993_c()
	{
		base.Ctx.Method658_A(null);
		base.Ctx.Method680_A();
		Vector2 size = base.Ctx.Scene.GetViewport().GetVisibleRect().Size;
		float num = (base.Ctx.Layout.field1400_A - base.Ctx.Layout.field1401_a).Length();
		float num2 = size.Y / (2f * num * Mathf.Tan(Mathf.DegToRad(base.Ctx.Camera.Fov) * 0.5f));
		Zoom = Mathf.Clamp(3300f / Mathf.Max(500f, num2), 1f, 2f);
		float num3 = num2 * Zoom;
		float num4 = Mathf.Clamp(Mathf.Min(0.058f, (size.X * 0.5f - (base.Ctx.Hud.NoteRight + 16f)) / num3 - 0.1f), -0.02f, 0.058f);
		Vector3 field1401_a = base.Ctx.Layout.field1401_a;
		JigBench = new Vector3(field1401_a.X - num4, 0f, field1401_a.Z + 0.004f);
		field5900_O = JigBench.X;
		field5889_B = base.Ctx.Method682_A("jig_cable", JigBench);
		field5978_A?.Method5091_a("prop");
		Vector3 vector = JigBench + new Vector3(-0.07f, 0.012f, 0f);
		if (field5889_B != null && field5889_B.Method10163_a("CableOut") != null)
		{
			vector = base.Ctx.Method628_a(base.Ctx.Method683_A(field5889_B, "CableOut"));
		}
		field5890_b = new Node3D
		{
			Name = "CableRig"
		};
		AddChild(field5890_b, forceReadableName: false, InternalMode.Disabled);
		if (field5889_B == null)
		{
			Method4996_D();
		}
		field5901_o = Mathf.Max(vector.Y, 0.009000001f);
		field5902_P = vector.Z;
		field5903_p = Mathf.Clamp(vector.X - field5900_O, -0.095f, -0.04f);
		Method4998_E();
		field5978_A?.Method5091_a("cable");
		base.Ctx.Scene.Method1412_A(base.Ctx.Method627_A(new Vector3(field1401_a.X, field5901_o, field1401_a.Z)), Zoom);
		base.Ctx.PointerLift = (Type976_p.IsMobile ? new Vector2(0f, 0f - Mathf.Clamp(Type1419_p.FingerSize * 1.25f, 80f, 130f)) : Vector2.Zero);
		Type86_g right = base.Ctx.Hands.Right;
		right.field900_b = 0.03f;
		right.field901_C = 0.35f;
		field5978_A?.Method5091_a("camera");
		right.Method778_A(true);
		field5978_A?.Method5091_a("grip");
		if (!right.HasJaws)
		{
			right.field898_a = 6f;
		}
		if (right.Tool == null)
		{
			Method4997_d();
		}
		field5953_a = (base.Ctx.Method627_A(Vector3.Right) - base.Ctx.Method627_A(Vector3.Zero)).Normalized();
		Method5055_K();
		field5978_A?.Method5091_a("bites");
		field5909_s = (Snap ? field5906_R : (field5906_R - 0.02f));
		right.Method799_A(Method4991_a(field5909_s, 0f, 0.014f));
		base.Ctx.Hud.Method928_a(false);
		field5898_A = new Type678_m(this);
		base.Ctx.Hud.World.AddChild(field5898_A, forceReadableName: false, InternalMode.Disabled);
		JigReady = true;
		State = Stage.Cut;
		field5913_u = 0.45f;
		Method5005_f();
	}

	private static MeshInstance3D Method4994_A(Node3D P_0, float P_1, Color P_2, float P_3 = 0.62f, float P_4 = 0f)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = new CylinderMesh
			{
				TopRadius = P_1,
				BottomRadius = P_1,
				Height = 1f,
				RadialSegments = 12,
				Rings = 1
			},
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = P_2,
				Roughness = P_3,
				Metallic = P_4
			}
		};
		P_0.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		return meshInstance3D;
	}

	private static void Method4995_A(MeshInstance3D P_0, Vector3 P_1, Vector3 P_2, float P_3 = 1f)
	{
		if (P_0 != null && GodotObject.IsInstanceValid(P_0))
		{
			Vector3 vector = P_2 - P_1;
			float num = vector.Length();
			P_0.Visible = num > 0.0004f;
			if (P_0.Visible)
			{
				Vector3 vector2 = vector / num;
				Vector3 vector3 = ((Mathf.Abs(vector2.Y) > 0.99f) ? Vector3.Right : vector2.Cross(Vector3.Up).Normalized());
				Vector3 vector4 = vector3.Cross(vector2);
				P_0.Transform = new Transform3D(new Basis(vector3 * P_3, vector2 * num, vector4 * P_3), (P_1 + P_2) * 0.5f);
			}
		}
	}

	private void Method4996_D()
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Name = "MatPlaceholder",
			Mesh = new BoxMesh
			{
				Size = new Vector3(0.2f, 0.003f, 0.11f)
			},
			Position = JigBench + new Vector3(0f, 0.0015f, 0f)
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = field5960_C,
			Roughness = 0.9f
		};
		field5890_b.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D2 = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = new Vector3(0.024f, 0.022f, 0.05f)
			},
			Position = JigBench + new Vector3(-0.083f, 0.011f, 0f)
		};
		meshInstance3D2.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#3E4650"),
			Roughness = 0.6f
		};
		field5890_b.AddChild(meshInstance3D2, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method4997_d()
	{
		field5892_c = new Node3D
		{
			Name = "PliersPlaceholder"
		};
		AddChild(field5892_c, forceReadableName: false, InternalMode.Disabled);
		float[] array = new float[2] { -1f, 1f };
		foreach (float num in array)
		{
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.004f, 0.006f, 0.03f)
				},
				Position = new Vector3(num * 0.003f, 0.003f, 0.012f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#4A5058"),
				Roughness = 0.45f,
				Metallic = 0.6f
			};
			field5892_c.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			MeshInstance3D meshInstance3D2 = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.007f, 0.008f, 0.07f)
				},
				Position = new Vector3(num * 0.009f, 0.004f, 0.062f)
			};
			meshInstance3D2.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#B5352B"),
				Roughness = 0.6f
			};
			field5892_c.AddChild(meshInstance3D2, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void Method4998_E()
	{
		field5894_a = Method4994_A(field5890_b, 0.008f, field5956_A);
		Method4995_A(field5894_a, Method4990_A(field5903_p - 0.32f), Method4990_A(field5903_p));
		field5893_A = Method4994_A(field5890_b, 0.008f, field5956_A);
		field5895_B = Method4994_A(field5890_b, 0.0082f, field5957_a, 0.8f);
		field5896_b = Method4994_A(field5890_b, 0.008400001f, field5958_B, 0.95f);
		for (int i = 0; i < 3; i++)
		{
			field5897_A.Add(Method4994_A(field5890_b, 0.0087f, field5959_b.Darkened(0.35f), 0.5f, 0.4f));
		}
		field5907_r = field5904_Q;
		Method4999_e();
	}

	private void Method4999_e()
	{
		float num = Mathf.Min(field5907_r, field5904_Q);
		Method4995_A(field5893_A, Method4990_A(field5903_p), Method4990_A(num));
		float num2 = field5904_Q - field5905_q;
		bool flag = field5905_q > 0.0005f && field5920_c < 0 && State != Stage.Strip;
		if (flag)
		{
			Method4995_A(field5895_B, Method4990_A(Mathf.Max(field5903_p, num2 - 0.0064000003f)), Method4990_A(num2));
			Method4995_A(field5896_b, Method4990_A(num2), Method4990_A(field5904_Q));
		}
		else
		{
			field5895_B.Visible = false;
			field5896_b.Visible = false;
		}
		for (int i = 0; i < field5897_A.Count; i++)
		{
			float num3 = num2 + field5905_q * (0.22f + 0.28f * (float)i);
			field5897_A[i].Visible = flag && num3 < field5904_Q - 0.002f;
			if (field5897_A[i].Visible)
			{
				Method4995_A(field5897_A[i], Method4990_A(num3), Method4990_A(num3 + 0.0016f));
			}
		}
	}

	private void Method5000_F()
	{
		for (int i = 0; i < field5884_A.Count; i++)
		{
			Type666_b type666_b = field5884_A[i];
			float num = type666_b.field6008_c * field5908_S;
			float num2 = Mathf.Min(field5907_r + 0.016f, 0.072f);
			Vector3 vector = Method4990_A(num2, num);
			Method4995_A(type666_b.field6009_A, Method4990_A(field5907_r - 0.002f), vector);
			float num3 = (type666_b.field6003_A ? (type666_b.field6000_a * 0.0025714287f) : 0f);
			Method4995_A(type666_b.field6010_a, vector, Method4990_A(0.072f - num3, num));
			if (type666_b.field6011_B == null)
			{
				continue;
			}
			type666_b.field6011_B.Visible = type666_b.field6003_A;
			if (type666_b.field6003_A)
			{
				Method4995_A(type666_b.field6011_B, Method4990_A(0.072f - num3, num), Method4990_A(0.072f - (type666_b.field6004_a ? (num3 * 0.5f) : 0f), num));
			}
			if (!type666_b.field6003_A || !type666_b.field6004_a)
			{
				continue;
			}
			type666_b.field6011_B.Scale = new Vector3(0.6f, type666_b.field6011_B.Scale.Y, 0.6f);
			if (type666_b.field6012_A.Count == 0)
			{
				for (int j = 0; j < 3; j++)
				{
					type666_b.field6012_A.Add(Method4994_A(field5890_b, 0.0006f, field5959_b.Darkened(0.25f), 0.45f, 0.3f));
				}
			}
			float num4 = 0.072f - num3 * 0.5f;
			for (int k = 0; k < type666_b.field6012_A.Count; k++)
			{
				Method4995_A(type666_b.field6012_A[k], Method4990_A(num4 - 0.001f, num), Method4990_A(num4 + num3 * (0.16f + 0.07f * (float)k), num + (float)(k - 1) * 0.0042f, 0.0015f + 0.002f * (float)(k % 2)));
			}
		}
	}

	private void Method5001_A(Type666_b P_0)
	{
		if (P_0?.field6010_a == null || field5938_C == null || !GodotObject.IsInstanceValid(field5938_C))
		{
			return;
		}
		float num = P_0.field6008_c * field5908_S;
		float num2 = Mathf.Min(field5907_r + 0.016f, 0.072f);
		Vector3 vector = Method4990_A(num2, num);
		if (!(field5936_z > 0f) || P_0.field6003_A)
		{
			MeshInstance3D meshInstance3D = field5938_C;
			bool visible = (field5939_c.Visible = false);
			meshInstance3D.Visible = visible;
			if (!P_0.field6003_A)
			{
				Method4995_A(P_0.field6010_a, vector, Method4990_A(0.072f, num));
			}
		}
		else
		{
			float num3 = 0.072f - field5937_aA * 0.0025714287f;
			float num4 = Mathf.Max(num2 + 0.002f, num3 - 3f * field5936_z);
			Method4995_A(P_0.field6010_a, vector, Method4990_A(num4, num));
			Method4995_A(field5939_c, Method4990_A(num4, num), Method4990_A(num3 + field5936_z, num), 1f - 0.4f * field5936_z / 0.006f);
			Method4995_A(field5938_C, Method4990_A(num3 + field5936_z, num), Method4990_A(0.072f + field5936_z, num));
		}
	}

	private void Method5002_A(float P_0)
	{
		if (field5938_C == null || State != Stage.Strip)
		{
			return;
		}
		Type666_b current = Current;
		if (current == null)
		{
			return;
		}
		float num = field5936_z;
		if (field5924_d && !current.field6003_A)
		{
			field5936_z = Mathf.Min(Mathf.Max(0f, (Work - field5926_A).Dot(Method4983_b(WireIndex))) / Method4984_C(WireIndex) * 0.25f, 0.006f);
		}
		else if (field5936_z > 0f)
		{
			field5936_z = Mathf.Lerp(field5936_z, 0f, Type1078_Z.Method10151_A(26f, P_0));
			if (field5936_z < 0.0003f)
			{
				field5936_z = 0f;
			}
		}
		if (field5936_z != num)
		{
			Method5001_A(current);
		}
	}

	private void Method5003_A(float P_0, Color P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, float P_5 = 0f, Vector3 P_6 = default(Vector3))
	{
		MeshInstance3D meshInstance3D = Method4994_A(field5890_b, P_0, P_1, 0.8f);
		Method4995_A(meshInstance3D, P_2, P_3);
		field5886_A.Add(new Type667_C
		{
			field6013_A = meshInstance3D,
			field6014_A = P_4,
			field6015_a = new Vector3(base.Ctx.Rng.Method10157_A(-5f, 5f), base.Ctx.Rng.Method10157_A(-3f, 3f), base.Ctx.Rng.Method10157_A(4f, 9f)),
			field6017_A = 0.75f,
			field6018_a = P_5,
			field6019_B = P_5,
			field6016_B = P_6
		});
	}

	private void Method5004_a(float P_0)
	{
		for (int num = field5886_A.Count - 1; num >= 0; num--)
		{
			Type667_C type667_C = field5886_A[num];
			if (type667_C.field6018_a > 0f && GodotObject.IsInstanceValid(type667_C.field6013_A))
			{
				type667_C.field6013_A.Position += type667_C.field6016_B * (Mathf.Min(P_0, type667_C.field6018_a) / Mathf.Max(0.001f, type667_C.field6019_B));
				type667_C.field6018_a -= P_0;
			}
			else
			{
				type667_C.field6017_A -= P_0;
				if (type667_C.field6017_A <= 0f || !GodotObject.IsInstanceValid(type667_C.field6013_A))
				{
					if (GodotObject.IsInstanceValid(type667_C.field6013_A))
					{
						type667_C.field6013_A.QueueFree();
					}
					field5886_A.RemoveAt(num);
				}
				else
				{
					type667_C.field6014_A += Vector3.Down * 1.4f * P_0;
					Vector3 position = type667_C.field6013_A.Position + type667_C.field6014_A * P_0;
					if (position.Y < 0.004f)
					{
						position.Y = 0.004f;
						type667_C.field6014_A = new Vector3(type667_C.field6014_A.X * 0.4f, 0f, type667_C.field6014_A.Z * 0.4f);
						type667_C.field6015_a *= 0.3f;
					}
					type667_C.field6013_A.Position = position;
					type667_C.field6013_A.Rotation += type667_C.field6015_a * P_0;
				}
			}
		}
	}

	private void Method5005_f()
	{
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Bagian gosong: {0}", BenchHud.Method874_A(Type870_c.Method6859_A("{0} mm", Mathf.RoundToInt(DamageMm)), Type1419_p.field13947_G)));
		base.Ctx.Hud.Method919_C(Snap ? Type870_c.Method6859_A("{0} di kabel, lalu lepas untuk memotong: tang sudah di {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("garis kuning"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0} di kabel, geser tang ke {1}, lalu lepas untuk memotong.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("garis kuning"), Type1419_p.field13943_E)));
	}

	private float Method5007_A(Vector2 P_0)
	{
		Vector2 vector = base.Ctx.Method638_B(Method4991_a(field5903_p));
		Vector2 with = base.Ctx.Method638_B(Method4991_a(field5904_Q)) - vector;
		float weight = ((with.LengthSquared() < 1f) ? 0f : ((P_0 - vector).Dot(with) / with.LengthSquared()));
		return Mathf.Lerp(field5903_p, field5904_Q, weight);
	}

	private static float Method5008_A(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		Vector2 vector = P_2 - P_1;
		float num = ((vector.LengthSquared() < 1f) ? 0f : Mathf.Clamp((P_0 - P_1).Dot(vector) / vector.LengthSquared(), 0f, 1f));
		return P_0.DistanceTo(P_1 + vector * num);
	}

	private float Method5010_A(Vector2 P_0, Vector2 P_1)
	{
		return Mathf.Min(Method5008_A(Work, P_0, P_1), Method5008_A(base.Ctx.MouseScreen, P_0, P_1));
	}

	private void Method5011_G()
	{
		if (Busy || field5923_D)
		{
			return;
		}
		if (Method5010_A(base.Ctx.Method638_B(Method4991_a(field5903_p)), base.Ctx.Method638_B(Method4991_a(field5904_Q))) > GrabRadius)
		{
			Method5061_A(Type870_c.Method6855_b("Tahan di kabelnya"), Method4991_a(field5906_R, 0f, 0.02f));
			return;
		}
		field5923_D = true;
		field5919_x = 0f;
		if (!base.Ctx.Hands.Right.HasJaws)
		{
			base.Ctx.Hands.Right.Method802_A(0.004f, 50f);
		}
	}

	private void Method5012_B(float P_0)
	{
		if (field5920_c >= 0)
		{
			Method5015_C(P_0);
		}
		else if (!(field5913_u > 0f))
		{
			if (field5923_D)
			{
				field5919_x += P_0;
			}
			field5909_s = (Snap ? field5906_R : Mathf.Clamp(Method5007_A(Work), MinCutU, field5904_Q - 0.002f));
			if (field5923_D && !base.Ctx.MouseDown)
			{
				Method5013_g();
			}
		}
	}

	private void Method5013_g()
	{
		if (!field5923_D)
		{
			return;
		}
		field5923_D = false;
		base.Ctx.Hands.Right.Method802_A(0f);
		if (State == Stage.Cut && !Busy)
		{
			if (field5919_x < 0.12f)
			{
				Method5061_A(Type870_c.Method6855_b("Tahan dulu, baru lepas"), Method4991_a(field5909_s, 0f, 0.02f));
				return;
			}
			field5978_A?.Method5090_A("cut");
			Method5014_b(field5909_s);
			field5978_A?.Method5092_B();
		}
	}

	private void Method5014_b(float P_0)
	{
		CutTried = true;
		float num = field5904_Q - field5905_q;
		Vector3 value = Method4991_a(P_0, 0f, 0.008f);
		base.Ctx.Method663_A("tab_snap", -6f, 1.15f);
		field5978_A?.Method5091_a("sound");
		float num2 = Method5056_D(P_0);
		field5978_A?.Method5091_a("jaws");
		Method5003_A(0.008400001f, (P_0 >= num) ? field5958_B : field5956_A, Method4990_A(P_0 + 0.001f), Method4990_A(field5904_Q), new Vector3(0.16f, 0.22f, 0.05f), num2, (num2 > 0f) ? (Vector3.Right * 0.007f) : Vector3.Zero);
		field5978_A?.Method5091_a("chip");
		if (P_0 - num > 0.003f)
		{
			BurntCuts++;
			field5905_q -= field5904_Q - P_0;
			field5904_Q = P_0;
			Last = Outcome.StillBurnt;
			if (BurntCuts >= 3)
			{
				Snap = true;
			}
			Method4999_e();
			field5978_A?.Method5091_a("cable");
			base.Ctx.Method656_A(Hit.Miss, value, Type870_c.Method6855_b("MASIH GOSONG!"));
			field5978_A?.Method5091_a("feedback");
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Bagian gosong: {0}", BenchHud.Method874_A(Type870_c.Method6859_A("{0} mm", Mathf.RoundToInt(DamageMm)), Type1419_p.field13947_G)));
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Masih ada yang {0} di ujungnya. Potong lagi, tepat di {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("garis kuning"), Type1419_p.field13943_E)));
			field5913_u = 0.5f;
		}
		else
		{
			float num3 = P_0 - field5906_R;
			float num4 = Mathf.Max(0f, 0f - num3 - CutTolerance);
			bool flag = Mathf.Abs(num3) <= CutTolerance;
			float b = (flag ? 1f : ((num3 > 0f) ? 0.92f : Type1078_Z.Method10150_A(0f - num3, CutTolerance, 0.07f, 0.95f, 0.4f)));
			CutScore = Mathf.Max(0.25f, Mathf.Max(0.4f, b) - 0.15f * (float)BurntCuts);
			Last = Outcome.CutDone;
			field5904_Q = Mathf.Min(P_0, num);
			field5905_q = 0f;
			base.Ctx.Method656_A((!flag) ? ((num3 > 0f || num4 < 0.012f) ? Hit.Good : Hit.Ok) : Hit.Perfect, value, flag ? Type870_c.Method6855_b("PAS DI GARIS!") : ((num3 > 0f) ? Type870_c.Method6855_b("NYARIS GOSONG") : Type870_c.Method6859_A("TERBUANG {0} mm", Mathf.RoundToInt(num4 / 0.0025714287f))));
			field5978_A?.Method5091_a("feedback");
			base.Ctx.Hud.Method884_A(1);
			base.Ctx.Hud.Method919_C(null);
			base.Ctx.Hud.Method918_b(null);
			field5978_A?.Method5091_a("hud");
			Method4999_e();
			field5978_A?.Method5091_a("cable");
			field5920_c = 0;
			field5911_t = 0.35f;
			field5918_X = field5904_Q;
		}
	}

	private void Method5015_C(float P_0)
	{
		field5911_t -= P_0;
		switch (field5920_c)
		{
		case 0:
			if (!(field5911_t > 0f))
			{
				field5920_c = 1;
				field5911_t = 0.35f;
			}
			break;
		case 1:
		{
			field5904_Q = Mathf.Lerp(0.072f, field5918_X, Type1078_Z.Method10155_B(Mathf.Clamp(field5911_t / 0.35f, 0f, 1f)));
			field5907_r = field5904_Q;
			Method4999_e();
			if (field5911_t > 0f)
			{
				break;
			}
			field5920_c = 2;
			field5911_t = 0.5f;
			field5904_Q = (field5907_r = 0.072f);
			field5908_S = 0f;
			foreach (Type666_b item in field5884_A)
			{
				item.field6009_A = Method4994_A(field5890_b, 0.0033f, item.field5998_A, 0.55f);
				item.field6010_a = Method4994_A(field5890_b, 0.0033f, item.field5998_A, 0.55f);
				item.field6011_B = Method4994_A(field5890_b, 0.0019f, field5959_b, 0.4f, 0.3f);
				item.field6011_B.Visible = false;
			}
			field5938_C = Method4994_A(field5890_b, 0.0033f, Colors.White, 0.55f);
			field5939_c = Method4994_A(field5890_b, 0.0033f, Colors.White, 0.5f);
			MeshInstance3D meshInstance3D = field5938_C;
			bool visible = (field5939_c.Visible = false);
			meshInstance3D.Visible = visible;
			Method5000_F();
			Method5003_A(0.008f, field5956_A, Method4990_A(0.022499993f), Method4990_A(0.072f), new Vector3(0.14f, 0.2f, -0.06f));
			base.Ctx.Method663_A("tab_release", -8f);
			if (!base.Ctx.Hands.Right.HasJaws)
			{
				base.Ctx.Hands.Right.Method799_A(Method4991_a(-0.018000007f, 0f, 0.012f));
			}
			break;
		}
		case 2:
		{
			float num = 1f - Mathf.Clamp(field5911_t / 0.5f, 0f, 1f);
			field5907_r = Mathf.Lerp(0.072f, -0.018000007f, Type1078_Z.Method10155_B(num));
			field5908_S = Type1078_Z.Method10155_B(num);
			Method4999_e();
			Method5000_F();
			if (!(field5911_t > 0f))
			{
				field5920_c = -1;
				field5907_r = -0.018000007f;
				field5908_S = 1f;
				State = Stage.Strip;
				Method4999_e();
				Method5000_F();
				Method5016_D(0);
			}
			break;
		}
		}
	}

	private void Method5016_D(int P_0)
	{
		WireIndex = P_0;
		field5923_D = (field5924_d = false);
		field5885_A.Clear();
		Type666_b current = Current;
		if (current == null)
		{
			return;
		}
		field5910_T = (Snap ? current.field5999_A : Mathf.Clamp(current.field5999_A + 6f, 2f, 26f));
		field5936_z = (field5934_y = 0f);
		if (field5938_C != null && GodotObject.IsInstanceValid(field5938_C))
		{
			MeshInstance3D meshInstance3D = field5938_C;
			bool visible = (field5939_c.Visible = false);
			meshInstance3D.Visible = visible;
			if (field5938_C.MaterialOverride is StandardMaterial3D standardMaterial3D)
			{
				standardMaterial3D.AlbedoColor = current.field5998_A;
			}
			if (field5939_c.MaterialOverride is StandardMaterial3D standardMaterial3D2)
			{
				standardMaterial3D2.AlbedoColor = current.field5998_A.Lightened(0.45f);
			}
		}
		if (field5884_A.Count > 1)
		{
			base.Ctx.Method655_A(Type870_c.Method6859_A("KAWAT {0}", Type870_c.Method6855_b(current.field5997_A).ToUpperInvariant()), current.field5998_A.Lightened(0.25f), Method4991_a(0.121999994f, Method4992_c(P_0) - 0.03f, 0.012f), 30);
		}
		Method5017_H();
	}

	private void Method5017_H()
	{
		Type666_b current = Current;
		if (current != null)
		{
			string text = BenchHud.Method874_A(Type870_c.Method6859_A("{0} mm", Mathf.RoundToInt(current.field5999_A)), Type1419_p.field13943_E);
			base.Ctx.Hud.Method918_b((field5884_A.Count > 1) ? Type870_c.Method6859_A("Kawat {0} ({1}/{2})  ·  kupas {3}", Type870_c.Method6855_b(current.field5997_A).ToLowerInvariant(), WireIndex + 1, field5884_A.Count, text) : Type870_c.Method6859_A("Kupas {0}", text));
			string text2 = BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E);
			string text3 = BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Sentak ke kanan[rb]"), Type1419_p.field13943_E);
			base.Ctx.Hud.Method919_C(AnySpeed ? Type870_c.Method6859_A("{0} di kawat, lalu {1}: pendek dan cepat. Pelan juga bisa, asal ditarik terus sampai ujung panah.", text2, text3) : (Mixed ? Type870_c.Method6859_A("{0} di kawat, sepanjang angka di kartu dari ujungnya, lalu {1}: pendek dan cepat. Jangan ditarik pelan.", text2, text3) : Type870_c.Method6859_A("{0} di kawat, tepat di tandanya, lalu {1}: pendek dan cepat. Jangan ditarik pelan.", text2, text3)));
		}
	}

	private void Method5018_a(Type666_b P_0)
	{
		string text = BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Sentak ke kanan[rb]"), Type1419_p.field13943_E);
		if (P_0.field6005_B)
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tang sudah di tandanya dan isolasinya sudah longgar. {0}, pendek dan cepat, atau tarik terus sampai ujung panah.", text));
		}
		else if (LastFail == Fail.Slow)
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Jangan ditarik pelan: isolasinya tidak akan lepas. {0} dengan gerakan pendek dan cepat, sampai jarum TENAGA masuk {1}.", text, BenchHud.Method874_A(Type870_c.Method6855_b("hijau"), Type1419_p.field13945_F)));
		}
		else if (AnySpeed)
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Jangan dilepas dulu. Tarik terus ke kanan sampai {0}; pelan juga bisa.", BenchHud.Method874_A(Type870_c.Method6855_b("ujung panah"), Type1419_p.field13943_E)));
		}
		else
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Sentakannya terlalu pendek. {0} lebih jauh, sampai {1}.", text, BenchHud.Method874_A(Type870_c.Method6855_b("ujung panah"), Type1419_p.field13943_E)));
		}
	}

	public float Method5019_A(int P_0, Vector2 P_1)
	{
		return Mathf.Clamp((base.Ctx.Method638_B(Method4980_a(P_0)) - P_1).Dot(Method4983_b(P_0)) / Method4984_C(P_0) / 0.0025714287f, 2f, 26f);
	}

	private void Method5020_h()
	{
		Type666_b current = Current;
		if (current == null || Busy || field5923_D)
		{
			return;
		}
		Vector2 vector = Method4983_b(WireIndex);
		if (Method5010_A(base.Ctx.Method638_B(Method4979_A(WireIndex)), base.Ctx.Method638_B(Method4980_a(WireIndex)) + vector * 30f) > GrabRadius)
		{
			Method5061_A((field5884_A.Count > 1) ? Type870_c.Method6859_A("Jepit kawat {0}", Type870_c.Method6855_b(current.field5997_A).ToLowerInvariant()) : Type870_c.Method6855_b("Jepit kawatnya"), Method4980_a(WireIndex) + Vector3.Up * 0.02f);
			return;
		}
		field5923_D = true;
		field5924_d = false;
		field5885_A.Clear();
		field5885_A.Add((field5859_A(), Work));
		Method5027_A(Work, field5885_A[0].T);
		field5934_y = 0f;
		field5910_T = ((Snap || current.field6005_B) ? current.field5999_A : Method5019_A(WireIndex, Work));
		if (!base.Ctx.Hands.Right.HasJaws)
		{
			base.Ctx.Hands.Right.Method802_A(0.003f);
		}
		field5955_b = base.Ctx.Method628_a(base.Ctx.Hands.Right.Tip);
		field5947_aE = 0f;
		base.Ctx.Method663_A("pry_click", -14f, 1.2f);
	}

	private Vector2 Method5021_d(int P_0)
	{
		int num = field5885_A.Count - 1;
		if (num < 1 || num <= P_0)
		{
			return Vector2.Zero;
		}
		int num2 = num - 1;
		while (num2 > P_0 && field5885_A[num].T - field5885_A[num2].T < 0.07)
		{
			num2--;
		}
		double num3 = field5885_A[num].T - field5885_A[num2].T;
		if (!(num3 < 0.004))
		{
			return (field5885_A[num].P - field5885_A[num2].P) / (float)num3;
		}
		return Vector2.Zero;
	}

	private float Method5022_a(int P_0, Vector2 P_1)
	{
		int num = P_0 - 1;
		while (num > 0 && field5885_A[P_0].T - field5885_A[num].T < 0.025)
		{
			num--;
		}
		double num2 = field5885_A[P_0].T - field5885_A[num].T;
		if (!(num2 < 0.0005))
		{
			return (field5885_A[P_0].P - field5885_A[num].P).Dot(P_1) / (float)num2;
		}
		return 0f;
	}

	private float Method5023_E(int P_0)
	{
		int num = field5885_A.Count - 1;
		if (num < 1 || num <= P_0)
		{
			return 0f;
		}
		int num2 = num - 1;
		while (num2 > P_0 && field5885_A[num].T - field5885_A[num2].T < 0.07)
		{
			num2--;
		}
		double num3 = field5885_A[num].T - field5885_A[num2].T;
		if (!(num3 < 0.025))
		{
			return (field5885_A[num].P - field5885_A[num2].P).Length() / (float)num3;
		}
		return 0f;
	}

	private void Method5024_a(Vector2 P_0)
	{
		double num = field5859_A();
		int num2 = field5885_A.Count - 1;
		if (num2 >= 0 && num - field5885_A[num2].T < 0.002)
		{
			field5885_A[num2] = (field5885_A[num2].T, P_0);
		}
		else
		{
			field5885_A.Add((num, P_0));
		}
	}

	private void Method5025_c(float P_0)
	{
		Type666_b current = Current;
		if (current == null)
		{
			return;
		}
		if (field5913_u > 0f)
		{
			if (field5913_u - P_0 <= 0f && current.field6003_A)
			{
				if (WireIndex + 1 < field5884_A.Count)
				{
					Method5016_D(WireIndex + 1);
					return;
				}
				field5913_u = 0f;
				field5978_A?.Method5090_A("fit");
				Method5059_k();
				field5978_A?.Method5092_B();
			}
			return;
		}
		bool flag = Snap || current.field6005_B;
		Vector2 vector = Method4983_b(WireIndex);
		if (field5923_D)
		{
			Method5024_a(Work);
			int num = field5885_A.Count - 1;
			double item = field5885_A[num].T;
			if (!field5924_d)
			{
				float num2 = (Work - field5927_a).Dot(vector);
				if (num2 <= 0f)
				{
					Method5027_A(Work, item);
				}
				else if (num2 > field5933_Y + 2f)
				{
					field5933_Y = num2;
					field5931_c = item;
				}
				else if (item - field5931_c >= 0.25)
				{
					Method5027_A(Work, item);
				}
				bool flag2 = !flag && !Mixed && Method5019_A(WireIndex, field5928_B) > current.field5999_A + ToleranceMm;
				if (flag2 && Method5019_A(WireIndex, Work) > current.field5999_A + ToleranceMm)
				{
					field5928_B = Work;
				}
				if ((Work - field5928_B).Dot(vector) <= 2f)
				{
					field5930_C = item;
				}
				if (Method5021_d(0).Dot(vector) > AimSpeed)
				{
					int num3 = num;
					while (num3 > 0 && Method5022_a(num3, vector) > AimSpeed * 0.5f)
					{
						num3--;
					}
					if ((field5885_A[num].P - field5885_A[num3].P).Dot(vector) >= 8f)
					{
						Method5028_A(num3, field5885_A[num3].P, field5885_A[num3].T, flag);
					}
				}
				if (!field5924_d && (flag2 ? (Work - base.Ctx.Method638_B(Method4982_A(WireIndex, current.field5999_A - ToleranceMm))).Dot(vector) : (Work - field5928_B).Dot(vector)) > (flag ? 8f : 16f))
				{
					if (flag2)
					{
						Method5028_A(num, Work, item, flag);
					}
					else
					{
						int num4 = num;
						while (num4 > 0 && field5885_A[num4].T > field5930_C)
						{
							num4--;
						}
						Method5028_A(num4, field5928_B, field5930_C, flag);
					}
				}
				if (!field5924_d)
				{
					field5910_T = (flag ? current.field5999_A : Method5019_A(WireIndex, Work));
				}
			}
			if (field5924_d)
			{
				Vector2 vector2 = Method5021_d(field5922_d);
				field5915_v = Mathf.Max(field5915_v, Method5023_E(field5922_d));
				float num5 = (Work - field5926_A).Dot(vector);
				float num6 = (Work - field5927_a).Dot(vector);
				if (num6 > field5933_Y + 2f)
				{
					field5933_Y = num6;
					field5931_c = item;
				}
				if (vector2.Dot(vector) > AimSpeed * 0.5f)
				{
					field5925_b = item;
				}
				if (num5 >= 110f)
				{
					Method5031_J();
				}
				else if (num5 >= 56f && field5915_v >= NeedSpeed && item - field5925_b > 0.15)
				{
					Method5031_J();
				}
				else if (item - field5931_c > 0.25)
				{
					if ((Mathf.Max(field5933_Y, num5) < StallTravel && (Mixed || Method5030_i() < NeedSpeed)) || (FullPullStrips && num5 <= 8f) || Method5026_A(current, vector, flag))
					{
						field5924_d = false;
						field5915_v = 0f;
						Method5027_A(Work, item);
					}
					else if (!FullPullStrips)
					{
						Method5031_J();
					}
				}
			}
			while (field5885_A.Count > 2)
			{
				List<(double T, Vector2 P)> list = field5885_A;
				if (!(list[list.Count - 1].T - field5885_A[0].T > 0.5))
				{
					break;
				}
				field5885_A.RemoveAt(0);
				if (field5922_d > 0)
				{
					field5922_d--;
				}
			}
			field5934_y = (field5923_D ? Mathf.Max(0f, Method5021_d(field5924_d ? field5922_d : 0).Dot(vector)) : 0f);
			if (field5923_D && !base.Ctx.MouseDown)
			{
				Method5029_I();
			}
		}
		else
		{
			field5910_T = (flag ? current.field5999_A : Method5019_A(WireIndex, Work));
		}
	}

	private bool Method5026_A(Type666_b P_0, Vector2 P_1, bool P_2)
	{
		if (!P_2 && !Mixed && Method5019_A(WireIndex, field5926_A) > P_0.field5999_A + ToleranceMm)
		{
			return (Work - base.Ctx.Method638_B(Method4982_A(WireIndex, P_0.field5999_A - ToleranceMm))).Dot(P_1) <= 16f;
		}
		return false;
	}

	private void Method5027_A(Vector2 P_0, double P_1)
	{
		field5927_a = (field5928_B = P_0);
		field5930_C = (field5931_c = P_1);
		field5933_Y = 0f;
	}

	private void Method5028_A(int P_0, Vector2 P_1, double P_2, bool P_3)
	{
		field5924_d = true;
		field5922_d = P_0;
		field5926_A = (field5929_b = P_1);
		field5932_D = P_2;
		field5915_v = 0f;
		List<(double T, Vector2 P)> list = field5885_A;
		field5925_b = (field5931_c = list[list.Count - 1].T);
		field5933_Y = Mathf.Max(field5933_Y, (Work - field5927_a).Dot(Method4983_b(WireIndex)));
		if (!P_3)
		{
			field5910_T = Method5019_A(WireIndex, P_1);
		}
		field5937_aA = field5910_T;
		Flicked = true;
		float num = (LastLungeUp = 0f);
		float lastLunge = (LastLungeSide = num);
		LastLunge = lastLunge;
		LastLungeJawDeg = 22f;
		LastJerk = Jerked.None;
		field5947_aE = 1.2f;
	}

	private void Method5029_I()
	{
		if (!field5923_D)
		{
			return;
		}
		if (field5924_d)
		{
			Method5024_a(Work);
			float b = (Work - field5926_A).Dot(Method4983_b(WireIndex));
			if (Mathf.Max(field5933_Y, b) >= 32f || Method5030_i() >= NeedSpeed)
			{
				Method5031_J();
				return;
			}
			field5924_d = false;
			field5915_v = 0f;
		}
		field5923_D = false;
		field5934_y = 0f;
		base.Ctx.Hands.Right.Method802_A(0f);
	}

	private float Method5030_i()
	{
		float num = Mathf.Max(field5915_v, Method5023_E(field5922_d));
		List<(double T, Vector2 P)> list = field5885_A;
		double num2 = list[list.Count - 1].T - field5932_D;
		if (num2 > 0.004)
		{
			float a = num;
			List<(double T, Vector2 P)> list2 = field5885_A;
			num = Mathf.Max(a, (list2[list2.Count - 1].P - field5929_b).Length() / (float)num2);
		}
		return num;
	}

	private void Method5031_J()
	{
		field5978_A?.Method5090_A("jerk");
		Method5032_j();
		field5978_A?.Method5092_B((Last == Outcome.Weak) ? "weak jerk" : null);
	}

	private void Method5032_j()
	{
		Type666_b current = Current;
		Vector2 with = Method4983_b(WireIndex);
		List<(double T, Vector2 P)> list = field5885_A;
		Vector2 vector = list[list.Count - 1].P - field5926_A;
		float num = vector.Dot(with);
		float num2 = Method5030_i();
		float num3 = ((vector.Length() > 1f) ? Mathf.RadToDeg(Mathf.Abs(Mathf.Atan2(with.Cross(vector), with.Dot(vector)))) : 0f);
		float needSpeed = NeedSpeed;
		bool fullPullStrips = FullPullStrips;
		field5923_D = (field5924_d = false);
		field5885_A.Clear();
		field5915_v = (field5934_y = 0f);
		LastSpeed = (field5935_Z = num2);
		LastSlant = num3;
		field5914_V = 1.1f;
		base.Ctx.Hands.Right.Method802_A(0f);
		if (current == null || current.field6003_A)
		{
			return;
		}
		_ = Method4982_A(WireIndex, field5910_T) + Vector3.Up * 0.012f;
		bool flag = num >= 56f && num2 >= needSpeed;
		bool flag2 = fullPullStrips && num >= 109.5f;
		if (!flag && !flag2)
		{
			current.field6006_a++;
			WeakJerks++;
			Last = Outcome.Weak;
			LastFail = ((!fullPullStrips && num2 < needSpeed) ? Fail.Slow : Fail.Short);
			Method5057_A(Jerked.Weak, vector, num);
			field5978_A?.Method5091_a("pliers");
			base.Ctx.Method655_A((LastFail == Fail.Slow) ? Type870_c.Method6855_b("KURANG CEPAT") : Type870_c.Method6855_b("KURANG JAUH"), Type1419_p.field13950_h, Method4991_a(0.121999994f, Method4992_c(WireIndex), 0.012f), 34);
			base.Ctx.Method663_A("ui_error", -10f);
			field5978_A?.Method5091_a("feedback");
			if (current.field6006_a >= RescueAfter)
			{
				current.field6005_B = true;
			}
			Method5018_a(current);
			field5913_u = 0.25f;
			return;
		}
		LastFail = Fail.None;
		if (!flag)
		{
			field5935_Z = needSpeed;
		}
		bool flag3 = !current.field6005_B && ((SlantTolerance > 0f && num3 > SlantTolerance) || (MaxFlickSpeed > 0f && num2 > MaxFlickSpeed));
		float num4 = Mathf.Abs(field5910_T - current.field5999_A);
		bool flag4 = num4 <= ToleranceMm;
		float num5 = (flag4 ? 1f : Type1078_Z.Method10150_A(num4, ToleranceMm, ToleranceMm + 6f, 0.9f, 0.4f));
		float num6 = (flag3 ? 0.6f : 1f) - 0.05f * (float)Mathf.Max(0, current.field6006_a - 1);
		current.field6000_a = field5910_T;
		current.field6001_B = num2;
		current.field6002_b = num3;
		current.field6004_a = flag3;
		current.field6003_A = true;
		current.field6007_C = Mathf.Clamp(num5 * num6, 0.2f, 1f);
		Last = (flag3 ? Outcome.Torn : Outcome.Clean);
		Method5057_A((!flag3) ? Jerked.Clean : ((MaxFlickSpeed > 0f && num2 > MaxFlickSpeed) ? Jerked.TooHard : Jerked.Slanted), vector, num);
		field5978_A?.Method5091_a("pliers");
		float num7 = field5910_T * 0.0025714287f;
		Method5003_A(0.0034f, current.field5998_A, Method4990_A(0.072f - num7 + field5936_z, current.field6008_c), Method4990_A(0.072f + field5936_z, current.field6008_c), new Vector3(0.32f, 0.16f, current.field6008_c * 3f));
		field5936_z = 0f;
		if (field5938_C != null && GodotObject.IsInstanceValid(field5938_C))
		{
			MeshInstance3D meshInstance3D = field5938_C;
			bool visible = (field5939_c.Visible = false);
			meshInstance3D.Visible = visible;
		}
		field5978_A?.Method5091_a("chip");
		Method5000_F();
		field5978_A?.Method5091_a("wires");
		base.Ctx.Method663_A("tab_release", -6f, 1.2f);
		field5978_A?.Method5091_a("sound");
		Vector3 vector2 = Method4980_a(WireIndex);
		if (flag3)
		{
			base.Ctx.Method656_A(Hit.Miss, vector2, Type870_c.Method6855_b("SERABUT PUTUS!"));
			base.Ctx.Hud.Method919_C((MaxFlickSpeed > 0f && num2 > MaxFlickSpeed) ? Type870_c.Method6859_A("Sentakannya terlalu keras: isolasi yang getas ikut menarik {0}. Cukup sampai busur tenaga {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("serabut tembaga"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("hijau"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("Sentakannya miring: rahang tang memotong {0}. Sentak lurus searah kawat.", BenchHud.Method874_A(Type870_c.Method6855_b("serabut tembaga"), Type1419_p.field13947_G)));
		}
		else
		{
			base.Ctx.Method660_A(vector2 + Vector3.Up * 0.003f, new Color("#FFD9A0"), 0.03f);
			int b = Mathf.RoundToInt(num4);
			base.Ctx.Method656_A((!flag4) ? ((num4 <= ToleranceMm + 2.5f) ? Hit.Good : Hit.Ok) : Hit.Perfect, vector2, flag4 ? Type870_c.Method6855_b("TERKUPAS RAPI!") : ((field5910_T > current.field5999_A) ? Type870_c.Method6859_A("KEPANJANGAN {0} mm", Mathf.Max(1, b)) : Type870_c.Method6859_A("KEPENDEKAN {0} mm", Mathf.Max(1, b))));
		}
		field5978_A?.Method5091_a("feedback");
		field5913_u = 0.6f;
	}

	private static Vector3 Method5050_A(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3)
	{
		Vector3 vector = P_1 - P_0;
		Vector3 vector2 = P_0 - P_2;
		vector -= P_3 * P_3.Dot(vector);
		vector2 -= P_3 * P_3.Dot(vector2);
		float num = vector.LengthSquared();
		float num2 = ((num < 1E-12f) ? 0f : Mathf.Clamp((0f - vector2.Dot(vector)) / num, 0f, 1f));
		return vector2 + vector * num2;
	}

	private void Method5051_A(out Vector3 P_0, out Vector3 P_1, out Vector3 P_2, out Vector3 P_3, out Vector3 P_4, out float P_5)
	{
		Type86_g right = base.Ctx.Hands.Right;
		bool flag = State == Stage.Strip && Current != null;
		P_4 = (flag ? Method4982_A(WireIndex, field5910_T) : Method4991_a((field5920_c >= 0 || field5913_u > 0f) ? field5946_ad : field5909_s));
		P_5 = (flag ? 0.0033f : 0.008f);
		Transform3D globalTransform = right.JawA.GlobalTransform;
		Transform3D globalTransform2 = right.JawB.GlobalTransform;
		P_0 = globalTransform * new Vector3(0.0004f, -0.0345f, 0f);
		P_1 = globalTransform * new Vector3(0.0004f, -0.006f, 0f);
		P_2 = globalTransform2 * new Vector3(-0.0004f, -0.0345f, 0f);
		P_3 = globalTransform2 * new Vector3(-0.0004f, -0.006f, 0f);
	}

	public bool Method5052_A(out float P_0, out float P_1)
	{
		P_0 = (P_1 = 0f);
		if (!HasJaws || !JigReady)
		{
			return false;
		}
		Method5051_A(out var vector, out var vector2, out var vector3, out var vector4, out var vector5, out var num);
		P_0 = Method5050_A(vector, vector2, vector5, field5953_a).Length() - num;
		P_1 = Method5050_A(vector3, vector4, vector5, field5953_a).Length() - num;
		return true;
	}

	private void Method5054_A(float P_0, float P_1, out float P_2, out float P_3)
	{
		Type677_f type677_f = default(Type677_f);
		type677_f.field6270_A = P_1;
		type677_f.field6271_a = P_0;
		P_2 = (P_3 = 0f);
		if (!base.Ctx.Hands.Right.Method786_A(0f, out var _, out var vector2, out var vector3))
		{
			return;
		}
		Vector3 with = vector2.Cross(vector3).Normalized();
		float num = Mathf.DegToRad(0.5f);
		float num2 = Mathf.DegToRad(44f);
		for (int i = 0; i < 26; i++)
		{
			float num3 = 0.5f * (num + num2);
			Vector3 with2 = vector2 * Mathf.Cos(num3) - vector3 * Mathf.Sin(num3);
			Vector3 with3 = vector2 * Mathf.Sin(num3) + vector3 * Mathf.Cos(num3);
			Vector3 vector4 = new Vector3(field5953_a.Dot(with2), field5953_a.Dot(with3), field5953_a.Dot(with));
			float num4 = 0f - type677_f.field6271_a;
			float num5 = type677_f.field6271_a;
			for (int j = 0; j < 22; j++)
			{
				float num6 = 0.5f * (num4 + num5);
				if (Method5084_A(num3, num6, 1f, vector4, ref type677_f) > Method5084_A(num3, num6, -1f, vector4, ref type677_f))
				{
					num4 = num6;
				}
				else
				{
					num5 = num6;
				}
			}
			P_3 = 0.5f * (num4 + num5);
			if (Method5084_A(num3, P_3, 1f, vector4, ref type677_f) > 0f)
			{
				num2 = num3;
			}
			else
			{
				num = num3;
			}
		}
		P_2 = Mathf.RadToDeg(0.5f * (num + num2));
	}

	private void Method5055_K()
	{
		field5949_aF = (field5951_aG = (field5950_af = (field5952_ag = 0f)));
		if (HasJaws)
		{
			Method5054_A(0.008f, 0.03f, out field5949_aF, out field5950_af);
			Method5054_A(0.0033f, 0.027f, out field5951_aG, out field5952_ag);
			field5949_aF = Mathf.Min(field5949_aF, 21f);
			field5951_aG = Mathf.Min(field5951_aG, 21f);
		}
	}

	private float Method5056_D(float P_0)
	{
		field5946_ad = P_0;
		Type86_g right = base.Ctx.Hands.Right;
		if (!right.HasJaws)
		{
			right.Method804_B(0.004f, 0.12f);
			return 0f;
		}
		field5941_aB = 0.07f;
		field5942_ab = Mathf.Max(field5940_aa, 2f) / 0.07f;
		field5943_aC = 0f;
		if (right.Method786_A(field5940_aa, out var _, out var vector2, out var _))
		{
			right.Method787_A(-vector2 * 0.007f + Vector3.Down * 0.0025f);
		}
		return 0.07f;
	}

	private void Method5057_A(Jerked P_0, Vector2 P_1, float P_2)
	{
		Type86_g right = base.Ctx.Hands.Right;
		LastJerk = P_0;
		if (!right.HasJaws)
		{
			return;
		}
		Vector2 vector = ((P_1.Length() > 1f) ? P_1.Normalized() : Vector2.Right);
		Vector3 vector2 = (field5953_a * vector.X + (base.Ctx.Method627_A(Vector3.Back) - base.Ctx.Method627_A(Vector3.Zero)).Normalized() * vector.Y).Normalized();
		field5948_ae = field5951_aG;
		if (P_0 == Jerked.Weak)
		{
			field5944_ac = 0f;
			field5945_aD = 0.22f;
			field5947_aE = Mathf.Min(field5947_aE, 0.2f);
			right.Method787_A(vector2 * 0.003f);
			return;
		}
		field5947_aE = 0.47f;
		float num = Method4984_C(WireIndex);
		float num2 = Mathf.Clamp(P_2 / num, 0.016f, 0.034f);
		field5954_B = vector2 * num2;
		field5944_ac = 0.32f;
		field5945_aD = 0f;
		switch (P_0)
		{
		case Jerked.TooHard:
			field5954_B = vector2 * (num2 + 0.016f) + Vector3.Up * 0.014f;
			right.Method787_A(vector2 * 0.007f + Vector3.Up * 0.003f, 300f);
			break;
		case Jerked.Slanted:
			field5948_ae = 0f;
			right.Method787_A(vector2 * 0.005f + (vector2 - field5953_a * vector2.Dot(field5953_a)) * 0.012f, 420f);
			break;
		default:
			right.Method787_A(vector2 * 0.005f, 420f);
			break;
		}
	}

	private void Method5058_d(float P_0)
	{
		bool flag = !JigReady || base.Ctx == null;
		if (!flag)
		{
			Stage state = State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		Type86_g right = base.Ctx.Hands.Right;
		bool hasJaws = right.HasJaws;
		if (field5945_aD > 0f)
		{
			field5945_aD -= P_0;
		}
		if (field5947_aE > 0f)
		{
			field5947_aE -= P_0;
			Vector3 vector = base.Ctx.Method628_a(right.Tip) - field5955_b;
			LastLunge = Mathf.Max(LastLunge, vector.X);
			if (!field5923_D && field5944_ac > 0.128f)
			{
				LastLungeSide = Mathf.Max(LastLungeSide, Mathf.Abs(vector.Z));
				LastLungeUp = Mathf.Max(LastLungeUp, vector.Y);
				LastLungeJawDeg = Mathf.Min(LastLungeJawDeg, right.JawDeg);
			}
		}
		float num = 0f;
		float num2 = 0f;
		bool flag3 = true;
		float num3;
		float num4;
		Vector3 vector2;
		float to;
		float num5;
		if (State == Stage.Cut)
		{
			num3 = 0.03f;
			num4 = field5950_af;
			if (field5920_c >= 1)
			{
				vector2 = Method4991_a(-0.018000007f);
				num2 = 0.024f;
				to = WireHoverDeg;
				num5 = 0.012f;
				flag3 = hasJaws;
			}
			else if (field5920_c == 0 || field5913_u > 0f)
			{
				vector2 = Method4991_a(field5946_ad);
				to = 22f;
				num5 = 0f;
				flag3 = hasJaws && CutTried;
				if (!CutTried)
				{
					vector2 = Method4991_a(field5909_s);
					flag3 = hasJaws;
				}
			}
			else
			{
				vector2 = Method4991_a(field5909_s);
				to = (field5923_D ? field5949_aF : 22f);
				num5 = 0.008f + (field5923_D ? 0.001f : 0.006f);
			}
		}
		else
		{
			Type666_b current = Current;
			if (current == null)
			{
				return;
			}
			num3 = 0.027f;
			num4 = field5952_ag;
			vector2 = Method4982_A(WireIndex, field5910_T);
			num5 = (field5923_D ? 0.0035f : 0.009f);
			to = (field5923_D ? field5951_aG : ((field5944_ac > 0.096f) ? field5948_ae : WireHoverDeg));
			if (field5945_aD > 0f)
			{
				to = 22f;
			}
			float num6 = Method4984_C(WireIndex);
			if (field5924_d)
			{
				float num7 = Mathf.Max(0f, (Work - field5926_A).Dot(Method4983_b(WireIndex))) / num6;
				vector2 += field5953_a * (hasJaws ? Mathf.Min(num7 * 0.25f, 0.006f) : num7);
			}
			else if (field5944_ac > 0f)
			{
				field5944_ac -= P_0;
				float num8 = Mathf.Clamp(field5944_ac / 0.128f, 0f, 1f);
				vector2 += field5954_B * num8;
				if (current.field6003_A)
				{
					num2 = 0.024f * (1f - num8);
				}
			}
			else if (current.field6003_A)
			{
				num2 = 0.024f;
			}
			if (!hasJaws && !field5923_D && Busy)
			{
				flag3 = false;
			}
		}
		if (!hasJaws)
		{
			if (flag3)
			{
				right.Method799_A(vector2 + Vector3.Up * num5);
			}
			return;
		}
		if (field5941_aB > 0f)
		{
			field5941_aB -= P_0;
			field5940_aa = Mathf.MoveToward(field5940_aa, 0f, field5942_ab * P_0);
			if (field5941_aB <= 0f)
			{
				field5940_aa = 0f;
				field5943_aC = 0.18f;
			}
		}
		else if (field5943_aC > 0f)
		{
			field5943_aC -= P_0;
			field5940_aa = 0f;
		}
		else
		{
			field5940_aa = Mathf.Lerp(field5940_aa, to, Type1078_Z.Method10151_A((field5945_aD > 0f || (field5944_ac > 0f && field5948_ae <= 0f)) ? 30f : 15f, P_0));
		}
		right.Method784_A(field5940_aa);
		BackedOff = num2 > 0.012f;
		if (flag3 && right.Method786_A(field5940_aa, out var vector3, out var vector4, out var vector5))
		{
			right.Method799_A(vector2 + Vector3.Up * num - (vector3 + vector4 * (num3 + num2) + vector5 * num4 * Mathf.Clamp(field5940_aa / Mathf.Max(1f, (State == Stage.Cut) ? field5949_aF : field5951_aG), 0f, 1f)));
		}
	}

	private void Method5059_k()
	{
		State = Stage.Fit;
		field5921_D = 0;
		field5911_t = 0.45f;
		float num = (CutScore + field5884_A.Sum((Type666_b P_0) => P_0.field6007_C)) / (float)(1 + field5884_A.Count);
		field5917_w = Mathf.Max(0.15f, num - ((field5899_A != null) ? 0f : Method5672_a(field5916_W, 0.15f)));
		base.Ctx.Hud.Method884_A(2);
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(null);
		field5899_A?.Method5183_a();
		if (field5898_A != null && GodotObject.IsInstanceValid(field5898_A))
		{
			field5898_A.QueueFree();
		}
		field5898_A = null;
		base.Ctx.PointerLift = Vector2.Zero;
		base.Ctx.Hud.Method928_a(true);
		field5978_A?.Method5091_a("hud");
		Type86_g right = base.Ctx.Hands.Right;
		right.field901_C = 1f;
		right.field900_b = 0.065f;
		field5940_aa = (field5941_aB = (field5943_aC = (field5944_ac = 0f)));
		BackedOff = false;
		right.Method784_A(0f);
		right.Method778_A(false);
		field5978_A?.Method5091_a("grip");
		right.Method798_b();
		right.Method800_a();
	}

	private void Method5060_E(float P_0)
	{
		field5911_t -= P_0;
		if (field5911_t > 0f)
		{
			return;
		}
		switch (field5921_D++)
		{
		case 0:
			base.Ctx.Scene.Method1412_A(null);
			if (field5889_B != null && GodotObject.IsInstanceValid(field5889_B))
			{
				base.Ctx.Method684_c(field5889_B);
			}
			if (field5890_b != null && GodotObject.IsInstanceValid(field5890_b))
			{
				field5890_b.QueueFree();
			}
			if (field5892_c != null && GodotObject.IsInstanceValid(field5892_c))
			{
				field5892_c.QueueFree();
			}
			field5889_B = (field5890_b = (field5892_c = null));
			field5938_C = (field5939_c = null);
			field5886_A.Clear();
			JigReady = false;
			base.Ctx.Method680_A(false);
			field5911_t = 0.6f;
			break;
		case 1:
		{
			base.Ctx.Fault.Method1892_B(false);
			Vector3 vector = ((field5887_A != null && GodotObject.IsInstanceValid(field5887_A)) ? base.Ctx.Method643_A(field5887_A) : (base.Ctx.Method630_B("device") + Vector3.Up * 0.02f));
			if (field5887_A != null && GodotObject.IsInstanceValid(field5887_A))
			{
				field5887_A.Position = base.Ctx.Fault.Method1876_a(field5887_A).Origin + Vector3.Up * 0.05f;
				base.Ctx.Method670_A(field5887_A, 0.32f);
				base.Ctx.Method660_A(vector + Vector3.Up * 0.004f, new Color("#FFD9A0"), 0.04f);
			}
			base.Ctx.Method655_A(Type870_c.Method6855_b("TERPASANG!"), Type1419_p.field13945_F, vector + Vector3.Up * 0.014f, 34);
			base.Ctx.Method663_A("part_snap", -2f);
			base.Ctx.Hud.Method884_A(3);
			field5911_t = 1.35f;
			break;
		}
		default:
			State = Stage.Done;
			field5978_A?.Method5090_A("result");
			Method5656_A(field5917_w);
			field5978_A?.Method5092_B();
			break;
		}
	}

	private void Method5061_A(string P_0, Vector3 P_1)
	{
		if (!(field5912_U > 0f))
		{
			field5912_U = 0.7f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, P_1, 30);
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public static Vector2[] Method5062_A(StripGame P_0, int P_1 = 6, float P_2 = 0f)
	{
		if (P_0 == null || P_0.State != Stage.Strip || P_0.Current == null || !P_0.JigReady)
		{
			return Array.Empty<Vector2>();
		}
		int wireIndex = P_0.WireIndex;
		Vector2 vector = P_0.Ctx.Method638_B(P_0.Method4982_A(wireIndex, P_0.Current.field5999_A + P_2)) - P_0.Lift;
		Vector2 to = vector + P_0.Method4983_b(wireIndex) * 134f;
		P_1 = Mathf.Max(1, P_1);
		Vector2[] array = new Vector2[P_1 + 1];
		for (int i = 0; i <= P_1; i++)
		{
			array[i] = vector.Lerp(to, (float)i / (float)P_1);
		}
		return array;
	}

	public static float Method5063_A(StripGame P_0)
	{
		if (P_0 != null)
		{
			if (!(P_0.MaxFlickSpeed > 0f))
			{
				return P_0.MinFlickSpeed * 1.7f;
			}
			return Mathf.Sqrt(P_0.MinFlickSpeed * P_0.MaxFlickSpeed);
		}
		return 0f;
	}

	public static float Method5064_a(StripGame P_0)
	{
		if (P_0 != null)
		{
			return 134f / Mathf.Max(1f, Method5063_A(P_0));
		}
		return 0f;
	}

	public static Vector2 Method5065_A(StripGame P_0, float P_1 = 0f)
	{
		return P_0.Ctx.Method638_B(P_0.Method4991_a(P_0.field5906_R + P_1 * 0.0025714287f)) - P_0.Lift;
	}

	public static Vector2 Method5066_B(StripGame P_0)
	{
		return P_0.Ctx.Method638_B(P_0.Method4991_a(Mathf.Max(P_0.MinCutU + 0.004f, P_0.field5906_R - 0.03f))) - P_0.Lift;
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (!(P_0 is InputEventMouseButton inputEventMouseButton) || inputEventMouseButton.ButtonIndex != MouseButton.Left)
		{
			return;
		}
		if (inputEventMouseButton.Pressed)
		{
			switch (State)
			{
			case Stage.Pick:
				field5978_A?.Method5090_A("pick");
				Method4989_C();
				field5978_A?.Method5092_B();
				break;
			case Stage.Cut:
				Method5011_G();
				break;
			case Stage.Strip:
				Method5020_h();
				break;
			}
		}
		else if (State == Stage.Cut)
		{
			Method5013_g();
		}
		else if (State == Stage.Strip)
		{
			Method5029_I();
		}
	}

	public override void Virtual_A(double P_0)
	{
		Type669_D type669_D = field5978_A;
		if (type669_D == null)
		{
			Method5071_e((float)P_0);
			return;
		}
		Type669_D.Phase phase;
		if (field5924_d)
		{
			phase = Type669_D.Phase.Pull;
		}
		else
		{
			Type669_D.Phase phase2;
			if (field5923_D)
			{
				phase2 = Type669_D.Phase.Hold;
			}
			else
			{
				bool flag = JigReady;
				if (flag)
				{
					Stage state = State;
					bool flag2 = (uint)(state - 1) <= 1u;
					flag = flag2;
				}
				phase2 = ((!flag || Busy) ? Type669_D.Phase.Busy : Type669_D.Phase.Hover);
			}
			phase = phase2;
		}
		Type669_D.Phase phase3 = phase;
		int count = type669_D.field6027_A.Count;
		type669_D.field6035_C = (type669_D.field6036_c = 0L);
		long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
		long timestamp = Stopwatch.GetTimestamp();
		Method5071_e((float)P_0);
		long timestamp2 = Stopwatch.GetTimestamp();
		type669_D.Method5089_A((type669_D.field6027_A.Count != count) ? Type669_D.Phase.Event : phase3, timestamp2 - timestamp, GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread);
	}

	private void Method5071_e(float P_0)
	{
		field5912_U -= P_0;
		field5914_V = Mathf.Max(0f, field5914_V - P_0);
		Method5004_a(P_0);
		switch (State)
		{
		case Stage.Pick:
			if (field5888_a == null)
			{
				field5911_t -= P_0;
				if (field5911_t <= 0f && base.Ctx.CurrentTool == "tang")
				{
					field5978_A?.Method5090_A("mat");
					Method4993_c();
					field5978_A?.Method5092_B();
				}
			}
			break;
		case Stage.Cut:
			Method5012_B(P_0);
			break;
		case Stage.Strip:
			Method5025_c(P_0);
			break;
		case Stage.Fit:
			Method5060_E(P_0);
			break;
		}
		Type669_D type669_D = field5978_A;
		if (type669_D != null)
		{
			long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
			long timestamp = Stopwatch.GetTimestamp();
			Method5058_d(P_0);
			type669_D.field6035_C = Stopwatch.GetTimestamp() - timestamp;
			type669_D.field6036_c = GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread;
		}
		else
		{
			Method5058_d(P_0);
		}
		Method5002_A(P_0);
		if (field5913_u > 0f)
		{
			field5913_u = Mathf.Max(0f, field5913_u - P_0);
		}
		if (field5892_c != null && GodotObject.IsInstanceValid(field5892_c))
		{
			field5892_c.GlobalPosition = base.Ctx.Hands.Right.Tip;
		}
		field5899_A?.Method5181_A(P_0);
	}

	public override void Virtual_a()
	{
		field5899_A?.Method5184_B();
		if (field5898_A != null && GodotObject.IsInstanceValid(field5898_A))
		{
			field5898_A.QueueFree();
		}
		field5898_A = null;
		if (base.Ctx != null)
		{
			base.Ctx.PointerLift = Vector2.Zero;
		}
		if (JigReady)
		{
			Type86_g type86_g = base.Ctx?.Hands?.Right;
			if (type86_g != null && GodotObject.IsInstanceValid(type86_g))
			{
				type86_g.Method784_A(0f);
				type86_g.Method778_A(false);
				type86_g.Method798_b();
			}
		}
		if (field5890_b != null && GodotObject.IsInstanceValid(field5890_b))
		{
			field5890_b.QueueFree();
		}
		if (field5892_c != null && GodotObject.IsInstanceValid(field5892_c))
		{
			field5892_c.QueueFree();
		}
		field5890_b = (field5892_c = null);
		field5938_C = (field5939_c = null);
		field5886_A.Clear();
		JigReady = false;
		if (!base.Finished)
		{
			base.Ctx?.Fault?.Method1892_B(true);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(64)
		{
			new MethodInfo(Type673_d.field6060_A, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type673_d.field6061_a, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6062_B, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6063_b, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6064_C, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "mm", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6065_c, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6066_D, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6067_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6068_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6069_e, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "u", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "dz", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "dy", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6070_F, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "u", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "dz", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "dy", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6071_f, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6072_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6073_g, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MeshInstance3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "rough", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "metal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6074_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "rod", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MeshInstance3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "thick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6075_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6076_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6077_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6078_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6079_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6080_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6081_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "vel", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "push", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6082_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6083_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6084_M, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6085_m, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6086_N, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6087_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6088_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6089_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6090_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "u", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6091_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6092_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6093_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6094_R, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "wire", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "canvas", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6095_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6096_S, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6097_s, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "j", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6098_T, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6099_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6100_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6101_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "now", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6102_V, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "snap", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6103_v, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6104_W, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6105_w, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6106_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6107_x, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6108_Y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6109_y, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "u", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6110_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "how", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "disp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "travel", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6111_z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6112_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type673_d.field6113_aa, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6114_aB, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6115_ab, new PropertyInfo(Variant.Type.PackedVector2Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Int, "steps", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "offMm", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6116_aC, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type673_d.field6117_ac, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type673_d.field6118_aD, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "offMm", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6119_ad, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type673_d.field6120_aE, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type673_d.field6121_ae, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6122_aF, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type673_d.field6123_af, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type673_d.field6060_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<double>(Method4896_b());
			return true;
		}
		if (method == Type673_d.field6061_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4979_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6062_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4980_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6063_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4981_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6064_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4982_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type673_d.field6065_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method4983_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6066_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4984_C(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6067_d && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6068_E && P_1.Count == 0)
		{
			Method4989_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6069_e && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4990_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type673_d.field6070_F && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4991_a(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type673_d.field6071_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4992_c(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6072_G && P_1.Count == 0)
		{
			Method4993_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6073_g && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method4994_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4])));
			return true;
		}
		if (method == Type673_d.field6074_H && P_1.Count == 4)
		{
			Method4995_A(VariantUtils.ConvertTo<MeshInstance3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6075_h && P_1.Count == 0)
		{
			Method4996_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6076_I && P_1.Count == 0)
		{
			Method4997_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6077_i && P_1.Count == 0)
		{
			Method4998_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6078_J && P_1.Count == 0)
		{
			Method4999_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6079_j && P_1.Count == 0)
		{
			Method5000_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6080_K && P_1.Count == 1)
		{
			Method5002_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6081_k && P_1.Count == 7)
		{
			Method5003_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<Vector3>(in P_1[3]), VariantUtils.ConvertTo<Vector3>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5]), VariantUtils.ConvertTo<Vector3>(in P_1[6]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6082_L && P_1.Count == 1)
		{
			Method5004_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6083_l && P_1.Count == 0)
		{
			Method5005_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6084_M && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5007_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6085_m && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5008_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type673_d.field6086_N && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5010_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type673_d.field6087_n && P_1.Count == 0)
		{
			Method5011_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6088_O && P_1.Count == 1)
		{
			Method5012_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6089_o && P_1.Count == 0)
		{
			Method5013_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6090_P && P_1.Count == 1)
		{
			Method5014_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6091_p && P_1.Count == 1)
		{
			Method5015_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6092_Q && P_1.Count == 1)
		{
			Method5016_D(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6093_q && P_1.Count == 0)
		{
			Method5017_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6094_R && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5019_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type673_d.field6095_r && P_1.Count == 0)
		{
			Method5020_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6096_S && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method5021_d(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6097_s && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5022_a(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type673_d.field6098_T && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5023_E(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6099_t && P_1.Count == 1)
		{
			Method5024_a(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6100_U && P_1.Count == 1)
		{
			Method5025_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6101_u && P_1.Count == 2)
		{
			Method5027_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<double>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6102_V && P_1.Count == 4)
		{
			Method5028_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<double>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6103_v && P_1.Count == 0)
		{
			Method5029_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6104_W && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5030_i());
			return true;
		}
		if (method == Type673_d.field6105_w && P_1.Count == 0)
		{
			Method5031_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6106_X && P_1.Count == 0)
		{
			Method5032_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6107_x && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method5050_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<Vector3>(in P_1[3])));
			return true;
		}
		if (method == Type673_d.field6108_Y && P_1.Count == 0)
		{
			Method5055_K();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6109_y && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5056_D(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6110_Z && P_1.Count == 3)
		{
			Method5057_A(VariantUtils.ConvertTo<Jerked>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6111_z && P_1.Count == 1)
		{
			Method5058_d(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6112_aA && P_1.Count == 0)
		{
			Method5059_k();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6113_aa && P_1.Count == 1)
		{
			Method5060_E(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6114_aB && P_1.Count == 2)
		{
			Method5061_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6115_ab && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method5062_A(VariantUtils.ConvertTo<StripGame>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type673_d.field6116_aC && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5063_A(VariantUtils.ConvertTo<StripGame>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6117_ac && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5064_a(VariantUtils.ConvertTo<StripGame>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6118_aD && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method5065_A(VariantUtils.ConvertTo<StripGame>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type673_d.field6119_ad && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method5066_B(VariantUtils.ConvertTo<StripGame>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6120_aE && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6121_ae && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6122_aF && P_1.Count == 1)
		{
			Method5071_e(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6123_af && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method5075_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type673_d.field6060_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<double>(Method4896_b());
			return true;
		}
		if (method == Type673_d.field6073_g && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method4994_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4])));
			return true;
		}
		if (method == Type673_d.field6074_H && P_1.Count == 4)
		{
			Method4995_A(VariantUtils.ConvertTo<MeshInstance3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type673_d.field6085_m && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5008_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type673_d.field6107_x && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method5050_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<Vector3>(in P_1[3])));
			return true;
		}
		if (method == Type673_d.field6115_ab && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Vector2[]>(Method5062_A(VariantUtils.ConvertTo<StripGame>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type673_d.field6116_aC && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5063_A(VariantUtils.ConvertTo<StripGame>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6117_ac && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5064_a(VariantUtils.ConvertTo<StripGame>(in P_1[0])));
			return true;
		}
		if (method == Type673_d.field6118_aD && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method5065_A(VariantUtils.ConvertTo<StripGame>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type673_d.field6119_ad && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method5066_B(VariantUtils.ConvertTo<StripGame>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type673_d.field6060_A)
		{
			return true;
		}
		if (method == Type673_d.field6061_a)
		{
			return true;
		}
		if (method == Type673_d.field6062_B)
		{
			return true;
		}
		if (method == Type673_d.field6063_b)
		{
			return true;
		}
		if (method == Type673_d.field6064_C)
		{
			return true;
		}
		if (method == Type673_d.field6065_c)
		{
			return true;
		}
		if (method == Type673_d.field6066_D)
		{
			return true;
		}
		if (method == Type673_d.field6067_d)
		{
			return true;
		}
		if (method == Type673_d.field6068_E)
		{
			return true;
		}
		if (method == Type673_d.field6069_e)
		{
			return true;
		}
		if (method == Type673_d.field6070_F)
		{
			return true;
		}
		if (method == Type673_d.field6071_f)
		{
			return true;
		}
		if (method == Type673_d.field6072_G)
		{
			return true;
		}
		if (method == Type673_d.field6073_g)
		{
			return true;
		}
		if (method == Type673_d.field6074_H)
		{
			return true;
		}
		if (method == Type673_d.field6075_h)
		{
			return true;
		}
		if (method == Type673_d.field6076_I)
		{
			return true;
		}
		if (method == Type673_d.field6077_i)
		{
			return true;
		}
		if (method == Type673_d.field6078_J)
		{
			return true;
		}
		if (method == Type673_d.field6079_j)
		{
			return true;
		}
		if (method == Type673_d.field6080_K)
		{
			return true;
		}
		if (method == Type673_d.field6081_k)
		{
			return true;
		}
		if (method == Type673_d.field6082_L)
		{
			return true;
		}
		if (method == Type673_d.field6083_l)
		{
			return true;
		}
		if (method == Type673_d.field6084_M)
		{
			return true;
		}
		if (method == Type673_d.field6085_m)
		{
			return true;
		}
		if (method == Type673_d.field6086_N)
		{
			return true;
		}
		if (method == Type673_d.field6087_n)
		{
			return true;
		}
		if (method == Type673_d.field6088_O)
		{
			return true;
		}
		if (method == Type673_d.field6089_o)
		{
			return true;
		}
		if (method == Type673_d.field6090_P)
		{
			return true;
		}
		if (method == Type673_d.field6091_p)
		{
			return true;
		}
		if (method == Type673_d.field6092_Q)
		{
			return true;
		}
		if (method == Type673_d.field6093_q)
		{
			return true;
		}
		if (method == Type673_d.field6094_R)
		{
			return true;
		}
		if (method == Type673_d.field6095_r)
		{
			return true;
		}
		if (method == Type673_d.field6096_S)
		{
			return true;
		}
		if (method == Type673_d.field6097_s)
		{
			return true;
		}
		if (method == Type673_d.field6098_T)
		{
			return true;
		}
		if (method == Type673_d.field6099_t)
		{
			return true;
		}
		if (method == Type673_d.field6100_U)
		{
			return true;
		}
		if (method == Type673_d.field6101_u)
		{
			return true;
		}
		if (method == Type673_d.field6102_V)
		{
			return true;
		}
		if (method == Type673_d.field6103_v)
		{
			return true;
		}
		if (method == Type673_d.field6104_W)
		{
			return true;
		}
		if (method == Type673_d.field6105_w)
		{
			return true;
		}
		if (method == Type673_d.field6106_X)
		{
			return true;
		}
		if (method == Type673_d.field6107_x)
		{
			return true;
		}
		if (method == Type673_d.field6108_Y)
		{
			return true;
		}
		if (method == Type673_d.field6109_y)
		{
			return true;
		}
		if (method == Type673_d.field6110_Z)
		{
			return true;
		}
		if (method == Type673_d.field6111_z)
		{
			return true;
		}
		if (method == Type673_d.field6112_aA)
		{
			return true;
		}
		if (method == Type673_d.field6113_aa)
		{
			return true;
		}
		if (method == Type673_d.field6114_aB)
		{
			return true;
		}
		if (method == Type673_d.field6115_ab)
		{
			return true;
		}
		if (method == Type673_d.field6116_aC)
		{
			return true;
		}
		if (method == Type673_d.field6117_ac)
		{
			return true;
		}
		if (method == Type673_d.field6118_aD)
		{
			return true;
		}
		if (method == Type673_d.field6119_ad)
		{
			return true;
		}
		if (method == Type673_d.field6120_aE)
		{
			return true;
		}
		if (method == Type673_d.field6121_ae)
		{
			return true;
		}
		if (method == Type673_d.field6122_aF)
		{
			return true;
		}
		if (method == Type673_d.field6123_af)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type674_E.field6125_a)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type674_E.field6127_b)
		{
			WireIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6128_C)
		{
			Mixed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6129_c)
		{
			Snap = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6130_D)
		{
			ToolLevel = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6131_d)
		{
			MinFlickSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6132_E)
		{
			MaxFlickSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6134_F)
		{
			AnySpeed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6135_f)
		{
			RescueAfter = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6139_h)
		{
			SlantTolerance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6140_I)
		{
			ToleranceMm = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6141_i)
		{
			CutTolerance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6142_J)
		{
			JigReady = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6146_L)
		{
			CutTried = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6147_l)
		{
			Flicked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6148_M)
		{
			Last = VariantUtils.ConvertTo<Outcome>(in value);
			return true;
		}
		if (name == Type674_E.field6149_m)
		{
			LastFail = VariantUtils.ConvertTo<Fail>(in value);
			return true;
		}
		if (name == Type674_E.field6150_N)
		{
			BurntCuts = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6151_n)
		{
			WeakJerks = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6153_o)
		{
			CutScore = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6154_P)
		{
			LastSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6155_p)
		{
			LastSlant = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6168_W)
		{
			JigBench = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type674_E.field6169_w)
		{
			Zoom = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6189_ag)
		{
			LastLunge = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6190_aH)
		{
			LastLungeSide = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6191_ah)
		{
			LastLungeUp = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6192_aI)
		{
			LastLungeJawDeg = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6193_ai)
		{
			LastJerk = VariantUtils.ConvertTo<Jerked>(in value);
			return true;
		}
		if (name == Type674_E.field6194_aJ)
		{
			BackedOff = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6198_aL)
		{
			field5887_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type674_E.field6199_al)
		{
			field5888_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type674_E.field6200_aM)
		{
			field5889_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type674_E.field6201_am)
		{
			field5890_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type674_E.field6202_aN)
		{
			field5891_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type674_E.field6203_an)
		{
			field5892_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type674_E.field6204_aO)
		{
			field5893_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type674_E.field6205_ao)
		{
			field5894_a = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type674_E.field6206_aP)
		{
			field5895_B = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type674_E.field6207_ap)
		{
			field5896_b = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type674_E.field6208_aQ)
		{
			field5898_A = VariantUtils.ConvertTo<Type678_m>(in value);
			return true;
		}
		if (name == Type674_E.field6209_aq)
		{
			field5900_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6210_aR)
		{
			field5901_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6211_ar)
		{
			field5902_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6212_aS)
		{
			field5903_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6213_as)
		{
			field5904_Q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6214_aT)
		{
			field5905_q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6215_at)
		{
			field5906_R = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6216_aU)
		{
			field5907_r = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6217_au)
		{
			field5908_S = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6218_aV)
		{
			field5909_s = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6219_av)
		{
			field5910_T = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6220_aW)
		{
			field5911_t = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6221_aw)
		{
			field5912_U = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6222_aX)
		{
			field5913_u = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6223_ax)
		{
			field5914_V = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6224_aY)
		{
			field5915_v = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6225_ay)
		{
			field5916_W = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6226_aZ)
		{
			field5917_w = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6227_az)
		{
			field5918_X = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6228_BA)
		{
			field5919_x = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6229_Ba)
		{
			field5920_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6230_BB)
		{
			field5921_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6231_Bb)
		{
			field5922_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type674_E.field6232_BC)
		{
			field5923_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6233_Bc)
		{
			field5924_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type674_E.field6234_BD)
		{
			field5925_b = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type674_E.field6235_Bd)
		{
			field5926_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type674_E.field6236_BE)
		{
			field5927_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type674_E.field6237_Be)
		{
			field5928_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type674_E.field6238_BF)
		{
			field5929_b = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type674_E.field6239_Bf)
		{
			field5930_C = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type674_E.field6240_BG)
		{
			field5931_c = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type674_E.field6241_Bg)
		{
			field5932_D = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type674_E.field6242_BH)
		{
			field5933_Y = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6243_Bh)
		{
			field5934_y = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6244_BI)
		{
			field5935_Z = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6245_Bi)
		{
			field5936_z = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6246_BJ)
		{
			field5937_aA = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6247_Bj)
		{
			field5938_C = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type674_E.field6248_BK)
		{
			field5939_c = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type674_E.field6249_Bk)
		{
			field5940_aa = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6250_BL)
		{
			field5941_aB = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6251_Bl)
		{
			field5942_ab = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6252_BM)
		{
			field5943_aC = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6253_Bm)
		{
			field5944_ac = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6254_BN)
		{
			field5945_aD = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6255_Bn)
		{
			field5946_ad = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6256_BO)
		{
			field5947_aE = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6257_Bo)
		{
			field5948_ae = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6258_BP)
		{
			field5949_aF = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6259_Bp)
		{
			field5950_af = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6260_BQ)
		{
			field5951_aG = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6261_Bq)
		{
			field5952_ag = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type674_E.field6262_BR)
		{
			field5953_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type674_E.field6263_Br)
		{
			field5954_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type674_E.field6264_BS)
		{
			field5955_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type674_E.field6124_A)
		{
			from = StallTravel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6125_a)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from2;
		if (name == Type674_E.field6126_B)
		{
			from2 = WireCount;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type674_E.field6127_b)
		{
			from2 = WireIndex;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type674_E.field6128_C)
		{
			from3 = Mixed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6129_c)
		{
			from3 = Snap;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6130_D)
		{
			from2 = ToolLevel;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type674_E.field6131_d)
		{
			from = MinFlickSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6132_E)
		{
			from = MaxFlickSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6133_e)
		{
			from = AimSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6134_F)
		{
			from3 = AnySpeed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6135_f)
		{
			from2 = RescueAfter;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type674_E.field6136_G)
		{
			from = NeedSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6137_g)
		{
			from = TearSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6138_H)
		{
			from3 = FullPullStrips;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6139_h)
		{
			from = SlantTolerance;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6140_I)
		{
			from = ToleranceMm;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6141_i)
		{
			from = CutTolerance;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6142_J)
		{
			from3 = JigReady;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6143_j)
		{
			from3 = Busy;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6144_K)
		{
			from3 = Holding;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6145_k)
		{
			from3 = Pulling;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6146_L)
		{
			from3 = CutTried;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6147_l)
		{
			from3 = Flicked;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6148_M)
		{
			value = VariantUtils.CreateFrom<Outcome>(Last);
			return true;
		}
		if (name == Type674_E.field6149_m)
		{
			value = VariantUtils.CreateFrom<Fail>(LastFail);
			return true;
		}
		if (name == Type674_E.field6150_N)
		{
			from2 = BurntCuts;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type674_E.field6151_n)
		{
			from2 = WeakJerks;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type674_E.field6152_O)
		{
			from2 = TornWires;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type674_E.field6153_o)
		{
			from = CutScore;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6154_P)
		{
			from = LastSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6155_p)
		{
			from = LastSlant;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6156_Q)
		{
			from = ArcTime;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6157_q)
		{
			from = PeakSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6158_R)
		{
			from = LiveSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6159_r)
		{
			from3 = ArcShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6160_S)
		{
			from3 = ArcNamed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6161_s)
		{
			from = ArcSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6162_T)
		{
			from = Tug;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6163_t)
		{
			from = PullTravel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6164_U)
		{
			from = BiteMm;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6165_u)
		{
			from = DamageMm;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6166_V)
		{
			value = VariantUtils.CreateFrom<Type678_m>(Overlay);
			return true;
		}
		if (name == Type674_E.field6167_v)
		{
			value = VariantUtils.CreateFrom<Node3D>(BurntCord);
			return true;
		}
		Vector3 from4;
		if (name == Type674_E.field6168_W)
		{
			from4 = JigBench;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6169_w)
		{
			from = Zoom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector2 from5;
		if (name == Type674_E.field6170_X)
		{
			from5 = Lift;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type674_E.field6171_x)
		{
			from5 = Work;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type674_E.field6172_Y)
		{
			from4 = CableOutWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6173_y)
		{
			from4 = CableEndWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6174_Z)
		{
			from4 = DamageStartWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6175_z)
		{
			from4 = CutLineWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6176_aA)
		{
			from5 = CutLineScreen;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type674_E.field6177_aa)
		{
			from4 = PliersWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6178_aB)
		{
			from5 = PliersScreen;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type674_E.field6179_ab)
		{
			from4 = CordPoint;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type674_E.field6180_aC)
		{
			from3 = Picking;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6181_ac)
		{
			from = PickRadius;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6182_aD)
		{
			from = MinCutU;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6183_ad)
		{
			from = GrabRadius;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6184_aE)
		{
			from3 = HasJaws;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6185_ae)
		{
			from = JawOpen;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6186_aF)
		{
			from = CableTouchDeg;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6187_af)
		{
			from = WireTouchDeg;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6188_aG)
		{
			from = WireHoverDeg;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6189_ag)
		{
			from = LastLunge;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6190_aH)
		{
			from = LastLungeSide;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6191_ah)
		{
			from = LastLungeUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6192_aI)
		{
			from = LastLungeJawDeg;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6193_ai)
		{
			value = VariantUtils.CreateFrom<Jerked>(LastJerk);
			return true;
		}
		if (name == Type674_E.field6194_aJ)
		{
			from3 = BackedOff;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6195_aj)
		{
			from3 = JawsStraddle;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type674_E.field6196_aK)
		{
			value = VariantUtils.CreateFrom<Rect2>(FlickArea);
			return true;
		}
		if (name == Type674_E.field6197_ak)
		{
			from = FlickEdgeGap;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type674_E.field6198_aL)
		{
			value = VariantUtils.CreateFrom(in field5887_A);
			return true;
		}
		if (name == Type674_E.field6199_al)
		{
			value = VariantUtils.CreateFrom(in field5888_a);
			return true;
		}
		if (name == Type674_E.field6200_aM)
		{
			value = VariantUtils.CreateFrom(in field5889_B);
			return true;
		}
		if (name == Type674_E.field6201_am)
		{
			value = VariantUtils.CreateFrom(in field5890_b);
			return true;
		}
		if (name == Type674_E.field6202_aN)
		{
			value = VariantUtils.CreateFrom(in field5891_C);
			return true;
		}
		if (name == Type674_E.field6203_an)
		{
			value = VariantUtils.CreateFrom(in field5892_c);
			return true;
		}
		if (name == Type674_E.field6204_aO)
		{
			value = VariantUtils.CreateFrom(in field5893_A);
			return true;
		}
		if (name == Type674_E.field6205_ao)
		{
			value = VariantUtils.CreateFrom(in field5894_a);
			return true;
		}
		if (name == Type674_E.field6206_aP)
		{
			value = VariantUtils.CreateFrom(in field5895_B);
			return true;
		}
		if (name == Type674_E.field6207_ap)
		{
			value = VariantUtils.CreateFrom(in field5896_b);
			return true;
		}
		if (name == Type674_E.field6208_aQ)
		{
			value = VariantUtils.CreateFrom(in field5898_A);
			return true;
		}
		if (name == Type674_E.field6209_aq)
		{
			value = VariantUtils.CreateFrom(in field5900_O);
			return true;
		}
		if (name == Type674_E.field6210_aR)
		{
			value = VariantUtils.CreateFrom(in field5901_o);
			return true;
		}
		if (name == Type674_E.field6211_ar)
		{
			value = VariantUtils.CreateFrom(in field5902_P);
			return true;
		}
		if (name == Type674_E.field6212_aS)
		{
			value = VariantUtils.CreateFrom(in field5903_p);
			return true;
		}
		if (name == Type674_E.field6213_as)
		{
			value = VariantUtils.CreateFrom(in field5904_Q);
			return true;
		}
		if (name == Type674_E.field6214_aT)
		{
			value = VariantUtils.CreateFrom(in field5905_q);
			return true;
		}
		if (name == Type674_E.field6215_at)
		{
			value = VariantUtils.CreateFrom(in field5906_R);
			return true;
		}
		if (name == Type674_E.field6216_aU)
		{
			value = VariantUtils.CreateFrom(in field5907_r);
			return true;
		}
		if (name == Type674_E.field6217_au)
		{
			value = VariantUtils.CreateFrom(in field5908_S);
			return true;
		}
		if (name == Type674_E.field6218_aV)
		{
			value = VariantUtils.CreateFrom(in field5909_s);
			return true;
		}
		if (name == Type674_E.field6219_av)
		{
			value = VariantUtils.CreateFrom(in field5910_T);
			return true;
		}
		if (name == Type674_E.field6220_aW)
		{
			value = VariantUtils.CreateFrom(in field5911_t);
			return true;
		}
		if (name == Type674_E.field6221_aw)
		{
			value = VariantUtils.CreateFrom(in field5912_U);
			return true;
		}
		if (name == Type674_E.field6222_aX)
		{
			value = VariantUtils.CreateFrom(in field5913_u);
			return true;
		}
		if (name == Type674_E.field6223_ax)
		{
			value = VariantUtils.CreateFrom(in field5914_V);
			return true;
		}
		if (name == Type674_E.field6224_aY)
		{
			value = VariantUtils.CreateFrom(in field5915_v);
			return true;
		}
		if (name == Type674_E.field6225_ay)
		{
			value = VariantUtils.CreateFrom(in field5916_W);
			return true;
		}
		if (name == Type674_E.field6226_aZ)
		{
			value = VariantUtils.CreateFrom(in field5917_w);
			return true;
		}
		if (name == Type674_E.field6227_az)
		{
			value = VariantUtils.CreateFrom(in field5918_X);
			return true;
		}
		if (name == Type674_E.field6228_BA)
		{
			value = VariantUtils.CreateFrom(in field5919_x);
			return true;
		}
		if (name == Type674_E.field6229_Ba)
		{
			value = VariantUtils.CreateFrom(in field5920_c);
			return true;
		}
		if (name == Type674_E.field6230_BB)
		{
			value = VariantUtils.CreateFrom(in field5921_D);
			return true;
		}
		if (name == Type674_E.field6231_Bb)
		{
			value = VariantUtils.CreateFrom(in field5922_d);
			return true;
		}
		if (name == Type674_E.field6232_BC)
		{
			value = VariantUtils.CreateFrom(in field5923_D);
			return true;
		}
		if (name == Type674_E.field6233_Bc)
		{
			value = VariantUtils.CreateFrom(in field5924_d);
			return true;
		}
		if (name == Type674_E.field6234_BD)
		{
			value = VariantUtils.CreateFrom(in field5925_b);
			return true;
		}
		if (name == Type674_E.field6235_Bd)
		{
			value = VariantUtils.CreateFrom(in field5926_A);
			return true;
		}
		if (name == Type674_E.field6236_BE)
		{
			value = VariantUtils.CreateFrom(in field5927_a);
			return true;
		}
		if (name == Type674_E.field6237_Be)
		{
			value = VariantUtils.CreateFrom(in field5928_B);
			return true;
		}
		if (name == Type674_E.field6238_BF)
		{
			value = VariantUtils.CreateFrom(in field5929_b);
			return true;
		}
		if (name == Type674_E.field6239_Bf)
		{
			value = VariantUtils.CreateFrom(in field5930_C);
			return true;
		}
		if (name == Type674_E.field6240_BG)
		{
			value = VariantUtils.CreateFrom(in field5931_c);
			return true;
		}
		if (name == Type674_E.field6241_Bg)
		{
			value = VariantUtils.CreateFrom(in field5932_D);
			return true;
		}
		if (name == Type674_E.field6242_BH)
		{
			value = VariantUtils.CreateFrom(in field5933_Y);
			return true;
		}
		if (name == Type674_E.field6243_Bh)
		{
			value = VariantUtils.CreateFrom(in field5934_y);
			return true;
		}
		if (name == Type674_E.field6244_BI)
		{
			value = VariantUtils.CreateFrom(in field5935_Z);
			return true;
		}
		if (name == Type674_E.field6245_Bi)
		{
			value = VariantUtils.CreateFrom(in field5936_z);
			return true;
		}
		if (name == Type674_E.field6246_BJ)
		{
			value = VariantUtils.CreateFrom(in field5937_aA);
			return true;
		}
		if (name == Type674_E.field6247_Bj)
		{
			value = VariantUtils.CreateFrom(in field5938_C);
			return true;
		}
		if (name == Type674_E.field6248_BK)
		{
			value = VariantUtils.CreateFrom(in field5939_c);
			return true;
		}
		if (name == Type674_E.field6249_Bk)
		{
			value = VariantUtils.CreateFrom(in field5940_aa);
			return true;
		}
		if (name == Type674_E.field6250_BL)
		{
			value = VariantUtils.CreateFrom(in field5941_aB);
			return true;
		}
		if (name == Type674_E.field6251_Bl)
		{
			value = VariantUtils.CreateFrom(in field5942_ab);
			return true;
		}
		if (name == Type674_E.field6252_BM)
		{
			value = VariantUtils.CreateFrom(in field5943_aC);
			return true;
		}
		if (name == Type674_E.field6253_Bm)
		{
			value = VariantUtils.CreateFrom(in field5944_ac);
			return true;
		}
		if (name == Type674_E.field6254_BN)
		{
			value = VariantUtils.CreateFrom(in field5945_aD);
			return true;
		}
		if (name == Type674_E.field6255_Bn)
		{
			value = VariantUtils.CreateFrom(in field5946_ad);
			return true;
		}
		if (name == Type674_E.field6256_BO)
		{
			value = VariantUtils.CreateFrom(in field5947_aE);
			return true;
		}
		if (name == Type674_E.field6257_Bo)
		{
			value = VariantUtils.CreateFrom(in field5948_ae);
			return true;
		}
		if (name == Type674_E.field6258_BP)
		{
			value = VariantUtils.CreateFrom(in field5949_aF);
			return true;
		}
		if (name == Type674_E.field6259_Bp)
		{
			value = VariantUtils.CreateFrom(in field5950_af);
			return true;
		}
		if (name == Type674_E.field6260_BQ)
		{
			value = VariantUtils.CreateFrom(in field5951_aG);
			return true;
		}
		if (name == Type674_E.field6261_Bq)
		{
			value = VariantUtils.CreateFrom(in field5952_ag);
			return true;
		}
		if (name == Type674_E.field6262_BR)
		{
			value = VariantUtils.CreateFrom(in field5953_a);
			return true;
		}
		if (name == Type674_E.field6263_Br)
		{
			value = VariantUtils.CreateFrom(in field5954_B);
			return true;
		}
		if (name == Type674_E.field6264_BS)
		{
			value = VariantUtils.CreateFrom(in field5955_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type674_E.field6124_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6125_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6126_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6127_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6128_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6129_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6130_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6131_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6132_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6133_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6134_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6135_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6136_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6137_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6138_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6139_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6140_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6141_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6142_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6143_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6144_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6145_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6146_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6147_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6148_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6149_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6150_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6151_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6152_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6153_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6154_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6155_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6156_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6157_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6158_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6159_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6160_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6161_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6162_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6163_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6164_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6165_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6166_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6167_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6168_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6169_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6170_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6171_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6172_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6173_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6174_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6175_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6176_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6177_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6178_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6198_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6199_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6200_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6201_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6202_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6203_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6204_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6205_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6206_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6207_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6208_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6209_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6210_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6211_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6212_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6213_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6214_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6215_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6216_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6217_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6218_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6219_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6220_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6221_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6222_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6223_ax, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6224_aY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6225_ay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6226_aZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6227_az, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6228_BA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6229_Ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6230_BB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6231_Bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6232_BC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6233_Bc, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6234_BD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6235_Bd, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6236_BE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6237_Be, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type674_E.field6238_BF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6239_Bf, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6240_BG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6241_Bg, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6242_BH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6243_Bh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6244_BI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6245_Bi, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6246_BJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6247_Bj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type674_E.field6248_BK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6249_Bk, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6250_BL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6251_Bl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6252_BM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6253_Bm, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6254_BN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6255_Bn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6256_BO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6257_Bo, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6258_BP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6259_Bp, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6260_BQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6261_Bq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6262_BR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6263_Br, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6264_BS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type674_E.field6179_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6180_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6181_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6182_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6183_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6184_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6185_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6186_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6187_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6188_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6189_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6190_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6191_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6192_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type674_E.field6193_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6194_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type674_E.field6195_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type674_E.field6196_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type674_E.field6197_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type674_E.field6125_a, Variant.From<Stage>(State));
		P_0.AddProperty(Type674_E.field6127_b, Variant.From<int>(WireIndex));
		P_0.AddProperty(Type674_E.field6128_C, Variant.From<bool>(Mixed));
		P_0.AddProperty(Type674_E.field6129_c, Variant.From<bool>(Snap));
		P_0.AddProperty(Type674_E.field6130_D, Variant.From<int>(ToolLevel));
		P_0.AddProperty(Type674_E.field6131_d, Variant.From<float>(MinFlickSpeed));
		P_0.AddProperty(Type674_E.field6132_E, Variant.From<float>(MaxFlickSpeed));
		P_0.AddProperty(Type674_E.field6134_F, Variant.From<bool>(AnySpeed));
		P_0.AddProperty(Type674_E.field6135_f, Variant.From<int>(RescueAfter));
		P_0.AddProperty(Type674_E.field6139_h, Variant.From<float>(SlantTolerance));
		P_0.AddProperty(Type674_E.field6140_I, Variant.From<float>(ToleranceMm));
		P_0.AddProperty(Type674_E.field6141_i, Variant.From<float>(CutTolerance));
		P_0.AddProperty(Type674_E.field6142_J, Variant.From<bool>(JigReady));
		P_0.AddProperty(Type674_E.field6146_L, Variant.From<bool>(CutTried));
		P_0.AddProperty(Type674_E.field6147_l, Variant.From<bool>(Flicked));
		P_0.AddProperty(Type674_E.field6148_M, Variant.From<Outcome>(Last));
		P_0.AddProperty(Type674_E.field6149_m, Variant.From<Fail>(LastFail));
		P_0.AddProperty(Type674_E.field6150_N, Variant.From<int>(BurntCuts));
		P_0.AddProperty(Type674_E.field6151_n, Variant.From<int>(WeakJerks));
		P_0.AddProperty(Type674_E.field6153_o, Variant.From<float>(CutScore));
		P_0.AddProperty(Type674_E.field6154_P, Variant.From<float>(LastSpeed));
		P_0.AddProperty(Type674_E.field6155_p, Variant.From<float>(LastSlant));
		P_0.AddProperty(Type674_E.field6168_W, Variant.From<Vector3>(JigBench));
		P_0.AddProperty(Type674_E.field6169_w, Variant.From<float>(Zoom));
		P_0.AddProperty(Type674_E.field6189_ag, Variant.From<float>(LastLunge));
		P_0.AddProperty(Type674_E.field6190_aH, Variant.From<float>(LastLungeSide));
		P_0.AddProperty(Type674_E.field6191_ah, Variant.From<float>(LastLungeUp));
		P_0.AddProperty(Type674_E.field6192_aI, Variant.From<float>(LastLungeJawDeg));
		P_0.AddProperty(Type674_E.field6193_ai, Variant.From<Jerked>(LastJerk));
		P_0.AddProperty(Type674_E.field6194_aJ, Variant.From<bool>(BackedOff));
		P_0.AddProperty(Type674_E.field6198_aL, Variant.From(in field5887_A));
		P_0.AddProperty(Type674_E.field6199_al, Variant.From(in field5888_a));
		P_0.AddProperty(Type674_E.field6200_aM, Variant.From(in field5889_B));
		P_0.AddProperty(Type674_E.field6201_am, Variant.From(in field5890_b));
		P_0.AddProperty(Type674_E.field6202_aN, Variant.From(in field5891_C));
		P_0.AddProperty(Type674_E.field6203_an, Variant.From(in field5892_c));
		P_0.AddProperty(Type674_E.field6204_aO, Variant.From(in field5893_A));
		P_0.AddProperty(Type674_E.field6205_ao, Variant.From(in field5894_a));
		P_0.AddProperty(Type674_E.field6206_aP, Variant.From(in field5895_B));
		P_0.AddProperty(Type674_E.field6207_ap, Variant.From(in field5896_b));
		P_0.AddProperty(Type674_E.field6208_aQ, Variant.From(in field5898_A));
		P_0.AddProperty(Type674_E.field6209_aq, Variant.From(in field5900_O));
		P_0.AddProperty(Type674_E.field6210_aR, Variant.From(in field5901_o));
		P_0.AddProperty(Type674_E.field6211_ar, Variant.From(in field5902_P));
		P_0.AddProperty(Type674_E.field6212_aS, Variant.From(in field5903_p));
		P_0.AddProperty(Type674_E.field6213_as, Variant.From(in field5904_Q));
		P_0.AddProperty(Type674_E.field6214_aT, Variant.From(in field5905_q));
		P_0.AddProperty(Type674_E.field6215_at, Variant.From(in field5906_R));
		P_0.AddProperty(Type674_E.field6216_aU, Variant.From(in field5907_r));
		P_0.AddProperty(Type674_E.field6217_au, Variant.From(in field5908_S));
		P_0.AddProperty(Type674_E.field6218_aV, Variant.From(in field5909_s));
		P_0.AddProperty(Type674_E.field6219_av, Variant.From(in field5910_T));
		P_0.AddProperty(Type674_E.field6220_aW, Variant.From(in field5911_t));
		P_0.AddProperty(Type674_E.field6221_aw, Variant.From(in field5912_U));
		P_0.AddProperty(Type674_E.field6222_aX, Variant.From(in field5913_u));
		P_0.AddProperty(Type674_E.field6223_ax, Variant.From(in field5914_V));
		P_0.AddProperty(Type674_E.field6224_aY, Variant.From(in field5915_v));
		P_0.AddProperty(Type674_E.field6225_ay, Variant.From(in field5916_W));
		P_0.AddProperty(Type674_E.field6226_aZ, Variant.From(in field5917_w));
		P_0.AddProperty(Type674_E.field6227_az, Variant.From(in field5918_X));
		P_0.AddProperty(Type674_E.field6228_BA, Variant.From(in field5919_x));
		P_0.AddProperty(Type674_E.field6229_Ba, Variant.From(in field5920_c));
		P_0.AddProperty(Type674_E.field6230_BB, Variant.From(in field5921_D));
		P_0.AddProperty(Type674_E.field6231_Bb, Variant.From(in field5922_d));
		P_0.AddProperty(Type674_E.field6232_BC, Variant.From(in field5923_D));
		P_0.AddProperty(Type674_E.field6233_Bc, Variant.From(in field5924_d));
		P_0.AddProperty(Type674_E.field6234_BD, Variant.From(in field5925_b));
		P_0.AddProperty(Type674_E.field6235_Bd, Variant.From(in field5926_A));
		P_0.AddProperty(Type674_E.field6236_BE, Variant.From(in field5927_a));
		P_0.AddProperty(Type674_E.field6237_Be, Variant.From(in field5928_B));
		P_0.AddProperty(Type674_E.field6238_BF, Variant.From(in field5929_b));
		P_0.AddProperty(Type674_E.field6239_Bf, Variant.From(in field5930_C));
		P_0.AddProperty(Type674_E.field6240_BG, Variant.From(in field5931_c));
		P_0.AddProperty(Type674_E.field6241_Bg, Variant.From(in field5932_D));
		P_0.AddProperty(Type674_E.field6242_BH, Variant.From(in field5933_Y));
		P_0.AddProperty(Type674_E.field6243_Bh, Variant.From(in field5934_y));
		P_0.AddProperty(Type674_E.field6244_BI, Variant.From(in field5935_Z));
		P_0.AddProperty(Type674_E.field6245_Bi, Variant.From(in field5936_z));
		P_0.AddProperty(Type674_E.field6246_BJ, Variant.From(in field5937_aA));
		P_0.AddProperty(Type674_E.field6247_Bj, Variant.From(in field5938_C));
		P_0.AddProperty(Type674_E.field6248_BK, Variant.From(in field5939_c));
		P_0.AddProperty(Type674_E.field6249_Bk, Variant.From(in field5940_aa));
		P_0.AddProperty(Type674_E.field6250_BL, Variant.From(in field5941_aB));
		P_0.AddProperty(Type674_E.field6251_Bl, Variant.From(in field5942_ab));
		P_0.AddProperty(Type674_E.field6252_BM, Variant.From(in field5943_aC));
		P_0.AddProperty(Type674_E.field6253_Bm, Variant.From(in field5944_ac));
		P_0.AddProperty(Type674_E.field6254_BN, Variant.From(in field5945_aD));
		P_0.AddProperty(Type674_E.field6255_Bn, Variant.From(in field5946_ad));
		P_0.AddProperty(Type674_E.field6256_BO, Variant.From(in field5947_aE));
		P_0.AddProperty(Type674_E.field6257_Bo, Variant.From(in field5948_ae));
		P_0.AddProperty(Type674_E.field6258_BP, Variant.From(in field5949_aF));
		P_0.AddProperty(Type674_E.field6259_Bp, Variant.From(in field5950_af));
		P_0.AddProperty(Type674_E.field6260_BQ, Variant.From(in field5951_aG));
		P_0.AddProperty(Type674_E.field6261_Bq, Variant.From(in field5952_ag));
		P_0.AddProperty(Type674_E.field6262_BR, Variant.From(in field5953_a));
		P_0.AddProperty(Type674_E.field6263_Br, Variant.From(in field5954_B));
		P_0.AddProperty(Type674_E.field6264_BS, Variant.From(in field5955_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type674_E.field6125_a, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type674_E.field6127_b, out var value2))
		{
			WireIndex = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6128_C, out var value3))
		{
			Mixed = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6129_c, out var value4))
		{
			Snap = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6130_D, out var value5))
		{
			ToolLevel = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6131_d, out var value6))
		{
			MinFlickSpeed = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6132_E, out var value7))
		{
			MaxFlickSpeed = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6134_F, out var value8))
		{
			AnySpeed = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6135_f, out var value9))
		{
			RescueAfter = value9.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6139_h, out var value10))
		{
			SlantTolerance = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6140_I, out var value11))
		{
			ToleranceMm = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6141_i, out var value12))
		{
			CutTolerance = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6142_J, out var value13))
		{
			JigReady = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6146_L, out var value14))
		{
			CutTried = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6147_l, out var value15))
		{
			Flicked = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6148_M, out var value16))
		{
			Last = value16.As<Outcome>();
		}
		if (P_0.TryGetProperty(Type674_E.field6149_m, out var value17))
		{
			LastFail = value17.As<Fail>();
		}
		if (P_0.TryGetProperty(Type674_E.field6150_N, out var value18))
		{
			BurntCuts = value18.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6151_n, out var value19))
		{
			WeakJerks = value19.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6153_o, out var value20))
		{
			CutScore = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6154_P, out var value21))
		{
			LastSpeed = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6155_p, out var value22))
		{
			LastSlant = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6168_W, out var value23))
		{
			JigBench = value23.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type674_E.field6169_w, out var value24))
		{
			Zoom = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6189_ag, out var value25))
		{
			LastLunge = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6190_aH, out var value26))
		{
			LastLungeSide = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6191_ah, out var value27))
		{
			LastLungeUp = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6192_aI, out var value28))
		{
			LastLungeJawDeg = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6193_ai, out var value29))
		{
			LastJerk = value29.As<Jerked>();
		}
		if (P_0.TryGetProperty(Type674_E.field6194_aJ, out var value30))
		{
			BackedOff = value30.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6198_aL, out var value31))
		{
			field5887_A = value31.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6199_al, out var value32))
		{
			field5888_a = value32.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6200_aM, out var value33))
		{
			field5889_B = value33.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6201_am, out var value34))
		{
			field5890_b = value34.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6202_aN, out var value35))
		{
			field5891_C = value35.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6203_an, out var value36))
		{
			field5892_c = value36.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6204_aO, out var value37))
		{
			field5893_A = value37.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6205_ao, out var value38))
		{
			field5894_a = value38.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6206_aP, out var value39))
		{
			field5895_B = value39.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6207_ap, out var value40))
		{
			field5896_b = value40.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6208_aQ, out var value41))
		{
			field5898_A = value41.As<Type678_m>();
		}
		if (P_0.TryGetProperty(Type674_E.field6209_aq, out var value42))
		{
			field5900_O = value42.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6210_aR, out var value43))
		{
			field5901_o = value43.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6211_ar, out var value44))
		{
			field5902_P = value44.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6212_aS, out var value45))
		{
			field5903_p = value45.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6213_as, out var value46))
		{
			field5904_Q = value46.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6214_aT, out var value47))
		{
			field5905_q = value47.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6215_at, out var value48))
		{
			field5906_R = value48.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6216_aU, out var value49))
		{
			field5907_r = value49.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6217_au, out var value50))
		{
			field5908_S = value50.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6218_aV, out var value51))
		{
			field5909_s = value51.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6219_av, out var value52))
		{
			field5910_T = value52.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6220_aW, out var value53))
		{
			field5911_t = value53.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6221_aw, out var value54))
		{
			field5912_U = value54.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6222_aX, out var value55))
		{
			field5913_u = value55.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6223_ax, out var value56))
		{
			field5914_V = value56.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6224_aY, out var value57))
		{
			field5915_v = value57.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6225_ay, out var value58))
		{
			field5916_W = value58.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6226_aZ, out var value59))
		{
			field5917_w = value59.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6227_az, out var value60))
		{
			field5918_X = value60.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6228_BA, out var value61))
		{
			field5919_x = value61.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6229_Ba, out var value62))
		{
			field5920_c = value62.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6230_BB, out var value63))
		{
			field5921_D = value63.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6231_Bb, out var value64))
		{
			field5922_d = value64.As<int>();
		}
		if (P_0.TryGetProperty(Type674_E.field6232_BC, out var value65))
		{
			field5923_D = value65.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6233_Bc, out var value66))
		{
			field5924_d = value66.As<bool>();
		}
		if (P_0.TryGetProperty(Type674_E.field6234_BD, out var value67))
		{
			field5925_b = value67.As<double>();
		}
		if (P_0.TryGetProperty(Type674_E.field6235_Bd, out var value68))
		{
			field5926_A = value68.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type674_E.field6236_BE, out var value69))
		{
			field5927_a = value69.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type674_E.field6237_Be, out var value70))
		{
			field5928_B = value70.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type674_E.field6238_BF, out var value71))
		{
			field5929_b = value71.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type674_E.field6239_Bf, out var value72))
		{
			field5930_C = value72.As<double>();
		}
		if (P_0.TryGetProperty(Type674_E.field6240_BG, out var value73))
		{
			field5931_c = value73.As<double>();
		}
		if (P_0.TryGetProperty(Type674_E.field6241_Bg, out var value74))
		{
			field5932_D = value74.As<double>();
		}
		if (P_0.TryGetProperty(Type674_E.field6242_BH, out var value75))
		{
			field5933_Y = value75.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6243_Bh, out var value76))
		{
			field5934_y = value76.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6244_BI, out var value77))
		{
			field5935_Z = value77.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6245_Bi, out var value78))
		{
			field5936_z = value78.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6246_BJ, out var value79))
		{
			field5937_aA = value79.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6247_Bj, out var value80))
		{
			field5938_C = value80.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6248_BK, out var value81))
		{
			field5939_c = value81.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type674_E.field6249_Bk, out var value82))
		{
			field5940_aa = value82.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6250_BL, out var value83))
		{
			field5941_aB = value83.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6251_Bl, out var value84))
		{
			field5942_ab = value84.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6252_BM, out var value85))
		{
			field5943_aC = value85.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6253_Bm, out var value86))
		{
			field5944_ac = value86.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6254_BN, out var value87))
		{
			field5945_aD = value87.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6255_Bn, out var value88))
		{
			field5946_ad = value88.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6256_BO, out var value89))
		{
			field5947_aE = value89.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6257_Bo, out var value90))
		{
			field5948_ae = value90.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6258_BP, out var value91))
		{
			field5949_aF = value91.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6259_Bp, out var value92))
		{
			field5950_af = value92.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6260_BQ, out var value93))
		{
			field5951_aG = value93.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6261_Bq, out var value94))
		{
			field5952_ag = value94.As<float>();
		}
		if (P_0.TryGetProperty(Type674_E.field6262_BR, out var value95))
		{
			field5953_a = value95.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type674_E.field6263_Br, out var value96))
		{
			field5954_B = value96.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type674_E.field6264_BS, out var value97))
		{
			field5955_b = value97.As<Vector3>();
		}
	}

	[CompilerGenerated]
	private static float Method5084_A(float P_0, float P_1, float P_2, Vector3 P_3, ref Type677_f P_4)
	{
		Vector3 vector = new Vector3(Mathf.Cos(P_0), P_2 * Mathf.Sin(P_0), 0f);
		Vector3 vector2 = new Vector3(0f - Mathf.Sin(P_0), P_2 * Mathf.Cos(P_0), 0f) * 0.0004f;
		Vector3 with = vector.Cross(P_3);
		float num = with.Length();
		if (!(num < 1E-05f))
		{
			return Mathf.Abs((new Vector3(P_4.field6270_A, P_1, 0f) - vector2).Dot(with)) / num - P_4.field6271_a;
		}
		return 1f;
	}
}
