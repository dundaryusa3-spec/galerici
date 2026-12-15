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
using Recovered_c;
using ServisJaya;

namespace Recovered_g;

[Type730_o(StepKind.Solder)]
[ScriptPath("res://src/Bench/Games/SolderGame.cs")]
public class SolderGame : MiniGame
{
	private enum Stage
	{
		Play,
		Finale
	}

	private sealed class Type652_a
	{
		public int field5696_A = -1;

		public Node3D field5697_A;

		public Vector3 field5698_A;

		public float field5699_A;

		public float field5700_a;

		public float field5701_B;

		public float field5702_b;

		public float field5703_C;

		public float field5704_c;

		public float field5705_D;

		public int field5706_a;

		public bool field5707_A;

		public bool field5708_a;

		public Node3D field5709_a;

		public MeshInstance3D field5710_A;

		public MeshInstance3D field5711_a;
	}

	public class Type653_B : Type733_A
	{
		public static readonly StringName field5712_A = "HeatOf";

		public static readonly StringName field5713_a = "BandFrom";

		public static readonly StringName field5714_B = "BandTo";

		public static readonly StringName field5715_b = "CoreFrom";

		public static readonly StringName field5716_C = "CoreTo";

		public static readonly StringName field5717_c = "IsDone";

		public static readonly StringName field5718_D = "FailsOf";

		public static readonly StringName field5719_d = "CooldownOf";

		public static readonly StringName field5720_E = "JointPoint";

		public static readonly StringName field5721_e = "Begin";

		public static readonly StringName field5722_F = "CollectJoints";

		public static readonly StringName field5723_f = "BuildWorld";

		public static readonly StringName field5724_G = "BuildHud";

		public static readonly StringName field5725_g = "HintOffset";

		public static readonly StringName field5726_H = "ClusterCentre";

		public static readonly StringName field5727_h = "JointUnderMouse";

		public static readonly StringName field5728_I = "Nearest";

		public static readonly StringName field5729_i = "OnInput";

		public static readonly StringName field5730_J = "TryHeat";

		public static readonly StringName field5731_j = "TakeTin";

		public static readonly StringName field5732_K = "StopHeating";

		public static readonly StringName field5733_k = "OnToolChanged";

		public static readonly StringName field5734_L = "Curve";

		public static readonly StringName field5735_l = "NeedlePace";

		public static readonly StringName field5736_M = "BandWidth";

		public static readonly StringName field5737_m = "Tick";

		public static readonly StringName field5738_N = "TickHeating";

		public static readonly StringName field5739_n = "UpdateStatus";

		public static readonly StringName field5740_O = "BeginFinale";

		public static readonly StringName field5741_o = "TickFinale";

		public static readonly StringName field5742_P = "WireIdle";

		public static readonly StringName field5743_p = "WireJoint";

		public static readonly StringName field5744_Q = "UpdateHands";

		public static readonly StringName field5745_q = "UpdateFx";

		public static readonly StringName field5746_R = "UpdateBar";

		public static readonly StringName field5747_r = "PlaceBar";

		public static readonly StringName field5748_S = "ApplyZoom";

		public static readonly StringName field5749_s = "KeepJointsClear";

		public static readonly StringName field5750_T = "_Process";

		public static readonly StringName field5751_t = "End";
	}

	public class Type654_b : Type734_a
	{
		public static readonly StringName field5752_A = "JointCount";

		public static readonly StringName field5753_a = "JointsDone";

		public static readonly StringName field5754_B = "Current";

		public static readonly StringName field5755_b = "Heating";

		public static readonly StringName field5756_C = "Closing";

		public static readonly StringName field5757_c = "FailedAttempts";

		public static readonly StringName field5758_D = "LastReleaseHeat";

		public static readonly StringName field5759_d = "Iron";

		public static readonly StringName field5760_E = "Wire";

		public static readonly StringName field5761_e = "HintArrow";

		public static readonly StringName field5762_F = "TinAlreadyTaken";

		public static readonly StringName field5763_f = "NeedsPartUpFront";

		public static readonly StringName field5764_G = "BarRect";

		public static readonly StringName field5765_g = "BarAbove";

		public static readonly StringName field5766_H = "IronBody";

		public static readonly StringName field5767_h = "_stage";

		public static readonly StringName field5768_I = "_ready";

		public static readonly StringName field5769_i = "_hinted";

		public static readonly StringName field5770_J = "_current";

		public static readonly StringName field5771_j = "_hover";

		public static readonly StringName field5772_K = "_done";

		public static readonly StringName field5773_k = "_shownJoint";

		public static readonly StringName field5774_L = "_wireJoint";

		public static readonly StringName field5775_l = "_finT";

		public static readonly StringName field5776_M = "_final";

		public static readonly StringName field5777_m = "_zoom";

		public static readonly StringName field5778_N = "_baseFov";

		public static readonly StringName field5779_n = "_markerRadius";

		public static readonly StringName field5780_O = "_followHeight";

		public static readonly StringName field5781_o = "_shownAlpha";

		public static readonly StringName field5782_P = "_idle";

		public static readonly StringName field5783_p = "_slipHint";

		public static readonly StringName field5784_Q = "_smokeGap";

		public static readonly StringName field5785_q = "_pressAt";

		public static readonly StringName field5786_R = "_bar";

		public static readonly StringName field5787_r = "_hint";

		public static readonly StringName field5788_S = "_smoke";

		public static readonly StringName field5789_s = "_glow";

		public static readonly StringName field5790_T = "_tipGlow";

		public static readonly StringName field5791_t = "_hintLeft";

		public static readonly StringName field5792_U = "_barAbove";

		public static readonly StringName field5793_u = "_fovMul";

		public static readonly StringName field5794_V = "_pan";
	}

	public class Type655_C : Type735_B
	{
	}

	private const float field5644_A = 0.2f;

	private const float field5645_a = 0.4f;

	private const float field5646_B = 0.26f;

	private const float field5647_b = 0.15f;

	private const float field5648_C = 0.8f;

	private const float field5649_c = 0.14f;

	private const float field5650_D = 0.06f;

	private const float field5651_d = 1.1f;

	private const int field5652_A = 3;

	private const float field5653_E = 0.05f;

	private const float field5654_e = 0.72f;

	private static readonly Color field5655_A = new Color("#E9EDF3");

	private static readonly Color field5656_a = new Color("#2B1E17");

	private static readonly Color field5657_B = new Color("#FF8A3C");

	[CompilerGenerated]
	private float field5658_F;

	private readonly List<Type652_a> field5659_A = new List<Type652_a>();

	private Stage field5660_A;

	private bool field5661_A;

	private bool field5662_a;

	private int field5663_a = -1;

	private int field5664_B = -1;

	private int field5665_b;

	private int field5666_C = -1;

	private int field5667_c = -1;

	private float field5668_f;

	private float field5669_G = 0.6f;

	private float field5670_g;

	private float field5671_H = 38f;

	private float field5672_h = 0.005f;

	private float field5673_I = 0.02f;

	private float field5674_i;

	private float field5675_J;

	private float field5676_j;

	private float field5677_K;

	private Vector2 field5678_A;

	private Type657_M field5679_A;

	private Type493_f field5680_A;

	private CpuParticles3D field5681_A;

	private OmniLight3D field5682_A;

	private MeshInstance3D field5683_A;

	private const float field5684_k = 62f;

	private bool field5685_B;

	private static readonly ConditionalWeakTable<Type863_A, HashSet<int>> field5686_A = new ConditionalWeakTable<Type863_A, HashSet<int>>();

	private const float field5687_L = 86f;

	private const float field5688_l = 48f;

	private bool field5689_b;

	private const float field5690_M = 1.35f;

	private float field5691_m = 0.72f;

	private Vector3 field5692_A;

	public int JointCount => field5659_A.Count;

