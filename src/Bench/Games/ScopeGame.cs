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
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_g;
using ServisJaya;

namespace Recovered_G;

[Type730_o(StepKind.Scope)]
[ScriptPath("res://src/Bench/Games/ScopeGame.cs")]
public class ScopeGame : MiniGame
{
	public enum Wave
	{
		Sine,
		Saw,
		Square
	}

	public enum Flaw
	{
		Ripple,
		Clip,
		Noise
	}

	public enum Knob
	{
		Volt,
		Time,
		Trigger
	}

	public enum Stage
	{
		Play,
		Done
	}

	public sealed class Type521_C
	{
		public int field4645_A;

		public string field4646_A;

		public Node3D field4647_A;

		public Vector3 field4648_A;

		public bool field4649_A;

		public bool field4650_a;

		public bool field4651_B;

		public bool field4652_b;

		public bool field4653_C;

		public Vector2 field4654_A = Vector2.Right;

		internal float field4655_A;
	}

	public class Type522_c : Type733_A
	{
		public static readonly StringName field4656_A = "NameOf";

		public static readonly StringName field4657_a = "Hash";

		public static readonly StringName field4658_B = "Sq";

		public static readonly StringName field4659_b = "VoltText";

		public static readonly StringName field4660_C = "TimeText";

		public static readonly StringName field4661_c = "Begin";

		public static readonly StringName field4662_D = "BuildPoints";

		public static readonly StringName field4663_d = "FindCulprit";

		public static readonly StringName field4664_E = "FindGround";

		public static readonly StringName field4665_e = "ChooseTagSides";

		public static readonly StringName field4666_F = "Gap";

		public static readonly StringName field4667_f = "YawAt";

		public static readonly StringName field4668_G = "Nudge";

		public static readonly StringName field4669_g = "UpdateSettle";

		public static readonly StringName field4670_H = "SettingsWord";

		public static readonly StringName field4671_h = "UpdateStatus";

		public static readonly StringName field4672_I = "MarkCurrent";

		public static readonly StringName field4673_i = "RevealCulprit";

		public static readonly StringName field4674_J = "OnInput";

		public static readonly StringName field4675_j = "Tick";

		public static readonly StringName field4676_K = "End";

		public static readonly StringName field4677_k = "DrawWave";
	}

	public class Type523_D : Type734_a
	{
		public static readonly StringName field4678_A = "State";

		public static readonly StringName field4679_a = "WrongMarks";

		public static readonly StringName field4680_B = "ScopeLevel";

		public static readonly StringName field4681_b = "Shape";

		public static readonly StringName field4682_C = "Fault";

		public static readonly StringName field4683_c = "ShapeName";

		public static readonly StringName field4684_D = "FlawName";

		public static readonly StringName field4685_d = "Volt";

		public static readonly StringName field4686_E = "Time";

		public static readonly StringName field4687_e = "Trigger";

		public static readonly StringName field4688_F = "VoltGoal";

		public static readonly StringName field4689_f = "TimeGoal";

		public static readonly StringName field4690_G = "Amp";

		public static readonly StringName field4691_g = "Period";

		public static readonly StringName field4692_H = "AutoTime";

		public static readonly StringName field4693_h = "AutoVolt";

		public static readonly StringName field4694_I = "Ghost";

		public static readonly StringName field4695_i = "Verdicts";

		public static readonly StringName field4696_J = "NeedsTrigger";

		public static readonly StringName field4697_j = "Hints";

		public static readonly StringName field4698_K = "Severity";

		public static readonly StringName field4699_k = "Unsteady";

		public static readonly StringName field4700_L = "Settle01";

		public static readonly StringName field4701_l = "GroundWorld";

		public static readonly StringName field4702_M = "GroundTouched";

		public static readonly StringName field4703_m = "Panel";

		public static readonly StringName field4704_N = "Card";

		public static readonly StringName field4705_n = "PeakDiv";

		public static readonly StringName field4706_O = "Waves";

		public static readonly StringName field4707_o = "VoltOk";

		public static readonly StringName field4708_P = "TimeOk";

		public static readonly StringName field4709_p = "Locked";

		public static readonly StringName field4710_Q = "Readable";

		public static readonly StringName field4711_q = "CulpritText";

		public static readonly StringName field4712_R = "CulpritRadius";

		public static readonly StringName field4713_r = "ShowGhost";

		public static readonly StringName field4714_S = "PartName";

		public static readonly StringName field4715_s = "PickRadius";

		public static readonly StringName field4716_T = "_holder";

		public static readonly StringName field4717_t = "_culpritNode";

		public static readonly StringName field4718_U = "_card";

		public static readonly StringName field4719_u = "_panel";

		public static readonly StringName field4720_V = "_overlay";

		public static readonly StringName field4721_v = "_settleDur";

		public static readonly StringName field4722_W = "_timer";

		public static readonly StringName field4723_w = "_final";

		public static readonly StringName field4724_X = "_followHeight";

		public static readonly StringName field4725_x = "_nag";

		public static readonly StringName field4726_Y = "_approach";

		public static readonly StringName field4727_y = "_focusAmount";

		public static readonly StringName field4728_Z = "_boardLeft";

		public static readonly StringName field4729_z = "_boardWidth";

		public static readonly StringName field4730_aA = "_par";

		public static readonly StringName field4731_aa = "_focusPoint";

		public static readonly StringName field4732_aB = "_touching";

		public static readonly StringName field4733_ab = "_revealed";

		public static readonly StringName field4734_aC = "_partName";
	}

	public class Type524_d : Type735_B
	{
	}

	public static readonly float[] field4569_A = new float[6] { 5f, 2f, 1f, 0.5f, 0.2f, 0.1f };

	public static readonly float[] field4570_a = new float[7] { 10f, 5f, 2f, 1f, 0.5f, 0.2f, 0.1f };

	public const int field4571_A = 10;

	public const int field4572_a = 8;

	public const int field4573_B = 3;

	[CompilerGenerated]
	private Stage field4574_A;

	[CompilerGenerated]
	private int field4575_b;

	[CompilerGenerated]
	private int field4576_C = 1;

	[CompilerGenerated]
	private Wave field4577_A;

	[CompilerGenerated]
	private Flaw field4578_A;

	[CompilerGenerated]
	private int field4579_c;

	[CompilerGenerated]
	private int field4580_D;

	[CompilerGenerated]
	private int field4581_d;

	[CompilerGenerated]
	private int field4582_E;

	[CompilerGenerated]
	private int field4583_e;

	[CompilerGenerated]
	private float field4584_A = 1f;

	[CompilerGenerated]
	private float field4585_a = 1f;

	[CompilerGenerated]
	private bool field4586_A;

	[CompilerGenerated]
	private bool field4587_a;

	[CompilerGenerated]
	private bool field4588_B;

	[CompilerGenerated]
	private bool field4589_b;

	[CompilerGenerated]
	private bool field4590_C;

	[CompilerGenerated]
	private bool field4591_c = true;

	[CompilerGenerated]
	private float field4592_B = 0.7f;

	[CompilerGenerated]
	private float field4593_b;

	[CompilerGenerated]
	private Type521_C field4594_A;

	[CompilerGenerated]
	private Type521_C field4595_a;

	[CompilerGenerated]
	private float field4596_C;

	[CompilerGenerated]
	private Vector3 field4597_A;

	[CompilerGenerated]
	private bool field4598_D;

	private readonly List<Type521_C> field4599_A = new List<Type521_C>();

	private Node3D field4600_A;

	private Node3D field4601_a;

	private Type526_E field4602_A;

	private Type539_I field4603_A;

	private Type548_J field4604_A;

	private Type749_Z field4605_A;

	private float field4606_c;

	private float field4607_D = -1f;

	private float field4608_d;

	private float field4609_E;

	private float field4610_e;

	private float field4611_F;

	private float field4612_f;

	private float field4613_G;

	private float field4614_g;

	private float field4615_H;

	private Vector3 field4616_a;

	private bool field4617_d;

	private bool field4618_E;

	private Type521_C field4619_B;

	private string field4620_A = Type870_c.Method6860_d("Komponen");

	private const int field4621_F = 3;

	private const float field4622_h = 2.35f;

	private const float field4623_I = 0.55f;

	private const float field4624_i = 0.034f;

	private const float field4625_J = 9f;

