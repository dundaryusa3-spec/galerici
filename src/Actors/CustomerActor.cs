using System;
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
using ServisJaya;

namespace Recovered_d;

[ScriptPath("res://src/Actors/CustomerActor.cs")]
public sealed class CustomerActor : Actor
{
	private enum Goal
	{
		None,
		Queue,
		Seat,
		Leave
	}

	public class Type36_a : Type6_B
	{
		public static readonly StringName field538_A = "ApplyArchetype";

		public static readonly StringName field539_a = "Plan";

		public static readonly StringName field540_B = "EnterShop";

		public static readonly StringName field541_b = "PlanQueue";

		public static readonly StringName field542_C = "PlanSeat";

		public static readonly StringName field543_c = "PlanLeave";

		public static readonly StringName field544_D = "SnapToState";

		public static readonly StringName field545_d = "WithGround";

		public static readonly StringName field546_E = "OnSpoke";

		public static readonly StringName field547_e = "OnRemoved";

		public static readonly StringName field548_F = "Tick";
	}

	public class Type37_B : Type7_b
	{
		public static readonly StringName field549_A = "LeavingTime";

		public static readonly StringName field550_a = "_goal";

		public static readonly StringName field551_B = "_goalIndex";

		public static readonly StringName field552_b = "_inside";

		public static readonly StringName field553_C = "_replan";

		public static readonly StringName field554_c = "_carry";

		public static readonly StringName field555_D = "_reader";

		public static readonly StringName field556_d = "_fadingOut";

		public static readonly StringName field557_E = "_seatClock";

		public static readonly StringName field558_e = "_readLen";

		public static readonly StringName field559_F = "_restLen";
	}

	public class Type38_b : Type8_C
	{
	}

	[CompilerGenerated]
	private Type1279_k field515_A;

	[CompilerGenerated]
	private float field516_A = -1f;

	private Goal field517_A;

	private int field518_A = -99;

	private bool field519_A;

	private bool field520_a;

	private bool field521_B;

	private bool field522_b;

	private bool field523_C;

	private float field524_a;

	private float field525_B;

	private float field526_b;

	private Action field527_A;

	private Action field528_a;

	private Action field529_B;

	private Action field530_b;

	private Action field531_C;

	private Action field532_c;

	public Type1279_k Visit
	{
		[CompilerGenerated]
		get
		{
			return field515_A;
		}
		[CompilerGenerated]
		private set
		{
			field515_A = value;
		}
	}

	public float LeavingTime
	{
		[CompilerGenerated]
		get
		{
			return field516_A;
		}
		[CompilerGenerated]
		private set
		{
			field516_A = value;
		}
	}

	public void Method337_A(Type1279_k P_0, bool P_1)
	{
		Visit = P_0;
		field3_A = P_0.NameText;
		int seed = base.Rig.Seed;
		Method338_A(P_0.Profile?.ArchetypeId);
		field522_b = Type46_E.Method438_A(61, seed) < 0.78f;
		field525_B = 12f + 12f * Type46_E.Method438_A(62, seed);
		field526_b = 4f + 5f * Type46_E.Method438_A(63, seed);
		field527_A = delegate
		{
			if (base.Mgr.Shop != null && base.Mgr.Shop.Active)
			{
				base.Mgr.Shop.Method18771_E();
			}
		};
		field528_a = delegate
		{
			field519_A = true;
		};
		field529_B = delegate
		{
			field519_A = false;
		};
		field530_b = delegate
		{
			if (Visit.Phase == VisitPhase.ToQueue)
			{
				base.Mgr.Method195_c(Visit);
			}
		};
		field531_C = delegate
		{
			if (Visit.Phase == VisitPhase.ToSeat)
			{
				base.Mgr.Method195_c(Visit);
			}
		};
		field532_c = delegate
		{
			if (Visit.Phase == VisitPhase.Leaving)
			{
				base.Mgr.Method195_c(Visit);
			}
		};
		field521_B = P_0.CarryingDevice && Method351_A(P_0) != null;
		if (field521_B)
		{
			base.Rig.Method307_A(Method351_A(P_0));
		}
		if (P_1)
		{
			Method345_b();
		}
		else
		{
			Method28_A(0.5f);
			Method339_A();
		}
		base.Rig.Method299_a();
	}

