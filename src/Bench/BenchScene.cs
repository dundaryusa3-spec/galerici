using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_E;
using Recovered_F;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_f;
using Recovered_g;
using ServisJaya;

namespace Recovered_A;

[ScriptPath("res://src/Bench/BenchScene.cs")]
public class BenchScene : Node3D
{
	public enum Phase
	{
		Starting,
		Intro,
		WaitTool,
		WaitPart,
		Playing,
		Result,
		Report,
		Closing,
		Free
	}

	public class Type169_a : MethodName
	{
		public static readonly StringName field1608_A = "OnSuspendPressed";

		public static readonly StringName field1609_a = "OnServePressed";

		public static readonly StringName field1610_B = "_ExitTree";

		public static readonly StringName field1611_b = "BuildWorld";

		public static readonly StringName field1612_C = "DressDesk";

		public static readonly StringName field1613_c = "WarmZoom";

		public static readonly StringName field1614_D = "WarmLampTube";

		public static readonly StringName field1615_d = "BuildFallbackDesk";

		public static readonly StringName field1616_E = "BuildDevice";

		public static readonly StringName field1617_e = "FitDevice";

		public static readonly StringName field1618_F = "FootprintWidth";

		public static readonly StringName field1619_f = "Shake";

		public static readonly StringName field1620_G = "PanBy";

		public static readonly StringName field1621_g = "ClampZoomPoint";

		public static readonly StringName field1622_H = "UpdateNearFade";

		public static readonly StringName field1623_h = "UpdateZoomTouch";

		public static readonly StringName field1624_I = "UpdateCamera";

		public static readonly StringName field1625_i = "DeskPoint";

		public static readonly StringName field1626_J = "ScreenOf";

		public static readonly StringName field1627_j = "MouseOnDeskLocal";

		public static readonly StringName field1628_K = "SelectTool";

		public static readonly StringName field1629_k = "RequireTool";

		public static readonly StringName field1630_L = "UpdateToolHint";

		public static readonly StringName field1631_l = "SetPhase";

		public static readonly StringName field1632_M = "ApplyCompletedStep";

		public static readonly StringName field1633_m = "StartStep";

		public static readonly StringName field1634_N = "CheckGates";

		public static readonly StringName field1635_n = "BeginGame";

		public static readonly StringName field1636_O = "OnGameCompleted";

		public static readonly StringName field1637_o = "CleanupAfterGame";

		public static readonly StringName field1638_P = "DefaultHands";

		public static readonly StringName field1639_p = "EndGame";

		public static readonly StringName field1640_Q = "StopGame";

		public static readonly StringName field1641_q = "FreeGame";

		public static readonly StringName field1642_R = "TrackLoop";

		public static readonly StringName field1643_r = "CompleteStepNow";

		public static readonly StringName field1644_S = "Suspend";

		public static readonly StringName field1645_s = "OpenReport";

		public static readonly StringName field1646_T = "RestartAfterRetry";

		public static readonly StringName field1647_t = "FinishRepair";

		public static readonly StringName field1648_U = "_Process";

		public static readonly StringName field1649_u = "_Input";

		public static readonly StringName field1650_V = "_UnhandledInput";

		public static readonly StringName field1651_v = "MoveDeviceAside";

		public static readonly StringName field1652_W = "BringProp";

		public static readonly StringName field1653_w = "PropPoint";

		public static readonly StringName field1654_X = "RemoveProp";

		public static readonly StringName field1655_x = "TrayBench";

		public static readonly StringName field1656_Y = "ToLocalBox";

		public static readonly StringName field1657_y = "TrayCenter";

		public static readonly StringName field1658_Z = "EnsureTray";

		public static readonly StringName field1659_z = "NextTraySpot";

		public static readonly StringName field1660_aA = "DiscardToTray";

		public static readonly StringName field1661_aa = "TrayItem";

		public static readonly StringName field1662_aB = "RemoveTrayItem";

		public static readonly StringName field1663_ab = "ReturnFromTray";

		public static readonly StringName field1664_aC = "BeginFree";

		public static readonly StringName field1665_ac = "SyncFreeTray";

		public static readonly StringName field1666_aD = "EnterFree";

		public static readonly StringName field1667_ad = "OnCancelPressed";

		public static readonly StringName field1668_aE = "CancelFreeAction";

		public static readonly StringName field1669_ae = "OpenFreeReport";
	}

	public class Type170_B : PropertyName
	{
		public static readonly StringName field1670_A = "Hud";

		public static readonly StringName field1671_a = "Hands";

		public static readonly StringName field1672_B = "Fx";

		public static readonly StringName field1673_b = "Camera";

		public static readonly StringName field1674_C = "Multimeter";

		public static readonly StringName field1675_c = "DeviceHolder";

		public static readonly StringName field1676_D = "DeviceRoot";

		public static readonly StringName field1677_d = "Game";

		public static readonly StringName field1678_E = "State";

		public static readonly StringName field1679_e = "StepIndex";

		public static readonly StringName field1680_F = "CurrentTool";

		public static readonly StringName field1681_f = "RequiredTool";

		public static readonly StringName field1682_G = "ToolOk";

		public static readonly StringName field1683_g = "CanSuspend";

		public static readonly StringName field1684_H = "MouseScreen";

		public static readonly StringName field1685_h = "PointerLift";

		public static readonly StringName field1686_I = "WorkScreen";

		public static readonly StringName field1687_i = "MouseDown";

		public static readonly StringName field1688_J = "MouseOverUi";

		public static readonly StringName field1689_j = "PointerOnDesk";

		public static readonly StringName field1690_K = "ZoomEnabled";

		public static readonly StringName field1691_k = "Zoom";

		public static readonly StringName field1692_L = "WallGlass";

		public static readonly StringName field1693_l = "CameraSettled";

		public static readonly StringName field1694_M = "NearFadeSurfaces";

		public static readonly StringName field1695_m = "WorkHeight";

		public static readonly StringName field1696_N = "DeviceAside";

		public static readonly StringName field1697_n = "IsFree";

		public static readonly StringName field1698_O = "CardTimeScale";

		public static readonly StringName field1699_o = "_props";

		public static readonly StringName field1700_P = "_gameHolder";

		public static readonly StringName field1701_p = "_tray";

		public static readonly StringName field1702_Q = "_key";

		public static readonly StringName field1703_q = "_closing";

		public static readonly StringName field1704_R = "_finishPending";

		public static readonly StringName field1705_r = "_built";

		public static readonly StringName field1706_S = "_phaseTime";

		public static readonly StringName field1707_s = "_deviceAside";

		public static readonly StringName field1708_T = "_deviceTween";

		public static readonly StringName field1709_t = "_trayCount";

		public static readonly StringName field1710_U = "_trayRoot";

		public static readonly StringName field1711_u = "_bigCursor";

		public static readonly StringName field1712_V = "_upFrames";

		public static readonly StringName field1713_v = "_camPos";

		public static readonly StringName field1714_W = "_camTarget";

		public static readonly StringName field1715_w = "_focusPoint";

		public static readonly StringName field1716_X = "_focusAmount";

		public static readonly StringName field1717_x = "_focusNow";

		public static readonly StringName field1718_Y = "_trauma";

		public static readonly StringName field1719_y = "_camTime";

		public static readonly StringName field1720_Z = "_camIntro";

		public static readonly StringName field1721_z = "_focusSmoothed";

		public static readonly StringName field1722_aA = "_zoom";

		public static readonly StringName field1723_aa = "_zoomNow";

		public static readonly StringName field1724_aB = "_glassShown";

		public static readonly StringName field1725_ab = "_zoomPoint";

		public static readonly StringName field1726_aC = "_zoomPointNow";

		public static readonly StringName field1727_ac = "_pinchDist";

		public static readonly StringName field1728_aD = "_pinchMid";

		public static readonly StringName field1729_ad = "_nearFadeOn";

		public static readonly StringName field1730_aE = "_nearFadeAt";

		public static readonly StringName field1731_ae = "_pcShift";

		public static readonly StringName field1732_aF = "_workHeight";

		public static readonly StringName field1733_af = "_restartPending";
	}

	public class Type171_b : SignalName
	{
	}

	public const float field1522_A = -200f;

	[CompilerGenerated]
	private Type863_A field1523_A;

	[CompilerGenerated]
	private Type73_F field1524_A;

	[CompilerGenerated]
	private BenchHud field1525_A;

	[CompilerGenerated]
	private BenchHands field1526_A;

	[CompilerGenerated]
	private BenchFx field1527_A;

	[CompilerGenerated]
	private Type256_U field1528_A;

	[CompilerGenerated]
	private Type129_K field1529_A;

	[CompilerGenerated]
	private Camera3D field1530_A;

	[CompilerGenerated]
	private Type161_L field1531_A;

	[CompilerGenerated]
	private Node3D field1532_A;

	[CompilerGenerated]
	private Node3D field1533_a;

	[CompilerGenerated]
	private MiniGame field1534_A;

	private Type130_X field1535_A;

	[CompilerGenerated]
	private Phase field1536_A;

	[CompilerGenerated]
	private int field1537_A;

	[CompilerGenerated]
	private string field1538_A;

	[CompilerGenerated]
	private string field1539_a;

	[CompilerGenerated]
	private Action<Phase> field1540_A;

	[CompilerGenerated]
	private Action<string> field1541_A;

	[CompilerGenerated]
	private Vector2 field1542_A;

	[CompilerGenerated]
	private Vector2 field1543_a;

	[CompilerGenerated]
	private bool field1544_A;

	[CompilerGenerated]
	private Vector2? field1545_A;

	public float field1546_a = 1f;

	private Node3D field1547_B;

	private Node3D field1548_b;

	private Node3D field1549_C;

	private DirectionalLight3D field1550_A;

	private bool field1551_a;

	private bool field1552_B;

	private bool field1553_b;

	private float field1554_B;

	private readonly HashSet<string> field1555_A = new HashSet<string>();

	private readonly List<Node3D> field1556_A = new List<Node3D>();

	private bool field1557_C;

	private Tween field1558_A;

	private int field1559_a;

	private Random field1560_A = new Random(7);

	private readonly Dictionary<Node3D, Node3D> field1561_A = new Dictionary<Node3D, Node3D>();

	private Node3D field1562_c;

	private float field1563_b = float.MaxValue;

	private int field1564_B;

	private Vector3 field1565_A;

	private Vector3 field1566_a;

	private Vector3 field1567_B;

	private float field1568_C;

	private float field1569_c;

	private float field1570_D;

	private float field1571_d;

	private float field1572_E = 1f;

	private Vector3 field1573_b;

	public const float field1574_e = 0.264f;

	public static Vector3 field1575_C = new Vector3(0.02f, 0.7f, 0.14f);

	public static Vector3 field1576_c = new Vector3(0.02f, 0.05f, 0f);

	public const float field1577_F = 2.8f;

	[CompilerGenerated]
	private float field1578_f;

	private float field1579_G = 1f;

	private float field1580_g = 1f;

	private float field1581_H = -1f;

	private Vector3 field1582_D;

	private Vector3 field1583_d;

	private readonly Dictionary<int, Vector2> field1584_A = new Dictionary<int, Vector2>();

	private float field1585_h;

	private Vector2 field1586_B;

	private readonly List<(MeshInstance3D Mesh, int Surface, Material Was, StandardMaterial3D Fade)> field1587_A = new List<(MeshInstance3D, int, Material, StandardMaterial3D)>();

	private bool field1588_c;

	private float field1589_I;

	public static float field1590_i = 0.15f;

	private float field1591_J;

	public const float field1592_j = 0.016f;

	private float field1593_K = -1f;

	private bool field1594_D;

	private Type262_V field1595_A;

	private Type1087_B field1596_A;

	private HashSet<Node> field1597_A;

	public Type863_A Ticket
	{
		[CompilerGenerated]
		get
		{
			return field1523_A;
		}
		[CompilerGenerated]
		private set
		{
			field1523_A = value;
		}
	}

	public Type73_F Ctx
	{
		[CompilerGenerated]
		get
		{
			return field1524_A;
		}
		[CompilerGenerated]
		private set
		{
			field1524_A = value;
		}
	}

	public BenchHud Hud
	{
		[CompilerGenerated]
		get
		{
			return field1525_A;
		}
		[CompilerGenerated]
		private set
		{
			field1525_A = value;
		}
	}

	public BenchHands Hands
	{
		[CompilerGenerated]
		get
		{
			return field1526_A;
		}
		[CompilerGenerated]
		private set
		{
			field1526_A = value;
		}
	}

	public BenchFx Fx
	{
		[CompilerGenerated]
		get
		{
			return field1527_A;
		}
		[CompilerGenerated]
		private set
		{
			field1527_A = value;
		}
	}

	public Type256_U Dresser
	{
		[CompilerGenerated]
		get
		{
			return field1528_A;
		}
		[CompilerGenerated]
		private set
		{
			field1528_A = value;
		}
	}

	public Type129_K Layout
	{
		[CompilerGenerated]
		get
		{
			return field1529_A;
		}
		[CompilerGenerated]
		private set
		{
			field1529_A = value;
		}
	}

	public Camera3D Camera
	{
		[CompilerGenerated]
		get
		{
			return field1530_A;
		}
		[CompilerGenerated]
		private set
		{
			field1530_A = value;
		}
	}

	public Type161_L Multimeter
	{
		[CompilerGenerated]
		get
		{
			return field1531_A;
		}
		[CompilerGenerated]
		private set
		{
			field1531_A = value;
		}
	}

	public Node3D DeviceHolder
	{
		[CompilerGenerated]
		get
		{
			return field1532_A;
		}
		[CompilerGenerated]
		private set
		{
			field1532_A = value;
		}
	}

	public Node3D DeviceRoot
	{
		[CompilerGenerated]
		get
		{
			return field1533_a;
		}
		[CompilerGenerated]
		private set
		{
			field1533_a = value;
		}
	}

	public MiniGame Game
	{
		[CompilerGenerated]
		get
		{
			return field1534_A;
		}
		[CompilerGenerated]
		private set
		{
			field1534_A = value;
		}
	}

	public Type130_X Primer => field1535_A;

	public Phase State
	{
		[CompilerGenerated]
		get
		{
			return field1536_A;
		}
		[CompilerGenerated]
		private set
		{
			field1536_A = value;
		}
	}

	public int StepIndex
	{
		[CompilerGenerated]
		get
		{
			return field1537_A;
		}
		[CompilerGenerated]
		private set
		{
			field1537_A = value;
		}
	}

	public Type1087_B Step
	{
		get
		{
			if (field1595_A == null)
			{
				if (Ticket == null || StepIndex < 0 || StepIndex >= Ticket.Steps.Length)
				{
					return null;
				}
				return Ticket.Steps[StepIndex];
			}
			return field1596_A;
		}
	}

	public string CurrentTool
	{
		[CompilerGenerated]
		get
		{
			return field1538_A;
		}
		[CompilerGenerated]
		private set
		{
			field1538_A = value;
		}
	}

	public string RequiredTool
	{
		[CompilerGenerated]
		get
		{
			return field1539_a;
		}
		[CompilerGenerated]
		private set
		{
			field1539_a = value;
		}
	}

