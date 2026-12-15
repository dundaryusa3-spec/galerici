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
using Recovered_c;
using ServisJaya;

namespace Recovered_d;

public sealed class Type47_w : Actor
{
	private struct Type48_A
	{
		public string field650_A;

		public Action field651_A;

		public bool field652_A;
	}

	public class Type49_a : Type6_B
	{
		public static readonly StringName field653_A = "Setup";

		public static readonly StringName field654_a = "FindChair";

		public static readonly StringName field655_B = "SyncChair";

		public static readonly StringName field656_b = "LeaveChair";

		public static readonly StringName field657_C = "WorkPose";

		public static readonly StringName field658_c = "PlaceAt";

		public static readonly StringName field659_D = "StartOfDay";

		public static readonly StringName field660_d = "DropIdleReturn";

		public static readonly StringName field661_E = "FreeWalk";

		public static readonly StringName field662_e = "OnHold";

		public static readonly StringName field663_F = "StartOrder";

		public static readonly StringName field664_f = "Arrived";

		public static readonly StringName field665_G = "ApplyPose";

		public static readonly StringName field666_g = "Tick";

		public static readonly StringName field667_H = "ServeAtCounter";
	}

	public class Type50_B : Type7_b
	{
		public static readonly StringName field668_A = "HasOrders";

		public static readonly StringName field669_a = "AtCounter";

		public static readonly StringName field670_B = "AtMarker";

		public static readonly StringName field671_b = "HasChair";

		public static readonly StringName field672_C = "_at";

		public static readonly StringName field673_c = "_heading";

		public static readonly StringName field674_D = "_idle";

		public static readonly StringName field675_d = "_chat";

		public static readonly StringName field676_E = "_chair";

		public static readonly StringName field677_e = "_chairSeat";

		public static readonly StringName field678_F = "_chairHome";

		public static readonly StringName field679_f = "_chairWork";

		public static readonly StringName field680_G = "_chairYaw";

		public static readonly StringName field681_g = "_chairSeatRestYaw";

		public static readonly StringName field682_H = "_benchYaw";

		public static readonly StringName field683_h = "_seatYaw";
	}

	public class Type51_b : Type8_C
	{
	}

	private readonly List<Type48_A> field631_A = new List<Type48_A>();

	private string field632_A;

	private string field633_a;

	private Vector3? field634_A;

	private float field635_A;

	private float field636_a;

	private Action field637_A;

	private Action field638_a;

	private const float field639_B = 0.48f;

	private const float field640_b = 0.5f;

	private Node3D field641_A;

	private Node3D field642_a;

	private Type2215_E field643_A;

	private Vector3 field644_A;

	private Vector3 field645_a;

	private float field646_C;

	private float field647_c;

	private float field648_D;

	private float field649_d;

	public bool HasOrders
	{
		get
		{
			if (field631_A.Count <= 0)
			{
				return field633_a != null;
			}
			return true;
		}
	}

	public bool AtCounter
	{
		get
		{
			if (field632_A == "player_counter")
			{
				return !base.HasPath;
			}
			return false;
		}
	}

	public string AtMarker
	{
		get
		{
			if (!base.HasPath)
			{
				return field632_A;
			}
			return null;
		}
	}

	private bool HasChair
	{
		get
		{
			if (field641_A != null)
			{
				return GodotObject.IsInstanceValid(field641_A);
			}
			return false;
		}
	}

	public void Method443_A()
	{
		field3_A = "Mas Raka";
		field5_a = 1.75f;
		field7_b = 560f;
		field8_C = -15f;
		base.Rig.field369_A.field347_A = 0f;
		base.Rig.field369_A.field348_a = 1.05f;
		base.Rig.field369_A.field349_B = 1f;
		field637_A = Method457_D;
		field638_a = delegate
		{
			Method448_a(0.4f);
		};
		Method444_a();
	}

