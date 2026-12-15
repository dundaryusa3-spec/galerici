using System;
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
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_G;

[Type730_o(StepKind.Short)]
[ScriptPath("res://src/Bench/Games/ShortGame.cs")]
public class ShortGame : MiniGame
{
	public enum Stage
	{
		Hunt,
		Found,
		Done
	}

	public sealed class Type581_a
	{
		public Node3D field5187_A;

		public string field5188_A;

		public string field5189_a;

		public float field5190_A;

		public float field5191_a;

		public float field5192_B = -1f;

		public float field5193_b = -1f;

		public MeshInstance3D field5194_A;

		internal float field5195_C;
	}

	public class Type582_B : Type733_A
	{
		public static readonly StringName field5196_A = "SpotWorld";

		public static readonly StringName field5197_a = "DryTime";

		public static readonly StringName field5198_B = "Begin";

		public static readonly StringName field5199_b = "ShowTip";

		public static readonly StringName field5200_C = "FrameParts";

		public static readonly StringName field5201_c = "Nudge";

		public static readonly StringName field5202_D = "UpdateSupply";

		public static readonly StringName field5203_d = "Burn";

		public static readonly StringName field5204_E = "UpdateWipe";

		public static readonly StringName field5205_e = "SpotUnder";

		public static readonly StringName field5206_F = "Select";

		public static readonly StringName field5207_f = "Mark";

		public static readonly StringName field5208_G = "Found";

		public static readonly StringName field5209_g = "Complain";

		public static readonly StringName field5210_H = "OnInput";

		public static readonly StringName field5211_h = "Tick";

		public static readonly StringName field5212_I = "End";
	}

	public class Type583_b : Type734_a
	{
		public static readonly StringName field5213_A = "State";

		public static readonly StringName field5214_a = "Culprit";

		public static readonly StringName field5215_B = "Volt";

		public static readonly StringName field5216_b = "Current";

		public static readonly StringName field5217_C = "BandLo";

		public static readonly StringName field5218_c = "BandHi";

		public static readonly StringName field5219_D = "Limited";

		public static readonly StringName field5220_d = "AutoLimit";

		public static readonly StringName field5221_E = "InBand";

		public static readonly StringName field5222_e = "Heat";

		public static readonly StringName field5223_F = "Burns";

		public static readonly StringName field5224_f = "Wrongs";

		public static readonly StringName field5225_G = "Selected";

		public static readonly StringName field5226_g = "FirstDry";

		public static readonly StringName field5227_H = "Wiped";

		public static readonly StringName field5228_h = "Wiping";

		public static readonly StringName field5229_I = "Thermal";

		public static readonly StringName field5230_i = "Names";

		public static readonly StringName field5231_J = "Psu";

		public static readonly StringName field5232_j = "Card";

		public static readonly StringName field5233_K = "BrushRadius";

		public static readonly StringName field5234_k = "PickRadius";

		public static readonly StringName field5235_L = "StartTool";

		public static readonly StringName field5236_l = "Framed";

		public static readonly StringName field5237_M = "_r";

		public static readonly StringName field5238_m = "_clock";

		public static readonly StringName field5239_N = "_over";

		public static readonly StringName field5240_n = "_nag";

		public static readonly StringName field5241_O = "_warn";

		public static readonly StringName field5242_o = "_wobble";

		public static readonly StringName field5243_P = "_phase";

		public static readonly StringName field5244_p = "_timer";

		public static readonly StringName field5245_Q = "_par";

		public static readonly StringName field5246_q = "_final";

		public static readonly StringName field5247_R = "_lastMouse";

		public static readonly StringName field5248_r = "_pressAt";

		public static readonly StringName field5249_S = "_pressTime";

		public static readonly StringName field5250_s = "_roundOpen";

		public static readonly StringName field5251_T = "_psu";

		public static readonly StringName field5252_t = "_card";

		public static readonly StringName field5253_U = "_overlay";
	}

	public class Type584_C : Type735_B
	{
	}

	[CompilerGenerated]
	private sealed class Type586_D
	{
		public ShortGame field5257_A;

		public Node3D field5258_A;

		internal void Method4353_A(string P_0, string P_1, string P_2)
		{
			IReadOnlyList<Node3D> readOnlyList = field5257_A.Ctx.Method642_C(P_0);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				if (readOnlyList[i] != null && readOnlyList[i].Visible)
				{
					field5257_A.field5163_A.Add(new Type581_a
					{
						field5187_A = readOnlyList[i],
						field5188_A = ((readOnlyList.Count > 1 || P_0 != "IC") ? $"{P_1}{i + 1}" : (P_1 + "1")),
						field5189_a = P_2
					});
				}
			}
		}

		internal bool Method4354_A(Type581_a P_0)
		{
			return P_0.field5187_A == field5258_A;
		}

		internal bool Method4355_A(int P_0)
		{
			return P_0 != field5257_A.Culprit;
		}

		internal int Method4356_a(int P_0)
		{
			return (!(field5257_A.field5163_A[P_0].field5189_a == "IC")) ? 1 : 0;
		}

