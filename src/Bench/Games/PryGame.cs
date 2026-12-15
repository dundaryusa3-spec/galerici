using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_f;

[Type730_o(StepKind.Pry)]
[ScriptPath("res://src/Bench/Games/PryGame.cs")]
public class PryGame : MiniGame
{
	public enum Stage
	{
		Stick,
		Lift,
		Handover,
		Insert,
		Clips,
		LiftOff,
		Done
	}

	public class Type475_a : Type733_A
	{
		public static readonly StringName field3963_A = "PipOf";

		public static readonly StringName field3964_a = "PullPixels";

		public static readonly StringName field3965_B = "ClipAt";

		public static readonly StringName field3966_b = "ClipFree";

		public static readonly StringName field3967_C = "ClipQuality";

		public static readonly StringName field3968_c = "Begin";

		public static readonly StringName field3969_D = "Tick";

		public static readonly StringName field3970_d = "OnTimer";

		public static readonly StringName field3971_E = "OnInput";

		public static readonly StringName field3972_e = "OnToolChanged";

		public static readonly StringName field3973_F = "End";

		public static readonly StringName field3974_f = "Tilted";

		public static readonly StringName field3975_G = "ApplyTilt";

		public static readonly StringName field3976_g = "EnterStick";

		public static readonly StringName field3977_H = "TryStick";

		public static readonly StringName field3978_h = "BeginPull";

		public static readonly StringName field3979_I = "TickLift";

		public static readonly StringName field3980_i = "OverPull";

		public static readonly StringName field3981_J = "CrackMark";

		public static readonly StringName field3982_j = "EnterHandover";

		public static readonly StringName field3983_K = "TakeOver";

		public static readonly StringName field3984_k = "TickHandover";

		public static readonly StringName field3985_L = "EnterInsert";

		public static readonly StringName field3986_l = "ShowClips";

		public static readonly StringName field3987_M = "MakeTipMarker";

		public static readonly StringName field3988_m = "PlaceTail";

		public static readonly StringName field3989_N = "StartClips";

		public static readonly StringName field3990_n = "ShowClipStatus";

		public static readonly StringName field3991_O = "TickClips";

		public static readonly StringName field3992_o = "TryPry";

		public static readonly StringName field3993_P = "FreeClip";

		public static readonly StringName field3994_p = "ForceOff";

		public static readonly StringName field3995_Q = "LiftOff";

		public static readonly StringName field3996_q = "FlyCover";

		public static readonly StringName field3997_R = "CoverDown";
	}

	public class Type476_B : Type734_a
	{
		public static readonly StringName field3998_A = "StartTool";

		public static readonly StringName field3999_a = "Phase";

		public static readonly StringName field4000_B = "Gap01";

		public static readonly StringName field4001_b = "GreenFrom";

		public static readonly StringName field4002_C = "GreenTo";

		public static readonly StringName field4003_c = "StickPoint";

		public static readonly StringName field4004_D = "ClipCount";

		public static readonly StringName field4005_d = "MarkerS";

		public static readonly StringName field4006_E = "MarkerSpeed";

		public static readonly StringName field4007_e = "FullSpeed";

		public static readonly StringName field4008_F = "Window";

		public static readonly StringName field4009_f = "PerfectWindow";

		public static readonly StringName field4010_G = "Cracks";

		public static readonly StringName field4011_g = "OverPulls";

		public static readonly StringName field4012_H = "FinalScore";

		public static readonly StringName field4013_h = "GapGauge";

		public static readonly StringName field4014_I = "CoverTopHeight";

		public static readonly StringName field4015_i = "Ramp";

		public static readonly StringName field4016_J = "Mercy";

		public static readonly StringName field4017_j = "_stage";

		public static readonly StringName field4018_K = "_cover";

		public static readonly StringName field4019_k = "_stickMarker";

		public static readonly StringName field4020_L = "_tipRing";

		public static readonly StringName field4021_l = "_right";

		public static readonly StringName field4022_M = "_left";

		public static readonly StringName field4023_m = "_closed";

		public static readonly StringName field4024_N = "_liftFrom";

		public static readonly StringName field4025_n = "_restTarget";

		public static readonly StringName field4026_O = "_hinge";

		public static readonly StringName field4027_o = "_stickLocal";

		public static readonly StringName field4028_P = "_gauge";

		public static readonly StringName field4029_p = "_holdRing";

		public static readonly StringName field4030_Q = "_strip";

		public static readonly StringName field4031_q = "_tween";

		public static readonly StringName field4032_R = "_pulling";

		public static readonly StringName field4033_r = "_revealed";

		public static readonly StringName field4034_S = "_wasGreen";

		public static readonly StringName field4035_s = "_gap";

		public static readonly StringName field4036_T = "_creep";

		public static readonly StringName field4037_t = "_hold";

		public static readonly StringName field4038_U = "_redTime";

		public static readonly StringName field4039_u = "_lock";

		public static readonly StringName field4040_V = "_pullOrigin";

		public static readonly StringName field4041_v = "_greenLo";

		public static readonly StringName field4042_W = "_greenHi";

		public static readonly StringName field4043_w = "_crackAt";

		public static readonly StringName field4044_X = "_tilt";

		public static readonly StringName field4045_x = "_kick";

		public static readonly StringName field4046_Y = "_stretch";

		public static readonly StringName field4047_y = "_timer";

		public static readonly StringName field4048_Z = "_final";

		public static readonly StringName field4049_z = "_clock";

		public static readonly StringName field4050_aA = "_overPulls";

		public static readonly StringName field4051_aa = "_cracks";

		public static readonly StringName field4052_aB = "_streak";

		public static readonly StringName field4053_ab = "_statusKey";

		public static readonly StringName field4054_aC = "_clipS";

		public static readonly StringName field4055_ac = "_quality";

		public static readonly StringName field4056_aD = "_clipRing";

		public static readonly StringName field4057_ad = "_clipTab";

		public static readonly StringName field4058_aE = "_tail";

		public static readonly StringName field4059_ae = "_clipMat";

		public static readonly StringName field4060_aF = "_markerS";

		public static readonly StringName field4061_af = "_startS";

		public static readonly StringName field4062_aG = "_speed";

		public static readonly StringName field4063_ag = "_window";

		public static readonly StringName field4064_aH = "_travel";

		public static readonly StringName field4065_ah = "_clickLock";

		public static readonly StringName field4066_aI = "_twist";

		public static readonly StringName field4067_ai = "_lead";

		public static readonly StringName field4068_aJ = "_freed";

		public static readonly StringName field4069_aj = "_first";
	}

	public class Type477_b : Type735_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type478_C
	{
		public CylinderMesh field4070_A;
	}

	private const float field3890_A = 300f;

	private const float field3891_a = 1f;

	private const float field3892_B = 7.5f;

	private const float field3893_b = 2.3f;

	private const float field3894_C = 0.5f;

	private const int field3895_A = 6;

	private const int field3896_a = 3;

	private static readonly Vector3 field3897_A = new Vector3(-0.15f, 0f, 0.192f);

	private Stage field3898_A;

	private Type706_n field3899_A;

	private Node3D field3900_A;

	private Node3D field3901_a;

	private Node3D field3902_B;

	private Type86_g field3903_A;

	private Type86_g field3904_a;

	private Transform3D field3905_A;

	private Transform3D field3906_a;

	private Transform3D field3907_B;

	private Vector3 field3908_a;

	private Vector3 field3909_B;

	private Type238_R field3910_A;

	private Type210_P field3911_A;

	private Type468_E field3912_A;

	private Tween field3913_A;

	private bool field3914_A;

	private bool field3915_a;

	private bool field3916_B;

	private float field3917_c;

	private float field3918_D;

	private float field3919_d;

	private float field3920_E;

	private float field3921_e;

	private float field3922_F;

	private float field3923_f;

	private float field3924_G;

	private float field3925_g;

	private float field3926_H;

	private float field3927_h;

	private float field3928_I = -40f;

	private float field3929_i = -1f;

	private float field3930_J = 0.6f;

	private float field3931_j;

	private int field3932_B;

	private int field3933_b;

	private int field3934_C;

	private int field3935_c = -1;

	private float[] field3936_A;

	private bool[] field3937_A;

	private float[] field3938_a;

	private Node3D[] field3939_A;

	private Node3D[] field3940_a;

	private Node3D[] field3941_B;

	private StandardMaterial3D[] field3942_A;

	private float field3943_K;

	private float field3944_k;

	private float field3945_L;

	private float field3946_l;

	private float field3947_M;

	private float field3948_m;

	private float field3949_N;

	private float field3950_n;

	private int field3951_D;

	private int field3952_d;

	private const float field3953_O = 0.3f;

	private const float field3954_o = 0.9f;

	public override string StartTool => "suction";

	public Stage Phase => field3898_A;

	public Type706_n Path => field3899_A;

	public float Gap01 => field3917_c;

	public float GreenFrom => field3923_f;

	public float GreenTo => field3924_G;

	public Vector3 StickPoint
	{
		get
		{
			if (field3900_A == null)
			{
				return base.Ctx.Method630_B("device");
			}
			return field3900_A.GlobalTransform * field3909_B;
		}
	}

