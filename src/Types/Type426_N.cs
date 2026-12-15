using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_f;

public abstract class Type426_N : MiniGame
{
	public class Type427_A : Type733_A
	{
		public static readonly StringName field3527_A = "N";

		public static readonly StringName field3528_a = "ApplyCompleted";

		public static readonly StringName field3529_B = "Pos";

		public static readonly StringName field3530_b = "CaseBox";

		public static readonly StringName field3531_C = "Frame";

		public static readonly StringName field3532_c = "Unframe";

		public static readonly StringName field3533_D = "MountZoom";

		public static readonly StringName field3534_d = "NoPointer";

		public static readonly StringName field3535_E = "KeepPointerClear";

		public static readonly StringName field3536_e = "LiftAt";

		public static readonly StringName field3537_F = "FingerFor";

		public static readonly StringName field3538_f = "LiftCarried";

		public static readonly StringName field3539_G = "Click";

		public static readonly StringName field3540_g = "CheckBlock";
	}

	public class Type428_a : Type734_a
	{
		public static readonly StringName field3541_A = "Guided";

		public static readonly StringName field3542_a = "Blocked";

		public static readonly StringName field3543_B = "NeedsPartUpFront";

		public static readonly StringName field3544_b = "_pointer";
	}

	public class Type429_B : Type735_B
	{
	}

	public const string field3523_A = "pc_bench_done";

	[CompilerGenerated]
	private bool field3524_A;

	private Type431_c field3525_A;

	private Func<Vector3> field3526_A;

	protected IReadOnlyDictionary<string, string> Build => base.Ctx.Ticket?.Pc?.Parts ?? new Dictionary<string, string>();

	protected Type256_U Rig => base.Ctx.Fault;

	protected bool Guided
	{
		get
		{
			if (PcGuide.Enabled && Type841_x.State != null)
			{
				return !Type841_x.State.Method6804_B("pc_bench_done");
			}
			return false;
		}
	}

	protected bool Blocked
	{
		[CompilerGenerated]
		get
		{
			return field3524_A;
		}
		[CompilerGenerated]
		private set
		{
			field3524_A = value;
		}
	}

