using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_M;
using Recovered_R;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_l;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/LapakPosPanel.cs")]
public class LapakPosPanel : Type2110_U
{
	public class Type1874_A : Type2111_A
	{
		public static readonly StringName field15983_A = "ColStock";

		public static readonly StringName field15984_a = "ColOrder";

		public static readonly StringName field15985_B = "RowOf";

		public static readonly StringName field15986_b = "Order1Of";

		public static readonly StringName field15987_C = "Order5Of";

		public static readonly StringName field15988_c = "FillOf";

		public static readonly StringName field15989_D = "PlusOf";

		public static readonly StringName field15990_d = "MinusOf";

		public static readonly StringName field15991_E = "_Ready";

		public static readonly StringName field15992_e = "_ExitTree";

		public static readonly StringName field15993_F = "_UnhandledKeyInput";

		public static readonly StringName field15994_f = "ApplySafeArea";

		public static readonly StringName field15995_G = "BuildBar";

		public static readonly StringName field15996_g = "OpenCashBook";

		public static readonly StringName field15997_H = "BuildTiles";

		public static readonly StringName field15998_h = "TileBox";

		public static readonly StringName field15999_I = "BuildTools";

		public static readonly StringName field16000_i = "SetFilter";

		public static readonly StringName field16001_J = "SetSource";

		public static readonly StringName field16002_j = "SetRetur";

		public static readonly StringName field16003_K = "LeaveRetur";

		public static readonly StringName field16004_k = "OrderAll";

		public static readonly StringName field16005_L = "BuildTable";

		public static readonly StringName field16006_l = "RowsIn";

		public static readonly StringName field16007_M = "Head";

		public static readonly StringName field16008_m = "SyncHead";

		public static readonly StringName field16009_N = "OnStep";

		public static readonly StringName field16010_n = "OnBuy";

		public static readonly StringName field16011_O = "OnRetur";

		public static readonly StringName field16012_o = "SyncSpent";

		public static readonly StringName field16013_P = "OnFill";

		public static readonly StringName field16014_p = "Tally";

		public static readonly StringName field16015_Q = "_Process";

		public static readonly StringName field16016_q = "GuideOrdered";

		public static readonly StringName field16017_R = "SyncGuide";

		public static readonly StringName field16018_r = "GuideSide";

		public static readonly StringName field16019_S = "OnInventory";

		public static readonly StringName field16020_s = "OnMoney";

		public static readonly StringName field16021_T = "RefreshAll";

		public static readonly StringName field16022_t = "Tint";

		public static readonly StringName field16023_U = "FloatUp";

		public static readonly StringName field16024_u = "MenuItem";

		public static readonly StringName field16025_V = "MenuNote";

		public static readonly StringName field16026_v = "PageRoot";

		public static readonly StringName field16027_W = "TitleOf";

		public static readonly StringName field16028_w = "OnMenu";

		public static readonly StringName field16029_X = "BuildMenuButton";

		public static readonly StringName field16030_x = "BuildPages";

		public static readonly StringName field16031_Y = "UnhookPages";

		public static readonly StringName field16032_y = "PagesStale";

		public static readonly StringName field16033_Z = "OnPagesStaff";

		public static readonly StringName field16034_z = "OnPagesDay";

		public static readonly StringName field16035_aA = "Go";

		public static readonly StringName field16036_aa = "ShowPage";

		public static readonly StringName field16037_aB = "GoBack";

		public static readonly StringName field16038_ab = "SyncMenuButton";

		public static readonly StringName field16039_aC = "FillPage";

		public static readonly StringName field16040_ac = "ScrollPage";

		public static readonly StringName field16041_aD = "Banner";

		public static readonly StringName field16042_ad = "Pill";

		public static readonly StringName field16043_aE = "NameBlock";

		public static readonly StringName field16044_ae = "BuildMenuPage";

		public static readonly StringName field16045_aF = "MenuCard";

		public static readonly StringName field16046_af = "BuildWeekSwitch";

		public static readonly StringName field16047_aG = "ShowWeek";

		public static readonly StringName field16048_ag = "Amount";

		public static readonly StringName field16049_aH = "BuildTour";

		public static readonly StringName field16050_ah = "AddTourPointer";

		public static readonly StringName field16051_aI = "CounterGuideDone";

		public static readonly StringName field16052_ai = "SyncTour";

		public static readonly StringName field16053_aJ = "PackButton";

		public static readonly StringName field16054_aj = "PackText";

		public static readonly StringName field16055_aK = "PackSuggested";

		public static readonly StringName field16056_ak = "PackNote";

		public static readonly StringName field16057_aL = "CounterClosed";

		public static readonly StringName field16058_al = "BuildCounterPage";

		public static readonly StringName field16059_aM = "StartCounter";

		public static readonly StringName field16060_am = "CounterPress";

		public static readonly StringName field16061_aN = "CounterKey";

		public static readonly StringName field16062_an = "BuildSaldoRow";

		public static readonly StringName field16063_aO = "OnTopUp";

		public static readonly StringName field16064_ao = "OnTrx";

		public static readonly StringName field16065_aP = "BuildSalesHead";

		public static readonly StringName field16066_ap = "ShowSales";
	}

	public class Type1875_a : Type2112_a
	{
		public static readonly StringName field16067_A = "Shown";

		public static readonly StringName field16068_a = "Smart";

		public static readonly StringName field16069_B = "ReturButton";

		public static readonly StringName field16070_b = "ReturMode";

		public static readonly StringName field16071_C = "FilterAll";

		public static readonly StringName field16072_c = "FilterLow";

		public static readonly StringName field16073_D = "OrderAllButton";

		public static readonly StringName field16074_d = "SourceOri";

		public static readonly StringName field16075_E = "SourceKw";

		public static readonly StringName field16076_e = "CloseButton";

		public static readonly StringName field16077_F = "SiteLabel";

		public static readonly StringName field16078_f = "ListScroll";

		public static readonly StringName field16079_G = "EmptyLabel";

		public static readonly StringName field16080_g = "LaterNote";

		public static readonly StringName field16081_H = "Wordmark";

		public static readonly StringName field16082_h = "LowOnly";

		public static readonly StringName field16083_I = "KwSource";

		public static readonly StringName field16084_i = "NoteText";

		public static readonly StringName field16085_J = "SpentText";

		public static readonly StringName field16086_j = "GuideStep";

		public static readonly StringName field16087_K = "Strip";

		public static readonly StringName field16088_k = "GuidePointer";

		public static readonly StringName field16089_L = "GuideTarget";

		public static readonly StringName field16090_l = "CashChip";

		public static readonly StringName field16091_M = "StripStale";

		public static readonly StringName field16092_m = "SourceHides";

		public static readonly StringName field16093_N = "Page";

		public static readonly StringName field16094_n = "MenuButton";

		public static readonly StringName field16095_O = "PageTitle";

		public static readonly StringName field16096_o = "PageScroll";

		public static readonly StringName field16097_P = "AttendanceNote";

		public static readonly StringName field16098_p = "LeaveTomorrowText";

		public static readonly StringName field16099_Q = "LeavePendingText";

		public static readonly StringName field16100_q = "LeaveEmptyText";

		public static readonly StringName field16101_R = "WeekThis";

		public static readonly StringName field16102_r = "WeekLast";

		public static readonly StringName field16103_S = "PayrollWeek";

		public static readonly StringName field16104_s = "PayrollRangeText";

		public static readonly StringName field16105_T = "PayrollTotalText";

		public static readonly StringName field16106_t = "PayrollEmptyText";

		public static readonly StringName field16107_U = "TourStep";

		public static readonly StringName field16108_u = "TrxStep";

		public static readonly StringName field16109_V = "TourStrip";

		public static readonly StringName field16110_v = "TourPointer";

		public static readonly StringName field16111_W = "TourTarget";

		public static readonly StringName field16112_w = "TourOnMenu";

		public static readonly StringName field16113_X = "CounterMode";

		public static readonly StringName field16114_x = "CounterPage";

		public static readonly StringName field16115_Y = "AcceptButton";

		public static readonly StringName field16116_y = "DeclineButton";

		public static readonly StringName field16117_Z = "PacksShown";

		public static readonly StringName field16118_z = "CheckoutTotalText";

		public static readonly StringName field16119_aA = "CheckoutMethodText";

		public static readonly StringName field16120_aa = "CheckoutLine";

		public static readonly StringName field16121_aB = "CheckoutBillText";

		public static readonly StringName field16122_ab = "CheckoutSaldoText";

		public static readonly StringName field16123_aC = "CheckoutHintText";

		public static readonly StringName field16124_ac = "SaldoRow";

		public static readonly StringName field16125_aD = "TopUpButton";

		public static readonly StringName field16126_ad = "SaldoText";

		public static readonly StringName field16127_aE = "TopUpNote";

		public static readonly StringName field16128_ae = "SalesToday";

		public static readonly StringName field16129_aF = "SalesYesterday";

		public static readonly StringName field16130_af = "SalesDay";

		public static readonly StringName field16131_aG = "SalesEmptyText";

		public static readonly StringName field16132_ag = "IntroDelay";

		public static readonly StringName field16133_aH = "_app";

		public static readonly StringName field16134_ah = "_fx";

		public static readonly StringName field16135_aI = "_headPad";

		public static readonly StringName field16136_ai = "_barPad";

		public static readonly StringName field16137_aJ = "_pagePad";

		public static readonly StringName field16138_aj = "_clock";

		public static readonly StringName field16139_aK = "_money";

		public static readonly StringName field16140_ak = "_tileParts";

		public static readonly StringName field16141_aL = "_tileLow";

		public static readonly StringName field16142_al = "_tileOut";

		public static readonly StringName field16143_aM = "_tileValue";

		public static readonly StringName field16144_am = "_note";

		public static readonly StringName field16145_aN = "_spent";

		public static readonly StringName field16146_an = "_lowTile";

		public static readonly StringName field16147_aO = "_outTile";

		public static readonly StringName field16148_ao = "_list";

		public static readonly StringName field16149_aP = "_kw";

		public static readonly StringName field16150_ap = "_spentSum";

		public static readonly StringName field16151_aQ = "_spentItems";

		public static readonly StringName field16152_aq = "_retur";

		public static readonly StringName field16153_aR = "_returSum";

		public static readonly StringName field16154_ar = "_returItems";

		public static readonly StringName field16155_aS = "_orderHead";

		public static readonly StringName field16156_as = "_guided";

		public static readonly StringName field16157_aT = "_buyGuided";

		public static readonly StringName field16158_at = "_guideSaidSetMin";

		public static readonly StringName field16159_aU = "_guideSaidOrder";

		public static readonly StringName field16160_au = "_guideOnChip";

		public static readonly StringName field16161_aV = "_guideDirty";

		public static readonly StringName field16162_av = "_ordering";

		public static readonly StringName field16163_aW = "_stripBuy";

		public static readonly StringName field16164_aw = "_guideBox";

		public static readonly StringName field16165_aX = "_strip";

		public static readonly StringName field16166_ax = "_pointer";

		public static readonly StringName field16167_aY = "_guideScroll";

		public static readonly StringName field16168_ay = "_builtAt";

		public static readonly StringName field16169_aZ = "_barRow";

		public static readonly StringName field16170_az = "_title";

		public static readonly StringName field16171_BA = "_laterRow";

		public static readonly StringName field16172_Ba = "_rangeLabel";

		public static readonly StringName field16173_BB = "_pagesHooked";

		public static readonly StringName field16174_Bb = "_pagesDirty";

		public static readonly StringName field16175_BC = "_hasAbsen";

		public static readonly StringName field16176_Bc = "_hasTrx";

		public static readonly StringName field16177_BD = "_toured";

		public static readonly StringName field16178_Bd = "_trxToured";

		public static readonly StringName field16179_BE = "_dataGuided";

		public static readonly StringName field16180_Be = "_tourBox";

		public static readonly StringName field16181_BF = "_tourStrip";

		public static readonly StringName field16182_Bf = "_tourPointer";

		public static readonly StringName field16183_BG = "_dataAnswer";

		public static readonly StringName field16184_Bg = "_counterDone";

		public static readonly StringName field16185_BH = "_counterBroken";

		public static readonly StringName field16186_Bh = "_packs";

		public static readonly StringName field16187_BI = "_packNotes";

		public static readonly StringName field16188_Bi = "_packTags";

		public static readonly StringName field16189_BJ = "_packInks";

		public static readonly StringName field16190_Bj = "_counterSaldo";

		public static readonly StringName field16191_BK = "_counterHint";

		public static readonly StringName field16192_Bk = "_counterTotal";

		public static readonly StringName field16193_BL = "_counterLine";

		public static readonly StringName field16194_Bl = "_counterBill";

		public static readonly StringName field16195_BM = "_counterMethod";

		public static readonly StringName field16196_Bm = "_packRow";

		public static readonly StringName field16197_BN = "_saldoValue";

		public static readonly StringName field16198_Bn = "_saldoReason";

		public static readonly StringName field16199_BO = "_salesCaps";

		public static readonly StringName field16200_Bo = "_salesValues";

		public static readonly StringName field16201_BP = "_salesRange";

		public static readonly StringName field16202_Bp = "_salesYesterday";
	}

	public class Type1876_B : Type2113_B
	{
	}


	[CompilerGenerated]
	private sealed class Type1883_e
	{
		public Label field16235_A;

		public Control field16236_A;

		public LapakPosPanel field16237_A;

		public Vector2 field16238_A;

		internal void Method16747_A(float P_0)
		{
			if (GodotObject.IsInstanceValid(field16235_A) && GodotObject.IsInstanceValid(field16236_A) && GodotObject.IsInstanceValid(field16237_A.field15847_a))
			{
				Rect2 globalRect = field16236_A.GetGlobalRect();
				field16235_A.Position = new Vector2(globalRect.End.X - field16238_A.X, globalRect.Position.Y - field16238_A.Y * 0.55f - P_0) - field16237_A.field15847_a.GlobalPosition;
			}
		}
	}

	internal const float field15835_A = 22f;

	internal const float field15836_a = 48f;

	internal const float field15837_B = 64f;

	internal const float field15838_b = 8f;

	public float field15839_C;

	[CompilerGenerated]
	private bool field15840_A;

	[CompilerGenerated]
	private bool field15841_a;

	private readonly List<Type1889_M> field15842_A = new List<Type1889_M>();

	private readonly Dictionary<string, Type1889_M> field15843_A = new Dictionary<string, Type1889_M>();

	private readonly HashSet<string> field15844_A = new HashSet<string>();

	private readonly Dictionary<string, int> field15845_A = new Dictionary<string, int>();

	private Control field15846_A;

	private Control field15847_a;

	private Control field15848_B;

	private MarginContainer field15849_A;

	private MarginContainer field15850_a;

	private Label field15851_A;

	private Label field15852_a;

	private Label field15853_B;

	private Label field15854_b;

	private Label field15855_C;

	private Label field15856_c;

	private Label field15857_D;

	private Label field15858_d;

	private PanelContainer field15859_A;

	private PanelContainer field15860_a;

	private VBoxContainer field15861_A;

	private bool field15862_B;

	private long field15863_A;

	private int field15864_A;

	private bool field15865_b;

	private long field15866_a;

	private int field15867_a;

	private readonly List<Type1889_M> field15868_a = new List<Type1889_M>();

	private readonly Dictionary<string, Type1889_M> field15869_a = new Dictionary<string, Type1889_M>();

	private Label field15870_E;

	private readonly HashSet<string> field15871_a = new HashSet<string>();

	[CompilerGenerated]
	private Type1893_G field15872_A;

	[CompilerGenerated]
	private Type1893_G field15873_a;

	[CompilerGenerated]
	private Type1893_G field15874_B;

	[CompilerGenerated]
	private Type1893_G field15875_b;

	[CompilerGenerated]
	private Type1893_G field15876_C;

	[CompilerGenerated]
	private Type1893_G field15877_c;

	[CompilerGenerated]
	private Type1893_G field15878_D;

	[CompilerGenerated]
	private Label field15879_e;

	[CompilerGenerated]
	private ScrollContainer field15880_A;

	[CompilerGenerated]
	private Label field15881_F;

	[CompilerGenerated]
	private Label field15882_f;

	[CompilerGenerated]
	private Control field15883_b;

	[CompilerGenerated]
	private bool field15884_C;

	private bool field15885_c;

	private bool field15886_D;

	private bool field15887_d;

	private bool field15888_E;

	private bool field15889_e;

	private bool field15890_F;

	private bool field15891_f;

	private bool field15892_G;

	private bool? field15893_A;

	private VBoxContainer field15894_a;

	private Type1689_d field15895_A;

	private Type295_x field15896_A;

	private Type1091_D field15897_A;

	private int field15898_B;

	private ulong field15899_A;

	[CompilerGenerated]
	private Type1963_P.Step field15900_A;

	private Func<Rect2?> field15901_A;

	private Control field15902_C;

	private Label field15903_G;

	[CompilerGenerated]
	private Control field15904_c;

	private Control field15905_D;

	private readonly Queue<Type1889_M> field15906_A = new Queue<Type1889_M>();

	private const int field15907_b = 8;

	private const int field15908_C = 4;

	[CompilerGenerated]
	private PosPage field15909_A;

	[CompilerGenerated]
	private Type1893_G field15910_d;

	[CompilerGenerated]
	private string field15911_A = "";

	[CompilerGenerated]
	private string field15912_a = "";

	[CompilerGenerated]
	private string field15913_B = "";

	[CompilerGenerated]
	private string field15914_b = "";

	[CompilerGenerated]
	private Type1893_G field15915_E;

	[CompilerGenerated]
	private Type1893_G field15916_e;

	[CompilerGenerated]
	private int field15917_c = -1;

	[CompilerGenerated]
	private string field15918_C = "";

	[CompilerGenerated]
	private string field15919_c = "";

	[CompilerGenerated]
	private string field15920_D = "";

	private readonly Dictionary<PosPage, Control> field15921_A = new Dictionary<PosPage, Control>();

	private readonly Dictionary<PosPage, Type1893_G> field15922_A = new Dictionary<PosPage, Type1893_G>();

	private readonly Dictionary<PosPage, Label> field15923_A = new Dictionary<PosPage, Label>();

	private readonly Dictionary<PosPage, ScrollContainer> field15924_A = new Dictionary<PosPage, ScrollContainer>();

	private readonly Dictionary<PosPage, VBoxContainer> field15925_A = new Dictionary<PosPage, VBoxContainer>();

	private readonly List<Type1900_m> field15926_A = new List<Type1900_m>();

	private readonly List<Type1900_m> field15927_a = new List<Type1900_m>();

	private readonly List<Type1900_m> field15928_B = new List<Type1900_m>();

	private Label field15929_g;

	private bool field15930_g;

	private bool field15931_H;

	private static readonly Color field15932_A = new Color("#E0E7FF");

	private static readonly Color field15933_a = new Color("#92400E");

	private static readonly string[] field15934_A = new string[7] { "Sen", "Sel", "Rab", "Kam", "Jum", "Sab", "Min" };

	private static readonly PosPage[] field15935_A = new PosPage[5]
	{
		PosPage.Stock,
		PosPage.Sales,
		PosPage.Attendance,
		PosPage.Leave,
		PosPage.Payroll
	};

	private bool field15936_h;

	private bool field15937_I;

	private bool field15938_i;

	private bool field15939_J;

	private bool field15940_j;

	private VBoxContainer field15941_B;

	private Type1689_d field15942_a;

	private Type295_x field15943_a;

	private Type1688_B field15944_A;

	private int field15945_D = -1;

	[CompilerGenerated]
	private Type1678_c.Step field15946_A;

	[CompilerGenerated]
	private Type2161_B.Step field15947_A;

	private const float field15948_c = 104f;

	private Type1279_k field15949_A;

	private bool field15950_K;

	private bool field15951_k;

	private Type1340_h field15952_A;

	private readonly Type1893_G[] field15953_A = new Type1893_G[3];

	private readonly Label[] field15954_A = new Label[3];

	private readonly Control[] field15955_A = new Control[3];

	private readonly Control[] field15956_a = new Control[3];

	private Label field15957_H;

	private Label field15958_h;

	private Label field15959_I;

	private Label field15960_i;

	private Control field15961_d;

	private Control field15962_E;

	private Control field15963_e;

	[CompilerGenerated]
	private Type1283_M field15964_A;

	[CompilerGenerated]
	private Type1334_e field15965_A;

	[CompilerGenerated]
	private Type1284_m field15966_A;

	[CompilerGenerated]
	private Type1335_F field15967_A;

	[CompilerGenerated]
	private Type1893_G field15968_F;

	[CompilerGenerated]
	private Type1893_G field15969_f;

	private Label field15970_J;

	private Label field15971_j;

	[CompilerGenerated]
	private Control field15972_F;

	[CompilerGenerated]
	private Type1893_G field15973_G;

	private readonly List<Type1900_m> field15974_b = new List<Type1900_m>();

	private readonly Label[] field15975_a = new Label[4];

	private readonly Label[] field15976_B = new Label[4];

	private Label field15977_K;

	private bool field15978_L;

	[CompilerGenerated]
	private Type1893_G field15979_g;

	[CompilerGenerated]
	private Type1893_G field15980_H;

	[CompilerGenerated]
	private int field15981_d;

	[CompilerGenerated]
	private string field15982_d = "";

	private static bool Phone => Type976_p.IsMobile;

	private static float BarH
	{
		get
		{
			if (!Phone)
			{
				return 78f;
			}
			return 86f;
		}
	}

	internal static float RowH
	{
		get
		{
			if (!Phone)
			{
				return 74f;
			}
			return 92f;
		}
	}

	internal static float StepSize
	{
		get
		{
			if (!Phone)
			{
				return 46f;
			}
			return 68f;
		}
	}

	internal static float ColMin
	{
		get
		{
			if (!Phone)
			{
				return 170f;
			}
			return StepSize * 2f + 64f + 16f;
		}
	}

	internal static float ColPrice
	{
		get
		{
			if (!Phone)
			{
				return 160f;
			}
			return 150f;
		}
	}

	internal static float BtnW
	{
		get
		{
			if (!Phone)
			{
				return 110f;
			}
			return 124f;
		}
	}

	internal static float FillW
	{
		get
		{
			if (!Phone)
			{
				return 200f;
			}
			return 196f;
		}
	}

	internal static int ColGap
	{
		get
		{
			if (!Phone)
			{
				return 26;
			}
			return 18;
		}
	}

	public bool Shown
	{
		[CompilerGenerated]
		get
		{
			return field15840_A;
		}
		[CompilerGenerated]
		private set
		{
			field15840_A = value;
		}
	}

	public bool Smart
	{
		[CompilerGenerated]
		get
		{
			return field15841_a;
		}
		[CompilerGenerated]
		private set
		{
			field15841_a = value;
		}
	}

	public IReadOnlyList<Type1889_M> Rows => field15842_A;

	public Type1893_G ReturButton
	{
		[CompilerGenerated]
		get
		{
			return field15872_A;
		}
		[CompilerGenerated]
		private set
		{
			field15872_A = value;
		}
	}

	public bool ReturMode => field15865_b;

	public (long Sum, int Items) Returned => (Sum: field15866_a, Items: field15867_a);

	public Type1893_G FilterAll
	{
		[CompilerGenerated]
		get
		{
			return field15873_a;
		}
		[CompilerGenerated]
		private set
		{
			field15873_a = value;
		}
	}

	public Type1893_G FilterLow
	{
		[CompilerGenerated]
		get
		{
			return field15874_B;
		}
		[CompilerGenerated]
		private set
		{
			field15874_B = value;
		}
	}

	public Type1893_G OrderAllButton
	{
		[CompilerGenerated]
		get
		{
			return field15875_b;
		}
		[CompilerGenerated]
		private set
		{
			field15875_b = value;
		}
	}

	public Type1893_G SourceOri
	{
		[CompilerGenerated]
		get
		{
			return field15876_C;
		}
		[CompilerGenerated]
		private set
		{
			field15876_C = value;
		}
	}

	public Type1893_G SourceKw
	{
		[CompilerGenerated]
		get
		{
			return field15877_c;
		}
		[CompilerGenerated]
		private set
		{
			field15877_c = value;
		}
	}

	public Type1893_G CloseButton
	{
		[CompilerGenerated]
		get
		{
			return field15878_D;
		}
		[CompilerGenerated]
		private set
		{
			field15878_D = value;
		}
	}

	public Label SiteLabel
	{
		[CompilerGenerated]
		get
		{
			return field15879_e;
		}
		[CompilerGenerated]
		private set
		{
			field15879_e = value;
		}
	}

	public ScrollContainer ListScroll
	{
		[CompilerGenerated]
		get
		{
			return field15880_A;
		}
		[CompilerGenerated]
		private set
		{
			field15880_A = value;
		}
	}

	public Label EmptyLabel
	{
		[CompilerGenerated]
		get
		{
			return field15881_F;
		}
		[CompilerGenerated]
		private set
		{
			field15881_F = value;
		}
	}

	public Label LaterNote
	{
		[CompilerGenerated]
		get
		{
			return field15882_f;
		}
		[CompilerGenerated]
		private set
		{
			field15882_f = value;
		}
	}

	public Control Wordmark
	{
		[CompilerGenerated]
		get
		{
			return field15883_b;
		}
		[CompilerGenerated]
		private set
		{
			field15883_b = value;
		}
	}

	public bool LowOnly
	{
		[CompilerGenerated]
		get
		{
			return field15884_C;
		}
		[CompilerGenerated]
		private set
		{
			field15884_C = value;
		}
	}

	public bool KwSource => field15862_B;

	public string NoteText => field15857_D?.Text ?? "";

	public string SpentText
	{
		get
		{
			Label label = field15858_d;
			if (label == null || !label.Visible)
			{
				return "";
			}
			return field15858_d.Text;
		}
	}

	public (long Sum, int Items) Spent => (Sum: field15863_A, Items: field15864_A);

	public (string Parts, string Low, string Out, string Value) Tiles => (Parts: field15853_B?.Text, Low: field15854_b?.Text, Out: field15855_C?.Text, Value: field15856_c?.Text);

	public Type1963_P.Step GuideStep
	{
		[CompilerGenerated]
		get
		{
			return field15900_A;
		}
		[CompilerGenerated]
		private set
		{
			field15900_A = value;
		}
	}

	public Type1091_D GuidePart => field15897_A;

	public Type1689_d Strip
	{
		get
		{
			if (field15895_A == null || !GodotObject.IsInstanceValid(field15895_A))
			{
				return null;
			}
			return field15895_A;
		}
	}

	public Type295_x GuidePointer
	{
		get
		{
			if (field15896_A == null || !GodotObject.IsInstanceValid(field15896_A))
			{
				return null;
			}
			return field15896_A;
		}
	}

	public Control GuideTarget
	{
		get
		{
			bool flag;
			return Method16540_A(out flag);
		}
	}

	public Control CashChip
	{
		[CompilerGenerated]
		get
		{
			return field15904_c;
		}
		[CompilerGenerated]
		private set
		{
			field15904_c = value;
		}
	}

	private bool StripStale
	{
		get
		{
			if (!field15892_G)
			{
				if (Type1963_P.Outro == null)
				{
					return !Type1963_P.Pending;
				}
				return false;
			}
			if (Type1966_p.Outro == null)
			{
				if (Type841_x.State != null && !Type841_x.State.Method6804_B("pos_buy_done"))
				{
					return !Type1963_P.Enabled;
				}
				return true;
			}
			return false;
		}
	}

	private bool SourceHides
	{
		get
		{
			if (field15862_B && SourceOri != null)
			{
				return Type841_x.Sim?.KwAvailable ?? false;
			}
			return false;
		}
	}

	public PosPage Page
	{
		[CompilerGenerated]
		get
		{
			return field15909_A;
		}
		[CompilerGenerated]
		private set
		{
			field15909_A = value;
		}
	}

	public Type1893_G MenuButton
	{
		[CompilerGenerated]
		get
		{
			return field15910_d;
		}
		[CompilerGenerated]
		private set
		{
			field15910_d = value;
		}
	}

	public string PageTitle => field15903_G?.Text ?? "";

	public ScrollContainer PageScroll
	{
		get
		{
			if (Page != PosPage.Stock)
			{
				return field15924_A.GetValueOrDefault(Page);
			}
			return ListScroll;
		}
	}

	public string AttendanceNote
	{
		[CompilerGenerated]
		get
		{
			return field15911_A;
		}
		[CompilerGenerated]
		private set
		{
			field15911_A = value;
		}
	}

	public IReadOnlyList<Type1900_m> StaffCards => field15926_A;

	public string LeaveTomorrowText
	{
		[CompilerGenerated]
		get
		{
			return field15912_a;
		}
		[CompilerGenerated]
		private set
		{
			field15912_a = value;
		}
	}

	public string LeavePendingText
	{
		[CompilerGenerated]
		get
		{
			return field15913_B;
		}
		[CompilerGenerated]
		private set
		{
			field15913_B = value;
		}
	}

