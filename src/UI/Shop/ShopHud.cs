using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_L;
using Recovered_Q;
using Recovered_R;
using Recovered_T;
using Recovered_U;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_l;
using Recovered_r;
using Recovered_t;
using ServisJaya;

namespace Recovered_D;

[ScriptPath("res://src/UI/Shop/ShopHud.cs")]
public partial class ShopHud : Control
{
	public class Type2025_A : MethodName
	{
		public static readonly StringName field17046_A = "_Ready";

		public static readonly StringName field17047_a = "_ExitTree";

		public static readonly StringName field17048_B = "OnLetterArrived";

		public static readonly StringName field17049_b = "PlayIntro";

		public static readonly StringName field17050_C = "SetPin";

		public static readonly StringName field17051_c = "ApplyIntro";

		public static readonly StringName field17052_D = "OnSafeArea";

		public static readonly StringName field17053_d = "_Process";

		public static readonly StringName field17054_E = "StepBackForDialogs";

		public static readonly StringName field17055_e = "PublishObstacles";

		public static readonly StringName field17056_F = "OnNavHover";

		public static readonly StringName field17057_f = "HideTip";

		public static readonly StringName field17058_G = "NavTipText";

		public static readonly StringName field17059_g = "_UnhandledKeyInput";

		public static readonly StringName field17060_H = "TogglePause";

		public static readonly StringName field17061_h = "SetSpeed";

		public static readonly StringName field17062_I = "ToggleShopOpen";

		public static readonly StringName field17063_i = "OnNav";

		public static readonly StringName field17064_J = "OpenJobBoard";

		public static readonly StringName field17065_j = "OpenLedger";

		public static readonly StringName field17066_K = "OpenCashBook";

		public static readonly StringName field17067_k = "OnHotspot";

		public static readonly StringName field17068_L = "OnDayStarted";

		public static readonly StringName field17069_l = "ResetFeedback";

		public static readonly StringName field17070_M = "OnGameOver";

		public static readonly StringName field17071_m = "OnSpeedChanged";

		public static readonly StringName field17072_N = "OnShopOpenChanged";

		public static readonly StringName field17073_n = "StepAnnounce";

		public static readonly StringName field17074_O = "OnMoney";

		public static readonly StringName field17075_o = "FloatMoney";

		public static readonly StringName field17076_P = "FlushMoney";

		public static readonly StringName field17077_p = "OnReputation";

		public static readonly StringName field17078_Q = "OnXp";

		public static readonly StringName field17079_q = "FlushProgressTicks";

		public static readonly StringName field17080_R = "Float";

		public static readonly StringName field17081_r = "OnLevelUp";

		public static readonly StringName field17082_S = "AddLoftGuide";

		public static readonly StringName field17083_s = "LoftGuideSide";

		public static readonly StringName field17084_T = "OnLoftHotspot";

		public static readonly StringName field17085_t = "BeginNight";

		public static readonly StringName field17086_U = "ToggleFloor";

		public static readonly StringName field17087_u = "AddOutsideBadge";

		public static readonly StringName field17088_V = "OutsideName";

		public static readonly StringName field17089_v = "OutsideTip";

		public static readonly StringName field17090_W = "MarkOutsideMet";

		public static readonly StringName field17091_w = "OnOutsidePressed";

		public static readonly StringName field17092_X = "SubscribePos";

		public static readonly StringName field17093_x = "UnsubscribePos";

		public static readonly StringName field17094_Y = "OnPosStock";

		public static readonly StringName field17095_y = "OnPosTool";

		public static readonly StringName field17096_Z = "OnPosChanged";

		public static readonly StringName field17097_z = "PosNavStale";

		public static readonly StringName field17098_aA = "AddPosPointer";

		public static readonly StringName field17099_aa = "PosTipText";

		public static readonly StringName field17100_aB = "OpenPos";
	}

	public class Type2026_a : PropertyName
	{
		public static readonly StringName field17101_A = "MenuButton";

		public static readonly StringName field17102_a = "CameraButton";

		public static readonly StringName field17103_B = "CameraButtonShown";

		public static readonly StringName field17104_b = "WalletPanel";

		public static readonly StringName field17105_C = "ClockPanel";

		public static readonly StringName field17106_c = "SignControl";

		public static readonly StringName field17107_D = "BenchNavButton";

		public static readonly StringName field17108_d = "Interactive";

		public static readonly StringName field17109_E = "PrepGuideShown";

		public static readonly StringName field17110_e = "PrepArrow";

		public static readonly StringName field17111_F = "TicketsTop";

		public static readonly StringName field17112_f = "LoftArrow";

		public static readonly StringName field17113_G = "LoftGuideShown";

		public static readonly StringName field17114_g = "OutsideButton";

		public static readonly StringName field17115_H = "OutsideGuest";

		public static readonly StringName field17116_h = "PosNavButton";

		public static readonly StringName field17117_I = "PosButtonShown";

		public static readonly StringName field17118_i = "PosGuideShown";

		public static readonly StringName field17119_J = "PosArrow";

		public static readonly StringName field17120_j = "PosArrowWord";

		public static readonly StringName field17121_K = "UpgradeNavButton";

		public static readonly StringName field17122_k = "UpgradeGuideShown";

		public static readonly StringName field17123_L = "UpgradeArrow";

		public static readonly StringName field17124_l = "UpgradeArrowWord";

		public static readonly StringName field17125_M = "CounterNavButton";

		public static readonly StringName field17126_m = "_topLeft";

		public static readonly StringName field17127_N = "_clock";

		public static readonly StringName field17128_n = "_speed";

		public static readonly StringName field17129_O = "_menuButton";

		public static readonly StringName field17130_o = "_cameraButton";

		public static readonly StringName field17131_P = "_wallet";

		public static readonly StringName field17132_p = "_strip";

		public static readonly StringName field17133_Q = "_tickets";

		public static readonly StringName field17134_q = "_nav";

		public static readonly StringName field17135_R = "_prompt";

		public static readonly StringName field17136_r = "_tip";

		public static readonly StringName field17137_S = "_fx";

		public static readonly StringName field17138_s = "_tipId";

		public static readonly StringName field17139_T = "_tipButton";

		public static readonly StringName field17140_t = "_navJobs";

		public static readonly StringName field17141_U = "_navShelf";

		public static readonly StringName field17142_u = "_navPcDesign";

		public static readonly StringName field17143_V = "_navMissing";

		public static readonly StringName field17144_v = "_lastSpeed";

		public static readonly StringName field17145_W = "_slowTimer";

		public static readonly StringName field17146_w = "_tipTimer";

		public static readonly StringName field17147_X = "_cardTimer";

		public static readonly StringName field17148_x = "_floatCool";

		public static readonly StringName field17149_Y = "_flushTimer";

		public static readonly StringName field17150_y = "_levelDelay";

		public static readonly StringName field17151_Z = "_intro";

		public static readonly StringName field17152_z = "_tipIndex";

		public static readonly StringName field17153_aA = "_floatSlot";

		public static readonly StringName field17154_aa = "_repAccum";

		public static readonly StringName field17155_aB = "_xpAccum";

		public static readonly StringName field17156_ab = "_moneyAccum";

		public static readonly StringName field17157_aC = "_moneyEvents";

		public static readonly StringName field17158_ac = "_moneyReason";

		public static readonly StringName field17159_aD = "_banner";

		public static readonly StringName field17160_ad = "_prepPointer";

		public static readonly StringName field17161_aE = "_announceWait";

		public static readonly StringName field17162_ae = "_stairsPointer";

		public static readonly StringName field17163_aF = "_loftStory";

		public static readonly StringName field17164_af = "_outside";

		public static readonly StringName field17165_aG = "_outsideId";

		public static readonly StringName field17166_ag = "_outsideMetId";

		public static readonly StringName field17167_aH = "_outsideMetDay";

		public static readonly StringName field17168_ah = "_posDirty";

		public static readonly StringName field17169_aI = "_posStale";

		public static readonly StringName field17170_ai = "_posLow";

		public static readonly StringName field17171_aJ = "_posPointer";

		public static readonly StringName field17172_aj = "_upgradePointer";
	}

	public class Type2027_B : SignalName
	{
	}

	[CompilerGenerated]
	private sealed class Type2031_D
	{
		public ShopHud field17183_A;

		public Type1218_G field17184_A;

		public Type1276_K[] field17185_A;


		internal void Method17751_A(int P_0)
		{
			Type2032_d type2032_d = new Type2032_d
			{
				field17188_A = this,
				field17187_A = P_0
			};
			if (GodotObject.IsInstanceValid(field17183_A) && Type841_x.Sim == field17184_A)
			{
				StoryCardDialog storyCardDialog = new StoryCardDialog(field17185_A[type2032_d.field17187_A]);
				storyCardDialog.A(type2032_d.Method17754_A);
				storyCardDialog.Method14110_B();
			}
		}