	public bool ToolOk
	{
		get
		{
			if (RequiredTool != null)
			{
				return CurrentTool == RequiredTool;
			}
			return true;
		}
	}

	public bool CanSuspend
	{
		get
		{
			bool flag = Ticket != null && !field1551_a;
			if (flag)
			{
				Phase state = State;
				bool flag2 = (uint)(state - 6) <= 1u;
				flag = !flag2;
			}
			return flag;
		}
	}

	public Vector2 MouseScreen
	{
		[CompilerGenerated]
		get
		{
			return field1542_A;
		}
		[CompilerGenerated]
		private set
		{
			field1542_A = value;
		}
	}

	public Vector2 PointerLift
	{
		[CompilerGenerated]
		get
		{
			return field1543_a;
		}
		[CompilerGenerated]
		set
		{
			field1543_a = value;
		}
	}

	public Vector2 WorkScreen => MouseScreen + PointerLift;

	public bool MouseDown
	{
		[CompilerGenerated]
		get
		{
			return field1544_A;
		}
		[CompilerGenerated]
		private set
		{
			field1544_A = value;
		}
	}

	public bool MouseOverUi => GetViewport()?.GuiGetHoveredControl() != null;

	public bool PointerOnDesk
	{
		get
		{
			bool flag = Ticket == null || field1551_a || Hud == null;
			if (!flag)
			{
				Phase state = State;
				bool flag2 = (uint)(state - 6) <= 1u;
				flag = flag2;
			}
			if (flag)
			{
				return false;
			}
			if (!Type1422_Q.AnyOpen)
			{
				GameRoot root = Type841_x.Root;
				if (root == null || !root.Transitioning)
				{
					if (Hud.Drawer.Dragging != null)
					{
						return !Hud.Drawer.Method1053_A(MouseScreen);
					}
					return !MouseOverUi;
				}
			}
			return false;
		}
	}

	public Vector2? ScriptedPointer
	{
		[CompilerGenerated]
		get
		{
			return field1545_A;
		}
		[CompilerGenerated]
		set
		{
			field1545_A = value;
		}
	}

	public bool ZoomEnabled => Ticket?.IsPc ?? false;

	public float Zoom => field1579_G;

	public float WallGlass
	{
		[CompilerGenerated]
		get
		{
			return field1578_f;
		}
		[CompilerGenerated]
		private set
		{
			field1578_f = value;
		}
	}

	public bool CameraSettled
	{
		get
		{
			if (field1572_E < 0.02f && Mathf.Abs(field1569_c - field1568_C) < 0.01f && Mathf.Abs(field1580_g - field1579_G) < 0.012f * field1579_G)
			{
				if (!(field1579_G < 1.02f))
				{
					return field1583_d.DistanceTo(field1582_D) < 0.0015f;
				}
				return true;
			}
			return false;
		}
	}

	public int NearFadeSurfaces
	{
		get
		{
			if (!field1588_c)
			{
				return 0;
			}
			return field1587_A.Count;
		}
	}

	public float WorkHeight
	{
		get
		{
			if (field1557_C || Dresser == null || Ctx == null || Ticket?.Device == null || Ticket.Device.IsPhone || Ticket.IsPc)
			{
				return 0.016f;
			}
			float num = 0f;
			string[] array = new string[8] { "TP", "Pad", "R", "C", "Fuse", "Thermo", "Coil", "CoverScrew" };
			foreach (string text in array)
			{
				foreach (Node3D item in Dresser.Method1855_B(text))
				{
					if (item != null && GodotObject.IsInstanceValid(item) && item.IsVisibleInTree())
					{
						num = Mathf.Max(num, ToLocal(Ctx.Method643_A(item)).Y);
					}
				}
			}
			field1593_K = ((num > 0.04f) ? Mathf.Min(num + 0.007f, 0.12f) : 0.016f);
			return field1593_K;
		}
	}

	public bool DeviceAside => field1557_C;

	public bool IsFree => field1595_A != null;

