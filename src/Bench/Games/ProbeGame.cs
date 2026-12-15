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
using ServisJaya;

namespace Recovered_f;

[Type730_o(StepKind.Probe)]
[ScriptPath("res://src/Bench/Games/ProbeGame.cs")]
public class ProbeGame : MiniGame
{
	public sealed class Type450_A
	{
		public int field3740_A;

		public string field3741_A;

		public Node3D field3742_A;

		public Vector3 field3743_A;

		public float field3744_A;

		public float field3745_a;

		public float field3746_B;

		public bool field3747_A;

		public bool field3748_a;

		public bool field3749_B;

		public bool field3750_b;

		public bool field3751_C;

		public Vector2 field3752_A = Vector2.Right;

		internal float field3753_b;

		public float Deviation
		{
			get
			{
				if (!(field3744_A > 0.0001f))
				{
					return 0f;
				}
				return field3746_B / field3744_A - 1f;
			}
		}
	}

	public enum Stage
	{
		Play,
		Done
	}

	public class Type452_B : Type733_A
	{
		public static readonly StringName field3757_A = "NominalFor";

		public static readonly StringName field3758_a = "Volt";

		public static readonly StringName field3759_B = "NominalText";

		public static readonly StringName field3760_b = "Percent";

		public static readonly StringName field3761_C = "Begin";

		public static readonly StringName field3762_c = "BuildPoints";

		public static readonly StringName field3763_D = "FindCulprit";

		public static readonly StringName field3764_d = "FindGround";

		public static readonly StringName field3765_E = "ChooseTagSides";

		public static readonly StringName field3766_e = "Gap";

		public static readonly StringName field3767_F = "Show";

		public static readonly StringName field3768_f = "YawAt";

		public static readonly StringName field3769_G = "UpdateMeasure";

		public static readonly StringName field3770_g = "UpdateStatus";

		public static readonly StringName field3771_H = "UpdateHeld";

		public static readonly StringName field3772_h = "TakeHint";

		public static readonly StringName field3773_I = "MarkCurrent";

		public static readonly StringName field3774_i = "RevealCulprit";

		public static readonly StringName field3775_J = "ChooseBadgeSide";

		public static readonly StringName field3776_j = "OnInput";

		public static readonly StringName field3777_K = "Tick";

		public static readonly StringName field3778_k = "End";
	}

	public class Type453_b : Type734_a
	{
		public static readonly StringName field3779_A = "State";

		public static readonly StringName field3780_a = "WrongMarks";

		public static readonly StringName field3781_B = "MeterLevel";

		public static readonly StringName field3782_b = "Settle01";

		public static readonly StringName field3783_C = "GroundWorld";

		public static readonly StringName field3784_c = "GroundTouched";

		public static readonly StringName field3785_D = "Card";

		public static readonly StringName field3786_d = "CulpritText";

		public static readonly StringName field3787_E = "CulpritRadius";

		public static readonly StringName field3788_e = "CulpritDir";

		public static readonly StringName field3789_F = "CardRight";

		public static readonly StringName field3790_f = "PickRadius";

		public static readonly StringName field3791_G = "CanHint";

		public static readonly StringName field3792_g = "_holder";

		public static readonly StringName field3793_H = "_culprit";

		public static readonly StringName field3794_h = "_card";

		public static readonly StringName field3795_I = "_overlay";

		public static readonly StringName field3796_i = "_settleDur";

		public static readonly StringName field3797_J = "_flicker";

		public static readonly StringName field3798_j = "_timer";

		public static readonly StringName field3799_K = "_final";

		public static readonly StringName field3800_k = "_followHeight";

		public static readonly StringName field3801_L = "_nag";

		public static readonly StringName field3802_l = "_approach";

		public static readonly StringName field3803_M = "_focusAmount";

		public static readonly StringName field3804_m = "_focusPoint";

		public static readonly StringName field3805_N = "_touching";

		public static readonly StringName field3806_n = "_revealed";

		public static readonly StringName field3807_O = "_partName";

		public static readonly StringName field3808_o = "_culpritWord";

		public static readonly StringName field3809_P = "_boardLeft";

		public static readonly StringName field3810_p = "_boardWidth";
	}

	public class Type454_C : Type735_B
	{
	}

	[CompilerGenerated]
	private Stage field3697_A;

	[CompilerGenerated]
	private int field3698_A;

	[CompilerGenerated]
	private int field3699_a = 1;

	[CompilerGenerated]
	private Type450_A field3700_A;

	[CompilerGenerated]
	private Type450_A field3701_a;

	[CompilerGenerated]
	private float field3702_A;

	[CompilerGenerated]
	private Type450_A field3703_B;

	[CompilerGenerated]
	private Vector3 field3704_A;

	[CompilerGenerated]
	private bool field3705_A;

	private readonly List<Type450_A> field3706_A = new List<Type450_A>();

	private readonly Random field3707_A = new Random();

	private Node3D field3708_A;

	private Node3D field3709_a;

	private Type450_A field3710_b;

	private Type456_q field3711_A;

	private Type464_d field3712_A;

	private Type515_g field3713_A;

	private float field3714_a;

	private float field3715_B;

	private float field3716_b = -1f;

	private float field3717_C;

	private float field3718_c;

	private float field3719_D;

	private float field3720_d;

	private float field3721_E;

	private Vector3 field3722_a;

	private bool field3723_a;

	private bool field3724_B;

	private string field3725_A = Type870_c.Method6860_d("Komponen");

	private string field3726_a;

	private const float field3727_e = 3f;

	private const float field3728_F = 2.35f;

	private const float field3729_f = 0.55f;

	[CompilerGenerated]
	private Vector3? field3730_A;

	[CompilerGenerated]
	private string field3731_B = "";

	[CompilerGenerated]
	private float field3732_G;

	[CompilerGenerated]
	private Vector2 field3733_A = Vector2.Up;

	private const float field3734_g = 0.034f;

	private const float field3735_H = 9f;

	private float field3736_h;

	private float field3737_I;

	public const int field3738_B = 2;

	private Type450_A field3739_C;