	private void Method444_a()
	{
		Type2217_F type2217_F = base.Layout.Method18702_B("office_chair");
		field641_A = ((type2217_F != null) ? base.Mgr.Shop.GetNodeOrNull<Node3D>("Props/Dyn_office_chair") : null);
		if (field641_A != null)
		{
			field642_a = field641_A.FindChild("SeatPivot", recursive: true, owned: false) as Node3D;
			field647_c = ((field642_a != null) ? field642_a.RotationDegrees.Y : 0f);
			field646_C = type2217_F.field17907_A;
			Type2214_d type2214_d = base.Layout.Method18698_A("bench_stand");
			field648_D = type2214_d.field17896_A;
			float num = base.Mgr.Method196_a(type2217_F.field17906_A);
			field644_A = new Vector3(type2217_F.field17906_A.X, num, type2217_F.field17906_A.Z);
			Type2216_e type2216_e = base.Layout.Method18701_A("bench", 0);
			float s = Mathf.DegToRad(field648_D);
			field645_a = ((type2216_e != null) ? new Vector3(type2216_e.field17901_A.X - Mathf.Sin(s) * 0.5f, num, type2216_e.field17901_A.Z - Mathf.Cos(s) * 0.5f) : field644_A);
			float num2 = field648_D + 90f;
			float s2 = Mathf.DegToRad(num2);
			float field17899_A = (((type2214_d.field17895_A.X - field644_A.X) * Mathf.Sin(s2) + (type2214_d.field17895_A.Z - field644_A.Z) * Mathf.Cos(s2) >= 0f) ? num2 : (field648_D - 90f));
			float num3 = ((type2217_F.field17909_B > 0f) ? type2217_F.field17909_B : 0.48f);
			field643_A = new Type2215_E
			{
				field17897_A = "office_chair",
				field17898_A = new Vector3(field644_A.X, num + num3, field644_A.Z),
				field17899_A = field17899_A
			};
			field649_d = field17899_A;
		}
	}

	private void Method446_A(float P_0)
	{
		if (!HasChair)
		{
			return;
		}
		Vector3 globalPosition = field641_A.GlobalPosition;
		Vector3 vector;
		if (base.OnSeat)
		{
			Vector3 seatCentre = base.SeatCentre;
			vector = new Vector3(seatCentre.X, globalPosition.Y, seatCentre.Z);
			field649_d = field4_A;
		}
		else
		{
			vector = (base.Seated ? globalPosition : globalPosition.MoveToward(new Vector3(field644_A.X, globalPosition.Y, field644_A.Z), 2.5f * P_0));
			field649_d = field643_A.field17899_A;
		}
		if (vector != globalPosition)
		{
			field641_A.GlobalPosition = vector;
		}
		if (field642_a != null)
		{
			float num = field647_c + field649_d - field646_C;
			if (!Mathf.IsEqualApprox(field642_a.RotationDegrees.Y, num))
			{
				field642_a.RotationDegrees = new Vector3(0f, num, 0f);
			}
		}
	}

	private void Method447_B()
	{
		base.Rig.Method295_A(Anim.Sit, 0.3f);
		Method40_A(field644_A, field643_A.field17899_A, 0.55f);
		Method45_B();
	}

	private void Method448_a(float P_0)
	{
		Type2216_e type2216_e = base.Layout.Method18701_A("bench", 0);
		base.Rig.field379_c = (type2216_e?.field17901_A.Y ?? 0.8f) - base.Pos.Y;
		base.Rig.Method295_A(base.Seated ? Anim.WorkSeated : Anim.WorkBench, P_0);
	}

	public void Method449_A(string P_0)
	{
		Type2214_d type2214_d = base.Layout.Method18698_A(P_0);
		field631_A.Clear();
		field633_a = null;
		field634_A = null;
		if (P_0 == "bench_stand" && HasChair)
		{
			Method27_A(field643_A, Anim.Sit);
			Method41_B(field645_a, field648_D);
		}
		else
		{
			Method26_A(new Vector3(type2214_d.field17895_A.X, base.Mgr.Method196_a(type2214_d.field17895_A), type2214_d.field17895_A.Z), type2214_d.field17896_A);
		}
		field632_A = P_0;
		field635_A = 0f;
		Method458_A(P_0, 0.01f);
		base.Rig.Method299_a();
		Method446_A(0f);
	}

	public void Method450_b()
	{
		if (!HasOrders)
		{
			Method449_A("bench_stand");
		}
	}

