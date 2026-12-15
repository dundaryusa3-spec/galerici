using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_F;
using Recovered_L;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_A;

[ScriptPath("res://src/Bench/BenchHud.cs")]
public class BenchHud : Control
{
	public class Type98_A : MethodName
	{
		public static readonly StringName field1129_A = "Setup";

		public static readonly StringName field1130_a = "_ExitTree";

		public static readonly StringName field1131_B = "MakeVignette";

		public static readonly StringName field1132_b = "TrimmedIcon";

		public static readonly StringName field1133_C = "Layer";

		public static readonly StringName field1134_c = "OutlinedRich";

		public static readonly StringName field1135_D = "BuildNote";

		public static readonly StringName field1136_d = "Keys";

		public static readonly StringName field1137_E = "Kw";

		public static readonly StringName field1138_e = "RefreshTicket";

		public static readonly StringName field1139_F = "ShowCancel";

		public static readonly StringName field1140_f = "SetInstruction";

		public static readonly StringName field1141_G = "SetChecklist";

		public static readonly StringName field1142_g = "Check";

		public static readonly StringName field1143_H = "IsChecked";

		public static readonly StringName field1144_h = "ClearChecklist";

		public static readonly StringName field1145_I = "BuildMoneyBox";

		public static readonly StringName field1146_i = "UpdateMoneyTime";

		public static readonly StringName field1147_J = "OnMoney";

		public static readonly StringName field1148_j = "BuildAlert";

		public static readonly StringName field1149_K = "DismissAlert";

		public static readonly StringName field1150_k = "UpdateAlert";

		public static readonly StringName field1151_L = "SlotNode";

		public static readonly StringName field1152_l = "Unmount";

		public static readonly StringName field1153_M = "ClearSlot";

		public static readonly StringName field1154_m = "CanvasRect";

		public static readonly StringName field1155_N = "ClearOfFinger";

		public static readonly StringName field1156_n = "ApplySafeArea";

		public static readonly StringName field1157_O = "FitSideSlot";

		public static readonly StringName field1158_o = "FitTopSlot";

		public static readonly StringName field1159_P = "FitColumns";

		public static readonly StringName field1160_p = "FitColumn";

		public static readonly StringName field1161_Q = "TouchKeyAt";

		public static readonly StringName field1162_q = "Grade";

		public static readonly StringName field1163_R = "SetCombo";

		public static readonly StringName field1164_r = "SetStatus";

		public static readonly StringName field1165_S = "SetTip";

		public static readonly StringName field1166_s = "SetBottomHint";

		public static readonly StringName field1167_T = "Popup";

		public static readonly StringName field1168_t = "SetToolHint";

		public static readonly StringName field1169_U = "PartOutText";

		public static readonly StringName field1170_u = "SetPartHint";

		public static readonly StringName field1171_V = "ShowHint";

		public static readonly StringName field1172_v = "ShowToolWheel";

		public static readonly StringName field1173_W = "ShowDrawer";

		public static readonly StringName field1174_w = "ShowTicket";

		public static readonly StringName field1175_X = "ShowSuspend";

		public static readonly StringName field1176_x = "OpenPauseMenu";

		public static readonly StringName field1177_Y = "CardHolder";

		public static readonly StringName field1178_y = "CardLife";

		public static readonly StringName field1179_Z = "HideCard";

		public static readonly StringName field1180_z = "ResetForStep";

		public static readonly StringName field1181_aA = "_Process";
	}

	public class Type99_a : PropertyName
	{
		public static readonly StringName field1182_A = "Tools";

		public static readonly StringName field1183_a = "Drawer";

		public static readonly StringName field1184_B = "World";

		public static readonly StringName field1185_b = "PauseButton";

		public static readonly StringName field1186_C = "AlertShown";

		public static readonly StringName field1187_c = "AlertDismissed";

		public static readonly StringName field1188_D = "SideGapMm";

		public static readonly StringName field1189_d = "Combo";

		public static readonly StringName field1190_E = "TipLabel";

		public static readonly StringName field1191_e = "PopupAnchor";

		public static readonly StringName field1192_F = "NoteRight";

		public static readonly StringName field1193_f = "TopSlotBottom";

		public static readonly StringName field1194_G = "BottomLinesTop";

		public static readonly StringName field1195_g = "_scene";

		public static readonly StringName field1196_H = "_note";

		public static readonly StringName field1197_h = "_title";

		public static readonly StringName field1198_I = "_info";

		public static readonly StringName field1199_i = "_stepTitle";

		public static readonly StringName field1200_J = "_instruction";

		public static readonly StringName field1201_j = "_checklist";

		public static readonly StringName field1202_K = "_noteSlot";

		public static readonly StringName field1203_k = "_leftCol";

		public static readonly StringName field1204_L = "_rightCol";

		public static readonly StringName field1205_l = "_dots";

		public static readonly StringName field1206_M = "_dotsLabel";

		public static readonly StringName field1207_m = "_money";

		public static readonly StringName field1208_N = "_time";

		public static readonly StringName field1209_n = "_combo";

		public static readonly StringName field1210_O = "_moneyRow";

		public static readonly StringName field1211_o = "_moneyBox";

		public static readonly StringName field1212_P = "_status";

		public static readonly StringName field1213_p = "_tip";

		public static readonly StringName field1214_Q = "_bottomSlot";

		public static readonly StringName field1215_q = "_sideSlot";

		public static readonly StringName field1216_R = "_topSlot";

		public static readonly StringName field1217_r = "_gradeRow";

		public static readonly StringName field1218_S = "_cards";

		public static readonly StringName field1219_s = "_popups";

		public static readonly StringName field1220_T = "_dragLayer";

		public static readonly StringName field1221_t = "_toolHint";

		public static readonly StringName field1222_U = "_partHint";

		public static readonly StringName field1223_u = "_alert";

		public static readonly StringName field1224_V = "_toolHintText";

		public static readonly StringName field1225_v = "_partHintText";

		public static readonly StringName field1226_W = "_alertText";

		public static readonly StringName field1227_w = "_alertMeter";

		public static readonly StringName field1228_X = "_suspend";

		public static readonly StringName field1229_x = "_pause";

		public static readonly StringName field1230_Y = "_card";

		public static readonly StringName field1231_y = "_alertPoll";

		public static readonly StringName field1232_Z = "_alertShown";

		public static readonly StringName field1233_z = "_comboValue";

		public static readonly StringName field1234_aA = "_lastMoney";

		public static readonly StringName field1235_aa = "_lastTime";

		public static readonly StringName field1236_aB = "_freeLog";

		public static readonly StringName field1237_ab = "_cancel";

		public static readonly StringName field1238_aC = "_rightSlot";

		public static readonly StringName field1239_ac = "_leftHolder";

		public static readonly StringName field1240_aD = "_rightHolder";

		public static readonly StringName field1241_ad = "_margin";

		public static readonly StringName field1242_aE = "_safe";

		public static readonly StringName field1243_ae = "_sideCol";

		public static readonly StringName field1244_aF = "_sideScale";

		public static readonly StringName field1245_af = "_sideCompact";

		public static readonly StringName field1246_aG = "_topShift";

		public static readonly StringName field1247_ag = "_topScale";
	}