		internal void Method17752_A()
		{
			if (GodotObject.IsInstanceValid(field17183_A) && field17183_A.Interactive)
			{
				Type841_x.Root.Method6489_g();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Type2032_d
	{
		public int field17187_A;

		public Type2031_D field17188_A;


		internal void Method17754_A()
		{
			if (field17187_A + 1 < field17188_A.field17185_A.Length)
			{
				Callable.From(delegate
				{
					field17188_A.Method17751_A(field17187_A + 1);
				}).CallDeferred();
			}
			else
			{
				Callable.From(field17188_A.Method17752_A).CallDeferred();
			}
		}

		internal void Method17755_a()
		{
			field17188_A.Method17751_A(field17187_A + 1);
		}
	}

	[CompilerGenerated]
	private sealed class Type2033_E
	{
		public Type1218_G field17190_A;

		public Type1276_K[] field17191_A;

		internal void Method17757_A()
		{
			Callable.From(delegate
			{
				if (Type841_x.Sim == field17190_A && Type841_x.Root != null && field17190_A.NightActive)
				{
					Type841_x.Root.Method6489_g();
					Type814_X.Method6302_A(Type870_c.Method6859_A("Malam di lantai atas sampai {0}. Tombol Tutup Toko mengakhiri hari kapan saja.", Type1077_y.Method10143_A(1320f)), ToastKind.Info, "night");
				}
			}).CallDeferred();
		}

		internal void Method17758_a()
		{
			if (Type841_x.Sim == field17190_A && Type841_x.Root != null && field17190_A.NightActive)
			{
				Type841_x.Root.Method6489_g();
				Type814_X.Method6302_A(Type870_c.Method6859_A("Malam di lantai atas sampai {0}. Tombol Tutup Toko mengakhiri hari kapan saja.", Type1077_y.Method10143_A(1320f)), ToastKind.Info, "night");
			}
		}

		internal void Method17759_A(int P_0)
		{
			Type2034_e type2034_e = new Type2034_e
			{
				field17193_A = this,
				field17192_A = P_0
			};
			if (Type841_x.Sim == field17190_A && Type841_x.Root != null)
			{
				StoryCardDialog storyCardDialog = new StoryCardDialog(field17191_A[type2034_e.field17192_A]);
				storyCardDialog.A(type2034_e.Method17762_A);
				storyCardDialog.Method14110_B();
			}
		}

		internal void Method17760_B()
		{
			Method17759_A(0);
		}
	}

	[CompilerGenerated]
	private sealed class Type2034_e
	{
		public int field17192_A;

		public Type2033_E field17193_A;


		internal void Method17762_A()
		{
			if (field17192_A + 1 < field17193_A.field17191_A.Length)
			{
				Callable.From(delegate
				{
					field17193_A.Method17759_A(field17192_A + 1);
				}).CallDeferred();
			}
			else
			{
				field17193_A.Method17757_A();
			}
		}

		internal void Method17763_a()
		{
			field17193_A.Method17759_A(field17192_A + 1);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2037_G
	{
		public ShopHud field17200_A;

		public float field17201_A;
	}

	private VBoxContainer field16975_A;

	private Type1737_g field16976_A;

	private Type1749_J field16977_A;

	private Type1450_T field16978_A;

	private Type1450_T field16979_a;

	private Type1761_m field16980_A;

	private Type1395_O field16981_A;

	private Type1769_g field16982_A;

	private Type1775_H field16983_A;

	private Type1788_I field16984_A;

	private Type1784_h field16985_A;

	private Control field16986_A;

	private string field16987_A;

	private Control field16988_a;

	private int field16989_A;

	private int field16990_a;

	private int field16991_B;

	private bool field16992_A;

	private float field16993_A = 1f;

	private double field16994_A;

	private double field16995_a;

	private double field16996_B;

	private double field16997_b;

	private double field16998_C;

	private double field16999_c;

	private double field17000_D = 1.0;

	private const double field17001_d = 1.0;

	private int field17002_b;

	private int field17003_C;

	private float field17004_a;

	private int field17005_c;

	private long field17006_A;

	private int field17007_D;

	private string field17008_a;

	private Type1757_G field17009_A;

	private readonly Queue<int> field17010_A = new Queue<int>();

	private readonly Queue<Type1284_m> field17011_A = new Queue<Type1284_m>();

	private static readonly Color field17012_A = new Color("#8FE89F");

	private static readonly Color field17013_a = new Color("#FF9385");

	private static readonly Color field17014_B = new Color("#A9CCFF");

	private static ShopHud field17015_A;

	private Type295_x field17016_A;

	private const float field17017_B = 50f;

	private readonly List<Rect2> field17018_A = new List<Rect2>();

	private Type1279_k field17019_A;

	private double field17020_E;

	private const double field17021_e = 2.5;

	public const string field17022_B = "loft_catalog";

	private Type295_x field17023_a;

	private Type1688_B field17024_A;

	private bool field17025_a;

	public const string field17026_b = "resto_g_loak";

	public const string field17027_C = "resto_g_junk";

	public const string field17028_c = "resto_g_desk";

	public const string field17029_D = "resto_g_rack";

	public const string field17030_d = "klub_g_meet";

	public const string field17031_E = "klub_g_deal";

	public const string field17032_e = "night_story";

	private Type1450_T field17033_B;

	private string field17034_F;

	private string field17035_f;

	private int field17036_d = -1;

	public const float field17037_b = 64f;

	private const float field17038_C = 2.2f;

	private const float field17039_c = 0.4f;

	private bool field17040_B = true;

	private double field17041_F;

	private int field17042_E;

	public const string field17043_G = "pos_power";

	private Type295_x field17044_B;

	private Type295_x field17045_b;

	public Type1450_T MenuButton => field16978_A;

	public Type1450_T CameraButton => field16979_a;

	public bool CameraButtonShown
	{
		get
		{
			if (field16979_a != null)
			{
				ShopScene shopScene = Type841_x.Root?.FloorScene;
				if (shopScene != null)
				{
					return !shopScene.CameraAtDefault;
				}
			}
			return false;
		}
	}

	public static bool Showing
	{
		get
		{
			if (field17015_A != null && GodotObject.IsInstanceValid(field17015_A))
			{
				return field17015_A.IsVisibleInTree();
			}
			return false;
		}
	}

	public static ShopHud Current
	{
		get
		{
			if (field17015_A == null || !GodotObject.IsInstanceValid(field17015_A))
			{
				return null;
			}
			return field17015_A;
		}
	}

	public Control WalletPanel => field16980_A;

	public Control ClockPanel => field16976_A;

	public Control SignControl => field16976_A?.Sign;

	public Type1450_T BenchNavButton => field16983_A?.Bench;

	public static (float Left, float Right)? TopGap
	{
		get
		{
			if (!Showing || field17015_A.field16976_A == null || field17015_A.field16980_A == null)
			{
				return null;
			}
			float num = field17015_A.field16976_A.GetGlobalRect().End.X + 12f;
			float num2 = field17015_A.field16980_A.GetGlobalRect().Position.X - 12f;
			if (!(num2 - num >= 200f))
			{
				return null;
			}
			return (num, num2);
		}
	}

	private bool Interactive
	{
		get
		{
			if (IsVisibleInTree() && Type841_x.Sim != null && Type841_x.Root != null && !Type841_x.Root.Transitioning && Type841_x.Root.Current == GameRoot.Screen.Shop && !Type1422_Q.AnyOpen)
			{
				return Type841_x.Sim.DayActive;
			}
			return false;
		}
	}

	private static bool ShowGuides => Type841_x.Settings?.ShowTutorial == true;

	public bool PrepGuideShown
	{
		get
		{
			if (Interactive && Type841_x.Sim.Preparing && field17000_D >= 1.0 && Type841_x.State != null && !Type841_x.State.Method6804_B("prep_opened"))
			{
				if (ShowGuides)
				{
					return !Type775_U.TourRunning;
				}
			}
			return false;
		}
	}

	public Rect2 PrepArrow => field17016_A?.LastArrow ?? default(Rect2);

	private const float HudScale = Type1419_p.GameplayScale;
	private float TicketsTop => 24f + (226f - 24f) * HudScale;

	public Rect2 LoftArrow => field17023_a?.LastArrow ?? default(Rect2);

	public (string Spot, string Word)? LoftGuideTarget
	{
		get
		{
			Type867_b state = Type841_x.State;
			Type1218_G sim = Type841_x.Sim;
			if (sim == null || !sim.LoftReady || state == null || Type841_x.Root == null)
			{
				return null;
			}
			bool upstairs = Type841_x.Root.Upstairs;
			if (!upstairs && sim.LoftUnvisited)
			{
				if (!sim.LoftNewsPending)
				{
					return ("stairs", Type870_c.Method6855_b("Naik ke lantai atas"));
				}
				return null;
			}
			if (sim.CollectorHere)
			{
				Type1113_K collector = sim.Collector;
				if (collector != null && !state.Method6804_B("klub_g_meet"))
				{
					return upstairs ? ("kolektor", Type870_c.Method6859_A("Klik {0}", collector.Name)) : ("stairs", Type870_c.Method6859_A("{0} menunggu di atas", collector.Name));
				}
			}
			if (upstairs && sim.HasProjectDesk)
			{
				Type1308_t project = sim.Project;
				if (project != null && !project.Done && !state.Method6804_B("resto_g_desk"))
				{
					return ("meja_proyek", Type870_c.Method6855_b("Kerjakan di sini"));
				}
				if (sim.Shelf.Count > 0 && !state.Method6804_B("resto_g_rack"))
				{
					return ("rak_pajang", Type870_c.Method6855_b("Coba nyalakan"));
				}
				if (sim.Junk.Count > 0 && !state.Method6804_B("resto_g_junk"))
				{
					return ("rak_rongsok", Type870_c.Method6855_b("Rongsokanmu di sini"));
				}
			}
			if (upstairs)
			{
				if (!state.Method6804_B("loft_catalog"))
				{
					return ("bed", Type870_c.Method6855_b("Isi kamarmu di sini"));
				}
				return null;
			}
			if (!sim.HasProjectDesk)
			{
				return null;
			}
			if (sim.LoakHere && !state.Method6804_B("resto_g_loak"))
			{
				return ("loak", Type870_c.Method6855_b("Pak loak. Lihat bawaannya."));
			}
			if (sim.Junk.Count > 0 && !state.Method6804_B("resto_g_junk"))
			{
				return ("stairs", Type870_c.Method6855_b("Rongsokanmu di atas"));
			}
			return null;
		}
	}

	public bool LoftGuideShown
	{
		get
		{
			if (Interactive && !(field17000_D < 1.0))
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && sim.LoftReady && Type841_x.State != null)
				{
					if (!ShowGuides || Type775_U.TourRunning || PrepGuideShown || sim.Preparing)
					{
						return false;
					}
					return LoftGuideTarget.HasValue;
				}
			}
			return false;
		}
	}

	public Type1450_T OutsideButton => field17033_B;

	public string OutsideGuest
	{
		get
		{
			if (field17033_B == null || !field17033_B.Visible)
			{
				return null;
			}
			return field17034_F;
		}
	}

	public Type1450_T PosNavButton => field16983_A?.Pos;

	public bool PosButtonShown
	{
		get
		{
			if (field16983_A?.Pos?.GetParent() is Control control)
			{
				return control.Visible;
			}
			return false;
		}
	}

	public bool PosGuideShown
	{
		get
		{
			if (ShowGuides && Interactive && !Type775_U.TourRunning && field17000_D >= 1.0)
			{
				if (!Type1966_p.OpenPending && !Type1963_P.OpenPending && !Type1678_c.OpenPending && !Type2161_B.OpenPending)
				{
					Type1218_G sim = Type841_x.Sim;
					if (sim == null || !sim.NewsArrowPending)
					{
						goto IL_009e;
					}
				}
				if (PosButtonShown && !PrepGuideShown && field16983_A.Modulate.A > 0.99f)
				{
					Type1218_G sim = Type841_x.Sim;
					if (sim != null && !sim.OutageNow)
					{
						if (!Type976_p.IsMobile)
						{
							return field16987_A == null;
						}
						return true;
					}
				}
			}
			goto IL_009e;
			IL_009e:
			return false;
		}
	}

	public Rect2 PosArrow => field17044_B?.LastArrow ?? default(Rect2);

	public Rect2 PosArrowWord => field17044_B?.LastPill ?? default(Rect2);

	public Type1450_T UpgradeNavButton => field16983_A?.Upgrade;

	public bool UpgradeGuideShown
	{
		get
		{
			bool flag = ShowGuides && Interactive && !Type775_U.TourRunning && field17000_D >= 1.0;
			if (flag)
			{
				bool flag2 = Type1678_c.UpgradePending || Type2161_B.UpgradePending;
				if (!flag2)
				{
					Type1218_G sim = Type841_x.Sim;
					bool flag3 = ((sim != null && (sim.LoftArrowPending || sim.RestoArrowPending)) ? true : false);
					flag2 = flag3;
				}
				flag = flag2;
			}
			if (flag && !PrepGuideShown && !PosGuideShown && field16983_A.Modulate.A > 0.99f)
			{
				GameRoot root = Type841_x.Root;
				if ((root == null || !root.Upstairs) && field16983_A.Upgrade?.GetParent() is Control { Visible: not false })
				{
					if (!Type976_p.IsMobile)
					{
						return field16987_A == null;
					}
					return true;
				}
			}
			return false;
		}
	}

	public Rect2 UpgradeArrow => field17045_b?.LastArrow ?? default(Rect2);

	public Rect2 UpgradeArrowWord => field17045_b?.LastPill ?? default(Rect2);

	public Type1450_T CounterNavButton => field16983_A?.Counter;

	public override void _Ready()
	{
		field17015_A = this;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Theme = Type1419_p.Theme;
		field16975_A = Type1419_p.Method14078_a(10);
		field16975_A.MouseFilter = MouseFilterEnum.Ignore;
		Type2049_R.Method17852_A(field16975_A, 0f, 0f, 28f, 24f);
		AddChild(field16975_A, forceReadableName: false, InternalMode.Disabled);
		field16976_A = new Type1737_g
		{
			Name = "Clock"
		};
		field16975_A.AddChild(field16976_A, forceReadableName: false, InternalMode.Disabled);
		field16977_A = new Type1749_J
		{
			Name = "Speed"
		};
		if (Type976_p.IsMobile)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(6);
			hBoxContainer.Name = "SpeedRow";
			hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
			hBoxContainer.AddChild(field16977_A, forceReadableName: false, InternalMode.Disabled);
			field16978_A = new Type1450_T
			{
				Name = "MenuButton",
				field14080_A = 50f,
				field14082_A = Type1472_V.Kind.Gear,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
			field16978_A.A(delegate
			{
				if (Interactive)
				{
					new Type1553_c().Method14110_B();
				}
			});
			hBoxContainer.AddChild(field16978_A, forceReadableName: false, InternalMode.Disabled);
			field16979_a = new Type1450_T
			{
				Name = "CameraButton",
				field14080_A = 50f,
				field14082_A = Type1472_V.Kind.Recenter,
				SizeFlagsVertical = SizeFlags.ShrinkCenter,
				Modulate = new Color(1f, 1f, 1f, 0f),
				MouseFilter = MouseFilterEnum.Ignore
			};
			field16979_a.A(delegate
			{
				if (Interactive && CameraButtonShown)
				{
					Type841_x.Audio?.Method561_A("ui_tab", -10f);
					Type841_x.Root?.FloorScene?.Method18767_b(0.5f);
				}
			});
			hBoxContainer.AddChild(field16979_a, forceReadableName: false, InternalMode.Disabled);
			AddPauseBar(hBoxContainer);
		}
		else
		{
			AddPauseBar(field16977_A);
		}
		field16980_A = new Type1761_m
		{
			Name = "Wallet",
			field17406_B = true,
			field17415_a = 6f,
			TooltipText = Type870_c.Method6855_b("Klik untuk membuka Buku Kas")
		};
		field16980_A.A(Method17645_F);
		Type2049_R.Method17852_A(field16980_A, 1f, 0f, -28f, 24f, -1);
		AddChild(field16980_A, forceReadableName: false, InternalMode.Disabled);
		field16981_A = new Type1395_O
		{
			Name = "ConflictStrip"
		};
		field16981_A.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide, LayoutPresetMode.Minsize);
		field16981_A.OffsetTop = 24f;
		field16981_A.OffsetBottom = 84f;
		AddChild(field16981_A, forceReadableName: false, InternalMode.Disabled);
		field16982_A = new Type1769_g
		{
			Name = "Tickets", Visible = false, ProcessMode = ProcessModeEnum.Disabled
		};
		Type2049_R.Method17852_A(field16982_A, 0f, 0f, 28f, TicketsTop);
		AddChild(field16982_A, forceReadableName: false, InternalMode.Disabled);
		Method17680_j();
		field16983_A = new Type1775_H
		{
			Name = "Nav"
		};
		Type2049_R.Method17852_A(field16983_A, 1f, 1f, -20f, -20f, -1, -1);
		AddChild(field16983_A, forceReadableName: false, InternalMode.Disabled);
		// Keep the HUD pinned to the safe area. The touch helpers measure
		// transformed bounds and can still expand targets into empty space.
		field16980_A.PivotOffsetRatio = Vector2.Right;
		field16981_A.PivotOffsetRatio = new Vector2(.5f, 0);
		field16983_A.PivotOffsetRatio = Vector2.One;
		field16975_A.Scale = field16980_A.Scale = field16981_A.Scale =
			field16982_A.Scale = Vector2.One * HudScale;
		field16983_A.Scale = Vector2.One * Type1419_p.GameplayButtonScale;
		field16984_A = new Type1788_I
		{
			Name = "Prompt"
		};
		field16984_A.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide, LayoutPresetMode.Minsize);
		field16984_A.OffsetTop = -120f;
		field16984_A.OffsetBottom = -16f;
		AddChild(field16984_A, forceReadableName: false, InternalMode.Disabled);
		field17009_A = new Type1757_G
		{
			Name = "HudDayBanner"
		};
		AddChild(field17009_A, forceReadableName: false, InternalMode.Disabled);
		field16986_A = new Control
		{
			Name = "Fx",
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field16986_A);
		AddChild(field16986_A, forceReadableName: false, InternalMode.Disabled);
		field16985_A = new Type1784_h
		{
			Name = "Tip"
		};
		AddChild(field16985_A, forceReadableName: false, InternalMode.Disabled);
		field17016_A = new Type295_x(new Type1688_B
		{
			Label = Type870_c.Method6855_b("Buka toko"),
			field15130_A = () => PrepGuideShown,
			field15131_A = () => Type1688_B.Method15547_A(field16976_A.Sign),
			field15132_A = (Rect2 P_0) => Vector2.Right
		})
		{
			Name = "PrepPointer"
		};
		AddChild(field17016_A, forceReadableName: false, InternalMode.Disabled);
		Method17700_N();
		Method17669_h();
		field16976_A.Sign.A(Method17641_d);
		field16977_A.A(delegate(int P_0)
		{
			Method17640_A(P_0, true);
		});
		field16982_A.A(Method17643_E);
		field16981_A.A(Method17644_e);
		field16983_A.A(Method17642_a);
		field16983_A.A(Method17634_A);
		Type814_X.A(Method17657_A);
		Type814_X.A((Action<float, float>)Method17660_A);
		Type814_X.A(Method17661_A);
		Type814_X.A(Method17664_a);
		Type814_X.B(Method17647_A);
		Type814_X.A(Method17649_A);
		Type814_X.B((Action<float>)Method17651_a);
		Type814_X.A(Method17652_A);
		Type814_X.A(Method17653_A);
		Type814_X.B(Method17654_a);
		Type814_X.C(Method17653_A);
		Type814_X.A(Method17656_A);
		Type814_X.B(Method17656_A);
		Type814_X.A(Method17665_A);
		Type814_X.C(Method17646_B);
		Type814_X.A(Method17650_G);
		Type814_X.C(Method17621_A);
		Method17689_L();
		Type976_p.A(Method17629_b);
		if (Type841_x.Sim != null)
		{
			if (Type841_x.Sim.Speed > 1f) Type841_x.Sim.Speed = 1f;
			field16977_A.Method15841_A(Type841_x.Sim.Speed);
			field16976_A.Sign.Open = Type841_x.Sim.ShopOpen;
			if (Type841_x.Sim.Speed > 0f)
			{
				field16993_A = Type841_x.Sim.Speed;
			}
		}
		field17002_b = Type841_x.field7594_A.Next(Type1207_C.field12129_q.Length);
		BuildHudSwipes();
		Method17625_a();
	}

	public override void _ExitTree()
	{
		if (field17015_A == this)
		{
			field17015_A = null;
		}
		Type814_X.a(Method17657_A);
		Type814_X.a((Action<float, float>)Method17660_A);
		Type814_X.a(Method17661_A);
		Type814_X.a(Method17664_a);
		Type814_X.b(Method17647_A);
		Type814_X.a(Method17649_A);
		Type814_X.b((Action<float>)Method17651_a);
		Type814_X.a(Method17652_A);
		Type814_X.a(Method17653_A);
		Type814_X.b(Method17654_a);
		Type814_X.c(Method17653_A);
		Type814_X.a(Method17656_A);
		Type814_X.b(Method17656_A);
		Type814_X.a(Method17665_A);
		Type814_X.c(Method17646_B);
		Type814_X.a(Method17650_G);
		Type814_X.c(Method17621_A);
		Method17690_l();
		Type976_p.a(Method17629_b);
	}

	private void Method17621_A()
	{
		if (Interactive)
		{
			new LetterDialog().Method14110_B();
		}
	}

	private void Method17625_a()
	{
		field17000_D = 0.0;
		Method17628_B();
	}

	private static void Method17627_A(Control P_0, float P_1, float P_2)
	{
		float offsetLeft = (P_0.OffsetRight = P_1);
		P_0.OffsetLeft = offsetLeft;
		offsetLeft = (P_0.OffsetBottom = P_2);
		P_0.OffsetTop = offsetLeft;
	}

	private void Method17628_B()
	{
		float num = Method17726_a(0.05f, 0.45f);
		float num2 = Method17726_a(0.12f, 0.45f);
		float num3 = Method17726_a(0.2f, 0.5f);
		float a = Method17726_a(0.45f, 0.5f);
		float num4 = Type976_p.Method7682_A(28f);
		float num5 = Type976_p.Method7683_a(28f);
		float num6 = Type976_p.Method7683_a(20f);
		float safeTop = Type976_p.SafeTop;
		float safeBottom = Type976_p.SafeBottom;
		float left = 28f + num4 - 130f * (1f - num);
		Method17627_A(field16975_A, left, 24f + safeTop - (220f + safeTop) * clockSwipe.Fold);
		Method17627_A(pauseBar, left, 34f + safeTop + field16975_A.Size.Y * HudScale - (270f + safeTop) * pauseSwipe.Fold);
		pauseBar.Modulate = new Color(1f, 1f, 1f, num * (1f - pauseSwipe.Fold));
		field16975_A.Modulate = new Color(1f, 1f, 1f, num);
		Method17627_A(field16982_A, 28f + num4 - 130f * (1f - num), TicketsTop + safeTop);
		Method17627_A(field16980_A, -28f - num5 + 130f * (1f - num2), 24f + safeTop - (270f + safeTop) * walletSwipe.Fold);
		field16980_A.Modulate = new Color(1f, 1f, 1f, num2);
		field16981_A.OffsetTop = 24f + safeTop - 60f * (1f - num2) - (150f + safeTop) * newsSwipe.Fold;
		field16981_A.OffsetBottom = field16981_A.OffsetTop + 60f;
		field16981_A.Modulate = new Color(1f, 1f, 1f, num2);
		Method17627_A(field16983_A, -20f - num6, -20f - safeBottom + 170f * (1f - num3));
		field16983_A.Modulate = new Color(1f, 1f, 1f, num3);
		field16984_A.OffsetTop = -120f - safeBottom;
		field16984_A.OffsetBottom = -16f - safeBottom;
		field16984_A.Modulate = new Color(1f, 1f, 1f, a);
	}

