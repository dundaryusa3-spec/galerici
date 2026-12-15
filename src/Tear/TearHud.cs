using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_K;

[ScriptPath("res://src/Tear/TearHud.cs")]
public class TearHud : Control, Type294_X
{
	public class Type1356_A : MethodName
	{
		public static readonly StringName field13302_A = "ToolButton";

		public static readonly StringName field13303_a = "DrawerButton";

		public static readonly StringName field13304_B = "_Ready";

		public static readonly StringName field13305_b = "Dark";

		public static readonly StringName field13306_C = "BuildInfo";

		public static readonly StringName field13307_c = "BuildRight";

		public static readonly StringName field13308_D = "BuildBar";

		public static readonly StringName field13309_d = "BuildTune";

		public static readonly StringName field13310_E = "BuildLegs";

		public static readonly StringName field13311_e = "RefreshLegs";

		public static readonly StringName field13312_F = "HoldPoint";

		public static readonly StringName field13313_f = "BuildDrawer";

		public static readonly StringName field13314_G = "Refresh";

		public static readonly StringName field13315_g = "RefreshDrawer";

		public static readonly StringName field13316_H = "PartOf";

		public static readonly StringName field13317_h = "Say";

		public static readonly StringName field13318_I = "Vpp";

		public static readonly StringName field13319_i = "Nudge";

		public static readonly StringName field13320_J = "Float";

		public static readonly StringName field13321_j = "Pop";

		public static readonly StringName field13322_K = "Grade";

		public static readonly StringName field13323_k = "Card";

		public static readonly StringName field13324_L = "_Process";

		public static readonly StringName field13325_l = "SkipGuide";

		public static readonly StringName field13326_M = "DialSpot";
	}

	public class Type1357_a : PropertyName
	{
		public static readonly StringName field13327_A = "Scene";

		public static readonly StringName field13328_a = "CardUp";

		public static readonly StringName field13329_B = "TestButton";

		public static readonly StringName field13330_b = "FinishButton";

		public static readonly StringName field13331_C = "SuspendButton";

		public static readonly StringName field13332_c = "CardButton";

		public static readonly StringName field13333_D = "Said";

		public static readonly StringName field13334_d = "CardText";

		public static readonly StringName field13335_E = "LegsBackButton";

		public static readonly StringName field13336_e = "LegsUp";

		public static readonly StringName field13337_F = "TuneUp";

		public static readonly StringName field13338_f = "HoldTrack";

		public static readonly StringName field13339_G = "GuideOn";

		public static readonly StringName field13340_g = "GuideTool";

		public static readonly StringName field13341_H = "GuideTunes";

		public static readonly StringName field13342_h = "_s";

		public static readonly StringName field13343_I = "_info";

		public static readonly StringName field13344_i = "_drawer";

		public static readonly StringName field13345_J = "_sayBox";

		public static readonly StringName field13346_j = "_card";

		public static readonly StringName field13347_K = "_alert";

		public static readonly StringName field13348_k = "_tune";

		public static readonly StringName field13349_L = "_signal";

		public static readonly StringName field13350_l = "_signalRow";

		public static readonly StringName field13351_M = "_now";

		public static readonly StringName field13352_m = "_fungsi";

		public static readonly StringName field13353_N = "_asli";

		public static readonly StringName field13354_n = "_trayCount";

		public static readonly StringName field13355_O = "_say";

		public static readonly StringName field13356_o = "_tip";

		public static readonly StringName field13357_P = "_alertText";

		public static readonly StringName field13358_p = "_toolBox";

		public static readonly StringName field13359_Q = "_actions";

		public static readonly StringName field13360_q = "_right";

		public static readonly StringName field13361_R = "_drawerBody";

		public static readonly StringName field13362_r = "_test";

		public static readonly StringName field13363_S = "_finish";

		public static readonly StringName field13364_s = "_suspend";

		public static readonly StringName field13365_T = "_skip";

		public static readonly StringName field13366_t = "_over";

		public static readonly StringName field13367_U = "_pointer";

		public static readonly StringName field13368_u = "_sayLeft";

		public static readonly StringName field13369_V = "_nudge";

		public static readonly StringName field13370_v = "_nudged";

		public static readonly StringName field13371_W = "_drawerKey";

		public static readonly StringName field13372_w = "_legs";

		public static readonly StringName field13373_X = "_legTitle";

		public static readonly StringName field13374_x = "_legText";

		public static readonly StringName field13375_Y = "_legCount";

		public static readonly StringName field13376_y = "_legKind";

		public static readonly StringName field13377_Z = "_alertPoll";
	}

	public class Type1358_B : SignalName
	{
	}

	[CompilerGenerated]
	private sealed class Type1364_E
	{
		public HBoxContainer field13389_A;

		public TearHud field13390_A;

		public Type1459_U field13391_A;

		public float field13392_A;

		public Label field13393_A;

		public Type1459_U field13394_a;

		public float field13395_a;

		public Label field13396_a;

		internal (Type1459_U bar, Label pct) Method13608_A(string P_0, Color P_1, string P_2)
		{
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
			Label label = Type1419_p.Method14071_A(P_0, 30, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
			label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A("0%", 46, Type1419_p.field13939_C, false, HorizontalAlignment.Right, true);
			label2.Name = P_2;
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Type1459_U type1459_U = new Type1459_U
			{
				field14137_a = true,
				field14140_B = false,
				field14138_A = P_1,
				field14139_a = new Color(0f, 0f, 0f, 0.18f),
				CustomMinimumSize = new Vector2(250f, 22f)
			};
			vBoxContainer.AddChild(type1459_U, forceReadableName: false, InternalMode.Disabled);
			field13389_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			return (bar: type1459_U, pct: label2);
		}

		internal void Method13609_A()
		{
			field13390_A.field13259_A.Method13825_m();
		}

		internal void Method13610_A(float P_0)
		{
			field13391_A.Value = field13392_A * P_0;
			field13393_A.Text = Type1077_y.Method10146_B(field13392_A * P_0);
			field13394_a.Value = field13395_a * P_0;
			field13396_a.Text = Type1077_y.Method10146_B(field13395_a * P_0);
		}
	}

	private readonly TearScene field13259_A;

	private PanelContainer field13260_A;

	private PanelContainer field13261_a;

	private PanelContainer field13262_B;

	private PanelContainer field13263_b;

	private PanelContainer field13264_C;

	private PanelContainer field13265_c;

	private Type1459_U field13266_A;

	private Control field13267_A;

	private RichTextLabel field13268_A;

	private Label field13269_A;

	private Label field13270_a;

	private Label field13271_B;

	private Label field13272_b;

	private Label field13273_C;

	private Label field13274_c;

	private GridContainer field13275_A;

	private BoxContainer field13276_A;

	private VBoxContainer field13277_A;

	private VBoxContainer field13278_a;

	private readonly Dictionary<TearTool, Type1450_T> field13279_A = new Dictionary<TearTool, Type1450_T>();

	private Type1446_h field13280_A;

	private Type1446_h field13281_a;

	private Type1446_h field13282_B;

	private Type1446_h field13283_b;

	private Type1365_N field13284_A;

	private Type295_x field13285_A;

	private float field13286_A;

	private float field13287_a;

	private TearTool field13288_A;

	private string field13289_A = "";

	private readonly List<(string Text, Color Color, Vector2 At, float Age)> field13290_A = new List<(string, Color, Vector2, float)>();

	[CompilerGenerated]
	private Type1446_h field13291_C;

	[CompilerGenerated]
	private string field13292_a = "";

	[CompilerGenerated]
	private string field13293_B = "";

	private PanelContainer field13294_D;

	private Label field13295_D;

	private Label field13296_d;

	private Label field13297_E;

	private int field13298_A;

	[CompilerGenerated]
	private Rect2 field13299_A;

	private double field13300_A;

	public static bool field13301_A;

	private static Type1218_G Sim => Type841_x.Sim;

	internal TearScene Scene => field13259_A;

	internal IReadOnlyList<(string Text, Color Color, Vector2 At, float Age)> Grades => field13290_A;

	public bool CardUp
	{
		get
		{
			if (field13263_b != null)
			{
				return GodotObject.IsInstanceValid(field13263_b);
			}
			return false;
		}
	}

	public Type1446_h TestButton => field13280_A;

	public Type1446_h FinishButton => field13281_a;

	public Type1446_h SuspendButton => field13282_B;

	public Type1446_h CardButton
	{
		[CompilerGenerated]
		get
		{
			return field13291_C;
		}
		[CompilerGenerated]
		private set
		{
			field13291_C = value;
		}
	}

	public string Said
	{
		[CompilerGenerated]
		get
		{
			return field13292_a;
		}
		[CompilerGenerated]
		private set
		{
			field13292_a = value;
		}
	}

	public string CardText
	{
		[CompilerGenerated]
		get
		{
			return field13293_B;
		}
		[CompilerGenerated]
		private set
		{
			field13293_B = value;
		}
	}

	public Type1446_h LegsBackButton => field13294_D?.FindChild("LegsBack", recursive: true, owned: false) as Type1446_h;

	public bool LegsUp => field13294_D?.Visible ?? false;

	public bool TuneUp => field13265_c?.Visible ?? false;

	public Rect2 HoldTrack
	{
		[CompilerGenerated]
		get
		{
			return field13299_A;
		}
		[CompilerGenerated]
		private set
		{
			field13299_A = value;
		}
	}

	public bool GuideOn
	{
		get
		{
			if (!Type1045_v.Active || field13301_A)
			{
				Type1039_U settings = Type841_x.Settings;
				if ((settings == null || settings.ShowTutorial) && Type841_x.State != null)
				{
					return !Type841_x.State.Method6804_B("tear_guide_done");
				}
			}
			return false;
		}
	}

	private TearTool GuideTool
	{
		get
		{
			switch (field13259_A.Next.What)
			{
			case "rub":
				return TearTool.Brush;
			case "joint":
			case "sweep":
				return TearTool.Iron;
			case "scope":
				return TearTool.Scope;
			case "discharge":
			{
				TearTool tool = field13259_A.Tool;
				bool flag = ((tool == TearTool.Meter || tool == TearTool.Scope) ? true : false);
				return (!flag) ? field13259_A.Tool : TearTool.Hand;
			}
			default:
				return TearTool.Hand;
			}
		}
	}