	private void Method338_A(string P_0)
	{
		switch (P_0)
		{
		case "kakek":
			field5_a = 0.92f;
			base.Rig.field369_A.field347_A = 8f;
			base.Rig.field369_A.field348_a *= 0.8f;
			base.Rig.field369_A.field349_B *= 0.92f;
			base.Rig.field369_A.field353_D *= 0.85f;
			break;
		case "bapak_topi":
			field5_a = 1.12f;
			base.Rig.field369_A.field347_A = 2.5f;
			break;
		case "bapak_batik":
			field5_a = 1.18f;
			break;
		case "ibu_hijab":
			field5_a = 1.08f;
			base.Rig.field369_A.field348_a *= 0.72f;
			break;
		case "pemuda":
			field5_a = 1.34f;
			base.Rig.field369_A.field353_D *= 1.1f;
			break;
		case "mbak":
			field5_a = 1.22f;
			base.Rig.field369_A.field348_a *= 0.85f;
			break;
		case "pelajar":
			field5_a = 1.36f;
			base.Rig.field369_A.field353_D *= 1.15f;
			break;
		default:
			field5_a = 1.15f;
			break;
		}
		field5_a *= 0.96f + 0.08f * Type46_E.Method438_A(64, base.Rig.Seed);
	}

	public void Method339_A()
	{
		if (base.Removing || Visit == null)
		{
			return;
		}
		if (base.InTransition)
		{
			field520_a = true;
			return;
		}
		field520_a = false;
		Type1279_k visit = Visit;
		switch (visit.Phase)
		{
		case VisitPhase.ToQueue:
		case VisitPhase.InQueue:
		case VisitPhase.AtCounter:
		case VisitPhase.BeingServed:
			Method341_A(Math.Max(0, visit.QueueIndex));
			break;
		case VisitPhase.ToSeat:
		case VisitPhase.Seated:
			Method343_a(visit.SeatIndex);
			break;
		case VisitPhase.Leaving:
			Method344_B();
			break;
		}
	}

	private void Method340_a()
	{
		Method32_A(base.Layout.Method18698_A("door_out").field17895_A, true, true);
		Method38_A(field527_A);
		Method32_A(base.Layout.Method18698_A("door_in").field17895_A, true, true);
		Method38_A(field528_a);
	}

	private void Method341_A(int P_0)
	{
		if (field517_A != Goal.Queue || field518_A != P_0)
		{
			bool num = field517_A == Goal.Queue && P_0 > field518_A && field519_A && !base.Seated;
			field517_A = Goal.Queue;
			field518_A = P_0;
			LeavingTime = -1f;
			Method31_a();
			field6_B = 1f;
			if (base.Seated)
			{
				Method45_B();
			}
			if (!field519_A)
			{
				Method340_a();
			}
			Type2214_d type2214_d = base.Layout.Method18700_A(P_0);
			if (num && !base.Mgr.Method200_A(this, type2214_d.field17895_A) && Method342_A(type2214_d, out var vector))
			{
				Method32_A(vector, true);
				Method34_b(type2214_d.field17896_A);
				Method36_C(0.9f);
			}
			Method37_a(type2214_d.field17895_A, 3.4f);
			Method32_A(type2214_d.field17895_A, true);
			Method34_b(type2214_d.field17896_A);
			Method38_A(field530_b);
		}
	}

	private bool Method342_A(Type2214_d P_0, out Vector3 P_1)
	{
		float s = Mathf.DegToRad(P_0.field17896_A);
		Vector3 vector = new Vector3(Mathf.Cos(s), 0f, 0f - Mathf.Sin(s));
		Type2213_D field17938_A = base.Layout.field17938_A;
		float[] array = new float[2] { 0.65f, -0.65f };
		foreach (float num in array)
		{
			P_1 = P_0.field17895_A + vector * num;
			if ((field17938_A == null || field17938_A.Method18683_a(P_1)) && base.Mgr.Method200_A(this, P_1, 0.4f))
			{
				return true;
			}
		}
		P_1 = P_0.field17895_A;
		return false;
	}

