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
using Recovered_c;
using ServisJaya;

namespace Recovered_f;

[ScriptPath("res://src/Bench/Games/FallbackGame.cs")]
public class FallbackGame : MiniGame
{
	public class Type330_A : Type733_A
	{
		public static readonly StringName field2556_A = "Begin";

		public static readonly StringName field2557_a = "CollectSpots";

		public static readonly StringName field2558_B = "StartRound";

		public static readonly StringName field2559_b = "OnInput";

		public static readonly StringName field2560_C = "BeginHold";

		public static readonly StringName field2561_c = "StopWork";

		public static readonly StringName field2562_D = "Release";

		public static readonly StringName field2563_d = "Slip";

		public static readonly StringName field2564_E = "NextRound";

		public static readonly StringName field2565_e = "FinishDevice";

		public static readonly StringName field2566_F = "Tick";

		public static readonly StringName field2567_f = "End";
	}

	public class Type331_a : Type734_a
	{
		public static readonly StringName field2568_A = "Value01";

		public static readonly StringName field2569_a = "ZoneFrom";

		public static readonly StringName field2570_B = "ZoneTo";

		public static readonly StringName field2571_b = "Round";

		public static readonly StringName field2572_C = "Holding";

		public static readonly StringName field2573_c = "Spot";

		public static readonly StringName field2574_D = "SpotNode";

		public static readonly StringName field2575_d = "_bar";

		public static readonly StringName field2576_E = "_caption";

		public static readonly StringName field2577_e = "_rounds";

		public static readonly StringName field2578_F = "_round";

		public static readonly StringName field2579_f = "_slips";

		public static readonly StringName field2580_G = "_value";

		public static readonly StringName field2581_g = "_zoneFrom";

		public static readonly StringName field2582_H = "_zoneTo";

		public static readonly StringName field2583_h = "_speed";

		public static readonly StringName field2584_I = "_doneTimer";

		public static readonly StringName field2585_i = "_fxTimer";

		public static readonly StringName field2586_J = "_holding";

		public static readonly StringName field2587_j = "_locked";

		public static readonly StringName field2588_K = "_loop";

		public static readonly StringName field2589_k = "_emitter";
	}

	public class Type332_B : Type735_B
	{
	}

	private Type247_S field2538_A;

	private Label field2539_A;

	private readonly List<Vector3> field2540_A = new List<Vector3>();

	private readonly List<Node3D> field2541_A = new List<Node3D>();

	private readonly List<float> field2542_A = new List<float>();

	private int field2543_A;

	private int field2544_a;

	private int field2545_B;

	private float field2546_A;

	private float field2547_a;

	private float field2548_B;

	private float field2549_b;

	private float field2550_C = -1f;

	private float field2551_c;

	private bool field2552_A;

	private bool field2553_a;

	private string field2554_A;

	private CpuParticles3D field2555_A;

	public float Value01 => field2546_A;

	public float ZoneFrom => field2547_a;

	public float ZoneTo => field2548_B;

	public int Round => field2544_a;

	public bool Holding => field2552_A;

	private Vector3 Spot => field2540_A[field2544_a * Mathf.Max(1, field2540_A.Count / Mathf.Max(1, field2543_A)) % field2540_A.Count];

	private Node3D SpotNode
	{
		get
		{
			if (field2541_A.Count != field2540_A.Count || field2540_A.Count <= 0)
			{
				return null;
			}
			return field2541_A[field2544_a * Mathf.Max(1, field2540_A.Count / Mathf.Max(1, field2543_A)) % field2540_A.Count];
		}
	}