	public class Type100_B : SignalName
	{
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Type101_b
	{
		public static readonly Type101_b field1248_A = new Type101_b();

		internal void Method964_A(Action P_0)
		{
			P_0();
		}

		internal void Method965_a(Action P_0)
		{
			P_0();
		}

		internal bool Method966_A(Type1087_B P_0)
		{
			bool flag;
			switch (P_0.Kind)
			{
			case StepKind.Seal:
			case StepKind.Solder:
			case StepKind.Install:
			case StepKind.Wind:
			case StepKind.Strip:
			case StepKind.Hdmi:
			case StepKind.Repaste:
			case StepKind.Soft:
			case StepKind.Thermo:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				if (P_0.Kind == StepKind.Screws)
				{
					return P_0.Closing;
				}
				return false;
			}
			return true;
		}

		internal string Method967_A(Type1156_r P_0)
		{
			if (!Type870_c.Method6862_E(P_0.Name))
			{
				return P_0.Name;
			}
			return Type870_c.Method6855_b(P_0.Name);
		}

		internal void Method968_B(Action P_0)
		{
			P_0();
		}
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type105_d
	{
		public float field1258_A;

		public float field1259_a;

		public float field1260_B;

		public float field1261_b;
	}

	public const float field1054_A = 452f;

	public const float field1055_a = 50f;

	public const float field1056_B = 960f;

	public const float field1057_b = 84f;

	public const float field1058_C = 44f;

	[CompilerGenerated]
	private Type110_I field1059_A;

	[CompilerGenerated]
	private Type116_i field1060_A;

	[CompilerGenerated]
	private Control field1061_A;

	[CompilerGenerated]
	private Action field1062_A;

	[CompilerGenerated]
	private Action field1063_a;

	private BenchScene field1064_A;

	private Type1441_S field1065_A;

	private Label field1066_A;

	private RichTextLabel field1067_A;

	private RichTextLabel field1068_a;

	private RichTextLabel field1069_B;

	private VBoxContainer field1070_A;

	private VBoxContainer field1071_a;

	private VBoxContainer field1072_B;

	private VBoxContainer field1073_b;

	private Type194_N field1074_A;

	private Label field1075_a;

	private Label field1076_B;

	private Label field1077_b;

	private Label field1078_C;

	private Control field1079_a;

	private Control field1080_B;

	private RichTextLabel field1081_b;

	private RichTextLabel field1082_C;

	private CenterContainer field1083_A;

	private CenterContainer field1084_a;

	private CenterContainer field1085_B;

	private Control field1086_b;

	private Control field1087_C;

	private Control field1088_c;

	private Control field1089_D;

	private PanelContainer field1090_A;

	private PanelContainer field1091_a;

	private PanelContainer field1092_B;

	private RichTextLabel field1093_c;

	private RichTextLabel field1094_D;

	private Label field1095_c;

	private Type1459_U field1096_A;

	private Type1446_h field1097_A;

	private Type1446_h field1098_a;

	private readonly List<Type202_O> field1099_A = new List<Type202_O>();

	private readonly List<(Control c, Func<Vector3> pos, Func<Vector2> offset)> field1100_A = new List<(Control, Func<Vector3>, Func<Vector2>)>();

	private Control field1101_d;

	private double field1102_A;

	private bool field1103_A;

	private int field1104_A;

	private string field1105_A;

	private string field1106_a;

	private static readonly Color field1107_A = new Color(0.08f, 0.08f, 0.1f, 0.92f);

	private VBoxContainer field1108_C;

	public const int field1109_a = 3;

	[CompilerGenerated]
	private Action field1110_B;

	private Type1446_h field1111_B;

	private Type1279_k field1112_A;

	private Control field1113_E;

	private Control field1114_e;

	private Control field1115_F;

	private MarginContainer field1116_A;

	private Vector4 field1117_A = new Vector4(-1f, -1f, -1f, -1f);

	private const float field1118_c = 284f;

	[CompilerGenerated]
	private float field1119_D = 1f;

	public const float field1120_d = 1f;

	public const float field1121_E = 4f;

	private float field1122_e = -1f;

	private float field1123_F = 1f;

	private bool field1124_a;

	private Aabb? field1125_A;

	private float field1126_f = float.NaN;

	private float field1127_G = 1f;

	private const int field1128_B = 9;

	public Type110_I Tools
	{
		[CompilerGenerated]
		get
		{
			return field1059_A;
		}
		[CompilerGenerated]
		private set
		{
			field1059_A = value;
		}
	}

	public Type116_i Drawer
	{
		[CompilerGenerated]
		get
		{
			return field1060_A;
		}
		[CompilerGenerated]
		private set
		{
			field1060_A = value;
		}
	}

	public Control World
	{
		[CompilerGenerated]
		get
		{
			return field1061_A;
		}
		[CompilerGenerated]
		private set
		{
			field1061_A = value;
		}
	}

	public Type1446_h PauseButton => field1098_a;

	public bool AlertShown => field1103_A;

	public bool AlertDismissed
	{
		get
		{
			if (field1112_A != null)
			{
				return field1112_A == Type841_x.Sim?.CounterVisit;
			}
			return false;
		}
	}

	public float SideGapMm
	{
		[CompilerGenerated]
		get
		{
			return field1119_D;
		}
		[CompilerGenerated]
		set
		{
			field1119_D = value;
		}
	}

	public static float FingerRadius => 128f * Type976_p.UiScale;

	public static float FingerClearance => 112f * Type976_p.UiScale;

	public int Combo => field1104_A;

	public RichTextLabel TipLabel => field1082_C;

	public Vector2 PopupAnchor => new Vector2(base.Size.X / 2f + 50f, base.Size.Y - 330f);

	public float NoteRight
	{
		get
		{
			if (field1065_A == null || !field1065_A.IsVisibleInTree())
			{
				return 0f;
			}
			return Method901_a(field1065_A).End.X;
		}
	}

	public float TopSlotBottom
	{
		get
		{
			float result = Type976_p.SafeTop;
			foreach (Control item in field1085_B.GetChildren().OfType<Control>())
			{
				if (!item.IsQueuedForDeletion() && item.IsVisibleInTree() && item.Size.Y > 2f)
				{
					result = Mathf.Max(result, Method901_a(item).End.Y);
				}
			}
			return result;
		}
	}

	public float BottomLinesTop
	{
		get
		{
			if (field1078_C == null || !field1078_C.IsVisibleInTree())
			{
				return base.Size.Y - 120f;
			}
			return Method901_a(field1078_C).Position.Y;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field1062_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1062_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field1062_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1062_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action P_0)
	{
		Action action = field1063_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1063_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action P_0)
	{
		Action action = field1063_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1063_a, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Method864_A(BenchScene P_0)
	{
		field1064_A = P_0;
		base.Name = "BenchHud";
		base.MouseFilter = MouseFilterEnum.Ignore;
		Type1419_p.Method14083_A(this);
		if (Type165_l.field1514_f > 0.01f)
		{
			AddChild(Method866_A(), forceReadableName: false, InternalMode.Disabled);
		}
		World = Method868_A("World");
		Type198_n type198_n = new Type198_n();
		type198_n.Method1583_A(P_0);
		AddChild(type198_n, forceReadableName: false, InternalMode.Disabled);
		MarginContainer marginContainer = Type1419_p.Method14079_A(null, 54, 34, 44, Type976_p.IsMobile ? 40 : 26);
		marginContainer.MouseFilter = MouseFilterEnum.Ignore;
		Type1419_p.Method14083_A(marginContainer);
		AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		field1116_A = marginContainer;
		field1072_B = Type1419_p.Method14078_a(14);
		field1072_B.MouseFilter = MouseFilterEnum.Ignore;
		field1072_B.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
		if (Type976_p.IsMobile)
		{
			field1114_e = new Control
			{
				Name = "LeftHolder",
				MouseFilter = MouseFilterEnum.Ignore,
				SizeFlagsHorizontal = SizeFlags.ShrinkBegin
			};
			marginContainer.AddChild(field1114_e, forceReadableName: false, InternalMode.Disabled);
			field1114_e.AddChild(field1072_B, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			marginContainer.AddChild(field1072_B, forceReadableName: false, InternalMode.Disabled);
		}
		Method872_a();
		field1071_a = Type1419_p.Method14078_a(12);
		field1071_a.MouseFilter = MouseFilterEnum.Ignore;
		field1071_a.CustomMinimumSize = new Vector2(452f, 0f);
		field1072_B.AddChild(field1071_a, forceReadableName: false, InternalMode.Disabled);
		Control control = Type1419_p.Method14080_A(0f, 0f, true);
		control.SizeFlagsHorizontal = SizeFlags.Fill;
		field1072_B.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		field1090_A = Method870_A(out field1093_c);
		field1090_A.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
		field1072_B.AddChild(field1090_A, forceReadableName: false, InternalMode.Disabled);
		Tools = new Type110_I
		{
			Name = "ToolWheel",
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin
		};
		field1072_B.AddChild(Tools, forceReadableName: false, InternalMode.Disabled);
		field1073_b = Type1419_p.Method14078_a(12);
		field1073_b.MouseFilter = MouseFilterEnum.Ignore;
		field1073_b.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		if (Type976_p.IsMobile)
		{
			field1115_F = new Control
			{
				Name = "RightHolder",
				MouseFilter = MouseFilterEnum.Ignore,
				SizeFlagsHorizontal = SizeFlags.ShrinkEnd
			};
			marginContainer.AddChild(field1115_F, forceReadableName: false, InternalMode.Disabled);
			field1115_F.AddChild(field1073_b, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			marginContainer.AddChild(field1073_b, forceReadableName: false, InternalMode.Disabled);
		}
		Method887_C();
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field1111_B = Type1419_p.Method14075_A(Type870_c.Method6855_b("Batal"), BtnStyle.Cream, 24, delegate
		{
			Type814_X.Method6304_A(field1110_B, Type101_b.field1248_A.Method964_A);
		});
		field1111_B.Name = "FreeCancel";
		field1111_B.TooltipText = Type870_c.Method6855_b("Batalkan tindakan ini dan kembali memilih (yang sudah dikerjakan di dalamnya tidak dihitung)");
		field1111_B.Visible = false;
		hBoxContainer.AddChild(field1111_B, forceReadableName: false, InternalMode.Disabled);
		field1098_a = Type1419_p.Method14075_A(Type870_c.Method6855_b("Jeda"), BtnStyle.Cream, 24, Method935_g);
		field1098_a.TooltipText = Type870_c.Method6855_b("Hentikan permainan sejenak (Esc)");
		hBoxContainer.AddChild(field1098_a, forceReadableName: false, InternalMode.Disabled);
		field1097_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tunda"), BtnStyle.Cream, 24, delegate
		{
			Type814_X.Method6304_A(field1062_A, Type101_b.field1248_A.Method965_a);
		});
		field1097_A.TooltipText = ((P_0.Ticket?.Resto != null) ? Type870_c.Method6855_b("Simpan progres proyek ini dan kembali ke lantai atas") : Type870_c.Method6855_b("Simpan progres servis ini dan kembali ke toko"));
		hBoxContainer.AddChild(field1097_A, forceReadableName: false, InternalMode.Disabled);
		field1073_b.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Method890_D();
		Control control2 = Type1419_p.Method14080_A(0f, 0f, true);
		control2.SizeFlagsHorizontal = SizeFlags.Fill;
		field1073_b.AddChild(control2, forceReadableName: false, InternalMode.Disabled);
		field1091_a = Method870_A(out field1094_D);
		field1091_a.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field1073_b.AddChild(field1091_a, forceReadableName: false, InternalMode.Disabled);
		field1113_E = Type1419_p.Method14078_a(10);
		field1113_E.Name = "RightSlot";
		field1113_E.MouseFilter = MouseFilterEnum.Ignore;
		field1113_E.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field1073_b.AddChild(field1113_E, forceReadableName: false, InternalMode.Disabled);
		field1089_D = new Control
		{
			Name = "Drag",
			MouseFilter = MouseFilterEnum.Ignore
		};
		Drawer = new Type116_i
		{
			Name = "Drawer",
			SizeFlagsHorizontal = SizeFlags.ShrinkEnd
		};
		field1073_b.AddChild(Drawer, forceReadableName: false, InternalMode.Disabled);
		field1084_a = new CenterContainer
		{
			Name = "SideSlot",
			MouseFilter = MouseFilterEnum.Ignore
		};
		field1084_a.SetAnchorsPreset(LayoutPreset.LeftWide);
		field1084_a.OffsetLeft = 526f;
		field1084_a.OffsetRight = field1084_a.OffsetLeft + 284f;
		field1084_a.OffsetTop = 150f;
		field1084_a.OffsetBottom = -330f;
		AddChild(field1084_a, forceReadableName: false, InternalMode.Disabled);
		field1085_B = new CenterContainer
		{
			Name = "TopSlot",
			MouseFilter = MouseFilterEnum.Ignore
		};
		field1085_B.SetAnchorsPreset(LayoutPreset.CenterTop);
		field1085_B.GrowHorizontal = GrowDirection.Both;
		field1085_B.OffsetTop = 34f;
		AddChild(field1085_B, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.Name = "Bottom";
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.SetAnchorsPreset(LayoutPreset.CenterBottom);
		vBoxContainer.GrowHorizontal = GrowDirection.Both;
		vBoxContainer.GrowVertical = GrowDirection.Begin;
		float offsetLeft = (vBoxContainer.OffsetRight = 50f);
		vBoxContainer.OffsetLeft = offsetLeft;
		vBoxContainer.OffsetBottom = -8f;
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.End;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field1083_A = new CenterContainer
		{
			Name = "BottomSlot",
			MouseFilter = MouseFilterEnum.Ignore
		};
		vBoxContainer.AddChild(field1083_A, forceReadableName: false, InternalMode.Disabled);
		field1086_b = new Control
		{
			Name = "Grade",
			CustomMinimumSize = new Vector2(900f, 54f),
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsHorizontal = SizeFlags.ShrinkCenter
		};
		vBoxContainer.AddChild(field1086_b, forceReadableName: false, InternalMode.Disabled);
		field1078_C = Type1419_p.Method14072_A("", 32, Type1419_p.field13956_k);
		field1078_C.CustomMinimumSize = new Vector2(0f, 36f);
		vBoxContainer.AddChild(field1078_C, forceReadableName: false, InternalMode.Disabled);
		field1081_b = Method869_A(32, 8);
		field1081_b.CustomMinimumSize = new Vector2(960f, 38f);
		field1081_b.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(field1081_b, forceReadableName: false, InternalMode.Disabled);
		field1082_C = Method869_A(25, 7);
		field1082_C.CustomMinimumSize = new Vector2(960f, 34f);
		field1082_C.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(field1082_C, forceReadableName: false, InternalMode.Disabled);
        field1082_C.Hide();
		field1088_c = Method868_A("Popups");
		field1087_C = Method868_A("Cards");
		field1089_D.Name = "Drag";
		Type1419_p.Method14083_A(field1089_D);
		AddChild(field1089_D, forceReadableName: false, InternalMode.Disabled);
		Type863_A ticket = P_0.Ticket;
		Tools.Method1000_A(ticket.Device.Tools);
		Drawer.Method1041_A(Method871_A(ticket), field1089_D, (Vector2 vector) => P_0.Method1422_A(vector));
		Method876_B();
		if (Type976_p.IsMobile)
		{
			Method905_e();
		}
		Type814_X.A(Method889_A);
		Type814_X.B(Method891_A);
		Type814_X.C(Method891_A);
	}

	public override void _ExitTree()
	{
		Type814_X.a(Method889_A);
		Type814_X.b(Method891_A);
		Type814_X.c(Method891_A);
	}

	private static TextureRect Method866_A()
	{
		Color color = new Color(0.07f, 0.04f, 0.025f);
		Gradient gradient = new Gradient();
		gradient.Offsets = new float[4] { 0f, 0.52f, 0.8f, 1f };
		gradient.Colors = new Color[4]
		{
			new Color(color, 0f),
			new Color(color, 0f),
			new Color(color, Type165_l.field1514_f * 0.45f),
			new Color(color, Type165_l.field1514_f)
		};
		gradient.InterpolationMode = Gradient.InterpolationModeEnum.Cubic;
		Gradient gradient2 = gradient;
		GradientTexture2D texture = new GradientTexture2D
		{
			Gradient = gradient2,
			Width = 320,
			Height = 180,
			Fill = GradientTexture2D.FillEnum.Radial,
			FillFrom = new Vector2(0.5f, 0.36f),
			FillTo = new Vector2(1.24f, 0.36f)
		};
		TextureRect obj = new TextureRect
		{
			Name = "Vignette",
			Texture = texture,
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.Scale,
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(obj);
		return obj;
	}

	private static TextureRect Method867_A(string P_0, float P_1, bool P_2)
	{
		TextureRect textureRect = Type1419_p.Method14076_A(P_0, P_1);
		textureRect.Texture = Type108_h.Method982_A(P_0, P_2);
		textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
		return textureRect;
	}

	private Control Method868_A(string P_0)
	{
		Control control = new Control
		{
			Name = P_0,
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(control);
		AddChild(control, forceReadableName: false, InternalMode.Disabled);
		return control;
	}

	private static RichTextLabel Method869_A(int P_0, int P_1)
	{
		RichTextLabel richTextLabel = Type1419_p.Method14074_A("", P_0, Type1419_p.field13956_k);
		richTextLabel.AddThemeConstantOverride("outline_size", P_1);
		richTextLabel.AddThemeColorOverride("font_outline_color", field1107_A);
		richTextLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		return richTextLabel;
	}

	private static PanelContainer Method870_A(out RichTextLabel P_0)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			Visible = false
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13953_J, 12, 0, null, 6, 10f);
		styleBoxFlat.BorderWidthLeft = 7;
		styleBoxFlat.BorderColor = Type1419_p.field13943_E;
		styleBoxFlat.ContentMarginLeft = 18f;
		styleBoxFlat.ContentMarginRight = 18f;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		P_0 = Type1419_p.Method14074_A("", 24, Type1419_p.field13956_k);
		P_0.AutowrapMode = TextServer.AutowrapMode.Off;
		obj.AddChild(P_0, forceReadableName: false, InternalMode.Disabled);
		return obj;
	}

	private static IEnumerable<string> Method871_A(Type863_A P_0)
	{
		List<string> list = new List<string>();
		if (P_0.Free != null)
		{
			return new string[7] { "part_fuse", "part_capacitor", "part_transistor", "part_resistor", "part_ic", "part_solder", "part_speaker" };
		}
		Type1087_B[] steps = P_0.Steps;
		foreach (Type1087_B type1087_B in steps)
		{
			if (!string.IsNullOrEmpty(type1087_B.Part) && !list.Contains(type1087_B.Part))
			{
				list.Add(type1087_B.Part);
			}
		}
		string[] obj = ((!P_0.Device.IsPhone) ? new string[7] { "part_resistor", "part_capacitor", "part_transistor", "part_ic", "part_fuse", "part_solder", "part_speaker" } : new string[4] { "part_battery", "part_lcd", "part_flex", "part_port" });
		int num = (Type976_p.IsMobile ? Math.Max(4, list.Count) : int.MaxValue);
		string[] array = obj;
		foreach (string item in array)
		{
			if (!list.Contains(item) && list.Count < num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void Method872_a()
	{
		field1065_A = new Type1441_S
		{
			Name = "TicketNote",
			field14050_A = true,
			field14051_a = true,
			field14054_A = 26,
			CustomMinimumSize = new Vector2(452f, 0f),
			MouseFilter = MouseFilterEnum.Stop
		};
		field1065_A.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
		field1072_B.AddChild(field1065_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field1065_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field1066_A = Type1419_p.Method14071_A("TICKET", 60, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer.AddChild(field1066_A, forceReadableName: false, InternalMode.Disabled);
		field1067_A = Type1419_p.Method14074_A("", 30);
		field1067_A.AddThemeConstantOverride("line_separation", 3);
		vBoxContainer.AddChild(field1067_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		field1068_a = Type1419_p.Method14074_A("", 32);
		vBoxContainer.AddChild(field1068_a, forceReadableName: false, InternalMode.Disabled);
		field1069_B = Type1419_p.Method14074_A("", 29);
		field1069_B.AddThemeConstantOverride("line_separation", 2);
		vBoxContainer.AddChild(field1069_B, forceReadableName: false, InternalMode.Disabled);
		field1070_A = Type1419_p.Method14078_a(6);
		field1070_A.MouseFilter = MouseFilterEnum.Ignore;
		field1070_A.Visible = false;
		vBoxContainer.AddChild(field1070_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field1075_a = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		hBoxContainer.AddChild(field1075_a, forceReadableName: false, InternalMode.Disabled);
		field1074_A = new Type194_N
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer.AddChild(field1074_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	public static string Method873_a(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "";
		}
		return Regex.Replace(Type1076_Y.Method10137_a(P_0), "\\[([^\\[\\]]+)\\]", "[b][lb]$1[rb][/b]");
	}

	public static string Method874_A(string P_0, Color P_1)
	{
		return $"[b][color=#{P_1.Lightened(0.16f).ToHtml(includeAlpha: false)}]{P_0}[/color][/b]";
	}

	public static string Method875_A(Type863_A P_0, int P_1)
	{
		Type1087_B[] steps = P_0.Steps;
		if (P_1 >= steps.Length)
		{
			return Type870_c.Method6855_b("Selesai");
		}
		int num = Array.FindIndex(steps, delegate(Type1087_B type1087_B)
		{
			bool flag;
			switch (type1087_B.Kind)
			{
			case StepKind.Seal:
			case StepKind.Solder:
			case StepKind.Install:
			case StepKind.Wind:
			case StepKind.Strip:
			case StepKind.Hdmi:
			case StepKind.Repaste:
			case StepKind.Soft:
			case StepKind.Thermo:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return flag || (type1087_B.Kind == StepKind.Screws && type1087_B.Closing);
		});
		if (num < 0 || P_1 < num)
		{
			return Type870_c.Method6855_b("Diagnosis");
		}
		return Type870_c.Method6855_b("Perbaikan");
	}

	public void Method876_B()
	{
		Type863_A ticket = field1064_A.Ticket;
		if (ticket.Free != null)
		{
			Method877_a(ticket);
			return;
		}
		if (ticket.Resto != null)
		{
			Method943_B(ticket);
			return;
		}
		int stepIndex = field1064_A.StepIndex;
		Type1087_B[] steps = ticket.Steps;
		field1066_A.Text = "TICKET " + Type1077_y.Method10145_A(ticket.No);
		string text = (ticket.IsPc ? Type870_c.Method6859_A("[b]Untuk:[/b] {0}", (ticket.Pc.Needs.Count > 0) ? string.Join(", ", ticket.Pc.NeedDefs.Select((Type1156_r P_0) => (!Type870_c.Method6862_E(P_0.Name)) ? P_0.Name : Type870_c.Method6855_b(P_0.Name))) : Type870_c.Method6855_b("pajangan toko")) : ((ticket.Diagnosed && stepIndex > 0) ? Type870_c.Method6859_A("[b]Kerusakan:[/b] {0}", Type870_c.Method6855_b(ticket.Fault.Name)) : Type870_c.Method6859_A("[b]Keluhan:[/b] \"{0}\"", Type1218_G.Method12066_h(ticket))));
		bool flag = stepIndex >= steps.Length;
		string text2 = ((!ticket.IsPc) ? Method875_A(ticket, stepIndex) : (flag ? Type870_c.Method6855_b("Selesai") : Type870_c.Method6855_b("Merakit")));
		string text3 = (flag ? Type1419_p.Method14091_A(Type1419_p.Method14092_A(text2), Type1419_p.field13946_f) : text2);
		string text4 = "";
		if (ticket.Rush)
		{
			bool flag2 = Type841_x.Sim != null && Type841_x.Sim.Method11681_b(ticket);
			text4 = "\n" + Type1419_p.Method14091_A(Type1419_p.Method14092_A(flag2 ? Type870_c.Method6859_A("Kilat: tenggat {0} sudah lewat!", Type1077_y.Method10143_A(ticket.RushMinute)) : Type870_c.Method6859_A("Kilat: selesai sebelum {0}", Type1077_y.Method10143_A(ticket.RushMinute))), flag2 ? Type1419_p.field13948_g : Type1419_p.field13950_h.Darkened(0.25f));
		}
		else if (ticket.IsWarranty)
		{
			text4 = "\n" + Type1419_p.Method14091_A(Type1419_p.Method14092_A(Type870_c.Method6855_b("Garansi: servis ulang, gratis")), Type1419_p.field13948_g);
		}
		field1067_A.Text = Type870_c.Method6859_A("[b]Barang:[/b] {0}\n{1}\n[b]Status:[/b] {2}{3}", Type870_c.Method6855_b(ticket.Device.Name), text, text3, text4);
		field1069_B.Visible = true;
		if (stepIndex < steps.Length)
		{
			field1068_a.Text = "[b]STEP: " + Type870_c.Method6855_b(steps[stepIndex].Title) + "[/b]";
			field1069_B.Text = Method873_a(Type870_c.Method6855_b(steps[stepIndex].Instruction));
			field1075_a.Text = Type870_c.Method6859_A("Langkah {0}/{1}", stepIndex + 1, steps.Length);
		}
		else
		{
			field1068_a.Text = Type870_c.Method6855_b("[b]Semua langkah selesai[/b]");
			field1069_B.Text = Type870_c.Method6855_b("Perangkat siap dikembalikan ke pelanggan.");
			field1075_a.Text = Type870_c.Method6859_A("Langkah {0}/{1}", steps.Length, steps.Length);
		}
		field1074_A.Method1565_A(steps.Length, ticket.StepIndex, (ticket.StepIndex == stepIndex && stepIndex < steps.Length) ? stepIndex : (-1), ticket.StepScores);
	}

	private void Method877_a(Type863_A P_0)
	{
		Type1105_J free = P_0.Free;
		Type1087_B step = field1064_A.Step;
		field1066_A.Text = "TICKET " + Type1077_y.Method10145_A(P_0.No);
		string text = ((field1064_A.State == BenchScene.Phase.Report) ? Type870_c.Method6855_b("Selesai") : (free.CoverOff ? Type870_c.Method6855_b("Terbuka") : (Type1106_j.Method10752_C(P_0) ? Type870_c.Method6855_b("Tertutup lagi") : Type870_c.Method6855_b("Belum dibuka"))));
		string text2 = "";
		if (P_0.Rush)
		{
			bool flag = Type841_x.Sim != null && Type841_x.Sim.Method11681_b(P_0);
			text2 = "\n" + Type1419_p.Method14091_A(Type1419_p.Method14092_A(flag ? Type870_c.Method6859_A("Kilat: tenggat {0} sudah lewat!", Type1077_y.Method10143_A(P_0.RushMinute)) : Type870_c.Method6859_A("Kilat: selesai sebelum {0}", Type1077_y.Method10143_A(P_0.RushMinute))), flag ? Type1419_p.field13948_g : Type1419_p.field13950_h.Darkened(0.25f));
		}
		field1067_A.Text = Type870_c.Method6859_A("[b]Barang:[/b] {0}\n[b]Keluhan:[/b] \"{1}\"\n[b]Status:[/b] {2}{3}", Type870_c.Method6855_b(P_0.Device.Name), Type1218_G.Method12066_h(P_0), text, text2);
		Label label = field1075_a;
		bool visible = (field1074_A.Visible = false);
		label.Visible = visible;
		if (field1108_C == null)
		{
			field1108_C = Type1419_p.Method14078_a(2);
			field1108_C.Name = "FreeLog";
			field1108_C.MouseFilter = MouseFilterEnum.Ignore;
			field1069_B.GetParent().AddChild(field1108_C, forceReadableName: false, InternalMode.Disabled);
			field1069_B.GetParent().MoveChild(field1108_C, field1069_B.GetIndex() + 1);
		}
		field1108_C.Method10165_a();
		bool flag3 = step == null && (field1064_A.FreePlay?.SchematicShown ?? false);
		field1068_a.Visible = !flag3;
		field1069_B.Visible = false;
		field1108_C.Visible = false;
		if (flag3)
		{
			return;
		}
		if (step != null)
		{
			field1068_a.Text = "[b]STEP: " + Method878_A(step) + "[/b]";
			field1069_B.Text = Method873_a(Type870_c.Method6855_b(step.Instruction));
			field1069_B.Visible = true;
			return;
		}
		field1068_a.Text = Type870_c.Method6855_b("[b]Catatan Teknisi[/b]");
		if (free.Log.Count == 0)
		{
			field1069_B.Text = Type1419_p.Method14091_A(Type870_c.Method6855_b("Belum ada yang dikerjakan."), Type1419_p.field13940_c);
			field1069_B.Visible = true;
			return;
		}
		field1108_C.Visible = true;
		foreach (Type1104_i item in free.Log.Skip(Math.Max(0, free.Log.Count - 3)))
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
			hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
			Label label2 = Type1419_p.Method14071_A(Type1106_j.Method10746_A(item), 25, Type1419_p.field13939_C, item.Score < 0f, HorizontalAlignment.Left);
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label2.ClipText = true;
			label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			if (item.Score >= 0f)
			{
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(item.Score)), 22, MiniGame.Method5673_c(item.Score).Darkened(0.3f), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
			field1108_C.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private string Method878_A(Type1087_B P_0)
	{
		if (P_0.Kind != StepKind.Install || field1064_A?.Ticket?.Free == null)
		{
			return Type870_c.Method6855_b(P_0.Title);
		}
		return P_0.Title;
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(Action P_0)
	{
		Action action = field1110_B;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1110_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void c(Action P_0)
	{
		Action action = field1110_B;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1110_B, value, action2);
		}
		while ((object)action != action2);
	}

	public void Method881_A(bool P_0)
	{
		if (field1111_B != null && GodotObject.IsInstanceValid(field1111_B))
		{
			field1111_B.Visible = P_0;
		}
	}

	public void Method882_B(string P_0)
	{
		field1069_B.Text = Method873_a(P_0);
		field1069_B.Visible = !string.IsNullOrEmpty(P_0);
	}

	public void Method883_A(params string[] items)
	{
		field1070_A.Method10165_a();
		field1099_A.Clear();
		if (items == null || items.Length == 0)
		{
			field1070_A.Visible = false;
			return;
		}
		for (int i = 0; i < items.Length; i++)
		{
			Type202_O type202_O = new Type202_O(items[i]);
			field1070_A.AddChild(type202_O, forceReadableName: false, InternalMode.Disabled);
			field1099_A.Add(type202_O);
		}
		field1070_A.Visible = true;
	}

	public void Method884_A(int P_0, bool P_1 = true)
	{
		if (P_0 >= 0 && P_0 < field1099_A.Count && field1099_A[P_0].Done != P_1)
		{
			field1099_A[P_0].Method1606_A(P_1);
			if (P_1)
			{
				Type841_x.Audio?.Method561_A("pen_scribble", -8f);
			}
		}
	}

	public bool Method885_A(int P_0)
	{
		if (P_0 >= 0 && P_0 < field1099_A.Count)
		{
			return field1099_A[P_0].Done;
		}
		return false;
	}

	public void Method886_b()
	{
		Method883_A();
	}

	private void Method887_C()
	{
		Type1441_S type1441_S = new Type1441_S
		{
			Name = "MoneyBox",
			field14050_A = false,
			field14051_a = false,
			field14054_A = 16,
			MouseFilter = MouseFilterEnum.Stop,
			SizeFlagsHorizontal = SizeFlags.ShrinkEnd
		};
		type1441_S.CustomMinimumSize = new Vector2(318f, 0f);
		field1073_b.AddChild(type1441_S, forceReadableName: false, InternalMode.Disabled);
		field1080_B = type1441_S;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		type1441_S.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Money,
			field14191_A = 40f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		field1076_B = Type1419_p.Method14071_A("", 31, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
		hBoxContainer.AddChild(field1076_B, forceReadableName: false, InternalMode.Disabled);
		field1079_a = hBoxContainer;
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
		hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		MarginContainer marginContainer = Type1419_p.Method14079_A(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Clock,
			field14191_A = 34f,
			field14190_A = Type1419_p.field13939_C,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, 3, 0, 3, 0);
		marginContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer2.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		field1077_b = Type1419_p.Method14071_A("", 31, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
		hBoxContainer2.AddChild(field1077_b, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Method888_c();
	}

	private void Method888_c()
	{
		if (Type841_x.State != null)
		{
			string text = Type870_c.Method6859_A("Uang: {0}", Type1077_y.Method10139_A(Type841_x.State.Money));
			string text2 = Type870_c.Method6859_A("Waktu: {0}", Type1077_y.Method10143_A(Type841_x.State.Minute));
			if (text != field1105_A)
			{
				field1076_B.Text = text;
				field1105_A = text;
			}
			if (text2 != field1106_a)
			{
				field1077_b.Text = text2;
				field1106_a = text2;
			}
		}
	}

	private void Method889_A(long P_0, long P_1, string P_2)
	{
		Method888_c();
		if (GodotObject.IsInstanceValid(field1079_a))
		{
			Type1419_p.Method14089_A(field1079_a, 1.08f, 0.25f);
			field1076_B.AddThemeColorOverride("font_color", (P_1 < 0) ? Type1419_p.field13948_g : Type1419_p.field13946_f);
			Tween tween = field1076_B.CreateTween();
			tween.TweenInterval(0.7);
			tween.TweenCallback(Callable.From(delegate
			{
				field1076_B.AddThemeColorOverride("font_color", Type1419_p.field13939_C);
			}));
		}
	}

	private void Method890_D()
	{
		field1092_B = new PanelContainer
		{
			Name = "CounterAlert",
			MouseFilter = MouseFilterEnum.Stop,
			Visible = false,
			SizeFlagsHorizontal = SizeFlags.ShrinkEnd
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13953_J, 14, 0, null, 8, 14f);
		styleBoxFlat.BorderWidthLeft = 8;
		styleBoxFlat.BorderColor = Type1419_p.field13943_E;
		styleBoxFlat.ContentMarginLeft = 20f;
		field1092_B.AddThemeStyleboxOverride("panel", styleBoxFlat);
		field1073_b.AddChild(field1092_B, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field1092_B.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Bell,
			field14190_A = Type1419_p.field13943_E,
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(4);
		vBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		field1095_c = Type1419_p.Method14071_A("", 24, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		vBoxContainer2.AddChild(field1095_c, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Sabar"), 19, new Color(Type1419_p.field13956_k, 0.75f), false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		field1096_A = new Type1459_U
		{
			field14137_a = true,
			field14140_B = false,
			field14139_a = new Color(0f, 0f, 0f, 0.45f),
			field14141_A = 6f,
			CustomMinimumSize = new Vector2(170f, 14f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer2.AddChild(field1096_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Type1593_m field1254_A = new Type1593_m
		{
			Name = "AlertClose"
		};
		field1254_A.Ready += delegate
		{
			field1254_A.TooltipText = Type870_c.Method6855_b("Tutup pemberitahuan ini (pelanggan tetap menunggu)");
			field1254_A.SizeFlagsVertical = SizeFlags.ShrinkBegin;
		};
		field1254_A.A(Method893_d);
		hBoxContainer.AddChild(field1254_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tunda & Layani"), BtnStyle.Yellow, 23, delegate
		{
			Type814_X.Method6304_A(field1063_a, Type101_b.field1248_A.Method968_B);
		});
		type1446_h.TooltipText = Type870_c.Method6855_b("Simpan progres servis lalu layani pelanggan di konter");
		vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method891_A(Type1279_k P_0)
	{
		field1102_A = 0.0;
	}

	private void Method893_d()
	{
		field1112_A = Type841_x.Sim?.CounterVisit;
		Type841_x.Audio?.Method561_A("ui_click", -4f);
		Method894_E();
	}

	private void Method894_E()
	{
		Type1279_k type1279_k = Type841_x.Sim?.CounterVisit;
		int num;
		if (type1279_k != null && type1279_k.Phase == VisitPhase.AtCounter)
		{
			Type1218_G sim = Type841_x.Sim;
			if ((sim == null || !sim.HasKasir || sim.Method11636_d("kasir") || sim.KasirOnCourse || type1279_k.KasirCall != KasirCall.None) && field1064_A.CanSuspend)
			{
				num = ((type1279_k != field1112_A) ? 1 : 0);
				goto IL_0068;
			}
		}
		num = 0;
		goto IL_0068;
		IL_0068:
		bool flag = (byte)num != 0;
		if (flag)
		{
			field1095_c.Text = ((type1279_k.Purpose == VisitPurpose.Scammer) ? Type870_c.Method6859_A("{0} mengaku dari tim Wong Baim", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.Courier) ? Type870_c.Method6855_b("Kurir membawa paket") : ((type1279_k.Purpose == VisitPurpose.DataBuyer) ? Type870_c.Method6859_A("{0} mau isi paket data", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.Child) ? Type870_c.Method6859_A("{0} mau bertanya soal bapaknya", type1279_k.Name) : (type1279_k.BuysShelfPc ? Type870_c.Method6859_A("{0} mau beli PC pajangan", type1279_k.Name) : ((type1279_k.Purpose == VisitPurpose.Pickup) ? Type870_c.Method6859_A("{0} mau ambil servisan", type1279_k.Name) : Type870_c.Method6859_A("{0} menunggu di konter", type1279_k.Name)))))));
			field1096_A.Value = type1279_k.Patience01;
			field1096_A.field14138_A = Type1419_p.Method14094_A(type1279_k.Patience01);
		}
		if (flag != field1103_A)
		{
			field1103_A = flag;
			if (flag)
			{
				field1092_B.Visible = true;
				Type1419_p.Method14085_A(field1092_B, 0f, 0.9f, 0.24f);
				Type841_x.Audio?.Method561_A("notification", -6f);
			}
			else
			{
				field1092_B.Visible = false;
			}
		}
	}

	private Control Method895_A(HudSlot P_0)
	{
		return P_0 switch
		{
			HudSlot.Bottom => field1083_A, 
			HudSlot.Side => field1084_a, 
			HudSlot.Top => field1085_B, 
			HudSlot.Right => field1113_E, 
			_ => field1071_a, 
		};
	}

	public A Method896_A<A>(HudSlot P_0, A P_1) where A : Control
	{
		if (P_1 == null)
		{
			return null;
		}
		Method895_A(P_0).AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14085_A(P_1, 0f, 0.9f, 0.22f);
		return P_1;
	}

	public void Method897_A(Control P_0)
	{
		if (P_0 != null && GodotObject.IsInstanceValid(P_0))
		{
			field1100_A.RemoveAll(((Control c, Func<Vector3> pos, Func<Vector2> offset) t) => t.c == P_0);
			Type1419_p.Method14087_A(P_0, 0.15f);
		}
	}

	public void Method898_a(HudSlot P_0)
	{
		foreach (Control item in Method895_A(P_0).GetChildren().OfType<Control>())
		{
			Type1419_p.Method14087_A(item, 0.15f);
		}
	}

	public A Method899_A<A>(A P_0, Func<Vector3> P_1, Vector2 P_2 = default(Vector2), bool P_3 = true) where A : Control
	{
		return Method900_A(P_0, P_1, () => P_2, P_3);
	}

	public A Method900_A<A>(A P_0, Func<Vector3> P_1, Func<Vector2> P_2, bool P_3 = true) where A : Control
	{
		if (P_0 == null || P_1 == null || P_2 == null)
		{
			return P_0;
		}
		if (P_3 && P_0.GetParent() == null)
		{
			World.AddChild(P_0, forceReadableName: false, InternalMode.Disabled);
		}
		field1100_A.Add((P_0, P_1, P_2));
		Method903_A(P_0, P_1, P_2());
		return P_0;
	}

	private static Rect2 Method901_a(Control P_0)
	{
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	public (float Left, float Right) Method902_A(float P_0, float P_1)
	{
		Type105_d type105_d = default(Type105_d);
		type105_d.field1258_A = P_0;
		type105_d.field1259_a = P_1;
		type105_d.field1260_B = Type976_p.SafeLeft;
		type105_d.field1261_b = base.Size.X - Type976_p.SafeRight;
		Method956_A(field1065_A, true, ref type105_d);
		foreach (Control item in field1071_a.GetChildren().OfType<Control>())
		{
			Method956_A(item, true, ref type105_d);
		}
		Method956_A(field1090_A, true, ref type105_d);
		Method956_A(Tools, true, ref type105_d);
		Method956_A(field1080_B, false, ref type105_d);
		Method956_A(field1111_B, false, ref type105_d);
		Method956_A(field1098_a, false, ref type105_d);
		Method956_A(field1097_A, false, ref type105_d);
		Method956_A(field1092_B, false, ref type105_d);
		Method956_A(field1091_a, false, ref type105_d);
		foreach (Control item2 in field1113_E.GetChildren().OfType<Control>())
		{
			Method956_A(item2, false, ref type105_d);
		}
		Method956_A(Drawer, false, ref type105_d);
		return (Left: type105_d.field1260_B, Right: type105_d.field1261_b);
	}

	private void Method903_A(Control P_0, Func<Vector3> P_1, Vector2 P_2)
	{
		Vector2 vector = ((P_0.Size == Vector2.Zero) ? P_0.CustomMinimumSize : P_0.Size);
		Vector2 vector2 = field1064_A.Method1423_a(P_1()) + P_2;
		if (Type976_p.IsMobile && field1064_A.MouseDown && vector2.DistanceTo(field1064_A.MouseScreen) < FingerRadius)
		{
			float num = Type976_p.SafeTop;
			if (field1085_B.GetChildCount() > 0)
			{
				num = Mathf.Max(num, Method901_a(field1085_B).End.Y);
			}
			vector2 = Method904_A(vector2, vector, field1064_A.MouseScreen, base.Size, Type976_p.SafeSide, num);
		}
		if (Type976_p.IsMobile && vector.X > 2f)
		{
			(float Left, float Right) tuple = Method902_A(vector2.Y - vector.Y * 0.5f, vector2.Y + vector.Y * 0.5f);
			float item = tuple.Left;
			float item2 = tuple.Right;
			float num2 = item + 6f + vector.X * 0.5f;
			float num3 = item2 - 6f - vector.X * 0.5f;
			if (num3 >= num2)
			{
				vector2.X = Mathf.Clamp(vector2.X, num2, num3);
			}
		}
		P_0.Position = vector2 - vector / 2f;
	}

	public static Vector2 Method904_A(Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3, float P_4 = 0f, float P_5 = 0f)
	{
		Vector2 vector = new Vector2(FingerClearance, FingerClearance) + P_1 * 0.5f;
		float num = P_5 + 8f + P_1.Y * 0.5f;
		float num2 = P_2.Y - vector.Y;
		if (num2 >= num)
		{
			P_0.Y = Mathf.Min(P_0.Y, num2);
			return P_0;
		}
		P_0.Y = num;
		float num3 = Mathf.Clamp((P_2.Y - P_0.Y) / vector.Y, 0f, 1f);
		float num4 = vector.X * Mathf.Sqrt(1f - num3 * num3);
		if (Mathf.Abs(P_0.X - P_2.X) < num4)
		{
			P_0.X = P_2.X + ((P_2.X < P_3.X * 0.5f) ? num4 : (0f - num4));
		}
		float num5 = P_4 + 8f + P_1.X * 0.5f;
		P_0.X = Mathf.Clamp(P_0.X, num5, Mathf.Max(num5, P_3.X - num5));
		return P_0;
	}

	private void Method905_e()
	{
		Vector4 vector = new Vector4(Type976_p.Method7682_A(54f), Type976_p.SafeTop, Type976_p.SafeBottom, Type976_p.Method7683_a(44f));
		if (!vector.IsEqualApprox(field1117_A) && field1116_A != null)
		{
			field1117_A = vector;
			field1116_A.AddThemeConstantOverride("margin_left", 54 + Mathf.RoundToInt(vector.X));
			field1116_A.AddThemeConstantOverride("margin_right", 44 + Mathf.RoundToInt(vector.W));
			field1116_A.AddThemeConstantOverride("margin_top", 34 + Mathf.RoundToInt(vector.Y));
			field1116_A.AddThemeConstantOverride("margin_bottom", 40 + Mathf.RoundToInt(vector.Z));
			field1085_B.OffsetTop = 34f + vector.Y;
			field1122_e = -1f;
		}
	}

	private void Method908_F()
	{
		float num = ((field1072_B != null) ? field1072_B.Scale.X : 1f);
		if (!Mathf.IsEqualApprox(num, field1122_e))
		{
			field1122_e = num;
			field1084_a.OffsetLeft = 54f + Mathf.Max(0f, field1117_A.X) + 452f * num + 20f;
			field1084_a.OffsetRight = field1084_a.OffsetLeft + 284f;
		}
		float num2 = 1f;
		float num3 = 284f;
		if (field1084_a.GetChildCount() > 0 && field1064_A?.DeviceHolder != null && field1064_A.Camera != null)
		{
			Aabb valueOrDefault = field1125_A.GetValueOrDefault();
			if (!field1125_A.HasValue)
			{
				valueOrDefault = Type260_u.Method1929_b(field1064_A.DeviceHolder);
				field1125_A = valueOrDefault;
			}
			Aabb value = field1125_A.Value;
			float num4 = float.MaxValue;
			for (int i = 0; i < 8; i++)
			{
				num4 = Mathf.Min(num4, field1064_A.Method1423_a(field1064_A.DeviceHolder.ToGlobal(value.GetEndpoint(i))).X);
			}
			float num5 = num4 - field1084_a.OffsetLeft;
			float num6 = SideGapMm * Type976_p.CanvasPerMm;
			float num7 = 264f + num6;
			if (field1124_a ? (num5 > num7 + 16f) : (num5 < num7))
			{
				field1124_a = !field1124_a;
			}
			bool flag = true;
			foreach (Node child in field1084_a.GetChildren())
			{
				if (child is Type238_R type238_R)
				{
					type238_R.Compact = field1124_a;
				}
				else
				{
					flag = false;
				}
			}
			float num8 = ((field1124_a && flag) ? 108f : 264f);
			num3 = num8;
			num2 = Mathf.Clamp(Mathf.Floor((num5 - Mathf.Min(num6, num5 * 0.25f)) / num8 * 50f) / 50f, 0.7f, 1f);
			if (Mathf.Abs(num2 - field1123_F) < 0.03f && num2 < 1f)
			{
				num2 = field1123_F;
			}
		}
		else
		{
			field1124_a = false;
		}
		if (!Mathf.IsEqualApprox(field1084_a.OffsetRight, field1084_a.OffsetLeft + num3))
		{
			field1084_a.OffsetRight = field1084_a.OffsetLeft + num3;
		}
		if (!Mathf.IsEqualApprox(num2, field1123_F) || !(field1084_a.PivotOffset.Y > 0f))
		{
			field1123_F = num2;
			field1084_a.PivotOffset = new Vector2(0f, field1084_a.Size.Y * 0.5f);
			field1084_a.Scale = new Vector2(num2, num2);
		}
	}

	private void Method909_f()
	{
		if (field1085_B.GetChildCount() == 0 || field1065_A == null || field1080_B == null)
		{
			return;
		}
		float num = Method901_a(field1065_A).End.X + 16f;
		float num2 = Method901_a(field1080_B).Position.X - 16f;
		float num3 = 0f;
		foreach (Control item in field1085_B.GetChildren().OfType<Control>())
		{
			if (!item.IsQueuedForDeletion())
			{
				num3 = Mathf.Max(num3, item.GetCombinedMinimumSize().X);
			}
		}
		if (!(num3 < 2f) && !(num2 - num < 40f))
		{
			float num4 = Mathf.Clamp(Mathf.Floor((num2 - num) / num3 * 50f) / 50f, 0.6f, 1f);
			float num5 = Mathf.Round((num + num2) * 0.5f - base.Size.X * 0.5f);
			if (!Mathf.IsEqualApprox(num5, field1126_f))
			{
				field1126_f = num5;
				CenterContainer centerContainer = field1085_B;
				float offsetLeft = (field1085_B.OffsetRight = num5);
				centerContainer.OffsetLeft = offsetLeft;
			}
			Vector2 vector = new Vector2(field1085_B.Size.X * 0.5f, 0f);
			if (!Mathf.IsEqualApprox(num4, field1127_G) || !field1085_B.PivotOffset.IsEqualApprox(vector))
			{
				field1127_G = num4;
				field1085_B.PivotOffset = vector;
				field1085_B.Scale = new Vector2(num4, num4);
			}
		}
	}

	private void Method910_G()
	{
		Method911_A(field1114_e, field1072_B, false);
		Method911_A(field1115_F, field1073_b, true);
	}

	private static void Method911_A(Control P_0, Control P_1, bool P_2)
	{
		if (P_0 == null || P_1 == null)
		{
			return;
		}
		float y = P_0.Size.Y;
		Vector2 combinedMinimumSize = P_1.GetCombinedMinimumSize();
		if (!(y < 2f) && !(combinedMinimumSize.Y < 2f))
		{
			float num = Mathf.Clamp(y / combinedMinimumSize.Y, 0.6f, 1f);
			Vector2 vector = new Vector2(combinedMinimumSize.X, y / num);
			Vector2 vector2 = new Vector2(P_2 ? ((0f - combinedMinimumSize.X) * num) : 0f, 0f);
			if (!P_1.Size.IsEqualApprox(vector))
			{
				P_1.Size = vector;
			}
			if (!Mathf.IsEqualApprox(P_1.Scale.X, num))
			{
				P_1.Scale = new Vector2(num, num);
			}
			if (!P_1.Position.IsEqualApprox(vector2))
			{
				P_1.Position = vector2;
			}
		}
	}

	public Key Method914_A(Vector2 P_0)
	{
		Type1454_t type1454_t = null;
		float num = float.MaxValue;
		foreach (Type226_a item in this.Method10164_A<Type226_a>())
		{
			if (!item.IsVisibleInTree())
			{
				continue;
			}
			foreach (Type1454_t key in item.Keys)
			{
				if (key == null || !GodotObject.IsInstanceValid(key))
				{
					continue;
				}
				Rect2 globalRect = key.GetGlobalRect();
				if (globalRect.Grow(10f).HasPoint(P_0))
				{
					float num2 = globalRect.GetCenter().DistanceSquaredTo(P_0);
					if (num2 < num)
					{
						num = num2;
						type1454_t = key;
					}
				}
			}
		}
		return type1454_t?.field14117_A switch
		{
			"W" => Key.W, 
			"A" => Key.A, 
			"S" => Key.S, 
			"D" => Key.D, 
			_ => Key.None, 
		};
	}

	public void Method915_a(string P_0, Color P_1)
	{
		foreach (Control item in field1086_b.GetChildren().OfType<Control>())
		{
			item.QueueFree();
		}
		Label label = Type1419_p.Method14072_A(P_0, 52, P_1, true, 9);
		label.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		label.VerticalAlignment = VerticalAlignment.Center;
		field1086_b.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		label.PivotOffset = field1086_b.Size / 2f;
		label.Scale = new Vector2(0.55f, 0.55f);
		Tween tween = label.CreateTween();
		tween.TweenProperty(label, "scale", new Vector2(1.18f, 1.18f), 0.10999999940395355).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(label, "scale", Vector2.One, 0.14000000059604645).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.TweenInterval(0.75);
		tween.TweenProperty(label, "modulate:a", 0f, 0.30000001192092896);
		tween.TweenCallback(Callable.From(label.QueueFree));
	}

	public void Method916_a(int P_0)
	{
		if (P_0 == field1104_A)
		{
			return;
		}
		bool flag = P_0 > field1104_A;
		field1104_A = P_0;
		field1078_C.Text = ((P_0 >= 2) ? $"Combo: {P_0}x Streak!" : "");
		if (P_0 >= 2 && flag)
		{
			Type1419_p.Method14089_A(field1078_C, 1.2f, 0.2f);
			if (P_0 % 5 == 0)
			{
				Type841_x.Audio?.Method561_A("combo_up", -6f);
			}
		}
	}

	public void Method918_b(string P_0)
	{
		field1081_b.Text = (string.IsNullOrEmpty(P_0) ? "" : ("[center]" + P_0 + "[/center]"));
	}

	public void Method919_C(string P_0)
	{
		field1082_C.Text = (string.IsNullOrEmpty(P_0) ? "" : ("[center][lb]" + Type870_c.Method6855_b("TIPS:").TrimEnd(':') + "[rb]: " + Type1076_Y.Method10137_a(P_0) + "[/center]"));
	}

	public void Method921_c(string P_0)
	{
		field1082_C.Text = (string.IsNullOrEmpty(P_0) ? "" : ("[center]" + Type1076_Y.Method10137_a(P_0) + "[/center]"));
	}

	public void Method922_A(string P_0, Color P_1, Vector2 P_2, int P_3 = 36)
	{
		Label label = Type1419_p.Method14072_A(P_0, P_3, P_1);
		label.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		field1088_c.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		label.ResetSize();
		Vector2 vector = (label.Size = label.GetMinimumSize());
		label.PivotOffset = vector / 2f;
		label.Position = P_2 - vector / 2f;
		label.Scale = new Vector2(0.5f, 0.5f);
		Tween tween = label.CreateTween();
		tween.TweenProperty(label, "scale", Vector2.One, 0.1599999964237213).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.Parallel().TweenProperty(label, "position:y", label.Position.Y - 46f, 0.949999988079071).SetTrans(Tween.TransitionType.Cubic)
			.SetEase(Tween.EaseType.Out);
		tween.TweenProperty(label, "modulate:a", 0f, 0.30000001192092896);
		tween.TweenCallback(Callable.From(label.QueueFree));
	}

	public void Method924_A(string P_0, bool P_1 = false)
	{
		Method927_A(field1090_A, field1093_c, P_0, P_1);
	}

	public static string Method925_D(string P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || sim.BuyHints)
		{
			return Type870_c.Method6859_A("{0} habis. Beli lewat kurir kilat di Laci Part.", Method874_A(P_0, Type1419_p.field13943_E));
		}
		return Type870_c.Method6859_A("{0} habis. Tunda dan belanja dulu, atau panggil kurir kilat.", Method874_A(P_0, Type1419_p.field13943_E));
	}

	public void Method926_a(string P_0, bool P_1 = false)
	{
		Method927_A(field1091_a, field1094_D, P_0, P_1);
	}

	private static void Method927_A(PanelContainer P_0, RichTextLabel P_1, string P_2, bool P_3)
	{
		if (string.IsNullOrEmpty(P_2))
		{
			P_0.Visible = false;
			return;
		}
		P_2 = Type1076_Y.Method10137_a(P_2);
		bool flag = P_0.Visible && P_1.Text == P_2;
		P_1.Text = P_2;
		if (!P_0.Visible)
		{
			P_0.Visible = true;
			Type1419_p.Method14085_A(P_0, 0f, 0.9f, 0.2f);
		}
		if (P_3)
		{
			Type841_x.Audio?.Method561_A("ui_error", -10f);
			if (flag || P_0.Modulate.A > 0.9f)
			{
				Type1419_p.Method14089_A(P_0, 1.06f, 0.2f);
			}
		}
	}

	public void Method928_a(bool P_0)
	{
		Tools.Visible = P_0;
		if (!P_0)
		{
			field1090_A.Visible = false;
		}
	}

	public void Method929_B(bool P_0)
	{
		Drawer.Visible = P_0;
	}

	public void Method930_b(bool P_0)
	{
		field1065_A.Visible = P_0;
	}

	public void Method934_C(bool P_0)
	{
		field1097_A.Visible = P_0;
	}

	public void Method935_g()
	{
		if (!Type1422_Q.AnyOpen && Type841_x.Root != null && !Type841_x.Root.Transitioning)
		{
			new Type1553_c().Method14110_B();
		}
	}

	private Control Method936_a(float P_0, float P_1)
	{
		if (field1101_d != null && GodotObject.IsInstanceValid(field1101_d))
		{
			field1101_d.QueueFree();
		}
		CenterContainer centerContainer = new CenterContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		centerContainer.SetAnchorsPreset(LayoutPreset.TopWide);
		centerContainer.OffsetLeft = 100f;
		centerContainer.OffsetTop = P_0;
		centerContainer.OffsetBottom = P_0 + P_1;
		field1087_C.AddChild(centerContainer, forceReadableName: false, InternalMode.Disabled);
		field1101_d = centerContainer;
		return centerContainer;
	}

	private static void Method937_A(Control P_0, Control P_1, float P_2)
	{
		Type1419_p.Method14085_A(P_1, 0f, 0.8f, 0.24f);
		Tween tween = P_0.CreateTween();
		tween.TweenInterval(P_2);
		tween.TweenProperty(P_0, "modulate:a", 0f, 0.2199999988079071);
		tween.TweenCallback(Callable.From(P_0.QueueFree));
	}

	public void Method938_A(int P_0, int P_1, Type1087_B P_2, float P_3 = 1f, string P_4 = null)
	{
		Control control = Method936_a(84f, 240f);
		Type214_p type214_p = new Type214_p(20, 26);
		control.AddChild(type214_p, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		type214_p.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A((P_1 > 0) ? Type870_c.Method6859_A("LANGKAH {0} DARI {1}", P_0 + 1, P_1) : Type870_c.Method6859_A("LANGKAH {0}", P_0 + 1), 24, Type1419_p.field13943_E, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Method878_A(P_2), 46, Type1419_p.field13956_k, false, HorizontalAlignment.Center, true);
		label.CustomMinimumSize = new Vector2(620f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		Type1093_E type1093_E = Type1082_a.Method10207_C(P_4 ?? P_2.Tool);
		if (type1093_E != null)
		{
			hBoxContainer.AddChild(Method867_A(type1093_E.Icon, 50f, true), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Alat: {0}", Type870_c.Method6855_b(type1093_E.Name)), 28, Type1419_p.field13956_k, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_2.Part);
		if (type1091_D != null)
		{
			if (type1093_E != null)
			{
				hBoxContainer.AddChild(Type1419_p.Method14080_A(18f), forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer.AddChild(Method867_A(Type1082_a.Method10211_E(type1091_D.Id), 50f, false), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Part: {0}", Type870_c.Method6855_b(type1091_D.Name)), 28, Type1419_p.field13956_k, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		bool flag = hBoxContainer.GetChildCount() == 0;
		if (flag)
		{
			StepKind kind = P_2.Kind;
			bool flag2 = ((kind == StepKind.PcPlace || kind == StepKind.PcCable) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Tanpa alat: dengan tangan"), 28, Type1419_p.field13956_k, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		if (hBoxContainer.GetChildCount() > 0)
		{
			vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.Free();
		}
		Method937_A(control, type214_p, P_3);
		Type841_x.Audio?.Method561_A("paper_rustle", -8f);
	}

	public void Method939_A(Type1087_B P_0, float P_1, float P_2 = 1.25f)
	{
		Control control = Method936_a(44f, 300f);
		Type214_p type214_p = new Type214_p(22, 28);
		control.AddChild(type214_p, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		type214_p.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Method878_A(P_0), 24, new Color(Type1419_p.field13956_k, 0.8f), true, HorizontalAlignment.Center);
		label.CustomMinimumSize = new Vector2(520f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14072_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(P_1)), 84, MiniGame.Method5673_c(P_1), true, 11);
		label2.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Skor langkah"), 26, Type1419_p.field13956_k, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Type1459_U field1262_A = new Type1459_U
		{
			field14137_a = true,
			field14140_B = false,
			field14138_A = MiniGame.Method5673_c(P_1),
			field14139_a = new Color(0f, 0f, 0f, 0.5f),
			CustomMinimumSize = new Vector2(220f, 18f),
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		hBoxContainer.AddChild(field1262_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10146_B(P_1), 28, Type1419_p.field13956_k, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field1262_A.Value = 0f;
		field1262_A.CreateTween().TweenMethod(Callable.From(delegate(float value)
		{
			field1262_A.Value = value;
		}), 0f, P_1, 0.44999998807907104).SetDelay(0.15000000596046448)
			.SetTrans(Tween.TransitionType.Cubic)
			.SetEase(Tween.EaseType.Out);
		Method937_A(control, type214_p, P_2);
	}

	public void Method940_H()
	{
		if (field1101_d != null && GodotObject.IsInstanceValid(field1101_d))
		{
			field1101_d.QueueFree();
		}
		field1101_d = null;
	}

	public void Method941_h()
	{
		foreach (HudSlot value in Enum.GetValues(typeof(HudSlot)))
		{
			foreach (Control item in Method895_A(value).GetChildren().OfType<Control>())
			{
				item.QueueFree();
			}
		}
		foreach (Control item2 in World.GetChildren().OfType<Control>())
		{
			item2.QueueFree();
		}
		field1100_A.Clear();
		Method886_b();
		Method918_b(null);
		Method919_C(null);
		Method916_a(0);
		Method924_A(null);
		Method926_a(null);
		Method881_A(false);
		SideGapMm = 1f;
		Method928_a(true);
		Method929_B(true);
		Method930_b(true);
		Drawer.GhostVisible = true;
		if (field1064_A != null)
		{
			field1064_A.PointerLift = Vector2.Zero;
		}
		Drawer.Method1054_D(null);
		if (Drawer.Dragging != null)
		{
			Drawer.Method1065_c();
		}
	}

	public override void _Process(double P_0)
	{
		if (Type976_p.IsMobile)
		{
			Method905_e();
			Method910_G();
			Method908_F();
			Method909_f();
		}
		Method888_c();
		field1102_A -= P_0;
		if (field1102_A <= 0.0)
		{
			field1102_A = 0.2;
			Method894_E();
		}
		else if (field1103_A)
		{
			Type1279_k type1279_k = Type841_x.Sim?.CounterVisit;
			if (type1279_k != null)
			{
				field1096_A.Value = type1279_k.Patience01;
			}
		}
		for (int num = field1100_A.Count - 1; num >= 0; num--)
		{
			var (control, func, func2) = field1100_A[num];
			if (!GodotObject.IsInstanceValid(control) || control.IsQueuedForDeletion())
			{
				field1100_A.RemoveAt(num);
			}
			else
			{
				Method903_A(control, func, func2());
			}
		}
	}

	private void Method943_B(Type863_A P_0)
	{
		Type1308_t resto = P_0.Resto;
		Type1160_T type1160_T = Type1161_t.Method11169_A(resto.Item.DefId);
		int stepIndex = field1064_A.StepIndex;
		Type1087_B[] steps = P_0.Steps;
		bool flag = stepIndex >= steps.Length;
		field1066_A.Text = Type870_c.Method6855_b("PROYEK");
		int num = -1;
		for (int i = resto.StepIndex; i < steps.Length; i++)
		{
			if (num >= 0)
			{
				break;
			}
			num = Type1082_a.Method10218_A(resto.Item.Layers, i);
		}
		Type1159_s type1159_s = ((num >= 0) ? Type1161_t.Method11170_a(resto.Item.Layers[num]) : null);
		object obj;
		if (type1159_s != null)
		{
			Type1218_G sim = Type841_x.Sim;
			obj = ((sim != null && sim.RestoNamesFaults) ? Type870_c.Method6859_A("[b]Kerusakan {0}:[/b] {1}", num + 1, Type870_c.Method6855_b(type1159_s.Fault)) : Type870_c.Method6859_A("[b]Gejala:[/b] {0}", Type870_c.Method6855_b(Type1161_t.Method11173_A(type1160_T, type1159_s))));
		}
		else
		{
			obj = Type870_c.Method6859_A("[b]Gejala:[/b] {0}", Type870_c.Method6855_b("Menyala dan bekerja normal."));
		}
		string text = (string)obj;
		int num2 = Type1218_G.Method12002_A(resto);
		field1067_A.Text = Type870_c.Method6859_A("[b]{0}[/b] ({1})\n{2}\n[b]Fungsi:[/b] {3}  ·  [b]Keaslian:[/b] {4}", type1160_T?.Name ?? "", Type870_c.Method6855_b(type1160_T?.Kind), text, (num2 < 0) ? "-" : (num2 + "%"), resto.Asli + "%");
		field1069_B.Visible = true;
		if (!flag)
		{
			field1068_a.Text = "[b]STEP: " + Type870_c.Method6855_b(steps[stepIndex].Title) + "[/b]";
			field1069_B.Text = Method873_a(Type870_c.Method6855_b(steps[stepIndex].Instruction));
			field1075_a.Text = Type870_c.Method6859_A("Langkah {0}", stepIndex + 1);
		}
		else
		{
			field1068_a.Text = Type870_c.Method6855_b("[b]Restorasi selesai[/b]");
			field1069_B.Text = Type870_c.Method6855_b("Barangnya menyala lagi.");
			field1075_a.Text = Type870_c.Method6859_A("Langkah {0}", steps.Length);
		}
		int num3 = Math.Min(flag ? steps.Length : (stepIndex + 1), steps.Length);
		field1074_A.Visible = num3 <= 9;
		field1074_A.Method1565_A(num3, P_0.StepIndex, (P_0.StepIndex == stepIndex && !flag) ? stepIndex : (-1), P_0.StepScores);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(53)
		{
			new MethodInfo(Type98_A.field1129_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type98_A.field1130_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1131_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("TextureRect"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type98_A.field1132_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("TextureRect"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "path", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "lift", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1133_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1134_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RichTextLabel"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "outline", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1135_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1136_d, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "plain", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1137_E, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "word", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1138_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1139_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1140_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1141_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.PackedStringArray, "items", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1142_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "done", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1143_H, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1144_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1145_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1146_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1147_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1148_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1149_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1150_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1151_L, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1152_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "control", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type98_A.field1153_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1154_m, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type98_A.field1155_N, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "sz", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "finger", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "view", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "safeSide", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "safeTop", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1156_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1157_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1158_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1159_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1160_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Object, "col", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "right", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1161_Q, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "canvasPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1162_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1163_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "combo", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1164_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1165_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1166_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1167_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "screenPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1168_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "error", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1169_U, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1170_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "error", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1171_V, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "pill", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false),
				new PropertyInfo(Variant.Type.Object, "text", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RichTextLabel"), exported: false),
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "error", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1172_v, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1173_W, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1174_w, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1175_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1176_x, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1177_Y, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "top", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1178_y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Object, "panel", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type98_A.field1179_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1180_z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type98_A.field1181_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type98_A.field1129_A && P_1.Count == 1)
		{
			Method864_A(VariantUtils.ConvertTo<BenchScene>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1130_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1131_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<TextureRect>(Method866_A());
			return true;
		}
		if (method == Type98_A.field1132_b && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<TextureRect>(Method867_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type98_A.field1133_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method868_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1134_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<RichTextLabel>(Method869_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type98_A.field1135_D && P_1.Count == 0)
		{
			Method872_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1136_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method873_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1137_E && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method874_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type98_A.field1138_e && P_1.Count == 0)
		{
			Method876_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1139_F && P_1.Count == 1)
		{
			Method881_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1140_f && P_1.Count == 1)
		{
			Method882_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1141_G && P_1.Count == 1)
		{
			Method883_A(VariantUtils.ConvertTo<string[]>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1142_g && P_1.Count == 2)
		{
			Method884_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1143_H && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method885_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1144_h && P_1.Count == 0)
		{
			Method886_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1145_I && P_1.Count == 0)
		{
			Method887_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1146_i && P_1.Count == 0)
		{
			Method888_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1147_J && P_1.Count == 3)
		{
			Method889_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1148_j && P_1.Count == 0)
		{
			Method890_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1149_K && P_1.Count == 0)
		{
			Method893_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1150_k && P_1.Count == 0)
		{
			Method894_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1151_L && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method895_A(VariantUtils.ConvertTo<HudSlot>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1152_l && P_1.Count == 1)
		{
			Method897_A(VariantUtils.ConvertTo<Control>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1153_M && P_1.Count == 1)
		{
			Method898_a(VariantUtils.ConvertTo<HudSlot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1154_m && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method901_a(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1155_N && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method904_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]), VariantUtils.ConvertTo<Vector2>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5])));
			return true;
		}
		if (method == Type98_A.field1156_n && P_1.Count == 0)
		{
			Method905_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1157_O && P_1.Count == 0)
		{
			Method908_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1158_o && P_1.Count == 0)
		{
			Method909_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1159_P && P_1.Count == 0)
		{
			Method910_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1160_p && P_1.Count == 3)
		{
			Method911_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1161_Q && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Key>(Method914_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1162_q && P_1.Count == 2)
		{
			Method915_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1163_R && P_1.Count == 1)
		{
			Method916_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1164_r && P_1.Count == 1)
		{
			Method918_b(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1165_S && P_1.Count == 1)
		{
			Method919_C(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1166_s && P_1.Count == 1)
		{
			Method921_c(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1167_T && P_1.Count == 4)
		{
			Method922_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1168_t && P_1.Count == 2)
		{
			Method924_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1169_U && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method925_D(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1170_u && P_1.Count == 2)
		{
			Method926_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1171_V && P_1.Count == 4)
		{
			Method927_A(VariantUtils.ConvertTo<PanelContainer>(in P_1[0]), VariantUtils.ConvertTo<RichTextLabel>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1172_v && P_1.Count == 1)
		{
			Method928_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1173_W && P_1.Count == 1)
		{
			Method929_B(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1174_w && P_1.Count == 1)
		{
			Method930_b(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1175_X && P_1.Count == 1)
		{
			Method934_C(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1176_x && P_1.Count == 0)
		{
			Method935_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1177_Y && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method936_a(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type98_A.field1178_y && P_1.Count == 3)
		{
			Method937_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1179_Z && P_1.Count == 0)
		{
			Method940_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1180_z && P_1.Count == 0)
		{
			Method941_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1181_aA && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method946_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type98_A.field1131_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<TextureRect>(Method866_A());
			return true;
		}
		if (method == Type98_A.field1132_b && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<TextureRect>(Method867_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type98_A.field1134_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<RichTextLabel>(Method869_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type98_A.field1136_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method873_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1137_E && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method874_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type98_A.field1154_m && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method901_a(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1155_N && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method904_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]), VariantUtils.ConvertTo<Vector2>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5])));
			return true;
		}
		if (method == Type98_A.field1160_p && P_1.Count == 3)
		{
			Method911_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1169_U && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method925_D(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type98_A.field1171_V && P_1.Count == 4)
		{
			Method927_A(VariantUtils.ConvertTo<PanelContainer>(in P_1[0]), VariantUtils.ConvertTo<RichTextLabel>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type98_A.field1178_y && P_1.Count == 3)
		{
			Method937_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type98_A.field1129_A)
		{
			return true;
		}
		if (method == Type98_A.field1130_a)
		{
			return true;
		}
		if (method == Type98_A.field1131_B)
		{
			return true;
		}
		if (method == Type98_A.field1132_b)
		{
			return true;
		}
		if (method == Type98_A.field1133_C)
		{
			return true;
		}
		if (method == Type98_A.field1134_c)
		{
			return true;
		}
		if (method == Type98_A.field1135_D)
		{
			return true;
		}
		if (method == Type98_A.field1136_d)
		{
			return true;
		}
		if (method == Type98_A.field1137_E)
		{
			return true;
		}
		if (method == Type98_A.field1138_e)
		{
			return true;
		}
		if (method == Type98_A.field1139_F)
		{
			return true;
		}
		if (method == Type98_A.field1140_f)
		{
			return true;
		}
		if (method == Type98_A.field1141_G)
		{
			return true;
		}
		if (method == Type98_A.field1142_g)
		{
			return true;
		}
		if (method == Type98_A.field1143_H)
		{
			return true;
		}
		if (method == Type98_A.field1144_h)
		{
			return true;
		}
		if (method == Type98_A.field1145_I)
		{
			return true;
		}
		if (method == Type98_A.field1146_i)
		{
			return true;
		}
		if (method == Type98_A.field1147_J)
		{
			return true;
		}
		if (method == Type98_A.field1148_j)
		{
			return true;
		}
		if (method == Type98_A.field1149_K)
		{
			return true;
		}
		if (method == Type98_A.field1150_k)
		{
			return true;
		}
		if (method == Type98_A.field1151_L)
		{
			return true;
		}
		if (method == Type98_A.field1152_l)
		{
			return true;
		}
		if (method == Type98_A.field1153_M)
		{
			return true;
		}
		if (method == Type98_A.field1154_m)
		{
			return true;
		}
		if (method == Type98_A.field1155_N)
		{
			return true;
		}
		if (method == Type98_A.field1156_n)
		{
			return true;
		}
		if (method == Type98_A.field1157_O)
		{
			return true;
		}
		if (method == Type98_A.field1158_o)
		{
			return true;
		}
		if (method == Type98_A.field1159_P)
		{
			return true;
		}
		if (method == Type98_A.field1160_p)
		{
			return true;
		}
		if (method == Type98_A.field1161_Q)
		{
			return true;
		}
		if (method == Type98_A.field1162_q)
		{
			return true;
		}
		if (method == Type98_A.field1163_R)
		{
			return true;
		}
		if (method == Type98_A.field1164_r)
		{
			return true;
		}
		if (method == Type98_A.field1165_S)
		{
			return true;
		}
		if (method == Type98_A.field1166_s)
		{
			return true;
		}
		if (method == Type98_A.field1167_T)
		{
			return true;
		}
		if (method == Type98_A.field1168_t)
		{
			return true;
		}
		if (method == Type98_A.field1169_U)
		{
			return true;
		}
		if (method == Type98_A.field1170_u)
		{
			return true;
		}
		if (method == Type98_A.field1171_V)
		{
			return true;
		}
		if (method == Type98_A.field1172_v)
		{
			return true;
		}
		if (method == Type98_A.field1173_W)
		{
			return true;
		}
		if (method == Type98_A.field1174_w)
		{
			return true;
		}
		if (method == Type98_A.field1175_X)
		{
			return true;
		}
		if (method == Type98_A.field1176_x)
		{
			return true;
		}
		if (method == Type98_A.field1177_Y)
		{
			return true;
		}
		if (method == Type98_A.field1178_y)
		{
			return true;
		}
		if (method == Type98_A.field1179_Z)
		{
			return true;
		}
		if (method == Type98_A.field1180_z)
		{
			return true;
		}
		if (method == Type98_A.field1181_aA)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type99_a.field1182_A)
		{
			Tools = VariantUtils.ConvertTo<Type110_I>(in value);
			return true;
		}
		if (name == Type99_a.field1183_a)
		{
			Drawer = VariantUtils.ConvertTo<Type116_i>(in value);
			return true;
		}
		if (name == Type99_a.field1184_B)
		{
			World = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1188_D)
		{
			SideGapMm = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type99_a.field1195_g)
		{
			field1064_A = VariantUtils.ConvertTo<BenchScene>(in value);
			return true;
		}
		if (name == Type99_a.field1196_H)
		{
			field1065_A = VariantUtils.ConvertTo<Type1441_S>(in value);
			return true;
		}
		if (name == Type99_a.field1197_h)
		{
			field1066_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type99_a.field1198_I)
		{
			field1067_A = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1199_i)
		{
			field1068_a = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1200_J)
		{
			field1069_B = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1201_j)
		{
			field1070_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1202_K)
		{
			field1071_a = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1203_k)
		{
			field1072_B = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1204_L)
		{
			field1073_b = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1205_l)
		{
			field1074_A = VariantUtils.ConvertTo<Type194_N>(in value);
			return true;
		}
		if (name == Type99_a.field1206_M)
		{
			field1075_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type99_a.field1207_m)
		{
			field1076_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type99_a.field1208_N)
		{
			field1077_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type99_a.field1209_n)
		{
			field1078_C = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type99_a.field1210_O)
		{
			field1079_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1211_o)
		{
			field1080_B = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1212_P)
		{
			field1081_b = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1213_p)
		{
			field1082_C = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1214_Q)
		{
			field1083_A = VariantUtils.ConvertTo<CenterContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1215_q)
		{
			field1084_a = VariantUtils.ConvertTo<CenterContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1216_R)
		{
			field1085_B = VariantUtils.ConvertTo<CenterContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1217_r)
		{
			field1086_b = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1218_S)
		{
			field1087_C = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1219_s)
		{
			field1088_c = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1220_T)
		{
			field1089_D = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1221_t)
		{
			field1090_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1222_U)
		{
			field1091_a = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1223_u)
		{
			field1092_B = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1224_V)
		{
			field1093_c = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1225_v)
		{
			field1094_D = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == Type99_a.field1226_W)
		{
			field1095_c = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type99_a.field1227_w)
		{
			field1096_A = VariantUtils.ConvertTo<Type1459_U>(in value);
			return true;
		}
		if (name == Type99_a.field1228_X)
		{
			field1097_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type99_a.field1229_x)
		{
			field1098_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type99_a.field1230_Y)
		{
			field1101_d = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1231_y)
		{
			field1102_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type99_a.field1232_Z)
		{
			field1103_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type99_a.field1233_z)
		{
			field1104_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type99_a.field1234_aA)
		{
			field1105_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type99_a.field1235_aa)
		{
			field1106_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type99_a.field1236_aB)
		{
			field1108_C = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1237_ab)
		{
			field1111_B = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type99_a.field1238_aC)
		{
			field1113_E = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1239_ac)
		{
			field1114_e = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1240_aD)
		{
			field1115_F = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type99_a.field1241_ad)
		{
			field1116_A = VariantUtils.ConvertTo<MarginContainer>(in value);
			return true;
		}
		if (name == Type99_a.field1242_aE)
		{
			field1117_A = VariantUtils.ConvertTo<Vector4>(in value);
			return true;
		}
		if (name == Type99_a.field1243_ae)
		{
			field1122_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type99_a.field1244_aF)
		{
			field1123_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type99_a.field1245_af)
		{
			field1124_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type99_a.field1246_aG)
		{
			field1126_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type99_a.field1247_ag)
		{
			field1127_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type99_a.field1182_A)
		{
			value = VariantUtils.CreateFrom<Type110_I>(Tools);
			return true;
		}
		if (name == Type99_a.field1183_a)
		{
			value = VariantUtils.CreateFrom<Type116_i>(Drawer);
			return true;
		}
		if (name == Type99_a.field1184_B)
		{
			value = VariantUtils.CreateFrom<Control>(World);
			return true;
		}
		if (name == Type99_a.field1185_b)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(PauseButton);
			return true;
		}
		bool from;
		if (name == Type99_a.field1186_C)
		{
			from = AlertShown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type99_a.field1187_c)
		{
			from = AlertDismissed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type99_a.field1188_D)
		{
			from2 = SideGapMm;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type99_a.field1189_d)
		{
			value = VariantUtils.CreateFrom<int>(Combo);
			return true;
		}
		if (name == Type99_a.field1190_E)
		{
			value = VariantUtils.CreateFrom<RichTextLabel>(TipLabel);
			return true;
		}
		if (name == Type99_a.field1191_e)
		{
			value = VariantUtils.CreateFrom<Vector2>(PopupAnchor);
			return true;
		}
		if (name == Type99_a.field1192_F)
		{
			from2 = NoteRight;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type99_a.field1193_f)
		{
			from2 = TopSlotBottom;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type99_a.field1194_G)
		{
			from2 = BottomLinesTop;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type99_a.field1195_g)
		{
			value = VariantUtils.CreateFrom(in field1064_A);
			return true;
		}
		if (name == Type99_a.field1196_H)
		{
			value = VariantUtils.CreateFrom(in field1065_A);
			return true;
		}
		if (name == Type99_a.field1197_h)
		{
			value = VariantUtils.CreateFrom(in field1066_A);
			return true;
		}
		if (name == Type99_a.field1198_I)
		{
			value = VariantUtils.CreateFrom(in field1067_A);
			return true;
		}
		if (name == Type99_a.field1199_i)
		{
			value = VariantUtils.CreateFrom(in field1068_a);
			return true;
		}
		if (name == Type99_a.field1200_J)
		{
			value = VariantUtils.CreateFrom(in field1069_B);
			return true;
		}
		if (name == Type99_a.field1201_j)
		{
			value = VariantUtils.CreateFrom(in field1070_A);
			return true;
		}
		if (name == Type99_a.field1202_K)
		{
			value = VariantUtils.CreateFrom(in field1071_a);
			return true;
		}
		if (name == Type99_a.field1203_k)
		{
			value = VariantUtils.CreateFrom(in field1072_B);
			return true;
		}
		if (name == Type99_a.field1204_L)
		{
			value = VariantUtils.CreateFrom(in field1073_b);
			return true;
		}
		if (name == Type99_a.field1205_l)
		{
			value = VariantUtils.CreateFrom(in field1074_A);
			return true;
		}
		if (name == Type99_a.field1206_M)
		{
			value = VariantUtils.CreateFrom(in field1075_a);
			return true;
		}
		if (name == Type99_a.field1207_m)
		{
			value = VariantUtils.CreateFrom(in field1076_B);
			return true;
		}
		if (name == Type99_a.field1208_N)
		{
			value = VariantUtils.CreateFrom(in field1077_b);
			return true;
		}
		if (name == Type99_a.field1209_n)
		{
			value = VariantUtils.CreateFrom(in field1078_C);
			return true;
		}
		if (name == Type99_a.field1210_O)
		{
			value = VariantUtils.CreateFrom(in field1079_a);
			return true;
		}
		if (name == Type99_a.field1211_o)
		{
			value = VariantUtils.CreateFrom(in field1080_B);
			return true;
		}
		if (name == Type99_a.field1212_P)
		{
			value = VariantUtils.CreateFrom(in field1081_b);
			return true;
		}
		if (name == Type99_a.field1213_p)
		{
			value = VariantUtils.CreateFrom(in field1082_C);
			return true;
		}
		if (name == Type99_a.field1214_Q)
		{
			value = VariantUtils.CreateFrom(in field1083_A);
			return true;
		}
		if (name == Type99_a.field1215_q)
		{
			value = VariantUtils.CreateFrom(in field1084_a);
			return true;
		}
		if (name == Type99_a.field1216_R)
		{
			value = VariantUtils.CreateFrom(in field1085_B);
			return true;
		}
		if (name == Type99_a.field1217_r)
		{
			value = VariantUtils.CreateFrom(in field1086_b);
			return true;
		}
		if (name == Type99_a.field1218_S)
		{
			value = VariantUtils.CreateFrom(in field1087_C);
			return true;
		}
		if (name == Type99_a.field1219_s)
		{
			value = VariantUtils.CreateFrom(in field1088_c);
			return true;
		}
		if (name == Type99_a.field1220_T)
		{
			value = VariantUtils.CreateFrom(in field1089_D);
			return true;
		}
		if (name == Type99_a.field1221_t)
		{
			value = VariantUtils.CreateFrom(in field1090_A);
			return true;
		}
		if (name == Type99_a.field1222_U)
		{
			value = VariantUtils.CreateFrom(in field1091_a);
			return true;
		}
		if (name == Type99_a.field1223_u)
		{
			value = VariantUtils.CreateFrom(in field1092_B);
			return true;
		}
		if (name == Type99_a.field1224_V)
		{
			value = VariantUtils.CreateFrom(in field1093_c);
			return true;
		}
		if (name == Type99_a.field1225_v)
		{
			value = VariantUtils.CreateFrom(in field1094_D);
			return true;
		}
		if (name == Type99_a.field1226_W)
		{
			value = VariantUtils.CreateFrom(in field1095_c);
			return true;
		}
		if (name == Type99_a.field1227_w)
		{
			value = VariantUtils.CreateFrom(in field1096_A);
			return true;
		}
		if (name == Type99_a.field1228_X)
		{
			value = VariantUtils.CreateFrom(in field1097_A);
			return true;
		}
		if (name == Type99_a.field1229_x)
		{
			value = VariantUtils.CreateFrom(in field1098_a);
			return true;
		}
		if (name == Type99_a.field1230_Y)
		{
			value = VariantUtils.CreateFrom(in field1101_d);
			return true;
		}
		if (name == Type99_a.field1231_y)
		{
			value = VariantUtils.CreateFrom(in field1102_A);
			return true;
		}
		if (name == Type99_a.field1232_Z)
		{
			value = VariantUtils.CreateFrom(in field1103_A);
			return true;
		}
		if (name == Type99_a.field1233_z)
		{
			value = VariantUtils.CreateFrom(in field1104_A);
			return true;
		}
		if (name == Type99_a.field1234_aA)
		{
			value = VariantUtils.CreateFrom(in field1105_A);
			return true;
		}
		if (name == Type99_a.field1235_aa)
		{
			value = VariantUtils.CreateFrom(in field1106_a);
			return true;
		}
		if (name == Type99_a.field1236_aB)
		{
			value = VariantUtils.CreateFrom(in field1108_C);
			return true;
		}
		if (name == Type99_a.field1237_ab)
		{
			value = VariantUtils.CreateFrom(in field1111_B);
			return true;
		}
		if (name == Type99_a.field1238_aC)
		{
			value = VariantUtils.CreateFrom(in field1113_E);
			return true;
		}
		if (name == Type99_a.field1239_ac)
		{
			value = VariantUtils.CreateFrom(in field1114_e);
			return true;
		}
		if (name == Type99_a.field1240_aD)
		{
			value = VariantUtils.CreateFrom(in field1115_F);
			return true;
		}
		if (name == Type99_a.field1241_ad)
		{
			value = VariantUtils.CreateFrom(in field1116_A);
			return true;
		}
		if (name == Type99_a.field1242_aE)
		{
			value = VariantUtils.CreateFrom(in field1117_A);
			return true;
		}
		if (name == Type99_a.field1243_ae)
		{
			value = VariantUtils.CreateFrom(in field1122_e);
			return true;
		}
		if (name == Type99_a.field1244_aF)
		{
			value = VariantUtils.CreateFrom(in field1123_F);
			return true;
		}
		if (name == Type99_a.field1245_af)
		{
			value = VariantUtils.CreateFrom(in field1124_a);
			return true;
		}
		if (name == Type99_a.field1246_aG)
		{
			value = VariantUtils.CreateFrom(in field1126_f);
			return true;
		}
		if (name == Type99_a.field1247_ag)
		{
			value = VariantUtils.CreateFrom(in field1127_G);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type99_a.field1182_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1183_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1184_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1195_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1196_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1197_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1198_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1199_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1200_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1201_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1202_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1203_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1204_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1205_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1206_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1207_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1208_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1209_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1210_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1211_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1212_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1213_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1214_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1215_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1216_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1217_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1218_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1219_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1220_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1221_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1222_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1223_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1224_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1225_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1226_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1227_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1228_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1229_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1185_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1230_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1231_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type99_a.field1232_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type99_a.field1186_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type99_a.field1233_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type99_a.field1234_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type99_a.field1235_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1236_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1237_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type99_a.field1187_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1238_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1239_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1240_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1241_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector4, Type99_a.field1242_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1188_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1243_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1244_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type99_a.field1245_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1246_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1247_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type99_a.field1189_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type99_a.field1190_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type99_a.field1191_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1192_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1193_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type99_a.field1194_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type99_a.field1182_A, Variant.From<Type110_I>(Tools));
		P_0.AddProperty(Type99_a.field1183_a, Variant.From<Type116_i>(Drawer));
		P_0.AddProperty(Type99_a.field1184_B, Variant.From<Control>(World));
		P_0.AddProperty(Type99_a.field1188_D, Variant.From<float>(SideGapMm));
		P_0.AddProperty(Type99_a.field1195_g, Variant.From(in field1064_A));
		P_0.AddProperty(Type99_a.field1196_H, Variant.From(in field1065_A));
		P_0.AddProperty(Type99_a.field1197_h, Variant.From(in field1066_A));
		P_0.AddProperty(Type99_a.field1198_I, Variant.From(in field1067_A));
		P_0.AddProperty(Type99_a.field1199_i, Variant.From(in field1068_a));
		P_0.AddProperty(Type99_a.field1200_J, Variant.From(in field1069_B));
		P_0.AddProperty(Type99_a.field1201_j, Variant.From(in field1070_A));
		P_0.AddProperty(Type99_a.field1202_K, Variant.From(in field1071_a));
		P_0.AddProperty(Type99_a.field1203_k, Variant.From(in field1072_B));
		P_0.AddProperty(Type99_a.field1204_L, Variant.From(in field1073_b));
		P_0.AddProperty(Type99_a.field1205_l, Variant.From(in field1074_A));
		P_0.AddProperty(Type99_a.field1206_M, Variant.From(in field1075_a));
		P_0.AddProperty(Type99_a.field1207_m, Variant.From(in field1076_B));
		P_0.AddProperty(Type99_a.field1208_N, Variant.From(in field1077_b));
		P_0.AddProperty(Type99_a.field1209_n, Variant.From(in field1078_C));
		P_0.AddProperty(Type99_a.field1210_O, Variant.From(in field1079_a));
		P_0.AddProperty(Type99_a.field1211_o, Variant.From(in field1080_B));
		P_0.AddProperty(Type99_a.field1212_P, Variant.From(in field1081_b));
		P_0.AddProperty(Type99_a.field1213_p, Variant.From(in field1082_C));
		P_0.AddProperty(Type99_a.field1214_Q, Variant.From(in field1083_A));
		P_0.AddProperty(Type99_a.field1215_q, Variant.From(in field1084_a));
		P_0.AddProperty(Type99_a.field1216_R, Variant.From(in field1085_B));
		P_0.AddProperty(Type99_a.field1217_r, Variant.From(in field1086_b));
		P_0.AddProperty(Type99_a.field1218_S, Variant.From(in field1087_C));
		P_0.AddProperty(Type99_a.field1219_s, Variant.From(in field1088_c));
		P_0.AddProperty(Type99_a.field1220_T, Variant.From(in field1089_D));
		P_0.AddProperty(Type99_a.field1221_t, Variant.From(in field1090_A));
		P_0.AddProperty(Type99_a.field1222_U, Variant.From(in field1091_a));
		P_0.AddProperty(Type99_a.field1223_u, Variant.From(in field1092_B));
		P_0.AddProperty(Type99_a.field1224_V, Variant.From(in field1093_c));
		P_0.AddProperty(Type99_a.field1225_v, Variant.From(in field1094_D));
		P_0.AddProperty(Type99_a.field1226_W, Variant.From(in field1095_c));
		P_0.AddProperty(Type99_a.field1227_w, Variant.From(in field1096_A));
		P_0.AddProperty(Type99_a.field1228_X, Variant.From(in field1097_A));
		P_0.AddProperty(Type99_a.field1229_x, Variant.From(in field1098_a));
		P_0.AddProperty(Type99_a.field1230_Y, Variant.From(in field1101_d));
		P_0.AddProperty(Type99_a.field1231_y, Variant.From(in field1102_A));
		P_0.AddProperty(Type99_a.field1232_Z, Variant.From(in field1103_A));
		P_0.AddProperty(Type99_a.field1233_z, Variant.From(in field1104_A));
		P_0.AddProperty(Type99_a.field1234_aA, Variant.From(in field1105_A));
		P_0.AddProperty(Type99_a.field1235_aa, Variant.From(in field1106_a));
		P_0.AddProperty(Type99_a.field1236_aB, Variant.From(in field1108_C));
		P_0.AddProperty(Type99_a.field1237_ab, Variant.From(in field1111_B));
		P_0.AddProperty(Type99_a.field1238_aC, Variant.From(in field1113_E));
		P_0.AddProperty(Type99_a.field1239_ac, Variant.From(in field1114_e));
		P_0.AddProperty(Type99_a.field1240_aD, Variant.From(in field1115_F));
		P_0.AddProperty(Type99_a.field1241_ad, Variant.From(in field1116_A));
		P_0.AddProperty(Type99_a.field1242_aE, Variant.From(in field1117_A));
		P_0.AddProperty(Type99_a.field1243_ae, Variant.From(in field1122_e));
		P_0.AddProperty(Type99_a.field1244_aF, Variant.From(in field1123_F));
		P_0.AddProperty(Type99_a.field1245_af, Variant.From(in field1124_a));
		P_0.AddProperty(Type99_a.field1246_aG, Variant.From(in field1126_f));
		P_0.AddProperty(Type99_a.field1247_ag, Variant.From(in field1127_G));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type99_a.field1182_A, out var value))
		{
			Tools = value.As<Type110_I>();
		}
		if (P_0.TryGetProperty(Type99_a.field1183_a, out var value2))
		{
			Drawer = value2.As<Type116_i>();
		}
		if (P_0.TryGetProperty(Type99_a.field1184_B, out var value3))
		{
			World = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1188_D, out var value4))
		{
			SideGapMm = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type99_a.field1195_g, out var value5))
		{
			field1064_A = value5.As<BenchScene>();
		}
		if (P_0.TryGetProperty(Type99_a.field1196_H, out var value6))
		{
			field1065_A = value6.As<Type1441_S>();
		}
		if (P_0.TryGetProperty(Type99_a.field1197_h, out var value7))
		{
			field1066_A = value7.As<Label>();
		}
		if (P_0.TryGetProperty(Type99_a.field1198_I, out var value8))
		{
			field1067_A = value8.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1199_i, out var value9))
		{
			field1068_a = value9.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1200_J, out var value10))
		{
			field1069_B = value10.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1201_j, out var value11))
		{
			field1070_A = value11.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1202_K, out var value12))
		{
			field1071_a = value12.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1203_k, out var value13))
		{
			field1072_B = value13.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1204_L, out var value14))
		{
			field1073_b = value14.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1205_l, out var value15))
		{
			field1074_A = value15.As<Type194_N>();
		}
		if (P_0.TryGetProperty(Type99_a.field1206_M, out var value16))
		{
			field1075_a = value16.As<Label>();
		}
		if (P_0.TryGetProperty(Type99_a.field1207_m, out var value17))
		{
			field1076_B = value17.As<Label>();
		}
		if (P_0.TryGetProperty(Type99_a.field1208_N, out var value18))
		{
			field1077_b = value18.As<Label>();
		}
		if (P_0.TryGetProperty(Type99_a.field1209_n, out var value19))
		{
			field1078_C = value19.As<Label>();
		}
		if (P_0.TryGetProperty(Type99_a.field1210_O, out var value20))
		{
			field1079_a = value20.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1211_o, out var value21))
		{
			field1080_B = value21.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1212_P, out var value22))
		{
			field1081_b = value22.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1213_p, out var value23))
		{
			field1082_C = value23.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1214_Q, out var value24))
		{
			field1083_A = value24.As<CenterContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1215_q, out var value25))
		{
			field1084_a = value25.As<CenterContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1216_R, out var value26))
		{
			field1085_B = value26.As<CenterContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1217_r, out var value27))
		{
			field1086_b = value27.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1218_S, out var value28))
		{
			field1087_C = value28.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1219_s, out var value29))
		{
			field1088_c = value29.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1220_T, out var value30))
		{
			field1089_D = value30.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1221_t, out var value31))
		{
			field1090_A = value31.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1222_U, out var value32))
		{
			field1091_a = value32.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1223_u, out var value33))
		{
			field1092_B = value33.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1224_V, out var value34))
		{
			field1093_c = value34.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1225_v, out var value35))
		{
			field1094_D = value35.As<RichTextLabel>();
		}
		if (P_0.TryGetProperty(Type99_a.field1226_W, out var value36))
		{
			field1095_c = value36.As<Label>();
		}
		if (P_0.TryGetProperty(Type99_a.field1227_w, out var value37))
		{
			field1096_A = value37.As<Type1459_U>();
		}
		if (P_0.TryGetProperty(Type99_a.field1228_X, out var value38))
		{
			field1097_A = value38.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type99_a.field1229_x, out var value39))
		{
			field1098_a = value39.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type99_a.field1230_Y, out var value40))
		{
			field1101_d = value40.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1231_y, out var value41))
		{
			field1102_A = value41.As<double>();
		}
		if (P_0.TryGetProperty(Type99_a.field1232_Z, out var value42))
		{
			field1103_A = value42.As<bool>();
		}
		if (P_0.TryGetProperty(Type99_a.field1233_z, out var value43))
		{
			field1104_A = value43.As<int>();
		}
		if (P_0.TryGetProperty(Type99_a.field1234_aA, out var value44))
		{
			field1105_A = value44.As<string>();
		}
		if (P_0.TryGetProperty(Type99_a.field1235_aa, out var value45))
		{
			field1106_a = value45.As<string>();
		}
		if (P_0.TryGetProperty(Type99_a.field1236_aB, out var value46))
		{
			field1108_C = value46.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1237_ab, out var value47))
		{
			field1111_B = value47.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type99_a.field1238_aC, out var value48))
		{
			field1113_E = value48.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1239_ac, out var value49))
		{
			field1114_e = value49.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1240_aD, out var value50))
		{
			field1115_F = value50.As<Control>();
		}
		if (P_0.TryGetProperty(Type99_a.field1241_ad, out var value51))
		{
			field1116_A = value51.As<MarginContainer>();
		}
		if (P_0.TryGetProperty(Type99_a.field1242_aE, out var value52))
		{
			field1117_A = value52.As<Vector4>();
		}
		if (P_0.TryGetProperty(Type99_a.field1243_ae, out var value53))
		{
			field1122_e = value53.As<float>();
		}
		if (P_0.TryGetProperty(Type99_a.field1244_aF, out var value54))
		{
			field1123_F = value54.As<float>();
		}
		if (P_0.TryGetProperty(Type99_a.field1245_af, out var value55))
		{
			field1124_a = value55.As<bool>();
		}
		if (P_0.TryGetProperty(Type99_a.field1246_aG, out var value56))
		{
			field1126_f = value56.As<float>();
		}
		if (P_0.TryGetProperty(Type99_a.field1247_ag, out var value57))
		{
			field1127_G = value57.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method955_I()
	{
		field1076_B.AddThemeColorOverride("font_color", Type1419_p.field13939_C);
	}

	[CompilerGenerated]
	private static void Method956_A(Control P_0, bool P_1, ref Type105_d P_2)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return;
		}
		Rect2 rect = Method901_a(P_0);
		if (!(rect.Size.X < 2f) && !(rect.Size.Y < 2f) && !(rect.End.Y < P_2.field1258_A) && !(rect.Position.Y > P_2.field1259_a))
		{
			if (P_1)
			{
				P_2.field1260_B = Mathf.Max(P_2.field1260_B, rect.End.X);
			}
			else
			{
				P_2.field1261_b = Mathf.Min(P_2.field1261_b, rect.Position.X);
			}
		}
	}
}
