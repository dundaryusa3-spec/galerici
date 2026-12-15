using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_b;
using Recovered_d;
using ServisJaya;

namespace Recovered_A;

[ScriptPath("res://src/Actors/CharacterRig.cs")]
public class CharacterRig : Node3D
{
	private struct Type28_A
	{
		public Anim field429_A;

		public float field430_A;

		public float field431_a;

		public float field432_B;

		public bool field433_A;
	}

	public class Type29_a : MethodName
	{
		public static readonly StringName field434_A = "Create";

		public static readonly StringName field435_a = "ToModelSpace";

		public static readonly StringName field436_B = "Bind";

		public static readonly StringName field437_b = "StepLength";

		public static readonly StringName field438_C = "Play";

		public static readonly StringName field439_c = "PlayShot";

		public static readonly StringName field440_D = "StopShot";

		public static readonly StringName field441_d = "Snap";

		public static readonly StringName field442_E = "FindLayer";

		public static readonly StringName field443_e = "AllocLayer";

		public static readonly StringName field444_F = "Advance";

		public static readonly StringName field445_f = "Evaluate";

		public static readonly StringName field446_G = "Joint";

		public static readonly StringName field447_g = "SetAlpha";

		public static readonly StringName field448_H = "SetCarry";

		public static readonly StringName field449_h = "EnsureMagazine";

		public static readonly StringName field450_I = "EnsureCup";

		public static readonly StringName field451_i = "ModelBounds";

		public static readonly StringName field452_J = "BuildFallback";
	}

	public class Type30_B : PropertyName
	{
		public static readonly StringName field453_A = "Seed";

		public static readonly StringName field454_a = "IsFallback";

		public static readonly StringName field455_B = "ModelPath";

		public static readonly StringName field456_b = "CarryWeight";

		public static readonly StringName field457_C = "MoveBlend";

		public static readonly StringName field458_c = "LookWeight";

		public static readonly StringName field459_D = "HeadCenter";

		public static readonly StringName field460_d = "HeadTopOffset";

		public static readonly StringName field461_E = "State";

		public static readonly StringName field462_e = "ShotActive";

		public static readonly StringName field463_F = "Shot";

		public static readonly StringName field464_f = "ShotU";

		public static readonly StringName field465_G = "IsCarrying";

		public static readonly StringName field466_g = "MagazineVisible";

		public static readonly StringName field467_H = "CupVisible";

		public static readonly StringName field468_h = "CupRimWorld";

		public static readonly StringName field469_I = "DrinkFill";

		public static readonly StringName field470_i = "HeadJointWorld";

		public static readonly StringName field471_J = "Time";

		public static readonly StringName field472_j = "WalkPhase";

		public static readonly StringName field473_K = "GaitSpeed";

		public static readonly StringName field474_k = "Moving";

		public static readonly StringName field475_L = "Impatience";

		public static readonly StringName field476_l = "SeatHeight";

		public static readonly StringName field477_M = "WorkHeight";

		public static readonly StringName field478_m = "HasWorkPoint";

		public static readonly StringName field479_N = "WorkPoint";

		public static readonly StringName field480_n = "HasDrinkPoint";

		public static readonly StringName field481_O = "DrinkPoint";

		public static readonly StringName field482_o = "CarryW";

		public static readonly StringName field483_P = "CarryH";

		public static readonly StringName field484_p = "CarryD";

		public static readonly StringName field485_Q = "Stomp";

		public static readonly StringName field486_q = "_joint";

		public static readonly StringName field487_R = "_hipsRestPos";

		public static readonly StringName field488_r = "_restIdentity";

		public static readonly StringName field489_S = "_meshes";

		public static readonly StringName field490_s = "_state";

		public static readonly StringName field491_T = "_shot";

		public static readonly StringName field492_t = "_stateBlend";

		public static readonly StringName field493_U = "_shotBlend";

		public static readonly StringName field494_u = "_shotLeft";

		public static readonly StringName field495_V = "_shotDur";

		public static readonly StringName field496_v = "_shotActive";

		public static readonly StringName field497_W = "_wasMoving";

		public static readonly StringName field498_w = "_dt";

		public static readonly StringName field499_X = "_alpha";

		public static readonly StringName field500_x = "_lookOn";

		public static readonly StringName field501_Y = "_lookPoint";

		public static readonly StringName field502_y = "_lookYaw";

		public static readonly StringName field503_Z = "_lookPitch";

		public static readonly StringName field504_z = "_carryOn";

		public static readonly StringName field505_aA = "_carryPath";

		public static readonly StringName field506_aa = "_device";

		public static readonly StringName field507_aB = "_magazine";

		public static readonly StringName field508_ab = "_cup";

		public static readonly StringName field509_aC = "_cupSocket";

		public static readonly StringName field510_ac = "_cupSocketOff";

		public static readonly StringName field511_aD = "_propPos";

		public static readonly StringName field512_ad = "_propRot";
	}

	public class Type31_b : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type32_C
	{
		public Vector3[] field513_A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type33_c
	{
		public Dictionary<Color, StandardMaterial3D> field514_A;
	}

	public const string field366_A = "res://assets/models/chars/item_magazine_open.glb";

	private static readonly string[] field367_A = new string[16]
	{
		"Hips", "Spine", "Neck", "Head", "ShoulderL", "ElbowL", "HandL", "ShoulderR", "ElbowR", "HandR",
		"LegL", "KneeL", "FootL", "LegR", "KneeR", "FootR"
	};

	public Type45_d field368_A;

	public Type24_C field369_A;

	[CompilerGenerated]
	private int field370_A;

	[CompilerGenerated]
	private bool field371_A;

	[CompilerGenerated]
	private string field372_a;

	public float field373_A;

	public float field374_a;

	public float field375_B;

	public bool field376_a;

	public float field377_b;

	public float field378_C = 0.45f;

	public float field379_c = 0.8f;

	public bool field380_B;

	public Vector3 field381_A;

	public bool field382_b;

	public Vector3 field383_a;

	public float field384_D = 0.3f;

	public float field385_d = 0.2f;

	public float field386_E = 0.2f;

	[CompilerGenerated]
	private float field387_e;

	[CompilerGenerated]
	private float field388_F;

	[CompilerGenerated]
	private float field389_f;

	[CompilerGenerated]
	private Vector3 field390_B;

	[CompilerGenerated]
	private float field391_G = 0.14f;

	public bool field392_C;

	[CompilerGenerated]
	private float field393_g;

	private readonly Node3D[] field394_A = new Node3D[16];

	private readonly Quaternion[] field395_A = new Quaternion[16];

	private Vector3 field396_b;

	private bool field397_c = true;

	private MeshInstance3D[] field398_A = Array.Empty<MeshInstance3D>();

	private readonly List<MeshInstance3D> field399_A = new List<MeshInstance3D>();

	private readonly Type28_A[] field400_A = new Type28_A[6];

	private readonly Type46_E field401_A = new Type46_E();

	private readonly Type46_E field402_a = new Type46_E();

	private Anim field403_A;

	private Anim field404_a;

	private float field405_H = 0.24f;

	private float field406_h = 0.16f;

	private float field407_I;

	private float field408_i;

	private bool field409_D;

	private bool field410_d;

	private float field411_J;

	private float field412_j = 1f;

	private bool field413_E;

	private Vector3 field414_C;

	private float field415_K;

	private float field416_k;

	private bool field417_e;

	private string field418_B;

	private Node3D field419_A;

	private Node3D field420_a;

	private Node3D field421_B;

	private Node3D field422_b;

	private Vector3 field423_c;

	internal Vector3 CardGrip => field422_b.ToGlobal(field423_c);
	internal Vector3 CardTarget;
	internal float CardReach;
	internal Vector3? LookTarget => field413_E ? field414_C : null;

