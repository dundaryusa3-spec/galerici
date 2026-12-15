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

[Type730_o(StepKind.Hdmi)]
[ScriptPath("res://src/Bench/Games/HdmiGame.cs")]
public class HdmiGame : MiniGame
{
	public enum Stage
	{
		Pick,
		Arrive,
		Heat,
		Swap,
		Solder,
		Test,
		Fit,
		Done
	}

	public enum Joint
	{
		None,
		Good,
		Dry
	}

	private enum Role
	{
		Free,
		Iron,
		Wire
	}

	private sealed class Type337_b
	{
		public Role field2716_A;

		public Vector2 field2717_A;

		public Vector2 field2718_a;

		public Vector2 field2719_B;

		public bool field2720_A;

		public int field2721_A = -1;
	}

	public class Type338_C : Type733_A
	{
		public static readonly StringName field2722_A = "ZoneTemp";

		public static readonly StringName field2723_a = "ZoneWorld";

		public static readonly StringName field2724_B = "JointOf";

		public static readonly StringName field2725_b = "BridgeAt";

		public static readonly StringName field2726_C = "PinWorld";

		public static readonly StringName field2727_c = "BridgeWorld";

		public static readonly StringName field2728_D = "PinX";

		public static readonly StringName field2729_d = "Begin";

		public static readonly StringName field2730_E = "TryPick";

		public static readonly StringName field2731_e = "MountTv";

		public static readonly StringName field2732_F = "Box";

		public static readonly StringName field2733_f = "BuildLens";

		public static readonly StringName field2734_G = "BuildPort";

		public static readonly StringName field2735_g = "BringStage";

		public static readonly StringName field2736_H = "ShowHeatTip";

		public static readonly StringName field2737_h = "InBand";

		public static readonly StringName field2738_I = "UpdateHeat";

		public static readonly StringName field2739_i = "Cook";

		public static readonly StringName field2740_J = "LiftOff";

		public static readonly StringName field2741_j = "UpdateSwap";

		public static readonly StringName field2742_K = "Kw";

		public static readonly StringName field2743_k = "ShowSolderTip";

		public static readonly StringName field2744_L = "SolderTip";

		public static readonly StringName field2745_l = "ShowSolderStatus";

		public static readonly StringName field2746_M = "Paint";

		public static readonly StringName field2747_m = "PlaceTools";

		public static readonly StringName field2748_N = "ClampTip";

		public static readonly StringName field2749_n = "ClampView";

		public static readonly StringName field2750_O = "Roomy";

		public static readonly StringName field2751_o = "FitBand";

		public static readonly StringName field2752_P = "ZoomAt";

		public static readonly StringName field2753_p = "PanPx";

		public static readonly StringName field2754_Q = "OnLens";

		public static readonly StringName field2755_q = "ApplyView";

		public static readonly StringName field2756_R = "PinAt";

		public static readonly StringName field2757_r = "Judge";

		public static readonly StringName field2758_S = "SyncMode";

		public static readonly StringName field2759_s = "UpdateSolder";

		public static readonly StringName field2760_T = "WireNear";

		public static readonly StringName field2761_t = "FingerDown";

		public static readonly StringName field2762_U = "FingerMove";

		public static readonly StringName field2763_u = "FingerUp";

		public static readonly StringName field2764_V = "BridgeUnder";

		public static readonly StringName field2765_v = "Wick";

		public static readonly StringName field2766_W = "Test";

		public static readonly StringName field2767_w = "UpdateTest";

		public static readonly StringName field2768_X = "BeginFit";

		public static readonly StringName field2769_x = "UpdateFit";

		public static readonly StringName field2770_Y = "Complain";

		public static readonly StringName field2771_y = "OnToolChanged";

		public static readonly StringName field2772_Z = "OnInput";

		public static readonly StringName field2773_z = "KeepCornersClear";

		public static readonly StringName field2774_aA = "_Input";

		public static readonly StringName field2775_aa = "Tick";

		public static readonly StringName field2776_aB = "End";
	}

	public class Type339_c : Type734_a
	{
		public static readonly StringName field2777_A = "State";

		public static readonly StringName field2778_a = "ZoneCount";

		public static readonly StringName field2779_B = "BandLo";

		public static readonly StringName field2780_b = "BandHi";

		public static readonly StringName field2781_C = "Burn";

		public static readonly StringName field2782_c = "CanCook";

		public static readonly StringName field2783_D = "Overheats";

		public static readonly StringName field2784_d = "Heating";

		public static readonly StringName field2785_E = "RowWorld";

		public static readonly StringName field2786_e = "View";

		public static readonly StringName field2787_F = "ViewMax";

		public static readonly StringName field2788_f = "PitchPx";

		public static readonly StringName field2789_G = "Close";

		public static readonly StringName field2790_g = "BandLeft";

		public static readonly StringName field2791_H = "BandRight";

		public static readonly StringName field2792_h = "IronTip";

		public static readonly StringName field2793_I = "WireTip";

		public static readonly StringName field2794_i = "IronGrip";

		public static readonly StringName field2795_J = "WireGrip";

		public static readonly StringName field2796_j = "IronDown";

		public static readonly StringName field2797_K = "WireOn";

		public static readonly StringName field2798_k = "IronHeld";

		public static readonly StringName field2799_L = "WireHeld";

		public static readonly StringName field2800_l = "OnPin";

		public static readonly StringName field2801_M = "Fill";

		public static readonly StringName field2802_m = "GreenAt";

		public static readonly StringName field2803_N = "OverAt";

		public static readonly StringName field2804_n = "FillMax";

		public static readonly StringName field2805_O = "Tried";

		public static readonly StringName field2806_o = "NextPin";

		public static readonly StringName field2807_P = "GoodCount";

		public static readonly StringName field2808_p = "DryCount";

		public static readonly StringName field2809_Q = "BridgeCount";

		public static readonly StringName field2810_q = "Defects";

		public static readonly StringName field2811_R = "AllTouched";

		public static readonly StringName field2812_r = "BridgesMade";

		public static readonly StringName field2813_S = "Fails";

		public static readonly StringName field2814_s = "Marks";

		public static readonly StringName field2815_T = "Counts";

		public static readonly StringName field2816_t = "Subtle";

		public static readonly StringName field2817_U = "Card";

		public static readonly StringName field2818_u = "Tv";

		public static readonly StringName field2819_V = "BadPort";

		public static readonly StringName field2820_v = "LensWorld";

		public static readonly StringName field2821_W = "LensEdgeWorld";

		public static readonly StringName field2822_w = "PortWorld";

		public static readonly StringName field2823_X = "BridgeRadius";

		public static readonly StringName field2824_x = "StartTool";

		public static readonly StringName field2825_Y = "PickRadius";

		public static readonly StringName field2826_y = "Coldest";

		public static readonly StringName field2827_Z = "Aim";

		public static readonly StringName field2828_z = "ViewSize";

		public static readonly StringName field2829_aA = "BandMid";

		public static readonly StringName field2830_aa = "EdgePx";

		public static readonly StringName field2831_aB = "_temp";

		public static readonly StringName field2832_ab = "_pinScore";

		public static readonly StringName field2833_aC = "_blob";

		public static readonly StringName field2834_ac = "_span";

		public static readonly StringName field2835_aD = "_ironTip";

		public static readonly StringName field2836_ad = "_wireTip";

		public static readonly StringName field2837_aE = "_sway";

		public static readonly StringName field2838_ae = "_camT";

		public static readonly StringName field2839_aF = "_view";

		public static readonly StringName field2840_af = "_viewBack";

		public static readonly StringName field2841_aG = "_viewX";

		public static readonly StringName field2842_ag = "_ppm";

		public static readonly StringName field2843_aH = "_baseZoom";

		public static readonly StringName field2844_ah = "_bandL";

		public static readonly StringName field2845_aI = "_bandR";

		public static readonly StringName field2846_ai = "_puff";

		public static readonly StringName field2847_aJ = "_wobbleIron";

		public static readonly StringName field2848_aj = "_on";

		public static readonly StringName field2849_aK = "_block";

		public static readonly StringName field2850_ak = "_wasClose";

		public static readonly StringName field2851_aL = "_zoomClick";

		public static readonly StringName field2852_al = "_toolsSet";

		public static readonly StringName field2853_aM = "_roomy";

		public static readonly StringName field2854_am = "_grabbed";

		public static readonly StringName field2855_aN = "_wasFingers";

		public static readonly StringName field2856_an = "_good";

		public static readonly StringName field2857_aO = "_bad";

		public static readonly StringName field2858_ao = "_rig";

		public static readonly StringName field2859_aP = "_oldPort";

		public static readonly StringName field2860_ap = "_newPort";

		public static readonly StringName field2861_aQ = "_mark";

		public static readonly StringName field2862_aq = "_cx";

		public static readonly StringName field2863_aR = "_cz";

		public static readonly StringName field2864_ar = "_rowZ";

		public static readonly StringName field2865_aS = "_clock";

		public static readonly StringName field2866_as = "_timer";

		public static readonly StringName field2867_aT = "_nag";

		public static readonly StringName field2868_at = "_warn";

		public static readonly StringName field2869_aU = "_allIn";

		public static readonly StringName field2870_au = "_heatTime";

		public static readonly StringName field2871_aV = "_coolMul";

		public static readonly StringName field2872_av = "_up";

		public static readonly StringName field2873_aW = "_wobble";

		public static readonly StringName field2874_aw = "_phase";

		public static readonly StringName field2875_aX = "_par";

		public static readonly StringName field2876_ax = "_final";

		public static readonly StringName field2877_aY = "_fit";

		public static readonly StringName field2878_ay = "_wick";

		public static readonly StringName field2879_aZ = "_pressAt";

		public static readonly StringName field2880_az = "_consumed";

		public static readonly StringName field2881_BA = "_rescued";

		public static readonly StringName field2882_Ba = "_card";

		public static readonly StringName field2883_BB = "_tv";

		public static readonly StringName field2884_Bb = "_overlay";

		public static readonly StringName field2885_BC = "_aim";

		public static readonly StringName field2886_Bc = "_viewAt";

		public static readonly StringName field2887_BD = "_viewZoom";

		public static readonly StringName field2888_Bd = "_clearShift";

		public static readonly StringName field2889_BE = "_clearStep";

		public static readonly StringName field2890_Be = "_clearY";

		public static readonly StringName field2891_BF = "_clearGain";
	}

	public class Type340_D : Type735_B
	{
	}

	public const int field2590_A = 19;

	public const float field2591_A = 0.0062f;

	public const float field2592_a = 0.06f;

	public const float field2593_B = 0.016f;

	public const int field2594_a = 3;

	public const int field2595_B = 3;

	private const float field2596_b = 3300f;

	public const float field2597_C = 0.20199999f;

	public const float field2598_c = 0.092f;

	public const float field2599_D = 0.009f;

	public const float field2600_d = 0.4f;

	[CompilerGenerated]
	private Stage field2601_A;

	[CompilerGenerated]
	private float field2602_E = 0.6f;

	[CompilerGenerated]
	private float field2603_e = 0.82f;

	[CompilerGenerated]
	private float field2604_F = 0.94f;

	[CompilerGenerated]
	private int field2605_b;

	[CompilerGenerated]
	private bool field2606_A;

	[CompilerGenerated]
	private float field2607_f = 3f;

	public const float field2608_G = 36f;

	public static readonly Vector2 field2609_A = new Vector2(0.77f, 0.64f).Normalized();

	public static readonly Vector2 field2610_a = new Vector2(-0.77f, 0.64f).Normalized();

	[CompilerGenerated]
	private bool field2611_a;

	[CompilerGenerated]
	private bool field2612_B;

	[CompilerGenerated]
	private float field2613_g;

	[CompilerGenerated]
	private float field2614_H = 0.6f;

	[CompilerGenerated]
	private float field2615_h = 1f;

	[CompilerGenerated]
	private bool field2616_b;

	[CompilerGenerated]
	private int field2617_C;

	[CompilerGenerated]
	private int field2618_c;

	[CompilerGenerated]
	private bool field2619_C;

	[CompilerGenerated]
	private bool field2620_c = true;

	[CompilerGenerated]
	private bool field2621_D;

	public const float field2622_I = 0.055f;

	private readonly List<Vector3> field2623_A = new List<Vector3>();

	private float[] field2624_A = Array.Empty<float>();

	private readonly Joint[] field2625_A = new Joint[19];

	private readonly float[] field2626_a = new float[19];

	private readonly bool[] field2627_A = new bool[18];

	private readonly MeshInstance3D[] field2628_A = new MeshInstance3D[19];

	private readonly MeshInstance3D[] field2629_a = new MeshInstance3D[18];

	private readonly List<MeshInstance3D> field2630_A = new List<MeshInstance3D>();

	private readonly Dictionary<int, Type337_b> field2631_A = new Dictionary<int, Type337_b>();

	private Vector2 field2632_B;

	private Vector2 field2633_b;

	private Vector2 field2634_C;

	private Vector3 field2635_A;

	private float field2636_i = 1f;

	private float field2637_J = 1f;

	private float field2638_j;

	private float field2639_K = 3000f;

	private float field2640_k = 1f;

	private float field2641_L;

	private float field2642_l;

	private float field2643_M;

	private float field2644_m;

	private int field2645_D = -1;

	private bool field2646_d;

	private bool field2647_E;

	private bool field2648_e;

	private bool field2649_F;

	private bool field2650_f;

	private bool field2651_G;

	private bool field2652_g;

	private Node3D field2653_A;

	private Node3D field2654_a;

	private Node3D field2655_B;

	private Node3D field2656_b;

	private Node3D field2657_C;

	private Node3D field2658_c;

	private float field2659_N;

	private float field2660_n;

	private float field2661_O;

	private float field2662_o;

	private float field2663_P;

	private float field2664_p;

	private float field2665_Q;

	private float field2666_q;

	private float field2667_R;

	private float field2668_r = 1f;

	private float field2669_S;

	private float field2670_s;

	private float field2671_T;

	private float field2672_t;

	private float field2673_U = 0.6f;

	private int field2674_d;

	private int field2675_E = -1;

	private Vector2 field2676_c;

	private bool field2677_H;

	private bool field2678_h;

	private Type347_C field2679_A;

	private Type351_z field2680_A;

	private Type356_A field2681_A;

	private Type360_f field2682_A;

	private const float field2683_u = 0.0075f;

	private static readonly Color field2684_A = new Color("#D9DEE4");

	private static readonly Color field2685_a = new Color("#8B8F94");

	private static readonly Color field2686_B = new Color("#C9CFD6");

	private static readonly Color field2687_b = new Color("#1F6B45");

	private static readonly Color field2688_C = new Color("#C9A24A");

