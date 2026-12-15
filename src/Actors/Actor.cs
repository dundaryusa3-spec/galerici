using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_d;
using ServisJaya;

namespace Recovered_A;

[ScriptPath("res://src/Actors/Actor.cs")]
public class Actor : Node3D
{
	private enum Act
	{
		Walk,
		Direct,
		Face,
		Sit,
		Stand,
		SeatMove,
		Shot,
		Wait,
		WaitClear,
		Call
	}

	private struct Type5_a
	{
		public Act field46_A;

		public Vector3 field47_A;

		public float field48_A;

		public float field49_a;

		public Anim field50_A;

		public bool field51_A;

		public bool field52_a;

		public Action field53_A;
	}

	public class Type6_B : MethodName
	{
		public static readonly StringName field54_A = "Init";

		public static readonly StringName field55_a = "HeadOffsetNow";

		public static readonly StringName field56_B = "Teleport";

		public static readonly StringName field57_b = "FadeIn";

		public static readonly StringName field58_C = "FadeOutAndFree";

		public static readonly StringName field59_c = "SetAlphaNow";

		public static readonly StringName field60_D = "ClearActions";

		public static readonly StringName field61_d = "DoWalk";

		public static readonly StringName field62_E = "DoWalkMarker";

		public static readonly StringName field63_e = "DoFace";

		public static readonly StringName field64_F = "DoShot";

		public static readonly StringName field65_f = "DoWait";

		public static readonly StringName field66_G = "DoWaitClear";

		public static readonly StringName field67_g = "DoSeatMove";

		public static readonly StringName field68_H = "SnapSeat";

		public static readonly StringName field69_h = "PlaceOnSeat";

		public static readonly StringName field70_I = "DoStand";

		public static readonly StringName field71_i = "Tick";

		public static readonly StringName field72_J = "ApplyTransform";

		public static readonly StringName field73_j = "Begin";

		public static readonly StringName field74_K = "Run";

		public static readonly StringName field75_k = "StartPath";

		public static readonly StringName field76_L = "FlatDist";

		public static readonly StringName field77_l = "PathRemaining";

		public static readonly StringName field78_M = "Travel";
	}

	public class Type7_b : PropertyName
	{
		public static readonly StringName field79_A = "Mgr";

		public static readonly StringName field80_a = "Rig";

		public static readonly StringName field81_B = "Speed";

		public static readonly StringName field82_b = "Seated";

		public static readonly StringName field83_C = "Alpha";

		public static readonly StringName field84_c = "Removing";

		public static readonly StringName field85_D = "Pos";

		public static readonly StringName field86_d = "HasPath";

		public static readonly StringName field87_E = "Busy";

		public static readonly StringName field88_e = "InTransition";

		public static readonly StringName field89_F = "OnSeat";

		public static readonly StringName field90_f = "StandPoint";

		public static readonly StringName field91_G = "HeadAnchor";

		public static readonly StringName field92_g = "HeadTopAnchor";

		public static readonly StringName field93_H = "TopHeight";

		public static readonly StringName field94_h = "SeatBack";

		public static readonly StringName field95_I = "SeatCentre";

		public static readonly StringName field96_i = "DisplayName";

		public static readonly StringName field97_J = "Yaw";

		public static readonly StringName field98_j = "WalkSpeed";

		public static readonly StringName field99_K = "SpeedMul";

		public static readonly StringName field100_k = "TurnRate";

		public static readonly StringName field101_L = "FootstepDb";

		public static readonly StringName field102_l = "_hasCur";

		public static readonly StringName field103_M = "_curT";

		public static readonly StringName field104_m = "_curYawFrom";

		public static readonly StringName field105_N = "_curFrom";

		public static readonly StringName field106_n = "_pos";

		public static readonly StringName field107_O = "_pathIdx";

		public static readonly StringName field108_o = "_hasPath";

		public static readonly StringName field109_P = "_passThrough";

		public static readonly StringName field110_p = "_alphaTarget";

		public static readonly StringName field111_Q = "_fadeTime";

		public static readonly StringName field112_q = "_appliedYaw";

		public static readonly StringName field113_R = "_appliedPos";

		public static readonly StringName field114_r = "_seatApproach";

		public static readonly StringName field115_S = "_walkClock";

		public static readonly StringName field116_s = "_walkBudget";

		public static readonly StringName field117_T = "_headOff";

		public static readonly StringName field118_t = "_headSnap";

		public static readonly StringName field119_U = "_groundY";
	}

	public class Type8_C : SignalName
	{
	}

	[CompilerGenerated]
	private ActorManager field1_A;

	[CompilerGenerated]
	private CharacterRig field2_A;

	public string field3_A = "";

	public float field4_A;

	public float field5_a = 1.2f;

	public float field6_B = 1f;

	public float field7_b = 430f;

	public float field8_C = -19f;

	[CompilerGenerated]
	private float field9_c;

	[CompilerGenerated]
	private bool field10_A;

	public Vector3? field11_A;

	[CompilerGenerated]
	private float field12_D = 1f;

	[CompilerGenerated]
	private bool field13_a;

	private readonly Queue<Type5_a> field14_A = new Queue<Type5_a>();