	public int ClipCount
	{
		get
		{
			float[] array = field3936_A;
			if (array == null)
			{
				return 0;
			}
			return array.Length;
		}
	}

	public float MarkerS => field3943_K;

	public float MarkerSpeed => field3945_L * Ramp;

	public float FullSpeed => field3945_L;

	public float Window => field3946_l * Mercy;

	public float PerfectWindow => Window * 0.5f;

	public int Cracks => field3933_b;

	public int OverPulls => field3932_B;

	public float FinalScore => field3930_J;

	public Control GapGauge
	{
		get
		{
			if (!GodotObject.IsInstanceValid(field3910_A))
			{
				return null;
			}
			return field3910_A;
		}
	}

	private float CoverTopHeight => base.Ctx.Method628_a(StickPoint).Y;

	private float Ramp => Mathf.Clamp((field3950_n - 0.3f) / 0.9f, 0f, 1f);

	private float Mercy => Mathf.Clamp(1f + 0.1f * (field3947_M / Mathf.Max(0.01f, field3899_A.Length) - 2f), 1f, 1.6f);

	private int Method3482_A(int P_0)
	{
		if (field3936_A != null && P_0 >= 0)
		{
			return (P_0 - field3952_d + field3936_A.Length) % field3936_A.Length;
		}
		return -1;
	}

	public float Method3489_A(float P_0)
	{
		return P_0 * 300f;
	}

	public float Method3492_a(int P_0)
	{
		return field3936_A[P_0];
	}

	public bool Method3493_B(int P_0)
	{
		return field3937_A[P_0];
	}

	public float Method3494_b(int P_0)
	{
		return field3938_a[P_0];
	}

	public override void Virtual_A()
	{
		field3900_A = base.Ctx.Method641_b("BackCover");
		field3899_A = Type706_n.Method5396_A(base.Ctx);
		field3903_A = base.Ctx.Hands.Right;
		field3904_a = base.Ctx.Hands.Left;
		if (field3900_A == null)
		{
			Method5656_A(0.8f);
			return;
		}
		field3905_A = base.Ctx.Fault.Method1896_C();
		Aabb aabb = Type260_u.Method1929_b(field3900_A);
		field3908_a = new Vector3(aabb.GetCenter().X, aabb.Position.Y, aabb.Position.Z);
		field3909_B = new Vector3(aabb.GetCenter().X, aabb.End.Y, aabb.Position.Z + aabb.Size.Z * 0.72f);
		float num = base.Ctx.Method624_A("suction");
		float num2 = Mathf.Min(0.2f, 0.11f * num);
		field3923_f = 0.54f - num2;
		field3924_G = 0.54f + num2;
		field3925_g = field3924_G + (1f - field3924_G) * 0.62f;
		field3910_A = new Type238_R();
		field3910_A.Method1775_A(0f, field3923_f, Type1419_p.field13943_E, Type870_c.Method6855_b("KURANG"), Type870_c.Method6855_b("(tarik lagi)"));
		field3910_A.Method1775_A(field3923_f, field3924_G, Type1419_p.field13945_F, Type870_c.Method6855_b("PAS"), Type870_c.Method6855_b("(tahan 1 detik)"));
		field3910_A.Method1775_A(field3924_G, 1f, Type1419_p.field13947_G, Type870_c.Method6855_b("RETAK!"), Type870_c.Method6855_b("(terlalu kuat)"));
		base.Ctx.Hud.Method896_A(HudSlot.Side, field3910_A);
		base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Tempel suction cup di casing"), Type870_c.Method6855_b("Tarik & tahan celah di zona HIJAU"), Type870_c.Method6855_b("Congkel 8 pengait pakai spudger"));
		base.Ctx.Hud.Method882_B(null);
		base.Ctx.Method658_A(field3899_A.Centre + new Vector3(0f, 0f, 0.012f), 0.1f);
		field3904_a.Method799_A(base.Ctx.Method627_A(base.Ctx.Layout.Method1122_A("device") + field3897_A));
		base.Ctx.Method664_A("tape_stretch_loop", -40f);
		Method3513_C();
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		field3931_j += num;
		if (field3929_i >= 0f)
		{
			field3929_i -= num;
			if (field3929_i < 0f)
			{
				Method3506_b();
			}
		}
		switch (field3898_A)
		{
		case Stage.Lift:
			Method3516_B(num);
			break;
		case Stage.Handover:
			Method3521_b(num);
			break;
		case Stage.Insert:
			Method3512_A(num, 2.3f + 1.7500002f * Mathf.Clamp(field3929_i / 0.5f, 0f, 1f));
			break;
		case Stage.Clips:
			if (base.Ctx.ToolOk)
			{
				Method3531_c(num);
			}
			break;
		}
		field3928_I = Mathf.Lerp(field3928_I, (field3898_A == Stage.Lift && field3914_A) ? (-24f + 16f * Mathf.Clamp(field3917_c, 0f, 1f)) : (-46f), Type1078_Z.Method10151_A(10f, num));
		base.Ctx.Method665_a("tape_stretch_loop", field3928_I, 0.8f + 0.55f * Mathf.Clamp(field3917_c, 0f, 1f));
	}

	private void Method3506_b()
	{
		switch (field3898_A)
		{
		case Stage.Handover:
			Method3520_e();
			break;
		case Stage.Insert:
			Method3526_g();
			break;
		case Stage.Done:
			Method5656_A(field3930_J);
			break;
		case Stage.Clips:
		case Stage.LiftOff:
			break;
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		bool flag = P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed;
		bool flag2 = P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && inputEventKey.Keycode == Key.Space;
		switch (field3898_A)
		{
		case Stage.Stick:
			if (flag)
			{
				Method3514_c();
			}
			break;
		case Stage.Lift:
			if (flag && field3921_e <= 0f)
			{
				Method3515_D();
			}
			break;
		case Stage.Clips:
			if (flag || flag2)
			{
				Method3532_h();
			}
			break;
		case Stage.Handover:
		case Stage.Insert:
			break;
		}
	}

	public override void Virtual_A(string P_0)
	{
		if (field3898_A == Stage.Lift && P_0 != "suction")
		{
			field3914_A = false;
			field3917_c = 0f;
			field3919_d = 0f;
			Method3512_A(0f, 0f);
			Method3513_C();
		}
		else if (field3898_A == Stage.Stick && P_0 == "suction")
		{
			field3903_A.Method800_a(CoverTopHeight + 0.012f);
		}
	}

	public override void Virtual_a()
	{
		field3913_A?.Kill();
		field3913_A = null;
		if (field3900_A != null)
		{
			if (base.Finished)
			{
				base.Ctx.Fault.Method1897_C(true);
			}
			else
			{
				base.Ctx.Fault.Method1897_C(false);
			}
		}
	}

	private Transform3D Method3511_a(float P_0)
	{
		Basis basis = new Basis(Vector3.Right, 0f - Mathf.DegToRad(P_0));
		return field3905_A * new Transform3D(basis, field3908_a - basis * field3908_a);
	}

	private void Method3512_A(float P_0, float P_1)
	{
		field3927_h = Mathf.Max(0f, field3927_h - P_0 * 5f);
		field3926_H = ((P_0 <= 0f) ? P_1 : Mathf.Lerp(field3926_H, P_1, Type1078_Z.Method10151_A(14f, P_0)));
		if (field3900_A != null)
		{
			field3900_A.Transform = Method3511_a(field3926_H + field3927_h * 0.9f);
		}
	}

	private void Method3513_C()
	{
		field3898_A = Stage.Stick;
		field3914_A = false;
		if (field3901_a == null || !GodotObject.IsInstanceValid(field3901_a))
		{
			field3901_a = base.Ctx.Method650_A(StickPoint + Vector3.Up * 0.0008f, 0.02f);
		}
		field3901_a.Visible = true;
		field3903_A.field900_b = 0.065f;
		field3903_A.Method802_A(0f);
		field3903_A.Method800_a(CoverTopHeight + 0.012f);
		base.Ctx.Hud.Method884_A(0, false);
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Tempel suction cup di casing bagian bawah"));
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} lingkaran kuning di casing bagian bawah untuk menempelkan suction cup.", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E)));
		if (GodotObject.IsInstanceValid(field3911_A))
		{
			base.Ctx.Hud.Method897_A(field3911_A);
			field3911_A = null;
		}
	}

