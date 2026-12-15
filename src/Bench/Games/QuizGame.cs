using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_F;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using ServisJaya;

namespace Recovered_G;

[Type730_o(StepKind.Quiz)]
[ScriptPath("res://src/Bench/Games/QuizGame.cs")]
public class QuizGame : MiniGame
{
	public enum Stage
	{
		Probe,
		Sync,
		Answer,
		Solved,
		Swap
	}

	public sealed class Type504_a
	{
		public double field4470_A;

		public int field4471_A;

		public int field4472_a;

		public int field4473_B;

		public double[] field4474_A;

		public int field4475_b;

		public string BandText
		{
			get
			{
				InlineArray4<string> buffer = default(InlineArray4<string>);
				Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 0) = Type870_c.Method6855_b(field4410_A[field4471_A]);
				Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 1) = Type870_c.Method6855_b(field4410_A[field4472_a]);
				Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 2) = Type870_c.Method6855_b(Method3712_A(field4473_B));
				Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 3) = Type870_c.Method6855_b("Emas");
				return string.Join(" - ", Type2251_K.Method19077_A<InlineArray4<string>, string>(in buffer, 4));
			}
		}
	}

	public class Type505_B : Type733_A
	{
		public static readonly StringName field4476_A = "MultiplierName";

		public static readonly StringName field4477_a = "MultiplierColor";

		public static readonly StringName field4478_B = "Value";

		public static readonly StringName field4479_b = "DigitColor";

		public static readonly StringName field4480_C = "Begin";

		public static readonly StringName field4481_c = "BuildPlaceholderJig";

		public static readonly StringName field4482_D = "StartRound";

		public static readonly StringName field4483_d = "ShowQuestion";

		public static readonly StringName field4484_E = "OpenCheatSheet";

		public static readonly StringName field4485_e = "OnSheetClosed";

		public static readonly StringName field4486_F = "ClearMarks";

		public static readonly StringName field4487_f = "Flat";

		public static readonly StringName field4488_G = "UpdateHands";

		public static readonly StringName field4489_g = "Near";

		public static readonly StringName field4490_H = "TryPlace";

		public static readonly StringName field4491_h = "Contact";

		public static readonly StringName field4492_I = "UpdateProbe";

		public static readonly StringName field4493_i = "BeginSync";

		public static readonly StringName field4494_J = "Show";

		public static readonly StringName field4495_j = "UpdateSync";

		public static readonly StringName field4496_K = "Settle";

		public static readonly StringName field4497_k = "ShowReadingStatus";

		public static readonly StringName field4498_L = "UpdateWobble";

		public static readonly StringName field4499_l = "NotYet";

		public static readonly StringName field4500_M = "OnChosen";

		public static readonly StringName field4501_m = "Wrong";

		public static readonly StringName field4502_N = "Right";

		public static readonly StringName field4503_n = "BeginSwap";

		public static readonly StringName field4504_O = "OnInput";

		public static readonly StringName field4505_o = "Tick";

		public static readonly StringName field4506_P = "End";
	}

	public class Type506_b : Type734_a
	{
		public static readonly StringName field4507_A = "State";

		public static readonly StringName field4508_a = "RoundIndex";

		public static readonly StringName field4509_B = "Panel";

		public static readonly StringName field4510_b = "LegLeft";

		public static readonly StringName field4511_C = "LegRight";

		public static readonly StringName field4512_c = "Tries";

		public static readonly StringName field4513_D = "LeftPlaced";

		public static readonly StringName field4514_d = "RightPlaced";

		public static readonly StringName field4515_E = "Reading";

		public static readonly StringName field4516_e = "CheatSheetOffered";

		public static readonly StringName field4517_F = "CheatSheetOpen";

		public static readonly StringName field4518_f = "RoundTime";

		public static readonly StringName field4519_G = "ClickRadius";

		public static readonly StringName field4520_g = "_jig";

		public static readonly StringName field4521_H = "_markL";

		public static readonly StringName field4522_h = "_markR";

		public static readonly StringName field4523_I = "_legL";

		public static readonly StringName field4524_i = "_legR";

		public static readonly StringName field4525_J = "_hoverL";

		public static readonly StringName field4526_j = "_hoverR";

		public static readonly StringName field4527_K = "_body";

		public static readonly StringName field4528_k = "_placedL";

		public static readonly StringName field4529_L = "_placedR";

		public static readonly StringName field4530_l = "_landedL";

		public static readonly StringName field4531_M = "_landedR";

		public static readonly StringName field4532_m = "_swapped";

		public static readonly StringName field4533_N = "_sparkSide";

		public static readonly StringName field4534_n = "_syncLabel";

		public static readonly StringName field4535_O = "_tries";

		public static readonly StringName field4536_o = "_meterLevel";

		public static readonly StringName field4537_P = "_pendingDisable";

		public static readonly StringName field4538_p = "_keySelected";

		public static readonly StringName field4539_Q = "_sync";

		public static readonly StringName field4540_q = "_syncDur";

		public static readonly StringName field4541_R = "_roundTime";

		public static readonly StringName field4542_r = "_timer";

		public static readonly StringName field4543_S = "_flicker";

		public static readonly StringName field4544_s = "_spark";

		public static readonly StringName field4545_T = "_wobble";

		public static readonly StringName field4546_t = "_jitter";

		public static readonly StringName field4547_U = "_disableTimer";

		public static readonly StringName field4548_u = "_nagTimer";

		public static readonly StringName field4549_V = "_pulse";

		public static readonly StringName field4550_v = "_unit";

		public static readonly StringName field4551_W = "_sheet";

		public static readonly StringName field4552_w = "_sheetSince";

		public static readonly StringName field4553_X = "_questionRound";
	}

	public class Type507_C : Type735_B
	{
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type510_d
	{
		public Node3D field4556_A;
	}

	public static readonly string[] field4410_A = new string[10]
	{
		Type870_c.Method6860_d("Hitam"),
		Type870_c.Method6860_d("Cokelat"),
		Type870_c.Method6860_d("Merah"),
		Type870_c.Method6860_d("Jingga"),
		Type870_c.Method6860_d("Kuning"),
		Type870_c.Method6860_d("Hijau"),
		Type870_c.Method6860_d("Biru"),
		Type870_c.Method6860_d("Ungu"),
		Type870_c.Method6860_d("Abu-abu"),
		Type870_c.Method6860_d("Putih")
	};

	private static readonly Color[] field4411_A = new Color[10]
	{
		new Color("#26262A"),
		new Color("#7A4A28"),
		new Color("#C8302A"),
		new Color("#E8801E"),
		new Color("#F0C621"),
		new Color("#3D9B4A"),
		new Color("#2F62C4"),
		new Color("#7E45A8"),
		new Color("#8A8D92"),
		new Color("#F1EFE6")
	};

	private static readonly Color field4412_A = new Color("#B0882A");

	private static readonly Color field4413_a = new Color("#B8BEC8");

	private static readonly int[] field4414_A = new int[12]
	{
		10, 12, 15, 18, 22, 27, 33, 39, 47, 56,
		68, 82
	};

	[CompilerGenerated]
	private Stage field4415_A;

	[CompilerGenerated]
	private int field4416_A;

	[CompilerGenerated]
	private Type218_A field4417_A;

	[CompilerGenerated]
	private string field4418_A = "";

	[CompilerGenerated]
	private bool field4419_A;

	private List<Type504_a> field4420_A = new List<Type504_a>();

	private Node3D field4421_A;

	private Node3D field4422_a;

	private Node3D field4423_B;

	private readonly List<Node3D> field4424_A = new List<Node3D>();

	private readonly List<Node3D> field4425_a = new List<Node3D>();

	private Vector3 field4426_A;

	private Vector3 field4427_a;

	private Vector3 field4428_B;

	private Vector3 field4429_b;

	private Vector3 field4430_C;

	private bool field4431_a;

	private bool field4432_B;

	private bool field4433_b;

	private bool field4434_C;

	private bool field4435_c;

	private bool field4436_D;

	private Label field4437_A;

	private Type515_g field4438_A;

	private readonly List<float> field4439_A = new List<float>();

	private readonly HashSet<int> field4440_A = new HashSet<int>();

	private readonly Random field4441_A = new Random();

	private int field4442_a;

	private int field4443_B;

	private int field4444_b = -1;

	private int field4445_C = -1;

	private float field4446_A;

	private float field4447_a;

	private float field4448_B;

	private float field4449_b;

	private float field4450_C;

	private float field4451_c;

	private float field4452_D;

	private float field4453_d;

	private float field4454_E;

	private float field4455_e;

	private float field4456_F;

	private string field4457_a = "";

	private Type511_D field4458_A;

	private ulong field4459_A;

	private const float field4460_f = 0.1f;

	private const float field4461_G = 0.07f;

	private const float field4462_g = 0.03f;

	private int field4463_c = -1;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field4415_A;
		}
		[CompilerGenerated]
		private set
		{
			field4415_A = value;
		}
	}

	public IReadOnlyList<Type504_a> Rounds => field4420_A;

	public int RoundIndex
	{
		[CompilerGenerated]
		get
		{
			return field4416_A;
		}
		[CompilerGenerated]
		private set
		{
			field4416_A = value;
		}
	}

	public Type504_a Current => field4420_A[RoundIndex];

	public Type218_A Panel
	{
		[CompilerGenerated]
		get
		{
			return field4417_A;
		}
		[CompilerGenerated]
		private set
		{
			field4417_A = value;
		}
	}

	public Vector3 LegLeft => field4426_A;

	public Vector3 LegRight => field4427_a;

	public int Tries => field4442_a;

	public bool LeftPlaced => field4431_a;

	public bool RightPlaced => field4432_B;

	public string Reading
	{
		[CompilerGenerated]
		get
		{
			return field4418_A;
		}
		[CompilerGenerated]
		private set
		{
			field4418_A = value;
		}
	}

	public bool CheatSheetOffered
	{
		[CompilerGenerated]
		get
		{
			return field4419_A;
		}
		[CompilerGenerated]
		private set
		{
			field4419_A = value;
		}
	}

	public bool CheatSheetOpen
	{
		get
		{
			if (field4458_A != null)
			{
				return GodotObject.IsInstanceValid(field4458_A);
			}
			return false;
		}
	}

	public float RoundTime => field4448_B;

	private static string SyncText => Type870_c.Method6855_b("SINKRONISASI PROBE");

	private float ClickRadius => Mathf.Max(52f, 0.013f * base.Ctx.Method640_C(field4426_A)) * base.Prop1006_L;

	public static string Method3712_A(int P_0)
	{
		return P_0 switch
		{
			-2 => Type870_c.Method6860_d("Perak"), 
			-1 => Type870_c.Method6860_d("Emas"), 
			_ => field4410_A[Mathf.Clamp(P_0, 0, 9)], 
		};
	}

	private static Color Method3713_a(int P_0)
	{
		return P_0 switch
		{
			-2 => field4413_a, 
			-1 => field4412_A, 
			_ => field4411_A[Mathf.Clamp(P_0, 0, 9)], 
		};
	}

	private static double Method3714_A(int P_0, int P_1)
	{
		if (P_1 < 0)
		{
			return (double)P_0 / Math.Pow(10.0, -P_1);
		}
		return (double)P_0 * Math.Pow(10.0, P_1);
	}

	public static List<Type504_a> Method3715_A(Random P_0, int P_1)
	{
		int num = ((P_1 <= 2) ? 1 : 2);
		int num3;
		int num4;
		double num5;
		double num6;
		if (P_1 > 2)
		{
			if (P_1 > 4)
			{
				double num2 = 10000000.0;
				num3 = 6;
				num4 = -1;
				num5 = num2;
				num6 = 1.0;
			}
			else
			{
				double num2 = 1000000.0;
				num3 = 5;
				num4 = 0;
				num5 = num2;
				num6 = 10.0;
			}
		}
		else
		{
			double num2 = 100000.0;
			num3 = 4;
			num4 = 0;
			num5 = num2;
			num6 = 22.0;
		}
		List<(int, int)> list = new List<(int, int)>();
		for (int i = num4; i <= num3; i++)
		{
			int[] array = field4414_A;
			foreach (int num7 in array)
			{
				double num8 = Method3714_A(num7, i);
				if (num8 >= num6 - 1E-09 && num8 <= num5 + 1E-06)
				{
					list.Add((num7, i));
				}
			}
		}
		List<Type504_a> list2 = new List<Type504_a>();
		for (int k = 0; k < num; k++)
		{
			int num9 = 0;
			(int m, int e) field4555_A;
			do
			{
				field4555_A = list[P_0.Next(list.Count)];
			}
			while (list2.Any((Type504_a type504_a) => type504_a.field4471_A * 10 + type504_a.field4472_a == field4555_A.m) && ++num9 < 40);
			list2.Add(Method3716_A(P_0, field4555_A.m, field4555_A.e, P_1));
		}
		return list2;
	}

	private static Type504_a Method3716_A(Random P_0, int P_1, int P_2, int P_3)
	{
		double num = Method3714_A(P_1, P_2);
		int i = P_0.Next(4);
		while (i > 0 && Method3714_A(P_1, P_2 - i) < 0.999999999)
		{
			i--;
		}
		for (; i < 3 && Method3714_A(P_1, P_2 + 3 - i) > 10000000.000001; i++)
		{
		}
		List<double> list = new List<double>();
		for (int j = 0; j < 4; j++)
		{
			list.Add(Method3714_A(P_1, P_2 + j - i));
		}
		int num2 = P_1 / 10;
		int num3 = P_1 % 10;
		if (P_3 >= 3 && num3 != 0 && num2 != num3)
		{
			int num4 = num3 * 10 + num2;
			int num5 = ((i < 2) ? 3 : 0);
			list[num5] = Method3714_A(num4, P_2);
			if (P_3 >= 5)
			{
				int num6 = ((num5 == 0) ? 3 : 0);
				double num7 = Method3714_A(num4, P_2 + ((num6 > i) ? 1 : (-1)));
				if (num6 != i && num7 >= 1.0 && num7 <= 10000000.0)
				{
					list[num6] = num7;
				}
			}
		}
		list.Sort();
		return new Type504_a
		{
			field4470_A = num,
			field4471_A = num2,
			field4472_a = num3,
			field4473_B = P_2,
			field4474_A = list.ToArray(),
			field4475_b = list.IndexOf(num)
		};
	}

	public static (string value, string unit) Method3717_a(double P_0)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		if (P_0 < 9.995)
		{
			return (value: (P_0 * 1000.0).ToString("0", invariantCulture), unit: "mΩ");
		}
		if (P_0 < 999.5)
		{
			return (value: (P_0 / 1000.0).ToString("0.000", invariantCulture), unit: "kΩ");
		}
		if (P_0 < 99950.0)
		{
			return (value: P_0.ToString("0", invariantCulture), unit: "Ω");
		}
		if (P_0 < 999500.0)
		{
			return (value: (P_0 / 1000000.0).ToString("0.000", invariantCulture), unit: "MΩ");
		}
		return (value: (P_0 / 1000.0).ToString("0", invariantCulture), unit: "kΩ");
	}

	public static Color Method3737_B(int P_0)
	{
		return field4411_A[Mathf.Clamp(P_0, 0, 9)];
	}

	public override void Virtual_A()
	{
		field4420_A = Method3715_A(base.Ctx.Rng, base.Difficulty);
		field4443_B = Type841_x.Sim?.Method12176_aD("multimeter") ?? 1;
		CheatSheetOffered = Type841_x.Sim?.QuizCheatSheet ?? true;
		base.Ctx.Method680_A();
		base.Ctx.Method681_A("organizer_box", "organizer", base.Ctx.Layout.field1405_b);
		field4421_A = base.Ctx.Method681_A("jig_resistor", "jig");
		if (field4421_A != null)
		{
			field4426_A = base.Ctx.Method683_A(field4421_A, "ProbeL");
			field4427_a = base.Ctx.Method683_A(field4421_A, "ProbeR");
			string[] array = new string[4] { "Band_0", "Band_1", "Band_2", "Band_4" };
			foreach (string text in array)
			{
				field4424_A.Add(field4421_A.Method10163_a(text));
			}
			Node3D node3D = field4421_A.Method10163_a("Band_3");
			if (node3D != null)
			{
				node3D.Visible = false;
			}
			array = new string[7] { "Body", "Band_0", "Band_1", "Band_2", "Band_4", "LegL", "LegR" };
			foreach (string text2 in array)
			{
				Node3D node3D2 = field4421_A.Method10163_a(text2);
				if (node3D2 != null)
				{
					field4425_a.Add(node3D2);
				}
			}
			field4430_C = base.Ctx.Method683_A(field4421_A, "Body");
		}
		if (field4421_A == null || field4426_A.DistanceTo(field4427_a) < 0.01f)
		{
			Method3740_b();
		}
		field4428_B = field4426_A + new Vector3(-0.034f, 0.017f, 0.026f);
		field4429_b = field4427_a + new Vector3(0.034f, 0.017f, 0.026f);
		base.Ctx.Multimeter.Method1315_A(true);
		base.Ctx.Multimeter.Method1314_A(-120f);
		base.Ctx.Multimeter.Method1313_A();
		field4438_A = new Type515_g(base.Ctx);
		Type86_g left = base.Ctx.Hands.Left;
		Type86_g right = base.Ctx.Hands.Right;
		left.Method769_A("tool_probe_red");
		right.Method769_A("tool_probe_black");
		left.field900_b = (right.field900_b = 0.07f);
		left.Method799_A(field4428_B);
		right.Method799_A(field4429_b);
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Tempelkan probe ke kaki resistor"), Type870_c.Method6855_b("Baca nilai pada multimeter"));
		base.Ctx.Hud.Method928_a(false);
		Method3742_b(0);
	}

	private void Method3740_b()
	{
		field4424_A.Clear();
		field4425_a.Clear();
		Type510_d type510_d = default(Type510_d);
		type510_d.field4556_A = new Node3D
		{
			Name = "JigPlaceholder",
			Position = base.Ctx.Layout.Method1122_A("jig")
		};
		AddChild(type510_d.field4556_A, forceReadableName: false, InternalMode.Disabled);
		Method3779_A(new BoxMesh
		{
			Size = new Vector3(0.09f, 0.004f, 0.06f)
		}, new Vector3(0f, 0.002f, 0f), new Color("#E9DBB0"), false, ref type510_d);
		field4425_a.Add(Method3779_A(new CylinderMesh
		{
			TopRadius = 0.0036f,
			BottomRadius = 0.0036f,
			Height = 0.022f,
			RadialSegments = 10
		}, new Vector3(0f, 0.01f, 0f), new Color("#D9B98A"), true, ref type510_d));
		float[] array = new float[4] { -0.0076f, -0.0042f, -0.0008f, 0.0075f };
		foreach (float x in array)
		{
			MeshInstance3D item = Method3779_A(new CylinderMesh
			{
				TopRadius = 0.0039f,
				BottomRadius = 0.0039f,
				Height = 0.0022f,
				RadialSegments = 10
			}, new Vector3(x, 0.01f, 0f), Colors.White, true, ref type510_d);
			field4424_A.Add(item);
			field4425_a.Add(item);
		}
		array = new float[2] { -0.022f, 0.022f };
		foreach (float x2 in array)
		{
			field4425_a.Add(Method3779_A(new CylinderMesh
			{
				TopRadius = 0.0006f,
				BottomRadius = 0.0006f,
				Height = 0.022f,
				RadialSegments = 6
			}, new Vector3(x2, 0.0075f, 0f), new Color("#B9BEC6"), true, ref type510_d));
		}
		field4426_A = type510_d.field4556_A.ToGlobal(new Vector3(-0.033f, 0.006f, 0f));
		field4427_a = type510_d.field4556_A.ToGlobal(new Vector3(0.033f, 0.006f, 0f));
		field4430_C = type510_d.field4556_A.ToGlobal(new Vector3(0f, 0.01f, 0f));
	}

	private void Method3741_A(Type504_a P_0)
	{
		Color[] array = new Color[4]
		{
			field4411_A[P_0.field4471_A],
			field4411_A[P_0.field4472_a],
			Method3713_a(P_0.field4473_B),
			field4412_A
		};
		for (int i = 0; i < field4424_A.Count && i < array.Length; i++)
		{
			Node3D node3D = field4424_A[i];
			if (node3D != null)
			{
				if (node3D is MeshInstance3D { MaterialOverride: StandardMaterial3D materialOverride })
				{
					materialOverride.AlbedoColor = array[i];
				}
				else
				{
					base.Ctx.Method652_A(node3D, array[i]);
				}
			}
		}
	}

	private void Method3742_b(int P_0)
	{
		RoundIndex = P_0;
		Type504_a current = Current;
		State = Stage.Probe;
		field4442_a = 0;
		field4448_B = 0f;
		field4440_A.Clear();
		field4444_b = -1;
		field4445_C = -1;
		field4431_a = (field4432_B = (field4433_b = (field4434_C = false)));
		field4453_d = ((field4443_B <= 1) ? (base.Ctx.Rng.Method10157_A(0.015f, 0.045f) * (base.Ctx.Rng.Method10158_A(0.5f) ? 1f : (-1f))) : 0f);
		Method3741_A(current);
		base.Ctx.Multimeter.Method1313_A();
		Reading = "";
		Method3746_D();
		field4422_a = base.Ctx.Method650_A(field4426_A + Vector3.Up * 0.0008f, 0.0062f);
		field4423_B = base.Ctx.Method650_A(field4427_a + Vector3.Up * 0.0008f, 0.0062f);
		base.Ctx.Method647_A(field4421_A?.Method10163_a("LegL"), true);
		base.Ctx.Method647_A(field4421_A?.Method10163_a("LegR"), true);
		Method3743_C(P_0);
		base.Ctx.Hud.Method884_A(0, false);
		base.Ctx.Hud.Method884_A(1, false);
		base.Ctx.Hud.Method918_b((field4420_A.Count > 1) ? Type870_c.Method6859_A("Resistor {0} dari {1}", P_0 + 1, field4420_A.Count) : null);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} kedua ujung kaki resistor yang {1} untuk menempelkan probe.", BenchHud.Method874_A("[lb]" + Type870_c.Method6855_b("Klik") + "[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("berkedip"), Type1419_p.field13943_E)));
	}

	private void Method3743_C(int P_0)
	{
		if (field4463_c != P_0 || Panel == null || !GodotObject.IsInstanceValid(Panel))
		{
			field4463_c = P_0;
			Type504_a type504_a = field4420_A[P_0];
			if (Panel != null && GodotObject.IsInstanceValid(Panel))
			{
				Panel.a(Method3761_c);
				Panel.a(Method3744_C);
				Panel.GetParent()?.RemoveChild(Panel);
				Panel.QueueFree();
			}
			Panel = new Type218_A(Type870_c.Method6855_b("BERAPA NILAI RESISTOR INI?"), Type870_c.Method6859_A("(Berdasarkan warna gelang:\n{0})", type504_a.BandText), type504_a.field4474_A.Select(Type1077_y.Method10147_A).ToArray(), Type870_c.Method6855_b("[A][B][C][D] Pilih Jawaban\nTekan [LMB] untuk Konfirmasi"));
			Panel.A(Method3761_c);
			if (CheatSheetOffered)
			{
				Panel.field1924_A = Type870_c.Method6855_b("Contekan");
				Panel.A(Method3744_C);
			}
			base.Ctx.Hud.Method896_A(HudSlot.Note, Panel);
		}
	}

	public void Method3744_C()
	{
		bool flag = !CheatSheetOffered || CheatSheetOpen || Type1422_Q.AnyOpen;
		if (!flag)
		{
			Stage state = State;
			bool flag2 = (uint)(state - 3) <= 1u;
			flag = flag2;
		}
		if (!flag)
		{
			field4458_A = new Type511_D((State == Stage.Answer) ? (Reading + " " + field4457_a) : null, Current.BandText);
			field4458_A.A(Method3745_c);
			field4459_A = Time.GetTicksMsec();
			field4458_A.Method14110_B();
		}
	}

	private void Method3745_c()
	{
		if (field4458_A != null)
		{
			field4458_A = null;
			Stage state = State;
			if ((uint)state <= 2u)
			{
				field4448_B += (float)(Time.GetTicksMsec() - field4459_A) / 1000f;
			}
		}
	}

	private void Method3746_D()
	{
		if (field4422_a != null && GodotObject.IsInstanceValid(field4422_a))
		{
			field4422_a.QueueFree();
		}
		if (field4423_B != null && GodotObject.IsInstanceValid(field4423_B))
		{
			field4423_B.QueueFree();
		}
		field4422_a = (field4423_B = null);
	}

	private static float Method3747_A(Vector3 P_0, Vector3 P_1)
	{
		return new Vector2(P_0.X - P_1.X, P_0.Z - P_1.Z).Length();
	}

	private void Method3748_d()
	{
		Type86_g left = base.Ctx.Hands.Left;
		Type86_g right = base.Ctx.Hands.Right;
		bool flag = State == Stage.Probe && !base.Ctx.MouseOverUi;
		Vector3 vector = base.Ctx.Method636_A(base.Ctx.Method628_a(field4426_A).Y + 0.008f);
		float num = Method3747_A(vector, field4426_A);
		float num2 = Method3747_A(vector, field4427_a);
		if (field4431_a)
		{
			left.Method799_A(field4426_A);
		}
		else
		{
			left.Method799_A((flag && (num <= num2 || field4432_B) && num < 0.1f) ? Method3750_a(vector, field4426_A) : field4428_B);
		}
		if (field4432_B)
		{
			right.Method799_A(field4427_a);
		}
		else
		{
			right.Method799_A((flag && (num2 < num || field4431_a) && num2 < 0.1f) ? Method3750_a(vector, field4427_a) : field4429_b);
		}
	}

	private Vector3 Method3750_a(Vector3 P_0, Vector3 P_1)
	{
		if (base.Ctx.Method639_b(P_1) <= ClickRadius)
		{
			return P_1 + Vector3.Up * 0.0035f;
		}
		Vector3 vector = new Vector3(P_0.X - P_1.X, 0f, P_0.Z - P_1.Z);
		if (vector.Length() > 0.07f)
		{
			vector = vector.Normalized() * 0.07f;
		}
		vector.Z = Mathf.Max(vector.Z, -0.03f);
		return P_1 + vector + Vector3.Up * 0.008f;
	}

	private void Method3751_E()
	{
		float clickRadius = ClickRadius;
		float num = (field4431_a ? float.MaxValue : base.Ctx.Method639_b(field4426_A));
		float num2 = (field4432_B ? float.MaxValue : base.Ctx.Method639_b(field4427_a));
		if (Mathf.Min(num, num2) > clickRadius)
		{
			if (base.Ctx.Method639_b(field4430_C) < 0.075f * base.Ctx.Method640_C(field4430_C))
			{
				base.Ctx.Method655_A(Type870_c.Method6855_b("Tempel di ujung kaki!"), Type1419_p.field13950_h, base.Ctx.Method636_A(0.012f), 28);
				base.Ctx.Method663_A("ui_error", -12f);
			}
		}
		else if (num <= num2)
		{
			field4431_a = true;
			if (field4422_a != null && GodotObject.IsInstanceValid(field4422_a))
			{
				field4422_a.QueueFree();
			}
			field4422_a = null;
			base.Ctx.Method647_A(field4421_A?.Method10163_a("LegL"), false);
		}
		else
		{
			field4432_B = true;
			if (field4423_B != null && GodotObject.IsInstanceValid(field4423_B))
			{
				field4423_B.QueueFree();
			}
			field4423_B = null;
			base.Ctx.Method647_A(field4421_A?.Method10163_a("LegR"), false);
		}
	}

	private void Method3752_A(Vector3 P_0, float P_1)
	{
		base.Ctx.Method659_A(P_0, 10);
		base.Ctx.Method663_A("probe_touch", -2f, P_1);
		base.Ctx.Method657_a(0.07f);
	}

	private void Method3753_e()
	{
		if (field4431_a && !field4433_b && base.Ctx.Hands.Left.Tip.DistanceTo(field4426_A) < 0.005f)
		{
			field4433_b = true;
			Method3752_A(field4426_A, 0.96f);
		}
		if (field4432_B && !field4434_C && base.Ctx.Hands.Right.Tip.DistanceTo(field4427_a) < 0.005f)
		{
			field4434_C = true;
			Method3752_A(field4427_a, 1.05f);
		}
		if (field4433_b && field4434_C)
		{
			Method3754_F();
		}
	}

	private void Method3754_F()
	{
		State = Stage.Sync;
		field4446_A = 0f;
		field4447_a = 1.4f / base.Prop1006_L;
		field4450_C = (field4451_c = 0f);
		base.Ctx.Hud.Method884_A(0);
		field4437_A = Type1419_p.Method14072_A(SyncText + "...", 34, Type1419_p.field13956_k, true, 10);
		field4437_A.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		field4437_A.HorizontalAlignment = HorizontalAlignment.Left;
		base.Ctx.Hud.World.AddChild(field4437_A, forceReadableName: false, InternalMode.Disabled);
		field4437_A.ResetSize();
		base.Ctx.Hud.Method899_A(field4437_A, () => field4427_a, new Vector2(214f, -74f));
		Type1419_p.Method14085_A(field4437_A, 0f, 0.8f, 0.2f);
		string text = Type870_c.Method6859_A("Gunakan {0} atau Klik untuk menjawab", BenchHud.Method874_A("[lb]A, B, C, D[rb]", Type1419_p.field13943_E));
		base.Ctx.Hud.Method921_c(CheatSheetOffered ? Type870_c.Method6859_A("{0}. Lupa satuannya? Buka {1}.", text, BenchHud.Method874_A(Type870_c.Method6855_b("Contekan"), Type1419_p.field13943_E)) : text);
	}

	private void Method3755_B(double P_0)
	{
		(string value, string unit) tuple = Method3717_a(Math.Max(0.0, P_0));
		string item = tuple.value;
		string item2 = tuple.unit;
		Reading = item;
		field4457_a = item2;
		base.Ctx.Multimeter.Method1312_A(item, item2);
	}

	private void Method3756_A(float P_0)
	{
		field4446_A += P_0 / field4447_a;
		float num = Mathf.Clamp(1f - field4446_A, 0f, 1f);
		field4450_C -= P_0;
		if (field4450_C <= 0f)
		{
			field4450_C = 0.055f;
			double num2 = (field4441_A.NextDouble() * 2.0 - 1.0) * 0.75 * (double)num * (double)num;
			Method3755_B(Current.field4470_A * (double)(1f + field4453_d) * (1.0 + num2));
		}
		field4451_c -= P_0;
		if (field4451_c <= 0f)
		{
			field4451_c = 0.17f;
			field4436_D = !field4436_D;
			Vector3 vector = (field4436_D ? field4426_A : field4427_a);
			base.Ctx.Method659_A(vector, 6);
			base.Ctx.Method659_A(field4436_D ? field4427_a : field4426_A, 3);
			base.Ctx.Method660_A(vector + Vector3.Up * 0.0015f, new Color("#FFE9A8"), 0.026f);
			base.Ctx.Method663_A("probe_touch", -15f, 0.9f + (float)field4441_A.NextDouble() * 0.35f);
		}
		if (field4437_A != null && GodotObject.IsInstanceValid(field4437_A))
		{
			field4437_A.Text = SyncText + new string('.', 1 + (int)(field4446_A * field4447_a * 5f) % 3);
			field4437_A.Modulate = new Color(1f, 1f, 1f, 0.88f + 0.12f * Mathf.Sin(field4456_F * 9f));
		}
		if (field4446_A >= 1f)
		{
			Method3757_f();
		}
	}

	private void Method3757_f()
	{
		State = Stage.Answer;
		Method3755_B(Current.field4470_A * (double)(1f + field4453_d));
		field4452_D = 0.5f;
		if (field4437_A != null)
		{
			base.Ctx.Hud.Method897_A(field4437_A);
			field4437_A = null;
		}
		base.Ctx.Method663_A("multimeter_beep", -2f);
		base.Ctx.Method660_A(base.Ctx.Multimeter.ScreenPos + Vector3.Up * 0.002f, new Color("#BFF7C8"), 0.03f);
		base.Ctx.Method655_A(Reading + " " + field4457_a, Type1419_p.field13945_F, base.Ctx.Multimeter.ScreenPos, 34);
		base.Ctx.Hud.Method884_A(1);
		Method3758_G();
		if (Panel != null && GodotObject.IsInstanceValid(Panel))
		{
			Type1419_p.Method14089_A(Panel, 1.03f);
		}
	}

	private void Method3758_G()
	{
		string text = ((field4420_A.Count > 1) ? (Type870_c.Method6859_A("Resistor {0} dari {1}", RoundIndex + 1, field4420_A.Count) + "  ·  ") : "");
		base.Ctx.Hud.Method918_b(text + "Multimeter: " + BenchHud.Method874_A(Reading + " " + field4457_a, Type1419_p.field13943_E));
	}

	private void Method3759_a(float P_0)
	{
		if (field4443_B <= 1)
		{
			field4452_D -= P_0;
			if (!(field4452_D > 0f))
			{
				field4452_D = 0.45f + (float)field4441_A.NextDouble() * 0.5f;
				Method3755_B(Current.field4470_A * (double)(1f + field4453_d) * (1.0 + (field4441_A.NextDouble() * 2.0 - 1.0) * 0.006));
				Method3758_G();
			}
		}
	}

	private void Method3760_g()
	{
		if (!(field4455_e > 0f))
		{
			field4455_e = 0.7f;
			bool flag = State == Stage.Sync;
			base.Ctx.Method655_A(flag ? Type870_c.Method6855_b("Tunggu angkanya stabil...") : Type870_c.Method6855_b("Ukur dulu resistornya!"), Type1419_p.field13950_h, field4430_C + new Vector3(0f, 0.004f, -0.04f), 34);
			base.Ctx.Method663_A("ui_error", -8f);
			if (!flag)
			{
				base.Ctx.Method660_A(field4431_a ? field4427_a : field4426_A, Type1419_p.field13943_E, 0.03f);
			}
		}
	}

	private void Method3761_c(int P_0)
	{
		Stage state = State;
		if ((uint)state <= 1u)
		{
			Method3760_g();
		}
		else if (State == Stage.Answer && !field4440_A.Contains(P_0) && P_0 >= 0 && P_0 < Current.field4474_A.Length)
		{
			if (P_0 == Current.field4475_b)
			{
				Method3763_d(P_0);
			}
			else
			{
				Method3762_D(P_0);
			}
		}
	}

	private void Method3762_D(int P_0)
	{
		field4440_A.Add(P_0);
		field4442_a++;
		if (field4444_b >= 0)
		{
			Panel.Method1684_B(field4444_b);
		}
		Panel.Method1685_a(P_0, false);
		field4444_b = P_0;
		field4454_E = 0.45f;
		field4445_C = -1;
		base.Ctx.Method663_A("quiz_wrong");
		base.Ctx.Method657_a(0.4f);
		base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("SALAH!"), Type1419_p.field13947_G);
		Type504_a current = Current;
		if (field4442_a == 1)
		{
			string text = field4457_a switch
			{
				"mΩ" => "1 Ohm = 1000 mΩ", 
				"Ω" => "1k Ohm = 1000 Ω", 
				"MΩ" => "1 MΩ = 1000k Ohm", 
				_ => (current.field4470_A >= 1000000.0) ? "1M Ohm = 1000 kΩ" : "1 kΩ = 1000 Ohm", 
			};
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Baca layar {0} lalu ubah satuannya: {1}.", BenchHud.Method874_A(Type870_c.Method6855_b("multimeter"), Type1419_p.field13943_E), BenchHud.Method874_A(text, Type1419_p.field13943_E)));
		}
		else
		{
			string text2 = current.field4473_B switch
			{
				-1 => Type870_c.Method6855_b("x0,1"), 
				0 => "x1", 
				_ => "x1" + new string('0', current.field4473_B), 
			};
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Kode gelang: {0}, {1}, {2}. Angka pertama dan kedua, lalu pengalinya.", BenchHud.Method874_A($"{Type870_c.Method6855_b(field4410_A[current.field4471_A])} = {current.field4471_A}", Type1419_p.field13943_E), BenchHud.Method874_A($"{Type870_c.Method6855_b(field4410_A[current.field4472_a])} = {current.field4472_a}", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b(Method3712_A(current.field4473_B)) + " = " + text2, Type1419_p.field13943_E)));
		}
	}

	private void Method3763_d(int P_0)
	{
		float num = field4442_a switch
		{
			0 => (!base.Primed && field4448_B > 20f) ? 0.9f : 1f, 
			1 => 0.55f, 
			2 => 0.3f, 
			_ => 0.15f, 
		};
		field4439_A.Add(num);
		State = Stage.Solved;
		field4449_b = 1f;
		if (field4444_b >= 0)
		{
			Panel.Method1684_B(field4444_b);
			field4444_b = -1;
		}
		Panel.Method1685_a(P_0, true);
		base.Ctx.Method663_A("quiz_correct");
		base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("BENAR!"), MiniGame.Method5673_c(num));
		base.Ctx.Method655_A(Type1077_y.Method10147_A(Current.field4470_A), Type1419_p.field13945_F, field4430_C + Vector3.Up * 0.012f, 40);
		base.Ctx.Method660_A(field4430_C + Vector3.Up * 0.004f, new Color("#FFF1C2"), 0.04f);
		base.Ctx.Hud.Method921_c(null);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Nilai resistor: {0}", BenchHud.Method874_A(Type1077_y.Method10147_A(Current.field4470_A), Type1419_p.field13945_F)));
	}

	private void Method3764_H()
	{
		State = Stage.Swap;
		field4449_b = 0.55f;
		field4435_c = false;
		field4431_a = (field4432_B = (field4433_b = (field4434_C = false)));
		base.Ctx.Multimeter.Method1313_A();
		Reading = "";
		base.Ctx.Hud.Method884_A(0, false);
		base.Ctx.Hud.Method884_A(1, false);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Resistor {0} dari {1}", RoundIndex + 2, field4420_A.Count));
		base.Ctx.Method663_A("part_pick", -4f);
		foreach (Node3D item in field4425_a)
		{
			if (item != null && GodotObject.IsInstanceValid(item))
			{
				Tween tween = item.CreateTween();
				tween.TweenProperty(item, "scale", Vector3.One * 0.03f, 0.1599999964237213).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
				tween.TweenInterval(0.07999999821186066);
				tween.TweenProperty(item, "scale", Vector3.One, 0.25999999046325684).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
			}
		}
		base.Ctx.Method655_A(Type870_c.Method6859_A("RESISTOR KE-{0}", RoundIndex + 2), Type1419_p.field13956_k, field4430_C + Vector3.Up * 0.012f, 32);
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey)
		{
			Stage state = State;
			bool flag = (uint)(state - 3) <= 1u;
			if (flag || Panel == null)
			{
				return;
			}
			Key keycode = inputEventKey.Keycode;
			if (keycode >= Key.A && keycode <= Key.D)
			{
				int num = (int)(inputEventKey.Keycode - 65);
				if (num < Current.field4474_A.Length && !field4440_A.Contains(num))
				{
					Panel.Method1682_A(num);
					field4445_C = num;
				}
				return;
			}
			keycode = inputEventKey.Keycode;
			if ((keycode == Key.Space || (ulong)(keycode - 4194309) <= 1uL) ? true : false)
			{
				if (State != Stage.Answer)
				{
					Method3760_g();
				}
				else if (!Panel.Method1683_A())
				{
					base.Ctx.Method655_A(Type870_c.Method6855_b("Pilih jawaban dulu: A, B, C, atau D"), Type1419_p.field13950_h, field4430_C + new Vector3(0f, 0.004f, -0.04f), 30);
					base.Ctx.Method663_A("ui_error", -10f);
				}
			}
		}
		else if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (State == Stage.Probe)
			{
				Method3751_E();
			}
			else if (State == Stage.Answer && Panel != null && field4445_C >= 0 && Panel.Selected == field4445_C)
			{
				Panel.Method1683_A();
			}
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field4456_F += num;
		field4455_e -= num;
		field4438_A?.Method3809_A(num, base.Elapsed);
		Stage state = State;
		if ((uint)state <= 2u)
		{
			field4448_B += num;
		}
		if (field4444_b >= 0 && (field4454_E -= num) <= 0f)
		{
			if (Panel != null && GodotObject.IsInstanceValid(Panel))
			{
				Panel.Method1684_B(field4444_b);
			}
			field4444_b = -1;
		}
		Method3748_d();
		switch (State)
		{
		case Stage.Probe:
			Method3753_e();
			break;
		case Stage.Sync:
			Method3756_A(num);
			break;
		case Stage.Answer:
			Method3759_a(num);
			break;
		case Stage.Solved:
			field4449_b -= num;
			if (!(field4449_b > 0f))
			{
				if (RoundIndex + 1 < field4420_A.Count)
				{
					Method3764_H();
				}
				else
				{
					Method5656_A((field4439_A.Count == 0) ? 0.6f : field4439_A.Average());
				}
			}
			break;
		case Stage.Swap:
			field4449_b -= num;
			if (!field4435_c && field4449_b <= 0.33f)
			{
				field4435_c = true;
				Method3741_A(field4420_A[RoundIndex + 1]);
				Method3743_C(RoundIndex + 1);
				base.Ctx.Method662_A(field4430_C, 8, new Color(1f, 0.95f, 0.8f, 0.8f));
			}
			if (!(field4449_b > 0f))
			{
				base.Ctx.Method663_A("part_snap", -3f);
				Method3742_b(RoundIndex + 1);
			}
			break;
		}
	}

	public override void Virtual_a()
	{
		if (Panel != null && GodotObject.IsInstanceValid(Panel))
		{
			Panel.a(Method3761_c);
			Panel.a(Method3744_C);
		}
		if (CheatSheetOpen)
		{
			Type511_D type511_D = field4458_A;
			field4458_A = null;
			type511_D.a(Method3745_c);
			type511_D.Method14116_C();
		}
		field4438_A?.Method3810_A();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(31)
		{
			new MethodInfo(Type505_B.field4476_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "exp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4477_a, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "exp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4478_B, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "mantissa", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "exp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4479_b, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "digit", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4480_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4481_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4482_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4483_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4484_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4485_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4486_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4487_f, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4488_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4489_g, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "mouse", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "leg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4490_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4491_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pitch", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4492_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4493_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4494_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "ohms", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4495_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4496_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4497_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4498_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4499_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4500_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4501_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4502_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4503_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type505_B.field4504_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type505_B.field4505_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type505_B.field4506_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type505_B.field4476_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3712_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type505_B.field4477_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method3713_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type505_B.field4478_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<double>(Method3714_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type505_B.field4479_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method3737_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type505_B.field4480_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4481_c && P_1.Count == 0)
		{
			Method3740_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4482_D && P_1.Count == 1)
		{
			Method3742_b(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4483_d && P_1.Count == 1)
		{
			Method3743_C(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4484_E && P_1.Count == 0)
		{
			Method3744_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4485_e && P_1.Count == 0)
		{
			Method3745_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4486_F && P_1.Count == 0)
		{
			Method3746_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4487_f && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3747_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type505_B.field4488_G && P_1.Count == 0)
		{
			Method3748_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4489_g && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3750_a(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type505_B.field4490_H && P_1.Count == 0)
		{
			Method3751_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4491_h && P_1.Count == 2)
		{
			Method3752_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4492_I && P_1.Count == 0)
		{
			Method3753_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4493_i && P_1.Count == 0)
		{
			Method3754_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4494_J && P_1.Count == 1)
		{
			Method3755_B(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4495_j && P_1.Count == 1)
		{
			Method3756_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4496_K && P_1.Count == 0)
		{
			Method3757_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4497_k && P_1.Count == 0)
		{
			Method3758_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4498_L && P_1.Count == 1)
		{
			Method3759_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4499_l && P_1.Count == 0)
		{
			Method3760_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4500_M && P_1.Count == 1)
		{
			Method3761_c(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4501_m && P_1.Count == 1)
		{
			Method3762_D(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4502_N && P_1.Count == 1)
		{
			Method3763_d(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4503_n && P_1.Count == 0)
		{
			Method3764_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4504_O && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4505_o && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type505_B.field4506_P && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3770_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type505_B.field4476_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3712_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type505_B.field4477_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method3713_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type505_B.field4478_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<double>(Method3714_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type505_B.field4479_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method3737_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type505_B.field4487_f && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3747_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type505_B.field4476_A)
		{
			return true;
		}
		if (method == Type505_B.field4477_a)
		{
			return true;
		}
		if (method == Type505_B.field4478_B)
		{
			return true;
		}
		if (method == Type505_B.field4479_b)
		{
			return true;
		}
		if (method == Type505_B.field4480_C)
		{
			return true;
		}
		if (method == Type505_B.field4481_c)
		{
			return true;
		}
		if (method == Type505_B.field4482_D)
		{
			return true;
		}
		if (method == Type505_B.field4483_d)
		{
			return true;
		}
		if (method == Type505_B.field4484_E)
		{
			return true;
		}
		if (method == Type505_B.field4485_e)
		{
			return true;
		}
		if (method == Type505_B.field4486_F)
		{
			return true;
		}
		if (method == Type505_B.field4487_f)
		{
			return true;
		}
		if (method == Type505_B.field4488_G)
		{
			return true;
		}
		if (method == Type505_B.field4489_g)
		{
			return true;
		}
		if (method == Type505_B.field4490_H)
		{
			return true;
		}
		if (method == Type505_B.field4491_h)
		{
			return true;
		}
		if (method == Type505_B.field4492_I)
		{
			return true;
		}
		if (method == Type505_B.field4493_i)
		{
			return true;
		}
		if (method == Type505_B.field4494_J)
		{
			return true;
		}
		if (method == Type505_B.field4495_j)
		{
			return true;
		}
		if (method == Type505_B.field4496_K)
		{
			return true;
		}
		if (method == Type505_B.field4497_k)
		{
			return true;
		}
		if (method == Type505_B.field4498_L)
		{
			return true;
		}
		if (method == Type505_B.field4499_l)
		{
			return true;
		}
		if (method == Type505_B.field4500_M)
		{
			return true;
		}
		if (method == Type505_B.field4501_m)
		{
			return true;
		}
		if (method == Type505_B.field4502_N)
		{
			return true;
		}
		if (method == Type505_B.field4503_n)
		{
			return true;
		}
		if (method == Type505_B.field4504_O)
		{
			return true;
		}
		if (method == Type505_B.field4505_o)
		{
			return true;
		}
		if (method == Type505_B.field4506_P)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type506_b.field4507_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type506_b.field4508_a)
		{
			RoundIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type506_b.field4509_B)
		{
			Panel = VariantUtils.ConvertTo<Type218_A>(in value);
			return true;
		}
		if (name == Type506_b.field4515_E)
		{
			Reading = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type506_b.field4516_e)
		{
			CheatSheetOffered = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4520_g)
		{
			field4421_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type506_b.field4521_H)
		{
			field4422_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type506_b.field4522_h)
		{
			field4423_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type506_b.field4523_I)
		{
			field4426_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type506_b.field4524_i)
		{
			field4427_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type506_b.field4525_J)
		{
			field4428_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type506_b.field4526_j)
		{
			field4429_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type506_b.field4527_K)
		{
			field4430_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type506_b.field4528_k)
		{
			field4431_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4529_L)
		{
			field4432_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4530_l)
		{
			field4433_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4531_M)
		{
			field4434_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4532_m)
		{
			field4435_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4533_N)
		{
			field4436_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type506_b.field4534_n)
		{
			field4437_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type506_b.field4535_O)
		{
			field4442_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type506_b.field4536_o)
		{
			field4443_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type506_b.field4537_P)
		{
			field4444_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type506_b.field4538_p)
		{
			field4445_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type506_b.field4539_Q)
		{
			field4446_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4540_q)
		{
			field4447_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4541_R)
		{
			field4448_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4542_r)
		{
			field4449_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4543_S)
		{
			field4450_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4544_s)
		{
			field4451_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4545_T)
		{
			field4452_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4546_t)
		{
			field4453_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4547_U)
		{
			field4454_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4548_u)
		{
			field4455_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4549_V)
		{
			field4456_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type506_b.field4550_v)
		{
			field4457_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type506_b.field4551_W)
		{
			field4458_A = VariantUtils.ConvertTo<Type511_D>(in value);
			return true;
		}
		if (name == Type506_b.field4552_w)
		{
			field4459_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type506_b.field4553_X)
		{
			field4463_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type506_b.field4507_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type506_b.field4508_a)
		{
			from = RoundIndex;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type506_b.field4509_B)
		{
			value = VariantUtils.CreateFrom<Type218_A>(Panel);
			return true;
		}
		Vector3 from2;
		if (name == Type506_b.field4510_b)
		{
			from2 = LegLeft;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type506_b.field4511_C)
		{
			from2 = LegRight;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type506_b.field4512_c)
		{
			from = Tries;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from3;
		if (name == Type506_b.field4513_D)
		{
			from3 = LeftPlaced;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type506_b.field4514_d)
		{
			from3 = RightPlaced;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type506_b.field4515_E)
		{
			value = VariantUtils.CreateFrom<string>(Reading);
			return true;
		}
		if (name == Type506_b.field4516_e)
		{
			from3 = CheatSheetOffered;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type506_b.field4517_F)
		{
			from3 = CheatSheetOpen;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		float from4;
		if (name == Type506_b.field4518_f)
		{
			from4 = RoundTime;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type506_b.field4519_G)
		{
			from4 = ClickRadius;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type506_b.field4520_g)
		{
			value = VariantUtils.CreateFrom(in field4421_A);
			return true;
		}
		if (name == Type506_b.field4521_H)
		{
			value = VariantUtils.CreateFrom(in field4422_a);
			return true;
		}
		if (name == Type506_b.field4522_h)
		{
			value = VariantUtils.CreateFrom(in field4423_B);
			return true;
		}
		if (name == Type506_b.field4523_I)
		{
			value = VariantUtils.CreateFrom(in field4426_A);
			return true;
		}
		if (name == Type506_b.field4524_i)
		{
			value = VariantUtils.CreateFrom(in field4427_a);
			return true;
		}
		if (name == Type506_b.field4525_J)
		{
			value = VariantUtils.CreateFrom(in field4428_B);
			return true;
		}
		if (name == Type506_b.field4526_j)
		{
			value = VariantUtils.CreateFrom(in field4429_b);
			return true;
		}
		if (name == Type506_b.field4527_K)
		{
			value = VariantUtils.CreateFrom(in field4430_C);
			return true;
		}
		if (name == Type506_b.field4528_k)
		{
			value = VariantUtils.CreateFrom(in field4431_a);
			return true;
		}
		if (name == Type506_b.field4529_L)
		{
			value = VariantUtils.CreateFrom(in field4432_B);
			return true;
		}
		if (name == Type506_b.field4530_l)
		{
			value = VariantUtils.CreateFrom(in field4433_b);
			return true;
		}
		if (name == Type506_b.field4531_M)
		{
			value = VariantUtils.CreateFrom(in field4434_C);
			return true;
		}
		if (name == Type506_b.field4532_m)
		{
			value = VariantUtils.CreateFrom(in field4435_c);
			return true;
		}
		if (name == Type506_b.field4533_N)
		{
			value = VariantUtils.CreateFrom(in field4436_D);
			return true;
		}
		if (name == Type506_b.field4534_n)
		{
			value = VariantUtils.CreateFrom(in field4437_A);
			return true;
		}
		if (name == Type506_b.field4535_O)
		{
			value = VariantUtils.CreateFrom(in field4442_a);
			return true;
		}
		if (name == Type506_b.field4536_o)
		{
			value = VariantUtils.CreateFrom(in field4443_B);
			return true;
		}
		if (name == Type506_b.field4537_P)
		{
			value = VariantUtils.CreateFrom(in field4444_b);
			return true;
		}
		if (name == Type506_b.field4538_p)
		{
			value = VariantUtils.CreateFrom(in field4445_C);
			return true;
		}
		if (name == Type506_b.field4539_Q)
		{
			value = VariantUtils.CreateFrom(in field4446_A);
			return true;
		}
		if (name == Type506_b.field4540_q)
		{
			value = VariantUtils.CreateFrom(in field4447_a);
			return true;
		}
		if (name == Type506_b.field4541_R)
		{
			value = VariantUtils.CreateFrom(in field4448_B);
			return true;
		}
		if (name == Type506_b.field4542_r)
		{
			value = VariantUtils.CreateFrom(in field4449_b);
			return true;
		}
		if (name == Type506_b.field4543_S)
		{
			value = VariantUtils.CreateFrom(in field4450_C);
			return true;
		}
		if (name == Type506_b.field4544_s)
		{
			value = VariantUtils.CreateFrom(in field4451_c);
			return true;
		}
		if (name == Type506_b.field4545_T)
		{
			value = VariantUtils.CreateFrom(in field4452_D);
			return true;
		}
		if (name == Type506_b.field4546_t)
		{
			value = VariantUtils.CreateFrom(in field4453_d);
			return true;
		}
		if (name == Type506_b.field4547_U)
		{
			value = VariantUtils.CreateFrom(in field4454_E);
			return true;
		}
		if (name == Type506_b.field4548_u)
		{
			value = VariantUtils.CreateFrom(in field4455_e);
			return true;
		}
		if (name == Type506_b.field4549_V)
		{
			value = VariantUtils.CreateFrom(in field4456_F);
			return true;
		}
		if (name == Type506_b.field4550_v)
		{
			value = VariantUtils.CreateFrom(in field4457_a);
			return true;
		}
		if (name == Type506_b.field4551_W)
		{
			value = VariantUtils.CreateFrom(in field4458_A);
			return true;
		}
		if (name == Type506_b.field4552_w)
		{
			value = VariantUtils.CreateFrom(in field4459_A);
			return true;
		}
		if (name == Type506_b.field4553_X)
		{
			value = VariantUtils.CreateFrom(in field4463_c);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type506_b.field4507_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4508_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type506_b.field4509_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4510_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4511_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4512_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4513_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4514_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type506_b.field4515_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4516_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4517_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4518_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type506_b.field4520_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type506_b.field4521_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type506_b.field4522_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4523_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4524_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4525_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4526_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type506_b.field4527_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4528_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4529_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4530_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4531_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4532_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type506_b.field4533_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type506_b.field4534_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4535_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4536_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4537_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4538_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4539_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4540_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4541_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4542_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4543_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4544_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4545_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4546_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4547_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4548_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4549_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type506_b.field4550_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type506_b.field4551_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4552_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type506_b.field4553_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type506_b.field4519_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type506_b.field4507_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type506_b.field4508_a, Variant.From<int>(RoundIndex));
		P_0.AddProperty(Type506_b.field4509_B, Variant.From<Type218_A>(Panel));
		P_0.AddProperty(Type506_b.field4515_E, Variant.From<string>(Reading));
		P_0.AddProperty(Type506_b.field4516_e, Variant.From<bool>(CheatSheetOffered));
		P_0.AddProperty(Type506_b.field4520_g, Variant.From(in field4421_A));
		P_0.AddProperty(Type506_b.field4521_H, Variant.From(in field4422_a));
		P_0.AddProperty(Type506_b.field4522_h, Variant.From(in field4423_B));
		P_0.AddProperty(Type506_b.field4523_I, Variant.From(in field4426_A));
		P_0.AddProperty(Type506_b.field4524_i, Variant.From(in field4427_a));
		P_0.AddProperty(Type506_b.field4525_J, Variant.From(in field4428_B));
		P_0.AddProperty(Type506_b.field4526_j, Variant.From(in field4429_b));
		P_0.AddProperty(Type506_b.field4527_K, Variant.From(in field4430_C));
		P_0.AddProperty(Type506_b.field4528_k, Variant.From(in field4431_a));
		P_0.AddProperty(Type506_b.field4529_L, Variant.From(in field4432_B));
		P_0.AddProperty(Type506_b.field4530_l, Variant.From(in field4433_b));
		P_0.AddProperty(Type506_b.field4531_M, Variant.From(in field4434_C));
		P_0.AddProperty(Type506_b.field4532_m, Variant.From(in field4435_c));
		P_0.AddProperty(Type506_b.field4533_N, Variant.From(in field4436_D));
		P_0.AddProperty(Type506_b.field4534_n, Variant.From(in field4437_A));
		P_0.AddProperty(Type506_b.field4535_O, Variant.From(in field4442_a));
		P_0.AddProperty(Type506_b.field4536_o, Variant.From(in field4443_B));
		P_0.AddProperty(Type506_b.field4537_P, Variant.From(in field4444_b));
		P_0.AddProperty(Type506_b.field4538_p, Variant.From(in field4445_C));
		P_0.AddProperty(Type506_b.field4539_Q, Variant.From(in field4446_A));
		P_0.AddProperty(Type506_b.field4540_q, Variant.From(in field4447_a));
		P_0.AddProperty(Type506_b.field4541_R, Variant.From(in field4448_B));
		P_0.AddProperty(Type506_b.field4542_r, Variant.From(in field4449_b));
		P_0.AddProperty(Type506_b.field4543_S, Variant.From(in field4450_C));
		P_0.AddProperty(Type506_b.field4544_s, Variant.From(in field4451_c));
		P_0.AddProperty(Type506_b.field4545_T, Variant.From(in field4452_D));
		P_0.AddProperty(Type506_b.field4546_t, Variant.From(in field4453_d));
		P_0.AddProperty(Type506_b.field4547_U, Variant.From(in field4454_E));
		P_0.AddProperty(Type506_b.field4548_u, Variant.From(in field4455_e));
		P_0.AddProperty(Type506_b.field4549_V, Variant.From(in field4456_F));
		P_0.AddProperty(Type506_b.field4550_v, Variant.From(in field4457_a));
		P_0.AddProperty(Type506_b.field4551_W, Variant.From(in field4458_A));
		P_0.AddProperty(Type506_b.field4552_w, Variant.From(in field4459_A));
		P_0.AddProperty(Type506_b.field4553_X, Variant.From(in field4463_c));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type506_b.field4507_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type506_b.field4508_a, out var value2))
		{
			RoundIndex = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type506_b.field4509_B, out var value3))
		{
			Panel = value3.As<Type218_A>();
		}
		if (P_0.TryGetProperty(Type506_b.field4515_E, out var value4))
		{
			Reading = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type506_b.field4516_e, out var value5))
		{
			CheatSheetOffered = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4520_g, out var value6))
		{
			field4421_A = value6.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type506_b.field4521_H, out var value7))
		{
			field4422_a = value7.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type506_b.field4522_h, out var value8))
		{
			field4423_B = value8.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type506_b.field4523_I, out var value9))
		{
			field4426_A = value9.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type506_b.field4524_i, out var value10))
		{
			field4427_a = value10.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type506_b.field4525_J, out var value11))
		{
			field4428_B = value11.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type506_b.field4526_j, out var value12))
		{
			field4429_b = value12.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type506_b.field4527_K, out var value13))
		{
			field4430_C = value13.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type506_b.field4528_k, out var value14))
		{
			field4431_a = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4529_L, out var value15))
		{
			field4432_B = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4530_l, out var value16))
		{
			field4433_b = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4531_M, out var value17))
		{
			field4434_C = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4532_m, out var value18))
		{
			field4435_c = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4533_N, out var value19))
		{
			field4436_D = value19.As<bool>();
		}
		if (P_0.TryGetProperty(Type506_b.field4534_n, out var value20))
		{
			field4437_A = value20.As<Label>();
		}
		if (P_0.TryGetProperty(Type506_b.field4535_O, out var value21))
		{
			field4442_a = value21.As<int>();
		}
		if (P_0.TryGetProperty(Type506_b.field4536_o, out var value22))
		{
			field4443_B = value22.As<int>();
		}
		if (P_0.TryGetProperty(Type506_b.field4537_P, out var value23))
		{
			field4444_b = value23.As<int>();
		}
		if (P_0.TryGetProperty(Type506_b.field4538_p, out var value24))
		{
			field4445_C = value24.As<int>();
		}
		if (P_0.TryGetProperty(Type506_b.field4539_Q, out var value25))
		{
			field4446_A = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4540_q, out var value26))
		{
			field4447_a = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4541_R, out var value27))
		{
			field4448_B = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4542_r, out var value28))
		{
			field4449_b = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4543_S, out var value29))
		{
			field4450_C = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4544_s, out var value30))
		{
			field4451_c = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4545_T, out var value31))
		{
			field4452_D = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4546_t, out var value32))
		{
			field4453_d = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4547_U, out var value33))
		{
			field4454_E = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4548_u, out var value34))
		{
			field4455_e = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4549_V, out var value35))
		{
			field4456_F = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type506_b.field4550_v, out var value36))
		{
			field4457_a = value36.As<string>();
		}
		if (P_0.TryGetProperty(Type506_b.field4551_W, out var value37))
		{
			field4458_A = value37.As<Type511_D>();
		}
		if (P_0.TryGetProperty(Type506_b.field4552_w, out var value38))
		{
			field4459_A = value38.As<ulong>();
		}
		if (P_0.TryGetProperty(Type506_b.field4553_X, out var value39))
		{
			field4463_c = value39.As<int>();
		}
	}

	[CompilerGenerated]
	private static MeshInstance3D Method3779_A(Mesh P_0, Vector3 P_1, Color P_2, bool P_3, ref Type510_d P_4)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = P_0,
			Position = P_1
		};
		if (P_3)
		{
			meshInstance3D.RotationDegrees = new Vector3(0f, 0f, 90f);
		}
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = P_2,
			Roughness = 0.75f
		};
		P_4.field4556_A.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		return meshInstance3D;
	}

	[CompilerGenerated]
	private Vector3 Method3780_h()
	{
		return field4427_a;
	}
}