	private Rect2? GuideLeg
	{
		get
		{
			TearScene.Type1374_b working = field13259_A.Working;
			if (working == null || !field13259_A.LegsReady)
			{
				return null;
			}
			int num = ((working.field13561_B >= 0) ? working.field13561_B : working.Next);
			if (num < 0)
			{
				return null;
			}
			float num2 = Mathf.Clamp(field13259_A.Method13768_H(working.field13556_A).Length() * 0.5f, 22f, 44f);
			return new Rect2(field13259_A.Method13766_A(working.field13556_A, num) - new Vector2(num2, num2), new Vector2(num2 * 2f, num2 * 2f));
		}
	}

	private TearScene.Type1371_A NextPiece
	{
		get
		{
			if (field13259_A.Next.Node == null || !field13259_A.Pieces.TryGetValue(field13259_A.Next.Node, out var value))
			{
				return null;
			}
			return value;
		}
	}

	private bool GuideTunes
	{
		get
		{
			TearScene.Type1376_C tuning = field13259_A.Tuning;
			if (tuning != null && !tuning.field13573_a)
			{
				return !tuning.field13572_A;
			}
			return false;
		}
	}

	bool Type294_X.Live
	{
		get
		{
			if (GuideOn && !CardUp && field13259_A.Dropping == null && (!field13259_A.Testing || GuideTunes) && !Type1422_Q.AnyOpen && field13259_A.State != null)
			{
				if (!(field13259_A.Next.What != "scope"))
				{
					return field13279_A.ContainsKey(TearTool.Scope);
				}
				return true;
			}
			return false;
		}
	}

	Rect2? Type294_X.Target
	{
		get
		{
			if (GuideTunes)
			{
				return Method13562_B(field13259_A.Tuning.field13567_A);
			}
			if (field13259_A.Working != null)
			{
				return GuideLeg;
			}
			string item = field13259_A.Next.What;
			if (item == null)
			{
				return null;
			}
			switch (item)
			{
			case "test":
				return field13280_A.GetGlobalRect();
			case "finish":
				return field13281_a.GetGlobalRect();
			case "swap":
			{
				TearScene.Type1371_A nextPiece2 = NextPiece;
				Type1446_h type1446_h = ((nextPiece2 == null) ? null : Method13521_A(nextPiece2.field13531_A.Swap, Sim.Method11953_R(nextPiece2.field13531_A.Swap) > 0));
				if (type1446_h == null || !type1446_h.Visible)
				{
					return null;
				}
				return type1446_h.GetGlobalRect();
			}
			default:
			{
				if (Method13560_A(out var _))
				{
					return new Rect2(base.Size * new Vector2(0.5f, 0.5f) + new Vector2(150f, -30f), new Vector2(60f, 60f));
				}
				if (field13259_A.Tool != GuideTool)
				{
					return field13279_A[GuideTool].GetGlobalRect();
				}
				TearScene.Type1371_A nextPiece = NextPiece;
				if (nextPiece != null && !nextPiece.field13539_A)
				{
					return field13259_A.Method13689_A(nextPiece);
				}
				return null;
			}
			}
		}
	}