	public override void Virtual_A()
	{
		Method2382_b();
		field2543_A = Mathf.Clamp((base.Step.Count > 0) ? (Mathf.CeilToInt((float)base.Step.Count * 0.5f) + 1) : 3, 2, 4);
		string text;
		switch (base.Step.Kind)
		{
		case StepKind.Heat:
			text = "heatgun_loop";
			break;
		case StepKind.Solder:
			text = "solder_sizzle_loop";
			break;
		case StepKind.Clean:
			text = "brush_loop";
			break;
		case StepKind.Pry:
		case StepKind.PullTab:
		case StepKind.Seal:
			text = "tape_stretch_loop";
			break;
		default:
			text = null;
			break;
		}
		field2554_A = text;
		Type214_p type214_p = new Type214_p(18, 20);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.MouseFilter = Control.MouseFilterEnum.Ignore;
		type214_p.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field2539_A = Type1419_p.Method14071_A("", 26, Type1419_p.field13956_k, true, HorizontalAlignment.Center);
		vBoxContainer.AddChild(field2539_A, forceReadableName: false, InternalMode.Disabled);
		field2538_A = new Type247_S
		{
			CustomMinimumSize = new Vector2(620f, 46f)
		};
		vBoxContainer.AddChild(field2538_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Hud.Method896_A(HudSlot.Bottom, type214_p);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tahan {0} untuk bekerja, lalu lepas saat penanda berada di zona {1}.", BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
		if (base.Step.Kind == StepKind.Solder)
		{
			field2555_A = base.Ctx.Fx.Method707_A(base.Ctx.Hands.Right.Tip);
		}
		if (base.Step.Kind == StepKind.Heat)
		{
			field2555_A = base.Ctx.Fx.Method709_A(base.Ctx.Hands.Right.Tip);
		}
		if (field2555_A != null)
		{
			field2555_A.Emitting = false;
		}
		Method2385_C();
	}

	private void Method2382_b()
	{
		IEnumerable<Node3D> enumerable;
		switch (base.Step.Kind)
		{
		case StepKind.Screws:
			enumerable = base.Ctx.Fault.Method1874_C(base.Step);
			break;
		case StepKind.Solder:
			enumerable = from P_0 in base.Ctx.Fault.Method1862_C("Pad")
				select base.Ctx.Fault.Method1864_b("Pad", P_0);
			break;
		case StepKind.Probe:
		case StepKind.Scope:
			enumerable = base.Ctx.Method642_C("TP");
			break;
		case StepKind.Quiz:
			enumerable = new Node3D[1] { base.Ctx.Fault.Method1863_B("R") };
			break;
		case StepKind.Heat:
		case StepKind.Pry:
		case StepKind.Seal:
			enumerable = base.Ctx.Method642_C("Seam");
			break;
		case StepKind.PullTab:
			enumerable = new Node3D[1] { base.Ctx.Method641_b("PullTab") };
			break;
		default:
			enumerable = Enumerable.Empty<Node3D>();
			break;
		}
		foreach (Node3D item in enumerable)
		{
			if (item != null)
			{
				field2541_A.Add(item);
				field2540_A.Add((item is MeshInstance3D) ? base.Ctx.Method643_A(item) : item.GlobalPosition);
			}
		}
		if (field2540_A.Count == 0)
		{
			Aabb aabb = Type260_u.Method1930_C(base.Ctx.Scene.DeviceHolder);
			for (int num = 0; num < 4; num++)
			{
				field2540_A.Add(new Vector3(aabb.Position.X + aabb.Size.X * base.Ctx.Rng.Method10157_A(0.2f, 0.8f), aabb.End.Y, aabb.Position.Z + aabb.Size.Z * base.Ctx.Rng.Method10157_A(0.2f, 0.8f)));
			}
		}
	}

	private void Method2385_C()
	{
		field2546_A = 0f;
		field2545_B = 0;
		field2553_a = false;
		float num = Mathf.Min(0.34f, Method5662_B(0.17f));
		field2547_a = base.Ctx.Rng.Method10157_A(0.42f, 0.94f - num);
		field2548_B = field2547_a + num;
		field2549_b = Method5663_b(0.52f) * (1f + 0.12f * (float)field2544_a);
		field2538_A.field2030_A = field2547_a;
		field2538_A.field2031_a = field2548_B;
		float num2 = num * 0.34f;
		field2538_A.field2032_B = (field2547_a + field2548_B) * 0.5f - num2 * 0.5f;
		field2538_A.field2033_b = field2538_A.field2032_B + num2;
		field2538_A.Value = 0f;
		field2539_A.Text = Type870_c.Method6859_A("Pengerjaan {0} dari {1}", field2544_a + 1, field2543_A);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Progres: {0}", Type1077_y.Method10146_B((float)field2544_a / (float)field2543_A)));
		base.Ctx.Method648_A();
		if (SpotNode is MeshInstance3D)
		{
			base.Ctx.Method647_A(SpotNode, true);
		}
		base.Ctx.Hands.Right.Method799_A(Spot + Vector3.Up * 0.012f);
		base.Ctx.Method658_A(Spot, 0.18f);
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (!field2553_a && !(field2550_C >= 0f) && P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed && !field2552_A)
			{
				Method2387_c();
			}
			else if (!inputEventMouseButton.Pressed && field2552_A)
			{
				Method2389_d();
			}
		}
	}