	private const float field424_L = 0.105f;

	private const float field425_l = 0.043f;

	private const float field426_M = 0.031f;

	private Vector3 field427_D;

	private Quaternion field428_A = Quaternion.Identity;

	public int Seed
	{
		[CompilerGenerated]
		get
		{
			return field370_A;
		}
		[CompilerGenerated]
		private set
		{
			field370_A = value;
		}
	}

	public bool IsFallback
	{
		[CompilerGenerated]
		get
		{
			return field371_A;
		}
		[CompilerGenerated]
		private set
		{
			field371_A = value;
		}
	}

	public string ModelPath
	{
		[CompilerGenerated]
		get
		{
			return field372_a;
		}
		[CompilerGenerated]
		private set
		{
			field372_a = value;
		}
	}

	public float CarryWeight
	{
		[CompilerGenerated]
		get
		{
			return field387_e;
		}
		[CompilerGenerated]
		private set
		{
			field387_e = value;
		}
	}

	public float MoveBlend
	{
		[CompilerGenerated]
		get
		{
			return field388_F;
		}
		[CompilerGenerated]
		private set
		{
			field388_F = value;
		}
	}

	public float LookWeight
	{
		[CompilerGenerated]
		get
		{
			return field389_f;
		}
		[CompilerGenerated]
		private set
		{
			field389_f = value;
		}
	}

	public Vector3 HeadCenter
	{
		[CompilerGenerated]
		get
		{
			return field390_B;
		}
		[CompilerGenerated]
		private set
		{
			field390_B = value;
		}
	}

	public float HeadTopOffset
	{
		[CompilerGenerated]
		get
		{
			return field391_G;
		}
		[CompilerGenerated]
		private set
		{
			field391_G = value;
		}
	}

	public Anim State => field403_A;

	public bool ShotActive => field409_D;

	public Anim Shot => field404_a;

	public float ShotU
	{
		get
		{
			if (!field409_D || !(field408_i > 0f))
			{
				return 0f;
			}
			return Mathf.Clamp(1f - field407_I / field408_i, 0f, 1f);
		}
	}

	public bool IsCarrying => field417_e;

	public bool MagazineVisible
	{
		get
		{
			if (field420_a != null)
			{
				return field420_a.Visible;
			}
			return false;
		}
	}

	public bool CupVisible
	{
		get
		{
			if (field421_B != null)
			{
				return field421_B.Visible;
			}
			return false;
		}
	}

	public Vector3 CupRimWorld
	{
		get
		{
			if (field421_B == null)
			{
				return base.GlobalPosition;
			}
			return field421_B.GlobalTransform * new Vector3(0f, 0.0525f, 0f);
		}
	}

	public float DrinkFill
	{
		[CompilerGenerated]
		get
		{
			return field393_g;
		}
		[CompilerGenerated]
		private set
		{
			field393_g = value;
		}
	}

	public Vector3 HeadJointWorld => field394_A[3].GlobalPosition;

	public static CharacterRig Method291_A(string P_0, int P_1)
	{
		CharacterRig characterRig = new CharacterRig
		{
			Name = "Rig",
			Seed = P_1,
			ModelPath = P_0,
			field369_A = Type24_C.Method230_A(P_1)
		};
		Node3D node3D = Type1080_A.Method10167_A(P_0);
		Type2207_c.Method18656_A(node3D);
		if (node3D != null && !characterRig.Method293_A(node3D))
		{
			GD.PushWarning("[Actors] " + P_0 + " does not follow the character rig contract, using the fallback figure");
			node3D.Free();
			node3D = null;
		}
		if (node3D == null)
		{
			node3D = Method311_A(P_1);
			characterRig.IsFallback = true;
			characterRig.Method293_A(node3D);
		}
		characterRig.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		characterRig.field373_A = Type46_E.Method438_A(9, P_1) * 40f;
		for (int i = 0; i < characterRig.field400_A.Length; i++)
		{
			characterRig.field400_A[i] = default(Type28_A);
		}
		characterRig.field400_A[0] = new Type28_A
		{
			field429_A = Anim.Idle,
			field430_A = 1f,
			field433_A = true
		};
		return characterRig;
	}

	private static Transform3D Method292_A(Node3D P_0, Node3D P_1)
	{
		Transform3D transform3D = P_0.Transform;
		for (Node parent = P_0.GetParent(); parent is Node3D node3D; parent = node3D.GetParent())
		{
			transform3D = node3D.Transform * transform3D;
			if (node3D == P_1)
			{
				break;
			}
		}
		return transform3D;
	}

	private bool Method293_A(Node3D P_0)
	{
		Type32_C type32_C = default(Type32_C);
		type32_C.field513_A = new Vector3[16];
		for (int i = 0; i < 16; i++)
		{
			if (!(P_0.FindChild(field367_A[i], recursive: true, owned: false) is Node3D node3D))
			{
				return false;
			}
			field394_A[i] = node3D;
			field395_A[i] = node3D.Quaternion;
			if (!field395_A[i].IsEqualApprox(Quaternion.Identity))
			{
				field397_c = false;
			}
			type32_C.field513_A[i] = Method292_A(node3D, P_0).Origin;
		}
		field396_b = field394_A[0].Position;
		field422_b = P_0.FindChild("AttachR", recursive: true, owned: false) as Node3D;
		field423_c = Vector3.Zero;
		if (field422_b == null)
		{
			field422_b = field394_A[9];
			field423_c = Vector3.Down * 0.08f * Mathf.Max(0.2f, type32_C.field513_A[0].Y) / 0.94f;
		}
		List<MeshInstance3D> list = new List<MeshInstance3D>();
		float num = 0f;
		float num2 = 0f;
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			list.Add(item);
			item.LodBias = 8f;
			Aabb aabb = item.GetAabb();
			if (!(aabb.Size == Vector3.Zero))
			{
				Aabb aabb2 = Method292_A(item, P_0) * aabb;
				num = Mathf.Max(num, aabb2.End.Y);
				if (item.Name.ToString().StartsWith("M_Torso"))
				{
					num2 = Mathf.Max(num2, 0f - aabb2.Position.Z);
				}
			}
		}
		field398_A = list.ToArray();
		float num3 = Mathf.Max(0.2f, Method323_A(Type44_J.Hips, ref type32_C).Y);
		Vector3 to = ((P_0.FindChild("AttachL", recursive: true, owned: false) is Node3D node3D2) ? Method292_A(node3D2, P_0).Origin : (Method323_A(Type44_J.HandL, ref type32_C) + Vector3.Down * 0.08f * num3 / 0.94f));
		field368_A = new Type45_d
		{
			field609_A = num3 / 0.94f,
			field610_A = Method323_A(Type44_J.Hips, ref type32_C),
			field611_a = Method323_A(Type44_J.Spine, ref type32_C) - Method323_A(Type44_J.Hips, ref type32_C),
			field612_B = Method323_A(Type44_J.Neck, ref type32_C) - Method323_A(Type44_J.Spine, ref type32_C),
			field613_b = Method323_A(Type44_J.Head, ref type32_C) - Method323_A(Type44_J.Neck, ref type32_C),
			field614_C = Method323_A(Type44_J.ShoulderL, ref type32_C) - Method323_A(Type44_J.Spine, ref type32_C),
			field615_c = Method323_A(Type44_J.ShoulderR, ref type32_C) - Method323_A(Type44_J.Spine, ref type32_C),
			field616_D = Method323_A(Type44_J.LegL, ref type32_C) - Method323_A(Type44_J.Hips, ref type32_C),
			field617_d = Method323_A(Type44_J.LegR, ref type32_C) - Method323_A(Type44_J.Hips, ref type32_C),
			field618_a = Mathf.Max(0.05f, Method323_A(Type44_J.ShoulderL, ref type32_C).DistanceTo(Method323_A(Type44_J.ElbowL, ref type32_C))),
			field619_B = Mathf.Max(0.05f, Method323_A(Type44_J.ElbowL, ref type32_C).DistanceTo(Method323_A(Type44_J.HandL, ref type32_C))),
			field620_b = Mathf.Max(0.02f, Method323_A(Type44_J.HandL, ref type32_C).DistanceTo(to)),
			field621_C = Mathf.Max(0.05f, Method323_A(Type44_J.LegL, ref type32_C).DistanceTo(Method323_A(Type44_J.KneeL, ref type32_C))),
			field622_c = Mathf.Max(0.05f, Method323_A(Type44_J.KneeL, ref type32_C).DistanceTo(Method323_A(Type44_J.FootL, ref type32_C))),
			field623_D = Mathf.Max(0.01f, Method323_A(Type44_J.FootL, ref type32_C).Y),
			field624_d = ((num > 0.5f) ? num : (Method323_A(Type44_J.Head, ref type32_C).Y + 0.27f * num3 / 0.94f))
		};
		field368_A.field625_E = Mathf.Clamp(num2 - 0.135f * field368_A.field609_A, 0f, 0.2f * field368_A.field609_A);
		HeadCenter = Method323_A(Type44_J.Head, ref type32_C) + new Vector3(0f, 0.13f * field368_A.field609_A, 0f);
		HeadTopOffset = Mathf.Clamp(field368_A.field624_d - HeadCenter.Y, 0.12f * field368_A.field609_A, 0.3f * field368_A.field609_A);
		return true;
	}

