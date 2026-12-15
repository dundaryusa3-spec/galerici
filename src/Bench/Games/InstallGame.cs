using System.Collections.Generic;
using System.ComponentModel;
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

[Type730_o(StepKind.Install)]
[ScriptPath("res://src/Bench/Games/InstallGame.cs")]
public class InstallGame : MiniGame
{
	private enum Stage
	{
		Remove,
		Place,
		Press,
		Done
	}

	public class Type366_a : Type733_A
	{
		public static readonly StringName field3027_A = "Takes";

		public static readonly StringName field3028_a = "Begin";

		public static readonly StringName field3029_B = "EnterRemove";

		public static readonly StringName field3030_b = "ClickRadiusPx";

		public static readonly StringName field3031_C = "TryRemove";

		public static readonly StringName field3032_c = "EnterPlace";

		public static readonly StringName field3033_D = "OnDragStarted";

		public static readonly StringName field3034_d = "UpdateCarry";

		public static readonly StringName field3035_E = "CarryLift";

		public static readonly StringName field3036_e = "ResetDragIcon";

		public static readonly StringName field3037_F = "OnDropped";

		public static readonly StringName field3038_f = "EnterPress";

		public static readonly StringName field3039_G = "TryHold";

		public static readonly StringName field3040_g = "StopHold";

		public static readonly StringName field3041_H = "UpdatePress";

		public static readonly StringName field3042_h = "Seat";

		public static readonly StringName field3043_I = "Miss";

		public static readonly StringName field3044_i = "OnInput";

		public static readonly StringName field3045_J = "Tick";

		public static readonly StringName field3046_j = "End";
	}

	public class Type367_B : Type734_a
	{
		public static readonly StringName field3047_A = "OldCard";

		public static readonly StringName field3048_a = "NewPartNote";

		public static readonly StringName field3049_B = "StageName";

		public static readonly StringName field3050_b = "SlotWorld";

		public static readonly StringName field3051_C = "OldWorld";

		public static readonly StringName field3052_c = "Holding";

		public static readonly StringName field3053_D = "Seated";

		public static readonly StringName field3054_d = "NeedsPartUpFront";

		public static readonly StringName field3055_E = "PartName";

		public static readonly StringName field3056_e = "OldPart";

		public static readonly StringName field3057_F = "ScreenPlug";

		public static readonly StringName field3058_f = "_stage";

		public static readonly StringName field3059_G = "_new";

		public static readonly StringName field3060_g = "_ghost";

		public static readonly StringName field3061_H = "_marker";

		public static readonly StringName field3062_h = "_rest";

		public static readonly StringName field3063_I = "_loose";

		public static readonly StringName field3064_i = "_ring";

		public static readonly StringName field3065_J = "_drawer";

		public static readonly StringName field3066_j = "_tag";

		public static readonly StringName field3067_K = "_hadOld";

		public static readonly StringName field3068_k = "_carrying";

		public static readonly StringName field3069_L = "_holding";

		public static readonly StringName field3070_l = "_newWasVisible";

		public static readonly StringName field3071_M = "_seated";

		public static readonly StringName field3072_m = "_misses";

		public static readonly StringName field3073_N = "_earlyReleases";

		public static readonly StringName field3074_n = "_iRemove";

		public static readonly StringName field3075_O = "_iPlace";

		public static readonly StringName field3076_o = "_iPress";

		public static readonly StringName field3077_P = "_dropScore";

		public static readonly StringName field3078_p = "_hold";

		public static readonly StringName field3079_Q = "_travel";

		public static readonly StringName field3080_q = "_timer";

		public static readonly StringName field3081_R = "_slotHeight";

		public static readonly StringName field3082_r = "_settle";

		public static readonly StringName field3083_S = "_lastMouse";

		public static readonly StringName field3084_s = "_holdPoint";

		public static readonly StringName field3085_T = "_box";

		public static readonly StringName field3086_t = "_below";

		public static readonly StringName field3087_U = "_oldId";

		public static readonly StringName field3088_u = "_carried";

		public static readonly StringName field3089_V = "_usedOld";

		public static readonly StringName field3090_v = "_final";
	}

	public class Type368_b : Type735_B
	{
	}

	private Type255_t field2987_A;

	private Stage field2988_A;

	private Node3D field2989_A;

	private Node3D field2990_a;

	private Node3D field2991_B;

	private Transform3D field2992_A;

	private Transform3D field2993_a;

	private Type210_P field2994_A;

	private Type116_i field2995_A;

	private Type493_f field2996_A;

	private bool field2997_A;

	private bool field2998_a;

	private bool field2999_B;

	private bool field3000_b;

	private bool field3001_C;

	private int field3002_A;

	private int field3003_a;

	private int field3004_B = -1;

	private int field3005_b;

	private int field3006_C;

	private float field3007_A = 0.65f;

	private float field3008_a;

	private float field3009_B;

	private float field3010_b = -1f;

	private float field3011_C;

	private float field3012_c;

	private Vector2 field3013_A;

	private Vector3 field3014_A;

	private Aabb field3015_A;

	private float field3016_D;

	private string field3017_A;

	private string field3018_a;

	private bool field3019_c;

	private static readonly Vector2 field3020_a = new Vector2(78f, -74f);

	private float field3021_d = 0.6f;

	private Type1308_t Project => base.Ctx.Ticket?.Resto;

	public string OldCard => field3017_A;

	private string NewPartNote
	{
		get
		{
			int num = Type1218_G.Method12003_a(Project);
			if (num <= 0)
			{
				return Type870_c.Method6855_b("Keaslian tetap");
			}
			return Type870_c.Method6859_A("Keaslian -{0}", num);
		}
	}

	public string StageName => field2988_A.ToString();

	public Vector3 SlotWorld => field2987_A?.field2065_A ?? base.Ctx.Method630_B("device");

	public Vector3 OldWorld
	{
		get
		{
			if (field2987_A?.field2063_A == null)
			{
				return SlotWorld;
			}
			return base.Ctx.Method643_A(field2987_A.field2063_A);
		}
	}