	private void Method2387_c()
	{
		field2552_A = true;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method799_A(Spot);
		right.Method802_A(0.002f);
		right.field901_C = 2.2f;
		if (field2554_A != null)
		{
			base.Ctx.Method664_A(field2554_A, -6f);
		}
		if (field2555_A != null)
		{
			field2555_A.Emitting = true;
		}
	}

	private void Method2388_D()
	{
		field2552_A = false;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method802_A(0f);
		right.field901_C = 1f;
		right.field902_c = 0f;
		right.Method799_A(Spot + Vector3.Up * 0.012f);
		if (field2554_A != null)
		{
			base.Ctx.Method666_c(field2554_A);
		}
		if (field2555_A != null)
		{
			field2555_A.Emitting = false;
		}
	}

	private void Method2389_d()
	{
		Method2388_D();
		if (field2546_A >= field2547_a && field2546_A <= field2548_B)
		{
			bool flag = field2546_A >= field2538_A.field2032_B && field2546_A <= field2538_A.field2033_b;
			float item = Mathf.Max(0.1f, (flag ? 1f : 0.82f) - 0.2f * (float)field2545_B);
			field2542_A.Add(item);
			field2538_A.Method1816_A();
			base.Ctx.Method656_A((!flag) ? Hit.Good : Hit.Perfect, Spot);
			base.Ctx.Method662_A(Spot, 8);
			Method2391_E();
		}
		else
		{
			Method2390_a((field2546_A < field2547_a) ? Type870_c.Method6861_a("lepas", "TERLALU CEPAT!") : Type870_c.Method6855_b("KELEWATAN!"));
		}
	}

	private void Method2390_a(string P_0)
	{
		field2545_B++;
		base.Ctx.Method656_A(Hit.Miss, Spot, P_0);
		Type1419_p.Method14090_a(field2538_A, 8f, 0.25f);
		if (field2545_B >= 3)
		{
			field2542_A.Add(0.3f);
			Method2391_E();
		}
		else
		{
			field2546_A = 0f;
		}
	}

	private void Method2391_E()
	{
		field2544_a++;
		if (field2544_a < field2543_A)
		{
			Method2385_C();
			return;
		}
		field2553_a = true;
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Progres: {0}", "100%"));
		base.Ctx.Method648_A();
		Method2392_e();
		field2550_C = 0.75f;
	}