	public float Method294_A(float P_0)
	{
		float field609_A = field368_A.field609_A;
		return Mathf.Min(0.27f + 0.23f * P_0 / field609_A, 0.64f) * field609_A * field369_A.field349_B;
	}

	public void Method295_A(Anim P_0, float P_1 = 0.24f)
	{
		field403_A = P_0;
		field405_H = P_1;
	}

	public void Method296_A(Anim P_0, float P_1, float P_2 = 0.16f)
	{
		field404_a = P_0;
		field407_I = (field408_i = P_1);
		field406_h = P_2;
		field409_D = true;
		int num = Method300_A(P_0);
		if (num < 0)
		{
			num = Method301_a(P_0);
		}
		field400_A[num].field431_a = 0f;
		field400_A[num].field432_B = P_1;
	}

	public void Method297_A()
	{
		field409_D = false;
	}

	public void Method298_A(Vector3? P_0)
	{
		field413_E = P_0.HasValue;
		if (P_0.HasValue)
		{
			field414_C = P_0.Value;
		}
	}

	public void Method299_a()
	{
		Anim anim = (field376_a ? Anim.Walk : (field409_D ? field404_a : field403_A));
		int num = Method300_A(anim);
		Type28_A type28_A = ((num >= 0) ? field400_A[num] : new Type28_A
		{
			field429_A = anim
		});
		type28_A.field430_A = 1f;
		type28_A.field433_A = true;
		for (int i = 0; i < field400_A.Length; i++)
		{
			field400_A[i].field433_A = false;
		}
		field400_A[0] = type28_A;
		MoveBlend = ((anim == Anim.Walk) ? 1f : 0f);
		CarryWeight = (field417_e ? 1f : 0f);
	}

	private int Method300_A(Anim P_0)
	{
		for (int i = 0; i < field400_A.Length; i++)
		{
			if (field400_A[i].field433_A && field400_A[i].field429_A == P_0)
			{
				return i;
			}
		}
		return -1;
	}