	private void Method343_a(int P_0)
	{
		if (field517_A == Goal.Seat && field518_A == P_0)
		{
			return;
		}
		bool num = field517_A == Goal.Queue && !base.HasPath;
		field517_A = Goal.Seat;
		field518_A = P_0;
		Method31_a();
		field6_B = 1f;
		if (base.Seated)
		{
			Method45_B();
		}
		if (num)
		{
			if (Visit.ServedByKasir)
			{
				Method35_A(Anim.Listen, 1.9f, 0.25f);
			}
			else
			{
				Method35_A(Anim.Nod, 0.8f);
			}
		}
		if (!field519_A)
		{
			Method340_a();
		}
		List<Type2215_E> list = base.Mgr.Method205_f();
		if (P_0 >= 0 && P_0 < list.Count)
		{
			Method39_A(list[P_0]);
		}
		else
		{
			Type2214_d type2214_d = base.Layout.Method18698_A("window_spot");
			Method32_A(base.Mgr.Method198_A(this, type2214_d.field17895_A), true);
			Method34_b(type2214_d.field17896_A);
		}
		Method38_A(field531_C);
	}

	private void Method344_B()
	{
		if (field517_A == Goal.Leave)
		{
			return;
		}
		bool flag = field517_A == Goal.Queue && !base.HasPath;
		field517_A = Goal.Leave;
		field518_A = 0;
		LeavingTime = 0f;
		Method31_a();
		Type1279_k visit = Visit;
		if (base.Seated)
		{
			Method45_B();
		}
		if (visit.Happy)
		{
			Method35_A(Anim.Cheer, 1.45f, 0.14f);
		}
		else if (visit.Angry)
		{
			Method35_A(Anim.Angry, 1.9f, 0.14f);
		}
		else if (flag)
		{
			if (visit.ServedByKasir)
			{
				Method35_A(Anim.Listen, 1.7f, 0.25f);
			}
			else
			{
				Method35_A(Anim.Nod, 0.8f);
			}
		}
		field6_B = (visit.Angry ? 1.35f : (visit.Happy ? 1.08f : 1f));
		if (field519_A)
		{
			Method32_A(base.Layout.Method18698_A("door_in").field17895_A, true, true);
			Method38_A(field527_A);
			Method32_A(base.Layout.Method18698_A("door_out").field17895_A, true, true);
			Method38_A(field529_B);
		}
		Method32_A(base.Layout.Method18698_A(visit.SpawnMarker ?? "spawn_n").field17895_A, true);
		Method38_A(field532_c);
	}

	public void Method345_b()
	{
		Type1279_k visit = Visit;
		if (visit == null || base.Removing)
		{
			return;
		}
		field517_A = Goal.None;
		field518_A = -99;
		field520_a = false;
		field519_A = true;
		LeavingTime = -1f;
		Method30_B(1f);
		switch (visit.Phase)
		{
		case VisitPhase.InQueue:
		case VisitPhase.AtCounter:
		case VisitPhase.BeingServed:
		{
			Type2214_d type2214_d3 = base.Layout.Method18700_A(Math.Max(0, visit.QueueIndex));
			Method26_A(Method346_A(type2214_d3.field17895_A), type2214_d3.field17896_A);
			field517_A = Goal.Queue;
			field518_A = Math.Max(0, visit.QueueIndex);
			break;
		}
		case VisitPhase.Seated:
		{
			List<Type2215_E> list = base.Mgr.Method205_f();
			if (visit.SeatIndex >= 0 && visit.SeatIndex < list.Count)
			{
				Method27_A(list[visit.SeatIndex], Anim.Sit);
			}
			else
			{
				Type2214_d type2214_d2 = base.Layout.Method18698_A("window_spot");
				Method26_A(Method346_A(base.Mgr.Method198_A(this, type2214_d2.field17895_A)), type2214_d2.field17896_A);
			}
			field517_A = Goal.Seat;
			field518_A = visit.SeatIndex;
			field524_a = 0f;
			break;
		}
		case VisitPhase.ToSeat:
		{
			Type2214_d type2214_d4 = base.Layout.Method18700_A(0);
			Method26_A(Method346_A(type2214_d4.field17895_A), type2214_d4.field17896_A);
			Method339_A();
			break;
		}
		default:
		{
			Type2214_d type2214_d = base.Layout.Method18698_A("door_in");
			Method26_A(Method346_A(type2214_d.field17895_A), (visit.Phase == VisitPhase.Leaving) ? (type2214_d.field17896_A + 180f) : type2214_d.field17896_A);
			Method339_A();
			break;
		}
		}
		base.Rig.Method295_A(base.Seated ? Anim.Sit : Anim.Idle);
		base.Rig.Method299_a();
	}

