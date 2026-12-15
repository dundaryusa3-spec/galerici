using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using Recovered_f;
using ServisJaya;

namespace Recovered_o;

[Type730_o(StepKind.PcPlace)]
[ScriptPath("res://src/Bench/Games/PcPlaceGame.cs")]
public class PcPlaceGame : Type426_N
{
	public enum Stage
	{
		Lever,
		Pick,
		Carry,
		Seat,
		CloseLever,
		Done
	}

	private sealed class Type418_a
	{
		public Node3D field3479_A;

		public Node3D field3480_a;

		public Vector3 field3481_A;

		public Vector3 field3482_a;

		public Vector3 field3483_B;

		public Basis field3484_A = Basis.Identity;

		public Vector3 field3485_b;
	}

	public class Type419_B : Type427_A
	{
		public static readonly StringName field3486_A = "Begin";

		public static readonly StringName field3487_a = "Enter";

		public static readonly StringName field3488_B = "Tick";

		public static readonly StringName field3489_b = "ToggleLever";

		public static readonly StringName field3490_C = "TickPush";

		public static readonly StringName field3491_c = "End";
	}

	public class Type420_b : Type428_a
	{
		public static readonly StringName field3492_A = "Now";

		public static readonly StringName field3493_a = "Current";

		public static readonly StringName field3494_B = "CurrentSlot";

		public static readonly StringName field3495_b = "CurrentCentre";

		public static readonly StringName field3496_C = "Lever";

		public static readonly StringName field3497_c = "InMagnet";

		public static readonly StringName field3498_D = "Pushing";

		public static readonly StringName field3499_d = "PickRadius";

		public static readonly StringName field3500_E = "_index";

		public static readonly StringName field3501_e = "_stage";

		public static readonly StringName field3502_F = "_cpu";

		public static readonly StringName field3503_f = "_ram";

		public static readonly StringName field3504_G = "_wasDown";

		public static readonly StringName field3505_g = "_inMagnet";

		public static readonly StringName field3506_H = "_doneIn";

		public static readonly StringName field3507_h = "_push";

		public static readonly StringName field3508_I = "_startYaw";

		public static readonly StringName field3509_i = "_zoomSlot";

		public static readonly StringName field3510_J = "_pushFrom";

		public static readonly StringName field3511_j = "_clicks";

		public static readonly StringName field3512_K = "_lever";
	}

	public class Type421_C : Type429_B
	{
	}

	private const float field3455_A = 0.04f;

	private const float field3456_a = 0.012f;

	private const float field3457_B = 0.16f;

	private readonly List<Type418_a> field3458_A = new List<Type418_a>();

	private int field3459_A;

	private Stage field3460_A;

	private bool field3461_A;

	private bool field3462_a;

	private bool field3463_B;

	private bool field3464_b;

	private float field3465_b = -1f;

	private float field3466_C = -1f;

	private float field3467_c;

	private float field3468_D;

	private Vector3 field3469_A;

	private int field3470_a;

	private Node3D field3471_A;

	public Stage Now => field3460_A;

	public Node3D Current
	{
		get
		{
			if (field3459_A >= field3458_A.Count)
			{
				return null;
			}
			return field3458_A[field3459_A].field3479_A;
		}
	}

	public Vector3 CurrentSlot
	{
		get
		{
			if (field3459_A >= field3458_A.Count)
			{
				return Vector3.Zero;
			}
			return field3458_A[field3459_A].field3481_A;
		}
	}

	public Vector3 CurrentCentre
	{
		get
		{
			if (field3459_A >= field3458_A.Count)
			{
				return Vector3.Zero;
			}
			return Type260_u.Method1930_C(field3458_A[field3459_A].field3479_A).GetCenter();
		}
	}

	public Node3D Lever => field3471_A;

	public bool InMagnet => field3464_b;

	public bool Pushing => field3466_C >= 0f;