	[CompilerGenerated]
	private Vector3? field4626_A;

	[CompilerGenerated]
	private string field4627_a = "";

	[CompilerGenerated]
	private float field4628_j;

	public const float field4629_K = 2f;

	public IReadOnlyList<Type521_C> Points => field4599_A;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field4574_A;
		}
		[CompilerGenerated]
		private set
		{
			field4574_A = value;
		}
	}

	public int WrongMarks
	{
		[CompilerGenerated]
		get
		{
			return field4575_b;
		}
		[CompilerGenerated]
		private set
		{
			field4575_b = value;
		}
	}

	public int ScopeLevel
	{
		[CompilerGenerated]
		get
		{
			return field4576_C;
		}
		[CompilerGenerated]
		private set
		{
			field4576_C = value;
		}
	}

	public Wave Shape
	{
		[CompilerGenerated]
		get
		{
			return field4577_A;
		}
		[CompilerGenerated]
		private set
		{
			field4577_A = value;
		}
	}

	public Flaw Fault
	{
		[CompilerGenerated]
		get
		{
			return field4578_A;
		}
		[CompilerGenerated]
		private set
		{
			field4578_A = value;
		}
	}

	public string ShapeName => Method3884_A(Shape);

	public string FlawName => Method3885_A(Fault, Shape);

	public int Volt
	{
		[CompilerGenerated]
		get
		{
			return field4579_c;
		}
		[CompilerGenerated]
		private set
		{
			field4579_c = value;
		}
	}

	public int Time
	{
		[CompilerGenerated]
		get
		{
			return field4580_D;
		}
		[CompilerGenerated]
		private set
		{
			field4580_D = value;
		}
	}

	public int Trigger
	{
		[CompilerGenerated]
		get
		{
			return field4581_d;
		}
		[CompilerGenerated]
		private set
		{
			field4581_d = value;
		}
	}

	public int VoltGoal
	{
		[CompilerGenerated]
		get
		{
			return field4582_E;
		}
		[CompilerGenerated]
		private set
		{
			field4582_E = value;
		}
	}

	public int TimeGoal
	{
		[CompilerGenerated]
		get
		{
			return field4583_e;
		}
		[CompilerGenerated]
		private set
		{
			field4583_e = value;
		}
	}

	public float Amp
	{
		[CompilerGenerated]
		get
		{
			return field4584_A;
		}
		[CompilerGenerated]
		private set
		{
			field4584_A = value;
		}
	}

	public float Period
	{
		[CompilerGenerated]
		get
		{
			return field4585_a;
		}
		[CompilerGenerated]
		private set
		{
			field4585_a = value;
		}
	}

	public bool AutoTime
	{
		[CompilerGenerated]
		get
		{
			return field4586_A;
		}
		[CompilerGenerated]
		private set
		{
			field4586_A = value;
		}
	}

	public bool AutoVolt
	{
		[CompilerGenerated]
		get
		{
			return field4587_a;
		}
		[CompilerGenerated]
		private set
		{
			field4587_a = value;
		}
	}

	public bool Ghost
	{
		[CompilerGenerated]
		get
		{
			return field4588_B;
		}
		[CompilerGenerated]
		private set
		{
			field4588_B = value;
		}
	}

	public bool Verdicts
	{
		[CompilerGenerated]
		get
		{
			return field4589_b;
		}
		[CompilerGenerated]
		private set
		{
			field4589_b = value;
		}
	}

	public bool NeedsTrigger
	{
		[CompilerGenerated]
		get
		{
			return field4590_C;
		}
		[CompilerGenerated]
		private set
		{
			field4590_C = value;
		}
	}

	public bool Hints
	{
		[CompilerGenerated]
		get
		{
			return field4591_c;
		}
		[CompilerGenerated]
		private set
		{
			field4591_c = value;
		}
	}

	public float Severity
	{
		[CompilerGenerated]
		get
		{
			return field4592_B;
		}
		[CompilerGenerated]
		private set
		{
			field4592_B = value;
		}
	}

	public float Unsteady
	{
		[CompilerGenerated]
		get
		{
			return field4593_b;
		}
		[CompilerGenerated]
		private set
		{
			field4593_b = value;
		}
	}

	public Type521_C Selected
	{
		[CompilerGenerated]
		get
		{
			return field4594_A;
		}
		[CompilerGenerated]
		private set
		{
			field4594_A = value;
		}
	}

	public Type521_C Hover
	{
		[CompilerGenerated]
		get
		{
			return field4595_a;
		}
		[CompilerGenerated]
		private set
		{
			field4595_a = value;
		}
	}

	public float Settle01
	{
		[CompilerGenerated]
		get
		{
			return field4596_C;
		}
		[CompilerGenerated]
		private set
		{
			field4596_C = value;
		}
	}

	public Vector3 GroundWorld
	{
		[CompilerGenerated]
		get
		{
			return field4597_A;
		}
		[CompilerGenerated]
		private set
		{
			field4597_A = value;
		}
	}

	public bool GroundTouched
	{
		[CompilerGenerated]
		get
		{
			return field4598_D;
		}
		[CompilerGenerated]
		private set
		{
			field4598_D = value;
		}
	}

	public Type539_I Panel => field4603_A;

	public Type526_E Card => field4602_A;

	public Type749_Z Guide => field4605_A;

	public Type521_C Culprit => field4599_A.FirstOrDefault((Type521_C P_0) => P_0.field4650_a);

	public float PeakDiv => Amp / field4569_A[Volt];

	public float Waves => 10f * field4570_a[Time] / Period;

	public bool VoltOk
	{
		get
		{
			if (PeakDiv >= 1.2f)
			{
				return PeakDiv <= 3.2f;
			}
			return false;
		}
	}

	public bool TimeOk
	{
		get
		{
			if (Waves >= 1.6f)
			{
				return Waves <= 5f;
			}
			return false;
		}
	}

	public bool Locked
	{
		get
		{
			if (NeedsTrigger)
			{
				return (float)Mathf.Abs(Trigger) <= PeakDiv * 0.9f;
			}
			return true;
		}
	}

	public bool Readable
	{
		get
		{
			if (VoltOk && TimeOk)
			{
				return Locked;
			}
			return false;
		}
	}

	public Vector3? CulpritWorld
	{
		[CompilerGenerated]
		get
		{
			return field4626_A;
		}
		[CompilerGenerated]
		private set
		{
			field4626_A = value;
		}
	}

	public string CulpritText
	{
		[CompilerGenerated]
		get
		{
			return field4627_a;
		}
		[CompilerGenerated]
		private set
		{
			field4627_a = value;
		}
	}

	public float CulpritRadius
	{
		[CompilerGenerated]
		get
		{
			return field4628_j;
		}
		[CompilerGenerated]
		private set
		{
			field4628_j = value;
		}
	}

	public bool ShowGhost
	{
		get
		{
			if (!Ghost)
			{
				if (field4605_A != null && field4605_A.At == Type749_Z.Step.Answer)
				{
					return Selected?.field4650_a ?? false;
				}
				return false;
			}
			return true;
		}
	}

	public string PartName => field4620_A;

	private float PickRadius => Mathf.Clamp(Method5662_B(40f), 34f, 64f);

	public Vector3 Method3881_A(Type521_C P_0)
	{
		if (field4600_A == null || !GodotObject.IsInstanceValid(field4600_A))
		{
			return base.Ctx.Scene.GlobalPosition;
		}
		return field4600_A.ToGlobal(P_0.field4648_A);
	}

	public Vector2 Method3882_a(Type521_C P_0)
	{
		return base.Ctx.Method638_B(Method3881_A(P_0));
	}

	private static (Wave wave, Flaw flaw) Method3883_A(string P_0, Random P_1)
	{
		return P_0 switch
		{
			"bb_dengung" => (wave: Wave.Sine, flaw: Flaw.Ripple), 
			"tv_gulung" => (wave: Wave.Saw, flaw: Flaw.Clip), 
			"ks_garis" => (wave: Wave.Square, flaw: Flaw.Noise), 
			"lp_kedip" => (wave: Wave.Square, flaw: Flaw.Clip), 
			_ => (wave: (Wave)P_1.Next(3), flaw: (Flaw)P_1.Next(3)), 
		};
	}

	public static string Method3884_A(Wave P_0)
	{
		return P_0 switch
		{
			Wave.Sine => Type870_c.Method6855_b("sinus halus"), 
			Wave.Saw => Type870_c.Method6855_b("gigi gergaji"), 
			_ => Type870_c.Method6861_a("gelombang", "kotak"), 
		};
	}

	public static string Method3885_A(Flaw P_0, Wave P_1)
	{
		return P_0 switch
		{
			Flaw.Ripple => Type870_c.Method6855_b("beriak"), 
			Flaw.Noise => Type870_c.Method6855_b("berisik"), 
			_ => (P_1 == Wave.Square) ? Type870_c.Method6855_b("bagian atasnya lebih pendek") : Type870_c.Method6855_b("puncaknya terpotong"), 
		};
	}

	private static float Method3886_A(int P_0, int P_1)
	{
		int num = P_0 * 374761393 + P_1 * 668265263;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFF) / 32767.5f - 1f;
	}

	public float Method3887_A(Type521_C P_0, float P_1, bool P_2, int P_3 = 0, int P_4 = 0)
	{
		if (P_0 == null)
		{
			return 0f;
		}
		float num = P_1 - Mathf.Floor(P_1);
		float num2 = Shape switch
		{
			Wave.Sine => Mathf.Sin((float)Math.PI * 2f * num), 
			Wave.Saw => 2f * num - 1f, 
			_ => (num < 0.5f) ? 1f : (-1f), 
		};
		if (!P_2 && P_0.field4649_A)
		{
			num2 = Fault switch
			{
				Flaw.Ripple => num2 + 0.42f * Severity * Mathf.Sin((float)Math.PI * 14f * P_1), 
				Flaw.Clip => Mathf.Min(num2, 1f - 0.7f * Severity), 
				_ => num2 + 0.5f * Severity * Method3886_A(P_3, P_4), 
			};
		}
		return num2;
	}

	public (float Above, float Below) Method3888_B(Type521_C P_0)
	{
		if (P_0 == null)
		{
			return (Above: 0f, Below: 0f);
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < 400; i++)
		{
			float b = Method3887_A(P_0, (float)i / 400f * 2f, false, i, 1);
			num = Mathf.Max(num, b);
			num2 = Mathf.Min(num2, b);
		}
		return (Above: num * PeakDiv, Below: (0f - num2) * PeakDiv);
	}

	private static string Method3889_A(float P_0)
	{
		return P_0.ToString("0.#", Type870_c.English ? CultureInfo.InvariantCulture : CultureInfo.GetCultureInfo("id-ID"));
	}

	public string Method3890_b(Type521_C P_0)
	{
		var (num, num2) = Method3888_B(P_0);
		return Fault switch
		{
			Flaw.Clip => Type870_c.Method6859_A("bagian di atas garis tengah hanya ±{0} kotak, padahal bagian bawahnya {1} kotak", Method3889_A(num), Method3889_A(num2)), 
			Flaw.Ripple => Type870_c.Method6855_b("garisnya bergerigi (ada riak kecil di sepanjang gelombang), padahal di Skema halus"), 
			_ => Type870_c.Method6855_b("garisnya bergetar acak (berisik), padahal di Skema bersih"), 
		};
	}

	public static string Method3892_A(int P_0)
	{
		float num = field4569_A[Mathf.Clamp(P_0, 0, field4569_A.Length - 1)];
		if (!(num >= 1f))
		{
			return Type870_c.Method6859_A("{0} mV/kotak", (num * 1000f).ToString("0", CultureInfo.InvariantCulture));
		}
		return Type870_c.Method6859_A("{0} V/kotak", num.ToString("0", CultureInfo.InvariantCulture));
	}

	public static string Method3893_a(int P_0)
	{
		return Type870_c.Method6859_A("{0} ms/kotak", field4570_a[Mathf.Clamp(P_0, 0, field4570_a.Length - 1)].ToString("0.##", CultureInfo.InvariantCulture));
	}

	public override void Virtual_A()
	{
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.Method10659_A(null);
		ScopeLevel = Type841_x.Sim?.Method12176_aD("osiloskop") ?? 1;
		AutoTime = type1099_G.ScopeAutoTime || ScopeLevel >= 2;
		AutoVolt = type1099_G.ScopeAutoTime && ScopeLevel >= 2;
		Ghost = type1099_G.ScopeGhost || ScopeLevel >= 3;
		Verdicts = type1099_G.ScopeVerdict;
		NeedsTrigger = type1099_G.ScopeTrigger && ScopeLevel < 2;
		Hints = type1099_G.ScopeHints;
		Severity = type1099_G.ScopeSeverity;
		Unsteady = base.Ctx.Method625_a("osiloskop");
		field4600_A = base.Ctx.Scene.DeviceHolder;
		(Shape, Fault) = Method3883_A(base.Ctx.Ticket.FaultId, base.Ctx.Rng);
		Method3895_B(Mathf.Clamp(type1099_G.ScopePoints + ((base.Difficulty >= 5) ? 1 : 0), 3, 6));
		Method3896_b();
		VoltGoal = base.Ctx.Rng.Next(1, 5);
		TimeGoal = base.Ctx.Rng.Next(1, 6);
		Amp = field4569_A[VoltGoal] * 2f;
		Period = 10f * field4570_a[TimeGoal] / 3f;
		Volt = (AutoVolt ? VoltGoal : ((VoltGoal < 3) ? (field4569_A.Length - 1) : 0));
		Time = (AutoTime ? TimeGoal : ((TimeGoal < 3) ? (field4570_a.Length - 1) : 0));
		Trigger = (NeedsTrigger ? (base.Ctx.Rng.Method10158_A(0.5f) ? 3 : (-3)) : 0);
		field4615_H = 35f + 6f * (float)(field4599_A.Count - 3) + (NeedsTrigger ? 8f : 0f);
		GroundWorld = Method3898_C();
		Type86_g left = base.Ctx.Hands.Left;
		left.Method769_A("tool_probe_black");
		left.GripBack = 0.034f;
		left.field899_B = 9f;
		left.field900_b = 0.09f;
		left.field901_C = 0.5f;
		left.Method799_A(GroundWorld);
		Type86_g right = base.Ctx.Hands.Right;
		field4609_E = Mathf.Max(0.006f, base.Ctx.Method628_a(Method3881_A(field4599_A[0])).Y + 0.007f);
		right.GripBack = 0.034f;
		right.field899_B = 9f;
		Aabb aabb = Type260_u.Method1930_C(field4600_A);
		field4613_G = base.Ctx.Method628_a(aabb.Position).X;
		field4614_g = Mathf.Max(0.01f, aabb.Size.X);
		right.field898_a = Method3903_A(right.Target);
		right.Method800_a(field4609_E);
		field4606_c = 0.8f / base.Prop1006_L;
		field4602_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type526_E(this));
		base.Ctx.Hud.Method928_a(false);
		base.Ctx.Hud.Method929_B(false);
		field4603_A = base.Ctx.Hud.Method896_A(HudSlot.Right, new Type539_I(this));
		field4604_A = new Type548_J(this);
		base.Ctx.Hud.World.AddChild(field4604_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Titik sesudah kerusakan ikut beda. Yang rusak: titik {0} yang beda dari {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("PERTAMA"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Skema"), Type1419_p.field13943_E)));
		Method3908_d();
		Vector3 zero = Vector3.Zero;
		foreach (Type521_C item in field4599_A)
		{
			zero += Method3881_A(item);
		}
		zero /= (float)field4599_A.Count;
		float num = Mathf.Clamp((aabb.Size.X - 0.264f) / 0.036f, 0f, 1f);
		Vector3 center = aabb.GetCenter();
		field4616_a = zero.Lerp(new Vector3(center.X, zero.Y, center.Z), 0.6f * num);
		field4612_f = Mathf.Lerp(0.5f, 0.22f, num);
		base.Ctx.Method658_A(field4616_a, field4612_f);
		Method3899_c();
		if (Type749_Z.Pending)
		{
			field4605_A = new Type749_Z(this);
		}
	}

	private void Method3895_B(int P_0)
	{
		List<(int, Node3D, Vector3)> list = new List<(int, Node3D, Vector3)>();
		IReadOnlyList<Node3D> readOnlyList = base.Ctx.Method642_C("TP");
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			list.Add((i, readOnlyList[i], (readOnlyList[i] is MeshInstance3D) ? base.Ctx.Method643_A(readOnlyList[i]) : readOnlyList[i].GlobalPosition));
		}
		if (list.Count == 0)
		{
			Node3D node3D = base.Ctx.Method641_b("Board");
			Aabb aabb = ((node3D != null) ? base.Ctx.Method645_B(node3D) : Type260_u.Method1930_C(field4600_A));
			for (int j = 0; j < 6; j++)
			{
				float num = 0.18f + 0.32f * (float)(j % 3);
				float num2 = ((j < 3) ? 0.3f : 0.7f);
				list.Add((j, null, new Vector3(aabb.Position.X + aabb.Size.X * num, aabb.End.Y, aabb.Position.Z + aabb.Size.Z * num2)));
			}
		}
		List<(int, Node3D, Vector3)> list2 = list.ToList();
		base.Ctx.Rng.Method10161_A(list2);
		list2 = (from t in list2.Take(Mathf.Min(P_0, list2.Count))
			orderby t.Item1
			select t).ToList();
		int num3 = ((list2.Count > 1) ? base.Ctx.Rng.Next(1, list2.Count) : 0);
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			field4599_A.Add(new Type521_C
			{
				field4645_A = list2[num4].Item1,
				field4646_A = "TP" + (list2[num4].Item1 + 1),
				field4647_A = list2[num4].Item2,
				field4648_A = field4600_A.ToLocal(list2[num4].Item3),
				field4649_A = (num4 >= num3),
				field4650_a = (num4 == num3)
			});
		}
	}

	private void Method3896_b()
	{
		Type1087_B type1087_B = base.Ctx.Ticket.Steps.Skip(Math.Max(0, base.StepIndex)).FirstOrDefault((Type1087_B P_0) => P_0.Kind == StepKind.Install) ?? base.Ctx.Ticket.Steps.FirstOrDefault((Type1087_B P_0) => P_0.Kind == StepKind.Install);
		if (type1087_B != null)
		{
			Type255_t type255_t = base.Ctx.Fault.Method1875_c(type1087_B);
			field4601_a = type255_t.field2063_A ?? type255_t.field2064_a;
			field4620_A = Type1082_a.Method10206_b(type1087_B.Part)?.Name ?? field4620_A;
		}
	}

	private Vector3 Method3898_C()
	{
		Node3D node3D = null;
		float num = float.MinValue;
		foreach (Node3D item in base.Ctx.Method642_C("Screw"))
		{
			Vector3 vector = base.Ctx.Method628_a(base.Ctx.Method643_A(item));
			float num2 = vector.Z - vector.X;
			if (num2 > num)
			{
				num = num2;
				node3D = item;
			}
		}
		if (node3D != null)
		{
			return base.Ctx.Method643_A(node3D);
		}
		Node3D node3D2 = base.Ctx.Method641_b("Board");
		Aabb aabb = ((node3D2 != null) ? base.Ctx.Method645_B(node3D2) : Type260_u.Method1930_C(field4600_A));
		return new Vector3(aabb.Position.X + aabb.Size.X * 0.06f, aabb.End.Y, aabb.End.Z - aabb.Size.Z * 0.08f);
	}

	private void Method3899_c()
	{
		Vector2[] array = new Vector2[4]
		{
			Vector2.Right,
			Vector2.Left,
			Vector2.Up,
			Vector2.Down
		};
		Vector2 vector = new Vector2(96f, 30f);
		List<Rect2> list = new List<Rect2>();
		List<Vector2> list2 = field4599_A.Select(Method3882_a).ToList();
		for (int i = 0; i < field4599_A.Count; i++)
		{
			float num = float.MinValue;
			Vector2 vector2 = array[0];
			Vector2[] array2 = array;
			foreach (Vector2 vector3 in array2)
			{
				Rect2 rect = Type548_J.Method4075_A(list2[i], vector3, vector);
				float num2 = 60f;
				for (int k = 0; k < list2.Count; k++)
				{
					if (k != i)
					{
						num2 = Mathf.Min(num2, Method3900_A(rect, new Rect2(list2[k], Vector2.Zero)) - 14f);
					}
				}
				foreach (Rect2 item in list)
				{
					num2 = Mathf.Min(num2, Method3900_A(rect, item));
				}
				if (vector3 == Vector2.Up || vector3 == Vector2.Down)
				{
					num2 -= 6f;
				}
				if (num2 > num)
				{
					num = num2;
					vector2 = vector3;
				}
			}
			field4599_A[i].field4654_A = vector2;
			list.Add(Type548_J.Method4075_A(list2[i], vector2, vector));
		}
	}

	private static float Method3900_A(Rect2 P_0, Rect2 P_1)
	{
		float num = Mathf.Max(Mathf.Max(P_0.Position.X - P_1.End.X, P_1.Position.X - P_0.End.X), 0f);
		float num2 = Mathf.Max(Mathf.Max(P_0.Position.Y - P_1.End.Y, P_1.Position.Y - P_0.End.Y), 0f);
		if (num <= 0f && num2 <= 0f)
		{
			return -20f;
		}
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	private Type521_C Method3902_a(float P_0)
	{
		Type521_C result = null;
		float num = (Type976_p.IsMobile ? (P_0 * 1.7f) : P_0);
		foreach (Type521_C item in field4599_A)
		{
			float num2 = base.Ctx.MouseScreen.DistanceTo(Method3882_a(item));
			if (num2 <= num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	private float Method3903_A(Vector3 P_0)
	{
		return Mathf.Lerp(6f, 26f, Mathf.Clamp((base.Ctx.Method628_a(P_0).X - field4613_G) / field4614_g, 0f, 1f));
	}

	public void Method3904_C(Type521_C P_0)
	{
		if (State == Stage.Play && P_0 != null && Selected != P_0)
		{
			Selected = P_0;
			Settle01 = (P_0.field4651_B ? 1f : 0f);
			field4617_d = false;
			field4611_F = 0f;
			Type86_g right = base.Ctx.Hands.Right;
			right.Method799_A(Method3881_A(P_0) + Vector3.Up * 0.0006f);
			right.Method802_A(0.0008f);
			right.field901_C = 0.5f;
			field4602_A?.Method3951_A();
			Method3908_d();
		}
	}

	public void Method3905_A(Knob P_0, int P_1)
	{
		if (State != Stage.Play || P_1 == 0)
		{
			return;
		}
		int num;
		int num2;
		switch (P_0)
		{
		case Knob.Volt:
			if (AutoVolt)
			{
				Method3910_A(Type870_c.Method6855_b("Volt/Div sudah AUTO"));
				return;
			}
			num = Volt;
			num2 = (Volt = Mathf.Clamp(Volt + P_1, 0, field4569_A.Length - 1));
			break;
		case Knob.Time:
			if (AutoTime)
			{
				Method3910_A(Type870_c.Method6855_b("Time/Div sudah AUTO"));
				return;
			}
			num = Time;
			num2 = (Time = Mathf.Clamp(Time + P_1, 0, field4570_a.Length - 1));
			break;
		default:
			if (!NeedsTrigger)
			{
				return;
			}
			num = Trigger;
			num2 = (Trigger = Mathf.Clamp(Trigger + P_1, -3, 3));
			break;
		}
		if (num == num2)
		{
			base.Ctx.Method663_A("ui_error", -14f);
			return;
		}
		base.Ctx.Method663_A("tool_select", -9f, P_0 switch
		{
			Knob.Time => 1.05f, 
			Knob.Volt => 1.2f, 
			_ => 0.9f, 
		});
		Type521_C selected = Selected;
		if (selected != null && !selected.field4651_B)
		{
			Settle01 = 0f;
		}
		field4603_A?.Method4032_A();
		Method3908_d();
	}

	private void Method3906_B(float P_0)
	{
		Type521_C selected = Selected;
		if (selected == null)
		{
			return;
		}
		Type86_g right = base.Ctx.Hands.Right;
		Vector3 vector = Method3881_A(selected) + Vector3.Up * 0.0006f;
		right.Method799_A(vector);
		if (!field4617_d)
		{
			field4611_F += P_0;
			if (right.Tip.DistanceTo(vector) > 0.006f && field4611_F < 0.4f)
			{
				return;
			}
			field4617_d = true;
			base.Ctx.Method659_A(Method3881_A(selected), 5);
			base.Ctx.Method663_A("probe_touch", -5f, 1.05f);
		}
		if (!selected.field4651_B && Readable)
		{
			Settle01 += P_0 / field4606_c;
			if (!(Settle01 < 1f))
			{
				Settle01 = 1f;
				selected.field4651_B = true;
				selected.field4655_A = 1f;
				base.Ctx.Method663_A("multimeter_beep", -6f, 1.15f);
				base.Ctx.Method663_A("pen_scribble", -14f);
				field4602_A?.Method3951_A();
				Method3908_d();
			}
		}
	}

	public string Method3907_D()
	{
		List<string> list = new List<string>();
		if (!VoltOk)
		{
			list.Add((PeakDiv < 1.2f) ? Type870_c.Method6855_b("terlalu pendek") : Type870_c.Method6855_b("terlalu tinggi"));
		}
		if (!TimeOk)
		{
			list.Add((Waves > 5f) ? Type870_c.Method6855_b("terlalu rapat") : Type870_c.Method6855_b("terlalu renggang"));
		}
		if (!Locked)
		{
			list.Add(Type870_c.Method6855_b("gelombangnya lari"));
		}
		return string.Join(", ", list);
	}

	private void Method3908_d()
	{
		int num = field4599_A.Count((Type521_C P_0) => P_0.field4651_B);
		string text = Type870_c.Method6859_A("Titik dilihat: {0}/{1}", num, field4599_A.Count);
		if (Selected != null && Hints)
		{
			string text2 = Method3907_D();
			text = text + "  ·  " + Selected.field4646_A + ": " + ((text2.Length > 0) ? BenchHud.Method874_A(text2, Type1419_p.field13950_h) : ((Verdicts && Selected.field4651_B) ? Method3909_c(Selected) : BenchHud.Method874_A(Type870_c.Method6855_b("terbaca"), Type1419_p.field13945_F)));
		}
		base.Ctx.Hud.Method918_b(text);
	}

	public string Method3909_c(Type521_C P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		if (!P_0.field4649_A)
		{
			return BenchHud.Method874_A(Type870_c.Method6855_b("sama dengan Skema, tahap ini sehat"), Type1419_p.field13945_F);
		}
		int num = field4599_A.IndexOf(P_0);
		Type521_C type521_C = ((num > 0) ? field4599_A[num - 1] : null);
		if (type521_C == null)
		{
			return BenchHud.Method874_A(Type870_c.Method6855_b("beda dari Skema"), Type1419_p.field13947_G);
		}
		if (type521_C.field4651_B && !type521_C.field4649_A)
		{
			return BenchHud.Method874_A(Type870_c.Method6859_A("beda, padahal {0} masih sehat: di sinilah rusaknya", type521_C.field4646_A), Type1419_p.field13947_G);
		}
		if (type521_C.field4651_B)
		{
			return BenchHud.Method874_A(Type870_c.Method6859_A("beda, tapi {0} sudah beda juga: rusaknya lebih awal", type521_C.field4646_A), Type1419_p.field13950_h);
		}
		return BenchHud.Method874_A(Type870_c.Method6859_A("beda dari Skema. Lihat {0}: kalau sehat, di sinilah rusaknya", type521_C.field4646_A), Type1419_p.field13950_h);
	}

	private void Method3910_A(string P_0, Type521_C P_1 = null)
	{
		if (!(field4610_e > 0f))
		{
			field4610_e = 0.5f;
			if (P_1 != null)
			{
				base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, Method3881_A(P_1) + Vector3.Up * 0.004f, 30);
			}
			else
			{
				base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, null, 32);
			}
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public void Method3911_E()
	{
		Method3912_D(Selected);
	}

	private void Method3912_D(Type521_C P_0)
	{
		if (State == Stage.Play)
		{
			if (P_0 == null)
			{
				Method3910_A(Type870_c.Method6855_b("Tempel probe di titik uji dulu"));
			}
			else if (P_0.field4652_b)
			{
				Method3910_A(Type870_c.Method6855_b("Titik ini sudah dicoret"), P_0);
			}
			else if (!P_0.field4651_B)
			{
				Method3910_A((P_0 != Selected) ? Type870_c.Method6855_b("Tempel probe di sini dulu") : (Readable ? Type870_c.Method6855_b("Tunggu sebentar...") : Type870_c.Method6855_b("Gelombangnya belum terbaca")), P_0);
			}
			else if (P_0.field4650_a)
			{
				Method3914_E(P_0);
			}
			else
			{
				Method3913_d(P_0);
			}
		}
	}

	private void Method3913_d(Type521_C P_0)
	{
		WrongMarks++;
		P_0.field4652_b = true;
		P_0.field4655_A = 1f;
		base.Ctx.Method656_A(Hit.Miss, Method3881_A(P_0) + Vector3.Up * 0.004f, Type870_c.Method6855_b("BUKAN ITU!"));
		if (field4602_A != null)
		{
			Type1419_p.Method14090_a(field4602_A, 8f, 0.28f);
		}
		field4602_A?.Method3951_A();
		base.Ctx.Hud.Method919_C(P_0.field4649_A ? Type870_c.Method6859_A("Di {0} sinyalnya memang rusak, tapi sudah rusak {1} titik itu. Cari titik {2} yang bentuknya lain.", P_0.field4646_A, BenchHud.Method874_A(Type870_c.Method6855_b("sebelum"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("pertama"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("Bentuk di {0} {1} dengan kartu Skema: tahap itu sehat. Lanjut ke titik berikutnya.", P_0.field4646_A, BenchHud.Method874_A(Type870_c.Method6861_a("scope", "sama"), Type1419_p.field13945_F)));
		if (WrongMarks >= 3)
		{
			Type521_C culprit = Culprit;
			culprit.field4651_B = true;
			Method3915_A(culprit, 0.15f, Type870_c.Method6859_A("Ternyata {0}!", culprit.field4646_A), Type1419_p.field13950_h, false);
		}
	}

	private void Method3914_E(Type521_C P_0)
	{
		bool flag = field4605_A == null && base.Elapsed > field4615_H;
		float num = Mathf.Max(0.15f, (flag ? 0.9f : 1f) - 0.3f * (float)WrongMarks);
		Method3915_A(P_0, num, Type870_c.Method6855_b("KETEMU!"), Type1419_p.field13945_F, true);
	}

	private void Method3915_A(Type521_C P_0, float P_1, string P_2, Color P_3, bool P_4)
	{
		State = Stage.Done;
		field4608_d = P_1;
		field4607_D = 2.35f;
		field4618_E = false;
		field4619_B = P_0;
		Hover = null;
		Selected = P_0;
		P_0.field4653_C = true;
		P_0.field4655_A = 1f;
		field4602_A?.Method3951_A();
		field4603_A?.Method4032_A();
		base.Ctx.Hud.Method915_a(P_2, P_3);
		if (P_4)
		{
			base.Ctx.Method663_A("quiz_correct");
			base.Ctx.Method660_A(Method3881_A(P_0) + Vector3.Up * 0.003f, new Color("#FFF1C2"), 0.045f);
		}
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Diagnosis: {0}", BenchHud.Method874_A(Type870_c.Method6855_b(base.Ctx.Ticket.Fault?.Diagnosis ?? Type870_c.Method6860_d("Kerusakan ditemukan.")), Type1419_p.field13943_E)));
		Type86_g right = base.Ctx.Hands.Right;
		right.Method802_A(0f);
		right.field901_C = 1f;
		right.Method799_A(Method3881_A(P_0) + new Vector3(0.006f, 0.009f, 0.006f));
		field4605_A?.Method5795_a();
	}

	private void Method3916_e()
	{
		field4618_E = true;
		Type86_g right = base.Ctx.Hands.Right;
		if (field4601_a == null || !GodotObject.IsInstanceValid(field4601_a) || field4619_B == null)
		{
			right.Method800_a(field4609_E);
			return;
		}
		Vector3 vector = base.Ctx.Method643_A(field4601_a);
		Aabb aabb = base.Ctx.Method645_B(field4601_a);
		CulpritRadius = Mathf.Clamp(Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.75f, 0.008f, 0.03f);
		CulpritText = Type870_c.Method6859_A("{0} RUSAK", Type870_c.Method6855_b(field4620_A).ToUpperInvariant());
		CulpritWorld = vector;
		base.Ctx.Method647_A(field4601_a, true, Type1419_p.field13947_G);
		base.Ctx.Method650_A(vector + Vector3.Up * 0.0006f, CulpritRadius, Type1419_p.field13947_G);
		base.Ctx.Method659_A(vector, 8, new Color("#FF8A4A"));
		base.Ctx.Method663_A("spark_zap", -12f);
		base.Ctx.Method657_a(0.12f);
		base.Ctx.Method658_A(field4616_a.Lerp((vector + Method3881_A(field4619_B)) * 0.5f, 0.65f), Mathf.Min(0.7f, field4612_f + 0.15f));
		right.Method799_A(vector + new Vector3(0.012f, 0.012f, 0.012f));
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (State != Stage.Play)
		{
			return;
		}
		if (P_0 is InputEventKey { Pressed: not false, Keycode: var keycode } inputEventKey)
		{
			if (keycode <= Key.S)
			{
				switch (keycode)
				{
				case Key.S:
					Method3905_A(Knob.Trigger, -1);
					break;
				case Key.Space:
					if (!inputEventKey.Echo)
					{
						Method3912_D(Selected);
					}
					break;
				}
			}
			else if (keycode != Key.W)
			{
				Key num = keycode - 4194319;
				if ((ulong)num <= 3uL)
				{
					switch (num)
					{
					case (Key)1L:
						Method3905_A(Knob.Volt, 1);
						break;
					case (Key)3L:
						Method3905_A(Knob.Volt, -1);
						break;
					case (Key)2L:
						Method3905_A(Knob.Time, 1);
						break;
					case Key.None:
						Method3905_A(Knob.Time, -1);
						break;
					}
				}
			}
			else
			{
				Method3905_A(Knob.Trigger, 1);
			}
		}
		else
		{
			if (!(P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton))
			{
				return;
			}
			if (inputEventMouseButton.ButtonIndex == MouseButton.Left)
			{
				Type521_C type521_C = Method3902_a(PickRadius);
				if (type521_C != null)
				{
					Method3904_C(type521_C);
				}
			}
			else if (inputEventMouseButton.ButtonIndex == MouseButton.Right)
			{
				Method3912_D(Method3902_a(PickRadius * 1.25f) ?? Selected);
			}
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field4610_e -= num;
		foreach (Type521_C item in field4599_A)
		{
			item.field4655_A = Mathf.Max(0f, item.field4655_A - num * 2.2f);
		}
		if (!GroundTouched && base.Ctx.Hands.Left.Tip.DistanceTo(GroundWorld) < 0.006f)
		{
			GroundTouched = true;
			base.Ctx.Method659_A(GroundWorld, 5);
			base.Ctx.Method663_A("probe_touch", -9f, 0.85f);
		}
		Type86_g right = base.Ctx.Hands.Right;
		if (right.ToolId == base.Step.Tool)
		{
			right.field898_a = Method3903_A(right.Target);
		}
		if (State == Stage.Done)
		{
			field4607_D -= num;
			if (!field4618_E && field4607_D <= 1.8f)
			{
				Method3916_e();
			}
			if (field4607_D <= 0f)
			{
				Method5656_A(field4608_d);
			}
			return;
		}
		Hover = (base.Ctx.MouseOverUi ? null : Method3902_a(PickRadius));
		if (Selected != null)
		{
			Method3906_B(num);
		}
		else if (Hover != null)
		{
			right.Method799_A(Method3881_A(Hover) + Vector3.Up * 0.0045f);
		}
		else if (!right.FollowMouse)
		{
			right.Method800_a(field4609_E);
		}
		field4605_A?.Method5793_A(num);
	}

	public override void Virtual_a()
	{
		field4605_A?.Method5796_B();
		if (field4604_A != null && GodotObject.IsInstanceValid(field4604_A))
		{
			field4604_A.Method4073_A();
		}
		if (field4602_A != null && GodotObject.IsInstanceValid(field4602_A))
		{
			field4602_A.Method3953_a();
		}
		if (field4603_A != null && GodotObject.IsInstanceValid(field4603_A))
		{
			field4603_A.Method4034_a();
		}
	}

	public static void Method3920_A(CanvasItem P_0, Rect2 P_1, Wave P_2, Color P_3, float P_4, float P_5 = 2f, float P_6 = 0.8f)
	{
		Vector2[] array = new Vector2[49];
		float num = P_1.Position.Y + P_1.Size.Y * 0.5f;
		float num2 = P_1.Size.Y * 0.5f * P_6;
		for (int i = 0; i <= 48; i++)
		{
			float num3 = P_5 * (float)i / 48f;
			float num4 = num3 - Mathf.Floor(num3);
			if (i == 48)
			{
				num4 = 1f;
			}
			float num5 = P_2 switch
			{
				Wave.Sine => Mathf.Sin((float)Math.PI * 2f * num4), 
				Wave.Saw => 2f * num4 - 1f, 
				_ => (num4 < 0.5f) ? 1f : (-1f), 
			};
			array[i] = new Vector2(P_1.Position.X + P_1.Size.X * (float)i / 48f, num - num5 * num2);
		}
		P_0.DrawPolyline(array, P_3, P_4, antialiased: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(23)
		{
			new MethodInfo(Type522_c.field4656_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "w", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4656_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "w", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4657_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4658_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "squares", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4659_b, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4660_C, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4661_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4662_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "want", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4663_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4664_E, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4665_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4666_F, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Rect2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4667_f, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4668_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "knob", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4669_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4670_H, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4671_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4672_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4673_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4674_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type522_c.field4675_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type522_c.field4676_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type522_c.field4677_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "shape", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "waves", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type522_c.field4656_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3884_A(VariantUtils.ConvertTo<Wave>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4656_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3885_A(VariantUtils.ConvertTo<Flaw>(in P_1[0]), VariantUtils.ConvertTo<Wave>(in P_1[1])));
			return true;
		}
		if (method == Type522_c.field4657_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3886_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type522_c.field4658_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3889_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4659_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3892_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4660_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3893_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4661_c && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4662_D && P_1.Count == 1)
		{
			Method3895_B(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4663_d && P_1.Count == 0)
		{
			Method3896_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4664_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3898_C());
			return true;
		}
		if (method == Type522_c.field4665_e && P_1.Count == 0)
		{
			Method3899_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4666_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3900_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1])));
			return true;
		}
		if (method == Type522_c.field4667_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3903_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4668_G && P_1.Count == 2)
		{
			Method3905_A(VariantUtils.ConvertTo<Knob>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4669_g && P_1.Count == 1)
		{
			Method3906_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4670_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3907_D());
			return true;
		}
		if (method == Type522_c.field4671_h && P_1.Count == 0)
		{
			Method3908_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4672_I && P_1.Count == 0)
		{
			Method3911_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4673_i && P_1.Count == 0)
		{
			Method3916_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4674_J && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4675_j && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4676_K && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type522_c.field4677_k && P_1.Count == 7)
		{
			Method3920_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<Wave>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5]), VariantUtils.ConvertTo<float>(in P_1[6]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3923_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type522_c.field4656_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3884_A(VariantUtils.ConvertTo<Wave>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4656_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3885_A(VariantUtils.ConvertTo<Flaw>(in P_1[0]), VariantUtils.ConvertTo<Wave>(in P_1[1])));
			return true;
		}
		if (method == Type522_c.field4657_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3886_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type522_c.field4658_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3889_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4659_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3892_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4660_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3893_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type522_c.field4666_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3900_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1])));
			return true;
		}
		if (method == Type522_c.field4677_k && P_1.Count == 7)
		{
			Method3920_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<Wave>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5]), VariantUtils.ConvertTo<float>(in P_1[6]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type522_c.field4656_A)
		{
			return true;
		}
		if (method == Type522_c.field4657_a)
		{
			return true;
		}
		if (method == Type522_c.field4658_B)
		{
			return true;
		}
		if (method == Type522_c.field4659_b)
		{
			return true;
		}
		if (method == Type522_c.field4660_C)
		{
			return true;
		}
		if (method == Type522_c.field4661_c)
		{
			return true;
		}
		if (method == Type522_c.field4662_D)
		{
			return true;
		}
		if (method == Type522_c.field4663_d)
		{
			return true;
		}
		if (method == Type522_c.field4664_E)
		{
			return true;
		}
		if (method == Type522_c.field4665_e)
		{
			return true;
		}
		if (method == Type522_c.field4666_F)
		{
			return true;
		}
		if (method == Type522_c.field4667_f)
		{
			return true;
		}
		if (method == Type522_c.field4668_G)
		{
			return true;
		}
		if (method == Type522_c.field4669_g)
		{
			return true;
		}
		if (method == Type522_c.field4670_H)
		{
			return true;
		}
		if (method == Type522_c.field4671_h)
		{
			return true;
		}
		if (method == Type522_c.field4672_I)
		{
			return true;
		}
		if (method == Type522_c.field4673_i)
		{
			return true;
		}
		if (method == Type522_c.field4674_J)
		{
			return true;
		}
		if (method == Type522_c.field4675_j)
		{
			return true;
		}
		if (method == Type522_c.field4676_K)
		{
			return true;
		}
		if (method == Type522_c.field4677_k)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type523_D.field4678_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type523_D.field4679_a)
		{
			WrongMarks = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4680_B)
		{
			ScopeLevel = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4681_b)
		{
			Shape = VariantUtils.ConvertTo<Wave>(in value);
			return true;
		}
		if (name == Type523_D.field4682_C)
		{
			Fault = VariantUtils.ConvertTo<Flaw>(in value);
			return true;
		}
		if (name == Type523_D.field4685_d)
		{
			Volt = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4686_E)
		{
			Time = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4687_e)
		{
			Trigger = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4688_F)
		{
			VoltGoal = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4689_f)
		{
			TimeGoal = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type523_D.field4690_G)
		{
			Amp = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4691_g)
		{
			Period = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4692_H)
		{
			AutoTime = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4693_h)
		{
			AutoVolt = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4694_I)
		{
			Ghost = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4695_i)
		{
			Verdicts = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4696_J)
		{
			NeedsTrigger = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4697_j)
		{
			Hints = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4698_K)
		{
			Severity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4699_k)
		{
			Unsteady = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4700_L)
		{
			Settle01 = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4701_l)
		{
			GroundWorld = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type523_D.field4702_M)
		{
			GroundTouched = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4711_q)
		{
			CulpritText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type523_D.field4712_R)
		{
			CulpritRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4716_T)
		{
			field4600_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type523_D.field4717_t)
		{
			field4601_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type523_D.field4718_U)
		{
			field4602_A = VariantUtils.ConvertTo<Type526_E>(in value);
			return true;
		}
		if (name == Type523_D.field4719_u)
		{
			field4603_A = VariantUtils.ConvertTo<Type539_I>(in value);
			return true;
		}
		if (name == Type523_D.field4720_V)
		{
			field4604_A = VariantUtils.ConvertTo<Type548_J>(in value);
			return true;
		}
		if (name == Type523_D.field4721_v)
		{
			field4606_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4722_W)
		{
			field4607_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4723_w)
		{
			field4608_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4724_X)
		{
			field4609_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4725_x)
		{
			field4610_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4726_Y)
		{
			field4611_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4727_y)
		{
			field4612_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4728_Z)
		{
			field4613_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4729_z)
		{
			field4614_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4730_aA)
		{
			field4615_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type523_D.field4731_aa)
		{
			field4616_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type523_D.field4732_aB)
		{
			field4617_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4733_ab)
		{
			field4618_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type523_D.field4734_aC)
		{
			field4620_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type523_D.field4678_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type523_D.field4679_a)
		{
			from = WrongMarks;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type523_D.field4680_B)
		{
			from = ScopeLevel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type523_D.field4681_b)
		{
			value = VariantUtils.CreateFrom<Wave>(Shape);
			return true;
		}
		if (name == Type523_D.field4682_C)
		{
			value = VariantUtils.CreateFrom<Flaw>(Fault);
			return true;
		}
		string from2;
		if (name == Type523_D.field4683_c)
		{
			from2 = ShapeName;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type523_D.field4684_D)
		{
			from2 = FlawName;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type523_D.field4685_d)
		{
			from = Volt;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type523_D.field4686_E)
		{
			from = Time;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type523_D.field4687_e)
		{
			from = Trigger;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type523_D.field4688_F)
		{
			from = VoltGoal;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type523_D.field4689_f)
		{
			from = TimeGoal;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from3;
		if (name == Type523_D.field4690_G)
		{
			from3 = Amp;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4691_g)
		{
			from3 = Period;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		bool from4;
		if (name == Type523_D.field4692_H)
		{
			from4 = AutoTime;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4693_h)
		{
			from4 = AutoVolt;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4694_I)
		{
			from4 = Ghost;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4695_i)
		{
			from4 = Verdicts;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4696_J)
		{
			from4 = NeedsTrigger;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4697_j)
		{
			from4 = Hints;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4698_K)
		{
			from3 = Severity;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4699_k)
		{
			from3 = Unsteady;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4700_L)
		{
			from3 = Settle01;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4701_l)
		{
			value = VariantUtils.CreateFrom<Vector3>(GroundWorld);
			return true;
		}
		if (name == Type523_D.field4702_M)
		{
			from4 = GroundTouched;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4703_m)
		{
			value = VariantUtils.CreateFrom<Type539_I>(Panel);
			return true;
		}
		if (name == Type523_D.field4704_N)
		{
			value = VariantUtils.CreateFrom<Type526_E>(Card);
			return true;
		}
		if (name == Type523_D.field4705_n)
		{
			from3 = PeakDiv;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4706_O)
		{
			from3 = Waves;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4707_o)
		{
			from4 = VoltOk;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4708_P)
		{
			from4 = TimeOk;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4709_p)
		{
			from4 = Locked;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4710_Q)
		{
			from4 = Readable;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4711_q)
		{
			from2 = CulpritText;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type523_D.field4712_R)
		{
			from3 = CulpritRadius;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4713_r)
		{
			from4 = ShowGhost;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type523_D.field4714_S)
		{
			from2 = PartName;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type523_D.field4715_s)
		{
			from3 = PickRadius;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type523_D.field4716_T)
		{
			value = VariantUtils.CreateFrom(in field4600_A);
			return true;
		}
		if (name == Type523_D.field4717_t)
		{
			value = VariantUtils.CreateFrom(in field4601_a);
			return true;
		}
		if (name == Type523_D.field4718_U)
		{
			value = VariantUtils.CreateFrom(in field4602_A);
			return true;
		}
		if (name == Type523_D.field4719_u)
		{
			value = VariantUtils.CreateFrom(in field4603_A);
			return true;
		}
		if (name == Type523_D.field4720_V)
		{
			value = VariantUtils.CreateFrom(in field4604_A);
			return true;
		}
		if (name == Type523_D.field4721_v)
		{
			value = VariantUtils.CreateFrom(in field4606_c);
			return true;
		}
		if (name == Type523_D.field4722_W)
		{
			value = VariantUtils.CreateFrom(in field4607_D);
			return true;
		}
		if (name == Type523_D.field4723_w)
		{
			value = VariantUtils.CreateFrom(in field4608_d);
			return true;
		}
		if (name == Type523_D.field4724_X)
		{
			value = VariantUtils.CreateFrom(in field4609_E);
			return true;
		}
		if (name == Type523_D.field4725_x)
		{
			value = VariantUtils.CreateFrom(in field4610_e);
			return true;
		}
		if (name == Type523_D.field4726_Y)
		{
			value = VariantUtils.CreateFrom(in field4611_F);
			return true;
		}
		if (name == Type523_D.field4727_y)
		{
			value = VariantUtils.CreateFrom(in field4612_f);
			return true;
		}
		if (name == Type523_D.field4728_Z)
		{
			value = VariantUtils.CreateFrom(in field4613_G);
			return true;
		}
		if (name == Type523_D.field4729_z)
		{
			value = VariantUtils.CreateFrom(in field4614_g);
			return true;
		}
		if (name == Type523_D.field4730_aA)
		{
			value = VariantUtils.CreateFrom(in field4615_H);
			return true;
		}
		if (name == Type523_D.field4731_aa)
		{
			value = VariantUtils.CreateFrom(in field4616_a);
			return true;
		}
		if (name == Type523_D.field4732_aB)
		{
			value = VariantUtils.CreateFrom(in field4617_d);
			return true;
		}
		if (name == Type523_D.field4733_ab)
		{
			value = VariantUtils.CreateFrom(in field4618_E);
			return true;
		}
		if (name == Type523_D.field4734_aC)
		{
			value = VariantUtils.CreateFrom(in field4620_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type523_D.field4678_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4679_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4680_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4681_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4682_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type523_D.field4683_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type523_D.field4684_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4685_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4686_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4687_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4688_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type523_D.field4689_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4690_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4691_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4692_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4693_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4694_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4695_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4696_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4697_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4698_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4699_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4700_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type523_D.field4701_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4702_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4703_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4704_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4705_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4706_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4707_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4708_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4709_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4710_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4716_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4717_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4718_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4719_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type523_D.field4720_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4721_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4722_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4723_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4724_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4725_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4726_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4727_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4728_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4729_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4730_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type523_D.field4731_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4732_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4733_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type523_D.field4734_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type523_D.field4711_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4712_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type523_D.field4713_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type523_D.field4714_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type523_D.field4715_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type523_D.field4678_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type523_D.field4679_a, Variant.From<int>(WrongMarks));
		P_0.AddProperty(Type523_D.field4680_B, Variant.From<int>(ScopeLevel));
		P_0.AddProperty(Type523_D.field4681_b, Variant.From<Wave>(Shape));
		P_0.AddProperty(Type523_D.field4682_C, Variant.From<Flaw>(Fault));
		P_0.AddProperty(Type523_D.field4685_d, Variant.From<int>(Volt));
		P_0.AddProperty(Type523_D.field4686_E, Variant.From<int>(Time));
		P_0.AddProperty(Type523_D.field4687_e, Variant.From<int>(Trigger));
		P_0.AddProperty(Type523_D.field4688_F, Variant.From<int>(VoltGoal));
		P_0.AddProperty(Type523_D.field4689_f, Variant.From<int>(TimeGoal));
		P_0.AddProperty(Type523_D.field4690_G, Variant.From<float>(Amp));
		P_0.AddProperty(Type523_D.field4691_g, Variant.From<float>(Period));
		P_0.AddProperty(Type523_D.field4692_H, Variant.From<bool>(AutoTime));
		P_0.AddProperty(Type523_D.field4693_h, Variant.From<bool>(AutoVolt));
		P_0.AddProperty(Type523_D.field4694_I, Variant.From<bool>(Ghost));
		P_0.AddProperty(Type523_D.field4695_i, Variant.From<bool>(Verdicts));
		P_0.AddProperty(Type523_D.field4696_J, Variant.From<bool>(NeedsTrigger));
		P_0.AddProperty(Type523_D.field4697_j, Variant.From<bool>(Hints));
		P_0.AddProperty(Type523_D.field4698_K, Variant.From<float>(Severity));
		P_0.AddProperty(Type523_D.field4699_k, Variant.From<float>(Unsteady));
		P_0.AddProperty(Type523_D.field4700_L, Variant.From<float>(Settle01));
		P_0.AddProperty(Type523_D.field4701_l, Variant.From<Vector3>(GroundWorld));
		P_0.AddProperty(Type523_D.field4702_M, Variant.From<bool>(GroundTouched));
		P_0.AddProperty(Type523_D.field4711_q, Variant.From<string>(CulpritText));
		P_0.AddProperty(Type523_D.field4712_R, Variant.From<float>(CulpritRadius));
		P_0.AddProperty(Type523_D.field4716_T, Variant.From(in field4600_A));
		P_0.AddProperty(Type523_D.field4717_t, Variant.From(in field4601_a));
		P_0.AddProperty(Type523_D.field4718_U, Variant.From(in field4602_A));
		P_0.AddProperty(Type523_D.field4719_u, Variant.From(in field4603_A));
		P_0.AddProperty(Type523_D.field4720_V, Variant.From(in field4604_A));
		P_0.AddProperty(Type523_D.field4721_v, Variant.From(in field4606_c));
		P_0.AddProperty(Type523_D.field4722_W, Variant.From(in field4607_D));
		P_0.AddProperty(Type523_D.field4723_w, Variant.From(in field4608_d));
		P_0.AddProperty(Type523_D.field4724_X, Variant.From(in field4609_E));
		P_0.AddProperty(Type523_D.field4725_x, Variant.From(in field4610_e));
		P_0.AddProperty(Type523_D.field4726_Y, Variant.From(in field4611_F));
		P_0.AddProperty(Type523_D.field4727_y, Variant.From(in field4612_f));
		P_0.AddProperty(Type523_D.field4728_Z, Variant.From(in field4613_G));
		P_0.AddProperty(Type523_D.field4729_z, Variant.From(in field4614_g));
		P_0.AddProperty(Type523_D.field4730_aA, Variant.From(in field4615_H));
		P_0.AddProperty(Type523_D.field4731_aa, Variant.From(in field4616_a));
		P_0.AddProperty(Type523_D.field4732_aB, Variant.From(in field4617_d));
		P_0.AddProperty(Type523_D.field4733_ab, Variant.From(in field4618_E));
		P_0.AddProperty(Type523_D.field4734_aC, Variant.From(in field4620_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type523_D.field4678_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type523_D.field4679_a, out var value2))
		{
			WrongMarks = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4680_B, out var value3))
		{
			ScopeLevel = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4681_b, out var value4))
		{
			Shape = value4.As<Wave>();
		}
		if (P_0.TryGetProperty(Type523_D.field4682_C, out var value5))
		{
			Fault = value5.As<Flaw>();
		}
		if (P_0.TryGetProperty(Type523_D.field4685_d, out var value6))
		{
			Volt = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4686_E, out var value7))
		{
			Time = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4687_e, out var value8))
		{
			Trigger = value8.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4688_F, out var value9))
		{
			VoltGoal = value9.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4689_f, out var value10))
		{
			TimeGoal = value10.As<int>();
		}
		if (P_0.TryGetProperty(Type523_D.field4690_G, out var value11))
		{
			Amp = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4691_g, out var value12))
		{
			Period = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4692_H, out var value13))
		{
			AutoTime = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4693_h, out var value14))
		{
			AutoVolt = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4694_I, out var value15))
		{
			Ghost = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4695_i, out var value16))
		{
			Verdicts = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4696_J, out var value17))
		{
			NeedsTrigger = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4697_j, out var value18))
		{
			Hints = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4698_K, out var value19))
		{
			Severity = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4699_k, out var value20))
		{
			Unsteady = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4700_L, out var value21))
		{
			Settle01 = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4701_l, out var value22))
		{
			GroundWorld = value22.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type523_D.field4702_M, out var value23))
		{
			GroundTouched = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4711_q, out var value24))
		{
			CulpritText = value24.As<string>();
		}
		if (P_0.TryGetProperty(Type523_D.field4712_R, out var value25))
		{
			CulpritRadius = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4716_T, out var value26))
		{
			field4600_A = value26.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type523_D.field4717_t, out var value27))
		{
			field4601_a = value27.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type523_D.field4718_U, out var value28))
		{
			field4602_A = value28.As<Type526_E>();
		}
		if (P_0.TryGetProperty(Type523_D.field4719_u, out var value29))
		{
			field4603_A = value29.As<Type539_I>();
		}
		if (P_0.TryGetProperty(Type523_D.field4720_V, out var value30))
		{
			field4604_A = value30.As<Type548_J>();
		}
		if (P_0.TryGetProperty(Type523_D.field4721_v, out var value31))
		{
			field4606_c = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4722_W, out var value32))
		{
			field4607_D = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4723_w, out var value33))
		{
			field4608_d = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4724_X, out var value34))
		{
			field4609_E = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4725_x, out var value35))
		{
			field4610_e = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4726_Y, out var value36))
		{
			field4611_F = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4727_y, out var value37))
		{
			field4612_f = value37.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4728_Z, out var value38))
		{
			field4613_G = value38.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4729_z, out var value39))
		{
			field4614_g = value39.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4730_aA, out var value40))
		{
			field4615_H = value40.As<float>();
		}
		if (P_0.TryGetProperty(Type523_D.field4731_aa, out var value41))
		{
			field4616_a = value41.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type523_D.field4732_aB, out var value42))
		{
			field4617_d = value42.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4733_ab, out var value43))
		{
			field4618_E = value43.As<bool>();
		}
		if (P_0.TryGetProperty(Type523_D.field4734_aC, out var value44))
		{
			field4620_A = value44.As<string>();
		}
	}
}
