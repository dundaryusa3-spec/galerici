using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_L;
using Recovered_a;
using Recovered_b;
using Recovered_d;
using ServisJaya;

namespace Recovered_A;

[ScriptPath("res://src/Actors/ActorManager.cs")]
public class ActorManager : Node3D
{
	public class Type19_A : MethodName
	{
		public static readonly StringName field262_A = "Setup";

		public static readonly StringName field263_a = "PlayerWalkTo";

		public static readonly StringName field264_B = "TechActor";

		public static readonly StringName field265_b = "PlayerComesFrom";

		public static readonly StringName field266_C = "PlaceOwner";

		public static readonly StringName field267_c = "SpawnExtra";

		public static readonly StringName field268_D = "RemoveExtra";

		public static readonly StringName field269_d = "OwnsUpgrade";

		public static readonly StringName field270_E = "_ExitTree";

		public static readonly StringName field271_e = "Subscribe";

		public static readonly StringName field272_F = "Unsubscribe";

		public static readonly StringName field273_f = "_Process";

		public static readonly StringName field274_G = "Detach";

		public static readonly StringName field275_g = "AddActor";

		public static readonly StringName field276_H = "SpawnPlayer";

		public static readonly StringName field277_h = "SpawnOwner";

		public static readonly StringName field278_I = "EnsureStaff";

		public static readonly StringName field279_i = "SpawnAmbientCast";

		public static readonly StringName field280_J = "OnStaffSpoke";

		public static readonly StringName field281_j = "OnUpgradePurchased";

		public static readonly StringName field282_K = "OnOvertime";

		public static readonly StringName field283_k = "OnNight";

		public static readonly StringName field284_L = "OnAbsen";

		public static readonly StringName field285_l = "OnDayStarted";

		public static readonly StringName field286_M = "OnMinuteTick";

		public static readonly StringName field287_m = "Resync";

		public static readonly StringName field288_N = "OnShopShown";

		public static readonly StringName field289_n = "GroundHeight";

		public static readonly StringName field290_O = "ResolveStandPoint";

		public static readonly StringName field291_o = "StandFree";

		public static readonly StringName field292_P = "SpotClear";

		public static readonly StringName field293_p = "AssistantHasJob";

		public static readonly StringName field294_Q = "TechHasJob";

		public static readonly StringName field295_q = "TechStandsAt";

		public static readonly StringName field296_R = "RefreshProjection";

		public static readonly StringName field297_r = "ToScreen";

		public static readonly StringName field298_S = "ScreenRect";

		public static readonly StringName field299_s = "PickActor";
	}

	public class Type20_a : PropertyName
	{
		public static readonly StringName field300_A = "Shop";

		public static readonly StringName field301_a = "Live";

		public static readonly StringName field302_B = "Loft";

		public static readonly StringName field303_b = "Owner";

		public static readonly StringName field304_C = "Player";

		public static readonly StringName field305_c = "Kasir";

		public static readonly StringName field306_D = "Asisten";

		public static readonly StringName field307_d = "Audible";

		public static readonly StringName field308_E = "Bubbles";

		public static readonly StringName field309_e = "PixelsPerMetre";

		public static readonly StringName field310_F = "_arriveAt";

		public static readonly StringName field311_f = "_bubbles";

		public static readonly StringName field312_G = "_doorOut";

		public static readonly StringName field313_g = "_doorIn";

		public static readonly StringName field314_H = "_ready";

		public static readonly StringName field315_h = "_subscribed";

		public static readonly StringName field316_I = "_detached";

		public static readonly StringName field317_i = "_wasActive";

		public static readonly StringName field318_J = "_lastMinuteFrame";

		public static readonly StringName field319_j = "_so";

		public static readonly StringName field320_K = "_sx";

		public static readonly StringName field321_k = "_sy";

		public static readonly StringName field322_L = "_sz";

		public static readonly StringName field323_l = "_projOk";

		public static readonly StringName field324_M = "_projLinear";

		public static readonly StringName field325_m = "_projFrame";
	}

	public class Type21_B : SignalName
	{
	}

	[CompilerGenerated]
	private ShopScene field234_A;

	[CompilerGenerated]
	private static bool field235_A = Type1045_v.Active && Type1045_v.Fast;

	[CompilerGenerated]
	private bool field236_a;

	[CompilerGenerated]
	private bool field237_B;

	[CompilerGenerated]
	private LoftOwnerActor field238_A;

	[CompilerGenerated]
	private Type47_w field239_A;

	[CompilerGenerated]
	private Type52_X field240_A;

	private readonly Dictionary<string, Type56_x> field241_A = new Dictionary<string, Type56_x>();

	private string field242_A;

	private readonly List<Actor> field243_A = new List<Actor>();

	private readonly List<CustomerActor> field244_A = new List<CustomerActor>();

	private readonly Dictionary<Type1279_k, CustomerActor> field245_A = new Dictionary<Type1279_k, CustomerActor>();

	private readonly List<Actor> field246_a = new List<Actor>();

	private ActorBubbles field247_A;

	private Vector3 field248_A;

	private Vector3 field249_a;

	private bool field250_b;

	private bool field251_C;

	private bool field252_c;

	private bool field253_D = true;

	private ulong field254_A = ulong.MaxValue;

	private Vector2 field255_A;

	private Vector2 field256_a;

	private Vector2 field257_B;

	private Vector2 field258_b;

	private bool field259_d;

	private bool field260_E;

	private ulong field261_a = ulong.MaxValue;

	public ShopScene Shop
	{
		[CompilerGenerated]
		get
		{
			return field234_A;
		}
		[CompilerGenerated]
		private set
		{
			field234_A = value;
		}
	}

	public static bool InstantPlayer
	{
		[CompilerGenerated]
		get
		{
			return field235_A;
		}
		[CompilerGenerated]
		set
		{
			field235_A = value;
		}
	}

	public bool Live
	{
		[CompilerGenerated]
		get
		{
			return field236_a;
		}
		[CompilerGenerated]
		private set
		{
			field236_a = value;
		}
	}

	public bool Loft
	{
		[CompilerGenerated]
		get
		{
			return field237_B;
		}
		[CompilerGenerated]
		private set
		{
			field237_B = value;
		}
	}

	public new LoftOwnerActor Owner
	{
		[CompilerGenerated]
		get
		{
			return field238_A;
		}
		[CompilerGenerated]
		private set
		{
			field238_A = value;
		}
	}