	private Vector3 Method346_A(Vector3 P_0)
	{
		return new Vector3(P_0.X, base.Mgr.Method196_a(P_0), P_0.Z);
	}

	public void Method347_a(string P_0)
	{
		if (!base.Removing && !base.Seated && !base.HasPath && !base.Rig.field376_a)
		{
			bool flag = base.Rig.ShotActive;
			if (flag)
			{
				Anim shot = base.Rig.Shot;
				bool flag2 = (uint)(shot - 12) <= 1u;
				flag = flag2;
			}
			if (!flag)
			{
				float num = Mathf.Clamp(1.1f + (float)(P_0?.Length ?? 0) * 0.045f, 1.6f, 3.6f);
				base.Rig.Method296_A(Anim.Talk, num, 0.2f);
			}
		}
	}

	public void Method348_C()
	{
		if (!base.Removing)
		{
			Method31_a();
			Method29_a((base.Alpha > 0.05f) ? 0.35f : 0.01f);
		}
	}

	public override void Virtual_A(float P_0, bool P_1)
	{
		Type1279_k visit = Visit;
		if (!base.Removing && visit != null)
		{
			bool flag = visit.CarryingDevice && Method351_A(visit) != null;
			if (flag != field521_B)
			{
				field521_B = flag;
				base.Rig.Method307_A(flag ? Method351_A(visit) : null);
				if (P_1 && base.Mgr.Audible && field519_A)
				{
					Type841_x.Audio?.Method561_A(flag ? "device_pickup" : "device_place", -11f);
				}
			}
			float to = (visit.IsWaiting ? (1f - visit.Patience01) : 0f);
			base.Rig.field377_b = Mathf.Lerp(base.Rig.field377_b, to, Type1078_Z.Method10151_A(2f, P_0));
			if (field520_a && !base.InTransition)
			{
				Method339_A();
			}
			Method350_A(visit, P_0);
			if (LeavingTime >= 0f)
			{
				LeavingTime += P_0;
			}
		}
		base.Virtual_A(P_0, P_1);
		if (!base.Removing && visit != null && visit.Phase == VisitPhase.Leaving && !field519_A && base.HasPath)
		{
			float num = Method53_c();
			if (num < 1.2f || field523_C)
			{
				field523_C = true;
				Method30_B(Mathf.Min(base.Alpha, num / 1.2f));
			}
		}
	}