	public int JointsDone => field5665_b;

	public int Current => field5663_a;

	public bool Heating => field5663_a >= 0;

	public bool Closing => field5660_A == Stage.Finale;

	public int FailedAttempts => field5659_A.Sum((Type652_a P_0) => P_0.field5706_a);

	public float LastReleaseHeat
	{
		[CompilerGenerated]
		get
		{
			return field5658_F;
		}
		[CompilerGenerated]
		private set
		{
			field5658_F = value;
		}
	}

	private Type86_g Iron => base.Ctx.Hands.Right;

	private Type86_g Wire => base.Ctx.Hands.Left;

	private static string HintText => Type870_c.Method6855_b("Tempel ujung solder di sini");

	private Type493_f.Arrow HintArrow
	{
		get
		{
			if (!field5685_B)
			{
				return Type493_f.Arrow.Left;
			}
			return Type493_f.Arrow.Right;
		}
	}

	private bool TinAlreadyTaken => Method4803_A(base.Ctx?.Ticket, base.StepIndex);

	public override bool NeedsPartUpFront => !TinAlreadyTaken;

	public Rect2 BarRect
	{
		get
		{
			if (field5679_A == null || !GodotObject.IsInstanceValid(field5679_A) || !field5679_A.Visible)
			{
				return default(Rect2);
			}
			return new Rect2(field5679_A.Position, field5679_A.Size + new Vector2(0f, 48f));
		}
	}

	public bool BarAbove => field5689_b;

	public Vector3 IronBody
	{
		get
		{
			if (Iron.Tool == null || !GodotObject.IsInstanceValid(Iron.Tool))
			{
				return Iron.Tip;
			}
			return Type260_u.Method1930_C(Iron.Tool).GetCenter();
		}
	}