	public Type47_w Player
	{
		[CompilerGenerated]
		get
		{
			return field239_A;
		}
		[CompilerGenerated]
		private set
		{
			field239_A = value;
		}
	}

	public Type52_X Kasir
	{
		[CompilerGenerated]
		get
		{
			return field240_A;
		}
		[CompilerGenerated]
		private set
		{
			field240_A = value;
		}
	}

	public Type56_x Asisten => Method158_A("asisten");

	public IReadOnlyList<Actor> Actors => field243_A;

	public IReadOnlyList<CustomerActor> Customers => field244_A;

	public bool Audible
	{
		get
		{
			if ((Live || Loft) && Shop != null)
			{
				return Shop.Active;
			}
			return false;
		}
	}

	public ActorBubbles Bubbles => field247_A;

	public float PixelsPerMetre
	{
		get
		{
			Method206_G();
			if (!field259_d || !field260_E)
			{
				return 100f;
			}
			return field257_B.Length();
		}
	}

	public void Method140_A(ShopScene P_0)
	{
		Shop = P_0;
		if (P_0?.Layout == null)
		{
			return;
		}
		if (P_0.IsLoft)
		{
			Loft = true;
			field248_A = (field249_a = P_0.Layout.Method18698_A("door_in").field17895_A);
			if (Type841_x.Sim != null && Type841_x.Loft == P_0)
			{
				Method177_b();
			}
			field250_b = true;
			return;
		}
		Vector3 field17895_A = P_0.Layout.Method18698_A("door_out").field17895_A;
		Vector3 field17895_A2 = P_0.Layout.Method18698_A("door_in").field17895_A;
		field248_A = field17895_A;
		field249_a = field17895_A2;
		Live = Type841_x.Sim != null && (Type841_x.Shop == P_0 || Type841_x.Shop == null);
		if (Live)
		{
			Type841_x.Sim.ActorsAttached = true;
			Method170_A();
			Method176_B();
			Method178_A(false);
			foreach (Type1279_k visit in Type841_x.Sim.Visits)
			{
				Method180_A(visit, true);
			}
			if (Type841_x.Root?.HudLayer != null)
			{
				field247_A = new ActorBubbles
				{
					Name = "ActorBubbles"
				};
				field247_A.Method70_A(this);
				Type841_x.Root.HudLayer.AddChild(field247_A, forceReadableName: false, InternalMode.Disabled);
				Type841_x.Root.HudLayer.MoveChild(field247_A, 0);
			}
		}
		else
		{
			Method181_C();
		}
		field250_b = true;
	}

	public Vector3? Method141_A(Type1279_k P_0)
	{
		if (P_0 != null && field245_A.TryGetValue(P_0, out var value) && GodotObject.IsInstanceValid(value))
		{
			return value.HeadAnchor;
		}
		return null;
	}

	public void Method142_A(string P_0, Action P_1)
	{
		if (Loft)
		{
			if (Owner == null || !GodotObject.IsInstanceValid(Owner))
			{
				Method175_A(P_1);
			}
			else if (InstantPlayer)
			{
				Owner.Method377_A(P_0);
				Method175_A(P_1);
			}
			else
			{
				Owner.Method378_A(P_0, P_1);
			}
		}
		else if (Player == null || !GodotObject.IsInstanceValid(Player) || !Live || Shop?.Layout == null)
		{
			Method175_A(P_1);
		}
		else if (InstantPlayer)
		{
			Player.Method449_A(P_0);
			Method175_A(P_1);
		}
		else
		{
			Player.Method451_A(P_0, P_1);
		}
	}

	public void Method143_A(Vector3 P_0)
	{
		if (Loft)
		{
			if (Owner != null && GodotObject.IsInstanceValid(Owner) && !InstantPlayer)
			{
				Owner.Method379_A(P_0);
			}
		}
		else if (Player != null && GodotObject.IsInstanceValid(Player) && Live && !InstantPlayer)
		{
			Player.Method453_A(P_0);
		}
	}

	public Type1279_k Method144_A(Vector2 P_0)
	{
		if (!(Method210_A(P_0, true) is CustomerActor customerActor))
		{
			return null;
		}
		return customerActor.Visit;
	}

	public Type56_x Method158_A(string P_0)
	{
		if (P_0 == null || !field241_A.TryGetValue(P_0, out var value) || !GodotObject.IsInstanceValid(value))
		{
			return null;
		}
		return value;
	}

	public void Method162_a(string P_0)
	{
		field242_A = ((P_0 != null && Shop?.Layout != null && Shop.Layout.Method18699_a(P_0)) ? P_0 : null);
		if (field242_A != null && Player != null && GodotObject.IsInstanceValid(Player))
		{
			Player.Method449_A(field242_A);
		}
	}

	public void Method163_B(string P_0)
	{
		if (Loft && Shop?.Layout != null && Shop.Layout.Method18699_a(P_0))
		{
			if (Owner == null || !GodotObject.IsInstanceValid(Owner))
			{
				Method177_b();
			}
			Owner?.Method377_A(P_0);
		}
	}

	public CustomerActor Method165_a(Type1279_k P_0)
	{
		if (P_0 == null || !field245_A.TryGetValue(P_0, out var value) || !GodotObject.IsInstanceValid(value))
		{
			return null;
		}
		return value;
	}

	public Actor Method166_A(string P_0, int P_1, Vector3 P_2, float P_3, string P_4 = "")
	{
		Actor actor = new Actor
		{
			Name = "Extra" + P_1,
			field3_A = P_4
		};
		Method174_A(actor, P_0, P_1, P_2, P_3);
		return actor;
	}

	public void Method167_A(Actor P_0)
	{
		if (P_0 != null && field243_A.Contains(P_0))
		{
			P_0.Method29_a(0.01f);
		}
	}

	public bool Method168_b(string P_0)
	{
		if (Type841_x.Sim != null)
		{
			return Type841_x.Sim.Method12350_aK(P_0);
		}
		return false;
	}

	public override void _ExitTree()
	{
		Method171_a();
		if (field247_A != null && GodotObject.IsInstanceValid(field247_A))
		{
			field247_A.QueueFree();
		}
		field247_A = null;
		if (Live && Type841_x.Sim != null && (Type841_x.Shop == Shop || Type841_x.Shop == null))
		{
			Type841_x.Sim.ActorsAttached = false;
		}
	}

