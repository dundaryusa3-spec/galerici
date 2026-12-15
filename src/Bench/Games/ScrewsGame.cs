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
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_G;

[Type730_o(StepKind.Screws)]
[ScriptPath("res://src/Bench/Games/ScrewsGame.cs")]
public class ScrewsGame : MiniGame
{
	private sealed class Type553_A
	{
		public Node3D field4896_A;

		public Transform3D field4897_A;

		public Transform3D field4898_a;

		public Vector3 field4899_A;

		public Vector3 field4900_a;

		public float field4901_A;

		public float field4902_a;

		public float field4903_B;

		public int field4904_A;

		public int field4905_a;

		public bool field4906_A;

		public bool field4907_a;

		public bool field4908_B;

		public bool field4909_b;

		public float field4910_b;

		public float field4911_C;

		public Node3D field4912_a;

		public Node3D field4913_B;

		public Tween field4914_A;
	}

	public class Type554_a : Type733_A
	{
		public static readonly StringName field4915_A = "ZoneHalfAt";

		public static readonly StringName field4916_a = "ScrewPoint";

		public static readonly StringName field4917_B = "IsDone";

		public static readonly StringName field4918_b = "SlipsOf";

		public static readonly StringName field4919_C = "LooseOf";

		public static readonly StringName field4920_c = "ScoreOf";

		public static readonly StringName field4921_D = "Wrap";

		public static readonly StringName field4922_d = "Begin";

		public static readonly StringName field4923_E = "NameWhatTheyHold";

		public static readonly StringName field4924_e = "HeadCentre";

		public static readonly StringName field4925_F = "HeadRadius";

		public static readonly StringName field4926_f = "BeginOpening";

		public static readonly StringName field4927_G = "BeginClosing";

		public static readonly StringName field4928_g = "BarScreen";

		public static readonly StringName field4929_H = "BarAnchor";

		public static readonly StringName field4930_h = "UpdateStatus";

		public static readonly StringName field4931_I = "HoverPx";

		public static readonly StringName field4932_i = "OnInput";

		public static readonly StringName field4933_J = "EasyArrow";

		public static readonly StringName field4934_j = "MissClick";

		public static readonly StringName field4935_K = "OnToolChanged";

		public static readonly StringName field4936_k = "StopHold";

		public static readonly StringName field4937_L = "CancelHold";

		public static readonly StringName field4938_l = "Release";

		public static readonly StringName field4939_M = "AfterScrew";

		public static readonly StringName field4940_m = "YawAt";

		public static readonly StringName field4941_N = "Tick";

		public static readonly StringName field4942_n = "Rock";

		public static readonly StringName field4943_O = "TurnSound";

		public static readonly StringName field4944_o = "End";
	}

	public class Type555_B : Type734_a
	{
		public static readonly StringName field4945_A = "Automatic";

		public static readonly StringName field4946_a = "Chained";

		public static readonly StringName field4947_B = "Count";

		public static readonly StringName field4948_b = "DoneCount";

		public static readonly StringName field4949_C = "Closing";

		public static readonly StringName field4950_c = "ActiveIndex";

		public static readonly StringName field4951_D = "HoldTime";

		public static readonly StringName field4952_d = "NeedleOffset";

		public static readonly StringName field4953_E = "ZoneHalf";

		public static readonly StringName field4954_e = "Torque";

		public static readonly StringName field4955_F = "BandFrom";

		public static readonly StringName field4956_f = "BandTo";

		public static readonly StringName field4957_G = "Wobble";

		public static readonly StringName field4958_g = "Driving";

		public static readonly StringName field4959_H = "Par";

		public static readonly StringName field4960_h = "Surge";

		public static readonly StringName field4961_I = "Drift";

		public static readonly StringName field4962_i = "_dial";

		public static readonly StringName field4963_J = "_bar";

		public static readonly StringName field4964_j = "_anchor";

		public static readonly StringName field4965_K = "_needle";

		public static readonly StringName field4966_k = "_needleSpeed";

		public static readonly StringName field4967_L = "_zoneHalf";

		public static readonly StringName field4968_l = "_torque";

		public static readonly StringName field4969_M = "_torqueSpeed";

		public static readonly StringName field4970_m = "_holdTime";

		public static readonly StringName field4971_N = "_turnSfx";

		public static readonly StringName field4972_n = "_hoverH";

		public static readonly StringName field4973_O = "_popH";

		public static readonly StringName field4974_o = "_looseH";

		public static readonly StringName field4975_P = "_outro";

		public static readonly StringName field4976_p = "_intro";

		public static readonly StringName field4977_Q = "_recoil";

		public static readonly StringName field4978_q = "_final";

		public static readonly StringName field4979_R = "_hintCool";

		public static readonly StringName field4980_r = "_wobble";

		public static readonly StringName field4981_S = "_wobT";

		public static readonly StringName field4982_s = "_wobA";

		public static readonly StringName field4983_T = "_wobB";

		public static readonly StringName field4984_t = "_combo";

		public static readonly StringName field4985_U = "_missClicks";

		public static readonly StringName field4986_u = "_closing";

		public static readonly StringName field4987_V = "_phone";

		public static readonly StringName field4988_v = "_hopped";

		public static readonly StringName field4989_W = "_easy";

		public static readonly StringName field4990_w = "_needleFast";

		public static readonly StringName field4991_X = "_torqueFast";

		public static readonly StringName field4992_x = "_holdMul";

		public static readonly StringName field4993_Y = "_chainWait";

		public static readonly StringName field4994_y = "_chain";

		public static readonly StringName field4995_Z = "_chainOn";

		public static readonly StringName field4996_z = "_rightEdge";

		public static readonly StringName field4997_aA = "_shield";

		public static readonly StringName field4998_aa = "_lid";

		public static readonly StringName field4999_aB = "_freed";

		public static readonly StringName field5000_ab = "_freedStart";

		public static readonly StringName field5001_aC = "_freedTween";

		public static readonly StringName field5002_ac = "_tag";

		public static readonly StringName field5003_aD = "_rootRest";

		public static readonly StringName field5004_ad = "_rootTween";

		public static readonly StringName field5005_aE = "_shieldTween";

		public static readonly StringName field5006_ae = "_lidTween";

		public static readonly StringName field5007_aF = "_easyArrow";
	}

	public class Type556_b : Type735_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type560_d
	{
		public Vector2 field5020_A;

		public Vector2 field5021_a;

		public Vector2 field5022_B;
	}

	private const float field4838_A = 1f / 3f;

	private const float field4839_a = 0.25f;

	private const float field4840_B = 0.08f;

	private const float field4841_b = 0.007f;

	private readonly List<Type553_A> field4842_A = new List<Type553_A>();

	private Type553_A field4843_A;

	private Type553_A field4844_a;

	private Type568_j field4845_A;

	private Type573_K field4846_A;

	private Vector3 field4847_A;

	private float field4848_C;

	private float field4849_c;

	private float field4850_D;

	private float field4851_d;

	private float field4852_E;

	private float field4853_e;

	private float field4854_F;

	private float field4855_f;

	private float field4856_G;

	private float field4857_g;

	private float field4858_H = -1f;

	private float field4859_h;

	private float field4860_I;

	private float field4861_i = 0.6f;

	private float field4862_J;

	private float field4863_j;

	private float field4864_K;

	private float field4865_k;

	private float field4866_L;

	private int field4867_A;

	private int field4868_a;

	private bool field4869_A;

	private bool field4870_a;

	private bool field4871_B;

	private bool field4872_b;

	private const float field4873_l = 0.45f;

	private const float field4874_M = 0.05f;

	private const float field4875_m = 0.06f;

	private const float field4876_N = 0.12f;

	private float field4877_n;

	private float field4878_O;

	private float field4879_o = 1f;

	private float field4880_P;

	private bool field4881_C;

	private bool field4882_c;

	private float field4883_p;

	private Node3D field4884_A;

	private Node3D field4885_a;

	private Node3D field4886_B;

	private Transform3D field4887_A;

	private Tween field4888_A;

	private Type493_f field4889_A;

	private readonly List<Control> field4890_A = new List<Control>();

	private Vector3 field4891_a;

	private Tween field4892_a;

	private Tween field4893_B;

	private Tween field4894_b;

	private Control field4895_A;

	public bool Automatic => field4872_b;

	public bool Chained => field4881_C;

	public int Count => field4842_A.Count;

	public int DoneCount => field4842_A.Count((Type553_A P_0) => P_0.field4906_A);

	public bool Closing => field4869_A;

	public int ActiveIndex
	{
		get
		{
			if (field4843_A != null)
			{
				return field4842_A.IndexOf(field4843_A);
			}
			return -1;
		}
	}

	public float HoldTime
	{
		get
		{
			if (field4843_A != null)
			{
				return field4853_e;
			}
			return 0f;
		}
	}

	public Rect2? GaugeRect
	{
		get
		{
			Control control = (field4869_A ? ((Control)field4846_A) : ((Control)field4845_A));
			bool flag = ((!field4869_A) ? (field4845_A?.Shown ?? false) : (field4846_A?.Shown ?? false));
			if (control == null || !flag || !GodotObject.IsInstanceValid(control) || !control.IsVisibleInTree())
			{
				return null;
			}
			Transform2D globalTransformWithCanvas = control.GetGlobalTransformWithCanvas();
			Rect2 value = new Rect2(globalTransformWithCanvas.Origin, new Vector2(control.Size.X * globalTransformWithCanvas.X.Length(), control.Size.Y * globalTransformWithCanvas.Y.Length()));
			if (!field4869_A)
			{
				return value;
			}
			float num = globalTransformWithCanvas.Y.Length();
			return new Rect2(value.Position.X, value.Position.Y - 34f * num, value.Size.X + 30f * globalTransformWithCanvas.X.Length(), value.Size.Y + 64f * num);
		}
	}

	public float NeedleOffset
	{
		get
		{
			if (field4843_A != null)
			{
				return Method4116_a((field4848_C - Method4119_A(field4843_A)) * -1f);
			}
			return 1f;
		}
	}

	public float ZoneHalf => field4850_D;

	public float Torque => field4851_d;

	public float BandFrom
	{
		get
		{
			if (field4843_A != null)
			{
				return field4843_A.field4902_a + Drift;
			}
			return 0f;
		}
	}

	public float BandTo
	{
		get
		{
			if (field4843_A != null)
			{
				return field4843_A.field4903_B + Drift;
			}
			return 0f;
		}
	}

	public float Wobble => field4863_j;

	public bool Driving => field4843_A?.field4909_b ?? false;

	public float Par => 8f + 3.2f * (float)field4842_A.Count;