	public bool Holding => field2999_B;

	public bool Seated => field3001_C;

	public override bool NeedsPartUpFront => false;

	private string PartName
	{
		get
		{
			Type1091_D type1091_D = Type1082_a.Method10206_b(base.Step.Part);
			if (type1091_D != null)
			{
				string name = type1091_D.Name;
				if (name != null)
				{
					return Type870_c.Method6855_b(name);
				}
			}
			return Type870_c.Method6855_b("part baru");
		}
	}

	private string OldPart
	{
		get
		{
			if (base.Ctx.Ticket?.Free == null)
			{
				return Type870_c.Method6855_b("Lepas part yang rusak");
			}
			return Type870_c.Method6855_b("Lepas part yang lama");
		}
	}

	private bool ScreenPlug => base.Step.Target == "Flex_LCD";

	public static float LiftRamp => 40f * Type976_p.UiScale;

	public static float LiftFoot => 32f * Type976_p.UiScale;

	private bool Method2695_a(string P_0)
	{
		if (P_0 != null)
		{
			if (!(P_0 == base.Step.Part))
			{
				return P_0 == field3017_A;
			}
			return true;
		}
		return false;
	}

	public override void Virtual_A()
	{
		field2987_A = base.Ctx.Fault.Method1875_c(base.Step);
		field2989_A = field2987_A.field2064_a;
		field2995_A = base.Ctx.Hud.Drawer;
		if (field2989_A == null)
		{
			Method5658_b();
			Method5656_A(0.8f);
			return;
		}
		field2992_A = base.Ctx.Fault.Method1876_a(field2989_A);
		field3000_b = field2989_A.Visible;
		field3011_C = Mathf.Max(0.004f, base.Ctx.Method628_a(field2987_A.field2065_A).Y);
		field2997_A = field2987_A.field2063_A != null && field2987_A.field2063_A.Visible;
		field2995_A.Method1055_A(true);
		field2995_A.Method1054_D(base.Step.Part);
		if (Project != null)
		{
			bool flag = Type841_x.Sim != null && Type841_x.Sim.Method11953_R(base.Step.Target) > 0;
			field3017_A = (flag ? Type116_i.Method1043_A(base.Step.Target) : null);
			field2995_A.Method1047_A(base.Step.Part, flag ? base.Step.Target : null, NewPartNote, Type870_c.Method6855_b("Keaslian tetap"));
		}
		field2995_A.A(Method2712_B);
		field2995_A.A(Method2718_A);
		if (field2997_A)
		{
			if (ScreenPlug)
			{
				base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Cabut konektor layar yang rusak"), Type870_c.Method6859_A("Colok konektor {0} baru di posisi berkedip", PartName), Type870_c.Method6855_b("Tekan konektor sampai terkunci"));
			}
			else
			{
				base.Ctx.Hud.Method883_A(OldPart, (field3017_A != null) ? Type870_c.Method6855_b("Seret part baru atau part lawas ke posisi berkedip") : Type870_c.Method6859_A("Seret {0} ke posisi berkedip", PartName), Type870_c.Method6855_b("Tekan sampai terkunci"));
			}
			field3004_B = 0;
			field3005_b = 1;
			field3006_C = 2;
		}
		else
		{
			if (ScreenPlug)
			{
				base.Ctx.Hud.Method883_A(Type870_c.Method6859_A("Colok konektor {0} baru di posisi berkedip", PartName), Type870_c.Method6855_b("Tekan konektor sampai terkunci"));
			}
			else
			{
				base.Ctx.Hud.Method883_A((field3017_A != null) ? Type870_c.Method6855_b("Seret part baru atau part lawas ke posisi berkedip") : Type870_c.Method6859_A("Seret {0} ke posisi berkedip", PartName), Type870_c.Method6855_b("Tekan sampai terkunci"));
			}
			field3005_b = 0;
			field3006_C = 1;
		}
		if (ScreenPlug)
		{
			field2996_A = new Type493_f();
			base.Ctx.Hud.World.AddChild(field2996_A, forceReadableName: false, InternalMode.Disabled);
			field2996_A.Method3680_A(Type870_c.Method6855_b("Konektor layar"), Type493_f.Arrow.Right);
			base.Ctx.Hud.Method899_A(field2996_A, () => field2987_A.field2065_A, new Vector2(0f - (field2996_A.Size.X * 0.5f + 40f), 0f));
		}
		base.Ctx.Hands.Right.Method800_a(field3011_C + 0.006f);
		base.Ctx.Method658_A(field2987_A.field2065_A, 0.22f);
		if (field2997_A)
		{
			Method2708_b();
		}
		else
		{
			Method2711_c();
		}
	}