	private float PickRadius => 78f * (Type976_p.IsMobile ? 1.7f : 1f);

	public override void Virtual_A()
	{
		base.Ctx.Hud.Method929_B(false);
		base.Ctx.Hands.Right.Method771_A();
		base.Ctx.Hands.Right.Visible = false;
		string text = base.Step.Target ?? "";
		field3461_A = text == "Cpu";
		field3462_a = text == "Ram";
		field3468_D = text switch
		{
			"Cpu" => 2.3f, 
			"Ram" => 1.9f, 
			"Storage" => 1.9f, 
			_ => 1.5f, 
		};
		Aabb aabb = Method3147_b();
		int num = 0;
		foreach (string item in Type424_C.Method3125_A(base.Ctx.Ticket, text))
		{
			Node3D node3D = Method3139_a(item);
			if (node3D != null)
			{
				base.Rig.Method1877_B(node3D);
				node3D.Visible = true;
				Aabb aabb2 = Type260_u.Method1930_C(node3D);
				Type418_a type418_a = new Type418_a
				{
					field3479_A = node3D,
					field3481_A = aabb2.GetCenter(),
					field3482_a = node3D.GlobalPosition - aabb2.GetCenter()
				};
				type418_a.field3485_b = ((aabb2.Size.X >= aabb2.Size.Z) ? (Vector3.Right * (aabb2.Size.X * 0.46f)) : (Vector3.Back * (aabb2.Size.Z * 0.46f)));
				type418_a.field3480_a = base.Ctx.Method649_A(node3D, Type1419_p.field13943_E);
				if (type418_a.field3480_a != null)
				{
					type418_a.field3480_a.Visible = false;
				}
				if (aabb2.Size.Y > aabb2.Size.X * 2f)
				{
					type418_a.field3484_A = new Basis(Vector3.Back, (float)Math.PI / 2f);
				}
				else if (aabb2.Size.X > 0.09f)
				{
					type418_a.field3484_A = new Basis(Vector3.Up, (float)Math.PI / 2f);
				}
				type418_a.field3483_B = new Vector3(aabb.End.X + 0.055f, base.Ctx.DeskY, aabb.GetCenter().Z - 0.08f + 0.085f * (float)num);
				Method3087_A(type418_a);
				field3458_A.Add(type418_a);
				num++;
			}
		}
		if (field3458_A.Count == 0)
		{
			Method5656_A(1f);
			return;
		}
		Method3150_c();
		if (field3461_A)
		{
			field3471_A = Method3139_a("SocketLever");
			field3467_c = 90f * (float)(1 + base.Ctx.Rng.Next(3));
			field3458_A[0].field3479_A.RotationDegrees = new Vector3(0f, field3467_c, 0f);
			field3460_A = ((field3471_A == null) ? Stage.Pick : Stage.Lever);
		}
		else
		{
			field3460_A = Stage.Pick;
		}
		Method3090_b();
	}

	private void Method3087_A(Type418_a P_0)
	{
		base.Rig.Method1877_B(P_0.field3479_A);
		P_0.field3479_A.GlobalBasis = P_0.field3484_A * P_0.field3479_A.GlobalBasis;
		Aabb aabb = Type260_u.Method1930_C(P_0.field3479_A);
		P_0.field3479_A.GlobalPosition += new Vector3(P_0.field3483_B.X + aabb.Size.X * 0.5f, base.Ctx.DeskY + aabb.Size.Y * 0.5f + 0.002f, P_0.field3483_B.Z) - aabb.GetCenter();
		if (field3461_A)
		{
			P_0.field3479_A.RotationDegrees = new Vector3(0f, field3467_c, 0f);
		}
	}