	private float Surge
	{
		get
		{
			if (!(field4863_j <= 0f))
			{
				return Mathf.Max(0.3f, 1f + field4863_j * (0.42f * Mathf.Sin(field4864_K * 5.6f + field4865_k) + 0.22f * Mathf.Sin(field4864_K * 14.5f + field4866_L)));
			}
			return 1f;
		}
	}

	private float Drift
	{
		get
		{
			if (!(field4863_j <= 0f))
			{
				return field4863_j * (field4869_A ? 0.03f : 0.035f) * Mathf.Sin(field4864_K * 3.4f);
			}
			return 0f;
		}
	}

	public static float Method4094_A(float P_0)
	{
		return Mathf.Min(0.21f, 0.095f * P_0);
	}

	public Vector3 Method4102_A(int P_0)
	{
		if (P_0 < 0 || P_0 >= field4842_A.Count)
		{
			return base.Ctx.Method630_B("device");
		}
		return field4842_A[P_0].field4899_A;
	}

	public bool Method4103_a(int P_0)
	{
		if (P_0 >= 0 && P_0 < field4842_A.Count)
		{
			return field4842_A[P_0].field4906_A;
		}
		return false;
	}

	public int Method4105_B(int P_0)
	{
		if (P_0 < 0 || P_0 >= field4842_A.Count)
		{
			return 0;
		}
		return field4842_A[P_0].field4904_A;
	}

	public int Method4106_b(int P_0)
	{
		if (P_0 < 0 || P_0 >= field4842_A.Count)
		{
			return 0;
		}
		return field4842_A[P_0].field4905_a;
	}

	public float Method4107_C(int P_0)
	{
		if (P_0 < 0 || P_0 >= field4842_A.Count || !field4842_A[P_0].field4906_A)
		{
			return 0f;
		}
		return field4842_A[P_0].field4910_b;
	}

	private static float Method4116_a(float P_0)
	{
		P_0 = Mathf.PosMod(P_0, 1f);
		if (!(P_0 > 0.5f))
		{
			return P_0;
		}
		return P_0 - 1f;
	}

	private float Method4119_A(Type553_A P_0)
	{
		return P_0.field4901_A + Drift;
	}

	private void Method4120_a(Type553_A P_0)
	{
		if (!field4869_A)
		{
			field4845_A?.Method4222_A(Method4119_A(P_0), P_0.field4904_A);
		}
		else
		{
			field4846_A?.Method4248_A(P_0.field4902_a + Drift, P_0.field4903_B + Drift, 1f / 3f, P_0.field4904_A);
		}
	}