	private void Method350_A(Type1279_k P_0, float P_1)
	{
		switch (P_0.Phase)
		{
		case VisitPhase.AtCounter:
			base.Rig.Method295_A(Anim.Idle);
			field11_A = (base.HasPath ? ((Vector3?)null) : base.Mgr.Method201_D(P_0));
			break;
		case VisitPhase.BeingServed:
			base.Rig.Method295_A(Anim.Listen, 0.3f);
			field11_A = (base.HasPath ? ((Vector3?)null) : base.Mgr.Method201_D(P_0));
			break;
		case VisitPhase.Seated:
		{
			field11_A = null;
			if (!base.Seated)
			{
				base.Rig.Method295_A(Anim.Idle);
				break;
			}
			field524_a += P_1;
			float num = 1f - P_0.Patience01;
			Anim anim = Anim.Sit;
			if (num > (field522_b ? 0.62f : 0.45f))
			{
				anim = Anim.SitImpatient;
			}
			else if (field522_b && field524_a > 1.6f)
			{
				anim = (((field524_a - 1.6f) % (field525_B + field526_b) < field525_B) ? Anim.SitRead : Anim.Sit);
			}
			base.Rig.Method295_A(anim, 0.45f);
			break;
		}
		case VisitPhase.ToSeat:
			field11_A = null;
			field524_a = 0f;
			if (!base.Seated)
			{
				base.Rig.Method295_A(Anim.Idle);
			}
			break;
		default:
			field11_A = null;
			if (!base.Seated)
			{
				base.Rig.Method295_A(Anim.Idle);
			}
			break;
		}
	}