	private void Method17629_b()
	{
		Method17628_B();
	}

	public override void _Process(double P_0)
	{
		UpdateHudSwipes();
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || Type841_x.State == null || !IsVisibleInTree())
		{
			return;
		}
		if (field17000_D < 1.0)
		{
			field17000_D = Math.Min(1.0, field17000_D + P_0);
			Method17628_B();
		}
		if (field16979_a != null)
		{
			bool cameraButtonShown = CameraButtonShown;
			field16979_a.MouseFilter = (MouseFilterEnum)(cameraButtonShown ? 0 : 2);
			float a = Mathf.MoveToward(field16979_a.Modulate.A, cameraButtonShown ? 1f : 0f, (float)P_0 * 6f);
			if (!Mathf.IsEqualApprox(a, field16979_a.Modulate.A))
			{
				field16979_a.Modulate = new Color(1f, 1f, 1f, a);
			}
		}
		field16994_A -= P_0;
		if (field16994_A <= 0.0)
		{
			field16994_A = 0.2;
			float num = field16983_A.GetGlobalRect().Position.X - GlobalPosition.X - 28f;
			if (!Mathf.IsEqualApprox(field16984_A.field15536_B, num))
			{
				field16984_A.field15536_B = num;
				field16984_A.Method16056_a();
			}
			Method17633_A(sim);
			Method17673_B(sim);
			Method17637_a(sim);
			bool flag = sim.DayActive && sim.Preparing;
			field16976_A.Sign.Nudge = flag && ShowGuides;
			field16977_A.SelfModulate = new Color(1f, 1f, 1f, flag ? 0.45f : 1f);
			Method17632_C();
			if (field16987_A != null)
			{
				if (Interactive)
				{
					field16985_A.Method16033_A(Method17636_A(field16987_A));
				}
				else
				{
					Method17635_c();
				}
			}
		}
		Method17686_c(sim);
		if (field17000_D >= 1.0)
		{
			Method17631_A((float)P_0);
		}
		Method17655_A(P_0);
		field16995_a += P_0;
		if (field16995_a >= 11.0)
		{
			field16995_a = 0.0;
			field17002_b++;
		}
		field16996_B -= P_0;
		if (field16996_B <= 0.0)
		{
			field16996_B = 1.5;
			field16982_A.Method15946_A();
		}
		if (field16997_b > 0.0)
		{
			field16997_b -= P_0;
			if (field16997_b <= 0.0)
			{
				field17003_C = 0;
			}
		}
		if (Type1422_Q.AnyOpen || Type841_x.Root == null || Type841_x.Root.Transitioning || Type841_x.Root.Current != GameRoot.Screen.Shop)
		{
			return;
		}
		while (field17011_A.Count > 0)
		{
			Method17666_A(field17011_A.Dequeue());
		}
		if (field17007_D > 0)
		{
			Method17659_g();
		}
		if (Mathf.Abs(field17004_a) >= 0.05f || field17005_c > 0)
		{
			field16998_C -= P_0;
			if (field16998_C <= 0.0)
			{
				Method17662_H();
			}
		}
		if (field17010_A.Count > 0 && sim.DayActive)
		{
			field16999_c -= P_0;
			if (field16999_c <= 0.0)
			{
				int num2 = field17010_A.Dequeue();
				field16999_c = 0.4;
				field16980_A.Method15911_b();
				new Type1726_T(num2).Method14110_B();
			}
		}
	}

	private void Method17631_A(float P_0)
	{
		Type2037_G type2037_G = default(Type2037_G);
		type2037_G.field17200_A = this;
		type2037_G.field17201_A = P_0;
		field17018_A.Clear();
		if (Type1422_Q.AnyOpen)
		{
			Type1422_Q.Method14113_A(field17018_A);
		}
		Method17727_A(field16975_A, field16975_A.GetGlobalRect(), ref type2037_G);
		Method17727_A(field16980_A, field16980_A.GetGlobalRect(), ref type2037_G);
		Method17727_A(field16981_A, field16981_A.Method13925_A(), ref type2037_G);
		Method17727_A(field16982_A, field16982_A.Method15947_a(), ref type2037_G);
		if (field17033_B.Visible)
		{
			Method17727_A(field17033_B, field17033_B.GetGlobalRect(), ref type2037_G);
		}
		Method17727_A(field16983_A, field16983_A.GetGlobalRect(), ref type2037_G);
		Method17727_A(field16984_A, field16984_A.Method16055_A(), ref type2037_G);
		foreach (Node child in field16986_A.GetChildren())
		{
			if (!(child is Label label))
			{
				continue;
			}
			bool flag = false;
			Rect2 globalRect = label.GetGlobalRect();
			for (int i = 0; i < field17018_A.Count; i++)
			{
				if (flag)
				{
					break;
				}
				flag = field17018_A[i].Intersects(globalRect);
			}
			if (label.Visible == flag)
			{
				label.Visible = !flag;
			}
		}
	}

	private void Method17632_C()
	{
		ShopScene shop = Type841_x.Shop;
		if (shop == null || !GodotObject.IsInstanceValid(shop))
		{
			return;
		}
		ActorBubbles actorBubbles = shop.Actors?.Bubbles;
		if (actorBubbles != null && GodotObject.IsInstanceValid(actorBubbles))
		{
			List<Rect2> field134_A = actorBubbles.field134_A;
			field134_A.Clear();
			field134_A.Add(field16976_A.GetGlobalRect());
			field134_A.Add(field16977_A.GetGlobalRect());
			field134_A.Add(field16980_A.GetGlobalRect());
			field134_A.Add(field16983_A.GetGlobalRect());
			Rect2? rect = field16982_A.Method15947_a();
			if (rect.HasValue)
			{
				Rect2 valueOrDefault = rect.GetValueOrDefault();
				field134_A.Add(valueOrDefault);
			}
			if (field17033_B.Visible)
			{
				field134_A.Add(field17033_B.GetGlobalRect());
			}
			rect = field16981_A.Method13925_A();
			if (rect.HasValue)
			{
				Rect2 valueOrDefault2 = rect.GetValueOrDefault();
				field134_A.Add(valueOrDefault2);
			}
		}
	}