	private Type5_a field15_A;

	private bool field16_B;

	private float field17_d;

	private float field18_E;

	private Vector3 field19_A;

	private Vector3 field20_a;

	private readonly List<Vector3> field21_A = new List<Vector3>();

	private int field22_A;

	private bool field23_b;

	private bool field24_C;

	private float field25_e = 1f;

	private float field26_F = 0.45f;

	private float field27_f = float.NaN;

	private Vector3 field28_B = new Vector3(float.NaN, 0f, 0f);

	private Vector3 field29_b;

	private float field30_G;

	private float field31_g;

	private Vector3 field32_C;

	private bool field33_c = true;

	private float field34_H;

	public ActorManager Mgr
	{
		[CompilerGenerated]
		get
		{
			return field1_A;
		}
		[CompilerGenerated]
		private set
		{
			field1_A = value;
		}
	}

	public CharacterRig Rig
	{
		[CompilerGenerated]
		get
		{
			return field2_A;
		}
		[CompilerGenerated]
		private set
		{
			field2_A = value;
		}
	}

	public float Speed
	{
		[CompilerGenerated]
		get
		{
			return field9_c;
		}
		[CompilerGenerated]
		private set
		{
			field9_c = value;
		}
	}

	public bool Seated
	{
		[CompilerGenerated]
		get
		{
			return field10_A;
		}
		[CompilerGenerated]
		private set
		{
			field10_A = value;
		}
	}

	public float Alpha
	{
		[CompilerGenerated]
		get
		{
			return field12_D;
		}
		[CompilerGenerated]
		private set
		{
			field12_D = value;
		}
	}

	public bool Removing
	{
		[CompilerGenerated]
		get
		{
			return field13_a;
		}
		[CompilerGenerated]
		private set
		{
			field13_a = value;
		}
	}

	public Vector3 Pos => field20_a;

	public bool HasPath => field23_b;

	public bool Busy
	{
		get
		{
			if (!field16_B)
			{
				return field14_A.Count > 0;
			}
			return true;
		}
	}

	public bool InTransition
	{
		get
		{
			bool flag = field16_B;
			if (flag)
			{
				Act field46_A = field15_A.field46_A;
				bool flag2 = (uint)(field46_A - 3) <= 2u;
				flag = flag2;
			}
			return flag;
		}
	}

	public bool OnSeat
	{
		get
		{
			bool flag = Seated;
			if (flag)
			{
				bool flag2 = field16_B;
				if (flag2)
				{
					Act field46_A = field15_A.field46_A;
					bool flag3 = (uint)(field46_A - 3) <= 1u;
					flag2 = flag3;
				}
				flag = !flag2;
			}
			return flag;
		}
	}

	public Vector3 StandPoint
	{
		get
		{
			if (!field23_b || field21_A.Count <= 0)
			{
				return field20_a;
			}
			List<Vector3> list = field21_A;
			return list[list.Count - 1];
		}
	}

	protected Type2220_g Layout => Mgr.Shop.Layout;

	public Vector3 HeadAnchor => field20_a + field32_C;

	public Vector3 HeadTopAnchor => new Vector3(field20_a.X + field32_C.X, field20_a.Y + field32_C.Y + Rig.HeadTopOffset, field20_a.Z + field32_C.Z);

	public float TopHeight => field32_C.Y + Rig.HeadTopOffset;

	protected float SeatBack => 0.075f * Rig.field368_A.field609_A;

	public Vector3 SeatCentre
	{
		get
		{
			float s = Mathf.DegToRad(field4_A);
			return field20_a + new Vector3(Mathf.Sin(s), 0f, Mathf.Cos(s)) * SeatBack;
		}
	}

	public void Method21_A(ActorManager P_0, string P_1, int P_2, Vector3 P_3, float P_4)
	{
		Mgr = P_0;
		Rig = CharacterRig.Method291_A(P_1, P_2);
		AddChild(Rig, forceReadableName: false, InternalMode.Disabled);
		field20_a = P_3;
		field34_H = P_3.Y;
		field4_A = P_4;
		field32_C = Method25_A();
		field33_c = true;
		Method48_b();
	}

	private Vector3 Method25_A()
	{
		Vector3 headCenter = Rig.HeadCenter;
		float s = Mathf.DegToRad(field4_A);
		float num = Mathf.Sin(s);
		float num2 = Mathf.Cos(s);
		return new Vector3(headCenter.X * num2 + headCenter.Z * num, headCenter.Y, (0f - headCenter.X) * num + headCenter.Z * num2);
	}

	public void Method26_A(Vector3 P_0, float P_1)
	{
		Method31_a();
		field20_a = P_0;
		field34_H = P_0.Y;
		field4_A = P_1;
		Speed = 0f;
		Seated = false;
		field33_c = true;
		Rig.field376_a = false;
		Method48_b();
	}

	public void Method27_A(Type2215_E P_0, Anim P_1)
	{
		Method31_a();
		Method46_A(P_0, out var vector, out field29_b);
		field20_a = vector;
		field4_A = P_0.field17899_A;
		Speed = 0f;
		Seated = true;
		Rig.field376_a = false;
		Rig.field378_C = P_0.field17898_A.Y - vector.Y;
		Rig.Method295_A(P_1);
		Rig.Method299_a();
		field33_c = true;
		Method48_b();
	}