	public string LeaveEmptyText
	{
		[CompilerGenerated]
		get
		{
			return field15914_b;
		}
		[CompilerGenerated]
		private set
		{
			field15914_b = value;
		}
	}

	public IReadOnlyList<Type1900_m> LeaveRows => field15927_a;

	public Type1893_G WeekThis
	{
		[CompilerGenerated]
		get
		{
			return field15915_E;
		}
		[CompilerGenerated]
		private set
		{
			field15915_E = value;
		}
	}

	public Type1893_G WeekLast
	{
		[CompilerGenerated]
		get
		{
			return field15916_e;
		}
		[CompilerGenerated]
		private set
		{
			field15916_e = value;
		}
	}

	public int PayrollWeek
	{
		[CompilerGenerated]
		get
		{
			return field15917_c;
		}
		[CompilerGenerated]
		private set
		{
			field15917_c = value;
		}
	}

	public string PayrollRangeText
	{
		[CompilerGenerated]
		get
		{
			return field15918_C;
		}
		[CompilerGenerated]
		private set
		{
			field15918_C = value;
		}
	}

	public string PayrollTotalText
	{
		[CompilerGenerated]
		get
		{
			return field15919_c;
		}
		[CompilerGenerated]
		private set
		{
			field15919_c = value;
		}
	}

	public string PayrollEmptyText
	{
		[CompilerGenerated]
		get
		{
			return field15920_D;
		}
		[CompilerGenerated]
		private set
		{
			field15920_D = value;
		}
	}

	public IReadOnlyList<Type1900_m> SlipCards => field15928_B;

	public Type1678_c.Step TourStep
	{
		[CompilerGenerated]
		get
		{
			return field15946_A;
		}
		[CompilerGenerated]
		private set
		{
			field15946_A = value;
		}
	}

	public Type2161_B.Step TrxStep
	{
		[CompilerGenerated]
		get
		{
			return field15947_A;
		}
		[CompilerGenerated]
		private set
		{
			field15947_A = value;
		}
	}

	public Type1689_d TourStrip
	{
		get
		{
			if (field15942_a == null || !GodotObject.IsInstanceValid(field15942_a))
			{
				return null;
			}
			return field15942_a;
		}
	}

	public Type295_x TourPointer
	{
		get
		{
			if (field15943_a == null || !GodotObject.IsInstanceValid(field15943_a))
			{
				return null;
			}
			return field15943_a;
		}
	}

	public Control TourTarget => TourStep switch
	{
		Type1678_c.Step.Menu => MenuButton, 
		Type1678_c.Step.Page => Method16553_A(PosPage.Attendance), 
		_ => TrxStep switch
		{
			Type2161_B.Step.Menu => MenuButton, 
			Type2161_B.Step.Page => Method16553_A(PosPage.Sales), 
			Type2161_B.Step.Data => Method16639_B(field15945_D), 
			_ => null, 
		}, 
	};

	private bool TourOnMenu
	{
		get
		{
			if (TourStep != Type1678_c.Step.Menu)
			{
				if (TourStep == Type1678_c.Step.None)
				{
					return TrxStep == Type2161_B.Step.Menu;
				}
				return false;
			}
			return true;
		}
	}

	public bool CounterMode => field15949_A != null;

	public Type1279_k CounterVisit => field15949_A;

	public PosPage CounterPage
	{
		get
		{
			Type1279_k type1279_k = field15949_A;
			if (type1279_k == null || type1279_k.Purpose != VisitPurpose.DataBuyer)
			{
				return PosPage.Checkout;
			}
			return PosPage.SellData;
		}
	}

	public Type1283_M Checkout
	{
		[CompilerGenerated]
		get
		{
			return field15964_A;
		}
		[CompilerGenerated]
		private set
		{
			field15964_A = value;
		}
	}

	public Type1334_e DataSale
	{
		[CompilerGenerated]
		get
		{
			return field15965_A;
		}
		[CompilerGenerated]
		private set
		{
			field15965_A = value;
		}
	}

	public Type1284_m CheckoutResult
	{
		[CompilerGenerated]
		get
		{
			return field15966_A;
		}
		[CompilerGenerated]
		private set
		{
			field15966_A = value;
		}
	}

	public Type1335_F DataResult
	{
		[CompilerGenerated]
		get
		{
			return field15967_A;
		}
		[CompilerGenerated]
		private set
		{
			field15967_A = value;
		}
	}

	public Type1893_G AcceptButton
	{
		[CompilerGenerated]
		get
		{
			return field15968_F;
		}
		[CompilerGenerated]
		private set
		{
			field15968_F = value;
		}
	}

	public Type1893_G DeclineButton
	{
		[CompilerGenerated]
		get
		{
			return field15969_f;
		}
		[CompilerGenerated]
		private set
		{
			field15969_f = value;
		}
	}

	public bool PacksShown => field15953_A[0] != null;

	public string CheckoutTotalText => field15959_I?.Text ?? "";

	public string CheckoutMethodText => field15962_E?.Method10164_A<Label>().FirstOrDefault()?.Text ?? "";

	public string CheckoutLine => field15960_i?.Text ?? "";

	public string CheckoutBillText
	{
		get
		{
			if (field15961_d != null)
			{
				return string.Join(" | ", from P_0 in field15961_d.Method10164_A<Label>()
					where P_0.IsVisibleInTree() && P_0.Text.Length > 0
					select P_0.Text);
			}
			return "";
		}
	}

	public string CheckoutSaldoText => field15957_H?.Text ?? "";

	public string CheckoutHintText
	{
		get
		{
			Label label = field15958_h;
			if (label == null || !label.Visible)
			{
				return "";
			}
			return field15958_h.Text;
		}
	}

	public Control SaldoRow
	{
		[CompilerGenerated]
		get
		{
			return field15972_F;
		}
		[CompilerGenerated]
		private set
		{
			field15972_F = value;
		}
	}

	public Type1893_G TopUpButton
	{
		[CompilerGenerated]
		get
		{
			return field15973_G;
		}
		[CompilerGenerated]
		private set
		{
			field15973_G = value;
		}
	}

	public string SaldoText => field15970_J?.Text ?? "";

	public string TopUpNote
	{
		get
		{
			Label label = field15971_j;
			if (label == null || !label.Visible)
			{
				return "";
			}
			return field15971_j.Text;
		}
	}

	public Type1893_G SalesToday
	{
		[CompilerGenerated]
		get
		{
			return field15979_g;
		}
		[CompilerGenerated]
		private set
		{
			field15979_g = value;
		}
	}

	public Type1893_G SalesYesterday
	{
		[CompilerGenerated]
		get
		{
			return field15980_H;
		}
		[CompilerGenerated]
		private set
		{
			field15980_H = value;
		}
	}

	public int SalesDay
	{
		[CompilerGenerated]
		get
		{
			return field15981_d;
		}
		[CompilerGenerated]
		private set
		{
			field15981_d = value;
		}
	}

	public IReadOnlyList<Type1900_m> SalesRows => field15974_b;

	public string SalesEmptyText
	{
		[CompilerGenerated]
		get
		{
			return field15982_d;
		}
		[CompilerGenerated]
		private set
		{
			field15982_d = value;
		}
	}

	internal static float Method16447_A(bool P_0)
	{
		if (!P_0)
		{
			if (!Phone)
			{
				return 130f;
			}
			return 110f;
		}
		if (!Phone)
		{
			return 200f;
		}
		return 220f;
	}

	internal static float Method16452_a(bool P_0)
	{
		return BtnW * 2f + 8f + (P_0 ? (FillW + 8f) : 0f);
	}

	public Type1889_M Method16459_A(string P_0)
	{
		if (P_0 != null)
		{
			if (!field15843_A.TryGetValue(P_0, out var value))
			{
				return field15869_a.GetValueOrDefault(P_0);
			}
			return value;
		}
		return null;
	}

	public Type1893_G Method16464_a(string P_0)
	{
		return Method16459_A(P_0)?.Order1;
	}

	public Type1893_G Method16465_B(string P_0)
	{
		return Method16459_A(P_0)?.Order5;
	}

	public Type1893_G Method16466_b(string P_0)
	{
		return Method16459_A(P_0)?.Fill;
	}

	public Type1893_G Method16467_C(string P_0)
	{
		return Method16459_A(P_0)?.Plus;
	}

	public Type1893_G Method16468_c(string P_0)
	{
		return Method16459_A(P_0)?.Minus;
	}

	public LapakPosPanel(Type1279_k P_0)
		: this()
	{
		field15949_A = P_0;
		field13979_A = "ui_tab";
	}

	public LapakPosPanel()
	{
		field13976_A = 0f;
		field13978_b = false;
		A(Type1963_P.Method17329_B);
		A(Type1966_p.Method17351_d);
		A(Type1678_c.Method15486_c);
		A(Type2161_B.Method18392_d);
		A(delegate
		{
			base.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
		});
	}

	public override void _Ready()
	{
		base._Ready();
		GetNodeOrNull("Fit")?.QueueFree();
		field13982_A.Color = Colors.Transparent;
		field13983_A.GetParent()?.RemoveChild(field13983_A);
		AddChild(field13983_A, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14083_A(field13983_A);
		field13983_A.field14051_a = false;
		field13983_A.SelfModulate = Colors.Transparent;
		field13983_A.MouseFilter = MouseFilterEnum.Ignore;
		Smart = Type841_x.Sim?.HasSmartStock ?? false;
		field15936_h = Type841_x.Sim?.HasAbsensi ?? false;
		field15937_I = Type841_x.Sim?.HasTransaksi ?? false;
		field15846_A = new Control
		{
			Name = "App",
			MouseFilter = MouseFilterEnum.Stop
		};
		Type1419_p.Method14083_A(field15846_A);
		AddChild(field15846_A, forceReadableName: false, InternalMode.Disabled);
		ColorRect colorRect = new ColorRect
		{
			Name = "Ground",
			Color = Type1872_l.field15823_D,
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(colorRect);
		field15846_A.AddChild(colorRect, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.Name = "Page";
		Type1419_p.Method14083_A(vBoxContainer);
		field15846_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method16511_b(), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(Phone ? 12 : 16);
		field15894_a = Type1419_p.Method14078_a(0);
		field15894_a.Name = "Guide";
		field15894_a.Visible = false;
		vBoxContainer2.AddChild(field15894_a, forceReadableName: false, InternalMode.Disabled);
		if (!CounterMode)
		{
			Type841_x.Sim?.Method12093_ak();
		}
		field15886_D = !CounterMode && Type1966_p.Pending;
		if (field15886_D)
		{
			Type1966_p.Method17339_B();
		}
		field15885_c = !CounterMode && Type1963_P.Pending;
		if (field15885_c)
		{
			Type1963_P.Method17313_A();
		}
		if (Smart)
		{
			vBoxContainer2.AddChild(Method16515_c(), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer2.AddChild(Method16518_D(), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Method16524_e(), forceReadableName: false, InternalMode.Disabled);
		MarginContainer marginContainer = Type1419_p.Method14079_A(vBoxContainer2, 0, 0, 0, 0);
		marginContainer.Name = "Pages";
		marginContainer.SizeFlagsVertical = SizeFlags.ExpandFill;
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(Phone ? 12 : 16);
		Method16619_a(vBoxContainer3);
		vBoxContainer3.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		field15850_a = Type1419_p.Method14079_A(vBoxContainer3, 0, 0, 0, 0);
		field15850_a.SizeFlagsVertical = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(field15850_a, forceReadableName: false, InternalMode.Disabled);
		Method16584_A(marginContainer, vBoxContainer2);
		Method16655_O();
		field15847_a = new Control
		{
			Name = "Fx",
			MouseFilter = MouseFilterEnum.Stop
		};
		Type1419_p.Method14083_A(field15847_a);
		field15846_A.AddChild(field15847_a, forceReadableName: false, InternalMode.Disabled);
		field15899_A = Time.GetTicksMsec();
		if (field15885_c || field15886_D)
		{
			field15896_A = new Type295_x(new Type1688_B
			{
				Label = Type1963_P.Click,
				field15130_A = () => Shown && base.AcceptsKeys && Page == PosPage.Stock && field15897_A != null && GuideStep != Type1963_P.Step.None && Time.GetTicksMsec() - field15899_A >= 320,
				field15131_A = Method16541_g,
				field15132_A = Method16542_A
			})
			{
				Name = "PosGuidePointer"
			};
			AddChild(field15896_A, forceReadableName: false, InternalMode.Disabled);
		}
		Method16620_L();
		Method16509_a();
		Method16546_H();
		Type814_X.A(Method16543_D);
		Type814_X.A(Method16544_A);
		Type814_X.I(Method16546_H);
		Type814_X.K(Method16667_p);
		Type976_p.A(Method16509_a);
		field15901_A = Method16510_B;
		Type1435_r.field14034_A = field15901_A;
		field15846_A.Modulate = new Color(1f, 1f, 1f, 0f);
		field15846_A.Scale = new Vector2(0.965f, 0.965f);
		field15846_A.Resized += delegate
		{
			field15846_A.PivotOffset = field15846_A.Size / 2f;
		};
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(this) && IsInsideTree())
			{
				field15846_A.PivotOffset = field15846_A.Size / 2f;
				Tween tween = field15846_A.CreateTween().SetParallel();
				float num = Mathf.Max(0f, field15839_C);
				tween.TweenProperty(field15846_A, "modulate:a", 1f, 0.1599999964237213).SetDelay(num);
				tween.TweenProperty(field15846_A, "scale", Vector2.One, 0.2199999988079071).SetDelay(num).SetTrans(Tween.TransitionType.Cubic)
					.SetEase(Tween.EaseType.Out);
				tween.Chain().TweenCallback(Callable.From(delegate
				{
					Method16525_A(int.MaxValue);
					Shown = true;
					field15847_a.MouseFilter = MouseFilterEnum.Ignore;
				}));
			}
		}).CallDeferred();
	}

	public override void _ExitTree()
	{
		Type814_X.a(Method16543_D);
		Type814_X.a(Method16544_A);
		Type814_X.i(Method16546_H);
		Type814_X.k(Method16667_p);
		Type976_p.a(Method16509_a);
		Method16585_h();
		while (field15906_A.Count > 0)
		{
			field15906_A.Dequeue().QueueFree();
		}
		if (Type1435_r.field14034_A == field15901_A)
		{
			Type1435_r.field14034_A = null;
		}
		base._ExitTree();
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (!CounterMode || !Method16657_A(P_0))
		{
			if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && inputEventKey.Keycode == Key.L && base.AcceptsKeys)
			{
				GetViewport().SetInputAsHandled();
				Method14116_C();
			}
			else if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey2 && inputEventKey2.Keycode == Key.Escape && base.AcceptsKeys && Page != PosPage.Stock)
			{
				GetViewport().SetInputAsHandled();
				Type841_x.Audio?.Method561_A("ui_tab", -6f);
				Method16591_i();
			}
			else if (P_0 is InputEventKey { Pressed: not false, Echo: not false } inputEventKey3 && inputEventKey3.Keycode == Key.Escape)
			{
				GetViewport().SetInputAsHandled();
			}
			else
			{
				base._UnhandledKeyInput(P_0);
			}
		}
	}

	private void Method16509_a()
	{
		if (field15849_A != null && field15850_a != null)
		{
			int constant = Mathf.RoundToInt(Type976_p.SafeTop);
			int num = Mathf.RoundToInt(Type976_p.SafeBottom);
			int num2 = (Phone ? 20 : 28);
			int num3 = Mathf.RoundToInt(Type976_p.Method7682_A(num2));
			int num4 = Mathf.RoundToInt(Type976_p.Method7683_a(num2));
			int num5 = Mathf.RoundToInt(Type976_p.Method7683_a(num2 - 8));
			field15849_A.AddThemeConstantOverride("margin_left", num2 + num3);
			field15849_A.AddThemeConstantOverride("margin_right", num2 - 8 + num5);
			field15849_A.AddThemeConstantOverride("margin_top", constant);
			field15850_a.AddThemeConstantOverride("margin_left", num2 + num3);
			field15850_a.AddThemeConstantOverride("margin_right", num2 + num4);
			field15850_a.AddThemeConstantOverride("margin_top", Phone ? 12 : 20);
			field15850_a.AddThemeConstantOverride("margin_bottom", (Phone ? 12 : 22) + num);
		}
	}

	public Rect2? Method16510_B()
	{
		if (!GodotObject.IsInstanceValid(this) || !IsInsideTree() || base.IsClosing || field15846_A == null || field15846_A.Modulate.A < 0.5f)
		{
			return null;
		}
		if (field15902_C == null || field15903_G == null || SiteLabel == null)
		{
			return null;
		}
		Rect2 globalRect = field15902_C.GetGlobalRect();
		Type1893_G menuButton = MenuButton;
		float num = ((menuButton != null && menuButton.Visible) ? ((Control)MenuButton) : ((Control)field15903_G)).GetGlobalRect().End.X + 24f;
		float num2 = SiteLabel.GetGlobalRect().Position.X - 24f;
		if (!(num2 - num < 240f))
		{
			return new Rect2(num, globalRect.Position.Y, num2 - num, globalRect.Size.Y);
		}
		return null;
	}