	private void Method17633_A(Type1218_G P_0)
	{
		Type1279_k counterVisit = P_0.CounterVisit;
		bool flag = counterVisit != null && counterVisit.Phase == VisitPhase.AtCounter;
		Type1775_H.Method15992_A(field16983_A.Counter, flag ? "!" : "", flag, false);
		if (field16983_A.Counter is Type1780_S type1780_S)
		{
			type1780_S.Gauge = (flag ? counterVisit.Patience01 : (-1f));
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag2 = false;
		foreach (Type863_A ticket in Type841_x.State.Tickets)
		{
			if (ticket.State != TicketState.Queued && ticket.State != TicketState.InRepair)
			{
				continue;
			}
			if (ticket.IsPc && ticket.State == TicketState.Queued && P_0.Method12056_F(ticket) != PcStage.Ready)
			{
				if (P_0.Method12056_F(ticket) == PcStage.Design)
				{
					num3++;
				}
				continue;
			}
			num2++;
			if (P_0.Method12386_V(ticket))
			{
				num++;
			}
		}
		if (ShowGuides && P_0.BuyHints)
		{
			foreach (Type1218_G.Type1219_A item in P_0.Method12104_aN())
			{
				if (item.Missing > 0)
				{
					flag2 = true;
					break;
				}
			}
		}
		field16989_A = num;
		field16990_a = num2;
		field16992_A = flag2;
		Type1775_H.Method15992_A(field16983_A.Bench, (num > 0) ? num.ToString() : "", false, false);
		field16991_B = num3;
		field16983_A.Method15991_A(P_0.PcShopVisible);
		Type1775_H.Method15992_A(field16983_A.PcShop, (num3 > 0) ? num3.ToString() : "", false, false);
		Method17695_A(P_0, 0.2);
		Type1775_H.Method15992_A(field16983_A.Upgrade, (P_0.KasirHomeNew || P_0.KasirRulesNew) ? "!" : "", false, false);
		Type1775_H.Method15992_A(field16983_A.CloseShop, "", false, !P_0.CanEndDayEarly);
	}

	private void Method17634_A(string P_0, Control P_1)
	{
		if (P_0 == null)
		{
			if (field16988_a == P_1)
			{
				Method17635_c();
			}
		}
		else if (Interactive)
		{
			field16987_A = P_0;
			field16988_a = P_1;
			field16985_A.Method16032_A(P_1, Method17636_A(P_0));
		}
	}

	private void Method17635_c()
	{
		field16987_A = null;
		field16988_a = null;
		field16985_A.Method16034_A();
	}

	private string Method17636_A(string P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		Type867_b state = Type841_x.State;
		if (sim == null || state == null)
		{
			return "";
		}
		switch (P_0)
		{
		case "outside":
			return Method17683_K();
		case "counter":
		{
			Type1279_k counterVisit = sim.CounterVisit;
			if (counterVisit != null && counterVisit.Phase == VisitPhase.AtCounter)
			{
				if (counterVisit.Purpose != VisitPurpose.Scammer)
				{
					if (counterVisit.Purpose != VisitPurpose.Courier)
					{
						if (counterVisit.Purpose != VisitPurpose.DataBuyer)
						{
							if (counterVisit.Purpose != VisitPurpose.Child)
							{
								if (counterVisit.Purpose != VisitPurpose.DropOff)
								{
									if (!counterVisit.BuysShelfPc)
									{
										return Type870_c.Method6859_A("{0} mau mengambil servisan", counterVisit.Name);
									}
									return Type870_c.Method6859_A("{0} mau membeli PC pajangan", counterVisit.Name);
								}
								return Type870_c.Method6859_A("{0} menunggu dilayani", counterVisit.Name);
							}
							return Type870_c.Method6859_A("{0} mau bertanya soal bapaknya", counterVisit.Name);
						}
						return Type870_c.Method6859_A("{0} mau isi paket data", counterVisit.Name);
					}
					return Type870_c.Method6855_b("Kurir membawa paket komponen");
				}
				return Type870_c.Method6859_A("{0} mengaku dari tim Wong Baim", counterVisit.Name);
			}
			if (sim.Queue.Count <= 0)
			{
				return Type870_c.Method6855_b("Belum ada pelanggan di konter");
			}
			return Type870_c.Method6855_b("Pelanggan sedang berjalan ke konter");
		}
		case "bench":
			if (field16989_A <= 0)
			{
				if (field16990_a <= 0)
				{
					return Type870_c.Method6855_b("Belum ada servisan di rak antrian");
				}
				return Type870_c.Method6855_b("Servisan di rak sedang dipegang teknisi");
			}
			return Type870_c.Method6859_A("{0} servisan menunggu dikerjakan", field16989_A);
		case "pcshop":
			if (field16991_B <= 0)
			{
				return Type870_c.Method6855_b("Rancang dan pesan komponen PC");
			}
			return Type870_c.Method6859_A("{0} pesanan PC belum dirancang", field16991_B);
		case "pos":
			return Method17705_n();
		case "upgrade":
			return Type870_c.Method6855_b("Perlengkapan toko, alat, staf, dan usaha");
		case "close":
			if (sim.CanEndDayEarly)
			{
				return Type870_c.Method6855_b("Akhiri hari ini dan lihat laporan harian");
			}
			if (!(state.Minute < 900f))
			{
				return Type870_c.Method6855_b("Masih ada pelanggan di dalam toko");
			}
			return Type870_c.Method6855_b("Baru bisa ditutup setelah jam 15:00");
		default:
			return "";
		}
	}

	private void Method17637_a(Type1218_G P_0)
	{
		Type867_b state = Type841_x.State;
		if (!P_0.DayActive)
		{
			field16984_A.Method16057_A("");
			return;
		}
		if (Type775_U.TourRunning && Type775_U.Enabled)
		{
			field16984_A.Method16057_A("");
			return;
		}
		Type1279_k counterVisit = P_0.CounterVisit;
		Type1788_I type1788_I;
		object obj;
		object[] obj2;
		string text3;
		if (counterVisit != null && counterVisit.Phase == VisitPhase.AtCounter)
		{
			type1788_I = field16984_A;
			if (counterVisit.KasirCall != KasirCall.None)
			{
				string text = P_0.Method11781_E(counterVisit);
				if (text != null)
				{
					obj = "[K] " + text;
					goto IL_02bd;
				}
			}
			if (counterVisit.Purpose != VisitPurpose.Child)
			{
				if (counterVisit.Purpose != VisitPurpose.Scammer)
				{
					if (counterVisit.Purpose != VisitPurpose.Courier)
					{
						if (counterVisit.Purpose != VisitPurpose.DataBuyer)
						{
							if (counterVisit.Purpose == VisitPurpose.DropOff)
							{
								Type863_A ticket = counterVisit.Ticket;
								if (ticket != null && ticket.IsWarranty)
								{
									obj = Type870_c.Method6859_A("[K] {0} membawa kembali servisan {1}: klaim garansi.", counterVisit.Name, Type1077_y.Method10145_A(counterVisit.Ticket.OriginNo));
									goto IL_02bd;
								}
							}
							if (counterVisit.Purpose == VisitPurpose.DropOff)
							{
								Type863_A ticket2 = counterVisit.Ticket;
								if (ticket2 != null && ticket2.IsPc)
								{
									obj = Type870_c.Method6859_A("[K] {0} menunggu di konter: mau pesan rakit PC.", counterVisit.Name);
									goto IL_02bd;
								}
							}
							if (counterVisit.Purpose == VisitPurpose.DropOff)
							{
								obj2 = new object[2] { counterVisit.Name, null };
								string text2 = counterVisit.Ticket?.Device?.Name;
								if (text2 == null)
								{
									text3 = Type870_c.Method6855_b("barang");
								}
								else
								{
									if (Type870_c.English)
									{
										string text4 = Type870_c.Method6855_b(text2);
										if (text4 != null && text4 != text4.ToUpperInvariant())
										{
											text3 = text4.ToLowerInvariant();
											goto IL_01d8;
										}
									}
									text3 = Type870_c.Method6855_b(text2);
								}
								goto IL_01d8;
							}
							obj = (counterVisit.BuysShelfPc ? Type870_c.Method6859_A("[K] {0} datang membeli PC pajangan {1}.", counterVisit.Name, Type1077_y.Method10145_A(counterVisit.Ticket.No)) : Type870_c.Method6859_A("[K] {0} datang mengambil servisan {1}.", counterVisit.Name, Type1077_y.Method10145_A(counterVisit.Ticket?.No ?? 0)));
						}
						else
						{
							obj = Type870_c.Method6859_A("[K] {0} menunggu di konter: mau isi paket data {1}.", counterVisit.Name, counterVisit.Buyer?.Def.Name);
						}
					}
					else
					{
						obj = Type870_c.Method6855_b("[K] Kurir membawa paket komponen: terima di konter.");
					}
				}
				else
				{
					obj = Type870_c.Method6859_A("[K] {0} menunggu di konter: katanya dari tim Wong Baim.", counterVisit.Name);
				}
			}
			else
			{
				obj = Type870_c.Method6859_A("[K] {0}, anak {1}, ikut mengantre: ia cuma mau bertanya.", counterVisit.Name, "Pak Budi");
			}
			goto IL_02bd;
		}
		// Keep live customer updates above, but never suggest purchases or next steps with guides off.
		if (!ShowGuides)
		{
			field16984_A.Method16057_A("");
			return;
		}
		if (P_0.Preparing)
		{
			field16984_A.Method16057_A(Type870_c.Method6859_A("Toko belum buka dan waktu belum berjalan. [L] Pesan part di Lapak POS dan siapkan toko dulu, lalu {0} papan TUTUP di kiri atas.", Type1687_D.Click.ToLowerInvariant()));
			return;
		}
		if (P_0.Speed <= 0f)
		{
			field16984_A.Method16057_A(Type870_c.Method6855_b("Waktu dijeda. Tekan [Spasi] untuk melanjutkan."));
			return;
		}
		if (P_0.OvertimeActive)
		{
			long overtimePay = P_0.OvertimePay;
			field16984_A.Method16057_A(Type870_c.Method6859_A("Lembur sampai {0}.", Type1077_y.Method10143_A(1260f)) + " " + ((overtimePay > 0) ? (Type870_c.Method6859_A("Upah lembur sejauh ini {0}.", Type1077_y.Method10139_A(overtimePay)) + " ") : "") + ((P_0.Visits.Count > 0) ? Type870_c.Method6855_b("Layani yang masih di dalam, lalu tekan Tutup Toko kalau sudah cukup.") : Type870_c.Method6855_b("[M] Kerjakan servisan, atau tekan Tutup Toko kalau sudah cukup.")));
			return;
		}
		if (P_0.NightActive)
		{
			field16984_A.Method16057_A(Type870_c.Method6859_A("Malam di lantai atas sampai {0}. Kerjakan proyekmu, atau tekan Tutup Toko kalau sudah cukup.", Type1077_y.Method10143_A(1320f)));
			return;
		}
		if (state.Minute >= 1020f)
		{
			field16984_A.Method16057_A(Type870_c.Method6855_b("Sudah lewat jam 17:00. Layani pelanggan yang masih di dalam, lalu toko ditutup."));
			return;
		}
		if (!P_0.ShopOpen)
		{
			field16984_A.Method16057_A(Type870_c.Method6855_b("Toko TUTUP, pelanggan baru tidak akan datang. Klik papan TUTUP di kiri atas untuk buka lagi."));
			return;
		}
		Type1279_k type1279_k = null;
		foreach (Type1279_k visit in P_0.Visits)
		{
			bool flag = visit.Phase != VisitPhase.Seated || visit.Ticket == null;
			if (!flag)
			{
				TicketState state2 = visit.Ticket.State;
				bool flag2 = (uint)(state2 - 3) <= 1u;
				flag = flag2;
			}
			if (!flag && visit.Patience01 < 0.35f && (type1279_k == null || visit.Patience01 < type1279_k.Patience01))
			{
				type1279_k = visit;
			}
		}
		if (type1279_k != null)
		{
			field16984_A.Method16057_A(Type870_c.Method6859_A("{0} mulai gelisah menunggu {1}. [M] Kerjakan sekarang!", type1279_k.Name, Type1077_y.Method10145_A(type1279_k.Ticket.No)));
			return;
		}
		Type863_A type863_A = null;
		int num = 0;
		int num2 = 0;
		foreach (Type863_A ticket3 in state.Tickets)
		{
			if (ticket3.State == TicketState.Queued && !ticket3.ByAssistant)
			{
				num2++;
				if (P_0.Method12386_V(ticket3))
				{
					num++;
				}
				if (type863_A == null && P_0.BuyHints && P_0.Method12234_P(ticket3).Count > 0)
				{
					type863_A = ticket3;
				}
			}
		}
		if (type863_A != null)
		{
			field16984_A.Method16057_A(P_0.Method11752_D(type863_A) ? Type870_c.Method6859_A("Part untuk {0} belum ada di laci. Listrik padam sampai {1}: Lapak POS mati dan servisan ini butuh listrik, tunggu sampai menyala.", Type1077_y.Method10145_A(type863_A.No), Type1077_y.Method10143_A(state.Conflict.OutageUntil)) : (P_0.OutageNow ? Type870_c.Method6859_A("Part untuk {0} belum ada di laci. Listrik padam: Lapak POS mati sampai {1}, kurir kilat di meja kerja tetap bisa.", Type1077_y.Method10145_A(type863_A.No), Type1077_y.Method10143_A(state.Conflict.OutageUntil)) : Type870_c.Method6859_A("Part untuk {0} belum ada di laci. [L] Pesan dulu di Lapak POS.", Type1077_y.Method10145_A(type863_A.No))));
			return;
		}
		if (P_0.CollectorHere)
		{
			Type1113_K collector = P_0.Collector;
			if (collector != null && field17002_b % 2 == 0)
			{
				field16984_A.Method16057_A(Type841_x.Root.Upstairs ? Type870_c.Method6859_A("{0} melihat-lihat rak pajangmu sampai jam {1}. Klik orangnya untuk bicara.", collector.Name, Type1077_y.Method10143_A(1020f)) : Type870_c.Method6859_A("{0} menunggu di lantai atas sampai jam {1}. Klik tangga untuk naik.", collector.Name, Type1077_y.Method10143_A(1020f)));
				return;
			}
		}
		if (P_0.LoakHere && (P_0.LoakOffer.Count > 0 || P_0.LoakParts.Count > 0) && field17002_b % 2 == 1)
		{
			field16984_A.Method16057_A(Type841_x.Root.Upstairs ? Type870_c.Method6855_b("Pak loak mangkal di depan toko sampai jam tutup. Lihat bawaannya lewat rak rongsokan, atau turun ke gerobaknya.") : Type870_c.Method6855_b("Pak loak mangkal di depan toko sampai jam tutup. Klik gerobaknya untuk melihat bawaannya."));
			return;
		}
		if (P_0.CanEndDayEarly && num2 == 0)
		{
			field16984_A.Method16057_A(Type870_c.Method6855_b("Toko sedang sepi. Mau pulang lebih cepat? Tekan tombol Tutup Toko."));
			return;
		}
		if (num > 0 && field17002_b % 2 == 0)
		{
			field16984_A.Method16057_A((num == 1) ? Type870_c.Method6855_b("[M] Ada 1 servisan menunggu dikerjakan di rak antrian.") : Type870_c.Method6859_A("[M] Ada {0} servisan menunggu dikerjakan di rak antrian.", num));
			return;
		}
		string[] field12129_q = System.Array.Empty<string>();
		if (field12129_q.Length == 0)
		{
			field16984_A.Method16057_A("");
		}
		else
		{
			field16984_A.Method16057_A(Type870_c.Method6855_b(field12129_q[(field17002_b % field12129_q.Length + field12129_q.Length) % field12129_q.Length]), Type870_c.Method6855_b("TIPS:"));
		}
		return;
		IL_01d8:
		obj2[1] = text3;
		obj = Type870_c.Method6859_A("[K] {0} menunggu di konter membawa {1} yang rusak.", obj2);
		goto IL_02bd;
		IL_02bd:
		type1788_I.Method16057_A((string)obj);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (!(P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey) || !Interactive)
		{
			return;
		}
		Key keycode = inputEventKey.Keycode;
		if (keycode <= Key.B)
		{
			if (keycode != Key.Space)
			{
				Key num = keycode - 49;
				if ((ulong)num <= 2uL)
				{
					switch (num)
					{
					case Key.None:
						goto IL_00ec;
					case (Key)1L:
						goto IL_00f9;
					case (Key)2L:
						goto IL_0106;
					}
				}
				if (keycode != Key.B || !Type841_x.Sim.ConflictOn)
				{
					return;
				}
				Type841_x.Audio?.Method561_A("paper_rustle", -6f);
				Method17644_e();
			}
			else
			{
				Method17639_D();
			}
		}
		else if (keycode <= Key.X)
		{
			Key num2 = keycode - 75;
			if ((ulong)num2 <= 10uL)
			{
				switch (num2)
				{
				case Key.None:
					goto IL_0113;
				case (Key)2L:
					goto IL_0123;
				case (Key)5L:
					goto IL_0133;
				case (Key)1L:
					goto IL_0152;
				case (Key)10L:
					goto IL_0162;
				case (Key)9L:
					goto IL_01f0;
				case (Key)3L:
				case (Key)4L:
				case (Key)6L:
				case (Key)7L:
				case (Key)8L:
					return;
				}
			}
			if (keycode != Key.X)
			{
				return;
			}
			Method17642_a("close");
		}
		else
		{
			if (keycode != Key.Tab)
			{
				Key num3 = keycode - 4194439;
				if ((ulong)num3 > 2uL)
				{
					return;
				}
				switch (num3)
				{
				default:
					return;
				case Key.None:
					break;
				case (Key)1L:
					goto IL_00f9;
				case (Key)2L:
					goto IL_0106;
				}
				goto IL_00ec;
			}
			Type841_x.Audio?.Method561_A("paper_rustle", -6f);
			Method17643_E();
		}
		goto IL_0205;
		IL_0152:
		Method17642_a("pos");
		goto IL_0205;
		IL_0106:
		return;
		IL_00ec:
		Method17640_A(1, true);
		goto IL_0205;
		IL_0113:
		Method17642_a("counter");
		goto IL_0205;
		IL_0123:
		Method17642_a("bench");
		goto IL_0205;
		IL_0133:
		if (Type841_x.Sim.PcShopVisible)
		{
			Method17642_a("pcshop");
			goto IL_0205;
		}
		return;
		IL_00f9:
		return;
		IL_0205:
		GetViewport().SetInputAsHandled();
		return;
		IL_01f0:
		if (Type841_x.Sim.LoftReady)
		{
			Method17677_J();
			goto IL_0205;
		}
		return;
		IL_0162:
		Method17642_a("upgrade");
		goto IL_0205;
	}

	private void Method17639_D()
	{
		if (Type841_x.Sim != null)
		{
			if (Type841_x.Sim.Preparing)
			{
				Method17640_A(1, true);
			}
			else if (Type841_x.Sim.Speed > 0f)
			{
				Method17640_A(0, true);
			}
			else
			{
				Method17640_A(1, true);
			}
		}
	}

	private void Method17640_A(int P_0, bool P_1)
	{
		if (P_0 < 0 || P_0 > 1 || Type841_x.Sim == null || !Type841_x.Sim.DayActive)
		{
			return;
		}
		if (Type841_x.Sim.Preparing)
		{
			if (P_1)
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
			}
			Type814_X.Method6302_A(Type870_c.Method6859_A("Waktu mulai berjalan saat toko dibuka: {0} papan TUTUP di kiri atas.", Type1687_D.Click.ToLowerInvariant()), ToastKind.Info, "prep_clock");
		}
		else
		{
			if (P_1)
			{
				Type841_x.Audio?.Method561_A("ui_tab", -4f, (P_0 == 0) ? 0.85f : (1f + 0.06f * (float)P_0), 0f);
			}
			Type841_x.Sim.Speed = P_0;
		}
	}

	private void Method17641_d()
	{
		if (Interactive)
		{
			Type841_x.Audio?.Method561_A("sign_flip", -3f);
			Type841_x.Sim.Method12169_G(!Type841_x.Sim.ShopOpen);
		}
	}