	protected static string Tap
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return Type870_c.Method6855_b("Klik");
			}
			return Type870_c.Method6855_b("Ketuk");
		}
	}

	public override bool NeedsPartUpFront => false;

	protected Node3D Method3139_a(string P_0)
	{
		return Rig?.Method1854_a(P_0);
	}

	public override void Virtual_B()
	{
		Type424_C.Method3128_A(Rig, base.Step);
	}

	protected Vector3 Method3146_B(string P_0)
	{
		Node3D node3D = Method3139_a(P_0);
		if (node3D == null)
		{
			return base.Ctx.Method630_B("device");
		}
		if (!(node3D is MeshInstance3D))
		{
			return node3D.GlobalPosition;
		}
		return base.Ctx.Method644_a(node3D);
	}

	protected Aabb Method3147_b()
	{
		Aabb? aabb = null;
		string[] array = new string[2] { "Chassis", "ChassisWalls" };
		foreach (string text in array)
		{
			Node3D node3D = Method3139_a(text);
			if (node3D != null)
			{
				aabb = (aabb.HasValue ? aabb.Value.Merge(Type260_u.Method1930_C(node3D)) : Type260_u.Method1930_C(node3D));
			}
		}
		return aabb ?? new Aabb(base.Ctx.Method630_B("device") - new Vector3(0.14f, 0f, 0.14f), new Vector3(0.28f, 0.16f, 0.28f));
	}

	protected void Method3148_A(Vector3 P_0, float P_1)
	{
		base.Ctx.Scene.Method1411_a(P_0, P_1);
	}

	protected void Method3149_C()
	{
		base.Ctx.Scene.Method1411_a(null);
	}

	protected void Method3150_c()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.Name = "PcZoom";
		hBoxContainer.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
		BenchScene field3545_A = base.Ctx.Scene;
		Label label = Type1419_p.Method14072_A(Type870_c.Method6855_b("Zoom"), 20, Type1419_p.field13956_k, true, 7);
		label.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A("-", BtnStyle.Cream, 26, delegate
		{
			field3545_A.Method1414_A(0.7692308f);
		});
		type1446_h.Name = "ZoomOut";
		Type1446_h type1446_h2 = Type1419_p.Method14075_A("+", BtnStyle.Cream, 26, delegate
		{
			field3545_A.Method1414_A(1.3f);
		});
		type1446_h2.Name = "ZoomIn";
		Type1446_h[] array = new Type1446_h[2] { type1446_h, type1446_h2 };
		foreach (Type1446_h type1446_h3 in array)
		{
			type1446_h3.field14069_A = "ui_tab";
			type1446_h3.CustomMinimumSize = new Vector2(72f, 0f);
			hBoxContainer.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		}
		base.Ctx.Hud.Method896_A(HudSlot.Note, hBoxContainer);
	}

	protected void Method3151_A(Func<Vector3> P_0, string P_1 = null)
	{
		Method3152_D();
		field3525_A = new Type431_c
		{
			field3547_A = P_1
		};
		field3526_A = P_0;
		base.Ctx.Hud.Method899_A(field3525_A, P_0, new Vector2(0f, -58f));
	}

	protected void Method3152_D()
	{
		if (field3525_A != null && GodotObject.IsInstanceValid(field3525_A))
		{
			base.Ctx.Hud.Method897_A(field3525_A);
		}
		field3525_A = null;
		field3526_A = null;
	}

	protected void Method3153_A(float P_0)
	{
		if (field3526_A != null && !(base.Ctx.Scene.Zoom < 1.02f))
		{
			BenchHud hud = base.Ctx.Hud;
			Vector2 vector = base.Ctx.Method638_B(field3526_A());
			(float Left, float Right) tuple = hud.Method902_A(vector.Y - 58f - 40f, vector.Y + 40f);
			float item = tuple.Left;
			float item2 = tuple.Right;
			float num = Mathf.Max(Type976_p.SafeTop, 0f) + 58f + 80f;
			float num2 = hud.Size.Y - 190f;
			float num3 = ((item2 - item < 225f) ? 0f : ((vector.X < item + 90f) ? (item + 90f - vector.X) : ((vector.X > item2 - 90f) ? (item2 - 90f - vector.X) : 0f)));
			float num4 = ((vector.Y < num) ? (num - vector.Y) : ((vector.Y > num2) ? (num2 - vector.Y) : 0f));
			if (!(Mathf.Abs(num3) < 2f) || !(Mathf.Abs(num4) < 2f))
			{
				base.Ctx.Scene.Method1415_A(new Vector2(num3, num4) * Mathf.Min(1f, P_0 * 5f));
			}
		}
	}

	public bool Method3154_A(out Vector2 P_0)
	{
		P_0 = ((field3526_A != null) ? base.Ctx.Method638_B(field3526_A()) : Vector2.Zero);
		if (field3526_A == null)
		{
			return true;
		}
		var (num, num2) = base.Ctx.Hud.Method902_A(P_0.Y - 40f, P_0.Y + 40f);
		if (P_0.X >= num + 20f && P_0.X <= num2 - 20f && P_0.Y >= 40f)
		{
			return P_0.Y <= base.Ctx.Hud.Size.Y - 120f;
		}
		return false;
	}

	public static float Method3155_A(float P_0, float P_1)
	{
		if (!Type976_p.IsMobile)
		{
			return 0f;
		}
		float fingerClearance = BenchHud.FingerClearance;
		return Mathf.Clamp(P_1 - 20f - P_0, fingerClearance * 0.25f, fingerClearance);
	}

	public static Vector2 Method3156_A(Vector2 P_0, float P_1)
	{
		if (!Type976_p.IsMobile)
		{
			return P_0;
		}
		float fingerClearance = BenchHud.FingerClearance;
		float num = P_0.Y + fingerClearance;
		if (P_1 - 20f - num < fingerClearance)
		{
			num = (P_0.Y + P_1 - 20f) * 0.5f;
		}
		if (P_1 - 20f - num < fingerClearance * 0.25f)
		{
			num = P_0.Y + fingerClearance * 0.25f;
		}
		return new Vector2(P_0.X, num);
	}

	protected void Method3157_d()
	{
		base.Ctx.PointerLift = new Vector2(0f, 0f - Method3155_A(base.Ctx.MouseScreen.Y, base.Ctx.Scene.GetViewport().GetVisibleRect().Size.Y));
	}

	protected void Method3158_a(Vector3 P_0, float P_1 = 1f)
	{
		base.Ctx.Method663_A("part_snap", -2f, P_1);
		base.Ctx.Method660_A(P_0);
		base.Ctx.Method657_a(0.07f);
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(18);
		}
	}

	protected bool Method3159_A(string P_0, Vector3 P_1)
	{
		Type1128_n type1128_n = Type1133_o.Method10906_A(Build, P_0);
		if (type1128_n == null)
		{
			return false;
		}
		Blocked = true;
		Method3152_D();
		base.Ctx.Method656_A(Hit.Miss, P_1, (P_0 == "Test") ? Type870_c.Method6855_b("TIDAK MENYALA!") : Type870_c.Method6855_b("TIDAK MASUK!"));
		base.Ctx.Method648_A();
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 16,
			field17399_a = 14,
			field17400_B = 10,
			field17401_b = 8,
			field17396_A = Type1419_p.field13956_k,
			field17407_b = true
		};
		type2088_v.Name = "PcBlockCard";
		type2088_v.Accent = Type1419_p.field13947_G;
		type2088_v.CustomMinimumSize = new Vector2(820f, 0f);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		type2088_v.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A((P_0 == "Test") ? Type870_c.Method6855_b("TIDAK MENYALA") : Type870_c.Method6855_b("TIDAK BISA DIPASANG"), 26, Type1419_p.field13948_g, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(type1128_n.field11668_B, 22, Type1419_p.field13939_C, true);
		label.CustomMinimumSize = new Vector2(780f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(type1128_n.field11669_b, 19, Type1419_p.field13940_c);
		label2.CustomMinimumSize = new Vector2(780f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tunda & Tukar di Toko Komponen"), BtnStyle.Yellow, 24, delegate
		{
			base.Ctx.Scene.Method1442_B();
		});
		type1446_h.Name = "PcBlockSuspend";
		type1446_h.SizeFlagsHorizontal = Control.SizeFlags.ShrinkEnd;
		vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Hud.Method896_A(HudSlot.Bottom, type2088_v);
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} tidak cocok. {1} pekerjaan ini, lalu tukar komponennya di Toko Komponen (potongan 15%).", Type870_c.Method6855_b(Type1152_R.Method11068_a(type1128_n.field11665_A)), BenchHud.Method874_A(Type870_c.Method6855_b("Tunda"), Type1419_p.field13943_E)));
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(14)
		{
			new MethodInfo(Type427_A.field3527_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3528_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type427_A.field3529_B, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3530_b, new PropertyInfo(Variant.Type.Aabb, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type427_A.field3531_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3532_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type427_A.field3533_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type427_A.field3534_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type427_A.field3535_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3536_e, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "fingerY", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "screenHeight", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3537_F, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "work", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "screenHeight", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3538_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type427_A.field3539_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pitch", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type427_A.field3540_g, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "reveal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type427_A.field3527_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method3139_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type427_A.field3528_a && P_1.Count == 0)
		{
			Virtual_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3529_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3146_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type427_A.field3530_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method3147_b());
			return true;
		}
		if (method == Type427_A.field3531_C && P_1.Count == 2)
		{
			Method3148_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3532_c && P_1.Count == 0)
		{
			Method3149_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3533_D && P_1.Count == 0)
		{
			Method3150_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3534_d && P_1.Count == 0)
		{
			Method3152_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3535_E && P_1.Count == 1)
		{
			Method3153_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3536_e && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3155_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type427_A.field3537_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3156_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type427_A.field3538_f && P_1.Count == 0)
		{
			Method3157_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3539_G && P_1.Count == 2)
		{
			Method3158_a(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type427_A.field3540_g && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method3159_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3162_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type427_A.field3536_e && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method3155_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type427_A.field3537_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method3156_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type427_A.field3527_A)
		{
			return true;
		}
		if (method == Type427_A.field3528_a)
		{
			return true;
		}
		if (method == Type427_A.field3529_B)
		{
			return true;
		}
		if (method == Type427_A.field3530_b)
		{
			return true;
		}
		if (method == Type427_A.field3531_C)
		{
			return true;
		}
		if (method == Type427_A.field3532_c)
		{
			return true;
		}
		if (method == Type427_A.field3533_D)
		{
			return true;
		}
		if (method == Type427_A.field3534_d)
		{
			return true;
		}
		if (method == Type427_A.field3535_E)
		{
			return true;
		}
		if (method == Type427_A.field3536_e)
		{
			return true;
		}
		if (method == Type427_A.field3537_F)
		{
			return true;
		}
		if (method == Type427_A.field3538_f)
		{
			return true;
		}
		if (method == Type427_A.field3539_G)
		{
			return true;
		}
		if (method == Type427_A.field3540_g)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type428_a.field3542_a)
		{
			Blocked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type428_a.field3544_b)
		{
			field3525_A = VariantUtils.ConvertTo<Type431_c>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type428_a.field3541_A)
		{
			from = Guided;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type428_a.field3542_a)
		{
			from = Blocked;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type428_a.field3543_B)
		{
			from = NeedsPartUpFront;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type428_a.field3544_b)
		{
			value = VariantUtils.CreateFrom(in field3525_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type428_a.field3541_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type428_a.field3542_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type428_a.field3543_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type428_a.field3544_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type428_a.field3542_a, Variant.From<bool>(Blocked));
		P_0.AddProperty(Type428_a.field3544_b, Variant.From(in field3525_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type428_a.field3542_a, out var value))
		{
			Blocked = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type428_a.field3544_b, out var value2))
		{
			field3525_A = value2.As<Type431_c>();
		}
	}

	[CompilerGenerated]
	private void Method3170_E()
	{
		base.Ctx.Scene.Method1442_B();
	}
}