	private Control Method16511_b()
	{
		PanelContainer panelContainer = new PanelContainer
		{
			Name = "Bar"
		};
		StyleBoxFlat stylebox = new StyleBoxFlat
		{
			BgColor = Type1872_l.field15824_d,
			BorderColor = Type1872_l.field15825_E,
			BorderWidthBottom = 2
		};
		panelContainer.AddThemeStyleboxOverride("panel", stylebox);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.CustomMinimumSize = new Vector2(0f, BarH);
		field15902_C = hBoxContainer;
		field15849_A = Type1419_p.Method14079_A(hBoxContainer, 0, 0, 0, 0);
		panelContainer.AddChild(field15849_A, forceReadableName: false, InternalMode.Disabled);
		Wordmark = Type1872_l.Method16441_A(Phone ? 40f : 38f);
		hBoxContainer.AddChild(Wordmark, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new ColorRect
		{
			Color = Type1872_l.field15825_E,
			CustomMinimumSize = new Vector2(2f, 30f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
		field15903_G = Type1419_p.Method14071_A(Type870_c.Method6855_b("Stok Part"), 28, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
		hBoxContainer.AddChild(field15903_G, forceReadableName: false, InternalMode.Disabled);
		if (field15936_h || field15937_I)
		{
			Method16583_A(hBoxContainer);
			if (CounterMode)
			{
				MenuButton.Visible = false;
			}
		}
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		SiteLabel = Type1419_p.Method14071_A("lapakpos.id", 22, Type1872_l.field15818_a, true, HorizontalAlignment.Left);
		SiteLabel.Name = "SiteLabel";
		SiteLabel.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		SiteLabel.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(SiteLabel, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Clock,
			field14190_A = Type1872_l.field15821_C,
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field15851_A = Type1419_p.Method14071_A("", 24, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
		hBoxContainer2.AddChild(field15851_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer2 = (PanelContainer)(CashChip = new PanelContainer
		{
			Name = "CashChip",
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = (MouseFilterEnum)(CounterMode ? 2 : 0)
		});
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1872_l.field15823_D, 12);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 16f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 6f;
		styleBoxFlat.ContentMarginBottom = 8f;
		panelContainer2.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kas"), 20, Type1872_l.field15821_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		field15852_a = Type1419_p.Method14071_A("", 26, Type1872_l.field15820_b, false, HorizontalAlignment.Left, true);
		hBoxContainer3.AddChild(field15852_a, forceReadableName: false, InternalMode.Disabled);
		panelContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		if (!CounterMode)
		{
			hBoxContainer3.MouseFilter = MouseFilterEnum.Ignore;
			foreach (Control item in hBoxContainer3.GetChildren().OfType<Control>())
			{
				item.MouseFilter = MouseFilterEnum.Ignore;
			}
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Buku Kas"), 20, Type1872_l.field15818_a, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			((Control)hBoxContainer3.GetChild(hBoxContainer3.GetChildCount() - 1)).MouseFilter = MouseFilterEnum.Ignore;
			styleBoxFlat.BorderColor = Type1872_l.field15825_E;
			styleBoxFlat.SetBorderWidthAll(2);
			if (Phone)
			{
				panelContainer2.CustomMinimumSize = new Vector2(0f, 60f);
			}
			panelContainer2.MouseDefaultCursorShape = CursorShape.PointingHand;
			panelContainer2.TooltipText = Type870_c.Method6855_b("Klik untuk membuka Buku Kas");
			panelContainer2.GuiInput += delegate(InputEvent P_0)
			{
				if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
				{
					Method16514_C();
				}
			};
		}
		hBoxContainer.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
		float num2 = (Phone ? 68f : 50f);
		CloseButton = new Type1893_G
		{
			Name = "CloseButton",
			Look = Type1893_G.Style.Quiet,
			field16327_A = Type1893_G.Sign.Cross,
			CustomMinimumSize = new Vector2(num2, num2),
			field16328_A = "",
			TooltipText = Type870_c.Method6855_b("Tutup [Esc]")
		};
		CloseButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		CloseButton.Pressed += base.Method14116_C;
		hBoxContainer.AddChild(CloseButton, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method16514_C()
	{
		if (!CounterMode && base.AcceptsKeys && !base.IsClosing)
		{
			Type841_x.Audio?.Method561_A("ui_tab", -6f);
			new CashBookDialog().Method14110_B();
		}
	}

	private Control Method16515_c()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(Phone ? 12 : 16);
		hBoxContainer.Name = "Tiles";
		hBoxContainer.AddChild(Method16516_A(Type870_c.Method6855_b("Jenis part"), out field15853_B, out var panelContainer), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16516_A(Type870_c.Method6855_b("Stok menipis"), out field15854_b, out field15859_A), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16516_A(Type870_c.Method6855_b("Stok habis"), out field15855_C, out field15860_a), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16516_A(Type870_c.Method6855_b("Nilai persediaan"), out field15856_c, out panelContainer), forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private static Control Method16516_A(string P_0, out Label P_1, out PanelContainer P_2)
	{
		P_2 = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			MouseFilter = MouseFilterEnum.Ignore
		};
		P_2.AddThemeStyleboxOverride("panel", Method16517_A(Type1872_l.field15825_E));
		Label node = Type1419_p.Method14071_A(P_0, Phone ? 20 : 19, Type1872_l.field15821_C, true, HorizontalAlignment.Left);
		P_1 = Type1419_p.Method14071_A("", Phone ? 30 : 36, Type1872_l.field15820_b, false, HorizontalAlignment.Left, true);
		if (Phone)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			hBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
			P_2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
			vBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
			P_2.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		return P_2;
	}

	private static StyleBoxFlat Method16517_A(Color P_0)
	{
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1872_l.field15824_d, 14, 2, Type1872_l.field15825_E);
		styleBoxFlat.BorderWidthLeft = 6;
		styleBoxFlat.BorderColor = P_0;
		styleBoxFlat.BorderBlend = false;
		styleBoxFlat.ContentMarginLeft = 22f;
		styleBoxFlat.ContentMarginRight = 20f;
		styleBoxFlat.ContentMarginTop = (Phone ? 8 : 10);
		styleBoxFlat.ContentMarginBottom = (Phone ? 10 : 12);
		return styleBoxFlat;
	}

	private Control Method16518_D()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.Name = "Tools";
		hBoxContainer.CustomMinimumSize = new Vector2(0f, Phone ? 60 : 46);
		if (Smart)
		{
			FilterAll = new Type1893_G
			{
				Name = "FilterAll",
				Look = Type1893_G.Style.ChipOn,
				FontSize = 22,
				field16328_A = "ui_tab"
			};
			FilterAll.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			FilterAll.Pressed += delegate
			{
				Method16519_B(false);
			};
			hBoxContainer.AddChild(FilterAll, forceReadableName: false, InternalMode.Disabled);
			FilterLow = new Type1893_G
			{
				Name = "FilterLow",
				Look = Type1893_G.Style.Chip,
				FontSize = 22,
				field16328_A = "ui_tab"
			};
			FilterLow.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			FilterLow.Pressed += delegate
			{
				Method16519_B(true);
			};
			hBoxContainer.AddChild(FilterLow, forceReadableName: false, InternalMode.Disabled);
		}
		ReturButton = new Type1893_G
		{
			Name = "ReturButton",
			Text = Type870_c.Method6855_b("Retur"),
			Look = Type1893_G.Style.Chip,
			FontSize = 22,
			field16328_A = "ui_tab"
		};
		ReturButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		ReturButton.TooltipText = Type870_c.Method6855_b("Kembalikan part di Laci Part ke grosir");
		ReturButton.Pressed += delegate
		{
			Method16521_C(!field15865_b);
		};
		hBoxContainer.AddChild(ReturButton, forceReadableName: false, InternalMode.Disabled);
		field15857_D = Type1419_p.Method14071_A("", Phone ? 20 : 21, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		field15857_D.Name = "Note";
		field15857_D.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field15857_D.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15857_D.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		field15857_D.MaxLinesVisible = 2;
		field15857_D.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		field15857_D.CustomMinimumSize = new Vector2(120f, 0f);
		hBoxContainer.AddChild(field15857_D, forceReadableName: false, InternalMode.Disabled);
		field15858_d = Type1419_p.Method14071_A("", Phone ? 20 : 21, Type1872_l.field15820_b, true, HorizontalAlignment.Right);
		field15858_d.Name = "Spent";
		field15858_d.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15858_d.Visible = false;
		hBoxContainer.AddChild(field15858_d, forceReadableName: false, InternalMode.Disabled);
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.KwAvailable)
		{
			SourceOri = new Type1893_G
			{
				Name = "SourceOri",
				Text = Type870_c.Method6855_b("Grosir Resmi"),
				Look = Type1893_G.Style.ChipOn,
				FontSize = 22,
				field16328_A = "ui_tab"
			};
			SourceOri.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			SourceOri.Pressed += delegate
			{
				Method16520_b(false);
			};
			hBoxContainer.AddChild(SourceOri, forceReadableName: false, InternalMode.Disabled);
			SourceKw = new Type1893_G
			{
				Name = "SourceKw",
				Text = Type870_c.Method6855_b("Pasar Loak (KW)"),
				Look = Type1893_G.Style.Chip,
				FontSize = 22,
				field16328_A = "ui_tab"
			};
			SourceKw.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			SourceKw.Pressed += delegate
			{
				Method16520_b(true);
			};
			hBoxContainer.AddChild(SourceKw, forceReadableName: false, InternalMode.Disabled);
		}
		if (Smart)
		{
			sim = Type841_x.Sim;
			if (sim != null && sim.PosBulkOrder)
			{
				OrderAllButton = new Type1893_G
				{
					Name = "OrderAllButton",
					Look = Type1893_G.Style.Primary,
					FontSize = 22,
					field16328_A = ""
				};
				OrderAllButton.CustomMinimumSize = new Vector2(Phone ? 290 : 300, 0f);
				OrderAllButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				OrderAllButton.Pressed += Method16523_E;
				hBoxContainer.AddChild(OrderAllButton, forceReadableName: false, InternalMode.Disabled);
			}
		}
		return hBoxContainer;
	}

	public void Method16519_B(bool P_0)
	{
		if (Smart)
		{
			if (field15865_b)
			{
				Method16522_d();
			}
			LowOnly = P_0;
			field15844_A.Clear();
			FilterAll.Look = (P_0 ? Type1893_G.Style.Chip : Type1893_G.Style.ChipOn);
			FilterLow.Look = (P_0 ? Type1893_G.Style.ChipOn : Type1893_G.Style.Chip);
			if (ListScroll != null)
			{
				ListScroll.ScrollVertical = 0;
			}
			Method16546_H();
			if (field15897_A != null)
			{
				field15898_B = 4;
			}
		}
	}

	public void Method16520_b(bool P_0)
	{
		if (SourceOri == null || (field15862_B == P_0 && !field15865_b))
		{
			return;
		}
		if (field15865_b)
		{
			Method16522_d();
		}
		field15862_B = P_0;
		SourceOri.Look = (P_0 ? Type1893_G.Style.Chip : Type1893_G.Style.ChipOn);
		SourceKw.Look = (P_0 ? Type1893_G.Style.ChipRed : Type1893_G.Style.Chip);
		Method16546_H();
		foreach (Type1889_M item in field15842_A)
		{
			item.Method16818_C();
		}
		if (field15897_A != null)
		{
			field15898_B = 4;
		}
	}

	public void Method16521_C(bool P_0)
	{
		if (field15865_b == P_0 || ReturButton == null || (P_0 && (GuideStep != Type1963_P.Step.None || Type841_x.State == null)))
		{
			return;
		}
		if (!P_0)
		{
			Method16522_d();
			Method16546_H();
			Method16531_f();
			return;
		}
		field15865_b = true;
		field15871_a.Clear();
		Type1091_D[] field11241_A = Type1082_a.field11241_A;
		foreach (Type1091_D type1091_D in field11241_A)
		{
			if (Type841_x.State.Method6802_A(type1091_D.Id) > 0)
			{
				field15871_a.Add(type1091_D.Id);
			}
		}
		ReturButton.Look = Type1893_G.Style.ChipOn;
		if (Smart)
		{
			FilterAll.Look = Type1893_G.Style.Chip;
			FilterLow.Look = Type1893_G.Style.Chip;
		}
		if (SourceOri != null)
		{
			SourceOri.Look = Type1893_G.Style.Chip;
			SourceKw.Look = Type1893_G.Style.Chip;
		}
		if (ListScroll != null)
		{
			ListScroll.ScrollVertical = 0;
		}
		Method16546_H();
		Method16531_f();
		foreach (Type1889_M item in field15842_A)
		{
			item.Method16818_C();
		}
		foreach (Type1889_M item2 in field15868_a)
		{
			item2.Method16818_C();
		}
	}

	private void Method16522_d()
	{
		field15865_b = false;
		field15871_a.Clear();
		ReturButton.Look = Type1893_G.Style.Chip;
		if (Smart)
		{
			FilterAll.Look = (LowOnly ? Type1893_G.Style.Chip : Type1893_G.Style.ChipOn);
			FilterLow.Look = (LowOnly ? Type1893_G.Style.ChipOn : Type1893_G.Style.Chip);
		}
		if (SourceOri != null)
		{
			SourceOri.Look = (field15862_B ? Type1893_G.Style.Chip : Type1893_G.Style.ChipOn);
			SourceKw.Look = (field15862_B ? Type1893_G.Style.ChipRed : Type1893_G.Style.Chip);
		}
	}

	private void Method16523_E()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !base.IsClosing && !field15862_B && !field15865_b)
		{
			int num = sim.Method12115_aO().Sum((Type1326_a P_0) => P_0.Packs);
			long money = Type841_x.State.Money;
			field15891_f = true;
			long num2;
			bool flag = sim.Method12117_A(out num2) > 0;
			field15891_f = false;
			if (!flag)
			{
				Type1419_p.Method14090_a(OrderAllButton, 5f, 0.2f);
			}
			else
			{
				Method16533_A(money - Type841_x.State.Money, num);
			}
			Method16536_c(flag);
		}
	}

	private Control Method16524_e()
	{
		PanelContainer panelContainer = new PanelContainer
		{
			Name = "Table",
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		panelContainer.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(Type1872_l.field15824_d, 16, 2, Type1872_l.field15825_E));
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1218_G field16227_A = Type841_x.Sim;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(ColGap);
		hBoxContainer.CustomMinimumSize = new Vector2(0f, Phone ? 40 : 46);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.ClipContents = true;
		hBoxContainer2.AddChild(Method16526_A(Type870_c.Method6855_b("Part"), 0f, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		if (field16227_A != null && field16227_A.BuyHints)
		{
			hBoxContainer2.AddChild(Type1419_p.Method14080_A(Phone ? 4 : 14), forceReadableName: false, InternalMode.Disabled);
			PanelContainer node = Type1889_M.Method16810_A(Type870_c.Method6855_b("DIBUTUHKAN"), Type1872_l.field15828_f);
			hBoxContainer2.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("= dipakai servisan di rak antrian"), 17, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
			label.Name = "Legend";
			label.ClipText = true;
			label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(0);
		hBoxContainer3.CustomMinimumSize = new Vector2(Method16447_A(Smart), 0f);
		hBoxContainer3.AddChild(Method16526_A(Type870_c.Method6855_b("Stok"), 48f, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		if (Smart)
		{
			hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Stok minimum"), ColMin, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Harga"), ColPrice, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
		field15870_E = Method16526_A(Type870_c.Method6855_b("Pesan"), Method16452_a(Smart), HorizontalAlignment.Left);
		hBoxContainer.AddChild(field15870_E, forceReadableName: false, InternalMode.Disabled);
		field15848_B = Type1419_p.Method14079_A(hBoxContainer, 22, 0, 22, 0);
		PanelContainer panelContainer2 = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		panelContainer2.AddThemeStyleboxOverride("panel", new StyleBoxFlat
		{
			BgColor = Colors.Transparent,
			BorderColor = Type1872_l.field15825_E,
			BorderWidthBottom = 2
		});
		panelContainer2.AddChild(field15848_B, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
		field15861_A = Type1419_p.Method14078_a(0);
		field15861_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		ListScroll = new ScrollContainer
		{
			Name = "List",
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false,
			SizeFlagsVertical = SizeFlags.ExpandFill,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		ListScroll.AddChild(field15861_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14084_A(ListScroll), forceReadableName: false, InternalMode.Disabled);
		VScrollBar vScrollBar = ListScroll.GetVScrollBar();
		StyleBoxFlat stylebox = Type1419_p.Method14062_A(new Color("#CBD5E1"), 6);
		string[] array = new string[3] { "grabber", "grabber_highlight", "grabber_pressed" };
		foreach (string text in array)
		{
			vScrollBar.AddThemeStyleboxOverride(text, stylebox);
		}
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.03f), 6);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 5f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		vScrollBar.AddThemeStyleboxOverride("scroll", styleBoxFlat);
		vScrollBar.VisibilityChanged += Method16527_F;
		EmptyLabel = Type1419_p.Method14071_A("", 24, Type1872_l.field15821_C, false, HorizontalAlignment.Center);
		EmptyLabel.Name = "Empty";
		EmptyLabel.SizeFlagsVertical = SizeFlags.ExpandFill;
		EmptyLabel.Visible = false;
		vBoxContainer.AddChild(EmptyLabel, forceReadableName: false, InternalMode.Disabled);
		if (field15937_I)
		{
			vBoxContainer.AddChild(Method16664_o(), forceReadableName: false, InternalMode.Disabled);
		}
		if (field16227_A == null)
		{
			return panelContainer;
		}
		Dictionary<string, (int Needed, int Missing)> field16225_A = field16227_A.Method12103_am();
		(int, int) value;
		foreach (Type1091_D item in (from P_0 in field16227_A.Method12101_aM()
			orderby (!field16225_A.TryGetValue(P_0.Id, out value)) ? 2 : ((value.Item2 <= 0) ? 1 : 0)
			select P_0).ToList())
		{
			Type1889_M type1889_M = new Type1889_M(item, Smart);
			type1889_M.A(Method16528_A);
			type1889_M.B(Method16529_a);
			type1889_M.A(Method16532_A);
			field15842_A.Add(type1889_M);
			field15843_A[item.Id] = type1889_M;
			field15845_A[item.Id] = Type841_x.State?.Method6802_A(item.Id) ?? 0;
			if (field15842_A.Count <= 8)
			{
				field15861_A.AddChild(type1889_M, forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				field15906_A.Enqueue(type1889_M);
			}
		}
		foreach (Type1091_D item2 in field16227_A.Method12125_aP())
		{
			Type1889_M type1889_M2 = new Type1889_M(item2, Smart)
			{
				ReturOnly = true,
				Visible = false
			};
			type1889_M2.A(Method16528_A);
			type1889_M2.B(Method16529_a);
			field15868_a.Add(type1889_M2);
			field15869_a[item2.Id] = type1889_M2;
			field15845_A[item2.Id] = Type841_x.State?.Method6802_A(item2.Id) ?? 0;
			field15906_A.Enqueue(type1889_M2);
		}
		List<Type1091_D> list = (field16227_A.State.Rintisan ? (from P_0 in Type1082_a.field11241_A
			where !P_0.Retired && !field15843_A.ContainsKey(P_0.Id)
			orderby Type1218_G.Method12373_al(P_0.Id)
			select P_0).ToList() : new List<Type1091_D>());
		List<Type1091_D> field16228_A = list.Where((Type1091_D P_0) => field16227_A.Method12376_aM(P_0.Id) != null).ToList();
		List<Type1091_D> field16229_a = list.Where((Type1091_D P_0) => !field16228_A.Contains(P_0) && Type1218_G.Method12373_al(P_0.Id) > field16227_A.State.Level && !field16227_A.Method12377_am(P_0.Id)).ToList();
		List<Type1091_D> list2 = list.Where((Type1091_D P_0) => !field16228_A.Contains(P_0) && !field16229_a.Contains(P_0)).ToList();
		if (list.Count > 0)
		{
			string text2;
			if (field16229_a.Count > 0)
			{
				int field16230_A = Type1218_G.Method12373_al(field16229_a[0].Id);
				text2 = Type870_c.Method6859_A("Grosir menambah part saat perangkat baru mulai datang. Level {0}: {1}.", field16230_A, string.Join(", ", from P_0 in field16229_a
					where Type1218_G.Method12373_al(P_0.Id) == field16230_A
					select Type870_c.Method6855_b(P_0.Name)));
			}
			else if (list2.Count > 0)
			{
				text2 = Type870_c.Method6859_A("Part untuk TV, konsol, dan laptop ({0}) dijual setelah ruang bengkel dibuka.", string.Join(", ", list2.Select((Type1091_D P_0) => Type870_c.Method6855_b(P_0.Name))));
			}
			else
			{
				Type1093_E field16231_A = field16227_A.Method12376_aM(field16228_A[0].Id);
				text2 = Type870_c.Method6859_A("{0} dijual setelah {1} dibeli (menu Upgrade, tab Alat).", string.Join(", ", from P_0 in field16228_A
					where field16227_A.Method12376_aM(P_0.Id) == field16231_A
					select Type870_c.Method6855_b(P_0.Name)), Type870_c.Method6855_b(field16231_A.Name));
			}
			HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
			hBoxContainer4.Name = "Later";
			hBoxContainer4.CustomMinimumSize = new Vector2(0f, Phone ? 54 : 50);
			hBoxContainer4.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Lock,
				field14190_A = Type1872_l.field15822_c,
				field14191_A = 22f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
			LaterNote = Type1419_p.Method14071_A(text2, 20, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
			LaterNote.ClipText = true;
			LaterNote.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			LaterNote.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			LaterNote.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer4.AddChild(LaterNote, forceReadableName: false, InternalMode.Disabled);
			field15905_D = Type1419_p.Method14079_A(hBoxContainer4, 22, 0, 22, 0);
			field15861_A.AddChild(field15905_D, forceReadableName: false, InternalMode.Disabled);
		}
		else if (field15842_A.Count > 0)
		{
			List<Type1889_M> list3 = field15842_A;
			list3[list3.Count - 1].LastRow = true;
		}
		return panelContainer;
	}

	private void Method16525_A(int P_0)
	{
		if (field15906_A.Count == 0 || field15861_A == null)
		{
			return;
		}
		for (int i = 0; i < P_0; i++)
		{
			if (field15906_A.Count <= 0)
			{
				break;
			}
			field15861_A.AddChild(field15906_A.Dequeue(), forceReadableName: false, InternalMode.Disabled);
		}
		if (field15905_D != null)
		{
			field15861_A.MoveChild(field15905_D, -1);
		}
	}

	private static Label Method16526_A(string P_0, float P_1 = 0f, HorizontalAlignment P_2 = HorizontalAlignment.Left)
	{
		Label label = Type1419_p.Method14071_A(P_0.ToUpperInvariant(), 17, Type1872_l.field15821_C, true, P_2);
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (P_1 > 0f)
		{
			label.CustomMinimumSize = new Vector2(P_1, 0f);
		}
		return label;
	}

	private void Method16527_F()
	{
		if (field15848_B != null && ListScroll != null)
		{
			VScrollBar vScrollBar = ListScroll.GetVScrollBar();
			field15848_B.AddThemeConstantOverride("margin_right", 22 + (vScrollBar.Visible ? Mathf.RoundToInt(vScrollBar.GetCombinedMinimumSize().X) : 0));
		}
	}

	private void Method16528_A(Type1889_M P_0, int P_1)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !base.IsClosing && Smart)
		{
			int num = sim.Method12105_Y(P_0.Part.Id);
			int num2 = Mathf.Clamp(num + P_1, 0, 20);
			if (num2 != num)
			{
				Type841_x.Audio?.Method561_A("ui_click", -10f, (P_1 > 0) ? 1.08f : 0.94f, 0f);
				sim.Method12106_B(P_0.Part.Id, num2);
				P_0.Method16817_b();
			}
		}
	}

	private void Method16529_a(Type1889_M P_0, int P_1)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || base.IsClosing)
		{
			return;
		}
		if (field15865_b)
		{
			Method16530_B(P_0, P_1);
		}
		else if (!P_0.ReturOnly)
		{
			bool flag = field15862_B && sim.KwAvailable;
			long money = Type841_x.State.Money;
			field15891_f = true;
			bool flag2 = money >= sim.Method12245_A(P_0.Part.Id, false, flag) * P_1 && sim.Method12102_A(P_0.Part.Id, P_1, flag);
			field15891_f = false;
			if (!flag2)
			{
				Type1419_p.Method14090_a((P_1 > 1) ? P_0.Order5 : P_0.Order1, 5f, 0.2f);
			}
			else
			{
				Method16533_A(money - Type841_x.State.Money, P_1);
			}
			Method16536_c(flag2);
		}
	}

	private void Method16530_B(Type1889_M P_0, int P_1)
	{
		Type1218_G sim = Type841_x.Sim;
		long num = 0L;
		field15891_f = true;
		int num2 = ((sim.Method12123_ac(P_0.Part.Id) >= P_1) ? sim.Method12124_A(P_0.Part.Id, P_1, out num) : 0);
		field15891_f = false;
		if (num2 <= 0)
		{
			Type1419_p.Method14090_a((P_1 > 1) ? P_0.Order5 : P_0.Order1, 5f, 0.2f);
			return;
		}
		field15866_a += num;
		field15867_a += num2;
		Method16531_f();
		if (IsInsideTree())
		{
			Type1419_p.Method14089_A(field15858_d, 1.06f, 0.2f);
		}
		if (P_0.IsVisibleInTree() && ListScroll != null && ListScroll.GetGlobalRect().HasPoint(P_0.StockLabel.GetGlobalRect().GetCenter()))
		{
			Method16548_A(P_0.StockLabel, "-" + num2, Type1872_l.field15826_e);
		}
	}

	private void Method16531_f()
	{
		if (field15858_d == null)
		{
			return;
		}
		if (field15865_b && field15867_a > 0)
		{
			field15858_d.Text = Type870_c.Method6859_A("Retur kali ini  ·  {0} biji  ·  +{1}", field15867_a, Type1077_y.Method10139_A(field15866_a));
		}
		else
		{
			if (field15865_b || field15864_A <= 0)
			{
				field15858_d.Visible = false;
				return;
			}
			field15858_d.Text = Type870_c.Method6859_A("Pesanan kali ini  ·  {0} item  ·  {1}", field15864_A, Type1077_y.Method10139_A(field15863_A));
		}
		field15858_d.Visible = true;
	}

	private void Method16532_A(Type1889_M P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !base.IsClosing && Smart && !field15862_B && !field15865_b)
		{
			int num = sim.Method12112_aA(P_0.Part.Id);
			long money = Type841_x.State.Money;
			field15891_f = true;
			bool flag = money >= sim.Method12113_aa(P_0.Part.Id) && sim.Method12114_aB(P_0.Part.Id);
			field15891_f = false;
			if (!flag)
			{
				Type1419_p.Method14090_a(P_0.Fill, 5f, 0.2f);
			}
			else
			{
				Method16533_A(money - Type841_x.State.Money, num);
			}
			Method16536_c(flag);
		}
	}

	private void Method16533_A(long P_0, int P_1)
	{
		field15863_A += P_0;
		field15864_A += P_1;
		Method16531_f();
		if (IsInsideTree())
		{
			Type1419_p.Method14089_A(field15858_d, 1.06f, 0.2f);
		}
	}

	public override void _Process(double P_0)
	{
		Method16525_A(4);
		if (field15931_H)
		{
			Method16593_j();
		}
		if (field15890_F || (field15895_A != null && !field15895_A.Closing && StripStale))
		{
			field15890_F = false;
			Method16537_G();
		}
		Method16623_m();
		if (field15898_B > 0 && ListScroll != null && field15906_A.Count == 0)
		{
			field15898_B--;
			Type1889_M type1889_M = Method16459_A(field15897_A?.Id);
			if (type1889_M != null && type1889_M.Visible)
			{
				ListScroll.EnsureControlVisible(type1889_M);
			}
		}
		if (field15896_A == null)
		{
			return;
		}
		Rect2 lastArrow = field15896_A.LastArrow;
		Rect2 lastPill = field15896_A.LastPill;
		bool flag = lastArrow.Size.X > 0f;
		foreach (Type1889_M item in field15842_A)
		{
			Control priceCell = item.PriceCell;
			if (priceCell != null)
			{
				bool flag2 = false;
				if (flag && item.IsVisibleInTree())
				{
					Rect2 b = item.Method16814_a().Grow(8f);
					flag2 = lastArrow.Intersects(b) || lastPill.Intersects(b);
				}
				float num = Mathf.MoveToward(priceCell.Modulate.A, flag2 ? 0f : 1f, (float)P_0 * 10f);
				if (!Mathf.IsEqualApprox(num, priceCell.Modulate.A))
				{
					priceCell.Modulate = new Color(1f, 1f, 1f, num);
				}
			}
		}
	}

	private void Method16536_c(bool P_0)
	{
		if (P_0)
		{
			Type1966_p.Method17335_A();
		}
		if (P_0 && !field15886_D)
		{
			Type1966_p.Method17340_b();
		}
		if (P_0 && field15885_c && GuideStep == Type1963_P.Step.Order)
		{
			Type1963_P.Method17327_A(false);
		}
		Method16537_G();
	}

	private void Method16537_G()
	{
		if (field15894_a == null || field15891_f)
		{
			return;
		}
		Type1218_G sim = Type841_x.Sim;
		string text = null;
		bool flag = false;
		bool field16233_A = false;
		(Type1963_P.Step, Type1091_D) tuple = (GuideStep, field15897_A);
		GuideStep = Type1963_P.Step.None;
		Type1091_D type1091_D = field15897_A;
		field15897_A = null;
		if (!base.IsClosing && sim != null)
		{
			string outro = Type1966_p.Outro;
			if (outro != null)
			{
				text = outro;
				flag = true;
				field16233_A = true;
			}
			else if (field15886_D && Type1963_P.Enabled && Type1966_p.NamesPart && !Type841_x.State.Method6804_B("pos_buy_done"))
			{
				field16233_A = true;
				if (Type1966_p.Method17342_A(out var type863_A, out var type1091_D2, out var num) && Method16459_A(type1091_D2.Id) != null)
				{
					GuideStep = Type1963_P.Step.Shop;
					field15897_A = type1091_D2;
					text = (Method16539_A(type1091_D2) ? Type1963_P.Method17323_a(type1091_D2) : Type1966_p.Method17345_A(type863_A, type1091_D2, num, Method16459_A(type1091_D2.Id).Fill?.Visible ?? false));
				}
				else
				{
					Type1966_p.Method17349_c();
					text = Type1966_p.Outro;
					flag = text != null;
				}
			}
			else
			{
				string outro2 = Type1963_P.Outro;
				if (outro2 != null)
				{
					text = outro2;
					flag = true;
				}
				else if (field15885_c && Smart && Type1963_P.Pending)
				{
					GuideStep = Type1963_P.Method17314_A(true, out field15897_A, type1091_D);
					bool flag2 = sim.PosPrefill && !field15887_d;
					switch (GuideStep)
					{
					case Type1963_P.Step.SetMin:
						field15887_d = true;
						text = (Method16539_A(field15897_A) ? Type1963_P.Method17323_a(field15897_A) : Type1963_P.Method17322_A(field15897_A));
						break;
					case Type1963_P.Step.Order:
					{
						bool valueOrDefault = field15893_A == true;
						if (!field15893_A.HasValue)
						{
							valueOrDefault = flag2 && !field15888_E;
							field15893_A = valueOrDefault;
						}
						text = (SourceHides ? Type1966_p.Method17344_C() : Type1963_P.Method17324_A(sim, field15897_A, field15893_A.Value));
						field15888_E = true;
						break;
					}
					default:
						Type1963_P.Method17327_A(flag2 && !field15888_E);
						text = Type1963_P.Outro;
						flag = text != null;
						break;
					}
				}
			}
		}
		if (field15895_A != null && (text == null || field15895_A.Text != text || field15892_G != field16233_A))
		{
			field15894_a.RemoveChild(field15895_A);
			field15895_A.QueueFree();
			field15895_A = null;
		}
		field15894_a.Visible = text != null;
		if (text != null && field15895_A == null)
		{
			field15892_G = field16233_A;
			field15895_A = new Type1689_d(text, flag, 600f);
			field15895_A.A(delegate
			{
				if (field16233_A)
				{
					Type1966_p.Method17350_D();
				}
				else
				{
					Type1963_P.Method17328_a();
				}
				field15890_F = true;
			});
			field15895_A.B(delegate
			{
				if (field16233_A)
				{
					Type1966_p.Method17351_d();
				}
				else
				{
					Type1963_P.Method17329_B();
				}
				field15890_F = true;
			});
			field15894_a.AddChild(field15895_A, forceReadableName: false, InternalMode.Disabled);
		}
		if (field15897_A != null)
		{
			(Type1963_P.Step, Type1091_D) tuple2 = tuple;
			Type1963_P.Step item = tuple2.Item1;
			Type1091_D item2 = tuple2.Item2;
			Type1963_P.Step guideStep = GuideStep;
			Type1091_D type1091_D3 = field15897_A;
			if (item != guideStep || item2 != type1091_D3)
			{
				field15898_B = 4;
			}
		}
	}

	private bool Method16539_A(Type1091_D P_0)
	{
		if (LowOnly)
		{
			Type1889_M type1889_M = Method16459_A(P_0?.Id);
			if (type1889_M != null)
			{
				return !type1889_M.Visible;
			}
			return false;
		}
		return false;
	}

	private Control Method16540_A(out bool P_0)
	{
		P_0 = false;
		if (Page != PosPage.Stock)
		{
			return null;
		}
		if (field15897_A != null)
		{
			Type1889_M type1889_M = Method16459_A(field15897_A.Id);
			if (type1889_M != null)
			{
				if (Method16539_A(field15897_A))
				{
					P_0 = true;
					return FilterAll;
				}
				if (GuideStep == Type1963_P.Step.Order && SourceHides)
				{
					P_0 = true;
					return SourceOri;
				}
				switch (GuideStep)
				{
				case Type1963_P.Step.Shop:
				{
					Type1893_G fill = type1889_M.Fill;
					return (fill != null && fill.Visible) ? type1889_M.Fill : type1889_M.Order1;
				}
				case Type1963_P.Step.SetMin:
					return type1889_M.Plus;
				case Type1963_P.Step.Order:
					return type1889_M.Fill;
				default:
					return null;
				}
			}
		}
		return null;
	}

	private Rect2? Method16541_g()
	{
		field15889_e = false;
		Rect2? rect = Type1688_B.Method15547_A(Method16540_A(out var flag));
		if (rect.HasValue)
		{
			Rect2 valueOrDefault = rect.GetValueOrDefault();
			field15889_e = flag;
			if (flag)
			{
				return valueOrDefault;
			}
			rect = Type1688_B.Method15547_A(ListScroll);
			if (rect.HasValue)
			{
				Rect2 valueOrDefault2 = rect.GetValueOrDefault();
				if (valueOrDefault.Position.Y >= valueOrDefault2.Position.Y - 2f && valueOrDefault.End.Y <= valueOrDefault2.End.Y + 2f)
				{
					return valueOrDefault;
				}
			}
			return null;
		}
		return null;
	}

	private Vector2 Method16542_A(Rect2 P_0)
	{
		if (field15889_e)
		{
			return Vector2.Down;
		}
		float num = Type1688_B.Method15548_A(Type1963_P.Click) - 8f;
		Type1889_M type1889_M = Method16459_A(field15897_A?.Id);
		if (type1889_M != null)
		{
			Rect2? rect = Type1688_B.Method15547_A(type1889_M.Plus) ?? Type1688_B.Method15547_A(type1889_M.StockCell);
			Type1893_G fill = type1889_M.Fill;
			Rect2? rect2 = ((fill != null && fill.Visible) ? Type1688_B.Method15547_A(type1889_M.Fill) : Type1688_B.Method15547_A(type1889_M.Order1));
			if (GuideStep == Type1963_P.Step.SetMin && rect2.HasValue && rect2.GetValueOrDefault().Position.X - P_0.End.X >= num)
			{
				return Vector2.Right;
			}
			Type1963_P.Step guideStep = GuideStep;
			bool flag = (uint)(guideStep - 4) <= 1u;
			if (flag && rect.HasValue)
			{
				Rect2 valueOrDefault = rect.GetValueOrDefault();
				if (rect2.HasValue && Mathf.IsEqualApprox(rect2.GetValueOrDefault().Position.X, P_0.Position.X) && P_0.Position.X - valueOrDefault.End.X >= num)
				{
					return Vector2.Left;
				}
			}
		}
		float num2 = Type1688_B.Method15547_A(ListScroll)?.Position.Y ?? 0f;
		if (!(P_0.Position.Y - num2 >= 156f))
		{
			return Vector2.Down;
		}
		return Vector2.Up;
	}

	private void Method16543_D(string P_0)
	{
		Method16546_H();
		if (P_0 == null || Type841_x.State == null)
		{
			return;
		}
		Type1889_M type1889_M = Method16459_A(P_0);
		if (type1889_M == null)
		{
			return;
		}
		int num = Type841_x.State.Method6802_A(P_0);
		int num2 = num - field15845_A.GetValueOrDefault(P_0, num);
		field15845_A[P_0] = num;
		if (num2 > 0 && IsInsideTree())
		{
			type1889_M.Method16816_B();
			if (type1889_M.IsVisibleInTree() && ListScroll != null && ListScroll.GetGlobalRect().HasPoint(type1889_M.StockLabel.GetGlobalRect().GetCenter()))
			{
				Method16548_A(type1889_M.StockLabel, "+" + num2, Type1872_l.field15818_a);
			}
		}
	}

	private void Method16544_A(long P_0, long P_1, string P_2)
	{
		Method16546_H();
		if (IsInsideTree() && field15852_a != null)
		{
			Type1419_p.Method14089_A(field15852_a, 1.06f, 0.2f);
		}
	}

	private (string Text, Color Color) Method16545_A(Type1218_G P_0)
	{
		if (field15865_b)
		{
			int num = Mathf.RoundToInt(Type1100_g.Method10659_A(P_0.State).ReturRate * 100f);
			return (Text: (P_0.ReturPerDay > 0) ? Type870_c.Method6859_A("Retur ke grosir: tiap biji dibayar {0}% harga normalnya. Sisa jatah hari ini: {1} biji.", num, P_0.ReturLeftToday) : Type870_c.Method6859_A("Retur ke grosir: tiap biji dibayar {0}% harga normalnya.", num), Color: Type1872_l.field15826_e);
		}
		if (field15862_B)
		{
			return (Text: Type870_c.Method6855_b("Part tiruan, setengah harga. Awas: servisannya gampang balik sebagai komplain."), Color: Type1872_l.field15829_G);
		}
		if (P_0.PartPriceUp)
		{
			return (Text: Type870_c.Method6855_b("Kiriman tersendat: semua harga sedang naik."), Color: Type1872_l.field15826_e);
		}
		return (Text: Type870_c.Method6855_b("Grosir Resmi: pesanan langsung masuk ke Laci Part."), Color: Type1872_l.field15821_C);
	}

	private void Method16546_H()
	{
		Type1218_G sim = Type841_x.Sim;
		Type867_b state = Type841_x.State;
		if (sim == null || state == null || field15851_A == null || field15857_D == null)
		{
			return;
		}
		bool flag = field15862_B && sim.KwAvailable && !field15865_b;
		string text = (field15865_b ? Type870_c.Method6855_b("Retur") : Type870_c.Method6855_b("Pesan")).ToUpperInvariant();
		if (field15870_E != null && field15870_E.Text != text)
		{
			field15870_E.Text = text;
		}
		Dictionary<string, (int, int)> dictionary = sim.Method12103_am();
		int num = 0;
		int num2 = 0;
		foreach (Type1889_M item in field15868_a)
		{
			item.Method16815_A(sim, state, false, 0, 0, field15865_b);
		}
		foreach (Type1889_M item2 in field15842_A)
		{
			dictionary.TryGetValue(item2.Part.Id, out var value);
			item2.Method16815_A(sim, state, flag, value.Item1, value.Item2, field15865_b);
			if (item2.Low)
			{
				num++;
				if (item2.Out)
				{
					num2++;
				}
				if (LowOnly)
				{
					field15844_A.Add(item2.Part.Id);
				}
			}
		}
		field15851_A.Text = Type870_c.Method6859_A("Hari {0}  ·  {1}", state.Day, Type1077_y.Method10143_A(state.Minute));
		field15852_a.Text = Type1077_y.Method10139_A(state.Money);
		var (text2, color) = Method16545_A(sim);
		if (field15857_D.Text != text2)
		{
			field15857_D.Text = text2;
		}
		field15857_D.AddThemeColorOverride("font_color", color);
		if (Smart)
		{
			field15853_B.Text = field15842_A.Count.ToString();
			field15854_b.Text = num.ToString();
			field15855_C.Text = num2.ToString();
			field15856_c.Text = Type1077_y.Method10139_A(sim.Method12118_ao());
			Method16547_A(field15859_A, field15854_b, num > 0, Type1872_l.field15826_e);
			Method16547_A(field15860_a, field15855_C, num2 > 0, Type1872_l.field15829_G);
			FilterAll.Text = Type870_c.Method6859_A("Semua ({0})", field15842_A.Count);
			FilterLow.Text = Type870_c.Method6859_A("Menipis ({0})", num);
		}
		if (OrderAllButton != null)
		{
			int num4;
			long num3 = sim.Method12116_A(out num4);
			OrderAllButton.Text = ((num4 > 0) ? Type870_c.Method6859_A("Pesan Semua · {0}", Type1077_y.Method10139_A(num3)) : Type870_c.Method6855_b("Pesan Semua"));
			OrderAllButton.TooltipText = (flag ? Type870_c.Method6855_b("Pesan Semua selalu dari Grosir Resmi") : ((num4 > 0) ? Type870_c.Method6859_A("Pesan {0} part yang menipis sampai stok minimumnya", num4) : ((num > 0) ? Type870_c.Method6855_b("Uang kas tidak cukup untuk part yang menipis") : Type870_c.Method6855_b("Tidak ada part yang menipis"))));
			OrderAllButton.Method16843_A(num4 > 0 && !flag && !field15865_b);
		}
		int num5 = 0;
		foreach (Type1889_M item3 in field15842_A)
		{
			bool flag2 = (field15865_b ? field15871_a.Contains(item3.Part.Id) : (!LowOnly || field15844_A.Contains(item3.Part.Id)));
			if (item3.Visible != flag2)
			{
				item3.Visible = flag2;
			}
			if (flag2)
			{
				num5++;
			}
		}
		foreach (Type1889_M item4 in field15868_a)
		{
			bool flag3 = field15865_b && field15871_a.Contains(item4.Part.Id);
			if (item4.Visible != flag3)
			{
				item4.Visible = flag3;
			}
			if (flag3)
			{
				num5++;
			}
		}
		bool flag4 = !LowOnly && !field15865_b;
		if (field15905_D != null && field15905_D.Visible != flag4)
		{
			field15905_D.Visible = flag4;
		}
		bool flag5 = num5 == 0;
		if (flag5)
		{
			EmptyLabel.Text = (field15865_b ? Type870_c.Method6855_b("Laci Part kosong: tidak ada yang bisa diretur.") : ((!LowOnly) ? Type870_c.Method6855_b("Belum ada part yang dijual grosir untuk toko ini.") : (sim.PosAnyMin ? Type870_c.Method6855_b("Tidak ada part yang menipis.") : Type870_c.Method6855_b("Atur stok minimum dulu supaya Lapak POS bisa mengingatkan."))));
		}
		if (EmptyLabel.Visible != flag5)
		{
			EmptyLabel.Visible = flag5;
		}
		if (ListScroll.Visible == flag5)
		{
			ListScroll.Visible = !flag5;
		}
		Method16666_A(sim, state);
		Method16537_G();
	}

	private static void Method16547_A(PanelContainer P_0, Label P_1, bool P_2, Color P_3)
	{
		P_1.AddThemeColorOverride("font_color", P_2 ? P_3 : Type1872_l.field15820_b);
		if (P_0.GetThemeStylebox("panel") is StyleBoxFlat styleBoxFlat)
		{
			Color color = (P_2 ? P_3 : Type1872_l.field15825_E);
			if (styleBoxFlat.BorderColor != color)
			{
				styleBoxFlat.BorderColor = color;
			}
		}
	}

	private void Method16548_A(Control P_0, string P_1, Color P_2)
	{
		Type1883_e CS_0024_003C_003E8__locals20 = new Type1883_e();
		CS_0024_003C_003E8__locals20.field16236_A = P_0;
		CS_0024_003C_003E8__locals20.field16237_A = this;
		if (field15847_a == null || !GodotObject.IsInstanceValid(field15847_a) || CS_0024_003C_003E8__locals20.field16236_A == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals20.field16235_A = Type1419_p.Method14071_A(P_1, 26, P_2, false, HorizontalAlignment.Left, true);
		field15847_a.AddChild(CS_0024_003C_003E8__locals20.field16235_A, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals20.field16235_A.ResetSize();
		CS_0024_003C_003E8__locals20.field16238_A = CS_0024_003C_003E8__locals20.field16235_A.GetMinimumSize();
		CS_0024_003C_003E8__locals20.Method16747_A(0f);
		Tween tween = CS_0024_003C_003E8__locals20.field16235_A.CreateTween().SetParallel();
		tween.TweenMethod(Callable.From(delegate(float num)
		{
			if (GodotObject.IsInstanceValid(CS_0024_003C_003E8__locals20.field16235_A) && GodotObject.IsInstanceValid(CS_0024_003C_003E8__locals20.field16236_A) && GodotObject.IsInstanceValid(CS_0024_003C_003E8__locals20.field16237_A.field15847_a))
			{
				Rect2 globalRect = CS_0024_003C_003E8__locals20.field16236_A.GetGlobalRect();
				CS_0024_003C_003E8__locals20.field16235_A.Position = new Vector2(globalRect.End.X - CS_0024_003C_003E8__locals20.field16238_A.X, globalRect.Position.Y - CS_0024_003C_003E8__locals20.field16238_A.Y * 0.55f - num) - CS_0024_003C_003E8__locals20.field16237_A.field15847_a.GlobalPosition;
			}
		}), 0f, 26f, 0.8999999761581421).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(CS_0024_003C_003E8__locals20.field16235_A, "modulate:a", 0f, 0.30000001192092896).SetDelay(0.6000000238418579);
		tween.Chain().TweenCallback(Callable.From(CS_0024_003C_003E8__locals20.field16235_A.QueueFree));
	}

	public Type1893_G Method16553_A(PosPage P_0)
	{
		return field15922_A.GetValueOrDefault(P_0);
	}

	public string Method16554_a(PosPage P_0)
	{
		if (!field15923_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value.Text;
	}

	public Control Method16557_B(PosPage P_0)
	{
		return field15921_A.GetValueOrDefault(P_0);
	}

	public static string Method16581_b(PosPage P_0)
	{
		return P_0 switch
		{
			PosPage.Menu => Type870_c.Method6855_b("Menu"), 
			PosPage.Attendance => Type870_c.Method6855_b("Kehadiran"), 
			PosPage.Leave => Type870_c.Method6855_b("Pengajuan Cuti"), 
			PosPage.Payroll => Type870_c.Method6855_b("Penggajian"), 
			PosPage.Sales => Type870_c.Method6855_b("Transaksi"), 
			PosPage.Checkout => Type870_c.Method6855_b("Pembayaran"), 
			PosPage.SellData => Type870_c.Method6855_b("Jual Paket Data"), 
			_ => Type870_c.Method6855_b("Stok Part"), 
		};
	}

	private bool Method16582_C(PosPage P_0)
	{
		switch (P_0)
		{
		case PosPage.Stock:
			return true;
		case PosPage.Sales:
			return field15937_I;
		case PosPage.Attendance:
		case PosPage.Leave:
		case PosPage.Payroll:
			return field15936_h;
		default:
			return false;
		}
	}

	private void Method16583_A(Control P_0)
	{
		float s = 0f;
		PosPage[] values = Enum.GetValues<PosPage>();
		foreach (PosPage posPage in values)
		{
			if ((uint)(posPage - 6) > 1u)
			{
				s = Mathf.Max(s, Type1419_p.FontBold.GetStringSize(Method16581_b(posPage), HorizontalAlignment.Left, -1f, 28, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X);
			}
		}
		field15903_G.CustomMinimumSize = new Vector2(Mathf.Ceil(s) + 2f, 0f);
		MenuButton = new Type1893_G
		{
			Name = "MenuButton",
			Text = Type870_c.Method6855_b("Menu"),
			Look = Type1893_G.Style.Quiet,
			FontSize = 22,
			field16328_A = "ui_tab"
		};
		MenuButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		MenuButton.Pressed += delegate
		{
			Method16589_c((Page != PosPage.Menu) ? PosPage.Menu : PosPage.Stock);
		};
		P_0.AddChild(MenuButton, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method16584_A(MarginContainer P_0, Control P_1)
	{
		field15921_A[PosPage.Stock] = P_1;
		if (MenuButton == null)
		{
			return;
		}
		field15921_A[PosPage.Menu] = Method16601_K();
		if (field15936_h)
		{
			field15921_A[PosPage.Attendance] = Method16594_A(PosPage.Attendance, null);
			field15921_A[PosPage.Leave] = Method16594_A(PosPage.Leave, null);
			field15921_A[PosPage.Payroll] = Method16594_A(PosPage.Payroll, Method16607_k());
		}
		if (field15937_I)
		{
			field15921_A[PosPage.Sales] = Method16594_A(PosPage.Sales, Method16678_Q());
		}
		Control control = Method16651_n();
		if (control != null)
		{
			field15921_A[CounterPage] = control;
		}
		foreach (KeyValuePair<PosPage, Control> item in field15921_A)
		{
			if (item.Key != PosPage.Stock)
			{
				item.Value.Visible = false;
				P_0.AddChild(item.Value, forceReadableName: false, InternalMode.Disabled);
			}
		}
		Type814_X.B(Method16586_I);
		Type814_X.K(Method16586_I);
		Type814_X.F(Method16587_d);
		Type814_X.B(Method16588_a);
		field15930_g = true;
		Method16592_J();
	}

	private void Method16585_h()
	{
		if (field15930_g)
		{
			field15930_g = false;
			Type814_X.b(Method16586_I);
			Type814_X.k(Method16586_I);
			Type814_X.f(Method16587_d);
			Type814_X.b(Method16588_a);
		}
	}

	private void Method16586_I()
	{
		field15931_H = true;
	}

	private void Method16587_d(string P_0)
	{
		field15931_H = true;
	}

	private void Method16588_a(int P_0)
	{
		field15931_H = true;
	}

	public void Method16589_c(PosPage P_0)
	{
		bool flag = CounterMode;
		if (!flag)
		{
			bool flag2 = (uint)(P_0 - 6) <= 1u;
			flag = flag2;
		}
		if (!flag)
		{
			Method16590_D(P_0);
		}
	}

	private void Method16590_D(PosPage P_0)
	{
		if (MenuButton == null || base.IsClosing || P_0 == Page || !field15921_A.ContainsKey(P_0))
		{
			return;
		}
		Page = P_0;
		if (field15847_a != null)
		{
			foreach (Node child in field15847_a.GetChildren())
			{
				child.QueueFree();
			}
		}
		foreach (KeyValuePair<PosPage, Control> item in field15921_A)
		{
			if (item.Value.Visible != (item.Key == P_0))
			{
				item.Value.Visible = item.Key == P_0;
			}
		}
		field15903_G.Text = Method16581_b(P_0);
		Method16592_J();
		if (P_0 == PosPage.Payroll)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null)
			{
				int num = Type1218_G.Method11662_a(sim.State.Day);
				PayrollWeek = ((sim.Method11664_b(num).Count == 0 && sim.Method11664_b(num - 1).Count > 0) ? (num - 1) : num);
			}
		}
		if (field15924_A.TryGetValue(P_0, out var value))
		{
			value.ScrollVertical = 0;
		}
		if (P_0 == PosPage.Stock)
		{
			Method16546_H();
		}
		else
		{
			Method16593_j();
		}
	}

	public bool Method16591_i()
	{
		if (Page == PosPage.Stock || CounterMode)
		{
			return false;
		}
		Method16589_c((Page != PosPage.Menu) ? PosPage.Menu : PosPage.Stock);
		return true;
	}

	private void Method16592_J()
	{
		if (MenuButton != null)
		{
			bool flag = Page == PosPage.Menu;
			MenuButton.Look = ((!flag) ? Type1893_G.Style.Quiet : Type1893_G.Style.Primary);
			MenuButton.TooltipText = (flag ? Type870_c.Method6855_b("Kembali ke Stok Part") : string.Join(", ", field15935_A.Where(Method16582_C).Select(Method16581_b)));
		}
	}

	private void Method16593_j()
	{
		field15931_H = false;
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || MenuButton == null || Page == PosPage.Stock)
		{
			return;
		}
		if (Page == PosPage.Menu)
		{
			Method16603_a(sim);
			return;
		}
		PosPage page = Page;
		if ((uint)(page - 6) <= 1u)
		{
			Method16654_b(sim);
			return;
		}
		VBoxContainer vBoxContainer = field15925_A[Page];
		foreach (Node child in vBoxContainer.GetChildren())
		{
			vBoxContainer.RemoveChild(child);
			child.QueueFree();
		}
		switch (Page)
		{
		case PosPage.Attendance:
			Method16605_A(vBoxContainer, sim);
			break;
		case PosPage.Leave:
			Method16606_a(vBoxContainer, sim);
			break;
		case PosPage.Payroll:
			Method16609_B(vBoxContainer, sim);
			break;
		case PosPage.Sales:
			Method16680_b(vBoxContainer, sim);
			break;
		}
	}

	private Control Method16594_A(PosPage P_0, Control P_1)
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(Phone ? 12 : 14);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		ScrollContainer scrollContainer = new ScrollContainer
		{
			Name = P_0.ToString() + "Scroll",
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false,
			SizeFlagsVertical = SizeFlags.ExpandFill,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		scrollContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14084_A(scrollContainer);
		VScrollBar vScrollBar = scrollContainer.GetVScrollBar();
		StyleBoxFlat stylebox = Type1419_p.Method14062_A(new Color("#CBD5E1"), 6);
		string[] array = new string[3] { "grabber", "grabber_highlight", "grabber_pressed" };
		foreach (string text in array)
		{
			vScrollBar.AddThemeStyleboxOverride(text, stylebox);
		}
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.03f), 6);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 5f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		vScrollBar.AddThemeStyleboxOverride("scroll", styleBoxFlat);
		field15924_A[P_0] = scrollContainer;
		field15925_A[P_0] = vBoxContainer;
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(Phone ? 12 : 16);
		vBoxContainer2.Name = P_0.ToString() + "Page";
		if (P_1 != null)
		{
			vBoxContainer2.AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer2.AddChild(scrollContainer, forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer2;
	}

	private static PanelContainer Method16595_A(Color? P_0 = null, Color? P_1 = null)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(P_0 ?? Type1872_l.field15824_d, 16, 2, P_1 ?? Type1872_l.field15825_E);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 24f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = (Phone ? 12 : 14);
		styleBoxFlat.ContentMarginBottom = (Phone ? 14 : 16);
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		return obj;
	}

	private static PanelContainer Method16596_A(string P_0, Color P_1, Color P_2, Type1472_V.Kind P_3 = Type1472_V.Kind.Info)
	{
		PanelContainer panelContainer = Method16595_A(P_2, P_2);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_3,
			field14190_A = P_1,
			field14191_A = 26f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(P_0, Phone ? 23 : 22, P_1, true, HorizontalAlignment.Left);
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(200f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private static PanelContainer Method16597_A(string P_0, Color P_1, Color P_2, int P_3 = 20)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(P_2, 18);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 3f;
		styleBoxFlat.ContentMarginBottom = 5f;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		obj.AddChild(Type1419_p.Method14071_A(P_0, P_3, P_1, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		return obj;
	}

	private static (string Letter, string Word, Color Ink, Color Bg) Method16598_A(AbsenStatus P_0)
	{
		return P_0 switch
		{
			AbsenStatus.Telat => (Letter: "T", Word: Type870_c.Method6855_b("Telat"), Ink: field15933_a, Bg: Type1872_l.field15827_F), 
			AbsenStatus.Bolos => (Letter: "B", Word: Type870_c.Method6855_b("Bolos"), Ink: Type1872_l.field15829_G, Bg: Type1872_l.field15830_g), 
			AbsenStatus.Cuti => (Letter: "C", Word: Type870_c.Method6855_b("Cuti"), Ink: Type1872_l.field15819_B, Bg: field15932_A), 
			AbsenStatus.Kursus => (Letter: "K", Word: Type870_c.Method6855_b("Kursus"), Ink: Type1872_l.field15821_C, Bg: Type1872_l.field15825_E), 
			_ => (Letter: "H", Word: Type870_c.Method6855_b("Hadir"), Ink: Type1872_l.field15818_a, Bg: Type1872_l.field15831_H), 
		};
	}

	private static PanelContainer Method16599_A(AbsenStatus? P_0, float P_1)
	{
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			CustomMinimumSize = new Vector2(P_1, P_1),
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			SizeFlagsHorizontal = SizeFlags.ShrinkCenter
		};
		if (P_0.HasValue)
		{
			AbsenStatus valueOrDefault = P_0.GetValueOrDefault();
			var (text, _, value, color) = Method16598_A(valueOrDefault);
			panelContainer.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(color, 10));
			panelContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6861_a("absen", text), Mathf.RoundToInt(P_1 * 0.5f), value, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			panelContainer.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(Type1872_l.field15823_D, 10, 2, Type1872_l.field15825_E));
		}
		return panelContainer;
	}

	private static VBoxContainer Method16600_A(string P_0, float P_1)
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.CustomMinimumSize = new Vector2(P_1, 0f);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type1218_G.Method11627_A(P_0), 26, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
		label.ClipText = true;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		string text = Type1218_G.Method11628_a(P_0);
		if (!string.IsNullOrEmpty(text))
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(text), 17, Type1872_l.field15821_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		return vBoxContainer;
	}

	private Control Method16601_K()
	{
		GridContainer gridContainer = new GridContainer
		{
			Name = "MenuGrid",
			Columns = 2,
			MouseFilter = MouseFilterEnum.Ignore
		};
		gridContainer.AddThemeConstantOverride("h_separation", Phone ? 14 : 18);
		gridContainer.AddThemeConstantOverride("v_separation", Phone ? 14 : 18);
		List<PosPage> list = field15935_A.Where(Method16582_C).ToList();
		Vector2 vector = (Phone ? new Vector2(700f, (list.Count > 4) ? 176 : 230) : new Vector2(640f, 210f));
		foreach (PosPage item in list)
		{
			GridContainer gridContainer2 = gridContainer;
			PosPage posPage = item;
			gridContainer2.AddChild(Method16602_A(posPage, item switch
			{
				PosPage.Sales => Type1472_V.Kind.Coin, 
				PosPage.Attendance => Type1472_V.Kind.Person, 
				PosPage.Leave => Type1472_V.Kind.Calendar, 
				PosPage.Payroll => Type1472_V.Kind.Money, 
				_ => Type1472_V.Kind.Box, 
			}, vector), forceReadableName: false, InternalMode.Disabled);
		}
		CenterContainer centerContainer = new CenterContainer();
		centerContainer.Name = "MenuPage";
		centerContainer.MouseFilter = MouseFilterEnum.Ignore;
		centerContainer.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		return centerContainer;
	}

	private Control Method16602_A(PosPage P_0, Type1472_V.Kind P_1, Vector2 P_2)
	{
		Type1893_G type1893_G = new Type1893_G
		{
			Name = "Menu_" + P_0,
			Look = Type1893_G.Style.Quiet,
			field16328_A = "ui_tab"
		};
		type1893_G.CustomMinimumSize = P_2;
		type1893_G.Pressed += delegate
		{
			Method16589_c(P_0);
		};
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(24);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1872_l.field15823_D, 20);
		styleBoxFlat.SetContentMarginAll(18f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		panelContainer.AddChild(new Type1472_V
		{
			field14189_A = P_1,
			field14190_A = Type1872_l.field15819_B,
			field14191_A = 60f,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Method16581_b(P_0), 34, Type1872_l.field15820_b, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A("", 23, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		label.Name = "Note";
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.MaxLinesVisible = 2;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		label.CustomMinimumSize = new Vector2(120f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.ArrowRight,
			field14190_A = Type1872_l.field15822_c,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
		MarginContainer marginContainer = Type1419_p.Method14079_A(hBoxContainer, 30, 0, 26, 0);
		marginContainer.MouseFilter = MouseFilterEnum.Ignore;
		Type1419_p.Method14083_A(marginContainer);
		type1893_G.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		field15922_A[P_0] = type1893_G;
		field15923_A[P_0] = label;
		return type1893_G;
	}

	private void Method16603_a(Type1218_G P_0)
	{
		int num = (Smart ? P_0.Method12111_an().Count : 0);
		Method16703_A(PosPage.Stock, (num > 0) ? Type870_c.Method6859_A("{0} part menipis", num) : ((Smart && P_0.PosAnyMin) ? Type870_c.Method6855_b("Semua stok aman") : Type870_c.Method6855_b("Pesan part dari grosir")), (num > 0) ? new Color?(Type1872_l.field15826_e) : ((Color?)null));
		if (field15937_I)
		{
			Method16703_A(PosPage.Sales, P_0.Method12437_BJ());
		}
		if (!field15936_h)
		{
			return;
		}
		List<string> list = P_0.Method11626_A();
		List<string> list2 = new List<string>();
		bool flag = false;
		foreach (string item in list)
		{
			string text = Type1218_G.Method11627_A(item);
			int num2;
			switch (P_0.Method11640_A(item, out num2))
			{
			case AbsenNow.BelumDatang:
				list2.Add(Type870_c.Method6859_A("{0} belum datang", text));
				flag = true;
				break;
			case AbsenNow.DatangTelat:
				list2.Add(Type870_c.Method6859_A("{0} datang telat", text));
				break;
			case AbsenNow.Cuti:
				list2.Add(Type870_c.Method6859_A("{0} cuti hari ini", text));
				break;
			case AbsenNow.Kursus:
				list2.Add(Type870_c.Method6859_A("{0} kursus hari ini", text));
				break;
			}
		}
		Method16703_A(PosPage.Attendance, (list.Count == 0) ? Type870_c.Method6855_b("Belum ada karyawan") : ((list2.Count == 0) ? Type870_c.Method6855_b("Semua hadir") : string.Join(", ", list2)), flag ? new Color?(Type1872_l.field15829_G) : ((Color?)null));
		object obj;
		if (P_0.PendingLeave == null)
		{
			Type1213_E leaveTomorrow = P_0.LeaveTomorrow;
			if (leaveTomorrow == null)
			{
				string text2 = Method16604_B(P_0);
				obj = ((text2 != null) ? Type870_c.Method6859_A("Besok {0}", text2) : (P_0.Method11651_c().Any() ? Type870_c.Method6855_b("Besok semua masuk") : Type870_c.Method6855_b("Belum ada pengajuan")));
			}
			else
			{
				obj = Type870_c.Method6859_A("Besok {0} cuti", Type1218_G.Method11627_A(leaveTomorrow.Id));
			}
		}
		else
		{
			obj = Type870_c.Method6855_b("1 menunggu jawaban di toko");
		}
		Method16703_A(PosPage.Leave, (string)obj, (P_0.PendingLeave != null) ? new Color?(Type1872_l.field15826_e) : ((Color?)null));
		Method16703_A(PosPage.Payroll, Type870_c.Method6859_A("Minggu ini {0}", Type1077_y.Method10139_A(P_0.Method11664_b(Type1218_G.Method11662_a(P_0.State.Day)).Sum((Type1217_f type1217_f) => type1217_f.Total))));
	}

	private static string Method16604_B(Type1218_G P_0)
	{
		List<string> list = (from type1198_z in P_0.HiredTechs.Where(delegate(Type1198_z type1198_z)
			{
				Type1201_B type1201_B = P_0.Method12319_b(type1198_z);
				return type1201_B != null && type1201_B.Course != null && type1201_B.CourseDay == P_0.State.Day + 1;
			})
			select type1198_z.Name).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return Type870_c.Method6859_A("{0} ikut kursus", string.Join(Type870_c.Method6855_b(" dan "), list));
	}

	private void Method16605_A(VBoxContainer P_0, Type1218_G P_1)
	{
		field15926_A.Clear();
		long num = P_1.Method11665_C();
		object obj;
		if (num == 0L)
		{
			string troubleId = P_1.TroubleId;
			if (troubleId != null)
			{
				obj = (P_1.Method11635_D(troubleId) ? Type870_c.Method6859_A("Hari ini {0} belum datang. Mulai besok tidak ada lagi yang telat atau bolos tanpa kabar.", Type1218_G.Method11627_A(troubleId)) : Type870_c.Method6859_A("Hari ini {0} datang telat. Mulai besok tidak ada lagi yang telat atau bolos tanpa kabar.", Type1218_G.Method11627_A(troubleId)));
				goto IL_0060;
			}
		}
		obj = null;
		goto IL_0060;
		IL_0060:
		string text = (string)obj;
		AttendanceNote = ((num > 0) ? Type870_c.Method6859_A("7 hari terakhir kamu membayar {0} untuk jam yang tidak dikerjakan (telat dan bolos sebelum Absensi terpasang).", Type1077_y.Method10139_A(num)) : (text ?? Type870_c.Method6855_b("Sejak Absensi terpasang tidak ada lagi yang telat atau bolos tanpa kabar.")));
		P_0.AddChild((num > 0 || text != null) ? Method16596_A(AttendanceNote, field15933_a, Type1872_l.field15827_F, Type1472_V.Kind.Warning) : Method16596_A(AttendanceNote, Type1872_l.field15818_a, Type1872_l.field15831_H, Type1472_V.Kind.Check), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(Phone ? 16 : 20);
		hBoxContainer.Name = "Legend";
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("7 hari terakhir:"), 19, Type1872_l.field15821_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		AbsenStatus[] values = Enum.GetValues<AbsenStatus>();
		foreach (AbsenStatus absenStatus in values)
		{
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
			hBoxContainer2.AddChild(Method16599_A(absenStatus, 30f), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(Method16598_A(absenStatus).Word, 19, Type1872_l.field15821_C, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type1419_p.Method14079_A(hBoxContainer, 6, 0, 0, 0), forceReadableName: false, InternalMode.Disabled);
		List<string> list = P_1.Method11626_A();
		if (list.Count == 0)
		{
			PanelContainer panelContainer = Method16595_A();
			panelContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada karyawan."), 24, Type1872_l.field15821_C, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		int day = P_1.State.Day;
		float num2 = (Phone ? 50f : 46f);
		foreach (string field16242_A in list)
		{
			PanelContainer panelContainer2 = Method16595_A();
			panelContainer2.Name = "Staff_" + field16242_A;
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(20);
			hBoxContainer3.AddChild(Method16600_A(field16242_A, Phone ? 270f : 300f), forceReadableName: false, InternalMode.Disabled);
			int num3;
			(string, Color, Color) obj2 = P_1.Method11640_A(field16242_A, out num3) switch
			{
				AbsenNow.BelumDatang => (Type870_c.Method6855_b("Belum datang"), Type1872_l.field15829_G, Type1872_l.field15830_g), 
				AbsenNow.DatangTelat => (Type870_c.Method6859_A("Datang {0} · telat {1}", Type1077_y.Method10143_A(480f + (float)num3), Type1077_y.Method10144_a(num3)), field15933_a, Type1872_l.field15827_F), 
				AbsenNow.Cuti => (Type870_c.Method6855_b("Cuti"), Type1872_l.field15819_B, field15932_A), 
				AbsenNow.Kursus => (Type870_c.Method6855_b("Kursus"), Type1872_l.field15821_C, Type1872_l.field15825_E), 
				_ => (Type870_c.Method6855_b("Hadir"), Type1872_l.field15818_a, Type1872_l.field15831_H), 
			};
			string item = obj2.Item1;
			Color item2 = obj2.Item2;
			Color item3 = obj2.Item3;
			HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
			hBoxContainer4.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer4.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Hari ini"), 19, Type1872_l.field15821_C, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(Method16597_A(item, item2, item3, 21), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(6);
			hBoxContainer5.Name = "Trail";
			hBoxContainer5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			StringBuilder stringBuilder = new StringBuilder();
			int field16244_A;
			for (field16244_A = day - 7; field16244_A < day; field16244_A++)
			{
				VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
				vBoxContainer.CustomMinimumSize = new Vector2(num2, 0f);
				if (field16244_A < 1)
				{
					stringBuilder.Append(' ');
					hBoxContainer5.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
					continue;
				}
				Type1211_D type1211_D = P_1.AbsenLog.FirstOrDefault((Type1212_d type1212_d) => type1212_d.Day == field16244_A)?.Rows?.FirstOrDefault((Type1211_D type1211_D2) => type1211_D2?.Id == field16242_A);
				AbsenStatus? absenStatus2 = ((type1211_D == null) ? ((AbsenStatus?)null) : new AbsenStatus?((AbsenStatus)Math.Clamp(type1211_D.Status, 0, 4)));
				object value;
				if (absenStatus2.HasValue)
				{
					AbsenStatus valueOrDefault = absenStatus2.GetValueOrDefault();
					value = Method16598_A(valueOrDefault).Letter;
				}
				else
				{
					value = ".";
				}
				stringBuilder.Append((string?)value);
				vBoxContainer.AddChild(Method16599_A(absenStatus2, num2), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6861_a("hari", field15934_A[(field16244_A - 1) % 7]), 16, Type1872_l.field15821_C, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer5.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer3.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
			panelContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
			field15926_A.Add(new Type1900_m
			{
				field16371_A = field16242_A,
				field16372_A = panelContainer2,
				field16373_a = stringBuilder.ToString()
			});
		}
	}

	private void Method16606_a(VBoxContainer P_0, Type1218_G P_1)
	{
		field15927_a.Clear();
		string text = Type870_c.Method6855_b(Type1207_C.Method11551_A(P_1.State.Day + 1));
		string text2 = Method16604_B(P_1);
		Type1213_E leaveTomorrow = P_1.LeaveTomorrow;
		if (leaveTomorrow != null)
		{
			LeaveTomorrowText = ((text2 != null) ? Type870_c.Method6859_A("Besok ({0}): {1} cuti, tidak digaji. {2}.", text, Type1218_G.Method11627_A(leaveTomorrow.Id), text2) : Type870_c.Method6859_A("Besok ({0}): {1} cuti, tidak digaji.", text, Type1218_G.Method11627_A(leaveTomorrow.Id)));
			P_0.AddChild(Method16596_A(LeaveTomorrowText, Type1872_l.field15819_B, field15932_A, Type1472_V.Kind.Calendar), forceReadableName: false, InternalMode.Disabled);
		}
		else if (P_1.PendingLeave != null && text2 == null)
		{
			LeaveTomorrowText = "";
		}
		else
		{
			LeaveTomorrowText = ((text2 != null) ? Type870_c.Method6859_A("Besok ({0}): {1}.", text, text2) : Type870_c.Method6855_b("Besok semua masuk."));
			P_0.AddChild(Method16596_A(LeaveTomorrowText, Type1872_l.field15818_a, Type1872_l.field15831_H, (text2 != null) ? Type1472_V.Kind.Calendar : Type1472_V.Kind.Check), forceReadableName: false, InternalMode.Disabled);
		}
		Type1213_E pendingLeave = P_1.PendingLeave;
		LeavePendingText = ((pendingLeave != null) ? Type870_c.Method6859_A("{0} menunggu jawabanmu: kartunya ada di toko.", Type1218_G.Method11627_A(pendingLeave.Id)) : "");
		if (LeavePendingText.Length > 0)
		{
			P_0.AddChild(Method16596_A(LeavePendingText, field15933_a, Type1872_l.field15827_F, Type1472_V.Kind.Bell), forceReadableName: false, InternalMode.Disabled);
		}
		List<Type1213_E> list = P_1.Method11651_c().ToList();
		PanelContainer panelContainer = Method16595_A();
		panelContainer.Name = "History";
		LeaveEmptyText = "";
		if (list.Count == 0)
		{
			LeaveEmptyText = Type870_c.Method6855_b("Belum ada pengajuan. Karyawan mengajukan cuti sehari sebelumnya, sekitar jam 15:00, dan kamu menjawabnya di kartu yang muncul di toko.");
			Label label = Type1419_p.Method14071_A(LeaveEmptyText, 23, Type1872_l.field15821_C, false, HorizontalAlignment.Center);
			label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
			label.CustomMinimumSize = new Vector2(200f, Phone ? 150 : 180);
			panelContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		float num = (Phone ? 210f : 230f);
		float num2 = (Phone ? 150f : 170f);
		float num3 = (Phone ? 280f : 300f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.CustomMinimumSize = new Vector2(0f, 38f);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Diajukan"), num, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Karyawan"), num2, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label2 = Method16526_A(Type870_c.Method6855_b("Alasan"), 0f, HorizontalAlignment.Left);
		label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Jawaban"), num3, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		foreach (Type1213_E item4 in list)
		{
			vBoxContainer.AddChild(new ColorRect
			{
				Color = Type1872_l.field15825_E,
				CustomMinimumSize = new Vector2(0f, 2f),
				MouseFilter = MouseFilterEnum.Ignore
			}, forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(18);
			hBoxContainer2.CustomMinimumSize = new Vector2(0f, Phone ? 60 : 58);
			Label label3 = Type1419_p.Method14071_A(Type870_c.Method6859_A("Hari {0} · {1}", item4.AskDay, Type870_c.Method6855_b(Type1207_C.Method11551_A(item4.AskDay))), 21, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
			label3.CustomMinimumSize = new Vector2(num, 0f);
			hBoxContainer2.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			Label label4 = Type1419_p.Method14071_A(Type1218_G.Method11627_A(item4.Id), 22, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
			label4.CustomMinimumSize = new Vector2(num2, 0f);
			label4.ClipText = true;
			hBoxContainer2.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
			string text3 = Type870_c.Method6855_b(Type1218_G.field12238_A[Math.Clamp(item4.Reason, 0, Type1218_G.field12238_A.Length - 1)]);
			Label label5 = Type1419_p.Method14071_A(char.ToUpperInvariant(text3[0]) + text3.Substring(1), 21, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
			label5.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label5.ClipText = true;
			label5.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer2.AddChild(label5, forceReadableName: false, InternalMode.Disabled);
			(string, Color, Color) obj = item4.Choice switch
			{
				0 => (Type870_c.Method6859_A("Disetujui · cuti hari {0}", item4.AskDay + 1), Type1872_l.field15818_a, Type1872_l.field15831_H), 
				1 => (Type870_c.Method6855_b("Ditolak"), Type1872_l.field15829_G, Type1872_l.field15830_g), 
				2 => (Type870_c.Method6855_b("Tidak dijawab"), Type1872_l.field15821_C, Type1872_l.field15825_E), 
				_ => (Type870_c.Method6855_b("Menunggu"), field15933_a, Type1872_l.field15827_F), 
			};
			string item = obj.Item1;
			Color item2 = obj.Item2;
			Color item3 = obj.Item3;
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(0);
			hBoxContainer3.CustomMinimumSize = new Vector2(num3, 0f);
			hBoxContainer3.AddChild(Method16597_A(item, item2, item3), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			field15927_a.Add(new Type1900_m
			{
				field16371_A = item4.Id,
				field16372_A = hBoxContainer2,
				field16373_a = item4.AskDay.ToString()
			});
		}
		P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
	}

	private Control Method16607_k()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.Name = "Weeks";
		hBoxContainer.CustomMinimumSize = new Vector2(0f, Phone ? 60 : 46);
		WeekThis = new Type1893_G
		{
			Name = "WeekThis",
			Text = Type870_c.Method6855_b("Minggu ini"),
			Look = Type1893_G.Style.ChipOn,
			FontSize = 22,
			field16328_A = "ui_tab"
		};
		WeekThis.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		WeekThis.Pressed += delegate
		{
			Method16608_D(false);
		};
		hBoxContainer.AddChild(WeekThis, forceReadableName: false, InternalMode.Disabled);
		WeekLast = new Type1893_G
		{
			Name = "WeekLast",
			Text = Type870_c.Method6855_b("Minggu lalu"),
			Look = Type1893_G.Style.Chip,
			FontSize = 22,
			field16328_A = "ui_tab"
		};
		WeekLast.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		WeekLast.Pressed += delegate
		{
			Method16608_D(true);
		};
		hBoxContainer.AddChild(WeekLast, forceReadableName: false, InternalMode.Disabled);
		field15929_g = Type1419_p.Method14071_A("", Phone ? 21 : 21, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		field15929_g.Name = "Range";
		field15929_g.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(Type1419_p.Method14080_A(6f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(field15929_g, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	public void Method16608_D(bool P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && MenuButton != null)
		{
			int num = Type1218_G.Method11662_a(sim.State.Day);
			PayrollWeek = ((P_0 && num > 0) ? (num - 1) : num);
			if (field15924_A.TryGetValue(PosPage.Payroll, out var value))
			{
				value.ScrollVertical = 0;
			}
			if (Page == PosPage.Payroll)
			{
				Method16593_j();
			}
		}
	}

	private void Method16609_B(VBoxContainer P_0, Type1218_G P_1)
	{
		field15928_B.Clear();
		int num = Type1218_G.Method11662_a(P_1.State.Day);
		if (PayrollWeek != num && (PayrollWeek != num - 1 || num == 0))
		{
			PayrollWeek = num;
		}
		bool flag = PayrollWeek != num;
		WeekThis.Look = (flag ? Type1893_G.Style.Chip : Type1893_G.Style.ChipOn);
		WeekLast.Look = (flag ? Type1893_G.Style.ChipOn : Type1893_G.Style.Chip);
		WeekLast.Method16843_A(num > 0);
		WeekLast.TooltipText = ((num > 0) ? "" : Type870_c.Method6855_b("Toko baru buka minggu ini"));
		int num2 = Type1218_G.Method11663_B(PayrollWeek);
		PayrollRangeText = Type870_c.Method6859_A("Hari {0}-{1} · Senin-Minggu", num2, num2 + 6);
		field15929_g.Text = PayrollRangeText;
		List<Type1217_f> list = P_1.Method11664_b(PayrollWeek);
		PayrollEmptyText = "";
		PayrollTotalText = "";
		string text = Type870_c.Method6855_b("Gaji dibayar otomatis setiap toko tutup. Dengan Absensi, hari cuti yang disetujui tidak dibayar.");
		if (list.Count == 0)
		{
			PayrollEmptyText = (flag ? Type870_c.Method6855_b("Tidak ada catatan gaji minggu lalu.") : Type870_c.Method6855_b("Belum ada hari yang ditutup minggu ini."));
			PanelContainer panelContainer = Method16595_A();
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
			vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
			vBoxContainer.CustomMinimumSize = new Vector2(0f, Phone ? 170 : 200);
			vBoxContainer.AddChild(Type1419_p.Method14071_A(PayrollEmptyText, 26, Type1872_l.field15820_b, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A(text, 21, Type1872_l.field15821_C, false, HorizontalAlignment.Center);
			label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
			label.CustomMinimumSize = new Vector2(200f, 0f);
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		float num3 = (Phone ? 160f : 170f);
		foreach (Type1217_f item in list)
		{
			PanelContainer panelContainer2 = Method16595_A();
			panelContainer2.Name = "Slip_" + item.field12223_A;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(20);
			hBoxContainer.AddChild(Method16600_A(item.field12223_A, Phone ? 250f : 290f), forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(6);
			vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			HFlowContainer hFlowContainer = new HFlowContainer
			{
				MouseFilter = MouseFilterEnum.Ignore
			};
			hFlowContainer.AddThemeConstantOverride("h_separation", 8);
			hFlowContainer.AddThemeConstantOverride("v_separation", 6);
			hFlowContainer.AddChild(Method16597_A(Type870_c.Method6859_A("Hadir {0} hari", item.field12226_A), Type1872_l.field15818_a, Type1872_l.field15831_H, 19), forceReadableName: false, InternalMode.Disabled);
			if (item.field12227_a > 0)
			{
				hFlowContainer.AddChild(Method16597_A(Type870_c.Method6859_A("Telat {0} hari", item.field12227_a), field15933_a, Type1872_l.field15827_F, 19), forceReadableName: false, InternalMode.Disabled);
			}
			if (item.field12229_b > 0)
			{
				hFlowContainer.AddChild(Method16597_A(Type870_c.Method6859_A("Cuti {0} hari", item.field12229_b), Type1872_l.field15819_B, field15932_A, 19), forceReadableName: false, InternalMode.Disabled);
			}
			if (item.field12228_B > 0)
			{
				hFlowContainer.AddChild(Method16597_A(Type870_c.Method6859_A("Bolos {0} hari", item.field12228_B), Type1872_l.field15829_G, Type1872_l.field15830_g, 19), forceReadableName: false, InternalMode.Disabled);
			}
			if (item.field12230_C > 0)
			{
				hFlowContainer.AddChild(Method16597_A(Type870_c.Method6859_A("Kursus {0} hari", item.field12230_C), Type1872_l.field15821_C, Type1872_l.field15825_E, 19), forceReadableName: false, InternalMode.Disabled);
			}
			if (item.field12232_D > 0)
			{
				hFlowContainer.AddChild(Method16597_A(Type870_c.Method6859_A("Lembur {0} jam", item.field12232_D), Type1872_l.field15820_b, Type1872_l.field15823_D, 19), forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer2.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
			if (item.field12235_B > 0)
			{
				Label label2 = Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} di antaranya untuk jam yang tidak dikerjakan", Type1077_y.Method10139_A(item.field12235_B)), 19, Type1872_l.field15829_G, true, HorizontalAlignment.Left);
				label2.Name = "Lost";
				label2.AutowrapMode = TextServer.AutowrapMode.WordSmart;
				label2.CustomMinimumSize = new Vector2(160f, 0f);
				vBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Method16610_A(Type870_c.Method6855_b("Gaji"), Type1077_y.Method10139_A(item.field12233_A), num3, false), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Method16610_A(Type870_c.Method6855_b("Lembur"), (item.field12234_a > 0) ? Type1077_y.Method10139_A(item.field12234_a) : "—", num3, false), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Method16610_A(Type870_c.Method6855_b("Total"), Type1077_y.Method10139_A(item.Total), num3 + 10f, true), forceReadableName: false, InternalMode.Disabled);
			panelContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
			field15928_B.Add(new Type1900_m
			{
				field16371_A = item.field12223_A,
				field16372_A = panelContainer2
			});
		}
		PayrollTotalText = Type1077_y.Method10139_A(list.Sum((Type1217_f type1217_f) => type1217_f.Total));
		PanelContainer panelContainer3 = Method16595_A(Type1872_l.field15823_D, Type1872_l.field15825_E);
		panelContainer3.Name = "Total";
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		Label label3 = Type1419_p.Method14071_A(text, 20, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		label3.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label3.CustomMinimumSize = new Vector2(200f, 0f);
		hBoxContainer2.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Total semua slip"), 22, Type1872_l.field15821_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label4 = Type1419_p.Method14071_A(PayrollTotalText, 32, Type1872_l.field15820_b, false, HorizontalAlignment.Right, true);
		label4.CustomMinimumSize = new Vector2(num3 + 40f, 0f);
		hBoxContainer2.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		panelContainer3.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(panelContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	private static Control Method16610_A(string P_0, string P_1, float P_2, bool P_3)
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.CustomMinimumSize = new Vector2(P_2, 0f);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_0.ToUpperInvariant(), 16, Type1872_l.field15821_C, true, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, P_3 ? 28 : 24, Type1872_l.field15820_b, !P_3, HorizontalAlignment.Right, P_3), forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private void Method16619_a(VBoxContainer P_0)
	{
		if (MenuButton != null)
		{
			field15941_B = Type1419_p.Method14078_a(0);
			field15941_B.Name = "Tour";
			field15941_B.Visible = false;
			P_0.AddChild(field15941_B, forceReadableName: false, InternalMode.Disabled);
			field15938_i = !CounterMode && Type1678_c.Pending;
			if (field15938_i)
			{
				Type1678_c.Method15477_B();
			}
			field15939_J = !CounterMode && Type2161_B.Pending;
			if (field15939_J)
			{
				Type2161_B.Method18383_C();
			}
		}
	}

	private void Method16620_L()
	{
		field15940_j = CounterMode && !field15951_k && field15941_B != null && PacksShown && field15952_A != null && Type2161_B.DataPending;
		if (field15938_i || field15939_J || field15940_j)
		{
			field15944_A = new Type1688_B
			{
				Label = Type1963_P.Click,
				field15130_A = () => Shown && base.AcceptsKeys && (TourStep != Type1678_c.Step.None || TrxStep != Type2161_B.Step.None) && Time.GetTicksMsec() - field15899_A >= 320,
				field15131_A = Method16621_l,
				field15132_A = (Rect2 P_0) => (!TourOnMenu) ? Vector2.Up : Vector2.Right
			};
			field15943_a = new Type295_x(field15944_A)
			{
				Name = "TourPointer"
			};
			AddChild(field15943_a, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private Rect2? Method16621_l()
	{
		Rect2? rect = Type1688_B.Method15547_A(TourTarget);
		if (rect.HasValue)
		{
			Rect2 valueOrDefault = rect.GetValueOrDefault();
			bool tourOnMenu = TourOnMenu;
			field15944_A.Label = (tourOnMenu ? Type1963_P.Click : "");
			if (TourStep == Type1678_c.Step.None && TrxStep == Type2161_B.Step.Data)
			{
				field15944_A.FrameOnly = true;
				return valueOrDefault;
			}
			float num = Type1688_B.Method15547_A(TourStrip)?.End.Y ?? Type1688_B.Method15547_A(field15902_C)?.End.Y ?? 0f;
			field15944_A.FrameOnly = !tourOnMenu && valueOrDefault.Position.Y - num < 104f;
			return valueOrDefault;
		}
		return null;
	}

	private void Method16622_M()
	{
		if (TrxStep == Type2161_B.Step.Data)
		{
			Type2161_B.Method18379_B();
		}
	}

	private void Method16623_m()
	{
		if (field15941_B == null)
		{
			return;
		}
		string text = null;
		bool flag = false;
		bool flag2 = false;
		Type1678_c.Step tourStep = Type1678_c.Step.None;
		Type2161_B.Step step = Type2161_B.Step.None;
		if (!base.IsClosing)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && field15895_A == null)
			{
				if (CounterMode)
				{
					if (field15940_j && !field15950_K && Type2161_B.DataPending && (field15945_D = Type2161_B.Method18378_A(sim, field15952_A)) >= 0)
					{
						step = Type2161_B.Step.Data;
						text = Type2161_B.Method18385_A(sim, field15952_A, field15945_D);
						flag2 = true;
					}
				}
				else
				{
					string outro = Type1678_c.Outro;
					if (outro != null)
					{
						if (Page == PosPage.Attendance)
						{
							text = outro;
							flag = true;
						}
						else
						{
							Type1678_c.Method15486_c();
						}
					}
					else if (field15938_i && Type1678_c.Pending)
					{
						switch (Page)
						{
						case PosPage.Stock:
							tourStep = Type1678_c.Step.Menu;
							text = Type1678_c.MenuText;
							break;
						case PosPage.Menu:
							tourStep = Type1678_c.Step.Page;
							text = Type1678_c.PageText;
							break;
						case PosPage.Attendance:
							Type1678_c.Method15484_b();
							text = Type1678_c.Outro;
							flag = text != null;
							break;
						}
					}
				}
				if (!CounterMode && text == null && (!field15938_i || !Type1678_c.Pending))
				{
					string outro2 = Type2161_B.Outro;
					if (outro2 != null)
					{
						if (Page == PosPage.Sales)
						{
							text = outro2;
							flag = true;
							flag2 = true;
						}
						else
						{
							Type2161_B.Method18392_d();
						}
					}
					else if (field15939_J && Type2161_B.Pending)
					{
						switch (Page)
						{
						case PosPage.Stock:
							step = Type2161_B.Step.Menu;
							text = Type2161_B.Method18386_B(sim);
							break;
						case PosPage.Menu:
							step = Type2161_B.Step.Page;
							text = Type2161_B.Method18387_b(sim);
							break;
						case PosPage.Sales:
							Type2161_B.Method18390_c();
							text = Type2161_B.Outro;
							flag = text != null;
							break;
						}
						flag2 = text != null;
					}
				}
			}
		}
		TourStep = tourStep;
		TrxStep = step;
		if (field15942_a != null && (text == null || field15942_a.Text != text))
		{
			field15941_B.RemoveChild(field15942_a);
			field15942_a.QueueFree();
			field15942_a = null;
		}
		if (field15941_B.Visible != (text != null))
		{
			field15941_B.Visible = text != null;
		}
		if (text == null || field15942_a != null)
		{
			return;
		}
		field15942_a = new Type1689_d(text, flag, 600f);
		if (!flag2)
		{
			field15942_a.A(Type1678_c.Method15485_C);
			field15942_a.B(Type1678_c.Method15486_c);
		}
		else
		{
			if (step == Type2161_B.Step.Data)
			{
				field15942_a.A(Type2161_B.Method18380_b);
			}
			else
			{
				field15942_a.A(Type2161_B.Method18391_D);
			}
			field15942_a.B(Type2161_B.Method18392_d);
		}
		field15941_B.AddChild(field15942_a, forceReadableName: false, InternalMode.Disabled);
	}

	public Type1893_G Method16639_B(int P_0)
	{
		if (P_0 < 0 || P_0 >= field15953_A.Length)
		{
			return null;
		}
		return field15953_A[P_0];
	}

	public string Method16641_b(int P_0)
	{
		Type1893_G type1893_G = Method16639_B(P_0);
		if (type1893_G == null)
		{
			return "";
		}
		return string.Join(" | ", from label in type1893_G.Method10164_A<Label>()
			where label.IsVisibleInTree() && label.Text.Length > 0
			select label.Text);
	}

	public bool Method16642_C(int P_0)
	{
		if (P_0 >= 0 && P_0 < field15955_A.Length)
		{
			return field15955_A[P_0]?.Visible ?? false;
		}
		return false;
	}

	public string Method16643_c(int P_0)
	{
		if (P_0 >= 0 && P_0 < field15954_A.Length)
		{
			Label label = field15954_A[P_0];
			if (label != null && label.Visible)
			{
				return label.Text;
			}
		}
		return "";
	}

	private void Method16650_N()
	{
		if (!field15950_K)
		{
			Type841_x.Sim?.Method12226_p(field15949_A);
		}
	}

	private Control Method16651_n()
	{
		if (CounterMode)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null)
			{
				Type1279_k type1279_k = field15949_A;
				A(Method16650_N);
				bool flag = type1279_k.Purpose == VisitPurpose.DataBuyer;
				Type1343_J[] array;
				string text;
				bool flag2;
				if (flag)
				{
					DataSale = sim.Method12452_S(type1279_k);
					Type1334_e dataSale = DataSale;
					if (dataSale == null || !dataSale.field13113_a || dataSale.field13114_A == null)
					{
						field15951_k = true;
						return null;
					}
					field15952_A = DataSale.field13110_A;
					array = DataSale.field13114_A;
					text = DataSale.field13111_A;
					flag2 = DataSale.field13112_A;
				}
				else
				{
					Checkout = sim.Method12227_Q(type1279_k);
					Type1283_M checkout = Checkout;
					if (checkout == null || !checkout.field12763_d || !checkout.field12762_D)
					{
						field15951_k = true;
						return null;
					}
					array = (Checkout.field12766_F ? Checkout.field12769_A : null);
					field15952_A = ((array != null) ? Checkout.field12767_A : null);
					text = ((array != null) ? Checkout.field12768_a : (Checkout.field12757_A ?? ""));
					flag2 = Checkout.field12764_E;
				}
				PanelContainer panelContainer = Method16595_A();
				panelContainer.Name = "Bill";
				panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
				panelContainer.SizeFlagsVertical = SizeFlags.ShrinkBegin;
				panelContainer.CustomMinimumSize = new Vector2(Phone ? 540 : 600, 0f);
				field15961_d = panelContainer;
				VBoxContainer vBoxContainer = Type1419_p.Method14078_a(Phone ? 8 : 12);
				panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
				HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
				VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
				vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				vBoxContainer2.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b("PEMBELI PAKET DATA") : Type870_c.Method6855_b("MENGAMBIL SERVISAN"), 16, Type1872_l.field15821_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				Label label = Type1419_p.Method14071_A(type1279_k.Name, 34, Type1872_l.field15820_b, false, HorizontalAlignment.Left, true);
				label.ClipText = true;
				label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
				vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
				if (!flag)
				{
					hBoxContainer.AddChild(Method16597_A(Type870_c.Method6859_A("NOTA {0}", Type1077_y.Method10145_A(Checkout.field12753_A.No)), Type1872_l.field15820_b, Type1872_l.field15823_D, 21), forceReadableName: false, InternalMode.Disabled);
				}
				vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
				if (flag)
				{
					vBoxContainer.AddChild(Method16652_A(Type870_c.Method6855_b("Operator"), field15952_A.Def.Name, new Color(field15952_A.Def.Color)), forceReadableName: false, InternalMode.Disabled);
					vBoxContainer.AddChild(Method16652_A(Type870_c.Method6855_b("Keperluan"), Type870_c.Method6855_b("Isi paket data")), forceReadableName: false, InternalMode.Disabled);
				}
				else
				{
					Type863_A field12753_A = Checkout.field12753_A;
					HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
					hBoxContainer2.Name = "Item";
					hBoxContainer2.AddChild(new Type2058_S(field12753_A.Device, Phone ? 88 : 84, true)
					{
						Name = "DeviceIcon",
						SizeFlagsVertical = SizeFlags.ShrinkCenter
					}, forceReadableName: false, InternalMode.Disabled);
					VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(Phone ? 4 : 6);
					vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
					vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
					vBoxContainer3.AddChild(Method16652_A(Type870_c.Method6855_b("Barang"), (field12753_A.Device != null) ? Type870_c.Method6855_b(field12753_A.Device.Name) : "-"), forceReadableName: false, InternalMode.Disabled);
					vBoxContainer3.AddChild(Method16652_A(Type870_c.Method6855_b("Kerusakan"), (field12753_A.Fault != null) ? Type870_c.Method6855_b(field12753_A.Fault.Name) : "-"), forceReadableName: false, InternalMode.Disabled);
					hBoxContainer2.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
					vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
					HFlowContainer hFlowContainer = new HFlowContainer
					{
						Name = "Chips",
						MouseFilter = MouseFilterEnum.Ignore
					};
					hFlowContainer.AddThemeConstantOverride("h_separation", 8);
					hFlowContainer.AddThemeConstantOverride("v_separation", 6);
					bool flag3 = field12753_A.Quality >= 0.5f;
					hFlowContainer.AddChild(Method16597_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(field12753_A.Quality)), flag3 ? Type1872_l.field15818_a : field15933_a, flag3 ? Type1872_l.field15831_H : Type1872_l.field15827_F, 19), forceReadableName: false, InternalMode.Disabled);
					hFlowContainer.AddChild(Method16597_A(Type870_c.Method6855_b(Type1207_C.Method11549_A(field12753_A.Tier)), Type1872_l.field15821_C, Type1872_l.field15825_E, 19), forceReadableName: false, InternalMode.Disabled);
					if (Checkout.field12758_b)
					{
						hFlowContainer.AddChild(Method16597_A(Type870_c.Method6855_b("KILAT"), field15933_a, Type1872_l.field15827_F, 19), forceReadableName: false, InternalMode.Disabled);
					}
					if (Checkout.field12756_B)
					{
						hFlowContainer.AddChild(Method16597_A(Type870_c.Method6855_b("TERLAMBAT"), Type1872_l.field15829_G, Type1872_l.field15830_g, 19), forceReadableName: false, InternalMode.Disabled);
					}
					vBoxContainer.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
					Type1316_w pc = field12753_A.Pc;
					string text2 = ((pc != null && !pc.Own) ? Type870_c.Method6859_A("Jasa {0} + komponen {1}, uang muka {2}.", Type1077_y.Method10139_A(pc.Fee), Type1077_y.Method10139_A(pc.Billed), Type1077_y.Method10139_A(pc.Deposit)) : ((Checkout.field12758_b && Checkout.field12756_B) ? Type870_c.Method6855_b("Tenggat kilat terlewat: dibayar separuh.") : null));
					if (text2 != null)
					{
						Label label2 = Type1419_p.Method14071_A(text2, 19, (Checkout.field12758_b && Checkout.field12756_B && field12753_A.Pc == null) ? Type1872_l.field15829_G : Type1872_l.field15821_C, true, HorizontalAlignment.Left);
						label2.Name = "Extra";
						label2.AutowrapMode = TextServer.AutowrapMode.WordSmart;
						label2.CustomMinimumSize = new Vector2(200f, 0f);
						vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
					}
					vBoxContainer.AddChild(new ColorRect
					{
						Color = Type1872_l.field15825_E,
						CustomMinimumSize = new Vector2(0f, 2f),
						MouseFilter = MouseFilterEnum.Ignore
					}, forceReadableName: false, InternalMode.Disabled);
					HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
					Label label3 = Type1419_p.Method14071_A(Type870_c.Method6855_b("Total"), 26, Type1872_l.field15821_C, true, HorizontalAlignment.Left);
					label3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
					label3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
					hBoxContainer3.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
					field15959_I = Type1419_p.Method14071_A(Type1077_y.Method10139_A(Checkout.field12761_A), Phone ? 42 : 46, Type1872_l.field15820_b, false, HorizontalAlignment.Right, true);
					field15959_I.Name = "Total";
					hBoxContainer3.AddChild(field15959_I, forceReadableName: false, InternalMode.Disabled);
					vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
				}
				HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(12);
				Label label4 = Type1419_p.Method14071_A(Type870_c.Method6855_b("Dibayar dengan"), 22, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
				label4.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				label4.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				hBoxContainer4.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
				field15962_E = (flag2 ? Method16597_A("QRIS", Type1872_l.field15819_B, field15932_A, 24) : Method16597_A(Type870_c.Method6855_b("Tunai"), Type1872_l.field15818_a, Type1872_l.field15831_H, 24));
				field15962_E.Name = "Method";
				hBoxContainer4.AddChild(field15962_E, forceReadableName: false, InternalMode.Disabled);
				vBoxContainer.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
				PanelContainer panelContainer2 = Method16595_A();
				panelContainer2.Name = "Action";
				panelContainer2.SizeFlagsVertical = SizeFlags.ShrinkBegin;
				if (!Phone)
				{
					panelContainer2.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
					panelContainer2.CustomMinimumSize = new Vector2(820f, 0f);
				}
				VBoxContainer vBoxContainer4 = Type1419_p.Method14078_a(Phone ? 10 : 14);
				panelContainer2.AddChild(vBoxContainer4, forceReadableName: false, InternalMode.Disabled);
				PanelContainer panelContainer3 = new PanelContainer
				{
					Name = "Says",
					MouseFilter = MouseFilterEnum.Ignore
				};
				StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1872_l.field15823_D);
				float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 20f);
				styleBoxFlat.ContentMarginLeft = contentMarginLeft;
				styleBoxFlat.ContentMarginTop = 10f;
				styleBoxFlat.ContentMarginBottom = 12f;
				panelContainer3.AddThemeStyleboxOverride("panel", styleBoxFlat);
				VBoxContainer vBoxContainer5 = Type1419_p.Method14078_a(2);
				vBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} berkata:", type1279_k.NameText), 17, Type1872_l.field15821_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				field15960_i = Type1419_p.Method14071_A(text, Phone ? 25 : 26, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
				field15960_i.Name = "Line";
				field15960_i.AutowrapMode = TextServer.AutowrapMode.WordSmart;
				field15960_i.CustomMinimumSize = new Vector2(200f, 0f);
				vBoxContainer5.AddChild(field15960_i, forceReadableName: false, InternalMode.Disabled);
				panelContainer3.AddChild(vBoxContainer5, forceReadableName: false, InternalMode.Disabled);
				vBoxContainer4.AddChild(panelContainer3, forceReadableName: false, InternalMode.Disabled);
				if (array != null)
				{
					HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(12);
					hBoxContainer5.AddChild(Method16597_A(field15952_A.Def.Name, Type1872_l.field15824_d, new Color(field15952_A.Def.Color), 21), forceReadableName: false, InternalMode.Disabled);
					Label label5 = Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b("Pilih paket yang ia butuhkan") : Type870_c.Method6855_b("Tawarkan paket, atau terima pembayarannya saja"), 20, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
					label5.SizeFlagsHorizontal = SizeFlags.ExpandFill;
					label5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
					label5.ClipText = true;
					label5.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
					hBoxContainer5.AddChild(label5, forceReadableName: false, InternalMode.Disabled);
					field15957_H = Type1419_p.Method14071_A("", 20, Type1872_l.field15821_C, true, HorizontalAlignment.Left);
					field15957_H.Name = "Saldo";
					field15957_H.SizeFlagsVertical = SizeFlags.ShrinkCenter;
					hBoxContainer5.AddChild(field15957_H, forceReadableName: false, InternalMode.Disabled);
					vBoxContainer4.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
					HBoxContainer hBoxContainer6 = Type1419_p.Method14077_A(Phone ? 10 : 12);
					hBoxContainer6.Name = "Packs";
					field15963_e = hBoxContainer6;
					Type1343_J[] array2 = array;
					foreach (Type1343_J type1343_J in array2)
					{
						hBoxContainer6.AddChild(Method16653_A(type1343_J, flag), forceReadableName: false, InternalMode.Disabled);
					}
					vBoxContainer4.AddChild(hBoxContainer6, forceReadableName: false, InternalMode.Disabled);
					field15958_h = Type1419_p.Method14071_A(Type870_c.Method6855_b("Saldo kurang untuk paket yang redup. Saldo diisi di Stok Part."), 19, Type1872_l.field15829_G, true, HorizontalAlignment.Left);
					field15958_h.Name = "SaldoHint";
					field15958_h.Visible = false;
					vBoxContainer4.AddChild(field15958_h, forceReadableName: false, InternalMode.Disabled);
				}
				if (flag)
				{
					DeclineButton = new Type1893_G
					{
						Name = "DeclineButton",
						Text = Type870_c.Method6855_b("Tidak Jadi"),
						Look = Type1893_G.Style.Quiet,
						FontSize = 26,
						field16328_A = "ui_tab"
					};
					DeclineButton.CustomMinimumSize = new Vector2(0f, Phone ? 76 : 68);
					DeclineButton.TooltipText = Type870_c.Method6855_b("Ia pulang tanpa paket");
					DeclineButton.Pressed += delegate
					{
						Method16656_D(-1);
					};
					vBoxContainer4.AddChild(DeclineButton, forceReadableName: false, InternalMode.Disabled);
				}
				else
				{
					AcceptButton = new Type1893_G
					{
						Name = "AcceptButton",
						Text = ((array != null) ? Type870_c.Method6859_A("Terima {0} tanpa paket", Type1077_y.Method10139_A(Checkout.field12761_A)) : Type870_c.Method6859_A("Terima {0}", Type1077_y.Method10139_A(Checkout.field12761_A))),
						Look = ((array != null) ? Type1893_G.Style.Quiet : Type1893_G.Style.Primary),
						FontSize = ((array != null) ? 26 : 32),
						field16328_A = ""
					};
					AcceptButton.CustomMinimumSize = new Vector2(0f, (array == null) ? (Phone ? 104 : 96) : (Phone ? 76 : 68));
					AcceptButton.TooltipText = ((array != null) ? Type870_c.Method6855_b("Terima pembayaran servisnya saja") : Type870_c.Method6855_b("Terima pembayaran [Enter]"));
					AcceptButton.Pressed += delegate
					{
						Method16656_D(-1);
					};
					vBoxContainer4.AddChild(AcceptButton, forceReadableName: false, InternalMode.Disabled);
				}
				HBoxContainer hBoxContainer7 = Type1419_p.Method14077_A(Phone ? 14 : 20);
				hBoxContainer7.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
				if (Phone)
				{
					panelContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				}
				hBoxContainer7.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
				Control control;
				if (Phone)
				{
					hBoxContainer7.SizeFlagsVertical = SizeFlags.ShrinkBegin;
					VBoxContainer vBoxContainer6 = Type1419_p.Method14078_a(0);
					vBoxContainer6.AddChild(hBoxContainer7, forceReadableName: false, InternalMode.Disabled);
					control = vBoxContainer6;
				}
				else
				{
					CenterContainer centerContainer = new CenterContainer();
					centerContainer.MouseFilter = MouseFilterEnum.Ignore;
					centerContainer.AddChild(hBoxContainer7, forceReadableName: false, InternalMode.Disabled);
					control = centerContainer;
				}
				control.Name = CounterPage.ToString() + "Page";
				Method16654_b(sim);
				return control;
			}
		}
		return null;
	}

	private static Control Method16652_A(string P_0, string P_1, Color? P_2 = null)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		Label label = Type1419_p.Method14071_A(P_0, 22, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		label.CustomMinimumSize = new Vector2(Phone ? 140 : 150, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(P_1, 24, P_2 ?? Type1872_l.field15820_b, true, HorizontalAlignment.Left);
		label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label2.ClipText = true;
		label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private Control Method16653_A(Type1343_J P_0, bool P_1)
	{
		Type1893_G type1893_G = new Type1893_G
		{
			Name = "Pack_" + P_0.field13154_A,
			Look = Type1893_G.Style.Quiet,
			field16328_A = ""
		};
		type1893_G.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		type1893_G.CustomMinimumSize = new Vector2(Phone ? 200 : 220, Phone ? 150 : 164);
		int field16246_A = P_0.field13154_A;
		type1893_G.Pressed += delegate
		{
			Method16656_D(field16246_A);
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(P_0.field13155_A.Name), 28, Type1872_l.field15820_b, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = Method16597_A(Type870_c.Method6855_b("Saran"), Type1872_l.field15818_a, Type1872_l.field15831_H, 17);
		panelContainer.Name = "Saran";
		panelContainer.Visible = false;
		hBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(P_0.field13155_A.Quota, 20, Type1872_l.field15821_C, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A((P_1 ? "" : "+") + Type1077_y.Method10139_A(P_0.field13155_A.Price), 27, Type1872_l.field15819_B, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A("", 18, Type1872_l.field15829_G, true, HorizontalAlignment.Center);
		label.Name = "Note";
		label.Visible = false;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		MarginContainer marginContainer = Type1419_p.Method14079_A(vBoxContainer, 8, 6, 8, 8);
		marginContainer.MouseFilter = MouseFilterEnum.Ignore;
		Type1419_p.Method14083_A(marginContainer);
		type1893_G.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		field15953_A[P_0.field13154_A] = type1893_G;
		field15954_A[P_0.field13154_A] = label;
		field15955_A[P_0.field13154_A] = panelContainer;
		field15956_a[P_0.field13154_A] = vBoxContainer2;
		return type1893_G;
	}

	private void Method16654_b(Type1218_G P_0)
	{
		if (PacksShown && field15952_A != null && P_0 != null)
		{
			Type1343_J[] array = P_0.Method12416_A(field15952_A);
			bool flag = false;
			Type1343_J[] array2 = array;
			foreach (Type1343_J type1343_J in array2)
			{
				field15953_A[type1343_J.field13154_A].Method16843_A(type1343_J.field13156_A);
				field15953_A[type1343_J.field13154_A].TooltipText = (type1343_J.field13156_A ? Type870_c.Method6859_A("{0}: memotong saldo {1}", Type1339_H.Method13406_a(field15952_A.Provider, type1343_J.field13154_A), Type1077_y.Method10139_A(type1343_J.field13155_A.Cost)) : (type1343_J.field13157_A ?? ""));
				field15954_A[type1343_J.field13154_A].Text = (type1343_J.field13156_A ? "" : (type1343_J.field13157_A ?? ""));
				field15954_A[type1343_J.field13154_A].Visible = !type1343_J.field13156_A;
				field15955_A[type1343_J.field13154_A].Visible = type1343_J.field13158_a && type1343_J.field13156_A;
				field15956_a[type1343_J.field13154_A].Modulate = new Color(1f, 1f, 1f, type1343_J.field13156_A ? 1f : 0.4f);
				flag |= !type1343_J.field13156_A;
			}
			field15957_H.Text = Type870_c.Method6859_A("Saldo Paket Data {0}", Type1077_y.Method10139_A(P_0.TrxSaldo));
			field15957_H.AddThemeColorOverride("font_color", flag ? Type1872_l.field15829_G : Type1872_l.field15821_C);
			if (field15958_h.Visible != flag)
			{
				field15958_h.Visible = flag;
			}
		}
	}

	private void Method16655_O()
	{
		if (!CounterMode)
		{
			return;
		}
		if (field15951_k || !field15921_A.ContainsKey(CounterPage))
		{
			Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(this) && !base.IsClosing)
				{
					Method14116_C();
				}
			}).CallDeferred();
		}
		else
		{
			Method16590_D(CounterPage);
		}
	}

	private void Method16656_D(int P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || base.IsClosing || field15950_K || !CounterMode)
		{
			return;
		}
		Type1279_k type1279_k = field15949_A;
		if (P_0 >= 0)
		{
			Type1893_G type1893_G = Method16639_B(P_0);
			if (type1893_G == null || type1893_G.Disabled)
			{
				return;
			}
		}
		if (Page == PosPage.Checkout)
		{
			if (type1279_k.Phase != VisitPhase.BeingServed)
			{
				field15950_K = true;
				Method14116_C();
				return;
			}
			Type841_x.Audio?.Method561_A("ui_confirm", -4f);
			Type1283_M checkout = Checkout;
			Method16622_M();
			CheckoutResult = sim.Method12229_A(type1279_k, P_0);
			field15950_K = true;
			Method14116_C();
			new HandoverDialog(type1279_k, checkout, CheckoutResult).Method14110_B();
			return;
		}
		Type1335_F type1335_F = sim.Method12453_A(type1279_k, P_0);
		if (!type1335_F.field13116_A)
		{
			Type1893_G type1893_G2 = Method16639_B(P_0);
			if (type1893_G2 != null)
			{
				Type1419_p.Method14090_a(type1893_G2, 5f, 0.2f);
			}
			Method16654_b(sim);
			return;
		}
		DataResult = type1335_F;
		Method16622_M();
		field15950_K = true;
		Method14116_C();
		if (type1335_F.Sold)
		{
			Type814_X.Method6302_A(type1335_F.field13115_A.field13168_A ? Type870_c.Method6859_A("{0} memilih paket {1}: +{2}", type1279_k.NameText, Type870_c.Method6855_b(type1335_F.field13115_A.field13167_A.Name), Type1077_y.Method10139_A(type1335_F.field13115_A.field13167_A.Price)) : Type870_c.Method6859_A("{0}: {1} terjual, +{2}", type1279_k.NameText, Type1339_H.Method13406_a(type1335_F.field13115_A.field13165_A, type1335_F.field13115_A.field13166_a), Type1077_y.Method10139_A(type1335_F.field13115_A.field13167_A.Price)), ToastKind.Good);
			return;
		}
		Type1345_j field13115_A = type1335_F.field13115_A;
		if (field13115_A != null && field13115_A.field13164_A == TrxOutcome.TooBig)
		{
			Type814_X.Method6302_A((type1335_F.field13118_A < 0f) ? Type870_c.Method6859_A("{0}: paket ditolak, kemahalan. Reputasi turun.", type1279_k.NameText) : Type870_c.Method6859_A("{0}: paket ditolak, kemahalan.", type1279_k.NameText), (type1335_F.field13118_A < 0f) ? ToastKind.Bad : ToastKind.Info);
		}
		else if (type1335_F.field13117_a)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} mau isi paket data, tapi aplikasi mati selama listrik padam.", type1279_k.NameText));
		}
	}

	private bool Method16657_A(InputEvent P_0)
	{
		if (!(P_0 is InputEventKey { Pressed: not false } inputEventKey) || !base.AcceptsKeys)
		{
			return false;
		}
		Key keycode = inputEventKey.Keycode;
		if (((ulong)(keycode - 4194309) <= 1uL) ? true : false)
		{
			GetViewport().SetInputAsHandled();
			if (inputEventKey.Echo)
			{
				return true;
			}
			bool flag = PacksShown && field15953_A.Any((Type1893_G type1893_G2) => type1893_G2 != null && !type1893_G2.Disabled);
			if (Page == PosPage.Checkout && !flag)
			{
				Method16656_D(-1);
			}
			else if (flag)
			{
				Type841_x.Audio?.Method561_A("ui_tab", -8f);
				Type1893_G[] array = field15953_A;
				foreach (Type1893_G type1893_G in array)
				{
					if (type1893_G != null && !type1893_G.Disabled)
					{
						Type1419_p.Method14089_A(type1893_G, 1.04f, 0.18f);
					}
				}
			}
			return true;
		}
		if (inputEventKey.Keycode == Key.Escape)
		{
			GetViewport().SetInputAsHandled();
			if (!inputEventKey.Echo)
			{
				Method14116_C();
			}
			return true;
		}
		return false;
	}

	private Control Method16664_o()
	{
		PanelContainer panelContainer = new PanelContainer
		{
			Name = "SaldoRow",
			MouseFilter = MouseFilterEnum.Ignore,
			CustomMinimumSize = new Vector2(0f, RowH)
		};
		StyleBoxFlat styleBoxFlat = new StyleBoxFlat
		{
			BgColor = Colors.Transparent,
			BorderColor = Type1872_l.field15825_E,
			BorderWidthTop = 2
		};
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 22f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(ColGap);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		float field14191_A = (Phone ? 56f : 48f);
		PanelContainer panelContainer2 = new PanelContainer
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat2 = Type1419_p.Method14062_A(field15932_A, 12);
		styleBoxFlat2.SetContentMarginAll(4f);
		panelContainer2.AddThemeStyleboxOverride("panel", styleBoxFlat2);
		panelContainer2.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Coin,
			field14190_A = Type1872_l.field15819_B,
			field14191_A = field14191_A
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.ClipContents = true;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Saldo Paket Data"), 25, Type1872_l.field15820_b, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("Untuk semua operator. Berkurang tiap paket data terjual."), 18, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		label.ClipText = true;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field15971_j = Type1419_p.Method14071_A("", 19, Type1872_l.field15829_G, true, HorizontalAlignment.Left);
		field15971_j.Name = "Reason";
		field15971_j.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15971_j.Visible = false;
		hBoxContainer.AddChild(field15971_j, forceReadableName: false, InternalMode.Disabled);
		field15970_J = Type1419_p.Method14071_A("", 30, Type1872_l.field15820_b, false, HorizontalAlignment.Right, true);
		field15970_J.Name = "Saldo";
		field15970_J.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15970_J.CustomMinimumSize = new Vector2(ColPrice, 0f);
		hBoxContainer.AddChild(field15970_J, forceReadableName: false, InternalMode.Disabled);
		TopUpButton = new Type1893_G
		{
			Name = "TopUpButton",
			Text = string.Format(Type870_c.Method6861_a("saldo", "Isi {0}"), Type1077_y.Method10139_A(100000L)),
			Look = Type1893_G.Style.Primary,
			FontSize = 22,
			field16328_A = ""
		};
		TopUpButton.CustomMinimumSize = new Vector2(BtnW * 2f + 8f, 0f);
		TopUpButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		TopUpButton.Pressed += Method16665_P;
		hBoxContainer.AddChild(TopUpButton, forceReadableName: false, InternalMode.Disabled);
		SaldoRow = panelContainer;
		return panelContainer;
	}

	private void Method16665_P()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !base.IsClosing)
		{
			if (!sim.Method12423_c(out var _))
			{
				Type1419_p.Method14090_a(TopUpButton, 5f, 0.2f);
			}
			else if (sim.Method12424_BH() && IsInsideTree())
			{
				Type1419_p.Method14089_A(field15970_J, 1.2f);
				Method16548_A(field15970_J, "+" + Type1077_y.Method10139_A(100000L), Type1872_l.field15818_a);
			}
		}
	}

	private void Method16666_A(Type1218_G P_0, Type867_b P_1)
	{
		if (field15970_J != null)
		{
			long trxSaldo = P_0.TrxSaldo;
			string text = Type1077_y.Method10139_A(trxSaldo);
			if (field15970_J.Text != text)
			{
				field15970_J.Text = text;
			}
			field15970_J.AddThemeColorOverride("font_color", (trxSaldo <= 0) ? Type1872_l.field15829_G : ((trxSaldo < 50000) ? Type1872_l.field15826_e : Type1872_l.field15820_b));
			string text2;
			bool flag = P_0.Method12423_c(out text2);
			TopUpButton.Method16843_A(flag);
			TopUpButton.TooltipText = (flag ? Type870_c.Method6859_A("Pindahkan {0} dari kas ke saldo paket data", Type1077_y.Method10139_A(100000L)) : (text2 ?? ""));
			field15971_j.Text = (flag ? "" : (text2 ?? ""));
			if (field15971_j.Visible == flag)
			{
				field15971_j.Visible = !flag;
			}
		}
	}

	private void Method16667_p()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null)
		{
			Type867_b state = Type841_x.State;
			if (state != null)
			{
				Method16666_A(sim, state);
			}
		}
	}

	public (string Caption, string Value) Method16677_d(int P_0)
	{
		if (P_0 < 0 || P_0 >= 4 || field15975_a[P_0] == null)
		{
			return (Caption: "", Value: "");
		}
		return (Caption: field15975_a[P_0].Text, Value: field15976_B[P_0].Text);
	}

	private Control Method16678_Q()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(Phone ? 10 : 14);
		vBoxContainer.Name = "SalesHead";
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.Name = "Days";
		hBoxContainer.CustomMinimumSize = new Vector2(0f, Phone ? 60 : 46);
		SalesToday = new Type1893_G
		{
			Name = "SalesToday",
			Text = Type870_c.Method6855_b("Hari ini"),
			Look = Type1893_G.Style.ChipOn,
			FontSize = 22,
			field16328_A = "ui_tab"
		};
		SalesToday.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		SalesToday.Pressed += delegate
		{
			Method16679_d(false);
		};
		hBoxContainer.AddChild(SalesToday, forceReadableName: false, InternalMode.Disabled);
		SalesYesterday = new Type1893_G
		{
			Name = "SalesYesterday",
			Text = Type870_c.Method6855_b("Kemarin"),
			Look = Type1893_G.Style.Chip,
			FontSize = 22,
			field16328_A = "ui_tab"
		};
		SalesYesterday.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		SalesYesterday.Pressed += delegate
		{
			Method16679_d(true);
		};
		hBoxContainer.AddChild(SalesYesterday, forceReadableName: false, InternalMode.Disabled);
		field15977_K = Type1419_p.Method14071_A("", 21, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		field15977_K.Name = "Range";
		field15977_K.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(Type1419_p.Method14080_A(6f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(field15977_K, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(Phone ? 12 : 16);
		hBoxContainer2.Name = "SalesTiles";
		for (int num = 0; num < 4; num++)
		{
			PanelContainer panelContainer = new PanelContainer
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
				MouseFilter = MouseFilterEnum.Ignore
			};
			panelContainer.AddThemeStyleboxOverride("panel", Method16517_A((num == 3) ? Type1872_l.field15819_B : Type1872_l.field15825_E));
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
			field15975_a[num] = Type1419_p.Method14071_A("", Phone ? 19 : 19, Type1872_l.field15821_C, true, HorizontalAlignment.Left);
			field15975_a[num].ClipText = true;
			field15975_a[num].TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			field15976_B[num] = Type1419_p.Method14071_A("", Phone ? 28 : 34, Type1872_l.field15820_b, false, HorizontalAlignment.Left, true);
			vBoxContainer2.AddChild(field15975_a[num], forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(field15976_B[num], forceReadableName: false, InternalMode.Disabled);
			panelContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	public void Method16679_d(bool P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && SalesToday != null)
		{
			field15978_L = P_0 && sim.State.Day > 1;
			if (field15924_A.TryGetValue(PosPage.Sales, out var value))
			{
				value.ScrollVertical = 0;
			}
			if (Page == PosPage.Sales)
			{
				Method16593_j();
			}
		}
	}

	private void Method16680_b(VBoxContainer P_0, Type1218_G P_1)
	{
		field15974_b.Clear();
		int day = P_1.State.Day;
		if (day <= 1)
		{
			field15978_L = false;
		}
		SalesDay = (field15978_L ? (day - 1) : day);
		SalesToday.Look = (field15978_L ? Type1893_G.Style.Chip : Type1893_G.Style.ChipOn);
		SalesYesterday.Look = (field15978_L ? Type1893_G.Style.ChipOn : Type1893_G.Style.Chip);
		SalesYesterday.Method16843_A(day > 1);
		SalesYesterday.TooltipText = ((day > 1) ? "" : Type870_c.Method6855_b("Toko baru buka hari ini"));
		field15977_K.Text = Type870_c.Method6859_A("Hari {0} · {1}", SalesDay, Type870_c.Method6855_b(Type1207_C.Method11551_A(SalesDay)));
		Type1347_k type1347_k = P_1.Method12436_i(SalesDay);
		field15975_a[0].Text = Type870_c.Method6859_A("Tunai · {0} transaksi", type1347_k.field13186_B);
		field15976_B[0].Text = Type1077_y.Method10139_A(type1347_k.field13187_A);
		field15975_a[1].Text = Type870_c.Method6859_A("QRIS · {0} transaksi", type1347_k.field13185_a);
		field15976_B[1].Text = Type1077_y.Method10139_A(type1347_k.field13188_a);
		field15975_a[2].Text = Type870_c.Method6859_A("Paket terjual · {0}", type1347_k.field13189_b);
		field15976_B[2].Text = Type870_c.Method6859_A("Untung {0}", Type1077_y.Method10139_A(type1347_k.field13191_b));
		field15975_a[3].Text = Type870_c.Method6855_b("Saldo Paket Data");
		field15976_B[3].Text = Type1077_y.Method10139_A(P_1.TrxSaldo);
		field15976_B[3].AddThemeColorOverride("font_color", (P_1.TrxSaldo <= 0) ? Type1872_l.field15829_G : ((P_1.TrxSaldo < 50000) ? Type1872_l.field15826_e : Type1872_l.field15820_b));
		List<Type1346_K> list = P_1.Method12435_I(SalesDay);
		PanelContainer panelContainer = Method16595_A();
		panelContainer.Name = "SalesList";
		SalesEmptyText = "";
		if (list.Count == 0)
		{
			SalesEmptyText = (field15978_L ? Type870_c.Method6855_b("Tidak ada transaksi kemarin.") : Type870_c.Method6855_b("Belum ada transaksi hari ini. Pembayaran servis dan paket data yang terjual tercatat di sini."));
			Label label = Type1419_p.Method14071_A(SalesEmptyText, 23, Type1872_l.field15821_C, false, HorizontalAlignment.Center);
			label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
			label.CustomMinimumSize = new Vector2(200f, Phone ? 120 : 160);
			panelContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		float num = 84f;
		float num2 = (Phone ? 230f : 280f);
		float num3 = 110f;
		float num4 = (Phone ? 140f : 160f);
		float num5 = (Phone ? 170f : 190f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.CustomMinimumSize = new Vector2(0f, 38f);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6861_a("kolom", "Jam"), num, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label2 = Method16526_A(Type870_c.Method6861_a("kolom", "Transaksi"), 0f, HorizontalAlignment.Left);
		label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Pelanggan"), num2, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6861_a("kolom", "Bayar"), num3, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6861_a("kolom", "Dilayani"), num4, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method16526_A(Type870_c.Method6855_b("Jumlah"), num5, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		foreach (Type1346_K item in list)
		{
			vBoxContainer.AddChild(new ColorRect
			{
				Color = Type1872_l.field15825_E,
				CustomMinimumSize = new Vector2(0f, 2f),
				MouseFilter = MouseFilterEnum.Ignore
			}, forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(18);
			hBoxContainer2.CustomMinimumSize = new Vector2(0f, Phone ? 58 : 56);
			bool flag = item.Kind == 2;
			Label label3 = Type1419_p.Method14071_A(Type1077_y.Method10143_A(item.Minute), 21, Type1872_l.field15821_C, true, HorizontalAlignment.Left);
			label3.CustomMinimumSize = new Vector2(num, 0f);
			hBoxContainer2.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			string text = ((item.Kind == 0) ? Type870_c.Method6859_A("Servis {0}", Type1077_y.Method10145_A(item.No)) : Type1339_H.Method13406_a(item.Provider, item.Pack));
			if (flag)
			{
				text = text + " · " + (string.IsNullOrEmpty(item.Note) ? Type870_c.Method6855_b("tidak terjual") : (Type870_c.Method6862_E(item.Note) ? Type870_c.Method6855_b(item.Note) : item.Note));
			}
			Label label4 = Type1419_p.Method14071_A(text, 22, flag ? Type1872_l.field15829_G : Type1872_l.field15820_b, true, HorizontalAlignment.Left);
			label4.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label4.ClipText = true;
			label4.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer2.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
			Label label5 = Type1419_p.Method14071_A(item.Customer ?? "", 21, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
			label5.CustomMinimumSize = new Vector2(num2, 0f);
			label5.ClipText = true;
			label5.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer2.AddChild(label5, forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(0);
			hBoxContainer3.CustomMinimumSize = new Vector2(num3, 0f);
			if (!flag)
			{
				hBoxContainer3.AddChild(item.Qris ? Method16597_A("QRIS", Type1872_l.field15819_B, field15932_A, 19) : Method16597_A(Type870_c.Method6855_b("Tunai"), Type1872_l.field15818_a, Type1872_l.field15831_H, 19), forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			Label label6 = Type1419_p.Method14071_A(item.ByKasir ? "Pak Budi" : Type870_c.Method6855_b("Pemilik"), 21, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
			label6.CustomMinimumSize = new Vector2(num4, 0f);
			label6.ClipText = true;
			hBoxContainer2.AddChild(label6, forceReadableName: false, InternalMode.Disabled);
			Label label7 = Type1419_p.Method14071_A(flag ? "—" : Type1077_y.Method10139_A(item.Amount), 24, flag ? Type1872_l.field15822_c : Type1872_l.field15820_b, true, HorizontalAlignment.Right);
			label7.CustomMinimumSize = new Vector2(num5, 0f);
			hBoxContainer2.AddChild(label7, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			field15974_b.Add(new Type1900_m
			{
				field16371_A = ((item.Kind == 0) ? "servis" : (flag ? "gagal" : "paket")),
				field16372_A = hBoxContainer2,
				field16373_a = item.No.ToString()
			});
		}
		P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(84)
		{
			new MethodInfo(Type1874_A.field15983_A, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "smart", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15984_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "smart", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15985_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15986_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15987_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15988_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15989_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15990_d, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15991_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field15992_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field15993_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15994_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field15995_G, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field15996_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field15997_H, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field15998_h, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StyleBoxFlat"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "accent", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field15999_I, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16000_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "lowOnly", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16001_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "kw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16002_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16003_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16004_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16005_L, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16006_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "most", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16007_M, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "align", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16008_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16009_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false),
				new PropertyInfo(Variant.Type.Int, "step", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16010_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false),
				new PropertyInfo(Variant.Type.Int, "packs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16011_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false),
				new PropertyInfo(Variant.Type.Int, "pieces", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16012_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16013_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16014_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "paid", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "packs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16015_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16016_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "ok", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16017_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16018_r, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16019_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16020_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16021_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16022_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tile", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false),
				new PropertyInfo(Variant.Type.Object, "value", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "accent", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16023_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "over", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16024_u, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16025_V, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16026_v, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16027_W, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16028_w, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16029_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16030_x, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "pad", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false),
				new PropertyInfo(Variant.Type.Object, "stock", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16031_Y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16032_y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16033_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16034_z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16035_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16036_aa, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16037_aB, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16038_ab, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16039_aC, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16040_ac, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "header", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16041_aD, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "ink", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "bg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16042_ad, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "ink", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "bg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16043_aE, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16044_ae, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16045_aF, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16046_af, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16047_aG, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "last", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16048_ag, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "caption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "strong", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16049_aH, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "col", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16050_ah, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16051_aI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16052_ai, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16053_aJ, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16054_aj, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16055_aK, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16056_ak, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16057_aL, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16058_al, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16059_aM, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16060_am, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16061_aN, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1874_A.field16062_an, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16063_aO, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16064_ao, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16065_aP, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1874_A.field16066_ap, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "yesterday", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1874_A.field15983_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method16447_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15984_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method16452_a(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15985_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1889_M>(Method16459_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15986_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16464_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15987_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16465_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15988_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16466_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15989_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16467_C(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15990_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16468_c(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15991_E && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field15992_e && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field15993_F && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field15994_f && P_1.Count == 0)
		{
			Method16509_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field15995_G && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16511_b());
			return true;
		}
		if (method == Type1874_A.field15996_g && P_1.Count == 0)
		{
			Method16514_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field15997_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16515_c());
			return true;
		}
		if (method == Type1874_A.field15998_h && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method16517_A(VariantUtils.ConvertTo<Color>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15999_I && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16518_D());
			return true;
		}
		if (method == Type1874_A.field16000_i && P_1.Count == 1)
		{
			Method16519_B(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16001_J && P_1.Count == 1)
		{
			Method16520_b(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16002_j && P_1.Count == 1)
		{
			Method16521_C(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16003_K && P_1.Count == 0)
		{
			Method16522_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16004_k && P_1.Count == 0)
		{
			Method16523_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16005_L && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16524_e());
			return true;
		}
		if (method == Type1874_A.field16006_l && P_1.Count == 1)
		{
			Method16525_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16007_M && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method16526_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<HorizontalAlignment>(in P_1[2])));
			return true;
		}
		if (method == Type1874_A.field16008_m && P_1.Count == 0)
		{
			Method16527_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16009_N && P_1.Count == 2)
		{
			Method16528_A(VariantUtils.ConvertTo<Type1889_M>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16010_n && P_1.Count == 2)
		{
			Method16529_a(VariantUtils.ConvertTo<Type1889_M>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16011_O && P_1.Count == 2)
		{
			Method16530_B(VariantUtils.ConvertTo<Type1889_M>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16012_o && P_1.Count == 0)
		{
			Method16531_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16013_P && P_1.Count == 1)
		{
			Method16532_A(VariantUtils.ConvertTo<Type1889_M>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16014_p && P_1.Count == 2)
		{
			Method16533_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16015_Q && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16016_q && P_1.Count == 1)
		{
			Method16536_c(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16017_R && P_1.Count == 0)
		{
			Method16537_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16018_r && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method16542_A(VariantUtils.ConvertTo<Rect2>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16019_S && P_1.Count == 1)
		{
			Method16543_D(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16020_s && P_1.Count == 3)
		{
			Method16544_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16021_T && P_1.Count == 0)
		{
			Method16546_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16022_t && P_1.Count == 4)
		{
			Method16547_A(VariantUtils.ConvertTo<PanelContainer>(in P_1[0]), VariantUtils.ConvertTo<Label>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16023_U && P_1.Count == 3)
		{
			Method16548_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16024_u && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16553_A(VariantUtils.ConvertTo<PosPage>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16025_V && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method16554_a(VariantUtils.ConvertTo<PosPage>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16026_v && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16557_B(VariantUtils.ConvertTo<PosPage>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16027_W && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method16581_b(VariantUtils.ConvertTo<PosPage>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16028_w && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16582_C(VariantUtils.ConvertTo<PosPage>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16029_X && P_1.Count == 1)
		{
			Method16583_A(VariantUtils.ConvertTo<Control>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16030_x && P_1.Count == 2)
		{
			Method16584_A(VariantUtils.ConvertTo<MarginContainer>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16031_Y && P_1.Count == 0)
		{
			Method16585_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16032_y && P_1.Count == 0)
		{
			Method16586_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16033_Z && P_1.Count == 1)
		{
			Method16587_d(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16034_z && P_1.Count == 1)
		{
			Method16588_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16035_aA && P_1.Count == 1)
		{
			Method16589_c(VariantUtils.ConvertTo<PosPage>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16036_aa && P_1.Count == 1)
		{
			Method16590_D(VariantUtils.ConvertTo<PosPage>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16037_aB && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16591_i());
			return true;
		}
		if (method == Type1874_A.field16038_ab && P_1.Count == 0)
		{
			Method16592_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16039_aC && P_1.Count == 0)
		{
			Method16593_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16040_ac && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16594_A(VariantUtils.ConvertTo<PosPage>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1])));
			return true;
		}
		if (method == Type1874_A.field16041_aD && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method16596_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[3])));
			return true;
		}
		if (method == Type1874_A.field16042_ad && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method16597_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3])));
			return true;
		}
		if (method == Type1874_A.field16043_aE && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<VBoxContainer>(Method16600_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1874_A.field16044_ae && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16601_K());
			return true;
		}
		if (method == Type1874_A.field16045_aF && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16602_A(VariantUtils.ConvertTo<PosPage>(in P_1[0]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2])));
			return true;
		}
		if (method == Type1874_A.field16046_af && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16607_k());
			return true;
		}
		if (method == Type1874_A.field16047_aG && P_1.Count == 1)
		{
			Method16608_D(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16048_ag && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16610_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3])));
			return true;
		}
		if (method == Type1874_A.field16049_aH && P_1.Count == 1)
		{
			Method16619_a(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16050_ah && P_1.Count == 0)
		{
			Method16620_L();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16051_aI && P_1.Count == 0)
		{
			Method16622_M();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16052_ai && P_1.Count == 0)
		{
			Method16623_m();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16053_aJ && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1893_G>(Method16639_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16054_aj && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method16641_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16055_aK && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16642_C(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16056_ak && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method16643_c(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16057_aL && P_1.Count == 0)
		{
			Method16650_N();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16058_al && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16651_n());
			return true;
		}
		if (method == Type1874_A.field16059_aM && P_1.Count == 0)
		{
			Method16655_O();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16060_am && P_1.Count == 1)
		{
			Method16656_D(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16061_aN && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16657_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16062_an && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16664_o());
			return true;
		}
		if (method == Type1874_A.field16063_aO && P_1.Count == 0)
		{
			Method16665_P();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16064_ao && P_1.Count == 0)
		{
			Method16667_p();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16065_aP && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16678_Q());
			return true;
		}
		if (method == Type1874_A.field16066_ap && P_1.Count == 1)
		{
			Method16679_d(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method16683_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1874_A.field15983_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method16447_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15984_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method16452_a(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field15998_h && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method16517_A(VariantUtils.ConvertTo<Color>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16007_M && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method16526_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<HorizontalAlignment>(in P_1[2])));
			return true;
		}
		if (method == Type1874_A.field16022_t && P_1.Count == 4)
		{
			Method16547_A(VariantUtils.ConvertTo<PanelContainer>(in P_1[0]), VariantUtils.ConvertTo<Label>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1874_A.field16027_W && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method16581_b(VariantUtils.ConvertTo<PosPage>(in P_1[0])));
			return true;
		}
		if (method == Type1874_A.field16041_aD && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method16596_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[3])));
			return true;
		}
		if (method == Type1874_A.field16042_ad && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method16597_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3])));
			return true;
		}
		if (method == Type1874_A.field16043_aE && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<VBoxContainer>(Method16600_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type1874_A.field16048_ag && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16610_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1874_A.field15983_A)
		{
			return true;
		}
		if (method == Type1874_A.field15984_a)
		{
			return true;
		}
		if (method == Type1874_A.field15985_B)
		{
			return true;
		}
		if (method == Type1874_A.field15986_b)
		{
			return true;
		}
		if (method == Type1874_A.field15987_C)
		{
			return true;
		}
		if (method == Type1874_A.field15988_c)
		{
			return true;
		}
		if (method == Type1874_A.field15989_D)
		{
			return true;
		}
		if (method == Type1874_A.field15990_d)
		{
			return true;
		}
		if (method == Type1874_A.field15991_E)
		{
			return true;
		}
		if (method == Type1874_A.field15992_e)
		{
			return true;
		}
		if (method == Type1874_A.field15993_F)
		{
			return true;
		}
		if (method == Type1874_A.field15994_f)
		{
			return true;
		}
		if (method == Type1874_A.field15995_G)
		{
			return true;
		}
		if (method == Type1874_A.field15996_g)
		{
			return true;
		}
		if (method == Type1874_A.field15997_H)
		{
			return true;
		}
		if (method == Type1874_A.field15998_h)
		{
			return true;
		}
		if (method == Type1874_A.field15999_I)
		{
			return true;
		}
		if (method == Type1874_A.field16000_i)
		{
			return true;
		}
		if (method == Type1874_A.field16001_J)
		{
			return true;
		}
		if (method == Type1874_A.field16002_j)
		{
			return true;
		}
		if (method == Type1874_A.field16003_K)
		{
			return true;
		}
		if (method == Type1874_A.field16004_k)
		{
			return true;
		}
		if (method == Type1874_A.field16005_L)
		{
			return true;
		}
		if (method == Type1874_A.field16006_l)
		{
			return true;
		}
		if (method == Type1874_A.field16007_M)
		{
			return true;
		}
		if (method == Type1874_A.field16008_m)
		{
			return true;
		}
		if (method == Type1874_A.field16009_N)
		{
			return true;
		}
		if (method == Type1874_A.field16010_n)
		{
			return true;
		}
		if (method == Type1874_A.field16011_O)
		{
			return true;
		}
		if (method == Type1874_A.field16012_o)
		{
			return true;
		}
		if (method == Type1874_A.field16013_P)
		{
			return true;
		}
		if (method == Type1874_A.field16014_p)
		{
			return true;
		}
		if (method == Type1874_A.field16015_Q)
		{
			return true;
		}
		if (method == Type1874_A.field16016_q)
		{
			return true;
		}
		if (method == Type1874_A.field16017_R)
		{
			return true;
		}
		if (method == Type1874_A.field16018_r)
		{
			return true;
		}
		if (method == Type1874_A.field16019_S)
		{
			return true;
		}
		if (method == Type1874_A.field16020_s)
		{
			return true;
		}
		if (method == Type1874_A.field16021_T)
		{
			return true;
		}
		if (method == Type1874_A.field16022_t)
		{
			return true;
		}
		if (method == Type1874_A.field16023_U)
		{
			return true;
		}
		if (method == Type1874_A.field16024_u)
		{
			return true;
		}
		if (method == Type1874_A.field16025_V)
		{
			return true;
		}
		if (method == Type1874_A.field16026_v)
		{
			return true;
		}
		if (method == Type1874_A.field16027_W)
		{
			return true;
		}
		if (method == Type1874_A.field16028_w)
		{
			return true;
		}
		if (method == Type1874_A.field16029_X)
		{
			return true;
		}
		if (method == Type1874_A.field16030_x)
		{
			return true;
		}
		if (method == Type1874_A.field16031_Y)
		{
			return true;
		}
		if (method == Type1874_A.field16032_y)
		{
			return true;
		}
		if (method == Type1874_A.field16033_Z)
		{
			return true;
		}
		if (method == Type1874_A.field16034_z)
		{
			return true;
		}
		if (method == Type1874_A.field16035_aA)
		{
			return true;
		}
		if (method == Type1874_A.field16036_aa)
		{
			return true;
		}
		if (method == Type1874_A.field16037_aB)
		{
			return true;
		}
		if (method == Type1874_A.field16038_ab)
		{
			return true;
		}
		if (method == Type1874_A.field16039_aC)
		{
			return true;
		}
		if (method == Type1874_A.field16040_ac)
		{
			return true;
		}
		if (method == Type1874_A.field16041_aD)
		{
			return true;
		}
		if (method == Type1874_A.field16042_ad)
		{
			return true;
		}
		if (method == Type1874_A.field16043_aE)
		{
			return true;
		}
		if (method == Type1874_A.field16044_ae)
		{
			return true;
		}
		if (method == Type1874_A.field16045_aF)
		{
			return true;
		}
		if (method == Type1874_A.field16046_af)
		{
			return true;
		}
		if (method == Type1874_A.field16047_aG)
		{
			return true;
		}
		if (method == Type1874_A.field16048_ag)
		{
			return true;
		}
		if (method == Type1874_A.field16049_aH)
		{
			return true;
		}
		if (method == Type1874_A.field16050_ah)
		{
			return true;
		}
		if (method == Type1874_A.field16051_aI)
		{
			return true;
		}
		if (method == Type1874_A.field16052_ai)
		{
			return true;
		}
		if (method == Type1874_A.field16053_aJ)
		{
			return true;
		}
		if (method == Type1874_A.field16054_aj)
		{
			return true;
		}
		if (method == Type1874_A.field16055_aK)
		{
			return true;
		}
		if (method == Type1874_A.field16056_ak)
		{
			return true;
		}
		if (method == Type1874_A.field16057_aL)
		{
			return true;
		}
		if (method == Type1874_A.field16058_al)
		{
			return true;
		}
		if (method == Type1874_A.field16059_aM)
		{
			return true;
		}
		if (method == Type1874_A.field16060_am)
		{
			return true;
		}
		if (method == Type1874_A.field16061_aN)
		{
			return true;
		}
		if (method == Type1874_A.field16062_an)
		{
			return true;
		}
		if (method == Type1874_A.field16063_aO)
		{
			return true;
		}
		if (method == Type1874_A.field16064_ao)
		{
			return true;
		}
		if (method == Type1874_A.field16065_aP)
		{
			return true;
		}
		if (method == Type1874_A.field16066_ap)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1875_a.field16067_A)
		{
			Shown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16068_a)
		{
			Smart = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16069_B)
		{
			ReturButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16071_C)
		{
			FilterAll = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16072_c)
		{
			FilterLow = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16073_D)
		{
			OrderAllButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16074_d)
		{
			SourceOri = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16075_E)
		{
			SourceKw = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16076_e)
		{
			CloseButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16077_F)
		{
			SiteLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16078_f)
		{
			ListScroll = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16079_G)
		{
			EmptyLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16080_g)
		{
			LaterNote = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16081_H)
		{
			Wordmark = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16082_h)
		{
			LowOnly = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16086_j)
		{
			GuideStep = VariantUtils.ConvertTo<Type1963_P.Step>(in value);
			return true;
		}
		if (name == Type1875_a.field16090_l)
		{
			CashChip = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16093_N)
		{
			Page = VariantUtils.ConvertTo<PosPage>(in value);
			return true;
		}
		if (name == Type1875_a.field16094_n)
		{
			MenuButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16097_P)
		{
			AttendanceNote = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16098_p)
		{
			LeaveTomorrowText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16099_Q)
		{
			LeavePendingText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16100_q)
		{
			LeaveEmptyText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16101_R)
		{
			WeekThis = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16102_r)
		{
			WeekLast = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16103_S)
		{
			PayrollWeek = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1875_a.field16104_s)
		{
			PayrollRangeText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16105_T)
		{
			PayrollTotalText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16106_t)
		{
			PayrollEmptyText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16107_U)
		{
			TourStep = VariantUtils.ConvertTo<Type1678_c.Step>(in value);
			return true;
		}
		if (name == Type1875_a.field16108_u)
		{
			TrxStep = VariantUtils.ConvertTo<Type2161_B.Step>(in value);
			return true;
		}
		if (name == Type1875_a.field16115_Y)
		{
			AcceptButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16116_y)
		{
			DeclineButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16124_ac)
		{
			SaldoRow = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16125_aD)
		{
			TopUpButton = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16128_ae)
		{
			SalesToday = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16129_aF)
		{
			SalesYesterday = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1875_a.field16130_af)
		{
			SalesDay = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1875_a.field16131_aG)
		{
			SalesEmptyText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1875_a.field16132_ag)
		{
			field15839_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1875_a.field16133_aH)
		{
			field15846_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16134_ah)
		{
			field15847_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16135_aI)
		{
			field15848_B = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16136_ai)
		{
			field15849_A = VariantUtils.ConvertTo<MarginContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16137_aJ)
		{
			field15850_a = VariantUtils.ConvertTo<MarginContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16138_aj)
		{
			field15851_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16139_aK)
		{
			field15852_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16140_ak)
		{
			field15853_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16141_aL)
		{
			field15854_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16142_al)
		{
			field15855_C = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16143_aM)
		{
			field15856_c = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16144_am)
		{
			field15857_D = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16145_aN)
		{
			field15858_d = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16146_an)
		{
			field15859_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16147_aO)
		{
			field15860_a = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16148_ao)
		{
			field15861_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16149_aP)
		{
			field15862_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16150_ap)
		{
			field15863_A = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type1875_a.field16151_aQ)
		{
			field15864_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1875_a.field16152_aq)
		{
			field15865_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16153_aR)
		{
			field15866_a = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type1875_a.field16154_ar)
		{
			field15867_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1875_a.field16155_aS)
		{
			field15870_E = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16156_as)
		{
			field15885_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16157_aT)
		{
			field15886_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16158_at)
		{
			field15887_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16159_aU)
		{
			field15888_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16160_au)
		{
			field15889_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16161_aV)
		{
			field15890_F = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16162_av)
		{
			field15891_f = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16163_aW)
		{
			field15892_G = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16164_aw)
		{
			field15894_a = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16165_aX)
		{
			field15895_A = VariantUtils.ConvertTo<Type1689_d>(in value);
			return true;
		}
		if (name == Type1875_a.field16166_ax)
		{
			field15896_A = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type1875_a.field16167_aY)
		{
			field15898_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1875_a.field16168_ay)
		{
			field15899_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type1875_a.field16169_aZ)
		{
			field15902_C = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16170_az)
		{
			field15903_G = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16171_BA)
		{
			field15905_D = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16172_Ba)
		{
			field15929_g = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16173_BB)
		{
			field15930_g = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16174_Bb)
		{
			field15931_H = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16175_BC)
		{
			field15936_h = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16176_Bc)
		{
			field15937_I = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16177_BD)
		{
			field15938_i = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16178_Bd)
		{
			field15939_J = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16179_BE)
		{
			field15940_j = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16180_Be)
		{
			field15941_B = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1875_a.field16181_BF)
		{
			field15942_a = VariantUtils.ConvertTo<Type1689_d>(in value);
			return true;
		}
		if (name == Type1875_a.field16182_Bf)
		{
			field15943_a = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type1875_a.field16183_BG)
		{
			field15945_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1875_a.field16184_Bg)
		{
			field15950_K = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16185_BH)
		{
			field15951_k = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1875_a.field16190_Bj)
		{
			field15957_H = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16191_BK)
		{
			field15958_h = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16192_Bk)
		{
			field15959_I = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16193_BL)
		{
			field15960_i = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16194_Bl)
		{
			field15961_d = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16195_BM)
		{
			field15962_E = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16196_Bm)
		{
			field15963_e = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1875_a.field16197_BN)
		{
			field15970_J = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16198_Bn)
		{
			field15971_j = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16201_BP)
		{
			field15977_K = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1875_a.field16202_Bp)
		{
			field15978_L = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type1875_a.field16067_A)
		{
			from = Shown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16068_a)
		{
			from = Smart;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Type1893_G from2;
		if (name == Type1875_a.field16069_B)
		{
			from2 = ReturButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16070_b)
		{
			from = ReturMode;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16071_C)
		{
			from2 = FilterAll;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16072_c)
		{
			from2 = FilterLow;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16073_D)
		{
			from2 = OrderAllButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16074_d)
		{
			from2 = SourceOri;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16075_E)
		{
			from2 = SourceKw;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16076_e)
		{
			from2 = CloseButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Label from3;
		if (name == Type1875_a.field16077_F)
		{
			from3 = SiteLabel;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		ScrollContainer from4;
		if (name == Type1875_a.field16078_f)
		{
			from4 = ListScroll;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1875_a.field16079_G)
		{
			from3 = EmptyLabel;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1875_a.field16080_g)
		{
			from3 = LaterNote;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		Control from5;
		if (name == Type1875_a.field16081_H)
		{
			from5 = Wordmark;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1875_a.field16082_h)
		{
			from = LowOnly;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16083_I)
		{
			from = KwSource;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		string from6;
		if (name == Type1875_a.field16084_i)
		{
			from6 = NoteText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16085_J)
		{
			from6 = SpentText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16086_j)
		{
			value = VariantUtils.CreateFrom<Type1963_P.Step>(GuideStep);
			return true;
		}
		Type1689_d from7;
		if (name == Type1875_a.field16087_K)
		{
			from7 = Strip;
			value = VariantUtils.CreateFrom(in from7);
			return true;
		}
		Type295_x from8;
		if (name == Type1875_a.field16088_k)
		{
			from8 = GuidePointer;
			value = VariantUtils.CreateFrom(in from8);
			return true;
		}
		if (name == Type1875_a.field16089_L)
		{
			from5 = GuideTarget;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1875_a.field16090_l)
		{
			from5 = CashChip;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1875_a.field16091_M)
		{
			from = StripStale;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16092_m)
		{
			from = SourceHides;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		PosPage from9;
		if (name == Type1875_a.field16093_N)
		{
			from9 = Page;
			value = VariantUtils.CreateFrom(in from9);
			return true;
		}
		if (name == Type1875_a.field16094_n)
		{
			from2 = MenuButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16095_O)
		{
			from6 = PageTitle;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16096_o)
		{
			from4 = PageScroll;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1875_a.field16097_P)
		{
			from6 = AttendanceNote;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16098_p)
		{
			from6 = LeaveTomorrowText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16099_Q)
		{
			from6 = LeavePendingText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16100_q)
		{
			from6 = LeaveEmptyText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16101_R)
		{
			from2 = WeekThis;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16102_r)
		{
			from2 = WeekLast;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		int from10;
		if (name == Type1875_a.field16103_S)
		{
			from10 = PayrollWeek;
			value = VariantUtils.CreateFrom(in from10);
			return true;
		}
		if (name == Type1875_a.field16104_s)
		{
			from6 = PayrollRangeText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16105_T)
		{
			from6 = PayrollTotalText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16106_t)
		{
			from6 = PayrollEmptyText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16107_U)
		{
			value = VariantUtils.CreateFrom<Type1678_c.Step>(TourStep);
			return true;
		}
		if (name == Type1875_a.field16108_u)
		{
			value = VariantUtils.CreateFrom<Type2161_B.Step>(TrxStep);
			return true;
		}
		if (name == Type1875_a.field16109_V)
		{
			from7 = TourStrip;
			value = VariantUtils.CreateFrom(in from7);
			return true;
		}
		if (name == Type1875_a.field16110_v)
		{
			from8 = TourPointer;
			value = VariantUtils.CreateFrom(in from8);
			return true;
		}
		if (name == Type1875_a.field16111_W)
		{
			from5 = TourTarget;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1875_a.field16112_w)
		{
			from = TourOnMenu;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16113_X)
		{
			from = CounterMode;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16114_x)
		{
			from9 = CounterPage;
			value = VariantUtils.CreateFrom(in from9);
			return true;
		}
		if (name == Type1875_a.field16115_Y)
		{
			from2 = AcceptButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16116_y)
		{
			from2 = DeclineButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16117_Z)
		{
			from = PacksShown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1875_a.field16118_z)
		{
			from6 = CheckoutTotalText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16119_aA)
		{
			from6 = CheckoutMethodText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16120_aa)
		{
			from6 = CheckoutLine;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16121_aB)
		{
			from6 = CheckoutBillText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16122_ab)
		{
			from6 = CheckoutSaldoText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16123_aC)
		{
			from6 = CheckoutHintText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16124_ac)
		{
			from5 = SaldoRow;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1875_a.field16125_aD)
		{
			from2 = TopUpButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16126_ad)
		{
			from6 = SaldoText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16127_aE)
		{
			from6 = TopUpNote;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16128_ae)
		{
			from2 = SalesToday;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16129_aF)
		{
			from2 = SalesYesterday;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1875_a.field16130_af)
		{
			from10 = SalesDay;
			value = VariantUtils.CreateFrom(in from10);
			return true;
		}
		if (name == Type1875_a.field16131_aG)
		{
			from6 = SalesEmptyText;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1875_a.field16132_ag)
		{
			value = VariantUtils.CreateFrom(in field15839_C);
			return true;
		}
		if (name == Type1875_a.field16133_aH)
		{
			value = VariantUtils.CreateFrom(in field15846_A);
			return true;
		}
		if (name == Type1875_a.field16134_ah)
		{
			value = VariantUtils.CreateFrom(in field15847_a);
			return true;
		}
		if (name == Type1875_a.field16135_aI)
		{
			value = VariantUtils.CreateFrom(in field15848_B);
			return true;
		}
		if (name == Type1875_a.field16136_ai)
		{
			value = VariantUtils.CreateFrom(in field15849_A);
			return true;
		}
		if (name == Type1875_a.field16137_aJ)
		{
			value = VariantUtils.CreateFrom(in field15850_a);
			return true;
		}
		if (name == Type1875_a.field16138_aj)
		{
			value = VariantUtils.CreateFrom(in field15851_A);
			return true;
		}
		if (name == Type1875_a.field16139_aK)
		{
			value = VariantUtils.CreateFrom(in field15852_a);
			return true;
		}
		if (name == Type1875_a.field16140_ak)
		{
			value = VariantUtils.CreateFrom(in field15853_B);
			return true;
		}
		if (name == Type1875_a.field16141_aL)
		{
			value = VariantUtils.CreateFrom(in field15854_b);
			return true;
		}
		if (name == Type1875_a.field16142_al)
		{
			value = VariantUtils.CreateFrom(in field15855_C);
			return true;
		}
		if (name == Type1875_a.field16143_aM)
		{
			value = VariantUtils.CreateFrom(in field15856_c);
			return true;
		}
		if (name == Type1875_a.field16144_am)
		{
			value = VariantUtils.CreateFrom(in field15857_D);
			return true;
		}
		if (name == Type1875_a.field16145_aN)
		{
			value = VariantUtils.CreateFrom(in field15858_d);
			return true;
		}
		if (name == Type1875_a.field16146_an)
		{
			value = VariantUtils.CreateFrom(in field15859_A);
			return true;
		}
		if (name == Type1875_a.field16147_aO)
		{
			value = VariantUtils.CreateFrom(in field15860_a);
			return true;
		}
		if (name == Type1875_a.field16148_ao)
		{
			value = VariantUtils.CreateFrom(in field15861_A);
			return true;
		}
		if (name == Type1875_a.field16149_aP)
		{
			value = VariantUtils.CreateFrom(in field15862_B);
			return true;
		}
		if (name == Type1875_a.field16150_ap)
		{
			value = VariantUtils.CreateFrom(in field15863_A);
			return true;
		}
		if (name == Type1875_a.field16151_aQ)
		{
			value = VariantUtils.CreateFrom(in field15864_A);
			return true;
		}
		if (name == Type1875_a.field16152_aq)
		{
			value = VariantUtils.CreateFrom(in field15865_b);
			return true;
		}
		if (name == Type1875_a.field16153_aR)
		{
			value = VariantUtils.CreateFrom(in field15866_a);
			return true;
		}
		if (name == Type1875_a.field16154_ar)
		{
			value = VariantUtils.CreateFrom(in field15867_a);
			return true;
		}
		if (name == Type1875_a.field16155_aS)
		{
			value = VariantUtils.CreateFrom(in field15870_E);
			return true;
		}
		if (name == Type1875_a.field16156_as)
		{
			value = VariantUtils.CreateFrom(in field15885_c);
			return true;
		}
		if (name == Type1875_a.field16157_aT)
		{
			value = VariantUtils.CreateFrom(in field15886_D);
			return true;
		}
		if (name == Type1875_a.field16158_at)
		{
			value = VariantUtils.CreateFrom(in field15887_d);
			return true;
		}
		if (name == Type1875_a.field16159_aU)
		{
			value = VariantUtils.CreateFrom(in field15888_E);
			return true;
		}
		if (name == Type1875_a.field16160_au)
		{
			value = VariantUtils.CreateFrom(in field15889_e);
			return true;
		}
		if (name == Type1875_a.field16161_aV)
		{
			value = VariantUtils.CreateFrom(in field15890_F);
			return true;
		}
		if (name == Type1875_a.field16162_av)
		{
			value = VariantUtils.CreateFrom(in field15891_f);
			return true;
		}
		if (name == Type1875_a.field16163_aW)
		{
			value = VariantUtils.CreateFrom(in field15892_G);
			return true;
		}
		if (name == Type1875_a.field16164_aw)
		{
			value = VariantUtils.CreateFrom(in field15894_a);
			return true;
		}
		if (name == Type1875_a.field16165_aX)
		{
			value = VariantUtils.CreateFrom(in field15895_A);
			return true;
		}
		if (name == Type1875_a.field16166_ax)
		{
			value = VariantUtils.CreateFrom(in field15896_A);
			return true;
		}
		if (name == Type1875_a.field16167_aY)
		{
			value = VariantUtils.CreateFrom(in field15898_B);
			return true;
		}
		if (name == Type1875_a.field16168_ay)
		{
			value = VariantUtils.CreateFrom(in field15899_A);
			return true;
		}
		if (name == Type1875_a.field16169_aZ)
		{
			value = VariantUtils.CreateFrom(in field15902_C);
			return true;
		}
		if (name == Type1875_a.field16170_az)
		{
			value = VariantUtils.CreateFrom(in field15903_G);
			return true;
		}
		if (name == Type1875_a.field16171_BA)
		{
			value = VariantUtils.CreateFrom(in field15905_D);
			return true;
		}
		if (name == Type1875_a.field16172_Ba)
		{
			value = VariantUtils.CreateFrom(in field15929_g);
			return true;
		}
		if (name == Type1875_a.field16173_BB)
		{
			value = VariantUtils.CreateFrom(in field15930_g);
			return true;
		}
		if (name == Type1875_a.field16174_Bb)
		{
			value = VariantUtils.CreateFrom(in field15931_H);
			return true;
		}
		if (name == Type1875_a.field16175_BC)
		{
			value = VariantUtils.CreateFrom(in field15936_h);
			return true;
		}
		if (name == Type1875_a.field16176_Bc)
		{
			value = VariantUtils.CreateFrom(in field15937_I);
			return true;
		}
		if (name == Type1875_a.field16177_BD)
		{
			value = VariantUtils.CreateFrom(in field15938_i);
			return true;
		}
		if (name == Type1875_a.field16178_Bd)
		{
			value = VariantUtils.CreateFrom(in field15939_J);
			return true;
		}
		if (name == Type1875_a.field16179_BE)
		{
			value = VariantUtils.CreateFrom(in field15940_j);
			return true;
		}
		if (name == Type1875_a.field16180_Be)
		{
			value = VariantUtils.CreateFrom(in field15941_B);
			return true;
		}
		if (name == Type1875_a.field16181_BF)
		{
			value = VariantUtils.CreateFrom(in field15942_a);
			return true;
		}
		if (name == Type1875_a.field16182_Bf)
		{
			value = VariantUtils.CreateFrom(in field15943_a);
			return true;
		}
		if (name == Type1875_a.field16183_BG)
		{
			value = VariantUtils.CreateFrom(in field15945_D);
			return true;
		}
		if (name == Type1875_a.field16184_Bg)
		{
			value = VariantUtils.CreateFrom(in field15950_K);
			return true;
		}
		if (name == Type1875_a.field16185_BH)
		{
			value = VariantUtils.CreateFrom(in field15951_k);
			return true;
		}
		if (name == Type1875_a.field16186_Bh)
		{
			GodotObject[] array = field15953_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1875_a.field16187_BI)
		{
			GodotObject[] array = field15954_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1875_a.field16188_Bi)
		{
			GodotObject[] array = field15955_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1875_a.field16189_BJ)
		{
			GodotObject[] array = field15956_a;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1875_a.field16190_Bj)
		{
			value = VariantUtils.CreateFrom(in field15957_H);
			return true;
		}
		if (name == Type1875_a.field16191_BK)
		{
			value = VariantUtils.CreateFrom(in field15958_h);
			return true;
		}
		if (name == Type1875_a.field16192_Bk)
		{
			value = VariantUtils.CreateFrom(in field15959_I);
			return true;
		}
		if (name == Type1875_a.field16193_BL)
		{
			value = VariantUtils.CreateFrom(in field15960_i);
			return true;
		}
		if (name == Type1875_a.field16194_Bl)
		{
			value = VariantUtils.CreateFrom(in field15961_d);
			return true;
		}
		if (name == Type1875_a.field16195_BM)
		{
			value = VariantUtils.CreateFrom(in field15962_E);
			return true;
		}
		if (name == Type1875_a.field16196_Bm)
		{
			value = VariantUtils.CreateFrom(in field15963_e);
			return true;
		}
		if (name == Type1875_a.field16197_BN)
		{
			value = VariantUtils.CreateFrom(in field15970_J);
			return true;
		}
		if (name == Type1875_a.field16198_Bn)
		{
			value = VariantUtils.CreateFrom(in field15971_j);
			return true;
		}
		if (name == Type1875_a.field16199_BO)
		{
			GodotObject[] array = field15975_a;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1875_a.field16200_Bo)
		{
			GodotObject[] array = field15976_B;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type1875_a.field16201_BP)
		{
			value = VariantUtils.CreateFrom(in field15977_K);
			return true;
		}
		if (name == Type1875_a.field16202_Bp)
		{
			value = VariantUtils.CreateFrom(in field15978_L);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1875_a.field16132_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16067_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16068_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16133_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16134_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16135_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16136_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16137_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16138_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16139_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16140_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16141_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16142_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16143_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16144_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16145_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16146_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16147_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16148_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16149_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16150_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16151_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16152_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16153_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16154_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16155_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16069_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16070_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16071_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16072_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16073_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16074_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16075_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16076_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16077_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16078_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16079_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16080_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16081_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16082_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16083_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16084_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16085_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16156_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16157_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16158_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16159_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16160_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16161_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16162_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16163_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16164_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16165_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16166_ax, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16167_aY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16168_ay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16086_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16087_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16088_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16089_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16169_aZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16170_az, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16090_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16171_BA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16091_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16092_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16093_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16094_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16095_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16096_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16097_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16098_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16099_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16100_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16101_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16102_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16103_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16104_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16105_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16106_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16172_Ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16173_BB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16174_Bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16175_BC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16176_Bc, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16177_BD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16178_Bd, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16179_BE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16180_Be, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16181_BF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16182_Bf, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16183_BG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16107_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16108_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16109_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16110_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16111_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16112_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16184_Bg, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16185_BH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1875_a.field16186_Bh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1875_a.field16187_BI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1875_a.field16188_Bi, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1875_a.field16189_BJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16190_Bj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16191_BK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16192_Bk, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16193_BL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16194_Bl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16195_BM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16196_Bm, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16113_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16114_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16115_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16116_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16117_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16118_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16119_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16120_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16121_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16122_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16123_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16197_BN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16198_Bn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16124_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16125_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16126_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16127_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1875_a.field16199_BO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type1875_a.field16200_Bo, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16201_BP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1875_a.field16202_Bp, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16128_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1875_a.field16129_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1875_a.field16130_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1875_a.field16131_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1875_a.field16067_A, Variant.From<bool>(Shown));
		P_0.AddProperty(Type1875_a.field16068_a, Variant.From<bool>(Smart));
		P_0.AddProperty(Type1875_a.field16069_B, Variant.From<Type1893_G>(ReturButton));
		P_0.AddProperty(Type1875_a.field16071_C, Variant.From<Type1893_G>(FilterAll));
		P_0.AddProperty(Type1875_a.field16072_c, Variant.From<Type1893_G>(FilterLow));
		P_0.AddProperty(Type1875_a.field16073_D, Variant.From<Type1893_G>(OrderAllButton));
		P_0.AddProperty(Type1875_a.field16074_d, Variant.From<Type1893_G>(SourceOri));
		P_0.AddProperty(Type1875_a.field16075_E, Variant.From<Type1893_G>(SourceKw));
		P_0.AddProperty(Type1875_a.field16076_e, Variant.From<Type1893_G>(CloseButton));
		P_0.AddProperty(Type1875_a.field16077_F, Variant.From<Label>(SiteLabel));
		P_0.AddProperty(Type1875_a.field16078_f, Variant.From<ScrollContainer>(ListScroll));
		P_0.AddProperty(Type1875_a.field16079_G, Variant.From<Label>(EmptyLabel));
		P_0.AddProperty(Type1875_a.field16080_g, Variant.From<Label>(LaterNote));
		P_0.AddProperty(Type1875_a.field16081_H, Variant.From<Control>(Wordmark));
		P_0.AddProperty(Type1875_a.field16082_h, Variant.From<bool>(LowOnly));
		P_0.AddProperty(Type1875_a.field16086_j, Variant.From<Type1963_P.Step>(GuideStep));
		P_0.AddProperty(Type1875_a.field16090_l, Variant.From<Control>(CashChip));
		P_0.AddProperty(Type1875_a.field16093_N, Variant.From<PosPage>(Page));
		P_0.AddProperty(Type1875_a.field16094_n, Variant.From<Type1893_G>(MenuButton));
		P_0.AddProperty(Type1875_a.field16097_P, Variant.From<string>(AttendanceNote));
		P_0.AddProperty(Type1875_a.field16098_p, Variant.From<string>(LeaveTomorrowText));
		P_0.AddProperty(Type1875_a.field16099_Q, Variant.From<string>(LeavePendingText));
		P_0.AddProperty(Type1875_a.field16100_q, Variant.From<string>(LeaveEmptyText));
		P_0.AddProperty(Type1875_a.field16101_R, Variant.From<Type1893_G>(WeekThis));
		P_0.AddProperty(Type1875_a.field16102_r, Variant.From<Type1893_G>(WeekLast));
		P_0.AddProperty(Type1875_a.field16103_S, Variant.From<int>(PayrollWeek));
		P_0.AddProperty(Type1875_a.field16104_s, Variant.From<string>(PayrollRangeText));
		P_0.AddProperty(Type1875_a.field16105_T, Variant.From<string>(PayrollTotalText));
		P_0.AddProperty(Type1875_a.field16106_t, Variant.From<string>(PayrollEmptyText));
		P_0.AddProperty(Type1875_a.field16107_U, Variant.From<Type1678_c.Step>(TourStep));
		P_0.AddProperty(Type1875_a.field16108_u, Variant.From<Type2161_B.Step>(TrxStep));
		P_0.AddProperty(Type1875_a.field16115_Y, Variant.From<Type1893_G>(AcceptButton));
		P_0.AddProperty(Type1875_a.field16116_y, Variant.From<Type1893_G>(DeclineButton));
		P_0.AddProperty(Type1875_a.field16124_ac, Variant.From<Control>(SaldoRow));
		P_0.AddProperty(Type1875_a.field16125_aD, Variant.From<Type1893_G>(TopUpButton));
		P_0.AddProperty(Type1875_a.field16128_ae, Variant.From<Type1893_G>(SalesToday));
		P_0.AddProperty(Type1875_a.field16129_aF, Variant.From<Type1893_G>(SalesYesterday));
		P_0.AddProperty(Type1875_a.field16130_af, Variant.From<int>(SalesDay));
		P_0.AddProperty(Type1875_a.field16131_aG, Variant.From<string>(SalesEmptyText));
		P_0.AddProperty(Type1875_a.field16132_ag, Variant.From(in field15839_C));
		P_0.AddProperty(Type1875_a.field16133_aH, Variant.From(in field15846_A));
		P_0.AddProperty(Type1875_a.field16134_ah, Variant.From(in field15847_a));
		P_0.AddProperty(Type1875_a.field16135_aI, Variant.From(in field15848_B));
		P_0.AddProperty(Type1875_a.field16136_ai, Variant.From(in field15849_A));
		P_0.AddProperty(Type1875_a.field16137_aJ, Variant.From(in field15850_a));
		P_0.AddProperty(Type1875_a.field16138_aj, Variant.From(in field15851_A));
		P_0.AddProperty(Type1875_a.field16139_aK, Variant.From(in field15852_a));
		P_0.AddProperty(Type1875_a.field16140_ak, Variant.From(in field15853_B));
		P_0.AddProperty(Type1875_a.field16141_aL, Variant.From(in field15854_b));
		P_0.AddProperty(Type1875_a.field16142_al, Variant.From(in field15855_C));
		P_0.AddProperty(Type1875_a.field16143_aM, Variant.From(in field15856_c));
		P_0.AddProperty(Type1875_a.field16144_am, Variant.From(in field15857_D));
		P_0.AddProperty(Type1875_a.field16145_aN, Variant.From(in field15858_d));
		P_0.AddProperty(Type1875_a.field16146_an, Variant.From(in field15859_A));
		P_0.AddProperty(Type1875_a.field16147_aO, Variant.From(in field15860_a));
		P_0.AddProperty(Type1875_a.field16148_ao, Variant.From(in field15861_A));
		P_0.AddProperty(Type1875_a.field16149_aP, Variant.From(in field15862_B));
		P_0.AddProperty(Type1875_a.field16150_ap, Variant.From(in field15863_A));
		P_0.AddProperty(Type1875_a.field16151_aQ, Variant.From(in field15864_A));
		P_0.AddProperty(Type1875_a.field16152_aq, Variant.From(in field15865_b));
		P_0.AddProperty(Type1875_a.field16153_aR, Variant.From(in field15866_a));
		P_0.AddProperty(Type1875_a.field16154_ar, Variant.From(in field15867_a));
		P_0.AddProperty(Type1875_a.field16155_aS, Variant.From(in field15870_E));
		P_0.AddProperty(Type1875_a.field16156_as, Variant.From(in field15885_c));
		P_0.AddProperty(Type1875_a.field16157_aT, Variant.From(in field15886_D));
		P_0.AddProperty(Type1875_a.field16158_at, Variant.From(in field15887_d));
		P_0.AddProperty(Type1875_a.field16159_aU, Variant.From(in field15888_E));
		P_0.AddProperty(Type1875_a.field16160_au, Variant.From(in field15889_e));
		P_0.AddProperty(Type1875_a.field16161_aV, Variant.From(in field15890_F));
		P_0.AddProperty(Type1875_a.field16162_av, Variant.From(in field15891_f));
		P_0.AddProperty(Type1875_a.field16163_aW, Variant.From(in field15892_G));
		P_0.AddProperty(Type1875_a.field16164_aw, Variant.From(in field15894_a));
		P_0.AddProperty(Type1875_a.field16165_aX, Variant.From(in field15895_A));
		P_0.AddProperty(Type1875_a.field16166_ax, Variant.From(in field15896_A));
		P_0.AddProperty(Type1875_a.field16167_aY, Variant.From(in field15898_B));
		P_0.AddProperty(Type1875_a.field16168_ay, Variant.From(in field15899_A));
		P_0.AddProperty(Type1875_a.field16169_aZ, Variant.From(in field15902_C));
		P_0.AddProperty(Type1875_a.field16170_az, Variant.From(in field15903_G));
		P_0.AddProperty(Type1875_a.field16171_BA, Variant.From(in field15905_D));
		P_0.AddProperty(Type1875_a.field16172_Ba, Variant.From(in field15929_g));
		P_0.AddProperty(Type1875_a.field16173_BB, Variant.From(in field15930_g));
		P_0.AddProperty(Type1875_a.field16174_Bb, Variant.From(in field15931_H));
		P_0.AddProperty(Type1875_a.field16175_BC, Variant.From(in field15936_h));
		P_0.AddProperty(Type1875_a.field16176_Bc, Variant.From(in field15937_I));
		P_0.AddProperty(Type1875_a.field16177_BD, Variant.From(in field15938_i));
		P_0.AddProperty(Type1875_a.field16178_Bd, Variant.From(in field15939_J));
		P_0.AddProperty(Type1875_a.field16179_BE, Variant.From(in field15940_j));
		P_0.AddProperty(Type1875_a.field16180_Be, Variant.From(in field15941_B));
		P_0.AddProperty(Type1875_a.field16181_BF, Variant.From(in field15942_a));
		P_0.AddProperty(Type1875_a.field16182_Bf, Variant.From(in field15943_a));
		P_0.AddProperty(Type1875_a.field16183_BG, Variant.From(in field15945_D));
		P_0.AddProperty(Type1875_a.field16184_Bg, Variant.From(in field15950_K));
		P_0.AddProperty(Type1875_a.field16185_BH, Variant.From(in field15951_k));
		P_0.AddProperty(Type1875_a.field16190_Bj, Variant.From(in field15957_H));
		P_0.AddProperty(Type1875_a.field16191_BK, Variant.From(in field15958_h));
		P_0.AddProperty(Type1875_a.field16192_Bk, Variant.From(in field15959_I));
		P_0.AddProperty(Type1875_a.field16193_BL, Variant.From(in field15960_i));
		P_0.AddProperty(Type1875_a.field16194_Bl, Variant.From(in field15961_d));
		P_0.AddProperty(Type1875_a.field16195_BM, Variant.From(in field15962_E));
		P_0.AddProperty(Type1875_a.field16196_Bm, Variant.From(in field15963_e));
		P_0.AddProperty(Type1875_a.field16197_BN, Variant.From(in field15970_J));
		P_0.AddProperty(Type1875_a.field16198_Bn, Variant.From(in field15971_j));
		P_0.AddProperty(Type1875_a.field16201_BP, Variant.From(in field15977_K));
		P_0.AddProperty(Type1875_a.field16202_Bp, Variant.From(in field15978_L));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1875_a.field16067_A, out var value))
		{
			Shown = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16068_a, out var value2))
		{
			Smart = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16069_B, out var value3))
		{
			ReturButton = value3.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16071_C, out var value4))
		{
			FilterAll = value4.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16072_c, out var value5))
		{
			FilterLow = value5.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16073_D, out var value6))
		{
			OrderAllButton = value6.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16074_d, out var value7))
		{
			SourceOri = value7.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16075_E, out var value8))
		{
			SourceKw = value8.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16076_e, out var value9))
		{
			CloseButton = value9.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16077_F, out var value10))
		{
			SiteLabel = value10.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16078_f, out var value11))
		{
			ListScroll = value11.As<ScrollContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16079_G, out var value12))
		{
			EmptyLabel = value12.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16080_g, out var value13))
		{
			LaterNote = value13.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16081_H, out var value14))
		{
			Wordmark = value14.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16082_h, out var value15))
		{
			LowOnly = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16086_j, out var value16))
		{
			GuideStep = value16.As<Type1963_P.Step>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16090_l, out var value17))
		{
			CashChip = value17.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16093_N, out var value18))
		{
			Page = value18.As<PosPage>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16094_n, out var value19))
		{
			MenuButton = value19.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16097_P, out var value20))
		{
			AttendanceNote = value20.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16098_p, out var value21))
		{
			LeaveTomorrowText = value21.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16099_Q, out var value22))
		{
			LeavePendingText = value22.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16100_q, out var value23))
		{
			LeaveEmptyText = value23.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16101_R, out var value24))
		{
			WeekThis = value24.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16102_r, out var value25))
		{
			WeekLast = value25.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16103_S, out var value26))
		{
			PayrollWeek = value26.As<int>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16104_s, out var value27))
		{
			PayrollRangeText = value27.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16105_T, out var value28))
		{
			PayrollTotalText = value28.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16106_t, out var value29))
		{
			PayrollEmptyText = value29.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16107_U, out var value30))
		{
			TourStep = value30.As<Type1678_c.Step>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16108_u, out var value31))
		{
			TrxStep = value31.As<Type2161_B.Step>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16115_Y, out var value32))
		{
			AcceptButton = value32.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16116_y, out var value33))
		{
			DeclineButton = value33.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16124_ac, out var value34))
		{
			SaldoRow = value34.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16125_aD, out var value35))
		{
			TopUpButton = value35.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16128_ae, out var value36))
		{
			SalesToday = value36.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16129_aF, out var value37))
		{
			SalesYesterday = value37.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16130_af, out var value38))
		{
			SalesDay = value38.As<int>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16131_aG, out var value39))
		{
			SalesEmptyText = value39.As<string>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16132_ag, out var value40))
		{
			field15839_C = value40.As<float>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16133_aH, out var value41))
		{
			field15846_A = value41.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16134_ah, out var value42))
		{
			field15847_a = value42.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16135_aI, out var value43))
		{
			field15848_B = value43.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16136_ai, out var value44))
		{
			field15849_A = value44.As<MarginContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16137_aJ, out var value45))
		{
			field15850_a = value45.As<MarginContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16138_aj, out var value46))
		{
			field15851_A = value46.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16139_aK, out var value47))
		{
			field15852_a = value47.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16140_ak, out var value48))
		{
			field15853_B = value48.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16141_aL, out var value49))
		{
			field15854_b = value49.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16142_al, out var value50))
		{
			field15855_C = value50.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16143_aM, out var value51))
		{
			field15856_c = value51.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16144_am, out var value52))
		{
			field15857_D = value52.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16145_aN, out var value53))
		{
			field15858_d = value53.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16146_an, out var value54))
		{
			field15859_A = value54.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16147_aO, out var value55))
		{
			field15860_a = value55.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16148_ao, out var value56))
		{
			field15861_A = value56.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16149_aP, out var value57))
		{
			field15862_B = value57.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16150_ap, out var value58))
		{
			field15863_A = value58.As<long>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16151_aQ, out var value59))
		{
			field15864_A = value59.As<int>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16152_aq, out var value60))
		{
			field15865_b = value60.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16153_aR, out var value61))
		{
			field15866_a = value61.As<long>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16154_ar, out var value62))
		{
			field15867_a = value62.As<int>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16155_aS, out var value63))
		{
			field15870_E = value63.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16156_as, out var value64))
		{
			field15885_c = value64.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16157_aT, out var value65))
		{
			field15886_D = value65.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16158_at, out var value66))
		{
			field15887_d = value66.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16159_aU, out var value67))
		{
			field15888_E = value67.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16160_au, out var value68))
		{
			field15889_e = value68.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16161_aV, out var value69))
		{
			field15890_F = value69.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16162_av, out var value70))
		{
			field15891_f = value70.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16163_aW, out var value71))
		{
			field15892_G = value71.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16164_aw, out var value72))
		{
			field15894_a = value72.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16165_aX, out var value73))
		{
			field15895_A = value73.As<Type1689_d>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16166_ax, out var value74))
		{
			field15896_A = value74.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16167_aY, out var value75))
		{
			field15898_B = value75.As<int>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16168_ay, out var value76))
		{
			field15899_A = value76.As<ulong>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16169_aZ, out var value77))
		{
			field15902_C = value77.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16170_az, out var value78))
		{
			field15903_G = value78.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16171_BA, out var value79))
		{
			field15905_D = value79.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16172_Ba, out var value80))
		{
			field15929_g = value80.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16173_BB, out var value81))
		{
			field15930_g = value81.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16174_Bb, out var value82))
		{
			field15931_H = value82.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16175_BC, out var value83))
		{
			field15936_h = value83.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16176_Bc, out var value84))
		{
			field15937_I = value84.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16177_BD, out var value85))
		{
			field15938_i = value85.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16178_Bd, out var value86))
		{
			field15939_J = value86.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16179_BE, out var value87))
		{
			field15940_j = value87.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16180_Be, out var value88))
		{
			field15941_B = value88.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16181_BF, out var value89))
		{
			field15942_a = value89.As<Type1689_d>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16182_Bf, out var value90))
		{
			field15943_a = value90.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16183_BG, out var value91))
		{
			field15945_D = value91.As<int>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16184_Bg, out var value92))
		{
			field15950_K = value92.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16185_BH, out var value93))
		{
			field15951_k = value93.As<bool>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16190_Bj, out var value94))
		{
			field15957_H = value94.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16191_BK, out var value95))
		{
			field15958_h = value95.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16192_Bk, out var value96))
		{
			field15959_I = value96.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16193_BL, out var value97))
		{
			field15960_i = value97.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16194_Bl, out var value98))
		{
			field15961_d = value98.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16195_BM, out var value99))
		{
			field15962_E = value99.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16196_Bm, out var value100))
		{
			field15963_e = value100.As<Control>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16197_BN, out var value101))
		{
			field15970_J = value101.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16198_Bn, out var value102))
		{
			field15971_j = value102.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16201_BP, out var value103))
		{
			field15977_K = value103.As<Label>();
		}
		if (P_0.TryGetProperty(Type1875_a.field16202_Bp, out var value104))
		{
			field15978_L = value104.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method16691_q()
	{
		base.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
	}

	[CompilerGenerated]
	private bool Method16692_R()
	{
		if (Shown && base.AcceptsKeys && Page == PosPage.Stock && field15897_A != null && GuideStep != Type1963_P.Step.None)
		{
			return Time.GetTicksMsec() - field15899_A >= 320;
		}
		return false;
	}

	[CompilerGenerated]
	private void Method16693_r()
	{
		field15846_A.PivotOffset = field15846_A.Size / 2f;
	}

	[CompilerGenerated]
	private void Method16694_S()
	{
		if (GodotObject.IsInstanceValid(this) && IsInsideTree())
		{
			field15846_A.PivotOffset = field15846_A.Size / 2f;
			Tween tween = field15846_A.CreateTween().SetParallel();
			float num = Mathf.Max(0f, field15839_C);
			tween.TweenProperty(field15846_A, "modulate:a", 1f, 0.1599999964237213).SetDelay(num);
			tween.TweenProperty(field15846_A, "scale", Vector2.One, 0.2199999988079071).SetDelay(num).SetTrans(Tween.TransitionType.Cubic)
				.SetEase(Tween.EaseType.Out);
			tween.Chain().TweenCallback(Callable.From(delegate
			{
				Method16525_A(int.MaxValue);
				Shown = true;
				field15847_a.MouseFilter = MouseFilterEnum.Ignore;
			}));
		}
	}

	[CompilerGenerated]
	private void Method16695_s()
	{
		Method16525_A(int.MaxValue);
		Shown = true;
		field15847_a.MouseFilter = MouseFilterEnum.Ignore;
	}

	[CompilerGenerated]
	private void Method16696_a(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			Method16514_C();
		}
	}

	[CompilerGenerated]
	private void Method16697_T()
	{
		Method16519_B(false);
	}

	[CompilerGenerated]
	private void Method16698_t()
	{
		Method16519_B(true);
	}

	[CompilerGenerated]
	private void Method16699_U()
	{
		Method16521_C(!field15865_b);
	}

	[CompilerGenerated]
	private void Method16700_u()
	{
		Method16520_b(false);
	}

	[CompilerGenerated]
	private void Method16701_V()
	{
		Method16520_b(true);
	}

	[CompilerGenerated]
	private void Method16702_v()
	{
		Method16589_c((Page != PosPage.Menu) ? PosPage.Menu : PosPage.Stock);
	}

	[CompilerGenerated]
	private void Method16703_A(PosPage P_0, string P_1, Color? P_2 = null)
	{
		if (field15923_A.TryGetValue(P_0, out var value))
		{
			if (value.Text != P_1)
			{
				value.Text = P_1;
			}
			value.AddThemeColorOverride("font_color", P_2 ?? Type1872_l.field15821_C);
		}
	}

	[CompilerGenerated]
	private void Method16704_W()
	{
		Method16608_D(false);
	}

	[CompilerGenerated]
	private void Method16705_w()
	{
		Method16608_D(true);
	}

	[CompilerGenerated]
	private bool Method16706_X()
	{
		if (Shown && base.AcceptsKeys && (TourStep != Type1678_c.Step.None || TrxStep != Type2161_B.Step.None))
		{
			return Time.GetTicksMsec() - field15899_A >= 320;
		}
		return false;
	}

	[CompilerGenerated]
	private Vector2 Method16707_a(Rect2 P_0)
	{
		if (!TourOnMenu)
		{
			return Vector2.Up;
		}
		return Vector2.Right;
	}

	[CompilerGenerated]
	private void Method16708_x()
	{
		Method16656_D(-1);
	}

	[CompilerGenerated]
	private void Method16709_Y()
	{
		Method16656_D(-1);
	}

	[CompilerGenerated]
	private void Method16710_y()
	{
		if (GodotObject.IsInstanceValid(this) && !base.IsClosing)
		{
			Method14116_C();
		}
	}

	[CompilerGenerated]
	private void Method16711_Z()
	{
		Method16679_d(false);
	}

	[CompilerGenerated]
	private void Method16712_z()
	{
		Method16679_d(true);
	}
}