	public void Method28_A(float P_0 = 0.45f)
	{
		Alpha = 0f;
		field25_e = 1f;
		field26_F = P_0;
		Rig.Method306_a(0f);
	}

	public void Method29_a(float P_0 = 0.4f)
	{
		Removing = true;
		field25_e = 0f;
		field26_F = Mathf.Max(0.01f, P_0);
	}

	protected void Method30_B(float P_0)
	{
		Alpha = Mathf.Clamp(P_0, 0f, 1f);
		if (!Removing)
		{
			field25_e = Alpha;
		}
		Rig.Method306_a(Alpha);
	}

	public void Method31_a()
	{
		field14_A.Clear();
		field16_B = false;
		field23_b = false;
		field21_A.Clear();
	}

	public void Method32_A(Vector3 P_0, bool P_1 = false, bool P_2 = false)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Walk,
			field47_A = P_0,
			field51_A = P_1,
			field52_a = P_2
		});
	}

	public void Method33_A(string P_0)
	{
		Method32_A(Layout.Method18698_A(P_0).field17895_A, true);
	}

	public void Method34_b(float P_0)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Face,
			field48_A = P_0
		});
	}

	public void Method35_A(Anim P_0, float P_1, float P_2 = 0.16f)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Shot,
			field50_A = P_0,
			field48_A = P_1,
			field49_a = P_2
		});
	}

	public void Method36_C(float P_0)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Wait,
			field48_A = P_0
		});
	}

	public void Method37_a(Vector3 P_0, float P_1 = 3f)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.WaitClear,
			field47_A = P_0,
			field48_A = P_1
		});
	}

	public void Method38_A(Action P_0)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Call,
			field53_A = P_0
		});
	}

	public void Method39_A(Type2215_E P_0, Anim P_1 = Anim.Sit, Action P_2 = null)
	{
		Method46_A(P_0, out var field47_A, out var vector);
		Method32_A(vector, true);
		Method34_b(P_0.field17899_A);
		if (P_2 != null)
		{
			Method38_A(P_2);
		}
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Sit,
			field47_A = field47_A,
			field48_A = P_0.field17898_A.Y,
			field49_a = P_0.field17899_A,
			field50_A = P_1
		});
	}

	public void Method40_A(Vector3 P_0, float P_1, float P_2 = 0.6f)
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.SeatMove,
			field47_A = P_0,
			field49_a = P_1,
			field48_A = P_2
		});
	}

	public void Method41_B(Vector3 P_0, float P_1)
	{
		Method44_b(P_0, P_1);
		field33_c = true;
		Method48_b();
	}

	private void Method44_b(Vector3 P_0, float P_1)
	{
		field4_A = P_1;
		float s = Mathf.DegToRad(P_1);
		Vector3 vector = new Vector3(Mathf.Sin(s), 0f, Mathf.Cos(s)) * SeatBack;
		field20_a = new Vector3(P_0.X - vector.X, field20_a.Y, P_0.Z - vector.Z);
	}

	public void Method45_B()
	{
		field14_A.Enqueue(new Type5_a
		{
			field46_A = Act.Stand
		});
	}

	private void Method46_A(Type2215_E P_0, out Vector3 P_1, out Vector3 P_2)
	{
		float field609_A = Rig.field368_A.field609_A;
		float s = Mathf.DegToRad(P_0.field17899_A);
		Vector3 vector = new Vector3(Mathf.Sin(s), 0f, Mathf.Cos(s));
		float y = Mgr.Method196_a(P_0.field17898_A);
		P_1 = new Vector3(P_0.field17898_A.X, y, P_0.field17898_A.Z) - vector * SeatBack;
		P_2 = P_1 + vector * (Rig.field368_A.field621_C * 0.985f + Rig.field369_A.field355_E * field609_A + Rig.field368_A.field625_E);
	}

	public virtual void Virtual_A(float P_0, bool P_1)
	{
		if (P_0 > 0f)
		{
			for (int i = 0; i < 6; i++)
			{
				if (!field16_B)
				{
					if (field14_A.Count == 0)
					{
						break;
					}
					field15_A = field14_A.Dequeue();
					field16_B = true;
					field17_d = 0f;
					Method49_C();
				}
				if (!Method50_c(P_0))
				{
					break;
				}
				field16_B = false;
			}
			Method54_a(P_0, P_1);
		}
		if (!Mathf.IsEqualApprox(Alpha, field25_e))
		{
			Alpha = Mathf.MoveToward(Alpha, field25_e, Mathf.Max(P_0, 0.0001f) / field26_F);
			Rig.Method306_a(Alpha);
		}
		if (field11_A.HasValue)
		{
			Vector3 vector = field11_A.Value - field20_a;
			float s = Mathf.DegToRad(field4_A);
			float num = Mathf.Sin(s);
			float num2 = Mathf.Cos(s);
			Rig.Method298_A(new Vector3(vector.X * num2 - vector.Z * num, vector.Y, vector.X * num + vector.Z * num2));
		}
		else
		{
			Rig.Method298_A(null);
		}
		Rig.Method302_A(P_0, P_1);
		if (P_1)
		{
			Vector3 vector2 = Method25_A();
			field32_C = (field33_c ? vector2 : field32_C.Lerp(vector2, Type1078_Z.Method10151_A(11f, P_0)));
			field33_c = false;
		}
		if (Rig.field392_C)
		{
			Rig.field392_C = false;
			if (P_1 && Mgr.Audible)
			{
				Type841_x.Audio?.Method562_A(-7f);
			}
		}
		Method48_b();
	}

	private void Method48_b()
	{
		if (field28_B != field20_a)
		{
			base.Position = field20_a;
			field28_B = field20_a;
		}
		if (field27_f != field4_A)
		{
			base.Rotation = new Vector3(0f, Mathf.DegToRad(field4_A), 0f);
			field27_f = field4_A;
		}
	}

	private void Method49_C()
	{
		switch (field15_A.field46_A)
		{
		case Act.Walk:
			Method51_A(field15_A.field47_A, field15_A.field51_A);
			field24_C = field15_A.field52_a && field23_b;
			break;
		case Act.Sit:
			field19_A = field20_a;
			field29_b = field20_a;
			Rig.field378_C = field15_A.field48_A - field15_A.field47_A.Y;
			Rig.Method295_A(field15_A.field50_A, 0.5f);
			Rig.Method297_A();
			Seated = true;
			break;
		case Act.Stand:
			field19_A = field20_a;
			if (Seated)
			{
				Rig.Method295_A(Anim.Idle, 0.45f);
				Rig.Method297_A();
			}
			break;
		case Act.SeatMove:
			field19_A = SeatCentre;
			field18_E = field4_A;
			break;
		case Act.Shot:
			Rig.Method296_A(field15_A.field50_A, field15_A.field48_A, (field15_A.field49_a > 0f) ? field15_A.field49_a : 0.16f);
			break;
		case Act.Direct:
		case Act.Face:
			break;
		}
	}

	private bool Method50_c(float P_0)
	{
		field17_d += P_0;
		switch (field15_A.field46_A)
		{
		case Act.Walk:
			return !field23_b;
		case Act.Face:
		{
			float num2 = Type1078_Z.Method10156_A(field4_A, field15_A.field48_A);
			if (Mathf.Abs(num2) < 1.5f || field17_d > 2f)
			{
				field4_A = field15_A.field48_A;
				return true;
			}
			float num3 = Mathf.Min(field7_b, 90f + Mathf.Abs(num2) * 6f);
			field4_A += Mathf.Clamp(num2, (0f - num3) * P_0, num3 * P_0);
			return false;
		}
		case Act.Sit:
		{
			float num5 = Mathf.Min(1f, field17_d / 0.62f);
			field20_a = field19_A.Lerp(field15_A.field47_A, Type46_E.Method432_C(num5));
			field4_A += Type1078_Z.Method10156_A(field4_A, field15_A.field49_a) * Type1078_Z.Method10151_A(12f, P_0);
			if (field17_d - P_0 < 0.34100002f && field17_d >= 0.34100002f && Mgr.Audible)
			{
				Type841_x.Audio?.Method561_A("chair_sit", -12f);
			}
			return num5 >= 1f;
		}
		case Act.Stand:
		{
			if (!Seated)
			{
				return true;
			}
			float num = Mathf.Min(1f, field17_d / 0.55f);
			field20_a = field19_A.Lerp(field29_b, Type46_E.Method432_C(num));
			if (num >= 1f)
			{
				Seated = false;
				return true;
			}
			return false;
		}
		case Act.SeatMove:
		{
			if (!Seated)
			{
				return true;
			}
			float num4 = Type46_E.Method432_C(Mathf.Min(1f, field17_d / Mathf.Max(0.01f, field15_A.field48_A)));
			Method44_b(field19_A.Lerp(field15_A.field47_A, num4), field18_E + Type1078_Z.Method10156_A(field18_E, field15_A.field49_a) * num4);
			return field17_d >= field15_A.field48_A;
		}
		case Act.Shot:
		case Act.Wait:
			return field17_d >= field15_A.field48_A;
		case Act.WaitClear:
			if (!(field17_d >= field15_A.field48_A))
			{
				return Mgr.Method200_A(this, field15_A.field47_A);
			}
			return true;
		case Act.Call:
			try
			{
				field15_A.field53_A?.Invoke();
			}
			catch (Exception ex)
			{
				GD.PushError("[Actors] action callback failed: " + ex);
			}
			return true;
		case Act.Direct:
			return true;
		default:
			return true;
		}
	}

	private void Method51_A(Vector3 P_0, bool P_1)
	{
		field21_A.Clear();
		field22_A = 0;
		Type2213_D field17938_A = Layout.field17938_A;
		Vector3 item = new Vector3(P_0.X, 0f, P_0.Z);
		if (field17938_A != null)
		{
			foreach (Vector3 item2 in field17938_A.Method18687_a(field20_a, P_0))
			{
				field21_A.Add(item2);
			}
			if (P_1 && field21_A.Count > 0)
			{
				List<Vector3> list = field21_A;
				Vector3 vector = list[list.Count - 1];
				float num = new Vector2(vector.X - P_0.X, vector.Z - P_0.Z).Length();
				if (num > 0.02f && num < 1.2f)
				{
					field21_A.Add(item);
				}
			}
		}
		if (field21_A.Count == 0)
		{
			field21_A.Add(item);
		}
		field23_b = true;
		field30_G = 0f;
		field31_g = 3f + Type2213_D.Method18688_A(field20_a, field21_A) / Mathf.Max(0.25f, 0.5f * field5_a * field6_B);
		Vector3 vector2 = field20_a;
		List<Vector3> list2 = field21_A;
		if (Method52_A(vector2, list2[list2.Count - 1]) < 0.03f && field21_A.Count == 1)
		{
			field23_b = false;
			field21_A.Clear();
		}
	}

	private static float Method52_A(Vector3 P_0, Vector3 P_1)
	{
		float num = P_0.X - P_1.X;
		float num2 = P_0.Z - P_1.Z;
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	public float Method53_c()
	{
		if (!field23_b)
		{
			return 0f;
		}
		float num = Method52_A(field20_a, field21_A[field22_A]);
		for (int i = field22_A + 1; i < field21_A.Count; i++)
		{
			num += Method52_A(field21_A[i - 1], field21_A[i]);
		}
		return num;
	}

	private void Method54_a(float P_0, bool P_1)
	{
		if (!field23_b)
		{
			Speed = Mathf.MoveToward(Speed, 0f, 6f * P_0);
			Rig.field376_a = false;
			Rig.field375_B = Speed;
			return;
		}
		float a = field5_a * field6_B;
		Vector3 vector = field21_A[field22_A];
		float num = vector.X - field20_a.X;
		float num2 = vector.Z - field20_a.Z;
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		bool flag = field22_A == field21_A.Count - 1;
		if (num3 < ((!flag) ? 0.16f : (field24_C ? 0.2f : 0.012f)))
		{
			if (flag)
			{
				field23_b = false;
				field21_A.Clear();
				if (!field24_C)
				{
					field20_a = new Vector3(vector.X, field20_a.Y, vector.Z);
					Speed = 0f;
					Rig.field376_a = false;
					Rig.field375_B = 0f;
				}
				return;
			}
			field22_A++;
			vector = field21_A[field22_A];
			num = vector.X - field20_a.X;
			num2 = vector.Z - field20_a.Z;
			num3 = Mathf.Sqrt(num * num + num2 * num2);
			flag = field22_A == field21_A.Count - 1;
		}
		float num4 = ((num3 > 1E-05f) ? (1f / num3) : 0f);
		float num5 = num * num4;
		float num6 = num2 * num4;
		float num7 = Method53_c();
		field30_G += P_0;
		if (field30_G > field31_g * 2f + 4f)
		{
			List<Vector3> list = field21_A;
			Vector3 vector2 = list[list.Count - 1];
			field20_a = new Vector3(vector2.X, field20_a.Y, vector2.Z);
			field23_b = false;
			field21_A.Clear();
			Speed = 0f;
			Rig.field376_a = false;
			Rig.field375_B = 0f;
			return;
		}
		float num8 = ((field30_G > field31_g) ? 0f : Type46_E.Method431_b(num7 / 0.7f));
		float num9 = 1f;
		if (num8 > 0.01f)
		{
			Mgr.Method197_A(this, field20_a, ref num5, ref num6, out num9, num8);
		}
		float num10 = Mathf.RadToDeg(Mathf.Atan2(num5, num6));
		float num11 = Type1078_Z.Method10156_A(field4_A, num10);
		float num12 = Mathf.Min(field7_b, 120f + Mathf.Abs(num11) * 7f);
		field4_A += Mathf.Clamp(num11, (0f - num12) * P_0, num12 * P_0);
		float num13 = num7 + (field24_C ? 3f : 0f);
		float num14 = Mathf.Min(a, Mathf.Sqrt(5.2f * num13) + 0.12f);
		float weight = 1f - Type46_E.Method431_b((Mathf.Abs(num11) - 25f) / 80f);
		num14 *= Mathf.Lerp(0.25f, 1f, weight) * num9;
		Speed = Mathf.MoveToward(Speed, num14, ((num14 > Speed) ? 3.4f : 5.5f) * P_0);
		float num15 = Mathf.Min(Speed * P_0, num3);
		field20_a += new Vector3(num5 * num15, 0f, num6 * num15);
		field34_H = Mathf.Lerp(field34_H, Mgr.Method196_a(field20_a), Type1078_Z.Method10151_A(14f, P_0));
		field20_a.Y = field34_H;
		float field374_a = Rig.field374_a;
		float b = 2f * Rig.Method294_A(Mathf.Max(Speed, 0.2f));
		float num16 = field374_a + num15 / Mathf.Max(0.2f, b);
		if (P_1 && Mgr.Audible && Rig.MoveBlend > 0.5f && Alpha > 0.5f && ((field374_a < 0.5f && num16 >= 0.5f) || num16 >= 1f))
		{
			Type841_x.Audio?.Method562_A(field8_C);
		}
		Rig.field374_a = num16 - Mathf.Floor(num16);
		Rig.field375_B = Speed;
		Rig.field376_a = true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(25)
		{
			new MethodInfo(Type6_B.field54_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "mgr", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "modelPath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field55_a, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type6_B.field56_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field57_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field58_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field59_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field60_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type6_B.field61_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "exact", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "through", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field62_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field63_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "yawDeg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field64_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field65_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field66_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "timeout", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field67_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yawDeg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field68_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yawDeg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field69_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yawDeg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field70_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type6_B.field71_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field72_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type6_B.field73_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type6_B.field74_K, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field75_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "target", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "exact", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field76_L, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type6_B.field77_l, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type6_B.field78_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type6_B.field54_A && P_1.Count == 5)
		{
			Method21_A(VariantUtils.ConvertTo<ActorManager>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Vector3>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field55_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method25_A());
			return true;
		}
		if (method == Type6_B.field56_B && P_1.Count == 2)
		{
			Method26_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field57_b && P_1.Count == 1)
		{
			Method28_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field58_C && P_1.Count == 1)
		{
			Method29_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field59_c && P_1.Count == 1)
		{
			Method30_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field60_D && P_1.Count == 0)
		{
			Method31_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field61_d && P_1.Count == 3)
		{
			Method32_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field62_E && P_1.Count == 1)
		{
			Method33_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field63_e && P_1.Count == 1)
		{
			Method34_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field64_F && P_1.Count == 3)
		{
			Method35_A(VariantUtils.ConvertTo<Anim>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field65_f && P_1.Count == 1)
		{
			Method36_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field66_G && P_1.Count == 2)
		{
			Method37_a(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field67_g && P_1.Count == 3)
		{
			Method40_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field68_H && P_1.Count == 2)
		{
			Method41_B(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field69_h && P_1.Count == 2)
		{
			Method44_b(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field70_I && P_1.Count == 0)
		{
			Method45_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field71_i && P_1.Count == 2)
		{
			Virtual_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field72_J && P_1.Count == 0)
		{
			Method48_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field73_j && P_1.Count == 0)
		{
			Method49_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field74_K && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method50_c(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type6_B.field75_k && P_1.Count == 2)
		{
			Method51_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type6_B.field76_L && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method52_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type6_B.field77_l && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method53_c());
			return true;
		}
		if (method == Type6_B.field78_M && P_1.Count == 2)
		{
			Method54_a(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method57_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type6_B.field76_L && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method52_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type6_B.field54_A)
		{
			return true;
		}
		if (method == Type6_B.field55_a)
		{
			return true;
		}
		if (method == Type6_B.field56_B)
		{
			return true;
		}
		if (method == Type6_B.field57_b)
		{
			return true;
		}
		if (method == Type6_B.field58_C)
		{
			return true;
		}
		if (method == Type6_B.field59_c)
		{
			return true;
		}
		if (method == Type6_B.field60_D)
		{
			return true;
		}
		if (method == Type6_B.field61_d)
		{
			return true;
		}
		if (method == Type6_B.field62_E)
		{
			return true;
		}
		if (method == Type6_B.field63_e)
		{
			return true;
		}
		if (method == Type6_B.field64_F)
		{
			return true;
		}
		if (method == Type6_B.field65_f)
		{
			return true;
		}
		if (method == Type6_B.field66_G)
		{
			return true;
		}
		if (method == Type6_B.field67_g)
		{
			return true;
		}
		if (method == Type6_B.field68_H)
		{
			return true;
		}
		if (method == Type6_B.field69_h)
		{
			return true;
		}
		if (method == Type6_B.field70_I)
		{
			return true;
		}
		if (method == Type6_B.field71_i)
		{
			return true;
		}
		if (method == Type6_B.field72_J)
		{
			return true;
		}
		if (method == Type6_B.field73_j)
		{
			return true;
		}
		if (method == Type6_B.field74_K)
		{
			return true;
		}
		if (method == Type6_B.field75_k)
		{
			return true;
		}
		if (method == Type6_B.field76_L)
		{
			return true;
		}
		if (method == Type6_B.field77_l)
		{
			return true;
		}
		if (method == Type6_B.field78_M)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type7_b.field79_A)
		{
			Mgr = VariantUtils.ConvertTo<ActorManager>(in value);
			return true;
		}
		if (name == Type7_b.field80_a)
		{
			Rig = VariantUtils.ConvertTo<CharacterRig>(in value);
			return true;
		}
		if (name == Type7_b.field81_B)
		{
			Speed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field82_b)
		{
			Seated = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type7_b.field83_C)
		{
			Alpha = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field84_c)
		{
			Removing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type7_b.field96_i)
		{
			field3_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type7_b.field97_J)
		{
			field4_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field98_j)
		{
			field5_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field99_K)
		{
			field6_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field100_k)
		{
			field7_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field101_L)
		{
			field8_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field102_l)
		{
			field16_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type7_b.field103_M)
		{
			field17_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field104_m)
		{
			field18_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field105_N)
		{
			field19_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type7_b.field106_n)
		{
			field20_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type7_b.field107_O)
		{
			field22_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type7_b.field108_o)
		{
			field23_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type7_b.field109_P)
		{
			field24_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type7_b.field110_p)
		{
			field25_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field111_Q)
		{
			field26_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field112_q)
		{
			field27_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field113_R)
		{
			field28_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type7_b.field114_r)
		{
			field29_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type7_b.field115_S)
		{
			field30_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field116_s)
		{
			field31_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type7_b.field117_T)
		{
			field32_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type7_b.field118_t)
		{
			field33_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type7_b.field119_U)
		{
			field34_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type7_b.field79_A)
		{
			value = VariantUtils.CreateFrom<ActorManager>(Mgr);
			return true;
		}
		if (name == Type7_b.field80_a)
		{
			value = VariantUtils.CreateFrom<CharacterRig>(Rig);
			return true;
		}
		float from;
		if (name == Type7_b.field81_B)
		{
			from = Speed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type7_b.field82_b)
		{
			from2 = Seated;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type7_b.field83_C)
		{
			from = Alpha;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type7_b.field84_c)
		{
			from2 = Removing;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Vector3 from3;
		if (name == Type7_b.field85_D)
		{
			from3 = Pos;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type7_b.field86_d)
		{
			from2 = HasPath;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type7_b.field87_E)
		{
			from2 = Busy;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type7_b.field88_e)
		{
			from2 = InTransition;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type7_b.field89_F)
		{
			from2 = OnSeat;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type7_b.field90_f)
		{
			from3 = StandPoint;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type7_b.field91_G)
		{
			from3 = HeadAnchor;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type7_b.field92_g)
		{
			from3 = HeadTopAnchor;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type7_b.field93_H)
		{
			from = TopHeight;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type7_b.field94_h)
		{
			from = SeatBack;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type7_b.field95_I)
		{
			from3 = SeatCentre;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type7_b.field96_i)
		{
			value = VariantUtils.CreateFrom(in field3_A);
			return true;
		}
		if (name == Type7_b.field97_J)
		{
			value = VariantUtils.CreateFrom(in field4_A);
			return true;
		}
		if (name == Type7_b.field98_j)
		{
			value = VariantUtils.CreateFrom(in field5_a);
			return true;
		}
		if (name == Type7_b.field99_K)
		{
			value = VariantUtils.CreateFrom(in field6_B);
			return true;
		}
		if (name == Type7_b.field100_k)
		{
			value = VariantUtils.CreateFrom(in field7_b);
			return true;
		}
		if (name == Type7_b.field101_L)
		{
			value = VariantUtils.CreateFrom(in field8_C);
			return true;
		}
		if (name == Type7_b.field102_l)
		{
			value = VariantUtils.CreateFrom(in field16_B);
			return true;
		}
		if (name == Type7_b.field103_M)
		{
			value = VariantUtils.CreateFrom(in field17_d);
			return true;
		}
		if (name == Type7_b.field104_m)
		{
			value = VariantUtils.CreateFrom(in field18_E);
			return true;
		}
		if (name == Type7_b.field105_N)
		{
			value = VariantUtils.CreateFrom(in field19_A);
			return true;
		}
		if (name == Type7_b.field106_n)
		{
			value = VariantUtils.CreateFrom(in field20_a);
			return true;
		}
		if (name == Type7_b.field107_O)
		{
			value = VariantUtils.CreateFrom(in field22_A);
			return true;
		}
		if (name == Type7_b.field108_o)
		{
			value = VariantUtils.CreateFrom(in field23_b);
			return true;
		}
		if (name == Type7_b.field109_P)
		{
			value = VariantUtils.CreateFrom(in field24_C);
			return true;
		}
		if (name == Type7_b.field110_p)
		{
			value = VariantUtils.CreateFrom(in field25_e);
			return true;
		}
		if (name == Type7_b.field111_Q)
		{
			value = VariantUtils.CreateFrom(in field26_F);
			return true;
		}
		if (name == Type7_b.field112_q)
		{
			value = VariantUtils.CreateFrom(in field27_f);
			return true;
		}
		if (name == Type7_b.field113_R)
		{
			value = VariantUtils.CreateFrom(in field28_B);
			return true;
		}
		if (name == Type7_b.field114_r)
		{
			value = VariantUtils.CreateFrom(in field29_b);
			return true;
		}
		if (name == Type7_b.field115_S)
		{
			value = VariantUtils.CreateFrom(in field30_G);
			return true;
		}
		if (name == Type7_b.field116_s)
		{
			value = VariantUtils.CreateFrom(in field31_g);
			return true;
		}
		if (name == Type7_b.field117_T)
		{
			value = VariantUtils.CreateFrom(in field32_C);
			return true;
		}
		if (name == Type7_b.field118_t)
		{
			value = VariantUtils.CreateFrom(in field33_c);
			return true;
		}
		if (name == Type7_b.field119_U)
		{
			value = VariantUtils.CreateFrom(in field34_H);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type7_b.field79_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type7_b.field80_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type7_b.field96_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field97_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field98_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field99_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field100_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field101_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field81_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field82_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field83_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field84_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field85_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field86_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field87_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field88_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field89_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field90_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field102_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field103_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field104_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field105_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field106_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type7_b.field107_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field108_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field109_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field110_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field111_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field112_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field113_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field114_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field115_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field116_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field117_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type7_b.field118_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field119_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field91_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field92_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field93_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type7_b.field94_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type7_b.field95_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type7_b.field79_A, Variant.From<ActorManager>(Mgr));
		P_0.AddProperty(Type7_b.field80_a, Variant.From<CharacterRig>(Rig));
		P_0.AddProperty(Type7_b.field81_B, Variant.From<float>(Speed));
		P_0.AddProperty(Type7_b.field82_b, Variant.From<bool>(Seated));
		P_0.AddProperty(Type7_b.field83_C, Variant.From<float>(Alpha));
		P_0.AddProperty(Type7_b.field84_c, Variant.From<bool>(Removing));
		P_0.AddProperty(Type7_b.field96_i, Variant.From(in field3_A));
		P_0.AddProperty(Type7_b.field97_J, Variant.From(in field4_A));
		P_0.AddProperty(Type7_b.field98_j, Variant.From(in field5_a));
		P_0.AddProperty(Type7_b.field99_K, Variant.From(in field6_B));
		P_0.AddProperty(Type7_b.field100_k, Variant.From(in field7_b));
		P_0.AddProperty(Type7_b.field101_L, Variant.From(in field8_C));
		P_0.AddProperty(Type7_b.field102_l, Variant.From(in field16_B));
		P_0.AddProperty(Type7_b.field103_M, Variant.From(in field17_d));
		P_0.AddProperty(Type7_b.field104_m, Variant.From(in field18_E));
		P_0.AddProperty(Type7_b.field105_N, Variant.From(in field19_A));
		P_0.AddProperty(Type7_b.field106_n, Variant.From(in field20_a));
		P_0.AddProperty(Type7_b.field107_O, Variant.From(in field22_A));
		P_0.AddProperty(Type7_b.field108_o, Variant.From(in field23_b));
		P_0.AddProperty(Type7_b.field109_P, Variant.From(in field24_C));
		P_0.AddProperty(Type7_b.field110_p, Variant.From(in field25_e));
		P_0.AddProperty(Type7_b.field111_Q, Variant.From(in field26_F));
		P_0.AddProperty(Type7_b.field112_q, Variant.From(in field27_f));
		P_0.AddProperty(Type7_b.field113_R, Variant.From(in field28_B));
		P_0.AddProperty(Type7_b.field114_r, Variant.From(in field29_b));
		P_0.AddProperty(Type7_b.field115_S, Variant.From(in field30_G));
		P_0.AddProperty(Type7_b.field116_s, Variant.From(in field31_g));
		P_0.AddProperty(Type7_b.field117_T, Variant.From(in field32_C));
		P_0.AddProperty(Type7_b.field118_t, Variant.From(in field33_c));
		P_0.AddProperty(Type7_b.field119_U, Variant.From(in field34_H));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type7_b.field79_A, out var value))
		{
			Mgr = value.As<ActorManager>();
		}
		if (P_0.TryGetProperty(Type7_b.field80_a, out var value2))
		{
			Rig = value2.As<CharacterRig>();
		}
		if (P_0.TryGetProperty(Type7_b.field81_B, out var value3))
		{
			Speed = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field82_b, out var value4))
		{
			Seated = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type7_b.field83_C, out var value5))
		{
			Alpha = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field84_c, out var value6))
		{
			Removing = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type7_b.field96_i, out var value7))
		{
			field3_A = value7.As<string>();
		}
		if (P_0.TryGetProperty(Type7_b.field97_J, out var value8))
		{
			field4_A = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field98_j, out var value9))
		{
			field5_a = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field99_K, out var value10))
		{
			field6_B = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field100_k, out var value11))
		{
			field7_b = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field101_L, out var value12))
		{
			field8_C = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field102_l, out var value13))
		{
			field16_B = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type7_b.field103_M, out var value14))
		{
			field17_d = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field104_m, out var value15))
		{
			field18_E = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field105_N, out var value16))
		{
			field19_A = value16.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type7_b.field106_n, out var value17))
		{
			field20_a = value17.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type7_b.field107_O, out var value18))
		{
			field22_A = value18.As<int>();
		}
		if (P_0.TryGetProperty(Type7_b.field108_o, out var value19))
		{
			field23_b = value19.As<bool>();
		}
		if (P_0.TryGetProperty(Type7_b.field109_P, out var value20))
		{
			field24_C = value20.As<bool>();
		}
		if (P_0.TryGetProperty(Type7_b.field110_p, out var value21))
		{
			field25_e = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field111_Q, out var value22))
		{
			field26_F = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field112_q, out var value23))
		{
			field27_f = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field113_R, out var value24))
		{
			field28_B = value24.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type7_b.field114_r, out var value25))
		{
			field29_b = value25.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type7_b.field115_S, out var value26))
		{
			field30_G = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field116_s, out var value27))
		{
			field31_g = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type7_b.field117_T, out var value28))
		{
			field32_C = value28.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type7_b.field118_t, out var value29))
		{
			field33_c = value29.As<bool>();
		}
		if (P_0.TryGetProperty(Type7_b.field119_U, out var value30))
		{
			field34_H = value30.As<float>();
		}
	}
}