	private int Method301_a(Anim P_0)
	{
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < field400_A.Length; i++)
		{
			if (!field400_A[i].field433_A)
			{
				num = i;
				break;
			}
			if (field400_A[i].field430_A < num2)
			{
				num2 = field400_A[i].field430_A;
				num = i;
			}
		}
		field400_A[num] = new Type28_A
		{
			field429_A = P_0,
			field430_A = 0f,
			field431_a = 0f,
			field432_B = 0f,
			field433_A = true
		};
		return num;
	}

	public void Method302_A(float P_0, bool P_1)
	{
		field411_J = P_0;
		field373_A += P_0;
		if (field409_D)
		{
			field407_I -= P_0;
			if (field407_I <= 0f)
			{
				field409_D = false;
			}
		}
		Anim anim = (field376_a ? Anim.Walk : (field409_D ? field404_a : field403_A));
		float b = ((field376_a || field410_d) ? 0.2f : (field409_D ? field406_h : field405_H));
		field410_d = field376_a;
		int num = Method300_A(anim);
		if (num < 0)
		{
			num = Method301_a(anim);
		}
		float delta = P_0 / Mathf.Max(0.02f, b);
		MoveBlend = 0f;
		for (int i = 0; i < field400_A.Length; i++)
		{
			ref Type28_A reference = ref field400_A[i];
			if (!reference.field433_A)
			{
				continue;
			}
			float field431_a = reference.field431_a;
			reference.field431_a += P_0;
			reference.field430_A = Mathf.MoveToward(reference.field430_A, (i == num) ? 1f : 0f, delta);
			if (reference.field430_A <= 0f && i != num)
			{
				reference.field433_A = false;
				continue;
			}
			if (reference.field429_A == Anim.Walk)
			{
				MoveBlend = Type46_E.Method432_C(reference.field430_A);
			}
			if (reference.field429_A == Anim.Angry && reference.field432_B > 0f && field431_a < 0.27f * reference.field432_B && reference.field431_a >= 0.27f * reference.field432_B && reference.field430_A > 0.5f)
			{
				field392_C = true;
			}
		}
		CarryWeight = Mathf.MoveToward(CarryWeight, field417_e ? 1f : 0f, P_0 / 0.26f);
		if (P_1)
		{
			Method303_B();
		}
	}

	private void Method303_B()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		for (int i = 0; i < field400_A.Length; i++)
		{
			ref Type28_A reference = ref field400_A[i];
			if (!reference.field433_A)
			{
				continue;
			}
			float num5 = Type46_E.Method432_C(reference.field430_A);
			if (!(num5 <= 0.0005f))
			{
				if (reference.field429_A == Anim.SitRead)
				{
					num2 = num5;
				}
				if (reference.field429_A == Anim.Drink && reference.field432_B > 0f)
				{
					num3 = num5;
					num4 = Mathf.Clamp(reference.field431_a / reference.field432_B, 0f, 1f);
				}
				if (num <= 0f)
				{
					Type25_c.Method232_A(reference.field429_A, this, field401_A, reference.field431_a, reference.field432_B);
					num = num5;
				}
				else
				{
					Type25_c.Method232_A(reference.field429_A, this, field402_a, reference.field431_a, reference.field432_B);
					num += num5;
					field401_A.Method412_A(field402_a, num5 / num);
				}
			}
		}
		if (num <= 0f)
		{
			Type25_c.Method232_A(field403_A, this, field401_A, 0f, 0f);
		}
		bool flag = CarryWeight > 0.02f && field419_A != null;
		if (CarryWeight > 0.001f)
		{
			field402_a.Method408_A(field401_A);
			Type25_c.Method263_a(this, field402_a, out field427_D, out field428_A);
			field401_A.Method413_A(field402_a, Type46_E.Method432_C(CarryWeight), 1010);
		}
		float num6 = Mathf.Sin(field373_A * ((float)Math.PI * 2f) / field369_A.field354_d + (float)Seed);
		field401_A.Method419_A(Type44_J.Spine, Type46_E.Method414_A(0.9f * num6));
		field401_A.Method419_A(Type44_J.Neck, Type46_E.Method414_A(-0.5f * num6));
		float to = 0f;
		if (field413_E && num3 < 0.5f)
		{
			field401_A.Method421_a(in field368_A, out var vector, out var quaternion);
			Vector3 vector2 = vector + quaternion * (field368_A.field612_B + field368_A.field613_b + new Vector3(0f, 0.12f * field368_A.field609_A, 0f));
			Vector3 vector3 = quaternion.Inverse() * (field414_C - vector2);
			float num7 = Mathf.RadToDeg(Mathf.Atan2(vector3.X, vector3.Z));
			float value = Mathf.RadToDeg(Mathf.Atan2(0f - vector3.Y, Mathf.Sqrt(vector3.X * vector3.X + vector3.Z * vector3.Z)));
			if (Mathf.Abs(num7) < 110f)
			{
				to = 1f;
				float weight = Type1078_Z.Method10151_A(7f, field411_J);
				field415_K = Mathf.Lerp(field415_K, Mathf.Clamp(num7, -74f, 74f), weight);
				field416_k = Mathf.Lerp(field416_k, Mathf.Clamp(value, -28f, 40f), weight);
			}
		}
		LookWeight = Mathf.MoveToward(LookWeight, to, field411_J * 3.2f);
		if (LookWeight > 0.001f)
		{
			float num8 = Type46_E.Method432_C(LookWeight);
			int num9 = 2;
			int num10 = 3;
			field401_A.field628_A[num9] = Type46_E.Method411_A(field401_A.field628_A[num9], Quaternion.Identity, num8 * 0.7f) * Type46_E.Method417_A(field416_k * 0.4f * num8, field415_K * 0.45f * num8, 0f);
			field401_A.field628_A[num10] = Type46_E.Method411_A(field401_A.field628_A[num10], Quaternion.Identity, num8 * 0.7f) * Type46_E.Method417_A(field416_k * 0.6f * num8, field415_K * 0.55f * num8, 0f);
		}
		// Apply the payment reach to the right arm after the ordinary pose blends.
		if (CardReach > 0f)
			field401_A.Method426_A(in field368_A, -1, CardTarget, new Vector3(-0.85f, -0.63f, -0.32f), CardReach);
		field401_A.Method409_a();
		field401_A.Method422_B(in field368_A, out var vector4, out var quaternion2);
		HeadCenter = vector4 + quaternion2 * new Vector3(0f, 0.13f * field368_A.field609_A, 0.012f * field368_A.field609_A);
		if (field397_c)
		{
			for (int j = 0; j < 16; j++)
			{
				field394_A[j].Quaternion = field401_A.field628_A[j];
			}
		}
		else
		{
			for (int k = 0; k < 16; k++)
			{
				field394_A[k].Quaternion = field395_A[k] * field401_A.field628_A[k];
			}
		}
		field394_A[0].Position = field396_b + field401_A.field629_A;
		if (field419_A != null)
		{
			if (flag)
			{
				float num11 = 0.55f + 0.45f * Type46_E.Method432_C(CarryWeight);
				field419_A.Visible = true;
				field419_A.Position = field427_D;
				field419_A.Quaternion = field428_A;
				field419_A.Scale = new Vector3(num11, num11, num11);
			}
			else if (field419_A.Visible)
			{
				field419_A.Visible = false;
			}
		}
		if (num2 > 0.35f)
		{
			Method308_b();
			if (field420_a != null)
			{
				Type25_c.Method249_A(this, field401_A, out var position, out var quaternion3);
				float num12 = Type46_E.Method432_C((num2 - 0.35f) / 0.5f);
				field420_a.Visible = true;
				field420_a.Position = position;
				field420_a.Quaternion = quaternion3;
				field420_a.Scale = new Vector3(num12, num12, num12) * field368_A.field609_A;
			}
		}
		else if (field420_a != null && field420_a.Visible)
		{
			field420_a.Visible = false;
		}
		float num13 = 0f;
		float num14 = 0f;
		if (num3 > 0.3f)
		{
			Type25_c.Method257_A(num4, out num14, out var _, out num13);
		}
		num13 *= Type46_E.Method432_C((num3 - 0.3f) / 0.4f);
		DrinkFill = num14 * Type46_E.Method432_C((num3 - 0.3f) / 0.4f);
		if (num13 > 0.02f)
		{
			Method309_C();
			float field609_A = field368_A.field609_A;
			Quaternion quaternion4 = Type46_E.Method414_A(0f - Type25_c.Method259_A(num4));
			Vector3 vector5 = ToLocal(field422_b.GlobalTransform * field423_c);
			field421_B.Visible = true;
			field421_B.Quaternion = quaternion4;
			field421_B.Position = vector5 + new Vector3(0f, 0.012f * field609_A, 0.012f * field609_A) + quaternion4 * new Vector3(0f, 0.0336f * field609_A, 0f);
			field421_B.Scale = Vector3.One * (field609_A * (0.4f + 0.6f * Type46_E.Method432_C(num13)));
		}
		else if (field421_B != null && field421_B.Visible)
		{
			field421_B.Visible = false;
		}
	}

	public Node3D Method305_A(Type44_J P_0)
	{
		return field394_A[(int)P_0];
	}

	public void Method306_a(float P_0)
	{
		P_0 = Mathf.Clamp(P_0, 0f, 1f);
		if (Mathf.IsEqualApprox(P_0, field412_j))
		{
			return;
		}
		field412_j = P_0;
		float transparency = 1f - P_0;
		MeshInstance3D[] array = field398_A;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Transparency = transparency;
		}
		foreach (MeshInstance3D item in field399_A)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				item.Transparency = transparency;
			}
		}
	}

	public void Method307_A(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			field417_e = false;
			return;
		}
		field417_e = true;
		if (field419_A != null && field418_B == P_0)
		{
			return;
		}
		if (field419_A != null)
		{
			foreach (MeshInstance3D item in field419_A.Method10164_A<MeshInstance3D>())
			{
				field399_A.Remove(item);
			}
			field419_A.QueueFree();
			field419_A = null;
		}
		field418_B = P_0;
		Node3D node3D = Type1080_A.Method10167_A(P_0);
		Aabb aabb;
		if (node3D == null)
		{
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.32f, 0.22f, 0.22f)
				},
				Position = new Vector3(0f, 0.11f, 0f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#B58A5A"),
				Roughness = 0.9f
			};
			node3D = new Node3D
			{
				Name = "Parcel"
			};
			node3D.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			aabb = new Aabb(new Vector3(-0.16f, 0f, -0.11f), new Vector3(0.32f, 0.22f, 0.22f));
		}
		else
		{
			Type2207_c.Method18656_A(node3D);
			aabb = Method310_a(node3D);
		}
		float num = Mathf.Max(aabb.Size.X, Mathf.Max(aabb.Size.Y, aabb.Size.Z));
		float num2 = ((num < 0.2f && num > 0.01f) ? Mathf.Min(1.35f, 0.21f / num) : 1f);
		field419_A = new Node3D
		{
			Name = "Carried",
			Visible = false
		};
		node3D.Scale *= num2;
		node3D.Position = -new Vector3(aabb.GetCenter().X, aabb.Position.Y, aabb.GetCenter().Z) * num2;
		field419_A.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		AddChild(field419_A, forceReadableName: false, InternalMode.Disabled);
		field384_D = Mathf.Clamp(aabb.Size.X * num2, 0.05f, 0.75f);
		field385_d = Mathf.Clamp(aabb.Size.Y * num2, 0.02f, 0.75f);
		field386_E = Mathf.Clamp(aabb.Size.Z * num2, 0.02f, 0.6f);
		foreach (MeshInstance3D item2 in node3D.Method10164_A<MeshInstance3D>())
		{
			item2.LodBias = 8f;
			item2.Transparency = 1f - field412_j;
			field399_A.Add(item2);
		}
	}

	private void Method308_b()
	{
		if (field420_a != null)
		{
			return;
		}
		Node3D node3D = Type1080_A.Method10167_A("res://assets/models/chars/item_magazine_open.glb");
		if (node3D == null)
		{
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.29f, 0.012f, 0.22f)
				},
				Position = new Vector3(0f, 0.006f, -0.11f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#EFE9DA"),
				Roughness = 0.9f
			};
			node3D = new Node3D();
			node3D.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		}
		field420_a = new Node3D
		{
			Name = "Magazine",
			Visible = false
		};
		field420_a.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		AddChild(field420_a, forceReadableName: false, InternalMode.Disabled);
		foreach (MeshInstance3D item in node3D.Method10164_A<MeshInstance3D>())
		{
			item.LodBias = 8f;
			item.Transparency = 1f - field412_j;
			field399_A.Add(item);
		}
	}

	private void Method309_C()
	{
		if (field421_B != null)
		{
			return;
		}
		field421_B = new Node3D
		{
			Name = "Cup",
			Visible = false
		};
		MeshInstance3D node = new MeshInstance3D
		{
			Name = "CupBody",
			Mesh = new CylinderMesh
			{
				TopRadius = 0.043f,
				BottomRadius = 0.031f,
				Height = 0.105f,
				RadialSegments = 10,
				Rings = 1
			},
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#F4F1E8"),
				Roughness = 0.55f
			}
		};
		MeshInstance3D node2 = new MeshInstance3D
		{
			Name = "CupWater",
			Mesh = new CylinderMesh
			{
				TopRadius = 0.036980003f,
				BottomRadius = 0.036980003f,
				Height = 0.004f,
				RadialSegments = 10,
				Rings = 1
			},
			Position = new Vector3(0f, 0.053499997f, 0f),
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#7FC8E8"),
				Roughness = 0.2f
			}
		};
		field421_B.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		field421_B.AddChild(node2, forceReadableName: false, InternalMode.Disabled);
		AddChild(field421_B, forceReadableName: false, InternalMode.Disabled);
		foreach (MeshInstance3D item in field421_B.Method10164_A<MeshInstance3D>())
		{
			item.LodBias = 8f;
			item.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
			item.Transparency = 1f - field412_j;
			field399_A.Add(item);
		}
	}

	public static Aabb Method310_a(Node3D P_0)
	{
		bool flag = false;
		Aabb result = default(Aabb);
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			Aabb aabb = item.GetAabb();
			if (!(aabb.Size == Vector3.Zero))
			{
				Aabb aabb2 = Method292_A(item, P_0) * aabb;
				result = (flag ? result.Merge(aabb2) : aabb2);
				flag = true;
			}
		}
		if (P_0 is MeshInstance3D meshInstance3D)
		{
			Aabb aabb3 = meshInstance3D.GetAabb();
			if (aabb3.Size != Vector3.Zero)
			{
				result = (flag ? result.Merge(aabb3) : aabb3);
				flag = true;
			}
		}
		if (!flag)
		{
			return new Aabb(new Vector3(-0.15f, 0f, -0.1f), new Vector3(0.3f, 0.2f, 0.2f));
		}
		return result;
	}

	private static Node3D Method311_A(int P_0)
	{
		Color[] array = new Color[5]
		{
			new Color("#C9A24B"),
			new Color("#7C8FA6"),
			new Color("#8C6B4F"),
			new Color("#6F8F6A"),
			new Color("#B0706A")
		};
		Color color = array[Math.Abs(P_0) % array.Length];
		Color color2 = new Color("#4E5A70");
		Color color3 = new Color("#C89273");
		Color color4 = new Color("#4B3427");
		Color color5 = new Color("#3B2A21");
		Type33_c type33_c = default(Type33_c);
		type33_c.field514_A = new Dictionary<Color, StandardMaterial3D>();
		Node3D node3D = new Node3D
		{
			Name = "char_fallback"
		};
		Vector3 vector = new Vector3(0f, 0.94f, 0f);
		Vector3 vector2 = new Vector3(0f, 1.03f, 0f);
		Vector3 vector3 = new Vector3(0f, 1.46f, 0f);
		Vector3 vector4 = new Vector3(0f, 1.5f, 0f);
		Node3D node3D2 = Method325_A(node3D, "Hips", vector, Vector3.Zero);
		Method327_A(node3D2, new Vector3(0.34f, 0.16f, 0.2f), color2, new Vector3(0f, -0.01f, 0f), ref type33_c);
		Node3D node3D3 = Method325_A(node3D2, "Spine", vector2, vector);
		Method326_A(node3D3, 0.165f, 0.5f, color, new Vector3(0f, 0.22f, 0f), ref type33_c);
		Node3D node3D4 = Method325_A(Method325_A(node3D3, "Neck", vector3, vector2), "Head", vector4, vector3);
		MeshInstance3D node = new MeshInstance3D
		{
			Mesh = new SphereMesh
			{
				Radius = 0.125f,
				Height = 0.27f,
				RadialSegments = 10,
				Rings = 5
			},
			Position = new Vector3(0f, 0.135f, 0f),
			MaterialOverride = Method324_A(color3, ref type33_c),
			Name = "M_Head"
		};
		node3D4.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		MeshInstance3D node2 = new MeshInstance3D
		{
			Mesh = new SphereMesh
			{
				Radius = 0.129f,
				Height = 0.205f,
				RadialSegments = 10,
				Rings = 5
			},
			Position = new Vector3(0f, 0.186f, -0.036f),
			MaterialOverride = Method324_A(color5, ref type33_c),
			Name = "M_Hair"
		};
		node3D4.AddChild(node2, forceReadableName: false, InternalMode.Disabled);
		Method327_A(node3D4, new Vector3(0.03f, 0.04f, 0.03f), color3.Darkened(0.12f), new Vector3(0f, 0.12f, 0.125f), ref type33_c);
		for (int num = 1; num >= -1; num -= 2)
		{
			string text = ((num > 0) ? "L" : "R");
			Vector3 vector5 = new Vector3((float)num * 0.205f, 1.4f, 0f);
			Vector3 vector6 = new Vector3((float)num * 0.215f, 1.13f, 0f);
			Vector3 vector7 = new Vector3((float)num * 0.215f, 0.88f, 0f);
			Node3D node3D5 = Method325_A(node3D3, "Shoulder" + text, vector5, vector2);
			Method326_A(node3D5, 0.052f, 0.31f, color, new Vector3((float)num * 0.005f, -0.135f, 0f), ref type33_c);
			Node3D node3D6 = Method325_A(node3D5, "Elbow" + text, vector6, vector5);
			Method326_A(node3D6, 0.045f, 0.29f, color3, new Vector3(0f, -0.125f, 0f), ref type33_c);
			Node3D node3D7 = Method325_A(node3D6, "Hand" + text, vector7, vector6);
			Method327_A(node3D7, new Vector3(0.04f, 0.11f, 0.075f), color3, new Vector3(0f, -0.055f, 0f), ref type33_c);
			Method325_A(node3D7, "Attach" + text, new Vector3((float)num * 0.215f, 0.8f, 0.02f), vector7);
			Vector3 vector8 = new Vector3((float)num * 0.09f, 0.9f, 0f);
			Vector3 vector9 = new Vector3((float)num * 0.09f, 0.5f, 0f);
			Vector3 vector10 = new Vector3((float)num * 0.09f, 0.08f, 0f);
			Node3D node3D8 = Method325_A(node3D2, "Leg" + text, vector8, vector);
			Method326_A(node3D8, 0.078f, 0.46f, color2, new Vector3(0f, -0.2f, 0f), ref type33_c);
			Node3D node3D9 = Method325_A(node3D8, "Knee" + text, vector9, vector8);
			Method326_A(node3D9, 0.066f, 0.46f, color2, new Vector3(0f, -0.21f, 0f), ref type33_c);
			Method327_A(Method325_A(node3D9, "Foot" + text, vector10, vector9), new Vector3(0.095f, 0.075f, 0.25f), color4, new Vector3(0f, -0.042f, 0.055f), ref type33_c);
		}
		return node3D;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(19)
		{
			new MethodInfo(Type29_a.field434_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "modelPath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field435_a, new PropertyInfo(Variant.Type.Transform3D, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "n", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "model", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type29_a.field436_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "model", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type29_a.field437_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "speed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field438_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field439_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field440_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type29_a.field441_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type29_a.field442_E, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field443_e, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field444_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field445_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type29_a.field446_G, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "j", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field447_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field448_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "modelPath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type29_a.field449_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type29_a.field450_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type29_a.field451_i, new PropertyInfo(Variant.Type.Aabb, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "model", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type29_a.field452_J, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type29_a.field434_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<CharacterRig>(Method291_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type29_a.field435_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Transform3D>(Method292_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Node3D>(in P_1[1])));
			return true;
		}
		if (method == Type29_a.field436_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method293_A(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field437_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method294_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field438_C && P_1.Count == 2)
		{
			Method295_A(VariantUtils.ConvertTo<Anim>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field439_c && P_1.Count == 3)
		{
			Method296_A(VariantUtils.ConvertTo<Anim>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field440_D && P_1.Count == 0)
		{
			Method297_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field441_d && P_1.Count == 0)
		{
			Method299_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field442_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method300_A(VariantUtils.ConvertTo<Anim>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field443_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method301_a(VariantUtils.ConvertTo<Anim>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field444_F && P_1.Count == 2)
		{
			Method302_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field445_f && P_1.Count == 0)
		{
			Method303_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field446_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method305_A(VariantUtils.ConvertTo<Type44_J>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field447_g && P_1.Count == 1)
		{
			Method306_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field448_H && P_1.Count == 1)
		{
			Method307_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field449_h && P_1.Count == 0)
		{
			Method308_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field450_I && P_1.Count == 0)
		{
			Method309_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type29_a.field451_i && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method310_a(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field452_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method311_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method314_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type29_a.field434_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<CharacterRig>(Method291_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type29_a.field435_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Transform3D>(Method292_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Node3D>(in P_1[1])));
			return true;
		}
		if (method == Type29_a.field451_i && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method310_a(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type29_a.field452_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method311_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type29_a.field434_A)
		{
			return true;
		}
		if (method == Type29_a.field435_a)
		{
			return true;
		}
		if (method == Type29_a.field436_B)
		{
			return true;
		}
		if (method == Type29_a.field437_b)
		{
			return true;
		}
		if (method == Type29_a.field438_C)
		{
			return true;
		}
		if (method == Type29_a.field439_c)
		{
			return true;
		}
		if (method == Type29_a.field440_D)
		{
			return true;
		}
		if (method == Type29_a.field441_d)
		{
			return true;
		}
		if (method == Type29_a.field442_E)
		{
			return true;
		}
		if (method == Type29_a.field443_e)
		{
			return true;
		}
		if (method == Type29_a.field444_F)
		{
			return true;
		}
		if (method == Type29_a.field445_f)
		{
			return true;
		}
		if (method == Type29_a.field446_G)
		{
			return true;
		}
		if (method == Type29_a.field447_g)
		{
			return true;
		}
		if (method == Type29_a.field448_H)
		{
			return true;
		}
		if (method == Type29_a.field449_h)
		{
			return true;
		}
		if (method == Type29_a.field450_I)
		{
			return true;
		}
		if (method == Type29_a.field451_i)
		{
			return true;
		}
		if (method == Type29_a.field452_J)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type30_B.field453_A)
		{
			Seed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type30_B.field454_a)
		{
			IsFallback = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field455_B)
		{
			ModelPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type30_B.field456_b)
		{
			CarryWeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field457_C)
		{
			MoveBlend = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field458_c)
		{
			LookWeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field459_D)
		{
			HeadCenter = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field460_d)
		{
			HeadTopOffset = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field469_I)
		{
			DrinkFill = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field471_J)
		{
			field373_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field472_j)
		{
			field374_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field473_K)
		{
			field375_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field474_k)
		{
			field376_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field475_L)
		{
			field377_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field476_l)
		{
			field378_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field477_M)
		{
			field379_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field478_m)
		{
			field380_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field479_N)
		{
			field381_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field480_n)
		{
			field382_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field481_O)
		{
			field383_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field482_o)
		{
			field384_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field483_P)
		{
			field385_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field484_p)
		{
			field386_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field485_Q)
		{
			field392_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field487_R)
		{
			field396_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field488_r)
		{
			field397_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field489_S)
		{
			field398_A = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type30_B.field490_s)
		{
			field403_A = VariantUtils.ConvertTo<Anim>(in value);
			return true;
		}
		if (name == Type30_B.field491_T)
		{
			field404_a = VariantUtils.ConvertTo<Anim>(in value);
			return true;
		}
		if (name == Type30_B.field492_t)
		{
			field405_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field493_U)
		{
			field406_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field494_u)
		{
			field407_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field495_V)
		{
			field408_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field496_v)
		{
			field409_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field497_W)
		{
			field410_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field498_w)
		{
			field411_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field499_X)
		{
			field412_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field500_x)
		{
			field413_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field501_Y)
		{
			field414_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field502_y)
		{
			field415_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field503_Z)
		{
			field416_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type30_B.field504_z)
		{
			field417_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type30_B.field505_aA)
		{
			field418_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type30_B.field506_aa)
		{
			field419_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type30_B.field507_aB)
		{
			field420_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type30_B.field508_ab)
		{
			field421_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type30_B.field509_aC)
		{
			field422_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type30_B.field510_ac)
		{
			field423_c = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field511_aD)
		{
			field427_D = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type30_B.field512_ad)
		{
			field428_A = VariantUtils.ConvertTo<Quaternion>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type30_B.field453_A)
		{
			value = VariantUtils.CreateFrom<int>(Seed);
			return true;
		}
		bool from;
		if (name == Type30_B.field454_a)
		{
			from = IsFallback;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type30_B.field455_B)
		{
			value = VariantUtils.CreateFrom<string>(ModelPath);
			return true;
		}
		float from2;
		if (name == Type30_B.field456_b)
		{
			from2 = CarryWeight;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type30_B.field457_C)
		{
			from2 = MoveBlend;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type30_B.field458_c)
		{
			from2 = LookWeight;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Vector3 from3;
		if (name == Type30_B.field459_D)
		{
			from3 = HeadCenter;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type30_B.field460_d)
		{
			from2 = HeadTopOffset;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Anim from4;
		if (name == Type30_B.field461_E)
		{
			from4 = State;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type30_B.field462_e)
		{
			from = ShotActive;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type30_B.field463_F)
		{
			from4 = Shot;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type30_B.field464_f)
		{
			from2 = ShotU;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type30_B.field465_G)
		{
			from = IsCarrying;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type30_B.field466_g)
		{
			from = MagazineVisible;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type30_B.field467_H)
		{
			from = CupVisible;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type30_B.field468_h)
		{
			from3 = CupRimWorld;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type30_B.field469_I)
		{
			from2 = DrinkFill;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type30_B.field470_i)
		{
			from3 = HeadJointWorld;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type30_B.field471_J)
		{
			value = VariantUtils.CreateFrom(in field373_A);
			return true;
		}
		if (name == Type30_B.field472_j)
		{
			value = VariantUtils.CreateFrom(in field374_a);
			return true;
		}
		if (name == Type30_B.field473_K)
		{
			value = VariantUtils.CreateFrom(in field375_B);
			return true;
		}
		if (name == Type30_B.field474_k)
		{
			value = VariantUtils.CreateFrom(in field376_a);
			return true;
		}
		if (name == Type30_B.field475_L)
		{
			value = VariantUtils.CreateFrom(in field377_b);
			return true;
		}
		if (name == Type30_B.field476_l)
		{
			value = VariantUtils.CreateFrom(in field378_C);
			return true;
		}
		if (name == Type30_B.field477_M)
		{
			value = VariantUtils.CreateFrom(in field379_c);
			return true;
		}
		if (name == Type30_B.field478_m)
		{
			value = VariantUtils.CreateFrom(in field380_B);
			return true;
		}
		if (name == Type30_B.field479_N)
		{
			value = VariantUtils.CreateFrom(in field381_A);
			return true;
		}
		if (name == Type30_B.field480_n)
		{
			value = VariantUtils.CreateFrom(in field382_b);
			return true;
		}
		if (name == Type30_B.field481_O)
		{
			value = VariantUtils.CreateFrom(in field383_a);
			return true;
		}
		if (name == Type30_B.field482_o)
		{
			value = VariantUtils.CreateFrom(in field384_D);
			return true;
		}
		if (name == Type30_B.field483_P)
		{
			value = VariantUtils.CreateFrom(in field385_d);
			return true;
		}
		if (name == Type30_B.field484_p)
		{
			value = VariantUtils.CreateFrom(in field386_E);
			return true;
		}
		if (name == Type30_B.field485_Q)
		{
			value = VariantUtils.CreateFrom(in field392_C);
			return true;
		}
		if (name == Type30_B.field486_q)
		{
			GodotObject[] array = field394_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type30_B.field487_R)
		{
			value = VariantUtils.CreateFrom(in field396_b);
			return true;
		}
		if (name == Type30_B.field488_r)
		{
			value = VariantUtils.CreateFrom(in field397_c);
			return true;
		}
		if (name == Type30_B.field489_S)
		{
			GodotObject[] array = field398_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type30_B.field490_s)
		{
			value = VariantUtils.CreateFrom(in field403_A);
			return true;
		}
		if (name == Type30_B.field491_T)
		{
			value = VariantUtils.CreateFrom(in field404_a);
			return true;
		}
		if (name == Type30_B.field492_t)
		{
			value = VariantUtils.CreateFrom(in field405_H);
			return true;
		}
		if (name == Type30_B.field493_U)
		{
			value = VariantUtils.CreateFrom(in field406_h);
			return true;
		}
		if (name == Type30_B.field494_u)
		{
			value = VariantUtils.CreateFrom(in field407_I);
			return true;
		}
		if (name == Type30_B.field495_V)
		{
			value = VariantUtils.CreateFrom(in field408_i);
			return true;
		}
		if (name == Type30_B.field496_v)
		{
			value = VariantUtils.CreateFrom(in field409_D);
			return true;
		}
		if (name == Type30_B.field497_W)
		{
			value = VariantUtils.CreateFrom(in field410_d);
			return true;
		}
		if (name == Type30_B.field498_w)
		{
			value = VariantUtils.CreateFrom(in field411_J);
			return true;
		}
		if (name == Type30_B.field499_X)
		{
			value = VariantUtils.CreateFrom(in field412_j);
			return true;
		}
		if (name == Type30_B.field500_x)
		{
			value = VariantUtils.CreateFrom(in field413_E);
			return true;
		}
		if (name == Type30_B.field501_Y)
		{
			value = VariantUtils.CreateFrom(in field414_C);
			return true;
		}
		if (name == Type30_B.field502_y)
		{
			value = VariantUtils.CreateFrom(in field415_K);
			return true;
		}
		if (name == Type30_B.field503_Z)
		{
			value = VariantUtils.CreateFrom(in field416_k);
			return true;
		}
		if (name == Type30_B.field504_z)
		{
			value = VariantUtils.CreateFrom(in field417_e);
			return true;
		}
		if (name == Type30_B.field505_aA)
		{
			value = VariantUtils.CreateFrom(in field418_B);
			return true;
		}
		if (name == Type30_B.field506_aa)
		{
			value = VariantUtils.CreateFrom(in field419_A);
			return true;
		}
		if (name == Type30_B.field507_aB)
		{
			value = VariantUtils.CreateFrom(in field420_a);
			return true;
		}
		if (name == Type30_B.field508_ab)
		{
			value = VariantUtils.CreateFrom(in field421_B);
			return true;
		}
		if (name == Type30_B.field509_aC)
		{
			value = VariantUtils.CreateFrom(in field422_b);
			return true;
		}
		if (name == Type30_B.field510_ac)
		{
			value = VariantUtils.CreateFrom(in field423_c);
			return true;
		}
		if (name == Type30_B.field511_aD)
		{
			value = VariantUtils.CreateFrom(in field427_D);
			return true;
		}
		if (name == Type30_B.field512_ad)
		{
			value = VariantUtils.CreateFrom(in field428_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type30_B.field453_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field454_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type30_B.field455_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field471_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field472_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field473_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field474_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field475_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field476_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field477_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field478_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field479_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field480_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field481_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field482_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field483_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field484_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field456_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field457_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field458_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field459_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field460_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field485_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type30_B.field461_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field462_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type30_B.field463_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field464_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field465_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field466_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field467_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field468_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field469_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type30_B.field486_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field487_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field488_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type30_B.field489_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type30_B.field490_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type30_B.field491_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field492_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field493_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field494_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field495_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field496_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field497_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field498_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field499_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field500_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field501_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field502_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type30_B.field503_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type30_B.field504_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type30_B.field505_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type30_B.field506_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type30_B.field507_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type30_B.field508_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type30_B.field509_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field510_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field511_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Quaternion, Type30_B.field512_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type30_B.field470_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type30_B.field453_A, Variant.From<int>(Seed));
		P_0.AddProperty(Type30_B.field454_a, Variant.From<bool>(IsFallback));
		P_0.AddProperty(Type30_B.field455_B, Variant.From<string>(ModelPath));
		P_0.AddProperty(Type30_B.field456_b, Variant.From<float>(CarryWeight));
		P_0.AddProperty(Type30_B.field457_C, Variant.From<float>(MoveBlend));
		P_0.AddProperty(Type30_B.field458_c, Variant.From<float>(LookWeight));
		P_0.AddProperty(Type30_B.field459_D, Variant.From<Vector3>(HeadCenter));
		P_0.AddProperty(Type30_B.field460_d, Variant.From<float>(HeadTopOffset));
		P_0.AddProperty(Type30_B.field469_I, Variant.From<float>(DrinkFill));
		P_0.AddProperty(Type30_B.field471_J, Variant.From(in field373_A));
		P_0.AddProperty(Type30_B.field472_j, Variant.From(in field374_a));
		P_0.AddProperty(Type30_B.field473_K, Variant.From(in field375_B));
		P_0.AddProperty(Type30_B.field474_k, Variant.From(in field376_a));
		P_0.AddProperty(Type30_B.field475_L, Variant.From(in field377_b));
		P_0.AddProperty(Type30_B.field476_l, Variant.From(in field378_C));
		P_0.AddProperty(Type30_B.field477_M, Variant.From(in field379_c));
		P_0.AddProperty(Type30_B.field478_m, Variant.From(in field380_B));
		P_0.AddProperty(Type30_B.field479_N, Variant.From(in field381_A));
		P_0.AddProperty(Type30_B.field480_n, Variant.From(in field382_b));
		P_0.AddProperty(Type30_B.field481_O, Variant.From(in field383_a));
		P_0.AddProperty(Type30_B.field482_o, Variant.From(in field384_D));
		P_0.AddProperty(Type30_B.field483_P, Variant.From(in field385_d));
		P_0.AddProperty(Type30_B.field484_p, Variant.From(in field386_E));
		P_0.AddProperty(Type30_B.field485_Q, Variant.From(in field392_C));
		P_0.AddProperty(Type30_B.field487_R, Variant.From(in field396_b));
		P_0.AddProperty(Type30_B.field488_r, Variant.From(in field397_c));
		StringName field489_S = Type30_B.field489_S;
		GodotObject[] array = field398_A;
		P_0.AddProperty(field489_S, Variant.CreateFrom(array));
		P_0.AddProperty(Type30_B.field490_s, Variant.From(in field403_A));
		P_0.AddProperty(Type30_B.field491_T, Variant.From(in field404_a));
		P_0.AddProperty(Type30_B.field492_t, Variant.From(in field405_H));
		P_0.AddProperty(Type30_B.field493_U, Variant.From(in field406_h));
		P_0.AddProperty(Type30_B.field494_u, Variant.From(in field407_I));
		P_0.AddProperty(Type30_B.field495_V, Variant.From(in field408_i));
		P_0.AddProperty(Type30_B.field496_v, Variant.From(in field409_D));
		P_0.AddProperty(Type30_B.field497_W, Variant.From(in field410_d));
		P_0.AddProperty(Type30_B.field498_w, Variant.From(in field411_J));
		P_0.AddProperty(Type30_B.field499_X, Variant.From(in field412_j));
		P_0.AddProperty(Type30_B.field500_x, Variant.From(in field413_E));
		P_0.AddProperty(Type30_B.field501_Y, Variant.From(in field414_C));
		P_0.AddProperty(Type30_B.field502_y, Variant.From(in field415_K));
		P_0.AddProperty(Type30_B.field503_Z, Variant.From(in field416_k));
		P_0.AddProperty(Type30_B.field504_z, Variant.From(in field417_e));
		P_0.AddProperty(Type30_B.field505_aA, Variant.From(in field418_B));
		P_0.AddProperty(Type30_B.field506_aa, Variant.From(in field419_A));
		P_0.AddProperty(Type30_B.field507_aB, Variant.From(in field420_a));
		P_0.AddProperty(Type30_B.field508_ab, Variant.From(in field421_B));
		P_0.AddProperty(Type30_B.field509_aC, Variant.From(in field422_b));
		P_0.AddProperty(Type30_B.field510_ac, Variant.From(in field423_c));
		P_0.AddProperty(Type30_B.field511_aD, Variant.From(in field427_D));
		P_0.AddProperty(Type30_B.field512_ad, Variant.From(in field428_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type30_B.field453_A, out var value))
		{
			Seed = value.As<int>();
		}
		if (P_0.TryGetProperty(Type30_B.field454_a, out var value2))
		{
			IsFallback = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field455_B, out var value3))
		{
			ModelPath = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type30_B.field456_b, out var value4))
		{
			CarryWeight = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field457_C, out var value5))
		{
			MoveBlend = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field458_c, out var value6))
		{
			LookWeight = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field459_D, out var value7))
		{
			HeadCenter = value7.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field460_d, out var value8))
		{
			HeadTopOffset = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field469_I, out var value9))
		{
			DrinkFill = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field471_J, out var value10))
		{
			field373_A = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field472_j, out var value11))
		{
			field374_a = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field473_K, out var value12))
		{
			field375_B = value12.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field474_k, out var value13))
		{
			field376_a = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field475_L, out var value14))
		{
			field377_b = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field476_l, out var value15))
		{
			field378_C = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field477_M, out var value16))
		{
			field379_c = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field478_m, out var value17))
		{
			field380_B = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field479_N, out var value18))
		{
			field381_A = value18.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field480_n, out var value19))
		{
			field382_b = value19.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field481_O, out var value20))
		{
			field383_a = value20.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field482_o, out var value21))
		{
			field384_D = value21.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field483_P, out var value22))
		{
			field385_d = value22.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field484_p, out var value23))
		{
			field386_E = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field485_Q, out var value24))
		{
			field392_C = value24.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field487_R, out var value25))
		{
			field396_b = value25.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field488_r, out var value26))
		{
			field397_c = value26.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field489_S, out var value27))
		{
			field398_A = value27.AsGodotObjectArray<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type30_B.field490_s, out var value28))
		{
			field403_A = value28.As<Anim>();
		}
		if (P_0.TryGetProperty(Type30_B.field491_T, out var value29))
		{
			field404_a = value29.As<Anim>();
		}
		if (P_0.TryGetProperty(Type30_B.field492_t, out var value30))
		{
			field405_H = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field493_U, out var value31))
		{
			field406_h = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field494_u, out var value32))
		{
			field407_I = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field495_V, out var value33))
		{
			field408_i = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field496_v, out var value34))
		{
			field409_D = value34.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field497_W, out var value35))
		{
			field410_d = value35.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field498_w, out var value36))
		{
			field411_J = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field499_X, out var value37))
		{
			field412_j = value37.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field500_x, out var value38))
		{
			field413_E = value38.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field501_Y, out var value39))
		{
			field414_C = value39.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field502_y, out var value40))
		{
			field415_K = value40.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field503_Z, out var value41))
		{
			field416_k = value41.As<float>();
		}
		if (P_0.TryGetProperty(Type30_B.field504_z, out var value42))
		{
			field417_e = value42.As<bool>();
		}
		if (P_0.TryGetProperty(Type30_B.field505_aA, out var value43))
		{
			field418_B = value43.As<string>();
		}
		if (P_0.TryGetProperty(Type30_B.field506_aa, out var value44))
		{
			field419_A = value44.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type30_B.field507_aB, out var value45))
		{
			field420_a = value45.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type30_B.field508_ab, out var value46))
		{
			field421_B = value46.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type30_B.field509_aC, out var value47))
		{
			field422_b = value47.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type30_B.field510_ac, out var value48))
		{
			field423_c = value48.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field511_aD, out var value49))
		{
			field427_D = value49.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type30_B.field512_ad, out var value50))
		{
			field428_A = value50.As<Quaternion>();
		}
	}

	[CompilerGenerated]
	private static Vector3 Method323_A(Type44_J P_0, ref Type32_C P_1)
	{
		return P_1.field513_A[(int)P_0];
	}

	[CompilerGenerated]
	private static StandardMaterial3D Method324_A(Color P_0, ref Type33_c P_1)
	{
		if (!P_1.field514_A.TryGetValue(P_0, out var value))
		{
			Dictionary<Color, StandardMaterial3D> dictionary = P_1.field514_A;
			StandardMaterial3D obj = new StandardMaterial3D
			{
				AlbedoColor = P_0,
				Roughness = 0.85f
			};
			value = obj;
			dictionary[P_0] = obj;
		}
		return value;
	}

	[CompilerGenerated]
	internal static Node3D Method325_A(Node3D P_0, string P_1, Vector3 P_2, Vector3 P_3)
	{
		Node3D node3D = new Node3D
		{
			Name = P_1,
			Position = P_2 - P_3
		};
		P_0.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		return node3D;
	}

	[CompilerGenerated]
	private static void Method326_A(Node3D P_0, float P_1, float P_2, Color P_3, Vector3 P_4, ref Type33_c P_5)
	{
		MeshInstance3D node = new MeshInstance3D
		{
			Mesh = new CapsuleMesh
			{
				Radius = P_1,
				Height = Mathf.Max(P_2, P_1 * 2f),
				RadialSegments = 8,
				Rings = 2
			},
			Position = P_4,
			MaterialOverride = Method324_A(P_3, ref P_5),
			Name = "M_" + P_0.Name
		};
		P_0.AddChild(node, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private static void Method327_A(Node3D P_0, Vector3 P_1, Color P_2, Vector3 P_3, ref Type33_c P_4)
	{
		MeshInstance3D node = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = P_1
			},
			Position = P_3,
			MaterialOverride = Method324_A(P_2, ref P_4),
			Name = "M_" + P_0.Name
		};
		P_0.AddChild(node, forceReadableName: false, InternalMode.Disabled);
	}
}