	private void Method17642_a(string P_0)
	{
		if (!Interactive)
		{
			return;
		}
		Method17635_c();
		switch (P_0)
		{
		case "counter":
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			// First-person play uses the actual camera, not the hidden shopkeeper's path.
			Method17646_B("counter");
			break;
		case "bench":
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			if (Type841_x.Root.Upstairs)
			{
				Type841_x.Root.Method6490_A(delegate
				{
					Type814_X.Method6301_b(P_0);
				});
			}
			else
			{
				Type814_X.Method6301_b(P_0);
			}
			break;
		case "pcshop":
			if (Type841_x.Sim.PcShopVisible)
			{
				Type841_x.Audio?.Method561_A("ui_click", -4f);
				new PcShopPanel().Method14110_B();
			}
			break;
		case "pos":
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			Method17709_a();
			break;
		case "upgrade":
            if(Type841_x.Shop?.AtComputer==false) {Type814_X.Method6302_A("Walk to the computer to manage upgrades.",ToastKind.Info);break;}
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			new UpgradePanel().Method14110_B();
			break;
		case "close":
		{
			if (!Type841_x.Sim.CanEndDayEarly)
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
				Type814_X.Method6302_A(Type870_c.Method6855_b("Toko baru bisa ditutup lebih awal setelah jam 15:00 dan saat tidak ada pelanggan di dalam."));
				break;
			}
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			int num = Type841_x.State.Tickets.Count(delegate(Type863_A type863_A)
			{
				TicketState state = type863_A.State;
				return (uint)(state - 1) <= 1u;
			});
			string text = (Type841_x.Sim.NightActive ? Type870_c.Method6855_b("Malam di lantai atas diakhiri sekarang dan laporan harian ditampilkan.") : Type870_c.Method6855_b("Hari ini diakhiri sekarang dan laporan harian ditampilkan.")) + ((num > 0) ? (" " + Type870_c.Method6859_A("Masih ada {0} servisan di rak antrian, bisa dilanjutkan besok.", num)) : "") + ((Type841_x.Sim.OvertimePay > 0) ? (" " + Type870_c.Method6859_A("Upah lembur {0} jam: {1}.", Type841_x.Sim.OvertimeHours, Type1077_y.Method10139_A(Type841_x.Sim.OvertimePay))) : "");
			if (Type841_x.Sim.DebtShortToday > 0)
			{
				text = text + "\n\n" + Type870_c.Method6859_A("Awas: kas masih kurang {0} untuk cicilan hari ini (biaya harian {1} dipotong lebih dulu).", Type1077_y.Method10139_A(Type841_x.Sim.DebtShortToday), Type1077_y.Method10139_A(Type841_x.Sim.FixedCostToday)) + " " + (Type841_x.State.Conflict.DebtOverdue ? Type870_c.Method6855_b("Toko akan disita.") : Type870_c.Method6855_b("Cicilan akan kena denda."));
			}
			new Type2106_T(Type870_c.Method6855_b("Tutup toko sekarang?"), text, Type870_c.Method6855_b("Tutup Toko"), delegate
			{
				Type841_x.Root?.Method6482_E();
			}, Type870_c.Method6855_b("Belum"), BtnStyle.Yellow, Type1472_V.Kind.Door).Method14110_B();
			break;
		}
		}
	}

	private void Method17643_E()
	{
		if (Interactive)
		{
			new JobBoardPanel().Method14110_B();
		}
	}

	private void Method17644_e()
	{
		if (Interactive)
		{
			new Type1399_K().Method14110_B();
		}
	}

	private void Method17645_F()
	{
		if (Interactive && !Type775_U.TourRunning)
		{
			new CashBookDialog().Method14110_B();
		}
	}

	private void OpenCounterVisit(Type1279_k visit)
	{
		if (!IsInstanceValid(this) || IsQueuedForDeletion() || !Interactive || Type841_x.Sim.CounterVisit != visit)
		{
			return;
		}
		switch (visit.Purpose)
		{
		case VisitPurpose.Courier:
			new ParcelDialog(visit).Method14110_B();
			break;
		case VisitPurpose.DataBuyer:
			Method17708_b(visit);
			break;
		case VisitPurpose.Child:
			new Type1840_F(visit).Method14110_B();
			break;
		case VisitPurpose.Scammer:
			new Type2193_h(visit).Method14110_B();
			break;
		case VisitPurpose.DropOff:
			var ticket = visit.Ticket;
			if (ticket == null) return;
			if (ticket.PaymentRequired)
			{
				// An accepted job keeps its original price until the register settles it.
				if (ticket.AdvancePaid != 0 || ticket.State != TicketState.Queued) return;
				if (Type841_x.Shop?.AtRegister == true)
					new SosyPaymentDialog(ticket).Method14110_B();
				else
					Type814_X.Method6302_A("Walk to the cash register to collect payment.", ToastKind.Info);
			}
			else if (ticket.IsWarranty)
				new ClaimDialog(visit).Method14110_B();
			else if (ticket.State == TicketState.Offered)
				new ReceptionDialog(visit).Method14110_B();
			break;
		case VisitPurpose.Pickup:
			if (!Method17707_B(visit))
				new HandoverDialog(visit).Method14110_B();
			break;
		}
	}

	private void Method17646_B(string P_0)
	{
		if (Type1422_Q.AnyOpen || Type841_x.Sim == null || !Type841_x.Sim.DayActive || !IsVisibleInTree() || IsQueuedForDeletion())
		{
			return;
		}
		switch (P_0)
		{
		case "counter":
		{
			Type1279_k counterVisit = Type841_x.Sim.CounterVisit;
			if (counterVisit == null)
			{
				Type814_X.Method6302_A(Type870_c.Method6855_b("Belum ada pelanggan di konter."));
				break;
			}
			ShopScene shop = Type841_x.Shop;
			if (Type841_x.Root?.Upstairs != false || !IsInstanceValid(shop) || !shop.AtCounter)
			{
				Type814_X.Method6302_A("Walk to the counter to serve the customer.", ToastKind.Info);
				break;
			}
			shop.FaceCounterCustomer(counterVisit, () => OpenCounterVisit(counterVisit));
			break;
		}
		case "bench":
		case "shelf_queue":
			new JobBoardPanel().Method14110_B();
			break;
		case "shelf_done":
		{
			JobBoardPanel jobBoardPanel = new JobBoardPanel();
			jobBoardPanel.field15551_A = 1;
			jobBoardPanel.Method14110_B();
			break;
		}
		case "komputer":
			Method17709_a(true);
			break;
		default:
			Method17675_b(P_0);
			break;
		}
	}

	private void Method17647_A(int P_0)
	{
		Method17648_f();
		field16980_A.Method15908_A();
		field16982_A.Method15949_B();
		field16977_A.Method15841_A(Type841_x.Sim?.Speed ?? 1f);
		field16994_A = 0.0;
		if (IsInsideTree())
		{
			Method17625_a();
			field17009_A.Method15885_a(P_0);
		}
	}

	private void Method17648_f()
	{
		field17011_A.Clear();
		field17004_a = 0f;
		field17005_c = 0;
		field17006_A = 0L;
		field17007_D = 0;
		field17008_a = null;
		field17003_C = 0;
		foreach (Node child in field16986_A.GetChildren())
		{
			child.QueueFree();
		}
	}

	private void Method17649_A(Type866_B P_0)
	{
		if (IsQueuedForDeletion())
		{
			return;
		}
		Method17648_f();
		field17009_A.Method15886_A();
		Method17635_c();
		field16976_A.Sign.Open = false;
		if (Type841_x.Root?.ModalLayer != null)
		{
			foreach (Type1422_Q item in Type841_x.Root.ModalLayer.GetChildren().OfType<Type1422_Q>().ToList())
			{
				if ((item is ReceptionDialog || item is HandoverDialog || item is JobBoardPanel || item is UpgradePanel || item is Type2106_T || item is Type1726_T || item is PcShopPanel || item is ParcelDialog || item is LapakPosPanel || item is ClaimDialog || item is Type1399_K || item is StoryCardDialog) ? true : false)
				{
					item.Method14116_C();
				}
			}
		}
		new DaySummaryPanel(P_0).Method14110_B();
	}

	private void Method17650_G()
	{
		if (IsQueuedForDeletion())
		{
			return;
		}
		if (Type841_x.Root?.ModalLayer != null)
		{
			foreach (DaySummaryPanel item in Type841_x.Root.ModalLayer.GetChildren().OfType<DaySummaryPanel>().ToList())
			{
				item.QueueFree();
			}
		}
		field17010_A.Clear();
		new Type1731_t().Method14110_B();
	}

	private void Method17651_a(float P_0)
	{
		if (P_0 > 0f)
		{
			field16993_A = P_0;
		}
		field16977_A.Method15841_A(P_0);
		field16994_A = 0.0;
	}

	private void Method17652_A(bool P_0)
	{
		field16976_A.Sign.Open = P_0;
		field16994_A = 0.0;
	}

	private void Method17653_A(Type1279_k P_0)
	{
		field16982_A.Method15946_A();
		field16994_A = 0.0;
	}

	private void Method17654_a(Type1279_k P_0)
	{
		Method17653_A(P_0);
		if (P_0.Phase != VisitPhase.AtCounter)
		{
			if (field17019_A == P_0)
			{
				field17019_A = null;
				field17020_E = 0.0;
			}
		}
		else if (field17019_A != P_0)
		{
			field17019_A = P_0;
			field17020_E = 2.5;
		}
	}

	private void Method17655_A(double P_0)
	{
		if (field17020_E <= 0.0)
		{
			return;
		}
		Type1279_k type1279_k = field17019_A;
		if (type1279_k != null && type1279_k.Phase == VisitPhase.AtCounter && Type1422_Q.AnyOpen)
		{
			GameRoot root = Type841_x.Root;
			if (root != null && root.Current == GameRoot.Screen.Shop)
			{
				field17020_E -= P_0;
				if (!(field17020_E > 0.0))
				{
					Type814_X.Method6302_A((type1279_k.Purpose == VisitPurpose.Scammer) ? Type870_c.Method6859_A("{0} mengaku dari tim Wong Baim", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.Courier) ? Type870_c.Method6855_b("Kurir menunggu di konter membawa paket") : ((type1279_k.Purpose == VisitPurpose.DataBuyer) ? Type870_c.Method6859_A("{0} mau isi paket data", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.Child) ? Type870_c.Method6859_A("{0} mau bertanya soal bapaknya", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.DropOff) ? Type870_c.Method6859_A("{0} menunggu di konter", type1279_k.Name) : (type1279_k.BuysShelfPc ? Type870_c.Method6859_A("{0} mau membeli PC pajangan", type1279_k.Name) : Type870_c.Method6859_A("{0} mau mengambil servisan", type1279_k.Name)))))));
				}
				return;
			}
		}
		field17020_E = 0.0;
	}

	private void Method17656_A(Type863_A P_0)
	{
		field16982_A.Method15946_A();
		field16994_A = 0.0;
	}

	private void Method17657_A(long P_0, long P_1, string P_2)
	{
		if (P_1 != 0L && IsVisibleInTree())
		{
			field16980_A.Method15909_a();
			if (Type1422_Q.AnyOpen)
			{
				field17006_A += P_1;
				field17007_D++;
				field17008_a = P_2;
			}
			else
			{
				Method17658_A(P_1, P_2);
			}
		}
	}

	private void Method17658_A(long P_0, string P_1)
	{
		Method17663_A(Type1077_y.Method10142_b(P_0) + (string.IsNullOrEmpty(P_1) ? "" : ("   " + P_1)), (P_0 > 0) ? field17012_A : field17013_a, 26);
	}

	private void Method17659_g()
	{
		if (field17006_A != 0L)
		{
			Method17658_A(field17006_A, (field17007_D == 1) ? field17008_a : ((field17006_A < 0) ? Type870_c.Method6855_b("Belanja") : null));
		}
		field17006_A = 0L;
		field17007_D = 0;
		field17008_a = null;
	}

	private void Method17660_A(float P_0, float P_1)
	{
		field17004_a += P_1;
		field16998_C = 0.45;
	}

	private void Method17661_A(int P_0, int P_1)
	{
		field17005_c += P_1;
		field16998_C = 0.45;
	}

	private void Method17662_H()
	{
		if (Mathf.Abs(field17004_a) >= 0.05f)
		{
			bool flag = field17004_a > 0f;
			field16980_A.Method15910_B();
			if (flag)
			{
				Type841_x.Audio?.Method561_A("star_gain", -12f, 1.1f);
			}
			Method17663_A(flag ? Type870_c.Method6859_A("Reputasi naik  {0}", Type2049_R.Method17867_A(field17004_a)) : Type870_c.Method6859_A("Reputasi turun  {0}", Type2049_R.Method17867_A(field17004_a)), flag ? Type1419_p.field13943_E : field17013_a, 24);
		}
		if (field17005_c > 0)
		{
			Method17663_A($"+{field17005_c} XP", field17014_B, 24);
		}
		field17004_a = 0f;
		field17005_c = 0;
	}

	private void Method17663_A(string P_0, Color P_1, int P_2)
	{
		Vector2 vector = field16980_A.GetGlobalRect().End - GlobalPosition + new Vector2(-14f, 26f + field17003_C * 42f);
		Type2049_R.Method17859_A(field16986_A, vector, P_0, P_1, P_2, new Vector2(0f, 12f), 2.1f, true, false, true);
		field17003_C = (field17003_C + 1) % 5;
		field16997_b = 1.3;
	}

	private void Method17664_a(int P_0)
	{
		field17010_A.Enqueue(P_0);
		field16999_c = 0.9;
	}

	private void Method17665_A(Type863_A P_0, Type1284_m P_1)
	{
		if (P_1 != null && !P_1.field12771_A && !P_1.field12772_a)
		{
			field17011_A.Enqueue(P_1);
		}
	}

	private void Method17666_A(Type1284_m P_0)
	{
		Vector2 vector = base.Size * new Vector2(0.42f, 0.5f);
		try
		{
			ShopScene shop = Type841_x.Shop;
			if (shop != null && GodotObject.IsInstanceValid(shop) && shop.Layout != null)
			{
				Vector2? vector2 = Type2049_R.Method17862_A(this, shop.Layout.Method18700_A(0).field17895_A + new Vector3(0f, 1.5f, 0f));
				if (vector2.HasValue)
				{
					vector = vector2.Value;
				}
			}
		}
		catch (Exception)
		{
		}
		vector = new Vector2(Mathf.Clamp(vector.X, 80f, base.Size.X - 80f), Mathf.Clamp(vector.Y, 120f, base.Size.Y - 160f));
		bool field17180_A = P_0.field12776_A >= 3f;
		int num = Mathf.Clamp(Mathf.CeilToInt(P_0.field12776_A), 1, 5);
		Vector2 vector3 = field16980_A.Stars.GetGlobalRect().GetCenter() - base.GlobalPosition;
		for (int i = 0; i < num; i++)
		{
			Type2136_z type2136_z = new Type2136_z
			{
				field17581_A = (field17180_A ? Type1419_p.field13943_E : new Color("#B9B3A6"))
			};
			field16986_A.AddChild(type2136_z, forceReadableName: false, InternalMode.Disabled);
			int field17181_A = i;
			float s = (float)Math.PI * 2f * (float)i / (float)num - (float)Math.PI / 2f;
			Vector2 vector4 = vector + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * ((num > 1) ? 46f : 0f);
			type2136_z.Method18253_A(vector4, vector3 + new Vector2(((float)field17181_A - (float)(num - 1) * 0.5f) * 14f, 0f), (float)i * 0.07f, 0.62f + (float)i * 0.04f, delegate
			{
				if (GodotObject.IsInstanceValid(this))
				{
					field16980_A.Method15910_B();
					if (field17180_A)
					{
						Type841_x.Audio?.Method561_A("star_gain", -13f, 1f + (float)field17181_A * 0.07f, 0f, 0f);
					}
				}
			});
		}
		Vector2 vector5 = vector + new Vector2(0f, -78f);
		ActorBubbles actorBubbles = ((Type841_x.Shop == null || !GodotObject.IsInstanceValid(Type841_x.Shop)) ? null : Type841_x.Shop.Actors?.Bubbles);
		if (actorBubbles != null && GodotObject.IsInstanceValid(actorBubbles) && actorBubbles.Visible)
		{
			Vector2 vector6 = new Vector2(280f, 84f);
			Vector2 vector7 = new Vector2(0f, 20f);
			vector5 = actorBubbles.Method77_A(vector5 - vector7, vector6) + vector7;
		}
		vector5.Y = Mathf.Max(vector5.Y, 64f);
		Type2049_R.Method17859_A(field16986_A, vector5, Type870_c.Method6855_b(Type1207_C.Method11548_B(P_0.field12776_A)), field17180_A ? Type1419_p.field13943_E : field17013_a, 30, new Vector2(0f, -40f), 1.7f, false, true);
	}

	private void Method17669_h()
	{
		field17024_A = new Type1688_B
		{
			Label = Type870_c.Method6855_b("Naik ke lantai atas"),
			field15130_A = () => LoftGuideShown,
			field15131_A = Method17672_I,
			field15132_A = Method17670_A
		};
		field17023_a = new Type295_x(field17024_A)
		{
			Name = "StairsPointer"
		};
		AddChild(field17023_a, forceReadableName: false, InternalMode.Disabled);
	}

	private Vector2 Method17670_A(Rect2 P_0)
	{
		float num = Type1419_p.FontBold.GetStringSize(field17024_A?.Label ?? "", HorizontalAlignment.Left, -1f, 26, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 44f;
		Rect2 b = new Rect2(P_0.GetCenter().X - num * 0.5f, P_0.Position.Y - 156f, num, 156f);
		if (b.Position.Y < 8f)
		{
			return Vector2.Down;
		}
		Control[] array = new Control[4] { field16975_A, field16980_A, field16982_A, field16978_A };
		foreach (Control control in array)
		{
			if (control != null && GodotObject.IsInstanceValid(control) && control.IsVisibleInTree() && control.GetGlobalRect().Grow(10f).Intersects(b))
			{
				return Vector2.Down;
			}
		}
		return Vector2.Up;
	}

	private Rect2? Method17672_I()
	{
		ShopScene shopScene = Type841_x.Root?.FloorScene;
		if (shopScene == null || !GodotObject.IsInstanceValid(shopScene) || !shopScene.Active || !shopScene.CameraSettled)
		{
			return null;
		}
		(string, string)? loftGuideTarget = LoftGuideTarget;
		if (loftGuideTarget.HasValue)
		{
			(string, string) valueOrDefault = loftGuideTarget.GetValueOrDefault();
			Aabb? aabb = shopScene.Method18777_b(valueOrDefault.Item1);
			if (aabb.HasValue)
			{
				Aabb valueOrDefault2 = aabb.GetValueOrDefault();
				field17024_A.Label = valueOrDefault.Item2;
				Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
				Vector2 vector2 = -vector;
				for (int i = 0; i < 8; i++)
				{
					Vector2 with = shopScene.Method18765_A(valueOrDefault2.GetEndpoint(i));
					vector = vector.Min(with);
					vector2 = vector2.Max(with);
				}
				Rect2 rect = new Rect2(vector, vector2 - vector);
				if (!GetViewportRect().Grow(-8f).Encloses(rect))
				{
					return null;
				}
				return rect;
			}
		}
		return null;
	}

	private void Method17673_B(Type1218_G P_0)
	{
		if (P_0.LoftReady && P_0.LoftNewsPending && !field17025_a && Interactive && !P_0.Preparing && field17000_D >= 1.0 && !Type775_U.TourRunning)
		{
			Method17674_b(P_0);
		}
	}

	private void Method17674_b(Type1218_G P_0)
	{
		Type2031_D type2031_D = new Type2031_D();
		type2031_D.field17183_A = this;
		type2031_D.field17184_A = P_0;
		field17025_a = true;
		type2031_D.field17184_A.Method11926_y();
		string field12663_a = Type870_c.Method6855_b("LANTAI ATAS");
		type2031_D.field17185_A = new Type1276_K[2]
		{
			new Type1276_K
			{
				field12662_A = "loft_1",
				field12663_a = field12663_a,
				field12664_B = Type870_c.Method6855_b("Tukang sudah pulang"),
				field12666_A = Type1472_V.Kind.ArrowUp,
				field12665_b = Type870_c.Method6855_b("Pagi ini tidak ada lagi suara palu. Di sisi ruang bengkel berdiri tangga kayu yang masih berbau pelitur.")
			}.Method12849_A(Type870_c.Method6855_b("Lanjut")),
			new Type1276_K
			{
				field12662_A = "loft_2",
				field12663_a = field12663_a,
				field12664_B = Type870_c.Method6855_b("Satu lantai lagi"),
				field12666_A = Type1472_V.Kind.ArrowUp,
				field12665_b = Type870_c.Method6855_b("Di atas toko kini ada kamar untuk Mas Raka. Isinya baru tikar, bantal, dan selimut. Ruang di sebelahnya masih kosong: itu ruang kerja untuk proyekmu sendiri.")
			}.Method12849_A(Type870_c.Method6855_b("Lihat kamarnya"))
		};
		type2031_D.Method17751_A(0);
	}

	private bool Method17675_b(string P_0)
	{
		switch (P_0)
		{
		case "stairs":
			if (Type841_x.Root.Upstairs)
			{
				Type841_x.Root.Method6490_A();
			}
			else
			{
				Type841_x.Root.Method6489_g();
			}
			return true;
		case "bed":
		{
			Type841_x.State?.Method6805_A("loft_catalog");
			UpgradePanel upgradePanel = new UpgradePanel();
			upgradePanel.field17674_A = 5;
			upgradePanel.Method14110_B();
			return true;
		}
		case "meja_proyek":
			if (Type841_x.Sim.Project != null)
			{
				Type841_x.State?.Method6805_A("resto_g_desk");
			}
			if (Type841_x.Sim.Project == null && Type841_x.Sim.Junk.Count > 0)
			{
				Type1992_Q type1992_Q = new Type1992_Q();
				type1992_Q.field16926_A = true;
				type1992_Q.Method14110_B();
			}
			else
			{
				new Type1999_q().Method14110_B();
			}
			return true;
		case "rak_rongsok":
			if (Type841_x.Sim.Junk.Count > 0)
			{
				Type841_x.State?.Method6805_A("resto_g_junk");
			}
			new Type1992_Q().Method14110_B();
			return true;
		case "rak_pajang":
		{
			if (Type841_x.Sim.Shelf.Count > 0)
			{
				Type841_x.State?.Method6805_A("resto_g_rack");
			}
			Type2005_R type2005_R = new Type2005_R();
			type2005_R.field16949_A = Math.Max(0, Type841_x.Root.FloorScene?.ClickedRack ?? 0);
			type2005_R.Method14110_B();
			return true;
		}
		case "lemari_part":
			new Type2013_r().Method14110_B();
			return true;
		case "papan_koleksi":
			new Type1866_m().Method14110_B();
			return true;
		case "vlog":
			Method17684_c(P_0);
			new Type2198_I().Method14110_B();
			return true;
		case "loak":
			Method17684_c(P_0);
			new Type1985_p().Method14110_B();
			return true;
		case "kolektor":
			new Type1847_K().Method14110_B();
			return true;
		default:
			return false;
		}
	}

	public static bool Method17676_i()
	{
		Type2033_E CS_0024_003C_003E8__locals7 = new Type2033_E();
		CS_0024_003C_003E8__locals7.field17190_A = Type841_x.Sim;
		Type867_b state = Type841_x.State;
		if (CS_0024_003C_003E8__locals7.field17190_A == null || state == null || Type841_x.Root == null || !CS_0024_003C_003E8__locals7.field17190_A.LoftReady || !CS_0024_003C_003E8__locals7.field17190_A.Method11994_aF())
		{
			return false;
		}
		Type979_Q.Method7718_a("malam di lantai atas");
		if (state.Method6804_B("night_story"))
		{
			CS_0024_003C_003E8__locals7.Method17757_A();
			return true;
		}
		state.Method6805_A("night_story");
		string field12663_a = Type870_c.Method6855_b("LANTAI ATAS");
		CS_0024_003C_003E8__locals7.field17191_A = new Type1276_K[2]
		{
			new Type1276_K
			{
				field12662_A = "night_1",
				field12663_a = field12663_a,
				field12664_B = Type870_c.Method6855_b("Toko sudah sepi"),
				field12666_A = Type1472_V.Kind.Clock,
				field12665_b = Type870_c.Method6855_b("Papan TUTUP sudah dibalik dan pintu dikunci. Semua sudah pulang, jalan di depan toko mulai lengang.")
			}.Method12849_A(Type870_c.Method6855_b("Lanjut")),
			new Type1276_K
			{
				field12662_A = "night_2",
				field12663_a = field12663_a,
				field12664_B = Type870_c.Method6855_b("Malam untuk proyekmu"),
				field12666_A = Type1472_V.Kind.ArrowUp,
				field12665_b = Type870_c.Method6859_A("Di atas, proyekmu menunggu. Tidak ada pelanggan, tidak ada tenggat: kerjakan sampai jam {0}, lalu tidur. Besok kamu tidak Capek.", Type1077_y.Method10143_A(1320f))
			}.Method12849_A(Type870_c.Method6855_b("Naik ke Atas"))
		};
		Callable.From(delegate
		{
			CS_0024_003C_003E8__locals7.Method17759_A(0);
		}).CallDeferred();
		return true;
	}

	private void Method17677_J()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.LoftReady)
		{
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			if (Type841_x.Root.Upstairs)
			{
				Type841_x.Root.Method6490_A();
			}
			else
			{
				Type841_x.Root.Method6489_g();
			}
		}
	}

	private void Method17680_j()
	{
		field17033_B = new Type1450_T
		{
			Name = "Outside",
			field14080_A = 64f,
			field14082_A = Type1472_V.Kind.Cart,
			field14083_A = " ",
			field14084_A = 18,
			field14085_A = Type1419_p.field13951_I,
			Visible = false
		};
		field17033_B.A(Method17685_k);
		field17033_B.MouseEntered += delegate
		{
			Method17634_A("outside", field17033_B);
		};
		field17033_B.MouseExited += delegate
		{
			Method17634_A(null, field17033_B);
		};
		AddChild(field17033_B, forceReadableName: false, InternalMode.Disabled);
	}

	public static string Method17681_C(Type1218_G P_0)
	{
		if (P_0 == null || !P_0.DayActive || Type841_x.Root == null)
		{
			return null;
		}
		string text = (P_0.VlogHere ? "vlog" : ((P_0.LoakHere && (P_0.LoakOffer.Count > 0 || P_0.LoakParts.Count > 0)) ? "loak" : null));
		if (text == null)
		{
			return null;
		}
		if (!Type841_x.Root.Upstairs)
		{
			ShopScene shop = Type841_x.Shop;
			if (shop != null && GodotObject.IsInstanceValid(shop) && !((text == "vlog") ? shop.VlogShown : shop.LoakShown))
			{
				return null;
			}
		}
		return text;
	}

	private static string Method17682_C(string P_0)
	{
		if (!(P_0 == "vlog"))
		{
			return Type870_c.Method6860_d("Pak Loak");
		}
		return "Wong Baim";
	}

	private string Method17683_K()
	{
		if (field17034_F == null)
		{
			return "";
		}
		string text = Method17682_C(field17034_F);
		if (!Type976_p.IsMobile)
		{
			return Type870_c.Method6859_A("{0} menunggu di depan toko. Klik untuk menemuinya.", text);
		}
		return Type870_c.Method6859_A("{0} menunggu di depan toko. Ketuk untuk menemuinya.", text);
	}

	private void Method17684_c(string P_0)
	{
		field17035_f = P_0;
		field17036_d = Type841_x.State?.Day ?? (-1);
	}

	private void Method17685_k()
	{
		if (!Interactive || field17034_F == null)
		{
			return;
		}
		Method17635_c();
		string field17195_A = field17034_F;
		Type841_x.Audio?.Method561_A("ui_click", -4f);
		if (Type841_x.Root.Upstairs)
		{
			Type841_x.Root.Method6490_A(delegate
			{
				Type814_X.Method6301_b(field17195_A);
			});
		}
		else
		{
			Type814_X.Method6301_b(field17195_A);
		}
	}

	private void Method17686_c(Type1218_G P_0)
	{
		if (field17033_B == null)
		{
			return;
		}
		string text = ((field17000_D >= 1.0) ? Method17681_C(P_0) : null);
		if (text != null && field17035_f == text && field17036_d == Type841_x.State.Day)
		{
			text = null;
		}
		if (text == null)
		{
			if (field17033_B.Visible)
			{
				if (field16988_a == field17033_B)
				{
					Method17635_c();
				}
				field17033_B.Visible = false;
			}
			field17034_F = null;
			return;
		}
		Type1472_V.Kind field14082_A = ((text == "vlog") ? Type1472_V.Kind.Video : Type1472_V.Kind.Cart);
		if (text != field17034_F || !field17033_B.Visible)
		{
			field17034_F = text;
			field17033_B.field14082_A = field14082_A;
			field17033_B.field14083_A = Method17682_C(text);
			field17033_B.field14089_B = true;
			field17033_B.Visible = true;
			field17033_B.Method14244_a();
			if (IsVisibleInTree())
			{
				Type1419_p.Method14089_A(field17033_B, 1.2f, 0.3f);
			}
		}
		float safeTop = Type976_p.SafeTop;
		float num = TicketsTop + safeTop + 44f;
		float b = GetViewportRect().Size.Y - 250f - Type976_p.SafeBottom;
		float value = num;
		ShopScene shopScene = Type841_x.Root?.FloorScene;
		if (!Type841_x.Root.Upstairs && shopScene != null && GodotObject.IsInstanceValid(shopScene) && shopScene.Active)
		{
			Aabb? aabb = shopScene.Method18777_b(text);
			if (aabb.HasValue)
			{
				value = shopScene.Method18765_A(aabb.GetValueOrDefault().GetCenter()).Y - 32f - 4f;
			}
		}
		value = Mathf.Clamp(value, num, Mathf.Max(num, b));
		Vector2 vector = new Vector2(field16982_A.GetGlobalRect().End.X + 8f, value);
		if (!field17033_B.Position.IsEqualApprox(vector))
		{
			field17033_B.Position = vector;
		}
	}

	private void Method17689_L()
	{
		Type814_X.A(Method17691_D);
		Type814_X.B(Method17691_D);
		Type814_X.A(Method17692_A);
		Type814_X.I(Method17693_M);
	}

	private void Method17690_l()
	{
		Type814_X.a(Method17691_D);
		Type814_X.b(Method17691_D);
		Type814_X.a(Method17692_A);
		Type814_X.i(Method17693_M);
	}

	private void Method17691_D(string P_0)
	{
		Method17694_m();
	}

	private void Method17692_A(string P_0, int P_1)
	{
		Method17694_m();
	}

	private void Method17693_M()
	{
		Method17694_m();
	}

	private void Method17694_m()
	{
		field17040_B = true;
		field16994_A = 0.0;
	}

	private void Method17695_A(Type1218_G P_0, double P_1)
	{
		bool hasSmartStock = P_0.HasSmartStock;
		field17041_F += P_1;
		if (field17040_B || field17041_F >= 2.0)
		{
			field17040_B = false;
			field17041_F = 0.0;
			field17042_E = ((hasSmartStock && P_0.PosHudAlert) ? P_0.Method12111_an().Count : 0);
		}
		Type1775_H.Method15992_A(field16983_A.Pos, field16992_A ? "!" : ((field17042_E > 0) ? field17042_E.ToString() : ""), false, P_0.OutageNow);
	}

	public static string Method17696_D(Type1218_G P_0)
	{
		return "No power.";
	}

	private void Method17700_N()
	{
		field17044_B = new Type295_x(new Type1688_B
		{
			Label = Type1963_P.OpenLabel,
			field15130_A = () => PosGuideShown,
			field15131_A = () => Type1688_B.Method15547_A(field16983_A.Pos),
			field15132_A = (Rect2 P_0) => Vector2.Up
		})
		{
			Name = "PosPointer"
		};
		AddChild(field17044_B, forceReadableName: false, InternalMode.Disabled);
		field17045_b = new Type295_x(new Type1688_B
		{
			Label = Type1678_c.UpgradeLabel,
			field15130_A = () => UpgradeGuideShown,
			field15131_A = () => Type1688_B.Method15547_A(field16983_A.Upgrade),
			field15132_A = (Rect2 P_0) => Vector2.Up
		})
		{
			Name = "UpgradePointer"
		};
		AddChild(field17045_b, forceReadableName: false, InternalMode.Disabled);
	}

	public string Method17705_n()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.OutageNow)
		{
			return Type870_c.Method6855_b("Listrik padam: komputer mati");
		}
		object obj;
		if (sim != null && sim.HasAbsensi)
		{
			Type1213_E pendingLeave = sim.PendingLeave;
			if (pendingLeave == null)
			{
				Type1213_E leaveTomorrow = sim.LeaveTomorrow;
				obj = ((leaveTomorrow != null) ? Type870_c.Method6859_A("Besok {0} cuti", Type1218_G.Method11627_A(leaveTomorrow.Id)) : null);
			}
			else
			{
				obj = Type870_c.Method6859_A("{0} menunggu jawaban cuti", Type1218_G.Method11627_A(pendingLeave.Id));
			}
		}
		else
		{
			obj = null;
		}
		string text = (string)obj;
		string text2 = (field16992_A ? Type870_c.Method6855_b("Ada part yang kurang untuk servisan di rak") : ((field17042_E <= 0) ? null : ((field17042_E == 1) ? Type870_c.Method6855_b("1 part di bawah stok minimum") : Type870_c.Method6859_A("{0} part di bawah stok minimum", field17042_E))));
		string text3 = ((text2 == null) ? (text ?? ((sim != null && sim.HasSmartStock) ? Type870_c.Method6855_b("Pesan part dan pantau stok minimumnya") : Type870_c.Method6855_b("Pesan suku cadang untuk Laci Part"))) : ((text != null) ? (text2 + " · " + text) : text2));
		string text4 = sim?.TrxSaldoLine;
		if (text4 == null)
		{
			return text3;
		}
		return text3 + " · " + text4;
	}

	public bool Method17707_B(Type1279_k P_0)
	{
		if (Interactive)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.Method12430_q(P_0))
			{
				Method17635_c();
				new LapakPosPanel(P_0).Method14110_B();
				return true;
			}
		}
		return false;
	}

	private void Method17708_b(Type1279_k P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && P_0 != null)
		{
			if (sim.TrxAppOn)
			{
				Method17635_c();
				new LapakPosPanel(P_0).Method14110_B();
			}
			else if (sim.Method12452_S(P_0) != null)
			{
				sim.Method12453_A(P_0, -1);
				Type814_X.Method6302_A(sim.HasTransaksi ? Type870_c.Method6859_A("{0} mau isi paket data, tapi aplikasi mati selama listrik padam.", P_0.Name) : Type870_c.Method6859_A("{0} mau isi paket data, toko belum jual.", P_0.Name));
			}
		}
	}

	public void Method17709_a(bool P_0 = false)
    {
        if(Type841_x.Shop?.AtComputer==false) {Type814_X.Method6302_A("Walk to the computer to open Lapak POS.",ToastKind.Info);return;}
		if (!Interactive)
		{
			return;
		}
		Method17635_c();
		if (Type841_x.Sim.OutageNow)
		{
			Type814_X.Method6302_A(Method17696_D(Type841_x.Sim), ToastKind.Bad, "pos_power");
			Type841_x.Audio?.Method561_A("ui_error");
			return;
		}
		LapakPosPanel lapakPosPanel = new LapakPosPanel();
		ShopScene field17196_A = Type841_x.Shop;
		if (P_0 && field17196_A != null && GodotObject.IsInstanceValid(field17196_A) && field17196_A.Active)
		{
			Vector3? posScreenPoint = field17196_A.PosScreenPoint;
			if (posScreenPoint.HasValue)
			{
				Vector3 valueOrDefault = posScreenPoint.GetValueOrDefault();
				bool field17197_A = field17196_A.CameraAtDefault;
				Vector3 field17198_A = field17196_A.CameraFocusTarget;
				float field17199_A = field17196_A.CameraZoomTarget;
				field17196_A.Method18766_a(valueOrDefault, 2.2f, 0.4f);
				if (!field17196_A.CameraSettled)
				{
					lapakPosPanel.field15839_C = 0.32000002f;
				}
				lapakPosPanel.A(delegate
				{
					if (GodotObject.IsInstanceValid(field17196_A) && Type841_x.Shop == field17196_A)
					{
						if (field17197_A)
						{
							field17196_A.Method18767_b(0.45f);
						}
						else
						{
							field17196_A.Method18766_a(field17198_A, field17199_A, 0.45f);
						}
					}
				});
			}
		}
		lapakPosPanel.Method14110_B();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(55)
		{
			new MethodInfo(Type2025_A.field17046_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17047_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17048_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17049_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17050_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17051_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17052_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17053_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17054_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17055_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17056_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "button", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17057_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17058_G, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17059_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17060_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17061_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "speed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sound", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17062_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17063_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17064_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17065_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17066_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17067_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17068_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17069_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17070_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17071_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "speed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17072_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "open", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17073_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17074_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17075_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17076_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17077_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17078_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "xp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "gained", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17079_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17080_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17081_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "level", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17082_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17083_s, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17084_T, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17085_t, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type2025_A.field17086_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17087_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17088_V, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17089_v, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17090_W, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17091_w, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17092_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17093_x, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17094_Y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17095_y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "level", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2025_A.field17096_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17097_z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17098_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17099_aa, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2025_A.field17100_aB, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2025_A.field17046_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17047_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17048_B && P_1.Count == 0)
		{
			Method17621_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17049_b && P_1.Count == 0)
		{
			Method17625_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17050_C && P_1.Count == 3)
		{
			Method17627_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17051_c && P_1.Count == 0)
		{
			Method17628_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17052_D && P_1.Count == 0)
		{
			Method17629_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17053_d && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17054_E && P_1.Count == 1)
		{
			Method17631_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17055_e && P_1.Count == 0)
		{
			Method17632_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17056_F && P_1.Count == 2)
		{
			Method17634_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17057_f && P_1.Count == 0)
		{
			Method17635_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17058_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17636_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2025_A.field17059_g && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17060_H && P_1.Count == 0)
		{
			Method17639_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17061_h && P_1.Count == 2)
		{
			Method17640_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17062_I && P_1.Count == 0)
		{
			Method17641_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17063_i && P_1.Count == 1)
		{
			Method17642_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17064_J && P_1.Count == 0)
		{
			Method17643_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17065_j && P_1.Count == 0)
		{
			Method17644_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17066_K && P_1.Count == 0)
		{
			Method17645_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17067_k && P_1.Count == 1)
		{
			Method17646_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17068_L && P_1.Count == 1)
		{
			Method17647_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17069_l && P_1.Count == 0)
		{
			Method17648_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17070_M && P_1.Count == 0)
		{
			Method17650_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17071_m && P_1.Count == 1)
		{
			Method17651_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17072_N && P_1.Count == 1)
		{
			Method17652_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17073_n && P_1.Count == 1)
		{
			Method17655_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17074_O && P_1.Count == 3)
		{
			Method17657_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17075_o && P_1.Count == 2)
		{
			Method17658_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17076_P && P_1.Count == 0)
		{
			Method17659_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17077_p && P_1.Count == 2)
		{
			Method17660_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17078_Q && P_1.Count == 2)
		{
			Method17661_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17079_q && P_1.Count == 0)
		{
			Method17662_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17080_R && P_1.Count == 3)
		{
			Method17663_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17081_r && P_1.Count == 1)
		{
			Method17664_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17082_S && P_1.Count == 0)
		{
			Method17669_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17083_s && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method17670_A(VariantUtils.ConvertTo<Rect2>(in P_1[0])));
			return true;
		}
		if (method == Type2025_A.field17084_T && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method17675_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2025_A.field17085_t && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method17676_i());
			return true;
		}
		if (method == Type2025_A.field17086_U && P_1.Count == 0)
		{
			Method17677_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17087_u && P_1.Count == 0)
		{
			Method17680_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17088_V && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17682_C(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2025_A.field17089_v && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17683_K());
			return true;
		}
		if (method == Type2025_A.field17090_W && P_1.Count == 1)
		{
			Method17684_c(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17091_w && P_1.Count == 0)
		{
			Method17685_k();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17092_X && P_1.Count == 0)
		{
			Method17689_L();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17093_x && P_1.Count == 0)
		{
			Method17690_l();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17094_Y && P_1.Count == 1)
		{
			Method17691_D(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17095_y && P_1.Count == 2)
		{
			Method17692_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17096_Z && P_1.Count == 0)
		{
			Method17693_M();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17097_z && P_1.Count == 0)
		{
			Method17694_m();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17098_aA && P_1.Count == 0)
		{
			Method17700_N();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17099_aa && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17705_n());
			return true;
		}
		if (method == Type2025_A.field17100_aB && P_1.Count == 1)
		{
			Method17709_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17712_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2025_A.field17050_C && P_1.Count == 3)
		{
			Method17627_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2025_A.field17085_t && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method17676_i());
			return true;
		}
		if (method == Type2025_A.field17088_V && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17682_C(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2025_A.field17046_A)
		{
			return true;
		}
		if (method == Type2025_A.field17047_a)
		{
			return true;
		}
		if (method == Type2025_A.field17048_B)
		{
			return true;
		}
		if (method == Type2025_A.field17049_b)
		{
			return true;
		}
		if (method == Type2025_A.field17050_C)
		{
			return true;
		}
		if (method == Type2025_A.field17051_c)
		{
			return true;
		}
		if (method == Type2025_A.field17052_D)
		{
			return true;
		}
		if (method == Type2025_A.field17053_d)
		{
			return true;
		}
		if (method == Type2025_A.field17054_E)
		{
			return true;
		}
		if (method == Type2025_A.field17055_e)
		{
			return true;
		}
		if (method == Type2025_A.field17056_F)
		{
			return true;
		}
		if (method == Type2025_A.field17057_f)
		{
			return true;
		}
		if (method == Type2025_A.field17058_G)
		{
			return true;
		}
		if (method == Type2025_A.field17059_g)
		{
			return true;
		}
		if (method == Type2025_A.field17060_H)
		{
			return true;
		}
		if (method == Type2025_A.field17061_h)
		{
			return true;
		}
		if (method == Type2025_A.field17062_I)
		{
			return true;
		}
		if (method == Type2025_A.field17063_i)
		{
			return true;
		}
		if (method == Type2025_A.field17064_J)
		{
			return true;
		}
		if (method == Type2025_A.field17065_j)
		{
			return true;
		}
		if (method == Type2025_A.field17066_K)
		{
			return true;
		}
		if (method == Type2025_A.field17067_k)
		{
			return true;
		}
		if (method == Type2025_A.field17068_L)
		{
			return true;
		}
		if (method == Type2025_A.field17069_l)
		{
			return true;
		}
		if (method == Type2025_A.field17070_M)
		{
			return true;
		}
		if (method == Type2025_A.field17071_m)
		{
			return true;
		}
		if (method == Type2025_A.field17072_N)
		{
			return true;
		}
		if (method == Type2025_A.field17073_n)
		{
			return true;
		}
		if (method == Type2025_A.field17074_O)
		{
			return true;
		}
		if (method == Type2025_A.field17075_o)
		{
			return true;
		}
		if (method == Type2025_A.field17076_P)
		{
			return true;
		}
		if (method == Type2025_A.field17077_p)
		{
			return true;
		}
		if (method == Type2025_A.field17078_Q)
		{
			return true;
		}
		if (method == Type2025_A.field17079_q)
		{
			return true;
		}
		if (method == Type2025_A.field17080_R)
		{
			return true;
		}
		if (method == Type2025_A.field17081_r)
		{
			return true;
		}
		if (method == Type2025_A.field17082_S)
		{
			return true;
		}
		if (method == Type2025_A.field17083_s)
		{
			return true;
		}
		if (method == Type2025_A.field17084_T)
		{
			return true;
		}
		if (method == Type2025_A.field17085_t)
		{
			return true;
		}
		if (method == Type2025_A.field17086_U)
		{
			return true;
		}
		if (method == Type2025_A.field17087_u)
		{
			return true;
		}
		if (method == Type2025_A.field17088_V)
		{
			return true;
		}
		if (method == Type2025_A.field17089_v)
		{
			return true;
		}
		if (method == Type2025_A.field17090_W)
		{
			return true;
		}
		if (method == Type2025_A.field17091_w)
		{
			return true;
		}
		if (method == Type2025_A.field17092_X)
		{
			return true;
		}
		if (method == Type2025_A.field17093_x)
		{
			return true;
		}
		if (method == Type2025_A.field17094_Y)
		{
			return true;
		}
		if (method == Type2025_A.field17095_y)
		{
			return true;
		}
		if (method == Type2025_A.field17096_Z)
		{
			return true;
		}
		if (method == Type2025_A.field17097_z)
		{
			return true;
		}
		if (method == Type2025_A.field17098_aA)
		{
			return true;
		}
		if (method == Type2025_A.field17099_aa)
		{
			return true;
		}
		if (method == Type2025_A.field17100_aB)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2026_a.field17126_m)
		{
			field16975_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type2026_a.field17127_N)
		{
			field16976_A = VariantUtils.ConvertTo<Type1737_g>(in value);
			return true;
		}
		if (name == Type2026_a.field17128_n)
		{
			field16977_A = VariantUtils.ConvertTo<Type1749_J>(in value);
			return true;
		}
		if (name == Type2026_a.field17129_O)
		{
			field16978_A = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type2026_a.field17130_o)
		{
			field16979_a = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type2026_a.field17131_P)
		{
			field16980_A = VariantUtils.ConvertTo<Type1761_m>(in value);
			return true;
		}
		if (name == Type2026_a.field17132_p)
		{
			field16981_A = VariantUtils.ConvertTo<Type1395_O>(in value);
			return true;
		}
		if (name == Type2026_a.field17133_Q)
		{
			field16982_A = VariantUtils.ConvertTo<Type1769_g>(in value);
			return true;
		}
		if (name == Type2026_a.field17134_q)
		{
			field16983_A = VariantUtils.ConvertTo<Type1775_H>(in value);
			return true;
		}
		if (name == Type2026_a.field17135_R)
		{
			field16984_A = VariantUtils.ConvertTo<Type1788_I>(in value);
			return true;
		}
		if (name == Type2026_a.field17136_r)
		{
			field16985_A = VariantUtils.ConvertTo<Type1784_h>(in value);
			return true;
		}
		if (name == Type2026_a.field17137_S)
		{
			field16986_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type2026_a.field17138_s)
		{
			field16987_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2026_a.field17139_T)
		{
			field16988_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type2026_a.field17140_t)
		{
			field16989_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17141_U)
		{
			field16990_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17142_u)
		{
			field16991_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17143_V)
		{
			field16992_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2026_a.field17144_v)
		{
			field16993_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2026_a.field17145_W)
		{
			field16994_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17146_w)
		{
			field16995_a = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17147_X)
		{
			field16996_B = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17148_x)
		{
			field16997_b = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17149_Y)
		{
			field16998_C = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17150_y)
		{
			field16999_c = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17151_Z)
		{
			field17000_D = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17152_z)
		{
			field17002_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17153_aA)
		{
			field17003_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17154_aa)
		{
			field17004_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2026_a.field17155_aB)
		{
			field17005_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17156_ab)
		{
			field17006_A = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type2026_a.field17157_aC)
		{
			field17007_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17158_ac)
		{
			field17008_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2026_a.field17159_aD)
		{
			field17009_A = VariantUtils.ConvertTo<Type1757_G>(in value);
			return true;
		}
		if (name == Type2026_a.field17160_ad)
		{
			field17016_A = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type2026_a.field17161_aE)
		{
			field17020_E = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17162_ae)
		{
			field17023_a = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type2026_a.field17163_aF)
		{
			field17025_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2026_a.field17164_af)
		{
			field17033_B = VariantUtils.ConvertTo<Type1450_T>(in value);
			return true;
		}
		if (name == Type2026_a.field17165_aG)
		{
			field17034_F = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2026_a.field17166_ag)
		{
			field17035_f = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2026_a.field17167_aH)
		{
			field17036_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17168_ah)
		{
			field17040_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2026_a.field17169_aI)
		{
			field17041_F = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2026_a.field17170_ai)
		{
			field17042_E = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2026_a.field17171_aJ)
		{
			field17044_B = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type2026_a.field17172_aj)
		{
			field17045_b = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type1450_T from;
		if (name == Type2026_a.field17101_A)
		{
			from = MenuButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2026_a.field17102_a)
		{
			from = CameraButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type2026_a.field17103_B)
		{
			from2 = CameraButtonShown;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Control from3;
		if (name == Type2026_a.field17104_b)
		{
			from3 = WalletPanel;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2026_a.field17105_C)
		{
			from3 = ClockPanel;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2026_a.field17106_c)
		{
			from3 = SignControl;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2026_a.field17107_D)
		{
			from = BenchNavButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2026_a.field17108_d)
		{
			from2 = Interactive;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2026_a.field17109_E)
		{
			from2 = PrepGuideShown;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Rect2 from4;
		if (name == Type2026_a.field17110_e)
		{
			from4 = PrepArrow;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2026_a.field17111_F)
		{
			value = VariantUtils.CreateFrom<float>(TicketsTop);
			return true;
		}
		if (name == Type2026_a.field17112_f)
		{
			from4 = LoftArrow;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2026_a.field17113_G)
		{
			from2 = LoftGuideShown;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2026_a.field17114_g)
		{
			from = OutsideButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2026_a.field17115_H)
		{
			value = VariantUtils.CreateFrom<string>(OutsideGuest);
			return true;
		}
		if (name == Type2026_a.field17116_h)
		{
			from = PosNavButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2026_a.field17117_I)
		{
			from2 = PosButtonShown;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2026_a.field17118_i)
		{
			from2 = PosGuideShown;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2026_a.field17119_J)
		{
			from4 = PosArrow;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2026_a.field17120_j)
		{
			from4 = PosArrowWord;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2026_a.field17121_K)
		{
			from = UpgradeNavButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2026_a.field17122_k)
		{
			from2 = UpgradeGuideShown;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2026_a.field17123_L)
		{
			from4 = UpgradeArrow;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2026_a.field17124_l)
		{
			from4 = UpgradeArrowWord;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2026_a.field17125_M)
		{
			from = CounterNavButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2026_a.field17126_m)
		{
			value = VariantUtils.CreateFrom(in field16975_A);
			return true;
		}
		if (name == Type2026_a.field17127_N)
		{
			value = VariantUtils.CreateFrom(in field16976_A);
			return true;
		}
		if (name == Type2026_a.field17128_n)
		{
			value = VariantUtils.CreateFrom(in field16977_A);
			return true;
		}
		if (name == Type2026_a.field17129_O)
		{
			value = VariantUtils.CreateFrom(in field16978_A);
			return true;
		}
		if (name == Type2026_a.field17130_o)
		{
			value = VariantUtils.CreateFrom(in field16979_a);
			return true;
		}
		if (name == Type2026_a.field17131_P)
		{
			value = VariantUtils.CreateFrom(in field16980_A);
			return true;
		}
		if (name == Type2026_a.field17132_p)
		{
			value = VariantUtils.CreateFrom(in field16981_A);
			return true;
		}
		if (name == Type2026_a.field17133_Q)
		{
			value = VariantUtils.CreateFrom(in field16982_A);
			return true;
		}
		if (name == Type2026_a.field17134_q)
		{
			value = VariantUtils.CreateFrom(in field16983_A);
			return true;
		}
		if (name == Type2026_a.field17135_R)
		{
			value = VariantUtils.CreateFrom(in field16984_A);
			return true;
		}
		if (name == Type2026_a.field17136_r)
		{
			value = VariantUtils.CreateFrom(in field16985_A);
			return true;
		}
		if (name == Type2026_a.field17137_S)
		{
			value = VariantUtils.CreateFrom(in field16986_A);
			return true;
		}
		if (name == Type2026_a.field17138_s)
		{
			value = VariantUtils.CreateFrom(in field16987_A);
			return true;
		}
		if (name == Type2026_a.field17139_T)
		{
			value = VariantUtils.CreateFrom(in field16988_a);
			return true;
		}
		if (name == Type2026_a.field17140_t)
		{
			value = VariantUtils.CreateFrom(in field16989_A);
			return true;
		}
		if (name == Type2026_a.field17141_U)
		{
			value = VariantUtils.CreateFrom(in field16990_a);
			return true;
		}
		if (name == Type2026_a.field17142_u)
		{
			value = VariantUtils.CreateFrom(in field16991_B);
			return true;
		}
		if (name == Type2026_a.field17143_V)
		{
			value = VariantUtils.CreateFrom(in field16992_A);
			return true;
		}
		if (name == Type2026_a.field17144_v)
		{
			value = VariantUtils.CreateFrom(in field16993_A);
			return true;
		}
		if (name == Type2026_a.field17145_W)
		{
			value = VariantUtils.CreateFrom(in field16994_A);
			return true;
		}
		if (name == Type2026_a.field17146_w)
		{
			value = VariantUtils.CreateFrom(in field16995_a);
			return true;
		}
		if (name == Type2026_a.field17147_X)
		{
			value = VariantUtils.CreateFrom(in field16996_B);
			return true;
		}
		if (name == Type2026_a.field17148_x)
		{
			value = VariantUtils.CreateFrom(in field16997_b);
			return true;
		}
		if (name == Type2026_a.field17149_Y)
		{
			value = VariantUtils.CreateFrom(in field16998_C);
			return true;
		}
		if (name == Type2026_a.field17150_y)
		{
			value = VariantUtils.CreateFrom(in field16999_c);
			return true;
		}
		if (name == Type2026_a.field17151_Z)
		{
			value = VariantUtils.CreateFrom(in field17000_D);
			return true;
		}
		if (name == Type2026_a.field17152_z)
		{
			value = VariantUtils.CreateFrom(in field17002_b);
			return true;
		}
		if (name == Type2026_a.field17153_aA)
		{
			value = VariantUtils.CreateFrom(in field17003_C);
			return true;
		}
		if (name == Type2026_a.field17154_aa)
		{
			value = VariantUtils.CreateFrom(in field17004_a);
			return true;
		}
		if (name == Type2026_a.field17155_aB)
		{
			value = VariantUtils.CreateFrom(in field17005_c);
			return true;
		}
		if (name == Type2026_a.field17156_ab)
		{
			value = VariantUtils.CreateFrom(in field17006_A);
			return true;
		}
		if (name == Type2026_a.field17157_aC)
		{
			value = VariantUtils.CreateFrom(in field17007_D);
			return true;
		}
		if (name == Type2026_a.field17158_ac)
		{
			value = VariantUtils.CreateFrom(in field17008_a);
			return true;
		}
		if (name == Type2026_a.field17159_aD)
		{
			value = VariantUtils.CreateFrom(in field17009_A);
			return true;
		}
		if (name == Type2026_a.field17160_ad)
		{
			value = VariantUtils.CreateFrom(in field17016_A);
			return true;
		}
		if (name == Type2026_a.field17161_aE)
		{
			value = VariantUtils.CreateFrom(in field17020_E);
			return true;
		}
		if (name == Type2026_a.field17162_ae)
		{
			value = VariantUtils.CreateFrom(in field17023_a);
			return true;
		}
		if (name == Type2026_a.field17163_aF)
		{
			value = VariantUtils.CreateFrom(in field17025_a);
			return true;
		}
		if (name == Type2026_a.field17164_af)
		{
			value = VariantUtils.CreateFrom(in field17033_B);
			return true;
		}
		if (name == Type2026_a.field17165_aG)
		{
			value = VariantUtils.CreateFrom(in field17034_F);
			return true;
		}
		if (name == Type2026_a.field17166_ag)
		{
			value = VariantUtils.CreateFrom(in field17035_f);
			return true;
		}
		if (name == Type2026_a.field17167_aH)
		{
			value = VariantUtils.CreateFrom(in field17036_d);
			return true;
		}
		if (name == Type2026_a.field17168_ah)
		{
			value = VariantUtils.CreateFrom(in field17040_B);
			return true;
		}
		if (name == Type2026_a.field17169_aI)
		{
			value = VariantUtils.CreateFrom(in field17041_F);
			return true;
		}
		if (name == Type2026_a.field17170_ai)
		{
			value = VariantUtils.CreateFrom(in field17042_E);
			return true;
		}
		if (name == Type2026_a.field17171_aJ)
		{
			value = VariantUtils.CreateFrom(in field17044_B);
			return true;
		}
		if (name == Type2026_a.field17172_aj)
		{
			value = VariantUtils.CreateFrom(in field17045_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17126_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17127_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17128_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17129_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17130_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17101_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17102_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17103_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17131_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17132_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17133_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17134_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17135_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17136_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17137_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2026_a.field17138_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17139_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17140_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17141_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17142_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17143_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17144_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17145_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17146_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17147_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17148_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17149_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17150_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17151_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17152_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17153_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17154_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17155_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17156_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17157_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2026_a.field17158_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17159_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17104_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17105_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17106_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17107_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17108_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17160_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17109_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2026_a.field17110_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17111_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17161_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17162_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17163_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2026_a.field17112_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17113_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17164_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2026_a.field17165_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2026_a.field17166_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17167_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17114_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2026_a.field17115_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17168_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2026_a.field17169_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2026_a.field17170_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17116_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17117_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17171_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17118_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2026_a.field17119_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2026_a.field17120_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17172_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17121_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2026_a.field17122_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2026_a.field17123_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2026_a.field17124_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2026_a.field17125_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2026_a.field17126_m, Variant.From(in field16975_A));
		P_0.AddProperty(Type2026_a.field17127_N, Variant.From(in field16976_A));
		P_0.AddProperty(Type2026_a.field17128_n, Variant.From(in field16977_A));
		P_0.AddProperty(Type2026_a.field17129_O, Variant.From(in field16978_A));
		P_0.AddProperty(Type2026_a.field17130_o, Variant.From(in field16979_a));
		P_0.AddProperty(Type2026_a.field17131_P, Variant.From(in field16980_A));
		P_0.AddProperty(Type2026_a.field17132_p, Variant.From(in field16981_A));
		P_0.AddProperty(Type2026_a.field17133_Q, Variant.From(in field16982_A));
		P_0.AddProperty(Type2026_a.field17134_q, Variant.From(in field16983_A));
		P_0.AddProperty(Type2026_a.field17135_R, Variant.From(in field16984_A));
		P_0.AddProperty(Type2026_a.field17136_r, Variant.From(in field16985_A));
		P_0.AddProperty(Type2026_a.field17137_S, Variant.From(in field16986_A));
		P_0.AddProperty(Type2026_a.field17138_s, Variant.From(in field16987_A));
		P_0.AddProperty(Type2026_a.field17139_T, Variant.From(in field16988_a));
		P_0.AddProperty(Type2026_a.field17140_t, Variant.From(in field16989_A));
		P_0.AddProperty(Type2026_a.field17141_U, Variant.From(in field16990_a));
		P_0.AddProperty(Type2026_a.field17142_u, Variant.From(in field16991_B));
		P_0.AddProperty(Type2026_a.field17143_V, Variant.From(in field16992_A));
		P_0.AddProperty(Type2026_a.field17144_v, Variant.From(in field16993_A));
		P_0.AddProperty(Type2026_a.field17145_W, Variant.From(in field16994_A));
		P_0.AddProperty(Type2026_a.field17146_w, Variant.From(in field16995_a));
		P_0.AddProperty(Type2026_a.field17147_X, Variant.From(in field16996_B));
		P_0.AddProperty(Type2026_a.field17148_x, Variant.From(in field16997_b));
		P_0.AddProperty(Type2026_a.field17149_Y, Variant.From(in field16998_C));
		P_0.AddProperty(Type2026_a.field17150_y, Variant.From(in field16999_c));
		P_0.AddProperty(Type2026_a.field17151_Z, Variant.From(in field17000_D));
		P_0.AddProperty(Type2026_a.field17152_z, Variant.From(in field17002_b));
		P_0.AddProperty(Type2026_a.field17153_aA, Variant.From(in field17003_C));
		P_0.AddProperty(Type2026_a.field17154_aa, Variant.From(in field17004_a));
		P_0.AddProperty(Type2026_a.field17155_aB, Variant.From(in field17005_c));
		P_0.AddProperty(Type2026_a.field17156_ab, Variant.From(in field17006_A));
		P_0.AddProperty(Type2026_a.field17157_aC, Variant.From(in field17007_D));
		P_0.AddProperty(Type2026_a.field17158_ac, Variant.From(in field17008_a));
		P_0.AddProperty(Type2026_a.field17159_aD, Variant.From(in field17009_A));
		P_0.AddProperty(Type2026_a.field17160_ad, Variant.From(in field17016_A));
		P_0.AddProperty(Type2026_a.field17161_aE, Variant.From(in field17020_E));
		P_0.AddProperty(Type2026_a.field17162_ae, Variant.From(in field17023_a));
		P_0.AddProperty(Type2026_a.field17163_aF, Variant.From(in field17025_a));
		P_0.AddProperty(Type2026_a.field17164_af, Variant.From(in field17033_B));
		P_0.AddProperty(Type2026_a.field17165_aG, Variant.From(in field17034_F));
		P_0.AddProperty(Type2026_a.field17166_ag, Variant.From(in field17035_f));
		P_0.AddProperty(Type2026_a.field17167_aH, Variant.From(in field17036_d));
		P_0.AddProperty(Type2026_a.field17168_ah, Variant.From(in field17040_B));
		P_0.AddProperty(Type2026_a.field17169_aI, Variant.From(in field17041_F));
		P_0.AddProperty(Type2026_a.field17170_ai, Variant.From(in field17042_E));
		P_0.AddProperty(Type2026_a.field17171_aJ, Variant.From(in field17044_B));
		P_0.AddProperty(Type2026_a.field17172_aj, Variant.From(in field17045_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2026_a.field17126_m, out var value))
		{
			field16975_A = value.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17127_N, out var value2))
		{
			field16976_A = value2.As<Type1737_g>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17128_n, out var value3))
		{
			field16977_A = value3.As<Type1749_J>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17129_O, out var value4))
		{
			field16978_A = value4.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17130_o, out var value5))
		{
			field16979_a = value5.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17131_P, out var value6))
		{
			field16980_A = value6.As<Type1761_m>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17132_p, out var value7))
		{
			field16981_A = value7.As<Type1395_O>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17133_Q, out var value8))
		{
			field16982_A = value8.As<Type1769_g>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17134_q, out var value9))
		{
			field16983_A = value9.As<Type1775_H>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17135_R, out var value10))
		{
			field16984_A = value10.As<Type1788_I>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17136_r, out var value11))
		{
			field16985_A = value11.As<Type1784_h>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17137_S, out var value12))
		{
			field16986_A = value12.As<Control>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17138_s, out var value13))
		{
			field16987_A = value13.As<string>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17139_T, out var value14))
		{
			field16988_a = value14.As<Control>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17140_t, out var value15))
		{
			field16989_A = value15.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17141_U, out var value16))
		{
			field16990_a = value16.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17142_u, out var value17))
		{
			field16991_B = value17.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17143_V, out var value18))
		{
			field16992_A = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17144_v, out var value19))
		{
			field16993_A = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17145_W, out var value20))
		{
			field16994_A = value20.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17146_w, out var value21))
		{
			field16995_a = value21.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17147_X, out var value22))
		{
			field16996_B = value22.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17148_x, out var value23))
		{
			field16997_b = value23.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17149_Y, out var value24))
		{
			field16998_C = value24.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17150_y, out var value25))
		{
			field16999_c = value25.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17151_Z, out var value26))
		{
			field17000_D = value26.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17152_z, out var value27))
		{
			field17002_b = value27.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17153_aA, out var value28))
		{
			field17003_C = value28.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17154_aa, out var value29))
		{
			field17004_a = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17155_aB, out var value30))
		{
			field17005_c = value30.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17156_ab, out var value31))
		{
			field17006_A = value31.As<long>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17157_aC, out var value32))
		{
			field17007_D = value32.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17158_ac, out var value33))
		{
			field17008_a = value33.As<string>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17159_aD, out var value34))
		{
			field17009_A = value34.As<Type1757_G>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17160_ad, out var value35))
		{
			field17016_A = value35.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17161_aE, out var value36))
		{
			field17020_E = value36.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17162_ae, out var value37))
		{
			field17023_a = value37.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17163_aF, out var value38))
		{
			field17025_a = value38.As<bool>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17164_af, out var value39))
		{
			field17033_B = value39.As<Type1450_T>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17165_aG, out var value40))
		{
			field17034_F = value40.As<string>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17166_ag, out var value41))
		{
			field17035_f = value41.As<string>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17167_aH, out var value42))
		{
			field17036_d = value42.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17168_ah, out var value43))
		{
			field17040_B = value43.As<bool>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17169_aI, out var value44))
		{
			field17041_F = value44.As<double>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17170_ai, out var value45))
		{
			field17042_E = value45.As<int>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17171_aJ, out var value46))
		{
			field17044_B = value46.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type2026_a.field17172_aj, out var value47))
		{
			field17045_b = value47.As<Type295_x>();
		}
	}

	[CompilerGenerated]
	private void Method17721_O()
	{
		if (Interactive)
		{
			new Type1553_c().Method14110_B();
		}
	}

	[CompilerGenerated]
	private void Method17722_o()
	{
		if (Interactive && CameraButtonShown)
		{
			Type841_x.Audio?.Method561_A("ui_tab", -10f);
			Type841_x.Root?.FloorScene?.Method18767_b(0.5f);
		}
	}

	[CompilerGenerated]
	private bool Method17723_P()
	{
		return PrepGuideShown;
	}

	[CompilerGenerated]
	private Rect2? Method17724_p()
	{
		return Type1688_B.Method15547_A(field16976_A.Sign);
	}

	[CompilerGenerated]
	private void Method17725_B(int P_0)
	{
		Method17640_A(P_0, true);
	}

	[CompilerGenerated]
	private float Method17726_a(float P_0, float P_1)
	{
		return Type1078_Z.Method10154_a(Mathf.Clamp(((float)field17000_D - P_0) / P_1, 0f, 1f));
	}

	[CompilerGenerated]
	private void Method17727_A(Control P_0, Rect2? P_1, ref Type2037_G P_2)
	{
		bool flag = false;
		if (P_1.HasValue)
		{
			Rect2 valueOrDefault = P_1.GetValueOrDefault();
			for (int i = 0; i < field17018_A.Count; i++)
			{
				if (flag)
				{
					break;
				}
				flag = field17018_A[i].Intersects(valueOrDefault);
			}
		}
		float a = Mathf.MoveToward(P_0.Modulate.A, flag ? 0f : 1f, P_2.field17201_A / 0.15f);
		if (!Mathf.IsEqualApprox(a, P_0.Modulate.A))
		{
			P_0.Modulate = new Color(1f, 1f, 1f, a);
		}
	}

	[CompilerGenerated]
	private bool Method17728_Q()
	{
		return LoftGuideShown;
	}

	[CompilerGenerated]
	private void Method17729_q()
	{
		Method17634_A("outside", field17033_B);
	}

	[CompilerGenerated]
	private void Method17730_R()
	{
		Method17634_A(null, field17033_B);
	}

	[CompilerGenerated]
	private bool Method17731_r()
	{
		return PosGuideShown;
	}

	[CompilerGenerated]
	private Rect2? Method17732_S()
	{
		return Type1688_B.Method15547_A(field16983_A.Pos);
	}

	[CompilerGenerated]
	private bool Method17733_s()
	{
		return UpgradeGuideShown;
	}

	[CompilerGenerated]
	private Rect2? Method17734_T()
	{
		return Type1688_B.Method15547_A(field16983_A.Upgrade);
	}
}