	private void Method2392_e()
	{
		Type256_U fault = base.Ctx.Fault;
		switch (base.Step.Kind)
		{
		case StepKind.Screws:
		{
			if (!base.Step.Closing)
			{
				foreach (Node3D item in fault.Method1874_C(base.Step))
				{
					base.Ctx.Method672_B(item, 0.45f + base.Ctx.Rng.Method10157_A(0f, 0.25f));
				}
				Node3D node3D2 = fault.Method1870_B(base.Step);
				if (node3D2 != null && node3D2.Visible)
				{
					base.Ctx.Method672_B(node3D2, 0.6f);
				}
				return;
			}
			Node3D node3D3 = fault.Method1870_B(base.Step);
			if (node3D3 != null)
			{
				base.Ctx.Method675_b(node3D3, 0.3f);
			}
			foreach (Node3D item2 in fault.Method1874_C(base.Step))
			{
				base.Ctx.Method675_b(item2, 0.35f + base.Ctx.Rng.Method10157_A(0f, 0.25f));
			}
			base.Ctx.Method663_A("screw_done");
			return;
		}
		case StepKind.Pry:
		{
			Node3D node3D6 = base.Ctx.Method641_b("BackCover");
			if (node3D6 != null)
			{
				base.Ctx.Method663_A("pry_click");
				fault.Method1898_c();
				base.Ctx.Fx.Method713_A(node3D6, fault.Method1895_b(), 0.55f);
				return;
			}
			break;
		}
		case StepKind.Seal:
		{
			Node3D node3D4 = base.Ctx.Method641_b("BackCover");
			if (node3D4 == null)
			{
				break;
			}
			Node3D node3D5 = base.Ctx.Method641_b("Shield");
			if (node3D5 != null && base.Ctx.Method674_C(node3D5) != null)
			{
				base.Ctx.Method675_b(node3D5, 0.25f);
			}
			foreach (Node3D item3 in base.Ctx.Method642_C("Screw"))
			{
				if (base.Ctx.Method674_C(item3) != null)
				{
					base.Ctx.Method675_b(item3, 0.3f);
				}
			}
			base.Ctx.Fx.Method713_A(node3D4, fault.Method1896_C(), 0.55f);
			base.Ctx.Method663_A("part_snap");
			return;
		}
		case StepKind.PullTab:
		{
			Node3D node3D = base.Ctx.Method641_b("Battery_Swollen");
			if (node3D != null)
			{
				base.Ctx.Method663_A("tab_release");
				base.Ctx.Method671_a(node3D, 0.6f);
				fault.Method1881_D(base.Step);
				return;
			}
			break;
		}
		case StepKind.Solder:
			fault.Method1881_D(base.Step);
			base.Ctx.Method663_A("solder_done");
			base.Ctx.Method661_A(Spot);
			return;
		}
		fault.Method1881_D(base.Step);
		if (base.Step.Kind == StepKind.Screws)
		{
			base.Ctx.Method663_A("screw_done");
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		if (field2550_C >= 0f)
		{
			field2550_C -= num;
			if (field2550_C < 0f)
			{
				base.Ctx.Fault.Method1881_D(base.Step);
				Method5656_A((field2542_A.Count == 0) ? 0.6f : field2542_A.Average());
			}
		}
		else
		{
			if (!field2552_A)
			{
				return;
			}
			field2546_A += field2549_b * num;
			field2538_A.Value = field2546_A;
			Type86_g right = base.Ctx.Hands.Right;
			if (base.Step.Kind == StepKind.Screws)
			{
				right.field902_c += num * 14f * (float)(base.Step.Closing ? 1 : (-1));
			}
			if (field2555_A != null)
			{
				field2555_A.GlobalPosition = right.Tip;
			}
			field2551_c -= num;
			if (field2551_c <= 0f)
			{
				field2551_c = 0.22f;
				switch (base.Step.Kind)
				{
				case StepKind.Screws:
					base.Ctx.Method663_A("screw_turn", -8f);
					break;
				case StepKind.Clean:
					base.Ctx.Method662_A(right.Tip, 5);
					break;
				case StepKind.Quiz:
				case StepKind.Probe:
				case StepKind.Scope:
					base.Ctx.Method659_A(right.Tip, 3);
					base.Ctx.Method663_A("probe_touch", -10f);
					break;
				}
			}
			if (field2546_A >= 1f)
			{
				Method2388_D();
				Method2390_a(Type870_c.Method6855_b("KELEWATAN!"));
				field2538_A.Value = field2546_A;
			}
			else if (!base.Ctx.MouseDown)
			{
				Method2389_d();
			}
		}
	}

	public override void Virtual_a()
	{
		if (field2554_A != null)
		{
			base.Ctx.Method666_c(field2554_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(Type330_A.field2556_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2557_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2558_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2559_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type330_A.field2560_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2561_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2562_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2563_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type330_A.field2564_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2565_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type330_A.field2566_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type330_A.field2567_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type330_A.field2556_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2557_a && P_1.Count == 0)
		{
			Method2382_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2558_B && P_1.Count == 0)
		{
			Method2385_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2559_b && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2560_C && P_1.Count == 0)
		{
			Method2387_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2561_c && P_1.Count == 0)
		{
			Method2388_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2562_D && P_1.Count == 0)
		{
			Method2389_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2563_d && P_1.Count == 1)
		{
			Method2390_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2564_E && P_1.Count == 0)
		{
			Method2391_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2565_e && P_1.Count == 0)
		{
			Method2392_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2566_F && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type330_A.field2567_f && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type330_A.field2556_A)
		{
			return true;
		}
		if (method == Type330_A.field2557_a)
		{
			return true;
		}
		if (method == Type330_A.field2558_B)
		{
			return true;
		}
		if (method == Type330_A.field2559_b)
		{
			return true;
		}
		if (method == Type330_A.field2560_C)
		{
			return true;
		}
		if (method == Type330_A.field2561_c)
		{
			return true;
		}
		if (method == Type330_A.field2562_D)
		{
			return true;
		}
		if (method == Type330_A.field2563_d)
		{
			return true;
		}
		if (method == Type330_A.field2564_E)
		{
			return true;
		}
		if (method == Type330_A.field2565_e)
		{
			return true;
		}
		if (method == Type330_A.field2566_F)
		{
			return true;
		}
		if (method == Type330_A.field2567_f)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type331_a.field2575_d)
		{
			field2538_A = VariantUtils.ConvertTo<Type247_S>(in value);
			return true;
		}
		if (name == Type331_a.field2576_E)
		{
			field2539_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type331_a.field2577_e)
		{
			field2543_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type331_a.field2578_F)
		{
			field2544_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type331_a.field2579_f)
		{
			field2545_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type331_a.field2580_G)
		{
			field2546_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type331_a.field2581_g)
		{
			field2547_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type331_a.field2582_H)
		{
			field2548_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type331_a.field2583_h)
		{
			field2549_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type331_a.field2584_I)
		{
			field2550_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type331_a.field2585_i)
		{
			field2551_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type331_a.field2586_J)
		{
			field2552_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type331_a.field2587_j)
		{
			field2553_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type331_a.field2588_K)
		{
			field2554_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type331_a.field2589_k)
		{
			field2555_A = VariantUtils.ConvertTo<CpuParticles3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type331_a.field2568_A)
		{
			from = Value01;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type331_a.field2569_a)
		{
			from = ZoneFrom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type331_a.field2570_B)
		{
			from = ZoneTo;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type331_a.field2571_b)
		{
			value = VariantUtils.CreateFrom<int>(Round);
			return true;
		}
		if (name == Type331_a.field2572_C)
		{
			value = VariantUtils.CreateFrom<bool>(Holding);
			return true;
		}
		if (name == Type331_a.field2573_c)
		{
			value = VariantUtils.CreateFrom<Vector3>(Spot);
			return true;
		}
		if (name == Type331_a.field2574_D)
		{
			value = VariantUtils.CreateFrom<Node3D>(SpotNode);
			return true;
		}
		if (name == Type331_a.field2575_d)
		{
			value = VariantUtils.CreateFrom(in field2538_A);
			return true;
		}
		if (name == Type331_a.field2576_E)
		{
			value = VariantUtils.CreateFrom(in field2539_A);
			return true;
		}
		if (name == Type331_a.field2577_e)
		{
			value = VariantUtils.CreateFrom(in field2543_A);
			return true;
		}
		if (name == Type331_a.field2578_F)
		{
			value = VariantUtils.CreateFrom(in field2544_a);
			return true;
		}
		if (name == Type331_a.field2579_f)
		{
			value = VariantUtils.CreateFrom(in field2545_B);
			return true;
		}
		if (name == Type331_a.field2580_G)
		{
			value = VariantUtils.CreateFrom(in field2546_A);
			return true;
		}
		if (name == Type331_a.field2581_g)
		{
			value = VariantUtils.CreateFrom(in field2547_a);
			return true;
		}
		if (name == Type331_a.field2582_H)
		{
			value = VariantUtils.CreateFrom(in field2548_B);
			return true;
		}
		if (name == Type331_a.field2583_h)
		{
			value = VariantUtils.CreateFrom(in field2549_b);
			return true;
		}
		if (name == Type331_a.field2584_I)
		{
			value = VariantUtils.CreateFrom(in field2550_C);
			return true;
		}
		if (name == Type331_a.field2585_i)
		{
			value = VariantUtils.CreateFrom(in field2551_c);
			return true;
		}
		if (name == Type331_a.field2586_J)
		{
			value = VariantUtils.CreateFrom(in field2552_A);
			return true;
		}
		if (name == Type331_a.field2587_j)
		{
			value = VariantUtils.CreateFrom(in field2553_a);
			return true;
		}
		if (name == Type331_a.field2588_K)
		{
			value = VariantUtils.CreateFrom(in field2554_A);
			return true;
		}
		if (name == Type331_a.field2589_k)
		{
			value = VariantUtils.CreateFrom(in field2555_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type331_a.field2575_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type331_a.field2576_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type331_a.field2577_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type331_a.field2578_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type331_a.field2579_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2580_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2581_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2582_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2583_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2584_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2585_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type331_a.field2586_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type331_a.field2587_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type331_a.field2588_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type331_a.field2589_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2568_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2569_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type331_a.field2570_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type331_a.field2571_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type331_a.field2572_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type331_a.field2573_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type331_a.field2574_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type331_a.field2575_d, Variant.From(in field2538_A));
		P_0.AddProperty(Type331_a.field2576_E, Variant.From(in field2539_A));
		P_0.AddProperty(Type331_a.field2577_e, Variant.From(in field2543_A));
		P_0.AddProperty(Type331_a.field2578_F, Variant.From(in field2544_a));
		P_0.AddProperty(Type331_a.field2579_f, Variant.From(in field2545_B));
		P_0.AddProperty(Type331_a.field2580_G, Variant.From(in field2546_A));
		P_0.AddProperty(Type331_a.field2581_g, Variant.From(in field2547_a));
		P_0.AddProperty(Type331_a.field2582_H, Variant.From(in field2548_B));
		P_0.AddProperty(Type331_a.field2583_h, Variant.From(in field2549_b));
		P_0.AddProperty(Type331_a.field2584_I, Variant.From(in field2550_C));
		P_0.AddProperty(Type331_a.field2585_i, Variant.From(in field2551_c));
		P_0.AddProperty(Type331_a.field2586_J, Variant.From(in field2552_A));
		P_0.AddProperty(Type331_a.field2587_j, Variant.From(in field2553_a));
		P_0.AddProperty(Type331_a.field2588_K, Variant.From(in field2554_A));
		P_0.AddProperty(Type331_a.field2589_k, Variant.From(in field2555_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type331_a.field2575_d, out var value))
		{
			field2538_A = value.As<Type247_S>();
		}
		if (P_0.TryGetProperty(Type331_a.field2576_E, out var value2))
		{
			field2539_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type331_a.field2577_e, out var value3))
		{
			field2543_A = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type331_a.field2578_F, out var value4))
		{
			field2544_a = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type331_a.field2579_f, out var value5))
		{
			field2545_B = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type331_a.field2580_G, out var value6))
		{
			field2546_A = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type331_a.field2581_g, out var value7))
		{
			field2547_a = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type331_a.field2582_H, out var value8))
		{
			field2548_B = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type331_a.field2583_h, out var value9))
		{
			field2549_b = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type331_a.field2584_I, out var value10))
		{
			field2550_C = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type331_a.field2585_i, out var value11))
		{
			field2551_c = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type331_a.field2586_J, out var value12))
		{
			field2552_A = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type331_a.field2587_j, out var value13))
		{
			field2553_a = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type331_a.field2588_K, out var value14))
		{
			field2554_A = value14.As<string>();
		}
		if (P_0.TryGetProperty(Type331_a.field2589_k, out var value15))
		{
			field2555_A = value15.As<CpuParticles3D>();
		}
	}

	[CompilerGenerated]
	private Node3D Method2404_A(int P_0)
	{
		return base.Ctx.Fault.Method1864_b("Pad", P_0);
	}
}
