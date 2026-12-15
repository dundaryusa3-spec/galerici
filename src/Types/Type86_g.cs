using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_b;
using Recovered_d;
using ServisJaya;

namespace Recovered_A;

public class Type86_g : Node3D
{
	public sealed class Type87_A
	{
		public readonly struct Type88_A : IEquatable<Type88_A>
		{
			[CompilerGenerated]
			private readonly bool field951_A;

			[CompilerGenerated]
			private readonly double field952_A;

			[CompilerGenerated]
			private readonly long field953_A;

			public bool Work
			{
				[CompilerGenerated]
				get
				{
					return field951_A;
				}
				[CompilerGenerated]
				init
				{
					field951_A = value;
				}
			}

			public double Ms
			{
				[CompilerGenerated]
				get
				{
					return field952_A;
				}
				[CompilerGenerated]
				init
				{
					field952_A = value;
				}
			}

			public long Bytes
			{
				[CompilerGenerated]
				get
				{
					return field953_A;
				}
				[CompilerGenerated]
				init
				{
					field953_A = value;
				}
			}

			public Type88_A(bool P_0, double P_1, long P_2)
			{
				field951_A = P_0;
				field952_A = P_1;
				field953_A = P_2;
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Change");
				stringBuilder.Append(" { ");
				if (Method831_A(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			private bool Method831_A(StringBuilder P_0)
			{
				P_0.Append("Work = ");
				P_0.Append(Work.ToString());
				P_0.Append(", Ms = ");
				P_0.Append(Ms.ToString());
				P_0.Append(", Bytes = ");
				P_0.Append(Bytes.ToString());
				return true;
			}

			[CompilerGenerated]
			public static bool operator !=(Type88_A P_0, Type88_A P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(Type88_A P_0, Type88_A P_1)
			{
				return P_0.Equals(P_1);
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return (EqualityComparer<bool>.Default.GetHashCode(field951_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(field952_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(field953_A);
			}

			[CompilerGenerated]
			public override bool Equals(object P_0)
			{
				if (P_0 is Type88_A)
				{
					return Equals((Type88_A)P_0);
				}
				return false;
			}

			[CompilerGenerated]
			public bool Equals(Type88_A P_0)
			{
				if (EqualityComparer<bool>.Default.Equals(field951_A, P_0.field951_A) && EqualityComparer<double>.Default.Equals(field952_A, P_0.field952_A))
				{
					return EqualityComparer<long>.Default.Equals(field953_A, P_0.field953_A);
				}
				return false;
			}

			[CompilerGenerated]
			public void Method837_A(out bool P_0, out double P_1, out long P_2)
			{
				P_0 = Work;
				P_1 = Ms;
				P_2 = Bytes;
			}
		}

		public readonly List<Type88_A> field947_A = new List<Type88_A>();

		public Type88_A? field948_A;

		internal long field949_A;

		internal long field950_a;

		internal void Method820_A()
		{
			field950_a = GC.GetAllocatedBytesForCurrentThread();
			field949_A = Stopwatch.GetTimestamp();
		}

		internal Type88_A Method821_A(bool P_0)
		{
			return new Type88_A(P_0, (double)(Stopwatch.GetTimestamp() - field949_A) * 1000.0 / (double)Stopwatch.Frequency, GC.GetAllocatedBytesForCurrentThread() - field950_a);
		}
	}

	public class Type89_a : MethodName
	{
		public static readonly StringName field954_A = "Setup";

		public static readonly StringName field955_a = "Hold";

		public static readonly StringName field956_B = "Take";

		public static readonly StringName field957_b = "Release";

		public static readonly StringName field958_C = "SetPose";

		public static readonly StringName field959_c = "ClearTool";

		public static readonly StringName field960_D = "CanWork";

		public static readonly StringName field961_d = "WarmPliers";

		public static readonly StringName field962_E = "SetPliersWork";

		public static readonly StringName field963_e = "FindJaws";

		public static readonly StringName field964_F = "SetJaws";

		public static readonly StringName field965_f = "Kick";

		public static readonly StringName field966_G = "SetPoseInternal";

		public static readonly StringName field967_g = "PlaceHand";

		public static readonly StringName field968_H = "Placeholder";

		public static readonly StringName field969_h = "RelativeTo";

		public static readonly StringName field970_I = "ModelPath";

		public static readonly StringName field971_i = "DefaultYaw";

		public static readonly StringName field972_J = "DefaultRoll";

		public static readonly StringName field973_j = "DefaultPitch";

		public static readonly StringName field974_K = "ResetYaw";

		public static readonly StringName field975_k = "MoveTo";

		public static readonly StringName field976_L = "Follow";

		public static readonly StringName field977_l = "Rest";

		public static readonly StringName field978_M = "SetPress";

		public static readonly StringName field979_m = "Lift";

		public static readonly StringName field980_N = "Tap";

		public static readonly StringName field981_n = "_Process";

		public static readonly StringName field982_O = "Apply";
	}

	public class Type90_B : PropertyName
	{
		public static readonly StringName field983_A = "IsLeft";

		public static readonly StringName field984_a = "ToolId";

		public static readonly StringName field985_B = "Tool";

		public static readonly StringName field986_b = "Pose";

		public static readonly StringName field987_C = "FollowMouse";

		public static readonly StringName field988_c = "GripBack";

		public static readonly StringName field989_D = "Speed";

		public static readonly StringName field990_d = "Tip";

		public static readonly StringName field991_E = "Target";

		public static readonly StringName field992_e = "Pressing";

		public static readonly StringName field993_F = "RestPoint";

		public static readonly StringName field994_f = "PliersWork";

		public static readonly StringName field995_G = "HasJaws";

		public static readonly StringName field996_g = "JawDeg";

		public static readonly StringName field997_H = "JawA";

		public static readonly StringName field998_h = "JawB";

		public static readonly StringName field999_I = "AimBasis";

		public static readonly StringName field1000_i = "KickNow";

		public static readonly StringName field1001_J = "FollowHeight";

		public static readonly StringName field1002_j = "Yaw";

		public static readonly StringName field1003_K = "Pitch";

		public static readonly StringName field1004_k = "Smooth";

		public static readonly StringName field1005_L = "Tremor";

		public static readonly StringName field1006_l = "Spin";

		public static readonly StringName field1007_M = "Roll";

		public static readonly StringName field1008_m = "_scene";

		public static readonly StringName field1009_N = "_pivot";

		public static readonly StringName field1010_n = "_toolHolder";

		public static readonly StringName field1011_O = "_handHolder";

		public static readonly StringName field1012_o = "_hand";

		public static readonly StringName field1013_P = "_pos";

		public static readonly StringName field1014_p = "_vel";

		public static readonly StringName field1015_Q = "_target";

		public static readonly StringName field1016_q = "_rest";

		public static readonly StringName field1017_R = "_gripLocal";

		public static readonly StringName field1018_r = "_yawNow";

		public static readonly StringName field1019_S = "_press";

		public static readonly StringName field1020_s = "_pressTarget";

		public static readonly StringName field1021_T = "_pressSpeed";

		public static readonly StringName field1022_t = "_time";

		public static readonly StringName field1023_U = "_swap";

		public static readonly StringName field1024_u = "_restYaw";

		public static readonly StringName field1025_V = "_gripBack";

		public static readonly StringName field1026_v = "_pitchNow";

		public static readonly StringName field1027_W = "_rollNow";

		public static readonly StringName field1028_w = "_halfA";

		public static readonly StringName field1029_X = "_halfB";

		public static readonly StringName field1030_x = "_restA";

		public static readonly StringName field1031_Y = "_restB";

		public static readonly StringName field1032_y = "_kick";

		public static readonly StringName field1033_Z = "_kickVel";

		public static readonly StringName field1034_z = "_jaw";

		public static readonly StringName field1035_aA = "_kickK";

		public static readonly StringName field1036_aa = "_lean";

		public static readonly StringName field1037_aB = "_atRest";

		public static readonly StringName field1038_ab = "_swapTween";
	}

	public class Type91_b : SignalName
	{
	}

	[CompilerGenerated]
	private bool field892_A;

	[CompilerGenerated]
	private string field893_A;

	[CompilerGenerated]
	private Node3D field894_A;

	[CompilerGenerated]
	private HandPose field895_A = HandPose.Flat;

	[CompilerGenerated]
	private bool field896_a;

	public float field897_A = 0.016f;

	public float field898_a;

	public float field899_B;

	public float field900_b = 0.065f;

	public float field901_C = 1f;

	public float field902_c;

	public float field903_D;

	private BenchScene field904_A;

	private Node3D field905_a;

	private Node3D field906_B;

	private Node3D field907_b;

	private Node3D field908_C;

	private Vector3 field909_A;

	private Vector3 field910_a;

	private Vector3 field911_B;

	private Vector3 field912_b;

	private Vector3 field913_C;

	private float field914_d;

	private float field915_E;

	private float field916_e;

	private float field917_F = 60f;

	private float field918_f;

	private float field919_G;

	private float field920_g;

	private float field921_H;

	private float field922_h;

	private float field923_I;

	private Node3D field924_c;

	private Node3D field925_D;

	private Transform3D field926_A;

	private Transform3D field927_a;

	private Vector3 field928_c;

	private Vector3 field929_D;

	private float field930_i;

	private float field931_J = 520f;

	private Vector2 field932_A;

	private bool field933_B = true;

	private Tween field934_A;

	private const string field935_a = "res://assets/models/bench_tools/";

	public const float field936_j = 22f;

	public static float field937_K = 14f;

	public static float field938_k = 24f;

	public static float field939_L = 28f;

	public static float field940_l = 90f;

	public static float field941_M = 0.03f;

	public static bool field942_b;

	private const string field943_B = "hand_r_pliers";

	[CompilerGenerated]
	private bool field944_C;

	private static bool field945_c;

	public static Type87_A field946_A;

	public bool IsLeft
	{
		[CompilerGenerated]
		get
		{
			return field892_A;
		}
		[CompilerGenerated]
		private set
		{
			field892_A = value;
		}
	}

	public string ToolId
	{
		[CompilerGenerated]
		get
		{
			return field893_A;
		}
		[CompilerGenerated]
		private set
		{
			field893_A = value;
		}
	}

	public Node3D Tool
	{
		[CompilerGenerated]
		get
		{
			return field894_A;
		}
		[CompilerGenerated]
		private set
		{
			field894_A = value;
		}
	}

	public HandPose Pose
	{
		[CompilerGenerated]
		get
		{
			return field895_A;
		}
		[CompilerGenerated]
		private set
		{
			field895_A = value;
		}
	}

	public bool FollowMouse
	{
		[CompilerGenerated]
		get
		{
			return field896_a;
		}
		[CompilerGenerated]
		private set
		{
			field896_a = value;
		}
	}

	public float GripBack
	{
		get
		{
			return field921_H;
		}
		set
		{
			field921_H = value;
			Method791_a();
		}
	}

	public float Speed => field910_a.Length();

	public Vector3 Tip
	{
		get
		{
			if (field905_a == null || !field905_a.IsInsideTree())
			{
				return base.GlobalPosition;
			}
			return field905_a.GlobalPosition;
		}
	}

	public Vector3 Target
	{
		get
		{
			if (field904_A == null)
			{
				return field911_B;
			}
			return field904_A.ToGlobal(field911_B);
		}
	}

	public bool Pressing => field916_e > 0.0001f;

	public Vector3 RestPoint
	{
		get
		{
			if (field904_A == null)
			{
				return field912_b;
			}
			return field904_A.ToGlobal(field912_b);
		}
	}

	public bool PliersWork
	{
		[CompilerGenerated]
		get
		{
			return field944_C;
		}
		[CompilerGenerated]
		private set
		{
			field944_C = value;
		}
	}

	public bool HasJaws
	{
		get
		{
			if (field924_c != null && field925_D != null && GodotObject.IsInstanceValid(field924_c))
			{
				return GodotObject.IsInstanceValid(field925_D);
			}
			return false;
		}
	}

	public float JawDeg => field930_i;

	public Node3D JawA
	{
		get
		{
			if (!HasJaws)
			{
				return null;
			}
			return field924_c;
		}
	}

	public Node3D JawB
	{
		get
		{
			if (!HasJaws)
			{
				return null;
			}
			return field925_D;
		}
	}

	public Basis AimBasis
	{
		get
		{
			Basis basis = new Basis(Vector3.Up, Mathf.DegToRad(field898_a)) * Basis.FromEuler(new Vector3(Mathf.DegToRad(field899_B), 0f, 0f), EulerOrder.Yxz);
			if (Mathf.Abs(field903_D) > 0.0001f && field913_C.LengthSquared() > 1E-08f)
			{
				basis *= new Basis(field913_C.Normalized(), Mathf.DegToRad(field903_D));
			}
			return ((field904_A != null) ? field904_A.GlobalBasis.Orthonormalized() : Basis.Identity) * basis;
		}
	}

	public Vector3 KickNow => field928_c;

	internal void Method768_A(BenchScene P_0, bool P_1, Vector3 P_2, float P_3)
	{
		field904_A = P_0;
		IsLeft = P_1;
		field912_b = P_2;
		field920_g = P_3;
		field898_a = (field914_d = field920_g);
		field905_a = new Node3D
		{
			Name = "Pivot"
		};
		AddChild(field905_a, forceReadableName: false, InternalMode.Disabled);
		field906_B = new Node3D
		{
			Name = "ToolHolder"
		};
		field907_b = new Node3D
		{
			Name = "HandHolder"
		};
		field905_a.AddChild(field906_B, forceReadableName: false, InternalMode.Disabled);
		field905_a.AddChild(field907_b, forceReadableName: false, InternalMode.Disabled);
		field909_A = (field911_B = P_2);
		field918_f = (P_1 ? 3.7f : 0f);
		Method790_A(P_1 ? HandPose.Flat : HandPose.Point);
		Method806_B(0f);
	}

	public void Method769_A(string P_0, bool P_1 = false)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			Method771_A(P_1);
		}
		else if (P_0 == "gulung")
		{
			Method772_A(IsLeft ? HandPose.Flat : HandPose.Point, P_1);
		}
		else if (P_0 == "termometer")
		{
			Method772_A(IsLeft ? HandPose.Flat : HandPose.Point, P_1);
		}
		else if (!(P_0 == ToolId) || Tool == null)
		{
			string field1042_A = P_0;
			Method789_A(P_1, delegate
			{
				Method770_a(field1042_A, false);
			});
		}
	}

	private void Method770_a(string P_0, bool P_1)
	{
		Method773_A();
		ToolId = P_0;
		Tool = Type128_j.Method1121_A(Method794_a(P_0));
		if (Tool != null)
		{
			Tool.Name = "Tool";
			field906_B.AddChild(Tool, forceReadableName: false, InternalMode.Disabled);
			PliersWork = P_1 && Method776_A(Tool, P_0);
			Node3D node3D = Tool.Method10163_a("Grip");
			field913_C = ((node3D != null) ? (Tool.Transform * Method793_A(node3D, Tool)) : new Vector3(0f, 0.036f, 0.05f));
			Method783_A(P_0);
		}
		else
		{
			field913_C = new Vector3(0f, 0.036f, 0.05f);
		}
		Method790_A(HandPose.Grip);
		field898_a = Method795_B(P_0);
		field903_D = Method796_b(P_0);
		field899_B = Method797_C(P_0);
		if (PliersWork)
		{
			field902_c = Mathf.DegToRad(field940_l);
			GripBack = field941_M;
		}
	}

	public void Method771_A(bool P_0 = false)
	{
		if (Tool != null || ToolId != null)
		{
			Method789_A(P_0, delegate
			{
				Method773_A();
				Method790_A(IsLeft ? HandPose.Flat : HandPose.Point);
			});
		}
	}

	public void Method772_A(HandPose P_0, bool P_1 = false)
	{
		if (Tool != null || Pose != P_0)
		{
			Method789_A(P_1, delegate
			{
				Method773_A();
				Method790_A(P_0);
			});
		}
	}

	private void Method773_A()
	{
		if (Tool != null && GodotObject.IsInstanceValid(Tool))
		{
			field906_B.RemoveChild(Tool);
			Tool.QueueFree();
		}
		Tool = null;
		ToolId = null;
		field902_c = 0f;
		field899_B = 0f;
		field903_D = 0f;
		field923_I = 0f;
		field921_H = 0f;
		field924_c = (field925_D = null);
		field930_i = 0f;
		PliersWork = false;
	}

	private bool Method776_A(Node3D P_0, string P_1)
	{
		if (!IsLeft && P_1 == "tang" && !field942_b && P_0.Method10163_a("Half_A") != null && P_0.Method10163_a("Half_B") != null)
		{
			return ResourceLoader.Exists("res://assets/models/bench_tools/hand_r_pliers.glb");
		}
		return false;
	}

	public static void Method777_A(Node3D P_0 = null, float P_1 = 1f)
	{
		if (field945_c || field942_b)
		{
			return;
		}
		Type87_A type87_A = field946_A;
		type87_A?.Method820_A();
		Node3D node3D = Type128_j.Method1121_A(Method794_a("tang"));
		bool num = node3D != null && node3D.Method10163_a("Half_A") != null && node3D.Method10163_a("Half_B") != null;
		node3D?.Free();
		Node3D node3D2 = (num ? Type128_j.Method1121_A("res://assets/models/bench_tools/hand_r_pliers.glb") : null);
		if (node3D2 != null)
		{
			Type165_l.Method1334_a(node3D2);
			Type2207_c.Method18656_A(node3D2);
			field945_c = true;
			if (type87_A != null)
			{
				type87_A.field948_A = type87_A.Method821_A(true);
			}
			if (P_0 == null)
			{
				node3D2.Free();
				return;
			}
			node3D2.Scale = Vector3.One * P_1;
			P_0.AddChild(node3D2, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public void Method778_A(bool P_0, bool P_1 = false)
	{
		if (Tool == null || ToolId != "tang")
		{
			return;
		}
		if (P_0 && !Method776_A(Tool, ToolId))
		{
			P_0 = false;
		}
		if (P_0 != PliersWork)
		{
			string field1046_A = ToolId;
			Method789_A(P_1, delegate
			{
				Type87_A type87_A = field946_A;
				type87_A?.Method820_A();
				Method770_a(field1046_A, P_0);
				field914_d = field898_a;
				field923_I = field903_D;
				field922_h = field899_B;
				type87_A?.field947_A.Add(type87_A.Method821_A(P_0));
			});
		}
	}

	private void Method783_A(string P_0)
	{
		field924_c = (field942_b ? null : Tool.Method10163_a("Half_A"));
		field925_D = (field942_b ? null : Tool.Method10163_a("Half_B"));
		if (field924_c == null || field925_D == null)
		{
			field924_c = (field925_D = null);
			return;
		}
		field926_A = field924_c.Transform;
		field927_a = field925_D.Transform;
	}

	public void Method784_A(float P_0)
	{
		if (HasJaws)
		{
			field930_i = Mathf.Clamp(P_0, 0f, 22f);
			float num = Mathf.DegToRad(field930_i);
			field924_c.Transform = new Transform3D(field926_A.Basis * new Basis(Vector3.Back, num), field926_A.Origin);
			field925_D.Transform = new Transform3D(field927_a.Basis * new Basis(Vector3.Back, 0f - num), field927_a.Origin);
			Basis basis = new Basis(field926_A.Basis.Z.Normalized(), 0f - num);
			Tool.Transform = new Transform3D(basis, field926_A.Origin - basis * field926_A.Origin);
		}
	}

	public bool Method786_A(float P_0, out Vector3 P_1, out Vector3 P_2, out Vector3 P_3)
	{
		P_1 = (P_2 = (P_3 = Vector3.Zero));
		if (!HasJaws)
		{
			return false;
		}
		float s = Mathf.DegToRad(Mathf.Clamp(P_0, 0f, 22f));
		Basis basis = AimBasis * ((Mathf.Abs(field902_c) > 1E-05f && field913_C.LengthSquared() > 1E-08f) ? new Basis(field913_C.Normalized(), field902_c) : Basis.Identity);
		Vector3 vector = -field926_A.Basis.Y.Normalized();
		Vector3 vector2 = field926_A.Basis.X.Normalized();
		P_2 = basis * (vector * Mathf.Cos(s) - vector2 * Mathf.Sin(s));
		P_3 = basis * (vector * Mathf.Sin(s) + vector2 * Mathf.Cos(s));
		P_1 = basis * field926_A.Origin;
		return true;
	}

	public void Method787_A(Vector3 P_0, float P_1 = 520f)
	{
		field931_J = Mathf.Max(60f, P_1);
		field929_D += ((field904_A != null) ? (field904_A.GlobalBasis.Orthonormalized().Inverse() * P_0) : P_0) * Mathf.Sqrt(field931_J) * 2.2f;
	}

	private void Method789_A(bool P_0, Action P_1)
	{
		field934_A?.Kill();
		P_1();
		if (P_0 || !IsInsideTree() || field933_B)
		{
			field919_G = 0f;
			return;
		}
		field919_G = 0.6f;
		field934_A = CreateTween();
		field934_A.TweenMethod(Callable.From(delegate(float num)
		{
			field919_G = num;
		}), 0.6f, 0f, 0.2199999988079071).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
	}

	private void Method790_A(HandPose P_0)
	{
		Pose = P_0;
		if (field908_C != null && GodotObject.IsInstanceValid(field908_C))
		{
			field907_b.RemoveChild(field908_C);
			field908_C.QueueFree();
		}
		field908_C = Type128_j.Method1121_A("res://assets/models/bench_tools/" + P_0 switch
		{
			HandPose.Grip => IsLeft ? "hand_l_grip" : (PliersWork ? "hand_r_pliers" : "hand_r_grip"), 
			HandPose.Flat => "hand_l_flat", 
			_ => "hand_r_point", 
		} + ".glb");
		if (field908_C == null)
		{
			field908_C = Method792_B();
		}
		else
		{
			Type165_l.Method1334_a(field908_C);
			Type2207_c.Method18656_A(field908_C);
		}
		field908_C.Name = "Hand";
		field907_b.AddChild(field908_C, forceReadableName: false, InternalMode.Disabled);
		bool flag = (P_0 == HandPose.Flat && !IsLeft) || (P_0 == HandPose.Point && IsLeft);
		field908_C.Scale = new Vector3((!flag) ? 1 : (-1), 1f, 1f);
		Method791_a();
		if (P_0 != HandPose.Grip)
		{
			field898_a = (IsLeft ? (-50f) : 40f);
		}
	}

	private void Method791_a()
	{
		if (field907_b != null)
		{
			field907_b.Position = ((Pose != HandPose.Grip) ? Vector3.Zero : (field913_C + ((field913_C.LengthSquared() > 1E-08f) ? (field913_C.Normalized() * field921_H) : Vector3.Zero)));
		}
	}

	private static Node3D Method792_B()
	{
		Node3D node3D = new Node3D();
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = new Vector3(0.07f, 0.03f, 0.16f)
			},
			Position = new Vector3(0.02f, 0.015f, 0.09f)
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color("#E8B894"),
			Roughness = 0.8f
		};
		node3D.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		return node3D;
	}

	private static Vector3 Method793_A(Node3D P_0, Node3D P_1)
	{
		Vector3 vector = P_0.Position;
		Node3D node3D = P_0.GetParent() as Node3D;
		while (node3D != null && node3D != P_1)
		{
			vector = node3D.Transform * vector;
			node3D = node3D.GetParent() as Node3D;
		}
		return vector;
	}

	public static string Method794_a(string P_0)
	{
		if (P_0 == "multimeter" || P_0 == "osiloskop")
		{
			return "res://assets/models/bench_tools/tool_probe_red.glb";
		}
		Type1093_E type1093_E = Type1082_a.Method10207_C(P_0);
		if (type1093_E != null)
		{
			return type1093_E.Model;
		}
		if (P_0.StartsWith("res://"))
		{
			return P_0;
		}
		return "res://assets/models/bench_tools/" + P_0 + ".glb";
	}

	private float Method795_B(string P_0)
	{
		float num = P_0 switch
		{
			"heatgun" => 56f, 
			"suction" => 30f, 
			"lem" => 30f, 
			"tang" => PliersWork ? field937_K : 14f, 
			_ => 55f, 
		};
		if (!IsLeft)
		{
			return num;
		}
		return 0f - num + 5f;
	}

	private float Method796_b(string P_0)
	{
		if (!(P_0 == "tang") || !PliersWork)
		{
			return 0f;
		}
		return field939_L;
	}

	private float Method797_C(string P_0)
	{
		if (!(P_0 == "tang") || !PliersWork)
		{
			return 0f;
		}
		return field938_k;
	}

	public void Method798_b()
	{
		field898_a = ((Tool != null || ToolId != null) ? Method795_B(ToolId ?? "") : (IsLeft ? (-50f) : 40f));
		field903_D = ((Tool != null) ? Method796_b(ToolId ?? "") : 0f);
		if (PliersWork)
		{
			field899_B = field938_k;
		}
	}

	public void Method799_A(Vector3 P_0, bool P_1 = false)
	{
		FollowMouse = false;
		field933_B = false;
		field911_B = field904_A.ToLocal(P_0);
		if (P_1)
		{
			field909_A = field911_B;
			field910_a = Vector3.Zero;
		}
	}

	public void Method800_a(float P_0 = -1f)
	{
		if (P_0 >= 0f)
		{
			field897_A = P_0;
		}
		FollowMouse = true;
		field933_B = false;
	}

	public void Method801_a(bool P_0 = false)
	{
		FollowMouse = false;
		field933_B = true;
		field911_B = field912_b;
		Method802_A(0f);
		if (Tool == null)
		{
			field898_a = field920_g;
		}
		if (P_0)
		{
			field909_A = field911_B;
			field910_a = Vector3.Zero;
			field914_d = field898_a;
		}
	}

	public void Method802_A(float P_0, float P_1 = 60f)
	{
		field916_e = Mathf.Clamp(P_0, -0.08f, 0.03f);
		field917_F = P_1;
	}

	public void Method803_a(float P_0 = 0.012f, float P_1 = 22f)
	{
		Method802_A(0f - Mathf.Abs(P_0), P_1);
	}

	public void Method804_B(float P_0 = 0.006f, float P_1 = 0.16f)
	{
		if (IsInsideTree())
		{
			Tween tween = CreateTween();
			tween.TweenCallback(Callable.From(delegate
			{
				Method802_A(P_0, 90f);
			}));
			tween.TweenInterval(P_1 * 0.5f);
			tween.TweenCallback(Callable.From(delegate
			{
				Method802_A(0f, 40f);
			}));
		}
	}

	public override void _Process(double P_0)
	{
		if (field904_A == null)
		{
			return;
		}
		float num = (float)Math.Min(P_0, 0.05);
		if (FollowMouse)
		{
			field911_B = field904_A.Method1424_b(field897_A);
		}
		float num2 = Mathf.Max(0.005f, field900_b * (field933_B ? 2.6f : 1f));
		float num3 = 2f / num2;
		float num4 = num3 * num;
		float num5 = 1f / (1f + num4 + 0.48f * num4 * num4 + 0.235f * num4 * num4 * num4);
		Vector3 vector = field909_A - field911_B;
		Vector3 vector2 = (field910_a + num3 * vector) * num;
		field910_a = (field910_a - num3 * vector2) * num5;
		field909_A = field911_B + (vector + vector2) * num5;
		field915_E = Mathf.Lerp(field915_E, field916_e, Type1078_Z.Method10151_A(field917_F, num));
		field914_d = Mathf.Lerp(field914_d, field898_a, Type1078_Z.Method10151_A(10f, num));
		field922_h = Mathf.Lerp(field922_h, field899_B, Type1078_Z.Method10151_A(10f, num));
		field923_I = Mathf.Lerp(field923_I, field903_D, Type1078_Z.Method10151_A(10f, num));
		if (field928_c != Vector3.Zero || field929_D != Vector3.Zero)
		{
			float num6 = num;
			while (num6 > 1E-05f)
			{
				float num7 = Mathf.Min(num6, 0.004166667f);
				num6 -= num7;
				field929_D += ((0f - field931_J) * field928_c - 1.5f * Mathf.Sqrt(field931_J) * field929_D) * num7;
				field928_c += field929_D * num7;
			}
			if (field928_c.LengthSquared() < 1E-10f && field929_D.LengthSquared() < 1E-08f)
			{
				field928_c = (field929_D = Vector3.Zero);
			}
		}
		Vector2 to = new Vector2(Mathf.Clamp(field910_a.Z * 0.9f, -0.16f, 0.16f), Mathf.Clamp((0f - field910_a.X) * 0.9f, -0.16f, 0.16f));
		field932_A = field932_A.Lerp(to, Type1078_Z.Method10151_A(9f, num));
		field918_f += num;
		Method806_B(num);
	}

	private void Method806_B(float P_0)
	{
		float num = field918_f;
		float num2 = 0.00022f * field901_C * (field933_B ? 0.4f : 1f);
		Vector3 vector = new Vector3(Mathf.Sin(num * 7.3f) * 0.6f + Mathf.Sin(num * 12.7f + 1.3f) * 0.4f, Mathf.Sin(num * 5.1f + 0.7f) * 0.5f, Mathf.Sin(num * 6.1f + 2.1f) * 0.6f + Mathf.Sin(num * 10.9f) * 0.4f) * num2;
		Vector3 vector2 = new Vector3(Mathf.Sin(num * 0.9f) * 0.0006f, Mathf.Sin(num * 1.3f + 1f) * 0.0004f, Mathf.Cos(num * 0.7f) * 0.0006f);
		float num3 = Mathf.DegToRad(field914_d);
		Vector3 vector3 = new Vector3(Mathf.Sin(num3), 0.25f, Mathf.Cos(num3)) * (0.07f * field919_G);
		field905_a.Position = field909_A + vector + vector2 + vector3 + field928_c + new Vector3(0f, 0f - field915_E, 0f);
		field905_a.Basis = new Basis(Vector3.Up, num3) * Basis.FromEuler(new Vector3(field932_A.X + Mathf.DegToRad(field922_h), 0f, field932_A.Y), EulerOrder.Yxz);
		if (Mathf.Abs(field923_I) > 0.001f && field913_C.LengthSquared() > 1E-08f)
		{
			field905_a.Basis *= new Basis(field913_C.Normalized(), Mathf.DegToRad(field923_I));
		}
		if (Tool != null)
		{
			Vector3 axis = ((field913_C.LengthSquared() > 1E-08f) ? field913_C.Normalized() : Vector3.Back);
			field906_B.Basis = ((Mathf.Abs(field902_c) > 1E-05f) ? new Basis(axis, field902_c) : Basis.Identity);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(29)
		{
			new MethodInfo(Type89_a.field954_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "left", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "restBench", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "restYaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field955_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolIdOrModel", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "quick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field956_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "work", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field957_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "quick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field958_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "pose", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "quick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field959_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type89_a.field960_D, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tool", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field961_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "drawIn", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "scale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field962_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "quick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field963_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field964_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "degrees", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field965_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "stiffness", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field966_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "pose", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field967_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type89_a.field968_H, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type89_a.field969_h, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "ancestor", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type89_a.field970_I, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolIdOrModel", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field971_i, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field972_J, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field973_j, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field974_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type89_a.field975_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field976_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field977_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field978_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "depth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "speed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field979_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "speed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field980_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "depth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field981_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type89_a.field982_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type89_a.field954_A && P_1.Count == 4)
		{
			Method768_A(VariantUtils.ConvertTo<BenchScene>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field955_a && P_1.Count == 2)
		{
			Method769_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field956_B && P_1.Count == 2)
		{
			Method770_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field957_b && P_1.Count == 1)
		{
			Method771_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field958_C && P_1.Count == 2)
		{
			Method772_A(VariantUtils.ConvertTo<HandPose>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field959_c && P_1.Count == 0)
		{
			Method773_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field960_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method776_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type89_a.field961_d && P_1.Count == 2)
		{
			Method777_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field962_E && P_1.Count == 2)
		{
			Method778_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field963_e && P_1.Count == 1)
		{
			Method783_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field964_F && P_1.Count == 1)
		{
			Method784_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field965_f && P_1.Count == 2)
		{
			Method787_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field966_G && P_1.Count == 1)
		{
			Method790_A(VariantUtils.ConvertTo<HandPose>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field967_g && P_1.Count == 0)
		{
			Method791_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field968_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method792_B());
			return true;
		}
		if (method == Type89_a.field969_h && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method793_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Node3D>(in P_1[1])));
			return true;
		}
		if (method == Type89_a.field970_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method794_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type89_a.field971_i && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method795_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type89_a.field972_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method796_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type89_a.field973_j && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method797_C(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type89_a.field974_K && P_1.Count == 0)
		{
			Method798_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field975_k && P_1.Count == 2)
		{
			Method799_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field976_L && P_1.Count == 1)
		{
			Method800_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field977_l && P_1.Count == 1)
		{
			Method801_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field978_M && P_1.Count == 2)
		{
			Method802_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field979_m && P_1.Count == 2)
		{
			Method803_a(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field980_N && P_1.Count == 2)
		{
			Method804_B(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field981_n && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field982_O && P_1.Count == 1)
		{
			Method806_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method809_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type89_a.field961_d && P_1.Count == 2)
		{
			Method777_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type89_a.field968_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method792_B());
			return true;
		}
		if (method == Type89_a.field969_h && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method793_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Node3D>(in P_1[1])));
			return true;
		}
		if (method == Type89_a.field970_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method794_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type89_a.field954_A)
		{
			return true;
		}
		if (method == Type89_a.field955_a)
		{
			return true;
		}
		if (method == Type89_a.field956_B)
		{
			return true;
		}
		if (method == Type89_a.field957_b)
		{
			return true;
		}
		if (method == Type89_a.field958_C)
		{
			return true;
		}
		if (method == Type89_a.field959_c)
		{
			return true;
		}
		if (method == Type89_a.field960_D)
		{
			return true;
		}
		if (method == Type89_a.field961_d)
		{
			return true;
		}
		if (method == Type89_a.field962_E)
		{
			return true;
		}
		if (method == Type89_a.field963_e)
		{
			return true;
		}
		if (method == Type89_a.field964_F)
		{
			return true;
		}
		if (method == Type89_a.field965_f)
		{
			return true;
		}
		if (method == Type89_a.field966_G)
		{
			return true;
		}
		if (method == Type89_a.field967_g)
		{
			return true;
		}
		if (method == Type89_a.field968_H)
		{
			return true;
		}
		if (method == Type89_a.field969_h)
		{
			return true;
		}
		if (method == Type89_a.field970_I)
		{
			return true;
		}
		if (method == Type89_a.field971_i)
		{
			return true;
		}
		if (method == Type89_a.field972_J)
		{
			return true;
		}
		if (method == Type89_a.field973_j)
		{
			return true;
		}
		if (method == Type89_a.field974_K)
		{
			return true;
		}
		if (method == Type89_a.field975_k)
		{
			return true;
		}
		if (method == Type89_a.field976_L)
		{
			return true;
		}
		if (method == Type89_a.field977_l)
		{
			return true;
		}
		if (method == Type89_a.field978_M)
		{
			return true;
		}
		if (method == Type89_a.field979_m)
		{
			return true;
		}
		if (method == Type89_a.field980_N)
		{
			return true;
		}
		if (method == Type89_a.field981_n)
		{
			return true;
		}
		if (method == Type89_a.field982_O)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type90_B.field983_A)
		{
			IsLeft = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type90_B.field984_a)
		{
			ToolId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type90_B.field985_B)
		{
			Tool = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field986_b)
		{
			Pose = VariantUtils.ConvertTo<HandPose>(in value);
			return true;
		}
		if (name == Type90_B.field987_C)
		{
			FollowMouse = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type90_B.field988_c)
		{
			GripBack = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field994_f)
		{
			PliersWork = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type90_B.field1001_J)
		{
			field897_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1002_j)
		{
			field898_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1003_K)
		{
			field899_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1004_k)
		{
			field900_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1005_L)
		{
			field901_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1006_l)
		{
			field902_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1007_M)
		{
			field903_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1008_m)
		{
			field904_A = VariantUtils.ConvertTo<BenchScene>(in value);
			return true;
		}
		if (name == Type90_B.field1009_N)
		{
			field905_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field1010_n)
		{
			field906_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field1011_O)
		{
			field907_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field1012_o)
		{
			field908_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field1013_P)
		{
			field909_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1014_p)
		{
			field910_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1015_Q)
		{
			field911_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1016_q)
		{
			field912_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1017_R)
		{
			field913_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1018_r)
		{
			field914_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1019_S)
		{
			field915_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1020_s)
		{
			field916_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1021_T)
		{
			field917_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1022_t)
		{
			field918_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1023_U)
		{
			field919_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1024_u)
		{
			field920_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1025_V)
		{
			field921_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1026_v)
		{
			field922_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1027_W)
		{
			field923_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1028_w)
		{
			field924_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field1029_X)
		{
			field925_D = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type90_B.field1030_x)
		{
			field926_A = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type90_B.field1031_Y)
		{
			field927_a = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == Type90_B.field1032_y)
		{
			field928_c = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1033_Z)
		{
			field929_D = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type90_B.field1034_z)
		{
			field930_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1035_aA)
		{
			field931_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type90_B.field1036_aa)
		{
			field932_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type90_B.field1037_aB)
		{
			field933_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type90_B.field1038_ab)
		{
			field934_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type90_B.field983_A)
		{
			from = IsLeft;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type90_B.field984_a)
		{
			value = VariantUtils.CreateFrom<string>(ToolId);
			return true;
		}
		Node3D from2;
		if (name == Type90_B.field985_B)
		{
			from2 = Tool;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type90_B.field986_b)
		{
			value = VariantUtils.CreateFrom<HandPose>(Pose);
			return true;
		}
		if (name == Type90_B.field987_C)
		{
			from = FollowMouse;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from3;
		if (name == Type90_B.field988_c)
		{
			from3 = GripBack;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type90_B.field989_D)
		{
			from3 = Speed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		Vector3 from4;
		if (name == Type90_B.field990_d)
		{
			from4 = Tip;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type90_B.field991_E)
		{
			from4 = Target;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type90_B.field992_e)
		{
			from = Pressing;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type90_B.field993_F)
		{
			from4 = RestPoint;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type90_B.field994_f)
		{
			from = PliersWork;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type90_B.field995_G)
		{
			from = HasJaws;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type90_B.field996_g)
		{
			from3 = JawDeg;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type90_B.field997_H)
		{
			from2 = JawA;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type90_B.field998_h)
		{
			from2 = JawB;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type90_B.field999_I)
		{
			value = VariantUtils.CreateFrom<Basis>(AimBasis);
			return true;
		}
		if (name == Type90_B.field1000_i)
		{
			from4 = KickNow;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type90_B.field1001_J)
		{
			value = VariantUtils.CreateFrom(in field897_A);
			return true;
		}
		if (name == Type90_B.field1002_j)
		{
			value = VariantUtils.CreateFrom(in field898_a);
			return true;
		}
		if (name == Type90_B.field1003_K)
		{
			value = VariantUtils.CreateFrom(in field899_B);
			return true;
		}
		if (name == Type90_B.field1004_k)
		{
			value = VariantUtils.CreateFrom(in field900_b);
			return true;
		}
		if (name == Type90_B.field1005_L)
		{
			value = VariantUtils.CreateFrom(in field901_C);
			return true;
		}
		if (name == Type90_B.field1006_l)
		{
			value = VariantUtils.CreateFrom(in field902_c);
			return true;
		}
		if (name == Type90_B.field1007_M)
		{
			value = VariantUtils.CreateFrom(in field903_D);
			return true;
		}
		if (name == Type90_B.field1008_m)
		{
			value = VariantUtils.CreateFrom(in field904_A);
			return true;
		}
		if (name == Type90_B.field1009_N)
		{
			value = VariantUtils.CreateFrom(in field905_a);
			return true;
		}
		if (name == Type90_B.field1010_n)
		{
			value = VariantUtils.CreateFrom(in field906_B);
			return true;
		}
		if (name == Type90_B.field1011_O)
		{
			value = VariantUtils.CreateFrom(in field907_b);
			return true;
		}
		if (name == Type90_B.field1012_o)
		{
			value = VariantUtils.CreateFrom(in field908_C);
			return true;
		}
		if (name == Type90_B.field1013_P)
		{
			value = VariantUtils.CreateFrom(in field909_A);
			return true;
		}
		if (name == Type90_B.field1014_p)
		{
			value = VariantUtils.CreateFrom(in field910_a);
			return true;
		}
		if (name == Type90_B.field1015_Q)
		{
			value = VariantUtils.CreateFrom(in field911_B);
			return true;
		}
		if (name == Type90_B.field1016_q)
		{
			value = VariantUtils.CreateFrom(in field912_b);
			return true;
		}
		if (name == Type90_B.field1017_R)
		{
			value = VariantUtils.CreateFrom(in field913_C);
			return true;
		}
		if (name == Type90_B.field1018_r)
		{
			value = VariantUtils.CreateFrom(in field914_d);
			return true;
		}
		if (name == Type90_B.field1019_S)
		{
			value = VariantUtils.CreateFrom(in field915_E);
			return true;
		}
		if (name == Type90_B.field1020_s)
		{
			value = VariantUtils.CreateFrom(in field916_e);
			return true;
		}
		if (name == Type90_B.field1021_T)
		{
			value = VariantUtils.CreateFrom(in field917_F);
			return true;
		}
		if (name == Type90_B.field1022_t)
		{
			value = VariantUtils.CreateFrom(in field918_f);
			return true;
		}
		if (name == Type90_B.field1023_U)
		{
			value = VariantUtils.CreateFrom(in field919_G);
			return true;
		}
		if (name == Type90_B.field1024_u)
		{
			value = VariantUtils.CreateFrom(in field920_g);
			return true;
		}
		if (name == Type90_B.field1025_V)
		{
			value = VariantUtils.CreateFrom(in field921_H);
			return true;
		}
		if (name == Type90_B.field1026_v)
		{
			value = VariantUtils.CreateFrom(in field922_h);
			return true;
		}
		if (name == Type90_B.field1027_W)
		{
			value = VariantUtils.CreateFrom(in field923_I);
			return true;
		}
		if (name == Type90_B.field1028_w)
		{
			value = VariantUtils.CreateFrom(in field924_c);
			return true;
		}
		if (name == Type90_B.field1029_X)
		{
			value = VariantUtils.CreateFrom(in field925_D);
			return true;
		}
		if (name == Type90_B.field1030_x)
		{
			value = VariantUtils.CreateFrom(in field926_A);
			return true;
		}
		if (name == Type90_B.field1031_Y)
		{
			value = VariantUtils.CreateFrom(in field927_a);
			return true;
		}
		if (name == Type90_B.field1032_y)
		{
			value = VariantUtils.CreateFrom(in field928_c);
			return true;
		}
		if (name == Type90_B.field1033_Z)
		{
			value = VariantUtils.CreateFrom(in field929_D);
			return true;
		}
		if (name == Type90_B.field1034_z)
		{
			value = VariantUtils.CreateFrom(in field930_i);
			return true;
		}
		if (name == Type90_B.field1035_aA)
		{
			value = VariantUtils.CreateFrom(in field931_J);
			return true;
		}
		if (name == Type90_B.field1036_aa)
		{
			value = VariantUtils.CreateFrom(in field932_A);
			return true;
		}
		if (name == Type90_B.field1037_aB)
		{
			value = VariantUtils.CreateFrom(in field933_B);
			return true;
		}
		if (name == Type90_B.field1038_ab)
		{
			value = VariantUtils.CreateFrom(in field934_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type90_B.field983_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type90_B.field984_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field985_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type90_B.field986_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type90_B.field987_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1001_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1002_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1003_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1004_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1005_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1006_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1007_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field988_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field989_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field990_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field991_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type90_B.field992_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field993_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1008_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1009_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1010_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1011_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1012_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1013_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1014_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1015_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1016_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1017_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1018_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1019_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1020_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1021_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1022_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1023_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1024_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1025_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1026_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1027_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1028_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1029_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type90_B.field1030_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, Type90_B.field1031_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1032_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1033_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1034_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field1035_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type90_B.field1036_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type90_B.field1037_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field1038_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type90_B.field994_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type90_B.field995_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type90_B.field996_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field997_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type90_B.field998_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, Type90_B.field999_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type90_B.field1000_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type90_B.field983_A, Variant.From<bool>(IsLeft));
		P_0.AddProperty(Type90_B.field984_a, Variant.From<string>(ToolId));
		P_0.AddProperty(Type90_B.field985_B, Variant.From<Node3D>(Tool));
		P_0.AddProperty(Type90_B.field986_b, Variant.From<HandPose>(Pose));
		P_0.AddProperty(Type90_B.field987_C, Variant.From<bool>(FollowMouse));
		P_0.AddProperty(Type90_B.field988_c, Variant.From<float>(GripBack));
		P_0.AddProperty(Type90_B.field994_f, Variant.From<bool>(PliersWork));
		P_0.AddProperty(Type90_B.field1001_J, Variant.From(in field897_A));
		P_0.AddProperty(Type90_B.field1002_j, Variant.From(in field898_a));
		P_0.AddProperty(Type90_B.field1003_K, Variant.From(in field899_B));
		P_0.AddProperty(Type90_B.field1004_k, Variant.From(in field900_b));
		P_0.AddProperty(Type90_B.field1005_L, Variant.From(in field901_C));
		P_0.AddProperty(Type90_B.field1006_l, Variant.From(in field902_c));
		P_0.AddProperty(Type90_B.field1007_M, Variant.From(in field903_D));
		P_0.AddProperty(Type90_B.field1008_m, Variant.From(in field904_A));
		P_0.AddProperty(Type90_B.field1009_N, Variant.From(in field905_a));
		P_0.AddProperty(Type90_B.field1010_n, Variant.From(in field906_B));
		P_0.AddProperty(Type90_B.field1011_O, Variant.From(in field907_b));
		P_0.AddProperty(Type90_B.field1012_o, Variant.From(in field908_C));
		P_0.AddProperty(Type90_B.field1013_P, Variant.From(in field909_A));
		P_0.AddProperty(Type90_B.field1014_p, Variant.From(in field910_a));
		P_0.AddProperty(Type90_B.field1015_Q, Variant.From(in field911_B));
		P_0.AddProperty(Type90_B.field1016_q, Variant.From(in field912_b));
		P_0.AddProperty(Type90_B.field1017_R, Variant.From(in field913_C));
		P_0.AddProperty(Type90_B.field1018_r, Variant.From(in field914_d));
		P_0.AddProperty(Type90_B.field1019_S, Variant.From(in field915_E));
		P_0.AddProperty(Type90_B.field1020_s, Variant.From(in field916_e));
		P_0.AddProperty(Type90_B.field1021_T, Variant.From(in field917_F));
		P_0.AddProperty(Type90_B.field1022_t, Variant.From(in field918_f));
		P_0.AddProperty(Type90_B.field1023_U, Variant.From(in field919_G));
		P_0.AddProperty(Type90_B.field1024_u, Variant.From(in field920_g));
		P_0.AddProperty(Type90_B.field1025_V, Variant.From(in field921_H));
		P_0.AddProperty(Type90_B.field1026_v, Variant.From(in field922_h));
		P_0.AddProperty(Type90_B.field1027_W, Variant.From(in field923_I));
		P_0.AddProperty(Type90_B.field1028_w, Variant.From(in field924_c));
		P_0.AddProperty(Type90_B.field1029_X, Variant.From(in field925_D));
		P_0.AddProperty(Type90_B.field1030_x, Variant.From(in field926_A));
		P_0.AddProperty(Type90_B.field1031_Y, Variant.From(in field927_a));
		P_0.AddProperty(Type90_B.field1032_y, Variant.From(in field928_c));
		P_0.AddProperty(Type90_B.field1033_Z, Variant.From(in field929_D));
		P_0.AddProperty(Type90_B.field1034_z, Variant.From(in field930_i));
		P_0.AddProperty(Type90_B.field1035_aA, Variant.From(in field931_J));
		P_0.AddProperty(Type90_B.field1036_aa, Variant.From(in field932_A));
		P_0.AddProperty(Type90_B.field1037_aB, Variant.From(in field933_B));
		P_0.AddProperty(Type90_B.field1038_ab, Variant.From(in field934_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type90_B.field983_A, out var value))
		{
			IsLeft = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type90_B.field984_a, out var value2))
		{
			ToolId = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type90_B.field985_B, out var value3))
		{
			Tool = value3.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field986_b, out var value4))
		{
			Pose = value4.As<HandPose>();
		}
		if (P_0.TryGetProperty(Type90_B.field987_C, out var value5))
		{
			FollowMouse = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type90_B.field988_c, out var value6))
		{
			GripBack = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field994_f, out var value7))
		{
			PliersWork = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type90_B.field1001_J, out var value8))
		{
			field897_A = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1002_j, out var value9))
		{
			field898_a = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1003_K, out var value10))
		{
			field899_B = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1004_k, out var value11))
		{
			field900_b = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1005_L, out var value12))
		{
			field901_C = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1006_l, out var value13))
		{
			field902_c = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1007_M, out var value14))
		{
			field903_D = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1008_m, out var value15))
		{
			field904_A = value15.As<BenchScene>();
		}
		if (P_0.TryGetProperty(Type90_B.field1009_N, out var value16))
		{
			field905_a = value16.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1010_n, out var value17))
		{
			field906_B = value17.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1011_O, out var value18))
		{
			field907_b = value18.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1012_o, out var value19))
		{
			field908_C = value19.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1013_P, out var value20))
		{
			field909_A = value20.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1014_p, out var value21))
		{
			field910_a = value21.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1015_Q, out var value22))
		{
			field911_B = value22.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1016_q, out var value23))
		{
			field912_b = value23.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1017_R, out var value24))
		{
			field913_C = value24.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1018_r, out var value25))
		{
			field914_d = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1019_S, out var value26))
		{
			field915_E = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1020_s, out var value27))
		{
			field916_e = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1021_T, out var value28))
		{
			field917_F = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1022_t, out var value29))
		{
			field918_f = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1023_U, out var value30))
		{
			field919_G = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1024_u, out var value31))
		{
			field920_g = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1025_V, out var value32))
		{
			field921_H = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1026_v, out var value33))
		{
			field922_h = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1027_W, out var value34))
		{
			field923_I = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1028_w, out var value35))
		{
			field924_c = value35.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1029_X, out var value36))
		{
			field925_D = value36.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1030_x, out var value37))
		{
			field926_A = value37.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1031_Y, out var value38))
		{
			field927_a = value38.As<Transform3D>();
		}
		if (P_0.TryGetProperty(Type90_B.field1032_y, out var value39))
		{
			field928_c = value39.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1033_Z, out var value40))
		{
			field929_D = value40.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type90_B.field1034_z, out var value41))
		{
			field930_i = value41.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1035_aA, out var value42))
		{
			field931_J = value42.As<float>();
		}
		if (P_0.TryGetProperty(Type90_B.field1036_aa, out var value43))
		{
			field932_A = value43.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type90_B.field1037_aB, out var value44))
		{
			field933_B = value44.As<bool>();
		}
		if (P_0.TryGetProperty(Type90_B.field1038_ab, out var value45))
		{
			field934_A = value45.As<Tween>();
		}
	}

	[CompilerGenerated]
	private void Method818_C()
	{
		Method773_A();
		Method790_A(IsLeft ? HandPose.Flat : HandPose.Point);
	}

	[CompilerGenerated]
	private void Method819_b(float P_0)
	{
		field919_G = P_0;
	}
}