	public override void Virtual_A()
	{
		field4869_A = base.Step.Closing;
		field4870_a = base.Ctx.Fault.IsPhone;
		field4863_j = Mathf.Clamp(base.Ctx.Method625_a(base.Step.Tool), 0f, 1f);
		field4872_b = base.Ctx.Ticket?.IsPc ?? false;
		if (field4872_b)
		{
			field4863_j = 0f;
		}
		else
		{
			int toolLock = base.ToolLock;
			field4879_o = MiniGame.Method5669_A(toolLock);
			field4881_C = toolLock >= 1 && base.Difficulty <= 2 && base.Ctx.Fault.Method1867_A(base.Step);
			if (toolLock >= 2 || field4881_C)
			{
				field4872_b = true;
				field4863_j = 0f;
			}
		}
		field4885_a = ((base.Ctx.Fault.Method1867_A(base.Step) && !base.Ctx.Scene.IsFree) ? base.Ctx.Method641_b("BackCover") : null);
		field4886_B = base.Ctx.Fault.Method1871_b(base.Step);
		if (field4886_B != null)
		{
			field4887_A = field4886_B.Transform;
		}
		foreach (Node3D item in base.Ctx.Fault.Method1874_C(base.Step))
		{
			if (item != null)
			{
				Transform3D field4897_A = base.Ctx.Fault.Method1876_a(item);
				Vector3 field4900_a = ((item.GetParent() is Node3D { GlobalTransform: var globalTransform }) ? (globalTransform.Basis.Inverse() * Vector3.Up).Normalized() : Vector3.Up);
				field4842_A.Add(new Type553_A
				{
					field4896_A = item,
					field4897_A = field4897_A,
					field4900_a = field4900_a
				});
			}
		}
		if (field4842_A.Count == 0)
		{
			base.Ctx.Fault.Method1881_D(base.Step);
			Method5656_A(0.8f);
			return;
		}
		if (field4885_a != null)
		{
			base.Ctx.Fault.Method1877_B(field4885_a);
			field4885_a.Visible = !field4869_A;
		}
		foreach (Type553_A item2 in field4842_A)
		{
			base.Ctx.Fault.Method1877_B(item2.field4896_A);
			if (!field4869_A)
			{
				item2.field4896_A.Visible = true;
			}
			else if (item2.field4896_A.Visible || base.Ctx.Method674_C(item2.field4896_A) == null)
			{
				base.Ctx.Method672_B(item2.field4896_A, 0f);
			}
			item2.field4899_A = Method4123_A(item2.field4896_A);
		}
		float num = Mathf.Max(0.0012f, field4842_A.Max((Type553_A P_0) => Method4124_a(P_0.field4896_A)));
		field4856_G = Mathf.Clamp(num * 2.4f, 0.004f, 0.008f);
		field4857_g = Mathf.Clamp(num * 1f, 0.0012f, 0.003f);
		field4855_f = Mathf.Max(0.004f, field4842_A.Max((Type553_A P_0) => base.Ctx.Method628_a(P_0.field4899_A).Y) + 0.0045f);
		field4883_p = field4842_A.Max((Type553_A P_0) => base.Ctx.Method628_a(P_0.field4899_A).X) + 0.01f;
		float num2 = Mathf.Clamp(num * 2.3f, 0.0042f, 0.0075f);
		base.Ctx.Method630_B("tray");
		Type86_g right = base.Ctx.Hands.Right;
		right.Method800_a(field4855_f);
		right.field900_b = 0.05f;
		Vector3 value = field4842_A.Aggregate(Vector3.Zero, (Vector3 P_0, Type553_A P_1) => P_0 + P_1.field4899_A) / field4842_A.Count;
		base.Ctx.Method658_A(value, (field4886_B != null) ? 0.6f : (field4870_a ? 0.34f : 0.1f));
		if (!field4869_A)
		{
			Method4125_B(num2);
		}
		else
		{
			Method4126_b(num2);
		}
		Method4122_b();
		if (field4872_b)
		{
			if (field4845_A != null)
			{
				field4845_A.field5043_A = true;
			}
			if (field4846_A != null)
			{
				field4846_A.field5088_A = true;
			}
			Method4134_E();
			base.Ctx.Hud.Method919_C((!field4881_C) ? (field4869_A ? Type870_c.Method6859_A("{0}: sekrupnya datang dari baki dan obeng memutarnya sampai kencang.", BenchHud.Method874_A(Type870_c.Method6855_b("Tekan tiap lubang sekrup"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0}: obeng memutarnya sampai lepas, lalu sekrupnya terbang ke baki.", BenchHud.Method874_A(Type870_c.Method6855_b("Tekan tiap sekrup"), Type1419_p.field13943_E))) : (field4869_A ? Type870_c.Method6859_A("{0}: obeng elektrik memasang semua sekrup cover ini berurutan.", BenchHud.Method874_A(Type870_c.Method6855_b("Tekan satu lubang sekrup"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0}: obeng elektrik melepas semua sekrup cover ini berurutan.", BenchHud.Method874_A(Type870_c.Method6855_b("Tekan satu sekrup"), Type1419_p.field13943_E))));
		}
		Method5670_C();
		Method4130_D();
	}

	private void Method4122_b()
	{
		Node3D node3D = field4886_B ?? field4884_A;
		if (node3D != null && field4870_a)
		{
			string target = base.Step.Target;
			string text = ((target == "Flex_Batt") ? Type870_c.Method6855_b("Konektor baterai") : ((!(target == "Port")) ? Type870_c.Method6855_b("Pelat mainboard") : Type870_c.Method6855_b("Port cas")));
			string text2 = text;
			Vector3 origin = base.Ctx.Fault.Method1876_a(node3D).Origin;
			Vector3 field5017_A = ((node3D.GetParent() is Node3D node3D2) ? (node3D2.GlobalTransform * origin) : origin);
			Node3D node3D3 = base.Ctx.Method641_b("Chassis");
			if (node3D3 != null)
			{
				field5017_A.X = Type260_u.Method1930_C(node3D3).Position.X - 0.002f;
			}
			field4889_A = new Type493_f();
			base.Ctx.Hud.World.AddChild(field4889_A, forceReadableName: false, InternalMode.Disabled);
			field4889_A.Method3680_A(text2, Type493_f.Arrow.Right);
			base.Ctx.Hud.Method899_A(field4889_A, () => field5017_A, new Vector2(0f - (field4889_A.Size.X * 0.5f + 6f), 0f));
		}
	}

	private Vector3 Method4123_A(Node3D P_0)
	{
		Node3D node3D = P_0.GetParent() as Node3D;
		Transform3D transform3D = base.Ctx.Fault.Method1876_a(P_0);
		Aabb aabb = Type260_u.Method1929_b(P_0);
		Vector3 vector = new Vector3(aabb.Position.X + aabb.Size.X * 0.5f, aabb.End.Y, aabb.Position.Z + aabb.Size.Z * 0.5f);
		Vector3 vector2 = transform3D * vector;
		if (node3D == null)
		{
			return vector2;
		}
		return node3D.GlobalTransform * vector2;
	}

	private static float Method4124_a(Node3D P_0)
	{
		Aabb aabb = Type260_u.Method1929_b(P_0);
		return Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.5f;
	}

	private void Method4125_B(float P_0)
	{
		field4850_D = Method4094_A(base.Prop1006_L);
		foreach (Type553_A item in field4842_A)
		{
			item.field4901_A = base.Ctx.Rng.Method10157_A(0f, 1f);
			base.Ctx.Method647_A(item.field4896_A, true);
			item.field4912_a = base.Ctx.Method650_A(item.field4899_A + Vector3.Up * 0.0004f, P_0);
		}
		field4845_A = new Type568_j
		{
			field5047_C = field4850_D,
			field5048_c = 1f / 3f
		};
		base.Ctx.Hud.Method899_A(field4845_A, () => field4847_A);
		field4884_A = base.Ctx.Fault.Method1870_B(base.Step);
		base.Ctx.Hud.Method919_C((field4863_j > 0f) ? Type870_c.Method6859_A("Sekrupnya {0}: jarum tersendat, zona {1} bergeser. Obeng yang lebih bagus lebih stabil.", BenchHud.Method874_A(Type870_c.Method6855_b("goyang"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("Lepas tombol tepat saat jarum di zona {0}. Jangan dipaksa, nanti kepala sekrupnya {1}!", BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("dol"), Type1419_p.field13947_G)));
	}

	private void Method4126_b(float P_0)
	{
		field4884_A = base.Ctx.Fault.Method1870_B(base.Step);
		if (field4884_A != null && !field4884_A.Visible)
		{
			Tween tween = base.Ctx.Method675_b(field4884_A, 0.5f);
			if (tween != null)
			{
				tween.TweenCallback(Callable.From(delegate
				{
					base.Ctx.Method663_A("device_place", -10f, 1.5f);
					base.Ctx.Method662_A(base.Ctx.Method644_a(field4884_A), 6, new Color(1f, 0.96f, 0.85f, 0.7f));
				}));
				field4859_h = 0.6f;
			}
		}
		if (field4885_a != null)
		{
			field4894_b = Method4155_a(base.Ctx, field4885_a);
			field4859_h = Mathf.Max(field4859_h, 0.45f);
		}
		if (field4886_B != null && field4886_B.Visible && !field4886_B.Transform.IsEqualApprox(base.Ctx.Fault.Method1876_a(field4886_B)))
		{
			Node3D field5018_A = field4886_B;
			field4888_A = base.Ctx.Fx.Method713_A(field5018_A, base.Ctx.Fault.Method1876_a(field5018_A), 0.3f);
			field4888_A?.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field5018_A))
				{
					base.Ctx.Method663_A("part_snap", -4f, 1.2f);
					base.Ctx.Method655_A(Type870_c.Method6855_b("KONEKTOR TERPASANG!"), Type1419_p.field13945_F, base.Ctx.Method643_A(field5018_A), 30);
				}
			}));
			field4859_h = Mathf.Max(field4859_h, 0.5f);
		}
		float num = Mathf.Min(0.34f, Method5662_B(0.19f));
		foreach (Type553_A item in field4842_A)
		{
			item.field4902_a = base.Ctx.Rng.Method10157_A(0.46f, 0.9f - num);
			item.field4903_B = item.field4902_a + num;
			item.field4898_a = new Transform3D(item.field4897_A.Basis * new Basis(Vector3.Forward, Mathf.DegToRad(7f)), item.field4897_A.Origin + item.field4900_a * field4857_g);
			item.field4912_a = base.Ctx.Method650_A(item.field4899_A + Vector3.Up * 0.0004f, P_0);
			item.field4913_B = base.Ctx.Method649_A(item.field4896_A);
		}
		field4846_A = new Type573_K();
		string[] array = new string[3] { "TicketNote", "ToolWheel", "MoneyBox" };
		foreach (string text in array)
		{
			Control control = base.Ctx.Hud.Method10162_A<Control>(text);
			if (control != null)
			{
				field4890_A.Add(control);
			}
		}
		base.Ctx.Hud.Method899_A(field4846_A, Method4128_c);
		base.Ctx.Hud.Method919_C((field4863_j > 0f) ? Type870_c.Method6859_A("Sekrupnya {0}: putaran tersendat, zona {1} bergeser. Obeng yang lebih bagus lebih stabil.", BenchHud.Method874_A(Type870_c.Method6855_b("goyang"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("Lepas tombol di zona {0}. Terlalu cepat = {1}, kelewatan = sekrup {2}!", BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("longgar"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6861_a("sekrup", "dol"), Type1419_p.field13947_G)));
	}

	private Vector2 Method4127_C()
	{
		Type560_d type560_d = default(Type560_d);
		type560_d.field5020_A = base.Ctx.Method638_B(field4847_A) + new Vector2(0f, -92f);
		type560_d.field5021_a = new Vector2(182f, 56f);
		type560_d.field5022_B = base.Ctx.Hud.Size;
		type560_d.field5020_A.X = Mathf.Clamp(type560_d.field5020_A.X, type560_d.field5021_a.X + 8f, Mathf.Max(type560_d.field5021_a.X + 8f, type560_d.field5022_B.X - type560_d.field5021_a.X - 8f));
		type560_d.field5020_A.Y = Mathf.Max(type560_d.field5020_A.Y, type560_d.field5021_a.Y + 8f);
		foreach (Control item in field4890_A)
		{
			if (GodotObject.IsInstanceValid(item) && item.IsVisibleInTree())
			{
				Method4179_A(item.GetGlobalRect(), ref type560_d);
			}
		}
		Method4179_A(base.Ctx.Hud.Drawer.PanelRect, ref type560_d);
		return type560_d.field5020_A;
	}

	private Vector3 Method4128_c()
	{
		return base.Ctx.Method637_A(Method4127_C());
	}

	private void Method4129_A(Type553_A P_0, string P_1, Color P_2, int P_3 = 32)
	{
		Vector2 vector = (field4869_A ? (Method4127_C() + new Vector2(0f, -48f)) : (base.Ctx.Method638_B(P_0.field4899_A) + new Vector2(0f, -104f)));
		base.Ctx.Hud.Method922_A(P_1, P_2, vector, P_3);
	}

	private void Method4130_D()
	{
		int doneCount = DoneCount;
		Color color = ((doneCount >= field4842_A.Count) ? Type1419_p.field13945_F : Type1419_p.field13943_E);
		string text = BenchHud.Method874_A($"{doneCount}/{field4842_A.Count}", color);
		base.Ctx.Hud.Method918_b(field4869_A ? Type870_c.Method6859_A("Sekrup terpasang: {0}", text) : Type870_c.Method6859_A("Sekrup terlepas: {0}", text));
	}

	private float Method4131_A(Vector3 P_0)
	{
		return Mathf.Clamp(0.013f * base.Ctx.Method640_C(P_0), 40f, 62f) * Mathf.Sqrt(base.Prop1006_L);
	}

	private Type553_A Method4132_d()
	{
		Type553_A result = null;
		float num = float.MaxValue;
		foreach (Type553_A item in field4842_A)
		{
			if (!item.field4906_A)
			{
				float num2 = base.Ctx.Method639_b(item.field4899_A);
				if (num2 <= Method4131_A(item.field4899_A) && num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (!(P_0 is InputEventMouseButton inputEventMouseButton) || inputEventMouseButton.ButtonIndex != MouseButton.Left || field4858_H >= 0f || field4859_h > 0f || field4842_A.Count == 0)
		{
			return;
		}
		if (inputEventMouseButton.Pressed)
		{
			if (field4843_A == null)
			{
				Type553_A type553_A = Method4132_d();
				if (type553_A == null)
				{
					Method4135_e();
				}
				else
				{
					Method4137_B(type553_A);
				}
			}
		}
		else if (field4843_A != null && !field4872_b)
		{
			Method4142_f();
		}
	}

	private void Method4134_E()
	{
		if (!field4872_b)
		{
			return;
		}
		if (field4895_A != null && GodotObject.IsInstanceValid(field4895_A))
		{
			base.Ctx.Hud.Method897_A(field4895_A);
		}
		field4895_A = null;
		Type553_A field5024_A = field4842_A.FirstOrDefault((Type553_A P_0) => !P_0.field4906_A && P_0 != field4843_A);
		if (field5024_A != null)
		{
			field4895_A = base.Ctx.Hud.Method899_A(new Type431_c(), () => field5024_A.field4899_A, new Vector2(0f, -58f));
		}
	}

	private void Method4135_e()
	{
		base.Ctx.Hands.Right.Method804_B(0.004f);
		base.Ctx.Method663_A("ui_hover", -6f, 0.8f);
		if (++field4868_a % 3 == 0)
		{
			Type553_A type553_A = field4842_A.FirstOrDefault((Type553_A P_0) => !P_0.field4906_A);
			if (type553_A != null)
			{
				base.Ctx.Method655_A(field4869_A ? Type870_c.Method6855_b("Tahan di lubang sekrup") : Type870_c.Method6855_b("Tahan di kepala sekrup"), Type1419_p.field13943_E, type553_A.field4899_A, 26);
			}
		}
	}

	public override void Virtual_A(string P_0)
	{
		if (P_0 != base.Step.Tool)
		{
			Method4139_a();
		}
		else
		{
			base.Ctx.Hands.Right.Method800_a(field4855_f);
		}
	}

	private void Method4137_B(Type553_A P_0)
	{
		field4843_A = P_0;
		field4882_c = field4881_C;
		field4853_e = 0f;
		field4854_F = 0f;
		field4860_I = 0f;
		field4847_A = P_0.field4899_A;
		int doneCount = DoneCount;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method799_A(P_0.field4899_A + Vector3.Up * ((field4869_A && !P_0.field4909_b) ? field4857_g : 0f));
		right.Method802_A(0.0008f);
		right.field901_C = 1.7f + 1.3f * field4863_j;
		if (!field4869_A)
		{
			field4849_c = Method5663_b(0.52f) * (1f + 0.06f * (float)doneCount);
			field4877_n = Method5667_C(0.52f) * (1f + 0.06f * (float)doneCount);
			field4848_C = Mathf.PosMod(P_0.field4901_A + base.Ctx.Rng.Method10157_A(0.36f, 0.62f), 1f);
			field4845_A.Needle = field4848_C;
			field4845_A.Method4223_A(Type568_j.Mode.Live);
			base.Ctx.Method663_A("screw_turn", -5f);
		}
		else
		{
			field4851_d = 0f;
			field4852_E = (field4872_b ? 1.5f : (Method5663_b(0.56f) * (1f + 0.06f * (float)doneCount)));
			field4878_O = (field4872_b ? 1.5f : (Method5667_C(0.56f) * (1f + 0.06f * (float)doneCount)));
			field4846_A.Value = 0f;
			field4846_A.Method4249_A(Type573_K.Mode.Live);
			if (!P_0.field4909_b && !P_0.field4908_B)
			{
				Method4148_D(P_0);
			}
		}
		if (field4863_j > 0f)
		{
			field4865_k = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
			field4866_L = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
		}
		Method4120_a(P_0);
		Method4134_E();
	}

	private void Method4138_F()
	{
		field4843_A = null;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method802_A(0f);
		right.field901_C = 1f;
	}

	private void Method4139_a(string P_0 = null)
	{
		Type553_A type553_A = field4843_A;
		if (type553_A == null)
		{
			return;
		}
		Method4138_F();
		field4844_a = null;
		if (!field4869_A)
		{
			Method4140_b(type553_A);
			field4845_A.Method4223_A(Type568_j.Mode.Hidden);
		}
		else
		{
			field4851_d = 0f;
			field4846_A.Value = 0f;
			field4846_A.Method4249_A(Type573_K.Mode.Hidden);
			if (type553_A.field4909_b)
			{
				Method4141_A(type553_A, type553_A.field4898_a);
			}
		}
		if (P_0 != null && field4862_J <= 0f)
		{
			field4862_J = 1.2f;
			Method4129_A(type553_A, P_0, Type1419_p.field13943_E, 28);
			base.Ctx.Method663_A("ui_hover", -4f, 0.8f);
		}
	}

	private void Method4140_b(Type553_A P_0)
	{
		P_0.field4914_A?.Kill();
		P_0.field4914_A = null;
		P_0.field4911_C = 0f;
		if (GodotObject.IsInstanceValid(P_0.field4896_A))
		{
			P_0.field4896_A.Transform = P_0.field4897_A;
		}
	}

	private void Method4141_A(Type553_A P_0, Transform3D P_1)
	{
		P_0.field4914_A?.Kill();
		P_0.field4911_C = 0f;
		P_0.field4914_A = base.Ctx.Fx.Method713_A(P_0.field4896_A, P_1, 0.16f);
	}

	private void Method4142_f()
	{
		Type553_A type553_A = field4843_A;
		if (type553_A == null)
		{
			return;
		}
		if (field4869_A)
		{
			Method4150_E(type553_A);
			return;
		}
		if (field4853_e < 0.25f)
		{
			Method4139_a(Type870_c.Method6855_b("TAHAN!"));
			return;
		}
		float num = Mathf.Abs(Method4116_a(field4848_C - Method4119_A(type553_A)));
		if (num <= field4850_D + 0.007f)
		{
			Method4143_A(type553_A, num <= field4850_D * (1f / 3f) + 0.0035f);
		}
		else
		{
			Method4144_C(type553_A);
		}
	}

	private void Method4143_A(Type553_A P_0, bool P_1)
	{
		Method4138_F();
		P_0.field4906_A = true;
		P_0.field4910_b = Mathf.Max(0.1f, (P_1 ? 1f : 0.82f) - 0.22f * (float)P_0.field4904_A);
		field4867_A = ((P_0.field4904_A == 0) ? (field4867_A + 1) : 0);
		base.Ctx.Hud.Method916_a(field4867_A);
		base.Ctx.Method656_A((!P_1) ? Hit.Good : Hit.Perfect);
		base.Ctx.Method663_A("screw_done", -1f, P_1 ? 1.08f : 1f);
		if (P_1)
		{
			base.Ctx.Method660_A(P_0.field4899_A + Vector3.Up * 0.002f, new Color("#FFF1C2"), 0.018f);
		}
		field4845_A.Method4224_A(P_1);
		Method4146_A(P_0, 0.18f);
		Method4156_G();
	}

	private void Method4144_C(Type553_A P_0)
	{
		Method4138_F();
		P_0.field4904_A++;
		field4867_A = 0;
		base.Ctx.Hud.Method916_a(0);
		Method4140_b(P_0);
		base.Ctx.Method663_A("screw_strip", -1f);
		base.Ctx.Method659_A(P_0.field4899_A + Vector3.Up * 0.0006f, 5, new Color("#FFB36B"));
		base.Ctx.Method657_a(0.34f);
		field4860_I = 0.26f;
		Method4145_c(P_0);
		if (P_0.field4904_A >= 3)
		{
			P_0.field4906_A = true;
			P_0.field4907_a = true;
			P_0.field4910_b = 0.1f;
			base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("DOL!"), Type1419_p.field13947_G);
			base.Ctx.Method663_A("qte_miss", -4f);
			field4845_A.Method4225_A(P_0.field4904_A, true);
			Method4146_A(P_0, 0.34f);
			Method4156_G();
		}
		else
		{
			base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("SLEK!"), Type1419_p.field13947_G);
			field4845_A.Method4225_A(P_0.field4904_A, false);
		}
	}

	private void Method4145_c(Type553_A P_0)
	{
		Color color = P_0.field4904_A switch
		{
			1 => new Color(0.92f, 0.7f, 0.52f), 
			2 => new Color(0.8f, 0.5f, 0.36f), 
			_ => new Color(0.52f, 0.3f, 0.24f), 
		};
		base.Ctx.Method653_a(P_0.field4896_A, color);
	}

	private void Method4146_A(Type553_A P_0, float P_1)
	{
		base.Ctx.Method647_A(P_0.field4896_A, false);
		if (P_0.field4912_a != null && GodotObject.IsInstanceValid(P_0.field4912_a))
		{
			P_0.field4912_a.QueueFree();
		}
		P_0.field4912_a = null;
		Node3D field5025_A = P_0.field4896_A;
		float field5027_A = P_0.field4911_C;
		float field5028_a = field4856_G;
		P_0.field4914_A?.Kill();
		Tween tween = field5025_A.CreateTween();
		tween.TweenMethod(Callable.From(delegate(float num2)
		{
			if (GodotObject.IsInstanceValid(field5025_A))
			{
				float num = Type1078_Z.Method10154_a(num2);
				field5025_A.Transform = new Transform3D(P_0.field4897_A.Basis * new Basis(Vector3.Up, field5027_A + num * ((float)Math.PI * 2f) * 1.25f), P_0.field4897_A.Origin + P_0.field4900_a * (field5028_a * num));
			}
		}), 0f, 1f, P_1);
		tween.TweenCallback(Callable.From(delegate
		{
			Method4147_a(P_0, 0.42f);
		}));
		P_0.field4914_A = tween;
	}

	private void Method4147_a(Type553_A P_0, float P_1)
	{
		P_0.field4914_A = null;
		if (GodotObject.IsInstanceValid(P_0.field4896_A) && P_0.field4896_A.Visible)
		{
			base.Ctx.Method672_B(P_0.field4896_A, P_1);
			base.Ctx.Method654_b(P_0.field4896_A);
		}
	}

	private void Method4148_D(Type553_A P_0)
	{
		P_0.field4908_B = true;
		if (P_0.field4913_B != null && GodotObject.IsInstanceValid(P_0.field4913_B))
		{
			P_0.field4913_B.QueueFree();
		}
		P_0.field4913_B = null;
		base.Ctx.Method663_A("part_pick", -6f, 1.15f);
		Node3D node3D = base.Ctx.Method674_C(P_0.field4896_A);
		Transform3D transform3D = ((P_0.field4896_A.GetParent() is Node3D node3D2) ? node3D2.GlobalTransform : Transform3D.Identity) * P_0.field4898_a;
		Tween tween = ((node3D != null) ? base.Ctx.Method668_A(node3D, transform3D.Origin, 0.24f, 0.04f) : null);
		if (tween == null)
		{
			Method4149_d(P_0);
			return;
		}
		tween.Parallel().TweenProperty(node3D, "global_basis", transform3D.Basis, 0.23999999463558197);
		tween.TweenCallback(Callable.From(delegate
		{
			Method4149_d(P_0);
		}));
	}

	private void Method4149_d(Type553_A P_0)
	{
		if (!P_0.field4908_B)
		{
			return;
		}
		P_0.field4908_B = false;
		base.Ctx.Scene.Method1461_C(P_0.field4896_A);
		if (GodotObject.IsInstanceValid(P_0.field4896_A))
		{
			P_0.field4896_A.Transform = P_0.field4898_a;
			P_0.field4896_A.Visible = true;
			P_0.field4909_b = true;
			P_0.field4911_C = 0f;
			base.Ctx.Method663_A("screw_turn", -5f);
			if (field4843_A == P_0)
			{
				base.Ctx.Hands.Right.Method799_A(base.Ctx.Method643_A(P_0.field4896_A));
			}
		}
	}

	private void Method4150_E(Type553_A P_0)
	{
		if (!P_0.field4909_b || field4851_d < 0.08f)
		{
			Method4139_a(Type870_c.Method6855_b("TAHAN!"));
			return;
		}
		float num = P_0.field4902_a + Drift;
		float num2 = P_0.field4903_B + Drift;
		if (field4851_d > num2 + 0.007f)
		{
			Method4152_e(P_0);
		}
		else if (field4851_d < num - 0.007f)
		{
			Method4138_F();
			P_0.field4905_a++;
			field4867_A = 0;
			base.Ctx.Hud.Method916_a(0);
			base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("LONGGAR!"), Type1419_p.field13943_E);
			base.Ctx.Method663_A("qte_miss", -7f, 1.25f);
			base.Ctx.Method657_a(0.12f);
			field4846_A.Method4251_A(P_0.field4904_A, true);
			field4851_d = 0f;
			Method4141_A(P_0, P_0.field4898_a);
		}
		else
		{
			float num3 = (num + num2) * 0.5f;
			float num4 = (num2 - num) * 0.5f;
			Method4151_a(P_0, Mathf.Abs(field4851_d - num3) <= num4 * (1f / 3f) + 0.0035f);
		}
	}

	private void Method4151_a(Type553_A P_0, bool P_1)
	{
		Method4138_F();
		P_0.field4906_A = true;
		P_0.field4910_b = Mathf.Max(0.1f, (P_1 ? 1f : 0.82f) - 0.22f * (float)P_0.field4904_A - 0.08f * (float)Mathf.Min(P_0.field4905_a, 3));
		field4867_A = ((P_0.field4904_A == 0 && P_0.field4905_a == 0) ? (field4867_A + 1) : 0);
		base.Ctx.Hud.Method916_a(field4867_A);
		P_0.field4914_A?.Kill();
		P_0.field4914_A = null;
		P_0.field4896_A.Transform = P_0.field4897_A;
		Method4153_F(P_0);
		base.Ctx.Method656_A((!P_1) ? Hit.Good : Hit.Perfect, null, P_1 ? Type870_c.Method6855_b("PAS!") : Type870_c.Method6855_b("BAGUS!"));
		base.Ctx.Method663_A("screw_done", -2f, P_1 ? 0.95f : 0.88f);
		if (P_1)
		{
			base.Ctx.Method660_A(P_0.field4899_A + Vector3.Up * 0.002f, new Color("#FFF1C2"), 0.018f);
		}
		base.Ctx.Method662_A(P_0.field4899_A, 5, new Color(1f, 0.95f, 0.8f, 0.6f));
		field4846_A.Method4250_A(P_1);
		Method4156_G();
	}

	private void Method4152_e(Type553_A P_0)
	{
		Method4138_F();
		P_0.field4904_A++;
		field4867_A = 0;
		base.Ctx.Hud.Method916_a(0);
		base.Ctx.Method663_A("screw_strip", -1f);
		base.Ctx.Method659_A(P_0.field4899_A + Vector3.Up * 0.0006f, 5, new Color("#FFB36B"));
		base.Ctx.Method657_a(0.34f);
		field4860_I = 0.26f;
		Method4145_c(P_0);
		field4851_d = 0f;
		if (P_0.field4904_A >= 3)
		{
			P_0.field4906_A = true;
			P_0.field4907_a = true;
			P_0.field4910_b = 0.1f;
			P_0.field4914_A?.Kill();
			P_0.field4914_A = null;
			P_0.field4896_A.Transform = P_0.field4897_A;
			Method4153_F(P_0);
			base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("DOL!"), Type1419_p.field13947_G);
			base.Ctx.Method663_A("qte_miss", -4f);
			field4846_A.Method4251_A(P_0.field4904_A, false, true);
			Method4156_G();
		}
		else
		{
			base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("KEKENCANGAN!"), Type1419_p.field13947_G);
			field4846_A.Method4251_A(P_0.field4904_A, false);
			Method4141_A(P_0, P_0.field4898_a);
		}
	}

	private void Method4153_F(Type553_A P_0)
	{
		if (P_0.field4912_a != null && GodotObject.IsInstanceValid(P_0.field4912_a))
		{
			P_0.field4912_a.QueueFree();
		}
		if (P_0.field4913_B != null && GodotObject.IsInstanceValid(P_0.field4913_B))
		{
			P_0.field4913_B.QueueFree();
		}
		P_0.field4912_a = (P_0.field4913_B = null);
	}

	internal static Tween Method4154_A(Type73_F P_0, Node3D P_1)
	{
		if (P_1 == null || !GodotObject.IsInstanceValid(P_1))
		{
			return null;
		}
		P_0.Method663_A("part_pick", -3f, 0.8f);
		Transform3D field5033_A = P_0.Fault.Method1876_a(P_1);
		Tween tween = P_1.CreateTween();
		tween.TweenProperty(P_1, "position", field5033_A.Origin + new Vector3(0f, 0.035f, 0f), 0.2199999988079071).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(P_1, "position", field5033_A.Origin + new Vector3(0f, 0.09f, -0.5f), 0.4000000059604645).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.In);
		tween.TweenCallback(Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(P_1))
			{
				P_1.Visible = false;
				P_1.Transform = field5033_A;
			}
		}));
		return tween;
	}

	internal static Tween Method4155_a(Type73_F P_0, Node3D P_1)
	{
		if (P_1 == null || !GodotObject.IsInstanceValid(P_1))
		{
			return null;
		}
		P_0.Fault.Method1877_B(P_1);
		Transform3D transform = P_1.Transform;
		P_1.Transform = new Transform3D(transform.Basis, transform.Origin + new Vector3(0f, 0.05f, -0.03f));
		P_1.Visible = true;
		Tween result = P_0.Fx.Method713_A(P_1, transform, 0.32f);
		P_0.Method663_A("device_place", -8f, 1.2f);
		return result;
	}

	private void Method4156_G()
	{
		Method4130_D();
		Method4134_E();
		field4880_P = 0.12f;
		if (field4842_A.Any((Type553_A P_0) => !P_0.field4906_A))
		{
			return;
		}
		field4861_i = (field4872_b ? 1f : Mathf.Clamp(field4842_A.Average((Type553_A P_0) => P_0.field4910_b) - Method5672_a(Par, 0.15f), 0.1f, 1f));
		base.Ctx.Hud.Method919_C(null);
		field4858_H = 0.95f;
		field4889_A?.Method3681_A();
		if (field4869_A)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("TERKUNCI RAPAT!"), Type1419_p.field13945_F, null, 34);
			{
				foreach (Type553_A item in field4842_A.Where((Type553_A P_0) => !P_0.field4907_a))
				{
					base.Ctx.Method660_A(item.field4899_A + Vector3.Up * 0.002f, new Color("#FFF1C2"), 0.014f);
				}
				return;
			}
		}
		if (field4886_B != null && field4886_B.Visible)
		{
			field4858_H = 1.3f;
			Node3D field5034_A = field4886_B;
			bool field5035_A = base.Step.Target == "Flex_Batt";
			Tween tween = CreateTween();
			tween.TweenInterval(0.3);
			tween.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field5034_A))
				{
					base.Ctx.Method663_A("part_pick", -3f, field5035_A ? 1.25f : 0.9f);
					base.Ctx.Method655_A(field5035_A ? Type870_c.Method6855_b("KONEKTOR TERLEPAS!") : Type870_c.Method6855_b("PORT CAS BEBAS!"), Type1419_p.field13945_F, base.Ctx.Method643_A(field5034_A), 32);
					base.Ctx.Method660_A(base.Ctx.Method643_A(field5034_A) + Vector3.Up * 0.002f, new Color("#FFF1C2"), 0.02f);
					field4888_A = field5034_A.CreateTween();
					field4888_A.TweenProperty(field5034_A, "transform", base.Ctx.Fault.Method1872_A(field5034_A), 0.3199999928474426).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
				}
			}));
			field4892_a = tween;
			return;
		}
		if (field4884_A != null && field4884_A.Visible)
		{
			field4858_H = 1.25f;
			Node3D field5037_A = field4884_A;
			Tween tween2 = CreateTween();
			tween2.TweenInterval(0.3);
			tween2.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field5037_A) && field5037_A.Visible)
				{
					base.Ctx.Method663_A("part_pick", -3f, 0.85f);
					base.Ctx.Method655_A(Type870_c.Method6855_b("PELAT TERLEPAS!"), Type1419_p.field13945_F, base.Ctx.Method630_B("tray"), 32);
					field4893_B = base.Ctx.Method667_A(field5037_A, 0.012f, 0.22f);
					field4893_B?.TweenCallback(Callable.From(delegate
					{
						if (GodotObject.IsInstanceValid(field5037_A) && field5037_A.Visible)
						{
							base.Ctx.Method672_B(field5037_A);
						}
					}));
				}
			}));
			field4892_a = tween2;
			return;
		}
		if (base.Ctx.Fault.Method1867_A(base.Step))
		{
			if (field4885_a == null)
			{
				base.Ctx.Method655_A(Type870_c.Method6855_b("SEKRUP COVER LEPAS!"), Type1419_p.field13945_F, null, 34);
				return;
			}
			field4858_H = 1.4f;
			Node3D field5040_A = field4885_a;
			Tween tween3 = CreateTween();
			tween3.TweenInterval(0.3);
			tween3.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field5040_A) && field5040_A.Visible)
				{
					base.Ctx.Method655_A(Type870_c.Method6855_b("COVER TERBUKA!"), Type1419_p.field13945_F, null, 34);
					field4894_b = Method4154_A(base.Ctx, field5040_A);
				}
			}));
			field4892_a = tween3;
			return;
		}
		Node3D deviceRoot = base.Ctx.DeviceRoot;
		if (deviceRoot == null)
		{
			return;
		}
		field4891_a = deviceRoot.Position;
		field4871_B = true;
		Tween tween4 = deviceRoot.CreateTween();
		tween4.TweenInterval(0.28);
		tween4.TweenCallback(Callable.From(delegate
		{
			base.Ctx.Method663_A("device_pickup", -8f, 1.2f);
			base.Ctx.Method655_A(Type870_c.Method6855_b("PAPAN TERBUKA!"), Type1419_p.field13945_F, null, 34);
			foreach (Type553_A item2 in field4842_A)
			{
				base.Ctx.Method662_A(item2.field4899_A, 5, new Color(0.85f, 0.8f, 0.7f, 0.7f));
			}
		}));
		tween4.TweenProperty(deviceRoot, "position:y", field4891_a.Y + 0.0022f, 0.10000000149011612).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
		tween4.TweenProperty(deviceRoot, "position:y", field4891_a.Y, 0.2199999988079071).SetTrans(Tween.TransitionType.Bounce).SetEase(Tween.EaseType.Out);
		field4892_a = tween4;
	}

	private float Method4157_a(Vector3 P_0)
	{
		float num = field4883_p - base.Ctx.Method628_a(P_0).X;
		return Mathf.Lerp(52f, 6f, Mathf.Clamp((num - 0.05f) / 0.13f, 0f, 1f));
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		if (field4842_A.Count == 0)
		{
			return;
		}
		if (field4862_J > 0f)
		{
			field4862_J -= num;
		}
		if (field4858_H >= 0f)
		{
			field4858_H -= num;
			if (field4858_H < 0f)
			{
				Method5656_A(field4861_i);
			}
			return;
		}
		Type86_g right = base.Ctx.Hands.Right;
		if (right.ToolId == base.Step.Tool)
		{
			right.field898_a = Method4157_a(field4843_A?.field4899_A ?? field4844_a?.field4899_A ?? right.Target);
		}
		if (!base.Ctx.ToolOk)
		{
			Method4139_a();
			Method4159_f(null);
			return;
		}
		if (field4859_h > 0f)
		{
			field4859_h -= num;
			if (field4859_h <= 0f && field4843_A == null && base.Ctx.MouseDown && !base.Ctx.MouseOverUi)
			{
				Type553_A type553_A = Method4132_d();
				if (type553_A != null)
				{
					Method4137_B(type553_A);
				}
			}
			return;
		}
		if (field4863_j > 0f)
		{
			field4864_K += num;
			Type553_A type553_A2 = field4843_A ?? field4844_a;
			if (type553_A2 != null && !type553_A2.field4906_A)
			{
				Method4120_a(type553_A2);
			}
		}
		if (field4880_P > 0f)
		{
			field4880_P -= num;
		}
		if (field4881_C && field4882_c && field4843_A == null && field4880_P <= 0f)
		{
			Type553_A type553_A3 = field4842_A.FirstOrDefault((Type553_A type553_A5) => !type553_A5.field4906_A);
			if (type553_A3 != null)
			{
				Method4137_B(type553_A3);
			}
		}
		if (field4843_A != null)
		{
			Type553_A type553_A4 = field4843_A;
			field4853_e += num;
			if (field4872_b)
			{
				if (field4869_A)
				{
					Method4162_b(type553_A4, num);
					if (field4843_A == type553_A4 && type553_A4.field4909_b && field4851_d >= (type553_A4.field4902_a + type553_A4.field4903_B) * 0.5f)
					{
						Method4151_a(type553_A4, true);
					}
				}
				else
				{
					Method4160_B(type553_A4, num);
					if (field4853_e >= 0.45f)
					{
						Method4143_A(type553_A4, true);
					}
				}
			}
			else if (!base.Ctx.MouseDown)
			{
				Method4142_f();
			}
			else if (base.Ctx.Method639_b(type553_A4.field4899_A) > Method4131_A(type553_A4.field4899_A) * 2.4f)
			{
				Method4139_a();
			}
			else if (field4869_A)
			{
				Method4162_b(type553_A4, num);
			}
			else
			{
				Method4160_B(type553_A4, num);
			}
		}
		else
		{
			Method4159_f(base.Ctx.MouseOverUi ? null : Method4132_d());
			if (field4860_I > 0f)
			{
				field4860_I -= num;
				Vector3 vector = field4844_a?.field4899_A ?? base.Ctx.Method636_A(field4855_f);
				right.Method799_A(vector + new Vector3(0.011f, 0.007f, 0.006f));
			}
			else if (field4844_a != null)
			{
				right.Method799_A(field4844_a.field4899_A + Vector3.Up * ((field4869_A && field4844_a.field4909_b) ? (field4857_g + 0.003f) : 0.0035f));
			}
			else if (!right.FollowMouse)
			{
				right.Method800_a(field4855_f);
			}
		}
	}

	private void Method4159_f(Type553_A P_0)
	{
		if (P_0 == field4844_a)
		{
			return;
		}
		field4844_a = P_0;
		if (P_0 != null)
		{
			field4847_A = P_0.field4899_A;
			Method4120_a(P_0);
			if (!field4869_A)
			{
				field4845_A.Needle = -1f;
				field4845_A.Method4223_A(Type568_j.Mode.Preview);
			}
			else
			{
				field4846_A.Value = 0f;
				field4846_A.Method4249_A(Type573_K.Mode.Preview);
			}
			base.Ctx.Method663_A("ui_hover", -10f);
		}
		else if (!field4869_A)
		{
			field4845_A?.Method4223_A(Type568_j.Mode.Hidden);
		}
		else
		{
			field4846_A?.Method4249_A(Type573_K.Mode.Hidden);
		}
	}

	private void Method4160_B(Type553_A P_0, float P_1)
	{
		Type86_g right = base.Ctx.Hands.Right;
		float surge = Surge;
		float num = Mathf.PosMod(field4848_C - Method4119_A(P_0), 1f);
		float num2 = ((num <= field4850_D || num >= 1f - field4850_D) ? (field4849_c * field4879_o) : ((num <= field4850_D + 0.05f) ? field4849_c : field4877_n));
		field4848_C = Mathf.PosMod(field4848_C - num2 * surge * P_1, 1f);
		field4845_A.Needle = field4848_C;
		right.field902_c -= P_1 * 14f * surge;
		right.Method799_A(P_0.field4899_A);
		P_0.field4911_C += P_1 * 9f * surge;
		float num3 = Mathf.Min(1f, field4853_e / 1.2f) * field4857_g * 0.35f;
		P_0.field4896_A.Transform = new Transform3D(P_0.field4897_A.Basis * Method4161_g() * new Basis(Vector3.Up, P_0.field4911_C), P_0.field4897_A.Origin + P_0.field4900_a * num3);
		Method4163_A(P_1);
	}

	private Basis Method4161_g()
	{
		if (field4863_j <= 0f)
		{
			return Basis.Identity;
		}
		float s = field4864_K * 8.5f;
		return new Basis(new Vector3(Mathf.Cos(s), 0f, Mathf.Sin(s)), Mathf.DegToRad(5f) * field4863_j);
	}

	private void Method4162_b(Type553_A P_0, float P_1)
	{
		Type86_g right = base.Ctx.Hands.Right;
		if (!P_0.field4909_b)
		{
			right.Method799_A(P_0.field4899_A + Vector3.Up * field4857_g);
			return;
		}
		float surge = Surge;
		float num = P_0.field4902_a + Drift;
		float num2 = P_0.field4903_B + Drift;
		float num3 = ((field4851_d < num - 0.06f) ? field4878_O : ((field4851_d >= num && field4851_d <= num2) ? (field4852_E * field4879_o) : field4852_E));
		field4851_d += num3 * surge * P_1;
		field4846_A.Value = field4851_d;
		right.field902_c += P_1 * 14f * surge;
		float weight = Type1078_Z.Method10154_a(Mathf.Clamp(field4851_d / Mathf.Max(0.05f, P_0.field4902_a), 0f, 1f));
		P_0.field4911_C -= P_1 * 9f * surge;
		Transform3D transform3D = P_0.field4898_a.InterpolateWith(P_0.field4897_A, weight);
		P_0.field4914_A?.Kill();
		P_0.field4914_A = null;
		P_0.field4896_A.Transform = new Transform3D(transform3D.Basis * Method4161_g() * new Basis(Vector3.Up, P_0.field4911_C), transform3D.Origin);
		right.Method799_A(base.Ctx.Method643_A(P_0.field4896_A));
		right.field901_C = 1.7f + 1.3f * field4863_j + 1.6f * Mathf.Clamp((field4851_d - P_0.field4903_B) / Mathf.Max(0.02f, 1f - P_0.field4903_B), 0f, 1f);
		Method4163_A(P_1, 1f + 0.35f * field4851_d);
		if (field4851_d >= 1f)
		{
			Method4152_e(P_0);
		}
	}

	private void Method4163_A(float P_0, float P_1 = 1f)
	{
		field4854_F -= P_0;
		if (!(field4854_F > 0f))
		{
			field4854_F = 0.2f;
			base.Ctx.Method663_A("screw_turn", -7f, P_1);
		}
	}

	public override void Virtual_a()
	{
		field4892_a?.Kill();
		field4893_B?.Kill();
		if (field4871_B && base.Ctx.DeviceRoot != null)
		{
			base.Ctx.DeviceRoot.Position = field4891_a;
		}
		foreach (Type553_A item in field4842_A)
		{
			item.field4914_A?.Kill();
			item.field4914_A = null;
			item.field4908_B = false;
			if (!GodotObject.IsInstanceValid(item.field4896_A))
			{
				continue;
			}
			base.Ctx.Method647_A(item.field4896_A, false);
			if (base.Finished)
			{
				if (!field4869_A)
				{
					if (item.field4896_A.Visible)
					{
						Method4147_a(item, 0f);
					}
				}
				else
				{
					base.Ctx.Scene.Method1461_C(item.field4896_A);
					base.Ctx.Fault.Method1877_B(item.field4896_A);
					item.field4896_A.Visible = true;
				}
				continue;
			}
			base.Ctx.Method654_b(item.field4896_A);
			base.Ctx.Fault.Method1877_B(item.field4896_A);
			if (!field4869_A)
			{
				base.Ctx.Scene.Method1461_C(item.field4896_A);
				item.field4896_A.Visible = true;
			}
			else if (item.field4896_A.Visible || base.Ctx.Method674_C(item.field4896_A) == null)
			{
				base.Ctx.Method672_B(item.field4896_A, 0f);
			}
		}
		field4888_A?.Kill();
		if (field4886_B != null && GodotObject.IsInstanceValid(field4886_B) && field4842_A.Count > 0)
		{
			if (base.Finished)
			{
				base.Ctx.Fault.Method1873_A(field4886_B, !field4869_A);
			}
			else
			{
				field4886_B.Transform = field4887_A;
			}
		}
		field4894_b?.Kill();
		if (field4885_a != null && GodotObject.IsInstanceValid(field4885_a) && field4842_A.Count > 0)
		{
			base.Ctx.Fault.Method1877_B(field4885_a);
			field4885_a.Visible = (base.Finished ? field4869_A : (!field4869_A));
		}
		if (field4884_A != null && GodotObject.IsInstanceValid(field4884_A) && field4842_A.Count != 0)
		{
			if (base.Finished ? field4869_A : (!field4869_A))
			{
				base.Ctx.Scene.Method1461_C(field4884_A);
				base.Ctx.Fault.Method1877_B(field4884_A);
				field4884_A.Visible = true;
			}
			else if (field4884_A.Visible || base.Ctx.Method674_C(field4884_A) == null)
			{
				base.Ctx.Method672_B(field4884_A, 0f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(30)
		{
			new MethodInfo(Type554_a.field4915_A, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "leniency", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4916_a, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4917_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4918_b, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4919_C, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4920_c, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4921_D, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "turns", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4922_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4923_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4924_e, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type554_a.field4925_F, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type554_a.field4926_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "ring", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4927_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "ring", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4928_g, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4929_H, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4930_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4931_I, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4932_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type554_a.field4933_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4934_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4935_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4936_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4937_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "hint", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4938_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4939_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4940_m, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4941_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4942_n, new PropertyInfo(Variant.Type.Basis, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type554_a.field4943_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pitch", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type554_a.field4944_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type554_a.field4915_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4094_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4916_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4102_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4917_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method4103_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4918_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4105_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4919_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4106_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4920_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4107_C(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4921_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4116_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4922_d && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4923_E && P_1.Count == 0)
		{
			Method4122_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4924_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4123_A(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4925_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4124_a(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4926_f && P_1.Count == 1)
		{
			Method4125_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4927_G && P_1.Count == 1)
		{
			Method4126_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4928_g && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method4127_C());
			return true;
		}
		if (method == Type554_a.field4929_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4128_c());
			return true;
		}
		if (method == Type554_a.field4930_h && P_1.Count == 0)
		{
			Method4130_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4931_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4131_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4932_i && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4933_J && P_1.Count == 0)
		{
			Method4134_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4934_j && P_1.Count == 0)
		{
			Method4135_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4935_K && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4936_k && P_1.Count == 0)
		{
			Method4138_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4937_L && P_1.Count == 1)
		{
			Method4139_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4938_l && P_1.Count == 0)
		{
			Method4142_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4939_M && P_1.Count == 0)
		{
			Method4156_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4940_m && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4157_a(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4941_N && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4942_n && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Basis>(Method4161_g());
			return true;
		}
		if (method == Type554_a.field4943_O && P_1.Count == 2)
		{
			Method4163_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type554_a.field4944_o && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4167_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type554_a.field4915_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4094_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4921_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4116_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type554_a.field4925_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4124_a(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type554_a.field4915_A)
		{
			return true;
		}
		if (method == Type554_a.field4916_a)
		{
			return true;
		}
		if (method == Type554_a.field4917_B)
		{
			return true;
		}
		if (method == Type554_a.field4918_b)
		{
			return true;
		}
		if (method == Type554_a.field4919_C)
		{
			return true;
		}
		if (method == Type554_a.field4920_c)
		{
			return true;
		}
		if (method == Type554_a.field4921_D)
		{
			return true;
		}
		if (method == Type554_a.field4922_d)
		{
			return true;
		}
		if (method == Type554_a.field4923_E)
		{
			return true;
		}
		if (method == Type554_a.field4924_e)
		{
			return true;
		}
		if (method == Type554_a.field4925_F)
		{
			return true;
		}
		if (method == Type554_a.field4926_f)
		{
			return true;
		}
		if (method == Type554_a.field4927_G)
		{
			return true;
		}
		if (method == Type554_a.field4928_g)
		{
			return true;
		}
		if (method == Type554_a.field4929_H)
		{
			return true;
		}
		if (method == Type554_a.field4930_h)
		{
			return true;
		}
		if (method == Type554_a.field4931_I)
		{
			return true;
		}
		if (method == Type554_a.field4932_i)
		{
			return true;
		}
		if (method == Type554_a.field4933_J)
		{
			return true;
		}
		if (method == Type554_a.field4934_j)
		{
			return true;
		}
		if (method == Type554_a.field4935_K)
		{
			return true;
		}
		if (method == Type554_a.field4936_k)
		{
			return true;
		}
		if (method == Type554_a.field4937_L)
		{
			return true;
		}
		if (method == Type554_a.field4938_l)
		{
			return true;
		}
		if (method == Type554_a.field4939_M)
		{
			return true;
		}
		if (method == Type554_a.field4940_m)
		{
			return true;
		}
		if (method == Type554_a.field4941_N)
		{
			return true;
		}
		if (method == Type554_a.field4942_n)
		{
			return true;
		}
		if (method == Type554_a.field4943_O)
		{
			return true;
		}
		if (method == Type554_a.field4944_o)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type555_B.field4962_i)
		{
			field4845_A = VariantUtils.ConvertTo<Type568_j>(in value);
			return true;
		}
		if (name == Type555_B.field4963_J)
		{
			field4846_A = VariantUtils.ConvertTo<Type573_K>(in value);
			return true;
		}
		if (name == Type555_B.field4964_j)
		{
			field4847_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type555_B.field4965_K)
		{
			field4848_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4966_k)
		{
			field4849_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4967_L)
		{
			field4850_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4968_l)
		{
			field4851_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4969_M)
		{
			field4852_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4970_m)
		{
			field4853_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4971_N)
		{
			field4854_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4972_n)
		{
			field4855_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4973_O)
		{
			field4856_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4974_o)
		{
			field4857_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4975_P)
		{
			field4858_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4976_p)
		{
			field4859_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4977_Q)
		{
			field4860_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4978_q)
		{
			field4861_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4979_R)
		{
			field4862_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4980_r)
		{
			field4863_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4981_S)
		{
			field4864_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4982_s)
		{
			field4865_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4983_T)
		{
			field4866_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4984_t)
		{
			field4867_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type555_B.field4985_U)
		{
			field4868_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type555_B.field4986_u)
		{
			field4869_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type555_B.field4987_V)
		{
			field4870_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type555_B.field4988_v)
		{
			field4871_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type555_B.field4989_W)
		{
			field4872_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type555_B.field4990_w)
		{
			field4877_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4991_X)
		{
			field4878_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4992_x)
		{
			field4879_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4993_Y)
		{
			field4880_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4994_y)
		{
			field4881_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type555_B.field4995_Z)
		{
			field4882_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type555_B.field4996_z)
		{
			field4883_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type555_B.field4997_aA)
		{
			field4884_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type555_B.field4998_aa)
		{
			field4885_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type555_B.field4999_aB)
		{
			field4886_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type555_B.field5000_ab)
		{
			field4887_A = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type555_B.field5001_aC)
		{
			field4888_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type555_B.field5002_ac)
		{
			field4889_A = VariantUtils.ConvertTo<Type493_f>(in value);
			return true;
		}
		if (name == Type555_B.field5003_aD)
		{
			field4891_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type555_B.field5004_ad)
		{
			field4892_a = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type555_B.field5005_aE)
		{
			field4893_B = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type555_B.field5006_ae)
		{
			field4894_b = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type555_B.field5007_aF)
		{
			field4895_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type555_B.field4945_A)
		{
			from = Automatic;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type555_B.field4946_a)
		{
			from = Chained;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		int from2;
		if (name == Type555_B.field4947_B)
		{
			from2 = Count;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type555_B.field4948_b)
		{
			from2 = DoneCount;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type555_B.field4949_C)
		{
			from = Closing;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type555_B.field4950_c)
		{
			from2 = ActiveIndex;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		float from3;
		if (name == Type555_B.field4951_D)
		{
			from3 = HoldTime;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4952_d)
		{
			from3 = NeedleOffset;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4953_E)
		{
			from3 = ZoneHalf;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4954_e)
		{
			from3 = Torque;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4955_F)
		{
			from3 = BandFrom;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4956_f)
		{
			from3 = BandTo;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4957_G)
		{
			from3 = Wobble;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4958_g)
		{
			from = Driving;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type555_B.field4959_H)
		{
			from3 = Par;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4960_h)
		{
			from3 = Surge;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4961_I)
		{
			from3 = Drift;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type555_B.field4962_i)
		{
			value = VariantUtils.CreateFrom(in field4845_A);
			return true;
		}
		if (name == Type555_B.field4963_J)
		{
			value = VariantUtils.CreateFrom(in field4846_A);
			return true;
		}
		if (name == Type555_B.field4964_j)
		{
			value = VariantUtils.CreateFrom(in field4847_A);
			return true;
		}
		if (name == Type555_B.field4965_K)
		{
			value = VariantUtils.CreateFrom(in field4848_C);
			return true;
		}
		if (name == Type555_B.field4966_k)
		{
			value = VariantUtils.CreateFrom(in field4849_c);
			return true;
		}
		if (name == Type555_B.field4967_L)
		{
			value = VariantUtils.CreateFrom(in field4850_D);
			return true;
		}
		if (name == Type555_B.field4968_l)
		{
			value = VariantUtils.CreateFrom(in field4851_d);
			return true;
		}
		if (name == Type555_B.field4969_M)
		{
			value = VariantUtils.CreateFrom(in field4852_E);
			return true;
		}
		if (name == Type555_B.field4970_m)
		{
			value = VariantUtils.CreateFrom(in field4853_e);
			return true;
		}
		if (name == Type555_B.field4971_N)
		{
			value = VariantUtils.CreateFrom(in field4854_F);
			return true;
		}
		if (name == Type555_B.field4972_n)
		{
			value = VariantUtils.CreateFrom(in field4855_f);
			return true;
		}
		if (name == Type555_B.field4973_O)
		{
			value = VariantUtils.CreateFrom(in field4856_G);
			return true;
		}
		if (name == Type555_B.field4974_o)
		{
			value = VariantUtils.CreateFrom(in field4857_g);
			return true;
		}
		if (name == Type555_B.field4975_P)
		{
			value = VariantUtils.CreateFrom(in field4858_H);
			return true;
		}
		if (name == Type555_B.field4976_p)
		{
			value = VariantUtils.CreateFrom(in field4859_h);
			return true;
		}
		if (name == Type555_B.field4977_Q)
		{
			value = VariantUtils.CreateFrom(in field4860_I);
			return true;
		}
		if (name == Type555_B.field4978_q)
		{
			value = VariantUtils.CreateFrom(in field4861_i);
			return true;
		}
		if (name == Type555_B.field4979_R)
		{
			value = VariantUtils.CreateFrom(in field4862_J);
			return true;
		}
		if (name == Type555_B.field4980_r)
		{
			value = VariantUtils.CreateFrom(in field4863_j);
			return true;
		}
		if (name == Type555_B.field4981_S)
		{
			value = VariantUtils.CreateFrom(in field4864_K);
			return true;
		}
		if (name == Type555_B.field4982_s)
		{
			value = VariantUtils.CreateFrom(in field4865_k);
			return true;
		}
		if (name == Type555_B.field4983_T)
		{
			value = VariantUtils.CreateFrom(in field4866_L);
			return true;
		}
		if (name == Type555_B.field4984_t)
		{
			value = VariantUtils.CreateFrom(in field4867_A);
			return true;
		}
		if (name == Type555_B.field4985_U)
		{
			value = VariantUtils.CreateFrom(in field4868_a);
			return true;
		}
		if (name == Type555_B.field4986_u)
		{
			value = VariantUtils.CreateFrom(in field4869_A);
			return true;
		}
		if (name == Type555_B.field4987_V)
		{
			value = VariantUtils.CreateFrom(in field4870_a);
			return true;
		}
		if (name == Type555_B.field4988_v)
		{
			value = VariantUtils.CreateFrom(in field4871_B);
			return true;
		}
		if (name == Type555_B.field4989_W)
		{
			value = VariantUtils.CreateFrom(in field4872_b);
			return true;
		}
		if (name == Type555_B.field4990_w)
		{
			value = VariantUtils.CreateFrom(in field4877_n);
			return true;
		}
		if (name == Type555_B.field4991_X)
		{
			value = VariantUtils.CreateFrom(in field4878_O);
			return true;
		}
		if (name == Type555_B.field4992_x)
		{
			value = VariantUtils.CreateFrom(in field4879_o);
			return true;
		}
		if (name == Type555_B.field4993_Y)
		{
			value = VariantUtils.CreateFrom(in field4880_P);
			return true;
		}
		if (name == Type555_B.field4994_y)
		{
			value = VariantUtils.CreateFrom(in field4881_C);
			return true;
		}
		if (name == Type555_B.field4995_Z)
		{
			value = VariantUtils.CreateFrom(in field4882_c);
			return true;
		}
		if (name == Type555_B.field4996_z)
		{
			value = VariantUtils.CreateFrom(in field4883_p);
			return true;
		}
		if (name == Type555_B.field4997_aA)
		{
			value = VariantUtils.CreateFrom(in field4884_A);
			return true;
		}
		if (name == Type555_B.field4998_aa)
		{
			value = VariantUtils.CreateFrom(in field4885_a);
			return true;
		}
		if (name == Type555_B.field4999_aB)
		{
			value = VariantUtils.CreateFrom(in field4886_B);
			return true;
		}
		if (name == Type555_B.field5000_ab)
		{
			value = VariantUtils.CreateFrom(in field4887_A);
			return true;
		}
		if (name == Type555_B.field5001_aC)
		{
			value = VariantUtils.CreateFrom(in field4888_A);
			return true;
		}
		if (name == Type555_B.field5002_ac)
		{
			value = VariantUtils.CreateFrom(in field4889_A);
			return true;
		}
		if (name == Type555_B.field5003_aD)
		{
			value = VariantUtils.CreateFrom(in field4891_a);
			return true;
		}
		if (name == Type555_B.field5004_ad)
		{
			value = VariantUtils.CreateFrom(in field4892_a);
			return true;
		}
		if (name == Type555_B.field5005_aE)
		{
			value = VariantUtils.CreateFrom(in field4893_B);
			return true;
		}
		if (name == Type555_B.field5006_ae)
		{
			value = VariantUtils.CreateFrom(in field4894_b);
			return true;
		}
		if (name == Type555_B.field5007_aF)
		{
			value = VariantUtils.CreateFrom(in field4895_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type555_B.field4962_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field4963_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type555_B.field4964_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4965_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4966_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4967_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4968_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4969_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4970_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4971_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4972_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4973_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4974_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4975_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4976_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4977_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4978_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4979_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4980_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4981_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4982_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4983_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type555_B.field4984_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type555_B.field4985_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4986_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4987_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4988_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4989_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4990_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4991_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4992_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4993_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4994_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4995_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4945_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4946_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4996_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field4997_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field4998_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field4999_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type555_B.field5000_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field5001_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field5002_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type555_B.field5003_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field5004_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field5005_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field5006_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type555_B.field4947_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type555_B.field4948_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4949_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type555_B.field4950_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4951_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4952_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4953_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4954_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4955_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4956_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4957_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type555_B.field4958_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4959_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4960_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type555_B.field4961_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type555_B.field5007_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type555_B.field4962_i, Variant.From(in field4845_A));
		P_0.AddProperty(Type555_B.field4963_J, Variant.From(in field4846_A));
		P_0.AddProperty(Type555_B.field4964_j, Variant.From(in field4847_A));
		P_0.AddProperty(Type555_B.field4965_K, Variant.From(in field4848_C));
		P_0.AddProperty(Type555_B.field4966_k, Variant.From(in field4849_c));
		P_0.AddProperty(Type555_B.field4967_L, Variant.From(in field4850_D));
		P_0.AddProperty(Type555_B.field4968_l, Variant.From(in field4851_d));
		P_0.AddProperty(Type555_B.field4969_M, Variant.From(in field4852_E));
		P_0.AddProperty(Type555_B.field4970_m, Variant.From(in field4853_e));
		P_0.AddProperty(Type555_B.field4971_N, Variant.From(in field4854_F));
		P_0.AddProperty(Type555_B.field4972_n, Variant.From(in field4855_f));
		P_0.AddProperty(Type555_B.field4973_O, Variant.From(in field4856_G));
		P_0.AddProperty(Type555_B.field4974_o, Variant.From(in field4857_g));
		P_0.AddProperty(Type555_B.field4975_P, Variant.From(in field4858_H));
		P_0.AddProperty(Type555_B.field4976_p, Variant.From(in field4859_h));
		P_0.AddProperty(Type555_B.field4977_Q, Variant.From(in field4860_I));
		P_0.AddProperty(Type555_B.field4978_q, Variant.From(in field4861_i));
		P_0.AddProperty(Type555_B.field4979_R, Variant.From(in field4862_J));
		P_0.AddProperty(Type555_B.field4980_r, Variant.From(in field4863_j));
		P_0.AddProperty(Type555_B.field4981_S, Variant.From(in field4864_K));
		P_0.AddProperty(Type555_B.field4982_s, Variant.From(in field4865_k));
		P_0.AddProperty(Type555_B.field4983_T, Variant.From(in field4866_L));
		P_0.AddProperty(Type555_B.field4984_t, Variant.From(in field4867_A));
		P_0.AddProperty(Type555_B.field4985_U, Variant.From(in field4868_a));
		P_0.AddProperty(Type555_B.field4986_u, Variant.From(in field4869_A));
		P_0.AddProperty(Type555_B.field4987_V, Variant.From(in field4870_a));
		P_0.AddProperty(Type555_B.field4988_v, Variant.From(in field4871_B));
		P_0.AddProperty(Type555_B.field4989_W, Variant.From(in field4872_b));
		P_0.AddProperty(Type555_B.field4990_w, Variant.From(in field4877_n));
		P_0.AddProperty(Type555_B.field4991_X, Variant.From(in field4878_O));
		P_0.AddProperty(Type555_B.field4992_x, Variant.From(in field4879_o));
		P_0.AddProperty(Type555_B.field4993_Y, Variant.From(in field4880_P));
		P_0.AddProperty(Type555_B.field4994_y, Variant.From(in field4881_C));
		P_0.AddProperty(Type555_B.field4995_Z, Variant.From(in field4882_c));
		P_0.AddProperty(Type555_B.field4996_z, Variant.From(in field4883_p));
		P_0.AddProperty(Type555_B.field4997_aA, Variant.From(in field4884_A));
		P_0.AddProperty(Type555_B.field4998_aa, Variant.From(in field4885_a));
		P_0.AddProperty(Type555_B.field4999_aB, Variant.From(in field4886_B));
		P_0.AddProperty(Type555_B.field5000_ab, Variant.From(in field4887_A));
		P_0.AddProperty(Type555_B.field5001_aC, Variant.From(in field4888_A));
		P_0.AddProperty(Type555_B.field5002_ac, Variant.From(in field4889_A));
		P_0.AddProperty(Type555_B.field5003_aD, Variant.From(in field4891_a));
		P_0.AddProperty(Type555_B.field5004_ad, Variant.From(in field4892_a));
		P_0.AddProperty(Type555_B.field5005_aE, Variant.From(in field4893_B));
		P_0.AddProperty(Type555_B.field5006_ae, Variant.From(in field4894_b));
		P_0.AddProperty(Type555_B.field5007_aF, Variant.From(in field4895_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type555_B.field4962_i, out var value))
		{
			field4845_A = value.As<Type568_j>();
		}
		if (P_0.TryGetProperty(Type555_B.field4963_J, out var value2))
		{
			field4846_A = value2.As<Type573_K>();
		}
		if (P_0.TryGetProperty(Type555_B.field4964_j, out var value3))
		{
			field4847_A = value3.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type555_B.field4965_K, out var value4))
		{
			field4848_C = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4966_k, out var value5))
		{
			field4849_c = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4967_L, out var value6))
		{
			field4850_D = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4968_l, out var value7))
		{
			field4851_d = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4969_M, out var value8))
		{
			field4852_E = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4970_m, out var value9))
		{
			field4853_e = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4971_N, out var value10))
		{
			field4854_F = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4972_n, out var value11))
		{
			field4855_f = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4973_O, out var value12))
		{
			field4856_G = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4974_o, out var value13))
		{
			field4857_g = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4975_P, out var value14))
		{
			field4858_H = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4976_p, out var value15))
		{
			field4859_h = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4977_Q, out var value16))
		{
			field4860_I = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4978_q, out var value17))
		{
			field4861_i = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4979_R, out var value18))
		{
			field4862_J = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4980_r, out var value19))
		{
			field4863_j = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4981_S, out var value20))
		{
			field4864_K = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4982_s, out var value21))
		{
			field4865_k = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4983_T, out var value22))
		{
			field4866_L = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4984_t, out var value23))
		{
			field4867_A = value23.As<int>();
		}
		if (P_0.TryGetProperty(Type555_B.field4985_U, out var value24))
		{
			field4868_a = value24.As<int>();
		}
		if (P_0.TryGetProperty(Type555_B.field4986_u, out var value25))
		{
			field4869_A = value25.As<bool>();
		}
		if (P_0.TryGetProperty(Type555_B.field4987_V, out var value26))
		{
			field4870_a = value26.As<bool>();
		}
		if (P_0.TryGetProperty(Type555_B.field4988_v, out var value27))
		{
			field4871_B = value27.As<bool>();
		}
		if (P_0.TryGetProperty(Type555_B.field4989_W, out var value28))
		{
			field4872_b = value28.As<bool>();
		}
		if (P_0.TryGetProperty(Type555_B.field4990_w, out var value29))
		{
			field4877_n = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4991_X, out var value30))
		{
			field4878_O = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4992_x, out var value31))
		{
			field4879_o = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4993_Y, out var value32))
		{
			field4880_P = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4994_y, out var value33))
		{
			field4881_C = value33.As<bool>();
		}
		if (P_0.TryGetProperty(Type555_B.field4995_Z, out var value34))
		{
			field4882_c = value34.As<bool>();
		}
		if (P_0.TryGetProperty(Type555_B.field4996_z, out var value35))
		{
			field4883_p = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type555_B.field4997_aA, out var value36))
		{
			field4884_A = value36.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type555_B.field4998_aa, out var value37))
		{
			field4885_a = value37.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type555_B.field4999_aB, out var value38))
		{
			field4886_B = value38.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type555_B.field5000_ab, out var value39))
		{
			field4887_A = value39.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type555_B.field5001_aC, out var value40))
		{
			field4888_A = value40.As<Tween>();
		}
		if (P_0.TryGetProperty(Type555_B.field5002_ac, out var value41))
		{
			field4889_A = value41.As<Type493_f>();
		}
		if (P_0.TryGetProperty(Type555_B.field5003_aD, out var value42))
		{
			field4891_a = value42.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type555_B.field5004_ad, out var value43))
		{
			field4892_a = value43.As<Tween>();
		}
		if (P_0.TryGetProperty(Type555_B.field5005_aE, out var value44))
		{
			field4893_B = value44.As<Tween>();
		}
		if (P_0.TryGetProperty(Type555_B.field5006_ae, out var value45))
		{
			field4894_b = value45.As<Tween>();
		}
		if (P_0.TryGetProperty(Type555_B.field5007_aF, out var value46))
		{
			field4895_A = value46.As<Control>();
		}
	}

	[CompilerGenerated]
	private float Method4175_G(Type553_A P_0)
	{
		return base.Ctx.Method628_a(P_0.field4899_A).Y;
	}

	[CompilerGenerated]
	private float Method4176_g(Type553_A P_0)
	{
		return base.Ctx.Method628_a(P_0.field4899_A).X;
	}

	[CompilerGenerated]
	private Vector3 Method4177_H()
	{
		return field4847_A;
	}

	[CompilerGenerated]
	private void Method4178_h()
	{
		base.Ctx.Method663_A("device_place", -10f, 1.5f);
		base.Ctx.Method662_A(base.Ctx.Method644_a(field4884_A), 6, new Color(1f, 0.96f, 0.85f, 0.7f));
	}

	[CompilerGenerated]
	private static void Method4179_A(Rect2 P_0, ref Type560_d P_1)
	{
		if (!(P_0.Size.X <= 0f) && P_0.Grow(10f).Intersects(new Rect2(P_1.field5020_A - P_1.field5021_a, P_1.field5021_a * 2f)))
		{
			P_1.field5020_A.X = ((P_0.GetCenter().X < P_1.field5022_B.X * 0.5f) ? (P_0.End.X + P_1.field5021_a.X + 10f) : (P_0.Position.X - P_1.field5021_a.X - 10f));
		}
	}

	[CompilerGenerated]
	private void Method4180_I()
	{
		base.Ctx.Method663_A("device_pickup", -8f, 1.2f);
		base.Ctx.Method655_A(Type870_c.Method6855_b("PAPAN TERBUKA!"), Type1419_p.field13945_F, null, 34);
		foreach (Type553_A item in field4842_A)
		{
			base.Ctx.Method662_A(item.field4899_A, 5, new Color(0.85f, 0.8f, 0.7f, 0.7f));
		}
	}
}