	public Type262_V FreePlay => field1595_A;

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<Phase> P_0)
	{
		Action<Phase> action = field1540_A;
		Action<Phase> action2;
		do
		{
			action2 = action;
			Action<Phase> value = (Action<Phase>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1540_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<Phase> P_0)
	{
		Action<Phase> action = field1540_A;
		Action<Phase> action2;
		do
		{
			action2 = action;
			Action<Phase> value = (Action<Phase>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1540_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<string> P_0)
	{
		Action<string> action = field1541_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1541_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<string> P_0)
	{
		Action<string> action = field1541_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1541_A, value, action2);
		}
		while ((object)action != action2);
	}

	public void Method1393_A(Type863_A P_0)
	{
		if (P_0 == null || field1553_b)
		{
			return;
		}
		field1553_b = true;
		Ticket = P_0;
		Type979_Q.Method7718_a("meja " + P_0.Device?.Id + "/" + P_0.Fault?.Id);
		Type767_S.Method5890_B();
		bool num = Type1106_j.Method10747_A(P_0);
		if (num)
		{
			Type1106_j.Method10749_A(P_0, Type277_S.Method2055_A(P_0));
		}
		base.Position = new Vector3(0f, -200f, 0f);
		Layout = Type129_K.Method1124_B();
		MouseScreen = GetViewport().GetVisibleRect().Size * new Vector2(0.56f, 0.6f);
		Method1397_B();
		Method1402_C();
		Dresser = new Type256_U(P_0, DeviceRoot, Layout);
		Dresser.Method1879_a();
		Fx = new BenchFx
		{
			Name = "Fx"
		};
		AddChild(Fx, forceReadableName: false, InternalMode.Disabled);
		field1547_B = new Node3D
		{
			Name = "Props"
		};
		AddChild(field1547_B, forceReadableName: false, InternalMode.Disabled);
		field1562_c = new Node3D
		{
			Name = "TrayRoot"
		};
		AddChild(field1562_c, forceReadableName: false, InternalMode.Disabled);
		Multimeter = new Type161_L();
		field1547_B.AddChild(Multimeter, forceReadableName: false, InternalMode.Disabled);
		Multimeter.Method1310_A(Layout.Method1122_A("multimeter"), Layout.field1404_B);
		Hands = new BenchHands();
		AddChild(Hands, forceReadableName: false, InternalMode.Disabled);
		Hands.Method739_A(this, Layout);
		field1548_b = new Node3D
		{
			Name = "Game"
		};
		AddChild(field1548_b, forceReadableName: false, InternalMode.Disabled);
		Ctx = new Type73_F(this);
		StepIndex = Mathf.Clamp(P_0.StepIndex, 0, P_0.Steps.Length);
		Hud = new BenchHud();
		Type841_x.Root.HudLayer.AddChild(Hud, forceReadableName: false, InternalMode.Disabled);
		Hud.Method864_A(this);
		Hud.Tools.A(Method1425_A);
		Hud.A(Method1394_A);
		Hud.B(Method1395_a);
		if (num)
		{
			Method1466_j();
		}
		else
		{
			for (int i = 0; i < StepIndex; i++)
			{
				Method1429_A(i);
				Method1463_A(P_0.Steps[i]);
			}
		}
		Hands.Left.Method801_a(true);
		Hands.Right.Method801_a(true);
		Method1436_a(Type1045_v.Fast);
		Method1428_A(Phase.Starting);
	}

	private void Method1394_A()
	{
		Method1442_B();
	}

	private void Method1395_a()
	{
		Method1442_B(true);
	}

	public override void _ExitTree()
	{
		Method1438_F();
		if (Hud != null && GodotObject.IsInstanceValid(Hud))
		{
			Hud.Tools.a(Method1425_A);
			Hud.a(Method1394_A);
			Hud.b(Method1395_a);
			Hud.c(Method1470_L);
			Hud.QueueFree();
		}
		Hud = null;
	}

	private void Method1397_B()
	{
		int num = Type841_x.Settings?.Quality ?? 2;
		bool phoneBuild = Type976_p.PhoneBuild;
		Camera = new Camera3D
		{
			Name = "BenchCamera",
			Fov = Layout.field1402_A,
			Near = 0.02f,
			Far = 12f,
			Current = true
		};
		AddChild(Camera, forceReadableName: false, InternalMode.Disabled);
		field1565_A = Layout.field1400_A;
		field1566_a = Layout.field1401_a;
		if (Type1045_v.Fast)
		{
			field1572_E = 0f;
		}
		Godot.Environment environment = new Godot.Environment
		{
			BackgroundMode = Godot.Environment.BGMode.Color,
			BackgroundColor = new Color("#1B1715"),
			AmbientLightSource = Godot.Environment.AmbientSource.Color,
			AmbientLightColor = Layout.field1412_B.Lightened(0.12f),
			AmbientLightEnergy = Type165_l.field1506_b,
			TonemapMode = (Godot.Environment.ToneMapper)(Type976_p.PlainLook ? 0 : 2),
			TonemapExposure = Type165_l.field1508_c,
			TonemapWhite = Type165_l.field1509_D,
			SsaoEnabled = (num >= 1 && !phoneBuild),
			SsaoRadius = 0.035f,
			SsaoIntensity = 2.6f,
			SsaoPower = 1.5f,
			SsaoDetail = 0.5f,
			SsaoHorizon = 0.06f,
			GlowEnabled = (num >= 1 && Type165_l.field1512_e > 0.01f && !phoneBuild),
			GlowIntensity = Type165_l.field1512_e,
			GlowStrength = 0.9f,
			GlowBloom = 0f,
			GlowHdrThreshold = 1.1f,
			GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Screen,
			AdjustmentEnabled = !Type976_p.PlainLook,
			AdjustmentContrast = Type165_l.field1510_d,
			AdjustmentSaturation = Type165_l.field1511_E
		};
		Camera.Environment = environment;
		Vector3 vector = ((Layout.field1407_B.LengthSquared() > 1E-06f) ? Layout.field1407_B : new Vector3(-0.45f, 0.8f, -0.25f));
		vector = new Vector3(vector.X, Mathf.Abs(vector.Y), 0f - Mathf.Abs(vector.Z)).Normalized();
		field1550_A = new DirectionalLight3D
		{
			Name = "Key",
			LightColor = Layout.field1408_A,
			LightEnergy = Layout.field1409_C * Type165_l.field1503_A,
			ShadowEnabled = ((!phoneBuild || num >= 1) && !Type976_p.NoShadows),
			ShadowBias = 0.01f,
			ShadowNormalBias = 0.5f,
			ShadowBlur = 1.5f,
			ShadowOpacity = 0.92f,
			LightAngularDistance = ((num >= 2 && !phoneBuild) ? 2.2f : 0f),
			DirectionalShadowMode = DirectionalLight3D.ShadowMode.Orthogonal,
			DirectionalShadowMaxDistance = 1.5f,
			DirectionalShadowFadeStart = 0.95f,
			DirectionalShadowPancakeSize = 1f
		};
		AddChild(field1550_A, forceReadableName: false, InternalMode.Disabled);
		field1550_A.Basis = Basis.LookingAt(-vector, (Mathf.Abs(vector.Y) > 0.98f) ? Vector3.Forward : Vector3.Up);
		DirectionalLight3D directionalLight3D = new DirectionalLight3D
		{
			Name = "Fill",
			LightColor = Layout.field1410_a,
			LightEnergy = Layout.field1411_c * Type165_l.field1504_a,
			ShadowEnabled = false,
			LightSpecular = 0.15f
		};
		AddChild(directionalLight3D, forceReadableName: false, InternalMode.Disabled);
        deskFill = directionalLight3D;
		directionalLight3D.Basis = Basis.LookingAt(-new Vector3(0.4f, 0.6f, 0.75f).Normalized(), Vector3.Up);
		if (Type165_l.field1505_B > 0.001f)
		{
			DirectionalLight3D directionalLight3D2 = new DirectionalLight3D
			{
				Name = "Bounce",
				LightColor = new Color("#FFE8CC"),
				LightEnergy = Type165_l.field1505_B,
				ShadowEnabled = false,
				LightSpecular = 0f
			};
			AddChild(directionalLight3D2, forceReadableName: false, InternalMode.Disabled);
            deskBounce = directionalLight3D2;
			directionalLight3D2.Basis = Basis.LookingAt(-new Vector3(-0.1f, 0.22f, 1f).Normalized(), Vector3.Up);
		}
		OmniLight3D node = new OmniLight3D
		{
			Name = "LampStrip",
			LightColor = new Color("#FFDCA0"),
			LightEnergy = Type165_l.field1507_C,
			OmniRange = 1.05f,
			OmniAttenuation = 1.25f,
			ShadowEnabled = false,
			Position = new Vector3(-0.04f, 0.34f, -0.36f),
			LightSpecular = 0f
		};
		AddChild(node, forceReadableName: false, InternalMode.Disabled);
        BuildLampSwitch(node);
		Node3D node3D = Type128_j.Method1121_A(Layout.field1399_a);
		if (node3D != null)
		{
			node3D.Name = "Desk";
			AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			Method1398_A(node3D, ZoomEnabled);
		}
		else
		{
			Method1401_b();
		}
		Method1421_B(0f);
	}

	private static void Method1398_A(Node3D P_0, bool P_1)
	{
		Type165_l.Method1333_A(P_0);
		if (P_1)
		{
			Type254_T.Method1839_A(P_0);
		}
		Type2207_c.Method18656_A(P_0);
		Method1400_A(P_0);
	}

	public static void Method1399_A(Node3D P_0, float P_1)
	{
		Node3D node3D = Type128_j.Method1121_A(Type129_K.Method1124_B().field1399_a);
		if (node3D != null)
		{
			node3D.Scale = Vector3.One * P_1;
			P_0.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			Method1398_A(node3D, true);
			foreach (var item in Method1419_a(node3D))
			{
				item.Fade.DistanceFadeMinDistance = 0f;
				item.Fade.DistanceFadeMaxDistance = 0.0001f;
				item.Mesh.SetSurfaceOverrideMaterial(item.Surface, item.Fade);
			}
		}
		string text = Type1082_a.Method10204_a("pc")?.BenchModel;
		if (text == null)
		{
			return;
		}
		Node3D node3D2 = Type128_j.Method1121_A(text);
		if (node3D2 != null)
		{
			node3D2.Scale = Vector3.One * P_1;
			P_0.AddChild(node3D2, forceReadableName: false, InternalMode.Disabled);
			Type2207_c.Method18656_A(node3D2);
			Type251_s.Method1832_A(node3D2.FindChild("Cooler", recursive: true, owned: false) as Node3D, 0.3f);
			if (!Type254_T.Enabled)
			{
				Type251_s.Method1832_A(node3D2.FindChild("ChassisWalls", recursive: true, owned: false) as Node3D, 0.1f);
			}
		}
	}

	private static void Method1400_A(Node3D P_0)
	{
		if (Type165_l.field1513_F >= 0.999f)
		{
			return;
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh == null)
			{
				continue;
			}
			for (int i = 0; i < item.Mesh.GetSurfaceCount(); i++)
			{
				if (item.Mesh.SurfaceGetMaterial(i) is StandardMaterial3D { EmissionEnabled: not false, EmissionEnergyMultiplier: 0 } standardMaterial3D)
				{
					StandardMaterial3D standardMaterial3D2 = (StandardMaterial3D)standardMaterial3D.Duplicate();
					standardMaterial3D2.Emission = standardMaterial3D.Emission.Lerp(new Color("#FFCF70"), 0.65f);
					standardMaterial3D2.EmissionEnergyMultiplier = standardMaterial3D.EmissionEnergyMultiplier * Type165_l.field1513_F;
					item.SetSurfaceOverrideMaterial(i, standardMaterial3D2);
				}
			}
		}
	}

	private void Method1401_b()
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Name = "Desk",
			Mesh = new BoxMesh
			{
				Size = new Vector3(2.4f, 0.04f, 1.4f)
			},
			Position = new Vector3(0f, -0.02f, 0.05f)
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#B9794A"),
			Roughness = 0.85f
		};
		AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D2 = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = new Vector3(0.62f, 0.002f, 0.42f)
			},
			Position = new Vector3(0.02f, 0.001f, 0f)
		};
		meshInstance3D2.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#C98A58"),
			Roughness = 0.9f
		};
		AddChild(meshInstance3D2, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D meshInstance3D3 = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = new Vector3(2.4f, 0.8f, 0.05f)
			},
			Position = new Vector3(0f, 0.38f, -0.6f)
		};
		meshInstance3D3.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#8A4B36"),
			Roughness = 0.95f
		};
		AddChild(meshInstance3D3, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method1402_C()
	{
		DeviceHolder = new Node3D
		{
			Name = "Device",
			Position = Layout.Method1122_A("device")
		};
		AddChild(DeviceHolder, forceReadableName: false, InternalMode.Disabled);
		object obj;
		if (Ticket.Resto != null)
		{
			string text = Type1161_t.Method11169_A(Ticket.Resto.Item.DefId)?.BenchModel;
			if (text != null)
			{
				obj = Type128_j.Method1121_A(text);
				goto IL_0080;
			}
		}
		obj = null;
		goto IL_0080;
		IL_0080:
		if (obj == null)
		{
			obj = Type128_j.Method1121_A(Ticket.Device?.BenchModel);
		}
		Node3D node3D = (Node3D)obj;
		if (node3D == null)
		{
			node3D = new Node3D
			{
				Name = "placeholder"
			};
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Name = "Board",
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.16f, 0.006f, 0.11f)
				},
				Position = new Vector3(0f, 0.003f, 0f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#3F7A4C"),
				Roughness = 0.7f
			};
			node3D.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			Type2207_c.Method18656_A(node3D);
		}
		DeviceHolder.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		if (Ticket.IsPc)
		{
			field1565_A = field1575_C;
			field1566_a = field1576_c;
		}
		DeviceRoot = ((node3D.GetChildCount() == 1 && node3D.GetChild(0) is Node3D node3D2 && !(node3D2 is MeshInstance3D)) ? node3D2 : node3D);
		Method1403_c();
		field1593_K = -1f;
	}

	private void Method1403_c()
	{
		if (Ticket?.Device == null || Ticket.Device.IsPhone)
		{
			return;
		}
		float num = Method1404_D();
		if (!(num < 0.05f))
		{
			float num2 = Mathf.Clamp(0.264f / num, 0.85f, 1.32f);
			if (!(Mathf.Abs(num2 - 1f) < 0.04f))
			{
				DeviceHolder.Scale = Vector3.One * num2;
				GD.Print($"[Bench] {Ticket.Device.Id}: footprint {num * 1000f:0} mm wide, shown at x{num2:0.00}");
			}
		}
	}

	private float Method1404_D()
	{
		float num = float.MaxValue;
		float num2 = float.MinValue;
		Transform3D transform3D = DeviceHolder.GlobalTransform.AffineInverse();
		foreach (MeshInstance3D item in DeviceHolder.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh != null)
			{
				Aabb aabb = transform3D * item.GlobalTransform * item.Mesh.GetAabb();
				if (!(aabb.Position.Y > 0.004f) && !(aabb.Size.X < 0.08f))
				{
					num = Mathf.Min(num, aabb.Position.X);
					num2 = Mathf.Max(num2, aabb.End.X);
				}
			}
		}
		if (!(num2 > num))
		{
			return Type260_u.Method1929_b(DeviceHolder).Size.X;
		}
		return num2 - num;
	}

	public void Method1405_A(float P_0)
	{
		if (Type841_x.Settings == null || Type841_x.Settings.ScreenShake)
		{
			field1570_D = Mathf.Clamp(Mathf.Max(field1570_D, P_0), 0f, 1f);
		}
	}

	public void Method1406_A(Vector3? P_0, float P_1 = 0.3f)
	{
		if (P_0.HasValue)
		{
			field1567_B = ToLocal(P_0.Value);
			field1568_C = Mathf.Clamp(P_1, 0f, 1f);
			if (field1569_c < 0.001f)
			{
				field1573_b = field1567_B;
			}
		}
		else
		{
			field1568_C = 0f;
		}
	}

	public void Method1411_a(Vector3? P_0, float P_1 = 1f)
	{
		if (ZoomEnabled)
		{
			Method1412_A(P_0, P_1);
		}
	}

	public void Method1412_A(Vector3? P_0, float P_1 = 1f, float P_2 = 2.8f)
	{
		if (P_0.HasValue)
		{
			field1582_D = Method1416_A(ToLocal(P_0.Value));
		}
		field1579_G = Mathf.Clamp(P_1, 1f, Mathf.Max(2.8f, P_2));
		if (field1580_g < 1.02f)
		{
			field1583_d = field1582_D;
		}
	}

	public void Method1414_A(float P_0, Vector2? P_1 = null)
	{
		if (!ZoomEnabled || P_0 <= 0f)
		{
			return;
		}
		float num = Mathf.Clamp(field1579_G * P_0, 1f, 2.8f);
		if (P_1.HasValue && num > field1579_G)
		{
			Vector3 vector = ToLocal(Method1422_A(P_1.Value, 0.03f));
			field1582_D = Method1416_A((field1579_G < 1.02f) ? vector : field1582_D.Lerp(vector, 0.35f));
			if (field1580_g < 1.02f)
			{
				field1583_d = field1582_D;
			}
		}
		field1579_G = num;
	}

	public void Method1415_A(Vector2 P_0)
	{
		if (ZoomEnabled && !(field1579_G < 1.02f) && Camera != null)
		{
			Vector3 vector = ToGlobal(field1582_D);
			float num = Method1423_a(vector).DistanceTo(Method1423_a(vector + Camera.GlobalTransform.Basis.X * 0.01f)) * 100f;
			if (!(num < 1f))
			{
				Vector3 x = Camera.GlobalTransform.Basis.X;
				Vector3 y = Camera.GlobalTransform.Basis.Y;
				Vector3 vector2 = (-x * P_0.X + y * P_0.Y) / num;
				field1582_D = Method1416_A(field1582_D + new Vector3(vector2.X, 0f, vector2.Z));
			}
		}
	}

	private Vector3 Method1416_A(Vector3 P_0)
	{
		Vector3 vector = Layout.Method1122_A("device");
		return new Vector3(Mathf.Clamp(P_0.X, vector.X - 0.2f, vector.X + 0.28f), Mathf.Clamp(P_0.Y, 0f, 0.12f), Mathf.Clamp(P_0.Z, vector.Z - 0.2f, vector.Z + 0.2f));
	}

	private void Method1417_a(float P_0)
	{
		if (!ZoomEnabled || !(field1580_g > 1.1f))
		{
			if (!field1588_c)
			{
				return;
			}
			field1588_c = false;
			{
				foreach (var item in field1587_A)
				{
					if (GodotObject.IsInstanceValid(item.Mesh))
					{
						item.Mesh.SetSurfaceOverrideMaterial(item.Surface, item.Was);
					}
				}
				return;
			}
		}
		if (field1587_A.Count == 0)
		{
			Node3D nodeOrNull = GetNodeOrNull<Node3D>("Desk");
			if (nodeOrNull != null)
			{
				field1587_A.AddRange(Method1419_a(nodeOrNull));
			}
		}
		if (field1588_c && !(Mathf.Abs(P_0 - field1589_I) > 0.002f * P_0))
		{
			return;
		}
		field1589_I = P_0;
		foreach (var item2 in field1587_A)
		{
			if (GodotObject.IsInstanceValid(item2.Mesh))
			{
				item2.Fade.DistanceFadeMinDistance = P_0 * 0.92f;
				item2.Fade.DistanceFadeMaxDistance = P_0 * 1.02f;
				if (!field1588_c)
				{
					item2.Mesh.SetSurfaceOverrideMaterial(item2.Surface, item2.Fade);
				}
			}
		}
		field1588_c = true;
	}

	private static List<(MeshInstance3D Mesh, int Surface, Material Was, StandardMaterial3D Fade)> Method1419_a(Node3D P_0)
	{
		List<(MeshInstance3D, int, Material, StandardMaterial3D)> list = new List<(MeshInstance3D, int, Material, StandardMaterial3D)>();
		List<MeshInstance3D> list2 = Type254_T.Method1840_a(P_0);
		if (list2.Count == 0)
		{
			list2.AddRange(P_0.Method10164_A<MeshInstance3D>());
			if (P_0 is MeshInstance3D item)
			{
				list2.Add(item);
			}
		}
		foreach (MeshInstance3D item2 in list2)
		{
			if (item2.Mesh == null)
			{
				continue;
			}
			for (int i = 0; i < item2.Mesh.GetSurfaceCount(); i++)
			{
				if (item2.GetActiveMaterial(i) is StandardMaterial3D standardMaterial3D)
				{
					StandardMaterial3D standardMaterial3D2 = (StandardMaterial3D)standardMaterial3D.Duplicate();
					standardMaterial3D2.DistanceFadeMode = BaseMaterial3D.DistanceFadeModeEnum.PixelDither;
					list.Add((item2, i, item2.GetSurfaceOverrideMaterial(i), standardMaterial3D2));
				}
			}
		}
		return list;
	}

	private void Method1420_A(InputEvent P_0)
	{
		if (P_0 is InputEventScreenTouch inputEventScreenTouch)
		{
			if (inputEventScreenTouch.Pressed)
			{
				field1584_A[inputEventScreenTouch.Index] = inputEventScreenTouch.Position;
			}
			else
			{
				field1584_A.Remove(inputEventScreenTouch.Index);
			}
			if (field1584_A.Count == 2)
			{
				List<Vector2> list = new List<Vector2>(field1584_A.Values);
				field1585_h = list[0].DistanceTo(list[1]);
				field1586_B = (list[0] + list[1]) * 0.5f;
				MouseDown = false;
			}
		}
		else
		{
			if (!(P_0 is InputEventScreenDrag inputEventScreenDrag) || !field1584_A.ContainsKey(inputEventScreenDrag.Index))
			{
				return;
			}
			field1584_A[inputEventScreenDrag.Index] = inputEventScreenDrag.Position;
			if (field1584_A.Count == 2)
			{
				List<Vector2> list2 = new List<Vector2>(field1584_A.Values);
				float num = list2[0].DistanceTo(list2[1]);
				Vector2 vector = (list2[0] + list2[1]) * 0.5f;
				if (field1585_h > 8f && num > 8f)
				{
					Method1414_A(num / field1585_h, vector);
				}
				Method1415_A(vector - field1586_B);
				field1585_h = num;
				field1586_B = vector;
				MouseDown = false;
			}
		}
	}

	private void Method1421_B(float P_0)
	{
		if (Camera == null)
		{
			return;
		}
		Vector2 vector = GetViewport()?.GetVisibleRect().Size ?? new Vector2(16f, 9f);
		float num = vector.X / Mathf.Max(1f, vector.Y);
		float num2 = Layout.field1402_A;
		if (num < 1.7677778f)
		{
			num2 = Mathf.Min(80f, Mathf.RadToDeg(2f * Mathf.Atan(Mathf.Tan(Mathf.DegToRad(Layout.field1402_A) * 0.5f) * 1.7777778f / Mathf.Max(0.5f, num))));
		}
		if (!Mathf.IsEqualApprox(Camera.Fov, num2))
		{
			Camera.Fov = num2;
		}
		field1571_d += P_0;
		field1572_E = Mathf.Max(0f, field1572_E - P_0 / 1.5f);
		field1569_c = Mathf.Lerp(field1569_c, field1568_C, Type1078_Z.Method10151_A(3.2f, P_0));
		field1573_b = field1573_b.Lerp(field1567_B, Type1078_Z.Method10151_A(4f, P_0));
		float num3 = Type1078_Z.Method10155_B(field1572_E);
		Vector3 vector2 = field1565_A + new Vector3(0f, 0.07f, 0.055f) * num3;
		Vector3 vector3 = field1566_a + new Vector3(0f, 0f, 0.01f) * num3;
		if (field1569_c > 0.0005f)
		{
			vector3 = vector3.Lerp(field1573_b, field1569_c * 0.75f);
			vector2 = vector2.Lerp(field1573_b + (vector2 - field1566_a), field1569_c * 0.45f);
			vector2 += (vector3 - vector2).Normalized() * (0.07f * field1569_c);
		}
		field1580_g = Mathf.Lerp(field1580_g, field1579_G, Type1078_Z.Method10151_A(7f, P_0));
		field1583_d = field1583_d.Lerp(field1582_D, Type1078_Z.Method10151_A(7f, P_0));
		if (field1580_g > 1.002f)
		{
			Vector3 vector4 = vector2 - vector3;
			vector3 = vector3.Lerp(field1583_d, Mathf.SmoothStep(1f, 1.5f, field1580_g));
			vector2 = vector3 + vector4 / field1580_g;
		}
		if (Ticket.IsPc && Hud != null && vector.X > 1f)
		{
			float to = Hud.NoteRight / vector.X * Mathf.Lerp(field1590_i, 1f, Mathf.SmoothStep(1f, 1.45f, field1580_g));
			field1591_J = Mathf.Lerp(field1591_J, to, Type1078_Z.Method10151_A(6f, P_0));
			Vector3 vector5 = vector3 - vector2;
			float num4 = vector5.Length();
			if (num4 > 0.0001f && field1591_J > 0.0005f)
			{
				Vector3 vector6 = vector5.Cross(Vector3.Up).Normalized();
				float num5 = num4 * Mathf.Tan(Mathf.DegToRad(num2) * 0.5f) * num;
				Vector3 vector7 = vector6 * (field1591_J * num5);
				vector2 -= vector7;
				vector3 -= vector7;
			}
		}
		Method1417_a((vector2 - vector3).Length());
		WallGlass = Mathf.Clamp((field1580_g - 1.04f) / 0.3f, 0f, 1f);
		if (ZoomEnabled && Mathf.Abs(WallGlass - field1581_H) > 0.02f)
		{
			field1581_H = WallGlass;
			if (Type254_T.Enabled)
			{
				Node3D node3D = Dresser?.Method1854_a("ChassisWalls");
				if (node3D != null)
				{
					node3D.Visible = WallGlass < 0.5f;
				}
			}
			else
			{
				Type251_s.Method1832_A(Dresser?.Method1854_a("ChassisWalls"), 1f - 0.9f * WallGlass);
			}
		}
		float num6 = field1571_d;
		vector2 += new Vector3(Mathf.Sin(num6 * 0.43f) * 0.0016f, Mathf.Sin(num6 * 0.61f + 1.2f) * 0.0011f, Mathf.Cos(num6 * 0.37f) * 0.0012f);
		vector3 += new Vector3(Mathf.Sin(num6 * 0.29f + 0.5f) * 0.0009f, 0f, Mathf.Cos(num6 * 0.33f) * 0.0007f);
		Camera.Position = vector2;
		Vector3 vector8 = vector3 - vector2;
		if (vector8.LengthSquared() > 1E-08f)
		{
			Camera.Basis = Basis.LookingAt(vector8.Normalized(), Vector3.Up);
		}
		if (field1570_D > 0.001f)
		{
			float num7 = field1570_D * field1570_D;
			Camera.Position += new Vector3(Mathf.Sin(num6 * 71f), Mathf.Sin(num6 * 83f + 1f), Mathf.Sin(num6 * 67f + 2f)) * (0.0045f * num7);
			Camera.RotateObjectLocal(Vector3.Forward, Mathf.Sin(num6 * 59f) * 0.012f * num7);
			field1570_D = Mathf.Max(0f, field1570_D - P_0 * 2.4f);
		}
	}

	public Vector3 Method1422_A(Vector2 P_0, float P_1 = 0f)
	{
		float num = base.GlobalPosition.Y + P_1;
		if (Camera == null)
		{
			return new Vector3(0f, num, 0f);
		}
		Vector3 vector = Camera.ProjectRayOrigin(P_0);
		Vector3 vector2 = Camera.ProjectRayNormal(P_0);
		if (vector2.Y > -0.0001f)
		{
			return new Vector3(vector.X, num, vector.Z);
		}
		float b = (num - vector.Y) / vector2.Y;
		return vector + vector2 * Mathf.Max(0f, b);
	}

	public Vector2 Method1423_a(Vector3 P_0)
	{
		if (Camera == null)
		{
			return Vector2.Zero;
		}
		return Camera.UnprojectPosition(P_0);
	}

	internal Vector3 Method1424_b(float P_0)
	{
		Vector3 result = ToLocal(Method1422_A(WorkScreen, P_0));
		result.X = Mathf.Clamp(result.X, -0.4f, 0.44f);
		result.Z = Mathf.Clamp(result.Z, -0.3f, 0.27f);
		return result;
	}

	public void Method1425_A(string P_0)
	{
		bool flag = field1551_a || Ticket == null;
		if (!flag)
		{
			Phase state = State;
			bool flag2 = (uint)(state - 6) <= 1u;
			flag = flag2;
		}
		if (flag || P_0 == null || Ticket.Device.Tools == null || !((ReadOnlySpan<string>)Ticket.Device.Tools).Contains(P_0))
		{
			return;
		}
		if (P_0 != CurrentTool)
		{
			CurrentTool = P_0;
			Hud.Tools.Method1005_B(P_0);
			Hands.Right.Method769_A(P_0);
			Hands.Right.Method800_a();
			Multimeter.Method1315_A(P_0 == "multimeter");
			Type841_x.Audio?.Method561_A("tool_select", -2f);
			Type814_X.Method6304_A(field1541_A, delegate(Action<string> action)
			{
				action(P_0);
			});
			if (State == Phase.Playing && Game != null && Game.Running)
			{
				try
				{
					Game.Virtual_A(P_0);
				}
				catch (Exception value)
				{
					GD.PushError($"[Bench] {Game.GetType().Name}.OnToolChanged failed: {value}");
				}
			}
			field1595_A?.Method1962_A(P_0);
		}
		Method1427_A(P_0 != RequiredTool);
	}

	public void Method1426_a(string P_0)
	{
		if (!string.IsNullOrEmpty(P_0) && Ticket?.Device.Tools != null && !((ReadOnlySpan<string>)Ticket.Device.Tools).Contains(P_0))
		{
			GD.PushWarning("[Bench] RequireTool('" + P_0 + "'): not on the wheel of " + Ticket.Device.Id);
			P_0 = null;
		}
		RequiredTool = (string.IsNullOrEmpty(P_0) ? null : P_0);
		Hud.Tools.Method1006_b(RequiredTool);
		Method1427_A(false);
	}

	private void Method1427_A(bool P_0)
	{
		if (Hud != null)
		{
			bool flag = ToolOk;
			if (!flag)
			{
				Phase state = State;
				bool flag2 = (((uint)state <= 1u || (uint)(state - 5) <= 2u) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				Hud.Method924_A(null);
				return;
			}
			Type1093_E type1093_E = Type1082_a.Method10207_C(RequiredTool);
			string text = ((type1093_E != null) ? Type870_c.Method6855_b(type1093_E.Name) : RequiredTool);
			int num = ((!Type976_p.IsMobile) ? Hud.Tools.Method1003_a(RequiredTool) : 0);
			string text2 = BenchHud.Method874_A((num > 0) ? $"{num}. {text}" : text, Type1419_p.field13943_E);
			Hud.Method924_A((CurrentTool == null || !P_0) ? Type870_c.Method6859_A("Ambil alat: {0}", text2) : Type870_c.Method6859_A("Bukan alat itu. Langkah ini butuh {0}", text2), P_0 && CurrentTool != null);
		}
	}

	private void Method1428_A(Phase P_0)
	{
		State = P_0;
		field1554_B = 0f;
		Type814_X.Method6304_A(field1540_A, delegate(Action<Phase> action)
		{
			action(P_0);
		});
	}

	private void Method1429_A(int P_0)
	{
		Type1087_B type1087_B = Ticket.Steps[P_0];
		MiniGame miniGame = Type736_p.Method5694_B(type1087_B.Kind);
		miniGame.Ctx = Ctx;
		miniGame.Step = type1087_B;
		miniGame.StepIndex = P_0;
		try
		{
			miniGame.Virtual_B();
		}
		catch (Exception value)
		{
			GD.PushError($"[Bench] {miniGame.GetType().Name}.ApplyCompleted failed: {value}");
			Dresser.Method1881_D(type1087_B);
		}
		miniGame.Free();
	}

	private void Method1430_a(int P_0)
	{
		Method1439_f();
		StepIndex = P_0;
		Type1087_B[] steps = Ticket.Steps;
		if (P_0 >= steps.Length)
		{
			Method1443_G();
			return;
		}
		Type1087_B type1087_B = steps[P_0];
		Ctx.Rng = new Random(Ticket.Seed * 397 + P_0 * 7919 + 13);
		Game = Type736_p.Method5694_B(type1087_B.Kind);
		Game.Ctx = Ctx;
		Game.Step = type1087_B;
		Game.StepIndex = P_0;
		Game.field7031_A = Method1433_A;
		field1548_b.AddChild(Game, forceReadableName: false, InternalMode.Disabled);
		field1535_A?.Method1162_C();
		field1535_A = Type130_X.Method1149_A(this, Game);
		Game.Primed = field1535_A != null;
		string text = null;
		try
		{
			text = Game.StartTool;
		}
		catch (Exception value)
		{
			GD.PushError($"[Bench] {Game.GetType().Name}.StartTool failed: {value}");
			text = type1087_B.Tool;
		}
		if (!string.IsNullOrEmpty(text) && !((ReadOnlySpan<string>)Ticket.Device.Tools).Contains(text))
		{
			GD.PushWarning($"[Bench] step '{type1087_B.Title}' wants tool '{text}' which {Ticket.Device.Id} does not have on its wheel");
			text = null;
		}
		RequiredTool = (string.IsNullOrEmpty(text) ? null : text);
		Hud.Method876_B();
		Hud.Tools.Method1006_b(RequiredTool);
		Hud.Drawer.Method1054_D(string.IsNullOrEmpty(type1087_B.Part) ? null : type1087_B.Part);
		bool num = !string.IsNullOrEmpty(type1087_B.Part) || type1087_B.Kind == StepKind.PullTab;
		Type116_i drawer = Hud.Drawer;
		bool flag = num;
		if (flag)
		{
			bool flag2;
			switch (type1087_B.Kind)
			{
			case StepKind.Quiz:
			case StepKind.Probe:
			case StepKind.Scope:
			case StepKind.Wind:
			case StepKind.Strip:
			case StepKind.Hdmi:
			case StepKind.Short:
			case StepKind.Repaste:
			case StepKind.Soft:
			case StepKind.Thermo:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = !flag2;
		}
		drawer.Method1055_A(flag, false);
		Hud.Method938_A(P_0, (Ticket.Resto == null) ? steps.Length : 0, type1087_B, 1f * field1546_a, RequiredTool);
		Method1428_A(Phase.Intro);
	}

	private void Method1431_d()
	{
		if (Game == null)
		{
			return;
		}
		if (!ToolOk)
		{
			if (State != Phase.WaitTool)
			{
				Method1428_A(Phase.WaitTool);
			}
			return;
		}
		Type1087_B step = Game.Step;
		if (Game.NeedsPartUpFront && !string.IsNullOrEmpty(step.Part) && (Type841_x.State?.Method6802_A(step.Part) ?? 0) <= 0)
		{
			if (State != Phase.WaitPart)
			{
				Method1428_A(Phase.WaitPart);
				Hud.Method924_A(null);
				Hud.Drawer.Method1055_A(true);
				BenchHud hud = Hud;
				string text = Type1082_a.Method10206_b(step.Part)?.Name;
				hud.Method926_a(BenchHud.Method925_D((text != null) ? Type870_c.Method6855_b(text) : Type870_c.Method6855_b("Part")), true);
			}
		}
		else
		{
			Method1432_E();
		}
	}

	private void Method1432_E()
	{
		Hud.Method924_A(null);
		Hud.Method926_a(null);
		Hud.Method940_H();
		Method1428_A(Phase.Playing);
		Game.Running = true;
		Game.field7029_C = true;
		Game.Elapsed = 0f;
		Type979_Q.Method7718_a($"langkah {Ticket.StepIndex + 1} {Game.Step?.Tool}");
		try
		{
			Game.Virtual_A();
		}
		catch (Exception value)
		{
			GD.PushError($"[Bench] {Game.GetType().Name}.Begin failed: {value}");
			Method1433_A(Game, 0.6f);
		}
	}

	private void Method1433_A(MiniGame P_0, float P_1)
	{
		if (P_0 == Game && State == Phase.Playing && !field1551_a)
		{
			Type1087_B step = P_0.Step;
			field1535_A?.Method1161_b();
			field1535_A = null;
			Method1437_A(P_0);
			bool flag = Ticket.Resto != null && step.Kind == StepKind.Install && Type841_x.Sim != null && Type841_x.Sim.Method11978_f(P_0.StepIndex) == null;
			if (!string.IsNullOrEmpty(step.Part) && !P_0.field7028_b && !flag)
			{
				Type841_x.Sim?.Method12244_A(step.Part);
				P_0.field7028_b = true;
			}
			if (field1595_A != null)
			{
				field1595_A.Method1989_A(step, P_1);
			}
			else if (Ticket.Resto != null)
			{
				Type841_x.Sim?.Method12001_A(Ticket, P_0.StepIndex, P_1);
			}
			else
			{
				Type841_x.Sim?.Method12238_B(Ticket, P_0.StepIndex, P_1);
			}
			Method1463_A(step);
			Method1434_e();
			Hud.Method876_B();
			Hud.Method939_A(step, P_1, ((field1595_A != null) ? 0.85f : 1.25f) * field1546_a);
			field1595_A?.Method1990_B(step);
			Type841_x.Audio?.Method561_A("stamp", -6f);
			Type841_x.Audio?.Method561_A((P_1 >= 0.92f) ? "star_gain" : ((P_1 >= 0.55f) ? "ui_confirm" : "qte_miss"), -4f);
			Method1428_A(Phase.Result);
		}
	}

	private void Method1434_e()
	{
		field1535_A?.Method1162_C();
		field1535_A = null;
		foreach (string item in field1555_A)
		{
			Type841_x.Audio?.Method566_a(item);
		}
		field1555_A.Clear();
		Hud?.Method941_h();
		Fx?.Method696_B();
		foreach (Node3D item2 in field1556_A)
		{
			if (GodotObject.IsInstanceValid(item2))
			{
				item2.QueueFree();
			}
		}
		field1556_A.Clear();
		if (field1557_C)
		{
			Method1449_A(false, 0.35f);
		}
		Method1406_A(null);
		if (!ZoomEnabled)
		{
			Method1412_A(null);
		}
		RequiredTool = null;
		Hud?.Tools.Method1006_b(null);
		Multimeter?.Method1313_A();
		Multimeter?.Method1314_A(0f);
		Multimeter?.Method1315_A(CurrentTool == "multimeter");
		Method1436_a(false);
	}

	private void Method1436_a(bool P_0)
	{
		if (Hands != null)
		{
			Type86_g right = Hands.Right;
			right.field901_C = 1f;
			right.field902_c = 0f;
			right.field900_b = 0.065f;
			right.field897_A = WorkHeight;
			right.GripBack = 0f;
			right.field899_B = 0f;
			right.Method802_A(0f);
			if (CurrentTool != null)
			{
				right.Method769_A(CurrentTool, true);
				right.Method798_b();
				right.Method800_a();
			}
			else
			{
				right.Method771_A(true);
				right.Method801_a(P_0);
			}
			Type86_g left = Hands.Left;
			left.field901_C = 1f;
			left.field902_c = 0f;
			left.field900_b = 0.065f;
			left.Method802_A(0f);
			left.Method771_A(true);
			if (Ticket.Device.IsPhone)
			{
				left.Method772_A(HandPose.Flat, true);
				left.field898_a = -27f;
				left.Method799_A(ToGlobal(Layout.Method1122_A("device") + new Vector3(-0.108f, 0f, 0.156f)), P_0);
			}
			else
			{
				left.Method801_a(P_0);
			}
		}
	}

	private void Method1437_A(MiniGame P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || P_0.field7030_c || !P_0.field7029_C)
		{
			return;
		}
		P_0.field7030_c = true;
		P_0.Running = false;
		try
		{
			P_0.Virtual_a();
		}
		catch (Exception value)
		{
			GD.PushError($"[Bench] {P_0.GetType().Name}.End failed: {value}");
		}
	}

	private void Method1438_F()
	{
		Method1437_A(Game);
		foreach (string item in field1555_A)
		{
			Type841_x.Audio?.Method566_a(item);
		}
		field1555_A.Clear();
	}

	private void Method1439_f()
	{
		if (Game != null && GodotObject.IsInstanceValid(Game))
		{
			Game.QueueFree();
		}
		Game = null;
	}

	internal void Method1440_B(string P_0)
	{
		field1555_A.Add(P_0);
	}

	public bool Method1441_C(float P_0)
	{
		if (State != Phase.Playing || Game == null || !Game.Running)
		{
			return false;
		}
		MiniGame game = Game;
		Method1437_A(game);
		try
		{
			game.Virtual_B();
		}
		catch (Exception value)
		{
			GD.PushError($"[Bench] {game.GetType().Name}.ApplyCompleted failed: {value}");
			Dresser.Method1881_D(game.Step);
		}
		Method1463_A(game.Step);
		game.Method5657_a(P_0);
		return true;
	}

	public void Method1442_B(bool P_0 = false)
	{
		if (!CanSuspend || Type841_x.Root == null || Type841_x.Root.Transitioning)
		{
			return;
		}
		field1551_a = true;
		Method1438_F();
		field1595_A?.Method1961_b();
		Method1434_e();
		Method1428_A(Phase.Closing);
		if (Ticket.Resto == null)
		{
			Type841_x.Sim?.Method12239_q(Ticket);
		}
		if (P_0)
		{
			GameRoot field1738_A = Type841_x.Root;
			Action<GameRoot.Screen> field1739_A = null;
			field1739_A = delegate(GameRoot.Screen screen)
			{
				field1738_A.a(field1739_A);
				if (screen == GameRoot.Screen.Shop)
				{
					Type814_X.Method6301_b("counter");
				}
			};
			field1738_A.A(field1739_A);
		}
		Type841_x.Root.Method6481_A(P_0);
	}

	private void Method1443_G()
	{
		Method1428_A(Phase.Report);
		RequiredTool = null;
		Hud.Tools.Method1006_b(null);
		Hud.Method924_A(null);
		Hud.Method876_B();
		Hands.Right.Method801_a();
		Hands.Left.Method801_a();
		Multimeter.Method1315_A(false);
		RepairReport repairReport = new RepairReport(Ticket);
		repairReport.A(Method1445_H);
		repairReport.C(Method1444_g);
		repairReport.Method14110_B();
	}

	private void Method1444_g()
	{
		if (!field1551_a && State == Phase.Report && Type841_x.Root != null)
		{
			field1551_a = true;
			Method1434_e();
			Method1428_A(Phase.Closing);
			Type814_X.Method6302_A(Type870_c.Method6855_b("Servis diulang dari awal. Part yang terpakai kembali ke laci."), ToastKind.Good);
			field1594_D = true;
		}
	}

	public void Method1445_H()
	{
		if (!field1551_a)
		{
			field1551_a = true;
			Method1428_A(Phase.Closing);
			field1552_B = true;
		}
	}

    private OmniLight3D sosyDeskLight;
    private DirectionalLight3D deskFill, deskBounce;
    private SosyBlackout blackoutView;
    private bool sosyLampOn=true;
    private Button lampSwitch;
    private float sosyKeyEnergy;
    private void BuildLampSwitch(OmniLight3D lamp)
    {
        sosyDeskLight=lamp;
        sosyKeyEnergy=field1550_A.LightEnergy;
        var layer=new CanvasLayer {Layer=8};AddChild(layer);
        var button=new Button {Theme=Type1419_p.Theme,Text="Desk lamp: On",Position=new Vector2(530,15),Size=new Vector2(240,48),FocusMode=Control.FocusModeEnum.None};
        button.AddThemeFontSizeOverride("font_size",24);
        button.PivotOffsetRatio = new Vector2(.5f, 0);
        button.Scale = Vector2.One * Type1419_p.GameplayButtonScale;
        lampSwitch = button;
        layer.AddChild(button);
        blackoutView = new SosyBlackout(this, Camera, bench: true);
        button.Pressed += () =>
        {
            if (Type841_x.Sim?.OutageNow == true) blackoutView.Toggle();
            else sosyLampOn = !sosyLampOn;
            UpdateDeskLighting(0);
        };
    }
    private void UpdateDeskLighting(float delta)
    {
        if(sosyDeskLight==null || Camera?.Environment==null) return;
        float minute=Type841_x.State?.Minute ?? 720;
        float daylight=Mathf.Clamp(Mathf.Sin((minute-360)/720f*Mathf.Pi),0,1);
        bool noPower = Type841_x.Sim?.OutageNow == true;
        blackoutView.Update(noPower && Camera.Current && IsVisibleInTree(), delta);
        string label = noPower ? blackoutView.ButtonText : (sosyLampOn ? "Desk lamp: On" : "Desk lamp: Off");
        if (lampSwitch.Text != label) lampSwitch.Text = label;
        deskFill.Visible = !noPower;
        if (deskBounce != null) deskBounce.Visible = !noPower;
        bool lit = sosyLampOn && !noPower;
        sosyDeskLight.LightEnergy=lit?Mathf.Max(Type165_l.field1507_C,1.2f):0;
        field1550_A.LightEnergy=noPower ? .02f : sosyKeyEnergy*(lit?1f:Mathf.Lerp(0.10f,0.65f,daylight));
        Camera.Environment.AmbientLightEnergy=noPower ? .07f : Type165_l.field1506_b*Mathf.Lerp(0.22f,1f,daylight);
    }

	public override void _Process(double P_0)
	{
        UpdateDeskLighting((float)P_0);
		if (Ticket == null)
		{
			return;
		}
		float num = (float)Math.Min(P_0, 0.1);
		Method1421_B(num);
		if (ScriptedPointer.HasValue)
		{
			MouseScreen = ScriptedPointer.Value;
		}
		if (MouseDown && !Input.IsMouseButtonPressed(MouseButton.Left))
		{
			if (++field1564_B > 4)
			{
				MouseDown = false;
			}
		}
		else
		{
			field1564_B = 0;
		}
		if (field1594_D && Type841_x.Root != null && !Type841_x.Root.Transitioning)
		{
			field1594_D = false;
			Type841_x.Root.Method6479_a(Ticket);
			return;
		}
		if (field1552_B && Type841_x.Root != null && !Type841_x.Root.Transitioning)
		{
			field1552_B = false;
			if (Ticket.Resto == null)
			{
				Type841_x.Sim?.Method12240_R(Ticket);
			}
			Type841_x.Root.Method6481_A();
			return;
		}
		if (field1551_a)
		{
			return;
		}
		int num2;
		if (!Type1422_Q.AnyOpen)
		{
			GameRoot root = Type841_x.Root;
			if (root == null || !root.Transitioning)
			{
				num2 = (Type767_S.Showing ? 1 : 0);
				goto IL_012a;
			}
		}
		num2 = 1;
		goto IL_012a;
		IL_012a:
		bool flag = (byte)num2 != 0;
		if (!flag)
		{
			field1554_B += num;
		}
		if (!flag)
		{
			field1535_A?.Method1156_A(num);
		}
		switch (State)
		{
		case Phase.Starting:
			if (!(field1554_B < (Type1045_v.Fast ? 0.15f : 0.55f)))
			{
				if (field1595_A != null)
				{
					Method1468_k();
				}
				else
				{
					Method1430_a(StepIndex);
				}
			}
			break;
		case Phase.Intro:
			if (field1554_B >= 1f * field1546_a)
			{
				Method1428_A(Phase.WaitTool);
				Method1427_A(false);
				Method1431_d();
			}
			break;
		case Phase.WaitTool:
		case Phase.WaitPart:
			Method1431_d();
			break;
		case Phase.Playing:
			if (!flag && Game != null)
			{
				Game.Elapsed += num;
				try
				{
					Game.Virtual_A(num);
				}
				catch (Exception value2)
				{
					GD.PushError($"[Bench] {Game.GetType().Name}.Tick failed: {value2}");
					Method1433_A(Game, 0.6f);
				}
				if (State == Phase.Playing)
				{
					field1595_A?.Method1971_a(num);
				}
			}
			break;
		case Phase.Result:
			if (field1595_A != null)
			{
				if (field1554_B >= 1.05f * field1546_a)
				{
					Method1468_k();
				}
			}
			else if (field1554_B >= 1.45f * field1546_a)
			{
				Method1430_a(StepIndex + 1);
			}
			break;
		case Phase.Free:
			if (!flag && field1595_A != null)
			{
				try
				{
					field1595_A.Method1970_A(num);
					break;
				}
				catch (Exception value)
				{
					GD.PushError($"[Bench] free bench Tick failed: {value}");
					break;
				}
			}
			break;
		case Phase.Report:
		case Phase.Closing:
			break;
		}
	}

	public override void _Input(InputEvent P_0)
	{
		if (P_0 is InputEventMouse inputEventMouse && !ScriptedPointer.HasValue)
		{
			MouseScreen = inputEventMouse.Position;
		}
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && !inputEventMouseButton.Pressed)
		{
			MouseDown = false;
		}
		bool flag = ZoomEnabled && Ticket != null && !field1551_a && !Type1422_Q.AnyOpen;
		if (flag)
		{
			bool flag2 = ((P_0 is InputEventScreenTouch || P_0 is InputEventScreenDrag) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			Method1420_A(P_0);
		}
		if (!Type976_p.IsMobile || !(P_0 is InputEventScreenTouch { Pressed: not false } inputEventScreenTouch) || Hud == null || Ticket == null || field1551_a || Type1422_Q.AnyOpen || State != Phase.Playing || Game == null || !Game.Running || !ToolOk)
		{
			return;
		}
		Key key = Hud.Method914_A(inputEventScreenTouch.Position);
		if (key != Key.None)
		{
			GetViewport().SetInputAsHandled();
			try
			{
				Game.Virtual_A(new InputEventKey
				{
					Keycode = key,
					PhysicalKeycode = key,
					Pressed = true
				});
			}
			catch (Exception value)
			{
				GD.PushError($"[Bench] {Game.GetType().Name}.OnInput failed: {value}");
				Method1433_A(Game, 0.6f);
			}
		}
	}

	public override void _UnhandledInput(InputEvent P_0)
	{
		if (Ticket == null || field1551_a || Type1422_Q.AnyOpen || Type841_x.Root == null || Type841_x.Root.Transitioning)
		{
			return;
		}
        // While the bench is dark a center tap finds the light. Once lit,
        // central touches belong to the repair and the lamp switch stays available.
        if (Type841_x.Sim?.OutageNow == true && blackoutView != null && !blackoutView.Lit &&
            blackoutView.CenterTap(P_0, GetViewport().GetVisibleRect().Size))
        {
            GetViewport().SetInputAsHandled();
            return;
        }
		if (P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } inputEventKey)
		{
			int num;
			if (keycode < Key.Key1 || keycode > Key.Key9)
			{
				Key keycode2 = inputEventKey.Keycode;
				num = ((keycode2 >= Key.Kp1 && keycode2 <= Key.Kp9) ? ((int)(inputEventKey.Keycode - 4194439) + 1) : 0);
			}
			else
			{
				num = (int)(inputEventKey.Keycode - 49) + 1;
			}
			int num2 = num;
			if (num2 > 0)
			{
				if (Hud.Tools.Visible && Hud.Tools.Method1004_a(num2))
				{
					GetViewport().SetInputAsHandled();
				}
				return;
			}
			if (inputEventKey.Keycode == Key.Tab)
			{
				Hud.Drawer.Method1056_B();
				GetViewport().SetInputAsHandled();
				return;
			}
		}
		InputEventMouseButton inputEventMouseButton;
		bool flag;
		if (ZoomEnabled)
		{
			inputEventMouseButton = P_0 as InputEventMouseButton;
			if (inputEventMouseButton != null && inputEventMouseButton.Pressed)
			{
				MouseButton buttonIndex = inputEventMouseButton.ButtonIndex;
				if ((ulong)(buttonIndex - 4) <= 1uL)
				{
					flag = true;
					goto IL_0136;
				}
			}
			flag = false;
			goto IL_0136;
		}
		goto IL_019f;
		IL_0136:
		if (flag)
		{
			Method1414_A((inputEventMouseButton.ButtonIndex == MouseButton.WheelUp) ? 1.16f : 0.862069f, MouseScreen);
			GetViewport().SetInputAsHandled();
			return;
		}
		if (P_0 is InputEventMouseMotion inputEventMouseMotion && (inputEventMouseMotion.ButtonMask & (MouseButtonMask.Right | MouseButtonMask.Middle)) != (MouseButtonMask)0L)
		{
			Method1415_A(inputEventMouseMotion.Relative);
			GetViewport().SetInputAsHandled();
			return;
		}
		goto IL_019f;
		IL_019f:
		bool flag2 = P_0 is InputEventMouseButton inputEventMouseButton2 && inputEventMouseButton2.ButtonIndex == MouseButton.Left && inputEventMouseButton2.Pressed && field1584_A.Count < 2;
		if (flag2)
		{
			MouseDown = true;
		}
		if (State == Phase.Free)
		{
			try
			{
				field1595_A?.Method1972_A(P_0);
				return;
			}
			catch (Exception value)
			{
				GD.PushError($"[Bench] free bench OnInput failed: {value}");
				return;
			}
		}
		if (State == Phase.Playing && Game != null && Game.Running)
		{
			if (ToolOk)
			{
				try
				{
					Game.Virtual_A(P_0);
					return;
				}
				catch (Exception value2)
				{
					GD.PushError($"[Bench] {Game.GetType().Name}.OnInput failed: {value2}");
					Method1433_A(Game, 0.6f);
					return;
				}
			}
			if (flag2)
			{
				Method1427_A(true);
			}
		}
		else if (flag2 && State == Phase.WaitTool)
		{
			Method1427_A(true);
		}
	}

	public void Method1449_A(bool P_0, float P_1 = 0.45f)
	{
		if (DeviceHolder == null || field1557_C == P_0)
		{
			return;
		}
		bool num = Hands?.Right != null && Mathf.IsEqualApprox(Hands.Right.field897_A, WorkHeight);
		field1557_C = P_0;
		if (num)
		{
			Hands.Right.field897_A = WorkHeight;
		}
		field1558_A?.Kill();
		Vector3 vector = Layout.Method1122_A("device");
		Vector3 vector2 = Layout.Method1122_A("aside") + new Vector3(0f, 0.03f, 0f);
		if (P_1 <= 0f || !IsInsideTree())
		{
			DeviceHolder.Position = (P_0 ? vector2 : vector);
			DeviceHolder.Visible = !P_0;
			if (field1562_c != null)
			{
				field1562_c.Visible = !P_0;
			}
			return;
		}
		DeviceHolder.Visible = true;
		if (field1562_c != null && P_0)
		{
			field1562_c.Visible = false;
		}
		field1558_A = CreateTween();
		field1558_A.TweenProperty(DeviceHolder, "position", P_0 ? vector2 : vector, P_1).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
		if (P_0)
		{
			field1558_A.TweenCallback(Callable.From(() => DeviceHolder.Visible = false));
		}
		else
		{
			field1558_A.TweenCallback(Callable.From(delegate
			{
				if (field1562_c != null)
				{
					field1562_c.Visible = true;
				}
			}));
		}
		Type841_x.Audio?.Method561_A(P_0 ? "device_pickup" : "device_place", -12f);
	}

	public Node3D Method1451_A(string P_0, Vector3 P_1, float P_2 = 0f, bool P_3 = true)
	{
		string text = P_0 ?? "";
		if (!text.StartsWith("res://"))
		{
			text = "res://assets/models/bench_dev/" + P_0 + ".glb";
			if (!ResourceLoader.Exists(text))
			{
				text = "res://assets/models/bench_tools/" + P_0 + ".glb";
			}
		}
		Node3D node3D = Type128_j.Method1121_A(text);
		if (node3D == null)
		{
			return null;
		}
		Node3D node3D2 = node3D.Method10163_a("CardTextId");
		if (node3D2 != null)
		{
			node3D2.Visible = !Type870_c.English;
		}
		Node3D node3D3 = node3D.Method10163_a("CardTextEn");
		if (node3D3 != null)
		{
			node3D3.Visible = Type870_c.English;
		}
		node3D.Name = "Prop_" + (P_0 ?? "x").GetFile().GetBaseName();
		field1547_B.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		node3D.RotationDegrees = new Vector3(0f, P_2, 0f);
		node3D.Position = P_1;
		node3D.SetMeta("bench_home", P_1);
		field1556_A.Add(node3D);
		if (!P_3 || !IsInsideTree())
		{
			return node3D;
		}
		node3D.Position = P_1 + new Vector3(0f, 0.05f, -0.04f);
		node3D.Scale = Vector3.One * 0.85f;
		Tween tween = node3D.CreateTween().SetParallel();
		tween.TweenProperty(node3D, "position", P_1, 0.3400000035762787).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(node3D, "scale", Vector3.One, 0.30000001192092896).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		Type841_x.Audio?.Method561_A("device_place", -14f, 1.2f);
		return node3D;
	}

	public Vector3 Method1452_A(Node3D P_0, string P_1)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0))
		{
			return base.GlobalPosition;
		}
		Vector3 vector = (P_0.HasMeta("bench_home") ? P_0.GetMeta("bench_home").AsVector3() : P_0.Position);
		Transform3D transform3D = new Transform3D(Basis.FromEuler(P_0.Rotation, EulerOrder.Yxz), vector);
		Node3D node3D = (string.IsNullOrEmpty(P_1) ? null : P_0.Method10163_a(P_1));
		if (node3D == null)
		{
			return ToGlobal(vector);
		}
		Transform3D transform3D2 = node3D.Transform;
		Node3D node3D2 = node3D.GetParent() as Node3D;
		while (node3D2 != null && node3D2 != P_0)
		{
			transform3D2 = node3D2.Transform * transform3D2;
			node3D2 = node3D2.GetParent() as Node3D;
		}
		return ToGlobal((transform3D * transform3D2).Origin);
	}

	public void Method1453_B(Node3D P_0)
	{
		if (P_0 != null && GodotObject.IsInstanceValid(P_0))
		{
			field1556_A.Remove(P_0);
			P_0.QueueFree();
		}
	}

	private Vector3 Method1454_h()
	{
		if (Layout.Method1123_a("tray"))
		{
			return Layout.Method1122_A("tray");
		}
		Vector3 vector = Layout.Method1122_A("device");
		float num = vector.Z - 0.085f;
		if (DeviceRoot != null && DeviceRoot.IsInsideTree())
		{
			Aabb aabb = Type260_u.Method1929_b(DeviceHolder);
			num = vector.Z + (aabb.Position.Z - 0.25f * aabb.Size.Y) * DeviceHolder.Scale.Z;
		}
		return new Vector3(vector.X + 0.012f, 0f, Mathf.Clamp(num - 0.047f, -0.21f, -0.1f));
	}

	private Aabb Method1455_A(Aabb P_0)
	{
		return base.GlobalTransform.AffineInverse() * P_0;
	}

	public Vector3 Method1456_I()
	{
		Method1457_i();
		return field1549_C.GlobalPosition + new Vector3(0f, 0.0035f, 0f);
	}

	private void Method1457_i()
	{
		if (field1549_C == null || !GodotObject.IsInstanceValid(field1549_C))
		{
			field1549_C = new Node3D
			{
				Name = "Tray",
				Position = Method1454_h()
			};
			field1562_c.AddChild(field1549_C, forceReadableName: false, InternalMode.Disabled);
			StandardMaterial3D materialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#56606E"),
				Roughness = 0.45f,
				Metallic = 0.55f
			};
			StandardMaterial3D materialOverride2 = new StandardMaterial3D
			{
				AlbedoColor = new Color("#39414D"),
				Roughness = 0.6f,
				Metallic = 0.3f
			};
			MeshInstance3D node = new MeshInstance3D
			{
				Mesh = new CylinderMesh
				{
					TopRadius = 0.034f,
					BottomRadius = 0.03f,
					Height = 0.007f,
					RadialSegments = 14,
					Rings = 1
				},
				Position = new Vector3(0f, 0.0035f, 0f),
				MaterialOverride = materialOverride
			};
			MeshInstance3D node2 = new MeshInstance3D
			{
				Mesh = new CylinderMesh
				{
					TopRadius = 0.029f,
					BottomRadius = 0.029f,
					Height = 0.001f,
					RadialSegments = 14,
					Rings = 1
				},
				Position = new Vector3(0f, 0.0068f, 0f),
				MaterialOverride = materialOverride2
			};
			field1549_C.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			field1549_C.AddChild(node2, forceReadableName: false, InternalMode.Disabled);
			field1549_C.RotationDegrees = new Vector3(0f, 13f, 0f);
			field1549_C.Scale = Vector3.One * 0.6f;
			field1549_C.CreateTween().TweenProperty(field1549_C, "scale", Vector3.One, 0.25).SetTrans(Tween.TransitionType.Back)
				.SetEase(Tween.EaseType.Out);
		}
	}

	public Vector3 Method1458_J()
	{
		Method1457_i();
		int num = field1559_a++;
		float s = (float)num * 2.39996f + (float)field1560_A.NextDouble() * 0.5f;
		float num2 = 0.006f + 0.016f * Mathf.Sqrt(((float)(num % 9) + 0.5f) / 9f);
		return field1549_C.GlobalPosition + new Vector3(Mathf.Cos(s) * num2, 0.0075f, Mathf.Sin(s) * num2);
	}

	public Node3D Method1459_A(Node3D P_0, float P_1 = 0.5f, bool P_2 = false)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree())
		{
			return null;
		}
		Method1461_C(P_0);
		if (!(P_0.Duplicate() is Node3D node3D))
		{
			P_0.Visible = false;
			return null;
		}
		Dresser?.Method1876_a(P_0);
		Transform3D globalTransform = P_0.GlobalTransform;
		Method1457_i();
		field1562_c.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		node3D.Name = "Tray_" + P_0.Name;
		node3D.GlobalTransform = globalTransform;
		node3D.Visible = true;
		Type260_u.Method1926_a(node3D, null);
		Fx.Method687_A(P_0, false);
		P_0.Visible = false;
		Dresser?.Method1877_B(P_0);
		Aabb aabb = Type260_u.Method1930_C(node3D);
		Vector3 globalPosition = node3D.GlobalPosition;
		float num = Mathf.Max(aabb.Size.X, aabb.Size.Z);
		Vector3 vector2;
		if (num > 0.03f)
		{
			Vector3 globalPosition2 = field1549_C.GlobalPosition;
			if (field1563_b > globalPosition2.X)
			{
				field1563_b = globalPosition2.X - 0.034f - 0.012f;
			}
			float num2 = field1563_b - aabb.Size.X * 0.5f;
			field1563_b = num2 - aabb.Size.X * 0.5f - 0.008f;
			Vector3 vector = new Vector3(num2, 0f, globalPosition2.Z + 0.034f - aabb.Size.Z * 0.5f);
			Vector3 center = aabb.GetCenter();
			vector2 = new Vector3(vector.X + (globalPosition.X - center.X), base.GlobalPosition.Y + 0.0005f, vector.Z + (globalPosition.Z - center.Z));
		}
		else
		{
			vector2 = Method1458_J();
		}
		vector2.Y += globalPosition.Y - aabb.Position.Y;
		if (P_2)
		{
			field1561_A[P_0] = node3D;
		}
		if (P_1 <= 0f)
		{
			node3D.GlobalPosition = vector2;
			if (num <= 0.03f)
			{
				node3D.Rotation += new Vector3(0f, (float)field1560_A.NextDouble() * ((float)Math.PI * 2f), 0f);
			}
			return node3D;
		}
		Fx.Method710_A(node3D, vector2, P_1, 0.05f, (num > 0.03f) ? 0f : 0.35f)?.TweenCallback(Callable.From(delegate
		{
			Type841_x.Audio?.Method561_A("screw_done", -10f, 0.9f);
		}));
		return node3D;
	}

	public Node3D Method1460_b(Node3D P_0)
	{
		if (P_0 == null || !field1561_A.TryGetValue(P_0, out var value) || !GodotObject.IsInstanceValid(value))
		{
			return null;
		}
		return value;
	}

	public void Method1461_C(Node3D P_0)
	{
		if (P_0 != null && field1561_A.TryGetValue(P_0, out var value))
		{
			field1561_A.Remove(P_0);
			if (GodotObject.IsInstanceValid(value))
			{
				value.QueueFree();
			}
		}
	}

	public Tween Method1462_a(Node3D P_0, float P_1 = 0.4f)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || Dresser == null)
		{
			return null;
		}
		Node3D field1740_A = Method1460_b(P_0);
		field1561_A.Remove(P_0);
		Dresser.Method1877_B(P_0);
		if (field1740_A == null)
		{
			P_0.Visible = true;
			return null;
		}
		Transform3D globalTransform = P_0.GlobalTransform;
		Tween tween = Fx.Method710_A(field1740_A, globalTransform.Origin, P_1, 0.04f);
		if (tween == null)
		{
			field1740_A.QueueFree();
			P_0.Visible = true;
			return null;
		}
		tween.Parallel().TweenProperty(field1740_A, "global_basis", globalTransform.Basis, P_1);
		tween.TweenCallback(Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(field1740_A))
			{
				field1740_A.QueueFree();
			}
			if (GodotObject.IsInstanceValid(P_0))
			{
				P_0.Visible = true;
			}
		}));
		return tween;
	}

	private void Method1463_A(Type1087_B P_0)
	{
		if (P_0 != null && P_0.Kind == StepKind.Screws && !P_0.Closing)
		{
			foreach (Node3D item in Dresser.Method1874_C(P_0))
			{
				if (!item.Visible && Method1460_b(item) == null)
				{
					Method1459_A(item, 0f, true);
				}
			}
			if (Ticket.Device.IsPhone)
			{
				Node3D node3D = Dresser.Method1854_a("Shield");
				if (node3D != null && !node3D.Visible && Method1460_b(node3D) == null)
				{
					Method1459_A(node3D, 0f, true);
				}
			}
		}
		foreach (KeyValuePair<Node3D, Node3D> item2 in field1561_A.ToList())
		{
			if (!GodotObject.IsInstanceValid(item2.Key) || item2.Key.Visible)
			{
				Method1461_C(item2.Key);
			}
		}
	}

	private void Method1466_j()
	{
		field1595_A = new Type262_V(this);
		field1595_A.Method1959_a();
		Hud.C(Method1470_L);
		Hud.Method876_B();
	}

	internal void Method1467_K()
	{
		Type1105_J type1105_J = Ticket?.Free;
		if (type1105_J != null)
		{
			if (type1105_J.CoverOff)
			{
				Method1463_A(Type262_V.Method1955_A(false));
			}
			Method1463_A(null);
		}
	}

	private void Method1468_k()
	{
		Method1439_f();
		field1596_A = null;
		RequiredTool = null;
		Hud.Tools.Method1006_b(null);
		Hud.Method924_A(null);
		Hud.Drawer.Method1055_A(false, false);
		Method1428_A(Phase.Free);
		field1595_A.Method1960_B();
		Hud.Method876_B();
	}

	internal bool Method1469_a(Type1087_B P_0)
	{
		if (field1595_A == null || State != Phase.Free || P_0 == null || field1551_a)
		{
			return false;
		}
		field1595_A.Method1961_b();
		Method1439_f();
		field1596_A = P_0;
		int num = (StepIndex = field1595_A.Method1981_a(P_0));
		Ctx.Rng = new Random(Ticket.Seed * 397 + num * 7919 + (int)P_0.Kind * 31 + 13);
		Game = Type736_p.Method5694_B(P_0.Kind);
		Game.Ctx = Ctx;
		Game.Step = P_0;
		Game.StepIndex = num;
		Game.field7031_A = Method1433_A;
		field1548_b.AddChild(Game, forceReadableName: false, InternalMode.Disabled);
		RequiredTool = (string.IsNullOrEmpty(P_0.Tool) ? null : P_0.Tool);
		Hud.Tools.Method1006_b(RequiredTool);
		Hud.Method876_B();
		field1597_A = new HashSet<Node>(field1562_c.GetChildren());
		Hud.Method881_A(true);
		Hud.Drawer.Method1054_D(string.IsNullOrEmpty(P_0.Part) ? null : P_0.Part);
		Hud.Drawer.Method1055_A(P_0.Kind == StepKind.Install, false);
		Method1428_A(Phase.WaitTool);
		Method1431_d();
		return true;
	}

	private void Method1470_L()
	{
		Method1471_l();
	}

	public bool Method1471_l()
	{
		bool flag = field1595_A == null || field1551_a || Game == null;
		if (!flag)
		{
			Phase state = State;
			bool flag2 = (uint)(state - 2) <= 2u;
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		if (Type841_x.Root == null || Type841_x.Root.Transitioning)
		{
			return false;
		}
		MiniGame game = Game;
		if (game is InstallGame && game.field7028_b)
		{
			return false;
		}
		Method1438_F();
		Method1434_e();
		if (field1597_A != null)
		{
			foreach (Node child in field1562_c.GetChildren())
			{
				if (child != field1549_C && !field1597_A.Contains(child) && !field1561_A.ContainsValue(child as Node3D))
				{
					child.QueueFree();
				}
			}
		}
		field1597_A = null;
		Type841_x.Audio?.Method561_A("ui_cancel", -4f);
		Method1468_k();
		return true;
	}

	internal void Method1472_M()
	{
		if (field1595_A == null || State != Phase.Free || field1551_a)
		{
			return;
		}
		field1595_A.Method1961_b();
		Method1428_A(Phase.Report);
		Hud.Method876_B();
		Hands.Right.Method801_a();
		Hands.Left.Method801_a();
		Multimeter.Method1315_A(false);
		RepairReport repairReport = new RepairReport(Ticket);
		repairReport.A(Method1445_H);
		repairReport.B(delegate
		{
			if (!field1551_a && State == Phase.Report)
			{
				Method1436_a(false);
				Multimeter.Method1315_A(CurrentTool == "multimeter");
				Method1468_k();
			}
		});
		repairReport.Method14110_B();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(62)
		{
			new MethodInfo(Type169_a.field1608_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1609_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1610_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1611_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1612_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "desk", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1613_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "stage", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "scale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1614_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "desk", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1615_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1616_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1617_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1618_F, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1619_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "strength", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1620_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pixels", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1621_g, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "local", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1622_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "cameraToTarget", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1623_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1624_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1625_i, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1626_J, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1627_j, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1628_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1629_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1630_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "error", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1631_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1632_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1633_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1634_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1635_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1636_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "game", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "score", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1637_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1638_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1639_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "game", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1640_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1641_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1642_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1643_r, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "score", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1644_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "serveCounter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1645_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1646_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1647_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1648_U, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1649_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1650_V, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1651_v, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "aside", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1652_W, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "model", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "benchPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yawDegrees", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1653_w, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prop", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "childName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1654_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prop", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1655_x, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1656_Y, new PropertyInfo(Variant.Type.Aabb, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Aabb, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1657_y, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1658_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1659_z, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1660_aA, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "part", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "store", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1661_aa, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "original", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1662_aB, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "original", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type169_a.field1663_ab, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Tween"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "original", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type169_a.field1664_aC, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1665_ac, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1666_aD, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1667_ad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1668_aE, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type169_a.field1669_ae, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type169_a.field1608_A && P_1.Count == 0)
		{
			Method1394_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1609_a && P_1.Count == 0)
		{
			Method1395_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1610_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1611_b && P_1.Count == 0)
		{
			Method1397_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1612_C && P_1.Count == 2)
		{
			Method1398_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1613_c && P_1.Count == 2)
		{
			Method1399_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1614_D && P_1.Count == 1)
		{
			Method1400_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1615_d && P_1.Count == 0)
		{
			Method1401_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1616_E && P_1.Count == 0)
		{
			Method1402_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1617_e && P_1.Count == 0)
		{
			Method1403_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1618_F && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method1404_D());
			return true;
		}
		if (method == Type169_a.field1619_f && P_1.Count == 1)
		{
			Method1405_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1620_G && P_1.Count == 1)
		{
			Method1415_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1621_g && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1416_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type169_a.field1622_H && P_1.Count == 1)
		{
			Method1417_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1623_h && P_1.Count == 1)
		{
			Method1420_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1624_I && P_1.Count == 1)
		{
			Method1421_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1625_i && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1422_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type169_a.field1626_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method1423_a(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type169_a.field1627_j && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1424_b(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type169_a.field1628_K && P_1.Count == 1)
		{
			Method1425_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1629_k && P_1.Count == 1)
		{
			Method1426_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1630_L && P_1.Count == 1)
		{
			Method1427_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1631_l && P_1.Count == 1)
		{
			Method1428_A(VariantUtils.ConvertTo<Phase>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1632_M && P_1.Count == 1)
		{
			Method1429_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1633_m && P_1.Count == 1)
		{
			Method1430_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1634_N && P_1.Count == 0)
		{
			Method1431_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1635_n && P_1.Count == 0)
		{
			Method1432_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1636_O && P_1.Count == 2)
		{
			Method1433_A(VariantUtils.ConvertTo<MiniGame>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1637_o && P_1.Count == 0)
		{
			Method1434_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1638_P && P_1.Count == 1)
		{
			Method1436_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1639_p && P_1.Count == 1)
		{
			Method1437_A(VariantUtils.ConvertTo<MiniGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1640_Q && P_1.Count == 0)
		{
			Method1438_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1641_q && P_1.Count == 0)
		{
			Method1439_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1642_R && P_1.Count == 1)
		{
			Method1440_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1643_r && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1441_C(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type169_a.field1644_S && P_1.Count == 1)
		{
			Method1442_B(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1645_s && P_1.Count == 0)
		{
			Method1443_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1646_T && P_1.Count == 0)
		{
			Method1444_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1647_t && P_1.Count == 0)
		{
			Method1445_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1648_U && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1649_u && P_1.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1650_V && P_1.Count == 1)
		{
			_UnhandledInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1651_v && P_1.Count == 2)
		{
			Method1449_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1652_W && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method1451_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3])));
			return true;
		}
		if (method == Type169_a.field1653_w && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1452_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type169_a.field1654_X && P_1.Count == 1)
		{
			Method1453_B(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1655_x && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1454_h());
			return true;
		}
		if (method == Type169_a.field1656_Y && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method1455_A(VariantUtils.ConvertTo<Aabb>(in P_1[0])));
			return true;
		}
		if (method == Type169_a.field1657_y && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1456_I());
			return true;
		}
		if (method == Type169_a.field1658_Z && P_1.Count == 0)
		{
			Method1457_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1659_z && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method1458_J());
			return true;
		}
		if (method == Type169_a.field1660_aA && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method1459_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type169_a.field1661_aa && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method1460_b(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type169_a.field1662_aB && P_1.Count == 1)
		{
			Method1461_C(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1663_ab && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Tween>(Method1462_a(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type169_a.field1664_aC && P_1.Count == 0)
		{
			Method1466_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1665_ac && P_1.Count == 0)
		{
			Method1467_K();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1666_aD && P_1.Count == 0)
		{
			Method1468_k();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1667_ad && P_1.Count == 0)
		{
			Method1470_L();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1668_aE && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1471_l());
			return true;
		}
		if (method == Type169_a.field1669_ae && P_1.Count == 0)
		{
			Method1472_M();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method1475_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type169_a.field1612_C && P_1.Count == 2)
		{
			Method1398_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1613_c && P_1.Count == 2)
		{
			Method1399_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type169_a.field1614_D && P_1.Count == 1)
		{
			Method1400_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type169_a.field1608_A)
		{
			return true;
		}
		if (method == Type169_a.field1609_a)
		{
			return true;
		}
		if (method == Type169_a.field1610_B)
		{
			return true;
		}
		if (method == Type169_a.field1611_b)
		{
			return true;
		}
		if (method == Type169_a.field1612_C)
		{
			return true;
		}
		if (method == Type169_a.field1613_c)
		{
			return true;
		}
		if (method == Type169_a.field1614_D)
		{
			return true;
		}
		if (method == Type169_a.field1615_d)
		{
			return true;
		}
		if (method == Type169_a.field1616_E)
		{
			return true;
		}
		if (method == Type169_a.field1617_e)
		{
			return true;
		}
		if (method == Type169_a.field1618_F)
		{
			return true;
		}
		if (method == Type169_a.field1619_f)
		{
			return true;
		}
		if (method == Type169_a.field1620_G)
		{
			return true;
		}
		if (method == Type169_a.field1621_g)
		{
			return true;
		}
		if (method == Type169_a.field1622_H)
		{
			return true;
		}
		if (method == Type169_a.field1623_h)
		{
			return true;
		}
		if (method == Type169_a.field1624_I)
		{
			return true;
		}
		if (method == Type169_a.field1625_i)
		{
			return true;
		}
		if (method == Type169_a.field1626_J)
		{
			return true;
		}
		if (method == Type169_a.field1627_j)
		{
			return true;
		}
		if (method == Type169_a.field1628_K)
		{
			return true;
		}
		if (method == Type169_a.field1629_k)
		{
			return true;
		}
		if (method == Type169_a.field1630_L)
		{
			return true;
		}
		if (method == Type169_a.field1631_l)
		{
			return true;
		}
		if (method == Type169_a.field1632_M)
		{
			return true;
		}
		if (method == Type169_a.field1633_m)
		{
			return true;
		}
		if (method == Type169_a.field1634_N)
		{
			return true;
		}
		if (method == Type169_a.field1635_n)
		{
			return true;
		}
		if (method == Type169_a.field1636_O)
		{
			return true;
		}
		if (method == Type169_a.field1637_o)
		{
			return true;
		}
		if (method == Type169_a.field1638_P)
		{
			return true;
		}
		if (method == Type169_a.field1639_p)
		{
			return true;
		}
		if (method == Type169_a.field1640_Q)
		{
			return true;
		}
		if (method == Type169_a.field1641_q)
		{
			return true;
		}
		if (method == Type169_a.field1642_R)
		{
			return true;
		}
		if (method == Type169_a.field1643_r)
		{
			return true;
		}
		if (method == Type169_a.field1644_S)
		{
			return true;
		}
		if (method == Type169_a.field1645_s)
		{
			return true;
		}
		if (method == Type169_a.field1646_T)
		{
			return true;
		}
		if (method == Type169_a.field1647_t)
		{
			return true;
		}
		if (method == Type169_a.field1648_U)
		{
			return true;
		}
		if (method == Type169_a.field1649_u)
		{
			return true;
		}
		if (method == Type169_a.field1650_V)
		{
			return true;
		}
		if (method == Type169_a.field1651_v)
		{
			return true;
		}
		if (method == Type169_a.field1652_W)
		{
			return true;
		}
		if (method == Type169_a.field1653_w)
		{
			return true;
		}
		if (method == Type169_a.field1654_X)
		{
			return true;
		}
		if (method == Type169_a.field1655_x)
		{
			return true;
		}
		if (method == Type169_a.field1656_Y)
		{
			return true;
		}
		if (method == Type169_a.field1657_y)
		{
			return true;
		}
		if (method == Type169_a.field1658_Z)
		{
			return true;
		}
		if (method == Type169_a.field1659_z)
		{
			return true;
		}
		if (method == Type169_a.field1660_aA)
		{
			return true;
		}
		if (method == Type169_a.field1661_aa)
		{
			return true;
		}
		if (method == Type169_a.field1662_aB)
		{
			return true;
		}
		if (method == Type169_a.field1663_ab)
		{
			return true;
		}
		if (method == Type169_a.field1664_aC)
		{
			return true;
		}
		if (method == Type169_a.field1665_ac)
		{
			return true;
		}
		if (method == Type169_a.field1666_aD)
		{
			return true;
		}
		if (method == Type169_a.field1667_ad)
		{
			return true;
		}
		if (method == Type169_a.field1668_aE)
		{
			return true;
		}
		if (method == Type169_a.field1669_ae)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type170_B.field1670_A)
		{
			Hud = VariantUtils.ConvertTo<BenchHud>(in value);
			return true;
		}
		if (name == Type170_B.field1671_a)
		{
			Hands = VariantUtils.ConvertTo<BenchHands>(in value);
			return true;
		}
		if (name == Type170_B.field1672_B)
		{
			Fx = VariantUtils.ConvertTo<BenchFx>(in value);
			return true;
		}
		if (name == Type170_B.field1673_b)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == Type170_B.field1674_C)
		{
			Multimeter = VariantUtils.ConvertTo<Type161_L>(in value);
			return true;
		}
		if (name == Type170_B.field1675_c)
		{
			DeviceHolder = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type170_B.field1676_D)
		{
			DeviceRoot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type170_B.field1677_d)
		{
			Game = VariantUtils.ConvertTo<MiniGame>(in value);
			return true;
		}
		if (name == Type170_B.field1678_E)
		{
			State = VariantUtils.ConvertTo<Phase>(in value);
			return true;
		}
		if (name == Type170_B.field1679_e)
		{
			StepIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type170_B.field1680_F)
		{
			CurrentTool = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type170_B.field1681_f)
		{
			RequiredTool = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type170_B.field1684_H)
		{
			MouseScreen = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type170_B.field1685_h)
		{
			PointerLift = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type170_B.field1687_i)
		{
			MouseDown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type170_B.field1692_L)
		{
			WallGlass = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1698_O)
		{
			field1546_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1699_o)
		{
			field1547_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type170_B.field1700_P)
		{
			field1548_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type170_B.field1701_p)
		{
			field1549_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type170_B.field1702_Q)
		{
			field1550_A = VariantUtils.ConvertTo<DirectionalLight3D>(in value);
			return true;
		}
		if (name == Type170_B.field1703_q)
		{
			field1551_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type170_B.field1704_R)
		{
			field1552_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type170_B.field1705_r)
		{
			field1553_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type170_B.field1706_S)
		{
			field1554_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1707_s)
		{
			field1557_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type170_B.field1708_T)
		{
			field1558_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type170_B.field1709_t)
		{
			field1559_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type170_B.field1710_U)
		{
			field1562_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type170_B.field1711_u)
		{
			field1563_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1712_V)
		{
			field1564_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type170_B.field1713_v)
		{
			field1565_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type170_B.field1714_W)
		{
			field1566_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type170_B.field1715_w)
		{
			field1567_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type170_B.field1716_X)
		{
			field1568_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1717_x)
		{
			field1569_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1718_Y)
		{
			field1570_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1719_y)
		{
			field1571_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1720_Z)
		{
			field1572_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1721_z)
		{
			field1573_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type170_B.field1722_aA)
		{
			field1579_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1723_aa)
		{
			field1580_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1724_aB)
		{
			field1581_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1725_ab)
		{
			field1582_D = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type170_B.field1726_aC)
		{
			field1583_d = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type170_B.field1727_ac)
		{
			field1585_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1728_aD)
		{
			field1586_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type170_B.field1729_ad)
		{
			field1588_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type170_B.field1730_aE)
		{
			field1589_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1731_ae)
		{
			field1591_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1732_aF)
		{
			field1593_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type170_B.field1733_af)
		{
			field1594_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type170_B.field1670_A)
		{
			value = VariantUtils.CreateFrom<BenchHud>(Hud);
			return true;
		}
		if (name == Type170_B.field1671_a)
		{
			value = VariantUtils.CreateFrom<BenchHands>(Hands);
			return true;
		}
		if (name == Type170_B.field1672_B)
		{
			value = VariantUtils.CreateFrom<BenchFx>(Fx);
			return true;
		}
		if (name == Type170_B.field1673_b)
		{
			value = VariantUtils.CreateFrom<Camera3D>(Camera);
			return true;
		}
		if (name == Type170_B.field1674_C)
		{
			value = VariantUtils.CreateFrom<Type161_L>(Multimeter);
			return true;
		}
		Node3D from;
		if (name == Type170_B.field1675_c)
		{
			from = DeviceHolder;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type170_B.field1676_D)
		{
			from = DeviceRoot;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type170_B.field1677_d)
		{
			value = VariantUtils.CreateFrom<MiniGame>(Game);
			return true;
		}
		if (name == Type170_B.field1678_E)
		{
			value = VariantUtils.CreateFrom<Phase>(State);
			return true;
		}
		int from2;
		if (name == Type170_B.field1679_e)
		{
			from2 = StepIndex;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		string from3;
		if (name == Type170_B.field1680_F)
		{
			from3 = CurrentTool;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type170_B.field1681_f)
		{
			from3 = RequiredTool;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		bool from4;
		if (name == Type170_B.field1682_G)
		{
			from4 = ToolOk;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1683_g)
		{
			from4 = CanSuspend;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		Vector2 from5;
		if (name == Type170_B.field1684_H)
		{
			from5 = MouseScreen;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type170_B.field1685_h)
		{
			from5 = PointerLift;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type170_B.field1686_I)
		{
			from5 = WorkScreen;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type170_B.field1687_i)
		{
			from4 = MouseDown;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1688_J)
		{
			from4 = MouseOverUi;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1689_j)
		{
			from4 = PointerOnDesk;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1690_K)
		{
			from4 = ZoomEnabled;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		float from6;
		if (name == Type170_B.field1691_k)
		{
			from6 = Zoom;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type170_B.field1692_L)
		{
			from6 = WallGlass;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type170_B.field1693_l)
		{
			from4 = CameraSettled;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1694_M)
		{
			from2 = NearFadeSurfaces;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type170_B.field1695_m)
		{
			from6 = WorkHeight;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type170_B.field1696_N)
		{
			from4 = DeviceAside;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1697_n)
		{
			from4 = IsFree;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type170_B.field1698_O)
		{
			value = VariantUtils.CreateFrom(in field1546_a);
			return true;
		}
		if (name == Type170_B.field1699_o)
		{
			value = VariantUtils.CreateFrom(in field1547_B);
			return true;
		}
		if (name == Type170_B.field1700_P)
		{
			value = VariantUtils.CreateFrom(in field1548_b);
			return true;
		}
		if (name == Type170_B.field1701_p)
		{
			value = VariantUtils.CreateFrom(in field1549_C);
			return true;
		}
		if (name == Type170_B.field1702_Q)
		{
			value = VariantUtils.CreateFrom(in field1550_A);
			return true;
		}
		if (name == Type170_B.field1703_q)
		{
			value = VariantUtils.CreateFrom(in field1551_a);
			return true;
		}
		if (name == Type170_B.field1704_R)
		{
			value = VariantUtils.CreateFrom(in field1552_B);
			return true;
		}
		if (name == Type170_B.field1705_r)
		{
			value = VariantUtils.CreateFrom(in field1553_b);
			return true;
		}
		if (name == Type170_B.field1706_S)
		{
			value = VariantUtils.CreateFrom(in field1554_B);
			return true;
		}
		if (name == Type170_B.field1707_s)
		{
			value = VariantUtils.CreateFrom(in field1557_C);
			return true;
		}
		if (name == Type170_B.field1708_T)
		{
			value = VariantUtils.CreateFrom(in field1558_A);
			return true;
		}
		if (name == Type170_B.field1709_t)
		{
			value = VariantUtils.CreateFrom(in field1559_a);
			return true;
		}
		if (name == Type170_B.field1710_U)
		{
			value = VariantUtils.CreateFrom(in field1562_c);
			return true;
		}
		if (name == Type170_B.field1711_u)
		{
			value = VariantUtils.CreateFrom(in field1563_b);
			return true;
		}
		if (name == Type170_B.field1712_V)
		{
			value = VariantUtils.CreateFrom(in field1564_B);
			return true;
		}
		if (name == Type170_B.field1713_v)
		{
			value = VariantUtils.CreateFrom(in field1565_A);
			return true;
		}
		if (name == Type170_B.field1714_W)
		{
			value = VariantUtils.CreateFrom(in field1566_a);
			return true;
		}
		if (name == Type170_B.field1715_w)
		{
			value = VariantUtils.CreateFrom(in field1567_B);
			return true;
		}
		if (name == Type170_B.field1716_X)
		{
			value = VariantUtils.CreateFrom(in field1568_C);
			return true;
		}
		if (name == Type170_B.field1717_x)
		{
			value = VariantUtils.CreateFrom(in field1569_c);
			return true;
		}
		if (name == Type170_B.field1718_Y)
		{
			value = VariantUtils.CreateFrom(in field1570_D);
			return true;
		}
		if (name == Type170_B.field1719_y)
		{
			value = VariantUtils.CreateFrom(in field1571_d);
			return true;
		}
		if (name == Type170_B.field1720_Z)
		{
			value = VariantUtils.CreateFrom(in field1572_E);
			return true;
		}
		if (name == Type170_B.field1721_z)
		{
			value = VariantUtils.CreateFrom(in field1573_b);
			return true;
		}
		if (name == Type170_B.field1722_aA)
		{
			value = VariantUtils.CreateFrom(in field1579_G);
			return true;
		}
		if (name == Type170_B.field1723_aa)
		{
			value = VariantUtils.CreateFrom(in field1580_g);
			return true;
		}
		if (name == Type170_B.field1724_aB)
		{
			value = VariantUtils.CreateFrom(in field1581_H);
			return true;
		}
		if (name == Type170_B.field1725_ab)
		{
			value = VariantUtils.CreateFrom(in field1582_D);
			return true;
		}
		if (name == Type170_B.field1726_aC)
		{
			value = VariantUtils.CreateFrom(in field1583_d);
			return true;
		}
		if (name == Type170_B.field1727_ac)
		{
			value = VariantUtils.CreateFrom(in field1585_h);
			return true;
		}
		if (name == Type170_B.field1728_aD)
		{
			value = VariantUtils.CreateFrom(in field1586_B);
			return true;
		}
		if (name == Type170_B.field1729_ad)
		{
			value = VariantUtils.CreateFrom(in field1588_c);
			return true;
		}
		if (name == Type170_B.field1730_aE)
		{
			value = VariantUtils.CreateFrom(in field1589_I);
			return true;
		}
		if (name == Type170_B.field1731_ae)
		{
			value = VariantUtils.CreateFrom(in field1591_J);
			return true;
		}
		if (name == Type170_B.field1732_aF)
		{
			value = VariantUtils.CreateFrom(in field1593_K);
			return true;
		}
		if (name == Type170_B.field1733_af)
		{
			value = VariantUtils.CreateFrom(in field1594_D);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type170_B.field1670_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1671_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1672_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1673_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1674_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1675_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1676_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1677_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type170_B.field1678_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type170_B.field1679_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type170_B.field1680_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type170_B.field1681_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1682_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1683_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type170_B.field1684_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type170_B.field1685_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type170_B.field1686_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1687_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1688_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1689_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1698_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1699_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1700_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1701_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1702_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1703_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1704_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1705_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1706_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1707_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1708_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type170_B.field1709_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type170_B.field1710_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1711_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type170_B.field1712_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type170_B.field1713_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type170_B.field1714_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type170_B.field1715_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1716_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1717_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1718_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1719_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1720_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type170_B.field1721_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1690_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1691_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1692_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1722_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1723_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1724_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type170_B.field1725_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type170_B.field1726_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1727_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type170_B.field1728_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1693_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1729_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1730_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type170_B.field1694_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1731_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1732_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type170_B.field1695_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1733_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1696_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type170_B.field1697_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type170_B.field1670_A, Variant.From<BenchHud>(Hud));
		P_0.AddProperty(Type170_B.field1671_a, Variant.From<BenchHands>(Hands));
		P_0.AddProperty(Type170_B.field1672_B, Variant.From<BenchFx>(Fx));
		P_0.AddProperty(Type170_B.field1673_b, Variant.From<Camera3D>(Camera));
		P_0.AddProperty(Type170_B.field1674_C, Variant.From<Type161_L>(Multimeter));
		P_0.AddProperty(Type170_B.field1675_c, Variant.From<Node3D>(DeviceHolder));
		P_0.AddProperty(Type170_B.field1676_D, Variant.From<Node3D>(DeviceRoot));
		P_0.AddProperty(Type170_B.field1677_d, Variant.From<MiniGame>(Game));
		P_0.AddProperty(Type170_B.field1678_E, Variant.From<Phase>(State));
		P_0.AddProperty(Type170_B.field1679_e, Variant.From<int>(StepIndex));
		P_0.AddProperty(Type170_B.field1680_F, Variant.From<string>(CurrentTool));
		P_0.AddProperty(Type170_B.field1681_f, Variant.From<string>(RequiredTool));
		P_0.AddProperty(Type170_B.field1684_H, Variant.From<Vector2>(MouseScreen));
		P_0.AddProperty(Type170_B.field1685_h, Variant.From<Vector2>(PointerLift));
		P_0.AddProperty(Type170_B.field1687_i, Variant.From<bool>(MouseDown));
		P_0.AddProperty(Type170_B.field1692_L, Variant.From<float>(WallGlass));
		P_0.AddProperty(Type170_B.field1698_O, Variant.From(in field1546_a));
		P_0.AddProperty(Type170_B.field1699_o, Variant.From(in field1547_B));
		P_0.AddProperty(Type170_B.field1700_P, Variant.From(in field1548_b));
		P_0.AddProperty(Type170_B.field1701_p, Variant.From(in field1549_C));
		P_0.AddProperty(Type170_B.field1702_Q, Variant.From(in field1550_A));
		P_0.AddProperty(Type170_B.field1703_q, Variant.From(in field1551_a));
		P_0.AddProperty(Type170_B.field1704_R, Variant.From(in field1552_B));
		P_0.AddProperty(Type170_B.field1705_r, Variant.From(in field1553_b));
		P_0.AddProperty(Type170_B.field1706_S, Variant.From(in field1554_B));
		P_0.AddProperty(Type170_B.field1707_s, Variant.From(in field1557_C));
		P_0.AddProperty(Type170_B.field1708_T, Variant.From(in field1558_A));
		P_0.AddProperty(Type170_B.field1709_t, Variant.From(in field1559_a));
		P_0.AddProperty(Type170_B.field1710_U, Variant.From(in field1562_c));
		P_0.AddProperty(Type170_B.field1711_u, Variant.From(in field1563_b));
		P_0.AddProperty(Type170_B.field1712_V, Variant.From(in field1564_B));
		P_0.AddProperty(Type170_B.field1713_v, Variant.From(in field1565_A));
		P_0.AddProperty(Type170_B.field1714_W, Variant.From(in field1566_a));
		P_0.AddProperty(Type170_B.field1715_w, Variant.From(in field1567_B));
		P_0.AddProperty(Type170_B.field1716_X, Variant.From(in field1568_C));
		P_0.AddProperty(Type170_B.field1717_x, Variant.From(in field1569_c));
		P_0.AddProperty(Type170_B.field1718_Y, Variant.From(in field1570_D));
		P_0.AddProperty(Type170_B.field1719_y, Variant.From(in field1571_d));
		P_0.AddProperty(Type170_B.field1720_Z, Variant.From(in field1572_E));
		P_0.AddProperty(Type170_B.field1721_z, Variant.From(in field1573_b));
		P_0.AddProperty(Type170_B.field1722_aA, Variant.From(in field1579_G));
		P_0.AddProperty(Type170_B.field1723_aa, Variant.From(in field1580_g));
		P_0.AddProperty(Type170_B.field1724_aB, Variant.From(in field1581_H));
		P_0.AddProperty(Type170_B.field1725_ab, Variant.From(in field1582_D));
		P_0.AddProperty(Type170_B.field1726_aC, Variant.From(in field1583_d));
		P_0.AddProperty(Type170_B.field1727_ac, Variant.From(in field1585_h));
		P_0.AddProperty(Type170_B.field1728_aD, Variant.From(in field1586_B));
		P_0.AddProperty(Type170_B.field1729_ad, Variant.From(in field1588_c));
		P_0.AddProperty(Type170_B.field1730_aE, Variant.From(in field1589_I));
		P_0.AddProperty(Type170_B.field1731_ae, Variant.From(in field1591_J));
		P_0.AddProperty(Type170_B.field1732_aF, Variant.From(in field1593_K));
		P_0.AddProperty(Type170_B.field1733_af, Variant.From(in field1594_D));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type170_B.field1670_A, out var value))
		{
			Hud = value.As<BenchHud>();
		}
		if (P_0.TryGetProperty(Type170_B.field1671_a, out var value2))
		{
			Hands = value2.As<BenchHands>();
		}
		if (P_0.TryGetProperty(Type170_B.field1672_B, out var value3))
		{
			Fx = value3.As<BenchFx>();
		}
		if (P_0.TryGetProperty(Type170_B.field1673_b, out var value4))
		{
			Camera = value4.As<Camera3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1674_C, out var value5))
		{
			Multimeter = value5.As<Type161_L>();
		}
		if (P_0.TryGetProperty(Type170_B.field1675_c, out var value6))
		{
			DeviceHolder = value6.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1676_D, out var value7))
		{
			DeviceRoot = value7.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1677_d, out var value8))
		{
			Game = value8.As<MiniGame>();
		}
		if (P_0.TryGetProperty(Type170_B.field1678_E, out var value9))
		{
			State = value9.As<Phase>();
		}
		if (P_0.TryGetProperty(Type170_B.field1679_e, out var value10))
		{
			StepIndex = value10.As<int>();
		}
		if (P_0.TryGetProperty(Type170_B.field1680_F, out var value11))
		{
			CurrentTool = value11.As<string>();
		}
		if (P_0.TryGetProperty(Type170_B.field1681_f, out var value12))
		{
			RequiredTool = value12.As<string>();
		}
		if (P_0.TryGetProperty(Type170_B.field1684_H, out var value13))
		{
			MouseScreen = value13.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type170_B.field1685_h, out var value14))
		{
			PointerLift = value14.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type170_B.field1687_i, out var value15))
		{
			MouseDown = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type170_B.field1692_L, out var value16))
		{
			WallGlass = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1698_O, out var value17))
		{
			field1546_a = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1699_o, out var value18))
		{
			field1547_B = value18.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1700_P, out var value19))
		{
			field1548_b = value19.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1701_p, out var value20))
		{
			field1549_C = value20.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1702_Q, out var value21))
		{
			field1550_A = value21.As<DirectionalLight3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1703_q, out var value22))
		{
			field1551_a = value22.As<bool>();
		}
		if (P_0.TryGetProperty(Type170_B.field1704_R, out var value23))
		{
			field1552_B = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type170_B.field1705_r, out var value24))
		{
			field1553_b = value24.As<bool>();
		}
		if (P_0.TryGetProperty(Type170_B.field1706_S, out var value25))
		{
			field1554_B = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1707_s, out var value26))
		{
			field1557_C = value26.As<bool>();
		}
		if (P_0.TryGetProperty(Type170_B.field1708_T, out var value27))
		{
			field1558_A = value27.As<Tween>();
		}
		if (P_0.TryGetProperty(Type170_B.field1709_t, out var value28))
		{
			field1559_a = value28.As<int>();
		}
		if (P_0.TryGetProperty(Type170_B.field1710_U, out var value29))
		{
			field1562_c = value29.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type170_B.field1711_u, out var value30))
		{
			field1563_b = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1712_V, out var value31))
		{
			field1564_B = value31.As<int>();
		}
		if (P_0.TryGetProperty(Type170_B.field1713_v, out var value32))
		{
			field1565_A = value32.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type170_B.field1714_W, out var value33))
		{
			field1566_a = value33.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type170_B.field1715_w, out var value34))
		{
			field1567_B = value34.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type170_B.field1716_X, out var value35))
		{
			field1568_C = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1717_x, out var value36))
		{
			field1569_c = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1718_Y, out var value37))
		{
			field1570_D = value37.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1719_y, out var value38))
		{
			field1571_d = value38.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1720_Z, out var value39))
		{
			field1572_E = value39.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1721_z, out var value40))
		{
			field1573_b = value40.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type170_B.field1722_aA, out var value41))
		{
			field1579_G = value41.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1723_aa, out var value42))
		{
			field1580_g = value42.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1724_aB, out var value43))
		{
			field1581_H = value43.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1725_ab, out var value44))
		{
			field1582_D = value44.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type170_B.field1726_aC, out var value45))
		{
			field1583_d = value45.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type170_B.field1727_ac, out var value46))
		{
			field1585_h = value46.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1728_aD, out var value47))
		{
			field1586_B = value47.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type170_B.field1729_ad, out var value48))
		{
			field1588_c = value48.As<bool>();
		}
		if (P_0.TryGetProperty(Type170_B.field1730_aE, out var value49))
		{
			field1589_I = value49.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1731_ae, out var value50))
		{
			field1591_J = value50.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1732_aF, out var value51))
		{
			field1593_K = value51.As<float>();
		}
		if (P_0.TryGetProperty(Type170_B.field1733_af, out var value52))
		{
			field1594_D = value52.As<bool>();
		}
	}

	[CompilerGenerated]
	private bool Method1484_m()
	{
		return DeviceHolder.Visible = false;
	}

	[CompilerGenerated]
	private void Method1485_N()
	{
		if (field1562_c != null)
		{
			field1562_c.Visible = true;
		}
	}

	[CompilerGenerated]
	private void Method1486_n()
	{
		if (!field1551_a && State == Phase.Report)
		{
			Method1436_a(false);
			Multimeter.Method1315_A(CurrentTool == "multimeter");
			Method1468_k();
		}
	}
}