	Rect2? Type294_X.DragFrom
	{
		get
		{
			if (GuideTunes)
			{
				if (!(Mathf.Abs(field13259_A.Dial - field13259_A.Tuning.field13567_A) <= field13259_A.TuneLock))
				{
					return Method13562_B(field13259_A.Dial);
				}
				return null;
			}
			bool flag = field13259_A.Working != null;
			if (!flag)
			{
				bool flag2;
				switch (field13259_A.Next.What)
				{
				case null:
				case "test":
				case "finish":
				case "swap":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag || !Method13560_A(out var _))
			{
				return null;
			}
			return new Rect2(base.Size * new Vector2(0.5f, 0.5f) + new Vector2(-210f, -30f), new Vector2(60f, 60f));
		}
	}

	string Type294_X.Label
	{
		get
		{
			string text = (Type976_p.IsMobile ? Type870_c.Method6855_b("Ketuk") : Type870_c.Method6855_b("Klik"));
			if (GuideTunes)
			{
				if (!(Mathf.Abs(field13259_A.Dial - field13259_A.Tuning.field13567_A) <= field13259_A.TuneLock))
				{
					if (!field13259_A.Tuning.field13574_B)
					{
						return Type870_c.Method6855_b("Seret jarum ke sini");
					}
					return Type870_c.Method6855_b("Seret kenopnya ke sini");
				}
				return Type870_c.Method6855_b("Tahan di sini");
			}
			TearScene.Type1374_b working = field13259_A.Working;
			if (working != null)
			{
				if (working.field13561_B >= 0)
				{
					if (!(working.field13562_A < field13259_A.GreenAt))
					{
						return Type870_c.Method6855_b("Angkat sekarang");
					}
					return Type870_c.Method6855_b("Tahan sampai hijau");
				}
				if (Type976_p.IsMobile)
				{
					return Type870_c.Method6855_b("Bawa kedua ujung alat ke kaki ini");
				}
				if (working.field13557_A != 1)
				{
					return Type870_c.Method6855_b("W A S D: timah ke sini. Mouse: tahan solder di sini");
				}
				return Type870_c.Method6855_b("W A S D: penyedot ke sini. Mouse: tahan solder di sini");
			}
			string item = field13259_A.Next.What;
			bool flag;
			switch (item)
			{
			case "test":
			case "finish":
			case "swap":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return text;
			}
			if (Method13560_A(out var tearFace))
			{
				return tearFace switch
				{
					TearFace.Back => Type870_c.Method6855_b("Putar ke belakang"), 
					TearFace.Bottom => Type870_c.Method6855_b("Putar: lihat bawahnya"), 
					TearFace.Top => Type870_c.Method6855_b("Putar: lihat atasnya"), 
					_ => Type870_c.Method6855_b("Putar ke depan"), 
				};
			}
			if (field13259_A.Tool != GuideTool)
			{
				return text;
			}
			return item switch
			{
				"rub" => Type870_c.Method6855_b("Gosok di sini"), 
				"joint" => Type870_c.Method6855_b("Tahan di sini"), 
				"scope" => Type870_c.Method6855_b("Tahan probe di sini"), 
				"put" => Type870_c.Method6855_b("Pasang lagi"), 
				"discharge" => Type870_c.Method6855_b("Buang muatan tabung di sini"), 
				_ => text, 
			};
		}
	}

	Vector2? Type294_X.Side => null;

	float Type294_X.CardBottom => 0f;

	bool Type294_X.Framed
	{
		get
		{
			bool flag = !GuideTunes && field13259_A.Working == null;
			if (flag)
			{
				bool flag2;
				switch (field13259_A.Next.What)
				{
				case "test":
				case "finish":
				case "swap":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			return flag;
		}
	}

	public Type1450_T Method13520_A(TearTool P_0)
	{
		return field13279_A.GetValueOrDefault(P_0);
	}

	public Type1446_h Method13521_A(string P_0, bool P_1)
	{
		return field13278_a?.FindChild((P_1 ? "Old_" : "New_") + P_0, recursive: true, owned: false) as Type1446_h;
	}

	public TearHud(TearScene P_0)
	{
		field13259_A = P_0;
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Ready()
	{
		field13284_A = new Type1365_N(this)
		{
			Name = "Overlay"
		};
		AddChild(field13284_A, forceReadableName: false, InternalMode.Disabled);
		Method13529_A();
		Method13530_a();
		Method13531_B();
		Method13541_D();
		Method13532_b();
		Method13533_C();
		field13285_A = new Type295_x(this)
		{
			Name = "TearPointer"
		};
		AddChild(field13285_A, forceReadableName: false, InternalMode.Disabled);
		Method13542_d();
		if (GuideOn)
		{
			Method13545_A(Type976_p.IsMobile ? Type870_c.Method6855_b("Seret untuk memutar barangnya. Ketuk bagian yang mau dilepas.") : Type870_c.Method6855_b("Seret untuk memutar barangnya. Klik bagian yang mau dilepas."), false, 6f);
		}
	}

	private static StyleBoxFlat Method13528_A(int P_0 = 16, int P_1 = 16)
	{
		return Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.88f), P_0, 3, new Color(0.24f, 0.28f, 0.34f, 0.9f), 8, P_1);
	}

	private void Method13529_A()
	{
		Type1160_T type1160_T = Type1161_t.Method11169_A(field13259_A.Project.Item.DefId);
		field13260_A = new PanelContainer
		{
			Name = "TearInfo",
			MouseFilter = MouseFilterEnum.Stop
		};
		field13260_A.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(Type1419_p.field13935_A, 14, 3, Type1419_p.field13938_b, 8, 16f));
		AddChild(field13260_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		field13260_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("MEJA RESTORASI"), 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(type1160_T?.Name ?? "", 32, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A($"{Type870_c.Method6855_b(type1160_T?.Kind)}, {Type870_c.Method6855_b(type1160_T?.Era)} · {Type870_c.Method6855_b(Type1161_t.field11853_a[Math.Clamp(field13259_A.Project.Item.Cond, 0, 2)])}", 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		field13268_A = Type1419_p.Method14074_A("", 22, Type1419_p.field13939_C);
		field13268_A.Name = "Now";
		field13268_A.CustomMinimumSize = new Vector2(360f, 0f);
		vBoxContainer.AddChild(field13268_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		field13269_A = Type1419_p.Method14071_A("", 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		field13269_A.Name = "Fungsi";
		field13270_a = Type1419_p.Method14071_A("", 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		field13270_a.Name = "Asli";
		hBoxContainer.AddChild(field13269_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(field13270_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field13271_B = Type1419_p.Method14071_A("", 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		field13271_B.Name = "TrayCount";
		vBoxContainer.AddChild(field13271_B, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method13530_a()
	{
		field13277_A = Type1419_p.Method14078_a(10);
		field13277_A.Name = "TearRight";
		field13277_A.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(field13277_A, forceReadableName: false, InternalMode.Disabled);
		field13282_B = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tunda"), BtnStyle.Dark, 26, delegate
		{
			field13259_A.Method13823_A();
		});
		field13282_B.Name = "Suspend";
		field13282_B.TooltipText = Type870_c.Method6855_b("Tinggalkan meja. Semua bagian tetap di tempatnya sampai kamu kembali.");
		field13282_B.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field13277_A.AddChild(field13282_B, forceReadableName: false, InternalMode.Disabled);
		field13283_b = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lewati Panduan"), BtnStyle.Dark, 19, Method13556_e);
		field13283_b.Name = "SkipGuide";
		field13283_b.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field13277_A.AddChild(field13283_b, forceReadableName: false, InternalMode.Disabled);
		field13264_C = new PanelContainer
		{
			Name = "CounterAlert",
			Visible = false,
			MouseFilter = MouseFilterEnum.Stop,
			SizeFlagsHorizontal = SizeFlags.ShrinkEnd
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13953_J, 14, 0, null, 8, 14f);
		styleBoxFlat.BorderWidthLeft = 8;
		styleBoxFlat.BorderColor = Type1419_p.field13943_E;
		field13264_C.AddThemeStyleboxOverride("panel", styleBoxFlat);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		field13274_c = Type1419_p.Method14071_A("", 22, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		vBoxContainer.AddChild(field13274_c, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tunda & Layani"), BtnStyle.Yellow, 22, delegate
		{
			field13259_A.Method13823_A(true);
		});
		type1446_h.Name = "Serve";
		vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		field13264_C.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field13277_A.AddChild(field13264_C, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method13531_B()
	{
		field13262_B = new PanelContainer
		{
			Name = "Say",
			MouseFilter = MouseFilterEnum.Ignore,
			Visible = false
		};
		field13262_B.AddThemeStyleboxOverride("panel", Method13528_A(18, 14));
		field13272_b = Type1419_p.Method14071_A("", 24, Type1419_p.field13956_k, true, HorizontalAlignment.Center);
		field13272_b.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		field13272_b.CustomMinimumSize = new Vector2(640f, 0f);
		field13262_B.AddChild(field13272_b, forceReadableName: false, InternalMode.Disabled);
		AddChild(field13262_B, forceReadableName: false, InternalMode.Disabled);
		int num;
		int num2;
		if (field13259_A.Def.Scoped)
		{
			num = (Sim.Method12177_ad("osiloskop") ? 1 : 0);
			if (num != 0)
			{
				num2 = 5;
				goto IL_00dd;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 4;
		goto IL_00dd;
		IL_00dd:
		int num3 = num2;
		field13275_A = new GridContainer
		{
			Name = "TearTools",
			Columns = ((!Type976_p.IsMobile) ? num3 : ((num3 > 4) ? 3 : 2)),
			MouseFilter = MouseFilterEnum.Ignore
		};
		field13275_A.AddThemeConstantOverride("h_separation", 14);
		field13275_A.AddThemeConstantOverride("v_separation", 6);
		AddChild(field13275_A, forceReadableName: false, InternalMode.Disabled);
		Method13581_A(TearTool.Hand, Type870_c.Method6855_b("Lepas / Pasang"), "tool_screwdriver", Type870_c.Method6855_b("Lepas dan pasang bagian. Sekrup ikut diputar."));
		Method13581_A(TearTool.Meter, Type870_c.Method6855_b("Multimeter"), "bench_multimeter", Type870_c.Method6855_b("Ukur sebuah komponen: masih bagus atau mati."));
		Method13581_A(TearTool.Brush, Type870_c.Method6855_b("Kuas"), "tool_brush", Type870_c.Method6855_b("Gosok karat dan kotoran sampai bersih."));
		Method13581_A(TearTool.Iron, Type870_c.Method6855_b("Solder"), "tool_solder_iron", field13259_A.Def.Parts.Any((Type1185_x P_0) => P_0.Legs > 0) ? Type870_c.Method6855_b("Sambung kabel yang lepas: tahan, lepas di hijau. Kaki IC: klik IC-nya, lalu pertemukan solder dan timah di tiap kaki.") : Type870_c.Method6855_b("Sambung kabel yang lepas: tahan, lepas di hijau."));
		if (num != 0)
		{
			Method13581_A(TearTool.Scope, Type870_c.Method6855_b("Osiloskop"), "oscilloscope", Type870_c.Method6855_b("Lihat riak di sebuah elko: tahan probenya sampai gelombangnya diam."));
		}
		BoxContainer boxContainer = (Type976_p.IsMobile ? ((BoxContainer)Type1419_p.Method14077_A(12)) : ((BoxContainer)Type1419_p.Method14078_a(8)));
		boxContainer.Name = "TearActions";
		field13276_A = boxContainer;
		AddChild(boxContainer, forceReadableName: false, InternalMode.Disabled);
		field13280_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tes Nyala"), BtnStyle.Yellow, 26, delegate
		{
			field13259_A.Method13795_I();
		});
		field13280_A.Name = "Test";
		field13280_A.CustomMinimumSize = new Vector2(210f, 0f);
		boxContainer.AddChild(field13280_A, forceReadableName: false, InternalMode.Disabled);
		field13281_a = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Green, 26, delegate
		{
			field13259_A.Method13824_M();
		});
		field13281_a.Name = "Finish";
		field13281_a.CustomMinimumSize = new Vector2(210f, 0f);
		boxContainer.AddChild(field13281_a, forceReadableName: false, InternalMode.Disabled);
		field13273_C = Type1419_p.Method14072_A("", 20, new Color(Type1419_p.field13956_k, 0.9f), false, 6);
		field13273_C.Name = "Tip";
		field13273_C.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(field13273_C, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method13532_b()
	{
		field13265_c = new PanelContainer
		{
			Name = "TearTune",
			MouseFilter = MouseFilterEnum.Ignore,
			Visible = false
		};
		field13265_c.AddThemeStyleboxOverride("panel", Method13528_A(18));
		AddChild(field13265_c, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field13265_c.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		bool num = field13259_A.Def.Picture != null;
		Label label = Type1419_p.Method14071_A(num ? Type870_c.Method6855_b("SETEL GAMBAR") : Type870_c.Method6855_b("CARI SIARAN"), 22, Type1419_p.field13943_E, true, HorizontalAlignment.Center);
		label.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A((!num) ? (Type976_p.IsMobile ? Type870_c.Method6855_b("Geser jarum skalanya dengan jari sampai siarannya terdengar jernih, lalu tahan di situ.") : Type870_c.Method6855_b("Seret jarum skalanya sampai siarannya terdengar jernih, lalu tahan di situ.")) : (Type976_p.IsMobile ? Type870_c.Method6855_b("Gambarnya menggulung. Geser ke kiri atau kanan untuk memutar kenop V-Hold sampai gambarnya diam, lalu tahan di situ.") : Type870_c.Method6855_b("Gambarnya menggulung. Seret ke kiri atau kanan untuk memutar kenop V-Hold sampai gambarnya diam, lalu tahan di situ.")), 22, Type1419_p.field13956_k);
		label2.HorizontalAlignment = HorizontalAlignment.Center;
		label2.CustomMinimumSize = new Vector2(520f, 0f);
		label2.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		Label label3 = Type1419_p.Method14071_A(num ? Type870_c.Method6855_b("Diam") : Type870_c.Method6855_b("Sinyal"), 20, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		label3.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		field13266_A = new Type1459_U
		{
			Name = "Signal",
			field14137_a = true,
			field14140_B = false,
			field14138_A = Type1419_p.field13945_F,
			field14139_a = new Color(0f, 0f, 0f, 0.45f),
			CustomMinimumSize = new Vector2(320f, 18f),
			MouseFilter = MouseFilterEnum.Ignore
		};
		field13266_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(field13266_A, forceReadableName: false, InternalMode.Disabled);
		field13267_A = hBoxContainer;
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method13533_C()
	{
		field13294_D = new PanelContainer
		{
			Name = "TearLegs",
			MouseFilter = MouseFilterEnum.Stop,
			Visible = false
		};
		field13294_D.AddThemeStyleboxOverride("panel", Method13528_A(18));
		AddChild(field13294_D, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		field13294_D.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field13295_D = Type1419_p.Method14071_A("", 22, Type1419_p.field13943_E, true, HorizontalAlignment.Center);
		vBoxContainer.AddChild(field13295_D, forceReadableName: false, InternalMode.Disabled);
		field13296_d = Type1419_p.Method14073_A("", 21, Type1419_p.field13956_k);
		field13296_d.HorizontalAlignment = HorizontalAlignment.Center;
		field13296_d.CustomMinimumSize = new Vector2(640f, 0f);
		vBoxContainer.AddChild(field13296_d, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		field13297_E = Type1419_p.Method14071_A("", 22, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		field13297_E.Name = "LegCount";
		field13297_E.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(field13297_E, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Kembali"), BtnStyle.Dark, 20, delegate
		{
			field13259_A.Method13772_g();
		});
		type1446_h.Name = "LegsBack";
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method13536_c()
	{
		TearScene.Type1374_b working = field13259_A.Working;
		if (working != null && (working.field13557_A != field13298_A || !(field13295_D.Text != "")))
		{
			field13298_A = working.field13557_A;
			field13295_D.Text = ((working.field13557_A == 1) ? Type870_c.Method6855_b("BUKA SOLDERAN KAKI") : Type870_c.Method6855_b("SOLDER KAKI"));
			field13296_d.Text = ((!Type976_p.IsMobile) ? ((working.field13557_A == 1) ? Type870_c.Method6855_b("Mouse = solder: tahan ujungnya di sepasang kaki. W A S D = penyedot timah: bawa ujungnya ke kaki yang sama. Lepas tombol mouse saat cincinnya hijau.") : Type870_c.Method6855_b("Mouse = solder: tahan ujungnya di sepasang kaki. W A S D = timah: bawa ujungnya ke kaki yang sama. Lepas tombol mouse saat cincinnya hijau.")) : ((working.field13557_A == 1) ? Type870_c.Method6855_b("Dua jari: satu di pegangan SOLDER, satu di pegangan PENYEDOT. Pertemukan kedua ujungnya di sepasang kaki, angkat saat cincinnya hijau.") : Type870_c.Method6855_b("Dua jari: satu di pegangan SOLDER, satu di pegangan TIMAH. Pertemukan kedua ujungnya di sepasang kaki, angkat saat cincinnya hijau.")));
			field13294_D.ResetSize();
		}
	}

	public Vector2 Method13540_A(float P_0)
	{
		return HoldTrack.Position + new Vector2(HoldTrack.Size.X * Mathf.Clamp(P_0, 0f, 1f), HoldTrack.Size.Y * 0.5f);
	}

	private void Method13541_D()
	{
		field13261_a = new PanelContainer
		{
			Name = "TearDrawer",
			MouseFilter = MouseFilterEnum.Stop,
			Visible = false
		};
		field13261_a.AddThemeStyleboxOverride("panel", Method13528_A(16, 14));
		AddChild(field13261_a, forceReadableName: false, InternalMode.Disabled);
		field13278_a = Type1419_p.Method14078_a(8);
		field13261_a.AddChild(field13278_a, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method13542_d()
	{
		if (!IsInsideTree() || field13259_A.State == null || Sim == null)
		{
			return;
		}
		Type1308_t project = field13259_A.Project;
		int num = Type1191_Z.Method11431_C(project);
		string text = ((field13259_A.State.Works && num < 0) ? Type870_c.Method6859_A("[b]Tes terakhir:[/b] {0}", Type870_c.Method6855_b("Menyala dan bekerja normal.")) : ((num >= 0 && Sim.RestoNamesFaults) ? Type870_c.Method6859_A("[b]Kerusakan:[/b] {0}", Type870_c.Method6855_b(Type1191_Z.Method11432_B(project, project.Item.Layers[num]))) : ((project.Tests == 0) ? Type870_c.Method6855_b("[b]Belum dicoba.[/b] Tekan Tes Nyala untuk melihat apa yang salah.") : ((num >= 0) ? Type870_c.Method6859_A("[b]Tes terakhir:[/b] {0}", Sim.ProjectSymptom) : Type870_c.Method6855_b("[b]Semua sudah diperbaiki.[/b] Tes Nyala sekali lagi untuk memastikan.")))));
		if (field13268_A.Text != text)
		{
			field13268_A.Text = text;
		}
		int num2 = Type1191_Z.Method11436_A(project, Sim.TearForgives);
		field13269_A.Text = Type870_c.Method6859_A("Fungsi {0}", (num2 < 0) ? "—" : (num2 + "%"));
		field13270_a.Text = Type870_c.Method6859_A("Keaslian {0}%", project.Asli);
		field13271_B.Text = ((field13259_A.State.Off.Count == 0) ? Type870_c.Method6855_b("Baki kosong: semua bagian terpasang.") : Type870_c.Method6859_A("Di baki: {0} bagian", field13259_A.State.Off.Count));
		foreach (KeyValuePair<TearTool, Type1450_T> item in field13279_A)
		{
			item.Deconstruct(out var key, out var value);
			TearTool tearTool = key;
			Type1450_T type1450_T = value;
			type1450_T.field14087_A = field13259_A.Tool == tearTool;
			type1450_T.QueueRedraw();
		}
		string text2;
		bool flag = Sim.Method12039_b(out text2);
		field13281_a.Style = (flag ? BtnStyle.Green : BtnStyle.Dark);
		field13281_a.Modulate = (flag ? Colors.White : new Color(1f, 1f, 1f, 0.6f));
		field13283_b.Visible = GuideOn;
		Method13543_E();
		Method13536_c();
		Label label = field13273_C;
		object text3;
		if (field13259_A.Working != null)
		{
			text3 = (Type976_p.IsMobile ? Type870_c.Method6855_b("Dua jari: SOLDER dan alat kedua bertemu di sepasang kaki") : Type870_c.Method6855_b("Mouse: solder · W A S D: alat kedua · keduanya di sepasang kaki yang sama"));
		}
		else
		{
			TearScene.Type1376_C tuning = field13259_A.Tuning;
			if (tuning == null || tuning.field13573_a || !tuning.field13574_B)
			{
				tuning = field13259_A.Tuning;
				if (tuning == null || tuning.field13573_a)
				{
					TearScene.Type1373_B dropping = field13259_A.Dropping;
					text3 = ((dropping != null && dropping.field13555_B) ? (Type976_p.IsMobile ? Type870_c.Method6855_b("Ketuk saat garis putih elko menghadap tanda minus") : Type870_c.Method6855_b("Klik saat garis putih elko menghadap tanda minus")) : ((field13259_A.Dropping == null) ? (Type976_p.IsMobile ? Type870_c.Method6855_b("Seret: putar · Cubit: dekatkan · Ketuk bagian: lepas / pasang") : Type870_c.Method6855_b("Seret: putar · Roda mouse: dekatkan · Klik bagian: lepas / pasang")) : (Type976_p.IsMobile ? Type870_c.Method6855_b("Ketuk saat part tepat di atas dudukannya") : Type870_c.Method6855_b("Klik saat part tepat di atas dudukannya"))));
				}
				else
				{
					text3 = (Type976_p.IsMobile ? Type870_c.Method6855_b("Geser sepanjang skala: putar kenop gelombang") : Type870_c.Method6855_b("Seret sepanjang skala: putar kenop gelombang"));
				}
			}
			else
			{
				text3 = (Type976_p.IsMobile ? Type870_c.Method6855_b("Geser ke kiri / kanan: putar kenop V-Hold") : Type870_c.Method6855_b("Seret ke kiri / kanan: putar kenop V-Hold"));
			}
		}
		label.Text = (string)text3;
	}

	private void Method13543_E()
	{
		List<string> list = field13259_A.Method13726_E().ToList();
		bool flag = field13259_A.Dropping != null;
		string text = flag + "|" + (field13259_A.Dropping?.field13555_B ?? false) + "|" + string.Join(",", list.Select((string P_0) => P_0 + Sim.Method11953_R(P_0) + "/" + Sim.State.Method6802_A(Method13544_A(P_0)))) + "|" + Sim.State.Money;
		field13261_a.Visible = list.Count > 0 || flag;
		if (text == field13289_A)
		{
			return;
		}
		field13289_A = text;
		field13278_a.Method10165_a();
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(field13261_a))
			{
				field13261_a.ResetSize();
			}
		}).CallDeferred();
		if (flag)
		{
			field13278_a.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Pasang part"), 22, Type1419_p.field13943_E, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14073_A((!field13259_A.Dropping.field13555_B) ? (Type976_p.IsMobile ? Type870_c.Method6855_b("Ketuk saat part tepat di atas dudukannya.") : Type870_c.Method6855_b("Klik saat part tepat di atas dudukannya.")) : (Type976_p.IsMobile ? Type870_c.Method6855_b("Elko punya kutub. Ketuk saat garis putihnya menghadap tanda minus di papan.") : Type870_c.Method6855_b("Elko punya kutub. Klik saat garis putihnya menghadap tanda minus di papan.")), 20, Type1419_p.field13956_k);
			label.CustomMinimumSize = new Vector2(300f, 0f);
			field13278_a.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Batal"), BtnStyle.Dark, 22, delegate
			{
				field13259_A.Method13736_F();
			});
			type1446_h.Name = "DropCancel";
			field13278_a.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			if (list.Count == 0)
			{
				return;
			}
			field13278_a.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Dudukan kosong: pasang apa?"), 22, Type1419_p.field13943_E, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			int num = Type1218_G.Method12003_a(field13259_A.Project);
			foreach (string field13383_A in list)
			{
				string field13385_A = Method13544_A(field13383_A);
				string field13386_a = Type870_c.Method6855_b(Type1082_a.Method10206_b(field13385_A)?.Name ?? field13385_A);
				int num2 = Sim.State.Method6802_A(field13385_A);
				int num3 = Sim.Method11953_R(field13383_A);
				Type1446_h type1446_h2;
				if (num2 > 0)
				{
					type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6859_A("{0} baru ({1}) · Keaslian -{2}", field13386_a, num2, num), BtnStyle.Cream, 21, delegate
					{
						field13259_A.Method13727_A(field13383_A, false);
					});
				}
				else
				{
					long num4 = Sim.Method12245_A(field13385_A, true);
					type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6859_A("{0} baru habis · Kurir {1}", field13386_a, Type1077_y.Method10139_A(num4)), BtnStyle.Cream, 21, delegate
					{
						if (Sim.Method12246_A(field13385_A, 1, true))
						{
							Method13545_A(Type870_c.Method6859_A("{0} datang lewat kurir.", field13386_a), false);
						}
						else
						{
							Method13545_A(Type870_c.Method6855_b("Uang tidak cukup!"), true);
						}
						Method13542_d();
					});
				}
				type1446_h2.Name = "New_" + field13383_A;
				field13278_a.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
				Type1446_h type1446_h3 = Type1419_p.Method14075_A((num3 > 0) ? Type870_c.Method6859_A("{0} ({1}) · Keaslian tetap", Type870_c.Method6855_b(Type1161_t.Method11171_B(field13383_A)), num3) : Type870_c.Method6859_A("{0}: tidak ada", Type870_c.Method6855_b(Type1161_t.Method11171_B(field13383_A))), BtnStyle.Yellow, 21, delegate
				{
					field13259_A.Method13727_A(field13383_A, true);
				});
				type1446_h3.Name = "Old_" + field13383_A;
				type1446_h3.Disabled = num3 <= 0;
				field13278_a.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
			}
			Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b("Atau ketuk part lamanya di baki untuk memasangnya lagi."), 18, new Color(Type1419_p.field13956_k, 0.8f));
			label2.CustomMinimumSize = new Vector2(300f, 0f);
			field13278_a.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private string Method13544_A(string P_0)
	{
		return field13259_A.Def.Parts.FirstOrDefault((Type1185_x type1185_x) => type1185_x.Swap == P_0)?.Part;
	}

	public void Method13545_A(string P_0, bool P_1, float P_2 = 3.2f)
	{
		if (!string.IsNullOrEmpty(P_0) && field13272_b != null)
		{
			Said = P_0;
			field13272_b.Text = P_0;
			field13272_b.AddThemeColorOverride("font_color", P_1 ? Type1419_p.field13950_h.Lightened(0.25f) : Type1419_p.field13956_k);
			field13262_B.Visible = true;
			field13262_B.ResetSize();
			field13286_A = P_2;
		}
	}

	public static string Method13546_a(float P_0)
	{
		return (P_0 * 4f).ToString("0.0", CultureInfo.InvariantCulture).Replace('.', Type870_c.English ? '.' : ',');
	}

	public void Method13547_a(TearTool P_0)
	{
		field13288_A = P_0;
		field13287_a = 2.2f;
	}

	public void Method13548_A(string P_0, Vector2 P_1)
	{
		field13290_A.Add((P_0, Type1419_p.field13956_k, P_1, 0f));
	}

	public void Method13549_A(string P_0, Color P_1, Vector2 P_2)
	{
		field13290_A.Add((P_0, P_1, P_2, 0f));
	}

	public void Method13550_A(float P_0, Vector2 P_1)
	{
		field13290_A.Add((Type870_c.Method6855_b(Type1207_C.Method11547_a(P_0)), MiniGame.Method5673_c(P_0), P_1, 0f));
	}

	private PanelContainer Method13551_a(string P_0)
	{
		if (CardUp)
		{
			field13263_b.QueueFree();
		}
		field13263_b = new PanelContainer
		{
			Name = P_0,
			MouseFilter = MouseFilterEnum.Stop
		};
		field13263_b.AddThemeStyleboxOverride("panel", Method13528_A(20, 24));
		AddChild(field13263_b, forceReadableName: false, InternalMode.Disabled);
		return field13263_b;
	}

	public void Method13552_A(Type1312_v P_0)
	{
		PanelContainer panelContainer = Method13551_a("TestCard");
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_0.Works ? Type870_c.Method6855_b("NYALA!") : Type870_c.Method6855_b("MASIH RUSAK"), 28, (P_0.Works ? Type1419_p.field13945_F : Type1419_p.field13950_h).Lightened(0.2f), true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_0.Text, 38, P_0.Works ? Type1419_p.field13945_F.Lightened(0.25f) : Type1419_p.field13956_k, true);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.CustomMinimumSize = new Vector2(700f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		CardText = P_0.Text;
		if (!P_0.Works && Sim.RestoNamesFaults && P_0.Layer != null)
		{
			string text = Type870_c.Method6855_b(Type1191_Z.Method11432_B(field13259_A.Project, P_0.Layer));
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Kerusakan: {0}", text), 26, Type1419_p.field13950_h.Lightened(0.2f), true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
			CardText = CardText + "\n" + text;
		}
		else if (P_0.Works && field13259_A.State.Off.Count > 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Sekarang pasang lagi semua bagian yang ada di baki."), 24, Type1419_p.field13956_k, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjut"), BtnStyle.Yellow, 26, delegate
		{
			if (CardUp)
			{
				field13263_b.QueueFree();
			}
			field13263_b = null;
			CardButton = null;
			field13259_A.Method13821_l();
		});
		type1446_h.Name = "CardNext";
		type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		type1446_h.CustomMinimumSize = new Vector2(220f, 0f);
		vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		CardButton = type1446_h;
		Type841_x.Audio?.Method561_A(P_0.Works ? "quiz_correct" : "quiz_wrong", P_0.Works ? (-8) : (-12));
		Type1419_p.Method14085_A(panelContainer, 0.35f, 0.9f, 0.22f);
	}

	public void Method13553_A(Type1308_t P_0)
	{
		Type1364_E CS_0024_003C_003E8__locals23 = new Type1364_E();
		CS_0024_003C_003E8__locals23.field13390_A = this;
		Type1160_T type1160_T = Type1161_t.Method11169_A(P_0.Item.DefId);
		Type1190_y tear = P_0.Tear;
		PanelContainer panelContainer = Method13551_a("TearReport");
		panelContainer.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(Type1419_p.field13935_A, 16, 3, Type1419_p.field13938_b, 12, 28f));
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("LAPORAN RESTORASI"), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14074_A($"[b]{type1160_T?.Name}[/b]  ·  {Type870_c.Method6855_b(type1160_T?.Kind)}, {Type870_c.Method6855_b(type1160_T?.Era)}\n{Type1419_p.Method14091_A(Type870_c.Method6859_A("Tes akhir: {0}", Type870_c.Method6855_b("Menyala dan bekerja normal.")), Type1419_p.field13940_c)}"), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals23.field13392_A = (float)P_0.Fungsi / 100f;
		CS_0024_003C_003E8__locals23.field13395_a = (float)P_0.Asli / 100f;
		CS_0024_003C_003E8__locals23.field13389_A = Type1419_p.Method14077_A(26);
		(CS_0024_003C_003E8__locals23.field13391_A, CS_0024_003C_003E8__locals23.field13393_A) = CS_0024_003C_003E8__locals23.Method13608_A(Type870_c.Method6855_b("Fungsi"), MiniGame.Method5673_c(CS_0024_003C_003E8__locals23.field13392_A), "RestoFungsi");
		(CS_0024_003C_003E8__locals23.field13394_a, CS_0024_003C_003E8__locals23.field13396_a) = CS_0024_003C_003E8__locals23.Method13608_A(Type870_c.Method6855_b("Keaslian"), (CS_0024_003C_003E8__locals23.field13395_a >= 0.85f) ? Type1419_p.field13945_F : ((CS_0024_003C_003E8__locals23.field13395_a >= 0.6f) ? Type1419_p.field13943_E : Type1419_p.field13950_h), "RestoAsli");
		vBoxContainer.AddChild(CS_0024_003C_003E8__locals23.field13389_A, forceReadableName: false, InternalMode.Disabled);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<string, int> seat in tear.Seats)
		{
			seat.Deconstruct(out var key, out var value);
			string text = key;
			int num = value;
			Type1185_x type1185_x = field13259_A.Def.Method11380_A(text);
			if (type1185_x != null)
			{
				switch (num)
				{
				case 1:
					list.Add(Type870_c.Method6855_b(Type1082_a.Method10206_b(type1185_x.Part)?.Name ?? type1185_x.Part));
					break;
				case 2:
					list2.Add(Type870_c.Method6855_b(Type1161_t.Method11171_B(type1185_x.Swap)));
					break;
				}
			}
		}
		string text2 = Type870_c.Method6855_b("tidak ada");
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(Type870_c.Method6859_A("[b]Part baru:[/b] {0}   ·   [b]Part lawas:[/b] {1}", (list.Count > 0) ? string.Join(", ", list) : text2, (list2.Count > 0) ? string.Join(", ", list2) : text2), 24);
		richTextLabel.Name = "RestoParts";
		vBoxContainer.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		int num2 = Type1191_Z.Method11430_b(P_0);
		string text3 = ((num2 == 0) ? Type870_c.Method6855_b("Tidak ada bagian yang dibongkar sia-sia.") : (Sim.TearForgives ? Type870_c.Method6859_A("{0} bagian dibongkar tanpa perlu (di tingkat ini tidak dihitung).", num2) : Type870_c.Method6859_A("{0} bagian dibongkar tanpa perlu: Fungsi -{1}.", num2, 4 * Math.Min(5, num2))));
		if (tear.Wrong > 0)
		{
			text3 = text3 + " " + Type870_c.Method6859_A("{0} komponen sehat diganti part baru.", tear.Wrong);
		}
		if (tear.Zaps > 0)
		{
			text3 = text3 + " " + Type870_c.Method6859_A("Kesetrum muatan tabung {0} kali: Fungsi -{1}.", tear.Zaps, 5 * Math.Min(3, tear.Zaps));
		}
		Label label = Type1419_p.Method14073_A(text3, 22, (num2 == 0 && tear.Wrong == 0 && tear.Zaps == 0) ? Type1419_p.field13946_f : Type1419_p.field13948_g);
		label.Name = "RestoCare";
		label.CustomMinimumSize = new Vector2(720f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		int num3 = Sim.Method12006_B(P_0);
		object obj = num3 switch
		{
			1 => Type870_c.Method6855_b("Belum ada rak pajang: barangnya menunggu di Meja Proyek. Beli rak pajang di menu Upgrade, atau jual barangnya."), 
			2 => Type870_c.Method6855_b("Rak pajang penuh: barangnya menunggu di Meja Proyek sampai ada tempat, atau jual barangnya."), 
			_ => Type870_c.Method6855_b("Barangnya sekarang berdiri di rak pajang lantai atas."), 
		};
		long num4 = Sim.Method11960_A(P_0.Item.DefId, P_0.Item.Cond, P_0.Fungsi, P_0.Asli);
		Label label2 = Type1419_p.Method14073_A((string?)obj + " " + Type870_c.Method6859_A("Nilai kolektor: {0}. Pak loak membayar separuhnya: {1}.", Type1077_y.Method10139_A(num4), Type1077_y.Method10139_A(Type1218_G.Method11855_A(num4))), 22, (num3 == 0) ? Type1419_p.field13940_c : Type1419_p.field13948_g);
		label2.Name = "RestoWhere";
		label2.CustomMinimumSize = new Vector2(720f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 32, delegate
		{
			CS_0024_003C_003E8__locals23.field13390_A.field13259_A.Method13825_m();
		});
		type1446_h.Name = "CardNext";
		type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		type1446_h.CustomMinimumSize = new Vector2(280f, 0f);
		vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		CardButton = type1446_h;
		CardText = $"{P_0.Fungsi}|{P_0.Asli}";
		Tween tween = CreateTween();
		tween.TweenInterval(0.25);
		tween.TweenMethod(Callable.From(delegate(float num5)
		{
			CS_0024_003C_003E8__locals23.field13391_A.Value = CS_0024_003C_003E8__locals23.field13392_A * num5;
			CS_0024_003C_003E8__locals23.field13393_A.Text = Type1077_y.Method10146_B(CS_0024_003C_003E8__locals23.field13392_A * num5);
			CS_0024_003C_003E8__locals23.field13394_a.Value = CS_0024_003C_003E8__locals23.field13395_a * num5;
			CS_0024_003C_003E8__locals23.field13396_a.Text = Type1077_y.Method10146_B(CS_0024_003C_003E8__locals23.field13395_a * num5);
		}), 0f, 1f, 0.699999988079071).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenCallback(Callable.From(delegate
		{
			Type841_x.Audio?.Method561_A("stamp", -2f);
			Type841_x.Audio?.Method561_A("repair_success", -4f);
		}));
		Type1419_p.Method14085_A(panelContainer, 0.2f, 0.9f, 0.25f);
	}

	public override void _Process(double P_0)
	{
		if (field13259_A == null || !GodotObject.IsInstanceValid(field13259_A) || field13259_A.State == null)
		{
			return;
		}
		float num = (float)P_0;
		Vector2 size = base.Size;
		float x = 24f + Type976_p.Method7682_A(24f);
		float num2 = 24f + Type976_p.Method7683_a(24f);
		float num3 = 20f + Type976_p.SafeTop;
		float num4 = 16f + Type976_p.SafeBottom;
		field13260_A.Position = new Vector2(x, num3);
		field13277_A.Position = new Vector2(size.X - num2 - field13277_A.Size.X, num3);
		field13273_C.Position = new Vector2((size.X - field13273_C.Size.X) * 0.5f, size.Y - num4 - field13273_C.Size.Y);
		float num5;
		if (Type976_p.IsMobile)
		{
			field13275_A.Position = new Vector2(x, field13260_A.Position.Y + field13260_A.Size.Y + 10f);
			field13276_A.Position = new Vector2((size.X - field13276_A.Size.X) * 0.5f, field13273_C.Position.Y - 6f - field13276_A.Size.Y);
			num5 = field13276_A.Position.Y;
		}
		else
		{
			float num6 = field13275_A.Size.X + 26f + field13276_A.Size.X;
			float num7 = Mathf.Max(field13275_A.Size.Y, field13276_A.Size.Y);
			num5 = field13273_C.Position.Y - 6f - num7;
			field13275_A.Position = new Vector2((size.X - num6) * 0.5f, num5 + (num7 - field13275_A.Size.Y) * 0.5f);
			field13276_A.Position = new Vector2(field13275_A.Position.X + field13275_A.Size.X + 26f, num5 + (num7 - field13276_A.Size.Y) * 0.5f);
		}
		field13259_A.BottomUsed = Mathf.Clamp((size.Y - num5) / Mathf.Max(1f, size.Y), 0f, 0.4f);
		field13259_A.LeftUsed = (Type976_p.IsMobile ? Mathf.Clamp(Mathf.Max(field13260_A.Position.X + field13260_A.Size.X, field13275_A.Position.X + field13275_A.Size.X) / Mathf.Max(1f, size.X), 0f, 0.45f) : 0f);
		field13262_B.Position = new Vector2((size.X - field13262_B.Size.X) * 0.5f, num5 - 14f - field13262_B.Size.Y);
		field13261_a.Position = new Vector2(size.X - num2 - field13261_a.Size.X, size.Y - num4 - field13261_a.Size.Y);
		if (CardUp)
		{
			bool flag = field13263_b.Name == (StringName)"TearReport";
			float num8 = (size.X - field13263_b.Size.X) * 0.5f;
			if (Type976_p.IsMobile && !flag)
			{
				num8 = Mathf.Max(num8, Mathf.Min(field13260_A.Position.X + field13260_A.Size.X + 12f, field13277_A.Position.X - 12f - field13263_b.Size.X));
			}
			field13263_b.Position = new Vector2(num8, flag ? ((size.Y - field13263_b.Size.Y) * 0.5f) : Mathf.Max(num3, size.Y * 0.07f));
		}
		TearScene.Type1376_C tuning = field13259_A.Tuning;
		bool flag2 = tuning != null && !tuning.field13573_a && !CardUp;
		if (field13265_c.Visible != flag2)
		{
			field13265_c.Visible = flag2;
			if (flag2)
			{
				field13265_c.ResetSize();
			}
		}
		if (flag2)
		{
			field13265_c.Position = new Vector2((size.X - field13265_c.Size.X) * 0.5f, Mathf.Max(num3, size.Y * 0.035f));
			HoldTrack = new Rect2((size.X - 440f) * 0.5f, num5 - 124f, 440f, 16f);
			field13267_A.Visible = Sim.TearHints >= 1;
			field13266_A.Value = field13259_A.Tuning.field13568_a;
			field13266_A.field14138_A = ((field13259_A.Tuning.field13568_a >= 0.98f) ? Type1419_p.field13945_F : Type1419_p.field13943_E);
		}
		bool flag3 = !CardUp && field13259_A.Dropping == null && !field13259_A.Testing && field13259_A.Working == null;
		bool flag4 = field13259_A.Working != null && !CardUp;
		if (field13294_D.Visible != flag4)
		{
			field13294_D.Visible = flag4;
			if (flag4)
			{
				field13294_D.ResetSize();
			}
		}
		field13259_A.TopUsed = (flag4 ? Mathf.Clamp((Mathf.Max(num3, size.Y * 0.03f) + field13294_D.Size.Y) / Mathf.Max(1f, size.Y), 0f, 0.4f) : 0f);
		if (flag4)
		{
			field13294_D.Position = new Vector2((size.X - field13294_D.Size.X) * 0.5f, Mathf.Max(num3, size.Y * 0.03f));
			string text = Type870_c.Method6859_A("Kaki {0} / {1}", field13259_A.Working.Done, field13259_A.Working.field13558_A.Length);
			if (field13297_E.Text != text)
			{
				field13297_E.Text = text;
			}
		}
		field13277_A.Visible = !CardUp || !(field13263_b.Name == (StringName)"TearReport");
		GridContainer gridContainer = field13275_A;
		Color modulate = (field13276_A.Modulate = new Color(1f, 1f, 1f, flag3 ? 1f : 0.35f));
		gridContainer.Modulate = modulate;
		GridContainer gridContainer2 = field13275_A;
		bool visible = (field13276_A.Visible = field13259_A.Working == null);
		gridContainer2.Visible = visible;
		if (field13286_A > 0f && (field13286_A -= num) <= 0f)
		{
			field13262_B.Visible = false;
		}
		if (field13287_a > 0f)
		{
			field13287_a -= num;
		}
		foreach (KeyValuePair<TearTool, Type1450_T> item in field13279_A)
		{
			item.Deconstruct(out var key, out var value);
			TearTool tearTool = key;
			Type1450_T type1450_T = value;
			bool flag6 = (field13287_a > 0f && field13288_A == tearTool) || (GuideOn && GuideTool == tearTool && field13259_A.Tool != tearTool) || (field13259_A.Tool != tearTool && Sim.TearHints >= 2 && !CardUp && field13259_A.Dropping == null && ((tearTool == TearTool.Scope && field13259_A.Next.What == "scope") || (tearTool == TearTool.Iron && field13259_A.Next.What == "sweep")));
			if (type1450_T.field14089_B != flag6)
			{
				type1450_T.field14089_B = flag6;
				type1450_T.QueueRedraw();
			}
		}
		for (int num9 = field13290_A.Count - 1; num9 >= 0; num9--)
		{
			(string, Color, Vector2, float) value2 = field13290_A[num9];
			value2.Item4 += num;
			if (value2.Item4 > 1.3f)
			{
				field13290_A.RemoveAt(num9);
			}
			else
			{
				field13290_A[num9] = value2;
			}
		}
		if ((field13300_A -= P_0) <= 0.0)
		{
			field13300_A = 0.3;
			Type1279_k type1279_k = Sim?.CounterVisit;
			int num10;
			if (type1279_k != null && type1279_k.Phase == VisitPhase.AtCounter)
			{
				Type1218_G sim = Sim;
				num10 = ((sim == null || !sim.HasKasir || sim.Method11636_d("kasir") || sim.KasirOnCourse || type1279_k.KasirCall != KasirCall.None) ? 1 : 0);
			}
			else
			{
				num10 = 0;
			}
			bool flag7 = (byte)num10 != 0;
			if (flag7)
			{
				field13274_c.Text = ((type1279_k.Purpose == VisitPurpose.Courier) ? Type870_c.Method6855_b("Kurir membawa paket") : (type1279_k.BuysShelfPc ? Type870_c.Method6859_A("{0} mau beli PC pajangan", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.Pickup) ? Type870_c.Method6859_A("{0} mau ambil servisan", type1279_k.Name) : Type870_c.Method6859_A("{0} menunggu di konter", type1279_k.Name))));
			}
			if (flag7 && !field13264_C.Visible)
			{
				Type841_x.Audio?.Method561_A("notification", -6f);
			}
			field13264_C.Visible = flag7;
		}
		field13284_A.QueueRedraw();
	}

	private void Method13556_e()
	{
		Type841_x.State?.Method6805_A("tear_guide_done");
		Method13542_d();
	}

	private bool Method13560_A(out TearFace P_0)
	{
		P_0 = TearFace.Front;
		TearScene.Type1371_A nextPiece = NextPiece;
		if (nextPiece == null || field13259_A.State.Off.Contains(nextPiece.Node) || field13259_A.Next.What == "swap")
		{
			return false;
		}
		P_0 = nextPiece.field13531_A.Face;
		return field13259_A.Method13687_B(P_0) <= 0.3f;
	}

	private Rect2 Method13562_B(float P_0)
	{
		TearScene.Type1376_C tuning = field13259_A.Tuning;
		return new Rect2(((tuning != null && tuning.field13574_B) ? Method13540_A(P_0) : field13259_A.Method13803_E(P_0)) - new Vector2(26f, 26f), new Vector2(52f, 52f));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(25)
		{
			new MethodInfo(Type1356_A.field13302_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13303_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "swap", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "old", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13304_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13305_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StyleBoxFlat"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "pad", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13306_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13307_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13308_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13309_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13310_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13311_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13312_F, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13313_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13314_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13315_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13316_H, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "swap", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13317_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "bad", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13318_I, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "ripple", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13319_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "tool", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13320_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13321_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13322_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "score", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13323_k, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13324_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1356_A.field13325_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1356_A.field13326_M, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1356_A.field13302_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1450_T>(Method13520_A(VariantUtils.ConvertTo<TearTool>(in P_1[0])));
			return true;
		}
		if (method == Type1356_A.field13303_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method13521_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1])));
			return true;
		}
		if (method == Type1356_A.field13304_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13305_b && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method13528_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type1356_A.field13306_C && P_1.Count == 0)
		{
			Method13529_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13307_c && P_1.Count == 0)
		{
			Method13530_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13308_D && P_1.Count == 0)
		{
			Method13531_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13309_d && P_1.Count == 0)
		{
			Method13532_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13310_E && P_1.Count == 0)
		{
			Method13533_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13311_e && P_1.Count == 0)
		{
			Method13536_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13312_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method13540_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1356_A.field13313_f && P_1.Count == 0)
		{
			Method13541_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13314_G && P_1.Count == 0)
		{
			Method13542_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13315_g && P_1.Count == 0)
		{
			Method13543_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13316_H && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method13544_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1356_A.field13317_h && P_1.Count == 3)
		{
			Method13545_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13318_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method13546_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1356_A.field13319_i && P_1.Count == 1)
		{
			Method13547_a(VariantUtils.ConvertTo<TearTool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13320_J && P_1.Count == 2)
		{
			Method13548_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13321_j && P_1.Count == 3)
		{
			Method13549_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13322_K && P_1.Count == 2)
		{
			Method13550_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13323_k && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method13551_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1356_A.field13324_L && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13325_l && P_1.Count == 0)
		{
			Method13556_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1356_A.field13326_M && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method13562_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method13572_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1356_A.field13305_b && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method13528_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type1356_A.field13318_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method13546_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1356_A.field13302_A)
		{
			return true;
		}
		if (method == Type1356_A.field13303_a)
		{
			return true;
		}
		if (method == Type1356_A.field13304_B)
		{
			return true;
		}
		if (method == Type1356_A.field13305_b)
		{
			return true;
		}
		if (method == Type1356_A.field13306_C)
		{
			return true;
		}
		if (method == Type1356_A.field13307_c)
		{
			return true;
		}
		if (method == Type1356_A.field13308_D)
		{
			return true;
		}
		if (method == Type1356_A.field13309_d)
		{
			return true;
		}
		if (method == Type1356_A.field13310_E)
		{
			return true;
		}
		if (method == Type1356_A.field13311_e)
		{
			return true;
		}
		if (method == Type1356_A.field13312_F)
		{
			return true;
		}
		if (method == Type1356_A.field13313_f)
		{
			return true;
		}
		if (method == Type1356_A.field13314_G)
		{
			return true;
		}
		if (method == Type1356_A.field13315_g)
		{
			return true;
		}
		if (method == Type1356_A.field13316_H)
		{
			return true;
		}
		if (method == Type1356_A.field13317_h)
		{
			return true;
		}
		if (method == Type1356_A.field13318_I)
		{
			return true;
		}
		if (method == Type1356_A.field13319_i)
		{
			return true;
		}
		if (method == Type1356_A.field13320_J)
		{
			return true;
		}
		if (method == Type1356_A.field13321_j)
		{
			return true;
		}
		if (method == Type1356_A.field13322_K)
		{
			return true;
		}
		if (method == Type1356_A.field13323_k)
		{
			return true;
		}
		if (method == Type1356_A.field13324_L)
		{
			return true;
		}
		if (method == Type1356_A.field13325_l)
		{
			return true;
		}
		if (method == Type1356_A.field13326_M)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1357_a.field13332_c)
		{
			CardButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1357_a.field13333_D)
		{
			Said = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1357_a.field13334_d)
		{
			CardText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1357_a.field13338_f)
		{
			HoldTrack = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type1357_a.field13343_I)
		{
			field13260_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13344_i)
		{
			field13261_a = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13345_J)
		{
			field13262_B = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13346_j)
		{
			field13263_b = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13347_K)
		{
			field13264_C = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13348_k)
		{
			field13265_c = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13349_L)
		{
			field13266_A = VariantUtils.ConvertTo<Type1459_U>(in value);
			return true;
		}
		if (name == Type1357_a.field13350_l)
		{
			field13267_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1357_a.field13351_M)
		{
			field13268_A = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type1357_a.field13352_m)
		{
			field13269_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13353_N)
		{
			field13270_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13354_n)
		{
			field13271_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13355_O)
		{
			field13272_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13356_o)
		{
			field13273_C = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13357_P)
		{
			field13274_c = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13358_p)
		{
			field13275_A = VariantUtils.ConvertTo<GridContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13359_Q)
		{
			field13276_A = VariantUtils.ConvertTo<BoxContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13360_q)
		{
			field13277_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13361_R)
		{
			field13278_a = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13362_r)
		{
			field13280_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1357_a.field13363_S)
		{
			field13281_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1357_a.field13364_s)
		{
			field13282_B = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1357_a.field13365_T)
		{
			field13283_b = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1357_a.field13366_t)
		{
			field13284_A = VariantUtils.ConvertTo<Type1365_N>(in value);
			return true;
		}
		if (name == Type1357_a.field13367_U)
		{
			field13285_A = VariantUtils.ConvertTo<Type295_x>(in value);
			return true;
		}
		if (name == Type1357_a.field13368_u)
		{
			field13286_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1357_a.field13369_V)
		{
			field13287_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1357_a.field13370_v)
		{
			field13288_A = VariantUtils.ConvertTo<TearTool>(in value);
			return true;
		}
		if (name == Type1357_a.field13371_W)
		{
			field13289_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1357_a.field13372_w)
		{
			field13294_D = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1357_a.field13373_X)
		{
			field13295_D = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13374_x)
		{
			field13296_d = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13375_Y)
		{
			field13297_E = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1357_a.field13376_y)
		{
			field13298_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1357_a.field13377_Z)
		{
			field13300_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1357_a.field13327_A)
		{
			value = VariantUtils.CreateFrom<TearScene>(Scene);
			return true;
		}
		bool from;
		if (name == Type1357_a.field13328_a)
		{
			from = CardUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Type1446_h from2;
		if (name == Type1357_a.field13329_B)
		{
			from2 = TestButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1357_a.field13330_b)
		{
			from2 = FinishButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1357_a.field13331_C)
		{
			from2 = SuspendButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1357_a.field13332_c)
		{
			from2 = CardButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		string from3;
		if (name == Type1357_a.field13333_D)
		{
			from3 = Said;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1357_a.field13334_d)
		{
			from3 = CardText;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1357_a.field13335_E)
		{
			from2 = LegsBackButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1357_a.field13336_e)
		{
			from = LegsUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1357_a.field13337_F)
		{
			from = TuneUp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1357_a.field13338_f)
		{
			value = VariantUtils.CreateFrom<Rect2>(HoldTrack);
			return true;
		}
		if (name == Type1357_a.field13339_G)
		{
			from = GuideOn;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1357_a.field13340_g)
		{
			value = VariantUtils.CreateFrom<TearTool>(GuideTool);
			return true;
		}
		if (name == Type1357_a.field13341_H)
		{
			from = GuideTunes;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1357_a.field13342_h)
		{
			value = VariantUtils.CreateFrom(in field13259_A);
			return true;
		}
		if (name == Type1357_a.field13343_I)
		{
			value = VariantUtils.CreateFrom(in field13260_A);
			return true;
		}
		if (name == Type1357_a.field13344_i)
		{
			value = VariantUtils.CreateFrom(in field13261_a);
			return true;
		}
		if (name == Type1357_a.field13345_J)
		{
			value = VariantUtils.CreateFrom(in field13262_B);
			return true;
		}
		if (name == Type1357_a.field13346_j)
		{
			value = VariantUtils.CreateFrom(in field13263_b);
			return true;
		}
		if (name == Type1357_a.field13347_K)
		{
			value = VariantUtils.CreateFrom(in field13264_C);
			return true;
		}
		if (name == Type1357_a.field13348_k)
		{
			value = VariantUtils.CreateFrom(in field13265_c);
			return true;
		}
		if (name == Type1357_a.field13349_L)
		{
			value = VariantUtils.CreateFrom(in field13266_A);
			return true;
		}
		if (name == Type1357_a.field13350_l)
		{
			value = VariantUtils.CreateFrom(in field13267_A);
			return true;
		}
		if (name == Type1357_a.field13351_M)
		{
			value = VariantUtils.CreateFrom(in field13268_A);
			return true;
		}
		if (name == Type1357_a.field13352_m)
		{
			value = VariantUtils.CreateFrom(in field13269_A);
			return true;
		}
		if (name == Type1357_a.field13353_N)
		{
			value = VariantUtils.CreateFrom(in field13270_a);
			return true;
		}
		if (name == Type1357_a.field13354_n)
		{
			value = VariantUtils.CreateFrom(in field13271_B);
			return true;
		}
		if (name == Type1357_a.field13355_O)
		{
			value = VariantUtils.CreateFrom(in field13272_b);
			return true;
		}
		if (name == Type1357_a.field13356_o)
		{
			value = VariantUtils.CreateFrom(in field13273_C);
			return true;
		}
		if (name == Type1357_a.field13357_P)
		{
			value = VariantUtils.CreateFrom(in field13274_c);
			return true;
		}
		if (name == Type1357_a.field13358_p)
		{
			value = VariantUtils.CreateFrom(in field13275_A);
			return true;
		}
		if (name == Type1357_a.field13359_Q)
		{
			value = VariantUtils.CreateFrom(in field13276_A);
			return true;
		}
		if (name == Type1357_a.field13360_q)
		{
			value = VariantUtils.CreateFrom(in field13277_A);
			return true;
		}
		if (name == Type1357_a.field13361_R)
		{
			value = VariantUtils.CreateFrom(in field13278_a);
			return true;
		}
		if (name == Type1357_a.field13362_r)
		{
			value = VariantUtils.CreateFrom(in field13280_A);
			return true;
		}
		if (name == Type1357_a.field13363_S)
		{
			value = VariantUtils.CreateFrom(in field13281_a);
			return true;
		}
		if (name == Type1357_a.field13364_s)
		{
			value = VariantUtils.CreateFrom(in field13282_B);
			return true;
		}
		if (name == Type1357_a.field13365_T)
		{
			value = VariantUtils.CreateFrom(in field13283_b);
			return true;
		}
		if (name == Type1357_a.field13366_t)
		{
			value = VariantUtils.CreateFrom(in field13284_A);
			return true;
		}
		if (name == Type1357_a.field13367_U)
		{
			value = VariantUtils.CreateFrom(in field13285_A);
			return true;
		}
		if (name == Type1357_a.field13368_u)
		{
			value = VariantUtils.CreateFrom(in field13286_A);
			return true;
		}
		if (name == Type1357_a.field13369_V)
		{
			value = VariantUtils.CreateFrom(in field13287_a);
			return true;
		}
		if (name == Type1357_a.field13370_v)
		{
			value = VariantUtils.CreateFrom(in field13288_A);
			return true;
		}
		if (name == Type1357_a.field13371_W)
		{
			value = VariantUtils.CreateFrom(in field13289_A);
			return true;
		}
		if (name == Type1357_a.field13372_w)
		{
			value = VariantUtils.CreateFrom(in field13294_D);
			return true;
		}
		if (name == Type1357_a.field13373_X)
		{
			value = VariantUtils.CreateFrom(in field13295_D);
			return true;
		}
		if (name == Type1357_a.field13374_x)
		{
			value = VariantUtils.CreateFrom(in field13296_d);
			return true;
		}
		if (name == Type1357_a.field13375_Y)
		{
			value = VariantUtils.CreateFrom(in field13297_E);
			return true;
		}
		if (name == Type1357_a.field13376_y)
		{
			value = VariantUtils.CreateFrom(in field13298_A);
			return true;
		}
		if (name == Type1357_a.field13377_Z)
		{
			value = VariantUtils.CreateFrom(in field13300_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13342_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13343_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13344_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13345_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13346_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13347_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13348_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13349_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13350_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13351_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13352_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13353_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13354_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13355_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13356_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13357_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13358_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13359_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13360_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13361_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13362_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13363_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13364_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13365_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13366_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13367_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1357_a.field13368_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1357_a.field13369_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1357_a.field13370_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1357_a.field13371_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13327_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1357_a.field13328_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13329_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13330_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13331_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13332_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1357_a.field13333_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1357_a.field13334_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13372_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13373_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13374_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13375_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1357_a.field13376_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1357_a.field13335_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1357_a.field13336_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1357_a.field13337_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type1357_a.field13338_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1357_a.field13377_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1357_a.field13339_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1357_a.field13340_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1357_a.field13341_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1357_a.field13332_c, Variant.From<Type1446_h>(CardButton));
		P_0.AddProperty(Type1357_a.field13333_D, Variant.From<string>(Said));
		P_0.AddProperty(Type1357_a.field13334_d, Variant.From<string>(CardText));
		P_0.AddProperty(Type1357_a.field13338_f, Variant.From<Rect2>(HoldTrack));
		P_0.AddProperty(Type1357_a.field13343_I, Variant.From(in field13260_A));
		P_0.AddProperty(Type1357_a.field13344_i, Variant.From(in field13261_a));
		P_0.AddProperty(Type1357_a.field13345_J, Variant.From(in field13262_B));
		P_0.AddProperty(Type1357_a.field13346_j, Variant.From(in field13263_b));
		P_0.AddProperty(Type1357_a.field13347_K, Variant.From(in field13264_C));
		P_0.AddProperty(Type1357_a.field13348_k, Variant.From(in field13265_c));
		P_0.AddProperty(Type1357_a.field13349_L, Variant.From(in field13266_A));
		P_0.AddProperty(Type1357_a.field13350_l, Variant.From(in field13267_A));
		P_0.AddProperty(Type1357_a.field13351_M, Variant.From(in field13268_A));
		P_0.AddProperty(Type1357_a.field13352_m, Variant.From(in field13269_A));
		P_0.AddProperty(Type1357_a.field13353_N, Variant.From(in field13270_a));
		P_0.AddProperty(Type1357_a.field13354_n, Variant.From(in field13271_B));
		P_0.AddProperty(Type1357_a.field13355_O, Variant.From(in field13272_b));
		P_0.AddProperty(Type1357_a.field13356_o, Variant.From(in field13273_C));
		P_0.AddProperty(Type1357_a.field13357_P, Variant.From(in field13274_c));
		P_0.AddProperty(Type1357_a.field13358_p, Variant.From(in field13275_A));
		P_0.AddProperty(Type1357_a.field13359_Q, Variant.From(in field13276_A));
		P_0.AddProperty(Type1357_a.field13360_q, Variant.From(in field13277_A));
		P_0.AddProperty(Type1357_a.field13361_R, Variant.From(in field13278_a));
		P_0.AddProperty(Type1357_a.field13362_r, Variant.From(in field13280_A));
		P_0.AddProperty(Type1357_a.field13363_S, Variant.From(in field13281_a));
		P_0.AddProperty(Type1357_a.field13364_s, Variant.From(in field13282_B));
		P_0.AddProperty(Type1357_a.field13365_T, Variant.From(in field13283_b));
		P_0.AddProperty(Type1357_a.field13366_t, Variant.From(in field13284_A));
		P_0.AddProperty(Type1357_a.field13367_U, Variant.From(in field13285_A));
		P_0.AddProperty(Type1357_a.field13368_u, Variant.From(in field13286_A));
		P_0.AddProperty(Type1357_a.field13369_V, Variant.From(in field13287_a));
		P_0.AddProperty(Type1357_a.field13370_v, Variant.From(in field13288_A));
		P_0.AddProperty(Type1357_a.field13371_W, Variant.From(in field13289_A));
		P_0.AddProperty(Type1357_a.field13372_w, Variant.From(in field13294_D));
		P_0.AddProperty(Type1357_a.field13373_X, Variant.From(in field13295_D));
		P_0.AddProperty(Type1357_a.field13374_x, Variant.From(in field13296_d));
		P_0.AddProperty(Type1357_a.field13375_Y, Variant.From(in field13297_E));
		P_0.AddProperty(Type1357_a.field13376_y, Variant.From(in field13298_A));
		P_0.AddProperty(Type1357_a.field13377_Z, Variant.From(in field13300_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1357_a.field13332_c, out var value))
		{
			CardButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13333_D, out var value2))
		{
			Said = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13334_d, out var value3))
		{
			CardText = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13338_f, out var value4))
		{
			HoldTrack = value4.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13343_I, out var value5))
		{
			field13260_A = value5.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13344_i, out var value6))
		{
			field13261_a = value6.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13345_J, out var value7))
		{
			field13262_B = value7.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13346_j, out var value8))
		{
			field13263_b = value8.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13347_K, out var value9))
		{
			field13264_C = value9.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13348_k, out var value10))
		{
			field13265_c = value10.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13349_L, out var value11))
		{
			field13266_A = value11.As<Type1459_U>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13350_l, out var value12))
		{
			field13267_A = value12.As<Control>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13351_M, out var value13))
		{
			field13268_A = value13.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13352_m, out var value14))
		{
			field13269_A = value14.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13353_N, out var value15))
		{
			field13270_a = value15.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13354_n, out var value16))
		{
			field13271_B = value16.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13355_O, out var value17))
		{
			field13272_b = value17.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13356_o, out var value18))
		{
			field13273_C = value18.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13357_P, out var value19))
		{
			field13274_c = value19.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13358_p, out var value20))
		{
			field13275_A = value20.As<GridContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13359_Q, out var value21))
		{
			field13276_A = value21.As<BoxContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13360_q, out var value22))
		{
			field13277_A = value22.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13361_R, out var value23))
		{
			field13278_a = value23.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13362_r, out var value24))
		{
			field13280_A = value24.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13363_S, out var value25))
		{
			field13281_a = value25.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13364_s, out var value26))
		{
			field13282_B = value26.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13365_T, out var value27))
		{
			field13283_b = value27.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13366_t, out var value28))
		{
			field13284_A = value28.As<Type1365_N>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13367_U, out var value29))
		{
			field13285_A = value29.As<Type295_x>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13368_u, out var value30))
		{
			field13286_A = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13369_V, out var value31))
		{
			field13287_a = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13370_v, out var value32))
		{
			field13288_A = value32.As<TearTool>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13371_W, out var value33))
		{
			field13289_A = value33.As<string>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13372_w, out var value34))
		{
			field13294_D = value34.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13373_X, out var value35))
		{
			field13295_D = value35.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13374_x, out var value36))
		{
			field13296_d = value36.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13375_Y, out var value37))
		{
			field13297_E = value37.As<Label>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13376_y, out var value38))
		{
			field13298_A = value38.As<int>();
		}
		if (P_0.TryGetProperty(Type1357_a.field13377_Z, out var value39))
		{
			field13300_A = value39.As<double>();
		}
	}

	[CompilerGenerated]
	private void Method13579_F()
	{
		field13259_A.Method13823_A();
	}

	[CompilerGenerated]
	private void Method13580_f()
	{
		field13259_A.Method13823_A(true);
	}

	[CompilerGenerated]
	private void Method13581_A(TearTool P_0, string P_1, string P_2, string P_3)
	{
		Type1450_T type1450_T = new Type1450_T
		{
			Name = "Tool_" + P_0,
			field14080_A = 96f,
			field14083_A = P_1,
			field14084_A = 20,
			field14091_b = true,
			TooltipText = P_3
		};
		string path = Type1082_a.Method10182_A(P_2);
		if (ResourceLoader.Exists(path))
		{
			type1450_T.field14081_A = GD.Load<Texture2D>(path);
		}
		else
		{
			type1450_T.field14082_A = Type1472_V.Kind.Wrench;
		}
		type1450_T.A(delegate
		{
			field13259_A.Method13709_A(P_0);
		});
		field13279_A[P_0] = type1450_T;
		field13275_A.AddChild(type1450_T, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private void Method13582_G()
	{
		field13259_A.Method13795_I();
	}

	[CompilerGenerated]
	private void Method13583_g()
	{
		field13259_A.Method13824_M();
	}

	[CompilerGenerated]
	private void Method13584_H()
	{
		field13259_A.Method13772_g();
	}

	[CompilerGenerated]
	private string Method13585_B(string P_0)
	{
		return P_0 + Sim.Method11953_R(P_0) + "/" + Sim.State.Method6802_A(Method13544_A(P_0));
	}

	[CompilerGenerated]
	private void Method13586_h()
	{
		if (GodotObject.IsInstanceValid(field13261_a))
		{
			field13261_a.ResetSize();
		}
	}

	[CompilerGenerated]
	private void Method13587_I()
	{
		field13259_A.Method13736_F();
	}

	[CompilerGenerated]
	private void Method13588_i()
	{
		if (CardUp)
		{
			field13263_b.QueueFree();
		}
		field13263_b = null;
		CardButton = null;
		field13259_A.Method13821_l();
	}
}