	public static float JointClearance
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return 34f;
			}
			return 58f;
		}
	}

	public float Method4773_A(int P_0)
	{
		return Method4788_e(P_0)?.field5699_A ?? 0f;
	}

	public float Method4774_a(int P_0)
	{
		return Method4788_e(P_0)?.field5700_a ?? 0f;
	}

	public float Method4775_B(int P_0)
	{
		return Method4788_e(P_0)?.field5701_B ?? 0f;
	}

	public float Method4776_b(int P_0)
	{
		return Method4788_e(P_0)?.field5702_b ?? 0f;
	}

	public float Method4777_C(int P_0)
	{
		return Method4788_e(P_0)?.field5703_C ?? 0f;
	}

	public bool Method4778_c(int P_0)
	{
		return Method4788_e(P_0)?.field5707_A ?? false;
	}

	public int Method4779_D(int P_0)
	{
		return Method4788_e(P_0)?.field5706_a ?? 0;
	}

	public float Method4780_d(int P_0)
	{
		return Method4788_e(P_0)?.field5704_c ?? 0f;
	}

	public Vector3 Method4781_E(int P_0)
	{
		return Method4788_e(P_0)?.field5698_A ?? Vector3.Zero;
	}

	private Type652_a Method4788_e(int P_0)
	{
		if (P_0 < 0 || P_0 >= field5659_A.Count)
		{
			return null;
		}
		return field5659_A[P_0];
	}

	public override void Virtual_A()
	{
		if (TinAlreadyTaken)
		{
			field7028_b = true;
		}
		Method4790_b();
		if (field5659_A.Count == 0)
		{
			Method5656_A(0.8f);
			return;
		}
		Method4791_C();
		Method4792_c();
		if (base.ToolLock > 0)
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Station digital menahan suhu: jarum melambat sendiri di tengah zona {0}. Angkat solder saat itu.", BenchHud.Method874_A(Type870_c.Method6855_b("MELELEH"), Type1419_p.field13945_F)));
		}
		Method5670_C();
		field5671_H = base.Ctx.Camera?.Fov ?? 38f;
		base.Ctx.Method658_A(Method4796_d(), 0.8f);
		Iron.Method800_a(field5673_I);
		Wire.Method769_A("tool_solder_wire", true);
		Wire.field900_b = 0.11f;
		Wire.Method799_A(Method4824_F(Method4825_H()));
		base.Ctx.Method664_A("solder_sizzle_loop", -60f);
		field5661_A = true;
		Method4821_G();
	}

	private void Method4790_b()
	{
		Type256_U fault = base.Ctx.Fault;
		foreach (int item in fault.Method1862_C("Pad"))
		{
			Node3D node3D = fault.Method1863_B("Pad", item);
			if (node3D != null)
			{
				Node3D node3D2 = fault.Method1864_b("Pad", item);
				fault.Method1894_A(item, false);
				Node3D node3D3 = ((node3D2 != null && node3D2 != node3D) ? node3D2 : node3D);
				field5659_A.Add(new Type652_a
				{
					field5696_A = item,
					field5697_A = ((node3D2 != node3D) ? node3D2 : null),
					field5698_A = base.Ctx.Method643_A(node3D3)
				});
			}
		}
		if (field5659_A.Count == 0 && base.Ctx.Method642_C("Pad").Count == 0)
		{
			Aabb aabb = Type260_u.Method1930_C(base.Ctx.Scene.DeviceHolder);
			int num = Mathf.Clamp((base.Step.Count > 0) ? base.Step.Count : 2, 1, 4);
			for (int i = 0; i < num; i++)
			{
				field5659_A.Add(new Type652_a
				{
					field5698_A = new Vector3(aabb.Position.X + aabb.Size.X * (0.3f + 0.4f * (float)i / (float)Mathf.Max(1, num - 1)), aabb.End.Y, aabb.Position.Z + aabb.Size.Z * base.Ctx.Rng.Method10157_A(0.35f, 0.65f))
				});
			}
		}
		List<Type652_a> collection = (from P_0 in field5659_A
			orderby Mathf.RoundToInt(base.Ctx.Method628_a(P_0.field5698_A).X / 0.006f), base.Ctx.Method628_a(P_0.field5698_A).Z
			select P_0).ToList();
		field5659_A.Clear();
		field5659_A.AddRange(collection);
		float num2 = Method4812_a(base.Prop1006_L);
		foreach (Type652_a item2 in field5659_A)
		{
			float num3 = base.Ctx.Rng.Method10157_A(0.58f, 0.7f);
			item2.field5700_a = num3 - num2 * 0.5f;
			item2.field5701_B = Mathf.Min(0.9f, num3 + num2 * 0.5f);
			float num4 = (item2.field5700_a + item2.field5701_B) * 0.5f;
			float num5 = (item2.field5701_B - item2.field5700_a) * 0.5f * 0.4f;
			item2.field5702_b = num4 - num5;
			item2.field5703_C = num4 + num5;
		}
		if (field5659_A.Count <= 0)
		{
			return;
		}
		float num6 = 1f;
		for (int num7 = 0; num7 < field5659_A.Count; num7++)
		{
			for (int num8 = num7 + 1; num8 < field5659_A.Count; num8++)
			{
				num6 = Mathf.Min(num6, field5659_A[num7].field5698_A.DistanceTo(field5659_A[num8].field5698_A));
			}
		}
		field5672_h = Mathf.Clamp(num6 * 0.44f, 0.0032f, 0.0052f);
		field5673_I = Mathf.Max(0.006f, base.Ctx.Method628_a(field5659_A[0].field5698_A).Y + 0.0045f);
	}

	private void Method4791_C()
	{
		foreach (Type652_a item in field5659_A)
		{
			item.field5709_a = base.Ctx.Method650_A(item.field5698_A + Vector3.Up * 0.0004f, field5672_h);
			if (item.field5697_A != null)
			{
				base.Ctx.Method647_A(item.field5697_A, true);
			}
		}
		field5681_A = base.Ctx.Fx.Method707_A(field5659_A[0].field5698_A);
		field5681_A.Amount = 10;
		field5681_A.Emitting = false;
		field5682_A = new OmniLight3D
		{
			Name = "IronGlow",
			LightColor = field5657_B,
			LightEnergy = 0f,
			OmniRange = 0.06f,
			OmniAttenuation = 1f,
			ShadowEnabled = false,
			Visible = false
		};
		AddChild(field5682_A, forceReadableName: false, InternalMode.Disabled);
		field5683_A = base.Ctx.Method651_A(field5659_A[0].field5698_A, 0.0011f, field5657_B, false, true);
		field5683_A.Visible = false;
	}

	private void Method4792_c()
	{
		field5679_A = new Type657_M
		{
			Visible = false
		};
		base.Ctx.Hud.World.AddChild(field5679_A, forceReadableName: false, InternalMode.Disabled);
		field5680_A = new Type493_f();
		base.Ctx.Hud.Method900_A(field5680_A, () => Method4781_E(Mathf.Max(0, Method4799_A(true))), Method4795_D);
		field5680_A.Method3680_A(HintText, HintArrow);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tahan sampai timah {0}, lalu angkat. Terlalu lama bisa bikin jalur PCB {1}!", BenchHud.Method874_A(Type870_c.Method6855_b("MELELEH"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("gosong"), Type1419_p.field13947_G)));
	}

	private Vector2 Method4795_D()
	{
		Vector2 vector = base.Ctx.Method638_B(Method4781_E(Mathf.Max(0, Method4799_A(true))));
		float num = Mathf.Max(field5680_A.Size.X, 200f);
		(float Left, float Right) tuple = base.Ctx.Hud.Method902_A(vector.Y - 30f, vector.Y + 30f);
		float item = tuple.Left;
		float item2 = tuple.Right;
		bool flag = !(vector.X + 62f + num <= item2 - (field5685_B ? 32f : 8f)) && vector.X - 62f - num >= item + 8f;
		if (flag != field5685_B)
		{
			field5685_B = flag;
			if (field5680_A.Shown)
			{
				field5680_A.Method3680_A(HintText, HintArrow);
			}
		}
		return new Vector2((flag ? (-1f) : 1f) * (62f + num * 0.5f), 0f);
	}

	private Vector3 Method4796_d()
	{
		Vector3 zero = Vector3.Zero;
		foreach (Type652_a item in field5659_A)
		{
			zero += item.field5698_A;
		}
		return zero / Mathf.Max(1, field5659_A.Count);
	}

	private float Method4797_A(Type652_a P_0)
	{
		return Mathf.Max(42f, 0.0085f * base.Ctx.Method640_C(P_0.field5698_A)) * Mathf.Min(base.Prop1006_L, 1.5f);
	}

	private int Method4798_E()
	{
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < field5659_A.Count; i++)
		{
			Type652_a type652_a = field5659_A[i];
			if (!type652_a.field5707_A)
			{
				float num2 = base.Ctx.Method639_b(type652_a.field5698_A);
				if (num2 <= Method4797_A(type652_a) && num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	private int Method4799_A(bool P_0)
	{
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < field5659_A.Count; i++)
		{
			if (!P_0 || !field5659_A[i].field5707_A)
			{
				float num2 = base.Ctx.Method639_b(field5659_A[i].field5698_A);
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (field5660_A == Stage.Play && field5661_A && P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed)
		{
			Method4801_e();
		}
	}

	private void Method4801_e()
	{
		if (field5663_a >= 0)
		{
			return;
		}
		int num = Method4798_E();
		if (num < 0)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Tempelkan ke titik yang berkedip"), Type1419_p.field13950_h, base.Ctx.Method636_A(field5673_I), 26);
			base.Ctx.Method663_A("ui_error", -12f);
			return;
		}
		Type652_a type652_a = field5659_A[num];
		if (type652_a.field5704_c > 0f)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Masih terlalu panas!"), Type1419_p.field13950_h, type652_a.field5698_A, 28);
			base.Ctx.Method663_A("ui_error", -10f);
			Type1419_p.Method14090_a(field5679_A, 6f, 0.2f);
			return;
		}
		Method4805_F();
		Method4821_G();
		field5663_a = num;
		field5678_A = base.Ctx.MouseScreen;
		field5662_a = true;
		field5680_A.Method3681_A();
		Iron.field900_b = 0.035f;
		Iron.Method799_A(type652_a.field5698_A);
		Iron.Method802_A(0.0006f);
		base.Ctx.Method663_A("probe_touch", -12f, 0.8f);
		if (type652_a.field5710_A == null)
		{
			type652_a.field5710_A = base.Ctx.Method651_A(type652_a.field5698_A + Vector3.Up * 0.0003f, 0.001f, field5655_A, false);
			type652_a.field5710_A.Visible = false;
		}
	}

	public static bool Method4803_A(Type863_A P_0, int P_1)
	{
		if (P_0 != null && field5686_A.TryGetValue(P_0, out var value))
		{
			return value.Contains(P_1);
		}
		return false;
	}

	private void Method4805_F()
	{
		if (!field7028_b && base.Ctx.Ticket != null && Method5658_b())
		{
			field5686_A.GetOrCreateValue(base.Ctx.Ticket).Add(base.StepIndex);
		}
	}

	private void Method4806_f()
	{
		field5663_a = -1;
		Iron.field900_b = 0.065f;
		Iron.field901_C = 1f;
		Iron.Method802_A(0f);
		Iron.Method800_a(field5673_I);
	}

	public override void Virtual_A(string P_0)
	{
		if (!field5661_A)
		{
			return;
		}
		if (P_0 != base.Step.Tool)
		{
			if (field5663_a >= 0)
			{
				Method4806_f();
			}
		}
		else if (field5663_a < 0 && field5660_A == Stage.Play)
		{
			Iron.Method800_a(field5673_I);
		}
	}

	private float Method4808_a(Type652_a P_0)
	{
		return Method4810_A(P_0.field5699_A, P_0.field5700_a, P_0.field5702_b, Method5667_C(0.26f), Method5663_b(0.26f), base.ToolLock) * (1f + 0.15f * (float)field5665_b) * Method4809_A(P_0.field5699_A);
	}

	private static float Method4809_A(float P_0)
	{
		return 0.55f + 1.5f * P_0 * P_0;
	}

	private static float Method4810_A(float P_0, float P_1, float P_2, float P_3, float P_4, int P_5)
	{
		if (!(P_0 < ((P_5 > 0) ? P_2 : P_1)))
		{
			return P_4 * MiniGame.Method5669_A(P_5);
		}
		return P_3;
	}

	public static float Method4811_A(Type1218_G P_0, int P_1)
	{
		float num = P_0.Method12183_b("solder", P_1);
		float b = P_0.Method12183_b("solder", 1);
		float num2 = Method4812_a(num);
		float num3 = 0.64f - num2 * 0.5f;
		float num4 = 0.64f - num2 * 0.5f * 0.4f;
		float num5 = 0.26f / Mathf.Sqrt(Mathf.Max(0.2f, b)) * Type1218_G.Method12186_C("solder", P_1);
		float num6 = 0.26f / Mathf.Sqrt(Mathf.Max(0.2f, num));
		int num7 = P_0.Method12188_c("solder", P_1);
		float num8 = 0f;
		float num9 = 0f;
		while (num8 < num4 && num9 < 30f)
		{
			num8 += Method4810_A(num8, num3, num4, num5, num6, num7) * Method4809_A(num8) * 0.01f;
			num9 += 0.01f;
		}
		return num9;
	}

	public static float Method4812_a(float P_0)
	{
		return Mathf.Min(0.36f, 0.2f * P_0);
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		if (!field5661_A)
		{
			return;
		}
		Method4833_A(false);
		if (field5660_A == Stage.Finale)
		{
			Method4823_b(num);
			return;
		}
		Method4835_d(num);
		for (int i = 0; i < field5659_A.Count; i++)
		{
			Type652_a type652_a = field5659_A[i];
			if (type652_a.field5704_c > 0f)
			{
				type652_a.field5704_c = Mathf.Max(0f, type652_a.field5704_c - num);
				if (type652_a.field5704_c <= 0f && !type652_a.field5707_A)
				{
					Method4817_C(type652_a);
				}
			}
			if (i != field5663_a && type652_a.field5699_A > 0f)
			{
				type652_a.field5699_A = Mathf.Max(0f, type652_a.field5699_A - 0.8f * num);
			}
		}
		if (field5663_a >= 0)
		{
			Method4814_B(num);
		}
		else
		{
			field5664_B = Method4798_E();
			field5675_J += num;
			if (field5664_B >= 0)
			{
				field5680_A.Method3681_A();
			}
			else if ((!field5662_a || field5675_J > 7f) && !field5680_A.Shown)
			{
				field5680_A.Method3680_A(HintText, HintArrow);
			}
		}
		field5676_j -= num;
		Method4826_C(num);
		Method4827_c(num);
		Method4828_D(num);
	}

	private void Method4814_B(float P_0)
	{
		Type652_a type652_a = field5659_A[field5663_a];
		field5675_J = 0f;
		field5664_B = field5663_a;
		if (!base.Ctx.ToolOk)
		{
			Method4806_f();
		}
		else if (!base.Ctx.MouseDown)
		{
			Method4815_B(type652_a);
		}
		else if (base.Ctx.MouseScreen.DistanceTo(field5678_A) > Method4797_A(type652_a) * 1.25f)
		{
			if (type652_a.field5699_A >= 0.14f && field5676_j <= 0f)
			{
				base.Ctx.Method655_A(Type870_c.Method6855_b("Bergeser! Ulangi"), Type1419_p.field13950_h, type652_a.field5698_A, 28);
				base.Ctx.Method663_A("ui_cancel", -10f);
				field5676_j = 0.8f;
			}
			Method4806_f();
		}
		else
		{
			type652_a.field5699_A += Method4808_a(type652_a) * P_0;
			Iron.Method799_A(type652_a.field5698_A);
			if (type652_a.field5699_A >= Mathf.Min(1f, type652_a.field5701_B + 0.06f))
			{
				Method4816_b(type652_a);
			}
		}
	}

	private void Method4815_B(Type652_a P_0)
	{
		Method4806_f();
		if (P_0.field5699_A < 0.14f)
		{
			return;
		}
		LastReleaseHeat = P_0.field5699_A;
		if (P_0.field5699_A > P_0.field5701_B)
		{
			Method4816_b(P_0);
		}
		else if (P_0.field5699_A < P_0.field5700_a)
		{
			P_0.field5706_a++;
			base.Ctx.Method656_A(Hit.Miss, P_0.field5698_A, Type870_c.Method6855_b("SOLDER DINGIN!"));
			Type1419_p.Method14090_a(field5679_A, 8f, 0.25f);
			if (P_0.field5706_a >= 3)
			{
				Method4819_c(P_0);
				return;
			}
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Belum meleleh - tahan sampai jarum masuk zona {0}", BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
		}
		else
		{
			bool flag = P_0.field5699_A >= P_0.field5702_b && P_0.field5699_A <= P_0.field5703_C;
			P_0.field5705_D = Mathf.Max(0.1f, (flag ? 1f : 0.82f) - 0.2f * (float)P_0.field5706_a);
			Method4820_D(P_0);
			base.Ctx.Method656_A((!flag) ? Hit.Good : Hit.Perfect, P_0.field5698_A);
			base.Ctx.Method663_A("solder_done", -2f);
			base.Ctx.Method661_A(P_0.field5698_A + Vector3.Up * 0.001f, 7);
			base.Ctx.Method660_A(P_0.field5698_A + Vector3.Up * 0.0015f, new Color("#FFF6DE"), flag ? 0.03f : 0.02f);
			field5679_A.Method4876_A();
		}
	}

	private void Method4816_b(Type652_a P_0)
	{
		if (field5663_a >= 0)
		{
			Method4806_f();
		}
		P_0.field5706_a++;
		P_0.field5704_c = 1.1f;
		P_0.field5699_A = Mathf.Max(P_0.field5699_A, P_0.field5701_B + 0.04f);
		base.Ctx.Method656_A(Hit.Miss, P_0.field5698_A, Type870_c.Method6855_b("GOSONG!"));
		base.Ctx.Method663_A("solder_burn");
		base.Ctx.Method657_a(0.5f);
		base.Ctx.Method659_A(P_0.field5698_A, 9, field5657_B);
		base.Ctx.Fx.Method706_a(P_0.field5698_A, 12, new Color(0.26f, 0.24f, 0.24f, 0.55f));
		Type1419_p.Method14090_a(field5679_A, 12f, 0.35f);
		float num = field5672_h * (0.95f + 0.28f * (float)P_0.field5706_a);
		if (P_0.field5711_a == null)
		{
			P_0.field5711_a = base.Ctx.Method651_A(P_0.field5698_A - Vector3.Up * 0.0012f, num, field5656_a);
		}
		P_0.field5711_a.Scale = new Vector3(num, num * 0.3f, num);
		if (P_0.field5697_A != null)
		{
			base.Ctx.Method647_A(P_0.field5697_A, false);
			base.Ctx.Method653_a(P_0.field5697_A, new Color(0.42f, 0.36f, 0.32f));
		}
		Method4818_A(P_0, Type1419_p.field13947_G);
		if (P_0.field5710_A != null)
		{
			P_0.field5710_A.Visible = false;
		}
		if (P_0.field5706_a >= 3)
		{
			Method4819_c(P_0);
			return;
		}
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Kelamaan! Angkat solder begitu jarum di zona {0}", BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
	}

	private void Method4817_C(Type652_a P_0)
	{
		Method4818_A(P_0, BenchFx.field842_A);
		if (P_0.field5697_A != null)
		{
			base.Ctx.Method647_A(P_0.field5697_A, true);
		}
	}

	private void Method4818_A(Type652_a P_0, Color? P_1)
	{
		if (P_0.field5709_a != null && GodotObject.IsInstanceValid(P_0.field5709_a))
		{
			P_0.field5709_a.QueueFree();
		}
		P_0.field5709_a = (P_1.HasValue ? base.Ctx.Method650_A(P_0.field5698_A + Vector3.Up * 0.0004f, field5672_h, P_1) : null);
	}

	private void Method4819_c(Type652_a P_0)
	{
		P_0.field5705_D = 0.1f;
		P_0.field5708_a = true;
		P_0.field5704_c = 0f;
		Method4820_D(P_0);
		base.Ctx.Method655_A(Type870_c.Method6855_b("Solderan kasar..."), Type1419_p.field13950_h, P_0.field5698_A + Vector3.Up * 0.004f, 28);
	}

	private void Method4820_D(Type652_a P_0)
	{
		P_0.field5707_A = true;
		P_0.field5699_A = 0f;
		field5665_b++;
		if (P_0.field5697_A != null)
		{
			base.Ctx.Method647_A(P_0.field5697_A, false);
			base.Ctx.Method654_b(P_0.field5697_A);
		}
		if (P_0.field5696_A >= 0)
		{
			base.Ctx.Fault.Method1894_A(P_0.field5696_A, true);
		}
		Method4818_A(P_0, null);
		if (P_0.field5710_A != null)
		{
			P_0.field5710_A.QueueFree();
			P_0.field5710_A = null;
		}
		if (P_0.field5711_a != null && !P_0.field5708_a)
		{
			P_0.field5711_a.QueueFree();
			P_0.field5711_a = null;
		}
		Method4821_G();
		if (field5665_b >= field5659_A.Count)
		{
			Method4822_g();
		}
	}

	private void Method4821_G()
	{
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Titik solder: {0}/{1} selesai", field5665_b, field5659_A.Count));
	}

	private void Method4822_g()
	{
		field5660_A = Stage.Finale;
		field5668_f = 0f;
		field5663_a = (field5664_B = -1);
		field5669_G = Mathf.Clamp(field5659_A.Average((Type652_a P_0) => P_0.field5705_D), 0.1f, 1f);
		base.Ctx.Method665_a("solder_sizzle_loop", -60f);
		base.Ctx.Hud.Method919_C(null);
		field5680_A.Method3681_A();
		Wire.Method801_a();
		if (field5681_A != null)
		{
			field5681_A.Emitting = false;
		}
		string value = field5669_G.ToString("0.00", CultureInfo.InvariantCulture);
		GD.Print($"[Solder] done: score {value} joints {field5659_A.Count} failed attempts {FailedAttempts} rough {field5659_A.Count((Type652_a P_0) => P_0.field5708_a)} time {base.Elapsed.ToString("0.0", CultureInfo.InvariantCulture)}s");
	}

	private void Method4823_b(float P_0)
	{
		field5668_f += P_0;
		Method4827_c(P_0);
		Method4828_D(P_0);
		if (field5668_f >= 0.85f)
		{
			Method5656_A(field5669_G);
		}
	}

	private Vector3 Method4824_F(int P_0)
	{
		return ((P_0 >= 0) ? field5659_A[P_0].field5698_A : Method4796_d()) + new Vector3(-0.016f, 0.007f, 0.008f);
	}

	private int Method4825_H()
	{
		if (field5663_a >= 0)
		{
			field5667_c = field5663_a;
		}
		else if (field5664_B >= 0)
		{
			field5667_c = field5664_B;
		}
		if (field5667_c < 0 || field5667_c >= field5659_A.Count || field5659_A[field5667_c].field5707_A)
		{
			field5667_c = Method4799_A(true);
		}
		return field5667_c;
	}

	private void Method4826_C(float P_0)
	{
		if (field5663_a >= 0)
		{
			Type652_a type652_a = field5659_A[field5663_a];
			float num = Type1078_Z.Method10150_A(type652_a.field5699_A, type652_a.field5700_a - 0.16f, type652_a.field5700_a, 0f, 1f);
			Iron.field901_C = 1f + 1.6f * Mathf.Clamp(type652_a.field5699_A, 0f, 1f);
			Vector3 to = type652_a.field5698_A + new Vector3(-0.0016f, 0.0012f, 0.0008f);
			Wire.Method799_A(Method4824_F(field5663_a).Lerp(to, Type1078_Z.Method10155_B(num)));
		}
		else
		{
			Wire.Method799_A(Method4824_F(Method4825_H()));
		}
	}

	private void Method4827_c(float P_0)
	{
		Type652_a type652_a = Method4788_e(field5663_a);
		float num = ((type652_a != null) ? Mathf.Clamp(type652_a.field5699_A, 0f, 1f) : 0f);
		bool flag = type652_a != null && num > 0.06f;
		base.Ctx.Method665_a("solder_sizzle_loop", flag ? Mathf.Lerp(-24f, -4f, num) : (-60f), Mathf.Lerp(0.85f, 1.3f, num));
		Vector3 tip = Iron.Tip;
		if (field5681_A != null)
		{
			field5681_A.GlobalPosition = tip + Vector3.Up * 0.001f;
			field5681_A.Emitting = type652_a != null && num > 0.22f;
		}
		if (field5682_A != null)
		{
			field5682_A.Visible = flag;
			field5682_A.GlobalPosition = tip + Vector3.Up * 0.006f;
			field5682_A.LightEnergy = Mathf.Lerp(field5682_A.LightEnergy, flag ? (0.05f * (0.2f + 0.8f * num)) : 0f, Type1078_Z.Method10151_A(12f, P_0));
		}
		if (field5683_A != null && GodotObject.IsInstanceValid(field5683_A))
		{
			field5683_A.Visible = flag && num > 0.3f;
			field5683_A.GlobalPosition = tip + Vector3.Up * 0.0006f;
			float num2 = Mathf.Lerp(0.0007f, 0.0016f, num);
			field5683_A.Scale = new Vector3(num2, num2, num2);
		}
		if (type652_a?.field5710_A != null)
		{
			float num3 = Type1078_Z.Method10150_A(type652_a.field5699_A, type652_a.field5700_a - 0.1f, type652_a.field5701_B, 0f, 1f);
			type652_a.field5710_A.Visible = num3 > 0.01f;
			float num4 = Mathf.Lerp(0.0006f, field5672_h * 0.62f, num3);
			type652_a.field5710_A.Scale = new Vector3(num4, num4 * 0.55f, num4);
		}
		if (type652_a != null && num > type652_a.field5701_B)
		{
			field5677_K -= P_0;
			if (field5677_K <= 0f)
			{
				field5677_K = 0.16f;
				base.Ctx.Fx.Method706_a(type652_a.field5698_A, 3, new Color(0.3f, 0.28f, 0.28f, 0.5f));
			}
		}
	}

	private void Method4828_D(float P_0)
	{
		int num = ((field5663_a >= 0) ? field5663_a : field5664_B);
		if (num < 0)
		{
			for (int i = 0; i < field5659_A.Count; i++)
			{
				if (field5659_A[i].field5704_c > 0f)
				{
					num = i;
					break;
				}
			}
		}
		if (field5660_A == Stage.Finale)
		{
			num = -1;
		}
		if (num >= 0 && num != field5666_C)
		{
			field5666_C = num;
			Type652_a type652_a = field5659_A[num];
			field5679_A.Method4875_A(type652_a.field5700_a, type652_a.field5701_B, type652_a.field5702_b, type652_a.field5703_C);
		}
		float to = ((num < 0) ? 0f : ((field5663_a >= 0) ? 1f : 0.94f));
		field5674_i = Mathf.MoveToward(field5674_i, to, P_0 * 7f);
		field5679_A.Visible = field5674_i > 0.01f;
		field5679_A.Modulate = new Color(1f, 1f, 1f, field5674_i);
		if (field5666_C >= 0 && field5666_C < field5659_A.Count)
		{
			Type652_a type652_a2 = field5659_A[field5666_C];
			field5679_A.Value = type652_a2.field5699_A;
			field5679_A.Active = field5663_a == field5666_C;
			field5679_A.Hovering = field5663_a < 0 && field5664_B == field5666_C;
			field5679_A.Cooling = ((type652_a2.field5704_c > 0f) ? (type652_a2.field5704_c / 1.1f) : 0f);
		}
	}

	private void Method4829_h()
	{
		if (field5679_A != null && GodotObject.IsInstanceValid(field5679_A) && field5666_C >= 0 && field5666_C < field5659_A.Count)
		{
			Vector2 vector = base.Ctx.Method638_B(field5659_A[field5666_C].field5698_A);
			Vector2 size = field5679_A.Size;
			(float Left, float Right) tuple = base.Ctx.Hud.Method902_A(vector.Y - size.Y + 50f, vector.Y + 50f);
			float item = tuple.Left;
			float item2 = tuple.Right;
			bool flag = vector.X - size.X - 44f < item + 18f;
			Vector2 size2 = base.Ctx.Hud.Size;
			float num = vector.Y - 86f - size.Y;
			(float Left, float Right) tuple2 = base.Ctx.Hud.Method902_A(num, vector.Y - 86f + 48f);
			float item3 = tuple2.Left;
			float item4 = tuple2.Right;
			item4 = Mathf.Min(item4, size2.X);
			if (flag && num >= Type976_p.SafeTop + 8f && item4 - item3 >= size.X + 16f)
			{
				field5679_A.Mirrored = false;
				field5689_b = true;
				field5679_A.Position = new Vector2(Mathf.Clamp(vector.X - size.X * 0.5f, item3 + 8f, item4 - size.X - 8f), num);
				return;
			}
			field5689_b = false;
			field5679_A.Mirrored = flag;
			Vector2 position = new Vector2(flag ? (vector.X + 40f) : (vector.X - size.X - 40f), vector.Y - size.Y + 50f);
			position.X = Mathf.Clamp(position.X, 8f, Mathf.Max(8f, Mathf.Min(size2.X, item2) - size.X - 8f));
			position.Y = Mathf.Clamp(position.Y, 8f, Mathf.Max(8f, size2.Y - size.Y - 150f));
			field5679_A.Position = position;
		}
	}

	private void Method4833_A(bool P_0, float P_1 = 0f)
	{
		Camera3D camera3D = base.Ctx?.Camera;
		if (camera3D != null && GodotObject.IsInstanceValid(camera3D))
		{
			if (!P_0)
			{
				field5671_H = camera3D.Fov;
			}
			else
			{
				field5670_g = Mathf.MoveToward(field5670_g, (field5660_A == Stage.Play) ? 1f : 0f, P_1 / ((field5660_A == Stage.Play) ? 0.7f : 0.6f));
			}
			camera3D.Fov = field5671_H * Mathf.Lerp(1f, field5691_m, Type1078_Z.Method10155_B(field5670_g));
		}
	}

	private void Method4835_d(float P_0)
	{
		Camera3D camera = base.Ctx.Camera;
		if (camera == null || field5663_a >= 0 || field5659_A.Count == 0)
		{
			return;
		}
		float jointClearance = JointClearance;
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		foreach (Type652_a item3 in field5659_A)
		{
			Vector2 vector = base.Ctx.Method638_B(item3.field5698_A);
			(float Left, float Right) tuple = base.Ctx.Hud.Method902_A(vector.Y - jointClearance, vector.Y + jointClearance);
			float item = tuple.Left;
			float item2 = tuple.Right;
			num3 = Mathf.Max(num3, item + jointClearance - vector.X);
			num4 = Mathf.Max(num4, vector.X - (item2 - jointClearance));
			num = Mathf.Min(num, vector.X);
			num2 = Mathf.Max(num2, vector.X);
		}
		float num5 = num2 - num;
		float num6 = num3 + num4;
		if (num5 > 4f)
		{
			float value = field5691_m;
			if (num6 > 0f)
			{
				value = field5691_m * num5 / Mathf.Max(num5 * 0.5f, num5 - num6 - 6f);
			}
			else if (num6 < -90f && field5691_m > 0.72f)
			{
				value = field5691_m * num5 / (num5 - num6 - 60f);
			}
			value = Mathf.Clamp(value, 0.72f, 1.35f);
			field5691_m = Mathf.Lerp(field5691_m, value, Type1078_Z.Method10151_A(6f, P_0));
		}
		float num7 = ((num6 > 0f) ? ((num3 - num4) * 0.5f) : ((num3 > 0f) ? num3 : ((num4 > 0f) ? (0f - num4) : 0f)));
		if (!(Mathf.Abs(num7) < 0.5f))
		{
			Vector3 vector2 = Method4796_d();
			float num8 = base.Ctx.Method640_C(vector2);
			Vector3 x = camera.GlobalTransform.Basis.X;
			x = new Vector3(x.X, 0f, x.Z);
			if (!(num8 < 1f) && !(x.LengthSquared() < 1E-06f))
			{
				field5692_A -= x.Normalized() * (num7 / num8 * Mathf.Min(1f, 4f * P_0));
				field5692_A = field5692_A.LimitLength(0.14f);
				base.Ctx.Method658_A(vector2 + field5692_A, 0.8f);
			}
		}
	}

	public override void _Process(double P_0)
	{
		if (field5661_A)
		{
			Method4833_A(true, (float)Math.Min(P_0, 0.1));
			Method4829_h();
		}
	}

	public override void Virtual_a()
	{
		field5661_A = false;
		if (base.Ctx?.Camera != null && GodotObject.IsInstanceValid(base.Ctx.Camera) && field5670_g > 0f)
		{
			base.Ctx.Camera.Fov = field5671_H;
		}
		if (field5682_A != null)
		{
			field5682_A.Visible = false;
		}
		if (base.Finished)
		{
			return;
		}
		foreach (Type652_a item in field5659_A)
		{
			if (item.field5697_A != null)
			{
				base.Ctx.Method654_b(item.field5697_A);
			}
			if (item.field5696_A >= 0)
			{
				base.Ctx.Fault.Method1894_A(item.field5696_A, false);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(40)
		{
			new MethodInfo(Type653_B.field5712_A, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5713_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5714_B, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5715_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5716_C, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5717_c, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5718_D, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5719_d, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5720_E, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5721_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5722_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5723_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5724_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5725_g, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5726_H, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5727_h, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5728_I, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "onlyOpen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5729_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type653_B.field5730_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5731_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5732_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5733_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5734_L, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "heat", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5735_l, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "heat", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "coreFrom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fast", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "slow", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "toolLock", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5736_M, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "leniency", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5737_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5738_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5739_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5740_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5741_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5742_P, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "joint", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5743_p, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5744_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5745_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5746_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5747_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type653_B.field5748_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "advance", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5749_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5750_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type653_B.field5751_t, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type653_B.field5712_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4773_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5713_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4774_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5714_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4775_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5715_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4776_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5716_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4777_C(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5717_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method4778_c(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5718_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4779_D(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5719_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4780_d(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5720_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4781_E(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5721_e && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5722_F && P_1.Count == 0)
		{
			Method4790_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5723_f && P_1.Count == 0)
		{
			Method4791_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5724_G && P_1.Count == 0)
		{
			Method4792_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5725_g && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method4795_D());
			return true;
		}
		if (method == Type653_B.field5726_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4796_d());
			return true;
		}
		if (method == Type653_B.field5727_h && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4798_E());
			return true;
		}
		if (method == Type653_B.field5728_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4799_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5729_i && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5730_J && P_1.Count == 0)
		{
			Method4801_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5731_j && P_1.Count == 0)
		{
			Method4805_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5732_K && P_1.Count == 0)
		{
			Method4806_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5733_k && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5734_L && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4809_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5735_l && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4810_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<int>(in P_1[5])));
			return true;
		}
		if (method == Type653_B.field5736_M && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4812_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5737_m && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5738_N && P_1.Count == 1)
		{
			Method4814_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5739_n && P_1.Count == 0)
		{
			Method4821_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5740_O && P_1.Count == 0)
		{
			Method4822_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5741_o && P_1.Count == 1)
		{
			Method4823_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5742_P && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4824_F(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5743_p && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4825_H());
			return true;
		}
		if (method == Type653_B.field5744_Q && P_1.Count == 1)
		{
			Method4826_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5745_q && P_1.Count == 1)
		{
			Method4827_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5746_R && P_1.Count == 1)
		{
			Method4828_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5747_r && P_1.Count == 0)
		{
			Method4829_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5748_S && P_1.Count == 2)
		{
			Method4833_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5749_s && P_1.Count == 1)
		{
			Method4835_d(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5750_T && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type653_B.field5751_t && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4840_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type653_B.field5734_L && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4809_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type653_B.field5735_l && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4810_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<int>(in P_1[5])));
			return true;
		}
		if (method == Type653_B.field5736_M && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4812_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type653_B.field5712_A)
		{
			return true;
		}
		if (method == Type653_B.field5713_a)
		{
			return true;
		}
		if (method == Type653_B.field5714_B)
		{
			return true;
		}
		if (method == Type653_B.field5715_b)
		{
			return true;
		}
		if (method == Type653_B.field5716_C)
		{
			return true;
		}
		if (method == Type653_B.field5717_c)
		{
			return true;
		}
		if (method == Type653_B.field5718_D)
		{
			return true;
		}
		if (method == Type653_B.field5719_d)
		{
			return true;
		}
		if (method == Type653_B.field5720_E)
		{
			return true;
		}
		if (method == Type653_B.field5721_e)
		{
			return true;
		}
		if (method == Type653_B.field5722_F)
		{
			return true;
		}
		if (method == Type653_B.field5723_f)
		{
			return true;
		}
		if (method == Type653_B.field5724_G)
		{
			return true;
		}
		if (method == Type653_B.field5725_g)
		{
			return true;
		}
		if (method == Type653_B.field5726_H)
		{
			return true;
		}
		if (method == Type653_B.field5727_h)
		{
			return true;
		}
		if (method == Type653_B.field5728_I)
		{
			return true;
		}
		if (method == Type653_B.field5729_i)
		{
			return true;
		}
		if (method == Type653_B.field5730_J)
		{
			return true;
		}
		if (method == Type653_B.field5731_j)
		{
			return true;
		}
		if (method == Type653_B.field5732_K)
		{
			return true;
		}
		if (method == Type653_B.field5733_k)
		{
			return true;
		}
		if (method == Type653_B.field5734_L)
		{
			return true;
		}
		if (method == Type653_B.field5735_l)
		{
			return true;
		}
		if (method == Type653_B.field5736_M)
		{
			return true;
		}
		if (method == Type653_B.field5737_m)
		{
			return true;
		}
		if (method == Type653_B.field5738_N)
		{
			return true;
		}
		if (method == Type653_B.field5739_n)
		{
			return true;
		}
		if (method == Type653_B.field5740_O)
		{
			return true;
		}
		if (method == Type653_B.field5741_o)
		{
			return true;
		}
		if (method == Type653_B.field5742_P)
		{
			return true;
		}
		if (method == Type653_B.field5743_p)
		{
			return true;
		}
		if (method == Type653_B.field5744_Q)
		{
			return true;
		}
		if (method == Type653_B.field5745_q)
		{
			return true;
		}
		if (method == Type653_B.field5746_R)
		{
			return true;
		}
		if (method == Type653_B.field5747_r)
		{
			return true;
		}
		if (method == Type653_B.field5748_S)
		{
			return true;
		}
		if (method == Type653_B.field5749_s)
		{
			return true;
		}
		if (method == Type653_B.field5750_T)
		{
			return true;
		}
		if (method == Type653_B.field5751_t)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type654_b.field5758_D)
		{
			LastReleaseHeat = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5767_h)
		{
			field5660_A = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type654_b.field5768_I)
		{
			field5661_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type654_b.field5769_i)
		{
			field5662_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type654_b.field5770_J)
		{
			field5663_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type654_b.field5771_j)
		{
			field5664_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type654_b.field5772_K)
		{
			field5665_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type654_b.field5773_k)
		{
			field5666_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type654_b.field5774_L)
		{
			field5667_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type654_b.field5775_l)
		{
			field5668_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5776_M)
		{
			field5669_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5777_m)
		{
			field5670_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5778_N)
		{
			field5671_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5779_n)
		{
			field5672_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5780_O)
		{
			field5673_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5781_o)
		{
			field5674_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5782_P)
		{
			field5675_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5783_p)
		{
			field5676_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5784_Q)
		{
			field5677_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5785_q)
		{
			field5678_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type654_b.field5786_R)
		{
			field5679_A = VariantUtils.ConvertTo<Type657_M>(in value);
			return true;
		}
		if (name == Type654_b.field5787_r)
		{
			field5680_A = VariantUtils.ConvertTo<Type493_f>(in value);
			return true;
		}
		if (name == Type654_b.field5788_S)
		{
			field5681_A = VariantUtils.ConvertTo<CpuParticles3D>(in value);
			return true;
		}
		if (name == Type654_b.field5789_s)
		{
			field5682_A = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == Type654_b.field5790_T)
		{
			field5683_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type654_b.field5791_t)
		{
			field5685_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type654_b.field5792_U)
		{
			field5689_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type654_b.field5793_u)
		{
			field5691_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type654_b.field5794_V)
		{
			field5692_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		int from;
		if (name == Type654_b.field5752_A)
		{
			from = JointCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type654_b.field5753_a)
		{
			from = JointsDone;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type654_b.field5754_B)
		{
			from = Current;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type654_b.field5755_b)
		{
			from2 = Heating;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type654_b.field5756_C)
		{
			from2 = Closing;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type654_b.field5757_c)
		{
			from = FailedAttempts;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type654_b.field5758_D)
		{
			value = VariantUtils.CreateFrom<float>(LastReleaseHeat);
			return true;
		}
		Type86_g from3;
		if (name == Type654_b.field5759_d)
		{
			from3 = Iron;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type654_b.field5760_E)
		{
			from3 = Wire;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type654_b.field5761_e)
		{
			value = VariantUtils.CreateFrom<Type493_f.Arrow>(HintArrow);
			return true;
		}
		if (name == Type654_b.field5762_F)
		{
			from2 = TinAlreadyTaken;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type654_b.field5763_f)
		{
			from2 = NeedsPartUpFront;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type654_b.field5764_G)
		{
			value = VariantUtils.CreateFrom<Rect2>(BarRect);
			return true;
		}
		if (name == Type654_b.field5765_g)
		{
			from2 = BarAbove;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type654_b.field5766_H)
		{
			value = VariantUtils.CreateFrom<Vector3>(IronBody);
			return true;
		}
		if (name == Type654_b.field5767_h)
		{
			value = VariantUtils.CreateFrom(in field5660_A);
			return true;
		}
		if (name == Type654_b.field5768_I)
		{
			value = VariantUtils.CreateFrom(in field5661_A);
			return true;
		}
		if (name == Type654_b.field5769_i)
		{
			value = VariantUtils.CreateFrom(in field5662_a);
			return true;
		}
		if (name == Type654_b.field5770_J)
		{
			value = VariantUtils.CreateFrom(in field5663_a);
			return true;
		}
		if (name == Type654_b.field5771_j)
		{
			value = VariantUtils.CreateFrom(in field5664_B);
			return true;
		}
		if (name == Type654_b.field5772_K)
		{
			value = VariantUtils.CreateFrom(in field5665_b);
			return true;
		}
		if (name == Type654_b.field5773_k)
		{
			value = VariantUtils.CreateFrom(in field5666_C);
			return true;
		}
		if (name == Type654_b.field5774_L)
		{
			value = VariantUtils.CreateFrom(in field5667_c);
			return true;
		}
		if (name == Type654_b.field5775_l)
		{
			value = VariantUtils.CreateFrom(in field5668_f);
			return true;
		}
		if (name == Type654_b.field5776_M)
		{
			value = VariantUtils.CreateFrom(in field5669_G);
			return true;
		}
		if (name == Type654_b.field5777_m)
		{
			value = VariantUtils.CreateFrom(in field5670_g);
			return true;
		}
		if (name == Type654_b.field5778_N)
		{
			value = VariantUtils.CreateFrom(in field5671_H);
			return true;
		}
		if (name == Type654_b.field5779_n)
		{
			value = VariantUtils.CreateFrom(in field5672_h);
			return true;
		}
		if (name == Type654_b.field5780_O)
		{
			value = VariantUtils.CreateFrom(in field5673_I);
			return true;
		}
		if (name == Type654_b.field5781_o)
		{
			value = VariantUtils.CreateFrom(in field5674_i);
			return true;
		}
		if (name == Type654_b.field5782_P)
		{
			value = VariantUtils.CreateFrom(in field5675_J);
			return true;
		}
		if (name == Type654_b.field5783_p)
		{
			value = VariantUtils.CreateFrom(in field5676_j);
			return true;
		}
		if (name == Type654_b.field5784_Q)
		{
			value = VariantUtils.CreateFrom(in field5677_K);
			return true;
		}
		if (name == Type654_b.field5785_q)
		{
			value = VariantUtils.CreateFrom(in field5678_A);
			return true;
		}
		if (name == Type654_b.field5786_R)
		{
			value = VariantUtils.CreateFrom(in field5679_A);
			return true;
		}
		if (name == Type654_b.field5787_r)
		{
			value = VariantUtils.CreateFrom(in field5680_A);
			return true;
		}
		if (name == Type654_b.field5788_S)
		{
			value = VariantUtils.CreateFrom(in field5681_A);
			return true;
		}
		if (name == Type654_b.field5789_s)
		{
			value = VariantUtils.CreateFrom(in field5682_A);
			return true;
		}
		if (name == Type654_b.field5790_T)
		{
			value = VariantUtils.CreateFrom(in field5683_A);
			return true;
		}
		if (name == Type654_b.field5791_t)
		{
			value = VariantUtils.CreateFrom(in field5685_B);
			return true;
		}
		if (name == Type654_b.field5792_U)
		{
			value = VariantUtils.CreateFrom(in field5689_b);
			return true;
		}
		if (name == Type654_b.field5793_u)
		{
			value = VariantUtils.CreateFrom(in field5691_m);
			return true;
		}
		if (name == Type654_b.field5794_V)
		{
			value = VariantUtils.CreateFrom(in field5692_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type654_b.field5752_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5753_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5754_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5755_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5756_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5757_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5758_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5767_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5768_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5769_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5770_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5771_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5772_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5773_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5774_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5775_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5776_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5777_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5778_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5779_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5780_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5781_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5782_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5783_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5784_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type654_b.field5785_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5786_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5787_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5788_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5789_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5790_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5759_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type654_b.field5760_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5791_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type654_b.field5761_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5762_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5763_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5792_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type654_b.field5764_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type654_b.field5765_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type654_b.field5766_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type654_b.field5793_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type654_b.field5794_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type654_b.field5758_D, Variant.From<float>(LastReleaseHeat));
		P_0.AddProperty(Type654_b.field5767_h, Variant.From(in field5660_A));
		P_0.AddProperty(Type654_b.field5768_I, Variant.From(in field5661_A));
		P_0.AddProperty(Type654_b.field5769_i, Variant.From(in field5662_a));
		P_0.AddProperty(Type654_b.field5770_J, Variant.From(in field5663_a));
		P_0.AddProperty(Type654_b.field5771_j, Variant.From(in field5664_B));
		P_0.AddProperty(Type654_b.field5772_K, Variant.From(in field5665_b));
		P_0.AddProperty(Type654_b.field5773_k, Variant.From(in field5666_C));
		P_0.AddProperty(Type654_b.field5774_L, Variant.From(in field5667_c));
		P_0.AddProperty(Type654_b.field5775_l, Variant.From(in field5668_f));
		P_0.AddProperty(Type654_b.field5776_M, Variant.From(in field5669_G));
		P_0.AddProperty(Type654_b.field5777_m, Variant.From(in field5670_g));
		P_0.AddProperty(Type654_b.field5778_N, Variant.From(in field5671_H));
		P_0.AddProperty(Type654_b.field5779_n, Variant.From(in field5672_h));
		P_0.AddProperty(Type654_b.field5780_O, Variant.From(in field5673_I));
		P_0.AddProperty(Type654_b.field5781_o, Variant.From(in field5674_i));
		P_0.AddProperty(Type654_b.field5782_P, Variant.From(in field5675_J));
		P_0.AddProperty(Type654_b.field5783_p, Variant.From(in field5676_j));
		P_0.AddProperty(Type654_b.field5784_Q, Variant.From(in field5677_K));
		P_0.AddProperty(Type654_b.field5785_q, Variant.From(in field5678_A));
		P_0.AddProperty(Type654_b.field5786_R, Variant.From(in field5679_A));
		P_0.AddProperty(Type654_b.field5787_r, Variant.From(in field5680_A));
		P_0.AddProperty(Type654_b.field5788_S, Variant.From(in field5681_A));
		P_0.AddProperty(Type654_b.field5789_s, Variant.From(in field5682_A));
		P_0.AddProperty(Type654_b.field5790_T, Variant.From(in field5683_A));
		P_0.AddProperty(Type654_b.field5791_t, Variant.From(in field5685_B));
		P_0.AddProperty(Type654_b.field5792_U, Variant.From(in field5689_b));
		P_0.AddProperty(Type654_b.field5793_u, Variant.From(in field5691_m));
		P_0.AddProperty(Type654_b.field5794_V, Variant.From(in field5692_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type654_b.field5758_D, out var value))
		{
			LastReleaseHeat = value.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5767_h, out var value2))
		{
			field5660_A = value2.As<Stage>();
		}
		if (P_0.TryGetProperty(Type654_b.field5768_I, out var value3))
		{
			field5661_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type654_b.field5769_i, out var value4))
		{
			field5662_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type654_b.field5770_J, out var value5))
		{
			field5663_a = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type654_b.field5771_j, out var value6))
		{
			field5664_B = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type654_b.field5772_K, out var value7))
		{
			field5665_b = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type654_b.field5773_k, out var value8))
		{
			field5666_C = value8.As<int>();
		}
		if (P_0.TryGetProperty(Type654_b.field5774_L, out var value9))
		{
			field5667_c = value9.As<int>();
		}
		if (P_0.TryGetProperty(Type654_b.field5775_l, out var value10))
		{
			field5668_f = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5776_M, out var value11))
		{
			field5669_G = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5777_m, out var value12))
		{
			field5670_g = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5778_N, out var value13))
		{
			field5671_H = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5779_n, out var value14))
		{
			field5672_h = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5780_O, out var value15))
		{
			field5673_I = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5781_o, out var value16))
		{
			field5674_i = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5782_P, out var value17))
		{
			field5675_J = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5783_p, out var value18))
		{
			field5676_j = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5784_Q, out var value19))
		{
			field5677_K = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5785_q, out var value20))
		{
			field5678_A = value20.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type654_b.field5786_R, out var value21))
		{
			field5679_A = value21.As<Type657_M>();
		}
		if (P_0.TryGetProperty(Type654_b.field5787_r, out var value22))
		{
			field5680_A = value22.As<Type493_f>();
		}
		if (P_0.TryGetProperty(Type654_b.field5788_S, out var value23))
		{
			field5681_A = value23.As<CpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type654_b.field5789_s, out var value24))
		{
			field5682_A = value24.As<OmniLight3D>();
		}
		if (P_0.TryGetProperty(Type654_b.field5790_T, out var value25))
		{
			field5683_A = value25.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type654_b.field5791_t, out var value26))
		{
			field5685_B = value26.As<bool>();
		}
		if (P_0.TryGetProperty(Type654_b.field5792_U, out var value27))
		{
			field5689_b = value27.As<bool>();
		}
		if (P_0.TryGetProperty(Type654_b.field5793_u, out var value28))
		{
			field5691_m = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type654_b.field5794_V, out var value29))
		{
			field5692_A = value29.As<Vector3>();
		}
	}

	[CompilerGenerated]
	private int Method4849_d(Type652_a P_0)
	{
		return Mathf.RoundToInt(base.Ctx.Method628_a(P_0.field5698_A).X / 0.006f);
	}

	[CompilerGenerated]
	private float Method4850_E(Type652_a P_0)
	{
		return base.Ctx.Method628_a(P_0.field5698_A).Z;
	}

	[CompilerGenerated]
	private Vector3 Method4851_I()
	{
		return Method4781_E(Mathf.Max(0, Method4799_A(true)));
	}
}