	private void Method170_A()
	{
		if (!field251_C)
		{
			field251_C = true;
			Type814_X.A(Method182_B);
			Type814_X.B(Method183_b);
			Type814_X.C(Method184_C);
			Type814_X.A(Method185_A);
			Type814_X.A(Method186_A);
			Type814_X.B(Method187_C);
			Type814_X.B(Method191_A);
			Type814_X.J(Method188_c);
			Type814_X.B(Method190_d);
			Type814_X.A((Action<float>)Method192_A);
			Type814_X.F(Method189_D);
		}
	}

	private void Method171_a()
	{
		if (field251_C)
		{
			field251_C = false;
			Type814_X.a(Method182_B);
			Type814_X.b(Method183_b);
			Type814_X.c(Method184_C);
			Type814_X.a(Method185_A);
			Type814_X.a(Method186_A);
			Type814_X.b(Method187_C);
			Type814_X.b(Method191_A);
			Type814_X.j(Method188_c);
			Type814_X.b(Method190_d);
			Type814_X.a((Action<float>)Method192_A);
			Type814_X.f(Method189_D);
		}
	}

	public override void _Process(double P_0)
	{
		if (!field250_b || Shop == null)
		{
			return;
		}
		float num = (float)P_0;
		bool active = Shop.Active;
		float num2 = 1f;
		float num3 = 1f;
		if (Loft)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim == null || !active)
			{
				return;
			}
			num3 = (sim.DayActive ? Mathf.Max(1f, sim.Speed) : 1f);
			if (Type1553_c.Showing)
			{
				num3 = 0f;
			}
		}
		else if (Live)
		{
			Type1218_G sim2 = Type841_x.Sim;
			if (sim2 == null)
			{
				return;
			}
			if (field252_c)
			{
				field252_c = false;
				sim2.ActorsAttached = true;
				Method193_E();
			}
			if (active && !field253_D)
			{
				Method194_e();
			}
			field253_D = active;
			if (sim2.InBench)
			{
				num2 = (num3 = 0.35f);
			}
			else if (sim2.DayActive)
			{
				num2 = sim2.Speed;
				num3 = Mathf.Max(1f, sim2.Speed);
			}
			if (Type1553_c.Showing)
			{
				num2 = (num3 = 0f);
			}
		}
		for (int i = 0; i < field243_A.Count; i++)
		{
			Actor actor = field243_A[i];
			float num4 = num;
			bool flag = ((actor is Type47_w || actor is LoftOwnerActor) ? true : false);
			actor.Virtual_A(num4 * (flag ? num3 : num2), active);
			if (actor.Removing && actor.Alpha <= 0.01f)
			{
				field246_a.Add(actor);
			}
		}
		if (field246_a.Count <= 0)
		{
			return;
		}
		foreach (Actor item in field246_a)
		{
			Method173_a(item);
		}
		field246_a.Clear();
	}

	private void Method173_a(Actor P_0)
	{
		field243_A.Remove(P_0);
		if (P_0 is CustomerActor customerActor)
		{
			field244_A.Remove(customerActor);
			if (customerActor.Visit != null && field245_A.TryGetValue(customerActor.Visit, out var value) && value == customerActor)
			{
				field245_A.Remove(customerActor.Visit);
			}
		}
		if (P_0 == Kasir)
		{
			Kasir = null;
		}
		if (P_0 is Type56_x type56_x && field241_A.TryGetValue(type56_x.Def.Id, out var value2) && value2 == type56_x)
		{
			field241_A.Remove(type56_x.Def.Id);
		}
		if (P_0 == Player)
		{
			Player = null;
		}
		if (P_0 == Owner)
		{
			Owner = null;
		}
		field247_A?.Method75_A(P_0);
		if (GodotObject.IsInstanceValid(P_0))
		{
			P_0.QueueFree();
		}
	}

	private void Method174_A(Actor P_0, string P_1, int P_2, Vector3 P_3, float P_4)
	{
		AddChild(P_0, forceReadableName: false, InternalMode.Disabled);
		P_3.Y = Method196_a(P_3);
		P_0.Method21_A(this, P_1, P_2, P_3, P_4);
		field243_A.Add(P_0);
	}

	private static void Method175_A(Action P_0)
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

	private void Method176_B()
	{
		Type2214_d type2214_d = Shop.Layout.Method18698_A("bench_stand");
		Player = new Type47_w
		{
			Name = "Player"
		};
		Method174_A(Player, "res://assets/models/chars/char_tech.glb", 1001, type2214_d.field17895_A, type2214_d.field17896_A);
		Player.Method443_A();
		Player.Method449_A("bench_stand");
	}

	private void Method177_b()
	{
		Type2214_d type2214_d = Shop.Layout.Method18698_A("stairs_spot");
		Owner = new LoftOwnerActor
		{
			Name = "Owner"
		};
		Method174_A(Owner, "res://assets/models/chars/char_tech.glb", 1001, type2214_d.field17895_A, type2214_d.field17896_A);
		Owner.Method375_A();
		Owner.Method377_A("stairs_spot");
	}

	private void Method178_A(bool P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		if (!sim.KasirOnDuty && sim.KasirHired && Kasir != null)
		{
			Method173_a(Kasir);
		}
		if (sim.KasirOnDuty && Kasir == null)
		{
			Kasir = new Type52_X
			{
				Name = "Kasir"
			};
			Type2214_d type2214_d = Shop.Layout.Method18698_A(P_0 ? "door_in" : "kasir_stand");
			Method174_A(Kasir, "res://assets/models/chars/char_kasir.glb", 2002, type2214_d.field17895_A, type2214_d.field17896_A);
			Kasir.Method476_A(P_0);
		}
		Type1198_z[] field12087_A = Type1202_b.field12087_A;
		foreach (Type1198_z type1198_z in field12087_A)
		{
			if (!sim.Method12268_A(type1198_z))
			{
				Type56_x type56_x = Method158_A(type1198_z.Id);
				if (type56_x != null)
				{
					Method173_a(type56_x);
				}
			}
			else if (Method158_A(type1198_z.Id) == null)
			{
				Method179_A(type1198_z, P_0);
			}
		}
	}

	private Type56_x Method179_A(Type1198_z P_0, bool P_1)
	{
		Type56_x type56_x = new Type56_x
		{
			Name = ((P_0.Id == "asisten") ? "Asisten" : ("Teknisi_" + P_0.Id))
		};
		bool flag = P_0.WorkMarker != null && Shop.Layout.Method18699_a(P_0.WorkMarker);
		Type2214_d type2214_d = Shop.Layout.Method18698_A(P_1 ? "door_in" : (flag ? P_0.WorkMarker : "asisten_shelf_front"));
		string text = (Type2049_R.Method17842_A(P_0.Model) ? P_0.Model : "res://assets/models/chars/char_asisten.glb");
		Method174_A(type56_x, text, P_0.Seed, type2214_d.field17895_A, type2214_d.field17896_A);
		field241_A[P_0.Id] = type56_x;
		type56_x.Method499_A(P_1, P_0);
		return type56_x;
	}

	private CustomerActor Method180_A(Type1279_k P_0, bool P_1)
	{
		if (P_0 == null || P_0.Phase == VisitPhase.Gone)
		{
			return null;
		}
		if (field245_A.TryGetValue(P_0, out var value) && GodotObject.IsInstanceValid(value))
		{
			return value;
		}
		CustomerActor customerActor = new CustomerActor
		{
			Name = "Customer" + P_0.Id
		};
		Type2214_d type2214_d = Shop.Layout.Method18698_A(P_0.SpawnMarker ?? "spawn_n");
		Vector3 field17895_A = Shop.Layout.Method18698_A("door_out").field17895_A;
		float num = Mathf.RadToDeg(Mathf.Atan2(field17895_A.X - type2214_d.field17895_A.X, field17895_A.Z - type2214_d.field17895_A.Z));
		string text = P_0.Profile?.Model ?? Type1082_a.field11248_A[0].Model;
		Method174_A(customerActor, text, (P_0.Profile?.Id ?? P_0.Id) * 7919 + 13, type2214_d.field17895_A, num);
		field244_A.Add(customerActor);
		field245_A[P_0] = customerActor;
		customerActor.Method337_A(P_0, P_1);
		return customerActor;
	}

	private void Method181_C()
	{
		Type2220_g layout = Shop.Layout;
		Type2214_d type2214_d = layout.Method18698_A("bench_stand");
		Type47_w type47_w = new Type47_w
		{
			Name = "Player"
		};
		Method174_A(type47_w, "res://assets/models/chars/char_tech.glb", 1001, type2214_d.field17895_A, type2214_d.field17896_A);
		type47_w.Method443_A();
		type47_w.Method449_A("bench_stand");
		Player = type47_w;
		Kasir = new Type52_X
		{
			Name = "Kasir"
		};
		Type2214_d type2214_d2 = layout.Method18698_A("kasir_stand");
		Method174_A(Kasir, "res://assets/models/chars/char_kasir.glb", 2002, type2214_d2.field17895_A, type2214_d2.field17896_A);
		Kasir.Method476_A(false);
		Method179_A(Type1202_b.Yoga, false);
		Type2215_E type2215_E = layout.field17930_A.Find((Type2215_E P_0) => P_0.field17897_A == "seat_4") ?? layout.field17930_A.Find((Type2215_E P_0) => P_0.field17900_a == null);
		if (type2215_E != null)
		{
			Type61_Y type61_Y = new Type61_Y
			{
				Name = "Reader",
				field740_A = Type61_Y.Kind.Reader
			};
			Method174_A(type61_Y, Type1082_a.Method10209_D("kakek")?.Model ?? Type1082_a.field11248_A[0].Model, 4104, type2215_E.field17898_A, type2215_E.field17899_A);
			type61_Y.Rig.field369_A.field347_A = 6f;
			type61_Y.Method27_A(type2215_E, Anim.SitRead);
		}
		Type2214_d type2214_d3 = layout.Method18700_A(0);
		Type61_Y type61_Y2 = new Type61_Y
		{
			Name = "Regular",
			field740_A = Type61_Y.Kind.Talker
		};
		Method174_A(type61_Y2, Type1082_a.Method10209_D("bapak_topi")?.Model ?? Type1082_a.field11248_A[0].Model, 4205, type2214_d3.field17895_A, type2214_d3.field17896_A);
		type61_Y2.field741_A = Kasir;
		Kasir.field684_A = type61_Y2;
		foreach (Actor item in field243_A)
		{
			item.Rig.Method299_a();
		}
	}

	private void Method182_B(Type1279_k P_0)
	{
		if (!field252_c)
		{
			Method180_A(P_0, false);
		}
	}

	private void Method183_b(Type1279_k P_0)
	{
		if (!field252_c)
		{
			Method165_a(P_0)?.Method339_A();
		}
	}

	private void Method184_C(Type1279_k P_0)
	{
		CustomerActor customerActor = Method165_a(P_0);
		if (customerActor != null)
		{
			field245_A.Remove(P_0);
			customerActor.Method348_C();
		}
	}

	private void Method185_A(Type1279_k P_0, string P_1)
	{
		if (!field252_c)
		{
			CustomerActor customerActor = Method165_a(P_0);
			if (customerActor != null)
			{
				customerActor.Method347_a(P_1);
				field247_A?.Method74_A(customerActor, P_1);
			}
		}
	}

	private void Method186_A(string P_0, string P_1)
	{
		if (field252_c)
		{
			return;
		}
		Actor actor = ((P_0 == "kasir") ? Kasir : ((!(P_0 == "player")) ? ((Actor)Method158_A(P_0)) : ((Actor)Player)));
		Actor actor2 = actor;
		if (actor2 != null && GodotObject.IsInstanceValid(actor2))
		{
			if (actor2 is Type52_X type52_X)
			{
				type52_X.Method478_a();
			}
			else if (!actor2.HasPath && actor2.Rig.State != Anim.WorkBench && actor2.Rig.State != Anim.WorkSeated)
			{
				actor2.Rig.Method296_A(Anim.Talk, 2.2f);
			}
			field247_A?.Method74_A(actor2, P_1);
		}
	}

	private void Method187_C(string P_0)
	{
		if (P_0 == "staff_kasir" || Type1202_b.Method11532_a(P_0) != null)
		{
			Method178_A(true);
		}
	}

	private void Method188_c()
	{
		Method178_A(false);
	}

	private void Method189_D()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.NightActive)
		{
			Method178_A(false);
		}
	}

	private void Method190_d()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.DayActive)
		{
			Method178_A(true);
		}
	}

	private void Method191_A(int P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		for (int num = field244_A.Count - 1; num >= 0; num--)
		{
			CustomerActor customerActor = field244_A[num];
			bool flag = false;
			foreach (Type1279_k visit in sim.Visits)
			{
				if (visit == customerActor.Visit)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (customerActor.Visit != null)
				{
					field245_A.Remove(customerActor.Visit);
				}
				customerActor.Method348_C();
			}
		}
		field242_A = null;
		if (Player != null && !InstantPlayer)
		{
			Player.Method450_b();
		}
		Method178_A(false);
	}

	private void Method192_A(float P_0)
	{
		ulong processFrames = Engine.GetProcessFrames();
		if (processFrames == field254_A && !field252_c && Type841_x.Sim != null)
		{
			field252_c = true;
			Type841_x.Sim.ActorsAttached = false;
		}
		field254_A = processFrames;
	}

	private void Method193_E()
	{
		Type1218_G sim = Type841_x.Sim;
		for (int num = field244_A.Count - 1; num >= 0; num--)
		{
			CustomerActor customerActor = field244_A[num];
			bool flag = false;
			foreach (Type1279_k visit in sim.Visits)
			{
				if (visit == customerActor.Visit)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (customerActor.Visit != null)
				{
					field245_A.Remove(customerActor.Visit);
				}
				customerActor.Method348_C();
			}
			else
			{
				customerActor.Method345_b();
			}
		}
		foreach (Type1279_k visit2 in sim.Visits)
		{
			if (Method165_a(visit2) == null)
			{
				Method180_A(visit2, true);
			}
		}
		Method178_A(false);
	}

	private void Method194_e()
	{
		if (Player != null)
		{
			if (field242_A == null && !Player.HasOrders)
			{
				Player.Method449_A("bench_stand");
			}
			field242_A = null;
		}
	}

	public void Method195_c(Type1279_k P_0)
	{
		if (Live && !field252_c)
		{
			Type841_x.Sim?.Method12212_N(P_0);
		}
	}

	public float Method196_a(Vector3 P_0)
	{
		if (Mathf.Abs(field248_A.Y - field249_a.Y) < 0.0001f)
		{
			return field249_a.Y;
		}
		float num = field249_a.X - field248_A.X;
		float num2 = field249_a.Z - field248_A.Z;
		float num3 = num * num + num2 * num2;
		if (num3 < 1E-06f)
		{
			return field249_a.Y;
		}
		float num4 = ((P_0.X - field248_A.X) * num + (P_0.Z - field248_A.Z) * num2) / num3;
		return Mathf.Lerp(field248_A.Y, field249_a.Y, Type46_E.Method434_a(0.35f, 0.65f, num4));
	}

	public void Method197_A(Actor P_0, Vector3 P_1, ref float P_2, ref float P_3, out float P_4, float P_5 = 1f)
	{
		P_4 = 1f;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < field243_A.Count; i++)
		{
			Actor actor = field243_A[i];
			if (actor == P_0 || actor.Seated || actor.Removing || actor.Alpha < 0.3f)
			{
				continue;
			}
			Vector3 pos = actor.Pos;
			float num3 = pos.X - P_1.X;
			float num4 = pos.Z - P_1.Z;
			float num5 = num3 * num3 + num4 * num4;
			if (num5 > 0.54760003f || num5 < 1E-06f)
			{
				continue;
			}
			float num6 = Mathf.Sqrt(num5);
			float num7 = (num3 * P_2 + num4 * P_3) / num6;
			if (!(num7 < 0.2f))
			{
				float num8 = ((num3 * (0f - P_3) + num4 * P_2 >= 0.03f) ? (-1f) : 1f);
				float num9 = (1f - num6 / 0.74f) * num7;
				num += num8 * (0f - P_3) * num9;
				num2 += num8 * P_2 * num9;
				if (num7 > 0.75f && num6 < 0.52f)
				{
					P_4 = Mathf.Min(P_4, Mathf.Clamp(0.3f + 0.7f * (num6 - 0.3f) / 0.22f, 0.3f, 1f));
				}
			}
		}
		if (num == 0f && num2 == 0f)
		{
			return;
		}
		float num10 = P_2 + num * 1.7f * P_5;
		float num11 = P_3 + num2 * 1.7f * P_5;
		float num12 = Mathf.Sqrt(num10 * num10 + num11 * num11);
		if (!(num12 < 0.0001f))
		{
			num10 /= num12;
			num11 /= num12;
			Type2213_D field17938_A = Shop.Layout.field17938_A;
			if (field17938_A == null || !field17938_A.Method18683_a(P_1) || field17938_A.Method18683_a(new Vector3(P_1.X + num10 * 0.28f, 0f, P_1.Z + num11 * 0.28f)))
			{
				P_2 = num10;
				P_3 = num11;
			}
		}
	}

	public Vector3 Method198_A(Actor P_0, Vector3 P_1)
	{
		if (Method199_a(P_0, P_1))
		{
			return P_1;
		}
		Type2213_D field17938_A = Shop.Layout.field17938_A;
		float num = Type46_E.Method438_A(3, P_0.Rig.Seed) * ((float)Math.PI * 2f);
		for (int i = 1; i <= 9; i++)
		{
			float s = num + (float)i * 2.39996f;
			float num2 = 0.52f + 0.07f * (float)(i / 3);
			Vector3 vector = new Vector3(P_1.X + Mathf.Cos(s) * num2, P_1.Y, P_1.Z + Mathf.Sin(s) * num2);
			if ((field17938_A == null || field17938_A.Method18683_a(vector)) && Method199_a(P_0, vector))
			{
				return vector;
			}
		}
		return P_1;
	}

	private bool Method199_a(Actor P_0, Vector3 P_1)
	{
		for (int i = 0; i < field243_A.Count; i++)
		{
			Actor actor = field243_A[i];
			if (actor != P_0 && !actor.Removing)
			{
				Vector3 standPoint = actor.StandPoint;
				float num = standPoint.X - P_1.X;
				float num2 = standPoint.Z - P_1.Z;
				if (num * num + num2 * num2 < 0.2304f)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool Method200_A(Actor P_0, Vector3 P_1, float P_2 = 0.47f)
	{
		float num = P_2 * P_2;
		for (int i = 0; i < field243_A.Count; i++)
		{
			Actor actor = field243_A[i];
			if (actor != P_0 && !actor.Removing && !actor.Seated && !(actor.Alpha < 0.3f))
			{
				Vector3 pos = actor.Pos;
				float num2 = pos.X - P_1.X;
				float num3 = pos.Z - P_1.Z;
				if (num2 * num2 + num3 * num3 < num)
				{
					return false;
				}
			}
		}
		return true;
	}

	public Vector3? Method201_D(Type1279_k P_0)
	{
		if (P_0 != null && P_0.ServedByKasir && Kasir != null)
		{
			return Kasir.HeadAnchor;
		}
		if (Player != null && Player.AtCounter)
		{
			return Player.HeadAnchor;
		}
		if (Kasir != null)
		{
			return Kasir.HeadAnchor;
		}
		Type2216_e type2216_e = Shop.Layout.Method18701_A("counter", 0);
		if (type2216_e != null)
		{
			return type2216_e.field17901_A + new Vector3(0f, 0.25f, 0f);
		}
		return null;
	}

	public bool Method202_F()
	{
		return Method203_c("asisten");
	}

	public bool Method203_c(string P_0)
	{
		Type867_b state = Type841_x.State;
		if (state == null)
		{
			return false;
		}
		List<Type863_A> tickets = state.Tickets;
		for (int i = 0; i < tickets.Count; i++)
		{
			if (tickets[i].ByAssistant && tickets[i].State == TicketState.InRepair && tickets[i].WorkerId == P_0)
			{
				return true;
			}
		}
		return false;
	}

	public bool Method204_B(Actor P_0, Vector3 P_1)
	{
		foreach (KeyValuePair<string, Type56_x> item in field241_A)
		{
			Type56_x value = item.Value;
			if (value != P_0 && GodotObject.IsInstanceValid(value) && !value.Removing)
			{
				Vector3 standPoint = value.StandPoint;
				float num = standPoint.X - P_1.X;
				float num2 = standPoint.Z - P_1.Z;
				if (num * num + num2 * num2 < 0.25f)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<Type2215_E> Method205_f()
	{
		return Shop.Layout.field17930_A;
	}

	private void Method206_G()
	{
		ulong processFrames = Engine.GetProcessFrames();
		if (processFrames == field261_a)
		{
			return;
		}
		field261_a = processFrames;
		Camera3D camera3D = Shop?.Camera;
		field259_d = camera3D != null && GodotObject.IsInstanceValid(camera3D) && camera3D.IsInsideTree();
		if (field259_d)
		{
			field260_E = camera3D.Projection == Camera3D.ProjectionType.Orthogonal;
			if (field260_E)
			{
				field255_A = Shop.Method18765_A(Vector3.Zero);
				field256_a = Shop.Method18765_A(Vector3.Right) - field255_A;
				field257_B = Shop.Method18765_A(Vector3.Up) - field255_A;
				field258_b = Shop.Method18765_A(Vector3.Back) - field255_A;
			}
		}
	}

	public Vector2 Method207_B(Vector3 P_0)
	{
		Method206_G();
		if (!field259_d)
		{
			return new Vector2(-9999f, -9999f);
		}
		if (!field260_E)
		{
			return Shop.Method18765_A(P_0);
		}
		return field255_A + field256_a * P_0.X + field257_B * P_0.Y + field258_b * P_0.Z;
	}

	public Rect2 Method209_B(Actor P_0)
	{
		Vector3 pos = P_0.Pos;
		float topHeight = P_0.TopHeight;
		float num = 0.27f * P_0.Rig.field368_A.field609_A;
		Vector2 vector = Method207_B(pos);
		Vector2 vector2 = Method207_B(new Vector3(pos.X, pos.Y + topHeight, pos.Z));
		float num2 = num * (field260_E ? (Mathf.Max(field256_a.Length(), field258_b.Length()) * 1.15f) : 80f);
		float num3 = Mathf.Min(vector.X, vector2.X) - num2;
		float num4 = Mathf.Max(vector.X, vector2.X) + num2;
		float num5 = Mathf.Min(vector.Y, vector2.Y);
		float num6 = Mathf.Max(vector.Y, vector2.Y) + num2 * 0.35f;
		return new Rect2(num3, num5, num4 - num3, num6 - num5);
	}

	public Actor Method210_A(Vector2 P_0, bool P_1 = false)
	{
		if (Shop?.Camera == null || !Shop.Active)
		{
			return null;
		}
		Method206_G();
		if (!field259_d)
		{
			return null;
		}
		Vector3 with = -Shop.Camera.GlobalTransform.Basis.Z;
		Actor result = null;
		float num = float.MaxValue;
		for (int i = 0; i < field243_A.Count; i++)
		{
			Actor actor = field243_A[i];
			if (!actor.Removing && !(actor.Alpha < 0.4f) && (!P_1 || actor is CustomerActor) && Method209_B(actor).Grow(4f).HasPoint(P_0))
			{
				float num2 = actor.Pos.Dot(with);
				if (num2 < num)
				{
					num = num2;
					result = actor;
				}
			}
		}
		return result;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(38)
		{
			new MethodInfo(Type19_A.field262_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "shop", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type19_A.field263_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "worldPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field264_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field265_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field266_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field267_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "modelPath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field268_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type19_A.field269_d, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field270_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field271_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field272_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field273_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field274_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type19_A.field275_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "modelPath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field276_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field277_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field278_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "walkIn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field279_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field280_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "who", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "line", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field281_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field282_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field283_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field284_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field285_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field286_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "minute", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field287_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field288_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field289_n, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field290_O, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "self", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "desired", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field291_o, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "self", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field292_P, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "self", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field293_p, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field294_Q, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field295_q, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "self", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field296_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type19_A.field297_r, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type19_A.field298_S, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type19_A.field299_s, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screenPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "customersOnly", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type19_A.field262_A && P_1.Count == 1)
		{
			Method140_A(VariantUtils.ConvertTo<ShopScene>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field263_a && P_1.Count == 1)
		{
			Method143_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field264_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type56_x>(Method158_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type19_A.field265_b && P_1.Count == 1)
		{
			Method162_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field266_C && P_1.Count == 1)
		{
			Method163_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field267_c && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Actor>(Method166_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<string>(in P_1[4])));
			return true;
		}
		if (method == Type19_A.field268_D && P_1.Count == 1)
		{
			Method167_A(VariantUtils.ConvertTo<Actor>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field269_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method168_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type19_A.field270_E && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field271_e && P_1.Count == 0)
		{
			Method170_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field272_F && P_1.Count == 0)
		{
			Method171_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field273_f && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field274_G && P_1.Count == 1)
		{
			Method173_a(VariantUtils.ConvertTo<Actor>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field275_g && P_1.Count == 5)
		{
			Method174_A(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Vector3>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field276_H && P_1.Count == 0)
		{
			Method176_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field277_h && P_1.Count == 0)
		{
			Method177_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field278_I && P_1.Count == 1)
		{
			Method178_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field279_i && P_1.Count == 0)
		{
			Method181_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field280_J && P_1.Count == 2)
		{
			Method186_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field281_j && P_1.Count == 1)
		{
			Method187_C(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field282_K && P_1.Count == 0)
		{
			Method188_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field283_k && P_1.Count == 0)
		{
			Method189_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field284_L && P_1.Count == 0)
		{
			Method190_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field285_l && P_1.Count == 1)
		{
			Method191_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field286_M && P_1.Count == 1)
		{
			Method192_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field287_m && P_1.Count == 0)
		{
			Method193_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field288_N && P_1.Count == 0)
		{
			Method194_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field289_n && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method196_a(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type19_A.field290_O && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method198_A(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type19_A.field291_o && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method199_a(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type19_A.field292_P && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method200_A(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type19_A.field293_p && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method202_F());
			return true;
		}
		if (method == Type19_A.field294_Q && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method203_c(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type19_A.field295_q && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method204_B(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type19_A.field296_R && P_1.Count == 0)
		{
			Method206_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type19_A.field297_r && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method207_B(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type19_A.field298_S && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method209_B(VariantUtils.ConvertTo<Actor>(in P_1[0])));
			return true;
		}
		if (method == Type19_A.field299_s && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Actor>(Method210_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type19_A.field262_A)
		{
			return true;
		}
		if (method == Type19_A.field263_a)
		{
			return true;
		}
		if (method == Type19_A.field264_B)
		{
			return true;
		}
		if (method == Type19_A.field265_b)
		{
			return true;
		}
		if (method == Type19_A.field266_C)
		{
			return true;
		}
		if (method == Type19_A.field267_c)
		{
			return true;
		}
		if (method == Type19_A.field268_D)
		{
			return true;
		}
		if (method == Type19_A.field269_d)
		{
			return true;
		}
		if (method == Type19_A.field270_E)
		{
			return true;
		}
		if (method == Type19_A.field271_e)
		{
			return true;
		}
		if (method == Type19_A.field272_F)
		{
			return true;
		}
		if (method == Type19_A.field273_f)
		{
			return true;
		}
		if (method == Type19_A.field274_G)
		{
			return true;
		}
		if (method == Type19_A.field275_g)
		{
			return true;
		}
		if (method == Type19_A.field276_H)
		{
			return true;
		}
		if (method == Type19_A.field277_h)
		{
			return true;
		}
		if (method == Type19_A.field278_I)
		{
			return true;
		}
		if (method == Type19_A.field279_i)
		{
			return true;
		}
		if (method == Type19_A.field280_J)
		{
			return true;
		}
		if (method == Type19_A.field281_j)
		{
			return true;
		}
		if (method == Type19_A.field282_K)
		{
			return true;
		}
		if (method == Type19_A.field283_k)
		{
			return true;
		}
		if (method == Type19_A.field284_L)
		{
			return true;
		}
		if (method == Type19_A.field285_l)
		{
			return true;
		}
		if (method == Type19_A.field286_M)
		{
			return true;
		}
		if (method == Type19_A.field287_m)
		{
			return true;
		}
		if (method == Type19_A.field288_N)
		{
			return true;
		}
		if (method == Type19_A.field289_n)
		{
			return true;
		}
		if (method == Type19_A.field290_O)
		{
			return true;
		}
		if (method == Type19_A.field291_o)
		{
			return true;
		}
		if (method == Type19_A.field292_P)
		{
			return true;
		}
		if (method == Type19_A.field293_p)
		{
			return true;
		}
		if (method == Type19_A.field294_Q)
		{
			return true;
		}
		if (method == Type19_A.field295_q)
		{
			return true;
		}
		if (method == Type19_A.field296_R)
		{
			return true;
		}
		if (method == Type19_A.field297_r)
		{
			return true;
		}
		if (method == Type19_A.field298_S)
		{
			return true;
		}
		if (method == Type19_A.field299_s)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type20_a.field300_A)
		{
			Shop = VariantUtils.ConvertTo<ShopScene>(in value);
			return true;
		}
		if (name == Type20_a.field301_a)
		{
			Live = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field302_B)
		{
			Loft = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field303_b)
		{
			Owner = VariantUtils.ConvertTo<LoftOwnerActor>(in value);
			return true;
		}
		if (name == Type20_a.field304_C)
		{
			Player = VariantUtils.ConvertTo<Type47_w>(in value);
			return true;
		}
		if (name == Type20_a.field305_c)
		{
			Kasir = VariantUtils.ConvertTo<Type52_X>(in value);
			return true;
		}
		if (name == Type20_a.field310_F)
		{
			field242_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type20_a.field311_f)
		{
			field247_A = VariantUtils.ConvertTo<ActorBubbles>(in value);
			return true;
		}
		if (name == Type20_a.field312_G)
		{
			field248_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type20_a.field313_g)
		{
			field249_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type20_a.field314_H)
		{
			field250_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field315_h)
		{
			field251_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field316_I)
		{
			field252_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field317_i)
		{
			field253_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field318_J)
		{
			field254_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type20_a.field319_j)
		{
			field255_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type20_a.field320_K)
		{
			field256_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type20_a.field321_k)
		{
			field257_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type20_a.field322_L)
		{
			field258_b = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type20_a.field323_l)
		{
			field259_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field324_M)
		{
			field260_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type20_a.field325_m)
		{
			field261_a = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type20_a.field300_A)
		{
			value = VariantUtils.CreateFrom<ShopScene>(Shop);
			return true;
		}
		bool from;
		if (name == Type20_a.field301_a)
		{
			from = Live;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type20_a.field302_B)
		{
			from = Loft;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type20_a.field303_b)
		{
			value = VariantUtils.CreateFrom<LoftOwnerActor>(Owner);
			return true;
		}
		if (name == Type20_a.field304_C)
		{
			value = VariantUtils.CreateFrom<Type47_w>(Player);
			return true;
		}
		if (name == Type20_a.field305_c)
		{
			value = VariantUtils.CreateFrom<Type52_X>(Kasir);
			return true;
		}
		if (name == Type20_a.field306_D)
		{
			value = VariantUtils.CreateFrom<Type56_x>(Asisten);
			return true;
		}
		if (name == Type20_a.field307_d)
		{
			from = Audible;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type20_a.field308_E)
		{
			value = VariantUtils.CreateFrom<ActorBubbles>(Bubbles);
			return true;
		}
		if (name == Type20_a.field309_e)
		{
			value = VariantUtils.CreateFrom<float>(PixelsPerMetre);
			return true;
		}
		if (name == Type20_a.field310_F)
		{
			value = VariantUtils.CreateFrom(in field242_A);
			return true;
		}
		if (name == Type20_a.field311_f)
		{
			value = VariantUtils.CreateFrom(in field247_A);
			return true;
		}
		if (name == Type20_a.field312_G)
		{
			value = VariantUtils.CreateFrom(in field248_A);
			return true;
		}
		if (name == Type20_a.field313_g)
		{
			value = VariantUtils.CreateFrom(in field249_a);
			return true;
		}
		if (name == Type20_a.field314_H)
		{
			value = VariantUtils.CreateFrom(in field250_b);
			return true;
		}
		if (name == Type20_a.field315_h)
		{
			value = VariantUtils.CreateFrom(in field251_C);
			return true;
		}
		if (name == Type20_a.field316_I)
		{
			value = VariantUtils.CreateFrom(in field252_c);
			return true;
		}
		if (name == Type20_a.field317_i)
		{
			value = VariantUtils.CreateFrom(in field253_D);
			return true;
		}
		if (name == Type20_a.field318_J)
		{
			value = VariantUtils.CreateFrom(in field254_A);
			return true;
		}
		if (name == Type20_a.field319_j)
		{
			value = VariantUtils.CreateFrom(in field255_A);
			return true;
		}
		if (name == Type20_a.field320_K)
		{
			value = VariantUtils.CreateFrom(in field256_a);
			return true;
		}
		if (name == Type20_a.field321_k)
		{
			value = VariantUtils.CreateFrom(in field257_B);
			return true;
		}
		if (name == Type20_a.field322_L)
		{
			value = VariantUtils.CreateFrom(in field258_b);
			return true;
		}
		if (name == Type20_a.field323_l)
		{
			value = VariantUtils.CreateFrom(in field259_d);
			return true;
		}
		if (name == Type20_a.field324_M)
		{
			value = VariantUtils.CreateFrom(in field260_E);
			return true;
		}
		if (name == Type20_a.field325_m)
		{
			value = VariantUtils.CreateFrom(in field261_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type20_a.field300_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field301_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field302_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type20_a.field303_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type20_a.field304_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type20_a.field305_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type20_a.field306_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field307_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type20_a.field310_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type20_a.field308_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type20_a.field311_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type20_a.field312_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type20_a.field313_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field314_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field315_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field316_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field317_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type20_a.field318_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type20_a.field319_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type20_a.field320_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type20_a.field321_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type20_a.field322_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field323_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type20_a.field324_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type20_a.field325_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type20_a.field309_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type20_a.field300_A, Variant.From<ShopScene>(Shop));
		P_0.AddProperty(Type20_a.field301_a, Variant.From<bool>(Live));
		P_0.AddProperty(Type20_a.field302_B, Variant.From<bool>(Loft));
		P_0.AddProperty(Type20_a.field303_b, Variant.From<LoftOwnerActor>(Owner));
		P_0.AddProperty(Type20_a.field304_C, Variant.From<Type47_w>(Player));
		P_0.AddProperty(Type20_a.field305_c, Variant.From<Type52_X>(Kasir));
		P_0.AddProperty(Type20_a.field310_F, Variant.From(in field242_A));
		P_0.AddProperty(Type20_a.field311_f, Variant.From(in field247_A));
		P_0.AddProperty(Type20_a.field312_G, Variant.From(in field248_A));
		P_0.AddProperty(Type20_a.field313_g, Variant.From(in field249_a));
		P_0.AddProperty(Type20_a.field314_H, Variant.From(in field250_b));
		P_0.AddProperty(Type20_a.field315_h, Variant.From(in field251_C));
		P_0.AddProperty(Type20_a.field316_I, Variant.From(in field252_c));
		P_0.AddProperty(Type20_a.field317_i, Variant.From(in field253_D));
		P_0.AddProperty(Type20_a.field318_J, Variant.From(in field254_A));
		P_0.AddProperty(Type20_a.field319_j, Variant.From(in field255_A));
		P_0.AddProperty(Type20_a.field320_K, Variant.From(in field256_a));
		P_0.AddProperty(Type20_a.field321_k, Variant.From(in field257_B));
		P_0.AddProperty(Type20_a.field322_L, Variant.From(in field258_b));
		P_0.AddProperty(Type20_a.field323_l, Variant.From(in field259_d));
		P_0.AddProperty(Type20_a.field324_M, Variant.From(in field260_E));
		P_0.AddProperty(Type20_a.field325_m, Variant.From(in field261_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type20_a.field300_A, out var value))
		{
			Shop = value.As<ShopScene>();
		}
		if (P_0.TryGetProperty(Type20_a.field301_a, out var value2))
		{
			Live = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field302_B, out var value3))
		{
			Loft = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field303_b, out var value4))
		{
			Owner = value4.As<LoftOwnerActor>();
		}
		if (P_0.TryGetProperty(Type20_a.field304_C, out var value5))
		{
			Player = value5.As<Type47_w>();
		}
		if (P_0.TryGetProperty(Type20_a.field305_c, out var value6))
		{
			Kasir = value6.As<Type52_X>();
		}
		if (P_0.TryGetProperty(Type20_a.field310_F, out var value7))
		{
			field242_A = value7.As<string>();
		}
		if (P_0.TryGetProperty(Type20_a.field311_f, out var value8))
		{
			field247_A = value8.As<ActorBubbles>();
		}
		if (P_0.TryGetProperty(Type20_a.field312_G, out var value9))
		{
			field248_A = value9.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type20_a.field313_g, out var value10))
		{
			field249_a = value10.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type20_a.field314_H, out var value11))
		{
			field250_b = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field315_h, out var value12))
		{
			field251_C = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field316_I, out var value13))
		{
			field252_c = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field317_i, out var value14))
		{
			field253_D = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field318_J, out var value15))
		{
			field254_A = value15.As<ulong>();
		}
		if (P_0.TryGetProperty(Type20_a.field319_j, out var value16))
		{
			field255_A = value16.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type20_a.field320_K, out var value17))
		{
			field256_a = value17.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type20_a.field321_k, out var value18))
		{
			field257_B = value18.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type20_a.field322_L, out var value19))
		{
			field258_b = value19.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type20_a.field323_l, out var value20))
		{
			field259_d = value20.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field324_M, out var value21))
		{
			field260_E = value21.As<bool>();
		}
		if (P_0.TryGetProperty(Type20_a.field325_m, out var value22))
		{
			field261_a = value22.As<ulong>();
		}
	}
}