		internal int Method4357_B(int P_0)
		{
			return field5257_A.Ctx.Rng.Next();
		}
	}

	public const float field5139_A = 0.05f;

	public const float field5140_a = 3f;

	public const float field5141_B = 0.8f;

	public const int field5142_A = 3;

	public const int field5143_a = 3;

	public const float field5144_b = 0.17f;

	public const float field5145_C = 1.7f;

	[CompilerGenerated]
	private Stage field5146_A;

	[CompilerGenerated]
	private int field5147_B = -1;

	[CompilerGenerated]
	private float field5148_c;

	[CompilerGenerated]
	private float field5149_D;

	[CompilerGenerated]
	private float field5150_d = 1.5f;

	[CompilerGenerated]
	private float field5151_E = 2.4f;

	[CompilerGenerated]
	private bool field5152_A;

	[CompilerGenerated]
	private bool field5153_a;

	[CompilerGenerated]
	private float field5154_e;

	[CompilerGenerated]
	private int field5155_b;

	[CompilerGenerated]
	private int field5156_C;

	[CompilerGenerated]
	private int field5157_c = -1;

	[CompilerGenerated]
	private int field5158_D = -1;

	[CompilerGenerated]
	private bool field5159_B;

	[CompilerGenerated]
	private bool field5160_b;

	[CompilerGenerated]
	private bool field5161_C;

	[CompilerGenerated]
	private bool field5162_c;

	private readonly List<Type581_a> field5163_A = new List<Type581_a>();

	private float field5164_F;

	private float field5165_f;

	private float field5166_G;

	private float field5167_g;

	private float field5168_H;

	private float field5169_h;

	private float field5170_I;

	private float field5171_i;

	private float field5172_J;

	private float field5173_j = 0.6f;

	private Vector2 field5174_A;

	private Vector2 field5175_a;

	private float field5176_K;

	private bool field5177_D;

	private Type587_k field5178_A;

	private Type592_t field5179_A;

	private Type596_L field5180_A;

	private Type601_W field5181_A;

	[CompilerGenerated]
	private bool field5182_d;

	public Stage State
	{
		[CompilerGenerated]
		get
		{
			return field5146_A;
		}
		[CompilerGenerated]
		private set
		{
			field5146_A = value;
		}
	}

	public IReadOnlyList<Type581_a> Spots => field5163_A;

	public int Culprit
	{
		[CompilerGenerated]
		get
		{
			return field5147_B;
		}
		[CompilerGenerated]
		private set
		{
			field5147_B = value;
		}
	}

	public float Volt
	{
		[CompilerGenerated]
		get
		{
			return field5148_c;
		}
		[CompilerGenerated]
		private set
		{
			field5148_c = value;
		}
	}

	public float Current
	{
		[CompilerGenerated]
		get
		{
			return field5149_D;
		}
		[CompilerGenerated]
		private set
		{
			field5149_D = value;
		}
	}

	public float BandLo
	{
		[CompilerGenerated]
		get
		{
			return field5150_d;
		}
		[CompilerGenerated]
		private set
		{
			field5150_d = value;
		}
	}

	public float BandHi
	{
		[CompilerGenerated]
		get
		{
			return field5151_E;
		}
		[CompilerGenerated]
		private set
		{
			field5151_E = value;
		}
	}

	public bool Limited
	{
		[CompilerGenerated]
		get
		{
			return field5152_A;
		}
		[CompilerGenerated]
		private set
		{
			field5152_A = value;
		}
	}

	public bool AutoLimit
	{
		[CompilerGenerated]
		get
		{
			return field5153_a;
		}
		[CompilerGenerated]
		private set
		{
			field5153_a = value;
		}
	}

	public bool InBand
	{
		get
		{
			if (Current >= BandLo)
			{
				return Current <= BandHi;
			}
			return false;
		}
	}

	public float Heat
	{
		[CompilerGenerated]
		get
		{
			return field5154_e;
		}
		[CompilerGenerated]
		private set
		{
			field5154_e = value;
		}
	}

	public int Burns
	{
		[CompilerGenerated]
		get
		{
			return field5155_b;
		}
		[CompilerGenerated]
		private set
		{
			field5155_b = value;
		}
	}

	public int Wrongs
	{
		[CompilerGenerated]
		get
		{
			return field5156_C;
		}
		[CompilerGenerated]
		private set
		{
			field5156_C = value;
		}
	}

	public int Selected
	{
		[CompilerGenerated]
		get
		{
			return field5157_c;
		}
		[CompilerGenerated]
		private set
		{
			field5157_c = value;
		}
	}

	public int FirstDry
	{
		[CompilerGenerated]
		get
		{
			return field5158_D;
		}
		[CompilerGenerated]
		private set
		{
			field5158_D = value;
		}
	}

	public bool Wiped
	{
		[CompilerGenerated]
		get
		{
			return field5159_B;
		}
		[CompilerGenerated]
		private set
		{
			field5159_B = value;
		}
	}

	public bool Wiping
	{
		[CompilerGenerated]
		get
		{
			return field5160_b;
		}
		[CompilerGenerated]
		private set
		{
			field5160_b = value;
		}
	}

	public bool Thermal
	{
		[CompilerGenerated]
		get
		{
			return field5161_C;
		}
		[CompilerGenerated]
		private set
		{
			field5161_C = value;
		}
	}

	public bool Names
	{
		[CompilerGenerated]
		get
		{
			return field5162_c;
		}
		[CompilerGenerated]
		private set
		{
			field5162_c = value;
		}
	}

	public Type587_k Psu => field5178_A;

	public Type592_t Card => field5179_A;

	public Type601_W Guide => field5181_A;

	public float BrushRadius => Mathf.Max(62f, Type976_p.IsMobile ? (Type1419_p.FingerSize * 0.95f) : 0f);

	public float PickRadius => Mathf.Max(46f, Type976_p.IsMobile ? (Type1419_p.FingerSize * 0.8f) : 0f);

	public override string StartTool => "kuas";

	public bool Framed
	{
		[CompilerGenerated]
		get
		{
			return field5182_d;
		}
		[CompilerGenerated]
		private set
		{
			field5182_d = value;
		}
	}

	public Vector3 Method4310_A(int P_0)
	{
		return base.Ctx.Method643_A(field5163_A[P_0].field5187_A);
	}

	public float Method4313_a(int P_0)
	{
		if (!(field5163_A[P_0].field5193_b >= 0f) || !(field5163_A[P_0].field5192_B >= 0f))
		{
			return -1f;
		}
		return field5163_A[P_0].field5193_b - field5163_A[P_0].field5192_B;
	}

	public override void Virtual_A()
	{
		Type586_D CS_0024_003C_003E8__locals9 = new Type586_D();
		CS_0024_003C_003E8__locals9.field5257_A = this;
		Type1099_G type1099_G = Type841_x.Sim?.Diff ?? Type1100_g.field11530_A[1];
		int num = Type841_x.Sim?.Method12176_aD("psudc") ?? 1;
		AutoLimit = type1099_G.ShortAutoLimit;
		Names = type1099_G.ShortNames;
		Thermal = num >= 2;
		BandHi = Mathf.Min(3.3f, BandLo + Method5662_B(0.9f));
		field5169_h = Mathf.Clamp(base.Ctx.Method625_a("psudc"), 0f, 1f);
		field5170_I = base.Ctx.Rng.Method10157_A(0f, (float)Math.PI * 2f);
		field5164_F = base.Ctx.Rng.Method10157_A(0.42f, 0.66f);
		field5172_J = 42f;
		CS_0024_003C_003E8__locals9.Method4353_A("Q", "Q", Type870_c.Method6860_d("MOSFET"));
		CS_0024_003C_003E8__locals9.Method4353_A("IC", "U", Type870_c.Method6860_d("IC"));
		CS_0024_003C_003E8__locals9.Method4353_A("C", "C", Type870_c.Method6860_d("Kapasitor"));
		CS_0024_003C_003E8__locals9.field5258_A = base.Ctx.Fault.Method1863_B("Q") ?? base.Ctx.Fault.Method1864_b("Q");
		Culprit = field5163_A.FindIndex((Type581_a P_0) => P_0.field5187_A == CS_0024_003C_003E8__locals9.field5258_A);
		if (Culprit < 0 && field5163_A.Count > 0)
		{
			Culprit = 0;
		}
		if (Culprit >= 0)
		{
			field5163_A[Culprit].field5190_A = 1f;
		}
		List<int> list = (from P_0 in Enumerable.Range(0, field5163_A.Count)
			where P_0 != CS_0024_003C_003E8__locals9.field5257_A.Culprit
			orderby (!(CS_0024_003C_003E8__locals9.field5257_A.field5163_A[P_0].field5189_a == "IC")) ? 1 : 0, CS_0024_003C_003E8__locals9.field5257_A.Ctx.Rng.Next()
			select P_0).ToList();
		for (int num2 = 0; num2 < Mathf.Min(type1099_G.ShortDecoys, list.Count); num2++)
		{
			field5163_A[list[num2]].field5190_A = type1099_G.ShortDecoyHeat * ((num2 == 0) ? 1f : 0.88f);
		}
		foreach (Type581_a item in field5163_A)
		{
			Aabb aabb = base.Ctx.Method645_B(item.field5187_A);
			float num3 = Mathf.Clamp(Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.62f, 0.006f, 0.016f);
			item.field5194_A = new MeshInstance3D
			{
				Mesh = new CylinderMesh
				{
					TopRadius = num3,
					BottomRadius = num3 * 1.08f,
					Height = 0.0008f,
					RadialSegments = 20,
					Rings = 1
				},
				Position = base.Ctx.Method628_a(base.Ctx.Method643_A(item.field5187_A)) + Vector3.Up * 0.0007f,
				Visible = false,
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
				MaterialOverride = new StandardMaterial3D
				{
					AlbedoColor = new Color(0.62f, 0.86f, 1f, 0.6f),
					Roughness = 0.05f,
					Metallic = 0.2f,
					Transparency = BaseMaterial3D.TransparencyEnum.Alpha
				}
			};
			AddChild(item.field5194_A, forceReadableName: false, InternalMode.Disabled);
		}
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Suntik tegangan, jaga arus"), Thermal ? Type870_c.Method6855_b("Lihat kamera termal") : Type870_c.Method6855_b("Oles alkohol ke papan"), Type870_c.Method6855_b("Tandai komponen yang korslet"));
		base.Ctx.Hud.Method929_B(false);
		field5178_A = base.Ctx.Hud.Method896_A(HudSlot.Right, new Type587_k(this));
		field5179_A = base.Ctx.Hud.Method896_A(HudSlot.Note, new Type592_t(this));
		base.Ctx.Hud.Method928_a(false);
		field5180_A = new Type596_L(this);
		base.Ctx.Hud.World.AddChild(field5180_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Method664_A("brush_loop", -40f);
		if (Type601_W.Pending)
		{
			field5181_A = new Type601_W(this);
		}
		State = Stage.Hunt;
		field5174_A = base.Ctx.MouseScreen;
		Method4316_b();
	}

	private void Method4316_b()
	{
		if (Current < BandLo)
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Naikkan {0} sampai jarum {1} masuk zona {2}. Di bawah itu tidak ada yang panas.", BenchHud.Method874_A(Type870_c.Method6855_b("tegangan"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("ARUS"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)));
		}
		else if (Thermal)
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Kamera termal: komponen yang {0} adalah korsletnya. {1} komponen itu, lalu {2}.", BenchHud.Method874_A(Type870_c.Method6855_b("paling menyala"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Tandai Korslet"), Type1419_p.field13943_E)));
		}
		else
		{
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} dan oleskan alkohol ke semua komponen. Yang {1} adalah korsletnya: {2} komponen itu, lalu {3}.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Tahan LMB[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("kering paling dulu"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("Tandai Korslet"), Type1419_p.field13943_E)));
		}
	}

	private void Method4319_C()
	{
		Framed = true;
		if (field5163_A.Count < 2)
		{
			return;
		}
		List<Vector2> list = (from P_0 in Enumerable.Range(0, field5163_A.Count)
			select base.Ctx.Method638_B(Method4310_A(P_0))).ToList();
		float num = float.MaxValue;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			for (int num3 = num2 + 1; num3 < list.Count; num3++)
			{
				num = Mathf.Min(num, list[num2].DistanceTo(list[num3]));
			}
		}
		float num4 = Mathf.Clamp(1.35f * PickRadius / Mathf.Max(1f, num), 1f, 2f);
		if (!(num4 < 1.05f))
		{
			Vector2 size = base.Ctx.Scene.GetViewport().GetVisibleRect().Size;
			var (num5, num6) = base.Ctx.Hud.Method902_A(size.Y * 0.3f, size.Y * 0.8f);
			if (num6 - num5 < 200f)
			{
				num5 = base.Ctx.Hud.NoteRight;
				num6 = size.X;
			}
			Vector3 zero = Vector3.Zero;
			for (int num7 = 0; num7 < field5163_A.Count; num7++)
			{
				zero += Method4310_A(num7);
			}
			zero /= (float)field5163_A.Count;
			float b = base.Ctx.Method640_C(zero) * num4;
			Vector3 vector = (base.Ctx.Method627_A(Vector3.Right) - base.Ctx.Method627_A(Vector3.Zero)).Normalized();
			zero -= vector * (((num5 + num6) * 0.5f - size.X * 0.5f) / Mathf.Max(500f, b));
			base.Ctx.Scene.Method1412_A(zero, num4);
		}
	}

	public void Method4320_B(int P_0)
	{
		if (State == Stage.Hunt)
		{
			float volt = Volt;
			Volt = Mathf.Clamp(Mathf.Round((Volt + (float)P_0 * 0.05f) / 0.05f) * 0.05f, 0f, 3f);
			if (!Mathf.IsEqualApprox(volt, Volt))
			{
				base.Ctx.Method663_A("pry_click", -16f, 0.9f + 0.25f * Volt / 3f);
			}
		}
	}

	private void Method4321_A(float P_0)
	{
		float num = field5164_F * (1f + 0.16f * field5169_h * Mathf.Sin(field5165_f * 0.9f + field5170_I));
		float num2 = Volt / num;
		float num3 = (BandLo + BandHi) * 0.5f;
		Limited = AutoLimit && num2 > num3;
		bool num4 = Current >= BandLo;
		Current = Mathf.Lerp(Current, Limited ? num3 : num2, Type1078_Z.Method10151_A(14f, P_0));
		if (num4 != Current >= BandLo)
		{
			Method4316_b();
		}
		if (InBand && !base.Ctx.Hud.Method885_A(0))
		{
			base.Ctx.Hud.Method884_A(0);
		}
		if (!base.Ctx.Hud.Method885_A(1) && base.Ctx.Hud.Method885_A(0) && (Thermal ? (Heat > 0.85f) : (FirstDry >= 0)))
		{
			base.Ctx.Hud.Method884_A(1);
		}
		float num5 = ((Current >= BandLo) ? 1f : (0.6f * Mathf.Clamp((Current / BandLo - 0.55f) / 0.45f, 0f, 1f)));
		Heat = Mathf.Lerp(Heat, num5, Type1078_Z.Method10151_A((num5 > Heat) ? 2.2f : 0.8f, P_0));
		if (Current > BandHi)
		{
			field5166_G += P_0;
			field5168_H -= P_0;
			if (field5168_H <= 0f && field5166_G > 0.15f)
			{
				field5168_H = 1.2f;
				base.Ctx.Method655_A(Type870_c.Method6855_b("Arus terlalu besar, turunkan!"), Type1419_p.field13943_E, null, 30);
			}
			if (field5166_G >= 0.8f)
			{
				Method4322_c();
			}
		}
		else
		{
			field5166_G = Mathf.Max(0f, field5166_G - P_0 * 2f);
		}
	}

	private void Method4322_c()
	{
		Burns++;
		field5166_G = 0f;
		Volt = 0f;
		Current = 0f;
		Heat *= 0.3f;
		Vector3 vector = ((Culprit >= 0) ? base.Ctx.Method644_a(base.Ctx.Method641_b("Board") ?? field5163_A[Culprit].field5187_A) : base.Ctx.Method630_B("device"));
		base.Ctx.Method656_A(Hit.Miss, vector + Vector3.Up * 0.02f, Type870_c.Method6855_b("JALUR GOSONG!"));
		base.Ctx.Method663_A("solder_burn", -4f);
		if (field5178_A != null && GodotObject.IsInstanceValid(field5178_A))
		{
			Type1419_p.Method14090_a(field5178_A, 8f, 0.28f);
		}
		if (Burns >= 3)
		{
			AutoLimit = true;
		}
		base.Ctx.Hud.Method919_C(AutoLimit ? Type870_c.Method6859_A("Power supply dikunci di mode {0}: arus tidak bisa lewat batas lagi. Naikkan tegangan sampai lampu CC menyala.", BenchHud.Method874_A("CC", Type1419_p.field13943_E)) : Type870_c.Method6859_A("Arus terlalu lama di zona {0}: jalur papan gosong dan power supply memutus. Naikkan lagi {1}, berhenti di {2}.", BenchHud.Method874_A(Type870_c.Method6855_b("BAHAYA"), Type1419_p.field13947_G), BenchHud.Method874_A(Type870_c.Method6855_b("pelan-pelan"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("PAS"), Type1419_p.field13945_F)));
	}

	private void Method4323_a(float P_0)
	{
		Vector2 mouseScreen = base.Ctx.MouseScreen;
		float num = mouseScreen.DistanceTo(field5174_A);
		field5174_A = mouseScreen;
		Wiping = base.Ctx.MouseDown && !base.Ctx.MouseOverUi && num > 1.5f && mouseScreen.DistanceTo(field5175_a) > 14f;
		base.Ctx.Method665_a("brush_loop", Wiping ? (-9) : (-40));
		if (Wiping)
		{
			bool flag = field5163_A.Any((Type581_a type581_a3) => type581_a3.field5191_a > 0f);
			for (int num2 = 0; num2 < field5163_A.Count; num2++)
			{
				if (base.Ctx.Method639_b(Method4310_A(num2)) > BrushRadius)
				{
					continue;
				}
				Type581_a type581_a = field5163_A[num2];
				if (type581_a.field5191_a < 0.6f)
				{
					if (!flag && !field5177_D)
					{
						field5177_D = true;
						FirstDry = -1;
					}
					type581_a.field5192_B = field5165_f;
					type581_a.field5193_b = -1f;
				}
				type581_a.field5191_a = 1f;
				Wiped = true;
			}
		}
		for (int num3 = 0; num3 < field5163_A.Count; num3++)
		{
			Type581_a type581_a2 = field5163_A[num3];
			if (type581_a2.field5191_a <= 0f)
			{
				if (type581_a2.field5194_A.Visible)
				{
					type581_a2.field5194_A.Visible = false;
				}
				continue;
			}
			float num4 = Heat * type581_a2.field5190_A;
			type581_a2.field5191_a -= (0.17f + 1.7f * num4) * P_0;
			if (num4 > 0.3f)
			{
				type581_a2.field5195_C -= P_0;
				if (type581_a2.field5195_C <= 0f)
				{
					type581_a2.field5195_C = 0.22f;
					base.Ctx.Method661_A(Method4310_A(num3) + Vector3.Up * 0.002f, 1);
				}
			}
			if (type581_a2.field5191_a <= 0f)
			{
				type581_a2.field5191_a = 0f;
				type581_a2.field5193_b = field5165_f;
				type581_a2.field5194_A.Visible = false;
				if (field5177_D && FirstDry < 0 && Heat > 0.85f)
				{
					FirstDry = num3;
					if (Names)
					{
						base.Ctx.Method655_A(Type870_c.Method6855_b("KERING DULUAN"), Type1419_p.field13943_E, Method4310_A(num3) + Vector3.Up * 0.014f, 28);
					}
				}
			}
			else
			{
				type581_a2.field5194_A.Visible = true;
				type581_a2.field5194_A.Scale = new Vector3(0.55f + 0.45f * type581_a2.field5191_a, 1f, 0.55f + 0.45f * type581_a2.field5191_a);
				if (type581_a2.field5194_A.MaterialOverride is StandardMaterial3D standardMaterial3D)
				{
					standardMaterial3D.AlbedoColor = new Color(0.62f, 0.86f, 1f, 0.2f + 0.45f * type581_a2.field5191_a);
				}
			}
		}
		if (field5177_D && field5163_A.All((Type581_a type581_a3) => type581_a3.field5191_a <= 0f))
		{
			field5177_D = false;
		}
	}

	private int Method4324_A(Vector2 P_0)
	{
		int result = -1;
		float num = PickRadius;
		for (int i = 0; i < field5163_A.Count; i++)
		{
			float num2 = base.Ctx.Method638_B(Method4310_A(i)).DistanceTo(P_0);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	public void Method4325_b(int P_0)
	{
		if (State == Stage.Hunt && P_0 >= 0 && P_0 < field5163_A.Count)
		{
			Selected = P_0;
			base.Ctx.Method663_A("ui_click", -8f);
			field5179_A?.Method4390_A();
		}
	}

	public void Method4326_D()
	{
		if (State != Stage.Hunt)
		{
			return;
		}
		if (Selected < 0)
		{
			Method4328_a(Type870_c.Method6855_b("Klik dulu komponennya"));
			return;
		}
		Vector3 vector = Method4310_A(Selected) + Vector3.Up * 0.012f;
		if (Selected == Culprit)
		{
			Method4327_A(vector, false);
			return;
		}
		Wrongs++;
		Type581_a type581_a = field5163_A[Selected];
		base.Ctx.Method656_A(Hit.Miss, vector, Type870_c.Method6855_b("BUKAN INI"));
		if (Wrongs >= 3)
		{
			Selected = Culprit;
			Method4327_A(Method4310_A(Culprit) + Vector3.Up * 0.012f, true);
			return;
		}
		base.Ctx.Hud.Method919_C((type581_a.field5190_A > 0f) ? Type870_c.Method6859_A("{0} memang hangat, tapi bukan yang {1}. Oles lagi dan bandingkan dengan yang lain.", type581_a.field5188_A, BenchHud.Method874_A(Type870_c.Method6855_b("paling cepat kering"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0} dingin: alkoholnya {1} di sana. Cari yang keringnya sekejap.", type581_a.field5188_A, BenchHud.Method874_A(Type870_c.Method6855_b("lama kering"), Type1419_p.field13943_E)));
		Selected = -1;
		field5179_A?.Method4390_A();
	}

	private void Method4327_A(Vector3 P_0, bool P_1)
	{
		State = Stage.Found;
		Volt = 0f;
		Wiping = false;
		base.Ctx.Method665_a("brush_loop", -40f);
		float value = (P_1 ? 0.15f : (1f - 0.3f * (float)Wrongs - 0.15f * (float)Burns - ((field5181_A == null && base.Elapsed > field5172_J) ? 0.1f : 0f)));
		field5173_j = Mathf.Clamp(value, 0.15f, 1f);
		if (!P_1)
		{
			base.Ctx.Method656_A((Wrongs != 0 || Burns != 0) ? Hit.Good : Hit.Perfect, P_0, Type870_c.Method6855_b("KETEMU!"));
		}
		Type581_a type581_a = field5163_A[Culprit];
		base.Ctx.Fault.Method1881_D(base.Step);
		base.Ctx.Method647_A(type581_a.field5187_A, true, Type1419_p.field13947_G);
		base.Ctx.Method661_A(Method4310_A(Culprit), 6);
		base.Ctx.Method655_A(Type870_c.Method6859_A("{0} KORSLET", type581_a.field5188_A), Type1419_p.field13947_G, P_0 + Vector3.Up * 0.012f, 34);
		for (int i = 0; i < 3; i++)
		{
			base.Ctx.Hud.Method884_A(i);
		}
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0}: {1}", BenchHud.Method874_A(Type870_c.Method6855_b("Diagnosis"), Type1419_p.field13943_E), Type870_c.Method6855_b(base.Ctx.Ticket?.Fault?.Diagnosis ?? "")));
		field5181_A?.Method4454_a();
		field5179_A?.Method4390_A();
		field5171_i = 1.5f;
	}

	private void Method4328_a(string P_0)
	{
		if (!(field5167_g > 0f))
		{
			field5167_g = 0.7f;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, null, 30);
			base.Ctx.Method663_A("ui_error", -9f);
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (State != Stage.Hunt)
		{
			return;
		}
		if (P_0 is InputEventKey { Pressed: not false, Keycode: var keycode } inputEventKey)
		{
			if ((keycode == Key.W || keycode == Key.Up) ? true : false)
			{
				Method4320_B(1);
				return;
			}
			Key keycode2 = inputEventKey.Keycode;
			if ((keycode2 == Key.S || keycode2 == Key.Down) ? true : false)
			{
				Method4320_B(-1);
				return;
			}
			bool flag = !inputEventKey.Echo;
			if (flag)
			{
				keycode2 = inputEventKey.Keycode;
				bool flag2 = ((keycode2 == Key.Space || (ulong)(keycode2 - 4194309) <= 1uL) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				Method4326_D();
			}
		}
		else
		{
			if (!(P_0 is InputEventMouseButton inputEventMouseButton))
			{
				return;
			}
			if (inputEventMouseButton.ButtonIndex == MouseButton.Right && inputEventMouseButton.Pressed)
			{
				int num = Method4324_A(base.Ctx.MouseScreen);
				if (num >= 0)
				{
					Method4325_b(num);
					Method4326_D();
				}
			}
			else
			{
				if (inputEventMouseButton.ButtonIndex != MouseButton.Left)
				{
					return;
				}
				if (inputEventMouseButton.Pressed)
				{
					field5175_a = base.Ctx.MouseScreen;
					field5176_K = field5165_f;
				}
				else if (base.Ctx.MouseScreen.DistanceTo(field5175_a) < 14f && field5165_f - field5176_K < 0.45f)
				{
					int num2 = Method4324_A(base.Ctx.MouseScreen);
					if (num2 >= 0)
					{
						Method4325_b(num2);
						base.Ctx.Hands.Right.Method804_B();
					}
				}
			}
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field5165_f += num;
		field5167_g -= num;
		switch (State)
		{
		case Stage.Hunt:
			if (!Framed && field5165_f > 0.2f)
			{
				Method4319_C();
			}
			Method4321_A(num);
			Method4323_a(num);
			break;
		case Stage.Found:
			Current = Mathf.Lerp(Current, 0f, Type1078_Z.Method10151_A(8f, num));
			Heat = Mathf.Lerp(Heat, 0f, Type1078_Z.Method10151_A(2f, num));
			foreach (Type581_a item in field5163_A)
			{
				if (item.field5194_A.Visible)
				{
					item.field5194_A.Visible = false;
				}
			}
			field5171_i -= num;
			if (field5171_i <= 0f)
			{
				State = Stage.Done;
				Method5656_A(field5173_j);
			}
			break;
		}
		field5181_A?.Method4452_A(num);
	}

	public override void Virtual_a()
	{
		field5181_A?.Method4455_B();
		if (field5180_A != null && GodotObject.IsInstanceValid(field5180_A))
		{
			field5180_A.QueueFree();
		}
		field5180_A = null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(17)
		{
			new MethodInfo(Type582_B.field5196_A, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5197_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5198_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type582_B.field5199_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type582_B.field5200_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type582_B.field5201_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "steps", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5202_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5203_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type582_B.field5204_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5205_e, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5206_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5207_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type582_B.field5208_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "revealed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5209_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5210_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type582_B.field5211_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type582_B.field5212_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type582_B.field5196_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method4310_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type582_B.field5197_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4313_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type582_B.field5198_B && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5199_b && P_1.Count == 0)
		{
			Method4316_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5200_C && P_1.Count == 0)
		{
			Method4319_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5201_c && P_1.Count == 1)
		{
			Method4320_B(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5202_D && P_1.Count == 1)
		{
			Method4321_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5203_d && P_1.Count == 0)
		{
			Method4322_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5204_E && P_1.Count == 1)
		{
			Method4323_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5205_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method4324_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type582_B.field5206_F && P_1.Count == 1)
		{
			Method4325_b(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5207_f && P_1.Count == 0)
		{
			Method4326_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5208_G && P_1.Count == 2)
		{
			Method4327_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5209_g && P_1.Count == 1)
		{
			Method4328_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5210_H && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5211_h && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type582_B.field5212_I && P_1.Count == 0)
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
		if (method == Type582_B.field5196_A)
		{
			return true;
		}
		if (method == Type582_B.field5197_a)
		{
			return true;
		}
		if (method == Type582_B.field5198_B)
		{
			return true;
		}
		if (method == Type582_B.field5199_b)
		{
			return true;
		}
		if (method == Type582_B.field5200_C)
		{
			return true;
		}
		if (method == Type582_B.field5201_c)
		{
			return true;
		}
		if (method == Type582_B.field5202_D)
		{
			return true;
		}
		if (method == Type582_B.field5203_d)
		{
			return true;
		}
		if (method == Type582_B.field5204_E)
		{
			return true;
		}
		if (method == Type582_B.field5205_e)
		{
			return true;
		}
		if (method == Type582_B.field5206_F)
		{
			return true;
		}
		if (method == Type582_B.field5207_f)
		{
			return true;
		}
		if (method == Type582_B.field5208_G)
		{
			return true;
		}
		if (method == Type582_B.field5209_g)
		{
			return true;
		}
		if (method == Type582_B.field5210_H)
		{
			return true;
		}
		if (method == Type582_B.field5211_h)
		{
			return true;
		}
		if (method == Type582_B.field5212_I)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type583_b.field5213_A)
		{
			State = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type583_b.field5214_a)
		{
			Culprit = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type583_b.field5215_B)
		{
			Volt = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5216_b)
		{
			Current = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5217_C)
		{
			BandLo = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5218_c)
		{
			BandHi = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5219_D)
		{
			Limited = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5220_d)
		{
			AutoLimit = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5222_e)
		{
			Heat = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5223_F)
		{
			Burns = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type583_b.field5224_f)
		{
			Wrongs = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type583_b.field5225_G)
		{
			Selected = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type583_b.field5226_g)
		{
			FirstDry = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type583_b.field5227_H)
		{
			Wiped = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5228_h)
		{
			Wiping = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5229_I)
		{
			Thermal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5230_i)
		{
			Names = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5236_l)
		{
			Framed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5237_M)
		{
			field5164_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5238_m)
		{
			field5165_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5239_N)
		{
			field5166_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5240_n)
		{
			field5167_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5241_O)
		{
			field5168_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5242_o)
		{
			field5169_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5243_P)
		{
			field5170_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5244_p)
		{
			field5171_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5245_Q)
		{
			field5172_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5246_q)
		{
			field5173_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5247_R)
		{
			field5174_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type583_b.field5248_r)
		{
			field5175_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type583_b.field5249_S)
		{
			field5176_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type583_b.field5250_s)
		{
			field5177_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type583_b.field5251_T)
		{
			field5178_A = VariantUtils.ConvertTo<Type587_k>(in value);
			return true;
		}
		if (name == Type583_b.field5252_t)
		{
			field5179_A = VariantUtils.ConvertTo<Type592_t>(in value);
			return true;
		}
		if (name == Type583_b.field5253_U)
		{
			field5180_A = VariantUtils.ConvertTo<Type596_L>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type583_b.field5213_A)
		{
			value = VariantUtils.CreateFrom<Stage>(State);
			return true;
		}
		int from;
		if (name == Type583_b.field5214_a)
		{
			from = Culprit;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type583_b.field5215_B)
		{
			from2 = Volt;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type583_b.field5216_b)
		{
			from2 = Current;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type583_b.field5217_C)
		{
			from2 = BandLo;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type583_b.field5218_c)
		{
			from2 = BandHi;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type583_b.field5219_D)
		{
			from3 = Limited;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5220_d)
		{
			from3 = AutoLimit;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5221_E)
		{
			from3 = InBand;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5222_e)
		{
			from2 = Heat;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type583_b.field5223_F)
		{
			from = Burns;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type583_b.field5224_f)
		{
			from = Wrongs;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type583_b.field5225_G)
		{
			from = Selected;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type583_b.field5226_g)
		{
			from = FirstDry;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type583_b.field5227_H)
		{
			from3 = Wiped;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5228_h)
		{
			from3 = Wiping;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5229_I)
		{
			from3 = Thermal;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5230_i)
		{
			from3 = Names;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5231_J)
		{
			value = VariantUtils.CreateFrom<Type587_k>(Psu);
			return true;
		}
		if (name == Type583_b.field5232_j)
		{
			value = VariantUtils.CreateFrom<Type592_t>(Card);
			return true;
		}
		if (name == Type583_b.field5233_K)
		{
			from2 = BrushRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type583_b.field5234_k)
		{
			from2 = PickRadius;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type583_b.field5235_L)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type583_b.field5236_l)
		{
			from3 = Framed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type583_b.field5237_M)
		{
			value = VariantUtils.CreateFrom(in field5164_F);
			return true;
		}
		if (name == Type583_b.field5238_m)
		{
			value = VariantUtils.CreateFrom(in field5165_f);
			return true;
		}
		if (name == Type583_b.field5239_N)
		{
			value = VariantUtils.CreateFrom(in field5166_G);
			return true;
		}
		if (name == Type583_b.field5240_n)
		{
			value = VariantUtils.CreateFrom(in field5167_g);
			return true;
		}
		if (name == Type583_b.field5241_O)
		{
			value = VariantUtils.CreateFrom(in field5168_H);
			return true;
		}
		if (name == Type583_b.field5242_o)
		{
			value = VariantUtils.CreateFrom(in field5169_h);
			return true;
		}
		if (name == Type583_b.field5243_P)
		{
			value = VariantUtils.CreateFrom(in field5170_I);
			return true;
		}
		if (name == Type583_b.field5244_p)
		{
			value = VariantUtils.CreateFrom(in field5171_i);
			return true;
		}
		if (name == Type583_b.field5245_Q)
		{
			value = VariantUtils.CreateFrom(in field5172_J);
			return true;
		}
		if (name == Type583_b.field5246_q)
		{
			value = VariantUtils.CreateFrom(in field5173_j);
			return true;
		}
		if (name == Type583_b.field5247_R)
		{
			value = VariantUtils.CreateFrom(in field5174_A);
			return true;
		}
		if (name == Type583_b.field5248_r)
		{
			value = VariantUtils.CreateFrom(in field5175_a);
			return true;
		}
		if (name == Type583_b.field5249_S)
		{
			value = VariantUtils.CreateFrom(in field5176_K);
			return true;
		}
		if (name == Type583_b.field5250_s)
		{
			value = VariantUtils.CreateFrom(in field5177_D);
			return true;
		}
		if (name == Type583_b.field5251_T)
		{
			value = VariantUtils.CreateFrom(in field5178_A);
			return true;
		}
		if (name == Type583_b.field5252_t)
		{
			value = VariantUtils.CreateFrom(in field5179_A);
			return true;
		}
		if (name == Type583_b.field5253_U)
		{
			value = VariantUtils.CreateFrom(in field5180_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type583_b.field5213_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type583_b.field5214_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5215_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5216_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5217_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5218_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5219_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5220_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5221_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5222_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type583_b.field5223_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type583_b.field5224_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type583_b.field5225_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type583_b.field5226_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5227_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5228_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5229_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5230_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type583_b.field5231_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type583_b.field5232_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5233_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5234_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5237_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5238_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5239_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5240_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5241_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5242_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5243_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5244_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5245_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5246_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type583_b.field5247_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type583_b.field5248_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type583_b.field5249_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5250_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type583_b.field5251_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type583_b.field5252_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type583_b.field5253_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type583_b.field5235_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type583_b.field5236_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type583_b.field5213_A, Variant.From<Stage>(State));
		P_0.AddProperty(Type583_b.field5214_a, Variant.From<int>(Culprit));
		P_0.AddProperty(Type583_b.field5215_B, Variant.From<float>(Volt));
		P_0.AddProperty(Type583_b.field5216_b, Variant.From<float>(Current));
		P_0.AddProperty(Type583_b.field5217_C, Variant.From<float>(BandLo));
		P_0.AddProperty(Type583_b.field5218_c, Variant.From<float>(BandHi));
		P_0.AddProperty(Type583_b.field5219_D, Variant.From<bool>(Limited));
		P_0.AddProperty(Type583_b.field5220_d, Variant.From<bool>(AutoLimit));
		P_0.AddProperty(Type583_b.field5222_e, Variant.From<float>(Heat));
		P_0.AddProperty(Type583_b.field5223_F, Variant.From<int>(Burns));
		P_0.AddProperty(Type583_b.field5224_f, Variant.From<int>(Wrongs));
		P_0.AddProperty(Type583_b.field5225_G, Variant.From<int>(Selected));
		P_0.AddProperty(Type583_b.field5226_g, Variant.From<int>(FirstDry));
		P_0.AddProperty(Type583_b.field5227_H, Variant.From<bool>(Wiped));
		P_0.AddProperty(Type583_b.field5228_h, Variant.From<bool>(Wiping));
		P_0.AddProperty(Type583_b.field5229_I, Variant.From<bool>(Thermal));
		P_0.AddProperty(Type583_b.field5230_i, Variant.From<bool>(Names));
		P_0.AddProperty(Type583_b.field5236_l, Variant.From<bool>(Framed));
		P_0.AddProperty(Type583_b.field5237_M, Variant.From(in field5164_F));
		P_0.AddProperty(Type583_b.field5238_m, Variant.From(in field5165_f));
		P_0.AddProperty(Type583_b.field5239_N, Variant.From(in field5166_G));
		P_0.AddProperty(Type583_b.field5240_n, Variant.From(in field5167_g));
		P_0.AddProperty(Type583_b.field5241_O, Variant.From(in field5168_H));
		P_0.AddProperty(Type583_b.field5242_o, Variant.From(in field5169_h));
		P_0.AddProperty(Type583_b.field5243_P, Variant.From(in field5170_I));
		P_0.AddProperty(Type583_b.field5244_p, Variant.From(in field5171_i));
		P_0.AddProperty(Type583_b.field5245_Q, Variant.From(in field5172_J));
		P_0.AddProperty(Type583_b.field5246_q, Variant.From(in field5173_j));
		P_0.AddProperty(Type583_b.field5247_R, Variant.From(in field5174_A));
		P_0.AddProperty(Type583_b.field5248_r, Variant.From(in field5175_a));
		P_0.AddProperty(Type583_b.field5249_S, Variant.From(in field5176_K));
		P_0.AddProperty(Type583_b.field5250_s, Variant.From(in field5177_D));
		P_0.AddProperty(Type583_b.field5251_T, Variant.From(in field5178_A));
		P_0.AddProperty(Type583_b.field5252_t, Variant.From(in field5179_A));
		P_0.AddProperty(Type583_b.field5253_U, Variant.From(in field5180_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type583_b.field5213_A, out var value))
		{
			State = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type583_b.field5214_a, out var value2))
		{
			Culprit = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type583_b.field5215_B, out var value3))
		{
			Volt = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5216_b, out var value4))
		{
			Current = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5217_C, out var value5))
		{
			BandLo = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5218_c, out var value6))
		{
			BandHi = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5219_D, out var value7))
		{
			Limited = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5220_d, out var value8))
		{
			AutoLimit = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5222_e, out var value9))
		{
			Heat = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5223_F, out var value10))
		{
			Burns = value10.As<int>();
		}
		if (P_0.TryGetProperty(Type583_b.field5224_f, out var value11))
		{
			Wrongs = value11.As<int>();
		}
		if (P_0.TryGetProperty(Type583_b.field5225_G, out var value12))
		{
			Selected = value12.As<int>();
		}
		if (P_0.TryGetProperty(Type583_b.field5226_g, out var value13))
		{
			FirstDry = value13.As<int>();
		}
		if (P_0.TryGetProperty(Type583_b.field5227_H, out var value14))
		{
			Wiped = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5228_h, out var value15))
		{
			Wiping = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5229_I, out var value16))
		{
			Thermal = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5230_i, out var value17))
		{
			Names = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5236_l, out var value18))
		{
			Framed = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5237_M, out var value19))
		{
			field5164_F = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5238_m, out var value20))
		{
			field5165_f = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5239_N, out var value21))
		{
			field5166_G = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5240_n, out var value22))
		{
			field5167_g = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5241_O, out var value23))
		{
			field5168_H = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5242_o, out var value24))
		{
			field5169_h = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5243_P, out var value25))
		{
			field5170_I = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5244_p, out var value26))
		{
			field5171_i = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5245_Q, out var value27))
		{
			field5172_J = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5246_q, out var value28))
		{
			field5173_j = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5247_R, out var value29))
		{
			field5174_A = value29.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type583_b.field5248_r, out var value30))
		{
			field5175_a = value30.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type583_b.field5249_S, out var value31))
		{
			field5176_K = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type583_b.field5250_s, out var value32))
		{
			field5177_D = value32.As<bool>();
		}
		if (P_0.TryGetProperty(Type583_b.field5251_T, out var value33))
		{
			field5178_A = value33.As<Type587_k>();
		}
		if (P_0.TryGetProperty(Type583_b.field5252_t, out var value34))
		{
			field5179_A = value34.As<Type592_t>();
		}
		if (P_0.TryGetProperty(Type583_b.field5253_U, out var value35))
		{
			field5180_A = value35.As<Type596_L>();
		}
	}

	[CompilerGenerated]
	private Vector2 Method4341_C(int P_0)
	{
		return base.Ctx.Method638_B(Method4310_A(P_0));
	}
}