	private void Method3088_a(Type418_a P_0)
	{
		Vector3 center = Type260_u.Method1930_C(P_0.field3479_A).GetCenter();
		P_0.field3479_A.Basis = base.Rig.Method1876_a(P_0.field3479_A).Basis;
		if (field3461_A)
		{
			P_0.field3479_A.RotationDegrees = new Vector3(0f, field3467_c, 0f);
		}
		P_0.field3479_A.GlobalPosition += center - Type260_u.Method1930_C(P_0.field3479_A).GetCenter();
	}

	private void Method3089_B(Type418_a P_0)
	{
		Vector3 center = Type260_u.Method1930_C(P_0.field3479_A).GetCenter();
		Method3148_A(P_0.field3481_A.Lerp(center, 0.42f), 1.28f);
	}

	private void Method3090_b()
	{
		base.Ctx.Method648_A();
		Type418_a type418_a = field3458_A[field3459_A];
		if (type418_a.field3480_a != null)
		{
			type418_a.field3480_a.Visible = false;
		}
		Node3D field3514_A = type418_a.field3479_A;
		switch (field3460_A)
		{
		case Stage.Lever:
			base.Ctx.Method647_A(field3471_A, true);
			Method3148_A(type418_a.field3481_A, field3468_D);
			Method3151_A(() => base.Ctx.Method644_a(field3471_A), Type426_N.Tap);
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} di samping soket untuk membukanya. CPU tidak pernah ditekan masuk: tuasnya yang mengunci.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} tuas", Type426_N.Tap), Type1419_p.field13943_E)));
			base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Soket: terkunci"));
			break;
		case Stage.Pick:
			base.Ctx.Method647_A(field3514_A, true);
			if (type418_a.field3480_a != null)
			{
				type418_a.field3480_a.Visible = true;
			}
			Method3089_B(type418_a);
			Method3151_A(() => Type260_u.Method1930_C(field3514_A).GetCenter(), Type870_c.Method6855_b("Seret"));
			base.Ctx.Hud.Method919_C(field3461_A ? Type870_c.Method6859_A("{0} ke soket yang berkedip. Ia berputar sendiri sampai segitiga emasnya bertemu tanda soket, lalu jatuh masuk saat dilepas.", BenchHud.Method874_A(Type870_c.Method6855_b("Seret CPU"), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0} ke tempat yang berkedip dan lepaskan di sana: slotnya menariknya masuk.", BenchHud.Method874_A(Type870_c.Method6855_b("Seret"), Type1419_p.field13943_E)));
			base.Ctx.Hud.Method918_b(field3461_A ? Type870_c.Method6855_b("Soket: terbuka") : Type870_c.Method6859_A("Terpasang: {0} dari {1}", field3459_A, field3458_A.Count));
			break;
		case Stage.Carry:
		{
			if (type418_a.field3480_a != null)
			{
				type418_a.field3480_a.Visible = true;
			}
			Vector3 field3515_A = type418_a.field3481_A;
			Method3151_A(() => field3515_A, Type870_c.Method6855_b("Ke sini"));
			break;
		}
		case Stage.Seat:
			Method3148_A(type418_a.field3481_A, field3468_D);
			Method3151_A(() => Type260_u.Method1930_C(field3514_A).GetCenter() + Vector3.Up * 0.004f, Type870_c.Method6855_b("Tekan"));
			base.Ctx.Hud.Method919_C(field3462_a ? Type870_c.Method6859_A("{0} untuk menekannya masuk: dua pengaitnya berbunyi KLIK bergantian.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} keping RAM", Type426_N.Tap), Type1419_p.field13943_E)) : Type870_c.Method6859_A("{0} untuk menekannya masuk sampai berbunyi KLIK.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} komponennya", Type426_N.Tap), Type1419_p.field13943_E)));
			break;
		case Stage.CloseLever:
			base.Ctx.Method647_A(field3471_A, true);
			Method3148_A(type418_a.field3481_A, field3468_D);
			Method3151_A(() => base.Ctx.Method644_a(field3471_A), Type426_N.Tap);
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} lagi untuk mengunci CPU.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} tuas", Type426_N.Tap), Type1419_p.field13943_E)));
			base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Soket: terbuka, CPU sudah di dalam"));
			break;
		}
	}

	public override void Virtual_A(double P_0)
	{
		if (base.Blocked)
		{
			return;
		}
		float num = (float)P_0;
		if (field3465_b >= 0f)
		{
			field3465_b -= num;
			if (field3465_b < 0f)
			{
				Method5656_A(1f);
			}
			return;
		}
		if (field3466_C >= 0f)
		{
			Method3098_A(num);
			return;
		}
		Method3153_A(num);
		bool mouseDown = base.Ctx.MouseDown;
		bool flag = mouseDown && !field3463_B;
		if (!mouseDown)
		{
			_ = field3463_B;
		}
		else
			_ = 0;
		field3463_B = mouseDown;
		Type418_a type418_a = field3458_A[field3459_A];
		Aabb aabb = Type260_u.Method1930_C(type418_a.field3479_A);
		switch (field3460_A)
		{
		case Stage.Lever:
		case Stage.CloseLever:
			if (flag && field3471_A != null && base.Ctx.Method639_b(base.Ctx.Method644_a(field3471_A)) < PickRadius * 1.3f)
			{
				Method3094_C();
			}
			break;
		case Stage.Pick:
			if (flag && base.Ctx.Method639_b(aabb.GetCenter()) < PickRadius + 0.5f * base.Ctx.Method640_C(aabb.GetCenter()) * Mathf.Max(aabb.Size.X, aabb.Size.Z))
			{
				field3460_A = Stage.Carry;
				field3464_b = false;
				Method3088_a(type418_a);
				Method3157_d();
				base.Ctx.Method663_A("part_pick", -6f);
				Method3090_b();
			}
			break;
		case Stage.Carry:
			if (mouseDown)
			{
				Method3093_A(type418_a, num);
				break;
			}
			base.Ctx.PointerLift = Vector2.Zero;
			if (field3464_b)
			{
				Method3095_b(type418_a);
				break;
			}
			Method3096_C(type418_a);
			field3460_A = Stage.Pick;
			Method3090_b();
			break;
		case Stage.Seat:
			if (flag && base.Ctx.Method639_b(aabb.GetCenter()) < PickRadius * 2.2f)
			{
				Method3097_c(type418_a);
			}
			break;
		}
	}

	private void Method3093_A(Type418_a P_0, float P_1)
	{
		Method3157_d();
		Vector3 vector = base.Ctx.Method637_A(base.Ctx.Scene.WorkScreen, P_0.field3481_A.Y - base.Ctx.DeskY + 0.03f);
		float num = new Vector2(vector.X - P_0.field3481_A.X, vector.Z - P_0.field3481_A.Z).Length();
		bool flag = num < 0.04f;
		if (flag != field3464_b)
		{
			field3464_b = flag;
			if (flag)
			{
				base.Ctx.Method663_A("part_pick", -8f, 1.5f);
				if (Type976_p.IsMobile)
				{
					Input.VibrateHandheld(8);
				}
			}
		}
		Vector3 vector2 = (flag ? (P_0.field3481_A + Vector3.Up * 0.012f) : vector);
		P_0.field3479_A.GlobalPosition = P_0.field3479_A.GlobalPosition.Lerp(vector2 + P_0.field3482_a, Mathf.Min(1f, P_1 * (flag ? 16f : 22f)));
		if (field3461_A)
		{
			float weight = Mathf.SmoothStep(0.16f, 0.04f, num);
			P_0.field3479_A.RotationDegrees = new Vector3(0f, Mathf.LerpAngle(Mathf.DegToRad(field3467_c), 0f, weight) * 57.29578f, 0f);
		}
	}

	private void Method3094_C()
	{
		bool flag = field3460_A == Stage.Lever;
		Tween tween = field3471_A.CreateTween();
		float num = base.Rig.Method1876_a(field3471_A).Basis.GetEuler(EulerOrder.Yxz).X * 57.2958f;
		tween.TweenProperty(field3471_A, "rotation_degrees:x", flag ? (num - 58f) : num, 0.2199999988079071).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		base.Ctx.Method663_A("pry_click", -6f, flag ? 1f : 0.85f);
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(12);
		}
		if (flag)
		{
			field3460_A = Stage.Pick;
			Method3090_b();
			return;
		}
		field3460_A = Stage.Done;
		base.Ctx.Method648_A();
		Method3152_D();
		base.Ctx.Method660_A(field3458_A[0].field3481_A);
		base.Ctx.Method656_A(Hit.Perfect, field3458_A[0].field3481_A, Type870_c.Method6855_b("TERKUNCI!"));
		field3465_b = 0.7f;
	}

	private void Method3095_b(Type418_a P_0)
	{
		if (P_0.field3480_a != null)
		{
			P_0.field3480_a.Visible = false;
		}
		base.Ctx.Method648_A();
		if (Method3159_A(base.Step.Target, P_0.field3481_A))
		{
			Method3096_C(P_0);
		}
		else if (field3461_A)
		{
			P_0.field3479_A.Rotation = base.Rig.Method1876_a(P_0.field3479_A).Basis.GetEuler(EulerOrder.Yxz);
			base.Ctx.Method670_A(P_0.field3479_A, 0.3f);
			Method3158_a(P_0.field3481_A);
			field3460_A = ((field3471_A != null) ? Stage.CloseLever : Stage.Done);
			if (field3460_A == Stage.Done)
			{
				Method3152_D();
				field3465_b = 0.5f;
			}
			Method3090_b();
		}
		else
		{
			P_0.field3479_A.GlobalPosition = P_0.field3481_A + P_0.field3482_a + Vector3.Up * 0.012f;
			base.Ctx.Method663_A("device_place", -8f, 1.2f);
			field3460_A = Stage.Seat;
			Method3090_b();
		}
	}

	private void Method3096_C(Type418_a P_0)
	{
		Method3087_A(P_0);
		base.Ctx.Method663_A("device_place", -12f);
	}

	private void Method3097_c(Type418_a P_0)
	{
		field3466_C = 0f;
		field3470_a = 0;
		field3469_A = P_0.field3479_A.GlobalPosition;
		Method3152_D();
	}

	private void Method3098_A(float P_0)
	{
		Type418_a type418_a = field3458_A[field3459_A];
		field3466_C += P_0;
		Vector3 to = type418_a.field3481_A + type418_a.field3482_a;
		float num = Mathf.Clamp(field3466_C / 0.16f, 0f, 1f);
		type418_a.field3479_A.GlobalPosition = field3469_A.Lerp(to, num * num);
		if (field3470_a == 0 && num >= 1f)
		{
			field3470_a = 1;
			Method3158_a(field3462_a ? (type418_a.field3481_A - type418_a.field3485_b) : type418_a.field3481_A);
			if (!field3462_a)
			{
				base.Ctx.Method656_A(Hit.Perfect, type418_a.field3481_A, Type870_c.Method6855_b("KLIK!"));
			}
		}
		if (field3462_a && field3470_a == 1 && field3466_C >= 0.29f)
		{
			field3470_a = 2;
			Method3158_a(type418_a.field3481_A + type418_a.field3485_b, 1.12f);
			base.Ctx.Method656_A(Hit.Perfect, type418_a.field3481_A, Type870_c.Method6855_b("KLIK! KLIK!"));
		}
		if (!(field3466_C < 0.16f + (field3462_a ? 0.4f : 0.28f)))
		{
			field3466_C = -1f;
			base.Rig.Method1877_B(type418_a.field3479_A);
			field3459_A++;
			if (field3459_A < field3458_A.Count)
			{
				field3460_A = Stage.Pick;
				Method3090_b();
				return;
			}
			field3459_A = field3458_A.Count - 1;
			field3460_A = Stage.Done;
			base.Ctx.Method648_A();
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Terpasang: {0} dari {1}", field3458_A.Count, field3458_A.Count));
			field3465_b = 0.6f;
		}
	}

	public override void Virtual_a()
	{
		base.Ctx.PointerLift = Vector2.Zero;
		base.Ctx.Hands.Right.Visible = true;
		Method3149_C();
		if (base.Finished || base.Blocked)
		{
			return;
		}
		foreach (Type418_a item in field3458_A)
		{
			base.Rig.Method1877_B(item.field3479_A);
			item.field3479_A.Visible = false;
		}
		if (field3471_A != null)
		{
			base.Rig.Method1877_B(field3471_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type419_B.field3486_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type419_B.field3487_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type419_B.field3488_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type419_B.field3489_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type419_B.field3490_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type419_B.field3491_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type419_B.field3486_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type419_B.field3487_a && P_1.Count == 0)
		{
			Method3090_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type419_B.field3488_B && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type419_B.field3489_b && P_1.Count == 0)
		{
			Method3094_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type419_B.field3490_C && P_1.Count == 1)
		{
			Method3098_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type419_B.field3491_c && P_1.Count == 0)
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
		if (method == Type419_B.field3486_A)
		{
			return true;
		}
		if (method == Type419_B.field3487_a)
		{
			return true;
		}
		if (method == Type419_B.field3488_B)
		{
			return true;
		}
		if (method == Type419_B.field3489_b)
		{
			return true;
		}
		if (method == Type419_B.field3490_C)
		{
			return true;
		}
		if (method == Type419_B.field3491_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type420_b.field3500_E)
		{
			field3459_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type420_b.field3501_e)
		{
			field3460_A = VariantUtils.ConvertTo<Stage>(in value);
			return true;
		}
		if (name == Type420_b.field3502_F)
		{
			field3461_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type420_b.field3503_f)
		{
			field3462_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type420_b.field3504_G)
		{
			field3463_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type420_b.field3505_g)
		{
			field3464_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type420_b.field3506_H)
		{
			field3465_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type420_b.field3507_h)
		{
			field3466_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type420_b.field3508_I)
		{
			field3467_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type420_b.field3509_i)
		{
			field3468_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type420_b.field3510_J)
		{
			field3469_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type420_b.field3511_j)
		{
			field3470_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type420_b.field3512_K)
		{
			field3471_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type420_b.field3492_A)
		{
			value = VariantUtils.CreateFrom<Stage>(Now);
			return true;
		}
		Node3D from;
		if (name == Type420_b.field3493_a)
		{
			from = Current;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector3 from2;
		if (name == Type420_b.field3494_B)
		{
			from2 = CurrentSlot;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type420_b.field3495_b)
		{
			from2 = CurrentCentre;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type420_b.field3496_C)
		{
			from = Lever;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from3;
		if (name == Type420_b.field3497_c)
		{
			from3 = InMagnet;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type420_b.field3498_D)
		{
			from3 = Pushing;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type420_b.field3499_d)
		{
			value = VariantUtils.CreateFrom<float>(PickRadius);
			return true;
		}
		if (name == Type420_b.field3500_E)
		{
			value = VariantUtils.CreateFrom(in field3459_A);
			return true;
		}
		if (name == Type420_b.field3501_e)
		{
			value = VariantUtils.CreateFrom(in field3460_A);
			return true;
		}
		if (name == Type420_b.field3502_F)
		{
			value = VariantUtils.CreateFrom(in field3461_A);
			return true;
		}
		if (name == Type420_b.field3503_f)
		{
			value = VariantUtils.CreateFrom(in field3462_a);
			return true;
		}
		if (name == Type420_b.field3504_G)
		{
			value = VariantUtils.CreateFrom(in field3463_B);
			return true;
		}
		if (name == Type420_b.field3505_g)
		{
			value = VariantUtils.CreateFrom(in field3464_b);
			return true;
		}
		if (name == Type420_b.field3506_H)
		{
			value = VariantUtils.CreateFrom(in field3465_b);
			return true;
		}
		if (name == Type420_b.field3507_h)
		{
			value = VariantUtils.CreateFrom(in field3466_C);
			return true;
		}
		if (name == Type420_b.field3508_I)
		{
			value = VariantUtils.CreateFrom(in field3467_c);
			return true;
		}
		if (name == Type420_b.field3509_i)
		{
			value = VariantUtils.CreateFrom(in field3468_D);
			return true;
		}
		if (name == Type420_b.field3510_J)
		{
			value = VariantUtils.CreateFrom(in field3469_A);
			return true;
		}
		if (name == Type420_b.field3511_j)
		{
			value = VariantUtils.CreateFrom(in field3470_a);
			return true;
		}
		if (name == Type420_b.field3512_K)
		{
			value = VariantUtils.CreateFrom(in field3471_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type420_b.field3500_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type420_b.field3501_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type420_b.field3502_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type420_b.field3503_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type420_b.field3504_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type420_b.field3505_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type420_b.field3506_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type420_b.field3507_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type420_b.field3508_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type420_b.field3509_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type420_b.field3510_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type420_b.field3511_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type420_b.field3512_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type420_b.field3492_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type420_b.field3493_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type420_b.field3494_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type420_b.field3495_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type420_b.field3496_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type420_b.field3497_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type420_b.field3498_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type420_b.field3499_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type420_b.field3500_E, Variant.From(in field3459_A));
		P_0.AddProperty(Type420_b.field3501_e, Variant.From(in field3460_A));
		P_0.AddProperty(Type420_b.field3502_F, Variant.From(in field3461_A));
		P_0.AddProperty(Type420_b.field3503_f, Variant.From(in field3462_a));
		P_0.AddProperty(Type420_b.field3504_G, Variant.From(in field3463_B));
		P_0.AddProperty(Type420_b.field3505_g, Variant.From(in field3464_b));
		P_0.AddProperty(Type420_b.field3506_H, Variant.From(in field3465_b));
		P_0.AddProperty(Type420_b.field3507_h, Variant.From(in field3466_C));
		P_0.AddProperty(Type420_b.field3508_I, Variant.From(in field3467_c));
		P_0.AddProperty(Type420_b.field3509_i, Variant.From(in field3468_D));
		P_0.AddProperty(Type420_b.field3510_J, Variant.From(in field3469_A));
		P_0.AddProperty(Type420_b.field3511_j, Variant.From(in field3470_a));
		P_0.AddProperty(Type420_b.field3512_K, Variant.From(in field3471_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type420_b.field3500_E, out var value))
		{
			field3459_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type420_b.field3501_e, out var value2))
		{
			field3460_A = value2.As<Stage>();
		}
		if (P_0.TryGetProperty(Type420_b.field3502_F, out var value3))
		{
			field3461_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type420_b.field3503_f, out var value4))
		{
			field3462_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type420_b.field3504_G, out var value5))
		{
			field3463_B = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type420_b.field3505_g, out var value6))
		{
			field3464_b = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type420_b.field3506_H, out var value7))
		{
			field3465_b = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type420_b.field3507_h, out var value8))
		{
			field3466_C = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type420_b.field3508_I, out var value9))
		{
			field3467_c = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type420_b.field3509_i, out var value10))
		{
			field3468_D = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type420_b.field3510_J, out var value11))
		{
			field3469_A = value11.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type420_b.field3511_j, out var value12))
		{
			field3470_a = value12.As<int>();
		}
		if (P_0.TryGetProperty(Type420_b.field3512_K, out var value13))
		{
			field3471_A = value13.As<Node3D>();
		}
	}
}