	public void Method451_A(string P_0, Action P_1)
	{
		field635_A = 0f;
		field634_A = null;
		Method452_a(P_0);
		if (!HasOrders && !base.HasPath && field632_A == P_0)
		{
			float field17896_A = base.Layout.Method18698_A(P_0).field17896_A;
			if (Mathf.Abs(Type1078_Z.Method10156_A(field4_A, field17896_A)) > 3f && !base.Busy)
			{
				Method34_b(field17896_A);
			}
			Method454_A(P_1);
		}
		else
		{
			field631_A.Add(new Type48_A
			{
				field650_A = P_0,
				field651_A = P_1
			});
		}
	}

	private void Method452_a(string P_0 = null)
	{
		if (field631_A.Count == 0 || !field631_A[0].field652_A)
		{
			return;
		}
		if (field631_A[0].field650_A == P_0)
		{
			field631_A[0] = new Type48_A
			{
				field650_A = P_0
			};
			return;
		}
		if (field633_a != null)
		{
			if (base.InTransition)
			{
				return;
			}
			Method31_a();
			field633_a = null;
		}
		field631_A.RemoveAt(0);
	}

	public void Method453_A(Vector3 P_0)
	{
		if (Method455_C())
		{
			return;
		}
		Method452_a();
		if (HasOrders)
		{
			return;
		}
		if (base.InTransition)
		{
			field634_A = P_0;
			return;
		}
		field634_A = null;
		Vector3 vector = base.Layout.field17938_A?.Method18685_A(P_0) ?? new Vector3(P_0.X, 0f, P_0.Z);
		Method31_a();
		field632_A = null;
		field635_A = 0f;
		if (base.Seated)
		{
			Method447_B();
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle);
		}
		Method32_A(vector);
	}

	private static void Method454_A(Action P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		try
		{
			P_0();
		}
		catch (Exception ex)
		{
			GD.PushError("[Actors] PlayerGoTo callback failed: " + ex);
		}
	}

	private bool Method455_C()
	{
		if (!Type1422_Q.AnyOpen && base.Mgr.Shop.Active)
		{
			if (Type841_x.Root != null)
			{
				return Type841_x.Root.Transitioning;
			}
			return false;
		}
		return true;
	}

	private void Method456_c()
	{
		Type48_A type48_A = field631_A[0];
		field633_a = type48_A.field650_A;
		field632_A = null;
		Method31_a();
		field11_A = null;
		if (base.Seated)
		{
			Method447_B();
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle);
		}
		Type2214_d type2214_d = base.Layout.Method18698_A(type48_A.field650_A);
		if (type48_A.field650_A == "bench_stand" && HasChair)
		{
			Method39_A(field643_A, Anim.Sit, field637_A);
			Method40_A(field645_a, field648_D);
			Method38_A(field638_a);
		}
		else
		{
			Method32_A(type2214_d.field17895_A, true);
			Method34_b(type2214_d.field17896_A);
			Method38_A(field637_A);
		}
	}

	private void Method457_D()
	{
		string text = field633_a;
		field633_a = null;
		field632_A = text;
		field635_A = 0f;
		Method458_A(text, 0.35f);
		while (field631_A.Count > 0 && field631_A[0].field650_A == text)
		{
			Action field651_A = field631_A[0].field651_A;
			field631_A.RemoveAt(0);
			Method454_A(field651_A);
		}
	}

	private void Method458_A(string P_0, float P_1)
	{
		if (P_0 == "bench_stand")
		{
			if (!HasChair || base.Seated)
			{
				Method448_a(P_1);
			}
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle, P_1);
		}
	}

	public override void Virtual_A(float P_0, bool P_1)
	{
		bool flag = base.Mgr.Live && Method455_C();
		Vector3? vector = field634_A;
		if (vector.HasValue)
		{
			Vector3 valueOrDefault = vector.GetValueOrDefault();
			if (!base.InTransition)
			{
				field634_A = null;
				Method453_A(valueOrDefault);
			}
		}
		if (field633_a == null && field631_A.Count > 0 && !flag && !base.InTransition)
		{
			Method456_c();
		}
		if (base.Mgr.Live && field633_a == null && field631_A.Count == 0 && !base.HasPath)
		{
			if (field632_A == "player_counter")
			{
				Method460_B(P_0);
			}
			else
			{
				field11_A = null;
			}
			if (field632_A != "bench_stand" && !base.Busy && !flag)
			{
				field635_A += P_0;
				if (field635_A > 11f)
				{
					field631_A.Add(new Type48_A
					{
						field650_A = "bench_stand",
						field652_A = true
					});
				}
			}
		}
		base.Virtual_A(P_0, P_1);
		Method446_A(P_0);
	}

	private void Method460_B(float P_0)
	{
		Type1279_k type1279_k = Type841_x.Sim?.CounterVisit;
		CustomerActor customerActor = base.Mgr.Method165_a(type1279_k);
		field11_A = ((customerActor != null && !customerActor.HasPath) ? new Vector3?(customerActor.HeadAnchor) : ((Vector3?)null));
		if (type1279_k != null && type1279_k.Phase == VisitPhase.BeingServed && !type1279_k.ServedByKasir)
		{
			field635_A = 0f;
			base.Rig.Method295_A(Anim.Listen, 0.3f);
			field636_a -= P_0;
			if (field636_a <= 0f)
			{
				field636_a = 3.4f + 2.2f * (float)Type841_x.field7594_A.NextDouble();
				base.Rig.Method296_A(Anim.Talk, 1.9f, 0.22f);
			}
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle, 0.3f);
			field636_a = 0.6f;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(15)
		{
			new MethodInfo(Type49_a.field653_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field654_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field655_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field656_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field657_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field658_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field659_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field660_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "keep", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field661_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field662_e, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field663_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field664_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type49_a.field665_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field666_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type49_a.field667_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type49_a.field653_A && P_1.Count == 0)
		{
			Method443_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field654_a && P_1.Count == 0)
		{
			Method444_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field655_B && P_1.Count == 1)
		{
			Method446_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field656_b && P_1.Count == 0)
		{
			Method447_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field657_C && P_1.Count == 1)
		{
			Method448_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field658_c && P_1.Count == 1)
		{
			Method449_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field659_D && P_1.Count == 0)
		{
			Method450_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field660_d && P_1.Count == 1)
		{
			Method452_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field661_E && P_1.Count == 1)
		{
			Method453_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field662_e && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method455_C());
			return true;
		}
		if (method == Type49_a.field663_F && P_1.Count == 0)
		{
			Method456_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field664_f && P_1.Count == 0)
		{
			Method457_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field665_G && P_1.Count == 2)
		{
			Method458_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field666_g && P_1.Count == 2)
		{
			Virtual_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type49_a.field667_H && P_1.Count == 1)
		{
			Method460_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type49_a.field653_A)
		{
			return true;
		}
		if (method == Type49_a.field654_a)
		{
			return true;
		}
		if (method == Type49_a.field655_B)
		{
			return true;
		}
		if (method == Type49_a.field656_b)
		{
			return true;
		}
		if (method == Type49_a.field657_C)
		{
			return true;
		}
		if (method == Type49_a.field658_c)
		{
			return true;
		}
		if (method == Type49_a.field659_D)
		{
			return true;
		}
		if (method == Type49_a.field660_d)
		{
			return true;
		}
		if (method == Type49_a.field661_E)
		{
			return true;
		}
		if (method == Type49_a.field662_e)
		{
			return true;
		}
		if (method == Type49_a.field663_F)
		{
			return true;
		}
		if (method == Type49_a.field664_f)
		{
			return true;
		}
		if (method == Type49_a.field665_G)
		{
			return true;
		}
		if (method == Type49_a.field666_g)
		{
			return true;
		}
		if (method == Type49_a.field667_H)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type50_B.field672_C)
		{
			field632_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type50_B.field673_c)
		{
			field633_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type50_B.field674_D)
		{
			field635_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type50_B.field675_d)
		{
			field636_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type50_B.field676_E)
		{
			field641_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type50_B.field677_e)
		{
			field642_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type50_B.field678_F)
		{
			field644_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type50_B.field679_f)
		{
			field645_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type50_B.field680_G)
		{
			field646_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type50_B.field681_g)
		{
			field647_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type50_B.field682_H)
		{
			field648_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type50_B.field683_h)
		{
			field649_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type50_B.field668_A)
		{
			from = HasOrders;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type50_B.field669_a)
		{
			from = AtCounter;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type50_B.field670_B)
		{
			value = VariantUtils.CreateFrom<string>(AtMarker);
			return true;
		}
		if (name == Type50_B.field671_b)
		{
			from = HasChair;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type50_B.field672_C)
		{
			value = VariantUtils.CreateFrom(in field632_A);
			return true;
		}
		if (name == Type50_B.field673_c)
		{
			value = VariantUtils.CreateFrom(in field633_a);
			return true;
		}
		if (name == Type50_B.field674_D)
		{
			value = VariantUtils.CreateFrom(in field635_A);
			return true;
		}
		if (name == Type50_B.field675_d)
		{
			value = VariantUtils.CreateFrom(in field636_a);
			return true;
		}
		if (name == Type50_B.field676_E)
		{
			value = VariantUtils.CreateFrom(in field641_A);
			return true;
		}
		if (name == Type50_B.field677_e)
		{
			value = VariantUtils.CreateFrom(in field642_a);
			return true;
		}
		if (name == Type50_B.field678_F)
		{
			value = VariantUtils.CreateFrom(in field644_A);
			return true;
		}
		if (name == Type50_B.field679_f)
		{
			value = VariantUtils.CreateFrom(in field645_a);
			return true;
		}
		if (name == Type50_B.field680_G)
		{
			value = VariantUtils.CreateFrom(in field646_C);
			return true;
		}
		if (name == Type50_B.field681_g)
		{
			value = VariantUtils.CreateFrom(in field647_c);
			return true;
		}
		if (name == Type50_B.field682_H)
		{
			value = VariantUtils.CreateFrom(in field648_D);
			return true;
		}
		if (name == Type50_B.field683_h)
		{
			value = VariantUtils.CreateFrom(in field649_d);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type50_B.field672_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type50_B.field673_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type50_B.field674_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type50_B.field675_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type50_B.field676_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type50_B.field677_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type50_B.field678_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type50_B.field679_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type50_B.field680_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type50_B.field681_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type50_B.field682_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type50_B.field683_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type50_B.field668_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type50_B.field669_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type50_B.field670_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type50_B.field671_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type50_B.field672_C, Variant.From(in field632_A));
		P_0.AddProperty(Type50_B.field673_c, Variant.From(in field633_a));
		P_0.AddProperty(Type50_B.field674_D, Variant.From(in field635_A));
		P_0.AddProperty(Type50_B.field675_d, Variant.From(in field636_a));
		P_0.AddProperty(Type50_B.field676_E, Variant.From(in field641_A));
		P_0.AddProperty(Type50_B.field677_e, Variant.From(in field642_a));
		P_0.AddProperty(Type50_B.field678_F, Variant.From(in field644_A));
		P_0.AddProperty(Type50_B.field679_f, Variant.From(in field645_a));
		P_0.AddProperty(Type50_B.field680_G, Variant.From(in field646_C));
		P_0.AddProperty(Type50_B.field681_g, Variant.From(in field647_c));
		P_0.AddProperty(Type50_B.field682_H, Variant.From(in field648_D));
		P_0.AddProperty(Type50_B.field683_h, Variant.From(in field649_d));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type50_B.field672_C, out var value))
		{
			field632_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type50_B.field673_c, out var value2))
		{
			field633_a = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type50_B.field674_D, out var value3))
		{
			field635_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type50_B.field675_d, out var value4))
		{
			field636_a = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type50_B.field676_E, out var value5))
		{
			field641_A = value5.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type50_B.field677_e, out var value6))
		{
			field642_a = value6.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type50_B.field678_F, out var value7))
		{
			field644_A = value7.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type50_B.field679_f, out var value8))
		{
			field645_a = value8.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type50_B.field680_G, out var value9))
		{
			field646_C = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type50_B.field681_g, out var value10))
		{
			field647_c = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type50_B.field682_H, out var value11))
		{
			field648_D = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type50_B.field683_h, out var value12))
		{
			field649_d = value12.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method470_d()
	{
		Method448_a(0.4f);
	}
}