	public IReadOnlyList<Type450_A> Points => field3706_A;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field3697_A;
		}
		[CompilerGenerated]
		private set
		{
			field3697_A = value;
		}
	}

	public int WrongMarks
	{
		[CompilerGenerated]
		get
		{
			return field3698_A;
		}
		[CompilerGenerated]
		private set
		{
			field3698_A = value;
		}
	}

	public int MeterLevel
	{
		[CompilerGenerated]
		get
		{
			return field3699_a;
		}
		[CompilerGenerated]
		private set
		{
			field3699_a = value;
		}
	}

	public Type450_A Hover
	{
		[CompilerGenerated]
		get
		{
			return field3700_A;
		}
		[CompilerGenerated]
		private set
		{
			field3700_A = value;
		}
	}

	public Type450_A Measuring
	{
		[CompilerGenerated]
		get
		{
			return field3701_a;
		}
		[CompilerGenerated]
		private set
		{
			field3701_a = value;
		}
	}

	public float Settle01
	{
		[CompilerGenerated]
		get
		{
			return field3702_A;
		}
		[CompilerGenerated]
		private set
		{
			field3702_A = value;
		}
	}

	public Type450_A Selected
	{
		[CompilerGenerated]
		get
		{
			return field3703_B;
		}
		[CompilerGenerated]
		private set
		{
			field3703_B = value;
		}
	}

	public Vector3 GroundWorld
	{
		[CompilerGenerated]
		get
		{
			return field3704_A;
		}
		[CompilerGenerated]
		private set
		{
			field3704_A = value;
		}
	}

	public bool GroundTouched
	{
		[CompilerGenerated]
		get
		{
			return field3705_A;
		}
		[CompilerGenerated]
		private set
		{
			field3705_A = value;
		}
	}

	public Type456_q Card => field3711_A;

	public Vector3? CulpritWorld
	{
		[CompilerGenerated]
		get
		{
			return field3730_A;
		}
		[CompilerGenerated]
		private set
		{
			field3730_A = value;
		}
	}

	public string CulpritText
	{
		[CompilerGenerated]
		get
		{
			return field3731_B;
		}
		[CompilerGenerated]
		private set
		{
			field3731_B = value;
		}
	}

	public float CulpritRadius
	{
		[CompilerGenerated]
		get
		{
			return field3732_G;
		}
		[CompilerGenerated]
		private set
		{
			field3732_G = value;
		}
	}

	public Vector2 CulpritDir
	{
		[CompilerGenerated]
		get
		{
			return field3733_A;
		}
		[CompilerGenerated]
		private set
		{
			field3733_A = value;
		}
	}

	public float CardRight
	{
		get
		{
			if (field3711_A == null || !GodotObject.IsInstanceValid(field3711_A) || !field3711_A.IsInsideTree())
			{
				return 0f;
			}
			return field3711_A.GetGlobalRect().End.X;
		}
	}

	private float PickRadius => Mathf.Clamp(Method5662_B(40f), 34f, 64f);

	public bool CanHint
	{
		get
		{
			if (State == Stage.Play)
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && sim.Method12131_m(base.Ctx.Ticket))
				{
					return field3706_A.Count((Type450_A P_0) => !P_0.field3748_a && !P_0.field3750_b) > 2;
				}
			}
			return false;
		}
	}

	public Vector3 Method3320_A(Type450_A P_0)
	{
		if (field3708_A == null || !GodotObject.IsInstanceValid(field3708_A))
		{
			return base.Ctx.Scene.GlobalPosition;
		}
		return field3708_A.ToGlobal(P_0.field3743_A);
	}

	public Vector2 Method3321_a(Type450_A P_0)
	{
		return base.Ctx.Method638_B(Method3320_A(P_0));
	}

	private static float[] Method3322_a(string P_0)
	{
		return P_0 switch
		{
			"radio" => new float[6] { 9f, 6f, 4.5f, 3f, 1.5f, 0.7f }, 
			"boombox" => new float[6] { 12f, 9f, 6f, 5f, 3.3f, 1.5f }, 
			"kipas" => new float[6] { 220f, 205f, 185f, 160f, 110f, 48f }, 
			"setrika" => new float[6] { 220f, 218f, 214f, 209f, 110f, 6f }, 
			"ricecooker" => new float[6] { 24f, 12f, 5f, 3.3f, 2.5f, 1.2f }, 
			"konsol" => new float[6] { 12f, 9f, 5f, 3.3f, 1.8f, 1.2f }, 
			"tv" => new float[6] { 110f, 24f, 12f, 9f, 5f, 3.3f }, 
			"laptop" => new float[6] { 19f, 12f, 5f, 3.3f, 1.8f, 1.05f }, 
			_ => new float[6] { 12f, 9f, 5f, 3.3f, 1.8f, 1.2f }, 
		};
	}

	public static string Method3323_A(float P_0)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		P_0 = Mathf.Max(0f, P_0);
		if (!(P_0 >= 99.95f))
		{
			if (!(P_0 >= 9.995f))
			{
				return P_0.ToString("0.00", invariantCulture);
			}
			return P_0.ToString("0.0", invariantCulture);
		}
		return P_0.ToString("0", invariantCulture);
	}

	public static string Method3324_a(float P_0)
	{
		return P_0.ToString("0.##", CultureInfo.InvariantCulture) + " V";
	}

	public static string Method3325_B(float P_0)
	{
		float num = Mathf.Abs(P_0) * 100f;
		string text = ((num >= 9.95f) ? num.ToString("0", CultureInfo.InvariantCulture) : num.ToString("0.0", CultureInfo.InvariantCulture));
		return ((P_0 >= 0f) ? "+" : "-") + text + "%";
	}

	public override void Virtual_A()
	{
		MeterLevel = Type841_x.Sim?.Method12176_aD("multimeter") ?? 1;
		field3708_A = base.Ctx.Scene.DeviceHolder;
		Method3327_b();
		Method3328_C();
		GroundWorld = Method3329_c();
		Type86_g left = base.Ctx.Hands.Left;
		left.Method769_A("tool_probe_black");
		left.GripBack = 0.034f;
		left.field899_B = 9f;
		left.field900_b = 0.09f;
		left.field901_C = 0.5f;
		left.Method799_A(GroundWorld);
		Type86_g right = base.Ctx.Hands.Right;
		field3718_c = Mathf.Max(0.006f, base.Ctx.Method628_a(Method3320_A(field3706_A[0])).Y + 0.007f);
		right.GripBack = 0.034f;
		right.field899_B = 9f;
		Aabb aabb = Type260_u.Method1930_C(field3708_A);
		field3736_h = base.Ctx.Method628_a(aabb.Position).X;
		field3737_I = Mathf.Max(0.01f, aabb.Size.X);
		right.field898_a = Method3337_A(right.Target);
		right.Method800_a(field3718_c);
		base.Ctx.Multimeter.Method1315_A(true);
		base.Ctx.Multimeter.Method1314_A(58f);
		base.Ctx.Multimeter.Method1312_A("----", "V");
		field3713_A = new Type515_g(base.Ctx);
		field3714_a = 0.9f / base.Prop1006_L;
		field3711_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type456_q(this));
		base.Ctx.Hud.Method928_a(false);
		field3712_A = new Type464_d(this);
		base.Ctx.Hud.World.AddChild(field3712_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Bandingkan angka di {0} dengan nilai di kartu {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("multimeter"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Skema"), Type1419_p.field13943_E)));
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Titik terukur: {0}/{1}", 0, field3706_A.Count));
		Vector3 zero = Vector3.Zero;
		foreach (Type450_A item in field3706_A)
		{
			zero += Method3320_A(item);
		}
		zero /= (float)field3706_A.Count;
		Aabb aabb2 = Type260_u.Method1930_C(field3708_A);
		float num = Mathf.Clamp((aabb2.Size.X - 0.264f) / 0.036f, 0f, 1f);
		Vector3 center = aabb2.GetCenter();
		field3722_a = zero.Lerp(new Vector3(center.X, zero.Y, center.Z), 0.6f * num);
		field3721_E = Mathf.Lerp(0.55f, 0.25f, num);
		base.Ctx.Method658_A(field3722_a, field3721_E);
		Method3330_D();
	}

	private void Method3327_b()
	{
		IReadOnlyList<Node3D> readOnlyList = base.Ctx.Method642_C("TP");
		List<(Node3D, Vector3)> list = new List<(Node3D, Vector3)>();
		foreach (Node3D item in readOnlyList)
		{
			list.Add((item, (item is MeshInstance3D) ? base.Ctx.Method643_A(item) : item.GlobalPosition));
		}
		if (list.Count == 0)
		{
			Node3D node3D = base.Ctx.Method641_b("Board");
			Aabb aabb = ((node3D != null) ? base.Ctx.Method645_B(node3D) : Type260_u.Method1930_C(field3708_A));
			for (int i = 0; i < 6; i++)
			{
				float num = 0.18f + 0.32f * (float)(i % 3);
				float num2 = ((i < 3) ? 0.3f : 0.7f);
				list.Add((null, new Vector3(aabb.Position.X + aabb.Size.X * num, aabb.End.Y, aabb.Position.Z + aabb.Size.Z * num2)));
			}
		}
		List<float> list2 = Method3322_a(base.Ctx.Device?.Id).ToList();
		base.Ctx.Rng.Method10161_A(list2);
		int num3 = base.Ctx.Fault.Method1859_b("TP");
		if (num3 < 0 || num3 >= list.Count)
		{
			num3 = base.Ctx.Rng.Next(list.Count);
		}
		bool flag = base.Ctx.Ticket.Steps.FirstOrDefault((Type1087_B P_0) => P_0.Kind == StepKind.Install)?.Target == "Fuse" || base.Ctx.Rng.Method10158_A(0.3f);
		if (base.Ctx.Ticket.Steps.Any((Type1087_B P_0) => P_0.Kind == StepKind.Strip))
		{
			flag = true;
			int num4 = num3 % list2.Count;
			int num5 = list2.IndexOf(list2.Max());
			List<float> list3 = list2;
			int index = num4;
			int index2 = num5;
			float value = list2[num5];
			float value2 = list2[num4];
			list3[index] = value;
			list2[index2] = value2;
		}
		float num6 = ((MeterLevel >= 2) ? 0.018f : 0.03f);
		int num7 = ((base.Difficulty >= 3) ? base.Ctx.Rng.Next(list.Count) : (-1));
		for (int num8 = 0; num8 < list.Count; num8++)
		{
			Type450_A type450_A = new Type450_A
			{
				field3740_A = num8,
				field3741_A = "TP" + (num8 + 1),
				field3742_A = list[num8].Item1,
				field3743_A = field3708_A.ToLocal(list[num8].Item2),
				field3744_A = list2[num8 % list2.Count],
				field3747_A = (num8 == num3)
			};
			float num9 = base.Ctx.Rng.Method10157_A(0.006f, num6) * (base.Ctx.Rng.Method10158_A(0.5f) ? 1f : (-1f));
			if (num8 == num7)
			{
				num9 = base.Ctx.Rng.Method10157_A(0.034f, 0.04f) * (float)Mathf.Sign(num9);
			}
			float num10 = ((base.Difficulty >= 4) ? base.Ctx.Rng.Method10157_A(0.56f, 0.7f) : base.Ctx.Rng.Method10157_A(0.42f, 0.58f));
			type450_A.field3745_a = (type450_A.field3747_A ? (type450_A.field3744_A * (flag ? base.Ctx.Rng.Method10157_A(0f, 0.012f) : num10)) : (type450_A.field3744_A * (1f + num9)));
			field3706_A.Add(type450_A);
		}
		if (MeterLevel < 3)
		{
			return;
		}
		List<Type450_A> list4 = field3706_A.Where((Type450_A P_0) => !P_0.field3747_A).ToList();
		base.Ctx.Rng.Method10161_A(list4);
		foreach (Type450_A item2 in list4.Take(field3706_A.Count / 2))
		{
			item2.field3748_a = true;
		}
	}

	private void Method3328_C()
	{
		if (base.Ctx.Ticket.Steps.Any((Type1087_B P_0) => P_0.Kind == StepKind.Wind))
		{
			Node3D node3D = base.Ctx.Fault.Method1864_b("Coil");
			if (node3D != null)
			{
				field3709_a = node3D;
				field3725_A = Type870_c.Method6860_d("Kumparan");
				return;
			}
		}
		if (base.Ctx.Ticket.Steps.Any((Type1087_B P_0) => P_0.Kind == StepKind.Strip))
		{
			Node3D cordBadNode = base.Ctx.Fault.CordBadNode;
			if (cordBadNode != null)
			{
				field3709_a = cordBadNode;
				field3725_A = Type870_c.Method6860_d("Kabel");
				field3726_a = Type870_c.Method6860_d("KABEL PUTUS");
				return;
			}
		}
		Type1087_B type1087_B = base.Ctx.Ticket.Steps.FirstOrDefault((Type1087_B P_0) => P_0.Kind == StepKind.Install);
		if (type1087_B != null)
		{
			Type255_t type255_t = base.Ctx.Fault.Method1875_c(type1087_B);
			field3709_a = type255_t.field2063_A ?? type255_t.field2064_a;
			field3725_A = Type1082_a.Method10206_b(type1087_B.Part)?.Name ?? field3725_A;
		}
	}

	private Vector3 Method3329_c()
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
		Aabb aabb = ((node3D2 != null) ? base.Ctx.Method645_B(node3D2) : Type260_u.Method1930_C(field3708_A));
		return new Vector3(aabb.Position.X + aabb.Size.X * 0.06f, aabb.End.Y, aabb.End.Z - aabb.Size.Z * 0.08f);
	}

	private void Method3330_D()
	{
		Vector2[] array = new Vector2[4]
		{
			Vector2.Right,
			Vector2.Left,
			Vector2.Up,
			Vector2.Down
		};
		Vector2 vector = new Vector2(132f, 30f);
		List<Rect2> list = new List<Rect2>();
		List<Vector2> list2 = field3706_A.Select(Method3321_a).ToList();
		Vector2 vector2 = base.Ctx.Method638_B(GroundWorld);
		for (int i = 0; i < field3706_A.Count; i++)
		{
			float num = float.MinValue;
			Vector2 vector3 = array[0];
			Vector2[] array2 = array;
			foreach (Vector2 vector4 in array2)
			{
				Rect2 rect = Type464_d.Method3433_A(list2[i], vector4, vector);
				float a = Method3331_A(rect, vector2) - 8f;
				for (int k = 0; k < list2.Count; k++)
				{
					if (k != i)
					{
						a = Mathf.Min(a, Method3331_A(rect, list2[k]) - 14f);
					}
				}
				foreach (Rect2 item in list)
				{
					a = Mathf.Min(a, Method3332_A(rect, item));
				}
				a = Mathf.Min(a, 60f);
				if (vector4 == Vector2.Up || vector4 == Vector2.Down)
				{
					a -= 6f;
				}
				if (a > num)
				{
					num = a;
					vector3 = vector4;
				}
			}
			field3706_A[i].field3752_A = vector3;
			list.Add(Type464_d.Method3433_A(list2[i], vector3, vector));
		}
	}

	private static float Method3331_A(Rect2 P_0, Vector2 P_1)
	{
		float num = Mathf.Max(Mathf.Max(P_0.Position.X - P_1.X, 0f), P_1.X - P_0.End.X);
		float num2 = Mathf.Max(Mathf.Max(P_0.Position.Y - P_1.Y, 0f), P_1.Y - P_0.End.Y);
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	private static float Method3332_A(Rect2 P_0, Rect2 P_1)
	{
		float num = Mathf.Max(Mathf.Max(P_0.Position.X - P_1.End.X, P_1.Position.X - P_0.End.X), 0f);
		float num2 = Mathf.Max(Mathf.Max(P_0.Position.Y - P_1.End.Y, P_1.Position.Y - P_0.End.Y), 0f);
		if (num <= 0f && num2 <= 0f)
		{
			return -20f;
		}
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	private Type450_A Method3334_b(float P_0)
	{
		Type450_A result = null;
		float num = P_0;
		foreach (Type450_A item in field3706_A)
		{
			float num2 = base.Ctx.MouseScreen.DistanceTo(Method3321_a(item));
			if (num2 <= num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	private void Method3335_B(Type450_A P_0)
	{
		if (Measuring != P_0)
		{
			Measuring = P_0;
			field3710_b = null;
			Settle01 = 0f;
			field3715_B = 0f;
			field3723_a = false;
			field3720_d = 0f;
			Selected = P_0;
			Type86_g right = base.Ctx.Hands.Right;
			right.Method799_A(Method3320_A(P_0) + Vector3.Up * 0.0006f);
			right.Method802_A(0.0008f);
			right.field901_C = 0.5f;
			field3711_A?.Method3392_A();
		}
	}

	private void Method3336_C(float P_0)
	{
		base.Ctx.Multimeter.Method1312_A(Method3323_A(P_0), "V");
	}

	private float Method3337_A(Vector3 P_0)
	{
		return Mathf.Lerp(6f, 26f, Mathf.Clamp((base.Ctx.Method628_a(P_0).X - field3736_h) / field3737_I, 0f, 1f));
	}

	private void Method3338_c(float P_0)
	{
		Type450_A measuring = Measuring;
		Type86_g right = base.Ctx.Hands.Right;
		Vector3 vector = Method3320_A(measuring) + Vector3.Up * 0.0006f;
		right.Method799_A(vector);
		if (!field3723_a)
		{
			field3720_d += P_0;
			if (right.Tip.DistanceTo(vector) > 0.006f && field3720_d < 0.4f)
			{
				return;
			}
			field3723_a = true;
			base.Ctx.Method659_A(Method3320_A(measuring), 6);
			base.Ctx.Method663_A("probe_touch", -4f, 0.95f + (float)field3707_A.NextDouble() * 0.12f);
		}
		Settle01 += P_0 / field3714_a;
		float num = Mathf.Clamp(1f - Settle01, 0f, 1f);
		field3715_B -= P_0;
		if (field3715_B <= 0f)
		{
			field3715_B = 0.055f;
			Method3336_C(measuring.field3745_a + measuring.field3744_A * (float)(field3707_A.NextDouble() * 2.0 - 1.0) * 0.6f * num * num);
		}
		if (!(Settle01 < 1f))
		{
			Measuring = null;
			field3710_b = measuring;
			bool num2 = !measuring.field3749_B;
			measuring.field3749_B = true;
			measuring.field3746_B = measuring.field3745_a;
			measuring.field3753_b = 1f;
			Method3336_C(measuring.field3746_B);
			base.Ctx.Method663_A("multimeter_beep", -4f);
			if (num2)
			{
				base.Ctx.Method663_A("pen_scribble", -14f);
			}
			base.Ctx.Method660_A(base.Ctx.Multimeter.ScreenPos + Vector3.Up * 0.002f, new Color("#BFF7C8"), 0.026f);
			Method3339_d();
			field3711_A?.Method3392_A();
		}
	}

	private void Method3339_d()
	{
		int num = field3706_A.Count((Type450_A P_0) => P_0.field3749_B);
		Type450_A selected = Selected;
		string text = ((selected != null && selected.field3749_B) ? ("  ·  " + Type870_c.Method6859_A("{0}: {1} (Skema {2})", selected.field3741_A, BenchHud.Method874_A(Method3323_A(selected.field3746_B) + " V", Type1419_p.field13943_E), Method3324_a(selected.field3744_A))) : "");
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Titik terukur: {0}/{1}", num, field3706_A.Count) + text);
	}

	private void Method3340_D(float P_0)
	{
		Type450_A type450_A = field3710_b;
		if (base.Ctx.MouseScreen.DistanceTo(Method3321_a(type450_A)) > PickRadius * 1.6f)
		{
			field3710_b = null;
			Type86_g right = base.Ctx.Hands.Right;
			right.Method802_A(0f);
			right.field901_C = 1f;
			right.Method800_a(field3718_c);
		}
		else
		{
			base.Ctx.Hands.Right.Method799_A(Method3320_A(type450_A) + Vector3.Up * 0.0006f);
		}
	}

	private void Method3341_A(string P_0, Type450_A P_1)
	{
		if (!(field3719_D > 0f))
		{
			field3719_D = 0.5f;
			if (P_1 != null)
			{
				base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, Method3320_A(P_1) + Vector3.Up * 0.004f, 30);
			}
			else
			{
				base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, null, 32);
			}
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public bool Method3343_E()
	{
		if (CanHint)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.Method12132_N(base.Ctx.Ticket))
			{
				List<Type450_A> list = (from P_0 in field3706_A
					where !P_0.field3747_A && !P_0.field3748_a && !P_0.field3750_b
					orderby P_0.field3749_B ? 1 : 0, P_0.field3740_A
					select P_0).ToList();
				int num = field3706_A.Count((Type450_A P_0) => !P_0.field3748_a && !P_0.field3750_b);
				foreach (Type450_A item in list)
				{
					if (num <= 2)
					{
						break;
					}
					item.field3748_a = true;
					item.field3753_b = 1f;
					num--;
				}
				field3711_A?.Method3392_A();
				base.Ctx.Method663_A("pen_scribble", -8f);
				base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Petunjuk sponsor: titik bertanda {0} pasti normal. Yang rusak salah satu dari {1} titik sisanya.", BenchHud.Method874_A(Type870_c.Method6861_a("uji", "AMAN"), Type1419_p.field13945_F), num));
				return true;
			}
		}
		return false;
	}

	public void Method3344_e()
	{
		Method3345_b(field3710_b ?? Measuring ?? Selected);
	}

	private void Method3345_b(Type450_A P_0)
	{
		if (State == Stage.Play)
		{
			if (P_0 == null)
			{
				Method3341_A(Type870_c.Method6855_b("Arahkan probe ke titik uji dulu"), null);
			}
			else if (P_0.field3748_a || P_0.field3750_b)
			{
				Method3341_A(Type870_c.Method6855_b("Titik ini normal"), P_0);
			}
			else if (!P_0.field3749_B)
			{
				Method3341_A((Measuring == P_0) ? Type870_c.Method6855_b("Tunggu angkanya stabil...") : Type870_c.Method6855_b("UKUR DULU!"), P_0);
			}
			else if (P_0.field3747_A)
			{
				Method3347_c(P_0);
			}
			else
			{
				Method3346_C(P_0);
			}
		}
	}

	private void Method3346_C(Type450_A P_0)
	{
		WrongMarks++;
		P_0.field3750_b = true;
		P_0.field3753_b = 1f;
		base.Ctx.Method656_A(Hit.Miss, Method3320_A(P_0) + Vector3.Up * 0.004f, Type870_c.Method6855_b("BUKAN ITU!"));
		if (field3711_A != null)
		{
			Type1419_p.Method14090_a(field3711_A, 8f, 0.28f);
		}
		field3711_A?.Method3392_A();
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} masih normal (selisih {1}). Titik yang rusak selisihnya {2} dari nilai Skema.", P_0.field3741_A, BenchHud.Method874_A(Method3325_B(P_0.Deviation), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("jauh lebih dari 5%"), Type1419_p.field13947_G)));
		if (!((float)WrongMarks < 3f))
		{
			Type450_A type450_A = field3706_A.First((Type450_A type450_A2) => type450_A2.field3747_A);
			type450_A.field3749_B = true;
			type450_A.field3746_B = type450_A.field3745_a;
			Selected = type450_A;
			Method3336_C(type450_A.field3745_a);
			Method3348_A(type450_A, 0.15f, Type870_c.Method6859_A("Ternyata {0}!", type450_A.field3741_A), Type1419_p.field13950_h, false);
		}
	}

	private void Method3347_c(Type450_A P_0)
	{
		float num = Mathf.Max(0.15f, ((!base.Primed && base.Elapsed > 25f) ? 0.9f : 1f) - 0.3f * (float)WrongMarks);
		Method3348_A(P_0, num, Type870_c.Method6855_b("KETEMU!"), Type1419_p.field13945_F, true);
	}

	private void Method3348_A(Type450_A P_0, float P_1, string P_2, Color P_3, bool P_4)
	{
		State = Stage.Done;
		field3717_C = P_1;
		field3716_b = 2.35f;
		field3724_B = false;
		field3739_C = P_0;
		Measuring = null;
		Hover = null;
		P_0.field3751_C = true;
		P_0.field3753_b = 1f;
		field3711_A?.Method3392_A();
		base.Ctx.Hud.Method915_a(P_2, P_3);
		if (P_4)
		{
			base.Ctx.Method663_A("quiz_correct");
			base.Ctx.Method660_A(Method3320_A(P_0) + Vector3.Up * 0.003f, new Color("#FFF1C2"), 0.045f);
		}
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Diagnosis: {0}", BenchHud.Method874_A(Type870_c.Method6855_b(base.Ctx.Ticket.Fault?.Diagnosis ?? Type870_c.Method6860_d("Kerusakan ditemukan.")), Type1419_p.field13943_E)));
		Type86_g right = base.Ctx.Hands.Right;
		right.Method802_A(0f);
		right.field901_C = 1f;
		field3710_b = null;
		right.Method799_A(Method3320_A(P_0) + new Vector3(0.006f, 0.009f, 0.006f));
	}

	private void Method3349_F()
	{
		field3724_B = true;
		Type86_g right = base.Ctx.Hands.Right;
		if (field3709_a == null || !GodotObject.IsInstanceValid(field3709_a) || field3739_C == null)
		{
			right.Method800_a(field3718_c);
			return;
		}
		Vector3 vector = base.Ctx.Method643_A(field3709_a);
		Aabb aabb = base.Ctx.Method645_B(field3709_a);
		CulpritRadius = Mathf.Clamp(Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.75f, 0.008f, 0.03f);
		CulpritText = ((field3726_a != null) ? Type870_c.Method6855_b(field3726_a) : Type870_c.Method6859_A("{0} RUSAK", Type870_c.Method6855_b(field3725_A).ToUpperInvariant()));
		CulpritDir = Method3350_a(vector);
		CulpritWorld = vector;
		base.Ctx.Method647_A(field3709_a, true, Type1419_p.field13947_G);
		base.Ctx.Method650_A(vector + Vector3.Up * 0.0006f, CulpritRadius, Type1419_p.field13947_G);
		base.Ctx.Method659_A(vector, 8, new Color("#FF8A4A"));
		base.Ctx.Method663_A("spark_zap", -12f);
		base.Ctx.Method657_a(0.12f);
		base.Ctx.Method658_A(field3722_a.Lerp((vector + Method3320_A(field3739_C)) * 0.5f, 0.65f), Mathf.Min(0.7f, field3721_E + 0.15f));
		right.Method799_A(vector + new Vector3(0.012f, 0.012f, 0.012f));
	}

	private Vector2 Method3350_a(Vector3 P_0)
	{
		Vector2 vector = base.Ctx.Method638_B(P_0);
		float num = CulpritRadius * base.Ctx.Method640_C(P_0);
		Vector2 vector2 = Type464_d.Method3434_A(CulpritText);
		Vector2 vector3 = new Vector2(132f, 30f);
		Vector2[] obj = new Vector2[4]
		{
			Vector2.Up,
			Vector2.Down,
			Vector2.Right,
			Vector2.Left
		};
		Vector2 result = obj[0];
		float num2 = float.MinValue;
		Vector2[] array = obj;
		foreach (Vector2 vector4 in array)
		{
			Rect2 rect = Type464_d.Method3435_A(vector, vector4, num, vector2);
			float num3 = 70f;
			foreach (Type450_A item in field3706_A)
			{
				Vector2 vector5 = Method3321_a(item);
				num3 = Mathf.Min(num3, Method3331_A(rect, vector5) - 22f);
				num3 = Mathf.Min(num3, Method3332_A(rect, Type464_d.Method3433_A(vector5, item.field3752_A, vector3)));
			}
			if (vector4 == Vector2.Left || vector4 == Vector2.Right)
			{
				num3 -= 8f;
			}
			if (num3 > num2)
			{
				num2 = num3;
				result = vector4;
			}
		}
		return result;
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (State != Stage.Play || Type767_S.Showing)
		{
			return;
		}
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && inputEventKey.Keycode == Key.Space)
		{
			Method3345_b(Hover ?? field3710_b ?? Measuring ?? Selected);
		}
		else
		{
			if (!(P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton))
			{
				return;
			}
			if (inputEventMouseButton.ButtonIndex == MouseButton.Left)
			{
				Type450_A type450_A = Method3334_b(PickRadius);
				if (type450_A != null)
				{
					Method3335_B(type450_A);
				}
			}
			else if (inputEventMouseButton.ButtonIndex == MouseButton.Right)
			{
				Method3345_b(Method3334_b(PickRadius * 1.25f) ?? field3710_b ?? Measuring);
			}
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field3719_D -= num;
		field3713_A?.Method3809_A(num, base.Elapsed);
		foreach (Type450_A item in field3706_A)
		{
			item.field3753_b = Mathf.Max(0f, item.field3753_b - num * 2.2f);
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
			right.field898_a = Method3337_A(right.Target);
		}
		if (State == Stage.Done)
		{
			field3716_b -= num;
			if (!field3724_B && field3716_b <= 1.8f)
			{
				Method3349_F();
			}
			if (field3716_b <= 0f)
			{
				Method5656_A(field3717_C);
			}
			return;
		}
		Hover = (base.Ctx.MouseOverUi ? null : Method3334_b(PickRadius));
		if (Measuring != null)
		{
			Method3338_c(num);
			return;
		}
		if (field3710_b != null)
		{
			Method3340_D(num);
			return;
		}
		Type86_g right2 = base.Ctx.Hands.Right;
		if (Hover != null)
		{
			right2.Method799_A(Method3320_A(Hover) + Vector3.Up * 0.0045f);
		}
		else if (!right2.FollowMouse)
		{
			right2.Method800_a(field3718_c);
		}
	}

	public override void Virtual_a()
	{
		if (field3712_A != null && GodotObject.IsInstanceValid(field3712_A))
		{
			field3712_A.Method3431_A();
		}
		if (field3711_A != null && GodotObject.IsInstanceValid(field3711_A))
		{
			field3711_A.Method3393_a();
		}
		field3713_A?.Method3810_A();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(22)
		{
			new MethodInfo(Type452_B.field3757_A, new PropertyInfo(Variant.Type.PackedFloat32Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "deviceId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3758_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3759_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "v", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3760_b, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "deviation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3761_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3762_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3763_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3764_d, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3765_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3766_e, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3767_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "volts", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3768_f, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3769_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3770_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3771_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3772_h, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3773_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3774_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type452_B.field3775_J, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "top", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3776_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type452_B.field3777_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type452_B.field3778_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type452_B.field3757_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float[]>(Method3322_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3758_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3323_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3759_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3324_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3760_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3325_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3761_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3762_c && P_1.Count == 0)
		{
			Method3327_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3763_D && P_1.Count == 0)
		{
			Method3328_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3764_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3329_c());
			return true;
		}
		if (method == Type452_B.field3765_E && P_1.Count == 0)
		{
			Method3330_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3766_e && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3331_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type452_B.field3767_F && P_1.Count == 1)
		{
			Method3336_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3768_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3337_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3769_G && P_1.Count == 1)
		{
			Method3338_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3770_g && P_1.Count == 0)
		{
			Method3339_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3771_H && P_1.Count == 1)
		{
			Method3340_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3772_h && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method3343_E());
			return true;
		}
		if (method == Type452_B.field3773_I && P_1.Count == 0)
		{
			Method3344_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3774_i && P_1.Count == 0)
		{
			Method3349_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3775_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3350_a(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3776_j && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3777_K && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type452_B.field3778_k && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3356_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type452_B.field3757_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float[]>(Method3322_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3758_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3323_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3759_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3324_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3760_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3325_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type452_B.field3766_e && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3331_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type452_B.field3757_A)
		{
			return true;
		}
		if (method == Type452_B.field3758_a)
		{
			return true;
		}
		if (method == Type452_B.field3759_B)
		{
			return true;
		}
		if (method == Type452_B.field3760_b)
		{
			return true;
		}
		if (method == Type452_B.field3761_C)
		{
			return true;
		}
		if (method == Type452_B.field3762_c)
		{
			return true;
		}
		if (method == Type452_B.field3763_D)
		{
			return true;
		}
		if (method == Type452_B.field3764_d)
		{
			return true;
		}
		if (method == Type452_B.field3765_E)
		{
			return true;
		}
		if (method == Type452_B.field3766_e)
		{
			return true;
		}
		if (method == Type452_B.field3767_F)
		{
			return true;
		}
		if (method == Type452_B.field3768_f)
		{
			return true;
		}
		if (method == Type452_B.field3769_G)
		{
			return true;
		}
		if (method == Type452_B.field3770_g)
		{
			return true;
		}
		if (method == Type452_B.field3771_H)
		{
			return true;
		}
		if (method == Type452_B.field3772_h)
		{
			return true;
		}
		if (method == Type452_B.field3773_I)
		{
			return true;
		}
		if (method == Type452_B.field3774_i)
		{
			return true;
		}
		if (method == Type452_B.field3775_J)
		{
			return true;
		}
		if (method == Type452_B.field3776_j)
		{
			return true;
		}
		if (method == Type452_B.field3777_K)
		{
			return true;
		}
		if (method == Type452_B.field3778_k)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type453_b.field3779_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type453_b.field3780_a)
		{
			WrongMarks = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type453_b.field3781_B)
		{
			MeterLevel = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type453_b.field3782_b)
		{
			Settle01 = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3783_C)
		{
			GroundWorld = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type453_b.field3784_c)
		{
			GroundTouched = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type453_b.field3786_d)
		{
			CulpritText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type453_b.field3787_E)
		{
			CulpritRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3788_e)
		{
			CulpritDir = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type453_b.field3792_g)
		{
			field3708_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type453_b.field3793_H)
		{
			field3709_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type453_b.field3794_h)
		{
			field3711_A = VariantUtils.ConvertTo<Type456_q>(in value);
			return true;
		}
		if (name == Type453_b.field3795_I)
		{
			field3712_A = VariantUtils.ConvertTo<Type464_d>(in value);
			return true;
		}
		if (name == Type453_b.field3796_i)
		{
			field3714_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3797_J)
		{
			field3715_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3798_j)
		{
			field3716_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3799_K)
		{
			field3717_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3800_k)
		{
			field3718_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3801_L)
		{
			field3719_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3802_l)
		{
			field3720_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3803_M)
		{
			field3721_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3804_m)
		{
			field3722_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type453_b.field3805_N)
		{
			field3723_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type453_b.field3806_n)
		{
			field3724_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type453_b.field3807_O)
		{
			field3725_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type453_b.field3808_o)
		{
			field3726_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type453_b.field3809_P)
		{
			field3736_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type453_b.field3810_p)
		{
			field3737_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type453_b.field3779_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type453_b.field3780_a)
		{
			from = WrongMarks;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type453_b.field3781_B)
		{
			from = MeterLevel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type453_b.field3782_b)
		{
			from2 = Settle01;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type453_b.field3783_C)
		{
			value = VariantUtils.CreateFrom<Vector3>(GroundWorld);
			return true;
		}
		bool from3;
		if (name == Type453_b.field3784_c)
		{
			from3 = GroundTouched;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type453_b.field3785_D)
		{
			value = VariantUtils.CreateFrom<Type456_q>(Card);
			return true;
		}
		if (name == Type453_b.field3786_d)
		{
			value = VariantUtils.CreateFrom<string>(CulpritText);
			return true;
		}
		if (name == Type453_b.field3787_E)
		{
			from2 = CulpritRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type453_b.field3788_e)
		{
			value = VariantUtils.CreateFrom<Vector2>(CulpritDir);
			return true;
		}
		if (name == Type453_b.field3789_F)
		{
			from2 = CardRight;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type453_b.field3790_f)
		{
			from2 = PickRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type453_b.field3791_G)
		{
			from3 = CanHint;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type453_b.field3792_g)
		{
			value = VariantUtils.CreateFrom(in field3708_A);
			return true;
		}
		if (name == Type453_b.field3793_H)
		{
			value = VariantUtils.CreateFrom(in field3709_a);
			return true;
		}
		if (name == Type453_b.field3794_h)
		{
			value = VariantUtils.CreateFrom(in field3711_A);
			return true;
		}
		if (name == Type453_b.field3795_I)
		{
			value = VariantUtils.CreateFrom(in field3712_A);
			return true;
		}
		if (name == Type453_b.field3796_i)
		{
			value = VariantUtils.CreateFrom(in field3714_a);
			return true;
		}
		if (name == Type453_b.field3797_J)
		{
			value = VariantUtils.CreateFrom(in field3715_B);
			return true;
		}
		if (name == Type453_b.field3798_j)
		{
			value = VariantUtils.CreateFrom(in field3716_b);
			return true;
		}
		if (name == Type453_b.field3799_K)
		{
			value = VariantUtils.CreateFrom(in field3717_C);
			return true;
		}
		if (name == Type453_b.field3800_k)
		{
			value = VariantUtils.CreateFrom(in field3718_c);
			return true;
		}
		if (name == Type453_b.field3801_L)
		{
			value = VariantUtils.CreateFrom(in field3719_D);
			return true;
		}
		if (name == Type453_b.field3802_l)
		{
			value = VariantUtils.CreateFrom(in field3720_d);
			return true;
		}
		if (name == Type453_b.field3803_M)
		{
			value = VariantUtils.CreateFrom(in field3721_E);
			return true;
		}
		if (name == Type453_b.field3804_m)
		{
			value = VariantUtils.CreateFrom(in field3722_a);
			return true;
		}
		if (name == Type453_b.field3805_N)
		{
			value = VariantUtils.CreateFrom(in field3723_a);
			return true;
		}
		if (name == Type453_b.field3806_n)
		{
			value = VariantUtils.CreateFrom(in field3724_B);
			return true;
		}
		if (name == Type453_b.field3807_O)
		{
			value = VariantUtils.CreateFrom(in field3725_A);
			return true;
		}
		if (name == Type453_b.field3808_o)
		{
			value = VariantUtils.CreateFrom(in field3726_a);
			return true;
		}
		if (name == Type453_b.field3809_P)
		{
			value = VariantUtils.CreateFrom(in field3736_h);
			return true;
		}
		if (name == Type453_b.field3810_p)
		{
			value = VariantUtils.CreateFrom(in field3737_I);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type453_b.field3779_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type453_b.field3780_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type453_b.field3781_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3782_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type453_b.field3783_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type453_b.field3784_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type453_b.field3792_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type453_b.field3793_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type453_b.field3794_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type453_b.field3785_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type453_b.field3795_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3796_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3797_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3798_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3799_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3800_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3801_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3802_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3803_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type453_b.field3804_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type453_b.field3805_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type453_b.field3806_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type453_b.field3807_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type453_b.field3808_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type453_b.field3786_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3787_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type453_b.field3788_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3789_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3790_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3809_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type453_b.field3810_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type453_b.field3791_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type453_b.field3779_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type453_b.field3780_a, Variant.From<int>(WrongMarks));
		P_0.AddProperty(Type453_b.field3781_B, Variant.From<int>(MeterLevel));
		P_0.AddProperty(Type453_b.field3782_b, Variant.From<float>(Settle01));
		P_0.AddProperty(Type453_b.field3783_C, Variant.From<Vector3>(GroundWorld));
		P_0.AddProperty(Type453_b.field3784_c, Variant.From<bool>(GroundTouched));
		P_0.AddProperty(Type453_b.field3786_d, Variant.From<string>(CulpritText));
		P_0.AddProperty(Type453_b.field3787_E, Variant.From<float>(CulpritRadius));
		P_0.AddProperty(Type453_b.field3788_e, Variant.From<Vector2>(CulpritDir));
		P_0.AddProperty(Type453_b.field3792_g, Variant.From(in field3708_A));
		P_0.AddProperty(Type453_b.field3793_H, Variant.From(in field3709_a));
		P_0.AddProperty(Type453_b.field3794_h, Variant.From(in field3711_A));
		P_0.AddProperty(Type453_b.field3795_I, Variant.From(in field3712_A));
		P_0.AddProperty(Type453_b.field3796_i, Variant.From(in field3714_a));
		P_0.AddProperty(Type453_b.field3797_J, Variant.From(in field3715_B));
		P_0.AddProperty(Type453_b.field3798_j, Variant.From(in field3716_b));
		P_0.AddProperty(Type453_b.field3799_K, Variant.From(in field3717_C));
		P_0.AddProperty(Type453_b.field3800_k, Variant.From(in field3718_c));
		P_0.AddProperty(Type453_b.field3801_L, Variant.From(in field3719_D));
		P_0.AddProperty(Type453_b.field3802_l, Variant.From(in field3720_d));
		P_0.AddProperty(Type453_b.field3803_M, Variant.From(in field3721_E));
		P_0.AddProperty(Type453_b.field3804_m, Variant.From(in field3722_a));
		P_0.AddProperty(Type453_b.field3805_N, Variant.From(in field3723_a));
		P_0.AddProperty(Type453_b.field3806_n, Variant.From(in field3724_B));
		P_0.AddProperty(Type453_b.field3807_O, Variant.From(in field3725_A));
		P_0.AddProperty(Type453_b.field3808_o, Variant.From(in field3726_a));
		P_0.AddProperty(Type453_b.field3809_P, Variant.From(in field3736_h));
		P_0.AddProperty(Type453_b.field3810_p, Variant.From(in field3737_I));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type453_b.field3779_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type453_b.field3780_a, out var value2))
		{
			WrongMarks = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type453_b.field3781_B, out var value3))
		{
			MeterLevel = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type453_b.field3782_b, out var value4))
		{
			Settle01 = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3783_C, out var value5))
		{
			GroundWorld = value5.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type453_b.field3784_c, out var value6))
		{
			GroundTouched = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type453_b.field3786_d, out var value7))
		{
			CulpritText = value7.As<string>();
		}
		if (P_0.TryGetProperty(Type453_b.field3787_E, out var value8))
		{
			CulpritRadius = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3788_e, out var value9))
		{
			CulpritDir = value9.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type453_b.field3792_g, out var value10))
		{
			field3708_A = value10.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type453_b.field3793_H, out var value11))
		{
			field3709_a = value11.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type453_b.field3794_h, out var value12))
		{
			field3711_A = value12.As<Type456_q>();
		}
		if (P_0.TryGetProperty(Type453_b.field3795_I, out var value13))
		{
			field3712_A = value13.As<Type464_d>();
		}
		if (P_0.TryGetProperty(Type453_b.field3796_i, out var value14))
		{
			field3714_a = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3797_J, out var value15))
		{
			field3715_B = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3798_j, out var value16))
		{
			field3716_b = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3799_K, out var value17))
		{
			field3717_C = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3800_k, out var value18))
		{
			field3718_c = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3801_L, out var value19))
		{
			field3719_D = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3802_l, out var value20))
		{
			field3720_d = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3803_M, out var value21))
		{
			field3721_E = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3804_m, out var value22))
		{
			field3722_a = value22.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type453_b.field3805_N, out var value23))
		{
			field3723_a = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type453_b.field3806_n, out var value24))
		{
			field3724_B = value24.As<bool>();
		}
		if (P_0.TryGetProperty(Type453_b.field3807_O, out var value25))
		{
			field3725_A = value25.As<string>();
		}
		if (P_0.TryGetProperty(Type453_b.field3808_o, out var value26))
		{
			field3726_a = value26.As<string>();
		}
		if (P_0.TryGetProperty(Type453_b.field3809_P, out var value27))
		{
			field3736_h = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type453_b.field3810_p, out var value28))
		{
			field3737_I = value28.As<float>();
		}
	}
}