	private void Method2708_b()
	{
		field2988_A = Stage.Remove;
		base.Ctx.Method647_A(field2987_A.field2063_A, true, Type1419_p.field13947_G);
		Vector3 vector = base.Ctx.Method643_A(field2987_A.field2063_A);
		field2991_B = base.Ctx.Method650_A(vector + Vector3.Up * 0.0006f, Mathf.Max(0.007f, field2987_A.field2066_A * 1.3f), Type1419_p.field13947_G);
		string text = BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E);
		string text2 = BenchHud.Method874_A(Type870_c.Method6855_b("berkedip merah"), Type1419_p.field13947_G);
		base.Ctx.Hud.Method919_C(ScreenPlug ? Type870_c.Method6859_A("Jepit konektor layar yang {0} dengan pinset: {1} di atasnya untuk mencabutnya.", text2, text) : Type870_c.Method6859_A("Jepit part yang {0} dengan pinset: {1} tepat di atasnya untuk mengangkatnya.", text2, text));
		base.Ctx.Hud.Method918_b(ScreenPlug ? Type870_c.Method6855_b("Cabut konektor layar yang rusak") : OldPart);
	}

	private float Method2709_A(Vector3 P_0)
	{
		return Mathf.Max(38f, field2987_A.field2066_A * base.Ctx.Method640_C(P_0) * 1.1f) * base.Prop1006_L;
	}

	private void Method2710_C()
	{
		Node3D field2063_A = field2987_A.field2063_A;
		Vector3 vector = base.Ctx.Method643_A(field2063_A);
		if (base.Ctx.Method639_b(vector) > Method2709_A(vector))
		{
			Method2724_A(Type870_c.Method6855_b("MELESET!"), base.Ctx.Method636_A(field3011_C));
			return;
		}
		base.Ctx.Hands.Right.Method804_B(0.005f);
		base.Ctx.Method663_A("part_pick");
		base.Ctx.Method655_A(Type870_c.Method6861_a("part", "LEPAS!"), Type1419_p.field13945_F, vector, 32);
		base.Ctx.Method647_A(field2063_A, false);
		if (field2991_B != null)
		{
			field2991_B.QueueFree();
			field2991_B = null;
		}
		base.Ctx.Method671_a(field2063_A, 0.55f);
		if (field2987_A.SameNode)
		{
			base.Ctx.Method654_b(field2063_A);
		}
		base.Ctx.Hud.Method884_A(field3004_B);
		field2988_A = Stage.Done;
		field3010_b = 0.45f;
	}

	private void Method2711_c()
	{
		field2988_A = Stage.Place;
		field2989_A.Visible = false;
		field2989_A.Transform = field2992_A;
		field2990_a = base.Ctx.Method649_A(field2989_A);
		Aabb aabb = base.Ctx.Method645_B(field2990_a ?? field2989_A);
		if (field2987_A.field2066_A <= 0.02f)
		{
			field2991_B = base.Ctx.Method650_A(new Vector3(field2987_A.field2065_A.X, aabb.End.Y + 0.0006f, field2987_A.field2065_A.Z), Mathf.Max(0.007f, field2987_A.field2066_A * 1.3f));
		}
		string text = BenchHud.Method874_A(PartName, Type1419_p.field13943_E);
		string text2 = BenchHud.Method874_A(Type870_c.Method6855_b("Laci Part"), Type1419_p.field13943_E);
		string text3 = BenchHud.Method874_A(Type870_c.Method6855_b("di atas jarimu"), Type1419_p.field13943_E);
		if (Project != null)
		{
			string text4 = BenchHud.Method874_A(NewPartNote, Type1419_p.field13950_h);
			string text5 = BenchHud.Method874_A(Type870_c.Method6855_b("Keaslian tetap"), Type1419_p.field13945_F);
			string text6 = ((field3017_A != null) ? BenchHud.Method874_A(Type870_c.Method6855_b(Type1161_t.Method11171_B(base.Step.Target)), Type1419_p.field13943_E) : null);
			if (text6 != null)
			{
				base.Ctx.Hud.Method919_C(Type976_p.IsMobile ? Type870_c.Method6859_A("Seret {0} ({1}) atau {2} ({3}) ke posisi berkedip.", text, text4, text6, text5) : Type870_c.Method6859_A("Pilih: seret {0} ({1}) atau {2} ({3}) dari {4} ke posisi yang berkedip.", text, text4, text6, text5, text2));
			}
			else
			{
				base.Ctx.Hud.Method919_C(Type976_p.IsMobile ? Type870_c.Method6859_A("Seret {0} ke posisi berkedip. Part baru: {1}.", text, text4) : Type870_c.Method6859_A("Seret {0} dari {1} ke posisi yang berkedip. Part baru: {2}.", text, text2, text4));
			}
		}
		else if (Type976_p.IsMobile)
		{
			base.Ctx.Hud.Method919_C(ScreenPlug ? Type870_c.Method6859_A("Colok {0} di posisi berkedip: melayang {1}. Makin pas, makin bagus.", BenchHud.Method874_A(Type870_c.Method6859_A("konektor {0}", PartName), Type1419_p.field13943_E), text3) : Type870_c.Method6859_A("Seret {0} ke posisi berkedip: part melayang {1}. Makin pas, makin bagus.", text, text3));
		}
		else
		{
			base.Ctx.Hud.Method919_C(ScreenPlug ? Type870_c.Method6859_A("Seret {0} dari {1}, colok {2} di posisi berkedip. Makin pas, makin bagus.", text, text2, BenchHud.Method874_A(Type870_c.Method6855_b("konektornya"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("Seret {0} dari {1} ke posisi yang berkedip. Makin pas, makin bagus hasilnya.", text, text2));
		}
		base.Ctx.Hud.Method918_b(ScreenPlug ? Type870_c.Method6855_b("Colok konektor layar baru") : Type870_c.Method6855_b("Pasang part baru"));
		Aabb aabb2 = (field3015_A = Type260_u.Method1929_b(field2989_A));
		field3016_D = 0f;
		field3014_A = aabb2.GetCenter() + new Vector3(aabb2.Size.X * 0.3f, aabb2.Size.Y * 0.5f, aabb2.Size.Z * 0.3f);
	}

	private void Method2712_B(string P_0)
	{
		if (field2988_A == Stage.Place && Method2695_a(P_0))
		{
			field2998_a = true;
			field3018_a = P_0;
		}
	}

	private void Method2713_D()
	{
		if (!field2998_a)
		{
			return;
		}
		if (field2995_A.Dragging != field3018_a)
		{
			field2998_a = false;
			Method2717_E();
			field2989_A.Visible = false;
			field2989_A.Transform = field2992_A;
			return;
		}
		bool flag = !field2995_A.Method1053_A(base.Ctx.MouseScreen);
		base.Ctx.PointerLift = Method2716_d();
		field2995_A.GhostVisible = !flag || ScreenPlug;
		field2995_A.GhostOffset = ((flag && ScreenPlug) ? (field3020_a + base.Ctx.PointerLift) : Vector2.Zero);
		field2989_A.Visible = flag;
		if (!flag)
		{
			return;
		}
		Basis basis = ((field2989_A.GetParent() is Node3D node3D) ? node3D.GlobalTransform.Basis : Basis.Identity) * field2992_A.Basis * new Basis(Vector3.Right, Mathf.DegToRad(-7f));
		Vector3 tip = base.Ctx.Hands.Right.Tip;
		field2989_A.GlobalTransform = new Transform3D(basis, tip - basis * field3014_A + Vector3.Down * 0.001f);
		if (Type976_p.IsMobile)
		{
			float a = 0f;
			float y = base.Ctx.Method638_B(tip).Y;
			for (int i = 0; i < 8; i++)
			{
				a = Mathf.Max(a, base.Ctx.Method638_B(field2989_A.GlobalTransform * field3015_A.GetEndpoint(i)).Y - y);
			}
			field3016_D = a;
		}
	}

	private Vector2 Method2716_d()
	{
		if (!Type976_p.IsMobile)
		{
			return Vector2.Zero;
		}
		Vector2 mouseScreen = base.Ctx.MouseScreen;
		float num = BenchHud.FingerClearance + field3016_D;
		float num2 = LiftRamp;
		Rect2 panelRect = field2995_A.PanelRect;
		if (panelRect.HasArea())
		{
			panelRect = panelRect.Grow(6f);
			num2 = new Vector2(Mathf.Max(0f, Mathf.Max(panelRect.Position.X - mouseScreen.X, mouseScreen.X - panelRect.End.X)), Mathf.Max(0f, Mathf.Max(panelRect.Position.Y - mouseScreen.Y, mouseScreen.Y - panelRect.End.Y))).Length();
		}
		float num3 = base.Ctx.Hud.Size.Y - Type976_p.SafeBottom - mouseScreen.Y;
		return new Vector2(0f, (0f - num) * Mathf.Clamp(Mathf.Min(num2 / LiftRamp, num3 / LiftFoot), 0f, 1f));
	}

	private void Method2717_E()
	{
		field2995_A.GhostVisible = true;
		field2995_A.GhostOffset = Vector2.Zero;
		base.Ctx.PointerLift = Vector2.Zero;
	}

	private void Method2718_A(string P_0, Vector2 P_1, Vector3 P_2)
	{
		if (field2988_A != Stage.Place)
		{
			return;
		}
		if (!Method2695_a(P_0))
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Bukan part itu"), Type1419_p.field13950_h, null, 32);
			base.Ctx.Method663_A("ui_error", -6f);
			return;
		}
		Method2713_D();
		Vector3 vector = base.Ctx.Method644_a(field2989_A);
		Vector3 vector2 = ((field2990_a != null) ? base.Ctx.Method644_a(field2990_a) : field2987_A.field2065_A);
		float num = new Vector2(vector.X - vector2.X, vector.Z - vector2.Z).Length();
		float num2 = Method5662_B(Mathf.Max(0.004f, field2987_A.field2066_A * 0.22f));
		float num3 = Method5662_B(Mathf.Max(0.008f, field2987_A.field2066_A * 0.5f));
		float num4 = Method5662_B(Mathf.Max(0.016f, field2987_A.field2066_A * 1f));
		field2998_a = false;
		Method2717_E();
		if (num > num4)
		{
			field2989_A.Visible = false;
			field2989_A.Transform = field2992_A;
			Method2724_A(Type870_c.Method6855_b("KURANG PAS!"), vector2);
			return;
		}
		field2995_A.Method1057_b();
		field3019_c = field3017_A != null && P_0 == field3017_A;
		if (Project != null)
		{
			Type841_x.Sim?.Method11977_d(field3019_c);
		}
		Hit hit = ((!(num <= num2)) ? ((num <= num3) ? Hit.Good : Hit.Ok) : Hit.Perfect);
		field3007_A = hit switch
		{
			Hit.Good => 0.85f, 
			Hit.Perfect => 1f, 
			_ => 0.65f, 
		};
		base.Ctx.Method656_A(hit, vector2, hit switch
		{
			Hit.Good => Type870_c.Method6855_b("BAGUS!"), 
			Hit.Perfect => Type870_c.Method6855_b("PAS!"), 
			_ => Type870_c.Method6855_b("AGAK MIRING"), 
		});
		base.Ctx.Method663_A("device_place", -8f, 1.5f);
		if (field2990_a != null)
		{
			field2990_a.QueueFree();
			field2990_a = null;
		}
		if (field2991_B != null)
		{
			field2991_B.QueueFree();
			field2991_B = null;
		}
		float angle = Mathf.DegToRad((hit == Hit.Perfect) ? 2.5f : 5f);
		field2993_a = new Transform3D(field2992_A.Basis * new Basis(Vector3.Forward, angle), field2992_A.Origin + Vector3.Up * 0.0022f);
		field2989_A.Visible = true;
		base.Ctx.Fx.Method713_A(field2989_A, field2993_a, 0.22f);
		field3012_c = 0.24f;
		base.Ctx.Hud.Method884_A(field3005_b);
		Method2719_e();
	}

	private void Method2719_e()
	{
		field2988_A = Stage.Press;
		field3008_a = 0f;
		field2996_A?.Method3681_A();
		field2995_A.Method1054_D(null);
		string text = BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E);
		string text2 = BenchHud.Method874_A(Type870_c.Method6855_b("KLIK"), Type1419_p.field13945_F);
		base.Ctx.Hud.Method919_C(ScreenPlug ? Type870_c.Method6859_A("Tahan {0} di atas konektor sampai bunyi {1}. Jangan digoyang dan jangan dilepas terlalu cepat!", text, text2) : Type870_c.Method6859_A("Tahan {0} di atas part sampai bunyi {1}. Jangan digoyang dan jangan dilepas terlalu cepat!", text, text2));
		base.Ctx.Hud.Method918_b(ScreenPlug ? Type870_c.Method6855_b("Tekan konektor sampai terkunci") : Type870_c.Method6855_b("Tekan sampai terkunci"));
		field2994_A = new Type210_P
		{
			field1894_A = 118f,
			field1895_a = 13f,
			field1900_a = Type1419_p.field13945_F,
			Text = Type870_c.Method6855_b("TAHAN"),
			field1901_A = true
		};
		base.Ctx.Hud.Method899_A(field2994_A, () => field2987_A.field2065_A + Vector3.Up * 0.004f);
	}

	private void Method2720_F()
	{
		Vector3 vector = field2987_A.field2065_A + Vector3.Up * 0.004f;
		if (base.Ctx.Method639_b(vector) > Method2709_A(vector) * 1.15f)
		{
			base.Ctx.Method655_A(ScreenPlug ? Type870_c.Method6855_b("Tekan di atas konektor") : Type870_c.Method6855_b("Tekan di atas part"), Type1419_p.field13950_h, vector, 28);
			base.Ctx.Method663_A("ui_error", -12f);
			return;
		}
		field2999_B = true;
		field3009_B = 0f;
		field3013_A = base.Ctx.MouseScreen;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method799_A(base.Ctx.Method643_A(field2989_A) + Vector3.Up * 0.0015f);
		right.Method802_A(0.0025f);
		base.Ctx.Method663_A("ui_click", -8f, 0.8f);
	}

	private void Method2721_b(string P_0)
	{
		field2999_B = false;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method802_A(0f);
		right.Method800_a(field3011_C + 0.006f);
		if (P_0 != null)
		{
			field3003_a++;
			base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, field2987_A.field2065_A + new Vector3(0f, 0f, 0.034f), 30);
			base.Ctx.Method663_A("qte_miss", -6f);
			Type1419_p.Method14090_a(field2994_A, 6f, 0.2f);
		}
	}

	private void Method2722_A(float P_0)
	{
		Vector3 vector = field2987_A.field2065_A + Vector3.Up * 0.004f;
		if (field2999_B)
		{
			if (!base.Ctx.MouseDown)
			{
				Method2721_b(Type870_c.Method6855_b("BELUM TERKUNCI!"));
			}
			else if (base.Ctx.Method639_b(vector) > Method2709_A(vector) * 1.7f)
			{
				Method2721_b(Type870_c.Method6855_b("GOYANG!"));
			}
			else
			{
				field3009_B += base.Ctx.MouseScreen.DistanceTo(field3013_A);
				field3013_A = base.Ctx.MouseScreen;
				field3008_a += P_0 / (0.95f / Mathf.Sqrt(base.Prop1006_L));
			}
		}
		else
		{
			field3008_a = Mathf.Max(0f, field3008_a - P_0 * 1.6f);
		}
		float num = Mathf.Clamp(field3008_a, 0f, 1f);
		field2994_A.Value = num;
		field2994_A.Text = (field2999_B ? Type1077_y.Method10146_B(num) : Type870_c.Method6855_b("TAHAN"));
		if (field3012_c > 0f)
		{
			field3012_c -= P_0;
		}
		else
		{
			field2989_A.Transform = field2993_a.InterpolateWith(field2992_A, Type1078_Z.Method10154_a(num) * 0.7f);
		}
		if (field2999_B)
		{
			Type86_g right = base.Ctx.Hands.Right;
			right.Method799_A(base.Ctx.Method643_A(field2989_A) + Vector3.Up * 0.0015f);
			right.field901_C = 1f + 1.5f * num;
		}
		if (field3008_a >= 1f)
		{
			Method2723_f();
		}
	}

	private void Method2723_f()
	{
		field2999_B = false;
		field2988_A = Stage.Done;
		field3001_C = true;
		if (field3019_c)
		{
			field7028_b = true;
		}
		else
		{
			Method5658_b();
		}
		base.Ctx.Hud.Method881_A(false);
		field2989_A.Transform = field2992_A;
		Vector3 vector = base.Ctx.Method643_A(field2989_A);
		base.Ctx.Method663_A("part_snap");
		base.Ctx.Method657_a(0.22f);
		base.Ctx.Method662_A(vector, 10, new Color(1f, 0.95f, 0.8f, 0.8f));
		base.Ctx.Method660_A(vector + Vector3.Up * 0.002f, new Color("#FFF1C2"), Mathf.Clamp(field2987_A.field2066_A * 2.6f, 0.02f, 0.05f));
		Type86_g right = base.Ctx.Hands.Right;
		right.field901_C = 1f;
		right.Method802_A(0f);
		right.Method800_a(field3011_C + 0.006f);
		if (field2994_A != null)
		{
			base.Ctx.Hud.Method897_A(field2994_A);
			field2994_A = null;
		}
		base.Ctx.Hud.Method884_A(field3006_C);
		base.Ctx.Hud.Method918_b(ScreenPlug ? Type870_c.Method6855_b("Konektor layar terpasang!") : Type870_c.Method6855_b("Terpasang!"));
		base.Ctx.Hud.Method919_C(null);
		float num = MiniGame.Method5671_A(field3009_B, Method5662_B(16f), 120f);
		float value = 0.55f * field3007_A + 0.45f * num - 0.06f * (float)Mathf.Min(field3002_A, 3) - 0.1f * (float)Mathf.Min(field3003_a, 3);
		field3021_d = Mathf.Clamp(value, 0.15f, 1f);
		base.Ctx.Method656_A((!(field3021_d >= 0.92f)) ? ((field3021_d >= 0.78f) ? Hit.Good : Hit.Ok) : Hit.Perfect, vector, Type870_c.Method6855_b("KLIK!"));
		field3010_b = 0.7f;
	}

	private void Method2724_A(string P_0, Vector3 P_1)
	{
		field3002_A++;
		base.Ctx.Method655_A(P_0, Type1419_p.field13950_h, P_1, 30);
		base.Ctx.Method663_A("qte_miss", -6f);
		base.Ctx.Method657_a(0.12f);
	}

	public override void Virtual_A(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed)
		{
			if (field2988_A == Stage.Remove)
			{
				Method2710_C();
			}
			else if (field2988_A == Stage.Press && !field2999_B)
			{
				Method2720_F();
			}
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		if (field3010_b >= 0f)
		{
			field3010_b -= num;
			if (!(field3010_b >= 0f))
			{
				if (field3001_C)
				{
					Method5656_A(field3021_d);
				}
				else
				{
					Method2711_c();
				}
			}
			return;
		}
		switch (field2988_A)
		{
		case Stage.Place:
		{
			Method2713_D();
			bool flag = (Type841_x.State?.Method6802_A(base.Step.Part) ?? 0) <= 0 && Type116_i.Method1046_b(field3017_A) <= 0 && field2995_A.Dragging == null;
			base.Ctx.Hud.Method926_a(flag ? BenchHud.Method925_D(PartName) : null);
			break;
		}
		case Stage.Press:
			Method2722_A(num);
			break;
		}
	}

	public override void Virtual_a()
	{
		if (field2995_A != null)
		{
			field2995_A.a(Method2712_B);
			field2995_A.a(Method2718_A);
			Method2717_E();
			if (Project != null)
			{
				field2995_A.Method1048_A();
			}
		}
		if (field2989_A != null && !base.Finished)
		{
			field2989_A.Transform = field2992_A;
			field2989_A.Visible = field3000_b && field2988_A == Stage.Remove;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(20)
		{
			new MethodInfo(Type366_a.field3027_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "cardId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3028_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3029_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3030_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3031_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3032_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3033_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3034_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3035_E, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3036_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3037_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "screen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3038_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3039_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3040_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "why", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3041_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3042_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type366_a.field3043_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3044_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type366_a.field3045_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type366_a.field3046_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type366_a.field3027_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2695_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type366_a.field3028_a && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3029_B && P_1.Count == 0)
		{
			Method2708_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3030_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2709_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type366_a.field3031_C && P_1.Count == 0)
		{
			Method2710_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3032_c && P_1.Count == 0)
		{
			Method2711_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3033_D && P_1.Count == 1)
		{
			Method2712_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3034_d && P_1.Count == 0)
		{
			Method2713_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3035_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method2716_d());
			return true;
		}
		if (method == Type366_a.field3036_e && P_1.Count == 0)
		{
			Method2717_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3037_F && P_1.Count == 3)
		{
			Method2718_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3038_f && P_1.Count == 0)
		{
			Method2719_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3039_G && P_1.Count == 0)
		{
			Method2720_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3040_g && P_1.Count == 1)
		{
			Method2721_b(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3041_H && P_1.Count == 1)
		{
			Method2722_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3042_h && P_1.Count == 0)
		{
			Method2723_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3043_I && P_1.Count == 2)
		{
			Method2724_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3044_i && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3045_J && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type366_a.field3046_j && P_1.Count == 0)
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
		if (method == Type366_a.field3027_A)
		{
			return true;
		}
		if (method == Type366_a.field3028_a)
		{
			return true;
		}
		if (method == Type366_a.field3029_B)
		{
			return true;
		}
		if (method == Type366_a.field3030_b)
		{
			return true;
		}
		if (method == Type366_a.field3031_C)
		{
			return true;
		}
		if (method == Type366_a.field3032_c)
		{
			return true;
		}
		if (method == Type366_a.field3033_D)
		{
			return true;
		}
		if (method == Type366_a.field3034_d)
		{
			return true;
		}
		if (method == Type366_a.field3035_E)
		{
			return true;
		}
		if (method == Type366_a.field3036_e)
		{
			return true;
		}
		if (method == Type366_a.field3037_F)
		{
			return true;
		}
		if (method == Type366_a.field3038_f)
		{
			return true;
		}
		if (method == Type366_a.field3039_G)
		{
			return true;
		}
		if (method == Type366_a.field3040_g)
		{
			return true;
		}
		if (method == Type366_a.field3041_H)
		{
			return true;
		}
		if (method == Type366_a.field3042_h)
		{
			return true;
		}
		if (method == Type366_a.field3043_I)
		{
			return true;
		}
		if (method == Type366_a.field3044_i)
		{
			return true;
		}
		if (method == Type366_a.field3045_J)
		{
			return true;
		}
		if (method == Type366_a.field3046_j)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type367_B.field3058_f)
		{
			field2988_A = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type367_B.field3059_G)
		{
			field2989_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type367_B.field3060_g)
		{
			field2990_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type367_B.field3061_H)
		{
			field2991_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type367_B.field3062_h)
		{
			field2992_A = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type367_B.field3063_I)
		{
			field2993_a = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type367_B.field3064_i)
		{
			field2994_A = VariantUtils.ConvertTo<Type210_P>(in value);
			return true;
		}
		if (name == Type367_B.field3065_J)
		{
			field2995_A = VariantUtils.ConvertTo<Type116_i>(in value);
			return true;
		}
		if (name == Type367_B.field3066_j)
		{
			field2996_A = VariantUtils.ConvertTo<Type493_f>(in value);
			return true;
		}
		if (name == Type367_B.field3067_K)
		{
			field2997_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type367_B.field3068_k)
		{
			field2998_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type367_B.field3069_L)
		{
			field2999_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type367_B.field3070_l)
		{
			field3000_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type367_B.field3071_M)
		{
			field3001_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type367_B.field3072_m)
		{
			field3002_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type367_B.field3073_N)
		{
			field3003_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type367_B.field3074_n)
		{
			field3004_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type367_B.field3075_O)
		{
			field3005_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type367_B.field3076_o)
		{
			field3006_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type367_B.field3077_P)
		{
			field3007_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3078_p)
		{
			field3008_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3079_Q)
		{
			field3009_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3080_q)
		{
			field3010_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3081_R)
		{
			field3011_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3082_r)
		{
			field3012_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3083_S)
		{
			field3013_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type367_B.field3084_s)
		{
			field3014_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type367_B.field3085_T)
		{
			field3015_A = VariantUtils.ConvertTo<Aabb>(in value);
			return true;
		}
		if (name == Type367_B.field3086_t)
		{
			field3016_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type367_B.field3087_U)
		{
			field3017_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type367_B.field3088_u)
		{
			field3018_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type367_B.field3089_V)
		{
			field3019_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type367_B.field3090_v)
		{
			field3021_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type367_B.field3047_A)
		{
			from = OldCard;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type367_B.field3048_a)
		{
			from = NewPartNote;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type367_B.field3049_B)
		{
			from = StageName;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector3 from2;
		if (name == Type367_B.field3050_b)
		{
			from2 = SlotWorld;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type367_B.field3051_C)
		{
			from2 = OldWorld;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type367_B.field3052_c)
		{
			from3 = Holding;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type367_B.field3053_D)
		{
			from3 = Seated;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type367_B.field3054_d)
		{
			from3 = NeedsPartUpFront;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type367_B.field3055_E)
		{
			from = PartName;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type367_B.field3056_e)
		{
			from = OldPart;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type367_B.field3057_F)
		{
			from3 = ScreenPlug;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type367_B.field3058_f)
		{
			value = VariantUtils.CreateFrom(in field2988_A);
			return true;
		}
		if (name == Type367_B.field3059_G)
		{
			value = VariantUtils.CreateFrom(in field2989_A);
			return true;
		}
		if (name == Type367_B.field3060_g)
		{
			value = VariantUtils.CreateFrom(in field2990_a);
			return true;
		}
		if (name == Type367_B.field3061_H)
		{
			value = VariantUtils.CreateFrom(in field2991_B);
			return true;
		}
		if (name == Type367_B.field3062_h)
		{
			value = VariantUtils.CreateFrom(in field2992_A);
			return true;
		}
		if (name == Type367_B.field3063_I)
		{
			value = VariantUtils.CreateFrom(in field2993_a);
			return true;
		}
		if (name == Type367_B.field3064_i)
		{
			value = VariantUtils.CreateFrom(in field2994_A);
			return true;
		}
		if (name == Type367_B.field3065_J)
		{
			value = VariantUtils.CreateFrom(in field2995_A);
			return true;
		}
		if (name == Type367_B.field3066_j)
		{
			value = VariantUtils.CreateFrom(in field2996_A);
			return true;
		}
		if (name == Type367_B.field3067_K)
		{
			value = VariantUtils.CreateFrom(in field2997_A);
			return true;
		}
		if (name == Type367_B.field3068_k)
		{
			value = VariantUtils.CreateFrom(in field2998_a);
			return true;
		}
		if (name == Type367_B.field3069_L)
		{
			value = VariantUtils.CreateFrom(in field2999_B);
			return true;
		}
		if (name == Type367_B.field3070_l)
		{
			value = VariantUtils.CreateFrom(in field3000_b);
			return true;
		}
		if (name == Type367_B.field3071_M)
		{
			value = VariantUtils.CreateFrom(in field3001_C);
			return true;
		}
		if (name == Type367_B.field3072_m)
		{
			value = VariantUtils.CreateFrom(in field3002_A);
			return true;
		}
		if (name == Type367_B.field3073_N)
		{
			value = VariantUtils.CreateFrom(in field3003_a);
			return true;
		}
		if (name == Type367_B.field3074_n)
		{
			value = VariantUtils.CreateFrom(in field3004_B);
			return true;
		}
		if (name == Type367_B.field3075_O)
		{
			value = VariantUtils.CreateFrom(in field3005_b);
			return true;
		}
		if (name == Type367_B.field3076_o)
		{
			value = VariantUtils.CreateFrom(in field3006_C);
			return true;
		}
		if (name == Type367_B.field3077_P)
		{
			value = VariantUtils.CreateFrom(in field3007_A);
			return true;
		}
		if (name == Type367_B.field3078_p)
		{
			value = VariantUtils.CreateFrom(in field3008_a);
			return true;
		}
		if (name == Type367_B.field3079_Q)
		{
			value = VariantUtils.CreateFrom(in field3009_B);
			return true;
		}
		if (name == Type367_B.field3080_q)
		{
			value = VariantUtils.CreateFrom(in field3010_b);
			return true;
		}
		if (name == Type367_B.field3081_R)
		{
			value = VariantUtils.CreateFrom(in field3011_C);
			return true;
		}
		if (name == Type367_B.field3082_r)
		{
			value = VariantUtils.CreateFrom(in field3012_c);
			return true;
		}
		if (name == Type367_B.field3083_S)
		{
			value = VariantUtils.CreateFrom(in field3013_A);
			return true;
		}
		if (name == Type367_B.field3084_s)
		{
			value = VariantUtils.CreateFrom(in field3014_A);
			return true;
		}
		if (name == Type367_B.field3085_T)
		{
			value = VariantUtils.CreateFrom(in field3015_A);
			return true;
		}
		if (name == Type367_B.field3086_t)
		{
			value = VariantUtils.CreateFrom(in field3016_D);
			return true;
		}
		if (name == Type367_B.field3087_U)
		{
			value = VariantUtils.CreateFrom(in field3017_A);
			return true;
		}
		if (name == Type367_B.field3088_u)
		{
			value = VariantUtils.CreateFrom(in field3018_a);
			return true;
		}
		if (name == Type367_B.field3089_V)
		{
			value = VariantUtils.CreateFrom(in field3019_c);
			return true;
		}
		if (name == Type367_B.field3090_v)
		{
			value = VariantUtils.CreateFrom(in field3021_d);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type367_B.field3058_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type367_B.field3059_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type367_B.field3060_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type367_B.field3061_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type367_B.field3062_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type367_B.field3063_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type367_B.field3064_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type367_B.field3065_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type367_B.field3066_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3067_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3068_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3069_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3070_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3071_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type367_B.field3072_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type367_B.field3073_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type367_B.field3074_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type367_B.field3075_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type367_B.field3076_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3077_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3078_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3079_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3080_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3081_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3082_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type367_B.field3083_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type367_B.field3084_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Aabb, Type367_B.field3085_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3086_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3087_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3088_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3089_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3047_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3048_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3049_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type367_B.field3050_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type367_B.field3051_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3052_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3053_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3054_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3055_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type367_B.field3056_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type367_B.field3057_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type367_B.field3090_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type367_B.field3058_f, Variant.From(in field2988_A));
		P_0.AddProperty(Type367_B.field3059_G, Variant.From(in field2989_A));
		P_0.AddProperty(Type367_B.field3060_g, Variant.From(in field2990_a));
		P_0.AddProperty(Type367_B.field3061_H, Variant.From(in field2991_B));
		P_0.AddProperty(Type367_B.field3062_h, Variant.From(in field2992_A));
		P_0.AddProperty(Type367_B.field3063_I, Variant.From(in field2993_a));
		P_0.AddProperty(Type367_B.field3064_i, Variant.From(in field2994_A));
		P_0.AddProperty(Type367_B.field3065_J, Variant.From(in field2995_A));
		P_0.AddProperty(Type367_B.field3066_j, Variant.From(in field2996_A));
		P_0.AddProperty(Type367_B.field3067_K, Variant.From(in field2997_A));
		P_0.AddProperty(Type367_B.field3068_k, Variant.From(in field2998_a));
		P_0.AddProperty(Type367_B.field3069_L, Variant.From(in field2999_B));
		P_0.AddProperty(Type367_B.field3070_l, Variant.From(in field3000_b));
		P_0.AddProperty(Type367_B.field3071_M, Variant.From(in field3001_C));
		P_0.AddProperty(Type367_B.field3072_m, Variant.From(in field3002_A));
		P_0.AddProperty(Type367_B.field3073_N, Variant.From(in field3003_a));
		P_0.AddProperty(Type367_B.field3074_n, Variant.From(in field3004_B));
		P_0.AddProperty(Type367_B.field3075_O, Variant.From(in field3005_b));
		P_0.AddProperty(Type367_B.field3076_o, Variant.From(in field3006_C));
		P_0.AddProperty(Type367_B.field3077_P, Variant.From(in field3007_A));
		P_0.AddProperty(Type367_B.field3078_p, Variant.From(in field3008_a));
		P_0.AddProperty(Type367_B.field3079_Q, Variant.From(in field3009_B));
		P_0.AddProperty(Type367_B.field3080_q, Variant.From(in field3010_b));
		P_0.AddProperty(Type367_B.field3081_R, Variant.From(in field3011_C));
		P_0.AddProperty(Type367_B.field3082_r, Variant.From(in field3012_c));
		P_0.AddProperty(Type367_B.field3083_S, Variant.From(in field3013_A));
		P_0.AddProperty(Type367_B.field3084_s, Variant.From(in field3014_A));
		P_0.AddProperty(Type367_B.field3085_T, Variant.From(in field3015_A));
		P_0.AddProperty(Type367_B.field3086_t, Variant.From(in field3016_D));
		P_0.AddProperty(Type367_B.field3087_U, Variant.From(in field3017_A));
		P_0.AddProperty(Type367_B.field3088_u, Variant.From(in field3018_a));
		P_0.AddProperty(Type367_B.field3089_V, Variant.From(in field3019_c));
		P_0.AddProperty(Type367_B.field3090_v, Variant.From(in field3021_d));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type367_B.field3058_f, out var value))
		{
			field2988_A = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type367_B.field3059_G, out var value2))
		{
			field2989_A = value2.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type367_B.field3060_g, out var value3))
		{
			field2990_a = value3.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type367_B.field3061_H, out var value4))
		{
			field2991_B = value4.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type367_B.field3062_h, out var value5))
		{
			field2992_A = value5.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type367_B.field3063_I, out var value6))
		{
			field2993_a = value6.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type367_B.field3064_i, out var value7))
		{
			field2994_A = value7.As<Type210_P>();
		}
		if (P_0.TryGetProperty(Type367_B.field3065_J, out var value8))
		{
			field2995_A = value8.As<Type116_i>();
		}
		if (P_0.TryGetProperty(Type367_B.field3066_j, out var value9))
		{
			field2996_A = value9.As<Type493_f>();
		}
		if (P_0.TryGetProperty(Type367_B.field3067_K, out var value10))
		{
			field2997_A = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type367_B.field3068_k, out var value11))
		{
			field2998_a = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type367_B.field3069_L, out var value12))
		{
			field2999_B = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type367_B.field3070_l, out var value13))
		{
			field3000_b = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type367_B.field3071_M, out var value14))
		{
			field3001_C = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type367_B.field3072_m, out var value15))
		{
			field3002_A = value15.As<int>();
		}
		if (P_0.TryGetProperty(Type367_B.field3073_N, out var value16))
		{
			field3003_a = value16.As<int>();
		}
		if (P_0.TryGetProperty(Type367_B.field3074_n, out var value17))
		{
			field3004_B = value17.As<int>();
		}
		if (P_0.TryGetProperty(Type367_B.field3075_O, out var value18))
		{
			field3005_b = value18.As<int>();
		}
		if (P_0.TryGetProperty(Type367_B.field3076_o, out var value19))
		{
			field3006_C = value19.As<int>();
		}
		if (P_0.TryGetProperty(Type367_B.field3077_P, out var value20))
		{
			field3007_A = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3078_p, out var value21))
		{
			field3008_a = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3079_Q, out var value22))
		{
			field3009_B = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3080_q, out var value23))
		{
			field3010_b = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3081_R, out var value24))
		{
			field3011_C = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3082_r, out var value25))
		{
			field3012_c = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3083_S, out var value26))
		{
			field3013_A = value26.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type367_B.field3084_s, out var value27))
		{
			field3014_A = value27.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type367_B.field3085_T, out var value28))
		{
			field3015_A = value28.As<Aabb>();
		}
		if (P_0.TryGetProperty(Type367_B.field3086_t, out var value29))
		{
			field3016_D = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type367_B.field3087_U, out var value30))
		{
			field3017_A = value30.As<string>();
		}
		if (P_0.TryGetProperty(Type367_B.field3088_u, out var value31))
		{
			field3018_a = value31.As<string>();
		}
		if (P_0.TryGetProperty(Type367_B.field3089_V, out var value32))
		{
			field3019_c = value32.As<bool>();
		}
		if (P_0.TryGetProperty(Type367_B.field3090_v, out var value33))
		{
			field3021_d = value33.As<float>();
		}
	}

	[CompilerGenerated]
	private Vector3 Method2738_G()
	{
		return field2987_A.field2065_A;
	}

	[CompilerGenerated]
	private Vector3 Method2739_g()
	{
		return field2987_A.field2065_A + Vector3.Up * 0.004f;
	}
}