	private int field2689_e = -1;

	private static readonly Vector2 field2690_D = new Vector2(-112f, 52f);

	private Vector3 field2691_a;

	private float field2692_V = 1f;

	private float field2693_v;

	private float field2694_W;

	private float field2695_w;

	private float field2696_X;

	private const float field2697_x = 58f;

	private const float field2698_Y = 0.12f;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field2601_A;
		}
		[CompilerGenerated]
		private set
		{
			field2601_A = value;
		}
	}

	public int ZoneCount => field2623_A.Count;

	public float BandLo
	{
		[CompilerGenerated]
		get
		{
			return field2602_E;
		}
		[CompilerGenerated]
		private set
		{
			field2602_E = value;
		}
	}

	public float BandHi
	{
		[CompilerGenerated]
		get
		{
			return field2603_e;
		}
		[CompilerGenerated]
		private set
		{
			field2603_e = value;
		}
	}

	public float Burn
	{
		[CompilerGenerated]
		get
		{
			return field2604_F;
		}
		[CompilerGenerated]
		private set
		{
			field2604_F = value;
		}
	}

	public bool CanCook => Overheats < 3;

	public int Overheats
	{
		[CompilerGenerated]
		get
		{
			return field2605_b;
		}
		[CompilerGenerated]
		private set
		{
			field2605_b = value;
		}
	}

	public bool Heating
	{
		[CompilerGenerated]
		get
		{
			return field2606_A;
		}
		[CompilerGenerated]
		private set
		{
			field2606_A = value;
		}
	}

	public Vector3 RowWorld => base.Ctx.Method627_A(new Vector3(field2659_N, 0.0625f, field2661_O));

	public float View => field2636_i;

	public float ViewMax
	{
		[CompilerGenerated]
		get
		{
			return field2607_f;
		}
		[CompilerGenerated]
		private set
		{
			field2607_f = value;
		}
	}

	public float PitchPx => base.Ctx.Method638_B(Method2428_C(1)).X - base.Ctx.Method638_B(Method2428_C(0)).X;

	public bool Close => PitchPx >= 36f;

	public float BandLeft => field2641_L;

	public float BandRight => field2642_l;

	public Vector2 IronTip => field2632_B + field2634_C;

	public Vector2 WireTip => field2633_b;

	public Vector2 IronGrip => IronTip + field2609_A * GripLen;

	public Vector2 WireGrip => WireTip + field2610_a * GripLen;

	public static float GripLen
	{
		get
		{
			if (!Fingers)
			{
				return 0f;
			}
			return Type1419_p.FingerSize * 2.2f;
		}
	}

	public static bool Fingers
	{
		get
		{
			if (Type976_p.IsMobile)
			{
				return !Type976_p.MousePlay;
			}
			return false;
		}
	}

	public bool IronDown
	{
		[CompilerGenerated]
		get
		{
			return field2611_a;
		}
		[CompilerGenerated]
		private set
		{
			field2611_a = value;
		}
	}

	public bool WireOn
	{
		[CompilerGenerated]
		get
		{
			return field2612_B;
		}
		[CompilerGenerated]
		private set
		{
			field2612_B = value;
		}
	}

	public bool IronHeld => field2631_A.Values.Any((Type337_b P_0) => P_0.field2716_A == Role.Iron);

	public bool WireHeld => field2631_A.Values.Any((Type337_b P_0) => P_0.field2716_A == Role.Wire);

	public int OnPin => field2645_D;

	public float Fill
	{
		[CompilerGenerated]
		get
		{
			return field2613_g;
		}
		[CompilerGenerated]
		private set
		{
			field2613_g = value;
		}
	}

	public float GreenAt
	{
		[CompilerGenerated]
		get
		{
			return field2614_H;
		}
		[CompilerGenerated]
		private set
		{
			field2614_H = value;
		}
	}

	public float OverAt
	{
		[CompilerGenerated]
		get
		{
			return field2615_h;
		}
		[CompilerGenerated]
		private set
		{
			field2615_h = value;
		}
	}

	public float FillMax => OverAt + 0.5f;

	public bool Tried
	{
		[CompilerGenerated]
		get
		{
			return field2616_b;
		}
		[CompilerGenerated]
		private set
		{
			field2616_b = value;
		}
	}

	public int NextPin
	{
		get
		{
			int num = Array.IndexOf(field2625_A, Joint.None);
			if (num < 0)
			{
				return Array.IndexOf(field2625_A, Joint.Dry);
			}
			return num;
		}
	}

	public int GoodCount => field2625_A.Count((Joint P_0) => P_0 == Joint.Good);

	public int DryCount => field2625_A.Count((Joint P_0) => P_0 == Joint.Dry);

	public int BridgeCount => field2627_A.Count((bool P_0) => P_0);

	public int Defects => DryCount + BridgeCount;

	public bool AllTouched => field2625_A.All((Joint P_0) => P_0 != Joint.None);

	public int BridgesMade
	{
		[CompilerGenerated]
		get
		{
			return field2617_C;
		}
		[CompilerGenerated]
		private set
		{
			field2617_C = value;
		}
	}

	public int Fails
	{
		[CompilerGenerated]
		get
		{
			return field2618_c;
		}
		[CompilerGenerated]
		private set
		{
			field2618_c = value;
		}
	}

	public bool Marks
	{
		[CompilerGenerated]
		get
		{
			return field2619_C;
		}
		[CompilerGenerated]
		private set
		{
			field2619_C = value;
		}
	}

	public bool Counts
	{
		[CompilerGenerated]
		get
		{
			return field2620_c;
		}
		[CompilerGenerated]
		private set
		{
			field2620_c = value;
		}
	}

	public bool Subtle
	{
		[CompilerGenerated]
		get
		{
			return field2621_D;
		}
		[CompilerGenerated]
		private set
		{
			field2621_D = value;
		}
	}

	public Type347_C Card => field2679_A;

	public Type351_z Tv => field2680_A;

	public Type360_f Guide => field2682_A;

	public Node3D BadPort => field2654_a;

	public Vector3 LensWorld => base.Ctx.Method627_A(new Vector3(field2659_N, 0.061f, field2660_n));

	public Vector3 LensEdgeWorld => base.Ctx.Method627_A(new Vector3(field2659_N + 0.092f + 0.009f, 0.061f, field2660_n));

	public Vector3? RealPortWorld
	{
		get
		{
			Node3D node3D = field2653_A ?? field2654_a;
			if (node3D == null || !GodotObject.IsInstanceValid(node3D))
			{
				return null;
			}
			return node3D.GlobalPosition;
		}
	}

	public Vector3 PortWorld => base.Ctx.Method627_A(new Vector3(field2659_N, 0.089f, field2660_n - 0.012f));

	public float BridgeRadius => Mathf.Max(30f, Type976_p.IsMobile ? (Type1419_p.FingerSize * 0.7f) : 0f);

	public override string StartTool => "pinset";

	private float PickRadius => Mathf.Max(64f, 0.014f * base.Ctx.Method640_C(base.Ctx.Method643_A(field2654_a)));

	public int Coldest => (from P_0 in Enumerable.Range(0, ZoneCount)
		orderby field2624_A[P_0]
		select P_0).First();

	public int Aim
	{
		get
		{
			if (field2689_e < 0 || field2689_e >= ZoneCount || field2624_A[field2689_e] >= BandLo + (BandHi - BandLo) * 0.7f)
			{
				field2689_e = Coldest;
			}
			return field2689_e;
		}
	}

	private Vector2 ViewSize => base.Ctx.Scene.GetViewport().GetVisibleRect().Size;

	private float BandMid => (field2641_L + field2642_l) * 0.5f;

	public float EdgePx => 120f + (Fingers ? (0.77f * GripLen + Type1419_p.FingerSize * 0.5f) : 0f);

	public float Method2413_A(int P_0)
	{
		return field2624_A[P_0];
	}

	public Vector3 Method2414_a(int P_0)
	{
		return base.Ctx.Method627_A(field2623_A[P_0]);
	}

	public Joint Method2426_B(int P_0)
	{
		return field2625_A[P_0];
	}

	public bool Method2427_b(int P_0)
	{
		return field2627_A[P_0];
	}

	public Vector3 Method2428_C(int P_0)
	{
		return base.Ctx.Method627_A(new Vector3(Method2485_D(P_0), 0.0625f, field2661_O));
	}

	public Vector3 Method2429_c(int P_0)
	{
		return base.Ctx.Method627_A(new Vector3(Method2485_D(P_0) + 0.0031f, 0.0625f, field2661_O));
	}

	private float Method2485_D(int P_0)
	{
		return field2659_N + ((float)P_0 - 9f) * 0.0062f;
	}

	public override void Virtual_A()
	{
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		int num = Type841_x.Sim?.Method12176_aD("blower") ?? 1;
		Marks = type1099_G.HdmiMarks;
		Counts = type1099_G.HdmiCount;
		Subtle = type1099_G.HdmiSubtle;
		BandHi = Mathf.Min(0.9f, BandLo + Method5662_B(0.2f));
		Burn = BandHi + ((num >= 2) ? 0.2f : 0.12f);
		field2669_S = Mathf.Clamp(Method5663_b(0.62f), 0.45f, 0.95f);
		field2670_s = Mathf.Clamp(base.Ctx.Method625_a("blower"), 0f, 1f);
		field2671_T = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
		GreenAt = Mathf.Clamp(type1099_G.HdmiDwell, 0.25f, 1.5f);
		OverAt = GreenAt + 0.42f * Mathf.Clamp(base.Ctx.Method624_A("solder"), 0.6f, 1.6f);
		field2644_m = Mathf.Clamp(base.Ctx.Method625_a("solder"), 0f, 1f);
		field2672_t = 95f;
		field2653_A = base.Ctx.Fault.HdmiNode;
		field2654_a = base.Ctx.Fault.HdmiBadNode;
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Lepas port yang rusak"), Type870_c.Method6855_b("Solder port baru"), Type870_c.Method6855_b("Tes gambar"));
		if (Type360_f.Pending)
		{
			field2682_A = new Type360_f(this);
		}
		if (field2654_a == null || !field2654_a.Visible)
		{
			State = Stage.Arrive;
			field2663_P = 0.1f;
			Method2490_C();
			return;
		}
		State = Stage.Pick;
		Vector3 vector = base.Ctx.Method643_A(field2654_a);
		base.Ctx.Method647_A(field2654_a, true, Type1419_p.field13947_G);
		field2658_c = base.Ctx.Method650_A(vector + Vector3.Up * 0.0008f, 0.016f, Type1419_p.field13947_G);
		base.Ctx.Method658_A(vector);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} port HDMI yang {1} di tepi papan.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("rusak"), Type1419_p.field13947_G)));
	}

	private void Method2489_b()
	{
		Vector3 vector = base.Ctx.Method643_A(field2654_a);
		if (base.Ctx.Method639_b(vector) > PickRadius)
		{
			Method2534_A(Type870_c.Method6855_b("Klik port HDMI yang rusak"), vector + Vector3.Up * 0.012f);
			return;
		}
		base.Ctx.Method647_A(field2654_a, false);
		if (field2658_c != null && GodotObject.IsInstanceValid(field2658_c))
		{
			field2658_c.QueueFree();
		}
		field2658_c = null;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method799_A(vector);
		right.Method802_A(0.003f);
		Transform3D transform3D = base.Ctx.Fault.Method1876_a(field2654_a);
		Tween tween = field2654_a.CreateTween();
		float[] array = new float[6] { 9f, -7f, 8f, -6f, 5f, 0f };
		foreach (float field2900_A in array)
		{
			Basis basis = transform3D.Basis * new Basis(Vector3.Up, Mathf.DegToRad(field2900_A)) * new Basis(Vector3.Right, Mathf.DegToRad((0f - field2900_A) * 0.6f));
			tween.TweenProperty(field2654_a, "transform", new Transform3D(basis, transform3D.Origin + Vector3.Up * (Mathf.Abs(field2900_A) * 0.00018f)), 0.12999999523162842).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
			tween.TweenCallback(Callable.From(delegate
			{
				base.Ctx.Method663_A("pry_click", -9f, 0.9f + Mathf.Abs(field2900_A) * 0.02f);
			}));
		}
		base.Ctx.Method655_A(Type870_c.Method6855_b("GOYANG!"), Type1419_p.field13950_h, vector + Vector3.Up * 0.012f, 32);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Portnya {0}: kakinya sudah lepas dari papan, harus {1}. Dikerjakan di bawah kaca pembesar.", BenchHud.Method874_A(Type870_c.Method6855_b("goyang"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("diganti"), Type1419_p.field13943_E)));
		State = Stage.Arrive;
		field2663_P = 1.5f;
		Method2490_C();
	}

	private void Method2490_C()
	{
		if (field2680_A == null)
		{
			base.Ctx.Hud.Method929_B(false);
			field2680_A = base.Ctx.Hud.Method896_A(HudSlot.Right, new Type351_z(this));
		}
	}

	private static MeshInstance3D Method2491_A(Node3D P_0, Vector3 P_1, Vector3 P_2, Color P_3, float P_4 = 0.6f, float P_5 = 0f)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = P_1
			},
			Position = P_2,
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = P_3,
				Roughness = P_4,
				Metallic = P_5
			}
		};
		P_0.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		return meshInstance3D;
	}

	private void Method2492_c()
	{
		Vector3 vector = new Vector3(field2659_N, 0f, field2660_n);
		MeshInstance3D node = new MeshInstance3D
		{
			Name = "LensView",
			Position = vector + Vector3.Up * 0.002f,
			Mesh = new CylinderMesh
			{
				TopRadius = 0.092f,
				BottomRadius = 0.092f,
				Height = 0.004f,
				RadialSegments = 48,
				Rings = 1
			},
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = field2687_b,
				Roughness = 0.75f
			}
		};
		field2655_B.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		Color albedoColor = new Color("#2A2E35");
		MeshInstance3D node2 = new MeshInstance3D
		{
			Name = "LensRim",
			Position = vector + Vector3.Up * 0.006f,
			Mesh = new TorusMesh
			{
				InnerRadius = 0.091f,
				OuterRadius = 0.100999996f,
				Rings = 56,
				RingSegments = 10
			},
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = albedoColor,
				Roughness = 0.35f,
				Metallic = 0.4f
			}
		};
		field2655_B.AddChild(node2, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D node3 = new MeshInstance3D
		{
			Name = "LensBevel",
			Position = vector + Vector3.Up * 0.0085f,
			Mesh = new TorusMesh
			{
				InnerRadius = 0.0915f,
				OuterRadius = 0.0942f,
				Rings = 56,
				RingSegments = 6
			},
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#C9D2DC"),
				Roughness = 0.25f,
				Metallic = 0.6f
			}
		};
		field2655_B.AddChild(node3, forceReadableName: false, InternalMode.Disabled);
		Vector3 vector2 = new Vector3(-0.62f, 0f, 0.78f).Normalized();
		float y = Mathf.Atan2(vector2.X, vector2.Z);
		float num = 0.100999996f;
		Method2491_A(field2655_B, new Vector3(0.012f, 0.01f, 0.03f), vector + vector2 * (num + 0.012f) + Vector3.Up * 0.006f, new Color("#9AA1AA"), 0.35f, 0.5f).Rotation = new Vector3(0f, y, 0f);
		MeshInstance3D node4 = new MeshInstance3D
		{
			Name = "LensGrip",
			Position = vector + vector2 * (num + 0.026f + 0.07f) + Vector3.Up * 0.009f,
			Mesh = new CapsuleMesh
			{
				Radius = 0.011f,
				Height = 0.14f,
				RadialSegments = 12,
				Rings = 4
			},
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#1C1E22"),
				Roughness = 0.6f
			},
			Rotation = new Vector3((float)Math.PI / 2f, y, 0f)
		};
		field2655_B.AddChild(node4, forceReadableName: false, InternalMode.Disabled);
		Label3D node5 = new Label3D
		{
			Text = "HDMI",
			FontSize = 64,
			PixelSize = 0.00028f,
			Modulate = new Color("#E8F0E4"),
			OutlineSize = 0,
			Shaded = false,
			Position = vector + new Vector3(0f, 0.0044f, 0.074f),
			Rotation = new Vector3(-(float)Math.PI / 2f, 0f, 0f),
			Font = Type1419_p.FontHeavy
		};
		field2655_B.AddChild(node5, forceReadableName: false, InternalMode.Disabled);
	}

	private Node3D Method2493_A(bool P_0)
	{
		Node3D node3D = new Node3D
		{
			Name = (P_0 ? "PortOld" : "PortNew")
		};
		field2655_B.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		Color color = (P_0 ? field2686_B.Darkened(0.22f) : field2686_B);
		Method2491_A(node3D, new Vector3(0.125f, 0.028f, 0.05f), new Vector3(field2659_N, 0.018f, field2660_n - 0.012f), color, 0.34f, 0.35f);
		Method2491_A(node3D, new Vector3(0.104f, 0.014f, 0.004f), new Vector3(field2659_N, 0.019f, field2660_n - 0.0375f), new Color("#17191D"), 0.8f);
		Method2491_A(node3D, new Vector3(0.092f, 0.004f, 0.003f), new Vector3(field2659_N, 0.019f, field2660_n - 0.0385f), new Color("#C9A24A"), 0.4f, 0.7f);
		float[] array = new float[2] { -1f, 1f };
		foreach (float num in array)
		{
			float[] array2 = new float[2] { -0.03f, 0.006f };
			foreach (float num2 in array2)
			{
				Method2491_A(node3D, new Vector3(0.008f, 0.012f, 0.01f), new Vector3(field2659_N + num * 0.0665f, 0.01f, field2660_n + num2), color, 0.36f, 0.35f);
			}
		}
		for (int k = 0; k < 19; k++)
		{
			MeshInstance3D meshInstance3D = Method2491_A(node3D, new Vector3(0.0028f, 0.0016f, 0.022f), new Vector3(Method2485_D(k), 0.0058f, field2660_n + 0.023f), color, 0.3f, 0.4f);
			if (P_0 && (k % 5 == 1 || k == 12))
			{
				meshInstance3D.Rotation = new Vector3(0.22f, 0f, 0.1f);
				meshInstance3D.Position += Vector3.Up * 0.003f;
			}
		}
		if (P_0)
		{
			node3D.Rotation = new Vector3(0f, 0f, 0.035f);
		}
		return node3D;
	}

	private void Method2494_D()
	{
		base.Ctx.Method658_A(null);
		Vector2 size = base.Ctx.Scene.GetViewport().GetVisibleRect().Size;
		float num = (base.Ctx.Layout.field1400_A - base.Ctx.Layout.field1401_a).Length();
		float num2 = size.Y / (2f * num * Mathf.Tan(Mathf.DegToRad(base.Ctx.Camera.Fov) * 0.5f));
		var (num3, num4) = base.Ctx.Hud.Method902_A(size.Y * 0.3f, size.Y * 0.85f);
		if (num4 - num3 < 200f)
		{
			num3 = base.Ctx.Hud.NoteRight;
			num4 = size.X;
		}
		float b = (num4 - num3 - 28f) / 0.20199999f;
		float num5 = Mathf.Clamp(Mathf.Min(3300f, b) / Mathf.Max(500f, num2), 1f, 2f);
		float num6 = num2 * num5;
		Vector3 field1401_a = base.Ctx.Layout.field1401_a;
		field2659_N = field1401_a.X + Mathf.Clamp(((num3 + num4) * 0.5f - size.X * 0.5f) / num6, -0.06f, 0.06f);
		field2660_n = field1401_a.Z + 0.004f;
		field2661_O = field2660_n + 0.028f;
		field2635_A = field1401_a;
		field2639_K = num6;
		field2640_k = num5;
		field2641_L = num3;
		field2642_l = num4;
		field2638_j = field2659_N;
		ViewMax = Mathf.Clamp((Type976_p.IsMobile ? Mathf.Clamp(Type1419_p.FingerSize * 0.62f, 40f, 84f) : 64f) / Mathf.Max(4f, 0.0062f * num6), 2f, 6f);
		field2655_B = new Node3D
		{
			Name = "HdmiStage"
		};
		AddChild(field2655_B, forceReadableName: false, InternalMode.Disabled);
		Method2492_c();
		for (int i = 0; i < 19; i++)
		{
			Method2491_A(field2655_B, new Vector3(0.004f, 0.0006f, 0.018f), new Vector3(Method2485_D(i), 0.0043f, field2661_O), field2688_C, 0.45f, 0.6f);
			Method2491_A(field2655_B, new Vector3(0.0012f, 0.0004f, 0.022f), new Vector3(Method2485_D(i), 0.0042f, field2661_O + 0.02f), field2687_b.Lightened(0.18f), 0.7f);
		}
		(float, float)[] array = new(float, float)[4]
		{
			(-0.07f, 0.044f),
			(0.072f, 0.04f),
			(-0.058f, -0.058f),
			(0.056f, -0.06f)
		};
		for (int j = 0; j < array.Length; j++)
		{
			var (num7, num8) = array[j];
			field2630_A.Add(Method2491_A(field2655_B, new Vector3(0.009f, 0.004f, 0.005f), new Vector3(field2659_N + num7, 0.006f, field2660_n + num8), new Color("#B08D5B"), 0.55f));
		}
		field2656_b = Method2493_A(true);
		for (int k = 0; k < 19; k++)
		{
			field2628_A[k] = new MeshInstance3D
			{
				Mesh = new SphereMesh
				{
					Radius = 0.0026f,
					Height = 0.0036f,
					RadialSegments = 8,
					Rings = 4
				},
				Position = new Vector3(Method2485_D(k), 0.0066f, field2661_O),
				Scale = new Vector3(0.85f, 0.7f, 2.3f),
				Visible = false,
				MaterialOverride = new StandardMaterial3D
				{
					AlbedoColor = field2684_A,
					Roughness = 0.18f,
					Metallic = 0.9f
				}
			};
			field2655_B.AddChild(field2628_A[k], forceReadableName: false, InternalMode.Disabled);
		}
		for (int l = 0; l < 18; l++)
		{
			field2629_a[l] = Method2491_A(field2655_B, new Vector3(0.0071300003f, Subtle ? 0.0012f : 0.0032f, Subtle ? 0.003f : 0.009f), new Vector3(Method2485_D(l) + 0.0031f, 0.0068f, field2661_O + 0.001f), field2684_A, 0.18f, 0.9f);
			field2629_a[l].Visible = false;
		}
		if (Mathf.Clamp(Method2552_K(), 2, 4) <= 2)
		{
			field2623_A.Add(new Vector3(field2659_N - 0.0665f, 0.071f, field2660_n - 0.012f));
			field2623_A.Add(new Vector3(field2659_N + 0.0665f, 0.071f, field2660_n - 0.012f));
		}
		else
		{
			float[] array2 = new float[2] { -1f, 1f };
			foreach (float num9 in array2)
			{
				float[] array3 = new float[2] { -0.03f, 0.006f };
				foreach (float num10 in array3)
				{
					field2623_A.Add(new Vector3(field2659_N + num9 * 0.0665f, 0.071f, field2660_n + num10));
				}
			}
		}
		field2624_A = new float[field2623_A.Count];
		field2655_B.Position = new Vector3(0f, 0.125f, 0f);
		field2655_B.Scale = Vector3.One * 0.92f;
		Tween tween = field2655_B.CreateTween();
		tween.TweenProperty(field2655_B, "position", new Vector3(0f, 0.055f, 0f), 0.30000001192092896).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.Parallel().TweenProperty(field2655_B, "scale", Vector3.One, 0.30000001192092896);
		base.Ctx.Method663_A("device_place", -4f);
		field2691_a = new Vector3(field1401_a.X, 0.01f, field1401_a.Z);
		field2692_V = num5;
		base.Ctx.Scene.Method1412_A(base.Ctx.Method627_A(field2691_a), num5);
		base.Ctx.Method679_D(null);
		base.Ctx.Hud.Method928_a(false);
		Method2490_C();
		field2681_A = new Type356_A(this);
		base.Ctx.Hud.World.AddChild(field2681_A, forceReadableName: false, InternalMode.Disabled);
		Type86_g right = base.Ctx.Hands.Right;
		right.Method802_A(0f);
		right.Method769_A("blower");
		Type251_s.Method1832_A(right, 0.4f);
		right.field900_b = 0.04f;
		right.Method800_a(0.105000004f);
		base.Ctx.Method664_A("heatgun_loop", -40f);
		State = Stage.Heat;
		field2663_P = 0.45f;
		Method2495_d();
	}

	private void Method2495_d()
	{
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} dan putar-putar blower di atas port sampai {1} {2} bersamaan. Jangan diam di satu sudut.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), (ZoneCount <= 2) ? Type870_c.Method6855_b("kedua sisi") : Type870_c.Method6855_b("keempat sudut"), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
	}

	public bool Method2496_d(int P_0)
	{
		if (field2624_A[P_0] >= BandLo)
		{
			return field2624_A[P_0] <= Burn;
		}
		return false;
	}

	private void Method2499_A(float P_0)
	{
		field2663_P -= P_0;
		field2667_R += P_0;
		if (field2667_R > 40f)
		{
			field2668_r = 0.4f;
		}
		Heating = base.Ctx.MouseDown && field2663_P <= 0f;
		Vector3 vector = base.Ctx.Method628_a(base.Ctx.Method636_A(0.071f));
		if (field2670_s > 0f)
		{
			vector += new Vector3(Mathf.Sin(field2662_o * 2.3f + field2671_T), 0f, Mathf.Cos(field2662_o * 1.7f + field2671_T)) * (0.02f * field2670_s);
		}
		float num = 0f;
		for (int i = 0; i < ZoneCount; i++)
		{
			float num2 = 0f;
			if (Heating)
			{
				float num3 = new Vector2(vector.X - field2623_A[i].X, vector.Z - field2623_A[i].Z).Length();
				num2 = Mathf.Clamp(1f - num3 / 0.06f, 0f, 1f);
			}
			float num4 = field2624_A[i] + (field2669_S * num2 - (0.05f + 0.07f * field2624_A[i]) * field2668_r) * P_0;
			if (!CanCook)
			{
				num4 = Mathf.Min(num4, Burn - 0.02f);
			}
			field2624_A[i] = Mathf.Clamp(num4, 0f, 1.1f);
			num = Mathf.Max(num, num2);
			if (CanCook && field2624_A[i] >= Burn)
			{
				Method2500_E(i);
			}
		}
		base.Ctx.Method665_a("heatgun_loop", Heating ? (-9) : (-40), 0.9f + 0.25f * num);
		field2665_Q -= P_0;
		if (Heating && CanCook && field2665_Q <= 0f && Enumerable.Range(0, ZoneCount).Any((int num5) => field2624_A[num5] > BandHi + (Burn - BandHi) * 0.45f))
		{
			field2665_Q = 1.5f;
			base.Ctx.Method655_A(Type870_c.Method6855_b("Pindah ke sudut lain!"), Type1419_p.field13943_E, PortWorld + Vector3.Up * 0.02f, 30);
		}
		bool flag = Enumerable.Range(0, ZoneCount).All(Method2496_d);
		field2666_q = (flag ? (field2666_q + P_0) : 0f);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Sudut meleleh: {0} / {1}", BenchHud.Method874_A(Enumerable.Range(0, ZoneCount).Count(Method2496_d).ToString(), Type1419_p.field13943_E), ZoneCount));
		if (field2666_q >= 0.35f)
		{
			Method2501_E();
		}
	}

	private void Method2500_E(int P_0)
	{
		Overheats++;
		field2624_A[P_0] = BandLo - 0.12f;
		Vector3 vector = Method2414_a(P_0);
		base.Ctx.Method656_A(Hit.Miss, vector + Vector3.Up * 0.01f, Type870_c.Method6855_b("KEPANASAN!"));
		base.Ctx.Method663_A("solder_burn", -4f);
		base.Ctx.Method661_A(vector);
		MeshInstance3D field2904_A = (from meshInstance3D in field2630_A
			where GodotObject.IsInstanceValid(meshInstance3D) && meshInstance3D.Visible
			orderby meshInstance3D.Position.DistanceTo(field2623_A[P_0])
			select meshInstance3D).FirstOrDefault();
		if (field2904_A != null)
		{
			Tween tween = field2904_A.CreateTween();
			Vector3 vector2 = (field2904_A.Position - new Vector3(field2659_N, 0f, field2660_n)).Normalized() * 0.09f + Vector3.Up * 0.03f;
			tween.TweenProperty(field2904_A, "position", field2904_A.Position + vector2, 0.3499999940395355).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
			tween.Parallel().TweenProperty(field2904_A, "rotation", new Vector3(2f, 3f, 1f), 0.3499999940395355);
			tween.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field2904_A))
				{
					field2904_A.Visible = false;
				}
			}));
		}
		base.Ctx.Hud.Method919_C(CanCook ? Type870_c.Method6859_A("Satu sudut {0}: komponen kecil di sebelahnya ikut lepas. Blower harus terus {1}, panaskan sudut yang paling dingin dulu.", BenchHud.Method874_A(Type870_c.Method6855_b("kepanasan"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("berpindah"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("Suhu blower diturunkan: sudut tidak akan kepanasan lagi. Tinggal buat semuanya {0} bersamaan.", BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
	}

	private void Method2501_E()
	{
		Heating = false;
		if (field2654_a != null && GodotObject.IsInstanceValid(field2654_a))
		{
			field2654_a.Visible = false;
		}
		Type251_s.Method1832_A(base.Ctx.Hands.Right, 1f);
		base.Ctx.Method666_c("heatgun_loop");
		Vector3 portWorld = PortWorld;
		base.Ctx.Method656_A((Overheats != 0) ? Hit.Good : Hit.Perfect, portWorld, Type870_c.Method6855_b("LEPAS!"));
		base.Ctx.Method663_A("tab_release", -4f);
		base.Ctx.Hud.Method884_A(0);
		base.Ctx.Hud.Method918_b(null);
		base.Ctx.Hud.Method919_C(null);
		if (field2656_b != null)
		{
			Node3D field2905_A = field2656_b;
			Tween tween = field2905_A.CreateTween();
			tween.TweenProperty(field2905_A, "position", new Vector3(0f, 0.05f, 0f), 0.25).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
			tween.TweenProperty(field2905_A, "position", new Vector3(0.05f, 0.09f, -0.26f), 0.3499999940395355).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
			tween.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field2905_A))
				{
					field2905_A.QueueFree();
				}
			}));
			field2656_b = null;
		}
		State = Stage.Swap;
		field2674_d = 0;
		field2663_P = 0.75f;
	}

	private void Method2502_a(float P_0)
	{
		field2663_P -= P_0;
		if (field2663_P > 0f)
		{
			return;
		}
		if (field2674_d++ == 0)
		{
			if (!field2677_H)
			{
				field2677_H = true;
				Method5658_b();
			}
			field2657_C = Method2493_A(false);
			field2657_C.Position = new Vector3(0f, 0.07f, 0f);
			field2657_C.CreateTween().TweenProperty(field2657_C, "position", Vector3.Zero, 0.30000001192092896).SetTrans(Tween.TransitionType.Bounce)
				.SetEase(Tween.EaseType.Out);
			base.Ctx.Method663_A("part_snap", -3f);
			base.Ctx.Method655_A(Type870_c.Method6855_b("PORT BARU"), Type1419_p.field13956_k, PortWorld + Vector3.Up * 0.02f, 32);
			field2663_P = 0.6f;
		}
		else
		{
			Type86_g right = base.Ctx.Hands.Right;
			right.Method769_A("solder");
			right.Visible = false;
			field2652_g = Fingers;
			Method2510_G();
			field2679_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type347_C(this));
			base.Ctx.Method664_A("solder_sizzle_loop", -40f);
			State = Stage.Solder;
			Method2504_e();
			Method2506_f();
		}
	}

	private static string Method2503_a(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private void Method2504_e()
	{
		Type1076_Y.Verbatim = Type976_p.IsMobile && !Fingers;
		try
		{
			Method2505_F();
		}
		finally
		{
			Type1076_Y.Verbatim = false;
		}
	}

	private void Method2505_F()
	{
		bool fingers = Fingers;
		if (!Close)
		{
			base.Ctx.Hud.Method919_C(fingers ? Type870_c.Method6859_A("Kakinya terlalu kecil dari sini. {0} (atau ketuk barisan kaki) untuk memperbesar.", Method2503_a(Type870_c.Method6855_b("Cubit dengan dua jari"))) : Type870_c.Method6859_A("Kakinya terlalu kecil dari sini. {0} (atau klik barisan kaki) untuk memperbesar.", Method2503_a(Type870_c.Method6855_b("Putar roda mouse"))));
		}
		else if (Defects > 0 && (Marks || Counts))
		{
			base.Ctx.Hud.Method919_C(fingers ? Type870_c.Method6859_A("Kaki yang {0}: solder ulang. {1}: {2} tepat di gumpalannya. Lalu {3}.", BenchHud.Method874_A(Type870_c.Method6855_b("belum kena"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("Jembatan timah"), Type1419_p.field13947_G), Method2503_a(Type870_c.Method6855_b("ketuk")), Method2503_a(Type870_c.Method6855_b("Tes Gambar"))) : Type870_c.Method6859_A("Kaki yang {0}: solder ulang. {1}: {2} tepat di gumpalannya. Lalu {3}.", BenchHud.Method874_A(Type870_c.Method6855_b("belum kena"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("Jembatan timah"), Type1419_p.field13947_G), Method2503_a(Type870_c.Method6855_b("[lb]Klik[rb]")), Method2503_a(Type870_c.Method6855_b("Tes Gambar"))));
		}
		else if (!AllTouched)
		{
			base.Ctx.Hud.Method919_C(fingers ? Type870_c.Method6859_A("Pegang {0} dan {1} dengan dua jari, pertemukan kedua ujungnya di satu kaki. Tahan sampai {2}, lalu angkat.", Method2503_a(Type870_c.Method6855_b("SOLDER")), Method2503_a(Type870_c.Method6855_b("TIMAH")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("{0} di satu kaki, lalu {1} (atau klik kanan) untuk menyuapkan timah. Lepas saat {2}.", Method2503_a(Type870_c.Method6855_b("[lb]Tahan LMB[rb]")), Method2503_a(Type870_c.Method6855_b("tahan [lb]Spasi[rb]")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
		}
		else
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Periksa tiap kaki, lalu tekan {0}. Garis di layar TV menunjukkan letak kaki yang bermasalah.", Method2503_a(Type870_c.Method6855_b("Tes Gambar"))));
		}
	}

	private void Method2506_f()
	{
		base.Ctx.Hud.Method918_b(Counts ? Type870_c.Method6859_A("Kaki tersolder rapi: {0} / {1}", BenchHud.Method874_A(GoodCount.ToString(), Type1419_p.field13943_E), 19) : null);
		field2679_A?.Method2586_A();
	}

	private void Method2507_e(int P_0)
	{
		MeshInstance3D meshInstance3D = field2628_A[P_0];
		if (meshInstance3D != null && GodotObject.IsInstanceValid(meshInstance3D))
		{
			bool flag = field2625_A[P_0] == Joint.Good;
			bool flag2 = field2625_A[P_0] == Joint.Dry;
			meshInstance3D.Visible = flag || (flag2 && Subtle);
			if (meshInstance3D.MaterialOverride is StandardMaterial3D standardMaterial3D)
			{
				standardMaterial3D.AlbedoColor = (flag ? field2684_A : field2685_a);
				standardMaterial3D.Roughness = (flag ? 0.18f : 0.5f);
			}
			meshInstance3D.Scale = (flag ? new Vector3(0.85f, 0.7f, 2.3f) : new Vector3(0.7f, 0.55f, 1.9f));
		}
	}

	private void Method2510_G()
	{
		float y = ViewSize.Y * 0.5f + 150f;
		field2632_B = Method2511_A(new Vector2(BandMid + (field2642_l - field2641_L) * 0.2f, y), field2609_A);
		field2633_b = Method2511_A(new Vector2(BandMid - (field2642_l - field2641_L) * 0.2f, y), field2610_a);
		if (!Fingers)
		{
			field2633_b = base.Ctx.MouseScreen + field2690_D;
		}
		field2649_F = true;
	}

	private Vector2 Method2511_A(Vector2 P_0, Vector2 P_1)
	{
		float gripLen = GripLen;
		if (gripLen <= 0f)
		{
			return P_0;
		}
		Vector2 viewSize = ViewSize;
		Vector2 vector = P_0 + P_1 * gripLen;
		float num = Type1419_p.FingerSize * 0.5f;
		float num2 = Mathf.Max(44f, field2641_L + num);
		float num3 = Mathf.Min(viewSize.X - 44f, field2642_l - num);
		vector = new Vector2((num2 < num3) ? Mathf.Clamp(vector.X, num2, num3) : ((num2 + num3) * 0.5f), Mathf.Clamp(vector.Y, 110f, viewSize.Y - 44f));
		return vector - P_1 * gripLen;
	}

	private void Method2512_g()
	{
		float num = (field2642_l - field2641_L) * 0.5f / Mathf.Max(100f, field2639_K * field2636_i);
		float num2 = EdgePx / Mathf.Max(100f, field2639_K * field2636_i) + 0.0093f;
		float num3 = Method2485_D(0) - num2 + num;
		float num4 = Method2485_D(18) + num2 - num;
		field2638_j = ((num3 > num4) ? field2659_N : Mathf.Clamp(field2638_j, num3, num4));
	}

	private void Method2514_a(bool P_0)
	{
		if (Type976_p.IsMobile && field2650_f != P_0)
		{
			field2650_f = P_0;
			base.Ctx.Hud.Method930_b(!P_0);
			if (field2680_A != null && GodotObject.IsInstanceValid(field2680_A))
			{
				field2680_A.Visible = !P_0;
			}
		}
	}

	private void Method2515_H()
	{
		Vector2 viewSize = ViewSize;
		var (num, num2) = base.Ctx.Hud.Method902_A(viewSize.Y * 0.3f, viewSize.Y * 0.9f);
		if (num2 - num < 200f || (Mathf.Abs(num - field2641_L) < 1f && Mathf.Abs(num2 - field2642_l) < 1f))
		{
			return;
		}
		field2641_L = num;
		field2642_l = num2;
		Method2512_g();
		if (!Fingers)
		{
			return;
		}
		if (!field2651_G)
		{
			Method2510_G();
			return;
		}
		if (!IronHeld)
		{
			field2632_B = Method2511_A(field2632_B, field2609_A);
		}
		if (!WireHeld)
		{
			field2633_b = Method2511_A(field2633_b, field2610_a);
		}
	}

	public void Method2516_A(Vector2 P_0, float P_1)
	{
		float num = Mathf.Clamp(field2636_i * P_1, 1f, ViewMax);
		if (!(Mathf.Abs(num - field2636_i) < 0.0005f))
		{
			float num2 = field2638_j + (P_0.X - BandMid) / (field2639_K * field2636_i);
			field2636_i = num;
			field2638_j = num2 - (P_0.X - BandMid) / (field2639_K * num);
			Method2512_g();
		}
	}

	public void Method2517_B(float P_0)
	{
		field2638_j -= P_0 / Mathf.Max(100f, field2639_K * field2636_i);
		Method2512_g();
	}

	private bool Method2518_A(Vector2 P_0)
	{
		return P_0.DistanceTo(base.Ctx.Method638_B(LensWorld)) <= base.Ctx.Method638_B(LensWorld).DistanceTo(base.Ctx.Method638_B(LensEdgeWorld));
	}

	private void Method2519_h()
	{
		float num = field2636_i;
		float weight = Mathf.SmoothStep(1f, 1.5f, num);
		Vector3 vector = new Vector3(field2635_A.X, 0.01f, field2635_A.Z - field2693_v);
		float num2 = ((field2693_v > 0f) ? Mathf.Max(field2640_k, 1.12f) : field2640_k);
		Vector3 to = new Vector3(field2638_j - (BandMid - ViewSize.X * 0.5f) / Mathf.Max(100f, field2639_K * num), 0.0625f, field2661_O + 40f / Mathf.Max(100f, field2639_K * num));
		base.Ctx.Scene.Method1412_A(base.Ctx.Method627_A(vector.Lerp(to, weight)), Mathf.Lerp(num2, field2640_k * num, weight), 14f);
	}

	private int Method2520_A(Vector2 P_0, float P_1, float P_2 = 1.5f)
	{
		float pitchPx = PitchPx;
		if (pitchPx < 1f)
		{
			return -1;
		}
		Vector2 vector = base.Ctx.Method638_B(Method2428_C(0));
		float num = (P_0.X - vector.X) / pitchPx;
		int num2 = Mathf.RoundToInt(num);
		if (num2 < 0 || num2 >= 19 || Mathf.Abs(num - (float)num2) > P_1 || Mathf.Abs(P_0.Y - vector.Y) > pitchPx * P_2)
		{
			return -1;
		}
		return num2;
	}

	private void Method2521_A(int P_0, float P_1)
	{
		if (P_1 < 0.12f)
		{
			return;
		}
		Joint joint = field2625_A[P_0];
		Vector3 vector = Method2428_C(P_0);
		Tried = true;
		if (P_1 < GreenAt)
		{
			if (joint != Joint.Good)
			{
				field2625_A[P_0] = Joint.Dry;
				field2626_a[P_0] = 0f;
				Method2507_e(P_0);
			}
			base.Ctx.Method655_A(Type870_c.Method6855_b("BELUM KENA"), Type1419_p.field13950_h, vector + Vector3.Up * 0.014f, 28);
			base.Ctx.Method663_A("ui_error", -14f);
		}
		else
		{
			bool flag = P_1 > OverAt && !field2678_h;
			field2625_A[P_0] = Joint.Good;
			field2626_a[P_0] = ((joint == Joint.Dry) ? 0.85f : (flag ? 0.9f : 1f));
			Method2507_e(P_0);
			base.Ctx.Method661_A(vector, 2);
			int num = ((P_0 < 18) ? P_0 : (P_0 - 1));
			if (flag && !field2627_A[num])
			{
				field2627_A[num] = true;
				BridgesMade++;
				field2629_a[num].Visible = true;
				base.Ctx.Method655_A(Type870_c.Method6855_b("TIMAH MENUMPUK"), Type1419_p.field13950_h, vector + Vector3.Up * 0.014f, 28);
				base.Ctx.Method663_A("ui_error", -14f);
			}
			else
			{
				base.Ctx.Method655_A(Type870_c.Method6855_b("RAPI"), Type1419_p.field13945_F, vector + Vector3.Up * 0.014f, 26);
				base.Ctx.Method663_A("solder_done", -9f, 1f + 0.015f * (float)P_0);
			}
		}
		Method2506_f();
		Method2504_e();
	}

	private void Method2522_I()
	{
		bool fingers = Fingers;
		if (fingers != field2652_g)
		{
			field2652_g = fingers;
			field2631_A.Clear();
			field2651_G = false;
			if (State == Stage.Solder)
			{
				Method2510_G();
				Method2504_e();
			}
		}
	}

	private void Method2523_b(float P_0)
	{
		field2665_Q -= P_0;
		if (!field2649_F)
		{
			Method2510_G();
		}
		Method2522_I();
		bool fingers = Fingers;
		bool flag;
		bool flag2;
		if (fingers)
		{
			flag = IronHeld;
			flag2 = WireHeld;
		}
		else
		{
			field2632_B = base.Ctx.MouseScreen;
			flag = base.Ctx.MouseDown && field2675_E < 0 && !field2648_e;
			flag2 = Input.IsKeyPressed(Key.Space) || Input.IsMouseButtonPressed(MouseButton.Right);
			Vector2 to = field2632_B + (flag2 ? new Vector2(-5f, 3f) : field2690_D);
			field2633_b = field2633_b.Lerp(to, Type1078_Z.Method10151_A(flag2 ? 30f : 14f, P_0));
		}
		field2634_C = ((field2644_m > 0f) ? (new Vector2(Mathf.Sin(field2662_o * 2.9f + field2671_T), Mathf.Cos(field2662_o * 2.1f + field2671_T)) * (0.16f * field2644_m * Mathf.Min(PitchPx, 90f))) : Vector2.Zero);
		IronDown = flag;
		WireOn = flag2;
		bool close = Close;
		if (close && field2645_D < 0 && (fingers ? flag : base.Ctx.Scene.PointerOnDesk))
		{
			float edgePx = EdgePx;
			float x = IronTip.X;
			float num = 0f;
			if (x < field2641_L + edgePx)
			{
				num = 0f - Mathf.Clamp((field2641_L + edgePx - x) / edgePx, 0f, 1f);
			}
			else if (x > field2642_l - edgePx)
			{
				num = Mathf.Clamp((x - (field2642_l - edgePx)) / edgePx, 0f, 1f);
			}
			if (num != 0f)
			{
				field2638_j += num * 0.0062f * 7f * P_0;
				Method2512_g();
			}
		}
		if (close != field2647_E)
		{
			field2647_E = close;
			Method2514_a(close);
			Method2504_e();
		}
		Method2515_H();
		Method2519_h();
		Vector2 ironTip = IronTip;
		int num2 = ((flag && close) ? Method2520_A(ironTip, 0.42f) : (-1));
		if (field2645_D >= 0 && flag && Method2520_A(ironTip, 0.64f, 1.8f) == field2645_D)
		{
			num2 = field2645_D;
		}
		bool flag3 = num2 >= 0 && flag2 && (!fingers || Method2524_F(num2));
		if (field2645_D >= 0 && (num2 != field2645_D || !flag3))
		{
			int num3 = field2645_D;
			field2645_D = -1;
			Method2521_A(num3, Fill);
			Fill = 0f;
		}
		if (!(flag && flag2))
		{
			field2646_d = false;
		}
		if (field2645_D < 0 && flag3 && !field2646_d)
		{
			if (field2625_A[num2] == Joint.Good)
			{
				if (field2665_Q <= 0f)
				{
					field2665_Q = 1.2f;
					base.Ctx.Method655_A(Type870_c.Method6855_b("Sudah rapi"), Type1419_p.field13956_k, Method2428_C(num2) + Vector3.Up * 0.014f, 24);
				}
			}
			else
			{
				field2645_D = num2;
				Fill = 0f;
				field2643_M = 0f;
			}
		}
		else if (field2645_D < 0 && flag && flag2 && !close && State == Stage.Solder)
		{
			Method2534_A(Type870_c.Method6855_b("Perbesar dulu"), RowWorld + Vector3.Up * 0.02f);
		}
		if (field2645_D >= 0)
		{
			Fill += P_0;
			field2643_M -= P_0;
			if (field2643_M <= 0f)
			{
				field2643_M = 0.22f;
				base.Ctx.Method661_A(Method2428_C(field2645_D), 1);
			}
			if (Fill >= FillMax)
			{
				int num4 = field2645_D;
				field2645_D = -1;
				field2646_d = true;
				Method2521_A(num4, Fill);
				Fill = 0f;
			}
		}
		base.Ctx.Method665_a("solder_sizzle_loop", (field2645_D >= 0) ? (-9) : (-40), (field2645_D >= 0) ? (0.95f + 0.25f * Mathf.Clamp(Fill / FillMax, 0f, 1f)) : 1f);
	}

	private bool Method2524_F(int P_0)
	{
		float pitchPx = PitchPx;
		Vector2 vector = base.Ctx.Method638_B(Method2428_C(P_0));
		if (Mathf.Abs(field2633_b.X - vector.X) <= pitchPx * 1.15f)
		{
			return Mathf.Abs(field2633_b.Y - vector.Y) <= pitchPx * 1.9f;
		}
		return false;
	}

	private void Method2525_A(int P_0, Vector2 P_1)
	{
		Type337_b type337_b = new Type337_b
		{
			field2717_A = P_1,
			field2718_a = P_1
		};
		float num = Type1419_p.FingerSize * 0.95f;
		float num2 = (IronHeld ? float.MaxValue : P_1.DistanceTo(IronGrip));
		float num3 = (WireHeld ? float.MaxValue : P_1.DistanceTo(WireGrip));
		if (num2 <= num && num2 <= num3)
		{
			type337_b.field2716_A = Role.Iron;
			type337_b.field2719_B = field2632_B - P_1;
			field2651_G = true;
		}
		else if (num3 <= num)
		{
			type337_b.field2716_A = Role.Wire;
			type337_b.field2719_B = field2633_b - P_1;
			field2651_G = true;
		}
		else
		{
			type337_b.field2721_A = Method2528_a(P_1);
		}
		field2631_A[P_0] = type337_b;
	}

	private void Method2526_a(int P_0, Vector2 P_1)
	{
		if (!field2631_A.TryGetValue(P_0, out var field2906_A))
		{
			return;
		}
		Vector2 field2717_A = field2906_A.field2717_A;
		field2906_A.field2717_A = P_1;
		if (P_1.DistanceTo(field2906_A.field2718_a) > 14f)
		{
			field2906_A.field2720_A = true;
		}
		switch (field2906_A.field2716_A)
		{
		case Role.Iron:
			field2632_B = Method2511_A(P_1 + field2906_A.field2719_B, field2609_A);
			return;
		case Role.Wire:
			field2633_b = Method2511_A(P_1 + field2906_A.field2719_B, field2610_a);
			return;
		}
		Type337_b type337_b = field2631_A.Values.FirstOrDefault((Type337_b type337_b2) => type337_b2 != field2906_A && type337_b2.field2716_A == Role.Free);
		if (type337_b != null)
		{
			type337_b.field2720_A = true;
			field2906_A.field2720_A = true;
			float num = field2717_A.DistanceTo(type337_b.field2717_A);
			float num2 = P_1.DistanceTo(type337_b.field2717_A);
			if (num > 8f && num2 > 8f)
			{
				Method2516_A((P_1 + type337_b.field2717_A) * 0.5f, num2 / num);
			}
			Method2517_B((P_1.X - field2717_A.X) * 0.5f);
		}
		else if (field2906_A.field2720_A)
		{
			Method2517_B(P_1.X - field2717_A.X);
		}
	}

	private void Method2527_B(int P_0, Vector2 P_1)
	{
		if (field2631_A.Remove(P_0, out var value) && value.field2716_A == Role.Free && !value.field2720_A && State == Stage.Solder)
		{
			if (value.field2721_A >= 0 && field2627_A[value.field2721_A])
			{
				Method2529_f(value.field2721_A);
			}
			else if (!Close && Method2518_A(P_1))
			{
				Method2516_A(P_1, ViewMax / field2636_i);
			}
		}
	}

	private int Method2528_a(Vector2 P_0)
	{
		int result = -1;
		float num = BridgeRadius;
		for (int i = 0; i < 18; i++)
		{
			if (field2627_A[i])
			{
				float num2 = base.Ctx.Method638_B(Method2429_c(i)).DistanceTo(P_0);
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	private void Method2529_f(int P_0)
	{
		field2627_A[P_0] = false;
		if (field2629_a[P_0] != null && GodotObject.IsInstanceValid(field2629_a[P_0]))
		{
			field2629_a[P_0].Visible = false;
		}
		base.Ctx.Hands.Right.Method804_B();
		base.Ctx.Method663_A("solder_done", -6f);
		base.Ctx.Method661_A(Method2429_c(P_0), 3);
		base.Ctx.Method655_A(Type870_c.Method6855_b("TIMAH TERANGKAT"), Type1419_p.field13945_F, Method2429_c(P_0) + Vector3.Up * 0.014f, 28);
		Method2506_f();
		Method2504_e();
	}

	public void Method2530_i()
	{
		if (State == Stage.Solder)
		{
			if (!AllTouched)
			{
				Method2534_A(Type870_c.Method6855_b("Masih ada kaki yang belum disolder"), PortWorld + Vector3.Up * 0.02f);
				return;
			}
			field2645_D = -1;
			Fill = 0f;
			bool ironDown = (WireOn = false);
			IronDown = ironDown;
			field2631_A.Clear();
			field2637_J = field2636_i;
			field2636_i = 1f;
			field2647_E = false;
			Method2514_a(false);
			Method2519_h();
			base.Ctx.Method665_a("solder_sizzle_loop", -40f);
			State = Stage.Test;
			field2674_d = 0;
			field2663_P = 1f;
			field2680_A?.Method2606_a();
			base.Ctx.Method663_A("ui_click", -4f);
			base.Ctx.Hud.Method919_C(null);
		}
	}

	private void Method2531_C(float P_0)
	{
		field2663_P -= P_0;
		if (field2663_P > 0f)
		{
			return;
		}
		if (field2674_d++ == 0)
		{
			bool flag = Defects == 0;
			field2680_A?.Method2607_A(flag);
			if (flag)
			{
				base.Ctx.Method656_A((Fails != 0 || BridgesMade != 0) ? Hit.Good : Hit.Perfect, PortWorld, Type870_c.Method6855_b("GAMBAR MUNCUL!"));
				base.Ctx.Method663_A("quiz_correct", -3f);
				base.Ctx.Hud.Method884_A(1);
				base.Ctx.Hud.Method884_A(2);
				field2663_P = 1.3f;
			}
			else
			{
				Fails++;
				Marks = true;
				base.Ctx.Method656_A(Hit.Miss, PortWorld, Type870_c.Method6855_b("GAMBAR BERGARIS"));
				base.Ctx.Method663_A("quiz_wrong", -3f);
				field2663_P = 1.7f;
			}
			return;
		}
		if (Defects == 0)
		{
			Method2532_J();
			return;
		}
		if (Fails >= 3)
		{
			field2678_h = true;
			for (int i = 0; i < 19; i++)
			{
				if (field2625_A[i] != Joint.Good)
				{
					field2625_A[i] = Joint.Good;
					field2626_a[i] = 0.3f;
					Method2507_e(i);
				}
			}
			for (int j = 0; j < 18; j++)
			{
				if (field2627_A[j])
				{
					field2627_A[j] = false;
					field2629_a[j].Visible = false;
				}
			}
			base.Ctx.Method655_A(Type870_c.Method6855_b("Dirapikan ulang"), Type1419_p.field13943_E, PortWorld + Vector3.Up * 0.02f, 30);
		}
		State = Stage.Solder;
		field2680_A?.Method2605_A();
		if (Defects > 0)
		{
			field2636_i = field2637_J;
			Method2512_g();
		}
		Method2506_f();
		base.Ctx.Hud.Method919_C((Defects == 0) ? Type870_c.Method6859_A("Semua kaki sudah dirapikan. Tekan {0} sekali lagi.", BenchHud.Method874_A(Type870_c.Method6855_b("Tes Gambar"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("Garis di TV = kaki yang bermasalah, sekarang {0}. {1}: solder ulang. {2}: {3} di gumpalannya.", BenchHud.Method874_A(Type870_c.Method6855_b("dilingkari"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Belum kena"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("Jembatan timah"), Type1419_p.field13947_G), BenchHud.Method874_A(Type976_p.IsMobile ? Type870_c.Method6855_b("ketuk") : Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E)));
	}

	private void Method2532_J()
	{
		State = Stage.Fit;
		field2674_d = 0;
		field2663_P = 0.2f;
		float num = Mathf.Max(0.4f, 1f - 0.15f * (float)Overheats);
		float num2 = Mathf.Max(0.2f, field2626_a.Average() - 0.04f * (float)BridgesMade - 0.12f * (float)Fails);
		field2673_U = Mathf.Clamp(0.35f * num + 0.65f * num2 - ((field2682_A != null) ? 0f : Method5672_a(field2672_t, 0.15f)), 0.15f, 1f);
		field2682_A?.Method2679_a();
		Method2514_a(false);
		base.Ctx.Method666_c("solder_sizzle_loop");
		base.Ctx.Hud.Method918_b(null);
		base.Ctx.Hud.Method919_C(null);
	}

	private void Method2533_c(float P_0)
	{
		field2663_P -= P_0;
		if (field2663_P > 0f)
		{
			return;
		}
		switch (field2674_d++)
		{
		case 0:
		{
			if (field2681_A != null && GodotObject.IsInstanceValid(field2681_A))
			{
				field2681_A.QueueFree();
			}
			field2681_A = null;
			if (field2679_A != null && GodotObject.IsInstanceValid(field2679_A))
			{
				base.Ctx.Hud.Method897_A(field2679_A);
			}
			if (field2680_A != null && GodotObject.IsInstanceValid(field2680_A))
			{
				base.Ctx.Hud.Method897_A(field2680_A);
			}
			field2679_A = null;
			field2680_A = null;
			if (field2655_B != null && GodotObject.IsInstanceValid(field2655_B))
			{
				Node3D field2907_A = field2655_B;
				Tween tween = field2907_A.CreateTween();
				tween.TweenProperty(field2907_A, "position", new Vector3(0f, 0.05f, -0.4f), 0.3499999940395355).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
				tween.TweenCallback(Callable.From(delegate
				{
					if (GodotObject.IsInstanceValid(field2907_A))
					{
						field2907_A.QueueFree();
					}
				}));
				field2655_B = null;
			}
			base.Ctx.Scene.Method1412_A(null);
			base.Ctx.Method680_A(false);
			base.Ctx.Hud.Method928_a(true);
			Type86_g right = base.Ctx.Hands.Right;
			right.Visible = true;
			right.Method769_A(base.Ctx.CurrentTool ?? "pinset");
			right.field901_C = 1f;
			right.Method800_a();
			field2663_P = 0.6f;
			break;
		}
		case 1:
			base.Ctx.Fault.Method1886_A(false);
			if (field2653_A != null && GodotObject.IsInstanceValid(field2653_A))
			{
				field2653_A.Position = base.Ctx.Fault.Method1876_a(field2653_A).Origin + Vector3.Up * 0.05f;
				base.Ctx.Method670_A(field2653_A, 0.3f);
				Vector3 vector = base.Ctx.Method643_A(field2654_a ?? field2653_A);
				base.Ctx.Method660_A(vector + Vector3.Up * 0.004f, new Color("#DDEBFF"), 0.04f);
				base.Ctx.Method655_A(Type870_c.Method6855_b("TERPASANG!"), Type1419_p.field13945_F, vector + Vector3.Up * 0.014f, 34);
			}
			base.Ctx.Method663_A("part_snap", -2f);
			field2663_P = 0.85f;
			break;
		default:
			State = Stage.Done;
			Method5656_A(field2673_U);
			break;
		}
	}

	private void Method2534_A(string P_0, Vector3 P_1)
	{
		if (!(field2664_p > 0f))
		{
			field2664_p = 0.7f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, P_1, 30);
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public override void Virtual_A(string P_0)
	{
		if (State == Stage.Heat)
		{
			base.Ctx.Hands.Right.Method769_A("blower");
			Type251_s.Method1832_A(base.Ctx.Hands.Right, 0.4f);
			return;
		}
		Stage state = State;
		if ((uint)(state - 4) <= 1u)
		{
			base.Ctx.Hands.Right.Method769_A("solder");
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		Type976_p.Method7644_A(P_0);
		Method2522_I();
		if (P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode })
		{
			bool flag = (((ulong)(keycode - 4194309) <= 1uL) ? true : false);
			if (flag && State == Stage.Solder)
			{
				Method2530_i();
			}
			return;
		}
		if (State == Stage.Solder)
		{
			if (P_0 is InputEventMouseButton inputEventMouseButton)
			{
				if (inputEventMouseButton.Pressed)
				{
					MouseButton buttonIndex = inputEventMouseButton.ButtonIndex;
					if ((ulong)(buttonIndex - 4) <= 1uL)
					{
						Method2516_A(base.Ctx.MouseScreen, (inputEventMouseButton.ButtonIndex == MouseButton.WheelUp) ? 1.22f : 0.8196721f);
						return;
					}
				}
			}
			else
			{
				if (P_0 is InputEventMagnifyGesture inputEventMagnifyGesture)
				{
					Method2516_A(inputEventMagnifyGesture.Position, Mathf.Clamp(inputEventMagnifyGesture.Factor, 0.8f, 1.25f));
					return;
				}
				if (P_0 is InputEventPanGesture inputEventPanGesture)
				{
					Method2517_B((0f - inputEventPanGesture.Delta.X) * 24f);
					return;
				}
				if (!(P_0 is InputEventMouseMotion inputEventMouseMotion))
				{
					if (P_0 is InputEventScreenTouch { Pressed: not false } inputEventScreenTouch && Fingers)
					{
						Method2525_A(inputEventScreenTouch.Index, inputEventScreenTouch.Position);
						return;
					}
				}
				else if ((inputEventMouseMotion.ButtonMask & MouseButtonMask.Middle) != (MouseButtonMask)0L)
				{
					Method2517_B(inputEventMouseMotion.Relative.X);
					return;
				}
			}
			if (Fingers)
			{
				return;
			}
		}
		if (!(P_0 is InputEventMouseButton inputEventMouseButton2) || inputEventMouseButton2.ButtonIndex != MouseButton.Left)
		{
			return;
		}
		if (inputEventMouseButton2.Pressed)
		{
			if (State == Stage.Pick)
			{
				Method2489_b();
			}
			else if (State == Stage.Solder)
			{
				field2675_E = Method2528_a(base.Ctx.MouseScreen);
				field2676_c = base.Ctx.MouseScreen;
				field2648_e = field2675_E < 0 && !Close && Method2518_A(field2676_c);
			}
		}
		else
		{
			if (State != Stage.Solder)
			{
				return;
			}
			int num = field2675_E;
			bool flag2 = field2648_e;
			field2675_E = -1;
			field2648_e = false;
			if (!(base.Ctx.MouseScreen.DistanceTo(field2676_c) >= 16f))
			{
				if (num >= 0 && field2627_A[num])
				{
					Method2529_f(num);
				}
				else if (flag2 && !Close)
				{
					Method2516_A(field2676_c, ViewMax / field2636_i);
				}
			}
		}
	}

	private void Method2537_j()
	{
		if (field2623_A.Count == 0 || base.Ctx.Scene == null || !base.Ctx.Scene.CameraSettled)
		{
			return;
		}
		float num = float.MaxValue;
		for (int i = 0; i < field2623_A.Count; i++)
		{
			num = Mathf.Min(num, base.Ctx.Method638_B(Method2414_a(i)).Y);
		}
		if (field2694_W > 0f && (num - field2695_w) / field2694_W > 50f)
		{
			field2696_X = (num - field2695_w) / field2694_W;
		}
		field2694_W = 0f;
		float num2 = base.Ctx.Hud.TopSlotBottom + 58f - num;
		if (!(num2 < 2f) && !(field2693_v >= 0.12f))
		{
			if (field2696_X <= 0f)
			{
				field2696_X = Mathf.Max(200f, base.Ctx.Method640_C(Method2414_a(0)) * 0.5f);
			}
			float num3 = Mathf.Min(num2 / field2696_X, 0.12f - field2693_v);
			field2695_w = num;
			field2694_W = num3;
			field2693_v += num3;
			base.Ctx.Scene.Method1412_A(base.Ctx.Method627_A(field2691_a + new Vector3(0f, 0f, 0f - field2693_v)), Mathf.Max(field2692_V, 1.12f));
		}
	}

	public override void _Input(InputEvent P_0)
	{
		Type976_p.Method7644_A(P_0);
		Method2522_I();
		if (Fingers && field2631_A.Count != 0)
		{
			if (State != Stage.Solder || !base.Running)
			{
				field2631_A.Clear();
			}
			else if (P_0 is InputEventScreenDrag inputEventScreenDrag)
			{
				Method2526_a(inputEventScreenDrag.Index, inputEventScreenDrag.Position);
			}
			else if (P_0 is InputEventScreenTouch { Pressed: false } inputEventScreenTouch)
			{
				Method2527_B(inputEventScreenTouch.Index, inputEventScreenTouch.Position);
			}
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field2662_o += num;
		field2664_p -= num;
		switch (State)
		{
		case Stage.Arrive:
			field2663_P -= num;
			if (field2663_P <= 0f)
			{
				Method2494_D();
			}
			break;
		case Stage.Heat:
			Method2537_j();
			Method2499_A(num);
			break;
		case Stage.Swap:
			Method2502_a(num);
			break;
		case Stage.Solder:
			Method2523_b(num);
			break;
		case Stage.Test:
			Method2531_C(num);
			break;
		case Stage.Fit:
			Method2533_c(num);
			break;
		}
		field2682_A?.Method2677_A(num);
	}

	public override void Virtual_a()
	{
		field2682_A?.Method2680_B();
		if (field2681_A != null && GodotObject.IsInstanceValid(field2681_A))
		{
			field2681_A.QueueFree();
		}
		field2681_A = null;
		Type86_g type86_g = base.Ctx?.Hands?.Right;
		if (type86_g != null && GodotObject.IsInstanceValid(type86_g))
		{
			Type251_s.Method1832_A(type86_g, 1f);
			type86_g.Visible = true;
		}
		field2631_A.Clear();
		if (field2650_f)
		{
			field2650_f = false;
			base.Ctx?.Hud?.Method930_b(true);
		}
		if (!base.Finished)
		{
			base.Ctx.Fault?.Method1886_A(true);
			base.Ctx.Scene?.Method1412_A(null);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(55)
		{
			new MethodInfo(Type338_C.field2722_A, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2723_a, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2724_B, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2725_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2726_C, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2727_c, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2728_D, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2729_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2730_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2731_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2732_F, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MeshInstance3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "rough", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "metal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2733_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2734_G, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "old", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2735_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2736_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2737_h, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2738_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2739_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2740_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2741_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2742_K, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "word", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2743_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2744_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2745_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2746_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2747_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2748_N, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "tail", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2749_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2750_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2751_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2752_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "factor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2753_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dx", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2754_Q, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2755_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2756_R, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "tolX", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "tolY", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2757_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "held", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2758_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2759_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2760_T, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "pin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2761_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2762_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2763_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2764_V, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2765_v, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2766_W, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2767_w, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2768_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2769_x, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2770_Y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2771_y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2772_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type338_C.field2773_z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type338_C.field2774_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type338_C.field2775_aa, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type338_C.field2776_aB, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type338_C.field2722_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2413_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2723_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2414_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2724_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Joint>(Method2426_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2725_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2427_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2726_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2428_C(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2727_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2429_c(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2728_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2485_D(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2729_d && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2730_E && P_1.Count == 0)
		{
			Method2489_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2731_e && P_1.Count == 0)
		{
			Method2490_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2732_F && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method2491_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5])));
			return true;
		}
		if (method == Type338_C.field2733_f && P_1.Count == 0)
		{
			Method2492_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2734_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method2493_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2735_g && P_1.Count == 0)
		{
			Method2494_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2736_H && P_1.Count == 0)
		{
			Method2495_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2737_h && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2496_d(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2738_I && P_1.Count == 1)
		{
			Method2499_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2739_i && P_1.Count == 1)
		{
			Method2500_E(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2740_J && P_1.Count == 0)
		{
			Method2501_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2741_j && P_1.Count == 1)
		{
			Method2502_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2742_K && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method2503_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2743_k && P_1.Count == 0)
		{
			Method2504_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2744_L && P_1.Count == 0)
		{
			Method2505_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2745_l && P_1.Count == 0)
		{
			Method2506_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2746_M && P_1.Count == 1)
		{
			Method2507_e(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2747_m && P_1.Count == 0)
		{
			Method2510_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2748_N && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method2511_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type338_C.field2749_n && P_1.Count == 0)
		{
			Method2512_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2750_O && P_1.Count == 1)
		{
			Method2514_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2751_o && P_1.Count == 0)
		{
			Method2515_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2752_P && P_1.Count == 2)
		{
			Method2516_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2753_p && P_1.Count == 1)
		{
			Method2517_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2754_Q && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2518_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2755_q && P_1.Count == 0)
		{
			Method2519_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2756_R && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method2520_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type338_C.field2757_r && P_1.Count == 2)
		{
			Method2521_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2758_S && P_1.Count == 0)
		{
			Method2522_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2759_s && P_1.Count == 1)
		{
			Method2523_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2760_T && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2524_F(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2761_t && P_1.Count == 2)
		{
			Method2525_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2762_U && P_1.Count == 2)
		{
			Method2526_a(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2763_u && P_1.Count == 2)
		{
			Method2527_B(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2764_V && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method2528_a(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type338_C.field2765_v && P_1.Count == 1)
		{
			Method2529_f(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2766_W && P_1.Count == 0)
		{
			Method2530_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2767_w && P_1.Count == 1)
		{
			Method2531_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2768_X && P_1.Count == 0)
		{
			Method2532_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2769_x && P_1.Count == 1)
		{
			Method2533_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2770_Y && P_1.Count == 2)
		{
			Method2534_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2771_y && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2772_Z && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2773_z && P_1.Count == 0)
		{
			Method2537_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2774_aA && P_1.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2775_aa && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type338_C.field2776_aB && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method2543_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type338_C.field2732_F && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method2491_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5])));
			return true;
		}
		if (method == Type338_C.field2742_K && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method2503_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type338_C.field2722_A)
		{
			return true;
		}
		if (method == Type338_C.field2723_a)
		{
			return true;
		}
		if (method == Type338_C.field2724_B)
		{
			return true;
		}
		if (method == Type338_C.field2725_b)
		{
			return true;
		}
		if (method == Type338_C.field2726_C)
		{
			return true;
		}
		if (method == Type338_C.field2727_c)
		{
			return true;
		}
		if (method == Type338_C.field2728_D)
		{
			return true;
		}
		if (method == Type338_C.field2729_d)
		{
			return true;
		}
		if (method == Type338_C.field2730_E)
		{
			return true;
		}
		if (method == Type338_C.field2731_e)
		{
			return true;
		}
		if (method == Type338_C.field2732_F)
		{
			return true;
		}
		if (method == Type338_C.field2733_f)
		{
			return true;
		}
		if (method == Type338_C.field2734_G)
		{
			return true;
		}
		if (method == Type338_C.field2735_g)
		{
			return true;
		}
		if (method == Type338_C.field2736_H)
		{
			return true;
		}
		if (method == Type338_C.field2737_h)
		{
			return true;
		}
		if (method == Type338_C.field2738_I)
		{
			return true;
		}
		if (method == Type338_C.field2739_i)
		{
			return true;
		}
		if (method == Type338_C.field2740_J)
		{
			return true;
		}
		if (method == Type338_C.field2741_j)
		{
			return true;
		}
		if (method == Type338_C.field2742_K)
		{
			return true;
		}
		if (method == Type338_C.field2743_k)
		{
			return true;
		}
		if (method == Type338_C.field2744_L)
		{
			return true;
		}
		if (method == Type338_C.field2745_l)
		{
			return true;
		}
		if (method == Type338_C.field2746_M)
		{
			return true;
		}
		if (method == Type338_C.field2747_m)
		{
			return true;
		}
		if (method == Type338_C.field2748_N)
		{
			return true;
		}
		if (method == Type338_C.field2749_n)
		{
			return true;
		}
		if (method == Type338_C.field2750_O)
		{
			return true;
		}
		if (method == Type338_C.field2751_o)
		{
			return true;
		}
		if (method == Type338_C.field2752_P)
		{
			return true;
		}
		if (method == Type338_C.field2753_p)
		{
			return true;
		}
		if (method == Type338_C.field2754_Q)
		{
			return true;
		}
		if (method == Type338_C.field2755_q)
		{
			return true;
		}
		if (method == Type338_C.field2756_R)
		{
			return true;
		}
		if (method == Type338_C.field2757_r)
		{
			return true;
		}
		if (method == Type338_C.field2758_S)
		{
			return true;
		}
		if (method == Type338_C.field2759_s)
		{
			return true;
		}
		if (method == Type338_C.field2760_T)
		{
			return true;
		}
		if (method == Type338_C.field2761_t)
		{
			return true;
		}
		if (method == Type338_C.field2762_U)
		{
			return true;
		}
		if (method == Type338_C.field2763_u)
		{
			return true;
		}
		if (method == Type338_C.field2764_V)
		{
			return true;
		}
		if (method == Type338_C.field2765_v)
		{
			return true;
		}
		if (method == Type338_C.field2766_W)
		{
			return true;
		}
		if (method == Type338_C.field2767_w)
		{
			return true;
		}
		if (method == Type338_C.field2768_X)
		{
			return true;
		}
		if (method == Type338_C.field2769_x)
		{
			return true;
		}
		if (method == Type338_C.field2770_Y)
		{
			return true;
		}
		if (method == Type338_C.field2771_y)
		{
			return true;
		}
		if (method == Type338_C.field2772_Z)
		{
			return true;
		}
		if (method == Type338_C.field2773_z)
		{
			return true;
		}
		if (method == Type338_C.field2774_aA)
		{
			return true;
		}
		if (method == Type338_C.field2775_aa)
		{
			return true;
		}
		if (method == Type338_C.field2776_aB)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type339_c.field2777_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type339_c.field2779_B)
		{
			BandLo = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2780_b)
		{
			BandHi = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2781_C)
		{
			Burn = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2783_D)
		{
			Overheats = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2784_d)
		{
			Heating = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2787_F)
		{
			ViewMax = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2796_j)
		{
			IronDown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2797_K)
		{
			WireOn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2801_M)
		{
			Fill = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2802_m)
		{
			GreenAt = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2803_N)
		{
			OverAt = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2805_O)
		{
			Tried = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2812_r)
		{
			BridgesMade = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2813_S)
		{
			Fails = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2814_s)
		{
			Marks = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2815_T)
		{
			Counts = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2816_t)
		{
			Subtle = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2831_aB)
		{
			field2624_A = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type339_c.field2835_aD)
		{
			field2632_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type339_c.field2836_ad)
		{
			field2633_b = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type339_c.field2837_aE)
		{
			field2634_C = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type339_c.field2838_ae)
		{
			field2635_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type339_c.field2839_aF)
		{
			field2636_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2840_af)
		{
			field2637_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2841_aG)
		{
			field2638_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2842_ag)
		{
			field2639_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2843_aH)
		{
			field2640_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2844_ah)
		{
			field2641_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2845_aI)
		{
			field2642_l = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2846_ai)
		{
			field2643_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2847_aJ)
		{
			field2644_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2848_aj)
		{
			field2645_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2849_aK)
		{
			field2646_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2850_ak)
		{
			field2647_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2851_aL)
		{
			field2648_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2852_al)
		{
			field2649_F = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2853_aM)
		{
			field2650_f = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2854_am)
		{
			field2651_G = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2855_aN)
		{
			field2652_g = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2856_an)
		{
			field2653_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type339_c.field2857_aO)
		{
			field2654_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type339_c.field2858_ao)
		{
			field2655_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type339_c.field2859_aP)
		{
			field2656_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type339_c.field2860_ap)
		{
			field2657_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type339_c.field2861_aQ)
		{
			field2658_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type339_c.field2862_aq)
		{
			field2659_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2863_aR)
		{
			field2660_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2864_ar)
		{
			field2661_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2865_aS)
		{
			field2662_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2866_as)
		{
			field2663_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2867_aT)
		{
			field2664_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2868_at)
		{
			field2665_Q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2869_aU)
		{
			field2666_q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2870_au)
		{
			field2667_R = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2871_aV)
		{
			field2668_r = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2872_av)
		{
			field2669_S = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2873_aW)
		{
			field2670_s = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2874_aw)
		{
			field2671_T = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2875_aX)
		{
			field2672_t = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2876_ax)
		{
			field2673_U = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2877_aY)
		{
			field2674_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2878_ay)
		{
			field2675_E = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2879_aZ)
		{
			field2676_c = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type339_c.field2880_az)
		{
			field2677_H = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2881_BA)
		{
			field2678_h = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type339_c.field2882_Ba)
		{
			field2679_A = VariantUtils.ConvertTo<Type347_C>(in value);
			return true;
		}
		if (name == Type339_c.field2883_BB)
		{
			field2680_A = VariantUtils.ConvertTo<Type351_z>(in value);
			return true;
		}
		if (name == Type339_c.field2884_Bb)
		{
			field2681_A = VariantUtils.ConvertTo<Type356_A>(in value);
			return true;
		}
		if (name == Type339_c.field2885_BC)
		{
			field2689_e = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type339_c.field2886_Bc)
		{
			field2691_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type339_c.field2887_BD)
		{
			field2692_V = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2888_Bd)
		{
			field2693_v = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2889_BE)
		{
			field2694_W = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2890_Be)
		{
			field2695_w = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type339_c.field2891_BF)
		{
			field2696_X = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type339_c.field2777_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type339_c.field2778_a)
		{
			from = ZoneCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type339_c.field2779_B)
		{
			from2 = BandLo;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2780_b)
		{
			from2 = BandHi;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2781_C)
		{
			from2 = Burn;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type339_c.field2782_c)
		{
			from3 = CanCook;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2783_D)
		{
			from = Overheats;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2784_d)
		{
			from3 = Heating;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		Vector3 from4;
		if (name == Type339_c.field2785_E)
		{
			from4 = RowWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type339_c.field2786_e)
		{
			from2 = View;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2787_F)
		{
			from2 = ViewMax;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2788_f)
		{
			from2 = PitchPx;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2789_G)
		{
			from3 = Close;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2790_g)
		{
			from2 = BandLeft;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2791_H)
		{
			from2 = BandRight;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Vector2 from5;
		if (name == Type339_c.field2792_h)
		{
			from5 = IronTip;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type339_c.field2793_I)
		{
			from5 = WireTip;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type339_c.field2794_i)
		{
			from5 = IronGrip;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type339_c.field2795_J)
		{
			from5 = WireGrip;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type339_c.field2796_j)
		{
			from3 = IronDown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2797_K)
		{
			from3 = WireOn;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2798_k)
		{
			from3 = IronHeld;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2799_L)
		{
			from3 = WireHeld;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2800_l)
		{
			from = OnPin;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2801_M)
		{
			from2 = Fill;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2802_m)
		{
			from2 = GreenAt;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2803_N)
		{
			from2 = OverAt;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2804_n)
		{
			from2 = FillMax;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2805_O)
		{
			from3 = Tried;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2806_o)
		{
			from = NextPin;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2807_P)
		{
			from = GoodCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2808_p)
		{
			from = DryCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2809_Q)
		{
			from = BridgeCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2810_q)
		{
			from = Defects;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2811_R)
		{
			from3 = AllTouched;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2812_r)
		{
			from = BridgesMade;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2813_S)
		{
			from = Fails;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2814_s)
		{
			from3 = Marks;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2815_T)
		{
			from3 = Counts;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2816_t)
		{
			from3 = Subtle;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type339_c.field2817_U)
		{
			value = VariantUtils.CreateFrom<Type347_C>(Card);
			return true;
		}
		if (name == Type339_c.field2818_u)
		{
			value = VariantUtils.CreateFrom<Type351_z>(Tv);
			return true;
		}
		if (name == Type339_c.field2819_V)
		{
			value = VariantUtils.CreateFrom<Node3D>(BadPort);
			return true;
		}
		if (name == Type339_c.field2820_v)
		{
			from4 = LensWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type339_c.field2821_W)
		{
			from4 = LensEdgeWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type339_c.field2822_w)
		{
			from4 = PortWorld;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type339_c.field2823_X)
		{
			from2 = BridgeRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2824_x)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type339_c.field2825_Y)
		{
			from2 = PickRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2826_y)
		{
			from = Coldest;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2827_Z)
		{
			from = Aim;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type339_c.field2828_z)
		{
			from5 = ViewSize;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type339_c.field2829_aA)
		{
			from2 = BandMid;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2830_aa)
		{
			from2 = EdgePx;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type339_c.field2831_aB)
		{
			value = VariantUtils.CreateFrom(in field2624_A);
			return true;
		}
		if (name == Type339_c.field2832_ab)
		{
			value = VariantUtils.CreateFrom(in field2626_a);
			return true;
		}
		if (name == Type339_c.field2833_aC)
		{
			GodotObject[] array = field2628_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type339_c.field2834_ac)
		{
			GodotObject[] array = field2629_a;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type339_c.field2835_aD)
		{
			value = VariantUtils.CreateFrom(in field2632_B);
			return true;
		}
		if (name == Type339_c.field2836_ad)
		{
			value = VariantUtils.CreateFrom(in field2633_b);
			return true;
		}
		if (name == Type339_c.field2837_aE)
		{
			value = VariantUtils.CreateFrom(in field2634_C);
			return true;
		}
		if (name == Type339_c.field2838_ae)
		{
			value = VariantUtils.CreateFrom(in field2635_A);
			return true;
		}
		if (name == Type339_c.field2839_aF)
		{
			value = VariantUtils.CreateFrom(in field2636_i);
			return true;
		}
		if (name == Type339_c.field2840_af)
		{
			value = VariantUtils.CreateFrom(in field2637_J);
			return true;
		}
		if (name == Type339_c.field2841_aG)
		{
			value = VariantUtils.CreateFrom(in field2638_j);
			return true;
		}
		if (name == Type339_c.field2842_ag)
		{
			value = VariantUtils.CreateFrom(in field2639_K);
			return true;
		}
		if (name == Type339_c.field2843_aH)
		{
			value = VariantUtils.CreateFrom(in field2640_k);
			return true;
		}
		if (name == Type339_c.field2844_ah)
		{
			value = VariantUtils.CreateFrom(in field2641_L);
			return true;
		}
		if (name == Type339_c.field2845_aI)
		{
			value = VariantUtils.CreateFrom(in field2642_l);
			return true;
		}
		if (name == Type339_c.field2846_ai)
		{
			value = VariantUtils.CreateFrom(in field2643_M);
			return true;
		}
		if (name == Type339_c.field2847_aJ)
		{
			value = VariantUtils.CreateFrom(in field2644_m);
			return true;
		}
		if (name == Type339_c.field2848_aj)
		{
			value = VariantUtils.CreateFrom(in field2645_D);
			return true;
		}
		if (name == Type339_c.field2849_aK)
		{
			value = VariantUtils.CreateFrom(in field2646_d);
			return true;
		}
		if (name == Type339_c.field2850_ak)
		{
			value = VariantUtils.CreateFrom(in field2647_E);
			return true;
		}
		if (name == Type339_c.field2851_aL)
		{
			value = VariantUtils.CreateFrom(in field2648_e);
			return true;
		}
		if (name == Type339_c.field2852_al)
		{
			value = VariantUtils.CreateFrom(in field2649_F);
			return true;
		}
		if (name == Type339_c.field2853_aM)
		{
			value = VariantUtils.CreateFrom(in field2650_f);
			return true;
		}
		if (name == Type339_c.field2854_am)
		{
			value = VariantUtils.CreateFrom(in field2651_G);
			return true;
		}
		if (name == Type339_c.field2855_aN)
		{
			value = VariantUtils.CreateFrom(in field2652_g);
			return true;
		}
		if (name == Type339_c.field2856_an)
		{
			value = VariantUtils.CreateFrom(in field2653_A);
			return true;
		}
		if (name == Type339_c.field2857_aO)
		{
			value = VariantUtils.CreateFrom(in field2654_a);
			return true;
		}
		if (name == Type339_c.field2858_ao)
		{
			value = VariantUtils.CreateFrom(in field2655_B);
			return true;
		}
		if (name == Type339_c.field2859_aP)
		{
			value = VariantUtils.CreateFrom(in field2656_b);
			return true;
		}
		if (name == Type339_c.field2860_ap)
		{
			value = VariantUtils.CreateFrom(in field2657_C);
			return true;
		}
		if (name == Type339_c.field2861_aQ)
		{
			value = VariantUtils.CreateFrom(in field2658_c);
			return true;
		}
		if (name == Type339_c.field2862_aq)
		{
			value = VariantUtils.CreateFrom(in field2659_N);
			return true;
		}
		if (name == Type339_c.field2863_aR)
		{
			value = VariantUtils.CreateFrom(in field2660_n);
			return true;
		}
		if (name == Type339_c.field2864_ar)
		{
			value = VariantUtils.CreateFrom(in field2661_O);
			return true;
		}
		if (name == Type339_c.field2865_aS)
		{
			value = VariantUtils.CreateFrom(in field2662_o);
			return true;
		}
		if (name == Type339_c.field2866_as)
		{
			value = VariantUtils.CreateFrom(in field2663_P);
			return true;
		}
		if (name == Type339_c.field2867_aT)
		{
			value = VariantUtils.CreateFrom(in field2664_p);
			return true;
		}
		if (name == Type339_c.field2868_at)
		{
			value = VariantUtils.CreateFrom(in field2665_Q);
			return true;
		}
		if (name == Type339_c.field2869_aU)
		{
			value = VariantUtils.CreateFrom(in field2666_q);
			return true;
		}
		if (name == Type339_c.field2870_au)
		{
			value = VariantUtils.CreateFrom(in field2667_R);
			return true;
		}
		if (name == Type339_c.field2871_aV)
		{
			value = VariantUtils.CreateFrom(in field2668_r);
			return true;
		}
		if (name == Type339_c.field2872_av)
		{
			value = VariantUtils.CreateFrom(in field2669_S);
			return true;
		}
		if (name == Type339_c.field2873_aW)
		{
			value = VariantUtils.CreateFrom(in field2670_s);
			return true;
		}
		if (name == Type339_c.field2874_aw)
		{
			value = VariantUtils.CreateFrom(in field2671_T);
			return true;
		}
		if (name == Type339_c.field2875_aX)
		{
			value = VariantUtils.CreateFrom(in field2672_t);
			return true;
		}
		if (name == Type339_c.field2876_ax)
		{
			value = VariantUtils.CreateFrom(in field2673_U);
			return true;
		}
		if (name == Type339_c.field2877_aY)
		{
			value = VariantUtils.CreateFrom(in field2674_d);
			return true;
		}
		if (name == Type339_c.field2878_ay)
		{
			value = VariantUtils.CreateFrom(in field2675_E);
			return true;
		}
		if (name == Type339_c.field2879_aZ)
		{
			value = VariantUtils.CreateFrom(in field2676_c);
			return true;
		}
		if (name == Type339_c.field2880_az)
		{
			value = VariantUtils.CreateFrom(in field2677_H);
			return true;
		}
		if (name == Type339_c.field2881_BA)
		{
			value = VariantUtils.CreateFrom(in field2678_h);
			return true;
		}
		if (name == Type339_c.field2882_Ba)
		{
			value = VariantUtils.CreateFrom(in field2679_A);
			return true;
		}
		if (name == Type339_c.field2883_BB)
		{
			value = VariantUtils.CreateFrom(in field2680_A);
			return true;
		}
		if (name == Type339_c.field2884_Bb)
		{
			value = VariantUtils.CreateFrom(in field2681_A);
			return true;
		}
		if (name == Type339_c.field2885_BC)
		{
			value = VariantUtils.CreateFrom(in field2689_e);
			return true;
		}
		if (name == Type339_c.field2886_Bc)
		{
			value = VariantUtils.CreateFrom(in field2691_a);
			return true;
		}
		if (name == Type339_c.field2887_BD)
		{
			value = VariantUtils.CreateFrom(in field2692_V);
			return true;
		}
		if (name == Type339_c.field2888_Bd)
		{
			value = VariantUtils.CreateFrom(in field2693_v);
			return true;
		}
		if (name == Type339_c.field2889_BE)
		{
			value = VariantUtils.CreateFrom(in field2694_W);
			return true;
		}
		if (name == Type339_c.field2890_Be)
		{
			value = VariantUtils.CreateFrom(in field2695_w);
			return true;
		}
		if (name == Type339_c.field2891_BF)
		{
			value = VariantUtils.CreateFrom(in field2696_X);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type339_c.field2777_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2778_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2779_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2780_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2781_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2782_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2783_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2784_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type339_c.field2785_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2786_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2787_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2788_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2789_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2790_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2791_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2792_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2793_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2794_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2795_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2796_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2797_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2798_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2799_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2800_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2801_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2802_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2803_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2804_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2805_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2806_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2807_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2808_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2809_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2810_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2811_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2812_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2813_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2814_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2815_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2816_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2817_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2818_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2819_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type339_c.field2820_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type339_c.field2821_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type339_c.field2822_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2823_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type339_c.field2831_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type339_c.field2832_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type339_c.field2833_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type339_c.field2834_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2835_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2836_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2837_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type339_c.field2838_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2839_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2840_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2841_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2842_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2843_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2844_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2845_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2846_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2847_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2848_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2849_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2850_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2851_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2852_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2853_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2854_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2855_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2856_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2857_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2858_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2859_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2860_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2861_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2862_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2863_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2864_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2865_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2866_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2867_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2868_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2869_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2870_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2871_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2872_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2873_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2874_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2875_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2876_ax, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2877_aY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2878_ay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2879_aZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2880_az, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type339_c.field2881_BA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2882_Ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2883_BB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type339_c.field2884_Bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type339_c.field2824_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2825_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2826_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2827_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type339_c.field2885_BC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type339_c.field2828_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2829_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2830_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type339_c.field2886_Bc, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2887_BD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2888_Bd, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2889_BE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2890_Be, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type339_c.field2891_BF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type339_c.field2777_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type339_c.field2779_B, Variant.From<float>(BandLo));
		P_0.AddProperty(Type339_c.field2780_b, Variant.From<float>(BandHi));
		P_0.AddProperty(Type339_c.field2781_C, Variant.From<float>(Burn));
		P_0.AddProperty(Type339_c.field2783_D, Variant.From<int>(Overheats));
		P_0.AddProperty(Type339_c.field2784_d, Variant.From<bool>(Heating));
		P_0.AddProperty(Type339_c.field2787_F, Variant.From<float>(ViewMax));
		P_0.AddProperty(Type339_c.field2796_j, Variant.From<bool>(IronDown));
		P_0.AddProperty(Type339_c.field2797_K, Variant.From<bool>(WireOn));
		P_0.AddProperty(Type339_c.field2801_M, Variant.From<float>(Fill));
		P_0.AddProperty(Type339_c.field2802_m, Variant.From<float>(GreenAt));
		P_0.AddProperty(Type339_c.field2803_N, Variant.From<float>(OverAt));
		P_0.AddProperty(Type339_c.field2805_O, Variant.From<bool>(Tried));
		P_0.AddProperty(Type339_c.field2812_r, Variant.From<int>(BridgesMade));
		P_0.AddProperty(Type339_c.field2813_S, Variant.From<int>(Fails));
		P_0.AddProperty(Type339_c.field2814_s, Variant.From<bool>(Marks));
		P_0.AddProperty(Type339_c.field2815_T, Variant.From<bool>(Counts));
		P_0.AddProperty(Type339_c.field2816_t, Variant.From<bool>(Subtle));
		P_0.AddProperty(Type339_c.field2831_aB, Variant.From(in field2624_A));
		P_0.AddProperty(Type339_c.field2835_aD, Variant.From(in field2632_B));
		P_0.AddProperty(Type339_c.field2836_ad, Variant.From(in field2633_b));
		P_0.AddProperty(Type339_c.field2837_aE, Variant.From(in field2634_C));
		P_0.AddProperty(Type339_c.field2838_ae, Variant.From(in field2635_A));
		P_0.AddProperty(Type339_c.field2839_aF, Variant.From(in field2636_i));
		P_0.AddProperty(Type339_c.field2840_af, Variant.From(in field2637_J));
		P_0.AddProperty(Type339_c.field2841_aG, Variant.From(in field2638_j));
		P_0.AddProperty(Type339_c.field2842_ag, Variant.From(in field2639_K));
		P_0.AddProperty(Type339_c.field2843_aH, Variant.From(in field2640_k));
		P_0.AddProperty(Type339_c.field2844_ah, Variant.From(in field2641_L));
		P_0.AddProperty(Type339_c.field2845_aI, Variant.From(in field2642_l));
		P_0.AddProperty(Type339_c.field2846_ai, Variant.From(in field2643_M));
		P_0.AddProperty(Type339_c.field2847_aJ, Variant.From(in field2644_m));
		P_0.AddProperty(Type339_c.field2848_aj, Variant.From(in field2645_D));
		P_0.AddProperty(Type339_c.field2849_aK, Variant.From(in field2646_d));
		P_0.AddProperty(Type339_c.field2850_ak, Variant.From(in field2647_E));
		P_0.AddProperty(Type339_c.field2851_aL, Variant.From(in field2648_e));
		P_0.AddProperty(Type339_c.field2852_al, Variant.From(in field2649_F));
		P_0.AddProperty(Type339_c.field2853_aM, Variant.From(in field2650_f));
		P_0.AddProperty(Type339_c.field2854_am, Variant.From(in field2651_G));
		P_0.AddProperty(Type339_c.field2855_aN, Variant.From(in field2652_g));
		P_0.AddProperty(Type339_c.field2856_an, Variant.From(in field2653_A));
		P_0.AddProperty(Type339_c.field2857_aO, Variant.From(in field2654_a));
		P_0.AddProperty(Type339_c.field2858_ao, Variant.From(in field2655_B));
		P_0.AddProperty(Type339_c.field2859_aP, Variant.From(in field2656_b));
		P_0.AddProperty(Type339_c.field2860_ap, Variant.From(in field2657_C));
		P_0.AddProperty(Type339_c.field2861_aQ, Variant.From(in field2658_c));
		P_0.AddProperty(Type339_c.field2862_aq, Variant.From(in field2659_N));
		P_0.AddProperty(Type339_c.field2863_aR, Variant.From(in field2660_n));
		P_0.AddProperty(Type339_c.field2864_ar, Variant.From(in field2661_O));
		P_0.AddProperty(Type339_c.field2865_aS, Variant.From(in field2662_o));
		P_0.AddProperty(Type339_c.field2866_as, Variant.From(in field2663_P));
		P_0.AddProperty(Type339_c.field2867_aT, Variant.From(in field2664_p));
		P_0.AddProperty(Type339_c.field2868_at, Variant.From(in field2665_Q));
		P_0.AddProperty(Type339_c.field2869_aU, Variant.From(in field2666_q));
		P_0.AddProperty(Type339_c.field2870_au, Variant.From(in field2667_R));
		P_0.AddProperty(Type339_c.field2871_aV, Variant.From(in field2668_r));
		P_0.AddProperty(Type339_c.field2872_av, Variant.From(in field2669_S));
		P_0.AddProperty(Type339_c.field2873_aW, Variant.From(in field2670_s));
		P_0.AddProperty(Type339_c.field2874_aw, Variant.From(in field2671_T));
		P_0.AddProperty(Type339_c.field2875_aX, Variant.From(in field2672_t));
		P_0.AddProperty(Type339_c.field2876_ax, Variant.From(in field2673_U));
		P_0.AddProperty(Type339_c.field2877_aY, Variant.From(in field2674_d));
		P_0.AddProperty(Type339_c.field2878_ay, Variant.From(in field2675_E));
		P_0.AddProperty(Type339_c.field2879_aZ, Variant.From(in field2676_c));
		P_0.AddProperty(Type339_c.field2880_az, Variant.From(in field2677_H));
		P_0.AddProperty(Type339_c.field2881_BA, Variant.From(in field2678_h));
		P_0.AddProperty(Type339_c.field2882_Ba, Variant.From(in field2679_A));
		P_0.AddProperty(Type339_c.field2883_BB, Variant.From(in field2680_A));
		P_0.AddProperty(Type339_c.field2884_Bb, Variant.From(in field2681_A));
		P_0.AddProperty(Type339_c.field2885_BC, Variant.From(in field2689_e));
		P_0.AddProperty(Type339_c.field2886_Bc, Variant.From(in field2691_a));
		P_0.AddProperty(Type339_c.field2887_BD, Variant.From(in field2692_V));
		P_0.AddProperty(Type339_c.field2888_Bd, Variant.From(in field2693_v));
		P_0.AddProperty(Type339_c.field2889_BE, Variant.From(in field2694_W));
		P_0.AddProperty(Type339_c.field2890_Be, Variant.From(in field2695_w));
		P_0.AddProperty(Type339_c.field2891_BF, Variant.From(in field2696_X));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type339_c.field2777_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type339_c.field2779_B, out var value2))
		{
			BandLo = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2780_b, out var value3))
		{
			BandHi = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2781_C, out var value4))
		{
			Burn = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2783_D, out var value5))
		{
			Overheats = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2784_d, out var value6))
		{
			Heating = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2787_F, out var value7))
		{
			ViewMax = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2796_j, out var value8))
		{
			IronDown = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2797_K, out var value9))
		{
			WireOn = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2801_M, out var value10))
		{
			Fill = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2802_m, out var value11))
		{
			GreenAt = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2803_N, out var value12))
		{
			OverAt = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2805_O, out var value13))
		{
			Tried = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2812_r, out var value14))
		{
			BridgesMade = value14.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2813_S, out var value15))
		{
			Fails = value15.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2814_s, out var value16))
		{
			Marks = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2815_T, out var value17))
		{
			Counts = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2816_t, out var value18))
		{
			Subtle = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2831_aB, out var value19))
		{
			field2624_A = value19.As<float[]>();
		}
		if (P_0.TryGetProperty(Type339_c.field2835_aD, out var value20))
		{
			field2632_B = value20.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type339_c.field2836_ad, out var value21))
		{
			field2633_b = value21.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type339_c.field2837_aE, out var value22))
		{
			field2634_C = value22.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type339_c.field2838_ae, out var value23))
		{
			field2635_A = value23.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type339_c.field2839_aF, out var value24))
		{
			field2636_i = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2840_af, out var value25))
		{
			field2637_J = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2841_aG, out var value26))
		{
			field2638_j = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2842_ag, out var value27))
		{
			field2639_K = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2843_aH, out var value28))
		{
			field2640_k = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2844_ah, out var value29))
		{
			field2641_L = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2845_aI, out var value30))
		{
			field2642_l = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2846_ai, out var value31))
		{
			field2643_M = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2847_aJ, out var value32))
		{
			field2644_m = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2848_aj, out var value33))
		{
			field2645_D = value33.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2849_aK, out var value34))
		{
			field2646_d = value34.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2850_ak, out var value35))
		{
			field2647_E = value35.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2851_aL, out var value36))
		{
			field2648_e = value36.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2852_al, out var value37))
		{
			field2649_F = value37.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2853_aM, out var value38))
		{
			field2650_f = value38.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2854_am, out var value39))
		{
			field2651_G = value39.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2855_aN, out var value40))
		{
			field2652_g = value40.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2856_an, out var value41))
		{
			field2653_A = value41.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type339_c.field2857_aO, out var value42))
		{
			field2654_a = value42.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type339_c.field2858_ao, out var value43))
		{
			field2655_B = value43.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type339_c.field2859_aP, out var value44))
		{
			field2656_b = value44.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type339_c.field2860_ap, out var value45))
		{
			field2657_C = value45.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type339_c.field2861_aQ, out var value46))
		{
			field2658_c = value46.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type339_c.field2862_aq, out var value47))
		{
			field2659_N = value47.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2863_aR, out var value48))
		{
			field2660_n = value48.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2864_ar, out var value49))
		{
			field2661_O = value49.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2865_aS, out var value50))
		{
			field2662_o = value50.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2866_as, out var value51))
		{
			field2663_P = value51.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2867_aT, out var value52))
		{
			field2664_p = value52.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2868_at, out var value53))
		{
			field2665_Q = value53.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2869_aU, out var value54))
		{
			field2666_q = value54.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2870_au, out var value55))
		{
			field2667_R = value55.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2871_aV, out var value56))
		{
			field2668_r = value56.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2872_av, out var value57))
		{
			field2669_S = value57.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2873_aW, out var value58))
		{
			field2670_s = value58.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2874_aw, out var value59))
		{
			field2671_T = value59.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2875_aX, out var value60))
		{
			field2672_t = value60.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2876_ax, out var value61))
		{
			field2673_U = value61.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2877_aY, out var value62))
		{
			field2674_d = value62.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2878_ay, out var value63))
		{
			field2675_E = value63.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2879_aZ, out var value64))
		{
			field2676_c = value64.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type339_c.field2880_az, out var value65))
		{
			field2677_H = value65.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2881_BA, out var value66))
		{
			field2678_h = value66.As<bool>();
		}
		if (P_0.TryGetProperty(Type339_c.field2882_Ba, out var value67))
		{
			field2679_A = value67.As<Type347_C>();
		}
		if (P_0.TryGetProperty(Type339_c.field2883_BB, out var value68))
		{
			field2680_A = value68.As<Type351_z>();
		}
		if (P_0.TryGetProperty(Type339_c.field2884_Bb, out var value69))
		{
			field2681_A = value69.As<Type356_A>();
		}
		if (P_0.TryGetProperty(Type339_c.field2885_BC, out var value70))
		{
			field2689_e = value70.As<int>();
		}
		if (P_0.TryGetProperty(Type339_c.field2886_Bc, out var value71))
		{
			field2691_a = value71.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type339_c.field2887_BD, out var value72))
		{
			field2692_V = value72.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2888_Bd, out var value73))
		{
			field2693_v = value73.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2889_BE, out var value74))
		{
			field2694_W = value74.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2890_Be, out var value75))
		{
			field2695_w = value75.As<float>();
		}
		if (P_0.TryGetProperty(Type339_c.field2891_BF, out var value76))
		{
			field2696_X = value76.As<float>();
		}
	}

	[CompilerGenerated]
	internal static int Method2552_K()
	{
		return (Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1]).HdmiZones;
	}

	[CompilerGenerated]
	private float Method2553_G(int P_0)
	{
		return field2624_A[P_0];
	}

	[CompilerGenerated]
	private bool Method2554_g(int P_0)
	{
		return field2624_A[P_0] > BandHi + (Burn - BandHi) * 0.45f;
	}
}