	private static string Method351_A(Type1279_k P_0)
	{
		string text = P_0.CarryModel;
		if (text == null)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket == null)
			{
				return null;
			}
			Type1089_C device = ticket.Device;
			if (device == null)
			{
				return null;
			}
			text = device.ShopModel;
		}
		return text;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type36_a.field538_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type36_a.field539_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type36_a.field540_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type36_a.field541_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type36_a.field542_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "seatIndex", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type36_a.field543_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type36_a.field544_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type36_a.field545_d, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type36_a.field546_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "line", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type36_a.field547_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type36_a.field548_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type36_a.field538_A && P_1.Count == 1)
		{
			Method338_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field539_a && P_1.Count == 0)
		{
			Method339_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field540_B && P_1.Count == 0)
		{
			Method340_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field541_b && P_1.Count == 1)
		{
			Method341_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field542_C && P_1.Count == 1)
		{
			Method343_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field543_c && P_1.Count == 0)
		{
			Method344_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field544_D && P_1.Count == 0)
		{
			Method345_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field545_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method346_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type36_a.field546_E && P_1.Count == 1)
		{
			Method347_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field547_e && P_1.Count == 0)
		{
			Method348_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type36_a.field548_F && P_1.Count == 2)
		{
			Virtual_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type36_a.field538_A)
		{
			return true;
		}
		if (method == Type36_a.field539_a)
		{
			return true;
		}
		if (method == Type36_a.field540_B)
		{
			return true;
		}
		if (method == Type36_a.field541_b)
		{
			return true;
		}
		if (method == Type36_a.field542_C)
		{
			return true;
		}
		if (method == Type36_a.field543_c)
		{
			return true;
		}
		if (method == Type36_a.field544_D)
		{
			return true;
		}
		if (method == Type36_a.field545_d)
		{
			return true;
		}
		if (method == Type36_a.field546_E)
		{
			return true;
		}
		if (method == Type36_a.field547_e)
		{
			return true;
		}
		if (method == Type36_a.field548_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type37_B.field549_A)
		{
			LeavingTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type37_B.field550_a)
		{
			field517_A = VariantUtils.ConvertTo<Goal>(in value);
			return true;
		}
		if (name == Type37_B.field551_B)
		{
			field518_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type37_B.field552_b)
		{
			field519_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type37_B.field553_C)
		{
			field520_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type37_B.field554_c)
		{
			field521_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type37_B.field555_D)
		{
			field522_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type37_B.field556_d)
		{
			field523_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type37_B.field557_E)
		{
			field524_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type37_B.field558_e)
		{
			field525_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type37_B.field559_F)
		{
			field526_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type37_B.field549_A)
		{
			value = VariantUtils.CreateFrom<float>(LeavingTime);
			return true;
		}
		if (name == Type37_B.field550_a)
		{
			value = VariantUtils.CreateFrom(in field517_A);
			return true;
		}
		if (name == Type37_B.field551_B)
		{
			value = VariantUtils.CreateFrom(in field518_A);
			return true;
		}
		if (name == Type37_B.field552_b)
		{
			value = VariantUtils.CreateFrom(in field519_A);
			return true;
		}
		if (name == Type37_B.field553_C)
		{
			value = VariantUtils.CreateFrom(in field520_a);
			return true;
		}
		if (name == Type37_B.field554_c)
		{
			value = VariantUtils.CreateFrom(in field521_B);
			return true;
		}
		if (name == Type37_B.field555_D)
		{
			value = VariantUtils.CreateFrom(in field522_b);
			return true;
		}
		if (name == Type37_B.field556_d)
		{
			value = VariantUtils.CreateFrom(in field523_C);
			return true;
		}
		if (name == Type37_B.field557_E)
		{
			value = VariantUtils.CreateFrom(in field524_a);
			return true;
		}
		if (name == Type37_B.field558_e)
		{
			value = VariantUtils.CreateFrom(in field525_B);
			return true;
		}
		if (name == Type37_B.field559_F)
		{
			value = VariantUtils.CreateFrom(in field526_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type37_B.field549_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type37_B.field550_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type37_B.field551_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type37_B.field552_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type37_B.field553_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type37_B.field554_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type37_B.field555_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type37_B.field556_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type37_B.field557_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type37_B.field558_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type37_B.field559_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type37_B.field549_A, Variant.From<float>(LeavingTime));
		P_0.AddProperty(Type37_B.field550_a, Variant.From(in field517_A));
		P_0.AddProperty(Type37_B.field551_B, Variant.From(in field518_A));
		P_0.AddProperty(Type37_B.field552_b, Variant.From(in field519_A));
		P_0.AddProperty(Type37_B.field553_C, Variant.From(in field520_a));
		P_0.AddProperty(Type37_B.field554_c, Variant.From(in field521_B));
		P_0.AddProperty(Type37_B.field555_D, Variant.From(in field522_b));
		P_0.AddProperty(Type37_B.field556_d, Variant.From(in field523_C));
		P_0.AddProperty(Type37_B.field557_E, Variant.From(in field524_a));
		P_0.AddProperty(Type37_B.field558_e, Variant.From(in field525_B));
		P_0.AddProperty(Type37_B.field559_F, Variant.From(in field526_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type37_B.field549_A, out var value))
		{
			LeavingTime = value.As<float>();
		}
		if (P_0.TryGetProperty(Type37_B.field550_a, out var value2))
		{
			field517_A = value2.As<Goal>();
		}
		if (P_0.TryGetProperty(Type37_B.field551_B, out var value3))
		{
			field518_A = value3.As<int>();
		}
		if (P_0.TryGetProperty(Type37_B.field552_b, out var value4))
		{
			field519_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type37_B.field553_C, out var value5))
		{
			field520_a = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type37_B.field554_c, out var value6))
		{
			field521_B = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type37_B.field555_D, out var value7))
		{
			field522_b = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type37_B.field556_d, out var value8))
		{
			field523_C = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type37_B.field557_E, out var value9))
		{
			field524_a = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type37_B.field558_e, out var value10))
		{
			field525_B = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type37_B.field559_F, out var value11))
		{
			field526_b = value11.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method361_c()
	{
		if (base.Mgr.Shop != null && base.Mgr.Shop.Active)
		{
			base.Mgr.Shop.Method18771_E();
		}
	}

	[CompilerGenerated]
	private void Method362_D()
	{
		field519_A = true;
	}

	[CompilerGenerated]
	private void Method363_d()
	{
		field519_A = false;
	}

	[CompilerGenerated]
	private void Method364_E()
	{
		if (Visit.Phase == VisitPhase.ToQueue)
		{
			base.Mgr.Method195_c(Visit);
		}
	}

	[CompilerGenerated]
	private void Method365_e()
	{
		if (Visit.Phase == VisitPhase.ToSeat)
		{
			base.Mgr.Method195_c(Visit);
		}
	}

	[CompilerGenerated]
	private void Method366_F()
	{
		if (Visit.Phase == VisitPhase.Leaving)
		{
			base.Mgr.Method195_c(Visit);
		}
	}
}