	private void Method3514_c()
	{
		Vector3 stickPoint = StickPoint;
		float num = Mathf.Max(70f, 0.03f * base.Ctx.Method640_C(stickPoint)) * base.Ctx.Method624_A("suction");
		if (base.Ctx.Method639_b(stickPoint) > num)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Tempel di lingkaran kuning"), Type1419_p.field13943_E, base.Ctx.Method636_A(CoverTopHeight), 32);
			base.Ctx.Method663_A("ui_error", -12f);
			return;
		}
		field3898_A = Stage.Lift;
		field3901_a.Visible = false;
		field3903_A.field900_b = 0.035f;
		field3903_A.Method799_A(stickPoint);
		field3903_A.Method804_B(0.003f, 0.2f);
		base.Ctx.Method663_A("part_snap", -6f, 0.7f);
		base.Ctx.Method655_A(Type870_c.Method6855_b("NEMPEL!"), Type1419_p.field13945_F, stickPoint, 30);
		base.Ctx.Method662_A(stickPoint, 6, new Color(1f, 1f, 1f, 0.5f));
		base.Ctx.Hud.Method884_A(0);
		field3935_c = -1;
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tahan {0} + tarik {1} sampai {2}, lalu tahan. Kena {3}? Kendorkan!", BenchHud.Method874_A("[lb]LMB[rb]", Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("ke atas"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F), BenchHud.Method874_A(Type870_c.Method6855_b("MERAH"), Type1419_p.field13947_G)));
		field3911_A = new Type210_P
		{
			field1894_A = 104f,
			field1895_a = 12f,
			field1900_a = Type1419_p.field13945_F,
			Text = Type870_c.Method6855_b("TARIK")
		};
		base.Ctx.Hud.Method899_A(field3911_A, () => StickPoint + Vector3.Up * 0.004f, new Vector2(118f, -20f));
		Method3515_D();
	}

	private void Method3515_D()
	{
		field3914_A = true;
		field3922_F = base.Ctx.MouseScreen.Y;
		field3918_D = 0f;
	}

	private void Method3516_B(float P_0)
	{
		field3921_e = Mathf.Max(0f, field3921_e - P_0);
		if (field3914_A && (!base.Ctx.MouseDown || !base.Ctx.ToolOk))
		{
			field3914_A = false;
		}
		float num = (field3914_A ? Mathf.Clamp((field3922_F - base.Ctx.MouseScreen.Y) / 300f, 0f, 1.2f) : 0f);
		bool flag = field3917_c >= field3923_f && field3917_c <= field3924_G;
		field3918_D = (field3914_A ? Mathf.Min(0.09f, field3918_D + (flag ? 0.05f : 0.015f) * P_0) : 0f);
		float to = ((num > 0.02f) ? (num + field3918_D + 0.006f * Mathf.Sin(field3931_j * 9f)) : 0f);
		field3917_c = Mathf.Lerp(field3917_c, to, Type1078_Z.Method10151_A(field3914_A ? 9f : 13f, P_0));
		if (field3917_c < 0.002f)
		{
			field3917_c = 0f;
		}
		if (flag)
		{
			field3919_d += P_0 / 1f;
		}
		else
		{
			field3919_d = Mathf.Max(0f, field3919_d - P_0 * 2.2f);
		}
		if (flag != field3916_B)
		{
			field3916_B = flag;
			if (flag)
			{
				base.Ctx.Method663_A("qte_hit", -12f, 1.1f);
			}
		}
		if (field3917_c > field3924_G)
		{
			field3920_E += P_0;
		}
		else
		{
			field3920_E = Mathf.Max(0f, field3920_E - P_0 * 2f);
		}
		if (field3921_e <= 0f && (field3917_c >= field3925_g || field3920_E > 0.55f))
		{
			Method3517_d();
			if (field3898_A != Stage.Lift)
			{
				return;
			}
		}
		field3910_A.Value = field3917_c;
		if (GodotObject.IsInstanceValid(field3911_A))
		{
			field3911_A.Value = Mathf.Clamp(field3919_d, 0f, 1f);
			field3911_A.Text = (flag ? Type870_c.Method6855_b("TAHAN") : ((field3917_c > field3924_G) ? Type870_c.Method6855_b("KENDOR!") : Type870_c.Method6855_b("TARIK")));
			field3911_A.field1900_a = (flag ? Type1419_p.field13945_F : Type1419_p.field13943_E);
		}
		int num2 = (flag ? (100 + Mathf.RoundToInt(Mathf.Clamp(field3919_d, 0f, 1f) * 100f)) : ((field3917_c > field3924_G) ? 1 : ((field3917_c > 0.03f) ? 2 : 3)));
		if (num2 != field3935_c)
		{
			field3935_c = num2;
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Celah Casing: {0}", flag ? BenchHud.Method874_A(Type870_c.Method6859_A("PAS — tahan {0}", Type1077_y.Method10146_B(field3919_d)), Type1419_p.field13945_F) : ((field3917_c > field3924_G) ? BenchHud.Method874_A(Type870_c.Method6855_b("TERLALU KUAT!"), Type1419_p.field13947_G) : ((field3917_c > 0.03f) ? BenchHud.Method874_A(Type870_c.Method6855_b("KURANG"), Type1419_p.field13943_E) : Type870_c.Method6855_b("tertutup")))));
		}
		Method3512_A(P_0, field3917_c * 7.5f);
		if (base.Ctx.ToolOk)
		{
			field3903_A.Method799_A(StickPoint);
			field3903_A.field901_C = ((field3917_c > field3924_G) ? 3f : (1f + field3917_c));
		}
		if (field3919_d >= 1f)
		{
			Method3519_E();
		}
	}

	private void Method3517_d()
	{
		field3932_B++;
		field3920_E = 0f;
		field3919_d = 0f;
		field3921_e = 0.7f;
		field3914_A = false;
		field3917_c *= 0.25f;
		Vector3 vector = field3900_A.GlobalTransform * new Vector3(field3909_B.X + 0.02f, field3909_B.Y, field3909_B.Z + 0.03f);
		base.Ctx.Method656_A(Hit.Miss, vector, Type870_c.Method6855_b("RETAK!"));
		base.Ctx.Method663_A("pry_crack", -2f);
		base.Ctx.Method657_a(0.55f);
		Method3518_A(vector);
		Method3518_A(field3900_A.GlobalTransform * new Vector3(field3909_B.X - 0.022f, field3909_B.Y, field3909_B.Z + 0.034f));
		Type1419_p.Method14090_a(field3910_A);
		if (field3932_B >= 3)
		{
			base.Ctx.Method655_A(Type870_c.Method6855_b("Lemnya lepas juga..."), Type1419_p.field13943_E, StickPoint, 28);
			Method3519_E();
		}
	}

	private void Method3518_A(Vector3 P_0)
	{
		if (field3900_A == null)
		{
			return;
		}
		Vector3 vector = field3900_A.GlobalTransform.AffineInverse() * P_0;
		vector.Y = field3909_B.Y + 0.00025f;
		float num = (float)Type841_x.field7594_A.NextDouble() * (float)Math.PI;
		Vector3 vector2 = new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num));
		Vector3 vector3 = vector - vector2 * 0.004f;
		for (int i = 0; i < 3; i++)
		{
			float num2 = num + ((i % 2 == 0) ? 0.5f : (-0.6f));
			Vector3 vector4 = new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2)) * 0.0042f;
			MeshInstance3D meshInstance3D = base.Ctx.Method651_A(P_0, 0.001f, new Color(0.03f, 0.03f, 0.04f, 0.92f));
			if (meshInstance3D != null)
			{
				meshInstance3D.GetParent()?.RemoveChild(meshInstance3D);
				field3900_A.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
				meshInstance3D.Position = vector3 + vector4 * 0.5f;
				meshInstance3D.Rotation = new Vector3(0f, 0f - num2, 0f);
				meshInstance3D.Scale = new Vector3(0.0027f, 0.00018f, 0.00055f);
				vector3 += vector4;
			}
		}
	}

	private void Method3519_E()
	{
		field3898_A = Stage.Handover;
		field3914_A = false;
		field3917_c = Mathf.Clamp(field3917_c, field3923_f + 0.03f, field3924_G - 0.03f);
		field3903_A.field901_C = 1f;
		if (GodotObject.IsInstanceValid(field3911_A))
		{
			base.Ctx.Hud.Method897_A(field3911_A);
			field3911_A = null;
		}
		if (GodotObject.IsInstanceValid(field3910_A))
		{
			base.Ctx.Hud.Method897_A(field3910_A);
			field3910_A = null;
		}
		base.Ctx.Hud.Method884_A(1);
		base.Ctx.Method656_A((field3932_B != 0) ? Hit.Ok : Hit.Perfect, StickPoint, (field3932_B == 0) ? Type870_c.Method6855_b("CELAH TERBUKA!") : Type870_c.Method6855_b("TERBUKA"));
		base.Ctx.Method663_A("pry_click", -6f, 0.85f);
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Celah terbuka — tangan kiri menahan suction cup"));
		field3904_a.Method772_A(HandPose.Flat);
		field3904_a.Method799_A(StickPoint + new Vector3(-0.012f, 0.05f, 0.02f));
		field3929_i = 0.32f;
	}

	private void Method3520_e()
	{
		field3904_a.Method769_A("suction", true);
		field3904_a.field900_b = 0.035f;
		field3904_a.Method799_A(StickPoint, true);
		field3903_A.Method771_A();
		field3903_A.field900_b = 0.065f;
		field3903_A.Method801_a();
		base.Ctx.Method679_D("spudger");
		int num = base.Ctx.Hud.Tools.Method1003_a("spudger");
		string text = Type870_c.Method6855_b("Spudger");
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Tangan kiri menahan celahnya. Sekarang ambil {0} untuk mencongkel pengait.", BenchHud.Method874_A((num > 0) ? $"[lb]{num}[rb] {text}" : text, Type1419_p.field13943_E)));
	}

	private void Method3521_b(float P_0)
	{
		Method3512_A(P_0, field3917_c * 7.5f);
		if (field3904_a.ToolId == "suction")
		{
			field3904_a.Method799_A(StickPoint);
		}
		if (field3929_i < 0f && field3904_a.ToolId == "suction" && base.Ctx.ToolOk)
		{
			Method3522_F();
		}
	}

	private void Method3522_F()
	{
		field3898_A = Stage.Insert;
		int num = field3899_A.Knots.Length;
		field3936_A = new float[num];
		field3937_A = new bool[num];
		field3938_a = new float[num];
		field3939_A = new Node3D[num];
		field3940_a = new Node3D[num];
		field3942_A = new StandardMaterial3D[num];
		int num2 = 0;
		float num3 = float.MinValue;
		for (int i = 0; i < num; i++)
		{
			field3936_A[i] = field3899_A.Knots[i];
			Vector3 vector = field3899_A.Method5398_a(field3936_A[i]);
			float num4 = vector.Z - field3899_A.Centre.Z - 2f * Mathf.Abs(vector.X - field3899_A.Centre.X);
			if (num4 > num3)
			{
				num3 = num4;
				num2 = i;
			}
		}
		field3952_d = num2;
		float num5 = field3899_A.Length;
		for (int j = 0; j < num; j++)
		{
			num5 = Mathf.Min(num5, field3899_A.Method5397_A(field3936_A[(j + 1) % num] - field3936_A[j]));
		}
		float num6 = ((num > 1) ? field3899_A.Method5397_A(field3936_A[num2] - field3936_A[(num2 + num - 1) % num]) : field3899_A.Length);
		field3944_k = field3899_A.Method5397_A(field3936_A[num2] - Mathf.Min(0.03f, num6 * 0.5f));
		field3943_K = field3944_k;
		float num7 = base.Ctx.Method624_A("spudger");
		field3946_l = Mathf.Min(0.012f * num7, num5 * 0.45f);
		field3945_L = 0.062f * base.SpeedMul / Mathf.Sqrt(Mathf.Max(0.2f, num7));
		field3950_n = 0f;
		if (field3903_A.ToolId != "spudger")
		{
			field3903_A.Method769_A("spudger", true);
		}
		field3903_A.field900_b = 0.045f;
		field3903_A.Method799_A(field3899_A.Method5398_a(field3943_K) + Vector3.Up * 0.0008f);
		field3903_A.field898_a = field3899_A.Method5403_A(field3899_A.Method5398_a(field3943_K), 82f, 30f, -10f, 56f);
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Selipkan spudger ke celah..."));
		Method3523_f();
		field3929_i = 0.5f;
	}

	private void Method3523_f()
	{
		StandardMaterial3D materialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#C9CED6"),
			Roughness = 0.5f,
			Metallic = 0.2f
		};
		BoxMesh mesh = new BoxMesh
		{
			Size = new Vector3(0.0062f, 0.0012f, 0.0026f)
		};
		float num = Mathf.Max(0.006f, field3946_l - 0.0044f);
		for (int i = 0; i < field3936_A.Length; i++)
		{
			Vector3 vector = field3899_A.Method5398_a(field3936_A[i]);
			Vector3 vector2 = field3899_A.Method5399_B(field3936_A[i]);
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = mesh,
				MaterialOverride = materialOverride,
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
			};
			AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			base.Ctx.Fx.Method695_A(meshInstance3D);
			meshInstance3D.GlobalPosition = vector + Vector3.Up * 0.0012f;
			meshInstance3D.Rotation = new Vector3(0f, Mathf.Atan2(0f - vector2.Z, vector2.X), 0f);
			field3940_a[i] = meshInstance3D;
			Node3D node3D = base.Ctx.Method650_A(vector + Vector3.Up * 0.0016f, num, Type1419_p.field13943_E);
			field3939_A[i] = node3D;
			field3942_A[i] = (node3D as MeshInstance3D)?.MaterialOverride as StandardMaterial3D;
		}
		field3902_B = Method3524_C(0.0044f);
		field3902_B.GlobalPosition = field3899_A.Method5398_a(field3943_K) + Vector3.Up * 0.002f;
		field3912_A = new Type468_E
		{
			field3870_A = Type976_p.IsMobile
		};
		field3912_A.Method3459_A(field3936_A.Length);
		field3912_A.Next = 0;
		base.Ctx.Hud.Method896_A(Type976_p.IsMobile ? HudSlot.Top : HudSlot.Bottom, field3912_A);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} atau {1} tepat saat penanda melewati pengait. Sabar, jangan dicongkel paksa!", BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Klik[rb]"), Type1419_p.field13943_E), BenchHud.Method874_A(Type870_c.Method6855_b("[lb]Spasi[rb]"), Type1419_p.field13943_E)));
	}

	private Node3D Method3524_C(float P_0)
	{
		Node3D node3D = new Node3D
		{
			Name = "TipMarker"
		};
		AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Fx.Method695_A(node3D);
		Type478_C type478_C = default(Type478_C);
		type478_C.field4070_A = new CylinderMesh
		{
			TopRadius = 1f,
			BottomRadius = 1f,
			Height = 0.02f,
			RadialSegments = 24,
			Rings = 1
		};
		Method3550_A(node3D, P_0 * 2.1f, new Color(new Color("#FFE66B"), 0.26f), 3, ref type478_C);
		Method3550_A(node3D, P_0 + 0.0013f, new Color(Type1419_p.field13953_J, 0.95f), 4, ref type478_C);
		Method3550_A(node3D, P_0, new Color("#FFF3A6"), 5, ref type478_C);
		Method3550_A(node3D, P_0 * 0.45f, Colors.White, 6, ref type478_C);
		field3941_B = new Node3D[3];
		for (int i = 0; i < field3941_B.Length; i++)
		{
			field3941_B[i] = new Node3D
			{
				Name = "Tail"
			};
			AddChild(field3941_B[i], forceReadableName: false, InternalMode.Disabled);
			base.Ctx.Fx.Method695_A(field3941_B[i]);
			Method3550_A(field3941_B[i], P_0 * (0.78f - 0.16f * (float)i), new Color(new Color("#FFE66B"), 0.6f - 0.17f * (float)i), 3, ref type478_C);
		}
		Method3525_G();
		return node3D;
	}

	private void Method3525_G()
	{
		if (field3941_B == null)
		{
			return;
		}
		float num = 0.0058f * Ramp;
		for (int i = 0; i < field3941_B.Length; i++)
		{
			if (GodotObject.IsInstanceValid(field3941_B[i]))
			{
				field3941_B[i].Visible = num > 0.0006f;
				field3941_B[i].GlobalPosition = field3899_A.Method5398_a(field3943_K - num * (float)(i + 1)) + Vector3.Up * 0.0019f;
			}
		}
	}

	private void Method3526_g()
	{
		field3898_A = Stage.Clips;
		field3904_a.Method771_A();
		field3904_a.field900_b = 0.065f;
		field3904_a.Method772_A(HandPose.Flat);
		field3904_a.field898_a = -27f;
		field3904_a.Method799_A(base.Ctx.Method627_A(base.Ctx.Layout.Method1122_A("device") + field3897_A));
		base.Ctx.Method663_A("pry_click", -8f, 1.2f);
		base.Ctx.Method662_A(field3899_A.Method5398_a(field3943_K), 5);
		Method3527_H();
	}

	private void Method3527_H()
	{
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Pengait Terlepas: {0}/{1}", field3951_D, field3936_A.Length));
	}

	private int Method3530_A(out float P_0)
	{
		int result = -1;
		P_0 = float.MaxValue;
		for (int i = 0; i < field3936_A.Length; i++)
		{
			if (!field3937_A[i])
			{
				float num = field3899_A.Method5400_A(field3936_A[i], field3943_K);
				if (Mathf.Abs(num) < Mathf.Abs(P_0))
				{
					P_0 = num;
					result = i;
				}
			}
		}
		return result;
	}

	private void Method3531_c(float P_0)
	{
		field3948_m = Mathf.Max(0f, field3948_m - P_0);
		field3950_n += P_0;
		float num = field3945_L * Ramp;
		field3943_K = field3899_A.Method5397_A(field3943_K + num * P_0);
		field3947_M += num * P_0;
		Vector3 vector = field3899_A.Method5398_a(field3943_K);
		field3903_A.Method799_A(vector + Vector3.Up * 0.0008f);
		field3903_A.field898_a = field3899_A.Method5403_A(vector, 82f, 30f, -10f, 56f);
		field3949_N = Mathf.Max(0f, field3949_N - P_0 * 3.2f);
		field3903_A.field902_c = Mathf.Sin(field3949_N * 19f) * 0.55f * field3949_N;
		if (field3902_B != null)
		{
			field3902_B.GlobalPosition = vector + Vector3.Up * 0.002f;
		}
		Method3525_G();
		float num2 = field3946_l * Mercy;
		int num3 = -1;
		float num4 = float.MaxValue;
		for (int i = 0; i < field3936_A.Length; i++)
		{
			if (!field3937_A[i])
			{
				float num5 = field3899_A.Method5400_A(field3943_K, field3936_A[i]);
				float num6 = ((num5 < 0f - num2) ? (num5 + field3899_A.Length) : num5);
				if (num6 < num4)
				{
					num4 = num6;
					num3 = i;
				}
			}
		}
		for (int j = 0; j < field3936_A.Length; j++)
		{
			if (!field3937_A[j] && field3942_A[j] != null)
			{
				bool flag = Mathf.Abs(field3899_A.Method5400_A(field3943_K, field3936_A[j])) <= num2;
				field3942_A[j].AlbedoColor = (flag ? new Color("#7CFF8F") : new Color(Type1419_p.field13943_E, (j == num3) ? 0.95f : 0.38f));
			}
		}
		if (field3912_A != null)
		{
			field3912_A.Next = Method3482_A(num3);
		}
		Method3512_A(P_0, 2.3f + 4.2f * (float)field3951_D / (float)Mathf.Max(1, field3936_A.Length));
	}

	private void Method3532_h()
	{
		if (field3948_m > 0f || field3950_n < 0.3f)
		{
			return;
		}
		field3948_m = 0.16f;
		field3903_A.Method804_B(0.003f, 0.14f);
		field3949_N = 1f;
		Vector3 vector = field3899_A.Method5398_a(field3943_K);
		float s;
		int num = Method3530_A(out s);
		float num2 = field3946_l * Mercy;
		if (num < 0 || Mathf.Abs(s) > num2)
		{
			field3933_b++;
			field3934_C = 0;
			base.Ctx.Hud.Method916_a(0);
			base.Ctx.Method656_A(Hit.Miss, vector, Type870_c.Method6855_b("RETAK!"));
			base.Ctx.Method663_A("pry_crack", -3f);
			base.Ctx.Method657_a(0.45f);
			Method3518_A(vector);
			if (field3912_A != null)
			{
				field3912_A.Cracks = field3933_b;
				Type1419_p.Method14090_a(field3912_A, 8f, 0.25f);
			}
			if (field3933_b >= 6)
			{
				Method3534_I();
			}
		}
		else
		{
			bool flag = Mathf.Abs(s) <= num2 * 0.5f;
			Method3533_A(num, flag ? 1f : 0.8f);
			field3934_C++;
			base.Ctx.Hud.Method916_a(field3934_C);
			base.Ctx.Method656_A((!flag) ? Hit.Good : Hit.Perfect);
			field3945_L *= 1.025f;
			if (field3951_D >= field3936_A.Length)
			{
				Method3535_i();
			}
		}
	}

	private void Method3533_A(int P_0, float P_1)
	{
		field3937_A[P_0] = true;
		field3938_a[P_0] = P_1;
		field3951_D++;
		field3927_h = 1f;
		Vector3 vector = field3899_A.Method5398_a(field3936_A[P_0]);
		base.Ctx.Method663_A("pry_click", -2f, 0.92f + 0.04f * (float)field3951_D);
		base.Ctx.Method660_A(vector + Vector3.Up * 0.003f, new Color("#FFF1C2"), 0.02f);
		base.Ctx.Method662_A(vector + Vector3.Up * 0.002f, 7, new Color(0.85f, 0.87f, 0.9f, 0.8f), (vector - field3899_A.Centre).Normalized() + Vector3.Up);
		if (field3939_A[P_0] != null)
		{
			field3939_A[P_0].QueueFree();
			field3939_A[P_0] = null;
		}
		Node3D field4071_A = field3940_a[P_0];
		if (field4071_A != null)
		{
			Vector3 vector2 = (vector - field3899_A.Centre).Normalized();
			base.Ctx.Method668_A(field4071_A, vector + vector2 * 0.03f + Vector3.Up * 0.004f, 0.3f, 0.03f, 1.5f)?.TweenCallback(Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field4071_A))
				{
					field4071_A.Visible = false;
				}
			}));
		}
		field3912_A?.Method3460_A(Method3482_A(P_0), (P_1 >= 0.99f) ? Type468_E.Pip.Perfect : ((P_1 >= 0.75f) ? Type468_E.Pip.Good : Type468_E.Pip.Forced));
		Method3527_H();
	}

	private void Method3534_I()
	{
		base.Ctx.Method655_A(Type870_c.Method6855_b("DIPAKSA LEPAS!"), Type1419_p.field13947_G, field3899_A.Centre + Vector3.Up * 0.01f, 40);
		for (int i = 0; i < field3936_A.Length; i++)
		{
			if (!field3937_A[i])
			{
				Method3533_A(i, 0.3f);
			}
		}
		Method3535_i();
	}

	private void Method3535_i()
	{
		field3898_A = Stage.LiftOff;
		float num = 0f;
		float[] array = field3938_a;
		foreach (float num2 in array)
		{
			num += num2;
		}
		float num3 = ((field3938_a.Length != 0) ? (num / (float)field3938_a.Length) : 0.8f);
		field3930_J = Mathf.Clamp(num3 - 0.12f * (float)field3933_b - 0.15f * (float)Mathf.Min(field3932_B, 2), 0.1f, 1f);
		if (field3902_B != null)
		{
			field3902_B.QueueFree();
			field3902_B = null;
		}
		if (field3941_B != null)
		{
			Node3D[] array2 = field3941_B;
			foreach (Node3D node3D in array2)
			{
				if (GodotObject.IsInstanceValid(node3D))
				{
					node3D.QueueFree();
				}
			}
		}
		field3941_B = null;
		if (field3912_A != null)
		{
			field3912_A.Next = -1;
		}
		base.Ctx.Hud.Method884_A(2);
		base.Ctx.Hud.Method916_a(0);
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Casing belakang terlepas!"));
		field3903_A.field902_c = 0f;
		field3903_A.field900_b = 0.065f;
		field3903_A.Method798_b();
		field3903_A.Method800_a(0.03f);
		field3906_a = field3900_A.Transform;
		field3907_B = base.Ctx.Fault.Method1895_b();
		field3913_A = CreateTween();
		field3913_A.TweenInterval(0.2199999988079071);
		field3913_A.TweenCallback(Callable.From(delegate
		{
			base.Ctx.Method663_A("device_pickup", -6f);
		}));
		field3913_A.TweenMethod(Callable.From<float>(Method3536_D), 0f, 1f, 0.8500000238418579);
		field3913_A.TweenCallback(Callable.From(Method3537_J));
	}

	private void Method3536_D(float P_0)
	{
		if (GodotObject.IsInstanceValid(field3900_A))
		{
			if (!field3915_a && P_0 > 0.16f)
			{
				field3915_a = true;
				base.Ctx.Fault.Method1898_c();
			}
			float weight = Type1078_Z.Method10155_B(P_0);
			Transform3D transform = field3906_a.InterpolateWith(field3907_B, weight);
			transform.Origin += Vector3.Up * (0.36f * P_0 * (1f - P_0)) + Vector3.Up * (0.012f * Mathf.Sin((float)Math.PI * Mathf.Min(1f, P_0 * 2.2f)) * (1f - P_0));
			field3900_A.Transform = transform;
		}
	}

	private void Method3537_J()
	{
		if (GodotObject.IsInstanceValid(field3900_A))
		{
			base.Ctx.Fault.Method1897_C(true);
			base.Ctx.Method663_A("device_place", -6f, 1.25f);
			base.Ctx.Method662_A(base.Ctx.Method644_a(field3900_A), 9, new Color(1f, 0.95f, 0.8f, 0.6f));
			base.Ctx.Method657_a(0.15f);
			base.Ctx.Method656_A((!(field3930_J >= 0.92f)) ? ((field3930_J >= 0.78f) ? Hit.Good : ((field3930_J >= 0.55f) ? Hit.Ok : Hit.Miss)) : Hit.Perfect, null, (field3930_J >= 0.92f) ? Type870_c.Method6855_b("LEPAS MULUS!") : ((field3930_J >= 0.78f) ? Type870_c.Method6855_b("TERLEPAS!") : ((field3930_J >= 0.55f) ? Type870_c.Method6855_b("LEPAS JUGA") : Type870_c.Method6855_b("LEPAS... TAPI RETAK"))));
			field3898_A = Stage.Done;
			field3929_i = 0.7f;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(35)
		{
			new MethodInfo(Type475_a.field3963_A, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "clip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3964_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "gap01", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3965_B, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3966_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3967_C, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3968_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3969_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3970_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3971_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type475_a.field3972_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3973_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3974_f, new PropertyInfo(Variant.Type.Transform3D, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "degrees", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3975_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "degrees", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3976_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3977_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3978_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3979_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3980_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3981_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3982_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3983_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3984_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3985_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3986_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3987_M, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3988_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3989_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3990_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3991_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3992_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3993_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "quality", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3994_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3995_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type475_a.field3996_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type475_a.field3997_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type475_a.field3963_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method3482_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3964_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3489_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3965_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3492_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3966_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method3493_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3967_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3494_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3968_c && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3969_D && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3970_d && P_1.Count == 0)
		{
			Method3506_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3971_E && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3972_e && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3973_F && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3974_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Transform3D>(Method3511_a(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3975_G && P_1.Count == 2)
		{
			Method3512_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3976_g && P_1.Count == 0)
		{
			Method3513_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3977_H && P_1.Count == 0)
		{
			Method3514_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3978_h && P_1.Count == 0)
		{
			Method3515_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3979_I && P_1.Count == 1)
		{
			Method3516_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3980_i && P_1.Count == 0)
		{
			Method3517_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3981_J && P_1.Count == 1)
		{
			Method3518_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3982_j && P_1.Count == 0)
		{
			Method3519_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3983_K && P_1.Count == 0)
		{
			Method3520_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3984_k && P_1.Count == 1)
		{
			Method3521_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3985_L && P_1.Count == 0)
		{
			Method3522_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3986_l && P_1.Count == 0)
		{
			Method3523_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3987_M && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method3524_C(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type475_a.field3988_m && P_1.Count == 0)
		{
			Method3525_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3989_N && P_1.Count == 0)
		{
			Method3526_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3990_n && P_1.Count == 0)
		{
			Method3527_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3991_O && P_1.Count == 1)
		{
			Method3531_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3992_o && P_1.Count == 0)
		{
			Method3532_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3993_P && P_1.Count == 2)
		{
			Method3533_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3994_p && P_1.Count == 0)
		{
			Method3534_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3995_Q && P_1.Count == 0)
		{
			Method3535_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3996_q && P_1.Count == 1)
		{
			Method3536_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type475_a.field3997_R && P_1.Count == 0)
		{
			Method3537_J();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type475_a.field3963_A)
		{
			return true;
		}
		if (method == Type475_a.field3964_a)
		{
			return true;
		}
		if (method == Type475_a.field3965_B)
		{
			return true;
		}
		if (method == Type475_a.field3966_b)
		{
			return true;
		}
		if (method == Type475_a.field3967_C)
		{
			return true;
		}
		if (method == Type475_a.field3968_c)
		{
			return true;
		}
		if (method == Type475_a.field3969_D)
		{
			return true;
		}
		if (method == Type475_a.field3970_d)
		{
			return true;
		}
		if (method == Type475_a.field3971_E)
		{
			return true;
		}
		if (method == Type475_a.field3972_e)
		{
			return true;
		}
		if (method == Type475_a.field3973_F)
		{
			return true;
		}
		if (method == Type475_a.field3974_f)
		{
			return true;
		}
		if (method == Type475_a.field3975_G)
		{
			return true;
		}
		if (method == Type475_a.field3976_g)
		{
			return true;
		}
		if (method == Type475_a.field3977_H)
		{
			return true;
		}
		if (method == Type475_a.field3978_h)
		{
			return true;
		}
		if (method == Type475_a.field3979_I)
		{
			return true;
		}
		if (method == Type475_a.field3980_i)
		{
			return true;
		}
		if (method == Type475_a.field3981_J)
		{
			return true;
		}
		if (method == Type475_a.field3982_j)
		{
			return true;
		}
		if (method == Type475_a.field3983_K)
		{
			return true;
		}
		if (method == Type475_a.field3984_k)
		{
			return true;
		}
		if (method == Type475_a.field3985_L)
		{
			return true;
		}
		if (method == Type475_a.field3986_l)
		{
			return true;
		}
		if (method == Type475_a.field3987_M)
		{
			return true;
		}
		if (method == Type475_a.field3988_m)
		{
			return true;
		}
		if (method == Type475_a.field3989_N)
		{
			return true;
		}
		if (method == Type475_a.field3990_n)
		{
			return true;
		}
		if (method == Type475_a.field3991_O)
		{
			return true;
		}
		if (method == Type475_a.field3992_o)
		{
			return true;
		}
		if (method == Type475_a.field3993_P)
		{
			return true;
		}
		if (method == Type475_a.field3994_p)
		{
			return true;
		}
		if (method == Type475_a.field3995_Q)
		{
			return true;
		}
		if (method == Type475_a.field3996_q)
		{
			return true;
		}
		if (method == Type475_a.field3997_R)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type476_B.field4017_j)
		{
			field3898_A = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type476_B.field4018_K)
		{
			field3900_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type476_B.field4019_k)
		{
			field3901_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type476_B.field4020_L)
		{
			field3902_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type476_B.field4021_l)
		{
			field3903_A = VariantUtils.ConvertTo<Type86_g>(in value);
			return true;
		}
		if (name == Type476_B.field4022_M)
		{
			field3904_a = VariantUtils.ConvertTo<Type86_g>(in value);
			return true;
		}
		if (name == Type476_B.field4023_m)
		{
			field3905_A = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type476_B.field4024_N)
		{
			field3906_a = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type476_B.field4025_n)
		{
			field3907_B = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type476_B.field4026_O)
		{
			field3908_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type476_B.field4027_o)
		{
			field3909_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type476_B.field4028_P)
		{
			field3910_A = VariantUtils.ConvertTo<Type238_R>(in value);
			return true;
		}
		if (name == Type476_B.field4029_p)
		{
			field3911_A = VariantUtils.ConvertTo<Type210_P>(in value);
			return true;
		}
		if (name == Type476_B.field4030_Q)
		{
			field3912_A = VariantUtils.ConvertTo<Type468_E>(in value);
			return true;
		}
		if (name == Type476_B.field4031_q)
		{
			field3913_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type476_B.field4032_R)
		{
			field3914_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type476_B.field4033_r)
		{
			field3915_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type476_B.field4034_S)
		{
			field3916_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type476_B.field4035_s)
		{
			field3917_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4036_T)
		{
			field3918_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4037_t)
		{
			field3919_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4038_U)
		{
			field3920_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4039_u)
		{
			field3921_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4040_V)
		{
			field3922_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4041_v)
		{
			field3923_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4042_W)
		{
			field3924_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4043_w)
		{
			field3925_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4044_X)
		{
			field3926_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4045_x)
		{
			field3927_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4046_Y)
		{
			field3928_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4047_y)
		{
			field3929_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4048_Z)
		{
			field3930_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4049_z)
		{
			field3931_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4050_aA)
		{
			field3932_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type476_B.field4051_aa)
		{
			field3933_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type476_B.field4052_aB)
		{
			field3934_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type476_B.field4053_ab)
		{
			field3935_c = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type476_B.field4054_aC)
		{
			field3936_A = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type476_B.field4055_ac)
		{
			field3938_a = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type476_B.field4056_aD)
		{
			field3939_A = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == Type476_B.field4057_ad)
		{
			field3940_a = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == Type476_B.field4058_aE)
		{
			field3941_B = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == Type476_B.field4059_ae)
		{
			field3942_A = VariantUtils.ConvertToSystemArrayOfGodotObject<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type476_B.field4060_aF)
		{
			field3943_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4061_af)
		{
			field3944_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4062_aG)
		{
			field3945_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4063_ag)
		{
			field3946_l = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4064_aH)
		{
			field3947_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4065_ah)
		{
			field3948_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4066_aI)
		{
			field3949_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4067_ai)
		{
			field3950_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type476_B.field4068_aJ)
		{
			field3951_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type476_B.field4069_aj)
		{
			field3952_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type476_B.field3998_A)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type476_B.field3999_a)
		{
			value = VariantUtils.CreateFrom<Stage>(Phase);
			return true;
		}
		float from;
		if (name == Type476_B.field4000_B)
		{
			from = Gap01;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4001_b)
		{
			from = GreenFrom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4002_C)
		{
			from = GreenTo;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4003_c)
		{
			value = VariantUtils.CreateFrom<Vector3>(StickPoint);
			return true;
		}
		int from2;
		if (name == Type476_B.field4004_D)
		{
			from2 = ClipCount;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type476_B.field4005_d)
		{
			from = MarkerS;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4006_E)
		{
			from = MarkerSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4007_e)
		{
			from = FullSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4008_F)
		{
			from = Window;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4009_f)
		{
			from = PerfectWindow;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4010_G)
		{
			from2 = Cracks;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type476_B.field4011_g)
		{
			from2 = OverPulls;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type476_B.field4012_H)
		{
			from = FinalScore;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4013_h)
		{
			value = VariantUtils.CreateFrom<Control>(GapGauge);
			return true;
		}
		if (name == Type476_B.field4014_I)
		{
			from = CoverTopHeight;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4015_i)
		{
			from = Ramp;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4016_J)
		{
			from = Mercy;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type476_B.field4017_j)
		{
			value = VariantUtils.CreateFrom(in field3898_A);
			return true;
		}
		if (name == Type476_B.field4018_K)
		{
			value = VariantUtils.CreateFrom(in field3900_A);
			return true;
		}
		if (name == Type476_B.field4019_k)
		{
			value = VariantUtils.CreateFrom(in field3901_a);
			return true;
		}
		if (name == Type476_B.field4020_L)
		{
			value = VariantUtils.CreateFrom(in field3902_B);
			return true;
		}
		if (name == Type476_B.field4021_l)
		{
			value = VariantUtils.CreateFrom(in field3903_A);
			return true;
		}
		if (name == Type476_B.field4022_M)
		{
			value = VariantUtils.CreateFrom(in field3904_a);
			return true;
		}
		if (name == Type476_B.field4023_m)
		{
			value = VariantUtils.CreateFrom(in field3905_A);
			return true;
		}
		if (name == Type476_B.field4024_N)
		{
			value = VariantUtils.CreateFrom(in field3906_a);
			return true;
		}
		if (name == Type476_B.field4025_n)
		{
			value = VariantUtils.CreateFrom(in field3907_B);
			return true;
		}
		if (name == Type476_B.field4026_O)
		{
			value = VariantUtils.CreateFrom(in field3908_a);
			return true;
		}
		if (name == Type476_B.field4027_o)
		{
			value = VariantUtils.CreateFrom(in field3909_B);
			return true;
		}
		if (name == Type476_B.field4028_P)
		{
			value = VariantUtils.CreateFrom(in field3910_A);
			return true;
		}
		if (name == Type476_B.field4029_p)
		{
			value = VariantUtils.CreateFrom(in field3911_A);
			return true;
		}
		if (name == Type476_B.field4030_Q)
		{
			value = VariantUtils.CreateFrom(in field3912_A);
			return true;
		}
		if (name == Type476_B.field4031_q)
		{
			value = VariantUtils.CreateFrom(in field3913_A);
			return true;
		}
		if (name == Type476_B.field4032_R)
		{
			value = VariantUtils.CreateFrom(in field3914_A);
			return true;
		}
		if (name == Type476_B.field4033_r)
		{
			value = VariantUtils.CreateFrom(in field3915_a);
			return true;
		}
		if (name == Type476_B.field4034_S)
		{
			value = VariantUtils.CreateFrom(in field3916_B);
			return true;
		}
		if (name == Type476_B.field4035_s)
		{
			value = VariantUtils.CreateFrom(in field3917_c);
			return true;
		}
		if (name == Type476_B.field4036_T)
		{
			value = VariantUtils.CreateFrom(in field3918_D);
			return true;
		}
		if (name == Type476_B.field4037_t)
		{
			value = VariantUtils.CreateFrom(in field3919_d);
			return true;
		}
		if (name == Type476_B.field4038_U)
		{
			value = VariantUtils.CreateFrom(in field3920_E);
			return true;
		}
		if (name == Type476_B.field4039_u)
		{
			value = VariantUtils.CreateFrom(in field3921_e);
			return true;
		}
		if (name == Type476_B.field4040_V)
		{
			value = VariantUtils.CreateFrom(in field3922_F);
			return true;
		}
		if (name == Type476_B.field4041_v)
		{
			value = VariantUtils.CreateFrom(in field3923_f);
			return true;
		}
		if (name == Type476_B.field4042_W)
		{
			value = VariantUtils.CreateFrom(in field3924_G);
			return true;
		}
		if (name == Type476_B.field4043_w)
		{
			value = VariantUtils.CreateFrom(in field3925_g);
			return true;
		}
		if (name == Type476_B.field4044_X)
		{
			value = VariantUtils.CreateFrom(in field3926_H);
			return true;
		}
		if (name == Type476_B.field4045_x)
		{
			value = VariantUtils.CreateFrom(in field3927_h);
			return true;
		}
		if (name == Type476_B.field4046_Y)
		{
			value = VariantUtils.CreateFrom(in field3928_I);
			return true;
		}
		if (name == Type476_B.field4047_y)
		{
			value = VariantUtils.CreateFrom(in field3929_i);
			return true;
		}
		if (name == Type476_B.field4048_Z)
		{
			value = VariantUtils.CreateFrom(in field3930_J);
			return true;
		}
		if (name == Type476_B.field4049_z)
		{
			value = VariantUtils.CreateFrom(in field3931_j);
			return true;
		}
		if (name == Type476_B.field4050_aA)
		{
			value = VariantUtils.CreateFrom(in field3932_B);
			return true;
		}
		if (name == Type476_B.field4051_aa)
		{
			value = VariantUtils.CreateFrom(in field3933_b);
			return true;
		}
		if (name == Type476_B.field4052_aB)
		{
			value = VariantUtils.CreateFrom(in field3934_C);
			return true;
		}
		if (name == Type476_B.field4053_ab)
		{
			value = VariantUtils.CreateFrom(in field3935_c);
			return true;
		}
		if (name == Type476_B.field4054_aC)
		{
			value = VariantUtils.CreateFrom(in field3936_A);
			return true;
		}
		if (name == Type476_B.field4055_ac)
		{
			value = VariantUtils.CreateFrom(in field3938_a);
			return true;
		}
		if (name == Type476_B.field4056_aD)
		{
			GodotObject[] array = field3939_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type476_B.field4057_ad)
		{
			GodotObject[] array = field3940_a;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type476_B.field4058_aE)
		{
			GodotObject[] array = field3941_B;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type476_B.field4059_ae)
		{
			GodotObject[] array = field3942_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type476_B.field4060_aF)
		{
			value = VariantUtils.CreateFrom(in field3943_K);
			return true;
		}
		if (name == Type476_B.field4061_af)
		{
			value = VariantUtils.CreateFrom(in field3944_k);
			return true;
		}
		if (name == Type476_B.field4062_aG)
		{
			value = VariantUtils.CreateFrom(in field3945_L);
			return true;
		}
		if (name == Type476_B.field4063_ag)
		{
			value = VariantUtils.CreateFrom(in field3946_l);
			return true;
		}
		if (name == Type476_B.field4064_aH)
		{
			value = VariantUtils.CreateFrom(in field3947_M);
			return true;
		}
		if (name == Type476_B.field4065_ah)
		{
			value = VariantUtils.CreateFrom(in field3948_m);
			return true;
		}
		if (name == Type476_B.field4066_aI)
		{
			value = VariantUtils.CreateFrom(in field3949_N);
			return true;
		}
		if (name == Type476_B.field4067_ai)
		{
			value = VariantUtils.CreateFrom(in field3950_n);
			return true;
		}
		if (name == Type476_B.field4068_aJ)
		{
			value = VariantUtils.CreateFrom(in field3951_D);
			return true;
		}
		if (name == Type476_B.field4069_aj)
		{
			value = VariantUtils.CreateFrom(in field3952_d);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type476_B.field4017_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4018_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4019_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4020_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4021_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4022_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type476_B.field4023_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type476_B.field4024_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type476_B.field4025_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type476_B.field4026_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type476_B.field4027_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4028_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4029_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4030_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4031_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type476_B.field4032_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type476_B.field4033_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type476_B.field4034_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4035_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4036_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4037_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4038_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4039_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4040_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4041_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4042_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4043_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4044_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4045_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4046_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4047_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4048_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4049_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4050_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4051_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4052_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4053_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type476_B.field4054_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type476_B.field4055_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type476_B.field4056_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type476_B.field4057_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type476_B.field4058_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type476_B.field4059_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4060_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4061_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4062_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4063_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4064_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4065_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4066_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4067_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4068_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4069_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type476_B.field3998_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field3999_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4000_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4001_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4002_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type476_B.field4003_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4004_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4005_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4006_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4007_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4008_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4009_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4010_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type476_B.field4011_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4012_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type476_B.field4013_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4014_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4015_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type476_B.field4016_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type476_B.field4017_j, Variant.From(in field3898_A));
		P_0.AddProperty(Type476_B.field4018_K, Variant.From(in field3900_A));
		P_0.AddProperty(Type476_B.field4019_k, Variant.From(in field3901_a));
		P_0.AddProperty(Type476_B.field4020_L, Variant.From(in field3902_B));
		P_0.AddProperty(Type476_B.field4021_l, Variant.From(in field3903_A));
		P_0.AddProperty(Type476_B.field4022_M, Variant.From(in field3904_a));
		P_0.AddProperty(Type476_B.field4023_m, Variant.From(in field3905_A));
		P_0.AddProperty(Type476_B.field4024_N, Variant.From(in field3906_a));
		P_0.AddProperty(Type476_B.field4025_n, Variant.From(in field3907_B));
		P_0.AddProperty(Type476_B.field4026_O, Variant.From(in field3908_a));
		P_0.AddProperty(Type476_B.field4027_o, Variant.From(in field3909_B));
		P_0.AddProperty(Type476_B.field4028_P, Variant.From(in field3910_A));
		P_0.AddProperty(Type476_B.field4029_p, Variant.From(in field3911_A));
		P_0.AddProperty(Type476_B.field4030_Q, Variant.From(in field3912_A));
		P_0.AddProperty(Type476_B.field4031_q, Variant.From(in field3913_A));
		P_0.AddProperty(Type476_B.field4032_R, Variant.From(in field3914_A));
		P_0.AddProperty(Type476_B.field4033_r, Variant.From(in field3915_a));
		P_0.AddProperty(Type476_B.field4034_S, Variant.From(in field3916_B));
		P_0.AddProperty(Type476_B.field4035_s, Variant.From(in field3917_c));
		P_0.AddProperty(Type476_B.field4036_T, Variant.From(in field3918_D));
		P_0.AddProperty(Type476_B.field4037_t, Variant.From(in field3919_d));
		P_0.AddProperty(Type476_B.field4038_U, Variant.From(in field3920_E));
		P_0.AddProperty(Type476_B.field4039_u, Variant.From(in field3921_e));
		P_0.AddProperty(Type476_B.field4040_V, Variant.From(in field3922_F));
		P_0.AddProperty(Type476_B.field4041_v, Variant.From(in field3923_f));
		P_0.AddProperty(Type476_B.field4042_W, Variant.From(in field3924_G));
		P_0.AddProperty(Type476_B.field4043_w, Variant.From(in field3925_g));
		P_0.AddProperty(Type476_B.field4044_X, Variant.From(in field3926_H));
		P_0.AddProperty(Type476_B.field4045_x, Variant.From(in field3927_h));
		P_0.AddProperty(Type476_B.field4046_Y, Variant.From(in field3928_I));
		P_0.AddProperty(Type476_B.field4047_y, Variant.From(in field3929_i));
		P_0.AddProperty(Type476_B.field4048_Z, Variant.From(in field3930_J));
		P_0.AddProperty(Type476_B.field4049_z, Variant.From(in field3931_j));
		P_0.AddProperty(Type476_B.field4050_aA, Variant.From(in field3932_B));
		P_0.AddProperty(Type476_B.field4051_aa, Variant.From(in field3933_b));
		P_0.AddProperty(Type476_B.field4052_aB, Variant.From(in field3934_C));
		P_0.AddProperty(Type476_B.field4053_ab, Variant.From(in field3935_c));
		P_0.AddProperty(Type476_B.field4054_aC, Variant.From(in field3936_A));
		P_0.AddProperty(Type476_B.field4055_ac, Variant.From(in field3938_a));
		StringName field4056_aD = Type476_B.field4056_aD;
		GodotObject[] array = field3939_A;
		P_0.AddProperty(field4056_aD, Variant.CreateFrom(array));
		StringName field4057_ad = Type476_B.field4057_ad;
		array = field3940_a;
		P_0.AddProperty(field4057_ad, Variant.CreateFrom(array));
		StringName field4058_aE = Type476_B.field4058_aE;
		array = field3941_B;
		P_0.AddProperty(field4058_aE, Variant.CreateFrom(array));
		StringName field4059_ae = Type476_B.field4059_ae;
		array = field3942_A;
		P_0.AddProperty(field4059_ae, Variant.CreateFrom(array));
		P_0.AddProperty(Type476_B.field4060_aF, Variant.From(in field3943_K));
		P_0.AddProperty(Type476_B.field4061_af, Variant.From(in field3944_k));
		P_0.AddProperty(Type476_B.field4062_aG, Variant.From(in field3945_L));
		P_0.AddProperty(Type476_B.field4063_ag, Variant.From(in field3946_l));
		P_0.AddProperty(Type476_B.field4064_aH, Variant.From(in field3947_M));
		P_0.AddProperty(Type476_B.field4065_ah, Variant.From(in field3948_m));
		P_0.AddProperty(Type476_B.field4066_aI, Variant.From(in field3949_N));
		P_0.AddProperty(Type476_B.field4067_ai, Variant.From(in field3950_n));
		P_0.AddProperty(Type476_B.field4068_aJ, Variant.From(in field3951_D));
		P_0.AddProperty(Type476_B.field4069_aj, Variant.From(in field3952_d));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type476_B.field4017_j, out var value))
		{
			field3898_A = value.As<Stage>();
		}
		if (P_0.TryGetProperty(Type476_B.field4018_K, out var value2))
		{
			field3900_A = value2.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4019_k, out var value3))
		{
			field3901_a = value3.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4020_L, out var value4))
		{
			field3902_B = value4.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4021_l, out var value5))
		{
			field3903_A = value5.As<Type86_g>();
		}
		if (P_0.TryGetProperty(Type476_B.field4022_M, out var value6))
		{
			field3904_a = value6.As<Type86_g>();
		}
		if (P_0.TryGetProperty(Type476_B.field4023_m, out var value7))
		{
			field3905_A = value7.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4024_N, out var value8))
		{
			field3906_a = value8.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4025_n, out var value9))
		{
			field3907_B = value9.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4026_O, out var value10))
		{
			field3908_a = value10.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type476_B.field4027_o, out var value11))
		{
			field3909_B = value11.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type476_B.field4028_P, out var value12))
		{
			field3910_A = value12.As<Type238_R>();
		}
		if (P_0.TryGetProperty(Type476_B.field4029_p, out var value13))
		{
			field3911_A = value13.As<Type210_P>();
		}
		if (P_0.TryGetProperty(Type476_B.field4030_Q, out var value14))
		{
			field3912_A = value14.As<Type468_E>();
		}
		if (P_0.TryGetProperty(Type476_B.field4031_q, out var value15))
		{
			field3913_A = value15.As<Tween>();
		}
		if (P_0.TryGetProperty(Type476_B.field4032_R, out var value16))
		{
			field3914_A = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type476_B.field4033_r, out var value17))
		{
			field3915_a = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type476_B.field4034_S, out var value18))
		{
			field3916_B = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type476_B.field4035_s, out var value19))
		{
			field3917_c = value19.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4036_T, out var value20))
		{
			field3918_D = value20.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4037_t, out var value21))
		{
			field3919_d = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4038_U, out var value22))
		{
			field3920_E = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4039_u, out var value23))
		{
			field3921_e = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4040_V, out var value24))
		{
			field3922_F = value24.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4041_v, out var value25))
		{
			field3923_f = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4042_W, out var value26))
		{
			field3924_G = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4043_w, out var value27))
		{
			field3925_g = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4044_X, out var value28))
		{
			field3926_H = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4045_x, out var value29))
		{
			field3927_h = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4046_Y, out var value30))
		{
			field3928_I = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4047_y, out var value31))
		{
			field3929_i = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4048_Z, out var value32))
		{
			field3930_J = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4049_z, out var value33))
		{
			field3931_j = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4050_aA, out var value34))
		{
			field3932_B = value34.As<int>();
		}
		if (P_0.TryGetProperty(Type476_B.field4051_aa, out var value35))
		{
			field3933_b = value35.As<int>();
		}
		if (P_0.TryGetProperty(Type476_B.field4052_aB, out var value36))
		{
			field3934_C = value36.As<int>();
		}
		if (P_0.TryGetProperty(Type476_B.field4053_ab, out var value37))
		{
			field3935_c = value37.As<int>();
		}
		if (P_0.TryGetProperty(Type476_B.field4054_aC, out var value38))
		{
			field3936_A = value38.As<float[]>();
		}
		if (P_0.TryGetProperty(Type476_B.field4055_ac, out var value39))
		{
			field3938_a = value39.As<float[]>();
		}
		if (P_0.TryGetProperty(Type476_B.field4056_aD, out var value40))
		{
			field3939_A = value40.AsGodotObjectArray<Node3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4057_ad, out var value41))
		{
			field3940_a = value41.AsGodotObjectArray<Node3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4058_aE, out var value42))
		{
			field3941_B = value42.AsGodotObjectArray<Node3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4059_ae, out var value43))
		{
			field3942_A = value43.AsGodotObjectArray<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type476_B.field4060_aF, out var value44))
		{
			field3943_K = value44.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4061_af, out var value45))
		{
			field3944_k = value45.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4062_aG, out var value46))
		{
			field3945_L = value46.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4063_ag, out var value47))
		{
			field3946_l = value47.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4064_aH, out var value48))
		{
			field3947_M = value48.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4065_ah, out var value49))
		{
			field3948_m = value49.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4066_aI, out var value50))
		{
			field3949_N = value50.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4067_ai, out var value51))
		{
			field3950_n = value51.As<float>();
		}
		if (P_0.TryGetProperty(Type476_B.field4068_aJ, out var value52))
		{
			field3951_D = value52.As<int>();
		}
		if (P_0.TryGetProperty(Type476_B.field4069_aj, out var value53))
		{
			field3952_d = value53.As<int>();
		}
	}

	[CompilerGenerated]
	private Vector3 Method3548_j()
	{
		return StickPoint + Vector3.Up * 0.004f;
	}

	[CompilerGenerated]
	internal static StandardMaterial3D Method3549_A(Color P_0, int P_1)
	{
		return new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = P_0,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			NoDepthTest = true,
			RenderPriority = P_1
		};
	}

	[CompilerGenerated]
	private static void Method3550_A(Node3D P_0, float P_1, Color P_2, int P_3, ref Type478_C P_4)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = P_4.field4070_A,
			MaterialOverride = Method3549_A(P_2, P_3),
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		P_0.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		meshInstance3D.Scale = new Vector3(P_1, 0.01f, P_1);
	}

	[CompilerGenerated]
	private void Method3551_K()
	{
		base.Ctx.Method663_A("device_pickup", -6f);
	}
}
